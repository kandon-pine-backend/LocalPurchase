<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchaseByProductOfYear.aspx.vb"
    Inherits="PurchaseLocal.PurchaseByProductOfYear" %>

<%@ Import Namespace="System.Data" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Purchasing by product report</title>
    <style>
        A
        {
            text-decoration: none;
        }
        A:hover
        {
            text-decoration: Underline;
        }
        body
        {
            font-family: MS Sans Serif, Helvetica, sans-serif;
            font-size: 8pt;
        }
        table
        {
            font-family: MS Sans Serif, Helvetica, sans-serif;
            font-size: 8pt;
        }
        td.bodyright
        {
            text-align: right;
            background-color: #FAEBD7;
            border: 1pt solid #E8E2D9;
        }
        td.bodycenter
        {
            text-align: center;
            background-color: #FAEBD7;
            border: 1pt solid #E8E2D9;
        }
        td.bodyleft
        {
            text-align: left;
            background-color: #FAEBD7;
            border: 1pt solid #E8E2D9;
        }
        .GROUP
        {
            background-color: #FFFFFF;
            color: #FA8072;
            boder: 0px solid none;
            font-size: large;
            font-weight: bold;
            text-align: left;
        }
        th
        {
            background-color: #FA8072;
            border: 1pt solid #E8E2D9;
        }
        .SUB
        {
            background-color: #D3CB9C;
            font-weight: bold;
        }
        .GRAND
        {
            background-color: #BEB36D;
            font-weight: bold;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <table width="100%" border="0" cellspacing="0" cellpadding="1">
        <caption>
            <table width="100%">
                <tr>
                    <td colspan="2" style="text-align: left">
                        <h1>
                            Purchasing by item report</h1>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: left">
                        By Year :<%=RYear.Value  %>
                    </td>
                    <td align="right">
                        Print Date :
                        <%=DateTime.Now.ToString("dd MMM yyyy")%>
                    </td>
                </tr>
            </table>
            <hr noshade>
        </caption>
        <%  If _TableReportProductGroup.Rows.Count > 0 Then
                Dim dtDistincHeader As New DataTable
                dtDistincHeader = PurchaseLocal.Utility.SelectDistinct(_HeaderReportProductGroup, "GroupID")
                For Each row As DataRow In dtDistincHeader.Rows
                    Dim drRows As DataRow() = _HeaderReportProductGroup.Select("GroupID=" & row("GroupID"), "SubGroup")
                    'Dim drDetailed As DataRow() = _TableReportProductGroup.Select("GroupID=" & row("GroupID"), "SubGroup")
        %>
        <%If _TableReportProductGroup.Select("GroupID=" & row("GroupID")).Length > 0 Then%>
        <tr>
            <td class="GROUP" colspan="14">
                <br>
                GroupID
                <%=row("GroupID") %>
                :
                <%=row("GroupName") %>
            </td>
        </tr>
        <tr>
            <th width="15%">
                Year :
                <%=RYear.Value  %>
            </th>
            <%  For i As Integer = 1 To 12%>
            <th width="5%" nowrap>
                <%=MonthName(i) %>
            </th>
            <th width="5%" nowrap>
                %
            </th>
            <%Next%>
            <th width="5%">
                Total
            </th>
            <th width="5%" nowrap>
                %
            </th>
        </tr>
        <%
            Dim subGroup As String = String.Empty
            For Each drRow As DataRow In drRows%>
        <%  If _TableReportProductGroup.Select("GroupID=" & row("GroupID") & "AND SubGroup = " & drRow("SubGroup")).Length > 0 Then
                If subGroup <> drRow("SubGroup") Then
                    subGroup = drRow("SubGroup")
                    %>
        <tr>
            <td class="bodyleft" nowrap>
                <%=drRow("SubGroup")%>
                :
                <%=drRow("ProductName")%>
            </td>
            <%  For i As Integer = 1 To 12%>
            <%  Dim drAmount As DataRow() = _TableReportProductGroup.Select("GroupID=" & row("GroupID") & "AND SubGroup = " & drRow("SubGroup") & "AND Month=" & i)
                If drAmount.Length > 0 Then
                    Dim objectAmount As New Object
                    objectAmount = _TableReportProductGroup.Compute("Sum(Amount)", "GroupID=" & row("GroupID") & "AND SubGroup = " & drRow("SubGroup"))
            %>
            <td class="bodyright" nowrap>
                <%=FormatNumber(drAmount(0)("Amount"), 2) %>
            </td>
            <td class="bodyright" nowrap>
                <font color='red'>[<%=FormatNumber(drAmount(0)("Amount") * 100 / CDbl(objectAmount), 2)%>%]</font>
            </td>
            <% 
            Else%>
            <td class="bodyleft">
                &nbsp;
            </td>
            <td class="bodyleft">
                &nbsp;
            </td>
            <%  End If
            %>
            <%Next%>
            <%  Dim objectSum As New Object
                objectSum = _TableReportProductGroup.Compute("Sum(Amount)", "GroupID=" & row("GroupID") & "AND SubGroup = " & drRow("SubGroup"))
                If objectSum Is DBNull.Value Then
                    Response.Write("<td class='bodyright'>&nbsp;</td><td class='bodyright'>&nbsp;</td>")
                Else
                    Response.Write("<td class='bodyright' nowrap>" & FormatNumber(objectSum, 2) & "</td>")
                    Response.Write("<td class='bodyright' nowrap>" & "<font color='red'>[" & FormatNumber(objectSum * 100 / _TableReportProductGroup.Compute("Sum(Amount)", "GroupID=" & row("GroupID")), 2) & "%]</font></td>")
                End If
            %>
        </tr>
        <%  End If%>
        <%End If%>
        <%Next%>
        <tr class="SUB">
            <td>
                Sub total
            </td>
            <%  For i As Integer = 1 To 12
                    Dim objectAmountMonth As New Object
                    objectAmountMonth = _TableReportProductGroup.Compute("Sum(Amount)", "GroupID=" & row("GroupID") & "AND Month = " & i)
                    If objectAmountMonth Is DBNull.Value Then
                        Response.Write("<td>&nbsp;</td><td>&nbsp;</td>")
                    Else
                        Response.Write("<td style='text-align:right' nowrap>" & FormatNumber(objectAmountMonth, 2) & "</td>")
                        Response.Write("<td style='text-align:right' nowrap>" & "<font color='red'>[" & FormatNumber(objectAmountMonth * 100 / _TableReportProductGroup.Compute("Sum(Amount)", "GroupID=" & row("GroupID")), 2) & "%]</font></td>")
            %>
            <%  End If
            Next%>
            <td align="right" colspan='2'>
                <%  Dim objectSubTotal As New Object
                    objectSubTotal = _TableReportProductGroup.Compute("Sum(Amount)", "GroupID=" & row("GroupID"))
                    If objectSubTotal Is DBNull.Value Then
                        Response.Write("&nbsp;")
                    Else
                        Response.Write(FormatNumber(objectSubTotal, 2))
                    End If
                %>
            </td>
        </tr>
        <%End If%>
        <%Next%>
        <tr class="GRAND">
            <td>
                Grand total
            </td>
            <%  For i As Integer = 1 To 12
                    Dim objectAmountYear As New Object
                    objectAmountYear = _TableReportProductGroup.Compute("Sum(Amount)", "Month = " & i)
                    If objectAmountYear Is DBNull.Value Then
                        Response.Write("<td>&nbsp;</td><td>&nbsp;</td>")
                    Else
                        Response.Write("<td style='text-align:right' nowrap>" & FormatNumber(objectAmountYear, 2) & "</td>")
                        Response.Write("<td style='text-align:right' nowrap>" & "<font color='red'>[" & FormatNumber(objectAmountYear * 100 / _TableReportProductGroup.Compute("Sum(Amount)", String.Empty), 2) & "%]</font></td>")
            %>
            <%  End If
            Next%>
            <td colspan="2" align="right">
                <%  Dim objectGrandTotal As New Object
                    objectGrandTotal = _TableReportProductGroup.Compute("Sum(Amount)", String.Empty)
                    If objectGrandTotal Is DBNull.Value Then
                        Response.Write("&nbsp;")
                    Else
                        Response.Write(FormatNumber(objectGrandTotal, 2))
                    End If
                %>
            </td>
        </tr>
        <%  Else
                Response.Write("</table><p style='color:red'><big><b>Record not found.</b></big></p>")
            End If
        %>
    </table>
    <asp:HiddenField ID="DateBy" runat="server" />
    <asp:HiddenField ID="RYear" runat="server" />
    <asp:HiddenField ID="chkCat" runat="server" />
    <asp:HiddenField ID="ProductID" runat="server" />
    <asp:HiddenField ID="ProductName" runat="server" />
    </form>
</body>
</html>
