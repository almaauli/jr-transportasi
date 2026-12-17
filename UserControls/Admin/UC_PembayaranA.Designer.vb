<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_PembayaranA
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
        lbltotal = New Label()
        btnsetuju = New Button()
        txttolak = New RoundedTextBox()
        btntolak = New Button()
        pnldetail = New RoundedPanel()
        picbukti = New PictureBox()
        Label2 = New Label()
        lblhari = New Label()
        Label1 = New Label()
        dgvpembayaran = New DataGridView()
        ID = New DataGridViewTextBoxColumn()
        TanggalPembayaran = New DataGridViewTextBoxColumn()
        MetodePembayaran = New DataGridViewTextBoxColumn()
        BuktiPembayaran = New DataGridViewTextBoxColumn()
        Total = New DataGridViewTextBoxColumn()
        CatatanPenolakan = New DataGridViewTextBoxColumn()
        Status = New DataGridViewTextBoxColumn()
        btncari = New Button()
        lbljudul = New Label()
        txtcari = New RoundedTextBox()
        pnldetail.SuspendLayout()
        CType(picbukti, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvpembayaran, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lbltotal
        ' 
        lbltotal.AutoSize = True
        lbltotal.Font = New Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbltotal.Location = New Point(293, 66)
        lbltotal.Name = "lbltotal"
        lbltotal.Size = New Size(174, 36)
        lbltotal.TabIndex = 65
        lbltotal.Text = "Rp 0.000.000"
        ' 
        ' btnsetuju
        ' 
        btnsetuju.BackColor = Color.Transparent
        btnsetuju.BackgroundImage = My.Resources.Resources.tandai
        btnsetuju.BackgroundImageLayout = ImageLayout.Stretch
        btnsetuju.FlatAppearance.BorderSize = 0
        btnsetuju.FlatStyle = FlatStyle.Flat
        btnsetuju.Location = New Point(887, 258)
        btnsetuju.Name = "btnsetuju"
        btnsetuju.Size = New Size(120, 49)
        btnsetuju.TabIndex = 40
        btnsetuju.UseVisualStyleBackColor = False
        ' 
        ' txttolak
        ' 
        txttolak.BackColor = Color.White
        txttolak.Location = New Point(293, 113)
        txttolak.Name = "txttolak"
        txttolak.Padding = New Padding(10, 8, 10, 5)
        txttolak.PasswordChar = ChrW(0)
        txttolak.Placeholder = "Catatan penolakan (jika ditolak)"
        txttolak.Size = New Size(714, 126)
        txttolak.TabIndex = 61
        txttolak.UseSystemPasswordChar = False
        ' 
        ' btntolak
        ' 
        btntolak.BackColor = Color.Transparent
        btntolak.BackgroundImage = My.Resources.Resources.tolak
        btntolak.BackgroundImageLayout = ImageLayout.Stretch
        btntolak.FlatAppearance.BorderSize = 0
        btntolak.FlatStyle = FlatStyle.Flat
        btntolak.Location = New Point(798, 258)
        btntolak.Name = "btntolak"
        btntolak.Size = New Size(83, 49)
        btntolak.TabIndex = 41
        btntolak.UseVisualStyleBackColor = False
        ' 
        ' pnldetail
        ' 
        pnldetail.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnldetail.BackColor = Color.White
        pnldetail.Controls.Add(picbukti)
        pnldetail.Controls.Add(Label2)
        pnldetail.Controls.Add(lbltotal)
        pnldetail.Controls.Add(txttolak)
        pnldetail.Controls.Add(btnsetuju)
        pnldetail.Controls.Add(btntolak)
        pnldetail.Location = New Point(29, 346)
        pnldetail.Name = "pnldetail"
        pnldetail.Size = New Size(1031, 326)
        pnldetail.TabIndex = 70
        ' 
        ' picbukti
        ' 
        picbukti.BackColor = Color.WhiteSmoke
        picbukti.Location = New Point(39, 36)
        picbukti.Name = "picbukti"
        picbukti.Size = New Size(234, 258)
        picbukti.SizeMode = PictureBoxSizeMode.Zoom
        picbukti.TabIndex = 69
        picbukti.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(293, 36)
        Label2.Name = "Label2"
        Label2.Size = New Size(223, 25)
        Label2.TabIndex = 70
        Label2.Text = "Jumlah yang harus dibayar"
        ' 
        ' lblhari
        ' 
        lblhari.AutoSize = True
        lblhari.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblhari.Location = New Point(0, 58)
        lblhari.Name = "lblhari"
        lblhari.Padding = New Padding(25, 0, 0, 5)
        lblhari.Size = New Size(244, 30)
        lblhari.TabIndex = 66
        lblhari.Text = "Periksa bukti dan verifikasi"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Dock = DockStyle.Top
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(20, 10, 0, 0)
        Label1.Size = New Size(199, 48)
        Label1.TabIndex = 65
        Label1.Text = "Pembayaran"
        ' 
        ' dgvpembayaran
        ' 
        dgvpembayaran.AllowUserToAddRows = False
        dgvpembayaran.AllowUserToDeleteRows = False
        dgvpembayaran.AllowUserToResizeColumns = False
        dgvpembayaran.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        dgvpembayaran.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvpembayaran.BackgroundColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        dgvpembayaran.BorderStyle = BorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = Color.White
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvpembayaran.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvpembayaran.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvpembayaran.Columns.AddRange(New DataGridViewColumn() {ID, TanggalPembayaran, MetodePembayaran, BuktiPembayaran, Total, CatatanPenolakan, Status})
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Info
        DataGridViewCellStyle2.SelectionForeColor = Color.Black
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvpembayaran.DefaultCellStyle = DataGridViewCellStyle2
        dgvpembayaran.EnableHeadersVisualStyles = False
        dgvpembayaran.Location = New Point(29, 165)
        dgvpembayaran.MultiSelect = False
        dgvpembayaran.Name = "dgvpembayaran"
        dgvpembayaran.ReadOnly = True
        dgvpembayaran.RowHeadersVisible = False
        dgvpembayaran.RowHeadersWidth = 62
        dgvpembayaran.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvpembayaran.Size = New Size(1031, 125)
        dgvpembayaran.TabIndex = 67
        ' 
        ' ID
        ' 
        ID.HeaderText = "ID"
        ID.MinimumWidth = 8
        ID.Name = "ID"
        ID.ReadOnly = True
        ' 
        ' TanggalPembayaran
        ' 
        TanggalPembayaran.HeaderText = "Tanggal Pembayaran"
        TanggalPembayaran.MinimumWidth = 8
        TanggalPembayaran.Name = "TanggalPembayaran"
        TanggalPembayaran.ReadOnly = True
        ' 
        ' MetodePembayaran
        ' 
        MetodePembayaran.HeaderText = "Metode Pembayaran"
        MetodePembayaran.MinimumWidth = 8
        MetodePembayaran.Name = "MetodePembayaran"
        MetodePembayaran.ReadOnly = True
        MetodePembayaran.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' BuktiPembayaran
        ' 
        BuktiPembayaran.HeaderText = "Bukti Pembayaran"
        BuktiPembayaran.MinimumWidth = 8
        BuktiPembayaran.Name = "BuktiPembayaran"
        BuktiPembayaran.ReadOnly = True
        BuktiPembayaran.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Total
        ' 
        Total.HeaderText = "Total"
        Total.MinimumWidth = 8
        Total.Name = "Total"
        Total.ReadOnly = True
        ' 
        ' CatatanPenolakan
        ' 
        CatatanPenolakan.HeaderText = "Catatan Penolakan"
        CatatanPenolakan.MinimumWidth = 8
        CatatanPenolakan.Name = "CatatanPenolakan"
        CatatanPenolakan.ReadOnly = True
        ' 
        ' Status
        ' 
        Status.HeaderText = "Status"
        Status.MinimumWidth = 8
        Status.Name = "Status"
        Status.ReadOnly = True
        ' 
        ' btncari
        ' 
        btncari.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btncari.BackColor = Color.Transparent
        btncari.BackgroundImage = My.Resources.Resources.cari
        btncari.BackgroundImageLayout = ImageLayout.Stretch
        btncari.FlatAppearance.BorderSize = 0
        btncari.FlatStyle = FlatStyle.Flat
        btncari.Location = New Point(972, 100)
        btncari.Name = "btncari"
        btncari.Size = New Size(88, 50)
        btncari.TabIndex = 69
        btncari.UseVisualStyleBackColor = False
        ' 
        ' lbljudul
        ' 
        lbljudul.AutoSize = True
        lbljudul.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbljudul.Location = New Point(29, 311)
        lbljudul.Name = "lbljudul"
        lbljudul.Size = New Size(118, 32)
        lbljudul.TabIndex = 64
        lbljudul.Text = "Verifikasi"
        ' 
        ' txtcari
        ' 
        txtcari.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtcari.BackColor = Color.White
        txtcari.Location = New Point(29, 100)
        txtcari.Name = "txtcari"
        txtcari.Padding = New Padding(10, 8, 10, 5)
        txtcari.PasswordChar = ChrW(0)
        txtcari.Placeholder = "Cari dengan ID atau Nama"
        txtcari.Size = New Size(937, 50)
        txtcari.TabIndex = 68
        txtcari.UseSystemPasswordChar = False
        ' 
        ' UC_PembayaranA
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        Controls.Add(pnldetail)
        Controls.Add(lblhari)
        Controls.Add(Label1)
        Controls.Add(dgvpembayaran)
        Controls.Add(btncari)
        Controls.Add(lbljudul)
        Controls.Add(txtcari)
        Name = "UC_PembayaranA"
        Size = New Size(1094, 710)
        pnldetail.ResumeLayout(False)
        pnldetail.PerformLayout()
        CType(picbukti, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvpembayaran, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents lblt As Label
    Friend WithEvents lblbarang As Label
    Friend WithEvents lblAT As Label
    Friend WithEvents lbltotal As Label
    Friend WithEvents lblnama As Label
    Friend WithEvents btnsetuju As Button
    Friend WithEvents txttolak As RoundedTextBox
    Friend WithEvents btntolak As Button
    Friend WithEvents pnldetail As RoundedPanel
    Friend WithEvents lblhari As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvpembayaran As DataGridView
    Friend WithEvents btncari As Button
    Friend WithEvents lbljudul As Label
    Friend WithEvents txtcari As RoundedTextBox
    Friend WithEvents picbukti As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents TanggalPembayaran As DataGridViewTextBoxColumn
    Friend WithEvents MetodePembayaran As DataGridViewTextBoxColumn
    Friend WithEvents BuktiPembayaran As DataGridViewTextBoxColumn
    Friend WithEvents Total As DataGridViewTextBoxColumn
    Friend WithEvents CatatanPenolakan As DataGridViewTextBoxColumn
    Friend WithEvents Status As DataGridViewTextBoxColumn

End Class
