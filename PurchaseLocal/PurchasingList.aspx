<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchasingList.aspx.vb"
    Inherits="PurchaseLocal.PurchasingList" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=windows-874">
    <title>Purchasing List</title>
    <style>
        <! -- INPUT {
            font-family: Tahoma;
            font-size: 9pt;
            cursor: pointer;
        }

        TABLE {
            font-family: Tahoma;
            font-size: 9pt;
        }

        BODY {
            font-family: Tahoma;
            font-size: 9pt;
        }

        A {
            text-decoration: none;
        }

            A:hover {
                text-decoration: Underline;
            }

        -- >
    </style>
</head>
<basefont face="Tahoma">
<body topmargin="0" leftmargin="0" background="images/Back2.jpg">
    <form id="form1" runat="server">
        <table border="0" width="100%" cellspacing="0" cellpadding="1">
            <tr bgcolor="#800000">
                <td>
                    <font color="#FFFF00"><em><big><big><strong>&nbsp;Purchasing&nbsp;</strong></big></big></em></font>
                </td>
                <td align="right">
                    <asp:Button ID="Prev" runat="server" Text="<-Prev" Style='cursor: hand; font-family: Tahoma; font-size: 9pt' />
                    <asp:Button ID="btNext" runat="server" Text="Next->" Style='cursor: hand; font-family: Tahoma; font-size: 9pt' />
                    <font color="#FFFF00">Search Supplier Name : </font>
                    <asp:TextBox ID="txtSupplier" runat="server"></asp:TextBox>
                    <asp:Button ID="btFind" runat="server" Text=" Find " Style="font-family: Tahoma; font-size: 9pt" />
                </td>
            </tr>
            <tr bgcolor="#808000">
                <td align="left">
                    <font color="#00FFFF">&nbsp;Mode : List
                    <asp:Label ID="lblFormTime" runat="server"></asp:Label></font>
                </td>
                <td align="right">
                    <asp:CheckBox ID="chkMy" runat="server" Text="My Job" Font-Bold="true" ForeColor="Gold" Checked="true" AutoPostBack="true" />
                    <asp:DropDownList ID="ddlRevision" runat="server" AutoPostBack="True">
                        <asp:ListItem Value="True">Not Revise</asp:ListItem>
                        <asp:ListItem Value="False">All</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btAdd" runat="server" Text=" Add " Style='cursor: hand; font-family: Tahoma; font-size: 9pt' />
                    <asp:Button ID="btAddFromPR" runat="server" Text=" Add from P/R " Style='cursor: hand; font-family: Tahoma; font-size: 9pt' />
                </td>
            </tr>
        </table>
        <div style="margin-top: 20px">
            <font size="2"><b>
                <%If InStr(Session("Division"), "IT") Or InStr(Session("Division"), "MM") Or Session("UserName") = "Patthawadee Suanyim" Then%>
            |<a href="PurchasingPending.aspx"> Pending </a>
                <%End If%>
            | List | <a href="../Entry/PurchasingListDetail.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">Detail</a> | <a href="../Entry/PurchaseArrival.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">Arrival</a> | <a href="../Entry/PurchaseSchedule.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">Calendar</a> | <a href="../Entry/PurchasingDueList.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">Payment</a> | <a href="report/PurchaseAssessment.aspx">Assessment</a>
                | <a href="../Entry/PurchasingCompare.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">Compare</a> | <a href="report/StaticPurchaseOrder.aspx">Statistic</a> |<a href="report/ReportEvaluationSupplier.aspx">Evaluation Supplier</a> |
                            <a href="report/ReportProblemOrderLate.aspx">Problem Order KPI </a>| </b>
            </font>
            <table border="1" style="color: rgb(0,0,128)" width="100%" bordercolorlight="Olive"
                bordercolordark="Maroon" cellpadding="1" cellspacing="1">
                <tr style="background-color: rgb(0,128,128); color: rgb(255,255,0)">
                    <th width="5%" nowrap>
                        <asp:LinkButton ID="btSort" runat="server" Text="P.ID" ForeColor="Yellow"></asp:LinkButton>
                    </th>
                    <th width="5%" nowrap>R.ID
                    </th>
                    <th width="9%" nowrap>Date Order
                    </th>
                    <th width="30%" nowrap>SupplerName
                    </th>
                    <th width="8%" nowrap>Date of Delivery
                    </th>
                    <th width="8%" nowrap>Receive Date
                    </th>
                    <th nowrap>Discount</th>
                    <th width="10%" nowrap>Amount
                    </th>
                    <th width="5%" nowrap>CP
                    </th>
                    <th width="10%">
                        <asp:LinkButton ID="btsortUser" runat="server" Text="Purchase Officer" ForeColor="Yellow"></asp:LinkButton>                        
                    </th>
                    <th width="5%" nowrap>Status
                    </th>
                    <th width="5%" nowrap>Invoice No.
                    </th>
                    <th nowrap>Lot Shipment
                    </th>
                    <th width="5%" nowrap>Update
                    </th>
                    <th width="5%" nowrap>Costing
                    </th>
                </tr>
                <asp:Repeater ID="repeaterList" runat="server">
                    <ItemTemplate>
                        <%#IIf(Eval("CancelPO") = True, "<tr style='text-decoration: line-through;color:red;'>", "<tr>")%>
                        <%--  <tr>--%>
                        <td nowrap>
                            <a href="PurchasingView.aspx?btMode=View&cFind=<%#Eval("PurchaseID") %>&RID=<%#Eval("RevisionID") %>">
                                <%=PurchaseLocal.DBConnection.poCompany%><%#Eval("PurchaseID") %></a>
                        </td>
                        <td nowrap style="text-align: center">R<%#Eval("RevisionID")%>
                        </td>
                        <td nowrap align="center">
                            <%#CDate(Eval("DateOrder")).ToString("dd MMM yyyy")%>
                        </td>
                        <td nowrap>
                            <a href="../Entry/SupplierView.asp?btMove=Find&amp;cFind= <%#Eval("SupplierID")%>">
                                <%#Eval("SupplierName")%>&nbsp; </a>
                        </td>
                        <td nowrap align="center">
                            <asp:Label ID='lblETD' Text='<%#Eval("ETD")%>' runat="server"></asp:Label>
                            &nbsp;
                        </td>
                        <td nowrap align="center">
                            <asp:Label ID='lblETA' Text='<%#Eval("DateArrive")%>' runat="server"></asp:Label>
                            &nbsp;
                        </td>
                        <td nowrap align="right">
                            <%#FormatNumber(Eval("Discount"), 2)%>
                        </td>
                        <td nowrap align="right">
                            <%#FormatNumber(Eval("GrandTotal"),2)%>
                        </td>
                        <td nowrap align="center">
                            <%#Eval("CP")%>&nbsp;
                        </td>
                        <td>
                            <%#Left(Eval("PurchaseOfficer"), InStr(Eval("PurchaseOfficer"), " "))%>
                        </td>
                        <td nowrap align="center">
                            <asp:Label ID='lblApprove' runat="server"></asp:Label>
                            <asp:HiddenField ID="hidApprove" runat="server" Value='<%#Eval("ApprovedStaus") %>' />
                            <asp:HiddenField ID="hidApproveByDivision" runat="server" Value='<%#Eval("ApprovedByDivision") %>' />
                        </td>
                        <td>
                            <%#Eval("INVNO")%>&nbsp;
                        </td>
                        <td>
                            <%#Eval("LotShipment") %>
                        </td>
                        <td nowrap style="text-align: center">
                            <asp:Label ID='lblStatus' runat="server"></asp:Label>
                            &nbsp;
                        <asp:HiddenField ID="hidUpdateStock" runat="server" Value='<%#Eval("UpdateStock")%>' />
                            <asp:HiddenField ID="hidCancelPO" runat="server" Value='<%#Eval("CancelPO")%>' />
                        </td>
                        <td style="padding-bottom: 0px; padding-top: 0px; text-align: center">
                            <asp:Button ID="btUpdate" runat="server" Text="Update" Style="cursor: hand; font-family: sans-serif; font-size: 7pt; height: 18px; width: 45px;" />
                            <asp:HiddenField ID="hidUpdateCosting" runat="server" Value='<%#Eval("UpdateCosting")%>' />
                        </td>
                        </tr>
                    </ItemTemplate>
                    <AlternatingItemTemplate>
                        <%#IIf(Eval("CancelPO") = True, "<tr style='text-decoration: line-through;background-color: #D8D8D8;color:red;'>", "<tr style='background-color: #D8D8D8'>")%>
                        <%--  <tr style='background-color: #D8D8D8'>--%>
                        <td nowrap>
                            <a href="PurchasingView.aspx?btMode=View&cFind=<%#Eval("PurchaseID") %>&RID=<%#Eval("RevisionID") %>">
                                <%=PurchaseLocal.DBConnection.poCompany%><%#Eval("PurchaseID") %></a>
                        </td>
                        <td nowrap style="text-align: center">R<%#Eval("RevisionID")%>
                        </td>
                        <td nowrap align="center">
                            <%#CDate(Eval("DateOrder")).ToString("dd MMM yyyy")%>
                        </td>
                        <td nowrap>
                            <a href="../Entry/SupplierView.asp?btMove=Find&amp;cFind= <%#Eval("SupplierID")%>">
                                <%#Eval("SupplierName")%>&nbsp; </a>
                        </td>
                        <td nowrap align="center">
                            <asp:Label ID='lblETD' Text='<%#Eval("ETD")%>' runat="server"></asp:Label>
                            &nbsp;
                        </td>
                        <td nowrap align="center">
                            <asp:Label ID='lblETA' Text='<%#Eval("DateArrive")%>' runat="server"></asp:Label>
                            &nbsp;
                        </td>
                        <td nowrap align="right">
                            <%#FormatNumber(Eval("Discount"), 2)%>
                        </td>
                        <td nowrap align="right">
                            <%#FormatNumber(Eval("GrandTotal"), 2)%>
                        </td>
                        <td nowrap align="center">
                            <%#Eval("CP")%>&nbsp;
                        </td>
                        <td>
                            <%#Left(Eval("PurchaseOfficer"), InStr(Eval("PurchaseOfficer"), " "))%>
                        </td>
                        <td nowrap align="center">
                            <asp:Label ID='lblApprove' runat="server"></asp:Label>
                            <asp:HiddenField ID="hidApprove" runat="server" Value='<%#Eval("ApprovedStaus") %>' />
                            <asp:HiddenField ID="hidApproveByDivision" runat="server" Value='<%#Eval("ApprovedByDivision") %>' />
                        </td>
                        <td>
                            <%#Eval("INVNO")%>&nbsp;
                        </td>
                        <td>
                            <%#Eval("LotShipment") %>
                        </td>
                        <td nowrap align="center">
                            <asp:Label ID='lblStatus' runat="server"></asp:Label>
                            &nbsp;
                        <asp:HiddenField ID="hidUpdateStock" runat="server" Value='<%#Eval("UpdateStock")%>' />
                            <asp:HiddenField ID="hidCancelPO" runat="server" Value='<%#Eval("CancelPO")%>' />
                        </td>
                        <td style="padding-bottom: 0px; padding-top: 0px; text-align: center">
                            <asp:Button ID="btUpdate" runat="server" Text="Update" Style="cursor: hand; font-family: sans-serif; font-size: 7pt; height: 18px; width: 45px;" />
                            <asp:HiddenField ID="hidUpdateCosting" runat="server" Value='<%#Eval("UpdateCosting")%>' />
                        </td>
                        </tr>
                    </AlternatingItemTemplate>
                </asp:Repeater>
            </table>
            <asp:HiddenField ID="hidSortBy" runat="server" Value="" />
        </div>
    </form>
</body>
</html>
