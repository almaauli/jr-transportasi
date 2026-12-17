Imports System.Data
Imports MySql.Data.MySqlClient
Public Class UC_Truk
    Private idTrukDipilih As String = ""
    Private lebarForm As Integer = 380
    Private Sub UC_Truk_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvtruk.AutoGenerateColumns = False

        cbstatus.Items.Clear()
        cbstatus.Items.Add("Tersedia")
        cbstatus.Items.Add("Dalam Perawatan")
        cbstatus.Items.Add("Perjalanan")

        pnlform.Width = lebarForm

        AturLebarTabel()
        TampilkanTruk()
        BersihkanForm()
    End Sub
    Private Sub AturLebarTabel()
        If pnlform.Visible Then

            pnlform.Left =
                Me.ClientSize.Width - pnlform.Width - 20

            pnlform.Top = 35

            pnlform.Height =
                Me.ClientSize.Height - pnlform.Top - 35

            dgvtruk.Width =
                pnlform.Left - dgvtruk.Left - 10

        Else

            dgvtruk.Width =
                Me.ClientSize.Width - dgvtruk.Left - 10

        End If

        txtcari.Width =
            dgvtruk.Width - btntambah.Width - 20

        btntambah.Left =
            txtcari.Left + txtcari.Width + 10
    End Sub
    Private Sub TampilkanForm()
        pnlform.Visible = True
        pnlform.BringToFront()

        AturLebarTabel()

        pnlform.Refresh()
        dgvtruk.Refresh()
        txtcari.Refresh()
        btntambah.Refresh()
    End Sub
    Private Sub SembunyikanForm()

        pnlform.Visible = False

        AturLebarTabel()

        pnlform.Refresh()
        dgvtruk.Refresh()
        txtcari.Refresh()
        btntambah.Refresh()

        Me.PerformLayout()
        Me.Refresh()
    End Sub
    Private Sub UC_Truk_SizeChanged(sender As Object, e As EventArgs) Handles MyBase.SizeChanged
        AturLebarTabel()
    End Sub

    Private Sub TampilkanTruk(Optional kataKunci As String = "")
        Try
            BukaKoneksi()

            Dim query As String =
                "SELECT id_truk, no_plat, kapasitas, status_truk " &
                "FROM truk " &
                "WHERE id_truk LIKE @cari " &
                "OR no_plat LIKE @cari " &
                "OR kapasitas LIKE @cari " &
                "OR status_truk LIKE @cari " &
                "ORDER BY id_truk DESC"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue(
                    "@cari", "%" & kataKunci & "%"
                )

                Using reader As MySqlDataReader = cmd.ExecuteReader()

                    dgvtruk.Rows.Clear()

                    While reader.Read()

                        Dim index As Integer =
                            dgvtruk.Rows.Add()

                        dgvtruk.Rows(index).Cells("ID").Value =
                            reader("id_truk").ToString()

                        dgvtruk.Rows(index).Cells("NoPlat").Value =
                            reader("no_plat").ToString()

                        dgvtruk.Rows(index).Cells("Kapasitas").Value =
                            reader("kapasitas").ToString()

                        dgvtruk.Rows(index).Cells("Status").Value =
                            reader("status_truk").ToString()

                    End While

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menampilkan data truk: " & ex.Message
            )

        Finally

            If Conn IsNot Nothing AndAlso
                Conn.State = ConnectionState.Open Then

                Conn.Close()
            End If
        End Try
    End Sub

    Private Sub txtcari_TextChanged(sender As Object, e As EventArgs) Handles txtcari.TextChanged
        TampilkanTruk(txtcari.Text.Trim())
    End Sub
    Private Sub btntambah_Click(sender As Object, e As EventArgs) Handles btntambah.Click
        BersihkanForm()
        lbljudul.Text = "Tambah Truk"

        TampilkanForm()
    End Sub

    Private Sub dgvtruk_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvtruk.CellContentClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

        Dim row As DataGridViewRow =
            dgvtruk.Rows(e.RowIndex)

        Dim id As String =
            row.Cells("ID").Value.ToString()

        Dim namaKolom As String =
            dgvtruk.Columns(e.ColumnIndex).Name

        If namaKolom = "Aksi" Then

            idTrukDipilih = id

            txtplat.Text =
                row.Cells("NoPlat").Value.ToString()

            txtkapasitas.Text =
                row.Cells("Kapasitas").Value.ToString()

            cbstatus.Text =
                row.Cells("Status").Value.ToString()

            lbljudul.Text = "Edit Truk"

            TampilkanForm()

        ElseIf namaKolom = "Aksi2" Then

            HapusTruk(id)
        End If
    End Sub
    Private Sub btnsimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        If txtplat.Text.Trim() = "" OrElse
           txtkapasitas.Text.Trim() = "" Then

            MessageBox.Show(
                "Nomor plat dan kapasitas wajib diisi."
            )

            Return

        End If

        If cbstatus.SelectedIndex = -1 Then

            MessageBox.Show(
                "Silakan pilih status truk."
            )

            Return

        End If

        Dim kapasitasTruk As Decimal

        If Not Decimal.TryParse(
            txtkapasitas.Text.Trim(), kapasitasTruk
        ) OrElse kapasitasTruk <= 0 Then

            MessageBox.Show(
                "Kapasitas truk harus berupa angka lebih dari 0."
            )

            Return

        End If

        Try
            BukaKoneksi()

            If idTrukDipilih = "" Then

                Dim queryTambah As String =
                    "INSERT INTO truk " &
                    "(no_plat, kapasitas, status_truk) " &
                    "VALUES (@nopol, @kapasitas, @status)"

                Using cmd As New MySqlCommand(queryTambah, Conn)

                    cmd.Parameters.AddWithValue(
                        "@nopol", txtplat.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@kapasitas", kapasitasTruk
                    )

                    cmd.Parameters.AddWithValue(
                        "@status", cbstatus.Text
                    )

                    cmd.ExecuteNonQuery()

                End Using

                MessageBox.Show(
                    "Data truk berhasil ditambahkan."
                )

            Else

                Dim queryEdit As String =
                    "UPDATE truk SET " &
                    "no_plat = @nopol, " &
                    "kapasitas = @kapasitas, " &
                    "status_truk = @status " &
                    "WHERE id_truk = @id"

                Using cmd As New MySqlCommand(queryEdit, Conn)

                    cmd.Parameters.AddWithValue(
                        "@nopol", txtplat.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@kapasitas", kapasitasTruk
                    )

                    cmd.Parameters.AddWithValue(
                        "@status", cbstatus.Text
                    )

                    cmd.Parameters.AddWithValue(
                        "@id", idTrukDipilih
                    )

                    cmd.ExecuteNonQuery()

                End Using

                MessageBox.Show(
                    "Data truk berhasil diperbarui."
                )

            End If

            BersihkanForm()
            TampilkanTruk(txtcari.Text.Trim())

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menyimpan data truk: " & ex.Message
            )

        Finally

            If Conn IsNot Nothing AndAlso
                Conn.State = ConnectionState.Open Then

                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub HapusTruk(id As String)

        Dim konfirmasi As DialogResult =
            MessageBox.Show(
                "Apakah kamu yakin ingin menghapus truk ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If konfirmasi <> DialogResult.Yes Then Return

        Try
            BukaKoneksi()

            Dim queryCek As String =
                "SELECT COUNT(*) FROM perjalanan " &
                "WHERE id_truk = @id"

            Using cmdCek As New MySqlCommand(queryCek, Conn)

                cmdCek.Parameters.AddWithValue("@id", id)

                If Convert.ToInt32(cmdCek.ExecuteScalar()) > 0 Then

                    MessageBox.Show(
                        "Truk tidak dapat dihapus karena sudah terdaftar pada data perjalanan."
                    )

                    Return

                End If

            End Using

            Dim queryHapus As String =
                "DELETE FROM truk WHERE id_truk = @id"

            Using cmd As New MySqlCommand(queryHapus, Conn)

                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()

            End Using

            MessageBox.Show(
                "Data truk berhasil dihapus."
            )

            BersihkanForm()
            TampilkanTruk(txtcari.Text.Trim())

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menghapus data truk: " & ex.Message
            )

        Finally

            If Conn IsNot Nothing AndAlso
                Conn.State = ConnectionState.Open Then

                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub BersihkanForm()

        idTrukDipilih = ""

        txtplat.Clear()
        txtkapasitas.Clear()
        cbstatus.SelectedIndex = -1

        lbljudul.Text = "Tambah Truk"

        SembunyikanForm()
    End Sub

    Private Sub btnbatal_Click(sender As Object, e As EventArgs) Handles btnbatal.Click
        BersihkanForm()
    End Sub
End Class