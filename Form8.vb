Public Class Form8
    Private Sub Form8_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Label4.Text = "O"
        Me.Button1.Enabled = False
        Me.Button2.Enabled = False
        If Me.Label4.Text = "O" And Me.Label5.Text = "O" And Me.Label6.Text = "O" Then
            MessageBox.Show("Nice")
            Me.Label8.Visible = True
            Me.Label8.Text = "3"
            Me.Button8.Enabled = True
        ElseIf Label4.Text = "O" And Me.Label5.Text = "X" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "O" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "X" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "O" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "O" And Me.Label5.Text = "X" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "O" And Me.Label5.Text = "O" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "X" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "0"
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Label5.Text = "O"
        Me.Button3.Enabled = False
        Me.Button4.Enabled = False
        If Me.Label4.Text = "O" And Me.Label5.Text = "O" And Me.Label6.Text = "O" Then
            MessageBox.Show("Nice")
            Me.Label8.Visible = True
            Me.Label8.Text = "3"
            Me.Button8.Enabled = True
        ElseIf Label4.Text = "O" And Me.Label5.Text = "X" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "O" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "X" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "O" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "O" And Me.Label5.Text = "X" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "O" And Me.Label5.Text = "O" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "X" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "0"
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Label6.Text = "O"
        Me.Button5.Enabled = False
        Me.Button6.Enabled = False
        If Me.Label4.Text = "O" And Me.Label5.Text = "O" And Me.Label6.Text = "O" Then
            MessageBox.Show("Nice")
            Me.Label8.Visible = True
            Me.Label8.Text = "3"
            Me.Button8.Enabled = True
        ElseIf Label4.Text = "O" And Me.Label5.Text = "X" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "O" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "X" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "O" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "O" And Me.Label5.Text = "X" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "O" And Me.Label5.Text = "O" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "X" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "0"
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Label4.Text = "X"
        Me.Button1.Enabled = False
        Me.Button2.Enabled = False
        If Me.Label4.Text = "O" And Me.Label5.Text = "O" And Me.Label6.Text = "O" Then
            MessageBox.Show("Nice")
            Me.Label8.Visible = True
            Me.Label8.Text = "3"
        ElseIf Label4.Text = "O" And Me.Label5.Text = "X" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "O" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "X" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "O" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "O" And Me.Label5.Text = "X" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "O" And Me.Label5.Text = "O" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "X" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "0"
            MessageBox.Show("Try Again")
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Label5.Text = "X"
        Me.Button3.Enabled = False
        Me.Button4.Enabled = False
        If Me.Label4.Text = "O" And Me.Label5.Text = "O" And Me.Label6.Text = "O" Then
            MessageBox.Show("Nice")
            Me.Label8.Visible = True
            Me.Label8.Text = "3"
        ElseIf Label4.Text = "O" And Me.Label5.Text = "X" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "O" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "X" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "O" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "O" And Me.Label5.Text = "X" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "O" And Me.Label5.Text = "O" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "X" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "0"
        End If
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Label6.Text = "X"
        Me.Button5.Enabled = False
        Me.Button6.Enabled = False
        If Me.Label4.Text = "O" And Me.Label5.Text = "O" And Me.Label6.Text = "O" Then
            MessageBox.Show("Nice")
            Me.Label8.Visible = True
            Me.Label8.Text = "3"
        ElseIf Label4.Text = "O" And Me.Label5.Text = "X" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "O" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "X" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "O" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "1"
        ElseIf Label4.Text = "O" And Me.Label5.Text = "X" And Me.Label6.Text = "O" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "O" And Me.Label5.Text = "O" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "2"
        ElseIf Label4.Text = "X" And Me.Label5.Text = "X" And Me.Label6.Text = "X" Then
            MessageBox.Show("Try Again")
            Me.Label8.Visible = True
            Me.Label8.Text = "0"
        End If
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Me.Button1.Enabled = True
        Me.Button2.Enabled = True
        Me.Button3.Enabled = True
        Me.Button4.Enabled = True
        Me.Button5.Enabled = True
        Me.Button6.Enabled = True
        Me.Label4.Text = "Y"
        Me.Label5.Text = "Y"
        Me.Label6.Text = "Y"
        Me.Label8.Visible = False
        Me.Label8.Text = " "
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Me.Button1.Enabled = True
        Me.Button2.Enabled = True
        Me.Button3.Enabled = True
        Me.Button4.Enabled = True
        Me.Button5.Enabled = True
        Me.Button6.Enabled = True
        Me.Label4.Text = "Y"
        Me.Label5.Text = "Y"
        Me.Label6.Text = "Y"
        Me.Label8.Visible = False
        Me.Label8.Text = " "
        Form7.Show()
        Me.Hide()
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Me.Button1.Enabled = True
        Me.Button2.Enabled = True
        Me.Button3.Enabled = True
        Me.Button4.Enabled = True
        Me.Button5.Enabled = True
        Me.Button6.Enabled = True
        Me.Label4.Text = "Y"
        Me.Label5.Text = "Y"
        Me.Label6.Text = "Y"
        Me.Label8.Visible = False
        Me.Label8.Text = " "
        Form7.Button2.Enabled = True
        Form7.Show()
        Me.Hide()
    End Sub
End Class