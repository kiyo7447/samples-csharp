using Serilog;

// ロガーの設定
Log.Logger = new LoggerConfiguration()
	.WriteTo.Console()
	.WriteTo.File("logs/app-.txt", rollingInterval: RollingInterval.Day)
	.CreateLogger();

try
{
	// 例外が発生する可能性のある処理
	throw new InvalidOperationException("サンプルの例外です");
}
catch (Exception ex)
{
	// エラーログの出力
	Log.Error(ex, "エラーが発生しました");
}
finally
{
	// 書き込み待ちのログを出力して閉じる
	Log.CloseAndFlush();
}
