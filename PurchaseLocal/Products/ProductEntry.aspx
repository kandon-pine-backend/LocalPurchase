<%@ Page Title="" Language="vb" EnableEventValidation="false"  AutoEventWireup="false" MasterPageFile="~/Products/Template.Master" CodeBehind="ProductEntry.aspx.vb" Inherits="PurchaseLocal.ProductEntry" %>
 
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript" >
    function callme(oFile,oTextBox) {
        document.getElementById(oTextBox).value = oFile.value;
    }
</script> 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPHButton" runat="server">
    <asp:Button ID="btSaveEdit" runat="server" Text="Save Edit"  CssClass="ACTION_BUTTON_MID" Visible="false"  />&nbsp; <asp:Button ID="btSave" runat="server" Text="  Save  "  CssClass="ACTION_BUTTON_MID"  Visible="false"  />&nbsp; <asp:Button ID="btCancel" runat="server" Text=" Cancel "  CssClass="ACTION_BUTTON_MID"   />&nbsp;
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPHButton2" runat="server">
                <asp:HiddenField ID="HProductID" runat="server" /><asp:HiddenField ID="HbtMode" runat="server" />                            
                </asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="CPHBody" runat="server">
   <font style="color:Red; text-align :center;" ><asp:Literal ID="litErrorMsg" runat="server"></asp:Literal></font> 
    <table border="0" cellspacing="0" cellpadding="3" width="100%" style="color: rgb(0,0,128);  font-weight: bold; font-size:small " >
         <tr>
            <td nowrap width="20%" valign="top"  align="right">
                Level 1 :&nbsp;&nbsp;
            </td>
            <td nowrap width="80%"> 
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                               &nbsp;<asp:DropDownList ID="ddlProductLevel1" runat="server" Width="250px" AutoPostBack="True"></asp:DropDownList>  1 Digit : <font color='#339966'><asp:Literal ID="litL1_ID" runat="server"></asp:Literal></font>&nbsp;&nbsp;<asp:Literal ID="litL1_Name" runat="server"></asp:Literal>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel1"   EventName="SelectedIndexChanged" />                                                                
                            </Triggers>
                           </asp:UpdatePanel>
                </td>
        </tr>
        <tr>
            <td nowrap width="20%" valign="top" align="right">
                Level 2 :&nbsp;&nbsp;
            </td>
            <td nowrap width="80%">
                        <asp:UpdatePanel ID="UP_L2" runat="server">
                            <ContentTemplate>
                            &nbsp;<asp:DropDownList ID="ddlProductLevel2" runat="server" Width="250px" AutoPostBack="True"></asp:DropDownList>                
                            1 Digit : <font color='#339966'><asp:Literal ID="litL2_ID" runat="server"></asp:Literal></font>&nbsp;&nbsp;<asp:Literal ID="litL2_Name" runat="server"></asp:Literal>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel2"   EventName="SelectedIndexChanged" />
                                                                
                            </Triggers>
                        </asp:UpdatePanel>
                        
             </td>
        </tr>
        <tr>
            <td nowrap width="20%" valign="top" align="right">
                Level 3 :&nbsp;&nbsp;
            </td>
            <td nowrap width="80%">
                <asp:UpdatePanel ID="Up_L3" runat="server">
                            <ContentTemplate>
                                 &nbsp;<asp:DropDownList ID="ddlProductLevel3" runat="server" Width="250px" AutoPostBack="True"></asp:DropDownList>
                3 Digit : <font color='#339966'><asp:Literal ID="litL3_ID" runat="server"></asp:Literal></font>&nbsp;&nbsp;
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel2"   EventName="SelectedIndexChanged" />                                                                
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel3"   EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                </td>
        </tr>                
        <tr>
            <td nowrap width="20%" valign="top" align="right">
                Running Number :&nbsp;&nbsp;
            </td>
            <td nowrap width="80%"><asp:UpdatePanel ID="UP_L4" runat="server">
                            <ContentTemplate>
                                 <font color='#339966'><asp:Literal ID="litL4_ID" runat="server"></asp:Literal></font>&nbsp;&nbsp;
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel1"   EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel2"   EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel3"   EventName="SelectedIndexChanged" />                                                                  
                            </Triggers>
                        </asp:UpdatePanel></td>
        </tr>
        <tr>
            <td nowrap width="20%" valign="middle" align="right"> 
                Product ID:&nbsp;
            </td>
            <td nowrap width="80%" valign="top">
                    <asp:UpdatePanel ID="UP_PID" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtProductID" runat="server" Width="100px"></asp:TextBox>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel1"   EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel2"   EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel3"   EventName="SelectedIndexChanged" />                                
                            </Triggers>
                        </asp:UpdatePanel>
            </td>
        </tr>  
        </table>

        
        <table border="0" cellspacing="0" cellpadding="5" width="100%" style="color: rgb(0,0,128);  font-weight: bold; font-size:small " >
        <tr>
          <td nowrap valign="top" align="right" nowrap width="20%" >Product Name : </td>
          <td nowrap>                        
                        <asp:UpdatePanel ID="UpPName" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtProductName" runat="server" Width="370px"></asp:TextBox>
                            </ContentTemplate>
                            <Triggers>                                
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel3"   EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
          </td>
        </tr>
        <tr>
          <td nowrap valign="top" align="right">Model/Serial No. : </td>
          <td nowrap class="ArGray11"><asp:TextBox ID="txtModel" runat="server" Width="370px"></asp:TextBox>***แบบอุปกรณ์ หรือวัสดุ / หมายเลขประจำเครื่อง </td>
        </tr>         
        <tr>
          <td nowrap valign="top" align="right">Size : </td>
          <td nowrap class="ArGray11"><asp:TextBox ID="txtSize" runat="server" Width="370px"></asp:TextBox></td>
        </tr>           
        <tr>
          <td nowrap valign="top" align="right">Capacity :  </td>
          <td nowrap class="ArGray11"><asp:TextBox ID="txtCapacity" runat="server" 
                  Width="370px" EnableViewState="False"></asp:TextBox>***กำลังการผลิต แรงม้า แรงดัน </td>
        </tr>         
      	<tr>
          <td nowrap valign="top" align="right">Material :  </td>
          <td nowrap class="ArGray11"><asp:TextBox ID="txtMaterial" runat="server" 
                  Width="370px" EnableViewState="False"></asp:TextBox>***วัสดุ เช่น (เหล็ก , พลาสติก , PVC , ผ้าใบ )  </td>
        </tr>        
      	<tr>
          <td nowrap valign="top" align="right">Color :  </td>
          <td nowrap><asp:TextBox ID="txtColor" runat="server" Width="370px" 
                  EnableViewState="False"></asp:TextBox></td>
        </tr>          
        <tr>
          <td nowrap valign="top" align="right">Brand  : </td>
          <td nowrap class="ArGray11"><asp:TextBox ID="txtBrand" runat="server" Width="370px" 
                  EnableViewState="False"></asp:TextBox>***Brand ของสินค้า</td>
        </tr> 
      	<tr>
          <td nowrap valign="top" align="right">Product Group :  </td>
          <td nowrap>
                        <asp:UpdatePanel ID="UpGL1" runat="server">
                            <ContentTemplate>
                            <asp:DropDownList ID="ddlProductGroupIDL1" runat="server" Width="370px" AutoPostBack="True"></asp:DropDownList> Product ตัวคุม       
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel1"   EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel2"   EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel3"   EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                        </td>
        </tr>    
      	<tr>
          <td nowrap valign="top" align="right">Product Group :  </td>
          <td nowrap>
                            <asp:UpdatePanel ID="UpGL2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlProductGroupIDL2" runat="server" Width="370px" AutoPostBack="True"></asp:DropDownList>Product ตัวคุม
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel1"   EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel2"   EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel3"   EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
          </td>
        </tr>   
<tr>
          <td nowrap valign="top" align="right">Product Group ID :  </td>
          <td nowrap valign="top"><asp:UpdatePanel ID="UpProductGroup" runat="server">
                            <ContentTemplate>
                                 <font color="#339966"><asp:Literal ID="litProductGroupID" runat="server"></asp:Literal></font>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlProductGroupIDL1"   EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlProductGroupIDL2"   EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel1"   EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel2"   EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel3"   EventName="SelectedIndexChanged" />                                    
                            </Triggers>
                        </asp:UpdatePanel></td>
      </tr>          
     	<tr>
          <td nowrap valign="top" align="right">อะไหล่ที่ใช้ทดแทนกันได้ :  </td>
          <td nowrap>              
                          <asp:UpdatePanel ID="UP_ProductInstead" runat="server">
                            <ContentTemplate>
                            <asp:DropDownList ID="ddlProductInstead" runat="server" Width="370px"></asp:DropDownList>                  
                             (อะไหล่ที่เคยตั้งชื่อไว้แล้ว กรองมาจาก Level ที่3)<br>
(ชื่อ อะไหล่ที่เอามาให้เลือก เป็นการเอาข้อมูลอะไหล่ เช่น Name ,Brand ,Capacity,Model. ฯลฯ มาแสดงต่อกัน)
                            </ContentTemplate>
                            <Triggers>                                                               
                                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel3"    EventName="SelectedIndexChanged" />                                
                            </Triggers>
                        </asp:UpdatePanel>
         </td>
        </tr>                         
          <tr>
            <td nowrap width="20%" valign="top">
                <div align="right">
                    <p>
                Unit:&nbsp;
            </td>
            <td nowrap width="80%">
                <asp:DropDownList ID="ddlUnit" runat="server" Width="100px" > </asp:DropDownList>
            </td>
        </tr>
	    <tr>
            <td nowrap width="20%" valign="top">
                <div align="right">
                    <p>
                Stock:&nbsp;
            </td>
            <td nowrap width="80%">
                 Min : <asp:TextBox ID="txtStockMin" runat="server" Width="40px" 
                     style='text-align: center'>0</asp:TextBox> 
                 Max : <asp:TextBox ID="txtStockMax" runat="server" Width="40px" 
                     style='text-align: center'>0</asp:TextBox>
            </td>
        </tr>        
        <tr>
            <td nowrap width="20%" valign="top">
                <div align="right">
                    <p>
                Brochure:&nbsp;
            </td>
            <td nowrap width="80%" align="left">                
                <table border="0" cellpadding="0" cellspacing="0" >
                <tr>
                <td><asp:TextBox ID="txtBrochure" runat="server" Width="270px" style='text-align:right'></asp:TextBox><asp:FileUpload ID="fuBrochure" runat="server" Width="80px"   style='text-align: right'/> </td>
                <td> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                <td width="90" align="right"> Specification:&nbsp;</td>
                <td><asp:TextBox ID="txtSpecification" runat="server" Width="270px" style='text-align:right'></asp:TextBox><asp:FileUpload ID="fuSpecification" runat="server" Width="80px" /> </td> 
                 </tr>
                </table>  
            </td>
        </tr>
        <tr>
            <td nowrap width="20%" align="right">
                Picture 1:&nbsp;
            </td>
            <td nowrap width="80%">                
               <table border="0" cellpadding="0" cellspacing="0" >
                <tr>
                <td><asp:TextBox ID="txtPicture1" runat="server" Width="270px" style='text-align:right'></asp:TextBox><asp:FileUpload ID="fuPicture1" runat="server" Width="80px" /> </td>
                <td> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                <td  width="90" align="right">  Health Safety:&nbsp;</td>
                <td><asp:TextBox ID="txtHealthSafety" runat="server" Width="270px" style='text-align:right'></asp:TextBox><asp:FileUpload ID="fuHealthSafety" runat="server" Width="80px" /> </td> 
                 </tr>
                </table>  
            </td>
        </tr>
        <tr>
            <td nowrap width="20%" align="right">
                Picture 2:&nbsp;
            </td>
            <td nowrap width="80%">                
                <table border="0" cellpadding="0" cellspacing="0" >
                <tr>
                <td><asp:TextBox ID="txtPicture2" runat="server" Width="270px" style='text-align:right'></asp:TextBox><asp:FileUpload ID="fuPicture2" runat="server" Width="80px" /></td>
                <td> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                <td  width="90" align="right"> TechnicalData:&nbsp;</td>
                <td><asp:TextBox ID="txtTechnicalData" runat="server" Width="270px" style='text-align:right'></asp:TextBox><asp:FileUpload ID="fuTechnicalData" runat="server" Width="80px" /></td> 
                 </tr>
                </table>  
                
            </td>
        </tr>
        <tr>
            <td nowrap width="20%" align="right">
                Picture 3:&nbsp;
            </td>
            <td nowrap width="80%">
                <asp:TextBox ID="txtPicture3" runat="server" Width="270px" style='text-align:right'></asp:TextBox><asp:FileUpload ID="fuPicture3" runat="server" Width="80px" />
            </td>
        </tr>       
        <tr>
            <td nowrap width="20%" valign="top" align="right">
                Supplier 1:&nbsp;
            </td>
            <td nowrap width="80%">
                <asp:DropDownList ID="ddlSupplierID1" runat="server" Width = "370" 
                    EnableViewState="False"></asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td nowrap width="20%" valign="top" align="right">
                Supplier 2:&nbsp;
            </td>
            <td nowrap width="80%">
               <asp:DropDownList ID="ddlSupplierID2" runat="server" Width = "370" 
                    EnableViewState="False"></asp:DropDownList>
            </td>
        </tr>       
        <tr>
            <td nowrap width="20%" valign="top" align="right">
                KPI :
            </td>
            <td nowrap width="80%">
               <asp:TextBox ID="txtKPIDays" runat="server" Width="30px" style='text-align: right'>0</asp:TextBox>  
                &nbsp;Day&nbsp;
            </td>
        </tr>
		 <tr>
            <td nowrap width="20%" valign="top" align="right">
                Category :
            </td>
            <td nowrap width="80%">
                <asp:UpdatePanel ID="UpCate" runat="server">
                <ContentTemplate >
                <asp:DropDownList ID="ddlCategory" runat="server" Width="200px"></asp:DropDownList>
                </ContentTemplate>
                <Triggers>
                <asp:AsyncPostBackTrigger ControlID="ddlProductLevel1"   EventName="SelectedIndexChanged" />                                                                                                
                </Triggers>
                </asp:UpdatePanel>
                
            </td>
        </tr>
		 <tr>
            <td nowrap width="20%" valign="top" align="right">
                Price :
            </td>
            <td nowrap width="80%"> 
                <asp:TextBox ID="txtPriceApprove" runat="server" style="text-align: right" 
                    Width="130"> </asp:TextBox> 
            </td>
        </tr>
        <tr>
            <td nowrap width="20%" valign="top">
                <div align="right">
                    <p>
                Packing:&nbsp;
            </td>
            <td nowrap width="80%">                
               <asp:DropDownList ID="ddlPack" runat="server"  Width="200px"></asp:DropDownList>
            </td>
        </tr>        
        <tr>
            <td nowrap width="20%" valign="top" align="right">
                Purchase Officer :
            </td>
            <td nowrap width="80%"> 
                <asp:DropDownList ID="ddlPurchaseOfficer" runat="server" Width="200px"></asp:DropDownList>
            </td>
        </tr>        
        <tr>
            <td nowrap width="20%" valign="top">
                <div align="right">
                    <p>
                Description:&nbsp;
            </td>
            <td nowrap width="80%">
                &nbsp;<asp:TextBox ID="txtDescription" runat="server" Rows="3" TextMode="MultiLine" 
                    Width="420px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td nowrap width="20%" valign="top">
                <div align="right">
                    <p>
                TarriffCodeNo:&nbsp;
            </td>
            <td nowrap width="80%"><asp:TextBox ID="txtTarriffNo" runat="server" 
                    onblur='javascript:this.value=this.value.toUpperCase()' Width="80" 
                    EnableViewState="False" ></asp:TextBox>           
            </td>
        </tr>
        <tr>
            <td nowrap width="20%" valign="top">
                <div align="right">
                    <p>
                TarriffDescription:&nbsp;
            </td>
            <td nowrap width="80%">                 
                <asp:TextBox ID="txtTarriffDescription" runat="server" Rows="3" TextMode="MultiLine" 
                    Width="420px" EnableViewState="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td nowrap width="20%" valign="top">
                <div align="right">
                    <p>
                        TarriffDescription&nbsp;<br>
                (Thai):&nbsp;
            </td>
            <td nowrap width="80%"> 
                <asp:TextBox ID="txtThaiTarriffDescription" runat="server" Rows="3" TextMode="MultiLine" 
                    Width="420px" EnableViewState="False"></asp:TextBox>                    
            </td>
        </tr>
        <tr>
            <td nowrap width="20%" valign="top">
                <div align="right">
                    <p>
                ImportDutyRate:&nbsp;
            </td>
            <td nowrap width="80%">
                 <asp:TextBox  ID="txtImportDutyRate" runat="server"  Width="80" 
                     style='text-align: right' EnableViewState="False"  >0</asp:TextBox>           
                %
            </td>
        </tr>
        <tr>
            <td nowrap width="20%" valign="top">
                <div align="right">
                    <p>
               Exp.:&nbsp;
            </td>
            <td nowrap width="80%">
                
                 <asp:TextBox ID="txtExpDay" runat="server" Width="30px" 
                     style='text-align: right' EnableViewState="False">0</asp:TextBox>&nbsp; 
                Day
            </td>
        </tr>
        
        <tr>
            <td nowrap width="20%" valign="top">
                <div align="right">
                    <p>
                ContractPrice:&nbsp;
            </td>
            <td nowrap width="80%">
                <asp:TextBox ID="txtContractPrice" runat="server" style="text-align: right" 
                    Width="130" EnableViewState="False">0</asp:TextBox>&nbsp;
                Currency:&nbsp;
                <asp:TextBox ID="txtContractCurrency" runat="server" style="text-align: right" 
                    Width="130" EnableViewState="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td nowrap width="20%" valign="top">
                <div align="right">
                    <p>
                AccountCode:&nbsp;
            </td>
            <td nowrap width="80%">
                <asp:TextBox ID="txtAccCode" runat="server" style="text-align: right" 
                    Width="130" EnableViewState="False"></asp:TextBox> 
            </td>
        </tr>


    </table>
</asp:Content>
