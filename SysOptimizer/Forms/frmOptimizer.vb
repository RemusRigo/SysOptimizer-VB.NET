'--------------------------------------------------------------------------------------------------
' SysOptimizer: frmOptimizer.vb: Main form (Aurora UI)
'    © 2026 Remus Rigo
'       v1.1.20261129
'
'    The pages (frmFileSystem, frmApps, frmRegistry, frmRepair) are unchanged child forms.
'    They are created on first use, kept (so check states and running tasks survive switching)
'    and restyled at runtime by AuroraSkin.
'--------------------------------------------------------------------------------------------------

Imports System.Runtime.InteropServices

Public Class frmOptimizer

   <DllImport("dwmapi.dll")>
   Private Shared Function DwmSetWindowAttribute(hwnd As IntPtr, attr As Integer, ByRef value As Integer, size As Integer) As Integer
   End Function

   Private Class PageInfo
      Public Key As String
      Public Title As String
      Public Subtitle As String
      Public Factory As Func(Of Form)
      Public Instance As Form
   End Class

   Private ReadOnly _pages As New List(Of PageInfo)
   Private _current As PageInfo

   '-----------------------------------------------------------------------------------------------
   ' Pages: one dock item each, in this order
   Private Sub AddPage(key As String, glyph As String, dockText As String, title As String, subtitle As String, factory As Func(Of Form))
      _pages.Add(New PageInfo With {.Key = key, .Title = title, .Subtitle = subtitle, .Factory = factory})
      navDock.AddItem(glyph, dockText)
   End Sub

   Private Sub frmOptimizer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Me.Text = appTitle
      Aurora.Attach(Me)

      AddPage("FileSystem", AuroraIcons.Folder, "File System", "File System", "Windows services you can stop or disable.", Function() New frmFileSystem)
      AddPage("Apps", AuroraIcons.AllApps, "Apps", "Apps", "Policies for built-in apps such as Microsoft Edge.", Function() New frmApps)
      AddPage("Registry", AuroraIcons.Document, "Registry", "Registry", "Tips, suggestions and other Windows settings.", Function() New frmRegistry)
      AddPage("Repair", AuroraIcons.Repair, "Repair", "Repair", "Reset caches and repair Windows components.", Function() New frmRepair)

      lblBrand.Text = $"{appName}  {appVersion}"
      If IsAppElevated() Then
         lblElevation.Text = "Running as administrator"
         lblElevation.ForeColor = Aurora.Green
      Else
         lblElevation.Text = "Standard user  ·  some options are hidden"
         lblElevation.ForeColor = Aurora.Orange
      End If

      CenterDock()
      navDock.SelectedIndex = 0
   End Sub

   Protected Overrides Sub OnHandleCreated(e As EventArgs)
      MyBase.OnHandleCreated(e)
      ' Dark title bar (Windows 10 1809+) and matching caption colour (Windows 11)
      Dim dark = 1
      Dim caption = Aurora.BaseColor.R Or (CInt(Aurora.BaseColor.G) << 8) Or (CInt(Aurora.BaseColor.B) << 16)
      DwmSetWindowAttribute(Handle, 20, dark, 4)
      DwmSetWindowAttribute(Handle, 35, caption, 4)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Show a page by key ("FileSystem", "Apps", "Registry", "Repair")
   Public Sub ProcessOptions(path As String)
      Dim index = _pages.FindIndex(Function(p) p.Key = path)
      If index >= 0 Then navDock.SelectedIndex = index
   End Sub

   Private Sub navDock_SelectedIndexChanged(sender As Object, e As EventArgs) Handles navDock.SelectedIndexChanged
      ShowPage(_pages(navDock.SelectedIndex))
   End Sub

   Private Sub ShowPage(page As PageInfo)
      If page Is _current Then Return

      Dim firstTime = page.Instance Is Nothing
      If firstTime Then
         Dim frm = page.Factory.Invoke()
         frm.TopLevel = False
         frm.FormBorderStyle = FormBorderStyle.None
         frm.Dock = DockStyle.Fill
         host.Controls.Add(frm)
         page.Instance = frm
      End If

      host.SuspendLayout()
      page.Instance.Show()
      page.Instance.BringToFront()
      If firstTime Then AuroraSkin.ApplyToPage(page.Instance)   ' after Show, so the page's Load has run
      _current?.Instance?.Hide()
      _current = page
      host.ResumeLayout()

      lblTitle.Text = page.Title
      lblSubtitle.Text = page.Subtitle
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Keyboard: Ctrl+1..4 jump to a page, Ctrl+Tab / Ctrl+Shift+Tab cycle
   Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
      Dim count = _pages.Count
      If count > 0 Then
         If keyData = (Keys.Control Or Keys.Tab) Then
            navDock.SelectedIndex = (navDock.SelectedIndex + 1) Mod count
            Return True
         ElseIf keyData = (Keys.Control Or Keys.Shift Or Keys.Tab) Then
            navDock.SelectedIndex = (navDock.SelectedIndex - 1 + count) Mod count
            Return True
         End If
         Dim key = keyData And Keys.KeyCode
         If (keyData And Keys.Modifiers) = Keys.Control AndAlso key >= Keys.D1 AndAlso key < Keys.D1 + count Then
            navDock.SelectedIndex = key - Keys.D1
            Return True
         End If
      End If
      Return MyBase.ProcessCmdKey(msg, keyData)
   End Function

   '-----------------------------------------------------------------------------------------------
   ' Layout
   Private Sub CenterDock()
      navDock.Location = New Point((ClientSize.Width - navDock.Width) \ 2, ClientSize.Height - navDock.Height - 18)
   End Sub

   Private Sub frmOptimizer_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
      If WindowState = FormWindowState.Minimized Then Return
      Aurora.Rebuild()
      CenterDock()
      Invalidate(True)
   End Sub

End Class
