'Autor:             Ing. Sandra Rincón
'Fecha Creacion:    01/03/2004
'Proposito:         Objeto de manejo de la tabla de transacciones (Comprobantes)
'                   
'Modificado por:    
'Fecha Modificado:

Imports System.Xml

Public Class clsTransactionPayroll

#Region "Variables"
    Private mintID As Integer 'ID de la transacción  (Comprobante)

    Private mintTravelAgencyID As Integer 'Identificación de la Agencia
    Private mstrTravelAgencyName As String 'Nombre de la Agencia
    Private mstrName As String 'Nombre o descripción de Comprobante
    Private mstrCode As String 'Código del Comprobante

    Private mstrUdlFileName As String

    Private intBusqueda As Integer
    Private strDocumentNumber As String
    Private DocumentNumberstr As String
    Private strdocumentPayroll As String

    Public xmlrequest As String
    Public daterequest As DateTime
    Public state As Integer
    Public dateresponde As DateTime
    Public jsresponse As String



    Dim ParamDevengados As Collection
    Dim ParamDeduciones As Collection

    Private dsEmployees As DataSet
    Private dsEditionEmployees As DataSet
    Private dsSearchEmployees As DataSet
    Private dsAccruedAndDedution As DataSet
    Private mdsConfgiServicio As DataSet
    Private mdsConfigXmlPayroll As DataSet



    Private mdsDevengados As DataSet
    Private mdsDeduciones As DataSet

    Private mdsValEmpleado As DataSet

    Private mdsNominaEmpleados As DataSet

    Private oParams As Collection

    Public idEmployee As Integer

    Public idNomina As Integer

    Public stridNomina As String

    Public DocumentoEmpleado As String
    Private mdsEncabezadoNomina As DataSet
    Private mdsDetalleNominaDed As DataSet
    Private mdsDetalleNominaDev As DataSet

    Public IDAccruedAndDedution As Integer

    Public OtherType As Integer

    Public idEmpleado As Integer
    Public fechaIni As Date
    Public fechaFin As Date
    Public cantidadDias As Integer
    Public fechaPagoNomina As Date

    Public totaDevengados As Decimal
    Public totalDeduciones As Decimal
    Public totalApagar As Decimal

    Public mes As Integer
    Public anio As Integer
    Public IdPayroll As Integer
    Public cunepayroll As String
    Public IdPayrollByEmployee As Integer

    Public docEdicionEmpleado As Integer




    Public tipodocumento As Integer
    Public numerodocumento As String
    Public primerNombre As String
    Public segundoNombre As String
    Public primerApellido As String
    Public segundoApellido As String
    Public idMunicipio As String
    Public direccion As String
    Public celular As String
    Public correoElectronico As String
    Public idtipocontrato As Integer
    Public idSalarioIntegral As Integer

    Public fechaInicioLabor As Date
    Public Salario As Decimal
    Public IdTipoTrabajador As Integer
    Public IdSubTipoTrabajador As Integer
    Public idFrecuenciaPago As Integer
    Public idAltoRiego As Integer
    Public Cargo As String

    Public IdMetodoPago As Integer
    Public idbanco As Integer
    Public idTipoCuenta As Integer
    Public NumeroCuenta As String

    Private objParameters As Collection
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

    Public Property Employees() As DataSet
        Get
            Return dsEmployees
        End Get
        Set(ByVal Value As DataSet)
            dsEmployees = Value
        End Set
    End Property

    Public Property NominaEmpleados() As DataSet
        Get
            Return mdsNominaEmpleados
        End Get
        Set(ByVal Value As DataSet)
            mdsNominaEmpleados = Value
        End Set
    End Property

    Public Property ConfgiServicio() As DataSet
        Get
            Return mdsConfgiServicio
        End Get
        Set(ByVal Value As DataSet)
            mdsConfgiServicio = Value
        End Set
    End Property

    Public Property ConfigXmlPayroll() As DataSet
        Get
            Return mdsConfigXmlPayroll
        End Get
        Set(ByVal Value As DataSet)
            mdsConfigXmlPayroll = Value
        End Set
    End Property



    Public Property DetalleNominaDed() As DataSet
        Get
            Return mdsDetalleNominaDed
        End Get
        Set(ByVal Value As DataSet)
            mdsDetalleNominaDed = Value
        End Set
    End Property

    Public Property DetalleNominaDev() As DataSet
        Get
            Return mdsDetalleNominaDev
        End Get
        Set(ByVal Value As DataSet)
            mdsDetalleNominaDev = Value
        End Set
    End Property


    Public Property EncabezadoNomina() As DataSet
        Get
            Return mdsEncabezadoNomina
        End Get
        Set(ByVal Value As DataSet)
            mdsEncabezadoNomina = Value
        End Set
    End Property

    Public Property ValEmpleado() As DataSet
        Get
            Return mdsValEmpleado
        End Get
        Set(ByVal Value As DataSet)
            mdsValEmpleado = Value
        End Set
    End Property





    Public Property EditionEmployees() As DataSet
        Get
            Return dsEditionEmployees
        End Get
        Set(ByVal Value As DataSet)
            dsEditionEmployees = Value
        End Set
    End Property

    Public Property AccruedAndDedution() As DataSet
        Get
            Return dsAccruedAndDedution
        End Get
        Set(ByVal Value As DataSet)
            dsAccruedAndDedution = Value
        End Set
    End Property


    Public Property OldSearchEmployees() As DataSet
        Get
            Return dsSearchEmployees
        End Get
        Set(ByVal Value As DataSet)
            dsSearchEmployees = Value
        End Set
    End Property



    Public Property Busqueda() As Integer
        Get
            Return intBusqueda
        End Get
        Set(ByVal value As Integer)
            intBusqueda = value
        End Set
    End Property

    Public Property Devengados() As DataSet
        Get
            Return mdsDevengados
        End Get
        Set(ByVal Value As DataSet)
            mdsDevengados = Value
        End Set
    End Property

    Public Property Deduciones() As DataSet
        Get
            Return mdsDeduciones
        End Get
        Set(ByVal Value As DataSet)
            mdsDeduciones = Value
        End Set
    End Property


    Public Property DocumentNumber() As String
        Get
            Return strDocumentNumber
        End Get
        Set(ByVal Value As String)
            strDocumentNumber = Value
        End Set
    End Property

    Public Property DocumentPayroll() As String
        Get
            Return strdocumentPayroll
        End Get
        Set(ByVal Value As String)
            strdocumentPayroll = Value
        End Set
    End Property


    Public Property DocumentEmployee() As String
        Get
            Return DocumentNumberstr
        End Get
        Set(ByVal Value As String)
            DocumentNumberstr = Value
        End Set
    End Property

    Public Property TravelAgencyID() As Integer
        Get
            Return mintTravelAgencyID
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyID = Value
        End Set
    End Property

    Public Property TravelAgencyName() As String
        Get
            Return mstrTravelAgencyName
        End Get
        Set(ByVal Value As String)
            mstrTravelAgencyName = Value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return mstrName
        End Get
        Set(ByVal Value As String)
            mstrName = Value
        End Set
    End Property

    Public Property Code() As String
        Get
            Return mstrCode
        End Get
        Set(ByVal Value As String)
            mstrCode = Value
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

#Region "Methods"


    Public Function updateCunePayroll() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateStateAndCunePayroll"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        AddParameter("@idpayroll", DbType.Int32, Me.IdPayroll, ParameterDirection.Input)
        AddParameter("@numerodocumento", DbType.String, Me.strdocumentPayroll, ParameterDirection.Input)
        AddParameter("@Cune", DbType.String, Me.cunepayroll, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            'Me.mdsConfigXmlPayroll = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function


    Public Function savelogpayroll() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        Dim XMLDoc As New XmlDocument()

        XMLDoc.LoadXml(xmlrequest)


        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveLogPayroll"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        AddParameter("@xmlrequest", DbType.Xml, Me.xmlrequest, ParameterDirection.Input)
        AddParameter("@daterequest", DbType.DateTime, Me.daterequest, ParameterDirection.Input)
        AddParameter("@state", DbType.Int32, Me.state, ParameterDirection.Input)
        AddParameter("@dateresponse", DbType.DateTime, Me.dateresponde, ParameterDirection.Input)
        AddParameter("@numerodocumento", DbType.String, Me.strdocumentPayroll, ParameterDirection.Input)
        AddParameter("@jsonresponse", DbType.String, Me.jsresponse, ParameterDirection.Input)


        If objDatabase.ExecuteSP(objParameters) Then

            'Me.mdsConfigXmlPayroll = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ListConfigXmlPayroll() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadXmlPayrollByEmployee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        AddParameter("@documentEmployee", DbType.String, Me.DocumentNumberstr, ParameterDirection.Input)
        AddParameter("@documentPayroll", DbType.String, Me.strdocumentPayroll, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Me.mdsConfigXmlPayroll = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ListConfigServicio() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_GetSupplierElectronicPayroll"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then

            Me.mdsConfgiServicio = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function



    Public Function ListTypeDocuments() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_listTypeDocuments"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ListCities() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_listCitiesPayroll"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    Public Function listTypeContract() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_listTypeContract"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function listTypeJobs() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_listTypeJobs"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function


    Public Function listSubTypeJobs() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_listSubTypeJobs"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function listPaymentFrequency() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_listPaymentFrequency"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function listPaymentMethod() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_listMethodPaymentPayroll"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function listAccruedAndDedutions() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_listAccruedAndDedutions"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Me.dsAccruedAndDedution = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function


    Public Function listBanks() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_listBankPayroll"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function


    Public Function listIntegralSalary() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_listIntegralSalaryPayroll"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function


    Public Function listHighRisk() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_listHighRiskPayroll"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function




    Public Function listAccountTypes() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_listAccountTypePayroll"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function


    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsTransaction As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadTransaction"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsTransaction = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsTransaction) Then
            If dsTransaction.Tables(0).Rows.Count <> 0 Then
                objRow = dsTransaction.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.TravelAgencyID = objRow.Item("TravelAgencyID")
                Me.TravelAgencyName = objRow.Item("TravelAgencyName")
                Me.Name = objRow.Item("Name")
                Me.Code = objRow.Item("Code")

                Return True
            Else
                Throw New System.Exception("No existe ese registro en el sistema")
                Return False

            End If
        Else
            Return False
        End If
    End Function

    Public Function Save(ByVal gstrUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@IN_TIPODOCUMENTO", DbType.Int32, Me.tipodocumento, ParameterDirection.Input)
        AddParameter("@IN_DOCUMENTO", DbType.String, numerodocumento, ParameterDirection.Input)
        AddParameter("@IN_PRIMERNOMBRE", DbType.String, primerNombre, ParameterDirection.Input)
        AddParameter("@IN_SEGUNDONOMBRE", DbType.String, segundoNombre, ParameterDirection.Input)
        AddParameter("IN_PRIMERAPELLIDO", DbType.String, primerApellido, ParameterDirection.Input)
        AddParameter("@IN_SEGUNDOAPELLIDO", DbType.String, segundoApellido, ParameterDirection.Input)

        AddParameter("@IN_IDMUNICIPIO", DbType.String, Me.idMunicipio, ParameterDirection.Input)
        AddParameter("@IN_DIRECCION", DbType.String, Me.direccion, ParameterDirection.Input)
        AddParameter("@IN_CELULAR", DbType.String, Me.celular, ParameterDirection.Input)
        AddParameter("@IN_CORREOELECTRONICO", DbType.String, Me.correoElectronico, ParameterDirection.Input)

        AddParameter("@IN_IDTIPOCONTRATO", DbType.Int32, Me.idtipocontrato, ParameterDirection.Input)
        AddParameter("@IN_IDSALARIOINTEGRAL", DbType.Int32, Me.idSalarioIntegral, ParameterDirection.Input)
        AddParameter("@IN_FECHAINICIOLABOR", DbType.DateTime, Me.fechaInicioLabor, ParameterDirection.Input)
        AddParameter("@IN_SALARIO", DbType.Decimal, Salario, ParameterDirection.Input)
        AddParameter("@IN_IDTIPOTRABAJARO", DbType.String, Me.IdTipoTrabajador, ParameterDirection.Input)
        AddParameter("@IN_IDSUBTIPOTRABAJADOR", DbType.Int32, Me.IdSubTipoTrabajador, ParameterDirection.Input)

        AddParameter("@IN_IDFRECUENCIA", DbType.Int32, Me.idFrecuenciaPago, ParameterDirection.Input)
        AddParameter("@IN_IDALTORIESGO", DbType.Int32, Me.idAltoRiego, ParameterDirection.Input)
        AddParameter("@IN_CARGO", DbType.String, Me.Cargo, ParameterDirection.Input)
        AddParameter("@IN_IDBANCO", DbType.Int32, Me.idbanco, ParameterDirection.Input)
        AddParameter("@IN_IDMETODOPAGO", DbType.Int32, Me.IdMetodoPago, ParameterDirection.Input)
        AddParameter("@IN_IDTIPOCUENTA", DbType.Int32, Me.idTipoCuenta, ParameterDirection.Input)
        AddParameter("@IN_NUMEROCUENTA", DbType.String, Me.NumeroCuenta, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_SavePayrollEmployee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else

            Return True
        End If

        objDatabase = Nothing
        objAuditoria = Nothing
    End Function

    Public Function Update(ByVal gstrUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@IN_TIPODOCUMENTO", DbType.Int32, Me.tipodocumento, ParameterDirection.Input)
        AddParameter("@IN_DOCUMENTO", DbType.String, numerodocumento, ParameterDirection.Input)
        AddParameter("@IN_PRIMERNOMBRE", DbType.String, primerNombre, ParameterDirection.Input)
        AddParameter("@IN_SEGUNDONOMBRE", DbType.String, segundoNombre, ParameterDirection.Input)
        AddParameter("IN_PRIMERAPELLIDO", DbType.String, primerApellido, ParameterDirection.Input)
        AddParameter("@IN_SEGUNDOAPELLIDO", DbType.String, segundoApellido, ParameterDirection.Input)

        AddParameter("@IN_IDMUNICIPIO", DbType.Int32, Me.idMunicipio, ParameterDirection.Input)
        AddParameter("@IN_DIRECCION", DbType.String, Me.direccion, ParameterDirection.Input)
        AddParameter("@IN_CELULAR", DbType.String, Me.celular, ParameterDirection.Input)
        AddParameter("@IN_CORREOELECTRONICO", DbType.String, Me.correoElectronico, ParameterDirection.Input)

        AddParameter("@IN_IDTIPOCONTRATO", DbType.Int32, Me.idtipocontrato, ParameterDirection.Input)
        AddParameter("@IN_IDSALARIOINTEGRAL", DbType.Int32, Me.idSalarioIntegral, ParameterDirection.Input)
        AddParameter("@IN_FECHAINICIOLABOR", DbType.DateTime, Me.fechaInicioLabor, ParameterDirection.Input)
        AddParameter("@IN_SALARIO", DbType.Decimal, Salario, ParameterDirection.Input)
        AddParameter("@IN_IDTIPOTRABAJARO", DbType.String, Me.IdTipoTrabajador, ParameterDirection.Input)
        AddParameter("@IN_IDSUBTIPOTRABAJADOR", DbType.Int32, Me.IdSubTipoTrabajador, ParameterDirection.Input)

        AddParameter("@IN_IDFRECUENCIA", DbType.Int32, Me.idFrecuenciaPago, ParameterDirection.Input)
        AddParameter("@IN_IDALTORIESGO", DbType.Int32, Me.idAltoRiego, ParameterDirection.Input)
        AddParameter("@IN_CARGO", DbType.String, Me.Cargo, ParameterDirection.Input)
        AddParameter("@IN_IDBANCO", DbType.Int32, Me.idbanco, ParameterDirection.Input)
        AddParameter("@IN_IDMETODOPAGO", DbType.Int32, Me.IdMetodoPago, ParameterDirection.Input)
        AddParameter("@IN_IDTIPOCUENTA", DbType.Int32, Me.idTipoCuenta, ParameterDirection.Input)
        AddParameter("@IN_NUMEROCUENTA", DbType.String, Me.NumeroCuenta, ParameterDirection.Input)
        AddParameter("@IN_IDEMPLOYEE", DbType.Int32, Me.idEmployee, ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_UpdatePayrollEmployee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else

            Return True
        End If

        objDatabase = Nothing
        objAuditoria = Nothing
    End Function


    Public Function UpdateAccruedAndDedution(ByVal gstrUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@IN_ID", DbType.Int32, Me.IDAccruedAndDedution, ParameterDirection.Input)
        AddParameter("@IN_TYPE", DbType.Int32, 2, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_UpdateAccruedAndDedution"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else

            Return True
        End If

        objDatabase = Nothing
        objAuditoria = Nothing
    End Function


    Public Function UpdateAllAccruedAndDedution(ByVal gstrUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@IN_ID", DbType.Int32, 0, ParameterDirection.Input)
        AddParameter("@IN_TYPE", DbType.Int32, 1, ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_UpdateAccruedAndDedution"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else

            Return True
        End If

        objDatabase = Nothing
        objAuditoria = Nothing
    End Function



    Public Function Delete(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_DeleteTransaction"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else
            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)


            objAuditoria.DocumentValue = Me.ID
            objAuditoria.TypeCode = 44
            objAuditoria.User = strUsuario

            objAuditoria.Save()
            Return True
        End If

        objDatabase = Nothing
        objAuditoria = Nothing
    End Function

    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function



    Public Function SearchEmployees()

        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_BuscaEmpleados"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intBusca", DbType.Int32, Me.Busqueda, ParameterDirection.Input)
        If (Me.Busqueda = 1) Then
            AddParameter("@strDocumentNumber", DbType.String, 0, ParameterDirection.Input)
        Else
            AddParameter("@strDocumentNumber", DbType.String, Me.DocumentNumber, ParameterDirection.Input)
        End If


        If objDatabase.ExecuteSP(objParameters) Then

            Me.dsEmployees = objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

        End If

    End Function


    Public Function SearchOldEmployees()

        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_BuscaEmpleados"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intBusca", DbType.Int32, Me.Busqueda, ParameterDirection.Input)
        AddParameter("@strDocumentNumber", DbType.String, Me.strDocumentNumber, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Me.dsSearchEmployees = objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

        End If

    End Function


    Public Function DataEmployees()

        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_BuscaEmpleados"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intBusca", DbType.Int32, Me.Busqueda, ParameterDirection.Input)
        AddParameter("@strDocumentNumber", DbType.String, Me.DocumentNumber, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Me.dsEditionEmployees = objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

        End If

    End Function


    Public Function valEmployees()

        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_BuscaEmpleados"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intBusca", DbType.Int32, Me.Busqueda, ParameterDirection.Input)
        AddParameter("@strDocumentNumber", DbType.String, Me.DocumentNumber, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Me.mdsValEmpleado = objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

        End If

    End Function


    Public Function DataNominaEmpleado()

        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListEdicionNomina"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intBusca", DbType.Int32, Me.Busqueda, ParameterDirection.Input)
        AddParameter("@stridnomina", DbType.String, Me.stridNomina, ParameterDirection.Input)
        AddParameter("@documentoEmpleado", DbType.String, Me.DocumentoEmpleado, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Me.mdsEncabezadoNomina = objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

        End If

    End Function


    Public Function DataNominaDeduciones()

        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListEdicionNomina"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intBusca", DbType.Int32, Me.Busqueda, ParameterDirection.Input)
        AddParameter("@stridnomina", DbType.String, Me.stridNomina, ParameterDirection.Input)
        AddParameter("@documentoEmpleado", DbType.String, Me.DocumentoEmpleado, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Me.mdsDetalleNominaDed = objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

        End If

    End Function

    Public Function DataNominaDevengados()

        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListEdicionNomina"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intBusca", DbType.Int32, Me.Busqueda, ParameterDirection.Input)
        AddParameter("@stridnomina", DbType.String, Me.stridNomina, ParameterDirection.Input)
        AddParameter("@documentoEmpleado", DbType.String, Me.DocumentoEmpleado, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Me.mdsDetalleNominaDev = objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

        End If

    End Function


    Private Function AddTxParameterSptx(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As Object, ByVal size As Integer, ByVal Direction As Data.ParameterDirection)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Value = Value
        oParam.Direction = Direction
        oParams.Add(oParam)

    End Function


    Private Function CreateParamDevengados(ByVal idpayrolbyEmp As Integer, ByVal id As Integer, ByVal varlor As Decimal, ByVal horaini As String, ByVal horafini As String, fechaini As String, fechafin As String, dias As String, porcentaje As String, concepto As String) As Collection

        oParams = New Collection
        AddTxParameterSptx("@idPayrollByEmployee", SqlDbType.Int, idpayrolbyEmp, 4, ParameterDirection.Input)
        AddTxParameterSptx("@idConcept", SqlDbType.Int, id, 4, ParameterDirection.Input)
        AddTxParameterSptx("@valor", SqlDbType.Decimal, varlor, 4, ParameterDirection.Input)
        AddTxParameterSptx("@horaIni", SqlDbType.NVarChar, horaini, 4, ParameterDirection.Input)
        AddTxParameterSptx("@horaFin", SqlDbType.NVarChar, horafini, 4, ParameterDirection.Input)
        AddTxParameterSptx("@hechaIni", SqlDbType.NVarChar, fechaini, 4, ParameterDirection.Input)
        AddTxParameterSptx("@hechaFin", SqlDbType.NVarChar, fechafin, 4, ParameterDirection.Input)
        AddTxParameterSptx("@dias", SqlDbType.NVarChar, dias, 4, ParameterDirection.Input)
        AddTxParameterSptx("@horcentaje", SqlDbType.NVarChar, porcentaje, 4, ParameterDirection.Input)
        AddTxParameterSptx("@concepto", SqlDbType.NVarChar, concepto, 4, ParameterDirection.Input)

        Return oParams
    End Function

    Private Function CreateParamDeduciones(ByVal idpayrolbyEmp As Integer, ByVal id As Integer, ByVal varlor As Decimal, ByVal horaini As String, ByVal horafini As String, fechaini As String, fechafin As String, dias As String, porcentaje As String, concepto As String) As Collection

        oParams = New Collection
        AddTxParameterSptx("@idPayrollByEmployee", SqlDbType.Int, idpayrolbyEmp, 4, ParameterDirection.Input)
        AddTxParameterSptx("@idConcept", SqlDbType.Int, id, 4, ParameterDirection.Input)
        AddTxParameterSptx("@valor", SqlDbType.Decimal, varlor, 4, ParameterDirection.Input)
        AddTxParameterSptx("@horaIni", SqlDbType.NVarChar, horaini, 4, ParameterDirection.Input)
        AddTxParameterSptx("@horaFin", SqlDbType.NVarChar, horafini, 4, ParameterDirection.Input)
        AddTxParameterSptx("@hechaIni", SqlDbType.NVarChar, fechaini, 4, ParameterDirection.Input)
        AddTxParameterSptx("@hechaFin", SqlDbType.NVarChar, fechafin, 4, ParameterDirection.Input)
        AddTxParameterSptx("@dias", SqlDbType.NVarChar, dias, 4, ParameterDirection.Input)
        AddTxParameterSptx("@horcentaje", SqlDbType.NVarChar, porcentaje, 4, ParameterDirection.Input)
        AddTxParameterSptx("@concepto", SqlDbType.NVarChar, concepto, 4, ParameterDirection.Input)

        Return oParams
    End Function

    Public Sub InsertPayroll()
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        'Dim intTables As Integer
        objParameters = New Collection
        objDatabase.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & mstrUdlFileName
        objDatabase.SPName = "sp_InsertPayroll"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset


        AddParameter("@id", DbType.Int32, 0, ParameterDirection.InputOutput)
        AddParameter("@mes", DbType.Int64, Me.mes, ParameterDirection.Input)
        AddParameter("@anio", DbType.Int64, Me.anio, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            Me.IdPayroll = objParameters.Item(1).Value

        End If
    End Sub

    Public Sub InsertDevengadosDetails()



        Dim rowDevengados As DataRow
        For Each rowDevengados In mdsDevengados.Tables("Devengados").Rows
            Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & mstrUdlFileName
            objParameters = New Collection
            objDatabase.SPName = "sp_InsertPayrollByEmployeeDetail"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            AddParameter("@idPayrollByEmployee", DbType.Int32, Me.IdPayrollByEmployee, ParameterDirection.Input)
            AddParameter("@idConcept", DbType.Int32, rowDevengados.Item("id"), ParameterDirection.Input)
            AddParameter("@valor", DbType.Decimal, rowDevengados.Item("Valor"), ParameterDirection.Input)
            AddParameter("@horaIni", DbType.String, rowDevengados.Item("HoraIni"), ParameterDirection.Input)
            AddParameter("@horaFin", DbType.String, rowDevengados.Item("HoraFin"), ParameterDirection.Input)
            AddParameter("@fechaIni", DbType.String, rowDevengados.Item("FechaIni"), ParameterDirection.Input)
            AddParameter("@fechaFin", DbType.String, rowDevengados.Item("FehaFin"), ParameterDirection.Input)
            AddParameter("@dias", DbType.String, rowDevengados.Item("Cantidad"), ParameterDirection.Input)
            AddParameter("@porcentaje", DbType.String, rowDevengados.Item("Porcentaje"), ParameterDirection.Input)
            AddParameter("@concepto", DbType.String, rowDevengados.Item("Concepto"), ParameterDirection.Input)
            If objDatabase.ExecuteSP(objParameters) Then
                'Me.IdPayrollByEmployee = objParameters.Item(1).Value
            End If

        Next
    End Sub

    Public Sub InsertDeducionesDetails()

        Dim rowDeduciones As DataRow
        For Each rowDeduciones In mdsDeduciones.Tables("Deduciones").Rows
            Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & mstrUdlFileName
            objParameters = New Collection
            objDatabase.SPName = "sp_InsertPayrollByEmployeeDetail"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            AddParameter("@idPayrollByEmployee", DbType.Int32, Me.IdPayrollByEmployee, ParameterDirection.Input)
            AddParameter("@idConcept", DbType.Int32, rowDeduciones.Item("id"), ParameterDirection.Input)
            AddParameter("@valor", DbType.Decimal, rowDeduciones.Item("Valor"), ParameterDirection.Input)
            AddParameter("@horaIni", DbType.String, rowDeduciones.Item("HoraIni"), ParameterDirection.Input)
            AddParameter("@horaFin", DbType.String, rowDeduciones.Item("HoraFin"), ParameterDirection.Input)
            AddParameter("@fechaIni", DbType.String, rowDeduciones.Item("FechaIni"), ParameterDirection.Input)
            AddParameter("@fechaFin", DbType.String, rowDeduciones.Item("FehaFin"), ParameterDirection.Input)
            AddParameter("@dias", DbType.String, rowDeduciones.Item("Cantidad"), ParameterDirection.Input)
            AddParameter("@porcentaje", DbType.String, rowDeduciones.Item("Porcentaje"), ParameterDirection.Input)
            AddParameter("@concepto", DbType.String, rowDeduciones.Item("Concepto"), ParameterDirection.Input)
            If objDatabase.ExecuteSP(objParameters) Then
                'Me.IdPayrollByEmployee = objParameters.Item(1).Value
            End If

        Next

    End Sub


    Public Function SaveNomina(ByVal gstrUsuario As String) As String

        Call InsertPayroll()
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        'Dim intTables As Integer
        objParameters = New Collection
        objDatabase.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & mstrUdlFileName

        objDatabase.SPName = "sp_InsertPayrollByEmployee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@Id", DbType.Int32, 0, ParameterDirection.InputOutput)
        AddParameter("@idPayroll", DbType.Int32, Me.IdPayroll, ParameterDirection.Input)
        AddParameter("@idEmpleado", DbType.Int32, Me.idEmpleado, ParameterDirection.Input)
        AddParameter("@fechaIni", DbType.Date, Me.fechaIni, ParameterDirection.Input)
        AddParameter("@fechaFin", DbType.Date, Me.fechaFin, ParameterDirection.Input)
        AddParameter("@cantidadDias", DbType.String, Me.cantidadDias, ParameterDirection.Input)
        AddParameter("@fechaPago", DbType.Date, Me.fechaPagoNomina, ParameterDirection.Input)
        AddParameter("@totalDevengados", DbType.Decimal, Me.totaDevengados, ParameterDirection.Input)
        AddParameter("@totalDeduciones", DbType.Decimal, Me.totalDeduciones, ParameterDirection.Input)
        AddParameter("@TotalApagar", DbType.Decimal, Me.totalApagar, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            Me.IdPayrollByEmployee = objParameters.Item(1).Value


        End If
        Call InsertDevengadosDetails()
        Call InsertDeducionesDetails()


    End Function


    Public Function SaveNovedadNomina(ByVal gstrUsuario As String) As String

        Call InsertPayroll()
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        'Dim intTables As Integer
        objParameters = New Collection
        objDatabase.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & mstrUdlFileName

        objDatabase.SPName = "sp_InsertNovePayrollByEmployee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@Id", DbType.Int32, 0, ParameterDirection.InputOutput)
        AddParameter("@idPayroll", DbType.Int32, Me.IdPayroll, ParameterDirection.Input)
        AddParameter("@idPayrollByEmployeeParent", DbType.Int32, Me.IdPayrollByEmployee, ParameterDirection.Input)
        AddParameter("@idEmpleado", DbType.Int32, Me.idEmpleado, ParameterDirection.Input)
        AddParameter("@fechaIni", DbType.Date, Me.fechaIni, ParameterDirection.Input)
        AddParameter("@fechaFin", DbType.Date, Me.fechaFin, ParameterDirection.Input)
        AddParameter("@cantidadDias", DbType.String, Me.cantidadDias, ParameterDirection.Input)
        AddParameter("@fechaPago", DbType.Date, Me.fechaPagoNomina, ParameterDirection.Input)
        AddParameter("@totalDevengados", DbType.Decimal, Me.totaDevengados, ParameterDirection.Input)
        AddParameter("@totalDeduciones", DbType.Decimal, Me.totalDeduciones, ParameterDirection.Input)
        AddParameter("@TotalApagar", DbType.Decimal, Me.totalApagar, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            Me.IdPayrollByEmployee = objParameters.Item(1).Value


        End If
        Call InsertDevengadosDetails()
        Call InsertDeducionesDetails()


    End Function



    Public Function UpdateNomina(ByVal gstrUsuario As String) As String


        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        'Dim intTables As Integer
        objParameters = New Collection
        objDatabase.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & mstrUdlFileName

        objDatabase.SPName = "sp_UpdatePayrollByEmployee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@id", DbType.Int32, 0, ParameterDirection.InputOutput)
        AddParameter("@idPayroll", DbType.Int32, Me.idNomina, ParameterDirection.Input)
        AddParameter("@DocEmpleado", DbType.String, Me.docEdicionEmpleado, ParameterDirection.Input)
        AddParameter("@fechaIni", DbType.Date, Me.fechaIni, ParameterDirection.Input)
        AddParameter("@fechaFin", DbType.Date, Me.fechaFin, ParameterDirection.Input)
        AddParameter("@cantidadDias", DbType.String, Me.cantidadDias, ParameterDirection.Input)
        AddParameter("@fechaPago", DbType.Date, Me.fechaPagoNomina, ParameterDirection.Input)
        AddParameter("@totalDevengados", DbType.Decimal, Me.totaDevengados, ParameterDirection.Input)
        AddParameter("@totalDeduciones", DbType.Decimal, Me.totalDeduciones, ParameterDirection.Input)
        AddParameter("@TotalApagar", DbType.Decimal, Me.totalApagar, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            Me.IdPayrollByEmployee = objParameters.Item(1).Value


        End If
        Call InsertDevengadosDetails()
        Call InsertDeducionesDetails()


    End Function




    Public Function SearchNominaEmpleados()

        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_listPayrollByEmployee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intBusca", DbType.Int32, Me.Busqueda, ParameterDirection.Input)
        If (Me.Busqueda = 1) Or (Me.Busqueda = 2) Then
            AddParameter("@strDocumentNumber", DbType.String, 0, ParameterDirection.Input)
        Else
            AddParameter("@strDocumentNumber", DbType.String, Me.DocumentNumber, ParameterDirection.Input)
        End If


        'AddParameter("@intAgencyBranchID", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Me.mdsNominaEmpleados = objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

        End If

    End Function


    Public Function SearchNovedadNominaEmpleados()

        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_listNovePayrollByEmployee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@idEmployee", DbType.Int32, Me.idEmployee, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Me.mdsNominaEmpleados = objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

        End If

    End Function


    Public Function CreateDeducionesDataset() As DataSet
        Dim dsConcepts
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsConcepts = New DataSet
        dtDataTable = New DataTable("DeducionesDetails")

        dcDataColumn = New DataColumn("Id", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Descripcion", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Valor", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("HoraIni", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("HoraFin", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FechaIni", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FehaFin", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Dias", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Porcentaje", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Concepto", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsConcepts.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing
        Return dsConcepts
    End Function


    Public Function CreateDevengadosDataset() As DataSet
        Dim dsConcepts
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsConcepts = New DataSet
        dtDataTable = New DataTable("DevengadosDetails")

        dcDataColumn = New DataColumn("Id", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Descripcion", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Valor", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("HoraIni", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("HoraFin", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FechaIni", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FehaFin", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Dias", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Porcentaje", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Concepto", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsConcepts.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing
        Return dsConcepts
    End Function


    Public Function CreateDeduciones() As DataSet
        Dim dsConcepts
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsConcepts = New DataSet
        dtDataTable = New DataTable("Deduciones")

        dcDataColumn = New DataColumn("Descripcion", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Valor", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("HoraIni", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("HoraFin", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FechaIni", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FehaFin", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Cantidad", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Porcentaje", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Concepto", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Id", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsConcepts.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing
        Return dsConcepts
    End Function


    Public Function CreateDevengados() As DataSet
        Dim dsConcepts
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        dsConcepts = New DataSet
        dtDataTable = New DataTable("Devengados")

        dcDataColumn = New DataColumn("Descripcion", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Valor", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("HoraIni", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("HoraFin", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FechaIni", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FehaFin", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Cantidad", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Porcentaje", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Concepto", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Id", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dsConcepts.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing
        Return dsConcepts
    End Function

#End Region

End Class
