# .NET コンソールアプリのサンプル集

.NET 10で、MySQLへのデータ取り込みとログ出力を試したコンソールアプリのサンプル集です。

## 構成

| フォルダ | 内容 |
|---|---|
| [`BatchInsertMySQLConsoleApp`](./BatchInsertMySQLConsoleApp) | CSVファイルを読み込み、MySQLにまとめて挿入する |
| [`S32MySQLConsoleApp`](./S32MySQLConsoleApp) | Amazon S3上のCSVファイルをMySQLに取り込む |
| [`LoggingConsoleApp`](./LoggingConsoleApp) | `Microsoft.Extensions.Logging` でエラーログを出力する |
| [`SeriLogConsoleApp`](./SeriLogConsoleApp) | Serilogでエラーログを出力する |

## 環境

- .NET 10

## 使い方

ログ出力の2つは、そのまま実行できます。ログは、実行したフォルダの `logs/` に出力されます。

```shell
dotnet run --project LoggingConsoleApp
dotnet run --project SeriLogConsoleApp
```

MySQLを使う2つは、環境変数で接続先を指定します。テーブル定義は各フォルダのREADMEを参照してください。

| 環境変数 | 内容 | 使うサンプル |
|---|---|---|
| `MYSQL_CONNECTION_STRING` | MySQLの接続文字列 | 両方 |
| `S3_BUCKET_NAME` | `product_master.csv` を置いたバケット | `S32MySQLConsoleApp` |
