<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_Sopir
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
        btnsimpan = New Button()
        btnbatal = New Button()
        txtalamat = New RoundedTextBox()
        Label5 = New Label()
        txttelp = New RoundedTextBox()
        Label2 = New Label()
        txtname = New RoundedTextBox()
        lbljudul = New Label()
        pnlform = New RoundedPanel()
        Label3 = New Label()
        btntambah = New Button()
        txtcari = New RoundedTextBox()
        Label1 = New Label()
        dgvsopir = New DataGridView()
        ID = New DataGridViewTextBoxColumn()
        NamaSopir = New DataGridViewTextBoxColumn()
        NoTelp = New DataGridViewTextBoxColumn()
        Alamat = New DataGridViewTextBoxColumn()
        Aksi = New DataGridViewButtonColumn()
        Aksi2 = New DataGridViewButtonColumn()
        lblhari = New Label()
        pnlform.SuspendLayout()
        CType(dgvsopir, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnsimpan
        ' 
        btnsimpan.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnsimpan.BackColor = Color.Transparent
        btnsimpan.BackgroundImage = My.Resources.Resources.simpan
        btnsimpan.BackgroundImageLayout = ImageLayout.Stretch
        btnsimpan.FlatAppearance.BorderSize = 0
        btnsimpan.FlatStyle = FlatStyle.Flat
        btnsimpan.Location = New Point(291, 479)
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
        btnbatal.Location = New Point(202, 479)
        btnbatal.Name = "btnbatal"
        btnbatal.Size = New Size(83, 49)
        btnbatal.TabIndex = 41
        btnbatal.UseVisualStyleBackColor = False
        ' 
        ' txtalamat
        ' 
        txtalamat.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtalamat.BackColor = Color.White
        txtalamat.Location = New Point(21, 274)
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
        Label5.Location = New Point(21, 246)
        Label5.Name = "Label5"
        Label5.Size = New Size(68, 25)
        Label5.TabIndex = 38
        Label5.Text = "Alamat"
        ' 
        ' txttelp
        ' 
        txttelp.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txttelp.BackColor = Color.White
        txttelp.Location = New Point(21, 188)
        txttelp.Name = "txttelp"
        txttelp.Padding = New Padding(10, 8, 10, 5)
        txttelp.PasswordChar = ChrW(0)
        txttelp.Placeholder = ""
        txttelp.Size = New Size(373, 50)
        txttelp.TabIndex = 35
        txttelp.UseSystemPasswordChar = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.White
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(21, 160)
        Label2.Name = "Label2"
        Label2.Size = New Size(102, 25)
        Label2.TabIndex = 34
        Label2.Text = "No Telepon"
        ' 
        ' txtname
        ' 
        txtname.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtname.BackColor = Color.White
        txtname.Location = New Point(21, 106)
        txtname.Name = "txtname"
        txtname.Padding = New Padding(10, 8, 10, 5)
        txtname.PasswordChar = ChrW(0)
        txtname.Placeholder = ""
        txtname.Size = New Size(373, 50)
        txtname.TabIndex = 33
        txtname.UseSystemPasswordChar = False
        ' 
        ' lbljudul
        ' 
        lbljudul.AutoSize = True
        lbljudul.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbljudul.Location = New Point(21, 20)
        lbljudul.Name = "lbljudul"
        lbljudul.Size = New Size(170, 32)
        lbljudul.TabIndex = 31
        lbljudul.Text = "Tambah Sopir"
        ' 
        ' pnlform
        ' 
        pnlform.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Right
        pnlform.BackColor = Color.White
        pnlform.Controls.Add(btnsimpan)
        pnlform.Controls.Add(btnbatal)
        pnlform.Controls.Add(txtalamat)
        pnlform.Controls.Add(Label5)
        pnlform.Controls.Add(txttelp)
        pnlform.Controls.Add(Label2)
        pnlform.Controls.Add(txtname)
        pnlform.Controls.Add(Label3)
        pnlform.Controls.Add(lbljudul)
        pnlform.Location = New Point(649, 104)
        pnlform.Name = "pnlform"
        pnlform.Size = New Size(422, 576)
        pnlform.TabIndex = 44
        pnlform.Visible = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.White
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(21, 78)
        Label3.Name = "Label3"
        Label3.Size = New Size(59, 25)
        Label3.TabIndex = 32
        Label3.Text = "Nama"
        ' 
        ' btntambah
        ' 
        btntambah.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btntambah.BackColor = Color.Transparent
        btntambah.BackgroundImage = My.Resources.Resources.tambah
        btntambah.BackgroundImageLayout = ImageLayout.Stretch
        btntambah.FlatAppearance.BorderSize = 0
        btntambah.FlatStyle = FlatStyle.Flat
        btntambah.Location = New Point(546, 104)
        btntambah.Name = "btntambah"
        btntambah.Size = New Size(88, 45)
        btntambah.TabIndex = 43
        btntambah.UseVisualStyleBackColor = False
        ' 
        ' txtcari
        ' 
        txtcari.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtcari.BackColor = Color.White
        txtcari.Location = New Point(30, 104)
        txtcari.Name = "txtcari"
        txtcari.Padding = New Padding(10, 8, 10, 5)
        txtcari.PasswordChar = ChrW(0)
        txtcari.Placeholder = "Cari dengan ID atau Nama"
        txtcari.Size = New Size(510, 50)
        txtcari.TabIndex = 42
        txtcari.UseSystemPasswordChar = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Dock = DockStyle.Top
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(20, 10, 0, 0)
        Label1.Size = New Size(176, 48)
        Label1.TabIndex = 39
        Label1.Text = "Data Sopir"
        ' 
        ' dgvsopir
        ' 
        dgvsopir.AllowUserToAddRows = False
        dgvsopir.AllowUserToDeleteRows = False
        dgvsopir.AllowUserToResizeColumns = False
        dgvsopir.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        dgvsopir.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvsopir.BackgroundColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        dgvsopir.BorderStyle = BorderStyle.None
        dgvsopir.CellBorderStyle = DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = Color.White
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvsopir.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvsopir.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvsopir.Columns.AddRange(New DataGridViewColumn() {ID, NamaSopir, NoTelp, Alamat, Aksi, Aksi2})
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Info
        DataGridViewCellStyle2.SelectionForeColor = Color.Black
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvsopir.DefaultCellStyle = DataGridViewCellStyle2
        dgvsopir.EnableHeadersVisualStyles = False
        dgvsopir.Location = New Point(30, 169)
        dgvsopir.MultiSelect = False
        dgvsopir.Name = "dgvsopir"
        dgvsopir.ReadOnly = True
        dgvsopir.RowHeadersVisible = False
        dgvsopir.RowHeadersWidth = 62
        dgvsopir.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvsopir.Size = New Size(604, 511)
        dgvsopir.TabIndex = 41
        ' 
        ' ID
        ' 
        ID.HeaderText = "ID"
        ID.MinimumWidth = 8
        ID.Name = "ID"
        ID.ReadOnly = True
        ' 
        ' NamaSopir
        ' 
        NamaSopir.HeaderText = "Nama"
        NamaSopir.MinimumWidth = 8
        NamaSopir.Name = "NamaSopir"
        NamaSopir.ReadOnly = True
        ' 
        ' NoTelp
        ' 
        NoTelp.HeaderText = "No Telp"
        NoTelp.MinimumWidth = 8
        NoTelp.Name = "NoTelp"
        NoTelp.ReadOnly = True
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
        ' lblhari
        ' 
        lblhari.AutoSize = True
        lblhari.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblhari.Location = New Point(0, 52)
        lblhari.Name = "lblhari"
        lblhari.Padding = New Padding(25, 0, 0, 5)
        lblhari.Size = New Size(169, 30)
        lblhari.TabIndex = 40
        lblhari.Text = "Kelola data sopir"
        ' 
        ' UC_Sopir
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        Controls.Add(pnlform)
        Controls.Add(btntambah)
        Controls.Add(txtcari)
        Controls.Add(Label1)
        Controls.Add(dgvsopir)
        Controls.Add(lblhari)
        Name = "UC_Sopir"
        Size = New Size(1094, 710)
        pnlform.ResumeLayout(False)
        pnlform.PerformLayout()
        CType(dgvsopir, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnsimpan As Button
    Friend WithEvents btnbatal As Button
    Friend WithEvents txtalamat As RoundedTextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txttelp As RoundedTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtname As RoundedTextBox
    Friend WithEvents lbljudul As Label
    Friend WithEvents pnlform As RoundedPanel
    Friend WithEvents Label3 As Label
    Friend WithEvents btntambah As Button
    Friend WithEvents txtcari As RoundedTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvsopir As DataGridView
    Friend WithEvents lblhari As Label
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents NamaSopir As DataGridViewTextBoxColumn
    Friend WithEvents NoTelp As DataGridViewTextBoxColumn
    Friend WithEvents Alamat As DataGridViewTextBoxColumn
    Friend WithEvents Aksi As DataGridViewButtonColumn
    Friend WithEvents Aksi2 As DataGridViewButtonColumn

End Class
