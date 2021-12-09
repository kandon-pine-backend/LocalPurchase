<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchasingEntries.aspx.vb"
    Inherits="PurchaseLocal.PurchasingEntries" ValidateRequest='false' %>

<%@ Import Namespace="System.Data" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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

    <script language="javascript" type="text/javascript">
        function getCalendarDate() {
            var months = new Array(13);
            months[0] = "Jan";
            months[1] = "Feb";
            months[2] = "Mar";
            months[3] = "Apr";
            months[4] = "May";
            months[5] = "Jun";
            months[6] = "Jul";
            months[7] = "Aug";
            months[8] = "Sep";
            months[9] = "Oct";
            months[10] = "Nov";
            months[11] = "Dec";
            var now = new Date();
            var monthnumber = now.getMonth();
            var monthname = months[monthnumber];
            var monthday = now.getDate();
            var year = now.getYear();
            if (year < 2000) { year = year + 1900; }
            var dateString = monthday +
                    ' ' +
                    monthname +
                    ' ' +
                    year;
            return dateString;
        }

        function dblClk(ctrlid) {
            var currentTime = new Date();
            var month = currentTime.getMonth() + 1;
            var day = currentTime.getDate();
            var year = currentTime.getFullYear();
            document.getElementById(ctrlid).value = getCalendarDate();    // day + "/" + month + "/" + year;
        }
        function BrowFile(cFile, o) {
            o.value = vb_replace(cFile);
        }

        function POItemChange() {
            var length = "";
            for (i = 0; i < 20; i++) {
                var control = 1;
                control += parseFloat(i);
                if (control < 10)
                    length = "0" + control;
                else length = control;
                document.getElementById("repeaterProduct_ctl" + length + "_ddlOverallItem").value = document.getElementById("ddlOverallItem").value;
            }
        }
    </script>

    <script language="vbscript">
        Function vb_replace( cVal )
	        a=replace( cVal, "\", "/" )
	        vb_replace="http://localhost/ppoffice/WebPurchaseLocal/" & mid(a,4)
        End Function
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
        </tr>
        <tr>
            <td bgcolor="#808000">
                <font class="FontMS8" color="#00FFFF">&nbsp;Mode : Entry</font>
            </td>
        </tr>
    </table>
    <div>
        <table border="0" width="100%" cellspacing="1">
            <tr>
                <td>
                    <asp:Label ID="lbError" runat="server" ForeColor="Red" Font-Bold="true" Visible="false"></asp:Label>
                </td>
                <td align="right">
                    <asp:CheckBox ID="ChkCancelPO" runat="server" Text="Cancel P.O." />
                    &nbsp;
                    <asp:Button ID="btAcion" runat="server" class="FontMS8" Style="font-family: Tahoma;
                        font-size: small; cursor: hand;" />
                    <input type="reset" value=" Reset " name="btReset" class="FontMS8" style="font-family: Tahoma;
                        font-size: small; cursor: hand;" />
                    <asp:Button ID="btCancel" runat="server" class="FontMS8" Style="font-family: Tahoma;
                        font-size: small; cursor: hand;" Text="Cancel" />
                    &nbsp;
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
                    <asp:RadioButton ID="radCash" runat="server" Text="Cash" GroupName="Payment" Checked="true" /><asp:RadioButton
                            ID="radInstallment" runat="server" Text="Installment" GroupName="Payment" /><asp:RadioButton
                                ID="radCredit" runat="server" Text="Credit" GroupName="Payment" />&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="txtCredit" runat="server" Style="width: 50px; text-align: right"
                        Text="0" Enabled="False"></asp:TextBox>
                        &nbsp;Days

                  <%--  <asp:Label ID="lblPayment" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblCredit" runat="server" Text="0"></asp:Label>
                    &nbsp;Days--%>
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
                    <asp:TextBox ID="txtInvoice" runat="server"></asp:TextBox>
                </td>
                <td class="Label">
                    Invoice Date :
                </td>
                <td class="Data" nowrap>
                    <asp:TextBox ID="txtInvoiceDate" runat="server" ondblclick="dblClk(this.id)"></asp:TextBox>
                    <img alt="" id="imgInvoiceDate" src="images/calendar.gif" style="cursor: pointer" />

                    <script type="text/javascript">
                        Calendar.setup(
					{
					    inputField: "txtInvoiceDate",         // ID of the input field
					    button: "imgInvoiceDate"       // ID of the button
					}
				  );
                    </script>

                </td>
            </tr>
            <tr>
                <td class="Label">
                    Tax Invoice :
                </td>
                <td class="Data" nowrap style='vertical-align: middle'>
                    <asp:TextBox ID="txtTax" runat="server"></asp:TextBox>
                </td>
                <td class="Label">
                    Tax Date :
                </td>
                <td class="Data" nowrap>
                    <asp:TextBox ID="txtTaxDate" runat="server" ondblclick="dblClk(this.id)"></asp:TextBox>
                    <img alt="" id="imgTaxDate" src="images/calendar.gif" style="cursor: pointer" />

                    <script type="text/javascript">
                        Calendar.setup(
					{
					    inputField: "txtTaxDate",         // ID of the input field
					    button: "imgTaxDate"       // ID of the button
					}
				  );
                    </script>

                </td>
            </tr>
            <tr>
                <td nowrap class="Label1">
                   Lot Shipment <asp:RadioButton ID="rdAD" runat="server" GroupName="LotShipment" Text=" AD " AutoPostBack="true" />/<asp:RadioButton ID="rdSH" runat="server" GroupName="LotShipment" Text=" SH " AutoPostBack="true" />/<asp:RadioButton ID="rdEN" runat="server" GroupName="LotShipment" Text=" EN " AutoPostBack="true" />/
                    <asp:RadioButton ID="rdLC" runat="server" GroupName="LotShipment" Text="LC " AutoPostBack="true" />
                    : <font style="display: none">EstimateDep (date) :</font>
                </td>
                <td class="Data1" nowrap>
                    <asp:TextBox ID="txtLotShipment" runat="server"></asp:TextBox>
                    <asp:Label ID="lblEstimateDep1" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                    <asp:Label ID="lblEstimateDep2" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                    <asp:Label ID="lblEstimateDep3" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                    <asp:Label ID="lblEstimateDep4" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                </td>
                <td class="Label1">
                    Receive Date :
                </td>
                <td class="Data1">
                    <asp:TextBox ID="txtDateArrive" runat="server" ondblclick="dblClk(this.id)"></asp:TextBox>
                    <img alt="" id="imgDateArrive" src="images/calendar.gif" style="cursor: pointer" />

                    <script type="text/javascript">
                        Calendar.setup(
					{
					    inputField: "txtDateArrive",         // ID of the input field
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
                    <asp:Label ID="lblEstimateArr1" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                    <asp:Label ID="lblEstimateArr2" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                    <asp:Label ID="lblEstimateArr3" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                    <asp:Label ID="lblEstimateArr4" runat="server" CssClass="ETD" Visible="false"></asp:Label>
                </td>
                <td class="Label1">
                    Receive By :
                </td>
                <td class="Data1">
                    <asp:TextBox ID="txtReceiveBy" runat="server"></asp:TextBox>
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
                                        Pack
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
                                    <a href='../Entry/ProductView.asp?btMove=Find&cFind=<%#Eval("ProductID") %>'>
                                        <asp:Label ID="lblProduct" runat="server" Text='<%#Eval("ProductName") %>'></asp:Label></a>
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
                                <td style="text-align: center">
                                    <asp:Label ID="lblPack" runat="server" Text='<%#Eval("Pack") %>'></asp:Label>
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
                                    <a href='../Entry/ProductView.asp?btMove=Find&cFind=<%#Eval("ProductID") %>'>
                                        <asp:Label ID="lblProduct" runat="server" Text='<%#Eval("ProductName") %>'></asp:Label></a>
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
                                 <td style="text-align: center">
                                    <asp:Label ID="lblPack" runat="server" Text='<%#Eval("Pack") %>'></asp:Label>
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
                                Request By :
                            </td>
                            <td class="Label1" nowrap colspan="5" style="text-align: left">
                                <asp:Label ID="lblRequestBy" runat="server"></asp:Label>
                                &nbsp;<font color="blue">[<asp:Label ID="lblDivisionRequest" runat="server"></asp:Label>]</font>
                            </td>
                            <td class="Label" nowrap>
                                Total :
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
                                Vat
                                <asp:Label ID="lblVatRate" runat="server"></asp:Label>
                                %
                            </td>
                            <td class="Label" style="text-align: right">
                                <asp:Label ID="lblVat" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="Label1">
                                Compare:
                            </td>
                            <td colspan="5" class="Label1" style="text-align: left">
                                <asp:DropDownList ID="ddlCompare" runat="server">
                                </asp:DropDownList>
                            </td>
                            <td class="Label">
                                GrandTotal :
                            </td>
                            <td class="Label" style="text-align: right">
                                <asp:Label ID="lblGrandTotal" runat="server"></asp:Label>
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
                            <td class="Label" nowrap>
                                Purchase Officer :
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
                                <font face='Wingdings' size='4pt'>&#0254;</font>
                                <%Else%>
                                <font face='Wingdings' size='4pt'>&#0168;</font>
                                <%End If%>&nbsp;*** Note :
                            </td>
                            <td valign="top"">
                                <asp:Label ID="lblNote" runat="server" TextMode="MultiLine" Width="375px"></asp:Label>
                            </td>
                            <td rowspan="3" style="vertical-align: Top">
                                <div align="right">
                                </div>
                            </td>
                            <%-- ดึงเลขที่ Journal จากโปรแกรมบัญชี--%>
                            <td rowspan="2" style="text-align: left; width: 1px" valign="top" nowrap>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="width: 10%" nowrap>
                                *** Note For Shipment :
                            </td>
                            <td style="vertical-align: top">
                                <asp:TextBox ID="txtNoteForShipment" runat="server" TextMode="MultiLine" Width="350px"
                                    Height="120px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="width: 10%" nowrap>
                                *** Note For Approve :
                            </td>
                            <td style="vertical-align: top">
                                <asp:Label ID="lblNoteForApprove" runat="server" TextMode="MultiLine" Width="375px"></asp:Label>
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
                                            <font face='Wingdings' size='4pt'>&#0254;</font>
                                            <%Else%>
                                            <font face='Wingdings' size='4pt'>&#0168;</font>
                                            <%End If%>
                                        </td>
                                        <td style="background-color: rgb(192,192,192)">
                                            Confirm PO ทุกครั้งที่ได้รับ PO
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" style="background-color: rgb(128,128,192)" align="center">
                                            <%If hidTermCondition2.Value = True Then%>
                                            <font face='Wingdings' size='4pt'>&#0254;</font>
                                            <%Else%>
                                            <font face='Wingdings' size='4pt'>&#0168;</font>
                                            <%End If%>
                                        </td>
                                        <td style="background-color: rgb(128,128,192)">
                                            แนบ PO ทุกครั้งที่มีการส่งสินค้า
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" style="background-color: rgb(128,128,64)" align="center">
                                            <%If hidTermCondition3.Value = True Then%>
                                            <font face='Wingdings' size='4pt'>&#0254;</font>
                                            <%Else%>
                                            <font face='Wingdings' size='4pt'>&#0168;</font>
                                            <%End If%>
                                        </td>
                                        <td style="background-color: rgb(128,128,64)">
                                            แนบใบ Certificate ทุกครั้งที่มีการส่งสินค้า
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" style="background-color: rgb(128,128,128)" align="center">
                                            <%If hidTermCondition4.Value = True Then%>
                                            <font face='Wingdings' size='4pt'>&#0254;</font>
                                            <%Else%>
                                            <font face='Wingdings' size='4pt'>&#0168;</font>
                                            <%End If%>
                                        </td>
                                        <td style="background-color: rgb(128,128,128)">
                                            แนบ Drawing , Diagram, Software ให้กับบริษัททุกครั้ง กรณีสั่งทำตามแบบ (ทางบริษัทจะดำเนินการชำระเงินเมื่อมีเอกสารดังกล่าวครบถ้วน)
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" style="background-color: rgb(255,128,128)" align="center">
                                            <%If hidTermCondition5.Value = True Then%>
                                            <font face='Wingdings' size='4pt'>&#0254;</font>
                                            <%Else%>
                                            <font face='Wingdings' size='4pt'>&#0168;</font>
                                            <%End If%>
                                        </td>
                                        <td style="background-color: rgb(255,128,128)">
                                            ส่ง Profile ส่งแบบให้กับทางบริษัทตรวจเช็คก่อนการผลิตชิ้นงาน
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                </td>
            </tr>
        </table>
    </div>
    <asp:HiddenField ID="hidSupplierID" runat="server" />
    <asp:HiddenField ID="hidPOID" runat="server" />
    <asp:HiddenField ID="hidRID" runat="server" />
    <asp:HiddenField ID="hidTermCondition1" runat="server" />
    <asp:HiddenField ID="hidTermCondition2" runat="server" />
    <asp:HiddenField ID="hidTermCondition3" runat="server" />
    <asp:HiddenField ID="hidTermCondition4" runat="server" />
    <asp:HiddenField ID="hidTermCondition5" runat="server" />
    <asp:HiddenField ID="hidPrintNote" runat="server" />
    </form>
</body>
</html>
