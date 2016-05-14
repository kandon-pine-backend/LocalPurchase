<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StockTransferEntry.aspx.vb" Inherits="PurchaseLocal.StockTransferEntry"  EnableEventValidation="false" %>

<%@ Import Namespace="System.Data" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=windows-874">     
    <title>Transfer Entry</title>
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
        TH {font-family: MS Sans Serif; font-size: 8pt; background-color: #336600; color: #FFFFFF}
        .LABEL { color: #336600; font-weight: bold; text-align: right;
            width: 180px;
        }
    </style>

    <script src="script/jquery-1.4.4.min.js" type="text/javascript"></script>

    <script src="script/jquery-ui-1.8.10.custom.min.js" type="text/javascript"></script>

    <link href="script/ui-lightness/jquery-ui-1.8.10.custom.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" language="javascript">
       	function Lookup(wName)
	    {
		    window.open(wName, "LookUp", 'width=400, height=320, scrollbars=no, resizable=no,screenX=0,screenY=0')
		}
		/*PopupLot.aspx?productid={0}&whid={1}&companyname={2}&ctrllotid={3}&ctrllotsupplier={4}&ctrlunit={5}*/
		function LookupLot(productid,companyid, whid,  ctrllotid, ctrllotsupplier, ctrlquantity , ctrlunit) {
		    var productid_val = "";
		    var companyid_val = "";
		    var whid_val = "";
		    productid_val = document.getElementById(productid).value;
		    var e1 = document.getElementById(companyid);
		    companyid_val = e1.options[e1.selectedIndex].value;
		    var e2 = document.getElementById(whid);
		    if (e2.options.length > 0) { 
		     whid_val = e2.options[e2.selectedIndex].value;
		    }

		    if (productid_val != '' && companyid_val != '' && whid_val != '') {
		        window.open("PopupLot.aspx?productid=" + productid_val + "&companyid=" + companyid_val + "&whid=" + whid_val + "&ctrllotid=" + ctrllotid + "&ctrllotsupplier=" + ctrllotsupplier + "&ctrlquantity=" + ctrlquantity  + "&ctrlunit=" + ctrlunit, "_blank", 'screenX=0,screenY=0');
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
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Store</strong></big></big></em></font></td>
            <td style="text-align: right;">                 
            
            <table  border="0" bgcolor="#800000" width="100%" cellspacing="1">
            <tr><td align="right"><asp:Button ID="btnBack" runat="server" CssClass="ACTION_BUTTON" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="<< Back" />&nbsp;&nbsp;</td>
            <td width="50">            
            <asp:Panel ID="PanelTransferFrom" runat="server" Visible="false" >
            <asp:Button ID="btnSave" runat="server" CssClass="ACTION_BUTTON" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="  Save  " />
            <asp:Button ID="btnSaveEdit" runat="server" CssClass="ACTION_BUTTON" Style="font-family: MS Sans Serif, Tahoma; font-size: xx-small; cursor: hand;" Text="  Save Edit " />           
            </asp:Panel>
            <asp:Panel ID="PanelTransferTo" runat="server" Visible="false" >
            <asp:Button ID="btReceive" runat="server" CssClass="ACTION_BUTTON" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="  Receive  " />
            </asp:Panel>           
            </td></tr>
            </table>
            
            
            
            
            
            
            
                
                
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
        <asp:HiddenField ID="HTransferID" runat="server" />                    
  <table width="100%" border="0" cellspacing="0" cellpadding="0">  
  <tr>
    <td style="background-color:#00CC99; color:White; font-weight:bold" width="100" nowrap="nowrap"></td>
    <td align="center" style="background-color:#00CC99; color:White; font-weight:bold"  >From</td>
    <td align="center" colspan="2" style="background-color:Green; color:White; font-weight:bold" width="45%">To</td>
  </tr>
  <tr>
    <td align="right" valign="top" style="color:#00CC99; font-weight:bold" >From Date :</td>
    <td valign="top">&nbsp;<asp:TextBox ID="txtFromTransferDate" Width="80" runat="server" ondblclick="dblClk(this.id)"></asp:TextBox>
                    <img alt="" id="img1" src="images/calendar.gif" style="cursor: pointer" />
                    <script type="text/javascript">
                        Calendar.setup(
					{
					    inputField: "txtFromTransferDate",  // ID of the input field
					    button: "img1"       // ID of the button
					}
				  );
               </script>
      </td>
    <td class="LABEL" align="right"  valign="middle"  > Receive Date :</td>
    <td valign="top">&nbsp;
                <asp:TextBox ID="txtToTransferDate" Width="80" runat="server" ondblclick="dblClk(this.id)"></asp:TextBox>
                    <img alt="" id="img2" src="images/calendar.gif" style="cursor: pointer" />
                    <script type="text/javascript">
                        Calendar.setup(
					{
					    inputField: "txtToTransferDate",  // ID of the input field
					    button: "img2"       // ID of the button
					}
				  );
               </script></td>
  </tr>
  <tr>
    <td  style="color:#00CC99; font-weight:bold"  align="right" valign="middle">From </td>
    <td >
        <table border="0" cellspacing="0" cellpadding="5" width="400" >
        <tr>
        <td style="color:#00CC99; font-weight:bold" align="right"  width="80">Company :</td>
        <td width="100">
            <asp:DropDownList ID="ddlFromCompanyID" runat="server" AutoPostBack="True"></asp:DropDownList></td>
        <td style="color:#00CC99; font-weight:bold" align="right" width="80" >Location :</td>
        <td><asp:DropDownList ID="ddlFromWHID" runat="server"></asp:DropDownList></td>
        </tr>    
        </table>    
    </td>
    <td class="LABEL" align="right"  valign="middle" >To Location :</td>
    <td valign="middle"  >&nbsp;<asp:DropDownList ID="ddlToWHID" runat="server"></asp:DropDownList>
      </td>
  </tr>
    <tr>
    <td style="color:#00CC99; font-weight:bold" align="right" valign="middle">To </td>
    <td align="left" ><table border="0" cellspacing="0" cellpadding="5" width="400" >
        <tr>
        <td style="color:#00CC99; font-weight:bold" align="right" width="80" >Company :</td>
        <td ><asp:DropDownList ID="ddlToCompanyID" runat="server"></asp:DropDownList></td>        
        </tr>
        </table></td>
    <td align="right" class="LABEL" valign="middle">Receive By :</td>
    <td >&nbsp;<asp:DropDownList ID="ddlToUserName" runat="server"></asp:DropDownList></td>
  </tr> 
    <tr>
    <td style="color:#00CC99; font-weight:bold" align="right" valign="middle">Send By </td>
    <td align="left" >&nbsp;<asp:DropDownList ID="ddlFromUserName" runat="server"></asp:DropDownList></td>
    <td align="right" class="LABEL" valign="top">&nbsp;</td>        
    <td >&nbsp;</td>
  </tr> 
</table>
     <asp:Repeater ID="rptTransferDetail" runat="server">
    <HeaderTemplate>
                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                  <tr>
                                    <th class="BorderThinWhite" align="center">No</th>
                                    <th class="BorderThinWhite" align="center">ProductName</th>
                                    <th class="BorderThinWhite" align="center">From Lot ID</th>                                     
                                    <th class="BorderThinWhite" align="center">Lot Supplier</th>
                                    <th class="BorderThinWhite" align="center">Qty.</th>
                                    <th class="BorderThinWhite" align="center">Unit</th>                                    
                                    
                                  </tr>    
    </HeaderTemplate>
    <ItemTemplate>
                                  <tr>
                                    <td class="BorderThinWhite" align="center" ><asp:Literal ID="litNo" runat="server"></asp:Literal><asp:HiddenField ID="HItemNo" runat="server" /></td>
                                    <td class="BorderThinWhite" >
                                        <asp:TextBox ID="txtFromProductID" runat="server" Width="80"></asp:TextBox>
                                        <asp:TextBox ID="txtFromProductName" runat="server" Width="350"></asp:TextBox>&nbsp;
                                        <asp:Image ID="imgProductSearch" runat="server" Height="22px" ImageUrl="images/Search-icon.gif" Style="cursor: pointer;" />                                    
                                    </td>
                                    <td class="BorderThinWhite" align="center" ><asp:TextBox ID="txtFromLotID" runat="server" Width="50"></asp:TextBox>&nbsp;
                                    <asp:Image ID="imgLotSearch" runat="server" Height="22px" ImageUrl="images/Search-icon.gif" Style="cursor: pointer;" />                                    
                                    </td>
                                    <td class="BorderThinWhite" align="center" ><asp:TextBox ID="txtFromLotSupplier" runat="server" Width="80"></asp:TextBox></td>
                                    <td class="BorderThinWhite" align="center" ><asp:TextBox ID="txtFromQuantity" runat="server" Width="80"></asp:TextBox></td>
                                    <td class="BorderThinWhite" align="center" ><asp:TextBox ID="txtFromUnit" runat="server" Width="50"></asp:TextBox></td>                                    
                                   </tr>
    </ItemTemplate>
    <FooterTemplate></table></FooterTemplate>
    </asp:Repeater>  

                                  
                                     
     <!-- div Popup Product -->
    <div class="sample_popup" id="popup_product" style="display: none;">
        <div class="menu_form_header" id="popup_product_drag">
            <img class="menu_form_exit" id="popup_product_exit" src="images/form_exit.png" alt="" />
            &nbsp;&nbsp;&nbsp;::: Product List :::
        </div>
        <div class="menu_form_body" id="divProduct" runat="server">
            <iframe id="FramePopup_Product" src="" width='580px' height='300'></iframe>
        </div>
    </div>
     
     
     
     
    </form>
     
</body>
</html>
