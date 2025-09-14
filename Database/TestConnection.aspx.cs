using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Data.SqlClient;
namespace Database
{
    public partial class TestConnection : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void button1_Click(object sender, EventArgs e)
        {
            OdbcConnection conn = new OdbcConnection("Dsn=SqlDsn");
            conn.Open();
            Response.Write($"<script>alert('connection is {conn.State} with Sql Server using Odbc Driver.')</script>");
            conn.Close();
            Response.Write($"<script>alert('connection is {conn.State} with Sql Server using Odbc Driver.')</script>");
        }

        protected void button2_Click(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = "Provider=SqlOledb; Data Source=MYFRIEND; Database=Master; User Id=Sa; Password=123";
            //conn.ConnectionString = "Provider=SqlOledb; Data Source=MYFRIENDr; Database=Master;Integrated Security=SSPI";

            conn.Open();
            Response.Write($"<script>alert('connection is {conn.State} with Sql Server using Oledb Provider.')</script>");
            conn.Close();
            Response.Write($"<script>alert('connection is {conn.State} with Sql Server using Oledb Provider.')</script>");
        }

        protected void button3_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection();
           // conn.ConnectionString = "Data Source=MYFRIEND; Database = Master; User Id=sa; Password=123";
            conn.ConnectionString = "Data Source=MYFRIEND; Database = Master; Integrated Security=SSPI";

            conn.Open();
            Response.Write($"<script>alert('connection is {conn.State} with Sql Server using Framework Provider.')</script>");
            conn.Close();
            Response.Write($"<script>alert('connection is {conn.State} with Sql Server using Framework Provider.')</script>");
        }

        protected void button4_Click(object sender, EventArgs e)
        {
            OdbcConnection con = new OdbcConnection("DSN=ExcelDsn");
            con.Open();
           Response.Write($"<script>alert('connection is {con.State} with MS Exel using Odbc Driver.')</script>");
            con.Close();
        }

        protected void button5_Click(object sender, EventArgs e)
        {
            OleDbConnection con = new OleDbConnection("Provider=Microsoft.Ace.Oledb.12.0; Extended Properties=Excel 8.0; Data Source=D:\\Excel\\Planning.xls");
            con.Open();
             Response.Write($"<script>alert('connection is {con.State} with MS Excel using Oledb Provider')</script>");
            con.Close();
            Response.Write($"<script>alert('connection is {con.State} with MS Excel using Oledb Provider.')</script>");
        }
    }  
}
