Imports System.Data.SqlClient
Imports System.Text

Public Class clsProducts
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

#Region " Level Of Prodicts "
    Public Function GetProductID_L1(ByVal L1_ID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            'cSQL = "SELECT L1_ID, L1_Name, L1_Desc  FROM  off_ProductID_Level1"
            'If L1_ID <> "" Then
            '    cSQL &= " WHERE L1_ID = '" & L1_ID & "'"
            'End If
            'cSQL &= " ORDER BY L1_Order "
            cSQL = "SELECT L1_ID, L1_Name, L1_Desc  FROM  Ent_db.dbo.off_ProductID_L1 "
            If L1_ID <> "" Then
                cSQL &= " WHERE L1_ID = '" & L1_ID & "'"
            End If
            cSQL &= " ORDER BY L1_Order "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetProductID_L2(ByVal L2_ID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = "SELECT    L2_ID, L2_Name, L2_Desc FROM Ent_db.dbo.off_ProductID_L2 "
            If L2_ID <> "" Then
                cSQL &= " WHERE L2_ID = '" & L2_ID & "'"
            End If
            cSQL &= " ORDER BY L2_Order "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetProductID_L3(ByVal L3_ID As String, ByVal L2_ID As String, ByVal L1_ID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT L3_ID, L3_Name, L3_Desc, L2_ID ,L1_ID FROM Ent_db.dbo.off_ProductID_L3  "
            cSQL &= " WHERE  0=0 "

            If L3_ID <> "" Then
                cSQL &= " AND L3_ID = '" & L3_ID & "'"
            End If
            If L2_ID <> "" Then
                cSQL &= " AND L2_ID = '" & L2_ID & "'"
            End If
            If L1_ID <> "" Then
                cSQL &= " AND L1_ID = '" & L1_ID & "'"
            End If
            cSQL &= " ORDER BY L3_Order "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    '------------------- ส่วนนี้เป็น ของ Scalar ของแต่ละ Level -----------------------
    Public Function GetProductID_L1_OneField(ByVal L1_ID As String, Optional ByVal Field As String = "L1_Desc") As String
        Try
            Dim cSQL As String = ""
            cSQL = "SELECT TOP 1 " & Field & "  FROM  off_ProductID_Level1"
            If L1_ID <> "" Then
                cSQL &= " WHERE L1_ID = '" & L1_ID & "'"
            End If

            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As String = ""
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj IsNot DBNull.Value And obj <> Nothing Then
                result = obj.ToString
            End If
            Return result

        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try

    End Function

    Public Function GetProductID_L2_OneField(ByVal L2_ID As String, Optional ByVal Field As String = "L2_Desc") As String
        Try
            Dim cSQL As String = ""
            cSQL = "SELECT TOP 1 " & Field & "   FROM  off_ProductID_Level2"
            If L2_ID <> "" Then
                cSQL &= " WHERE L2_ID = '" & L2_ID & "'"
            End If

            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As String = ""
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj IsNot DBNull.Value And obj <> Nothing Then
                result = obj.ToString
            End If
            Return result

        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try

    End Function

    Public Function GetProductID_L3_OneField(ByVal L3_ID As String, Optional ByVal Field As String = "L3_Name") As String
        Try
            Dim cSQL As String = ""
            cSQL = "SELECT TOP 1 " & Field & "   FROM  off_ProductID_Level3"
            If L3_ID <> "" Then
                cSQL &= " WHERE L3_ID = '" & L3_ID & "'"
            End If

            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As String = ""
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj IsNot DBNull.Value And obj <> Nothing Then
                result = obj.ToString
            End If
            Return result

        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try

    End Function

    Public Function GetProductID_L2_DefaultProductGroup(ByVal L2_ID As String) As String()
        Dim Output(1) As String
        Try
            Dim cSQL As String = ""
            cSQL = " SELECT TOP 1 L2_DefaultProductGroupID1,L2_DefaultProductGroupID2  FROM  off_ProductID_Level2 "
            If L2_ID <> "" Then
                cSQL &= " WHERE L2_ID = '" & L2_ID & "'"
            End If

            If cSQL = "" Then
                Output(0) = "" 'L2_DefaultProductGroupID1
                Output(1) = "" 'L2_DefaultProductGroupID2
            End If
            Dim ds As New DataSet
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Dim dt As DataTable = ds.Tables(0)

            If dt.Rows.Count > 0 Then
                Output(0) = dt.Rows(0)("L2_DefaultProductGroupID1").ToString
                Output(1) = dt.Rows(0)("L2_DefaultProductGroupID2").ToString
            Else
                Output(0) = ""
                Output(1) = ""
            End If

            Return Output

        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try

    End Function

    Public Function GetNextRunning(ByVal L1_ID As String, ByVal L2_ID As String, ByVal L3_ID As String) As String
        
        Try
            Dim cSQL As String = ""
            cSQL = "SELECT MAX( convert (INT, substring (ProductID,6,5)))   "
            cSQL &= " "
            cSQL &= " "
            cSQL &= " "
            cSQL &= " FROM  Products"

            If L1_ID <> "" Then
                cSQL &= " WHERE substring (ProductID,1,5) = '" & L1_ID & L2_ID & L3_ID & "'" '5 ตัวแรก ต้องตรงกับที่เราต้องการ
                cSQL &= "       AND LEN(substring (ProductID,6,5) ) = 5 " ' ตัวที่เหลือ ต้องมี 5 หลัก
                cSQL &= "       AND ProductID NOT LIKE '%-%' "
            End If

            Dim obj As New Object
            Dim DataRead As System.Data.SqlClient.SqlDataReader
            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As String = ""
            Dim maxVal As Integer = Integer.MinValue
            If conn.State = ConnectionState.Closed Then conn.Open()
            DataRead = cmd.ExecuteReader()
            Try
                If DataRead.HasRows Then
                    While DataRead.Read
                        obj = DataRead.Item(0)
                        If obj Is DBNull.Value Then
                            result = "00001"
                        Else
                            If TypeOf obj Is Integer Then
                                Integer.TryParse(obj.ToString, maxVal)
                                If maxVal = Integer.MinValue Then
                                    result = "00001"
                                Else
                                    maxVal += 1
                                    result = clsUtility.AddDigit(maxVal, 5)
                                End If
                            Else
                                result = "00001"
                            End If
                        End If
                    End While
                Else
                    result = "00001"
                End If
            Catch ex As Exception
                Throw ex
            Finally
                DataRead.Close()
                If conn.State = ConnectionState.Open Then
                    conn.Close()
                End If
            End Try

            'Dim obj As Object
            'obj = cmd.ExecuteScalar
            'If obj Is DBNull.Value Then
            '    result = "00001"
            'Else
            '    If TypeOf obj Is Integer Then
            '        Integer.TryParse(obj.ToString, maxVal)
            '        If maxVal = Integer.MinValue Then
            '            result = "00001"
            '        Else
            '            maxVal += 1
            '            result = clsUtility.AddDigit(maxVal, 5)
            '        End If
            '    Else
            '        result = "00001"
            '    End If
            'End If
            
            Return result

        Catch ex As Exception
            Throw ex
        Finally

        End Try

    End Function
#End Region

#Region "Produdts &  Produdt Group "
    Public Function GetProductGroup() As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT	DISTINCT GroupID, GroupName FROM ProductsGroup  "
            cSQL &= " ORDER BY GroupName "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetProductName(ByVal ProductID As String) As String
        Try
            Dim result As String = ""
            If ProductID <> "" Then
                Dim cSQL As String = ""
                cSQL = " SELECT	 " 'ProductName + isnull(Brand,'') + isnull(Capacity,'') + isnull(Model,'') + isnull(Size,'') + isnull(Material,'') + isnull(Color,'') AS ProductNameShow  "
                cSQL &= "        ProductName       "
                cSQL &= "       + '  ' + isnull(Model,'') "
                cSQL &= "       + '  ' + isnull(Size,'') "
                cSQL &= "       + '  ' + isnull(Capacity,'') "
                cSQL &= "       + '  ' + isnull(Material,'') "
                cSQL &= "       + '  ' + isnull(Color,'') "
                cSQL &= "       + '  ' + isnull(Brand,'') "
                cSQL &= "       AS ProductNameShow "
                cSQL &= " FROM Products "
                cSQL &= " WHERE  "
                cSQL &= "    ProductID  = '" & ProductID & "'"
                Dim cmd As SqlCommand
                cmd = New SqlCommand(cSQL, conn)
                If conn.State = ConnectionState.Closed Then conn.Open()
                Dim obj As New Object
                obj = cmd.ExecuteScalar
                If obj IsNot DBNull.Value And obj <> Nothing Then
                    result = obj.ToString
                End If
            End If
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function GetProductByGroupID(ByVal GroupID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT	SUBSTRING(ProductID, 8, 3) AS ProductGroupLevel2,ProductID,ProductName  "
            cSQL &= " FROM Products "
            cSQL &= " WHERE   (SUBSTRING(ProductID, 7, 1) = '-') "
            cSQL &= " AND SUBSTRING(ProductID, 1, 6) = '" & GroupID & "'"
            cSQL &= " ORDER BY ProductName "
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
    Public Function GetProductByID(ByVal PartOfID As String, ByVal ID As String, Optional ByVal OtherCondition As String = "") As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT	 ProductID,ProductName  "
            'cSQL &= "        ,ProductName + isnull(Brand,'') + isnull(Capacity,'') + isnull(Model,'') + isnull(Size,'') + isnull(Material,'') + isnull(Color,'') AS ProductNameShow "
            cSQL &= "       ,ProductName       "
            cSQL &= "       + '  ' + isnull(Model,'') "
            cSQL &= "       + '  ' + isnull(Size,'') "
            cSQL &= "       + '  ' + isnull(Capacity,'') "
            cSQL &= "       + '  ' + isnull(Material,'') "
            cSQL &= "       + '  ' + isnull(Color,'') "
            cSQL &= "       + '  ' + isnull(Brand,'') "
            cSQL &= "       AS ProductNameShow "
            cSQL &= " FROM   Products "
            cSQL &= " WHERE   0 = 0  "
            If OtherCondition <> "" Then
                cSQL &= " AND " & OtherCondition
            End If
            If PartOfID <> "" Then
                cSQL &= " AND  ProductID  LIKE '" & PartOfID & "%'"
            Else
                cSQL &= " AND  ProductID  = '" & ID & "'"
            End If

            cSQL &= " ORDER BY ProductName "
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
    Public Function GetProducs(ByVal ID As String, ByVal ProductName As String, Optional ByVal OnlyActive As Boolean = False) As DataTable
        Try
            Dim ds As New DataSet
            Dim fieldPNameShow As New StringBuilder
            fieldPNameShow.Append(" ( ")
            fieldPNameShow.Append("   ProductName ")
            fieldPNameShow.Append(" + (CASE WHEN ISNULL(Model, '') <> '' THEN ' ' + Model ELSE '' END) ")
            fieldPNameShow.Append(" + (CASE WHEN ISNULL(Size, '') <> '' THEN ' ' + Size ELSE '' END) ")
            fieldPNameShow.Append(" + (CASE WHEN ISNULL(Capacity, '') <> '' THEN ' ' + Capacity ELSE '' END) ")
            fieldPNameShow.Append(" + (CASE WHEN ISNULL(Material, '') <> '' THEN ' ' + Material ELSE '' END) ")
            fieldPNameShow.Append(" + (CASE WHEN ISNULL(Color, '') <> '' THEN ' ' + Color ELSE '' END) ")
            fieldPNameShow.Append(" + (CASE WHEN ISNULL(Brand, '') <> '' THEN ' ' + Brand ELSE '' END) ")
            fieldPNameShow.Append(" ) ")

            Dim cSQL As String = ""
            cSQL = " SELECT * "
            cSQL &= "       ,  " & fieldPNameShow.ToString & " AS ProductNameShow "
            'cSQL &= "       ,ProductName       "
            'cSQL &= "       + '  ' + isnull(Model,'') "
            'cSQL &= "       + '  ' + isnull(Size,'') "
            'cSQL &= "       + '  ' + isnull(Capacity,'') "
            'cSQL &= "       + '  ' + isnull(Material,'') "
            'cSQL &= "       + '  ' + isnull(Color,'') "
            'cSQL &= "       + '  ' + isnull(Brand,'') "
            'cSQL &= "       AS ProductNameShow "
            cSQL &= "      ,substring(ProductID,1,1) as L1_ID "
            cSQL &= "      ,substring(ProductID,2,1) as L2_ID "
            cSQL &= "      ,substring(ProductID,3,3) as L3_ID "
            cSQL &= "      ,substring(ProductID,6,5) as L4_ID "
            cSQL &= " FROM   Products "
            cSQL &= " WHERE  (SUBSTRING(ProductID, 7, 1) <> '-') AND ProductID NOT LIKE '8%' AND ProductID NOT LIKE '9%' " 'ไม่เอา Products ตัวคลุม มาเกี่ยวข้องด้วย
            If ID <> "" Then
                cSQL &= " AND  ProductID  = '" & ID & "'"
            End If
            If ProductName <> "" Then
                cSQL &= " AND  " & fieldPNameShow.ToString & " LIKE '%" & ProductName & "%'"
            End If
            If OnlyActive = True Then
                cSQL &= " AND  Active = 1 "
            End If
            cSQL &= " ORDER BY ProductName,Model,Size,Capacity,Material,Color,Brand "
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
#End Region

#Region " Product Class เช่น Asset Tools ..."
    Public Function GetProductClass() As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT Code, Class  FROM  VProductClass "
            cSQL &= " ORDER BY Class "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function GetProductClassName(ByVal Code As String) As String
        Try
            Dim result As String = ""
            If Code <> "" Then
                Dim cSQL As String = ""
                cSQL = " SELECT	 Class  FROM  VProductClass  "
                cSQL &= " WHERE  "
                cSQL &= "    Code  = '" & Code & "'"
                Dim cmd As SqlCommand
                cmd = New SqlCommand(cSQL, conn)
                If conn.State = ConnectionState.Closed Then conn.Open()
                Dim obj As New Object
                obj = cmd.ExecuteScalar
                If obj IsNot DBNull.Value And obj <> Nothing Then
                    result = obj.ToString
                End If
            End If
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function
#End Region

#Region " Insert & Update Products "
    Public Sub Insert(ByVal ProductID As String, ByVal ProductName As String, _
                                    ByVal Brand As String, ByVal Capacity As String, ByVal Model As String, ByVal Size As String, ByVal Material As String, ByVal Color As String, _
                                    ByVal ProductGroupID As String, ByVal ProductInsteadID As String, ByVal Unit As String, _
                                    ByVal Brochure As String, ByVal Picture1 As String, ByVal Picture2 As String, ByVal Picture3 As String, ByVal Specification As String, ByVal HealthSafety As String, ByVal TechnicalData As String, _
                                    ByVal SupplierID1 As String, ByVal SupplierID2 As String, ByVal KPIDays As Integer, ByVal Category As String, _
                                    ByVal PriceApprove As String, ByVal PurchaseOfficer As String, ByVal Description As String, ByVal TarriffNo As String, _
                                    ByVal TarriffDescription As String, ByVal ThaiTarriffDescription As String, ByVal ImportDutyRate As String, _
                                    ByVal ExpDay As String, ByVal PackID As String, _
                                    ByVal ContractPrice As String, ByVal ContractCurrency As String, ByVal AccCode As String, ByVal StockMin As String, ByVal StockMax As String, ByVal Active As Boolean)
        Try
            Dim cSQL As String = ""

            cSQL = "  INSERT INTO  off_Products ( "
            cSQL &= " ProductID "
            cSQL &= " ,ProductName"
            cSQL &= " ,Brand"
            cSQL &= " ,Capacity"
            cSQL &= " ,Model"
            cSQL &= " ,Size"
            cSQL &= " ,Material"
            cSQL &= " ,Color    "
            cSQL &= " ,ProductGroupID  "
            cSQL &= " ,ProductInsteadID            		                          "
            cSQL &= " ,Unit"
            cSQL &= " ,Brochure "
            cSQL &= " ,Picture1"
            cSQL &= " ,Picture2"
            cSQL &= " ,Picture3             "
            cSQL &= " ,Specification"
            cSQL &= " ,HealthSafety           "
            cSQL &= " ,TechnicalData"
            cSQL &= " ,SupplierID1"
            cSQL &= " ,SupplierID2     "
            cSQL &= " ,KPIDays           "
            cSQL &= " ,Category           "
            cSQL &= " ,PriceApprove   "
            cSQL &= " ,PurchaseOfficer           "
            cSQL &= " ,Description                    "
            cSQL &= " ,TarriffNo"
            cSQL &= " ,TarriffDescription"
            cSQL &= " ,ThaiTarriffDescription           "
            cSQL &= " ,ImportDutyRate"
            ' cSQL &= " ,ToPack           "
            cSQL &= " ,ExpDay           "
            'cSQL &= " ,Packing"
            cSQL &= " ,PackID"
            cSQL &= " ,ContractPrice"
            cSQL &= " ,ContractCurrency"
            cSQL &= " ,AccCode"
            cSQL &= " ,StockMin "
            cSQL &= " ,StockMax "
            cSQL &= " ,Active "
            cSQL &= " ) VALUES ( "
            cSQL &= "  @ProductID "
            cSQL &= " ,@ProductName"
            cSQL &= " ,@Brand"
            cSQL &= " ,@Capacity"
            cSQL &= " ,@Model"
            cSQL &= " ,@Size"
            cSQL &= " ,@Material"
            cSQL &= " ,@Color    "
            cSQL &= " ,@ProductGroupID  "
            cSQL &= " ,@ProductInsteadID            		                          "
            cSQL &= " ,@Unit"
            cSQL &= " ,@Brochure "
            cSQL &= " ,@Picture1"
            cSQL &= " ,@Picture2"
            cSQL &= " ,@Picture3             "
            cSQL &= " ,@Specification"
            cSQL &= " ,@HealthSafety           "
            cSQL &= " ,@TechnicalData"
            cSQL &= " ,@SupplierID1"
            cSQL &= " ,@SupplierID2     "
            cSQL &= " ,@KPIDays           "
            cSQL &= " ,@Category           "
            cSQL &= " ,@PriceApprove   "
            cSQL &= " ,@PurchaseOfficer           "
            cSQL &= " ,@Description                    "
            cSQL &= " ,@TarriffNo"
            cSQL &= " ,@TarriffDescription"
            cSQL &= " ,@ThaiTarriffDescription           "
            cSQL &= " ,@ImportDutyRate"
            ' cSQL &= " ,@ToPack           "
            cSQL &= " ,@ExpDay           "
            ' cSQL &= " ,@Packing"
            cSQL &= " ,@PackID"
            cSQL &= " ,@ContractPrice"
            cSQL &= " ,@ContractCurrency"
            cSQL &= " ,@AccCode"
            cSQL &= " ,@StockMin "
            cSQL &= " ,@StockMax "
            cSQL &= " ,@Active "
            cSQL &= " ) "

            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@ProductID", ProductID)
            cmd.Parameters.AddWithValue("@ProductName", ProductName)

            cmd.Parameters.AddWithValue("@Brand", Brand)
            cmd.Parameters.AddWithValue("@Capacity", Capacity)
            cmd.Parameters.AddWithValue("@Model", Model)
            cmd.Parameters.AddWithValue("@Size", Size)
            cmd.Parameters.AddWithValue("@Material", Material)
            cmd.Parameters.AddWithValue("@Color", Color)
            cmd.Parameters.AddWithValue("@ProductGroupID", ProductGroupID)
            cmd.Parameters.AddWithValue("@ProductInsteadID", ProductInsteadID)
            cmd.Parameters.AddWithValue("@Unit", Unit)

            cmd.Parameters.AddWithValue("@Brochure", Brochure)
            cmd.Parameters.AddWithValue("@Picture1", Picture1)
            cmd.Parameters.AddWithValue("@Picture2", Picture2)
            cmd.Parameters.AddWithValue("@Picture3", Picture3)
            cmd.Parameters.AddWithValue("@Specification", Specification)
            cmd.Parameters.AddWithValue("@HealthSafety", HealthSafety)
            cmd.Parameters.AddWithValue("@TechnicalData", TechnicalData)

            cmd.Parameters.AddWithValue("@SupplierID1", SupplierID1)
            cmd.Parameters.AddWithValue("@SupplierID2", SupplierID2)

            cmd.Parameters.AddWithValue("@KPIDays", clsUtility.NotIntToDBNull(KPIDays))
            cmd.Parameters.AddWithValue("@Category", Category)
            cmd.Parameters.AddWithValue("@PriceApprove", clsUtility.NotIntToDBNull(PriceApprove))
            cmd.Parameters.AddWithValue("@PurchaseOfficer", PurchaseOfficer)


            cmd.Parameters.AddWithValue("@Description", Description)
            cmd.Parameters.AddWithValue("@TarriffNo", TarriffNo)
            cmd.Parameters.AddWithValue("@TarriffDescription", TarriffDescription)
            cmd.Parameters.AddWithValue("@ThaiTarriffDescription", ThaiTarriffDescription)
            cmd.Parameters.AddWithValue("@ImportDutyRate", clsUtility.NotIntToDBNull(ImportDutyRate))
            'cmd.Parameters.AddWithValue("@ToPack", ToPack)
            cmd.Parameters.AddWithValue("@ExpDay", clsUtility.NotIntToDBNull(ExpDay))

            'cmd.Parameters.AddWithValue("@Packing", Packing)
            cmd.Parameters.AddWithValue("@PackID", clsUtility.NotIntToDBNull(PackID))

            cmd.Parameters.AddWithValue("@ContractPrice", clsUtility.NotIntToDBNull(ContractPrice))
            cmd.Parameters.AddWithValue("@ContractCurrency", ContractCurrency)
            cmd.Parameters.AddWithValue("@AccCode", AccCode)
            cmd.Parameters.AddWithValue("@StockMin", StockMin)
            cmd.Parameters.AddWithValue("@StockMax", StockMax)
            cmd.Parameters.AddWithValue("@Active", Active)

            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub Update(ByVal ProductID As String, ByVal ProductName As String, _
                                    ByVal Brand As String, ByVal Capacity As String, ByVal Model As String, ByVal Size As String, ByVal Material As String, ByVal Color As String, _
                                    ByVal ProductGroupID As String, ByVal ProductInsteadID As String, ByVal Unit As String, _
                                    ByVal Brochure As String, ByVal Picture1 As String, ByVal Picture2 As String, ByVal Picture3 As String, ByVal Specification As String, ByVal HealthSafety As String, ByVal TechnicalData As String, _
                                    ByVal SupplierID1 As String, ByVal SupplierID2 As String, ByVal KPIDays As Integer, ByVal Category As String, _
                                    ByVal PriceApprove As String, ByVal PurchaseOfficer As String, ByVal Description As String, ByVal TarriffNo As String, _
                                    ByVal TarriffDescription As String, ByVal ThaiTarriffDescription As String, ByVal ImportDutyRate As String, _
                                    ByVal ExpDay As String, ByVal PackID As String, _
                                    ByVal ContractPrice As String, ByVal ContractCurrency As String, ByVal StockMin As String, ByVal StockMax As String, ByVal AccCode As String)
        Try
            Dim cSQL As String = ""

            cSQL = "  UPDATE  off_Products SET  "
            cSQL &= "  ProductName = @ProductName "
            cSQL &= " ,Brand = @Brand "
            cSQL &= " ,Capacity =  @Capacity"
            cSQL &= " ,Model = @Model "
            cSQL &= " ,Size = @Size "
            cSQL &= " ,Material = @Material "
            cSQL &= " ,Color  = @Color   "
            cSQL &= " ,ProductGroupID = @ProductGroupID  "
            cSQL &= " ,ProductInsteadID = @ProductInsteadID "
            cSQL &= " ,Unit = @Unit "
            cSQL &= " ,Brochure = @Brochure "
            cSQL &= " ,Picture1 = @Picture1 "
            cSQL &= " ,Picture2 = @Picture2 "
            cSQL &= " ,Picture3 = @Picture3            "
            cSQL &= " ,Specification = @Specification"
            cSQL &= " ,HealthSafety  = @HealthSafety          "
            cSQL &= " ,TechnicalData = @TechnicalData "
            cSQL &= " ,SupplierID1 = @SupplierID1 "
            cSQL &= " ,SupplierID2 = @SupplierID2    "
            cSQL &= " ,KPIDays  = @KPIDays         "
            cSQL &= " ,Category  = @Category        "
            cSQL &= " ,PriceApprove = @PriceApprove  "
            cSQL &= " ,PurchaseOfficer = @PurchaseOfficer          "
            cSQL &= " ,Description = @Description "
            cSQL &= " ,TarriffNo = @TarriffNo "
            cSQL &= " ,TarriffDescription = @TarriffDescription "
            cSQL &= " ,ThaiTarriffDescription = @ThaiTarriffDescription"
            cSQL &= " ,ImportDutyRate = @ImportDutyRate"
            cSQL &= " ,ExpDay = @ExpDay           "
            cSQL &= " ,PackID  = @PackID"
            cSQL &= " ,ContractPrice = @ContractPrice "
            cSQL &= " ,ContractCurrency = @ContractCurrency "
            cSQL &= " ,AccCode = @AccCode "
            cSQL &= " ,StockMin = @StockMin "
            cSQL &= " ,StockMax = @StockMax "
            cSQL &= "  WHERE ProductID = @ProductID  "

            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@ProductID", ProductID)
            cmd.Parameters.AddWithValue("@ProductName", ProductName)

            cmd.Parameters.AddWithValue("@Brand", Brand)
            cmd.Parameters.AddWithValue("@Capacity", Capacity)
            cmd.Parameters.AddWithValue("@Model", Model)
            cmd.Parameters.AddWithValue("@Size", Size)
            cmd.Parameters.AddWithValue("@Material", Material)
            cmd.Parameters.AddWithValue("@Color", Color)
            cmd.Parameters.AddWithValue("@ProductGroupID", ProductGroupID)
            cmd.Parameters.AddWithValue("@ProductInsteadID", ProductInsteadID)
            cmd.Parameters.AddWithValue("@Unit", Unit)

            cmd.Parameters.AddWithValue("@Brochure", Brochure)
            cmd.Parameters.AddWithValue("@Picture1", Picture1)
            cmd.Parameters.AddWithValue("@Picture2", Picture2)
            cmd.Parameters.AddWithValue("@Picture3", Picture3)
            cmd.Parameters.AddWithValue("@Specification", Specification)
            cmd.Parameters.AddWithValue("@HealthSafety", HealthSafety)
            cmd.Parameters.AddWithValue("@TechnicalData", TechnicalData)

            cmd.Parameters.AddWithValue("@SupplierID1", SupplierID1)
            cmd.Parameters.AddWithValue("@SupplierID2", SupplierID2)

            cmd.Parameters.AddWithValue("@KPIDays", clsUtility.NotIntToDBNull(KPIDays))
            cmd.Parameters.AddWithValue("@Category", Category)
            cmd.Parameters.AddWithValue("@PriceApprove", clsUtility.NotIntToDBNull(PriceApprove))
            cmd.Parameters.AddWithValue("@PurchaseOfficer", PurchaseOfficer)


            cmd.Parameters.AddWithValue("@Description", Description)
            cmd.Parameters.AddWithValue("@TarriffNo", TarriffNo)
            cmd.Parameters.AddWithValue("@TarriffDescription", TarriffDescription)
            cmd.Parameters.AddWithValue("@ThaiTarriffDescription", ThaiTarriffDescription)
            cmd.Parameters.AddWithValue("@ImportDutyRate", clsUtility.NotIntToDBNull(ImportDutyRate))

            cmd.Parameters.AddWithValue("@ExpDay", clsUtility.NotIntToDBNull(ExpDay))
            cmd.Parameters.AddWithValue("@PackID", clsUtility.NotIntToDBNull(PackID))

            cmd.Parameters.AddWithValue("@ContractPrice", clsUtility.NotIntToDBNull(ContractPrice))
            cmd.Parameters.AddWithValue("@ContractCurrency", ContractCurrency)
            cmd.Parameters.AddWithValue("@AccCode", AccCode)
            cmd.Parameters.AddWithValue("@StockMin", StockMin)
            cmd.Parameters.AddWithValue("@StockMax", StockMax)

            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub UpdateActiveStatus(ByVal ProductID As String, ByVal Active As Boolean)
        Try
            Dim cSQL As String = ""

            cSQL = "  UPDATE  off_Products SET  "
            cSQL &= " 	Active = @Active "
            cSQL &= " WHERE ProductID = @ProductID  "

            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@ProductID", ProductID)
            cmd.Parameters.AddWithValue("@Active", Active)


            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region
#Region " Compare Products PIM <-> PINE "
    Public Function GetPNamePIM_PINE(ByVal Specific As String) As DataTable
        Dim ListPIM As New List(Of clsProductCompare)
        Dim ListPine As New List(Of clsProductCompare)
        Dim ListPineFull As New List(Of clsProductCompare)
        ListPIM = GetListPim(Specific)
        ListPine = getListSTO(Specific)  'getListPine(Specific)

        '********** Prepare Data Table *************
        Dim dtMacthing As New DataTable
        Dim drMacthing As DataRow
        With dtMacthing
            .Columns.Add(New DataColumn("RunningNo", Type.GetType("System.Int32")))
            .Columns.Add(New DataColumn("PimProductID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("PimProductNameShow", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("PineProductNameShow", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("PercentMatch", Type.GetType("System.Double")))

            .Columns.Add(New DataColumn("PimProductNameTrim", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("PineProductNameTrim", Type.GetType("System.String")))

            .Columns.Add(New DataColumn("IsSamePIM", Type.GetType("System.Boolean")))
        End With
        '**********END Prepare Data Table *************
        Dim PimID As String = "", PimNameShow As String = "", PimNameTrim As String = "", PimNameChar As String = "", PineNameTrim As String = "", PineNameShow As String = "", PineIsSamePIM As Boolean = False
        Dim isExist As Boolean = False
        Dim RunningNO As Integer = 1
        Dim CurrMatchPName(1) As String, MatchPName(1) As String
        Dim listPercentMax As New List(Of clsPercentMax), objPercentMax As New clsPercentMax
        Dim MatchCharInLoop As Double = 0, PineNameTrimInLoop As String = "", _CountPercentMax As Double = 0
        Dim _PrvPercentMatch As Double = 0
        Dim listPineForDelete As New List(Of clsProductCompare)
        For Each pim As clsProductCompare In ListPIM
            isExist = False
            PimID = pim.ProductID
            PimNameTrim = pim.ProductNameTrim
            PimNameShow = pim.ProductNameShow
            listPercentMax = New List(Of clsPercentMax)
            For Each Pine As clsProductCompare In ListPine
                PineNameTrim = Pine.ProductNameTrim
                PineNameShow = Pine.ProductNameShow
                PineIsSamePIM = Pine.IsSamePIM
                CurrMatchPName = Matching(PimNameTrim, PineNameTrim)
                MatchCharInLoop = CDbl(CurrMatchPName(0)) : PineNameTrimInLoop = CurrMatchPName(1)
                If MatchCharInLoop > 0 Then
                    If MatchCharInLoop >= _PrvPercentMatch Then
                        _PrvPercentMatch = MatchCharInLoop
                        objPercentMax = New clsPercentMax
                        objPercentMax.Percent = (MatchCharInLoop / PimNameTrim.Length) * 100
                        objPercentMax.SProductNameTrim = PineNameTrimInLoop
                        objPercentMax.SProductNameShow = ListPine.Find(Function(x) x.ProductNameTrim = PineNameTrimInLoop).ProductNameShow
                        objPercentMax.IsSamePIM = ListPine.Find(Function(x) x.ProductNameTrim = PineNameTrimInLoop).IsSamePIM
                        listPercentMax.Add(objPercentMax)
                    End If
                End If

            Next

            _CountPercentMax = listPercentMax.Max(Function(p As clsPercentMax) p.Percent)
            listPercentMax = listPercentMax.FindAll(Function(x) x.Percent = _CountPercentMax)
            For Each oMax As clsPercentMax In listPercentMax
                drMacthing = dtMacthing.NewRow
                With drMacthing
                    drMacthing("RunningNo") = RunningNO
                    drMacthing("PimProductID") = PimID
                    drMacthing("PimProductNameTrim") = PimNameTrim
                    drMacthing("PimProductNameShow") = PimNameShow
                    drMacthing("PineProductNameTrim") = oMax.SProductNameTrim ' MatchPName(1) 'Collect(i).SProductName
                    drMacthing("PineProductNameShow") = oMax.SProductNameShow
                    drMacthing("PercentMatch") = oMax.Percent 'MatchPName(0)
                    drMacthing("IsSamePIM") = oMax.IsSamePIM
                    dtMacthing.Rows.Add(drMacthing)
                End With
            Next

            MatchPName(0) = "0"
            MatchPName(1) = ""
            _PrvPercentMatch = 0
            _CountPercentMax = 0
            'For i As Integer = 0 To Collect.Count - 1

            'Next

            RunningNO += 1

            ' ListPine.RemoveAll(Function(x) x.SProductName = MatchPName(1))
            '********** ต้องตัด คำที่ Macth ไปแล้ว เอาไปแล้วออก  ****
            '********** ดู % ว่า ต้อง Match กันมากว่า 50 % *******

        Next

        dtMacthing = New DataView(dtMacthing, "PineProductNameTrim <> ''", "PercentMatch DESC,PimProductNameTrim ASC", DataViewRowState.CurrentRows).ToTable()

        Return dtMacthing
    End Function
    Private Function getPineProductNameShow(ByVal PineNameTrimInLoop As String, ByVal listPineFull As List(Of clsProductCompare)) As String
        Dim OutPut As String = ""
        Dim _PrevLength As Integer = 0
        Dim myList As New List(Of clsProductCompare)
        myList = listPineFull.FindAll(Function(x) x.SProductNameTrim = PineNameTrimInLoop)
        If myList.Count > 1 Then
            For Each o As clsProductCompare In myList
                If o.ProductNameShow.Length > _PrevLength Then
                    OutPut = o.ProductNameShow
                    _PrevLength = o.ProductNameShow.Length
                End If
            Next
        ElseIf myList.Count = 1 Then
            OutPut = myList(0).ProductNameShow
        End If
        Return OutPut
    End Function
    Private Function GetListPim(ByVal Specific As String) As List(Of clsProductCompare)
        Dim DataRead As System.Data.SqlClient.SqlDataReader
        Dim cmd As New SqlCommand()
        '-----------PIM ตัวตั้งต้น------------------
        Dim field As String = ""
        field = ReplaceSQL(" ", "ProductNameShow")
        field = ReplaceSQL("/", field)
        field = ReplaceSQL("\", field)
        field = ReplaceSQL("(", field)
        field = ReplaceSQL(")", field)
        field = ReplaceSQL(",", field)
        field = ReplaceSQL("''", field)
        field = ReplaceSQL("*", field)
        field = ReplaceSQL("-", field)
        field = ReplaceSQL(".", field)
        field = ReplaceSQL("""", field)
        Dim Sql As String = "SELECT Distinct ProductID,ProductNameShow, " & field & " ProductNameTrim"
        Sql &= " FROM off_pim.dbo.Products "
        Sql &= " WHERE (SUBSTRING(ProductID, 7, 1) <> '-') AND isnull(ProductGroupID,'') <> '' "
        Sql &= "  AND ProductID NOT LIKE '12001%'  "
        Sql &= "  AND ProductID NOT LIKE '12002%'  "
        Sql &= "  AND ProductID NOT LIKE '12003%'  "
        Sql &= "  AND ProductID NOT LIKE '12004%'  "
        Sql &= "  AND ProductID NOT LIKE '12005%'  "
        Sql &= "  AND ProductID NOT LIKE '12006%'  "
        Sql &= "  AND ProductID NOT LIKE '12007%'  "
        Sql &= "  AND ProductID NOT LIKE '12008%'  "
        Sql &= "  AND ProductID NOT LIKE '12009%'  "
        Sql &= "  AND ProductID NOT LIKE '12010%'  "
        Sql &= "  AND ProductID NOT LIKE '12012%'  "
        Sql &= "  AND ProductID NOT LIKE '12013%'  "
        Sql &= "  AND ProductID NOT LIKE '12014%'  "
        Sql &= "  AND ProductID NOT LIKE '12015%'  "
        If Specific <> "" Then
            Sql &= " AND (ProductNameShow LIKE '%" & Specific & "%')  "
        End If
        Sql &= " ORDER BY ProductNameShow ASC"
        cmd = New SqlCommand(Sql, Connection, Transaction)
        If conn.State = ConnectionState.Closed Then conn.Open()
        Dim ListPIM As New List(Of clsProductCompare)
        Dim ObjPIM As clsProductCompare
        DataRead = cmd.ExecuteReader()
        Try
            If DataRead.HasRows Then
                While DataRead.Read
                    ObjPIM = New clsProductCompare
                    ObjPIM.ProductID = DataRead.Item("ProductID")
                    ObjPIM.ProductNameShow = DataRead.Item("ProductNameShow")
                    ObjPIM.ProductNameTrim = DataRead.Item("ProductNameTrim")
                    ListPIM.Add(ObjPIM)
                End While
            End If
        Catch ex As Exception
            Throw ex
        Finally
            DataRead.Close()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
        Return ListPIM
    End Function
    Private Function getListSTO(ByVal Specific As String) As List(Of clsProductCompare)
        Dim fieldProduct As String = "ProductName " & _
                          " + (CASE WHEN ISNULL(Model, '') <> '' THEN ' ' + Model ELSE '' END) " & _
                          " + (CASE WHEN ISNULL(Size, '') <> '' THEN ' ' + Size ELSE '' END)"
        Dim DataRead As System.Data.SqlClient.SqlDataReader
        Dim cmd As New SqlCommand()
        Dim Sql As String = ""
        '------------ PINE ----------------------
        Dim field As String = ""
        field = ReplaceSQL(" ", "ProductName " & _
                           " + (CASE WHEN ISNULL(Model, '') <> '' THEN ' ' + Model ELSE '' END) " & _
                           " + (CASE WHEN ISNULL(Size, '') <> '' THEN ' ' + Size ELSE '' END)")
        field = ReplaceSQL("/", field)
        field = ReplaceSQL("\", field)
        field = ReplaceSQL("(", field)
        field = ReplaceSQL(")", field)
        field = ReplaceSQL(",", field)
        field = ReplaceSQL("''", field)
        field = ReplaceSQL("*", field)
        field = ReplaceSQL("-", field)
        field = ReplaceSQL(".", field)
        field = ReplaceSQL("""", field)
        Sql = "SELECT " & fieldProduct & " SProductName ," & field & " SProductNameTrim "
        Sql &= " ,IsSamePIM  "
        Sql &= " FROM Ent_db.dbo.testbypook  "
        cmd = New SqlCommand(Sql, Connection, Transaction)
        If conn.State = ConnectionState.Closed Then conn.Open()
        Dim ListPine As New List(Of clsProductCompare)
        Dim ObjPine As clsProductCompare
        DataRead = cmd.ExecuteReader()
        Try
            If DataRead.HasRows Then
                While DataRead.Read
                    ObjPine = New clsProductCompare
                    ObjPine.ProductNameShow = DataRead.Item("SProductName")
                    ObjPine.ProductNameTrim = DataRead.Item("SProductNameTrim")
                    ObjPine.IsSamePIM = DataRead.Item("IsSamePIM")
                    ListPine.Add(ObjPine)
                End While
            End If
        Catch ex As Exception
            Throw ex
        Finally
            DataRead.Close()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
        Return ListPine
    End Function
   
    Private Function getListPine(ByVal Specific As String) As List(Of clsProductCompare)
        Dim DataRead As System.Data.SqlClient.SqlDataReader
        Dim cmd As New SqlCommand()
        Dim Sql As String = ""
        '------------ PINE ----------------------
        Dim field As String = ""
        field = ReplaceSQL(" ", "SProductName")
        field = ReplaceSQL("/", field)
        field = ReplaceSQL("\", field)
        field = ReplaceSQL("(", field)
        field = ReplaceSQL(")", field)
        field = ReplaceSQL(",", field)
        field = ReplaceSQL("''", field)
        field = ReplaceSQL("*", field)
        field = ReplaceSQL("-", field)
        field = ReplaceSQL(".", field)
        field = ReplaceSQL("""", field)
        Sql = "SELECT Distinct " & field & " SProductName  "
        Sql &= " from off_pp.dbo.DetailedPurchasing "
        Sql &= " WHERE isnull(SProductName,'') <> '' "
        If Specific <> "" Then
            Sql &= " AND  (SProductName LIKE '%" & Specific & "%')"
        End If
        Sql &= " ORDER BY SProductName ASC"
        cmd = New SqlCommand(Sql, Connection, Transaction)
        If conn.State = ConnectionState.Closed Then conn.Open()
        Dim ListPine As New List(Of clsProductCompare)
        Dim ObjPine As clsProductCompare
        DataRead = cmd.ExecuteReader()
        Try
            If DataRead.HasRows Then
                While DataRead.Read
                    ObjPine = New clsProductCompare
                    ObjPine.SProductNameTrim = DataRead.Item("SProductName")
                    ListPine.Add(ObjPine)
                End While
            End If
        Catch ex As Exception
            Throw ex
        Finally
            DataRead.Close()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
        Return ListPine
    End Function
    Private Function getListPineFull() As List(Of clsProductCompare)
        Dim DataRead As System.Data.SqlClient.SqlDataReader
        Dim cmd As New SqlCommand()
        Dim Sql As String = ""
        '------------ PINE ----------------------
        Dim field As String = ""
        field = ReplaceSQL(" ", "SProductName")
        field = ReplaceSQL("/", field)
        field = ReplaceSQL("\", field)
        field = ReplaceSQL("(", field)
        field = ReplaceSQL(")", field)
        field = ReplaceSQL(",", field)
        field = ReplaceSQL("''", field)
        field = ReplaceSQL("*", field)
        field = ReplaceSQL("-", field)
        field = ReplaceSQL(".", field)
        field = ReplaceSQL("""", field)
        Sql = "SELECT DISTINCT SProductName, " & field & " SProductNameTrim  "
        Sql &= " from off_pp.dbo.DetailedPurchasing "
        Sql &= " WHERE isnull(SProductName,'') <> '' "
        Sql &= " ORDER BY SProductName ASC"
        cmd = New SqlCommand(Sql, Connection, Transaction)
        If conn.State = ConnectionState.Closed Then conn.Open()
        Dim ListPine As New List(Of clsProductCompare)
        Dim ObjPine As clsProductCompare
        DataRead = cmd.ExecuteReader()
        Try
            If DataRead.HasRows Then
                While DataRead.Read
                    ObjPine = New clsProductCompare
                    ObjPine.ProductNameShow = DataRead.Item("SProductName")
                    ObjPine.SProductNameTrim = DataRead.Item("SProductNameTrim")
                    ListPine.Add(ObjPine)
                End While
            End If
        Catch ex As Exception
            Throw ex
        Finally
            DataRead.Close()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
        Return ListPine
    End Function
    Private Function Matching(ByVal PimName As String, ByVal PineName As String) As String()
        Dim output(1) As String
        output(0) = "0"
        output(1) = ""
        Dim FoundChar As Integer = 0
        Dim PimNameChar As String = "", PineNameChar As String = ""
        Dim PineNameLoop As String = PineName
        For i As Integer = 0 To PimName.Length - 1
            PimNameChar = PimName.Substring(i, 1)

            For j As Integer = 0 To PineNameLoop.Length - 1
                PineNameChar = PineNameLoop.Substring(j, 1)
                If PimNameChar = PineNameChar Then
                    PineNameLoop = PineNameLoop.Substring(j + 1, _
                                                          (PineNameLoop.Length - (j + 1)) _
                                                          )
                    FoundChar += 1
                    GoTo OutLoop
                End If
            Next

OutLoop:


        Next

        output(0) = FoundChar
        output(1) = PineName

        Return output
    End Function

    Public Sub UpdateSameStatus(ByVal BatchSQL As String)
        Try
            Dim cSQL As String = ""
            cSQL = BatchSQL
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

    Public Function ReplaceSQL(ByVal _Char As String, ByVal field As String) As String
        Dim output As String = ""
        output = "REPLACE("
        output &= field
        output &= ", '" & _Char & "','')"
        Return output
    End Function

   

    Private Class clsProductCompare
        Private _ProductID As String
        Property ProductID() As String
            Get
                Return _ProductID
            End Get
            Set(ByVal value As String)
                _ProductID = value
            End Set
        End Property
        Private _ProductNameShow As String
        Property ProductNameShow() As String
            Get
                Return _ProductNameShow
            End Get
            Set(ByVal value As String)
                _ProductNameShow = value
            End Set
        End Property
        Private _ProductNameTrim As String
        Property ProductNameTrim() As String
            Get
                Return _ProductNameTrim
            End Get
            Set(ByVal value As String)
                _ProductNameTrim = value
            End Set
        End Property
        Private _SProductNameTrim As String
        Public Property SProductNameTrim() As String
            Get
                Return _SProductNameTrim
            End Get
            Set(ByVal value As String)
                _SProductNameTrim = value
            End Set
        End Property


        Private _IsSamePIM As Boolean
        Public Property IsSamePIM() As Boolean
            Get
                Return _IsSamePIM
            End Get
            Set(ByVal value As Boolean)
                _IsSamePIM = value
            End Set
        End Property

    End Class
    Private Class clsPercentMax
        Private _Percent As Double
        Property Percent() As Double
            Get
                Return _Percent
            End Get
            Set(ByVal value As Double)
                _Percent = value
            End Set
        End Property
        Private _SProductNameShow As String
        Property SProductNameShow() As String
            Get
                Return _SProductNameShow
            End Get
            Set(ByVal value As String)
                _SProductNameShow = value
            End Set
        End Property
        Private _SProductNameTrim As String
        Public Property SProductNameTrim() As String
            Get
                Return _SProductNameTrim
            End Get
            Set(ByVal value As String)
                _SProductNameTrim = value
            End Set
        End Property
        Private _IsSamePIM As Boolean
        Public Property IsSamePIM() As Boolean
            Get
                Return _IsSamePIM
            End Get
            Set(ByVal value As Boolean)
                _IsSamePIM = value
            End Set
        End Property
    End Class
#End Region
End Class
