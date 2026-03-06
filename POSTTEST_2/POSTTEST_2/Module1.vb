Public Module ModuleBuku

    Public judulBuku(99) As String
    Public genreBuku(99) As String
    Public jumlahBuku As Integer = 0

    Public Sub TambahBuku(judul As String, genre As String)

        If jumlahBuku < 100 Then
            judulBuku(jumlahBuku) = judul
            genreBuku(jumlahBuku) = genre
            jumlahBuku += 1
        End If

    End Sub


    Public Function HapusBuku(judul As String) As Boolean

        For i As Integer = 0 To jumlahBuku - 1

            If judulBuku(i) = judul Then

                For j As Integer = i To jumlahBuku - 2
                    judulBuku(j) = judulBuku(j + 1)
                    genreBuku(j) = genreBuku(j + 1)
                Next

                jumlahBuku -= 1
                Return True

            End If

        Next

        Return False

    End Function

End Module