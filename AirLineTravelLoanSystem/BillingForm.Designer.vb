<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BillingForm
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
        txtPassengerName = New TextBox()
        cboClass = New ComboBox()
        nudPassengers = New NumericUpDown()
        Label1 = New Label()
        chkBaggage = New CheckBox()
        chkMeal = New CheckBox()
        chkPriority = New CheckBox()
        btnCalculate = New Button()
        btnBack = New Button()
        Results = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Panel1 = New Panel()
        CType(nudPassengers, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtPassengerName
        ' 
        txtPassengerName.Location = New Point(48, 59)
        txtPassengerName.Name = "txtPassengerName"
        txtPassengerName.PlaceholderText = "Please Your Name"
        txtPassengerName.Size = New Size(192, 23)
        txtPassengerName.TabIndex = 0
        ' 
        ' cboClass
        ' 
        cboClass.DropDownStyle = ComboBoxStyle.DropDownList
        cboClass.FormattingEnabled = True
        cboClass.Location = New Point(48, 122)
        cboClass.Name = "cboClass"
        cboClass.Size = New Size(192, 23)
        cboClass.TabIndex = 1
        ' 
        ' nudPassengers
        ' 
        nudPassengers.Location = New Point(48, 181)
        nudPassengers.Maximum = New Decimal(New Integer() {500, 0, 0, 0})
        nudPassengers.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        nudPassengers.Name = "nudPassengers"
        nudPassengers.Size = New Size(192, 23)
        nudPassengers.TabIndex = 2
        nudPassengers.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(48, 41)
        Label1.Name = "Label1"
        Label1.Size = New Size(126, 15)
        Label1.TabIndex = 3
        Label1.Text = "Lead Passenger Name:"
        ' 
        ' chkBaggage
        ' 
        chkBaggage.AutoSize = True
        chkBaggage.Location = New Point(292, 77)
        chkBaggage.Name = "chkBaggage"
        chkBaggage.Size = New Size(129, 19)
        chkBaggage.TabIndex = 4
        chkBaggage.Text = "Extra Baggage (100)"
        chkBaggage.UseVisualStyleBackColor = True
        ' 
        ' chkMeal
        ' 
        chkMeal.AutoSize = True
        chkMeal.Location = New Point(293, 107)
        chkMeal.Name = "chkMeal"
        chkMeal.Size = New Size(119, 19)
        chkMeal.TabIndex = 5
        chkMeal.Text = "In-Fligh Meal (80)"
        chkMeal.UseVisualStyleBackColor = True
        ' 
        ' chkPriority
        ' 
        chkPriority.AutoSize = True
        chkPriority.Location = New Point(293, 141)
        chkPriority.Name = "chkPriority"
        chkPriority.Size = New Size(144, 19)
        chkPriority.TabIndex = 6
        chkPriority.Text = "priority Boarding (120)"
        chkPriority.UseVisualStyleBackColor = True
        ' 
        ' btnCalculate
        ' 
        btnCalculate.Location = New Point(47, 243)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(106, 23)
        btnCalculate.TabIndex = 7
        btnCalculate.Text = "Calculate Bill"
        btnCalculate.UseVisualStyleBackColor = True
        ' 
        ' btnBack
        ' 
        btnBack.Location = New Point(175, 243)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(65, 23)
        btnBack.TabIndex = 7
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' Results
        ' 
        Results.AutoSize = True
        Results.Location = New Point(47, 305)
        Results.Name = "Results"
        Results.Size = New Size(44, 15)
        Results.TabIndex = 8
        Results.Text = "Results"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(47, 102)
        Label2.Name = "Label2"
        Label2.Size = New Size(68, 15)
        Label2.TabIndex = 9
        Label2.Text = "Travel Class"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(68, 161)
        Label3.Name = "Label3"
        Label3.Size = New Size(0, 15)
        Label3.TabIndex = 10
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(48, 162)
        Label4.Name = "Label4"
        Label4.Size = New Size(126, 15)
        Label4.TabIndex = 11
        Label4.Text = "Number of Passengers"
        ' 
        ' Panel1
        ' 
        Panel1.BorderStyle = BorderStyle.Fixed3D
        Panel1.Location = New Point(12, 287)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(400, 133)
        Panel1.TabIndex = 12
        ' 
        ' BillingForm
        ' 
        AcceptButton = btnCalculate
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(548, 430)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Results)
        Controls.Add(btnBack)
        Controls.Add(btnCalculate)
        Controls.Add(chkPriority)
        Controls.Add(chkMeal)
        Controls.Add(chkBaggage)
        Controls.Add(Label1)
        Controls.Add(nudPassengers)
        Controls.Add(cboClass)
        Controls.Add(txtPassengerName)
        Controls.Add(Panel1)
        Name = "BillingForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "BillingForm"
        CType(nudPassengers, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtPassengerName As TextBox
    Friend WithEvents cboClass As ComboBox
    Friend WithEvents nudPassengers As NumericUpDown
    Friend WithEvents Label1 As Label
    Friend WithEvents chkBaggage As CheckBox
    Friend WithEvents chkMeal As CheckBox
    Friend WithEvents chkPriority As CheckBox
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents Results As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel1 As Panel
End Class
