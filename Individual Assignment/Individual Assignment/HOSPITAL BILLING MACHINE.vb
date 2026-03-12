Public Class HOSPITAL_BILLING_MACHINE

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click

        Dim wardRate As Double
        Dim days As Integer
        Dim wardCharges As Double
        Dim treatmentCharges As Double = 0
        Dim subtotal As Double
        Dim vat As Double
        Dim finalBill As Double

        ' Get number of days
        days = Val(txtDays.Text)

        ' Determine ward rate
        If rbGeneral.Checked Then
            wardRate = 200
        ElseIf rbSemi.Checked Then
            wardRate = 350
        ElseIf rbPrivate.Checked Then
            wardRate = 500
        End If

        ' Ward charges
        wardCharges = wardRate * days

        ' Optional services
        If chkLab.Checked Then
            treatmentCharges = treatmentCharges + 150
        End If

        If chkXRay.Checked Then
            treatmentCharges = treatmentCharges + 100
        End If

        If chkSurgery.Checked Then
            treatmentCharges = treatmentCharges + 1000
        End If

        ' Subtotal
        subtotal = wardCharges + treatmentCharges

        ' VAT 12%
        vat = subtotal * 0.12

        ' Final bill
        finalBill = subtotal + vat

        ' Display results
        lblWard.Text = "Ward Charges: " & wardCharges
        lblTreatment.Text = "Treatment Charges: " & treatmentCharges
        lblSubTotal.Text = "Subtotal: " & subtotal
        lblVAT.Text = "VAT: " & vat
        lblFinal.Text = "Final Bill: " & finalBill

        ' Premium message
        If finalBill > 5000 Then
            MessageBox.Show("Premium Billing Category")
        End If

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        DashBoard.Show()
        Me.Hide()
    End Sub
End Class