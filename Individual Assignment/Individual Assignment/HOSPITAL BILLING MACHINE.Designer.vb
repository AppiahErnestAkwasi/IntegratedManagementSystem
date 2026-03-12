<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HOSPITAL_BILLING_MACHINE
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
        txtPatientName = New TextBox()
        txtDays = New TextBox()
        chkLab = New CheckBox()
        chkXRay = New CheckBox()
        chkSurgery = New CheckBox()
        lblFinal = New Label()
        Label6 = New Label()
        lblWard = New Label()
        lblTreatment = New Label()
        lblSubTotal = New Label()
        lblVAT = New Label()
        Label12 = New Label()
        btnCalculate = New Button()
        lblCategory = New Label()
        rbGeneral = New RadioButton()
        rbSemi = New RadioButton()
        rbPrivate = New RadioButton()
        Button1 = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 61)
        Label1.Name = "Label1"
        Label1.Size = New Size(117, 25)
        Label1.TabIndex = 0
        Label1.Text = "Patient Name"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 115)
        Label2.Name = "Label2"
        Label2.Size = New Size(96, 25)
        Label2.TabIndex = 1
        Label2.Text = "Ward Type"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(12, 181)
        Label3.Name = "Label3"
        Label3.Size = New Size(234, 25)
        Label3.TabIndex = 2
        Label3.Text = "Numbers Of Days Admitted"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(12, 221)
        Label4.Name = "Label4"
        Label4.Size = New Size(149, 25)
        Label4.TabIndex = 3
        Label4.Text = "Optional Services"
        ' 
        ' txtPatientName
        ' 
        txtPatientName.Location = New Point(135, 61)
        txtPatientName.Name = "txtPatientName"
        txtPatientName.Size = New Size(182, 31)
        txtPatientName.TabIndex = 4
        ' 
        ' txtDays
        ' 
        txtDays.Location = New Point(252, 175)
        txtDays.Name = "txtDays"
        txtDays.Size = New Size(182, 31)
        txtDays.TabIndex = 7
        ' 
        ' chkLab
        ' 
        chkLab.AutoSize = True
        chkLab.Location = New Point(180, 221)
        chkLab.Name = "chkLab"
        chkLab.Size = New Size(199, 29)
        chkLab.TabIndex = 8
        chkLab.Text = "Laboratory(Ghc 150)"
        chkLab.UseVisualStyleBackColor = True
        ' 
        ' chkXRay
        ' 
        chkXRay.AutoSize = True
        chkXRay.Location = New Point(180, 256)
        chkXRay.Name = "chkXRay"
        chkXRay.Size = New Size(160, 29)
        chkXRay.TabIndex = 9
        chkXRay.Text = "X-Ray(Ghc 100)"
        chkXRay.UseVisualStyleBackColor = True
        ' 
        ' chkSurgery
        ' 
        chkSurgery.AutoSize = True
        chkSurgery.Location = New Point(395, 221)
        chkSurgery.Name = "chkSurgery"
        chkSurgery.Size = New Size(174, 29)
        chkSurgery.TabIndex = 10
        chkSurgery.Text = "Surgery(Ghc 100)"
        chkSurgery.UseVisualStyleBackColor = True
        ' 
        ' lblFinal
        ' 
        lblFinal.AutoSize = True
        lblFinal.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblFinal.Location = New Point(14, 536)
        lblFinal.Name = "lblFinal"
        lblFinal.Size = New Size(86, 25)
        lblFinal.TabIndex = 11
        lblFinal.Text = "Final Bill:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Arial Narrow", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(193, 9)
        Label6.Name = "Label6"
        Label6.Size = New Size(261, 37)
        Label6.TabIndex = 13
        Label6.Text = "HOSPITAL BILLING"
        Label6.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblWard
        ' 
        lblWard.AutoSize = True
        lblWard.Location = New Point(12, 313)
        lblWard.Name = "lblWard"
        lblWard.Size = New Size(123, 25)
        lblWard.TabIndex = 15
        lblWard.Text = "Ward Charges"
        ' 
        ' lblTreatment
        ' 
        lblTreatment.AutoSize = True
        lblTreatment.Location = New Point(12, 369)
        lblTreatment.Name = "lblTreatment"
        lblTreatment.Size = New Size(159, 25)
        lblTreatment.TabIndex = 16
        lblTreatment.Text = "Treatment Charges"
        ' 
        ' lblSubTotal
        ' 
        lblSubTotal.AutoSize = True
        lblSubTotal.Location = New Point(14, 415)
        lblSubTotal.Name = "lblSubTotal"
        lblSubTotal.Size = New Size(80, 25)
        lblSubTotal.TabIndex = 17
        lblSubTotal.Text = "SubTotal"
        ' 
        ' lblVAT
        ' 
        lblVAT.AutoSize = True
        lblVAT.Location = New Point(12, 472)
        lblVAT.Name = "lblVAT"
        lblVAT.Size = New Size(92, 25)
        lblVAT.TabIndex = 18
        lblVAT.Text = "VAT (12%)"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(88, 497)
        Label12.Name = "Label12"
        Label12.Size = New Size(0, 25)
        Label12.TabIndex = 19
        ' 
        ' btnCalculate
        ' 
        btnCalculate.BackColor = Color.FromArgb(CByte(0), CByte(192), CByte(0))
        btnCalculate.Location = New Point(365, 575)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(133, 52)
        btnCalculate.TabIndex = 26
        btnCalculate.Text = "Calculate"
        btnCalculate.UseVisualStyleBackColor = False
        ' 
        ' lblCategory
        ' 
        lblCategory.AutoSize = True
        lblCategory.Location = New Point(124, 575)
        lblCategory.Name = "lblCategory"
        lblCategory.Size = New Size(0, 25)
        lblCategory.TabIndex = 27
        ' 
        ' rbGeneral
        ' 
        rbGeneral.AutoSize = True
        rbGeneral.Location = New Point(143, 100)
        rbGeneral.Name = "rbGeneral"
        rbGeneral.Size = New Size(148, 29)
        rbGeneral.TabIndex = 28
        rbGeneral.TabStop = True
        rbGeneral.Text = "General Ward "
        rbGeneral.UseVisualStyleBackColor = True
        ' 
        ' rbSemi
        ' 
        rbSemi.AutoSize = True
        rbSemi.Location = New Point(143, 135)
        rbSemi.Name = "rbSemi"
        rbSemi.Size = New Size(136, 29)
        rbSemi.TabIndex = 29
        rbSemi.TabStop = True
        rbSemi.Text = "Semi-Private"
        rbSemi.UseVisualStyleBackColor = True
        ' 
        ' rbPrivate
        ' 
        rbPrivate.AutoSize = True
        rbPrivate.Location = New Point(335, 108)
        rbPrivate.Name = "rbPrivate"
        rbPrivate.Size = New Size(90, 29)
        rbPrivate.TabIndex = 30
        rbPrivate.TabStop = True
        rbPrivate.Text = "Private"
        rbPrivate.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Red
        Button1.Location = New Point(523, 575)
        Button1.Name = "Button1"
        Button1.Size = New Size(112, 52)
        Button1.TabIndex = 31
        Button1.Text = "Back"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' HOSPITAL_BILLING_MACHINE
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        ClientSize = New Size(656, 650)
        Controls.Add(Button1)
        Controls.Add(rbPrivate)
        Controls.Add(rbSemi)
        Controls.Add(rbGeneral)
        Controls.Add(lblCategory)
        Controls.Add(btnCalculate)
        Controls.Add(Label12)
        Controls.Add(lblVAT)
        Controls.Add(lblSubTotal)
        Controls.Add(lblTreatment)
        Controls.Add(lblWard)
        Controls.Add(Label6)
        Controls.Add(lblFinal)
        Controls.Add(chkSurgery)
        Controls.Add(chkXRay)
        Controls.Add(chkLab)
        Controls.Add(txtDays)
        Controls.Add(txtPatientName)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "HOSPITAL_BILLING_MACHINE"
        StartPosition = FormStartPosition.CenterScreen
        Text = "HOSPITAL BILLING MACHINE"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtPatientName As TextBox
    Friend WithEvents txtDays As TextBox
    Friend WithEvents chkLab As CheckBox
    Friend WithEvents chkXRay As CheckBox
    Friend WithEvents chkSurgery As CheckBox
    Friend WithEvents lblFinal As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblWard As Label
    Friend WithEvents lblTreatment As Label
    Friend WithEvents lblSubTotal As Label
    Friend WithEvents lblVAT As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents btnCalculate As Button
    Friend WithEvents lblCategory As Label
    Friend WithEvents rbGeneral As RadioButton
    Friend WithEvents rbSemi As RadioButton
    Friend WithEvents rbPrivate As RadioButton
    Friend WithEvents Button1 As Button
End Class
