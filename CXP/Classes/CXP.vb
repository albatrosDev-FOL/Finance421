'Author:         Daniel Torres De Janón
'Creation Date:  13/04/2004
'Purpose:        Realiza la inserción de las cuentas por pagar
'Modified By:    
'Update Date:    
Imports LogAuditoria
Imports DB_Component_V2

Public Class clsCXP

#Region "Variables"
    Private mintID As Integer
    Private mintThirdPartyID As Integer
    Private mstrInvoiceNumber As String
    Private mdecTotalAmount As Decimal
    Private mintTravelAgencyBranchID As Integer
    Private mintTravelAgencyID As Integer
    Private mintCompanyID As Integer
    Private mdatDate As DateTime
    Private mstrCoinIATACode As String
    Private mdsSettlements As DataSet
    Private mdsSupplierPayment As DataSet
    Private oParams As Collection
    Private decTRM As Decimal

    Private mdsTaxes As DataSet
    Private mdsManualTaxes As DataSet
    Private mdtAppliedDeposits As DataTable
    Private mdtTemp As DataTable

    Private mstrUdlFileName As String
    Private objParameters As Collection
    Private objParametersRegistriesDetails As Collection
    Private objParametersDeposists As Collection
    Private mstrNumberNote As String
    Private mintIdnote As Integer
    Dim interrorId As enError
    Dim mstrErrorDescription As String
    Dim dtTicket As DataTable
    Private mdsInvoice As DataTable
    Private mdatNoteDate As Date
    Private mstrValue As String
    Dim mintCustomerId As Integer
    Private mstrObservation As String
    Dim intManual As Integer
    Dim gintDecimalPrecision As Integer
    Dim intnotecause As Integer
    Dim intNoteType As Integer
    Dim intSubProductId As Integer
    Dim mintConcept As Integer
    Dim mintSettlement As Integer
    Dim dtDateF As DateTime
#End Region

#Region "Properties"

    Public Enum enError
        SaveInsertDebitCreditNote
        SaveInsertDebitCreditNoteDetail
        SaveUpdateBalance
        SaveInsertMovement
        SaveInsertCountableMovement
        NumerodeNotayaExiste
        NoError
    End Enum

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

    Public Property TravelAgencyBranchID() As Integer
        Get
            Return mintTravelAgencyBranchID
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyBranchID = Value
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

    Public Property CompanyID() As Integer
        Get
            Return mintCompanyID
        End Get
        Set(ByVal Value As Integer)
            mintCompanyID = Value
        End Set
    End Property

    Public Property InvoiceNumber() As String
        Get
            Return mstrInvoiceNumber
        End Get
        Set(ByVal Value As String)
            mstrInvoiceNumber = Value
        End Set
    End Property

    Public Property TotalAmount() As Decimal
        Get
            Return mdecTotalAmount
        End Get
        Set(ByVal Value As Decimal)
            mdecTotalAmount = Value
        End Set
    End Property

    Public Property [Date]() As DateTime
        Get
            Return mdatDate
        End Get
        Set(ByVal value As DateTime)
            mdatDate = value
        End Set
    End Property

    Public Property CoinIATACode() As String
        Get
            Return mstrCoinIATACode
        End Get
        Set(ByVal Value As String)
            mstrCoinIATACode = Value
        End Set
    End Property
    Public Property DateFinal() As DateTime
        Get
            Return dtDateF
        End Get
        Set(ByVal Value As DateTime)
            dtDateF = Value
        End Set
    End Property

    Public Property Settlements() As DataSet
        Get
            Return mdsSettlements
        End Get
        Set(ByVal Value As DataSet)
            mdsSettlements = Value
        End Set
    End Property

    Public Property SupplierPayment() As DataSet
        Get
            Return mdsSupplierPayment
        End Get
        Set(ByVal Value As DataSet)
            mdsSupplierPayment = Value
        End Set
    End Property

    Public Property Taxes() As DataSet
        Get
            Return mdsTaxes
        End Get
        Set(ByVal Value As DataSet)
            mdsTaxes = Value
        End Set
    End Property

    Public Property ManualTaxes() As DataSet
        Get
            Return mdsManualTaxes
        End Get
        Set(ByVal Value As DataSet)
            mdsManualTaxes = Value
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

    Public Property AppliedDeposits() As DataTable
        Get
            Return mdtAppliedDeposits
        End Get
        Set(ByVal Value As DataTable)
            mdtAppliedDeposits = Value
        End Set
    End Property

    Public Property NumberNote() As String
        Get
            Return (mstrNumberNote)
        End Get
        Set(ByVal Value As String)
            mstrNumberNote = Value
        End Set
    End Property
    Public Property IdNote() As Integer
        Get
            Return mintIdnote
        End Get
        Set(ByVal Value As Integer)
            mintIdnote = Value
        End Set
    End Property

    Public Property ErrorID() As enError
        Get
            Return interrorId
        End Get
        Set(ByVal Value As enError)
            interrorId = Value
        End Set
    End Property
    Public Property ErrorDescription() As String
        Get
            Return mstrErrorDescription
        End Get
        Set(ByVal Value As String)
            mstrErrorDescription = Value
        End Set
    End Property

    Public Property InvoiceAsociate() As DataTable
        Get
            Return mdsInvoice

        End Get
        Set(ByVal Value As DataTable)
            mdsInvoice = Value
        End Set
    End Property

    Public Property NoteDate() As DateTime
        Get
            Return mdatNoteDate
        End Get
        Set(ByVal Value As Date)
            mdatNoteDate = Value
        End Set
    End Property

    Public Property Value() As String
        Get
            Return mstrValue
        End Get
        Set(ByVal Value As String)
            mstrValue = Value
        End Set
    End Property
    Public Property CustomerId() As Integer
        Get
            Return mintCustomerId
        End Get
        Set(ByVal Value As Integer)
            mintCustomerId = Value
        End Set
    End Property
    Public Property ObservationNote() As String
        Get
            Return mstrObservation
        End Get
        Set(ByVal Value As String)
            mstrObservation = Value
        End Set
    End Property
    Public Property Manual() As Integer
        Get
            Return intManual
        End Get
        Set(ByVal Value As Integer)
            intManual = Value
        End Set
    End Property

    Public Property DecimalPrecision() As Integer
        Get
            Return gintDecimalPrecision
        End Get
        Set(ByVal Value As Integer)
            gintDecimalPrecision = Value
        End Set
    End Property

    Public Property NoteCause() As Integer
        Get
            Return intnotecause
        End Get
        Set(ByVal Value As Integer)
            intnotecause = Value
        End Set
    End Property
    Public Property NoteType() As Integer
        Get
            Return intNoteType
        End Get
        Set(ByVal Value As Integer)
            intNoteType = Value
        End Set
    End Property

    Public Property SubProductId() As Integer
        Get
            Return intSubProductId
        End Get
        Set(ByVal Value As Integer)
            intSubProductId = Value
        End Set
    End Property

    Public Property Concept() As Integer
        Get
            Return mintConcept
        End Get
        Set(ByVal Value As Integer)
            mintConcept = Value
        End Set
    End Property

    Public Property Settlement() As Integer
        Get
            Return mintSettlement
        End Get
        Set(ByVal Value As Integer)
            mintSettlement = Value
        End Set
    End Property

    Public Property Ticket() As DataTable
        Get
            Return (dtTicket)
        End Get
        Set(ByVal Value As DataTable)
            dtTicket = Value
        End Set
    End Property
    Public Property TRM() As Decimal
        Get
            Return decTRM
        End Get
        Set(ByVal Value As Decimal)
            decTRM = Value
        End Set
    End Property


#End Region

#Region "Methods"
    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        If Len(mstrInvoiceNumber) > 0 Then
            mstrInvoiceNumber = mstrInvoiceNumber
        Else
            mstrInvoiceNumber = "%"
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
        AddParameter("@strInvoiceNumber", DbType.String, mstrInvoiceNumber, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListInvoiceSupplier"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function Load() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsSupplierInvoiceItems As DataSet

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strInvoiceNumber", DbType.String, mstrInvoiceNumber, ParameterDirection.Input)
        AddParameter("@intTravelAgyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadInvoiceSupplier"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) = True Then
            dsSupplierInvoiceItems = objDatabase.Dataset
            Return dsSupplierInvoiceItems
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Carga la información de un cliente

    Public Function ListTaxesProducts(ByVal intProductID As Integer) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intProductID", DbType.Int32, intProductID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListTaxesSubProduct"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function Save(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter
        Dim ColParametersRegistryDetails As Collection
        Dim strDateOfClosing1 As Date
        Dim intInvoiceID As Integer
        Dim drDetail As DataRow


        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection


        AddParameter("@intCompanyID", DbType.Int32, mintCompanyID, ParameterDirection.Input)

        With objDatabase
            .UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            .SPName = "sp_LoadDateOfClosing"
            .ExecuteSP(objParameters)

            strDateOfClosing1 = New Date(.Dataset.Tables(0).Rows(0).Item("Year"), .Dataset.Tables(0).Rows(0).Item("Month"), .Dataset.Tables(0).Rows(0).Item("Day"))
        End With

        If Now <= strDateOfClosing1 Then
            Throw New System.Exception("Fecha de Cierre Contable Igual o Menor a la fecha de la transacción")

            Return False
        End If

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                objParameters = New Collection

                AddParameter_PTX("@strInvoiceNumber", System.Data.SqlDbType.VarChar, mstrInvoiceNumber, ParameterDirection.Input, 10)
                AddParameter_PTX("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
                AddParameter_PTX("@strCoinIATACode", System.Data.SqlDbType.VarChar, mstrCoinIATACode, ParameterDirection.Input, 3)
                AddParameter_PTX("@intTravelAgyBranchID", System.Data.SqlDbType.Int, mintTravelAgencyBranchID, ParameterDirection.Input, 4)
                AddParameter_PTX("@decTotalAmount", System.Data.SqlDbType.Decimal, mdecTotalAmount, ParameterDirection.Input, 9)
                AddParameter("@datDate", DbType.DateTime, mdatDate, ParameterDirection.Input)
                AddParameter_PTX("@intInvoiceID", System.Data.SqlDbType.Int, 0, ParameterDirection.Output, 4)
                AddParameter_PTX("@intTransaction", System.Data.SqlDbType.Int, 0, ParameterDirection.Output, 4)


                objDatabase.InsertParameters = objParameters
                objDatabase.SPName = "sp_InsertInvoiceSupplier"

                objDatabase.ExecuteSP_Tx(objParameters, False)

                ColParametersRegistryDetails = CreateRegistryInvoiceDetailsParams()

                objParameter = objParameters.Item(objParameters.Count - 1)
                intInvoiceID = objParameter.Value

                Call mUpdateDataSetInvoiceDetails(intInvoiceID)

                objDatabase.InsertParameters = ColParametersRegistryDetails
                objDatabase.InsertSpName_Tx = "sp_InsertSupplierInvoiceDetails"
                objDatabase.UpdateDs(mdsSupplierPayment.Tables(0), False)

                ColParametersRegistryDetails = Nothing

                '----Add TRM--------------------------------
                objParameters = Nothing
                objParameters = New Collection

                AddParameter_PTX("@strInvoiceNumber", System.Data.SqlDbType.VarChar, Me.InvoiceNumber, ParameterDirection.Input, 10)
                AddParameter_PTX("@intTravelAgyBranchId", System.Data.SqlDbType.Int, Me.TravelAgencyBranchID, ParameterDirection.Input, 4)
                AddParameter_PTX("@decTRM", System.Data.SqlDbType.Decimal, Me.TRM, ParameterDirection.Input, 4)

                With objDatabase
                    .SPName = "sp_InsertSupplierInvoiceDetailsTRM"
                    .ExecuteSP_Tx(objParameters, False)
                End With
                '--------------------------------------------
                If Not IsNothing(mdsTaxes) Then
                    If mdsTaxes.Tables(0).Rows.Count > 0 Then
                        ColParametersRegistryDetails = CreateRegistryConceptsParams()
                        objDatabase.InsertParameters = ColParametersRegistryDetails
                        objDatabase.InsertSpName_Tx = "sp_InsertCXPTaxes"
                        objDatabase.UpdateDs(mdsTaxes.Tables(0), False)
                    End If
                End If

                'Impuestos Manuales
                ColParametersRegistryDetails = Nothing

                If Not IsNothing(mdsManualTaxes) Then
                    If mdsManualTaxes.Tables(0).Rows.Count > 0 Then
                        ColParametersRegistryDetails = CreateRegistryManualTaxesParams()
                        objDatabase.InsertParameters = ColParametersRegistryDetails
                        objDatabase.InsertSpName_Tx = "sp_InsertManualCXPTaxes"
                        objDatabase.UpdateDs(mdsManualTaxes.Tables(0), False)
                    End If
                End If

                If Not IsNothing(mdsSupplierPayment) Then
                    If mdsSupplierPayment.Tables(0).Rows.Count > 0 Then
                        objParameters = Nothing
                        objParameters = New Collection
                        AddParameter_PTX("@INVOICEID", System.Data.SqlDbType.Int, intInvoiceID, ParameterDirection.Input, 4)
                        objDatabase.SPName = "sp_InsertCXPCountableMovement"
                        objDatabase.ExecuteSP_Tx(objParameters, False)

                        'objParameters = Nothing
                        'objParameters = New Collection
                        'AddParameter_PTX("@INVOICEID", System.Data.SqlDbType.VarChar, mstrInvoiceNumber, ParameterDirection.Input, 50)
                        'objDatabase.SPName = "sp_DeleteProductCXPCountableMovement"
                        'objDatabase.ExecuteSP_Tx(objParameters, False)
                    End If
                End If

                'Save Products Countable Movement-------------------
                objDatabase.InsertParameters = CreateRegistryContabParams()
                objDatabase.InsertSpName_Tx = "sp_InsertCountableMovementProductsCxP"
                objDatabase.UpdateDs(UpDateContabCxPProducts.Tables(0), False)  '***DATASET       
                '------------------------------------------------------------------------

                'Aplicación de Depósitos
                If Not IsNothing(mdtAppliedDeposits) Then
                    mdtTemp = mdtAppliedDeposits.Copy

                    For Each drDetail In mdtAppliedDeposits.Rows
                        drDetail.Item("Document") = Me.InvoiceNumber
                    Next

                    objDatabase.InsertParameters = Nothing
                    objDatabase.InsertParameters = CreateDepositsParams() 'parametros del sp de Aplicar Depositos
                    objDatabase.InsertSpName_Tx = "SP_UPD_INS_DEPOSITS_CxP"
                    objDatabase.UpdateDs(mdtAppliedDeposits, False) 'Actualizo saldo de Depositos

                    For Each drDetail In mdtTemp.Rows
                        drDetail.Item("Document") = Me.InvoiceNumber
                    Next

                    objDatabase.InsertParameters = Nothing
                    objDatabase.InsertParameters = CreateDepositsParams1() 'parametros del sp de Aplicar Depositos
                    objDatabase.InsertSpName_Tx = "SP_ACCOUNTING_DEPOSITS_CxP"
                    objDatabase.UpdateDs(mdtTemp, False)
                End If

                objDatabase.CommmitTrans()

                objAuditoria = New LogAuditoria.clsLog

                objAuditoria.DocumentValue = Me.InvoiceNumber
                objAuditoria.TypeCode = 129
                objAuditoria.User = strUsuario
                objAuditoria.UdlFileName = Me.UdlFileName

                objAuditoria.Save()

                objAuditoria = Nothing

                Return True

            Catch ex As Exception
                objDatabase.RollBackTrans()

                Throw New System.Exception("No se pudo guardar la factura del proveedor " + ex.ToString)
                Return False

            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If

        objDatabase = Nothing
    End Function

    Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)

        objParametersRegistriesDetails.Add(oParam)

    End Function

    Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection, ByVal Size As Integer)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, Size)

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function

    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)

    End Function

    Private Function CreateRegistryInvoiceDetailsParams() As Collection
        objParametersRegistriesDetails = New Collection

        AddParameter_TX("@InvoiceID", System.Data.SqlDbType.Int, 4, "InvoiceId")
        AddParameter_TX("@InvoiceDetailID", System.Data.SqlDbType.Int, 4, "InvoiceDetailID")
        AddParameter_TX("@SubProductID", System.Data.SqlDbType.Int, 4, "SubProductID")
        AddParameter_TX("@FareWithTaxes", System.Data.SqlDbType.Decimal, 9, "FareWithTaxes")
        AddParameter_TX("@Fare", System.Data.SqlDbType.Decimal, 9, "Fare")

        Return objParametersRegistriesDetails
    End Function

    Private Function CreateRegistryConceptsParams() As Collection
        objParametersRegistriesDetails = New Collection

        AddParameter_TX("@intTaxID", System.Data.SqlDbType.Int, 4, "TaxID")
        AddParameter_TX("@decValue", System.Data.SqlDbType.Decimal, 9, "Valor")
        AddParameter_TX("@strSign", System.Data.SqlDbType.NVarChar, 1, "SignTax")
        AddParameter_TX("@intFileDetailsID", System.Data.SqlDbType.Int, 4, "FileDetailsId")
        AddParameter_TX("@intInvoiceID", System.Data.SqlDbType.Int, 4, "InvoiceID")
        AddParameter_TX("@intSubProductID", System.Data.SqlDbType.Int, 4, "SubProductID")

        Return objParametersRegistriesDetails
    End Function

    Private Function CreateRegistryManualTaxesParams() As Collection
        objParametersRegistriesDetails = New Collection

        AddParameter_TX("@intInvoiceID", System.Data.SqlDbType.Int, 4, "InvoiceID")
        AddParameter_TX("@decTotalValue", System.Data.SqlDbType.Decimal, 9, "TotalValue")
        AddParameter_TX("@decBase", System.Data.SqlDbType.Decimal, 9, "Base")
        AddParameter_TX("@decPercentage", System.Data.SqlDbType.Decimal, 9, "Percentage")
        AddParameter_TX("@decTaxValue", System.Data.SqlDbType.Decimal, 9, "TaxValue")

        Return objParametersRegistriesDetails
    End Function

    Private Sub mUpdateDataSetInvoiceDetails(ByVal intInvoiceID As Integer)
        Dim intindex As Integer

        For intindex = 0 To mdsSupplierPayment.Tables(0).Rows.Count - 1
            mdsSupplierPayment.Tables(0).Rows(intindex).Item("InvoiceId") = intInvoiceID
            'mdsSupplierPayment.Tables(0).Rows(intindex).Item("SubProductId") = 38
        Next

        For intindex = 0 To mdsTaxes.Tables(0).Rows.Count - 1
            mdsTaxes.Tables(0).Rows(intindex).Item("InvoiceID") = intInvoiceID
        Next

        For intindex = 0 To mdsManualTaxes.Tables(0).Rows.Count - 1
            mdsManualTaxes.Tables(0).Rows(intindex).Item("InvoiceID") = intInvoiceID
        Next
    End Sub

    Private Function AddTxParameterDec(ByVal Name As String, _
                                       ByVal Type As System.Data.SqlDbType, _
                                       ByVal Value As String, _
                                       ByVal Direction As Data.ParameterDirection, _
                                       ByVal size As Integer, _
                                       ByVal Pres As Byte, _
                                       ByVal Scale As Byte)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)

        oParam.Value = Value

        oParam.Direction = Direction

        oParam.Precision = Pres

        oParam.Scale = Scale

        objParameters.Add(oParam)
    End Function

    Private Function CreateRegistryContabParams() As Collection
        objParametersRegistriesDetails = New Collection
        AddParameter_TX("@intCompanyID", System.Data.SqlDbType.Int, 4, "CompanyID")
        AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
        AddParameter_TX("@intDocumentID", System.Data.SqlDbType.Int, 4, "DocumentID")
        AddParameter_TX("@strDocumentNumber", System.Data.SqlDbType.VarChar, 10, "DocumentNumber")
        AddParameter_TX("@datDate", System.Data.SqlDbType.DateTime, 8, "Date")
        AddParameter_TX("@intMonth", System.Data.SqlDbType.Int, 4, "Month")
        AddParameter_TX("@intYear", System.Data.SqlDbType.Int, 4, "Year")
        AddParameter_TX("@intAccountID", System.Data.SqlDbType.Int, 4, "AccountID")
        AddParameter_TX("@strAccountClass", System.Data.SqlDbType.Char, 1, "AccountClass")
        AddParameter_TX("@strAccountGroup", System.Data.SqlDbType.Char, 1, "AccountGroup")
        AddParameter_TX("@strAccountGreater", System.Data.SqlDbType.Char, 2, "AccountGreater")
        AddParameter_TX("@strSubAccount", System.Data.SqlDbType.Char, 2, "SubAccount")
        AddParameter_TX("@strAuxiliarAccount", System.Data.SqlDbType.Char, 44, "AuxiliarAccount")
        AddParameter_TX("@intThirdPartyID", System.Data.SqlDbType.Int, 4, "ThirdPartyID")
        AddParameter_TX("@intCenterCostID", System.Data.SqlDbType.Int, 4, "CenterCostID")
        AddParameter_TX("@strMovementType", System.Data.SqlDbType.Char, 1, "MovementType")
        AddParameter_TX("@decValue", System.Data.SqlDbType.Decimal, 9, "Value")
        AddParameter_TX("@decBase", System.Data.SqlDbType.Decimal, 9, "Base")
        AddParameter_TX("@strDetail", System.Data.SqlDbType.VarChar, 100, "Detail")
        AddParameter_TX("@blnClosed", System.Data.SqlDbType.Bit, 100, "Closed")
        AddParameter_TX("@intTransactionID", System.Data.SqlDbType.Int, 4, "TransactionID")
        Return objParametersRegistriesDetails
    End Function

    Private Function UpDateContabCxPProducts() As DataSet
        Dim dsCountableMovement As New DataSet
        Dim objCxPProducts As New CXP.clsCreateDataset
        dsCountableMovement = objCxPProducts.CxpProductsDataset
        objCxPProducts = Nothing
        Dim intIndex As Integer
        Dim objRow As DataRow

        For intIndex = 0 To mdsSettlements.Tables(0).Rows.Count - 1
            objRow = dsCountableMovement.Tables(0).NewRow

            objRow("CompanyID") = mdsSettlements.Tables(0).Rows(intIndex).Item("CompanyID")
            objRow("AgencyBranchID") = mdsSettlements.Tables(0).Rows(intIndex).Item("AgencyBranchID")
            objRow("DocumentID") = 6
            objRow("DocumentNumber") = CStr(mstrInvoiceNumber)
            objRow("Date") = mdatDate
            objRow("Month") = Month(mdatDate)
            objRow("Year") = Year(mdatDate)
            objRow("AccountID") = mdsSettlements.Tables(0).Rows(intIndex).Item("AccountID")
            objRow("AccountClass") = mdsSettlements.Tables(0).Rows(intIndex).Item("AccountClass")
            objRow("AccountGroup") = mdsSettlements.Tables(0).Rows(intIndex).Item("AccountGroup")
            objRow("AccountGreater") = mdsSettlements.Tables(0).Rows(intIndex).Item("AccountGreater")
            objRow("SubAccount") = mdsSettlements.Tables(0).Rows(intIndex).Item("SubAccount")
            objRow("AuxiliarAccount") = mdsSettlements.Tables(0).Rows(intIndex).Item("AuxiliarAccount")
            objRow("ThirdPartyID") = mdsSettlements.Tables(0).Rows(intIndex).Item("ThirdPartyID")
            objRow("CenterCostID") = mdsSettlements.Tables(0).Rows(intIndex).Item("CenterCostID")
            objRow("MovementType") = mdsSettlements.Tables(0).Rows(intIndex).Item("MovementType")
            objRow("Value") = mdsSettlements.Tables(0).Rows(intIndex).Item("Value")
            objRow("Base") = mdsSettlements.Tables(0).Rows(intIndex).Item("Base")
            objRow("Detail") = mdsSettlements.Tables(0).Rows(intIndex).Item("Detail")
            objRow("Closed") = mdsSettlements.Tables(0).Rows(intIndex).Item("Closed")
            objRow("TransactionID") = 0 'mdsContab.Tables(0).Rows(intIndex).Item("TransactionID")

            dsCountableMovement.Tables(0).Rows.Add(objRow)
        Next

        Return dsCountableMovement
        dsCountableMovement = Nothing
    End Function

    Private Function CreateDepositsParams() As Collection
        oParams = New Collection

        AddTxParameter("@InvoiceNumber", SqlDbType.VarChar, 10, "Document")
        AddTxParameter("@DepositId", SqlDbType.Int, 4, "ID")
        AddTxParameter("@Value", SqlDbType.Int, 4, "Value")

        Return oParams
    End Function

    Private Function CreateDepositsParams1() As Collection
        oParams = New Collection

        AddTxParameter("@InvoiceNumber", SqlDbType.VarChar, 10, "Document")
        AddTxParameter("@DepositId", SqlDbType.Int, 4, "ID")
        AddTxParameter("@Value", SqlDbType.Int, 4, "Value")

        Return oParams
    End Function

    Private Function AddTxParameter(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
        oParams.Add(oParam)
    End Function

    Public Function Cancel() As Boolean
        Dim oDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        oDb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        oParams = New Collection
        AddTxParameterSptx("@InvoiceId", SqlDbType.Int, Me.ID, 4, ParameterDirection.Input)
        AddTxParameterSptx("@strInvoiceNumber", SqlDbType.VarChar, Me.InvoiceNumber, 10, ParameterDirection.Input)
        AddTxParameterSptx("@CancelDate", SqlDbType.DateTime, Now(), 10, ParameterDirection.Input)

        If oDb.OpenCx_Tx Then
            oDb.BeginTrans()
            Try
                oDb.SPName = "SP_CANCEL_INVOICE_SUPPLIER"
                oDb.ExecuteSP_Tx(oParams, False)
                oDb.CommmitTrans()
            Catch ex As Exception
                oDb.RollBackTrans()
                Return False
            End Try
        End If
        Return True
    End Function

    Private Function AddTxParameterSptx(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As Object, ByVal size As Integer, ByVal Direction As Data.ParameterDirection)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Value = Value
        oParam.Direction = Direction
        oParams.Add(oParam)

    End Function

    Public Function LoadConcepsNdNc() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        'AddParameter("@accountinDocId", DbType.String, accountinDocId, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LOADNDNC_SUPPLIER"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function LoadConcepsNd() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        'AddParameter("@accountinDocId", DbType.String, accountinDocId, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LOADND_SUPPLIER"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    ''Guarda Notas Credito para Proveedores
    Public Function SaveNote(ByVal CreatorUser As String) As Boolean

        Dim Result As Boolean
        Dim drNumberInvoice As DataRow
        Dim MoveCollection As Collection
        Dim dr As DataRow
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUdlFileName
        If odb.OpenCx_Tx() Then
            odb.BeginTrans()
            Try

                'Step 1 Insert DebitCreditNote 
                Me.ErrorID = enError.SaveInsertDebitCreditNote
                odb.SPName = "SP_INSERT_DEBITCREDITNOTE"
                odb.ExecuteSP_Tx(CreateNoteParams, False)
                Me.NumberNote = oParams.Item(5).Value
                Me.ID = oParams.Item(7).Value
                Me.IdNote = oParams.Item(7).Value
                If Me.ID = 0 Then
                    Me.ErrorID = enError.NumerodeNotayaExiste
                    Me.ErrorDescription = "Numero de Nota Ya Existe. Por favor verifique el consecutivo"
                    Return False
                End If


                ''Step 2 Insert DebitCreditNoteDetail
                '' Change State in FileDetailId

                For Each dr In dtTicket.Rows
                    dr.Item("DebitCreditNoteId") = Me.ID
                    dr.Item("NoteCauseId") = 6
                Next

                Me.ErrorID = enError.SaveInsertDebitCreditNoteDetail
                odb.InsertParameters = CreateDetailParams()
                odb.InsertSpName_Tx = "SP_INSERT_DEBITCREDITNOTEDETAIL"
                odb.UpdateDs(dtTicket, False)
                odb.UpdateParameters = Nothing


                ''Step 3 Inser NoteTaxes
                ''                If Me.NoteCause <> enNoteCause.OtherNotec Then
                '''If Me.NoteCause = enNoteCause.AnultktFacturado Or Me.NoteCause = enNoteCause.Reembolso Then
                '''    Me.ErrorID = enError.SaveFileTaxesNote
                '''    odb.InsertSpName_Tx = "SP_INSERT_NOTE_TAXES"
                '''    For I = 0 To dsTaxesTicket.Tables.Count - 1
                '''        odb.InsertParameters = Nothing
                '''        odb.InsertParameters = CreateTaxesNote()
                '''        odb.UpdateDs(dsTaxesTicket.Tables(I), False)
                '''    Next
                '''    odb.UpdateParameters = Nothing
                '''    odb.InsertParameters = Nothing

                '''End If

                ''If Me.NoteCause = enNoteCause.Reembolso Then

                ''    'STEP 4 Update Itinerary OK !
                ''    Me.ErrorID = enError.SaveUpdateItinerary
                ''    For I = 0 To Itinerary.GetLength(0) - 1
                ''        odb.UpdateParameters = CreateItineraryParams()
                ''        odb.UpdateSpName_Tx = "SP_UPDATEITINERARY"
                ''        odb.UpdateDs(Itinerary(I), False)
                ''        odb.UpdateParameters = Nothing
                ''    Next

                ''    odb.UpdateParameters = Nothing
                ''    odb.InsertParameters = Nothing

                ''    '' Procedimiento para actualizar STOCK DE TIQUETES
                ''    Me.ErrorID = enError.UpdateStock


                ''End If

                '''If Me.NoteCause = enNoteCause.OtherNoted Then
                '''    'Step 5 Update BalanceValue OK!
                '''    Me.ErrorID = enError.SaveUpdateBalance
                '''    odb.InsertParameters = CreateBalInvoiceParams()
                '''    odb.InsertSpName_Tx = "SP_UPDATE_BALANCE_BYNOTEDEBIT"
                '''    odb.UpdateDs(Me.InvoiceAsociate, False)

                '''    odb.UpdateParameters = Nothing
                '''    odb.InsertParameters = Nothing

                '''Else
                '''    'Step 5 Update BalanceValue OK!
                '''    Me.ErrorID = enError.SaveUpdateBalance
                '''    odb.InsertParameters = CreateBalInvoiceParams()
                '''    odb.InsertSpName_Tx = "SP_UPDATE_BALANCE"
                '''    odb.UpdateDs(Me.InvoiceAsociate, False)

                '''    odb.UpdateParameters = Nothing
                '''    odb.InsertParameters = Nothing
                '''End If

                '' Actualiza Saldo en el Balance - Facta actualzar cuando es nota debito

                Me.ErrorID = enError.SaveUpdateBalance
                odb.InsertParameters = CreateBalInvoiceParams()
                odb.InsertSpName_Tx = "SP_UPDATE_BALANCE"
                odb.UpdateDs(Me.InvoiceAsociate, False)

                odb.UpdateParameters = Nothing
                odb.InsertParameters = Nothing

                'Step 6 Insert Movemente OK
                Me.ErrorID = enError.SaveInsertMovement
                odb.SPName = "SP_INSERT_MOVEMENT"
                For Each drNumberInvoice In Me.InvoiceAsociate.Rows
                    MoveCollection = CreateMovementParams(drNumberInvoice)
                    odb.ExecuteSP_Tx(MoveCollection, False)
                Next

                ' Step 7  Insert CountableMovement
                ' Falta Hacer Contabilizacion  

                Me.ErrorID = enError.SaveInsertCountableMovement

                '''Select Case Me.NoteCause
                '''    Case enNoteCause.OtherNotec
                '''        odb.SPName = "SP_INS_COUNT_MOV_FROM_OTHERNOTE"
                '''    Case enNoteCause.OtherNoted
                '''        odb.SPName = "SP_INS_COUNT_MOV_FROM_OTHERNOTEDB" 'OTRAS NOTAS DEBITO
                '''End Select
                ''' Falta incluir las notas DEBITO

                odb.SPName = "SP_INS_COUNT_MOV_FROM_NOTESUPPLIER"
                odb.ExecuteSP_Tx(CreateCoutableMovement, False)

                odb.UpdateParameters = Nothing
                odb.InsertParameters = Nothing


                ' Step 8 Crea Deposito cliente cuando queda saldo en la Nota Credito
                ''Dim IntNoteId As Integer
                ''IntNoteId = Me.ID
                ''If Me.CrearDeposito = True Then '' Insert Deposito para Clientes 

                ''    Me.ErrorID = enError.SaveInsertThirdPartyDeposits
                ''    odb.SPName = "SP_INS_THIRDPARTYDEPOSITS_FROMNOTES"
                ''    odb.ExecuteSP_Tx(CreateThirdPartyDeposits, False)
                ''    Me.ID = oParams.Item(7).Value

                ''    Me.ErrorID = enError.SaveInsertThirdPartyDepositsMovement
                ''    odb.SPName = "SP_INS_THIRDPARTYDEPOSITSMOVEMENTS"
                ''    odb.ExecuteSP_Tx(CreateThirdPartyDepositsMovements, False)

                ''    odb.UpdateParameters = Nothing
                ''    odb.InsertParameters = Nothing
                ''    '' Contabiliza los DEPOSITOS de clientes

                ''    Me.ErrorID = enError.SaveInsertCountableMovementDeposit
                ''    odb.SPName = "SP_INS_COUNT_DEP_FROMNOTEs" ' Inserta movimiento contable de depositos
                ''    odb.ExecuteSP_Tx(CreateCoutableMovementDep, False)
                ''    odb.UpdateParameters = Nothing
                ''    odb.InsertParameters = Nothing

                ''End If

                ''' Me.ID = IntNoteId


                'If Me.Penalidad = True Then '' '' Contabiliza Penalidad por Reembolso

                'Me.ErrorID = enError.SaveInsertCountableMovementPenalty
                'odb.SPName = "SP_INS_COUNT_PENA_FROMNOTES" ' Inserta movimiento contable de la penalidad 
                'odb.ExecuteSP_Tx(CreateCoutableMovementPena, False)
                'odb.UpdateParameters = Nothing
                'odb.InsertParameters = Nothing

                'End If



                Dim oLOg As LogAuditoria.clsLog
                oLOg = New LogAuditoria.clsLog
                oLOg.UdlFileName = mstrUdlFileName
                oLOg.DocumentValue = Me.NumberNote
                oLOg.TypeCode = 141
                oLOg.User = CreatorUser
                oLOg.Save()

                '''If Me.CrearDeposito = True Then
                '''    oLOg = New LogAuditoria.clsLog
                '''    oLOg.UdlFileName = mstrUdlFileName
                '''    oLOg.DocumentValue = Me.NumberNote
                '''    oLOg.TypeCode = 143
                '''    oLOg.User = CreatorUser
                '''    oLOg.Save()
                '''End If

                odb.CommmitTrans()
                Me.ErrorID = enError.NoError
                Result = True

            Catch ex As Exception
                Me.ErrorDescription = ex.Message
                odb.RollBackTrans()
                Result = False
            Finally
                odb.CloseCx_Tx()
                odb = Nothing
            End Try
            Return Result
        End If
    End Function

    '' GUARDA Notas DEBITO PROVEEDORES
    Public Function SaveNoteD(ByVal CreatorUser As String) As Boolean

        Dim Result As Boolean
        Dim drNumberInvoice As DataRow
        Dim MoveCollection As Collection
        Dim dr As DataRow
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUdlFileName
        If odb.OpenCx_Tx() Then
            odb.BeginTrans()
            Try

                'Step 1 Insert DebitCreditNote 
                Me.ErrorID = enError.SaveInsertDebitCreditNote
                odb.SPName = "SP_INSERT_DEBITCREDITNOTE"
                odb.ExecuteSP_Tx(CreateNoteParamsD, False)
                Me.NumberNote = oParams.Item(5).Value
                Me.ID = oParams.Item(7).Value
                Me.IdNote = oParams.Item(7).Value
                If Me.ID = 0 Then
                    Me.ErrorID = enError.NumerodeNotayaExiste
                    Me.ErrorDescription = "Numero de Nota Ya Existe. Por favor verifique el consecutivo"
                    Return False
                End If


                ''Step 2 Insert DebitCreditNoteDetail

                For Each dr In dtTicket.Rows
                    dr.Item("DebitCreditNoteId") = Me.ID
                    dr.Item("NoteCauseId") = 7
                Next

                Me.ErrorID = enError.SaveInsertDebitCreditNoteDetail
                odb.InsertParameters = CreateDetailParams()
                odb.InsertSpName_Tx = "SP_INSERT_DEBITCREDITNOTEDETAIL"
                odb.UpdateDs(dtTicket, False)
                odb.UpdateParameters = Nothing


                ''Step 3 Inser NoteTaxes

                '' Actualiza Saldo en el Balance - F

                'Me.ErrorID = enError.SaveUpdateBalance
                'odb.InsertParameters = CreateBalInvoiceParams()
                'odb.InsertSpName_Tx = "SP_UPDATE_BALANCED"
                'odb.UpdateDs(Me.InvoiceAsociate, False)

                'odb.UpdateParameters = Nothing
                'odb.InsertParameters = Nothing

                'Step 6 Insert Movemente OK
                Me.ErrorID = enError.SaveInsertMovement
                odb.SPName = "SP_INSERT_MOVEMENT"
                For Each drNumberInvoice In Me.InvoiceAsociate.Rows
                    MoveCollection = CreateMovementParamsD(drNumberInvoice)
                    odb.ExecuteSP_Tx(MoveCollection, False)
                Next

                ' Step 7  Insert CountableMovement
                ' Falta Hacer Contabilizacion  

                Me.ErrorID = enError.SaveInsertCountableMovement

                '''Select Case Me.NoteCause
                '''    Case enNoteCause.OtherNotec
                '''        odb.SPName = "SP_INS_COUNT_MOV_FROM_OTHERNOTE"
                '''    Case enNoteCause.OtherNoted
                '''        odb.SPName = "SP_INS_COUNT_MOV_FROM_OTHERNOTEDB" 'OTRAS NOTAS DEBITO
                '''End Select
                ''' Falta incluir las notas DEBITO

                odb.SPName = "SP_INS_COUNT_MOV_FROM_NOTESUPPLIERD"
                odb.ExecuteSP_Tx(CreateCoutableMovement, False)

                odb.UpdateParameters = Nothing
                odb.InsertParameters = Nothing


                ' Step 8 Crea Deposito cliente cuando queda saldo en la Nota Credito
                ''Dim IntNoteId As Integer
                ''IntNoteId = Me.ID
                ''If Me.CrearDeposito = True Then '' Insert Deposito para Clientes 

                ''    Me.ErrorID = enError.SaveInsertThirdPartyDeposits
                ''    odb.SPName = "SP_INS_THIRDPARTYDEPOSITS_FROMNOTES"
                ''    odb.ExecuteSP_Tx(CreateThirdPartyDeposits, False)
                ''    Me.ID = oParams.Item(7).Value

                ''    Me.ErrorID = enError.SaveInsertThirdPartyDepositsMovement
                ''    odb.SPName = "SP_INS_THIRDPARTYDEPOSITSMOVEMENTS"
                ''    odb.ExecuteSP_Tx(CreateThirdPartyDepositsMovements, False)

                ''    odb.UpdateParameters = Nothing
                ''    odb.InsertParameters = Nothing
                ''    '' Contabiliza los DEPOSITOS de clientes

                ''    Me.ErrorID = enError.SaveInsertCountableMovementDeposit
                ''    odb.SPName = "SP_INS_COUNT_DEP_FROMNOTEs" ' Inserta movimiento contable de depositos
                ''    odb.ExecuteSP_Tx(CreateCoutableMovementDep, False)
                ''    odb.UpdateParameters = Nothing
                ''    odb.InsertParameters = Nothing

                ''End If

                ''' Me.ID = IntNoteId


                'If Me.Penalidad = True Then '' '' Contabiliza Penalidad por Reembolso

                'Me.ErrorID = enError.SaveInsertCountableMovementPenalty
                'odb.SPName = "SP_INS_COUNT_PENA_FROMNOTES" ' Inserta movimiento contable de la penalidad 
                'odb.ExecuteSP_Tx(CreateCoutableMovementPena, False)
                'odb.UpdateParameters = Nothing
                'odb.InsertParameters = Nothing

                'End If



                Dim oLOg As LogAuditoria.clsLog
                oLOg = New LogAuditoria.clsLog
                oLOg.UdlFileName = mstrUdlFileName
                oLOg.DocumentValue = Me.NumberNote
                oLOg.TypeCode = 144

                oLOg.User = CreatorUser
                oLOg.Save()

                '''If Me.CrearDeposito = True Then
                '''    oLOg = New LogAuditoria.clsLog
                '''    oLOg.UdlFileName = mstrUdlFileName
                '''    oLOg.DocumentValue = Me.NumberNote
                '''    oLOg.TypeCode = 143
                '''    oLOg.User = CreatorUser
                '''    oLOg.Save()
                '''End If

                odb.CommmitTrans()
                Me.ErrorID = enError.NoError
                Result = True

            Catch ex As Exception
                Me.ErrorDescription = ex.Message
                odb.RollBackTrans()
                Result = False
            Finally
                odb.CloseCx_Tx()
                odb = Nothing
            End Try
            Return Result
        End If
    End Function

    Private Function CreateNoteParams() As Collection
        oParams = New Collection
        AddTxParameterSptx("@AccDocumentId", System.Data.SqlDbType.Int, 53, 4, ParameterDirection.Input)
        AddTxParameterSpDec("@Value", System.Data.SqlDbType.Decimal, 12, CDec(Me.Value), 18, 2)
        AddTxParameterSptx("@NoteDate", System.Data.SqlDbType.DateTime, Me.NoteDate, 8, ParameterDirection.Input)
        AddTxParameterSptx("@DocStateId", System.Data.SqlDbType.Int, 1, 4, ParameterDirection.Input)
        AddTxParameterSptx("@NoteNumber", System.Data.SqlDbType.VarChar, Me.NumberNote, 20, ParameterDirection.InputOutput)
        AddTxParameterSptx("@TravelAgyBranchId", System.Data.SqlDbType.Int, Me.TravelAgencyBranchID, 4, ParameterDirection.Input)
        AddTxParameterSptx("@NoteId", System.Data.SqlDbType.Int, 0, 4, ParameterDirection.ReturnValue)
        AddTxParameterSptx("@CustomerId", System.Data.SqlDbType.Int, Me.CustomerId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@Coin", System.Data.SqlDbType.VarChar, Me.CoinIATACode, 4, ParameterDirection.Input)
        AddTxParameterSpDec("@TRM", System.Data.SqlDbType.Decimal, 9, CDec(Me.TRM), CType(18, Byte), CType(4, Byte))
        AddTxParameterSptx("@Observation", System.Data.SqlDbType.VarChar, Me.ObservationNote, 50, ParameterDirection.Input)
        ' add manuel
        AddTxParameterSptx("@blnManual", System.Data.SqlDbType.Bit, Me.Manual, 1, ParameterDirection.Input)
        Return oParams
    End Function

    Private Function CreateNoteParamsD() As Collection
        oParams = New Collection
        AddTxParameterSptx("@AccDocumentId", System.Data.SqlDbType.Int, 51, 4, ParameterDirection.Input)
        AddTxParameterSpDec("@Value", System.Data.SqlDbType.Decimal, 12, CDec(Me.Value), 18, 2)
        AddTxParameterSptx("@NoteDate", System.Data.SqlDbType.DateTime, Me.NoteDate, 8, ParameterDirection.Input)
        AddTxParameterSptx("@DocStateId", System.Data.SqlDbType.Int, 1, 4, ParameterDirection.Input)
        AddTxParameterSptx("@NoteNumber", System.Data.SqlDbType.VarChar, Me.NumberNote, 20, ParameterDirection.InputOutput)
        AddTxParameterSptx("@TravelAgyBranchId", System.Data.SqlDbType.Int, Me.TravelAgencyBranchID, 4, ParameterDirection.Input)
        AddTxParameterSptx("@NoteId", System.Data.SqlDbType.Int, 0, 4, ParameterDirection.ReturnValue)
        AddTxParameterSptx("@CustomerId", System.Data.SqlDbType.Int, Me.CustomerId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@Coin", System.Data.SqlDbType.VarChar, Me.CoinIATACode, 4, ParameterDirection.Input)
        AddTxParameterSptx("@Observation", System.Data.SqlDbType.VarChar, Me.ObservationNote, 50, ParameterDirection.Input)
        AddTxParameterSpDec("@TRM", System.Data.SqlDbType.Decimal, 9, CDec(Me.TRM), CType(18, Byte), CType(4, Byte))
        ' add manuel
        AddTxParameterSptx("@blnManual", System.Data.SqlDbType.Bit, Me.Manual, 1, ParameterDirection.Input)
        Return oParams
    End Function

    Private Function AddTxParameterSpDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, _
                      ByVal Value As Object, ByVal Pres As Byte, ByVal Scale As Byte)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Precision = Pres
        oParam.Scale = Scale
        oParam.Value = Value
        oParams.Add(oParam)
    End Function

    Private Function CreateDetailParams() As Collection
        oParams = New Collection
        AddTxParameter("@DebitCreditNoteId", System.Data.SqlDbType.Int, 4, "DebitCreditNoteId")
        AddTxParameter("@Value", System.Data.SqlDbType.Decimal, 9, "Valor")
        AddTxParameter("@NoteCauseId", System.Data.SqlDbType.Int, 4, "NoteCauseId")
        AddTxParameter("@InvoiceDetailId", System.Data.SqlDbType.Int, 4, "InvoiceDetailId")
        AddTxParameter("@FileDetailId", System.Data.SqlDbType.Int, 4, "FileDetailId")
        AddTxParameter("@ConceptId", System.Data.SqlDbType.Int, 4, "ConceptId")
        AddTxParameter("@SettlementId", System.Data.SqlDbType.Int, 4, "SettlementId")
        AddTxParameter("@ThirdPartyId", System.Data.SqlDbType.Int, 4, "ThirdPartyId")
        AddTxParameter("@ValuePenality", System.Data.SqlDbType.Decimal, 9, "ValuePenality")
        AddTxParameterSptx("@intNumDecimals", System.Data.SqlDbType.Int, Me.gintDecimalPrecision, 4, ParameterDirection.Input)
        AddTxParameter("@ValueDescuentos", System.Data.SqlDbType.Decimal, 9, "ValueDescuentos")
        AddTxParameter("@SubProductId", System.Data.SqlDbType.Int, 4, "SubProductId")
        Return oParams
    End Function

    Private Function CreateBalInvoiceParams() As Collection
        oParams = New Collection
        AddTxParameter("@InvoiceId", System.Data.SqlDbType.Int, 4, "InvoiceId")
        AddTxParameter("@Value", System.Data.SqlDbType.Decimal, 4, "ValorAplicado")
        AddTxParameter("@InvoiceNumber", System.Data.SqlDbType.VarChar, 20, "InvoiceNumber")
        Return oParams
    End Function

    Private Function CreateMovementParams(ByVal dr As DataRow) As Collection
        oParams = New Collection
        AddTxParameterSptx("@InvoiceNumber", System.Data.SqlDbType.VarChar, dr.Item("InvoiceNumber"), 51, ParameterDirection.Input)
        ''AddTxParameterSptx("@AccountingDocumentId", System.Data.SqlDbType.Int, Me.NoteType, 4, ParameterDirection.Input)
        AddTxParameterSptx("@AccountingDocumentId", System.Data.SqlDbType.Int, 53, 4, ParameterDirection.Input)
        'AddTxParameterSpDec("@Value", System.Data.SqlDbType.Decimal, 9, CDec(dr.Item("ValorAplicado")), CType(10, Byte), CType(2, Byte))
        AddTxParameterSpDec("@Value", System.Data.SqlDbType.Decimal, 12, CDec(dr.Item("ValorAplicado")), 18, 2)
        AddTxParameterSptx("@DateMovement", System.Data.SqlDbType.DateTime, Me.NoteDate, 8, ParameterDirection.Input)
        AddTxParameterSptx("@DocumentNumber", System.Data.SqlDbType.VarChar, Me.NumberNote, 50, ParameterDirection.Input)
        AddTxParameterSptx("@CoinIataCode", System.Data.SqlDbType.VarChar, Me.CoinIATACode, 3, ParameterDirection.Input)
        AddTxParameterSptx("@InvoiceId", System.Data.SqlDbType.Int, CInt(dr.Item("InvoiceId")), 4, ParameterDirection.Input)
        '''If Me.NoteCause = enNoteCause.OtherNoted Then
        '''    AddTxParameterSptx("@Operator", System.Data.SqlDbType.Char, "+", 1, ParameterDirection.Input)
        '''Else
        '''    AddTxParameterSptx("@Operator", System.Data.SqlDbType.Char, "-", 1, ParameterDirection.Input)
        '''End If
        '' ----> Falta incluir las notas debito
        AddTxParameterSptx("@Operator", System.Data.SqlDbType.Char, "-", 1, ParameterDirection.Input)
        AddTxParameterSptx("@TravelAgyBranchId", System.Data.SqlDbType.Int, Me.TravelAgencyBranchID, 4, ParameterDirection.Input)

        Dim oParamo As New SqlClient.SqlParameter("@intTreasuryDocumentId", System.Data.SqlDbType.Int, 4)
        oParamo.Value = Me.ID
        oParams.Add(oParamo)

        Return oParams
    End Function

    Private Function CreateMovementParamsD(ByVal dr As DataRow) As Collection
        oParams = New Collection
        AddTxParameterSptx("@InvoiceNumber", System.Data.SqlDbType.VarChar, dr.Item("InvoiceNumber"), 51, ParameterDirection.Input)
        ''AddTxParameterSptx("@AccountingDocumentId", System.Data.SqlDbType.Int, Me.NoteType, 4, ParameterDirection.Input)
        AddTxParameterSptx("@AccountingDocumentId", System.Data.SqlDbType.Int, 51, 4, ParameterDirection.Input)
        'AddTxParameterSpDec("@Value", System.Data.SqlDbType.Decimal, 9, CDec(dr.Item("ValorAplicado")), 18, 2)
        AddTxParameterSpDec("@Value", System.Data.SqlDbType.Decimal, 12, CDec(dr.Item("ValorAplicado")), 18, 2)
        AddTxParameterSptx("@DateMovement", System.Data.SqlDbType.DateTime, Me.NoteDate, 8, ParameterDirection.Input)
        AddTxParameterSptx("@DocumentNumber", System.Data.SqlDbType.VarChar, Me.NumberNote, 50, ParameterDirection.Input)
        AddTxParameterSptx("@CoinIataCode", System.Data.SqlDbType.VarChar, Me.CoinIATACode, 3, ParameterDirection.Input)
        AddTxParameterSptx("@InvoiceId", System.Data.SqlDbType.Int, CInt(dr.Item("InvoiceId")), 4, ParameterDirection.Input)
        '''If Me.NoteCause = enNoteCause.OtherNoted Then
        '''    AddTxParameterSptx("@Operator", System.Data.SqlDbType.Char, "+", 1, ParameterDirection.Input)
        '''Else
        '''    AddTxParameterSptx("@Operator", System.Data.SqlDbType.Char, "-", 1, ParameterDirection.Input)
        '''End If
        '' ----> Falta incluir las notas debito
        AddTxParameterSptx("@Operator", System.Data.SqlDbType.Char, "+", 1, ParameterDirection.Input)
        AddTxParameterSptx("@TravelAgyBranchId", System.Data.SqlDbType.Int, Me.TravelAgencyBranchID, 4, ParameterDirection.Input)

        Dim oParamo As New SqlClient.SqlParameter("@intTreasuryDocumentId", System.Data.SqlDbType.Int, 4)
        oParamo.Value = Me.ID
        oParams.Add(oParamo)


        Return oParams
    End Function

    Private Function CreateCoutableMovement() As Collection
        oParams = New Collection
        AddTxParameterSptx("@DebitCreditNote", System.Data.SqlDbType.Int, Me.ID, 4, ParameterDirection.Input)
        Return oParams
    End Function

    Public Function LISTSUPPLIERINVOICE(ByVal Top10 As Boolean) As DataSet
        If Top10 Then
            Const TOPTEN As Integer = 2
            Return ListInvoice(Now, Now, TOPTEN)
        Else
            Const BYNUMBER As Integer = 1
            Return ListInvoice(Now, Now, BYNUMBER)
        End If
    End Function

    Public Function LISTSUPPLIERINVOICE(ByVal InDate As Date, ByVal endDate As Date) As DataSet
        Const RANGE As Integer = 3
        Return ListInvoice(InDate, endDate, RANGE)
    End Function

    Public Function ListBySupplier(ByVal intSupplierID As Integer) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intSupplierID", DbType.String, intSupplierID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_InvoiceBySupplier"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Return Nothing
        End If
    End Function

    Private Function ListInvoice(ByVal InitialDate As Date, ByVal EndDate As Date, ByVal QueryType As Integer) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@InitialDate", DbType.DateTime, InitialDate, ParameterDirection.Input)
        AddParameter("@EndDate", DbType.DateTime, EndDate, ParameterDirection.Input)
        AddParameter("@InvoiceNumber", DbType.String, Me.mstrInvoiceNumber, ParameterDirection.Input)
        AddParameter("@QueryType", DbType.Int32, QueryType, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_SupplierInvoice"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Return Nothing
        End If
    End Function

    Public Function List(ByVal bTop10 As Boolean) As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        If bTop10 = True Then '' Top 10
            AddParameter("@InitialDate", DbType.Date, Now, ParameterDirection.Input)
            AddParameter("@FinalyDate", DbType.Date, Now, ParameterDirection.Input)
            AddParameter("@NumberNote", DbType.String, "", ParameterDirection.Input)
            AddParameter("@AccDocumentID", DbType.Int32, 53, ParameterDirection.Input)
            AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@QueryType", DbType.Int32, 3, ParameterDirection.Input)
            AddParameter("@NoteType", DbType.Int32, Me.NoteType, ParameterDirection.Input)
        Else '' Numero de Nota
            AddParameter("@InitialDate", DbType.Date, Now, ParameterDirection.Input)
            AddParameter("@FinalyDate", DbType.Date, Now, ParameterDirection.Input)
            'AddParameter("@NumberNote", DbType.Int32, Me.NumberNote, ParameterDirection.Input)
            AddParameter("@NumberNote", DbType.String, Me.NumberNote, ParameterDirection.Input)
            AddParameter("@AccDocumentID", DbType.Int32, 53, ParameterDirection.Input)
            AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@QueryType", DbType.Int32, 1, ParameterDirection.Input)
            AddParameter("@NoteType", DbType.Int32, Me.NoteType, ParameterDirection.Input)
        End If
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_List_Note_Supplier"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ListDeb(ByVal bTop10 As Boolean) As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        If bTop10 = True Then '' Top 10
            AddParameter("@InitialDate", DbType.Date, Now, ParameterDirection.Input)
            AddParameter("@FinalyDate", DbType.Date, Now, ParameterDirection.Input)
            AddParameter("@NumberNote", DbType.String, "", ParameterDirection.Input)
            AddParameter("@AccDocumentID", DbType.Int32, 51, ParameterDirection.Input)
            AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@QueryType", DbType.Int32, 3, ParameterDirection.Input)
            AddParameter("@NoteType", DbType.Int32, Me.NoteType, ParameterDirection.Input)
        Else '' Numero de Nota
            AddParameter("@InitialDate", DbType.Date, Now, ParameterDirection.Input)
            AddParameter("@FinalyDate", DbType.Date, Now, ParameterDirection.Input)
            'AddParameter("@NumberNote", DbType.Int32, Me.NumberNote, ParameterDirection.Input)
            AddParameter("@NumberNote", DbType.String, Me.NumberNote, ParameterDirection.Input)
            AddParameter("@AccDocumentID", DbType.Int32, 51, ParameterDirection.Input)
            AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@QueryType", DbType.Int32, 1, ParameterDirection.Input)
            AddParameter("@NoteType", DbType.Int32, Me.NoteType, ParameterDirection.Input)
        End If
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_List_Note_SupplierDeb"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ListDeb(ByVal InitialDate As Date, ByVal EndDate As Date) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@InitialDate", DbType.Date, InitialDate, ParameterDirection.Input)
        AddParameter("@FinalyDate", DbType.Date, EndDate, ParameterDirection.Input)
        AddParameter("@NumberNote", DbType.String, "", ParameterDirection.Input)
        AddParameter("@AccDocumentID", DbType.Int32, 51, ParameterDirection.Input)
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@QueryType", DbType.Int32, 2, ParameterDirection.Input)
        AddParameter("@NoteType", DbType.Int32, Me.NoteType, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_List_Note_SupplierDeb"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function List(ByVal InitialDate As Date, ByVal EndDate As Date) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@InitialDate", DbType.Date, InitialDate, ParameterDirection.Input)
        AddParameter("@FinalyDate", DbType.Date, EndDate, ParameterDirection.Input)
        AddParameter("@NumberNote", DbType.String, "", ParameterDirection.Input)
        AddParameter("@AccDocumentID", DbType.Int32, 53, ParameterDirection.Input)
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@QueryType", DbType.Int32, 2, ParameterDirection.Input)
        AddParameter("@NoteType", DbType.Int32, Me.NoteType, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_List_Note_Supplier"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function LoadNote() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objParameters = New Collection
        AddParameter("@Id", DbType.Int16, Me.ID, ParameterDirection.Input)
        'AddParameter("@TravelAgyBranchId", DbType.Int16, Me.TravelAgencyBranchId, ParameterDirection.Input)
        ''If Me.NoteCause = enNoteCause.OtherNotec Or Me.NoteCause = enNoteCause.OtherNoted Then
        ''    objDatabase.SPName = "SP_LOAD_DETAILSOTHERNOTES"
        ''Else
        ''    objDatabase.SPName = "SP_LOAD_DETAILREEMBANDANUL"
        ''End If
        '' Falta incluir las NOTAS DEBITRO
        objDatabase.SPName = "SP_LOAD_NOTES_SUPPLIER"

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If


    End Function

    Public Function LoadFacturasAfectadas() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objParameters = New Collection
        AddParameter("@Id", DbType.Int16, Me.ID, ParameterDirection.Input)

        objDatabase.SPName = "sp_FacturasAfectadasNotasProveedor"

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function


    Public Function LoadNoteD() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objParameters = New Collection
        AddParameter("@Id", DbType.Int16, Me.ID, ParameterDirection.Input)
        objDatabase.SPName = "SP_LOAD_NOTES_SUPPLIERDEB"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
#End Region

End Class
