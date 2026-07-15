Public Class frmNotaGenerada
    Dim strNotaGenerada As String

    Public Property NotaGenerada As String
        Get
            Return strNotaGenerada
        End Get
        Set(value As String)
            strNotaGenerada = value
            Me.lblNotaGenerada.Text = strNotaGenerada
        End Set
    End Property

    Private Sub frmNotaGenerada_Load(sender As Object, e As EventArgs) Handles Me.Load
        Timer1.Interval =5000 'ms
    Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Me.Close
    End Sub
End Class