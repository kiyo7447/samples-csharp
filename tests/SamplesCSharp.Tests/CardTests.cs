[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]

namespace SamplesCSharp.Tests;

[TestClass]
public class CardTests
{
	//番号は、決済サービスが公開しているテスト用か、桁の境界を確かめるための架空の値
	[TestMethod]
	[DataRow("4111111111111111", "VISA")]
	[DataRow("4222222222222", "VISA")]
	[DataRow("411111111111111", "invalid")]
	[DataRow("5555555555554444", "MASTER")]
	[DataRow("2220999999999999", "invalid")]
	[DataRow("2221000000000000", "MASTER")]
	[DataRow("2299990000000000", "MASTER")]
	[DataRow("2720999999999999", "MASTER")]
	[DataRow("2721000000000000", "invalid")]
	[DataRow("378282246310005", "AMEX")]
	[DataRow("30569309025904", "DINERS")]
	[DataRow("38520000023237", "DINERS")]
	[DataRow("6011111111111117", "DISCOVER")]
	[DataRow("6430000000000000", "invalid")]
	[DataRow("6440000000000000", "DISCOVER")]
	[DataRow("6500000000000000", "DISCOVER")]
	[DataRow("3530111333300000", "JCB")]
	[DataRow("213100000000000", "JCB")]
	[DataRow("180000000000000", "JCB")]
	[DataRow("4111111111111111\n", "invalid")]
	[DataRow("４１１１１１１１１１１１１１１１", "invalid")]
	[DataRow("", "invalid")]
	public void GetCreditCardType(string number, string expected) =>
		Assert.AreEqual(expected, getBrand.Program.GetCreditCardType(number));

	[TestMethod]
	[DataRow("4111111111111111", true)]
	[DataRow("4111-1111 1111-1111", true)]
	[DataRow("378282246310005", true)]
	[DataRow("30569309025904", true)]
	[DataRow("4222222222222", true)]
	[DataRow("4111111111111112", false)]
	[DataRow("1411111111111111", false)]
	[DataRow("0000000000000000000", true)]
	[DataRow("00000000000000000000", false)]
	[DataRow("000000000000", false)]
	[DataRow("abc4111111111111111", false)]
	[DataRow("", false)]
	public void IsCreditCardValid(string number, bool expected) =>
		Assert.AreEqual(expected, checkLuhn.Program.IsCreditCardValid(number));
}
