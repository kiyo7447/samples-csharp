using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using Microsoft.SqlServer.Server;

public partial class UserDefinedFunctions
{
    [Microsoft.SqlServer.Server.SqlFunction]
    public static SqlInt32 SqlFunctionTest(SqlInt32 p1, SqlInt32 p2)
    {
        // SqlInt32は、どちらかがNULLのとき結果もNULLになる
        return p1 + p2;
    }
}
