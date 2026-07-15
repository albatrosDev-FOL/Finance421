
Imports System.Windows.Forms
Imports DB_Component_V2
Public Class clsLog
    Private mstrUser As String
    Private mstrTransDate As Date
    Private mstrDocumentValue As String
    Private mstrTransCode As Integer
    Private mstrTypeCode As Integer
    Private mstrUdlFile As String
    Private mstrUdlFileAut As String
    Private oParams As New Collection
    Private mstrAppname As String
    Private intTypeList As Integer
    Private dtInitialDate As String
    Private dtFinalDate As String
    Private txtGeneral As String
    Private strUsername As String
    Private intTravelAgyBranchId As Integer
    Private intTypeTran As Integer
    Private strdocumento As String
    Public Event Desechar(ByVal TagID As Integer)
    Private mintTagid As Integer
    Private mstrTitulo As String
    Public Property Document() As String
        Get
            Return txtGeneral
        End Get
        Set(ByVal Value As String)
            txtGeneral = Value
        End Set
    End Property

    Public Property TypeList() As Integer
        Get
            Return intTypeList
        End Get
        Set(ByVal Value As Integer)
            intTypeList = Value
        End Set
    End Property

    Public Property TagID() As Integer
        Get
            Return mintTagid
        End Get
        Set(ByVal Value As Integer)
            mintTagid = Value
        End Set
    End Property

    Public Property Title() As String
        Get
            Return mstrTitulo
        End Get
        Set(ByVal Value As String)
            mstrTitulo = Value
        End Set
    End Property

    Public Property InitialDate() As Date
        Get
            Return dtInitialDate
        End Get
        Set(ByVal Value As Date)
            dtInitialDate = Value
        End Set
    End Property

    Public Property FinalDate() As Date
        Get
            Return dtFinalDate
        End Get
        Set(ByVal Value As Date)
            dtFinalDate = Value
        End Set
    End Property

    Public Property UserName() As String
        Get
            Return strUsername
        End Get
        Set(ByVal Value As String)
            strUsername = Value
        End Set
    End Property

    Public Property TravelAgyBranchId() As Integer
        Get
            Return intTravelAgyBranchId
        End Get
        Set(ByVal Value As Integer)
            intTravelAgyBranchId = Value
        End Set
    End Property

    Public Property UdlFileName() As String
        Get
            Return mstrUdlFile
        End Get
        Set(ByVal Value As String)
            mstrUdlFile = Value
        End Set
    End Property

    Public Property User() As String
        Get
            Return mstrUser
        End Get
        Set(ByVal Value As String)
            mstrUser = Value
        End Set
    End Property

    Public Property TransDate() As Date
        Get
            Return mstrTransDate
        End Get
        Set(ByVal Value As Date)
            mstrTransDate = Value
        End Set
    End Property

    Public Property DocumentValue() As String
        Get
            Return mstrDocumentValue
        End Get
        Set(ByVal Value As String)
            mstrDocumentValue = Value
        End Set
    End Property

    Public Property TransCode() As String
        Get
            Return mstrTransCode
        End Get
        Set(ByVal Value As String)
            mstrTransCode = Value
        End Set
    End Property

    Public Property TypeCode() As String
        Get
            Return mstrTypeCode
        End Get
        Set(ByVal Value As String)
            mstrTypeCode = Value
        End Set
    End Property



    Public Property TypeTran() As Integer
        Get
            Return intTypeTran
        End Get
        Set(ByVal Value As Integer)
            intTypeTran = Value
        End Set
    End Property

    Public Property Documento() As String
        Get
            Return strdocumento
        End Get
        Set(ByVal Value As String)
            strdocumento = Value
        End Set
    End Property

    Public Property UdlFileAut() As String
        Get
            Return mstrUdlFileAut
        End Get
        Set(ByVal Value As String)
            mstrUdlFileAut = Value
        End Set
    End Property

    Public Function Save() As Boolean

        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFile
        oParams = New Collection
        AddParameter("@mstrUser", DbType.String, mstrUser)
        AddParameter("@mstrDocumentValue", DbType.String, mstrDocumentValue)
        AddParameter("@mstrTransTypeCode", DbType.Int64, mstrTypeCode)
        oDatabase.SPName = "SP_AddTransaction"
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        Return oDatabase.ExecuteSP(oParams)
    End Function

    Public Function ListLog() As DataSet
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFile
        oParams = New Collection
        AddParameter("@InitialDate", DbType.DateTime, Me.InitialDate)
        AddParameter("@FinalDate", DbType.DateTime, Me.FinalDate)
        AddParameter("@UserName", DbType.String, Me.UserName)
        AddParameter("@TypeList", DbType.Int64, Me.TypeList)
        AddParameter("@Transaction", DbType.Int64, Me.TypeTran)
        AddParameter("@Documento", DbType.String, Me.Documento)
        oDatabase.SPName = "SP_ListLog"
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If oDatabase.ExecuteSP(oParams) Then
            Return oDatabase.Dataset
        Else
            Return Nothing
        End If
    End Function
    Public Function ListLogSupplierEB(ByVal Origin As Integer, ByVal FechaDesde As DateTime, ByVal FechaHasta As DateTime) As DataSet
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFile
        oParams = New Collection
        AddParameter("@OriginID", DbType.Int32, Origin)
        AddParameter("@InitialDate", DbType.DateTime, FechaDesde)
        AddParameter("@FinalDate", DbType.DateTime, FechaHasta)
        oDatabase.SPName = "FE_ListLogSupplierWS"
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If oDatabase.ExecuteSP(oParams) Then
            Return oDatabase.Dataset
        Else
            Return Nothing
        End If
    End Function

    Public Function ListOriginsEB() As DataSet
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFile
        oParams = New Collection

        oDatabase.SPName = "FE_LoadOrigins"
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If oDatabase.ExecuteSP(oParams) Then
            Return oDatabase.Dataset
        Else
            Return Nothing
        End If
    End Function
    Public Function ListLogSupplierEB() As DataSet
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFile
        oParams = New Collection

        oDatabase.SPName = "FE_ListLogSupplierWS"
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If oDatabase.ExecuteSP(oParams) Then
            Return oDatabase.Dataset
        Else
            Return Nothing
        End If
    End Function
    Public Function ListResponsesWS(ByVal intComprobante As Integer, ByVal intEstadoid As Integer, ByVal fechaini As DateTime, ByVal fechafin As DateTime) As DataSet
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFile
        oParams = New Collection
        AddParameter("@intComprobante", DbType.Int32, intComprobante)
        AddParameter("@intEstadoid", DbType.Int32, intEstadoid)
        AddParameter("@fechaini", DbType.DateTime, fechaini)
        AddParameter("@fechafin", DbType.DateTime, fechafin)

        oDatabase.SPName = "FE_LoadRecepitsFromResponse"
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If oDatabase.ExecuteSP(oParams) Then
            Return oDatabase.Dataset
        Else
            Return Nothing
        End If
    End Function
    Public Function ListReceiptsType() As DataSet
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFile
        oParams = New Collection

        oDatabase.SPName = "FE_LoadReciptsType"
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If oDatabase.ExecuteSP(oParams) Then
            Return oDatabase.Dataset
        Else
            Return Nothing
        End If
    End Function
    Public Function ListStatesType() As DataSet
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFile
        oParams = New Collection

        oDatabase.SPName = "FE_LoadStatesType"
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If oDatabase.ExecuteSP(oParams) Then
            Return oDatabase.Dataset
        Else
            Return Nothing
        End If
    End Function

    Public Function ListUsers() As DataSet
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileAut
        oParams = New Collection

        oDatabase.SPName = "SP_LIS_USERS"
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If oDatabase.ExecuteSP(oParams) Then
            Return oDatabase.Dataset
        Else
            Return Nothing
        End If
    End Function



    Public Function LoadSupplierTypeFE() As DataSet
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileAut
        oParams = New Collection

        oDatabase.SPName = "FE_GetSupplierElectronicBilling"
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If oDatabase.ExecuteSP(oParams) Then
            Return oDatabase.Dataset
        Else
            Return Nothing
        End If
    End Function

    Public Function SaveLogEB(ByVal originid As Integer, ByVal request As String, ByVal response As String, ByVal datereq As DateTime, ByVal dateres As DateTime, ByVal state As Boolean, ByVal Identifiation As String) As Boolean

        Try
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection
            AddParameter("@originid", DbType.Int16, originid)
            AddParameter("@request", DbType.Xml, request)
            AddParameter("@response", DbType.Xml, response)
            AddParameter("@daterequest", DbType.DateTime, datereq)
            AddParameter("@state", DbType.Byte, Convert.ToByte(state))
            AddParameter("@dateresponse", DbType.DateTime, dateres)
            AddParameter("@Identification", DbType.String, Identifiation)

            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            odb.SPName = "FE_SaveLogWS"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If odb.ExecuteSP(oParams) Then
                Return True
            Else
                '    Return False
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Function

#Region "CJaramillo se incluye la firma en el log"
    ''' <summary>
    ''' En el log de guardado de la respuesta del WS, se guarda la firma XML del resultado.
    ''' </summary>
    ''' <param name="originid"></param>
    ''' <param name="request"></param>
    ''' <param name="response"></param>
    ''' <param name="datereq"></param>
    ''' <param name="dateres"></param>
    ''' <param name="state"></param>
    ''' <param name="Identifiation"></param>
    ''' <param name="ResponseValid"></param>
    ''' <param name="ValorXML"></param>
    ''' <param name="ValorFirmaXML"></param>
    ''' <returns></returns>
    Public Function SaveLogEB(ByVal originid As Integer, ByVal request As String, ByVal response As String, ByVal datereq As DateTime, ByVal dateres As DateTime, ByVal state As Boolean, ByVal Identifiation As String, ByVal ResponseValid As Boolean, ByVal ValorXML As String, ByVal ValorFirmaXML As String) As Boolean

        Try
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection
            AddParameter("@originid", DbType.Int16, originid)
            AddParameter("@request", DbType.Xml, request)
            AddParameter("@response", DbType.Xml, response)
            AddParameter("@daterequest", DbType.DateTime, datereq)
            AddParameter("@state", DbType.Byte, Convert.ToByte(state))
            AddParameter("@dateresponse", DbType.DateTime, dateres)
            AddParameter("@Identification", DbType.String, Identifiation)
            AddParameter("@ResponseValid", DbType.Boolean, ResponseValid)
            AddParameter("@ValorXML", DbType.String, ValorXML)
            AddParameter("@ValorFirmaXML", DbType.String, ValorFirmaXML)

            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            odb.SPName = "FE_SaveLogWS"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If odb.ExecuteSP(oParams) Then
                Return True
            Else
                '    Return False
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Function
    ''' <summary>
    ''' Se anade el request y response Json
    ''' </summary>
    ''' <param name="originid"></param>
    ''' <param name="request"></param>
    ''' <param name="response"></param>
    ''' <param name="datereq"></param>
    ''' <param name="dateres"></param>
    ''' <param name="state"></param>
    ''' <param name="Identifiation"></param>
    ''' <param name="ResponseValid"></param>
    ''' <param name="ValorXML"></param>
    ''' <param name="ValorFirmaXML"></param>
    ''' <returns></returns>
    Public Function SaveLogEB(ByVal originid As Integer, ByVal request As String, ByVal response As String, ByVal datereq As DateTime, ByVal dateres As DateTime, ByVal state As Boolean, ByVal Identifiation As String, ByVal ResponseValid As Boolean, ByVal ValorXML As String, ByVal ValorFirmaXML As String, ByVal RequestJson As String, ByVal responseJson As String) As Boolean

        Try
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection
            AddParameter("@originid", DbType.Int16, originid)
            AddParameter("@request", DbType.Xml, request)
            AddParameter("@response", DbType.Xml, response)
            AddParameter("@daterequest", DbType.DateTime, datereq)
            AddParameter("@state", DbType.Byte, Convert.ToByte(state))
            AddParameter("@dateresponse", DbType.DateTime, dateres)
            AddParameter("@Identification", DbType.String, Identifiation)
            AddParameter("@ResponseValid", DbType.Boolean, ResponseValid)
            AddParameter("@ValorXML", DbType.String, ValorXML)
            AddParameter("@ValorFirmaXML", DbType.String, ValorFirmaXML)
            AddParameter("@RequestJson", DbType.String, RequestJson)
            AddParameter("@ResponseJson", DbType.String, responseJson)

            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            odb.SPName = "FE_SaveLogWS"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If odb.ExecuteSP(oParams) Then
                Return True
            Else
                '    Return False
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Function
#End Region
    Public Function getUrl(oiriginid As Integer, http As Boolean) As String
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        Dim url As String = ""
        Try


            oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & UdlFileName
            oParams = New Collection
            AddParameter("@originid", DbType.Int16, oiriginid)
            AddParameter("@http", DbType.Byte, Convert.ToByte(http))
            oDatabase.SPName = "FE_LoadUrlSupplier"
            oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            If oDatabase.ExecuteSP(oParams) AndAlso oDatabase.Dataset.Tables.Count > 0 AndAlso oDatabase.Dataset.Tables(0).Rows.Count > 0 Then
                url = oDatabase.Dataset.Tables(0).Rows(0)("urlEndpoint").ToString()
            Else
                Throw New Exception("No existen datos en la configuración de endpoint")
            End If
        Catch ex As Exception
            Throw New Exception("Error Consultando Endpoint: " + ex.Message)
        Finally
            oDatabase = Nothing
        End Try
        Return url
    End Function

    Private Function AddParameter(ByVal strName As String, ByVal Type As DbType, ByVal Value As String)
        Dim oParam As New SqlClient.SqlParameter
        oParam.ParameterName = strName
        oParam.DbType = Type
        oParam.Value = Value
        oParams.Add(oParam)
    End Function
    Public Property appName() As String
        Get
            Return mstrAppname
        End Get
        Set(ByVal Value As String)
            mstrAppname = Value

        End Set
    End Property

    Private objParent As Object
    Public Property MdiParent() As Object
        Get
            Return objParent
        End Get
        Set(ByVal Value As Object)
            objParent = Value
        End Set
    End Property

    Public Function Show() As IntegraMenuUserC.ucIntegraBase
        Dim frm As New frmLog
        frm.Application = appName
        frm.UdlFile = mstrUdlFile
        frm.Tittle = mstrTitulo
        frm.UdlfileAut = mstrUdlFileAut
        frm.TravelAgyBranchId = intTravelAgyBranchId
        AddHandler frm.Desechar, AddressOf Desecha
        'frm.Show()
        Return frm
    End Function

    Public Sub Desecha()
        RaiseEvent Desechar(Me.TagID)

    End Sub

End Class
