Public Class clsChkStockRangeClass
    'ID	int	Unchecked
    'ItemNo	int	Unchecked
    'FromDate	datetime	Checked
    'ToDate	datetime	Checked
    'Detail	varchar(500)	Checked
    'Complete	bit	Checked

    Public Sub New(ByVal ID As Integer, _
                   ByVal ItemNo As Integer, _
                   ByVal ChkDate As DateTime, _
                   ByVal Detail As String, _
                   ByVal Complete As Boolean, _
                   ByVal CompleteDate As DateTime, _
                   ByVal CompleteBy As String, _
                   ByVal IsSaveLot As Boolean, _
                   ByVal IsChkComplete As Boolean _
                  )
        _ID = ID
        _ItemNo = ItemNo
        _ChkDate = ChkDate
        _Detail = Detail
        _Complete = Complete
        _CompleteDate = CompleteDate
        _CompleteBy = CompleteBy
        _IsSaveLot = IsSaveLot
        _IsChkComplete = IsChkComplete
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


    Private _ItemNo As Integer
    Public Property ItemNo() As String
        Get
            Return _ItemNo
        End Get
        Set(ByVal value As String)
            _ItemNo = value
        End Set
    End Property

    Private _Detail As String
    Public Property Detail() As String
        Get
            Return _Detail
        End Get
        Set(ByVal value As String)
            _Detail = value
        End Set
    End Property

    Private _ChkDate As DateTime
    Public Property ChkDate() As DateTime
        Get
            Return _ChkDate
        End Get
        Set(ByVal value As DateTime)
            _ChkDate = value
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


    Private _IsSaveLot As Boolean
    Public Property IsSaveLot() As Boolean
        Get
            Return _IsSaveLot
        End Get
        Set(ByVal value As Boolean)
            _IsSaveLot = value
        End Set
    End Property


    Private _IsChkComplete As Boolean
    Public Property IsChkComplete() As Boolean
        Get
            Return _IsChkComplete
        End Get
        Set(ByVal value As Boolean)
            _IsChkComplete = value
        End Set
    End Property

End Class
