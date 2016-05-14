<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchasingSelectPR.aspx.vb"
    Inherits="PurchaseLocal.PurchasingSelectPR" %>

<%@ Import Namespace="System.Data" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Select P/R</title>
    <style>
        <!
        -- INPUT
        {
            font-family: MS Sans Serif;
            font-size: 8pt;
            cursor: hand;
        }
        TABLE
        {
            font-family: MS Sans Serif;
            font-size: 8pt;
        }
        BODY
        {
            font-family: MS Sans Serif;
            font-size: 8pt;
        }
        A
        {
            text-decoration: none;
        }
        A:hover
        {
            text-decoration: Underline;
        }
        .BG0
        {
            background-color: #ECFFF5;
        }
        .BG1
        {
            background-color: #E6F2EB;
        }
        .BGR0
        {
            background-color: #FFECEC;
        }
        .BGR1
        {
            background-color: #F4F0F0;
        }
        .BGY0
        {
            background-color: #FFFFEA;
        }
        .BGY1
        {
            background-color: #F2F1E6;
        }
        -- ></style>
</head>
<body>
    <form id="form1" runat="server">
    <table border="0" bgcolor="#800000" width="100%" cellspacing="1">
        <tr>
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Purchase Order</strong></big></big></em></font>
            </td>
            <td align="right">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td bgcolor="#808000">
                <font color="#00FFFF">&nbsp;Mode :
                    <asp:Label ID="lblPRMode" runat="server"></asp:Label>
                </font>
            </td>
            <td bgcolor="#808000" align="right">
                <asp:Button ID="btMode" runat="server" Text=" Add from P/R " Style='cursor: hand;
                    font-family: MS Sans Serif, Tahoma; font-size: xx-small' />
            </td>
        </tr>
    </table>
    <div>
        <div>
            <table border="1" style="color: #800000" width="100%" bordercolorlight="#6FB4BB"
                cellpadding="2" cellspacing="0">
                <tr style="background-color: #BDDBDD; color: #330066">
                    <th width="2%" nowrap>
                        Select
                    </th>
                    <th width="10%" nowrap>
                        P/R No.
                    </th>
                    <th width="10%" nowrap>
                        Date
                    </th>
                    <th width="10%" nowrap>
                        Request By
                    </th>
                    <th width="5%" nowrap>
                        Division
                    </th>
                    <th width="38%" nowrap>
                        Detail
                    </th>
                    <th width="10%" nowrap>
                        Quantity
                    </th>
                    <th width="5%" nowrap>
                        Unit
                    </th>
                    <th width="10%" nowrap>
                        Acknowledge By
                    </th>
                </tr>
                <%
                    Dim PRNO As String = String.Empty
                    Dim count As Integer = 0
                    Dim sWarn As String = String.Empty
                
                    For Each row As DataRow In _TablePRSelectedPR.Rows
                        If PRNO <> row("PRNO") Then
                            count += 1
                %>
                <tr class="BG<%=sWarn%><%=Count mod 2%>">
                    <td align="center" nowrap>
                        <input type="checkbox" name="seleted" value='<%=row("PRNO")%>|<%=row("ItemNo") %>' />
                    </td>
                    <td align="center" nowrap>
                        <a href="../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%=row("PRNO")%>">
                            <%=row("PRNO")%></a>
                    </td>
                    <td align="center" nowrap>
                        <%=PurchaseLocal.Utility.FDate(row("RequestDate"))%>
                        &nbsp;
                    </td>
                    <td nowrap align="center">
                        <%=row("RequestBy")%>
                    </td>
                    <td align="center" nowrap>
                        <%=row("Division")%>
                    </td>
                    <td align="left" nowrap>
                    <%  'Modify 20140625 ถ้าเป็นแบบเก่า ProductID จะเป็น ProductID ตัวคุม มี - ซึ่งเราจะไม่แสดง ProductName
                            If row("ProductID").ToString.Contains("-") Then
                                Response.Write(row("Detail") & " " & row("Brand") & " " & row("Capacity") & " " & row("Model") & " " & row("Size") & " " & row("Material") & " " & row("Color"))
                        Else
                            Response.Write(row("ProductName") & " " & row("Detail") & " " & row("Brand") & " " & row("Capacity") & " " & row("Model") & " " & row("Size") & " " & row("Material") & " " & row("Color"))
                            End If
                     %>                         
                    </td>
                    <td align="Right" nowrap>
                        <%=row("Quantity")%>
                    </td>
                    <td align="center">
                        <%=row("Unit")%>&nbsp;
                    </td>
                    <td align="center">
                        <%=PurchaseLocal.Utility.PureName(row("AcknowledgeBy").ToString)%>&nbsp;
                    </td>
                    <%  PRNO = row("PRNO")%>
                </tr>
                <%
                Else%>
                <tr class="BG<%=sWarn%><%=Count mod 2%>">
                    <td align="center" nowrap>
                        <input type="checkbox" name="seleted" value='<%=row("PRNO")%>|<%=row("ItemNo") %>' />
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td align="left" nowrap>
                         <%  'Modify 20140625 ถ้าเป็นแบบเก่า ProductID จะเป็น ProductID ตัวคุม มี - ซึ่งเราจะไม่แสดง ProductName
                            If row("ProductID").ToString.Contains("-") Then
                                Response.Write(row("Detail") & " " & row("Brand") & " " & row("Capacity") & " " & row("Model") & " " & row("Size") & " " & row("Material") & " " & row("Color"))
                        Else
                            Response.Write(row("ProductName") & " " & row("Detail") & " " & row("Brand") & " " & row("Capacity") & " " & row("Model") & " " & row("Size") & " " & row("Material") & " " & row("Color"))
                            End If
                     %> 
                    </td>
                    <td align="Right" nowrap>
                        <%=row("Quantity")%>
                    </td>
                    <td align="center" nowrap>
                        <%=row("Unit")%>&nbsp;
                    </td>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                <%  End If
                Next%>
            </table>
        </div>
        <asp:HiddenField ID="hidPOID" runat="server" />
        <asp:HiddenField ID="hidRID" runat="server" />
        <asp:HiddenField ID="hidAction" runat="server" />
    </div>
    </form>
</body>
</html>
