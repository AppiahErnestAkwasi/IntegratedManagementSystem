Public Class StudentLoan
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btnRepayment.Enabled = False
    End Sub
    Private Sub btnCheck_Click(sender As Object, e As EventArgs) Handles btnCheck.Click

        Dim gpa As Double
        Dim income As Double

        gpa = Val(txtGPA.Text)
        income = Val(txtIncome.Text)

        If gpa >= 2.5 And income < 40000 Then
            lblStatus.Text = "Eligible for Loan"
            btnRepayment.Enabled = True
        Else
            lblStatus.Text = "Loan Application Rejected"
            btnRepayment.Enabled = False
        End If

    End Sub
    Private Sub btnRepayment_Click(sender As Object, e As EventArgs) Handles btnRepayment.Click

        Dim P As Double
        Dim r As Double
        Dim n As Integer
        Dim M As Double
        Dim total As Double

        P = Val(txtLoanAmount.Text)
        r = 0.08 / 12
        n = 60

        M = P * r * (1 + r) ^ n / ((1 + r) ^ n - 1)
        total = M * n

        lblMonthlyRepay.Text = M.ToString("F2")
        lblTotalRepay.Text = total.ToString("F2")

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        DashBoard.Show()
        Me.Hide()
    End Sub
End Class