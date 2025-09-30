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
    public class DSSanPhamController : Controller
    {
        // GET: DSSanPham
        public ActionResult Index()
        {
            Connection connection = new Connection();
            SqlConnection sqlConnection = connection.GetConnection();
            sqlConnection.Open();
            DanhSanhSanPham danhSanhSanPham = new DanhSanhSanPham();

            string sql = "select * from SanPham";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlConnection);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            foreach (DataRow row in dataTable.Rows)
            {
                SanPham sanPham = new SanPham();
                sanPham.MaSanPham = int.Parse(row["MaSP"].ToString());
                sanPham.TenSanPham = row["TenSP"].ToString();
                sanPham.DuongDan = row["DuongDan"].ToString();
                sanPham.Gia = double.Parse(row["Gia"].ToString());
                sanPham.MoTa = row["MoTa"].ToString();
                danhSanhSanPham.sanPhams.Add(sanPham);
            }
            sqlConnection.Close();
            return View(danhSanhSanPham);
        }
    }
}