Imports System.Windows.Forms
Imports iTextSharp.text.pdf
Namespace Billing_IO.Billing_IO
    Public Class uscmanual
        Public Event Desechar(ByVal TagID As Integer)

        Public Sub New()

            ' This call is required by the designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.



        End Sub
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 'Buscar  
                Case 5 'Nuevo
                Case 6 'Editar
                Case 7 'Grabar
                Case 8 'Deshacer
                Case 9 'Delete
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
        Private Sub uscmanual_Load(sender As Object, e As System.EventArgs) Handles Me.Load
            Try
                If System.IO.File.Exists(Application.StartupPath & "\PDF\DEV-UGU-Amadeus_Integra_DocumentadorAutomatico_V.1.0.pdf") Then
                    pdfViewer1.Open(Application.StartupPath & "\PDF\DEV-UGU-Amadeus_Integra_DocumentadorAutomatico_V.1.0.pdf")
                End If
            Catch ex As Exception

            End Try
        End Sub
    End Class

End Namespace
