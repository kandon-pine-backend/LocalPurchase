Imports System.Data.SqlClient

Public Class clsComparePrice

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

#Region "Compare Price"

    Public Function GetCompareItemList(ByVal compareID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT *,0 Price,0 Discount, 0 Amount, 0 AmountDiscount FROM CompareItem WHERE compareID = '" & compareID & "'"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetDataViewCompare(ByVal compareID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT CP.CompareID,CP.CompareDate,CPI.PRNO,CPI.NO,PR.RequestDate,CP.Comment,CP.PurchaseOfficer,CPI.ItemNo,CPI.Detail,CPI.PurchaseID,CPI.PurchaseItem,CPI.Quantity,CPI.Unit " & _
            ",OldPrice,CPS.SupplierID,S.SupplierName,TotalDiscount,TotalPrice,GrandTotal,PriceCondition,SpecCondition,PaymentCondition " & _
            ",TimeDeliveryCondition,WarrantyCondition,ServiceCondition,CPSD.Price,Discount,Amount,PRD.PurchaseID NEWPOID " & _
            "FROM ComparePrice CP INNER JOIN CompareItem CPI ON CP.CompareID = CPI.CompareID INNER JOIN CompareSupplier CPS " & _
            "ON CP.CompareID = CPS.CompareID LEFT JOIN Supplier S ON CPS.SupplierID = S.SupplierID " & _
            "LEFT  JOIN CompareSupplierDetail CPSD ON CPI.CompareID = CPSD.CompareID AND CPI.NO = CPSD.NO AND CPS.SupplierID = CPSD.SupplierID " & _
            "LEFT JOIN PurchaseRequest PR ON CPI.PRNO = PR.PRNO INNER JOIN PurchaseRequestDetail PRD ON PR.PRNO = PRD.PRNO AND CPI.ItemNo = PRD.ItemNo " & _
            "WHERE CP.CompareID = '" & compareID & "' Order by NO,CPS.SupplierID  ASC"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetDataViewCompare(ByVal compareID As String, ByVal SupplierID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT CP.CompareID,CP.CompareDate,CPI.PRNO,CPI.NO,PR.RequestDate,CP.Comment,CP.PurchaseOfficer,CPI.ItemNo,Detail,CPI.PurchaseID,CPI.PurchaseItem,CPI.Quantity,Unit " & _
           ",OldPrice,CPS.SupplierID,S.SupplierName,TotalDiscount,TotalPrice,GrandTotal,PriceCondition,SpecCondition,PaymentCondition " & _
           ",TimeDeliveryCondition,WarrantyCondition,ServiceCondition,ISNULL(Price,0)Price,ISNULL(Discount,0)DisCount,ISNULL(Amount,0)Amount,ISNULL(AmountDiscount,0) AmountDiscount " & _
           "FROM ComparePrice CP INNER JOIN CompareItem CPI ON CP.CompareID = CPI.CompareID INNER JOIN CompareSupplier CPS " & _
           "ON CP.CompareID = CPS.CompareID LEFT JOIN Supplier S ON CPS.SupplierID = S.SupplierID " & _
           "LEFT  JOIN CompareSupplierDetail CPSD ON CPI.CompareID = CPSD.CompareID AND CPI.NO = CPSD.NO AND CPS.SupplierID = CPSD.SupplierID " & _
           "LEFT JOIN PurchaseRequest PR ON CPI.PRNO = PR.PRNO " & _
           "WHERE CP.CompareID = '" & compareID & "' AND CPS.SupplierID = '" & SupplierID & "' Order by NO ASC"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetDataCompare(ByVal compareID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT * FROM ComparePrice WHERE CompareID = '" & compareID & "'"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetDataCompareSupplier(ByVal compareID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT CompareID ,CS.SupplierID,S.SupplierName from CompareSupplier CS " & _
                                 "LEFT JOIN Supplier S ON CS.SupplierID = S.SupplierID  WHERE CompareID = '" & compareID & "'"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetDataCompareSupplier(ByVal compareID As String, ByVal SupplierID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT * FROM CompareSupplier CS " & _
                                 "WHERE CS.CompareID = '" & compareID & "' AND CS.SupplierID = '" & SupplierID & "'"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetListCompare(ByVal Month As Integer, ByVal year As Integer) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT DISTINCT CP.CompareID,CP.CompareDate,PR.PRNO,CP.Comment,CP.PurchaseOfficer,PR.RequestDate " & _
                                 ",CI.PurchaseID,TEMP.QuantitySupplier ,PRD.PurchaseID NEWPOID FROM ComparePrice CP INNER JOIN CompareItem CI ON CP.CompareID = CI.CompareID LEFT JOIN PurchaseRequest PR ON CI.PRNO = PR.PRNO INNER JOIN PurchaseRequestDetail PRD " & _
                                 "ON PR.PRNO = PRD.PRNO AND CI.ItemNo = PRD.ItemNo  INNER JOIN (SELECT CS.CompareID ,count(SupplierID) QuantitySupplier FROM CompareSupplier CS " & _
                                 "GROUP BY CS.CompareID )TEMP ON CP.CompareID = TEMP.CompareID WHERE month(CP.CompareDate) = " & Month & " AND year(CP.CompareDate) = " & year
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function FindCompareID(ByVal condition As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT * FROM ComparePrice " & condition
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetPRSelectedCompare() As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT PR.PRNO,PRD.ItemNo,PR.RequestDate,PR.RequestBy,Division,AcknowledgeBy,Purpose,Detail " & _
            ",Brand,Capacity,Model,[Size],Material,Color ,Quantity,Unit " & _
            "FROM PurchaseRequest PR INNER JOIN PurchaseRequestDetail PRD ON PR.PRNO = PRD.PRNO " & _
            "WHERE PR.Status IN (4,1) AND PRD.isCancel = 0 AND PRD.PurchaseID IS NULL "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetPRSelectedCompare(ByVal CompareID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT PR.PRNO,PRD.ItemNo,PR.RequestDate,PR.RequestBy,Division,AcknowledgeBy,Purpose,Detail " & _
            ",Brand,Capacity,Model,[Size],Material,Color ,Quantity,Unit " & _
            "FROM PurchaseRequest PR INNER JOIN PurchaseRequestDetail PRD ON PR.PRNO = PRD.PRNO " & _
            "WHERE PR.Status IN (4,1) AND PRD.isCancel = 0 AND PRD.PurchaseID IS NULL " & _
            "AND PR.PRNO + '|' + CAST(PRD.ItemNo AS varchar) NOT IN (SELECT PRNO + '|' + CAST(ItemNo AS varchar) FROM CompareItem WHERE CompareID = '" & CompareID & "')"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetComparePriceByPRNO(ByVal POID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT  CI.PRNO,CP.CompareID,CompareDate,CI.[NO],CI.Detail,CI.Quantity,CI.Unit,CI.PurchaseID " & _
                                ",CI.OldPrice,CS.TotalPrice,CS.TotalDiscount,CS.GrandTotal,CS.PriceCondition,CS.SpecCondition " & _
                                ",CS.PaymentCondition,CS.TimeDeliveryCondition,CS.WarrantyCondition,CS.ServiceCondition,CS.SupplierID " & _
                                ",S.SupplierName,CSD.Price,CSD.Discount,CSD.Amount,CSD.AmountDiscount,PRD.PurchaseID NEWPOID,FileQuotation " & _
                                "FROM ComparePrice CP INNER JOIN CompareItem CI ON CP.CompareID = CI.CompareID " & _
                                "INNER JOIN CompareSupplier CS ON CP.CompareID = CS.CompareID INNER JOIN CompareSupplierDetail CSD " & _
                                "ON CP.CompareID = CSD.CompareID AND CI.[NO] = CSD.[NO] AND CI.ItemNo = CSD.ItemNo AND CS.SupplierID = CSD.SupplierID " & _
                                "LEFT JOIN Supplier S ON CS.SupplierID = S.SupplierID " & _
                                "LEFT JOIN PurchaseRequest PR ON CI.PRNO = PR.PRNO  INNER JOIN PurchaseRequestDetail PRD ON PR.PRNO = PRD.PRNO AND CI.ItemNo = PRD.ItemNo " & _
                                "WHERE PRD.PurchaseID = '" & POID & "' ORDER BY CI.CompareID,CI.PRNO ,CI.[NO],CSD.SupplierID"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

#End Region

#Region "Save Compare Price"
    Public Sub InsertComparePrice(ByVal CompareID As String, ByVal CompareDate As String, ByVal PurchaseOfficer As String, ByVal Comment As String)
        Try
            Dim cSQL As String = "INSERT INTO ComparePrice(CompareID,CompareDate,PurchaseOfficer,Comment) " & _
                                 "VALUES(@CompareID,@CompareDate,@PurchaseOfficer,@Comment)"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@CompareID", CompareID)
            If Not String.IsNullOrEmpty(CompareDate) Then cmd.Parameters.AddWithValue("@CompareDate", CDate(CompareDate).ToString("dd MMM yyyy")) Else cmd.Parameters.AddWithValue("@CompareDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@PurchaseOfficer", PurchaseOfficer)
            cmd.Parameters.AddWithValue("@Comment", Comment)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub InsertCompareItem(ByVal CompareID As String, ByVal No As Integer, ByVal PRNO As String, ByVal ItemNo As Integer, ByVal Detail As String, ByVal Quantity As Double, ByVal Unit As String, ByVal PurchaseID As Integer, ByVal PurchaseItem As Integer, ByVal OldPrice As Double)
        Try
            Dim cSQL As String = "INSERT INTO CompareItem(CompareID,NO,PRNO,ItemNo,Detail,PurchaseID,PurchaseItem,Quantity,Unit,OldPrice) " & _
                                 "VALUES(@CompareID,@NO,@PRNO,@ItemNo,@Detail,@PurchaseID,@PurchaseItem,@Quantity,@Unit,@OldPrice)"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@CompareID", CompareID)
            cmd.Parameters.AddWithValue("@No", No)
            cmd.Parameters.AddWithValue("@PRNO", PRNO)
            cmd.Parameters.AddWithValue("@ItemNo", ItemNo)
            cmd.Parameters.AddWithValue("@Detail", Detail)
            If PurchaseID = 0 Then cmd.Parameters.AddWithValue("@PurchaseID", DBNull.Value) Else cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            If PurchaseItem = 0 Then cmd.Parameters.AddWithValue("@PurchaseItem", DBNull.Value) Else cmd.Parameters.AddWithValue("@PurchaseItem", PurchaseItem)
            cmd.Parameters.AddWithValue("@Quantity", Quantity)
            cmd.Parameters.AddWithValue("@Unit", Unit)
            cmd.Parameters.AddWithValue("@OldPrice", OldPrice)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub



    Public Sub InsertCompareSupplier(ByVal CompareID As String, ByVal SupplierID As String, ByVal GrandTotal As Double, ByVal TotalDiscount As Double, ByVal TotalPrice As Double, _
                                     ByVal PriceCondition As Integer, ByVal SpecCondition As Integer, ByVal PaymentCondition As Integer, _
                                     ByVal TimeDeliveryCondition As Integer, ByVal WarrantyCondition As Integer, ByVal ServiceCondition As Integer)
        Try
            Dim cSQL As String = "INSERT INTO CompareSupplier(CompareID,SupplierID,TotalDiscount,TotalPrice,GrandTotal,PriceCondition,SpecCondition,PaymentCondition,TimeDeliveryCondition,WarrantyCondition,ServiceCondition) " & _
                                 "VALUES(@CompareID,@SupplierID,@TotalDiscount,@TotalPrice,@GrandTotal,@PriceCondition,@SpecCondition,@PaymentCondition,@TimeDeliveryCondition,@WarrantyCondition,@ServiceCondition)"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@CompareID", CompareID)
            cmd.Parameters.AddWithValue("@SupplierID", SupplierID)
            cmd.Parameters.AddWithValue("@TotalDiscount", TotalDiscount)
            cmd.Parameters.AddWithValue("@TotalPrice", TotalPrice)
            cmd.Parameters.AddWithValue("@GrandTotal", GrandTotal)
            cmd.Parameters.AddWithValue("@PriceCondition", PriceCondition)
            cmd.Parameters.AddWithValue("@SpecCondition", SpecCondition)
            cmd.Parameters.AddWithValue("@PaymentCondition", PaymentCondition)
            cmd.Parameters.AddWithValue("@TimeDeliveryCondition", TimeDeliveryCondition)
            cmd.Parameters.AddWithValue("@WarrantyCondition", WarrantyCondition)
            cmd.Parameters.AddWithValue("@ServiceCondition", ServiceCondition)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub



    Public Sub InsertCompareSupplierDetail(ByVal CompareID As String, ByVal No As Integer, ByVal PRNO As String, ByVal ItemNo As Integer, ByVal SupplierID As String, _
                                           ByVal Quantity As Double, ByVal Price As Double, ByVal Discount As Double, ByVal Amount As Double, ByVal AmountDiscount As Double)
        Try
            Dim cSQL As String = "INSERT INTO CompareSupplierDetail(CompareID,NO,PRNO,ItemNo,SupplierID,Quantity,Price,Discount,Amount,AmountDiscount) " & _
                                 "VALUES(@CompareID,@NO,@PRNO,@ItemNo,@SupplierID,@Quantity,@Price,@Discount,@Amount,@AmountDiscount)"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@CompareID", CompareID)
            cmd.Parameters.AddWithValue("@NO", No)
            cmd.Parameters.AddWithValue("@PRNO", PRNO)
            cmd.Parameters.AddWithValue("@ItemNo", ItemNo)
            cmd.Parameters.AddWithValue("@SupplierID", SupplierID)
            cmd.Parameters.AddWithValue("@Quantity", Quantity)
            cmd.Parameters.AddWithValue("@Price", Price)
            cmd.Parameters.AddWithValue("@Discount", Discount)
            cmd.Parameters.AddWithValue("@Amount", Amount)
            cmd.Parameters.AddWithValue("@AmountDiscount", AmountDiscount)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Function GetMaxPRNO(ByVal RequestDate As String) As String
        Try
            Dim cYYMM As String = "CP" & Right(CStr(Year(RequestDate) + 543), 2) & "-" & CDate(RequestDate).ToString("MM") & "-"
            Dim cSQL As String = "SELECT MAX(CompareID) AS MaxNo FROM  dbo.comparePrice WHERE (SUBSTRING( CompareID, 1, 8) = '" & cYYMM & "')"
            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn, Transaction)
            Dim result As String
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj Is DBNull.Value Then
                result = cYYMM & "0001"
            Else
                result = cYYMM & LeadZero(CInt(Right(obj.ToString, 4)) + 1, 4)
            End If
            Return result
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Private Function LeadZero(ByVal varTemp As String, ByVal digit As Integer) As String
        Try
            Dim repleacStr As Integer = digit - Len(CStr(varTemp))
            Dim resultZero As String = String.Empty
            For i As Integer = 1 To repleacStr
                resultZero &= "0"
            Next
            resultZero &= varTemp
            Return resultZero
        Catch ex As Exception
            Throw ex
        End Try
    End Function
#End Region

#Region "Delete Compare Price"

    Public Sub DeleteCompareSupplier(ByVal compareID As String, ByVal supplierID As String)
        Try
            Dim cSQL As String = "DELETE FROM CompareSupplier WHERE CompareID = @CompareID AND SupplierID = @SupplierID"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@CompareID", compareID)
            cmd.Parameters.AddWithValue("@SupplierID", supplierID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DeleteCompareSupplierDetail(ByVal compareID As String, ByVal supplierID As String)
        Try
            Dim cSQL As String = "DELETE FROM CompareSupplierDetail WHERE CompareID = @CompareID AND SupplierID = @SupplierID"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@CompareID", compareID)
            cmd.Parameters.AddWithValue("@SupplierID", supplierID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DeleteCompareSupplierDetailByNo(ByVal compareID As String, ByVal No As Integer)
        Try
            Dim cSQL As String = "DELETE FROM CompareSupplierDetail WHERE CompareID = @CompareID AND No = @No"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@CompareID", compareID)
            cmd.Parameters.AddWithValue("@No", No)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub


    Public Sub DeleteComparePrice(ByVal compareID As String)
        Try
            Dim cSQL As String = "DELETE FROM ComparePrice WHERE CompareID = @CompareID"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@CompareID", compareID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DeleteCompareItem(ByVal compareID As String)
        Try
            Dim cSQL As String = "DELETE FROM CompareItem WHERE CompareID = @CompareID"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@CompareID", compareID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DeleteCompareItem(ByVal compareID As String, ByVal No As Integer)
        Try
            Dim cSQL As String = "DELETE FROM CompareItem WHERE CompareID = @CompareID AND No = @No"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@CompareID", compareID)
            cmd.Parameters.AddWithValue("@No", No)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DeleteCompareSupplier(ByVal compareID As String)
        Try
            Dim cSQL As String = "DELETE FROM CompareSupplier WHERE CompareID = @CompareID "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@CompareID", compareID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DeleteCompareSupplierDetail(ByVal compareID As String)
        Try
            Dim cSQL As String = "DELETE FROM CompareSupplierDetail WHERE CompareID = @CompareID "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@CompareID", compareID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

End Class
