<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopupLot.aspx.vb"
    Inherits="PurchaseLocal.PopupLot" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Popup Product</title>    
    <script language="javascript" type="text/jscript">
        /*productid,companyname, whid,  ctrllotid, ctrllotsupplier, ctrlunit*/
        function SetContent(ctrllotid, lotid_val, ctrllotsupplier, lotsupplier_val, ctrlquantity, ctrlquantity_val, ctrlunit, unit_val) {
            window.opener.document.getElementById("" + ctrllotid + "").value = lotid_val;
            window.opener.document.getElementById("" + ctrllotsupplier + "").value = lotsupplier_val;
            window.opener.document.getElementById("" + ctrlquantity + "").value = document.getElementById("" + ctrlquantity_val + "").value;
            window.opener.document.getElementById("" + ctrlunit + "").value = unit_val;
            window.close();
            return false;
        }
        function MaxMin(c, max, min) {
            if (c.value > max) c.value = max;
            if (c.value < min) c.value = min;
        }
    </script>
<style>
<!--
INPUT {font-family: MS Sans Serif; font-size: 8pt; cursor:hand}
TABLE {font-family: MS Sans Serif; font-size: 8pt}
BODY {font-family: MS Sans Serif; font-size: 8pt}
A {text-decoration: none}
A:hover {text-decoration: Underline}
.CAPTION { font-weight: bold; font-size: 1.5em; color: #330066; }
.HEAD { background-color: #FF9DFF; color: #660066; }
.BODY0 { background-color: #E8FAFF; }
.BODY1 { background-color: #F9FEFF; }
.BODY { background-color: #E8FAFF; color: #330099; border-collapse: collapse; }
.NUMBER { text-align: right; }
-->
</style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table width="100%">
	<tr class="CAPTION">	    
		<td><asp:Literal ID="litProductID" runat="server"></asp:Literal> - 
		    <asp:Literal ID="litProductName" runat="server"></asp:Literal>
		</td>
		<td align="right"><asp:Literal ID="litCompanyName" runat="server"></asp:Literal>&nbsp;&nbsp;&nbsp;&nbsp;</td>
		<td align="right">
            <asp:Literal ID="litWHID" runat="server"></asp:Literal> - <asp:Literal ID="litWHName" runat="server"></asp:Literal>
		</td>
	</tr>
    </table>
 <table width="100%" border="1" cellpadding="2" class="BODY">
  <tr class="HEAD">
    <th>Status</th>
	<th>LotID</th>
    <th>Lot<br>Shipment</th>
    <th>Lot<br>Supplier</th>
    <th>Date<br>InStock</th>
    <th>Supplier</th>
    <th>Amount<br>InStock</th>
    <th>Unit</th>
    <th>Amount<br>to draw</th>
    <th>&nbsp;</th>
  </tr>
     <asp:Literal ID="litTrs" runat="server"></asp:Literal>
</table>
    
     
     
    <asp:HiddenField ID="hidProductID" runat="server" />
    <asp:HiddenField ID="hidWHID" runat="server" />
    <asp:HiddenField ID="ctrlUnit" runat="server" />
    <asp:HiddenField ID="ctrlLotSupplier" runat="server" />
    <asp:HiddenField ID="ctrlLotID" runat="server" />    
    <asp:HiddenField ID="ctrlQuantity" runat="server" />
    <asp:HiddenField ID="hidCompanyID" runat="server" />        
    </form>
</body>
</html>
