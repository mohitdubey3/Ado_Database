<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ASPDB_Customer_Select.aspx.cs" Inherits="Database.ASPDB_Customer_Select" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table align="center">
                <caption>Customer Details:</caption>
                <tr>
                    <td>Customer Id:</td>
                    <td><asp:TextBox ID="txtid" runat="server" /></td>
                </tr>
                <tr>
                    <td>Customer Name:</td>
                    <td><asp:TextBox ID="txtname" runat="server" /></td>
                </tr>
                <tr>
                    <td>Customer City:</td>
                    <td><asp:TextBox ID="txtcity" runat="server" /></td>
                </tr>
                <tr>
                    <td>Customer Balance:</td>
                    <td><asp:TextBox ID="txtbal" runat="server" /></td>
                </tr>

                <tr>
                    <td>Customer Status:</td>
                    <td><asp:CheckBox ID="cbstatus" runat="server" /></td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                    <asp:Button ID="btnfirst" runat="server" Text="First" Width="50" OnClick="btnfirst_Click" />
                    <asp:Button ID="btnprev" runat="server" Text="Prev" Width="50" OnClick="btnprev_Click" />
                    <asp:Button ID="btnnext" runat="server" Text="Next" Width="50" OnClick="btnnext_Click" />
                    <asp:Button ID="btnlast" runat="server" Text="Last" Width="50" OnClick="btnlast_Click" />
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
