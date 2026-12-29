# SQL Server SQL CLR のサンプル

SQL Serverの関数とトリガーをC#で実装する、SQL CLRのサンプルです。

## 構成

`SQL_CLR/` の主なファイルは次のとおりです。

- `SqlFunctionTest.cs`: 2つの整数を足すユーザー定義関数
- `SqlTriggerTest.cs`: `Table1` の更新後の行を `Table1History` に残すトリガー
- `Table1.sql`、`Table1History.sql`: テーブル定義

## 環境

- .NET Framework 4.8（SQL CLRは現在の.NETに対応していません）
- SQL Server 2019以降

## 開き方

`SQLServer.sln` を、SQL Server Data Toolsを入れたVisual Studioで開きます。

SQL Server 2017以降では、アセンブリの署名または信頼の設定をしないと、`clr strict security` により配置できません。

関数の引数はC#の既定値では省略できないため、`SELECT dbo.SqlFunctionTest(12, 13)` のように両方を指定します。
