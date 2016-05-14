<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Template.Master" CodeBehind="ProductsEntry.aspx.vb" Inherits="Stock.ProductsEntry" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
    <ajax:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TextBox1">
    </ajax:CalendarExtender>
</asp:Content>
