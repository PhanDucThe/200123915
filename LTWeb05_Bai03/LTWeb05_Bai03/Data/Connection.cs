using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace LTWeb05_Bai03.Data
{
    public class Connection
    {
        private string connection = "Data Source=DUC-THE\\SQLEXPRESS1; Initial Catalog=QL_DTDD1; Integrated Security=True;";

        // mo ket noi
        public SqlConnection GetConnection ()
        {
            SqlConnection conn = new SqlConnection (connection);
            return conn;
        }

    }
}