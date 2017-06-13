<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Products/Template.Master" CodeBehind="ProductView.aspx.vb" Inherits="PurchaseLocal.ProductView" %>
 
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript" >
    function callme(oFile,oTextBox) {
        document.getElementById(oTextBox).value = oFile.value;
    }
</script> 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPHButton" runat="server">
                 <asp:HiddenField ID="HbtMode" runat="server" /><table border = "0" cellpadding="0" cellspacing="0" width="400" ><tr>
                 <td><asp:Button ID="btShowLot" runat="server" Text=" Lot "  
                            CssClass="ACTION_BUTTON_LightBlue"     /></td>
                    <td><asp:Button ID="btList" runat="server" Text=" List "  
                            CssClass="ACTION_BUTTON_LightBlue"     /></td>
                    <td width="130">Product ID :        
                        </td>
                    <td><asp:TextBox ID="txtProductID" runat="server" Width="100px"></asp:TextBox>
                            </td><td>
    <asp:Button ID="btFind" runat="server" Text=" Find "  CssClass="ACTION_BUTTON_MID"   /></td></tr> </table>                   
          
                
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPHButton2" runat="server">
        <asp:Button ID="btActive" runat="server" Text=" Active "  CssClass="ACTION_BUTTON_GREEN"  Visible="false"  />&nbsp;&nbsp;
        <asp:Button ID="btInactive" runat="server" Text=" InActive "  CssClass="ACTION_BUTTON_Orange"   Visible="false"  />&nbsp;&nbsp;
        <asp:Button ID="btAdd" runat="server" Text=" Add "  CssClass="ACTION_BUTTON_MID" Visible="false"   />&nbsp;&nbsp;              
        <asp:Button ID="btEdit" runat="server" Text=" Edit "  CssClass="ACTION_BUTTON_MID" Visible="false"   />
                </asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="CPHBody" runat="server">

    <table border="0" cellspacing="0" cellpadding="3" width="100%" style="color: rgb(0,0,128);  font-weight: bold; font-size:small " >
         <tr>
            <td  width="20%" valign="top"  align="right">
                Level 1 :&nbsp;&nbsp;
            </td>
            <td  width="80%" class="ArBlack12B"> 
                         <asp:Literal ID="litL1_Name" runat="server"></asp:Literal>
                </td>
        </tr>
        <tr>
            <td  width="20%" valign="top" align="right">
                Level 2 :&nbsp;&nbsp;
            </td>
            <td  width="80%"  class="ArBlack12B">
                 <asp:Literal ID="litL2_Name" runat="server"></asp:Literal>                        
             </td>
        </tr>
        <tr>
            <td  width="20%" valign="top" align="right">
                Level 3 :&nbsp;&nbsp;
            </td>
            <td  width="80%"  class="ArBlack12B">
                 <asp:Literal ID="litL3_Name" runat="server"></asp:Literal> 
                </td>
        </tr>     
        <tr>
            <td  width="20%" valign="middle" align="right" > 
                Product ID:&nbsp;
            </td>
            <td  width="80%" valign="top"  class="ArBlue12B" >
                   <asp:Literal ID="litProductID" runat="server"></asp:Literal>
            </td>
        </tr>  
        </table>

        
        <table border="0" cellspacing="0" cellpadding="5" width="100%" style="color: rgb(0,0,128);  font-weight: bold; font-size:small " >
        <tr>
          <td  valign="top" align="right"  width="20%">Product Name : </td>
          <td   class="ArBlue12B">                        
              <asp:Literal ID="litProductName" runat="server"></asp:Literal>
          </td>
        </tr>
        <tr>
          <td  valign="top" align="right">Model/Serial No. :</td>
          <td  > <table border="0" cellpadding="0" cellspacing="0" >
                <tr>
                <td width ="250" class="ArBlack12B"><asp:Literal ID="litModel" runat="server"></asp:Literal> </td>
                <td> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                <td width="90" align="right"> Material :&nbsp;</td>
                <td class="ArBlack12B"><asp:Literal ID="litMaterial" runat="server"></asp:Literal></td> 
                 </tr>
                </table>
          </td>
        </tr>
         <tr>
          <td  valign="top" align="right"> Size :</td>
          <td  >
               <table border="0" cellpadding="0" cellspacing="0" >
                <tr>
                <td width ="250" class="ArBlack12B"><asp:Literal ID="litSize" runat="server"></asp:Literal></td>
                <td> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                <td width="90" align="right"> Color :&nbsp;</td>
                <td class="ArBlack12B"><asp:Literal ID="litColor" runat="server"></asp:Literal></td> 
                 </tr>
                </table>            
          </td>
        </tr>        
        
      	<tr>
          <td  valign="top" align="right">Capacity :  </td>
          <td  >
                <table border="0" cellpadding="0" cellspacing="0" >
                <tr>
                <td width ="250" class="ArBlack12B"><asp:Literal ID="litCapacity" runat="server"></asp:Literal> </td>
                <td> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                <td width="90" align="right"> Brand :&nbsp;</td>
                <td class="ArBlack12B"><asp:Literal ID="litBrand" runat="server"></asp:Literal></td> 
                 </tr>
                </table>  
         </td>
        </tr>               
      	<tr>
          <td  valign="top" align="right">Product Group :  </td>
          <td  class="ArBlue12B"><asp:Literal ID="litProductGroupID" runat="server"></asp:Literal> : <asp:Literal ID="litProductGroupName" runat="server"></asp:Literal></td>
        </tr>         
     	<tr>
          <td  valign="top" align="right">อะไหล่ที่ใช้ทดแทนกันได้ :  </td>
          <td  class="ArBlue12B"> <asp:Literal ID="litProductInsteadID" runat="server"></asp:Literal> : <asp:Literal ID="litProductInsteadName" runat="server"></asp:Literal>                     
         </td>
        </tr>                         
          <tr>
            <td  width="20%" valign="top">
                <div align="right">
                    <p>
                Unit:&nbsp;
            </td>
            <td  width="80%" class="ArBlack12B"><asp:Literal ID="litUnit" runat="server"></asp:Literal></td>
        </tr>
        <tr>
            <td nowrap width="20%" valign="top">
                <div align="right">
                    <p>
                Stock:&nbsp;
            </td>
            <td nowrap width="80%" class="ArBlack12B">
                 Min : <asp:Literal ID="litStockMin" runat="server"></asp:Literal>&nbsp;&nbsp;&nbsp;  
                 Max : <asp:Literal ID="litStockMax" runat="server"></asp:Literal>
            </td>
        </tr>
        <tr>
            <td  width="20%" valign="top">
                <div align="right">
                    <p>
                Brochure:&nbsp;
            </td>
            <td  width="80%" align="left">                
                <table border="0" cellpadding="0" cellspacing="0" >
                <tr>
                <td width ="250" class="ArBlack12B"><asp:Literal ID="litBrochure" runat="server"></asp:Literal></td>
                <td> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                <td width="90" align="right"> Specification:&nbsp;</td>
                <td class="ArBlack12B"><asp:Literal ID="litSpecification" runat="server"></asp:Literal></td> 
                 </tr>
                </table>  
            </td>
        </tr>
        <tr>
            <td  width="20%" align="right" >
                Picture 1:&nbsp;
            </td>
            <td  width="80%">                
               <table border="0" cellpadding="0" cellspacing="0" >
                <tr>
                <td width ="250" class="ArBlack12B" ><asp:Literal ID="litPicture1" runat="server"></asp:Literal></td>
                <td> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                <td  width="90" align="right" >  Health Safety:&nbsp;</td>
                <td class="ArBlack12B"><asp:Literal ID="litHealthSafety" runat="server"></asp:Literal></td> 
                 </tr>
                </table>  
            </td>
        </tr>
        <tr>
            <td  width="20%" align="right" >
                Picture 2:&nbsp;
            </td>
            <td  width="80%">                
                <table border="0" cellpadding="0" cellspacing="0" >
                <tr>
                <td  width ="250" class="ArBlack12B"><asp:Literal ID="litPicture2" runat="server"></asp:Literal></td>
                <td> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                <td  width="90" align="right"> TechnicalData:&nbsp;</td>
                <td class="ArBlack12B"><asp:Literal ID="litTechnicalData" runat="server"></asp:Literal></td> 
                 </tr>
                </table>  
                
            </td>
        </tr>
        <tr>
            <td  width="20%" align="right">
                Picture 3:&nbsp;
            </td>
            <td  width="80%" class="ArBlack12B"><asp:Literal ID="litPicture3" runat="server"></asp:Literal></td>
        </tr>       
        <tr>
            <td  width="20%" valign="top" align="right">
                Supplier 1:&nbsp;
            </td>
            <td  width="80%" class="ArBlack12B">
                <asp:Literal ID="litSupplierID1" runat="server"></asp:Literal> : <asp:Literal ID="litSupplierName1" runat="server"></asp:Literal>
            </td>
        </tr>
        <tr>
            <td  width="20%" valign="top" align="right">
                Supplier 2:&nbsp;
            </td>
            <td  width="80%" class="ArBlack12B">
               <asp:Literal ID="litSupplierID2" runat="server"></asp:Literal> : <asp:Literal ID="litSupplierName2" runat="server"></asp:Literal>
            </td>
        </tr>       
        <tr>
            <td  width="20%" valign="top" align="right">
                KPI :
            </td>
            <td  width="80%" class="ArBlack12B">
               <asp:Literal ID="litKPIDays" runat="server"></asp:Literal>
                &nbsp;Day&nbsp;
            </td>
        </tr>
		 <tr>
            <td  width="20%" valign="top" align="right">
                Category :
            </td>
            <td  width="80%" class="ArBlack12B">
                <asp:Literal ID="litCategoryName" runat="server"></asp:Literal>                
            </td>
        </tr>
		 <tr>
            <td  width="20%" valign="top" align="right">
                Price :
            </td>
            <td  width="80%" class="ArBlack12B"> 
              <asp:Literal ID="litPriceApprove" runat="server"></asp:Literal>
            </td>
        </tr>
        <tr>
            <td  width="20%" valign="top" >
                <div align="right">
                    <p>
                Packing:&nbsp;
            </td>
            <td  width="80%"class="ArBlack12B">                
               <asp:Literal ID="litPack" runat="server"></asp:Literal>
            </td>
        </tr>        
        <tr>
            <td  width="20%" valign="top" align="right">
                Purchase Officer :
            </td>
            <td  width="80%" class="ArBlack12B"> 
                <asp:Literal ID="litPurchaseOfficer" runat="server"></asp:Literal>
            </td>
        </tr>        
        <tr>
            <td  width="20%" valign="top">
                <div align="right">
                    <p>
                Description:&nbsp;
            </td>
            <td  width="80%" class="ArBlack12B">
                &nbsp;<asp:Literal ID="litDescription" runat="server"></asp:Literal>
            </td>
        </tr>
        <tr>
            <td  width="20%" valign="top">
                <div align="right">
                    <p>
                TarriffCodeNo:&nbsp;
            </td>
            <td  width="80%" class="ArBlack12B"><asp:Literal ID="litTarriffNo" runat="server"></asp:Literal></td>
        </tr>
        <tr>
            <td  width="20%" valign="top">
                <div align="right">
                    <p>
                TarriffDescription:&nbsp;
            </td>
            <td  width="80%" class="ArBlack12B"><asp:Literal ID="litTarriffDescription" runat="server"></asp:Literal></td>
        </tr>
        <tr>
            <td  width="20%" valign="top" >
                <div align="right">
                    <p>
                        TarriffDescription&nbsp;(Thai):&nbsp;
                
            </td>
            <td  width="80%" class="ArBlack12B"> <asp:Literal ID="litThaiTarriffDescription" runat="server"></asp:Literal>                   
            </td>
        </tr>
        <tr>
            <td  width="20%" valign="top" >
                <div align="right">
                    <p>
                ImportDutyRate:&nbsp;
            </td>
            <td  width="80%" class="ArBlack12B"><asp:Literal ID="litImportDutyRate" runat="server"></asp:Literal> % </td>
        </tr>
        <tr>
            <td  width="20%" valign="top">
                <div align="right">
                    <p>
               Exp.:&nbsp;
            </td>
            <td  width="80%"  class="ArBlack12B"><asp:Literal ID="litExpDay" runat="server"></asp:Literal> Day
            </td>
        </tr>
        
        <tr>
            <td  width="20%" valign="top" align="right">                 
                ContractPrice:&nbsp;
            </td>
            <td  width="80%"  class="ArBlack12B">
                <asp:Literal ID="litContractPrice" runat="server"></asp:Literal>                
                Currency:&nbsp;
                <asp:Literal ID="litContractCurrency" runat="server"></asp:Literal>
            </td>
        </tr>
        <tr>
            <td  width="20%" valign="top" align="right">                
                AccountCode:&nbsp;
            </td>
            <td  width="80%"  class="ArBlack12B"><asp:Literal ID="litAccCode" runat="server"></asp:Literal></td>
        </tr>


    </table>
<br />

<table border="0" cellpadding="0" cellspacing="0" width="100%" >
<tr>
<td align="right"  >
<!-- SHow Log -->
    <asp:Repeater ID="rptLog" runat="server">
    <HeaderTemplate>
    <table width="400" border="0" cellspacing="0" cellpadding="3"  align="right"   >
    </HeaderTemplate>
    <ItemTemplate>
                    <tr>
                     <td class="ArGray12B" align="right" > <%#Eval("ActionText")%>  :</td>
                     <td class="ArGray12"><%#Eval("UserName")%></td>
                    <td class="ArGray12B">on</td>
                    <td class="ArGray12" >[<%#Eval("DateOccur")%>]</td>
                    </tr>   
    </ItemTemplate>
    <FooterTemplate>
    </table>     
    </FooterTemplate>    
    </asp:Repeater>
<!-- END SHow Log -->
</td>
</tr>
<tr>
<td>
<!-- SHow Supplier -->
    <asp:Repeater ID="rptSupplierList" runat="server">
    <HeaderTemplate >
        <table width="100%" border="0" cellspacing="1" cellpadding="1">
    <tr style="background-color: #820000; color: #FFFFFF">
        <th>
            Supplier
        </th>
    </tr>    
    </HeaderTemplate>
    <ItemTemplate >
    <tr><td class="ArGray12BWithLine"><%#PurchaseLocal.clsWebUtility.GenSupplierLink(Eval("SupplierID").ToString, Eval("SupplierName").ToString, True)%></td></tr>
    </ItemTemplate>
    <FooterTemplate>
    </table>
    </FooterTemplate>
    </asp:Repeater>
<!-- END SHow Supplier -->
</td>
</tr>
</table>


                     
 
    
</asp:Content>
