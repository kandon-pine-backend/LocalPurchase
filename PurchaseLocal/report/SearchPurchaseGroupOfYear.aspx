<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="SearchPurchaseGroupOfYear.aspx.vb"
    Inherits="PurchaseLocal.SearchPurchaseGroupOfYear" %>

<%@ Import Namespace="System.Data" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Purchas Product Group</title>
    <style>
        A
        {
            text-decoration: none;
        }
        A:hover
        {
            text-decoration: Underline;
        }
        body
        {
            font-family: MS Sans Serif, Helvetica, sans-serif;
            font-size: 8pt;
        }
        table
        {
            font-family: MS Sans Serif, Helvetica, sans-serif;
            font-size: 8pt;
        }
        td.bodyright
        {
            text-align: right;
            background-color: #FAEBD7;
            border: 1pt solid #E8E2D9;
        }
        td.bodycenter
        {
            text-align: center;
            background-color: #FAEBD7;
            border: 1pt solid #E8E2D9;
        }
        td.bodyleft
        {
            text-align: left;
            background-color: #FAEBD7;
            border: 1pt solid #E8E2D9;
        }
        .GROUP
        {
            background-color: #FFFFFF;
            color: #FA8072;
            boder: 0px solid none;
            font-size: large;
            font-weight: bold;
            text-align: left;
        }
        th
        {
            background-color: #FA8072;
            border: 1pt solid #E8E2D9;
        }
        .SUB
        {
            background-color: #D3CB9C;
            font-weight: bold;
        }
        .GRAND
        {
            background-color: #BEB36D;
            font-weight: bold;
        }
    </style>

    <script language="javascript" type="text/javascript">
        function checkcat(n) {
            switch (n) {
                case -1:
                    for (i = 0; i <= 23; i++) {
                        eval('document.form1.chkCat[' + i + '].checked=false');
                    }
                    break;
                case 0:
                    for (i = 0; i <= 23; i++) {
                        eval('document.form1.chkCat[' + i + '].checked=true');
                    }
                    break;
                default:
                    if (eval('document.form1.chkCat[' + (n - 1) + '].checked'))
                        eval('document.form1.chkCat[' + (n - 1) + '].checked=false');
                    else
                        eval('document.form1.chkCat[' + (n - 1) + '].checked=true');
                    break;
            }
        }
    </script>

</head>
<body background="../images/postextb.jpg" topmargin="0">
    <form id="form1" runat="server">
    <div align="left">
        <p>
            <strong><font color="green" face="MS Sans Serif" size="5">Purchase Grouping Report.
                Supplier.</font></strong><font color="green" face="MS Sans Serif" size="2"></p>
    </div>
    <table border="0" width='100%'>
        <!--tr>
      <td align="right"><strong><small>or Supplier's ID:</small></strong></td>
      <td><input type="text" size="15" name="SupplierID"></font></td>
    </tr-->
        <tr>
            <td align="right">
                 <strong><small>Product ID:</small></strong></td>
            <td>
                <input type="text" size="30" name="ProductID" value=""></td>
        </tr>
        <tr>
            <td align="right">
                <strong><small>Product Name:</small></strong></td>
            <td>
               <input type="text" size="60" name="ProductName" value="%"></td>
        </tr>
        <tr>
            <td align="right">
                <strong><small>Year:</small></strong>
            </td>
            <td>
                <input type="text" size="15" name="RYear" value="2012">
            </td>
        </tr>
        <tr>
            <td align="right">
                <strong><small>View by:</small></strong>
            </td>
            <td>
                <strong><small>
                    <input type="radio" name="DateBy" value="DateArrive">
                    Arrival Date
                    <input type="radio" name="DateBy" value="DateOrder" checked>
                    Issue Date </small></strong>
            </td>
        </tr>
        <tr>
            <td colspan='2'>
                <hr />
            </td>
        </tr>
        <tr>
            <td colspan='2'>
                <table width="100%" border="1" cellspacing="0" cellpadding="1">
                    <tr>
                        <th style="color: Black" colspan="2">
                            <strong>Product Group</strong>
                        </th>
                        <th style="text-align: right">
                            <input id="Button1" type="button" value="Select All" onclick="checkcat(0)" />
                            <input id="Button2" type="button" value="Clear All" onclick="checkcat(-1)" />
                        </th>
                    </tr>
                    <%  Dim count As Integer = 0
                        For i As Integer = 0 To _TableGroupProduct.Rows.Count - 1 Step 3%>
                    <tr bgcolor='#FFCD9B'>
                        <% For j As Integer = 0 To 2%>
                        <% If count < _TableGroupProduct.Rows.Count Then%>
                        <td>
                            <input type='checkbox' name='chkCat' value='<%=_TableGroupProduct.rows(count)("GroupID") %> '
                                checked /><%=_TableGroupProduct.Rows(count)("GroupName")%>
                            <%Else%>
                            <td>
                                &nbsp;
                            </td>
                            <%  End If
                                count += 1%>
                            <% Next%>
                    </tr>
                    <%Next%>
                </table>
            </td>
        </tr>
        <tr>
            <td align="right" colspan="2">
                <div align="center">
                    <center>
                        <p>
                            <asp:Button ID="btSearch" runat="server" Text="Search" />
                            <input type="reset" name="Reset" value="Reset">
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
