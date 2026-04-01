<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtParticipantID = New TextBox()
        txtParticipantName = New TextBox()
        txtParticipantPhone = New TextBox()
        dtpParticipantDOB = New DateTimePicker()
        cboType = New ComboBox()
        cboProgramme = New ComboBox()
        txtNote = New TextBox()
        btnRegister = New Button()
        btnCancelReg = New Button()
        btnCheckStatus = New Button()
        btnViewParticipantDetails = New Button()
        btnClearParticipant = New Button()
        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        lblNote = New Label()
        lblProgramme = New Label()
        lblTypeOfParticipant = New Label()
        lblDate = New Label()
        lblParticipantPhoneNum = New Label()
        lblParticipantName = New Label()
        lblParticipantID = New Label()
        lstParticipants = New ListBox()
        TabPage2 = New TabPage()
        lblDepartmant = New Label()
        lblRole = New Label()
        lblStaffDate = New Label()
        lblStafPhoneNum = New Label()
        lblStaffName = New Label()
        lblStaffID = New Label()
        btnClearStaff = New Button()
        btnViewStaffDetails = New Button()
        btnViewParticipants = New Button()
        btnAddStaff = New Button()
        cboDepartment = New ComboBox()
        cboRole = New ComboBox()
        dtpStaffDOB = New DateTimePicker()
        txtStaffPhone = New TextBox()
        txtStaffName = New TextBox()
        txtStaffID = New TextBox()
        lstStaff = New ListBox()
        btnTitle = New Label()
        txtSubHeading = New Label()
        TabControl1.SuspendLayout()
        TabPage1.SuspendLayout()
        TabPage2.SuspendLayout()
        SuspendLayout()
        ' 
        ' txtParticipantID
        ' 
        txtParticipantID.Location = New Point(261, 24)
        txtParticipantID.Name = "txtParticipantID"
        txtParticipantID.Size = New Size(125, 27)
        txtParticipantID.TabIndex = 0
        ' 
        ' txtParticipantName
        ' 
        txtParticipantName.Location = New Point(261, 67)
        txtParticipantName.Name = "txtParticipantName"
        txtParticipantName.Size = New Size(125, 27)
        txtParticipantName.TabIndex = 1
        ' 
        ' txtParticipantPhone
        ' 
        txtParticipantPhone.Location = New Point(261, 112)
        txtParticipantPhone.Name = "txtParticipantPhone"
        txtParticipantPhone.Size = New Size(140, 27)
        txtParticipantPhone.TabIndex = 2
        ' 
        ' dtpParticipantDOB
        ' 
        dtpParticipantDOB.Location = New Point(261, 149)
        dtpParticipantDOB.Name = "dtpParticipantDOB"
        dtpParticipantDOB.Size = New Size(250, 27)
        dtpParticipantDOB.TabIndex = 3
        ' 
        ' cboType
        ' 
        cboType.FormattingEnabled = True
        cboType.Location = New Point(261, 196)
        cboType.Name = "cboType"
        cboType.Size = New Size(151, 28)
        cboType.TabIndex = 4
        ' 
        ' cboProgramme
        ' 
        cboProgramme.FormattingEnabled = True
        cboProgramme.Location = New Point(261, 244)
        cboProgramme.Name = "cboProgramme"
        cboProgramme.Size = New Size(151, 28)
        cboProgramme.TabIndex = 5
        ' 
        ' txtNote
        ' 
        txtNote.Location = New Point(261, 296)
        txtNote.Name = "txtNote"
        txtNote.Size = New Size(125, 27)
        txtNote.TabIndex = 6
        ' 
        ' btnRegister
        ' 
        btnRegister.AutoSize = True
        btnRegister.BackColor = Color.DarkGray
        btnRegister.Font = New Font("Stencil", 13.8F)
        btnRegister.Location = New Point(20, 351)
        btnRegister.Name = "btnRegister"
        btnRegister.Size = New Size(202, 54)
        btnRegister.TabIndex = 7
        btnRegister.Text = "Register"
        btnRegister.UseVisualStyleBackColor = False
        ' 
        ' btnCancelReg
        ' 
        btnCancelReg.AutoSize = True
        btnCancelReg.BackColor = Color.DarkGray
        btnCancelReg.Font = New Font("Stencil", 13.8F)
        btnCancelReg.Location = New Point(261, 351)
        btnCancelReg.Name = "btnCancelReg"
        btnCancelReg.Size = New Size(270, 54)
        btnCancelReg.TabIndex = 8
        btnCancelReg.Text = "Cancel Registration"
        btnCancelReg.UseVisualStyleBackColor = False
        ' 
        ' btnCheckStatus
        ' 
        btnCheckStatus.AutoSize = True
        btnCheckStatus.BackColor = Color.DarkGray
        btnCheckStatus.Font = New Font("Stencil", 13.8F)
        btnCheckStatus.Location = New Point(128, 411)
        btnCheckStatus.Name = "btnCheckStatus"
        btnCheckStatus.Size = New Size(202, 54)
        btnCheckStatus.TabIndex = 9
        btnCheckStatus.Text = "Check Status"
        btnCheckStatus.UseVisualStyleBackColor = False
        ' 
        ' btnViewParticipantDetails
        ' 
        btnViewParticipantDetails.AutoSize = True
        btnViewParticipantDetails.BackColor = Color.DarkGray
        btnViewParticipantDetails.Font = New Font("Stencil", 13.8F)
        btnViewParticipantDetails.Location = New Point(270, 471)
        btnViewParticipantDetails.Name = "btnViewParticipantDetails"
        btnViewParticipantDetails.Size = New Size(327, 54)
        btnViewParticipantDetails.TabIndex = 10
        btnViewParticipantDetails.Text = "View Participant Details"
        btnViewParticipantDetails.UseVisualStyleBackColor = False
        ' 
        ' btnClearParticipant
        ' 
        btnClearParticipant.AutoSize = True
        btnClearParticipant.BackColor = Color.DarkGray
        btnClearParticipant.Font = New Font("Stencil", 13.8F)
        btnClearParticipant.Location = New Point(20, 476)
        btnClearParticipant.Name = "btnClearParticipant"
        btnClearParticipant.Size = New Size(244, 54)
        btnClearParticipant.TabIndex = 11
        btnClearParticipant.Text = "Clear Participant"
        btnClearParticipant.UseVisualStyleBackColor = False
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Location = New Point(12, 76)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(1184, 591)
        TabControl1.TabIndex = 13
        ' 
        ' TabPage1
        ' 
        TabPage1.BackColor = Color.Gainsboro
        TabPage1.Controls.Add(lblNote)
        TabPage1.Controls.Add(lblProgramme)
        TabPage1.Controls.Add(lblTypeOfParticipant)
        TabPage1.Controls.Add(lblDate)
        TabPage1.Controls.Add(lblParticipantPhoneNum)
        TabPage1.Controls.Add(lblParticipantName)
        TabPage1.Controls.Add(lblParticipantID)
        TabPage1.Controls.Add(btnClearParticipant)
        TabPage1.Controls.Add(txtParticipantID)
        TabPage1.Controls.Add(btnViewParticipantDetails)
        TabPage1.Controls.Add(txtParticipantName)
        TabPage1.Controls.Add(btnCheckStatus)
        TabPage1.Controls.Add(txtParticipantPhone)
        TabPage1.Controls.Add(btnCancelReg)
        TabPage1.Controls.Add(dtpParticipantDOB)
        TabPage1.Controls.Add(btnRegister)
        TabPage1.Controls.Add(cboType)
        TabPage1.Controls.Add(txtNote)
        TabPage1.Controls.Add(cboProgramme)
        TabPage1.Controls.Add(lstParticipants)
        TabPage1.Location = New Point(4, 29)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(1176, 558)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Participants"
        ' 
        ' lblNote
        ' 
        lblNote.AutoSize = True
        lblNote.Location = New Point(20, 299)
        lblNote.Name = "lblNote"
        lblNote.Size = New Size(42, 20)
        lblNote.TabIndex = 21
        lblNote.Text = "Note"
        ' 
        ' lblProgramme
        ' 
        lblProgramme.AutoSize = True
        lblProgramme.Location = New Point(20, 247)
        lblProgramme.Name = "lblProgramme"
        lblProgramme.Size = New Size(87, 20)
        lblProgramme.TabIndex = 20
        lblProgramme.Text = "Programme"
        ' 
        ' lblTypeOfParticipant
        ' 
        lblTypeOfParticipant.AutoSize = True
        lblTypeOfParticipant.Location = New Point(20, 199)
        lblTypeOfParticipant.Name = "lblTypeOfParticipant"
        lblTypeOfParticipant.Size = New Size(132, 20)
        lblTypeOfParticipant.TabIndex = 19
        lblTypeOfParticipant.Text = "Type of Participant"
        ' 
        ' lblDate
        ' 
        lblDate.AutoSize = True
        lblDate.Location = New Point(20, 154)
        lblDate.Name = "lblDate"
        lblDate.Size = New Size(94, 20)
        lblDate.TabIndex = 18
        lblDate.Text = "Date of Birth"
        ' 
        ' lblParticipantPhoneNum
        ' 
        lblParticipantPhoneNum.AutoSize = True
        lblParticipantPhoneNum.Location = New Point(20, 115)
        lblParticipantPhoneNum.Name = "lblParticipantPhoneNum"
        lblParticipantPhoneNum.Size = New Size(182, 20)
        lblParticipantPhoneNum.TabIndex = 17
        lblParticipantPhoneNum.Text = "Participant Phone Number"
        ' 
        ' lblParticipantName
        ' 
        lblParticipantName.AutoSize = True
        lblParticipantName.Location = New Point(20, 70)
        lblParticipantName.Name = "lblParticipantName"
        lblParticipantName.Size = New Size(79, 20)
        lblParticipantName.TabIndex = 16
        lblParticipantName.Text = "Participant"
        ' 
        ' lblParticipantID
        ' 
        lblParticipantID.AutoSize = True
        lblParticipantID.Location = New Point(20, 24)
        lblParticipantID.Name = "lblParticipantID"
        lblParticipantID.Size = New Size(103, 20)
        lblParticipantID.TabIndex = 15
        lblParticipantID.Text = "Parrticipant ID"
        ' 
        ' lstParticipants
        ' 
        lstParticipants.FormattingEnabled = True
        lstParticipants.Location = New Point(622, 6)
        lstParticipants.Name = "lstParticipants"
        lstParticipants.Size = New Size(524, 524)
        lstParticipants.TabIndex = 14
        ' 
        ' TabPage2
        ' 
        TabPage2.BackColor = Color.Gainsboro
        TabPage2.Controls.Add(lblDepartmant)
        TabPage2.Controls.Add(lblRole)
        TabPage2.Controls.Add(lblStaffDate)
        TabPage2.Controls.Add(lblStafPhoneNum)
        TabPage2.Controls.Add(lblStaffName)
        TabPage2.Controls.Add(lblStaffID)
        TabPage2.Controls.Add(btnClearStaff)
        TabPage2.Controls.Add(btnViewStaffDetails)
        TabPage2.Controls.Add(btnViewParticipants)
        TabPage2.Controls.Add(btnAddStaff)
        TabPage2.Controls.Add(cboDepartment)
        TabPage2.Controls.Add(cboRole)
        TabPage2.Controls.Add(dtpStaffDOB)
        TabPage2.Controls.Add(txtStaffPhone)
        TabPage2.Controls.Add(txtStaffName)
        TabPage2.Controls.Add(txtStaffID)
        TabPage2.Controls.Add(lstStaff)
        TabPage2.Location = New Point(4, 29)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(1176, 558)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Staff"
        ' 
        ' lblDepartmant
        ' 
        lblDepartmant.AutoSize = True
        lblDepartmant.Location = New Point(29, 278)
        lblDepartmant.Name = "lblDepartmant"
        lblDepartmant.Size = New Size(89, 20)
        lblDepartmant.TabIndex = 11
        lblDepartmant.Text = "Department"
        ' 
        ' lblRole
        ' 
        lblRole.AutoSize = True
        lblRole.Location = New Point(29, 231)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(39, 20)
        lblRole.TabIndex = 11
        lblRole.Text = "Role"
        ' 
        ' lblStaffDate
        ' 
        lblStaffDate.AutoSize = True
        lblStaffDate.Location = New Point(29, 184)
        lblStaffDate.Name = "lblStaffDate"
        lblStaffDate.Size = New Size(41, 20)
        lblStaffDate.TabIndex = 11
        lblStaffDate.Text = "Date"
        ' 
        ' lblStafPhoneNum
        ' 
        lblStafPhoneNum.AutoSize = True
        lblStafPhoneNum.Location = New Point(29, 133)
        lblStafPhoneNum.Name = "lblStafPhoneNum"
        lblStafPhoneNum.Size = New Size(143, 20)
        lblStafPhoneNum.TabIndex = 11
        lblStafPhoneNum.Text = "Staff Phone Number"
        ' 
        ' lblStaffName
        ' 
        lblStaffName.AutoSize = True
        lblStaffName.Location = New Point(29, 83)
        lblStaffName.Name = "lblStaffName"
        lblStaffName.Size = New Size(84, 20)
        lblStaffName.TabIndex = 11
        lblStaffName.Text = "Staff Name"
        ' 
        ' lblStaffID
        ' 
        lblStaffID.AutoSize = True
        lblStaffID.Location = New Point(29, 35)
        lblStaffID.Name = "lblStaffID"
        lblStaffID.Size = New Size(59, 20)
        lblStaffID.TabIndex = 11
        lblStaffID.Text = "Staff ID"
        ' 
        ' btnClearStaff
        ' 
        btnClearStaff.AutoSize = True
        btnClearStaff.BackColor = Color.DarkGray
        btnClearStaff.Font = New Font("Stencil", 18F)
        btnClearStaff.Location = New Point(6, 443)
        btnClearStaff.Name = "btnClearStaff"
        btnClearStaff.Size = New Size(213, 45)
        btnClearStaff.TabIndex = 9
        btnClearStaff.Text = "Clear Staff"
        btnClearStaff.UseVisualStyleBackColor = False
        ' 
        ' btnViewStaffDetails
        ' 
        btnViewStaffDetails.AutoSize = True
        btnViewStaffDetails.BackColor = Color.DarkGray
        btnViewStaffDetails.Font = New Font("Stencil", 18F)
        btnViewStaffDetails.Location = New Point(234, 362)
        btnViewStaffDetails.Name = "btnViewStaffDetails"
        btnViewStaffDetails.Size = New Size(321, 45)
        btnViewStaffDetails.TabIndex = 8
        btnViewStaffDetails.Text = "View Staff Details"
        btnViewStaffDetails.UseVisualStyleBackColor = False
        ' 
        ' btnViewParticipants
        ' 
        btnViewParticipants.AutoSize = True
        btnViewParticipants.BackColor = Color.DarkGray
        btnViewParticipants.Font = New Font("Stencil", 18F)
        btnViewParticipants.Location = New Point(234, 443)
        btnViewParticipants.Name = "btnViewParticipants"
        btnViewParticipants.Size = New Size(318, 45)
        btnViewParticipants.TabIndex = 7
        btnViewParticipants.Text = "View Participants"
        btnViewParticipants.UseVisualStyleBackColor = False
        ' 
        ' btnAddStaff
        ' 
        btnAddStaff.AutoSize = True
        btnAddStaff.BackColor = Color.DarkGray
        btnAddStaff.Font = New Font("Stencil", 18F)
        btnAddStaff.Location = New Point(6, 362)
        btnAddStaff.Name = "btnAddStaff"
        btnAddStaff.Size = New Size(178, 45)
        btnAddStaff.TabIndex = 6
        btnAddStaff.Text = "Add Staff"
        btnAddStaff.UseVisualStyleBackColor = False
        ' 
        ' cboDepartment
        ' 
        cboDepartment.FormattingEnabled = True
        cboDepartment.Location = New Point(290, 275)
        cboDepartment.Name = "cboDepartment"
        cboDepartment.Size = New Size(151, 28)
        cboDepartment.TabIndex = 5
        ' 
        ' cboRole
        ' 
        cboRole.FormattingEnabled = True
        cboRole.Location = New Point(290, 228)
        cboRole.Name = "cboRole"
        cboRole.Size = New Size(151, 28)
        cboRole.TabIndex = 4
        ' 
        ' dtpStaffDOB
        ' 
        dtpStaffDOB.Location = New Point(290, 179)
        dtpStaffDOB.Name = "dtpStaffDOB"
        dtpStaffDOB.Size = New Size(250, 27)
        dtpStaffDOB.TabIndex = 3
        ' 
        ' txtStaffPhone
        ' 
        txtStaffPhone.Location = New Point(290, 130)
        txtStaffPhone.Name = "txtStaffPhone"
        txtStaffPhone.Size = New Size(125, 27)
        txtStaffPhone.TabIndex = 2
        ' 
        ' txtStaffName
        ' 
        txtStaffName.Location = New Point(290, 80)
        txtStaffName.Name = "txtStaffName"
        txtStaffName.Size = New Size(125, 27)
        txtStaffName.TabIndex = 1
        ' 
        ' txtStaffID
        ' 
        txtStaffID.Location = New Point(290, 32)
        txtStaffID.Name = "txtStaffID"
        txtStaffID.Size = New Size(125, 27)
        txtStaffID.TabIndex = 0
        ' 
        ' lstStaff
        ' 
        lstStaff.FormattingEnabled = True
        lstStaff.Location = New Point(561, 25)
        lstStaff.Name = "lstStaff"
        lstStaff.Size = New Size(579, 484)
        lstStaff.TabIndex = 10
        ' 
        ' btnTitle
        ' 
        btnTitle.AutoSize = True
        btnTitle.Font = New Font("Stencil", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTitle.Location = New Point(363, 9)
        btnTitle.Name = "btnTitle"
        btnTitle.Size = New Size(492, 35)
        btnTitle.TabIndex = 14
        btnTitle.Text = "AMANDLA SOCIAL ENTERPRISES"
        ' 
        ' txtSubHeading
        ' 
        txtSubHeading.AutoSize = True
        txtSubHeading.Location = New Point(625, 53)
        txtSubHeading.Name = "txtSubHeading"
        txtSubHeading.Size = New Size(230, 20)
        txtSubHeading.TabIndex = 15
        txtSubHeading.Text = "Programme Management System"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ControlDarkDark
        ClientSize = New Size(1289, 692)
        Controls.Add(txtSubHeading)
        Controls.Add(btnTitle)
        Controls.Add(TabControl1)
        Name = "Form1"
        Text = "0604245760086 GIFT MATASSA"
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        TabPage2.ResumeLayout(False)
        TabPage2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtParticipantID As TextBox
    Friend WithEvents txtParticipantName As TextBox
    Friend WithEvents txtParticipantPhone As TextBox
    Friend WithEvents dtpParticipantDOB As DateTimePicker
    Friend WithEvents cboType As ComboBox
    Friend WithEvents cboProgramme As ComboBox
    Friend WithEvents txtNote As TextBox
    Friend WithEvents btnRegister As Button
    Friend WithEvents btnCancelReg As Button
    Friend WithEvents btnCheckStatus As Button
    Friend WithEvents btnViewParticipantDetails As Button
    Friend WithEvents btnClearParticipant As Button

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents lstParticipants As ListBox
    Friend WithEvents btnClearStaff As Button
    Friend WithEvents btnViewStaffDetails As Button
    Friend WithEvents btnViewParticipants As Button
    Friend WithEvents btnAddStaff As Button
    Friend WithEvents cboDepartment As ComboBox
    Friend WithEvents cboRole As ComboBox
    Friend WithEvents dtpStaffDOB As DateTimePicker
    Friend WithEvents txtStaffPhone As TextBox
    Friend WithEvents txtStaffName As TextBox
    Friend WithEvents txtStaffID As TextBox
    Friend WithEvents lstStaff As ListBox
    Friend WithEvents lblParticipantName As Label
    Friend WithEvents lblParticipantID As Label
    Friend WithEvents lblDate As Label
    Friend WithEvents lblParticipantPhoneNum As Label
    Friend WithEvents lblTypeOfParticipant As Label
    Friend WithEvents lblNote As Label
    Friend WithEvents lblProgramme As Label
    Friend WithEvents lblDepartmant As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents lblStaffDate As Label
    Friend WithEvents lblStafPhoneNum As Label
    Friend WithEvents lblStaffName As Label
    Friend WithEvents lblStaffID As Label
    Friend WithEvents btnTitle As Label
    Friend WithEvents txtSubHeading As Label

End Class
