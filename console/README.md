# .NET コンソールアプリのサンプル集

.NET 6で、MySQLへのデータ取り込みとログ出力を試したコンソールアプリのサンプル集です。

## 構成

| フォルダ | 内容 |
|---|---|
| [`BatchInsertMySQLConsoleApp`](./BatchInsertMySQLConsoleApp) | CSVファイルを読み込み、MySQLにまとめて挿入する |
| [`S32MySQLConsoleApp`](./S32MySQLConsoleApp) | Amazon S3上のCSVファイルをMySQLに取り込む |
| [`LoggingConsoleApp`](./LoggingConsoleApp) | `Microsoft.Extensions.Logging` でエラーログを出力する |
| [`SeriLogConsoleApp`](./SeriLogConsoleApp) | Serilogでエラーログを出力する |

## 環境

- .NET 6

## 注意

データベースやS3の接続情報は仮の値です。実行する前に、自分の環境に合わせて変更してください。
