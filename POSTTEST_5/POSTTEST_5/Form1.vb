Imports MySql.Data.MySqlClient
Imports MySqlConnector

Public Class Form1

    Dim conn As New MySqlConnection("server=127.0.0.1;uid=root;pwd=;database=dbewallet")

    Sub TampilData()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT * FROM transaksi", conn)
            Dim da As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvData.DataSource = dt
            conn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub

    Sub Bersih()
        txtID.Clear()
        txtNama.Clear()
        txtNoHp.Clear()
        cmbWallet.Text = ""
        cmbNominal.Text = ""
        txtNama.Focus()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilData()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtNama.Text = "" Then Exit Sub

        Try
            conn.Open()
            Dim cmd As New MySqlCommand("INSERT INTO transaksi(nama,nohp,wallet,nominal,tanggal) VALUES(@nama,@nohp,@wallet,@nominal,@tanggal)", conn)

            cmd.Parameters.AddWithValue("@nama", txtNama.Text)
            cmd.Parameters.AddWithValue("@nohp", txtNoHp.Text)
            cmd.Parameters.AddWithValue("@wallet", cmbWallet.Text)
            cmd.Parameters.AddWithValue("@nominal", cmbNominal.Text)
            cmd.Parameters.AddWithValue("@tanggal", dtTanggal.Value)

            cmd.ExecuteNonQuery()
            conn.Close()

            MessageBox.Show("Data berhasil disimpan")
            TampilData()
            Bersih()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("UPDATE transaksi SET nama=@nama,nohp=@nohp,wallet=@wallet,nominal=@nominal,tanggal=@tanggal WHERE id=@id", conn)

            cmd.Parameters.AddWithValue("@id", txtID.Text)
            cmd.Parameters.AddWithValue("@nama", txtNama.Text)
            cmd.Parameters.AddWithValue("@nohp", txtNoHp.Text)
            cmd.Parameters.AddWithValue("@wallet", cmbWallet.Text)
            cmd.Parameters.AddWithValue("@nominal", cmbNominal.Text)
            cmd.Parameters.AddWithValue("@tanggal", dtTanggal.Value)

            cmd.ExecuteNonQuery()
            conn.Close()

            MessageBox.Show("Data berhasil diupdate")
            TampilData()
            Bersih()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("DELETE FROM transaksi WHERE id=@id", conn)

            cmd.Parameters.AddWithValue("@id", txtID.Text)

            cmd.ExecuteNonQuery()
            conn.Close()

            MessageBox.Show("Data berhasil dihapus")
            TampilData()
            Bersih()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub dgvData_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvData.CellClick
        If dgvData.CurrentRow Is Nothing Then Exit Sub

        Dim i As Integer = dgvData.CurrentRow.Index

        txtID.Text = dgvData.Item(0, i).Value.ToString()
        txtNama.Text = dgvData.Item(1, i).Value.ToString()
        txtNoHp.Text = dgvData.Item(2, i).Value.ToString()
        cmbWallet.Text = dgvData.Item(3, i).Value.ToString()
        cmbNominal.Text = dgvData.Item(4, i).Value.ToString()
        dtTanggal.Value = Convert.ToDateTime(dgvData.Item(5, i).Value)
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        Try
            Dim da As New MySqlDataAdapter("SELECT * FROM transaksi WHERE nama LIKE '%" & txtCari.Text & "%'", conn)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvData.DataSource = dt
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnBersih_Click(sender As Object, e As EventArgs) Handles btnBersih.Click
        Bersih()
    End Sub

End Class