<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_PelangganA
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
        pnlform = New RoundedPanel()
        btnsimpan = New Button()
        btnbatal = New Button()
        txtalamat = New RoundedTextBox()
        Label5 = New Label()
        txtnotelp = New RoundedTextBox()
        Label4 = New Label()
        txtuname = New RoundedTextBox()
        Label2 = New Label()
        txtname = New RoundedTextBox()
        Label3 = New Label()
        lbljudul = New Label()
        btncari = New Button()
        txtcari = New RoundedTextBox()
        lblhari = New Label()
        Label1 = New Label()
        dgvpelanggan = New DataGridView()
        ID = New DataGridViewTextBoxColumn()
        Nama = New DataGridViewTextBoxColumn()
        Username = New DataGridViewTextBoxColumn()
        NoTelp = New DataGridViewTextBoxColumn()
        Alamat = New DataGridViewTextBoxColumn()
        FotoProfil = New DataGridViewImageColumn()
        Aksi = New DataGridViewButtonColumn()
        Aksi2 = New DataGridViewButtonColumn()
        pnlform.SuspendLayout()
        CType(dgvpelanggan, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlform
        ' 
        pnlform.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Right
        pnlform.BackColor = Color.White
        pnlform.Controls.Add(btnsimpan)
        pnlform.Controls.Add(btnbatal)
        pnlform.Controls.Add(txtalamat)
        pnlform.Controls.Add(Label5)
        pnlform.Controls.Add(txtnotelp)
        pnlform.Controls.Add(Label4)
        pnlform.Controls.Add(txtuname)
        pnlform.Controls.Add(Label2)
        pnlform.Controls.Add(txtname)
        pnlform.Controls.Add(Label3)
        pnlform.Controls.Add(lbljudul)
        pnlform.Location = New Point(664, 92)
        pnlform.Name = "pnlform"
        pnlform.Padding = New Padding(0, 30, 0, 0)
        pnlform.Size = New Size(410, 574)
        pnlform.TabIndex = 38
        pnlform.Visible = False
        ' 
        ' btnsimpan
        ' 
        btnsimpan.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnsimpan.BackColor = Color.Transparent
        btnsimpan.BackgroundImage = My.Resources.Resources.simpan
        btnsimpan.BackgroundImageLayout = ImageLayout.Stretch
        btnsimpan.FlatAppearance.BorderSize = 0
        btnsimpan.FlatStyle = FlatStyle.Flat
        btnsimpan.Location = New Point(291, 503)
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
        btnbatal.Location = New Point(202, 503)
        btnbatal.Name = "btnbatal"
        btnbatal.Size = New Size(83, 49)
        btnbatal.TabIndex = 41
        btnbatal.UseVisualStyleBackColor = False
        ' 
        ' txtalamat
        ' 
        txtalamat.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtalamat.BackColor = Color.White
        txtalamat.Location = New Point(21, 381)
        txtalamat.Name = "txtalamat"
        txtalamat.Padding = New Padding(10, 8, 10, 5)
        txtalamat.PasswordChar = ChrW(0)
        txtalamat.Placeholder = ""
        txtalamat.Size = New Size(373, 50)
        txtalamat.TabIndex = 39
        txtalamat.UseSystemPasswordChar = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.White
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(21, 353)
        Label5.Name = "Label5"
        Label5.Size = New Size(68, 25)
        Label5.TabIndex = 38
        Label5.Text = "Alamat"
        ' 
        ' txtnotelp
        ' 
        txtnotelp.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtnotelp.BackColor = Color.White
        txtnotelp.Location = New Point(21, 299)
        txtnotelp.Name = "txtnotelp"
        txtnotelp.Padding = New Padding(10, 8, 10, 5)
        txtnotelp.PasswordChar = ChrW(0)
        txtnotelp.Placeholder = ""
        txtnotelp.Size = New Size(373, 50)
        txtnotelp.TabIndex = 37
        txtnotelp.UseSystemPasswordChar = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.White
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(21, 271)
        Label4.Name = "Label4"
        Label4.Size = New Size(102, 25)
        Label4.TabIndex = 36
        Label4.Text = "No Telepon"
        ' 
        ' txtuname
        ' 
        txtuname.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtuname.BackColor = Color.White
        txtuname.Location = New Point(21, 218)
        txtuname.Name = "txtuname"
        txtuname.Padding = New Padding(10, 8, 10, 5)
        txtuname.PasswordChar = ChrW(0)
        txtuname.Placeholder = ""
        txtuname.Size = New Size(373, 50)
        txtuname.TabIndex = 35
        txtuname.UseSystemPasswordChar = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.White
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(21, 190)
        Label2.Name = "Label2"
        Label2.Size = New Size(91, 25)
        Label2.TabIndex = 34
        Label2.Text = "Username"
        ' 
        ' txtname
        ' 
        txtname.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtname.BackColor = Color.White
        txtname.Location = New Point(21, 136)
        txtname.Name = "txtname"
        txtname.Padding = New Padding(10, 8, 10, 5)
        txtname.PasswordChar = ChrW(0)
        txtname.Placeholder = ""
        txtname.Size = New Size(373, 50)
        txtname.TabIndex = 33
        txtname.UseSystemPasswordChar = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.White
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(21, 108)
        Label3.Name = "Label3"
        Label3.Size = New Size(59, 25)
        Label3.TabIndex = 32
        Label3.Text = "Nama"
        ' 
        ' lbljudul
        ' 
        lbljudul.AutoSize = True
        lbljudul.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbljudul.Location = New Point(21, 50)
        lbljudul.Name = "lbljudul"
        lbljudul.Size = New Size(185, 32)
        lbljudul.TabIndex = 31
        lbljudul.Text = "Edit Pelanggan"
        ' 
        ' btncari
        ' 
        btncari.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btncari.BackColor = Color.Transparent
        btncari.BackgroundImage = My.Resources.Resources.cari
        btncari.BackgroundImageLayout = ImageLayout.Stretch
        btncari.FlatAppearance.BorderSize = 0
        btncari.FlatStyle = FlatStyle.Flat
        btncari.Location = New Point(570, 92)
        btncari.Name = "btncari"
        btncari.Size = New Size(88, 45)
        btncari.TabIndex = 47
        btncari.UseVisualStyleBackColor = False
        ' 
        ' txtcari
        ' 
        txtcari.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtcari.BackColor = Color.White
        txtcari.Location = New Point(29, 92)
        txtcari.Name = "txtcari"
        txtcari.Padding = New Padding(10, 8, 10, 5)
        txtcari.PasswordChar = ChrW(0)
        txtcari.Placeholder = "Cari dengan ID atau Nama"
        txtcari.Size = New Size(535, 50)
        txtcari.TabIndex = 46
        txtcari.UseSystemPasswordChar = False
        ' 
        ' lblhari
        ' 
        lblhari.AutoSize = True
        lblhari.Dock = DockStyle.Top
        lblhari.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblhari.Location = New Point(0, 48)
        lblhari.Name = "lblhari"
        lblhari.Padding = New Padding(25, 0, 0, 5)
        lblhari.Size = New Size(213, 30)
        lblhari.TabIndex = 44
        lblhari.Text = "Kelola data pelanggan"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Dock = DockStyle.Top
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(20, 10, 0, 0)
        Label1.Size = New Size(244, 48)
        Label1.TabIndex = 43
        Label1.Text = "Data Pelanggan"
        ' 
        ' dgvpelanggan
        ' 
        dgvpelanggan.AllowUserToAddRows = False
        dgvpelanggan.AllowUserToDeleteRows = False
        dgvpelanggan.AllowUserToResizeColumns = False
        dgvpelanggan.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        dgvpelanggan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvpelanggan.BackgroundColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        dgvpelanggan.BorderStyle = BorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = Color.White
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvpelanggan.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvpelanggan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvpelanggan.Columns.AddRange(New DataGridViewColumn() {ID, Nama, Username, NoTelp, Alamat, FotoProfil, Aksi, Aksi2})
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Info
        DataGridViewCellStyle2.SelectionForeColor = Color.Black
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvpelanggan.DefaultCellStyle = DataGridViewCellStyle2
        dgvpelanggan.EnableHeadersVisualStyles = False
        dgvpelanggan.Location = New Point(29, 157)
        dgvpelanggan.MultiSelect = False
        dgvpelanggan.Name = "dgvpelanggan"
        dgvpelanggan.ReadOnly = True
        dgvpelanggan.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        dgvpelanggan.RowHeadersVisible = False
        dgvpelanggan.RowHeadersWidth = 62
        dgvpelanggan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvpelanggan.Size = New Size(629, 509)
        dgvpelanggan.TabIndex = 45
        ' 
        ' ID
        ' 
        ID.HeaderText = "ID"
        ID.MinimumWidth = 8
        ID.Name = "ID"
        ID.ReadOnly = True
        ' 
        ' Nama
        ' 
        Nama.HeaderText = "Nama"
        Nama.MinimumWidth = 8
        Nama.Name = "Nama"
        Nama.ReadOnly = True
        Nama.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Username
        ' 
        Username.HeaderText = "Username"
        Username.MinimumWidth = 8
        Username.Name = "Username"
        Username.ReadOnly = True
        Username.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' NoTelp
        ' 
        NoTelp.HeaderText = "No Telp"
        NoTelp.MinimumWidth = 8
        NoTelp.Name = "NoTelp"
        NoTelp.ReadOnly = True
        NoTelp.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Alamat
        ' 
        Alamat.HeaderText = "Alamat"
        Alamat.MinimumWidth = 8
        Alamat.Name = "Alamat"
        Alamat.ReadOnly = True
        Alamat.Resizable = DataGridViewTriState.True
        Alamat.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' FotoProfil
        ' 
        FotoProfil.HeaderText = "Foto Profil"
        FotoProfil.ImageLayout = DataGridViewImageCellLayout.Zoom
        FotoProfil.MinimumWidth = 8
        FotoProfil.Name = "FotoProfil"
        FotoProfil.ReadOnly = True
        FotoProfil.Resizable = DataGridViewTriState.True
        ' 
        ' Aksi
        ' 
        Aksi.FlatStyle = FlatStyle.Flat
        Aksi.HeaderText = "Aksi"
        Aksi.MinimumWidth = 8
        Aksi.Name = "Aksi"
        Aksi.ReadOnly = True
        Aksi.Text = "Edit"
        Aksi.UseColumnTextForButtonValue = True
        ' 
        ' Aksi2
        ' 
        Aksi2.FlatStyle = FlatStyle.Flat
        Aksi2.HeaderText = ""
        Aksi2.MinimumWidth = 8
        Aksi2.Name = "Aksi2"
        Aksi2.ReadOnly = True
        Aksi2.Text = "Hapus"
        Aksi2.UseColumnTextForButtonValue = True
        ' 
        ' UC_PelangganA
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        Controls.Add(btncari)
        Controls.Add(txtcari)
        Controls.Add(lblhari)
        Controls.Add(Label1)
        Controls.Add(dgvpelanggan)
        Controls.Add(pnlform)
        Name = "UC_PelangganA"
        Size = New Size(1094, 710)
        pnlform.ResumeLayout(False)
        pnlform.PerformLayout()
        CType(dgvpelanggan, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label9 As Label
    Friend WithEvents pnlform As RoundedPanel
    Friend WithEvents lbljudul As Label
    Friend WithEvents txtuname As RoundedTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtname As RoundedTextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtalamat As RoundedTextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtnotelp As RoundedTextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btnsimpan As Button
    Friend WithEvents btnbatal As Button
    Friend WithEvents btncari As Button
    Friend WithEvents txtcari As RoundedTextBox
    Friend WithEvents lblhari As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvpelanggan As DataGridView
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents Nama As DataGridViewTextBoxColumn
    Friend WithEvents Username As DataGridViewTextBoxColumn
    Friend WithEvents NoTelp As DataGridViewTextBoxColumn
    Friend WithEvents Alamat As DataGridViewTextBoxColumn
    Friend WithEvents FotoProfil As DataGridViewImageColumn
    Friend WithEvents Aksi As DataGridViewButtonColumn
    Friend WithEvents Aksi2 As DataGridViewButtonColumn

End Class
