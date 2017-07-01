<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PurchaseGroupReport.aspx.vb" Inherits="PurchaseLocal.PurchaseGroupReport" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Purchas Product Group</title>
    <style>
        body {
            font-family: Arial, Helvetica, sans-serif;
            font-size: small;
        }

        .TABLE_REPORT {
            border: 1px solid #808080;
            border-collapse: collapse;
            width: 100%;
        }

            .TABLE_REPORT TH {
                border: 1px solid #808080;
                background-color: #FA8072;
                padding: 4px;
            }

            .TABLE_REPORT TD {
                border: 1px solid #808080;
                background-color: #FAEBD7;
                padding: 2px;
            }

            .TABLE_REPORT .Level_2 {
                border: 1px solid #808080;
                background-color: aliceblue;
                padding: 2px;
            }

            .TABLE_REPORT .Level_3 {
                border: 1px solid #808080;
                background-color: #fff;
                padding: 2px;
            }
    </style>
    <script src="../script/jquery.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Purchasing by item report</h1>
            <table width="100%">
                <tr>
                    <td style="text-align: left">By Year :<asp:Literal ID="ltYear" runat="server"></asp:Literal>
                    </td>
                    <td align="right">Print Date :
                       <asp:Literal ID="ltPrint" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
            <hr noshade />
            <table class="TABLE_REPORT">
                <tr>
                    <th></th>
                    <th>Group</th>
                    <asp:Literal ID="ltMN" runat="server"></asp:Literal>
                    <th>Total</th>
                </tr>
                <asp:Repeater ID="repDetail" runat="server">
                    <ItemTemplate>
                        <tr id='<%#Eval("L1_ID") %>'>
                            <td onclick='LoadLevel2(<%#Eval("L1_ID") %>,this)'>
                                <img src="../images/arrow-down.png" id="imgDown<%#Eval("L1_ID") %>"/>
                                <img src="../images/arrow-right.png" id="imgHide<%#Eval("L1_ID") %>" style="display:none"/>
                            </td>
                            <td><b><%#Eval("L1_Name") %></b></td>
                            <td style="text-align: right"><%#FMNumber(Eval("1")) %></td>
                            <td style="text-align: right"><%#FMNumber(Eval("2")) %></td>
                            <td style="text-align: right"><%#FMNumber(Eval("3")) %></td>
                            <td style="text-align: right"><%#FMNumber(Eval("4")) %></td>
                            <td style="text-align: right"><%#FMNumber(Eval("5")) %></td>
                            <td style="text-align: right"><%#FMNumber(Eval("6")) %></td>
                            <td style="text-align: right"><%#FMNumber(Eval("7")) %></td>
                            <td style="text-align: right"><%#FMNumber(Eval("8")) %></td>
                            <td style="text-align: right"><%#FMNumber(Eval("9")) %></td>
                            <td style="text-align: right"><%#FMNumber(Eval("10")) %></td>
                            <td style="text-align: right"><%#FMNumber(Eval("11")) %></td>
                            <td style="text-align: right"><%#FMNumber(Eval("12")) %></td>
                            <td style="text-align: right"><strong><%#FMNumber(Eval("Total")) %></strong></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                <tr>
                    <td style="text-align: right" colspan="2"><strong>Total</strong></td>
                    <asp:Literal ID="ltTotal" runat="server"></asp:Literal>
                </tr>
            </table>
        </div>
        <asp:HiddenField ID="hidYear" runat="server" />
        <asp:HiddenField ID="hidIssue" runat="server" />
    </form>
    <script>
        function LoadLevel2(lvID, obj) {
            if ($('#imgHide' + lvID).is(':hidden')) {
                $('#imgDown' + lvID).hide();
                $('#imgHide' + lvID).show();
                var tr = $('#' + lvID);
                var year = $('#hidYear').val();
                var issue = $('#hidIssue').val();
                $.ajax({
                    url: 'PurchaseGroupReport.aspx/GetData',
                    data: "{ 'level1':'" + lvID + "', 'year': '" + year + "', 'issueDate': '" + issue + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    type: "POST",
                    success: function (data) {

                        var json = $.parseJSON(data.d);
                        json.sort(function (a, b) { return a.Total - b.Total });

                        //console.log(json);

                        $(json).each(function (i, val) {
                            var newRow = $("<tr id=" + lvID + val["L2_ID"] + " class='" + lvID + "'>");
                            var col = "<td class='Level_2' onclick='LoadLevel3(" + lvID + "," + String.fromCharCode(34) + val["L2_ID"] + String.fromCharCode(34) + ",this)' ><img src='../images/arrow-down.png' id='imgDown" + lvID + val["L2_ID"] + "'/><img src='../images/arrow-right.png' id='imgHide"  + lvID + val["L2_ID"] + "' style='display:none'/></td><td style='padding-left:2em;' class='Level_2'>" + val["L2_Name"] + "</td>"
                            for (i = 1; i <= 12; i++) {
                                if (val[i] == null) val[i] = 0;
                                if (val[i] != 0)
                                    col += '<td class="Level_2" style="text-align: right">' + val[i].toLocaleString() + '</td>';
                                else
                                    col += '<td class="Level_2" style="text-align: right">&nbsp;</td>';
                            }
                            col += '<td class="Level_2" style="text-align: right">' + val["Total"].toLocaleString() + '</td>';
                            newRow.append(col);
                            newRow.insertAfter(tr);
                        });
                    }, error: function (xhr, ajaxOptions, thrownError) {
                        alert(xhr.status);
                        alert(xhr.responseText);
                        alert(thrownError);
                    }
                });
            } else {
                $('#imgDown' + lvID).show();
                $('#imgHide' + lvID).hide();
                $('.' + lvID).remove();
            }
        }
        function LoadLevel3(lvID, lvID2, obj) {
            if ($('#imgHide' + lvID + lvID2).is(':hidden')) {
                $('#imgDown' + lvID + lvID2).hide();
                $('#imgHide' + lvID + lvID2).show();

                var tr = $('#' + lvID + lvID2);
                var year = $('#hidYear').val();
                var issue = $('#hidIssue').val();
                $.ajax({
                    url: 'PurchaseGroupReport.aspx/GetDataLevel3',
                    data: "{ 'level1':'" + lvID + "','level2':'" + lvID2 + "', 'year': '" + year + "', 'issueDate': '" + issue + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    type: "POST",
                    success: function (data) {

                        var json = $.parseJSON(data.d);
                        json.sort(function (a, b) { return a.Total - b.Total });

                        //console.log(json);

                        $(json).each(function (i, val) {
                            var newRow = $("<tr class='" + lvID + lvID2 + " " + lvID +"'>");
                            var col = '<td class="Level_3"></td><td style="padding-left:4em;" class="Level_3">' + val["L3_Name"] + '</td>'
                            for (i = 1; i <= 12; i++) {
                                if (val[i] == null) val[i] = 0;
                                if (val[i] != 0)
                                    col += '<td class="Level_3" style="text-align: right">' + val[i].toLocaleString() + '</td>';
                                else
                                    col += '<td class="Level_3" style="text-align: right">&nbsp;</td>';
                            }
                            col += '<td class="Level_3" style="text-align: right">' + val["Total"].toLocaleString() + '</td>';
                            newRow.append(col);
                            newRow.insertAfter(tr);
                        });
                    }, error: function (xhr, ajaxOptions, thrownError) {
                        alert(xhr.status);
                        alert(xhr.responseText);
                        alert(thrownError);
                    }
                });
            }
            else {
                $('#imgDown' + lvID + lvID2).show();
                $('#imgHide' + lvID + lvID2).hide();
                $('.' + lvID + lvID2).remove();
            }
        }
    </script>
</body>
</html>
