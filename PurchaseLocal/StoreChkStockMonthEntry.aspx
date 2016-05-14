<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StoreChkStockMonthEntry.aspx.vb" Inherits="PurchaseLocal.StoreChkStockMonthEntry" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
   <title>Check Stock Entry</title>
    <link href="css/dataentry.css" rel="stylesheet" type="text/css" />
    <link href="css/MoveLight.css" rel="stylesheet" type="text/css" />
    <link href="script/jscalendar/skins/aqua/theme.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="script/jscalendar/calendar.js"></script>

    <script type="text/javascript" src="script/jscalendar/lang/calendar-en.js"></script>

    <script src="script/jscalendar/calendar-setup.js" type="text/javascript"></script>

    <script src="script/script.js" type="text/javascript"></script>

    <script src="script/popup-windows.js" type="text/javascript"></script>

    <link href="css/popup.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <table border="0" bgcolor="#800000" width="100%" cellspacing="1">
        <tr>
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Check Stock&nbsp;</strong></big></big></em></font>
            </td>
            <td style="text-align: right;">
                <font color="#00FFFF"><asp:Button ID="btBack" runat="server" CssClass="ACTION_BUTTON_MID" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="<< Back " />&nbsp;&nbsp;&nbsp;<asp:Button ID="btSave" runat="server" CssClass="ACTION_BUTTON" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text=" Save " /></font> &nbsp;&nbsp;&nbsp;</td>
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
            <td align="right" Width="300">&nbsp;&nbsp;&nbsp;&nbsp;</td>
            </tr>
            </table>
                                
            </td>
        </tr>
    </table>
    <div>
    <table width="600" border="0" cellspacing="0" cellpadding="3" class="DETAIL_TABLE_NOWIDTH"  >
  <tr class='BG_LightRed2'>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold; ' width="70">ID.&nbsp;</td>
    <td width="50"><asp:Literal ID="litID" runat="server"></asp:Literal></td>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold'  width="80">Month : &nbsp;</td>
    <td width="120" ><asp:DropDownList ID="ddlMonth" runat="server"></asp:DropDownList></td>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold'>Year : &nbsp;</td>
    <td ><asp:DropDownList ID="ddlYear" runat="server"></asp:DropDownList></td>
     <td >&nbsp;</td>
  </tr>
</table>
        <asp:Panel ID="PanelComplete" runat="server" Visible="false">
        <table width="600" border="0" cellspacing="0" cellpadding="3" class="DETAIL_TABLE_NOWIDTH"  >
          <tr class='BG_LightRed2'>
            <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold; ' width="70">Status.&nbsp;</td>
            <td  width="50"><asp:CheckBox ID="chkComplete" runat="server"  Text="Yes" Font-Bold="True" ForeColor="#00CC00" /></td>
            <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold' width="80">By : &nbsp;</td>
            <td width="120"><asp:DropDownList ID="ddlCompleteBy" runat="server"></asp:DropDownList></td>
            <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold'>Date : &nbsp;</td>
            <td ><asp:TextBox ID="txtCompleteDate" runat="server" Width="80px"></asp:TextBox><img src="images/calendar.gif" width="16" height="16" style="cursor:pointer" id="cal-button1">
			<script type="text/javascript">
			    Calendar.setup(
				{
				    inputField: "txtCompleteDate",         // ID of the input field
				    button: "cal-button1"       // ID of the button
				}
			  );
			</script></td>              
             <td >&nbsp;</td>
          </tr>
        </table>
        </asp:Panel>


    </div>
    <asp:HiddenField ID="HMode" runat="server" />
    <asp:HiddenField ID="HID" runat="server" />
    </form>
</body>
</html>
