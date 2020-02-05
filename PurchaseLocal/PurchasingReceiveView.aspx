<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchasingReceiveView.aspx.vb"
    Inherits="PurchaseLocal.PurchasingReceiveView"  EnableEventValidation="false" %>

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
               <asp:Button ID="btBack" runat="server" Text="<< Back" CssClass="ACTION_BUTTON_MID" Style="font-family: MS Sans Serif, Tahoma; font-size: xx-small; cursor: hand;" />&nbsp;&nbsp;
               <asp:Button ID="btAddReceive" Text=" Receive " runat="server"  CssClass="ACTION_BUTTON_GREEN" Style="cursor: hand;" Visible="False" />     
                &nbsp;&nbsp;&nbsp;&nbsp;</td>
        </tr>
        <tr>
            <td bgcolor="#808000">
                <font class="FontMS8" color="#00FFFF">&nbsp;Mode : Entry</font>
            </td>
            <td align="right" bgcolor="#808000">
                 <input type="button" value="Print" style="font-family:  Tahoma; font-size: 9pt;
                    cursor: hand;" name="btMode" class="BUTTON" onclick="window.open('../Entry/StockReceivePreview.asp?LotShipment=<%=lLotShipment.Text %>', 'DisplayWindow', 'menubar=yes, scrollbars=yes, top=0, left=0, height=728, width=1024' )" />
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
                    <a href="../Entry/SupplierView.asp?btMove=Find&cFind=<%=hidSupplierID.Value %>">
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
                   
                </td>
                <td class="Data1"></td>
            </tr>
            <tr>
                <td colspan="4">
                
                
                
                
                     <asp:Repeater ID="rptReceiveAll" runat="server">
                     <ItemTemplate>
                     <table width="100%" border="1"  cellspacing="0" cellpadding="2" style="border-color:#660066" class="TdBorderThinTop"><tr><td align="center" style="color:Blue" class="BG_SoftRedB TdBorderThinTop">Receive Date :&nbsp;<asp:Literal ID="litReceiveDate" runat="server"></asp:Literal>&nbsp;&nbsp;&nbsp;&nbsp;By :&nbsp;<asp:Literal ID="litReceiveBy" runat="server"></asp:Literal></td>
                     <td class="BG_SoftRedB TdBorderThinTop" width="300" >
                                            <asp:Button ID="btPrintSticker" runat="server" Text=" Print Sticker " CssClass="ACTION_BUTTON_LightBlue" Style="cursor: hand;" />&nbsp;      
                                            <asp:Button ID="btUpdateStock" runat="server" Text=" Update Stock " CssClass="ACTION_BUTTON_GREEN" Style="cursor: hand;" />&nbsp;
                                            <asp:Button ID="btEdit" runat="server" Text=" Edit " CssClass="ACTION_BUTTON_MID" Style="cursor: hand;" />&nbsp;
                                            <asp:Button ID="btDel" runat="server" Text=" Delete " CssClass="ACTION_BUTTON_Orange" Style="cursor: hand;" />&nbsp;
                                            <asp:Button ID="btRollback" runat="server" Text=" Rollback " CssClass="ACTION_BUTTON_Plum" Style="cursor: hand;" />&nbsp;
                     </td></tr>                     
                    </table>
                                            <asp:Repeater ID="rptReceive" runat="server">
                                                    <HeaderTemplate>
                                                        <table border="1" width="100%" cellspacing="0" cellpadding="2" style="border-color:#660066" class="TdBorderThinTop">
                                                            <tr>
                                                                <td class="BG_SoftRedB TdBorderThin" width="2%">No.</td>
                                                                <td class="BG_SoftRedB TdBorderThin" width="30%">Description</td>
                                                                <td class="BG_SoftRedB TdBorderThin" style="font-size:smaller" width="3%">LotID</td>
                                                                <td class="BG_SoftRedB TdBorderThin" >LotSupplier</td>
                                                                <td class="BG_SoftRedB TdBorderThin" width="5%">PO. Qty</td>
                                                                <td class="BG_SoftRedB TdBorderThin" width="5%">Unit</td>   
                                                                <td class="BG_SoftRedB TdBorderThin" style="font-size:smaller"  width="5%">Net Unit Cost</td>                                                 
                                                                <td class="BG_SoftRedB TdBorderThin" width="10%">Receive Qty</td>
                                                                <td class="BG_SoftRedB TdBorderThin" width="5%">Location</td>                                                                
                                                                <td class="BG_SoftRedB TdBorderThin" >Note</td>
                                                            </tr>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                            <tr class="tbDetail0">
                                                            <td valign="top" align="center"  class="TdBorderThin" >
                                                                <asp:Label ID="lblNo" runat="server" Text='<%#Eval("No") %>'></asp:Label>
                                                                <asp:HiddenField ID="hidNo" runat="server" Value='<%#Eval("No") %>' />
                                                            </td>
                                                            <td nowrap valign="top" class="TdBorderThin" >
                                                                PR No : <a href="../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%#Eval("PRNO")%>"><%#Eval("PRNO")%></a>
                                                                <br />
                                                                <asp:HiddenField ID="hidProductId" runat="server" Value='<%#Eval("ProductID") %>' />
                                                                <a href='../Entry/ProductView.asp?btMove=Find&cFind=<%#Eval("ProductID") %>'><asp:Label ID="lblProduct" runat="server" Text='<%#Eval("ProductName") %>'></asp:Label></a>
                                                                <asp:Label ID="lblSProductName" runat="server" Style="border-bottom: black 1px dotted;  border-left: 0px; border-top: 0px; border-right: 0px; background-color: Transparent;" Text='<%#Eval("SProductName") %>' ></asp:Label>                                                
                                                                <asp:HiddenField ID="HidPRNO" runat="server" Value='<%#Eval("PRNO") %>' />
                                                                <asp:HiddenField ID="hidItemNo" runat="server" Value='<%#Eval("ItemNO") %>' />
                                                            </td>
                                                            <td valign="top" align="right" class="TdBorderThin"  style="padding:0 0 0 0;" >
                                                                <asp:Literal ID="litLotID" runat="server"></asp:Literal>   
                                                            </td>
                                                            <td valign="top" align="center" class="TdBorderThin"  style="padding:0 0 0 0;" >
                                                                <asp:Literal ID="litLotSupplier" runat="server"></asp:Literal>   
                                                            </td>
                                                            <td valign="top" align="right" class="TdBorderThin"  style="font-weight:bold; padding:0 5px 0 0;" >
                                                                <asp:Label ID="lblTotalQty" runat="server" Text='<%#FormatNumber(Eval("TotalQty"), 2) %>'></asp:Label>
                                                            </td>
                                                            <td valign="top" class="TdBorderThin"  align="center">
                                                                <asp:Label ID="lblPUnit" runat="server" Text='<%#Eval("Unit") %>'></asp:Label>
                                                            </td>      
                                                            <td valign="top" class="TdBorderThin" align="right" style="padding:0 5px 0 0;">                                                                
                                                                <asp:Literal ID="litNetUnitCost" runat="server"></asp:Literal>   
                                                            </td>                                                                                                   
                                                            <td valign="top" align="right" class="TdBorderThin" style="padding:0 5px 0 0;">
                                                                <asp:Literal ID="litReceiveQuantity" runat="server"></asp:Literal>                                                     
                                                            </td>
                                                            <td valign="top" align="center" class="TdBorderThin" style="padding:0 0 0 0;">
                                                                <asp:Literal ID="litReceiveWHID" runat="server"></asp:Literal>
                                                            </td>
                                                            <td valign="top" class="TdBorderThin" style="padding:0 0 0 0;">
                                                                <asp:Literal ID="litReceiveNote" runat="server"></asp:Literal> 
                                                            </td>
                                                        </tr>
                                                    </ItemTemplate>
                                                    <AlternatingItemTemplate>
                                                            <tr class="tbDetail1">
                                                             <td valign="top" align="center"  class="TdBorderThin" >
                                                                <asp:Label ID="lblNo" runat="server" Text='<%#Eval("No") %>'></asp:Label>
                                                                <asp:HiddenField ID="hidNo" runat="server" Value='<%#Eval("No") %>' />
                                                            </td>
                                                            <td nowrap valign="top" class="TdBorderThin" >
                                                                PR No : <a href="../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%#Eval("PRNO")%>"><%#Eval("PRNO")%></a>
                                                                <br />
                                                                <asp:HiddenField ID="hidProductId" runat="server" Value='<%#Eval("ProductID") %>' />
                                                                <a href='../Entry/ProductView.asp?btMove=Find&cFind=<%#Eval("ProductID") %>'><asp:Label ID="lblProduct" runat="server" Text='<%#Eval("ProductName") %>'></asp:Label></a>
                                                                <asp:Label ID="lblSProductName" runat="server" Style="border-bottom: black 1px dotted;  border-left: 0px; border-top: 0px; border-right: 0px; background-color: Transparent;" Text='<%#Eval("SProductName") %>' ></asp:Label>                                                
                                                                <asp:HiddenField ID="HidPRNO" runat="server" Value='<%#Eval("PRNO") %>' />
                                                                <asp:HiddenField ID="hidItemNo" runat="server" Value='<%#Eval("ItemNO") %>' />
                                                            </td>
                                                            <td valign="top" align="right" class="TdBorderThin"  style="padding:0 0 0 0;" >
                                                                <asp:Literal ID="litLotID" runat="server"></asp:Literal>   
                                                            </td>
                                                            <td valign="top" align="center" class="TdBorderThin"  style="padding:0 0 0 0;" >
                                                                <asp:Literal ID="litLotSupplier" runat="server"></asp:Literal>   
                                                            </td>
                                                            <td valign="top" align="right" class="TdBorderThin"  style="font-weight:bold; padding:0 5px 0 0;" >
                                                                <asp:Label ID="lblTotalQty" runat="server" Text='<%#FormatNumber(Eval("TotalQty"),2) %>'></asp:Label>
                                                            </td>
                                                            <td valign="top" class="TdBorderThin"  align="center">
                                                                <asp:Label ID="lblPUnit" runat="server" Text='<%#Eval("Unit") %>'></asp:Label>
                                                            </td>      
                                                            <td valign="top" class="TdBorderThin" align="right" style="padding:0 5px 0 0;">                                                                
                                                                <asp:Literal ID="litNetUnitCost" runat="server"></asp:Literal>   
                                                            </td>                                                                                                   
                                                            <td valign="top" align="right" class="TdBorderThin" style="padding:0 5px 0 0;">
                                                                <asp:Literal ID="litReceiveQuantity" runat="server"></asp:Literal>                                                     
                                                            </td>
                                                            <td valign="top" align="center" class="TdBorderThin" style="padding:0 0 0 0;">
                                                                <asp:Literal ID="litReceiveWHID" runat="server"></asp:Literal>
                                                            </td>
                                                            <td valign="top" class="TdBorderThin" style="padding:0 0 0 0;">
                                                                <asp:Literal ID="litReceiveNote" runat="server"></asp:Literal> 
                                                            </td>
                                                        </tr>
                                                    </AlternatingItemTemplate>
                                                    <FooterTemplate>
                                                        </table>
                                                    </FooterTemplate>
                                                </asp:Repeater>

                         <table width="100%" border="1" cellspacing="0" cellpadding="2" class="TdBorderThinBottom">
                             <tr>
                                 <td style="text-align:right" class="BG_SoftRedB TdBorderThinTop">
                                     Last Edit Date :&nbsp;<asp:Literal ID="litEditDate" runat="server"></asp:Literal>
                                     &nbsp;&nbsp;&nbsp;&nbsp;By :&nbsp;<asp:Literal ID="litEditBy" runat="server"></asp:Literal>
                                 </td>
                             </tr>
                         </table>
                         <br /><div style="text-align:right" >Set Location : <asp:Literal ID="litSetLocation" runat="server"></asp:Literal></div>
                       <br />
                     </ItemTemplate> 
                     </asp:Repeater>

                                
                            
            </td>
            </tr>
            <tr>
                <td colspan="4">
                   <table border="0" width="100%" cellspacing="1" cellpadding="0">
                        <tr>
                            <td class="Label1" nowrap width="15%">
                                Request By :
                            </td>
                            <td class="Label1" nowrap colspan="5" style="text-align: left">
                                <asp:Label ID="lblRequestBy" runat="server"></asp:Label>
                                &nbsp;<font color="blue">[<asp:Label ID="lblDivisionRequest" runat="server"></asp:Label>
                                    ]</font>
                            </td>
                        </tr>
                        <tr>
                            <td class="Label1" nowrap>
                                For :
                            </td>
                            <td class="Label1" colspan="5" nowrap style="text-align: left">
                                <asp:Label ID="lblFor" runat="server"></asp:Label>
                                &nbsp;<font color="blue">[<asp:Label ID="lblDivisionFor" runat="server"></asp:Label>]</font>
                            </td>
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
                        </tr>
                        <tr>
                            <td class="Label1">
                                Compare:
                            </td>
                            <td colspan="5" class="Label1" style="text-align: left">
                                <asp:Label ID="lblCompare" runat="server" Style="width: 60%"></asp:Label>
                            </td>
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
                        </tr>
                        <tr>
                            <td class="Label1">
                                Purchasing Officer :
                            </td>
                            <td colspan="5" class="Label1" style="text-align: left">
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
    <asp:HiddenField ID="hidAccount" runat="server" />
    </form>
    <p>
        * ถ้ายังรับเข้าไม่หมดทั้ง PO หน้านี้ จะยังแสดงปุ่ม Receive อยู่<br />
        * Net UnitCost คือ ราคาต่อหน่วย ที่หักส่วนลดแล้ว (ถ้ามี) 
        ซึ่งส่วนลดนี้อาจเป็นส่วนลดต่อรายการ หรือ ส่วนลดรวมทั้ง PO</p>
</body>
</html>
