<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmOptimizer
   Inherits AuroraForm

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
      Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmOptimizer))
      navDock = New DockBar()
      lblTitle = New Label()
      lblSubtitle = New Label()
      lblBrand = New Label()
      lblElevation = New Label()
      host = New BackdropPanel()
      SuspendLayout()
      '
      ' navDock
      '
      navDock.Anchor = AnchorStyles.Bottom
      navDock.Location = New Point(306, 544)
      navDock.Name = "navDock"
      navDock.Size = New Size(404, 78)
      navDock.TabIndex = 0
      '
      ' lblTitle
      '
      lblTitle.AutoSize = True
      lblTitle.BackColor = Color.Transparent
      lblTitle.Font = New Font("Segoe UI Light", 30F)
      lblTitle.ForeColor = Color.White
      lblTitle.Location = New Point(30, 16)
      lblTitle.Name = "lblTitle"
      lblTitle.Text = "Title"
      '
      ' lblSubtitle
      '
      lblSubtitle.AutoSize = True
      lblSubtitle.BackColor = Color.Transparent
      lblSubtitle.Font = New Font("Segoe UI", 10.5F)
      lblSubtitle.ForeColor = Color.FromArgb(208, 206, 238)
      lblSubtitle.Location = New Point(38, 74)
      lblSubtitle.Name = "lblSubtitle"
      lblSubtitle.Text = "Subtitle"
      '
      ' lblBrand
      '
      lblBrand.Anchor = AnchorStyles.Top Or AnchorStyles.Right
      lblBrand.BackColor = Color.Transparent
      lblBrand.Font = New Font("Segoe UI Semibold", 9.75F)
      lblBrand.ForeColor = Color.White
      lblBrand.Location = New Point(616, 30)
      lblBrand.Name = "lblBrand"
      lblBrand.Size = New Size(364, 22)
      lblBrand.Text = "SysOptimizer"
      lblBrand.TextAlign = ContentAlignment.MiddleRight
      '
      ' lblElevation
      '
      lblElevation.Anchor = AnchorStyles.Top Or AnchorStyles.Right
      lblElevation.BackColor = Color.Transparent
      lblElevation.Font = New Font("Segoe UI", 8.75F)
      lblElevation.ForeColor = Color.FromArgb(150, 148, 196)
      lblElevation.Location = New Point(616, 52)
      lblElevation.Name = "lblElevation"
      lblElevation.Size = New Size(364, 20)
      lblElevation.Text = "Administrator"
      lblElevation.TextAlign = ContentAlignment.MiddleRight
      '
      ' host
      '
      host.Dock = DockStyle.Fill
      host.Name = "host"
      host.Padding = New Padding(36, 112, 36, 108)
      host.TabIndex = 1
      '
      ' frmOptimizer
      '
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(1016, 640)
      Controls.Add(navDock)
      Controls.Add(lblTitle)
      Controls.Add(lblSubtitle)
      Controls.Add(lblBrand)
      Controls.Add(lblElevation)
      Controls.Add(host)
      Icon = CType(resources.GetObject("$this.Icon"), Icon)
      Margin = New Padding(4, 3, 4, 3)
      MinimumSize = New Size(860, 600)
      Name = "frmOptimizer"
      StartPosition = FormStartPosition.CenterScreen
      Text = "frmOptimizer"
      ResumeLayout(False)
      PerformLayout()

   End Sub

   Friend WithEvents navDock As DockBar
   Friend WithEvents lblTitle As Label
   Friend WithEvents lblSubtitle As Label
   Friend WithEvents lblBrand As Label
   Friend WithEvents lblElevation As Label
   Friend WithEvents host As BackdropPanel
End Class
