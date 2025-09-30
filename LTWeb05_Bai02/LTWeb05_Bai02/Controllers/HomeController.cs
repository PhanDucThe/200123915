using LTWeb05_Bai02.Data;
using LTWeb05_Bai02.Models;
using LTWeb05_Bai02.ModelView;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb05_Bai02.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            Deparments deparments = new Deparments();
            // tao ket noi
            DatabaseConnec databaseConnec = new DatabaseConnec();
            SqlConnection sqlConnection = databaseConnec.GetConnection();
            // mo ket noi
            sqlConnection.Open();


            // viet cau lenh sql de ket noi
            string sql = "SELECT * FROM Deparment";
            SqlDataAdapter da = new SqlDataAdapter(sql, sqlConnection);

            DataTable dataTable = new DataTable();
            da.Fill(dataTable);
            foreach (DataRow dataRow in dataTable.Rows)
            {
                Deparment deparment = new Deparment();
                deparment.Id = int.Parse(dataRow["id"].ToString());
                deparment.name = dataRow["name"].ToString();
                deparments.deparments.Add(deparment);
            }
            // ket ket noi
            sqlConnection.Close();

            return View(deparments);
        }

        [HttpGet]
        public ActionResult DeparmentDetail(int id)
        {
            DatabaseConnec db = new DatabaseConnec();
            SqlConnection sqlConnection = db.GetConnection();
            sqlConnection.Open();

            string sql = string.Format("select Deparment.id, Deparment.name, count(*) as 'SoNV' from Deparment inner join Employee on Deparment.id = Employee.DepId where Deparment.id = {0} group by Deparment.id,  Deparment.name", id);
            SqlDataAdapter da = new SqlDataAdapter(sql, sqlConnection);
            DataTable dataTable = new DataTable();
            da.Fill(dataTable);
            Deparment deparment = new Deparment();
            foreach (DataRow item in dataTable.Rows)
            {
                deparment.Id = int.Parse(item["id"].ToString());
                deparment.name= item["name"].ToString();
                deparment.SoNV = int.Parse(item["SoNV"].ToString());
            }


            sqlConnection.Close();
            return View(deparment);
        }

        [HttpGet]
        public ActionResult DeparmentEmployees(int id)
        {
            DatabaseConnec db = new DatabaseConnec();
            SqlConnection sqlConnection = db.GetConnection();
            sqlConnection.Open();

            string sql = string.Format("select * from Employee where Employee.DepId = {0}", id);
            SqlDataAdapter da = new SqlDataAdapter(sql, sqlConnection);
            DataTable dataTable = new DataTable();
            da.Fill(dataTable);
            
            Employees employees = new Employees();
            foreach (DataRow item in dataTable.Rows)
            {
                Employee employee = new Employee();
                employee.Id = int.Parse(item["id"].ToString());
                employee.Name = item["Name"].ToString();
                employee.Gender = item["Gender"].ToString();
                employee.City = item["City"].ToString();
                employees.employees.Add(employee);
            }

            sqlConnection.Close();
            return View(employees);
        }
    }
}