Public Class FormLoginRegis
    Private Sub TampilkanUC(uc As UserControl)
        pKonten.Controls.Clear()
        uc.Dock = DockStyle.Fill
        pKonten.Controls.Add(uc)
    End Sub
    Private Sub TampilkanRegistrasi(sender As Object, e As EventArgs)
        Dim registrasi As New UC_Regis()

        AddHandler registrasi.KembaliLogin, AddressOf TampilkanLogin
        TampilkanUC(registrasi)
        Me.Text = "Registrasi Akun"
    End Sub
    Private Sub TampilkanLogin(sender As Object, e As EventArgs)
        Dim login As New UC_Login()

        AddHandler login.BukaRegistrasi, AddressOf TampilkanRegistrasi
        TampilkanUC(login)
        Me.Text = "Login"
    End Sub
    Private Sub FormLoginDanRegis_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim login As New UC_Login()

        AddHandler login.BukaRegistrasi, AddressOf TampilkanRegistrasi
        TampilkanUC(login)
        Me.Text = "Login"
    End Sub
End Class
