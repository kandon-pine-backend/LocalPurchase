<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StoreView.aspx.vb"
    Inherits="PurchaseLocal.StoreView"  EnableEventValidation="false" %>

<%@ Import Namespace="System.Data" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=windows-874">     
    <title>Store View</title>
    <link href="css/dataentry.css" rel="stylesheet" type="text/css" />
    <link href="css/MoveLight.css" rel="stylesheet" type="text/css" />
    <link href="script/jscalendar/skins/aqua/theme.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="script/jscalendar/calendar.js"></script>

    <script type="text/javascript" src="script/jscalendar/lang/calendar-en.js"></script>

    <script src="script/jscalendar/calendar-setup.js" type="text/javascript"></script>

    <script src="script/script.js" type="text/javascript"></script>

    <script src="script/popup-windows.js" type="text/javascript"></script>     

</head>
<basefont face="MS Sans Serif, Helvetica, sans-serif" size="2">
<body topmargin="0" leftmargin="0" background="images/Back2.jpg">
    <form id="form1" runat="server">
    <table border="0" bgcolor="#800000" width="100%" cellspacing="1">
        <tr>
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Store</strong></big></big></em></font></td>
            <td style="text-align: right;">
                
                <asp:Button ID="btnList" runat="server" CssClass="ACTION_BUTTON_MID" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="  List  "/>
                <asp:Button ID="btnUpdateStock" runat="server" CssClass="ACTION_BUTTON_GREEN" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="Completed!" Visible="false" />
                <asp:Button ID="btnRollback" runat="server" CssClass="ACTION_BUTTON_Orange" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="Rollback" Visible="false" />
                <asp:Button ID="btnDel" runat="server" CssClass="ACTION_BUTTON_Orange" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="Delete" Visible="false" />&nbsp;&nbsp;
                <asp:Button ID="btnEdit" runat="server" CssClass="ACTION_BUTTON_LightSoftBlue" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="Edit" Visible="false" />
                &nbsp;&nbsp;&nbsp;&nbsp;</td>
        </tr>
        <tr>
            <td bgcolor="#808000">
                <font color="#00FFFF">&nbsp;Mode : Entry</font>
            </td>
            <td align="right" bgcolor="#808000">
                &nbsp;</td>
        </tr>
    </table>
    <div>
        <asp:Label ID="lblErrorMsg" runat="server" Style="color: red; font-size: 16pt;
                        font-weight: bold;"></asp:Label>
    </div>
        <asp:HiddenField ID="HCluster" runat="server" />
        <asp:HiddenField ID="HDocID" runat="server" />    
  <table width="100%" border="0" cellspacing="0" cellpadding="0">  
  <tr>
    <td   class="TdBorderThinBottom  BG_LightRed2">&nbsp;</td>
    <td   class="TdBorderThinBottom  BG_LightRed2">&nbsp;</td>
    <td   class="TdBorderThinBottom  BG_LightRed2">&nbsp;</td>
    <td   class="TdBorderThinBottom  BG_LightRed2">&nbsp;</tr>
  <tr>
    <td class="TdBorderThin ArBlack12B BG_LightRed" align="right"  valign="top" >Doc No :</td>
    <td  class="TdBorderThin ArBlack12B BG_LightRed2"  valign="top"><asp:Literal ID="litDocNo" runat="server"></asp:Literal>
      </td>
    <td  class="TdBorderThin ArBlack12B BG_LightRed" align="right" valign="top">Doc Date :</td>
    <td  class="TdBorderThin ArBlack12B BG_LightRed2" valign="top"><asp:Literal ID="litDocDate" runat="server"></asp:Literal></td>
  </tr>
  <tr>
    <td  class="TdBorderThin ArBlack12B BG_LightRed" align="right">Direction :</td>
    <td  class="TdBorderThin ArBlack12B BG_LightRed2"><asp:Literal ID="litDirection" runat="server"></asp:Literal>&nbsp;</td>
    <td  class="TdBorderThin ArBlack12B BG_LightRed" align="right">Receive By :</td>
    <td  class="TdBorderThin ArBlue12B BG_LightRed2"><asp:Literal ID="litReceiveBy" runat="server"></asp:Literal></td>
  </tr>
</table>
    <asp:Repeater ID="rptStoreDetail" runat="server">
    <HeaderTemplate>
                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                  <tr>
                                    <td class="TdBorderThin ArBlack12B BG_LightRed" align="center">No</td>
                                    <td class="TdBorderThin ArBlack12B BG_LightRed" align="center">ProductName</td>
                                    <td class="TdBorderThin ArBlack12B BG_LightRed" align="center">Location</td>
                                    <td class="TdBorderThin ArBlack12B BG_LightRed" align="center">Qty.</td>
                                    <td class="TdBorderThin ArBlack12B BG_LightRed" align="center">Unit</td>
                                    <td class="TdBorderThin ArBlack12B BG_LightRed" align="center"><table border="0" cellpadding="0" cellspacing="0" width="200"><tr><td width="150" align="center">Shelf</td><td width="50" align="center">Qty.</td></tr></table></td>
                                    <td class="TdBorderThin ArBlack12B BG_LightRed" align="center">Note</td>
                                  </tr>    
    </HeaderTemplate>
    <ItemTemplate>
                                  <tr>
                                    <td class="TdBorderThin ArGray12 BG_LightRed2" align="center" ><asp:Literal ID="litNo" runat="server"></asp:Literal><asp:HiddenField ID="HItemNo" runat="server" /></td>
                                    <td class="TdBorderThin ArGray12 BG_LightRed2" ><asp:Literal ID="litProductNameShow" runat="server"></asp:Literal>&nbsp;&nbsp;[<asp:Literal ID="litProductID" runat="server"></asp:Literal>]</td>
                                    <td class="TdBorderThin ArGray12 BG_LightRed2" align="center" ><asp:Literal ID="litWHID" runat="server"></asp:Literal> 
                                    <br /> <div style="font-size:xx-small; color:Silver;" >LotID : <asp:Literal ID="litLotID" runat="server"></asp:Literal></div></td>
                                    <td class="TdBorderThin ArBlue12B BG_LightRed2" align="center" ><asp:Literal ID="litWHQty" runat="server"></asp:Literal></td>
                                    <td class="TdBorderThin ArGray11 BG_LightRed2" align="center" ><asp:Literal ID="litUnit" runat="server"></asp:Literal></td>
                                    <td class="TdBorderThin ArBlue12B BG_LightRed2" align="center"><asp:Literal ID="litLocationIDQty" runat="server"></asp:Literal></td>
                                    <td class="TdBorderThin BG_LightRed2" align="center" ><asp:Literal ID="litNote" runat="server"></asp:Literal></td>
                                  </tr>
    </ItemTemplate>
    <FooterTemplate></table></FooterTemplate>
    </asp:Repeater>  

                                  
                                     
     
     
     
     
     
    </form>
     
</body>
</html>
