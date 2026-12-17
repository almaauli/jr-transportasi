Imports System.Data
Imports MySql.Data.MySqlClient
Public Class UC_Tarif
    Private idTarifDipilih As String = ""
    Private lebarForm As Integer = 380

    Private Sub UC_Tarif_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvtarif.AutoGenerateColumns = False
        pnlform.Width = lebarForm

        AturLebarTabel()
        TampilkanTarif()
        BersihkanForm()
    End Sub
    Private Sub AturLebarTabel()
        If pnlform.Visible Then

            pnlform.Left =
                Me.ClientSize.Width - pnlform.Width - 20

            pnlform.Top = 35

            pnlform.Height =
                Me.ClientSize.Height - pnlform.Top - 35

            dgvtarif.Width =
                pnlform.Left - dgvtarif.Left - 10

        Else

            dgvtarif.Width =
                Me.ClientSize.Width - dgvtarif.Left - 10

        End If

        txtcari.Width =
            dgvtarif.Width - btntambah.Width - 20

        btntambah.Left =
            txtcari.Left + txtcari.Width + 10
    End Sub
    Private Sub TampilkanForm()
        pnlform.Visible = True
        pnlform.BringToFront()

        AturLebarTabel()

        pnlform.Refresh()
        dgvtarif.Refresh()
        txtcari.Refresh()
        btntambah.Refresh()
    End Sub
    Private Sub SembunyikanForm()
        pnlform.Visible = False

        AturLebarTabel()

        pnlform.Refresh()
        dgvtarif.Refresh()
        txtcari.Refresh()
        btntambah.Refresh()

        Me.PerformLayout()
        Me.Refresh()
    End Sub

    Private Sub UC_Tarif_SizeChanged(sender As Object, e As EventArgs) Handles MyBase.SizeChanged
        AturLebarTabel()
    End Sub
    Private Sub TampilkanTarif(Optional kataKunci As String = "")
        Try
            BukaKoneksi()

            Dim query As String =
                "SELECT id_tarif, kota_asal, kota_tujuan, tarif_per_kg " &
                "FROM tarif_pengiriman " &
                "WHERE id_tarif LIKE @cari " &
                "OR kota_asal LIKE @cari " &
                "OR kota_tujuan LIKE @cari " &
                "OR tarif_per_kg LIKE @cari " &
                "ORDER BY id_tarif DESC"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue(
                    "@cari", "%" & kataKunci & "%"
                )

                Using reader As MySqlDataReader =
                    cmd.ExecuteReader()

                    dgvtarif.Rows.Clear()

                    While reader.Read()

                        Dim index As Integer =
                            dgvtarif.Rows.Add()

                        dgvtarif.Rows(index).Cells("ID").Value =
                            reader("id_tarif").ToString()

                        dgvtarif.Rows(index).Cells("KotaAsal").Value =
                            reader("kota_asal").ToString()

                        dgvtarif.Rows(index).Cells("KotaTujuan").Value =
                            reader("kota_tujuan").ToString()

                        dgvtarif.Rows(index).Cells("TarifPerKg").Value =
                            reader("tarif_per_kg").ToString()

                    End While

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menampilkan data tarif: " & ex.Message
            )

        Finally

            If Conn IsNot Nothing AndAlso
                Conn.State = ConnectionState.Open Then

                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub txtcari_TextChanged(sender As Object, e As EventArgs) Handles txtcari.TextChanged
        TampilkanTarif(txtcari.Text.Trim())
    End Sub
    Private Sub btntambah_Click(sender As Object, e As EventArgs) Handles btntambah.Click
        BersihkanForm()
        lbljudul.Text = "Tambah Tarif"

        TampilkanForm()
    End Sub
    Private Sub dgvtarif_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvtarif.CellContentClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

        Dim row As DataGridViewRow =
            dgvtarif.Rows(e.RowIndex)

        Dim id As String =
            row.Cells("ID").Value.ToString()

        Dim namaKolom As String =
            dgvtarif.Columns(e.ColumnIndex).Name

        If namaKolom = "Aksi" Then

            idTarifDipilih = id

            txtkotaA.Text =
                row.Cells("KotaAsal").Value.ToString()

            txtkotaT.Text =
                row.Cells("KotaTujuan").Value.ToString()

            txttarif.Text =
                row.Cells("TarifPerKg").Value.ToString()

            lbljudul.Text = "Edit Tarif"

            TampilkanForm()

        ElseIf namaKolom = "Aksi2" Then

            HapusTarif(id)
        End If
    End Sub
    Private Sub btnsimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        If txtkotaA.Text.Trim() = "" OrElse
           txtkotaT.Text.Trim() = "" OrElse
           txttarif.Text.Trim() = "" Then

            MessageBox.Show(
                "Semua data tarif wajib diisi."
            )

            Return

        End If

        Dim tarifPerKg As Decimal

        If Not Decimal.TryParse(
            txttarif.Text.Trim(), tarifPerKg
        ) OrElse tarifPerKg <= 0 Then

            MessageBox.Show(
                "Tarif per kg harus berupa angka lebih dari 0."
            )

            Return

        End If

        Try
            BukaKoneksi()

            If idTarifDipilih = "" Then

                Dim queryTambah As String =
                    "INSERT INTO tarif_pengiriman " &
                    "(kota_asal, kota_tujuan, tarif_per_kg) " &
                    "VALUES (@asal, @tujuan, @tarif)"

                Using cmd As New MySqlCommand(queryTambah, Conn)

                    cmd.Parameters.AddWithValue(
                        "@asal", txtkotaA.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@tujuan", txtkotaT.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@tarif", tarifPerKg
                    )

                    cmd.ExecuteNonQuery()

                End Using

                MessageBox.Show(
                    "Data tarif berhasil ditambahkan."
                )

            Else

                Dim queryEdit As String =
                    "UPDATE tarif_pengiriman SET " &
                    "kota_asal = @asal, " &
                    "kota_tujuan = @tujuan, " &
                    "tarif_per_kg = @tarif " &
                    "WHERE id_tarif = @id"

                Using cmd As New MySqlCommand(queryEdit, Conn)

                    cmd.Parameters.AddWithValue(
                        "@asal", txtkotaA.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@tujuan", txtkotaT.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@tarif", tarifPerKg
                    )

                    cmd.Parameters.AddWithValue(
                        "@id", idTarifDipilih
                    )

                    cmd.ExecuteNonQuery()

                End Using

                MessageBox.Show(
                    "Data tarif berhasil diperbarui."
                )

            End If

            BersihkanForm()
            TampilkanTarif(txtcari.Text.Trim())

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menyimpan data tarif: " & ex.Message
            )

        Finally

            If Conn IsNot Nothing AndAlso
                Conn.State = ConnectionState.Open Then

                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub HapusTarif(id As String)
        Dim konfirmasi As DialogResult =
            MessageBox.Show(
                "Apakah kamu yakin ingin menghapus tarif ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If konfirmasi <> DialogResult.Yes Then Return

        Try
            BukaKoneksi()

            Dim queryCek As String =
                "SELECT COUNT(*) FROM reservasi " &
                "WHERE id_tarif = @id"

            Using cmdCek As New MySqlCommand(queryCek, Conn)

                cmdCek.Parameters.AddWithValue("@id", id)

                If Convert.ToInt32(cmdCek.ExecuteScalar()) > 0 Then

                    MessageBox.Show(
                        "Tarif tidak dapat dihapus karena sudah digunakan pada data reservasi."
                    )

                    Return

                End If

            End Using

            Dim queryHapus As String =
                "DELETE FROM tarif_pengiriman " &
                "WHERE id_tarif = @id"

            Using cmd As New MySqlCommand(queryHapus, Conn)

                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()

            End Using

            MessageBox.Show(
                "Data tarif berhasil dihapus."
            )

            BersihkanForm()
            TampilkanTarif(txtcari.Text.Trim())

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menghapus data tarif: " & ex.Message
            )

        Finally

            If Conn IsNot Nothing AndAlso
                Conn.State = ConnectionState.Open Then

                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub BersihkanForm()
        idTarifDipilih = ""

        txtkotaA.Clear()
        txtkotaT.Clear()
        txttarif.Clear()

        lbljudul.Text = "Tambah Tarif"

        SembunyikanForm()
    End Sub
    Private Sub btnbatal_Click(sender As Object, e As EventArgs) Handles btnbatal.Click
        BersihkanForm()
    End Sub
End Class