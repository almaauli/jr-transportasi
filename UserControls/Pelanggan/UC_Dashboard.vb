Imports MySql.Data.MySqlClient
Imports System.Data
Public Class UC_Dashboard
    Private Sub UC_Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim budaya As New Globalization.CultureInfo("id-ID")
        lblhari.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy", budaya)
        TampilkanRingkasan()
        IsiComboKota()
        TampilkanReservasiTerbaru()

        lbltotal.Text = "Rp 0"
    End Sub
    Private Sub TampilkanRingkasan()
        Try
            BukaKoneksi()

            If Conn.State <> ConnectionState.Open Then Exit Sub

            Dim queryBerjalan As String =
                "SELECT COUNT(*) FROM reservasi r " &
                "JOIN perjalanan pj ON r.id_perjalanan = pj.id_perjalanan " &
                "WHERE r.id_pelanggan = @id " &
                "AND pj.status_perjalanan = 'Dalam Perjalanan'"

            Using cmd As New MySqlCommand(queryBerjalan, Conn)
                cmd.Parameters.AddWithValue("@id", IdPelangganAktif)
                lblpengiriman.Text = cmd.ExecuteScalar().ToString()
            End Using

            Dim queryMenunggu As String =
                "SELECT COUNT(*) FROM reservasi " &
                "WHERE id_pelanggan = @id " &
                "AND status_reservasi = 'Menunggu Pemeriksaan'"

            Using cmd As New MySqlCommand(queryMenunggu, Conn)
                cmd.Parameters.AddWithValue("@id", IdPelangganAktif)
                lblresv.Text = cmd.ExecuteScalar().ToString()
            End Using

            Dim querySelesai As String =
                "SELECT COUNT(*) FROM reservasi r " &
                "JOIN perjalanan pj ON r.id_perjalanan = pj.id_perjalanan " &
                "WHERE r.id_pelanggan = @id " &
                "AND pj.status_perjalanan = 'Selesai'"

            Using cmd As New MySqlCommand(querySelesai, Conn)
                cmd.Parameters.AddWithValue("@id", IdPelangganAktif)
                lblselesai.Text = cmd.ExecuteScalar().ToString()
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan ringkasan: " & ex.Message)
        Finally
            If Conn IsNot Nothing AndAlso Conn.State = ConnectionState.Open Then
                Conn.Close()
            End If
        End Try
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

            cbasal.SelectedIndex = -1
            cbtujuan.SelectedIndex = -1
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

        If cbasal.Text = "" OrElse
           cbtujuan.Text = "" OrElse
           txtberat.Text.Trim() = "" Then

            lbltotal.Text = "Rp 0"
            Exit Sub

        End If

        Dim berat As Decimal

        If Not Decimal.TryParse(txtberat.Text, berat) OrElse berat <= 0 Then
            lbltotal.Text = "Rp 0"
            Exit Sub
        End If

        If cbasal.Text = cbtujuan.Text Then
            lbltotal.Text = "Rp 0"
            Exit Sub
        End If

        Try
            BukaKoneksi()

            If Conn.State <> ConnectionState.Open Then Exit Sub

            Dim query As String =
                "SELECT tarif_per_kg FROM tarif_pengiriman " &
                "WHERE kota_asal = @asal AND kota_tujuan = @tujuan"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@asal", cbasal.Text)
                cmd.Parameters.AddWithValue("@tujuan", cbtujuan.Text)

                Dim hasil = cmd.ExecuteScalar()

                If hasil IsNot Nothing AndAlso Not IsDBNull(hasil) Then

                    Dim tarif As Decimal = Convert.ToDecimal(hasil)
                    Dim total As Decimal = tarif * berat

                    lbltotal.Text = "Rp " & total.ToString("N0")

                Else
                    lbltotal.Text = "Tarif tidak tersedia"
                End If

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
        HitungTotalBiaya()
    End Sub
    Private Sub cbtujuan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbtujuan.SelectedIndexChanged
        HitungTotalBiaya()
    End Sub
    Private Sub txtBerat_TextChanged(sender As Object, e As EventArgs) Handles txtberat.TextChanged
        HitungTotalBiaya()
    End Sub
    Private Sub TampilkanReservasiTerbaru()
        Try
            BukaKoneksi()
            If Conn.State <> ConnectionState.Open Then Exit Sub

            Dim query As String =
                "SELECT r.id_reservasi AS ID, " &
                "CONCAT(t.kota_asal, ' - ', t.kota_tujuan) AS Rute, " &
                "r.total_biaya AS Total, " &
                "r.status_reservasi AS Status " &
                "FROM reservasi r " &
                "JOIN tarif_pengiriman t ON r.id_tarif = t.id_tarif " &
                "WHERE r.id_pelanggan = @id " &
                "ORDER BY r.id_reservasi DESC LIMIT 5"

            Dim tabel As New DataTable

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@id", IdPelangganAktif)

                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(tabel)
                End Using

            End Using

            dgvterbaru.DataSource = Nothing
            dgvterbaru.Rows.Clear()
            dgvterbaru.AutoGenerateColumns = False

            For Each baris As DataRow In tabel.Rows

                Dim index As Integer = dgvterbaru.Rows.Add()

                dgvterbaru.Rows(index).Cells("ID").Value = baris("ID")
                dgvterbaru.Rows(index).Cells("Rute").Value = baris("Rute")
                dgvterbaru.Rows(index).Cells("Total").Value = baris("Total")
                dgvterbaru.Rows(index).Cells("Status").Value = baris("Status")

            Next
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan reservasi: " & ex.Message)
        Finally
            If Conn IsNot Nothing AndAlso Conn.State = ConnectionState.Open Then
                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub btnlanjut_Click(sender As Object, e As EventArgs) Handles btnlanjut.Click
        If cbasal.Text = "" OrElse cbtujuan.Text = "" OrElse txtberat.Text.Trim() = "" Then
            MessageBox.Show("Lengkapi kota asal, kota tujuan, dan berat barang terlebih dahulu!")
            Exit Sub
        End If

        Dim berat As Decimal

        If Not Decimal.TryParse(txtberat.Text, berat) OrElse berat <= 0 Then
            MessageBox.Show("Berat barang harus lebih dari 0!")
            Exit Sub
        End If

        If cbasal.Text = cbtujuan.Text Then
            MessageBox.Show("Kota asal dan tujuan tidak boleh sama!")
            Exit Sub
        End If

        Dim uc As New UC_BuatReservasi()

        uc.AsalAwal = cbasal.Text
        uc.TujuanAwal = cbtujuan.Text
        uc.BeratAwal = txtberat.Text

        Dim formUtama As FormPelanggan = TryCast(Me.FindForm(), FormPelanggan)

        If formUtama IsNot Nothing Then
            formUtama.TampilkanUC(uc)
            formUtama.AktifkanMenuBuat()
            formUtama.Text = "Buat Reservasi"
        End If
    End Sub
End Class