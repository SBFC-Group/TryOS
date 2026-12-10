Imports System.Reflection
Imports TouchTest

Public Class UI
    Public ReadOnly ShellAppIDs As String() = {"825162", "936352", "84364983", "7384648"}

    Public AppsFolder As String = My.Application.Info.DirectoryPath & "\Apps"
    Public SettingsFolder As String = My.Application.Info.DirectoryPath & "\Settings"
    Public WallpaperFolder As String = My.Application.Info.DirectoryPath & "\Wallpapers"
    Public UsersFolder As String = My.Application.Info.DirectoryPath & "\Users"

    'The User that's logged in's Folder
    ''' <summary>This was only used in early 1.0 builds.</summary>
    Public UserFolder As String = My.Application.Info.DirectoryPath & "\Users\"

    Public DisableOpenFramework As Boolean = False
    Public DisableCustomCode As Boolean = False

    Public Shared Event Command_Exetured(sender As Object, Command As String)

    ''' <summary>This allows you to run a command or run a command and it returns the requested object.</summary>
    Public Function RunCommands(Command As String, User As UserManager, Optional TheForm As Object = Nothing)
        Dim IsUserNothing As Boolean
        IsUserNothing = User.SandboxedUser

        RaiseEvent Command_Exetured(TheForm, Command)

        If Command.Contains("exit") = True Then
            Try
                TheForm.Close()
                Return "Closed myself."
            Catch ex As Exception
                Return "Failed to close myself"
            End Try
        ElseIf Command.Contains("end") = True Then
            Try
                Form1.Close()
                End
            Catch ex As Exception
                System.Threading.Thread.Sleep(1000)
            End Try
            Return "Program tried to close itself."
        ElseIf Command.Contains("windowmode=") = True Then
            If Command.Contains("normal") = True Then
                Try
                    TheForm.WindowState = FormWindowState.Normal
                Catch ex As Exception
                End Try
                Return "Tried to set WindowState to Normal"
            ElseIf Command.Contains("maxi") = True Then
                Try
                    TheForm.WindowState = FormWindowState.Maximized
                Catch ex As Exception
                End Try
                Return "Tried to set WindowState to Maximized"
            ElseIf Command.Contains("mini") = True Then
                Try
                    TheForm.WindowState = FormWindowState.Minimized
                    TheForm.ShowInTaskbar = False
                Catch ex As Exception
                End Try
                Return "Tried to set WindowState to Minimized"
            Else
                Return Nothing
            End If
        ElseIf Command.Contains("run ") = True Then
            If IsUserNothing = False Then
                Dim Text1 As String = Command
                Text1 = Text1.Replace("Console>", "")
                Text1 = Text1.Replace("run ", "")
                Try
                    RunShellPrograms(Text1)
                    Return "Started ShellProgram. " & Text1
                Catch ex As Exception
                    Return "Failed to start ShellProgram. " & Text1
                End Try
            Else
                Return Nothing
            End If
        ElseIf Command.Contains("start ") = True Then
            If IsUserNothing = False Then
                Dim Text1 As String = Command
                Text1 = Text1.Replace("Console>", "")
                Text1 = Text1.Replace("start ", "")
                Try
                    OpenFormByName("TouchTest." & Text1)
                    Return "Started form. " & Text1
                Catch ex As Exception
                    Return "Failed to start form. " & Text1
                End Try
            Else
                Return Nothing
            End If
        ElseIf Command.Contains("RunApp ") = True Then
            If IsUserNothing = False Then
                Dim Text1 As String = Command
                Text1 = Text1.Replace("Console>", "")
                Text1 = Text1.Replace("RunApp ", "")
                Try
                    Form1.OpenChildForm(GetForm("TouchTest." & Text1))
                    Return "Opened a form as a child inside Form1."
                Catch ex As Exception
                    Return "Failed to find or open a form as a child"
                End Try
            Else
                Return Nothing
            End If
        ElseIf Command.Contains("RunOpenFrameworkApp ") = True Then
            If IsUserNothing = False Then
                Command = Command.Replace("Console>", "")
                Command = Command.Replace("RunOpenFrameworkApp ", "")
                Form1.OpenChildForm(GetFormFromAppDll(Command))
                Return Nothing
            Else
                Return Nothing
            End If
        ElseIf Command.Contains("ColorDialog") = True Then
            Dim newcolordialog As New Dialog8
            If newcolordialog.ShowDialog = DialogResult.OK Then
                Return newcolordialog.Color
            End If
            Return Nothing
        ElseIf Command.Contains("Loadjpg ") = True Then
            If IsUserNothing = False Then
                Dim Text1 As String = Command
                Text1 = Text1.Replace("Console>", "")
                Text1 = Text1.Replace("Loadjpg ", "")
                UploadWallpaperToShell(Convert.ToInt64(Text1), "jpg")
                Return "Tried to load an Wallpaper using the jpg format."
            Else
                Return Nothing
            End If
        ElseIf Command.Contains("Loadpng ") = True Then
            If IsUserNothing = False Then
                Dim Text1 As String = Command
                Text1 = Text1.Replace("Console>", "")
                Text1 = Text1.Replace("Loadpng ", "")
                UploadWallpaperToShell(Convert.ToInt64(Text1), "png")
                Return "Tried to load an Wallpaper using the png format."
            Else
                Return Nothing
            End If
        ElseIf Command.Contains("Loadgif ") = True Then
            If IsUserNothing = False Then
                Dim Text1 As String = Command
                Text1 = Text1.Replace("Console>", "")
                Text1 = Text1.Replace("Loadgif ", "")
                UploadWallpaperToShell(Convert.ToInt64(Text1), "gif")
                Return "Tried to load an Wallpaper using the gif format."
            Else
                Return Nothing
            End If
        ElseIf Command.Contains("RunUserControl ") = True Then
            If IsUserNothing = False Then
                Dim Text1 As String = Command
                Text1 = Text1.Replace("Console>", "")
                Text1 = Text1.Replace("RunUserControl ", "")
                RunUserControl(Text1)
                Return "Started an Usercontrol. (Inside a form)"
            Else
                Return Nothing
            End If
        ElseIf Command.Contains("installapp ") = True Then
            If IsUserNothing = False Then
                Dim Text1 As String = Command
                Text1 = Text1.Replace("Console>", "")
                Text1 = Text1.Replace("installapp ", "")
                TryOS_Store_Manager.Class1.InstallTryOSApp(Text1)
                Return "Trying to install: " & Text1
            Else
                Return Nothing
            End If
        ElseIf Command.Contains("RunTestSniper") = True Then
            If IsUserNothing = False Then
                Dim gg As New Sniper
                gg.ShowDialog()
            End If
            Return Nothing
        ElseIf Command.Contains("GetVersionObject") = True Then
            Return My.Application.Info.Version
        ElseIf Command.Contains("RefreshTaskInteracter") = True Then
            OpenFramework_Data.OpenFramework.RestoreButtonOrder(False)
            Return Nothing
        ElseIf Command.Contains("ReloadTaskInteracter") = True Then
            OpenFramework_Data.OpenFramework.SaveButtonOrder(False)
            Dim co As New List(Of Control)
            For Each c As Control In OpenFramework_Data.OpenFramework.FlowLayoutPanelUse.Controls
                co.Add(c)
            Next
            OpenFramework_Data.OpenFramework.FlowLayoutPanelUse.Controls.Clear()
            For Each c As Control In co
                c.Dispose()
            Next
            OpenFramework_Data.OpenFramework.LoadApps(Form1.SandboxedUser)
            OpenFramework_Data.OpenFramework.RestoreButtonOrder(False)
            Return Nothing
        ElseIf Command.Contains("GetBranch") = True Then
            Return TryController.GetBranch
        ElseIf Command.Contains("SetAppIndex ") = True Then
            If User.Role = TryController.Roles.Developer Then
            ElseIf User.Role = TryController.Roles.Program Then
            Else
                Return Nothing
            End If
            Command = Command.Replace("Console>", "")
            Command = Command.Replace("SetAppIndex ", "")
            Try
                Form1.CurrentOpenAppIndex = Convert.ToInt64(Command)
                Return Form1.CurrentOpenAppIndex
            Catch ex As Exception
                Return Nothing
            End Try
        ElseIf Command.Contains("GetAppIndex") = True Then
            If User.Role = TryController.Roles.Developer Then
            ElseIf User.Role = TryController.Roles.Program Then
            Else
                Return Nothing
            End If
            Return Form1.CurrentOpenAppIndex
        ElseIf Command.Contains("GetAppList") Then
            If User.Role = TryController.Roles.Developer Then
            ElseIf User.Role = TryController.Roles.Program Then
            Else
                Return Nothing
            End If
            Return Form1.AppList
        ElseIf Command.Contains("SetWallpaper ") = True Then
            Dim Text1 As String = Command
            Text1 = Text1.Replace("Console>", "")
            Text1 = Text1.Replace("SetWallpaper ", "")
            If My.Computer.FileSystem.FileExists(Text1) Then
                Form1.Panel1.BackgroundImage = Bitmap.FromFile(Text1)
                Return $"Loaded Wallpaper from {Text1}"
            Else
                Return $"Failed To Load Wallpaper from {Text1}. The file does not exist."
            End If


        ElseIf Command.Contains("GetWallpaper") = True Then
            Return Form1.Panel1.BackgroundImage
        ElseIf Command.Contains("GetDefaultApps") = True Then
            Return New DefaultAppClass(Form1.User)
        ElseIf Command.Contains("whoami") = True Then
            If Command.Contains("/nogui") = True Then
                If Command.Contains("/role") = True Then
                    Return Form1.User.Role
                Else
                    Return Form1.User.GetUsername()
                End If
            Else
                If Command.Contains("/role") = True Then
                    'Dim TheRole As TryController.Roles = Form1.User.Role
                    'Dim StringRole As String

                    'If TheRole = TouchTest.TryController.Roles.StandardSandbox Then
                    '    StringRole = "StandardSandbox"
                    'ElseIf TheRole = TouchTest.TryController.Roles.Guest Then
                    '    StringRole = "Guest"
                    'ElseIf TheRole = TouchTest.TryController.Roles.Standard Then
                    '    StringRole = "Standard"
                    'ElseIf TheRole = TouchTest.TryController.Roles.Administrator Then
                    '    StringRole = "Administrator"
                    'ElseIf TheRole = TouchTest.TryController.Roles.Program Then
                    '    StringRole = "Program"
                    'ElseIf TheRole = TouchTest.TryController.Roles.Developer Then
                    '    StringRole = "Developer"
                    'Else
                    '    StringRole = "Unknown"
                    'End If
                    ShowError(Form1.User.Role.ToString)
                    Return Form1.User.Role.ToString
                Else
                    ShowError(Form1.User.GetUsername())
                    Return Form1.User.GetUsername()
                End If
            End If
        ElseIf Command.Contains("ThemeManager") = True Then
            If Command.Contains("/GetResource") = True Then
                If Command.Contains(" DarkModeForApps") = True Then
                    Return Form1.IsUsingDarkThemeForApps
                ElseIf Command.Contains(" DarkModeForPrograms") = True Then
                    Return Form1.IsUsingDarkThemeForPrograms
                Else
                    Return Nothing
                End If
            ElseIf Command.Contains("/SetResource") = True Then
                If Command.Contains(" DarkModeForApps") = True Then
                    Command = Command.Replace("Console>", "")
                    Command = Command.Replace("ThemeManager /SetResource DarkModeForApps=", "")
                    Try
                        Form1.IsUsingDarkThemeForApps = Convert.ToBoolean(Command)
                    Catch ex As Exception
                    End Try
                    Return Command
                ElseIf Command.Contains(" DarkModeForPrograms") = True Then
                    Command = Command.Replace("Console>", "")
                    Command = Command.Replace("ThemeManager /SetResource DarkModeForPrograms=", "")
                    Try
                        Form1.IsUsingDarkThemeForPrograms = Convert.ToBoolean(Command)
                    Catch ex As Exception
                    End Try
                    Return Command

                Else
                    Return Nothing
                End If
            Else
                Return Nothing
            End If
        ElseIf Command.Contains("RunTestFileExplorer") = True Then
            If IsUserNothing = False Then
                TestFileExplorer.Show()
                Return Nothing
            Else
                Return Nothing
            End If
        ElseIf Command.Contains("RunUserTestFileExplorer") = True Then
            If IsUserNothing = False Then
                TestFileExplorer.rootPath = UserFolder
                TestFileExplorer.Show()
                Return Nothing
            Else
                Return Nothing
            End If
        ElseIf Command.Contains("Restore-TryOS-Store") = True Then
            If IsUserNothing = False Then
                If My.Computer.FileSystem.DirectoryExists(AppsFolder & "\TryOS_Store") Then
                    My.Computer.FileSystem.DeleteDirectory(AppsFolder & "\TryOS_Store", FileIO.DeleteDirectoryOption.DeleteAllContents)
                End If
                My.Computer.FileSystem.WriteAllBytes(My.Application.Info.DirectoryPath & "\Store.tryapp", My.Resources.TryOS_Store, False)
                TryOS_Store_Manager.Class1.InstallTryOSApp(My.Application.Info.DirectoryPath & "\Store.tryapp")
                My.Computer.FileSystem.DeleteFile(My.Application.Info.DirectoryPath & "\Store.tryapp", FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.DeletePermanently)
                Return Nothing
            Else
                Return Nothing
            End If

        Else
            Return Nothing
        End If
    End Function

    Public Sub StartCMD(Optional GG As String = "New")
        Form1.OpenChildForm(New Commander)
    End Sub

    Public Function Q_F(ob As Object) As Object
        If ob = "4321" Then
            Return My.Application.OpenForms
        Else
            Return Nothing
        End If
    End Function

    Public LogonBool As Boolean = False

    Public Sub RunUserControl(UserControl As String)
        Dim UserControlThing = UserControl
        If UserControl = "InfoApp" Then
            Dim WindowThing As New Form
            Dim UserControlThing2 As New InfoApp
            WindowThing.Dock = DockStyle.None
            WindowThing.Controls.Add(UserControlThing2)
            WindowThing.Size = UserControlThing2.Size
            WindowThing.Text = UserControlThing2.Name
            WindowThing.Show()
        ElseIf UserControl = "Search_App" Then
            Dim WindowThing As New Form
            Dim UserControlThing2 As New Search_App
            WindowThing.Dock = DockStyle.None
            WindowThing.Controls.Add(UserControlThing2)
            WindowThing.Size = UserControlThing2.Size
            WindowThing.Text = UserControlThing2.Name
            WindowThing.Show()
        ElseIf UserControl = "StartMenu_GUI" Then
            Dim WindowThing As New Form
            Dim UserControlThing2 As New StartMenu_GUI
            WindowThing.Dock = DockStyle.None
            WindowThing.Controls.Add(UserControlThing2)
            WindowThing.Size = UserControlThing2.Size
            WindowThing.Text = UserControlThing2.Name
            WindowThing.Show()
        ElseIf UserControl = "SettingsApp" Then
            Dim WindowThing As New Form
            Dim UserControlThing2 As New SettingsApp
            WindowThing.Dock = DockStyle.None
            WindowThing.Controls.Add(UserControlThing2)
            WindowThing.Size = UserControlThing2.Size
            WindowThing.Text = UserControlThing2.Name
            WindowThing.Show()
        ElseIf UserControl = "Taskbar_GUI" Then
            Dim WindowThing As New Form
            Dim UserControlThing2 As New Taskbar_GUI
            WindowThing.Dock = DockStyle.None
            WindowThing.Controls.Add(UserControlThing2)
            WindowThing.Size = UserControlThing2.Size
            WindowThing.Text = UserControlThing2.Name
            WindowThing.Show()
        ElseIf UserControl = "ThemeApp" Then
            Dim WindowThing As New Form
            Dim UserControlThing2 As New ThemeApp
            WindowThing.Dock = DockStyle.None
            WindowThing.Controls.Add(UserControlThing2)
            WindowThing.Size = UserControlThing2.Size
            WindowThing.Text = UserControlThing2.Name
            WindowThing.Show()
        ElseIf UserControl = "UserSettingsApp" Then
            Dim WindowThing As New Form
            Dim UserControlThing2 As New UserSettingsApp
            WindowThing.Dock = DockStyle.None
            WindowThing.Controls.Add(UserControlThing2)
            WindowThing.Size = UserControlThing2.Size
            WindowThing.Text = UserControlThing2.Name
            WindowThing.Show()
        ElseIf UserControl = "WifiPanel" Then
            Dim WindowThing As New Form
            Dim UserControlThing2 As New WifiPanel
            WindowThing.Dock = DockStyle.None
            WindowThing.Controls.Add(UserControlThing2)
            WindowThing.Size = UserControlThing2.Size
            WindowThing.Text = UserControlThing2.Name
            WindowThing.Show()
        End If
    End Sub

    ''' <summary>This isn't used.</summary>
    Public Sub CreateNewUser(Username As String, Password As String)
    End Sub

    ''' <summary>This loads the shell. (Form1)</summary>
    Public Sub LoadShell(Optional Username As String = "", Optional Password As String = "")
        If Username = "" Then

        Else
            Form1.Username = Username
            Form1.Password = Password
        End If
        Form1.Show()
    End Sub

    ''' <summary>This isn't used</summary>
    Public Sub RunShellPrograms(Run_ As String)
        If Run_ = "LogonPage" Then
            Form48.Show()
            Console.ShowInTaskbar = False
            Console.WindowState = FormWindowState.Minimized
        ElseIf Run_ = "shell" Then
            LoadShell()
            Console.ShowInTaskbar = False
            Console.WindowState = FormWindowState.Minimized
        ElseIf Run_ = "Data" Then
            Data_Formater.Show()
        End If
    End Sub

    Public Sub Run(Run_ As String)
        If Run_ = "Form1" Then
            Form1.Show()
        ElseIf Run_ = "Form15" Then
            Form15.Show()
        ElseIf Run_ = "Form48" Then
            Form48.Show()
        ElseIf Run_ = "AppRunner" Then
            AppRunner.Show()
        ElseIf Run_ = "Console" Then
            Console.Show()
        ElseIf Run_ = "Internetplusplus" Then
            Internetplusplus.Show()
        ElseIf Run_ = "load at start" Then
            load_at_start.Show()
        ElseIf Run_ = "UI" Then
            Show()
        ElseIf Run_ = "About2" Then
            About2.ShowDialog()
        ElseIf Run_ = "Data Formater" Then
            Data_Formater.Show()
        ElseIf Run_ = "SettingsForm" Then
            SettingsForm.Show()
        ElseIf Run_ = "HelpWindow" Then
            HelpWindow.Show()
        ElseIf Run_ = "DebugApp" Then
            DebugApp.Show()
        ElseIf Run_ = "YoutubeApp" Then
            YoutubeApp.Show()
        ElseIf Run_ = "UUWApp" Then
            UUWApp.Show()
        ElseIf Run_ = "USWApp" Then
            USWApp.Show()
        ElseIf Run_ = "Commander" Then
            Commander.Show()
        ElseIf Run_ = "SettingsForm" Then
            SettingsForm.Show()
        ElseIf Run_ = "TryController" Then
            TryController.Show()
        End If
    End Sub

    Public Sub RunApp(Run_ As String, Optional arg1 As String = "Null=Nothing")
        If Run_ = "Settings" Then
            If Form1.IsSettingOpen = False Then
                Form1.OpenChildForm(New SettingsForm, arg1)
                Form1.IsSettingOpen = True
            End If
            If Form1.IsInstagramAppOpen = True Then
                Form1.IsInstagramAppOpen = False
            End If
            If Form1.IsFacebookAppOpen = True Then
                Form1.IsFacebookAppOpen = False
            End If
            If Form1.IsInternetOpen = True Then
                Form1.IsInternetOpen = False
            End If
            If Form1.IsQuickNotesOpen = True Then
                Form1.IsQuickNotesOpen = False
            End If
            If Form1.IsYoutubeAppOpen = True Then
                Form1.IsYoutubeAppOpen = False
            End If
            If Form1.IsSpotifyAppOpen = True Then
                Form1.IsSpotifyAppOpen = False
            End If
        ElseIf Run_ = "Internet++" Then
            If Form1.IsInternetOpen = False Then
                Form1.OpenChildForm(New Internetplusplus, arg1)
                Form1.IsInternetOpen = True
            End If
            If Form1.IsInstagramAppOpen = True Then
                Form1.IsInstagramAppOpen = False
            End If
            If Form1.IsFacebookAppOpen = True Then
                Form1.IsFacebookAppOpen = False
            End If
            If Form1.IsSettingOpen = True Then
                Form1.IsSettingOpen = False
            End If
            If Form1.IsQuickNotesOpen = True Then
                Form1.IsQuickNotesOpen = False
            End If
            If Form1.IsYoutubeAppOpen = True Then
                Form1.IsYoutubeAppOpen = False
            End If
            If Form1.IsSpotifyAppOpen = True Then
                Form1.IsSpotifyAppOpen = False
            End If
        ElseIf Run_ = "QuickNotes" Then
            If Form1.IsQuickNotesOpen = False Then
                Form1.OpenChildForm(New Form15, arg1)
                If arg1 = "" Then
                ElseIf arg1 = "Null=Nothing" Then
                Else

                End If
                Form1.IsQuickNotesOpen = True
            End If
            If Form1.IsInstagramAppOpen = True Then
                Form1.IsInstagramAppOpen = False
            End If
            If Form1.IsFacebookAppOpen = True Then
                Form1.IsFacebookAppOpen = False
            End If
            If Form1.IsSettingOpen = True Then
                Form1.IsSettingOpen = False
            End If
            If Form1.IsInternetOpen = True Then
                Form1.IsInternetOpen = False
            End If
            If Form1.IsYoutubeAppOpen = True Then
                Form1.IsYoutubeAppOpen = False
            End If
            If Form1.IsSpotifyAppOpen = True Then
                Form1.IsSpotifyAppOpen = False
            End If
        ElseIf Run_ = "YoutubeApp" Then
            If Form1.IsYoutubeAppOpen = False Then
                Form1.OpenChildForm(New YoutubeApp, arg1)
                Form1.IsYoutubeAppOpen = True
            End If
            If Form1.IsInstagramAppOpen = True Then
                Form1.IsInstagramAppOpen = False
            End If
            If Form1.IsFacebookAppOpen = True Then
                Form1.IsFacebookAppOpen = False
            End If
            If Form1.IsSettingOpen = True Then
                Form1.IsSettingOpen = False
            End If
            If Form1.IsInternetOpen = True Then
                Form1.IsInternetOpen = False
            End If
            If Form1.IsQuickNotesOpen = True Then
                Form1.IsQuickNotesOpen = False
            End If
            If Form1.IsSpotifyAppOpen = True Then
                Form1.IsSpotifyAppOpen = False
            End If
        ElseIf Run_ = "InstagramApp" Then
            If Form1.IsInstagramAppOpen = False Then
                Form1.OpenChildForm(New InstagramApp, arg1)
                Form1.IsInstagramAppOpen = True
            End If
            If Form1.IsFacebookAppOpen = True Then
                Form1.IsFacebookAppOpen = False
            End If
            If Form1.IsYoutubeAppOpen = True Then
                Form1.IsYoutubeAppOpen = False
            End If
            If Form1.IsSettingOpen = True Then
                Form1.IsSettingOpen = False
            End If
            If Form1.IsInternetOpen = True Then
                Form1.IsInternetOpen = False
            End If
            If Form1.IsQuickNotesOpen = True Then
                Form1.IsQuickNotesOpen = False
            End If
            If Form1.IsSpotifyAppOpen = True Then
                Form1.IsSpotifyAppOpen = False
            End If
        ElseIf Run_ = "FacebookApp" Then
            If Form1.IsFacebookAppOpen = False Then
                Form1.OpenChildForm(New FacebookApp, arg1)
                Form1.IsFacebookAppOpen = True
            End If
            If Form1.IsInstagramAppOpen = True Then
                Form1.IsInstagramAppOpen = False
            End If
            If Form1.IsYoutubeAppOpen = True Then
                Form1.IsYoutubeAppOpen = False
            End If
            If Form1.IsSettingOpen = True Then
                Form1.IsSettingOpen = False
            End If
            If Form1.IsInternetOpen = True Then
                Form1.IsInternetOpen = False
            End If
            If Form1.IsQuickNotesOpen = True Then
                Form1.IsQuickNotesOpen = False
            End If
            If Form1.IsSpotifyAppOpen = True Then
                Form1.IsSpotifyAppOpen = False
            End If
        ElseIf Run_ = "SpotifyApp" Then
            If Form1.IsSpotifyAppOpen = False Then
                Form1.OpenChildForm(New SpotifyApp, arg1)
                Form1.IsSpotifyAppOpen = True
            End If
            If Form1.IsInstagramAppOpen = True Then
                Form1.IsInstagramAppOpen = False
            End If
            If Form1.IsFacebookAppOpen = True Then
                Form1.IsFacebookAppOpen = False
            End If
            If Form1.IsYoutubeAppOpen = True Then
                Form1.IsYoutubeAppOpen = False
            End If
            If Form1.IsSettingOpen = True Then
                Form1.IsSettingOpen = False
            End If
            If Form1.IsInternetOpen = True Then
                Form1.IsInternetOpen = False
            End If
            If Form1.IsQuickNotesOpen = True Then
                Form1.IsQuickNotesOpen = False
            End If
        End If
    End Sub

    Public GiveValuestoForm1 As Boolean = True
    Public WallpaperNumber As Integer = 1

    Public IsOldWallpaperUsable As Boolean = False

    Public Sub UploadWallpaperToShell(Number As Integer, FileFormat As String)
        If IsOldWallpaperUsable = False Then
            If Environment.CommandLine.Contains("/DevMode") = True Then
                TryController.DebugManager.WriteLine("The Older Wallpaper System is disabled.")
            End If
            Return
        End If
        If FileFormat.StartsWith(".") Then
            FileFormat = FileFormat.Replace(".", "")
        End If
        If My.Computer.FileSystem.FileExists(My.Application.Info.DirectoryPath & "\Wallpapers\Wallpaper_" & Number.ToString & "." & FileFormat) Then
            WallpaperNumber = Number

            Dim Test As Bitmap = Bitmap.FromFile(WallpaperFolder & "\Wallpaper_" & Number.ToString & "." & FileFormat)
            'Dim sd As New PictureBox
            'sd.Load(My.Application.Info.DirectoryPath & "\Wallpapers\Wallpaper_" & Number.ToString & "." & FileFormat)
            Form1.Panel1.BackgroundImage = Test
            If GiveValuestoForm1 = True Then
                Form1.LoadedWallpaper = Number
                Form1.WallpaperFileFormat = FileFormat
            End If
        Else
            If Number = 0 Then
            Else
                Dim Number2 As Integer = Number
                Number2 = Number2 - 1
                UploadWallpaperToShell(Number2, FileFormat)
            End If
        End If
    End Sub

    Public Sub LogOut()
        Try
            Form1.currentForm.Close()
        Catch ex As Exception
        End Try
        Form1.Close()
        UserFolder = UsersFolder & "\"
        System.Threading.Thread.Sleep(500)
        LogonBool = False
        LogonForm.Show()
        System.Threading.Thread.Sleep(500)
        Close()
    End Sub

    Public Sub OpenFormByName(formName As String)
        ' Get the current assembly
        Dim asm As Assembly = Assembly.GetExecutingAssembly()

        ' Get the type from the assembly by name
        Dim formType As Type = asm.GetType(formName)

        ' Check if the type exists and is a Form
        If formType IsNot Nothing AndAlso formType.IsSubclassOf(GetType(Form)) Then
            ' Create an instance of the form dynamically
            Dim formInstance As Form = CType(Activator.CreateInstance(formType), Form)
            Try
                formInstance.Show()
            Catch ex As Exception

            End Try
        Else
            MsgBox("Form '" & formName & "' not found or is not a valid Form.")
        End If
    End Sub

    Public Function GetForm(formName As String) As Object
        ' Get the current assembly
        Dim asm As Assembly = Assembly.GetExecutingAssembly()

        ' Get the type from the assembly by name
        Dim formType As Type = asm.GetType(formName)

        ' Check if the type exists and is a Form
        If formType IsNot Nothing AndAlso formType.IsSubclassOf(GetType(Form)) Then
            ' Create an instance of the form dynamically
            Dim formInstance As Form = CType(Activator.CreateInstance(formType), Form)
            'formInstance.Show()
            Return formInstance
        Else
            MsgBox("Form '" & formName & "' not found or is not a valid Form.")
            Return Nothing
        End If
    End Function

    Public Function GetFormFromAppDll(DllPath As String) As Object
        Try
            Dim asm As Assembly = Assembly.LoadFrom(DllPath)

            ' Find all types that implement OpenFramework_Interface
            For Each t In asm.GetTypes()
                If GetType(OpenFramework_Interface).IsAssignableFrom(t) AndAlso Not t.IsInterface AndAlso Not t.IsAbstract Then
                    Try
                        Dim plugin As OpenFramework_Interface = CType(Activator.CreateInstance(t), OpenFramework_Interface)

                        Dim tempfileinfo As New IO.FileInfo(DllPath)

                        Form1.CurrentAppDir = tempfileinfo.Directory.FullName

                        plugin.Initialize(OpenFramework_Data.OpenFramework.loadapps(TryController.CoreID))

                        Return plugin.GetForm()
                    Catch ex As Exception
                        If Environment.CommandLine.Contains("/DevMode") = True Then
                            TryController.DebugManager.WriteLine(ex.Message)
                        End If
                        ShowError(ex.Message)
                    End Try
                End If
            Next
            Return Nothing
        Catch Exceptionthing As Exception
            If Environment.CommandLine.Contains("/DevMode") = True Then
                TryController.DebugManager.WriteLine(Exceptionthing.Message)
            End If
            ShowError(Exceptionthing.Message)
            Return Nothing
        End Try
    End Function

    Public Sub ChangeObjectPropertyByName(container As Object, objectName As String, propertyName As String, value As Object)
        ' Get the field (control) from the container using reflection
        Dim objField As FieldInfo = container.GetType().GetField(objectName, BindingFlags.NonPublic Or BindingFlags.Instance)

        If objField IsNot Nothing Then
            Dim controlObj As Object = objField.GetValue(container)

            ' Get the property to change
            Dim prop As PropertyInfo = controlObj.GetType().GetProperty(propertyName)

            If prop IsNot Nothing AndAlso prop.CanWrite Then
                prop.SetValue(controlObj, value)
            Else
                MessageBox.Show("Property not found or not writable.")
            End If
        Else
            MessageBox.Show("Object not found.")
        End If
    End Sub
    'ChangeObjectPropertyByName(Me, "Button1", "Text", "Clicked!")

    Public MyNewButtonName As String
    Public MyNewButtonText As String
    Public MyNewButtonAction As Action

    Public Sub ShowStopWindow(ex As Exception)
        Dim MyForm As New StopWindow
        MyForm.RichTextBox1.Text = ex.Message & "

" & ex.Source
        MyForm.Show()
    End Sub

    Public Sub ShowStopWindow(ex As String)
        Dim MyForm As New StopWindow
        MyForm.RichTextBox1.Text = ex
        MyForm.Show()
    End Sub

    Public Sub ShowStopWindow(ex As String, source As String)
        Dim MyForm As New StopWindow
        MyForm.FullStopMessage = ex
        MyForm.RichTextBox1.Text = ex & "

" & source

        MyForm.Show()
    End Sub

    Public Sub ShowError()
        ErrorMSGBox.ShowError("", ErrorMSGBox.Alerts.Information)
    End Sub

    Public Sub ShowError(Text As String)
        ErrorMSGBox.ShowError(Text, ErrorMSGBox.Alerts.Information)
    End Sub

    Public Sub ShowError(Text As String, Alert As ErrorMSGBox.Alerts)
        ErrorMSGBox.ShowError(Text, Alert)
    End Sub

    ''' <summary>Allows an App to enter or leave Fullscreen Mode</summary>
    Public Sub EnableFullAppMode(IsAppFull As Boolean)
        Form1.EnableFullAppMode(IsAppFull)
    End Sub

    ''' <summary>This can allow you to minimize or close the current OpenFramework App</summary>
    Public Sub MinimizeOrCloseCurrentOpenFrameworkApp(MinimizeCurrentApp As Boolean)
        If MinimizeCurrentApp = True Then
            If Form1.Panel3.Tag IsNot Nothing Then
                Form1.Panel3.Controls.Remove(Form1.Panel3.Tag)
            End If
        Else
            Form1.AppList.RemoveAt(Form1.AppList.IndexOf(Form1.currentForm))

            Form1.currentForm.Close()

            OpenFramework_Data.OpenFramework.AppName = ""
        End If
    End Sub

    Public Sub ShowNotification(NotificationClass As NotificationClass)
        If Form1.ModernControlCenter Is Nothing Then
            Form1.ModernControlCenterHasBeenOpened = True
            Form1.ModernControlCenter = New ControlCenter
        End If
        Form1.ModernControlCenter.CreateNotificationBox(NotificationClass)
    End Sub

    Private Function Encode_Local_1(Text As String) As String
        Dim byt As Byte() = System.Text.Encoding.UTF8.GetBytes(Text)
        Text = Convert.ToBase64String(byt)
        byt = System.Text.Encoding.UTF8.GetBytes(Text)
        Text = Convert.ToBase64String(byt)
        Return Text
    End Function

    Private Function Decode_Local_1(Text As String) As String
        Dim b As Byte() = Convert.FromBase64String(Text)
        Text = System.Text.Encoding.UTF8.GetString(b)
        b = Convert.FromBase64String(Text)
        Text = System.Text.Encoding.UTF8.GetString(b)
        Return Text
    End Function

    Public Sub SaveCurrentNotifications()
        If My.Computer.FileSystem.DirectoryExists(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications") = True Then
            If Form1.ModernControlCenter Is Nothing Then Return

            Dim NotiList As String = Nothing

            Dim FirstHasHappened As Boolean = False

            Dim NotiInPath As New List(Of String)

            For Each Noti As NotificationBox In Form1.ModernControlCenter.FlowLayoutPanel1.Controls
                NotiInPath.Add(Noti.NotificationName)

                If FirstHasHappened = False Then
                    NotiList = Noti.NotificationName
                    FirstHasHappened = True
                Else
                    NotiList = NotiList & "|" & Noti.NotificationName
                End If

                If My.Computer.FileSystem.DirectoryExists(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\" & Noti.NotificationName) = True Then Continue For

                'Create Notification's Folder
                My.Computer.FileSystem.CreateDirectory(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\" & Noti.NotificationName)

                My.Computer.FileSystem.WriteAllText(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\" & Noti.NotificationName & "\Title.txt", Encode_Local_1(Noti.NotificationInfo.Name), False)

                My.Computer.FileSystem.WriteAllText(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\" & Noti.NotificationName & "\Text.txt", Encode_Local_1(Noti.NotificationInfo.Text), False)

                If Noti.NotificationInfo.Notification = NotificationClass.NotificationType.Information Then
                    My.Computer.FileSystem.WriteAllText(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\" & Noti.NotificationName & "\NotificationType.txt", Encode_Local_1("1"), False)
                ElseIf Noti.NotificationInfo.Notification = NotificationClass.NotificationType.Warring Then
                    My.Computer.FileSystem.WriteAllText(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\" & Noti.NotificationName & "\NotificationType.txt", Encode_Local_1("2"), False)
                ElseIf Noti.NotificationInfo.Notification = NotificationClass.NotificationType.Alert Then
                    My.Computer.FileSystem.WriteAllText(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\" & Noti.NotificationName & "\NotificationType.txt", Encode_Local_1("3"), False)
                ElseIf Noti.NotificationInfo.Notification = NotificationClass.NotificationType.SomethingElse Then
                    My.Computer.FileSystem.WriteAllText(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\" & Noti.NotificationName & "\NotificationType.txt", Encode_Local_1("4"), False)
                End If

            Next

            If NotiList = Nothing Then
                If My.Computer.FileSystem.FileExists(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\NotificationList.txt") Then
                    My.Computer.FileSystem.DeleteFile(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\NotificationList.txt")
                End If
            Else
                My.Computer.FileSystem.WriteAllText(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\NotificationList.txt", Encode_Local_1(NotiList), False)
            End If

            CheckIfNotificationExists(NotiInPath)
        End If
    End Sub

    Public Sub CheckIfNotificationExists(NotiInPath As List(Of String))
        Dim DoesNotExistAnymore As New List(Of String)

        Dim files() As System.IO.DirectoryInfo
        Dim dirinfo As New System.IO.DirectoryInfo(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications")
        files = dirinfo.GetDirectories("*", IO.SearchOption.TopDirectoryOnly)
        For Each file In files
            'TryController.DebugManager.WriteLine(file.Name)

            If NotiInPath.Contains(file.Name) = False Then
                DoesNotExistAnymore.Add(file.Name)
            End If
        Next

        For Each s As String In DoesNotExistAnymore
            My.Computer.FileSystem.DeleteDirectory(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\" & s, FileIO.DeleteDirectoryOption.DeleteAllContents)
        Next

    End Sub

    Public Sub LoadNotifications()
        If My.Computer.FileSystem.DirectoryExists(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications") = True Then
            If Form1.ModernControlCenter Is Nothing Then Return

            If My.Computer.FileSystem.FileExists(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\NotificationList.txt") = False Then Return

            Dim NotiSplit As String() = Decode_Local_1(My.Computer.FileSystem.ReadAllText(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\NotificationList.txt")).Split("|"c)

            For Each NotiString As String In NotiSplit
                If My.Computer.FileSystem.DirectoryExists(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\" & NotiString) Then
                    Form1.ModernControlCenter.CreateNotificationBox(NotificationClass.CreateNotification(Decode_Local_1(My.Computer.FileSystem.ReadAllText(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\" & NotiString & "\Title.txt")), Decode_Local_1(My.Computer.FileSystem.ReadAllText(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\" & NotiString & "\Text.txt")), Convert.ToInt64(Decode_Local_1(My.Computer.FileSystem.ReadAllText(Form1.User.GetUserFolderPath() & "\Settings\PastNotifications\" & NotiString & "\NotificationType.txt")))), True, NotiString)
                End If
            Next
        End If
    End Sub

    Public Sub ShowAboutDialog()
        About2.ShowDialog()
    End Sub

    Public Sub ShowAboutDialog(ProgramName As String, Version As Version, Copyright As String, MadeBy As String)

        About2.PutTryOSVersion = False
        About2.Label1.Text = "Software Name : " & ProgramName
        About2.Label2.Text = "Version : " & Version.ToString()
        About2.Label3.Text = Copyright
        About2.Label4.Text = "Made by : " & MadeBy

        About2.ShowDialog()
    End Sub
End Class