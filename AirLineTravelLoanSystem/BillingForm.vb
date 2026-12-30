Public Class BillingForm
    ' Fill the travel class list when the form opens
    Private Sub BillingForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboClass.Items.AddRange(New String() {"Economy Class", "Business Class", "First Class"})
        cboClass.SelectedIndex = 0
    End Sub

    ' Calculate and display the passenger's bill
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        If String.IsNullOrWhiteSpace(txtPassengerName.Text) Then
            MessageBox.Show("Please enter the passenger name.")
            Return
        End If

        ' Price per passenger for the selected class
        Dim price As Decimal
        Select Case cboClass.SelectedIndex
            Case 0
                price = 500D
            Case 1
                price = 900D
            Case Else
                price = 1500D
        End Select

        ' Cost of selected services for one passenger
        Dim services As Decimal = 0D
        If chkBaggage.Checked Then services += 100D
        If chkMeal.Checked Then services += 80D
        If chkPriority.Checked Then services += 120D

        Dim passengers As Integer = CInt(nudPassengers.Value)
        Dim ticketCharges As Decimal = price * passengers
        Dim serviceCharges As Decimal = services * passengers
        Dim subtotal As Decimal = ticketCharges + serviceCharges
        Dim vat As Decimal = subtotal * 0.15D
        Dim finalBill As Decimal = subtotal + vat

        Results.Text = "Passenger: " & txtPassengerName.Text.Trim() & vbCrLf &
                         "Ticket Charges: " & ticketCharges.ToString("N2") & vbCrLf &
                         "Service Charges: " & serviceCharges.ToString("N2") & vbCrLf &
                         "Subtotal: " & subtotal.ToString("N2") & vbCrLf &
                         "VAT (15%): " & vat.ToString("N2") & vbCrLf &
                         "Final Bill: " & finalBill.ToString("N2")

        If finalBill > 10000D Then
            MessageBox.Show("Premium Airline Booking Category For This Class")
        End If
    End Sub

    ' Return to the Dashboard
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub

    Private Sub txtPassengerName_TextChanged(sender As Object, e As EventArgs) Handles txtPassengerName.TextChanged

    End Sub
End Class