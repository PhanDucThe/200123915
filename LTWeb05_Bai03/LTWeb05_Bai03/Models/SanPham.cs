using Antlr.Runtime.Tree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTWeb05_Bai03.Models
{
    public class SanPham
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string DuongDan {  get; set; }
        public double Gia {  get; set; }
        public string MoTa { get; set; }

        public int MaLoai { get; set; }
    }
}