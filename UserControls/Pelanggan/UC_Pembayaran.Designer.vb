<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_Pembayaran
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
        lblhari = New Label()
        Label1 = New Label()
        scpembayaran = New SplitContainer()
        cardreservasi = New RoundedPanel()
        status = New RoundedPanel()
        lblstatuss = New Label()
        btnbayar = New Button()
        lblrute = New Label()
        lblid = New Label()
        flowreserv = New FlowLayoutPanel()
        detail = New RoundedPanel()
        lblpetunjuk = New Label()
        isidetail = New RoundedPanel()
        lbltglreser = New Label()
        Panel1 = New Panel()
        Label10 = New Label()
        lblnamafile = New Label()
        btnhps = New Button()
        btnpilih = New Button()
        btnkirim = New Button()
        picbukti = New PictureBox()
        RoundedPanel4 = New RoundedPanel()
        piclogo = New PictureBox()
        garis = New Panel()
        lblnorek = New Label()
        lblnarek = New Label()
        Label8 = New Label()
        Label4 = New Label()
        RoundedPanel3 = New RoundedPanel()
        lbltotal = New Label()
        Label9 = New Label()
        lbltgl = New Label()
        lblruteisi = New Label()
        lblidisi = New Label()
        status2 = New RoundedPanel()
        lblstatus = New Label()
        CType(scpembayaran, ComponentModel.ISupportInitialize).BeginInit()
        scpembayaran.Panel1.SuspendLayout()
        scpembayaran.Panel2.SuspendLayout()
        scpembayaran.SuspendLayout()
        cardreservasi.SuspendLayout()
        status.SuspendLayout()
        detail.SuspendLayout()
        isidetail.SuspendLayout()
        Panel1.SuspendLayout()
        CType(picbukti, ComponentModel.ISupportInitialize).BeginInit()
        RoundedPanel4.SuspendLayout()
        CType(piclogo, ComponentModel.ISupportInitialize).BeginInit()
        RoundedPanel3.SuspendLayout()
        status2.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblhari
        ' 
        lblhari.AutoSize = True
        lblhari.Dock = DockStyle.Top
        lblhari.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblhari.Location = New Point(20, 63)
        lblhari.Name = "lblhari"
        lblhari.Padding = New Padding(5, 0, 0, 5)
        lblhari.Size = New Size(303, 30)
        lblhari.TabIndex = 36
        lblhari.Text = "Pilih reservasi yang ingin anda bayar"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Dock = DockStyle.Top
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(20, 15)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(0, 10, 0, 0)
        Label1.Size = New Size(179, 48)
        Label1.TabIndex = 35
        Label1.Text = "Pembayaran"
        ' 
        ' scpembayaran
        ' 
        scpembayaran.Dock = DockStyle.Fill
        scpembayaran.FixedPanel = FixedPanel.Panel1
        scpembayaran.Location = New Point(20, 93)
        scpembayaran.Name = "scpembayaran"
        ' 
        ' scpembayaran.Panel1
        ' 
        scpembayaran.Panel1.Controls.Add(cardreservasi)
        scpembayaran.Panel1.Controls.Add(flowreserv)
        scpembayaran.Panel1MinSize = 0
        ' 
        ' scpembayaran.Panel2
        ' 
        scpembayaran.Panel2.Controls.Add(detail)
        scpembayaran.Panel2MinSize = 0
        scpembayaran.Size = New Size(1054, 602)
        scpembayaran.SplitterDistance = 700
        scpembayaran.SplitterWidth = 2
        scpembayaran.TabIndex = 42
        ' 
        ' cardreservasi
        ' 
        cardreservasi.BackColor = Color.White
        cardreservasi.Controls.Add(status)
        cardreservasi.Controls.Add(btnbayar)
        cardreservasi.Controls.Add(lblrute)
        cardreservasi.Controls.Add(lblid)
        cardreservasi.Location = New Point(8, 409)
        cardreservasi.Name = "cardreservasi"
        cardreservasi.Size = New Size(688, 167)
        cardreservasi.TabIndex = 2
        cardreservasi.Visible = False
        ' 
        ' status
        ' 
        status.BackColor = Color.FromArgb(CByte(244), CByte(196), CByte(48))
        status.Controls.Add(lblstatuss)
        status.Location = New Point(9, 114)
        status.Name = "status"
        status.Size = New Size(142, 37)
        status.TabIndex = 45
        ' 
        ' lblstatuss
        ' 
        lblstatuss.AutoSize = True
        lblstatuss.Font = New Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblstatuss.ForeColor = Color.Black
        lblstatuss.Location = New Point(10, 7)
        lblstatuss.Name = "lblstatuss"
        lblstatuss.Size = New Size(123, 21)
        lblstatuss.TabIndex = 45
        lblstatuss.Text = "Belum Dibayar"
        lblstatuss.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnbayar
        ' 
        btnbayar.BackColor = Color.White
        btnbayar.BackgroundImageLayout = ImageLayout.Stretch
        btnbayar.FlatAppearance.BorderSize = 0
        btnbayar.FlatAppearance.MouseDownBackColor = Color.WhiteSmoke
        btnbayar.FlatAppearance.MouseOverBackColor = Color.WhiteSmoke
        btnbayar.FlatStyle = FlatStyle.Flat
        btnbayar.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnbayar.ForeColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnbayar.Location = New Point(517, 114)
        btnbayar.Name = "btnbayar"
        btnbayar.Size = New Size(161, 38)
        btnbayar.TabIndex = 39
        btnbayar.TabStop = False
        btnbayar.Text = "Bayar Sekarang"
        btnbayar.UseVisualStyleBackColor = False
        ' 
        ' lblrute
        ' 
        lblrute.AutoSize = True
        lblrute.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblrute.Location = New Point(9, 47)
        lblrute.Name = "lblrute"
        lblrute.Size = New Size(114, 25)
        lblrute.TabIndex = 44
        lblrute.Text = "Asal - Tujuan"
        lblrute.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblid
        ' 
        lblid.AutoSize = True
        lblid.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblid.Location = New Point(6, 4)
        lblid.Name = "lblid"
        lblid.Size = New Size(116, 32)
        lblid.TabIndex = 43
        lblid.Text = "IDReserv"
        lblid.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' flowreserv
        ' 
        flowreserv.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        flowreserv.AutoScroll = True
        flowreserv.BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        flowreserv.FlowDirection = FlowDirection.TopDown
        flowreserv.Location = New Point(0, 0)
        flowreserv.Margin = New Padding(0)
        flowreserv.Name = "flowreserv"
        flowreserv.Padding = New Padding(5)
        flowreserv.Size = New Size(700, 406)
        flowreserv.TabIndex = 0
        flowreserv.WrapContents = False
        ' 
        ' detail
        ' 
        detail.BackColor = Color.White
        detail.Controls.Add(lblpetunjuk)
        detail.Controls.Add(isidetail)
        detail.Dock = DockStyle.Fill
        detail.Location = New Point(0, 0)
        detail.Name = "detail"
        detail.Size = New Size(352, 602)
        detail.TabIndex = 0
        ' 
        ' lblpetunjuk
        ' 
        lblpetunjuk.AutoSize = True
        lblpetunjuk.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblpetunjuk.Location = New Point(0, 0)
        lblpetunjuk.Name = "lblpetunjuk"
        lblpetunjuk.Padding = New Padding(30, 30, 30, 0)
        lblpetunjuk.Size = New Size(446, 55)
        lblpetunjuk.TabIndex = 37
        lblpetunjuk.Text = "Pilih reservasi untuk melihat detail pembayaran."
        lblpetunjuk.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' isidetail
        ' 
        isidetail.Anchor = AnchorStyles.Top
        isidetail.BackColor = Color.White
        isidetail.Controls.Add(lbltglreser)
        isidetail.Controls.Add(Panel1)
        isidetail.Controls.Add(btnkirim)
        isidetail.Controls.Add(picbukti)
        isidetail.Controls.Add(RoundedPanel4)
        isidetail.Controls.Add(Label8)
        isidetail.Controls.Add(Label4)
        isidetail.Controls.Add(RoundedPanel3)
        isidetail.Controls.Add(lbltgl)
        isidetail.Controls.Add(lblruteisi)
        isidetail.Controls.Add(lblidisi)
        isidetail.Controls.Add(status2)
        isidetail.Location = New Point(-75, 50)
        isidetail.Name = "isidetail"
        isidetail.Padding = New Padding(0, 5, 15, 5)
        isidetail.Size = New Size(500, 645)
        isidetail.TabIndex = 38
        isidetail.Visible = False
        ' 
        ' lbltglreser
        ' 
        lbltglreser.AutoSize = True
        lbltglreser.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lbltglreser.Location = New Point(297, 92)
        lbltglreser.Name = "lbltglreser"
        lbltglreser.Size = New Size(73, 25)
        lbltglreser.TabIndex = 58
        lbltglreser.Text = "Tanggal"
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(Label10)
        Panel1.Controls.Add(lblnamafile)
        Panel1.Controls.Add(btnhps)
        Panel1.Controls.Add(btnpilih)
        Panel1.Location = New Point(246, 371)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(236, 200)
        Panel1.TabIndex = 57
        ' 
        ' Label10
        ' 
        Label10.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(19, 119)
        Label10.Name = "Label10"
        Label10.Size = New Size(218, 57)
        Label10.TabIndex = 58
        Label10.Text = "File yang didukung JPG, PNG ukuran maks 2MB"
        ' 
        ' lblnamafile
        ' 
        lblnamafile.AutoSize = True
        lblnamafile.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblnamafile.Location = New Point(19, 81)
        lblnamafile.Name = "lblnamafile"
        lblnamafile.Size = New Size(90, 25)
        lblnamafile.TabIndex = 57
        lblnamafile.Text = "Nama File"
        ' 
        ' btnhps
        ' 
        btnhps.BackColor = Color.White
        btnhps.BackgroundImageLayout = ImageLayout.Stretch
        btnhps.FlatAppearance.BorderSize = 0
        btnhps.FlatAppearance.MouseDownBackColor = Color.WhiteSmoke
        btnhps.FlatAppearance.MouseOverBackColor = Color.WhiteSmoke
        btnhps.FlatStyle = FlatStyle.Flat
        btnhps.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnhps.ForeColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnhps.Location = New Point(115, 30)
        btnhps.Name = "btnhps"
        btnhps.Size = New Size(84, 36)
        btnhps.TabIndex = 56
        btnhps.Text = "Hapus"
        btnhps.UseVisualStyleBackColor = False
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
        btnpilih.Location = New Point(1, 30)
        btnpilih.Name = "btnpilih"
        btnpilih.Size = New Size(108, 36)
        btnpilih.TabIndex = 55
        btnpilih.Text = "Pilih File"
        btnpilih.UseVisualStyleBackColor = False
        ' 
        ' btnkirim
        ' 
        btnkirim.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnkirim.BackgroundImageLayout = ImageLayout.Stretch
        btnkirim.FlatAppearance.BorderSize = 0
        btnkirim.FlatStyle = FlatStyle.Flat
        btnkirim.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnkirim.ForeColor = Color.White
        btnkirim.Location = New Point(42, 598)
        btnkirim.Name = "btnkirim"
        btnkirim.Size = New Size(442, 49)
        btnkirim.TabIndex = 56
        btnkirim.Text = "Kirim Bukti Pembayaran"
        btnkirim.UseVisualStyleBackColor = False
        ' 
        ' picbukti
        ' 
        picbukti.BorderStyle = BorderStyle.FixedSingle
        picbukti.Location = New Point(42, 371)
        picbukti.Name = "picbukti"
        picbukti.Size = New Size(200, 200)
        picbukti.SizeMode = PictureBoxSizeMode.Zoom
        picbukti.TabIndex = 54
        picbukti.TabStop = False
        ' 
        ' RoundedPanel4
        ' 
        RoundedPanel4.BackColor = Color.LightGray
        RoundedPanel4.Controls.Add(piclogo)
        RoundedPanel4.Controls.Add(garis)
        RoundedPanel4.Controls.Add(lblnorek)
        RoundedPanel4.Controls.Add(lblnarek)
        RoundedPanel4.Location = New Point(42, 249)
        RoundedPanel4.Name = "RoundedPanel4"
        RoundedPanel4.Size = New Size(442, 81)
        RoundedPanel4.TabIndex = 52
        ' 
        ' piclogo
        ' 
        piclogo.Image = My.Resources.Resources.bri
        piclogo.Location = New Point(54, 10)
        piclogo.Name = "piclogo"
        piclogo.Size = New Size(83, 57)
        piclogo.SizeMode = PictureBoxSizeMode.StretchImage
        piclogo.TabIndex = 54
        piclogo.TabStop = False
        ' 
        ' garis
        ' 
        garis.BackColor = Color.DarkGray
        garis.Location = New Point(189, 3)
        garis.Name = "garis"
        garis.Size = New Size(1, 70)
        garis.TabIndex = 53
        ' 
        ' lblnorek
        ' 
        lblnorek.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblnorek.AutoSize = True
        lblnorek.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblnorek.ForeColor = Color.Black
        lblnorek.Location = New Point(204, 10)
        lblnorek.Name = "lblnorek"
        lblnorek.Size = New Size(91, 30)
        lblnorek.TabIndex = 38
        lblnorek.Text = "123456"
        ' 
        ' lblnarek
        ' 
        lblnarek.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblnarek.AutoSize = True
        lblnarek.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblnarek.ForeColor = Color.Black
        lblnarek.Location = New Point(211, 40)
        lblnarek.Name = "lblnarek"
        lblnarek.Size = New Size(102, 25)
        lblnarek.TabIndex = 37
        lblnarek.Text = "a.n JR Trans"
        ' 
        ' Label8
        ' 
        Label8.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(42, 338)
        Label8.Name = "Label8"
        Label8.Size = New Size(158, 30)
        Label8.TabIndex = 53
        Label8.Text = "Bukti Pembayaran"
        ' 
        ' Label4
        ' 
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(42, 211)
        Label4.Name = "Label4"
        Label4.Size = New Size(171, 30)
        Label4.TabIndex = 51
        Label4.Text = "Transfer ke rekening"
        ' 
        ' RoundedPanel3
        ' 
        RoundedPanel3.BackColor = Color.FromArgb(CByte(228), CByte(186), CByte(186))
        RoundedPanel3.Controls.Add(lbltotal)
        RoundedPanel3.Controls.Add(Label9)
        RoundedPanel3.Location = New Point(42, 135)
        RoundedPanel3.Name = "RoundedPanel3"
        RoundedPanel3.Size = New Size(442, 69)
        RoundedPanel3.TabIndex = 50
        ' 
        ' lbltotal
        ' 
        lbltotal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lbltotal.AutoSize = True
        lbltotal.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbltotal.ForeColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        lbltotal.Location = New Point(276, 19)
        lbltotal.Name = "lbltotal"
        lbltotal.Size = New Size(163, 30)
        lbltotal.TabIndex = 38
        lbltotal.Text = "Rp 00.000.000"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        Label9.Location = New Point(23, 19)
        Label9.Name = "Label9"
        Label9.Size = New Size(114, 25)
        Label9.TabIndex = 37
        Label9.Text = "Total Tagihan"
        ' 
        ' lbltgl
        ' 
        lbltgl.AutoSize = True
        lbltgl.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lbltgl.Location = New Point(42, 92)
        lbltgl.Name = "lbltgl"
        lbltgl.Size = New Size(73, 25)
        lbltgl.TabIndex = 49
        lbltgl.Text = "Tanggal"
        ' 
        ' lblruteisi
        ' 
        lblruteisi.AutoSize = True
        lblruteisi.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblruteisi.Location = New Point(42, 56)
        lblruteisi.Name = "lblruteisi"
        lblruteisi.Size = New Size(78, 25)
        lblruteisi.TabIndex = 47
        lblruteisi.Text = "lblruteisi"
        ' 
        ' lblidisi
        ' 
        lblidisi.AutoSize = True
        lblidisi.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblidisi.Location = New Point(41, 13)
        lblidisi.Name = "lblidisi"
        lblidisi.Size = New Size(116, 32)
        lblidisi.TabIndex = 46
        lblidisi.Text = "IDReserv"
        lblidisi.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' status2
        ' 
        status2.BackColor = Color.FromArgb(CByte(244), CByte(196), CByte(48))
        status2.Controls.Add(lblstatus)
        status2.Location = New Point(305, 13)
        status2.Name = "status2"
        status2.Size = New Size(142, 37)
        status2.TabIndex = 48
        ' 
        ' lblstatus
        ' 
        lblstatus.AutoSize = True
        lblstatus.Font = New Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblstatus.ForeColor = Color.Black
        lblstatus.Location = New Point(10, 7)
        lblstatus.Name = "lblstatus"
        lblstatus.Size = New Size(123, 21)
        lblstatus.TabIndex = 45
        lblstatus.Text = "Belum Dibayar"
        lblstatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' UC_Pembayaran
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        Controls.Add(scpembayaran)
        Controls.Add(lblhari)
        Controls.Add(Label1)
        Name = "UC_Pembayaran"
        Padding = New Padding(20, 15, 20, 15)
        Size = New Size(1094, 710)
        scpembayaran.Panel1.ResumeLayout(False)
        scpembayaran.Panel2.ResumeLayout(False)
        CType(scpembayaran, ComponentModel.ISupportInitialize).EndInit()
        scpembayaran.ResumeLayout(False)
        cardreservasi.ResumeLayout(False)
        cardreservasi.PerformLayout()
        status.ResumeLayout(False)
        status.PerformLayout()
        detail.ResumeLayout(False)
        detail.PerformLayout()
        isidetail.ResumeLayout(False)
        isidetail.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(picbukti, ComponentModel.ISupportInitialize).EndInit()
        RoundedPanel4.ResumeLayout(False)
        RoundedPanel4.PerformLayout()
        CType(piclogo, ComponentModel.ISupportInitialize).EndInit()
        RoundedPanel3.ResumeLayout(False)
        RoundedPanel3.PerformLayout()
        status2.ResumeLayout(False)
        status2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents lblhari As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents scpembayaran As SplitContainer
    Friend WithEvents flowreserv As FlowLayoutPanel
    Friend WithEvents detail As RoundedPanel
    Friend WithEvents lblpetunjuk As Label
    Friend WithEvents isidetail As RoundedPanel
    Friend WithEvents lbltgl As Label
    Friend WithEvents lblruteisi As Label
    Friend WithEvents lblidisi As Label
    Friend WithEvents status2 As RoundedPanel
    Friend WithEvents lblstatus As Label
    Friend WithEvents RoundedPanel4 As RoundedPanel
    Friend WithEvents lblnorek As Label
    Friend WithEvents lblnarek As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents RoundedPanel3 As RoundedPanel
    Friend WithEvents lbltotal As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents garis As Panel
    Friend WithEvents piclogo As PictureBox
    Friend WithEvents Label8 As Label
    Friend WithEvents btnkirim As Button
    Friend WithEvents btnpilih As Button
    Friend WithEvents picbukti As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnhps As Button
    Friend WithEvents lblnamafile As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents cardreservasi As RoundedPanel
    Friend WithEvents status As RoundedPanel
    Friend WithEvents lblstatuss As Label
    Friend WithEvents btnbayar As Button
    Friend WithEvents lblrute As Label
    Friend WithEvents lblid As Label
    Friend WithEvents lbltglreser As Label

End Class
