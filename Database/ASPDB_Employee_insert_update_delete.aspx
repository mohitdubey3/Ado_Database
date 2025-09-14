<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ASPDB_Employee_insert_update_delete.aspx.cs" Inherits="Database.ASPDB_Employee_insert_update_delete" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table align="center">
                <caption>Employee Details</caption>
                <tr>
                    <td>Emp Id:</td>
                    <td><asp:DropDownList ID="ddleid" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddleid_SelectedIndexChanged" Width="166px" /></td>
                </tr>
 <tr>
                    <td>Emp Name:</td>
                    <td><asp:TextBox ID="txtname" runat="server" /></td>
                </tr>
 <tr>
                    <td>Emp Job:</td>
                    <td><asp:TextBox ID="txtjob" runat="server" /></td>
                </tr>
 <tr>
                    <td>Emp Salary:</td>
                    <td><asp:TextBox ID="txtsal" runat="server" /></td>
                </tr>
 <tr>
                    <td>Department Id:</td>
                    <td><asp:DropDownList ID="ddldepid" runat="server" Width="167px" /></td>
                </tr>
 <tr>
                    <td><asp:Button ID="btnupdate" runat="server" Text="Update" OnClick="btnupdate_Click" /></td>
                    <td><asp:Button ID="btndelete" runat="server" Text="Delete" OnClick="btndelete_Click" /></td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
