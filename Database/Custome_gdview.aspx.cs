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
    public partial class Custome_gdview : System.Web.UI.Page
    {
        DataSet ds;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Customerds"] == null)
            {
                SqlDataAdapter da = new SqlDataAdapter("Select * From Customerji", ReadCS.ASPDB);
                ds = new DataSet();
                da.Fill(ds, "Customer");
                Session["Customerds"] = ds;
                Showdata();
            }
            else
            {
                ds = (DataSet)Session["Customerds"];
            }
        }
        private void Showdata()
        {
            gvcust.DataSource = ds;
            gvcust.DataBind();
        }

        protected void gvcust_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvcust.PageIndex = e.NewPageIndex;
            Showdata() ;
        }

        protected void gvcust_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}