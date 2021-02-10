<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopupSupplier.aspx.vb"
    Inherits="PurchaseLocal.PopupSupplier" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Popup Supplier</title>
    <link href="css/MoveLight.css" rel="stylesheet" type="text/css" />

    <script language="javascript" type="text/javascript">
        function SetContent(sid, sname, txtsid, txtsname, contact, tel, txtcontact, txttel) {
            parent.document.getElementById("" + txtsid + "").value = sid;
            parent.document.getElementById("" + txtsname + "").value = sname;
            parent.document.getElementById("" + txtcontact + "").value = contact;
            parent.document.getElementById("" + txttel + "").value = tel;
            parent.closepopup();
            return false;
        }
        function refreshSub(ctrl) {
            document.getElementById(ctrl).click();
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
    <div style="width: 540px">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:Button ID="btSearchId" runat="server" Style="display: none" />
        <asp:Button ID="btSearchName" runat="server" Style="display: none" />
        <asp:Button ID="btSearchContact" runat="server" Style="display: none" />
        <table style="width: 530px">
            <tr>
                <td width="50%" align="right">
                    <strong><small>Supplier ID :</small></strong>
                </td>
                <td align='left'>
                    <asp:TextBox ID="txtSupplierID" runat="server" onkeyup="refreshSub('btSearchId')" Width="80%"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td width="50%" align="right">
                    <strong><small>Supplier Name:</small></strong>
                </td>
                <td align='left'>
                    <asp:TextBox ID="txtSupplierName" runat="server" Width="80%" onkeyup="refreshSub('btSearchName')"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td width="50%" align="right">
                    <strong><small>Contact Name:</small></strong>
                </td>
                <td align='left'>
                    <asp:TextBox ID="txtContact" runat="server" Width="80%" onkeyup="refreshSub('btSearchContact')"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td colspan='2' align='center'>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:GridView ID="Supplier" runat="server" AutoGenerateColumns="False" CssClass="tbDetail1">
                                <Columns>
                                    <asp:BoundField DataField="SupplierID" HeaderText="Supplier ID">
                                        <HeaderStyle Width="20%" Wrap="False" />
                                        <ItemStyle Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="SupplierName" HeaderText="Supplier Name">
                                        <ItemStyle HorizontalAlign="Left" Wrap="False" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Contact1" HeaderText="Contact1" ItemStyle-CssClass=""
                                        HeaderStyle-CssClass="HIDECOLUMNSGRID">
                                        <HeaderStyle CssClass="HIDECOLUMNSGRID" />
                                        <ItemStyle CssClass="HIDECOLUMNSGRID" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Tel" HeaderText="Tel" ItemStyle-CssClass="HIDECOLUMNSGRID"
                                        HeaderStyle-CssClass="HIDECOLUMNSGRID">
                                        <HeaderStyle CssClass="HIDECOLUMNSGRID" />
                                        <ItemStyle CssClass="HIDECOLUMNSGRID" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Fax" HeaderText="Fax" ItemStyle-CssClass="HIDECOLUMNSGRID"
                                        HeaderStyle-CssClass="HIDECOLUMNSGRID">
                                        <HeaderStyle CssClass="HIDECOLUMNSGRID" />
                                        <ItemStyle CssClass="HIDECOLUMNSGRID" />
                                    </asp:BoundField>                                   
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btSearchId" EventName="Click" />
                            <asp:AsyncPostBackTrigger ControlID="btSearchName" EventName="Click" />
                            <asp:AsyncPostBackTrigger ControlID="btSearchContact" EventName="Click" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
    </div>
    <asp:HiddenField ID="hidCtrlId" runat="server" />
    <asp:HiddenField ID="hidCtrlName" runat="server" />
    <asp:HiddenField ID="hidCtrlContact" runat="server" />
    <asp:HiddenField ID="hidCtrlTel" runat="server" />
    <asp:HiddenField ID="hidCtrlFax" runat="server" />
    </form>
</body>
</html>
