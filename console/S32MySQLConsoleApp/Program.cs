using System.Globalization;
using System.Text;
using Amazon.S3;
using Microsoft.VisualBasic.FileIO;
using MySql.Data.MySqlClient;

namespace ProductMasterImporter
{
	public record ProductMaster(string Code, string Name, int Price);

	public static class Program
	{
		//UTF-8として正しくないファイルは、文字化けしたまま登録せずにエラーにする
		static readonly Encoding StrictUtf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true, throwOnInvalidBytes: true);

		static async Task<int> Main()
		{
			// 接続先はソースに書かず、環境変数から読み取る
			string? bucketName = Environment.GetEnvironmentVariable("S3_BUCKET_NAME");
			string? connectionString = Environment.GetEnvironmentVariable("MYSQL_CONNECTION_STRING");
			if (string.IsNullOrEmpty(bucketName) || string.IsNullOrEmpty(connectionString))
			{
				Console.Error.WriteLine("環境変数 S3_BUCKET_NAME と MYSQL_CONNECTION_STRING を設定してください。");
				return 2;
			}

			// 認証情報とリージョンは、AWS SDKが環境変数や ~/.aws から自動で読み取る
			using var s3Client = new AmazonS3Client();
			using var response = await s3Client.GetObjectAsync(bucketName, "product_master.csv");
			using var reader = OpenCsv(response.ResponseStream);

			// 商品マスタテーブルに CSV ファイルのデータを挿入する。途中で失敗したときは、全件を取り消す
			await using var connection = new MySqlConnection(connectionString);
			await connection.OpenAsync();
			await EnableStrictModeAsync(connection);
			await using var transaction = await connection.BeginTransactionAsync();
			await using var command = new MySqlCommand(
				"INSERT INTO product_master (product_code, product_name, price) VALUES (@product_code, @product_name, @price);",
				connection, (MySqlTransaction)transaction);
			command.Parameters.Add("@product_code", MySqlDbType.VarChar);
			command.Parameters.Add("@product_name", MySqlDbType.VarChar);
			command.Parameters.Add("@price", MySqlDbType.Int32);

			int count = 0;
			while (await reader.ReadLineAsync() is { } line)
			{
				if (line.Length == 0)
					continue;
				ProductMaster product = ParseLine(line);
				command.Parameters["@product_code"].Value = product.Code;
				command.Parameters["@product_name"].Value = product.Name;
				command.Parameters["@price"].Value = product.Price;
				count += await command.ExecuteNonQueryAsync();
			}
			await transaction.CommitAsync();

			Console.WriteLine($"{count}件を挿入しました。");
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
		static async Task EnableStrictModeAsync(MySqlConnection connection)
		{
			await using var command = new MySqlCommand("SET SESSION sql_mode = CONCAT_WS(',', NULLIF(@@SESSION.sql_mode, ''), 'STRICT_ALL_TABLES')", connection);
			await command.ExecuteNonQueryAsync();
		}

		/// <summary>
		/// 「商品コード,商品名,価格」の1行を読み取る。引用符で囲んだ値にも対応する（値の中の改行には対応しない）
		/// </summary>
		public static ProductMaster ParseLine(string line)
		{
			string[] values = SplitCsvLine(line);
			if (values.Length != 3 || !int.TryParse(values[2], CultureInfo.InvariantCulture, out int price))
				throw new FormatException($"「商品コード,商品名,価格」の形式ではありません: {line}");
			return new ProductMaster(values[0], values[1], price);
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
	}
}
