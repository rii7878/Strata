Public Module Format

    Public Function Size(bytes As Long) As String
        Dim units = {"B", "KB", "MB", "GB", "TB"}
        Dim v As Double = bytes
        Dim i = 0
        While v >= 1024 AndAlso i < units.Length - 1
            v /= 1024
            i += 1
        End While
        Return If(i = 0, $"{bytes} B", $"{v:0.0} {units(i)}")
    End Function

    Public Function Age(modified As DateTime, now As DateTime) As String
        Dim days = CInt((now - modified).TotalDays)
        If days >= 365 Then Return $"{days \ 365}y {(days Mod 365) \ 30}mo old"
        If days >= 30 Then Return $"{days \ 30}mo old"
        Return $"{days}d old"
    End Function

End Module
