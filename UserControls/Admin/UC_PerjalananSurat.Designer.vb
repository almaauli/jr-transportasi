<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_PerjalananSurat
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
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        dgvreservasi = New DataGridView()
        cb = New DataGridViewCheckBoxColumn()
        ID1 = New DataGridViewTextBoxColumn()
        Pelanggan1 = New DataGridViewTextBoxColumn()
        Rute1 = New DataGridViewTextBoxColumn()
        Berat1 = New DataGridViewTextBoxColumn()
        Tanggal = New DataGridViewTextBoxColumn()
        pnlform = New RoundedPanel()
        pnl = New Panel()
        pnlindikator = New Panel()
        lblsisa = New Label()
        btnsimpan = New Button()
        btnbatal = New Button()
        muatan = New Label()
        Label4 = New Label()
        cbsopir = New ComboBox()
        Label3 = New Label()
        cbtruk = New ComboBox()
        Label5 = New Label()
        btnsetuju = New Button()
        btntolak = New Button()
        lbljudul = New Label()
        lblhari = New Label()
        Label1 = New Label()
        pnlsurat = New RoundedPanel()
        lbltglB = New Label()
        Label8 = New Label()
        txtsopir = New RoundedTextBox()
        txttruks = New RoundedTextBox()
        Panel1 = New Panel()
        lblnosur = New Label()
        Label2 = New Label()
        btnkirim = New Button()
        btncetak = New Button()
        Label10 = New Label()
        Label11 = New Label()
        Button3 = New Button()
        dgvsurat = New DataGridView()
        ID = New DataGridViewTextBoxColumn()
        Pelanggan = New DataGridViewTextBoxColumn()
        Rute = New DataGridViewTextBoxColumn()
        Berat = New DataGridViewTextBoxColumn()
        Button4 = New Button()
        CType(dgvreservasi, ComponentModel.ISupportInitialize).BeginInit()
        pnlform.SuspendLayout()
        pnl.SuspendLayout()
        pnlsurat.SuspendLayout()
        Panel1.SuspendLayout()
        CType(dgvsurat, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvreservasi
        ' 
        dgvreservasi.AllowUserToAddRows = False
        dgvreservasi.AllowUserToDeleteRows = False
        dgvreservasi.AllowUserToResizeColumns = False
        dgvreservasi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvreservasi.BackgroundColor = Color.White
        dgvreservasi.BorderStyle = BorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = Color.White
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvreservasi.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvreservasi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvreservasi.Columns.AddRange(New DataGridViewColumn() {cb, ID1, Pelanggan1, Rute1, Berat1, Tanggal})
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Info
        DataGridViewCellStyle2.SelectionForeColor = Color.Black
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvreservasi.DefaultCellStyle = DataGridViewCellStyle2
        dgvreservasi.EnableHeadersVisualStyles = False
        dgvreservasi.Location = New Point(16, 148)
        dgvreservasi.Name = "dgvreservasi"
        dgvreservasi.RowHeadersVisible = False
        dgvreservasi.RowHeadersWidth = 62
        dgvreservasi.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvreservasi.Size = New Size(504, 125)
        dgvreservasi.TabIndex = 75
        ' 
        ' cb
        ' 
        cb.HeaderText = ""
        cb.MinimumWidth = 8
        cb.Name = "cb"
        ' 
        ' ID1
        ' 
        ID1.HeaderText = "ID"
        ID1.MinimumWidth = 8
        ID1.Name = "ID1"
        ' 
        ' Pelanggan1
        ' 
        Pelanggan1.HeaderText = "Pelanggan"
        Pelanggan1.MinimumWidth = 8
        Pelanggan1.Name = "Pelanggan1"
        ' 
        ' Rute1
        ' 
        Rute1.HeaderText = "Rute"
        Rute1.MinimumWidth = 8
        Rute1.Name = "Rute1"
        ' 
        ' Berat1
        ' 
        Berat1.HeaderText = "Berat"
        Berat1.MinimumWidth = 8
        Berat1.Name = "Berat1"
        ' 
        ' Tanggal
        ' 
        Tanggal.HeaderText = "Tanggal Berangkat"
        Tanggal.MinimumWidth = 8
        Tanggal.Name = "Tanggal"
        ' 
        ' pnlform
        ' 
        pnlform.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        pnlform.BackColor = Color.White
        pnlform.Controls.Add(pnl)
        pnlform.Controls.Add(lblsisa)
        pnlform.Controls.Add(btnsimpan)
        pnlform.Controls.Add(btnbatal)
        pnlform.Controls.Add(muatan)
        pnlform.Controls.Add(Label4)
        pnlform.Controls.Add(cbsopir)
        pnlform.Controls.Add(Label3)
        pnlform.Controls.Add(cbtruk)
        pnlform.Controls.Add(Label5)
        pnlform.Controls.Add(btnsetuju)
        pnlform.Controls.Add(dgvreservasi)
        pnlform.Controls.Add(btntolak)
        pnlform.Controls.Add(lbljudul)
        pnlform.Location = New Point(30, 96)
        pnlform.Name = "pnlform"
        pnlform.Size = New Size(565, 584)
        pnlform.TabIndex = 78
        ' 
        ' pnl
        ' 
        pnl.Controls.Add(pnlindikator)
        pnl.Location = New Point(16, 340)
        pnl.Name = "pnl"
        pnl.Size = New Size(504, 42)
        pnl.TabIndex = 88
        ' 
        ' pnlindikator
        ' 
        pnlindikator.Location = New Point(3, 3)
        pnlindikator.Name = "pnlindikator"
        pnlindikator.Size = New Size(498, 36)
        pnlindikator.TabIndex = 89
        ' 
        ' lblsisa
        ' 
        lblsisa.AutoSize = True
        lblsisa.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblsisa.Location = New Point(406, 385)
        lblsisa.Name = "lblsisa"
        lblsisa.Size = New Size(114, 25)
        lblsisa.TabIndex = 91
        lblsisa.Text = "sisakapasitas"
        ' 
        ' btnsimpan
        ' 
        btnsimpan.BackColor = Color.Transparent
        btnsimpan.BackgroundImage = My.Resources.Resources.simpan
        btnsimpan.BackgroundImageLayout = ImageLayout.Stretch
        btnsimpan.FlatAppearance.BorderSize = 0
        btnsimpan.FlatStyle = FlatStyle.Flat
        btnsimpan.Location = New Point(417, 491)
        btnsimpan.Name = "btnsimpan"
        btnsimpan.Size = New Size(103, 49)
        btnsimpan.TabIndex = 86
        btnsimpan.UseVisualStyleBackColor = False
        ' 
        ' btnbatal
        ' 
        btnbatal.BackColor = Color.Transparent
        btnbatal.BackgroundImage = My.Resources.Resources.btlminisize
        btnbatal.BackgroundImageLayout = ImageLayout.Stretch
        btnbatal.FlatAppearance.BorderSize = 0
        btnbatal.FlatStyle = FlatStyle.Flat
        btnbatal.Location = New Point(328, 491)
        btnbatal.Name = "btnbatal"
        btnbatal.Size = New Size(83, 49)
        btnbatal.TabIndex = 87
        btnbatal.UseVisualStyleBackColor = False
        ' 
        ' muatan
        ' 
        muatan.AutoSize = True
        muatan.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        muatan.Location = New Point(81, 302)
        muatan.Name = "muatan"
        muatan.Size = New Size(62, 25)
        muatan.TabIndex = 84
        muatan.Text = "000kg"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(16, 302)
        Label4.Name = "Label4"
        Label4.Size = New Size(72, 25)
        Label4.TabIndex = 83
        Label4.Text = "Muatan"
        ' 
        ' cbsopir
        ' 
        cbsopir.FormattingEnabled = True
        cbsopir.Location = New Point(271, 56)
        cbsopir.Name = "cbsopir"
        cbsopir.Size = New Size(249, 33)
        cbsopir.TabIndex = 82
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.White
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(271, 28)
        Label3.Name = "Label3"
        Label3.Size = New Size(54, 25)
        Label3.TabIndex = 81
        Label3.Text = "Sopir"
        ' 
        ' cbtruk
        ' 
        cbtruk.FormattingEnabled = True
        cbtruk.Location = New Point(16, 56)
        cbtruk.Name = "cbtruk"
        cbtruk.Size = New Size(249, 33)
        cbtruk.TabIndex = 80
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.White
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(16, 28)
        Label5.Name = "Label5"
        Label5.Size = New Size(44, 25)
        Label5.TabIndex = 79
        Label5.Text = "Truk"
        ' 
        ' btnsetuju
        ' 
        btnsetuju.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnsetuju.BackColor = Color.Transparent
        btnsetuju.BackgroundImage = My.Resources.Resources.tandai
        btnsetuju.BackgroundImageLayout = ImageLayout.Stretch
        btnsetuju.FlatAppearance.BorderSize = 0
        btnsetuju.FlatStyle = FlatStyle.Flat
        btnsetuju.Location = New Point(1252, 258)
        btnsetuju.Name = "btnsetuju"
        btnsetuju.Size = New Size(120, 49)
        btnsetuju.TabIndex = 40
        btnsetuju.UseVisualStyleBackColor = False
        ' 
        ' btntolak
        ' 
        btntolak.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btntolak.BackColor = Color.Transparent
        btntolak.BackgroundImage = My.Resources.Resources.tolak
        btntolak.BackgroundImageLayout = ImageLayout.Stretch
        btntolak.FlatAppearance.BorderSize = 0
        btntolak.FlatStyle = FlatStyle.Flat
        btntolak.Location = New Point(1163, 258)
        btntolak.Name = "btntolak"
        btntolak.Size = New Size(83, 49)
        btntolak.TabIndex = 41
        btntolak.UseVisualStyleBackColor = False
        ' 
        ' lbljudul
        ' 
        lbljudul.AutoSize = True
        lbljudul.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbljudul.Location = New Point(16, 112)
        lbljudul.Name = "lbljudul"
        lbljudul.Size = New Size(175, 30)
        lbljudul.TabIndex = 72
        lbljudul.Text = "Reservasi Lunas"
        ' 
        ' lblhari
        ' 
        lblhari.AutoSize = True
        lblhari.Dock = DockStyle.Top
        lblhari.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblhari.Location = New Point(30, 48)
        lblhari.Name = "lblhari"
        lblhari.Padding = New Padding(0, 0, 0, 30)
        lblhari.Size = New Size(241, 55)
        lblhari.TabIndex = 74
        lblhari.Text = "Pilih sopir, truk, dan reservasi"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Dock = DockStyle.Top
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(30, 0)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(0, 10, 0, 0)
        Label1.Size = New Size(289, 48)
        Label1.TabIndex = 73
        Label1.Text = "Perjalanan dan Surat"
        ' 
        ' pnlsurat
        ' 
        pnlsurat.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        pnlsurat.BackColor = Color.White
        pnlsurat.Controls.Add(lbltglB)
        pnlsurat.Controls.Add(Label8)
        pnlsurat.Controls.Add(txtsopir)
        pnlsurat.Controls.Add(txttruks)
        pnlsurat.Controls.Add(Panel1)
        pnlsurat.Controls.Add(btnkirim)
        pnlsurat.Controls.Add(btncetak)
        pnlsurat.Controls.Add(Label10)
        pnlsurat.Controls.Add(Label11)
        pnlsurat.Controls.Add(Button3)
        pnlsurat.Controls.Add(dgvsurat)
        pnlsurat.Controls.Add(Button4)
        pnlsurat.Location = New Point(606, 96)
        pnlsurat.Name = "pnlsurat"
        pnlsurat.Size = New Size(535, 584)
        pnlsurat.TabIndex = 79
        pnlsurat.Visible = False
        ' 
        ' lbltglB
        ' 
        lbltglB.AutoSize = True
        lbltglB.Font = New Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lbltglB.Location = New Point(16, 192)
        lbltglB.Name = "lbltglB"
        lbltglB.Size = New Size(99, 30)
        lbltglB.TabIndex = 92
        lbltglB.Text = "tgl-brgkt"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(15, 167)
        Label8.Name = "Label8"
        Label8.Size = New Size(91, 25)
        Label8.TabIndex = 91
        Label8.Text = "Berangkat"
        ' 
        ' txtsopir
        ' 
        txtsopir.BackColor = Color.White
        txtsopir.Location = New Point(273, 103)
        txtsopir.Name = "txtsopir"
        txtsopir.Padding = New Padding(10, 8, 10, 5)
        txtsopir.PasswordChar = ChrW(0)
        txtsopir.Placeholder = ""
        txtsopir.Size = New Size(250, 50)
        txtsopir.TabIndex = 90
        txtsopir.UseSystemPasswordChar = False
        ' 
        ' txttruks
        ' 
        txttruks.BackColor = Color.White
        txttruks.Location = New Point(16, 103)
        txttruks.Name = "txttruks"
        txttruks.Padding = New Padding(10, 8, 10, 5)
        txttruks.PasswordChar = ChrW(0)
        txttruks.Placeholder = ""
        txttruks.Size = New Size(250, 50)
        txttruks.TabIndex = 89
        txttruks.UseSystemPasswordChar = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Black
        Panel1.Controls.Add(lblnosur)
        Panel1.Controls.Add(Label2)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(535, 53)
        Panel1.TabIndex = 88
        ' 
        ' lblnosur
        ' 
        lblnosur.AutoSize = True
        lblnosur.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblnosur.ForeColor = Color.FromArgb(CByte(244), CByte(196), CByte(48))
        lblnosur.Location = New Point(384, 13)
        lblnosur.Name = "lblnosur"
        lblnosur.Size = New Size(85, 25)
        lblnosur.TabIndex = 89
        lblnosur.Text = "No surat"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.White
        Label2.Location = New Point(17, 13)
        Label2.Name = "Label2"
        Label2.Size = New Size(127, 30)
        Label2.TabIndex = 89
        Label2.Text = "Surat Jalan"
        ' 
        ' btnkirim
        ' 
        btnkirim.BackColor = Color.Transparent
        btnkirim.BackgroundImage = My.Resources.Resources.kirim
        btnkirim.BackgroundImageLayout = ImageLayout.Stretch
        btnkirim.FlatAppearance.BorderSize = 0
        btnkirim.FlatStyle = FlatStyle.Flat
        btnkirim.Location = New Point(395, 491)
        btnkirim.Name = "btnkirim"
        btnkirim.Size = New Size(124, 49)
        btnkirim.TabIndex = 86
        btnkirim.UseVisualStyleBackColor = False
        ' 
        ' btncetak
        ' 
        btncetak.BackColor = Color.Transparent
        btncetak.BackgroundImage = My.Resources.Resources.cetak
        btncetak.BackgroundImageLayout = ImageLayout.Stretch
        btncetak.FlatAppearance.BorderSize = 0
        btncetak.FlatStyle = FlatStyle.Flat
        btncetak.Location = New Point(306, 491)
        btncetak.Name = "btncetak"
        btncetak.Size = New Size(83, 49)
        btncetak.TabIndex = 87
        btncetak.UseVisualStyleBackColor = False
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.White
        Label10.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(271, 71)
        Label10.Name = "Label10"
        Label10.Size = New Size(54, 25)
        Label10.TabIndex = 81
        Label10.Text = "Sopir"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.BackColor = Color.White
        Label11.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.Black
        Label11.Location = New Point(16, 71)
        Label11.Name = "Label11"
        Label11.Size = New Size(44, 25)
        Label11.TabIndex = 79
        Label11.Text = "Truk"
        ' 
        ' Button3
        ' 
        Button3.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Button3.BackColor = Color.Transparent
        Button3.BackgroundImage = My.Resources.Resources.tandai
        Button3.BackgroundImageLayout = ImageLayout.Stretch
        Button3.FlatAppearance.BorderSize = 0
        Button3.FlatStyle = FlatStyle.Flat
        Button3.Location = New Point(1557, 258)
        Button3.Name = "Button3"
        Button3.Size = New Size(120, 49)
        Button3.TabIndex = 40
        Button3.UseVisualStyleBackColor = False
        ' 
        ' dgvsurat
        ' 
        dgvsurat.AllowUserToAddRows = False
        dgvsurat.AllowUserToDeleteRows = False
        dgvsurat.AllowUserToResizeColumns = False
        dgvsurat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvsurat.BackgroundColor = Color.White
        dgvsurat.BorderStyle = BorderStyle.None
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle3.ForeColor = Color.White
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.True
        dgvsurat.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle3
        dgvsurat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvsurat.Columns.AddRange(New DataGridViewColumn() {ID, Pelanggan, Rute, Berat})
        DataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = SystemColors.Window
        DataGridViewCellStyle4.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle4.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = SystemColors.Info
        DataGridViewCellStyle4.SelectionForeColor = Color.Black
        DataGridViewCellStyle4.WrapMode = DataGridViewTriState.False
        dgvsurat.DefaultCellStyle = DataGridViewCellStyle4
        dgvsurat.EnableHeadersVisualStyles = False
        dgvsurat.Location = New Point(15, 246)
        dgvsurat.Name = "dgvsurat"
        dgvsurat.RowHeadersVisible = False
        dgvsurat.RowHeadersWidth = 62
        dgvsurat.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvsurat.Size = New Size(504, 103)
        dgvsurat.TabIndex = 75
        ' 
        ' ID
        ' 
        ID.HeaderText = "ID"
        ID.MinimumWidth = 8
        ID.Name = "ID"
        ' 
        ' Pelanggan
        ' 
        Pelanggan.HeaderText = "Pelanggan"
        Pelanggan.MinimumWidth = 8
        Pelanggan.Name = "Pelanggan"
        Pelanggan.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Rute
        ' 
        Rute.HeaderText = "Rute"
        Rute.MinimumWidth = 8
        Rute.Name = "Rute"
        Rute.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Berat
        ' 
        Berat.HeaderText = "Berat"
        Berat.MinimumWidth = 8
        Berat.Name = "Berat"
        Berat.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Button4
        ' 
        Button4.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Button4.BackColor = Color.Transparent
        Button4.BackgroundImage = My.Resources.Resources.tolak
        Button4.BackgroundImageLayout = ImageLayout.Stretch
        Button4.FlatAppearance.BorderSize = 0
        Button4.FlatStyle = FlatStyle.Flat
        Button4.Location = New Point(1468, 258)
        Button4.Name = "Button4"
        Button4.Size = New Size(83, 49)
        Button4.TabIndex = 41
        Button4.UseVisualStyleBackColor = False
        ' 
        ' UC_PerjalananSurat
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        Controls.Add(pnlsurat)
        Controls.Add(pnlform)
        Controls.Add(lblhari)
        Controls.Add(Label1)
        Name = "UC_PerjalananSurat"
        Padding = New Padding(30, 0, 20, 30)
        Size = New Size(1111, 710)
        CType(dgvreservasi, ComponentModel.ISupportInitialize).EndInit()
        pnlform.ResumeLayout(False)
        pnlform.PerformLayout()
        pnl.ResumeLayout(False)
        pnlsurat.ResumeLayout(False)
        pnlsurat.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(dgvsurat, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvreservasi As DataGridView
    Friend WithEvents pnlform As RoundedPanel
    Friend WithEvents btnsetuju As Button
    Friend WithEvents btntolak As Button
    Friend WithEvents lblhari As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lbljudul As Label
    Friend WithEvents cbtruk As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents muatan As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents cbsopir As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents btnsimpan As Button
    Friend WithEvents btnbatal As Button
    Friend WithEvents pnlsurat As RoundedPanel
    Friend WithEvents lblnosur As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents btnkirim As Button
    Friend WithEvents btncetak As Button
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Button3 As Button
    Friend WithEvents dgvsurat As DataGridView
    Friend WithEvents Button4 As Button
    Friend WithEvents lbltglB As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtsopir As RoundedTextBox
    Friend WithEvents txttruks As RoundedTextBox
    Friend WithEvents pnl As Panel
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents Pelanggan As DataGridViewTextBoxColumn
    Friend WithEvents Rute As DataGridViewTextBoxColumn
    Friend WithEvents Berat As DataGridViewTextBoxColumn
    Friend WithEvents lblsisa As Label
    Friend WithEvents cb As DataGridViewCheckBoxColumn
    Friend WithEvents ID1 As DataGridViewTextBoxColumn
    Friend WithEvents Pelanggan1 As DataGridViewTextBoxColumn
    Friend WithEvents Rute1 As DataGridViewTextBoxColumn
    Friend WithEvents Berat1 As DataGridViewTextBoxColumn
    Friend WithEvents Tanggal As DataGridViewTextBoxColumn
    Friend WithEvents pnlindikator As Panel

End Class
