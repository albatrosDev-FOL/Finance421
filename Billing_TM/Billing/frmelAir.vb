Imports System.IO

Public Class frmelAir

    Private mstrFileText As String

    Public Property Filetext As String
        Get
            Return mstrFileText
        End Get
        Set(value As String)
            mstrFileText = value
        End Set
    End Property
    Private mstrFileName As String

    Public Property FileName As String
        Get
            Return mstrFileName
        End Get
        Set(value As String)
            mstrFileName = value
        End Set
    End Property


    Private Sub frmelAir_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        FileName = mstrFileName

        Dim texto As String = "<body style='padding:2%'><h1 >Nombre del Archivo AIR: <u style='color:silver'>" & FileName & "</u></h1></br><p>"

        Dim TextLines() As String = mstrFileText.Split(System.Environment.NewLine)

        Dim i As Integer
        Dim stringA As String
        For i = 0 To TextLines.Length - 1
            If TextLines(i).TrimStart.StartsWith(" RM") Or TextLines(i).TrimStart.StartsWith("RM") Then
                texto += "<span style='color:red ;font-weight:bolder' title='Remark del Air'>" & TextLines(i).TrimStart & "</span></br>"
            Else
                texto += "<span style='color:black'>" & TextLines(i).TrimStart & "</span></br>"
            End If


        Next


        'Using r As StreamReader = New StreamReader(mstrFileText)
        '    Dim line As String
        '    line = r.ReadLine

        '    Do While (Not line Is Nothing)
        '        If line.StartsWith("RM") Then
        '            texto += "<span style='color:red ;font-weight:bolder' title='Remark del Air'>" & line & "</span></br>"
        '        Else
        '            texto += "<span style='color:black'>" & line & "</span></br>"
        '        End If
        '        line = r.ReadLine
        '    Loop
        'End Using

        texto += "</p></body>"
        wbAir.DocumentText = texto
    End Sub









End Class