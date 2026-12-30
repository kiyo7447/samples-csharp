using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;
using MySql.Data.MySqlClient;

namespace BatchInsertExample
{
	public record Product(string Name, int Price);

	public static class Program
	{
		//1回のINSERT文で挿入する行数
		const int BatchSize = 1000;

		//UTF-8として正しくないファイルは、文字化けしたまま登録せずにエラーにする
		static readonly Encoding StrictUtf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true, throwOnInvalidBytes: true);

		static int Main(string[] args)
		{
			// 接続情報はソースに書かず、環境変数から読み取る
			string? connectionString = Environment.GetEnvironmentVariable("MYSQL_CONNECTION_STRING");
			if (string.IsNullOrEmpty(connectionString))
			{
				Console.Error.WriteLine("環境変数 MYSQL_CONNECTION_STRING に接続文字列を設定してください。");
				return 2;
			}

			// データの読み取り
			string fileName = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "data.csv");
			List<Product> products = ReadProducts(File.OpenRead(fileName));

			// バッチ挿入の実行。途中で失敗したときは、全件を取り消す
			using var connection = new MySqlConnection(connectionString);
			connection.Open();
			EnableStrictMode(connection);
			using MySqlTransaction transaction = connection.BeginTransaction();
			foreach (Product[] batch in products.Chunk(BatchSize))
			{
				using MySqlCommand command = CreateInsertCommand(batch);
				command.Connection = connection;
				command.Transaction = transaction;
				command.ExecuteNonQuery();
			}
			transaction.Commit();

			Console.WriteLine($"{products.Count}件を挿入しました。");
			return 0;
		}

		/// <summary>
		/// CSVをUTF-8として開く。先頭のBOMは、あってもなくてもよい
		/// 既定の自動判定を使うと、UTF-16のBOMがあるファイルも読み込んでしまうため、無効にする
		/// </summary>
		public static StreamReader OpenCsv(Stream stream) => new(stream, StrictUtf8, detectEncodingFromByteOrderMarks: false);

		/// <summary>
		/// このセッションで、MySQLを厳格モードにする
		/// 厳格モードでないと、列より長い値は、途中で切られたまま登録される
		/// </summary>
		static void EnableStrictMode(MySqlConnection connection)
		{
			using var command = new MySqlCommand("SET SESSION sql_mode = CONCAT_WS(',', NULLIF(@@SESSION.sql_mode, ''), 'STRICT_ALL_TABLES')", connection);
			command.ExecuteNonQuery();
		}

		public static List<Product> ReadProducts(Stream stream)
		{
			using StreamReader reader = OpenCsv(stream);
			var products = new List<Product>();
			while (reader.ReadLine() is { } line)
			{
				if (line.Length > 0)
					products.Add(ParseLine(line));
			}
			return products;
		}

		/// <summary>
		/// 「名前,価格」の1行を読み取る。「"りんご,青森産",120」のように、引用符で囲んだ値にも対応する（値の中の改行には対応しない）
		/// </summary>
		public static Product ParseLine(string line)
		{
			string[] values = SplitCsvLine(line);
			if (values.Length != 2 || !int.TryParse(values[1], CultureInfo.InvariantCulture, out int price))
				throw new FormatException($"「名前,価格」の形式ではありません: {line}");
			return new Product(values[0], price);
		}

		static string[] SplitCsvLine(string line)
		{
			using var parser = new TextFieldParser(new StringReader(line)) { Delimiters = [","], TrimWhiteSpace = false };
			try
			{
				return parser.ReadFields() ?? [];
			}
			catch (MalformedLineException ex)
			{
				throw new FormatException($"引用符の使い方が正しくありません: {line}", ex);
			}
		}

		/// <summary>
		/// 複数行をまとめて挿入するコマンドを作る
		/// INSERT INTO products (name, price) VALUES (@name0, @price0), (@name1, @price1), ...
		/// </summary>
		public static MySqlCommand CreateInsertCommand(IReadOnlyList<Product> batch)
		{
			var command = new MySqlCommand();
			var rows = new List<string>(batch.Count);
			for (int i = 0; i < batch.Count; i++)
			{
				rows.Add($"(@name{i}, @price{i})");
				command.Parameters.AddWithValue($"@name{i}", batch[i].Name);
				command.Parameters.AddWithValue($"@price{i}", batch[i].Price);
			}
			command.CommandText = $"INSERT INTO products (name, price) VALUES {string.Join(", ", rows)}";
			return command;
		}
	}
}
