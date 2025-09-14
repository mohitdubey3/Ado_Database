<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Emp_Sort.aspx.cs" Inherits="Database.Emp_Sort" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="gvEmp" runat="server" AllowSorting="True" OnSorting="gvEmp_Sorting" />
        </div>
    </form>
</body>
</html>
