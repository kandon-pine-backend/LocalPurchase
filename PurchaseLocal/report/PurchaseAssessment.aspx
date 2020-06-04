<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchaseAssessment.aspx.vb"
    Inherits="PurchaseLocal.PurchaseAssessment" %>

<%@ Import Namespace="System.Data" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Purchase Assessment</title>
    <style>
         .TABLE_KPI {
            border-collapse: collapse;
            margin-left: auto;
            margin-right: auto;
        }

            .TABLE_KPI th {
                background-color: rgb(0,128,128);
                color: rgb(255,255,0);
                border: 1px solid #d5cdcd;
                padding: 4px;
            }

            .TABLE_KPI td {
                border: 1px solid #d5cdcd;
                padding: 4px;
                background-color: #F1F7F0;
                color: rgb(0, 0, 128);
            }

            .TABLE_KPI .CAPTION {
                border: none;
                background-color: transparent;
                color: blue;
            }
        <!
        -- INPUT
        {
            font-family: Tahoma;
            font-size: 9pt;
            cursor: pointer;
        }
        TABLE
        {
            font-family: Tahoma;
            font-size: 9pt;
        }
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
<basefont face="Tahoma, Helvetica, sans-serif">
<body topmargin="0" leftmargin="0" background="../images/Back2.jpg">
    <form id="form1" runat="server">
    <table border="0" width="100%" cellspacing="0" cellpadding="1">
        <tr bgcolor="#800000">
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Purchasing Assessment&nbsp;</strong></big></big></em></font>
            </td>
            <td align="right">
                <asp:Button ID="Prev" runat="server" Text="<-Prev" Style='cursor: hand; font-family: Tahoma;
                    font-size: 9pt' />
                <asp:Button ID="btNext" runat="server" Text="Next->" Style='cursor: hand; font-family: Tahoma;
                    font-size: 9pt' />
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
                <asp:Button ID="btNote" runat="server" Text="Note For Over Ordering" Style='cursor: pointer;
                    font-family: Tahoma; font-size: 9pt' />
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
        <table class="TABLE_KPI">
            <asp:Literal ID="ltReport" runat="server"></asp:Literal>
        </table>
    </div>
        <asp:HiddenField ID="hidDate" runat="server" />
    </form>
</body>
</html>
