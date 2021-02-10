Imports System.Data.SqlClient
Public Class clsPurchaseReceive
    Private conn As SqlConnection
    Public Property Connection() As SqlConnection
        Get
            Return conn
        End Get
        Set(ByVal value As SqlConnection)
            conn = value
        End Set
    End Property

    Private trn As SqlTransaction
    Public Property Transaction() As SqlTransaction
        Get
            Return trn
        End Get
        Set(ByVal value As SqlTransaction)
            trn = value
        End Set
    End Property

    Public Sub New(ByVal Connection As SqlConnection)
        conn = Connection
    End Sub

    Public Sub New(ByVal Connection As SqlConnection, ByVal Transaction As SqlTransaction)
        conn = Connection
        trn = Transaction
    End Sub



#Region " PurchaseReceive & PurchaseReceiveDetail "
    Public Function GetReceivePendding() As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT     ReceiveID, ReceiveDate, R.PurchaseID, R.RevisionID, P.DateOrder, R.UpdateStock, R.EditBy, R.EditDate, ReceiveBy, P.SupplierID, S.SupplierName, P.InvNo, P.LotShipment, R.CheckBy, R.CheckDate, P.PurchaseOfficer, ISNULL(R.isCheck,0) isCheck  "
            cSQL &= " FROM      PurchaseReceive R INNER JOIN Purchasing P ON R.PurchaseID = P.PurchaseID AND R.RevisionID = P.RevisionID "
            cSQL &= "           INNER JOIN Supplier S ON P.SupplierID = S.SupplierID  "
            cSQL &= "WHERE ISNULL(Approve,0) = 0 ORDER BY ReceiveDate DESC "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetReceive(ByVal ReceiveID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT     ReceiveID, ReceiveDate, PurchaseID, RevisionID, DateOrder, UpdateStock, EditBy, EditDate, ReceiveBy "
            cSQL &= " FROM      PurchaseReceive  "
            cSQL &= " WHERE     ReceiveID = " & ReceiveID
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetReceiveDetail(ByVal ReceiveID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT     ReceiveDetailID, ReceiveID, ItemNo, ProductID, LotID, LotSupplier, WHID, Quantity, Note "
            cSQL &= " FROM      PurchaseReceiveDetail  "
            cSQL &= " WHERE     ReceiveID = " & ReceiveID
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetReceiveAndDetail(ByVal ID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT     PurchaseReceive.ReceiveID, PurchaseReceive.ReceiveDate, PurchaseReceive.PurchaseID, PurchaseReceive.RevisionID, PurchaseReceive.DateOrder, PurchaseReceive.UpdateStock, PurchaseReceive.EditBy, PurchaseReceive.EditDate, PurchaseReceive.ReceiveBy "
            cSQL &= "           PurchaseReceiveDetail.ReceiveDetailID, PurchaseReceiveDetail.ItemNo, PurchaseReceiveDetail.ProductID, PurchaseReceiveDetail.LotID, PurchaseReceiveDetail.WHID, "
            cSQL &= "           PurchaseReceiveDetail.Quantity,PurchaseReceiveDetail.Note,  "
            cSQL &= "           Products.ProductName"
            cSQL &= " FROM      PurchaseReceive INNER JOIN  PurchaseReceiveDetail ON PurchaseReceive.ReceiveID = PurchaseReceiveDetail.ReceiveID "
            cSQL &= "           LEFT  JOIN  Products    ON PurchaseReceiveDetail.ProductID  = Products.ProductID"
            cSQL &= "  ORDER BY PurchaseReceiveDetail.ItemNo                "
            If cSQL = "" Then
                Return New DataTable
            End If
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetReceiveByPO(ByVal PurchaseID As Integer, ByVal RevisionID As Integer) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = "	SELECT     PurchaseReceive.* "
            cSQL &= "	FROM       PurchaseReceive  "
            cSQL &= "	WHERE       "
            cSQL &= "               PurchaseID = " & PurchaseID
            cSQL &= "       AND     RevisionID = " & RevisionID

            If cSQL = "" Then
                Return New DataTable
            End If
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetReceiveDetailByPO(ByVal PurchaseID As Integer, ByVal RevisionID As Integer, Optional ByVal UpdateStock As String = "") As DataTable

        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""

            cSQL &= "	SELECT     PurchaseReceive.ReceiveID , PurchaseReceive.PurchaseID, PurchaseReceive.RevisionID,  PurchaseReceiveDetail.ItemNo, PurchaseReceiveDetail.ReceiveDetailID,   "
            cSQL &= "	           PurchaseReceiveDetail.LotID  , PurchaseReceiveDetail.WHID , PurchaseReceiveDetail.Quantity , PurchaseReceiveDetail.Note, PurchaseReceiveDetail.LotSupplier "
            cSQL &= "	FROM       PurchaseReceive INNER JOIN PurchaseReceiveDetail ON PurchaseReceive.ReceiveID = PurchaseReceiveDetail.ReceiveID"
            cSQL &= "	WHERE       "
            cSQL &= "               PurchaseReceive.PurchaseID = " & PurchaseID
            cSQL &= "       AND     PurchaseReceive.RevisionID = " & RevisionID
            If UpdateStock <> "" Then ' 1 = true ,0 = false
                cSQL &= "       AND     PurchaseReceive.UpdateStock = " & UpdateStock
            End If


            Dim adapter As New SqlDataAdapter(cSQL, conn)
            If trn IsNot Nothing Then
                adapter.SelectCommand.Transaction = trn
            End If

            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetReceiveByPOItemNo(ByVal ReceiveID As Integer, ByVal ItemNo As Integer) As DataTable
        'ItemNo เช่น No ใน Table DetailPurchasing
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""

            cSQL &= "	SELECT     PurchaseReceive.ReceiveID , PurchaseReceive.PurchaseID, PurchaseReceive.RevisionID,  PurchaseReceiveDetail.ReceiveDetailID,   "
            cSQL &= "	           PurchaseReceiveDetail.LotID, PurchaseReceiveDetail.LotSupplier  , PurchaseReceiveDetail.WHID  , PurchaseReceiveDetail.Quantity , PurchaseReceiveDetail.Note "
            cSQL &= "	FROM       PurchaseReceive INNER JOIN PurchaseReceiveDetail ON PurchaseReceive.ReceiveID = PurchaseReceiveDetail.ReceiveID"
            cSQL &= " WHERE     PurchaseReceive.ReceiveID =  " & ReceiveID
            cSQL &= "      AND  PurchaseReceiveDetail.ItemNo = " & ItemNo

            If cSQL = "" Then
                Return New DataTable
            End If
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            If trn IsNot Nothing Then
                adapter.SelectCommand.Transaction = trn
            End If

            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetReceiveTotalQtyByPOItemNo(ByVal ReceiveID As Integer, ByVal ItemNo As Integer) As DataTable
        'ItemNo เช่น No ใน Table DetailPurchasing
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""

            cSQL &= "   SELECT R.ReceiveID ,P.ProductID ,P.ProductNameShow ,L.LotID ,L.LotSupplier ,SUM(RD.Quantity) Quantity ,P.Unit
           	            FROM       PurchaseReceive R INNER JOIN PurchaseReceiveDetail RD ON R.ReceiveID = RD.ReceiveID
					               INNER JOIN Lot L ON  RD.LotID = L.LotID
					               INNER JOIN Products P ON L.ProductID = P.ProductID 
                        WHERE     R.ReceiveID = " & ReceiveID & " AND  RD.ItemNo = " & ItemNo & "
			            GROUP BY R.ReceiveID ,P.ProductID ,P.ProductNameShow ,L.LotID ,L.LotSupplier, P.Unit"

            If cSQL = "" Then
                Return New DataTable
            End If
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            If trn IsNot Nothing Then
                adapter.SelectCommand.Transaction = trn
            End If

            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetReceiveExist2(ByVal PurchaseID As String, ByVal RevisionID As String) As Boolean
        Dim Output As Boolean = False 'Default ว่ายังไม่มีข้อมูลซ้ำ
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " Select   Top 1  ReceiveID "
            cSQL &= " FROM      PurchaseReceive "
            cSQL &= " WHERE "
            cSQL &= " PurchaseID = " & PurchaseID
            cSQL &= " And RevisionID = " & RevisionID

            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)

            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj Is DBNull.Value Or obj Is Nothing Then
                Output = False
            Else
                Output = True
            End If
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
        Return Output
    End Function
    Public Function GetReceiveExist(ByVal PurchaseID As String, ByVal ReceiveDate As Date, Optional ByVal RevisionID As Integer = 0, Optional ByVal ReceiveIDExcept As Integer = -1) As Boolean
        Dim Output As Boolean = False 'Default ว่ายังไม่มีข้อมูลซ้ำ
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " Select   Top 1  ReceiveID "
            cSQL &= " FROM      PurchaseReceive "
            cSQL &= " WHERE "
            cSQL &= " PurchaseID = " & PurchaseID
            cSQL &= " And YEAR(ReceiveDate) = " & Year(ReceiveDate) & " And Month(ReceiveDate) = " & Month(ReceiveDate) & " And day(ReceiveDate) = " & Day(ReceiveDate)
            cSQL &= " And RevisionID = " & RevisionID
            If ReceiveIDExcept <> -1 Then
                cSQL &= " And ReceiveID Not In (" & ReceiveIDExcept & ")"
            End If

            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)

            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj Is DBNull.Value Or obj Is Nothing Then
                Output = False
            Else
                Output = True
            End If
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
        Return Output
    End Function


    Public Shared Function GetBlankDetailDT() As DataTable
        Dim dt As DataTable = New DataTable
        With dt
            .Columns.Add(New DataColumn("ReceiveDetailID", Type.GetType("System.Int32")))
            .Columns.Add(New DataColumn("ReceiveID", Type.GetType("System.Int32")))
            .Columns.Add(New DataColumn("ItemNo", Type.GetType("System.Int32")))
            .Columns.Add(New DataColumn("ProductID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("LotID", Type.GetType("System.Int32")))
            .Columns.Add(New DataColumn("LotSupplier", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("WHID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("Quantity", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("Note", Type.GetType("System.String")))
        End With
        Return dt
    End Function


    Public Function GetMaxReceiveID(ReceiveDate As Date) As Integer
        Try
            Dim cSQL As String = "Select MAX(ReceiveID) As MaxID FROM PurchaseReceive WHERE YEAR(ReceiveDate) = " & ReceiveDate.Year
            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As Integer
            Dim CurrPrefix As String
            Dim CurrRunningNo As String
            Dim TempRunningNo As String
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            Dim th As System.Globalization.CultureInfo = System.Globalization.CultureInfo.GetCultureInfo("th-TH")
            Dim dateYear As String = Date.Today.ToString("yyyy", th)
            Dim dateYear2Digit As String = dateYear.Substring(dateYear.Length - 2, 2)
            If obj Is DBNull.Value Then
                result = dateYear2Digit & "00001"
            Else
                CurrRunningNo = obj.ToString.Substring(2, 5)
                TempRunningNo = CInt(CurrRunningNo) + 1
                result = dateYear2Digit & TempRunningNo.PadLeft(5, "0")
            End If
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function GetMaxReceiveDetailID() As Integer
        Try
            Dim cSQL As String = "Select MAX(ReceiveDetailID) As MaxID FROM PurchaseReceiveDetail "
            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As Integer
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj Is DBNull.Value Then
                result = 1
            Else
                result = CInt(obj) + 1
            End If
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function GetUpdateStatus(ByVal ReceiveID As Integer) As Integer
        Try
            Dim cSQL As String = "Select UpdateStock  FROM PurchaseReceive WHERE ReceiveID = " & ReceiveID
            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As Boolean = False
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            result = cmd.ExecuteScalar
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function


#End Region



#Region " Insert & Update Products "
    Public Sub InsertReceive(ByVal ReceiveID As Integer, _
                                    ByVal ReceiveDate As DateTime, ByVal PurchaseID As Integer, ByVal RevisionID As Integer, ByVal DateOrder As DateTime, _
                                    ByVal UpdateStock As Boolean, ByVal EditBy As String, ByVal EditDate As DateTime, _
                                    ByVal ReceiveBy As String)
        Try
            Dim cSQL As String = ""
            cSQL = "  INSERT INTO  PurchaseReceive ( ReceiveID, ReceiveDate, PurchaseID, RevisionID, DateOrder, UpdateStock, EditBy, EditDate, ReceiveBy) "
            cSQL &= "   VALUES "
            cSQL &= "                   ( @ReceiveID, @ReceiveDate, @PurchaseID, @RevisionID, @DateOrder, @UpdateStock, @EditBy, @EditDate, @ReceiveBy) "

            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@ReceiveID", ReceiveID)
            cmd.Parameters.AddWithValue("@ReceiveDate", ReceiveDate)
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@RevisionID", RevisionID)
            cmd.Parameters.AddWithValue("@DateOrder", DateOrder)
            cmd.Parameters.AddWithValue("@UpdateStock", UpdateStock)
            cmd.Parameters.AddWithValue("@EditBy", EditBy)
            cmd.Parameters.AddWithValue("@EditDate", EditDate)
            cmd.Parameters.AddWithValue("@ReceiveBy", ReceiveBy)

            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub InsertReceiveDetailID(ByVal ReceiveDetailID As Integer, ByVal ReceiveID As Integer, ByVal ItemNo As Integer,
                                    ByVal ProductID As String, ByVal LotID As Integer, ByVal WHID As String, ByVal Quantity As Double,
                                    ByVal Note As String, LotSupplier As String)
        Try
            Dim cSQL As String = ""
            cSQL = "  INSERT INTO  PurchaseReceiveDetail ( ReceiveDetailID, ReceiveID, ItemNo, ProductID, LotID, WHID, Quantity, Note, LotSupplier) "
            cSQL &= "   VALUES "
            cSQL &= "                   ( @ReceiveDetailID, @ReceiveID, @ItemNo, @ProductID, @LotID, @WHID, @Quantity, @Note, @LotSupplier) "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@ReceiveDetailID", ReceiveDetailID)
            cmd.Parameters.AddWithValue("@ReceiveID", ReceiveID)
            cmd.Parameters.AddWithValue("@ItemNo", ItemNo)
            cmd.Parameters.AddWithValue("@ProductID", ProductID)
            cmd.Parameters.AddWithValue("@LotID", LotID)
            cmd.Parameters.AddWithValue("@WHID", WHID)
            cmd.Parameters.AddWithValue("@Quantity", Quantity)
            cmd.Parameters.AddWithValue("@Note", Note)
            cmd.Parameters.AddWithValue("@LotSupplier", LotSupplier)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UpdateReceive(ByVal ReceiveID As Integer, _
                                    ByVal ReceiveDate As DateTime, ByVal PurchaseID As Integer, ByVal RevisionID As Integer, ByVal DateOrder As DateTime, _
                                    ByVal UpdateStock As Boolean, ByVal EditBy As String, ByVal EditDate As DateTime, _
                                    ByVal ReceiveBy As String)
        ' ถ้าใส่ Param แบบ Nothing มา จะไม่ Update ค่าเลย
        Try
            Dim cSQL As String = ""
            cSQL = "  UPDATE PurchaseReceive Set   "
            cSQL &= " UpdateStock  = @UpdateStock " ' ถ้ายัง update ข้อมูลได้ แสดงว่ายัง ไม่เสร็จ
            If ReceiveDate <> Nothing Then : cSQL &= "    ,ReceiveDate = @ReceiveDate " : End If
            If PurchaseID <> Nothing Then : cSQL &= "        ,PurchaseID  = @PurchaseID " : End If
            If RevisionID <> Nothing Then : cSQL &= "       ,RevisionID  = @RevisionID " : End If
            If DateOrder <> Nothing Then : cSQL &= "      ,DateOrder  = @DateOrder " : End If
            If EditBy <> Nothing Then : cSQL &= "       ,EditBy  = @EditBy " : End If
            If EditDate <> Nothing Then : cSQL &= "     ,EditDate  = @EditDate " : End If
            If ReceiveBy <> Nothing Then : cSQL &= "    ,ReceiveBy  = @ReceiveBy " : End If
            cSQL &= " WHERE ReceiveID = " & ReceiveID

            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@ReceiveID", ReceiveID)
            cmd.Parameters.AddWithValue("@UpdateStock", UpdateStock)
            If ReceiveDate <> Nothing Then : cmd.Parameters.AddWithValue("@ReceiveDate", ReceiveDate) : End If
            If PurchaseID <> Nothing Then : cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID) : End If
            If RevisionID <> Nothing Then : cmd.Parameters.AddWithValue("@RevisionID", RevisionID) : End If
            If DateOrder <> Nothing Then : cmd.Parameters.AddWithValue("@DateOrder", DateOrder) : End If
            If EditBy <> Nothing Then : cmd.Parameters.AddWithValue("@EditBy", EditBy) : End If
            If EditDate <> Nothing Then : cmd.Parameters.AddWithValue("@EditDate", EditDate) : End If
            If ReceiveBy <> Nothing Then : cmd.Parameters.AddWithValue("@ReceiveBy", ReceiveBy) : End If

            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub



    Public Sub DeleteReceive(ByVal ReceiveID As Integer)
        Try
            Dim cSQL As String = "DELETE FROM PurchaseReceive WHERE ReceiveID  =  " & ReceiveID
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub DeleteReceiveDetail(ByVal ReceiveID As Integer)
        Try
            Dim cSQL As String = "DELETE FROM PurchaseReceiveDetail WHERE ReceiveID  =  " & ReceiveID
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UpdateActiveStatus(ByVal ReceiveID As Integer, ByVal UpdateStock As Boolean)
        Try
            Dim cSQL As String = ""

            cSQL = "  UPDATE PurchaseReceive Set  "
            cSQL &= " 	     UpdateStock = @UpdateStock, "
            cSQL &= " 	     isCheck = 0, "
            cSQL &= " 	     CheckBy = NULL, "
            cSQL &= " 	     CheckDate = NULL, "
            cSQL &= " 	     Approve = 0, "
            cSQL &= " 	     ApproveBy = NULL, "
            cSQL &= " 	     ApproveDate = NULL "
            cSQL &= " WHERE ReceiveID = @ReceiveID  "

            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@ReceiveID", ReceiveID)
            cmd.Parameters.AddWithValue("@UpdateStock", UpdateStock)
            cmd.ExecuteNonQuery()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub UpdateApprove(ByVal ReceiveID As Integer, ByVal Approve As Boolean, ByVal username As String, ByVal dDate As Date)
        Try
            Dim cSQL As String = ""

            cSQL = "  UPDATE PurchaseReceive Set  "
            cSQL &= " 	     Approve = @Approve, "
            cSQL &= " 	     ApproveBy = @ApproveBy, "
            cSQL &= " 	     ApproveDate = @ApproveDate "
            cSQL &= " WHERE ReceiveID = @ReceiveID  "

            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@ReceiveID", ReceiveID)
            cmd.Parameters.AddWithValue("@Approve", Approve)
            cmd.Parameters.AddWithValue("@ApproveBy", username)
            cmd.Parameters.AddWithValue("@ApproveDate", dDate)
            cmd.ExecuteNonQuery()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub UpdateCheck(ByVal ReceiveID As Integer, ByVal isCheck As Boolean, ByVal username As String, ByVal dDate As Date)
        Try
            Dim cSQL As String = ""

            cSQL = "  UPDATE PurchaseReceive Set  "
            cSQL &= " 	     isCheck = @isCheck, "
            cSQL &= " 	     CheckBy = @CheckBy, "
            cSQL &= " 	     CheckDate = @CheckDate "
            cSQL &= " WHERE ReceiveID = @ReceiveID  "

            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@ReceiveID", ReceiveID)
            cmd.Parameters.AddWithValue("@isCheck", isCheck)
            cmd.Parameters.AddWithValue("@CheckBy", username)
            cmd.Parameters.AddWithValue("@CheckDate", dDate)
            cmd.ExecuteNonQuery()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub UpdateLot(ByVal ReceiveID As Integer, ByVal ItemNo As Integer, ByVal LotID As Integer, LotSupplier As String)
        Try
            Dim cSQL As String = ""

            cSQL = "  UPDATE PurchaseReceiveDetail Set  "
            cSQL &= " 	     LotID = " & LotID
            cSQL &= " 	    ,LotSupplier = '" & LotSupplier & "'"
            cSQL &= " WHERE   ReceiveID = " & ReceiveID
            If ItemNo > 0 Then
                cSQL &= "     AND ItemNo = " & ItemNo
            End If


            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If

            cmd.ExecuteNonQuery()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub



#End Region

End Class
