Imports System.Data
Imports AcessData

Partial Public Class PopupSupplier
    Inherits System.Web.UI.Page

#Region "Sub"

    Private Sub GetParameter()
        Try
            hidCtrlId.Value = Request("supplierId")
            hidCtrlName.Value = Request("supplierName")
            hidCtrlContact.Value = Request("contact")
            hidCtrlTel.Value = Request("tel")
            'hidCtrlFax.Value = Request("Fax")
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub FindSupplier(ByVal ctrlText As TextBox)
        Dim dbConnection As New DBConnection
        Try
            Dim clsSupplier As New clsSupplier(DBConnection.connection)
            Dim dt As New DataTable
            'Dim join As String = " LEFT JOIN (SELECT PO.* FROM Purchasing PO INNER JOIN (SELECT P.SupplierID, MAX(P.DateOrder) DateOrder FROM Purchasing P WHERE P.CancelPO = 0 
            '                            GROUP BY P.SupplierID) TEMP_P ON PO.SupplierID = TEMP_P.SupplierID  AND PO.DateOrder = TEMP_P.DateOrder WHERE PO.CancelPO = 0) PO 
            '                            ON Supplier.SupplierID = PO.SupplierID "
            Dim condition As String = ""
            Dim orderby As String = String.Empty
            If ctrlText.ClientID = "txtSupplierID" Then
                condition = " WHERE Supplier.SupplierID LIKE '" & ctrlText.Text.Trim & "%'"
                orderby = " Order by SupplierID"
            ElseIf ctrlText.ClientID = "txtSupplierName" Then
                condition = " WHERE SupplierName LIKE '%" & ctrlText.Text.Trim & "%'"
                orderby = " Order by SupplierName"
            Else
                condition = " WHERE Contact1 LIKE '%" & ctrlText.Text.Trim & "%' or Contact2 LIKE '%" & ctrlText.Text.Trim & "%' or Contact3 LIKE '%" & ctrlText.Text.Trim & "%' " &
                "or Contact4 LIKE '%" & ctrlText.Text.Trim & "%' or Contact5 LIKE '%" & ctrlText.Text.Trim & "%'"
                orderby = " Order by SupplierName"
            End If

            If Not String.IsNullOrEmpty(ctrlText.Text.Trim) Then
                dt = clsSupplier.GetListByCondition(condition, orderby)
                'dt = clsSupplier.GetListByCondition(join & " " & condition, orderby)
            End If
            Supplier.DataSource = dt
            Supplier.DataBind()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

#Region "Web Control"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                GetParameter()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btSearch_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btSearchId.Click
        Try
            FindSupplier(txtSupplierID)
            txtSupplierID.Focus()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btSearchName_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btSearchName.Click
        Try
            FindSupplier(txtSupplierName)
            txtSupplierName.Focus()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btSearchContact_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btSearchContact.Click
        Try
            FindSupplier(txtContact)
            txtContact.Focus()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub Supplier_RowCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles Supplier.RowCreated
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                e.Row.Attributes.Add("onmouseover", "this.className='MOVERHIGHLIGHT'")
                e.Row.Attributes.Add("onmouseout", "this.className='MOVERNORMAL'")
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub Supplier_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles Supplier.RowDataBound
        Try
            Dim Contact As String = String.Empty
            If (e.Row.RowType = DataControlRowType.DataRow) Then
                Dim SupplierID As String = (e.Row.DataItem("SupplierID"))
                Dim SupplierName As String = (e.Row.DataItem("SupplierName"))
                If Not String.IsNullOrEmpty(e.Row.DataItem("Contact2").ToString) Then
                    Contact = (e.Row.DataItem("Contact2")) & IIf(Not String.IsNullOrEmpty(e.Row.DataItem("Contact2Tel").ToString), "[" & e.Row.DataItem("Contact2Tel") & "]", String.Empty)
                ElseIf Not String.IsNullOrEmpty(e.Row.DataItem("Contact1").ToString) Then
                    Contact = (e.Row.DataItem("Contact1")) & IIf(Not String.IsNullOrEmpty(e.Row.DataItem("Contact1Tel").ToString), "[" & e.Row.DataItem("Contact1Tel") & "]", String.Empty)
                ElseIf Not String.IsNullOrEmpty(e.Row.DataItem("Contact3").ToString) Then
                    Contact = (e.Row.DataItem("Contact3")) & IIf(Not String.IsNullOrEmpty(e.Row.DataItem("Contact3Tel").ToString), "[" & e.Row.DataItem("Contact3Tel") & "]", String.Empty)
                ElseIf Not String.IsNullOrEmpty(e.Row.DataItem("Contact4").ToString) Then
                    Contact = (e.Row.DataItem("Contact4")) & IIf(Not String.IsNullOrEmpty(e.Row.DataItem("Contact4Tel").ToString), "[" & e.Row.DataItem("Contact4Tel") & "]", String.Empty)
                End If
                Dim Tel As String = (e.Row.DataItem("Tel"))
                Dim fax As String = (e.Row.DataItem("Fax"))
                e.Row.Attributes.Add("onclick", "SetContent('" & SupplierID & "','" & SupplierName & "','" & hidCtrlId.Value & "','" _
                                     & hidCtrlName.Value & "','" & Contact & "','" & Tel & "','" & hidCtrlContact.Value & "','" & hidCtrlTel.Value & "')")
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

End Class