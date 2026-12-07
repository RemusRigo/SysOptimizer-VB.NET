'--------------------------------------------------------------------------------------------------
' SysOptimizer: frmRepair.vb: Repair utilities
'    © 2026 Remus Rigo
'       v1.2.20261121
'--------------------------------------------------------------------------------------------------

Imports System.IO
Imports Microsoft.Win32
Imports SysOptimizer.UIControls

Public Class frmRepair

   Private ol As OptionList
   Dim log As New Logger(appName)

   '-----------------------------------------------------------------------------------------------
   ' Build Options: each row = name + default checked + what it does
   '    AddTask      : plain steps
   '    AddTaskAsync : steps that Await (e.g. wait for a service to stop)
   Public Sub BuildOptions()
      ol.Build(
         Sub()

            '--------------------------------------------------------------------------------------
            If IsAppElevated() Then
               ol.AddTaskAsync("Microsoft Configuration Manager (SCCM)", True,
                  Async Function()
                     ' stop service
                     StopService("ccmexec")
                     Await Task.Delay(5000)
                     ' delete files
                     Dim pathsToClean As String() = {
                        Path.Combine(Environment.GetEnvironmentVariable("SystemRoot"), "ccmcache")
                     }
                     CleanFolders(pathsToClean, "*.*", True, True)
                     ' start service
                     StartService("ccmexec")
                  End Function)
            End If

            '--------------------------------------------------------------------------------------
            ol.AddTask("Windows Icon Cache", True,
               Sub()
                  ' stop explorer
                  Dim killProcess As Process = Process.Start("taskkill.exe", "/f /im explorer.exe")
                  killProcess.WaitForExit() ' Wait until explorer is fully closed
                  Dim pathsToClean As String() = {
                     Environment.GetEnvironmentVariable("LocalAppData")
                  }
                  CleanFolders(pathsToClean, "IconCache*.db", False, False)
                  ' start explorer
                  Process.Start("explorer.exe")
               End Sub)

            '--------------------------------------------------------------------------------------
            ol.AddTask("Windows Photo Viewer", True,
               Sub()
                  ' Registry data
                  Using key As RegistryKey = Registry.ClassesRoot.CreateSubKey("Applications\photoviewer.dll\shell\open")
                     key.SetValue("MuiVerb", "@photoviewer.dll,-3043")
                  End Using
                  Using key As RegistryKey = Registry.ClassesRoot.CreateSubKey("Applications\photoviewer.dll\shell\open\command")
                     key.SetValue("", "%SystemRoot%\System32\rundll32.exe ""%ProgramFiles%\Windows Photo Viewer\PhotoViewer.dll"", ImageView_Fullscreen %1", RegistryValueKind.ExpandString)
                  End Using
                  Using key As RegistryKey = Registry.ClassesRoot.CreateSubKey("Applications\photoviewer.dll\shell\open\DropTarget")
                     key.SetValue("Clsid", "{FFE2A43C-56B9-4bf5-9A79-CC6D4285608A}")
                  End Using
                  Using key As RegistryKey = Registry.ClassesRoot.CreateSubKey("Applications\photoviewer.dll\shell\print")
                     key.SetValue("NeverDefault", "")
                  End Using
                  Using key As RegistryKey = Registry.ClassesRoot.CreateSubKey("Applications\photoviewer.dll\shell\print\command")
                     key.SetValue("", "%SystemRoot%\System32\rundll32.exe ""%ProgramFiles%\Windows Photo Viewer\PhotoViewer.dll"", ImageView_Fullscreen %1", RegistryValueKind.ExpandString)
                  End Using
                  Using key As RegistryKey = Registry.ClassesRoot.CreateSubKey("Applications\photoviewer.dll\shell\print\DropTarget")
                     key.SetValue("Clsid", "{60fd46de-f830-4894-a628-6fa81bc0190d}")
                  End Using

                  ' Asign image extensions (including RAW files)
                  Dim extensions() As String = {"bmp", "dib", "gif", "jfif", "jpe", "jpg", "jpeg", "png", "tif", "tiff", "wdp",
                     "dng", "arw", "cr2", "cr3", "dcr", "kdc", "nef", "nrw", "orf", "pef", "raf", "rw2", "sr2", "srf", "x3f"
                  }
                  For Each ext As String In extensions
                     Using key As RegistryKey = Registry.CurrentUser.CreateSubKey("Software\Classes\." & ext)
                        key.SetValue("", "PhotoViewer.FileAssoc.Tiff")
                     End Using
                     Using key As RegistryKey = Registry.CurrentUser.CreateSubKey("Software\Microsoft\Windows\CurrentVersion\Explorer\FileExts\." & ext & "\OpenWithProgids")
                        key.SetValue("PhotoViewer.FileAssoc.Tiff", "", RegistryValueKind.None)
                     End Using
                  Next
               End Sub)

            '--------------------------------------------------------------------------------------
            If IsAppElevated() Then
               ol.AddTaskAsync("Windows Search (Indexing service)", True,
                  Async Function()
                     ' stop service
                     StopService("wsearch")
                     Await Task.Delay(5000)
                     ' delete files
                     Dim delPath As String = Environment.ExpandEnvironmentVariables("%ProgramData%\Microsoft\Search\Data\Applications\Windows")
                     Try
                        If Directory.Exists(delPath) Then
                           For Each delFile As String In Directory.GetFiles(delPath)
                              Try
                                 File.Delete(delFile)
                                 log.Msg.Info("File deleted: " & delFile)
                              Catch ex As Exception
                                 log.Msg.Error("Error deleting file: " & delFile & " - " & ex.Message)
                              End Try
                           Next
                        Else
                           log.Msg.Warning("Folder not found: " & delPath)
                        End If
                     Catch ex As Exception
                        log.Msg.Error("Folder cleanup error: " & ex.Message)
                     End Try
                     ' reset flags
                     If RegWriteDWord(Registry.LocalMachine, "SOFTWARE\Microsoft\Windows Search", "SetupCompletedSuccessfully", 1) Then
                        log.Msg.Info("Reg: Windows Search: Indexing DB reset: ok")
                     Else
                        log.Msg.Error("Reg: Windows Search: Indexing DB reset: not ok")
                     End If
                     ' start service
                     StartService("wsearch")
                  End Function)
            End If

            '--------------------------------------------------------------------------------------
            If IsAppElevated() Then
               ol.AddTaskAsync("Windows Update", False,
                  Async Function()
                     log.Msg.Info("Repair: Microsoft Windows Update")
                     StopService("wuauserv")
                     StopService("bits")
                     StopService("cryptsvc")
                     StopService("msiserver")
                     Await Task.Delay(5000)
                     Dim pathsToClean As String() = {
                        Path.Combine(Environment.GetEnvironmentVariable("SystemRoot"), "SoftwareDistribution\Download"),
                        Path.Combine(Environment.GetEnvironmentVariable("SystemRoot"), "SoftwareDistribution\DataStore")
                     }
                     CleanFolders(pathsToClean, "*.*", True, True)
                     StartService("msiserver")
                     StartService("cryptsvc")
                     StartService("bits")
                     StartService("wuauserv")
                  End Function)
            End If

         End Sub)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmRepair: OnLoad
   Private Sub frmRepair_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      lvRepair.Columns.Add("Option", 350, HorizontalAlignment.Left)
      lvRepair.HeaderStyle = ColumnHeaderStyle.None

      ol = New OptionList(lvRepair, Nothing, log)
      BuildOptions()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' btnRepairRun: OnClick
   Private Async Sub btnRepairRun_Click(sender As Object, e As EventArgs) Handles btnRepairRun.Click
      Await ol.RunAsync()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' CleanFolders
   Private Sub CleanFolders(folderPaths As IEnumerable(Of String), mask As String, recursive As Boolean, deleteFolders As Boolean)
      ' Convert to list to avoid multiple enumerations
      Dim pathsList = folderPaths.ToList()

      For Each folderPath As String In pathsList
         If Not Directory.Exists(folderPath) Then Continue For

         Dim search = If(recursive, SearchOption.AllDirectories, SearchOption.TopDirectoryOnly)
         Dim files() As String
         Try
            files = Directory.GetFiles(folderPath, mask, search)
         Catch
            Continue For
         End Try

         ' delete files in reverse order to avoid issues with file system changes during deletion
         For i = 0 To files.Length - 1
            Try
               File.Delete(files(i))
            Catch ex As Exception
               log.Msg.Error($"{ex.Message} : {files(i)}")
            End Try
         Next

         ' delete folders in reverse order to avoid issues with file system changes during deletion
         If deleteFolders AndAlso recursive Then
            Try
               Dim folders() As String = Directory.GetDirectories(folderPath, "*", SearchOption.AllDirectories)
               For i = 0 To folders.Length - 1
                  Try
                     Directory.Delete(folders(i), False)
                  Catch ex As Exception
                     log.Msg.Error($"{ex.Message} : {folders(i)}")
                  End Try
               Next
            Catch ex As Exception
               log.Msg.Error($"{ex.Message} : {folderPath}")
            End Try
         End If
      Next
   End Sub

End Class
