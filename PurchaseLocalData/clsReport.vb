Imports System.Data.SqlClient
Imports PINE.DBUtil

Public Class clsReport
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

    Public Function LoadHeaderReportPurchaseGroup() As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT GroupID,GroupName,substring(P.ProductID,8,10) SubGroup,ProductName " &
                                 "FROM Products P INNER JOIN ProductsGroup PG ON substring(P.ProductID,1,6) = PG.GroupID WHERE substring(P.ProductID,7,1) = '-' "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function LoadDataReportPurchaseGroup(ByVal SearchBy As String, ByVal FromDate As String, ByVal ToDate As String, ByVal SortBy As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT DISTINCT S.SupplierID,S.SupplierName,PG.GroupID ,PG.GroupName ,P.ProductID ,substring(P.ProductID,8,10) SubGroup ,DP.SProductName,ISNULL(Sum(DP.TotalQty),0) SUMARY,PO.PurchaseOfficer " &
                                 ",PO.PurchaseID,PO.InsuranceCompany [For],PO.ForDivision,ISNULL(Sum(DP.Amount),0) Amount,DP.Unit  " &
                                 "FROM " &
                                 "Products P " &
                                 "INNER JOIN ProductsGroup PG " &
                                 "ON SUBSTRING(ISNULL(P.ProductGroupID,P.ProductID), 1, 6) = PG.GroupID " &
                                 "LEFT JOIN DetailedPurchasing DP ON P.ProductID = DP.ProductID " &
                                 "INNER JOIN(SELECT purchaseID,Max(RevisionID) RID from Purchasing " &
                                 "GROUP BY PurchaseID ) TEMP ON DP.PurchaseID = TEMP.PurchaseID AND DP.RevisionID = TEMP.RID " &
                                 "INNER JOIN Purchasing PO ON PO.PurchaseID = DP.PurchaseID AND PO.RevisionID = TEMP.RID " &
                                 "LEFT JOIN Supplier S ON PO.SupplierID = S.SupplierID " &
                                 "WHERE PO." & SearchBy & " BETWEEN '" & FromDate & "' AND '" & ToDate & "' AND substring(P.ProductID,7,1) = '-'  AND (PO.CancelPO = 0 AND ( PO.ApprovedStaus = 1 OR PO.ApprovedStaus = 0)) " &
                                 "GROUP by  S.SupplierID,S.SupplierName,PG.GroupID ,PG.GroupName ,P.ProductID ,DP.SProductName,PO.PurchaseOfficer " &
                                 ",PO.PurchaseID,PO.InsuranceCompany,PO.ForDivision,DP.Unit  "
            Select Case SortBy
                Case "PurchaseID"
                    cSQL &= " ORDER BY PG.GroupID, DP.PurchaseID"
                Case "ProductName"
                    cSQL &= " ORDER BY PG.GroupID, DP.SProductName"
                Case "For"
                    cSQL &= " ORDER BY PG.GroupID, P.InsuranceCompany, DP.SProductName"
                Case Else
                    cSQL &= " ORDER BY PG.GroupID, DP.SProductName"
            End Select
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function LoadDataReportPurchaseGroupOfYear(ByVal ProductID As String, ByVal ProductName As String, ByVal SearchBy As String,
                                                      ByVal Year As String, ByVal GroupID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT GroupID,GroupName,SubGroup,ProductName,sum(SUMARY) SUMARY,sum(Amount) Amount,[Month] " &
                                 "FROM ( SELECT PG.GroupID,PG.GroupName,substring(P.ProductID,8,10) SubGroup,P.ProductName " &
                                 ",isnull(DP.TotalQty,0) SUMARY,isnull(DP.Amount,0) Amount,month(" & SearchBy & ") Month " &
                                 "FROM Products P INNER JOIN ProductsGroup PG ON SUBSTRING(ISNULL(P.ProductGroupID,P.ProductID), 1, 6) = PG.GroupID " &
                                 "LEFT JOIN DetailedPurchasing DP ON P.ProductID = DP.ProductID INNER JOIN Purchasing PO " &
                                 "ON PO.PurchaseID = DP.PurchaseID AND PO.RevisionID = DP.RevisionID " &
                                 " INNER JOIN (SELECT PurchaseID,max(RevisionID) RevisionID " &
                                 " FROM Purchasing GROUP BY PurchaseID) T ON PO.PurchaseID = T.PurchaseID AND PO.RevisionID = T.RevisionID " &
                                 "WHERE year(PO." & SearchBy & ") = " & Year & " AND GroupID IN ( " & GroupID & " ) "

            If Not String.IsNullOrEmpty(ProductID) Then
                cSQL &= " AND DP.ProductID = '" & ProductID & "' "
            ElseIf Not String.IsNullOrEmpty(ProductName) Then
                cSQL &= " AND P.ProductName LIKE '" & ProductName & "' "
            End If

            cSQL &= " AND SUBSTRING(ISNULL(P.ProductGroupID, P.ProductID), 7, 1) = '-' AND (PO.CancelPO = 0 AND ( PO.ApprovedStaus = 1 OR PO.ApprovedStaus = 0)) "
            cSQL &= "  ) TEMP GROUP BY GroupID,GroupName,SubGroup,ProductName,[Month] ORDER BY GroupID,SubGroup "

            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetHeaderPurchaseReport(ByVal PurchaseId As Integer, ByVal RevisionId As Integer) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT Purchasing.*, Supplier.SupplierName AS SupplierName, Signature.Signature AS PicSignature, " &
                                 "Supplier.Tel, Supplier.Fax, Supplier.Address FROM Purchasing LEFT OUTER JOIN Supplier ON " &
                                 "Purchasing.SupplierID = Supplier.SupplierID LEFT OUTER JOIN Signature ON Purchasing.ApprovedBy = Signature.Name " &
                                 "WHERE (Purchasing.PurchaseID = " & PurchaseId & " AND Purchasing.RevisionID = " & RevisionId & " )"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetDetailPurchaseReport(ByVal PurchaseId As Integer, ByVal RevisionId As Integer) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT DP.*, convert(varchar(10),Pack.Qty)+' '+Pack.Unit+'/'+Pack.Pack as Pack , P.ProductID, P.ProductName , P.ProductNameShow " &
                                 "FROM DetailedPurchasing DP  LEFT OUTER JOIN Pack ON DP.PackID=Pack.PackID LEFT JOIN Products P ON DP.ProductID = P.ProductID " &
                                 "WHERE (PurchaseID = " & PurchaseId & " AND RevisionID = " & RevisionId & ")"
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetSearchDT_Level1(ByVal searchCriteria As String, Optional ByVal maxRecord As Integer = 0) As DataTable
        Dim cSQL As String = "SELECT * FROM off_ProductID_L1 " & " " & searchCriteria
        If maxRecord > 0 Then
            cSQL = "Select TOP(" & maxRecord & ") " & cSQL.Substring(6)
        End If
        Return SqlReader.ExecuteTable(cSQL, Connection, trn)
    End Function
    Public Function GetReportDT_Level1(ByVal searchCriteria As String, issueDate As String, Optional ByVal maxRecord As Integer = 0) As DataTable
        Dim cSQL As String = "SELECT *,ISNULL([1],0) + ISNULL([2],0) + ISNULL([3],0) + ISNULL([4],0) + ISNULL([5],0) + ISNULL([6],0) +
                                       ISNULL([7],0) + ISNULL([8],0) + ISNULL([9],0) + ISNULL([10],0) + ISNULL([11],0) + ISNULL([12],0) Total
                                FROM (
                                SELECT YEAR(" & issueDate & ") YR,
                                MONTH(" & issueDate & ") MN,
                                L1.L1_ID,
                                L1.L1_Name,
                                D.Quantity1 * (D.UnitCost - D.Discount) Quantity
                                FROM Purchasing P 
                                INNER JOIN DetailedPurchasing D
                                ON P.PurchaseID = D.PurchaseID AND P.RevisionID = D.RevisionID
                                INNER JOIN Ent_db.dbo.off_ProductID_L1 L1
                                ON SUBSTRING(D.ProductID,1,2) = L1.L1_ID 
                                INNER JOIN (SELECT PurchaseID , MAX(RevisionID) R FROM Purchasing WHERE CancelPO = 0 GROUP BY PurchaseID) A
                                ON P.PurchaseID = A.PurchaseID AND P.RevisionID = A.R
                                " &
                                 searchCriteria & "
                                ) T PIVOT(
	                                SUM(Quantity)
	                                FOR MN IN ([1],[2],[3],[4],[5],[6],[7],[8],[9],[10],[11],[12])) AS Pvt "
        If maxRecord > 0 Then
            cSQL = "Select TOP(" & maxRecord & ") " & cSQL.Substring(6)
        End If
        Return SqlReader.ExecuteTable(cSQL, Connection, trn)
    End Function

    Public Function GetReportDT_Level2(ByVal searchCriteria As String, issueDate As String, Optional ByVal maxRecord As Integer = 0) As DataTable
        Dim cSQL As String = "SELECT *,ISNULL([1],0) + ISNULL([2],0) + ISNULL([3],0) + ISNULL([4],0) + ISNULL([5],0) + ISNULL([6],0) +
                                       ISNULL([7],0) + ISNULL([8],0) + ISNULL([9],0) + ISNULL([10],0) + ISNULL([11],0) + ISNULL([12],0) Total
                                FROM (
                                SELECT YEAR(" & issueDate & ") YR,
                                MONTH(" & issueDate & ") MN,
                                L1.L1_ID,
	                            L1.L1_Name,
	                            L2.L2_ID,
	                            L2.L2_Name,
                                D.Quantity1 * (D.UnitCost - D.Discount) Quantity
                                FROM Purchasing P 
                                INNER JOIN DetailedPurchasing D
                                ON P.PurchaseID = D.PurchaseID AND P.RevisionID = D.RevisionID
                                INNER JOIN Ent_db.dbo.off_ProductID_L1 L1
                                ON SUBSTRING(D.ProductID,1,2) = L1.L1_ID 
                                INNER JOIN Ent_db.dbo.off_ProductID_L2 L2
	                            ON L1.L1_ID = L2.L1_ID AND SUBSTRING(D.ProductID,3,3) = L2.L2_ID 
                                INNER JOIN (SELECT PurchaseID , MAX(RevisionID) R FROM Purchasing WHERE CancelPO = 0 GROUP BY PurchaseID) A
                                ON P.PurchaseID = A.PurchaseID AND P.RevisionID = A.R
                                " &
                                 searchCriteria & "
                                ) T PIVOT(
	                                SUM(Quantity)
	                                FOR MN IN ([1],[2],[3],[4],[5],[6],[7],[8],[9],[10],[11],[12])) AS Pvt 
                                "
        If maxRecord > 0 Then
            cSQL = "Select TOP(" & maxRecord & ") " & cSQL.Substring(6)
        End If
        Return SqlReader.ExecuteTable(cSQL, Connection, trn)
    End Function
    Public Function GetReportDT_Level3(ByVal searchCriteria As String, issueDate As String, Optional ByVal maxRecord As Integer = 0) As DataTable
        Dim cSQL As String = "SELECT *,ISNULL([1],0) + ISNULL([2],0) + ISNULL([3],0) + ISNULL([4],0) + ISNULL([5],0) + ISNULL([6],0) +
                                       ISNULL([7],0) + ISNULL([8],0) + ISNULL([9],0) + ISNULL([10],0) + ISNULL([11],0) + ISNULL([12],0) Total
                                FROM (
                                SELECT YEAR(" & issueDate & ") YR,
                                MONTH(" & issueDate & ") MN,
                                L1.L1_ID,
	                            L1.L1_Name,
	                            L2.L2_ID,
	                            L2.L2_Name,
                                L3.L3_ID,
	                            L3.L3_Name,
                                D.Quantity1 * (D.UnitCost - D.Discount) Quantity
                                FROM Purchasing P 
                                INNER JOIN DetailedPurchasing D
                                ON P.PurchaseID = D.PurchaseID AND P.RevisionID = D.RevisionID
                                INNER JOIN Ent_db.dbo.off_ProductID_L1 L1
                                ON SUBSTRING(D.ProductID,1,2) = L1.L1_ID 
                                INNER JOIN Ent_db.dbo.off_ProductID_L2 L2
	                            ON L1.L1_ID = L2.L1_ID AND SUBSTRING(D.ProductID,3,3) = L2.L2_ID 
                                INNER JOIN Ent_db.dbo.off_ProductID_L3 L3
	                            ON L1.L1_ID = L3.L1_ID
	                            AND L2.L2_ID = L3.L2_ID
	                            AND SUBSTRING(D.ProductID, 6, 2) = L3.L3_ID 
                                INNER JOIN (SELECT PurchaseID , MAX(RevisionID) R FROM Purchasing WHERE CancelPO = 0 GROUP BY PurchaseID) A
                                ON P.PurchaseID = A.PurchaseID AND P.RevisionID = A.R
                                " &
                                 searchCriteria & "
                                ) T PIVOT(
	                                SUM(Quantity)
	                                FOR MN IN ([1],[2],[3],[4],[5],[6],[7],[8],[9],[10],[11],[12])) AS Pvt 
                                "
        If maxRecord > 0 Then
            cSQL = "Select TOP(" & maxRecord & ") " & cSQL.Substring(6)
        End If
        Return SqlReader.ExecuteTable(cSQL, Connection, trn)
    End Function
End Class
