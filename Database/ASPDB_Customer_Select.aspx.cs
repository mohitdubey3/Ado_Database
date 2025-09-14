using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using System.Configuration;

using System.Data;
using System.Data.SqlClient;
namespace Database
{
    public partial class ASPDB_Customer_Select : System.Web.UI.Page
    {
        DataSet dataSet;
        int RowIndex;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["CustomerDs"] == null)
            {
                //string Constr=ConfigurationManager.ConnectionStrings["ASPDBCS"].ConnectionString;
                //SqlDataAdapter da = new SqlDataAdapter("Select Custid,Name,Balance,City,Statuss From Customerji Order By Custid", "Data Source=MYFRIEND;Database=ASPDB;User Id=Sa;Password=123");
                //SqlDataAdapter da = new SqlDataAdapter("Select Custid,Name,Balance,City,Statuss From Customerji Order By Custid", Constr);
                SqlDataAdapter da = new SqlDataAdapter("Select Custid,Name,Balance,City,Statuss From Customerji Order By Custid", ReadCS.ASPDB);
                dataSet = new DataSet();
                da.Fill(dataSet, "Customerji");
                Session["CustomerDs"] = dataSet;
                ViewState["RowIndex"] = RowIndex;
                ShowData();

            }
            else
            {
                dataSet = (DataSet)Session["CustomerDs"];
                RowIndex =(int) ViewState["RowIndex"];
            }
        }
        private void ShowData()
        {
            txtid.Text = dataSet.Tables[0].Rows[RowIndex]["Custid"].ToString();
            txtname.Text = dataSet.Tables[0].Rows[RowIndex]["Name"].ToString();
            txtbal.Text = dataSet.Tables[0].Rows[RowIndex]["Balance"].ToString();
            txtcity.Text = dataSet.Tables[0].Rows[RowIndex]["City"].ToString();
            cbstatus.Checked = (bool)dataSet.Tables[0].Rows[RowIndex]["Statuss"];
            ViewState["RowIndex"]= RowIndex;

        }
        protected void btnfirst_Click(object sender, EventArgs e)
        {
            RowIndex = 0;
            ShowData();
            ViewState["RowIndex"]= RowIndex;
        }

        protected void btnprev_Click(object sender, EventArgs e)
        {
            if (RowIndex > 0)
            {
                RowIndex -= 1;
                ShowData();
            }
            else
            {
                Response.Write("<script>alert('You are at the first record of the table')</script>");

            }
        }

        protected void btnnext_Click(object sender, EventArgs e)
        {
            if (RowIndex < dataSet.Tables[0].Rows.Count - 1)
            {
                RowIndex += 1;
                ShowData();
            }
            else
            {
                Response.Write("<script>alert('You are at the last record of the table')</script>");
            }

        }

        protected void btnlast_Click(object sender, EventArgs e)
        {
            RowIndex = dataSet.Tables[0].Rows.Count-1;
            ShowData();
        }
    }
}