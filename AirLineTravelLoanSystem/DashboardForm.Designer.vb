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
        Label1 = New Label()
        SuspendLayout()
        ' 
        ' btnBilling
        ' 
        btnBilling.Location = New Point(171, 60)
        btnBilling.Name = "btnBilling"
        btnBilling.Size = New Size(197, 32)
        btnBilling.TabIndex = 0
        btnBilling.Text = "Airline Ticket Billing"
        btnBilling.UseVisualStyleBackColor = True
        ' 
        ' btnLogout
        ' 
        btnLogout.Location = New Point(223, 186)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(75, 26)
        btnLogout.TabIndex = 0
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = True
        ' 
        ' btnLoan
        ' 
        btnLoan.Location = New Point(171, 121)
        btnLoan.Name = "btnLoan"
        btnLoan.Size = New Size(197, 35)
        btnLoan.TabIndex = 0
        btnLoan.Text = "Travel Loan Management"
        btnLoan.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(238))
        Label1.Location = New Point(93, 21)
        Label1.Name = "Label1"
        Label1.Size = New Size(377, 24)
        Label1.TabIndex = 1
        Label1.Text = "AIRLINE and TRAVEL LOAN SYSTEM"
        ' 
        ' DashboardForm
        ' 
        AcceptButton = btnLogout
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(571, 293)
        Controls.Add(Label1)
        Controls.Add(btnLoan)
        Controls.Add(btnLogout)
        Controls.Add(btnBilling)
        Name = "DashboardForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "DashboardForm"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnBilling As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnLoan As Button
    Friend WithEvents Label1 As Label
End Class
