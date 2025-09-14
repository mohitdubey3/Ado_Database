using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
namespace Database
{
    public partial class Emp_Sort : System.Web.UI.Page
    {
        DataSet ds;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["EmpDS"] == null)
            {
                SqlDataAdapter da = new SqlDataAdapter("Select Custid,Name,City,Balance,Statuss from Customerji Order By Custid Asc", ReadCS.ASPDB);
                ds = new DataSet(); // slower than datareader
                da.Fill(ds, "Customerji");
                Session["EmpDS"] = ds; // Fixed case sensitivity issue (was "EmpDs")
                ViewState["SortOrder"] = "Custid Asc"; // Corrected initial sort order
                gvEmp.DataSource = ds;
                gvEmp.DataBind();
            }
            else
            {
                ds = (DataSet)Session["EmpDS"];
            }
        }

        protected void gvEmp_Sorting(object sender, GridViewSortEventArgs e)
        {
            string currentSortOrder = ViewState["SortOrder"]?.ToString() ?? string.Empty;
            string[] sarr = currentSortOrder.Split(' ');

            if (sarr.Length == 2 && sarr[0] == e.SortExpression)
            {
                // Toggle sort direction
                ViewState["SortOrder"] = sarr[1] == "Asc" ? $"{e.SortExpression} Desc" : $"{e.SortExpression} Asc";
            }
            else
            {
                // Default to ascending if a new column is sorted
                ViewState["SortOrder"] = $"{e.SortExpression} Asc";
            }

            DataView dv = ds.Tables["Customerji"].DefaultView;
            dv.Sort = ViewState["SortOrder"].ToString();
            gvEmp.DataSource = dv;
            gvEmp.DataBind();
        }
    }
}