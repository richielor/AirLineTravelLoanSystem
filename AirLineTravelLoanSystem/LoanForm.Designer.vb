<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoanForm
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
        txtApplicantName = New TextBox()
        txtIncome = New TextBox()
        txtLoanAmount = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        results = New Label()
        btnCheck = New Button()
        btnRepayment = New Button()
        btnBack = New Button()
        nudYears = New NumericUpDown()
        Label4 = New Label()
        Panel1 = New Panel()
        Label5 = New Label()
        CType(nudYears, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' txtApplicantName
        ' 
        txtApplicantName.Location = New Point(114, 63)
        txtApplicantName.Name = "txtApplicantName"
        txtApplicantName.PlaceholderText = "Please Enter Your Name"
        txtApplicantName.Size = New Size(185, 23)
        txtApplicantName.TabIndex = 0
        ' 
        ' txtIncome
        ' 
        txtIncome.Location = New Point(114, 123)
        txtIncome.Name = "txtIncome"
        txtIncome.PlaceholderText = "Please Enter Your Income(3500)"
        txtIncome.Size = New Size(185, 23)
        txtIncome.TabIndex = 1
        ' 
        ' txtLoanAmount
        ' 
        txtLoanAmount.Location = New Point(114, 184)
        txtLoanAmount.Name = "txtLoanAmount"
        txtLoanAmount.PlaceholderText = "Please Enter Amount"
        txtLoanAmount.Size = New Size(185, 23)
        txtLoanAmount.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(83, 45)
        Label1.Name = "Label1"
        Label1.Size = New Size(96, 15)
        Label1.TabIndex = 3
        Label1.Text = "Applicant Name:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(83, 105)
        Label2.Name = "Label2"
        Label2.Size = New Size(50, 15)
        Label2.TabIndex = 4
        Label2.Text = "Income:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(83, 166)
        Label3.Name = "Label3"
        Label3.Size = New Size(112, 15)
        Label3.TabIndex = 5
        Label3.Text = "Amount Requested:"
        ' 
        ' results
        ' 
        results.AutoSize = True
        results.Location = New Point(3, 9)
        results.Name = "results"
        results.Size = New Size(47, 15)
        results.TabIndex = 6
        results.Text = "Results:"
        ' 
        ' btnCheck
        ' 
        btnCheck.Location = New Point(57, 288)
        btnCheck.Name = "btnCheck"
        btnCheck.Size = New Size(107, 23)
        btnCheck.TabIndex = 7
        btnCheck.Text = "Check Eligibility"
        btnCheck.UseVisualStyleBackColor = True
        ' 
        ' btnRepayment
        ' 
        btnRepayment.Enabled = False
        btnRepayment.Location = New Point(187, 289)
        btnRepayment.Name = "btnRepayment"
        btnRepayment.Size = New Size(125, 23)
        btnRepayment.TabIndex = 8
        btnRepayment.Text = "Loan Repayment"
        btnRepayment.UseVisualStyleBackColor = True
        ' 
        ' btnBack
        ' 
        btnBack.Location = New Point(338, 290)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(75, 23)
        btnBack.TabIndex = 9
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' nudYears
        ' 
        nudYears.Location = New Point(114, 248)
        nudYears.Maximum = New Decimal(New Integer() {60, 0, 0, 0})
        nudYears.Name = "nudYears"
        nudYears.Size = New Size(120, 23)
        nudYears.TabIndex = 10
        nudYears.Value = New Decimal(New Integer() {2, 0, 0, 0})
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(83, 230)
        Label4.Name = "Label4"
        Label4.Size = New Size(119, 15)
        Label4.TabIndex = 11
        Label4.Text = "Years of Employment"
        ' 
        ' Panel1
        ' 
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(results)
        Panel1.Location = New Point(12, 317)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(468, 111)
        Panel1.TabIndex = 12
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Snap ITC", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(124, 9)
        Label5.Name = "Label5"
        Label5.Size = New Size(374, 27)
        Label5.TabIndex = 13
        Label5.Text = "LOAN APPLICATION FORM"
        ' 
        ' LoanForm
        ' 
        AcceptButton = btnCheck
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(551, 435)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(nudYears)
        Controls.Add(btnBack)
        Controls.Add(btnRepayment)
        Controls.Add(btnCheck)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtLoanAmount)
        Controls.Add(txtIncome)
        Controls.Add(txtApplicantName)
        Controls.Add(Panel1)
        Name = "LoanForm"
        StartPosition = FormStartPosition.CenterParent
        Text = "LoanForm"
        CType(nudYears, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtApplicantName As TextBox
    Friend WithEvents txtIncome As TextBox
    Friend WithEvents txtLoanAmount As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents results As Label
    Friend WithEvents btnCheck As Button
    Friend WithEvents btnRepayment As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents nudYears As NumericUpDown
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label5 As Label
End Class
