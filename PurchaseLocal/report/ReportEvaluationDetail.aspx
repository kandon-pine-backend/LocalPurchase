<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ReportEvaluationDetail.aspx.vb"
    Inherits="PurchaseLocal.ReportEvaluationDetail" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Evaluation Supplier Detail</title>
    <style>
        <!
        -- INPUT
        {
            font-family: MS Sans Serif;
            font-size: 8pt;
            cursor: hand;
        }
        TABLE
        {
            font-family: MS Sans Serif;
            font-size: 8pt;
        }
        BODY
        {
            font-family: MS Sans Serif;
            font-size: 8pt;
        }
        A
        {
            text-decoration: none;
        }
        A:hover
        {
            text-decoration: Underline;
        }
        .BG0
        {
            background-color: #EFF8F8;
        }
        .BG1
        {
            background-color: #F1F7F0;
        }
        .BGH
        {
            background-color: #C0DBBB;
        }
        -- ></style>
</head>
<basefont face="MS Sans Serif, Helvetica, sans-serif">
<body topmargin="0" leftmargin="0" background="../images/Back2.jpg">
    <form id="form1" runat="server">
    <table border="0" width="100%" cellspacing="0" cellpadding="1">
        <tr bgcolor="#800000">
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Evaluation Supplier Detail</strong></big></big></em></font>&nbsp;
            </td>
            <td align="right">
                &nbsp;
            </td>
        </tr>
        <tr bgcolor="#808000">
            <td align="left">
                <font color="#00FFFF">&nbsp;Mode :
                    <asp:Label ID="lblMode" runat="server"></asp:Label>
                </font>
            </td>
            <td align="right">
            </td>
        </tr>
    </table>
    <div style="margin-top: 20px">
        <font size="2"><b>
            <%If InStr(Session("Division"), "IT") Or InStr(Session("Division"), "MM") Or Session("UserName") = "Patthawadee Suanyim" Then%>
            |<a href="../PurchasingPending.aspx"> Pending </a>
            <%End If%>
            | <a href="../PurchasingList.aspx">List </a>| <a href="../../Entry/PurchasingListDetail.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">
                Detail</a> | <a href="../../Entry/PurchaseArrival.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">
                    Arrival</a> | <a href="../../Entry/PurchaseSchedule.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">
                        Carlendar</a> | <a href="../../Entry/PurchasingDueList.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">
                            Payment</a> | <a href="PurchaseAssessment.aspx">Assessment </a>|
            <a href="../../Entry/PurchasingCompare.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">
                Compare</a> |<a href="StaticPurchaseOrder.aspx"> Statistic </a>| Evaluation
            Supplier | <a href="ReportProblemOrderLate.aspx">Problem Order KPI </a>|</b></font>
        <hr />
        <h4>
            <asp:Label ID="lblSupplierID" runat="server"></asp:Label>
            -
            <asp:Label ID="lblSupplierName" runat="server"></asp:Label></h4>
        <asp:Repeater ID="repDetail" runat="server">
            <HeaderTemplate>
                <table border="1" style="color: rgb(0,0,128)" width="100%" bordercolorlight="Olive"
                    bordercolordark="Maroon" cellpadding="1" cellspacing="1">
                    <tr style="background-color: rgb(0,128,128); color: rgb(255,255,0)">
                        <th>
                            P/O No.
                        </th>
                        <th>
                            R.ID
                        </th>
                        <th>
                            Date Order
                        </th>
                        <th>
                            Supplier เลื่อนส่งสินค้า
                        </th>
                        <th>
                            ของส่งมาผิด Spec
                        </th>
                        <th>
                            สินค้าที่ส่งมาเสียหายไม่สามารถรับได้
                        </th>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td nowrap>
                        <a href="../PurchasingView.aspx?btMode=View&cFind=<%#Eval("PurchaseID") %>&RID=<%#Eval("RevisionID") %>">
                            <%=PurchaseLocal.DBConnection.poCompany%><%#Eval("PurchaseID") %></a>
                    </td>
                    <td nowrap style="text-align: center">
                        R<%#Eval("RevisionID")%>
                        <asp:HiddenField ID="CauseID" runat="server" Value='<%#Eval("CauseID") %>' />
                    </td>
                    <td nowrap align="center">
                        <%#CDate(Eval("DateOrder")).ToString("dd MMM yyyy")%>
                    </td>
                    <td nowrap align="center">
                        <asp:Label ID="Late" runat="server"></asp:Label>
                    </td>
                    <td nowrap align="center">
                        <asp:Label ID="Problem" runat="server"></asp:Label>
                    </td>
                    <td nowrap align="center">
                        <asp:Label ID="Damage" runat="server"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                <tr>
                    <td colspan='3' align="right">
                        <strong>Counter :</strong>
                    </td>
                    <td nowrap align="center">
                        <asp:Label ID="Late" runat="server"></asp:Label>
                    </td>
                    <td nowrap align="center">
                        <asp:Label ID="Problem" runat="server"></asp:Label>
                    </td>
                    <td nowrap align="center">
                        <asp:Label ID="Damage" runat="server"></asp:Label>
                    </td>
                </tr>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>
    <asp:HiddenField ID="SupplierID" runat="server" />
    <asp:HiddenField ID="Quater" runat="server" />
    </form>
</body>
</html>
