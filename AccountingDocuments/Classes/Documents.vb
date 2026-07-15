'Autor:             Ing. Daniel Torres De Janón
'Fecha Creacion:    04/02/2004
'Proposito:         Objeto de manejo de la tabla de Conceptos
'Modificado por:    
'Fecha Modificado:  

Imports DB_Component_V2

Public Class clsDocuments

#Region "Variables"
    Private mintID As Integer
    Private mstrDocumentNumber As String
    Private mstrDocumentType As String
    Private mstrAgencyBranch As String

    Private mintAccountDocumentID As Integer
    Private mstrAccountDocumentName As String
    Private mdsSettlements As DataSet
    Private mstrSign As String
    Private mblnToEliminate As Boolean

    Private mstrMessageError As String
    Private mstrUdlFileName As String
    Private objParameters As Collection
    Private objParametersRegistriesDetails As Collection
#End Region

#Region "Properties"
    Public Property ID() As Integer
        Get
            Return mintID
        End Get
        Set(ByVal Value As Integer)
            mintID = Value
        End Set
    End Property



    Public Property DocumentNumber() As String
        Get
            Return mstrDocumentNumber
        End Get
        Set(ByVal Value As String)
            mstrDocumentNumber = Value
        End Set
    End Property

    Public Property AccountDocumentType() As String
        Get
            Return mstrDocumentType
        End Get
        Set(ByVal Value As String)
            mstrDocumentType = Value
        End Set
    End Property
    Public Property AgencyBranchID() As String
        Get
            Return mstrAgencyBranch
        End Get
        Set(ByVal Value As String)
            mstrAgencyBranch = Value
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


#End Region

#Region "Methodos"

    Public Function List() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@DocumentID", DbType.Int32, mstrDocumentType, ParameterDirection.Input)
        AddParameter("@AgencyBranch", DbType.Int32, mstrAgencyBranch, ParameterDirection.Input)
        AddParameter("@DocumentNumber", DbType.Int32, mstrDocumentNumber, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LoadDocuments"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function



    Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)

        objParametersRegistriesDetails.Add(oParam)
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
