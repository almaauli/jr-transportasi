
Public Class FormAdmin

    Private warnaMerah As Color = Color.FromArgb(185, 31, 32)
    Private warnaKuning As Color = Color.FromArgb(255, 212, 59)

    ' Menampilkan UserControl di panel konten
    Private Sub TampilkanUC(uc As UserControl)
        pKonten.Controls.Clear()
        uc.Dock = DockStyle.Fill
        pKonten.Controls.Add(uc)
    End Sub

    ' Mengatur warna seluruh tombol menu
    Private Sub AturWarnaMenu()
        Dim daftarTombol As Button() = {
            btnDash, btnmaster, btntransaksi, btnoperasional,
            btnpelanggan, btnsopir, btntruk, btntarif,
            btnbank, btnreserv, btnbayar, btnjalan, btnselesai, btnlapor
        }

        For Each btn As Button In daftarTombol
            btn.BackColor = warnaMerah
            btn.ForeColor = Color.White
        Next
    End Sub

    ' Menandai halaman yang sedang aktif
    Private Sub TandaiHalamanAktif(tombol As Button)
        tombol.BackColor = Color.White
        tombol.ForeColor = warnaMerah
    End Sub

    ' Menutup seluruh submenu
    Private Sub TutupSemuaSubmenu()
        subdatamaster.Visible = False
        subtransaksi.Visible = False
        suboperasional.Visible = False
    End Sub

    ' Mengatur menu induk yang sedang terbuka
    Private Sub AturMenuTerbuka(tombol As Button)
        tombol.ForeColor = warnaKuning
    End Sub

    ' Membuka submenu yang dipilih
    Private Sub BukaSubmenu(panel As Panel, tombol As Button)
        Dim buka As Boolean = Not panel.Visible

        TutupSemuaSubmenu()
        AturWarnaMenu()

        If buka Then
            panel.Visible = True
            AturMenuTerbuka(tombol)
        End If
    End Sub

    Private Sub FormAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.Manual
        Me.Bounds = Screen.FromControl(Me).WorkingArea

        btnKeluar.Dock = DockStyle.Bottom
        garis.Dock = DockStyle.Bottom

        TutupSemuaSubmenu()
        AturWarnaMenu()

        ' Menampilkan Dashboard pertama kali
        TampilkanUC(New UC_DashboardA())
        TandaiHalamanAktif(btnDash)

        Me.Text = "Dashboard Admin"
    End Sub

    ' Menu Dashboard
    Private Sub btnDash_Click(sender As Object, e As EventArgs) Handles btnDash.Click
        TutupSemuaSubmenu()
        AturWarnaMenu()

        TampilkanUC(New UC_DashboardA())
        TandaiHalamanAktif(btnDash)

        Me.Text = "Dashboard Admin"
    End Sub

    ' Menu induk dropdown
    Private Sub btnmaster_Click(sender As Object, e As EventArgs) Handles btnmaster.Click
        BukaSubmenu(subdatamaster, btnmaster)
    End Sub

    Private Sub btntransaksi_Click(sender As Object, e As EventArgs) Handles btntransaksi.Click
        BukaSubmenu(subtransaksi, btntransaksi)
    End Sub

    Private Sub btnoperasional_Click(sender As Object, e As EventArgs) Handles btnoperasional.Click
        BukaSubmenu(suboperasional, btnoperasional)
    End Sub

    Private Sub btnpelanggan_Click(sender As Object, e As EventArgs) Handles btnpelanggan.Click
        AturWarnaMenu()
        AturMenuTerbuka(btnmaster)
        TampilkanUC(New UC_PelangganA())
        TandaiHalamanAktif(btnpelanggan)

        Me.Text = "Data Pelanggan"
    End Sub

    Private Sub btnsopir_Click(sender As Object, e As EventArgs) Handles btnsopir.Click
        AturWarnaMenu()
        AturMenuTerbuka(btnmaster)
        TampilkanUC(New UC_Sopir())
        TandaiHalamanAktif(btnsopir)

        Me.Text = "Data Sopir"
    End Sub

    Private Sub btntruk_Click(sender As Object, e As EventArgs) Handles btntruk.Click
        AturWarnaMenu()
        AturMenuTerbuka(btnmaster)
        TampilkanUC(New UC_Truk())
        TandaiHalamanAktif(btntruk)

        Me.Text = "Data Truk"
    End Sub

    Private Sub btntarif_Click(sender As Object, e As EventArgs) Handles btntarif.Click
        AturWarnaMenu()
        AturMenuTerbuka(btnmaster)
        TampilkanUC(New UC_Tarif())
        TandaiHalamanAktif(btntarif)

        Me.Text = "Tarif Pengiriman"
    End Sub

    Private Sub btnbank_Click(sender As Object, e As EventArgs) Handles btnbank.Click
        AturWarnaMenu()
        AturMenuTerbuka(btnmaster)
        TampilkanUC(New UC_Bank())
        TandaiHalamanAktif(btnbank)

        Me.Text = "Pengaturan Bank"
    End Sub

    Private Sub btnreserv_Click(sender As Object, e As EventArgs) Handles btnreserv.Click
        AturWarnaMenu()
        AturMenuTerbuka(btntransaksi)
        TampilkanUC(New UC_ReservasiA())
        TandaiHalamanAktif(btnreserv)

        Me.Text = "Reservasi"
    End Sub

    Private Sub btnbayar_Click(sender As Object, e As EventArgs) Handles btnbayar.Click
        AturWarnaMenu()
        AturMenuTerbuka(btntransaksi)
        TampilkanUC(New UC_PembayaranA())
        TandaiHalamanAktif(btnbayar)

        Me.Text = "Pembayaran"
    End Sub

    Private Sub btnjalan_Click(sender As Object, e As EventArgs) Handles btnjalan.Click
        AturWarnaMenu()
        AturMenuTerbuka(btnoperasional)
        TampilkanUC(New UC_PerjalananSurat())
        TandaiHalamanAktif(btnjalan)

        Me.Text = "Perjalanan dan Surat"
    End Sub

    Private Sub btnselesai_Click(sender As Object, e As EventArgs) Handles btnselesai.Click
        AturWarnaMenu()
        AturMenuTerbuka(btnoperasional)
        TampilkanUC(New UC_Penyelesaian())
        TandaiHalamanAktif(btnselesai)

        Me.Text = "Penyelesaian"
    End Sub
    Private Sub btnlapor_Click(sender As Object, e As EventArgs) Handles btnlapor.Click
        AturWarnaMenu()
        AturMenuTerbuka(btnoperasional)
        TampilkanUC(New UC_Laporan())
        TandaiHalamanAktif(btnlapor)

        Me.Text = "Laporan"
    End Sub
    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Dim hasil = MessageBox.Show(
       "Apakah Anda yakin ingin logout?",
       "Konfirmasi Logout",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question
   )

        If hasil = DialogResult.Yes Then
            HapusSesi()

            Dim formLogin As New FormLoginRegis()
            formLogin.Show()

            Me.Close()
        End If
    End Sub
End Class
