Imports System.Data
Imports PurchaseLocalData

Partial Public Class ReportEvaluationDetail
    Inherits System.Web.UI.Page

    Private _countLate As Integer
    Private _countProblem As Integer
    Private _countDamage As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            GetParameter()
            BindControlDetail()
        End If
    End Sub

    Private Sub GetParameter()
        SupplierID.Value = Request("SupplierID")
        Quater.Value = Request("Quater")
    End Sub

    Private Sub BindControlDetail()
        Try
            Dim dtDetial As New DataTable
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            dtDetial = clsPurchaseLocal.EvaluationSupplier(Session("Year"), SupplierID.Value, Quater.Value)

            If dtDetial.Rows.Count > 0 Then
                lblSupplierID.Text = dtDetial.Rows(0)("SupplierID").ToString
                lblSupplierName.Text = dtDetial.Rows(0)("SupplierName").ToString
            End If


            repDetail.DataSource = dtDetial
            repDetail.DataBind()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub repDetail_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles repDetail.ItemDataBound
        Dim Late As New Label
        Dim Problem As New Label
        Dim Damage As New Label
        Dim CauseID As New HiddenField
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Late = CType(e.Item.FindControl("Late"), Label)
            Problem = CType(e.Item.FindControl("Problem"), Label)
            Damage = CType(e.Item.FindControl("Damage"), Label)
            CauseID = CType(e.Item.FindControl("CauseID"), HiddenField)

            Late.Text = "&nbsp;"
            Problem.Text = "&nbsp;"
            Damage.Text = "&nbsp;"

            If Not String.IsNullOrEmpty(CauseID.Value) Then
                Select Case CauseID.Value
                    Case "12"
                        Late.Text = "/"
                        Late.Font.Bold = True
                        _countLate += 1
                    Case "14"
                        Problem.Text = "/"
                        Problem.Font.Bold = True
                        _countProblem += 1
                    Case "20"
                        Damage.Text = "/"
                        Damage.Font.Bold = True
                        _countDamage += 1
                End Select
            End If
          
        End If
        If e.Item.ItemType = ListItemType.Footer Then
            Late = CType(e.Item.FindControl("Late"), Label)
            Problem = CType(e.Item.FindControl("Problem"), Label)
            Damage = CType(e.Item.FindControl("Damage"), Label)
            If _countLate > 0 Then Late.ForeColor = Drawing.Color.Red
            Late.Text = _countLate
            If _countProblem > 0 Then Problem.ForeColor = Drawing.Color.Red
            Problem.Text = _countProblem
            If _countDamage > 0 Then Damage.ForeColor = Drawing.Color.Red
            Damage.Text = _countDamage

            Late.Font.Bold = True
            Problem.Font.Bold = True
            Damage.Font.Bold = True

        End If
    End Sub
End Class