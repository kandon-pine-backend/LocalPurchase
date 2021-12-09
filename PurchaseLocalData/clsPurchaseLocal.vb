Imports System.Data.SqlClient

Public Class clsPurchaseLocal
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

#Region "PurchasOrder"

    Public Function GetPurchaseOrderByMonth(ByVal month As Integer, ByVal year As Integer, ByVal condition As String, ByVal showAll As Boolean, Optional sort As String = " Order By DateOrder DESC ") As DataTable
        Try
            Dim ds As New DataSet

            Dim cSQL As String = ""
            cSQL = "SELECT DISTINCT PurchaseID,RevisionID,DateOrder,SupplierID,SupplierName,ETA,ETD,Discount,GrandTotal,CP,InvNo,UpdateStock,CancelPO,UpdateCosting,DateArrive,ApprovedStaus " &
                        ",CASE  WHEN GrandTotal > 20000 THEN 'MM' ELSE CASE WHEN Category = 'A' OR (Category = 'T' AND MAX(Amount) > PriceApprove) THEN  'MM'  ELSE  'PC'  END  END ApprovedByDivision " &
                        ",CAST(PurchaseID AS VARCHAR) + '-' + CAST(RevisionID AS VARCHAR) NewKey,TEMP.PurchaseOfficer,TEMP.LotShipment  FROM( " &
                        "SELECT DISTINCT P.PurchaseID,P.RevisionID,P.DateOrder,P.SupplierID,S.SupplierName,CASE WHEN EstimateArr4 IS NOT NULL THEN EstimateArr4 " &
                        "ELSE CASE WHEN EstimateArr3 IS NOT NULL THEN EstimateArr3 ELSE CASE WHEN EstimateArr2 IS NOT NULL THEN " &
                        "EstimateArr2 ELSE CASE WHEN EstimateArr1 IS NOT NULL THEN EstimateArr1 ELSE NULL END END END END AS ETA " &
                        ",CASE WHEN EstimateDep4 IS NOT NULL THEN EstimateDep4 ELSE CASE WHEN EstimateDep3 IS NOT NULL THEN " &
                        "EstimateDep3 ELSE CASE WHEN EstimateDep2 IS NOT NULL THEN EstimateDep2 ELSE CASE WHEN EstimateDep1 IS NOT NULL THEN " &
                        "EstimateDep1 ELSE NULL END END END END AS ETD,P.TotalDiscount Discount ,P.GrandTotal,CP,InvNo,UpdateStock,CancelPO,UpdateCosting,P.DateArrive,P.ApprovedStaus " &
                        ",PD.Category,DP.Amount ,PD.PriceApprove,P.PurchaseOfficer,P.LotShipment  " &
                        "FROM Purchasing P LEFT JOIN Supplier S ON P.SupplierID = S.SupplierID "
            If showAll Then
                cSQL &= "INNER JOIN (select purchaseID,max(RevisionID) RevisionID FROM Purchasing GROUP BY purchaseID)TEMP ON P.PurchaseID = TEMP.PurchaseID AND P.RevisionID = TEMP.RevisionID "
            End If
            cSQL &= "INNER JOIN DetailedPurchasing DP " &
                     "ON P.PurchaseID = DP.PurchaseID AND P.RevisionID = DP.RevisionID " &
                     "LEFT JOIN Products PD " &
                     "ON DP.ProductID = PD.ProductID "
            cSQL &= "WHERE Month(DateOrder) = " & month & " AND Year(DateOrder) = " & year & " " & condition &
              " )TEMP GROUP BY PurchaseID,RevisionID,DateOrder,SupplierID,SupplierName,ETA,ETD,Discount,GrandTotal,CP,InvNo,UpdateStock,CancelPO,UpdateCosting,DateArrive,ApprovedStaus,GrandTotal ,Category,PriceApprove,TEMP.PurchaseOfficer,TEMP.LotShipment " &
              sort '"Order By DateOrder DESC"

            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetPurchaseApproveOrderByMonth(ByVal condition As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT DISTINCT P.PurchaseID,P.RevisionID,P.DateOrder,P.SupplierID,S.SupplierName,CASE WHEN EstimateArr4 IS NOT NULL THEN EstimateArr4 " & _
            "ELSE CASE WHEN EstimateArr3 IS NOT NULL THEN EstimateArr3 ELSE CASE WHEN EstimateArr2 IS NOT NULL THEN " & _
            "EstimateArr2 ELSE CASE WHEN EstimateArr1 IS NOT NULL THEN EstimateArr1 ELSE NULL END END END END AS ETA " & _
            ",CASE WHEN EstimateDep4 IS NOT NULL THEN EstimateDep4 ELSE CASE WHEN EstimateDep3 IS NOT NULL THEN " & _
            "EstimateDep3 ELSE CASE WHEN EstimateDep2 IS NOT NULL THEN EstimateDep2 ELSE CASE WHEN EstimateDep1 IS NOT NULL THEN " & _
            "EstimateDep1 ELSE NULL END END END END AS ETD ,P.GrandTotal,CP,InvNo,UpdateStock,CancelPO,UpdateCosting,P.DateArrive,P.ApprovedStaus " & _
            "FROM Purchasing P LEFT JOIN Supplier S ON P.SupplierID = S.SupplierID " & _
            "INNER JOIN (select purchaseID,max(RevisionID) RevisionID FROM Purchasing GROUP BY purchaseID)TEMP ON P.PurchaseID = TEMP.PurchaseID AND P.RevisionID = TEMP.RevisionID " & _
            "INNER JOIN DetailedPurchasing DP " & _
            "ON P.PurchaseID = DP.PurchaseID INNER JOIN Products PD ON PD.ProductID = DP.ProductID " & _
            "WHERE  DateOrder > '2012-05-31'" & condition & _
              " Order By DateOrder DESC"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetPurchaseOrderByID(ByVal purchaseId As Integer, ByVal revisionId As Integer) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT Purchasing.*, Supplier.SupplierName,cast(PCGroup AS VARCHAR) + '.' + cast(PCSubGroup AS VARCHAR) " & _
            "NewKey,Compare FROM Purchasing LEFT OUTER JOIN Supplier ON " & _
            "Purchasing.SupplierID=Supplier.SupplierID LEFT JOIN PurchaseCompare PC ON Purchasing.CP = PC.CP " & _
            "WHERE PurchaseID =" & purchaseId
            If revisionId = -1 Then
                cSQL &= " AND RevisionId = (SELECT MAX(RevisionId) FROM Purchasing WHERE PurchaseID =" & purchaseId & ") "
            Else
                cSQL &= " AND RevisionId = " & revisionId
            End If

            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function NextLotShipment(dDate As Date, type As String) As String
        Try
            Dim cSQL As String = "SELECT MAX(CAST(REPLACE(SUBSTRING(LotShipment, 3, 9),'/','') AS INT)) MaxID FROM Purchasing 
                                 WHERE SUBSTRING(LotShipment, 1, 2) = '" & type & "' AND YEAR(DateArrive) = " & dDate.Year & " AND MONTH(DateArrive) =  " & dDate.Month

            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As String = ""
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj Is DBNull.Value Then
                result = type & dDate.AddYears(543).ToString("yy") & "/" & dDate.ToString("MM") & "001"
            Else
                Dim nextId As Integer = CInt(obj) + 1
                result = type & nextId.ToString.Substring(0, 2) & "/" & nextId.ToString.Substring(2, 5)
            End If

            Return result
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function LastLotSupplier(dDate As Date) As Integer
        Try
            Dim LotPrefix As String = dDate.AddYears(543).ToString("yy") & "-" & dDate.ToString("MM") & "-" & dDate.ToString("dd")
            Dim cSQL As String = "SELECT TOP 1 SUBSTRING(LotSupplier, 10, 3) MaxID FROM Lot WHERE LotSupplier LIKE '" & LotPrefix & "%' ORDER BY LotSupplier DESC"

            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As Integer = 0
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj IsNot Nothing Then
                ' result = dDate.AddYears(543).ToString("yy") & "-" & dDate.ToString("MM") & "-" & "001"
                Dim MaxID As Integer = 0
                Dim nextId As Integer = 0
                If Integer.TryParse(obj.ToString.Trim, MaxID) Then
                    result = CInt(MaxID)
                End If
            End If
            Return result
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function StepFindPurchaseOrder(ByVal action As String, ByVal poId As Integer, ByVal rId As Integer) As DataTable
        Try
            Dim cSQL As String = String.Empty
            Select Case action
                Case "FirstPrev"
                    cSQL = "Select MIN(PurchaseID) POID, MAX(RevisionID) RID FROM Purchasing WHERE PurchaseID = (Select MIN(PurchaseID) POID  FROM Purchasing )"
                Case "Prev"
                    cSQL = "Select PurchaseID POID,MAX(RevisionID) RID FROM Purchasing " & _
                            "WHERE PurchaseID=(Select max(PurchaseID) FROM Purchasing WHERE PurchaseID < " & poId & " ) " & _
                            "GROUP By PurchaseID "
                Case "Next"
                    cSQL = "Select PurchaseID POID,MAX(RevisionID) RID FROM Purchasing " & _
                           "WHERE PurchaseID=(Select MIN(PurchaseID) FROM Purchasing WHERE PurchaseID > " & poId & " )" & _
                            "GROUP By PurchaseID "
                Case "EndNext"
                    cSQL = "Select MAX(PurchaseID) POID, MAX(RevisionID) RID FROM Purchasing WHERE PurchaseID = (Select MAX(PurchaseID) POID  FROM Purchasing )"
            End Select
            If conn.State = ConnectionState.Closed Then conn.Open()
            Using cmd As New SqlCommand(cSQL, conn)
                Using reader As SqlDataReader = cmd.ExecuteReader
                    If reader.HasRows Then
                        While reader.Read
                            poId = reader("POID")
                            rId = reader("RID")
                        End While
                    End If
                End Using
            End Using
            Return GetPurchaseOrderByID(poId, rId)
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function GetMaxPurchaseID(ByVal dateOrder As String) As Integer
        Try
            Dim cSQL As String = "Select MAX(PurchaseID) As MaxID FROM Purchasing WHERE (SUBSTRING (CONVERT (varchar, PurchaseID), 1, 6) = '" & Year(CDate(dateOrder)) + 543 & CDate(dateOrder).ToString("MM") & "')"
            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As Integer
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj Is DBNull.Value Then
                'Local
                result = ((Year(CDate(dateOrder)) + 543) * 100000) + (Month(CDate(dateOrder)) * 1000) + 1
                'PS
                'result = (Year(CDate(dateOrder)) * 100000) + (Month(CDate(dateOrder)) * 1000) + 1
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

    Public Function GetMaxRevisionID(ByVal PurchaseID As Integer) As Integer
        Try
            Dim cSQL As String = "SELECT MAX(RevisionID) AS RID FROM Purchasing WHERE PurchaseID = " & PurchaseID
            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As Integer
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj Is DBNull.Value Then
                result = 0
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

    Public Function PurchasingSeletedPR() As DataTable
        Try
            'row("Detail") & " " & row("Brand") & " " & row("Capacity") & " " & row("Model") & " " & row("Size") & " " & row("Material") & " " & row("Color")
            Dim cSQL As String = String.Empty
            cSQL = "SELECT     PR.PRNO, PRD.ItemNo, PR.RequestDate, PR.RequestBy, PR.Division, PR.Purpose, PR.Status, PR.ApprovedFor, PRD.Detail, PRD.Quantity, PRD.Unit"
            cSQL = cSQL & " ,PRD.Brand , PRD.Capacity, PRD.Model, PRD.Size, PRD.Material, PRD.Color,PR.AcknowledgeBy "
            cSQL = cSQL & " ,P.ProductID,P.ProductName"
            cSQL = cSQL & " FROM         PurchaseRequest AS PR INNER JOIN"
            cSQL = cSQL & "                       PurchaseRequestDetail AS PRD ON PR.PRNO = PRD.PRNO"
            cSQL = cSQL & "              LEFT JOIN  Products P ON   PRD.ProductID = P.ProductID       "
            cSQL = cSQL & " WHERE     (PRD.PurchaseID IS NULL) AND (PRD.PurchaseItem IS NULL) AND (PR.Status=1) AND (PRD.isCancel = 0) "
            cSQL = cSQL & " ORDER BY PR.ApprovedFor, PR.PRNO, PRD.ItemNo"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            Dim ds As New DataSet
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetAllPORevised(ByVal purchaseId As Integer) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT Purchasing.* " & _
            " FROM Purchasing  " & _
            " WHERE PurchaseID =" & purchaseId


            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

#Region "Modify Data"

    Private Sub myInsertPurchaseOrder(ByVal PurchaseID As Integer, ByVal RevisionID As Integer, ByVal DateOrder As String, ByVal SupplierID As String, ByVal LotShipment As String, ByVal LetterOfCreditNo As String _
                                      , ByVal LetterOfCreditShip As String, ByVal LetterOfCreditDate As String, ByVal EstimateArr1 As String, ByVal EstimateArr2 As String, ByVal EstimateArr3 As String _
                                      , ByVal EstimateArr4 As String, ByVal DateArrive As String, ByVal Note As String, ByVal VesselName1 As String, ByVal VesselName2 As String, ByVal VesselName3 As String _
                                      , ByVal CancelPO As Boolean, ByVal GetPrice As Boolean, ByVal EstimateDep1 As String, ByVal EstimateDep2 As String, ByVal EstimateDep3 As String, ByVal EstimateDep4 As String _
                                      , ByVal ShippingAgent As String, ByVal AgentTel As String, ByVal PIC As String, ByVal ATTN As String, ByVal Delivery_Shipment As String, ByVal PaymentTerm As String _
                                      , ByVal Condition1 As Boolean, ByVal Condition2 As Boolean, ByVal Condition3 As Boolean, ByVal Condition4 As Boolean, ByVal Condition5 As Boolean, ByVal TotalPrice As Double, ByVal VATRate As Double _
                                      , ByVal VAT As Double, ByVal GrandTotal As Double, ByVal PurchaseOfficer As String, ByVal PrintNote As Boolean, ByVal Account As Integer, ByVal InfoDate1 As String _
                                      , ByVal InfoDate2 As String, ByVal InfoDate3 As String, ByVal InfoDate4 As String, ByVal NoteForShipmentReport As String, ByVal PIDate As String, ByVal PINo As String _
                                      , ByVal InvDate As String, ByVal BLNO As String, ByVal BLDate As String, ByVal TRDate As String, ByVal TRNo As String, ByVal SPEC As String, ByVal InvNo As String, ByVal LotShipment237 As String _
                                      , ByVal Freight As Double, ByVal PaymentBy As String, ByVal PaymentReference As String, ByVal PurchaseType As Integer, ByVal OnPort As Boolean, ByVal ContainerName As String _
                                      , ByVal Feeder As String, ByVal SendDate As String, ByVal AckDate As String, ByVal SendShippingDate As String, ByVal AdvanceDate As String, ByVal FromPort As String _
                                      , ByVal ToPort As String, ByVal InsuranceCompany As String, ByVal InsuranceNo As String, ByVal InsuranceDate As String, ByVal TargetShipment As String, ByVal PRNo As String, ByVal PRDate As String _
                                      , ByVal CP As String, ByVal PCGroup As Integer, ByVal PCSubGroup As Integer, ByVal PRDivision As String, ByVal ForDivision As String, ByVal ReceiveLocation As String, ByVal UploadCompare As String _
                                      , ByVal Company As String, ByVal TotalDiscount As Double)
        Try
            Dim cSQL As String = "Insert into Purchasing (PurchaseID, RevisionID, DateOrder, SupplierID, LotShipment, LetterOfCreditNo, LetterOfCreditShip, LetterOfCreditDate " & _
                                 ", EstimateArr1, EstimateArr2, EstimateArr3, EstimateArr4, DateArrive, Note" & _
                                 ", VesselName1, VesselName2, VesselName3, CancelPO, GetPrice " & _
                                 ", EstimateDep1, EstimateDep2, EstimateDep3, EstimateDep4 " & _
                                 ", ShippingAgent, AgentTel, PIC, ATTN, Delivery_Shipment, PaymentTerm " & _
                                 ", Condition1, Condition2, Condition3, Condition4, Condition5, TotalPrice,  VATRate, VAT, GrandTotal, PurchaseOfficer, PrintNote " & _
                                 ", Account, InfoDate1, InfoDate2, InfoDate3, InfoDate4, NoteForShipmentReport " & _
                                 ", PIDate, PINo, InvDate, BLNO, BLDate, TRDate, TRNo, SPEC, InvNo, LotShipment237, Freight, PaymentBy, PaymentReference, PurchaseType, OnPort, ContainerName, Feeder, SendDate, AckDate, SendShippingDate, AdvanceDate " & _
                                 ", FromPort, ToPort, InsuranceCompany, InsuranceNo, InsuranceDate, TargetShipment, PRNo, PRDate, CP, PCGroup, PCSubGroup, PRDivision, ForDivision, ReceiveLocation, UploadCompare,Company,TotalDiscount) " & _
                                 "Values(@PurchaseID, @RevisionID, @DateOrder, @SupplierID, @LotShipment, @LetterOfCreditNo, @LetterOfCreditShip, @LetterOfCreditDate " & _
                                 ", @EstimateArr1, @EstimateArr2, @EstimateArr3, @EstimateArr4, @DateArrive, @Note " & _
                                 ", @VesselName1, @VesselName2, @VesselName3, @CancelPO, @GetPrice " & _
                                 ", @EstimateDep1, @EstimateDep2, @EstimateDep3, @EstimateDep4 " & _
                                 ", @ShippingAgent, @AgentTel, @PIC, @ATTN, @Delivery_Shipment, @PaymentTerm " & _
                                 ", @Condition1, @Condition2, @Condition3, @Condition4, @Condition5, @TotalPrice,  @VATRate, @VAT, @GrandTotal, @PurchaseOfficer, @PrintNote " & _
                                 ", @Account, @InfoDate1, @InfoDate2, @InfoDate3, @InfoDate4, @NoteForShipmentReport " & _
                                 ", @PIDate, @PINo, @InvDate, @BLNO, @BLDate, @TRDate, @TRNo, @SPEC, @InvNo, @LotShipment237, @Freight, @PaymentBy, @PaymentReference, @PurchaseType, @OnPort, @ContainerName, @Feeder, @SendDate, @AckDate, @SendShippingDate, @AdvanceDate " & _
                                 ", @FromPort, @ToPort, @InsuranceCompany, @InsuranceNo, @InsuranceDate, @TargetShipment, @PRNo, @PRDate, @CP, @PCGroup, @PCSubGroup, @PRDivision, @ForDivision, @ReceiveLocation, @UploadCompare,@Company,@TotalDiscount) "


            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If

            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@RevisionID", RevisionID)
            cmd.Parameters.AddWithValue("@DateOrder", CDate(DateOrder).ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@SupplierID", SupplierID)
            cmd.Parameters.AddWithValue("@LotShipment", LotShipment)
            cmd.Parameters.AddWithValue("@LetterOfCreditNo", LetterOfCreditNo)
            cmd.Parameters.AddWithValue("@LetterOfCreditShip", LetterOfCreditShip)
            If Not String.IsNullOrEmpty(LetterOfCreditDate) Then cmd.Parameters.AddWithValue("@LetterOfCreditDate", LetterOfCreditDate) Else cmd.Parameters.AddWithValue("@LetterOfCreditDate", DBNull.Value)
            If Not String.IsNullOrEmpty(EstimateArr1) Then cmd.Parameters.AddWithValue("@EstimateArr1", EstimateArr1) Else cmd.Parameters.AddWithValue("@EstimateArr1", DBNull.Value)
            If Not String.IsNullOrEmpty(EstimateArr2) Then cmd.Parameters.AddWithValue("@EstimateArr2", EstimateArr2) Else cmd.Parameters.AddWithValue("@EstimateArr2", DBNull.Value)
            If Not String.IsNullOrEmpty(EstimateArr3) Then cmd.Parameters.AddWithValue("@EstimateArr3", EstimateArr3) Else cmd.Parameters.AddWithValue("@EstimateArr3", DBNull.Value)
            If Not String.IsNullOrEmpty(EstimateArr4) Then cmd.Parameters.AddWithValue("@EstimateArr4", EstimateArr4) Else cmd.Parameters.AddWithValue("@EstimateArr4", DBNull.Value)
            If Not String.IsNullOrEmpty(DateArrive) Then cmd.Parameters.AddWithValue("@DateArrive", DateArrive) Else cmd.Parameters.AddWithValue("@DateArrive", DBNull.Value)
            cmd.Parameters.AddWithValue("@Note", Note)
            cmd.Parameters.AddWithValue("@VesselName1", VesselName1)
            cmd.Parameters.AddWithValue("@VesselName2", VesselName2)
            cmd.Parameters.AddWithValue("@VesselName3", VesselName3)
            cmd.Parameters.AddWithValue("@CancelPO", CancelPO)
            cmd.Parameters.AddWithValue("@GetPrice", GetPrice)
            If Not String.IsNullOrEmpty(EstimateDep1) Then cmd.Parameters.AddWithValue("@EstimateDep1", EstimateDep1) Else cmd.Parameters.AddWithValue("@EstimateDep1", DBNull.Value)
            If Not String.IsNullOrEmpty(EstimateDep2) Then cmd.Parameters.AddWithValue("@EstimateDep2", EstimateDep2) Else cmd.Parameters.AddWithValue("@EstimateDep2", DBNull.Value)
            If Not String.IsNullOrEmpty(EstimateDep3) Then cmd.Parameters.AddWithValue("@EstimateDep3", EstimateDep3) Else cmd.Parameters.AddWithValue("@EstimateDep3", DBNull.Value)
            If Not String.IsNullOrEmpty(EstimateDep4) Then cmd.Parameters.AddWithValue("@EstimateDep4", EstimateDep4) Else cmd.Parameters.AddWithValue("@EstimateDep4", DBNull.Value)
            cmd.Parameters.AddWithValue("@ShippingAgent", ShippingAgent)
            cmd.Parameters.AddWithValue("@AgentTel", AgentTel)
            cmd.Parameters.AddWithValue("@PIC", PIC)
            cmd.Parameters.AddWithValue("@ATTN", ATTN)
            cmd.Parameters.AddWithValue("@Delivery_Shipment", Delivery_Shipment)
            cmd.Parameters.AddWithValue("@PaymentTerm", PaymentTerm)
            cmd.Parameters.AddWithValue("@Condition1", Condition1)
            cmd.Parameters.AddWithValue("@Condition2", Condition2)
            cmd.Parameters.AddWithValue("@Condition3", Condition3)
            cmd.Parameters.AddWithValue("@Condition4", Condition4)
            cmd.Parameters.AddWithValue("@Condition5", Condition5)
            cmd.Parameters.AddWithValue("@TotalPrice", TotalPrice)
            cmd.Parameters.AddWithValue("@VATRate", VATRate)
            cmd.Parameters.AddWithValue("@VAT", VAT)
            cmd.Parameters.AddWithValue("@GrandTotal", GrandTotal)
            cmd.Parameters.AddWithValue("@PurchaseOfficer", PurchaseOfficer)
            cmd.Parameters.AddWithValue("@PrintNote", PrintNote)
            cmd.Parameters.AddWithValue("@Account", Account)
            If Not String.IsNullOrEmpty(InfoDate1) Then cmd.Parameters.AddWithValue("@InfoDate1", InfoDate1) Else cmd.Parameters.AddWithValue("@InfoDate1", DBNull.Value)
            If Not String.IsNullOrEmpty(InfoDate2) Then cmd.Parameters.AddWithValue("@InfoDate2", InfoDate2) Else cmd.Parameters.AddWithValue("@InfoDate2", DBNull.Value)
            If Not String.IsNullOrEmpty(InfoDate3) Then cmd.Parameters.AddWithValue("@InfoDate3", InfoDate3) Else cmd.Parameters.AddWithValue("@InfoDate3", DBNull.Value)
            If Not String.IsNullOrEmpty(InfoDate4) Then cmd.Parameters.AddWithValue("@InfoDate4", InfoDate4) Else cmd.Parameters.AddWithValue("@InfoDate4", DBNull.Value)
            cmd.Parameters.AddWithValue("@NoteForShipmentReport", NoteForShipmentReport)
            If Not String.IsNullOrEmpty(PIDate) Then cmd.Parameters.AddWithValue("@PIDate", PIDate) Else cmd.Parameters.AddWithValue("@PIDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@PINo", PINo)
            If Not String.IsNullOrEmpty(InvDate) Then cmd.Parameters.AddWithValue("@InvDate", InvDate) Else cmd.Parameters.AddWithValue("@InvDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@BLNO", BLNO)
            If Not String.IsNullOrEmpty(BLDate) Then cmd.Parameters.AddWithValue("@BLDate", BLDate) Else cmd.Parameters.AddWithValue("@BLDate", DBNull.Value)
            If Not String.IsNullOrEmpty(TRDate) Then cmd.Parameters.AddWithValue("@TRDate", TRDate) Else cmd.Parameters.AddWithValue("@TRDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@TRNo", TRNo)
            If Not String.IsNullOrEmpty(SPEC) Then cmd.Parameters.AddWithValue("@SPEC", SPEC) Else cmd.Parameters.AddWithValue("@SPEC", DBNull.Value)
            cmd.Parameters.AddWithValue("@InvNo", InvNo)
            cmd.Parameters.AddWithValue("@LotShipment237", LotShipment237)
            cmd.Parameters.AddWithValue("@Freight", Freight)
            cmd.Parameters.AddWithValue("@PaymentBy", PaymentBy)
            cmd.Parameters.AddWithValue("@PaymentReference", PaymentReference)
            cmd.Parameters.AddWithValue("@PurchaseType", PurchaseType)
            cmd.Parameters.AddWithValue("@OnPort", OnPort)
            cmd.Parameters.AddWithValue("@ContainerName", ContainerName)
            cmd.Parameters.AddWithValue("@Feeder", Feeder)
            If Not String.IsNullOrEmpty(SendDate) Then cmd.Parameters.AddWithValue("@SendDate", SendDate) Else cmd.Parameters.AddWithValue("@SendDate", DBNull.Value)
            If Not String.IsNullOrEmpty(AckDate) Then cmd.Parameters.AddWithValue("@AckDate", AckDate) Else cmd.Parameters.AddWithValue("@AckDate", DBNull.Value)
            If Not String.IsNullOrEmpty(SendShippingDate) Then cmd.Parameters.AddWithValue("@SendShippingDate", SendShippingDate) Else cmd.Parameters.AddWithValue("@SendShippingDate", DBNull.Value)
            If Not String.IsNullOrEmpty(AdvanceDate) Then cmd.Parameters.AddWithValue("@AdvanceDate", AdvanceDate) Else cmd.Parameters.AddWithValue("@AdvanceDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@FromPort", FromPort)
            cmd.Parameters.AddWithValue("@ToPort", ToPort)
            cmd.Parameters.AddWithValue("@InsuranceCompany", InsuranceCompany)
            cmd.Parameters.AddWithValue("@InsuranceNo", InsuranceNo)
            If Not String.IsNullOrEmpty(InsuranceDate) Then cmd.Parameters.AddWithValue("@InsuranceDate", InsuranceDate) Else cmd.Parameters.AddWithValue("@InsuranceDate", DBNull.Value)
            If Not String.IsNullOrEmpty(TargetShipment) Then cmd.Parameters.AddWithValue("@TargetShipment", TargetShipment) Else cmd.Parameters.AddWithValue("@TargetShipment", DBNull.Value)
            cmd.Parameters.AddWithValue("@PRNo", PRNo)
            If Not String.IsNullOrEmpty(PRDate) Then cmd.Parameters.AddWithValue("@PRDate", PRDate) Else cmd.Parameters.AddWithValue("@PRDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@CP", CP)
            cmd.Parameters.AddWithValue("@PCGroup", PCGroup)
            cmd.Parameters.AddWithValue("@PCSubGroup", PCSubGroup)
            cmd.Parameters.AddWithValue("@PRDivision", PRDivision)
            cmd.Parameters.AddWithValue("@ForDivision", ForDivision)
            cmd.Parameters.AddWithValue("@ReceiveLocation", ReceiveLocation)
            cmd.Parameters.AddWithValue("@UploadCompare", UploadCompare)
            cmd.Parameters.AddWithValue("@Company", Company)
            cmd.Parameters.AddWithValue("@TotalDiscount", TotalDiscount)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub InsertPurchaseOrder(ByVal purchaseID As Integer, ByVal revisionID As Integer, ByVal dateorder As String, ByVal supplierID As String, _
                                   ByVal estimateArr1 As String, ByVal estimateArr2 As String, ByVal estimateArr3 As String, ByVal estimateArr4 As String, _
                                   ByVal dateArrive As String, ByVal note As String, ByVal estimateDep1 As String, ByVal estimateDep2 As String, ByVal estimateDep3 As String, _
                                   ByVal estimateDep4 As String, ByVal shippingAgent As String, ByVal attn As String, ByVal delivery_shipment As String, ByVal condition1 As Boolean, _
                                   ByVal condition2 As Boolean, ByVal condition3 As Boolean, ByVal condition4 As Boolean, ByVal condition5 As Boolean, ByVal totalprice As Double, _
                                   ByVal vatRate As Double, ByVal vat As Double, ByVal grandtotal As Double, ByVal purchaseofficer As String, ByVal printnote As Boolean, _
                                   ByVal infoDate1 As String, ByVal infoDate2 As String, ByVal infoDate3 As String, ByVal infoDate4 As String, ByVal noteforshipmentReport As String, _
                                   ByVal pino As String, ByVal invdate As String, ByVal blno As String, ByVal bldate As String, ByVal trno As String, ByVal invno As String, _
                                   ByVal paymentby As String, ByVal paymentreference As String, ByVal insurancecompany As String, ByVal insuranceno As String, ByVal prno As String, _
                                   ByVal prdate As String, ByVal cp As String, ByVal pcgroup As Integer, ByVal pcsubgroup As Integer, ByVal prdivision As String, ByVal fordivision As String, _
                                   ByVal receivelocation As String, ByVal uploadcompare As String, ByVal SendDate As String, ByVal company As String, ByVal TotalDiscount As Double)
        Try
            myInsertPurchaseOrder(purchaseID, revisionID, dateorder, supplierID, String.Empty, String.Empty, String.Empty, String.Empty, _
                                  estimateArr1, estimateArr2, estimateArr3, estimateArr4, dateArrive, note, String.Empty, String.Empty, String.Empty, 0, 0, estimateDep1, _
                                  estimateDep2, estimateDep3, estimateDep4, shippingAgent, String.Empty, String.Empty, attn, delivery_shipment, String.Empty, _
                                  condition1, condition2, condition3, condition4, condition5, totalprice, vatRate, vat, grandtotal, purchaseofficer, printnote, 1, _
                                  infoDate1, infoDate2, infoDate3, infoDate4, noteforshipmentReport, String.Empty, pino, invdate, blno, bldate, String.Empty, trno, String.Empty, _
                                 invno, String.Empty, 0, paymentby, paymentreference, 0, 0, String.Empty, String.Empty, SendDate, String.Empty, String.Empty, String.Empty, _
                                 String.Empty, String.Empty, insurancecompany, insuranceno, String.Empty, String.Empty, prno, prdate, cp, pcgroup, pcsubgroup, prdivision, fordivision, _
                                  receivelocation, uploadcompare, company, TotalDiscount)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub myInsertPurchaseOrderDetailed(ByVal PurchaseID As Integer, ByVal RevisionID As Integer, ByVal No As Integer, ByVal ProductID As String, ByVal LotSupplier1 As String, ByVal LotSupplier2 As String,
                                              ByVal LotSupplier3 As String, ByVal LotSupplier4 As String, ByVal LotSupplier5 As String, ByVal Quantity1 As Double, ByVal Quantity2 As Double, ByVal Quantity3 As Double,
                                              ByVal Quantity4 As Double, ByVal Quantity5 As Double, ByVal TotalQty As Double, ByVal Unit As String, ByVal UnitCost As Double, ByVal Currency As String, ByVal Per As String,
                                              ByVal AmtQty As Double, ByVal Amount As Double, ByVal SProductId As String, ByVal SProductName As String, ByVal PackID As Integer, ByVal Packing As String, ByVal GPUnit As String,
                                              ByVal GTotalQty As Double, ByVal GPUnitCost As Double, ByVal GShow As Boolean, ByVal UnitCostBaht As Double, ByVal PriceNote As String, ByVal PCGroup As Integer,
                                              ByVal PCSubGroup As Integer, ByVal AssetID As String, ByVal discount As Double, ByVal SharingDiscount As Double, PRNo As String, PRItem As Integer)
        Try
            Dim cSQL As String = "Insert into DetailedPurchasing (PurchaseID, RevisionID, No, ProductID, LotSupplier1, LotSupplier2, LotSupplier3, LotSupplier4, LotSupplier5 " &
                                 ", Quantity1, Quantity2, Quantity3, Quantity4, Quantity5, TotalQty, Unit, UnitCost, Currency, Per, AmtQty, Amount " &
                                 ", SProductID, SProductName, PackID, Packing, GPUnit, GTotalQty, GPUnitCost, GShow, UnitCostBaht, PriceNote " &
                                 ", PCGroup, PCSubGroup, AssetID,Discount, SharingDiscount,PRNo,PRItem)VALUES(@PurchaseID,@RevisionID,@No,@ProductID,@LotSupplier1,@LotSupplier2,@LotSupplier3,@LotSupplier4,@LotSupplier5 " &
                                 ", @Quantity1, @Quantity2, @Quantity3, @Quantity4, @Quantity5, @TotalQty, @Unit, @UnitCost, @Currency, @Per, @AmtQty, @Amount " &
                                 ", @SProductID, @SProductName, @PackID, @Packing, @GPUnit, @GTotalQty, @GPUnitCost, @GShow, @UnitCostBaht, @PriceNote " &
                                 ", @PCGroup, @PCSubGroup, @AssetID, @Discount, @SharingDiscount,@PRNo,@PRItem)"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@RevisionID", RevisionID)
            cmd.Parameters.AddWithValue("@No", No)
            cmd.Parameters.AddWithValue("@ProductID", ProductID)
            cmd.Parameters.AddWithValue("@LotSupplier1", LotSupplier1)
            cmd.Parameters.AddWithValue("@LotSupplier2", LotSupplier2)
            cmd.Parameters.AddWithValue("@LotSupplier3", LotSupplier3)
            cmd.Parameters.AddWithValue("@LotSupplier4", LotSupplier4)
            cmd.Parameters.AddWithValue("@LotSupplier5", LotSupplier5)
            cmd.Parameters.AddWithValue("@Quantity1", Quantity1)
            cmd.Parameters.AddWithValue("@Quantity2", Quantity2)
            cmd.Parameters.AddWithValue("@Quantity3", Quantity3)
            cmd.Parameters.AddWithValue("@Quantity4", Quantity4)
            cmd.Parameters.AddWithValue("@Quantity5", Quantity5)
            cmd.Parameters.AddWithValue("@TotalQty", TotalQty)
            cmd.Parameters.AddWithValue("@Unit", Unit)
            cmd.Parameters.AddWithValue("@UnitCost", UnitCost)
            cmd.Parameters.AddWithValue("@Currency", Currency)
            cmd.Parameters.AddWithValue("@Per", Per)
            cmd.Parameters.AddWithValue("@AmtQty", AmtQty)
            cmd.Parameters.AddWithValue("@Amount", Amount)
            cmd.Parameters.AddWithValue("@SProductID", SProductId)
            cmd.Parameters.AddWithValue("@SProductName", SProductName)
            cmd.Parameters.AddWithValue("@PackID", PackID)
            cmd.Parameters.AddWithValue("@Packing", Packing)
            cmd.Parameters.AddWithValue("@GPUnit", GPUnit)
            cmd.Parameters.AddWithValue("@GTotalQty", GTotalQty)
            cmd.Parameters.AddWithValue("@GPUnitCost", GPUnitCost)
            cmd.Parameters.AddWithValue("@GShow", GShow)
            cmd.Parameters.AddWithValue("@UnitCostBaht", UnitCostBaht)
            cmd.Parameters.AddWithValue("@PriceNote", PriceNote)
            cmd.Parameters.AddWithValue("@PCGroup", PCGroup)
            cmd.Parameters.AddWithValue("@PCSubGroup", PCSubGroup)
            cmd.Parameters.AddWithValue("@AssetID", AssetID)
            cmd.Parameters.AddWithValue("@Discount", discount)
            cmd.Parameters.AddWithValue("@SharingDiscount", SharingDiscount)
            cmd.Parameters.AddWithValue("@PRNo", PRNo)
            cmd.Parameters.AddWithValue("@PRItem", PRItem)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub InsertPurchaseOrderDetailed(ByVal purchaseID As Integer, ByVal revisionId As Integer, ByVal no As Integer, ByVal productId As String,
                                           ByVal TotalQty As Double, ByVal unit As String, ByVal unitCost As Double, ByVal Amount As Double,
                                           ByVal sproductId As String, ByVal sproductName As String, ByVal packId As Integer, ByVal priceNote As String,
                                           ByVal pcgroup As Integer, ByVal pcsubgroup As Integer, ByVal assetId As String, ByVal discount As Double,
                                           ByVal SharingDiscount As Double, PRNo As String, PRItem As Integer, gshow As Boolean)
        Try
            myInsertPurchaseOrderDetailed(purchaseID, revisionId, no, productId, String.Empty, String.Empty, String.Empty, String.Empty, String.Empty,
                                           TotalQty, 0, 0, 0, 0, TotalQty, unit, unitCost, "Baht", 1, unitCost, Amount, sproductId, sproductName, packId,
                                          String.Empty, unit, TotalQty, unitCost, gshow, unitCost, priceNote, pcgroup, pcsubgroup, assetId, discount, SharingDiscount, PRNo, PRItem)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DeletePurchasing(ByVal poId As Integer, ByVal rId As Integer)
        Try
            Dim cSQL As String = "DELETE FROM Purchasing WHERE PurchaseID = @PurchaseID AND RevisionID = @RevisionID"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", poId)
            cmd.Parameters.AddWithValue("@RevisionID", rId)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DeletePurchasing(ByVal poId As Integer)
        Try
            Dim cSQL As String = "DELETE FROM Purchasing WHERE PurchaseID = @PurchaseID "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", poId)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DeleteDetailedPurchasing(ByVal poId As Integer)
        Try
            Dim cSQL As String = "DELETE FROM DetailedPurchasing WHERE PurchaseID = @PurchaseID"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", poId)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DeleteDetailedPurchasing(ByVal poId As Integer, ByVal rId As Integer)
        Try
            Dim cSQL As String = "DELETE FROM DetailedPurchasing WHERE PurchaseID = @PurchaseID AND RevisionID = @RevisionID"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", poId)
            cmd.Parameters.AddWithValue("@RevisionID", rId)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UpdatePurchaseOrder(ByVal PurchaseID As Integer, ByVal RevisionID As Integer, ByVal DateOrder As String, ByVal SupplierID As String, ByVal EstimateArr1 As String, ByVal EstimateArr2 As String, _
                                   ByVal EstimateArr3 As String, ByVal EstimateArr4 As String, ByVal DateArrive As String, ByVal Note As String, _
                                   ByVal CancelPO As Boolean, ByVal EstimateDep1 As String, ByVal EstimateDep2 As String, ByVal EstimateDep3 As String, ByVal EstimateDep4 As String, _
                                   ByVal ShippingAgent As String, ByVal AgentTel As String, ByVal ATTN As String, ByVal Delivery_Shipment As String, ByVal Condition1 As Boolean, ByVal Condition2 As Boolean, _
                                   ByVal Condition3 As Boolean, ByVal Condition4 As Boolean, ByVal Condition5 As Boolean, ByVal TotalPrice As Double, _
                                   ByVal VATRate As Double, ByVal Vat As Double, ByVal GrandTotal As Double, ByVal PurchaseOfficer As String, ByVal PrintNote As Boolean, _
                                   ByVal InfoDate1 As String, ByVal InfoDate2 As String, ByVal InfoDate3 As String, ByVal InfoDate4 As String, ByVal NoteForShipmentReport As String, _
                                   ByVal PINo As String, ByVal InvDate As String, ByVal BLNo As String, ByVal BLDate As String, ByVal TRNo As String, ByVal InvNo As String, _
                                   ByVal PaymentBy As String, ByVal PaymentReference As String, ByVal InsuranceCompany As String, ByVal InsuranceNo As String, ByVal PRNo As String, _
                                   ByVal PRDate As String, ByVal CP As String, ByVal PCGroup As Integer, ByVal PCSubGroup As Integer, ByVal PRDivision As String, ByVal ForDivision As String, _
                                   ByVal ReceiveLocation As String, ByVal UploadCompare As String, ByVal Company As String, ByVal totalDiscount As Double)
        Try
            Dim cSQL As String = "Update Purchasing Set DateOrder = @DateOrder,SupplierID = @SupplierID, EstimateArr1 = @EstimateArr1, EstimateArr2 = @EstimateArr2 " & _
            ",EstimateArr3 = @EstimateArr3, EstimateArr4 = @EstimateArr4, DateArrive = @DateArrive, Note = @Note, CancelPO = @CancelPO, EstimateDep1 = @EstimateDep1 " & _
            ",EstimateDep2 = @EstimateDep2, EstimateDep3 = @EstimateDep3, EstimateDep4 = @EstimateDep4, ShippingAgent = @ShippingAgent, AgentTel = @AgentTel " & _
            ",ATTN = @ATTN, Delivery_Shipment = @Delivery_Shipment, TotalPrice = @TotalPrice, VATRate = @VATRate, VAT = @VAT, GrandTotal = @GrandTotal " & _
            ",PurchaseOfficer = @PurchaseOfficer, PrintNote = @PrintNote, InfoDate1 = @InfoDate1, InfoDate2 = @InfoDate2, InfoDate3 = @InfoDate3, InfoDate4 = @InfoDate4 " & _
            ",NoteForShipmentReport = @NoteForShipmentReport, PINo = @PINo, InvDate = @InvDate, BLNo = @BLNo, BLDate = @BLDate, TRNo = @TRNo, InvNo =@InvNo " & _
            ",PaymentBy = @PaymentBy, PaymentReference = @PaymentReference, InsuranceCompany = @InsuranceCompany, InsuranceNo = @InsuranceNo, PRNo = @PRNo " & _
            ",PRDate = @PRDate, CP = @CP, PCGroup = @PCGroup, PCSubGroup = @PCSubGroup, PRDivision = @PRDivision, ForDivision = @ForDivision " & _
            ",Condition1 = @Condition1, Condition2 = @Condition2, Condition3 = @Condition3, Condition4 = @Condition4, Condition5 = @Condition5 " & _
            ",ReceiveLocation = @ReceiveLocation, UploadCompare = @UploadCompare,Company=@Company,TotalDiscount=@TotalDiscount " & _
            "WHERE PurchaseID = @PurchaseID AND RevisionID = @RevisionID "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@RevisionID", RevisionID)
            cmd.Parameters.AddWithValue("@DateOrder", CDate(DateOrder).ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@SupplierID", SupplierID)
            If Not String.IsNullOrEmpty(EstimateArr1) Then cmd.Parameters.AddWithValue("@EstimateArr1", EstimateArr1) Else cmd.Parameters.AddWithValue("@EstimateArr1", DBNull.Value)
            If Not String.IsNullOrEmpty(EstimateArr2) Then cmd.Parameters.AddWithValue("@EstimateArr2", EstimateArr2) Else cmd.Parameters.AddWithValue("@EstimateArr2", DBNull.Value)
            If Not String.IsNullOrEmpty(EstimateArr3) Then cmd.Parameters.AddWithValue("@EstimateArr3", EstimateArr3) Else cmd.Parameters.AddWithValue("@EstimateArr3", DBNull.Value)
            If Not String.IsNullOrEmpty(EstimateArr4) Then cmd.Parameters.AddWithValue("@EstimateArr4", EstimateArr4) Else cmd.Parameters.AddWithValue("@EstimateArr4", DBNull.Value)
            If Not String.IsNullOrEmpty(DateArrive) Then cmd.Parameters.AddWithValue("@DateArrive", DateArrive) Else cmd.Parameters.AddWithValue("@DateArrive", DBNull.Value)
            cmd.Parameters.AddWithValue("@Note", Note)
            cmd.Parameters.AddWithValue("@CancelPO", CancelPO)
            If Not String.IsNullOrEmpty(EstimateDep1) Then cmd.Parameters.AddWithValue("@EstimateDep1", EstimateDep1) Else cmd.Parameters.AddWithValue("@EstimateDep1", DBNull.Value)
            If Not String.IsNullOrEmpty(EstimateDep2) Then cmd.Parameters.AddWithValue("@EstimateDep2", EstimateDep2) Else cmd.Parameters.AddWithValue("@EstimateDep2", DBNull.Value)
            If Not String.IsNullOrEmpty(EstimateDep3) Then cmd.Parameters.AddWithValue("@EstimateDep3", EstimateDep3) Else cmd.Parameters.AddWithValue("@EstimateDep3", DBNull.Value)
            If Not String.IsNullOrEmpty(EstimateDep4) Then cmd.Parameters.AddWithValue("@EstimateDep4", EstimateDep4) Else cmd.Parameters.AddWithValue("@EstimateDep4", DBNull.Value)
            cmd.Parameters.AddWithValue("@ShippingAgent", ShippingAgent)
            cmd.Parameters.AddWithValue("@AgentTel", AgentTel)
            cmd.Parameters.AddWithValue("@ATTN", ATTN)
            cmd.Parameters.AddWithValue("@Delivery_Shipment", Delivery_Shipment)
            cmd.Parameters.AddWithValue("@Condition1", Condition1)
            cmd.Parameters.AddWithValue("@Condition2", Condition2)
            cmd.Parameters.AddWithValue("@Condition3", Condition3)
            cmd.Parameters.AddWithValue("@Condition4", Condition4)
            cmd.Parameters.AddWithValue("@Condition5", Condition5)
            cmd.Parameters.AddWithValue("@TotalPrice", TotalPrice)
            cmd.Parameters.AddWithValue("@VATRate", VATRate)
            cmd.Parameters.AddWithValue("@VAT", Vat)
            cmd.Parameters.AddWithValue("@GrandTotal", GrandTotal)
            cmd.Parameters.AddWithValue("@PurchaseOfficer", PurchaseOfficer)
            cmd.Parameters.AddWithValue("@PrintNote", PrintNote)
            If Not String.IsNullOrEmpty(InfoDate1) Then cmd.Parameters.AddWithValue("@InfoDate1", InfoDate1) Else cmd.Parameters.AddWithValue("@InfoDate1", DBNull.Value)
            If Not String.IsNullOrEmpty(InfoDate2) Then cmd.Parameters.AddWithValue("@InfoDate2", InfoDate2) Else cmd.Parameters.AddWithValue("@InfoDate2", DBNull.Value)
            If Not String.IsNullOrEmpty(InfoDate3) Then cmd.Parameters.AddWithValue("@InfoDate3", InfoDate3) Else cmd.Parameters.AddWithValue("@InfoDate3", DBNull.Value)
            If Not String.IsNullOrEmpty(InfoDate4) Then cmd.Parameters.AddWithValue("@InfoDate4", InfoDate4) Else cmd.Parameters.AddWithValue("@InfoDate4", DBNull.Value)
            cmd.Parameters.AddWithValue("@NoteForShipmentReport", NoteForShipmentReport)
            cmd.Parameters.AddWithValue("@PINo", PINo)
            If Not String.IsNullOrEmpty(InvDate) Then cmd.Parameters.AddWithValue("@InvDate", InvDate) Else cmd.Parameters.AddWithValue("@InvDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@BLNO", BLNo)
            If Not String.IsNullOrEmpty(BLDate) Then cmd.Parameters.AddWithValue("@BLDate", BLDate) Else cmd.Parameters.AddWithValue("@BLDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@TRNo", TRNo)
            cmd.Parameters.AddWithValue("@InvNo", InvNo)
            cmd.Parameters.AddWithValue("@PaymentBy", PaymentBy)
            cmd.Parameters.AddWithValue("@PaymentReference", PaymentReference)
            cmd.Parameters.AddWithValue("@InsuranceCompany", InsuranceCompany)
            cmd.Parameters.AddWithValue("@InsuranceNo", InsuranceNo)
            cmd.Parameters.AddWithValue("@PRNo", PRNo)
            If Not String.IsNullOrEmpty(PRDate) Then cmd.Parameters.AddWithValue("@PRDate", PRDate) Else cmd.Parameters.AddWithValue("@PRDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@CP", CP)
            cmd.Parameters.AddWithValue("@PCGroup", PCGroup)
            cmd.Parameters.AddWithValue("@PCSubGroup", PCSubGroup)
            cmd.Parameters.AddWithValue("@PRDivision", PRDivision)
            cmd.Parameters.AddWithValue("@ForDivision", ForDivision)
            cmd.Parameters.AddWithValue("@ReceiveLocation", ReceiveLocation)
            cmd.Parameters.AddWithValue("@UploadCompare", UploadCompare)
            cmd.Parameters.AddWithValue("@Company", Company)
            cmd.Parameters.AddWithValue("@TotalDiscount", totalDiscount)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UpdatePurchaseOrder(ByVal PurchaseID As Integer, ByVal RevisionID As Integer,
                                   ByVal Invoice As String, ByVal InvoiceDate As String, ByVal BLNO As String,
                                   ByVal BLDate As String, ByVal DateArrive As String, ByVal InsuranceNo As String,
                                   ByVal NoteForShipmentReport As String, ByVal CancelPO As Boolean, ByVal CP As String,
                                   LotShipment As String, PaymentBy As String, PaymentReference As String)
        Try
            Dim cSQL As String = "Update Purchasing Set InvNo = @InvNo,InvDate = @InvDate, BLNo = @BLNo, BLDate = @BLDate ,DateArrive = @DateArrive " &
                                 ",InsuranceNo = @InsuranceNo,NoteForShipmentReport = @NoteForShipmentReport,CancelPO = @CancelPO,CP = @CP,LotShipment=@LotShipment " &
                                 ",PaymentBy = @PaymentBy, PaymentReference = @PaymentReference " &
                                 "WHERE PurchaseID = @PurchaseID And RevisionID = @RevisionID "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@RevisionID", RevisionID)
            cmd.Parameters.AddWithValue("@InvNo", Invoice)
            cmd.Parameters.AddWithValue("@PaymentBy", PaymentBy)
            cmd.Parameters.AddWithValue("@PaymentReference", PaymentReference)
            If Not String.IsNullOrEmpty(InvoiceDate) Then cmd.Parameters.AddWithValue("@InvDate", InvoiceDate) Else cmd.Parameters.AddWithValue("@InvDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@BLNO", BLNO)
            If Not String.IsNullOrEmpty(BLDate) Then cmd.Parameters.AddWithValue("@BLDate", BLDate) Else cmd.Parameters.AddWithValue("@BLDate", DBNull.Value)
            If Not String.IsNullOrEmpty(DateArrive) Then cmd.Parameters.AddWithValue("@DateArrive", DateArrive) Else cmd.Parameters.AddWithValue("@DateArrive", DBNull.Value)
            cmd.Parameters.AddWithValue("@InsuranceNo", InsuranceNo)
            cmd.Parameters.AddWithValue("@NoteForShipmentReport", NoteForShipmentReport)
            cmd.Parameters.AddWithValue("@CancelPO", CancelPO)
            cmd.Parameters.AddWithValue("@CP", CP)
            cmd.Parameters.AddWithValue("@LotShipment", LotShipment)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UpdateCancel(ByVal PurchaseID As Integer, ByVal RevisionID As Integer, ByVal NoteForShipmentReport As String, ByVal DBName As String)
        Try
            Dim cSQL As String = "Update " & DBName & "dbo.Purchasing SET CancelPO = 1,NoteForShipmentReport = @NoteForShipmentReport Where PurchaseID = @PurchaseID And RevisionID = @RevisionID "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@RevisionID", RevisionID)
            cmd.Parameters.AddWithValue("@NoteForShipmentReport", NoteForShipmentReport)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UpdateStatus(ByVal PurchaseID As Integer, ByVal RevisionID As Integer)
        Try
            Dim cSQL As String = "Update Purchasing SET UpdateStock = 1 Where PurchaseID = @PurchaseID And RevisionID = @RevisionID "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@RevisionID", RevisionID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UpdateApprove(ByVal PurchaseID As Integer, ByVal RevisionID As Integer, ByVal ApprovedBy As String, ByVal Status As Integer, ByVal NoteForApprove As String)
        Try
            Dim cSQL As String = "Update Purchasing SET ApprovedBy = @ApprovedBy, ApprovedDate = GetDate(), ApprovedStaus = @ApprovedStatus,NoteForApprove = @NoteForApprove " &
                                 "WHERE PurchaseID = @PurchaseID And RevisionID = @RevisionID "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@RevisionID", RevisionID)
            cmd.Parameters.AddWithValue("@ApprovedBy", ApprovedBy)
            cmd.Parameters.AddWithValue("@ApprovedStatus", Status)
            cmd.Parameters.AddWithValue("@NoteForApprove", NoteForApprove)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UpdateApprove(ByVal PurchaseID As Integer, ByVal RevisionID As Integer)
        Try
            Dim cSQL As String = "Update Purchasing SET ApprovedBy = @ApprovedBy, ApprovedDate = NULL, ApprovedStaus = @ApprovedStatus,NoteForApprove = @NoteForApprove " &
                                 "WHERE PurchaseID = @PurchaseID And RevisionID = @RevisionID "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@RevisionID", RevisionID)
            cmd.Parameters.AddWithValue("@ApprovedBy", DBNull.Value)
            cmd.Parameters.AddWithValue("@ApprovedStatus", 0)
            cmd.Parameters.AddWithValue("@NoteForApprove", DBNull.Value)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UpdateRollBackPurchaseOrder(ByVal PurchaseID As Integer, ByVal RevisionID As Integer)
        Try
            Dim cSQL As String = "UPDATE Purchasing SET UpdateStock=0 WHERE PurchaseID = @PurchaseID And RevisionID = @RevisionID "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@RevisionID", RevisionID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UpdateRollBackPurchaseOrder(ByVal PurchaseID As Integer, ByVal RevisionID As Integer, ByVal LotShipment As String)
        Try
            Dim cSQL As String = "UPDATE Purchasing SET UpdateStock=0,LotShipment = '' WHERE PurchaseID = @PurchaseID AND RevisionID = @RevisionID "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@RevisionID", RevisionID)
            cmd.Parameters.AddWithValue("@LotShipment", LotShipment)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UpdateRollBackPurchaseOrderDetail(ByVal PurchaseID As Integer, ByVal RevisionID As Integer)
        Try
            Dim cSQL As String = "UPDATE DetailedPurchasing SET LotID1=0, LotID2=0, LotID3=0, LotID4=0, LotID5=0 WHERE PurchaseID=@PurchaseID AND RevisionID = @RevisionID "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@RevisionID", RevisionID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

#End Region

#Region "PurchaseOrderDetailed"

    Public Function GetPurchaseOrderDetail(ByVal pruchaseId As Integer, ByVal revisionId As Integer) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT DP.*,ProductName,P.ProductNameShow " &
            ",cast(DP.PCGroup AS VARCHAR) + '.' + cast(DP.PCSubGroup AS VARCHAR) NewKey,RD.PRNO,RD.ItemNo " &
            ",RD.Detail,RD.Code,RD.Quantity RDQuantity,RD.Unit RDUnit,RD.Note RDNote,RD.SpecialSpec  " &
            ",RD.Model,RD.Material,RD.Color,RD.[Size],RD.Brand,RD.WorkType,RD.DescriptionType,RD.isCancel,RD.CancelNote,RD.SpecialSpec,VPC.Class,SharingDisCount " &
            ",CAST(Qty AS VARCHAR) + ' ' + Pack.Unit + '/' + Pack.Pack Pack " &
            "FROM DetailedPurchasing DP LEFT JOIN Products P ON DP.ProductID = P.ProductID " &
            "LEFT OUTER JOIN PurchaseRequestDetail RD ON DP.PurchaseID = RD.PurchaseID AND DP.No = RD.PurchaseItem " &
            "LEFT OUTER JOIN VProductClass VPC ON DP.AssetID = VPC.Code " &
            "LEFT JOIN Pack ON DP.PackID = Pack.PackID " &
            "WHERE DP.PurchaseID = " & pruchaseId
            If revisionId = -1 Then
                cSQL &= " AND RevisionId = (SELECT MAX(RevisionId) FROM Purchasing WHERE PurchaseID = " & pruchaseId & ") "
            Else
                cSQL &= " AND RevisionId = " & revisionId
            End If
            cSQL &= " Order By No "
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
    '-- Modify By Pook : 2014-02-27 ------------------------------
    Public Function GetDetailedPurchasingByReceiveID(ByVal ReceiveID As Integer) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT     DetailedPurchasing.PurchaseID, DetailedPurchasing.RevisionID, DetailedPurchasing.No, DetailedPurchasing.ProductID,"
            cSQL &= "           DetailedPurchasing.SProductName, DetailedPurchasing.UnitCostBaht, DetailedPurchasing.TotalQty, DetailedPurchasing.LotID1, "
            cSQL &= "           DetailedPurchasing.Unit, DetailedPurchasing.UnitCost, DetailedPurchasing.Discount, DetailedPurchasing.Amount,SharingDisCount, "
            cSQL &= "           DetailedPurchasing.Currency, DetailedPurchasing.Per, "
            cSQL &= "           PurchaseRequestDetail.PRNO,PurchaseRequestDetail.ItemNo, " 'เอา PR มาโชว์ด้วย
            cSQL &= "           DetailedPurchasing.H_Quality1,DetailedPurchasing.H_Quality2,DetailedPurchasing.H_Quality3,DetailedPurchasing.H_Quality4,DetailedPurchasing.H_Quality5,DetailedPurchasing.H_Quality6,DetailedPurchasing.H_Quality7,DetailedPurchasing.H_Quality8,DetailedPurchasing.H_Quality9,DetailedPurchasing.H_QualityA,"
            cSQL &= "           Products.ProductName, "
            cSQL &= "           R.ReceiveID " 'เอาไปใช้ใน repeater ตัวลูก
            cSQL &= " FROM      DetailedPurchasing INNER JOIN "
            cSQL &= " ( "
            cSQL &= "	SELECT   DISTINCT  PurchaseReceive.ReceiveID , PurchaseReceive.PurchaseID, PurchaseReceive.RevisionID, PurchaseReceiveDetail.ItemNo     "
            cSQL &= "	FROM       PurchaseReceive INNER JOIN PurchaseReceiveDetail ON PurchaseReceive.ReceiveID = PurchaseReceiveDetail.ReceiveID"
            cSQL &= "   WHERE     PurchaseReceive.ReceiveID =  " & ReceiveID
            cSQL &= " )  AS R "
            cSQL &= " ON  DetailedPurchasing.PurchaseID =  R.PurchaseID "
            cSQL &= " AND DetailedPurchasing.RevisionID = R.RevisionID  "
            cSQL &= " AND DetailedPurchasing.No = R.ItemNo "

            cSQL &= " LEFT OUTER JOIN PurchaseRequestDetail  ON DetailedPurchasing.PurchaseID = PurchaseRequestDetail.PurchaseID AND DetailedPurchasing.No = PurchaseRequestDetail.PurchaseItem"
            cSQL &= " LEFT OUTER JOIN Products  ON DetailedPurchasing.ProductID = Products.ProductID "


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
    '--------------------------------------------------------------
    Public Sub UpdatePurchaseOrderDetail(ByVal FieldName As String, ByVal LotID As Integer, ByVal PurchaseID As Integer, ByVal RevisionID As Integer, ByVal No As Integer)
        Try
            Dim cSQL As String = "Update DetailedPurchasing SET " & FieldName & " = @LotID Where PurchaseID = @PurchaseID AND RevisionID = @RevisionID AND NO = @NO"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@LotID", LotID)
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@RevisionID", RevisionID)
            cmd.Parameters.AddWithValue("@NO", No)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UpdatePurchasing(ByVal PurchaseId As Integer, ByVal RID As Integer, ByVal LotShipment As String)
        Try
            Dim cSQL As String = "Update Purchasing SET LotShipment = @LotShipment,UpdateStock = 1 WHERE PurchaseID = @PurchaseID AND RevisionID = @RevisionID"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseId", PurchaseId)
            cmd.Parameters.AddWithValue("@RevisionID", RID)
            cmd.Parameters.AddWithValue("@LotShipment", LotShipment)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

#Region "PurchaseRequest"

    Public Function GetPurchaseRequest(ByVal PRNO As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT *,cast(PCGroup AS VARCHAR) + '.' + cast(PCSubGroup AS VARCHAR) NewKey " & _
                                 "FROM PurchaseRequest WHERE PRNO='" & PRNO & "'"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Sub InsertPurchaseRequest(ByVal PRNO As String, ByVal RequestDate As String, ByVal RequestBy As String, _
                                     ByVal Division As String, ByVal Purpose As String, ByVal ApprovedBy As String, ByVal ApprovedFor As String, _
                                     ByVal ApprovedDate As String, ByVal EnterBy As String, ByVal EnterDate As String, ByVal EditBy As String, _
                                     ByVal EditDate As String, ByVal PurchaseID As Integer, ByVal Status As Integer, ByVal Note As String, _
                                     ByVal ApproveNote As String, ByVal PCGroup As Integer, ByVal PCSubGroup As Integer, ByVal ForDivision As String, _
                                     ByVal RepairNo As String, ByVal NeedMM As Boolean, ByVal AcknowledgeDate As String, ByVal AcknowledgeBy As String, _
                                     ByVal AcknowledgeNote As String, ByVal ReceiveDate As String)
        Try
            Dim cSQL As String = "INSERT INTO dbo.PurchaseRequest(PRNO,RequestDate,RequestBy,Division, " & _
                                 "Purpose,ApprovedBy,ApprovedFor,ApprovedDate,EnterBy,EnterDate,EditBy, " & _
                                 "EditDate,PurchaseID,Status,Note,ApproveNote,PCGroup,PCSubGroup,ForDivision, " & _
                                 "RepairNo,NeedMM,AcknowledgeDate,AcknowledgeBy,AcknowledgeNote,ReceiveDate) " & _
                                 "VALUES(@PRNO,@RequestDate,@RequestBy,@Division,@Purpose,@ApprovedBy, " & _
                                 "@ApprovedFor,@ApprovedDate,@EnterBy,@EnterDate,@EditBy,@EditDate,@PurchaseID, " & _
                                 "@Status,@Note,@ApproveNote,@PCGroup,@PCSubGroup,@ForDivision,@RepairNo,@NeedMM, " & _
                                 "@AcknowledgeDate,@AcknowledgeBy,@AcknowledgeNote,@ReceiveDate) "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PRNO", PRNO)
            If Not String.IsNullOrEmpty(RequestDate) Then cmd.Parameters.AddWithValue("@RequestDate", CDate(RequestDate)) Else cmd.Parameters.AddWithValue("@RequestDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@RequestBy", RequestBy)
            cmd.Parameters.AddWithValue("@Division", Division)
            cmd.Parameters.AddWithValue("@Purpose", Purpose)
            cmd.Parameters.AddWithValue("@ApprovedBy", ApprovedBy)
            cmd.Parameters.AddWithValue("@ApprovedFor", ApprovedFor)
            If Not String.IsNullOrEmpty(ApprovedDate) Then cmd.Parameters.AddWithValue("@ApprovedDate", CDate(ApprovedDate)) Else cmd.Parameters.AddWithValue("@ApprovedDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@EnterBy", EnterBy)
            If Not String.IsNullOrEmpty(EnterDate) Then cmd.Parameters.AddWithValue("@EnterDate", CDate(EnterDate)) Else cmd.Parameters.AddWithValue("@EnterDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@EditBy", EditBy)
            If Not String.IsNullOrEmpty(EditDate) Then cmd.Parameters.AddWithValue("@EditDate", CDate(EditDate)) Else cmd.Parameters.AddWithValue("@EditDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@Status", Status)
            cmd.Parameters.AddWithValue("@Note", Note)
            cmd.Parameters.AddWithValue("@ApproveNote", ApproveNote)
            cmd.Parameters.AddWithValue("@PCGroup", PCGroup)
            cmd.Parameters.AddWithValue("@PCSubGroup", PCSubGroup)
            cmd.Parameters.AddWithValue("@ForDivision", ForDivision)
            cmd.Parameters.AddWithValue("@RepairNo", RepairNo)
            cmd.Parameters.AddWithValue("@NeedMM", NeedMM)
            If Not String.IsNullOrEmpty(AcknowledgeDate) Then cmd.Parameters.AddWithValue("@AcknowledgeDate", CDate(AcknowledgeDate)) Else cmd.Parameters.AddWithValue("@AcknowledgeDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@AcknowledgeBy", AcknowledgeBy)
            cmd.Parameters.AddWithValue("@AcknowledgeNote", AcknowledgeNote)
            If Not String.IsNullOrEmpty(ReceiveDate) Then cmd.Parameters.AddWithValue("@ReceiveDate", CDate(ReceiveDate)) Else cmd.Parameters.AddWithValue("@ReceiveDate", DBNull.Value)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DeletePurchaseRequest(ByVal DBName As String, ByVal PRNO As String, ByVal ApproveNote As String)
        Try
            Dim cSQL As String = "UPDATE " & DBName & "dbo.PurchaseRequest SET Status = 3," & _
                                 "ApproveNote = @ApproveNote WHERE PRNO = @PRNO "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PRNO", PRNO)
            cmd.Parameters.AddWithValue("ApproveNote", ApproveNote)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Function PRCancelOrDelete(ByVal PurchaseID As Integer, ByVal PRNO As String) As Boolean
        Try
            Dim cSQL As String = "SELECT Count(ItemNo) CItemPR FROM PurchaseRequestDetail WHERE PRNO = @PRNO"
            'GET ItemAll PR 
            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim AllItemPR As Integer = 0
            Dim ItemPRInPO As Integer = 0
            If conn.State = ConnectionState.Closed Then conn.Open()
            cmd.Parameters.AddWithValue("@PRNO", PRNO)
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj Is DBNull.Value Then
                AllItemPR = 0
            Else
                AllItemPR = CInt(obj)
            End If
            'GET ItemAll PR IN PONO
            cSQL = "SELECT Count(ItemNo) CItemPR FROM PurchaseRequestDetail WHERE PRNO = @PRNO AND PurchaseID = @PurchaseID"
            cmd = New SqlCommand(cSQL, conn)
            If conn.State = ConnectionState.Closed Then conn.Open()
            cmd.Parameters.AddWithValue("@PRNO", PRNO)
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            obj = New Object
            obj = cmd.ExecuteScalar
            If obj Is DBNull.Value Then
                ItemPRInPO = 0
            Else
                ItemPRInPO = CInt(obj)
            End If
            If ItemPRInPO = AllItemPR Then Return True Else Return False
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function GetMaxPRNO(ByVal RequestDate As String, ByVal DBName As String, ByVal company As String) As String
        Try
            Dim cYYMM As String = company & Right(CStr(Year(RequestDate) + 543), 2) & "-" & CDate(RequestDate).ToString("MM") & "-"
            Dim cSQL As String = "SELECT MAX(PRNO) AS MaxNo FROM " & DBName & " dbo.PurchaseRequest WHERE (SUBSTRING( PRNO, 1, 8) = '" & cYYMM & "')"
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
            'Dim resultZero As String = String.Format(digit - Len(CStr(varTemp)), "0") & CStr(varTemp)
            Return resultZero
        Catch ex As Exception
            Throw ex
        End Try
    End Function

#End Region

#Region "PurchaseRequestDetail"

    Public Function GetPurchaseRequestDetail(ByVal PRNo As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT PurchaseRequestDetail.*,P.ProductName,cast(PurchaseRequestDetail.PCGroup AS VARCHAR) + '.' + cast(PurchaseRequestDetail.PCSubGroup AS VARCHAR) NewKey, " & _
                                " PR.PurposeFor " & _
                                "FROM PurchaseRequestDetail LEFT JOIN Products P ON PurchaseRequestDetail.ProductID = P.ProductID " & _
                                " LEFT JOIN PurchaseRequest PR ON PurchaseRequestDetail.PRNO = PR.PRNO " & _
                                " WHERE PurchaseRequestDetail.PRNO='" & PRNo & "' AND PurchaseRequestDetail.isCancel = 0 AND PurchaseRequestDetail.PurchaseID IS NULL"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetPurchaseRequestDetailed(ByVal PRNo As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT PR.PRNO, PR.RequestDate, PR.RequestBy, PR.Division, PR.ForDivision, PR.Purpose, " & _
                                "PR.RepairNo, PR.PCGroup,PR.PCSubGroup, PRD.ItemNo,PRD.ProductID, PRD.Detail,PRD.Capacity,PRD.Model,PRD.Material,PRD.Color,PRD.Size,PRD.Brand, PRD.Quantity, PRD.Unit, " & _
                                "PRD.PCGroup AS SPCGroup, PRD.PCSubGroup AS SPCSubGroup,cast(PRD.PCGroup AS VARCHAR) + '.' + cast(PRD.PCSubGroup AS VARCHAR) NewKey,P.ProductName, " & _
                                "PR.PurposeFor " & _
                                "FROM PurchaseRequestDetail PRD INNER JOIN PurchaseRequest PR ON PRD.PRNO = PR.PRNO LEFT JOIN Products P ON PRD.ProductID = P.ProductID " & _
                                "WHERE PRD.PRNO +'|'+ cast(ItemNo AS varchar) IN (" & PRNo & ") AND isCancel = 0"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Sub UpdatePurchaseRequestDetail(ByVal PurchaseID As Integer, ByVal PurchaseItem As Integer, ByVal PRNO As String, ByVal ItemNo As Integer)
        Try                                                                                                             'this senDate mean Revise Date
            Dim cSQL As String = "UPDATE PurchaseRequestDetail SET PurchaseID = @PurchaseID , PurchaseItem = @PurchaseItem " & _
                                "WHERE PRNO = @PRNO AND ItemNo = @ItemNo "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If

            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@PurchaseItem", PurchaseItem)
            cmd.Parameters.AddWithValue("@PRNO", PRNO)
            cmd.Parameters.AddWithValue("@ItemNo", ItemNo)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UpdatePurchaseRequestDetail(ByVal PRNO As String, ByVal causeId As Integer)
        Try
            Dim cSQL As String = "UPDATE PurchaseRequest SET CauseID = @CauseID " & _
                                "WHERE PRNO = @PRNO "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If


            cmd.Parameters.AddWithValue("@PRNO", PRNO)
            cmd.Parameters.AddWithValue("@causeId", IIf(causeId = 0, DBNull.Value, causeId))
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub ClearPR(ByVal PurchaseID As Integer)
        Try
            Dim cSQL As String = "UPDATE PurchaseRequestDetail SET PurchaseID=NULL, PurchaseItem=NULL WHERE PurchaseID=" & PurchaseID
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If

            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub InsertPurchaseRequestDetail(ByVal PRNO As String, ByVal ItemNo As Integer, ByVal Detail As String, ByVal Code As String, _
                                           ByVal Quantity As Double, ByVal Unit As String, ByVal Note As String, ByVal PCGroup As Integer, ByVal PCSubGroup As Integer, _
                                           ByVal PurchaseID As Integer, ByVal PurchaseItem As Integer, ByVal Model As String, ByVal Material As String, ByVal Color As String, _
                                           ByVal Size As String, ByVal Brand As String, ByVal WorkType As String, ByVal DescriptionType As String, _
                                           ByVal isCancel As Boolean, ByVal CancelNote As String, ByVal SpecialSpec As Boolean, ByVal CancelBy As String)
        Try
            Dim cSQL As String = "INSERT INTO dbo.PurchaseRequestDetail(PRNO,ItemNo,Detail,Code,Quantity,Unit,Note,PCGroup,PCSubGroup,PurchaseID " & _
                                 ",PurchaseItem,Model,Material,Color,Size,Brand,WorkType,DescriptionType " & _
                                 ",isCancel,CancelNote,CancelBy,CancelDate,SpecialSpec) " & _
                                 "VALUES(@PRNO,@ItemNo,@Detail,@Code,@Quantity,@Unit,@Note,@PCGroup,@PCSubGroup,@PurchaseID " & _
                                  ",@PurchaseItem,@Model,@Material,@Color,@Size,@Brand,@WorkType,@DescriptionType " & _
                                  ",@isCancel,@CancelNote,@CancelBy,GetDate(),@SpecialSpec)"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PRNO", PRNO)
            cmd.Parameters.AddWithValue("@ItemNo", ItemNo)
            cmd.Parameters.AddWithValue("@Detail", Detail)
            cmd.Parameters.AddWithValue("@Code", Code)
            cmd.Parameters.AddWithValue("@Quantity", Quantity)
            cmd.Parameters.AddWithValue("@Unit", Unit)
            cmd.Parameters.AddWithValue("@Note", Note)
            cmd.Parameters.AddWithValue("@PCGroup", PCGroup)
            cmd.Parameters.AddWithValue("@PCSubGroup", PCSubGroup)
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@PurchaseItem", PurchaseItem)
            cmd.Parameters.AddWithValue("@Model", Model)
            cmd.Parameters.AddWithValue("@Material", Material)
            cmd.Parameters.AddWithValue("@Color", Color)
            cmd.Parameters.AddWithValue("@Size", Size)
            cmd.Parameters.AddWithValue("@Brand", Brand)
            cmd.Parameters.AddWithValue("@WorkType", WorkType)
            cmd.Parameters.AddWithValue("@DescriptionType", DescriptionType)
            cmd.Parameters.AddWithValue("@isCancel", isCancel)
            cmd.Parameters.AddWithValue("@CancelNote", CancelNote)
            cmd.Parameters.AddWithValue("@CancelBy", CancelBy)
            cmd.Parameters.AddWithValue("@SpecialSpec", SpecialSpec)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub CancelPurchaseRequestDetial(ByVal DBName As String, ByVal PRNO As String, ByVal CancelNote As String, ByVal ItemNo As Integer, Optional ByVal isCancel As Integer = 1)
        Try
            Dim cSQL As String = "UPDATE " & DBName & "dbo.PurchaseRequestDetail SET isCancel = @isCancel,CancelNote = @CancelNote " & _
                                 "WHERE PRNO = @PRNO AND ItemNo = @ItemNo"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PRNO", PRNO)
            cmd.Parameters.AddWithValue("@ItemNo", ItemNo)
            cmd.Parameters.AddWithValue("@CancelNote", CancelNote)
            cmd.Parameters.AddWithValue("@isCancel", isCancel)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

#Region "PurchaseRequestNote"

    Public Sub InsertPurchaseRequestNote(ByVal DBName As String, ByVal PRNO As String, ByVal ItemNote As String, ByVal NoteBy As String, ByVal NoteText As String)
        Try
            Dim cSQL As String = "INSERT INTO " & DBName & "dbo.PurchaseRequestNote(PRNO,ItemNote,NoteBy,NoteText,NoteDate,FalgRead)" & _
                                 "VALUES(@PRNO,@ItemNote,@NoteBy,@NoteText,GetDate(),0)"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PRNO", PRNO)
            cmd.Parameters.AddWithValue("@ItemNote", ItemNote)
            cmd.Parameters.AddWithValue("@NoteBy", NoteBy)
            cmd.Parameters.AddWithValue("@NoteText", NoteText)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub MovePurchaseRequestNote(ByVal PRNO As String, ByVal ItemNote As String, ByVal NoteBy As String, ByVal NoteText As String, _
                                       ByVal NoteDate As String, ByVal FalgRead As Boolean)
        Try
            Dim cSQL As String = "INSERT INTO dbo.PurchaseRequestNote(PRNO,ItemNote,NoteBy,NoteText,NoteDate,FalgRead)" & _
                                 "VALUES(@PRNO,@ItemNote,@NoteBy,@NoteText,@NoteDate,@FalgRead)"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PRNO", PRNO)
            cmd.Parameters.AddWithValue("@ItemNote", ItemNote)
            cmd.Parameters.AddWithValue("@NoteBy", NoteBy)
            cmd.Parameters.AddWithValue("@NoteText", NoteText)
            cmd.Parameters.AddWithValue("@NoteDate", CDate(NoteDate).ToString("dd MMM yyyy HH:mm"))
            cmd.Parameters.AddWithValue("@FalgRead", FalgRead)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Function GetPurchaseRequestNote(ByVal PRNO As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT PRNO,ItemNote,NoteBy,NoteText,NoteDate,FalgRead FROM " & _
                                 "PurchaseRequestNote WHERE PRNO = '" & PRNO & "'"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetMaxItemNote(ByVal PRNO As String) As Integer
        Try
            Dim cSQL As String = "SELECT MAX(ItemNote) AS MaxNo FROM  dbo.PurchaseRequestNote WHERE (PRNO= '" & PRNO & "')"
            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As String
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

#End Region

#Region "PurchasingDueDate"

    Public Function GetPurchasingDueDate(ByVal POID As Integer, ByVal RID As Integer) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT * FROM PurchasingDuedate WHERE PurchaseID=" & POID & " ORDER BY PaymentNo"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

#End Region

#Region "Journal"

    Public Function GetJournal(ByVal JRID As Integer) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT * FROM Journal WHERE JRID = " & JRID
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

#End Region



#Region "Update Stock"
    '-- Modify By Pook : 2014-02-27 ------------------------------
    Public Function GetBlankLot() As DataTable
        Dim dt As DataTable = New DataTable
        With dt
            .Columns.Add(New DataColumn("LotID", Type.GetType("System.Int64")))
            .Columns.Add(New DataColumn("ProductID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("SupplierCertificate", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("PurchaseID", Type.GetType("System.Int32")))
            .Columns.Add(New DataColumn("DateOrder", Type.GetType("System.String"))) ' ให้เป็น String ก่อน เพื่อให้ใส่ dd MMM yyyy ได้
            .Columns.Add(New DataColumn("Quantity", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("Unit", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("VesselName", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("DateInStock", Type.GetType("System.String"))) ' ให้เป็น String ก่อน เพื่อให้ใส่ dd MMM yyyy ได้
            .Columns.Add(New DataColumn("UnitCost", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("UnitCostBaht", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("AmountInStock", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("SupplierID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("LotSupplier", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("LotShipment", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("MUnit", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("Per", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("Multiplier", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("Account", Type.GetType("System.Int16")))
            .Columns.Add(New DataColumn("Note1", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("H_Quality1", Type.GetType("System.String"))) : .Columns.Add(New DataColumn("H_Quality2", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("H_Quality3", Type.GetType("System.String"))) : .Columns.Add(New DataColumn("H_Quality4", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("H_Quality5", Type.GetType("System.String"))) : .Columns.Add(New DataColumn("H_Quality6", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("H_Quality7", Type.GetType("System.String"))) : .Columns.Add(New DataColumn("H_Quality8", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("H_Quality9", Type.GetType("System.String"))) : .Columns.Add(New DataColumn("H_QualityA", Type.GetType("System.String")))
        End With
        Return dt
    End Function
    Public Function GetBlankLotWarehouse() As DataTable
        Dim dt As DataTable = New DataTable
        With dt
            .Columns.Add(New DataColumn("LotID", Type.GetType("System.Int64")))
            .Columns.Add(New DataColumn("WHID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("Quantity", Type.GetType("System.Double")))
        End With
        Return dt
    End Function
    Public Function GetBlankLotLocation() As DataTable
        Dim dt As DataTable = New DataTable
        With dt
            .Columns.Add(New DataColumn("LotID", Type.GetType("System.Int64")))
            .Columns.Add(New DataColumn("WHID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("LocationID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("Quantity", Type.GetType("System.Double")))
            'Filed ที่เพิ่มไปเพื่อไว้ตอน Update LotLocation ว่ามันจะ + หรือ - จำนวน Quantity
            .Columns.Add(New DataColumn("increaseORdecrease", Type.GetType("System.String")))
        End With
        Return dt
    End Function
    Public Function GetBlankStockCards() As DataTable
        Dim dt As DataTable = New DataTable
        With dt
            .Columns.Add(New DataColumn("ProductID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("ProductName", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("DocDate", Type.GetType("System.String"))) ' ให้เป็น String ก่อน เพื่อให้ใส่ dd MMM yyyy ได้
            .Columns.Add(New DataColumn("cluster", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("DocID", Type.GetType("System.Int32")))
            .Columns.Add(New DataColumn("DocNo", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("RefID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("RefName", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("LotShipment", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("LotID", Type.GetType("System.Int64")))
            .Columns.Add(New DataColumn("Quantity", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("Unit", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("Price", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("Currency", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("UnitCostBaht", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("SupplierID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("SupplierName", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("CostingComplete", Type.GetType("System.Int16")))
            .Columns.Add(New DataColumn("Account", Type.GetType("System.Int16")))
            .Columns.Add(New DataColumn("WHID", Type.GetType("System.String")))
        End With
        Return dt
    End Function
    '--------------------------------------------------------------
    Public Function FindLotID() As Integer
        Try
            Dim cSQL As String = "SELECT MAX(LotID) AS MaxID FROM Lot "
            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As Integer
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj Is DBNull.Value Then
                result = 0
            Else
                result = CInt(obj)
            End If
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Sub InsertLot(ByVal LotID As Integer, ByVal ProductID As String, ByVal SupplierCertificate As String, ByVal PurchaseID As Integer, ByVal DateOrder As String, _
                          ByVal Quantity As Double, ByVal Unit As String, ByVal VesselName As String, ByVal DateInStock As String, ByVal UnitCost As Double, ByVal AmountInStock As Double, _
                          ByVal SupplierID As String, ByVal LotSupplier As String, ByVal LotShipment As String, ByVal MUnit As String, ByVal Per As String, ByVal Multiplier As String, _
                          ByVal Account As Integer, ByVal UnitCostBaht As Double, ByVal H_Quality1 As String, ByVal H_Quality2 As String, ByVal H_Quality3 As String, _
                          ByVal H_Quality4 As String, ByVal H_Quality5 As String, ByVal H_Quality6 As String, ByVal H_Quality7 As String, ByVal H_Quality8 As String, _
                          ByVal H_Quality9 As String, ByVal H_QualityA As String, ByVal Note1 As String)
        Try
            Dim cSQL As String = "Insert into Lot (LotID, ProductID, SupplierCertificate, PurchaseID, DateOrder, Quantity, Unit, VesselName, DateInStock, UnitCost, AmountInStock, SupplierID, LotSupplier, LotShipment, MUnit, Per, Multiplier, Account, UnitCostBaht, " & _
                                 "H_Quality1, H_Quality2, H_Quality3, H_Quality4, H_Quality5, H_Quality6, H_Quality7, H_Quality8, H_Quality9, H_QualityA, Note1 )" & _
                                 "VALUES(@LotID, @ProductID, @SupplierCertificate, @PurchaseID, @DateOrder, @Quantity, @Unit, @VesselName, @DateInStock, @UnitCost, @AmountInStock, @SupplierID, @LotSupplier, @LotShipment, @MUnit, @Per, @Multiplier, @Account, @UnitCostBaht, " & _
                                 "@H_Quality1, @H_Quality2, @H_Quality3, @H_Quality4, @H_Quality5, @H_Quality6, @H_Quality7, @H_Quality8, @H_Quality9, @H_QualityA,@Note1 )"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@LotID", LotID)
            cmd.Parameters.AddWithValue("@ProductID", ProductID)
            cmd.Parameters.AddWithValue("@SupplierCertificate", SupplierCertificate)
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@DateOrder", IIf(DateOrder <> "", DateOrder, DBNull.Value))
            cmd.Parameters.AddWithValue("@Quantity", Quantity)
            cmd.Parameters.AddWithValue("@Unit", Unit)
            cmd.Parameters.AddWithValue("@VesselName", VesselName)
            cmd.Parameters.AddWithValue("@DateInStock", DateInStock)
            cmd.Parameters.AddWithValue("@UnitCost", UnitCost)
            cmd.Parameters.AddWithValue("@AmountInStock", AmountInStock)
            cmd.Parameters.AddWithValue("@SupplierID", SupplierID)
            cmd.Parameters.AddWithValue("@LotSupplier", LotSupplier)
            cmd.Parameters.AddWithValue("@LotShipment", LotShipment)
            cmd.Parameters.AddWithValue("@MUnit", MUnit)
            cmd.Parameters.AddWithValue("@Per", Per)
            cmd.Parameters.AddWithValue("@Multiplier", Multiplier)
            cmd.Parameters.AddWithValue("@Account", Account)
            cmd.Parameters.AddWithValue("@UnitCostBaht", UnitCostBaht)
            cmd.Parameters.AddWithValue("@H_Quality1", H_Quality1)
            cmd.Parameters.AddWithValue("@H_Quality2", H_Quality2)
            cmd.Parameters.AddWithValue("@H_Quality3", H_Quality3)
            cmd.Parameters.AddWithValue("@H_Quality4", H_Quality4)
            cmd.Parameters.AddWithValue("@H_Quality5", H_Quality5)
            cmd.Parameters.AddWithValue("@H_Quality6", H_Quality6)
            cmd.Parameters.AddWithValue("@H_Quality7", H_Quality7)
            cmd.Parameters.AddWithValue("@H_Quality8", H_Quality8)
            cmd.Parameters.AddWithValue("@H_Quality9", H_Quality9)
            cmd.Parameters.AddWithValue("@H_QualityA", H_QualityA)
            cmd.Parameters.AddWithValue("@Note1", Note1)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub InsertLotWareHouse(ByVal LotId As Integer, ByVal WHID As String, ByVal Quantity As Double)
        Try
            Dim cSQL As String = "Insert into LotWarehouse(LotID,WHID,Quantity)VALUES(@LotID,@WHID,@Quantity)"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@LotID", LotId)
            cmd.Parameters.AddWithValue("@WHID", WHID)
            cmd.Parameters.AddWithValue("@Quantity", Quantity)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    '-- Modify By Pook : 2014-02-17 ------------------------------
    Public Sub InsertLotLocation(ByVal LotId As Integer, ByVal WHID As String, ByVal LocationID As String, ByVal Quantity As Double)
        Try
            Dim cSQL As String = "Insert into LotLocation(LotID,WHID,LocationID,Quantity)VALUES(@LotID,@WHID,@LocationID,@Quantity)"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@LotID", LotId)
            cmd.Parameters.AddWithValue("@WHID", WHID)
            cmd.Parameters.AddWithValue("@LocationID", LocationID)
            cmd.Parameters.AddWithValue("@Quantity", Quantity)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub UpdateLot(ByVal LotID As Integer, ByVal Quantity As Double, ByVal increaseORdecrease As String)
        Try
            Dim cSQL As String = "UPDATE Lot SET "
            cSQL &= "   Quantity = round( Quantity " & increaseORdecrease & "  " & Quantity & " , 4)"
            cSQL &= " , AmountInStock = round( AmountInStock " & increaseORdecrease & "  " & Quantity & " , 4)"
            cSQL &= "  WHERE LotID = " & LotID
            cSQL &= "  "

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
    Public Sub UpdateLotAmountInStock(ByVal LotID As Integer, ByVal Quantity As Double, ByVal increaseORdecrease As String)
        Try
            Dim cSQL As String = "UPDATE Lot SET "
            cSQL &= "  AmountInStock = round( AmountInStock " & increaseORdecrease & "  " & Quantity & " , 4)"
            cSQL &= "  WHERE LotID = " & LotID
            cSQL &= "  "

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
    Public Sub UpdateLotWareHouse(ByVal LotId As Integer, ByVal WHID As String, ByVal Quantity As Double, ByVal increaseORdecrease As String)
        Try
            Dim cSQL As String = "UPDATE LotWarehouse SET Quantity = round( Quantity " & increaseORdecrease & "  " & Quantity & " , 4) WHERE LotID = " & LotId & " AND WHID = '" & WHID & "'"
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
    Public Sub UpdateLotLocation(ByVal LotId As Integer, ByVal WHID As String, ByVal LocationID As String, ByVal Quantity As Double, ByVal increaseORdecrease As String)
        Try
            Dim cSQL As String = "UPDATE LotLocation SET Quantity = round( Quantity " & increaseORdecrease & "  " & Quantity & " , 4) WHERE LotID = " & LotId & " AND WHID = '" & WHID & "' AND LocationID = '" & LocationID & "'"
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
    Public Sub UpdateLotShipment(ByVal LotID As Integer, ByVal LotShipment As String)
        Try
            Dim cSQL As String = "UPDATE Lot SET LotShipment = '" & LotShipment & "' WHERE LotID = " & LotID & " ;" & vbCrLf
            cSQL &= " UPDATE StockCards SET LotShipment = '" & LotShipment & "' WHERE LotID = " & LotID & " ;"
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
    Public Sub DeleteLotByID(ByVal LotID As Integer)
        Try
            Dim cSQL As String = "DELETE FROM Lot WHERE  LotID = " & LotID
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
    Public Sub DeleteStockCard(ByVal LotID As Integer, ByVal Cluster As String, ByVal DocDate As String, ByVal WHID As String, Optional ByVal DocID As String = "")
        Try
            Dim cSQL As String = "DELETE FROM StockCards WHERE  LotID = " & LotID & " AND WHID = '" & WHID & "' "
            If Cluster <> "" Then
                cSQL &= " AND Cluster = '" & Cluster & "' "
            End If
            If DocDate <> "" Then
                cSQL &= " AND DocDate = '" & DocDate & "' "
            End If
            If DocID <> "" Then
                cSQL &= " AND DocID = " & DocID & " "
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

    Public Sub DeleteLotWareHouse(ByVal LotID As Integer, ByVal WHID As String)
        Try
            Dim cSQL As String = "DELETE FROM LotWarehouse WHERE LotID = " & LotID & " AND WHID = '" & WHID & "'"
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
    Public Sub DeleteLotLocation(ByVal LotID As Integer, ByVal WHID As String, ByVal LocationID As String)
        Try
            Dim cSQL As String = "DELETE FROM LotLocation WHERE LotID = " & LotID & " AND WHID = '" & WHID & "' AND LocationID = '" & LocationID & "'"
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
    '---------------------------------

    Public Sub InsertStockCard(ByVal ProductID As String, ByVal ProductName As String, ByVal DocDate As String, ByVal cluster As String, ByVal DocID As String, ByVal DocNo As String, _
                              ByVal RefID As String, ByVal RefName As String, ByVal LotShipment As String, ByVal LotID As Integer, ByVal Quantity As Double, ByVal Unit As String, _
                              ByVal Price As Double, ByVal Currency As String, ByVal UnitCostBaht As Double, ByVal SupplierID As String, ByVal SupplierName As String, _
                              ByVal CostingComplete As Integer, ByVal Account As Integer, ByVal WHID As String)
        Try
            Dim cSQL As String = "Insert into StockCards (ProductID, ProductName, DocDate, cluster, DocID, DocNo, RefID, RefName, LotShipment, LotID, Quantity, Unit, Price, Currency, UnitCostBaht, SupplierID, SupplierName, CostingComplete, Account, WHID) " & _
                                 "Values(@ProductID, @ProductName, @DocDate, @cluster, @DocID, @DocNo, @RefID, @RefName, @LotShipment, @LotID, @Quantity, @Unit, @Price, @Currency, @UnitCostBaht, @SupplierID, @SupplierName, @CostingComplete, @Account, @WHID) "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@ProductID", ProductID)
            cmd.Parameters.AddWithValue("@ProductName", ProductName)
            cmd.Parameters.AddWithValue("@DocDate", DocDate)
            cmd.Parameters.AddWithValue("@cluster", cluster)
            cmd.Parameters.AddWithValue("@DocID", DocID)
            cmd.Parameters.AddWithValue("@DocNo", DocNo)
            cmd.Parameters.AddWithValue("@RefID", RefID)
            cmd.Parameters.AddWithValue("@RefName", RefName)
            cmd.Parameters.AddWithValue("@LotShipment", LotShipment)
            cmd.Parameters.AddWithValue("@LotID", LotID)
            cmd.Parameters.AddWithValue("@Quantity", Quantity)
            cmd.Parameters.AddWithValue("@Unit", Unit)
            cmd.Parameters.AddWithValue("@Price", Price)
            cmd.Parameters.AddWithValue("@Currency", Currency)
            cmd.Parameters.AddWithValue("@UnitCostBaht", UnitCostBaht)
            cmd.Parameters.AddWithValue("@SupplierID", SupplierID)
            cmd.Parameters.AddWithValue("@SupplierName", SupplierName)
            cmd.Parameters.AddWithValue("@CostingComplete", CostingComplete)
            cmd.Parameters.AddWithValue("@Account", Account)
            cmd.Parameters.AddWithValue("@WHID", WHID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DeleteLot(ByVal PurchaseID As Integer)
        Try
            Dim cSQL As String = "DELETE FROM Lot WHERE LotID IN ( SELECT LotID FROM StockCards WHERE Cluster='2P' AND DocID = @DocID )"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@DocID", PurchaseID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Function ValidationRollback(ByVal PurchaseID As Integer) As Integer
        Try
            Dim cSQL As String = "SELECT COUNT(*) Usage from StockCards where cluster <> '2P' AND LotID IN (SELECT LotID  FROM StockCards WHERE DocID = " & PurchaseID & ") "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            Dim result As Integer
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj Is DBNull.Value Then
                result = 0
            Else
                result = CInt(obj)
            End If
            Return result
        Catch ex As Exception
            Throw ex
        End Try

    End Function


    Public Sub DeleteLotWareHouse(ByVal PurchaseID As Integer)
        Try
            Dim cSQL As String = "DELETE FROM LotWarehouse WHERE LotID IN ( SELECT LotID FROM StockCards WHERE Cluster='2P' AND DocID = @DocID )"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@DocID", PurchaseID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DeleteStockCard(ByVal purchaseID As Integer)
        Try
            Dim cSQL As String = "DELETE FROM StockCards WHERE Cluster='2P' AND DocID = @DocID "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@DocID", purchaseID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Function CheckRollback(ByVal PurchaseID) As Integer
        Try
            Dim cSQL As String = "SELECT Count(*) UseCount FROM StockCards WHERE Cluster <> '2P' AND LotID IN (SELECT LotID FROM StockCards WHERE Cluster='2P' AND DocNo='" & PurchaseID & "')"
            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As Integer
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj Is DBNull.Value Then
                result = 0
            Else
                result = CInt(obj)
            End If
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function GetLot(ByVal LotID As String) As DataTable
        Try
            Dim cSQL As String = "SELECT * FROM Lot "
            cSQL &= " WHERE  LotID IN ( " & LotID & " ) "
            Dim ds As New DataSet
            Dim adpter As New SqlDataAdapter(cSQL, conn)
            adpter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetLotIDIsUpdated(PurchaseID As Integer, RevisionID As Integer) As DataTable
        Try
            Dim cSQL As String = "SELECT DISTINCT RD.LotID
                                  FROM PurchaseReceive AS R INNER JOIN
                                       PurchaseReceiveDetail AS RD ON R.ReceiveID = RD.ReceiveID
                                 WHERE R.UpdateStock = 1 AND RD.LotID > 0 AND R.RevisionID = " & RevisionID & " AND R.PurchaseID = " & PurchaseID
            Dim ds As New DataSet
            Dim adpter As New SqlDataAdapter(cSQL, conn)
            adpter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetLotBy_WHID_ProductID(ByVal ProductID As String, ByVal WHID As String) As DataTable
        Try
            Dim cSQL As String = "SELECT L.LotID, L.ProductID, L.LotShipment, L.LotSupplier, L.DateInStock, L.SupplierID, L.Unit, L.Status, L.PackID,"
            cSQL &= " P.ProductName, S.SupplierName, W.Quantity AS AmountInStock "
            'cSQL = cSQL & " (SELECT SUM(Quantity) AS SumQty FROM ProductAllocate WHERE NOT (Cluster = 'TF' AND DocID = " & nTFID & ") AND LotID = L.LotID AND WHID = '" & WHID & "') AS Allocate"
            cSQL &= " FROM Lot AS L"
            cSQL &= " LEFT OUTER JOIN LotWarehouse AS W ON L.LotID = W.LotID "
            cSQL &= " LEFT OUTER JOIN Products AS P ON L.ProductID = P.ProductID "
            cSQL &= " LEFT OUTER JOIN Supplier AS S ON L.SupplierID = S.SupplierID "
            cSQL &= " WHERE W.Quantity > 0 AND W.WHID='" & WHID & "'"
            cSQL &= " AND L.ProductID = '" & ProductID & "' "
            cSQL &= " ORDER BY L.DateInStock"

            Dim ds As New DataSet
            Dim adpter As New SqlDataAdapter(cSQL, conn)
            adpter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetLotByReceiveID(ByVal ReceiveID As Integer) As DataTable
        Try
            Dim cSQL As String = "SELECT  Lot.*  FROM Lot "
            cSQL &= " WHERE  LotID IN ( SELECT LotID  FROM PurchaseReceiveDetail WHERE ReceiveID = " & ReceiveID & " ) "
            Dim ds As New DataSet
            Dim adpter As New SqlDataAdapter(cSQL, conn)
            adpter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetStockCardsByReceiveID(ByVal ReceiveID As Integer) As DataTable
        Try
            Dim cSQL As String = "SELECT  LotID,DocDate,WHID, sum( Quantity) AS Quantity   FROM StockCards "
            cSQL &= " WHERE Cluster='2P' AND LotID IN ( SELECT LotID  FROM PurchaseReceiveDetail WHERE ReceiveID = " & ReceiveID & " ) "
            cSQL &= " GROUP BY LotID,WHID,DocDate  "

            Dim ds As New DataSet
            Dim adpter As New SqlDataAdapter(cSQL, conn)
            adpter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetLotWarehouseByReceiveID(ByVal ReceiveID As Integer) As DataTable
        Try
            Dim cSQL As String = "SELECT  *  FROM LotWarehouse "
            cSQL &= " WHERE  LotID IN ( SELECT LotID  FROM PurchaseReceiveDetail WHERE ReceiveID = " & ReceiveID & " ) "
            Dim ds As New DataSet
            Dim adpter As New SqlDataAdapter(cSQL, conn)
            adpter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetLotWarehouseByLotID(ByVal LotID As String) As DataTable
        Try
            Dim cSQL As String = "SELECT  *  FROM LotWarehouse "
            cSQL &= " WHERE  LotID IN (" & LotID & ") "
            Dim ds As New DataSet
            Dim adpter As New SqlDataAdapter(cSQL, conn)
            adpter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetLotAndWHByLotID(ByVal LotID As String) As DataTable
        Try
            Dim cSQL As String = " SELECT  LotWarehouse.* "
            '--------------------เอาข้อมูล ของ Lot มาใช้ด้วย ----------------------------------------
            cSQL &= "              ,Lot.ProductID , Lot.PurchaseID , Lot.DateOrder  , Lot.Quantity AS LotQuantity , Lot.Unit, Lot.DateInStock, Lot.UnitCost, Lot.UnitCostBaht, Lot.AmountInStock "
            cSQL &= "              ,Lot.SupplierID, Lot.LotSupplier, Lot.LotShipment, Lot.MUnit                   , Lot.Per , Lot.Multiplier , Lot.Account , Lot.MFGDate "
            '--------------------------------------------------------------------------------
            cSQL &= "              ,isnull(Supplier.SupplierName,'') AS SupplierName  "
            cSQL &= "              FROM LotWarehouse INNER JOIN Lot "
            cSQL &= "                ON LotWarehouse.LotID = Lot.LotID "
            cSQL &= "                   LEFT JOIN Supplier "
            cSQL &= "                ON Lot.SupplierID = Supplier.SupplierID "
            cSQL &= " WHERE  LotWarehouse.LotID IN (" & LotID & ") "
            Dim ds As New DataSet
            Dim adpter As New SqlDataAdapter(cSQL, conn)
            adpter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetLotLocation(ByVal LotID As String, ByVal WHID As String, ByVal LocationID As String) As DataTable
        Try
            Dim cSQL As String = "SELECT  *  FROM LotLocation "
            cSQL &= " WHERE  LotID  IN  (" & LotID & ")"
            If WHID <> "" Then
                cSQL &= "    AND WHID = '" & WHID & "'"
            End If
            If LocationID <> "" Then
                cSQL &= "    AND LocationID = '" & LocationID & "'"
            End If
            Dim ds As New DataSet
            Dim adpter As New SqlDataAdapter(cSQL, conn)
            adpter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetLotLocationBySameProduct(ByVal LotID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim adpter As SqlDataAdapter
            Dim dt As New DataTable
            Dim cSQL As String = "  "
            'ถ้า Lot ไม่มีที่เก็บ ก็ไปดูว่ามี ProductID นี้ แต่ LotID อื่น เก็บอยู่ที่ Shelf ใหน
            cSQL = " SELECT LotLocation.*,Lot.ProductID FROM Lot INNER JOIN  LotLocation"
            cSQL &= " ON Lot.LotID = LotLocation.LotID "
            cSQL &= " WHERE Lot.ProductID  IN ("
            cSQL &= "                       SELECT ProductID FROM Lot WHERE LotID IN (" & LotID & ")"
            cSQL &= "                      )  "
             
            adpter = New SqlDataAdapter(cSQL, conn)
            adpter.Fill(ds)
            dt = ds.Tables(0)
            Return dt
        Catch ex As Exception
            Throw ex
        End Try
    End Function

#End Region

#Region "Report Assessment"
    Public Function GetReportAssessment(ByVal month As Integer, ByVal year As Integer, ByVal days As Integer, ByVal userName As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT PRNO,PurchaseID,RevisionID,SupplierID,SupplierName,RequestDate,AcknowledgeDate,ApprovedDate " & _
                                    ",DateOrder,DateArrive,isnull(datediff(DAY,RequestDate,AcknowledgeDate),0) AcknowledgeDay " & _
                                    ",isnull(datediff(DAY,AcknowledgeDate,ApprovedDate),0) ApproveDay ,CauseID" & _
                                    ",datediff(DAY,ApprovedDate,DateOrder) OpenPO,datediff(DAY,DateOrder,isnull(DateArrive,getdate())) Production " & _
                                    ",isnull(datediff(DAY,RequestDate,isnull(DateArrive,getdate())),0) TotalFromPR " & _
                                    ",CASE  WHEN isnull(datediff(DAY,DateOrder,isnull(DateArrive,getdate())),0) > 7 THEN " & _
                                    "isnull(datediff(DAY,DateOrder,isnull(DateArrive,getdate())),0) - 7 ELSE 0 END Assessment ,PurchaseOfficer,SpecialSpec,EstimateArr1 " & _
                                    "FROM( SELECT DISTINCT PR.RequestDate,AcknowledgeDate,ApprovedDate,PR.PRNO,P.PurchaseID,P.RevisionID,P.DateOrder " & _
                                    " ,P.SupplierID,S.SupplierName,P.PurchaseOfficer,CASE	 WHEN P.EstimateDep4 IS NOT NULL THEN P.EstimateDep4 " & _
                                    "ELSE CASE WHEN P.EstimateDep3 IS NOT NULL THEN P.EstimateDep3 ELSE CASE WHEN P.EstimateDep2 IS NOT NULL THEN " & _
                                    "P.EstimateDep2 ELSE CASE WHEN P.EstimateDep1 IS NOT NULL THEN P.EstimateDep1 ELSE NULL END END END END ETD " & _
                                    ",EstimateDep4,EstimateDep3,EstimateDep2,EstimateDep1,EstimateArr4,EstimateArr3,EstimateArr2,EstimateArr1 " & _
                                    ",CASE WHEN P.EstimateArr4 IS NOT NULL THEN P.EstimateArr4 ELSE CASE WHEN P.EstimateArr3 IS NOT NULL THEN " & _
                                    "P.EstimateArr3 ELSE CASE WHEN P.EstimateArr2 IS NOT NULL THEN P.EstimateArr2 ELSE CASE WHEN P.EstimateArr1 IS NOT NULL THEN " & _
                                    "P.EstimateArr1 ELSE	 NULL END END END END ETA ,P.DateArrive,SpecialSpec,CauseID  FROM PurchaseRequest PR INNER JOIN PurchaseRequestDetail PRD " & _
                                    "ON PR.PRNO = PRD.PRNO LEFT JOIN DetailedPurchasing DP ON PRD.PurchaseID = DP.PurchaseID INNER JOIN Purchasing P " & _
                                    "ON P.PurchaseID = DP.PurchaseID AND DP.RevisionID = P.RevisionID LEFT JOIN Supplier S ON P.SupplierID = S.SupplierID " & _
                                    "WHERE PR.Status <> 3  AND P.CancelPO = 0  AND PRD.isCancel = 0) TEMP " & _
                                    "WHERE(datepart (mm,RequestDate) = " & month & ") AND (datepart (yy,RequestDate) = " & year & ")" & _
                                    " AND isnull(datediff(DAY,DateOrder,isnull(DateArrive,getdate())),0) > " & days & _
                                    " AND PurchaseOfficer = '" & userName & "' AND SpecialSpec = 0 " & _
                                    " ORDER BY PRNO DESC"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetReportAssessment(ByVal month As Integer, ByVal year As Integer, ByVal condition As String)
        Try
            Dim ds As New DataSet
            'Dim cSQL As String = "SELECT DISTINCT PR.PRNO,PR.RequestDate,AcknowledgeBy,AcknowledgeDate " & _
            '                     ",datediff(day,RequestDate,isnull(AcknowledgeDate,getdate())) - dbo.CountSunday(RequestDate,isnull(AcknowledgeDate,getdate())) AS TimingAck " & _
            '                     ",PR.ApprovedDate,PR.ApprovedBy,PR.RequestBy,PR.Purpose  " & _
            '                     ",datediff(day,RequestDate,isnull(PR.ApprovedDate,getdate())) - dbo.CountSunday(RequestDate,isnull(PR.ApprovedDate,getdate())) AS ClearSpec " & _
            '                     ",DP.ProductID,P.KPIDays,PRD.SpecialSpec,PO.PurchaseID,PO.SupplierID,S.SupplierName,PO.EstimateDep1 ETD,PO.DateArrive,PO.DateOrder  " & _
            '                     ",datediff(day,RequestDate,isnull(DateArrive,getdate())) - dbo.CountSunday(RequestDate,isnull(DateArrive,getdate())) AS TotalDateReceive,PR.CauseID,PCL.CauseName " & _
            '                     "FROM PurchaseRequest PR INNER JOIN PurchaseRequestDetail PRD ON PR.PRNO = PRD.PRNO " & _
            '                     "LEFT JOIN DetailedPurchasing DP ON PRD.PurchaseID = DP.PurchaseID AND PRD.PurchaseItem = DP.[No] " & _
            '                     "LEFT JOIN Purchasing PO ON PO.PurchaseID = DP.PurchaseID LEFT JOIN Supplier S ON PO.SupplierID = S.SupplierID " & _
            '                     "LEFT JOIN Products P ON DP.ProductID = P.ProductID OR PRD.ProductID = P.ProductID " & _
            '                     "LEFT JOIN PurchasingCauseLate PCL ON PR.CauseID = PCL.CauseID " & _
            '                     "WHERE year(RequestDate) = " & year & " AND month(RequestDate) = " & month & condition & _
            '                     " AND PRD.isCancel = 0 AND PR.Status <> 3 " & _
            '                     " ORDER BY RequestDate, PRNO ASC "

            Dim cSQL As String = "SELECT DISTINCT PR.PRNO,PR.RequestDate,AcknowledgeBy,AcknowledgeDate " & _
                                 ",datediff(day,RequestDate,isnull(AcknowledgeDate,getdate())) - dbo.CountSunday(RequestDate,isnull(AcknowledgeDate,getdate())) AS TimingAck " & _
                                 ",PR.ApprovedDate,PR.ApprovedBy,PR.RequestBy,PR.Purpose  " & _
                                 ",datediff(day,RequestDate,isnull(PR.ApprovedDate,getdate())) - dbo.CountSunday(RequestDate,isnull(PR.ApprovedDate,getdate())) AS ClearSpec " & _
                                 ",DP.ProductID,P.KPIDays,PRD.SpecialSpec,PO.PurchaseID,PO.SupplierID,S.SupplierName,PO.EstimateDep1 ETD,PO.DateArrive,PO.DateOrder,Isnull(PO.DateArrive,getdate()) DateArrive1  " & _
                                 ",datediff(day,RequestDate,isnull(DateArrive,getdate())) - dbo.CountSunday(RequestDate,isnull(DateArrive,getdate())) AS TotalDateReceive,PR.CauseID,PCL.CauseName " & _
                                 "FROM PurchaseRequest PR INNER JOIN PurchaseRequestDetail PRD ON PR.PRNO = PRD.PRNO " & _
                                 "LEFT JOIN (SELECT DetailedPurchasing.* FROM  DetailedPurchasing INNER JOIN ( " & _
                                 "SELECT PurchaseID MPurchaseID,MAX(RevisionID)MRevision FROM Purchasing GROUP BY PurchaseID " & _
                                 ") TPO ON PurchaseID = TPO.MPurchaseID AND RevisionID = MRevision " & _
                                 ") DP ON PRD.PurchaseID = DP.PurchaseID AND PRD.PurchaseItem = DP.[No] " & _
                                 "LEFT JOIN (SELECT Purchasing.* FROM Purchasing INNER JOIN ( " & _
                                 "SELECT PurchaseID MPurchaseID,MAX(RevisionID)MRevision FROM Purchasing GROUP BY PurchaseID " & _
                                 ") TPO ON Purchasing.PurchaseID = TPO.MPurchaseID AND RevisionID = MRevision) PO ON PO.PurchaseID = DP.PurchaseID " & _
                                 "LEFT JOIN Supplier S ON PO.SupplierID = S.SupplierID " & _
                                 "LEFT JOIN Products P ON DP.ProductID = P.ProductID OR PRD.ProductID = P.ProductID " & _
                                 "LEFT JOIN PurchasingCauseLate PCL ON PR.CauseID = PCL.CauseID " & _
                                 "WHERE year(RequestDate) = " & year & " AND month(RequestDate) = " & month & condition & _
                                 " AND PRD.isCancel = 0 AND PR.Status NOT IN (2,3) " & _
                                 " ORDER BY RequestDate, PRNO ASC "

            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetReportAssessment(ByVal year As Integer)
        Try
            Dim ds As New DataSet
            'Dim cSQL As String = "SELECT DISTINCT RequestDate PRDate,PR.PRNO,AcknowledgeBy,PRD.PurchaseID,PO.DateOrder,PO.RevisionID,PO.EstimateDep1 DateOfDelivery,PO.DateArrive " & _
            '",datediff(DAY,RequestDate,isnull(DateArrive,getdate())) - dbo.CountSunday(RequestDate,isnull(DateArrive,getdate())) TotalPR " & _
            '",datediff(DAY,RequestDate,isnull(DateOrder,getdate()))- dbo.CountSunday(RequestDate,DateOrder) ClearSpec " & _
            '",PCL.CauseCode ,PCL.CauseName Note,KPIDays,PO.SupplierID,SupplierName " & _
            '",datediff(DAY,PO.EstimateDep1,isnull(DateArrive,getdate())) - dbo.CountSunday(PO.EstimateDep1,DateArrive) Confirm,Month(RequestDate) [Month],PR.Status,SpecialSpec ,Month(EstimateDep1) Delivery " & _
            '"FROM PurchaseRequest PR INNER JOIN PurchaseRequestDetail PRD ON PR.PRNO = PRD.PRNO " & _
            '"LEFT JOIN DetailedPurchasing DP ON PRD.PurchaseID = DP.PurchaseID AND PRD.PurchaseItem = DP.[No] " & _
            '"LEFT JOIN Purchasing PO ON DP.PurchaseID = PO.PurchaseID LEFT JOIN PurchasingCauseLate PCL  " & _
            '"ON PRD.CauseID = PCL.CauseID LEFT JOIN Products P ON DP.ProductID = P.ProductID OR PRD.ProductID = P.ProductID  " & _
            '"LEFT JOIN Supplier S ON PO.SupplierID = S.SupplierID " & _
            '"WHERE year(RequestDate) = " & year & _
            '" ORDER BY PR.RequestDate "
            Dim cSQL As String = "SELECT DISTINCT PR.PRNO, PR.RequestDate PRDate, AcknowledgeBy, AcknowledgeDate, month(RequestDate) [Month] " & _
                                ", P.KPIDays, PRD.SpecialSpec, PR.Status, SpecialSpec, isnull(datediff(DAY, PO.EstimateDep1, isnull(DateArrive, getdate())) - dbo.CountSunday(PO.EstimateDep1, DateArrive),0) Confirm " & _
                                ", max(datediff(DAY, RequestDate, isnull(DateArrive, getdate())) - dbo.CountSunday(RequestDate, DateArrive)) AS TotalPR,  max(isnull(month(EstimateDep1),0)) Delivery " & _
                               "FROM PurchaseRequest PR INNER JOIN PurchaseRequestDetail PRD ON PR.PRNO = PRD.PRNO " & _
                               "LEFT JOIN (SELECT DetailedPurchasing.* FROM  DetailedPurchasing INNER JOIN ( " & _
                               "SELECT PurchaseID MPurchaseID,MAX(RevisionID)MRevision FROM Purchasing GROUP BY PurchaseID " & _
                               ") TPO ON PurchaseID = TPO.MPurchaseID AND RevisionID = MRevision " & _
                               ") DP ON PRD.PurchaseID = DP.PurchaseID AND PRD.PurchaseItem = DP.[No] " & _
                               "LEFT JOIN (SELECT Purchasing.* FROM Purchasing INNER JOIN ( " & _
                               "SELECT PurchaseID MPurchaseID,MAX(RevisionID)MRevision FROM Purchasing GROUP BY PurchaseID " & _
                               ") TPO ON Purchasing.PurchaseID = TPO.MPurchaseID AND RevisionID = MRevision) PO ON PO.PurchaseID = DP.PurchaseID " & _
                               "LEFT JOIN Supplier S ON PO.SupplierID = S.SupplierID " & _
                               "LEFT JOIN Products P ON DP.ProductID = P.ProductID OR PRD.ProductID = P.ProductID " & _
                               "LEFT JOIN PurchasingCauseLate PCL ON PR.CauseID = PCL.CauseID " & _
                               "WHERE year(RequestDate) = " & year & _
                               "  AND PRD.isCancel = 0 AND PR.Status NOT IN (2,3)  " & _
                               " GROUP by PR.PRNO, PR.RequestDate, AcknowledgeBy, AcknowledgeDate, P.KPIDays, PRD.SpecialSpec, PR.Status, SpecialSpec, PR.Status " & _
                               ", SpecialSpec, isnull(datediff(DAY, PO.EstimateDep1, isnull(DateArrive, getdate())) - dbo.CountSunday(PO.EstimateDep1, DateArrive), 0) " & _
                               " ORDER BY RequestDate, PRNO ASC "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetReportAssessmentByDate(ByVal dDate As Date)
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT DISTINCT PR.PRNO, PR.RequestDate PRDate, AcknowledgeBy, AcknowledgeDate, month(RequestDate) [Month] " &
                                ", P.KPIDays, PRD.SpecialSpec, PR.Status, SpecialSpec, isnull(datediff(DAY, PO.EstimateDep1, isnull(DateArrive, getdate())) - dbo.CountSunday(PO.EstimateDep1, DateArrive),0) Confirm " &
                                ", max(datediff(DAY, RequestDate, isnull(DateArrive, getdate())) - dbo.CountSunday(RequestDate, DateArrive)) AS TotalPR,  max(isnull(month(EstimateDep1),0)) Delivery,PO.UpdateStock " &
                               "FROM PurchaseRequest PR INNER JOIN PurchaseRequestDetail PRD ON PR.PRNO = PRD.PRNO " &
                               "LEFT JOIN (SELECT DetailedPurchasing.* FROM  DetailedPurchasing INNER JOIN ( " &
                               "SELECT PurchaseID MPurchaseID,MAX(RevisionID)MRevision FROM Purchasing GROUP BY PurchaseID " &
                               ") TPO ON PurchaseID = TPO.MPurchaseID AND RevisionID = MRevision " &
                               ") DP ON PRD.PurchaseID = DP.PurchaseID AND PRD.PurchaseItem = DP.[No] " &
                               "LEFT JOIN (SELECT Purchasing.* FROM Purchasing INNER JOIN ( " &
                               "SELECT PurchaseID MPurchaseID,MAX(RevisionID)MRevision FROM Purchasing GROUP BY PurchaseID " &
                               ") TPO ON Purchasing.PurchaseID = TPO.MPurchaseID AND RevisionID = MRevision) PO ON PO.PurchaseID = DP.PurchaseID " &
                               "LEFT JOIN Supplier S ON PO.SupplierID = S.SupplierID " &
                               "LEFT JOIN Products P ON DP.ProductID = P.ProductID OR PRD.ProductID = P.ProductID " &
                               "LEFT JOIN PurchasingCauseLate PCL ON PR.CauseID = PCL.CauseID " &
                               "WHERE year(RequestDate) = " & dDate.Year &
                               "  AND PRD.isCancel = 0 AND PR.Status NOT IN (2)  " &
                               " GROUP by PR.PRNO, PR.RequestDate, AcknowledgeBy, AcknowledgeDate, P.KPIDays, PRD.SpecialSpec, PR.Status, SpecialSpec, PR.Status " &
                               ", SpecialSpec, isnull(datediff(DAY, PO.EstimateDep1, isnull(DateArrive, getdate())) - dbo.CountSunday(PO.EstimateDep1, DateArrive), 0), PO.UpdateStock " &
                               " ORDER BY RequestDate, PRNO ASC "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetKPIPRNo(ByVal Month As String, ByVal year As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT DISTINCT PR.PRNO, PR.RequestDate PRDate,RequestBy, AcknowledgeBy, AcknowledgeDate, month(RequestDate) [Month] " &
                                ", P.KPIDays, PRD.SpecialSpec, PR.Status, SpecialSpec, isnull(datediff(DAY, PO.EstimateDep1, isnull(DateArrive, getdate())) - dbo.CountSunday(PO.EstimateDep1, DateArrive),0) Confirm " &
                                ", max(datediff(DAY, RequestDate, isnull(DateArrive, getdate())) - dbo.CountSunday(RequestDate, DateArrive)) AS TotalPR,  max(isnull(month(EstimateDep1),0)) Delivery,PO.UpdateStock " &
                               "FROM PurchaseRequest PR INNER JOIN PurchaseRequestDetail PRD ON PR.PRNO = PRD.PRNO " &
                               "LEFT JOIN (SELECT DetailedPurchasing.* FROM  DetailedPurchasing INNER JOIN ( " &
                               "SELECT PurchaseID MPurchaseID,MAX(RevisionID)MRevision FROM Purchasing GROUP BY PurchaseID " &
                               ") TPO ON PurchaseID = TPO.MPurchaseID AND RevisionID = MRevision " &
                               ") DP ON PRD.PurchaseID = DP.PurchaseID AND PRD.PurchaseItem = DP.[No] " &
                               "LEFT JOIN (SELECT Purchasing.* FROM Purchasing INNER JOIN ( " &
                               "SELECT PurchaseID MPurchaseID,MAX(RevisionID)MRevision FROM Purchasing GROUP BY PurchaseID " &
                               ") TPO ON Purchasing.PurchaseID = TPO.MPurchaseID AND RevisionID = MRevision) PO ON PO.PurchaseID = DP.PurchaseID " &
                               "LEFT JOIN Supplier S ON PO.SupplierID = S.SupplierID " &
                               "LEFT JOIN Products P ON DP.ProductID = P.ProductID OR PRD.ProductID = P.ProductID " &
                               "LEFT JOIN PurchasingCauseLate PCL ON PR.CauseID = PCL.CauseID " &
                               "WHERE year(RequestDate) = " & year & " AND Month(RequestDate) = " & Month &
                               " AND PRD.isCancel = 0 AND PR.Status NOT IN (2) " &
                               " GROUP by PR.PRNO, PR.RequestDate,RequestBy, AcknowledgeBy, AcknowledgeDate, P.KPIDays, PRD.SpecialSpec, PR.Status, SpecialSpec, PR.Status " &
                               ", SpecialSpec, isnull(datediff(DAY, PO.EstimateDep1, isnull(DateArrive, getdate())) - dbo.CountSunday(PO.EstimateDep1, DateArrive), 0), PO.UpdateStock " &
                               " ORDER BY RequestDate, PRNO ASC "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

#End Region

#Region "Cause Late"
    Public Function GetCauseLate() As DataTable
        Try
            Dim cSQL As String = "SELECT *, CauseCode + ' ' + CauseName AS CodeName FROM PurchasingCauseLate"
            Dim ds As New DataSet
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function SumCauseLate(ByVal year As Integer) As DataTable
        Try
            Dim cSQL As String = "SELECT CauseID,count(CauseID) CountCauseID,month(RequestDate) PRMonth,year(RequestDate) PRYear " & _
                                "FROM PurchaseRequest PR WHERE CauseID IS NOT NULL AND year(RequestDate) = " & year & _
                                "GROUP BY CauseID,month(RequestDate),year(RequestDate) ORDER BY month(RequestDate),CauseID ASC "
            Dim ds As New DataSet
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetCauseEvaluation(ByVal PurchaseID As Integer) As DataTable
        Try
            Dim cSQL As String = "SELECT PCL.*, ES.CauseID Evaluation FROM PurchasingCauseLate PCL LEFT JOIN (SELECT * FROM EvaluationSupplier WHERE PurchaseID = " & PurchaseID & ") ES ON PCL.CauseID = ES.CauseID " & _
                               "WHERE PCL.CauseID IN (12, 14, 20)"
            Dim ds As New DataSet
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function EvaluationSupplier(ByVal year As Integer) As DataTable
        Try
            Dim cSQL As String = "SELECT DISTINCT P.PurchaseID, P.SupplierID,S.SupplierName,DateOrder ,ES.CauseID,isnull(count(ES.CauseID),0) CountCause,DatePart(qq,P.DateOrder) AS Quarter " & _
                                "FROM Purchasing P INNER JOIN (SELECT PurchaseID,max(RevisionID) RID FROM Purchasing GROUP BY PurchaseID) T " & _
                                "ON P.PurchaseID = T.PurchaseID AND P.RevisionID = T.RID " & _
                                "LEFT JOIN Supplier S ON P.SupplierID = S.SupplierID LEFT JOIN EvaluationSupplier ES ON P.PurchaseID = ES.PurchaseID " & _
                                "LEFT JOIN PurchasingCauseLate PCL ON ES.CauseID = PCL.CauseID " & _
                                "WHERE(year(DateOrder) = " & year & ") AND P.SupplierID <> ''  " & _
                                "GROUP BY P.PurchaseID, P.SupplierID ,S.SupplierName,ES.CauseID,P.DateOrder ORDER BY SupplierName, Quarter ASC"

            Dim ds As New DataSet
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function EvaluationSupplier(ByVal year As Integer, ByVal supplierId As String, ByVal quater As Integer) As DataTable
        Try
            Dim cSQL As String = "SELECT P.PurchaseID,P.RevisionID ,P.SupplierID,S.SupplierName,DateOrder,ES.CauseID,isnull(count(ES.CauseID),0) CountCause " & _
            ",datepart (qq,P.DateOrder) AS Quarter " & _
            "FROM Purchasing P INNER JOIN (SELECT PurchaseID,max(RevisionID) RID	FROM Purchasing	GROUP BY PurchaseID) T ON P.PurchaseID = T.PurchaseID  " & _
            "AND P.RevisionID = T.RID LEFT JOIN Supplier S ON P.SupplierID = S.SupplierID LEFT JOIN EvaluationSupplier ES ON P.PurchaseID = ES.PurchaseID " & _
            "WHERE (year(DateOrder) = " & year & ") AND datepart (QUARTER,DateOrder) = " & quater & "	AND P.SupplierID = '" & supplierId & "' " & _
            "GROUP BY P.PurchaseID ,P.SupplierID ,S.SupplierName,ES.CauseID,P.DateOrder,P.RevisionID " & _
            "ORDER BY DateOrder ASC"

            Dim ds As New DataSet
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

#End Region

#Region "VProductClass"
    Public Function GetListCategory() As DataTable
        Try
            Dim cSQL As String = "SELECT * FROM VProductClass ORDER BY Code ASC"
            Dim ds As New DataSet
            Dim adpter As New SqlDataAdapter(cSQL, conn)
            adpter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
#End Region

#Region "Schdule Request"
    Public Function SchduleRequest(ByVal DBName As String, ByVal PurchaseID As Integer, ByVal companyId As Integer) As DataTable
        Try
            Dim cSQL As String = "SELECT * FROM " & DBName & "dbo.VRequest WHERE RefDoc = '" & PurchaseID & "' AND CompanyID = " & companyID
            Dim ds As New DataSet
            Dim adpter As New SqlDataAdapter(cSQL, conn)
            adpter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
#End Region

#Region "Evaluation Supplier"
    Public Sub InsertEvaluation(ByVal PurchaseID As Integer, ByVal CauseID As Integer)
        Try
            Dim cSQL As String = "INSERT INTO EvaluationSupplier(PurchaseID,CauseID)VALUES(@PurchaseID,@CauseID)"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.Parameters.AddWithValue("@CauseID", CauseID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DeleteEvaluation(ByVal PurchaseID As Integer)
        Try
            Dim cSQL As String = "DELETE FROM EvaluationSupplier WHERE PurchaseID = @PurchaseID"
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@PurchaseID", PurchaseID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

End Class
