Imports System.Data.SqlClient
Public Class clsTransfer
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

#Region " Request "
    '(SELECT Top 1 JobID FROM schedule_db.dbo.dl_JobDetail WHERE JobType = 15 AND CompanyID = " & companyID & ") DL ON T.TransferID  = DL.DocID
    Public Function GetJobDetail(ByVal TransferID As Integer, ByVal companyID As String) As DataTable
        Dim ds As New DataSet
        Try
            Dim cSQL As String = "SELECT Top 1 JobID,StationID,DestinationID FROM schedule_db.dbo.dl_JobDetail " & _
                                " WHERE JobType = 15 " & _
                                " AND CompanyID = " & companyID & _
                                " AND DocID = " & TransferID

            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function
    Public Function GetJobID(ByVal TransferID As Integer, ByVal companyID As String) As String
        Dim ds As New DataSet
        Try
            Dim cSQL As String = "SELECT Top 1 JobID  FROM schedule_db.dbo.dl_JobDetail " & _
                                " WHERE JobType = 15 " & _
                                " AND CompanyID = " & companyID & _
                                " AND DocID = " & TransferID

            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As String = ""
            ' If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj IsNot DBNull.Value And obj <> Nothing Then
                result = obj.ToString
            End If
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            '  conn.Close()
        End Try
    End Function
#End Region

#Region " SELECT "
    Public Function GetTransfer(ByVal TransferID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT * "
            cSQL &= " FROM off_StockTransfer "
            cSQL &= " WHERE TransferID = " & TransferID
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetTransferDetail(ByVal TransferID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT * "
            cSQL &= " FROM off_StockTransferDetail  "
            cSQL &= " WHERE TransferID = " & TransferID
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetTransferList(ByVal Condition As String, ByVal OrderBy As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim dt As New DataTable
            Dim cSQL As String = ""
            cSQL = " SELECT     TDetail.TransferID, TDetail.ItemNo, TDetail.FromProductID, TDetail.FromProductName, TDetail.FromLotID, TDetail.FromLotSupplier, "
            cSQL &= "           TDetail.FromLotShipment, TDetail.FromQuantity, TDetail.FromUnit, TDetail.FromUnitCost, TDetail.FromUnitCostBaht, TDetail.FromMUnit, "
            cSQL &= "           TDetail.FromMFGDate, TDetail.FromPurchaseID, TDetail.FromDateOrder, TDetail.ToLotID,  "
            cSQL &= "           T.FromTransferDate, T.FromCompanyID, T.FromWHID , T.FromStation ,T.FromUserName, T.FromEditDate, T.FromUpdateStock,  "
            cSQL &= "           T.ToTransferDate, T.ToCompanyID, T.ToUserName, T.ToEditDate, T.ToUpdateStock, T.ToWHID  , T.ToStation,"
            cSQL &= "           Job.JobID "
            cSQL &= " FROM       off_StockTransferDetail AS TDetail INNER JOIN off_StockTransfer AS T "
            cSQL &= "           ON TDetail.TransferID = T.TransferID"
            cSQL &= "           LEFT JOIN (SELECT DISTINCT JobID,DocID,CompanyID FROM schedule_db.dbo.dl_JobDetail WHERE JobType = 15) AS Job "
            cSQL &= "           ON T.TransferID = Job.DocID AND T.FromCompanyID = Job.CompanyID "
            If Condition <> "" Then
                cSQL &= " WHERE   " & Condition
            End If
            If OrderBy <> "" Then
                cSQL &= " ORDER BY   " & OrderBy
            End If
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            dt = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Throw ex
        End Try
    End Function


    Public Function GetBlankDetailDT() As DataTable
        Dim dt As DataTable = New DataTable
        With dt
            .Columns.Add(New DataColumn("TransferID", Type.GetType("System.Int32")))
            .Columns.Add(New DataColumn("ItemNo", Type.GetType("System.Int32")))
            .Columns.Add(New DataColumn("FromProductID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("FromProductName", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("FromLotID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("FromLotSupplier", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("FromLotShipment", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("FromQuantity", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("FromUnit", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("FromUnitCost", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("FromUnitCostBaht", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("FromMUnit", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("FromMFGDate", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("FromPurchaseID", Type.GetType("System.Int32")))
            .Columns.Add(New DataColumn("FromDateOrder", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("ToLotID", Type.GetType("System.Int32")))
        End With
        Return dt
    End Function


    Public Function GetMaxTransferID() As Integer
        Try
            Dim cSQL As String = "SELECT MAX(TransferID) AS MaxID FROM off_StockTransfer "
            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As Integer
            Dim CurrRunningNo As String
            Dim TempRunningNo As String
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            Dim th As System.Globalization.CultureInfo = System.Globalization.CultureInfo.GetCultureInfo("th-TH")
            Dim dateYear As String = Date.Today.ToString("yyyyMM", th)
            ' Dim dateYear2Digit As String = dateYear.Substring(dateYear.Length - 2, 2)
            If obj Is DBNull.Value Then
                result = dateYear & "001"
            Else
                CurrRunningNo = obj.ToString.Substring(6, 3)
                TempRunningNo = CInt(CurrRunningNo) + 1
                result = dateYear & TempRunningNo.PadLeft(3, "0")
            End If
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    

    Public Function GetFromUpdateStock(ByVal TransferID As Integer) As Boolean
        Try
            Dim cSQL As String = "SELECT FromUpdateStock  FROM off_StockTransfer WHERE TransferID = " & TransferID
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
    Public Function GetToUpdateStock(ByVal TransferID As Integer) As Boolean
        Try
            Dim cSQL As String = "SELECT ToUpdateStock  FROM off_StockTransfer WHERE TransferID = " & TransferID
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



#Region " Head "
    ' ---------------- ฝั่ง From ---------------------
    Public Sub InsertFrom(ByVal TransferID As Integer, ByVal FromTransferDate As DateTime, ByVal FromCompanyID As Integer, ByVal FromWHID As String, ByVal FromStation As String, ByVal FromUserName As String, ByVal FromEditDate As DateTime _
                           , ByVal ToCompanyID As String)
        Try
            Dim cSQL As String = ""
            cSQL = "  INSERT INTO  off_StockTransfer (  TransferID, FromTransferDate, FromCompanyID, FromWHID, FromStation, FromUserName, FromEditDate, FromUpdateStock  " & _
            "                                       ,ToCompanyID  " & _
            "                                     ) " & _
            "         VALUES " & _
            "                                    ( @TransferID, @FromTransferDate, @FromCompanyID, @FromWHID, @FromStation, @FromUserName, @FromEditDate, 0 " & _
            "                                       ,@ToCompanyID  " & _
            "                                     ) "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@TransferID", TransferID)
            cmd.Parameters.AddWithValue("@FromTransferDate", FromTransferDate)
            cmd.Parameters.AddWithValue("@FromCompanyID", FromCompanyID)
            cmd.Parameters.AddWithValue("@FromWHID", FromWHID)
            cmd.Parameters.AddWithValue("@FromStation", FromStation)
            cmd.Parameters.AddWithValue("@FromUserName", FromUserName)
            cmd.Parameters.AddWithValue("@FromEditDate", FromEditDate)
            cmd.Parameters.AddWithValue("@ToCompanyID", ToCompanyID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub UpdateFrom(ByVal TransferID As Integer, ByVal FromTransferDate As DateTime, ByVal FromCompanyID As String, ByVal FromWHID As String, ByVal FromStation As String, ByVal FromUserName As String, ByVal FromEditDate As DateTime, ByVal ToCompanyID As String)
        Try
            Dim cSQL As String = ""
            cSQL = " UPDATE  off_StockTransfer SET " & _
            "  FromTransferDate = @FromTransferDate," & _
            "  FromCompanyID = @FromCompanyID," & _
            "  FromWHID = @FromWHID," & _
            "  FromStation = @FromStation," & _
            "  FromUserName = @FromUserName," & _
            "  FromEditDate = @FromEditDate," & _
            "  ToCompanyID = @ToCompanyID" & _
            " WHERE TransferID = @TransferID "

            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@TransferID", TransferID)
            cmd.Parameters.AddWithValue("@FromTransferDate", FromTransferDate)
            cmd.Parameters.AddWithValue("@FromCompanyID", FromCompanyID)
            cmd.Parameters.AddWithValue("@FromWHID", FromWHID)
            cmd.Parameters.AddWithValue("@FromStation", FromStation)
            cmd.Parameters.AddWithValue("@FromUserName", FromUserName)
            cmd.Parameters.AddWithValue("@FromEditDate", FromEditDate)
            cmd.Parameters.AddWithValue("@ToCompanyID", ToCompanyID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub UpdateUpdateStockFrom(ByVal TransferID As Integer, ByVal FromUpdateStock As Boolean)
        Try
            Dim cSQL As String = ""
            cSQL = " UPDATE  off_StockTransfer SET " & _
            "  FromUpdateStock = @FromUpdateStock" & _
            "  WHERE TransferID = @TransferID "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@TransferID", TransferID)
            cmd.Parameters.AddWithValue("@FromUpdateStock", FromUpdateStock)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    ' ---------------- ฝั่ง To ---------------------
    Public Sub UpdateTo(ByVal TransferID As Integer, ByVal ToTransferDate As DateTime, ByVal ToWHID As String, ByVal ToStation As String, ByVal ToUserName As String, ByVal ToEditDate As DateTime)
        Try
            Dim cSQL As String = ""
            cSQL = " UPDATE  off_StockTransfer SET " & _
            "  ToTransferDate = @ToTransferDate," & _
            "  ToWHID = @ToWHID," & _
            "  ToStation = @ToStation," & _
            "  ToUserName = @ToUserName," & _
            "  ToEditDate = @ToEditDate " & _
            " WHERE TransferID = @TransferID "

            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@TransferID", TransferID)
            If ToTransferDate = DateTime.MinValue Then
                cmd.Parameters.AddWithValue("@ToTransferDate", DBNull.Value)
            Else
                cmd.Parameters.AddWithValue("@ToTransferDate", ToTransferDate)
            End If
            cmd.Parameters.AddWithValue("@ToWHID", ToWHID)
            cmd.Parameters.AddWithValue("@ToStation", ToStation)
            cmd.Parameters.AddWithValue("@ToUserName", ToUserName)
            If ToEditDate = DateTime.MinValue Then
                cmd.Parameters.AddWithValue("@ToEditDate", DBNull.Value)
            Else
                cmd.Parameters.AddWithValue("@ToEditDate", ToEditDate)
            End If

            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub UpdateUpdateStockTo(ByVal TransferID As Integer, ByVal ToUpdateStock As Boolean)
        Try
            Dim cSQL As String = ""
            cSQL = " UPDATE  off_StockTransfer SET " & _
            "  ToUpdateStock = @ToUpdateStock" & _
            "  WHERE TransferID = @TransferID "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@TransferID", TransferID)
            cmd.Parameters.AddWithValue("@ToUpdateStock", ToUpdateStock)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub UpdateToLotID(ByVal TransferID As Integer, ByVal ItemNo As Integer, ByVal ToLotID As Integer)
        Try
            Dim cSQL As String = ""
            cSQL = " UPDATE  off_StockTransferDetail SET " & _
            "  ToLotID = @ToLotID" & _
            "  WHERE TransferID = @TransferID "
            If ItemNo <> 0 Then : cSQL &= " AND ItemNo = @ItemNo " : End If
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@TransferID", TransferID)
            If ItemNo <> 0 Then : cmd.Parameters.AddWithValue("@ItemNo", ItemNo) : End If
            cmd.Parameters.AddWithValue("@ToLotID", ToLotID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    
    Public Sub DelTransfer(ByVal TransferID As Integer)
        Try
            Dim cSQL As String = ""
            cSQL = " DELETE FROM off_StockTransfer " & _
            "        WHERE TransferID = @TransferID"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@TransferID", TransferID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub



#End Region
#Region " Detail "
    Public Sub InsertTransferDetail(ByVal TransferID As Integer, ByVal ItemNo As Integer, ByVal FromProductID As String, ByVal FromProductName As String, ByVal FromLotID As Integer, ByVal FromLotSupplier As String, ByVal FromLotShipment As String _
                           , ByVal FromQuantity As Double, ByVal FromUnit As String, ByVal FromUnitCost As Double, ByVal FromUnitCostBaht As Double, ByVal FromMUnit As String, ByVal FromMFGDate As String, ByVal FromPurchaseID As Integer, ByVal FromDateOrder As String)
        Try
            Dim cSQL As String = ""
            cSQL = "  INSERT INTO  off_StockTransferDetail (  TransferID, ItemNo, FromProductID, FromProductName, FromLotID, FromLotSupplier, FromLotShipment  " & _
            "                                           , FromQuantity, FromUnit, FromUnitCost, FromUnitCostBaht, FromMUnit, FromMFGDate, FromPurchaseID, FromDateOrder   " & _
            "                                           ) " & _
            "         VALUES " & _
            "                                           ( @TransferID, @ItemNo, @FromProductID, @FromProductName, @FromLotID, @FromLotSupplier, @FromLotShipment  " & _
            "                                           , @FromQuantity, @FromUnit, @FromUnitCost, @FromUnitCostBaht, @FromMUnit, @FromMFGDate, @FromPurchaseID, @FromDateOrder   " & _
            "                                           ) "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@TransferID", TransferID)
            cmd.Parameters.AddWithValue("@ItemNo", ItemNo)
            cmd.Parameters.AddWithValue("@FromProductID", FromProductID)
            cmd.Parameters.AddWithValue("@FromProductName", FromProductName)
            cmd.Parameters.AddWithValue("@FromLotID", FromLotID)
            cmd.Parameters.AddWithValue("@FromLotSupplier", FromLotSupplier)
            cmd.Parameters.AddWithValue("@FromLotShipment", FromLotShipment)
            cmd.Parameters.AddWithValue("@FromQuantity", FromQuantity)
            cmd.Parameters.AddWithValue("@FromUnit", FromUnit)
            cmd.Parameters.AddWithValue("@FromUnitCost", FromUnitCost)
            cmd.Parameters.AddWithValue("@FromUnitCostBaht", FromUnitCostBaht)
            cmd.Parameters.AddWithValue("@FromMUnit", FromMUnit)
            cmd.Parameters.AddWithValue("@FromMFGDate", IIf(FromMFGDate <> "", FromMFGDate, DBNull.Value))
            cmd.Parameters.AddWithValue("@FromPurchaseID", FromPurchaseID)
            cmd.Parameters.AddWithValue("@FromDateOrder", IIf(FromDateOrder <> "", FromDateOrder, DBNull.Value))
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DelTransferDetail(ByVal TransferID As Integer)
        Try
            Dim cSQL As String = ""
            cSQL = " DELETE FROM off_StockTransferDetail " & _
            "        WHERE TransferID = @TransferID"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@TransferID", TransferID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region
End Class
