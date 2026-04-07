<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Me.lblName = New System.Windows.Forms.Label()
        Me.lblID = New System.Windows.Forms.Label()
        Me.lblKomunitas = New System.Windows.Forms.Label()
        Me.lblTelpon = New System.Windows.Forms.Label()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.lblAlamat = New System.Windows.Forms.Label()
        Me.lblHobi = New System.Windows.Forms.Label()
        Me.pbFotoOutput = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.pbFotoOutput, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Location = New System.Drawing.Point(204, 273)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(59, 20)
        Me.lblName.TabIndex = 17
        Me.lblName.Text = "Name :"
        '
        'lblID
        '
        Me.lblID.AutoSize = True
        Me.lblID.Location = New System.Drawing.Point(204, 253)
        Me.lblID.Name = "lblID"
        Me.lblID.Size = New System.Drawing.Size(34, 20)
        Me.lblID.TabIndex = 16
        Me.lblID.Text = "ID :"
        '
        'lblKomunitas
        '
        Me.lblKomunitas.AutoSize = True
        Me.lblKomunitas.Location = New System.Drawing.Point(204, 313)
        Me.lblKomunitas.Name = "lblKomunitas"
        Me.lblKomunitas.Size = New System.Drawing.Size(92, 20)
        Me.lblKomunitas.TabIndex = 15
        Me.lblKomunitas.Text = "Komunitas :"
        '
        'lblTelpon
        '
        Me.lblTelpon.AutoSize = True
        Me.lblTelpon.Location = New System.Drawing.Point(204, 293)
        Me.lblTelpon.Name = "lblTelpon"
        Me.lblTelpon.Size = New System.Drawing.Size(85, 20)
        Me.lblTelpon.TabIndex = 14
        Me.lblTelpon.Text = "No. Telpon"
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(204, 233)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(56, 20)
        Me.lblEmail.TabIndex = 13
        Me.lblEmail.Text = "Email :"
        '
        'lblAlamat
        '
        Me.lblAlamat.AutoSize = True
        Me.lblAlamat.Location = New System.Drawing.Point(204, 353)
        Me.lblAlamat.Name = "lblAlamat"
        Me.lblAlamat.Size = New System.Drawing.Size(67, 20)
        Me.lblAlamat.TabIndex = 12
        Me.lblAlamat.Text = "Alamat :"
        '
        'lblHobi
        '
        Me.lblHobi.AutoSize = True
        Me.lblHobi.Location = New System.Drawing.Point(204, 333)
        Me.lblHobi.Name = "lblHobi"
        Me.lblHobi.Size = New System.Drawing.Size(46, 20)
        Me.lblHobi.TabIndex = 11
        Me.lblHobi.Text = "Hobi:"
        '
        'pbFotoOutput
        '
        Me.pbFotoOutput.Location = New System.Drawing.Point(363, 102)
        Me.pbFotoOutput.Name = "pbFotoOutput"
        Me.pbFotoOutput.Size = New System.Drawing.Size(105, 118)
        Me.pbFotoOutput.TabIndex = 10
        Me.pbFotoOutput.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(349, 69)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(131, 20)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "KARTU DIGITAL"
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.lblID)
        Me.Controls.Add(Me.lblKomunitas)
        Me.Controls.Add(Me.lblTelpon)
        Me.Controls.Add(Me.lblEmail)
        Me.Controls.Add(Me.lblAlamat)
        Me.Controls.Add(Me.lblHobi)
        Me.Controls.Add(Me.pbFotoOutput)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form2"
        Me.Text = "Form2"
        CType(Me.pbFotoOutput, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Public WithEvents lblName As Label
    Public WithEvents lblID As Label
    Public WithEvents lblKomunitas As Label
    Public WithEvents lblTelpon As Label
    Public WithEvents lblEmail As Label
    Public WithEvents lblAlamat As Label
    Public WithEvents lblHobi As Label
    Friend WithEvents Label1 As Label
    Public WithEvents pbFotoOutput As PictureBox
End Class
