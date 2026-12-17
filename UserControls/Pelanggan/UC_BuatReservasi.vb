Imports System.Diagnostics
Imports MySql.Data.MySqlClient
Imports System.Data
Public Class UC_BuatReservasi
    Public AsalAwal As String
    Public TujuanAwal As String
    Public BeratAwal As String
    Private idTarifAktif As Integer = 0
    Private totalBiaya As Decimal = 0
    Private Sub UC_BuatReservasi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        IsiComboKota()

        lbltotal.Text = "Rp 0"

        dtjadwal.MinDate = DateTime.Now
        If AsalAwal <> "" Then
            cbasal.SelectedItem = AsalAwal
        End If

        If TujuanAwal <> "" Then
            cbtujuan.SelectedItem = TujuanAwal
        End If

        If BeratAwal <> "" Then
            txtberat.Text = BeratAwal
        End If

        HitungTotalBiaya()
    End Sub
    Private Sub IsiComboKota()
        Try
            BukaKoneksi()

            If Conn.State <> ConnectionState.Open Then Exit Sub

            cbasal.Items.Clear()
            cbtujuan.Items.Clear()

            Dim query As String =
            "SELECT DISTINCT kota_asal FROM tarif_pengiriman ORDER BY kota_asal"

            Using cmd As New MySqlCommand(query, Conn)
                Using reader As MySqlDataReader = cmd.ExecuteReader()

                    While reader.Read()
                        cbasal.Items.Add(reader("kota_asal").ToString())
                    End While

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal mengambil data kota: " & ex.Message)

        Finally
            If Conn IsNot Nothing AndAlso Conn.State = ConnectionState.Open Then
                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub IsiKotaTujuan()
        cbtujuan.Items.Clear()
        cbtujuan.SelectedIndex = -1
        cbtujuan.Text = ""

        lbltotal.Text = "Rp 0"
        idTarifAktif = 0
        totalBiaya = 0
        If cbasal.Text = "" Then Exit Sub
        Try
            BukaKoneksi()
            If Conn.State <> ConnectionState.Open Then Exit Sub

            Dim query As String =
            "SELECT DISTINCT kota_tujuan FROM tarif_pengiriman " &
            "WHERE kota_asal = @asal ORDER BY kota_tujuan"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@asal", cbasal.Text)

                Using reader As MySqlDataReader = cmd.ExecuteReader()

                    While reader.Read()
                        cbtujuan.Items.Add(reader("kota_tujuan").ToString())
                    End While
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal mengambil kota tujuan: " & ex.Message)
        Finally
            If Conn IsNot Nothing AndAlso Conn.State = ConnectionState.Open Then
                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub HitungTotalBiaya()
        totalBiaya = 0
        idTarifAktif = 0

        If cbasal.Text = "" OrElse
           cbtujuan.Text = "" OrElse
           txtberat.Text.Trim() = "" Then

            lbltotal.Text = "Rp 0"
            Exit Sub

        End If

        If cbasal.Text = cbtujuan.Text Then
            lbltotal.Text = "Rute tidak valid"
            Exit Sub
        End If

        Dim berat As Decimal

        If Not Decimal.TryParse(txtberat.Text, berat) OrElse berat <= 0 Then
            lbltotal.Text = "Rp 0"
            Exit Sub
        End If
        Try
            BukaKoneksi()

            If Conn.State <> ConnectionState.Open Then Exit Sub

            Dim query As String =
                "SELECT id_tarif, tarif_per_kg FROM tarif_pengiriman " &
                "WHERE kota_asal = @asal AND kota_tujuan = @tujuan"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@asal", cbasal.Text)
                cmd.Parameters.AddWithValue("@tujuan", cbtujuan.Text)

                Using reader As MySqlDataReader = cmd.ExecuteReader()

                    If reader.Read() Then

                        idTarifAktif = Convert.ToInt32(reader("id_tarif"))

                        Dim tarif As Decimal =
                            Convert.ToDecimal(reader("tarif_per_kg"))

                        totalBiaya = tarif * berat

                        lbltotal.Text = "Rp " & totalBiaya.ToString("N0")
                    Else
                        lbltotal.Text = "Tarif tidak tersedia"
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal menghitung tarif: " & ex.Message)
        Finally
            If Conn IsNot Nothing AndAlso Conn.State = ConnectionState.Open Then
                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub cbasal_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbasal.SelectedIndexChanged
        IsiKotaTujuan()
    End Sub
    Private Sub cbtujuan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbtujuan.SelectedIndexChanged
        HitungTotalBiaya()
    End Sub
    Private Sub txtberat_TextChanged(sender As Object, e As EventArgs) Handles txtberat.TextChanged
        HitungTotalBiaya()
    End Sub
    Private Sub btnAjukan_Click(sender As Object, e As EventArgs) Handles btnajukan.Click
        If cbasal.Text = "" OrElse
           cbtujuan.Text = "" OrElse
           txtjemput.Text.Trim() = "" OrElse
           txttujuan.Text.Trim() = "" OrElse
           txtjb.Text.Trim() = "" OrElse
           txtberat.Text.Trim() = "" Then

            MessageBox.Show("Semua data harus diisi terlebih dahulu.",
                            "Peringatan",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim berat As Decimal

        If Not Decimal.TryParse(txtberat.Text, berat) OrElse berat <= 0 Then
            MessageBox.Show("Berat barang harus berupa angka lebih dari 0.")
            Exit Sub
        End If

        If cbasal.Text = cbtujuan.Text Then
            MessageBox.Show("Kota asal dan kota tujuan tidak boleh sama.")
            Exit Sub
        End If

        If dtjadwal.Value <= DateTime.Now Then
            MessageBox.Show("Jadwal pengiriman harus setelah waktu sekarang.")
            Exit Sub
        End If

        If IdPelangganAktif <= 0 Then
            MessageBox.Show("Data pelanggan tidak ditemukan. Silakan login kembali.")
            Exit Sub
        End If

        HitungTotalBiaya()

        If idTarifAktif <= 0 OrElse totalBiaya <= 0 Then
            MessageBox.Show("Tarif untuk rute tersebut tidak tersedia.")
            Exit Sub
        End If
        Dim konfirmasi As DialogResult =
            MessageBox.Show(
                "Apakah kamu yakin ingin mengajukan reservasi ini?",
                "Konfirmasi Reservasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If konfirmasi = DialogResult.No Then Exit Sub
        Try
            BukaKoneksi()

            If Conn.State <> ConnectionState.Open Then Exit Sub

            Dim query As String =
                "INSERT INTO reservasi " &
                "(id_pelanggan, id_tarif, alamat_jemput, alamat_tujuan, " &
                "jenis_barang, berat_barang, jadwal_pengiriman, total_biaya, status_reservasi) " &
                "VALUES " &
                "(@pelanggan, @tarif, @jemput, @tujuan, @jenis, @berat, @jadwal, @total, @status)"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@pelanggan", IdPelangganAktif)
                cmd.Parameters.AddWithValue("@tarif", idTarifAktif)
                cmd.Parameters.AddWithValue("@jemput", txtjemput.Text.Trim())
                cmd.Parameters.AddWithValue("@tujuan", txttujuan.Text.Trim())
                cmd.Parameters.AddWithValue("@jenis", txtjb.Text.Trim())
                cmd.Parameters.AddWithValue("@berat", berat)
                cmd.Parameters.AddWithValue("@jadwal", dtjadwal.Value)
                cmd.Parameters.AddWithValue("@total", totalBiaya)
                cmd.Parameters.AddWithValue("@status", "Menunggu Pemeriksaan")

                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show(
                "Reservasi berhasil diajukan! Silakan menunggu pemeriksaan dari admin.",
                "Reservasi Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            KosongkanForm()
        Catch ex As Exception
            MessageBox.Show("Gagal mengajukan reservasi: " & ex.Message)
        Finally
            If Conn IsNot Nothing AndAlso Conn.State = ConnectionState.Open Then
                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub KosongkanForm()
        cbtujuan.DataSource = Nothing
        cbtujuan.Items.Clear()
        cbtujuan.Text = ""
        cbtujuan.SelectedIndex = -1

        cbasal.SelectedIndex = -1
        cbasal.Text = ""

        txtjemput.Clear()
        txttujuan.Clear()
        txtjb.Clear()
        txtberat.Clear()

        dtjadwal.Value = DateTime.Now

        totalBiaya = 0
        idTarifAktif = 0
        lbltotal.Text = "Rp 0"
    End Sub
    Private Sub btnBtl_Click(sender As Object, e As EventArgs) Handles btnBtl.Click
        KosongkanForm()
    End Sub
    Private Sub lblhubungi_Click(sender As Object, e As EventArgs) Handles lblhubungi.Click
        Dim nomorAdmin As String = "6288985944934"

        Dim asal As String = cbasal.Text.Trim()
        Dim tujuan As String = cbtujuan.Text.Trim()
        Dim berat As String = txtberat.Text.Trim()

        Dim pesan As String =
        "Halo Admin JR Transportasi, saya ingin menanyakan ketersediaan rute pengiriman." &
        vbCrLf & vbCrLf &
        "Kota Asal: " & If(asal = "", "-", asal) & vbCrLf &
        "Kota Tujuan: " & If(tujuan = "", "-", tujuan) & vbCrLf &
        "Berat Barang: " & If(berat = "", "-", berat & " kg") &
        vbCrLf & vbCrLf &
        "Apakah rute tersebut dapat dilayani? Terima kasih."

        Dim url As String =
        "https://wa.me/" & nomorAdmin &
        "?text=" & Uri.EscapeDataString(pesan)

        Try
            Process.Start(New ProcessStartInfo With {
            .FileName = url,
            .UseShellExecute = True
        })

        Catch ex As Exception
            MessageBox.Show("Gagal membuka WhatsApp: " & ex.Message)
        End Try
    End Sub
End Class