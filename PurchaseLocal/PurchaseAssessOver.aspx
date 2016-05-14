<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchaseAssessOver.aspx.vb"
    Inherits="PurchaseLocal.PurchaseAssessOver" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Purchasing Assessment Over With 7 Days</title>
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
            background-color: #EFF8F8;
        }
        .BG1
        {
            background-color: #F1F7F0;
        }
        .BGH
        {
            background-color: #C0DBBB;
        }
        -- ></style>
</head>
<body>
    <form id="form1" runat="server">
    <table border="0" width="100%" cellspacing="0" cellpadding="1">
        <tr bgcolor="#800000">
            <td>
                <font color="#FFFF00"><em><big><big><strong>&nbsp;Purchasing Assessment&nbsp;</strong></big></big></em></font>
            </td>
            <td align="right">
                <asp:Button ID="btPrev" runat="server" Text=" <- Prev " Style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small" />
                <asp:Button ID="btNext" runat="server" Text=" Next -> " Style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small" />
            </td>
        </tr>
        <tr bgcolor="#808000">
            <td align="left">
                <font color="#00FFFF">&nbsp;Mode :
                    <asp:Label ID="lblMode" runat="server"></asp:Label>
                </font>
            </td>
            <td align="right">
                <asp:Button ID="btSave" runat="server" Text=" Save " Style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small" />
                <input id="Reset1" type="reset" value="reset" style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small" />
                <input id="btCancel" type="button" value="cancel" style="font-family: MS Sans Serif, Tahoma;
                    font-size: xx-small; height: 21px;" onclick="window.location='Report/PurchaseAssessment.aspx?QMon=<%=Session("Month") %>&QYear=<%=Session("Year") %>'" />
            </td>
        </tr>
    </table>
    <div style="margin-top: 20px">
        <asp:Repeater ID="OrderingWith3Days" runat="server">
            <HeaderTemplate>
                <table border="1" style="color: rgb(0,0,128)" width="100%" bordercolorlight="#E5E5E5"
                    bordercolordark="#B0D8FF" cellpadding="1" cellspacing="0">
                    <caption style="text-align: left; font-size: larger; color: Blue">
                        <strong>Record PR For Spare part<br />
                            (Ordering within 3 days) </strong>
                    </caption>
                    <tr style="background-color: rgb(0,128,128); color: rgb(255,255,0)">
                        <th nowrap style="text-align: center">
                            PRDate
                        </th>
                        <th nowrap style="text-align: center">
                            P/R No.
                        </th>
                        <th nowrap style="text-align: center">
                            Request By
                        </th>
                        <th nowrap style="text-align: center">
                            Purpose
                        </th>
                        <th nowrap style="text-align: center">
                            Acknowledge By
                        </th>
                        <th nowrap style="text-align: center">
                            Acknowledge Date
                        </th>
                        <th nowrap style="text-align: center">
                            Timing for<br />
                            Acknowledge
                        </th>
                        <th nowrap style="text-align: center">
                            Appove By
                        </th>
                        <th nowrap style="text-align: center">
                            Approve Date
                        </th>
                        <th nowrap style="text-align: center">
                            Timing for
                            <br />
                            clear space
                        </th>
                        <th nowrap style="text-align: center">
                            Pass KPI
                        </th>
                        <th nowrap style="text-align: center">
                            Cause Late
                        </th>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr style="background-color: #EFF8F8" onmouseover="this.style.backgroundColor='#C0DBBB';"
                    onmouseout="this.style.backgroundColor='#EFF8F8';">
                    <td nowrap align='center'>
                        <asp:Label ID="lblPRDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("RequestDate")) %>'></asp:Label>
                    </td>
                    <td nowrap>
                      <a href ='/WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%#Eval("PRNo") %>' target="_blank"><asp:Label ID="lblPRNO" runat="server" Text='<%#Eval("PRNo") %>'></asp:Label></a>
                        <asp:HiddenField ID="hidPRNO" runat="server" Value='<%#Eval("PRNo") %>' />
                    </td>
                    <td align="center">
                        <asp:Label ID="lblRequestBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("RequestBy")) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="left">
                        <asp:Label ID="lblPurpose" runat="server" Text='<%#Eval("Purpose") %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblAckBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("AcknowledgeBy").Tostring()) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblAckDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("AcknowledgeDate").Tostring()) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblTimingAck" runat="server" Text='<%#Eval("TimingAck") %>'></asp:Label>
                    </td>
                    <td align="center">
                        <asp:Label ID="lblApproveBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("ApprovedBy").ToString) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblApproveDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("ApprovedDate").ToString) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblClearSpec" runat="server" Text='<%#Eval("ClearSpec").ToString %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <font face="Wingdings" size="3pt" style="color: red">ý</font>
                    </td>
                    <td>
                        <asp:DropDownList ID="listCauseLate" runat="server">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hidCauseID" runat="server" Value='<%#Eval("CauseID") %>' />
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr style="background-color: #F1F7F0" onmouseover="this.style.backgroundColor='#C0DBBB';"
                    onmouseout="this.style.backgroundColor='#F1F7F0';">
                    <td nowrap align='center'>
                        <asp:Label ID="lblPRDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("RequestDate")) %>'></asp:Label>
                    </td>
                    <td nowrap>
                        <a href ='/WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%#Eval("PRNo") %>' target="_blank"><asp:Label ID="lblPRNO" runat="server" Text='<%#Eval("PRNo") %>'></asp:Label></a>
                        <asp:HiddenField ID="hidPRNO" runat="server" Value='<%#Eval("PRNo") %>' />
                    </td>
                    <td align="center">
                        <asp:Label ID="lblRequestBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("RequestBy")) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="left">
                        <asp:Label ID="lblPurpose" runat="server" Text='<%#Eval("Purpose") %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblAckBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("AcknowledgeBy").Tostring()) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblAckDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("AcknowledgeDate").Tostring()) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblTimingAck" runat="server" Text='<%#Eval("TimingAck") %>'></asp:Label>
                    </td>
                    <td align="center">
                        <asp:Label ID="lblApproveBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("ApprovedBy").ToString) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblApproveDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("ApprovedDate").ToString) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblClearSpec" runat="server" Text='<%#Eval("ClearSpec").ToString %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <font face="Wingdings" size="3pt" style="color: red">ý</font>
                    </td>
                    <td>
                        <asp:DropDownList ID="listCauseLate" runat="server">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hidCauseID" runat="server" Value='<%#Eval("CauseID") %>' />
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <hr />
        <asp:Repeater ID="OrderingWith7Days" runat="server">
            <HeaderTemplate>
                <table border="1" style="color: rgb(0,0,128)" width="100%" bordercolorlight="#E5E5E5"
                    bordercolordark="#B0D8FF" cellpadding="1" cellspacing="0">
                    <caption style="text-align: left; font-size: larger; color: Blue">
                        <strong>Record PR For Accessory<br />
                            (Ordering within 7 days) </strong>
                    </caption>
                    <tr style="background-color: rgb(0,128,128); color: rgb(255,255,0)">
                        <th nowrap style="text-align: center">
                            PRDate
                        </th>
                        <th nowrap style="text-align: center">
                            P/R No.
                        </th>
                        <th nowrap style="text-align: center">
                            Request By
                        </th>
                        <th nowrap style="text-align: center">
                            Purpose
                        </th>
                        <th nowrap style="text-align: center">
                            Acknowledge By
                        </th>
                        <th nowrap style="text-align: center">
                            Acknowledge Date
                        </th>
                        <th nowrap style="text-align: center">
                            Timing for<br />
                            Acknowledge
                        </th>
                        <th nowrap style="text-align: center">
                            Appove By
                        </th>
                        <th nowrap style="text-align: center">
                            Approve Date
                        </th>
                        <th nowrap style="text-align: center">
                            Timing for
                            <br />
                            clear space
                        </th>
                        <th nowrap style="text-align: center">
                            Pass KPI
                        </th>
                        <th nowrap style="text-align: center">
                            Cause Late
                        </th>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr style="background-color: #EFF8F8" onmouseover="this.style.backgroundColor='#C0DBBB';"
                    onmouseout="this.style.backgroundColor='#EFF8F8';">
                    <td nowrap align='center'>
                        <asp:Label ID="lblPRDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("RequestDate")) %>'></asp:Label>
                    </td>
                    <td nowrap>
                        <a href ='/WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%#Eval("PRNo") %>' target="_blank"><asp:Label ID="lblPRNO" runat="server" Text='<%#Eval("PRNo") %>'></asp:Label></a>
                        <asp:HiddenField ID="hidPRNO" runat="server" Value='<%#Eval("PRNo") %>' />
                    </td>
                    <td align="center">
                        <asp:Label ID="lblRequestBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("RequestBy")) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="left">
                        <asp:Label ID="lblPurpose" runat="server" Text='<%#Eval("Purpose") %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblAckBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("AcknowledgeBy").ToString) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblAckDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("AcknowledgeDate").ToString) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblTimingAck" runat="server" Text='<%#Eval("TimingAck") %>'></asp:Label>
                    </td>
                    <td align="center">
                        <asp:Label ID="lblApproveBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("ApprovedBy").ToString) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblApproveDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("ApprovedDate").ToString) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblClearSpec" runat="server" Text='<%#Eval("ClearSpec").ToString %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <font face="Wingdings" size="3pt" style="color: red">ý</font>
                    </td>
                    <td>
                        <asp:DropDownList ID="listCauseLate" runat="server">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hidCauseID" runat="server" Value='<%#Eval("CauseID") %>' />
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr style="background-color: #F1F7F0" onmouseover="this.style.backgroundColor='#C0DBBB';"
                    onmouseout="this.style.backgroundColor='#F1F7F0';">
                    <td nowrap align='center'>
                        <asp:Label ID="lblPRDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("RequestDate")) %>'></asp:Label>
                    </td>
                    <td nowrap>
                        <a href ='/WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%#Eval("PRNo") %>' target="_blank"><asp:Label ID="lblPRNO" runat="server" Text='<%#Eval("PRNo") %>'></asp:Label></a>
                        <asp:HiddenField ID="hidPRNO" runat="server" Value='<%#Eval("PRNo") %>' />
                    </td>
                    <td align="center">
                        <asp:Label ID="lblRequestBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("RequestBy")) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="left">
                        <asp:Label ID="lblPurpose" runat="server" Text='<%#Eval("Purpose") %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblAckBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("AcknowledgeBy").Tostring()) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblAckDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("AcknowledgeDate").Tostring()) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblTimingAck" runat="server" Text='<%#Eval("TimingAck") %>'></asp:Label>
                    </td>
                    <td align="center">
                        <asp:Label ID="lblApproveBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("ApprovedBy").ToString) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblApproveDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("ApprovedDate").ToString) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblClearSpec" runat="server" Text='<%#Eval("ClearSpec").ToString %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <font face="Wingdings" size="3pt" style="color: red">ý</font>
                    </td>
                    <td>
                        <asp:DropDownList ID="listCauseLate" runat="server">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hidCauseID" runat="server" Value='<%#Eval("CauseID") %>' />
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <hr />
        <asp:Repeater ID="OrderingComfirmSupplier" runat="server">
            <HeaderTemplate>
                <table border="1" style="color: rgb(0,0,128)" width="100%" bordercolorlight="#E5E5E5"
                    bordercolordark="#B0D8FF" cellpadding="1" cellspacing="0">
                    <caption style="text-align: left; font-size: larger; color: Blue">
                        <strong>Record PR For Confirm Supplier<br />
                            (Ordering on time as negotiate with supplier) </strong>
                    </caption>
                    <tr style="background-color: rgb(0,128,128); color: rgb(255,255,0)">
                        <th nowrap style="text-align: center">
                            PRDate
                        </th>
                        <th nowrap style="text-align: center">
                            P/R No.
                        </th>
                        <th nowrap style="text-align: center">
                            Request By
                        </th>
                        <th nowrap style="text-align: center">
                            Purpose
                        </th>
                        <th nowrap style="text-align: center">
                            Acknowledge By
                        </th>
                        <th nowrap style="text-align: center">
                            Acknowledge Date
                        </th>
                        <th nowrap style="text-align: center">
                            Timing for<br />
                            Acknowledge
                        </th>
                        <th nowrap style="text-align: center">
                            Appove By
                        </th>
                        <th nowrap style="text-align: center">
                            Approve Date
                        </th>
                        <th nowrap style="text-align: center">
                            Timing for
                            <br />
                            clear space
                        </th>
                        <th nowrap style="text-align: center">
                            Pass KPI
                        </th>
                        <th nowrap style="text-align: center">
                            Cause Late
                        </th>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr style="background-color: #EFF8F8" onmouseover="this.style.backgroundColor='#C0DBBB';"
                    onmouseout="this.style.backgroundColor='#EFF8F8';">
                    <td nowrap align='center'>
                        <asp:Label ID="lblPRDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("RequestDate")) %>'></asp:Label>
                    </td>
                    <td nowrap>
                        <a href ='/WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%#Eval("PRNo") %>' target="_blank"><asp:Label ID="lblPRNO" runat="server" Text='<%#Eval("PRNo") %>'></asp:Label></a>
                        <asp:HiddenField ID="hidPRNO" runat="server" Value='<%#Eval("PRNo") %>' />
                    </td>
                    <td align="center">
                        <asp:Label ID="lblRequestBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("RequestBy")) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="left">
                        <asp:Label ID="lblPurpose" runat="server" Text='<%#Eval("Purpose") %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblAckBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("AcknowledgeBy").Tostring()) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblAckDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("AcknowledgeDate").Tostring()) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblTimingAck" runat="server" Text='<%#Eval("TimingAck") %>'></asp:Label>
                    </td>
                    <td align="center">
                        <asp:Label ID="lblApproveBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("ApprovedBy").ToString) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblApproveDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("ApprovedDate").ToString) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblClearSpec" runat="server" Text='<%#Eval("ClearSpec").ToString %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <font face="Wingdings" size="3pt" style="color: red">ý</font>
                    </td>
                    <td>
                        <asp:DropDownList ID="listCauseLate" runat="server">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hidCauseID" runat="server" Value='<%#Eval("CauseID") %>' />
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr style="background-color: #F1F7F0" onmouseover="this.style.backgroundColor='#C0DBBB';"
                    onmouseout="this.style.backgroundColor='#F1F7F0';">
                    <td nowrap align='center'>
                        <asp:Label ID="lblPRDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("RequestDate")) %>'></asp:Label>
                    </td>
                    <td nowrap>
                        <a href ='/WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=<%#Eval("PRNo") %>' target="_blank"><asp:Label ID="lblPRNO" runat="server" Text='<%#Eval("PRNo") %>'></asp:Label></a>
                        <asp:HiddenField ID="hidPRNO" runat="server" Value='<%#Eval("PRNo") %>' />
                    </td>
                    <td align="center">
                        <asp:Label ID="lblRequestBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("RequestBy")) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="left">
                        <asp:Label ID="lblPurpose" runat="server" Text='<%#Eval("Purpose") %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblAckBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("AcknowledgeBy")) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblAckDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("AcknowledgeDate")) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblTimingAck" runat="server" Text='<%#Eval("TimingAck") %>'></asp:Label>
                    </td>
                    <td align="center">
                        <asp:Label ID="lblApproveBy" runat="server" Text='<%#PurchaseLocal.Utility.PureName(Eval("ApprovedBy").ToString) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblApproveDate" runat="server" Text='<%#PurchaseLocal.Utility.FDate(Eval("ApprovedDate").ToString) %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <asp:Label ID="lblClearSpec" runat="server" Text='<%#Eval("ClearSpec").ToString %>'></asp:Label>
                        &nbsp;
                    </td>
                    <td align="center">
                        <font face="Wingdings" size="3pt" style="color: red">ý</font>
                    </td>
                    <td>
                        <asp:DropDownList ID="listCauseLate" runat="server">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hidCauseID" runat="server" Value='<%#Eval("CauseID") %>' />
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>
    </form>
</body>
</html>
