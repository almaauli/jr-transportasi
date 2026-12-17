Module Mdsession

    Public IdUserAktif As Integer
    Public UsernameAktif As String
    Public RoleAktif As String
    Public IdPelangganAktif As Integer
    Public Sub HapusSesi()
        IdUserAktif = 0
        UsernameAktif = ""
        RoleAktif = ""
        IdPelangganAktif = 0
    End Sub
End Module