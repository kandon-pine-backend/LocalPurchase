<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="StoreChkStockFinalView.aspx.vb" Inherits="PurchaseLocal.StoreChkStockFinalView" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
   <title>Check Stock</title>
    <script src="script/jquery-1.4.4.min.js" type="text/javascript"></script>
    <script src="script/jquery-ui-1.8.10.custom.min.js" type="text/javascript"></script>
    <link href="css/dataentry.css" rel="stylesheet" type="text/css" />
    <link href="css/MoveLight.css" rel="stylesheet" type="text/css" />    
    <script type="text/javascript" language="javascript">
    function convertEnterToTab() {
      if(event.keyCode==13) {
        event.keyCode = 9;
      }
    }         
    //if(!confirm('Are you sure you want to delete LotID : " & .LotID & " ?')) return false;
    function confirmDel(lotid){
        if (confirm("Are you sure you want to delete LotID : " + lotid +  " ?")) {            
            return true;
        } else {
            return false;
        }    
      }
      
      // onmouseover ="this.className='MOVERHIGHLIGHT2'" onmouseout ="this.className='MOVERNORMAL'"    
  </script> 
</head>
<body>
    <form id="form1" runat="server">
    <table border="0" bgcolor="#800000" width="100%" cellspacing="1">
        <tr>
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Check Stock&nbsp;</strong></big></big></em></font>
            </td>
            <td style="text-align: right;">
                 <asp:Button ID="btBack" runat="server" CssClass="ACTION_BUTTON_MID" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text="<< Back " />
                 &nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="btComplete" runat="server"  CssClass="ACTION_BUTTON_GREEN"                    
                    Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" 
                    Text=" Complete " Visible="False" />&nbsp;&nbsp;
                 &nbsp;&nbsp;<asp:Button ID="btReCal" runat="server"  CssClass="ACTION_BUTTON_Plum" Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" Text=" Re Cal. " Visible="False" />
                 &nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="btPrintPreview" runat="server" CssClass="ACTION_BUTTON_MID" 
                    Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" 
                    Text="Print Check List " /> &nbsp;&nbsp;</td>
        </tr>
        <tr>
            <td bgcolor="#808000">
                <font color="#00FFFF">&nbsp;Mode : Entry</font>
            </td>
            <td align="right" bgcolor="#808000">
            <table  border="0" cellpadding="0" cellspacing="0" width="100%">
            <tr>
            <td align="right"></td>
            <td align="right" Width="50"></td>
            <td align="right" >
                <asp:Button ID="btEdit" runat="server"   CssClass="ACTION_BUTTON_MID"                   
                    Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" 
                    Text=" Edit " Visible="False" />&nbsp;&nbsp; 
                <asp:Button ID="btSave" runat="server"  CssClass="ACTION_BUTTON_MID"                    
                    Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" 
                    Text=" Save " Visible="False" />&nbsp;&nbsp;</td>
            </tr>
            </table>
                                
            </td>
        </tr>
    </table>
    <div>
  <table width="100%" border="0" cellspacing="0" cellpadding="3"class="DETAIL_TABLE_NOWIDTH"  >
  <tr class='BG_LightRed2'>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold; '  width="120" >ID.&nbsp;</td>
    <td ><asp:Literal ID="litID" runat="server"></asp:Literal></td>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold'>No : &nbsp;</td>
    <td ><asp:Literal ID="litItemNo" runat="server"></asp:Literal></td>     
    <td >&nbsp;</td>
     <td width="20%"> </td>
  </tr>
  <tr class='BG_LightRed2'>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold'>Month : &nbsp;</td>
    <td ><asp:Literal ID="litMonth" runat="server"></asp:Literal></td>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold'>Year : &nbsp;</td>
    <td ><asp:Literal ID="litYear" runat="server"></asp:Literal></td>    
    <td >&nbsp;</td>
     <td ></td>
  </tr>  
   <tr class='BG_LightRed2'>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold; '>Detail : &nbsp;</td>
    <td colspan="5" ><asp:Literal ID="litDetail" runat="server"></asp:Literal></td>
  </tr>
  <tr class='BG_LightRed2'>
    <td align="right" class='BG_LightRed' style='color:#F33; font-weight:bold; '>Check Date.&nbsp;</td>
    <td ><asp:Literal ID="litChkDate" runat="server"></asp:Literal></td>
    <td >&nbsp;</td>
    <td >&nbsp;</td>      
    <td >&nbsp;</td>
     <td align="right">
         <asp:Button ID="btAddProduct" runat="server" 
                    CssClass="ACTION_BUTTON_MID" 
                    Style="font-family: MS Sans Serif, Tahoma;font-size: xx-small; cursor: hand;" 
                    Text=" Add Products" /></td>
  </tr>
</table> 
                                        
    <div align="left" class="ArRed12B" >
    <asp:Literal ID="litMsg" runat="server"></asp:Literal>
    </div>                             
                 
                                        
        <asp:Repeater ID="rptList" runat="server">
        <HeaderTemplate >
                                    <table id="checkStockTable" border="1" width="100%" cellspacing="0" cellpadding="0"    >
                                    <tbody>
                                         <tr>
                                           <th>No.</th>
                                           <th>Product Name</th>
                                           <th>Date In Stock</th>
                                           <th>WHID</th>
                                           <th>Shelf</th>
                                           <th>Min</th>
                                           <th>Max</th>
                                           <th>Lot ID</th>
                                           <th>Unit</th>
                                           <th>In Stock</th>
                                           <th>Check Stock</th>
                                           <th>Diff.</th>                                           
                                           <th>Adjust</th>
                                          </tr>
        </HeaderTemplate>
        <ItemTemplate>
        <tr>
                <td align='center'><asp:Literal ID="litNo" runat="server"></asp:Literal></td>
                <td >[<asp:Literal ID="litProductID" runat="server"></asp:Literal>] <asp:Literal ID="litProductNameShow" runat="server"></asp:Literal></td>
                <td align='center'><asp:Literal ID="litDateInStock" runat="server"></asp:Literal></td>
                <td align='center'><asp:Literal ID="litWHID" runat="server"></asp:Literal></td>
                <td align='center'><asp:Literal ID="litLocationID" runat="server"></asp:Literal></td>
                <td align='center'><asp:Literal ID="litStockMin" runat="server"></asp:Literal></td>
                <td align='center'><asp:Literal ID="litStockMax" runat="server"></asp:Literal></td>
                <td align='center'><asp:LinkButton ID="linkDelProductLot" runat="server"  ForeColor="Red"  >[X]</asp:LinkButton><asp:Literal ID="litLotID" runat="server"></asp:Literal></td>
                <td align='center'> <asp:Literal ID="litUnit" runat="server"></asp:Literal></td>
                <td align='right'> <asp:Literal ID="litQuantity" runat="server"></asp:Literal></td>
                <td align='center'><asp:Literal ID="litStockReal" runat="server"></asp:Literal><asp:TextBox ID="txtStockReal" runat="server" style="text-align:center" Width="80" onkeydown="convertEnterToTab();"></asp:TextBox></td>
                <td align='right'><asp:Literal ID="litDiff" runat="server"></asp:Literal></td>
                <td align='center'><asp:Literal ID="litAdjust" runat="server"></asp:Literal></td>
                </tr>  
        </ItemTemplate> 
        <FooterTemplate>
        </tbody>
        </table>
        </FooterTemplate> 
        </asp:Repeater>                 
    </div>
    <asp:HiddenField ID="HMode" runat="server" />
         <asp:HiddenField ID="HIsSaveLot" runat="server" />
         <asp:HiddenField ID="HIsChkComplete" runat="server" />
    <asp:HiddenField ID="HID" runat="server" />
    <asp:HiddenField ID="HItemNo" runat="server" />
    <font style="font-size:small; color:Blue; font-weight:bold;">&nbsp;ข้อแนะนำ :</font>
<ul style="margin: 5px 5px 5px 5px; font-size:small; color:Red;" >
  <li>&nbsp;&nbsp;1.: ต้องทำการ <b>Update Stock</b> หน้ารับเข้า-หน้าเบิกออก จากระบบต่างๆ  รวมทั้ง <b>Complete</b> หน้าจัด Shelf ให้เรียบร้อยก่อนที่จะกรอกจำนวนCheckStock.  </li>
  <li>&nbsp;&nbsp;2.: จำนวนสต๊อกที่เห็นจะเป็นจำนวน ณ วันที่ Check Stock (วันที่ ที่ระบุในช่อง Check Date.)</li>
  <li>&nbsp;&nbsp;3.: เมื่อกรอก ค่า Stock ที่ เช็คมาได้แล้ว ระบบจะบันทึกข้อมูล หน้านี้ไว้เลย และจะไม่สามารถกลับไปแก้  วันที่ Check Stock ได้ </li>
  <li>&nbsp;&nbsp;4.: ถ้ามีการไปปรับแก้ หน้ารับเข้า-หน้าเบิกออก หรือ หน้าจัด Shelf แล้วทำการ Update Stock หรือ Complete หลังจากที่กรอก จำนวน Check Stock ไปแล้วนั้น <br />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ให้มากดปุ่ม Re Cal. เพี่อปรับยอดในช่อง In Stock ใหม่</li>
  <li>&nbsp;&nbsp;5.: </li>
</ul>
<script>
  $('#checkStockTable tr').hover(function() {
                //alert('ov');
                    $(this).addClass('MOVERHIGHLIGHT2');
                }, function() {
                //alert('not');
                    $(this).removeClass('MOVERHIGHLIGHT2');
                });
</script>
    </form>
</body>
</html>
