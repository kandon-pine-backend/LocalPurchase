<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StockBalance.aspx.vb" Inherits="PurchaseLocal.StockBalance" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <link href="css/dataentry.css" rel="stylesheet" type="text/css" />
    <link href="css/MoveLight.css" rel="stylesheet" type="text/css" />
    <link href="script/jscalendar/skins/aqua/theme.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="script/jscalendar/calendar.js"></script>
    <script type="text/javascript" src="script/jscalendar/lang/calendar-en.js"></script>
    <script src="script/jscalendar/calendar-setup.js" type="text/javascript"></script>

</head>
<body >
    <form id="form1" runat="server" >
    <div align="center">
        <asp:Panel ID="PanelSearch" runat="server">
        
    <table width="500" border="0" cellspacing="0" cellpadding="5"  bordercolor ="#FFFFFF">
  <tr bgcolor="#669999">
    <td rowspan="3" align="center"  class="TdBorderThin">Product Group</td>
    <td width="120" align="right"  class="TdBorderThin">Group Level 1:&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:DropDownList ID="ddlProductLevel1" runat="server" Width="250" AutoPostBack="true"></asp:DropDownList></td>
    <td class="TdBorderThin">&nbsp;</td>
  </tr>
  <tr bgcolor="#669999">
    <td align="right" class="TdBorderThin">Group Level 2:&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:DropDownList ID="ddlProductLevel2" runat="server" Width="250" AutoPostBack="true"></asp:DropDownList></td>
    <td class="TdBorderThin">&nbsp;</td>
  </tr>
  <tr bgcolor="#669999">
    <td align="right" class="TdBorderThin">Group Level 3:&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:DropDownList ID="ddlProductLevel3" runat="server" Width="250" AutoPostBack="true"></asp:DropDownList></td>
    <td class="TdBorderThin">&nbsp;</td>
  </tr>
  <tr bgcolor="#7EBEBE">
    <td class="TdBorderThin">&nbsp;</td>
    <td align="right" class="TdBorderThin">Product ID :&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:TextBox ID="txtProductID" runat="server" Width="100px"></asp:TextBox> </td>
    <td class="TdBorderThin">&nbsp;</td>
  </tr>  
  <tr bgcolor="#7EBEBE">
    <td class="TdBorderThin">&nbsp;</td>
    <td align="right" class="TdBorderThin">Product Name :&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:TextBox ID="txtProductName" runat="server" Width="250px"></asp:TextBox></td>
    <td class="TdBorderThin">&nbsp;</td>
  </tr>
  <tr bgcolor="#66CC99">
    <td  class="TdBorderThin">&nbsp;</td>
    <td align="right" class="TdBorderThin">At :&nbsp;</td>
    <td class="TdBorderThin" align="left" colspan="2"><asp:TextBox ID="txtDateSearch" runat="server" Width="80px"></asp:TextBox><img src="images/calendar.gif" width="16" height="16" style="cursor:pointer" id="cal-button1">
			<script type="text/javascript">
			    Calendar.setup(
				{
				    inputField: "txtDateSearch",         // ID of the input field
				    button: "cal-button1"       // ID of the button
				}
			  );
			</script>( ระบุวันที่ที่ต้องการดูจนถึงปัจจุบัน)</td>
  </tr>  
  <tr>
    <td class="TdBorderThin">
       </td>
    <td align="right" class="TdBorderThin">
        &nbsp;</td>
    <td colspan="2" class="TdBorderThin" align="left"><asp:Button ID="btSearch" runat="server" Text="Search" />
      </td>
  </tr>
        
</table>
        </asp:Panel>
<table border="0" width="500" cellspacing="0" cellpadding="0"  >
<tr>
<td align="right"><asp:Button ID="btHidShow" runat="server" Text="" CssClass="ACTION_BUTTON_Plum"/>&nbsp;</td>
</tr>
</table>        
<table border="0" width="100%" cellspacing="0" cellpadding="5"  >
<tr>
<td align="right">&nbsp;</td>
</tr>
</table>
<asp:Literal ID="litRows" runat="server"></asp:Literal> 
  <%--<table border="0" width="100%" cellspacing="0" cellpadding="0" >
  <tr><td colspan="8" align="left"></td></tr>
                                         <tr>
                                           <th  class="TdBorderThin">Date.</th>
                                           <th class="TdBorderThin">Doc. Ref</th>
                                           <th class="TdBorderThin">Particulars</th>
                                           <th class="TdBorderThin">Lot Shipment</th>
                                           <th class="TdBorderThin">Unit Price</th>
                                           <th class="TdBorderThin">Received</th>
                                           <th   class="TdBorderThin">Delivered</th>
                                           <th class="TdBorderThin" style="font-size:xx-small">Balance</th>
                                          </tr>
             
                                         
                                            <tr class="tbDetail1">
                                              <td class="TdBorderThin" valign="top" align="center">&nbsp;</td>
                                              <td class="TdBorderThin" nowrap valign="top" >&nbsp;</td>
                                              <td class="TdBorderThin" nowrap valign="top" >B/F</td>
                                              <td align="center" valign="middle" nowrap="nowrap" class="TdBorderThin" >&nbsp;</td>
                                              <td align="right" valign="middle" nowrap="nowrap" class="TdBorderThin" >&nbsp;</td>
                                              <td align="right" valign="middle" nowrap="nowrap" class="TdBorderThin" >&nbsp;</td>
                                              <td class="TdBorderThin" valign="middle" align="right">&nbsp;</td>
                                              <td class="TdBorderThin" valign="middle" align="right">100.00</td>
                                            </tr>
                                            <tr class="tbDetail0">
                                            <td class="TdBorderThin" valign="top" align="center">
                                                
                                                01/01/13
                                                </td>
                                            <td align="center" valign="top" nowrap class="TdBorderThin" >9876</td>
                                            <td class="TdBorderThin" nowrap valign="top" >Supplier AAAAAAAAAAA</td>
                                            <td align="center" valign="middle" nowrap="nowrap" class="TdBorderThin" >xx1</td>
                                            <td align="right" valign="middle" nowrap="nowrap" class="TdBorderThin" >20.5 ฿</td>
                                            <td align="right" valign="middle" nowrap="nowrap" class="TdBorderThin" >50.00</td>
                                            <td class="TdBorderThin" valign="middle" align="right">&nbsp;</td>
                                            <td class="TdBorderThin" valign="middle" align="right"><asp:Label ID="lblPUnit" runat="server" Text='<%#Eval("Unit") %>'><span id="rptStockAll_ctl00_rptStock_ctl01_lblPUnit">150.00</span></asp:Label></td>
                                          </tr>
                  
                                            <tr class="tbDetail1">
                                              <td class="TdBorderThin" valign="top" align="center">02/01/13                                                </td>
                                              <td align="center" valign="top" nowrap="nowrap" class="TdBorderThin" >2221</td>
                                              <td class="TdBorderThin" nowrap="nowrap" valign="top" >Supplier BBBBBBBBBBB</td>
                                              <td align="center" valign="top" nowrap="nowrap" class="TdBorderThin" >zzz</td>
                                              <td align="right" valign="top" nowrap="nowrap" class="TdBorderThin" >18 ฿</td>
                                              <td align="right" valign="top" nowrap="nowrap" class="TdBorderThin" >50.00</td>
                                              <td class="TdBorderThin" valign="top" align="right"  >&nbsp;</td>
                                              <td class="TdBorderThin" valign="top" align="right">&nbsp;</td>
                                            </tr>
                                                             <tr class="tbDetail0">
                                              <td class="TdBorderThin" valign="top" align="center">03/01/13                                                
                                                  </td>
                                              <td align="center" valign="top" nowrap="nowrap" class="TdBorderThin" >2222</td>
                                              <td class="TdBorderThin" nowrap="nowrap" valign="top" >Supplier BBBBBBBBBBB</td>
                                              <td align="center" valign="top" nowrap="nowrap" class="TdBorderThin" >zzz</td>
                                              <td align="right" valign="top" nowrap="nowrap" class="TdBorderThin" >18 ฿</td>
                                              <td align="right" valign="top" nowrap="nowrap" class="TdBorderThin" >50.00</td>
                                              <td class="TdBorderThin" valign="top" align="right"  >&nbsp;</td>
                                              <td class="TdBorderThin" valign="top" align="right">&nbsp;</td>
                                            </tr>
                                                             <tr  bgcolor="#99FFCC">
                                              <td class="TdBorderThin" valign="top" align="center">04/01/13                                                
                                                  </td>
                                              <td align="center" valign="top" nowrap="nowrap" class="TdBorderThin" >2223</td>
                                              <td class="TdBorderThin" nowrap="nowrap" valign="top" >Supplier BBBBBBBBBBB</td>
                                              <td align="center" valign="top" nowrap="nowrap" class="TdBorderThin" >zzz</td>
                                              <td align="right" valign="top" nowrap="nowrap" class="TdBorderThin" >18 ฿</td>
                                              <td align="right" valign="top" nowrap="nowrap" class="TdBorderThin" >50.00</td>
                                              <td class="TdBorderThin" valign="top" align="right"  >&nbsp;</td>
                                              <td class="TdBorderThin" valign="top" align="right">&nbsp;</td>
                                            </tr>
                                            <tr class="tbDetail1">
                                            <td class="TdBorderThin" valign="top" align="center">
                                
                                                01/02/13</td>
                                            <td align="center" valign="top" nowrap class="TdBorderThin" >3331</td>
                                            <td class="TdBorderThin" nowrap valign="top" >WD</td>
                                            <td align="center" valign="top" nowrap="nowrap" class="TdBorderThin" >xx1</td>
                                            <td align="right" valign="top" nowrap="nowrap" class="TdBorderThin" >20.5 ฿</td>
                                            <td align="right" valign="top" nowrap="nowrap" class="TdBorderThin" >&nbsp;</td>
                                            <td class="TdBorderThin" valign="top" align="right" >80.00</td>
                                            <td class="TdBorderThin" valign="top" align="right">&nbsp;</td>
                                          </tr>
                                      <tr class="tbDetail0">
                                            <td class="TdBorderThin" valign="top" align="center">
                                
                                                05/02/13</td>
                                            <td align="center" valign="top" nowrap class="TdBorderThin" >3332</td>
                                            <td class="TdBorderThin" nowrap valign="top" >TF</td>
                                            <td align="center" valign="top" nowrap="nowrap" class="TdBorderThin" >xx1</td>
                                            <td align="right" valign="top" nowrap="nowrap" class="TdBorderThin" >20.5 ฿</td>
                                            <td align="right" valign="top" nowrap="nowrap" class="TdBorderThin" >&nbsp;</td>
                                            <td class="TdBorderThin" valign="top" align="right" >20.00</td>
                                            <td class="TdBorderThin" valign="top" align="right">&nbsp;</td>
                                          </tr>
                                        </table>--%>
                                         
                                         
    </div>
    </form>
</body>
</html>
