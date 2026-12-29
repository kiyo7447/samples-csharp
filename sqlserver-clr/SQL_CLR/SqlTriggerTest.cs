using System.Data;
using System.Data.SqlClient;
using Microsoft.SqlServer.Server;

public partial class Triggers
{
    [Microsoft.SqlServer.Server.SqlTrigger (Name="SqlTriggerTest", Target="Table1", Event="FOR UPDATE")]
    public static void SqlTriggerTest ()
    {
        // 呼び出し元と同じ接続を使う
        using (SqlConnection con = new SqlConnection("context connection=true"))
        using (SqlCommand com = con.CreateCommand())
        {
            con.Open();
            // 更新後の行はinsertedに入る。複数行の更新でも、1行ずつ履歴に残す
            com.CommandText = "insert into [dbo].[Table1History] ([Id], [Name]) select [Id], [Name] from inserted";
            com.ExecuteNonQuery();
        }
        SqlContext.Pipe.Send("トリガーの起動");
    }
}
