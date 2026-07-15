Namespace Billing_IO
    Public Class clsIssues
        Public strDescription As String
        Public intID As Integer
        Public strChange As String
        Public blnCambiar As Boolean

        Public Property Descripcion As String
            Get
                Return strDescription
            End Get
            Set(value As String)
                strDescription = value
            End Set
        End Property
        Public Property ID As Integer
            Get
                Return intID
            End Get
            Set(value As Integer)
                intID = value
            End Set
        End Property
        Public Property PermiteCambiar As String
            Get
                Return strChange
            End Get
            Set(value As String)
                strChange = value
            End Set
        End Property
        Public Property PermiteAsignar As Boolean
            Get
                Return blnCambiar
            End Get
            Set(value As Boolean)
                blnCambiar = value
            End Set
        End Property
    End Class
End Namespace

