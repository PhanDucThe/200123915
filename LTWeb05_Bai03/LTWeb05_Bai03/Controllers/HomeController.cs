using LTWeb05_Bai03.Data;
using LTWeb05_Bai03.Models;
using LTWeb05_Bai03.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb05_Bai03.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            Loais loais = new Loais();
            Connection connection = new Connection();
            SqlConnection sqlConnection = connection.GetConnection();
            // mo ket noi
            sqlConnection.Open();

            // sql
            string sql = "select * from Loai";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlConnection);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            foreach(DataRow row in dataTable.Rows )
            {
                Loai loai = new Loai();
                loai.Id = int.Parse(row["MaLoai"].ToString());
                loai.Name = row["TenLoai"].ToString();
                loais.LoaiSanPham.Add(loai);
            }

            // dong ket noi
            sqlConnection.Close();

            return View(loais);
        }
    }
}