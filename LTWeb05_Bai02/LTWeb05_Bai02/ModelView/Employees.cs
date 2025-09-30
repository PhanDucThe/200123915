using LTWeb05_Bai02.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTWeb05_Bai02.ModelView
{
    public class Employees
    {
        public List<Employee> employees {  get; set; }
        public Employees ()
        {
            employees = new List<Employee> ();
        }
    }
}