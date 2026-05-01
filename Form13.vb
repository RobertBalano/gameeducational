Public Class Form13
    ' Define a simple class to represent a player score
    Public Class PlayerScore
        Public Property PlayerName As String
        Public Property Score As Integer
    End Class

    ' List to store player scores
    Dim leaderboard As New List(Of PlayerScore)()

    Private Sub PLAYER_Click(sender As Object, e As EventArgs) Handles PLAYER.Click
        ' Add a sample score to the leaderboard
        Dim playerName As String = TextBox1.Text
        Dim score As Integer

        If Integer.TryParse(TextBox2.Text, score) Then
            ' Create a new PlayerScore object
            Dim newScore As New PlayerScore() With {
                .PlayerName = playerName,
                .Score = score
            }

            ' Add the new score to the leaderboard
            leaderboard.Add(newScore)
            MessageBox.Show($"Score for {playerName} added successfully.")
        Else
            MessageBox.Show("Invalid score. Please enter a valid integer.")
        End If
    End Sub

    Private Sub TIME_Click(sender As Object, e As EventArgs) Handles TIME.Click
        ' Sort the leaderboard by score (descending) and display it in a MessageBox
        Dim sortedLeaderboard = leaderboard.OrderByDescending(Function(x) x.Score).Take(10)
        Dim leaderboardMessage As String = "Top 10 Leaderboard:" & Environment.NewLine

        For Each playerScore In sortedLeaderboard
            leaderboardMessage &= $"{playerScore.PlayerName}: {playerScore.Score}" & Environment.NewLine
        Next

        MessageBox.Show(leaderboardMessage)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles TIME.Click

    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Form13_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub


    Private Sub PLAY_Click(sender As Object, e As EventArgs) Handles PLAY.Click
        ' Close Form2 and show Form1 again
        Me.Close()
        Form1.Show()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim endTime As DateTime = DateTime.Now
        Dim timeDifference As TimeSpan = endTime - TimingManager.startTime
        Label3.Text = $"Time elapsed: {timeDifference.Hours} hours, {timeDifference.Minutes} minutes,{timeDifference.Seconds} seconds"
    End Sub
End Class
