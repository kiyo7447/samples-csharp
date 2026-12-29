# C# のサンプル集

C#の言語機能や、小さなコンソールアプリのサンプルを、1つにまとめたリポジトリです。Webアプリや通信のサンプルは [samples-dotnet](https://github.com/kiyo7447/samples-dotnet) にあります。

## 構成

| フォルダ | 内容 | 環境 | 統合元 |
|---|---|---|---|
| [`card-brand`](./card-brand) | カード番号からブランドを判定するコンソールアプリ | .NET Framework 4.5 | [samples-csharp-card-brand](https://github.com/kiyo7447/samples-csharp-card-brand) |
| [`console`](./console) | MySQLへのデータ取り込みとログ出力 | .NET 6 | [samples-dotnet-console](https://github.com/kiyo7447/samples-dotnet-console) |
| [`language-version`](./language-version) | C#のバージョンごとに追加された機能 | .NET Framework 4.8 | [samples-csharp-language-version](https://github.com/kiyo7447/samples-csharp-language-version) |
| [`luhn-check`](./luhn-check) | Luhnアルゴリズムによるチェックデジットの検証 | .NET Framework 4.5 | [samples-csharp-luhn-check](https://github.com/kiyo7447/samples-csharp-luhn-check) |
| [`sqlserver-clr`](./sqlserver-clr) | SQL Serverの関数とトリガーをC#で実装（SQL CLR） | SQL Server Data Tools | [samples-sqlserver-clr](https://github.com/kiyo7447/samples-sqlserver-clr) |
| [`syntax`](./syntax) | C#の文法や書き方 | .NET Framework 4.6.1 | [samples-csharp-syntax](https://github.com/kiyo7447/samples-csharp-syntax) |

## 使い方

フォルダごとに独立したソリューションです。開き方や実行方法は、各フォルダのREADMEを参照してください。

## 補足

- 作成当時のバージョンのままです。サポートが終了した.NETも含むため、学習用としてご利用ください。
- 接続文字列などの設定は、自分の環境に合わせて変更してください。
- 統合元のコミット履歴を引き継いでいます。フォルダを移したため、コミットIDは統合元と異なります。
