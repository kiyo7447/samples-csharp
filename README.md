# C# のサンプル集

C#の言語機能や、小さなコンソールアプリのサンプルを、1つにまとめたリポジトリです。Webアプリや通信のサンプルは [samples-dotnet](https://github.com/kiyo7447/samples-dotnet) にあります。

## 構成

| フォルダ | 内容 | 環境 | 統合元 |
|---|---|---|---|
| [`card-brand`](./card-brand) | カード番号からブランドを判定するコンソールアプリ | .NET 10 | [samples-csharp-card-brand](https://github.com/kiyo7447/samples-csharp-card-brand) |
| [`console`](./console) | MySQLへのデータ取り込みとログ出力 | .NET 10 | [samples-dotnet-console](https://github.com/kiyo7447/samples-dotnet-console) |
| [`language-version`](./language-version) | C#のバージョンごとに追加された機能 | .NET 10 | [samples-csharp-language-version](https://github.com/kiyo7447/samples-csharp-language-version) |
| [`luhn-check`](./luhn-check) | Luhnアルゴリズムによるチェックデジットの検証 | .NET 10 | [samples-csharp-luhn-check](https://github.com/kiyo7447/samples-csharp-luhn-check) |
| [`sqlserver-clr`](./sqlserver-clr) | SQL Serverの関数とトリガーをC#で実装（SQL CLR） | SQL Server Data Tools | [samples-sqlserver-clr](https://github.com/kiyo7447/samples-sqlserver-clr) |
| [`syntax`](./syntax) | C#の文法や書き方 | .NET 10 | [samples-csharp-syntax](https://github.com/kiyo7447/samples-csharp-syntax) |

## 使い方

.NET 10 SDKを入れて、リポジトリのルートで次のコマンドを実行すると、`sqlserver-clr` 以外のビルドとテストができます。

```shell
dotnet build samples-csharp.slnx
dotnet test samples-csharp.slnx
```

フォルダごとのソリューションもあります。実行方法は、各フォルダのREADMEを参照してください。`sqlserver-clr` にはVisual Studioが必要です。

## 補足

- 多くは2014〜2023年に作成したもので、2026年12月に.NET 10へ更新しました。
- MySQLとS3の接続情報は、環境変数で指定します。`syntax` のLocalDBの接続先は `App.config` で指定します。
- 統合元のコミット履歴を引き継いでいます。フォルダを移したため、コミットIDは統合元と異なります。
