<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchasingView.aspx.vb"
    Inherits="PurchaseLocal.PurchasingView" ValidateRequest='false' %>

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
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Purchase Order&nbsp;</strong></big></big></em></font>
            </td>
            <td style="text-align: right;">
                <%If InStr(Session("Division"), "IT") Or InStr(Session("Division"), "MM") Or Session("UserName") = "Patthawadee Suanyim" Then%>
                <input id="btnPending" class="ACTION_BUTTON" onclick="window.location.href='PurchasingPending.aspx'"
                    type="button" value="Pending" style="font-family: MS Sans Serif, Tahoma; font-size: xx-small;
                    cursor: hand;" />
                <%End If%>
                &nbsp;<input id="btnList" class="ACTION_BUTTON" onclick="window.location.href='PurchasingList.aspx'"
                    type="button" value="List" style="font-family: MS Sans Serif, Tahoma; font-size: xx-small;
                    cursor: hand;" />
                <%If hidApprovedStatus.Value = "1" Then%>
                <input type="button" value="Preview" style="font-family: MS Sans Serif, Tahoma; font-size: xx-small;
                    cursor: hand;" name="btMode" class="BUTTON" onclick="window.open('report/PurchasingPreview.aspx?PurchaseID=<%=hidPOID.value %>&RevisionID=<%=hidRID.value %>', 'DisplayWindow', 'menubar=yes, scrollbars=yes, top=0, left=0, height=728, width=1024' )" />
                <%End If%>
                <font color="#00FFFF">P.O. ID:</font> &nbsp;<asp:TextBox ID="txtPurchse" runat="server"
                    Width="100px"></asp:TextBox>
                &nbsp;<asp:Button ID="btnFind" runat="server" CssClass="ACTION_BUTTON" Style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small; cursor: hand;" Text="Find" />
                &nbsp;<asp:Button ID="btnFirstPrev" runat="server" CssClass="ACTION_BUTTON" Text="&lt;&lt;"
                    Style="font-family: MS Sans Serif, Tahoma; font-size: xx-small; cursor: hand;" />
                &nbsp;<asp:Button ID="Prev" runat="server" CssClass="ACTION_BUTTON" Style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small; cursor: hand;" Text="&lt;" />
                &nbsp;<asp:Button ID="btnNext" runat="server" CssClass="ACTION_BUTTON" Style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small; cursor: hand;" Text="&gt;" />
                &nbsp;<asp:Button ID="btnEndNext" runat="server" CssClass="ACTION_BUTTON" Style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small; cursor: hand;" Text="&gt;&gt;" />
            </td>
        </tr>
        <tr>
            <td bgcolor="#808000">
                <font class="FontMS8" color="#00FFFF">&nbsp;Mode : Entry</font>
            </td>
            <td align="right" bgcolor="#808000">
                <%If (CBool(hidCancelPO.Value) = False And (InStr(Session("Division"), "PL") > 0 Or InStr(Session("Division"), "IT") > 0)) And hidApprovedStatus.Value = "1" Then%>
                <input type="button" value="Post Request" style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" onclick="window.open('<%=PurchaseLocal.DBConnection.PostRequest %>?JobType=16&DocID=<%=hidPOID.value %>','', 'menubar=yes, scrollbars=yes, top=0, left=0, height=728, width=1024' )" />
                <asp:Literal ID="litBtPostTransfer" runat="server"></asp:Literal>                
                <%End If%>
                <asp:Button ID="btnAdd" runat="server" Text=" Add " CssClass="button" Style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small; cursor: hand;" />
                <input type="button" value="Add from P/R" name="btAddPR" style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small; cursor: hand;" class="BUTTON" onclick="window.location.href='PurchasingSelectPR.aspx?btMode=Add from P/R'" />
                <asp:Button ID="btEdit" runat="server" Text=" Edit " CssClass="button" Style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small; cursor: hand;" />
                <%If (CBool(hidCancelPO.Value) = False And CBool(hidUpdate.Value) = False) And (hidApprovedStatus.Value = "0" Or String.IsNullOrEmpty(hidApprovedStatus.Value)) Then%>
                <input type="button" value="Insert P/R" name="btInsertPR" style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small; cursor: hand;" class="BUTTON" onclick="window.location.href='PurchasingSelectPR.aspx?btMode=Insert P/R&POID=<%=hidPOID.value %>&RID=<%=hidRID.value %>'" />
                <%End If%>
                <asp:Button ID="btDel" runat="server" Text=" Delete " Style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small; cursor: hand;" CssClass="button" ForeColor="Red" />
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
                    <asp:Button ID="btApprove" runat="server" CssClass="ACTION_BUTTON" Text="Approve"
                        ForeColor="green" Style="font-family: MS Sans Serif, Tahoma; font-size: xx-small;
                        cursor: hand;" />
                    <asp:Button ID="btReApprove" runat="server" CssClass="ACTION_BUTTON" Text="Re-Approve"
                        ForeColor="red" Style="font-family: MS Sans Serif, Tahoma; font-size: xx-small;
                        cursor: hand;" />
                    <asp:Button ID="btNeedCorrect" runat="server" CssClass="ACTION_BUTTON" Text="Need Correct"
                        ForeColor="orange" Style="font-family: MS Sans Serif, Tahoma; font-size: xx-small;
                        cursor: hand;" />
                    <asp:Button ID="btNotApprove" runat="server" CssClass="ACTION_BUTTON" Text="Reject"
                        ForeColor="Red" Style="font-family: MS Sans Serif, Tahoma; font-size: xx-small;
                        cursor: hand;" />
                    &nbsp;
                    <asp:Button ID="btReceive" runat="server" CssClass="ACTION_BUTTON" Text=" Receive "
                        ForeColor="GREEN" Style="font-family: MS Sans Serif, Tahoma; font-size: xx-small;
                        cursor: hand;" Visible="false" />
                    &nbsp;
                    <asp:Button ID="btRollback" runat="server" CssClass="ACTION_BUTTON" Text="Rollback"
                        ForeColor="Red" Style="font-family: MS Sans Serif, Tahoma; font-size: xx-small;
                        cursor: hand;" Visible="false" />
                    <asp:Button ID="btReviece" runat="server" class="FontMS8" Style="font-family: MS Sans Serif, Tahoma;
                        font-size: xx-small; cursor: hand;" Text="Revise" ForeColor="Red" />
                    <%If CBool(hidCancelPO.Value) = True Then%>
                    <font face='Wingdings' size='4pt'>&thorn;</font>
                    <%Else%>
                    <font face='Wingdings' size='4pt'>&uml;</font>
                    <%End If%>&nbsp;Cancel P.O.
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
                    <asp:Label ID="lblInvoice" runat="server"></asp:Label>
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
                    <font style="display: none">EstimateDep (date) :</font><asp:Label ID="lblLotShipment"
                        runat="server" Text="Lot Shipment :" Visible="False"></asp:Label>
                </td>
                <td class="Data1" nowrap>
                    <asp:TextBox ID="LotShipment" runat="server" Visible="false" Width="100px"></asp:TextBox>
                    <asp:Label ID="lLotShipment" runat="server"></asp:Label>
                    <asp:Label ID="lblEstimateDep1" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                    <asp:Label ID="lblEstimateDep2" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                    <asp:Label ID="lblEstimateDep3" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                    <asp:Label ID="lblEstimateDep4" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                </td>
                <td class="Label1">
                    Receive Date :
                </td>
                <td class="Data1">
                    <asp:Label ID="lblDateArrive" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td nowrap class="Label1">
                    <font style="display: none">EstimateArr (date) :</font>
                </td>
                <td class="Data1" nowrap>
                    <asp:Label ID="lblEstimateArr1" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                    <asp:Label ID="lblEstimateArr2" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                    <asp:Label ID="lblEstimateArr3" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                    <asp:Label ID="lblEstimateArr4" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                </td>
                <td class="Label1">
                    Receive By :
                </td>
                <td class="Data1">
                    <asp:Label ID="lblReceiveBy" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td nowrap class="Label1">
                    <font style="display: none">Information (date) :</font>
                </td>
                <td class="Data1" nowrap>
                    <asp:Label ID="lblInfoDate1" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                    <asp:Label ID="lblInfoDate2" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                    <asp:Label ID="lblInfoDate3" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                    <asp:Label ID="lblInfoDate4" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                </td>
                <td class="Label1">
                    Receive Location :
                </td>
                <td class="Data1">
                    <asp:Label ID="lblLocation" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <div class="demo">
                        <div id="tabs">
                            <ul>
                                <li><a href="#tabs-1">Item PO.</a></li>
                                <li><a href="#tabs-2">Compare Price</a></li>
                                <li><a href="#tabs-3">Schedule Request</a></li>
                            </ul>
                            <div id="tabs-1">
                                <asp:Repeater ID="repeaterProduct" runat="server">
                                    <HeaderTemplate>
                                        <table border="0" width="100%" cellspacing="1">
                                            <tr>
                                                <th>
                                                    No.
                                                </th>
                                                <th>
                                                    Description
                                                </th>
                                                <th>
                                                    Quantity
                                                </th>
                                                <th>
                                                    Unit
                                                </th>
                                                <th>
                                                    Unit Price
                                                </th>
                                                <th>
                                                    Discount
                                                </th>
                                                <th>
                                                    Amount
                                                </th>
                                                <%-- <th>
                                                    Sharing Discount
                                                </th>
                                                <th>
                                                    Net Amount
                                                </th>--%>
                                                <th class="Label1" style="text-align: center">
                                                    Category of Asset
                                                </th>
                                            </tr>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr class="tbDetail0">
                                            <td rowspan="2" valign="middle" align="center">
                                                <asp:Label ID="lblNo" runat="server" Text='<%#Eval("No") %>'></asp:Label>
                                                <asp:HiddenField ID="hidNo" runat="server" Value='<%#Eval("No") %>' />
                                            </td>
                                            <td rowspan="2" nowrap>
                                                <asp:HiddenField ID="hidProductId" runat="server" Value='<%#Eval("ProductID") %>' />
                                                <a href='Products/ProductView.aspx?productid=<%#Eval("ProductID") %>'>
                                                    <asp:Label ID="lblProduct" runat="server" Text='<%#Eval("ProductNameShow") %>'></asp:Label></a>
                                                <br />
                                                <asp:Label ID="lblSProductName" runat="server" Style="border-bottom: black 1px dotted;
                                                    border-left: 0px; border-top: 0px; border-right: 0px; background-color: Transparent;"
                                                    Text='<%#Eval("SProductName") %>'></asp:Label>
                                            </td>
                                            <td style="text-align: right">
                                                <asp:Label ID="lblTotalQty" runat="server" Text='<%#FormatNumber(Eval("TotalQty"),2) %>'></asp:Label>
                                            </td>
                                            <td style="text-align: center">
                                                <asp:Label ID="lblPUnit" runat="server" Text='<%#Eval("Unit") %>'></asp:Label>
                                            </td>
                                            <td style="text-align: right">
                                                <asp:Label ID="lblPUnitCost" runat="server" Text='<%#FormatNumber(Eval("UnitCost"),2) %>'></asp:Label>
                                            </td>
                                            <td style="text-align: right; vertical-align: top" rowspan="2">
                                                <asp:Label ID="lblDiscount" runat="server" Text='<%#FormatNumber(iif(Eval("Discount") is DBNULL.value,0,Eval("Discount")),2) %>'></asp:Label>
                                            </td>
                                            <td style="text-align: right">
                                                <asp:Label ID="lblAmount" runat="server" Text='<%#FormatNumber(Eval("Amount"),2) %>'></asp:Label>
                                            </td>
                                            <%-- <td style="text-align: right">
                                                <asp:Label ID="lblSharingDiscount" runat="server" Text='<%#FormatNumber(Eval("SharingDiscount"),2) %>'></asp:Label>
                                            </td>
                                            <td style="text-align: right">
                                                <asp:Label ID="NetAmount" runat="server"></asp:Label>
                                            </td>--%>
                                            <td class="Label1" style="text-align: center; vertical-align: top;" rowspan="2">
                                                <asp:Label ID="lblAsset" runat="server" Text='<%#Eval("Class") %>'></asp:Label>
                                                <asp:HiddenField ID="hidAsset" runat="server" Value='<%#Eval("AssetID") %>' />
                                            </td>
                                        </tr>
                                        <tr class="tbDetail0">
                                            <td colspan="3">
                                                Note :<asp:Label ID="lblNote" runat="server" Style="border-bottom: black 1px dotted;
                                                    border-left: 0px; border-top: 0px; border-right: 0px; background-color: Transparent;"
                                                    Text='<%#Eval("PriceNote") %>'></asp:Label><br />
                                            </td>
                                            <td>
                                                <a href="../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%#Eval("PRNO")%>">
                                                    <%#Eval("PRNO")%></a>
                                                <asp:HiddenField ID="HidPRNO" runat="server" Value='<%#Eval("PRNO") %>' />
                                                <asp:HiddenField ID="hidItemNo" runat="server" Value='<%#Eval("ItemNO") %>' />
                                            </td>
                                            <%-- <td colspan='2'>
                                                &nbsp;
                                            </td>--%>
                                        </tr>
                                    </ItemTemplate>
                                    <AlternatingItemTemplate>
                                        <tr class="tbDetail1">
                                            <td rowspan="2" valign="middle" align="center">
                                                <asp:Label ID="lblNo" runat="server" Text='<%#Eval("No") %>'></asp:Label>
                                                <asp:HiddenField ID="hidNo" runat="server" Value='<%#Eval("No") %>' />
                                            </td>
                                            <td rowspan="2" nowrap>
                                                <asp:HiddenField ID="hidProductId" runat="server" Value='<%#Eval("ProductID") %>' />
                                                <a href='Products/ProductView.aspx?productid=<%#Eval("ProductID") %>'>
                                                    <asp:Label ID="lblProduct" runat="server" Text='<%#Eval("ProductNameShow") %>'></asp:Label></a>
                                                <br />
                                                <asp:Label ID="lblSProductName" runat="server" Style="border-bottom: black 1px dotted;
                                                    border-left: 0px; border-top: 0px; border-right: 0px; background-color: Transparent;"
                                                    Text='<%#Eval("SProductName") %>'></asp:Label>
                                            </td>
                                            <td style="text-align: right">
                                                <asp:Label ID="lblTotalQty" runat="server" Text='<%#FormatNumber(Eval("TotalQty"),2) %>'></asp:Label>
                                            </td>
                                            <td style="text-align: center">
                                                <asp:Label ID="lblPUnit" runat="server" Text='<%#Eval("Unit") %>'></asp:Label>
                                            </td>
                                            <td style="text-align: right">
                                                <asp:Label ID="lblPUnitCost" runat="server" Text='<%#FormatNumber(Eval("UnitCost"),2) %>'></asp:Label>
                                            </td>
                                            <td style="text-align: right; vertical-align: top" rowspan="2">
                                                <asp:Label ID="lblDiscount" runat="server" Text='<%#FormatNumber(iif(Eval("Discount") is DBNULL.value,0,Eval("Discount")),2) %>'></asp:Label>
                                            </td>
                                            <td style="text-align: right">
                                                <asp:Label ID="lblAmount" runat="server" Text='<%#FormatNumber(Eval("Amount"),2) %>'></asp:Label>
                                            </td>
                                            <%--<td style="text-align: right">
                                                <asp:Label ID="lblSharingDiscount" runat="server" Text='<%#FormatNumber(Eval("SharingDiscount"),2) %>'></asp:Label>
                                            </td>
                                            <td style="text-align: right">
                                                <asp:Label ID="NetAmount" runat="server"></asp:Label>
                                            </td>--%>
                                            <td class="Label1" style="text-align: center; vertical-align: top;" rowspan="2">
                                                <asp:Label ID="lblAsset" runat="server" Text='<%#Eval("Class") %>'></asp:Label>
                                                <asp:HiddenField ID="hidAsset" runat="server" Value='<%#Eval("AssetID") %>' />
                                            </td>
                                        </tr>
                                        <tr class="tbDetail1">
                                            <td colspan="3">
                                                Note :<asp:Label ID="lblNote" runat="server" Style="border-bottom: black 1px dotted;
                                                    border-left: 0px; border-top: 0px; border-right: 0px; background-color: Transparent;"
                                                    Text='<%#Eval("PriceNote") %>'></asp:Label>
                                            </td>
                                            <td>
                                                <a href="../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%#Eval("PRNO")%>">
                                                    <%#Eval("PRNO")%></a>
                                                <asp:HiddenField ID="HidPRNO" runat="server" Value='<%#Eval("PRNO") %>' />
                                                <asp:HiddenField ID="hidItemNo" runat="server" Value='<%#Eval("ItemNO") %>' />
                                            </td>
                                            <%-- <td colspan='2'>
                                                &nbsp;
                                            </td>--%>
                                        </tr>
                                    </AlternatingItemTemplate>
                                    <FooterTemplate>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </div>
                            <div id="tabs-2">
                                <%If InStr(Session("Division"), "IT") > 0 Or InStr(Session("Division"), "PL") > 0 Or InStr(Session("Division"), "MM") > 0 Then%>
                                <%  If _TableCompare.Rows.Count > 0 Then
                                        Dim dtDistinctCompare As New DataTable
                                        dtDistinctCompare = PurchaseLocal.Utility.SelectDistinct(_TableCompare, "CompareID")
                                        For Each rows As DataRow In dtDistinctCompare.Rows
                                %>
                                <fieldset>
                                    <legend><strong>PO.No. :
                                        <%=rows("NewPOID")%></strong></legend>
                                    <table width="100%" bordercolor="#d5e0e1" bordercolorlight="#d5e0e1" style="color: #800000;"
                                        border="1" cellspacing="0" cellpadding="2">
                                        <tr>
                                            <th rowspan='3'>
                                                NO
                                            </th>
                                            <th rowspan='3'>
                                                Product Name
                                            </th>
                                            <th rowspan='3'>
                                                Quanity
                                            </th>
                                            <th rowspan='3'>
                                                Unit
                                            </th>
                                            <th rowspan='3'>
                                                PR.No.
                                            </th>
                                            <th rowspan='3'>
                                                Previous PO.No.
                                            </th>
                                            <th rowspan='3'>
                                                Old Price
                                            </th>
                                            <th rowspan='3'>
                                                CompareID
                                            </th>
                                            <%  'Dim distinctSupplier As New DataTable
                                                Dim rowSupplier As DataRow() = _TableCompare.Select("CompareID = '" & rows("CompareID").ToString & "'", "SupplierID")
                                                'Dim rowSupplier As DataRow() = PurchaseLocal.Utility.SelectDistinct(_TableCompare, "SupplierID").Select("CompareID = '" & rows("CompareID").ToString & "'")
                                                'distinctSupplier = PurchaseRequest.Utility.SelectDistinct(_TableCompare, "SupplierID")
                                                'Dim countSupplier = distinctSupplier.Rows.Count
                                                Dim countSupplier As Integer = 0
                                                Dim tsupplierId As String = String.Empty
                                                For Each c As DataRow In rowSupplier
                                                    If c("SupplierID") <> tsupplierId Then
                                                        countSupplier += 1
                                                        tsupplierId = c("SupplierID")
                                                    End If
                                                Next
                                            %>
                                            <th colspan="<%=rowSupplier.length * 3 %>">
                                                <%=countSupplier%>
                                                Suppliers/Price
                                            </th>
                                        </tr>
                                        <tr>
                                            <%  'For Each row As DataRow In distinctSupplier.Rows
                                                Dim dSupplier As String = String.Empty
                                                For Each row As DataRow In rowSupplier
                                                    'For i As Integer = 0 To countSupplier - 1
                                                    If row("SupplierID") <> dSupplier Then
                                                        dSupplier = row("SupplierID")
                                            %>
                                            <th colspan="3">
                                                <a href='../Entry/SupplierView.asp?btMove=Find&cFind=<%=row("SupplierID") %>'><font
                                                    color="blue">
                                                    <%=row("SupplierName")%></font></a>&nbsp;
                                            </th>
                                            <%  End If
                                            Next%>
                                        </tr>
                                        <tr>
                                            <%For i As Integer = 1 To countSupplier%>
                                            <th>
                                                ฿/Unit
                                            </th>
                                            <th>
                                                Discount
                                            </th>
                                            <th>
                                                Total
                                            </th>
                                            <%Next%>
                                        </tr>
                                        <%  Dim itemNo As Integer = 0
                                            Dim count As Integer = 1
                                            For Each row As DataRow In _TableCompare.Rows%>
                                        <%If itemNo <> row("NO") And row("CompareID") = rows("CompareID") Then%>
                                        <tr>
                                            <td style="text-align: center" style="color: blue">
                                                <%=count%>&nbsp;
                                            </td>
                                            <td style="color: blue">
                                                <%=row("Detail").ToString%>&nbsp;
                                            </td>
                                            <td align="right" style="color: blue">
                                                <%=row("Quantity").ToString %>&nbsp;
                                            </td>
                                            <td align="center" style="color: blue">
                                                <%=row("Unit").ToString%>&nbsp;
                                            </td>
                                            <td style="text-align: center" style="color: blue" nowrap>
                                                <a href="../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%=row("PRNO").ToString%>">
                                                    <%=row("PRNO").ToString%></a>&nbsp;
                                            </td>
                                            <td align="center" style="color: blue">
                                                <%--  <a href="<%=PurchaseRequest.DBConnection.PlugPO%>PurchasingView<%=PurchaseRequest.DBConnection.FileType%>?btMove=Find&cFind=<%=row("PurchaseID").ToString%>">--%>
                                                <%=row("PurchaseID").ToString%><%--</a>&nbsp;--%>&nbsp;
                                            </td>
                                            <td align="right" style="color: blue">
                                                <%=row("OldPrice").ToString%>&nbsp;
                                            </td>
                                            <td align="center" style="color: blue">
                                                <a href='../WebPurchaseRequest/ComparePriceView.aspx?btMove=Find&cFind=<%=rows("CompareID")%>'>
                                                    <%=rows("CompareID")%></a>
                                            </td>
                                            <%  Dim drows As DataRow() = _TableCompare.Select("NO = " & row("NO") & "AND CompareID = '" & row("CompareID") & "'")
                                                For Each drRow As DataRow In drows%>
                                            <td align="right">
                                                <%=drRow("Price").ToString%>
                                            </td>
                                            <td align="right" style="color: Red">
                                                <%=drRow("Discount").ToString%>
                                            </td>
                                            <%If drRow("TotalDiscount") IsNot DBNull.Value And CInt(drRow("TotalDiscount").ToString) > 0 Then%>
                                            <td align="right" title="<%response.write(drRow("Amount").ToString & " - [ (" &  drRow("TotalDiscount").tostring & " / " & drRow("TotalPrice").tostring & ") * " & drRow("Amount").ToString & " ]" ) %>">
                                                <font color="red">***<%=FormatNumber(drRow("AmountDiscount").ToString,2)%></font>
                                                <%Else%>
                                                <td align="right" style="color: green">
                                                    <%=drRow("Amount").ToString%>
                                                    <%End If%>
                                                </td>
                                                <%  Next
                                                %>
                                        </tr>
                                        <%  itemNo = row("NO")
                                            count += 1
                                        End If
                                    Next
                                        %>
                                        <tr>
                                            <th colspan="<%=9 + countSupplier * 3 %>" align="center">
                                                การประเมิน Supplier
                                            </th>
                                        </tr>
                                        <%  For i As Integer = 1 To 6%>
                                        <tr>
                                            <%  Dim roof As String = String.Empty
                                                Dim columns As String = String.Empty
                                                Select Case i
                                                    Case 1
                                                        Response.Write("<td colspan='8' style='font-family: MS Sans Serif;font-size: 8pt;color: #330066;' align='right'><strong>Price :</strong></td>")
                                                        columns = "PriceCondition"
                                                        roof = "ScorePirce"
                                                    Case 2
                                                        Response.Write("<td colspan='8' style='font-family: MS Sans Serif;font-size: 8pt;color: #330066;' align='right'><strong>Spec :</strong></td>")
                                                        columns = "SpecCondition"
                                                        roof = "ScoreSpec"
                                                    Case 3
                                                        Response.Write("<td colspan='8' style='font-family: MS Sans Serif;font-size: 8pt;color: #330066;' align='right'><strong>Payment Condition:</strong></td>")
                                                        columns = "PaymentCondition"
                                                        roof = "ScorePayment"
                                                    Case 4
                                                        Response.Write("<td colspan='8' style='font-family: MS Sans Serif;font-size: 8pt;color: #330066;' align='right'><strong>Time of Devivery</strong></td>")
                                                        columns = "TimeDeliveryCondition"
                                                        roof = "ScoreTimeDelivery"
                                                    Case 5
                                                        Response.Write("<td colspan='8' style='font-family: MS Sans Serif;font-size: 8pt;color: #330066;' align='right'><strong>Warranty</strong></td>")
                                                        columns = "WarrantyCondition"
                                                        roof = "ScoreWarranty"
                                                    Case 6
                                                        Response.Write("<td colspan='8' style='font-family: MS Sans Serif;font-size: 8pt;color: #330066;' align='right'><strong>Service</strong></td>")
                                                        columns = "ServiceCondition"
                                                        roof = "ScoreSevice"
                                                End Select%>
                                            <%  'For Each drows As DataRow In distinctSupplier.Rows
                                                Dim wsupplierID As String = String.Empty
                                                For Each drows As DataRow In rowSupplier
                                                    If wsupplierID <> drows("SupplierID").ToString Then
                                            %>
                                            <td colspan="3" align='center' title='<%=LoadDictionaryXML(roof).Item(drows(columns)).ToString%>'>
                                                <%=drows(columns).ToString%>
                                                &nbsp;
                                            </td>
                                            <%  wsupplierID = drows("SupplierID").ToString
                                            End If
                                        Next%>
                                        </tr>
                                        <%Next%>
                                        <tr>
                                            <th colspan="8" align="right">
                                                Total
                                            </th>
                                            <%
                                                Dim supplierID As String = String.Empty
                                                For Each drows As DataRow In rowSupplier
                                                    If supplierID <> drows("SupplierID").ToString Then
                                                        Dim sumaryScore As Integer = drows("PriceCondition") + drows("SpecCondition") + drows("PaymentCondition") + drows("TimeDeliveryCondition") + drows("WarrantyCondition") + drows("ServiceCondition")
                                                        
                                            %>
                                            <td align="center" colspan='3'>
                                                <%=sumaryScore%>
                                            </td>
                                            <%
                                                supplierID = drows("SupplierID").ToString
                                            End If
                                        Next%>
                                            <tr>
                                                <th colspan="8" align="right">
                                                    Quotation
                                                </th>
                                                <%
                                                    Dim QsupplierID As String = String.Empty
                                                    For Each drows As DataRow In rowSupplier
                                                        If QsupplierID <> drows("SupplierID").ToString Then
                                                %>
                                                <td align="center" colspan='3'>
                                                    <a href="javascript:void(0)" onclick="window.open('<%=drows("FileQuotation") %>','Attech',width='800',height='600');return false;">
                                                        <%=GetFileName(drows("FileQuotation").ToString)%></a>&nbsp;
                                                </td>
                                                <%
                                                    QsupplierID = drows("SupplierID").ToString
                                                End If
                                            Next%>
                                            </tr>
                                        </tr>
                                    </table>
                                </fieldset>
                                <%Next%>
                                <%Else%>
                                <font color="red"><strong>Record Not Found.</strong> </font>
                                <%End If%>
                                <%Else%>
                                <font color="red"><strong>Permission denied.</strong> </font>
                                <%End If%>
                            </div>
                            <div id="tabs-3">
                                <table width="100%" bordercolor="#d5e0e1" bordercolorlight="#d5e0e1" style="color: #800000;"
                                    border="1" cellspacing="0" cellpadding="2">
                                    <tr>
                                        <th>
                                            Type
                                        </th>
                                        <th>
                                            Document No
                                        </th>
                                        <th>
                                            Source
                                        </th>
                                        <th>
                                            Contact
                                        </th>
                                        <th>
                                            Description
                                        </th>
                                        <th>
                                            Request by
                                        </th>
                                        <th>
                                            Driver
                                        </th>
                                        <th>
                                            Status
                                        </th>
                                    </tr>
                                    <%  If _TableRequest.Rows.Count > 0 Then
                                            For Each rows As DataRow In _TableRequest.Rows
                                    %>
                                    <tr>
                                        <td align="Left" nowrap>
                                            <%=rows("Description")%>
                                        </td>
                                        <td align="center" nowrap>
                                            <%=rows("RefDoc")%>
                                        </td>
                                        <td align="center">
                                            <%=rows("SourceName")%>
                                        </td>
                                        <td align="Left">
                                            <%=rows("Contact")%>
                                        </td>
                                        <td align="Left">
                                            <%=rows("Note")%>
                                        </td>
                                        <td align="center">
                                            <%=PurchaseLocal.Utility.PureName(rows("RequestFrom").ToString)%>
                                        </td>
                                        <td align="center" nowrap>
                                            <%=rows("DriverName")%>
                                        </td>
                                        <td>
                                            <%
                                                Select Case rows("Status")
                                                    Case 0
                                                        Response.Write("รอ")
                                                    Case 1
                                                        Response.Write("<font color='green'>เสร็จ</font>")
                                                    Case 2
                                                        Response.Write("<font color='red'>ยกเลิก</font>")
                                                    Case 3
                                                        Response.Write("<font color='Gray'>เลื่อน</font>")
                                                End Select
                                            %>
                                        </td>
                                    </tr>
                                    <%  Next
                                    Else%>
                                    <tr>
                                        <td colspan="8">
                                            <font color="red"><strong>Record Not Found.</strong> </font>
                                        </td>
                                    </tr>
                                    <%End If%>
                                </table>
                            </div>
                        </div>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <table border="0" width="100%" cellspacing="1" cellpadding="0">
                        <tr>
                            <td class="Label1" nowrap>
                                Request By :
                            </td>
                            <td class="Label1" nowrap colspan="5" style="text-align: left">
                                <asp:Label ID="lblRequestBy" runat="server"></asp:Label>
                                &nbsp;<font color="blue">[<asp:Label ID="lblDivisionRequest" runat="server"></asp:Label>
                                    ]</font>
                            </td>
                            <td class="Label" nowrap>
                                Sub Total :
                            </td>
                            <td class="Label" style="text-align: right">
                                <asp:Label ID="lblTotal" runat="server"></asp:Label>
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
                            <td class="Label" nowrap>
                                Discount :
                            </td>
                            <td class="Label" style="text-align: right">
                                <asp:Label ID="lblDiscount" runat="server" Style="width: 60%"></asp:Label>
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
                            <td class="Label" nowrap>
                                Total :
                            </td>
                            <td class="Label" style="text-align: right">
                                <asp:Label ID="PriceAterDiscount" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="Label1">
                                Compare:
                            </td>
                            <td colspan="5" class="Label1" style="text-align: left">
                                <asp:Label ID="lblCompare" runat="server" Style="width: 60%"></asp:Label>
                            </td>
                            <td class="Label">
                                Vat<asp:Label ID="lblVatRate" runat="server"></asp:Label>
                                %
                            </td>
                            <td class="Label" style="text-align: right">
                                <asp:Label ID="lblVat" runat="server"></asp:Label>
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
                            <td class="Label">
                                GrandTotal :
                            </td>
                            <td class="Label" style="text-align: right">
                                <asp:Label ID="lblGrandTotal" runat="server"></asp:Label>
                            </td>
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
            <tr>
                <td colspan="4">
                    <table border="0" border="0" width="100%" cellspacing="1">
                        <tr>
                            <td valign="top" style="width: 10%" nowrap>
                                <%If CBool(hidPrintNote.Value) = True Then%>
                                <font face='Wingdings' size='4pt'>&thorn;</font>
                                <%Else%>
                                <font face='Wingdings' size='4pt'>&uml;</font>
                                <%End If%>&nbsp;*** Note :
                            </td>
                            <td valign="top"">
                                <asp:Label ID="lblNote" runat="server" TextMode="MultiLine" Width="375px"></asp:Label>
                            </td>
                            <td rowspan="3" style="vertical-align: Top">
                                <div align="right">
                                    <table style="border: 1px solid #006600; background-color: #ECFFF8; color: #336600">
                                        <caption style="background-color: #006600; white-space: nowrap; padding: 2pt;">
                                            <a style="color: #FFFF00;" href="../Entry/PurchasingPayment.asp?PurchaseID=<%=hidPOID.value%>">
                                                Payment</a>
                                        </caption>
                                        <tr style="background-color: #006600; white-space: nowrap; padding: 2pt; color: #FFFF00;">
                                            <td>
                                                Description
                                            </td>
                                            <td>
                                                Amount
                                            </td>
                                            <td>
                                                Duedate
                                            </td>
                                            <td>
                                                Confirm
                                            </td>
                                            <td>
                                                Document
                                            </td>
                                        </tr>
                                        <%  For Each row As DataRow In TablePurchasingDueDate.Rows
                                                Response.Write("<tr>")
                                                Response.Write("<td>" & row("PaymentDescription") & " " & row("PaymentPercent") & "%</td>")
                                                Response.Write("<td align='right' nowrap>" & FormatNumber(row("PaymentAmount"), 2) & "</td>")
                                                Response.Write("<td align='center' nowrap>" & PurchaseLocal.Utility.FDate(row("DueDate").ToString) & "</td>")
                                                Response.Write("<td align='center' nowrap>" & PurchaseLocal.Utility.FDate(row("ConfirmDate").ToString) & "</td>")
                                                Response.Write("<td nowrap>" & row("JRNO") & "</td>")
                                                Response.Write("</tr>")
                                            Next%>
                                    </table>
                                    <div style="margin-top: 20px">
                                        <b>Send to AC: </b>
                                        <%  If String.IsNullOrEmpty(hidSendDocDate.Value) OrElse (Not String.IsNullOrEmpty(hidDocComplete.Value) AndAlso Not CBool(hidDocComplete.Value)) Then
                                        
                                                If (InStr(Session("Division"), "PL") > 0) Or (InStr(Session("Division"), "IT") > 0) Then
                                        %>
                                        <asp:Button ID="btAction" runat="server" Text="Send Document" />
                                        <%
                                        Else
                                            Response.Write("__________")
                                        End If
                                    Else
                                        Response.Write("<u>" & CDate(hidSendDocDate.Value).ToString("dd MMM yyyy") & "</u>")
                                    End If
                                        %>
                                        &nbsp;&nbsp;&nbsp;&nbsp;<b>Receive by AC:</b>
                                        <%
                                            If String.IsNullOrEmpty(hidReceiveDocDate.Value) Then
                                                Response.Write("__________")
                                            Else
                                                Response.Write("<u>" & CDate(hidReceiveDocDate.Value).ToString("dd MMM yyyy") & "</u>")
                                            End If
                                            If Not String.IsNullOrEmpty(hidIncompleteNote.Value) Then
                                                Response.Write("<br><b>Incomplete note:</b> " & hidIncompleteNote.Value)
                                            End If
                                        %>
                                        <%If TablePurchasingJournal.Rows.Count > 0 Then%>
                                        <%  Response.Write("<br><b>Purchase Voucher: " & TablePurchasingJournal.Rows(0)("JRNO").ToString & "</b>")
                                        End If
                                        %>
                                    </div>
                                    <%If PurchaseLocal.DBConnection.poCompany <> "PS" Then%>
                                    <div style="margin-top: 20px">
                                        <table style="border: 1px solid #006600; background-color: #ECFFF8; color: #336600"
                                            width="250px">
                                            <caption style="background-color: #FFFFF; white-space: nowrap; padding: 2pt;">
                                                <span><a style="color: #336600" href="#" onclick="popup_Evaluation()"><strong>Evaluation
                                                    Supplier</strong></a></span>
                                            </caption>
                                            <tr style="background-color: #006600; white-space: nowrap; padding: 2pt; color: #FFFF00;">
                                                <td nowrap style="text-align: center" colspan='2'>
                                                    Description
                                                </td>
                                            </tr>
                                            <%For Each row As DataRow In _TableEvaluation.Rows%>
                                            <tr>
                                                <td nowrap style="width: 5%">
                                                    <%If row("Evaluation") Is DBNull.Value Then%>
                                                    <font face='Wingdings' size='4pt'>&uml;</font>
                                                    <%Else%>
                                                    <font face='Wingdings' size='4pt'>&thorn;</font>
                                                    <%End If%>
                                                </td>
                                                <td nowrap align="left">
                                                    <%=row("CauseName").ToString%>
                                                </td>
                                            </tr>
                                            <%Next%>
                                            <%  If _HistoryPO.Rows.Count > 1 Then%>
                                            <tr style="background-color: #006600; white-space: nowrap; padding: 2pt; color: #FFFF00;">
                                                <td nowrap style="text-align: center" colspan='2'>
                                                    Document P/O revise.
                                                </td>
                                            </tr>
                                            <%  Dim listPO As DataRow() = _HistoryPO.Select("RevisionID <> " & hidRID.Value)
                                            %>
                                            <tr>
                                                <td nowrap colspan='2' align="left">
                                                    <ul style="font-size: 8pt">
                                                        <%For Each row As DataRow In listPO%>
                                                        <li><a href="PurchasingView.aspx?btMode=View&cFind=<%=row("PurchaseID") %>&RID=<%=row("RevisionID") %>">
                                                            P.O.ID :<%=row("PurchaseID")%>-R<%=row("RevisionID")%></a></li>
                                                        <%Next%>
                                                    </ul>
                                                </td>
                                            </tr>
                                            <%End If%>
                                        </table>
                                    </div>
                                    <%End If%>
                                </div>
                            </td>
                            <%-- ดึงเลขที่ Journal จากโปรแกรมบัญชี--%>
                            <td rowspan="2" style="text-align: left; width: 1px" valign="top" nowrap>
                                <table style="border: 1px solid #006600; background-color: #ECFFF8; color: #336600"
                                    align="right">
                                    <caption style="background-color: #006600; white-space: nowrap; padding: 2pt;">
                                        <a style="color: #FFFF00;" href="../Entry/PurchasingCheckDocument.asp?PurchaseID=<%=hidPOID.value%>">
                                            Check Document</a>
                                    </caption>
                                    <col>
                                    <col style="font-family: Wingdings; font-size: 8pt;">
                                    <tr>
                                        <td>
                                            Quotation
                                        </td>
                                        <td>
                                            <%=displayCheck(_isQuotation)%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            Invoice
                                        </td>
                                        <td>
                                            <%=displayCheck(_isInvoice)%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            Tax Invoice
                                        </td>
                                        <td>
                                            <%=displayCheck(_isTaxInvoice)%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            Billing
                                        </td>
                                        <td>
                                            <%=displayCheck(_isBilling)%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            Receipt
                                        </td>
                                        <td>
                                            <%=displayCheck(_isReceipt)%>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="width: 10%" nowrap>
                                *** Note For Shipment :
                            </td>
                            <td style="vertical-align: top">
                                <asp:Label ID="lblNoteForShipment" runat="server" Width="375px"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="width: 10%" nowrap>
                                *** Note For Approve :
                            </td>
                            <td style="vertical-align: top">
                                <asp:Label ID="lblNoteForApprove" runat="server" TextMode="MultiLine" Width="375px"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtNoteForApprove" runat="server" TextMode="MultiLine" Width="350px"
                                    Height="120px"></asp:TextBox>
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <table border="1" cellspacing="1" width="100%" style="font-family: MS Sans Serif;
                        font-size: 4pt">
                        <tr>
                            <td valign="top">
                                <table border="0" class="FontMS8" width="100%">
                                    <tr>
                                        <td valign="top" style="background-color: rgb(192,192,192)" align="center">
                                            <%If hidTermCondition1.Value = True Then%>
                                            <font face='Wingdings' size='4pt'>&thorn;</font>
                                            <%Else%>
                                            <font face='Wingdings' size='4pt'>&uml;</font>
                                            <%End If%>
                                        </td>
                                        <td style="background-color: rgb(192,192,192)">
                                            Confirm PO ทุกครั้งเมื่อได้รับ PO
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" style="background-color: rgb(128,128,192)" align="center">
                                            <%If hidTermCondition2.Value = True Then%>
                                            <font face='Wingdings' size='4pt'>&thorn;</font>
                                            <%Else%>
                                            <font face='Wingdings' size='4pt'>&uml;</font>
                                            <%End If%>
                                        </td>
                                        <td style="background-color: rgb(128,128,192)">
                                            แนบ PO ทุกครั้งที่มีการส่งสินค้า
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" style="background-color: rgb(128,128,64)" align="center">
                                            <%If hidTermCondition3.Value = True Then%>
                                            <font face='Wingdings' size='4pt'>&thorn;</font>
                                            <%Else%>
                                            <font face='Wingdings' size='4pt'>&uml;</font>
                                            <%End If%>
                                        </td>
                                        <td style="background-color: rgb(128,128,64)">
                                            แนบใบ Certificate ทุกครั้งที่มีการส่งสินค้า
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" style="background-color: rgb(128,128,128)" align="center">
                                            <%If hidTermCondition4.Value = True Then%>
                                            <font face='Wingdings' size='4pt'>&thorn;</font>
                                            <%Else%>
                                            <font face='Wingdings' size='4pt'>&uml;</font>
                                            <%End If%>
                                        </td>
                                        <td style="background-color: rgb(128,128,128)">
                                            แนบ Drawing , Diagram, Software ให้กับบริษัททุกครั้ง กรณีสั่งทำตามแบบ (ทางบริษัทจะดำเนินการชำระเงินเมื่อมีเอกสารดังกล่าวครบถ้วน)
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" style="background-color: rgb(255,128,128)" align="center">
                                            <%If hidTermCondition5.Value = True Then%>
                                            <font face='Wingdings' size='4pt'>&thorn;</font>
                                            <%Else%>
                                            <font face='Wingdings' size='4pt'>&uml;</font>
                                            <%End If%>
                                        </td>
                                        <td style="background-color: rgb(255,128,128)">
                                            ส่ง Profile ส่งแบบให้กับทางบริษัทตรวจเช็คก่อนการผลิตชิ้นงาน
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
    <!-- div Popup Evaluation Supplier -->
    <div class="sample_popup" id="popup" style="display: none">
        <div class="menu_form_header1" id="popup_drag">
            <img class="menu_form_exit" id="popup_exit" src="images/form_exit.png" alt="" />
            &nbsp;&nbsp;&nbsp;::: Evaluation Supplier :::
        </div>
        <div class="menu_form_body1" id="divSupplier" runat="server">
            <table style="border: 1px solid #006600; background-color: #ECFFF8; color: #336600"
                width="100px">
                <tr style="background-color: #006600; white-space: nowrap; padding: 2pt; color: #FFFF00;">
                    <td nowrap style="text-align: center" colspan='2'>
                        Description
                    </td>
                </tr>
                <%For Each row As DataRow In _TableEvaluation.Rows%>
                <tr>
                    <td nowrap style="width: 5%">
                        <%If row("Evaluation") Is DBNull.Value Then%>
                        <input type="checkbox" name="Evaluation" value='<%=row("CauseID") %>' />
                        <%Else%>
                        <input type="checkbox" name="Evaluation" value='<%=row("CauseID") %>' checked />
                        <%End If%>
                    </td>
                    <td nowrap align="left">
                        <%=row("CauseName").ToString%>
                    </td>
                </tr>
                <%Next%>
                <tr>
                    <td colspan="2" style="text-align: center">
                        <asp:Button ID="btEvaluation" runat="server" Text="Save" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <asp:HiddenField ID="hidPOID" runat="server" />
    <asp:HiddenField ID="hidRID" runat="server" />
    <asp:HiddenField ID="hidMode" runat="server" />
    <asp:HiddenField ID="hidCancelPO" runat="server" />
    <asp:HiddenField ID="hidPrintNote" runat="server" />
    <asp:HiddenField ID="hidTermCondition1" runat="server" />
    <asp:HiddenField ID="hidTermCondition2" runat="server" />
    <asp:HiddenField ID="hidTermCondition3" runat="server" />
    <asp:HiddenField ID="hidTermCondition4" runat="server" />
    <asp:HiddenField ID="hidTermCondition5" runat="server" />
    <asp:HiddenField ID="hidJRID" runat="server" />
    <asp:HiddenField ID="hidAccount" runat="server" />
    <asp:HiddenField ID="hidCompare" runat="server" />
    <asp:HiddenField ID="hidPaymentBy" runat="server" />
    <asp:HiddenField ID="hidPCGroup" runat="server" />
    <asp:HiddenField ID="hidPCSubGroup" runat="server" />
    <asp:HiddenField ID="hidUpdate" runat="server" />
    <asp:HiddenField ID="hidSendDocDate" runat="server" />
    <asp:HiddenField ID="hidDocComplete" runat="server" />
    <asp:HiddenField ID="hidReceiveDocDate" runat="server" />
    <asp:HiddenField ID="hidIncompleteNote" runat="server" />
    <asp:HiddenField ID="hidApprovedStatus" runat="server" />
    </form>
</body>
</html>
