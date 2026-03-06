<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txtJudul = New TextBox()
        txtGenre = New TextBox()
        txtHapus = New TextBox()
        btnTambah = New Button()
        btnHapus = New Button()
        lstBuku = New ListBox()
        GroupBox1 = New GroupBox()
        GroupBox2 = New GroupBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        Label1.Location = New Point(30, 42)
        Label1.Name = "Label1"
        Label1.Size = New Size(79, 20)
        Label1.TabIndex = 0
        Label1.Text = "Judul Buku"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Red
        Label2.Location = New Point(30, 86)
        Label2.Name = "Label2"
        Label2.Size = New Size(48, 20)
        Label2.TabIndex = 1
        Label2.Text = "Genre"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Cyan
        Label3.Location = New Point(345, 42)
        Label3.Name = "Label3"
        Label3.Size = New Size(79, 20)
        Label3.TabIndex = 2
        Label3.Text = "Judul Buku"
        ' 
        ' txtJudul
        ' 
        txtJudul.BackColor = SystemColors.ButtonHighlight
        txtJudul.Location = New Point(126, 39)
        txtJudul.Name = "txtJudul"
        txtJudul.Size = New Size(125, 27)
        txtJudul.TabIndex = 3
        ' 
        ' txtGenre
        ' 
        txtGenre.Location = New Point(126, 86)
        txtGenre.Name = "txtGenre"
        txtGenre.Size = New Size(125, 27)
        txtGenre.TabIndex = 4
        ' 
        ' txtHapus
        ' 
        txtHapus.Location = New Point(439, 42)
        txtHapus.Name = "txtHapus"
        txtHapus.Size = New Size(125, 27)
        txtHapus.TabIndex = 5
        ' 
        ' btnTambah
        ' 
        btnTambah.BackColor = Color.Yellow
        btnTambah.Location = New Point(157, 129)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(94, 29)
        btnTambah.TabIndex = 6
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = False
        ' 
        ' btnHapus
        ' 
        btnHapus.BackColor = Color.Yellow
        btnHapus.Location = New Point(470, 75)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(94, 29)
        btnHapus.TabIndex = 7
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = False
        ' 
        ' lstBuku
        ' 
        lstBuku.BackColor = Color.Goldenrod
        lstBuku.FormattingEnabled = True
        lstBuku.Location = New Point(141, 219)
        lstBuku.Name = "lstBuku"
        lstBuku.Size = New Size(261, 144)
        lstBuku.TabIndex = 8
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.Lime
        GroupBox1.Location = New Point(1, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(273, 166)
        GroupBox1.TabIndex = 9
        GroupBox1.TabStop = False
        GroupBox1.Text = "Tambah Buku"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.Fuchsia
        GroupBox2.ForeColor = Color.Black
        GroupBox2.Location = New Point(326, 12)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(273, 166)
        GroupBox2.TabIndex = 10
        GroupBox2.TabStop = False
        GroupBox2.Text = "Hapus Buku"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lstBuku)
        Controls.Add(btnHapus)
        Controls.Add(btnTambah)
        Controls.Add(txtHapus)
        Controls.Add(txtGenre)
        Controls.Add(txtJudul)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(GroupBox1)
        Controls.Add(GroupBox2)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtJudul As TextBox
    Friend WithEvents txtGenre As TextBox
    Friend WithEvents txtHapus As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents lstBuku As ListBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox

End Class
