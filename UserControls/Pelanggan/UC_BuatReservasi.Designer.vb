<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_BuatReservasi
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
        lblhari = New Label()
        Label1 = New Label()
        RoundedPanel4 = New RoundedPanel()
        TableLayoutPanel2 = New TableLayoutPanel()
        RoundedPanel1 = New RoundedPanel()
        lbltotal = New Label()
        Label10 = New Label()
        btnajukan = New Button()
        btnBtl = New Button()
        TableLayoutPanel1 = New TableLayoutPanel()
        Panel7 = New Panel()
        lblhubungi = New Label()
        dtjadwal = New DateTimePicker()
        Label9 = New Label()
        Label7 = New Label()
        Panel6 = New Panel()
        txtberat = New RoundedTextBox()
        Label6 = New Label()
        Panel5 = New Panel()
        txtjb = New RoundedTextBox()
        Label5 = New Label()
        Panel4 = New Panel()
        txttujuan = New RoundedTextBox()
        Label3 = New Label()
        Panel3 = New Panel()
        txtjemput = New RoundedTextBox()
        Label8 = New Label()
        Panel2 = New Panel()
        cbtujuan = New ComboBox()
        Label2 = New Label()
        Panel1 = New Panel()
        cbasal = New ComboBox()
        Label4 = New Label()
        RoundedPanel4.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        RoundedPanel1.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        Panel7.SuspendLayout()
        Panel6.SuspendLayout()
        Panel5.SuspendLayout()
        Panel4.SuspendLayout()
        Panel3.SuspendLayout()
        Panel2.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblhari
        ' 
        lblhari.AutoSize = True
        lblhari.Dock = DockStyle.Top
        lblhari.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblhari.Location = New Point(0, 48)
        lblhari.Name = "lblhari"
        lblhari.Padding = New Padding(30, 0, 0, 5)
        lblhari.Size = New Size(349, 30)
        lblhari.TabIndex = 23
        lblhari.Text = "Total biaya dihitung dari rute dan berat"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Dock = DockStyle.Top
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(25, 10, 0, 0)
        Label1.Size = New Size(217, 48)
        Label1.TabIndex = 22
        Label1.Text = "Buat Resrvasi"
        ' 
        ' RoundedPanel4
        ' 
        RoundedPanel4.BackColor = Color.White
        RoundedPanel4.Controls.Add(TableLayoutPanel2)
        RoundedPanel4.Controls.Add(TableLayoutPanel1)
        RoundedPanel4.Location = New Point(26, 97)
        RoundedPanel4.Name = "RoundedPanel4"
        RoundedPanel4.Padding = New Padding(20, 0, 0, 0)
        RoundedPanel4.Size = New Size(1046, 586)
        RoundedPanel4.TabIndex = 26
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 3
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 88.82979F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 11.1702127F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 204F))
        TableLayoutPanel2.Controls.Add(RoundedPanel1, 0, 0)
        TableLayoutPanel2.Controls.Add(btnajukan, 2, 1)
        TableLayoutPanel2.Controls.Add(btnBtl, 1, 1)
        TableLayoutPanel2.Location = New Point(21, 433)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 2
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 58.6776848F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 41.3223152F))
        TableLayoutPanel2.Size = New Size(1012, 133)
        TableLayoutPanel2.TabIndex = 37
        ' 
        ' RoundedPanel1
        ' 
        RoundedPanel1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        RoundedPanel1.BackColor = Color.FromArgb(CByte(244), CByte(196), CByte(48))
        TableLayoutPanel2.SetColumnSpan(RoundedPanel1, 3)
        RoundedPanel1.Controls.Add(lbltotal)
        RoundedPanel1.Controls.Add(Label10)
        RoundedPanel1.Location = New Point(3, 3)
        RoundedPanel1.Name = "RoundedPanel1"
        RoundedPanel1.Size = New Size(1006, 72)
        RoundedPanel1.TabIndex = 37
        ' 
        ' lbltotal
        ' 
        lbltotal.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lbltotal.AutoSize = True
        lbltotal.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbltotal.Location = New Point(807, 20)
        lbltotal.Name = "lbltotal"
        lbltotal.Size = New Size(163, 30)
        lbltotal.TabIndex = 38
        lbltotal.Text = "Rp 00.000.000"
        ' 
        ' Label10
        ' 
        Label10.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(13, 20)
        Label10.Name = "Label10"
        Label10.Size = New Size(95, 25)
        Label10.TabIndex = 37
        Label10.Text = "Total Biaya"
        ' 
        ' btnajukan
        ' 
        btnajukan.BackColor = Color.Transparent
        btnajukan.BackgroundImage = My.Resources.Resources.ajukan
        btnajukan.BackgroundImageLayout = ImageLayout.Stretch
        btnajukan.Dock = DockStyle.Right
        btnajukan.FlatAppearance.BorderSize = 0
        btnajukan.FlatStyle = FlatStyle.Flat
        btnajukan.Location = New Point(810, 81)
        btnajukan.Name = "btnajukan"
        btnajukan.Size = New Size(199, 49)
        btnajukan.TabIndex = 38
        btnajukan.UseVisualStyleBackColor = False
        ' 
        ' btnBtl
        ' 
        btnBtl.BackColor = Color.Transparent
        btnBtl.BackgroundImage = My.Resources.Resources.btlminisize
        btnBtl.BackgroundImageLayout = ImageLayout.Stretch
        btnBtl.Dock = DockStyle.Right
        btnBtl.FlatAppearance.BorderSize = 0
        btnBtl.FlatStyle = FlatStyle.Flat
        btnBtl.Location = New Point(721, 81)
        btnBtl.Name = "btnBtl"
        btnBtl.Size = New Size(83, 49)
        btnBtl.TabIndex = 39
        btnBtl.UseVisualStyleBackColor = False
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 2
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.Controls.Add(Panel7, 0, 3)
        TableLayoutPanel1.Controls.Add(Panel6, 1, 2)
        TableLayoutPanel1.Controls.Add(Panel5, 0, 2)
        TableLayoutPanel1.Controls.Add(Panel4, 1, 1)
        TableLayoutPanel1.Controls.Add(Panel3, 0, 1)
        TableLayoutPanel1.Controls.Add(Panel2, 1, 0)
        TableLayoutPanel1.Controls.Add(Panel1, 0, 0)
        TableLayoutPanel1.Location = New Point(20, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.Padding = New Padding(10)
        TableLayoutPanel1.RowCount = 4
        TableLayoutPanel1.RowStyles.Add(New RowStyle())
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 97F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 101F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 10F))
        TableLayoutPanel1.Size = New Size(1026, 586)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' Panel7
        ' 
        Panel7.BackColor = Color.White
        Panel7.Controls.Add(lblhubungi)
        Panel7.Controls.Add(dtjadwal)
        Panel7.Controls.Add(Label9)
        Panel7.Controls.Add(Label7)
        Panel7.Dock = DockStyle.Left
        Panel7.Location = New Point(13, 292)
        Panel7.Name = "Panel7"
        Panel7.Size = New Size(497, 281)
        Panel7.TabIndex = 42
        ' 
        ' lblhubungi
        ' 
        lblhubungi.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblhubungi.AutoSize = True
        lblhubungi.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblhubungi.ForeColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        lblhubungi.Location = New Point(160, 85)
        lblhubungi.Name = "lblhubungi"
        lblhubungi.Size = New Size(136, 25)
        lblhubungi.TabIndex = 38
        lblhubungi.Text = "Hubungi admin"
        ' 
        ' dtjadwal
        ' 
        dtjadwal.Location = New Point(3, 37)
        dtjadwal.Name = "dtjadwal"
        dtjadwal.Size = New Size(293, 31)
        dtjadwal.TabIndex = 37
        ' 
        ' Label9
        ' 
        Label9.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.Black
        Label9.Location = New Point(0, 85)
        Label9.Name = "Label9"
        Label9.Size = New Size(167, 25)
        Label9.TabIndex = 36
        Label9.Text = "Rute tidak tersedia?"
        ' 
        ' Label7
        ' 
        Label7.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(3, 9)
        Label7.Name = "Label7"
        Label7.Size = New Size(109, 25)
        Label7.TabIndex = 35
        Label7.Text = "Jadwal Kirim"
        ' 
        ' Panel6
        ' 
        Panel6.BackColor = Color.White
        Panel6.Controls.Add(txtberat)
        Panel6.Controls.Add(Label6)
        Panel6.Dock = DockStyle.Right
        Panel6.Location = New Point(516, 191)
        Panel6.Name = "Panel6"
        Panel6.Size = New Size(497, 95)
        Panel6.TabIndex = 41
        ' 
        ' txtberat
        ' 
        txtberat.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtberat.BackColor = Color.White
        txtberat.Location = New Point(3, 37)
        txtberat.Name = "txtberat"
        txtberat.Padding = New Padding(10, 8, 10, 5)
        txtberat.PasswordChar = ChrW(0)
        txtberat.Placeholder = ""
        txtberat.Size = New Size(491, 50)
        txtberat.TabIndex = 31
        txtberat.UseSystemPasswordChar = False
        ' 
        ' Label6
        ' 
        Label6.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(3, 9)
        Label6.Name = "Label6"
        Label6.Size = New Size(87, 25)
        Label6.TabIndex = 35
        Label6.Text = "Berat (kg)"
        ' 
        ' Panel5
        ' 
        Panel5.BackColor = Color.White
        Panel5.Controls.Add(txtjb)
        Panel5.Controls.Add(Label5)
        Panel5.Dock = DockStyle.Left
        Panel5.Location = New Point(13, 191)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(497, 95)
        Panel5.TabIndex = 40
        ' 
        ' txtjb
        ' 
        txtjb.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtjb.BackColor = Color.White
        txtjb.Location = New Point(3, 37)
        txtjb.Name = "txtjb"
        txtjb.Padding = New Padding(10, 8, 10, 5)
        txtjb.PasswordChar = ChrW(0)
        txtjb.Placeholder = ""
        txtjb.Size = New Size(491, 50)
        txtjb.TabIndex = 31
        txtjb.UseSystemPasswordChar = False
        ' 
        ' Label5
        ' 
        Label5.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(3, 9)
        Label5.Name = "Label5"
        Label5.Size = New Size(109, 25)
        Label5.TabIndex = 35
        Label5.Text = "Jenis Barang"
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.White
        Panel4.Controls.Add(txttujuan)
        Panel4.Controls.Add(Label3)
        Panel4.Dock = DockStyle.Right
        Panel4.Location = New Point(516, 94)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(497, 91)
        Panel4.TabIndex = 39
        ' 
        ' txttujuan
        ' 
        txttujuan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txttujuan.BackColor = Color.White
        txttujuan.Location = New Point(3, 37)
        txttujuan.Name = "txttujuan"
        txttujuan.Padding = New Padding(10, 8, 10, 5)
        txttujuan.PasswordChar = ChrW(0)
        txttujuan.Placeholder = ""
        txttujuan.Size = New Size(491, 50)
        txttujuan.TabIndex = 31
        txttujuan.UseSystemPasswordChar = False
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(3, 9)
        Label3.Name = "Label3"
        Label3.Size = New Size(125, 25)
        Label3.TabIndex = 35
        Label3.Text = "Alamat Tujuan"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.White
        Panel3.Controls.Add(txtjemput)
        Panel3.Controls.Add(Label8)
        Panel3.Dock = DockStyle.Left
        Panel3.Location = New Point(13, 94)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(497, 91)
        Panel3.TabIndex = 38
        ' 
        ' txtjemput
        ' 
        txtjemput.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtjemput.BackColor = Color.White
        txtjemput.Location = New Point(3, 37)
        txtjemput.Name = "txtjemput"
        txtjemput.Padding = New Padding(10, 8, 10, 5)
        txtjemput.PasswordChar = ChrW(0)
        txtjemput.Placeholder = ""
        txtjemput.Size = New Size(491, 50)
        txtjemput.TabIndex = 31
        txtjemput.UseSystemPasswordChar = False
        ' 
        ' Label8
        ' 
        Label8.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.Black
        Label8.Location = New Point(3, 9)
        Label8.Name = "Label8"
        Label8.Size = New Size(131, 25)
        Label8.TabIndex = 35
        Label8.Text = "Alamat Jemput"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.Controls.Add(cbtujuan)
        Panel2.Controls.Add(Label2)
        Panel2.Dock = DockStyle.Right
        Panel2.Location = New Point(516, 13)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(497, 75)
        Panel2.TabIndex = 39
        ' 
        ' cbtujuan
        ' 
        cbtujuan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        cbtujuan.FormattingEnabled = True
        cbtujuan.Location = New Point(3, 34)
        cbtujuan.Name = "cbtujuan"
        cbtujuan.Size = New Size(491, 33)
        cbtujuan.TabIndex = 32
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(3, 6)
        Label2.Name = "Label2"
        Label2.Size = New Size(105, 25)
        Label2.TabIndex = 30
        Label2.Text = "Kota Tujuan"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(cbasal)
        Panel1.Controls.Add(Label4)
        Panel1.Dock = DockStyle.Left
        Panel1.Location = New Point(13, 13)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(497, 75)
        Panel1.TabIndex = 38
        ' 
        ' cbasal
        ' 
        cbasal.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        cbasal.FormattingEnabled = True
        cbasal.Location = New Point(3, 34)
        cbasal.Name = "cbasal"
        cbasal.Size = New Size(491, 33)
        cbasal.TabIndex = 32
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(3, 6)
        Label4.Name = "Label4"
        Label4.Size = New Size(86, 25)
        Label4.TabIndex = 30
        Label4.Text = "Kota Asal"
        ' 
        ' UC_BuatReservasi
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        Controls.Add(lblhari)
        Controls.Add(Label1)
        Controls.Add(RoundedPanel4)
        Name = "UC_BuatReservasi"
        Size = New Size(1094, 710)
        RoundedPanel4.ResumeLayout(False)
        TableLayoutPanel2.ResumeLayout(False)
        RoundedPanel1.ResumeLayout(False)
        RoundedPanel1.PerformLayout()
        TableLayoutPanel1.ResumeLayout(False)
        Panel7.ResumeLayout(False)
        Panel7.PerformLayout()
        Panel6.ResumeLayout(False)
        Panel6.PerformLayout()
        Panel5.ResumeLayout(False)
        Panel5.PerformLayout()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents lblhari As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents RoundedPanel4 As RoundedPanel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents cbasal As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents cbtujuan As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents txttujuan As RoundedTextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents txtjemput As RoundedTextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents RoundedPanel1 As RoundedPanel
    Friend WithEvents lbltotal As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents btnajukan As Button
    Friend WithEvents btnBtl As Button
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Label9 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Panel6 As Panel
    Friend WithEvents txtberat As RoundedTextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents txtjb As RoundedTextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents dtjadwal As DateTimePicker
    Friend WithEvents lblhubungi As Label

End Class
