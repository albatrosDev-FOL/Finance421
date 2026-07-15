Imports System.IO
Imports System.Text

Public Class Creartxt
    Private arrTexto As ArrayList
    Private strtexto As String
    Public Property Texto As String
        Get
            Return strtexto
        End Get
        Set(value As String)
            strtexto = value
            arrTexto.Add(strtexto)
        End Set
    End Property
    Public Sub New()
        arrTexto = New ArrayList
    End Sub
    Public Sub CrearTextos()
        Dim FILE_NAME As String = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) & "\AITM_Post_setup.txt"
        Dim i As Integer

        Dim objWriter As New System.IO.StreamWriter(FILE_NAME, True)

        For i = 0 To arrTexto.Count - 1
            objWriter.WriteLine(i.ToString & ". " & arrTexto(i).ToString)
            objWriter.WriteLine("=============================================================================================================")
        Next

        objWriter.Close()

    End Sub

End Class
