'--------------------------------------------------------------------------------------------------
' SysOptimizer: Aurora.vb: "Aurora" UI - gradient backdrop, frosted-glass panels, floating dock
'    © 2026 Remus Rigo
'       v1.0.20261129
'
'    Aurora        : colours, the shared backdrop bitmap and drawing helpers
'    AuroraIcons   : Segoe MDL2 Assets glyphs
'    AuroraForm    : Form that paints the backdrop (main window)
'    BackdropPanel : Panel that paints the backdrop (page host)
'    GlassPanel    : frosted-glass container
'    GlassButton   : glass or gradient pill/round button
'    DockBar       : floating dock with a gliding gradient marker (page switcher)
'    AuroraSkin    : restyles an existing child form at runtime (no designer changes needed)
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports System.Reflection
Imports System.Runtime.InteropServices

Public NotInheritable Class Aurora

   Private Sub New()
   End Sub

   ' Text
   Public Shared ReadOnly TextBright As Color = Color.White
   Public Shared ReadOnly TextSoft As Color = Color.FromArgb(208, 206, 238)
   Public Shared ReadOnly TextFaint As Color = Color.FromArgb(150, 148, 196)

   ' Accents
   Public Shared ReadOnly Pink As Color = Color.FromArgb(236, 72, 153)
   Public Shared ReadOnly Orange As Color = Color.FromArgb(251, 146, 60)
   Public Shared ReadOnly Violet As Color = Color.FromArgb(139, 92, 246)
   Public Shared ReadOnly Cyan As Color = Color.FromArgb(56, 189, 248)
   Public Shared ReadOnly Green As Color = Color.FromArgb(16, 185, 129)

   ' Glass
   Public Shared ReadOnly GlassFill As Color = Color.FromArgb(22, 255, 255, 255)
   Public Shared ReadOnly GlassHover As Color = Color.FromArgb(38, 255, 255, 255)
   Public Shared ReadOnly GlassStrong As Color = Color.FromArgb(34, 255, 255, 255)

   ' Solid surfaces for controls that cannot be transparent (ListView, progress bar)
   Public Shared ReadOnly ListBack As Color = Color.FromArgb(34, 28, 62)
   Public Shared ReadOnly BarBack As Color = Color.FromArgb(44, 38, 78)
   Public Shared ReadOnly BarBorder As Color = Color.FromArgb(84, 78, 130)

   Public Shared ReadOnly BaseColor As Color = Color.FromArgb(17, 15, 42)
   Public Const IconFontName As String = "Segoe MDL2 Assets"

   Private Shared _host As Control
   Private Shared _backdrop As Bitmap

   ''' <summary>The window whose client area the backdrop covers (call once from the main form).</summary>
   Public Shared Sub Attach(host As Control)
      _host = host
      Rebuild()
   End Sub

   ''' <summary>Re-renders the backdrop when the window size changes.</summary>
   Public Shared Sub Rebuild()
      If _host Is Nothing Then Return
      Dim w = Math.Max(1, _host.ClientSize.Width)
      Dim h = Math.Max(1, _host.ClientSize.Height)
      If _backdrop IsNot Nothing AndAlso _backdrop.Width = w AndAlso _backdrop.Height = h Then Return

      Dim bmp As New Bitmap(w, h)
      Using g = Graphics.FromImage(bmp)
         PaintBackdrop(g, w, h)
      End Using
      Dim old = _backdrop
      _backdrop = bmp
      old?.Dispose()
   End Sub

   Private Shared Sub PaintBackdrop(g As Graphics, w As Integer, h As Integer)
      g.SmoothingMode = SmoothingMode.AntiAlias
      Using bg As New LinearGradientBrush(New Rectangle(0, 0, w, h), Color.FromArgb(15, 13, 38), Color.FromArgb(38, 22, 66), 35.0F)
         g.FillRectangle(bg, 0, 0, w, h)
      End Using
      Glow(g, Pink, 0.12F * w, 0.18F * h, 0.42F * w, 120)
      Glow(g, Cyan, 0.9F * w, 0.15F * h, 0.38F * w, 80)
      Glow(g, Violet, 0.35F * w, 0.95F * h, 0.45F * w, 110)
      Glow(g, Orange, 0.8F * w, 1.05F * h, 0.4F * w, 70)
   End Sub

   Private Shared Sub Glow(g As Graphics, c As Color, cx As Single, cy As Single, radius As Single, alpha As Integer)
      Using path As New GraphicsPath()
         path.AddEllipse(cx - radius, cy - radius, radius * 2, radius * 2)
         Using brush As New PathGradientBrush(path)
            brush.CenterColor = Color.FromArgb(alpha, c)
            brush.SurroundColors = {Color.FromArgb(0, c)}
            g.FillPath(brush, path)
         End Using
      End Using
   End Sub

   ''' <summary>Paints the part of the backdrop that lies behind <paramref name="ctl"/>.</summary>
   Public Shared Sub DrawBackdrop(g As Graphics, ctl As Control)
      g.Clear(BaseColor)
      If _backdrop Is Nothing OrElse _host Is Nothing OrElse Not ctl.IsHandleCreated OrElse Not _host.IsHandleCreated Then Return
      Dim offset = If(ctl Is _host, Point.Empty, _host.PointToClient(ctl.PointToScreen(Point.Empty)))
      g.DrawImageUnscaled(_backdrop, -offset.X, -offset.Y)
   End Sub

   Public Shared Function RoundedRect(r As RectangleF, radius As Single) As GraphicsPath
      Dim path As New GraphicsPath()
      Dim d = Math.Min(radius * 2, Math.Min(r.Width, r.Height))
      If d <= 0 Then
         path.AddRectangle(r)
         Return path
      End If
      path.AddArc(r.X, r.Y, d, d, 180, 90)
      path.AddArc(r.Right - d, r.Y, d, d, 270, 90)
      path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
      path.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
      path.CloseFigure()
      Return path
   End Function

   ''' <summary>Frosted-glass shape: translucent fill and a light edge that fades downwards.</summary>
   Public Shared Sub DrawGlass(g As Graphics, path As GraphicsPath, bounds As RectangleF, fill As Color)
      g.SmoothingMode = SmoothingMode.AntiAlias
      Using brush As New SolidBrush(fill)
         g.FillPath(brush, path)
      End Using
      Using edge As New LinearGradientBrush(New RectangleF(bounds.X, bounds.Y - 1, bounds.Width, bounds.Height + 2),
                                            Color.FromArgb(90, 255, 255, 255), Color.FromArgb(18, 255, 255, 255), 90.0F),
            pen As New Pen(edge, 1.0F)
         g.DrawPath(pen, path)
      End Using
   End Sub

   Public Shared Function AccentBrush(r As RectangleF) As LinearGradientBrush
      Return New LinearGradientBrush(New RectangleF(r.X - 1, r.Y - 1, r.Width + 2, r.Height + 2), Pink, Orange, 30.0F)
   End Function

   ''' <summary>Soft glow around a shape (stacked translucent outlines).</summary>
   Public Shared Sub DrawGlow(g As Graphics, r As RectangleF, radius As Single, c As Color)
      g.SmoothingMode = SmoothingMode.AntiAlias
      For i = 4 To 1 Step -1
         Dim grow = i * 3.0F
         Using path = RoundedRect(RectangleF.Inflate(r, grow, grow), radius + grow),
               brush As New SolidBrush(Color.FromArgb(14, c))
            g.FillPath(brush, path)
         End Using
      Next
   End Sub

   Public Shared Sub DrawCentered(g As Graphics, text As String, font As Font, bounds As Rectangle, color As Color)
      TextRenderer.DrawText(g, text, font, bounds, color,
                            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
                            TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix)
   End Sub

End Class

''' <summary>Icon glyphs (Segoe MDL2 Assets, ships with Windows 10/11).</summary>
Public NotInheritable Class AuroraIcons
   Private Sub New()
   End Sub
   Public Const Folder As String = ChrW(&HE8B7)
   Public Const AllApps As String = ChrW(&HE71D)
   Public Const Document As String = ChrW(&HE8A5)
   Public Const Repair As String = ChrW(&HE90F)
   Public Const Play As String = ChrW(&HE768)
   Public Const Shield As String = ChrW(&HEA18)
End Class

''' <summary>Form that paints the shared backdrop.</summary>
Public Class AuroraForm
   Inherits Form

   Public Sub New()
      SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
               ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
   End Sub

   Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
      Aurora.DrawBackdrop(e.Graphics, Me)
   End Sub

End Class

''' <summary>Plain container that shows the backdrop through it.</summary>
Public Class BackdropPanel
   Inherits Panel

   Public Sub New()
      SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
               ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
   End Sub

   Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
      Aurora.DrawBackdrop(e.Graphics, Me)
   End Sub

End Class

''' <summary>Frosted-glass container. Child labels should use a Transparent BackColor.</summary>
Public Class GlassPanel
   Inherits Panel

   Public Sub New()
      SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
               ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
   End Sub

   <Category("Appearance"), DefaultValue(22)>
   Public Property CornerRadius As Integer = 22

   Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
      Dim g = e.Graphics
      Aurora.DrawBackdrop(g, Me)
      Dim r = New RectangleF(0.5F, 0.5F, Width - 2, Height - 2)
      Using path = Aurora.RoundedRect(r, CornerRadius)
         Aurora.DrawGlass(g, path, r, Aurora.GlassFill)
      End Using
   End Sub

End Class

''' <summary>Base for leaf controls: transparent, so whatever is behind (glass or backdrop) shows through.</summary>
Public MustInherit Class AuroraControl
   Inherits Control

   Protected Sub New()
      SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
               ControlStyles.ResizeRedraw Or ControlStyles.SupportsTransparentBackColor, True)
      BackColor = Color.Transparent
      ForeColor = Color.White
   End Sub

End Class

''' <summary>Glass or gradient button. Can show a glyph, text, or both.</summary>
Public Class GlassButton
   Inherits AuroraControl

   Private _hover, _down As Boolean
   Private _glyph As String = ""
   Private _primary, _round As Boolean

   Public Sub New()
      Font = New Font("Segoe UI Semibold", 9.75F)
      Size = New Size(120, 40)
      Cursor = Cursors.Hand
   End Sub

   <Category("Appearance"), DefaultValue("")>
   Public Property Glyph As String
      Get
         Return _glyph
      End Get
      Set(value As String)
         _glyph = value
         Invalidate()
      End Set
   End Property

   <Category("Appearance"), DefaultValue(False), Description("Gradient fill instead of glass.")>
   Public Property Primary As Boolean
      Get
         Return _primary
      End Get
      Set(value As Boolean)
         _primary = value
         Invalidate()
      End Set
   End Property

   <Category("Appearance"), DefaultValue(False), Description("Circle instead of pill.")>
   Public Property Round As Boolean
      Get
         Return _round
      End Get
      Set(value As Boolean)
         _round = value
         Invalidate()
      End Set
   End Property

   Protected Overrides Sub OnTextChanged(e As EventArgs)
      MyBase.OnTextChanged(e)
      Invalidate()
   End Sub

   Protected Overrides Sub OnEnabledChanged(e As EventArgs)
      MyBase.OnEnabledChanged(e)
      Invalidate()
   End Sub

   Protected Overrides Sub OnMouseEnter(e As EventArgs)
      _hover = True : Invalidate() : MyBase.OnMouseEnter(e)
   End Sub

   Protected Overrides Sub OnMouseLeave(e As EventArgs)
      _hover = False : _down = False : Invalidate() : MyBase.OnMouseLeave(e)
   End Sub

   Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
      _down = True : Invalidate() : MyBase.OnMouseDown(e)
   End Sub

   Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
      _down = False : Invalidate() : MyBase.OnMouseUp(e)
   End Sub

   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      Dim g = e.Graphics
      g.SmoothingMode = SmoothingMode.AntiAlias
      Dim pad = If(_primary, 7.0F, 1.0F)     ' room for the glow
      Dim r = New RectangleF(pad, pad, Width - pad * 2 - 1, Height - pad * 2 - 1)
      If _down Then r.Inflate(-1, -1)

      Using path As New GraphicsPath()
         If _round Then path.AddEllipse(r) Else path.AddPath(Aurora.RoundedRect(r, r.Height / 2), False)
         If _primary AndAlso Enabled Then
            If _hover Then Aurora.DrawGlow(g, r, r.Height / 2, Aurora.Pink)
            Using brush = Aurora.AccentBrush(r)
               g.FillPath(brush, path)
            End Using
         Else
            Aurora.DrawGlass(g, path, r, If(_hover AndAlso Enabled, Aurora.GlassHover, Aurora.GlassFill))
         End If
      End Using

      Dim fore = If(Enabled, ForeColor, Aurora.TextFaint)
      Dim content = Rectangle.Round(r)
      If _glyph.Length > 0 AndAlso Text.Length > 0 Then
         Using iconFont As New Font(Aurora.IconFontName, Font.Size)
            Dim gw = TextRenderer.MeasureText(_glyph, iconFont, Size.Empty, TextFormatFlags.NoPadding).Width
            Dim tw = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix).Width
            Dim x = content.X + (content.Width - gw - 8 - tw) \ 2
            Aurora.DrawCentered(g, _glyph, iconFont, New Rectangle(x, content.Y, gw, content.Height), fore)
            Aurora.DrawCentered(g, Text, Font, New Rectangle(x + gw + 8, content.Y, tw + 2, content.Height), fore)
         End Using
      ElseIf _glyph.Length > 0 Then
         Using iconFont As New Font(Aurora.IconFontName, Math.Max(8.0F, content.Height * 0.3F), GraphicsUnit.Pixel)
            Aurora.DrawCentered(g, _glyph, iconFont, content, fore)
         End Using
      Else
         Aurora.DrawCentered(g, Text, Font, content, fore)
      End If
   End Sub

End Class

''' <summary>Floating glass dock with a gliding gradient marker behind the active icon.</summary>
Public Class DockBar
   Inherits AuroraControl

   Private Class DockItem
      Public Glyph As String
      Public Text As String
   End Class

   Private Const ItemWidth As Integer = 96
   Private Const Pad As Integer = 10
   Private Shared ReadOnly IconFont As New Font(Aurora.IconFontName, 14.0F)
   Private Shared ReadOnly LabelFont As New Font("Segoe UI Semibold", 8.25F)

   Private ReadOnly _items As New List(Of DockItem)
   Private _selected As Integer = -1
   Private _hover As Integer = -1
   Private _indX As Single
   Private ReadOnly _anim As New Timer With {.Interval = 15}

   Public Event SelectedIndexChanged As EventHandler

   Public Sub New()
      Size = New Size(300, 78)
      Cursor = Cursors.Hand
      AddHandler _anim.Tick, AddressOf Animate
   End Sub

   Public Sub AddItem(glyph As String, text As String)
      _items.Add(New DockItem With {.Glyph = glyph, .Text = text})
      Width = Pad * 2 + _items.Count * ItemWidth
      Invalidate()
   End Sub

   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public ReadOnly Property Count As Integer
      Get
         Return _items.Count
      End Get
   End Property

   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property SelectedIndex As Integer
      Get
         Return _selected
      End Get
      Set(value As Integer)
         If value = _selected OrElse value < 0 OrElse value >= _items.Count Then Return
         If _selected < 0 Then _indX = ItemX(value) Else _anim.Start()
         _selected = value
         Invalidate()
         RaiseEvent SelectedIndexChanged(Me, EventArgs.Empty)
      End Set
   End Property

   Private Shared Function ItemX(index As Integer) As Integer
      Return Pad + index * ItemWidth
   End Function

   Private Sub Animate(sender As Object, e As EventArgs)
      Dim target = ItemX(_selected)
      _indX += (target - _indX) * 0.25F
      If Math.Abs(target - _indX) < 0.5F Then
         _indX = target
         _anim.Stop()
      End If
      Invalidate()
   End Sub

   Private Function HitTest(pt As Point) As Integer
      If pt.Y < 0 OrElse pt.Y > Height OrElse pt.X < Pad Then Return -1
      Dim idx = (pt.X - Pad) \ ItemWidth
      Return If(idx < _items.Count, idx, -1)
   End Function

   Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
      Dim idx = HitTest(e.Location)
      If idx <> _hover Then _hover = idx : Invalidate()
      MyBase.OnMouseMove(e)
   End Sub

   Protected Overrides Sub OnMouseLeave(e As EventArgs)
      _hover = -1 : Invalidate() : MyBase.OnMouseLeave(e)
   End Sub

   Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
      If e.Button = MouseButtons.Left Then
         Dim idx = HitTest(e.Location)
         If idx >= 0 Then SelectedIndex = idx
      End If
      MyBase.OnMouseDown(e)
   End Sub

   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      Dim g = e.Graphics
      g.SmoothingMode = SmoothingMode.AntiAlias

      Dim bar = New RectangleF(0.5F, 0.5F, Width - 2, Height - 2)
      Using path = Aurora.RoundedRect(bar, 26)
         Aurora.DrawGlass(g, path, bar, Aurora.GlassStrong)
      End Using

      If _selected >= 0 Then
         Dim marker = New RectangleF(_indX + (ItemWidth - 46) / 2.0F, 9, 46, 40)
         Aurora.DrawGlow(g, marker, 14, Aurora.Pink)
         Using path = Aurora.RoundedRect(marker, 14), brush = Aurora.AccentBrush(marker)
            g.FillPath(brush, path)
         End Using
      End If

      For i = 0 To _items.Count - 1
         Dim x = ItemX(i)
         Dim isSel = i = _selected
         Aurora.DrawCentered(g, _items(i).Glyph, IconFont, New Rectangle(x, 9, ItemWidth, 40),
                             If(isSel OrElse i = _hover, Aurora.TextBright, Aurora.TextSoft))
         Aurora.DrawCentered(g, _items(i).Text, LabelFont, New Rectangle(x, 52, ItemWidth, 18),
                             If(isSel, Aurora.TextBright, Aurora.TextFaint))
      Next
   End Sub

   Protected Overrides Sub Dispose(disposing As Boolean)
      If disposing Then _anim.Dispose()
      MyBase.Dispose(disposing)
   End Sub

End Class

''' <summary>
''' Restyles an existing child form at runtime, so the page forms keep their designers and code:
'''    - the form paints the Aurora backdrop
'''    - each ListView moves into a GlassPanel card and gets a dark look
'''    - each Button is covered by a gradient GlassButton that clicks the original button
'''    - each ctrlProgressBarPercentage gets dark colours
''' Call once, after the form has been shown (so its Load handler has added everything).
''' </summary>
Public NotInheritable Class AuroraSkin

   Private Sub New()
   End Sub

   <DllImport("uxtheme.dll", CharSet:=CharSet.Unicode)>
   Private Shared Function SetWindowTheme(hWnd As IntPtr, appName As String, idList As String) As Integer
   End Function

   Private Const LVM_GETHEADER As Integer = &H101F

   <DllImport("user32.dll")>
   Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
   End Function

   Private Const BottomBar As Integer = 64

   Public Shared Sub ApplyToPage(page As Form)
      ' Backdrop behind the page (drawn in Paint, so the form's own designer stays untouched)
      page.BackColor = Aurora.BaseColor
      GetType(Control).GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)?.SetValue(page, True)
      AddHandler page.Paint, Sub(s, e) Aurora.DrawBackdrop(e.Graphics, page)

      Dim w = page.ClientSize.Width
      Dim h = page.ClientSize.Height

      For Each lv In page.Controls.OfType(Of ListView)().ToList()
         Dim card As New GlassPanel With {
            .Bounds = New Rectangle(0, 0, w, h - BottomBar),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .Padding = New Padding(16, 14, 10, 14)}
         page.Controls.Add(card)
         lv.Parent = card
         lv.Dock = DockStyle.Fill
         StyleListView(lv)
      Next

      For Each btn In page.Controls.OfType(Of Button)().ToList()
         Dim original = btn
         Dim pretty As New GlassButton With {
            .Text = original.Text.Replace("&", ""),
            .Glyph = AuroraIcons.Play,
            .Primary = True,
            .Size = New Size(128, 50),
            .Location = New Point(w - 128 + 6, h - BottomBar + (BottomBar - 50) \ 2 + 4),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Right}
         ' Click the original button (works while it is hidden), so the form's own handler runs
         Dim onClick = GetType(Control).GetMethod("OnClick", BindingFlags.Instance Or BindingFlags.NonPublic)
         AddHandler pretty.Click, Sub() onClick.Invoke(original, {EventArgs.Empty})
         original.Visible = False
         page.Controls.Add(pretty)
         pretty.BringToFront()
      Next

      For Each pb In page.Controls.OfType(Of ctrlProgressBarPercentage)().ToList()
         pb.BackgroundColor = Aurora.BarBack
         pb.BorderColor = Aurora.BarBorder
         pb.BarColor = Aurora.Pink
         pb.BarColorDone = Aurora.Green
         pb.TextColor = Aurora.TextBright
         pb.Font = New Font("Segoe UI Semibold", 8.25F)
         pb.Bounds = New Rectangle(4, h - BottomBar + (BottomBar - 22) \ 2 + 4, w - 128 - 20, 22)
         pb.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      Next

      page.Invalidate(True)
   End Sub

   Private Shared Sub StyleListView(lv As ListView)
      lv.BorderStyle = BorderStyle.None
      lv.BackColor = Aurora.ListBack
      lv.ForeColor = Aurora.TextBright
      lv.Font = New Font("Segoe UI", 10.0F)

      ' Last column fills the remaining width (no stray column divider in the middle of the card).
      ' Exact width + re-entrancy guard: setting a width can resize the ListView (scrollbars),
      ' which raises Resize again.
      Dim busy = False
      Dim fillLastColumn = Sub()
                              If busy OrElse lv.Columns.Count = 0 Then Return
                              busy = True
                              Try
                                 Dim others = 0
                                 For i = 0 To lv.Columns.Count - 2
                                    others += lv.Columns(i).Width
                                 Next
                                 Dim last = lv.Columns(lv.Columns.Count - 1)
                                 Dim target = Math.Max(60, lv.ClientSize.Width - others - 1)
                                 If last.Width <> target Then last.Width = target
                              Finally
                                 busy = False
                              End Try
                           End Sub
      fillLastColumn()
      AddHandler lv.Resize, Sub() fillLastColumn()

      If lv.IsHandleCreated Then
         ' Dark scrollbars / header on Windows 10 1809+ and 11 (ignored elsewhere)
         SetWindowTheme(lv.Handle, "DarkMode_ItemsView", Nothing)
         Dim header = SendMessage(lv.Handle, LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero)
         If header <> IntPtr.Zero Then SetWindowTheme(header, "DarkMode_ItemsView", Nothing)
      End If
   End Sub

End Class
