<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StoreChkStockSelectInsert.aspx.vb" Inherits="PurchaseLocal.StoreChkStockSelectInsert" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
   <title>Check Stock</title>
    <link href="css/dataentry.css" rel="stylesheet" type="text/css" />
    <link href="css/MoveLight.css" rel="stylesheet" type="text/css" />
 

    <script src="script/script.js" type="text/javascript"></script>

    <script src="script/popup-windows.js" type="text/javascript"></script>

    <link href="css/popup.css" rel="stylesheet" type="text/css" />
     
</head>
<body>
    <form id="form1" runat="server">
    <div  align="center">
     <br /><br /><br /> 
     <asp:Literal ID="litMsg" runat="server"></asp:Literal>
    </div> 
   
    <div  align="center">
    <br /> 
    <asp:Button ID="btAddAgian" runat="server" Text="  Add Agian  " 
             CssClass="ACTION_BUTTON_MID" />&nbsp;
    <asp:Button ID="btGotoView" runat="server" Text="  Go to view  " 
             CssClass="ACTION_BUTTON_GREEN" />
    </div>
  
    <asp:HiddenField ID="HMode" runat="server" />
    <asp:HiddenField ID="HID" runat="server" />
    <asp:HiddenField ID="HItemNo" runat="server" />
    <asp:HiddenField ID="HPrevPage" runat="server" />
    </form>
</body>
</html>
