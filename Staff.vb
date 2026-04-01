Public Class Staff
    Inherits Person

    'Attributes 
    Private _role As String
    Private _department As String

    'Default Constructor
    Public Sub New()
        MyBase.New()
        _role = "Programme Officer"
        _department = "Youth Development"
    End Sub

    'Parameterised Constructor
    Public Sub New(id As Integer, fullName As String, phoneNumber As String,
                   dateOfBirth As Date, role As String, department As String)
        MyBase.New(id, fullName, phoneNumber, dateOfBirth)
        _role = role
        _department = department
    End Sub

    'Properties

    Public Property Role() As String
        Get
            Return _role
        End Get
        Set(value As String)
            If value <> "" Then
                _role = value
            Else
                Throw New ArgumentException("Role cannot be empty.")
            End If
        End Set
    End Property

    Public Property Department() As String
        Get
            Return _department
        End Get
        Set(value As String)
            If value <> "" Then
                _department = value
            Else
                Throw New ArgumentException("Department cannot be empty.")
            End If
        End Set
    End Property

    'Showing all participants
    'Takes a list of participants as a parameter
    Public Sub ViewParticipants(participants As List(Of Participant))
        Dim info As String = "Viewing registered participants" & Environment.NewLine
        info = info & "Requested by: " & FullName & " (" & _role & ")" & Environment.NewLine
        info = info & "----------------------------" & Environment.NewLine

        'Checking if the list is empty
        If participants.Count = 0 Then
            info = info & "No participants registered yet."
        Else
            'Looping through each participant and adding their info
            For Each p As Participant In participants
                info = info & p.FullName & " - " & p.Status & Environment.NewLine
            Next
        End If

        MessageBox.Show(info)
    End Sub

    'Returning a staff code
    Public Function GetStaffCode() As String
        Return "STF-" & Id.ToString("D3")
    End Function

End Class