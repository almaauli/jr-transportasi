Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Public Class UC_Login
    Public Event BukaRegistrasi As EventHandler
    Private Sub UC_Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtpw.UseSystemPasswordChar = False
        txtpw.PasswordChar = "*"c

        Dim formUtama As Form = Me.FindForm()
        If formUtama IsNot Nothing Then
            formUtama.AcceptButton = btnMasuk
        End If
    End Sub
    Private Sub lbldaftar_Click(sender As Object, e As EventArgs) Handles lbldaftar.Click
        RaiseEvent BukaRegistrasi(Me, EventArgs.Empty)
    End Sub
    Private Sub cbPw_CheckedChanged(sender As Object, e As EventArgs) Handles cbPw.CheckedChanged
        If cbPw.Checked Then
            txtpw.PasswordChar = ControlChars.NullChar
        Else
            txtpw.PasswordChar = "*"c
        End If
    End Sub
    Private Function VerifikasiPassword(password As String, passwordHash As String) As Boolean
        Dim bagian() As String = passwordHash.Split(":"c)
        If bagian.Length <> 2 Then Return False

        Dim salt As Byte() = Convert.FromBase64String(bagian(0))
        Dim hashTersimpan As Byte() = Convert.FromBase64String(bagian(1))

        Dim hashInput = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            100000,
            HashAlgorithmName.SHA256,
            32
        )

        Return CryptographicOperations.FixedTimeEquals(hashInput, hashTersimpan)
    End Function
    Private Sub btnMasuk_Click(sender As Object, e As EventArgs) Handles btnMasuk.Click
        Dim username As String = txtname.Text.Trim()
        Dim password As String = txtpw.Text

        If username = "" OrElse password = "" Then
            MessageBox.Show("Username dan password wajib diisi!")
            Return
        End If

        Try
            BukaKoneksi()

            If Conn Is Nothing OrElse Conn.State <> ConnectionState.Open Then
                MessageBox.Show("Database belum terhubung!")
                Return
            End If

            Dim query As String = "SELECT id_user, username, password, role FROM users WHERE username = @username"

            Dim passwordHash As String = ""
            Dim role As String = ""
            Dim idUser As Integer = 0

            Using cmd As New MySqlCommand(query, Conn)

                cmd.Parameters.AddWithValue("@username", username)

                Using reader As MySqlDataReader = cmd.ExecuteReader()

                    If reader.Read() Then
                        idUser = Convert.ToInt32(reader("id_user"))
                        username = reader("username").ToString()
                        passwordHash = reader("password").ToString()
                        role = reader("role").ToString()
                    Else
                        MessageBox.Show("Username atau password salah!")
                        Return
                    End If

                End Using
            End Using

            If Not VerifikasiPassword(password, passwordHash) Then
                MessageBox.Show("Username atau password salah!")
                Return
            End If

            IdUserAktif = idUser
            UsernameAktif = username
            RoleAktif = role

            Dim formBaru As Form

            If role = "admin" Then
                formBaru = New FormAdmin()
            ElseIf role = "pelanggan" Then
                formBaru = New FormPelanggan()
            Else
                MessageBox.Show("Role pengguna tidak dikenali!")
                Return
            End If

            MessageBox.Show("Login berhasil! Selamat datang di JR Transportasi.")

            formBaru.Show()
            Me.FindForm().Hide()

        Catch ex As Exception
            MessageBox.Show("Login gagal: " & ex.Message)

        Finally
            If Conn IsNot Nothing AndAlso Conn.State = ConnectionState.Open Then
                Conn.Close()
            End If
        End Try
    End Sub
    Private Sub btnBtl_Click(sender As Object, e As EventArgs) Handles btnBtl.Click
        Application.Exit()
    End Sub
End Class