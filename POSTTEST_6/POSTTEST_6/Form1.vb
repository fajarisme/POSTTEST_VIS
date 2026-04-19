Imports MySqlConnector

Public Class Form1

    Dim conn As New MySqlConnection("server=127.0.0.1;uid=root;pwd=;database=dbewallet")
    Sub TampilData()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("
            SELECT t.id, t.nama, t.nohp, t.wallet, t.nominal, t.tanggal, k.nama_kategori 
            FROM transaksi t 
            JOIN kategori k ON t.id_kategori = k.id_kategori", conn)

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
    Sub LoadKategori()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT * FROM kategori", conn)
            Dim dt As New DataTable
            dt.Load(cmd.ExecuteReader)

            cmbKategori.DataSource = dt
            cmbKategori.DisplayMember = "nama_kategori"
            cmbKategori.ValueMember = "id_kategori"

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
        cmbKategori.Text = ""
        txtNama.Focus()
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilData()
        LoadKategori()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtNama.Text = "" Then Exit Sub

        Try
            conn.Open()
            Dim cmd As New MySqlCommand("INSERT INTO transaksi(nama,nohp,wallet,nominal,tanggal,id_kategori) VALUES(@nama,@nohp,@wallet,@nominal,@tanggal,@kategori)", conn)

            cmd.Parameters.AddWithValue("@nama", txtNama.Text)
            cmd.Parameters.AddWithValue("@nohp", txtNoHp.Text)
            cmd.Parameters.AddWithValue("@wallet", cmbWallet.Text)
            cmd.Parameters.AddWithValue("@nominal", cmbNominal.Text)
            cmd.Parameters.AddWithValue("@tanggal", dtTanggal.Value)
            cmd.Parameters.AddWithValue("@kategori", cmbKategori.SelectedValue)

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
            Dim cmd As New MySqlCommand("UPDATE transaksi SET nama=@nama,nohp=@nohp,wallet=@wallet,nominal=@nominal,tanggal=@tanggal,id_kategori=@kategori WHERE id=@id", conn)

            cmd.Parameters.AddWithValue("@id", txtID.Text)
            cmd.Parameters.AddWithValue("@nama", txtNama.Text)
            cmd.Parameters.AddWithValue("@nohp", txtNoHp.Text)
            cmd.Parameters.AddWithValue("@wallet", cmbWallet.Text)
            cmd.Parameters.AddWithValue("@nominal", cmbNominal.Text)
            cmd.Parameters.AddWithValue("@tanggal", dtTanggal.Value)
            cmd.Parameters.AddWithValue("@kategori", cmbKategori.SelectedValue)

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
        cmbKategori.Text = dgvData.Item(6, i).Value.ToString()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        Try
            Dim da As New MySqlDataAdapter("
            SELECT t.id, t.nama, t.nohp, t.wallet, t.nominal, t.tanggal, k.nama_kategori 
            FROM transaksi t 
            JOIN kategori k ON t.id_kategori = k.id_kategori
            WHERE t.nama LIKE '%" & txtCari.Text & "%'", conn)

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