'--------------------------------------------------------------------------------------------------
' SysOptimizer: OptionList.vb - shared logic for the option ListViews (frmFileSystem, frmRegistry, frmApps, frmRepair)
'    © 2026 Remus Rigo
'       v1.0.20261121
'
'    One ListView row = one option. The row's LV_CheckBoxData.Apply holds what the option does,
'    so Run doesn't need a Select Case on group/item text.
'       column 0 checkbox (item.Checked)  : process this row
'       column 1 checkbox (CheckState)    : True = restore default, False = optimize
'--------------------------------------------------------------------------------------------------

Imports System.ServiceProcess ' ServiceStartMode
Imports Microsoft.Win32
Imports SysOptimizer.UIControls

Friend Class OptionList

   Private ReadOnly lv As ListView
   Private ReadOnly pb As ctrlProgressBarPercentage
   Private ReadOnly log As Logger
   Private grp As ListViewGroup

   ' progressBar can be Nothing (frmRepair has none)
   Public Sub New(listView As ListView, progressBar As ctrlProgressBarPercentage, logger As Logger)
      lv = listView
      pb = progressBar
      log = logger
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Build: clears the list, lets the form add groups/options
   Public Sub Build(addItems As Action)
      grp = Nothing
      lv.BeginUpdate()
      Try
         lv.Items.Clear()
         lv.Groups.Clear()
         addItems()
      Finally
         lv.EndUpdate()
      End Try
   End Sub

   Public Sub AddGroup(name As String)
      LV_AddGroup(lv, grp, name)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Every Add* ends here: one row + what it does
   Private Function AddRow(name As String, isChecked As Boolean, hasCheckBox As Boolean,
                           checkBoxIsChecked As Boolean, apply As Func(Of Boolean, Task)) As ListViewItem
      Dim item = LVCB_AddItem(lv, grp, name, isChecked, hasCheckBox, checkBoxIsChecked)
      DirectCast(item.Tag, LV_CheckBoxData).Apply = apply
      Return item
   End Function

   ' AddOption: row with an On/Off checkbox; apply gets restore (True = restore default, False = optimize)
   Public Function AddOption(name As String, isChecked As Boolean, apply As Action(Of Boolean),
                             Optional checkBoxIsChecked As Boolean = False) As ListViewItem
      Return AddRow(name, isChecked, True, checkBoxIsChecked,
         Function(restore)
            apply(restore)
            Return Task.CompletedTask
         End Function)
   End Function

   ' AddTask: row without On/Off checkbox, plain steps (e.g. frmRepair)
   Public Function AddTask(name As String, isChecked As Boolean, work As Action) As ListViewItem
      Return AddRow(name, isChecked, False, False,
         Function(restore)
            work()
            Return Task.CompletedTask
         End Function)
   End Function

   ' AddTaskAsync: like AddTask, for steps that Await (e.g. Await Task.Delay(5000) after stopping a service)
   Public Function AddTaskAsync(name As String, isChecked As Boolean, work As Func(Of Task)) As ListViewItem
      Return AddRow(name, isChecked, False, False, Function(restore) work())
   End Function

   ' Service: restore = start + defaultMode, optimize = stop + optimizedMode
   Public Function AddService(name As String, isChecked As Boolean, serviceName As String,
                              Optional optimizedMode As ServiceStartMode = ServiceStartMode.Disabled,
                              Optional defaultMode As ServiceStartMode = ServiceStartMode.Automatic) As ListViewItem
      Return AddOption(name, isChecked,
         Sub(restore)
            If restore Then
               StartService(serviceName)
               SetServiceStartUpType(serviceName, defaultMode)
            Else
               StopService(serviceName)
               SetServiceStartUpType(serviceName, optimizedMode)
            End If
         End Sub)
   End Function

   ' One DWORD value: restore = defaultValue, optimize = optimizedValue
   Public Function AddRegDWord(name As String, isChecked As Boolean, root As RegistryKey, keyPath As String,
                               valueName As String, Optional defaultValue As Integer = 1,
                               Optional optimizedValue As Integer = 0) As ListViewItem
      Return AddOption(name, isChecked,
         Sub(restore) RegWriteDWord(root, keyPath, valueName, If(restore, defaultValue, optimizedValue)))
   End Function

   '-----------------------------------------------------------------------------------------------
   ' RunAsync: applies the checked rows (in ListView order) one after another and moves the
   ' progress bar. A second click while running is ignored.
   Public ReadOnly Property IsRunning As Boolean

   Public Async Function RunAsync() As Task
      If _IsRunning Then Return
      _IsRunning = True
      Try
         Dim work As New List(Of ListViewItem)()
         For Each item As ListViewItem In lv.Items
            Dim data = TryCast(item.Tag, LV_CheckBoxData)
            If item.Checked AndAlso data?.Apply IsNot Nothing Then work.Add(item)
         Next

         If pb IsNot Nothing Then
            pb.Value = 0
            pb.Maximum = Math.Max(work.Count, 1)
         End If

         For Each item In work
            Dim data = DirectCast(item.Tag, LV_CheckBoxData)
            Try
               Await data.Apply.Invoke(data.CheckState)
            Catch ex As Exception
               log.Msg.Error($"{ex.Message} : {item.Text}")
            End Try
            If pb IsNot Nothing Then pb.Value += 1
         Next
      Finally
         _IsRunning = False
      End Try
   End Function

End Class
