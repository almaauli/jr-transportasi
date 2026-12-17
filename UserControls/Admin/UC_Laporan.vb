Imports System.Data
Imports MySql.Data.MySqlClient
Imports System.Drawing
Imports System.Drawing.Printing
Public Class UC_Laporan
    Private WithEvents dokumenCetak As New PrintDocument
    Private halamanCetak As Integer = 0
    Private Sub UC_Laporan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtdari.Value = Date.Today
        dtsampai.Value = Date.Today
        dgvtindakan.AutoGenerateColumns = False

        TampilkanLaporan(False)
    End Sub
    Private Sub TampilkanLaporan(gunakanFilter As Boolean)
        Try
            BukaKoneksi()

            Dim dt As New DataTable

            Dim query As String =
                "SELECT " &
                "CONCAT(t.kota_asal, ' - ', t.kota_tujuan) AS Rute, " &
                "COUNT(r.id_reservasi) AS JumlahReservasi, " &
                "SUM(r.berat_barang) AS TotalBerat, " &
                "SUM(CASE WHEN pb.status_pembayaran='Lunas' " &
                "THEN r.total_biaya ELSE 0 END) AS TotalPendapatan " &
                "FROM reservasi r " &
                "JOIN tarif_pengiriman t ON r.id_tarif=t.id_tarif " &
                "LEFT JOIN pembayaran pb ON r.id_reservasi=pb.id_reservasi "

            If gunakanFilter Then
                query &= "WHERE DATE(r.tanggal_reservasi) " &
                         "BETWEEN @dari AND @sampai "
            End If

            query &= "GROUP BY t.kota_asal, t.kota_tujuan " &
                     "ORDER BY t.kota_asal, t.kota_tujuan"

            Using cmd As New MySqlCommand(query, Conn)

                If gunakanFilter Then
                    cmd.Parameters.AddWithValue(
                        "@dari", dtdari.Value.Date
                    )

                    cmd.Parameters.AddWithValue(
                        "@sampai", dtsampai.Value.Date
                    )
                End If

                Using da As New MySqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            dgvtindakan.Rows.Clear()

            For Each dr As DataRow In dt.Rows

                Dim indeks As Integer =
                    dgvtindakan.Rows.Add()

                With dgvtindakan.Rows(indeks)

                    .Cells("Rute").Value =
                        dr("Rute")

                    .Cells("JumlahReservasi").Value =
                        dr("JumlahReservasi")

                    .Cells("TotalBerat").Value =
                        Convert.ToDecimal(dr("TotalBerat")).ToString("#,##0") & " kg"

                    .Cells("TotalPendapatan").Value =
                        Convert.ToDecimal(dr("TotalPendapatan"))
                End With
            Next
            dgvtindakan.Columns("JumlahReservasi").
                DefaultCellStyle.Format = "N0"

            dgvtindakan.Columns("TotalBerat").DefaultCellStyle.Format = "#,##0"

            dgvtindakan.Columns("TotalPendapatan").
                DefaultCellStyle.Format = """Rp ""#,##0"

        Catch ex As Exception
            MessageBox.Show(
                "Gagal menampilkan laporan: " & ex.Message
            )
        End Try
    End Sub
    Private Sub btntampil_Click(sender As Object, e As EventArgs) Handles btntampil.Click
        If dtdari.Value.Date > dtsampai.Value.Date Then
            MessageBox.Show(
                "Tanggal awal tidak boleh melebihi tanggal akhir."
            )
            Return
        End If

        TampilkanLaporan(True)
    End Sub

    Private Sub btncetak_Click(sender As Object, e As EventArgs) Handles btncetak.Click
        If dgvtindakan.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada data laporan untuk dicetak.")
            Return
        End If

        Dim preview As New PrintPreviewDialog

        dokumenCetak.DefaultPageSettings.Landscape = True

        preview.Document = dokumenCetak
        preview.WindowState = FormWindowState.Maximized
        preview.ShowDialog()
    End Sub

    Private Sub dokumenCetak_PrintPage(sender As Object, e As PrintPageEventArgs) Handles dokumenCetak.PrintPage
        Dim fontJudul As New Font("Arial", 16, FontStyle.Bold)
        Dim fontIsi As New Font("Arial", 9)
        Dim fontHeader As New Font("Arial", 9, FontStyle.Bold)

        Dim x As Integer = 50
        Dim y As Integer = 50

        e.Graphics.DrawString(
            "LAPORAN PENGIRIMAN BARANG",
            fontJudul, Brushes.Black, x, y
        )

        y += 35

        e.Graphics.DrawString(
            "Periode: " &
            dtdari.Value.ToString("dd/MM/yyyy") &
            " - " &
            dtsampai.Value.ToString("dd/MM/yyyy"),
            fontIsi, Brushes.Black, x, y
        )

        y += 35

        Dim lebarKolom() As Integer = {300, 150, 150, 200}
        Dim judulKolom() As String = {
            "Rute", "Jumlah Reservasi",
            "Total Berat", "Total Pendapatan"
        }

        Dim posisiX As Integer = x

        For i As Integer = 0 To judulKolom.Length - 1

            e.Graphics.DrawString(
                judulKolom(i), fontHeader,
                Brushes.Black, posisiX, y
            )

            posisiX += lebarKolom(i)

        Next

        y += 25

        e.Graphics.DrawLine(
            Pens.Black, x, y, posisiX, y
        )

        y += 10

        For Each row As DataGridViewRow In dgvtindakan.Rows

            If row.IsNewRow Then Continue For

            posisiX = x

            For i As Integer = 0 To 3

                Dim nilai As String =
                    If(row.Cells(i).Value Is Nothing,
                       "", row.Cells(i).Value.ToString())

                e.Graphics.DrawString(
                    nilai, fontIsi,
                    Brushes.Black, posisiX, y
                )

                posisiX += lebarKolom(i)

            Next

            y += 25

        Next
        e.HasMorePages = False
    End Sub
End Class