<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_DashboardA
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
        dgvtindakan = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        Column6 = New DataGridViewTextBoxColumn()
        lblhari = New Label()
        Label1 = New Label()
        paneljalan = New RoundedPanel()
        lbljumperiksa = New Label()
        Label2 = New Label()
        panelreserv = New RoundedPanel()
        lbljumverif = New Label()
        Label5 = New Label()
        panelselesai = New RoundedPanel()
        lbljumpengiriman = New Label()
        Label7 = New Label()
        TableLayoutPanel1 = New TableLayoutPanel()
        RoundedPanel1 = New RoundedPanel()
        lbljumarmada = New Label()
        lbl = New Label()
        Label6 = New Label()
        Label8 = New Label()
        RoundedPanel2 = New RoundedPanel()
        lbltotal = New Label()
        lbluname = New Label()
        Label9 = New Label()
        CType(dgvtindakan, ComponentModel.ISupportInitialize).BeginInit()
        paneljalan.SuspendLayout()
        panelreserv.SuspendLayout()
        panelselesai.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        RoundedPanel1.SuspendLayout()
        RoundedPanel2.SuspendLayout()
        SuspendLayout()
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
        dgvtindakan.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4, Column5, Column6})
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Info
        DataGridViewCellStyle2.SelectionForeColor = Color.Black
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvtindakan.DefaultCellStyle = DataGridViewCellStyle2
        dgvtindakan.EnableHeadersVisualStyles = False
        dgvtindakan.Location = New Point(24, 557)
        dgvtindakan.MultiSelect = False
        dgvtindakan.Name = "dgvtindakan"
        dgvtindakan.ReadOnly = True
        dgvtindakan.RowHeadersVisible = False
        dgvtindakan.RowHeadersWidth = 62
        dgvtindakan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvtindakan.Size = New Size(1022, 125)
        dgvtindakan.TabIndex = 27
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "ID"
        Column1.MinimumWidth = 8
        Column1.Name = "Column1"
        Column1.ReadOnly = True
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "Pelanggan"
        Column2.MinimumWidth = 8
        Column2.Name = "Column2"
        Column2.ReadOnly = True
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "Rute"
        Column3.MinimumWidth = 8
        Column3.Name = "Column3"
        Column3.ReadOnly = True
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "Berat"
        Column4.MinimumWidth = 8
        Column4.Name = "Column4"
        Column4.ReadOnly = True
        Column4.Resizable = DataGridViewTriState.True
        Column4.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "Total"
        Column5.MinimumWidth = 8
        Column5.Name = "Column5"
        Column5.ReadOnly = True
        ' 
        ' Column6
        ' 
        Column6.HeaderText = "Status"
        Column6.MinimumWidth = 8
        Column6.Name = "Column6"
        Column6.ReadOnly = True
        ' 
        ' lblhari
        ' 
        lblhari.AutoSize = True
        lblhari.Dock = DockStyle.Top
        lblhari.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblhari.Location = New Point(0, 48)
        lblhari.Name = "lblhari"
        lblhari.Padding = New Padding(25, 0, 0, 5)
        lblhari.Size = New Size(234, 30)
        lblhari.TabIndex = 23
        lblhari.Text = "hari, tanggal bulan tahun"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Dock = DockStyle.Top
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(20, 10, 0, 0)
        Label1.Size = New Size(134, 48)
        Label1.TabIndex = 22
        Label1.Text = "Hari Ini"
        ' 
        ' paneljalan
        ' 
        paneljalan.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        paneljalan.Controls.Add(lbljumperiksa)
        paneljalan.Controls.Add(Label2)
        paneljalan.Dock = DockStyle.Fill
        paneljalan.Location = New Point(0, 12)
        paneljalan.Margin = New Padding(0, 12, 8, 20)
        paneljalan.Name = "paneljalan"
        paneljalan.Size = New Size(247, 174)
        paneljalan.TabIndex = 16
        ' 
        ' lbljumperiksa
        ' 
        lbljumperiksa.AutoSize = True
        lbljumperiksa.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbljumperiksa.ForeColor = Color.White
        lbljumperiksa.Location = New Point(26, 31)
        lbljumperiksa.Name = "lbljumperiksa"
        lbljumperiksa.Size = New Size(46, 54)
        lbljumperiksa.TabIndex = 21
        lbljumperiksa.Text = "0"
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.White
        Label2.Location = New Point(26, 85)
        Label2.Name = "Label2"
        Label2.Size = New Size(173, 63)
        Label2.TabIndex = 20
        Label2.Text = "Reservasi perlu diperiksa"
        ' 
        ' panelreserv
        ' 
        panelreserv.BackColor = Color.FromArgb(CByte(244), CByte(196), CByte(48))
        panelreserv.Controls.Add(lbljumverif)
        panelreserv.Controls.Add(Label5)
        panelreserv.Dock = DockStyle.Fill
        panelreserv.Location = New Point(263, 12)
        panelreserv.Margin = New Padding(8, 12, 8, 20)
        panelreserv.Name = "panelreserv"
        panelreserv.Size = New Size(239, 174)
        panelreserv.TabIndex = 17
        ' 
        ' lbljumverif
        ' 
        lbljumverif.AutoSize = True
        lbljumverif.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbljumverif.ForeColor = Color.White
        lbljumverif.Location = New Point(25, 31)
        lbljumverif.Name = "lbljumverif"
        lbljumverif.Size = New Size(46, 54)
        lbljumverif.TabIndex = 23
        lbljumverif.Text = "0"
        ' 
        ' Label5
        ' 
        Label5.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.White
        Label5.Location = New Point(25, 85)
        Label5.Name = "Label5"
        Label5.Size = New Size(211, 63)
        Label5.TabIndex = 22
        Label5.Text = "Pembayaran perlu verifikasi"
        ' 
        ' panelselesai
        ' 
        panelselesai.BackColor = Color.FromArgb(CByte(255), CByte(178), CByte(95))
        panelselesai.Controls.Add(lbljumpengiriman)
        panelselesai.Controls.Add(Label7)
        panelselesai.Dock = DockStyle.Fill
        panelselesai.Location = New Point(518, 12)
        panelselesai.Margin = New Padding(8, 12, 8, 20)
        panelselesai.Name = "panelselesai"
        panelselesai.Size = New Size(239, 174)
        panelselesai.TabIndex = 17
        ' 
        ' lbljumpengiriman
        ' 
        lbljumpengiriman.AutoSize = True
        lbljumpengiriman.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbljumpengiriman.ForeColor = Color.White
        lbljumpengiriman.Location = New Point(33, 31)
        lbljumpengiriman.Name = "lbljumpengiriman"
        lbljumpengiriman.Size = New Size(46, 54)
        lbljumpengiriman.TabIndex = 25
        lbljumpengiriman.Text = "0"
        ' 
        ' Label7
        ' 
        Label7.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.White
        Label7.Location = New Point(33, 85)
        Label7.Name = "Label7"
        Label7.Size = New Size(175, 63)
        Label7.TabIndex = 24
        Label7.Text = "Pengiriman dalam perjalanan"
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        TableLayoutPanel1.ColumnCount = 4
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel1.Controls.Add(RoundedPanel1, 3, 0)
        TableLayoutPanel1.Controls.Add(panelselesai, 2, 0)
        TableLayoutPanel1.Controls.Add(paneljalan, 0, 0)
        TableLayoutPanel1.Controls.Add(panelreserv, 1, 0)
        TableLayoutPanel1.Location = New Point(24, 282)
        TableLayoutPanel1.Margin = New Padding(0, 0, 15, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 1
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Size = New Size(1022, 206)
        TableLayoutPanel1.TabIndex = 25
        ' 
        ' RoundedPanel1
        ' 
        RoundedPanel1.BackColor = Color.White
        RoundedPanel1.Controls.Add(lbljumarmada)
        RoundedPanel1.Controls.Add(lbl)
        RoundedPanel1.Dock = DockStyle.Fill
        RoundedPanel1.Location = New Point(773, 12)
        RoundedPanel1.Margin = New Padding(8, 12, 0, 20)
        RoundedPanel1.Name = "RoundedPanel1"
        RoundedPanel1.Size = New Size(249, 174)
        RoundedPanel1.TabIndex = 18
        ' 
        ' lbljumarmada
        ' 
        lbljumarmada.AutoSize = True
        lbljumarmada.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbljumarmada.ForeColor = Color.Black
        lbljumarmada.Location = New Point(31, 31)
        lbljumarmada.Name = "lbljumarmada"
        lbljumarmada.Size = New Size(46, 54)
        lbljumarmada.TabIndex = 25
        lbljumarmada.Text = "0"
        ' 
        ' lbl
        ' 
        lbl.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lbl.ForeColor = Color.Black
        lbl.Location = New Point(31, 85)
        lbl.Name = "lbl"
        lbl.Size = New Size(211, 38)
        lbl.TabIndex = 24
        lbl.Text = "Jumlah armada"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.White
        Label6.Location = New Point(17, 32)
        Label6.Name = "Label6"
        Label6.Size = New Size(275, 45)
        Label6.TabIndex = 21
        Label6.Text = "Selamat Datang, "
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.White
        Label8.Location = New Point(45, 87)
        Label8.Name = "Label8"
        Label8.Size = New Size(260, 28)
        Label8.TabIndex = 20
        Label8.Text = "reservasi yang masuk hari ini"
        ' 
        ' RoundedPanel2
        ' 
        RoundedPanel2.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        RoundedPanel2.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        RoundedPanel2.Controls.Add(lbltotal)
        RoundedPanel2.Controls.Add(lbluname)
        RoundedPanel2.Controls.Add(Label6)
        RoundedPanel2.Controls.Add(Label8)
        RoundedPanel2.Location = New Point(24, 103)
        RoundedPanel2.Margin = New Padding(0, 12, 8, 20)
        RoundedPanel2.Name = "RoundedPanel2"
        RoundedPanel2.Size = New Size(1022, 159)
        RoundedPanel2.TabIndex = 28
        ' 
        ' lbltotal
        ' 
        lbltotal.AutoSize = True
        lbltotal.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lbltotal.ForeColor = Color.White
        lbltotal.Location = New Point(26, 87)
        lbltotal.Name = "lbltotal"
        lbltotal.Size = New Size(23, 28)
        lbltotal.TabIndex = 23
        lbltotal.Text = "0"
        ' 
        ' lbluname
        ' 
        lbluname.AutoSize = True
        lbluname.Font = New Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbluname.ForeColor = Color.White
        lbluname.Location = New Point(274, 32)
        lbluname.Name = "lbluname"
        lbluname.Size = New Size(120, 45)
        lbluname.TabIndex = 22
        lbluname.Text = "Admin"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(24, 506)
        Label9.Name = "Label9"
        Label9.Size = New Size(185, 32)
        Label9.TabIndex = 29
        Label9.Text = "Perlu Tindakan"
        ' 
        ' UC_DashboardA
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        Controls.Add(Label9)
        Controls.Add(RoundedPanel2)
        Controls.Add(dgvtindakan)
        Controls.Add(lblhari)
        Controls.Add(Label1)
        Controls.Add(TableLayoutPanel1)
        Name = "UC_DashboardA"
        Size = New Size(1094, 710)
        CType(dgvtindakan, ComponentModel.ISupportInitialize).EndInit()
        paneljalan.ResumeLayout(False)
        paneljalan.PerformLayout()
        panelreserv.ResumeLayout(False)
        panelreserv.PerformLayout()
        panelselesai.ResumeLayout(False)
        panelselesai.PerformLayout()
        TableLayoutPanel1.ResumeLayout(False)
        RoundedPanel1.ResumeLayout(False)
        RoundedPanel1.PerformLayout()
        RoundedPanel2.ResumeLayout(False)
        RoundedPanel2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents dgvtindakan As DataGridView
    Friend WithEvents lblhari As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents paneljalan As RoundedPanel
    Friend WithEvents lbljumperiksa As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents panelreserv As RoundedPanel
    Friend WithEvents lbljumverif As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents panelselesai As RoundedPanel
    Friend WithEvents lbljumpengiriman As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents RoundedPanel1 As RoundedPanel
    Friend WithEvents lbljumarmada As Label
    Friend WithEvents lbl As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents RoundedPanel2 As RoundedPanel
    Friend WithEvents lbltotal As Label
    Friend WithEvents lbluname As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn

End Class
