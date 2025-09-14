<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WEmp_Sortbydr.aspx.cs" Inherits="Database.WEmp_Sortbydr" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
                        <asp:GridView ID="gvEmployee" runat="server" Caption="Customer Detail" HorizontalAlign="Center" AutoGenerateColumns="True"/>
            <Columns>
                <asp:BoundField runat="server" DataField="Custid" Headertext="ID" />
            </Columns>
        </div>
    </form>
</body>
</html>