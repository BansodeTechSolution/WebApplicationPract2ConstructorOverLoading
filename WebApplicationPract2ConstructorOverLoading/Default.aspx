<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebApplicationPract2ConstructorOverLoading.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Constructor Overloading Example</h2>
            <br />
            <asp:Label ID="lblName" runat="server" Text="Enter Name"></asp:Label>
            <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Label ID="lblAge" runat="server" Text="Enter Age"></asp:Label>
            <asp:TextBox ID="txtAge" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Button  ID="btnGenerate" runat="server" Text="Create Student" OnClick="btnGenerate_Click"/>
            <br /><br />
            <asp:Label ID="lblResult" runat="server" Font-Size="Large" ForeColor="Blue"></asp:Label>
        </div>
    </form>
</body>
</html>
