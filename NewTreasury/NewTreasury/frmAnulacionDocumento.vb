Public Class frmAnulacionDocumento
    Dim strAnulacionDocumento As String

    Public Property AnulacionDocumento As String
        Get
            Return strAnulacionDocumento
        End Get
        Set(value As String)
            strAnulacionDocumento = value
            Me.lblNotaGenerada.Text = strAnulacionDocumento
        End Set
    End Property

    Private Sub frmNotaGenerada_Load(sender As Object, e As EventArgs) Handles Me.Load
        Timer1.Interval = 5000 'ms
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Me.Close()
    End Sub
End Class