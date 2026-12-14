<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class About
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(About))
        Me.linkLabelContribute = New System.Windows.Forms.LinkLabel()
        Me.labelLicense = New System.Windows.Forms.Label()
        Me.labelVersion = New System.Windows.Forms.Label()
        Me.AppPic = New System.Windows.Forms.PictureBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.BannerIco = New System.Windows.Forms.PictureBox()
        Me.VerInfo = New System.Windows.Forms.Label()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        CType(Me.AppPic, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.BannerIco, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.SuspendLayout()
        '
        'linkLabelContribute
        '
        Me.linkLabelContribute.ActiveLinkColor = System.Drawing.Color.Aqua
        Me.linkLabelContribute.AutoSize = True
        Me.linkLabelContribute.BackColor = System.Drawing.Color.Transparent
        Me.linkLabelContribute.LinkColor = System.Drawing.Color.White
        Me.linkLabelContribute.Location = New System.Drawing.Point(248, 251)
        Me.linkLabelContribute.Name = "linkLabelContribute"
        Me.linkLabelContribute.Size = New System.Drawing.Size(63, 13)
        Me.linkLabelContribute.TabIndex = 5
        Me.linkLabelContribute.TabStop = True
        Me.linkLabelContribute.Text = "Contribute"
        '
        'labelLicense
        '
        Me.labelLicense.AutoSize = True
        Me.labelLicense.BackColor = System.Drawing.Color.Transparent
        Me.labelLicense.ForeColor = System.Drawing.Color.White
        Me.labelLicense.Location = New System.Drawing.Point(169, 179)
        Me.labelLicense.Name = "labelLicense"
        Me.labelLicense.Size = New System.Drawing.Size(220, 52)
        Me.labelLicense.TabIndex = 7
        Me.labelLicense.Text = "A lightweight Discord client for Windows" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "systems using WebView2." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Licensed und" &
    "er GPLv3"
        Me.labelLicense.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'labelVersion
        '
        Me.labelVersion.AutoSize = True
        Me.labelVersion.BackColor = System.Drawing.Color.Transparent
        Me.labelVersion.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.labelVersion.ForeColor = System.Drawing.Color.White
        Me.labelVersion.Location = New System.Drawing.Point(222, 143)
        Me.labelVersion.Name = "labelVersion"
        Me.labelVersion.Size = New System.Drawing.Size(114, 21)
        Me.labelVersion.TabIndex = 6
        Me.labelVersion.Text = "VisCord 0.0.0.0"
        '
        'AppPic
        '
        Me.AppPic.BackColor = System.Drawing.Color.Transparent
        Me.AppPic.Image = Global.VisCord.My.Resources.Resources.Discord_Big
        Me.AppPic.Location = New System.Drawing.Point(255, 83)
        Me.AppPic.Name = "AppPic"
        Me.AppPic.Size = New System.Drawing.Size(48, 48)
        Me.AppPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.AppPic.TabIndex = 4
        Me.AppPic.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.BannerIco)
        Me.Panel1.Controls.Add(Me.VerInfo)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(590, 53)
        Me.Panel1.TabIndex = 8
        '
        'BannerIco
        '
        Me.BannerIco.Image = Global.VisCord.My.Resources.Resources.Discord_Big
        Me.BannerIco.Location = New System.Drawing.Point(12, 10)
        Me.BannerIco.Name = "BannerIco"
        Me.BannerIco.Size = New System.Drawing.Size(32, 32)
        Me.BannerIco.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.BannerIco.TabIndex = 8
        Me.BannerIco.TabStop = False
        '
        'VerInfo
        '
        Me.VerInfo.AutoSize = True
        Me.VerInfo.BackColor = System.Drawing.Color.Transparent
        Me.VerInfo.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.VerInfo.Location = New System.Drawing.Point(50, 11)
        Me.VerInfo.Name = "VerInfo"
        Me.VerInfo.Size = New System.Drawing.Size(149, 30)
        Me.VerInfo.TabIndex = 2
        Me.VerInfo.Text = "VisCord 0.0.0.0"
        Me.VerInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Location = New System.Drawing.Point(12, 59)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(566, 372)
        Me.TabControl1.TabIndex = 19
        '
        'TabPage1
        '
        Me.TabPage1.BackColor = System.Drawing.Color.Black
        Me.TabPage1.Controls.Add(Me.TextBox1)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(558, 346)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "What's New?"
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.Color.Black
        Me.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox1.ForeColor = System.Drawing.Color.White
        Me.TextBox1.Location = New System.Drawing.Point(0, 0)
        Me.TextBox1.Multiline = True
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.ReadOnly = True
        Me.TextBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TextBox1.Size = New System.Drawing.Size(558, 346)
        Me.TextBox1.TabIndex = 18
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.Color.Black
        Me.TabPage2.Controls.Add(Me.AppPic)
        Me.TabPage2.Controls.Add(Me.labelLicense)
        Me.TabPage2.Controls.Add(Me.labelVersion)
        Me.TabPage2.Controls.Add(Me.linkLabelContribute)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(558, 346)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "About"
        '
        'About
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.VisCord.My.Resources.Resources.gradient
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(590, 443)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.Panel1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "About"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "About VisCord"
        CType(Me.AppPic, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.BannerIco, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Private WithEvents linkLabelContribute As LinkLabel
    Private WithEvents labelLicense As Label
    Friend WithEvents labelVersion As Label
    Friend WithEvents AppPic As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents BannerIco As PictureBox
    Friend WithEvents VerInfo As Label
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TabPage2 As TabPage
End Class
