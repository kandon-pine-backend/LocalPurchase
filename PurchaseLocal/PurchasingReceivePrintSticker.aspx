<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchasingReceivePrintSticker.aspx.vb" Inherits="PurchaseLocal.PurchasingReceivePrintSticker" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
            <asp:HiddenField ID="hidPOID" runat="server" />
    <asp:HiddenField ID="hidRID" runat="server" />
    <asp:HiddenField ID="hidMode" runat="server" />
        <asp:HiddenField ID="hidReceiveID" runat="server" />
    <div>
    
        <asp:Button ID="btBack" runat="server" Text="ย้อนกลับ" />
    <table width="100%" border="0" cellspacing="1">
                                            <tbody><tr>
                                                <th>
                                                    No.
                                                </th>
                                                <th>
                                                    Description
                                                </th>
                                                <th>
                                                    Quantity
                                                </th>
                                                <th>
                                                    Unit
                                                </th>
                                                <th>
                                                    Pack
                                                </th>
                                                <th>
                                                    Unit Price
                                                </th>
                                                <th>
                                                    Discount
                                                </th>
                                                <th>
                                                    Amount
                                                </th>
                                                
                                                <th class="Label1" style="text-align: center;">
                                                    Category of Asset
                                                </th>
                                            </tr>
                                    
                                        <tr class="tbDetail0">
                                            <td align="center" valign="middle" rowspan="2">
                                                <span id="repeaterProduct_ctl01_lblNo">1</span>
                                                <input name="repeaterProduct$ctl01$hidNo" id="repeaterProduct_ctl01_hidNo" type="hidden" value="1">
                                            </td>
                                            <td nowrap="" rowspan="2">
                                                <input name="repeaterProduct$ctl01$hidProductId" id="repeaterProduct_ctl01_hidProductId" type="hidden" value="5507002116">
                                                <a href="Products/ProductView.aspx?productid=5507002116">
                                                    <span id="repeaterProduct_ctl01_lblProduct">ถุงเคลือบพลาสติก 20x30˜ 11x11เส้น 800ดีเนียร์</span></a>
                                                <br>
                                                <span id="repeaterProduct_ctl01_lblSProductName" style="border-width: 0px 0px 1px; border-style: none none dotted; border-color: currentColor currentColor black; background-color: transparent;">กระสอบพลาสติกสานชนิดเคลือบนอก 21"X26" เส้นทอ 11+11</span>
                                            </td>
                                            <td style="text-align: right;">
                                                <span id="repeaterProduct_ctl01_lblTotalQty">3,196.00</span>
                                            </td>
                                            <td style="text-align: center;">
                                                <span id="repeaterProduct_ctl01_lblPUnit">PCS</span>
                                            </td>
                                            <td style="text-align: center;">                                               
                                                <span id="repeaterProduct_ctl01_lblPack"></span>
                                            </td>
                                            <td style="text-align: right;">
                                                <span id="repeaterProduct_ctl01_lblPUnitCost">7.50</span>
                                            </td>
                                            <td style="text-align: right; vertical-align: top;" rowspan="2">
                                                <span id="repeaterProduct_ctl01_lblDiscount">0.00</span>
                                            </td>
                                            <td style="text-align: right;">
                                                <span id="repeaterProduct_ctl01_lblAmount">23,970.00</span>
                                            </td>
                                            
                                            <td class="Label1" style="text-align: center; vertical-align: top;" rowspan="2">
                                                <span id="repeaterProduct_ctl01_lblAsset">Consumable</span>
                                                <input name="repeaterProduct$ctl01$hidAsset" id="repeaterProduct_ctl01_hidAsset" type="hidden" value="C">
                                            </td>
                                        </tr>
                                        <tr class="tbDetail0">
                                            <td colspan="4">
                                                Note :<span id="repeaterProduct_ctl01_lblNote" style="border-width: 0px 0px 1px; border-style: none none dotted; border-color: currentColor currentColor black; background-color: transparent;">พิมพ์ HIGH CARBON FERRO CHROME 1 หน้า บิดข้าง</span><br>
                                            </td>
                                            <td>
                                                <a href="../WebPurchaseRequest/PRView.aspx?btMove=Find&amp;cFind=PP55-04-0103">
                                                    PP55-04-0103</a>
                                                <input name="repeaterProduct$ctl01$HidPRNO" id="repeaterProduct_ctl01_HidPRNO" type="hidden" value="PP55-04-0103">
                                                <input name="repeaterProduct$ctl01$hidItemNo" id="repeaterProduct_ctl01_hidItemNo" type="hidden" value="2">
                                            </td>
                                            
                                        </tr>
                                    
                                        <tr class="tbDetail1">
                                            <td align="center" valign="middle" rowspan="2">
                                                <span id="repeaterProduct_ctl02_lblNo">2</span>
                                                <input name="repeaterProduct$ctl02$hidNo" id="repeaterProduct_ctl02_hidNo" type="hidden" value="2">
                                            </td>
                                            <td nowrap="" rowspan="2">
                                                <input name="repeaterProduct$ctl02$hidProductId" id="repeaterProduct_ctl02_hidProductId" type="hidden" value="5507002116">
                                                <a href="Products/ProductView.aspx?productid=5507002116">
                                                    <span id="repeaterProduct_ctl02_lblProduct">ถุงเคลือบพลาสติก 20x30˜ 11x11เส้น 800ดีเนียร์</span></a>
                                                <br>
                                                <span id="repeaterProduct_ctl02_lblSProductName" style="border-width: 0px 0px 1px; border-style: none none dotted; border-color: currentColor currentColor black; background-color: transparent;">กระสอบพลาสติกสานชนิดเคลือบนอก 21"X26" เส้นทอ 11+11</span>
                                            </td>
                                            <td style="text-align: right;">
                                                <span id="repeaterProduct_ctl02_lblTotalQty">8,255.00</span>
                                            </td>
                                            <td style="text-align: center;">
                                                <span id="repeaterProduct_ctl02_lblPUnit">PCS</span>
                                            </td>
                                            <td style="text-align: center;">                                                
                                                <span id="repeaterProduct_ctl02_lblPack"></span>
                                            </td>
                                            <td style="text-align: right;">
                                                <span id="repeaterProduct_ctl02_lblPUnitCost">7.50</span>
                                            </td>
                                            <td style="text-align: right; vertical-align: top;" rowspan="2">
                                                <span id="repeaterProduct_ctl02_lblDiscount">0.00</span>
                                            </td>
                                            <td style="text-align: right;">
                                                <span id="repeaterProduct_ctl02_lblAmount">61,912.50</span>
                                            </td>
                                            
                                            <td class="Label1" style="text-align: center; vertical-align: top;" rowspan="2">
                                                <span id="repeaterProduct_ctl02_lblAsset">Consumable</span>
                                                <input name="repeaterProduct$ctl02$hidAsset" id="repeaterProduct_ctl02_hidAsset" type="hidden" value="C">
                                            </td>
                                        </tr>
                                        <tr class="tbDetail1">
                                            <td colspan="4">
                                                Note :<span id="repeaterProduct_ctl02_lblNote" style="border-width: 0px 0px 1px; border-style: none none dotted; border-color: currentColor currentColor black; background-color: transparent;">FERRO SILICON al 0.5// 1 หน้า บิดข้าง บรรจุ 25 Kgs</span>
                                            </td>
                                            <td>
                                                <a href="../WebPurchaseRequest/PRView.aspx?btMove=Find&amp;cFind=PP55-09-0030">
                                                    PP55-09-0030</a>
                                                <input name="repeaterProduct$ctl02$HidPRNO" id="repeaterProduct_ctl02_HidPRNO" type="hidden" value="PP55-09-0030">
                                                <input name="repeaterProduct$ctl02$hidItemNo" id="repeaterProduct_ctl02_hidItemNo" type="hidden" value="3">
                                            </td>
                                            
                                        </tr>
                                    
                                        <tr class="tbDetail0">
                                            <td align="center" valign="middle" rowspan="2">
                                                <span id="repeaterProduct_ctl03_lblNo">3</span>
                                                <input name="repeaterProduct$ctl03$hidNo" id="repeaterProduct_ctl03_hidNo" type="hidden" value="3">
                                            </td>
                                            <td nowrap="" rowspan="2">
                                                <input name="repeaterProduct$ctl03$hidProductId" id="repeaterProduct_ctl03_hidProductId" type="hidden" value="5507002116">
                                                <a href="Products/ProductView.aspx?productid=5507002116">
                                                    <span id="repeaterProduct_ctl03_lblProduct">ถุงเคลือบพลาสติก 20x30˜ 11x11เส้น 800ดีเนียร์</span></a>
                                                <br>
                                                <span id="repeaterProduct_ctl03_lblSProductName" style="border-width: 0px 0px 1px; border-style: none none dotted; border-color: currentColor currentColor black; background-color: transparent;">กระสอบพลาสติกสานชนิดเคลือบนอก 21"X26" เส้นทอ 11+11</span>
                                            </td>
                                            <td style="text-align: right;">
                                                <span id="repeaterProduct_ctl03_lblTotalQty">3,100.00</span>
                                            </td>
                                            <td style="text-align: center;">
                                                <span id="repeaterProduct_ctl03_lblPUnit">PCS</span>
                                            </td>
                                            <td style="text-align: center;">                                               
                                                <span id="repeaterProduct_ctl03_lblPack"></span>
                                            </td>
                                            <td style="text-align: right;">
                                                <span id="repeaterProduct_ctl03_lblPUnitCost">7.50</span>
                                            </td>
                                            <td style="text-align: right; vertical-align: top;" rowspan="2">
                                                <span id="repeaterProduct_ctl03_lblDiscount">0.00</span>
                                            </td>
                                            <td style="text-align: right;">
                                                <span id="repeaterProduct_ctl03_lblAmount">23,250.00</span>
                                            </td>
                                            
                                            <td class="Label1" style="text-align: center; vertical-align: top;" rowspan="2">
                                                <span id="repeaterProduct_ctl03_lblAsset">Consumable</span>
                                                <input name="repeaterProduct$ctl03$hidAsset" id="repeaterProduct_ctl03_hidAsset" type="hidden" value="C">
                                            </td>
                                        </tr>
                                        <tr class="tbDetail0">
                                            <td colspan="4">
                                                Note :<span id="repeaterProduct_ctl03_lblNote" style="border-width: 0px 0px 1px; border-style: none none dotted; border-color: currentColor currentColor black; background-color: transparent;">พิมพ์ FERRO SILICON al 1.5// 1  หน้า บิดข้าง บรรจุ 25 Kgs</span><br>
                                            </td>
                                            <td>
                                                <a href="../WebPurchaseRequest/PRView.aspx?btMove=Find&amp;cFind=PP55-09-0030">
                                                    PP55-09-0030</a>
                                                <input name="repeaterProduct$ctl03$HidPRNO" id="repeaterProduct_ctl03_HidPRNO" type="hidden" value="PP55-09-0030">
                                                <input name="repeaterProduct$ctl03$hidItemNo" id="repeaterProduct_ctl03_hidItemNo" type="hidden" value="4">
                                            </td>
                                            
                                        </tr>
                                    
                                        </tbody></table>
    </div>
    </form>
</body>
</html>
