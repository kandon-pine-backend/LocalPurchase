<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StatisticReport.aspx.vb" Inherits="PurchaseLocal.StatisticReport" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Statistic Report</title>
    <script src="../script/script.js" type="text/javascript"></script>
    <script src="../script/popup-windows.js" type="text/javascript"></script>
    <link href="../css/popup.css" rel="stylesheet" type="text/css" />
    <style>
        body {
            font-family: Tahoma;
            font-size: small;
            margin: 0;
            background-image: url(/images/Back2.jpg);
        }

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
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <table border="0" style="width: 100%; border-collapse: collapse">
            <tr style="background-color: #800000">
                <td>
                    <font color="#FFFF00"><em><big><big><strong>&nbsp;Statistic Report&nbsp;</strong></big></big></em></font>
                </td>
                <td style="text-align: right">
                    <asp:Button ID="Prev" runat="server" Text="<-Prev" Style='cursor: pointer;' />
                    <asp:Button ID="btNext" runat="server" Text="Next->" Style='cursor: pointer' />
                </td>
            </tr>
            <tr style="background-color: #808000">
                <td style="text-align: left">
                    <font color="#00FFFF">&nbsp;Mode :
                    <asp:Label ID="lblMode" runat="server"></asp:Label>
                </font>
                </td>
                <td style="text-align: right"></td>
            </tr>
        </table>
        <div style="margin-top: 20px; font-weight: bold">
            <%If InStr(Session("Division"), "IT") Or InStr(Session("Division"), "MM") Or Session("UserName") = "Patthawadee Suanyim" Then%>
            |<a href="../PurchasingPending.aspx"> Pending </a>
            <%End If%>
            | <a href="../PurchasingList.aspx">List </a>| <a href="../../Entry/PurchasingListDetail.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">Detail</a> | <a href="../../Entry/PurchaseArrival.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">Arrival</a> | <a href="../../Entry/PurchaseSchedule.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">Carlendar</a> | <a href="../../Entry/PurchasingDueList.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">Payment</a> | <a href="PurchaseAssessment.aspx">Assessment </a>|
            <a href="../../Entry/PurchasingCompare.asp?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>">Compare</a> | Statistic | <a href="ReportEvaluationSupplier.aspx">Evaluation Supplier</a>
            | <a href="ReportProblemOrderLate.aspx">Problem Order KPI </a>|
        <hr />
        </div>
        <table class="TABLE_KPI">
            <asp:Literal ID="ltReport" runat="server"></asp:Literal>
        </table>
        <asp:HiddenField ID="hidDate" runat="server" />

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
