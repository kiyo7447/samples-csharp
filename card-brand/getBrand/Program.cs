using System.Text.RegularExpressions;

namespace getBrand
{
	public static partial class Program
	{
		static int Main(string[] args)
		{
			if (args.Length != 1)
			{
				Console.Error.WriteLine("使い方: getBrand <カード番号>");
				return 2;
			}
			Console.WriteLine(GetCreditCardType(args[0]));
			return 0;
		}

		//パターンはコンパイル時にコードへ変換する（GeneratedRegex）
		//末尾の\zは、$と違って改行を許さない

		//American Express
		//34、37で始まる15桁の数字
		[GeneratedRegex(@"^3[47][0-9]{13}\z")]
		private static partial Regex AmericanExpress { get; }

		//Diners Club
		//300～305、36、38で始まる14桁の数字
		[GeneratedRegex(@"^3(?:0[0-5]|[68][0-9])[0-9]{11}\z")]
		private static partial Regex DinersClub { get; }

		//Discover Card
		//6011、644～649、65で始まる16桁の数字
		[GeneratedRegex(@"^6(?:011|4[4-9][0-9]|5[0-9]{2})[0-9]{12}\z")]
		private static partial Regex Discover { get; }

		//JCB
		//2131、1800で始まる15桁の数字
		//35で始まる16桁の数字
		[GeneratedRegex(@"^(?:2131|1800|35[0-9]{3})[0-9]{11}\z")]
		private static partial Regex Jcb { get; }

		//MasterCard
		//51～55、2221～2720で始まる16桁の数字
		[GeneratedRegex(@"^(?:5[1-5][0-9]{2}|222[1-9]|22[3-9][0-9]|2[3-6][0-9]{2}|27[01][0-9]|2720)[0-9]{12}\z")]
		private static partial Regex MasterCard { get; }

		//VISA
		//4で始まる16桁または13桁の数字
		[GeneratedRegex(@"^4[0-9]{12}(?:[0-9]{3})?\z")]
		private static partial Regex Visa { get; }

		public static string GetCreditCardType(string creditCardNumber) => creditCardNumber switch
		{
			_ when Visa.IsMatch(creditCardNumber) => "VISA",
			_ when MasterCard.IsMatch(creditCardNumber) => "MASTER",
			_ when AmericanExpress.IsMatch(creditCardNumber) => "AMEX",
			_ when DinersClub.IsMatch(creditCardNumber) => "DINERS",
			_ when Discover.IsMatch(creditCardNumber) => "DISCOVER",
			_ when Jcb.IsMatch(creditCardNumber) => "JCB",
			_ => "invalid"
		};
	}
}
