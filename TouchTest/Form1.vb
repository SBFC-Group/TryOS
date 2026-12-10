Imports System.IO
Imports System.Windows.Forms

Public Class Form1
    Public Username As String = "Administrator"
    Public Password As String = ""
    Public ShutdownConsole As Boolean = True

    Public IsSandboxingEnabled As Boolean = True

    Public IsGuestUser As Boolean = False

    Public IsUsingDarkThemeForApps As Boolean = False
    Public IsUsingDarkThemeForPrograms As Boolean = False
    Public IsTransparentEnabled As Boolean = True
    Public OpenNewstAppAfterClosingAnApp As Boolean = False

    Public IsFullScreen As Boolean = False

    Public ThisIsUsedAlready As Object = Nothing

    Public SizeX As Integer = 0
    Public SizeY As Integer = 0

    Public WallpaperFileFormat As String = ""
    Public LoadedWallpaper As Int64 = 0

    Public DisableFullScreenConsole As Boolean = False
    Public DisableConsole As Boolean = False

    Public AllowOnlyVerifyedShellCode As Boolean = True
    Public AllowNewerLoader As Boolean = True

    Public User As UserManager

    Public SandboxedUser As UserManager

    Public AppList As New List(Of Form)

    Public CurrentAppDir As String = Nothing

    Private lang As New LanguageManager()

    Public ThemeManager As ThemeManager

    Public Filesystem_local As TryOS_Filesystem.Filesystem_TryOS

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = My.Resources.desktop_windows_119229

        If IsSandboxingEnabled = True Then
            SandboxedUser = New UserManager(User.GetUsername(), True)
            Filesystem_local = New TryOS_Filesystem.Filesystem_TryOS(SandboxedUser)
        Else
            SandboxedUser = New UserManager(User.GetUsername(), False)
            Filesystem_local = New TryOS_Filesystem.Filesystem_TryOS(User)
        End If

        Timer1.Start()

        'Old MenuStrip For Testing
        If My.Computer.FileSystem.FileExists(UI.SettingsFolder & "\LoadDebugMenu.setting") Then
            MenuStrip1.Visible = True
        End If

        'Checks if "DisableConsole.setting" exists.
        If My.Computer.FileSystem.FileExists(UI.SettingsFolder & "\DisableConsole.setting") Then
            Try
                DisableConsole = Convert.ToBoolean(My.Computer.FileSystem.ReadAllText(UI.SettingsFolder & "\DisableConsole.setting"))
            Catch ex As Exception
            End Try
        End If

        If Environment.CommandLine.Contains("/CreateThemeMgr") = True Then
            ThemeManager = New ThemeManager(TryController.CoreID)
        End If

        'This loads the user settings
        If AllowNewerLoader = True Then
            If Environment.CommandLine.Contains("/UseOldLoader") Then
                UserManager.LoadShellColors()

                UserManager.CheckForDarkThemeFile()

                UserManager.LoadWallpaperFromUserSettings()
            Else
                User.LoadUserSettings()
            End If
        Else
            UserManager.LoadShellColors()

            UserManager.CheckForDarkThemeFile()

            UserManager.LoadWallpaperFromUserSettings()
        End If

        'This checks if Dark Mode is enabled.
        If IsUsingDarkThemeForPrograms = True Then
            If IsTransparentEnabled = True Then
                Panel2.BackColor = Color.FromArgb(55, Color.Gray)
                TimebarPanel.BackColor = Color.FromArgb(55, Color.Gray)
            Else
                Panel2.BackColor = Color.Gray
                TimebarPanel.BackColor = Color.Gray
            End If
        ElseIf IsUsingDarkThemeForPrograms = False Then
            If IsTransparentEnabled = True Then
                Panel2.BackColor = Color.FromArgb(55, Color.Silver)
                TimebarPanel.BackColor = Color.FromArgb(55, Color.Silver)
            Else
                Panel2.BackColor = Color.Silver
                TimebarPanel.BackColor = Color.Silver
            End If
        End If

        If UI_SM.DoesOldGUIWork = True Then
            'This checks if the newer TaskInteracter is enabled.
            If My.Computer.FileSystem.FileExists(My.Application.Info.DirectoryPath & "\ShellApps\ShellGUI\ShellGUI.TaskInteracter.txt") = False Then

                AddHandler Button3.Click, AddressOf SettingsForm.PluginButton_Click

                AddHandler Button4.Click, AddressOf Button4_Click


                'This checks if OpenFramework is enabled. (This isn't really getting used anymore...)
                If UI.DisableOpenFramework = False Then
                    OpenFramework_Data.OpenFramework.LoadApps(SandboxedUser)

                    UserManager.LoadTaskbarButtons()
                End If
            End If
        End If

        If UI.LogonBool = False Then
            If Filesystem_local.FileExists("user:\Settings\DisallowCustom.swfiles") Then
                UI.DisableCustomCode = True
            Else
                UI.DisableCustomCode = False
            End If
        End If

        'Checks if DisableCustomCode is false
        If UI.DisableCustomCode = False Then

            'This checks if the Registry value "LoadCustomPls" exists. (This part loads plugins)
            Dim regit2 As String = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\SOFTWARE\SBFC Group", "LoadCustomPls", Nothing)
            If regit2 = "1" Then
                Dim pluginPath As String = Path.Combine(Application.StartupPath, "Plugins")
                Dim plugins = Q_U_U_U_Q.LoadPlugins(pluginPath)

                For Each plugin In plugins
                    If Environment.CommandLine.Contains("/DevMode") = True Then
                        TryController.DebugManager.WriteLine("Loaded plugin: " & plugin.Name)
                    End If
                    plugin.ExecuteDebug(Me)
                    plugin.ExecuteUISubs(UI)
                Next
            End If

            'This loads CustomController (Loads ShellGUI)
            CustomController_Data.LoadCodeParts()

            If AllowOnlyVerifyedShellCode = False Then
                If Shit = 1 Then
                    UI.ShowError("Your running in an unsafe mode. Close the program if you don't know what you're doing.", ErrorMSGBox.Alerts.Exclamation)
                End If
            End If
        End If


        If AllowNewerLoader = True Then

            'This enables the new AppViewer
            If My.Computer.FileSystem.FileExists(UI.SettingsFolder & "\UseAppViewer.setting") Then
                Try
                    UseNewerAppViewer = Convert.ToBoolean(My.Computer.FileSystem.ReadAllText(UI.SettingsFolder & "\UseAppViewer.setting"))
                Catch ex As Exception
                    If Environment.CommandLine.Contains("/DevMode") = True Then
                        TryController.DebugManager.WriteLine(ex.Message)
                    End If
                    UI.ShowError("Couldn't get an boolean from the file.")
                End Try
                If UseNewerAppViewer = True Then
                    VolumeButton.Visible = True
                Else
                    VolumeButton.Visible = False
                End If
            End If
        End If

        If Filesystem_local.FileExists("user:\Settings\AutoRunApp.swfiles") Then
            Dim Reader As String = Filesystem_local.ReadAllText("user:\Settings\AutoRunApp.swfiles")
            Dim DllName As String = Nothing
            If Filesystem_local.FileExists(UI.AppsFolder & "\" & Reader & "\DllPath.txt") = True Then
                DllName = Filesystem_local.ReadAllText(UI.AppsFolder & "\" & Reader & "\DllPath.txt")
            Else
                DllName = UI.AppsFolder & "\" & Reader & "\Main.dll"
            End If
            Try
                OpenChildForm(UI.GetFormFromAppDll(UI.AppsFolder & "\" & Reader & "\" & DllName))
            Catch ex As Exception
                UI.ShowError(ex.Message)
            End Try
        ElseIf Filesystem_local.FileExists("user:\Settings\AutoRunDllApp.swfiles") Then
            Try
                OpenChildForm(UI.GetFormFromAppDll(Filesystem_local.ReadAllText("user:\Settings\AutoRunDllApp.swfiles")))
            Catch ex As Exception
                UI.ShowError(ex.Message)
            End Try
        End If
    End Sub

    Public Function Funnything() As Panel
        Return Panel2
    End Function

    Public Function Z_Funnything1() As FlowLayoutPanel
        Return FlowLayoutPanel1
    End Function

    Public Function Z_Funnything2() As FlowLayoutPanel
        Return OpenFramework_Data.OpenFramework.FlowLayoutPanelUse
    End Function

    Public Sub QNKDRGS(ob As Object)
        Dim ksgd As UserManager = ob
        If ksgd.Role = TryController.Roles.Program Then
            Dim ev As New EventArgs
            Form1_Load(Me, ev)
        End If
    End Sub

    Public TestingMode As Boolean = True

    Private Sub LoadLanguage(langCode As String)
        lang.LoadLanguage(langCode)
        ApplyTranslations()
    End Sub

    Private Sub ApplyTranslations()
        'lblWelcome.Text = lang.Translate("welcome")
        'btnExit.Text = lang.Translate("exit")
        'lblGreeting.Text = lang.Translate("greeting")
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        OpenChildForm(New Internetplusplus)
    End Sub

    Public IsProgramClose As Boolean = False

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Stop()

        ModernControlCenter = New ControlCenter
        ModernControlCenterHasBeenOpened = True

        SizeX = Panel3.Size.Width
        SizeY = Panel3.Size.Height ' - 57
    End Sub

    Public LocalFormBorderStyle As FormBorderStyle = FormBorderStyle.None
    Public LocalDockStyle As DockStyle = DockStyle.Fill

    Public currentForm As Form = Nothing
    Public Sub OpenChildForm(ByVal childForm As Form, Optional arg1 As String = "Null=Nothing")
        If UseNewerAppViewer = True Then
            If currentForm IsNot Nothing Then Panel3.Controls.Remove(Panel3.Tag)
            currentForm = childForm
            AppList.Add(childForm)
            CurrentOpenAppIndex = AppList.IndexOf(childForm)
        Else
            If currentForm IsNot Nothing Then currentForm.Close()
            currentForm = childForm
        End If
        'currentForm = childForm
        'AppList.Add(childForm)
        childForm.TopLevel = False
        childForm.FormBorderStyle = LocalFormBorderStyle
        childForm.Dock = LocalDockStyle
        Panel3.Controls.Add(childForm)
        Panel3.Tag = childForm
        If arg1 = "Null=Nothing" Then
        Else
            ArgData = arg1
        End If
        Try
            childForm.Show()
        Catch ex As Exception

        End Try
    End Sub

    Public Sub OpenAppAgain(App As Form, CurrentAppIndex As Int64)
        If Panel3.Tag IsNot Nothing Then
            Panel3.Controls.Remove(Panel3.Tag)
        End If
        CurrentOpenAppIndex = CurrentAppIndex
        currentForm = App
        Panel3.Controls.Add(App)
        Panel3.Tag = App
        Try
            App.Show()
        Catch ex As Exception
        End Try
    End Sub

    Public ArgData As String = Nothing

    Public Sub LogOut()
        UI.UserFolder = UI.UsersFolder & "\"
        Try
            currentForm.Close()
        Catch ex As Exception
        End Try
        Form48.Show()
        System.Threading.Thread.Sleep(500)
        UI.DisableOpenFramework = True
        Close()
    End Sub

    Public IsSettingOpen As Boolean = False

    Private Sub Button3_Click(sender As Object, e As EventArgs)
        If My.Computer.FileSystem.DirectoryExists(UI.AppsFolder & "\Settings") = True Then
            If My.Computer.FileSystem.FileExists(UI.AppsFolder & "\Settings\Main.dll") Then
                OpenChildForm(UI.GetFormFromAppDll(UI.AppsFolder & "\Settings\Main.dll"))
            Else
                UI.RunApp("Settings")
            End If
        Else
            UI.RunApp("Settings")
        End If
    End Sub

    Private Sub ApplyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ApplyToolStripMenuItem.Click
        Username = ToolStripTextBox1.Text
    End Sub

    Private Sub EncodePasswordToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EncodePasswordToolStripMenuItem.Click
        Dim Passwordencode As String = ToolStripTextBox2.Text
        Dim byt As Byte() = System.Text.Encoding.UTF8.GetBytes(Passwordencode)
        Passwordencode = Convert.ToBase64String(byt)
        Dim byt2 As Byte() = System.Text.Encoding.UTF8.GetBytes(Passwordencode)
        Passwordencode = Convert.ToBase64String(byt2)
        Password = Passwordencode
    End Sub

    Public Shit As Integer = 1
    Private Sub LoadConsoleToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoadConsoleToolStripMenuItem.Click
        If DisableConsole = False Then
            If Shit = 1 Then
                Console.ShowInTaskbar = True
                Console.WindowState = FormWindowState.Maximized
                Console.BringToFront()
                Shit = 2
            ElseIf Shit = 2 Then
                Console.ShowInTaskbar = False
                Console.WindowState = FormWindowState.Minimized
                BringToFront()
                Shit = 1
            End If
        End If
    End Sub

    Private Sub CommanderToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CommanderToolStripMenuItem.Click
        If DisableConsole = False Then
            If DisableFullScreenConsole = True Then
                CommanderWindowedToolStripMenuItem_Click(sender, e)
            Else
                OpenFramework_Data.OpenFramework.AppName = ""
                UI.StartCMD()
                If Panel2.Visible = False Then
                    HideTaskbar(False)
                End If
            End If
        End If

    End Sub

    Public V_AllowUseOfOldInternalApps As Boolean = False

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
    End Sub

    Public CurrentOpenAppIndex As Int64 = 0

    Private Sub Button4_Click(sender As Object, e As EventArgs)
        If UseNewerAppViewer = True Then

            Dim AppInt As Int64 = UI.RunCommands("GetAppIndex", TryController.Resuteg(TryController.CoreID))

            TryController.DebugManager.WriteLine("Closing App Index: " & AppInt)

            Dim tempapplist As List(Of Form) = UI.RunCommands("GetAppList", TryController.Resuteg(TryController.CoreID))

            Dim tempform As Form

            Try
                tempform = tempapplist.Item(AppInt)
            Catch ex As Exception
                If Environment.CommandLine.Contains("/DevMode") = True Then
                    TryController.DebugManager.WriteLine(ex.Message)
                End If
                Return
            End Try

            tempapplist.RemoveAt(AppInt)

            tempform.Close()

            If OpenNewstAppAfterClosingAnApp = True Then
                OpenAppAgain(tempapplist.Item(tempapplist.Count), tempapplist.Count)
            End If

            If IsSettingOpen = True Then
                IsSettingOpen = False
            End If

            OpenFramework_Data.OpenFramework.AppName = ""
        Else
            Try
                currentForm.Close()
            Catch ex As Exception

            End Try

            OpenFramework_Data.OpenFramework.AppName = ""

            If IsSettingOpen = True Then
                IsSettingOpen = False
            End If
        End If
    End Sub

    Public IsInternetOpen As Boolean = False
    Public IsQuickNotesOpen As Boolean = False
    Public IsYoutubeAppOpen As Boolean = False
    Public IsInstagramAppOpen As Boolean = False
    Public IsFacebookAppOpen As Boolean = False
    Public IsSpotifyAppOpen As Boolean = False

    Private Sub InternetPlusPlus_Click(sender As Object, e As EventArgs) Handles InternetPlusPlus.Click
        UI.RunApp("Internet++")
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick

    End Sub

    Private Sub QuickNotes_Click(sender As Object, e As EventArgs) Handles QuickNotes.Click
        UI.RunApp("QuickNotes")
    End Sub

    ''' <summary>Allows an App to enter or leave Fullscreen Mode</summary>
    Public Sub EnableFullAppMode(IsAppFull As Boolean)
        If IsAppFull = True Then
            Panel2.Visible = False
            TimebarPanel.Visible = False
            IsFullScreen = True
        ElseIf IsAppFull = False Then
            Panel2.Visible = True
            TimebarPanel.Visible = True
            IsFullScreen = False
        End If
    End Sub

    ''' <summary>This has been replaced by "EnableFullAppMode"</summary>
    Public Sub HideTaskbar(HideTheTaskbar As Boolean)
        If HideTheTaskbar = True Then
            Panel2.Visible = False
            TimebarPanel.Visible = False
        ElseIf HideTheTaskbar = False Then
            Panel2.Visible = True
            TimebarPanel.Visible = True
        End If
    End Sub

    ''' <summary>This has been replaced by "EnableFullAppMode"</summary>
    Public Sub HideTaskbar(HideTheTaskbar As Boolean, HideOnlyTaskbar As Boolean)
        If HideOnlyTaskbar = True Then
            If HideTheTaskbar = True Then
                Panel2.Visible = False
            ElseIf HideTheTaskbar = False Then
                Panel2.Visible = True
            End If
        ElseIf HideOnlyTaskbar = False Then
            If HideTheTaskbar = True Then
                Panel2.Visible = False
                TimebarPanel.Visible = False
            ElseIf HideTheTaskbar = False Then
                Panel2.Visible = True
                TimebarPanel.Visible = True
            End If
        End If
    End Sub

    Public Function GetRole() As TryController.Roles
        Return User.Role
    End Function

    Private Sub YoutubeButton_Click(sender As Object, e As EventArgs) Handles YoutubeButton.Click
        UI.RunApp("YoutubeApp")
    End Sub

    Private Sub TimeAndDate_Tick(sender As Object, e As EventArgs) Handles TimeAndDate.Tick
        TimeLabel.Text = Format(Now, "HH:mm:ss")

        If IsUsingDarkThemeForPrograms = True Then
            Panel2.BackColor = Color.FromArgb(55, Color.Gray)
            TimebarPanel.BackColor = Color.FromArgb(55, Color.Gray)
        ElseIf IsUsingDarkThemeForPrograms = False Then
            Panel2.BackColor = Color.FromArgb(55, Color.Silver)
            TimebarPanel.BackColor = Color.FromArgb(55, Color.Silver)
        End If

    End Sub

    Public UseNewerAppViewer As Boolean = False

    Private Sub PowerButton_Click(sender As Object, e As EventArgs) Handles PowerButton.Click
        If UseNewerAppViewer = True Then

            If Form2.IsOpen = False Then
                If AppList.Count = 0 Then
                Else
                    Form2.Show()
                    Form2.LoadEverything()
                    Form2.IsOpen = True
                    Form2.TopMost = True
                End If
            ElseIf Form2.IsOpen = True Then
                Form2.Hide()
                Form2.IsOpen = False
                Form2.TopMost = False
            End If


            'Form2.IsFocusOnButton = True
            'If Form2.HasLostFocus = True Then
            '    Form2.Show()
            '    Form2.HasLostFocus = False
            '    Form2.IsFocusOnButton = False
            '    Form2.LoadEverything()
            'Else
            '    Form2.Show()
            '    Form2.HasLostFocus = False
            '    Form2.IsFocusOnButton = False
            '    Form2.LoadEverything()
            'End If
        Else
            If IsControlCenterOpen = True Then
                CloseControlCenter()
            ElseIf IsControlCenterOpen = False Then
                ShowControlCenter()
            End If
        End If


    End Sub

    Private Sub WifiButton_Click(sender As Object, e As EventArgs) Handles WifiButton.Click
        If UseNewerAppViewer = False Then
            If IsControlCenterOpen = True Then
                CloseControlCenter()
            ElseIf IsControlCenterOpen = False Then
                ShowControlCenter()
            End If
        End If


    End Sub

    Private Sub VolumeButton_Click(sender As Object, e As EventArgs) Handles VolumeButton.Click
        If UseNewerAppViewer = True Then
            If IsModernControlCenterOpen = True Then
                CloseControlCenter(True)
            ElseIf IsModernControlCenterOpen = False Then
                ShowControlCenter(True)
            End If
        Else
            If IsControlCenterOpen = True Then
                CloseControlCenter()
            ElseIf IsControlCenterOpen = False Then
                ShowControlCenter()
            End If
        End If


    End Sub

    'Modern Values
    Public ModernControlCenter As ControlCenter
    Public IsModernControlCenterOpen As Boolean = False
    Public ModernControlCenterHasBeenOpened As Boolean = False

    'Older Values (Will be removed at some point)
    Public IsControlCenterOpen As Boolean = False
    Public ControlCenterHasBeenOpened As Boolean = False
    Public ControlCenter As PageSettings

    ''' <summary>This opens the Control Center</summary>
    Public Sub ShowControlCenter(Optional NewControlCenter As Boolean = False)
        If NewControlCenter = True Then
            IsModernControlCenterOpen = True
            Try
                currentForm.Hide()
            Catch ex As Exception
            End Try
            HideTaskbar(True, True)
            If ModernControlCenterHasBeenOpened = False Then
                ModernControlCenter = New ControlCenter
                ModernControlCenterHasBeenOpened = True
            End If
            Panel3.Controls.Add(ModernControlCenter)
            ModernControlCenter.Dock = DockStyle.Fill
        Else
            IsControlCenterOpen = True
            Try
                currentForm.Hide()
            Catch ex As Exception

            End Try
            HideTaskbar(True, True)
            If ControlCenterHasBeenOpened = False Then
                ControlCenter = New PageSettings
                ControlCenterHasBeenOpened = True
            End If
            Panel3.Controls.Add(ControlCenter)
            ControlCenter.Dock = DockStyle.Fill
        End If
    End Sub

    ''' <summary>This closes the Control Center</summary>
    Public Sub CloseControlCenter(Optional NewControlCenter As Boolean = False)
        If NewControlCenter = True Then
            IsModernControlCenterOpen = False
            EnableFullAppMode(False)
            Panel3.Controls.Remove(ModernControlCenter)
            Try
                currentForm.Show()
            Catch ex As Exception
            End Try
        Else
            IsControlCenterOpen = False
            HideTaskbar(False)
            Panel3.Controls.Remove(ControlCenter)
            Try
                currentForm.Show()
            Catch ex As Exception

            End Try
            'Form1.ControlCenter.Dock = DockStyle.Fill
        End If
    End Sub

    Public Function CloseControlCenter_(ob As Object)
        If ob = 1 Then
            Return Timer1
        ElseIf ob = 2 Then
            Return Timer2
        ElseIf ob = 3 Then
            Return TimeAndDate
        ElseIf ob = 4 Then
            Return PowerTimer
        Else
            Return Nothing
        End If
    End Function

    Public BatteryPower As Int64 = 100
    Public HasBattery As Boolean = False

    Dim jja As Int64 = 0

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim ff = MsgBox("A=1|W=2|I=3", MsgBoxStyle.YesNoCancel)
        jja = jja + 1
        If ff = MsgBoxResult.Yes Then
            UI.ShowNotification(NotificationClass.CreateNotification("Form1", "Testing This" & jja.ToString(), NotificationClass.NotificationType.Alert))
        ElseIf ff = MsgBoxResult.No Then
            UI.ShowNotification(NotificationClass.CreateNotification("Form1", "Testing This" & jja.ToString(), NotificationClass.NotificationType.Warring))
        ElseIf ff = MsgBoxResult.Cancel Then
            UI.ShowNotification(NotificationClass.CreateNotification("Form1", "Testing This" & jja.ToString(), NotificationClass.NotificationType.Information))
        End If


    End Sub

    Private Sub InstagramButton_Click(sender As Object, e As EventArgs) Handles InstagramButton.Click
        UI.RunApp("InstagramApp")
    End Sub

    Private Sub FacebookButton_Click(sender As Object, e As EventArgs) Handles FacebookButton.Click
        UI.RunApp("FacebookApp")
    End Sub

    Private Sub SpotifyButton_Click(sender As Object, e As EventArgs) Handles SpotifyButton.Click
        UI.RunApp("SpotifyApp")
    End Sub

    Private Sub CommanderWindowedToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CommanderWindowedToolStripMenuItem.Click
        If DisableConsole = False Then
            Commander.Show()
            Commander.FormBorderStyle = FormBorderStyle.Sizable
            Commander.ShowIcon = True
            Commander.ShowInTaskbar = True
        End If
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If UseNewerAppViewer = True Then
            If ModernControlCenter IsNot Nothing Then
                UI.SaveCurrentNotifications()
            End If
        End If

        If UI.DisableOpenFramework = False Then
            OpenFramework_Data.OpenFramework.SaveButtonOrder(False)
        End If
    End Sub

    Private Sub ToolStripTextBox3_MouseDown(sender As Object, e As MouseEventArgs) Handles ToolStripTextBox3.MouseDown
        'UI.RunCommands(ToolStripTextBox3.Text, User)
    End Sub

    Private Sub LoadAppsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoadAppsToolStripMenuItem.Click
        OpenFramework_Data.OpenFramework.LoadApps(User)
    End Sub

    Private Sub SaveButtonOrderToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveButtonOrderToolStripMenuItem.Click
        OpenFramework_Data.OpenFramework.SaveButtonOrder(False)
    End Sub

    Private Sub RestoreButtonOrderToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RestoreButtonOrderToolStripMenuItem.Click
        OpenFramework_Data.OpenFramework.RestoreButtonOrder(False)
    End Sub

    Private Sub AllAppsButtonToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AllAppsButtonToolStripMenuItem.Click
        PowerButton_Click(sender, e)
    End Sub

    Private Sub ToolStripTextBox3_KeyDown(sender As Object, e As KeyEventArgs) Handles ToolStripTextBox3.KeyDown
        If e.KeyCode = Keys.Enter Then
            UI.RunCommands(ToolStripTextBox3.Text, User)
        End If
    End Sub
End Class
