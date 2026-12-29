using Microsoft.Extensions.Logging;

// ロガーの設定
// usingで破棄すると、書き込み待ちのログがファイルに出力される
using var loggerFactory = LoggerFactory.Create(builder =>
{
	builder
		.AddConsole()
		.AddFile("logs/app-{Date}.txt", isJson: false)
		.SetMinimumLevel(LogLevel.Error);
});
ILogger logger = loggerFactory.CreateLogger<Program>();

try
{
	// 例外が発生する可能性のある処理
	throw new InvalidOperationException("サンプルの例外です");
}
catch (Exception ex)
{
	// エラーログの出力
	logger.LogError(ex, "エラーが発生しました");
}
