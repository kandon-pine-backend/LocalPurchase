<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ReportProblemOrderLate.aspx.vb"
    Inherits="PurchaseLocal.ReportProblemOrderLate" %>

<%@ Import Namespace="System.Data" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Report Problem Order Late</title>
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
<body topmargin="0" leftmargin="0" background="../images/Back2.jpg">
    <form id="form1" runat="server">
    <table border="0" width="100%" cellspacing="0" cellpadding="1">
        <tr bgcolor="#800000">
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Report Problem Order Late&nbsp;</strong></big></big></em></font>
            </td>
            <td align="right">
                <asp:Button ID="Prev" runat="server" Text="<-Prev" Style='cursor: hand; font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small' />
                <asp:Button ID="btNext" runat="server" Text="Next->" Style='cursor: hand; font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small' />
                <font color="#FFFF00">&nbsp;</font>
            </td>
        </tr>
        <tr bgcolor="#808000">
            <td align="left">
                <font color="#00FFFF">&nbsp;Mode :
                    <asp:Label ID="lblMode" runat="server"></asp:Label>
                </font>
            </td>
            <td align="right">
                &nbsp;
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
                            Payment</a> | <a href="PurchaseAssessment.aspx">Assessment </a> | <a href="../../Entry/PurchasingCompare.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">
                                Compare</a> | <a href="StaticPurchaseOrder.aspx">Statistic</a>
            | <a href="ReportEvaluationSupplier.aspx">Evaluation Supplier</a> | Problem Order KPI |</b></font>
        <hr />
        <table border="1" style="color: rgb(0,0,128); margin-top: 20px; font-size: small;"
            width="100%" bordercolorlight="#E5E5E5" bordercolordark="#B0D8FF" cellpadding="1"
            cellspacing="0">
            <caption style="text-align: left; font-size: larger; color: Blue">
                <strong>ปัญหาที่ไม่สามารถสั่งซื้อได้ตาม KPI </strong>
            </caption>
            <tr style="background-color: rgb(0,128,128); color: rgb(255,255,0)">
                <th nowrap style="text-align: center">
                    Detail
                </th>
                <%For i As Integer = 1 To 12%>
                <th nowrap style="text-align: center">
                    <%=MonthName(i) %>
                </th>
                <%Next%>
                <th nowrap style="text-align: center">
                    Total
                </th>
            </tr>
            <%  Dim count As Integer = 0
                Dim styleRow As String = String.Empty
                Dim SumuryAll As Object = _dtCountLate.Compute("SUM(CountCauseID)", String.Empty)
                For Each row As DataRow In _dtDetail.Rows
                    count += 1
                    If count Mod 2 = 0 Then styleRow = "#F1F7F0" Else styleRow = "#EFF8F8"
            %>
            <tr style="background-color: <%=styleRow%>;">
                <td align="left" nowrap>
                    <%=row("CauseName").ToString()%>
                </td>
                <%For j As Integer = 1 To 12%>
                <td align="right" nowrap>
                    <%  
                        Dim drRow() As DataRow = _dtCountLate.Select("CauseID = " & row("CauseID") & " AND PRMonth = " & j, String.Empty)
                        If drRow.Length > 0 Then
                            For Each rows As DataRow In drRow%>
                    <%=rows("CountCauseID").ToString  %>
                    <%Next%>
                    <%  Else
                            Response.Write("&nbsp;")
                        End If%>
                </td>
                <%Next%>
                <td align="right" nowrap>
                    <%  Dim SumValue As Object = _dtCountLate.Compute("SUM(CountCauseID)", "CauseID = " & row("CauseID"))
                        If SumValue IsNot DBNull.Value And SumuryAll IsNot DBNull.Value Then
                            Dim percent As Double = CDbl(SumValue) / CDbl(SumuryAll) * 100
                            Response.Write(SumValue.ToString & " [" & FormatNumber(percent, 2) & "%]")
                        Else
                            Response.Write("&nbsp;")
                        End If
                    %>
                </td>
            </tr>
            <%Next%>
            <tr style="background-color: <%=styleRow%>;">
                <td align="right" nowrap>
                    <strong>Total : </strong>
                </td>
                <%For i As Integer = 1 To 12%>
                <td align="right" nowrap>
                    <% 
                        Dim SumValue As Object = _dtCountLate.Compute("SUM(CountCauseID)", "PRMonth = " & i)
                        If SumValue IsNot DBNull.Value Then
                            Response.Write(SumValue.ToString)
                        Else
                            Response.Write("&nbsp;")
                        End If%>
                </td>
                <%Next%>
                <td align="right" nowrap>
                    <% 
                        If SumuryAll IsNot DBNull.Value Then
                            Response.Write(SumuryAll.ToString & " [" & FormatNumber(100, 2) & "%]")
                        Else
                            Response.Write("&nbsp;")
                        End If
                    %>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
