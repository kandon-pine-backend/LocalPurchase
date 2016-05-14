<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StoreList.aspx.vb"
    Inherits="PurchaseLocal.StoreList"  EnableEventValidation="false" %>

<%@ Import Namespace="System.Data" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=windows-874">
    <meta name="Author" content="Mr.Adisron Anantasak">
    <meta name="Description" content="Data entry form for P/O [Office Material]">
    <meta name="Version" content="1.0.1.0">
    <meta name="Modder" content="Mr.Adisron Anantasak">
    <meta name="ModDate" content="15 Mar 2012">
    <meta name="Note" content="Add lookup tel, contact from Supplier">
    <title>Store List</title>
    <link href="css/dataentry.css" rel="stylesheet" type="text/css" />
    <link href="css/MoveLight.css" rel="stylesheet" type="text/css" />
    <link href="script/jscalendar/skins/aqua/theme.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="script/jscalendar/calendar.js"></script>

    <script type="text/javascript" src="script/jscalendar/lang/calendar-en.js"></script>

    <script src="script/jscalendar/calendar-setup.js" type="text/javascript"></script>

    <script src="script/script.js" type="text/javascript"></script>

    <script src="script/popup-windows.js" type="text/javascript"></script>

    <link href="css/popup.css" rel="stylesheet" type="text/css" />
    <style>
        A
        {
            text-decoration: none;
        }
        A:hover
        {
            text-decoration: Underline;
        }
    </style>

    <script src="script/jquery-1.4.4.min.js" type="text/javascript"></script>

    <script src="script/jquery-ui-1.8.10.custom.min.js" type="text/javascript"></script>

    <link href="script/ui-lightness/jquery-ui-1.8.10.custom.css" rel="stylesheet" type="text/css" />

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
            
            var chkBoxList = document.getElementById(cbControl);
            var chkBoxCount = chkBoxList.getElementsByTagName("input");
            for (var i = 0; i < chkBoxCount.length; i++) {
                chkBoxCount[i].checked = state;
            }
            return false;
        }
        function CheckBoxPending(cb, txtDate) {
            var cbPending = document.getElementById(cb);
            var txtDateSearch = document.getElementById(txtDate);
            if (cbPending.checked == true) {
            /* ตอนที่ค้นหา งานค้าง ต้องให้ user ระบุวันที่เริ่ม ค้นหา งานค้างด้วย ไม่อย่างนั้นมันจะแสดงของเก่าทั้งหมด ซึ่งเป็นของเก่าก่อนที่จะมีระบบ Shelf*/
                alert('Please fill date to start find Pending Status.');
                txtDateSearch.focus();
                txtDateSearch.style.backgroundColor = "yellow";
            }
        }
    </script>    

</head>
<basefont face="MS Sans Serif, Helvetica, sans-serif" size="2">
<body topmargin="0" leftmargin="0" background="images/Back2.jpg">
    <form id="form1" runat="server">
    <table border="0" bgcolor="#800000" width="100%" cellspacing="1">
        <tr>
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Store&nbsp;</strong></big></big></em></font>
            </td>
            <td style="text-align: right;">
                <asp:DropDownList ID="ddlField" runat="server">
                    <asp:ListItem Value="DocNo">Doc No.</asp:ListItem>
                    <asp:ListItem Value="ProductName">Product Name</asp:ListItem>
                    <asp:ListItem Value="ProductID">Product ID</asp:ListItem>
                </asp:DropDownList>
                <font color="#00FFFF"><asp:TextBox ID="txtSearch" runat="server" Width="100px"></asp:TextBox>
            &nbsp;Date :&nbsp;<asp:Button ID="btnPrev" runat="server" CssClass="ACTION_BUTTON_MID" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="<-Prev" />
                        &nbsp;<asp:Button ID="btnNext" runat="server" CssClass="ACTION_BUTTON_MID" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="Next->" />                
                </font> &nbsp;<asp:TextBox ID="txtDateSearch" runat="server" Width="80px"></asp:TextBox><img src="/images/calendar.gif" width="16" height="16" style="cursor:pointer" id="cal-button1">
			<script type="text/javascript">
			    Calendar.setup(
				{
				    inputField: "txtDateSearch",         // ID of the input field
				    button: "cal-button1"       // ID of the button
				}
			  );
			</script>

                &nbsp;<asp:Button ID="btnFind" runat="server" CssClass="ACTION_BUTTON" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="Find" />
                &nbsp;&nbsp;&nbsp;&nbsp;</td>
        </tr>
        <tr>
            <td bgcolor="#808000">
                <font color="#00FFFF">&nbsp;Mode : List</font>
            </td>
            <td align="right" bgcolor="#808000">
            <table  border="0" cellpadding="0" cellspacing="0" width="100%">
            <tr>
            <td align="right"><asp:CheckBox ID="chkPending" runat="server" Text="Pending" OnClick="javascript: CheckBoxPending('chkPending','txtDateSearch')"/></td>
            <td align="right" Width="50"><input id="chkAll" type="checkbox" onclick="javascript: CheckBoxListSelect ('<%=chkWHID.ClientID %>','chkAll')" />All </td>
            <td align="right" Width="300"><asp:CheckBoxList ID="chkWHID" runat="server" RepeatDirection="Horizontal"></asp:CheckBoxList></td>
            </tr>
            </table>
                                
            </td>
        </tr>
    </table>
    <div>
        <asp:Label ID="lblErrorMsg" runat="server" Style="color: red; font-size: 16pt;
                        font-weight: bold;"></asp:Label>
        <asp:Repeater ID="rptStore" runat="server">
        <HeaderTemplate>
        <table border="0" width="100%" cellspacing="0" cellpadding="0" >
                                         <tr>
                                               <td rowspan="2" class="TdBorderThin ArBlack12B BG_LightRed2" align="center" >No.</td>
                                               <td rowspan="2" class="TdBorderThin ArBlack11 BG_LightRed2" align="center" >Doc Type</td>
                                               <td rowspan="2" class="TdBorderThin ArBlack12B BG_LightRed2" align="center" >Status</td>
                                               <td rowspan="2" class="TdBorderThin ArBlack12B BG_LightRed2" align="center" >Doc No</td>                                               
                                               <td rowspan="2" class="TdBorderThin ArBlack12B BG_LightRed2" align="center">Product Name</td>
                                               <td rowspan="2" class="TdBorderThin BG_LightRed2" style="font-size:xx-small" align="center">Location</td>
                                               <td colspan="2" class="TdBorderThin ArBlack12B BG_LightRed2" align="center">Quantity</td>
                                               <td rowspan="2" class="TdBorderThin ArBlack12B BG_LightRed2" align="center">Unit</td>
                                               <td colspan="2" class="TdBorderThin ArBlack12B BG_LightRed" align="center">Shelf</td>
                                               <td rowspan="2" class="TdBorderThin ArBlack12B BG_LightRed" align="center">Note</td>
                                               <td rowspan="2" class="TdBorderThin ArBlack12B BG_LightRed"></td>
                                         </tr>
                                         <tr>
                                                 <td width="50" class="TdBorderThin ArBlueGreen14B BG_LightRed2" align="center">+</td>
                                                 <td width="50" class="TdBorderThin ArRed14B BG_LightRed2" align="center">--</td>
                                                 <td width="100" class="TdBorderThin ArBlack12B BG_LightRed" align="center">No.</td>
                                                 <td width="50" class="TdBorderThin ArBlack12B BG_LightRed" align="center">Qty.</td>
                                        </tr>        
        </HeaderTemplate>
        <ItemTemplate>
                            <asp:Literal ID="litDocDate" runat="server"></asp:Literal>
                            <asp:Literal ID="litRow" runat="server"></asp:Literal>                                                                                       
        </ItemTemplate>
        <FooterTemplate></table></FooterTemplate>
        </asp:Repeater>

                                         
         
<font style="font-size:small; color:Blue; font-weight:bold;">&nbsp;Doc. Type Description :</font>
<ul style="margin: 5px 5px 5px 5px; font-size:small; color:Blue;" >
  <li>&nbsp;&nbsp;PO.&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;: Receive from Purchasing Order. </li>
  <li>&nbsp;&nbsp;WD.&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; : Withdraw (Ex. Withdraw from Maintenance System.)</li>
  <li>&nbsp;&nbsp;RT.&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; : Return.</li>
  <li>&nbsp;&nbsp;TF. IN&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;: Move from another location to here.</li>
  <li>&nbsp;&nbsp;TF. OUT&nbsp;&nbsp; : Move from here to another location.</li>
</ul>
<font style="font-size:small; color:Navy; font-weight:bold;">&nbsp;Status :</font>
<ul style="margin: 5px 5px 5px 5px; font-size:small; color:Navy;" >
  <li>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<font face='Wingdings' size='5pt'  style='color:#666666; font-weight:bolder; font-size:x-large;'>&#0075;</font>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;: Pending. </li>
  <li>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<font face='Wingdings' size='5pt'  style='color:orange; font-weight:bolder; font-size:x-large;'>&#0075;</font>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; : In-Process.</li>
  <li>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<font face='Wingdings' size='5pt'  style='color:green; font-weight:bolder; font-size:x-large;'>&#0074;</font>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; : Completed.</li>   
</ul>   
         
    </div>
     
    </form>
</body>
</html>
