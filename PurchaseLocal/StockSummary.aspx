<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StockSummary.aspx.vb" Inherits="PurchaseLocal.StockSummary" %>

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
        <script type="text/javascript" language="javascript">
        function CheckBoxListSelect(cbControl, chkAll) {
            var chkAllStatus = document.getElementById(chkAll);             
            var state;
            if (chkAllStatus.checked == true) {
                state = true;
            }
            else {
                state = false;
            }          
//            var chkBoxList = document.getElementById(cbControl);
//            var chkBoxCount = chkBoxList.getElementsByTagName("input");
//            for (var i = 0; i < chkBoxCount.length; i++) {
//                chkBoxCount[i].checked = state;
            //            }
            var chkBoxList = document.getElementsByName(cbControl);           
            for (var i = 0; i < chkBoxList.length; i++) {
                chkBoxList[i].checked = state;
                }
            return false;
        }
        </script>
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
  <tr bgcolor="#66CCCC">
    <td  class="TdBorderThin">&nbsp;</td>
    <td align="right" class="TdBorderThin">Location :&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:DropDownList ID="ddlWHID" runat="server" AutoPostBack="True" ></asp:DropDownList></td>
    <td class="TdBorderThin">&nbsp;</td>
  </tr>
  <tr bgcolor="#66CCCC">
    <td class="TdBorderThin">&nbsp;</td>
    <td align="right" class="TdBorderThin">Shelf No. :&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:DropDownList ID="ddlLocationID" runat="server" ></asp:DropDownList></td>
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
			</script>( ยอดคงเหลือ ณ วันที่)</td>
  </tr>
  <tr  bgcolor="#83DEB0">
    <td class="TdBorderThin">&nbsp;</td>
    <td align="right" class="TdBorderThin">Lower Max. Stock :&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:CheckBox ID="chkLowerMax" runat="server" Text=" " /></td>
    <td class="TdBorderThin">&nbsp;</td>
  </tr>
  <tr  bgcolor="#83DEB0">
    <td class="TdBorderThin">&nbsp;</td>
    <td align="right" class="TdBorderThin">Lower Min. Stock :&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:CheckBox ID="chkLowerMin" runat="server" Text=" "  /></td>
    <td class="TdBorderThin">&nbsp;</td>
  </tr>
  <tr  bgcolor="#83DEB0">
    <td class="TdBorderThin">&nbsp;</td>
    <td align="right" class="TdBorderThin">Post to PR.&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:CheckBox ID="chkPostToPR" runat="server" Text=" "  /></td>
    <td class="TdBorderThin"> </td>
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
<td align="right"><asp:Button ID="btHidShow" runat="server" Text="Hide Search Pane" CssClass="ACTION_BUTTON_Plum"/>&nbsp;</td>
</tr>
</table>        
<table border="0" width="100%" cellspacing="0" cellpadding="5"  >
<tr>
<td align="right"><asp:Button ID="btPostToPR" runat="server" Text="Post To PR." PostbackUrl="/WebPurchaseRequest/PREntry.aspx?btAction=Post" Visible="false" CssClass="ACTION_BUTTON_GREEN"/>&nbsp;</td>
</tr>
</table>
  
                                        <table border="0" width="100%" cellspacing="0" cellpadding="0" >
                                         <tr>
                                           <th rowspan="2"  class="TdBorderThin">No.</th>
                                           <th rowspan="2" class="TdBorderThin">
                                           <table width="100%" border="0" cellpadding="0" cellspacing="0"  >
                                           <tr>
                                           <td width="50" align="left" class="ArGray11"><input id="chkAll" type="checkbox" onclick="javascript: CheckBoxListSelect ('chk','chkAll')" />All 
                                           </td>
                                           <td align="center">
                                             Product Name
                                           </td>
                                           </tr>
                                           </table>
                                         </th>
                                           <th rowspan="2" class="TdBorderThin">Min</th>
                                           <th rowspan="2" class="TdBorderThin">Max</th>
                                           <th rowspan="2" class="TdBorderThin">Location</th>
                                           <asp:Literal ID="Col_PR_PO" runat="server"></asp:Literal> 
                                           <th width="50" rowspan="2" class="TdBorderThin">Balance </th>
                                           <asp:Literal ID="Col_QtyPost" runat="server"></asp:Literal> 
                                           <th rowspan="2" class="TdBorderThin" style="font-size:xx-small">Unit</th>
                                           <th colspan="2" class="TdBorderThin">Shelf</th>
                                          </tr>
                                         <tr><th width="100" class="TdBorderThin">No.</th>
                                             <th width="100" class="TdBorderThin">Qty.</th>
                                         </tr>
                                         <asp:Literal ID="litRows" runat="server"></asp:Literal> 
                                        </table>
    </div>
    </form>
</body>
</html>
