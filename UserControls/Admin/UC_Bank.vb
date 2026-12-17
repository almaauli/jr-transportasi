Imports System.Drawing
Imports System.IO
Imports System.Data
Imports MySql.Data.MySqlClient
Public Class UC_Bank
    Private idRekeningDipilih As String = ""
    Private lokasiLogoDipilih As String = ""
    Private namaLogoLama As String = ""
    Private lebarForm As Integer = 380
    Private Function FolderLogo() As String
        Dim folder As String =
            Path.Combine(Application.StartupPath, "LogoBank")

        If Not Directory.Exists(folder) Then
            Directory.CreateDirectory(folder)
        End If
        Return folder
    End Function
    Private Sub UC_Bank_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvbank.AutoGenerateColumns = False
        dgvbank.RowTemplate.Height = 70
        dgvbank.Columns("Logo").Width = 90
        dgvbank.Columns("Logo").DefaultCellStyle.NullValue = Nothing

        cbstatus.Items.Clear()
        cbstatus.Items.Add("Aktif")
        cbstatus.Items.Add("Tidak Aktif")

        pnlform.Visible = False
        pnlform.Width = lebarForm

        AturLebarTabel()
        TampilkanRekening()
        BersihkanForm()
    End Sub

    Private Sub AturLebarTabel()
        If pnlform.Visible Then
            pnlform.Left =
                Me.ClientSize.Width - pnlform.Width - 20
            pnlform.Top = 35
            pnlform.Height =
                Me.ClientSize.Height - pnlform.Top - 35
            dgvbank.Width =
                pnlform.Left - dgvbank.Left - 10
        Else
            dgvbank.Width =
                Me.ClientSize.Width - dgvbank.Left - 10
        End If
        txtcari.Width =
            dgvbank.Width - btntambah.Width - 20
        btntambah.Left =
            txtcari.Left + txtcari.Width + 10
    End Sub
    Private Sub TampilkanForm()
        pnlform.Visible = True
        pnlform.BringToFront()

        AturLebarTabel()

        pnlform.Refresh()
        dgvbank.Refresh()
        txtcari.Refresh()
        btntambah.Refresh()
    End Sub
    Private Sub SembunyikanForm()
        pnlform.Visible = False

        AturLebarTabel()

        pnlform.Refresh()
        dgvbank.Refresh()
        txtcari.Refresh()
        btntambah.Refresh()
        Me.PerformLayout()
        Me.Refresh()
    End Sub

    Private Sub UC_Bank_SizeChanged(sender As Object, e As EventArgs) Handles MyBase.SizeChanged
        AturLebarTabel()
    End Sub

    Private Sub TampilkanRekening(Optional keyword As String = "")
        Try
            BukaKoneksi()

            Dim query As String =
                "SELECT id_rekening, nama_bank, nomor_rekening, " &
                "nama_pemilik, logo, status " &
                "FROM rekening " &
                "WHERE id_rekening LIKE @cari " &
                "OR nama_bank LIKE @cari " &
                "OR nomor_rekening LIKE @cari " &
                "OR nama_pemilik LIKE @cari " &
                "OR status LIKE @cari " &
                "ORDER BY id_rekening DESC"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue(
                    "@cari", "%" & keyword & "%"
                )

                Using reader As MySqlDataReader =
                    cmd.ExecuteReader()

                    dgvbank.Rows.Clear()

                    While reader.Read()

                        Dim index As Integer =
                            dgvbank.Rows.Add()

                        dgvbank.Rows(index).Cells("ID").Value =
                            reader("id_rekening").ToString()

                        dgvbank.Rows(index).Cells("NamaBank").Value =
                            reader("nama_bank").ToString()

                        dgvbank.Rows(index).Cells("NomorRekening").Value =
                            reader("nomor_rekening").ToString()

                        dgvbank.Rows(index).Cells("NamaPemilik").Value =
                            reader("nama_pemilik").ToString()

                        dgvbank.Rows(index).Cells("Status").Value =
                            reader("status").ToString()

                        Dim namaLogo As String = ""

                        If Not IsDBNull(reader("logo")) Then
                            namaLogo = reader("logo").ToString()
                        End If

                        Dim lokasi As String =
                            Path.Combine(FolderLogo(), namaLogo)

                        If namaLogo <> "" AndAlso File.Exists(lokasi) Then

                            Using gambar As Image = Image.FromFile(lokasi)

                                dgvbank.Rows(index).Cells("Logo").Value =
                                    New Bitmap(gambar)

                            End Using

                        Else

                            dgvbank.Rows(index).Cells("Logo").Value = Nothing

                        End If

                        dgvbank.Rows(index).Cells("Logo").Tag =
                            namaLogo
                    End While
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data rekening: " & ex.Message)
        Finally

            If Conn IsNot Nothing AndAlso
                Conn.State = ConnectionState.Open Then

                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub txtcari_TextChanged(sender As Object, e As EventArgs) Handles txtcari.TextChanged
        TampilkanRekening(txtcari.Text.Trim())
    End Sub
    Private Sub btntambah_Click(sender As Object, e As EventArgs) Handles btntambah.Click
        BersihkanForm()
        lbljudul.Text = "Tambah Rekening"

        TampilkanForm()
    End Sub
    Private Sub BersihkanForm()
        idRekeningDipilih = ""
        lokasiLogoDipilih = ""
        namaLogoLama = ""

        txtnama.Clear()
        txtnorek.Clear()
        txtpemilik.Clear()

        cbstatus.SelectedIndex = -1
        If piclogo.Image IsNot Nothing Then

            piclogo.Image.Dispose()
            piclogo.Image = Nothing
        End If
        lbljudul.Text = "Tambah Rekening"

        SembunyikanForm()
    End Sub
    Private Sub btnpilih_Click(sender As Object, e As EventArgs) Handles btnpilih.Click
        Using ofd As New OpenFileDialog()

            ofd.Filter =
                "File Gambar|*.jpg;*.jpeg;*.png;*.bmp"

            If ofd.ShowDialog() = DialogResult.OK Then

                lokasiLogoDipilih = ofd.FileName

                If piclogo.Image IsNot Nothing Then

                    piclogo.Image.Dispose()
                    piclogo.Image = Nothing
                End If
                Using gambar As Image =
                    Image.FromFile(lokasiLogoDipilih)

                    piclogo.Image = New Bitmap(gambar)
                End Using
            End If
        End Using
    End Sub
    Private Function SimpanLogo() As String
        If lokasiLogoDipilih = "" Then
            Return ""
        End If

        Dim namaFile As String =
            Guid.NewGuid().ToString() &
            Path.GetExtension(lokasiLogoDipilih)

        Dim tujuan As String =
            Path.Combine(FolderLogo(), namaFile)

        File.Copy(lokasiLogoDipilih, tujuan, True)
        Return namaFile
    End Function

    Private Sub btnsimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        If txtnama.Text.Trim() = "" OrElse
           txtnorek.Text.Trim() = "" OrElse
           txtpemilik.Text.Trim() = "" OrElse
           cbstatus.SelectedIndex = -1 Then

            MessageBox.Show("Semua data rekening harus diisi!")
            Return
        End If
        If idRekeningDipilih = "" AndAlso
           lokasiLogoDipilih = "" Then

            MessageBox.Show("Silakan pilih logo bank terlebih dahulu!")
            Return
        End If
        Try

            Dim namaFileLogo As String = ""

            If lokasiLogoDipilih <> "" Then

                namaFileLogo = SimpanLogo()

            End If

            If idRekeningDipilih <> "" AndAlso
               namaFileLogo = "" Then

                namaFileLogo = namaLogoLama

            End If

            BukaKoneksi()

            If idRekeningDipilih = "" Then

                Dim queryTambah As String =
                    "INSERT INTO rekening " &
                    "(nama_bank, nomor_rekening, nama_pemilik, logo, status) " &
                    "VALUES (@bank, @nomor, @pemilik, @logo, @status)"

                Using cmd As New MySqlCommand(queryTambah, Conn)

                    cmd.Parameters.AddWithValue(
                        "@bank", txtnama.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@nomor", txtnorek.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@pemilik", txtpemilik.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@logo", namaFileLogo
                    )

                    cmd.Parameters.AddWithValue(
                        "@status", cbstatus.Text
                    )

                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Data rekening berhasil ditambahkan!")
            Else

                Dim queryEdit As String =
                    "UPDATE rekening SET " &
                    "nama_bank = @bank, " &
                    "nomor_rekening = @nomor, " &
                    "nama_pemilik = @pemilik, " &
                    "logo = @logo, " &
                    "status = @status " &
                    "WHERE id_rekening = @id"

                Using cmd As New MySqlCommand(queryEdit, Conn)

                    cmd.Parameters.AddWithValue(
                        "@bank", txtnama.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@nomor", txtnorek.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@pemilik", txtpemilik.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@logo", namaFileLogo
                    )

                    cmd.Parameters.AddWithValue(
                        "@status", cbstatus.Text
                    )

                    cmd.Parameters.AddWithValue(
                        "@id", idRekeningDipilih
                    )

                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Data rekening berhasil diperbarui!")
            End If
            BersihkanForm()
            TampilkanRekening(txtcari.Text.Trim())

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menyimpan data rekening: " & ex.Message
            )
        Finally

            If Conn IsNot Nothing AndAlso
                Conn.State = ConnectionState.Open Then

                Conn.Close()
            End If
        End Try
    End Sub

    Private Sub btnbatal_Click(sender As Object, e As EventArgs) Handles btnbatal.Click
        BersihkanForm()
    End Sub

    Private Sub dgvbank_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvbank.CellContentClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

        Dim row As DataGridViewRow =
            dgvbank.Rows(e.RowIndex)

        Dim id As String =
            row.Cells("ID").Value.ToString()

        Dim namaKolom As String =
            dgvbank.Columns(e.ColumnIndex).Name

        If namaKolom = "Aksi" Then

            idRekeningDipilih = id

            txtnama.Text =
                row.Cells("NamaBank").Value.ToString()

            txtnorek.Text =
                row.Cells("NomorRekening").Value.ToString()

            txtpemilik.Text =
                row.Cells("NamaPemilik").Value.ToString()

            cbstatus.Text =
                row.Cells("Status").Value.ToString()

            lokasiLogoDipilih = ""
            namaLogoLama = ""

            If piclogo.Image IsNot Nothing Then

                piclogo.Image.Dispose()
                piclogo.Image = Nothing

            End If

            If row.Cells("Logo").Tag IsNot Nothing Then

                namaLogoLama =
                    row.Cells("Logo").Tag.ToString()

            End If

            Dim lokasi As String =
                Path.Combine(FolderLogo(), namaLogoLama)

            If namaLogoLama <> "" AndAlso
               File.Exists(lokasi) Then

                Using gambar As Image = Image.FromFile(lokasi)

                    piclogo.Image = New Bitmap(gambar)

                End Using

            End If

            lbljudul.Text = "Edit Rekening"

            TampilkanForm()

        ElseIf namaKolom = "Aksi2" Then

            HapusRekening(id)
        End If
    End Sub
    Private Sub HapusRekening(id As String)
        Dim konfirmasi As DialogResult =
            MessageBox.Show(
                "Apakah Anda yakin ingin menghapus rekening ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If konfirmasi <> DialogResult.Yes Then Return

        Try

            BukaKoneksi()

            Dim query As String =
                "DELETE FROM rekening WHERE id_rekening = @id"

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()

            End Using

            MessageBox.Show(
                "Data rekening berhasil dihapus!"
            )

            BersihkanForm()
            TampilkanRekening(txtcari.Text.Trim())

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menghapus data rekening: " & ex.Message
            )

        Finally

            If Conn IsNot Nothing AndAlso
                Conn.State = ConnectionState.Open Then

                Conn.Close()
            End If
        End Try
    End Sub
End Class