Imports PurchaseLocalStock
Imports System.Data.SqlClient

Partial Public Class ProductNameCompareSTO
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then

        End If
    End Sub

    Protected Sub Button2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button2.Click
        Dim clsProducts As New PurchaseLocalStock.clsProducts(DBConnection.connection)
        Dim dt As DataTable = clsProducts.GetPNamePIM_PINE(TextBox3.Text)
        rpt.DataSource = dt
        rpt.DataBind()
    End Sub
    Dim _PrevNo As Integer = 0, _No As Integer = 0
    Dim _PrevPimProductID As String = ""
    Private Sub rpt_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rpt.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim litRowCSS As Literal = e.Item.FindControl("litRowCSS")
            Dim litNo As Literal = e.Item.FindControl("litNo")
            Dim litPimProductNameShow As Literal = e.Item.FindControl("litPimProductNameShow")
            Dim litPineProductNameShow As Literal = e.Item.FindControl("litPineProductNameShow")
            Dim litPercentMatch As Literal = e.Item.FindControl("litPercentMatch")
            Dim chk As CheckBox = e.Item.FindControl("chk")
            Dim HPimProductID As HiddenField = e.Item.FindControl("HPimProductID")
            Dim HPimProductNameTrim As HiddenField = e.Item.FindControl("HPimProductNameTrim")
            Dim HPineProductNameTrim As HiddenField = e.Item.FindControl("HPineProductNameTrim")
            Dim _PimProductID As String = e.Item.DataItem("PimProductID")
            Dim _PimProductNameShow As String = e.Item.DataItem("PimProductNameShow")
            Dim _PimProductNameTrim As String = e.Item.DataItem("PimProductNameTrim")
            Dim _PineProductNameShow As String = e.Item.DataItem("PineProductNameShow")
            Dim _PineProductNameTrim As String = e.Item.DataItem("PineProductNameTrim")
            Dim _PercentMatch As String = e.Item.DataItem("PercentMatch")
            Dim _IsSamePIM As Boolean = e.Item.DataItem("IsSamePIM")
            If _PimProductID <> _PrevPimProductID Then
                _PrevPimProductID = _PimProductID
                _No += 1
                litNo.Text = _No
                litPimProductNameShow.Text = _PimProductNameShow
            Else
                litNo.Text = ""
                litPimProductNameShow.Text = ""
            End If
            litRowCSS.Text = getCSS(_No)
            litPineProductNameShow.Text = _PineProductNameShow
            litPercentMatch.Text = clsWebUtility.CV_ObjToDoubleWithFormat(CDbl(_PercentMatch))
            chk.Checked = _IsSamePIM
            HPimProductID.Value = _PimProductID
            HPimProductNameTrim.Value = _PimProductNameTrim
            HPineProductNameTrim.Value = _PineProductNameTrim
        End If
    End Sub

    Private Function getCSS(ByVal _No As Integer) As String
        Dim output As String = ""
        If _No Mod 2 = 0 Then
            output = "class='BG_Gray'"
        Else
            output = ""
        End If
        Return output
    End Function

    Protected Sub btUpdateStatus_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btUpdateStatus.Click
        Dim Success As Boolean = False
        Dim oP As New PurchaseLocalStock.clsProducts(DBConnection.connection)

        Dim field As String = ""
        field = oP.ReplaceSQL(" ", "ProductName " & _
                           " + (CASE WHEN ISNULL(Model, '') <> '' THEN ' ' + Model ELSE '' END) " & _
                           " + (CASE WHEN ISNULL(Size, '') <> '' THEN ' ' + Size ELSE '' END)")
        field = oP.ReplaceSQL("/", field)
        field = oP.ReplaceSQL("\", field)
        field = oP.ReplaceSQL("(", field)
        field = oP.ReplaceSQL(")", field)
        field = oP.ReplaceSQL(",", field)
        field = oP.ReplaceSQL("''", field)
        field = oP.ReplaceSQL("*", field)
        field = oP.ReplaceSQL("-", field)
        field = oP.ReplaceSQL(".", field)
        field = oP.ReplaceSQL("""", field)

        Dim Sql As New StringBuilder
        Dim _PineProductNameTrim As String = ""
        Dim _IsSamePIM As Integer = 0
        Dim listCollectData As New List(Of clsData)
        Dim isExist As New List(Of clsData)
        Dim CollectData As clsData
        For Each itm As RepeaterItem In rpt.Items
            Dim HPineProductNameTrim As HiddenField = itm.FindControl("HPineProductNameTrim")
            Dim chk As CheckBox = itm.FindControl("chk")
            _IsSamePIM = IIf(chk.Checked, 1, 0)
            _PineProductNameTrim = HPineProductNameTrim.Value
            'UPDATE Ent_db.dbo.testByPook SET IsSamePIM = 0 WHERE
            isExist = New List(Of clsData)
            If _IsSamePIM = 0 Then ' ถ้าเป็นตัวเลือกว่าง 
                'ให้มาดูว่าก่อนหน้านี้ อะไหล่ตัวนี้  มีติ๊กเลือก ไปหรือยัง
                'ถ้ามี อย่าไป เอาออก
                isExist = listCollectData.FindAll(Function(x) x.Data1 = _PineProductNameTrim And x.Data2 = 1)
            End If
            If isExist.Count = 0 Then
                Sql.AppendLine(" UPDATE Ent_db.dbo.testByPook SET IsSamePIM = " & _IsSamePIM & " WHERE " & field & " = '" & _PineProductNameTrim & "' ")
            End If


            CollectData = New clsData
            CollectData.Data1 = _PineProductNameTrim
            CollectData.Data2 = _IsSamePIM
            listCollectData.Add(CollectData)
        Next

        Dim con As SqlConnection = DBConnection.connectionEnt '************ ProductID ที่เพิ่มใหม่ทุกตัวต้อง Insert ลง Ent_db  
        con.Open()
        Dim trans As SqlTransaction = con.BeginTransaction()
        Dim clsProducts As New PurchaseLocalStock.clsProducts(con, trans)
        Try
            '---- Insert Products -------
            clsProducts.UpdateSameStatus(Sql.ToString)
            trans.Commit()
            Success = True
        Catch ex As Exception
            trans.Rollback()
            Throw ex
        Finally
            trans = Nothing
            con.Close()
        End Try
        If Success Then
            ClientScript.RegisterClientScriptBlock(Me.GetType(), "Show", "alert('Update Completed');", True)
        End If
    End Sub

    Private Class clsData
        Private _Data1 As String
        Property Data1() As String
            Get
                Return _Data1
            End Get
            Set(ByVal value As String)
                _Data1 = value
            End Set
        End Property

        Private _Data2 As Integer
        Public Property Data2() As Integer
            Get
                Return _Data2
            End Get
            Set(ByVal value As Integer)
                _Data2 = value
            End Set
        End Property

    End Class
End Class
