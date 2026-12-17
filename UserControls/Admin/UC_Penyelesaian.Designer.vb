<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_Penyelesaian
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
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        dgvpenyelesaian = New DataGridView()
        IdPerjalanan = New DataGridViewTextBoxColumn()
        NoSurat = New DataGridViewTextBoxColumn()
        Pelanggan = New DataGridViewTextBoxColumn()
        Rute = New DataGridViewTextBoxColumn()
        JenisBarang = New DataGridViewTextBoxColumn()
        Berat = New DataGridViewTextBoxColumn()
        Truk = New DataGridViewTextBoxColumn()
        Sopir = New DataGridViewTextBoxColumn()
        TanggalBerangkat = New DataGridViewTextBoxColumn()
        Status = New DataGridViewTextBoxColumn()
        Aksi = New DataGridViewButtonColumn()
        cbfilter = New ComboBox()
        lblhari = New Label()
        Label2 = New Label()
        Label1 = New Label()
        pnldetail = New RoundedPanel()
        dtselesai = New DateTimePicker()
        Label8 = New Label()
        Panel1 = New Panel()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Ba = New Label()
        Label3 = New Label()
        btnsimpan = New Button()
        btnbatal = New Button()
        lblstatus = New Label()
        cbstatus = New ComboBox()
        lblnosurat = New Label()
        lblrute = New Label()
        lblnoplat = New Label()
        lblsopir = New Label()
        lblnama = New Label()
        lblbarangberat = New Label()
        lbljudul = New Label()
        CType(dgvpenyelesaian, ComponentModel.ISupportInitialize).BeginInit()
        pnldetail.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgvpenyelesaian
        ' 
        dgvpenyelesaian.AllowUserToAddRows = False
        dgvpenyelesaian.AllowUserToDeleteRows = False
        dgvpenyelesaian.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        dgvpenyelesaian.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvpenyelesaian.BackgroundColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        dgvpenyelesaian.BorderStyle = BorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = Color.White
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvpenyelesaian.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvpenyelesaian.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvpenyelesaian.Columns.AddRange(New DataGridViewColumn() {IdPerjalanan, NoSurat, Pelanggan, Rute, JenisBarang, Berat, Truk, Sopir, TanggalBerangkat, Status, Aksi})
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = SystemColors.Window
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle3.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = SystemColors.Info
        DataGridViewCellStyle3.SelectionForeColor = Color.Black
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        dgvpenyelesaian.DefaultCellStyle = DataGridViewCellStyle3
        dgvpenyelesaian.EnableHeadersVisualStyles = False
        dgvpenyelesaian.GridColor = Color.LightGray
        dgvpenyelesaian.Location = New Point(37, 176)
        dgvpenyelesaian.MultiSelect = False
        dgvpenyelesaian.Name = "dgvpenyelesaian"
        dgvpenyelesaian.ReadOnly = True
        dgvpenyelesaian.RowHeadersVisible = False
        dgvpenyelesaian.RowHeadersWidth = 62
        dgvpenyelesaian.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvpenyelesaian.Size = New Size(1032, 224)
        dgvpenyelesaian.TabIndex = 40
        ' 
        ' IdPerjalanan
        ' 
        IdPerjalanan.HeaderText = "ID Perjalanan"
        IdPerjalanan.MinimumWidth = 8
        IdPerjalanan.Name = "IdPerjalanan"
        IdPerjalanan.ReadOnly = True
        ' 
        ' NoSurat
        ' 
        NoSurat.HeaderText = "No Surat"
        NoSurat.MinimumWidth = 8
        NoSurat.Name = "NoSurat"
        NoSurat.ReadOnly = True
        NoSurat.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Pelanggan
        ' 
        Pelanggan.HeaderText = "Pelanggan"
        Pelanggan.MinimumWidth = 8
        Pelanggan.Name = "Pelanggan"
        Pelanggan.ReadOnly = True
        Pelanggan.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Rute
        ' 
        Rute.HeaderText = "Rute"
        Rute.MinimumWidth = 8
        Rute.Name = "Rute"
        Rute.ReadOnly = True
        Rute.Resizable = DataGridViewTriState.True
        Rute.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' JenisBarang
        ' 
        JenisBarang.HeaderText = "Jenis Barang"
        JenisBarang.MinimumWidth = 8
        JenisBarang.Name = "JenisBarang"
        JenisBarang.ReadOnly = True
        JenisBarang.Resizable = DataGridViewTriState.True
        JenisBarang.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Berat
        ' 
        Berat.HeaderText = "Berat"
        Berat.MinimumWidth = 8
        Berat.Name = "Berat"
        Berat.ReadOnly = True
        Berat.Resizable = DataGridViewTriState.True
        Berat.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Truk
        ' 
        Truk.HeaderText = "Truk"
        Truk.MinimumWidth = 8
        Truk.Name = "Truk"
        Truk.ReadOnly = True
        ' 
        ' Sopir
        ' 
        Sopir.HeaderText = "Sopir"
        Sopir.MinimumWidth = 8
        Sopir.Name = "Sopir"
        Sopir.ReadOnly = True
        ' 
        ' TanggalBerangkat
        ' 
        TanggalBerangkat.HeaderText = "Tanggal Berangkat"
        TanggalBerangkat.MinimumWidth = 8
        TanggalBerangkat.Name = "TanggalBerangkat"
        TanggalBerangkat.ReadOnly = True
        ' 
        ' Status
        ' 
        Status.HeaderText = "Status"
        Status.MinimumWidth = 8
        Status.Name = "Status"
        Status.ReadOnly = True
        ' 
        ' Aksi
        ' 
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = Color.White
        DataGridViewCellStyle2.ForeColor = Color.Black
        DataGridViewCellStyle2.SelectionBackColor = Color.Gainsboro
        DataGridViewCellStyle2.SelectionForeColor = Color.DimGray
        Aksi.DefaultCellStyle = DataGridViewCellStyle2
        Aksi.FlatStyle = FlatStyle.Flat
        Aksi.HeaderText = "Aksi"
        Aksi.MinimumWidth = 8
        Aksi.Name = "Aksi"
        Aksi.ReadOnly = True
        Aksi.Text = "Detail"
        Aksi.UseColumnTextForButtonValue = True
        ' 
        ' cbfilter
        ' 
        cbfilter.DropDownStyle = ComboBoxStyle.DropDownList
        cbfilter.FormattingEnabled = True
        cbfilter.Items.AddRange(New Object() {"Semua Reservasi", "Menunggu Pemeriksaan", "Disetujui", "Ditolak"})
        cbfilter.Location = New Point(37, 123)
        cbfilter.Name = "cbfilter"
        cbfilter.Size = New Size(391, 33)
        cbfilter.TabIndex = 38
        ' 
        ' lblhari
        ' 
        lblhari.AutoSize = True
        lblhari.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblhari.Location = New Point(0, 48)
        lblhari.Name = "lblhari"
        lblhari.Padding = New Padding(30, 0, 0, 5)
        lblhari.Size = New Size(194, 30)
        lblhari.TabIndex = 36
        lblhari.Text = "Selesaikan pesanan"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(30, 95)
        Label2.Name = "Label2"
        Label2.Size = New Size(103, 25)
        Label2.TabIndex = 39
        Label2.Text = "Filter Status"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Dock = DockStyle.Top
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(25, 10, 0, 0)
        Label1.Size = New Size(210, 48)
        Label1.TabIndex = 35
        Label1.Text = "Penyelesaian"
        ' 
        ' pnldetail
        ' 
        pnldetail.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnldetail.BackColor = Color.White
        pnldetail.Controls.Add(dtselesai)
        pnldetail.Controls.Add(Label8)
        pnldetail.Controls.Add(Panel1)
        pnldetail.Controls.Add(Label7)
        pnldetail.Controls.Add(Label6)
        pnldetail.Controls.Add(Label5)
        pnldetail.Controls.Add(Label4)
        pnldetail.Controls.Add(Ba)
        pnldetail.Controls.Add(Label3)
        pnldetail.Controls.Add(btnsimpan)
        pnldetail.Controls.Add(btnbatal)
        pnldetail.Controls.Add(lblstatus)
        pnldetail.Controls.Add(cbstatus)
        pnldetail.Controls.Add(lblnosurat)
        pnldetail.Controls.Add(lblrute)
        pnldetail.Controls.Add(lblnoplat)
        pnldetail.Controls.Add(lblsopir)
        pnldetail.Controls.Add(lblnama)
        pnldetail.Controls.Add(lblbarangberat)
        pnldetail.Location = New Point(37, 452)
        pnldetail.Name = "pnldetail"
        pnldetail.Padding = New Padding(20, 0, 0, 0)
        pnldetail.Size = New Size(1032, 255)
        pnldetail.TabIndex = 37
        pnldetail.Visible = False
        ' 
        ' dtselesai
        ' 
        dtselesai.Location = New Point(623, 120)
        dtselesai.Name = "dtselesai"
        dtselesai.Size = New Size(388, 31)
        dtselesai.TabIndex = 109
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.White
        Label8.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.Black
        Label8.Location = New Point(620, 92)
        Label8.Name = "Label8"
        Label8.Size = New Size(131, 25)
        Label8.TabIndex = 108
        Label8.Text = "Tanggal Selesai"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.DarkGray
        Panel1.Location = New Point(610, 18)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1, 230)
        Panel1.TabIndex = 107
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.White
        Label7.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(427, 113)
        Label7.Name = "Label7"
        Label7.Size = New Size(54, 25)
        Label7.TabIndex = 106
        Label7.Text = "Sopir"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.White
        Label6.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(427, 22)
        Label6.Name = "Label6"
        Label6.Size = New Size(48, 25)
        Label6.TabIndex = 105
        Label6.Text = "Rute"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.White
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(252, 113)
        Label5.Name = "Label5"
        Label5.Size = New Size(44, 25)
        Label5.TabIndex = 104
        Label5.Text = "Truk"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.White
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(252, 22)
        Label4.Name = "Label4"
        Label4.Size = New Size(94, 25)
        Label4.TabIndex = 103
        Label4.Text = "Pelanggan"
        ' 
        ' Ba
        ' 
        Ba.AutoSize = True
        Ba.BackColor = Color.White
        Ba.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Ba.ForeColor = Color.Black
        Ba.Location = New Point(21, 113)
        Ba.Name = "Ba"
        Ba.Size = New Size(67, 25)
        Ba.TabIndex = 102
        Ba.Text = "Barang"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.White
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(21, 22)
        Label3.Name = "Label3"
        Label3.Size = New Size(82, 25)
        Label3.TabIndex = 101
        Label3.Text = "No Surat"
        ' 
        ' btnsimpan
        ' 
        btnsimpan.BackColor = Color.Transparent
        btnsimpan.BackgroundImage = My.Resources.Resources.simpan
        btnsimpan.BackgroundImageLayout = ImageLayout.Stretch
        btnsimpan.FlatAppearance.BorderSize = 0
        btnsimpan.FlatStyle = FlatStyle.Flat
        btnsimpan.Location = New Point(908, 203)
        btnsimpan.Name = "btnsimpan"
        btnsimpan.Size = New Size(103, 45)
        btnsimpan.TabIndex = 99
        btnsimpan.UseVisualStyleBackColor = False
        ' 
        ' btnbatal
        ' 
        btnbatal.BackColor = Color.Transparent
        btnbatal.BackgroundImage = My.Resources.Resources.btlminisize
        btnbatal.BackgroundImageLayout = ImageLayout.Stretch
        btnbatal.FlatAppearance.BorderSize = 0
        btnbatal.FlatStyle = FlatStyle.Flat
        btnbatal.Location = New Point(819, 203)
        btnbatal.Name = "btnbatal"
        btnbatal.Size = New Size(83, 45)
        btnbatal.TabIndex = 100
        btnbatal.UseVisualStyleBackColor = False
        ' 
        ' lblstatus
        ' 
        lblstatus.AutoSize = True
        lblstatus.BackColor = Color.White
        lblstatus.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblstatus.ForeColor = Color.Black
        lblstatus.Location = New Point(620, 22)
        lblstatus.Name = "lblstatus"
        lblstatus.Size = New Size(60, 25)
        lblstatus.TabIndex = 98
        lblstatus.Text = "Status"
        ' 
        ' cbstatus
        ' 
        cbstatus.DropDownStyle = ComboBoxStyle.DropDownList
        cbstatus.FormattingEnabled = True
        cbstatus.Items.AddRange(New Object() {"Semua Reservasi", "Menunggu Pemeriksaan", "Disetujui", "Ditolak"})
        cbstatus.Location = New Point(623, 50)
        cbstatus.Name = "cbstatus"
        cbstatus.Size = New Size(388, 33)
        cbstatus.TabIndex = 97
        ' 
        ' lblnosurat
        ' 
        lblnosurat.AutoSize = True
        lblnosurat.BackColor = Color.White
        lblnosurat.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblnosurat.ForeColor = Color.Black
        lblnosurat.Location = New Point(28, 58)
        lblnosurat.Name = "lblnosurat"
        lblnosurat.Size = New Size(91, 25)
        lblnosurat.TabIndex = 96
        lblnosurat.Text = "lblnosurat"
        ' 
        ' lblrute
        ' 
        lblrute.AutoSize = True
        lblrute.BackColor = Color.White
        lblrute.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblrute.ForeColor = Color.Black
        lblrute.Location = New Point(432, 58)
        lblrute.Name = "lblrute"
        lblrute.Size = New Size(62, 25)
        lblrute.TabIndex = 95
        lblrute.Text = "lblrute"
        ' 
        ' lblnoplat
        ' 
        lblnoplat.AutoSize = True
        lblnoplat.BackColor = Color.White
        lblnoplat.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblnoplat.ForeColor = Color.Black
        lblnoplat.Location = New Point(257, 138)
        lblnoplat.Name = "lblnoplat"
        lblnoplat.Size = New Size(82, 25)
        lblnoplat.TabIndex = 94
        lblnoplat.Text = "lblnoplat"
        ' 
        ' lblsopir
        ' 
        lblsopir.AutoSize = True
        lblsopir.BackColor = Color.White
        lblsopir.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblsopir.ForeColor = Color.Black
        lblsopir.Location = New Point(432, 138)
        lblsopir.Name = "lblsopir"
        lblsopir.Size = New Size(71, 25)
        lblsopir.TabIndex = 93
        lblsopir.Text = "lblsopir"
        ' 
        ' lblnama
        ' 
        lblnama.AutoSize = True
        lblnama.BackColor = Color.White
        lblnama.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblnama.ForeColor = Color.Black
        lblnama.Location = New Point(257, 58)
        lblnama.Name = "lblnama"
        lblnama.Size = New Size(75, 25)
        lblnama.TabIndex = 92
        lblnama.Text = "lblnama"
        ' 
        ' lblbarangberat
        ' 
        lblbarangberat.AutoSize = True
        lblbarangberat.BackColor = Color.White
        lblbarangberat.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblbarangberat.ForeColor = Color.Black
        lblbarangberat.Location = New Point(28, 138)
        lblbarangberat.Name = "lblbarangberat"
        lblbarangberat.Size = New Size(128, 25)
        lblbarangberat.TabIndex = 90
        lblbarangberat.Text = "lblbarangberat"
        ' 
        ' lbljudul
        ' 
        lbljudul.AutoSize = True
        lbljudul.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbljudul.Location = New Point(37, 417)
        lbljudul.Name = "lbljudul"
        lbljudul.Size = New Size(219, 32)
        lbljudul.TabIndex = 41
        lbljudul.Text = "Detail Pengiriman"
        lbljudul.Visible = False
        ' 
        ' UC_Penyelesaian
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        Controls.Add(lbljudul)
        Controls.Add(dgvpenyelesaian)
        Controls.Add(cbfilter)
        Controls.Add(lblhari)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(pnldetail)
        Name = "UC_Penyelesaian"
        Size = New Size(1094, 710)
        CType(dgvpenyelesaian, ComponentModel.ISupportInitialize).EndInit()
        pnldetail.ResumeLayout(False)
        pnldetail.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvpenyelesaian As DataGridView
    Friend WithEvents cbfilter As ComboBox
    Friend WithEvents lblhari As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents pnldetail As RoundedPanel
    Friend WithEvents lblnosurat As Label
    Friend WithEvents lblrute As Label
    Friend WithEvents lblnoplat As Label
    Friend WithEvents lblsopir As Label
    Friend WithEvents lblnama As Label
    Friend WithEvents lblbarangberat As Label
    Friend WithEvents lblstatus As Label
    Friend WithEvents cbstatus As ComboBox
    Friend WithEvents btnsimpan As Button
    Friend WithEvents btnbatal As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents lbljudul As Label
    Friend WithEvents Ba As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents dtselesai As DateTimePicker
    Friend WithEvents Label8 As Label
    Friend WithEvents IdPerjalanan As DataGridViewTextBoxColumn
    Friend WithEvents NoSurat As DataGridViewTextBoxColumn
    Friend WithEvents Pelanggan As DataGridViewTextBoxColumn
    Friend WithEvents Rute As DataGridViewTextBoxColumn
    Friend WithEvents JenisBarang As DataGridViewTextBoxColumn
    Friend WithEvents Berat As DataGridViewTextBoxColumn
    Friend WithEvents Truk As DataGridViewTextBoxColumn
    Friend WithEvents Sopir As DataGridViewTextBoxColumn
    Friend WithEvents TanggalBerangkat As DataGridViewTextBoxColumn
    Friend WithEvents Status As DataGridViewTextBoxColumn
    Friend WithEvents Aksi As DataGridViewButtonColumn

End Class
