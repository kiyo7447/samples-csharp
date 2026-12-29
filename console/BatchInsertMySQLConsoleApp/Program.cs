using System.Globalization;
using MySql.Data.MySqlClient;

namespace BatchInsertExample
{
	public record Product(string Name, int Price);

	public static class Program
	{
		//1回のINSERT文で挿入する行数
		const int BatchSize = 1000;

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
			List<Product> products = File.ReadLines(fileName).Where(line => line.Length > 0).Select(ParseLine).ToList();

			// バッチ挿入の実行。途中で失敗したときは、全件を取り消す
			using var connection = new MySqlConnection(connectionString);
			connection.Open();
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
		/// 「名前,価格」の1行を読み取る（引用符で囲んだカンマには対応しない）
		/// </summary>
		public static Product ParseLine(string line)
		{
			string[] values = line.Split(',');
			if (values.Length != 2 || !int.TryParse(values[1], CultureInfo.InvariantCulture, out int price))
				throw new FormatException($"「名前,価格」の形式ではありません: {line}");
			return new Product(values[0], price);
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
