Imports System.Data
Imports AcessData
Imports PurchaseLocalData
Imports System.Data.SqlClient
Imports PurchaseLocal

Partial Public Class ProductsEntry
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim connection As New DBConnection
        Try
            Dim clsProducts As New clsProducts(DBConnection.connection)
            Dim dt As New DataTable
            Dim condition As String = String.Empty
            Dim orderby As String = String.Empty
            If ctrlText.ClientID = "txtProductId" Then
                condition = " WHERE ProductID LIKE '" & ctrlText.Text.Trim & "%'"
                orderby = " Order by ProductID"
            Else
                condition = " WHERE ProductName LIKE '%" & ctrlText.Text.Trim & "%'"
                orderby = " Order by ProductName"
            End If

            If Not String.IsNullOrEmpty(ctrlText.Text.Trim) Then
                dt = clsProducts.GetListByCondition(condition, orderby)
            End If
            Product.DataSource = dt
            Product.DataBind()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

End Class