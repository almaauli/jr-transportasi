<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_Tarif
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
        lbljudul = New Label()
        btntambah = New Button()
        Label2 = New Label()
        txtkotaA = New RoundedTextBox()
        Label1 = New Label()
        dgvtarif = New DataGridView()
        ID = New DataGridViewTextBoxColumn()
        KotaAsal = New DataGridViewTextBoxColumn()
        KotaTujuan = New DataGridViewTextBoxColumn()
        TarifPerKg = New DataGridViewTextBoxColumn()
        Aksi = New DataGridViewButtonColumn()
        Aksi2 = New DataGridViewButtonColumn()
        lblhari = New Label()
        btnsimpan = New Button()
        btnbatal = New Button()
        Label5 = New Label()
        txtkotaT = New RoundedTextBox()
        pnlform = New RoundedPanel()
        txttarif = New RoundedTextBox()
        Label3 = New Label()
        txtcari = New RoundedTextBox()
        CType(dgvtarif, ComponentModel.ISupportInitialize).BeginInit()
        pnlform.SuspendLayout()
        SuspendLayout()
        ' 
        ' lbljudul
        ' 
        lbljudul.AutoSize = True
        lbljudul.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbljudul.Location = New Point(21, 20)
        lbljudul.Name = "lbljudul"
        lbljudul.Size = New Size(299, 32)
        lbljudul.TabIndex = 31
        lbljudul.Text = "Tambah Tarif Pengiriman"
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
        btntambah.TabIndex = 55
        btntambah.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.White
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(21, 168)
        Label2.Name = "Label2"
        Label2.Size = New Size(105, 25)
        Label2.TabIndex = 34
        Label2.Text = "Kota Tujuan"
        ' 
        ' txtkotaA
        ' 
        txtkotaA.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtkotaA.BackColor = Color.White
        txtkotaA.Location = New Point(21, 106)
        txtkotaA.Name = "txtkotaA"
        txtkotaA.Padding = New Padding(10, 8, 10, 5)
        txtkotaA.PasswordChar = ChrW(0)
        txtkotaA.Placeholder = ""
        txtkotaA.Size = New Size(381, 50)
        txtkotaA.TabIndex = 33
        txtkotaA.UseSystemPasswordChar = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Dock = DockStyle.Top
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(20, 10, 0, 0)
        Label1.Size = New Size(254, 48)
        Label1.TabIndex = 51
        Label1.Text = "Tarif Pengiriman"
        ' 
        ' dgvtarif
        ' 
        dgvtarif.AllowUserToAddRows = False
        dgvtarif.AllowUserToDeleteRows = False
        dgvtarif.AllowUserToResizeColumns = False
        dgvtarif.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        dgvtarif.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvtarif.BackgroundColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        dgvtarif.BorderStyle = BorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = Color.White
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvtarif.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvtarif.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvtarif.Columns.AddRange(New DataGridViewColumn() {ID, KotaAsal, KotaTujuan, TarifPerKg, Aksi, Aksi2})
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Info
        DataGridViewCellStyle2.SelectionForeColor = Color.Black
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvtarif.DefaultCellStyle = DataGridViewCellStyle2
        dgvtarif.EnableHeadersVisualStyles = False
        dgvtarif.Location = New Point(29, 164)
        dgvtarif.MultiSelect = False
        dgvtarif.Name = "dgvtarif"
        dgvtarif.ReadOnly = True
        dgvtarif.RowHeadersVisible = False
        dgvtarif.RowHeadersWidth = 62
        dgvtarif.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvtarif.Size = New Size(604, 511)
        dgvtarif.TabIndex = 53
        ' 
        ' ID
        ' 
        ID.HeaderText = "ID"
        ID.MinimumWidth = 8
        ID.Name = "ID"
        ID.ReadOnly = True
        ' 
        ' KotaAsal
        ' 
        KotaAsal.HeaderText = "Kota Asal"
        KotaAsal.MinimumWidth = 8
        KotaAsal.Name = "KotaAsal"
        KotaAsal.ReadOnly = True
        KotaAsal.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' KotaTujuan
        ' 
        KotaTujuan.HeaderText = "Kota Tujuan"
        KotaTujuan.MinimumWidth = 8
        KotaTujuan.Name = "KotaTujuan"
        KotaTujuan.ReadOnly = True
        KotaTujuan.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' TarifPerKg
        ' 
        TarifPerKg.HeaderText = "Tarif per Kg"
        TarifPerKg.MinimumWidth = 8
        TarifPerKg.Name = "TarifPerKg"
        TarifPerKg.ReadOnly = True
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
        lblhari.Size = New Size(120, 30)
        lblhari.TabIndex = 52
        lblhari.Text = "Kelola tarif"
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
        Label5.Location = New Point(21, 262)
        Label5.Name = "Label5"
        Label5.Size = New Size(101, 25)
        Label5.TabIndex = 38
        Label5.Text = "Tarif per Kg"
        ' 
        ' txtkotaT
        ' 
        txtkotaT.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtkotaT.BackColor = Color.White
        txtkotaT.Location = New Point(21, 196)
        txtkotaT.Name = "txtkotaT"
        txtkotaT.Padding = New Padding(10, 8, 10, 5)
        txtkotaT.PasswordChar = ChrW(0)
        txtkotaT.Placeholder = ""
        txtkotaT.Size = New Size(381, 50)
        txtkotaT.TabIndex = 35
        txtkotaT.UseSystemPasswordChar = False
        ' 
        ' pnlform
        ' 
        pnlform.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Right
        pnlform.BackColor = Color.White
        pnlform.Controls.Add(txttarif)
        pnlform.Controls.Add(btnsimpan)
        pnlform.Controls.Add(btnbatal)
        pnlform.Controls.Add(Label5)
        pnlform.Controls.Add(txtkotaT)
        pnlform.Controls.Add(Label2)
        pnlform.Controls.Add(txtkotaA)
        pnlform.Controls.Add(Label3)
        pnlform.Controls.Add(lbljudul)
        pnlform.Location = New Point(649, 99)
        pnlform.Name = "pnlform"
        pnlform.Size = New Size(422, 576)
        pnlform.TabIndex = 56
        pnlform.Visible = False
        ' 
        ' txttarif
        ' 
        txttarif.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txttarif.BackColor = Color.White
        txttarif.Location = New Point(21, 290)
        txttarif.Name = "txttarif"
        txttarif.Padding = New Padding(10, 8, 10, 5)
        txttarif.PasswordChar = ChrW(0)
        txttarif.Placeholder = ""
        txttarif.Size = New Size(381, 50)
        txttarif.TabIndex = 42
        txttarif.UseSystemPasswordChar = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.White
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(21, 78)
        Label3.Name = "Label3"
        Label3.Size = New Size(86, 25)
        Label3.TabIndex = 32
        Label3.Text = "Kota Asal"
        ' 
        ' txtcari
        ' 
        txtcari.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtcari.BackColor = Color.White
        txtcari.Location = New Point(29, 99)
        txtcari.Name = "txtcari"
        txtcari.Padding = New Padding(10, 8, 10, 5)
        txtcari.PasswordChar = ChrW(0)
        txtcari.Placeholder = "Cari dengan ID atau Kota"
        txtcari.Size = New Size(510, 50)
        txtcari.TabIndex = 54
        txtcari.UseSystemPasswordChar = False
        ' 
        ' UC_Tarif
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        Controls.Add(btntambah)
        Controls.Add(Label1)
        Controls.Add(dgvtarif)
        Controls.Add(lblhari)
        Controls.Add(pnlform)
        Controls.Add(txtcari)
        Name = "UC_Tarif"
        Size = New Size(1094, 710)
        CType(dgvtarif, ComponentModel.ISupportInitialize).EndInit()
        pnlform.ResumeLayout(False)
        pnlform.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents lbljudul As Label
    Friend WithEvents btntambah As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents txtkotaA As RoundedTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvtarif As DataGridView
    Friend WithEvents lblhari As Label
    Friend WithEvents btnsimpan As Button
    Friend WithEvents btnbatal As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents txtkotaT As RoundedTextBox
    Friend WithEvents pnlform As RoundedPanel
    Friend WithEvents Label3 As Label
    Friend WithEvents txtcari As RoundedTextBox
    Friend WithEvents txttarif As RoundedTextBox
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents KotaAsal As DataGridViewTextBoxColumn
    Friend WithEvents KotaTujuan As DataGridViewTextBoxColumn
    Friend WithEvents TarifPerKg As DataGridViewTextBoxColumn
    Friend WithEvents Aksi As DataGridViewButtonColumn
    Friend WithEvents Aksi2 As DataGridViewButtonColumn

End Class
