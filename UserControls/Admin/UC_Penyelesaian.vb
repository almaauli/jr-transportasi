Imports MySql.Data.MySqlClient
Imports System.Globalization
Public Class UC_Penyelesaian
    Private idPerjalananDipilih As Integer = 0
    Private tinggiDetail As Integer = 230
    Private ReadOnly budayaIndonesia As CultureInfo =
        New CultureInfo("id-ID")
    Private Sub UC_Penyelesaian_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvpenyelesaian.AutoGenerateColumns = False

        pnldetail.Visible = False
        lbljudul.Visible = False

        cbstatus.Items.Clear()
        cbstatus.Items.Add("Dijadwalkan")
        cbstatus.Items.Add("Dalam Perjalanan")
        cbstatus.Items.Add("Selesai")

        cbfilter.Items.Clear()
        cbfilter.Items.Add("Semua Status")
        cbfilter.Items.Add("Dijadwalkan")
        cbfilter.Items.Add("Dalam Perjalanan")
        cbfilter.Items.Add("Selesai")
        cbfilter.SelectedIndex = 0

        dtselesai.Format = DateTimePickerFormat.Custom
        dtselesai.CustomFormat = "dddd, dd MMMM yyyy HH:mm:ss"
        dtselesai.Value = DateTime.Now
        dtselesai.Enabled = True

        BersihkanDetail()
        TampilkanData()
    End Sub
    Private Sub TampilkanData()
        Try
            BukaKoneksi()

            Dim query As String =
                "SELECT p.id_perjalanan, sj.nomor_surat, " &
                "GROUP_CONCAT(DISTINCT pl.nama SEPARATOR ', ') AS pelanggan, " &
                "GROUP_CONCAT(DISTINCT CONCAT(tar.kota_asal, ' - ', tar.kota_tujuan) SEPARATOR ', ') AS rute, " &
                "GROUP_CONCAT(DISTINCT r.jenis_barang SEPARATOR ', ') AS jenis_barang, " &
                "SUM(r.berat_barang) AS berat, " &
                "t.no_plat, s.nama_sopir, p.tanggal_berangkat, " &
                "p.status_perjalanan " &
                "FROM perjalanan p " &
                "LEFT JOIN surat_jalan sj ON p.id_perjalanan = sj.id_perjalanan " &
                "LEFT JOIN reservasi r ON p.id_perjalanan = r.id_perjalanan " &
                "LEFT JOIN pelanggan pl ON r.id_pelanggan = pl.id_pelanggan " &
                "LEFT JOIN tarif_pengiriman tar ON r.id_tarif = tar.id_tarif " &
                "LEFT JOIN truk t ON p.id_truk = t.id_truk " &
                "LEFT JOIN sopir s ON p.id_sopir = s.id_sopir "

            If cbfilter.SelectedIndex > 0 Then
                query &= "WHERE p.status_perjalanan = @status "
            End If

            query &=
                "GROUP BY p.id_perjalanan, sj.nomor_surat, t.no_plat, " &
                "s.nama_sopir, p.tanggal_berangkat, p.status_perjalanan " &
                "ORDER BY p.id_perjalanan DESC"

            Using cmd As New MySqlCommand(query, Conn)

                If cbfilter.SelectedIndex > 0 Then
                    cmd.Parameters.AddWithValue("@status", cbfilter.SelectedItem.ToString())
                End If

                Using dr As MySqlDataReader = cmd.ExecuteReader()

                    dgvpenyelesaian.Rows.Clear()

                    While dr.Read()
                        Dim baris As Integer = dgvpenyelesaian.Rows.Add()

                        With dgvpenyelesaian.Rows(baris)
                            .Cells("IdPerjalanan").Value = dr("id_perjalanan")
                            .Cells("NoSurat").Value = If(IsDBNull(dr("nomor_surat")), "-", dr("nomor_surat"))
                            .Cells("Pelanggan").Value = If(IsDBNull(dr("pelanggan")), "-", dr("pelanggan"))
                            .Cells("Rute").Value = If(IsDBNull(dr("rute")), "-", dr("rute"))
                            .Cells("JenisBarang").Value = If(IsDBNull(dr("jenis_barang")), "-", dr("jenis_barang"))
                            .Cells("Berat").Value = If(IsDBNull(dr("berat")), 0D, Convert.ToDecimal(dr("berat"))).ToString()
                            .Cells("Truk").Value = If(IsDBNull(dr("no_plat")), "-", dr("no_plat"))
                            .Cells("Sopir").Value = If(IsDBNull(dr("nama_sopir")), "-", dr("nama_sopir"))
                            .Cells("TanggalBerangkat").Value =
                                Convert.ToDateTime(dr("tanggal_berangkat")).ToString(
                                    "dd MMMM yyyy", budayaIndonesia)
                            .Cells("Status").Value = dr("status_perjalanan")
                        End With
                    End While
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data: " & ex.Message)
        End Try
    End Sub
    Private Sub cbfilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbfilter.SelectedIndexChanged
        TampilkanData()
    End Sub
    Private Sub dgvpenyelesaian_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvpenyelesaian.CellClick
        If e.RowIndex < 0 Then Return

        If dgvpenyelesaian.Columns(e.ColumnIndex).Name = "Aksi" Then
            TampilkanDetail(dgvpenyelesaian.Rows(e.RowIndex))
        End If
    End Sub
    Private Sub TampilkanDetail(row As DataGridViewRow)
        Try
            idPerjalananDipilih = Convert.ToInt32(row.Cells("IdPerjalanan").Value)

            lblnosurat.Text = row.Cells("NoSurat").Value.ToString()
            lblnama.Text = row.Cells("Pelanggan").Value.ToString()
            lblrute.Text = row.Cells("Rute").Value.ToString()
            lblbarangberat.Text = row.Cells("JenisBarang").Value.ToString() &
                                  " - " & row.Cells("Berat").Value.ToString() & " kg"
            lblnoplat.Text = row.Cells("Truk").Value.ToString()
            lblsopir.Text = row.Cells("Sopir").Value.ToString()

            cbstatus.SelectedItem = row.Cells("Status").Value.ToString()
            Dim statusSaatIni As String = row.Cells("Status").Value.ToString()

            If statusSaatIni = "Selesai" Then
                cbstatus.Enabled = False
                dtselesai.Enabled = False
                btnsimpan.Enabled = False
            Else
                cbstatus.Enabled = True
                dtselesai.Enabled = True
                btnsimpan.Enabled = True
            End If
            BukaKoneksi()

            Dim query As String =
                "SELECT tanggal_selesai FROM perjalanan " &
                "WHERE id_perjalanan = @id"

            Using cmd As New MySqlCommand(query, Conn)
                cmd.Parameters.AddWithValue("@id", idPerjalananDipilih)

                Dim hasil = cmd.ExecuteScalar()

                If hasil IsNot Nothing AndAlso Not IsDBNull(hasil) Then
                    dtselesai.Value = Convert.ToDateTime(hasil)
                Else
                    dtselesai.Value = DateTime.Now
                End If
            End Using

            dtselesai.Enabled = True

            pnldetail.Visible = True
            lbljudul.Visible = True

            pnldetail.BringToFront()
            lbljudul.BringToFront()

            AturTampilan()

        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan detail: " & ex.Message)
        End Try
    End Sub
    Private Sub btnsimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        If idPerjalananDipilih = 0 Then
            MessageBox.Show("Pilih data perjalanan terlebih dahulu.")
            Return
        End If

        If cbstatus.SelectedIndex = -1 Then
            MessageBox.Show("Pilih status perjalanan terlebih dahulu.")
            Return
        End If

        Dim statusBaru As String = cbstatus.SelectedItem.ToString()

        Try
            BukaKoneksi()

            Using trans As MySqlTransaction = Conn.BeginTransaction()
                Try
                    Dim statusLama As String = ""

                    Dim queryCek As String =
                        "SELECT status_perjalanan FROM perjalanan " &
                        "WHERE id_perjalanan = @id"

                    Using cmdCek As New MySqlCommand(queryCek, Conn, trans)
                        cmdCek.Parameters.AddWithValue("@id", idPerjalananDipilih)
                        statusLama = Convert.ToString(cmdCek.ExecuteScalar())
                    End Using

                    If statusLama = "Selesai" AndAlso statusBaru <> "Selesai" Then
                        MessageBox.Show("Perjalanan yang sudah selesai tidak dapat diubah kembali.")
                        trans.Rollback()
                        Return
                    End If
                    Dim tanggalSelesai As Object = DBNull.Value

                    If statusBaru = "Selesai" Then
                        tanggalSelesai = dtselesai.Value
                    End If

                    Dim queryUpdate As String =
                        "UPDATE perjalanan SET " &
                        "status_perjalanan = @status, " &
                        "tanggal_selesai = @tanggal " &
                        "WHERE id_perjalanan = @id"

                    Using cmdUpdate As New MySqlCommand(queryUpdate, Conn, trans)
                        cmdUpdate.Parameters.AddWithValue("@status", statusBaru)
                        cmdUpdate.Parameters.AddWithValue("@tanggal", tanggalSelesai)
                        cmdUpdate.Parameters.AddWithValue("@id", idPerjalananDipilih)
                        cmdUpdate.ExecuteNonQuery()
                    End Using

                    If statusBaru = "Selesai" Then

                        Dim queryTruk As String =
                            "UPDATE truk SET status_truk = 'Tersedia' " &
                            "WHERE id_truk = (" &
                            "SELECT id_truk FROM perjalanan " &
                            "WHERE id_perjalanan = @id)"

                        Using cmdTruk As New MySqlCommand(queryTruk, Conn, trans)
                            cmdTruk.Parameters.AddWithValue("@id", idPerjalananDipilih)
                            cmdTruk.ExecuteNonQuery()
                        End Using

                        Dim queryReservasi As String =
                            "UPDATE reservasi SET status_reservasi = 'Selesai' " &
                            "WHERE id_perjalanan = @id"

                        Using cmdReservasi As New MySqlCommand(queryReservasi, Conn, trans)
                            cmdReservasi.Parameters.AddWithValue("@id", idPerjalananDipilih)
                            cmdReservasi.ExecuteNonQuery()
                        End Using

                    End If

                    trans.Commit()

                    MessageBox.Show("Data perjalanan berhasil diperbarui.")

                    BersihkanDetail()
                    TampilkanData()

                Catch
                    trans.Rollback()
                    Throw
                End Try
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data: " & ex.Message)
        End Try
    End Sub
    Private Sub btnbatal_Click(sender As Object, e As EventArgs) Handles btnbatal.Click
        BersihkanDetail()
    End Sub
    Private Sub BersihkanDetail()
        idPerjalananDipilih = 0

        lblnosurat.Text = ""
        lblnama.Text = ""
        lblrute.Text = ""
        lblbarangberat.Text = ""
        lblnoplat.Text = ""
        lblsopir.Text = ""

        cbstatus.SelectedIndex = -1
        cbstatus.Enabled = True
        dtselesai.Enabled = True
        btnsimpan.Enabled = True
        dtselesai.Value = DateTime.Now
        dtselesai.Enabled = True

        pnldetail.Visible = False
        lbljudul.Visible = False

        AturTampilan()
    End Sub
    Private Sub AturTampilan()
        If pnldetail.Visible Then
            pnldetail.Height = tinggiDetail
            pnldetail.Left = dgvpenyelesaian.Left
            pnldetail.Width = Me.ClientSize.Width - pnldetail.Left - 20

            lbljudul.Left = pnldetail.Left
            lbljudul.Top = Me.ClientSize.Height - tinggiDetail - 45

            pnldetail.Top = lbljudul.Bottom + 5

            dgvpenyelesaian.Height =
                lbljudul.Top - dgvpenyelesaian.Top - 10
        Else
            dgvpenyelesaian.Height =
                Me.ClientSize.Height - dgvpenyelesaian.Top - 20
        End If
    End Sub
    Private Sub UC_Penyelesaian_SizeChanged(sender As Object, e As EventArgs) Handles MyBase.SizeChanged
        AturTampilan()
    End Sub
End Class