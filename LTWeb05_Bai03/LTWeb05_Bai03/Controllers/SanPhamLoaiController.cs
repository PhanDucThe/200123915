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
    public class SanPhamLoaiController : Controller
    {
        // GET: SanPhamLoai
        public ActionResult Index()
        {
            Connection connection = new Connection();
            SqlConnection sqlConnection = connection.GetConnection();
            sqlConnection.Open();

            SanPham_Loai sanPhamLoai = new SanPham_Loai();

            string sql1 = "select * from Loai";
            string sql2 = "select * from SanPham";
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sql1, sqlConnection);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            foreach (DataRow row in dataTable.Rows)
            {
                Loai loai = new Loai();
                loai.Id = int.Parse(row["MaLoai"].ToString());
                loai.Name = row["TenLoai"].ToString();
                sanPhamLoai.loais.Add(loai);
            }

            SqlDataAdapter da = new SqlDataAdapter(sql2,sqlConnection);
            DataTable tb = new DataTable();
            da.Fill(tb);
            foreach (DataRow row in tb.Rows)
            {
                SanPham sanPham = new SanPham();
                sanPham.MaSanPham = int.Parse(row["MaSP"].ToString());
                sanPham.TenSanPham = row["TenSP"].ToString();
                sanPham.DuongDan = row["DuongDan"].ToString();
                sanPham.Gia = double.Parse(row["Gia"].ToString());
                sanPham.MoTa = row["MoTa"].ToString();
                sanPham.MaLoai = int.Parse(row["MaLoai"].ToString());
                sanPhamLoai.sanPhams.Add(sanPham);
            }

            sqlConnection.Close();
            return View(sanPhamLoai);
        }

        [HttpGet]
        public ActionResult findSanPhamByLoai(int id)
        {
            Connection connection = new Connection();
            SqlConnection sqlCon = connection.GetConnection();
            sqlCon.Open();

            SanPham_Loai sanPhamLoai = new SanPham_Loai();

            // Lấy danh sách loại
            string sqlLoai = "select * from Loai";
            SqlDataAdapter daLoai = new SqlDataAdapter(sqlLoai, sqlCon);
            DataTable dtLoai = new DataTable();
            daLoai.Fill(dtLoai);
            foreach (DataRow row in dtLoai.Rows)
            {
                Loai loai = new Loai();
                loai.Id = int.Parse(row["MaLoai"].ToString());
                loai.Name = row["TenLoai"].ToString();
                sanPhamLoai.loais.Add(loai);
            }

            // Lấy sản phẩm theo loại
            string sqlSP = string.Format("select * from SanPham where SanPham.MaLoai = {0}", id);
            SqlDataAdapter daSP = new SqlDataAdapter(sqlSP, sqlCon);
            DataTable dtSP = new DataTable();
            daSP.Fill(dtSP);
            foreach (DataRow dr in dtSP.Rows)
            {
                SanPham sanPham = new SanPham();
                sanPham.MaSanPham = int.Parse(dr["MaSP"].ToString());
                sanPham.TenSanPham = dr["TenSP"].ToString();
                sanPham.DuongDan = dr["DuongDan"].ToString();
                sanPham.Gia = double.Parse(dr["Gia"].ToString());
                sanPham.MoTa = dr["MoTa"].ToString();
                sanPham.MaLoai = int.Parse(dr["MaLoai"].ToString());
                sanPhamLoai.sanPhams.Add(sanPham);
            }

            sqlCon.Close();

            // Trả về lại view Index với model đúng
            return View("Index", sanPhamLoai);
        }

    }
}