Public Class clsChkStockMonthClass
    'ID	int	Unchecked
    'ChkMonth	int	Checked
    'ChkYear	int	Checked
    'Complete	bit	Checked
    'CompleteDate	datetime	Checked
    'CompleteBy	varchar(100)	Checked

    Public Sub New(ByVal ID As Integer, _
                   ByVal ChkMonth As Integer, _
                   ByVal ChkYear As Integer, _
                   ByVal Complete As Boolean, _
                   ByVal CompleteDate As DateTime, _
                   ByVal CompleteBy As String _
                  )
        _ID = ID
        _ChkMonth = ChkMonth
        _ChkYear = ChkYear
        _Complete = Complete
        _CompleteDate = CompleteDate
        _CompleteBy = CompleteBy
    End Sub


    Private _ID As Integer
    Public Property ID() As Integer
        Get
            Return _ID
        End Get
        Set(ByVal value As Integer)
            _ID = value
        End Set
    End Property


    Private _ChkMonth As Integer
    Public Property ChkMonth() As String
        Get
            Return _ChkMonth
        End Get
        Set(ByVal value As String)
            _ChkMonth = value
        End Set
    End Property


    Private _ChkYear As Integer
    Public Property ChkYear() As Integer
        Get
            Return _ChkYear
        End Get
        Set(ByVal value As Integer)
            _ChkYear = value
        End Set
    End Property


    Private _Complete As Boolean
    Public Property Complete() As Boolean
        Get
            Return _Complete
        End Get
        Set(ByVal value As Boolean)
            _Complete = value
        End Set
    End Property


    Private _CompleteDate As DateTime
    Public Property CompleteDate() As DateTime
        Get
            Return _CompleteDate
        End Get
        Set(ByVal value As DateTime)
            _CompleteDate = value
        End Set
    End Property


    Private _CompleteBy As String
    Public Property CompleteBy() As String
        Get
            Return _CompleteBy
        End Get
        Set(ByVal value As String)
            _CompleteBy = value
        End Set
    End Property




End Class
