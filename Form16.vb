Imports System.Reflection.Emit

Public Class Form16
    ' Define a List to store player data
    Private playerList As New List(Of Player)

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim playerName As String = TextBox1.Text.Trim()

        If playerName <> "" Then
            ' Create a new player instance
            Dim newPlayer As New Player With {.Name = playerName, .Score = Label2.Text}
            Class2.PlayerList.Add(newPlayer)

            ' Update the ListBox with the players
            UpdateLeaderboard()

            ' Clear the input TextBox
            TextBox1.Clear()
        Else
            MessageBox.Show("Please enter a player name.")
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If ListBox1.SelectedIndex <> -1 Then
            ' Remove the selected player from the list
            Class2.PlayerList.RemoveAt(ListBox1.SelectedIndex)

            ' Update the ListBox with the players
            UpdateLeaderboard()
        Else
            MessageBox.Show("Please select a player to remove.")
        End If
    End Sub

    Private Sub UpdateLeaderboard()
        Class2.PlayerList.Sort(Function(player1, player2) player1.Score.CompareTo(player2.Score))
        ' Clear the ListBox and add players from the list
        ListBox1.Items.Clear()
        For Each player In Class2.PlayerList
            ListBox1.Items.Add($"{player.Name} - Score: {player.Score}")
        Next
    End Sub

    Private Sub Form16_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
        Form1.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim endTime As DateTime = DateTime.Now
        Dim timeDifference As TimeSpan = endTime - TimingManager.startTime
        Label2.Text = $"{timeDifference.TotalSeconds}"
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox1.SelectedIndexChanged

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)

    End Sub
End Class