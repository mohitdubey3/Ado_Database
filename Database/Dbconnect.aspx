<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dbconnect.aspx.cs" Inherits="Database.Dbconnect" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            margin-top: 36px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="Gridviw1" runat="server" Width="1304px" />
            <asp:GridView ID="Gridviw2" runat="server" CssClass="auto-style1" Width="1508px" />

        </div>
    </form>
</body>
</html>
