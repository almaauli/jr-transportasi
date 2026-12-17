
Imports MySql.Data.MySqlClient

Module Mdkonek

    Public Conn As MySqlConnection
    Public Cmd As MySqlCommand
    Public Rd As MySqlDataReader
    Public Da As MySqlDataAdapter
    Public Ds As DataSet

    Public Sub BukaKoneksi()
        Try
            If Conn Is Nothing Then
                Conn = New MySqlConnection(
                    "server=localhost;user id=;password=;database=jrtrans_db"
                )
            End If

            If Conn.State = ConnectionState.Closed Then
                Conn.Open()
            End If

        Catch ex As Exception
            MessageBox.Show("Koneksi gagal: " & ex.Message)
        End Try
    End Sub

End Module
