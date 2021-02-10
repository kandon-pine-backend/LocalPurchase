<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ReceivePending.aspx.vb" Inherits="PurchaseLocal.ReceivePending" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=windows-874">
    <title>Purchasing List</title>
    <style>
        <! -- INPUT {
            font-family: Tahoma;
            font-size: 9pt;
            cursor: pointer;
        }

        TABLE {
            font-family: Tahoma;
            font-size: 9pt;
        }

        BODY {
            font-family: Tahoma;
            font-size: 9pt;
        }

        A {
            text-decoration: none;
        }

            A:hover {
                text-decoration: Underline;
            }

        -- >
    </style>
</head>
<body topmargin="0" leftmargin="0" background="images/Back2.jpg">
    <form id="form1" runat="server">
        <table border="0" width="100%" cellspacing="0" cellpadding="1">
            <tr bgcolor="#800000">
                <td>
                    <font color="#FFFF00"><em><big><big><strong>&nbsp;Receiving&nbsp;</strong></big></big></em></font>
                </td>
                <td align="right">
                    <font color="#FFFF00">Search Supplier Name : </font>
                    <asp:TextBox ID="txtSupplier" runat="server"></asp:TextBox>
                    <asp:Button ID="btFind" runat="server" Text=" Find " Style="font-family: Tahoma; font-size: 9pt" />
                </td>
            </tr>
            <tr bgcolor="#808000">
                <td align="left">
                    <font color="#00FFFF">&nbsp;Mode : List
                    Check Document</font>
                </td>
                <td align="right">&nbsp;</td>
            </tr>
        </table>

        <div style="margin-top: 20px">
            <table border="1" style="color: rgb(0,0,128)" width="100%" bordercolorlight="Olive"
                bordercolordark="Maroon" cellpadding="1" cellspacing="1">
                <tr style="background-color: rgb(0,128,128); color: rgb(255,255,0)">
                    <th>Receive ID.</th>
                    <th width="5%" nowrap>
                        <asp:LinkButton ID="btSort" runat="server" Text="P.ID" ForeColor="Yellow"></asp:LinkButton>
                    </th>
                    <th width="9%" nowrap>Date Order
                    </th>
                    <th width="30%" nowrap>SupplerName
                    </th>
                    <th width="10%">Purchase Officer
                    </th>
                    <th width="8%" nowrap>Receive Date
                    </th>
                    <th width="5%" nowrap>Invoice No.
                    </th>
                    <th nowrap>Lot Shipment
                    </th>
                    <th nowrap>Receive By
                    </th>                   
                </tr>
                <asp:Repeater ID="repDetail" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td>
                                <%#Eval("ReceiveID") %>
                            </td>
                            <td nowrap>
                                <a href="PurchasingReceiveView.aspx?btMode=View&cFind=<%#Eval("PurchaseID") %>&RID=<%#Eval("RevisionID") %>">
                                    <%=PurchaseLocal.DBConnection.poCompany%><%#Eval("PurchaseID") %>&nbsp;R.<%#Eval("RevisionID") %></a>
                            </td>
                            <td nowrap align="center">
                                <%#CDate(Eval("DateOrder")).ToString("dd MMM yyyy")%>
                            </td>
                            <td nowrap>
                                <a href="../Entry/SupplierView.asp?btMove=Find&amp;cFind= <%#Eval("SupplierID")%>">
                                    <%#Eval("SupplierName")%>&nbsp; </a>
                            </td>
                            <td>
                                <%#Left(Eval("PurchaseOfficer"), InStr(Eval("PurchaseOfficer"), " "))%>
                            </td>
                            <td nowrap align="center">
                                <%#CDate(Eval("ReceiveDate")).ToString("dd MMM yyyy")%>
                            </td>
                            <td>
                                <%#Eval("INVNO")%>&nbsp;
                            </td>
                            <td>
                                <%#Eval("LotShipment") %>
                            </td>
                            <td>
                                <%#PureName(Eval("ReceiveBy"))%> 
                            </td>                        
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </table>
        </div>
    </form>
</body>
</html>
