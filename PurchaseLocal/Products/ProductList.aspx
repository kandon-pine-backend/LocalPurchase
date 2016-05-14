<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Products/Template.Master" CodeBehind="ProductList.aspx.vb" Inherits="PurchaseLocal.ProductList" %>
 
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<script type="text/javascript" >
    function callme(oFile,oTextBox) {
        document.getElementById(oTextBox).value = oFile.value;
    }
</script> 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPHButton" runat="server">
                 <table border = "0" cellpadding="0" cellspacing="0" width="300" ><tr>
                    <td><asp:HiddenField ID="HbtMode" runat="server" /></td>
                    <td width="130">Product Name :        
                        </td>
                    <td><asp:TextBox ID="txtProductName" runat="server" Width="100px"></asp:TextBox>
                            </td><td>
    <asp:Button ID="btFind" runat="server" Text=" Find "  CssClass="ACTION_BUTTON_MID"   /></td></tr> </table> 
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPHButton2" runat="server">
  

        &nbsp;&nbsp;
        &nbsp;&nbsp;
        <asp:Button ID="btAdd" runat="server" Text=" Add New "  CssClass="ACTION_BUTTON_MID"   />&nbsp;&nbsp;              
                </asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="CPHBody" runat="server">
  <asp:Literal ID="litTableHTML" runat="server"></asp:Literal>     
  
                       <br /><br /> <a href="ProductNameCompareSTO.aspx" class="ArGray12B">Compare PIM <-> STO PINE </a>
</asp:Content>
