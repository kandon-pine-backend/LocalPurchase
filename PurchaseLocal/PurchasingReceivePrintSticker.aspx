<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchasingReceivePrintSticker.aspx.vb" Inherits="PurchaseLocal.PurchasingReceivePrintSticker" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Print Sticker</title>
    <link href="css/dataentry.css" rel="stylesheet" type="text/css" />
    <link href="css/MoveLight.css" rel="stylesheet" type="text/css" />
    <script src="script/jquery-1.4.4.min.js" type="text/javascript"></script>
 
    <style>
 .column {
  float: left;
  width: 100%;
}        

        /* Create two equal columns that floats next to each other */
.left {
  width: 50%;
  text-align:left;
}

.right {
  width: 50%;
  text-align:right;
}
 
    </style>
</head>
<body>
    <form id="form1" runat="server">
            <asp:HiddenField ID="hidPOID" runat="server" />
            <asp:HiddenField ID="hidRID" runat="server" />
            <asp:HiddenField ID="hidMode" runat="server" />
            <asp:HiddenField ID="hidReceiveID" runat="server" />    
    <table style="width:100%">
        <tr>
            <td class="left"><asp:Button ID="btBack" runat="server" Text="<< Back" Height="40px" Width="100px" style="font-size:x-large" CssClass="ACTION_BUTTON_Plum" /></td>
            <td class="right"><asp:Button ID="btPrint" runat="server" Text="Print" Height="40px" Width="100px" style="font-size:x-large"  CssClass="ACTION_BUTTON_LightBlue" /></td>
        </tr>
    </table> 
   <div> 
      <asp:Repeater ID="rptReceive" runat="server">
                                                    <HeaderTemplate>
                                                        <table border="1" width="100%" cellspacing="0" cellpadding="2" style="border-color:#660066" class="TdBorderThinTop">
                                                            <tr>
                                                                <td class="BG_SoftRedB TdBorderThin" width="2%">No.</td>
                                                                <td class="BG_SoftRedB TdBorderThin" width="30%">Product Name</td>
                                                                <td class="BG_SoftRedB TdBorderThin" width="3%">LotID</td>
                                                                <td class="BG_SoftRedB TdBorderThin" width="10%" >LotSupplier</td>
                                                                <td class="BG_SoftRedB TdBorderThin" width="10%">Receive Qty</td>
                                                                <td class="BG_SoftRedB TdBorderThin" width="5%">Unit</td>  
                                                                <td class="BG_SoftRedB TdBorderThin" width="10%">Sticker(PCS)</td>
                                                            </tr>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tr id="tr" runat="server" >
                                                            <td valign="top" align="center"  class="TdBorderThin" >
                                                                <asp:Label ID="lblNo" runat="server" Text='<%#Eval("No") %>'></asp:Label>
                                                                <asp:HiddenField ID="hidNo" runat="server" Value='<%#Eval("No") %>' />
                                                            </td>
                                                            <td nowrap valign="top" class="TdBorderThin" >
                                                                <a href='../Entry/ProductView.asp?btMove=Find&cFind=<%#Eval("ProductID") %>'><asp:Label ID="lblProduct" runat="server" Text='<%#Eval("ProductName") %>'></asp:Label></a>
                                                                <asp:Label ID="lblSProductName" runat="server" Style="border-bottom: black 1px dotted;  border-left: 0px; border-top: 0px; border-right: 0px; background-color: Transparent;" Text='<%#Eval("SProductName") %>' ></asp:Label>                                                                                                                
                                                                <asp:HiddenField ID="hidItemNo" runat="server" Value='<%#Eval("ItemNO") %>' />
                                                            </td>
                                                            <td valign="top" align="right" class="TdBorderThin"  style="padding:0 0 0 0;" >
                                                                <asp:Literal ID="litLotID" runat="server"></asp:Literal>   
                                                            </td>
                                                            <td valign="top" align="center" class="TdBorderThin"  style="padding:0 0 0 0;" >
                                                                <asp:Literal ID="litLotSupplier" runat="server"></asp:Literal>   
                                                            </td>                                                                                               
                                                            <td valign="top" align="right" class="TdBorderThin" style="padding:0 5px 0 0; font-size:x-large">
                                                                <asp:Literal ID="litReceiveQuantity" runat="server" Text="9000"></asp:Literal>                                                     
                                                            </td> 
                                                            <td valign="top" class="TdBorderThin"  align="center">
                                                                <asp:Literal ID="lblPUnit" runat="server" ></asp:Literal>
                                                            </td>  
                                                            <td valign="top" class="TdBorderThin"  align="center">
                                                                <asp:TextBox ID="txtSticker" runat="server" Font-Size="X-Large" Width="100" Height="25" Text="10000" style="text-align: right"></asp:TextBox>
                                                                <asp:HiddenField ID="HProductName" runat="server" Value='' />
                                                                <asp:HiddenField ID="HLotSupplier" runat="server" Value='' />
                                                                <asp:HiddenField ID="HBarcodeCode" runat="server" Value='' />
                                                            </td>                                                                  
                                                        </tr>
                                                    </ItemTemplate> 
                                                    <FooterTemplate>
                                                        </table>
                                                    </FooterTemplate>
                                                </asp:Repeater>
    </div>
    </form>
</body>
</html>
