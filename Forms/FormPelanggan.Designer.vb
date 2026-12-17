<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPelanggan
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
        pHeader = New Panel()
        Panel1 = New Panel()
        profil = New FotoBulat()
        lblUnama = New Label()
        Label1 = New Label()
        PictureBox2 = New PictureBox()
        Label2 = New Label()
        PictureBox1 = New PictureBox()
        pbody = New Panel()
        pKonten = New Panel()
        pSidebar = New Panel()
        btnProfil = New Button()
        garis = New Panel()
        btnKeluar = New Button()
        btnPembayaran = New Button()
        btnRes = New Button()
        btnBuat = New Button()
        btnDash = New Button()
        pHeader.SuspendLayout()
        Panel1.SuspendLayout()
        CType(profil, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        pbody.SuspendLayout()
        pSidebar.SuspendLayout()
        SuspendLayout()
        ' 
        ' pHeader
        ' 
        pHeader.BackColor = Color.White
        pHeader.Controls.Add(Panel1)
        pHeader.Controls.Add(Label2)
        pHeader.Controls.Add(PictureBox1)
        pHeader.Dock = DockStyle.Top
        pHeader.Location = New Point(0, 0)
        pHeader.Name = "pHeader"
        pHeader.Size = New Size(1344, 80)
        pHeader.TabIndex = 1
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(profil)
        Panel1.Controls.Add(lblUnama)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(PictureBox2)
        Panel1.Dock = DockStyle.Right
        Panel1.Location = New Point(1022, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(322, 80)
        Panel1.TabIndex = 6
        ' 
        ' profil
        ' 
        profil.Location = New Point(240, 3)
        profil.Name = "profil"
        profil.Size = New Size(78, 74)
        profil.SizeMode = PictureBoxSizeMode.Zoom
        profil.TabIndex = 6
        profil.TabStop = False
        ' 
        ' lblUnama
        ' 
        lblUnama.AutoSize = True
        lblUnama.Location = New Point(160, 30)
        lblUnama.Name = "lblUnama"
        lblUnama.Size = New Size(59, 25)
        lblUnama.TabIndex = 5
        lblUnama.Text = "Nama"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(27, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(142, 25)
        Label1.TabIndex = 4
        Label1.Text = "Selamat Datang,"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources.nama
        PictureBox2.Location = New Point(15, 21)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(219, 43)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 3
        PictureBox2.TabStop = False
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
        ' pbody
        ' 
        pbody.Controls.Add(pKonten)
        pbody.Controls.Add(pSidebar)
        pbody.Dock = DockStyle.Fill
        pbody.Location = New Point(0, 80)
        pbody.Name = "pbody"
        pbody.Size = New Size(1344, 710)
        pbody.TabIndex = 2
        ' 
        ' pKonten
        ' 
        pKonten.BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(229))
        pKonten.Dock = DockStyle.Fill
        pKonten.Location = New Point(250, 0)
        pKonten.Name = "pKonten"
        pKonten.Size = New Size(1094, 710)
        pKonten.TabIndex = 4
        ' 
        ' pSidebar
        ' 
        pSidebar.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        pSidebar.Controls.Add(btnProfil)
        pSidebar.Controls.Add(garis)
        pSidebar.Controls.Add(btnKeluar)
        pSidebar.Controls.Add(btnPembayaran)
        pSidebar.Controls.Add(btnRes)
        pSidebar.Controls.Add(btnBuat)
        pSidebar.Controls.Add(btnDash)
        pSidebar.Dock = DockStyle.Left
        pSidebar.Location = New Point(0, 0)
        pSidebar.Name = "pSidebar"
        pSidebar.Size = New Size(250, 710)
        pSidebar.TabIndex = 3
        ' 
        ' btnProfil
        ' 
        btnProfil.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnProfil.FlatAppearance.BorderSize = 0
        btnProfil.FlatStyle = FlatStyle.Flat
        btnProfil.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnProfil.ForeColor = Color.White
        btnProfil.Location = New Point(0, 252)
        btnProfil.Name = "btnProfil"
        btnProfil.Padding = New Padding(15, 0, 0, 0)
        btnProfil.Size = New Size(250, 50)
        btnProfil.TabIndex = 9
        btnProfil.Text = "Profil"
        btnProfil.TextAlign = ContentAlignment.MiddleLeft
        btnProfil.UseVisualStyleBackColor = False
        ' 
        ' garis
        ' 
        garis.BackColor = Color.White
        garis.Location = New Point(0, 641)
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
        btnKeluar.Location = New Point(0, 648)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Padding = New Padding(15, 0, 0, 0)
        btnKeluar.Size = New Size(250, 50)
        btnKeluar.TabIndex = 7
        btnKeluar.Text = "Keluar"
        btnKeluar.TextAlign = ContentAlignment.MiddleLeft
        btnKeluar.UseVisualStyleBackColor = False
        ' 
        ' btnPembayaran
        ' 
        btnPembayaran.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnPembayaran.FlatAppearance.BorderSize = 0
        btnPembayaran.FlatStyle = FlatStyle.Flat
        btnPembayaran.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnPembayaran.ForeColor = Color.White
        btnPembayaran.Location = New Point(0, 196)
        btnPembayaran.Name = "btnPembayaran"
        btnPembayaran.Padding = New Padding(15, 0, 0, 0)
        btnPembayaran.Size = New Size(250, 50)
        btnPembayaran.TabIndex = 6
        btnPembayaran.Text = "Pembayaran"
        btnPembayaran.TextAlign = ContentAlignment.MiddleLeft
        btnPembayaran.UseVisualStyleBackColor = False
        ' 
        ' btnRes
        ' 
        btnRes.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnRes.FlatAppearance.BorderSize = 0
        btnRes.FlatStyle = FlatStyle.Flat
        btnRes.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnRes.ForeColor = Color.White
        btnRes.Location = New Point(0, 136)
        btnRes.Name = "btnRes"
        btnRes.Padding = New Padding(15, 0, 0, 0)
        btnRes.Size = New Size(250, 50)
        btnRes.TabIndex = 5
        btnRes.Text = "Reservasi Saya"
        btnRes.TextAlign = ContentAlignment.MiddleLeft
        btnRes.UseVisualStyleBackColor = False
        ' 
        ' btnBuat
        ' 
        btnBuat.BackColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnBuat.FlatAppearance.BorderSize = 0
        btnBuat.FlatStyle = FlatStyle.Flat
        btnBuat.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnBuat.ForeColor = Color.White
        btnBuat.Location = New Point(0, 76)
        btnBuat.Name = "btnBuat"
        btnBuat.Padding = New Padding(15, 0, 0, 0)
        btnBuat.Size = New Size(250, 50)
        btnBuat.TabIndex = 4
        btnBuat.Text = "Buat Reservasi"
        btnBuat.TextAlign = ContentAlignment.MiddleLeft
        btnBuat.UseVisualStyleBackColor = False
        ' 
        ' btnDash
        ' 
        btnDash.BackColor = Color.White
        btnDash.FlatAppearance.BorderSize = 0
        btnDash.FlatStyle = FlatStyle.Flat
        btnDash.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnDash.ForeColor = Color.FromArgb(CByte(187), CByte(32), CByte(32))
        btnDash.Location = New Point(0, 16)
        btnDash.Name = "btnDash"
        btnDash.Padding = New Padding(15, 0, 0, 0)
        btnDash.Size = New Size(250, 50)
        btnDash.TabIndex = 3
        btnDash.Text = "Dashboard"
        btnDash.TextAlign = ContentAlignment.MiddleLeft
        btnDash.UseVisualStyleBackColor = False
        ' 
        ' FormPelanggan
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1344, 790)
        Controls.Add(pbody)
        Controls.Add(pHeader)
        MaximizeBox = False
        Name = "FormPelanggan"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FormPelanggan"
        pHeader.ResumeLayout(False)
        pHeader.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(profil, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        pbody.ResumeLayout(False)
        pSidebar.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
    Friend WithEvents pHeader As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents pbody As Panel
    Friend WithEvents pKonten As Panel
    Friend WithEvents pSidebar As Panel
    Friend WithEvents garis As Panel
    Friend WithEvents btnKeluar As Button
    Friend WithEvents btnPembayaran As Button
    Friend WithEvents btnRes As Button
    Friend WithEvents btnBuat As Button
    Friend WithEvents btnDash As Button
    Friend WithEvents jarak As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents lblUnama As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnProfil As Button
    Friend WithEvents profil As FotoBulat
End Class
