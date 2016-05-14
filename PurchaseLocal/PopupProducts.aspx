<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopupProducts.aspx.vb"
    Inherits="PurchaseLocal.PopupProducts" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Popup Product</title>
    <link href="css/MoveLight.css" rel="stylesheet" type="text/css" />

    <script language="javascript" type="text/jscript">
        function SetContent(ctrlProductId, productId, ctrlProductName, productName, ctrlSProduct, ctrlUnit, unit) {
            parent.document.getElementById("" + ctrlProductId + "").value = productId;
            parent.document.getElementById("" + ctrlProductName + "").value = productName;
            if (parent.document.getElementById("" + ctrlSProduct + "").value == "")
                parent.document.getElementById("" + ctrlSProduct + "").value = productName;
            parent.document.getElementById("" + ctrlUnit + "").value = unit;
            parent.closepopup_product();
            return false;
        }
        function refreshSub(ctrl) {
            document.getElementById(ctrl).click();
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:Button ID="btSearchId" runat="server" Style="display: none" />
    <asp:Button ID="btSearchName" runat="server" Style="display: none" />
    <asp:Button ID="btnHistoryBuy" runat="server" Text="FindPriceHistory" Style="display: none" />
    <table style="width: 530px">
        <tr>
            <td width="50%" align="right">
                <strong><small>Product ID :</small></strong>
            </td>
            <td align='left'>
                <asp:TextBox ID="txtProductId" runat="server" Width="80%" onkeyup="refreshSub('btSearchId')"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td width="50%" align="right">
                <strong><small>Product Name:</small></strong>
            </td>
            <td align='left'>
                <asp:TextBox ID="txtProductname" runat="server" Width="80%" onkeyup="refreshSub('btSearchName')"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td colspan='2' align='center'>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="Product" runat="server" AutoGenerateColumns="False" CssClass="DETAIL_TABLE">
                            <Columns>
                                <asp:BoundField DataField="ProductID" HeaderText="Product ID">
                                    <HeaderStyle Width="20%" />
                                    <ItemStyle Wrap="False" />
                                </asp:BoundField>
                                <asp:BoundField DataField="ProductNameShow" HeaderText="Product Name">
                                    <ItemStyle HorizontalAlign="Left" Wrap="False" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Unit" HeaderText="Unit">
                                    <ItemStyle HorizontalAlign="Left" />
                                </asp:BoundField>
                            </Columns>
                        </asp:GridView>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btSearchId" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="btSearchName" EventName="Click" />
                    </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hidSupplier" runat="server" />
    <asp:HiddenField ID="ctrlProductId" runat="server" />
    <asp:HiddenField ID="ctrlProductName" runat="server" />
    <asp:HiddenField ID="ctrlUnit" runat="server" />
    <asp:HiddenField ID="ctrlUnitCost" runat="server" />
    <asp:HiddenField ID="ctrlAmount" runat="server" />
    <asp:HiddenField ID="hidAmount" runat="server" />
    <asp:HiddenField ID="hidProductSpec" runat="server" />
    <asp:HiddenField ID="hidDateOrder" runat="server" />
    <asp:HiddenField ID="hidSproduct" runat="server" />
    <asp:HiddenField ID="hidPacking" runat="server" />
    <asp:HiddenField ID="hidChkSpec" runat="server" />
    <asp:HiddenField ID="hidProductStd" runat="server" />
    </form>
</body>
</html>
