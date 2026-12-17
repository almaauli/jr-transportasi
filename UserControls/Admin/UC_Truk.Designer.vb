<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_Truk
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
        btntambah = New Button()
        pnlform = New RoundedPanel()
        cbstatus = New ComboBox()
        btnsimpan = New Button()
        btnbatal = New Button()
        Label5 = New Label()
        txtkapasitas = New RoundedTextBox()
        Label2 = New Label()
        txtplat = New RoundedTextBox()
        Label3 = New Label()
        lbljudul = New Label()
        txtcari = New RoundedTextBox()
        Label1 = New Label()
        dgvtruk = New DataGridView()
        ID = New DataGridViewTextBoxColumn()
        NoPlat = New DataGridViewTextBoxColumn()
        Kapasitas = New DataGridViewTextBoxColumn()
        Status = New DataGridViewTextBoxColumn()
        Aksi = New DataGridViewButtonColumn()
        Aksi2 = New DataGridViewButtonColumn()
        lblhari = New Label()
        pnlform.SuspendLayout()
        CType(dgvtruk, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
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
        btntambah.TabIndex = 49
        btntambah.UseVisualStyleBackColor = False
        ' 
        ' pnlform
        ' 
        pnlform.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Right
        pnlform.BackColor = Color.White
        pnlform.Controls.Add(cbstatus)
        pnlform.Controls.Add(btnsimpan)
        pnlform.Controls.Add(btnbatal)
        pnlform.Controls.Add(Label5)
        pnlform.Controls.Add(txtkapasitas)
        pnlform.Controls.Add(Label2)
        pnlform.Controls.Add(txtplat)
        pnlform.Controls.Add(Label3)
        pnlform.Controls.Add(lbljudul)
        pnlform.Location = New Point(649, 99)
        pnlform.Name = "pnlform"
        pnlform.Size = New Size(422, 576)
        pnlform.TabIndex = 50
        pnlform.Visible = False
        ' 
        ' cbstatus
        ' 
        cbstatus.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        cbstatus.FormattingEnabled = True
        cbstatus.Location = New Point(21, 274)
        cbstatus.Name = "cbstatus"
        cbstatus.Size = New Size(381, 33)
        cbstatus.TabIndex = 42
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
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.White
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(21, 246)
        Label5.Name = "Label5"
        Label5.Size = New Size(60, 25)
        Label5.TabIndex = 38
        Label5.Text = "Status"
        ' 
        ' txtkapasitas
        ' 
        txtkapasitas.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtkapasitas.BackColor = Color.White
        txtkapasitas.Location = New Point(21, 188)
        txtkapasitas.Name = "txtkapasitas"
        txtkapasitas.Padding = New Padding(10, 8, 10, 5)
        txtkapasitas.PasswordChar = ChrW(0)
        txtkapasitas.Placeholder = ""
        txtkapasitas.Size = New Size(381, 50)
        txtkapasitas.TabIndex = 35
        txtkapasitas.UseSystemPasswordChar = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.White
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(21, 160)
        Label2.Name = "Label2"
        Label2.Size = New Size(86, 25)
        Label2.TabIndex = 34
        Label2.Text = "Kapasitas"
        ' 
        ' txtplat
        ' 
        txtplat.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtplat.BackColor = Color.White
        txtplat.Location = New Point(21, 106)
        txtplat.Name = "txtplat"
        txtplat.Padding = New Padding(10, 8, 10, 5)
        txtplat.PasswordChar = ChrW(0)
        txtplat.Placeholder = ""
        txtplat.Size = New Size(381, 50)
        txtplat.TabIndex = 33
        txtplat.UseSystemPasswordChar = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.White
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(21, 78)
        Label3.Name = "Label3"
        Label3.Size = New Size(70, 25)
        Label3.TabIndex = 32
        Label3.Text = "No Plat"
        ' 
        ' lbljudul
        ' 
        lbljudul.AutoSize = True
        lbljudul.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbljudul.Location = New Point(21, 20)
        lbljudul.Name = "lbljudul"
        lbljudul.Size = New Size(160, 32)
        lbljudul.TabIndex = 31
        lbljudul.Text = "Tambah Truk"
        ' 
        ' txtcari
        ' 
        txtcari.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtcari.BackColor = Color.White
        txtcari.Location = New Point(29, 99)
        txtcari.Name = "txtcari"
        txtcari.Padding = New Padding(10, 8, 10, 5)
        txtcari.PasswordChar = ChrW(0)
        txtcari.Placeholder = "Cari dengan ID atau No plat"
        txtcari.Size = New Size(510, 50)
        txtcari.TabIndex = 48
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
        Label1.Size = New Size(165, 48)
        Label1.TabIndex = 45
        Label1.Text = "Data Truk"
        ' 
        ' dgvtruk
        ' 
        dgvtruk.AllowUserToAddRows = False
        dgvtruk.AllowUserToDeleteRows = False
        dgvtruk.AllowUserToResizeColumns = False
        dgvtruk.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        dgvtruk.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvtruk.BackgroundColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        dgvtruk.BorderStyle = BorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = Color.White
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvtruk.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvtruk.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvtruk.Columns.AddRange(New DataGridViewColumn() {ID, NoPlat, Kapasitas, Status, Aksi, Aksi2})
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Info
        DataGridViewCellStyle2.SelectionForeColor = Color.Black
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvtruk.DefaultCellStyle = DataGridViewCellStyle2
        dgvtruk.EnableHeadersVisualStyles = False
        dgvtruk.Location = New Point(29, 164)
        dgvtruk.MultiSelect = False
        dgvtruk.Name = "dgvtruk"
        dgvtruk.ReadOnly = True
        dgvtruk.RowHeadersVisible = False
        dgvtruk.RowHeadersWidth = 62
        dgvtruk.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvtruk.Size = New Size(604, 511)
        dgvtruk.TabIndex = 47
        ' 
        ' ID
        ' 
        ID.HeaderText = "ID"
        ID.MinimumWidth = 8
        ID.Name = "ID"
        ID.ReadOnly = True
        ' 
        ' NoPlat
        ' 
        NoPlat.HeaderText = "No Plat"
        NoPlat.MinimumWidth = 8
        NoPlat.Name = "NoPlat"
        NoPlat.ReadOnly = True
        NoPlat.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Kapasitas
        ' 
        Kapasitas.HeaderText = "Kapasitas"
        Kapasitas.MinimumWidth = 8
        Kapasitas.Name = "Kapasitas"
        Kapasitas.ReadOnly = True
        Kapasitas.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Status
        ' 
        Status.HeaderText = "Status Truk"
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
        ' lblhari
        ' 
        lblhari.AutoSize = True
        lblhari.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblhari.Location = New Point(0, 57)
        lblhari.Name = "lblhari"
        lblhari.Padding = New Padding(25, 0, 0, 5)
        lblhari.Size = New Size(160, 30)
        lblhari.TabIndex = 46
        lblhari.Text = "Kelola data truk"
        ' 
        ' UC_Truk
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        Controls.Add(btntambah)
        Controls.Add(pnlform)
        Controls.Add(txtcari)
        Controls.Add(Label1)
        Controls.Add(dgvtruk)
        Controls.Add(lblhari)
        Name = "UC_Truk"
        Size = New Size(1094, 710)
        pnlform.ResumeLayout(False)
        pnlform.PerformLayout()
        CType(dgvtruk, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btntambah As Button
    Friend WithEvents pnlform As RoundedPanel
    Friend WithEvents btnsimpan As Button
    Friend WithEvents btnbatal As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents txtkapasitas As RoundedTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtplat As RoundedTextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents lbljudul As Label
    Friend WithEvents txtcari As RoundedTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvtruk As DataGridView
    Friend WithEvents lblhari As Label
    Friend WithEvents cbstatus As ComboBox
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents NoPlat As DataGridViewTextBoxColumn
    Friend WithEvents Kapasitas As DataGridViewTextBoxColumn
    Friend WithEvents Status As DataGridViewTextBoxColumn
    Friend WithEvents Aksi As DataGridViewButtonColumn
    Friend WithEvents Aksi2 As DataGridViewButtonColumn

End Class
