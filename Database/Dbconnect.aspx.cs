using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
namespace Database
{
    public partial class Dbconnect : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(ReadCS.ASPDB);
            SqlCommand cmd = new SqlCommand("Select CustomerID,ContactName,City,PostalCode,Country,Phone From Customers;Select EmployeeID As EmpId,LastName + '' + FirstName As Name,City,PostalCode,Country,HomePhone From Employees",con);
            con.Open();
            SqlDataReader dr=cmd.ExecuteReader();
            Gridviw1.DataSource = dr;
            Gridviw1.DataBind();
            dr.NextResult();
            Gridviw2.DataSource = dr;
            Gridviw2.DataBind();
        }
    }
}