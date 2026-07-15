Imports DB_Component_V2

Public Class clFEError

#Region "Variables"

    Private intID As Integer
    Private strCodigo As String
    Private strDetalle As String
    Private booAfecta As Boolean
    Private booContingenciaDIAN As Boolean
    Private booContingenciaPropia As Boolean
    Private booSinRespuestaDIAN As Boolean
    Private strTexto As String
    Private dsFEError As DataSet
    Private objParameters As Collection
    Private mstrMessageError As String
    Private mstrUdlFileName As String
    Private strUsuario As String

#End Region

#Region "Propiedades"
    Public Property Usuario() As String
        Get
            Return strUsuario
        End Get
        Set(ByVal Value As String)
            strUsuario = Value
        End Set
    End Property

    Public Property UdlFileName() As String
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value As String)
            mstrUdlFileName = Value
        End Set
    End Property

    Public Property FEError() As DataSet
        Get
            Return dsFEError
        End Get
        Set(ByVal Value As DataSet)
            dsFEError = Value
        End Set
    End Property

    Public Property ID() As Integer
        Get
            Return intID
        End Get
        Set(ByVal Value As Integer)
            intID = Value
        End Set
    End Property

    Public Property Codigo() As String
        Get
            Return strCodigo
        End Get
        Set(ByVal Value As String)
            strCodigo = Value
        End Set
    End Property

    Public Property Detalle() As String
        Get
            Return strDetalle
        End Get
        Set(ByVal Value As String)
            strDetalle = Value
        End Set
    End Property

    Public Property Texto() As String
        Get
            Return strTexto
        End Get
        Set(ByVal Value As String)
            strTexto = Value
        End Set
    End Property

    Public Property Afecta() As Boolean
        Get
            Return booAfecta
        End Get
        Set(ByVal Value As Boolean)
            booAfecta = Value
        End Set
    End Property

    Public Property ContingenciaDIAN() As Boolean
        Get
            Return booContingenciaDIAN
        End Get
        Set(ByVal Value As Boolean)
            booContingenciaDIAN = Value
        End Set
    End Property

    Public Property ContingenciaPropia() As Boolean
        Get
            Return booContingenciaPropia
        End Get
        Set(ByVal Value As Boolean)
            booContingenciaPropia = Value
        End Set
    End Property

    Public Property SinRespuestaDIAN() As Boolean
        Get
            Return booSinRespuestaDIAN
        End Get
        Set(ByVal Value As Boolean)
            booSinRespuestaDIAN = Value
        End Set
    End Property

#End Region

#Region "Methods"



    Public Function ListDocRee(ByVal filFecha As Boolean, ByVal desde As DateTime, ByVal hasta As DateTime,
                               ByVal filCategoria As Boolean, ByVal Categoria As Integer, ByVal filDoc As Boolean,
                               ByVal Documento As Integer, ByVal filNDoc As Boolean, ByVal Ndoc As String) As DataSet


        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@filFecha", DbType.Boolean, filFecha, ParameterDirection.Input)
        AddParameter("@desde", DbType.DateTime, desde, ParameterDirection.Input)
        AddParameter("@hasta", DbType.DateTime, hasta, ParameterDirection.Input)
        AddParameter("@filCategoria", DbType.Boolean, filCategoria, ParameterDirection.Input)
        AddParameter("@Categoria", DbType.Int32, Categoria, ParameterDirection.Input)
        AddParameter("@filDoc", DbType.Boolean, filDoc, ParameterDirection.Input)
        AddParameter("@Documento", DbType.Int32, Documento, ParameterDirection.Input)
        AddParameter("@filNDoc", DbType.Boolean, filNDoc, ParameterDirection.Input)
        AddParameter("@Ndoc", DbType.String, Ndoc, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListFEDocRee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing



    End Function


    Public Function ListDoc() As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        'AddParameter("@intCustomerID", DbType.Int32, CustomerID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListFEDoc"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing

    End Function



    Public Function ListFEError() As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        'AddParameter("@intCustomerID", DbType.Int32, CustomerID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListFEError"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing

    End Function


    Public Function Delete() As Boolean

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim booResul As Boolean = False

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_DeleteFEError"

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@ID", DbType.Int32, Me.ID, ParameterDirection.Input)
        AddParameter("@strUser", DbType.String, Usuario, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            booResul = True
        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing
        Return booResul

    End Function

    Public Function Save() As Boolean

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim booResul As Boolean = False

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveFEError"

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@ID", DbType.Int32, Me.ID, ParameterDirection.InputOutput)
        AddParameter("@Codigo", DbType.String, Me.Codigo, ParameterDirection.Input)
        AddParameter("@Detalle", DbType.String, Me.Detalle, ParameterDirection.Input)     ' si va lleno agrupamos el valor 
        AddParameter("@Afecta", DbType.Boolean, Me.Afecta, ParameterDirection.Input)
        AddParameter("@ContingenciaDIAN", DbType.Boolean, Me.ContingenciaDIAN, ParameterDirection.Input)
        AddParameter("@ContingenciaPropia", DbType.Boolean, Me.ContingenciaPropia, ParameterDirection.Input)
        AddParameter("@SinRespuestaDIAN", DbType.Boolean, Me.SinRespuestaDIAN, ParameterDirection.Input)
        AddParameter("@Texto", DbType.String, Me.Texto, ParameterDirection.Input)
        AddParameter("@strUser", DbType.String, Usuario, ParameterDirection.Input)


        If objDatabase.ExecuteSP(objParameters) Then
            ID = objParameters.Item(1).value()
            booResul = True
        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing
        Return booResul

    End Function




    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)

    End Function

#End Region


End Class
