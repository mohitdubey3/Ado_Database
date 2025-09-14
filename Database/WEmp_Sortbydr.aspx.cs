using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace Database
{
    public partial class WEmp_Sortbydr : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ReadCS.ASPDB);
            SqlCommand cmd=new SqlCommand("Select Custid,Name,City,Balance,Statuss from Customerji Order By Custid",conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            gvEmployee.DataSource = reader;
            gvEmployee.DataBind();
            conn.Close();
        }
    }
}