Imports AcessData
Imports System.Data

Partial Public Class PopupProducts
    Inherits System.Web.UI.Page

#Region "Sub"

    Private Sub GetParameter()
        Try
            ctrlProductId.Value = Request("productId")
            ctrlProductName.Value = Request("product")
            ctrlUnit.Value = Request("unit")
            hidSproduct.Value = Request("sproduct")
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub FindProduct(ByVal ctrlText As TextBox)
        Dim conditionProductActinve As String = ""
        If DBConnection.DBName <> "shell_db." Then
            conditionProductActinve = " AND (ProductID LIKE '6%' OR ProductID LIKE '7%' OR ProductID LIKE '8%' OR ProductID LIKE '9%') "
        Else
            conditionProductActinve = " AND (ProductID LIKE '6%' OR ProductID LIKE '7%' OR ProductID LIKE '8%' OR ProductID LIKE '9%' OR SUBSTRING(ProductID,1,2) IN (SELECT PL1_ID FROM shell_db.dbo.ProductsID_L1)) "
        End If


        Dim connection As New DBConnection
        Try
            Dim clsProducts As New clsProducts(DBConnection.connection)
            Dim dt As New DataTable
            Dim condition As String = String.Empty
            Dim orderby As String = String.Empty
            If ctrlText.ClientID = "txtProductId" Then
                condition = " WHERE ProductID LIKE '" & ctrlText.Text.Trim & "%'"
                condition &= conditionProductActinve
                orderby = " Order by ProductID"
            Else
                condition = " WHERE ProductNameShow LIKE '%" & ctrlText.Text.Trim & "%'"
                condition &= conditionProductActinve
                orderby = " Order by ProductNameShow"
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
            FindProduct(txtProductId)
            txtProductId.Focus()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btSearchName_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btSearchName.Click
        Try
            FindProduct(txtProductname)
            txtProductname.Focus()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub Product_RowCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles Product.RowCreated
        If e.Row.RowType = DataControlRowType.DataRow Then
            e.Row.Attributes.Add("onmouseover", "this.className='MOVERHIGHLIGHT'")
            e.Row.Attributes.Add("onmouseout", "this.className='MOVERNORMAL'")
        End If
    End Sub

    Protected Sub Product_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles Product.RowDataBound
        Try
            If (e.Row.RowType = DataControlRowType.DataRow) Then
                Dim productID As String = (e.Row.DataItem("ProductID"))
                Dim ProductName As String = (e.Row.DataItem("ProductNameShow"))
                Dim Unit As String = (e.Row.DataItem("Unit"))
                e.Row.Attributes.Add("onclick", "SetContent('" & ctrlProductId.Value & "','" & productID & "','" & ctrlProductName.Value & "','" & ProductName & "'," & _
                                    "'" & hidSproduct.Value & "','" & ctrlUnit.Value & "','" & Unit & "')")
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

End Class