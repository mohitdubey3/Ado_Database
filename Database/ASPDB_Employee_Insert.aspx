<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ASPDB_Employee_Insert.aspx.cs" Inherits="Database.ASPDB_Employee_Insert" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
       
        .auto-style2 {
            margin-left: 86px;
            border-radius:30px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table align="center">
                <caption>Employee Details</caption>
                <tr>
                    <td>Emp Id:</td>
                    <td><asp:TextBox ID="txtid" runat="server" ReadOnly="true"></asp:TextBox></td>
                </tr>
                <tr>
                    <td>Emp Name:</td>
                    <td>
                        <asp:TextBox ID="txtName" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>Emp Job:</td>
                    <td>
                        <asp:TextBox ID="txtJob" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>Emp Salary:</td>
                    <td>
                        <asp:TextBox ID="txtSal" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>Department Id:</td>
                    <td>
                        <asp:DropDownList ID="ddlDept" runat="server" Height="19px" Width="170px" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Button ID="btnInsert" runat="server" Text="Insert" Width="65" OnClick="btnInsert_Click" />
                        <asp:Button ID="btnReset" runat="server" Text="Reset" Width="65" CssClass="auto-style2" OnClick="btnReset_Click" />

                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
