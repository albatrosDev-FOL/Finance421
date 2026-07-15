Imports System.IO
Imports System.Windows.Forms
Namespace Integra_Base
    Public Class Integra_Version


        Public Function Version() As String
            '  FileVersionInfo.GetVersionInfo(System.Windows.Forms.Application.ExecutablePath)
            Dim myFileVersionInfo As FileVersionInfo = FileVersionInfo.GetVersionInfo(System.Windows.Forms.Application.ExecutablePath)
            Return myFileVersionInfo.FileVersion

        End Function
    End Class
End Namespace
