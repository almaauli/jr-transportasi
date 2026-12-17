<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_Regis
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
        lblmasuk = New Label()
        Label5 = New Label()
        btnDaftar = New Button()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        txtpw = New Label()
        txtUname = New RoundedTextBox()
        txtnama = New RoundedTextBox()
        txtwa = New RoundedTextBox()
        txtulang = New RoundedTextBox()
        txtpsw = New RoundedTextBox()
        btnBtl = New Button()
        SuspendLayout()
        ' 
        ' lblmasuk
        ' 
        lblmasuk.AutoSize = True
        lblmasuk.BackColor = Color.Transparent
        lblmasuk.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblmasuk.ForeColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        lblmasuk.Location = New Point(310, 569)
        lblmasuk.Name = "lblmasuk"
        lblmasuk.Size = New Size(64, 25)
        lblmasuk.TabIndex = 21
        lblmasuk.Text = "Masuk"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(148, 569)
        Label5.Name = "Label5"
        Label5.Size = New Size(167, 25)
        Label5.TabIndex = 20
        Label5.Text = "Sudah punya akun?"
        ' 
        ' btnDaftar
        ' 
        btnDaftar.BackColor = Color.Transparent
        btnDaftar.BackgroundImage = My.Resources.Resources.btndaftar
        btnDaftar.BackgroundImageLayout = ImageLayout.Stretch
        btnDaftar.FlatAppearance.BorderSize = 0
        btnDaftar.FlatStyle = FlatStyle.Flat
        btnDaftar.Location = New Point(82, 456)
        btnDaftar.Name = "btnDaftar"
        btnDaftar.Size = New Size(373, 52)
        btnDaftar.TabIndex = 18
        btnDaftar.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(139), CByte(139), CByte(139))
        Label4.Location = New Point(36, 250)
        Label4.Name = "Label4"
        Label4.Size = New Size(91, 25)
        Label4.TabIndex = 16
        Label4.Text = "Username"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(139), CByte(139), CByte(139))
        Label3.Location = New Point(36, 161)
        Label3.Name = "Label3"
        Label3.Size = New Size(59, 25)
        Label3.TabIndex = 14
        Label3.Text = "Nama"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(36, 95)
        Label2.Name = "Label2"
        Label2.Size = New Size(303, 25)
        Label2.TabIndex = 12
        Label2.Text = "Buat akun untuk melakukan reservasi"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(32, 57)
        Label1.Name = "Label1"
        Label1.Size = New Size(180, 38)
        Label1.TabIndex = 11
        Label1.Text = "Daftar Akun"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(139), CByte(139), CByte(139))
        Label6.Location = New Point(272, 161)
        Label6.Name = "Label6"
        Label6.Size = New Size(172, 25)
        Label6.TabIndex = 23
        Label6.Text = "Telepon (WhatsApp)"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.FromArgb(CByte(139), CByte(139), CByte(139))
        Label7.Location = New Point(272, 341)
        Label7.Name = "Label7"
        Label7.Size = New Size(142, 25)
        Label7.TabIndex = 27
        Label7.Text = "Ulangi Password"
        ' 
        ' txtpw
        ' 
        txtpw.AutoSize = True
        txtpw.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtpw.ForeColor = Color.FromArgb(CByte(139), CByte(139), CByte(139))
        txtpw.Location = New Point(36, 341)
        txtpw.Name = "txtpw"
        txtpw.Size = New Size(87, 25)
        txtpw.TabIndex = 25
        txtpw.Text = "Password"
        ' 
        ' txtUname
        ' 
        txtUname.BackColor = Color.White
        txtUname.Location = New Point(36, 278)
        txtUname.Name = "txtUname"
        txtUname.Padding = New Padding(10, 8, 10, 5)
        txtUname.PasswordChar = ChrW(0)
        txtUname.Placeholder = ""
        txtUname.Size = New Size(467, 50)
        txtUname.TabIndex = 28
        txtUname.UseSystemPasswordChar = False
        ' 
        ' txtnama
        ' 
        txtnama.BackColor = Color.White
        txtnama.Location = New Point(36, 189)
        txtnama.Name = "txtnama"
        txtnama.Padding = New Padding(10, 8, 10, 5)
        txtnama.PasswordChar = ChrW(0)
        txtnama.Placeholder = ""
        txtnama.Size = New Size(231, 50)
        txtnama.TabIndex = 29
        txtnama.UseSystemPasswordChar = False
        ' 
        ' txtwa
        ' 
        txtwa.BackColor = Color.White
        txtwa.Location = New Point(272, 189)
        txtwa.Name = "txtwa"
        txtwa.Padding = New Padding(10, 8, 10, 5)
        txtwa.PasswordChar = ChrW(0)
        txtwa.Placeholder = ""
        txtwa.Size = New Size(231, 50)
        txtwa.TabIndex = 30
        txtwa.UseSystemPasswordChar = False
        ' 
        ' txtulang
        ' 
        txtulang.BackColor = Color.White
        txtulang.Location = New Point(272, 369)
        txtulang.Name = "txtulang"
        txtulang.Padding = New Padding(10, 8, 10, 5)
        txtulang.PasswordChar = ChrW(0)
        txtulang.Placeholder = ""
        txtulang.Size = New Size(231, 50)
        txtulang.TabIndex = 32
        txtulang.UseSystemPasswordChar = False
        ' 
        ' txtpsw
        ' 
        txtpsw.BackColor = Color.White
        txtpsw.Location = New Point(36, 369)
        txtpsw.Name = "txtpsw"
        txtpsw.Padding = New Padding(10, 8, 10, 5)
        txtpsw.PasswordChar = ChrW(0)
        txtpsw.Placeholder = ""
        txtpsw.Size = New Size(231, 50)
        txtpsw.TabIndex = 31
        txtpsw.UseSystemPasswordChar = False
        ' 
        ' btnBtl
        ' 
        btnBtl.BackColor = Color.Transparent
        btnBtl.BackgroundImage = My.Resources.Resources.btnbtl
        btnBtl.BackgroundImageLayout = ImageLayout.Stretch
        btnBtl.FlatAppearance.BorderSize = 0
        btnBtl.FlatStyle = FlatStyle.Flat
        btnBtl.Location = New Point(82, 514)
        btnBtl.Name = "btnBtl"
        btnBtl.Size = New Size(373, 52)
        btnBtl.TabIndex = 33
        btnBtl.UseVisualStyleBackColor = False
        ' 
        ' UC_Regis
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(btnBtl)
        Controls.Add(txtulang)
        Controls.Add(txtpsw)
        Controls.Add(txtwa)
        Controls.Add(txtnama)
        Controls.Add(txtUname)
        Controls.Add(Label7)
        Controls.Add(txtpw)
        Controls.Add(Label6)
        Controls.Add(lblmasuk)
        Controls.Add(Label5)
        Controls.Add(btnDaftar)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "UC_Regis"
        Size = New Size(542, 650)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblmasuk As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents btnBtl As Button
    Friend WithEvents btnDaftar As Button
    Friend WithEvents cbPw As CheckBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtpw As Label
    Friend WithEvents txtUname As RoundedTextBox
    Friend WithEvents txtnama As RoundedTextBox
    Friend WithEvents txtwa As RoundedTextBox
    Friend WithEvents txtulang As RoundedTextBox
    Friend WithEvents txtpsw As RoundedTextBox

End Class
