Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Globalization
Public Class UC_DashboardA
    Private Sub UC_DashboardA_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim budaya As New CultureInfo("id-ID")
        lblhari.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy", budaya)
        TampilkanDashboard()
    End Sub
    Private Sub TampilkanDashboard()
        Try
            BukaKoneksi()

            Dim queryReservasi As String =
                "SELECT COUNT(*) FROM reservasi " &
                "WHERE DATE(tanggal_reservasi) = CURDATE()"

            Using cmd As New MySqlCommand(queryReservasi, Conn)
                lbltotal.Text = cmd.ExecuteScalar().ToString()
            End Using

            Dim queryPeriksa As String =
                "SELECT COUNT(*) FROM reservasi " &
                "WHERE status_reservasi = 'menunggu pemeriksaan'"

            Using cmd As New MySqlCommand(queryPeriksa, Conn)
                lbljumperiksa.Text = cmd.ExecuteScalar().ToString()
            End Using

            Dim queryVerifikasi As String =
                "SELECT COUNT(*) FROM pembayaran " &
                "WHERE status_pembayaran = 'menunggu verifikasi'"

            Using cmd As New MySqlCommand(queryVerifikasi, Conn)
                lbljumverif.Text = cmd.ExecuteScalar().ToString()
            End Using

            Dim queryPerjalanan As String =
                "SELECT COUNT(*) FROM perjalanan " &
                "WHERE status_perjalanan = 'dalam perjalanan'"

            Using cmd As New MySqlCommand(queryPerjalanan, Conn)
                lbljumpengiriman.Text = cmd.ExecuteScalar().ToString()
            End Using

            Dim queryTruk As String =
                "SELECT COUNT(*) FROM truk"

            Using cmd As New MySqlCommand(queryTruk, Conn)
                lbljumarmada.Text = cmd.ExecuteScalar().ToString()
            End Using

            TampilkanPerluTindakan()

        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan dashboard: " & ex.Message)
        Finally
            If Conn IsNot Nothing AndAlso Conn.State = ConnectionState.Open Then
                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub TampilkanPerluTindakan()
        Dim query As String =
        "SELECT " &
        "r.id_reservasi AS ID, " &
        "p.nama AS Pelanggan, " &
        "CONCAT(t.kota_asal, ' - ', t.kota_tujuan) AS Rute, " &
        "r.berat_barang AS Berat, " &
        "r.total_biaya AS Total, " &
        "r.status_reservasi AS Status " &
        "FROM reservasi r " &
        "JOIN pelanggan p ON r.id_pelanggan = p.id_pelanggan " &
        "JOIN tarif_pengiriman t ON r.id_tarif = t.id_tarif " &
        "WHERE r.status_reservasi = 'menunggu pemeriksaan' "

        query &= "UNION ALL " &
        "SELECT " &
        "r.id_reservasi, " &
        "p.nama, " &
        "CONCAT(t.kota_asal, ' - ', t.kota_tujuan), " &
        "r.berat_barang, " &
        "r.total_biaya, " &
        "'Menunggu Verifikasi' " &
        "FROM reservasi r " &
        "JOIN pelanggan p ON r.id_pelanggan = p.id_pelanggan " &
        "JOIN tarif_pengiriman t ON r.id_tarif = t.id_tarif " &
        "JOIN pembayaran b ON r.id_reservasi = b.id_reservasi " &
        "WHERE b.status_pembayaran = 'menunggu verifikasi' "

        query &= "UNION ALL " &
        "SELECT " &
        "r.id_reservasi, " &
        "p.nama, " &
        "CONCAT(t.kota_asal, ' - ', t.kota_tujuan), " &
        "r.berat_barang, " &
        "r.total_biaya, " &
        "'Belum Dijadwalkan' " &
        "FROM reservasi r " &
        "JOIN pelanggan p ON r.id_pelanggan = p.id_pelanggan " &
        "JOIN tarif_pengiriman t ON r.id_tarif = t.id_tarif " &
        "JOIN perjalanan pj ON r.id_perjalanan = pj.id_perjalanan " &
        "WHERE pj.status_perjalanan = 'menunggu penugasan'"

        Using cmd As New MySqlCommand(query, Conn)
            Using adapter As New MySqlDataAdapter(cmd)

                Dim dt As New DataTable()
                adapter.Fill(dt)

                With dgvtindakan
                    .AutoGenerateColumns = False

                    .Columns(0).DataPropertyName = "ID"
                    .Columns(1).DataPropertyName = "Pelanggan"
                    .Columns(2).DataPropertyName = "Rute"
                    .Columns(3).DataPropertyName = "Berat"
                    .Columns(4).DataPropertyName = "Total"
                    .Columns(5).DataPropertyName = "Status"

                    .DataSource = dt
                End With
            End Using
        End Using
    End Sub
End Class