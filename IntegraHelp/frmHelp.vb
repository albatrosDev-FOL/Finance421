Imports System.Windows.Forms

Public Class frmHelp

    Private Sub AxWindowsMediaPlayer1_Enter(sender As System.Object, e As System.EventArgs) Handles AxWindowsMediaPlayer1.Enter

    End Sub

    Public Sub VideoStart(ByVal Opcion As String)
        Select Case Opcion
            Case "FacturaTktInternacional"
                AxWindowsMediaPlayer1.URL = String.Format("{0}\Videos\FacturaTktInternacional.mp4", Application.StartupPath)
                AxWindowsMediaPlayer1.Ctlcontrols.play()
            Case "FacturaTktNacional"
                AxWindowsMediaPlayer1.URL = String.Format("{0}\Videos\FacturaTktNacional.mp4", Application.StartupPath)
                AxWindowsMediaPlayer1.Ctlcontrols.play()
            Case "FacturaNacRevisado"
                AxWindowsMediaPlayer1.URL = String.Format("{0}\Videos\FacturaNacRevisado.mp4", Application.StartupPath)
                AxWindowsMediaPlayer1.Ctlcontrols.play()
            Case "FacturaPorcionTerrestre"
                AxWindowsMediaPlayer1.URL = String.Format("{0}\Videos\FacturaPorcionTerrestre.mp4", Application.StartupPath)
                AxWindowsMediaPlayer1.Ctlcontrols.play()
            Case "CreacionProveedores"
                AxWindowsMediaPlayer1.URL = String.Format("{0}\Videos\CreacionProveedores.mp4", Application.StartupPath)
                AxWindowsMediaPlayer1.Ctlcontrols.play()
            Case "CrearClientes"
                AxWindowsMediaPlayer1.URL = String.Format("{0}\Videos\CrearClientes.mp4", Application.StartupPath)
                AxWindowsMediaPlayer1.Ctlcontrols.play()
            Case "Egresos"
                AxWindowsMediaPlayer1.URL = String.Format("{0}\Videos\Egresos.mp4", Application.StartupPath)
                AxWindowsMediaPlayer1.Ctlcontrols.play()
            Case Else
                AxWindowsMediaPlayer1.URL = String.Format("{0}\Videos\Invoice.wmv", Application.StartupPath)
                AxWindowsMediaPlayer1.Ctlcontrols.play()
        End Select
    End Sub

    Private Sub frmHelp_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class