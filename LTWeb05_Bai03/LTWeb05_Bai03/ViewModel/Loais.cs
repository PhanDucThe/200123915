using LTWeb05_Bai03.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTWeb05_Bai03.ViewModel
{
    public class Loais
    {
        public List<Loai> LoaiSanPham {  get; set; }
        public Loais ()
        {
            LoaiSanPham = new List<Loai> ();
        }
    }
}