Imports DB_Component_V2
Imports System

'Author:          Ing. Elkin Rodriguez M
'Creation Date:   10/02/2004
'Purpose:         ThirdParty Table
'Modified By:     Sandra Rincón.
'Update Date:     07/09/2004

Public Class clsThirdParties

#Region "Variables"
    Private mintID As Integer
    Private mintTravelAgencyBranchID As Integer
    Private mdsTravelAgencyBranches As DataSet
    Private mstrFirstName As String
    Private mstrLastName As String

    Private mintDocumentTypeID As Integer
    Private mstrDocumentNumber As String

    Private mstrCityIataCode As String

    Private mstrPhoneNumber As String
    Private mstrFaxNumber As String
    Private mstrAddress As String
    Private mstrMobilePhoneNumber As String
    Private mstrEmail As String
    Private mstrPOBox As String
    Private mstrNaturaleza As String
    Private mintTaxPayerTypeID As Integer
    Private mstrCodeDANE As String

    Private mstrMessageError As String
    Private mstrUdlFileName As String
    Private objParameters As Collection
    Private mintCountryID As Integer
    Private mstrEmailAlternative As String
    Private mstrDigitVerification As Integer = -1
    Private mstrElectronicBill As Integer

#End Region

#Region "Properties"


    Public Property ID() As Integer
        Get
            Return mintID
        End Get
        Set(ByVal Value As Integer)
            mintID = Value
        End Set
    End Property 'Consecutivo del tercero

    Public Property TravelAgencyBranchID() As Integer
        Get
            Return mintTravelAgencyBranchID
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyBranchID = Value
        End Set
    End Property

    Public Property TravelAgencyBranches() As DataSet
        Get
            Return mdsTravelAgencyBranches
        End Get
        Set(ByVal Value As DataSet)
            mdsTravelAgencyBranches = Value
        End Set
    End Property 'Sucursal a la que pertenece

    Public Property FirstName() As String
        Get
            Return mstrFirstName
        End Get
        Set(ByVal Value As String)
            mstrFirstName = Value
        End Set
    End Property 'Nombre del Tercero

    Public Property Naturaleza() As String
        Get
            Return mstrNaturaleza
        End Get
        Set(ByVal Value As String)
            mstrNaturaleza = Value
        End Set
    End Property 'Nombre del Tercero

    Public Property LastName() As String
        Get
            Return mstrLastName
        End Get
        Set(ByVal Value As String)
            mstrLastName = Value
        End Set
    End Property 'Apellido del Tercero

    Public Property DocumentTypeID() As Integer
        Get
            Return mintDocumentTypeID
        End Get
        Set(ByVal Value As Integer)
            mintDocumentTypeID = Value
        End Set
    End Property 'Tipo de Docukmento

    Public Property DocumentNumber() As String
        Get
            Return mstrDocumentNumber
        End Get
        Set(ByVal Value As String)
            mstrDocumentNumber = Value
        End Set
    End Property 'Numero de Documento

    Public Property CityIataCode() As String
        Get
            Return mstrCityIataCode
        End Get
        Set(ByVal Value As String)
            mstrCityIataCode = Value
        End Set
    End Property 'Ciudad 

    Public Property PhoneNumber() As String
        Get
            Return mstrPhoneNumber
        End Get
        Set(ByVal Value As String)
            mstrPhoneNumber = Value
        End Set
    End Property 'Teléfono

    Public Property FaxNumber() As String
        Get
            Return mstrFaxNumber
        End Get
        Set(ByVal Value As String)
            mstrFaxNumber = Value
        End Set
    End Property 'Fax

    Public Property Address() As String
        Get
            Return mstrAddress

        End Get
        Set(ByVal Value As String)
            mstrAddress = Value
        End Set
    End Property 'Dirección

    Public Property MobilePhoneNumber() As String
        Get
            Return mstrMobilePhoneNumber
        End Get
        Set(ByVal Value As String)
            mstrMobilePhoneNumber = Value
        End Set
    End Property 'Teléfono Celular

    Public Property Email() As String
        Get
            Return mstrEmail
        End Get
        Set(ByVal Value As String)
            mstrEmail = Value
        End Set
    End Property 'Dirección de correo electronico

    Public Property POBox() As String
        Get
            Return mstrPOBox
        End Get
        Set(ByVal Value As String)
            mstrPOBox = Value
        End Set
    End Property 'POBox

    Public Property TaxPayerTypeID() As Integer
        Get
            Return mintTaxPayerTypeID
        End Get
        Set(ByVal Value As Integer)
            mintTaxPayerTypeID = Value
        End Set
    End Property 'Tipo de contribuyente

    Public Property CodeDANE() As String
        Get
            Return mstrCodeDANE
        End Get
        Set(ByVal Value As String)
            mstrCodeDANE = Value
        End Set
    End Property 'Código del DANE 

    Public Property UdlFileName() As String
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value As String)
            mstrUdlFileName = Value
        End Set
    End Property 'Archivo donde se encuentra la ruta de la base de datos

    Public Property MessageError() As String
        Get
            Return mstrMessageError
        End Get
        Set(ByVal Value As String)
            mstrMessageError = Value
        End Set
    End Property 'Message de error

    Public Property CountryID() As Integer
        Get
            Return mintCountryID
        End Get
        Set(ByVal Value As Integer)
            mintCountryID = Value
        End Set
    End Property 'CountryID

    Public Property MstrEmailAlternative1 As String
        Get
            Return mstrEmailAlternative
        End Get
        Set(value As String)
            mstrEmailAlternative = value
        End Set
    End Property

    Public Property MstrDigitVerification1 As Integer
        Get
            Return mstrDigitVerification
        End Get
        Set(value As Integer)
            mstrDigitVerification = value
        End Set
    End Property

    Public Property MstrElectronicBill1 As Integer
        Get
            Return mstrElectronicBill
        End Get
        Set(value As Integer)
            mstrElectronicBill = value
        End Set
    End Property

#End Region

#Region "Methodos"
    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strDocumentNumber", DbType.String, mstrDocumentNumber, ParameterDirection.Input)
        AddParameter("@strFirstName", DbType.String, mstrFirstName, ParameterDirection.Input)
        AddParameter("@strLastName", DbType.String, mstrLastName, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.String, mintTravelAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListThirdParties"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Lista los terceros

    Public Function ListSearch() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strDocumentNumber", DbType.String, mstrDocumentNumber, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.String, mintTravelAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListSearchThirdParties"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Lista los terceros


    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadThirdParties"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Me.ID = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("ID")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("ID"))
            Me.TravelAgencyBranchID = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("TravelAgencyBranchID")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("TravelAgencyBranchID"))
            Me.FirstName = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("FirstName")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("FirstName"))
            Me.LastName = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("LastName")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("LastName"))
            Me.DocumentTypeID = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("DocumentTypeID")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("DocumentTypeID"))
            Me.DocumentNumber = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("DocumentNumber")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("DocumentNumber"))
            Me.CityIataCode = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("CityIataCode")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("CityIataCode"))
            Me.PhoneNumber = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("PhoneNumber")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("PhoneNumber"))
            Me.FaxNumber = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("FaxNumber")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("FaxNumber"))
            Me.Address = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("Address")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("Address"))
            Me.MobilePhoneNumber = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("MobilePhoneNumber")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("MobilePhoneNumber"))
            Me.Email = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("Email")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("Email"))
            Me.POBox = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("POBox")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("POBox"))
            Me.TaxPayerTypeID = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("TaxPayerTypeID")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("TaxPayerTypeID"))
            Me.DocumentTypeID = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("DocumentTypeID")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("DocumentTypeID"))
            Me.Naturaleza = IIf(IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("Naturaleza")), String.Empty, objDatabase.Dataset.Tables(0).Rows(0).Item("Naturaleza"))
            If IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("CodeDANE")) = True Then
                Me.CodeDANE = ""
            Else
                Me.CodeDANE = objDatabase.Dataset.Tables(0).Rows(0).Item("CodeDANE")
            End If


            Return True
        Else
            Return False

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Carga la información de un tercero especifico





    Public Function LoadByDocumentNumber() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intDocumentTypeID", DbType.Int32, mintDocumentTypeID, ParameterDirection.Input)
        AddParameter("@strDocumentNumber", DbType.String, mstrDocumentNumber, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadThirdPartiesByDocumentNumber"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            If objDatabase.Dataset.Tables(0).Rows.Count > 0 Then
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("ID")) Then Me.ID = objDatabase.Dataset.Tables(0).Rows(0).Item("ID")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("FirstName")) Then Me.FirstName = objDatabase.Dataset.Tables(0).Rows(0).Item("FirstName")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("LastName")) Then Me.LastName = objDatabase.Dataset.Tables(0).Rows(0).Item("LastName")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("DocumentTypeID")) Then Me.DocumentTypeID = objDatabase.Dataset.Tables(0).Rows(0).Item("DocumentTypeID")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("DocumentNumber")) Then Me.DocumentNumber = objDatabase.Dataset.Tables(0).Rows(0).Item("DocumentNumber")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("CountryID")) Then Me.CountryID = objDatabase.Dataset.Tables(0).Rows(0).Item("CountryID")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("CityIataCode")) Then Me.CityIataCode = objDatabase.Dataset.Tables(0).Rows(0).Item("CityIataCode")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("PhoneNumber")) Then Me.PhoneNumber = objDatabase.Dataset.Tables(0).Rows(0).Item("PhoneNumber")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("FaxNumber")) Then Me.FaxNumber = objDatabase.Dataset.Tables(0).Rows(0).Item("FaxNumber")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("Address")) Then Me.Address = objDatabase.Dataset.Tables(0).Rows(0).Item("Address")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("MobilePhoneNumber")) Then Me.MobilePhoneNumber = objDatabase.Dataset.Tables(0).Rows(0).Item("MobilePhoneNumber")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("Email")) Then Me.Email = objDatabase.Dataset.Tables(0).Rows(0).Item("Email")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("POBox")) Then Me.POBox = objDatabase.Dataset.Tables(0).Rows(0).Item("POBox")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("TaxPayerTypeID")) Then Me.TaxPayerTypeID = objDatabase.Dataset.Tables(0).Rows(0).Item("TaxPayerTypeID")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("CodeDANE")) Then Me.CodeDANE = objDatabase.Dataset.Tables(0).Rows(0).Item("CodeDANE")

                Return True
            End If

            Return False
        Else
            Return False

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Carga la información de un tercero especifico
    Public Function LoadCompanyValues() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsRes As New DataSet
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, 1, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "LoadCompanyValues"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        dsRes = objDatabase.Dataset
        If objDatabase.ExecuteSP(objParameters) Then
            dsRes = objDatabase.Dataset
        End If


        objDatabase = Nothing
        Return dsRes
    End Function

    Public Function Save(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@strFirstName", DbType.String, mstrFirstName, ParameterDirection.Input)
        AddParameter("@strLastName", DbType.String, mstrLastName, ParameterDirection.Input)
        AddParameter("@intDocumentTypeID", DbType.Int32, mintDocumentTypeID, ParameterDirection.Input)
        AddParameter("@strDocumentNumber", DbType.String, mstrDocumentNumber, ParameterDirection.Input)
        AddParameter("@strCityIataCode", DbType.String, mstrCityIataCode, ParameterDirection.Input)
        AddParameter("@strPhoneNumber", DbType.String, mstrPhoneNumber, ParameterDirection.Input)
        AddParameter("@strFaxNumber", DbType.String, mstrFaxNumber, ParameterDirection.Input)
        AddParameter("@strAddress", DbType.String, mstrAddress, ParameterDirection.Input)
        AddParameter("@strMobilePhoneNumber", DbType.String, mstrMobilePhoneNumber, ParameterDirection.Input)
        AddParameter("@strEmail", DbType.String, mstrEmail, ParameterDirection.Input)
        AddParameter("@strPOBox", DbType.String, mstrPOBox, ParameterDirection.Input)
        AddParameter("@intTaxPayerTypeID", DbType.String, mintTaxPayerTypeID, ParameterDirection.Input)
        AddParameter("@strCodeDANE", DbType.String, mstrCodeDANE, ParameterDirection.Input)
        AddParameter("@intTransaction", DbType.Int32, 0, ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveThirdParties"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else
            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)

            If objParameter.Value = 1 Then
                objAuditoria.DocumentValue = mstrDocumentNumber
                objAuditoria.TypeCode = 163
                objAuditoria.User = strUsuario

            Else
                objAuditoria.DocumentValue = mstrDocumentNumber
                objAuditoria.TypeCode = 165
                objAuditoria.User = strUsuario
            End If

            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()
            Return True

            objAuditoria = Nothing
        End If

        objDatabase = Nothing
    End Function 'Grava la información del tercero

    ''sp_GetListSubClientsClient(@ThirdPartyID int ) as


    Public Function ListSubClientsClient() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@ThirdPartyID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_GetListSubClientsClient"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Lista los terceros




    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function

    Public Function UpdateIdentficationNumber(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@strDocumentNumber", DbType.String, mstrDocumentNumber, ParameterDirection.Input)
        If mstrDigitVerification! = Nothing And mstrDigitVerification! >= 0 Then
            AddParameter("@intVerificationDigit", DbType.String, mstrDigitVerification, ParameterDirection.Input)
        Else
            AddParameter("@intVerificationDigit", DbType.String, vbNull, ParameterDirection.Input)

        End If
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateThirdPartyIdentification"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else
            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)

            objAuditoria.DocumentValue = mstrDocumentNumber
            objAuditoria.TypeCode = 169
            objAuditoria.User = strUsuario

            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()
            Return True

            objAuditoria = Nothing
        End If

        objDatabase = Nothing
    End Function 'Actualiza la Identificación del Tercero

    Public Function UnifyThirdParties(ByVal strUsuario As String, ByVal intQueda As Integer, ByVal intSale As Integer, ByVal itemSale As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intQueda", DbType.Int32, intQueda, ParameterDirection.Input)
        AddParameter("@IntSale", DbType.Int32, intSale, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateThirdPartyType"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else
            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)

            objAuditoria.DocumentValue = itemSale
            objAuditoria.TypeCode = 182
            objAuditoria.User = strUsuario

            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()
            Return True

            objAuditoria = Nothing
        End If

        objDatabase = Nothing
    End Function 'Actualiza la Identificación del Tercero

    Public Function LoadByDocumentTypes(ByVal strDocumentNumber As String) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strDocumentNumber", DbType.String, strDocumentNumber, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadDocumentTypes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Carga la información de un tercero especifico
#End Region
End Class
