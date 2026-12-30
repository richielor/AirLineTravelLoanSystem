Public Class Form1
    ' Checks the hardcoded credentials and opens the Dashboard
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text = "Admin" AndAlso txtPassword.Text = "admin123." Then
            Hide()

            Using dashboard As New DashboardForm
                If dashboard.ShowDialog = DialogResult.OK Then
                    ' The user logged out, so show a blank login form again
                    txtUsername.Clear()
                    txtPassword.Clear()
                    Show()
                    txtUsername.Focus()
                Else
                    ' The Dashboard was closed with X, so exit
                    Close()
                End If
            End Using
        Else
            MessageBox.Show("Invalid Login Credentials")
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub chkShowpassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowpassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowpassword.Checked
    End Sub
End Class
