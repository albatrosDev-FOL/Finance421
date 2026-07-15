Imports DB_Component_V2

'Author:          Ing. Daniel Torres
'Creation Date:   26/02/2004
'Purpose:         Clases que guarda toda la información del cliente
'Modified By:     Sandra Rincón
'Update Date:     07/09/2004

Public Class clsSuppliers

#Region "Variables"
    Private mintID As Integer 'Consecutivo de cliente
    Private mdsTravelAgencyBranches As DataSet 'Sucursales asociadas al Proveedor 
    Private mintThirdPartyID As Integer 'Identificación del tercero
    Private mobjThirdParty As ThirdParties.clsThirdParties
    Private mblnTicketStock As Boolean  'Controla Stock de Tiquetes
    Private mblnVoucherStock As Boolean 'controla Stock de Vouchers
    Private mblnReportsInternationalTicketsToBSP As Boolean 'Reporta al BSP Internacional
    Private mblnReportsNationalTicketsToBSP As Boolean  'Reporta al BSP Nacional
    Private mblnVouchersInToReport As Boolean  'Incluir Vouchers en el reporte
    Private mblnhandledTqtbyPNR As Boolean  'Incluir tiquetes por PNR
    Private mstrAmadeusIataCode As String 'Código del Proveedor en Amadeus
    Private mstrAcronym As String 'Sigla del Proveedor

    Private mstrMessageError As String 'Message de error
    Private mstrUdlFileName As String 'Archivo donde se encuentra la ruta de la base de datos
    Private objParameters As Collection
    Private objParametersRegistriesDetails As Collection

    Private mstrNaturaleza As String
    Private mintActividad As Integer
    Private mstrActividad As String
    Private suptype_ As Integer
    Private HandledSupportDoc_ As Boolean
    Private HandledResidente_ As Boolean
    Private idCM_ As String
    Private typeCM_ As Integer
    Private dateCM_ As DateTime

#End Region

#Region "Properties"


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

    Public Property TravelAgencyBranches() As DataSet
        Get
            Return mdsTravelAgencyBranches
        End Get
        Set(ByVal Value As DataSet)
            mdsTravelAgencyBranches = Value
        End Set
    End Property 'Sucursal a la que pertenece

    Public Property ThirdPartyID() As Integer
        Get
            Return mintThirdPartyID
        End Get
        Set(ByVal Value As Integer)
            mintThirdPartyID = Value
        End Set
    End Property

    Public Property TicketStock() As Boolean
        Get
            Return mblnTicketStock
        End Get
        Set(ByVal Value As Boolean)
            mblnTicketStock = Value
        End Set
    End Property

    Public Property VoucherStock() As Boolean
        Get
            Return mblnVoucherStock
        End Get
        Set(ByVal Value As Boolean)
            mblnVoucherStock = Value
        End Set
    End Property

    Public Property ReportsInternationalTicketsToBSP() As Boolean
        Get
            Return mblnReportsInternationalTicketsToBSP
        End Get
        Set(ByVal Value As Boolean)
            mblnReportsInternationalTicketsToBSP = Value
        End Set
    End Property

    Public Property ReportsNationalTicketsToBSP() As Boolean
        Get
            Return mblnReportsNationalTicketsToBSP
        End Get
        Set(ByVal Value As Boolean)
            mblnReportsNationalTicketsToBSP = Value
        End Set
    End Property

    Public Property VouchersInToReport() As Boolean
        Get
            Return mblnVouchersInToReport
        End Get
        Set(ByVal Value As Boolean)
            mblnVouchersInToReport = Value
        End Set
    End Property

    Public Property AmadeusIataCode() As String
        Get
            Return mstrAmadeusIataCode
        End Get
        Set(ByVal Value As String)
            mstrAmadeusIataCode = Value
        End Set
    End Property

    Public Property Acronym() As String
        Get
            Return mstrAcronym
        End Get
        Set(ByVal Value As String)
            mstrAcronym = Value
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

    Public Property Suptype As Integer
        Get
            Return suptype_
        End Get
        Set(value As Integer)
            suptype_ = value
        End Set
    End Property

    Public Property HandledSupportDoc As Boolean
        Get
            Return HandledSupportDoc_
        End Get
        Set(value As Boolean)
            HandledSupportDoc_ = value
        End Set
    End Property

    Public Property HandledResidente As Boolean
        Get
            Return HandledResidente_
        End Get
        Set(value As Boolean)
            HandledResidente_ = value
        End Set
    End Property

    Public Property IdCM As String
        Get
            Return idCM_
        End Get
        Set(value As String)
            idCM_ = value
        End Set
    End Property

    Public Property TypeCM As Integer
        Get
            Return typeCM_
        End Get
        Set(value As Integer)
            typeCM_ = value
        End Set
    End Property

    Public Property DateCM As DateTime
        Get
            Return dateCM_
        End Get
        Set(value As DateTime)
            dateCM_ = value
        End Set
    End Property

    Public Property handledTqtbyPNR As Boolean
        Get
            Return mblnhandledTqtbyPNR
        End Get
        Set(value As Boolean)
            mblnhandledTqtbyPNR = value
        End Set
    End Property
#End Region

#Region "Methods"

    Public Function ListSubSupplier() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@SupplierID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListSubSupplier"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function


    Public Overloads Function List() As DataSet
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
        objDatabase.SPName = "sp_ListSuppliers"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Lista los clientes

    Public Overloads Function List(ByVal intProductId As Integer) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection


        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mobjThirdParty.TravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intProductId", DbType.Int32, intProductId, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListSuppliersFromProduct"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Lista los clientes
    Public Overloads Function ListtoFilesFromCustomer(ByVal intProductId As Integer) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection


        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mobjThirdParty.TravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intProductId", DbType.Int32, intProductId, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListSuppliersFromProducttoFilesFromCustomer"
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
        Dim dsSupplier As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadSupplier"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) = True Then
            dsSupplier = objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsSupplier) Then
            If dsSupplier.Tables(0).Rows.Count > 0 Then
                objRow = dsSupplier.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.ThirdPartyID = objRow.Item("ThirdPartyID")

                Me.Actividad = objRow.Item("ActividadEconomica")
                Me.sActividad = objRow.Item("CodigoEc")
                Me.Naturaleza = objRow.Item("Naturaleza")

                If Not IsDBNull(objRow.Item("typeid")) Then Me.suptype_ = Integer.Parse(objRow.Item("typeid").ToString)
                If Not IsDBNull(objRow.Item("TipContMan")) Then Me.typeCM_ = Integer.Parse(objRow.Item("TipContMan").ToString)
                If Not IsDBNull(objRow.Item("Idcm")) Then Me.idCM_ = objRow.Item("Idcm")
                If Not IsDBNull(objRow.Item("dateCM")) Then Me.dateCM_ = objRow.Item("dateCM").ToString

                If Not IsDBNull(objRow.Item("Acronym")) Then Me.Acronym = objRow.Item("Acronym")
                If Not IsDBNull(objRow.Item("AmadeusIataCode")) Then Me.AmadeusIataCode = objRow.Item("AmadeusIataCode")
                Me.ReportsInternationalTicketsToBSP = objRow.Item("ReportsInternationalTicketsToBSP")
                Me.ReportsNationalTicketsToBSP = objRow.Item("ReportsNationalTicketsToBSP")
                Me.TicketStock = objRow.Item("TicketStock")
                Me.VoucherStock = objRow.Item("VaucherStock")
                Me.VouchersInToReport = objRow.Item("VauchersInToReport")
                Me.handledTqtbyPNR = objRow.Item("HandledTQTByPNR")
                If Not IsDBNull(objRow.Item("FirstName")) Then Me.ThirdParty.FirstName = objRow.Item("FirstName")
                If Not IsDBNull(objRow.Item("LastName")) Then Me.ThirdParty.LastName = objRow.Item("LastName")
                If Not IsDBNull(objRow.Item("Address")) Then Me.ThirdParty.Address = objRow.Item("Address")
                Me.ThirdParty.CountryID = objRow.Item("CountryID")
                Me.ThirdParty.CityIataCode = objRow.Item("CityIataCode")
                Me.ThirdParty.DocumentNumber = objRow.Item("DocumentNumber")
                Me.ThirdParty.DocumentTypeID = objRow.Item("DocumentTypeID")
                If Not IsDBNull(objRow.Item("Email")) Then Me.ThirdParty.Email = objRow.Item("Email")
                If Not IsDBNull(objRow.Item("FaxNumber")) Then Me.ThirdParty.FaxNumber = objRow.Item("FaxNumber")
                If Not IsDBNull(objRow.Item("MobilePhoneNumber")) Then Me.ThirdParty.MobilePhoneNumber = objRow.Item("MobilePhoneNumber")
                If Not IsDBNull(objRow.Item("PhoneNumber")) Then Me.ThirdParty.PhoneNumber = objRow.Item("PhoneNumber")
                If Not IsDBNull(objRow.Item("VerificationDigit")) Then Me.ThirdParty.MstrDigitVerification1 = objRow.Item("VerificationDigit")
                If Not IsDBNull(objRow.Item("POBox")) Then Me.ThirdParty.POBox = objRow.Item("POBox")
                Me.ThirdParty.TaxPayerTypeID = objRow.Item("TaxPayerTypeID")
                If Not IsDBNull(objRow.Item("CodeDANE")) Then Me.ThirdParty.CodeDANE = objRow.Item("CodeDANE")
                If Not IsDBNull(objRow.Item("HandledSupportDoc")) Then
                    Me.HandledSupportDoc = objRow.Item("HandledSupportDoc")
                    HandledSupportDoc_ = objRow.Item("HandledSupportDoc")
                End If
                If Not IsDBNull(objRow.Item("HandledResidente")) Then
                    Me.HandledResidente = objRow.Item("HandledResidente")
                    HandledResidente_ = objRow.Item("HandledResidente")
                End If

                Me.ThirdParty.ID = objRow.Item("ThirdPartyID")

                Me.TravelAgencyBranches = New DataSet
                Me.TravelAgencyBranches = dsSupplier
                Me.TravelAgencyBranches.Tables.RemoveAt(0)


                Return True
            Else
                Throw New System.Exception("No esta creado el proveedor")
                Return False
            End If
        Else
            Throw New System.Exception("No esta creado el proveedor")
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
                AddParameter_PTX("@intTicketStock", System.Data.SqlDbType.Bit, mblnTicketStock, ParameterDirection.Input, 1)
                AddParameter_PTX("@intVaucherStock", System.Data.SqlDbType.Bit, mblnVoucherStock, ParameterDirection.Input, 1)
                AddParameter_PTX("@intReportsInternationalTicketsToBSP", System.Data.SqlDbType.Bit, mblnReportsInternationalTicketsToBSP, ParameterDirection.Input, 1)
                AddParameter_PTX("@ReportsNationalTicketsToBSP", System.Data.SqlDbType.Bit, mblnReportsNationalTicketsToBSP, ParameterDirection.Input, 1)
                AddParameter_PTX("@intVauchersInToReport", System.Data.SqlDbType.Bit, mblnVouchersInToReport, ParameterDirection.Input, 1)
                AddParameter_PTX("@strAmadeusIataCode", System.Data.SqlDbType.VarChar, mstrAmadeusIataCode, ParameterDirection.Input, 3)
                AddParameter_PTX("@strAcronym", System.Data.SqlDbType.VarChar, mstrAcronym, ParameterDirection.Input, 3)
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
                AddParameter_PTX("@intTaxPayerTypeID", System.Data.SqlDbType.Int, mobjThirdParty.TaxPayerTypeID, ParameterDirection.Input, 4)
                AddParameter_PTX("@strCodeDANE", System.Data.SqlDbType.VarChar, mobjThirdParty.CodeDANE, ParameterDirection.Input, 50)
                AddParameter_PTX("@verificationDig", System.Data.SqlDbType.Int, mobjThirdParty.MstrDigitVerification1, ParameterDirection.Input, 4)
                AddParameter_PTX("@intActividad", System.Data.SqlDbType.Int, mintActividad, ParameterDirection.Input, 4)
                AddParameter_PTX("@strNaturaleza", System.Data.SqlDbType.VarChar, mstrNaturaleza, ParameterDirection.Input, 100)

                AddParameter_PTX("@typeSupplier", System.Data.SqlDbType.Int, suptype_, ParameterDirection.Input, 4)
                If (Not String.IsNullOrEmpty(idCM_)) Then
                    AddParameter_PTX("@idCM", System.Data.SqlDbType.VarChar, idCM_, ParameterDirection.Input, 100)
                End If
                If (Not typeCM_ = 0) Then
                    AddParameter_PTX("@typeCM", System.Data.SqlDbType.Int, typeCM_, ParameterDirection.Input, 4)
                End If

                AddParameter_PTX("@handledSupDoc", System.Data.SqlDbType.Bit, HandledSupportDoc_, ParameterDirection.Input, 4)
                AddParameter_PTX("@handledResidente", System.Data.SqlDbType.Bit, HandledResidente_, ParameterDirection.Input, 4)
                AddParameter_PTX("@HandledTQTByPNR", System.Data.SqlDbType.Bit, handledTqtbyPNR, ParameterDirection.Input, 4)

                If (Not String.IsNullOrEmpty(idCM_)) Then
                    AddParameter_PTX("@dateCM", System.Data.SqlDbType.DateTime, dateCM_, ParameterDirection.Input, 100)
                End If



                AddParameter_PTX("@intMaxID", System.Data.SqlDbType.Int, 0, ParameterDirection.InputOutput, 4)
                AddParameter_PTX("@intTransaction", System.Data.SqlDbType.Int, "0", ParameterDirection.InputOutput, 4)

                objDatabase.InsertParameters = objParameters
                objDatabase.SPName = "sp_SaveSupplier"
                objDatabase.ExecuteSP_Tx(objParameters, False)

                objAuditoria = New LogAuditoria.clsLog

                objParameter = objParameters.Item(objParameters.Count - 1)
                intMaxID = objParameter.Value
                objParameter = objParameters.Item(objParameters.Count)

                If objParameter.Value = 1 Then
                    objAuditoria.DocumentValue = Me.ThirdParty.DocumentNumber
                    objAuditoria.TypeCode = 85
                    objAuditoria.User = strUsuario

                Else
                    objAuditoria.DocumentValue = Me.ThirdParty.DocumentNumber
                    objAuditoria.TypeCode = 84
                    objAuditoria.User = strUsuario
                End If

                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.Save()

                objAuditoria = Nothing

                If mintThirdPartyID > 0 Then
                    objParameters = Nothing

                    objParameters = New Collection

                    AddParameter_PTX("@intSupplierID", System.Data.SqlDbType.Int, Me.ID, ParameterDirection.Input, 4)

                    objDatabase.InsertParameters = objParameters
                    objDatabase.SPName = "sp_DeleteSupplierTravelAgencyBranches"
                    objDatabase.ExecuteSP_Tx(objParameters, False)

                End If

                ColParametersRegistryDetails = CreateRegistryDetailsParams()

                Call mUpdateDataSet(intMaxID)

                objDatabase.InsertParameters = ColParametersRegistryDetails
                objDatabase.InsertSpName_Tx = "sp_InsertSupplierTravelAgencyBranches"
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
    End Function 'Graba la información del cliente

    Public Function ListSupplierPayment() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection


        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mobjThirdParty.TravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intSupplierID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListSupplierPaymentSlope"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function LoadIataCode() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strIataCode", DbType.String, mstrAmadeusIataCode, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadSupplierIataCode"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then

            If objDatabase.Dataset.Tables(0).Rows.Count > 0 Then


                Me.ID = objDatabase.Dataset.Tables(0).Rows(0).Item("ID")
                Me.ThirdPartyID = objDatabase.Dataset.Tables(0).Rows(0).Item("ThirdPartyID")

                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("Acronym")) Then Me.Acronym = objDatabase.Dataset.Tables(0).Rows(0).Item("Acronym")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("AmadeusIataCode")) Then Me.AmadeusIataCode = objDatabase.Dataset.Tables(0).Rows(0).Item("AmadeusIataCode")
                Me.ReportsInternationalTicketsToBSP = objDatabase.Dataset.Tables(0).Rows(0).Item("ReportsInternationalTicketsToBSP")
                Me.ReportsNationalTicketsToBSP = objDatabase.Dataset.Tables(0).Rows(0).Item("ReportsNationalTicketsToBSP")
                Me.TicketStock = objDatabase.Dataset.Tables(0).Rows(0).Item("TicketStock")
                Me.VoucherStock = objDatabase.Dataset.Tables(0).Rows(0).Item("VaucherStock")
                Me.VouchersInToReport = objDatabase.Dataset.Tables(0).Rows(0).Item("VauchersInToReport")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("FirstName")) Then Me.ThirdParty.FirstName = objDatabase.Dataset.Tables(0).Rows(0).Item("FirstName")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("LastName")) Then Me.ThirdParty.LastName = objDatabase.Dataset.Tables(0).Rows(0).Item("LastName")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("Address")) Then Me.ThirdParty.Address = objDatabase.Dataset.Tables(0).Rows(0).Item("Address")
                Me.ThirdParty.CityIataCode = objDatabase.Dataset.Tables(0).Rows(0).Item("CityIataCode")
                Me.ThirdParty.DocumentNumber = objDatabase.Dataset.Tables(0).Rows(0).Item("DocumentNumber")
                Me.ThirdParty.DocumentTypeID = objDatabase.Dataset.Tables(0).Rows(0).Item("DocumentTypeID")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("Email")) Then Me.ThirdParty.Email = objDatabase.Dataset.Tables(0).Rows(0).Item("Email")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("FaxNumber")) Then Me.ThirdParty.FaxNumber = objDatabase.Dataset.Tables(0).Rows(0).Item("FaxNumber")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("MobilePhoneNumber")) Then Me.ThirdParty.MobilePhoneNumber = objDatabase.Dataset.Tables(0).Rows(0).Item("MobilePhoneNumber")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("PhoneNumber")) Then Me.ThirdParty.PhoneNumber = objDatabase.Dataset.Tables(0).Rows(0).Item("PhoneNumber")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("POBox")) Then Me.ThirdParty.POBox = objDatabase.Dataset.Tables(0).Rows(0).Item("POBox")
                Me.ThirdParty.TaxPayerTypeID = objDatabase.Dataset.Tables(0).Rows(0).Item("TaxPayerTypeID")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("CodeDANE")) Then Me.ThirdParty.CodeDANE = objDatabase.Dataset.Tables(0).Rows(0).Item("CodeDANE")
                Me.ThirdParty.ID = objDatabase.Dataset.Tables(0).Rows(0).Item("ThirdPartyID")

                Return True
            Else

                Return False

            End If


        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)

            Return False
        End If

        objDatabase = Nothing
    End Function

    Public Function DeleteSupplier(ByVal strUsuario As String, ByVal DocumentNumber As String) As Integer
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@intThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_DeleteSupplier"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then
            objAuditoria = New LogAuditoria.clsLog

            objAuditoria.DocumentValue = DocumentNumber
            objAuditoria.TypeCode = 86
            objAuditoria.User = strUsuario

            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()

            objAuditoria = Nothing
            Return 0
        Else
            Return objDatabase.ErrorNumber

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

        AddParameter_TX("@intSupplierID", System.Data.SqlDbType.Int, 4, "SupplierID")
        AddParameter_TX("@intTravelAgencyBranchID", System.Data.SqlDbType.Int, 4, "TravelAgencyBranchID")

        Return objParametersRegistriesDetails
    End Function

    Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)

        objParametersRegistriesDetails.Add(oParam)

    End Function

    Private Sub mUpdateDataSet(ByVal SupplierID As Integer)
        Dim intIndex As Integer

        For intIndex = 0 To Me.TravelAgencyBranches.Tables(0).Rows.Count - 1
            Me.TravelAgencyBranches.Tables(0).Rows(intIndex).Item(0) = SupplierID
        Next
    End Sub

    Public Function loadTypes() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadTypesSupplier"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function
    Public Function loadTypesCM() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadTypesCM"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function
    Public Function loadHandledSupportDoc() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadHandledSupportDoc"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function loadHandledResidente() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadHandledSupportDoc"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP() Then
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


End Class
