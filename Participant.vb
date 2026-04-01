Public Class Participant
    Inherits Person

    'Attributes specific to Participant
    Private _participantType As String
    Private _programmeName As String
    Private _registrationDate As Date
    Private _status As String

    'Default Constructor
    Public Sub New()
        MyBase.New()
        _participantType = "Youth"
        _programmeName = "General"
        _registrationDate = Today
        _status = "Pending"
    End Sub

    'Parameterised Constructor
    Public Sub New(id As Integer, fullName As String, phoneNumber As String,
                   dateOfBirth As Date, participantType As String, programmeName As String)
        MyBase.New(id, fullName, phoneNumber, dateOfBirth)
        _participantType = participantType
        _programmeName = programmeName
        _registrationDate = Today
        _status = "Pending"
    End Sub

    'Properties

    Public Property ParticipantType() As String
        Get
            Return _participantType
        End Get
        Set(value As String)
            _participantType = value
        End Set
    End Property

    Public Property ProgrammeName() As String
        Get
            Return _programmeName
        End Get
        Set(value As String)
            _programmeName = value
        End Set
    End Property

    Public Property RegistrationDate() As Date
        Get
            Return _registrationDate
        End Get
        Set(value As Date)
            _registrationDate = value
        End Set
    End Property

    Public Property Status() As String
        Get
            Return _status
        End Get
        Set(value As String)
            _status = value
        End Set
    End Property

    'Registering the participant
    'Optional parameter: a note can be added, but doesn't have to be
    Public Sub Register(Optional note As String = "")
        _status = "Active"
        _registrationDate = Today

        If note <> "" Then
            MessageBox.Show(FullName & " has been registered." & Environment.NewLine & "Note: " & note)
        Else
            MessageBox.Show(FullName & " has been registered successfully.")
        End If
    End Sub

    'Cancelling the participant's registration
    'Throws an error if they are already cancelled
    Public Sub CancelRegistration()
        If _status = "Cancelled" Then
            Throw New Exception(FullName & "'s registration is already cancelled.")
        End If
        _status = "Cancelled"
    End Sub

    'Checking if participant is active
    'Uses ByRef - the message variable is set INSIDE this method
    Public Function IsActive(ByRef statusMessage As String) As Boolean
        If _status = "Active" Then
            statusMessage = FullName & " is currently Active in " & _programmeName
            Return True
        Else
            statusMessage = FullName & " is NOT active. Status: " & _status
            Return False
        End If
    End Function

    'Showing participant details
    Public Sub DisplayParticipant()
        MessageBox.Show("--- Participant Details ---" & Environment.NewLine &
                        "ID: " & Id & Environment.NewLine &
                        "Name: " & FullName & Environment.NewLine &
                        "Phone: " & PhoneNumber & Environment.NewLine &
                        "Age: " & GetAge() & " years old" & Environment.NewLine &
                        "Type: " & _participantType & Environment.NewLine &
                        "Programme: " & _programmeName & Environment.NewLine &
                        "Registered: " & _registrationDate.ToString("dd MMM yyyy") & Environment.NewLine &
                        "Status: " & _status)
    End Sub

End Class