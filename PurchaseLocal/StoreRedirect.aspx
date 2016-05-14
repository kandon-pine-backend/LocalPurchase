<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StoreRedirect.aspx.vb" Inherits="PurchaseLocal.StoreRedirect" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <link href="css/dataentry.css" rel="stylesheet" type="text/css" />
    <link href="css/MoveLight.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <asp:HiddenField ID="HCluster" runat="server" /><asp:HiddenField ID="HDocID" runat="server" />
    <div class="ArRed14B" align="center">
    <br /><br />
    <br /><br />
    You can not rollback because of it's on shelf.<br /><br />
    Do you want to delete shelf ?<br /><br />
    <asp:Button ID="btYes" runat="server" Text="  Yes  " CssClass="ACTION_BUTTON_GREEN" />&nbsp;
    <asp:Button ID="btNo" runat="server" Text="  No  " CssClass="ACTION_BUTTON_Orange" />
    </div>
    
 
    
    </form>
</body>
</html>
