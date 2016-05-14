<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StoreChkStockSelectEntry.aspx.vb" Inherits="PurchaseLocal.StoreChkStockSelectEntry" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
   <title>Check Stock</title>
    <link href="css/dataentry.css" rel="stylesheet" type="text/css" />
    <link href="css/MoveLight.css" rel="stylesheet" type="text/css" />
    <link href="script/jscalendar/skins/aqua/theme.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="script/jscalendar/calendar.js"></script>

    <script type="text/javascript" src="script/jscalendar/lang/calendar-en.js"></script>

    <script src="script/jscalendar/calendar-setup.js" type="text/javascript"></script>

    <script src="script/script.js" type="text/javascript"></script>

    <script src="script/popup-windows.js" type="text/javascript"></script>

    <link href="css/popup.css" rel="stylesheet" type="text/css" />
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
<body>
    <form id="form1" runat="server">
    <table border="0" bgcolor="#800000" width="100%" cellspacing="1">
        <tr>
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Check Stock&nbsp;</strong></big></big></em></font>
            </td>
            <td style="text-align: right;">
                <font color="#00FFFF"><asp:Button ID="btBack" runat="server" CssClass="ACTION_BUTTON_MID" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="<< Back " />&nbsp;&nbsp;&nbsp;</font>&nbsp;&nbsp;&nbsp;</td>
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
  <table width="100%" border="0" cellspacing="0" cellpadding="3"class="DETAIL_TABLE_NOWIDTH"  >
  <tr class='BG_LightRed2'>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold; '  width="120" >ID.&nbsp;</td>
    <td ><asp:Literal ID="litID" runat="server"></asp:Literal></td>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold'>No : &nbsp;</td>
    <td ><asp:Literal ID="litItemNo" runat="server"></asp:Literal></td>     
    <td >&nbsp;</td>
     <td width="20%"> </td>
  </tr>
  <tr class='BG_LightRed2'>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold'>Month : &nbsp;</td>
    <td ><asp:Literal ID="litMonth" runat="server"></asp:Literal></td>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold'>Year : &nbsp;</td>
    <td ><asp:Literal ID="litYear" runat="server"></asp:Literal></td>    
    <td >&nbsp;</td>
     <td ></td>
  </tr>  
   <tr class='BG_LightRed2'>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold; '>Detail : &nbsp;</td>
    <td colspan="5" ><asp:Literal ID="litDetail" runat="server"></asp:Literal></td>
  </tr>
  <tr class='BG_LightRed2'>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold; '>Check Date.&nbsp;</td>
    <td ><asp:Literal ID="litChkDate" runat="server"></asp:Literal></td>
    <td  >&nbsp;</td>
    <td >&nbsp;</td>    
    <td >&nbsp;</td>
     <td ></td>
  </tr>
</table>
<table width="100%" border="0" cellspacing="0" cellpadding="5"  bordercolor ="#FFFFFF" class='BG_LightRed2' >
  <tr>
    <td width="120" align="right"  class='BG_LightRed TdBorderThin' style='color:#F33; font-weight:bold;'>Group Level 1:&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:DropDownList ID="ddlProductLevel1" runat="server" Width="250" AutoPostBack="true"></asp:DropDownList></td>
    <td class="TdBorderThin" width="20%">&nbsp;</td>
  </tr>
  <tr>
    <td align="right" class='BG_LightRed TdBorderThin' style='color:#F33; font-weight:bold;'>Group Level 2:&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:DropDownList ID="ddlProductLevel2" runat="server" Width="250" AutoPostBack="true"></asp:DropDownList></td>
    <td class="TdBorderThin">&nbsp;</td>
  </tr>
  <tr>
    <td align="right" class='BG_LightRed TdBorderThin' style='color:#F33; font-weight:bold;'>Group Level 3:&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:DropDownList ID="ddlProductLevel3" runat="server" Width="250" AutoPostBack="true"></asp:DropDownList></td>
    <td class="TdBorderThin">&nbsp;</td>
  </tr>
  <tr>
    <td align="right" class='BG_LightRed TdBorderThin' style='color:#F33; font-weight:bold;'>Product ID :&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:TextBox ID="txtProductID" runat="server" Width="100px"></asp:TextBox> </td>
    <td class="TdBorderThin">&nbsp;</td>
  </tr>  
  <tr>
    <td align="right" class='BG_LightRed TdBorderThin' style='color:#F33; font-weight:bold;'>Product Name :&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:TextBox ID="txtProductName" runat="server" Width="250px"></asp:TextBox></td>
    <td class="TdBorderThin">&nbsp;</td>
  </tr>   
  <tr>
    <td align="right" class='BG_LightRed TdBorderThin' style='color:#F33; font-weight:bold;'>In Stock :&nbsp;</td>
    <td class="TdBorderThin" align="left"><asp:CheckBox ID="chkInstock" runat="server"/></td>
    <td class="TdBorderThin">&nbsp;</td>
  </tr> 
  <tr>
    <td align="right" class='BG_LightRed TdBorderThin' style='color:#F33; font-weight:bold;'>&nbsp;</td>
    <td class="TdBorderThin" align="left" style='color:#F33; font-weight:bold;' ><asp:CheckBox ID="chkExclude" runat="server" Checked="true"/> Exclude products have been checked</td>
    <td class="TdBorderThin">&nbsp;</td>
  </tr>    
  <tr>
    <td align="right" class="TdBorderThin">
        &nbsp;</td>
    <td colspan="2" class="TdBorderThin" align="left"></br><asp:Button ID="btSearch" runat="server" Text="Search" />
                <div align="right" ><asp:Button ID="btSelect" runat="server" CssClass="ACTION_BUTTON_GREEN" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text=" Post To Check List " /></div> 
      </td>
  </tr>        
</table>
                                        <table border="0" width="100%" cellspacing="0" cellpadding="0" >
                                         <tr>
                                           <th class="TdBorderThin">No.</th>
                                           <th class="TdBorderThin">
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
                                           <th class="TdBorderThin">WHID</th>                                                                                     
                                           <th class="TdBorderThin">Shelf</th>                                            
                                           <th width="80"  class="TdBorderThin">In Stock </th>
                                           <th class="TdBorderThin" style="font-size:xx-small">Unit</th>                                           
                                          </tr>                                         
                                         <asp:Literal ID="litRows" runat="server"></asp:Literal> 
                                        </table>
    </div>
    <asp:HiddenField ID="HMode" runat="server" />
    <asp:HiddenField ID="HID" runat="server" />
    <asp:HiddenField ID="HItemNo" runat="server" />
     
    </form>
</body>
</html>
