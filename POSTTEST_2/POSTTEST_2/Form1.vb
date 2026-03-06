Public Class Form1

    Sub TampilBuku()

        lstBuku.Items.Clear()

        For i As Integer = 0 To jumlahBuku - 1
            lstBuku.Items.Add(judulBuku(i) & " (" & genreBuku(i) & ")")
        Next

    End Sub


    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click

        Try

            If txtJudul.Text = "" Or txtGenre.Text = "" Then
                MessageBox.Show("Judul dan Genre tidak boleh kosong")
                Exit Sub
            End If

            TambahBuku(txtJudul.Text, txtGenre.Text)

            MessageBox.Show("Buku berhasil ditambahkan")

            txtJudul.Clear()
            txtGenre.Clear()

            TampilBuku()

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message)
        End Try

    End Sub


    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click

        Try

            If txtHapus.Text = "" Then
                MessageBox.Show("Masukkan judul buku yang akan dihapus")
                Exit Sub
            End If

            Dim hasil As Boolean
            hasil = HapusBuku(txtHapus.Text)

            If hasil = True Then
                MessageBox.Show("Buku berhasil dihapus")
            Else
                MessageBox.Show("Buku tidak ditemukan")
            End If

            txtHapus.Clear()

            TampilBuku()

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message)
        End Try

    End Sub

End Class