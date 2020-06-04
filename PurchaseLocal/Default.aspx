<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Default.aspx.vb" Inherits="PurchaseLocal._Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Default</title>
    <style>
        body {
            font-family: Arial, Helvetica, sans-serif;
            font-size: small;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <fieldset>
                 <legend>PO</legend>
                <a href="PurchasingList.aspx">List</a> 
                <br />
                <br />              
            </fieldset>
            <fieldset title="Application Variables">
                <legend>Application Variables</legend>
                <a href="ManageAppVariable.aspx">Manage App Variables</a><br />
                CompanyID: <%=Application("CompanyID")%><br />
                CompanyCode: <%=Application("CompanyCode")%><br />
                Server Name: <%=My.Computer.Name%><br />
                App Path: <%=HttpRuntime.AppDomainAppPath%> | App Virtual Path: <%=HttpRuntime.AppDomainAppVirtualPath%><br />               
                 Database Server Name: <%=PurchaseLocal.DBConnection.connection.ConnectionString %><br />
            </fieldset>
            <fieldset title="Application Variables" id="AppVarDiv" runat="server">
                <legend>Application Variables</legend>
            </fieldset>
            <fieldset title="Session Variables">
                <legend>Session Variables</legend>
                UserID: <%=Session("UserID")%><br />
                UserName: <%=Session("UserName")%><br />
                UserLogin: <%=Session("UserLogin")%><br />
                Division: <%=Session("Division")%><br />
                <asp:TextBox ID="txtLoginName" runat="server" Text=""></asp:TextBox>
                <asp:Button ID="btChangeUser" runat="server" Text=" Impersonate " />
            </fieldset>
            <fieldset title=" Current Connection" id="CurrConDiv" runat="server">
                <legend>Current Connection </legend>

            </fieldset>
        </div>
    </form>
</body>
</html>
