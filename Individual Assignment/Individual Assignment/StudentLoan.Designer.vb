<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class StudentLoan
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        txtStudentName = New TextBox()
        txtGPA = New TextBox()
        txtIncome = New TextBox()
        txtLoanAmount = New TextBox()
        btnCheck = New Button()
        btnRepayment = New Button()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        lblStatus = New TextBox()
        lblMonthlyRepay = New TextBox()
        lblTotalRepay = New TextBox()
        Button1 = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(74, 23)
        Label1.Name = "Label1"
        Label1.Size = New Size(300, 24)
        Label1.TabIndex = 0
        Label1.Text = "STUDENT LOAN APPLICATION"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(27, 79)
        Label2.Name = "Label2"
        Label2.Size = New Size(125, 25)
        Label2.TabIndex = 1
        Label2.Text = "Student Name"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(65, 137)
        Label3.Name = "Label3"
        Label3.Size = New Size(45, 25)
        Label3.TabIndex = 2
        Label3.Text = "GPA"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(27, 193)
        Label4.Name = "Label4"
        Label4.Size = New Size(191, 25)
        Label4.TabIndex = 3
        Label4.Text = "Family  Annual Income"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(27, 244)
        Label5.Name = "Label5"
        Label5.Size = New Size(188, 25)
        Label5.TabIndex = 4
        Label5.Text = "Loan Amount Request"
        ' 
        ' txtStudentName
        ' 
        txtStudentName.Location = New Point(160, 79)
        txtStudentName.Name = "txtStudentName"
        txtStudentName.Size = New Size(150, 31)
        txtStudentName.TabIndex = 5
        ' 
        ' txtGPA
        ' 
        txtGPA.Location = New Point(116, 134)
        txtGPA.Name = "txtGPA"
        txtGPA.Size = New Size(150, 31)
        txtGPA.TabIndex = 6
        ' 
        ' txtIncome
        ' 
        txtIncome.Location = New Point(224, 190)
        txtIncome.Name = "txtIncome"
        txtIncome.Size = New Size(150, 31)
        txtIncome.TabIndex = 7
        ' 
        ' txtLoanAmount
        ' 
        txtLoanAmount.Location = New Point(221, 244)
        txtLoanAmount.Name = "txtLoanAmount"
        txtLoanAmount.Size = New Size(150, 31)
        txtLoanAmount.TabIndex = 8
        ' 
        ' btnCheck
        ' 
        btnCheck.Location = New Point(56, 299)
        btnCheck.Name = "btnCheck"
        btnCheck.Size = New Size(159, 44)
        btnCheck.TabIndex = 9
        btnCheck.Text = "Check Eligibility"
        btnCheck.UseVisualStyleBackColor = True
        ' 
        ' btnRepayment
        ' 
        btnRepayment.Location = New Point(224, 299)
        btnRepayment.Name = "btnRepayment"
        btnRepayment.Size = New Size(181, 44)
        btnRepayment.TabIndex = 11
        btnRepayment.Text = "Calculate Payment"
        btnRepayment.UseVisualStyleBackColor = True
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(27, 366)
        Label8.Name = "Label8"
        Label8.Size = New Size(135, 25)
        Label8.TabIndex = 13
        Label8.Text = "Eligibility Status"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(27, 427)
        Label9.Name = "Label9"
        Label9.Size = New Size(159, 25)
        Label9.TabIndex = 14
        Label9.Text = "Repayment Details"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(27, 484)
        Label10.Name = "Label10"
        Label10.Size = New Size(172, 25)
        Label10.TabIndex = 15
        Label10.Text = "Monthly Repayment"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(27, 537)
        Label11.Name = "Label11"
        Label11.Size = New Size(143, 25)
        Label11.TabIndex = 16
        Label11.Text = "Total Repayment"
        ' 
        ' lblStatus
        ' 
        lblStatus.Location = New Point(181, 366)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(150, 31)
        lblStatus.TabIndex = 17
        ' 
        ' lblMonthlyRepay
        ' 
        lblMonthlyRepay.Location = New Point(221, 484)
        lblMonthlyRepay.Name = "lblMonthlyRepay"
        lblMonthlyRepay.Size = New Size(150, 31)
        lblMonthlyRepay.TabIndex = 18
        ' 
        ' lblTotalRepay
        ' 
        lblTotalRepay.Location = New Point(193, 537)
        lblTotalRepay.Name = "lblTotalRepay"
        lblTotalRepay.Size = New Size(150, 31)
        lblTotalRepay.TabIndex = 19
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(435, 559)
        Button1.Name = "Button1"
        Button1.Size = New Size(112, 46)
        Button1.TabIndex = 20
        Button1.Text = "Back"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' StudentLoan
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(224), CByte(192))
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(573, 617)
        Controls.Add(Button1)
        Controls.Add(lblTotalRepay)
        Controls.Add(lblMonthlyRepay)
        Controls.Add(lblStatus)
        Controls.Add(Label11)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(btnRepayment)
        Controls.Add(btnCheck)
        Controls.Add(txtLoanAmount)
        Controls.Add(txtIncome)
        Controls.Add(txtGPA)
        Controls.Add(txtStudentName)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "StudentLoan"
        Text = "StudentLoan"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents txtGPA As TextBox
    Friend WithEvents txtIncome As TextBox
    Friend WithEvents txtLoanAmount As TextBox
    Friend WithEvents btnCheck As Button
    Friend WithEvents btnRepayment As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents lblStatus As TextBox
    Friend WithEvents lblMonthlyRepay As TextBox
    Friend WithEvents lblTotalRepay As TextBox
    Friend WithEvents Button1 As Button
End Class
