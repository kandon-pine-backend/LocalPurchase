<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StockTransferList.aspx.vb" Inherits="PurchaseLocal.StockTransferList"  EnableEventValidation="false" %>

<%@ Import Namespace="System.Data" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=windows-874">     
    <title>Stock Transfer</title>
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
        .BODY_Yellow_0 { background-color: #FFFFE8; }
        .BODY_Yellow_1 { background-color: #FFFFD7; }
        .HeadYellow {font-family: MS Sans Serif; font-size: 8pt;font-weight: bold; background-color:#FFC; color:#F96}
    </style>

 

      

</head>
<basefont face="MS Sans Serif, Helvetica, sans-serif" size="2">
<body topmargin="0" leftmargin="0" background="images/Back2.jpg">
    <form id="form1" runat="server">
    <table border="0" bgcolor="#800000" width="100%" cellspacing="1">
        <tr>
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Transfer List</strong></big></big></em></font></td>
            <td style="text-align: right;">                 
            <!-- Button -->
                    <table  border="0" bgcolor="#800000"   cellspacing="1">
                    <tr style="color:#FFFF00">
                    <td valign="bottom" ><asp:Button ID="btnPrevMonth" runat="server" CssClass="ACTION_BUTTON_MID" Style="cursor: hand;" Text=" << " /></td>   
                    <td valign="bottom" style="font-weight:bold" ><asp:Literal ID="litMonthName" runat="server"></asp:Literal><asp:Literal ID="litMonth" runat="server" Visible="false"></asp:Literal>&nbsp;</td>   
                    <td valign="bottom" style="font-weight:bold"><asp:Literal ID="litYear" runat="server"></asp:Literal>&nbsp;</td>   
                    <td><asp:Button ID="btnNextMonth" runat="server" CssClass="ACTION_BUTTON_MID" Style="cursor: hand;" Text=" >> " /></td>            
                    <td >Product:<asp:TextBox ID="txtProductNameSearch" runat="server"></asp:TextBox></td> 
                    <td>From:</td> 
                    <td>                <asp:DropDownList ID="ddlFromCompanyID" runat="server" 
                            AutoPostBack="True"></asp:DropDownList>
                    </td>                     
                    <td>                <asp:DropDownList ID="ddlFromWHID" runat="server"></asp:DropDownList>                                           
                    </td>
                    <td>To:</td> 
                    <td>                <asp:DropDownList ID="ddlToCompanyID" runat="server" 
                            AutoPostBack="True"></asp:DropDownList>
                    </td>
                    <td>                <asp:DropDownList ID="ddlToWHID" runat="server"></asp:DropDownList>                                           
                    </td>                    
                    <td><asp:Button ID="btnSearch" runat="server" CssClass="ACTION_BUTTON_MID" Style="cursor: hand;" Text=" Search " />
                                    &nbsp;&nbsp;</td>
                </tr>                             
                 </table>
            <!-- Button -->
             
            
            </td></tr> 
        <tr>
            <td bgcolor="#808000">
                <font class="FontMS8" color="#00FFFF">&nbsp;Mode : Entry</font>
            </td>
            <td align="right" bgcolor="#808000" valign="top">
                <asp:CheckBox ID="chkPending" runat="server"   Text="Pending" CssClass="HeadYellow"  AutoPostBack="True" />&nbsp;
                <asp:CheckBox ID="chkGroup" runat="server"   Text="Group By Location" CssClass="HeadYellow"  AutoPostBack="True" />&nbsp;
                <asp:Button ID="btnAdd" runat="server" CssClass="ACTION_BUTTON_MID" Style="cursor: hand;" Text="Add" />
                </td>
        </tr>
    </table>
    <div>
        <asp:Label ID="lblErrorMsg" runat="server" Style="color: red; font-size: 16pt;
                        font-weight: bold;"></asp:Label>
    </div>

  
     <asp:Repeater ID="rptTransfer" runat="server">
    <HeaderTemplate>
    <br />
    <br />
                                <table width="100%" border="1" cellspacing="0" cellpadding="3" style="border-color:Black">
                                <tr>
                                    <th colspan="11" class="BorderThin " align="center" >From </th>                                    
                                    <th colspan="6" class="BorderThin " align="center" >To</th> 
                                  </tr>
                                  <tr>
                                    <th class="BorderThin" align="center">No</th>
                                    <th class="BorderThin" align="center">Transfer ID</th>
                                    <th class="BorderThin" align="center">From</th>
                                    <th class="BorderThin" align="center">Loc.</th>
                                    <th class="BorderThin" align="center">Date</th>                                                                        
                                    <th class="BorderThin" align="center">ProductName</th>
                                    <th class="BorderThin" align="center">Lot ID</th>
                                    <th class="BorderThin" align="center">Qty.</th>
                                    <th class="BorderThin" align="center">Unit</th>
                                    <th class="BorderThin" align="center">Update</th> 
                                    <th class="BorderThin" align="center" style="font-size:xx-small">Delivery</th>
                                    <th class="BorderThin" align="center">To</th>
                                    <th class="BorderThin" align="center">Loc.</th>
                                    <th class="BorderThin" align="center">Lot ID</th>  
                                    <th class="BorderThin" align="center">Date</th>
                                    <th class="BorderThin" align="center">By</th>
                                    <th class="BorderThin" align="center">Update</th>
                                  </tr>    
    </HeaderTemplate>
    <ItemTemplate>              <asp:Literal ID="litDateSparate" runat="server"></asp:Literal>
                                  <tr <asp:Literal ID="litRowClass" runat="server"></asp:Literal>>
                                    <td class="BorderThin" align="center" ><asp:Literal ID="litNo" runat="server"></asp:Literal><asp:HiddenField ID="HItemNo" runat="server" Value='' /></td>
                                    <td class="BorderThin" align="center"><asp:Literal ID="litTransferID" runat="server"></asp:Literal></td>
                                    <td class="BorderThin ArBlack11" align="center"><asp:Literal ID="litFromCompanyName" runat="server"></asp:Literal></td>
                                    <td class="BorderThin" align="center"><asp:Literal ID="litFromWHID" runat="server"></asp:Literal></td>
                                    <td class="BorderThin" align="center"><asp:Literal ID="litFromTransferDate" runat="server"></asp:Literal></td>
                                    <td class="BorderThin ArBlack11" ><asp:Literal ID="litFromProductName" runat="server"></asp:Literal></td>
                                    <td class="BorderThin" align="center" ><asp:Literal ID="litFromLotID" runat="server"></asp:Literal></td>
                                    <td class="BorderThin" align="center" ><asp:Literal ID="litFromQuantity" runat="server"></asp:Literal></td>
                                    <td class="BorderThin" align="center" ><asp:Literal ID="litFromUnit" runat="server"></asp:Literal></td>
                                    <td class="BorderThin" align="center"><asp:Literal ID="litFromUpdateStock" runat="server"></asp:Literal></td>                                      
                                    <td class="BorderThin ArBlack11" align="center"><asp:Literal ID="litRequestID" runat="server"></asp:Literal></td>  
                                    <td class="BorderThin ArBlack11" align="center"><asp:Literal ID="litToCompanyName" runat="server"></asp:Literal></td>
                                    <td class="BorderThin" align="center" ><asp:Literal ID="litToWHID" runat="server"></asp:Literal></td>
                                    <td class="BorderThin" align="center" ><asp:Literal ID="litToLotID" runat="server"></asp:Literal></td>
                                    <td class="BorderThin" align="center"><asp:Literal ID="litToTransferDate" runat="server"></asp:Literal></td>                                    
                                    <td class="BorderThin ArBlack11" align="center"><asp:Literal ID="litToUserName" runat="server"></asp:Literal></td>                                    
                                    <td class="BorderThin" align="center"><asp:Literal ID="litToUpdateStock" runat="server"></asp:Literal></td>                                                                        
                                   </tr>
    </ItemTemplate>
    <FooterTemplate></table></FooterTemplate>
    </asp:Repeater>  
    
    </form>
     
</body>
</html>
