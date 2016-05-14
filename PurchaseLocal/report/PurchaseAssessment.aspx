<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchaseAssessment.aspx.vb"
    Inherits="PurchaseLocal.PurchaseAssessment" %>

<%@ Import Namespace="System.Data" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Purchase Assessment</title>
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

    <script language="JavaScript">
        function showLayer(l) {
            if (l.style.visibility == 'visible') {
                l.style.visibility = 'hidden';
                l.style.position = 'absolute';
                //document.getElementById(c.id).src = "image/CollapsedButton.gif";
            } else {
                l.style.visibility = 'visible';
                l.style.position = 'relative';
                //document.getElementById(c.id).src = "image/ExpandedButton.gif";
            }
        }
       
    </script>

</head>
<basefont face="MS Sans Serif, Helvetica, sans-serif">
<body topmargin="0" leftmargin="0" background="../images/Back2.jpg">
    <form id="form1" runat="server">
    <table border="0" width="100%" cellspacing="0" cellpadding="1">
        <tr bgcolor="#800000">
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Purchasing Assessment&nbsp;</strong></big></big></em></font>
            </td>
            <td align="right">
                <asp:Button ID="Prev" runat="server" Text="<-Prev" Style='cursor: hand; font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small' />
                <asp:Button ID="btNext" runat="server" Text="Next->" Style='cursor: hand; font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small' />
                <font color="#FFFF00">&nbsp;</font></td>
        </tr>
        <tr bgcolor="#808000">
            <td align="left">
                <font color="#00FFFF">&nbsp;Mode :
                    <asp:Label ID="lblMode" runat="server"></asp:Label>
                </font>
            </td>
            <td align="right">
                <asp:DropDownList ID="listKPI" runat="server" AutoPostBack="True">
                    <asp:ListItem Value="0">All</asp:ListItem>
                    <asp:ListItem Value="2">Not Pass KPI</asp:ListItem>
                </asp:DropDownList>
                <asp:Button ID="btNote" runat="server" Text="Note For Over Ordering" Style='cursor: hand;
                    font-family: MS Sans Serif, Tahoma; font-size: xx-small' />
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
                        Payment</a> | Assessment | <a href="../../Entry/PurchasingCompare.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">
                            Compare</a> | <a href="StaticPurchaseOrder.aspx">Statistic</a> |<a href="ReportEvaluationSupplier.aspx">Evaluation Supplier</a> |
                            <a href="ReportProblemOrderLate.aspx"> Problem Order KPI </a> |
        </b></font>
        <hr />
        <table border="1" style="color: rgb(0,0,128)" width="100%" bordercolorlight="#E5E5E5"
            bordercolordark="#B0D8FF" cellpadding="1" cellspacing="0" >
            <caption style="text-align: left; font-size: larger; color: Blue">
                <strong>Record PR For Spare part<br />
                    (Ordering within 3 days) </strong>
            </caption>
            <tr style="background-color: rgb(0,128,128); color: rgb(255,255,0)">
                <th nowrap style="text-align: center">
                    PRDate
                </th>
                <th nowrap style="text-align: center">
                    P/R No.
                </th>
                <th nowrap style="text-align: center">
                    Request By
                </th>
                 <th nowrap style="text-align: center">
                   Purpose
                </th>
                <th nowrap style="text-align: center">
                    Acknowledge By
                </th>
                <th nowrap style="text-align: center">
                    Acknowledge Date
                </th>
                <th nowrap style="text-align: center">
                    Timing for<br />
                    Acknowledge
                </th>
                <th nowrap style="text-align: center">
                    Appove By
                </th>
                <th nowrap style="text-align: center">
                    Approve Date
                </th>
                <th nowrap style="text-align: center">
                    Timing for
                    <br />
                    clear space
                </th>
                <th nowrap style="text-align: center">
                    Pass KPI
                </th>
                <th nowrap style="text-align: center">
                    Cause Late
                </th>
            </tr>
            <%  Dim drRow As DataRow() = _TableAssessment.Select("KPIDays = 3 AND SpecialSpec = 0", "RequestDate, PRNO")
                Dim PRNO As String = String.Empty
                Dim count As Integer = 0
                Dim countMore3Day As Integer = 0
            %>
            <%  For Each row As DataRow In drRow
                    If PRNO <> row("PRNO").ToString Then
                        PRNO = row("PRNO")
                        count += 1
                        Dim styleRow As String = String.Empty
                        If count Mod 2 = 0 Then styleRow = "#F1F7F0" Else styleRow = "#EFF8F8"
            %>
            
            <tr style="cursor:pointer;background-color:<%=styleRow%>;"  onclick="showLayer(A<%=PRNO.Tostring.Replace("-","") %>)";>
                <td align="center" nowrap>
                    <%=PurchaseLocal.Utility.FDate(row("RequestDate").ToString)%>
                </td>
                <td align="center" nowrap>
                    <a href='../../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%=row("PRNO") %>'>
                        <%=row("PRNO") %></a>
                </td>
                <td align="center">
                    <%=PurchaseLocal.Utility.PureName(row("RequestBy").ToString)%>
                </td>
                <td align="left">
                    <%=row("Purpose").ToString%>
                    &nbsp;
                </td>
                 <td align="center">
                    <%=PurchaseLocal.Utility.PureName(row("AcknowledgeBy").ToString) %>
                    &nbsp;
                </td>
                <td align="center">
                    <%=PurchaseLocal.Utility.FDate(row("AcknowledgeDate").ToString)%>
                    &nbsp;
                </td>
                <td align="center">
                    <%=row("TimingAck") %>
                </td>
                <td align="center">
                    <%=PurchaseLocal.Utility.PureName(row("ApprovedBy").ToString)%>
                    &nbsp;
                </td>
                <td align="center">
                    <%=PurchaseLocal.Utility.FDate(row("ApprovedDate").ToString)%>
                    &nbsp;
                </td>
                <td align="center">
                    <%=row("ClearSpec")%>
                </td>
                <td align="center">
                <%  If _TableAssessment.Select("KPIDays = 3 AND SpecialSpec = 0 AND PRNO = '" & row("PRNO") & "' AND TotalDateReceive > 3 ", "RequestDate, PRNO").Length > 0 Then
                        countMore3Day += 1
                        %>
                    <font face="Wingdings" size="3pt" style="color: red" >ý</font>
                <%else %>
                     <font face='Wingdings' size='3pt'>&#0254;</font>
                <%End If%>
                </td>
                <td align='left'><%=row("CauseName")%>&nbsp;</td>
            </tr>
            <tr style="position: absolute; visibility: hidden;" id='A<%=PRNO.Tostring.Replace("-","") %>'>
                <td colspan='12'>
                    <table border="1" style="color: rgb(0,0,128); margin-left: 40px;" width="80%" bordercolorlight="#E5E5E5"
                        bordercolordark="#B0D8FF" cellpadding="1" cellspacing="0">
                        <col width="10%" />
                        <col width="10%" />
                        <col width="30%" />
                        <col width="10%" />
                        <col width="10%" />
                        <col width="10%" />
                        <tr style="background-color: #cdcdcd; color: Black">
                            <th nowrap style="text-align: center">
                                P/O Date
                            </th>
                            <th nowrap style="text-align: center">
                                P/O No.
                            </th>
                            <th nowrap style="text-align: center">
                                SupplierName
                            </th>
                            <th nowrap style="text-align: center">
                                Date of Delivery
                            </th>
                            <th nowrap style="text-align: center">
                                WH/PC <br /> Receive
                            </th>
                            <th nowrap style="text-align: center">
                                Total date after<br />
                                received PR.
                            </th>
                        </tr>
                        <%  Dim rows As DataRow() = _TableAssessment.Select("PRNO = '" & PRNO & "' AND KPIDays = 3 AND SpecialSpec = 0", "PurchaseID")
                            Dim POID As Integer = -1%>
                        <%  For Each rowPO As DataRow In rows
                                If POID <> IIf(rowPO("PurchaseID") IsNot DBNull.Value, rowPO("PurchaseID"), 0) Then
                                    POID = IIf(rowPO("PurchaseID") IsNot DBNull.Value, rowPO("PurchaseID"), 0)
                                %>
                        <tr style="background-color: #FFFFFF;">
                            <td align="center">
                                <%=PurchaseLocal.Utility.FDate(rowPO("DateOrder").ToString)%>
                            </td>
                            <td align="center">
                            <a href='../PurchasingView.aspx?btMove=Find&cFind=<%=rowPO("PurchaseID") %>'>
                                <%=rowPO("PurchaseID").ToString%></a>
                            </td>
                            <td align="left" nowrap>
                            <a href='../../Entry/SupplierView.asp?btMove=Find&cFind=<%=rowPO("SupplierID") %>'>
                                <%=rowPO("SupplierName").ToString%></a>
                            </td>
                            <td align="center">
                                <%=PurchaseLocal.Utility.FDate(rowPO("ETD").ToString)%>
                                &nbsp;
                            </td>
                            <td align="center">
                                <%=PurchaseLocal.Utility.FDate(rowPO("DateArrive").ToString)%>
                                &nbsp;
                            </td>
                            <td align="center">
                            <%=IIf(rowPO("TotalDateReceive") > 3, "<font color='red'>", "<font color='green'>")%>
                               <%=rowPO("TotalDateReceive")%>
                               </font>
                            </td>
                            
                        </tr>
                        <%End if  %>
                        <%Next%>
                    </table>
                </td>
            </tr>
            <%
            End If%>
            <%Next%>
            <tr style="background-color:#EFF8F8;">
                <td align="right" colspan='6'>Total</td>
                <td align="right"> <%=count%></td>
                <td align="center">Item</td>
                <td align="center" nowrap>Receive more than 3 days from P/R</td>
                <td align="right"><%= countMore3Day%></td> 
                <td align="center">Item</td>
                <td align="center"><%=Math.Round(((count - countMore3Day) / count * 100), 1)%>%</td>
            </tr>
        </table>
        
        <hr />
        <table border="1" style="color: rgb(0,0,128)" width="100%" bordercolorlight="#E5E5E5"
            bordercolordark="#B0D8FF" cellpadding="1" cellspacing="0">
            <caption style="text-align: left; font-size: larger; color: Blue">
                <strong>Record PR For Accessory<br />
                    (Ordering within 7 days) </strong>
            </caption>
            <tr style="background-color: rgb(0,128,128); color: rgb(255,255,0)">
                <th nowrap style="text-align: center">
                    PRDate
                </th>
                <th nowrap style="text-align: center">
                    P/R No.
                </th>
                <th nowrap style="text-align: center">
                    Request By
                </th>
                 <th nowrap style="text-align: center">
                   Purpose
                </th>
                <th nowrap style="text-align: center">
                    Acknowledge By
                </th>
                <th nowrap style="text-align: center">
                    Acknowledge Date
                </th>
                <th nowrap style="text-align: center">
                    Timing for<br />
                    Acknowledge
                </th>
                <th nowrap style="text-align: center">
                    Appove By
                </th>
                <th nowrap style="text-align: center">
                    Approve Date
                </th>
                <th nowrap style="text-align: center">
                    Timing for
                    <br />
                    clear space
                </th>
                <th nowrap style="text-align: center">
                    Pass KPI
                </th>
                <th nowrap style="text-align: center">
                    Cause Late
                </th>
            </tr>
            <%  Dim drRow7 As DataRow() = _TableAssessment.Select("KPIDays = 7 AND SpecialSpec = 0", "RequestDate, PRNO")
                Dim PRNO7 As String = String.Empty
                Dim count7 As Integer = 0
                Dim countMore7Day As Integer = 0
            %>
            <%  For Each row As DataRow In drRow7
                    If PRNO7 <> row("PRNO").ToString Then
                        PRNO7 = row("PRNO")
                        count7 += 1
                        Dim styleRow As String = String.Empty
                        If count7 Mod 2 = 0 Then styleRow = "background-color: #F1F7F0;" Else styleRow = "background-color: #EFF8F8;"
            %>
            
            <tr style="cursor:pointer;<%=styleRow%>" onclick="showLayer(B<%=PRNO7.Tostring.Replace("-","") %>)";>
                <td align="center" nowrap>
                   <%=PurchaseLocal.Utility.FDate(row("RequestDate").ToString)%>
                </td>
                <td align="center" nowrap>
                 <a href='../../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%=row("PRNO") %>'>
                        <%=row("PRNO") %></a>
                </td>
                <td align="center">
                    <%=PurchaseLocal.Utility.PureName(row("RequestBy").ToString)%>
                </td>
                <td align="left">
                    <%=row("Purpose").ToString%>
                    &nbsp;
                </td>
                <td align="center">
                    <%=PurchaseLocal.Utility.PureName(row("AcknowledgeBy").ToString) %>
                    &nbsp;
                </td>
                <td align="center">
                    <%=PurchaseLocal.Utility.FDate(row("AcknowledgeDate").ToString)%>
                    &nbsp;
                </td>
                <td align="center">
                    <%=row("TimingAck") %>
                </td>
                <td align="center">
                    <%=PurchaseLocal.Utility.PureName(row("ApprovedBy").ToString)%>
                    &nbsp;
                </td>
                <td align="center">
                    <%=PurchaseLocal.Utility.FDate(row("ApprovedDate").ToString)%>
                    &nbsp;
                </td>
                <td align="center">
                    <%=row("ClearSpec")%>
                </td>
                <td align="center">
                <%  If _TableAssessment.Select("KPIDays = 7 AND SpecialSpec = 0 AND PRNO = '" & row("PRNO") & "' AND TotalDateReceive > 7 ", "RequestDate, PRNO").Length > 0 Then
                        countMore7Day += 1%>
                    <font face="Wingdings" size="3pt" style="color: red" >ý</font>
                <%else %>
                     <font face='Wingdings' size='3pt'>&#0254;</font>
                <%End If%>
                </td>
                <td align='left'><%=row("CauseName")%>&nbsp;</td>
            </tr>
            <tr style="position: absolute; visibility: hidden;" id='B<%=PRNO7.Tostring.Replace("-","") %>'>
                <td colspan='12'>
                    <table border="1" style="color: rgb(0,0,128); margin-left: 40px;" width="80%" bordercolorlight="#E5E5E5"
                        bordercolordark="#B0D8FF" cellpadding="1" cellspacing="0">
                        <col width="10%" />
                        <col width="10%" />
                        <col width="30%" />
                        <col width="10%" />
                        <col width="10%" />
                        <col width="10%" />
                        <tr style="background-color: #cdcdcd; color: Black">
                            <th nowrap style="text-align: center">
                                P/O Date
                            </th>
                            <th nowrap style="text-align: center">
                                P/O No.
                            </th>
                            <th nowrap style="text-align: center">
                                SupplierName
                            </th>
                            <th nowrap style="text-align: center">
                                Date of Delivery
                            </th>
                            <th nowrap style="text-align: center">
                                WH/PC <br /> Receive
                            </th>
                            <th nowrap style="text-align: center">
                                Total date after<br />
                                received PR.
                            </th>
                        </tr>
                        <%  Dim rows As DataRow() = _TableAssessment.Select("PRNO = '" & PRNO7 & "' AND KPIDays = 7 AND SpecialSpec = 0", "PurchaseID")
                            Dim POID As Integer = -1
                            %>
                        <%  For Each rowPO As DataRow In rows
                                If POID <> IIf(rowPO("PurchaseID") IsNot DBNull.Value, rowPO("PurchaseID"), 0) Then
                                    POID = IIf(rowPO("PurchaseID") IsNot DBNull.Value, rowPO("PurchaseID"), 0)
                                %>
                        <tr style="background-color: #FFFFFF;">
                            <td align="center">
                                <%=PurchaseLocal.Utility.FDate(rowPO("DateOrder").ToString)%>&nbsp;
                            </td>
                            <td align="center">
                            <a href='../PurchasingView.aspx?btMove=Find&cFind=<%=rowPO("PurchaseID") %>'>
                                <%=rowPO("PurchaseID").ToString%></a>&nbsp;
                            </td>
                            <td align="left" nowrap>
                            <a href='../../Entry/SupplierView.asp?btMove=Find&cFind=<%=rowPO("SupplierID") %>'>
                                <%=rowPO("SupplierName").ToString%></a>&nbsp;
                            </td>
                            <td align="center">
                                <%=PurchaseLocal.Utility.FDate(rowPO("ETD").ToString)%>
                                &nbsp;
                            </td>
                            <td align="center">
                                <%=PurchaseLocal.Utility.FDate(rowPO("DateArrive").ToString)%>
                                &nbsp;
                            </td>
                            <td align="center">
                            <%=IIf(rowPO("TotalDateReceive") > 7, "<font color='red'>", "<font color='green'>")%>
                               <%=rowPO("TotalDateReceive")%>
                               </font>
                            </td>
                        </tr>
                        <% End If
                        Next%>
                    </table>
                </td>
            </tr>
            <%
            End If%>
            <%Next%>
            <tr style="background-color:#EFF8F8;">
                <td align="right" colspan='6'>Total</td>
                <td align="right"> <%=count7%></td>
                <td align="center">Item</td>
                <td align="center" nowrap>Receive more than 7 days from P/R</td>
                <td align="right"><%=countMore7Day%></td> 
                <td align="center">Item</td>
                <td align="center"><%=Math.Round(((count7 - countMore7Day) / count7 * 100), 1)%>%</td>
            </tr>
        </table>
        
        <hr />
          <table border="1" style="color: rgb(0,0,128)" width="100%" bordercolorlight="#E5E5E5"
            bordercolordark="#B0D8FF" cellpadding="1" cellspacing="0">
            <caption style="text-align: left; font-size: larger; color: Blue">
                <strong>Record PR For Confirm Supplier<br />
                    (Ordering on time as negotiate with supplier) </strong>
            </caption>
            <tr style="background-color: rgb(0,128,128); color: rgb(255,255,0)">
                <th nowrap style="text-align: center">
                    PRDate
                </th>
                <th nowrap style="text-align: center">
                    P/R No.
                </th>
                <th nowrap style="text-align: center">
                    Request By
                </th>
                 <th nowrap style="text-align: center">
                   Purpose
                </th>
                <th nowrap style="text-align: center">
                    Acknowledge By
                </th>
                <th nowrap style="text-align: center">
                    Acknowledge Date
                </th>
                <th nowrap style="text-align: center">
                    Timing for<br />
                    Acknowledge
                </th>
                <th nowrap style="text-align: center">
                    Appove By
                </th>
                <th nowrap style="text-align: center">
                    Approve Date
                </th>
                <th nowrap style="text-align: center">
                    Timing for
                    <br />
                    clear space
                </th>
                <th nowrap style="text-align: center">
                    Pass KPI
                </th>
                <th nowrap style="text-align: center">
                    Cause Late
                </th>
            </tr>
             <%  Dim drRowC As DataRow() = _TableAssessment.Select("SpecialSpec = 1", "RequestDate, PRNO")
                 Dim PRNOC As String = String.Empty
                 Dim countC As Integer = 0
                 Dim countMoreCDay As Integer = 0
             %>
             <%   For Each row As DataRow In drRowC
                     If PRNOC <> row("PRNO").ToString Then
                         PRNOC = row("PRNO")
                         countC += 1
                         Dim styleRow As String = String.Empty
                         If countC Mod 2 = 0 Then styleRow = "background-color: #F1F7F0;" Else styleRow = "background-color: #EFF8F8;"
             %>
               <tr style="cursor:pointer;<%=styleRow%>" onclick="showLayer(C<%=PRNOC.Tostring.Replace("-","") %>)";>
                <td align="center" nowrap>
                   <%=PurchaseLocal.Utility.FDate(row("RequestDate").ToString)%>
                </td>
                <td align="center" nowrap>
                 <a href='../../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%=row("PRNO") %>'>
                        <%=row("PRNO") %></a>
                </td>
                <td align="center">
                    <%=PurchaseLocal.Utility.PureName(row("RequestBy").ToString)%>
                </td>
                <td align="left">
                    <%=row("Purpose").ToString%>
                    &nbsp;
                </td>
                <td align="center">
                    <%=PurchaseLocal.Utility.PureName(row("AcknowledgeBy").ToString) %>
                    &nbsp;
                </td>
                <td align="center">
                    <%=PurchaseLocal.Utility.FDate(row("AcknowledgeDate").ToString)%>
                    &nbsp;
                </td>
                <td align="center">
                    <%=row("TimingAck") %>
                </td>
                <td align="center">
                    <%=PurchaseLocal.Utility.PureName(row("ApprovedBy").ToString)%>
                    &nbsp;
                </td>
                <td align="center">
                    <%=PurchaseLocal.Utility.FDate(row("ApprovedDate").ToString)%>
                    &nbsp;
                </td>
                <td align="center">
                    <%=row("ClearSpec")%>
                </td>
                <td align="center">
                <%  If _TableAssessment.Select("SpecialSpec = 1 AND PRNO = '" & row("PRNO") & "' AND DateArrive1 > ETD ", "RequestDate, PRNO").Length > 0 Then
                        countMoreCDay += 1%>
                    <font face="Wingdings" size="3pt" style="color: red" >ý</font>
                <%else %>
                     <font face='Wingdings' size='3pt'>&#0254;</font>
                <%End If%>
                <td align='left'><%=row("CauseName")%>&nbsp;</td>
                </td>
            </tr>
               <tr style="position: absolute; visibility: hidden;" id='C<%=PRNOC.Tostring.Replace("-","") %>'>
                <td colspan='12'>
                    <table border="1" style="color: rgb(0,0,128); margin-left: 40px;" width="80%" bordercolorlight="#E5E5E5"
                        bordercolordark="#B0D8FF" cellpadding="1" cellspacing="0">
                        <col width="10%" />
                        <col width="10%" />
                        <col width="30%" />
                        <col width="10%" />
                        <col width="10%" />
                        <col width="10%" />
                        <tr style="background-color: #cdcdcd; color: Black">
                            <th nowrap style="text-align: center">
                                P/O Date
                            </th>
                            <th nowrap style="text-align: center">
                                P/O No.
                            </th>
                            <th nowrap style="text-align: center">
                                SupplierName
                            </th>
                            <th nowrap style="text-align: center">
                                Date of Delivery
                            </th>
                            <th nowrap style="text-align: center">
                                WH/PC <br /> Receive
                            </th>
                            <th nowrap style="text-align: center">
                                Total date after<br />
                                received PR.
                            </th>
                        </tr>
                        <%  Dim rows As DataRow() = _TableAssessment.Select("PRNO = '" & PRNOC & "' AND SpecialSpec = 1", "PurchaseID")
                            Dim POID As Integer = -1
                            %>
                        <%  For Each rowPO As DataRow In rows
                                If POID <> IIf(rowPO("PurchaseID") IsNot DBNull.Value, rowPO("PurchaseID"), 0) Then
                                    POID = IIf(rowPO("PurchaseID") IsNot DBNull.Value, rowPO("PurchaseID"), 0)
                                %>
                        <tr style="background-color: #FFFFFF;">
                            <td align="center">
                                <%=PurchaseLocal.Utility.FDate(rowPO("DateOrder").ToString)%>&nbsp;
                            </td>
                            <td align="center">
                            <a href='../PurchasingView.aspx?btMove=Find&cFind=<%=rowPO("PurchaseID") %>'>
                                <%=rowPO("PurchaseID").ToString%></a>&nbsp;
                            </td>
                            <td align="left" nowrap>
                            <a href='../../Entry/SupplierView.asp?btMove=Find&cFind=<%=rowPO("SupplierID") %>'>
                                <%=rowPO("SupplierName").ToString%></a>&nbsp;
                            </td>
                            <td align="center">
                                <%=PurchaseLocal.Utility.FDate(rowPO("ETD").ToString)%>
                                &nbsp;
                            </td>
                            <td align="center">
                                <%=PurchaseLocal.Utility.FDate(rowPO("DateArrive").ToString)%>
                                &nbsp;
                            </td>
                            <td align="center">
                            <%=IIf(IIf(rowPO("DateArrive") Is DBNull.Value, DateTime.Now.ToString("dd MMM yyyy"), rowPO("DateArrive")) > IIf(rowPO("ETD") Is DBNull.Value, DateTime.Now.ToString("dd MMM yyyy"), rowPO("ETD")), "<font color='red'>", "<font color='green'>")%>
                               <%=DateDiff(DateInterval.Day, IIf(rowPO("ETD") Is DBNull.Value, DateTime.Now.ToString("dd MMM yyyy"), rowPO("ETD")), IIf(rowPO("DateArrive") Is DBNull.Value, DateTime.Now.ToString("dd MMM yyyy"), rowPO("DateArrive")))%>
                               </font>
                            </td>
                        </tr>
                        <% End If
                        Next%>
                    </table>
                </td>
            </tr>
             <%End If
             Next
             %>
              <tr style="background-color:#EFF8F8;">
                <td align="right" colspan='6'>Total</td>
                <td align="right"> <%=countC%></td>
                <td align="center">Item</td>
                <td align="center" nowrap>Receive more than Comfirm Supplier from P/R</td>
                <td align="right"><%=countMoreCDay%></td> 
                <td align="center">Item</td>
                <td align="center"><%=Math.Round(((countC - countMoreCDay) / countC * 100), 1)%>%</td>
            </tr>
           </table>
    </div>
    </form>
</body>
</html>
