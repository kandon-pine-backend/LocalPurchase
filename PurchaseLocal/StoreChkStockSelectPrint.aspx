<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StoreChkStockSelectPrint.aspx.vb" Inherits="PurchaseLocal.StoreChkStockSelectPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
   <title>Check Stock</title>
    <link href="css/dataentry.css" rel="stylesheet" type="text/css" />
    <link href="css/MoveLight.css" rel="stylesheet" type="text/css" />  
</head>
<body>
    <form id="form1" runat="server">
    <table border="0" width="100%" cellspacing="0" cellpadding="5" class="ArBlack12B">
    <tr><td align="right" width="150">ตรวจประจำเดือน:</td><td><asp:Literal ID="litMonth" runat="server"></asp:Literal> <asp:Literal ID="litYear" runat="server"></asp:Literal></td><td></td></tr>
    <tr><td align="right">รายละเอียด:</td><td><asp:Literal ID="litDetail" runat="server"></asp:Literal> </td><td></td></tr>
    <tr><td align="right">เช๊คสต๊อกวันที่:</td><td><asp:Literal ID="litChkDate" runat="server"></asp:Literal></td><td></td></tr>
    </table>
                                        <table border="1" width="100%" cellspacing="0" cellpadding="0" >
                                         <tr align="center" class="ArBlack12B" >
                                           <td width="50">ลำดับ</td>
                                           <td>ชื่ออะไหล่</td>
                                           <td width="150">Shelf</td>
                                           <td width="50">Min</td>
                                           <td width="50" >Max</td>
                                           <td>ยอดปัจจุบัน</td>
                                           <td>ยอดคงเหลือ</td>
                                          </tr>
                                         <asp:Literal ID="litRows" runat="server"></asp:Literal>
                                        </table>   
    <asp:HiddenField ID="HMode" runat="server" />
    <asp:HiddenField ID="HID" runat="server" />
    <asp:HiddenField ID="HItemNo" runat="server" />
    Print Date : <asp:Literal ID="litPrintDate" runat="server" ></asp:Literal>
    <asp:Literal ID="litID" runat="server" Visible="false"></asp:Literal><asp:Literal ID="litItemNo" runat="server" Visible="false"></asp:Literal>
    
    </form>
</body>
</html>
