<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_Laporan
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
        lbl = New Label()
        Label1 = New Label()
        dgvtindakan = New DataGridView()
        Rute = New DataGridViewTextBoxColumn()
        JumlahReservasi = New DataGridViewTextBoxColumn()
        TotalBerat = New DataGridViewTextBoxColumn()
        TotalPendapatan = New DataGridViewTextBoxColumn()
        Label10 = New Label()
        Label11 = New Label()
        btntampil = New Button()
        btncetak = New Button()
        dtdari = New DateTimePicker()
        dtsampai = New DateTimePicker()
        CType(dgvtindakan, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lbl
        ' 
        lbl.AutoSize = True
        lbl.Dock = DockStyle.Top
        lbl.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lbl.Location = New Point(0, 48)
        lbl.Name = "lbl"
        lbl.Padding = New Padding(35, 0, 0, 5)
        lbl.Size = New Size(393, 30)
        lbl.TabIndex = 31
        lbl.Text = "Rekapitulasi pengiriman barang per periode"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Dock = DockStyle.Top
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(30, 10, 0, 0)
        Label1.Size = New Size(153, 48)
        Label1.TabIndex = 30
        Label1.Text = "Laporan"
        ' 
        ' dgvtindakan
        ' 
        dgvtindakan.AllowUserToAddRows = False
        dgvtindakan.AllowUserToDeleteRows = False
        dgvtindakan.AllowUserToResizeColumns = False
        dgvtindakan.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvtindakan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvtindakan.BackgroundColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        dgvtindakan.BorderStyle = BorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = Color.White
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvtindakan.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvtindakan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvtindakan.Columns.AddRange(New DataGridViewColumn() {Rute, JumlahReservasi, TotalBerat, TotalPendapatan})
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Info
        DataGridViewCellStyle2.SelectionForeColor = Color.Black
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvtindakan.DefaultCellStyle = DataGridViewCellStyle2
        dgvtindakan.EnableHeadersVisualStyles = False
        dgvtindakan.Location = New Point(48, 190)
        dgvtindakan.MultiSelect = False
        dgvtindakan.Name = "dgvtindakan"
        dgvtindakan.ReadOnly = True
        dgvtindakan.RowHeadersVisible = False
        dgvtindakan.RowHeadersWidth = 62
        dgvtindakan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvtindakan.Size = New Size(1022, 481)
        dgvtindakan.TabIndex = 33
        ' 
        ' Rute
        ' 
        Rute.HeaderText = "Rute"
        Rute.MinimumWidth = 8
        Rute.Name = "Rute"
        Rute.ReadOnly = True
        Rute.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' JumlahReservasi
        ' 
        JumlahReservasi.HeaderText = "Jumlah Reservasi"
        JumlahReservasi.MinimumWidth = 8
        JumlahReservasi.Name = "JumlahReservasi"
        JumlahReservasi.ReadOnly = True
        JumlahReservasi.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' TotalBerat
        ' 
        TotalBerat.HeaderText = "Total Berat"
        TotalBerat.MinimumWidth = 8
        TotalBerat.Name = "TotalBerat"
        TotalBerat.ReadOnly = True
        TotalBerat.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' TotalPendapatan
        ' 
        TotalPendapatan.HeaderText = "Total Pendapatan"
        TotalPendapatan.MinimumWidth = 8
        TotalPendapatan.Name = "TotalPendapatan"
        TotalPendapatan.ReadOnly = True
        TotalPendapatan.Resizable = DataGridViewTriState.True
        TotalPendapatan.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.Transparent
        Label10.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(352, 93)
        Label10.Name = "Label10"
        Label10.Size = New Size(137, 25)
        Label10.TabIndex = 92
        Label10.Text = "Sampai Tanggal"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.BackColor = Color.Transparent
        Label11.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.Black
        Label11.Location = New Point(48, 93)
        Label11.Name = "Label11"
        Label11.Size = New Size(110, 25)
        Label11.TabIndex = 91
        Label11.Text = "Dari Tanggal"
        ' 
        ' btntampil
        ' 
        btntampil.BackColor = Color.Transparent
        btntampil.BackgroundImage = My.Resources.Resources.tampil
        btntampil.BackgroundImageLayout = ImageLayout.Stretch
        btntampil.FlatAppearance.BorderSize = 0
        btntampil.FlatStyle = FlatStyle.Flat
        btntampil.Location = New Point(660, 125)
        btntampil.Name = "btntampil"
        btntampil.Size = New Size(131, 45)
        btntampil.TabIndex = 95
        btntampil.UseVisualStyleBackColor = False
        ' 
        ' btncetak
        ' 
        btncetak.BackColor = Color.Transparent
        btncetak.BackgroundImage = My.Resources.Resources.cetak
        btncetak.BackgroundImageLayout = ImageLayout.Stretch
        btncetak.FlatAppearance.BorderSize = 0
        btncetak.FlatStyle = FlatStyle.Flat
        btncetak.Location = New Point(797, 125)
        btncetak.Name = "btncetak"
        btncetak.Size = New Size(83, 45)
        btncetak.TabIndex = 96
        btncetak.UseVisualStyleBackColor = False
        ' 
        ' dtdari
        ' 
        dtdari.Location = New Point(48, 133)
        dtdari.Name = "dtdari"
        dtdari.Size = New Size(291, 31)
        dtdari.TabIndex = 97
        ' 
        ' dtsampai
        ' 
        dtsampai.Location = New Point(352, 133)
        dtsampai.Name = "dtsampai"
        dtsampai.Size = New Size(291, 31)
        dtsampai.TabIndex = 98
        ' 
        ' UC_Laporan
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        Controls.Add(dtsampai)
        Controls.Add(dtdari)
        Controls.Add(btntampil)
        Controls.Add(btncetak)
        Controls.Add(Label10)
        Controls.Add(Label11)
        Controls.Add(lbl)
        Controls.Add(Label1)
        Controls.Add(dgvtindakan)
        Name = "UC_Laporan"
        Size = New Size(1094, 710)
        CType(dgvtindakan, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents lbljumarmada As Label
    Friend WithEvents panelselesai As RoundedPanel
    Friend WithEvents lbljumpengiriman As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents paneljalan As RoundedPanel
    Friend WithEvents lbljumperiksa As Label
    Friend WithEvents lbl As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvtindakan As DataGridView
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents btntampil As Button
    Friend WithEvents btncetak As Button
    Friend WithEvents dtdari As DateTimePicker
    Friend WithEvents dtsampai As DateTimePicker
    Friend WithEvents Rute As DataGridViewTextBoxColumn
    Friend WithEvents JumlahReservasi As DataGridViewTextBoxColumn
    Friend WithEvents TotalBerat As DataGridViewTextBoxColumn
    Friend WithEvents TotalPendapatan As DataGridViewTextBoxColumn

End Class
