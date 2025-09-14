using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
namespace Database
{
    public partial class ASPDB_Employee_insert_update_delete : System.Web.UI.Page
    {
        SqlConnection connection;
        SqlCommand command;
        SqlDataReader reader;
        protected void Page_Load(object sender, EventArgs e)
        {
            connection = new SqlConnection(ReadCS.ASPDB);
            command = new SqlCommand();
            command.Connection = connection;
            if (!IsPostBack)
            {
                LoadEmp();
                LoadDept();
                ddleid.Focus();
            }
        }
        private void LoadEmp()
        {
            command.CommandText = "Select Eid From Employee Order By Eid";
            connection.Open();
            reader = command.ExecuteReader();
            ddleid.DataSource = reader;
            ddleid.DataTextField = "Eid";
            ddleid.DataValueField = "Eid";
            ddleid.DataBind();
            ddleid.Items.Insert(0, "-Select Employee_");
            connection.Close();
        }
         private void LoadDept()
        {
            command.CommandText = "Select Did From Department Order By Did";
            connection.Open();
            reader = command.ExecuteReader();
            ddldepid.DataSource = reader;
            ddldepid.DataTextField = "Did";
            ddldepid.DataValueField = "Did";
            ddldepid.DataBind();
            ddldepid.Items.Insert(0, "-Select Department_");
            connection.Close();
        }

        protected void ddleid_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddleid.SelectedIndex > 0)
            {
                command.CommandText = "Select Ename,Job,Salary,Did From Employee Where Eid=" + ddleid.SelectedValue;
                connection.Open();
                reader = command.ExecuteReader();
                if (reader.Read())
                {
                    txtname.Text = reader["Ename"].ToString();
                    txtjob.Text = reader["Job"].ToString();
                    txtsal.Text = reader["Salary"].ToString();
                    ddldepid.SelectedValue = reader["Did"].ToString();
                    connection.Close();
               }
                else
                {
                        Response.Write("<script>alert('Selected record is not available in the table')</script>");
                    ddldepid.SelectedIndex = 0;
                    txtname.Text=txtjob.Text=txtsal.Text="";
                    connection.Close();
                    LoadEmp();
                    ddleid.Focus();
                }
            }
            else
            {
                ddldepid.SelectedIndex = 0;
                txtname.Text = txtjob.Text = txtsal.Text = "";
            }
        }

        protected void btnupdate_Click(object sender, EventArgs e)
        {
            if (ddleid.SelectedIndex > 0)
            {
                if(ddldepid.SelectedIndex > 0)
                { command.CommandText=$"Update Employee Set Ename='{txtname.Text}',Job='{txtjob.Text}',Salary={txtsal.Text},Did={ddldepid.SelectedValue} Where Eid={ddleid.SelectedValue}";
                    //Response.Write(command.CommandText);
                    connection.Open();
                    if (command.ExecuteNonQuery() > 0)
                    {
                        Response.Write("<script>alert('Record Updated in the table')</script>");
                    }
                    else
                    {
                          Response.Write("<script>alert('Failed to update the record.')</script>");

                    }
                    connection.Close() ;
                }
                else
                {
                Response.Write("<script>alert('Please choose a department to update.')</script>");

                }
            }
            else
            {
                Response.Write("<script>alert('Please choose an Employee to update.')</script>");
            }
        }

        protected void btndelete_Click(object sender, EventArgs e)
        {
            if (ddleid.SelectedIndex > 0)
            {
                command.CommandText = "Delete From Employee Where Eid=" + ddleid.SelectedValue;
                connection.Open();
                if(command.ExecuteNonQuery() > 0)
                {
                Response.Write("<script>alert('Record deleted from the table.')</script>");
                    txtname.Text = txtjob.Text = txtsal.Text = "";
                    ddldepid.SelectedIndex = 0;
                    connection.Close();
                    LoadEmp();
                    ddleid.Focus();
                }
                else
                {
                Response.Write("<script>alert('Failed to delete record from the table.')</script>");
                connection.Close();
                }
            }
            else
            {    
                Response.Write("<script>alert('Please choose an employee to delete.')</script>");

            }

        }
    }
}