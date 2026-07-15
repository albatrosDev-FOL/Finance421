Imports System.Configuration
Imports System.Linq
Imports System.Xml
Imports DB_Component_V2
Imports IntegraUtil
Imports ThirdParties
Imports WebServiceSupplierEB
Imports DB_Component_V2.DataBaseCompV2
Imports System.Environment

'Author:          Ing. Daniel Torres
'Creation Date:   26/02/2004
'Purpose:         Clases que guarda toda la información del cliente
'Modified By:     Sandra Rincón, Danie Torres
'Update Date:     07/09/2004, 10/10/2004 Agrego campos para Nit y para tipo de tercero Venezuela
'Update Date:     24/11/2004 Agrego campos de días de credito del cliente

Public Class clsCustomer

#Region "Variables"
    Private mintID As Integer 'Consecutivo de cliente
    Private mintThirdPartyID As Integer 'Identificación del tercero
    Private mdsTravelAgencyBranches As DataSet 'Sucursales asociadas al Proveedor 
    Private mintSalesManID As Integer 'Vendedor Asociado
    Private mstrSalesManName As String 'Vendedor
    Private mintAgentID As Integer 'Tiqueteador Asociado
    Private mstrAgentName As String 'Tiqueteador
    Private mintHReasonCode As Integer 'Maneja reason code
    Private mintHCostCenter As Integer 'Maneja centro de costo
    Private mintHEmployees As Integer ' maneja ID de empleados
    Private mintHOrderonwatch As Integer 'Si el Cliente maneja orden de servicio
    Private mintFirstVigency As Integer 'Prime corte para la solicitud de tiquetes
    Private mintSecondVigency As Integer 'Segundo corte para la solicitud de tiquetes
    Private mintThirdVigency As Integer  'Tercer corte para la solicitud de tiquetes
    Private mintEconomicActivitiID As Integer 'Actividad economica a la que se dedica el cliente
    Private mstrConditionOfSale As String 'Condiciones de venta con la agencia
    Private dtFechaCreacion As Date '' Fecha de Creacion del cliente
    Private mdecCreditQuota As Decimal 'Cupo de credito asignado por la agencia
    Private mobjThirdParty As ThirdParties.clsThirdParties
    Private mintDebit As Integer 'Para saber que tipo de nota es
    Private strMoneda As String ' Para saber la moneda a cargar 
    Private datFecha As Date '' Fecha en que se hace la nota para cargar facturas solo hasta esa fecha
    Private mstrNit As String 'Campo para guardar el Nit de la Corporación Venezuela
    Private mintExpirationDays As Integer 'Campo para guardar los días de vencimiento de la factura.
    Private mstrUsuario As String
    Private _serviceorder As String 'Campo para las Ordenes de Servicio
    Private ismodification As Integer
    Private _typeRegId As Integer 'id tipo de regimen
    ' Adición 11032005
    Private mintZoneID As Integer 'Campo para identificar la Zona de Ubicación del Cliente
    Private mblnEnabled As Boolean 'Campo para identificar si el cliente esta activo o no para que no se tenga en cuenta al facturar.
    '***Adición 11032005

    '******Adición 24022006
    Private mintCustomerTypeID As Integer 'Tipo de Cliente Personal o Corporativo Venezuela
    Private mintCustomerGroupID As Integer 'Grupo de Cliente
    Private mblnAddressOfCostCenter As Boolean 'Campo para identificar si el cliente maneja la dirección del Centro de Costo
    '****Fin Adición 24022006

    Private mblnTransactionfee As Boolean ' 

    Private mstrMessageError As String 'Message de error
    Private mstrUdlFileName As String 'Archivo donde se encuentra la ruta de la base de datos
    Private objParameters As Collection
    Private objParametersRegistriesDetails As Collection

    'DT 05102005 se agrego id de la sucursal para traer solo las facturas de esa sucursal al hacer una Nota Debito y Credito
    Private mintTravelAgencyBranchID As Integer
    Private mstrSerie As String 'Se agrego la serie para listar las facturas por Numero de Tickete
    Private mstrNumero As String 'Se agrego el Numero para listar las facturas por Numero de Tickete
    'Mario castro se adiciona para validar el cupo de credito del usuario
    Private mintValidateCup As Integer
    Private mintDocumentType As Integer
    Private mintCreditAvailableQuota As Decimal 'Credito disponible
    Private mdecTotalReference As Decimal 'Total en Remisiones - PreFacturas
    Private mContactName As String
    Private mstrNaturaleza As String
    Private mintActividad As Integer
    Private mstrActividad As String
    Private mintDocumentToGenerate As Integer

    Private mdsCustomerData As DataSet

    Private StateID As Integer

#End Region

#Region "Properties"

    Public Property Usuario() As String
        Get
            Return mstrUsuario
        End Get
        Set(ByVal Value As String)
            mstrUsuario = Value
        End Set
    End Property

    Public Property DocumentToGenerate() As Integer
        Get
            Return mintDocumentToGenerate
        End Get
        Set(ByVal Value As Integer)
            mintDocumentToGenerate = Value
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

    Public Property TipoDocumento() As Integer
        Get
            Return mintDocumentType
        End Get
        Set(ByVal Value As Integer)
            mintDocumentType = Value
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
    Public Property CustomerData() As DataSet
        Get
            Return mdsCustomerData
        End Get
        Set(ByVal Value As DataSet)
            mdsCustomerData = Value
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
    End Property

    Public Property Debit() As Integer
        Get
            Return mintDebit
        End Get
        Set(ByVal Value As Integer)
            mintDebit = Value
        End Set
    End Property
    Public Property FechaNota() As Date
        Get
            Return datFecha
        End Get
        Set(ByVal Value As Date)
            datFecha = Value
        End Set
    End Property
    Public Property Moneda() As String
        Get
            Return strMoneda
        End Get
        Set(ByVal Value As String)
            strMoneda = Value
        End Set
    End Property

    Public Property HReasonCode() As Integer
        Get
            Return mintHReasonCode

        End Get
        Set(ByVal Value1 As Integer)
            mintHReasonCode = Value1

        End Set
    End Property

    Public Property HCostCenter() As Integer
        Get
            Return mintHCostCenter
        End Get
        Set(ByVal Value As Integer)
            mintHCostCenter = Value
        End Set
    End Property

    Public Property HEmployees() As Integer
        Get
            Return mintHEmployees
        End Get
        Set(ByVal Value As Integer)
            mintHEmployees = Value
        End Set
    End Property

    Public Property HOrderonwatch() As Integer
        Get
            Return mintHOrderonwatch
        End Get
        Set(ByVal Value As Integer)
            mintHOrderonwatch = Value
        End Set
    End Property

    Public Property SalesManID() As Integer
        Get
            Return mintSalesManID
        End Get
        Set(ByVal Value As Integer)
            mintSalesManID = Value
        End Set
    End Property

    Public Property SalesManName() As String
        Get
            Return mstrSalesManName
        End Get
        Set(ByVal Value As String)
            mstrSalesManName = Value
        End Set
    End Property

    Public Property AgentID() As Integer
        Get
            Return mintAgentID
        End Get
        Set(ByVal Value As Integer)
            mintAgentID = Value
        End Set
    End Property

    Public Property AgentName() As String
        Get
            Return mstrAgentName
        End Get
        Set(ByVal Value As String)
            mstrAgentName = Value
        End Set
    End Property

    Public Property FirstVigency() As Integer
        Get
            Return mintFirstVigency
        End Get
        Set(ByVal Value As Integer)
            mintFirstVigency = Value
        End Set
    End Property

    Public Property SecondVigency() As Integer
        Get
            Return mintSecondVigency
        End Get
        Set(ByVal Value As Integer)
            mintSecondVigency = Value
        End Set
    End Property

    Public Property ThirdVigency() As Integer
        Get
            Return mintThirdVigency
        End Get
        Set(ByVal Value As Integer)
            mintThirdVigency = Value
        End Set
    End Property

    Public Property EconomicActivitiID() As Integer
        Get
            Return mintEconomicActivitiID
        End Get
        Set(ByVal Value As Integer)
            mintEconomicActivitiID = Value
        End Set
    End Property
    Public Property FechaCreacion() As Date
        Get
            Return dtFechaCreacion
        End Get
        Set(ByVal Value As Date)
            dtFechaCreacion = Value
        End Set
    End Property
    Public Property ConditionOfSale() As String
        Get
            Return mstrConditionOfSale
        End Get
        Set(ByVal Value As String)
            mstrConditionOfSale = Value
        End Set
    End Property

    Public Property CreditQuota() As Decimal
        Get
            Return mdecCreditQuota
        End Get
        Set(ByVal Value As Decimal)
            mdecCreditQuota = Value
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

    Public Property CustomerTypeID() As Integer 'Adición 24022006
        Get
            Return mintCustomerTypeID
        End Get
        Set(ByVal Value As Integer)
            mintCustomerTypeID = Value
        End Set
    End Property 'Fin Adición 24022006

    Public Property NIT() As String
        Get
            Return mstrNit
        End Get
        Set(ByVal Value As String)
            mstrNit = Value
        End Set
    End Property

    Public Property SeriveOrder() As String
        Get
            Return _serviceorder
        End Get
        Set(ByVal Value As String)
            _serviceorder = Value
        End Set
    End Property

    Public Property ZoneID() As Integer ' SR 11032005
        Get
            Return mintZoneID
        End Get
        Set(ByVal Value As Integer)
            mintZoneID = Value
        End Set
    End Property

    Public Property Enabled() As Boolean 'SR 11032005
        Get
            Return mblnEnabled
        End Get
        Set(ByVal Value As Boolean)
            mblnEnabled = Value
        End Set
    End Property

    Public Property TransactionFee() As Boolean
        Get
            Return mblnTransactionfee
        End Get
        Set(ByVal Value As Boolean)
            mblnTransactionfee = Value
        End Set
    End Property

    'Adición 24022006
    Public Property CustomerGroupID() As Integer
        Get
            Return mintCustomerGroupID
        End Get
        Set(ByVal Value As Integer)
            mintCustomerGroupID = Value
        End Set
    End Property 'Adición 24022006

    'Adición 24022006
    Public Property AddressOfCostCenter() As Boolean
        Get
            Return mblnAddressOfCostCenter
        End Get
        Set(ByVal Value As Boolean)
            mblnAddressOfCostCenter = Value
        End Set
    End Property ' Adición 24022006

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

    Public Property ExpirationDays() As Integer
        Get
            Return mintExpirationDays
        End Get
        Set(ByVal Value As Integer)
            mintExpirationDays = Value
        End Set
    End Property

    'DT 05102005 se crea porpiedad para traer las facturas de un cliente de solo la sucursal donde se encuentra para notas debito y credito
    Public Property TravelAgencyBranchID() As Integer
        Get
            Return mintTravelAgencyBranchID
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyBranchID = Value
        End Set
    End Property
    'MACR se adiciona la posibilidad de validar el cupo de credito de los clientes.
    Public Property ValidateCReditCup() As Integer
        Get
            Return mintValidateCup
        End Get
        Set(ByVal Value As Integer)
            mintValidateCup = Value
        End Set
    End Property
    Public Property Serie() As String
        Get
            Return mstrSerie
        End Get
        Set(ByVal Value As String)
            mstrSerie = Value
        End Set
    End Property

    Public Property Numero() As String
        Get
            Return mstrNumero
        End Get
        Set(ByVal Value As String)
            mstrNumero = Value
        End Set
    End Property

    Public Property CreditAvailableQuota() As Decimal
        Get
            Return mintCreditAvailableQuota
        End Get
        Set(ByVal Value As Decimal)
            mintCreditAvailableQuota = Value
        End Set
    End Property

    Public Property TotalReference() As Decimal
        Get
            Return mdecTotalReference
        End Get
        Set(ByVal Value As Decimal)
            mdecTotalReference = Value
        End Set
    End Property

    Public Property Ismodification1 As Integer
        Get
            Return ismodification
        End Get
        Set(value As Integer)
            ismodification = value
        End Set
    End Property

    Public Property TypeRegId As Integer
        Get
            Return _typeRegId
        End Get
        Set(value As Integer)
            _typeRegId = value
        End Set
    End Property

    Public Property MStateID As Integer
        Get
            Return StateID
        End Get
        Set(value As Integer)
            StateID = value
        End Set
    End Property



    Public Property ContactName As String
        Get
            Return mContactName
        End Get
        Set(value As String)
            mContactName = value
        End Set
    End Property

#End Region

#Region "Methods"

    Public Function ValConsulta() As Boolean

        Dim booSalida As Boolean
        Dim objParameter As SqlClient.SqlParameter
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@strUsuario", DbType.String, Me.Usuario, ParameterDirection.Input)
        AddParameter("@Si", DbType.Int32, 0, ParameterDirection.InputOutput)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ValidaConsultaCliente"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then

            objParameter = objParameters.Item(objParameters.Count)

            If objParameter.Value = 1 Then

                booSalida = True

            End If

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing

        Return booSalida

    End Function


    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mobjThirdParty.TravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@strDocumentNumber", DbType.String, mobjThirdParty.DocumentNumber, ParameterDirection.Input)
        AddParameter("@strFirstName", DbType.String, mobjThirdParty.FirstName, ParameterDirection.Input)
        AddParameter("@strLastName", DbType.String, mobjThirdParty.LastName, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCustomers"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Lista los clientes

    Public Function ListByCreditCard(ByVal CreditCardNumber As String) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mobjThirdParty.TravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@strCreditCardNumber", DbType.String, CreditCardNumber, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCustomersByCreditCard"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Lista los clientes filtrados por número de tarjeta de credito


    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsCustomer As DataSet
        Dim objRow As DataRow
        Me.ThirdParty.MstrDigitVerification1 = -1
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@strDocumentNumber", DbType.String, mobjThirdParty.DocumentNumber, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadCustomer"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) = True Then
            dsCustomer = objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsCustomer) Then
            ''CJaramillo [EB]
            'If Convert.ToBoolean(dsCustomer.Tables(5).Rows(0)("Valido")) Then

            If dsCustomer.Tables(0).Rows.Count > 0 Then
                Me.mdsCustomerData = dsCustomer
                objRow = dsCustomer.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.ThirdPartyID = objRow.Item("ThirdPartyID")

                If objRow.Item("HCostCenter") Then
                    Me.HCostCenter = 1
                End If
                If objRow.Item("HEmployees") Then
                    Me.HEmployees = 1
                End If
                'Me.HCostCenter = objRow.Item("HCostCenter")
                ' Me.HEmployees = objRow.Item("HEmployees")

                Me.ValidateCReditCup = objRow.Item("ValidateCup")

                If Not IsDBNull(objRow.Item("FechaCreacion")) Then

                    Me.FechaCreacion = objRow.Item("FechaCreacion")
                Else
                    Me.FechaCreacion = Now
                End If

                'Me.FechaCreacion = objRow.Item("FechaCreacion")

                '
                Me.Actividad = objRow.Item("ActividadEconomica")
                Me.sActividad = objRow.Item("CodigoEc")
                Me.Naturaleza = objRow.Item("Naturaleza")
                Me.mintDocumentType = objRow.Item("DocumentTypeID")
                Me.HReasonCode = objRow.Item("HReasonCode")
                Me.HOrderonwatch = objRow.Item("HOrderonwatch")
                Me.SalesManID = objRow.Item("SalesManID")
                Me.SalesManName = objRow.Item("SalesManName")
                Me.AgentID = objRow.Item("AgentID")
                Me.AgentName = objRow.Item("AgentName")
                Me.FirstVigency = objRow.Item("FirstVigency")
                Me.SecondVigency = objRow.Item("SecondVigency")
                Me.ThirdVigency = objRow.Item("ThirdVigency")
                Me.EconomicActivitiID = objRow.Item("EconomicActivitiID")
                If Not IsDBNull(objRow.Item("ConditionOfSale")) Then Me.ConditionOfSale = objRow.Item("ConditionOfSale")
                Me.CreditQuota = objRow.Item("CreditQuota")
                If Not IsDBNull(objRow.Item("FirstName")) Then Me.ThirdParty.FirstName = objRow.Item("FirstName")
                If Not IsDBNull(objRow.Item("LastName")) Then Me.ThirdParty.LastName = objRow.Item("LastName")
                If Not IsDBNull(objRow.Item("Address")) Then Me.ThirdParty.Address = objRow.Item("Address")

                If Not IsDBNull(objRow.Item("AlternateEmail")) Then Me.ThirdParty.MstrEmailAlternative1 = objRow.Item("AlternateEmail")
                If Not IsDBNull(objRow.Item("VerificationDigit")) Then Me.ThirdParty.MstrDigitVerification1 = objRow.Item("VerificationDigit")
                If Not IsDBNull(objRow.Item("ElectronicBilling")) Then Me.ThirdParty.MstrElectronicBill1 = objRow.Item("ElectronicBilling")
                Me.ThirdParty.CityIataCode = objRow.Item("CityIataCode")
                Me.ThirdParty.CountryID = objRow.Item("CountryID")
                Me.ThirdParty.DocumentNumber = objRow.Item("DocumentNumber")
                Me.ThirdParty.DocumentTypeID = objRow.Item("DocumentTypeID")
                If Not IsDBNull(objRow.Item("Email")) Then Me.ThirdParty.Email = objRow.Item("Email")
                If Not IsDBNull(objRow.Item("FaxNumber")) Then Me.ThirdParty.FaxNumber = objRow.Item("FaxNumber")
                If Not IsDBNull(objRow.Item("MobilePhoneNumber")) Then Me.ThirdParty.MobilePhoneNumber = objRow.Item("MobilePhoneNumber")
                If Not IsDBNull(objRow.Item("PhoneNumber")) Then Me.ThirdParty.PhoneNumber = objRow.Item("PhoneNumber")
                If Not IsDBNull(objRow.Item("POBox")) Then Me.ThirdParty.POBox = objRow.Item("POBox")
                Me.ThirdParty.TaxPayerTypeID = objRow.Item("TaxPayerTypeID")
                If Not IsDBNull(objRow.Item("CodeDANE")) Then Me.ThirdParty.CodeDANE = objRow.Item("CodeDANE")
                Me.ThirdParty.ID = objRow.Item("ThirdPartyID")

                'SR 14032005
                If Not IsDBNull(objRow.Item("ZoneID")) Then Me.ZoneID = objRow.Item("ZoneID")
                If Not IsDBNull(objRow.Item("Enabled")) Then Me.Enabled = objRow.Item("Enabled")
                If Not IsDBNull(objRow.Item("TransactionFee")) Then Me.TransactionFee = objRow.Item("Transactionfee")
                'SR 14032005
                If Not IsDBNull(objRow.Item("typerefid")) Then Me._typeRegId = objRow.Item("typerefid")
                If Not IsDBNull(objRow.Item("CustomerTypeID")) Then
                    Me.CustomerTypeID = objRow.Item("CustomerTypeID")
                Else
                    Me.CustomerTypeID = 0
                End If

                'Adición 24022006
                If Not IsDBNull(objRow.Item("CustomerGroupID")) Then
                    Me.CustomerGroupID = objRow.Item("CustomerGroupID")

                Else
                    Me.CustomerGroupID = 0
                End If

                If Not IsDBNull(objRow.Item("AddressOfCostCenter")) Then Me.AddressOfCostCenter = objRow.Item("AddressOfCostCenter")
                'Fin Adición 24022006

                If Not IsDBNull(objRow.Item("NIT")) Then
                    Me.NIT = objRow.Item("NIT")
                Else
                    Me.NIT = ""
                End If

                If Not IsDBNull(objRow.Item("CreditDays")) Then
                    Me.ExpirationDays = objRow.Item("CreditDays")
                Else
                    Me.ExpirationDays = "0"
                End If


                If Not IsDBNull(objRow.Item("ContactName")) Then
                    Me.mContactName = objRow.Item("ContactName")

                End If

                Me.CreditAvailableQuota = IIf(Not IsDBNull(objRow("CreditAvailableQuota")), objRow("CreditAvailableQuota"), 0)
                Me.TotalReference = objRow("TotalReference")

                Me.TravelAgencyBranches = New DataSet
                Me.TravelAgencyBranches = dsCustomer
                Me.TravelAgencyBranches.Tables.RemoveAt(0)
                Me.DocumentToGenerate = objRow.Item("DocumentToGenerate")

                Return True
            Else
                Throw New System.Exception("No esta creado el cliente")
                Return False
            End If

            'Else
            '    'CJaramillo [EB] - [Pendiente]
            '    Throw New System.Exception(dsCustomer.Tables(5).Rows(0)("Mensaje").ToString())
            '    Return False
            'End If

        Else
            Throw New System.Exception("No esta creado el cliente")
            Return False
        End If

        objDatabase = Nothing
    End Function 'Carga la información de un cliente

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
                AddParameter_PTX("@intHReasonCode", System.Data.SqlDbType.Int, mintHReasonCode, ParameterDirection.Input, 4)
                AddParameter_PTX("@intHCostCenter", System.Data.SqlDbType.Int, mintHCostCenter, ParameterDirection.Input, 4)
                AddParameter_PTX("@intHEmployees", System.Data.SqlDbType.Int, mintHEmployees, ParameterDirection.Input, 4)
                AddParameter_PTX("@intValidateCup", System.Data.SqlDbType.Int, mintValidateCup, ParameterDirection.Input, 4)
                AddParameter_PTX("@intHOrderonwatch", System.Data.SqlDbType.Int, mintHOrderonwatch, ParameterDirection.Input, 4)
                AddParameter_PTX("@intSalesManID", System.Data.SqlDbType.Int, mintSalesManID, ParameterDirection.Input, 4)
                AddParameter_PTX("@intAgentID", System.Data.SqlDbType.Int, mintAgentID, ParameterDirection.Input, 4)
                AddParameter_PTX("@intFirstVigency", System.Data.SqlDbType.Int, mintFirstVigency, ParameterDirection.Input, 4)
                AddParameter_PTX("@intSecondVigency", System.Data.SqlDbType.Int, mintSecondVigency, ParameterDirection.Input, 4)
                AddParameter_PTX("@intThirdVigency", System.Data.SqlDbType.Int, mintThirdVigency, ParameterDirection.Input, 4)
                AddParameter_PTX("@intEconomicActivitiID", System.Data.SqlDbType.Int, mintEconomicActivitiID, ParameterDirection.Input, 4)
                AddParameter_PTX("@strConditionOfSale", System.Data.SqlDbType.VarChar, mstrConditionOfSale, ParameterDirection.Input, 50)
                AddParameter_PTX("@decCreditQuota", System.Data.SqlDbType.Decimal, mdecCreditQuota, ParameterDirection.Input, 18)
                AddParameter_PTX("@strFirsName", System.Data.SqlDbType.VarChar, mobjThirdParty.FirstName, ParameterDirection.Input, 200)
                AddParameter_PTX("@strLastName", System.Data.SqlDbType.VarChar, mobjThirdParty.LastName, ParameterDirection.Input, 200)
                AddParameter_PTX("@intDocumentTypeID", System.Data.SqlDbType.Int, mobjThirdParty.DocumentTypeID, ParameterDirection.Input, 4)
                AddParameter_PTX("@strDocumentNumber", System.Data.SqlDbType.VarChar, mobjThirdParty.DocumentNumber, ParameterDirection.Input, 200)
                AddParameter_PTX("@strCityIataCode", System.Data.SqlDbType.VarChar, mobjThirdParty.CityIataCode, ParameterDirection.Input, 10)
                AddParameter_PTX("@intCountryID", System.Data.SqlDbType.Int, mobjThirdParty.CountryID, ParameterDirection.Input, 10)
                AddParameter_PTX("@strPhoneNumber", System.Data.SqlDbType.VarChar, mobjThirdParty.PhoneNumber, ParameterDirection.Input, 50)
                AddParameter_PTX("@strFaxNumber", System.Data.SqlDbType.VarChar, mobjThirdParty.FaxNumber, ParameterDirection.Input, 50)
                AddParameter_PTX("@strAddress", System.Data.SqlDbType.VarChar, mobjThirdParty.Address, ParameterDirection.Input, 50)
                AddParameter_PTX("@strMobilePhoneNumber", System.Data.SqlDbType.VarChar, mobjThirdParty.MobilePhoneNumber, ParameterDirection.Input, 50)
                AddParameter_PTX("@strEmail", System.Data.SqlDbType.VarChar, mobjThirdParty.Email, ParameterDirection.Input, 200)
                AddParameter_PTX("@strPOBox", System.Data.SqlDbType.VarChar, mobjThirdParty.POBox, ParameterDirection.Input, 200)
                AddParameter_PTX("@intTaxPayerTypeID", System.Data.SqlDbType.Int, mobjThirdParty.TaxPayerTypeID, ParameterDirection.Input, 4)
                AddParameter_PTX("@intCustomerTypeID", System.Data.SqlDbType.Int, mintCustomerTypeID, ParameterDirection.Input, 4)
                AddParameter_PTX("@strNIT", System.Data.SqlDbType.VarChar, mstrNit, ParameterDirection.Input, 50)
                AddParameter_PTX("@intCreditDays", System.Data.SqlDbType.Int, mintExpirationDays, ParameterDirection.Input, 4)
                AddParameter_PTX("@strCodeDANE", System.Data.SqlDbType.VarChar, mobjThirdParty.CodeDANE, ParameterDirection.Input, 50)
                AddParameter_PTX("@dtFechaCreacion", System.Data.SqlDbType.DateTime, dtFechaCreacion, ParameterDirection.Input, 10)
                '' Guarda la Fecha de Creacion del cliente. Ing. Elkin Ramirez Sep 28/2006



                'SR 14032005
                AddParameter_PTX("@intZoneID", System.Data.SqlDbType.Int, mintZoneID, ParameterDirection.Input, 4)
                AddParameter_PTX("@blnEnabled", System.Data.SqlDbType.Bit, mblnEnabled, ParameterDirection.Input, 1)
                AddParameter_PTX("@blnTransactionFee", System.Data.SqlDbType.Bit, mblnTransactionfee, ParameterDirection.Input, 1)
                'SR 14032005

                'Adición 24022006
                AddParameter_PTX("@intCustomerGroupID", System.Data.SqlDbType.Int, mintCustomerGroupID, ParameterDirection.Input, 1)
                AddParameter_PTX("@blnAddressOfCostCenter", System.Data.SqlDbType.Bit, mblnAddressOfCostCenter, ParameterDirection.Input, 1)
                'Fin Adición 24022006


                AddParameter_PTX("@intActividad", System.Data.SqlDbType.Int, mintActividad, ParameterDirection.Input, 4)
                AddParameter_PTX("@strNaturaleza", System.Data.SqlDbType.VarChar, mstrNaturaleza, ParameterDirection.Input, 100)

                AddParameter_PTX("@intDocumentToGenerate", System.Data.SqlDbType.Int, mintDocumentToGenerate, ParameterDirection.Input, 4)
                AddParameter_PTX("@alternativeMail", System.Data.SqlDbType.VarChar, mobjThirdParty.MstrEmailAlternative1, ParameterDirection.Input, 50)
                AddParameter_PTX("@verificationDig", System.Data.SqlDbType.Int, mobjThirdParty.MstrDigitVerification1, ParameterDirection.Input, 4)
                AddParameter_PTX("@electronicBill", System.Data.SqlDbType.Int, mobjThirdParty.MstrElectronicBill1, ParameterDirection.Input, 4)
                AddParameter_PTX("@typeregid", System.Data.SqlDbType.Int, _typeRegId, ParameterDirection.Input, 4)
                AddParameter_PTX("@contact", System.Data.SqlDbType.VarChar, mContactName, ParameterDirection.Input, 50)

                AddParameter_PTX("@intMaxID", System.Data.SqlDbType.Int, 0, ParameterDirection.InputOutput, 4)
                AddParameter_PTX("@intTransaction", System.Data.SqlDbType.Int, "0", ParameterDirection.InputOutput, 4)


                objDatabase.InsertParameters = objParameters
                objDatabase.SPName = "sp_SaveCustomer"
                objDatabase.ExecuteSP_Tx(objParameters, False)



                objAuditoria = New LogAuditoria.clsLog

                objParameter = objParameters.Item(objParameters.Count - 1)
                intMaxID = objParameter.Value
                objParameter = objParameters.Item(objParameters.Count)
                Ismodification1 = objParameter.Value




                If objParameter.Value = 1 Then
                    ''objAuditoria.DocumentValue = Me.ThirdParty.DocumentNumber
                    'objAuditoria.DocumentValue = "Doc. Identificacion " & ThirdParty.DocumentNumber & " Condicion de Venta: " & mstrConditionOfSale & _
                    '                             " Cupo: " & mdecCreditQuota

                    If ConditionOfSale = "Credito" Then
                        objAuditoria.DocumentValue = "Doc. Identificacion " & ThirdParty.DocumentNumber & " Condicion de Venta: " & mstrConditionOfSale &
                                                 " Cupo: " & mdecCreditQuota
                    Else
                        objAuditoria.DocumentValue = "Doc. Identificacion " & ThirdParty.DocumentNumber & " Condicion de Venta: " & mstrConditionOfSale
                    End If

                    If DocumentToGenerate = 0 Then
                        objAuditoria.DocumentValue = objAuditoria.DocumentValue & " Genera Expediente"
                    Else
                        objAuditoria.DocumentValue = objAuditoria.DocumentValue & " Genera Remisión"
                    End If


                    objAuditoria.TypeCode = 40 'Modificación
                    objAuditoria.User = strUsuario
                Else
                    ''objAuditoria.DocumentValue = Me.ThirdParty.DocumentNumber
                    'objAuditoria.DocumentValue = "Doc. Identificacion " & ThirdParty.DocumentNumber & " Condicion de Venta: " & mstrConditionOfSale & _
                    '                             " Cupo: " & mdecCreditQuota

                    If ConditionOfSale = "Credito" Then
                        objAuditoria.DocumentValue = "Doc. Identificacion " & ThirdParty.DocumentNumber & " Condicion de Venta: " & mstrConditionOfSale &
                                                 " Cupo: " & mdecCreditQuota
                    Else
                        objAuditoria.DocumentValue = "Doc. Identificacion " & ThirdParty.DocumentNumber & " Condicion de Venta: " & mstrConditionOfSale
                    End If


                    If DocumentToGenerate = 0 Then
                        objAuditoria.DocumentValue = objAuditoria.DocumentValue & " Genera Expediente"
                    Else
                        objAuditoria.DocumentValue = objAuditoria.DocumentValue & " Genera Remisión"
                    End If


                    objAuditoria.TypeCode = 39 'Creación
                    objAuditoria.User = strUsuario
                End If

                objAuditoria.UdlFileName = Me.UdlFileName

                objAuditoria.Save()

                objAuditoria = Nothing

                If mintThirdPartyID > 0 Then
                    objParameters = Nothing

                    objParameters = New Collection

                    AddParameter_PTX("@intCustomerID", System.Data.SqlDbType.Int, Me.ID, ParameterDirection.Input, 4)

                    objDatabase.InsertParameters = objParameters
                    objDatabase.SPName = "sp_DeleteCustomerTravelAgencyBranches"
                    objDatabase.ExecuteSP_Tx(objParameters, False)

                End If

                ColParametersRegistryDetails = CreateRegistryDetailsParams()

                Call mUpdateDataSet(intMaxID)

                objDatabase.InsertParameters = ColParametersRegistryDetails
                objDatabase.InsertSpName_Tx = "sp_InsertCustomerTravelAgencyBranches"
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
    End Function 'Grava la información del cliente

    'CJaramillo [EB] 
    Public Function LoadInvoicesWithBalance(Optional ByVal onlyElectronicBilling As Boolean = False) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@CustomerId", DbType.Int32, Me.ID, ParameterDirection.Input)
        AddParameter("@intDebit", DbType.Int32, Me.Debit, ParameterDirection.Input)
        AddParameter("@FechaNota", DbType.Date, Me.FechaNota, ParameterDirection.Input)
        AddParameter("@CoinIataCode", DbType.String, Me.Moneda, ParameterDirection.Input)
        'CJAramillo [EB]
        AddParameter("@ElectronicBilling", DbType.Boolean, onlyElectronicBilling, ParameterDirection.Input)
        'AddParameter("@intTravelAgencyBranchID", DbType.Int32, Me.TravelAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LOADCUSTOMERINVOICESWITHBALANCE"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    '' esta funcion es para Facturas de Proveedores

    Public Function LoadInvoiceWithBalance() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@CustomerId", DbType.Int32, Me.ID, ParameterDirection.Input)
        AddParameter("@strMoneda", DbType.String, Me.Moneda, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LOADSUPPLIERINVOICESWITHBALANCE"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function LoadInvoiceWithBalanceDeb() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@CustomerId", DbType.Int32, Me.ID, ParameterDirection.Input)
        AddParameter("@strMoneda", DbType.String, Me.Moneda, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LOADDEBSUPPLIERINVOICESWITHBALANCE"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function DeleteCustomer(ByVal strUsuario As String, ByVal DocumentNumber As String) As Integer
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@IntCustomerID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@IntThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
        AddParameter("@IntError", DbType.Int32, 0, ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_DeleteCustomer"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            objParameter = objParameters.Item(objParameters.Count)
            If IsDBNull(objParameter.Value) Then
                objAuditoria = New LogAuditoria.clsLog

                objAuditoria.DocumentValue = DocumentNumber
                objAuditoria.TypeCode = 41
                objAuditoria.User = strUsuario

                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.Save()

                objAuditoria = Nothing
                Return 0
            Else
                Return objParameter.Value
            End If
        Else
            Return objDatabase.ErrorNumber

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function
    Public Function ListSoldItems(ByVal InitialDate As Date, ByVal FinalDate As Date) As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        'Dim objParameter As SqlClient.SqlParameter

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@IntCustomerID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@InitialDate", DbType.Date, InitialDate, ParameterDirection.Input)
        AddParameter("@FinalDate", DbType.Date, FinalDate, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_ListSoldItems"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing
    End Function

    Public Function ListSoldItemsByTicket() As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        'Dim objParameter As SqlClient.SqlParameter

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@strSerie", DbType.String, Me.Serie, ParameterDirection.Input)
        AddParameter("@strNumero", DbType.String, Me.Numero, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_ListSoldItemsByTicket"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing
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

        AddParameter_TX("@intCustomerID", System.Data.SqlDbType.Int, 4, "CustomerID")
        AddParameter_TX("@intTravelAgencyBranchID", System.Data.SqlDbType.Int, 4, "TravelAgencyBranchID")

        Return objParametersRegistriesDetails
    End Function

    Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
        objParametersRegistriesDetails.Add(oParam)

    End Function

    Private Sub mUpdateDataSet(ByVal CustomerID As Integer)
        Dim intIndex As Integer

        For intIndex = 0 To Me.TravelAgencyBranches.Tables(0).Rows.Count - 1
            Me.TravelAgencyBranches.Tables(0).Rows(intIndex).Item(0) = CustomerID
        Next
    End Sub
    Public Function SearchCustomer() As String

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        'Dim objParameter As SqlClient.SqlParameter

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intCustomerId", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@strCustomerName", DbType.String, "", ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_SearchCustomer"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objParameters(1)
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing
    End Function

    Public Function LoadCustomerAgency() As Integer

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        'Dim objParameter As SqlClient.SqlParameter

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intCustomerId", DbType.Int32, 0, ParameterDirection.InputOutput)
        AddParameter("@CustomerName", DbType.String, "                                                                    ", ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_LoadCustomerAgency"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then

            Dim y As Integer
            y = CType(objParameters(1).Value, Integer)
            Me.SalesManID = y
            Me.SalesManName = objParameters(2).Value

            Return y

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing

    End Function


    Public Function LoadCustomerAgencyTC() As Boolean

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@CUSTOMERID", DbType.Int32, Me.SalesManID, ParameterDirection.Input)  ' es el customer de la agencia, siempre se debe ejecutar LoadCustomerAgency previamente

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "SP_LISTCUSTOMERCARDS"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then

            Me.CustomerData = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing


    End Function



    Public Function LoadCustomerType() As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_LoadCustomerType"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing
    End Function

    Public Function ListByCustomerType(ByVal intTypeID As Integer) As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intCustomerTypeId", DbType.Int32, intTypeID, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mobjThirdParty.TravelAgencyBranchID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_ListByCustomerType"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing

    End Function

#End Region

    Public Sub New()
        Me.ThirdParty = New ThirdParties.clsThirdParties
    End Sub

    Public Function ValidateCustomer(Customer As Integer, ByRef message As String) As Boolean
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsCustomer As DataSet
        objParameters = New Collection
        AddParameter("@ThirdPartyId", DbType.Int32, Customer, ParameterDirection.Input)
        'AddParameter("@Exist", DbType.Boolean, 0, ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_VerifyCCustomer"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsCustomer = objDatabase.Dataset
            If Not Convert.ToBoolean(dsCustomer.Tables(0).Rows(0)("Result")) Then
                message = dsCustomer.Tables(0).Rows(0)("Message").ToString()
                Return False
            Else
                Return True
            End If
        Else
            message = objDatabase.ErrorDescription.ToString() + " " + objDatabase.ErrorNumber.ToString()
            Return False
        End If
    End Function


    Public Function ConnectServiceZipCode() As String
        Dim clientws As New ClientWS()

        Return clientws.GetAddressZipCode(Me.ThirdParty.DocumentNumber, Me.ThirdParty.Address, Me.ThirdParty.CityIataCode, 10, StateID)


    End Function

    Public Sub PSConnectServiceZipCode()
        Dim nameSpaceUrlZipCode As String = ""
        Dim nameSpaceRootAlkosto As String = ""
        Dim timeOut As Integer
        Dim ds_xml As New DataSet()
        Dim objIntegraXML As ElectronicBillingXMLAlkosto = New ElectronicBillingXMLAlkosto()
        Dim xml_ZipCode As XmlDocument
        Dim clientws As New ClientWS()



        If (ConfigurationManager.AppSettings.AllKeys.Contains("NameSpaceUrlAlkosto")) Then
            nameSpaceUrlZipCode = "http://xmlns.oracle.com/Enterprise/Tools/schemas/CK_CUSTCREAREQ_WS.VERSION_1" 'ConfigurationManager.AppSettings("NameSpaceUrlAlkosto").ToString()
        End If
        If (ConfigurationManager.AppSettings.AllKeys.Contains("NameSpaceRootAlkosto")) Then
            nameSpaceRootAlkosto = Convert.ToInt32(ConfigurationManager.AppSettings("NameSpaceRootAlkosto")).ToString()
        End If



        If (ConfigurationManager.AppSettings.AllKeys.Contains("TimeOutAlkosto")) Then
            timeOut = Convert.ToInt32(ConfigurationManager.AppSettings("TimeOutAlkosto"))
        Else
            timeOut = 5
        End If



        ds_xml = GenerateDs()
        xml_ZipCode = objIntegraXML.ObtenerXML("CK_CUSTCREAREQ_WS", "ck", nameSpaceUrlZipCode, ds_xml, True)
        clientws.CreateClientPs(xml_ZipCode, 50, Me.ThirdParty.DocumentNumber)
        ' clientws.GetAddressZipCode(xml_ZipCode, 4)
    End Sub


    Private Function GenerateDs() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation



        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If



        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection



        AddParameter("@docnumber", DbType.String, ThirdParty.DocumentNumber, ParameterDirection.Input)
        AddParameter("@docTypeid", DbType.Int32, ThirdParty.DocumentTypeID.ToString(), ParameterDirection.Input)




        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadXMLCreateCustomer"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset



        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset



        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If



        objDatabase = Nothing
    End Function

End Class
