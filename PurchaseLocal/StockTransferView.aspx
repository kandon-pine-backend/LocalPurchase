<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StockTransferView.aspx.vb" Inherits="PurchaseLocal.StockTransferView"  EnableEventValidation="false" %>

<%@ Import Namespace="System.Data" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=windows-874">     
    <title>Transfer View</title>
    <link href="css/dataentry.css" rel="stylesheet" type="text/css" />
    <link href="css/MoveLight.css" rel="stylesheet" type="text/css" />
    <script src="script/script.js" type="text/javascript"></script>    
    <style>
        A
        {
            text-decoration: none;
        }
        A:hover
        {
            text-decoration: Underline;
        }
        TH {font-family: MS Sans Serif; font-size: 8pt; background-color: #336600; color: #FFFFFF}
        .LABEL { color: #336600; font-weight: bold; text-align: right;width: 180px;}
        .BODY0 { background-color: #DEFEEE; }
        .BODY1 { background-color: #C4FDE0; }
        
    </style>

 

      

</head>
<basefont face="MS Sans Serif, Helvetica, sans-serif" size="2">
<body topmargin="0" leftmargin="0" background="images/Back2.jpg">
    <form id="form1" runat="server">
    <table border="0" bgcolor="#800000" width="100%" cellspacing="1">
        <tr>
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Store</strong></big></big></em></font></td>
            <td style="text-align: right;">                 
            
            <table  border="0" bgcolor="#800000" width="100" cellspacing="3">
            <tr>
            <td width="150"><asp:Button ID="btnList" runat="server" CssClass="ACTION_BUTTON_MID" Style="cursor: hand;" Text="List" /> </td>
            <td width="150"><asp:Button ID="btnAdd" runat="server" CssClass="ACTION_BUTTON_MID" Style="cursor: hand;" Text="Add" /> </td>            
            <td>
                     <table    border="0" bgcolor="#800000" width="100" cellspacing="0" cellpadding="2">
                     <tr><td><asp:Button ID="btEditFrom" runat="server" Text="Edit" 
                            CssClass="ACTION_BUTTON_MID" Style="cursor: hand;" Visible="False" /></td>
                            <td><asp:Button ID="btRollbackFrom" runat="server" Text="Rollback Sent" 
                            CssClass="ACTION_BUTTON_Orange" Style="cursor: hand;" Visible="False" /></td>
                            <td><asp:Button ID="btUpdateStockFrom" runat="server" Text="Update Stock" 
                            CssClass="ACTION_BUTTON_GREEN" Style="cursor: hand;" Visible="False" /></td>
                              
                           <td><asp:Button ID="btEditTO" runat="server" Text="Edit" 
                            CssClass="ACTION_BUTTON_MID" Style="cursor: hand;" Visible="False" /></td>
                            <td><asp:Button ID="btRollbackTo" runat="server" Text="Rollback Receive" 
                            CssClass="ACTION_BUTTON_Orange" Style="cursor: hand;" Visible="False" /></td>
                            <td><asp:Button ID="btUpdateStockTo" runat="server" Text="Update Stock" 
                            CssClass="ACTION_BUTTON_GREEN" Style="cursor: hand;" Visible="False" /></td>
                     </tr>
                     </table> 
            </td>
            <td><asp:Button ID="btDelete" runat="server" CssClass="ACTION_BUTTON_Orange" 
                    Style="cursor: hand;" Text="Delete" Visible="False" />&nbsp;&nbsp;&nbsp;</td>
            </tr>                             
            </table>
            
            </td></tr> 
        <tr>
            <td bgcolor="#808000">
                <font class="FontMS8" color="#00FFFF">&nbsp;Mode : Entry</font>
            </td>
            <td align="right" bgcolor="#808000"><asp:Button ID="btPostToRequest" runat="server" Text="" 
                              Style="cursor: hand;" Visible="False" />&nbsp;</td>
        </tr>
    </table>
    <div>
        <asp:Label ID="lblErrorMsg" runat="server" Style="color: red; font-size: 16pt;
                        font-weight: bold;"></asp:Label>
    </div>
        <asp:HiddenField ID="HTransferID" runat="server" />
        <asp:HiddenField ID="HFromCompanyID" runat="server" /> 
        <asp:HiddenField ID="HFromWHID" runat="server" />
        <asp:HiddenField ID="HFromStation" runat="server" />
        <asp:HiddenField ID="HToCompanyID" runat="server" /> 
        <asp:HiddenField ID="HToStation" runat="server" />
        <asp:HiddenField ID="HToWHID" runat="server" />
  <table width="100%" border="0" cellspacing="0" cellpadding="3">  
  <tr>
    <td style="background-color:#00CC99; color:White; font-weight:bold" width="100"></td>
    <td align="center" style="background-color:#00CC99; color:White; font-weight:bold" width="45%">
        From :</td>
    <td align="center" colspan="2" style="background-color:Green; color:White; font-weight:bold" >
        To :</td>
  </tr>
  <tr>
    <td align="right" valign="top" style="color:#00CC99; font-weight:bold" >From Date :</td>
    <td valign="top" class="ArBlack14B">&nbsp;<asp:Literal ID="litFromTransferDate" runat="server"></asp:Literal></td>
    <td class="LABEL" align="right"  valign="middle" width="80"> Receive Date :</td>
    <td valign="top"  align="left" class="ArBlack14B">&nbsp;<asp:Literal ID="litToTransferDate" runat="server"></asp:Literal></td>
  </tr>
  <tr>
    <td  style="color:#00CC99; font-weight:bold"  align="right" valign="middle">From :</td>
    <td >
        <table border="0" cellspacing="0" cellpadding="5" width="450" >
        <tr>
        <td style="color:#00CC99; font-weight:bold" align="right"  width="80">Company :</td>
        <td class="ArBlack14B"><asp:Literal ID="litFromCompany" runat="server"></asp:Literal></td>
        <td style="color:#00CC99; font-weight:bold" align="right" width="80"  >Location :</td>
        <td  class="ArBlack14B"><asp:Literal ID="litFromWHID" runat="server"></asp:Literal></td>
        </tr>    
        </table>    
    </td>
    <td class="LABEL" align="right"  valign="middle" >To Location :</td>
    <td valign="middle"  class="ArBlack14B" >&nbsp;<asp:Literal ID="litToWHID" runat="server"></asp:Literal></td>
  </tr>
    <tr>
    <td style="color:#00CC99; font-weight:bold" align="right" valign="middle">To :</td>
    <td align="left" >
                <table border="0" cellspacing="0" cellpadding="5" width="400" >
                <tr>
                <td style="color:#00CC99; font-weight:bold" align="right" width="80" >Company :</td>
                <td  class="ArBlack14B"><asp:Literal ID="litToCompany" runat="server"></asp:Literal></td>        
                </tr>
                </table>
     </td>
    <td align="right" class="LABEL" valign="middle">Receive By :</td>
    <td  class="ArBlack14B">&nbsp;<asp:Literal ID="litToUserName" runat="server"></asp:Literal></td>
  </tr> 
  <tr>
    <td style="color:#00CC99; font-weight:bold" align="right" valign="middle">Request ID 
        : </td>
    <td style="font-weight:bold" ><asp:Literal ID="litRequestID" runat="server" ></asp:Literal></td>
    <td ></td>
    <td ></td>
  </tr> 
    <tr>
    <td style="color:#00CC99; font-weight:bold" align="right" valign="middle">Send By :</td>
    <td align="left"  class="ArBlack14B">&nbsp;<asp:Literal ID="litFromUserName" runat="server"></asp:Literal></td>
    <td align="right" class="LABEL" valign="top">&nbsp;</td>        
    <td >&nbsp;</td>
  </tr> 
</table>
     <asp:Repeater ID="rptTransferDetail" runat="server">
    <HeaderTemplate>
                                <table width="100%" border="1" cellspacing="0" cellpadding="0" style="border-color:Black">
                                  <tr>
                                    <th class="BorderThin" align="center">No</th>
                                    <th class="BorderThin" align="center">ProductName</th>
                                    <th class="BorderThin" align="center">From Lot ID</th>     
                                    <th class="BorderThin" align="center">To Lot ID</th>                                
                                    <th class="BorderThin" align="center">Lot Supplier</th>
                                    <th class="BorderThin" align="center">Qty.</th>
                                    <th class="BorderThin" align="center">Unit</th>
                                  </tr>    
    </HeaderTemplate>
    <ItemTemplate>
                                  <tr class='BODY<%#DataBinder.Eval(Container, "ItemIndex", "") Mod 2 %>'>
                                    <td class="BorderThin" align="center" ><asp:Literal ID="litNo" runat="server"></asp:Literal><asp:HiddenField ID="HItemNo" runat="server" Value='' /></td>
                                    <td class="BorderThin" ><asp:Literal ID="litFromProductID" runat="server"></asp:Literal>
                                        &nbsp;&nbsp;<asp:Literal ID="litFromProductName" runat="server"></asp:Literal><asp:HiddenField ID="HFromProductID" runat="server" Value='' /><asp:HiddenField ID="HFromProductName" runat="server" Value='' /></td>
                                    <td class="BorderThin" align="center" ><asp:Literal ID="litFromLotID" runat="server"></asp:Literal><asp:HiddenField ID="HFromLotID" runat="server" Value='' /></td>
                                    <td class="BorderThin" align="center" ><asp:Literal ID="litToLotID" runat="server"></asp:Literal><asp:HiddenField ID="HToLotID" runat="server" Value='' /></td>
                                    <td class="BorderThin" align="center" ><asp:Literal ID="litFromLotSupplier" runat="server"></asp:Literal></td>
                                    <td class="BorderThin" align="center" ><asp:Literal ID="litFromQuantity" runat="server"></asp:Literal><asp:HiddenField ID="HFromQuantity" runat="server" Value='' /></td>
                                    <td class="BorderThin" align="center" ><asp:Literal ID="litFromUnit" runat="server"></asp:Literal></td>
                                   </tr>
    </ItemTemplate>
    <FooterTemplate></table></FooterTemplate>
    </asp:Repeater>  

                                  
                                     
     
     
     

    </form>
     
</body>
</html>
