Public Class clsChkStockReportClass
    'ID	AS Integer	
    'ItemNo	AS Integer	
    'ProductID	AS String 	
    'ProductNameShow	AS String 	
    'StockMin	AS Double	
    'StockMax	AS Double	
    'WHID	AS String	
    'LocationID	AS String 
    'LotID	AS Integer	
    'DateInStock	AS Datetime	
    'StockIE	AS Double	
    'StockReal	AS Double	
    'Diff	AS Double	
    'Complete	AS Boolean	
    'Note	varchar(500)	Checked
    Public Sub New()

    End Sub

    Public Sub New(ByVal ProductID As String, _
                   ByVal ProductNameShow As String, _
                   ByVal StockMin As Double, _
                   ByVal StockMax As Double, _
                   ByVal WHID As String, _
                   ByVal LocationID As String, _
                   ByVal LotID As Integer, _
                   ByVal DateInStock As DateTime, _
                   ByVal Quantity As Double, _
                   ByVal Unit As String _
                  )
        _ProductID = ProductID
        _ProductNameShow = ProductNameShow
        _StockMin = StockMin
        _StockMax = StockMax
        _WHID = WHID
        _LocationID = LocationID
        _LotID = LotID
        _DateInStock = DateInStock
        _Quantity = Quantity
        _Unit = Unit
    End Sub
    'Public Sub New(ByVal ID As Integer, _
    '               ByVal ItemNo As Integer, _
    '               ByVal ProductID As String, _
    '               ByVal ProductNameShow As String, _
    '               ByVal StockMin As Double, _
    '               ByVal StockMax As Double, _
    '               ByVal WHID As String, _
    '               ByVal LocationID As String, _
    '               ByVal LotID As Integer, _
    '               ByVal DateInStock As DateTime, _
    '               ByVal StockIE As Double, _
    '               ByVal StockReal As Double, _
    '               ByVal Diff As Double, _
    '               ByVal Complete As Boolean, _
    '               ByVal Note As String _
    '              )
    '    _ID = ID
    '    _ItemNo = ItemNo
    '    _ProductID = ProductID
    '    _ProductNameShow = ProductNameShow
    '    _StockMin = StockMin
    '    _StockMax = StockMax
    '    _WHID = WHID
    '    _LocationID = LocationID
    '    _LotID = LotID
    '    _DateInStock = DateInStock
    '    _StockIE = StockIE
    '    _StockReal = StockReal
    '    _Diff = Diff
    '    _Complete = Complete
    '    _Note = Note
    'End Sub


    Private _ID As Integer
    Public Property ID() As Integer
        Get
            Return _ID
        End Get
        Set(ByVal value As Integer)
            _ID = value
        End Set
    End Property

    'ItemNo	int	Unchecked

    Private _ItemNo As Integer
    Public Property ItemNo() As Integer
        Get
            Return _ItemNo
        End Get
        Set(ByVal value As Integer)
            _ItemNo = value
        End Set
    End Property


    'ProductID	varchar(10)	Unchecked
    Private _ProductID As String
    Public Property ProductID() As String
        Get
            Return _ProductID
        End Get
        Set(ByVal value As String)
            _ProductID = value
        End Set
    End Property

    'ProductNameShow	varchar(MAX)	Unchecked
    Private _ProductNameShow As String
    Public Property ProductNameShow() As String
        Get
            Return _ProductNameShow
        End Get
        Set(ByVal value As String)
            _ProductNameShow = value
        End Set
    End Property

    'StockMin	float	Checked
    Private _StockMin As Double
    Public Property StockMin() As Double
        Get
            Return _StockMin
        End Get
        Set(ByVal value As Double)
            _StockMin = value
        End Set
    End Property

    'StockMax	float	Checked
    Private _StockMax As Double
    Public Property StockMax() As Double
        Get
            Return _StockMax
        End Get
        Set(ByVal value As Double)
            _StockMax = value
        End Set
    End Property

    'WHID	char(3)	Checked
    Private _WHID As String
    Public Property WHID() As String
        Get
            Return _WHID
        End Get
        Set(ByVal value As String)
            _WHID = value
        End Set
    End Property

    'LocationID	varchar(100)	Checked
    Private _LocationID As String
    Public Property LocationID() As String
        Get
            Return _LocationID
        End Get
        Set(ByVal value As String)
            _LocationID = value
        End Set
    End Property

    'LotID	int	Unchecked
    Private _LotID As Integer
    Public Property LotID() As Integer
        Get
            Return _LotID
        End Get
        Set(ByVal value As Integer)
            _LotID = value
        End Set
    End Property


    'DateInStock	datetime	Checked
    Private _DateInStock As DateTime
    Public Property DateInStock() As DateTime
        Get
            Return _DateInStock
        End Get
        Set(ByVal value As DateTime)
            _DateInStock = value
        End Set
    End Property

    'StockIE	float	Checked
    Private _StockIE As Double
    Public Property StockIE() As Double
        Get
            Return _StockIE
        End Get
        Set(ByVal value As Double)
            _StockIE = value
        End Set
    End Property

    'StockReal	float	Checked
    Private _StockReal As Double
    Public Property StockReal() As Double
        Get
            Return _StockReal
        End Get
        Set(ByVal value As Double)
            _StockReal = value
        End Set
    End Property

    'Diff	float	Checked
    Private _Diff As Double
    Public Property Diff() As Double
        Get
            Return _Diff
        End Get
        Set(ByVal value As Double)
            _Diff = value
        End Set
    End Property

    'Complete	bit	Checked
    Private _Complete As Boolean
    Public Property Complete() As Boolean
        Get
            Return _Complete
        End Get
        Set(ByVal value As Boolean)
            _Complete = value
        End Set
    End Property

    ' N ote	varchar(500)	Checked
    Private _Note As String
    Public Property Note() As String
        Get
            Return _Note
        End Get
        Set(ByVal value As String)
            _Note = value
        End Set
    End Property



    Private _Quantity As Double
    Public Property Quantity() As Double
        Get
            Return _Quantity
        End Get
        Set(ByVal value As Double)
            _Quantity = value
        End Set
    End Property

    Private _Unit As String
    Public Property Unit() As String
        Get
            Return _Unit
        End Get
        Set(ByVal value As String)
            _Unit = value
        End Set
    End Property


End Class
