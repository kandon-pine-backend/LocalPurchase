Imports System.Data.SqlClient


Public Class clsStore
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


    'Private _poCompany As String
    'Public Property poCompany() As String
    '    Get
    '        Return _poCompany
    '    End Get
    '    Set(ByVal value As String)
    '        _poCompany = value
    '    End Set
    'End Property
    Private _CompanyID As Integer
    Public Property CompanyID() As Integer
        Get
            Return _CompanyID
        End Get
        Set(ByVal value As Integer)
            _CompanyID = value
        End Set
    End Property


    Public Sub New(ByVal Connection As SqlConnection, ByVal ComID As Integer)
        conn = Connection
        'CompanyID = 5 PINE ,6 PINE MET ,7 PIM
        CompanyID = ComID
    End Sub

    Public Sub New(ByVal Connection As SqlConnection, ByVal Transaction As SqlTransaction, ByVal ComID As Integer)
        conn = Connection
        trn = Transaction
        CompanyID = ComID
    End Sub
    Dim Select_Receive As String = "SELECT * FROM ( SELECT R.ReceiveID AS DocID " & _
                                    "					,R.ReceiveID AS DocNo" & _
                                    "					,PO.PurchaseID " & _
                                    "					,PO.RevisionID " & _
                                    "					,PO.[No] " & _
                                    "					,RDetail.ItemNo  " & _
                                    "					,R.ReceiveDate  AS DocDate" & _
                                    "					,RDetail.ProductID  " & _
                                    "					,PO.SProductName AS ProductName" & _
                                    "					,P.ProductNameShow  " & _
                                    "					,PO.Unit " & _
                                    "					,RDetail.LotID " & _
                                    "					,RDetail.WHID " & _
                                    "					,RDetail.Quantity AS WHQty " & _
                                    "					,STO.LocationID	" & _
                                    "					,abs(STO.Quantity) AS LocationQty " & _
                                    "					,STO.UpdateStock " & _
                                    "                   ,STO.Note " & _
                                    "                   ,'2P' Cluster" & _
                                    "                   ,STO.ReceiveBy " & _
                                    " FROM PurchaseReceive AS R " & _
                                    " INNER JOIN PurchaseReceiveDetail AS RDetail  " & _
                                    " ON R.ReceiveID = RDetail.ReceiveID  " & _
                                    " LEFT JOIN Products AS P  " & _
                                    " ON RDetail.ProductID = P.ProductID  " & _
                                    " LEFT JOIN (SELECT DISTINCT PurchaseID,RevisionID, [No],SProductName,Unit FROM DetailedPurchasing) AS PO  " & _
                                    " ON R.PurchaseID = PO.PurchaseID AND R.RevisionID = PO.RevisionID AND RDetail.ItemNo = PO.[No]  " & _
                                    " LEFT JOIN (SELECT  Store.UpdateStock,Store.DocID,Store.Cluster,Store.ReceiveBy ,ItemNo,LotID,WHID,LocationID,Quantity,Note  " & _
                                    "			 FROM Store INNER JOIN StoreDetail ON Store.DocID = StoreDetail.DocID AND Store.Cluster = StoreDetail.Cluster WHERE Store.Cluster = '2P' " & _
                                    "		    ) AS STO  " & _
                                    " ON  RDetail.ReceiveID	= STO.DocID    " & _
                                    " AND RDetail.LotID		= STO.LotID    " & _
                                    " AND RDetail.ItemNo	= STO.ItemNo    " & _
                                    " AND RDetail.WHID		= STO.WHID    " & _
                                    " WHERE R.UpdateStock = 1) AS R "
    Dim Select_Withdraw As String = "SELECT * FROM ( SELECT     W.WDID  AS DocID " & _
                                    "			            ,   W.WDNO  AS DocNo" & _
                                    "			            ,   W.WDDate  AS DocDate" & _
                                    "                       ,   0 ItemNo " & _
                                    "			            ,   WD.ProductID " & _
                                    "			            ,   (P.ProductName + '<br/>' + isnull(WD.Note,'')) AS ProductName  " & _
                                    "					    ,   P.ProductNameShow  " & _
                                    "			            ,   WD.Unit " & _
                                    "			            ,   WD.LotID " & _
                                    "			            ,   W.WHID " & _
                                    "			            ,   WD.Quantity AS WHQty " & _
                                    "			            ,   STO.LocationID " & _
                                    "			            ,   abs(STO.Quantity) AS LocationQty " & _
                                    "			            ,   STO.UpdateStock " & _
                                    "                       ,   STO.Note " & _
                                    "                       ,   '3W' Cluster" & _
                                    "                       ,   STO.ReceiveBy " & _
                                    " FROM        StockWithdrawal AS W INNER JOIN " & _
                                    "             StockWithdrawalDetail AS WD ON W.WDID = WD.WDID" & _
                                    " LEFT OUTER JOIN Products P ON WD.ProductID = P.ProductID " & _
                                    " LEFT JOIN (SELECT  Store.UpdateStock,Store.DocID,Store.Cluster,Store.ReceiveBy ,ItemNo,LotID,WHID,LocationID,Quantity,Note  " & _
                                    "			 FROM Store INNER JOIN StoreDetail ON Store.DocID = StoreDetail.DocID AND Store.Cluster = StoreDetail.Cluster WHERE Store.Cluster = '3W' " & _
                                    "		    ) AS STO  " & _
                                    " ON  WD.WDID		= STO.DocID " & _
                                    " AND WD.LotID		= STO.LotID " & _
                                    " AND W.WHID		= STO.WHID " & _
                                    " WHERE W.UpdateStock = 1) AS W "

    Dim Select_Return As String = "SELECT * FROM ( SELECT SR.STRID AS DocID" & _
                                    "			        , SR.STRNO  AS DocNo" & _
                                    "			        , SR.ReturnDate  AS DocDate" & _
                                    "                   , SRD.Item AS ItemNo " & _
                                    "			        , SRD.ProductID " & _
                                    "			        , SRD.ProductName " & _
                                    "					, P.ProductNameShow  " & _
                                    "			        , SRD.Unit " & _
                                    "			        , SRD.LotID " & _
                                    "			        , SRD.WHID " & _
                                    "			        , SRD.Quantity AS WHQty " & _
                                    "			        , STO.LocationID " & _
                                    "			        , abs(STO.Quantity) AS LocationQty " & _
                                    "			        , STO.UpdateStock " & _
                                    "                   , STO.Note " & _
                                    "                   , '2T' Cluster" & _
                                    "                   , STO.ReceiveBy " & _
                                    " FROM        StockReturn AS SR INNER JOIN " & _
                                    "             StockReturnDetail AS SRD ON SR.STRID = SRD.STRID " & _
                                    " LEFT JOIN Products AS P  " & _
                                    " ON SRD.ProductID = P.ProductID  " & _
                                    " LEFT JOIN (SELECT  Store.UpdateStock,Store.DocID,Store.Cluster,Store.ReceiveBy ,ItemNo,LotID,WHID,LocationID,Quantity,Note  " & _
                                    "			 FROM Store INNER JOIN StoreDetail ON Store.DocID = StoreDetail.DocID AND Store.Cluster = StoreDetail.Cluster WHERE Store.Cluster = '2T' " & _
                                    "		    ) AS STO  " & _
                                    " ON   SR.STRID	    = STO.DocID " & _
                                    " AND SRD.LotID		= STO.LotID " & _
                                    " AND SRD.WHID		= STO.WHID " & _
                                    " WHERE SR.UpdateStock = 1) AS RT "
    'SELECT                 T.TransferID, T.FromTransferDate, T.FromCompany, T.FromWHID, T.FromUserName, T.FromEditDate, T.FromUpdateStock, T.ToTransferDate, T.ToCompany, 
    '                       T.ToWHID, T.ToUserName, T.ToEditDate, T.ToUpdateStock, TD.TransferID AS Expr1, TD.ItemNo, TD.FromProductID, TD.FromProductName, 
    '                       TD.FromLotID, TD.FromLotSupplier, TD.FromLotShipment, TD.FromQuantity, TD.FromUnit, TD.FromUnitCost, TD.FromUnitCostBaht, TD.FromMUnit, 
    '                       TD.FromMFGDate, TD.FromPurchaseID, TD.FromDateOrder, TD.ToLotID
    'FROM off_StockTransfer AS T LEFT OUTER JOIN off_StockTransferDetail AS TD 
    '                       ON T.TransferID = TD.TransferID
    Dim Select_TransferOut As String = "SELECT * FROM ( SELECT T.TransferID  AS DocID " & _
                                "			            , T.TransferID  AS DocNo " & _
                                "			            , T.FromTransferDate  AS DocDate " & _
                                "                       , TD.ItemNo " & _
                                "			            , TD.FromProductID AS ProductID " & _
                                "			            , TD.FromProductName AS ProductName " & _
                                "					    , P.ProductNameShow  " & _
                                "			            , TD.FromUnit AS Unit " & _
                                "			            , TD.FromLotID AS LotID" & _
                                "			            , T.FromWHID AS WHID " & _
                                "			            , TD.FromQuantity  AS WHQty " & _
                                "			            , STO.LocationID " & _
                                "			            , abs(STO.Quantity) AS LocationQty " & _
                                "			            , STO.UpdateStock " & _
                                "                       , STO.Note " & _
                                "                       , '3F' Cluster" & _
                                "                       , STO.ReceiveBy " & _
                                " FROM Ent_db.dbo.off_StockTransfer AS T INNER JOIN " & _
                                "      Ent_db.dbo.off_StockTransferDetail AS TD ON T.TransferID = TD.TransferID  " & _
                                "             " & _
                                " LEFT JOIN Products AS P  " & _
                                " ON TD.FromProductID = P.ProductID  " & _
                                " LEFT JOIN (SELECT  Store.UpdateStock,Store.DocID,Store.Cluster,Store.ReceiveBy ,ItemNo,LotID,WHID,LocationID,Quantity,Note  " & _
                                "			 FROM Store INNER JOIN StoreDetail ON Store.DocID = StoreDetail.DocID AND Store.Cluster = StoreDetail.Cluster WHERE Store.Cluster = '3F' " & _
                                "		    ) AS STO  " & _
                                " ON  T.TransferID	    = STO.DocID " & _
                                " AND TD.FromLotID		= STO.LotID " & _
                                " AND T.FromWHID	    = STO.WHID " & _
                                " WHERE T.FromUpdateStock   = 1 " & _
                                "   AND T.FromCompanyID       = {0} " & _
                                " ) AS TFOUT "

    Dim Select_TransferIn As String = "SELECT * FROM ( SELECT T.TransferID  AS DocID " & _
                                    "			            , T.TransferID  AS DocNo " & _
                                    "			            , T.ToTransferDate  AS DocDate " & _
                                    "                       , TD.ItemNo " & _
                                    "			            , TD.FromProductID  AS ProductID " & _
                                    "			            , TD.FromProductName AS ProductName " & _
                                    "					    , P.ProductNameShow  " & _
                                    "			            , TD.FromUnit AS Unit  " & _
                                    "			            , TD.ToLotID AS LotID " & _
                                    "			            , T.ToWHID AS WHID " & _
                                    "			            , TD.FromQuantity  AS WHQty " & _
                                    "			            , STO.LocationID " & _
                                    "			            , abs(STO.Quantity) AS LocationQty " & _
                                    "			            , STO.UpdateStock " & _
                                    "                       , STO.Note " & _
                                    "                       , '2F' Cluster" & _
                                    "                       , STO.ReceiveBy " & _
                                    " FROM Ent_db.dbo.off_StockTransfer AS T INNER JOIN " & _
                                    "      Ent_db.dbo.off_StockTransferDetail AS TD ON T.TransferID = TD.TransferID " & _
                                    "             " & _
                                    " LEFT JOIN Products AS P  " & _
                                    " ON TD.FromProductID = P.ProductID  " & _
                                    " LEFT JOIN (SELECT  Store.UpdateStock,Store.DocID,Store.Cluster,Store.ReceiveBy ,ItemNo,LotID,WHID,LocationID,Quantity,Note  " & _
                                    "			 FROM Store INNER JOIN StoreDetail ON Store.DocID = StoreDetail.DocID AND Store.Cluster = StoreDetail.Cluster WHERE Store.Cluster = '2F' " & _
                                    "		    ) AS STO  " & _
                                    " ON  T.TransferID	    = STO.DocID " & _
                                    " AND TD.ToLotID		= STO.LotID " & _
                                    " AND T.ToWHID		    = STO.WHID " & _
                                    " WHERE T.ToUpdateStock = 1 " & _
                                    "   AND T.ToCompanyID     = {0} " & _
                                    " ) AS TFIN "

    Dim Select_Adjust1AOut As String = "SELECT * FROM (  SELECT  SA.ID  AS DocID" & _
                                        "			,	SA.ID           AS DocNo" & _
                                        "			,	SA.DateAdjust   AS DocDate" & _
                                        "			,	0 ItemNo" & _
                                        "			,	SA.ProductID" & _
                                        "			,	P.ProductName" & _
                                        "			,   P.ProductNameShow  " & _
                                        "			,	SA.Unit			" & _
                                        "			,	SA.LotID" & _
                                        "			,	SA.WHID" & _
                                        "           ,	abs(SA.Quantity)    AS WHQty " & _
                                        "			,	STO.LocationID " & _
                                        "			,	abs(STO.Quantity)        AS LocationQty " & _
                                        "           ,	STO.UpdateStock " & _
                                        "           ,	STO.Note " & _
                                        "           ,	'1AO' Cluster" & _
                                        "           ,	STO.ReceiveBy" & _
                                        " FROM        StockAdjustment SA" & _
                                        "			LEFT OUTER JOIN Products P ON SA.ProductID = P.ProductID" & _
                                        "            LEFT JOIN (SELECT  Store.UpdateStock,Store.DocID,Store.Cluster,Store.ReceiveBy ,ItemNo,LotID,WHID,LocationID,Quantity,Note  " & _
                                        "                       FROM Store INNER JOIN StoreDetail ON Store.DocID = StoreDetail.DocID AND Store.Cluster = StoreDetail.Cluster " & _
                                        "                       WHERE Store.Cluster = '1AO' ) AS STO " & _
                                        "                                     ON  SA.ID			= STO.DocID " & _
                                        "                                     AND SA.LotID		= STO.LotID " & _
                                        "                                     AND SA.WHID		= STO.WHID " & _
                                        " WHERE SA.Approve = 1  AND SA.toTransmute = 0 AND SA.Quantity < 0 ) AS AJOUT "

    Dim Select_Adjust1AIn As String = "SELECT * FROM (  SELECT  SA.ID   AS DocID" & _
                                        "			,	SA.ID           AS DocNo" & _
                                        "			,	SA.DateAdjust   AS DocDate" & _
                                        "			,	0 ItemNo" & _
                                        "			,	SA.ProductID" & _
                                        "			,	P.ProductName" & _
                                        "			,   P.ProductNameShow  " & _
                                        "			,	SA.Unit			" & _
                                        "			,	SA.LotID" & _
                                        "			,	SA.WHID" & _
                                        "           ,	SA.Quantity AS WHQty " & _
                                        "			,	STO.LocationID " & _
                                        "			,	abs(STO.Quantity) AS LocationQty " & _
                                        "           ,	STO.UpdateStock " & _
                                        "           ,	STO.Note " & _
                                        "           ,	'1AI' Cluster" & _
                                        "           ,	STO.ReceiveBy" & _
                                        " FROM        StockAdjustment SA" & _
                                        "			LEFT OUTER JOIN Products P ON SA.ProductID = P.ProductID" & _
                                        "           LEFT JOIN (SELECT  Store.UpdateStock,Store.DocID,Store.Cluster,Store.ReceiveBy ,ItemNo,LotID,WHID,LocationID,Quantity,Note  " & _
                                        "                       FROM Store INNER JOIN StoreDetail ON Store.DocID = StoreDetail.DocID AND Store.Cluster = StoreDetail.Cluster " & _
                                        "                       WHERE Store.Cluster = '1AI' ) AS STO                        " & _
                                        "                                     ON  SA.ID		    = STO.DocID " & _
                                        "                                     AND SA.LotID		= STO.LotID " & _
                                        "                                     AND SA.WHID		= STO.WHID " & _
                                        " WHERE SA.Approve = 1  AND SA.toTransmute = 0 AND SA.Quantity > 0 ) AS AJIN "

    Dim Select_Adjust1AT As String = "SELECT * FROM (  SELECT SA.ID   AS DocID" & _
                                    "			,	SA.ID            AS DocNo" & _
                                    "			,	SA.DateAdjust	 AS DocDate" & _
                                    "			,	0 ItemNo" & _
                                    "			,	SA.ProductID	AS ProductID" & _
                                    "			,	P.ProductName" & _
                                    "			,   P.ProductNameShow  " & _
                                    "			,	SA.Unit		    AS Unit" & _
                                    "			,	SA.LotID		AS LotID" & _
                                    "			,	SA.WHID		    AS WHID" & _
                                    "			,	abs(SA.Quantity)	    AS WHQty" & _
                                    "			,	STO.LocationID" & _
                                    "			,	abs(STO.Quantity)	AS LocationQty" & _
                                    "           ,	STO.UpdateStock " & _
                                    "           ,	STO.Note" & _
                                    "           ,	'1AT' Cluster" & _
                                    "           ,	STO.ReceiveBy" & _
                                    " FROM        StockAdjustment SA" & _
                                    "			LEFT OUTER JOIN Products P ON SA.ProductID = P.ProductID" & _
                                    "           LEFT JOIN (SELECT  Store.UpdateStock,Store.DocID,Store.Cluster,Store.ReceiveBy ,ItemNo,LotID,WHID,LocationID,Quantity,Note" & _
                                    "                       FROM Store INNER JOIN StoreDetail ON Store.DocID = StoreDetail.DocID AND Store.Cluster = StoreDetail.Cluster" & _
                                    "                       WHERE Store.Cluster = '1AT' ) AS STO                         " & _
                                    "                                     ON  SA.ID			= STO.DocID " & _
                                    "                                     AND SA.LotID		= STO.LotID " & _
                                    "                                     AND SA.WHID		= STO.WHID  " & _
                                    " WHERE SA.Approve = 1  AND SA.toTransmute = 1 AND SA.Quantity < 0 ) AS AJOUT "

    Dim Select_Adjust3AT As String = "SELECT * FROM (  SELECT SA.ID   AS DocID" & _
                                    "			,	SA.ID            AS DocNo" & _
                                    "			,	SA.DateAdjust	 AS DocDate" & _
                                    "			,	0 ItemNo" & _
                                    "			,	SA.toProductID	AS ProductID" & _
                                    "			,	P.ProductName" & _
                                    "			,   P.ProductNameShow  " & _
                                    "			,	SA.toUnit		AS Unit" & _
                                    "			,	SA.toLotID		AS LotID" & _
                                    "			,	SA.toWHID		AS WHID" & _
                                    "			,	SA.toQuantity	AS WHQty" & _
                                    "			,	STO.LocationID" & _
                                    "			,	abs(STO.Quantity)	AS LocationQty" & _
                                    "           ,	STO.UpdateStock " & _
                                    "           ,	STO.Note" & _
                                    "           ,	'3AT' Cluster" & _
                                    "           ,	STO.ReceiveBy" & _
                                    " FROM        StockAdjustment SA" & _
                                    "			LEFT OUTER JOIN Products P ON SA.toProductID = P.ProductID" & _
                                    "           LEFT JOIN (SELECT  Store.UpdateStock,Store.DocID,Store.Cluster,Store.ReceiveBy ,ItemNo,LotID,WHID,LocationID,Quantity,Note" & _
                                    "                       FROM Store INNER JOIN StoreDetail ON Store.DocID = StoreDetail.DocID AND Store.Cluster = StoreDetail.Cluster" & _
                                    "                       WHERE Store.Cluster = '3AT' ) AS STO                         " & _
                                    "                                     ON  SA.ID			= STO.DocID " & _
                                    "                                     AND SA.toLotID	= STO.LotID " & _
                                    "                                     AND SA.toWHID		= STO.WHID  " & _
                                    " WHERE SA.Approve = 1  AND SA.toTransmute = 1 AND SA.toQuantity > 0) AS AJIN "


    Dim Select_MT As String = "SELECT * FROM (SELECT " & _
    "						 convert(int,replace( replace(PS.RepairID,'R',''),'/','') ) AS DocID  " & _
    "						 ,PS.RepairID  AS DocNo " & _
    "						 ,PS.DateInStock as DocDate " & _
    "						 ,PS.[No] AS ItemNo" & _
    "						 ,PS.ProductID" & _
    "						 ,PS.ProductName" & _
    "						 ,P.ProductNameShow" & _
    "						 ,PS.Unit" & _
    "						 ,PS.LotID" & _
    "						 ,PS.WHID" & _
    "						 ,PS.Quantity  AS WHQty" & _
    "						 ,STO.LocationID" & _
    "						 ,abs(STO.Quantity) AS LocationQty" & _
    "						 ,STO.UpdateStock" & _
    "						 ,STO.Note" & _
    "						 ,'2E' Cluster" & _
    "						 ,STO.ReceiveBy" & _
                "            FROM maintenance.dbo.PostStock PS LEFT JOIN Products AS P" & _
    "						 ON PS.ProductID = P.ProductID" & _
    "							 LEFT JOIN (SELECT" & _
    "                                       Store.UpdateStock,Store.DocID,Store.Cluster,Store.ReceiveBy ,ItemNo,LotID,WHID,LocationID,Quantity,Note" & _
                "                    		FROM Store INNER JOIN StoreDetail ON Store.DocID = StoreDetail.DocID AND" & _
                "                           Store.Cluster = StoreDetail.Cluster WHERE Store.Cluster = '2E'" & _
                "                     		) AS STO" & _
                "						 ON  convert(int,replace( replace(PS.RepairID,'R',''),'/','') ) = STO.DocID" & _
                "						 AND PS.LotID		= STO.LotID" & _
                "						 AND PS.WHID		= STO.WHID" & _
                "               WHERE	 PS.UpdateStock = 1 " & _
                "					 AND PS.RepairCluster = {0} " & _
     "                      ) AS MT"



    Dim Select_Store As String = "SELECT * FROM Store "
    Dim Select_StoreDetail As String = "SELECT * FROM StoreDetail "
#Region " ข้อมูลที่มาจากหลายๆ โปรแกรม "
    Public Function GetList(ByVal ConditionField As String, ByVal ConditionVal As String, ByVal StartDate As String, ByVal EndDate As String, ByVal WHID As String, ByVal OnlyPending As Boolean) As DataTable
        Dim ShelfDT As DataTable = GetBlankShelfManagement()
        Dim dt As New DataTable
        Dim _Where As String = ""
        If OnlyPending Then
            _Where &= " WHERE (UpdateStock <> 1 OR UpdateStock IS NULL) "
            _Where &= "   AND  DocDate >='" & StartDate & "'" 'ต้องมีวันที่ ด้วยเนื่องจาก เพื่อให้ค้นหา งานค้าง ให้แคบขึ้น ไม่เอาของเก่า ก่อนทำระบบมาแสดงด้วย
            If WHID <> "" Then
                _Where &= " AND  WHID IN (" & WHID & ")"
            End If
        Else
            If ConditionField <> "" And ConditionVal <> "" Then
                _Where &= " WHERE "
                _Where &= "       " & ConditionField & " LIKE '" & ConditionVal & "'"
            Else
                _Where &= " WHERE "
                _Where &= "  DocDate >='" & StartDate & "' AND DocDate <='" & EndDate & "' "
                If WHID <> "" Then
                    _Where &= " AND  WHID IN (" & WHID & ")"
                End If
            End If
        End If

        dt = GetDT(Select_Receive & _Where)
        If dt.Rows.Count > 0 Then
            ShelfDT.Merge(dt)
        End If
        dt = GetDT(Select_Withdraw & _Where)
        If dt.Rows.Count > 0 Then
            ShelfDT.Merge(dt)
        End If
        dt = GetDT(Select_Return & _Where)
        If dt.Rows.Count > 0 Then
            ShelfDT.Merge(dt)
        End If
        'สำหรับบ ระบบ Transfer เป็นระบบกลาง อยู่ที่ Ent_db.dbo. ต้อมีการ Where ด้วย Staion = 'PIM' 'PP ' 'PM ' (เพื่อจะได้แสดงข้อมูลเฉพาะที่เว็บนั้นๆ )
        dt = GetDT(String.Format(Select_TransferOut, CompanyID) & _Where)
        If dt.Rows.Count > 0 Then
            ShelfDT.Merge(dt)
        End If
        dt = GetDT(String.Format(Select_TransferIn, CompanyID) & _Where)
        If dt.Rows.Count > 0 Then
            ShelfDT.Merge(dt)
        End If

        dt = GetDT(Select_Adjust1AOut & _Where)
        If dt.Rows.Count > 0 Then
            ShelfDT.Merge(dt)
        End If
        dt = GetDT(Select_Adjust1AIn & _Where)
        If dt.Rows.Count > 0 Then
            ShelfDT.Merge(dt)
        End If
        dt = GetDT(Select_Adjust1AT & _Where)
        If dt.Rows.Count > 0 Then
            ShelfDT.Merge(dt)
        End If
        dt = GetDT(Select_Adjust3AT & _Where)
        If dt.Rows.Count > 0 Then
            ShelfDT.Merge(dt)
        End If
        'สำหรับบ ระบบ Mantanance เป็นระบบกลาง อยู่ที่ Mantanance.dbo. ต้อมีการ Where ด้วย CompanyID = 5:PINE,6:PM,7:PIM (เพื่อจะได้แสดงข้อมูลเฉพาะที่เว็บนั้นๆ )
        dt = GetDT(String.Format(Select_MT, CompanyID) & _Where)
        If dt.Rows.Count > 0 Then
            ShelfDT.Merge(dt)
        End If
        '************************************************
        Return ShelfDT
    End Function

    Public Function GetByDocID(ByVal DocID As String, ByVal Cluster As String) As DataTable
        Dim dt As New DataTable
        dt = GetDT(getSelect_ByCluster(Cluster) & " WHERE DocID = " & DocID)
        Return dt
    End Function

    Public Function GetStoreByDocID(ByVal DocID As String) As DataTable
        Dim cSQL As String = ""
        Dim dt As New DataTable
        cSQL = Select_Store & " WHERE DocID IN (" & DocID & ")"
        Dim adapter As New SqlDataAdapter(cSQL, conn)
        adapter.Fill(dt)
        Return dt
    End Function
    Public Function GetStore(ByVal DocID As String, ByVal Cluster As String) As DataTable
        Dim cSQL As String = ""
        Dim dt As New DataTable
        cSQL = Select_Store & " WHERE DocID = " & DocID & " AND Cluster = '" & Cluster & "'"
        Dim adapter As New SqlDataAdapter(cSQL, conn)
        adapter.Fill(dt)
        Return dt
    End Function
    Public Function GetStoreDetail(ByVal DocID As String, ByVal Cluster As String) As DataTable
        Dim cSQL As String = ""
        Dim dt As New DataTable
        cSQL = Select_StoreDetail & " WHERE DocID = " & DocID & " AND Cluster = '" & Cluster & "'"
        Dim adapter As New SqlDataAdapter(cSQL, conn)
        adapter.Fill(dt)
        Return dt
    End Function

    Public Function GetCompareQty(ByVal DocID As String, ByVal Cluster As String) As DataTable
        Dim cSQL As String = ""
        Dim dt As New DataTable
        cSQL = " SELECT STO.DocID, STO.Cluster, STO.LotID, STO.WHID, STO.LocationID, "
        cSQL &= "       abs(STO.Quantity) AS StoreQty, Loc.Quantity AS LotLocationQty"
        cSQL &= " FROM StoreDetail AS STO LEFT OUTER JOIN LotLocation AS Loc"
        cSQL &= "   ON STO.LotID = Loc.LotID AND STO.WHID = Loc.WHID AND STO.LocationID = Loc.LocationID "
        cSQL &= " WHERE STO.DocID = " & DocID & " AND STO.Cluster = '" & Cluster & "' "
        Dim adapter As New SqlDataAdapter(cSQL, conn)
        adapter.Fill(dt)
        Return dt
    End Function

    Public Function GetDT(ByVal cSQL As String) As DataTable
        Dim dr As DataRow
        Dim DataRead As System.Data.SqlClient.SqlDataReader
        Dim ShelfDT As DataTable = GetBlankShelfManagement()
        Dim cmd As New SqlCommand(cSQL, Connection, Transaction)
        If conn.State = ConnectionState.Closed Then conn.Open()
        Dim ClusterIncreDecre As String = "", _DocID As String = "", _DocNo As String = ""

        DataRead = cmd.ExecuteReader()
        Try
            If DataRead.HasRows Then
                While DataRead.Read
                    dr = ShelfDT.NewRow
                    dr("DocID") = DataRead.Item("DocID")
                    dr("DocNo") = DataRead.Item("DocNo")
                    dr("DocDate") = CDate(DataRead.Item("DocDate")).ToString("dd MMM yyyy")
                    dr("Cluster") = DataRead.Item("Cluster")
                    dr("ProductID") = DataRead.Item("ProductID")
                    dr("ProductName") = DataRead.Item("ProductName")
                    dr("ProductNameShow") = DataRead.Item("ProductNameShow")
                    dr("ItemNo") = DataRead.Item("ItemNo")
                    dr("Unit") = DataRead.Item("Unit")
                    dr("LotID") = DataRead.Item("LotID")
                    dr("WHID") = DataRead.Item("WHID")
                    dr("WHQty") = DataRead.Item("WHQty")
                    dr("LocationID") = DataRead.Item("LocationID")
                    dr("LocationQty") = DataRead.Item("LocationQty")
                    dr("UpdateStock") = DataRead.Item("UpdateStock")
                    dr("Note") = DataRead.Item("Note")
                    dr("ReceiveBy") = DataRead.Item("ReceiveBy")

                    ClusterIncreDecre = getIncrease_Decrease_ByCluster(dr("Cluster").ToString)
                    If ClusterIncreDecre = "" Then : Return GetBlankShelfManagement() : End If

                    If ClusterIncreDecre = "+" Then
                        dr("WHQtyIN") = DataRead.Item("WHQty")
                        dr("WHQtyOut") = DBNull.Value
                    ElseIf ClusterIncreDecre = "-" Then
                        dr("WHQtyIN") = DBNull.Value
                        dr("WHQtyOut") = DataRead.Item("WHQty")
                    End If

                    _DocID = dr("DocID").ToString
                    _DocNo = dr("DocNo").ToString
                    If dr("Cluster") = "2P" Then
                        _DocID = DataRead.Item("PurchaseID").ToString & "&RID=" & DataRead.Item("RevisionID").ToString
                        _DocNo = dr("DocID").ToString & "(PO:" & DataRead.Item("PurchaseID") & ")"
                    End If
                    dr("DocLink") = getLink_ByCluster( _
                                            dr("Cluster").ToString, _
                                            _DocID, _
                                            _DocNo, _
                                            "" _
                                            )

                    ShelfDT.Rows.Add(dr)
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
        Return ShelfDT
    End Function



    Public Shared Function GetBlankShelfManagement() As DataTable
        Dim dt As DataTable = New DataTable
        With dt
            .Columns.Add(New DataColumn("DocID", Type.GetType("System.Int32")))
            .Columns.Add(New DataColumn("DocNo", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("DocLink", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("DocDate", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("Cluster", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("ProductID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("ProductName", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("ProductNameShow", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("ItemNo", Type.GetType("System.Int32")))
            .Columns.Add(New DataColumn("Unit", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("LotID", Type.GetType("System.Int32")))
            .Columns.Add(New DataColumn("WHID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("WHQty", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("WHQtyIN", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("WHQtyOut", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("LocationID", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("LocationQty", Type.GetType("System.Double")))
            .Columns.Add(New DataColumn("StoreID", Type.GetType("System.Int32")))
            .Columns.Add(New DataColumn("UpdateStock", Type.GetType("System.Boolean")))
            .Columns.Add(New DataColumn("Note", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("ReceiveBy", Type.GetType("System.String")))
        End With
        Return dt
    End Function
#End Region

#Region " SELECT "
    Public Function GetUpdateStock(ByVal DocID As Integer, ByVal Cluster As String) As Boolean
        Try
            Dim cSQL As String = "SELECT  UpdateStock  FROM Store WHERE DocID = " & DocID & " AND Cluster = '" & Cluster & "'"
            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As Boolean = False
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj IsNot DBNull.Value Then
                result = obj
            End If
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function
    Public Function GetExistData(ByVal DocID As Integer, ByVal Cluster As String) As Boolean
        Try
            Dim cSQL As String = "SELECT  DocID  FROM Store WHERE DocID = " & DocID & " AND Cluster = '" & Cluster & "'"
            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            Dim result As Integer = -1
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj IsNot DBNull.Value Then
                result = obj
            End If
            If result > 0 Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function
    Public Function GetStockSummary(ByVal LevelProductID As String, ByVal ProductName As String, ByVal WHID As String, ByVal LocationID As String, ByVal DocDate As String, ByVal LowerStockMin As Boolean, ByVal LowerStockMax As Boolean, ByVal PostToPR As Boolean, _
                                    Optional ByVal ProductNotIN As String = "", Optional ByVal ProductIN As String = "", Optional ByVal ShowLotID As Boolean = False)
        Dim cSQL As String = ""

        Dim myLotID As String = IIf(ShowLotID, ",SD.LotID ,L.DateInStock, L.Unit AS LotUnit ", "") 'ถ้าต้องการ SUM แยกตาม LotID
        Dim myLotIDGroupBy As String = IIf(ShowLotID, ",SD.LotID ,L.DateInStock, L.Unit ", "") 'เหมือน myLotID แต่เอาไว้ตอน GroupBY

        cSQL &= " SELECT     SD.ProductID,SD.WHID,SD.LocationID,SUM(SD.Quantity) AS LocQty "
        cSQL &= " 	        ,P.Unit,P.StockMin,P.StockMax,P.ProductNameShow "
        cSQL &= "           ,Cost.UnitCost"
        cSQL &= "           " & myLotID

        If PostToPR = True Then
            cSQL &= "           ,isnull(PR.PRQty,0) AS PRQty"
            cSQL &= "           ,isnull(PO.POQty,0) AS POQty "
        Else
            cSQL &= "           ,0 AS PRQty "
            cSQL &= "           ,0 AS POQty "
        End If

        cSQL &= " FROM      Store S INNER JOIN StoreDetail SD "
        cSQL &= "         ON S.Cluster = SD.Cluster AND S.DocID = SD.DocID"

        cSQL &= "       LEFT JOIN Products P"
        cSQL &= " 		 ON SD.ProductID = P.ProductID "

        cSQL &= "       LEFT JOIN  ("
        'ที่ต้องใช้ UnitCost ไม่ใช่ UnitCostBaht เพราะบางตัว UnitCostBaht เป็น ค่าว่าง และในประเทศ UnitCost คือเงินบาทอยู่แล้ว
        cSQL &= "                       SELECT PAndLot.ProductID,isnull(Lot.UnitCost,0) AS UnitCost FROM "
        cSQL &= "                              ( SELECT ProductID, MAX(LotID) AS LotID  "
        cSQL &= "                                FROM  StoreDetail "
        cSQL &= "                                GROUP BY ProductID "
        cSQL &= "                               ) PAndLot "
        cSQL &= "                       LEFT JOIN Lot ON PAndLot.LotID = Lot.LotID  "
        cSQL &= "                   ) Cost "
        cSQL &= "         ON SD.ProductID = Cost.ProductID "

        If myLotID <> "" Then
            cSQL &= " LEFT JOIN (SELECT LotID, DateInStock ,Unit  FROM  Lot) L ON SD.LotID = L.LotID "
        End If

        If PostToPR = True Then 'จะแสดง จำนวนที่อยู่ในขั้นตอนเปิด PR PO ของแต่ละรายการอะไหล่ เพื่อไปหักลบกับ Max Stock เพื่อให้เหลือจำนวนที่ต้องสั่งซื้อเข้า Stock
            '----- PR ที่ใช้งานอยู่ และยังไม่ได้เปิด PO
            cSQL &= "       LEFT JOIN  ("
            cSQL &= "       SELECT PRD.ProductID,SUM(Quantity) AS PRQty   FROM  PurchaseRequest PR INNER JOIN PurchaseRequestDetail PRD ON PR.PRNO = PRD.PRNO"
            cSQL &= "       WHERE isnull(PRD.PurchaseID,0) = 0 AND PR.Status NOT IN (2,3) AND PRD.isCancel = 0 AND isnull(ProductID,'') <> '' " ' PR.Status 2=NotApprove,3=Delete
            cSQL &= "       GROUP BY ProductID "
            cSQL &= "                   ) PR "
            cSQL &= "       ON SD.ProductID = PR.ProductID "
            '------ PO ที่ใช้งานอยู่ และยังไม่รับเข้า
            cSQL &= "       LEFT JOIN  ("
            cSQL &= "       SELECT  DP.ProductID,SUM(DP.TotalQty) AS POQty "
            cSQL &= "       FROM    Purchasing PP INNER JOIN DetailedPurchasing DP ON PP.PurchaseID = DP.PurchaseID AND PP.RevisionID = DP.RevisionID"
            cSQL &= "       WHERE   PP.CancelPO = 0 AND PP.UpdateStock = 0"
            cSQL &= "       GROUP BY DP.ProductID "
            cSQL &= "                   ) PO "
            cSQL &= "       ON SD.ProductID = PO.ProductID "
        End If

        cSQL &= " WHERE S.DocDate <= '" & DocDate & "' AND S.UpdateStock = 1 "
        If LevelProductID <> "" Then
            cSQL &= "  AND  SD.ProductID LIKE '" & LevelProductID & "%'"
        End If
        If ProductName <> "" Then
            cSQL &= "  AND  P.ProductNameShow LIKE '%" & ProductName & "%' "
        End If
        If WHID <> "" Then
            cSQL &= "  AND  SD.WHID = '" & WHID & "'"
        End If
        If LocationID <> "" Then
            cSQL &= " AND   SD.LocationID = '" & LocationID & "'"
        End If
        If LowerStockMax = True Then
            cSQL &= " AND SD.ProductID IN(    "
            cSQL &= "             SELECT   StoreDetail.ProductID"
            cSQL &= "             FROM     Store INNER JOIN StoreDetail "
            cSQL &= " 					 ON Store.Cluster = StoreDetail.Cluster AND Store.DocID = StoreDetail.DocID"
            cSQL &= "                       LEFT JOIN Products "
            cSQL &= "                    ON StoreDetail.ProductID = Products.ProductID  "
            cSQL &= "             WHERE  Store.DocDate <= '" & DocDate & "' AND Store.UpdateStock = 1"
            cSQL &= "             GROUP BY 	StoreDetail.ProductID  ,Products.StockMax"
            cSQL &= "             HAVING SUM(StoreDetail.Quantity) < isnull(Products.StockMax,0)"
            cSQL &= " 		) "
        End If
        If LowerStockMin = True Then
            cSQL &= " AND SD.ProductID IN(    "
            cSQL &= "             SELECT   StoreDetail.ProductID"
            cSQL &= "             FROM     Store INNER JOIN StoreDetail "
            cSQL &= " 					 ON Store.Cluster = StoreDetail.Cluster AND Store.DocID = StoreDetail.DocID"
            cSQL &= "                       LEFT JOIN Products "
            cSQL &= "                    ON StoreDetail.ProductID = Products.ProductID  "
            cSQL &= "             WHERE  Store.DocDate <= '" & DocDate & "' AND Store.UpdateStock = 1"
            cSQL &= "             GROUP BY 	StoreDetail.ProductID  ,Products.StockMin"
            cSQL &= "             HAVING SUM(StoreDetail.Quantity) < isnull(Products.StockMin,0)"
            cSQL &= " 		) "
        End If
        If ProductNotIN <> "" Then
            cSQL &= " AND  SD.ProductID NOT IN(" & ProductNotIN & ") "
        End If
        If ProductIN <> "" Then
            cSQL &= " AND  SD.ProductID IN(" & ProductIN & ") "
        End If
        cSQL &= " GROUP BY SD.ProductID,SD.WHID,SD.LocationID,P.Unit,P.StockMin,P.StockMax,P.ProductNameShow,Cost.UnitCost "
        cSQL &= myLotIDGroupBy

        If PostToPR = True Then
            cSQL &= ",PR.PRQty,PO.POQty"
        End If

        Dim dt As New DataTable
        Try
            Dim adpter As New SqlDataAdapter(cSQL, conn)
            adpter.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try

        Return dt

    End Function

    Public Function GetStockNotChkStock(ByVal GetTop As Boolean, ByVal _Month As Integer, ByVal _Year As Integer, ByVal _ProductNotIN As String) As DataTable
        Dim LastDateOfMonth As DateTime, LastDateOfMonthStr As String = ""
        Dim StartDateOfMonth As New DateTime(_Year, _Month, 1, 23, 59, 59)
        LastDateOfMonth = StartDateOfMonth.AddMonths(1).AddDays(-1)
        LastDateOfMonthStr = LastDateOfMonth.ToString("dd MMM yyyy HH:mm:ss")
        Dim cSQL As String = ""
        If GetTop Then
            cSQL = "SELECT TOP (1) "
        Else
            cSQL = "SELECT "
        End If
        cSQL &= "             SD.ProductID,SD.WHID,SD.LotID,SD.LocationID ,SUM(SD.Quantity) AS LocQty"
        cSQL &= "			        ,P.Unit,P.StockMin,P.StockMax,P.ProductNameShow"
        cSQL &= "			        ,L.DateInStock ,L.Unit AS LotUnit"
        cSQL &= " FROM         Store AS S INNER JOIN StoreDetail AS SD ON S.Cluster = SD.Cluster AND S.DocID = SD.DocID                      "
        cSQL &= "						LEFT JOIN Products P ON SD.ProductID = P.ProductID"
        cSQL &= "						LEFT JOIN (SELECT LotID, DateInStock,Unit  FROM  Lot) L ON SD.LotID = L.LotID"
        cSQL &= " WHERE		  S.UpdateStock = 1 "
        cSQL &= "		  AND S.DocDate <= '" & LastDateOfMonthStr & "' "
        cSQL &= "		  AND SD.ProductID NOT IN (" & _ProductNotIN & ")"
        cSQL &= " GROUP BY SD.ProductID,SD.WHID,SD.LotID,SD.LocationID,P.Unit,P.StockMin,P.StockMax,P.ProductNameShow,L.DateInStock,L.Unit"
        cSQL &= " HAVING (SUM(SD.Quantity) > 0)"

        Dim dt As New DataTable
        Try
            Dim adpter As New SqlDataAdapter(cSQL, conn)
            adpter.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try

        Return dt
    End Function

    Public Function GetStockBalanceBF(ByVal LevelProductID As String, ByVal ProductName As String, ByVal DocDate As String)
        Dim cSQL As String = ""
        cSQL &= "  SELECT	SD.ProductID ,SUM(SD.Quantity) AS Quantity "
        cSQL &= "         FROM Store S INNER JOIN StoreDetail SD "
        cSQL &= "                   ON S.Cluster = SD.Cluster AND S.DocID = SD.DocID"
        cSQL &= " 			LEFT JOIN Products P"
        cSQL &= "          		    ON SD.ProductID = P.ProductID "
        cSQL &= " WHERE S.DocDate < '" & DocDate & "' AND S.UpdateStock = 1 "
        If LevelProductID <> "" Then
            cSQL &= "  AND  SD.ProductID LIKE '" & LevelProductID & "%'"
        End If
        If ProductName <> "" Then
            '  cSQL &= "  AND ( ProductName LIKE '%" & ProductName & "%'"
            cSQL &= "  AND  P.ProductNameShow LIKE '%" & ProductName & "%' "
        End If

        cSQL &= " GROUP BY  SD.ProductID "



        Dim dt As New DataTable
        Try
            Dim adpter As New SqlDataAdapter(cSQL, conn)
            adpter.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try

        Return dt

    End Function
    Public Function GetStockBalance(ByVal LevelProductID As String, ByVal ProductName As String, ByVal DocDate As String)
        Dim cSQL As String = ""
        cSQL &= "  SELECT	S.DocID ,S.DocDate,S.Cluster ,SD.ProductID ,SUM(SD.Quantity) AS Quantity "
        cSQL &= " 		, PurSup.PurchaseID , PurSup.SupplierName"
        cSQL &= " 		, Lot.LotShipment"
        cSQL &= "       , Lot.UnitCost "
        cSQL &= " 		, P.ProductNameShow"
        cSQL &= "         FROM Store S INNER JOIN StoreDetail SD "
        cSQL &= "                   ON S.Cluster = SD.Cluster AND S.DocID = SD.DocID"
        cSQL &= " 			LEFT JOIN Products P"
        cSQL &= "          		    ON SD.ProductID = P.ProductID "
        cSQL &= " 			LEFT JOIN Lot"
        cSQL &= " 				    ON SD.LotID = Lot.LotID"
        cSQL &= " 			LEFT JOIN (SELECT DISTINCT Pur.PurchaseID, Sup.SupplierName, PurchaseReceive.ReceiveID"
        cSQL &= " 								FROM Purchasing AS Pur INNER JOIN"
        cSQL &= " 									 Supplier AS Sup ON Pur.SupplierID = Sup.SupplierID INNER JOIN"
        cSQL &= " 									 PurchaseReceive ON Pur.PurchaseID = PurchaseReceive.PurchaseID AND Pur.RevisionID = PurchaseReceive.RevisionID) PurSup"
        cSQL &= " 				    ON S.DocID = PurSup.ReceiveID AND S.Cluster = '2P'					"


        cSQL &= " WHERE S.DocDate >= '" & DocDate & "' AND S.UpdateStock = 1 "
        If LevelProductID <> "" Then
            cSQL &= "  AND  SD.ProductID LIKE '" & LevelProductID & "%'"
        End If
        If ProductName <> "" Then
            '  cSQL &= "  AND ( ProductName LIKE '%" & ProductName & "%'"
            cSQL &= "  AND  P.ProductNameShow LIKE '%" & ProductName & "%' "
        End If

        cSQL &= " GROUP BY S.DocID ,S.DocDate,S.Cluster ,SD.ProductID, Lot.LotShipment, Lot.UnitCost, PurSup.PurchaseID, PurSup.SupplierName,P.ProductNameShow"



        Dim dt As New DataTable
        Try
            Dim adpter As New SqlDataAdapter(cSQL, conn)
            adpter.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try

        Return dt

    End Function


#End Region


#Region " Insert & Update Products "
    Public Sub Insert(ByVal DocID As Integer, ByVal Cluster As String, ByVal DocDate As DateTime, _
                                    ByVal UpdateStock As Boolean, ByVal EditBy As String, ByVal EditDate As DateTime, _
                                    ByVal ReceiveBy As String)
        Try
            Dim cSQL As String = ""
            cSQL = "  INSERT INTO  Store (DocID ,Cluster ,DocDate ,UpdateStock ,EditBy ,EditDate ,ReceiveBy) "
            cSQL &= "   VALUES "
            cSQL &= "                    (@DocID,@Cluster,@DocDate,@UpdateStock,@EditBy,@EditDate,@ReceiveBy) "

            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@DocID", DocID)
            cmd.Parameters.AddWithValue("@Cluster", Cluster)
            cmd.Parameters.AddWithValue("@DocDate", DocDate)
            cmd.Parameters.AddWithValue("@UpdateStock", UpdateStock)
            cmd.Parameters.AddWithValue("@EditBy", EditBy)
            cmd.Parameters.AddWithValue("@EditDate", EditDate)
            cmd.Parameters.AddWithValue("@ReceiveBy", ReceiveBy)

            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub InsertStoreDetail(ByVal DocID As Integer, ByVal Cluster As String, ByVal ItemNo As Integer, _
                                    ByVal ProductID As String, ByVal LotID As Integer, ByVal WHID As String, ByVal LocationID As String, ByVal Quantity As Double, _
                                    ByVal Note As String)
        'DocID, Cluster, ItemNo, ProductID, LotID, WHID, LocationID, Quantity, Note
        Try
            Dim cSQL As String = ""
            cSQL = "  INSERT INTO  StoreDetail ( DocID, Cluster, ItemNo, ProductID, LotID, WHID, LocationID, Quantity, Note) "
            cSQL &= "   VALUES "
            cSQL &= "                         ( @DocID, @Cluster, @ItemNo, @ProductID, @LotID, @WHID, @LocationID , @Quantity, @Note) "
            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@DocID", DocID)
            cmd.Parameters.AddWithValue("@Cluster", Cluster)
            cmd.Parameters.AddWithValue("@ItemNo", ItemNo)
            cmd.Parameters.AddWithValue("@ProductID", ProductID)
            cmd.Parameters.AddWithValue("@LotID", LotID)
            cmd.Parameters.AddWithValue("@WHID", WHID)
            cmd.Parameters.AddWithValue("@LocationID", LocationID)
            Dim _InOrDec As String = getIncrease_Decrease_ByCluster(Cluster)
            If _InOrDec <> "" Then
                cmd.Parameters.AddWithValue("@Quantity", _InOrDec & Quantity)
            End If
            cmd.Parameters.AddWithValue("@Note", Note)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UpdateStore(ByVal ReceiveID As Integer, _
                                    ByVal ReceiveDate As DateTime, ByVal PurchaseID As Integer, ByVal RevisionID As Integer, ByVal DateOrder As DateTime, _
                                    ByVal UpdateStock As Boolean, ByVal EditBy As String, ByVal EditDate As DateTime, _
                                    ByVal ReceiveBy As String)
        ' ถ้าใส่ Param แบบ Nothing มา จะไม่ Update ค่าเลย
        Try
            Dim cSQL As String = ""
            cSQL = "  UPDATE Store SET   "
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



    Public Sub Delete(ByVal DocID As Integer, ByVal Cluster As String)
        Try
            Dim cSQL As String = "DELETE FROM Store WHERE DocID  =  " & DocID & " AND Cluster = '" & Cluster & "'"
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
    Public Sub DeleteDetail(ByVal DocID As Integer, ByVal Cluster As String)
        Try
            Dim cSQL As String = "DELETE FROM StoreDetail WHERE DocID  =  " & DocID & " AND Cluster = '" & Cluster & "'"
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

    Public Sub UpdateStatus(ByVal DocID As Integer, ByVal Cluster As String, ByVal UpdateStock As Boolean)
        Try
            Dim cSQL As String = ""

            cSQL = "  UPDATE Store SET  "
            cSQL &= " 	     UpdateStock = @UpdateStock "
            cSQL &= " WHERE DocID  =  " & DocID & " AND Cluster = '" & Cluster & "'"

            Dim cmd As SqlCommand
            If trn Is Nothing Then
                cmd = New SqlCommand(cSQL, conn)
            Else
                cmd = New SqlCommand(cSQL, conn, trn)
            End If
            cmd.Parameters.AddWithValue("@DocID", DocID)
            cmd.Parameters.AddWithValue("@Cluster", Cluster)
            cmd.Parameters.AddWithValue("@UpdateStock", UpdateStock)
            cmd.ExecuteNonQuery()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    'Public Sub UpdateLot(ByVal ReceiveID As Integer, ByVal ItemNo As Integer, ByVal LotID As Integer)
    '    Try
    '        Dim cSQL As String = ""

    '        cSQL = "  UPDATE PurchaseReceiveDetail SET  "
    '        cSQL &= " 	     LotID = " & LotID
    '        cSQL &= " WHERE   ReceiveID = " & ReceiveID
    '        If ItemNo > 0 Then
    '            cSQL &= "     AND ItemNo = " & ItemNo
    '        End If


    '        Dim cmd As SqlCommand
    '        If trn Is Nothing Then
    '            cmd = New SqlCommand(cSQL, conn)
    '        Else
    '            cmd = New SqlCommand(cSQL, conn, trn)
    '        End If

    '        cmd.ExecuteNonQuery()

    '    Catch ex As Exception
    '        Throw ex
    '    End Try
    'End Sub


    Public Function getIncrease_Decrease_ByCluster(ByVal cluster As String)
        Select Case cluster.Trim
            Case "2P"
                Return "+"
            Case "3W"
                Return "-"
            Case "2T"
                Return "+"
            Case "2F"
                Return "+"
            Case "3F"
                Return "-"
            Case "1AI"
                ' Adjust   +  
                Return "+"
            Case "1AO"
                ' Adjust   -  
                Return "-"
            Case "1AT"
                ' Adjust ที่ Transmute
                Return "-"
            Case "3AT"
                ' Adjust ที่ Transmute
                Return "+"
            Case "2E"
                'Mantenance PINE & PIM
                Return "+"
            Case Else
                Return ""
        End Select
    End Function
    Public Function getSelect_ByCluster(ByVal cluster As String)
        Select Case cluster.Trim
            Case "2P"
                Return Select_Receive
            Case "3W"
                Return Select_Withdraw
            Case "2T"
                Return Select_Return
            Case "2F"
                Return String.Format(Select_TransferIn, CompanyID)
            Case "3F"
                Return String.Format(Select_TransferOut, CompanyID)
            Case "1AO"
                Return Select_Adjust1AOut
            Case "1AI"
                Return Select_Adjust1AIn
            Case "1AT"
                Return Select_Adjust1AT
            Case "3AT"
                Return Select_Adjust3AT
            Case "2E"
                Return String.Format(Select_MT, CompanyID)
            Case Else
                Return ""
        End Select
    End Function
    Public Function getDesc_ByCluster(ByVal cluster As String)
        Select Case cluster.Trim
            Case "2P"
                Return "PO."
            Case "3W"
                Return "WD."
            Case "2T"
                Return "RT."
            Case "2F"
                Return "TF.IN"
            Case "3F"
                Return "TF.Out"
            Case "1AO"
                Return "AJ.Out"
            Case "1AI"
                Return "AJ.IN"
            Case "1AT"
                Return "AJ.Out"
            Case "3AT"
                Return "AJ.IN"
            Case "2E"
                Return "MT"
            Case Else
                Return ""
        End Select
    End Function
    Public Function getLink_ByCluster(ByVal cluster As String, ByVal DocID As String, ByVal DocNo As String, ByVal _Class As String)
        Dim _Link As String = ""
        Select Case cluster.Trim
            Case "2P"
                '-----------------------------------------------'
                _Link = " <a target='_top' href='/index.asp?main="
                _Link &= "/WebPurchaseLocal/PurchasingReceiveView.aspx?cFind=" & DocID & "'"
                If _Class <> "" Then
                    _Link &= " class='" & _Class & "'"
                End If
                _Link &= " >"
                _Link &= DocNo
                _Link &= "</a>"
                '-----------------------------------------------'
            Case "3W"
                '-----------------------------------------------'
                _Link = " <a target='_top' href='/index.asp?main="
                _Link &= "/Entry/WithdrawView.asp?btMove=Find&cFind=" & DocNo & "'"
                If _Class <> "" Then
                    _Link &= " class='" & _Class & "'"
                End If
                _Link &= " >"
                _Link &= DocNo
                _Link &= "</a>"
                '-----------------------------------------------'
            Case "2T"
                '-----------------------------------------------'
                _Link = " <a target='_top' href='/index.asp?main="
                _Link &= "/Entry/StockReturnView.asp?btMove=Find&cFind=" & DocNo & "'"
                If _Class <> "" Then
                    _Link &= " class='" & _Class & "'"
                End If
                _Link &= " >"
                _Link &= DocNo
                _Link &= "</a>"
                '-----------------------------------------------'
            Case "2F", "3F"
                '-----------------------------------------------'
                _Link = " <a target='_top' href='/index.asp?main="
                _Link &= "/WebPurchaseLocal/StockTransferView.aspx?transferid=" & DocID & "'"
                If _Class <> "" Then
                    _Link &= " class='" & _Class & "'"
                End If
                _Link &= " >"
                _Link &= DocNo
                _Link &= "</a>"
                '-----------------------------------------------'
            Case "1AO", "1AI", "1AT", "3AT"
                ' Adujust ทั้งหมด
                _Link = " <a target='_top' href='/index.asp?main="
                _Link &= "/Entry/StockAdjustmentView.asp?btMove=Find&cFind=" & DocID & "'"
                If _Class <> "" Then
                    _Link &= " class='" & _Class & "'"
                End If
                _Link &= " >"
                _Link &= DocNo
                _Link &= "</a>"
            Case "2E"
                _Link = " <a target='_top' href='/index.asp?main="
                _Link &= "/maintenance_mc/Pine/IMByID.aspx?mode=view&repairid=" & DocNo & "'"
                If _Class <> "" Then
                    _Link &= " class='" & _Class & "'"
                End If
                _Link &= " >"
                _Link &= DocNo
                _Link &= "</a>"
            Case Else
                _Link = IIf(DocID <> "", DocID, _
                                        IIf(DocNo <> "", DocNo, "") _
                            )
        End Select

        Return _Link
    End Function
#End Region

End Class
