using System.Text;
using BatchInsertExample;

namespace SamplesCSharp.Tests;

[TestClass]
public class ImportTests
{
	[TestMethod]
	public void 一括挿入のSQLとパラメーターが対応する()
	{
		using var command = Program.CreateInsertCommand([new Product("a", 1), new Product("b'; --", 2)]);

		Assert.AreEqual("INSERT INTO products (name, price) VALUES (@name0, @price0), (@name1, @price1)", command.CommandText);
		CollectionAssert.AreEqual(
			new object[] { "a", 1, "b'; --", 2 },
			command.Parameters.Cast<MySql.Data.MySqlClient.MySqlParameter>().Select(p => p.Value).ToArray());
	}

	[TestMethod]
	public void CSVの行を読み取る()
	{
		Assert.AreEqual(new Product("りんご", 120), Program.ParseLine("りんご,120"));
		Assert.AreEqual(new ProductMasterImporter.ProductMaster("A1", "りんご", 120), ProductMasterImporter.Program.ParseLine("A1,りんご,120"));
	}

	[TestMethod]
	[DataRow("\"りんご\"", "りんご")]
	[DataRow("\"りんご,青森産\"", "りんご,青森産")]
	[DataRow("\"24\"\"モニター\"", "24\"モニター")]
	[DataRow(" りんご ", " りんご ")]
	public void 引用符で囲んだ値を読み取る(string field, string expected)
	{
		Assert.AreEqual(new Product(expected, 120), Program.ParseLine(field + ",120"));
		Assert.AreEqual(new ProductMasterImporter.ProductMaster("A1", expected, 120), ProductMasterImporter.Program.ParseLine($"\"A1\",{field},120"));
	}

	[TestMethod]
	[DataRow("りんご")]
	[DataRow("\"りんご,120")]
	[DataRow("りんご,高い")]
	[DataRow("A1,りんご,120,1")]
	public void 形式の違う行は例外になる(string line)
	{
		Assert.ThrowsExactly<FormatException>(() => Program.ParseLine(line));
		Assert.ThrowsExactly<FormatException>(() => ProductMasterImporter.Program.ParseLine(line));
	}

	[TestMethod]
	public void UTF8のCSVはBOMがあってもなくても読み取れる()
	{
		foreach (bool bom in new[] { false, true })
		{
			var encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: bom);
			byte[] csv = [.. encoding.GetPreamble(), .. encoding.GetBytes("りんご,120\r\n\r\nみかん,80\r\n")];

			CollectionAssert.AreEqual(new[] { new Product("りんご", 120), new Product("みかん", 80) }, Program.ReadProducts(new MemoryStream(csv)));
			using var reader = ProductMasterImporter.Program.OpenCsv(new MemoryStream(csv));
			Assert.AreEqual("りんご,120", reader.ReadLine());
		}
	}

	[TestMethod]
	[DataRow("utf-16")]
	[DataRow("utf-16BE")]
	[DataRow("utf-32")]
	public void UTF8以外のBOMがあるCSVは例外になる(string name)
	{
		var encoding = Encoding.GetEncoding(name);
		byte[] csv = [.. encoding.GetPreamble(), .. encoding.GetBytes("りんご,120\r\n")];

		Assert.ThrowsExactly<DecoderFallbackException>(() => Program.ReadProducts(new MemoryStream(csv)));
		using var reader = ProductMasterImporter.Program.OpenCsv(new MemoryStream(csv));
		Assert.ThrowsExactly<DecoderFallbackException>(() => reader.ReadLine());
	}

	[TestMethod]
	public void 同梱のCSVをすべて読み取れる()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "data.csv");
		Assert.HasCount(3, File.ReadLines(path).Select(Program.ParseLine).ToList());
	}
}
