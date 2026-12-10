Namespace TryOS_Filesystem
    Public Class Filesystem_TryOS
        Private USERNEED As UserManager

        Public Sub New(Optional user As UserManager = Nothing)
            If user IsNot Nothing Then
                USERNEED = user
            End If

        End Sub

        Private Function GetUser() As UserManager
            If USERNEED Is Nothing Then
                Return Form1.User
            Else
                Return USERNEED
            End If
        End Function

        Public Function GetWindowsPath(path As String) As String
            path = path.Replace("root:", GetProgramPathString())
            path = path.Replace("user:", GetUser().GetUserFolderPath())
            Return path
        End Function

        Public Function GetProgramPathString() As String
            Return My.Application.Info.DirectoryPath
        End Function

        Public Function GetProgramPathDirectoryInfo() As IO.DirectoryInfo
            Return New IO.DirectoryInfo(My.Application.Info.DirectoryPath)
        End Function

        ' This copied from My.Computer.FileSystem

        Public Function CombinePath(baseDirectory As String, relativePath As String) As String
            baseDirectory = baseDirectory.Replace("root:", GetProgramPathString())
            baseDirectory = baseDirectory.Replace("user:", GetUser().GetUserFolderPath())
            Return My.Computer.FileSystem.CombinePath(baseDirectory, relativePath)
        End Function

#Region "CopyDirectory"
        Public Sub CopyDirectory(sourceDirectoryName As String, destinationDirectoryName As String)
            sourceDirectoryName = sourceDirectoryName.Replace("root:", GetProgramPathString())
            sourceDirectoryName = sourceDirectoryName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.CopyDirectory(sourceDirectoryName, destinationDirectoryName)
        End Sub

        Public Sub CopyDirectory(sourceDirectoryName As String, destinationDirectoryName As String, overwrite As Boolean)
            sourceDirectoryName = sourceDirectoryName.Replace("root:", GetProgramPathString())
            sourceDirectoryName = sourceDirectoryName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.CopyDirectory(sourceDirectoryName, destinationDirectoryName, overwrite)
        End Sub

        Public Sub CopyDirectory(sourceDirectoryName As String, destinationDirectoryName As String, showUI As FileIO.UIOption)
            sourceDirectoryName = sourceDirectoryName.Replace("root:", GetProgramPathString())
            sourceDirectoryName = sourceDirectoryName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.CopyDirectory(sourceDirectoryName, destinationDirectoryName, showUI)
        End Sub

        Public Sub CopyDirectory(sourceDirectoryName As String, destinationDirectoryName As String, showUI As FileIO.UIOption, onUserCancel As FileIO.UICancelOption)
            sourceDirectoryName = sourceDirectoryName.Replace("root:", GetProgramPathString())
            sourceDirectoryName = sourceDirectoryName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.CopyDirectory(sourceDirectoryName, destinationDirectoryName, showUI, onUserCancel)
        End Sub
#End Region

#Region "CopyFile"
        Public Sub CopyFile(sourceFileName As String, destinationFileName As String)
            sourceFileName = sourceFileName.Replace("root:", GetProgramPathString())
            sourceFileName = sourceFileName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.CopyFile(sourceFileName, destinationFileName)
        End Sub

        Public Sub CopyFile(sourceFileName As String, destinationFileName As String, overwrite As Boolean)
            sourceFileName = sourceFileName.Replace("root:", GetProgramPathString())
            sourceFileName = sourceFileName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.CopyFile(sourceFileName, destinationFileName, overwrite)
        End Sub

        Public Sub CopyFile(sourceFileName As String, destinationFileName As String, showUI As FileIO.UIOption)
            sourceFileName = sourceFileName.Replace("root:", GetProgramPathString())
            sourceFileName = sourceFileName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.CopyFile(sourceFileName, destinationFileName, showUI)
        End Sub

        Public Sub CopyFile(sourceFileName As String, destinationFileName As String, showUI As FileIO.UIOption, onUserCancel As FileIO.UICancelOption)
            sourceFileName = sourceFileName.Replace("root:", GetProgramPathString())
            sourceFileName = sourceFileName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.CopyFile(sourceFileName, destinationFileName, showUI, onUserCancel)
        End Sub

#End Region

        Public Sub CreateDirectory(directory As String)
            directory = directory.Replace("root:", GetProgramPathString())
            directory = directory.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.CreateDirectory(directory)
        End Sub

#Region "DeleteDirectory"
        Public Sub DeleteDirectory(directory As String, onDirectoryNotEmpty As FileIO.DeleteDirectoryOption)
            directory = directory.Replace("root:", GetProgramPathString())
            directory = directory.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.DeleteDirectory(directory, onDirectoryNotEmpty)
        End Sub

        Public Sub DeleteDirectory(directory As String, showUI As FileIO.UIOption, recycle As FileIO.RecycleOption)
            directory = directory.Replace("root:", GetProgramPathString())
            directory = directory.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.DeleteDirectory(directory, showUI, recycle)
        End Sub

        Public Sub DeleteDirectory(directory As String, showUI As FileIO.UIOption, recycle As FileIO.RecycleOption, onUserCancel As FileIO.UICancelOption)
            directory = directory.Replace("root:", GetProgramPathString())
            directory = directory.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.DeleteDirectory(directory, showUI, recycle, onUserCancel)
        End Sub

#End Region

#Region "DeleteFile"

        Public Sub DeleteFile(file As String)
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.DeleteFile(file)
        End Sub

        Public Sub DeleteFile(file As String, showUI As FileIO.UIOption, recycle As FileIO.RecycleOption)
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.DeleteFile(file, showUI, recycle)
        End Sub

        Public Sub DeleteFile(file As String, showUI As FileIO.UIOption, recycle As FileIO.RecycleOption, onUserCancel As FileIO.UICancelOption)
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.DeleteFile(file, showUI, recycle, onUserCancel)
        End Sub

#End Region

        Public Function DirectoryExists(directory As String) As Boolean
            directory = directory.Replace("root:", GetProgramPathString())
            directory = directory.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.DirectoryExists(directory)
        End Function

        Public Function FileExists(file As String) As Boolean
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.FileExists(file)
        End Function

        Public Function FindInFiles(directory As String, containsText As String, ignoreCase As Boolean, searchType As FileIO.SearchOption) As ObjectModel.ReadOnlyCollection(Of String)
            directory = directory.Replace("root:", GetProgramPathString())
            directory = directory.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.FindInFiles(directory, containsText, ignoreCase, searchType)
        End Function

        Public Function FindInFiles(directory As String, containsText As String, ignoreCase As Boolean, searchType As FileIO.SearchOption, ParamArray fileWildcards As String()) As ObjectModel.ReadOnlyCollection(Of String)
            directory = directory.Replace("root:", GetProgramPathString())
            directory = directory.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.FindInFiles(directory, containsText, ignoreCase, searchType, fileWildcards)
        End Function

        Public Function GetDirectories(directory As String) As ObjectModel.ReadOnlyCollection(Of String)
            directory = directory.Replace("root:", GetProgramPathString())
            directory = directory.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.GetDirectories(directory)
        End Function

        Public Function GetDirectories(directory As String, searchType As FileIO.SearchOption, ParamArray fileWildcards As String()) As ObjectModel.ReadOnlyCollection(Of String)
            directory = directory.Replace("root:", GetProgramPathString())
            directory = directory.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.GetDirectories(directory, searchType, fileWildcards)
        End Function

        Public Function GetDirectoryInfo(directory As String) As IO.DirectoryInfo
            directory = directory.Replace("root:", GetProgramPathString())
            directory = directory.Replace("user:", GetUser().GetUserFolderPath())

            Return New IO.DirectoryInfo(directory)
        End Function

        Public Function GetDriveInfo(drive As String) As IO.DriveInfo
            Return New IO.DriveInfo(drive)
        End Function

        Public Function GetFileInfo(file As String) As IO.FileInfo
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            Return New IO.FileInfo(file)
        End Function

        Public Function GetFiles(directory As String) As ObjectModel.ReadOnlyCollection(Of String)
            directory = directory.Replace("root:", GetProgramPathString())
            directory = directory.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.GetFiles(directory)
        End Function

        Public Function GetFiles(directory As String, searchType As FileIO.SearchOption, ParamArray fileWildcards As String()) As ObjectModel.ReadOnlyCollection(Of String)
            directory = directory.Replace("root:", GetProgramPathString())
            directory = directory.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.GetFiles(directory, searchType, fileWildcards)
        End Function

        Public Function GetName(path As String)
            path = path.Replace("root:", GetProgramPathString())
            path = path.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.GetName(path)
        End Function

        Public Function GetParentPath(path As String)
            path = path.Replace("root:", GetProgramPathString())
            path = path.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.GetParentPath(path)
        End Function

        Public Function GetTempFileName(path As String)
            path = path.Replace("root:", GetProgramPathString())
            path = path.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.GetTempFileName(path)
        End Function

#Region "MoveDirectory"
        Public Sub MoveDirectory(sourceDirectoryName As String, destinationDirectoryName As String)
            sourceDirectoryName = sourceDirectoryName.Replace("root:", GetProgramPathString())
            sourceDirectoryName = sourceDirectoryName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.MoveDirectory(sourceDirectoryName, destinationDirectoryName)
        End Sub

        Public Sub MoveDirectory(sourceDirectoryName As String, destinationDirectoryName As String, showUI As FileIO.UIOption)
            sourceDirectoryName = sourceDirectoryName.Replace("root:", GetProgramPathString())
            sourceDirectoryName = sourceDirectoryName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.MoveDirectory(sourceDirectoryName, destinationDirectoryName, showUI)
        End Sub

        Public Sub MoveDirectory(sourceDirectoryName As String, destinationDirectoryName As String, overwrite As Boolean)
            sourceDirectoryName = sourceDirectoryName.Replace("root:", GetProgramPathString())
            sourceDirectoryName = sourceDirectoryName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.MoveDirectory(sourceDirectoryName, destinationDirectoryName, overwrite)
        End Sub

        Public Sub MoveDirectory(sourceDirectoryName As String, destinationDirectoryName As String, showUI As FileIO.UIOption, onUserCancel As FileIO.UICancelOption)
            sourceDirectoryName = sourceDirectoryName.Replace("root:", GetProgramPathString())
            sourceDirectoryName = sourceDirectoryName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.MoveDirectory(sourceDirectoryName, destinationDirectoryName, showUI, onUserCancel)
        End Sub
#End Region

#Region "MoveFile"
        Public Sub MoveFile(sourceFileName As String, destinationFileName As String)
            sourceFileName = sourceFileName.Replace("root:", GetProgramPathString())
            sourceFileName = sourceFileName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.MoveFile(sourceFileName, destinationFileName)
        End Sub

        Public Sub MoveFile(sourceFileName As String, destinationFileName As String, showUI As FileIO.UIOption)
            sourceFileName = sourceFileName.Replace("root:", GetProgramPathString())
            sourceFileName = sourceFileName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.MoveFile(sourceFileName, destinationFileName, showUI)
        End Sub

        Public Sub MoveFile(sourceFileName As String, destinationFileName As String, overwrite As Boolean)
            sourceFileName = sourceFileName.Replace("root:", GetProgramPathString())
            sourceFileName = sourceFileName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.MoveFile(sourceFileName, destinationFileName, overwrite)
        End Sub

        Public Sub MoveFile(sourceFileName As String, destinationFileName As String, showUI As FileIO.UIOption, onUserCancel As FileIO.UICancelOption)
            sourceFileName = sourceFileName.Replace("root:", GetProgramPathString())
            sourceFileName = sourceFileName.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.MoveFile(sourceFileName, destinationFileName, showUI, onUserCancel)
        End Sub
#End Region

#Region "OpenTextFieldParser"
        Public Function OpenTextFieldParser(file As String, ParamArray delimiters As String()) As FileIO.TextFieldParser
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.OpenTextFieldParser(file, delimiters)
        End Function

        Public Function OpenTextFieldParser(file As String) As FileIO.TextFieldParser
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.OpenTextFieldParser(file)
        End Function

        Public Function OpenTextFieldParser(file As String, ParamArray fieldWidths As Integer()) As FileIO.TextFieldParser
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.OpenTextFieldParser(file, fieldWidths)
        End Function

#End Region

#Region "OpenTextFileReader"
        Public Function OpenTextFileReader(file As String) As IO.StreamReader
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.OpenTextFileReader(file)
        End Function

        Public Function OpenTextFileReader(file As String, encoding As Text.Encoding) As IO.StreamReader
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            Return OpenTextFileReader(file, encoding)
        End Function
#End Region

#Region "OpenTextFileWriter"
        Public Function OpenTextFileWriter(file As String, append As Boolean) As IO.StreamWriter
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.OpenTextFileWriter(file, append)
        End Function

        Public Function OpenTextFileWriter(file As String, append As Boolean, encoding As Text.Encoding) As IO.StreamWriter
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.OpenTextFileWriter(file, append, encoding)
        End Function
#End Region


        Public Function ReadAllBytes(file As String) As Byte()
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.ReadAllBytes(file)
        End Function

        Public Function ReadAllText(file As String) As String
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            Return My.Computer.FileSystem.ReadAllText(file)
        End Function

        Public Sub RenameDirectory(directory As String, newName As String)
            directory = directory.Replace("root:", GetProgramPathString())
            directory = directory.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.RenameDirectory(directory, newName)
        End Sub

        Public Sub RenameFile(file As String, newName As String)
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.RenameFile(file, newName)
        End Sub

        Public Sub WriteAllBytes(file As String, data As Byte(), append As Boolean)
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.WriteAllBytes(file, data, append)
        End Sub

        Public Sub WriteAllText(file As String, text As String, append As Boolean)
            file = file.Replace("root:", GetProgramPathString())
            file = file.Replace("user:", GetUser().GetUserFolderPath())

            My.Computer.FileSystem.WriteAllText(file, text, append)
        End Sub
    End Class
End Namespace