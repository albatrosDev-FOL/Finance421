Imports System.Windows.Forms

Public Class frmGuide

    Private Sub frmGuide_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

    End Sub
    Public Sub VideoStart()
        AxWindowsMediaPlayer1.URL = String.Format("{0}\Videos\PasoaPaso.mp4", Application.StartupPath)
        AxWindowsMediaPlayer1.Ctlcontrols.play()
    End Sub

    Private Sub AxWindowsMediaPlayer1_Enter(sender As System.Object, e As System.EventArgs) Handles AxWindowsMediaPlayer1.Enter

    End Sub
End Class