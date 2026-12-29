<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DashboardForm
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
        btnBilling = New Button()
        btnLogout = New Button()
        btnLoan = New Button()
        SuspendLayout()
        ' 
        ' btnBilling
        ' 
        btnBilling.Location = New Point(74, 34)
        btnBilling.Name = "btnBilling"
        btnBilling.Size = New Size(168, 23)
        btnBilling.TabIndex = 0
        btnBilling.Text = "Airline Ticket Billing"
        btnBilling.UseVisualStyleBackColor = True
        ' 
        ' btnLogout
        ' 
        btnLogout.Location = New Point(102, 133)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(75, 23)
        btnLogout.TabIndex = 0
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = True
        ' 
        ' btnLoan
        ' 
        btnLoan.Location = New Point(74, 70)
        btnLoan.Name = "btnLoan"
        btnLoan.Size = New Size(168, 23)
        btnLoan.TabIndex = 0
        btnLoan.Text = "Travel Loan Management"
        btnLoan.UseVisualStyleBackColor = True
        ' 
        ' DashboardForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnLoan)
        Controls.Add(btnLogout)
        Controls.Add(btnBilling)
        Name = "DashboardForm"
        Text = "DashboardForm"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnBilling As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnLoan As Button
End Class
