Imports PINE.Security
Imports PINE.Utility.DataConvertion
Imports PINE.Stock.Location.Data
Imports PINE.Stock.Location.BL
Imports PurchaseLocalStock
Imports PINE.Utility.DataFormating

Public Class ReceivePending
    Inherits System.Web.UI.Page
    Private AreaCode As String = "P/O"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindingDetail()
        End If
    End Sub

    Private Sub BindingDetail()
        Dim oReceive As New clsPurchaseReceive(DBConnection.connection)
        Dim dt As New DataTable
        dt = oReceive.GetReceivePendding()
        Dim sysUser As SystemUser = TryCast(Session("MyUser"), SystemUser)
        Dim userRight As UserRightClass = sysUser.UserRights.Where(Function(p) p.AreaCode = AreaCode).FirstOrDefault
        Dim searchByCriteria As String = ""
        'If userRight.AllowAdd Then
        '    searchByCriteria = "(Approve = 0) "
        'End If
        'If userRight.AllowSpecial2 Then
        '    If searchByCriteria <> "" Then searchByCriteria &= " OR "
        '    searchByCriteria &= "isCheck = 1 "
        'End If
        Dim dv As New DataView(dt, searchByCriteria, "", DataViewRowState.CurrentRows)

        repDetail.DataSource = dv
        repDetail.DataBind()
    End Sub

    Protected Friend Function FCDate(Val) As String
        Return FDate(NullToDateTime(Val))
    End Function
    Protected Friend Function PureName(val) As String
        Return Left(NullToString(val), InStr(NullToString(val), " "))
    End Function
End Class