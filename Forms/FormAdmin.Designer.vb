<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormAdmin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        garis = New Panel()
        btnKeluar = New Button()
        btnoperasional = New Button()
        btntransaksi = New Button()
        btnDash = New Button()
        pKonten = New Panel()
        pSidebar = New Panel()
        flpsidebar = New FlowLayoutPanel()
        btnmaster = New Button()
        subdatamaster = New Panel()
        btnbank = New Button()
        btntarif = New Button()
        btntruk = New Button()
        btnsopir = New Button()
        btnpelanggan = New Button()
        subtransaksi = New Panel()
        btnbayar = New Button()
        btnreserv = New Button()
        suboperasional = New Panel()
        btnlapor = New Button()
        btnselesai = New Button()
        btnjalan = New Button()
        pbody = New Panel()
        Label2 = New Label()
        PictureBox1 = New PictureBox()
        pHeader = New Panel()
        pSidebar.SuspendLayout()
        flpsidebar.SuspendLayout()
        subdatamaster.SuspendLayout()
        subtransaksi.SuspendLayout()
        suboperasional.SuspendLayout()
        pbody.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        pHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' garis
        ' 
        garis.BackColor = Color.White
        garis.Location = New Point(3, 697)
        garis.Name = "garis"
        garis.Padding = New Padding(0, 0, 0, 10)
        garis.Size = New Size(250, 1)
        garis.TabIndex = 8
        ' 
        ' btnKeluar
        ' 
        btnKeluar.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnKeluar.FlatAppearance.BorderSize = 0
        btnKeluar.FlatStyle = FlatStyle.Flat
        btnKeluar.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnKeluar.ForeColor = Color.White
        btnKeluar.Location = New Point(0, 697)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Padding = New Padding(5, 0, 0, 0)
        btnKeluar.Size = New Size(250, 50)
        btnKeluar.TabIndex = 7
        btnKeluar.Text = "Keluar"
        btnKeluar.TextAlign = ContentAlignment.MiddleLeft
        btnKeluar.UseVisualStyleBackColor = False
        ' 
        ' btnoperasional
        ' 
        btnoperasional.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnoperasional.FlatAppearance.BorderSize = 0
        btnoperasional.FlatStyle = FlatStyle.Flat
        btnoperasional.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnoperasional.ForeColor = Color.White
        btnoperasional.Location = New Point(3, 524)
        btnoperasional.Name = "btnoperasional"
        btnoperasional.Padding = New Padding(5, 0, 0, 0)
        btnoperasional.Size = New Size(244, 50)
        btnoperasional.TabIndex = 6
        btnoperasional.Text = "Operasional"
        btnoperasional.TextAlign = ContentAlignment.MiddleLeft
        btnoperasional.UseVisualStyleBackColor = False
        ' 
        ' btntransaksi
        ' 
        btntransaksi.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btntransaksi.FlatAppearance.BorderSize = 0
        btntransaksi.FlatStyle = FlatStyle.Flat
        btntransaksi.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btntransaksi.ForeColor = Color.White
        btntransaksi.Location = New Point(3, 367)
        btntransaksi.Name = "btntransaksi"
        btntransaksi.Padding = New Padding(5, 0, 0, 0)
        btntransaksi.Size = New Size(247, 50)
        btntransaksi.TabIndex = 5
        btntransaksi.Text = "Transaksi"
        btntransaksi.TextAlign = ContentAlignment.MiddleLeft
        btntransaksi.UseVisualStyleBackColor = False
        ' 
        ' btnDash
        ' 
        btnDash.BackColor = Color.White
        btnDash.FlatAppearance.BorderSize = 0
        btnDash.FlatStyle = FlatStyle.Flat
        btnDash.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnDash.ForeColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnDash.Location = New Point(3, 13)
        btnDash.Name = "btnDash"
        btnDash.Padding = New Padding(5, 0, 0, 0)
        btnDash.Size = New Size(247, 50)
        btnDash.TabIndex = 3
        btnDash.Text = "Dashboard"
        btnDash.TextAlign = ContentAlignment.MiddleLeft
        btnDash.UseVisualStyleBackColor = False
        ' 
        ' pKonten
        ' 
        pKonten.BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        pKonten.Dock = DockStyle.Fill
        pKonten.Location = New Point(250, 0)
        pKonten.Name = "pKonten"
        pKonten.Size = New Size(1094, 750)
        pKonten.TabIndex = 4
        ' 
        ' pSidebar
        ' 
        pSidebar.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        pSidebar.Controls.Add(flpsidebar)
        pSidebar.Controls.Add(garis)
        pSidebar.Controls.Add(btnKeluar)
        pSidebar.Dock = DockStyle.Left
        pSidebar.Location = New Point(0, 0)
        pSidebar.Margin = New Padding(0)
        pSidebar.Name = "pSidebar"
        pSidebar.Size = New Size(250, 750)
        pSidebar.TabIndex = 3
        ' 
        ' flpsidebar
        ' 
        flpsidebar.AutoSize = True
        flpsidebar.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpsidebar.Controls.Add(btnDash)
        flpsidebar.Controls.Add(btnmaster)
        flpsidebar.Controls.Add(subdatamaster)
        flpsidebar.Controls.Add(btntransaksi)
        flpsidebar.Controls.Add(subtransaksi)
        flpsidebar.Controls.Add(btnoperasional)
        flpsidebar.Controls.Add(suboperasional)
        flpsidebar.Dock = DockStyle.Top
        flpsidebar.FlowDirection = FlowDirection.TopDown
        flpsidebar.Location = New Point(0, 0)
        flpsidebar.Name = "flpsidebar"
        flpsidebar.Padding = New Padding(0, 10, 0, 0)
        flpsidebar.Size = New Size(250, 718)
        flpsidebar.TabIndex = 0
        flpsidebar.WrapContents = False
        ' 
        ' btnmaster
        ' 
        btnmaster.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnmaster.FlatAppearance.BorderSize = 0
        btnmaster.FlatStyle = FlatStyle.Flat
        btnmaster.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnmaster.ForeColor = Color.FromArgb(CByte(244), CByte(196), CByte(48))
        btnmaster.Location = New Point(3, 69)
        btnmaster.Name = "btnmaster"
        btnmaster.Padding = New Padding(5, 0, 0, 0)
        btnmaster.Size = New Size(247, 50)
        btnmaster.TabIndex = 4
        btnmaster.Text = "Data Master"
        btnmaster.TextAlign = ContentAlignment.MiddleLeft
        btnmaster.UseVisualStyleBackColor = False
        ' 
        ' subdatamaster
        ' 
        subdatamaster.AutoSize = True
        subdatamaster.Controls.Add(btnbank)
        subdatamaster.Controls.Add(btntarif)
        subdatamaster.Controls.Add(btntruk)
        subdatamaster.Controls.Add(btnsopir)
        subdatamaster.Controls.Add(btnpelanggan)
        subdatamaster.Location = New Point(3, 125)
        subdatamaster.Name = "subdatamaster"
        subdatamaster.Size = New Size(250, 236)
        subdatamaster.TabIndex = 10
        subdatamaster.Visible = False
        ' 
        ' btnbank
        ' 
        btnbank.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnbank.FlatAppearance.BorderSize = 0
        btnbank.FlatStyle = FlatStyle.Flat
        btnbank.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnbank.ForeColor = Color.White
        btnbank.Location = New Point(0, 188)
        btnbank.Name = "btnbank"
        btnbank.Padding = New Padding(20, 0, 0, 0)
        btnbank.Size = New Size(247, 45)
        btnbank.TabIndex = 9
        btnbank.Text = "Pengaturan Bank"
        btnbank.TextAlign = ContentAlignment.MiddleLeft
        btnbank.UseVisualStyleBackColor = False
        ' 
        ' btntarif
        ' 
        btntarif.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btntarif.FlatAppearance.BorderSize = 0
        btntarif.FlatStyle = FlatStyle.Flat
        btntarif.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btntarif.ForeColor = Color.White
        btntarif.Location = New Point(0, 141)
        btntarif.Name = "btntarif"
        btntarif.Padding = New Padding(20, 0, 0, 0)
        btntarif.Size = New Size(247, 45)
        btntarif.TabIndex = 8
        btntarif.Text = "Tarif Pengiriman"
        btntarif.TextAlign = ContentAlignment.MiddleLeft
        btntarif.UseVisualStyleBackColor = False
        ' 
        ' btntruk
        ' 
        btntruk.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btntruk.FlatAppearance.BorderSize = 0
        btntruk.FlatStyle = FlatStyle.Flat
        btntruk.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btntruk.ForeColor = Color.White
        btntruk.Location = New Point(0, 94)
        btntruk.Name = "btntruk"
        btntruk.Padding = New Padding(20, 0, 0, 0)
        btntruk.Size = New Size(247, 45)
        btntruk.TabIndex = 7
        btntruk.Text = "Truk"
        btntruk.TextAlign = ContentAlignment.MiddleLeft
        btntruk.UseVisualStyleBackColor = False
        ' 
        ' btnsopir
        ' 
        btnsopir.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnsopir.FlatAppearance.BorderSize = 0
        btnsopir.FlatStyle = FlatStyle.Flat
        btnsopir.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnsopir.ForeColor = Color.White
        btnsopir.Location = New Point(0, 47)
        btnsopir.Name = "btnsopir"
        btnsopir.Padding = New Padding(20, 0, 0, 0)
        btnsopir.Size = New Size(247, 45)
        btnsopir.TabIndex = 6
        btnsopir.Text = "Sopir"
        btnsopir.TextAlign = ContentAlignment.MiddleLeft
        btnsopir.UseVisualStyleBackColor = False
        ' 
        ' btnpelanggan
        ' 
        btnpelanggan.BackColor = Color.White
        btnpelanggan.FlatAppearance.BorderSize = 0
        btnpelanggan.FlatStyle = FlatStyle.Flat
        btnpelanggan.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnpelanggan.ForeColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnpelanggan.Location = New Point(0, 0)
        btnpelanggan.Name = "btnpelanggan"
        btnpelanggan.Padding = New Padding(20, 0, 0, 0)
        btnpelanggan.Size = New Size(247, 45)
        btnpelanggan.TabIndex = 5
        btnpelanggan.Text = "Pelanggan"
        btnpelanggan.TextAlign = ContentAlignment.MiddleLeft
        btnpelanggan.UseVisualStyleBackColor = False
        ' 
        ' subtransaksi
        ' 
        subtransaksi.AutoSize = True
        subtransaksi.Controls.Add(btnbayar)
        subtransaksi.Controls.Add(btnreserv)
        subtransaksi.Location = New Point(3, 423)
        subtransaksi.Name = "subtransaksi"
        subtransaksi.Size = New Size(250, 95)
        subtransaksi.TabIndex = 11
        subtransaksi.Visible = False
        ' 
        ' btnbayar
        ' 
        btnbayar.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnbayar.FlatAppearance.BorderSize = 0
        btnbayar.FlatStyle = FlatStyle.Flat
        btnbayar.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnbayar.ForeColor = Color.White
        btnbayar.Location = New Point(0, 47)
        btnbayar.Name = "btnbayar"
        btnbayar.Padding = New Padding(20, 0, 0, 0)
        btnbayar.Size = New Size(247, 45)
        btnbayar.TabIndex = 6
        btnbayar.Text = "Pembayaran"
        btnbayar.TextAlign = ContentAlignment.MiddleLeft
        btnbayar.UseVisualStyleBackColor = False
        ' 
        ' btnreserv
        ' 
        btnreserv.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnreserv.FlatAppearance.BorderSize = 0
        btnreserv.FlatStyle = FlatStyle.Flat
        btnreserv.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnreserv.ForeColor = Color.White
        btnreserv.Location = New Point(0, 0)
        btnreserv.Name = "btnreserv"
        btnreserv.Padding = New Padding(20, 0, 0, 0)
        btnreserv.Size = New Size(247, 45)
        btnreserv.TabIndex = 5
        btnreserv.Text = "Reservasi"
        btnreserv.TextAlign = ContentAlignment.MiddleLeft
        btnreserv.UseVisualStyleBackColor = False
        ' 
        ' suboperasional
        ' 
        suboperasional.AutoSize = True
        suboperasional.Controls.Add(btnlapor)
        suboperasional.Controls.Add(btnselesai)
        suboperasional.Controls.Add(btnjalan)
        suboperasional.Location = New Point(3, 580)
        suboperasional.Name = "suboperasional"
        suboperasional.Size = New Size(250, 135)
        suboperasional.TabIndex = 12
        suboperasional.Visible = False
        ' 
        ' btnlapor
        ' 
        btnlapor.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnlapor.FlatAppearance.BorderSize = 0
        btnlapor.FlatStyle = FlatStyle.Flat
        btnlapor.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnlapor.ForeColor = Color.White
        btnlapor.Location = New Point(0, 87)
        btnlapor.Name = "btnlapor"
        btnlapor.Padding = New Padding(20, 0, 0, 0)
        btnlapor.Size = New Size(247, 45)
        btnlapor.TabIndex = 13
        btnlapor.Text = "Laporan"
        btnlapor.TextAlign = ContentAlignment.MiddleLeft
        btnlapor.UseVisualStyleBackColor = False
        ' 
        ' btnselesai
        ' 
        btnselesai.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnselesai.FlatAppearance.BorderSize = 0
        btnselesai.FlatStyle = FlatStyle.Flat
        btnselesai.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnselesai.ForeColor = Color.White
        btnselesai.Location = New Point(0, 47)
        btnselesai.Name = "btnselesai"
        btnselesai.Padding = New Padding(20, 0, 0, 0)
        btnselesai.Size = New Size(247, 45)
        btnselesai.TabIndex = 6
        btnselesai.Text = "Penyelesaian"
        btnselesai.TextAlign = ContentAlignment.MiddleLeft
        btnselesai.UseVisualStyleBackColor = False
        ' 
        ' btnjalan
        ' 
        btnjalan.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnjalan.FlatAppearance.BorderSize = 0
        btnjalan.FlatStyle = FlatStyle.Flat
        btnjalan.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnjalan.ForeColor = Color.White
        btnjalan.Location = New Point(0, 0)
        btnjalan.Name = "btnjalan"
        btnjalan.Padding = New Padding(20, 0, 0, 0)
        btnjalan.Size = New Size(247, 45)
        btnjalan.TabIndex = 5
        btnjalan.Text = "Perjalanan dan Surat"
        btnjalan.TextAlign = ContentAlignment.MiddleLeft
        btnjalan.UseVisualStyleBackColor = False
        ' 
        ' pbody
        ' 
        pbody.Controls.Add(pKonten)
        pbody.Controls.Add(pSidebar)
        pbody.Dock = DockStyle.Fill
        pbody.Location = New Point(0, 80)
        pbody.Name = "pbody"
        pbody.Size = New Size(1344, 750)
        pbody.TabIndex = 4
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(107, 30)
        Label2.Name = "Label2"
        Label2.Size = New Size(316, 25)
        Label2.TabIndex = 2
        Label2.Text = "Pesan angkutan, pantau sampai tujuan"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.logo_jr_transparan_removebg_preview
        PictureBox1.Location = New Point(3, 3)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(98, 72)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' pHeader
        ' 
        pHeader.BackColor = Color.White
        pHeader.Controls.Add(Label2)
        pHeader.Controls.Add(PictureBox1)
        pHeader.Dock = DockStyle.Top
        pHeader.Location = New Point(0, 0)
        pHeader.Name = "pHeader"
        pHeader.Size = New Size(1344, 80)
        pHeader.TabIndex = 3
        ' 
        ' FormAdmin
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1344, 830)
        Controls.Add(pbody)
        Controls.Add(pHeader)
        Name = "FormAdmin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FormAdmin"
        pSidebar.ResumeLayout(False)
        pSidebar.PerformLayout()
        flpsidebar.ResumeLayout(False)
        flpsidebar.PerformLayout()
        subdatamaster.ResumeLayout(False)
        subtransaksi.ResumeLayout(False)
        suboperasional.ResumeLayout(False)
        pbody.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        pHeader.ResumeLayout(False)
        pHeader.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents garis As Panel
    Friend WithEvents btnKeluar As Button
    Friend WithEvents btnoperasional As Button
    Friend WithEvents btntransaksi As Button
    Friend WithEvents btnDash As Button
    Friend WithEvents pKonten As Panel
    Friend WithEvents pSidebar As Panel
    Friend WithEvents btnmaster As Button
    Friend WithEvents pbody As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents pHeader As Panel
    Friend WithEvents subdatamaster As Panel
    Friend WithEvents btnsopir As Button
    Friend WithEvents btnpelanggan As Button
    Friend WithEvents btntruk As Button
    Friend WithEvents subtransaksi As Panel
    Friend WithEvents btnbayar As Button
    Friend WithEvents btnreserv As Button
    Friend WithEvents btnbank As Button
    Friend WithEvents btntarif As Button
    Friend WithEvents suboperasional As Panel
    Friend WithEvents btnselesai As Button
    Friend WithEvents btnjalan As Button
    Friend WithEvents flpsidebar As FlowLayoutPanel
    Friend WithEvents btnlapor As Button
End Class
