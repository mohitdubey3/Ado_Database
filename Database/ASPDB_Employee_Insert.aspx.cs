using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
namespace Database
{
    public partial class ASPDB_Employee_Insert : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader reader;
        protected void Page_Load(object sender, EventArgs e)
        {
            //con = new SqlConnection("Data Source=MYFRIEND; User Id=Sa; Password=123; Database=ASPDB");
            con = new SqlConnection(ReadCS.ASPDB);
            cmd = new SqlCommand();
            cmd.Connection = con;
            if (!IsPostBack)
            {
                LoadDept();
                txtName.Focus();
            }
        }
        private void LoadDept()
        {
            cmd.CommandText = "Select Did,Dname From Department Order by Did";
            con.Open();
            reader = cmd.ExecuteReader();
            ddlDept.DataSource = reader;
            ddlDept.DataTextField = "Dname";
            ddlDept.DataValueField = "Did";
            ddlDept.DataBind();
            ddlDept.Items.Insert(0, "-Select Department-");
            con.Close();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtid.Text = txtName.Text = txtJob.Text = txtSal.Text = "";
            ddlDept.SelectedIndex = 0;
            txtName.Focus();
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            if (ddlDept.SelectedIndex > 0)
            {
                cmd.CommandText = $"Insert into Employee Values('{txtName.Text}','{txtJob.Text}',{txtSal.Text},{ddlDept.SelectedValue})";
               // check correct or not=> Response.Write(cmd.CommandText);
               con.Open();
                if(cmd.ExecuteNonQuery()>0)
                { cmd.CommandText = "Select * From Employee";
                txtid.Text=cmd.ExecuteScalar().ToString();
                }
                else
                {
                Response.Write("<script>alert('Failed to Insert Record.')</script>");

                }
                con.Close();
            }
            else
            {
                Response.Write("<script>alert('Please chose a Department to insert.')</script>");
            }
        }
    }
}