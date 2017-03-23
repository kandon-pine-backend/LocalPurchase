<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StaticPurchaseOrder.aspx.vb"
    Inherits="PurchaseLocal.StaticPurchaseOrder" %>

<%@ Import Namespace="System.Data" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Statistic PurchaseOrder</title>

    <script src="../script/script.js" type="text/javascript"></script>

    <script src="../script/popup-windows.js" type="text/javascript"></script>

    <link href="../css/popup.css" rel="stylesheet" type="text/css" />
    <style>
       
        BODY
        {
            font-family: Tahoma;
            font-size: 9pt;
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
        </style>
</head>
<basefont face="MS Sans Serif, Helvetica, sans-serif">
<body topmargin="0" leftmargin="0" background="../images/Back2.jpg">
    <form id="form1" runat="server">
    <table border="0" width="100%" cellspacing="0" cellpadding="1">
        <tr bgcolor="#800000">
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Statistic PurchaseOrder&nbsp;</strong></big></big></em></font>
            </td>
            <td align="right">
                <asp:Button ID="Prev" runat="server" Text="<-Prev" Style='cursor: hand; font-family:  Tahoma;
                    font-size: 9pt' />
                <asp:Button ID="btNext" runat="server" Text="Next->" Style='cursor: hand; font-family:  Tahoma;
                    font-size: 9pt' />
                <font color="#FFFF00">Search Supplier Name : </font>
                <asp:TextBox ID="txtSupplier" runat="server"></asp:TextBox>
                <asp:Button ID="btFind" runat="server" Text=" Find " Style="font-family:  Tahoma;
                    font-size: 9pt" />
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
                Compare</a> | Statistic | <a href="ReportEvaluationSupplier.aspx">Evaluation Supplier</a>
            | <a href="ReportProblemOrderLate.aspx">Problem Order KPI </a>|</b></font>
        <hr />
        <table border="1" style="color: rgb(0,0,128)" width="100%" bordercolorlight="#E5E5E5"
            bordercolordark="#B0D8FF" cellpadding="1" cellspacing="0">
            <caption style="text-align: center; font-size: larger; color: Blue" nowrap>
                <strong>เพิ่มความสามารถในการควบคุมการจัดซื้ออะไหล่ภายใน 3 วัน นับจากวันที่ได้รับใบขอซื้อ
                    Q1,Q2,Q3,Q4 >= 90% </strong>
            </caption>
            <tr style="background-color: rgb(0,128,128); color: rgb(255,255,0)">
                <th nowrap style="text-align: center; width: 40%">
                    Month
                </th>
                <%  Dim styleRow As String = String.Empty
                    Dim dtHeader As New DataTable
                    Dim countMount As Integer = 0
                    dtHeader = PurchaseLocal.Utility.SelectDistinct(dt, "Month")
                    If dtHeader.Rows.Count > 0 Then countMount = Month(dtHeader.Compute("Max(PRDate)", String.Empty))
                    Dim dtKPI As DataTable = dt 
                    dt = PurchaseLocal.Utility.SelectDistinct(dt, "PRNO")
                    'For Each rowHeader As DataRow In dtHeader.Rows
                    For i As Integer = 1 To 12
                %>
                <th style="width: 5%">
                    <%'= MonthName(rowHeader("Month"))%>
                    <%=MonthName(i)%>
                </th>
                <%  Next
                %>
            </tr>
            <%  
                For i As Integer = 0 To _count - 1
                    If i Mod 2 = 0 Then styleRow = "#F1F7F0" Else styleRow = "#EFF8F8"
            %>
            <tr style="cursor: pointer; background-color: <%=styleRow%>;">
                <td>
                    <%=arraylist(i) %>
                </td>
                <%  'For Each rowDeatil As DataRow In dtHeader.Rows
                    For j As Integer = 1 To 12
                %>
                <%If i = 0 Then%>
                <td style="text-align: right">
                    <a href='#' onclick="popup_request(<%=j %>,<%=Session("Year") %>,3,'All')">
                        <%dim drc as datarow() = dtKPI.select("Month=" & j & " AND KPIDays = 3 ","PRNO")
                    dim c as integer = 0
                    dim pr as string = ""
                    for each d as datarow in drc
                        if pr <> d("PRNO").tostring then
                         pr = d("PRNO").tostring
                        c += 1
                        end if 
                    next
                    Response.write(c)
                        %>
                </td>
                <%End If%>
                <%If i = 1 Then%>
                <td style="text-align: right">
                    <a href='#' onclick="popup_request(<%=j %>,<%=Session("Year") %>,3,'Cancel')">
                        <%dim drc as datarow() = dtKPI.select("Month=" & j & " AND KPIDays = 3 AND Status = 3 ","PRNO")
                    dim c as integer = 0
                    dim pr as string = ""
                    for each d as datarow in drc
                        if pr <> d("PRNO").tostring then
                         pr = d("PRNO").tostring
                        c += 1
                        end if 
                    next
                    Response.write(c)
                        %>
                    </a>
                </td>
                <%  End If%>
                <%If i = 2 Then%>
                <td style="text-align: right">
                    <a href='#' onclick="popup_request(<%=j %>,<%=Session("Year") %>,3,'NotCancel')">
                        <%dim drc as datarow() = dtKPI.select("Month=" & j & " AND KPIDays = 3  AND Status <> 3","PRNO")
                    dim c as integer = 0
                    dim pr as string = ""
                    for each d as datarow in drc
                        if pr <> d("PRNO").tostring then
                         pr = d("PRNO").tostring
                        c += 1
                        end if 
                    next
                    Response.write(c)
                        %>
                    </a>
                </td>
                <%  End If%>
                <%If i = 3 Then%>
                <td style="text-align: right">
                    <a href='#' onclick="popup_request(<%=j %>,<%=Session("Year") %>,3,'KPIOK')">
                        <%dim drc as datarow() = dtKPI.select("Month=" & j & " AND KPIDays = 3  AND Status <> 3 AND SpecialSpec  = 0 AND  TotalPR <= 3 ","PRNO")
                    dim c as integer = 0
                    dim pr as string = ""
                    for each d as datarow in drc
                        if pr <> d("PRNO").tostring then
                         pr = d("PRNO").tostring
                        c += 1
                        end if 
                    next
                    Response.write(c)
                        %>
                    </a>
                </td>
                <%  End If%>
                <%If i = 4 Then%>
                <td style="text-align: right">
                    <a href='#' onclick="popup_request(<%=j %>,<%=Session("Year") %>,3,'Confirm')">
                        <%dim drc as datarow() = dtKPI.select("Month=" & j & " AND KPIDays = 3  AND Status <> 3 AND SpecialSpec  = 1 ","PRNO")
                    dim c as integer = 0
                    dim pr as string = ""
                    for each d as datarow in drc
                        if pr <> d("PRNO").tostring then
                         pr = d("PRNO").tostring
                        c += 1
                        end if 
                    next
                    Response.write(c)
                        %>
                    </a>
                </td>
                <%  End If%>
                <%If i = 5 Then%>
                <td style="text-align: right">
                    <a href='#' onclick="popup_request(<%=j %>,<%=Session("Year") %>,3,'NotKPI')">
                        <%dim drc as datarow() = dtKPI.select("Month=" & j & " AND KPIDays = 3  AND ((Status <> 3   AND TotalPR > 3 AND SpecialSpec  = 0) OR (SpecialSpec  = 1 AND Confirm > 0 AND Status <> 3 )) ","PRNO")
                    dim c as integer = 0
                    dim pr as string = ""
                    for each d as datarow in drc
                        if pr <> d("PRNO").tostring then
                         pr = d("PRNO").tostring
                        c += 1
                        end if 
                    next
                    Response.write(c)
                        %>
                    </a>
                </td>
                <%  End If%>
                <%If i = 6 Then%>
                <td style="text-align: right">
                    <a href='#' onclick="popup_request(<%=j %>,<%=Session("Year") %>,3,'Ship')">
                        <%dim drc as datarow() = dtKPI.select("SpecialSpec  = 1 AND Status <> 3 AND KPIDays = 3 AND Delivery > " & j & " AND Month = " & j,"PRNO")
                    dim c as integer = 0
                    dim pr as string = ""
                    for each d as datarow in drc
                        if pr <> d("PRNO").tostring then
                         pr = d("PRNO").tostring
                        c += 1
                        end if 
                    next
                    Response.write(c)
                        %>
                    </a>
                </td>
                <%  End If%>
                <%Next%>
            </tr>
            <%Next%>
            <tr style="background-color: <%=styleRow%>;">
                <td style="text-align: right">
                    <strong>Quater :</strong>
                </td>
                <%  Dim cQuater As Integer = 1
                    For f As Integer = 1 To 4
                        Dim quater As Double = 0.0
                        Dim division As Double = 0.0
                        For s As Integer = cQuater To (f * 3)
                            division += (dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 3 ") - dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 3 AND Status = 3 ") - dt.Compute("Count(PRNO)", "SpecialSpec  = 1 AND Status <> 3 AND KPIDays = 3 AND Delivery > " & s & " AND Month = " & s))
                            quater += dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 3 AND SpecialSpec  = 0 AND Status <> 3 ") + dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 3 AND SpecialSpec  = 1 AND Status <> 3") - _
                                             (dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 3 AND TotalPR > KPIDays AND Status <> 3 AND SpecialSpec  = 0") + _
                                              +dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 3 AND SpecialSpec  = 1 AND Confirm > 0 AND Status <> 3")) - dt.Compute("Count(PRNO)", "SpecialSpec  = 1 AND Status <> 3 AND KPIDays = 3 AND Delivery > " & s & " AND Month = " & s)
                            cQuater += 1
                        Next
                        Dim result As Double = 0.0
                        If division > 0 Then
                            result = (quater / division) * 100
                        End If
                %>
                <td colspan='3' align="center">
                    <%=FormatNumber(result,2)%>
                    %
                </td>
                <%Next%>
            </tr>
        </table>
        <hr />
        <table border="1" style="color: rgb(0,0,128)" width="100%" bordercolorlight="#E5E5E5"
            bordercolordark="#B0D8FF" cellpadding="1" cellspacing="0">
            <caption style="text-align: center; font-size: larger; color: Blue" nowrap>
                <strong>เพิ่มความสามารถในการควบคุมการจัดซื้ออะไหล่ภายใน 7 วัน นับจากวันที่ได้รับใบขอซื้อ
                    Q1 >= 90% </strong>
            </caption>
            <tr style="background-color: rgb(0,128,128); color: rgb(255,255,0)">
                <th nowrap style="text-align: center; width: 40%">
                    Month
                </th>
                <%  dtHeader = New DataTable
                    dtHeader = PurchaseLocal.Utility.SelectDistinct(dt, "Month")
                    'dt = PurchaseLocal.Utility.SelectDistinct(dt,"PRNO")
                    'For Each rowHeader As DataRow In dtHeader.Rows
                    For i As Integer = 1 To 12
                %>
                <th style="width: 5%">
                    <%=MonthName(i)%>
                </th>
                <%  Next
                %>
            </tr>
            <%  For i As Integer = 0 To _count - 1
                    If i Mod 2 = 0 Then styleRow = "#F1F7F0" Else styleRow = "#EFF8F8"
            %>
            <tr style="cursor: pointer; background-color: <%=styleRow%>;">
                <td>
                    <%=arrayList7(i)%>
                </td>
                <%  'For Each rowDeatil As DataRow In dtHeader.Rows
                    For j As Integer = 1 To 12%>
                <%If i = 0 Then%>
                <td style="text-align: right">
                    <a href='#' onclick="popup_request(<%=j %>,<%=Session("Year") %>,7,'All')">
                        <%dim drc as datarow() = dtKPI.select("Month=" & j & " AND KPIDays = 7 ","PRNO")
                    dim c as integer = 0
                    dim pr as string = ""
                    for each d as datarow in drc
                        if pr <> d("PRNO").tostring then
                         pr = d("PRNO").tostring
                        c += 1
                        end if 
                    next
                    Response.write(c)
                        %>
                    </a>
                </td>
                <%End If%>
                <%If i = 1 Then%>
                <td style="text-align: right">
                    <a href='#' onclick="popup_request(<%=j %>,<%=Session("Year") %>,7,'Cancel')">
                        <%dim drc as datarow() = dtKPI.select("Month=" & j & " AND KPIDays = 7 AND Status = 3 ","PRNO")
                    dim c as integer = 0
                    dim pr as string = ""
                    for each d as datarow in drc
                        if pr <> d("PRNO").tostring then
                         pr = d("PRNO").tostring
                        c += 1
                        end if 
                    next
                    Response.write(c)
                        %>
                    </a>
                </td>
                <%  End If%>
                <%If i = 2 Then%>
                <td style="text-align: right">
                    <a href='#' onclick="popup_request(<%=j %>,<%=Session("Year") %>,7,'NotCancel')">
                        <%dim drc as datarow() = dtKPI.select("Month=" & j & " AND KPIDays = 7  AND Status <> 3","PRNO")
                    dim c as integer = 0
                    dim pr as string = ""
                    for each d as datarow in drc
                        if pr <> d("PRNO").tostring then
                         pr = d("PRNO").tostring
                        c += 1
                        end if 
                    next
                    Response.write(c)
                        %>
                    </a>
                </td>
                <%  End If%>
                <%If i = 3 Then%>
                <td style="text-align: right">
                    <a href='#' onclick="popup_request(<%=j %>,<%=Session("Year") %>,7,'KPIOK')">
                        <%dim drc as datarow() = dtKPI.select("Month=" & j & " AND KPIDays = 7  AND Status <> 3 AND SpecialSpec  = 0 AND  TotalPR <= 7 ","PRNO")
                    dim c as integer = 0
                    dim pr as string = ""
                    for each d as datarow in drc
                        if pr <> d("PRNO").tostring then
                         pr = d("PRNO").tostring
                        c += 1
                        end if 
                    next
                    Response.write(c)
                        %>
                    </a>
                </td>
                <%  End If%>
                <%If i = 4 Then%>
                <td style="text-align: right">
                    <a href='#' onclick="popup_request(<%=j %>,<%=Session("Year") %>,7,'Confirm')">
                        <%dim drc as datarow() = dtKPI.select("Month=" & j & " AND KPIDays = 7  AND Status <> 3 AND SpecialSpec  = 1 ","PRNO")
                    dim c as integer = 0
                    dim pr as string = ""
                    for each d as datarow in drc
                        if pr <> d("PRNO").tostring then
                         pr = d("PRNO").tostring
                        c += 1
                        end if 
                    next
                    Response.write(c)
                        %>
                    </a>
                </td>
                <%  End If%>
                <%If i = 5 Then%>
                <td style="text-align: right">
                    <a href='#' onclick="popup_request(<%=j %>,<%=Session("Year") %>,7,'NotKPI')">
                        <%dim drc as datarow() = dtKPI.select("Month=" & j & " AND KPIDays = 7  AND ((Status <> 3   AND TotalPR > 7 AND SpecialSpec  = 0) OR (SpecialSpec  = 1 AND Confirm > 0 AND Status <> 3 )) ","PRNO")
                    dim c as integer = 0
                    dim pr as string = ""
                    for each d as datarow in drc
                        if pr <> d("PRNO").tostring then
                         pr = d("PRNO").tostring
                        c += 1
                        end if 
                    next
                    Response.write(c)
                        %>
                    </a>
                </td>
                <%  End If%>
                <%If i = 6 Then%>
                <td style="text-align: right">
                    <a href='#' onclick="popup_request(<%=j %>,<%=Session("Year") %>,7,'Ship')">
                        <%dim drc as datarow() = dtKPI.select("SpecialSpec  = 1 AND Status <> 3 AND KPIDays = 7 AND Delivery > " & j & " AND Month = " & j,"PRNO")
                    dim c as integer = 0
                    dim pr as string = ""
                    for each d as datarow in drc
                        if pr <> d("PRNO").tostring then
                         pr = d("PRNO").tostring
                        c += 1
                        end if 
                    next
                    Response.write(c)
                        %>
                    </a>
                </td>
                <%  End If%>
                <%Next%>
            </tr>
            <%Next%>
            <tr style="background-color: <%=styleRow%>;">
                <td style="text-align: right">
                    <strong>Quater :</strong>
                </td>
                <%  Dim c7Quater As Integer = 1
                    For f As Integer = 1 To 4
                        Dim quater As Double = 0.0
                        Dim division As Double = 0.0
                        For s As Integer = c7Quater To (f * 3)
                            division += (dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 ") - dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 AND Status = 3 ")) - dt.Compute("Count(PRNO)", "SpecialSpec  = 1 AND Status <> 3 AND KPIDays = 7 AND Delivery > " & s & " AND Month = " & s)
                            quater += dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 AND SpecialSpec  = 0 AND Status <> 3") + dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 AND SpecialSpec  = 1 AND Status <> 3") -
                                                                                             (dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 AND TotalPR > KPIDays AND Status <> 3 AND SpecialSpec  = 0") +
                                                                                              +dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 AND SpecialSpec  = 1 AND Confirm > 0 AND Status <> 3"))
                            c7Quater += 1
                            Dim d As Double = (dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 ") - dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 AND Status = 3 ")) - dt.Compute("Count(PRNO)", "SpecialSpec  = 1 AND Status <> 3 AND KPIDays = 7 AND Delivery > " & s & " AND Month = " & s)
                            Dim q As Double = dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 AND SpecialSpec  = 0 AND Status <> 3") + dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 AND SpecialSpec  = 1 AND Status <> 3") -
                                                                                                             (dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 AND TotalPR > KPIDays AND Status <> 3 AND SpecialSpec  = 0") +
                                                                                                              +dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 AND SpecialSpec  = 1 AND Confirm > 0 AND Status <> 3"))
                            If q > 0 Then
                                Response.Write("Month : " & d & " = " & dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 ") & " -  " & dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 AND Status = 3 ") & " - " & dt.Compute("Count(PRNO)", "SpecialSpec  = 1 AND Status <> 3 AND KPIDays = 7 AND Delivery > " & s & " AND Month = " & s) & "<br/>")
                                Response.Write("Divsion :" & q & " = " & dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 AND SpecialSpec  = 0 AND Status <> 3") & " + " & dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 AND SpecialSpec  = 1 AND Status <> 3") & " - (" & dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 AND TotalPR > KPIDays AND Status <> 3 AND SpecialSpec  = 0") & " + " & dt.Compute("Count(PRNO)", "Month=" & s & " AND KPIDays = 7 AND SpecialSpec  = 1 AND Confirm > 0 AND Status <> 3") & ") <br/>")
                            End If
                        Next

                        If quater > 0 Then
                            Response.Write(quater & "<br/>")
                            Response.Write(division & "<br/>")
                        End If
                        Dim result As Double = 0.0
                        If division > 0 Then
                            result = (quater / division) * 100
                        End If
                %>
                <td colspan='3' align="center">
                    <%=FormatNumber(result,2)%>
                    %
                </td>
                <%Next%>
            </tr>
        </table>
    </div>
    <!-- div Popup Supplier -->
    <div class="sample_popup" id="popup" style="display: none;">
        <div class="menu_form_header" id="popup_drag">
            <img class="menu_form_exit" id="popup_exit" src="images/form_exit.png" alt="" />
            &nbsp;&nbsp;&nbsp;::: Request List :::
        </div>
        <div class="menu_form_body" id="divSupplier" runat="server">
            <iframe id="FramePopup" src="" width='570px' height='300'></iframe>
        </div>
    </div>
    </form>
</body>
</html>
