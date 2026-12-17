Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.IO
Imports System.Drawing
Public Class UC_PelangganA
    Private idPelangganDipilih As String = ""
    Private folderFoto As String =
        Path.Combine(Application.StartupPath, "FotoProfil")
    Private lebarTabelAwal As Integer
    Private lebarForm As Integer = 380

    Private Sub UC_PelangganA_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Directory.CreateDirectory(folderFoto)
        dgvpelanggan.AutoGenerateColumns = False
        dgvpelanggan.RowTemplate.Height = 70
        dgvpelanggan.Columns("FotoProfil").Width = 90
        dgvpelanggan.Columns("FotoProfil").DefaultCellStyle.NullValue = Nothing

        pnlform.Visible = False
        pnlform.Width = lebarForm

        AturLebarTabel()
        TampilkanPelanggan()
        BersihkanForm()
    End Sub
    Private Sub AturLebarTabel()
        If pnlform.Visible Then
            pnlform.Left =
            Me.ClientSize.Width - pnlform.Width - 20
            pnlform.Top = 35
            pnlform.Height =
            Me.ClientSize.Height - pnlform.Top - 35

            dgvpelanggan.Width =
            pnlform.Left - dgvpelanggan.Left - 10
        Else
            dgvpelanggan.Width =
            Me.ClientSize.Width - dgvpelanggan.Left - 10
        End If

        txtcari.Width =
        dgvpelanggan.Width - btncari.Width - 10
        btncari.Left =
        txtcari.Left + txtcari.Width + 10
    End Sub
    Private Sub TampilkanFormEdit()
        pnlform.Visible = True
        pnlform.BringToFront()

        AturLebarTabel()
    End Sub
    Private Sub SembunyikanFormEdit()
        pnlform.Visible = False

        AturLebarTabel()
    End Sub
    Private Sub UC_PelangganA_SizeChanged(sender As Object, e As EventArgs) Handles MyBase.SizeChanged
        AturLebarTabel()
    End Sub
    Private Sub TampilkanPelanggan(Optional kataKunci As String = "")
        Try
            BukaKoneksi()

            Dim query As String =
                "SELECT p.id_pelanggan, p.nama, u.username, " &
                "p.no_telp, p.alamat, p.foto_profil " &
                "FROM pelanggan p " &
                "JOIN users u ON p.id_user = u.id_user " &
                "WHERE p.id_pelanggan LIKE @cari " &
                "OR p.nama LIKE @cari " &
                "OR u.username LIKE @cari " &
                "OR p.no_telp LIKE @cari " &
                "ORDER BY p.id_pelanggan DESC"

            Using cmd As New MySqlCommand(query, Conn)
                cmd.Parameters.AddWithValue(
                    "@cari", "%" & kataKunci & "%")
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    dgvpelanggan.Rows.Clear()

                    While reader.Read()

                        Dim index As Integer =
                            dgvpelanggan.Rows.Add()

                        dgvpelanggan.Rows(index).Cells("ID").Value =
                            reader("id_pelanggan").ToString()

                        dgvpelanggan.Rows(index).Cells("Nama").Value =
                            reader("nama").ToString()

                        dgvpelanggan.Rows(index).Cells("Username").Value =
                            reader("username").ToString()

                        dgvpelanggan.Rows(index).Cells("NoTelp").Value =
                            reader("no_telp").ToString()

                        dgvpelanggan.Rows(index).Cells("Alamat").Value =
                            reader("alamat").ToString()

                        Dim namaFoto As String = ""
                        If Not IsDBNull(reader("foto_profil")) Then
                            namaFoto = reader("foto_profil").ToString()
                        End If

                        Dim lokasiFoto As String =
                            Path.Combine(folderFoto, namaFoto)
                        If namaFoto <> "" AndAlso File.Exists(lokasiFoto) Then
                            Using gambar As Image = Image.FromFile(lokasiFoto)
                                If Array.IndexOf(
                                    gambar.PropertyIdList, &H112
                                ) >= 0 Then

                                    Dim orientasi As Integer =
                                        CInt(gambar.GetPropertyItem(&H112).Value(0))

                                    Select Case orientasi
                                        Case 3
                                            gambar.RotateFlip(
                                                RotateFlipType.Rotate180FlipNone
                                            )
                                        Case 6
                                            gambar.RotateFlip(
                                                RotateFlipType.Rotate90FlipNone
                                            )
                                        Case 8
                                            gambar.RotateFlip(
                                                RotateFlipType.Rotate270FlipNone
                                            )
                                    End Select

                                End If
                                dgvpelanggan.Rows(index).
                                    Cells("FotoProfil").Value =
                                    New Bitmap(gambar)
                            End Using
                        Else
                            dgvpelanggan.Rows(index).
                                Cells("FotoProfil").Value = Nothing
                        End If
                    End While
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data pelanggan: " & ex.Message)
        Finally
            If Conn IsNot Nothing AndAlso
                Conn.State = ConnectionState.Open Then

                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub txtcari_TextChanged(sender As Object, e As EventArgs) Handles txtcari.TextChanged
        TampilkanPelanggan(txtcari.Text.Trim())
    End Sub
    Private Sub dgvpelanggan_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvpelanggan.CellContentClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

        Dim row As DataGridViewRow =
            dgvpelanggan.Rows(e.RowIndex)
        Dim id As String =
            row.Cells("ID").Value.ToString()
        Dim namaKolom As String =
            dgvpelanggan.Columns(e.ColumnIndex).Name

        If namaKolom = "Aksi" Then

            idPelangganDipilih = id
            txtname.Text =
               row.Cells("Nama").Value.ToString()
            txtuname.Text =
                row.Cells("Username").Value.ToString()
            txtnotelp.Text =
                row.Cells("NoTelp").Value.ToString()
            txtalamat.Text =
                row.Cells("Alamat").Value.ToString()

            TampilkanFormEdit()
        ElseIf namaKolom = "Aksi2" Then
            HapusPelanggan(id)
        End If
    End Sub
    Private Sub btnsimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        If idPelangganDipilih = "" Then
            MessageBox.Show("Pilih pelanggan yang ingin diedit terlebih dahulu.")
            Return
        End If
        If txtname.Text.Trim() = "" OrElse
           txtuname.Text.Trim() = "" OrElse
           txtnotelp.Text.Trim() = "" Then
            MessageBox.Show("Nama, username, dan nomor telepon wajib diisi.")
            Return
        End If

        Try
            BukaKoneksi()

            Dim queryCek As String =
                "SELECT COUNT(*) FROM users u " &
                "JOIN pelanggan p ON u.id_user = p.id_user " &
                "WHERE u.username = @username " &
                "AND p.id_pelanggan <> @id"

            Using cmdCek As New MySqlCommand(queryCek, Conn)

                cmdCek.Parameters.AddWithValue(
                    "@username", txtuname.Text.Trim()
                )

                cmdCek.Parameters.AddWithValue(
                    "@id", idPelangganDipilih
                )

                If Convert.ToInt32(cmdCek.ExecuteScalar()) > 0 Then

                    MessageBox.Show(
                        "Username sudah digunakan pelanggan lain."
                    )

                    Return

                End If

            End Using

            Using transaksi As MySqlTransaction =
                Conn.BeginTransaction()

                Try

                    Dim queryPelanggan As String =
                        "UPDATE pelanggan SET " &
                        "nama = @nama, " &
                        "no_telp = @telp, " &
                        "alamat = @alamat " &
                        "WHERE id_pelanggan = @id"

                    Using cmd As New MySqlCommand(
                        queryPelanggan, Conn, transaksi
                    )

                        cmd.Parameters.AddWithValue(
                            "@nama", txtname.Text.Trim()
                        )

                        cmd.Parameters.AddWithValue(
                            "@telp", txtnotelp.Text.Trim()
                        )

                        cmd.Parameters.AddWithValue(
                            "@alamat", txtalamat.Text.Trim()
                        )

                        cmd.Parameters.AddWithValue(
                            "@id", idPelangganDipilih
                        )

                        cmd.ExecuteNonQuery()
                    End Using

                    Dim queryUser As String =
                        "UPDATE users u " &
                        "JOIN pelanggan p ON u.id_user = p.id_user " &
                        "SET u.username = @username " &
                        "WHERE p.id_pelanggan = @id"

                    Using cmd As New MySqlCommand(
                        queryUser, Conn, transaksi
                    )

                        cmd.Parameters.AddWithValue(
                            "@username", txtuname.Text.Trim()
                        )

                        cmd.Parameters.AddWithValue(
                            "@id", idPelangganDipilih
                        )

                        cmd.ExecuteNonQuery()

                    End Using

                    transaksi.Commit()

                Catch
                    transaksi.Rollback()
                    Throw
                End Try
            End Using

            MessageBox.Show(
                "Data pelanggan berhasil diperbarui."
            )

            BersihkanForm()
            TampilkanPelanggan(txtcari.Text.Trim())

        Catch ex As Exception

            MessageBox.Show(
                "Gagal memperbarui data: " & ex.Message
            )

        Finally

            If Conn IsNot Nothing AndAlso
                Conn.State = ConnectionState.Open Then

                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub HapusPelanggan(id As String)

        Dim konfirmasi As DialogResult =
            MessageBox.Show(
                "Apakah kamu yakin ingin menghapus pelanggan ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

        If konfirmasi <> DialogResult.Yes Then Return

        Try
            BukaKoneksi()

            Dim queryCek As String =
                "SELECT COUNT(*) FROM reservasi " &
                "WHERE id_pelanggan = @id"

            Using cmdCek As New MySqlCommand(queryCek, Conn)

                cmdCek.Parameters.AddWithValue("@id", id)

                If Convert.ToInt32(cmdCek.ExecuteScalar()) > 0 Then
                    MessageBox.Show("Pelanggan tidak dapat dihapus karena sudah memiliki riwayat reservasi.")
                    Return
                End If
            End Using

            Using transaksi As MySqlTransaction =
                Conn.BeginTransaction()

                Try

                    Dim queryHapus As String =
                        "DELETE u, p FROM users u " &
                        "JOIN pelanggan p ON u.id_user = p.id_user " &
                        "WHERE p.id_pelanggan = @id"

                    Using cmd As New MySqlCommand(
                        queryHapus, Conn, transaksi
                    )

                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()

                    End Using

                    transaksi.Commit()

                Catch
                    transaksi.Rollback()
                    Throw
                End Try

            End Using

            MessageBox.Show("Data pelanggan berhasil dihapus.")

            BersihkanForm()
            TampilkanPelanggan(txtcari.Text.Trim())

        Catch ex As Exception
            MessageBox.Show("Gagal menghapus data: " & ex.Message)
        Finally

            If Conn IsNot Nothing AndAlso
                Conn.State = ConnectionState.Open Then

                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub BersihkanForm()

        idPelangganDipilih = ""

        txtname.Clear()
        txtuname.Clear()
        txtnotelp.Clear()
        txtalamat.Clear()

        SembunyikanFormEdit()
    End Sub
    Private Sub btnbatal_Click(sender As Object, e As EventArgs) Handles btnbatal.Click
        BersihkanForm()
    End Sub
End Class