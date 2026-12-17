Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Diagnostics
Imports System.Text
Imports System.Linq
Public Class UC_PerjalananSurat
    Private kapasitasTruk As Decimal = 0
    Private idPerjalananAktif As Integer = 0
    Private WithEvents dokumenCetak As New PrintDocument()
    Private Sub UC_PerjalananSurat_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvreservasi.AutoGenerateColumns = False
        dgvsurat.AutoGenerateColumns = False

        TampilkanTruk()
        TampilkanSopir()
        TampilkanReservasi()

        BersihkanSurat()
    End Sub
    Private Sub TampilkanTruk()
        Try
            BukaKoneksi()

            Dim dt As New DataTable

            Dim query As String =
                "SELECT id_truk, no_plat, kapasitas " &
                "FROM truk WHERE status_truk='Tersedia'"

            Using cmd As New MySqlCommand(query, Conn)
                Using da As New MySqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            cbtruk.DataSource = Nothing
            cbtruk.DataSource = dt
            cbtruk.DisplayMember = "no_plat"
            cbtruk.ValueMember = "id_truk"
            cbtruk.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan truk: " & ex.Message)
        End Try
    End Sub
    Private Sub TampilkanSopir()
        Try
            BukaKoneksi()

            Dim dt As New DataTable

            Dim query As String =
            "SELECT s.id_sopir, s.nama_sopir " &
            "FROM sopir s " &
            "WHERE NOT EXISTS (" &
            "SELECT 1 FROM perjalanan p " &
            "WHERE p.id_sopir = s.id_sopir " &
            "AND p.status_perjalanan IN ('Dijadwalkan', 'Dalam Perjalanan')" &
            ") " &
            "ORDER BY s.nama_sopir"

            Using cmd As New MySqlCommand(query, Conn)
                Using da As New MySqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            cbsopir.DataSource = Nothing
            cbsopir.DataSource = dt
            cbsopir.DisplayMember = "nama_sopir"
            cbsopir.ValueMember = "id_sopir"
            cbsopir.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan sopir: " & ex.Message)
        End Try
    End Sub
    Private Sub TampilkanReservasi()
        Try
            BukaKoneksi()

            dgvreservasi.Rows.Clear()

            Dim query As String =
                "SELECT r.id_reservasi, p.nama, " &
                "CONCAT(t.kota_asal, ' - ', t.kota_tujuan) AS rute, " &
                "r.berat_barang, r.jadwal_pengiriman " &
                "FROM reservasi r " &
                "JOIN pelanggan p ON r.id_pelanggan=p.id_pelanggan " &
                "JOIN tarif_pengiriman t ON r.id_tarif=t.id_tarif " &
                "JOIN pembayaran b ON r.id_reservasi=b.id_reservasi " &
                "WHERE b.status_pembayaran='Lunas' " &
                "AND r.id_perjalanan IS NULL " &
                "ORDER BY r.id_reservasi"

            Using cmd As New MySqlCommand(query, Conn)
                Using rd As MySqlDataReader = cmd.ExecuteReader()

                    While rd.Read()

                        Dim tanggal As String = "-"

                        If Not IsDBNull(rd("jadwal_pengiriman")) Then
                            tanggal = Convert.ToDateTime(
                                rd("jadwal_pengiriman")
                            ).ToString("dd-MM-yyyy")
                        End If

                        dgvreservasi.Rows.Add(
                            False,
                            rd("id_reservasi").ToString(),
                            rd("nama").ToString(),
                            rd("rute").ToString(),
                            Convert.ToDecimal(rd("berat_barang")),
                            tanggal
                        )
                    End While
                End Using
            End Using

            HitungMuatan()

        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan reservasi: " & ex.Message)
        End Try
    End Sub

    Private Sub cbtruk_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbtruk.SelectedIndexChanged
        If cbtruk.SelectedIndex < 0 OrElse
            cbtruk.SelectedValue Is Nothing OrElse
            TypeOf cbtruk.SelectedValue Is DataRowView Then

            kapasitasTruk = 0
            HitungMuatan()
            Return

        End If

        Try
            BukaKoneksi()

            Dim query As String =
                "SELECT kapasitas FROM truk WHERE id_truk=@id"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@id", cbtruk.SelectedValue)

                Dim hasil = cmd.ExecuteScalar()

                If hasil IsNot Nothing AndAlso Not IsDBNull(hasil) Then
                    kapasitasTruk = Convert.ToDecimal(hasil)
                End If
            End Using

            HitungMuatan()

        Catch ex As Exception
            MessageBox.Show("Gagal mengambil kapasitas truk: " & ex.Message)
        End Try
    End Sub
    Private Sub dgvreservasi_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles dgvreservasi.CurrentCellDirtyStateChanged
        If dgvreservasi.IsCurrentCellDirty Then
            dgvreservasi.CommitEdit(
                DataGridViewDataErrorContexts.Commit
            )
        End If
    End Sub
    Private Sub dgvreservasi_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles dgvreservasi.CellValueChanged
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = 0 Then
            HitungMuatan()
        End If
    End Sub
    Private Sub HitungMuatan()
        Dim total As Decimal = 0
        Dim daftarID As New List(Of String)

        For Each row As DataGridViewRow In dgvreservasi.Rows

            If Not row.IsNewRow AndAlso
                row.Cells("cb").Value IsNot Nothing AndAlso
                Convert.ToBoolean(row.Cells("cb").Value) Then

                total += Convert.ToDecimal(row.Cells("Berat1").Value)

                daftarID.Add(
                    row.Cells("ID1").Value.ToString()
                )

            End If

        Next

        Dim sisa As Decimal = kapasitasTruk - total

        muatan.Text = total.ToString("N0") &
            " kg dari " & kapasitasTruk.ToString("N0") & " kg"

        lblsisa.Text = "Sisa " &
            Math.Max(0, sisa).ToString("N0") & " kg"

        TampilkanIndikator(total, daftarID)
    End Sub
    Private Sub TampilkanIndikator(total As Decimal, daftarID As List(Of String))
        pnl.Controls.Clear()

        If kapasitasTruk <= 0 Then Return

        Dim lebarTotal As Integer =
            pnl.ClientSize.Width

        Dim lebarTerpakai As Integer =
            CInt(Math.Min(total / kapasitasTruk, 1D) * lebarTotal)

        Dim warna() As Color = {
            Color.FromArgb(255, 193, 7),
            Color.FromArgb(190, 30, 30),
            Color.FromArgb(40, 130, 90),
            Color.FromArgb(60, 110, 190)
        }

        Dim posisi As Integer = 0
        Dim indeks As Integer = 0

        For Each row As DataGridViewRow In dgvreservasi.Rows

            If Not row.IsNewRow AndAlso
                row.Cells("cb").Value IsNot Nothing AndAlso
                Convert.ToBoolean(row.Cells("cb").Value) Then

                Dim berat As Decimal =
                    Convert.ToDecimal(row.Cells("Berat1").Value)

                Dim lebar As Integer =
                    CInt((berat / kapasitasTruk) * lebarTotal)

                If posisi + lebar > lebarTerpakai Then
                    lebar = lebarTerpakai - posisi
                End If

                If lebar > 0 Then

                    Dim panelID As New Panel

                    panelID.BackColor =
                        warna(indeks Mod warna.Length)

                    panelID.Location = New Point(posisi, 0)

                    panelID.Size = New Size(
                        lebar, pnl.Height
                    )

                    panelID.BorderStyle = BorderStyle.FixedSingle

                    Dim lbl As New Label

                    lbl.Text = row.Cells("ID1").Value.ToString()
                    lbl.Dock = DockStyle.Fill
                    lbl.TextAlign = ContentAlignment.MiddleCenter
                    lbl.ForeColor = Color.Black
                    lbl.BackColor = Color.Transparent

                    panelID.Controls.Add(lbl)
                    pnl.Controls.Add(panelID)
                End If
                posisi += lebar
                indeks += 1
            End If
        Next
    End Sub
    Private Sub btnsimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        If cbtruk.SelectedIndex < 0 OrElse
            cbsopir.SelectedIndex < 0 Then

            MessageBox.Show("Pilih truk dan sopir terlebih dahulu.")
            Return

        End If

        Dim total As Decimal = 0
        Dim daftarID As New List(Of Integer)

        For Each row As DataGridViewRow In dgvreservasi.Rows

            If Not row.IsNewRow AndAlso
                row.Cells("cb").Value IsNot Nothing AndAlso
                Convert.ToBoolean(row.Cells("cb").Value) Then

                total += Convert.ToDecimal(row.Cells("Berat1").Value)

                daftarID.Add(
                    Convert.ToInt32(row.Cells("ID1").Value)
                )

            End If

        Next

        If daftarID.Count = 0 Then
            MessageBox.Show("Pilih minimal satu reservasi.")
            Return
        End If

        If total > kapasitasTruk Then
            MessageBox.Show("Total muatan melebihi kapasitas truk.")
            Return
        End If

        Try
            BukaKoneksi()

            Using trans As MySqlTransaction = Conn.BeginTransaction()

                Try

                    Dim queryPerjalanan As String =
                        "INSERT INTO perjalanan " &
                        "(id_truk, id_sopir, tanggal_berangkat, status_perjalanan) " &
                        "VALUES (@truk, @sopir, @tanggal, 'Dijadwalkan')"

                    Dim idBaru As Integer

                    Using cmd As New MySqlCommand(
                        queryPerjalanan, Conn, trans
                    )

                        cmd.Parameters.AddWithValue(
                            "@truk", cbtruk.SelectedValue
                        )

                        cmd.Parameters.AddWithValue(
                            "@sopir", cbsopir.SelectedValue
                        )

                        cmd.Parameters.AddWithValue(
                            "@tanggal",
                            AmbilJadwalPalingAwal(daftarID, trans)
                        )

                        cmd.ExecuteNonQuery()

                        idBaru = CInt(cmd.LastInsertedId)

                    End Using

                    For Each id As Integer In daftarID

                        Dim queryUpdate As String =
                            "UPDATE reservasi SET id_perjalanan=@perjalanan " &
                            "WHERE id_reservasi=@id AND id_perjalanan IS NULL"

                        Using cmd As New MySqlCommand(
                            queryUpdate, Conn, trans
                        )

                            cmd.Parameters.AddWithValue(
                                "@perjalanan", idBaru
                            )

                            cmd.Parameters.AddWithValue("@id", id)

                            If cmd.ExecuteNonQuery() <> 1 Then

                                Throw New Exception(
                                    "Reservasi ID " & id &
                                    " sudah digunakan pada perjalanan lain."
                                )

                            End If

                        End Using

                    Next
                    Dim queryTruk As String =
                        "UPDATE truk SET status_truk='Perjalanan' " &
                        "WHERE id_truk=@id AND status_truk='Tersedia'"

                    Using cmd As New MySqlCommand(
                        queryTruk, Conn, trans
                    )

                        cmd.Parameters.AddWithValue(
                            "@id", cbtruk.SelectedValue
                        )

                        If cmd.ExecuteNonQuery() <> 1 Then
                            Throw New Exception("Truk tidak lagi tersedia.")
                        End If

                    End Using

                    Dim nomorSurat As String =
                        "SJ-" & DateTime.Now.ToString("yyyyMMdd") &
                        "-" & idBaru.ToString("000")

                    Dim querySurat As String =
                        "INSERT INTO surat_jalan " &
                        "(id_perjalanan, nomor_surat, tanggal_dibuat, file_surat) " &
                        "VALUES (@perjalanan, @nomor, NOW(), '')"

                    Using cmd As New MySqlCommand(
                        querySurat, Conn, trans
                    )

                        cmd.Parameters.AddWithValue(
                            "@perjalanan", idBaru
                        )

                        cmd.Parameters.AddWithValue(
                            "@nomor", nomorSurat
                        )

                        cmd.ExecuteNonQuery()

                    End Using

                    trans.Commit()

                    idPerjalananAktif = idBaru

                    MessageBox.Show(
                        "Perjalanan dan surat jalan berhasil dibuat."
                    )

                    TampilkanReservasi()

                    TampilkanSuratJalan(idBaru)

                    TampilkanTruk()
                    TampilkanSopir()
                    cbtruk.SelectedIndex = -1
                    cbsopir.SelectedIndex = -1

                Catch
                    trans.Rollback()
                    Throw
                End Try

            End Using

        Catch ex As Exception
            MessageBox.Show(
                "Gagal menyimpan perjalanan: " & ex.Message
            )
        End Try
    End Sub

    Private Function AmbilJadwalPalingAwal(daftarID As List(Of Integer), trans As MySqlTransaction) As DateTime
        Dim tanggal As DateTime = DateTime.MaxValue

        For Each id As Integer In daftarID

            Dim query As String =
                "SELECT jadwal_pengiriman FROM reservasi " &
                "WHERE id_reservasi=@id"

            Using cmd As New MySqlCommand(query, Conn, trans)

                cmd.Parameters.AddWithValue("@id", id)

                Dim hasil = cmd.ExecuteScalar()

                If hasil IsNot Nothing AndAlso Not IsDBNull(hasil) Then

                    Dim tgl As DateTime =
                        Convert.ToDateTime(hasil)

                    If tgl < tanggal Then
                        tanggal = tgl
                    End If

                End If

            End Using
        Next

        If tanggal = DateTime.MaxValue Then
            Return DateTime.Now
        End If
        Return tanggal
    End Function
    Private Sub TampilkanSuratJalan(id As Integer)
        Try
            BukaKoneksi()

            idPerjalananAktif = id
            pnlsurat.Visible = True
            pnlsurat.BringToFront()
            Dim query As String =
                "SELECT sj.nomor_surat, t.no_plat, s.nama_sopir, " &
                "j.tanggal_berangkat " &
                "FROM surat_jalan sj " &
                "JOIN perjalanan j ON sj.id_perjalanan=j.id_perjalanan " &
                "JOIN truk t ON j.id_truk=t.id_truk " &
                "JOIN sopir s ON j.id_sopir=s.id_sopir " &
                "WHERE j.id_perjalanan=@id"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@id", id)

                Using rd As MySqlDataReader = cmd.ExecuteReader()

                    If rd.Read() Then

                        lblnosur.Text =
                            rd("nomor_surat").ToString()

                        txttruks.Text =
                            rd("no_plat").ToString()

                        txtsopir.Text =
                            rd("nama_sopir").ToString()

                        lbltglB.Text =
                            Convert.ToDateTime(
                                rd("tanggal_berangkat")
                            ).ToString("dd MMMM yyyy")

                    End If

                End Using

            End Using
            Dim queryDetail As String =
                "SELECT r.id_reservasi, p.nama, " &
                "CONCAT(t.kota_asal, ' - ', t.kota_tujuan) AS rute, " &
                "r.berat_barang " &
                "FROM reservasi r " &
                "JOIN pelanggan p ON r.id_pelanggan=p.id_pelanggan " &
                "JOIN tarif_pengiriman t ON r.id_tarif=t.id_tarif " &
                "WHERE r.id_perjalanan=@id"

            dgvsurat.Rows.Clear()

            Using cmd As New MySqlCommand(queryDetail, Conn)

                cmd.Parameters.AddWithValue("@id", id)

                Using rd As MySqlDataReader = cmd.ExecuteReader()

                    While rd.Read()

                        dgvsurat.Rows.Add(
                            rd("id_reservasi").ToString(),
                            rd("nama").ToString(),
                            rd("rute").ToString(),
                            rd("berat_barang").ToString()
                        )

                    End While

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show(
                "Gagal menampilkan surat jalan: " & ex.Message
            )
        End Try
    End Sub
    Private Sub BersihkanSurat()

        idPerjalananAktif = 0
        pnlsurat.Visible = False
        lblnosur.Text = "Belum ada surat"
        txttruks.Clear()
        txtsopir.Clear()
        lbltglB.Text = "-"

        dgvsurat.Rows.Clear()

    End Sub

    Private Sub btnbatal_Click(sender As Object, e As EventArgs) Handles btnbatal.Click
        cbtruk.SelectedIndex = -1
        cbsopir.SelectedIndex = -1

        For Each row As DataGridViewRow In dgvreservasi.Rows
            row.Cells("cb").Value = False
        Next

        BersihkanSurat()
        HitungMuatan()
    End Sub

    Private Sub btnkirim_Click(sender As Object, e As EventArgs) Handles btnkirim.Click
        If idPerjalananAktif = 0 Then

            MessageBox.Show(
                "Simpan perjalanan terlebih dahulu."
            )
            Return
        End If

        If dgvsurat.Rows.Count = 0 Then

            MessageBox.Show(
                "Tidak ada data reservasi dalam perjalanan."
            )

            Return

        End If

        Try
            BukaKoneksi()

            Dim nomorHP As String = ""

            Dim query As String =
                "SELECT s.no_telp " &
                "FROM perjalanan p " &
                "JOIN sopir s ON p.id_sopir=s.id_sopir " &
                "WHERE p.id_perjalanan=@id"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue(
                    "@id", idPerjalananAktif
                )

                Dim hasil = cmd.ExecuteScalar()

                If hasil IsNot Nothing AndAlso Not IsDBNull(hasil) Then
                    nomorHP = hasil.ToString()
                End If

            End Using

            If nomorHP = "" Then

                MessageBox.Show(
                    "Nomor telepon sopir tidak ditemukan."
                )

                Return

            End If

            nomorHP = New String(
                nomorHP.Where(Function(c) Char.IsDigit(c)).ToArray()
            )

            If nomorHP.StartsWith("0") Then

                nomorHP = "62" & nomorHP.Substring(1)

            ElseIf nomorHP.StartsWith("8") Then

                nomorHP = "62" & nomorHP

            End If
            Dim lokasiPDF As String = ""

            BukaKoneksi()

            Dim queryPDF As String =
                "SELECT file_surat FROM surat_jalan " &
                "WHERE id_perjalanan=@id"

            Using cmd As New MySqlCommand(queryPDF, Conn)
                cmd.Parameters.AddWithValue("@id", idPerjalananAktif)

                Dim hasil = cmd.ExecuteScalar()

                If hasil IsNot Nothing AndAlso Not IsDBNull(hasil) Then
                    lokasiPDF = hasil.ToString()
                End If
            End Using

            If lokasiPDF = "" OrElse Not IO.File.Exists(lokasiPDF) Then

                lokasiPDF = BuatPDFSuratJalan()

                If lokasiPDF = "" Then Return

                SimpanLokasiPDF(lokasiPDF)

            End If
            Dim pesan As New StringBuilder()

            pesan.AppendLine("*JR TRANSPORTASI*")
            pesan.AppendLine("*INFORMASI PERJALANAN DAN SURAT JALAN*")
            pesan.AppendLine()

            pesan.AppendLine("Halo, " & txtsopir.Text & ".")
            pesan.AppendLine(
                "Berikut informasi perjalanan yang telah ditugaskan kepada Anda:"
            )

            pesan.AppendLine()

            pesan.AppendLine(
                "*Nomor Surat Jalan:* " & lblnosur.Text
            )

            pesan.AppendLine(
                "*Nama Sopir:* " & txtsopir.Text
            )

            pesan.AppendLine(
                "*Nomor Polisi Truk:* " & txttruks.Text
            )

            pesan.AppendLine(
                "*Tanggal Keberangkatan:* " & lbltglB.Text
            )

            pesan.AppendLine()
            pesan.AppendLine("*Daftar Reservasi:*")

            Dim nomor As Integer = 1

            For Each row As DataGridViewRow In dgvsurat.Rows

                If Not row.IsNewRow Then

                    pesan.AppendLine(
                        nomor.ToString() & ". ID Reservasi: " &
                        row.Cells("ID").Value.ToString()
                    )

                    pesan.AppendLine(
                        "   Pelanggan: " &
                        row.Cells("Pelanggan").Value.ToString()
                    )

                    pesan.AppendLine(
                        "   Rute: " &
                        row.Cells("Rute").Value.ToString()
                    )

                    pesan.AppendLine(
                        "   Berat: " &
                        row.Cells("Berat").Value.ToString() & " kg"
                    )

                    pesan.AppendLine()

                    nomor += 1

                End If

            Next

            pesan.AppendLine(
                "Mohon periksa kembali informasi perjalanan dan daftar muatan."
            )

            pesan.AppendLine(
                "Harap datang ke garasi sesuai jadwal keberangkatan untuk persiapan perjalanan."
            )

            pesan.AppendLine()
            pesan.AppendLine("Terima kasih.")
            pesan.AppendLine("*JR TRANSPORTASI*")

            Dim url As String =
                "https://wa.me/" & nomorHP &
                "?text=" & Uri.EscapeDataString(pesan.ToString())

            Process.Start(
                New ProcessStartInfo(url) With {
                    .UseShellExecute = True
                }
            )
            Process.Start("explorer.exe", "/select,""" & lokasiPDF & """")

        Catch ex As Exception

            MessageBox.Show(
                "Gagal membuka WhatsApp: " & ex.Message
            )
        End Try
    End Sub

    Private Sub btncetak_Click(sender As Object, e As EventArgs) Handles btncetak.Click
        If idPerjalananAktif = 0 Then

            MessageBox.Show(
                "Simpan perjalanan terlebih dahulu."
            )

            Return

        End If

        If dgvsurat.Rows.Count = 0 Then

            MessageBox.Show(
                "Tidak ada data surat jalan."
            )

            Return

        End If

        Try

            dokumenCetak.DocumentName = lblnosur.Text
            dokumenCetak.DefaultPageSettings.Landscape = False

            Dim preview As New PrintPreviewDialog()

            preview.Document = dokumenCetak
            preview.WindowState = FormWindowState.Maximized

            preview.ShowDialog()

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menampilkan cetakan: " & ex.Message
            )

        End Try
    End Sub
    Private Sub dokumenCetak_PrintPage(sender As Object, e As PrintPageEventArgs) Handles dokumenCetak.PrintPage
        Dim g As Graphics = e.Graphics

        Using fontJudul As New Font("Arial", 18, FontStyle.Bold),
              fontSubjudul As New Font("Arial", 11, FontStyle.Bold),
              fontIsi As New Font("Arial", 10),
              fontKecil As New Font("Arial", 9)

            Dim hitam As Brush = Brushes.Black

            Dim x As Integer = 50
            Dim y As Integer = 45
            Dim lebar As Integer = 700

            g.DrawString(
                "JR TRANSPORTASI",
                fontJudul, hitam, x, y
            )

            y += 35

            g.DrawString(
                "SURAT JALAN",
                fontSubjudul, hitam, x, y
            )

            y += 25

            g.DrawLine(
                Pens.Black, x, y, x + lebar, y
            )

            y += 20

            g.DrawString(
                "Nomor Surat       : " & lblnosur.Text,
                fontIsi, hitam, x, y
            )

            y += 25

            g.DrawString(
                "Nama Sopir        : " & txtsopir.Text,
                fontIsi, hitam, x, y
            )

            y += 25

            g.DrawString(
                "Nomor Polisi Truk : " & txttruks.Text,
                fontIsi, hitam, x, y
            )

            y += 25

            g.DrawString(
                "Tanggal Berangkat : " & lbltglB.Text,
                fontIsi, hitam, x, y
            )

            y += 35

            g.DrawString(
                "DAFTAR RESERVASI DAN MUATAN",
                fontSubjudul, hitam, x, y
            )

            y += 30

            Dim kolom() As Integer = {
                x, x + 90, x + 230, x + 490
            }

            Dim lebarKolom() As Integer = {
                90, 140, 260, 100
            }

            Dim tinggi As Integer = 30

            Dim header() As String = {
                "ID", "Pelanggan", "Rute", "Berat"
            }

            For i As Integer = 0 To 3

                g.DrawRectangle(
                    Pens.Black,
                    kolom(i),
                    y,
                    lebarKolom(i),
                    tinggi
                )

                g.DrawString(
                    header(i),
                    fontSubjudul,
                    hitam,
                    kolom(i) + 5,
                    y + 7
                )

            Next

            y += tinggi

            For Each row As DataGridViewRow In dgvsurat.Rows

                If row.IsNewRow Then Continue For

                Dim nilai() As String = {
                    row.Cells("ID").Value.ToString(),
                    row.Cells("Pelanggan").Value.ToString(),
                    row.Cells("Rute").Value.ToString(),
                    row.Cells("Berat").Value.ToString() & " kg"
                }

                For i As Integer = 0 To 3

                    g.DrawRectangle(
                        Pens.Black,
                        kolom(i),
                        y,
                        lebarKolom(i),
                        tinggi
                    )

                    Dim area As New RectangleF(
                        kolom(i) + 5,
                        y + 5,
                        lebarKolom(i) - 10,
                        tinggi - 10
                    )

                    g.DrawString(
                        nilai(i),
                        fontKecil,
                        hitam,
                        area
                    )

                Next

                y += tinggi

            Next

            y += 35

            g.DrawLine(
                Pens.Black, x, y, x + lebar, y
            )

            y += 15

            g.DrawString(
                "Catatan:",
                fontSubjudul, hitam, x, y
            )

            y += 25

            g.DrawString(
                "1. Sopir wajib memeriksa kesesuaian data perjalanan dan muatan.",
                fontKecil, hitam, x, y
            )

            y += 20

            g.DrawString(
                "2. Surat jalan ini merupakan informasi penugasan perjalanan.",
                fontKecil, hitam, x, y
            )

            y += 20

            g.DrawString(
                "3. Simpan surat jalan sebagai acuan selama perjalanan.",
                fontKecil, hitam, x, y
            )

            g.DrawString(
                "JR TRANSPORTASI",
                fontSubjudul,
                hitam,
                x + 480,
                y + 50
            )

        End Using

        e.HasMorePages = False
    End Sub
    Private Function BuatPDFSuratJalan() As String
        Using dialog As New SaveFileDialog()
            dialog.Title = "Simpan Surat Jalan"
            dialog.Filter = "PDF Files (*.pdf)|*.pdf"
            dialog.FileName = lblnosur.Text & ".pdf"

            If dialog.ShowDialog() <> DialogResult.OK Then
                Return ""
            End If

            Try
                Dim printerPDF As String = "Microsoft Print to PDF"

                Dim tersedia As Boolean = False

                For Each nama As String In
                    System.Drawing.Printing.PrinterSettings.InstalledPrinters

                    If nama = printerPDF Then
                        tersedia = True
                        Exit For
                    End If
                Next

                If Not tersedia Then
                    MessageBox.Show("Microsoft Print to PDF tidak tersedia.")
                    Return ""
                End If

                dokumenCetak.PrinterSettings.PrinterName = printerPDF
                dokumenCetak.PrinterSettings.PrintToFile = True
                dokumenCetak.PrinterSettings.PrintFileName = dialog.FileName

                dokumenCetak.Print()

                Return dialog.FileName

            Catch ex As Exception
                MessageBox.Show("Gagal membuat PDF: " & ex.Message)
                Return ""
            End Try
        End Using
    End Function
    Private Sub SimpanLokasiPDF(lokasi As String)
        BukaKoneksi()

        Dim query As String =
            "UPDATE surat_jalan SET file_surat=@file " &
            "WHERE id_perjalanan=@id"

        Using cmd As New MySqlCommand(query, Conn)
            cmd.Parameters.AddWithValue("@file", lokasi)
            cmd.Parameters.AddWithValue("@id", idPerjalananAktif)
            cmd.ExecuteNonQuery()
        End Using

    End Sub
End Class