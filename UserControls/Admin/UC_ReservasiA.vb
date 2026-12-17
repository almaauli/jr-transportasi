Imports MySql.Data.MySqlClient
Imports System.Data

Public Class UC_ReservasiA
    Private idReservasiDipilih As String = ""
    Private tinggiDetail As Integer = 230
    Private Sub UC_ReservasiA_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvreservasi.AutoGenerateColumns = False

        BersihkanDetail()
        TampilkanReservasi()
    End Sub

    Private Sub AturTampilan()
        If pnldetail.Visible Then

            pnldetail.Height = tinggiDetail
            pnldetail.Left = dgvreservasi.Left
            pnldetail.Width = Me.ClientSize.Width - pnldetail.Left - 20
            lbljudul.Left = pnldetail.Left
            lbljudul.Top = Me.ClientSize.Height - tinggiDetail - 45
            pnldetail.Top = lbljudul.Bottom + 5
            dgvreservasi.Height = lbljudul.Top - dgvreservasi.Top - 10

        Else
            dgvreservasi.Height = Me.ClientSize.Height - dgvreservasi.Top - 20

        End If
    End Sub

    Private Sub TampilkanDetailPanel()
        pnldetail.Visible = True
        lbljudul.Visible = True

        pnldetail.BringToFront()
        lbljudul.BringToFront()

        AturTampilan()
    End Sub

    Private Sub SembunyikanDetailPanel()
        pnldetail.Visible = False
        lbljudul.Visible = False

        AturTampilan()
    End Sub

    Private Sub UC_ReservasiA_SizeChanged(sender As Object, e As EventArgs) Handles MyBase.SizeChanged
        AturTampilan()
    End Sub
    Private Sub TampilkanReservasi(Optional keyword As String = "")
        Try
            BukaKoneksi()

            Dim query As String =
                "SELECT r.id_reservasi, p.nama, " &
                "CONCAT(t.kota_asal, ' - ', t.kota_tujuan) AS rute, " &
                "r.jenis_barang, r.berat_barang, " &
                "r.jadwal_pengiriman, r.total_biaya, r.status_reservasi " &
                "FROM reservasi r " &
                "JOIN pelanggan p ON r.id_pelanggan = p.id_pelanggan " &
                "JOIN tarif_pengiriman t ON r.id_tarif = t.id_tarif " &
                "WHERE CAST(r.id_reservasi AS CHAR) LIKE @cari " &
                "OR p.nama LIKE @cari " &
                "ORDER BY r.id_reservasi DESC"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@cari", "%" & keyword & "%")

                Using reader As MySqlDataReader = cmd.ExecuteReader()

                    dgvreservasi.Rows.Clear()

                    While reader.Read()

                        Dim index As Integer = dgvreservasi.Rows.Add()

                        dgvreservasi.Rows(index).Cells("ID").Value =
                            reader("id_reservasi").ToString()

                        dgvreservasi.Rows(index).Cells("Pelanggan").Value =
                            reader("nama").ToString()

                        dgvreservasi.Rows(index).Cells("Rute").Value =
                            reader("rute").ToString()

                        dgvreservasi.Rows(index).Cells("JenisBarang").Value =
                            reader("jenis_barang").ToString()

                        dgvreservasi.Rows(index).Cells("Berat").Value =
                            Convert.ToDecimal(reader("berat_barang")).ToString("N0") & " kg"

                        dgvreservasi.Rows(index).Cells("JadwalPengiriman").Value =
                            Convert.ToDateTime(reader("jadwal_pengiriman")).ToString("dd-MM-yyyy")

                        dgvreservasi.Rows(index).Cells("Total").Value =
                            "Rp " & Convert.ToDecimal(reader("total_biaya")).ToString("N0")

                        dgvreservasi.Rows(index).Cells("Status").Value =
                            reader("status_reservasi").ToString()

                    End While
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data reservasi: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub txtcari_TextChanged(sender As Object, e As EventArgs) Handles txtcari.TextChanged
        TampilkanReservasi(txtcari.Text.Trim())
    End Sub

    Private Sub dgvreservasi_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvreservasi.CellClick
        If e.RowIndex < 0 Then Return

        idReservasiDipilih =
            dgvreservasi.Rows(e.RowIndex).Cells("ID").Value.ToString()

        lbljudul.Text = "Detail Reservasi"

        TampilkanDetailPanel()
        TampilkanDetailReservasi(idReservasiDipilih)
    End Sub

    Private Sub TampilkanDetailReservasi(idReservasi As String)
        Try
            BukaKoneksi()

            Dim query As String =
                "SELECT r.id_reservasi, p.nama, p.no_telp, " &
                "r.alamat_jemput, r.alamat_tujuan, r.jenis_barang, " &
                "r.berat_barang, r.jadwal_pengiriman, r.total_biaya, " &
                "r.status_reservasi, r.catatan_penolakan " &
                "FROM reservasi r " &
                "JOIN pelanggan p ON r.id_pelanggan = p.id_pelanggan " &
                "WHERE r.id_reservasi = @id"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@id", idReservasi)

                Using reader As MySqlDataReader = cmd.ExecuteReader()

                    If reader.Read() Then
                        lblnama.Text =
                            "Nama Pelanggan : " & reader("nama").ToString() &
                            " (" & reader("no_telp").ToString() & ")"

                        lblAJ.Text =
                            "Alamat Jemput : " & reader("alamat_jemput").ToString()

                        lblAT.Text =
                            "Alamat Tujuan : " & reader("alamat_tujuan").ToString()

                        lblbarang.Text =
                            "Barang : " & reader("jenis_barang").ToString() &
                            " (" & Convert.ToDecimal(reader("berat_barang")).ToString("N0") & " kg)"

                        Dim status As String = reader("status_reservasi").ToString()

                        If status = "Ditolak" AndAlso Not IsDBNull(reader("catatan_penolakan")) Then
                            txttolak.Text = reader("catatan_penolakan").ToString()
                        Else
                            txttolak.Clear()
                        End If

                        Dim berat As Decimal =
                            Convert.ToDecimal(reader("berat_barang"))

                        reader.Close()

                        TampilkanKetersediaanTruk(berat)

                        btnsetuju.Enabled = (status = "Menunggu Pemeriksaan")
                        btntolak.Enabled = (status = "Menunggu Pemeriksaan")

                    Else
                        BersihkanDetail()
                    End If

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan detail reservasi: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub TampilkanKetersediaanTruk(berat As Decimal)

        Try
            BukaKoneksi()

            Dim query As String =
                "SELECT COUNT(*) AS jumlah, MAX(kapasitas) AS kapasitas " &
                "FROM truk " &
                "WHERE status_truk = 'Tersedia' " &
                "AND kapasitas >= @berat"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@berat", berat)

                Using reader As MySqlDataReader = cmd.ExecuteReader()

                    If reader.Read() Then

                        Dim jumlah As Integer =
                            Convert.ToInt32(reader("jumlah"))

                        Dim kapasitas As Decimal = 0

                        If Not IsDBNull(reader("kapasitas")) Then
                            kapasitas = Convert.ToDecimal(reader("kapasitas"))
                        End If

                        lblunit.Text =
                            "Truk tersedia: " & jumlah & " unit"

                        If jumlah > 0 Then

                            lblberat.Text =
                                "Berat barang " & berat.ToString("N0") &
                                " kg dari kapasitas truk " &
                                kapasitas.ToString("N0") & " kg"

                        Else

                            lblberat.Text =
                                "Belum ada truk tersedia dengan kapasitas yang sesuai."

                        End If

                    End If

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal memeriksa ketersediaan truk: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub btnSetujui_Click(sender As Object, e As EventArgs) Handles btnsetuju.Click
        If idReservasiDipilih = "" Then
            MessageBox.Show("Pilih reservasi terlebih dahulu.")
            Return
        End If

        Dim hasil As DialogResult =
            MessageBox.Show("Apakah kamu yakin ingin menyetujui reservasi ini?",
                            "Konfirmasi Persetujuan",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question)

        If hasil <> DialogResult.Yes Then Return

        Try
            BukaKoneksi()

            Dim query As String =
                "UPDATE reservasi SET " &
                "status_reservasi = 'Disetujui', " &
                "catatan_penolakan = NULL " &
                "WHERE id_reservasi = @id " &
                "AND status_reservasi = 'Menunggu Pemeriksaan'"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@id", idReservasiDipilih)

                Dim hasilUpdate As Integer = cmd.ExecuteNonQuery()

                If hasilUpdate > 0 Then

                    MessageBox.Show("Reservasi berhasil disetujui.",
                                    "Berhasil",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information)

                    txtcari.Text = ""
                    TampilkanReservasi()
                    BersihkanDetail()

                Else

                    MessageBox.Show("Reservasi sudah diproses atau statusnya berubah.")
                    TampilkanReservasi(txtcari.Text.Trim())
                    BersihkanDetail()

                End If

            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal menyetujui reservasi: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub btntolak_Click(sender As Object, e As EventArgs) Handles btntolak.Click
        If idReservasiDipilih = "" Then
            MessageBox.Show("Pilih reservasi terlebih dahulu.")
            Return
        End If

        If txttolak.Text.Trim() = "" Then

            MessageBox.Show("Isi catatan penolakan terlebih dahulu.",
                            "Peringatan",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            txttolak.Focus()
            Return

        End If

        Dim hasil As DialogResult =
            MessageBox.Show("Apakah kamu yakin ingin menolak reservasi ini?",
                            "Konfirmasi Penolakan",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question)

        If hasil <> DialogResult.Yes Then Return

        Try
            BukaKoneksi()

            Dim query As String =
                "UPDATE reservasi SET " &
                "status_reservasi = 'Ditolak', " &
                "catatan_penolakan = @catatan " &
                "WHERE id_reservasi = @id " &
                "AND status_reservasi = 'Menunggu Pemeriksaan'"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@id", idReservasiDipilih)
                cmd.Parameters.AddWithValue("@catatan", txttolak.Text.Trim())

                Dim hasilUpdate As Integer = cmd.ExecuteNonQuery()

                If hasilUpdate > 0 Then

                    MessageBox.Show("Reservasi berhasil ditolak.",
                                    "Berhasil",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information)

                    txtcari.Text = ""
                    TampilkanReservasi()
                    BersihkanDetail()

                Else

                    MessageBox.Show("Reservasi sudah diproses atau statusnya berubah.")
                    TampilkanReservasi(txtcari.Text.Trim())
                    BersihkanDetail()

                End If

            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal menolak reservasi: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Private Sub BersihkanDetail()

        idReservasiDipilih = ""

        lblnama.Text = "Nama Pelanggan : -"
        lblAJ.Text = "Alamat Jemput : -"
        lblAT.Text = "Alamat Tujuan : -"
        lblbarang.Text = "Barang : -"

        lblunit.Text = "Truk tersedia pada tanggal pengiriman: -"
        lblberat.Text = "Muatan: -"

        txttolak.Clear()

        btnsetuju.Enabled = False
        btntolak.Enabled = False

        SembunyikanDetailPanel()
    End Sub
End Class