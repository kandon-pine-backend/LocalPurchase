<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopupRequest.aspx.vb"
    Inherits="PurchaseLocal.PopupRequest" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        TABLE
        {
            font-family: MS Sans Serif;
            font-size: small;
        }
        TH
        {
            background-color: #FF9DFF;
            color: #660066;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table class="DETAIL_TABLE">
            <caption>
                <asp:Label ID="lbItem" runat="server" Text="Label"></asp:Label>
            </caption>
            <tr>
                <th>
                    PRNo
                </th>
                <th>
                    Date
                </th>
                <th>
                    Request By
                </th>
                <th>
                    Acknowledge By
                </th>
            </tr>
            <asp:Repeater ID="repDetail" runat="server">
                <ItemTemplate>
                    <tr>
                        <td>
                            <asp:HyperLink ID="PRNo" runat="server" Text='<%#Eval("PRNo") %>'></asp:HyperLink>
                        </td>
                        <td>
                            <asp:Label ID="PRDate" runat="server" Text='<%#Eval("PRDate") %>'></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="RequestBy" runat="server" Text='<%#Eval("RequestBy") %>'></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="AcknowledgeBy" runat="server" Text='<%#Eval("AcknowledgeBy") %>'></asp:Label>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
    </div>
    <asp:HiddenField ID="hidKPIDay" runat="server" />
    <asp:HiddenField ID="hidKPIStatus" runat="server" />
    <asp:HiddenField ID="hidMonth" runat="server" />
    <asp:HiddenField ID="hidYear" runat="server" />
    </form>
</body>
</html>
