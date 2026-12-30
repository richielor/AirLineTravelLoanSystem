
Public Class DashboardForm
    ' Closes the Dashboard and returns to the Login Form
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub btnBilling_Click(sender As Object, e As EventArgs) Handles btnBilling.Click
        Using billing As New BillingForm()
            billing.ShowDialog()
        End Using
    End Sub

    Private Sub btnLoan_Click(sender As Object, e As EventArgs) Handles btnLoan.Click
        Using loan As New LoanForm()
            loan.ShowDialog()
        End Using
    End Sub
End Class