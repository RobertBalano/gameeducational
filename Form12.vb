Public Class Form12
    Dim given As Integer
    Dim ans As Integer
    Dim final As Integer
    Private Sub Form12_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If Me.Button1.Enabled = True And Me.Button2.Enabled = True And Me.Button3.Enabled = True And Me.Button4.Enabled = True And Me.Button5.Enabled = True And Me.Button6.Enabled = True And Me.Button7.Enabled = True And Me.Button8.Enabled = True Then
            ans = Val(TextBox1.Text) + Val(TextBox3.Text)
            Me.TextBox2.Text = ans
            Me.Button1.Enabled = False
        ElseIf ans = ans Then
            ans = ans + Val(TextBox3.Text)
            Me.TextBox2.Text = ans
            Me.Button1.Enabled = False
        ElseIf Me.Button1.Enabled = False And Me.Button2.Enabled = False And Me.Button3.Enabled = False And Me.Button4.Enabled = False And Me.Button5.Enabled = False And Me.Button6.Enabled = False And Me.Button7.Enabled = False And Me.Button8.Enabled = False Then
            MessageBox.Show("Try Again")
        End If
        If Me.TextBox2.Text = "4" Then
            MessageBox.Show("Conrats on beating the game!")
            Me.Button1.Enabled = True
            Me.Button2.Enabled = True
            Me.Button3.Enabled = True
            Me.Button4.Enabled = True
            Me.Button5.Enabled = True
            Me.Button6.Enabled = True
            Me.Button7.Enabled = True
            Me.Button8.Enabled = True
            Me.TextBox2.Text = "0"
            Form16.Show()
            Me.Hide()
        End If


    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Me.Button1.Enabled = True And Me.Button2.Enabled = True And Me.Button3.Enabled = True And Me.Button4.Enabled = True And Me.Button5.Enabled = True And Me.Button6.Enabled = True And Me.Button7.Enabled = True And Me.Button8.Enabled = True Then
            ans = Val(TextBox1.Text) / Val(TextBox4.Text)
            Me.TextBox2.Text = ans
            Me.Button2.Enabled = False
        ElseIf ans = ans Then
            ans = ans / Val(TextBox4.Text)
            Me.TextBox2.Text = ans
            Me.Button2.Enabled = False
        ElseIf Me.Button1.Enabled = False And Me.Button2.Enabled = False And Me.Button3.Enabled = False And Me.Button4.Enabled = False And Me.Button5.Enabled = False And Me.Button6.Enabled = False And Me.Button7.Enabled = False And Me.Button8.Enabled = False Then
            MessageBox.Show("Try Again")
        End If
        If Me.TextBox2.Text = "4" Then
            MessageBox.Show("Conrats on beating the game!")
            Me.Button1.Enabled = True
            Me.Button2.Enabled = True
            Me.Button3.Enabled = True
            Me.Button4.Enabled = True
            Me.Button5.Enabled = True
            Me.Button6.Enabled = True
            Me.Button7.Enabled = True
            Me.Button8.Enabled = True
            Me.TextBox2.Text = "0"
            Form16.Show()
            Me.Hide()
        End If

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If Me.Button1.Enabled = True And Me.Button2.Enabled = True And Me.Button3.Enabled = True And Me.Button4.Enabled = True And Me.Button5.Enabled = True And Me.Button6.Enabled = True And Me.Button7.Enabled = True And Me.Button8.Enabled = True Then
            ans = Val(TextBox1.Text) * Val(TextBox5.Text)
            Me.TextBox2.Text = ans
            Me.Button3.Enabled = False
        ElseIf ans = ans Then
            ans = ans * Val(TextBox5.Text)
            Me.TextBox2.Text = ans
            Me.Button3.Enabled = False
        ElseIf Me.Button1.Enabled = False And Me.Button2.Enabled = False And Me.Button3.Enabled = False And Me.Button4.Enabled = False And Me.Button5.Enabled = False And Me.Button6.Enabled = False And Me.Button7.Enabled = False And Me.Button8.Enabled = False Then
            MessageBox.Show("Try Again")
        End If
        If Me.TextBox2.Text = "4" Then
            MessageBox.Show("Conrats on beating the game!")
            Me.Button1.Enabled = True
            Me.Button2.Enabled = True
            Me.Button3.Enabled = True
            Me.Button4.Enabled = True
            Me.Button5.Enabled = True
            Me.Button6.Enabled = True
            Me.Button7.Enabled = True
            Me.Button8.Enabled = True
            Me.TextBox2.Text = "0"
            Form16.Show()
            Me.Hide()
        End If

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If Me.Button1.Enabled = True And Me.Button2.Enabled = True And Me.Button3.Enabled = True And Me.Button4.Enabled = True And Me.Button5.Enabled = True And Me.Button6.Enabled = True And Me.Button7.Enabled = True And Me.Button8.Enabled = True Then
            ans = Val(TextBox1.Text) - Val(TextBox6.Text)
            Me.TextBox2.Text = ans
            Me.Button4.Enabled = False
        ElseIf ans = ans Then
            ans = ans - Val(TextBox6.Text)
            Me.TextBox2.Text = ans
            Me.Button4.Enabled = False
        ElseIf Me.Button1.Enabled = False And Me.Button2.Enabled = False And Me.Button3.Enabled = False And Me.Button4.Enabled = False And Me.Button5.Enabled = False And Me.Button6.Enabled = False And Me.Button7.Enabled = False And Me.Button8.Enabled = False Then
            MessageBox.Show("Try Again")
        End If
        If Me.TextBox2.Text = "4" Then
            MessageBox.Show("Conrats on beating the game!")
            Me.Button1.Enabled = True
            Me.Button2.Enabled = True
            Me.Button3.Enabled = True
            Me.Button4.Enabled = True
            Me.Button5.Enabled = True
            Me.Button6.Enabled = True
            Me.Button7.Enabled = True
            Me.Button8.Enabled = True
            Me.TextBox2.Text = "0"
            Form16.Show()
            Me.Hide()
        End If

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click

        If Me.Button1.Enabled = True And Me.Button2.Enabled = True And Me.Button3.Enabled = True And Me.Button4.Enabled = True And Me.Button5.Enabled = True And Me.Button6.Enabled = True And Me.Button7.Enabled = True And Me.Button8.Enabled = True Then
            ans = Val(TextBox1.Text) + Val(TextBox7.Text)
            Me.TextBox2.Text = ans
            Me.Button5.Enabled = False
        ElseIf ans = ans Then
            ans = ans + Val(TextBox7.Text)
            Me.TextBox2.Text = ans
            Me.Button5.Enabled = False
        ElseIf Me.Button1.Enabled = False And Me.Button2.Enabled = False And Me.Button3.Enabled = False And Me.Button4.Enabled = False And Me.Button5.Enabled = False And Me.Button6.Enabled = False And Me.Button7.Enabled = False And Me.Button8.Enabled = False Then
            MessageBox.Show("Try Again")
        End If
        If Me.TextBox2.Text = "4" Then
            MessageBox.Show("Conrats on beating the game!")
            Me.Button1.Enabled = True
            Me.Button2.Enabled = True
            Me.Button3.Enabled = True
            Me.Button4.Enabled = True
            Me.Button5.Enabled = True
            Me.Button6.Enabled = True
            Me.Button7.Enabled = True
            Me.Button8.Enabled = True
            Me.TextBox2.Text = "0"
            Form16.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If Me.Button1.Enabled = True And Me.Button2.Enabled = True And Me.Button3.Enabled = True And Me.Button4.Enabled = True And Me.Button5.Enabled = True And Me.Button6.Enabled = True And Me.Button7.Enabled = True And Me.Button8.Enabled = True Then
            ans = Val(TextBox1.Text) / Val(TextBox8.Text)
            Me.TextBox2.Text = ans
            Me.Button6.Enabled = False
        ElseIf ans = ans Then
            ans = ans / Val(TextBox8.Text)
            Me.TextBox2.Text = ans
            Me.Button6.Enabled = False
        ElseIf Me.Button1.Enabled = False And Me.Button2.Enabled = False And Me.Button3.Enabled = False And Me.Button4.Enabled = False And Me.Button5.Enabled = False And Me.Button6.Enabled = False And Me.Button7.Enabled = False And Me.Button8.Enabled = False Then
            MessageBox.Show("Try Again")
        End If
        If Me.TextBox2.Text = "4" Then
            MessageBox.Show("Conrats on beating the game!")
            Me.Button1.Enabled = True
            Me.Button2.Enabled = True
            Me.Button3.Enabled = True
            Me.Button4.Enabled = True
            Me.Button5.Enabled = True
            Me.Button6.Enabled = True
            Me.Button7.Enabled = True
            Me.Button8.Enabled = True
            Me.TextBox2.Text = "0"
            Form16.Show()
            Me.Hide()
        End If

    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        If Me.Button1.Enabled = True And Me.Button2.Enabled = True And Me.Button3.Enabled = True And Me.Button4.Enabled = True And Me.Button5.Enabled = True And Me.Button6.Enabled = True And Me.Button7.Enabled = True And Me.Button8.Enabled = True Then
            ans = Val(TextBox1.Text) * Val(TextBox9.Text)
            Me.TextBox2.Text = ans
            Me.Button7.Enabled = False
        ElseIf ans = ans Then
            ans = ans * Val(TextBox9.Text)
            Me.TextBox2.Text = ans
            Me.Button7.Enabled = False
        ElseIf Me.Button1.Enabled = False And Me.Button2.Enabled = False And Me.Button3.Enabled = False And Me.Button4.Enabled = False And Me.Button5.Enabled = False And Me.Button6.Enabled = False And Me.Button7.Enabled = False And Me.Button8.Enabled = False Then
            MessageBox.Show("Try Again")
        End If
        If Me.TextBox2.Text = "4" Then
            MessageBox.Show("Conrats on beating the game!")
            Me.Button1.Enabled = True
            Me.Button2.Enabled = True
            Me.Button3.Enabled = True
            Me.Button4.Enabled = True
            Me.Button5.Enabled = True
            Me.Button6.Enabled = True
            Me.Button7.Enabled = True
            Me.Button8.Enabled = True
            Me.TextBox2.Text = "0"
            Form16.Show()
            Me.Hide()
        End If

    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        If Me.Button1.Enabled = True And Me.Button2.Enabled = True And Me.Button3.Enabled = True And Me.Button4.Enabled = True And Me.Button5.Enabled = True And Me.Button6.Enabled = True And Me.Button7.Enabled = True And Me.Button8.Enabled = True Then
            ans = Val(TextBox1.Text) - Val(TextBox10.Text)
            Me.TextBox2.Text = ans
            Me.Button8.Enabled = False
        ElseIf ans = ans Then
            ans = ans - Val(TextBox10.Text)
            Me.TextBox2.Text = ans
            Me.Button8.Enabled = False
        ElseIf Me.Button1.Enabled = False And Me.Button2.Enabled = False And Me.Button3.Enabled = False And Me.Button4.Enabled = False And Me.Button5.Enabled = False And Me.Button6.Enabled = False And Me.Button7.Enabled = False And Me.Button8.Enabled = False Then
            MessageBox.Show("Try Again")
        End If
        If Me.TextBox2.Text = "4" Then
            MessageBox.Show("Conrats on beating the game!")
            Me.Button1.Enabled = True
            Me.Button2.Enabled = True
            Me.Button3.Enabled = True
            Me.Button4.Enabled = True
            Me.Button5.Enabled = True
            Me.Button6.Enabled = True
            Me.Button7.Enabled = True
            Me.Button8.Enabled = True
            Me.TextBox2.Text = "0"
            Form16.Show()
            Me.Hide()
        End If

    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Me.Button1.Enabled = True
        Me.Button2.Enabled = True
        Me.Button3.Enabled = True
        Me.Button4.Enabled = True
        Me.Button5.Enabled = True
        Me.Button6.Enabled = True
        Me.Button7.Enabled = True
        Me.Button8.Enabled = True
        Form16.Show()
        Me.Hide()
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Me.Button1.Enabled = True
        Me.Button2.Enabled = True
        Me.Button3.Enabled = True
        Me.Button4.Enabled = True
        Me.Button5.Enabled = True
        Me.Button6.Enabled = True
        Me.Button7.Enabled = True
        Me.Button8.Enabled = True
        Me.TextBox2.Text = "0"
    End Sub


End Class