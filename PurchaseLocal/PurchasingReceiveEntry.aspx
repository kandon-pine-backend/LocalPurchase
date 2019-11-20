<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchasingReceiveEntry.aspx.vb"
    Inherits="PurchaseLocal.PurchasingReceiveEntry"  EnableEventValidation="false" %>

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
    <title>Purchasing Entry</title>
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
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Stock : Receive&nbsp;</strong></big></big></em></font>
            </td>
            <td style="text-align: right;">
               
                <font color="#00FFFF">Receive.ID:</font> &nbsp;<asp:TextBox ID="txtReceiveID" runat="server" Width="100px"></asp:TextBox>
                &nbsp;<asp:Button ID="btnFind" runat="server" CssClass="ACTION_BUTTON" Style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small; cursor: hand;" Text="Find" />
                &nbsp;&nbsp;&nbsp;&nbsp;</td>
        </tr>
        <tr>
            <td bgcolor="#808000">
                <font class="FontMS8" color="#00FFFF">&nbsp;Mode : Entry</font>
            </td>
            <td align="right" bgcolor="#808000">
                <asp:Button ID="btSave" runat="server" Text=" Save " CssClass="ACTION_BUTTON_MID" Style="cursor: hand;" />&nbsp;
                <input type="reset" value=" Reset " name="btReset" class="ACTION_BUTTON_MID" style="cursor: hand;" />&nbsp;
            </td>
        </tr>
    </table>
    <div>
        <table border="0" width="100%" cellspacing="1">
            <tr>
                <td align="Left">
                    <asp:Label ID="lblStatus" runat="server" Font-Bold="true"></asp:Label>&nbsp;
                </td>
                <td align="left">
                    <asp:Label ID="lblCompany" runat="server" Style="color: #8c2e00; font-size: 16pt;
                        font-weight: bold;"></asp:Label>
                </td>
                <td align="right">                    
                    <asp:Label ID="lblErrorMsg" runat="server" Style="color: red; font-size: 16pt;
                        font-weight: bold;"></asp:Label>
                </td>
            </tr>
        </table>
        <table border="0" width="100%" cellspacing="1" cellpadding="0">
            <tr>
                <td class="Label" width="15%">
                    P/O ID :
                </td>
                <td class="Data" width="50%">
                    <asp:Label ID="lblPOID" runat="server"></asp:Label>
                </td>
                <td class="Label" width="15%">
                    Date :
                </td>
                <td class="Data" width="20%" nowrap>
                    <asp:Label ID="lblDateOrder" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="Label">
                    Supplier :
                </td>
                <td class="Data" nowrap colspan="3" style='vertical-align: middle'>
                    <asp:HiddenField ID="hidSupplierID" runat="server" />
                    <a href="../Entry/SupplierView.asp?btMove=Find&cFind=<%=hidSupplierID.value %>">
                        <asp:Label ID="lblSupplier" runat="server"></asp:Label></a>
                </td>
            </tr>
            <tr>
                <td class="Label">
                    Contact :
                </td>
                <td class="Data" nowrap>
                    <asp:Label ID="lblContact" runat="server"></asp:Label>
                </td>
                <td class="Label">
                    Tel :
                </td>
                <td class="Data" nowrap>
                    <asp:Label ID="lblTel" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="Label">
                    Payment :
                </td>
                <td class="Data" nowrap style='vertical-align: middle'>
                    <asp:Label ID="lblPayment" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblCredit" runat="server" Text="0"></asp:Label>
                    &nbsp;Days
                </td>
                <td class="Label">
                    Date of Delivery :
                </td>
                <td class="Data" nowrap>
                    <asp:Label ID="lblDateOfDelivery" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="Label">
                    Invoice :
                </td>
                <td class="Data" nowrap style='vertical-align: middle'>
                    <asp:Label ID="lblLastInvNo" runat="server"></asp:Label>
                </td>
                <td class="Label">
                    Invoice Date :
                </td>
                <td class="Data" nowrap>
                    <asp:Label ID="lblInvoiceDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="Label">
                    Tax Invoice :
                </td>
                <td class="Data" nowrap style='vertical-align: middle'>
                    <asp:Label ID="lblTax" runat="server"></asp:Label>
                </td>
                <td class="Label">
                    Tax Date :
                </td>
                <td class="Data" nowrap>
                    <asp:Label ID="lblTaxDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td nowrap class="Label1">
                    Lot Shipment :</td>
                <td class="Data1" nowrap><asp:Label ID="lLotShipment" runat="server"></asp:Label></td>
                <td class="Label1">
                    Receive Date :
                </td>
                <td class="Data1">
                    <asp:TextBox ID="txtReceiveDate" runat="server" ondblclick="dblClk(this.id)"></asp:TextBox>
                    <img alt="" id="imgDateArrive" src="images/calendar.gif" style="cursor: pointer" />

                    <script type="text/javascript">
                        Calendar.setup(
					{
					    inputField: "txtReceiveDate",  // ID of the input field
					    button: "imgDateArrive"       // ID of the button
					}
				  );
                    </script>
                </td>
            </tr>
            <tr>
                <td nowrap class="Label1">
                    <font style="display: none">EstimateArr (date) :</font>
                </td>
                <td class="Data1" nowrap>
                    &nbsp;</td>
                <td class="Label1">
                    Receive By :
                </td>
                <td class="Data1">
                   <asp:DropDownList ID="ddlReceiveBy" runat="server"></asp:DropDownList>                                
                </td>
            </tr>
            <tr>
                <td nowrap class="Label1">
                    <font style="display: none">Information (date) :</font>
                </td>
                <td class="Data1" nowrap>
                    &nbsp;</td>
     &nbsp;</td>
                <td class="Label1">
                     
                </td>
                <td class="Data1">
                     
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    
                          
                                <asp:Repeater ID="rptReceive" runat="server">
                                    <HeaderTemplate>
                                        <table border="0" width="100%" cellspacing="1">
                                            <tr>
                                                <th>No.</th>
                                                <th>Description</th>
                                                <th>PO. Qty</th>
                                                <th>Unit</th>  
                                                <th>Pack</th>
                                                <th>Lot Supplier</th>                                              
                                                <th>Receive Qty</th>
                                                <th>Location</th>                                           
                                                <th>Note</th>
                                            </tr>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                            <tr class="tbDetail0">
                                            <td valign="top" align="center">
                                                <asp:Label ID="lblNo" runat="server" Text='<%#Eval("No") %>'></asp:Label>
                                                <asp:HiddenField ID="hidNo" runat="server" Value='<%#Eval("No") %>' />
                                            </td>
                                            <td nowrap valign="top" >
                                                PR No : <a href="../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%#Eval("PRNO")%>"><%#Eval("PRNO")%></a>
                                                <br />
                                                <asp:HiddenField ID="hidProductId" runat="server" Value='<%#Eval("ProductID") %>' />
                                                <a href='../Entry/ProductView.asp?btMove=Find&cFind=<%#Eval("ProductID") %>'><asp:Label ID="lblProduct" runat="server" Text='<%#Eval("ProductName") %>'></asp:Label></a>
                                                <asp:Label ID="lblSProductName" runat="server" Style="border-bottom: black 1px dotted;  border-left: 0px; border-top: 0px; border-right: 0px; background-color: Transparent;" Text='<%#Eval("SProductName") %>' ></asp:Label>                                                
                                                <asp:HiddenField ID="HidPRNO" runat="server" Value='<%#Eval("PRNO") %>' />
                                                <asp:HiddenField ID="hidItemNo" runat="server" Value='<%#Eval("ItemNO") %>' />
                                            </td>
                                            <td valign="top" align="right">
                                                <asp:Label ID="lblTotalQty" runat="server" Text='<%#FormatNumber(Eval("TotalQty"),2) %>'></asp:Label>
                                            </td>
                                            <td valign="top">
                                                <asp:Label ID="lblPUnit" runat="server" Text='<%#Eval("Unit") %>'></asp:Label>
                                            </td>  
                                            <td valign="top">
                                                <asp:Label ID="lblPack" runat="server" Text='<%#Eval("Pack") %>'></asp:Label>                                                
                                            </td>                      
                                            <td valign="top" align="center">
                                                    <table width="100%" border="0" cellspacing="2" cellpadding="0"  bordercolor = "#FFCCFF">
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtLotSupplier1" runat="server" Width='100px' style="text-align:center" ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom">&nbsp;</td></tr>
                                                      <tr><td class="TdBorderThinBottom">&nbsp;</tr>
                                                      <tr><td class="TdBorderThinBottom">&nbsp;</tr>
                                                      <tr><td class="TdBorderThinBottom">&nbsp;</tr>
                                                    </table>
                                            </td>                      
                                            <td valign="top" align="right">
                                                    <table width="100%" border="0" cellspacing="2" cellpadding="0"  bordercolor = "#FFCCFF">
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveQuantity1" runat="server" Width='100px' style="text-align:center" ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveQuantity2" runat="server" Width='100px' style="text-align:center" ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveQuantity3" runat="server" Width='100px' style="text-align:center" ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveQuantity4" runat="server" Width='100px' style="text-align:center" ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveQuantity5" runat="server" Width='100px' style="text-align:center" ></asp:TextBox></td></tr>
                                                    </table>
                                            </td>
                                            <td valign="top" align="right">
                                                    <table width="100%" border="0" cellspacing="0" cellpadding="0"  bordercolor = "#FFCCFF">
                                                      <tr><td class="TdBorderThinBottom"><asp:DropDownList ID="ddlReceiveWHID1" runat="server"></asp:DropDownList></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:DropDownList ID="ddlReceiveWHID2" runat="server"></asp:DropDownList></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:DropDownList ID="ddlReceiveWHID3" runat="server"></asp:DropDownList></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:DropDownList ID="ddlReceiveWHID4" runat="server"></asp:DropDownList></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:DropDownList ID="ddlReceiveWHID5" runat="server"></asp:DropDownList></td></tr>
                                                    </table>
                                            </td>                                       
                                            <td valign="top">
                                                    <table width="100%" border="0" cellspacing="0" cellpadding="0"  bordercolor = "#FFCCFF">
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveNote1" runat="server" Width='200px' ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveNote2" runat="server" Width='200px' ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveNote3" runat="server" Width='200px' ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveNote4" runat="server" Width='200px' ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveNote5" runat="server" Width='200px' ></asp:TextBox></td></tr>
                                                    </table>
                                            </td>                                            
                                        </tr>
                                    </ItemTemplate>
                                    <AlternatingItemTemplate>
                                            <tr class="tbDetail1">
                                             <td valign="top" align="center">
                                                <asp:Label ID="lblNo" runat="server" Text='<%#Eval("No") %>'></asp:Label>
                                                <asp:HiddenField ID="hidNo" runat="server" Value='<%#Eval("No") %>' />
                                            </td>
                                            <td nowrap valign="top" >
                                                PR No : <a href="../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%#Eval("PRNO")%>"><%#Eval("PRNO")%></a>
                                                <br />
                                                <asp:HiddenField ID="hidProductId" runat="server" Value='<%#Eval("ProductID") %>' />
                                                <a href='../Entry/ProductView.asp?btMove=Find&cFind=<%#Eval("ProductID") %>'><asp:Label ID="lblProduct" runat="server" Text='<%#Eval("ProductName") %>'></asp:Label></a>
                                                <asp:Label ID="lblSProductName" runat="server" Style="border-bottom: black 1px dotted;  border-left: 0px; border-top: 0px; border-right: 0px; background-color: Transparent;" Text='<%#Eval("SProductName") %>' ></asp:Label>                                                
                                                <asp:HiddenField ID="HidPRNO" runat="server" Value='<%#Eval("PRNO") %>' />
                                                <asp:HiddenField ID="hidItemNo" runat="server" Value='<%#Eval("ItemNO") %>' />
                                            </td>
                                            <td valign="top" align="right">
                                                <asp:Label ID="lblTotalQty" runat="server" Text='<%#FormatNumber(Eval("TotalQty"),2) %>'></asp:Label>
                                            </td>
                                            <td valign="top">
                                                <asp:Label ID="lblPUnit" runat="server" Text='<%#Eval("Unit") %>'></asp:Label>
                                            </td>      
                                            <td valign="top">
                                                <asp:Label ID="lblPack" runat="server" Text='<%#Eval("Pack") %>'></asp:Label>                                                
                                            </td>            
                                            <td valign="top" align="center">
                                                    <table width="100%" border="0" cellspacing="2" cellpadding="0"  bordercolor = "#FFCCFF">
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtLotSupplier1" runat="server" Width='100px' style="text-align:center" ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom">&nbsp;</td></tr>
                                                      <tr><td class="TdBorderThinBottom">&nbsp;</tr>
                                                      <tr><td class="TdBorderThinBottom">&nbsp;</tr>
                                                      <tr><td class="TdBorderThinBottom">&nbsp;</tr>
                                                    </table>
                                            </td>                             
                                            <td valign="top" align="right">
                                                    <table width="100%" border="0" cellspacing="2" cellpadding="0"  bordercolor = "#FFCCFF">
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveQuantity1" runat="server" Width='100px' style="text-align:center" ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveQuantity2" runat="server" Width='100px' style="text-align:center" ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveQuantity3" runat="server" Width='100px' style="text-align:center" ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveQuantity4" runat="server" Width='100px' style="text-align:center" ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveQuantity5" runat="server" Width='100px' style="text-align:center" ></asp:TextBox></td></tr>
                                                    </table>
                                            </td>
                                            <td valign="top" align="right">
                                                    <table width="100%" border="0" cellspacing="0" cellpadding="0"  bordercolor = "#FFCCFF">
                                                      <tr><td class="TdBorderThinBottom"><asp:DropDownList ID="ddlReceiveWHID1" runat="server"></asp:DropDownList></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:DropDownList ID="ddlReceiveWHID2" runat="server"></asp:DropDownList></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:DropDownList ID="ddlReceiveWHID3" runat="server"></asp:DropDownList></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:DropDownList ID="ddlReceiveWHID4" runat="server"></asp:DropDownList></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:DropDownList ID="ddlReceiveWHID5" runat="server"></asp:DropDownList></td></tr>
                                                    </table>
                                            </td>                                       
                                            <td valign="top">
                                                    <table width="100%" border="0" cellspacing="0" cellpadding="0"  bordercolor = "#FFCCFF">
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveNote1" runat="server" Width='200px' ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveNote2" runat="server" Width='200px' ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveNote3" runat="server" Width='200px' ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveNote4" runat="server" Width='200px' ></asp:TextBox></td></tr>
                                                      <tr><td class="TdBorderThinBottom"><asp:TextBox ID="txtReceiveNote5" runat="server" Width='200px' ></asp:TextBox></td></tr>
                                                    </table>
                                            </td>                                            
                                        </tr>
                                    </AlternatingItemTemplate>
                                    <FooterTemplate>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                            
            </td>
            </tr>
            <tr>
                <td colspan="4">
                   <table border="0" width="100%" cellspacing="1" cellpadding="0">
                        <tr>
                            <td class="Label1" nowrap>
                                Request By :            </td>
                            <td class="Label1" nowrap colspan="5" style="text-align: left">
                                <asp:Label ID="lblRequestBy" runat="server"></asp:Label>
                                &nbsp;<font color="blue">[<asp:Label ID="lblDivisionRequest" runat="server"></asp:Label>
                                    ]</font>
                            </td>
                            <td class="Label" nowrap>
                               
                            </td>
                            <td class="Label" style="text-align: right">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td class="Label1" nowrap>
                                For :
                            </td>
                            <td class="Label1" colspan="5" nowrap style="text-align: left">
                                <asp:Label ID="lblFor" runat="server"></asp:Label>
                                &nbsp;<font color="blue">[<asp:Label ID="lblDivisionFor" runat="server"></asp:Label>]</font>
                            </td>
                            <td class="Label" nowrap>
                                
                            </td>
                            <td class="Label" style="text-align: right">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td class="Label1" nowrap>
                                P/R No :
                            </td>
                            <td class="Label1" style="text-align: left">
                                <a href="../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%=lblPRNo.text%>">
                                    <asp:Label ID="lblPRNo" runat="server"></asp:Label>
                                </a>
                            </td>
                            <td class="Label1" nowrap>
                                Date :
                            </td>
                            <td class="Label1" style="text-align: left">
                                <asp:Label ID="lblPRDate" runat="server"></asp:Label>
                            </td>
                            <td class="Label1" nowrap>
                                Repair No :
                            </td>
                            <td class="Label1" style="text-align: left">
                                <asp:Label ID="lblRepairNo" runat="server"></asp:Label>
                            </td>
                            <td class="Label" nowrap>
                                 
                            </td>
                            <td class="Label" style="text-align: right">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td class="Label1">
                                Compare:
                            </td>
                            <td colspan="5" class="Label1" style="text-align: left">
                                <asp:Label ID="lblCompare" runat="server" Style="width: 60%"></asp:Label>
                            </td>
                            <td class="Label">
                                
                            </td>
                            <td class="Label" style="text-align: right">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td class="Label1" nowrap>
                                Approve By :
                            </td>
                            <td class="Label1" style="text-align: left">
                                <asp:Label ID="lblApproveBy" runat="server" Style="width: 60%"></asp:Label></a>
                            </td>
                            <td class="Label1" nowrap>
                                Approve Date :
                            </td>
                            <td class="Label1" style="text-align: left" colspan="3">
                                <asp:Label ID="lblApproveDate" runat="server" Style="width: 60%"></asp:Label></a>
                            </td>
                            <td class="Label">
                                 
                            </td>
                            <td class="Label" style="text-align: right">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td class="Label1">
                                &nbsp;
                            </td>
                            <td colspan="5" class="Label1" style="text-align: left">
                                &nbsp;
                            </td>
                            <td class="Label" nowrap>
                                Purchasing Officer :
                            </td>
                            <td class="Label" style="text-align: left">
                                <asp:Label ID="lblPurchaseOfficer" runat="server" Style="width: 60%"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
          
            
        </table>
    </div>
     
    <asp:HiddenField ID="hidPOID" runat="server" />
    <asp:HiddenField ID="hidRID" runat="server" />
    <asp:HiddenField ID="hidMode" runat="server" />
    <asp:HiddenField ID="HidReceiveID" runat="server" />
    </form>
</body>
</html>
