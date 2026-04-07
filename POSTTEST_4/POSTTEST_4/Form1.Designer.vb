<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.cbKomunitas = New System.Windows.Forms.ComboBox()
        Me.rbPerempuan = New System.Windows.Forms.RadioButton()
        Me.rbLaki = New System.Windows.Forms.RadioButton()
        Me.dtpLahir = New System.Windows.Forms.DateTimePicker()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.txtAlamat = New System.Windows.Forms.TextBox()
        Me.txtGmail = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.mtxtTelp = New System.Windows.Forms.MaskedTextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnCetak = New System.Windows.Forms.Button()
        Me.btnPilih = New System.Windows.Forms.Button()
        Me.cbFutsal = New System.Windows.Forms.CheckBox()
        Me.cbNgoding = New System.Windows.Forms.CheckBox()
        Me.rbKetua = New System.Windows.Forms.RadioButton()
        Me.rbAdmin = New System.Windows.Forms.RadioButton()
        Me.cbLari = New System.Windows.Forms.CheckBox()
        Me.cbShopping = New System.Windows.Forms.CheckBox()
        Me.cbJalan = New System.Windows.Forms.CheckBox()
        Me.cbGame = New System.Windows.Forms.CheckBox()
        Me.cbBasket = New System.Windows.Forms.CheckBox()
        Me.cbMusik = New System.Windows.Forms.CheckBox()
        Me.rbAnggota = New System.Windows.Forms.RadioButton()
        Me.Picturebox1 = New System.Windows.Forms.PictureBox()
        Me.lbljudul = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.InputDataToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LihatKartuToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SimpanDataToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BukaDataToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.KeluarToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.Picturebox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Location = New System.Drawing.Point(192, 92)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(544, 346)
        Me.TabControl1.TabIndex = 4
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.cbKomunitas)
        Me.TabPage1.Controls.Add(Me.rbPerempuan)
        Me.TabPage1.Controls.Add(Me.rbLaki)
        Me.TabPage1.Controls.Add(Me.dtpLahir)
        Me.TabPage1.Controls.Add(Me.txtID)
        Me.TabPage1.Controls.Add(Me.Label6)
        Me.TabPage1.Controls.Add(Me.Label5)
        Me.TabPage1.Controls.Add(Me.Label3)
        Me.TabPage1.Controls.Add(Me.Label2)
        Me.TabPage1.Controls.Add(Me.txtName)
        Me.TabPage1.Controls.Add(Me.Label1)
        Me.TabPage1.Location = New System.Drawing.Point(4, 29)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(536, 313)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Data Utama"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'cbKomunitas
        '
        Me.cbKomunitas.FormattingEnabled = True
        Me.cbKomunitas.Items.AddRange(New Object() {"Multimedia", "Editor", "Programing"})
        Me.cbKomunitas.Location = New System.Drawing.Point(125, 219)
        Me.cbKomunitas.Name = "cbKomunitas"
        Me.cbKomunitas.Size = New System.Drawing.Size(282, 28)
        Me.cbKomunitas.TabIndex = 11
        '
        'rbPerempuan
        '
        Me.rbPerempuan.AutoSize = True
        Me.rbPerempuan.Location = New System.Drawing.Point(137, 163)
        Me.rbPerempuan.Name = "rbPerempuan"
        Me.rbPerempuan.Size = New System.Drawing.Size(116, 24)
        Me.rbPerempuan.TabIndex = 10
        Me.rbPerempuan.TabStop = True
        Me.rbPerempuan.Text = "Perempuan"
        Me.rbPerempuan.UseVisualStyleBackColor = True
        '
        'rbLaki
        '
        Me.rbLaki.AutoSize = True
        Me.rbLaki.Location = New System.Drawing.Point(137, 133)
        Me.rbLaki.Name = "rbLaki"
        Me.rbLaki.Size = New System.Drawing.Size(105, 24)
        Me.rbLaki.TabIndex = 9
        Me.rbLaki.TabStop = True
        Me.rbLaki.Text = "Laki - Laki"
        Me.rbLaki.UseVisualStyleBackColor = True
        '
        'dtpLahir
        '
        Me.dtpLahir.Location = New System.Drawing.Point(137, 93)
        Me.dtpLahir.Name = "dtpLahir"
        Me.dtpLahir.Size = New System.Drawing.Size(186, 26)
        Me.dtpLahir.TabIndex = 8
        Me.dtpLahir.Value = New Date(2026, 8, 8, 0, 0, 0, 0)
        '
        'txtID
        '
        Me.txtID.Location = New System.Drawing.Point(137, 52)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(380, 26)
        Me.txtID.TabIndex = 7
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(27, 222)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(92, 20)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "Komunitas :"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(6, 133)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(114, 20)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Jenis Kelamin :"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 93)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(113, 20)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Tanggal Lahir :"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(6, 54)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(34, 20)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "ID :"
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(137, 17)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(380, 26)
        Me.txtName.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(59, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Name :"
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.txtAlamat)
        Me.TabPage2.Controls.Add(Me.txtGmail)
        Me.TabPage2.Controls.Add(Me.Label8)
        Me.TabPage2.Controls.Add(Me.Label7)
        Me.TabPage2.Controls.Add(Me.mtxtTelp)
        Me.TabPage2.Controls.Add(Me.Label4)
        Me.TabPage2.Location = New System.Drawing.Point(4, 29)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(536, 313)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Kontak "
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'txtAlamat
        '
        Me.txtAlamat.Location = New System.Drawing.Point(146, 217)
        Me.txtAlamat.Multiline = True
        Me.txtAlamat.Name = "txtAlamat"
        Me.txtAlamat.Size = New System.Drawing.Size(215, 76)
        Me.txtAlamat.TabIndex = 5
        '
        'txtGmail
        '
        Me.txtGmail.Location = New System.Drawing.Point(187, 126)
        Me.txtGmail.Name = "txtGmail"
        Me.txtGmail.Size = New System.Drawing.Size(136, 26)
        Me.txtGmail.TabIndex = 4
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(228, 194)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(63, 20)
        Me.Label8.TabIndex = 3
        Me.Label8.Text = "Alamat "
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(228, 103)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(54, 20)
        Me.Label7.TabIndex = 2
        Me.Label7.Text = "Gmail "
        '
        'mtxtTelp
        '
        Me.mtxtTelp.Location = New System.Drawing.Point(187, 63)
        Me.mtxtTelp.Mask = " 0000-0000-0000"
        Me.mtxtTelp.Name = "mtxtTelp"
        Me.mtxtTelp.Size = New System.Drawing.Size(136, 26)
        Me.mtxtTelp.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(205, 40)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(94, 20)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "No Telepon "
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.GroupBox1)
        Me.TabPage3.Location = New System.Drawing.Point(4, 29)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(536, 313)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Profil "
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnCetak)
        Me.GroupBox1.Controls.Add(Me.btnPilih)
        Me.GroupBox1.Controls.Add(Me.cbFutsal)
        Me.GroupBox1.Controls.Add(Me.cbNgoding)
        Me.GroupBox1.Controls.Add(Me.rbKetua)
        Me.GroupBox1.Controls.Add(Me.rbAdmin)
        Me.GroupBox1.Controls.Add(Me.cbLari)
        Me.GroupBox1.Controls.Add(Me.cbShopping)
        Me.GroupBox1.Controls.Add(Me.cbJalan)
        Me.GroupBox1.Controls.Add(Me.cbGame)
        Me.GroupBox1.Controls.Add(Me.cbBasket)
        Me.GroupBox1.Controls.Add(Me.cbMusik)
        Me.GroupBox1.Controls.Add(Me.rbAnggota)
        Me.GroupBox1.Controls.Add(Me.Picturebox1)
        Me.GroupBox1.Location = New System.Drawing.Point(21, 18)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(492, 277)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Status"
        '
        'btnCetak
        '
        Me.btnCetak.Location = New System.Drawing.Point(411, 241)
        Me.btnCetak.Name = "btnCetak"
        Me.btnCetak.Size = New System.Drawing.Size(75, 36)
        Me.btnCetak.TabIndex = 13
        Me.btnCetak.Text = "Cetak"
        Me.btnCetak.UseVisualStyleBackColor = True
        '
        'btnPilih
        '
        Me.btnPilih.Location = New System.Drawing.Point(201, 114)
        Me.btnPilih.Name = "btnPilih"
        Me.btnPilih.Size = New System.Drawing.Size(75, 33)
        Me.btnPilih.TabIndex = 12
        Me.btnPilih.Text = "Pilih Foto"
        Me.btnPilih.UseVisualStyleBackColor = True
        '
        'cbFutsal
        '
        Me.cbFutsal.AutoSize = True
        Me.cbFutsal.Location = New System.Drawing.Point(6, 247)
        Me.cbFutsal.Name = "cbFutsal"
        Me.cbFutsal.Size = New System.Drawing.Size(79, 24)
        Me.cbFutsal.TabIndex = 3
        Me.cbFutsal.Text = "Futsal"
        Me.cbFutsal.UseVisualStyleBackColor = True
        '
        'cbNgoding
        '
        Me.cbNgoding.AutoSize = True
        Me.cbNgoding.Location = New System.Drawing.Point(154, 213)
        Me.cbNgoding.Name = "cbNgoding"
        Me.cbNgoding.Size = New System.Drawing.Size(94, 24)
        Me.cbNgoding.TabIndex = 11
        Me.cbNgoding.Text = "Ngoding"
        Me.cbNgoding.UseVisualStyleBackColor = True
        '
        'rbKetua
        '
        Me.rbKetua.AutoSize = True
        Me.rbKetua.Location = New System.Drawing.Point(85, 143)
        Me.rbKetua.Name = "rbKetua"
        Me.rbKetua.Size = New System.Drawing.Size(76, 24)
        Me.rbKetua.TabIndex = 2
        Me.rbKetua.TabStop = True
        Me.rbKetua.Text = "Ketua"
        Me.rbKetua.UseVisualStyleBackColor = True
        '
        'rbAdmin
        '
        Me.rbAdmin.AutoSize = True
        Me.rbAdmin.Location = New System.Drawing.Point(180, 143)
        Me.rbAdmin.Name = "rbAdmin"
        Me.rbAdmin.Size = New System.Drawing.Size(118, 24)
        Me.rbAdmin.TabIndex = 4
        Me.rbAdmin.TabStop = True
        Me.rbAdmin.Text = "Wakil Ketua"
        Me.rbAdmin.UseVisualStyleBackColor = True
        '
        'cbLari
        '
        Me.cbLari.AutoSize = True
        Me.cbLari.Location = New System.Drawing.Point(154, 245)
        Me.cbLari.Name = "cbLari"
        Me.cbLari.Size = New System.Drawing.Size(61, 24)
        Me.cbLari.TabIndex = 10
        Me.cbLari.Text = "Lari"
        Me.cbLari.UseVisualStyleBackColor = True
        '
        'cbShopping
        '
        Me.cbShopping.AutoSize = True
        Me.cbShopping.Location = New System.Drawing.Point(154, 185)
        Me.cbShopping.Name = "cbShopping"
        Me.cbShopping.Size = New System.Drawing.Size(100, 24)
        Me.cbShopping.TabIndex = 9
        Me.cbShopping.Text = "shopping"
        Me.cbShopping.UseVisualStyleBackColor = True
        '
        'cbJalan
        '
        Me.cbJalan.AutoSize = True
        Me.cbJalan.Location = New System.Drawing.Point(6, 215)
        Me.cbJalan.Name = "cbJalan"
        Me.cbJalan.Size = New System.Drawing.Size(124, 24)
        Me.cbJalan.TabIndex = 8
        Me.cbJalan.Text = "Jalan - Jalan"
        Me.cbJalan.UseVisualStyleBackColor = True
        '
        'cbGame
        '
        Me.cbGame.AutoSize = True
        Me.cbGame.Location = New System.Drawing.Point(6, 185)
        Me.cbGame.Name = "cbGame"
        Me.cbGame.Size = New System.Drawing.Size(117, 24)
        Me.cbGame.TabIndex = 7
        Me.cbGame.Text = "Main Game"
        Me.cbGame.UseVisualStyleBackColor = True
        '
        'cbBasket
        '
        Me.cbBasket.AutoSize = True
        Me.cbBasket.Location = New System.Drawing.Point(286, 215)
        Me.cbBasket.Name = "cbBasket"
        Me.cbBasket.Size = New System.Drawing.Size(85, 24)
        Me.cbBasket.TabIndex = 6
        Me.cbBasket.Text = "Basket"
        Me.cbBasket.UseVisualStyleBackColor = True
        '
        'cbMusik
        '
        Me.cbMusik.AutoSize = True
        Me.cbMusik.Location = New System.Drawing.Point(286, 185)
        Me.cbMusik.Name = "cbMusik"
        Me.cbMusik.Size = New System.Drawing.Size(76, 24)
        Me.cbMusik.TabIndex = 5
        Me.cbMusik.Text = "Musik"
        Me.cbMusik.UseVisualStyleBackColor = True
        '
        'rbAnggota
        '
        Me.rbAnggota.AutoSize = True
        Me.rbAnggota.Location = New System.Drawing.Point(315, 143)
        Me.rbAnggota.Name = "rbAnggota"
        Me.rbAnggota.Size = New System.Drawing.Size(103, 24)
        Me.rbAnggota.TabIndex = 3
        Me.rbAnggota.TabStop = True
        Me.rbAnggota.Text = "Karyawan"
        Me.rbAnggota.UseVisualStyleBackColor = True
        '
        'Picturebox1
        '
        Me.Picturebox1.Location = New System.Drawing.Point(180, 10)
        Me.Picturebox1.Name = "Picturebox1"
        Me.Picturebox1.Size = New System.Drawing.Size(122, 98)
        Me.Picturebox1.TabIndex = 0
        Me.Picturebox1.TabStop = False
        '
        'lbljudul
        '
        Me.lbljudul.AutoSize = True
        Me.lbljudul.BackColor = System.Drawing.Color.White
        Me.lbljudul.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.lbljudul.Location = New System.Drawing.Point(424, 65)
        Me.lbljudul.Name = "lbljudul"
        Me.lbljudul.Size = New System.Drawing.Size(95, 20)
        Me.lbljudul.TabIndex = 3
        Me.lbljudul.Text = "Kartu Digital"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.GripMargin = New System.Windows.Forms.Padding(2, 2, 0, 2)
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.InputDataToolStripMenuItem, Me.LihatKartuToolStripMenuItem, Me.SimpanDataToolStripMenuItem, Me.BukaDataToolStripMenuItem, Me.KeluarToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(955, 33)
        Me.MenuStrip1.TabIndex = 5
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'InputDataToolStripMenuItem
        '
        Me.InputDataToolStripMenuItem.Name = "InputDataToolStripMenuItem"
        Me.InputDataToolStripMenuItem.Size = New System.Drawing.Size(112, 29)
        Me.InputDataToolStripMenuItem.Text = "Input Data"
        '
        'LihatKartuToolStripMenuItem
        '
        Me.LihatKartuToolStripMenuItem.Name = "LihatKartuToolStripMenuItem"
        Me.LihatKartuToolStripMenuItem.Size = New System.Drawing.Size(111, 29)
        Me.LihatKartuToolStripMenuItem.Text = "Lihat Kartu"
        '
        'SimpanDataToolStripMenuItem
        '
        Me.SimpanDataToolStripMenuItem.Name = "SimpanDataToolStripMenuItem"
        Me.SimpanDataToolStripMenuItem.Size = New System.Drawing.Size(130, 29)
        Me.SimpanDataToolStripMenuItem.Text = "Simpan Data"
        '
        'BukaDataToolStripMenuItem
        '
        Me.BukaDataToolStripMenuItem.Name = "BukaDataToolStripMenuItem"
        Me.BukaDataToolStripMenuItem.Size = New System.Drawing.Size(108, 29)
        Me.BukaDataToolStripMenuItem.Text = "Buka Data"
        '
        'KeluarToolStripMenuItem
        '
        Me.KeluarToolStripMenuItem.Name = "KeluarToolStripMenuItem"
        Me.KeluarToolStripMenuItem.Size = New System.Drawing.Size(76, 29)
        Me.KeluarToolStripMenuItem.Text = "Keluar"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(955, 450)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.lbljudul)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.TabPage3.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.Picturebox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents cbKomunitas As ComboBox
    Friend WithEvents rbPerempuan As RadioButton
    Friend WithEvents rbLaki As RadioButton
    Friend WithEvents dtpLahir As DateTimePicker
    Friend WithEvents txtID As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents txtAlamat As TextBox
    Friend WithEvents txtGmail As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents mtxtTelp As MaskedTextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cbFutsal As CheckBox
    Friend WithEvents cbNgoding As CheckBox
    Friend WithEvents cbLari As CheckBox
    Friend WithEvents cbShopping As CheckBox
    Friend WithEvents cbJalan As CheckBox
    Friend WithEvents cbGame As CheckBox
    Friend WithEvents cbBasket As CheckBox
    Friend WithEvents cbMusik As CheckBox
    Friend WithEvents rbAdmin As RadioButton
    Friend WithEvents rbAnggota As RadioButton
    Friend WithEvents rbKetua As RadioButton
    Friend WithEvents Picturebox1 As PictureBox
    Friend WithEvents lbljudul As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents InputDataToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LihatKartuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SimpanDataToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BukaDataToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents KeluarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnCetak As Button
    Friend WithEvents btnPilih As Button
End Class
