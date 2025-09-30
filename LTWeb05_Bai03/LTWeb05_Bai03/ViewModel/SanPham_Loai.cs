using LTWeb05_Bai03.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTWeb05_Bai03.ViewModel
{
    public class SanPham_Loai
    {
        public List<Loai> loais {  get; set; } = new List<Loai>();
        public List<SanPham> sanPhams { get; set; } = new List<SanPham>();
    }
}