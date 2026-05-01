Public Class Form5
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Label1.Text = "B"
        Me.Button6.Enabled = False
        If Me.Label1.Text = "B" And Me.Label2.Text = "U" And Me.Label3.Text = "G" Then
            MessageBox.Show("Nice")
            Me.Button13.Enabled = True
        End If
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Me.Label2.Text = "U"
        Me.Button11.Enabled = False
        If Me.Label1.Text = "B" And Me.Label2.Text = "U" And Me.Label3.Text = "G" Then
            MessageBox.Show("Nice")
            Me.Button13.Enabled = True
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Label3.Text = "G"
        Me.Button3.Enabled = False
        If Me.Label1.Text = "B" And Me.Label2.Text = "U" And Me.Label3.Text = "G" Then
            MessageBox.Show("Nice")
            Me.Button13.Enabled = True
        End If
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        If Me.Label6.Visible = False And Me.Label7.Visible = False And Me.Label8.Visible = False Then
            Me.Label6.Visible = True
        ElseIf Me.Label6.Visible = True And Me.Label7.Visible = False And Me.Label8.Visible = False Then
            Me.Label7.Visible = True
        ElseIf Me.Label6.Visible = True And Me.Label7.Visible = True And Me.Label8.Visible = False Then
            Me.Label8.Visible = True
            MessageBox.Show("Game Over")
            Me.Label6.Visible = False
            Me.Label7.Visible = False
            Me.Label8.Visible = False
            Me.Label1.Text = "_"
            Me.Label2.Text = "_"
            Me.Label3.Text = "_"


            Me.Button1.Enabled = True
            Me.Button2.Enabled = True
            Me.Button3.Enabled = True
            Me.Button4.Enabled = True
            Me.Button5.Enabled = True
            Me.Button6.Enabled = True
            Me.Button7.Enabled = True
            Me.Button8.Enabled = True
            Me.Button10.Enabled = True
            Me.Button11.Enabled = True
            Form3.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If Me.Label6.Visible = False And Me.Label7.Visible = False And Me.Label8.Visible = False Then
            Me.Label6.Visible = True
        ElseIf Me.Label6.Visible = True And Me.Label7.Visible = False And Me.Label8.Visible = False Then
            Me.Label7.Visible = True
        ElseIf Me.Label6.Visible = True And Me.Label7.Visible = True And Me.Label8.Visible = False Then
            Me.Label8.Visible = True
            MessageBox.Show("Game Over")
            Me.Label6.Visible = False
            Me.Label7.Visible = False
            Me.Label8.Visible = False
            Me.Label1.Text = "_"
            Me.Label2.Text = "_"
            Me.Label3.Text = "_"


            Me.Button1.Enabled = True
            Me.Button2.Enabled = True
            Me.Button3.Enabled = True
            Me.Button4.Enabled = True
            Me.Button5.Enabled = True
            Me.Button6.Enabled = True
            Me.Button7.Enabled = True
            Me.Button8.Enabled = True
            Me.Button10.Enabled = True
            Me.Button11.Enabled = True
            Form3.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If Me.Label6.Visible = False And Me.Label7.Visible = False And Me.Label8.Visible = False Then
            Me.Label6.Visible = True
        ElseIf Me.Label6.Visible = True And Me.Label7.Visible = False And Me.Label8.Visible = False Then
            Me.Label7.Visible = True
        ElseIf Me.Label6.Visible = True And Me.Label7.Visible = True And Me.Label8.Visible = False Then
            Me.Label8.Visible = True
            MessageBox.Show("Game Over")
            Me.Label6.Visible = False
            Me.Label7.Visible = False
            Me.Label8.Visible = False
            Me.Label1.Text = "_"
            Me.Label2.Text = "_"
            Me.Label3.Text = "_"


            Me.Button1.Enabled = True
            Me.Button2.Enabled = True
            Me.Button3.Enabled = True
            Me.Button4.Enabled = True
            Me.Button5.Enabled = True
            Me.Button6.Enabled = True
            Me.Button7.Enabled = True
            Me.Button8.Enabled = True
            Me.Button10.Enabled = True
            Me.Button11.Enabled = True
            Form3.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        If Me.Label6.Visible = False And Me.Label7.Visible = False And Me.Label8.Visible = False Then
            Me.Label6.Visible = True
        ElseIf Me.Label6.Visible = True And Me.Label7.Visible = False And Me.Label8.Visible = False Then
            Me.Label7.Visible = True
        ElseIf Me.Label6.Visible = True And Me.Label7.Visible = True And Me.Label8.Visible = False Then
            Me.Label8.Visible = True
            MessageBox.Show("Game Over")
            Me.Label6.Visible = False
            Me.Label7.Visible = False
            Me.Label8.Visible = False
            Me.Label1.Text = "_"
            Me.Label2.Text = "_"
            Me.Label3.Text = "_"


            Me.Button1.Enabled = True
            Me.Button2.Enabled = True
            Me.Button3.Enabled = True
            Me.Button4.Enabled = True
            Me.Button5.Enabled = True
            Me.Button6.Enabled = True
            Me.Button7.Enabled = True
            Me.Button8.Enabled = True
            Me.Button10.Enabled = True
            Me.Button11.Enabled = True
            Form3.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Me.Label6.Visible = False And Me.Label7.Visible = False And Me.Label8.Visible = False Then
            Me.Label6.Visible = True
        ElseIf Me.Label6.Visible = True And Me.Label7.Visible = False And Me.Label8.Visible = False Then
            Me.Label7.Visible = True
        ElseIf Me.Label6.Visible = True And Me.Label7.Visible = True And Me.Label8.Visible = False Then
            Me.Label8.Visible = True
            MessageBox.Show("Game Over")
            Me.Label6.Visible = False
            Me.Label7.Visible = False
            Me.Label8.Visible = False
            Me.Label1.Text = "_"
            Me.Label2.Text = "_"
            Me.Label3.Text = "_"


            Me.Button1.Enabled = True
            Me.Button2.Enabled = True
            Me.Button3.Enabled = True
            Me.Button4.Enabled = True
            Me.Button5.Enabled = True
            Me.Button6.Enabled = True
            Me.Button7.Enabled = True
            Me.Button8.Enabled = True
            Me.Button10.Enabled = True
            Me.Button11.Enabled = True
            Form3.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        If Me.Label6.Visible = False And Me.Label7.Visible = False And Me.Label8.Visible = False Then
            Me.Label6.Visible = True
        ElseIf Me.Label6.Visible = True And Me.Label7.Visible = False And Me.Label8.Visible = False Then
            Me.Label7.Visible = True
        ElseIf Me.Label6.Visible = True And Me.Label7.Visible = True And Me.Label8.Visible = False Then
            Me.Label8.Visible = True
            MessageBox.Show("Game Over")
            Me.Label6.Visible = False
            Me.Label7.Visible = False
            Me.Label8.Visible = False
            Me.Label1.Text = "_"
            Me.Label2.Text = "_"
            Me.Label3.Text = "_"


            Me.Button1.Enabled = True
            Me.Button2.Enabled = True
            Me.Button3.Enabled = True
            Me.Button4.Enabled = True
            Me.Button5.Enabled = True
            Me.Button6.Enabled = True
            Me.Button7.Enabled = True
            Me.Button8.Enabled = True
            Me.Button10.Enabled = True
            Me.Button11.Enabled = True
            Form3.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Me.Label6.Visible = False And Me.Label7.Visible = False And Me.Label8.Visible = False Then
            Me.Label6.Visible = True
        ElseIf Me.Label6.Visible = True And Me.Label7.Visible = False And Me.Label8.Visible = False Then
            Me.Label7.Visible = True
        ElseIf Me.Label6.Visible = True And Me.Label7.Visible = True And Me.Label8.Visible = False Then
            Me.Label8.Visible = True
            MessageBox.Show("Game Over")
            Me.Label6.Visible = False
            Me.Label7.Visible = False
            Me.Label8.Visible = False
            Me.Label1.Text = "_"
            Me.Label2.Text = "_"
            Me.Label3.Text = "_"


            Me.Button1.Enabled = True
            Me.Button2.Enabled = True
            Me.Button3.Enabled = True
            Me.Button4.Enabled = True
            Me.Button5.Enabled = True
            Me.Button6.Enabled = True
            Me.Button7.Enabled = True
            Me.Button8.Enabled = True
            Me.Button10.Enabled = True
            Me.Button11.Enabled = True
            Form3.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Me.Label1.Text = "_"
        Me.Label2.Text = "_"
        Me.Label3.Text = "_"
        Me.Label6.Visible = False
        Me.Label7.Visible = False
        Me.Label8.Visible = False

        Me.Button1.Enabled = True
        Me.Button2.Enabled = True
        Me.Button3.Enabled = True
        Me.Button4.Enabled = True
        Me.Button5.Enabled = True
        Me.Button6.Enabled = True
        Me.Button7.Enabled = True
        Me.Button8.Enabled = True
        Me.Button10.Enabled = True
        Me.Button11.Enabled = True
        Form3.Show()
        Me.Hide()
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Me.Label1.Text = "_"
        Me.Label2.Text = "_"
        Me.Label3.Text = "_"
        Me.Label6.Visible = False
        Me.Label7.Visible = False
        Me.Label8.Visible = False

        Me.Button1.Enabled = True
        Me.Button2.Enabled = True
        Me.Button3.Enabled = True
        Me.Button4.Enabled = True
        Me.Button5.Enabled = True
        Me.Button6.Enabled = True
        Me.Button7.Enabled = True
        Me.Button8.Enabled = True
        Me.Button10.Enabled = True
        Me.Button11.Enabled = True
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Me.Label1.Text = "_"
        Me.Label2.Text = "_"
        Me.Label3.Text = "_"
        Me.Label6.Visible = False
        Me.Label7.Visible = False
        Me.Label8.Visible = False

        Me.Button1.Enabled = True
        Me.Button2.Enabled = True
        Me.Button3.Enabled = True
        Me.Button4.Enabled = True
        Me.Button5.Enabled = True
        Me.Button6.Enabled = True
        Me.Button7.Enabled = True
        Me.Button8.Enabled = True
        Me.Button10.Enabled = True
        Me.Button11.Enabled = True
        Form3.Show()
        Form3.Button3.Enabled = True
        Me.Hide()
    End Sub

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class