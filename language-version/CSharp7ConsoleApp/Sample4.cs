using static System.Console;
using static CSharp7ConsoleApp.Program;

namespace CSharp7ConsoleApp
{
	/// <summary>
	/// C# 4.0
	/// https://ufcpp.net/study/csharp/ap_ver4.html
	/// </summary>
	class Sample4
	{
		internal void Run()
		{
			Log("start");
			動的型付け変数();
			Log("end");
		}

		void 動的型付け変数()
		{
			Log("start");

			//dynamicは、実行時に型が決まる
			dynamic value = 1;
			WriteLine($"{value + 1}");	//2
			value = "1";
			WriteLine($"{value + 1}");	//11

			Log("end");
		}

	}
}
