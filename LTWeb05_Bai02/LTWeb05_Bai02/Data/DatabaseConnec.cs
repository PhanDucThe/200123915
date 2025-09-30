using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace LTWeb05_Bai02.Data
{
    public class DatabaseConnec
    {
        // chuỗi kết nối
        private string connection = "Data Source=DUC-THE\\SQLEXPRESS1; Initial Catalog=QL_NS; Integrated Security=True;";

        public SqlConnection GetConnection()
        {
            SqlConnection sqlConnection = new SqlConnection(connection);
            return sqlConnection;
        }
    }
}