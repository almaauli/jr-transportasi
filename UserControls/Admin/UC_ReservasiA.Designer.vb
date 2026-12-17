<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_ReservasiA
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
        txtcari = New RoundedTextBox()
        pnldetail = New RoundedPanel()
        lblberat = New Label()
        lblunit = New Label()
        lblbarang = New Label()
        lblAT = New Label()
        lblAJ = New Label()
        lblnama = New Label()
        txttolak = New RoundedTextBox()
        btnsetuju = New Button()
        btntolak = New Button()
        lblhari = New Label()
        Label1 = New Label()
        dgvreservasi = New DataGridView()
        ID = New DataGridViewTextBoxColumn()
        Pelanggan = New DataGridViewTextBoxColumn()
        Rute = New DataGridViewTextBoxColumn()
        JenisBarang = New DataGridViewTextBoxColumn()
        Berat = New DataGridViewTextBoxColumn()
        JadwalPengiriman = New DataGridViewTextBoxColumn()
        Total = New DataGridViewTextBoxColumn()
        Status = New DataGridViewTextBoxColumn()
        btncari = New Button()
        lbljudul = New Label()
        pnldetail.SuspendLayout()
        CType(dgvreservasi, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtcari
        ' 
        txtcari.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtcari.BackColor = Color.White
        txtcari.Location = New Point(29, 90)
        txtcari.Name = "txtcari"
        txtcari.Padding = New Padding(10, 8, 10, 5)
        txtcari.PasswordChar = ChrW(0)
        txtcari.Placeholder = "Cari dengan ID atau Nama"
        txtcari.Size = New Size(937, 50)
        txtcari.TabIndex = 60
        txtcari.UseSystemPasswordChar = False
        ' 
        ' pnldetail
        ' 
        pnldetail.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        pnldetail.BackColor = Color.White
        pnldetail.Controls.Add(lblberat)
        pnldetail.Controls.Add(lblunit)
        pnldetail.Controls.Add(lblbarang)
        pnldetail.Controls.Add(lblAT)
        pnldetail.Controls.Add(lblAJ)
        pnldetail.Controls.Add(lblnama)
        pnldetail.Controls.Add(txttolak)
        pnldetail.Controls.Add(btnsetuju)
        pnldetail.Controls.Add(btntolak)
        pnldetail.Location = New Point(29, 400)
        pnldetail.Name = "pnldetail"
        pnldetail.Size = New Size(1031, 293)
        pnldetail.TabIndex = 62
        ' 
        ' lblberat
        ' 
        lblberat.AutoSize = True
        lblberat.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblberat.Location = New Point(31, 234)
        lblberat.Name = "lblberat"
        lblberat.Size = New Size(52, 25)
        lblberat.TabIndex = 72
        lblberat.Text = "00kg"
        ' 
        ' lblunit
        ' 
        lblunit.AutoSize = True
        lblunit.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblunit.Location = New Point(31, 209)
        lblunit.Name = "lblunit"
        lblunit.Size = New Size(187, 25)
        lblunit.TabIndex = 70
        lblunit.Text = "Truk tersedia : 0 unit"
        ' 
        ' lblbarang
        ' 
        lblbarang.AutoSize = True
        lblbarang.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblbarang.Location = New Point(31, 158)
        lblbarang.Name = "lblbarang"
        lblbarang.Size = New Size(81, 25)
        lblbarang.TabIndex = 67
        lblbarang.Text = "Barang : "
        ' 
        ' lblAT
        ' 
        lblAT.AutoSize = True
        lblAT.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAT.Location = New Point(31, 124)
        lblAT.Name = "lblAT"
        lblAT.Size = New Size(139, 25)
        lblAT.TabIndex = 66
        lblAT.Text = "Alamat Tujuan : "
        ' 
        ' lblAJ
        ' 
        lblAJ.AutoSize = True
        lblAJ.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAJ.Location = New Point(31, 90)
        lblAJ.Name = "lblAJ"
        lblAJ.Size = New Size(145, 25)
        lblAJ.TabIndex = 65
        lblAJ.Text = "Alamat Jemput : "
        ' 
        ' lblnama
        ' 
        lblnama.AutoSize = True
        lblnama.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblnama.Location = New Point(31, 29)
        lblnama.Name = "lblnama"
        lblnama.Size = New Size(146, 25)
        lblnama.TabIndex = 64
        lblnama.Text = "Nama Pelanggan"
        ' 
        ' txttolak
        ' 
        txttolak.AutoSize = True
        txttolak.BackColor = Color.White
        txttolak.Location = New Point(525, 29)
        txttolak.Name = "txttolak"
        txttolak.Padding = New Padding(10, 8, 10, 5)
        txttolak.PasswordChar = ChrW(0)
        txttolak.Placeholder = "Catatan penolakan (jika ditolak)"
        txttolak.Size = New Size(464, 187)
        txttolak.TabIndex = 61
        txttolak.UseSystemPasswordChar = False
        ' 
        ' btnsetuju
        ' 
        btnsetuju.BackColor = Color.Transparent
        btnsetuju.BackgroundImage = My.Resources.Resources.setuju
        btnsetuju.BackgroundImageLayout = ImageLayout.Stretch
        btnsetuju.FlatAppearance.BorderSize = 0
        btnsetuju.FlatStyle = FlatStyle.Flat
        btnsetuju.Location = New Point(886, 222)
        btnsetuju.Name = "btnsetuju"
        btnsetuju.Size = New Size(103, 49)
        btnsetuju.TabIndex = 40
        btnsetuju.UseVisualStyleBackColor = False
        ' 
        ' btntolak
        ' 
        btntolak.BackColor = Color.Transparent
        btntolak.BackgroundImage = My.Resources.Resources.tolak
        btntolak.BackgroundImageLayout = ImageLayout.Stretch
        btntolak.FlatAppearance.BorderSize = 0
        btntolak.FlatStyle = FlatStyle.Flat
        btntolak.Location = New Point(797, 222)
        btntolak.Name = "btntolak"
        btntolak.Size = New Size(83, 49)
        btntolak.TabIndex = 41
        btntolak.UseVisualStyleBackColor = False
        ' 
        ' lblhari
        ' 
        lblhari.AutoSize = True
        lblhari.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblhari.Location = New Point(0, 48)
        lblhari.Name = "lblhari"
        lblhari.Padding = New Padding(25, 0, 0, 5)
        lblhari.Size = New Size(276, 30)
        lblhari.TabIndex = 58
        lblhari.Text = "Periksa Reservasi dan verifikasi"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Dock = DockStyle.Top
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(20, 10, 0, 0)
        Label1.Size = New Size(158, 48)
        Label1.TabIndex = 57
        Label1.Text = "Reservasi"
        ' 
        ' dgvreservasi
        ' 
        dgvreservasi.AllowUserToAddRows = False
        dgvreservasi.AllowUserToDeleteRows = False
        dgvreservasi.AllowUserToResizeColumns = False
        dgvreservasi.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvreservasi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvreservasi.BackgroundColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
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
        dgvreservasi.Columns.AddRange(New DataGridViewColumn() {ID, Pelanggan, Rute, JenisBarang, Berat, JadwalPengiriman, Total, Status})
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Info
        DataGridViewCellStyle2.SelectionForeColor = Color.Black
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvreservasi.DefaultCellStyle = DataGridViewCellStyle2
        dgvreservasi.EnableHeadersVisualStyles = False
        dgvreservasi.Location = New Point(29, 155)
        dgvreservasi.MultiSelect = False
        dgvreservasi.Name = "dgvreservasi"
        dgvreservasi.ReadOnly = True
        dgvreservasi.RowHeadersVisible = False
        dgvreservasi.RowHeadersWidth = 62
        dgvreservasi.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvreservasi.Size = New Size(1031, 207)
        dgvreservasi.TabIndex = 59
        ' 
        ' ID
        ' 
        ID.HeaderText = "ID"
        ID.MinimumWidth = 8
        ID.Name = "ID"
        ID.ReadOnly = True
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
        Rute.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' JenisBarang
        ' 
        JenisBarang.HeaderText = "Jenis Barang"
        JenisBarang.MinimumWidth = 8
        JenisBarang.Name = "JenisBarang"
        JenisBarang.ReadOnly = True
        JenisBarang.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Berat
        ' 
        Berat.HeaderText = "Berat"
        Berat.MinimumWidth = 8
        Berat.Name = "Berat"
        Berat.ReadOnly = True
        Berat.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' JadwalPengiriman
        ' 
        JadwalPengiriman.HeaderText = "Jadwal Pengiriman"
        JadwalPengiriman.MinimumWidth = 8
        JadwalPengiriman.Name = "JadwalPengiriman"
        JadwalPengiriman.ReadOnly = True
        JadwalPengiriman.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Total
        ' 
        Total.HeaderText = "Total"
        Total.MinimumWidth = 8
        Total.Name = "Total"
        Total.ReadOnly = True
        ' 
        ' Status
        ' 
        Status.HeaderText = "Status"
        Status.MinimumWidth = 8
        Status.Name = "Status"
        Status.ReadOnly = True
        Status.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' btncari
        ' 
        btncari.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btncari.BackColor = Color.Transparent
        btncari.BackgroundImage = My.Resources.Resources.cari
        btncari.BackgroundImageLayout = ImageLayout.Stretch
        btncari.FlatAppearance.BorderSize = 0
        btncari.FlatStyle = FlatStyle.Flat
        btncari.Location = New Point(972, 90)
        btncari.Name = "btncari"
        btncari.Size = New Size(88, 50)
        btncari.TabIndex = 61
        btncari.UseVisualStyleBackColor = False
        ' 
        ' lbljudul
        ' 
        lbljudul.AutoSize = True
        lbljudul.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbljudul.Location = New Point(29, 365)
        lbljudul.Name = "lbljudul"
        lbljudul.Size = New Size(158, 32)
        lbljudul.TabIndex = 31
        lbljudul.Text = "Pemeriksaan"
        ' 
        ' UC_ReservasiA
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        Controls.Add(pnldetail)
        Controls.Add(txtcari)
        Controls.Add(lblhari)
        Controls.Add(Label1)
        Controls.Add(dgvreservasi)
        Controls.Add(btncari)
        Controls.Add(lbljudul)
        Name = "UC_ReservasiA"
        Size = New Size(1094, 710)
        pnldetail.ResumeLayout(False)
        pnldetail.PerformLayout()
        CType(dgvreservasi, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtcari As RoundedTextBox
    Friend WithEvents txttarif As RoundedTextBox
    Friend WithEvents pnldetail As RoundedPanel
    Friend WithEvents btnsetuju As Button
    Friend WithEvents btntolak As Button
    Friend WithEvents txtkotaT As RoundedTextBox
    Friend WithEvents txtkotaA As RoundedTextBox
    Friend WithEvents lblhari As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvreservasi As DataGridView
    Friend WithEvents btncari As Button
    Friend WithEvents txttolak As RoundedTextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents lblunit As Label
    Friend WithEvents lblbarang As Label
    Friend WithEvents lblAT As Label
    Friend WithEvents lblAJ As Label
    Friend WithEvents lblnama As Label
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents Pelanggan As DataGridViewTextBoxColumn
    Friend WithEvents Rute As DataGridViewTextBoxColumn
    Friend WithEvents JenisBarang As DataGridViewTextBoxColumn
    Friend WithEvents Berat As DataGridViewTextBoxColumn
    Friend WithEvents JadwalPengiriman As DataGridViewTextBoxColumn
    Friend WithEvents Total As DataGridViewTextBoxColumn
    Friend WithEvents Status As DataGridViewTextBoxColumn
    Friend WithEvents lbljudul As Label
    Friend WithEvents lblberat As Label

End Class
