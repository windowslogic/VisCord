Public Class About
    Private Sub linkLabelContribute_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles linkLabelContribute.LinkClicked
        Process.Start("https://github.com/windowslogic/VisCord")
    End Sub

    Private Sub About_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'Load patch notes.
        Try
            Dim sr As System.IO.StreamReader = New System.IO.StreamReader("updatelog.vln")
            Dim newestpn As String = sr.ReadToEnd()
            TextBox1.Text = newestpn
        Catch
            TextBox1.Text = "Unable to get latest patch notes."
        End Try
    End Sub
End Class