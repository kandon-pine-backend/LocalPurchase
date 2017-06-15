<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchaseGroupReport.aspx.vb" Inherits="PurchaseLocal.PurchaseGroupReport" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Purchas Product Group</title>
    <style>
        body {
            font-family: Arial, Helvetica, sans-serif;
            font-size: small;
        }

        .TABLE_REPORT {
            border: 1px solid #808080;
            border-collapse: collapse;
            width: 100%;
        }

            .TABLE_REPORT TH {
                border: 1px solid #808080;
                background-color: #FA8072;
                padding: 4px;
            }

            .TABLE_REPORT TD {
                border: 1px solid #808080;
                background-color: #FAEBD7;
                padding: 2px;
            }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Purchasing by item report</h1>
            <table width="100%">
                <tr>
                    <td style="text-align: left">By Year :<asp:Literal ID="ltYear" runat="server"></asp:Literal>
                    </td>
                    <td align="right">Print Date :
                       <asp:Literal ID="ltPrint" runat="server"></asp:Literal>
                    </td>                    
                </tr>
            </table>
            <hr noshade />
            <table class="TABLE_REPORT">
                <tr>
                    <th>Group</th>
                    <asp:Literal ID="ltMN" runat="server"></asp:Literal>
                    <th>Total</th>
                </tr>
                <asp:Repeater ID="repDetail" runat="server">
                  <ItemTemplate>
                      <tr>
                          <td><%#Eval("L1_Name") %></td>
                          <td style="text-align:right"><%#FMNumber(Eval("1")) %></td>
                          <td style="text-align:right"><%#FMNumber(Eval("2")) %></td>
                          <td style="text-align:right"><%#FMNumber(Eval("3")) %></td>
                          <td style="text-align:right"><%#FMNumber(Eval("4")) %></td>
                          <td style="text-align:right"><%#FMNumber(Eval("5")) %></td>
                          <td style="text-align:right"><%#FMNumber(Eval("6")) %></td>
                          <td style="text-align:right"><%#FMNumber(Eval("7")) %></td>
                          <td style="text-align:right"><%#FMNumber(Eval("8")) %></td>
                          <td style="text-align:right"><%#FMNumber(Eval("9")) %></td>
                          <td style="text-align:right"><%#FMNumber(Eval("10")) %></td>
                          <td style="text-align:right"><%#FMNumber(Eval("11")) %></td>
                          <td style="text-align:right"><%#FMNumber(Eval("12")) %></td>
                          <td style="text-align:right"><strong><asp:Literal ID="ltTotal" runat="server"></asp:Literal></strong></td>
                      </tr>
                  </ItemTemplate>
                </asp:Repeater>
                <tr>
                    <td style="text-align:right"><strong>Total</strong></td>
                    <asp:Literal ID="ltTotal" runat="server"></asp:Literal>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
