<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchasingPreview.aspx.vb"
    Inherits="PurchaseLocal.PurchasingPreview" %>

<%@ Import Namespace="System.Data" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Purchasing Preview</title>
    <style>
        <!
        -- .FontMS8
        {
            font-family: MS Sans Serif, MS Sans Serif;
            font-size: <%=fsMS8%>pt;
        }
        .FontMSA
        {
            font-family: MS Sans Serif, MS Sans Serif;
            font-size: <%=fsMSA%>pt;
        }
        .FontMSC
        {
            font-family: MS Sans Serif, MS Sans Serif;
            font-size: <%=fsMSC%>pt;
        }
        -- > .style1
        {
            height: 136px;
        }
        .style2
        {
            height: 173px;
        }
    </style>
</head>
<body>
    <basefont name="P5 AngsanaUPC" size="2">
    <form id="form1" runat="server">
    <div>
        <table border="0" cellspacing="0" cellpadding="0" width="95%" style="font-size: <%=fsTable%>pt;
            font-family: MS Sans Serif, MS Sans Serif; font-weight: normal; border: thin;
            margin-left: 0px">
            <tr>
                <td nowrap colspan="2" align='right'>
                    &nbsp;
                    <asp:Label ID="TotalMessages" runat="server"></asp:Label><br>
                    &nbsp;<table border="0" width="100%" cellspacing="0" cellpadding="0">
                        <tr>
                            <td valign="top" rowspan="2" align='left'>
                                <img src="../images/logo.gif" alt="Pine - Pacific Co.,Ltd." width="60" height="48">
                            </td>
                            <td nowrap style="font-family: Arial, Arial; font-size: <%=fsPine%>pt" align='left'>
                                <strong>&nbsp;PINE - PACIFIC CORPORATION LIMITED</strong>
                            </td>
                        </tr>
                        <tr>
                            <td nowrap style="font-family: MS Sans Serif, MS Sans Serif; font-size: <%=fsAddr%>pt"
                                align='left'>
                                &nbsp;&nbsp;&nbsp;<%=PurchaseLocal.DBConnection.PinePacific_AddressE%>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td nowrap align="center" colspan="2" style="font-family: MS Sans Serif, MS Sans Serif;
                    font-size: <%=fsPO%>pt">
                    <u><strong>PURCHASE ORDER</strong></u>
                </td>
            </tr>
            <%For Each rsPurchasing As DataRow In HeaderReport.Rows%>
            <tr>
                <td nowrap valign="top">
                    <table border="0" width="100%" class="FontMSC">
                        <tr>
                            <td width="10%" align="right" valign="top" nowrap>
                                To :
                            </td>
                            <td width="90%" nowrap>
                                &nbsp;<%=rsPurchasing("SupplierName")%>
                            </td>
                        </tr>
                        <tr>
                            <td width="10%" align="right" valign="top" nowrap>
                                :
                            </td>
                            <td width="90%">
                                &nbsp;<%=rsPurchasing("Address")%>
                            </td>
                        </tr>
                        <tr>
                            <td width="10%" align="right" valign="top" nowrap>
                                ATTN :
                            </td>
                            <td width="90%" nowrap>
                                &nbsp;<%=rsPurchasing("ATTN")%>
                            </td>
                        </tr>
                        <tr>
                            <td width="10%" align="right" valign="top" nowrap>
                                :
                            </td>
                            <td width="90%" valign="top">
                                &nbsp;<%
                                          If Not String.IsNullOrEmpty(rsPurchasing("Tel")) And Trim(rsPurchasing("Tel")) <> "" Then
                                              Response.Write("&nbsp;Tel : " & rsPurchasing("Tel"))
                                          End If
                                          If Not String.IsNullOrEmpty(rsPurchasing("Fax")) And Trim(rsPurchasing("Fax")) <> "" Then
                                              Response.Write("<br>&nbsp;&nbsp;Fax : " & rsPurchasing("Fax"))
                                          End If
                                %>
                            </td>
                        </tr>
                    </table>
                </td>
                <td nowrap valign="top" align="right">
                    <table border="0" class="FontMSC">
                        <tr>
                            <td nowrap>
                                Ordering No.
                            </td>
                            <td nowrap>
                                : <b><%=PurchaseLocal.DBConnection.poCompany%><%=rsPurchasing("PurchaseID")%>
                                    <%If rsPurchasing("RevisionID") > 0 Then%>
                                    &nbsp; R<%=rsPurchasing("RevisionID")%>
                                    <%End If%>
                                </b>
                            </td>
                        </tr>
                        <tr>
                            <td nowrap>
                                Ordering Date
                            </td>
                            <td nowrap>
                                :
                                <%=PurchaseLocal.Utility.FDate(rsPurchasing("DateOrder"))%>
                            </td>
                        </tr>
                        <tr>
                            <td nowrap>
                                Date of Delivery / Shipment
                            </td>
                            <td nowrap>
                                :
                                <%=rsPurchasing("Delivery_Shipment")%>
                            </td>
                        </tr>
                        <tr>
                            <td nowrap>
                                Payment Term
                            </td>
                            <td nowrap>
                                :
                                <%
                                    If rsPurchasing("PaymentBy") = "T/T" Then
                                        Response.Write("Cash")
                                    ElseIf rsPurchasing("PaymentBy") = "INS" Then
                                        Response.Write("ตามตกลงในเงื่อนไข")
                                    Else
                                        Response.Write("Credit " & rsPurchasing("PaymentReference") & " Days")
                                    End If
                                %>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <%Next%>
            <tr>
                <td nowrap colspan="2">
                    <br>
                    We are pleased to place our new order with following details. :
                </td>
            </tr>
            <tr>
                <td nowrap colspan="2">
                    <table border="1" cellspacing="0" cellpadding="0" class="FontMSC" width="100%">
                        <asp:Repeater ID="RepeaterDetail" runat="server">
                            <HeaderTemplate>
                                <tr>
                                    <td align="center" nowrap style="border-left: 1px solid; border-right: 1px solid;
                                        border-top: 1px solid; border-bottom: 2px solid" width="5%">
                                        Item
                                    </td>
                                    <td align="center" nowrap style="border-left: 0px none; border-right: 1px solid;
                                        border-top: 1px solid; border-bottom: 2px solid" width="10%">
                                        ProductID
                                    </td>
                                    <td align="center" nowrap style="border-left: 0px none; border-right: 1px solid;
                                        border-top: 1px solid; border-bottom: 2px solid" width="45%">
                                        Description
                                    </td>
                                    <td align="center" nowrap style="border-left: 0px none; border-right: 1px solid;
                                        border-top: 1px solid; border-bottom: 2px solid" width="5%">
                                        Quantity
                                    </td>
                                    <td align="center" nowrap style="border-left: 0px none; border-right: 1px solid;
                                        border-top: 1px solid; border-bottom: 2px solid" width="5%">
                                        Unit
                                    </td>
                                    <td align="center" nowrap style="border-left: 0px none; border-right: 1px solid;
                                        border-top: 1px solid; border-bottom: 2px solid" width="5%">
                                        UnitPrice
                                    </td>
                                    <td align="center" nowrap style="border-left: 0px none; border-right: 1px solid;
                                        border-top: 1px solid; border-bottom: 2px solid" width="5%">
                                        Currency
                                    </td>
                                    <td align="center" nowrap style="border-left: 0px none; border-right: 1px solid;
                                        border-top: 1px solid; border-bottom: 2px solid" width="5%">
                                        Packing
                                    </td>
                                    <td align="center" nowrap style="border-left: 0px none; border-right: 1px solid;
                                        border-top: 1px solid; border-bottom: 2px solid" width="5%">
                                        Discount
                                    </td>
                                    <td align="center" nowrap style="border-left: 0px none; border-right: 1px solid;
                                        border-top: 1px solid; border-bottom: 2px solid" width="10%">
                                        Amount
                                    </td>
                                </tr>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td align="right" nowrap valign="top" style="border-left: 1px solid; border-right: 1px solid;
                                        border-top: 0px none; border-bottom: 1px solid" width="5%">
                                        <%#IIf(Eval("No") Is DBNull.Value, "", Eval("No"))%>&nbsp;
                                    </td>
                                    <td nowrap valign="top" style="border-left: 0px none; border-right: 1px solid; border-top: 0px none;
                                        border-bottom: 1px solid" width="10%">
                                        <%#IIf(Eval("ProductID") Is DBNull.Value, "&nbsp;", Eval("ProductID"))%>
                                    </td>
                                    <td nowrap valign="top" style="border-left: 0px none; border-right: 1px solid; border-top: 0px none;
                                        border-bottom: 1px solid" width="45%">                                        
                                        <%#IIf(Eval("SProductName") Is DBNull.Value, "&nbsp;", Eval("SProductName"))%>
                                        <%#IIf(Eval("PriceNote") Is DBNull.Value, "", IIf(Eval("PriceNote").ToString <> "", "<br>&nbsp;&nbsp;Note: " & Eval("PriceNote").ToString, ""))%>
                                    </td>
                                    <td nowrap align="right" valign="top" style="border-left: 0px none; border-right: 1px solid;
                                        border-top: 0px none; border-bottom: 1px solid" width="5%">
                                        <%#IIf(Eval("TotalQty") Is DBNull.Value, "&nbsp;", Eval("TotalQty"))%>
                                    </td>
                                    <td nowrap valign="top" style="border-left: 0px none; border-right: 1px solid; border-top: 0px none;
                                        border-bottom: 1px solid" width="5%">
                                        <%#IIf(Eval("Unit") Is DBNull.Value, "&nbsp;", Eval("Unit"))%>
                                    </td>
                                    <td nowrap align="right" valign="top" style="border-left: 0px none; border-right: 1px solid;
                                        border-top: 0px none; border-bottom: 1px solid" width="5%">
                                        <%#IIf(Eval("UnitCost") Is DBNull.Value, "&nbsp;", PurchaseLocal.Utility.CFormatNumber(Eval("UnitCost")))%>
                                    </td>
                                    <td nowrap align="left" valign="top" style="border-left: 0px none; border-right: 1px solid;
                                        border-top: 0px none; border-bottom: 1px solid" width="5%">
                                        <%#IIf(Eval("Currency") Is DBNull.Value, "&nbsp;", Eval("Currency"))%>
                                    </td>
                                    <td nowrap valign="top" style="text-transform: lowercase; border-left: 0px none;
                                        border-right: 1px solid; border-top: 0px none; border-bottom: 1px solid list-style-type:"
                                        width="10%">
                                        <%#IIf(Eval("Pack") Is DBNull.Value, "&nbsp;", Eval("Pack"))%>&nbsp;
                                    </td>
                                    <td nowrap align="right" valign="top" style="border-left: 0px none; border-right: 1px solid;
                                        border-top: 0px none; border-bottom: 1px solid" width="10%">
                                        <%#IIf(Eval("Discount") Is DBNull.Value, "&nbsp;", PurchaseLocal.Utility.CFormatNumber(Eval("Discount")))%>
                                    </td>
                                    <td nowrap align="right" valign="top" style="border-left: 0px none; border-right: 1px solid;
                                        border-top: 0px none; border-bottom: 1px solid" width="10%">
                                        <%#IIf(Eval("Amount") Is DBNull.Value, "&nbsp;", PurchaseLocal.Utility.CFormatNumber(Eval("Amount")))%>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                        <%For Each rsPurchasing As DataRow In HeaderReport.Rows%>
                        <tr>
                            <td colspan="8" valign="top" class="style2">
                                Note :
                                <%If rsPurchasing("PrintNote") Then%><u><%=rsPurchasing("Note")%></u><%End If%>
                            </td>
                            <td colspan="2" nowrap valign="top" style="text-align: center" rowspan='2'>
                                <table border="0" cellspacing="0" cellpadding="0" class="FontMSC">
                                    <%If pageCurrent = pageEnd Then%>
                                    <tr>
                                        <td align="right" nowrap>
                                            <b>Total Price :&nbsp;</b>
                                        </td>
                                        <td align="right" nowrap>
                                            <b>
                                                <%=FormatNumber(rsPurchasing("TotalPrice"),2)&" "&cCurrency%></b>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" nowrap>
                                            <b>Discount :&nbsp;</b>
                                        </td>
                                        <td align="right" nowrap>
                                            <b>
                                                <%=FormatNumber(rsPurchasing("TotalDiscount"),2)&" "&cCurrency%></b>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" nowrap style="border-bottom: thin solid">
                                            <b>Vat
                                                <%=rsPurchasing("VATRate")%>
                                                % :&nbsp;</b>
                                        </td>
                                        <td align="right" nowrap style="border-bottom: thin solid">
                                            <b>
                                                <%=FormatNumber(rsPurchasing("VAT"),2)&" "&cCurrency%></b>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" nowrap style="border-bottom: medium double">
                                            <b>&nbsp;&nbsp;Grand Total :&nbsp;</b>
                                        </td>
                                        <td align="right" nowrap style="border-bottom: medium double">
                                            <b>
                                                <%=FormatNumber(rsPurchasing("GrandTotal"),2)&" "&cCurrency%></b>
                                        </td>
                                    </tr>
                                    <%Else%>
                                    <tr>
                                        <td align="right" nowrap width="80%">
                                            <b>&nbsp;</b>
                                        </td>
                                        <td align="right" nowrap width="20%">
                                            <b>&nbsp;&nbsp;&nbsp;</b>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" nowrap>
                                            <b>&nbsp;</b>
                                        </td>
                                        <td align="right" nowrap>
                                            <b>&nbsp;</b>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" nowrap>
                                            <b>&nbsp;</b>
                                        </td>
                                        <td align="right" nowrap>
                                            <b>&nbsp;</b>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" nowrap>
                                            <b>&nbsp;</b>
                                        </td>
                                        <td align="right" nowrap>
                                            <b>&nbsp;</b>
                                        </td>
                                    </tr>
                                    <%End If%>
                                </table>
                                <p>
                                    <%If  Not String.IsNullOrEmpty(rsPurchasing("ApprovedBy").ToString ) Then%>
                                    <img src="<%=rsPurchasing("PicSignature")%>" alt="signature"><br>
                                    Purchasing Department
                                    <%Else%>
                                    <br>
                                    <br>
                                    <br>
                                    <br>
                                    <%End If%>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="8" valign="bottom" style="border-top: 0px">
                                <%  Select Case rsPurchasing("ReceiveLocation").ToString 
                                        Case "PINE"
                                            Response.Write("<strong>Place for delivery : PINE</strong><br/>" & PurchaseLocal.DBConnection.PinePacific_AddressT)
                                        Case "PIM"
                                            Response.Write("<strong>Place for delivery : PIM</strong><br/>" & PurchaseLocal.DBConnection.PIM_AddressT)
                                        Case "Saraburi"
                                            Response.Write("<strong>Place for delivery : Saraburi</strong><br/>" & PurchaseLocal.DBConnection.Location_SARABURI)
                                        'Case Else
                                            'Response.Write("<strong>Place for delivery : PINE</strong><br/>" & PurchaseLocal.DBConnection.PinePacific_AddressT)
                                    End Select
                                %>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="8" valign="top" class="style1">
                                Supplier response / note :<br>
                                <br>
                                <br>
                                <% If CBool(rsPurchasing("Condition1")) Or CBool(rsPurchasing("Condition2")) Or CBool(rsPurchasing("Condition3")) Or CBool(rsPurchasing("Condition4")) Or CBool(rsPurchasing("Condition5")) Then%>
                                <table border="0" class="FontMSC" cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td valign="top" colspan="2">
                                            <strong>ข้อกำหนดและเงื่อนไขการสั่งซื้อ</strong>
                                        </td>
                                    </tr>
                                    <%  If CBool(rsPurchasing("Condition1")) Then%>
                                    <tr>
                                        <td valign="top">
                                            <font face='Wingdings'>
                                                <ul>
                                                    <li></li>
                                                </ul>
                                            </font>
                                        </td>
                                        <td>
                                            Confirm PO ทุกครั้งที่ได้รับ PO
                                        </td>
                                    </tr>
                                    <% End If%>
                                    <%  If CBool(rsPurchasing("Condition2")) Then%>
                                    <tr>
                                        <td valign="top">
                                            <font face='Wingdings'>
                                                <ul>
                                                    <li></li>
                                                </ul>
                                            </font>
                                        </td>
                                        <td>
                                            แนบ PO ทุกครั้งที่มีการส่งสินค้า
                                        </td>
                                    </tr>
                                    <% End If%>
                                    <%  If CBool(rsPurchasing("Condition3")) Then%>
                                    <tr>
                                        <td valign="top">
                                            <font face='Wingdings'>
                                                <ul>
                                                    <li></li>
                                                </ul>
                                            </font>
                                        </td>
                                        <td>
                                            แนบใบ Certificate ทุกครั้งที่มีการส่งสินค้า
                                        </td>
                                    </tr>
                                    <% End If%>
                                    <%  If CBool(rsPurchasing("Condition4")) Then%>
                                    <tr>
                                        <td valign="top">
                                            <font face='Wingdings'>
                                                <ul>
                                                    <li></li>
                                                </ul>
                                            </font>
                                        </td>
                                        <td>
                                            แนบ Drawing , Diagram, Software ให้กับบริษัททุกครั้ง กรณีสั่งทำตามแบบ<br />
                                            (ทางบริษัทจะดำเนินการชำระเงินเมื่อมีเอกสารดังกล่าวครบถ้วน)
                                        </td>
                                    </tr>
                                    <% End If%>
                                    <%  If CBool(rsPurchasing("Condition5")) Then%>
                                    <tr>
                                        <td valign="top">
                                            <font face='Wingdings'>
                                                <ul>
                                                    <li></li>
                                                </ul>
                                            </font>
                                        </td>
                                        <td>
                                            ส่ง Profile ส่งแบบให้กับทางบริษัทตรวจเช็คก่อนการผลิตชิ้นงาน
                                        </td>
                                    </tr>
                                    <% End If%>
                                </table>
                                <%End If%>
                            </td>
                            <td colspan="2" nowrap valign="bottom" style="text-align: center">
                                <br>
                                <br>
                                <br>
                                <br>
                                <br>
                                ___________________________
                                <br>
                                Sign/Dated
                                <br>
                                (Confirmed and accepted order)
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <%Next%>
        </table>
        <p align="right">
            F-PC-05 R1</p>
        <br>
        <br>
        <hr noshade style="border-top: 1px dotted black; border-bottom: 1px solid white;">
        <table border="1" cellspacing="0" style="font-size: <%=fsTable%>px; font-family: MS Sans Serif, MS Sans Serif;
            font-weight: normal; border: thin; margin-left: 0px; border: 1px solid black">
            <%For Each rsPurchasing As DataRow In HeaderReport.Rows%>
            <tr>
                <td colspan="4" align="center">
                    <b>For PINE</b>
                </td>
            </tr>
            <tr>
                <td>
                    Item
                </td>
                <td align="center">
                    <%
                        If Not String.IsNullOrEmpty(rsPurchasing("PCGroup").ToString) Andalso rsPurchasing("PCGroup") <> 0 Then
                            Response.Write(rsPurchasing("PCGroup") & "." & rsPurchasing("PCSubGroup"))
                        Else
                            Response.Write("&nbsp;")
                        End If
                    %>
                </td>
                <td>
                    Repair No.
                </td>
                <td align="center">
                    <%=rsPurchasing("TRNO")%>&nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    Request By
                </td>
                <td align="center">
                    <%=rsPurchasing("ShippingAgent")%>
                    [<%=rsPurchasing("PRDivision")%>]
                </td>
                <td>
                    P/R No.
                </td>
                <td align="center">
                    <%=rsPurchasing("PRNO")%>&nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    For
                </td>
                <td align="center">
                    <%=rsPurchasing("InsuranceCompany")%>
                    [<%=rsPurchasing("ForDivision")%>]
                </td>
                </td>
                <td>
                    P/R Date
                </td>
                <td align="center">
                    <%=PurchaseLocal.Utility.FDate(rsPurchasing("PRDate"))%>
                </td>
            </tr>
            <tr>
                <td>
                    By
                </td>
                <td colspan="3">
                    <%=rsPurchasing("PurchaseOfficer")%>&nbsp;
                </td>
            </tr>
            <%Next%>
        </table>
        <p align="right">
            <asp:Label ID="RecordsCount" runat="server" Style="font-size: <%=fsTable%>px; font-family: MS Sans Serif, MS Sans Serif;
                font-weight: normal;"></asp:Label>
            <asp:Label ID="PagingLabel" runat="server" Style="font-size: <%=fsTable%>px; font-family: MS Sans Serif, MS Sans Serif;
                font-weight: normal;"></asp:Label></p>
    </div>
    <asp:HiddenField ID="hidPOID" runat="server" />
    <asp:HiddenField ID="hidRID" runat="server" />
    </form>
</body>
</html>
