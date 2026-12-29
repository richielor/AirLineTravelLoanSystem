
Public Class DashboardForm
        ' Closes the Dashboard and returns to the Login Form
        Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
            Me.DialogResult = DialogResult.OK
        End Sub
End Class