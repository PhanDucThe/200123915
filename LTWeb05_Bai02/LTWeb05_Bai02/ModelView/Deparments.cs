using LTWeb05_Bai02.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTWeb05_Bai02.ModelView
{
    public class Deparments
    {
        public List<Deparment> deparments {  get; set; }
        public Deparments ()
        {
            deparments = new List<Deparment> ();
        }

    }
}