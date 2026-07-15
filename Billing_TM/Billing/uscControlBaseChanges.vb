Namespace Billing_IO
    Public Class uscControlBaseChanges
        Private mstrTitulo As String
        Public Property Titulo As String
            Get
                Return mstrTitulo
            End Get
            Set(value As String)
                mstrTitulo = value
                Me.lblTituloControl.Text = mstrTitulo
            End Set
        End Property

    End Class
End Namespace

