Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Drawing
Imports System.IO
Public Class UC_PembayaranA
    Private idPembayaranDipilih As String = ""
    Private tinggiDetail As Integer = 230
    Private Sub UC_PembayaranA_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dgvpembayaran.AutoGenerateColumns = False

        BersihkanDetail()
        TampilkanPembayaran()
    End Sub
    Private Sub AturTampilan()
        If pnldetail.Visible Then

            pnldetail.Height = tinggiDetail
            pnldetail.Left = dgvpembayaran.Left
            pnldetail.Width = Me.ClientSize.Width - pnldetail.Left - 20

            lbljudul.Left = pnldetail.Left
            lbljudul.Top = Me.ClientSize.Height - tinggiDetail - 45

            pnldetail.Top = lbljudul.Bottom + 5

            dgvpembayaran.Height = lbljudul.Top - dgvpembayaran.Top - 10
        Else
            dgvpembayaran.Height = Me.ClientSize.Height - dgvpembayaran.Top - 20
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
    Private Sub UC_PembayaranA_SizeChanged(sender As Object, e As EventArgs) Handles MyBase.SizeChanged
        AturTampilan()
    End Sub
    Private Sub TampilkanPembayaran(Optional keyword As String = "")
        Try
            BukaKoneksi()

            Dim query As String =
                "SELECT p.id_pembayaran, p.tanggal_pembayaran, " &
                "p.bukti_pembayaran, r.total_biaya, " &
                "p.catatan_penolakan, p.status_pembayaran " &
                "FROM pembayaran p " &
                "JOIN reservasi r ON p.id_reservasi = r.id_reservasi " &
                "JOIN pelanggan pl ON r.id_pelanggan = pl.id_pelanggan " &
                "WHERE CAST(p.id_pembayaran AS CHAR) LIKE @cari " &
                "OR pl.nama LIKE @cari " &
                "ORDER BY p.id_pembayaran DESC"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@cari", "%" & keyword & "%")

                Using reader As MySqlDataReader = cmd.ExecuteReader()

                    dgvpembayaran.Rows.Clear()

                    While reader.Read()

                        Dim index As Integer = dgvpembayaran.Rows.Add()

                        dgvpembayaran.Rows(index).Cells("ID").Value =
                            reader("id_pembayaran").ToString()

                        If Not IsDBNull(reader("tanggal_pembayaran")) Then

                            dgvpembayaran.Rows(index).Cells("TanggalPembayaran").Value =
                                Convert.ToDateTime(reader("tanggal_pembayaran")).ToString("dd-MM-yyyy")

                        Else

                            dgvpembayaran.Rows(index).Cells("TanggalPembayaran").Value = "-"

                        End If

                        dgvpembayaran.Rows(index).Cells("MetodePembayaran").Value =
                            "Transfer Bank"

                        If Not IsDBNull(reader("bukti_pembayaran")) AndAlso
                           reader("bukti_pembayaran").ToString() <> "" Then

                            dgvpembayaran.Rows(index).Cells("BuktiPembayaran").Value =
                                "Tersedia"

                        Else

                            dgvpembayaran.Rows(index).Cells("BuktiPembayaran").Value =
                                "Tidak ada"

                        End If

                        dgvpembayaran.Rows(index).Cells("Total").Value =
                            "Rp " & Convert.ToDecimal(reader("total_biaya")).ToString("N0")

                        dgvpembayaran.Rows(index).Cells("CatatanPenolakan").Value =
                            If(IsDBNull(reader("catatan_penolakan")),
                               "-",
                               reader("catatan_penolakan").ToString())

                        dgvpembayaran.Rows(index).Cells("Status").Value =
                            reader("status_pembayaran").ToString()

                    End While

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan pembayaran: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub txtcari_TextChanged(sender As Object, e As EventArgs) Handles txtcari.TextChanged

        TampilkanPembayaran(txtcari.Text.Trim())
    End Sub
    Private Sub dgvpembayaran_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvpembayaran.CellClick

        If e.RowIndex < 0 Then Return

        idPembayaranDipilih =
            dgvpembayaran.Rows(e.RowIndex).Cells("ID").Value.ToString()

        lbljudul.Text = "Detail Pembayaran"

        TampilkanDetailPanel()
        TampilkanDetailPembayaran(idPembayaranDipilih)

    End Sub
    Private Sub TampilkanDetailPembayaran(idPembayaran As String)

        Try
            BukaKoneksi()

            Dim query As String =
                "SELECT p.id_pembayaran, p.bukti_pembayaran, " &
                "p.status_pembayaran, p.catatan_penolakan, " &
                "r.total_biaya " &
                "FROM pembayaran p " &
                "JOIN reservasi r ON p.id_reservasi = r.id_reservasi " &
                "WHERE p.id_pembayaran = @id"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@id", idPembayaran)

                Using reader As MySqlDataReader = cmd.ExecuteReader()

                    If reader.Read() Then

                        Dim status As String =
                            reader("status_pembayaran").ToString()

                        Dim total As Decimal =
                            Convert.ToDecimal(reader("total_biaya"))

                        Dim lokasiBukti As String = ""

                        If Not IsDBNull(reader("bukti_pembayaran")) Then
                            lokasiBukti = reader("bukti_pembayaran").ToString()
                        End If

                        If status = "Ditolak" AndAlso
                           Not IsDBNull(reader("catatan_penolakan")) Then

                            txttolak.Text =
                                reader("catatan_penolakan").ToString()

                        Else

                            txttolak.Clear()

                        End If

                        lbltotal.Text =
                            "Rp " & total.ToString("N0")

                        btnsetuju.Enabled =
                            (status = "Menunggu Verifikasi")

                        btntolak.Enabled =
                            (status = "Menunggu Verifikasi")

                        reader.Close()

                        TampilkanBukti(lokasiBukti)

                    Else

                        BersihkanDetail()

                    End If

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan detail pembayaran: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub TampilkanBukti(namaFile As String)
        If picbukti.Image IsNot Nothing Then
            picbukti.Image.Dispose()
            picbukti.Image = Nothing
        End If

        If String.IsNullOrWhiteSpace(namaFile) Then
            Return
        End If

        Try
            Dim lokasiFile As String = namaFile

            If Not Path.IsPathRooted(lokasiFile) Then

                lokasiFile = Path.Combine(
                    Application.StartupPath,
                    "BuktiPembayaran",
                    namaFile
                )

            End If

            If File.Exists(lokasiFile) Then

                Using gambar As Image = Image.FromFile(lokasiFile)
                    picbukti.Image = New Bitmap(gambar)
                End Using

            End If

        Catch ex As Exception
            MessageBox.Show("Gagal membuka bukti pembayaran: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub btnsetuju_Click(sender As Object, e As EventArgs) Handles btnsetuju.Click
        If idPembayaranDipilih = "" Then
            MessageBox.Show("Pilih data pembayaran terlebih dahulu.")
            Return
        End If

        Dim hasil As DialogResult =
            MessageBox.Show(
                "Apakah kamu yakin ingin menandai pembayaran ini sebagai lunas?",
                "Konfirmasi Pembayaran",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If hasil <> DialogResult.Yes Then Return

        Try
            BukaKoneksi()

            Dim query As String =
                "UPDATE pembayaran SET " &
                "status_pembayaran = 'Lunas', " &
                "catatan_penolakan = NULL " &
                "WHERE id_pembayaran = @id " &
                "AND status_pembayaran = 'Menunggu Verifikasi'"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@id", idPembayaranDipilih)

                Dim hasilUpdate As Integer = cmd.ExecuteNonQuery()

                If hasilUpdate > 0 Then

                    MessageBox.Show(
                        "Pembayaran berhasil diverifikasi dan ditandai lunas.",
                        "Berhasil",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    )

                    TampilkanPembayaran(txtcari.Text.Trim())
                    BersihkanDetail()

                Else

                    MessageBox.Show("Pembayaran sudah diproses atau statusnya berubah.")

                    TampilkanPembayaran(txtcari.Text.Trim())
                    BersihkanDetail()

                End If

            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal memverifikasi pembayaran: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btntolak_Click(sender As Object, e As EventArgs) Handles btntolak.Click
        If idPembayaranDipilih = "" Then
            MessageBox.Show("Pilih data pembayaran terlebih dahulu.")
            Return
        End If

        If txttolak.Text.Trim() = "" Then

            MessageBox.Show(
                "Isi catatan penolakan terlebih dahulu.",
                "Peringatan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            txttolak.Focus()
            Return

        End If

        Dim hasil As DialogResult =
            MessageBox.Show(
                "Apakah kamu yakin ingin menolak pembayaran ini?",
                "Konfirmasi Penolakan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If hasil <> DialogResult.Yes Then Return

        Try
            BukaKoneksi()

            Dim query As String =
                "UPDATE pembayaran SET " &
                "status_pembayaran = 'Ditolak', " &
                "catatan_penolakan = @catatan " &
                "WHERE id_pembayaran = @id " &
                "AND status_pembayaran = 'Menunggu Verifikasi'"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@id", idPembayaranDipilih)
                cmd.Parameters.AddWithValue("@catatan", txttolak.Text.Trim())

                Dim hasilUpdate As Integer = cmd.ExecuteNonQuery()

                If hasilUpdate > 0 Then

                    MessageBox.Show(
                        "Pembayaran berhasil ditolak.",
                        "Berhasil",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    )

                    TampilkanPembayaran(txtcari.Text.Trim())
                    BersihkanDetail()

                Else

                    MessageBox.Show("Pembayaran sudah diproses atau statusnya berubah.")

                    TampilkanPembayaran(txtcari.Text.Trim())
                    BersihkanDetail()

                End If

            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal menolak pembayaran: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub BersihkanDetail()
        idPembayaranDipilih = ""

        lbltotal.Text = "Rp 0"

        txttolak.Clear()

        If picbukti.Image IsNot Nothing Then
            picbukti.Image.Dispose()
            picbukti.Image = Nothing
        End If

        btnsetuju.Enabled = False
        btntolak.Enabled = False

        SembunyikanDetailPanel()
    End Sub
End Class