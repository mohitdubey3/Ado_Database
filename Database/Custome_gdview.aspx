<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Custome_gdview.aspx.cs" Inherits="Database.Custome_gdview" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="gvcust" runat="server" AllowPaging="True" BackColor="Cyan" PageSize="5" OnPageIndexChanging="gvcust_PageIndexChanging" OnSelectedIndexChanged="gvcust_SelectedIndexChanged" >
                <PagerSettings FirstPageText="First" LastPageText="Last" Mode="NextPreviousFirstLast" NextPageText="Next" PreviousPageText="Prev" />
            </asp:GridView>
        </div>
    </form>
</body>
</html>
