Imports System.Security.Cryptography.X509Certificates

Public Class Form1
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs)

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub PictureBox1_Click_1(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim username As String = "admin"
            Dim password As String = "level300"

            If txtUsername.Text = username And txtPassword.Text = password Then

                Dim dashboard As New DashBoard
                dashboard.Show()
                Me.Hide()
            Else
                MessageBox.Show("Invalid Login Credentials", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Sub
    End Class
