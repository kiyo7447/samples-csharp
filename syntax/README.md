# C# 文法のサンプル集

C#の文法や書き方を試したコンソールアプリです。名前付き引数、`dynamic`、LINQ、文字列補間などを扱っています。

## 構成

`C4SampleConsoleApplication/` の主なファイルは次のとおりです。

- `Program.cs`: 文法のサンプル
- `C＃逆引きレシピ.cs`
- `C＃ショートプログラミング.cs`

## 環境

- .NET 10
- Entity Framework 6.5（`--db` を付けたときだけ使用）

## 使い方

```shell
dotnet run --project C4SampleConsoleApplication
```

HTTP通信のサンプルは `https://example.com/` に接続します。末尾に `-- --db` を付けると、SQL Server LocalDBに接続するサンプルも実行します。このとき、データベース `WAStorageEmulatorDb30` がなければ作成されます。
