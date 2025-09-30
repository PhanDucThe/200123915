using LTWeb05_Bai03.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTWeb05_Bai03.ViewModel
{
    public class DanhSanhSanPham
    {
        public List<SanPham> sanPhams { get; set; } = new List<SanPham>();
    }
}