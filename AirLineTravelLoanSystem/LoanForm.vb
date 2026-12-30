Public Class LoanForm
    Private Sub btnCheck_Click(sender As Object, e As EventArgs) Handles btnCheck.Click
        btnRepayment.Enabled = False
        results.Text = ""

        Dim income As Decimal
        Dim amount As Decimal

        If String.IsNullOrWhiteSpace(txtApplicantName.Text) Then
            MessageBox.Show("Please enter the applicant name.")
            Return
        End If
        If Not Decimal.TryParse(txtIncome.Text, income) OrElse income < 0 Then
            MessageBox.Show("Please enter a valid monthly income.")
            Return
        End If
        If Not Decimal.TryParse(txtLoanAmount.Text, amount) OrElse amount <= 0 Then
            MessageBox.Show("Please enter a valid loan amount.")
            Return
        End If

        ' Both conditions must be met
        If income >= 3500D AndAlso nudYears.Value >= 2 Then
            btnRepayment.Enabled = True
            results.Text = "Eligible for a loan"
        Else
            results.Text = "Loan Application Rejected"
            MessageBox.Show("Loan Application Rejected")
        End If
    End Sub

    Private Sub btnRepayment_Click(sender As Object, e As EventArgs) Handles btnRepayment.Click
        Dim p As Double = CDbl(Decimal.Parse(txtLoanAmount.Text))
        Dim r As Double = 0.14 / 12
        Dim n As Integer = 24
        Dim factor As Double = Math.Pow(1 + r, n)
        Dim monthly As Double = p * r * factor / (factor - 1)
        Dim total As Double = monthly * n

        results.Text = "Applicant: " & txtApplicantName.Text.Trim() & vbCrLf &
                         "Monthly Repayment: " & monthly.ToString("N2") & vbCrLf &
                         "Total Repayment: " & total.ToString("N2")
    End Sub
    Private Sub InputChanged(sender As Object, e As EventArgs) Handles txtApplicantName.TextChanged,
        txtIncome.TextChanged, txtLoanAmount.TextChanged, nudYears.ValueChanged
        btnRepayment.Enabled = False
        results.Text = ""
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub
End Class