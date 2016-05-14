Public Class clsEmployeeClass
    'ID	int	Unchecked
    'ChkMonth	int	Checked
    'ChkYear	int	Checked
    'Complete	bit	Checked
    'CompleteDate	datetime	Checked
    'CompleteBy	varchar(100)	Checked

    Public Sub New(ByVal EmployeeID As Integer, _
                   ByVal FirstName As String, _
                    ByVal LastName As String, _
                   ByVal DivisionCode As String, _
                   ByVal CompanyID As Integer, _
                   ByVal EmployeeCode As String, _
                   ByVal TFirstName As String, _
                   ByVal TLastName As String, _
                   ByVal Active As Boolean, _
                   ByVal DisplayName As String, _
                   ByVal Driver As Boolean, _
                   ByVal Trucker As Boolean, _
                   ByVal Service As Boolean _
                  )
        _EmployeeID = EmployeeID
        _FirstName = FirstName
        _LastName = LastName
        _DivisionCode = DivisionCode
        _CompanyID = CompanyID
        _EmployeeCode = EmployeeCode
        _TFirstName = TFirstName
        _TLastName = TLastName
        _Active = Active
        _DisplayName = DisplayName
        _Driver = Driver
        _Trucker = Trucker
        _Service = Service
    End Sub

    'EmployeeID, Prefix, FirstName, LastName, Title, DivisionCode, CompanyID, EmployeeCode, TFirstName, TLastName, Active, DisplayName, 
    ' Driver, Trucker, Service


    Private _FirstName As String
    Public Property FirstName() As String
        Get
            Return _FirstName
        End Get
        Set(ByVal value As String)
            _FirstName = value
        End Set
    End Property


    Private _LastName As String
    Public Property LastName() As String
        Get
            Return _LastName
        End Get
        Set(ByVal value As String)
            _LastName = value
        End Set
    End Property


    Private _EmployeeID As Integer
    Public Property EmployeeID() As Integer
        Get
            Return _EmployeeID
        End Get
        Set(ByVal value As Integer)
            _EmployeeID = value
        End Set
    End Property


    Private _DivisionCode As String
    Public Property DivisionCode() As String
        Get
            Return _DivisionCode
        End Get
        Set(ByVal value As String)
            _DivisionCode = value
        End Set
    End Property


    Private _CompanyID As Integer
    Public Property CompanyID() As Integer
        Get
            Return _CompanyID
        End Get
        Set(ByVal value As Integer)
            _CompanyID = value
        End Set
    End Property


    Private _EmployeeCode As String
    Public Property EmployeeCode() As String
        Get
            Return _EmployeeCode
        End Get
        Set(ByVal value As String)
            _EmployeeCode = value
        End Set
    End Property


    Private _TFirstName As String
    Public Property TFirstName() As String
        Get
            Return _TFirstName
        End Get
        Set(ByVal value As String)
            _TFirstName = value
        End Set
    End Property


    Private _TLastName As String
    Public Property TLastName() As String
        Get
            Return _TLastName
        End Get
        Set(ByVal value As String)
            _TLastName = value
        End Set
    End Property


    Private _Active As Boolean
    Public Property Active() As Boolean
        Get
            Return _Active
        End Get
        Set(ByVal value As Boolean)
            _Active = value
        End Set
    End Property


    Private _DisplayName As String
    Public Property DisplayName() As String
        Get
            Return _DisplayName
        End Get
        Set(ByVal value As String)
            _DisplayName = value
        End Set
    End Property



    Private _Driver As Boolean
    Public Property Driver() As Boolean
        Get
            Return _Driver
        End Get
        Set(ByVal value As Boolean)
            _Driver = value
        End Set
    End Property


    Private _Trucker As Boolean
    Public Property Trucker() As Boolean
        Get
            Return _Trucker
        End Get
        Set(ByVal value As Boolean)
            _Trucker = value
        End Set
    End Property


    Private _Service As Boolean
    Public Property Service() As Boolean
        Get
            Return _Service
        End Get
        Set(ByVal value As Boolean)
            _Service = value
        End Set
    End Property


    Public ReadOnly Property EmpName() As String
        Get
            Return _TFirstName & " " & _TLastName
        End Get
    End Property





End Class
