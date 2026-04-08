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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        PicTired = New PictureBox()
        PicSad = New PictureBox()
        PicLove = New PictureBox()
        PicHappy = New PictureBox()
        PicCrying = New PictureBox()
        BtnExit = New Button()
        TextBox2 = New TextBox()
        CType(PicTired, ComponentModel.ISupportInitialize).BeginInit()
        CType(PicSad, ComponentModel.ISupportInitialize).BeginInit()
        CType(PicLove, ComponentModel.ISupportInitialize).BeginInit()
        CType(PicHappy, ComponentModel.ISupportInitialize).BeginInit()
        CType(PicCrying, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PicTired
        ' 
        PicTired.Image = CType(resources.GetObject("PicTired.Image"), Image)
        PicTired.Location = New Point(178, -4)
        PicTired.Name = "PicTired"
        PicTired.Size = New Size(243, 151)
        PicTired.TabIndex = 0
        PicTired.TabStop = False
        ' 
        ' PicSad
        ' 
        PicSad.Image = CType(resources.GetObject("PicSad.Image"), Image)
        PicSad.Location = New Point(12, -4)
        PicSad.Name = "PicSad"
        PicSad.Size = New Size(169, 164)
        PicSad.TabIndex = 1
        PicSad.TabStop = False
        ' 
        ' PicLove
        ' 
        PicLove.Image = CType(resources.GetObject("PicLove.Image"), Image)
        PicLove.Location = New Point(368, -4)
        PicLove.Name = "PicLove"
        PicLove.Size = New Size(137, 157)
        PicLove.TabIndex = 2
        PicLove.TabStop = False
        ' 
        ' PicHappy
        ' 
        PicHappy.Image = CType(resources.GetObject("PicHappy.Image"), Image)
        PicHappy.Location = New Point(511, -4)
        PicHappy.Name = "PicHappy"
        PicHappy.Size = New Size(148, 164)
        PicHappy.TabIndex = 3
        PicHappy.TabStop = False
        ' 
        ' PicCrying
        ' 
        PicCrying.Image = CType(resources.GetObject("PicCrying.Image"), Image)
        PicCrying.Location = New Point(665, 3)
        PicCrying.Name = "PicCrying"
        PicCrying.Size = New Size(141, 157)
        PicCrying.TabIndex = 4
        PicCrying.TabStop = False
        ' 
        ' BtnExit
        ' 
        BtnExit.BackColor = Color.Red
        BtnExit.ForeColor = Color.Black
        BtnExit.Location = New Point(694, 409)
        BtnExit.Name = "BtnExit"
        BtnExit.Size = New Size(94, 29)
        BtnExit.TabIndex = 5
        BtnExit.Text = "Exit"
        BtnExit.UseVisualStyleBackColor = False
        ' 
        ' TextBox2
        ' 
        TextBox2.BackColor = Color.OldLace
        TextBox2.Location = New Point(112, 198)
        TextBox2.Multiline = True
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(533, 169)
        TextBox2.TabIndex = 7
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Yellow
        ClientSize = New Size(800, 450)
        Controls.Add(TextBox2)
        Controls.Add(BtnExit)
        Controls.Add(PicCrying)
        Controls.Add(PicHappy)
        Controls.Add(PicLove)
        Controls.Add(PicSad)
        Controls.Add(PicTired)
        Name = "Form1"
        Text = "Monkey Emoji"
        CType(PicTired, ComponentModel.ISupportInitialize).EndInit()
        CType(PicSad, ComponentModel.ISupportInitialize).EndInit()
        CType(PicLove, ComponentModel.ISupportInitialize).EndInit()
        CType(PicHappy, ComponentModel.ISupportInitialize).EndInit()
        CType(PicCrying, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents BtnExit As Button
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents PicCrying As PictureBox
    Friend WithEvents PicTired As PictureBox
    Friend WithEvents PicSad As PictureBox
    Friend WithEvents PicLove As PictureBox
    Friend WithEvents PicHappy As PictureBox

End Class
