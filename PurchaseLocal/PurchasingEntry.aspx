<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchasingEntry.aspx.vb"
    Inherits="PurchaseLocal.PurchasingEntry" ValidateRequest='false' %>

<%@ Register Assembly="PurchaseLocal" Namespace="PurchaseLocal" TagPrefix="cc1" %>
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
                        <%  If DBConnection.companyCode = "PiM" Then%>
                        <asp:DropDownList ID="ddCompany" runat="server" Style="color: #8C2E00; font-size: 16pt; font-weight: bold;">
                            <asp:ListItem>PIM</asp:ListItem>
                            <asp:ListItem Value="P/P">PINE-PACIFIC</asp:ListItem>
                            <asp:ListItem Value="P/M">PINE METALLOID</asp:ListItem>
                        </asp:DropDownList>
                        <%End If%>
                    </td>
                    <td align="right">
                        <asp:CheckBox ID="ChkCancelPO" runat="server" Text="Cancel P.O." />
                        <asp:Button ID="btAcion" runat="server" class="FontMS8" Style="font-family: Tahoma; font-size: 9pt; cursor: hand;" />
                        <input type="reset" value=" Reset " name="btReset" class="FontMS8" style="font-family: Tahoma; font-size: 9pt; cursor: hand;" />
                        <asp:Button ID="btCancel" runat="server" class="FontMS8" Style="font-family: Tahoma; font-size: 9pt; cursor: hand;"
                            Text="Cancel" />
                        &nbsp;
                    </td>
                </tr>
            </table>
            <table border="0" width="100%" cellspacing="1" cellpadding="0">
                <tr>
                    <td class="Label" width="15%">P/O ID :
                    </td>
                    <td class="Data" width="50%">
                        <asp:Label ID="lblPOID" runat="server"></asp:Label>
                    </td>
                    <td class="Label" width="15%">Date :
                    </td>
                    <td class="Data" width="20%" nowrap>
                        <asp:TextBox ID="txtDateOrder" runat="server" ondblclick="dblClk(this.id)"></asp:TextBox>
                        <img alt="" id="DateOrderCalender" src="images/calendar.gif" style="cursor: pointer" />

                        <script type="text/javascript">
                            Calendar.setup(
                        {
                            inputField: "txtDateOrder",         // ID of the input field
                            button: "DateOrderCalender"       // ID of the button
                        }
                      );
                        </script>

                    </td>
                </tr>
                <tr>
                    <td class="Label">Supplier :
                    </td>
                    <td class="Data" nowrap colspan="3" style='vertical-align: middle'>
                        <asp:HiddenField ID="hidSupplierID" runat="server" />
                        <asp:TextBox ID="txtSupplier" runat="server" Style="width: 350px"></asp:TextBox>
                        <input id="btSearch" type="button" value="..." style='cursor: hand; font-family: MS Sans Serif, Tahoma; font-size: xx-small;'
                            onclick="popup_supplier('hidSupplierID', 'txtSupplier', 'txtContact', 'txtTel')" />
                        <asp:Label ID="lblErrorSupplier" runat="server" Font-Bold="True" ForeColor="Red" Text="Please select supplier." Visible="False"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="Label">Contact :
                    </td>
                    <td class="Data" nowrap>
                        <asp:TextBox ID="txtContact" runat="server" Style="width: 350px"></asp:TextBox>
                    </td>
                    <td class="Label">Tel :
                    </td>
                    <td class="Data" nowrap>
                        <asp:TextBox ID="txtTel" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="Label">Payment :
                    </td>
                    <td class="Data" nowrap style='vertical-align: middle'>
                        <asp:RadioButton ID="radCash" runat="server" Text="Cash" GroupName="Payment" Checked="true" /><asp:RadioButton
                            ID="radInstallment" runat="server" Text="Installment" GroupName="Payment" /><asp:RadioButton
                                ID="radCredit" runat="server" Text="Credit" GroupName="Payment" />&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="txtCredit" runat="server" Style="width: 50px; text-align: right"
                        Text="0" Enabled="False"></asp:TextBox>
                        &nbsp;Days
                    </td>
                    <td class="Label">Date of Delivery :
                    </td>
                    <td class="Data" nowrap>
                        <asp:TextBox ID="txtDateOfDelivery" runat="server" ondblclick="dblClk(this.id)"></asp:TextBox>
                        <img alt="" id="dateDalivery" src="images/calendar.gif" style="cursor: pointer" />
                    </td>

                    <script type="text/javascript">
                        Calendar.setup(
                        {
                            inputField: "txtDateOfDelivery",         // ID of the input field
                            button: "dateDalivery"       // ID of the button
                        }
                      );
                    </script>

                </tr>
                <tr>
                    <td class="Label">Invoice :
                    </td>
                    <td class="Data" nowrap style='vertical-align: middle'>
                        <asp:TextBox ID="txtInvoice" runat="server"></asp:TextBox>
                    </td>
                    <td class="Label">Invoice Date :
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
                    <td class="Label">Tax Invoice :
                    </td>
                    <td class="Data" nowrap style='vertical-align: middle'>
                        <asp:TextBox ID="txtTax" runat="server"></asp:TextBox>
                    </td>
                    <td class="Label">Tax Date :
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
                        <font style="display: none">EstimateDep (date) :</font> Lot Shipment :</td>
                    <td class="Data1" nowrap>
                        <asp:RadioButton ID="rdAD" runat="server" GroupName="LotShipment" Text=" AD " />/<asp:RadioButton ID="rdSH" runat="server" GroupName="LotShipment" Text=" SH " />/<asp:RadioButton ID="rdEN" runat="server" GroupName="LotShipment" Text=" EN " />/
                    <asp:RadioButton ID="rdLC" runat="server" GroupName="LotShipment" Text="LC "  /> 
                        <asp:TextBox ID="txtEstimateDep1" runat="server" ondblclick="dblClk(this.id)" Visible="False"></asp:TextBox>
                        <asp:TextBox ID="txtEstimateDep2" runat="server" ondblclick="dblClk(this.id)" Visible="False"></asp:TextBox>
                        <asp:TextBox ID="txtEstimateDep3" runat="server" ondblclick="dblClk(this.id)" Visible="False"></asp:TextBox>
                        <asp:TextBox ID="txtEstimateDep4" runat="server" ondblclick="dblClk(this.id)" Visible="False"></asp:TextBox>
                    </td>
                    <td class="Label1">Receive Date :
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
                        <asp:TextBox ID="EstimateArr1" runat="server" ondblclick="dblClk(this.id)" Visible="False"></asp:TextBox>
                        <asp:TextBox ID="EstimateArr2" runat="server" ondblclick="dblClk(this.id)" Visible="False"></asp:TextBox>
                        <asp:TextBox ID="EstimateArr3" runat="server" ondblclick="dblClk(this.id)" Visible="False"></asp:TextBox>
                        <asp:TextBox ID="EstimateArr4" runat="server" ondblclick="dblClk(this.id)" Visible="False"></asp:TextBox>
                    </td>
                    <td class="Label1">Receive By :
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
                        <asp:TextBox ID="InfoDate1" runat="server" ondblclick="dblClk(this.id)" Visible="False"></asp:TextBox>
                        <asp:TextBox ID="InfoDate2" runat="server" ondblclick="dblClk(this.id)" Visible="False"></asp:TextBox>
                        <asp:TextBox ID="InfoDate3" runat="server" ondblclick="dblClk(this.id)" Visible="False"></asp:TextBox>
                        <asp:TextBox ID="InfoDate4" runat="server" ondblclick="dblClk(this.id)" Visible="False"></asp:TextBox>
                    </td>
                    <td class="Label1">Receive Location :
                    </td>
                    <td class="Data1">
                        <asp:DropDownList ID="ddlLocation" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td colspan="6">
                        <asp:Repeater ID="repeaterProduct" runat="server">
                            <HeaderTemplate>
                                <table border="1" width="100%" cellspacing="1">
                                    <tr>
                                        <th>No.
                                        </th>
                                        <th>Description
                                        </th>
                                        <th>Quantity
                                        </th>
                                        <th>Unit
                                        </th>                                        
                                        <th>Pack
                                        </th>
                                        <th>Unit Price
                                        </th>
                                        <th>Discount
                                        </th>
                                        <th>Amount
                                        </th>
                                        <th class="Label1" style="text-align: center">Category of Asset
                                        </th>
                                    </tr>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr class="tbDetail0">
                                    <td rowspan="2">
                                        <asp:Label ID="lblNo" runat="server" Text='<%#Eval("No") %>'></asp:Label>
                                        <asp:HiddenField ID="hidNo" runat="server" Value='<%#Eval("No") %>' />
                                    </td>
                                    <td rowspan="2" nowrap>
                                        <asp:HiddenField ID="hidProductId" runat="server" Value='<%#Eval("ProductID") %>' />
                                        <asp:TextBox ID="txtProduct" runat="server" Width='300px' Text='<%#Eval("ProductName") %>'></asp:TextBox>
                                        <asp:Image ID="imgProductSearch" runat="server" Height="22px" ImageUrl="images/Search-icon.gif"
                                            Style="cursor: pointer;" />
                                        <br />
                                        <asp:TextBox ID="txtSProductName" runat="server" Style="border-bottom: black 1px dotted; border-left: 0px; border-top: 0px; border-right: 0px; width: 300px; background-color: Transparent;"
                                            Text='<%#Eval("SProductName") %>'></asp:TextBox>
                                        <br />
                                        <asp:Label ID="lblError" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>
                                    </td>
                                    <td style="text-align: right">
                                        <asp:TextBox ID="txtTotalQty" runat="server" Text='<%#Eval("TotalQty") %>' Style="text-align: right"
                                            onkeypress="return isNumberKey(event);"></asp:TextBox>
                                    </td>
                                    <td style="text-align: center">
                                        <asp:DropDownList ID="cboUnit" runat="server"></asp:DropDownList>
                                        <%--<asp:TextBox ID="txtPUnit" runat="server" Text='<%#Eval("Unit") %>' MaxLength="5"
                                            Style="width: 80px"></asp:TextBox>--%>
                                    </td>                                    
                                    <td style="text-align: center">
                                        <asp:DropDownList ID="cboPack" runat="server"></asp:DropDownList>
                                        <asp:HiddenField ID="hidPackID" runat="server" Value='<%#Eval("PackID") %>' />
                                    </td>
                                    <td style="text-align: right">
                                        <asp:TextBox ID="txtPUnitCost" runat="server" Text='<%#Eval("UnitCost") %>' Style="text-align: right"
                                            onkeypress="return isNumberKey(event);"></asp:TextBox>
                                    </td>
                                    <td style="text-align: right">
                                        <asp:TextBox ID="txtDiscount" runat="server" Text='<%#Eval("Discount") %>' Style="text-align: right"
                                            onkeypress="return isNumberKey(event);"></asp:TextBox>
                                    </td>
                                    <td style="text-align: right">
                                        <asp:TextBox ID="txtAmount" runat="server" Text='<%#Eval("Amount") %>' Style="text-align: right; border: 0px; background-color: Transparent;"></asp:TextBox>
                                        <asp:HiddenField ID="hidAmount" runat="server" Value='<%#Eval("Amount") %>' />
                                    </td>
                                    <td class="Label1" style="text-align: left; vertical-align: top" rowspan="2">
                                        <asp:DropDownList ID="ddlAsset" runat="server">
                                        </asp:DropDownList>
                                        <asp:HiddenField ID="hidAsset" runat="server" Value='<%#Eval("AssetID") %>' />
                                    </td>
                                </tr>
                                <tr class="tbDetail0">
                                    <td colspan="6">Note :<asp:TextBox ID="txtNote" runat="server" Style="border-bottom: black 1px dotted; border-left: 0px; border-top: 0px; border-right: 0px; width: 80%; background-color: Transparent;"
                                        Text='<%#Eval("PriceNote") %>'></asp:TextBox>
                                        <br />
                                        <asp:TextBox ID="txtPRNo" runat="server" Text='<%#Eval("PRNO")%>' Style="border-bottom: black 1px dotted; border-left: 0px; border-top: 0px; border-right: 0px; width: 90px; background-color: Transparent;">
                                        </asp:TextBox>-<asp:TextBox ID="txtPRItem" runat="server" Text='<%#Eval("ItemNo")%>' Style="border-bottom: black 1px dotted; border-left: 0px; border-top: 0px; border-right: 0px; width: 20px; background-color: Transparent;"></asp:TextBox>

                                        <asp:HiddenField ID="hidPRNO" runat="server" Value='<%#Eval("PRNO")%>' />
                                        <asp:HiddenField ID="hidItemPRNo" runat="server" Value='<%#Eval("ItemNo")%>' />
                                    </td>
                                </tr>
                            </ItemTemplate>
                            <AlternatingItemTemplate>
                                <itemtemplate>
                <tr class="tbDetail1">
                    <td rowspan="2">
                        <asp:Label ID="lblNo" runat="server" Text='<%#Eval("No") %>'></asp:Label>
                        <asp:HiddenField ID="hidNo" runat="server" Value='<%#Eval("No") %>' />
                    </td>
                    <td rowspan="2" nowrap>
                        <asp:HiddenField ID="hidProductId" runat="server" Value='<%#Eval("ProductID") %>' />
                        <asp:TextBox ID="txtProduct" runat="server" Width='300px' Text='<%#Eval("ProductName") %>'></asp:TextBox>
                        <asp:Image ID="imgProductSearch" runat="server" Height="22px" ImageUrl="images/Search-icon.gif"
                            Style="cursor: pointer;" />
                        <br />
                        <asp:TextBox ID="txtSProductName" runat="server" Style="border-bottom: black 1px dotted;
                            border-left: 0px; border-top: 0px; border-right: 0px; width: 300px; background-color: Transparent;"
                            Text='<%#Eval("SProductName") %>'></asp:TextBox>
                            <br />
                            <asp:Label ID="lblError" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>
                    </td>
                    <td style="text-align:right">
                        <asp:TextBox ID="txtTotalQty" runat="server" Text='<%#Eval("TotalQty") %>' style="text-align:right" onkeypress="return isNumberKey(event);"></asp:TextBox>
                    </td>
                   <td style="text-align: center">
                        <asp:DropDownList ID="cboUnit" runat="server"></asp:DropDownList>
                        <%--<asp:TextBox ID="txtPUnit" runat="server" Text='<%#Eval("Unit") %>' MaxLength="5"
                            Style="width: 80px"></asp:TextBox>--%>
                    </td>                   
                    <td style="text-align: center">
                    <asp:DropDownList ID="cboPack" runat="server"></asp:DropDownList>
                        <asp:HiddenField ID="hidPackID" runat="server" Value='<%#Eval("PackID") %>' />
                    </td>
                    <td style="text-align:right">
                        <asp:TextBox ID="txtPUnitCost" runat="server" Text='<%#Eval("UnitCost") %>' style="text-align:right" onkeypress="return isNumberKey(event);"></asp:TextBox>
                    </td>
                    <td style="text-align:right">
                        <asp:TextBox ID="txtDiscount" runat="server" Text='<%#Eval("Discount") %>' Style="text-align: right"></asp:TextBox>
                        
                    </td>
                    <td style="text-align:right">
                        <asp:TextBox ID="txtAmount" runat="server" Text='<%#Eval("Amount") %>' Style="text-align: right;border:0px; background-color:inherit"></asp:TextBox>
                        <asp:HiddenField ID="hidAmount" runat="server" value='<%#Eval("Amount") %>'/>
                    </td>
                    <td class="Label1" style="text-align: left;vertical-align:top" rowspan="2">
                        <asp:DropDownList ID="ddlAsset" runat="server">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hidAsset" runat="server" Value='<%#Eval("AssetID") %>' />
                    </td>
                </tr>
                <tr class="tbDetail1">
                    <td colspan="6">
                        Note :<asp:TextBox ID="txtNote" runat="server" Style="border-bottom: black 1px dotted;
                            border-left: 0px; border-top: 0px; border-right: 0px; width: 80%; background-color: Transparent;"
                            Text='<%#Eval("PriceNote") %>'></asp:TextBox>
                   <br />
                         <asp:TextBox ID="txtPRNo" runat="server" Text='<%#Eval("PRNO")%>' Style="border-bottom: black 1px dotted;
                                        border-left: 0px; border-top: 0px; border-right: 0px; width: 90px; background-color: Transparent;">
                                    </asp:TextBox>-<asp:TextBox ID="txtPRItem" runat="server" Text='<%#Eval("ItemNo")%>' Style="border-bottom: black 1px dotted;
                                        border-left: 0px; border-top: 0px; border-right: 0px; width: 20px; background-color: Transparent;"></asp:TextBox>
                         <asp:HiddenField ID="hidPRNO" runat="server" Value='<%#Eval("PRNO")%>' />
                         <asp:HiddenField ID="hidItemPRNo" runat="server" Value='<%#Eval("ItemNo")%>' />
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
                                <td class="Label1" nowrap>Request By :
                                </td>
                                <td class="Label1" nowrap colspan="5" style="text-align: left">
                                    <asp:TextBox ID="txtRequestBy" runat="server"></asp:TextBox>
                                    <asp:DropDownList ID="ddlDivisionRequest" runat="server">
                                    </asp:DropDownList>
                                </td>
                                <td class="Label" nowrap>Total :
                                </td>
                                <td class="Label" style="text-align: left">
                                    <asp:TextBox ID="txtTotal" runat="server" Style="text-align: right">0.00</asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="Label1" nowrap>For :
                                </td>
                                <td class="Label1" colspan="5" nowrap style="text-align: left">
                                    <asp:TextBox ID="txtFor" runat="server"></asp:TextBox>
                                    <asp:DropDownList ID="ddlDivisionFor" runat="server">
                                    </asp:DropDownList>
                                    <asp:CustomValidator ID="CustomValidatorFor" runat="server" ControlToValidate="txtFor"
                                        ErrorMessage="The message exceeds 50 characters" Font-Bold="True"></asp:CustomValidator>
                                </td>
                                <td class="Label" nowrap>Discount :
                                </td>
                                <td class="Label" style="text-align: left">
                                    <asp:TextBox ID="txtDiscount" runat="server" Style="text-align: right" onkeypress="return isNumberKey(event);">0.00</asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="Label1" nowrap>P/R No :
                                </td>
                                <td class="Label1" style="text-align: left">
                                    <asp:TextBox ID="txtPRNo" runat="server"></asp:TextBox>
                                </td>
                                <td class="Label1" nowrap>Date :
                                </td>
                                <td class="Label1" style="text-align: left">
                                    <asp:TextBox ID="txtPRDate" runat="server"></asp:TextBox>
                                </td>
                                <td class="Label1" nowrap>Repair No :
                                </td>
                                <td class="Label1" style="text-align: left">
                                    <asp:TextBox ID="txtRepairNo" runat="server"></asp:TextBox>
                                </td>
                                <td class="Label">Vat
                                <asp:TextBox ID="txtVatRate" runat="server" Style="width: 30px; text-align: right">7</asp:TextBox>
                                    %
                                </td>
                                <td class="Label" style="text-align: left">
                                    <asp:TextBox ID="txtVat" runat="server" Style="text-align: right">0.00</asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="Label1">Compare:
                                </td>
                                <td colspan="5" class="Label1" style="text-align: left">
                                    <asp:DropDownList ID="ddlCompare" runat="server">
                                    </asp:DropDownList>
                                </td>
                                <td class="Label">GrandTotal :
                                </td>
                                <td class="Label" style="text-align: left">
                                    <asp:TextBox ID="txtGrandTotal" runat="server" Style="text-align: right">0.00</asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="Label1" nowrap>&nbsp;
                                </td>
                                <td colspan="5" class="Label1" style="text-align: left">&nbsp;
                                </td>
                                <td class="Label" nowrap>Purchasing Officer :
                                </td>
                                <td class="Label" style="text-align: left">
                                    <asp:DropDownList ID="ddlPurchaseOfficer" runat="server">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <table border="0" border="0" width="100%" cellspacing="1">
                            <tr>
                                <td valign="top" style="width: 10%" nowrap>&nbsp;<asp:CheckBox ID="checkNote" runat="server" Text="*** Note :" />
                                </td>
                                <td>
                                    <asp:TextBox ID="txtNote" runat="server" TextMode="MultiLine" Height="120px" Width="375px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" style="width: 10%" nowrap>*** Note For Shipment :
                                </td>
                                <td>
                                    <asp:TextBox ID="txtNoteForShipment" runat="server" TextMode="MultiLine" Height="120px"
                                        Width="375px"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <table border="1" cellspacing="1" width="100%" style="font-family: MS Sans Serif; font-size: 4pt">
                            <tr>
                                <td valign="top">
                                    <table border="0" class="FontMS8" width="100%">
                                        <tr>
                                            <td valign="top" style="background-color: rgb(192,192,192)" align="center">
                                                <asp:CheckBox ID="CheckBox1" runat="server" Checked='true' />
                                            </td>
                                            <td style="background-color: rgb(192,192,192)">Confirm PO ทุกครั้งที่ได้รับ PO
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="background-color: rgb(128,128,192)" align="center">
                                                <asp:CheckBox ID="CheckBox2" runat="server" Checked='true' />
                                            </td>
                                            <td style="background-color: rgb(128,128,192)">แนบ PO ทุกครั้งที่มีการส่งสินค้า
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="background-color: rgb(128,128,64)" align="center">
                                                <asp:CheckBox ID="CheckBox3" runat="server" Checked='true' />
                                            </td>
                                            <td style="background-color: rgb(128,128,64)">แนบใบ Certificate ทุกครั้งที่มีการส่งสินค้า
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="background-color: rgb(128,128,128)" align="center">
                                                <asp:CheckBox ID="CheckBox4" runat="server" Checked='true' />
                                            </td>
                                            <td style="background-color: rgb(128,128,128)">แนบ Drawing , Diagram, Software ให้กับบริษัททุกครั้ง กรณีสั่งทำตามแบบ (ทางบริษัทจะดำเนินการชำระเงินเมื่อมีเอกสารดังกล่าวครบถ้วน)
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="background-color: rgb(255,128,128)" align="center">
                                                <asp:CheckBox ID="CheckBox5" runat="server" Checked='true' />
                                            </td>
                                            <td style="background-color: rgb(255,128,128)">ส่ง Profile ส่งแบบให้กับทางบริษัทตรวจเช็คก่อนการผลิตชิ้นงาน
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
        <asp:HiddenField ID="hidPOID" runat="server" />
        <asp:HiddenField ID="hidMode" runat="server" />
        <asp:HiddenField ID="hidRID" runat="server" />
        <asp:HiddenField ID="hidPRNo" runat="server" />
        <!-- div Popup Supplier -->
        <div class="sample_popup" id="popup" style="display: none;">
            <div class="menu_form_header" id="popup_drag">
                <img class="menu_form_exit" id="popup_exit" src="images/form_exit.png" alt="" />
                &nbsp;&nbsp;&nbsp;::: Supplier List :::
            </div>
            <div class="menu_form_body" id="divSupplier" runat="server">
                <iframe id="FramePopup" src="" width='580px' height='300'></iframe>
            </div>
        </div>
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
