Public Class Form1
    Friend WithEvents lblMessage As Label

    Public Sub New()
        ' This call is required by the designer.
        InitializeComponent()

        ' Initialize lblMessage if it is not already created by the designer.
        If lblMessage Is Nothing Then
            lblMessage = New Label()
            lblMessage.Name = "lblMessage"
            lblMessage.AutoSize = True
            lblMessage.Location = New Point(10, 10) ' Adjust location as needed
            lblMessage.Text = ""
            Me.Controls.Add(lblMessage)
        End If
    End Sub

    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PictureBox5.Click
        lblMessage.Text = "I am crying."
    End Sub

    Private Sub PicCrying_Click(sender As Object, e As EventArgs) Handles PicCrying.Click
        TextBox2.Text = "I am crying."
    End Sub

    Private Sub picHappy_Click(sender As Object, e As EventArgs) Handles PicHappy.Click
        TextBox2.Text = "I am happy."
        lblMessage.Text = "I am happy."
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub BtnExit_Click(sender As Object, e As EventArgs) Handles BtnExit.Click
        Me.Close()
    End Sub

    Private Sub picTired_Click(sender As Object, e As EventArgs) Handles PicTired.Click
        TextBox2.Text = "I am tired."
        lblMessage.Text = "I am tired."
    End Sub

    Private Sub PicLove_Click(sender As Object, e As EventArgs) Handles PicLove.Click
        TextBox2.Text = "I am love."
        lblMessage.Text = "I am love."
    End Sub

    Private Sub PicSad_Click(sender As Object, e As EventArgs) Handles PicSad.Click
        TextBox2.Text = "I am sad."
        lblMessage.Text = "I am sad."
    End Sub
End Class
