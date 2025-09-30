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
    public class TimKiemSanPhamController : Controller
    {
        // GET: TimKiemSanPham
        public ActionResult Index()
        {
            Connection connection = new Connection();
            SqlConnection sqlConnection = connection.GetConnection();
            sqlConnection.Open();

            string sql = "select * from SanPham";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlConnection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            DanhSanhSanPham danhSanhSanPham = new DanhSanhSanPham();
            foreach (DataRow dr in dt.Rows)
            {
                SanPham sanPham = new SanPham();
                sanPham.MaSanPham = int.Parse(dr["MaSP"].ToString());
                sanPham.TenSanPham = dr["TenSP"].ToString();
                sanPham.DuongDan = dr["DuongDan"].ToString();
                sanPham.Gia = double.Parse(dr["Gia"].ToString());
                sanPham.MoTa = dr["MoTa"].ToString();
                sanPham.MaLoai = int.Parse(dr["MaLoai"].ToString());
                danhSanhSanPham.sanPhams.Add(sanPham);
            }


            sqlConnection.Close();
            return View(danhSanhSanPham);
        }

        [HttpGet]
        public ActionResult Search(string keyword)
        {
            Connection connection = new Connection();
            SqlConnection sqlConnection = connection.GetConnection();
            sqlConnection.Open();

            string sql = "SELECT * FROM SanPham WHERE TenSP LIKE @keyword";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlConnection);
            adapter.SelectCommand.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

            DataTable dt = new DataTable();
            adapter.Fill(dt);

            DanhSanhSanPham danhSanhSanPham = new DanhSanhSanPham();
            foreach (DataRow dr in dt.Rows)
            {
                SanPham sanPham = new SanPham
                {
                    MaSanPham = int.Parse(dr["MaSP"].ToString()),
                    TenSanPham = dr["TenSP"].ToString(),
                    DuongDan = dr["DuongDan"].ToString(),
                    Gia = double.Parse(dr["Gia"].ToString()),
                    MoTa = dr["MoTa"].ToString(),
                    MaLoai = int.Parse(dr["MaLoai"].ToString())
                };
                danhSanhSanPham.sanPhams.Add(sanPham);
            }

            sqlConnection.Close();
            return View("Index", danhSanhSanPham);
        }

    }
}