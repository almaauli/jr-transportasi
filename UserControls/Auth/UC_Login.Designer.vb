<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_Login
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        cbPw = New CheckBox()
        btnMasuk = New Button()
        btnBtl = New Button()
        Label5 = New Label()
        lbldaftar = New Label()
        txtname = New RoundedTextBox()
        txtpw = New RoundedTextBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(76, 86)
        Label1.Name = "Label1"
        Label1.Size = New Size(104, 38)
        Label1.TabIndex = 0
        Label1.Text = "Masuk"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(78, 124)
        Label2.Name = "Label2"
        Label2.Size = New Size(316, 25)
        Label2.TabIndex = 1
        Label2.Text = "Pesan angkutan, pantau sampai tujuan"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(139), CByte(139), CByte(139))
        Label3.Location = New Point(76, 183)
        Label3.Name = "Label3"
        Label3.Size = New Size(91, 25)
        Label3.TabIndex = 3
        Label3.Text = "Username"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(139), CByte(139), CByte(139))
        Label4.Location = New Point(78, 264)
        Label4.Name = "Label4"
        Label4.Size = New Size(87, 25)
        Label4.TabIndex = 5
        Label4.Text = "Password"
        ' 
        ' cbPw
        ' 
        cbPw.AutoSize = True
        cbPw.Location = New Point(82, 361)
        cbPw.Name = "cbPw"
        cbPw.Size = New Size(197, 29)
        cbPw.TabIndex = 6
        cbPw.Text = "Tampilkan Password"
        cbPw.UseVisualStyleBackColor = True
        ' 
        ' btnMasuk
        ' 
        btnMasuk.BackColor = Color.Transparent
        btnMasuk.BackgroundImage = My.Resources.Resources.btmasuk
        btnMasuk.BackgroundImageLayout = ImageLayout.Stretch
        btnMasuk.FlatAppearance.BorderSize = 0
        btnMasuk.FlatStyle = FlatStyle.Flat
        btnMasuk.Location = New Point(82, 461)
        btnMasuk.Name = "btnMasuk"
        btnMasuk.Size = New Size(373, 52)
        btnMasuk.TabIndex = 7
        btnMasuk.UseVisualStyleBackColor = False
        ' 
        ' btnBtl
        ' 
        btnBtl.BackColor = Color.Transparent
        btnBtl.BackgroundImage = My.Resources.Resources.btnbtl
        btnBtl.BackgroundImageLayout = ImageLayout.Stretch
        btnBtl.FlatAppearance.BorderSize = 0
        btnBtl.FlatStyle = FlatStyle.Flat
        btnBtl.Location = New Point(82, 519)
        btnBtl.Name = "btnBtl"
        btnBtl.Size = New Size(373, 52)
        btnBtl.TabIndex = 8
        btnBtl.UseVisualStyleBackColor = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(116, 574)
        Label5.Name = "Label5"
        Label5.Size = New Size(166, 25)
        Label5.TabIndex = 9
        Label5.Text = "Belum punya akun?"
        ' 
        ' lbldaftar
        ' 
        lbldaftar.AutoSize = True
        lbldaftar.BackColor = Color.Transparent
        lbldaftar.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lbldaftar.ForeColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        lbldaftar.Location = New Point(274, 574)
        lbldaftar.Name = "lbldaftar"
        lbldaftar.Size = New Size(139, 25)
        lbldaftar.TabIndex = 10
        lbldaftar.Text = "Daftar Sekarang"
        ' 
        ' txtname
        ' 
        txtname.BackColor = Color.White
        txtname.Location = New Point(82, 211)
        txtname.Name = "txtname"
        txtname.Padding = New Padding(10, 8, 10, 5)
        txtname.PasswordChar = ChrW(0)
        txtname.Size = New Size(373, 50)
        txtname.TabIndex = 11
        txtname.UseSystemPasswordChar = False
        ' 
        ' txtpw
        ' 
        txtpw.BackColor = Color.White
        txtpw.BackgroundImageLayout = ImageLayout.None
        txtpw.Location = New Point(82, 292)
        txtpw.Name = "txtpw"
        txtpw.Padding = New Padding(10, 8, 10, 5)
        txtpw.PasswordChar = ChrW(0)
        txtpw.Size = New Size(373, 50)
        txtpw.TabIndex = 12
        txtpw.UseSystemPasswordChar = False
        ' 
        ' UC_Login
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(txtpw)
        Controls.Add(txtname)
        Controls.Add(lbldaftar)
        Controls.Add(Label5)
        Controls.Add(btnBtl)
        Controls.Add(btnMasuk)
        Controls.Add(cbPw)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "UC_Login"
        Size = New Size(542, 650)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents cbPw As CheckBox
    Friend WithEvents btnMasuk As Button
    Friend WithEvents btnBtl As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents lbldaftar As Label
    Friend WithEvents txtname As RoundedTextBox
    Friend WithEvents txtpw As RoundedTextBox

End Class
