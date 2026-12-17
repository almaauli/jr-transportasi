<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_Bank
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
        txtpemilik = New RoundedTextBox()
        pnlform = New RoundedPanel()
        btnpilih = New Button()
        piclogo = New PictureBox()
        Label4 = New Label()
        cbstatus = New ComboBox()
        btnsimpan = New Button()
        btnbatal = New Button()
        Label5 = New Label()
        txtnorek = New RoundedTextBox()
        Label2 = New Label()
        txtnama = New RoundedTextBox()
        Label3 = New Label()
        lbljudul = New Label()
        lblhari = New Label()
        Label1 = New Label()
        dgvbank = New DataGridView()
        ID = New DataGridViewTextBoxColumn()
        NamaBank = New DataGridViewTextBoxColumn()
        NomorRekening = New DataGridViewTextBoxColumn()
        NamaPemilik = New DataGridViewTextBoxColumn()
        Logo = New DataGridViewImageColumn()
        Status = New DataGridViewTextBoxColumn()
        Aksi = New DataGridViewButtonColumn()
        Aksi2 = New DataGridViewButtonColumn()
        btntambah = New Button()
        pnlform.SuspendLayout()
        CType(piclogo, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvbank, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtcari
        ' 
        txtcari.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtcari.BackColor = Color.White
        txtcari.Location = New Point(29, 99)
        txtcari.Name = "txtcari"
        txtcari.Padding = New Padding(10, 8, 10, 5)
        txtcari.PasswordChar = ChrW(0)
        txtcari.Placeholder = "Cari dengan ID atau Nama"
        txtcari.Size = New Size(510, 50)
        txtcari.TabIndex = 60
        txtcari.UseSystemPasswordChar = False
        ' 
        ' txtpemilik
        ' 
        txtpemilik.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtpemilik.BackColor = Color.White
        txtpemilik.Location = New Point(21, 272)
        txtpemilik.Name = "txtpemilik"
        txtpemilik.Padding = New Padding(10, 8, 10, 5)
        txtpemilik.PasswordChar = ChrW(0)
        txtpemilik.Placeholder = ""
        txtpemilik.Size = New Size(381, 50)
        txtpemilik.TabIndex = 42
        txtpemilik.UseSystemPasswordChar = False
        ' 
        ' pnlform
        ' 
        pnlform.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Right
        pnlform.BackColor = Color.White
        pnlform.Controls.Add(btnpilih)
        pnlform.Controls.Add(piclogo)
        pnlform.Controls.Add(Label4)
        pnlform.Controls.Add(cbstatus)
        pnlform.Controls.Add(txtpemilik)
        pnlform.Controls.Add(btnsimpan)
        pnlform.Controls.Add(btnbatal)
        pnlform.Controls.Add(Label5)
        pnlform.Controls.Add(txtnorek)
        pnlform.Controls.Add(Label2)
        pnlform.Controls.Add(txtnama)
        pnlform.Controls.Add(Label3)
        pnlform.Controls.Add(lbljudul)
        pnlform.Location = New Point(649, 99)
        pnlform.Name = "pnlform"
        pnlform.Size = New Size(422, 591)
        pnlform.TabIndex = 62
        ' 
        ' btnpilih
        ' 
        btnpilih.BackColor = Color.White
        btnpilih.BackgroundImageLayout = ImageLayout.Stretch
        btnpilih.FlatAppearance.BorderSize = 0
        btnpilih.FlatAppearance.MouseDownBackColor = Color.WhiteSmoke
        btnpilih.FlatAppearance.MouseOverBackColor = Color.WhiteSmoke
        btnpilih.FlatStyle = FlatStyle.Flat
        btnpilih.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnpilih.Location = New Point(142, 414)
        btnpilih.Name = "btnpilih"
        btnpilih.Size = New Size(108, 36)
        btnpilih.TabIndex = 67
        btnpilih.Text = "Pilih Logo"
        btnpilih.UseVisualStyleBackColor = False
        ' 
        ' piclogo
        ' 
        piclogo.Location = New Point(21, 414)
        piclogo.Name = "piclogo"
        piclogo.Size = New Size(115, 112)
        piclogo.SizeMode = PictureBoxSizeMode.Zoom
        piclogo.TabIndex = 66
        piclogo.TabStop = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.White
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(21, 337)
        Label4.Name = "Label4"
        Label4.Size = New Size(60, 25)
        Label4.TabIndex = 64
        Label4.Text = "Status"
        ' 
        ' cbstatus
        ' 
        cbstatus.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        cbstatus.FormattingEnabled = True
        cbstatus.Location = New Point(21, 365)
        cbstatus.Name = "cbstatus"
        cbstatus.Size = New Size(381, 33)
        cbstatus.TabIndex = 63
        ' 
        ' btnsimpan
        ' 
        btnsimpan.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnsimpan.BackColor = Color.Transparent
        btnsimpan.BackgroundImage = My.Resources.Resources.simpan
        btnsimpan.BackgroundImageLayout = ImageLayout.Stretch
        btnsimpan.FlatAppearance.BorderSize = 0
        btnsimpan.FlatStyle = FlatStyle.Flat
        btnsimpan.Location = New Point(299, 527)
        btnsimpan.Name = "btnsimpan"
        btnsimpan.Size = New Size(103, 49)
        btnsimpan.TabIndex = 40
        btnsimpan.UseVisualStyleBackColor = False
        ' 
        ' btnbatal
        ' 
        btnbatal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnbatal.BackColor = Color.Transparent
        btnbatal.BackgroundImage = My.Resources.Resources.btlminisize
        btnbatal.BackgroundImageLayout = ImageLayout.Stretch
        btnbatal.FlatAppearance.BorderSize = 0
        btnbatal.FlatStyle = FlatStyle.Flat
        btnbatal.Location = New Point(210, 527)
        btnbatal.Name = "btnbatal"
        btnbatal.Size = New Size(83, 49)
        btnbatal.TabIndex = 41
        btnbatal.UseVisualStyleBackColor = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.White
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(21, 244)
        Label5.Name = "Label5"
        Label5.Size = New Size(119, 25)
        Label5.TabIndex = 38
        Label5.Text = "Nama Pemilik"
        ' 
        ' txtnorek
        ' 
        txtnorek.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtnorek.BackColor = Color.White
        txtnorek.Location = New Point(21, 178)
        txtnorek.Name = "txtnorek"
        txtnorek.Padding = New Padding(10, 8, 10, 5)
        txtnorek.PasswordChar = ChrW(0)
        txtnorek.Placeholder = ""
        txtnorek.Size = New Size(381, 50)
        txtnorek.TabIndex = 35
        txtnorek.UseSystemPasswordChar = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.White
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(21, 150)
        Label2.Name = "Label2"
        Label2.Size = New Size(146, 25)
        Label2.TabIndex = 34
        Label2.Text = "Nomor Rekening"
        ' 
        ' txtnama
        ' 
        txtnama.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtnama.BackColor = Color.White
        txtnama.Location = New Point(21, 88)
        txtnama.Name = "txtnama"
        txtnama.Padding = New Padding(10, 8, 10, 5)
        txtnama.PasswordChar = ChrW(0)
        txtnama.Placeholder = ""
        txtnama.Size = New Size(381, 50)
        txtnama.TabIndex = 33
        txtnama.UseSystemPasswordChar = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.White
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(21, 60)
        Label3.Name = "Label3"
        Label3.Size = New Size(102, 25)
        Label3.TabIndex = 32
        Label3.Text = "Nama Bank"
        ' 
        ' lbljudul
        ' 
        lbljudul.AutoSize = True
        lbljudul.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbljudul.Location = New Point(21, 20)
        lbljudul.Name = "lbljudul"
        lbljudul.Size = New Size(166, 32)
        lbljudul.TabIndex = 31
        lbljudul.Text = "Tambah Bank"
        ' 
        ' lblhari
        ' 
        lblhari.AutoSize = True
        lblhari.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblhari.Location = New Point(0, 57)
        lblhari.Name = "lblhari"
        lblhari.Padding = New Padding(25, 0, 0, 5)
        lblhari.Size = New Size(282, 30)
        lblhari.TabIndex = 58
        lblhari.Text = "Kelola bank untuk pembayaran"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Dock = DockStyle.Top
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(20, 10, 0, 0)
        Label1.Size = New Size(262, 48)
        Label1.TabIndex = 57
        Label1.Text = "Pengaturan Bank"
        ' 
        ' dgvbank
        ' 
        dgvbank.AllowUserToAddRows = False
        dgvbank.AllowUserToDeleteRows = False
        dgvbank.AllowUserToResizeColumns = False
        dgvbank.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        dgvbank.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvbank.BackgroundColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        dgvbank.BorderStyle = BorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = Color.White
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvbank.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvbank.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvbank.Columns.AddRange(New DataGridViewColumn() {ID, NamaBank, NomorRekening, NamaPemilik, Logo, Status, Aksi, Aksi2})
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Info
        DataGridViewCellStyle2.SelectionForeColor = Color.Black
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvbank.DefaultCellStyle = DataGridViewCellStyle2
        dgvbank.EnableHeadersVisualStyles = False
        dgvbank.Location = New Point(29, 164)
        dgvbank.MultiSelect = False
        dgvbank.Name = "dgvbank"
        dgvbank.ReadOnly = True
        dgvbank.RowHeadersVisible = False
        dgvbank.RowHeadersWidth = 62
        dgvbank.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvbank.Size = New Size(604, 526)
        dgvbank.TabIndex = 59
        ' 
        ' ID
        ' 
        ID.HeaderText = "ID"
        ID.MinimumWidth = 8
        ID.Name = "ID"
        ID.ReadOnly = True
        ' 
        ' NamaBank
        ' 
        NamaBank.HeaderText = "Nama Bank"
        NamaBank.MinimumWidth = 8
        NamaBank.Name = "NamaBank"
        NamaBank.ReadOnly = True
        NamaBank.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' NomorRekening
        ' 
        NomorRekening.HeaderText = "Nomor Rekening"
        NomorRekening.MinimumWidth = 8
        NomorRekening.Name = "NomorRekening"
        NomorRekening.ReadOnly = True
        NomorRekening.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' NamaPemilik
        ' 
        NamaPemilik.HeaderText = "Nama Pemilik"
        NamaPemilik.MinimumWidth = 8
        NamaPemilik.Name = "NamaPemilik"
        NamaPemilik.ReadOnly = True
        NamaPemilik.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Logo
        ' 
        Logo.HeaderText = "Logo"
        Logo.ImageLayout = DataGridViewImageCellLayout.Zoom
        Logo.MinimumWidth = 8
        Logo.Name = "Logo"
        Logo.ReadOnly = True
        Logo.Resizable = DataGridViewTriState.True
        ' 
        ' Status
        ' 
        Status.HeaderText = "Status"
        Status.MinimumWidth = 8
        Status.Name = "Status"
        Status.ReadOnly = True
        Status.Resizable = DataGridViewTriState.True
        Status.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Aksi
        ' 
        Aksi.HeaderText = "Aksi"
        Aksi.MinimumWidth = 8
        Aksi.Name = "Aksi"
        Aksi.ReadOnly = True
        Aksi.Text = "Edit"
        Aksi.UseColumnTextForButtonValue = True
        ' 
        ' Aksi2
        ' 
        Aksi2.HeaderText = ""
        Aksi2.MinimumWidth = 8
        Aksi2.Name = "Aksi2"
        Aksi2.ReadOnly = True
        Aksi2.Text = "Hapus"
        Aksi2.UseColumnTextForButtonValue = True
        ' 
        ' btntambah
        ' 
        btntambah.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btntambah.BackColor = Color.Transparent
        btntambah.BackgroundImage = My.Resources.Resources.tambah
        btntambah.BackgroundImageLayout = ImageLayout.Stretch
        btntambah.FlatAppearance.BorderSize = 0
        btntambah.FlatStyle = FlatStyle.Flat
        btntambah.Location = New Point(545, 99)
        btntambah.Name = "btntambah"
        btntambah.Size = New Size(88, 50)
        btntambah.TabIndex = 61
        btntambah.UseVisualStyleBackColor = False
        ' 
        ' UC_Bank
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        Controls.Add(txtcari)
        Controls.Add(pnlform)
        Controls.Add(lblhari)
        Controls.Add(Label1)
        Controls.Add(dgvbank)
        Controls.Add(btntambah)
        Name = "UC_Bank"
        Size = New Size(1094, 710)
        pnlform.ResumeLayout(False)
        pnlform.PerformLayout()
        CType(piclogo, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvbank, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtcari As RoundedTextBox
    Friend WithEvents txtpemilik As RoundedTextBox
    Friend WithEvents pnlform As RoundedPanel
    Friend WithEvents btnsimpan As Button
    Friend WithEvents btnbatal As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents txtnorek As RoundedTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtnama As RoundedTextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents lbljudul As Label
    Friend WithEvents lblhari As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvbank As DataGridView
    Friend WithEvents btntambah As Button
    Friend WithEvents cbstatus As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents piclogo As PictureBox
    Friend WithEvents btnpilih As Button
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents NamaBank As DataGridViewTextBoxColumn
    Friend WithEvents NomorRekening As DataGridViewTextBoxColumn
    Friend WithEvents NamaPemilik As DataGridViewTextBoxColumn
    Friend WithEvents Logo As DataGridViewImageColumn
    Friend WithEvents Status As DataGridViewTextBoxColumn
    Friend WithEvents Aksi As DataGridViewButtonColumn
    Friend WithEvents Aksi2 As DataGridViewButtonColumn

End Class
