Namespace TryOS_Filesystem
    Public Class Filesystem_TryOS_Temp
        Private Local_Filesystem As TryOS_Filesystem.Filesystem_TryOS

        Private user As UserManager

        Private FolderPath As String

        Public Sub New(Optional ID As Int64 = 0, Optional user As UserManager = Nothing)
            If Not ID = TryController.CoreID Then Return

            CreateTempFolder(user)

            If user Is Nothing Then
                Me.user = Form1.SandboxedUser
            Else
                Me.user = user
            End If

        End Sub

        Private Function GetRandomInt() As Int64
            Dim random As New Random
            Return random.Next(100000000, 999999999)
        End Function

        Private Sub CreateTempFolder(user As UserManager)
            If user Is Nothing Then
                user = Form1.SandboxedUser
            End If

            Local_Filesystem = New Filesystem_TryOS(user)

            Dim TempFolderPath As String = Local_Filesystem.GetWindowsPath("user:\Temp")

            Dim int As Int64 = GetRandomInt()

            If Local_Filesystem.DirectoryExists("user:\Temp\" & int.ToString()) Then
                int = GetRandomInt()
                If Local_Filesystem.DirectoryExists("user:\Temp\" & int.ToString()) Then
                    Return
                End If
            End If

            Local_Filesystem.CreateDirectory("user:\Temp\" & int.ToString())

            FolderPath = "user:\Temp\" & int.ToString()
        End Sub

        Public Sub RemoveTempFolder()
            Local_Filesystem.DeleteDirectory(FolderPath, FileIO.DeleteDirectoryOption.DeleteAllContents)

            FolderPath = Nothing
        End Sub

        Public Function GetFolderPath() As String
            Return FolderPath
        End Function

        Public Function WhatUserOwnsTempObject() As String
            Return user.GetUsername()
        End Function
    End Class
End Namespace