<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StoreChkStockRemainView.aspx.vb" Inherits="PurchaseLocal.StoreChkStockRemainView" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
   <title>Check Stock</title>
    <link href="css/dataentry.css" rel="stylesheet" type="text/css" />
    <link href="css/MoveLight.css" rel="stylesheet" type="text/css" />    
    <script type="text/javascript" language="javascript">
    function convertEnterToTab() {
      if(event.keyCode==13) {
        event.keyCode = 9;
      }
    }         
  </script> 
</head>
<body>
    <form id="form1" runat="server">
    <table border="0" bgcolor="#800000" width="100%" cellspacing="1">
        <tr>
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Check Stock&nbsp;</strong></big></big></em></font>
            </td>
            <td style="text-align: right;">
                 <asp:Button ID="btBack" runat="server" CssClass="ACTION_BUTTON_MID" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="<< Back " />
                 &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
        </tr>
        <tr>
            <td bgcolor="#808000">
                <font color="#00FFFF">&nbsp;Mode : Entry</font>
            </td>
            <td align="right" bgcolor="#808000">
            <table  border="0" cellpadding="0" cellspacing="0" width="100%">
            <tr>
            <td align="right"></td>
            <td align="right" Width="50"></td>
            <td align="right" >
                &nbsp;&nbsp; 
                &nbsp;&nbsp;</td>
            </tr>
            </table>
                                
            </td>
        </tr>
    </table>
    <div>
  <table width="100%" border="0" cellspacing="0" cellpadding="3"class="DETAIL_TABLE_NOWIDTH"  >
   <tr class='BG_LightRed2'>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold' width="120">Month : &nbsp;</td>
    <td ><asp:Literal ID="litMonth" runat="server"></asp:Literal></td>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold'>Year : &nbsp;</td>
    <td ><asp:Literal ID="litYear" runat="server"></asp:Literal></td>    
    <td >&nbsp;</td>
     <td ></td>
  </tr> 
</table> 
                                        
                                          
                                        
        <asp:Repeater ID="rptList" runat="server">
        <HeaderTemplate >
                                    <table border="1" width="100%" cellspacing="0" cellpadding="0"    >
                                         <tr>
                                           <th>No.</th>
                                           <th>Product Name</th>
                                           <th>Date In Stock</th>
                                           <th>WHID</th>
                                           <th>Shelf</th>
                                           <th>Min</th>
                                           <th>Max</th>
                                           <th>Lot ID</th>
                                           <th>In Stock</th>
                                          </tr>
        </HeaderTemplate>
        <ItemTemplate>
        <tr onmouseover ="this.className='MOVERHIGHLIGHT2'" onmouseout ="this.className='MOVERNORMAL'">
                <td align='center'><asp:Literal ID="litNo" runat="server"></asp:Literal></td>
                <td >[<asp:Literal ID="litProductID" runat="server"></asp:Literal>] <asp:Literal ID="litProductNameShow" runat="server"></asp:Literal></td>
                <td align='center'><asp:Literal ID="litDateInStock" runat="server"></asp:Literal></td>
                <td align='center'><asp:Literal ID="litWHID" runat="server"></asp:Literal></td>
                <td align='center'><asp:Literal ID="litLocationID" runat="server"></asp:Literal></td>
                <td align='center'><asp:Literal ID="litStockMin" runat="server"></asp:Literal></td>
                <td align='center'><asp:Literal ID="litStockMax" runat="server"></asp:Literal></td>
                <td align='center'><asp:Literal ID="litLotID" runat="server"></asp:Literal></td>
                <td align='right'> <asp:Literal ID="litQuantity" runat="server"></asp:Literal></td>
                </tr>  
        </ItemTemplate> 
        <FooterTemplate>
        </table>
        </FooterTemplate> 
        </asp:Repeater>                 
    </div>
    <asp:HiddenField ID="HMode" runat="server" />
    <asp:HiddenField ID="HMonth" runat="server" />
    <asp:HiddenField ID="HYear" runat="server" />
     
    </form>
</body>
</html>
