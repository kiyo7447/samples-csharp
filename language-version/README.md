# C# 言語バージョン別のサンプル

C#の言語バージョンごとに、追加された機能を確認するサンプルです。

## 構成

`CSharp7ConsoleApp/` の主なファイルは次のとおりです。

| ファイル | バージョン | 内容の例 |
|---|---|---|
| `Sample4.cs` | C# 4.0 | `dynamic` による動的型付け |
| `Sample5.cs` | C# 5.0 | CallerInfo属性 |
| `Sample6.cs` | C# 6.0 | `nameof` 演算子、インデックス初期化子 |
| `Sample7X.cs` | C# 7.x | タプル、`when` つきの `switch` |

## 環境

- .NET 10

## 使い方

```shell
dotnet run --project CSharp7ConsoleApp
```
