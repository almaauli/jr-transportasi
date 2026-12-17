Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Public Class UC_Regis
    Public Event KembaliLogin As EventHandler
    Private Sub lblmasuk_Click(sender As Object, e As EventArgs) Handles lblmasuk.Click
        RaiseEvent KembaliLogin(Me, EventArgs.Empty)
    End Sub
    Private Function HashPassword(password As String) As String

        Dim salt(15) As Byte
        Using rng As RandomNumberGenerator = RandomNumberGenerator.Create()
            rng.GetBytes(salt)
        End Using

        Dim hash = Rfc2898DeriveBytes.Pbkdf2(
        password, salt, 100000,
        HashAlgorithmName.SHA256, 32)
        Return Convert.ToBase64String(salt) & ":" &
           Convert.ToBase64String(hash)
    End Function
    Private Sub btnDaftar_Click(sender As Object, e As EventArgs) Handles btnDaftar.Click
        Dim nama As String = txtnama.Text.Trim()
        Dim telp As String = txtwa.Text.Trim()
        Dim username As String = txtUname.Text.Trim()
        Dim password As String = txtpsw.Text
        Dim ulangiPassword As String = txtulang.Text
        If nama = "" OrElse telp = "" OrElse username = "" OrElse
           password = "" OrElse ulangiPassword = "" Then
            MessageBox.Show("Semua kolom wajib diisi!",
                            "Peringatan",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return
        End If
        If password <> ulangiPassword Then
            MessageBox.Show("Password dan ulangi password tidak sama!",
                            "Peringatan",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return
        End If

        Dim trans As MySqlTransaction = Nothing
        Try
            BukaKoneksi()
            If Conn Is Nothing OrElse Conn.State <> ConnectionState.Open Then
                MessageBox.Show("Database belum terhubung!")
                Return
            End If
            trans = Conn.BeginTransaction()

            Dim queryCek As String =
                "SELECT COUNT(*) FROM users WHERE username = @username"

            Using cmd As New MySqlCommand(queryCek, Conn, trans)
                cmd.Parameters.AddWithValue("@username", username)

                Dim jumlah As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                If jumlah > 0 Then
                    trans.Rollback()
                    trans = Nothing
                    MessageBox.Show("Username sudah digunakan!",
                                    "Peringatan",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning)
                    Return
                End If
            End Using

            Dim queryUser As String =
                "INSERT INTO users (username, password, role) " &
                "VALUES (@username, @password, 'pelanggan')"
            Using cmd As New MySqlCommand(queryUser, Conn, trans)
                cmd.Parameters.AddWithValue("@username", username)
                cmd.Parameters.AddWithValue("@password", HashPassword(password))
                cmd.ExecuteNonQuery()
            End Using

            Dim idUser As Integer
            Using cmd As New MySqlCommand("SELECT LAST_INSERT_ID()", Conn, trans)
                idUser = Convert.ToInt32(cmd.ExecuteScalar())
            End Using

            Dim queryPelanggan As String =
                "INSERT INTO pelanggan " &
                "(id_user, nama, no_telp, alamat, foto_profil) " &
                "VALUES (@id_user, @nama, @no_telp, NULL, NULL)"
            Using cmd As New MySqlCommand(queryPelanggan, Conn, trans)
                cmd.Parameters.AddWithValue("@id_user", idUser)
                cmd.Parameters.AddWithValue("@nama", nama)
                cmd.Parameters.AddWithValue("@no_telp", telp)
                cmd.ExecuteNonQuery()
            End Using
            trans.Commit()
            trans = Nothing
            MessageBox.Show("Registrasi berhasil! Silakan login.",
                            "Berhasil",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)
            txtnama.Clear()
            txtwa.Clear()
            txtUname.Clear()
            txtpsw.Clear()
            txtulang.Clear()
            RaiseEvent KembaliLogin(Me, EventArgs.Empty)
        Catch ex As MySqlException
            If trans IsNot Nothing Then
                Try
                    trans.Rollback()
                Catch
                End Try
            End If
            If ex.Number = 1062 Then
                MessageBox.Show("Username sudah digunakan!",
                                "Peringatan",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning)
            Else
                MessageBox.Show("Registrasi gagal: " & ex.Message,
                                "Kesalahan",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            If trans IsNot Nothing Then
                Try
                    trans.Rollback()
                Catch
                End Try
            End If
            MessageBox.Show("Registrasi gagal: " & ex.Message,
                            "Kesalahan",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        Finally
            If Conn IsNot Nothing AndAlso Conn.State = ConnectionState.Open Then
                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub btnBtl_Click(sender As Object, e As EventArgs) Handles btnBtl.Click
        txtnama.Clear()
        txtwa.Clear()
        txtUname.Clear()
        txtpsw.Clear()
        txtulang.Clear()
    End Sub
End Class