<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="DocumentReceive.aspx.vb" Inherits="PurchaseLocal.DocumentReceive" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Document</title>
    <link href="../css/DefaultRawMAt.css" rel="stylesheet" />
    <link href="../css/DefaultRawMAtPrint.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <table id="row4" width="750" border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td class="ArGray14B" align='center'>Page :
                <asp:DataPager ID="DataPager1" runat="server" PagedControlID="ListView1" PageSize="4">
                    <Fields>
                        <asp:NumericPagerField />
                    </Fields>
                </asp:DataPager>
                </td>
            </tr>
        </table>
        <div>
            <table width="750" border="0" cellspacing="0" cellpadding="0">
                <tr>
                    <td align="center">
                        <img src="../images/HeaderIncomingProducts.gif" style="width: 718px; height: 75px" />
                    </td>
                </tr>
                <tr class="ArBlack12">
                    <td>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr>
                                <td width="122" nowrap>NAME OF SUPPLIER :
                                </td>
                                <td width="300" style="text-decoration: underline;" class="ArBlack12B">
                                    <asp:Literal ID="litSupplierName" runat="server"></asp:Literal>
                                </td>
                                <td valign="top" class="ArGray14B" nowrap>
                                    <label>
                                        <asp:RadioButton ID="radin" runat="server" GroupName='Puchase' Text="ในประเทศ" />
                                    </label>
                                </td>
                                <td valign="top" class="ArGray14B" nowrap>
                                    <label>
                                        <asp:RadioButton ID="raout" runat="server" GroupName='Puchase' Text="ต่างประเทศ" />
                                    </label>
                                </td>
                                <td valign="top" nowrap class="ArGray14B" nowrap>
                                    <input type="checkbox" name="chkDamage" id="chkDamage" style="border-style: none; color: white; background-color: White; padding: 0em; width: 1.6em; height: 22px;" />สินค้าเสียหาย
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td class="ArBlack12">
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr>
                                <td width="80">INVOICE NO:
                                </td>
                                <td style="text-decoration: underline;" width="250" class="ArBlack14B">
                                    <asp:Literal ID="litInvNo" runat="server"></asp:Literal>
                                </td>
                                <td width="120">LOT SHIPMENT NO.
                                </td>
                                <td style="text-decoration: underline;" class="ArBlack14B">
                                    <asp:Literal ID="litLotShipment" runat="server"></asp:Literal>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:ListView ID="ListView1" runat="server">
                            <LayoutTemplate>
                                <table id="itemPlaceholderContainer" width="100%" border="1" cellspacing="0" cellpadding="3">
                                    <tr class="ArBlack12B">
                                        <td width="180" align="center" nowrap="nowrap">ชื่อสินค้า
                                        </td>
                                        <td align="center">จำนวนตาม อินวอยซ์
                                        </td>
                                        <td align="center">จำนวนที่นับได้จริง
                                        </td>
                                        <td align="center">การบรรจุ
                                        </td>
                                        <td align="center">ผลการตรวจเช็ค นน./จำนวน
                                        </td>
                                        <td align="center">ค่าเฉลี่ย ของน้ำหนัก จากการสุ่มตรวจ
                                        </td>
                                        <td>Location
                                        </td>
                                        <td>Warehouse
                                        </td>
                                        <td>CERTIFICATE
                                        </td>
                                        <td nowrap align='center'>ประเภท<br />
                                            ความเสียหาย
                                        </td>
                                        <td align='center'>จำนวน<br />
                                            ความเสียหาย
                                        </td>
                                    </tr>
                                    <tr runat="server" runat="server" id="itemPlaceholder">
                                    </tr>
                                </table>
                            </LayoutTemplate>
                            <ItemTemplate>
                                <tr class="ArBlack12">
                                    <td>&nbsp;<asp:HiddenField ID="HProductName" runat="server" Value='<%# Eval("SProductName") %>' />
                                        <asp:Literal ID="litProductName" runat="server"></asp:Literal>
                                    </td>
                                    <td align='right'>&nbsp;<asp:Literal ID="litQtyInvNo" runat="server" Text='<%#Eval("Quantity1") %>'></asp:Literal>
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td>&nbsp;<asp:Literal ID="Literal1" runat="server" Text='<%#Eval("Packing") %>'></asp:Literal>
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan='12'>
                                        <asp:ListView ID="ListView2" runat="server">
                                            <LayoutTemplate>
                                                <%-- <table width="100%" id="itemPlaceholderContainer" border='1'>--%>
                                                <tr runat="server" id="itemPlaceholder">
                                                </tr>
                                                <%-- </table>--%>
                                            </LayoutTemplate>
                                            <ItemTemplate>
                                                <tr>
                                                    <td width="175px">Lot Supplier :&nbsp;
                                                    </td>
                                                    <td width="55px">&nbsp;
                                                    </td>
                                                    <td width="53px">&nbsp;
                                                    </td>
                                                    <td>&nbsp;
                                                    </td>
                                                    <td>&nbsp;
                                                    </td>
                                                    <td>&nbsp;
                                                    </td>
                                                    <td>&nbsp;
                                                    </td>
                                                    <td>&nbsp;
                                                    </td>
                                                    <td align='center'>
                                                        <label>
                                                            <input type="checkbox" name="checkbox" id="checkbox" style="border-style: none; color: white; background-color: White; padding: 0em; width: 3em; height: 2em;" />
                                                        </label>
                                                    </td>
                                                    <td>&nbsp;
                                                    </td>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                        </asp:ListView>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:ListView>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table width="100%" border="1" cellspacing="0" cellpadding="0">
                            <tr>
                                <td>
                                    <br />
                                    <table width="100%" border="0" cellspacing="2" cellpadding="0" style="font-size: 12px">
                                        <tr>
                                            <td>เวลาที่รถเข้า.................. เวลารถตู้คอนเทนเนอร์ออก.................. เวลาที่เริ่มโหลดสินค้า
                                        ……………………… เวลาที่สิ้นสุดการโหลดสินค้า …………….………
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>พนักงานที่ทำการรับสินค้าเข้า ……………………… พนักงานที่ขับรถโฟล์คลิฟท์ ……………………….…พนักงานเกี่ยวหูเบ้า/ช่วยลง….………..……………..
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>โกดังที่รับสินค้าเข้า ....................................................พื้นที่บริเวณที่จัดเก็บสินค้าเข้า
                                        ................................... พื้นที่วางสินค้าชั่วคราวบริเวณ.............................
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>ทะเบียนรถที่เข้ามาส่งสินค้า 1)........................... เลขตู้...............................................ทะเบียนรถที่เข้ามาส่งสินค้า
                                        2).............................. เลขตู้.........................
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>ทะเบียนรถที่เข้ามาส่งสินค้า 3)........................... เลขตู้...............................................ทะเบียนรถที่เข้ามาส่งสินค้า
                                        4).............................. เลขตู้.........................
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>วันที่รับของเข้า ….….…../....…..…/……...... วันที่ตรวจนับสินค้า …........./..…....…/……......
                                        ผู้ตรวจนับสินค้า …………………………......…...…..……............
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td class="ArBlack12B">
                        <table width="100%" border="0" cellpadding="0" cellspacing="0">
                            <tr>
                                <td align="left">Page :
                                <asp:Literal ID="litCurrentPage" runat="server"></asp:Literal>
                                    of
                                <asp:Literal ID="litTotalPage" runat="server"></asp:Literal>
                                </td>
                                <td align="right">F-OP-01-R4
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
        <asp:HiddenField ID="hidPurchaseID" runat="server" />
    </form>
</body>
</html>
