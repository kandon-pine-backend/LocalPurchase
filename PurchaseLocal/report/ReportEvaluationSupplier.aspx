<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ReportEvaluationSupplier.aspx.vb"
    Inherits="PurchaseLocal.ReportEvaluationSupplier" %>

<%@ Import Namespace="System.Data" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Evaluation Supplier</title>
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

        .BG0 {
            background-color: #EFF8F8;
        }

        .BG1 {
            background-color: #F1F7F0;
        }

        .BGH {
            background-color: #C0DBBB;
        }

        -- >
    </style>
</head>
<basefont face="Tahoma, Helvetica, sans-serif">
<body topmargin="0" leftmargin="0" background="../images/Back2.jpg">
    <form id="form1" runat="server">
        <table border="0" width="100%" cellspacing="0" cellpadding="1">
            <tr bgcolor="#800000">
                <td>
                    <font color="#FFFF00"><em><big><big><strong>&nbsp;Evaluation Supplier&nbsp;</strong></big></big></em></font>
                </td>
                <td align="right">
                    <asp:Button ID="Prev" runat="server" Text="<-Prev" Style='cursor: hand; font-family: Tahoma; font-size: 9pt' />
                    <asp:Button ID="btNext" runat="server" Text="Next->" Style='cursor: hand; font-family:  Tahoma; font-size: 9pt' />
                </td>
            </tr>
            <tr bgcolor="#808000">
                <td align="left">
                    <font color="#00FFFF">&nbsp;Mode :
                    <asp:Label ID="lblMode" runat="server"></asp:Label>
                    </font>
                </td>
                <td align="right" valign="middle">
                    <font color="#00FFFF">
                        <asp:Label ID="lblQuanter" runat="server">Quater Conditional :</asp:Label>
                        &nbsp; </font>
                    <asp:DropDownList ID="ddlQuater" runat="server" AutoPostBack="True">
                        <asp:ListItem Value="0">ALL</asp:ListItem>
                        <asp:ListItem Value="1">Quater 1</asp:ListItem>
                        <asp:ListItem Value="2">Quater 2</asp:ListItem>
                        <asp:ListItem Value="3">Quater 3</asp:ListItem>
                        <asp:ListItem Value="4">Quater 4</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
        </table>
        <div style="margin-top: 20px">
            <font size="2"><b>
                <%If InStr(Session("Division"), "IT") Or InStr(Session("Division"), "MM") Or Session("UserName") = "Patthawadee Suanyim" Then%>
            |<a href="../PurchasingPending.aspx"> Pending </a>
                <%End If%>
            | <a href="../PurchasingList.aspx">List </a>| <a href="../../Entry/PurchasingListDetail.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">Detail</a> | <a href="../../Entry/PurchaseArrival.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">Arrival</a> | <a href="../../Entry/PurchaseSchedule.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">Carlendar</a> | <a href="../../Entry/PurchasingDueList.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">Payment</a> | <a href="PurchaseAssessment.aspx">Assessment </a>|
            <a href="../../Entry/PurchasingCompare.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">Compare</a> |<a href="StaticPurchaseOrder.aspx"> Statistic </a>| Evaluation
            Supplier | <a href="ReportProblemOrderLate.aspx">Problem Order KPI </a>|</b></font>
            <hr />
            <table border="1" style="color: rgb(0,0,128)" width="100%" bordercolorlight="#E5E5E5"
                bordercolordark="#B0D8FF" cellpadding="1" cellspacing="0">
                <caption style="text-align: center; font-size: larger; color: Blue" nowrap>
                    <strong>Evaluation Supplier&nbsp; </strong>
                </caption>
                <tr style="background-color: rgb(0,128,128); color: rgb(255,255,0)">
                    <th style="text-align: center; width: 10%" rowspan='2'>Supplier Name
                    </th>
                    <%  
                        Dim quater As Integer
                        Dim iCondition As Integer
                        Select Case ddlQuater.SelectedValue
                            Case 0
                                iCondition = 1
                                quater = 4
                            Case 1
                                iCondition = 1
                                quater = 1
                            Case 2
                                iCondition = 2
                                quater = 2
                            Case 3
                                iCondition = 3
                                quater = 3
                            Case 4
                                iCondition = 4
                                quater = 4
                        End Select

                        'If dtDetial.Rows.Count > 0 Then
                        '    quater = dtDetial.Compute("Max(Quarter)", String.Empty)
                        'End If
                        For i As Integer = iCondition To quater%>
                    <th style="text-align: center; width: 10%" colspan='8'>Quater
                    <%=i %>
                    </th>
                    <%Next%>
                </tr>
                <tr style="background-color: rgb(0,128,128); color: rgb(255,255,0)">
                    <%For i As Integer = iCondition To quater%>
                    <th style="text-align: center;">ส่งสินค้าทั้งหมด
                    </th>
                    <th style="text-align: center;">ส่งสินค้าล่าช้า
                    </th>
                    <th style="text-align: center;">คุณภาพสินค้า
                    </th>
                    <th style="text-align: center;">สินค้าเสียหาย
                    </th>
                    <th style="text-align: center;">ระยะเวลาการส่งมอบ<br />
                        คะแนนเต็ม 30 คะแนน
                    </th>
                    <th style="text-align: center;">คุณภาพสินค้า<br />
                        คะแนนเต็ม 40 คะแนน
                    </th>
                    <th style="text-align: center;">จำนวนสินค้าเสียหาย<br />
                        คะแนนเต็ม 30 คะแนน
                    </th>
                    <th style="text-align: center;">คะแนนรวม
                    <br />
                        (100)
                    </th>
                    <%Next%>
                </tr>
                <%  Dim drSupplier As New DataTable()
                    drSupplier = PurchaseLocal.Utility.SelectDistinct(dtDetial, "SupplierID")
                    'Dim drRowSupplier As DataRow()
                    'If ddlQuater.SelectedValue <> 0 Then
                    '    drRowSupplier = drSupplier.Select("Quarter = " & iCondition, String.Empty)
                    'Else
                    '    drRowSupplier = drSupplier.Select()
                    'End If
                %>
                <%  Dim count As Integer = 1
                    Dim styleRow As String
                    For Each row As DataRow In drSupplier.Rows
                        If count Mod 2 = 0 Then styleRow = "#F1F7F0" Else styleRow = "#EFF8F8"
                        If ddlQuater.SelectedValue <> 0 Then
                            If dtDetial.Rows.Count > 0 AndAlso dtDetial.Compute("Count(SupplierID)", "SupplierID = '" & row("SupplierID") & "' AND Quarter =" & iCondition) > 0 Then

                %>
                <tr style="background-color: <%=styleRow%>;">
                    <td>
                        <a href="../../Entry/SupplierView.asp?btMove=Find&cFind=<%=row("SupplierID").ToString %>">
                            <%=row("SupplierName").ToString%></a>
                    </td>
                    <%  For i As Integer = iCondition To quater
                            Dim _CountRound As Integer = 0
                            Dim _CountLate As Integer = 0
                            Dim _CountQuantity As Integer = 0
                            Dim _CountDamange As Integer = 0
                            If dtDetial.Rows.Count > 0 Then
                                _CountRound = dtDetial.Compute("Count(SupplierID)", "SupplierID = '" & row("SupplierID") & "' AND Quarter =" & i)
                                _CountLate = dtDetial.Compute("Count(CountCause)", "SupplierID = '" & row("SupplierID") & "' AND Quarter =" & i & " AND CauseID = 12")
                                _CountQuantity = dtDetial.Compute("Count(CountCause)", "SupplierID = '" & row("SupplierID") & "' AND Quarter =" & i & " AND CauseID = 14")
                                _CountDamange = dtDetial.Compute("Count(CountCause)", "SupplierID = '" & row("SupplierID") & "' AND Quarter =" & i & " AND CauseID = 20")
                            End If
                    %>
                    <th nowrap style="text-align: center;">
                        <%If _CountRound > 0 Then%>
                        <%=_CountRound%>
                        <%Else%>
                    &nbsp;
                    <%End If%>
                    </th>
                    <th nowrap style="text-align: center; color: red">
                        <%If _CountLate > 0 Then%>
                        <%=_CountLate%>
                        <%Else%>
                    &nbsp;
                    <%End If%>
                    </th>
                    <th nowrap style="text-align: center; color: red">
                        <%If _CountQuantity > 0 Then%>
                        <%=_CountQuantity%>
                        <%Else%>
                    &nbsp;
                    <%End If%>
                    </th>
                    <th nowrap style="text-align: center; color: red">
                        <%If _CountDamange > 0 Then%>
                        <%=_CountDamange%>
                        <%Else%>
                    &nbsp;
                    <%End If%>
                    </th>
                    <%  'For Each rows As DataRow In dtHeader.Rows
                        Dim sumScorce As Double = 0.0
                        For j As Integer = 1 To 4  'dtHeader.Rows.Count - 1
                            Dim CauseID As Integer
                            Dim scorce As Integer
                            Select Case j
                                Case 1
                                    CauseID = 12
                                    scorce = 30
                                Case 2
                                    CauseID = 14
                                    scorce = 40
                                Case 3
                                    CauseID = 20
                                    scorce = 30
                            End Select
                    %>
                    <th nowrap style="text-align: center;">
                        <%If _CountRound > 0 Then%>
                        <%If j < 4 Then%>
                        <%  Dim obj As Object
                            obj = dtDetial.Compute("SUM(CountCause)", "SupplierID = '" & row("SupplierID") & "' AND Quarter =" & i & " AND CauseID = " & CauseID)%>
                        <%If obj IsNot DBNull.Value Then%>
                        <%  Dim countDelivery As Double = dtDetial.Compute("Count(DateOrder)", "SupplierID = '" & row("SupplierID") & "' AND Quarter =" & i)
                            Dim result As Double = (CDbl(obj) / countDelivery) * 100
                            Dim writeSroce As Double
                            Select Case j
                                Case 1
                                    Select Case result
                                        Case 1 To 10
                                            writeSroce = (scorce - 1)
                                        Case 11 To 20
                                            writeSroce = (scorce - 4)
                                        Case 21 To 30
                                            writeSroce = (scorce - 8)
                                        Case 31 To 40
                                            writeSroce = (scorce - 12)
                                        Case 41 To 50
                                            writeSroce = (scorce - 16)
                                        Case 51 To 60
                                            writeSroce = (scorce - 20)
                                        Case 61 To 70
                                            writeSroce = (scorce - 24)
                                        Case 71 To 80
                                            writeSroce = (scorce - 26)
                                        Case 81 To 90
                                            writeSroce = (scorce - 28)
                                        Case 91 To 100
                                            writeSroce = (scorce - 30)
                                    End Select
                                Case 2
                                    Select Case result
                                        Case 1 To 20
                                            writeSroce = (scorce - 5)
                                        Case 21 To 79
                                            writeSroce = (scorce - 10)
                                        Case 80 To 100
                                            writeSroce = (scorce - 15)
                                    End Select
                                Case 3
                                    Select Case result
                                        Case 1 To 30
                                            writeSroce = (scorce - 10)
                                        Case 31 To 60
                                            writeSroce = (scorce - 10)
                                        Case 61 To 100
                                            writeSroce = (scorce - 10)
                                    End Select
                            End Select
                            sumScorce += writeSroce
                        %>
                        <font color="red">
                            <%=writeSroce%></font>
                        <%Else%>
                        <%sumScorce += scorce%>
                        <%=scorce%>
                        <%End If%>
                        <%Else%>
                        <%  Dim styleColor As String = "Green"
                            If sumScorce < 100 Then
                                styleColor = "RED"
                            End If%>
                        <a href="ReportEvaluationDetail.aspx?SupplierId=<%=row("SupplierID").ToString%>&Quater=<%=i %>&Year=<%=Session("Year") %>"
                            style="color: <%=styleColor%>">
                            <%=sumScorce%></a> </font>
                    <%End If%>
                        <%Else%>
                    &nbsp;
                    <%End If%>
                    </th>
                    <%Next%>
                    <%Next%>
                </tr>
                <%End If%>
                <%  Else

                %>
                <tr style="background-color: <%=styleRow%>;">
                    <td>
                        <a href="../../Entry/SupplierView.asp?btMove=Find&cFind=<%=row("SupplierID").ToString %>">
                            <%=row("SupplierName").ToString%></a>
                    </td>
                    <%  For i As Integer = iCondition To quater
                            Dim _CountRound As Integer = 0
                            Dim _CountLate As Integer = 0
                            Dim _CountQuantity As Integer = 0
                            Dim _CountDamange As Integer = 0
                            If dtDetial.Rows.Count > 0 Then
                                _CountRound = dtDetial.Compute("Count(SupplierID)", "SupplierID = '" & row("SupplierID") & "' AND Quarter =" & i)
                                _CountLate = dtDetial.Compute("Count(CountCause)", "SupplierID = '" & row("SupplierID") & "' AND Quarter =" & i & " AND CauseID = 12")
                                _CountQuantity = dtDetial.Compute("Count(CountCause)", "SupplierID = '" & row("SupplierID") & "' AND Quarter =" & i & " AND CauseID = 14")
                                _CountDamange = dtDetial.Compute("Count(CountCause)", "SupplierID = '" & row("SupplierID") & "' AND Quarter =" & i & " AND CauseID = 20")
                            End If
                    %>
                    <th nowrap style="text-align: center;">
                        <%If _CountRound > 0 Then%>
                        <%=_CountRound%>
                        <%Else%>
                    &nbsp;
                    <%End If%>
                    </th>
                    <th nowrap style="text-align: center; color: red">
                        <%If _CountLate > 0 Then%>
                        <%=_CountLate%>
                        <%Else%>
                    &nbsp;
                    <%End If%>
                    </th>
                    <th nowrap style="text-align: center; color: red">
                        <%If _CountQuantity > 0 Then%>
                        <%=_CountQuantity%>
                        <%Else%>
                    &nbsp;
                    <%End If%>
                    </th>
                    <th nowrap style="text-align: center; color: red">
                        <%If _CountDamange > 0 Then%>
                        <%=_CountDamange%>
                        <%Else%>
                    &nbsp;
                    <%End If%>
                    </th>
                    <%  'For Each rows As DataRow In dtHeader.Rows
                        Dim sumScorce As Double = 0.0
                        For j As Integer = 1 To 4  'dtHeader.Rows.Count - 1
                            Dim CauseID As Integer
                            Dim scorce As Integer
                            Select Case j
                                Case 1
                                    CauseID = 12
                                    scorce = 30
                                Case 2
                                    CauseID = 14
                                    scorce = 40
                                Case 3
                                    CauseID = 20
                                    scorce = 30
                            End Select
                    %>
                    <th nowrap style="text-align: center;">
                        <%If _CountRound > 0 Then%>
                        <%If j < 4 Then%>
                        <%  Dim obj As Object
                            obj = dtDetial.Compute("SUM(CountCause)", "SupplierID = '" & row("SupplierID") & "' AND Quarter =" & i & " AND CauseID = " & CauseID)%>
                        <%If obj IsNot DBNull.Value Then%>
                        <%  Dim countDelivery As Double = dtDetial.Compute("Count(DateOrder)", "SupplierID = '" & row("SupplierID") & "' AND Quarter =" & i)
                            Dim result As Double = (CDbl(obj) / countDelivery) * 100
                            Dim writeSroce As Double
                            Select Case j
                                Case 1
                                    Select Case result
                                        Case 1 To 10
                                            writeSroce = (scorce - 1)
                                        Case 11 To 20
                                            writeSroce = (scorce - 4)
                                        Case 21 To 30
                                            writeSroce = (scorce - 8)
                                        Case 31 To 40
                                            writeSroce = (scorce - 12)
                                        Case 41 To 50
                                            writeSroce = (scorce - 16)
                                        Case 51 To 60
                                            writeSroce = (scorce - 20)
                                        Case 61 To 70
                                            writeSroce = (scorce - 24)
                                        Case 71 To 80
                                            writeSroce = (scorce - 26)
                                        Case 81 To 90
                                            writeSroce = (scorce - 28)
                                        Case 91 To 100
                                            writeSroce = (scorce - 30)
                                    End Select
                                Case 2
                                    Select Case result
                                        Case 1 To 20
                                            writeSroce = (scorce - 5)
                                        Case 21 To 79
                                            writeSroce = (scorce - 10)
                                        Case 80 To 100
                                            writeSroce = (scorce - 15)
                                    End Select
                                Case 3
                                    Select Case result
                                        Case 1 To 30
                                            writeSroce = (scorce - 10)
                                        Case 31 To 60
                                            writeSroce = (scorce - 10)
                                        Case 61 To 100
                                            writeSroce = (scorce - 10)
                                    End Select
                            End Select
                            sumScorce += writeSroce
                        %>
                        <font color="red">
                            <%=writeSroce%></font>
                        <%Else%>
                        <%sumScorce += scorce%>
                        <%=scorce%>
                        <%End If%>
                        <%Else%>
                        <%  Dim styleColor As String = "Green"
                            If sumScorce < 100 Then
                                styleColor = "RED"
                            End If%>
                        <a href="ReportEvaluationDetail.aspx?SupplierId=<%=row("SupplierID").ToString%>&Quater=<%=i %>&Year=<%=Session("Year") %>"
                            style="color: <%=styleColor%>">
                            <%=sumScorce%></a> </font>
                    <%End If%>
                        <%Else%>
                    &nbsp;
                    <%End If%>
                    </th>
                    <%Next%>
                    <%Next%>
                </tr>
                <%  End If
                        count += 1
                    Next%>
            </table>
        </div>
    </form>
</body>
</html>
