<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TestConnection.aspx.cs" Inherits="Database.TestConnection" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Button ID="button1" runat="server" Text="Connect with Sql Server by using Odbc Driver" Height="30px" OnClick="button1_Click" Width="450px" /><br />
            <asp:Button ID="button2" runat="server" Text="Connect with Sql Server by using Oledb Provider" Height="30px" OnClick="button2_Click" Width="450px" /><br />
            <asp:Button ID="button3" runat="server" Text="Connect with Sql Server by using SqlClient Provider" Height="30px" OnClick="button3_Click" Width="450px" /><br />
            <asp:Button ID="button4" runat="server" Text="Connect with Microsoft Excel by using Odbc Driver" Height="30px" OnClick="button4_Click" Width="450px" /><br />
            <asp:Button ID="button5" runat="server" Text="Connect with Microsoft Excel by using Oledb Provider" Height="30px" Width="450px" OnClick="button5_Click" /><br />
            <asp:Button ID="button6" runat="server" Text="Connect with Oracle by using Odbc Driver" Height="30px" Width="450px" /><br />






        </div>
    </form>
</body>
</html>
