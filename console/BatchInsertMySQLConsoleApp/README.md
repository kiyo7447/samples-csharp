# MySQLへの一括挿入

CSVファイルを読み取り、最大1,000行を1つのINSERT文にまとめてMySQLに挿入します。途中で失敗したときは、全件を取り消します。

CSVの文字コードはUTF-8です。それ以外の文字コードで保存したファイルは、エラーになります。列より長い値も、MySQLの設定に関係なくエラーにします。取り消しには、トランザクションに対応したInnoDBのテーブルが必要です。

## テーブル

```sql
CREATE TABLE products (name VARCHAR(100) NOT NULL, price INT NOT NULL) ENGINE=InnoDB;
```

## 使い方

環境変数 `MYSQL_CONNECTION_STRING` に接続文字列を設定して実行します。ファイル名を省略すると、同梱の `data.csv` を使います。

```shell
dotnet run -- data.csv
```
