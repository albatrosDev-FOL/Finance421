Public Class SendErrors

    Private _Codigo As Integer
    Private _Detalle As String
    Private _Afecta As Boolean
    Private _ContingenciaDIAN As Boolean
    Private _ContingenciaPropia As Boolean
    Private _SinRespuestaDIAN As Boolean
    Private _Texto As String
    Private _ID As Integer

    Public Property Codigo As Integer
        Get
            Return _Codigo
        End Get
        Set(value As Integer)
            _Codigo = value
        End Set
    End Property

    Public Property Detalle As String
        Get
            Return _Detalle
        End Get
        Set(value As String)
            _Detalle = value
        End Set
    End Property

    Public Property Afecta As Boolean
        Get
            Return _Afecta
        End Get
        Set(value As Boolean)
            _Afecta = value
        End Set
    End Property

    Public Property ContingenciaDIAN As Boolean
        Get
            Return _ContingenciaDIAN
        End Get
        Set(value As Boolean)
            _ContingenciaDIAN = value
        End Set
    End Property

    Public Property ContingenciaPropia As Boolean
        Get
            Return _ContingenciaPropia
        End Get
        Set(value As Boolean)
            _ContingenciaPropia = value
        End Set
    End Property

    Public Property SinRespuestaDIAN As Boolean
        Get
            Return _SinRespuestaDIAN
        End Get
        Set(value As Boolean)
            _SinRespuestaDIAN = value
        End Set
    End Property

    Public Property Texto As String
        Get
            Return _Texto
        End Get
        Set(value As String)
            _Texto = value
        End Set
    End Property

    Public Property ID As Integer
        Get
            Return _ID
        End Get
        Set(value As Integer)
            _ID = value
        End Set
    End Property
End Class
