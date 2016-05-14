<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StoreEntry.aspx.vb"
    Inherits="PurchaseLocal.StoreEntry"  EnableEventValidation="false" %>

<%@ Import Namespace="System.Data" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=windows-874">     
    <title>Store Entry</title>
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
        $(function() {
            $("#tabs").tabs();
        });
       
    </script>    

</head>
<basefont face="MS Sans Serif, Helvetica, sans-serif" size="2">
<body topmargin="0" leftmargin="0" background="images/Back2.jpg">
    <form id="form1" runat="server">
    <table border="0" bgcolor="#800000" width="100%" cellspacing="1">
        <tr>
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Store</strong></big></big></em></font></td>
            <td style="text-align: right;">
                 
                <asp:Button ID="btnBack" runat="server" CssClass="ACTION_BUTTON" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="<< Back" />&nbsp;&nbsp;
                <asp:Button ID="btnSave" runat="server" CssClass="ACTION_BUTTON" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="Save" />
                <asp:Button ID="btnSaveEdit" runat="server" CssClass="ACTION_BUTTON" Style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small; cursor: hand;" Text="SaveEdit" />
                &nbsp;&nbsp;&nbsp;&nbsp;</td>
        </tr>
        <tr>
            <td bgcolor="#808000">
                <font class="FontMS8" color="#00FFFF">&nbsp;Mode : Entry</font>
            </td>
            <td align="right" bgcolor="#808000">
                &nbsp;</td>
        </tr>
    </table>
    <div>
        <asp:Label ID="lblErrorMsg" runat="server" Style="color: red; font-size: 16pt;
                        font-weight: bold;"></asp:Label>
    </div>
        <asp:HiddenField ID="HMode" runat="server" />
        <asp:HiddenField ID="HCluster" runat="server" />
        <asp:HiddenField ID="HDocID" runat="server" />    
  <table width="100%" border="0" cellspacing="0" cellpadding="0">  
  <tr>
    <td   class="TdBorderThinBottom ArBlack12B BG_LightRed2">&nbsp;</td>
    <td   class="TdBorderThinBottom ArBlack12B BG_LightRed2">&nbsp;</td>
    <td   class="TdBorderThinBottom ArBlack12B BG_LightRed2">&nbsp;</td>
    <td   class="TdBorderThinBottom ArBlack12B BG_LightRed2">&nbsp;</td>
  </tr>
  <tr>
    <td class="TdBorderThin ArBlack12B BG_LightRed" align="right"  valign="top" >Doc No :</td>
    <td  class="TdBorderThin ArBlack12B BG_LightRed2"  valign="top"><asp:Literal ID="litDocNo" runat="server"></asp:Literal>
      </td>
    <td  class="TdBorderThin ArBlack12B BG_LightRed" align="right" valign="top">Doc Date :</td>
    <td  class="TdBorderThin ArBlack12B BG_LightRed2" valign="top"> <asp:Literal ID="litDocDate" runat="server"></asp:Literal></td>
  </tr>
  <tr>
    <td  class="TdBorderThin ArBlack12B BG_LightRed" align="right">&nbsp;  </td>
    <td  class="TdBorderThin ArBlack12B BG_LightRed2">&nbsp;</td>
    <td  class="TdBorderThin ArBlack12B BG_LightRed" align="right">Receive By :</td>
    <td  class="TdBorderThin ArBlack12B BG_LightRed2"><asp:DropDownList ID="ddlReceiveBy" runat="server"></asp:DropDownList></td>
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
                                    <td class="TdBorderThin ArBlack12B BG_LightRed" align="center">Shelf & Qty.</td>
                                    <td class="TdBorderThin ArBlack12B BG_LightRed" align="center">Note</td>
                                  </tr>    
    </HeaderTemplate>
    <ItemTemplate>
                                  <tr>
                                    <td class="TdBorderThin ArGray12 BG_LightRed2" align="center" ><asp:Literal ID="litNo" runat="server"></asp:Literal><asp:HiddenField ID="HItemNo" runat="server" /></td>
                                    <td class="TdBorderThin ArGray12 BG_LightRed2" ><asp:Literal ID="litProductNameShow" runat="server"></asp:Literal> &nbsp;&nbsp;[<asp:Literal ID="litProductID" runat="server"></asp:Literal>]</td>
                                    <td class="TdBorderThin ArGray12 BG_LightRed2" align="center" ><asp:Literal ID="litWHID" runat="server"></asp:Literal> 
                                    <br /> <div class="ArGray11">LotID : <asp:Literal ID="litLotID" runat="server"></asp:Literal></div></td>
                                    <td class="TdBorderThin ArGray11 BG_LightRed2" align="center" ><asp:Literal ID="litWHQty" runat="server"></asp:Literal></td>
                                    <td class="TdBorderThin ArGray11 BG_LightRed2" align="center" ><asp:Literal ID="litUnit" runat="server"></asp:Literal></td>
                                    <td class="TdBorderThin BG_LightRed2">
                                                                                            <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                                                                                  <tr>
                                                                                                    <td align="center"><asp:DropDownList ID="ddlLocationID1" runat="server" Width="100"></asp:DropDownList></td>
                                                                                                    <td><asp:TextBox ID="txtQuantity1" runat="server" Width='50px' style="text-align:center" ></asp:TextBox></td>
                                                                                                  </tr>
                                                                                                  <tr>
                                                                                                    <td align="center"><asp:DropDownList ID="ddlLocationID2" runat="server" Width="100"></asp:DropDownList></td>
                                                                                                    <td><asp:TextBox ID="txtQuantity2" runat="server" Width='50px' style="text-align:center" ></asp:TextBox></td>
                                                                                                  </tr>
                                                                                                  <tr>
                                                                                                    <td align="center"><asp:DropDownList ID="ddlLocationID3" runat="server" Width="100"></asp:DropDownList></td>
                                                                                                    <td><asp:TextBox ID="txtQuantity3" runat="server" Width='50px' style="text-align:center" ></asp:TextBox></td>
                                                                                                  </tr>
                                                                                                  <tr>
                                                                                                    <td align="center"><asp:DropDownList ID="ddlLocationID4" runat="server" Width="100"></asp:DropDownList></td>
                                                                                                    <td><asp:TextBox ID="txtQuantity4" runat="server" Width='50px' style="text-align:center" ></asp:TextBox></td>
                                                                                                  </tr>
                                                                                                  <tr>
                                                                                                    <td align="center"><asp:DropDownList ID="ddlLocationID5" runat="server" Width="100"></asp:DropDownList></td>
                                                                                                    <td><asp:TextBox ID="txtQuantity5" runat="server" Width='50px' style="text-align:center" ></asp:TextBox></td>
                                                                                                  </tr>
                                                                                            </table>    
                                                                        
                                      </td>
                                      <td class="TdBorderThin BG_LightRed2" align="center" >
                                       <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                       <tr><td><asp:TextBox ID="txtNote1" runat="server" Width='100px' ></asp:TextBox></td></tr> 
                                       <tr><td><asp:TextBox ID="txtNote2" runat="server" Width='100px' ></asp:TextBox></td></tr> 
                                       <tr><td><asp:TextBox ID="txtNote3" runat="server" Width='100px' ></asp:TextBox></td></tr> 
                                       <tr><td><asp:TextBox ID="txtNote4" runat="server" Width='100px' ></asp:TextBox></td></tr> 
                                       <tr><td><asp:TextBox ID="txtNote5" runat="server" Width='100px' ></asp:TextBox></td></tr>                                        
                                       </table>                                       
                                      </td>
                                      </tr>
    </ItemTemplate>
    <FooterTemplate></table></FooterTemplate>
    </asp:Repeater>  

                                  
                                     
     
     
     
     
     
    </form>
     
</body>
</html>
