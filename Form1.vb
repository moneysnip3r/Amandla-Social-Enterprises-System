Imports System.Windows.Forms.AxHost

Public Class Form1

    Private participants As New List(Of Participant)()
    Private staffMembers As New List(Of Staff)()

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'Filling the participant type dropdown
        cboType.Items.Add("Youth")
        cboType.Items.Add("Adult")
        cboType.Items.Add("Community Leader")
        cboType.SelectedIndex = 0

        'Filling the programme dropdown
        cboProgramme.Items.Add("Leadership Academy")
        cboProgramme.Items.Add("Skills Development")
        cboProgramme.Items.Add("Mentorship Programme")
        cboProgramme.Items.Add("Digital Literacy")
        cboProgramme.SelectedIndex = 0

        'Filling the staff role dropdown
        cboRole.Items.Add("Programme Officer")
        cboRole.Items.Add("Coordinator")
        cboRole.Items.Add("Manager")
        cboRole.Items.Add("Facilitator")
        cboRole.SelectedIndex = 0

        'Filling the department dropdown
        cboDepartment.Items.Add("Youth Development")
        cboDepartment.Items.Add("Administration")
        cboDepartment.Items.Add("Finance")
        cboDepartment.Items.Add("Programmes")
        cboDepartment.SelectedIndex = 0

        'Refreshing both lists on screen
        RefreshParticipantList()
        RefreshStaffList()

    End Sub

    ' PARTICIPANTS TAB
    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click

        'Validating inputs
        If txtParticipantID.Text = "" Then
            MessageBox.Show("Please enter a Participant ID.", "Missing Info")
            Exit Sub
        End If

        If txtParticipantName.Text = "" Then
            MessageBox.Show("Please enter the participant's name.", "Missing Info")
            Exit Sub
        End If

        If txtParticipantPhone.Text = "" Or txtParticipantPhone.Text.Length < 10 Then
            MessageBox.Show("Please enter a valid phone number (at least 10 digits).", "Invalid Phone")
            Exit Sub
        End If

        'Converting input
        Dim newID As Integer
        If Not Integer.TryParse(txtParticipantID.Text, newID) Then
            MessageBox.Show("ID must be a whole number.", "Invalid ID")
            Exit Sub
        End If

        'Checking for duplicate ID
        For Each p As Participant In participants
            If p.Id = newID Then
                MessageBox.Show("A participant with ID " & newID & " already exists.", "Duplicate ID")
                Exit Sub
            End If
        Next

        Try
            'Creating a new Participant object using the parameterised constructor
            Dim newParticipant As New Participant(
                newID,
                txtParticipantName.Text,
                txtParticipantPhone.Text,
                dtpParticipantDOB.Value,
                cboType.SelectedItem.ToString(),
                cboProgramme.SelectedItem.ToString()
            )

            'Calling Register() method 
            newParticipant.Register(txtNote.Text)

            'Adding to the list 
            participants.Add(newParticipant)

            'Refreshing the listbox and clear the form 
            RefreshParticipantList()
            ClearParticipantFields()

        Catch ex As Exception
            'Showing any error that was thrown by the class
            MessageBox.Show("Error: " & ex.Message, "Error")
        End Try

    End Sub

    Private Sub btnCancelReg_Click(sender As Object, e As EventArgs) Handles btnCancelReg.Click

        'Checking that a participant is selected in the listbox
        If lstParticipants.SelectedIndex = -1 Then
            MessageBox.Show("Please select a participant from the list first.", "No Selection")
            Exit Sub
        End If

        'Getting the selected participant from the list
        Dim selected As Participant = participants(lstParticipants.SelectedIndex)

        Try
            'Calling the CancelRegistration method
            selected.CancelRegistration()
            MessageBox.Show(selected.FullName & "'s registration has been cancelled.")
            RefreshParticipantList()

        Catch ex As Exception
            'CancelRegistration throwing an error if already cancelled
            MessageBox.Show("Error: " & ex.Message, "Error")
        End Try

    End Sub

    Private Sub btnCheckStatus_Click(sender As Object, e As EventArgs) Handles btnCheckStatus.Click

        If lstParticipants.SelectedIndex = -1 Then
            MessageBox.Show("Please select a participant from the list first.", "No Selection")
            Exit Sub
        End If

        Dim selected As Participant = participants(lstParticipants.SelectedIndex)

        'Declaring a variable to receive the ByRef message
        Dim message As String = ""

        'IsActive() setting the message variable from INSIDE the method (ByRef)
        Dim result As Boolean = selected.IsActive(message)

        'Showing the message that was set inside the method
        MessageBox.Show(message, "Status Check")

    End Sub

    Private Sub btnViewParticipantDetails_Click(sender As Object, e As EventArgs) Handles btnViewParticipantDetails.Click

        If lstParticipants.SelectedIndex = -1 Then
            MessageBox.Show("Please select a participant from the list.", "No Selection")
            Exit Sub
        End If

        Dim selected As Participant = participants(lstParticipants.SelectedIndex)

        'Calling the DisplayParticipant() method from the Participant class
        selected.DisplayParticipant()

    End Sub

    Private Sub btnClearParticipant_Click(sender As Object, e As EventArgs) Handles btnClearParticipant.Click
        ClearParticipantFields()
    End Sub

    'STAFF TAB
    Private Sub btnAddStaff_Click(sender As Object, e As EventArgs) Handles btnAddStaff.Click

        'Validating inputs
        If txtStaffID.Text = "" Then
            MessageBox.Show("Please enter a Staff ID.", "Missing Info")
            Exit Sub
        End If

        If txtStaffName.Text = "" Then
            MessageBox.Show("Please enter the staff member's name.", "Missing Info")
            Exit Sub
        End If

        If txtStaffPhone.Text = "" Or txtStaffPhone.Text.Length < 10 Then
            MessageBox.Show("Please enter a valid phone number.", "Invalid Phone")
            Exit Sub
        End If

        'Convert ID 
        Dim newID As Integer
        If Not Integer.TryParse(txtStaffID.Text, newID) Then
            MessageBox.Show("ID must be a whole number.", "Invalid ID")
            Exit Sub
        End If

        'Checking for duplicate
        For Each s As Staff In staffMembers
            If s.Id = newID Then
                MessageBox.Show("A staff member with ID " & newID & " already exists.", "Duplicate ID")
                Exit Sub
            End If
        Next

        Try
            'Creating a new Staff object
            Dim newStaff As New Staff(
                newID,
                txtStaffName.Text,
                txtStaffPhone.Text,
                dtpStaffDOB.Value,
                cboRole.SelectedItem.ToString(),
                cboDepartment.SelectedItem.ToString()
            )

            'Using the SET accessor to confirm values are set correctly ---
            newStaff.Role = cboRole.SelectedItem.ToString()
            newStaff.Department = cboDepartment.SelectedItem.ToString()

            staffMembers.Add(newStaff)

            'Showing the staff code returned by GetStaffCode() method ---
            MessageBox.Show(newStaff.FullName & " added." & Environment.NewLine &
                            "Staff Code: " & newStaff.GetStaffCode())

            RefreshStaffList()
            ClearStaffFields()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error")
        End Try

    End Sub

    Private Sub btnViewParticipants_Click(sender As Object, e As EventArgs) Handles btnViewParticipants.Click

        If lstStaff.SelectedIndex = -1 Then
            MessageBox.Show("Please select a staff member from the list.", "No Selection")
            Exit Sub
        End If

        'Getting the selected staff member
        Dim selected As Staff = staffMembers(lstStaff.SelectedIndex)

        'Calling ViewParticipants()
        selected.ViewParticipants(participants)

    End Sub

    Private Sub btnViewStaffDetails_Click(sender As Object, e As EventArgs) Handles btnViewStaffDetails.Click

        If lstStaff.SelectedIndex = -1 Then
            MessageBox.Show("Please select a staff member from the list.", "No Selection")
            Exit Sub
        End If

        Dim selected As Staff = staffMembers(lstStaff.SelectedIndex)

        'Using GET accessors to read and display staff info
        MessageBox.Show("--- Staff Details ---" & Environment.NewLine &
                        "ID: " & selected.Id & Environment.NewLine &
                        "Name: " & selected.FullName & Environment.NewLine &
                        "Phone: " & selected.PhoneNumber & Environment.NewLine &
                        "Age: " & selected.GetAge() & " years old" & Environment.NewLine &
                        "Role: " & selected.Role & Environment.NewLine &
                        "Department: " & selected.Department & Environment.NewLine &
                        "Staff Code: " & selected.GetStaffCode())

    End Sub

    Private Sub btnClearStaff_Click(sender As Object, e As EventArgs) Handles btnClearStaff.Click
        ClearStaffFields()
    End Sub

    'Refreshing the participant listbox to show current data
    Private Sub RefreshParticipantList()
        lstParticipants.Items.Clear()
        For Each p As Participant In participants
            'Using GET accessors to read Name and Status from each object
            lstParticipants.Items.Add(p.FullName & " - " & p.Status)
        Next
    End Sub

    'Refreshing the staff listbox
    Private Sub RefreshStaffList()
        lstStaff.Items.Clear()
        For Each s As Staff In staffMembers
            'Use GET accessors to read the Name & Role
            lstStaff.Items.Add(s.FullName & " - " & s.Role)
        Next
    End Sub

    'Clearing all fields on the Participants tab
    Private Sub ClearParticipantFields()
        txtParticipantID.Clear()
        txtParticipantName.Clear()
        txtParticipantPhone.Clear()
        dtpParticipantDOB.Value = Today.AddYears(-18)
        cboType.SelectedIndex = 0
        cboProgramme.SelectedIndex = 0
        txtNote.Clear()
    End Sub

    'Clearing all fields on the Staff tab
    Private Sub ClearStaffFields()
        txtStaffID.Clear()
        txtStaffName.Clear()
        txtStaffPhone.Clear()
        dtpStaffDOB.Value = Today.AddYears(-30)
        cboRole.SelectedIndex = 0
        cboDepartment.SelectedIndex = 0
    End Sub

End Class
