<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtUsername = New TextBox()
        btnLogin = New Button()
        Label1 = New Label()
        txtPassword = New TextBox()
        Label2 = New Label()
        btnClose = New Button()
        chkShowpassword = New CheckBox()
        Label3 = New Label()
        SuspendLayout()
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(90, 57)
        txtUsername.Name = "txtUsername"
        txtUsername.PlaceholderText = "Enter Your Username"
        txtUsername.Size = New Size(182, 23)
        txtUsername.TabIndex = 0
        ' 
        ' btnLogin
        ' 
        btnLogin.Location = New Point(72, 176)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(75, 23)
        btnLogin.TabIndex = 1
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(25, 65)
        Label1.Name = "Label1"
        Label1.Size = New Size(65, 15)
        Label1.TabIndex = 2
        Label1.Text = "UserName:"
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(90, 113)
        txtPassword.Name = "txtPassword"
        txtPassword.PlaceholderText = "Enter Your Password"
        txtPassword.Size = New Size(182, 23)
        txtPassword.TabIndex = 0
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(25, 121)
        Label2.Name = "Label2"
        Label2.Size = New Size(60, 15)
        Label2.TabIndex = 2
        Label2.Text = "Password:"
        ' 
        ' btnClose
        ' 
        btnClose.Location = New Point(172, 176)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(75, 23)
        btnClose.TabIndex = 3
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        ' 
        ' chkShowpassword
        ' 
        chkShowpassword.AutoSize = True
        chkShowpassword.Location = New Point(111, 151)
        chkShowpassword.Name = "chkShowpassword"
        chkShowpassword.Size = New Size(136, 19)
        chkShowpassword.TabIndex = 4
        chkShowpassword.Text = "Show/hide Password"
        chkShowpassword.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Snap ITC", 15.75F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(121, 18)
        Label3.Name = "Label3"
        Label3.Size = New Size(95, 27)
        Label3.TabIndex = 5
        Label3.Text = "LOGIN"
        ' 
        ' Form1
        ' 
        AcceptButton = btnLogin
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(411, 294)
        Controls.Add(Label3)
        Controls.Add(chkShowpassword)
        Controls.Add(btnClose)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnLogin)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "LoginForm"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtUsername As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents btnClose As Button
    Friend WithEvents chkShowpassword As CheckBox
    Friend WithEvents Label3 As Label

End Class
