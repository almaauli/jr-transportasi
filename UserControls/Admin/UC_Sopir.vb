Imports MySql.Data.MySqlClient
Imports System.Data

Public Class UC_Sopir

    Private idSopirDipilih As String = ""
    Private lebarForm As Integer = 380

    Private Sub UC_Sopir_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvsopir.AutoGenerateColumns = False
        pnlform.Width = lebarForm

        AturLebarTabel()
        TampilkanSopir()
        BersihkanForm()
    End Sub
    Private Sub AturLebarTabel()
        If pnlform.Visible Then
            pnlform.Left =
                Me.ClientSize.Width - pnlform.Width - 20
            pnlform.Top = 35
            pnlform.Height =
                Me.ClientSize.Height - pnlform.Top - 35
            dgvsopir.Width =
                pnlform.Left - dgvsopir.Left - 10
        Else
            dgvsopir.Width =
                Me.ClientSize.Width - dgvsopir.Left - 10
        End If
        txtcari.Width =
            dgvsopir.Width - btntambah.Width - 20

        btntambah.Left =
            txtcari.Left + txtcari.Width + 10
    End Sub
    Private Sub TampilkanForm()
        pnlform.Visible = True
        pnlform.BringToFront()

        AturLebarTabel()

        pnlform.Refresh()
        dgvsopir.Refresh()
        txtcari.Refresh()
        btntambah.Refresh()
    End Sub
    Private Sub SembunyikanForm()
        pnlform.Visible = False

        AturLebarTabel()

        pnlform.Refresh()
        dgvsopir.Refresh()
        txtcari.Refresh()
        btntambah.Refresh()
        btntambah.Refresh()

        Me.PerformLayout()
        Me.Refresh()
    End Sub
    Private Sub UC_Sopir_SizeChanged(sender As Object, e As EventArgs) Handles MyBase.SizeChanged
        AturLebarTabel()
    End Sub
    Private Sub TampilkanSopir(Optional kataKunci As String = "")
        Try
            BukaKoneksi()

            Dim query As String =
                "SELECT id_sopir, nama_sopir, no_telp, alamat " &
                "FROM sopir " &
                "WHERE id_sopir LIKE @cari " &
                "OR nama_sopir LIKE @cari " &
                "OR no_telp LIKE @cari " &
                "OR alamat LIKE @cari " &
                "ORDER BY id_sopir DESC"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue(
                    "@cari", "%" & kataKunci & "%"
                )

                Using reader As MySqlDataReader = cmd.ExecuteReader()

                    dgvsopir.Rows.Clear()

                    While reader.Read()

                        Dim index As Integer =
                            dgvsopir.Rows.Add()

                        dgvsopir.Rows(index).Cells("ID").Value =
                            reader("id_sopir").ToString()

                        dgvsopir.Rows(index).Cells("NamaSopir").Value =
                            reader("nama_sopir").ToString()

                        dgvsopir.Rows(index).Cells("NoTelp").Value =
                            reader("no_telp").ToString()

                        dgvsopir.Rows(index).Cells("Alamat").Value =
                            reader("alamat").ToString()
                    End While
                End Using
            End Using
        Catch ex As Exception

            MessageBox.Show(
                "Gagal menampilkan data sopir: " & ex.Message
            )

        Finally
            If Conn IsNot Nothing AndAlso
                Conn.State = ConnectionState.Open Then

                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub txtcari_TextChanged(sender As Object, e As EventArgs) Handles txtcari.TextChanged
        TampilkanSopir(txtcari.Text.Trim())
    End Sub
    Private Sub btntambah_Click(sender As Object, e As EventArgs) Handles btntambah.Click
        BersihkanForm()
        lbljudul.Text = "Tambah Sopir"
        TampilkanForm()
    End Sub
    Private Sub dgvsopir_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvsopir.CellContentClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

        Dim row As DataGridViewRow =
            dgvsopir.Rows(e.RowIndex)

        Dim id As String =
            row.Cells("ID").Value.ToString()

        Dim namaKolom As String =
            dgvsopir.Columns(e.ColumnIndex).Name

        If namaKolom = "Aksi" Then

            idSopirDipilih = id

            txtname.Text =
                row.Cells("NamaSopir").Value.ToString()

            txttelp.Text =
                row.Cells("NoTelp").Value.ToString()

            txtalamat.Text =
                row.Cells("Alamat").Value.ToString()

            lbljudul.Text = "Edit Sopir"

            TampilkanForm()

        ElseIf namaKolom = "Aksi2" Then

            HapusSopir(id)
        End If
    End Sub
    Private Sub btnsimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        If txtname.Text.Trim() = "" OrElse
           txttelp.Text.Trim() = "" OrElse
           txtalamat.Text.Trim() = "" Then

            MessageBox.Show(
                "Nama, nomor telepon, dan alamat wajib diisi."
            )

            Return
        End If
        Try
            BukaKoneksi()

            If idSopirDipilih = "" Then

                Dim queryTambah As String =
                    "INSERT INTO sopir " &
                    "(nama_sopir, no_telp, alamat) " &
                    "VALUES (@nama, @telp, @alamat)"

                Using cmd As New MySqlCommand(queryTambah, Conn)

                    cmd.Parameters.AddWithValue(
                        "@nama", txtname.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@telp", txttelp.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@alamat", txtalamat.Text.Trim()
                    )

                    cmd.ExecuteNonQuery()

                End Using

                MessageBox.Show(
                    "Data sopir berhasil ditambahkan."
                )

            Else

                Dim queryEdit As String =
                    "UPDATE sopir SET " &
                    "nama_sopir = @nama, " &
                    "no_telp = @telp, " &
                    "alamat = @alamat " &
                    "WHERE id_sopir = @id"

                Using cmd As New MySqlCommand(queryEdit, Conn)

                    cmd.Parameters.AddWithValue(
                        "@nama", txtname.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@telp", txttelp.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@alamat", txtalamat.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@id", idSopirDipilih
                    )

                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show(
                    "Data sopir berhasil diperbarui."
                )
            End If
            BersihkanForm()
            TampilkanSopir(txtcari.Text.Trim())

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menyimpan data sopir: " & ex.Message
            )

        Finally

            If Conn IsNot Nothing AndAlso
                Conn.State = ConnectionState.Open Then

                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub HapusSopir(id As String)

        Dim konfirmasi As DialogResult =
            MessageBox.Show(
                "Apakah kamu yakin ingin menghapus sopir ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If konfirmasi <> DialogResult.Yes Then Return

        Try
            BukaKoneksi()

            Dim queryCek As String =
                "SELECT COUNT(*) FROM perjalanan " &
                "WHERE id_sopir = @id"

            Using cmdCek As New MySqlCommand(queryCek, Conn)

                cmdCek.Parameters.AddWithValue("@id", id)

                If Convert.ToInt32(cmdCek.ExecuteScalar()) > 0 Then

                    MessageBox.Show(
                        "Sopir tidak dapat dihapus karena sudah terdaftar pada data perjalanan."
                    )

                    Return

                End If

            End Using

            Dim queryHapus As String =
                "DELETE FROM sopir WHERE id_sopir = @id"

            Using cmd As New MySqlCommand(queryHapus, Conn)

                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()

            End Using

            MessageBox.Show(
                "Data sopir berhasil dihapus."
            )

            BersihkanForm()
            TampilkanSopir(txtcari.Text.Trim())

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menghapus data: " & ex.Message
            )
        Finally

            If Conn IsNot Nothing AndAlso
                Conn.State = ConnectionState.Open Then

                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub BersihkanForm()
        idSopirDipilih = ""
        txtname.Clear()
        txttelp.Clear()
        txtalamat.Clear()

        lbljudul.Text = "Tambah Sopir"
        SembunyikanForm()
    End Sub
    Private Sub btnbatal_Click(sender As Object, e As EventArgs) Handles btnbatal.Click
        BersihkanForm()
    End Sub
End Class