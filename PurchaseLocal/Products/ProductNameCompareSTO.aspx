<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ProductNameCompareSTO.aspx.vb" Inherits="PurchaseLocal.ProductNameCompareSTO" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <link rel="stylesheet" type="text/css" href="../CSS/dataentry.css"/>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    <table width='100%' border='1' cellspacing='0' cellpadding='0' class='DETAIL_TABLE' >
    <tr><td>ชื่ออะไหล่ :<asp:TextBox ID="TextBox3" runat="server"></asp:TextBox><asp:Button ID="Button2" runat="server" CssClass="ACTION_BUTTON_MID" Text="Search" /></td>
    <td align="right"><asp:Button ID="btUpdateStatus" CssClass="ACTION_BUTTON_GREEN" runat="server" Text="Save" /></td></tr>
    </table>
        
       
        <asp:Repeater ID="rpt" runat="server">
        <HeaderTemplate>
        <table width='100%' border='1' cellspacing='0' cellpadding='0' class='DETAIL_TABLE'>
          <tr>
            <th align='center' width="30">No.</th>
            <th align='center'>PIM</th>
            <th align='center'></th>
            <th align='center'>PINE</th>
            <th align='center'>% Match</th>
          </tr>
        </HeaderTemplate>        
        <ItemTemplate>
            <tr <asp:Literal ID="litRowCSS" runat="server"></asp:Literal>>
                <td align='center'><asp:Literal ID="litNo" runat="server"></asp:Literal></td>
                <td><asp:Literal ID="litPimProductNameShow" runat="server"></asp:Literal></td>
                <td align='rigth'>&nbsp;<asp:CheckBox ID="chk" runat="server" /></td>
                 <td><asp:Literal ID="litPineProductNameShow" runat="server"></asp:Literal></td>
                <td align='center'><asp:Literal ID="litPercentMatch" runat="server"></asp:Literal><asp:HiddenField ID="HPimProductID" runat="server" />
                <asp:HiddenField ID="HPimProductNameTrim" runat="server" />
                <asp:HiddenField ID="HPineProductNameTrim" runat="server" />
                </td>
              </tr>
        </ItemTemplate>         
        <FooterTemplate></table></FooterTemplate>
        </asp:Repeater>
        


  

    </div>
    </form>
</body>
</html>
