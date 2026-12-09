<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Injection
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Injection))
        Me.JSBox = New System.Windows.Forms.TextBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.WarningLabel = New System.Windows.Forms.Label()
        Me.WarningPanel = New System.Windows.Forms.Panel()
        Me.WarningCloseButton = New System.Windows.Forms.Button()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.WarningPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'JSBox
        '
        Me.JSBox.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.JSBox.Location = New System.Drawing.Point(0, 43)
        Me.JSBox.Multiline = True
        Me.JSBox.Name = "JSBox"
        Me.JSBox.Size = New System.Drawing.Size(747, 368)
        Me.JSBox.TabIndex = 0
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.VisCord.My.Resources.Resources.Warning
        Me.PictureBox1.Location = New System.Drawing.Point(8, 5)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(32, 32)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'WarningLabel
        '
        Me.WarningLabel.AutoSize = True
        Me.WarningLabel.Font = New System.Drawing.Font("Segoe UI Semibold", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WarningLabel.ForeColor = System.Drawing.Color.Yellow
        Me.WarningLabel.Location = New System.Drawing.Point(46, 8)
        Me.WarningLabel.Name = "WarningLabel"
        Me.WarningLabel.Size = New System.Drawing.Size(664, 26)
        Me.WarningLabel.TabIndex = 2
        Me.WarningLabel.Text = resources.GetString("WarningLabel.Text")
        '
        'WarningPanel
        '
        Me.WarningPanel.Controls.Add(Me.WarningCloseButton)
        Me.WarningPanel.Controls.Add(Me.PictureBox1)
        Me.WarningPanel.Controls.Add(Me.WarningLabel)
        Me.WarningPanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.WarningPanel.Location = New System.Drawing.Point(0, 0)
        Me.WarningPanel.Name = "WarningPanel"
        Me.WarningPanel.Size = New System.Drawing.Size(747, 44)
        Me.WarningPanel.TabIndex = 3
        '
        'WarningCloseButton
        '
        Me.WarningCloseButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.WarningCloseButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.WarningCloseButton.FlatAppearance.BorderSize = 0
        Me.WarningCloseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.WarningCloseButton.Image = Global.VisCord.My.Resources.Resources.WinClose
        Me.WarningCloseButton.Location = New System.Drawing.Point(728, 3)
        Me.WarningCloseButton.Name = "WarningCloseButton"
        Me.WarningCloseButton.Size = New System.Drawing.Size(16, 16)
        Me.WarningCloseButton.TabIndex = 33
        Me.ToolTip1.SetToolTip(Me.WarningCloseButton, "Dismiss")
        Me.WarningCloseButton.UseVisualStyleBackColor = False
        '
        'Injection
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(747, 411)
        Me.Controls.Add(Me.WarningPanel)
        Me.Controls.Add(Me.JSBox)
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(450, 450)
        Me.Name = "Injection"
        Me.ShowInTaskbar = False
        Me.Text = "Custom JavaScript"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.WarningPanel.ResumeLayout(False)
        Me.WarningPanel.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents JSBox As TextBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents WarningLabel As Label
    Friend WithEvents WarningPanel As Panel
    Friend WithEvents WarningCloseButton As Button
    Friend WithEvents ToolTip1 As ToolTip
End Class
