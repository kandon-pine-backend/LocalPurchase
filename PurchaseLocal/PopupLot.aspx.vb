Imports AcessData
Imports System.Data
Imports System.Data.SqlClient
Imports PurchaseLocalData

Partial Public Class PopupLot
    Inherits System.Web.UI.Page

#Region "Sub"

    Private Sub GetParameter()
        Try
            If Request("productid") IsNot Nothing Then
                hidProductID.Value = Request("productid")
            End If
            If Request("whid") IsNot Nothing Then
                hidWHID.Value = Request("whid")
            End If
            If Request("ctrllotid") IsNot Nothing Then
                ctrlLotID.Value = Request("ctrllotid")
            End If
            If Request("ctrllotsupplier") IsNot Nothing Then
                ctrlLotSupplier.Value = Request("ctrllotsupplier")
            End If
            If Request("ctrlquantity") IsNot Nothing Then
                ctrlQuantity.Value = Request("ctrlquantity")
            End If
            If Request("ctrlunit") IsNot Nothing Then
                ctrlUnit.Value = Request("ctrlunit")
            End If
            If Request("companyid") IsNot Nothing Then
                hidCompanyID.Value = Request("companyid").ToString.Trim
                litCompanyName.Text = hidCompanyID.Value.Trim
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub



    Private Sub DrawTable(ByVal dt As DataTable)
        'Dim cSQL As String = "SELECT L.LotID, L.ProductID, L.LotShipment, L.LotSupplier, L.DateInStock, L.SupplierID, L.Unit, L.Status, L.PackID,"
        'cSQL &= " P.ProductName, S.SupplierName, W.Quantity AS AmountInStock, "
        '"<td>button Select <input type='button' name='bt{2}' value=' Select ' onclick='PutData('<%=rs('ProductID')%>', '<%=rs('ProductName')%>', '<%=rs('Unit')%>', <%=rs('LotID')%>, window.Amount<%=rs('LotID')%>, '<%=rs('LotSupplier')%>', '<%=rs('PackID')%>'); window.close()'></td>" & _
        Dim tr As String = "<tr class='BODY{0}'>" & _
        "<td align='center'>{1}</td>" & _
        "<td>{2}</td>" & _
        "<td>{3}</td>" & _
        "<td nowrap>{4}</td>" & _
        "<td nowrap align='right'>{5}</td>" & _
        "<td>{6}</td>" & _
        "<td nowrap align='right' style='color: red'>{7}</td>	" & _
        "<td>{8}</td> " & _
        "<td><input type='text' name='Amount{2}' value='{7}' size = '6' class='NUMBER' onchange=" & Chr(34) & "MaxMin(this,{7},0);" & Chr(34) & "></td>" & _
        "<td>{9}</td>" & _
        "</tr>" & _
        ""
        Dim trs As String = "", btSelect As String = ""
        Dim _Status As String = "", _LotID As String = "", _LotShipment As String = "", _LotSupplier As String = "", _DateInStock As String = "", _SupplierName As String = "", _AmountInStock As String = "", _Unit As String = ""
        For i As Integer = 0 To dt.Rows.Count - 1
            With dt.Rows(i)
                _Status = .Item("Status").ToString
                _LotID = .Item("LotID").ToString
                _LotShipment = .Item("LotShipment").ToString
                _LotSupplier = .Item("LotSupplier").ToString
                _DateInStock = CDate(.Item("DateInStock")).ToString("dd MMM yyyy")
                _SupplierName = .Item("SupplierName").ToString
                _AmountInStock = .Item("AmountInStock").ToString
                _Unit = .Item("Unit").ToString
            End With
            btSelect = "<input type='button' name='bt" & i & "' value=' Select ' onclick="
            btSelect &= Chr(34)
            btSelect &= "SetContent('" & ctrlLotID.Value & "' , '" & _LotID & "' , '" _
                     & ctrlLotSupplier.Value & "' , '" & _LotSupplier & "' , '" _
                     & ctrlQuantity.Value & "' ,  'Amount" & _LotID & "', '" _
                     & ctrlUnit.Value & "' , '" & _Unit & "');"
            btSelect &= Chr(34)
            btSelect &= ">"
            trs &= String.Format(tr, (i Mod 2).ToString, _Status, _
                                 _LotID, _LotShipment, _LotSupplier, _DateInStock, _
                                 _SupplierName, _AmountInStock, _Unit, btSelect)
        Next
        litTrs.Text = trs
    End Sub
#End Region

#Region "Web Control"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                GetParameter()
                If hidProductID.Value <> "" And hidWHID.Value <> "" Then
                    litProductID.Text = hidProductID.Value
                    litWHID.Text = hidWHID.Value
                    Dim conn As SqlConnection
                    If hidCompanyID.Value <> "" Then
                        conn = DBConnection.GetConnByCompanyID(hidCompanyID.Value)
                    Else
                        conn = DBConnection.connection
                    End If
                    Dim oP As New clsPurchaseLocal(conn)
                    Dim dt As DataTable
                    dt = oP.GetLotBy_WHID_ProductID(hidProductID.Value, hidWHID.Value)
                    DrawTable(dt)
                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    'Protected Sub btSearch_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btSearchId.Click
    '    Try
    '        FindProduct(txtProductId)
    '        txtProductId.Focus()
    '    Catch ex As Exception
    '        Throw ex
    '    End Try
    'End Sub

    'Protected Sub btSearchName_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btSearchName.Click
    '    Try
    '        FindProduct(txtProductname)
    '        txtProductname.Focus()
    '    Catch ex As Exception
    '        Throw ex
    '    End Try
    'End Sub

    'Protected Sub Product_RowCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles Product.RowCreated
    '    If e.Row.RowType = DataControlRowType.DataRow Then
    '        e.Row.Attributes.Add("onmouseover", "this.className='MOVERHIGHLIGHT'")
    '        e.Row.Attributes.Add("onmouseout", "this.className='MOVERNORMAL'")
    '    End If
    'End Sub

    'Protected Sub Product_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles Product.RowDataBound
    '    Try
    '        If (e.Row.RowType = DataControlRowType.DataRow) Then
    '            Dim productID As String = (e.Row.DataItem("ProductID"))
    '            Dim ProductName As String = (e.Row.DataItem("ProductNameShow"))
    '            Dim Unit As String = (e.Row.DataItem("Unit"))
    '            e.Row.Attributes.Add("onclick", "SetContent('" & ctrlProductId.Value & "','" & productID & "','" & ctrlProductName.Value & "','" & ProductName & "'," & _
    '                                "'" & hidSproduct.Value & "','" & ctrlUnit.Value & "','" & Unit & "')")
    '        End If
    '    Catch ex As Exception
    '        Throw ex
    '    End Try
    'End Sub

#End Region

End Class