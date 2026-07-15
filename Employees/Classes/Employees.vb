Imports DB_Component_V2

'Author:          Ing. Daniel Torres 
'Creation Date:   26/02/2004
'Purpose:         Clases que guarda toda la información del cliente
'Modified By:    
'Update Date:  

Public Class clsEmployees
#Region "Variables"
  Private mintID As Integer 'Consecutivo de cliente
  Private mdsTravelAgencyBranches As DataSet 'Sucursales asociadas al Proveedor 
  Private mintThirdPartyID As Integer 'Identificación del tercero
  Private mobjThirdParty As ThirdParties.clsThirdParties
  Private mintFirstCommisionDays As Integer 'Primer día para la comisión
  Private mintSecondCommisionDays As Integer 'Segundo día para la comisión
  Private mdecReduceCommisionPercentage As Decimal 'Porcentaje de redución de la comisión
    Private mintEmployeeTypeID As Integer ' Tipo de Empleado, Vendedor, tiqueteador, Administrativo
    Private mblnIsActive As Boolean ' Define si el empleado esta activo o no

  Private mstrMessageError As String 'Message de error
  Private mstrUdlFileName As String 'Archivo donde se encuentra la ruta de la base de datos
  Private objParameters As Collection
    Private objParametersRegistriesDetails As Collection
    Private strPin As String

    Private mstrNaturaleza As String
    Private mintActividad As Integer
    Private mstrActividad As String

    Private mstrAmadeus As String
    Private mstrSabre As String

#End Region

#Region "Properties"

    Public Property Sabre() As String
        Get
            Return mstrSabre
        End Get
        Set(ByVal Value As String)
            mstrSabre = Value
        End Set
    End Property


    Public Property Amadeus() As String
        Get
            Return mstrAmadeus
        End Get
        Set(ByVal Value As String)
            mstrAmadeus = Value
        End Set
    End Property


    Public Property Naturaleza() As String
        Get
            Return mstrNaturaleza
        End Get
        Set(ByVal Value As String)
            mstrNaturaleza = Value
        End Set
    End Property


    Public Property Actividad() As Integer
        Get
            Return mintActividad
        End Get
        Set(ByVal Value As Integer)
            mintActividad = Value
        End Set
    End Property

    Public Property sActividad() As String
        Get
            Return mstrActividad
        End Get
        Set(ByVal Value As String)
            mstrActividad = Value
        End Set
    End Property

    Public Property ID() As Integer
        Get
            Return mintID
        End Get
        Set(ByVal Value As Integer)
            mintID = Value
        End Set
    End Property

    Public Property ThirdPartyID() As Integer
        Get
            Return mintThirdPartyID
        End Get
        Set(ByVal Value As Integer)
            mintThirdPartyID = Value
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

    Public Property FirstCommisionDays() As Integer
        Get
            Return mintFirstCommisionDays
        End Get
        Set(ByVal Value As Integer)
            mintFirstCommisionDays = Value
        End Set
    End Property

    Public Property SecondCommisionDays() As Integer
        Get
            Return mintSecondCommisionDays
        End Get
        Set(ByVal Value As Integer)
            mintSecondCommisionDays = Value
        End Set
    End Property

    Public Property ReduceCommisionPercentage() As Decimal
        Get
            Return mdecReduceCommisionPercentage
        End Get
        Set(ByVal Value As Decimal)
            mdecReduceCommisionPercentage = Value
        End Set
    End Property

    Public Property ThirdParty() As ThirdParties.clsThirdParties
        Get
            Return mobjThirdParty
        End Get
        Set(ByVal Value As ThirdParties.clsThirdParties)
            mobjThirdParty = Value
        End Set
    End Property

    Public Property EmployeeTypeID() As Integer
        Get
            Return mintEmployeeTypeID
        End Get
        Set(ByVal Value As Integer)
            mintEmployeeTypeID = Value
        End Set
    End Property
    Public Property Pin() As String
        Get
            Return strPin
        End Get
        Set(ByVal Value As String)
            strPin = Value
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

    Public Property MessageError() As String
        Get
            Return mstrMessageError
        End Get
        Set(ByVal Value As String)
            mstrMessageError = Value
        End Set
    End Property

    Public Property IsActive() As Boolean
        Get
            Return mblnIsActive
        End Get
        Set(ByVal Value As Boolean)
            mblnIsActive = Value
        End Set
    End Property

#End Region

#Region "Methods"
  Public Function List() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intEmployeeTypeID", DbType.Int32, mintEmployeeTypeID, ParameterDirection.Input)
    AddParameter("@intTravelAgencyBranchID", DbType.Int32, mobjThirdParty.TravelAgencyBranchID, ParameterDirection.Input)
    AddParameter("@strDocumentNumber", DbType.String, mobjThirdParty.DocumentNumber, ParameterDirection.Input)
    AddParameter("@strFirstName", DbType.String, mobjThirdParty.FirstName, ParameterDirection.Input)
    AddParameter("@strLastName", DbType.String, mobjThirdParty.LastName, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListEmployees"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If

    objDatabase = Nothing
    End Function 'Lista los clientes


    Public Function ListAll() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intEmployeeTypeID", DbType.Int32, mintEmployeeTypeID, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mobjThirdParty.TravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@strDocumentNumber", DbType.String, mobjThirdParty.DocumentNumber, ParameterDirection.Input)
        AddParameter("@strFirstName", DbType.String, mobjThirdParty.FirstName, ParameterDirection.Input)
        AddParameter("@strLastName", DbType.String, mobjThirdParty.LastName, ParameterDirection.Input)
        AddParameter("@ShowActiveEmployees", DbType.Boolean, True, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListEmployees"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function ListOne() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intEmployeeTypeID", DbType.Int32, mintEmployeeTypeID, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mobjThirdParty.TravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@strDocumentNumber", DbType.String, mobjThirdParty.DocumentNumber, ParameterDirection.Input)
        AddParameter("@strFirstName", DbType.String, mobjThirdParty.FirstName, ParameterDirection.Input)
        AddParameter("@strLastName", DbType.String, mobjThirdParty.LastName, ParameterDirection.Input)
        AddParameter("@strPin", DbType.String, mobjThirdParty.Email, ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListEmployeesOne"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Lista los clientes

    Public Function ListEmployees() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@TRAVELAGENCYBRANCHID", DbType.Int64, mobjThirdParty.TravelAgencyBranchID.ToString(), ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LIST_SALES_AGENT_EMPLOYEES"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Lista los clientes
    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsEmployee As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadEmployee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) = True Then
            dsEmployee = objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsEmployee) Then
            If dsEmployee.Tables(0).Rows.Count > 0 Then
                objRow = dsEmployee.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.ThirdPartyID = objRow.Item("ThirdPartyID")
                Me.FirstCommisionDays = objRow.Item("FirstCommisionDays")
                Me.SecondCommisionDays = objRow.Item("SecondCommisionDays")
                Me.ReduceCommisionPercentage = objRow.Item("ReduceCommisionPercentage")
                If Not IsDBNull(objRow.Item("FirstName")) Then Me.ThirdParty.FirstName = objRow.Item("FirstName")
                If Not IsDBNull(objRow.Item("LastName")) Then Me.ThirdParty.LastName = objRow.Item("LastName")
                If Not IsDBNull(objRow.Item("Address")) Then Me.ThirdParty.Address = objRow.Item("Address")
                Me.ThirdParty.CityIataCode = objRow.Item("CityIataCode")
                Me.ThirdParty.CountryID = objRow.Item("CountryID")
                Me.ThirdParty.DocumentNumber = objRow.Item("DocumentNumber")
                Me.ThirdParty.DocumentTypeID = objRow.Item("DocumentTypeID")
                Me.ThirdParty.MstrDigitVerification1 = Integer.Parse(objRow.Item("VerificationDigit").ToString())
                If Not IsDBNull(objRow.Item("Email")) Then Me.ThirdParty.Email = objRow.Item("Email")
                If Not IsDBNull(objRow.Item("FaxNumber")) Then Me.ThirdParty.FaxNumber = objRow.Item("FaxNumber")
                If Not IsDBNull(objRow.Item("MobilePhoneNumber")) Then Me.ThirdParty.MobilePhoneNumber = objRow.Item("MobilePhoneNumber")
                If Not IsDBNull(objRow.Item("PhoneNumber")) Then Me.ThirdParty.PhoneNumber = objRow.Item("PhoneNumber")
                If Not IsDBNull(objRow.Item("POBox")) Then Me.ThirdParty.POBox = objRow.Item("POBox")
                Me.ThirdParty.TaxPayerTypeID = objRow.Item("TaxPayerTypeID")
                If Not IsDBNull(objRow.Item("CodeDANE")) Then Me.ThirdParty.CodeDANE = objRow.Item("CodeDANE")
                Me.EmployeeTypeID = objRow.Item("EmployeeTypeID")
                Me.ThirdParty.ID = objRow.Item("ThirdPartyID")
                Me.IsActive = Convert.ToBoolean(objRow.Item("isActive"))

                Me.Amadeus = objRow.Item("firmaAmadeus")
                Me.Sabre = objRow.Item("firmaSabre")

                Me.Actividad = objRow.Item("ActividadEconomica")
                Me.sActividad = objRow.Item("CodigoEc")
                Me.Naturaleza = objRow.Item("Naturaleza")

                Me.TravelAgencyBranches = New DataSet
                Me.TravelAgencyBranches = dsEmployee
                Me.TravelAgencyBranches.Tables.RemoveAt(0)
                Return True
            Else
                Throw New System.Exception("No esta creado el empleado")
                Return False
            End If
        Else
            Throw New System.Exception("No esta creado el empleado")
            Return False
        End If

        objDatabase = Nothing
    End Function 'Carga la información de un empleado

    Public Function LoadOne() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsEmployee As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadEmployeeOne"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) = True Then
            dsEmployee = objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsEmployee) Then
            If dsEmployee.Tables(0).Rows.Count > 0 Then
                objRow = dsEmployee.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.ThirdPartyID = objRow.Item("ThirdPartyID")
                Me.FirstCommisionDays = objRow.Item("FirstCommisionDays")
                Me.SecondCommisionDays = objRow.Item("SecondCommisionDays")
                Me.ReduceCommisionPercentage = objRow.Item("ReduceCommisionPercentage")
                If Not IsDBNull(objRow.Item("FirstName")) Then Me.ThirdParty.FirstName = objRow.Item("FirstName")
                If Not IsDBNull(objRow.Item("LastName")) Then Me.ThirdParty.LastName = objRow.Item("LastName")
                If Not IsDBNull(objRow.Item("Address")) Then Me.ThirdParty.Address = objRow.Item("Address")
                Me.ThirdParty.CityIataCode = objRow.Item("CityIataCode")
                Me.ThirdParty.DocumentNumber = objRow.Item("DocumentNumber")
                Me.ThirdParty.DocumentTypeID = objRow.Item("DocumentTypeID")
                If Not IsDBNull(objRow.Item("Email")) Then Me.ThirdParty.Email = objRow.Item("Email")
                If Not IsDBNull(objRow.Item("FaxNumber")) Then Me.ThirdParty.FaxNumber = objRow.Item("FaxNumber")
                If Not IsDBNull(objRow.Item("MobilePhoneNumber")) Then Me.ThirdParty.MobilePhoneNumber = objRow.Item("MobilePhoneNumber")
                If Not IsDBNull(objRow.Item("PhoneNumber")) Then Me.ThirdParty.PhoneNumber = objRow.Item("PhoneNumber")
                If Not IsDBNull(objRow.Item("POBox")) Then Me.ThirdParty.POBox = objRow.Item("POBox")
                Me.ThirdParty.TaxPayerTypeID = objRow.Item("TaxPayerTypeID")
                If Not IsDBNull(objRow.Item("CodeDANE")) Then Me.ThirdParty.CodeDANE = objRow.Item("CodeDANE")
                Me.EmployeeTypeID = objRow.Item("EmployeeTypeID")
                Me.ThirdParty.ID = objRow.Item("ThirdPartyID")
                If Not IsDBNull(objRow.Item("PinNumberOne")) Then Me.Pin = objRow.Item("PinNumberOne")
                Me.TravelAgencyBranches = New DataSet
                Me.TravelAgencyBranches = dsEmployee
                Me.TravelAgencyBranches.Tables.RemoveAt(0)
                Return True
            Else
                Throw New System.Exception("No esta creado el empleado")
                Return False
            End If
        Else
            Throw New System.Exception("No esta creado el empleado")
            Return False
        End If

        objDatabase = Nothing
    End Function 'Carga la información de un empleado

    Public Function Save(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter
        Dim ColParametersRegistryDetails As Collection
        Dim intMaxID As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try

                objParameters = New Collection

                AddParameter_PTX("@intID", System.Data.SqlDbType.Int, mintID, ParameterDirection.Input, 4)
                AddParameter_PTX("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
                AddParameter_PTX("@intFirstCommisionDays", System.Data.SqlDbType.Int, mintFirstCommisionDays, ParameterDirection.Input, 4)
                AddParameter_PTX("@intSecondCommisionDays", System.Data.SqlDbType.Int, mintSecondCommisionDays, ParameterDirection.Input, 4)
                AddParameter_PTX("@decReduceCommisionPercentage", System.Data.SqlDbType.Decimal, mdecReduceCommisionPercentage, ParameterDirection.Input, 18)
                AddParameter_PTX("@strFirsName", System.Data.SqlDbType.VarChar, mobjThirdParty.FirstName, ParameterDirection.Input, 200)
                AddParameter_PTX("@strLastName", System.Data.SqlDbType.VarChar, mobjThirdParty.LastName, ParameterDirection.Input, 200)
                AddParameter_PTX("@intDocumentTypeID", System.Data.SqlDbType.Int, mobjThirdParty.DocumentTypeID, ParameterDirection.Input, 4)
                AddParameter_PTX("@strDocumentNumber", System.Data.SqlDbType.VarChar, mobjThirdParty.DocumentNumber, ParameterDirection.Input, 50)
                AddParameter_PTX("@intCountryID", System.Data.SqlDbType.Int, mobjThirdParty.CountryID, ParameterDirection.Input, 10)
                AddParameter_PTX("@strCityIataCode", System.Data.SqlDbType.VarChar, mobjThirdParty.CityIataCode, ParameterDirection.Input, 5)
                AddParameter_PTX("@strPhoneNumber", System.Data.SqlDbType.VarChar, mobjThirdParty.PhoneNumber, ParameterDirection.Input, 50)
                AddParameter_PTX("@strFaxNumber", System.Data.SqlDbType.VarChar, mobjThirdParty.FaxNumber, ParameterDirection.Input, 50)
                AddParameter_PTX("@strAddress", System.Data.SqlDbType.VarChar, mobjThirdParty.Address, ParameterDirection.Input, 100)
                AddParameter_PTX("@strMobilePhoneNumber", System.Data.SqlDbType.VarChar, mobjThirdParty.MobilePhoneNumber, ParameterDirection.Input, 50)
                AddParameter_PTX("@strEmail", System.Data.SqlDbType.VarChar, mobjThirdParty.Email, ParameterDirection.Input, 50)
                AddParameter_PTX("@strPOBox", System.Data.SqlDbType.VarChar, mobjThirdParty.POBox, ParameterDirection.Input, 50)
                AddParameter_PTX("@verificationDig", System.Data.SqlDbType.Int, mobjThirdParty.MstrDigitVerification1, ParameterDirection.Input, 4)
                AddParameter_PTX("@intActividad", System.Data.SqlDbType.Int, mintActividad, ParameterDirection.Input, 4)
                AddParameter_PTX("@strNaturaleza", System.Data.SqlDbType.VarChar, mstrNaturaleza, ParameterDirection.Input, 100)

                AddParameter_PTX("@Amadeus", System.Data.SqlDbType.VarChar, IIf(IsNothing(Me.Amadeus), "", Me.Amadeus), ParameterDirection.Input, 10)
                AddParameter_PTX("@Sabre", System.Data.SqlDbType.VarChar, IIf(IsNothing(Me.Sabre), "", Me.Sabre), ParameterDirection.Input, 10)

                AddParameter_PTX("@intTaxPayerTypeID", System.Data.SqlDbType.Int, mobjThirdParty.TaxPayerTypeID, ParameterDirection.Input, 4)
                AddParameter_PTX("@strCodeDANE", System.Data.SqlDbType.VarChar, mobjThirdParty.CodeDANE, ParameterDirection.Input, 50)
                AddParameter_PTX("@intTravelAgencyBranchID", System.Data.SqlDbType.Int, mobjThirdParty.TravelAgencyBranchID, ParameterDirection.Input, 4)
                AddParameter_PTX("@intEmployeeTypeID", System.Data.SqlDbType.Int, mintEmployeeTypeID, ParameterDirection.Input, 4)
                AddParameter_PTX("@bitIsActive", System.Data.SqlDbType.Bit, mblnIsActive, ParameterDirection.Input, 1)
                AddParameter_PTX("@intMaxID", System.Data.SqlDbType.Int, 0, ParameterDirection.InputOutput, 4)
                AddParameter_PTX("@intTransaction", System.Data.SqlDbType.Int, "0", ParameterDirection.InputOutput, 4)

                objDatabase.InsertParameters = objParameters
                objDatabase.SPName = "sp_SaveEmployee"
                objDatabase.ExecuteSP_Tx(objParameters, False)

                objAuditoria = New LogAuditoria.clsLog

                objParameter = objParameters.Item(objParameters.Count - 1)
                intMaxID = objParameter.Value

                objParameter = objParameters.Item(objParameters.Count)
                If objParameter.Value = 1 Then
                    objAuditoria.DocumentValue = Me.ThirdParty.DocumentNumber
                    objAuditoria.TypeCode = 88
                    objAuditoria.User = strUsuario
                Else
                    objAuditoria.DocumentValue = Me.ThirdParty.DocumentNumber
                    objAuditoria.TypeCode = 87
                    objAuditoria.User = strUsuario
                End If

                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.Save()
                objAuditoria = Nothing
                If mintThirdPartyID > 0 Then
                    objParameters = Nothing

                    objParameters = New Collection

                    AddParameter_PTX("@intEmployeeID", System.Data.SqlDbType.Int, Me.ID, ParameterDirection.Input, 4)

                    objDatabase.InsertParameters = objParameters
                    objDatabase.SPName = "sp_DeleteEmployeeTravelAgencyBranches"
                    objDatabase.ExecuteSP_Tx(objParameters, False)

                End If

                ColParametersRegistryDetails = CreateRegistryDetailsParams()

                Call mUpdateDataSet(intMaxID)

                objDatabase.InsertParameters = ColParametersRegistryDetails
                objDatabase.InsertSpName_Tx = "sp_InsertEmployeeTravelAgencyBranches"
                objDatabase.UpdateDs(Me.TravelAgencyBranches.Tables(0), False)

                objDatabase.CommmitTrans()

            Catch ex As Exception
                objDatabase.RollBackTrans()

                Throw New System.Exception("No se pudo guardar las sucursales asociadas al Cliente " + ex.ToString)
                Return False

            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If

        objDatabase = Nothing

        Return True
    End Function 'Graba la información del empleado

    Public Function SaveOne(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter
        Dim ColParametersRegistryDetails As Collection
        Dim intMaxIDOne As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                objParameters = New Collection
                AddParameter_PTX("@intID", System.Data.SqlDbType.Int, mintID, ParameterDirection.Input, 4)
                AddParameter_PTX("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
                AddParameter_PTX("@intFirstCommisionDays", System.Data.SqlDbType.Int, mintFirstCommisionDays, ParameterDirection.Input, 4)
                AddParameter_PTX("@intSecondCommisionDays", System.Data.SqlDbType.Int, mintSecondCommisionDays, ParameterDirection.Input, 4)
                AddParameter_PTX("@decReduceCommisionPercentage", System.Data.SqlDbType.Decimal, mdecReduceCommisionPercentage, ParameterDirection.Input, 18)
                AddParameter_PTX("@strFirsName", System.Data.SqlDbType.VarChar, mobjThirdParty.FirstName, ParameterDirection.Input, 50)
                AddParameter_PTX("@strLastName", System.Data.SqlDbType.VarChar, mobjThirdParty.LastName, ParameterDirection.Input, 50)
                AddParameter_PTX("@intDocumentTypeID", System.Data.SqlDbType.Int, mobjThirdParty.DocumentTypeID, ParameterDirection.Input, 4)
                AddParameter_PTX("@strDocumentNumber", System.Data.SqlDbType.VarChar, mobjThirdParty.DocumentNumber, ParameterDirection.Input, 50)
                AddParameter_PTX("@intCountryID", System.Data.SqlDbType.Int, mobjThirdParty.CountryID, ParameterDirection.Input, 10)
                AddParameter_PTX("@strCityIataCode", System.Data.SqlDbType.VarChar, mobjThirdParty.CityIataCode, ParameterDirection.Input, 5)
                AddParameter_PTX("@strPhoneNumber", System.Data.SqlDbType.VarChar, mobjThirdParty.PhoneNumber, ParameterDirection.Input, 50)
                AddParameter_PTX("@strFaxNumber", System.Data.SqlDbType.VarChar, mobjThirdParty.FaxNumber, ParameterDirection.Input, 50)
                AddParameter_PTX("@strAddress", System.Data.SqlDbType.VarChar, mobjThirdParty.Address, ParameterDirection.Input, 100)
                AddParameter_PTX("@strMobilePhoneNumber", System.Data.SqlDbType.VarChar, mobjThirdParty.MobilePhoneNumber, ParameterDirection.Input, 50)
                AddParameter_PTX("@strEmail", System.Data.SqlDbType.VarChar, mobjThirdParty.Email, ParameterDirection.Input, 50)
                AddParameter_PTX("@strPOBox", System.Data.SqlDbType.VarChar, mobjThirdParty.POBox, ParameterDirection.Input, 50)
                AddParameter_PTX("@intTaxPayerTypeID", System.Data.SqlDbType.Int, mobjThirdParty.TaxPayerTypeID, ParameterDirection.Input, 4)
                AddParameter_PTX("@strCodeDANE", System.Data.SqlDbType.VarChar, mobjThirdParty.CodeDANE, ParameterDirection.Input, 50)
                AddParameter_PTX("@intTravelAgencyBranchID", System.Data.SqlDbType.Int, mobjThirdParty.TravelAgencyBranchID, ParameterDirection.Input, 4)
                AddParameter_PTX("@intEmployeeTypeID", System.Data.SqlDbType.Int, mintEmployeeTypeID, ParameterDirection.Input, 4)
                AddParameter_PTX("@intMaxID", System.Data.SqlDbType.Int, 0, ParameterDirection.InputOutput, 4)
                AddParameter_PTX("@intTransaction", System.Data.SqlDbType.Int, "0", ParameterDirection.InputOutput, 4)
                AddParameter_PTX("@strPIN", System.Data.SqlDbType.VarChar, Me.Pin, ParameterDirection.Input, 50)

                objDatabase.InsertParameters = objParameters
                objDatabase.SPName = "sp_SaveEmployeeOne"
                objDatabase.ExecuteSP_Tx(objParameters, False)

                objAuditoria = New LogAuditoria.clsLog

                objParameter = objParameters.Item(objParameters.Count - 2)
                intMaxIDOne = objParameter.Value
                objParameter = objParameters.Item(objParameters.Count - 2)

                If objParameter.Value = 1 Then
                    objAuditoria.DocumentValue = Me.ThirdParty.DocumentNumber
                    objAuditoria.TypeCode = 87
                    objAuditoria.User = strUsuario

                Else
                    objAuditoria.DocumentValue = Me.ThirdParty.DocumentNumber
                    objAuditoria.TypeCode = 88
                    objAuditoria.User = strUsuario
                End If

                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.Save()
                objAuditoria = Nothing
                If mintThirdPartyID > 0 Then
                    objParameters = Nothing

                    objParameters = New Collection

                    AddParameter_PTX("@intEmployeeID", System.Data.SqlDbType.Int, Me.ID, ParameterDirection.Input, 4)

                    objDatabase.InsertParameters = objParameters
                    objDatabase.SPName = "sp_DeleteEmployeeTravelAgencyBranches"
                    objDatabase.ExecuteSP_Tx(objParameters, False)

                End If

                ColParametersRegistryDetails = CreateRegistryDetailsParamsOne()

                Call mUpdateDataSetOne(intMaxIDOne)

                objDatabase.InsertParameters = ColParametersRegistryDetails
                objDatabase.InsertSpName_Tx = "sp_InsEmployeeAgyBranchesOne"
                objDatabase.UpdateDs(Me.TravelAgencyBranches.Tables(0), False)

                objDatabase.CommmitTrans()

            Catch ex As Exception
                objDatabase.RollBackTrans()

                Throw New System.Exception("No se pudo guardar las sucursales asociadas al Cliente " + ex.ToString)
                Return False

            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If

        objDatabase = Nothing

        Return True
    End Function 'Graba la información del empleado

    Public Function Delete(ByVal strUsuario As String) As Integer  'Borrar Empleado
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        Try
            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

            objParameters = New Collection

            AddParameter_PTX("@intEmployeeID", System.Data.SqlDbType.Int, mintID, ParameterDirection.Input, 4)
            AddParameter_PTX("@IntThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
            AddParameter_PTX("@IntError", System.Data.SqlDbType.Int, "0", ParameterDirection.Input, 4)

            objDatabase.InsertParameters = objParameters
            objDatabase.SPName = "sp_DeleteEmployee"

            If objDatabase.ExecuteSP(objParameters) Then
                objParameter = objParameters.Item(objParameters.Count)

                If objParameter.Value = 0 Then
                    objAuditoria = New LogAuditoria.clsLog
                    objAuditoria.DocumentValue = Me.ThirdParty.DocumentNumber
                    objAuditoria.TypeCode = 89
                    objAuditoria.User = strUsuario
                    objAuditoria.UdlFileName = Me.UdlFileName
                    objAuditoria.Save()
                    objAuditoria = Nothing

                    Return objParameter.Value
                Else
                    Return objParameter.Value
                End If
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                Return objDatabase.ErrorNumber
            End If

            objDatabase = Nothing
        Catch ex As Exception
            Throw New System.Exception("No se puede eliminar el empleado")
            Return 50
        End Try
    End Function

    Public Function DeleteOne(ByVal strUsuario As String) As Integer  'Borrar Empleado
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        Try
            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

            objParameters = New Collection

            AddParameter_PTX("@intEmployeeID", System.Data.SqlDbType.Int, mintID, ParameterDirection.Input, 4)
            AddParameter_PTX("@IntThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
            AddParameter_PTX("@IntError", System.Data.SqlDbType.Int, "0", ParameterDirection.Input, 4)

            objDatabase.InsertParameters = objParameters
            objDatabase.SPName = "sp_DeleteEmployee"

            If objDatabase.ExecuteSP(objParameters) Then
                objParameter = objParameters.Item(objParameters.Count)

                If objParameter.Value = 0 Then
                    objAuditoria = New LogAuditoria.clsLog
                    objAuditoria.DocumentValue = Me.ThirdParty.DocumentNumber
                    objAuditoria.TypeCode = 89
                    objAuditoria.User = strUsuario
                    objAuditoria.UdlFileName = Me.UdlFileName
                    objAuditoria.Save()
                    objAuditoria = Nothing

                    Return objParameter.Value
                Else
                    Return objParameter.Value
                End If
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                Return objDatabase.ErrorNumber
            End If

            objDatabase = Nothing
        Catch ex As Exception
            Throw New System.Exception("No se puede eliminar el empleado")
            Return 50
        End Try
    End Function

    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function

    Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection, ByVal Size As Integer)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, Size)

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function

    Private Function CreateRegistryDetailsParams() As Collection

        objParametersRegistriesDetails = New Collection

        AddParameter_TX("@intEmployeeID", System.Data.SqlDbType.Int, 4, "EmployeeID")
        AddParameter_TX("@intTravelAgencyBranchID", System.Data.SqlDbType.Int, 4, "TravelAgencyBranchID")

        Return objParametersRegistriesDetails
    End Function



    Private Function CreateRegistryDetailsParamsOne() As Collection

        objParametersRegistriesDetails = New Collection
        AddParameter_TX("@intEmployeeID", System.Data.SqlDbType.Int, 4, "EmployeeID")
        AddParameter_TX("@intTravelAgencyBranchID", System.Data.SqlDbType.Int, 4, "TravelAgencyBranchID")

        Return objParametersRegistriesDetails
    End Function

    Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)

        objParametersRegistriesDetails.Add(oParam)

    End Function

    Private Sub mUpdateDataSet(ByVal EmployeeID As Integer)
        Dim intIndex As Integer

        For intIndex = 0 To Me.TravelAgencyBranches.Tables(0).Rows.Count - 1
            Me.TravelAgencyBranches.Tables(0).Rows(intIndex).Item(0) = EmployeeID
        Next
    End Sub

    Private Sub mUpdateDataSetOne(ByVal EmployeeID As Integer)
        Dim intIndex As Integer

        For intIndex = 0 To Me.TravelAgencyBranches.Tables(0).Rows.Count - 1
            Me.TravelAgencyBranches.Tables(0).Rows(intIndex).Item(0) = EmployeeID
        Next
    End Sub
#End Region

  Public Sub New()
    Me.ThirdParty = New ThirdParties.clsThirdParties
  End Sub
End Class




