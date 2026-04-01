
Public Class Person

    'Attributes
    Private _id As Integer
    Private _fullName As String
    Private _phoneNumber As String
    Private _dateOfBirth As Date

    'Default Constructor
    Public Sub New()
        _id = 0
        _fullName = "Unknown"
        _phoneNumber = "N/A"
        _dateOfBirth = #1/1/2000#
    End Sub

    'Parameterised Constructor
    Public Sub New(id As Integer, fullName As String, phoneNumber As String, dateOfBirth As Date)
        _id = id
        _fullName = fullName
        _phoneNumber = phoneNumber
        _dateOfBirth = dateOfBirth
    End Sub

    'Properties

    Public Property Id() As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            If value > 0 Then
                _id = value
            Else
                Throw New ArgumentException("ID must be greater than 0.")
            End If
        End Set
    End Property

    Public Property FullName() As String
        Get
            Return _fullName
        End Get
        Set(value As String)
            If value <> "" Then
                _fullName = value
            Else
                Throw New ArgumentException("Full name cannot be empty.")
            End If
        End Set
    End Property

    Public Property PhoneNumber() As String
        Get
            Return _phoneNumber
        End Get
        Set(value As String)
            _phoneNumber = value
        End Set
    End Property

    Public Property DateOfBirth() As Date
        Get
            Return _dateOfBirth
        End Get
        Set(value As Date)
            If value < Today Then
                _dateOfBirth = value
            Else
                Throw New ArgumentException("Date of birth must be in the past.")
            End If
        End Set
    End Property

    'Returning the person's age as a number
    Public Function GetAge() As Integer
        Dim age As Integer = Today.Year - _dateOfBirth.Year
        If Today < _dateOfBirth.AddYears(age) Then
            age = age - 1
        End If
        Return age
    End Function

    'Displaying basic info
    Public Sub DisplayInfo()
        MessageBox.Show("ID: " & _id & Environment.NewLine &
                        "Name: " & _fullName & Environment.NewLine &
                        "Phone: " & _phoneNumber & Environment.NewLine &
                        "Date of Birth: " & _dateOfBirth.ToString("dd MMM yyyy") & Environment.NewLine &
                        "Age: " & GetAge() & " years old")
    End Sub

End Class