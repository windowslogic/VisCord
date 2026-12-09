Public Class Injection
    Private Sub Injection_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        My.Settings.AddNavJS = JSBox.Text
    End Sub

    Private Sub Injection_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        JSBox.Text = My.Settings.AddNavJS

        'Show warning for JavaScript use every time the form opens.
        WarningPanel.Visible = True
        JSBox.Dock = DockStyle.Bottom
    End Sub

    Private Sub WarningCloseButton_Click(sender As Object, e As EventArgs) Handles WarningCloseButton.Click

        'Close the warning and fill the form with the editor.
        WarningPanel.Visible = False
        JSBox.Dock = DockStyle.Fill
    End Sub
End Class