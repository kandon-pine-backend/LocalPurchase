<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchaseByProduct.aspx.vb"
    Inherits="PurchaseLocal.PurchaseByProduct" %>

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
                        From
                        <%=Request("FromDate")%>
                        to
                        <%=Request("ToDate")%>
                    </td>
                    <td align="right">
                        Print Date :
                        <%=DateTime.Now.ToString("dd MMM yyyy")%>
                    </td>
                </tr>
            </table>
            <hr noshade>
        </caption>
        <%If _TableReportProductGroup.Rows.Count > 0 Then%>
        <%  Dim colspan As Integer
            Dim Length As Integer
            Dim dtDistincHeader As New DataTable
            dtDistincHeader = PurchaseLocal.Utility.SelectDistinct(_HeaderReportProductGroup, "GroupID")
            For Each row As DataRow In dtDistincHeader.Rows
                Dim drRows As DataRow() = _HeaderReportProductGroup.Select("GroupID=" & row("GroupID"), "SubGroup")
                colspan = drRows.Length + 8
                Length = drRows.Length
                Dim SubTotal As Double = 0
               
        %>
        <%If _TableReportProductGroup.Select("GroupID =" & row("GroupID")).Length > 0 Then%>
        <tr>
            <td class="GROUP" colspan="<%=colspan %>">
                <br>
                GroupID
                <%=row("GroupID") %>
                :
                <%=row("GroupName") %>
            </td>
        </tr>
        <tr>
            <th width="5%">
                Supplier
            </th>
            <th width="15%">
                Detail
            </th>
            <th width="5%">
                Qty
            </th>
            <th width="5%">
                Unit
            </th>
            <th width="5%">
                P/O
            </th>
            <th width="15%">
                For
            </th>
            <th width="5%">
                Div.
            </th>
            <%For Each rows As DataRow In drRows%>
            <th width="5%" title='<%=rows("ProductName") %>'>
                <%=rows("SubGroup")%>.
            </th>
            <th width="5%">
                %
            </th>
            <%Next%>
            <th width="5%">
                ResponeBy
            </th>
        </tr>
        <%  Dim Drdetail As DataRow() = _TableReportProductGroup.Select("GroupID=" & row("GroupID"))
            For Each rowDetail As DataRow In Drdetail%>
        <tr>
            <td class="bodyleft">
                <%=rowDetail("SupplierName")%>&nbsp;
            </td>
            <td class="bodyleft">
                <%=rowDetail("SProductName")%>&nbsp;
            </td>
            <td class="bodyright">
                <%=rowDetail("SUMARY")%>
            </td>
            <td class="bodycenter">
                <%=rowDetail("Unit")%>
            </td>
            <td class="bodycenter">
                <a href="/Entry/PurchasingView.asp?btMove=Find&cFind=<%=rowDetail("PurchaseID")%>">PP<%=rowDetail("PurchaseID")%></a>
            </td>
            <td class="bodyleft">
                <%=rowDetail("For")%>
            </td>
            <td class="bodycenter">
                <%=rowDetail("ForDivision")%>
            </td>
            <%
                SubTotal += rowDetail("Amount")
                For Each rows As DataRow In drRows%>
            <%  If rows("SubGroup") = rowDetail("SubGroup") Then%>
            <td class="bodyright">
                <%=FormatNumber(rowDetail("Amount"),2)%>
            </td>
            <td class="bodyright">
                <font color='red'>[<%=FormatNumber((rowDetail("Amount") * 100) / _TableReportProductGroup.Compute("Sum(Amount)", "GroupID=" & row("GroupID")), 2)%>%]</font>
            </td>
            <%Else%>
            <td class="bodyright">
                &nbsp;
            </td>
            <td class="bodyright">
                &nbsp;
            </td>
            <%End If%>
            <%Next%>
            <td class="bodycenter">
                <%=PurchaseLocal.Utility.PureName(rowDetail("PurchaseOfficer"))%>
            </td>
            <%Next%>
        </tr>
        <tr class="SUB">
            <td>
                Sub total
            </td>
            <td colspan="6" align="right">
                <%=FormatNumber(SubTotal, 2)%>
            </td>
            <%
                For Each rows As DataRow In drRows
                    Dim result As New Object
                    result = _TableReportProductGroup.Compute("Sum(Amount)", "GroupID=" & row("GroupID") & " AND SubGroup= " & rows("SubGroup"))
                    If result IsNot DBNull.Value Then
                        Response.Write("<td align='right' nowrap>" & FormatNumber(result, 2) & "</td><td align='right' nowrap><font color='red'> [" & FormatNumber((result * 100) / SubTotal, 2) & "%]</font></td>")
                    Else
                        Response.Write("<td align='right'>" & FormatNumber(0, 2) & "</td><td align='right'>&nbsp;</td>")
                    End If
                Next
            %>
            <td>
                &nbsp;
            </td>
        </tr>
        <%End If%>
        <%  Next%>
        <tr class="GRAND">
            <td>
                Grand total
            </td>
            <td colspan="6" align="right">
                <%=FormatNumber(_TableReportProductGroup.Compute("Sum(Amount)", String.Empty), 2)%>
            </td>
            <td colspan="<%=Length * 2 %>">
            </td>
            <td>
                &nbsp;
            </td>
        </tr>
        <%
        Else
            Response.Write("</table><p style='color:red'><big><b>Record not found.</b></big></p>")
        End If
        %>
    </table>
    <div>
    </div>
    <asp:HiddenField ID="SearchBy" runat="server" />
    <asp:HiddenField ID="GroupBy" runat="server" />
    <asp:HiddenField ID="FromDate" runat="server" />
    <asp:HiddenField ID="ToDate" runat="server" />
    <asp:HiddenField ID="SortBy" runat="server" />
    </form>
</body>
</html>
