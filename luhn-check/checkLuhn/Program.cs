namespace checkLuhn
{
	public static class Program
	{
		static int Main(string[] args)
		{
			if (args.Length != 1)
			{
				Console.Error.WriteLine("使い方: checkLuhn <番号>");
				return 2;
			}

			bool valid = IsCreditCardValid(args[0]);
			Console.WriteLine(valid ? "ok!" : "ng!");
			return valid ? 0 : 1;
		}

		/// <summary>
		/// カード番号のチェックデジットを、Luhnアルゴリズムで検証する
		/// </summary>
		/// <param name="cardNumber">13～19桁の番号。空白とハイフンで区切ってもよい</param>
		public static bool IsCreditCardValid(string cardNumber)
		{
			int count = 0;
			int total = 0;

			//右端から数えて偶数番目の数字を2倍し、9を超えたら9を引いて合計する
			for (int i = cardNumber.Length - 1; i >= 0; i--)
			{
				char c = cardNumber[i];
				if (c is ' ' or '-')
					continue;
				if (!char.IsAsciiDigit(c))
					return false;

				int digit = c - '0';
				if (++count % 2 == 0)
				{
					digit *= 2;
					if (digit > 9)
						digit -= 9;
				}
				total += digit;
			}

			return count is >= 13 and <= 19 && total % 10 == 0;
		}
	}
}
