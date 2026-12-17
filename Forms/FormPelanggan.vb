Imports MySql.Data.MySqlClient
Imports System.IO

Public Class FormPelanggan

    Public Sub TampilkanUC(uc As UserControl)
        pKonten.Controls.Clear()
        uc.Dock = DockStyle.Fill
        pKonten.Controls.Add(uc)

    End Sub
    Public Sub AktifkanMenuBuat()
        AturTombolAktif(btnBuat)
        Me.Text = "Buat Reservasi"
    End Sub
    Private Sub AturTombolAktif(tombolAktif As Button)

        btnDash.BackColor = Color.FromArgb(187, 32, 37)
        btnDash.ForeColor = Color.White

        btnBuat.BackColor = Color.FromArgb(187, 32, 37)
        btnBuat.ForeColor = Color.White

        btnRes.BackColor = Color.FromArgb(187, 32, 37)
        btnRes.ForeColor = Color.White

        btnPembayaran.BackColor = Color.FromArgb(187, 32, 37)
        btnPembayaran.ForeColor = Color.White

        btnProfil.BackColor = Color.FromArgb(187, 32, 37)
        btnProfil.ForeColor = Color.White

        tombolAktif.BackColor = Color.White
        tombolAktif.ForeColor = Color.FromArgb(187, 32, 37)

    End Sub


    Public Sub TampilkanProfilPelanggan()

        Try
            BukaKoneksi()

            Dim query As String =
            "SELECT p.id_pelanggan, p.foto_profil, u.username " &
            "FROM pelanggan p " &
            "JOIN users u ON p.id_user = u.id_user " &
            "WHERE p.id_user = @id_user"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@id_user", IdUserAktif)

                Using reader As MySqlDataReader = cmd.ExecuteReader()

                    If reader.Read() Then

                        IdPelangganAktif =
                        Convert.ToInt32(reader("id_pelanggan"))

                        lblUnama.Text =
                        reader("username").ToString()

                        If profil.Image IsNot Nothing Then
                            profil.Image.Dispose()
                            profil.Image = Nothing
                        End If

                        If Not IsDBNull(reader("foto_profil")) Then

                            Dim namaFoto As String =
                            reader("foto_profil").ToString()

                            If namaFoto <> "" Then

                                ' Lokasi folder FotoProfil
                                Dim folderFoto As String =
                                Path.Combine(Application.StartupPath, "FotoProfil")

                                Dim lokasiFoto As String =
                                Path.Combine(folderFoto, namaFoto)

                                If File.Exists(lokasiFoto) Then

                                    Using gambar As Image = Image.FromFile(lokasiFoto)

                                        If Array.IndexOf(gambar.PropertyIdList, &H112) >= 0 Then

                                            Dim orientasi =
                                            gambar.GetPropertyItem(&H112).Value(0)

                                            Select Case orientasi
                                                Case 3
                                                    gambar.RotateFlip(RotateFlipType.Rotate180FlipNone)

                                                Case 6
                                                    gambar.RotateFlip(RotateFlipType.Rotate90FlipNone)

                                                Case 8
                                                    gambar.RotateFlip(RotateFlipType.Rotate270FlipNone)
                                            End Select

                                        End If

                                        profil.Image = New Bitmap(gambar)

                                    End Using

                                End If

                            End If

                        End If

                    Else
                        MessageBox.Show("Data pelanggan tidak ditemukan!")
                    End If

                End Using
            End Using

        Catch ex As Exception

            MessageBox.Show("Gagal mengambil data pelanggan: " & ex.Message)

        Finally

            If Conn IsNot Nothing AndAlso Conn.State = ConnectionState.Open Then
                Conn.Close()
            End If

        End Try

    End Sub


    Private Sub FormPelanggan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.Manual
        Me.Bounds = Screen.FromControl(Me).WorkingArea
        btnKeluar.Dock = DockStyle.Bottom
        garis.Dock = DockStyle.Bottom

        TampilkanProfilPelanggan()

        Dim dashboard As New UC_Dashboard()
        TampilkanUC(dashboard)
        AturTombolAktif(btnDash)
        Me.Text = "Dashboard"
    End Sub

    Private Sub btnDash_Click(sender As Object, e As EventArgs) Handles btnDash.Click

        Dim dashboard As New UC_Dashboard()
        TampilkanUC(dashboard)
        AturTombolAktif(btnDash)
        Me.Text = "Dashboard"
    End Sub

    Private Sub btnBuat_Click(sender As Object, e As EventArgs) Handles btnBuat.Click

        Dim reservasi As New UC_BuatReservasi()
        TampilkanUC(reservasi)
        AturTombolAktif(btnBuat)
        Me.Text = "Buat Reservasi"
    End Sub

    Private Sub btnRes_Click(sender As Object, e As EventArgs) Handles btnRes.Click

        Dim reservasiSaya As New UC_ReservasiSaya()
        TampilkanUC(reservasiSaya)
        AturTombolAktif(btnRes)
        Me.Text = "Reservasi Saya"
    End Sub

    Private Sub btnPembayaran_Click(sender As Object, e As EventArgs) Handles btnPembayaran.Click

        Dim bayar As New UC_Pembayaran()
        TampilkanUC(bayar)
        AturTombolAktif(btnPembayaran)
        Me.Text = "Pembayaran"
    End Sub

    Private Sub btnProfil_Click(sender As Object, e As EventArgs) Handles btnProfil.Click

        Dim profil As New UC_Profil()
        TampilkanUC(profil)
        AturTombolAktif(btnProfil)
        Me.Text = "Profil"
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