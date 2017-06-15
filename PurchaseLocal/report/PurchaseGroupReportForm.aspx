<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchaseGroupReportForm.aspx.vb" Inherits="PurchaseLocal.PurchaseGroupReportForm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Purchas Product Group</title>
    <style>
        A {
            text-decoration: none;
        }

            A:hover {
                text-decoration: Underline;
            }

        body {
            font-family: Arial, Helvetica, sans-serif;
            font-size: small;
        }

        table {
            font-family: Arial, Helvetica, sans-serif;
            font-size: small;
        }

        td.bodyright {
            text-align: right;
            background-color: #FAEBD7;
            border: 1pt solid #E8E2D9;
        }

        td.bodycenter {
            text-align: center;
            background-color: #FAEBD7;
            border: 1pt solid #E8E2D9;
        }

        td.bodyleft {
            text-align: left;
            background-color: #FAEBD7;
            border: 1pt solid #E8E2D9;
        }

        .GROUP {
            background-color: #FFFFFF;
            color: #FA8072;
            boder: 0px solid none;
            font-size: large;
            font-weight: bold;
            text-align: left;
        }

        th {
            background-color: #FA8072;
            border: 1pt solid #E8E2D9;
        }

        .SUB {
            background-color: #D3CB9C;
            font-weight: bold;
        }

        .GRAND {
            background-color: #BEB36D;
            font-weight: bold;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div align="left">
            <p>
                <strong><font color="green" face="MS Sans Serif" size="5">Purchase Grouping Report.
                Supplier.</font></strong><font color="green" face="MS Sans Serif" size="2">
            </p>
        </div>
        <table border="0" width='100%'>
            <tr>
                <td align="right">
                    <strong>Product ID:</strong></td>
                <td>
                    <asp:TextBox ID="txtProductID" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <strong>Product Name:</strong></td>
                <td>
                    <asp:TextBox ID="txtProductName" runat="server" Text="%"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <strong>Year:</strong>
                </td>
                <td>
                    <asp:TextBox ID="txtRYear" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <strong>View by:</strong>
                </td>
                <td>
                    <strong>
                        <asp:RadioButtonList ID="rdDateBy" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Value="DateArrive" Text="Arrival Date" Selected="True"></asp:ListItem>
                            <asp:ListItem Value="DateOrder" Text="Issue Date"></asp:ListItem>
                        </asp:RadioButtonList>
                    </strong>
                </td>
            </tr>
            <tr>
                <td colspan='2'>
                    <hr />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <table width="100%" border="1" cellspacing="0" cellpadding="1">
                        <tr>
                            <th style="color: Black">
                                Product Level 1
                            </th>
                            <th style="text-align: right">
                                <input id="btSelect" type="button" value="Select All" onclick="checkcat(0)" />
                                <input id="btClear" type="button" value="Clear All" onclick="checkcat(-1)" />
                            </th>
                        </tr>
                        <tr bgcolor='#FFCD9B'>
                            <asp:Repeater ID="repDetail" runat="server">
                                <ItemTemplate>
                                    <td>
                                        <input type="checkbox" name="chkL1" value='<%#Eval("L1_ID") %>' checked="checked" />
                                        <%#Eval("L1_Name") %></td>
                                </ItemTemplate>
                                <SeparatorTemplate>
                                    </tr>
                                    <tr bgcolor='#FFCD9B'>
                                </SeparatorTemplate>
                            </asp:Repeater>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="right" colspan="2" style="text-align: center">
                    <asp:Button ID="btSearch" runat="server" Text="Search" />
                    <input type="reset" name="Reset" value="Reset" />
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
