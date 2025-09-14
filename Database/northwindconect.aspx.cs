using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data.SqlClient;
namespace Database
{
    public partial class northwindconect : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=MYFRIEND; Database=mohitfdb; User Id=Sa; Password=123");
            SqlCommand cmd = new SqlCommand("select * from student", con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            StringBuilder sb = new StringBuilder();
            sb.Append("<table border='1' align='center'>");
            sb.Append("<caption>Customer Details</caption>");
            sb.Append("<tr>");
            for (int i = 0; i < dr.FieldCount; i++)
            {
                sb.Append("<th>");
                sb.Append(dr.GetName(i));
                sb.Append("</th>");

            }


            sb.Append("</tr>");
            while (dr.Read())
            {
                sb.Append("<tr>");
                for (int i = 0; i < dr.FieldCount; i++)
                {
                    sb.Append("<td>" + dr[i] + "</td>");
                }
                sb.Append("</tr>");
            }
                sb.Append("</table>");
                con.Close();
                Response.Write(sb);
            
        }
    }
}