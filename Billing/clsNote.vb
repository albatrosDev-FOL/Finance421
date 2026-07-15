'Autor:             Ing. Elkin F. Ramirez 
'Fecha Creacion:    03/09/2004
'Proposito:         Manejo de Notas débito/crédito
' Static Model
Imports System.Configuration
Imports System.IO
Imports System.Linq
Imports System.Xml
Imports DB_Component_V2
Imports IntegraUtil
Imports WebServiceSupplierEB
Imports IntegraElectronicBilling
Imports IntegraServices
Imports IntegraServices.Mercado
Imports AmadeusLATAM.MBO.Model

Public Class clsNote

#Region "Variables"
    Private mblnNumeroManual As Boolean
    Private mintDocumentNumber As String
    Private mdsPaymentDetail As DataSet
    Private mdsNoteTaxes As DataSet
    Private mintInvoiceId As Integer
    Private menNoteType As enNoteType
    Private menNoteCause As enNoteCause
    Private mdatNoteDate As Date
    Private mintId As Integer
    Private mintIdnote As Integer
    Private mstrNumberNote As String
    Private mstrValue As String
    Private mstrUdlFileName As String
    Private objParameters As Collection
    Private mstrIataCode As String
    Private mintTravelAgencyBranchId As String
    Private mdsInvoice As DataTable
    Private mdsItinerary As DataTable
    Private moItinerary As Object
    Private mstrCoinIata As String
    Private mstrObservation As String
    Dim mintCustomerId As Integer
    Private mintConceptID As Integer = 3
    Dim oParams As Collection
    Dim interrorId As enError
    Dim mstrErrorDescription As String
    Dim dtTicket As DataTable
    Dim dsTaxesTicket As DataSet
    Dim dsTktAnul As DataSet
    Dim mintConcept As Integer
    Dim mintSettlement As Integer
    Dim booCreateRc As Boolean
    Dim intThirdParty As Integer
    Dim mstrAmount As String
    Dim dtDateF As DateTime
    Dim booPenalidad As Boolean
    Dim booDescuento As Boolean
    Dim intSubProductId As Integer
    Dim gintDecimalPrecision As Integer
    Dim intManual As Integer
    Dim mstrSerie As String
    Dim mstrNumber As String
    Dim decBase As Decimal
    Dim decTRM As Decimal
    Dim mblnVerReembolsoenReporte As Boolean 'Add Sandra 03032006
#End Region
    Private mstrAccountNumber As String
    Private mstrAccountNumberID As String
    Private mdtmDate As DateTime
    Private gstrUsuario As String
    Private isElectronicEB As Boolean
    Private idTypeEB As Int32
    Private CUFE As New Integra_Base.Integra_Base.CUFE
    Private nit As String = ""
    'CJAramillo [EB]
    Public Uuid As String = ""
    Private clearCufePhase2 As String = ""
    Private _phase As Integer
     Private _ContingencyValue As Integer



#Region "Properties"

    Public Property AccountNumber() As String
        Get
            Return mstrAccountNumber
        End Get
        Set(ByVal Value As String)
            mstrAccountNumber = Value
        End Set
    End Property
    Public Property DocumentNumber() As String
        Get
            Return mintDocumentNumber
        End Get
        Set(ByVal Value As String)
            mintDocumentNumber = Value
        End Set
    End Property
    Public Property AccountNumberID() As String
        Get
            Return mstrAccountNumberID
        End Get
        Set(ByVal Value As String)
            mstrAccountNumberID = Value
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


    Public Property CrearDeposito() As Boolean
        Get
            Return booCreateRc
        End Get
        Set(ByVal Value As Boolean)
            booCreateRc = Value
        End Set
    End Property

    Public Property Penalidad() As Boolean
        Get
            Return booPenalidad
        End Get
        Set(ByVal Value As Boolean)
            booPenalidad = Value
        End Set
    End Property
    Public Property Descuento() As Boolean
        Get
            Return booDescuento
        End Get
        Set(ByVal Value As Boolean)
            booDescuento = Value
        End Set
    End Property

    Public Property dsPaymentDetail() As DataSet
        Get
            Return mdsPaymentDetail
        End Get
        Set(ByVal Value As DataSet)
            mdsPaymentDetail = Value
        End Set
    End Property
    Public Property Base() As Decimal
        Get
            Return decBase
        End Get
        Set(ByVal Value As Decimal)
            decBase = Value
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
    Public Property SubProductId() As Integer
        Get
            Return intSubProductId
        End Get
        Set(ByVal Value As Integer)
            intSubProductId = Value
        End Set
    End Property

    Public Property Amount() As String
        Get
            Return mstrAmount

        End Get
        Set(ByVal Value As String)
            mstrAmount = Value
        End Set
    End Property

    Public Property ThirdPartyId() As Integer
        Get
            Return intThirdParty
        End Get
        Set(ByVal Value As Integer)
            intThirdParty = Value
        End Set
    End Property
    Public Property tktAnul() As DataSet
        Get
            Return dsTktAnul
        End Get
        Set(ByVal Value As DataSet)
            dsTktAnul = Value
        End Set
    End Property

    Public Property TaxesTicket() As DataSet
        Get
            Return dsTaxesTicket
        End Get
        Set(ByVal Value As DataSet)
            dsTaxesTicket = Value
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
    Public Property TravelAgencyBranchId() As Integer
        Get
            Return mintTravelAgencyBranchId
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyBranchId = Value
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
    Public Property Serie() As String
        Get
            Return mstrSerie
        End Get
        Set(ByVal Value As String)
            mstrSerie = Value
        End Set
    End Property
    Public Property Number() As String
        Get
            Return mstrNumber
        End Get
        Set(ByVal Value As String)
            mstrNumber = Value
        End Set
    End Property
    Public Property Usuario() As String
        Get
            Return gstrUsuario
        End Get
        Set(ByVal Value As String)
            gstrUsuario = Value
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
    Public Property DateNote() As DateTime
        Get
            Return mdtmDate
        End Get
        Set(ByVal Value As DateTime)
            mdtmDate = Value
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
    Public Property Id() As Integer
        Get
            Return mintId
        End Get
        Set(ByVal Value As Integer)
            mintId = Value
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
    Public Property NoteDate() As Date
        Get
            Return mdatNoteDate
        End Get
        Set(ByVal Value As Date)
            mdatNoteDate = Value
        End Set
    End Property
    Public Property NoteCause() As enNoteCause
        Get
            Return menNoteCause
        End Get
        Set(ByVal Value As enNoteCause)
            menNoteCause = Value
        End Set
    End Property



    Public Property NoteType() As enNoteType
        Get
            Return menNoteType
        End Get
        Set(ByVal Value As enNoteType)
            menNoteType = Value
        End Set
    End Property
    Public Property InvoiceId() As Integer
        Get
            Return mintInvoiceId
        End Get
        Set(ByVal Value As Integer)
            mintInvoiceId = Value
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
    Public Property UdlFileName() As String
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value As String)
            mstrUdlFileName = Value
        End Set
    End Property
    Private Property NoteTaxes() As DataSet
        Get
            Return mdsNoteTaxes
        End Get
        Set(ByVal Value As DataSet)
            mdsNoteTaxes = Value
        End Set
    End Property
    Public Property CoinIata() As String
        Get
            Return (mstrCoinIata)

        End Get
        Set(ByVal Value As String)
            mstrCoinIata = Value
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
    Public Property CustomerId() As Integer
        Get
            Return mintCustomerId
        End Get
        Set(ByVal Value As Integer)
            mintCustomerId = Value
        End Set
    End Property
    Public Property DBError() As String
        Get

        End Get
        Set(ByVal Value As String)

        End Set
    End Property
    Public Property DBErrorId() As Integer
        Get

        End Get
        Set(ByVal Value As Integer)

        End Set
    End Property
    Public Property Itinerary() As Object
        Get
            Return moItinerary

        End Get
        Set(ByVal Value As Object)
            moItinerary = Value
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

    Public Property VerReembolsoenReporte() As Boolean 'Add Sr 03032006
        Get
            Return mblnVerReembolsoenReporte
        End Get
        Set(ByVal Value As Boolean)
            mblnVerReembolsoenReporte = Value
        End Set
    End Property

    Public Property IsElectronic_EB As Boolean
        Get
            Return isElectronicEB
        End Get
        Set(value As Boolean)
            isElectronicEB = value
        End Set
    End Property


    Public Property IdType_EB As Integer
        Get
            Return idTypeEB
        End Get
        Set(value As Integer)
            idTypeEB = value
        End Set
    End Property

    'CJaramillo [EB]
    Private ObjElectronicBilling As ElectronicBilling
    Public Property ElectronicBilling() As ElectronicBilling
        Get
            Return ObjElectronicBilling
        End Get
        Set(ByVal value As ElectronicBilling)
            ObjElectronicBilling = value
        End Set
    End Property

    Public Property Phase As Integer
        Get
            Return _phase
        End Get
        Set(value As Integer)
            _phase = value
        End Set
    End Property

    Public Property ContingencyValue As Integer
        Get
            Return _ContingencyValue
        End Get
        Set(value As Integer)
            _ContingencyValue = value
        End Set
    End Property
#End Region

    Public Enum enNoteType
        Debit = 2
        Credit = 3
    End Enum
    Public Enum enNoteCause
        AnulFactura = 1
        AnultktFacturado = 2
        Reembolso = 3
        OtherNotec = 4
        OtherNoted = 5
    End Enum
    Public Enum enError
        SaveUpdateItinerary
        SaveUpdateStock
        SaveInsertDebitCreditNote
        SaveInsertDebitCreditNoteDetail
        SaveFileTaxesNote
        SaveUpdateBalance
        UpdateStock
        SaveInsertMovement
        SaveInsertCountableMovement
        SaveFileDetail
        SaveInsertThirdPartyDeposits
        SaveInsertThirdPartyDepositsMovement
        SaveInsertCountableMovementDeposit
        SaveInsertCountableMovementPenalty
        NumerodeNotayaExiste
        NoError
    End Enum

    Public Function notExistConsecutiveDebitNotes() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim hasConsecutiveEB As New Boolean
        hasConsecutiveEB = False
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_HasConsecutiveEBDebitNotes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            If (objDatabase.Dataset.Tables(0).Rows.Count > 0) Then
                hasConsecutiveEB = True
            End If

        End If
        Return hasConsecutiveEB
    End Function

    Public Function Save(ByVal CreatorUser As String) As Boolean
        Dim Result As Boolean
        Dim drNumberInvoice As DataRow
        Dim MoveCollection As Collection
        Dim I As Integer
        Dim dr As DataRow
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUdlFileName
        If odb.OpenCx_Tx() Then
            odb.BeginTrans()
            Try

                'Step 1 Insert DebitCreditNote OK!
                Me.ErrorID = enError.SaveInsertDebitCreditNote
                If Me.NoteCause = enNoteCause.OtherNoted Then
                    odb.SPName = "SP_INSERT_DEBITCREDITNOTE_BYDEBIT"
                Else
                    odb.SPName = "SP_INSERT_DEBITCREDITNOTE"
                End If

                odb.ExecuteSP_Tx(CreateNoteParams, False)
                Me.NumberNote = oParams.Item(5).Value
                Me.Id = oParams.Item(7).Value
                Me.IdNote = oParams.Item(7).Value
                If Me.Id = 0 Then
                    Me.ErrorID = enError.NumerodeNotayaExiste
                    Me.ErrorDescription = "Numero de Nota Ya Existe. Por favor verifique el consecutivo"
                    Return False
                End If

                ''Step 2 Insert DebitCreditNoteDetail
                '' Change State in FileDetailId
                For Each dr In dtTicket.Rows
                    dr.Item("DebitCreditNoteId") = Me.Id
                    dr.Item("NoteCauseId") = Me.NoteCause
                    dr.Item("SettlementId") = Me.Settlement
                Next

                'Dim dtTicketsClone As DataTable
                'dtTicketsClone = New DataTable
                'dtTicketsClone = dtTicket.Clone()
                'For Each dr In dtTicket.Rows
                '    Dim drRow As DataRow = dtTicketsClone.NewRow()
                '    For index As Integer = 0 To dtTicket.Columns.Count - 1
                '        drRow(index) = dr(index)
                '    Next
                '    dtTicketsClone.Rows.Add(drRow)
                'Next


                'dtTicket.PrimaryKey = New DataColumn() {dtTicket.Columns("DebitCreditNoteId")}
                Me.ErrorID = enError.SaveInsertDebitCreditNoteDetail
                odb.InsertParameters = CreateDetailParams()
                odb.InsertSpName_Tx = "SP_INSERT_DEBITCREDITNOTEDETAIL"
                odb.UpdateDs(dtTicket, False)
                'odb.UpdateDs(dtTicketsClone, False)
                odb.UpdateParameters = Nothing


                ''Step 3 Inser NoteTaxes
                ''                If Me.NoteCause <> enNoteCause.OtherNotec Then
                If Me.NoteCause = enNoteCause.AnultktFacturado Or Me.NoteCause = enNoteCause.Reembolso Then
                    Me.ErrorID = enError.SaveFileTaxesNote
                    odb.InsertSpName_Tx = "SP_INSERT_NOTE_TAXES"
                    For I = 0 To dsTaxesTicket.Tables.Count - 1
                        odb.InsertParameters = Nothing
                        odb.InsertParameters = CreateTaxesNote()
                        odb.UpdateDs(dsTaxesTicket.Tables(I), False)
                    Next
                    odb.UpdateParameters = Nothing
                    odb.InsertParameters = Nothing

                End If

                If Me.NoteCause = enNoteCause.Reembolso Then

                    'STEP 4 Update Itinerary OK !
                    Me.ErrorID = enError.SaveUpdateItinerary
                    For I = 0 To Itinerary.GetLength(0) - 1
                        odb.UpdateParameters = CreateItineraryParams()
                        odb.UpdateSpName_Tx = "SP_UPDATEITINERARY"
                        odb.UpdateDs(Itinerary(I), False)
                        odb.UpdateParameters = Nothing
                    Next

                    odb.UpdateParameters = Nothing
                    odb.InsertParameters = Nothing

                    '' Procedimiento para actualizar STOCK DE TIQUETES
                    Me.ErrorID = enError.UpdateStock


                End If

                If Me.NoteCause = enNoteCause.OtherNoted Then
                    'Step 5 Update BalanceValue OK!
                    Me.ErrorID = enError.SaveUpdateBalance
                    odb.InsertParameters = CreateBalInvoiceParams()
                    odb.InsertSpName_Tx = "SP_UPDATE_BALANCE_BYNOTEDEBIT"
                    odb.UpdateDs(Me.InvoiceAsociate, False)

                    odb.UpdateParameters = Nothing
                    odb.InsertParameters = Nothing

                Else
                    'Step 5 Update BalanceValue OK!
                    Me.ErrorID = enError.SaveUpdateBalance
                    odb.InsertParameters = CreateBalInvoiceParams()
                    odb.InsertSpName_Tx = "SP_UPDATE_BALANCE"
                    odb.UpdateDs(Me.InvoiceAsociate, False)

                    odb.UpdateParameters = Nothing
                    odb.InsertParameters = Nothing
                End If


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
                Select Case Me.NoteCause
                    Case enNoteCause.AnulFactura
                        odb.SPName = "SP_INS_COUNT_MOV_FROM_NOTE" ' ANULACION TKT/RREMBOLSOS
                    Case enNoteCause.AnultktFacturado
                        odb.SPName = "SP_INS_COUNT_MOV_FROM_NOTE" ' ANULACION TKT/RREMBOLSOS
                    Case enNoteCause.Reembolso
                        odb.SPName = "SP_INS_COUNT_MOV_FROM_NOTE" ' ANULACION TKT/RREMBOLSOS
                    Case enNoteCause.OtherNotec
                        odb.SPName = "SP_INS_COUNT_MOV_FROM_OTHERNOTE"
                    Case enNoteCause.OtherNoted
                        odb.SPName = "SP_INS_COUNT_MOV_FROM_OTHERNOTEDB" 'OTRAS NOTAS DEBITO
                End Select
                odb.ExecuteSP_Tx(CreateCoutableMovement, False)
                odb.UpdateParameters = Nothing
                odb.InsertParameters = Nothing



                ' Step 8 Crea Deposito cliente cuando queda saldo en la Nota Credito
                Dim IntNoteId As Integer
                IntNoteId = Me.Id
                If Me.CrearDeposito = True Then '' Insert Deposito para Clientes 

                    Me.ErrorID = enError.SaveInsertThirdPartyDeposits
                    odb.SPName = "SP_INS_THIRDPARTYDEPOSITS_FROMNOTES"
                    odb.ExecuteSP_Tx(CreateThirdPartyDeposits, False)
                    Me.Id = oParams.Item(7).Value

                    Me.ErrorID = enError.SaveInsertThirdPartyDepositsMovement
                    odb.SPName = "SP_INS_THIRDPARTYDEPOSITSMOVEMENTS"
                    odb.ExecuteSP_Tx(CreateThirdPartyDepositsMovements, False)

                    odb.UpdateParameters = Nothing
                    odb.InsertParameters = Nothing
                    '' Contabiliza los DEPOSITOS de clientes

                    Me.ErrorID = enError.SaveInsertCountableMovementDeposit
                    odb.SPName = "SP_INS_COUNT_DEP_FROMNOTEs" ' Inserta movimiento contable de depositos
                    odb.ExecuteSP_Tx(CreateCoutableMovementDep, False)
                    odb.UpdateParameters = Nothing
                    odb.InsertParameters = Nothing

                End If
                Me.Id = IntNoteId


                If Me.Penalidad = True Then '' '' Contabiliza Penalidad por Reembolso
                    'Me.ErrorID = enError.SaveInsertCountableMovementPenalty
                    'odb.SPName = "SP_INS_COUNT_PENA_FROMNOTES" ' Inserta movimiento contable de la penalidad 
                    'odb.ExecuteSP_Tx(CreateCoutableMovementPena, False)
                    'odb.UpdateParameters = Nothing
                    'odb.InsertParameters = Nothing
                End If

                Dim oLOg As LogAuditoria.clsLog
                oLOg = New LogAuditoria.clsLog

                If Me.NoteCause = enNoteCause.OtherNoted Then
                    oLOg.UdlFileName = mstrUdlFileName
                    oLOg.DocumentValue = Me.NumberNote
                    oLOg.TypeCode = 144
                    oLOg.User = CreatorUser
                    oLOg.Save()
                Else
                    oLOg.UdlFileName = mstrUdlFileName
                    oLOg.DocumentValue = Me.NumberNote
                    oLOg.TypeCode = 141
                    oLOg.User = CreatorUser
                    oLOg.Save()
                End If



                If Me.CrearDeposito = True Then
                    oLOg = New LogAuditoria.clsLog
                    oLOg.UdlFileName = mstrUdlFileName
                    oLOg.DocumentValue = Me.NumberNote
                    oLOg.TypeCode = 143
                    oLOg.User = CreatorUser
                    oLOg.Save()
                End If

                'Antes de modificar el llamado de servicio para obtener UUID de alkosto
                'If (testConnectionWS() AndAlso generateCufeDummy()) Then

                '    odb.CommmitTrans()
                '    generateUUID()
                '    If Me.CrearDeposito = True Then '' Insert Deposito para Clientes 
                '        '  Me.SaveNewDeposito()
                '    End If

                '    Me.ErrorID = enError.NoError
                '    Result = True


                'Else
                '    odb.RollBackTrans()
                '    Result = False

                'End If

                'Si es alkosto de entrar por generateDummyCufe, si es por mercado  generateXMLInvoice  - [-Pendiente-EBSolucionado] - Se debe revisar los demas llamados de las notas 
                Dim uuid As String = ""
                Dim alkosto As Boolean = False
                If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                    If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                        alkosto = True
                    End If
                End If


                If Not GenerateUUIDV2(odb, False, alkosto, uuid) Then

                    ErrorDescription = "Error generando UUID"
                    Result = False
                    odb.RollBackTrans()
                Else
                    Result = True
                    Me.Uuid = uuid
                    odb.CommmitTrans()
                    Try

                        generateQrImage(Me.IdNote, False, alkosto, uuid)
                        If alkosto AndAlso _phase = 2 Then
                            SendXMLNotes()
                        End If
                    Catch ex As Exception
                        MsgBox("Error generando QR: " & ex.Message)
                    End Try
                End If
                'If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                '    If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                '        If (testConnectionWS() AndAlso generateDummyCufe()) Then
                '            odb.CommmitTrans()
                '            'CJaramillo Se envia el numero de la factura
                '            generateUUIDQr()
                '            Me.ErrorID = enError.NoError
                '            Result = True
                '        Else
                '            odb.RollBackTrans()
                '            Result = False
                '        End If
                '    Else
                '        odb.CommmitTrans()
                '        '[-Pendiente-EBSolucionado] - LLamado de UUID cuando no es alkosto
                '    End If
                'Else
                '    odb.CommmitTrans()
                '    '[-Pendiente-EBSolucionado] -LLamado de UUID cuando no es alkosto
                'End If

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

    Public Sub SendXMLNotes()

        Dim modelNotes As New ModelNotes With {
            .Note_id = Me.Id.ToString(),
            .NoteNumber = Me.NumberNote
        }
        modelNotes.setModel(_phase)
        modelNotes.updateProcessWS()
        modelNotes.callWs(_phase)
End Sub

    Private Function testConnectionWS() As Boolean
        Dim testCon As Boolean = True
        Dim GetCufe As New ClientWS
        Dim urlCufe As String
        Try
            urlCufe = GetCufe.getUrlWS(2, True)
            GetCufe.testConnection(urlCufe, 2)

        Catch ex As Exception
            testCon = False
            MsgBox(ex.Message)
        End Try
        Return testCon
    End Function
    Private Sub generateUUIDQr(cancelInvoice, dcNoteAlkosto)
        Dim uuid As String = ""
        Dim clear_uuid As String = ""
        Dim notetype As String = ""
        Try
            If Me.isElectronicEB Or (cancelInvoice And dcNoteAlkosto) Then

                If Me.NoteType = enNoteType.Credit Then
                    notetype = "Crédito"
                Else
                    notetype = "Débito"
                End If
                'Cjaramillo se incluye el numero de la nota debito o credito
                SetDataCUFE(Me.IdNote)
                clear_uuid = GeneraClearUUID(Me.IdNote)
                uuid = GeneraCUFE(Me.IdNote, Me.NumberNote)
                GenerateQR(uuid, clear_uuid, Me.IdNote, notetype)
            End If
        Catch ex As Exception
            Throw New Exception("Error generando cufe y QR: " + ex.Message)
        End Try
    End Sub
#Region "Cjaramillo [EB]"
    ''' <summary>
    ''' Genera el QR de una nota
    ''' </summary>
    ''' <param name="IdNote"></param>
    ''' <param name="cancelInvoice"></param>
    ''' <param name="dcNoteAlkosto"></param>
    ''' <param name="uuid"></param>
    Public Sub generateQrImage(ByVal IdNote As Integer, ByVal cancelInvoice As Boolean, ByVal dcNoteAlkosto As Boolean, ByVal uuid As String)
        Dim clear_uuid As String = ""
        Dim notetype As String = ""
        Try
            If Me.isElectronicEB Or (cancelInvoice And dcNoteAlkosto) Then

                If Me.NoteType = enNoteType.Credit Then
                    notetype = "Crédito"
                Else
                    notetype = "Débito"
                End If
                'Cjaramillo se incluye el numero de la nota debito o credito
                SetDataCUFE(IdNote)
                If _phase = 2 And dcNoteAlkosto Then
                    clear_uuid = clearCufePhase2
                Else
                    clear_uuid = GeneraClearUUID(IdNote)
                End If

                GenerateQR(uuid, clear_uuid, IdNote, notetype)
            End If
        Catch ex As Exception
            Throw New Exception("Error generando cufe y QR: " + ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Establece la conexion con el servicio para revisar su estado
    ''' </summary>
    ''' <param name="svcService"></param>
    ''' <param name="dsSupplier"></param>
    ''' <returns></returns>
    Private Function establishConnection(ByRef svcService As SvcElectronicBilling, ByRef dsSupplier As DataSet) As Boolean
        Try
            Dim supplier As Integer = 0
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection
            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_GetSupplierElectronicBilling"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.ExecuteSP(objParameters)
            dsSupplier = odb.Dataset

            If Not dsSupplier Is Nothing Then
                If dsSupplier.Tables.Count > 0 Then
                    supplier = Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("FE_SupplierID"))
                    Select Case supplier
                        Case SupplierType.Ptesa
                            svcService = New SvcPtesa(dsSupplier.Tables(0).Rows(0)("URL").ToString(), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutCufe")), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutGeneral")))
                        Case SupplierType.Innapsis
                            svcService = New SvcInnapsis(dsSupplier.Tables(0).Rows(0)("URL").ToString(), dsSupplier.Tables(0).Rows(0)("headerToken").ToString(), dsSupplier.Tables(0).Rows(0)("urlToken").ToString(), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutCufe")), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutGeneral")))
                    End Select
                End If
            End If
            Return svcService.VerifyStatusPage()
        Catch ex As Exception
            'MsgBox(ex.Message)
            Throw ex
            'Return False
        End Try
    End Function

    Private Sub DefineSupplierEB(documentId As Integer, invoice As Boolean)
        Try
            Dim supplier As Integer = 0
            Dim dsSupplier As DataSet
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection
            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_GetSupplierElectronicBilling"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.ExecuteSP(objParameters)
            dsSupplier = odb.Dataset
            If Not dsSupplier Is Nothing Then
                If dsSupplier.Tables.Count > 0 Then
                    supplier = Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("FE_SupplierID"))
                    Select Case supplier
                        Case SupplierType.Alkosto
                            ElectronicBilling = New ElectronicBillingAlkosto()
                        Case SupplierType.Ptesa
                            Dim objServicePtesa As SvcPtesa = New SvcPtesa(dsSupplier.Tables(0).Rows(0)("URL").ToString(), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutCufe")), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutGeneral")))
                            ElectronicBilling = New ElectronicBillingMercado(objServicePtesa, documentId, invoice, dsSupplier.Tables(0))
                        Case SupplierType.Innapsis
                            Dim objServiceInnapsis As SvcInnapsis = New SvcInnapsis(dsSupplier.Tables(0).Rows(0)("URL").ToString(), dsSupplier.Tables(0).Rows(0)("headerToken").ToString(), dsSupplier.Tables(0).Rows(0)("urlToken").ToString(), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutCufe")), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutGeneral")))
                            ElectronicBilling = New ElectronicBillingMercadoInnapsis(objServiceInnapsis, documentId, invoice, dsSupplier.Tables(0))
                    End Select
                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    ''' <summary>
    ''' Instacia el servicio del proveedor a utilizar
    ''' </summary>
    ''' <param name="documentId"></param>
    ''' <param name="invoice"></param>
    ''' <param name="dsSupplier"></param>
    ''' <param name="svcService"></param>
    Private Sub DefineSupplierEB(ByVal documentId As Integer, ByVal invoice As Boolean, ByVal dsSupplier As DataSet, ByVal svcService As SvcElectronicBilling, odb As DB_Component_V2.DataBaseCompV2.clsDbOperation)
        Try
            Dim supplier As Integer = 0
            If Not dsSupplier Is Nothing Then
                If dsSupplier.Tables.Count > 0 Then
                    supplier = Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("FE_SupplierID"))
                    Select Case supplier
                        Case SupplierType.Alkosto
                            ElectronicBilling = New ElectronicBillingAlkosto()
                        Case SupplierType.Ptesa
                            ElectronicBilling = New ElectronicBillingMercado(svcService, documentId, invoice, dsSupplier.Tables(0), odb)
                        Case SupplierType.Innapsis
                            ElectronicBilling = New ElectronicBillingMercadoInnapsis(svcService, documentId, invoice, dsSupplier.Tables(0), odb)
                    End Select
                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub



    ''' <summary>
    ''' Se tiene en cuenta la generacion de CUFE con las propiedades del XML
    ''' </summary>
    ''' <param name="cancelInvoice"></param>
    ''' <param name="dcNoteAlkosto"></param>
    ''' <param name="idProveedor"></param>
    ''' <param name="nameSpaceDoc"></param>
    ''' <param name="nameRoot"></param>
    ''' <param name="prefijo"></param>
    ''' <param name="nameSpaceRoot"></param>
    Private Sub createUUIDQr(cancelInvoice As Boolean, dcNoteAlkosto As Boolean, ByVal dsSupplier As DataSet, ByVal svcService As SvcElectronicBilling)
        Dim uuid As String = ""
        Dim clear_uuid As String = ""
        Dim notetype As String = ""
        Try
            If Me.isElectronicEB Or (cancelInvoice And dcNoteAlkosto) Then

                If Me.NoteType = enNoteType.Credit Then
                    notetype = "Crédito"
                Else
                    notetype = "Débito"
                End If
                'DefineSupplierEB(Me.IdNote, False, dsSupplier, svcService)
                'Cjaramillo se incluye el numero de la nota debito o credito
                SetDataCUFE(Me.IdNote)
                clear_uuid = GeneraClearUUID(Me.IdNote)
                'uuid = ElectronicBilling.GenerateCUFENote()
                'uuid = GeneraCUFE(Me.IdNote, Me.NumberNote)
                GenerateQR(uuid, clear_uuid, Me.IdNote, notetype)
            End If
        Catch ex As Exception
            Throw New Exception("Error generando cufe y QR: " + ex.Message)
        End Try
    End Sub

    Private Function generaCUFE(cancelInvoice As Boolean, dcNoteAlkosto As Boolean, ByVal dsSupplier As DataSet, ByVal svcService As SvcElectronicBilling, odb As DB_Component_V2.DataBaseCompV2.clsDbOperation, ByRef uuid As String) As Boolean
        Try
            'If Me.isElectronicEB Or (cancelInvoice And dcNoteAlkosto) Then
            DefineSupplierEB(Me.IdNote, False, dsSupplier, svcService, odb)
            uuid = ElectronicBilling.GenerateCUFENote(odb)
            'End If
            Return True
        Catch ex As Exception
            Throw New Exception("Error generando cufe y QR: " + ex.Message)
        End Try
    End Function

    ''' <summary>
    ''' Envia la representacion grafica de una factura
    ''' </summary>
    ''' <param name="type"></param>
    ''' <param name="archivo"></param>
    Public Sub generateGraphicRepresentation(ByVal type As Integer, ByVal archivo As Byte(), ByVal alkosto As Boolean,byval generate As Boolean)
        Try
            'CJAramillo 03/09/2019 Se incluye validacion para 
            If alkosto Then
                If Uuid <> "" And Phase = 2 Then
                    SendGraphicRepresentationAlkosto(IdNote, archivo, type)

                End If

            Else
                If Not IsNothing(ElectronicBilling) Then
                    If ElectronicBilling.Cufe <> "" And Not IsNothing(ElectronicBilling.Cufe) Then
                        ElectronicBilling.SendGraphicRepresentation(type, archivo,generate)
                    End If
                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub




#End Region
#Region "Cjaramillo"

    Private Sub SendGraphicRepresentationAlkosto(id As Integer, archivo As Byte(), type As Integer)
        Try
            Dim dsNote As DataSet
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection
            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_GetDataNoteAlkosto"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            AddParameter("@IdNote", DbType.Int32, id, ParameterDirection.Input)
            odb.ExecuteSP(objParameters)
            dsNote = odb.Dataset

            Dim GetCufe As New WebServiceSupplierEB.ClientWS
            GetCufe.SendGraphicRepresentation(dsNote, archivo, type)


        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    ''' <summary>
    ''' Se consultan los datos del CUFE
    ''' </summary>
    ''' <param name="noteID"></param>
    Private Sub SetDataCUFE(noteID As Integer)
        ' A traves de este metodo se genera el CUFE para la Fatruacion Electronica


        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dr As SqlClient.SqlDataReader

        objParameters = New Collection
        Try
            AddParameter("@noteId", DbType.Int64, noteID, ParameterDirection.Input)

            AddParameter("@phase", DbType.Int32, _phase, ParameterDirection.Input)



            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_GenerateCUFEDCNotes"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            If odb.ExecuteSP(objParameters) Then
                dr = odb.SqlDataReader
                If dr.Read Then
                    CUFE.numFactura = dr.Item("NumeroNota")
                    CUFE.fechFactura = dr.Item("FechaNota")
                    CUFE.valFactura = dr.Item("ValorSinImp")
                    CUFE.tipAquiriente = dr.Item("TipoAdq")
                    CUFE.numAdquiriente = dr.Item("DocAdquiriente")
                    CUFE.valImpuesto1 = dr.Item("ValorIva")
                    CUFE.valImpuesto2 = dr.Item("ValorOtrosImp")
                    CUFE.valImpuesto = dr.Item("ValNotImp")
                    CUFE.claTecnica = dr.Item("ClaveTecnica")
                    CUFE.codImpuesto1 = "01"
                    CUFE.codImpuesto2 = "02"
                    CUFE.codImpuesto3 = "03"
                    CUFE.valImpuesto3 = "0.00"
                       CUFE.HourNote = dr.Item("HorFac").ToString()
                    nit = dr.Item("Nit")
                    If _phase = 2 Then
                        CUFE.HourNote = dr.Item("HorFac").ToString()
                        CUFE.Urlqr = dr.Item("UrlQr").ToString()
                    End If
                    dr = Nothing
                End If
            End If
            odb = Nothing

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub
    ''' <summary>
    ''' Genera el UUID de una factura y realiza el commit de la transaccion
    ''' </summary>
    ''' <param name="odb"></param>
    ''' <returns></returns>
    Public Function GenerateUUID(odb As DB_Component_V2.DataBaseCompV2.clsDbOperation, cancelInvoice As Boolean)
        Try
            Dim dsSupplier As DataSet
            Dim svcService As SvcElectronicBilling
            If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                    If (testConnectionWS() AndAlso generateDummyCufe()) Then
                        odb.CommmitTrans()
                        'CJaramillo Se envia el numero de la factura
                        generateUUIDQr(cancelInvoice, True)
                        Me.ErrorID = enError.NoError
                    Else
                        odb.RollBackTrans()
                        Return False
                    End If
                Else
                    'odb.CommmitTrans()
                    'DefineSupplierEB(Me.IdNote, False)
                    'createUUIDQr(cancelInvoice, True)

                    If (establishConnection(svcService, dsSupplier)) Then
                        odb.CommmitTrans()
                        'DefineSupplierEB(Me.Id, True)
                        'DefineSupplierEB(Me.IdNote, False, dsSupplier, svcService)
                        createUUIDQr(cancelInvoice, False, dsSupplier, svcService)
                    Else
                        odb.RollBackTrans()
                        Return False
                    End If

                    '[-Pendiente-EBSolucionado] - LLamado de UUID cuando no es alkosto
                End If
            Else
                'odb.CommmitTrans()
                'DefineSupplierEB(Me.IdNote, False)
                'createUUIDQr(cancelInvoice, True)

                If (establishConnection(svcService, dsSupplier)) Then
                    odb.CommmitTrans()
                    'DefineSupplierEB(Me.Id, True)
                    'DefineSupplierEB(Me.IdNote, False, dsSupplier, svcService)
                    createUUIDQr(cancelInvoice, False, dsSupplier, svcService)
                Else
                    odb.RollBackTrans()
                    Return False
                End If

                '[-Pendiente-EBSolucionado] -LLamado de UUID cuando no es alkosto
            End If
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            'Throw ex
            Return False
        End Try
    End Function


    ''' <summary>
    ''' Genera el UUID de una factura y realiza el commit de la transaccion
    ''' </summary>
    ''' <param name="odb"></param>
    ''' <returns></returns>
    Public Function GenerateUUIDV2(odb As DB_Component_V2.DataBaseCompV2.clsDbOperation, ByVal cancelInvoice As Boolean, ByVal alkosto As Boolean, ByRef uuid As String) As Boolean
        Try
            If Me.isElectronicEB Or (cancelInvoice And alkosto) Then
                Dim dsSupplier As DataSet = New DataSet
                Dim svcService As SvcElectronicBilling

                'If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                If alkosto Then
                    If (generateDummyCufe()) Then

                        If GeneraCUFE(Me.IdNote, Me.NumberNote, odb, uuid) Then
                            Return True
                        Else
                            Return False
                        End If
                        'odb.CommmitTrans()
                        'CJaramillo Se envia el numero de la factura
                        'generateUUIDQr(cancelInvoice, True)
                        'Me.ErrorID = enError.NoError
                    Else
                        'odb.RollBackTrans()
                        Return False
                    End If
                Else
                    'odb.CommmitTrans()
                    'DefineSupplierEB(Me.IdNote, False)
                    'createUUIDQr(cancelInvoice, True)

                    If (establishConnection(svcService, dsSupplier)) Then
                        If generaCUFE(cancelInvoice, False, dsSupplier, svcService, odb, uuid) Then
                            Return True
                        Else
                            Return False
                        End If
                        'odb.CommmitTrans()
                        'DefineSupplierEB(Me.Id, True)
                        'DefineSupplierEB(Me.IdNote, False, dsSupplier, svcService)
                        'createUUIDQr(cancelInvoice, False, dsSupplier, svcService)
                    Else
                        'odb.RollBackTrans()
                        Return False
                    End If

                    '[-Pendiente-EBSolucionado] - LLamado de UUID cuando no es alkosto
                End If
                'Else
                '    'odb.CommmitTrans()
                '    'DefineSupplierEB(Me.IdNote, False)
                '    'createUUIDQr(cancelInvoice, True)

                '    If (establishConnection(svcService, dsSupplier)) Then
                '        If generaCUFE(cancelInvoice, False, dsSupplier, svcService, odb, uuid) Then
                '            Return True
                '        Else
                '            Return False
                '        End If
                '        'odb.CommmitTrans()
                '        'DefineSupplierEB(Me.Id, True)
                '        'DefineSupplierEB(Me.IdNote, False, dsSupplier, svcService)
                '        'createUUIDQr(cancelInvoice, False, dsSupplier, svcService)
                '    Else
                '        'odb.RollBackTrans()
                '        Return False
                '    End If

                '    '[-Pendiente-EBSolucionado] -LLamado de UUID cuando no es alkosto
                'End If
            End If

            Return True
        Catch ex As Exception
            'MsgBox(ex.Message)
            Throw ex
            'Return False
        End Try
    End Function




    ''' <summary>
    ''' Genera el UUID de una nota credito o debito
    ''' </summary>
    ''' <param name="NoteID"></param>
    ''' <param name="numberInvoice"></param>
    ''' <returns></returns>
    Public Function GeneraCUFE(ByVal NoteID As Integer, ByVal numberNote As String)

        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsXML As DataSet
        Dim objIntegraXML As IntegraUtil.ElectronicBillingXMLAlkosto = New ElectronicBillingXMLAlkosto()
        Dim xmlNote As XmlDocument
        Dim nameSpaceUrlAlkosto As String = ""
        Dim nameSpaceRootAlkosto As Integer = 1
        Dim timeOut As Integer = 5

        objParameters = New Collection

        Try
            AddParameter("@NoteId", DbType.Int64, NoteID, ParameterDirection.Input)
            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_loadInfoDCNoteXMLAlkosto"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            If odb.ExecuteSP(objParameters) Then
                dsXML = odb.Dataset
            End If
            odb = Nothing

            If (ConfigurationManager.AppSettings.AllKeys.Contains("NameSpaceUrlAlkosto")) Then
                nameSpaceUrlAlkosto = ConfigurationManager.AppSettings("NameSpaceUrlAlkosto").ToString()
            End If
            If (ConfigurationManager.AppSettings.AllKeys.Contains("NameSpaceRootAlkosto")) Then
                nameSpaceRootAlkosto = Convert.ToInt32(ConfigurationManager.AppSettings("NameSpaceRootAlkosto"))
            End If
            If (ConfigurationManager.AppSettings.AllKeys.Contains("TimeOutAlkosto")) Then
                timeOut = Convert.ToInt32(ConfigurationManager.AppSettings("TimeOutAlkosto"))
            Else
                timeOut = 5
            End If
            xmlNote = objIntegraXML.ObtenerXML("WS_FEGENERAR", "gen", nameSpaceUrlAlkosto, dsXML, If(nameSpaceRootAlkosto.Equals(1), True, False))
            Dim GetCufe As New WebServiceSupplierEB.ClientWS
            Return GetCufe.CreateCUFEWS(numberNote, xmlNote, 7, timeOut)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function


    ''' <summary>
    ''' Genera el UUID de una nota credito o debito teniendo en cuenta una transaccion
    ''' </summary>
    ''' <param name="NoteID"></param>
    ''' <param name="numberInvoice"></param>
    ''' <returns></returns>
    Public Function GeneraCUFE(ByVal NoteID As Integer, ByVal numberNote As String, ByVal odb As DB_Component_V2.DataBaseCompV2.clsDbOperation, ByRef cufe As String) As Boolean

        'Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsXML As DataSet
        Dim objIntegraXML As IntegraUtil.ElectronicBillingXMLAlkosto = New ElectronicBillingXMLAlkosto()
        Dim xmlNote As XmlDocument
        Dim nameSpaceUrlAlkosto As String = ""
        Dim nameSpaceRootAlkosto As Integer = 1
        Dim timeOut As Integer = 5

        objParameters = New Collection

        Try
            AddParameter("@NoteId", DbType.Int64, NoteID, ParameterDirection.Input)
            'AddParameter("@phase", DbType.Int64, _phase, ParameterDirection.Input)
            'odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            If _phase = 2 Then
                odb.SPName = "FE_loadInfoDCNoteXMLAlkostoPhase2"
            Else
                odb.SPName = "FE_loadInfoDCNoteXMLAlkosto"
            End If
            'odb.SPName = "FE_loadInfoDCNoteXMLAlkosto"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            If odb.ExecuteSP_Tx_Result(objParameters, False) Then
                dsXML = odb.Dataset
            End If
            odb = Nothing

            If (ConfigurationManager.AppSettings.AllKeys.Contains("NameSpaceUrlAlkosto")) Then
                nameSpaceUrlAlkosto = ConfigurationManager.AppSettings("NameSpaceUrlAlkosto").ToString()
            End If
            If (ConfigurationManager.AppSettings.AllKeys.Contains("NameSpaceRootAlkosto")) Then
                nameSpaceRootAlkosto = Convert.ToInt32(ConfigurationManager.AppSettings("NameSpaceRootAlkosto"))
            End If
            If (ConfigurationManager.AppSettings.AllKeys.Contains("TimeOutAlkosto")) Then
                timeOut = Convert.ToInt32(ConfigurationManager.AppSettings("TimeOutAlkosto"))
            Else
                timeOut = 5
            End If
            xmlNote = objIntegraXML.ObtenerXML("WS_FEGENERAR", "gen", nameSpaceUrlAlkosto, dsXML, If(nameSpaceRootAlkosto.Equals(1), True, False))
            Dim GetCufe As New WebServiceSupplierEB.ClientWS
            'Return GetCufe.CreateCUFEWS(numberNote, xmlNote, 7, timeOut)
            cufe = GetCufe.CreateCUFEWS(numberNote, xmlNote, 7, timeOut, True, _phase)
            clearCufePhase2 = GetCufe.ClearCufe
            Return True
        Catch ex As Exception
            'Throw New Exception(ex.Message)
            Throw ex
        End Try
    End Function
#End Region

    Private Function generateCufeDummy() As Boolean
        Dim getCufeDummy As New ClientWS
        Dim res As Boolean
        Try
            getCufeDummy.CreateCUFEDummyWSTest()
            res = True
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Return res
    End Function
#Region "CJaramillo"
    ''' <summary>
    ''' Realiza un llamado al servicio para identificar su estado
    ''' </summary>
    ''' <returns></returns>
    Private Function generateDummyCufe() As Boolean
        Dim getCufeDummy As New ClientWS
        Dim res As Boolean = False
        Try
            'getCufeDummy.CreateCUFEDummyWSTest()
            getCufeDummy.DummyWSPetition()
            res = True
        Catch ex As Exception
            'MsgBox(ex.Message)
            Throw ex
        End Try
        Return res
    End Function
#End Region


    Private Sub SaveNewDeposito()
        Dim objTreasury As New Treasury.Treasury.clsDeposits
        Try
            objTreasury.UdlFileName = mstrUdlFileName
            objTreasury.AccountingDocumentID = 4
            objTreasury.TravelAgencyBranchID = Me.TravelAgencyBranchId
            objTreasury.Value = CType(Me.Value, Decimal)
            objTreasury.ThirdPartyID = Me.intThirdParty
            objTreasury.TreasuryTransactionTypeID = 5 'Deposito a Clientes
            objTreasury.ConceptID = mintConceptID
            objTreasury.PaymentMethodID = 2
            'objTreasury.AuthorizationCode = ""
            objTreasury.AuthorizationCode = ""
            objTreasury.DocumentTypeID = 4
            objTreasury.DepositCoinIATACode = ReturnCoinIATACode(Me.AccountNumber)
            objTreasury.BankID = ReturnBankID(Me.AccountNumberID)
            objTreasury.AccountNumber = ReturnAccountNumber(Me.AccountNumberID)
            objTreasury.CompanyID = 1
            objTreasury.TRM = TRM
            objTreasury.PaymentDetail = mdsPaymentDetail
            objTreasury.Observation = ObservationNote
            objTreasury.InitialDate = Me.DateNote

            ''Consecutivo Manual
            objTreasury.DocumentNumber = NumeracionManual()

            objTreasury.Save(gstrUsuario)
            mintDocumentNumber = objTreasury.DocumentNumber
        Catch ex As Exception

        Finally
            objTreasury = Nothing
        End Try

    End Sub
    Private Function NumeracionManual() As String
        'verificamos si la numeración es manual

        Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments

        objAccountingDocuments.UdlFileName = mstrUdlFileName
        objAccountingDocuments.TravelAgencyBranchID = Me.TravelAgencyBranchId
        objAccountingDocuments.AccountingDocumentID = 4   '(Recibo de Caja)
        objAccountingDocuments.TravelAgencyBranchID = Me.TravelAgencyBranchId
        Try

            objAccountingDocuments.Load()
            mblnNumeroManual = objAccountingDocuments.Manual
        Catch ex As Exception
            Exit Function
        End Try
        If mblnNumeroManual Then
            ' objTreasury.Manual = 1
        Else
            'objTreasury.Manual = 0
        End If
        Dim strNumero As String = ""
        If mblnNumeroManual Then
            Dim message, title, defaultValue As String
            message = "Entre el número del Recibo"
            title = "Número"
            defaultValue = ""
            strNumero = InputBox(message, title, defaultValue)
            If Not IsNumeric(strNumero) Then  'que sea numerico
                MsgBox("El número del egreso no puede contener caracteres")
                Exit Function
            End If
            If Len(strNumero) = 0 Then
                MsgBox("Debe digitar el número del Recibo")
                Exit Function
            Else
                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
                objDatabase.SPName = "sp_getNumero"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@intTravelAgencyBranchID", DbType.Int32, Me.TravelAgencyBranchId, ParameterDirection.Input)
                AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                AddParameter("@intDocumento", DbType.Int32, 4, ParameterDirection.Input)
                AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim intEsta As Integer

                    intEsta = objParameters.Item(4).value()

                    If intEsta = 1 Then

                        MsgBox("El número del Recibo ya existe")
                        Exit Function

                    End If

                End If

                'objTreasury.DocumentNumber = Val(strNumero)

            End If
        End If
        ''''''''''''''  
        Dim intDN As Integer = 0
        If Len(strNumero) > 0 Then
            intDN = strNumero
        Else
            intDN = 0
        End If

        ''''''''''''''''''''''''''''''''''''''''''
        Return intDN
    End Function
    Function ReturnBankID(ByVal strString As String) As String
        Dim intPos As Integer
        Dim strBankID As String
        intPos = InStr(strString, "-")
        strBankID = Mid(strString, 1, intPos - 1)
        Return strBankID
    End Function
    Function ReturnCoinIATACode(ByVal strString As String) As String
        Dim intPos As Integer
        Dim intLen As Integer
        Dim strBankID As String
        intLen = Len(strString)
        intPos = InStr(strString, "-")
        strBankID = Mid(strString, intLen - 2, 3)
        Return strBankID
    End Function
    Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection, ByVal Size As Integer)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, Size)
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
    End Function
    Public Function VerifyIfDateClosed(ByVal dteFecha As String, ByVal mintAgencyBranchID As Integer, ByVal mstrAccountNumber As String) As Boolean
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUdlFileName
        Dim dsdatos As DataSet
        Dim objParameter As SqlClient.SqlParameter
        Dim intExists As Integer
        Dim blnResult As Boolean
        If odb.OpenCx_Tx() Then
            objParameters = New Collection
            Dim strAccountNumber As String
            'strAccountNumber = Me.ReturnAccountNumber(mstrAccountNumber)
            strAccountNumber = mstrAccountNumber
            AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
            AddParameter_PTX("@strcuenta", System.Data.SqlDbType.VarChar, strAccountNumber, ParameterDirection.Input, 50)
            AddParameter_PTX("@dteFechaEmision", System.Data.SqlDbType.DateTime, dteFecha, ParameterDirection.Input, 4)
            AddParameter_PTX("@intExists", System.Data.SqlDbType.Int, 0, ParameterDirection.InputOutput, 4)
            odb.SPName = "SP_VerifyIfTreasuryClosed"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If odb.ExecuteSP(objParameters) Then
                dsdatos = odb.Dataset
            Else
                Throw New System.Exception(odb.ErrorNumber.ToString + " " + odb.ErrorDescription)
                Return False
            End If
            objParameter = objParameters.Item(objParameters.Count)
            intExists = CInt(objParameter.Value)

            If intExists <= 0 Then
                blnResult = False
            Else
                blnResult = True
            End If
            objParameters = Nothing
            odb = Nothing
            Return blnResult

        End If


    End Function
    Public Function VerifyIfClosed(ByVal dteFecha As String, ByVal mintAgencyBranchID As Integer, ByVal mstrAccountNumber As String, intID As Integer) As Boolean
        Dim objTreasury As New Treasury.clsClosing
        Try
            With objTreasury
                '.UdlFileName = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUdlFileName
                .UdlFileName = mstrUdlFileName
                .AgencyBranchID = mintAgencyBranchID
                .AccountNumber = Me.AccountNumber
                .DateIssue = dteFecha
                .TreasuryAccountsID = intID

            End With

            Return objTreasury.VerifyIFClosedNew()
        Catch ex As Exception
            MsgBox(ex.ToString)
            Return True
        Finally
            objTreasury = Nothing
        End Try
    End Function
    'Public Function VerifyIfClosed(ByVal dteFecha As String, ByVal mintAgencyBranchID As Integer, ByVal mstrAccountNumber As String) As Boolean
    '    Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
    '    odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUdlFileName
    '    Dim dsdatos As DataSet
    '    Dim objRow As DataRow
    '    Dim blnVal As Boolean = False
    '    If odb.OpenCx_Tx() Then

    '        objParameters = New Collection
    '        Dim strAccountNumber As String
    '        'strAccountNumber = Me.ReturnAccountNumber(mstrAccountNumber)
    '        strAccountNumber = mstrAccountNumber
    '        AddParameter_PTX("@datDate", System.Data.SqlDbType.DateTime, dteFecha, ParameterDirection.Input, 4)
    '        AddParameter_PTX("@intBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
    '        'AddParameter_PTX("@strcuenta", System.Data.SqlDbType.VarChar, strAccountNumber, ParameterDirection.Input, 50)
    '        AddParameter_PTX("@intExists", System.Data.SqlDbType.Int, 0, ParameterDirection.Output, 4)
    '        odb.SPName = "Sp_VerifyIfDateClosedOld"
    '        odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    '        If odb.ExecuteSP(objParameters) Then
    '            dsdatos = odb.Dataset
    '        Else
    '            Throw New System.Exception(odb.ErrorNumber.ToString + " " + odb.ErrorDescription)
    '            Return False
    '        End If

    '        If Not IsNothing(odb) Then
    '            If dsdatos.Tables(0).Rows.Count <> 0 Then
    '                objRow = dsdatos.Tables(0).Rows.Item(0)
    '                If dsdatos.Tables(0).Rows.Count <> 0 Then
    '                    objRow = dsdatos.Tables(0).Rows.Item(0)
    '                    blnVal = CBool(objRow.Item("Exist"))

    '                End If
    '            End If
    '        End If
    '        odb = Nothing

    '    End If
    '    Return blnVal


    'End Function
    Function ReturnAccountNumber(ByVal strString As String) As String

        Dim intPos As Integer
        Dim intLen As Integer
        Dim strBankID As String
        intLen = Len(strString)
        intPos = InStr(strString, "-")
        strBankID = Mid(strString, intPos + 1, intLen - intPos)
        Return strBankID

    End Function
    Private Function CreateItineraryParams() As Collection
        oParams = New Collection
        AddTxParameter("@ID", System.Data.SqlDbType.Int, 4, "Id")
        AddTxParameter("@Refund", System.Data.SqlDbType.Bit, 1, "Refund")
        Return oParams
    End Function

    Private Function CreateNoteParams() As Collection
        oParams = New Collection
        AddTxParameterSptx("@AccDocumentId", System.Data.SqlDbType.Int, Me.NoteType, 4, ParameterDirection.Input)
        AddTxParameterSpDec("@Value", System.Data.SqlDbType.Decimal, 9, CDec(Me.Value), CType(18, Byte), CType(4, Byte))
        AddTxParameterSptx("@NoteDate", System.Data.SqlDbType.DateTime, Me.NoteDate, 8, ParameterDirection.Input)
        AddTxParameterSptx("@DocStateId", System.Data.SqlDbType.Int, 1, 4, ParameterDirection.Input)
        AddTxParameterSptx("@NoteNumber", System.Data.SqlDbType.VarChar, Me.NumberNote, 20, ParameterDirection.InputOutput)
        AddTxParameterSptx("@TravelAgyBranchId", System.Data.SqlDbType.Int, Me.TravelAgencyBranchId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@NoteId", System.Data.SqlDbType.Int, 0, 4, ParameterDirection.ReturnValue)
        AddTxParameterSptx("@CustomerId", System.Data.SqlDbType.Int, Me.CustomerId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@Coin", System.Data.SqlDbType.VarChar, Me.CoinIata, 4, ParameterDirection.Input)
        AddTxParameterSptx("@Observation", System.Data.SqlDbType.VarChar, Me.ObservationNote, 200, ParameterDirection.Input)
        ' add manuel
        AddTxParameterSptx("@blnManual", System.Data.SqlDbType.Bit, Me.Manual, 1, ParameterDirection.Input)
        AddTxParameterSpDec("@TRM", System.Data.SqlDbType.Decimal, 9, CDec(Me.TRM), CType(18, Byte), CType(4, Byte))
        ' add Sandra 03032006
        AddTxParameterSptx("@blnVerReembolsoEnReporte", System.Data.SqlDbType.Bit, Me.mblnVerReembolsoenReporte, 1, ParameterDirection.Input)
        If Me.isElectronicEB Then
            AddTxParameterSptx("@IS_INVOICE_EB", System.Data.SqlDbType.Bit, 1, 1, ParameterDirection.Input)
            AddTxParameterSptx("@typeEB", System.Data.SqlDbType.Int, Me.idTypeEB, 1, ParameterDirection.Input)
        End If
        Return oParams
    End Function

    Private Function CreateThirdPartyDeposits() As Collection
        oParams = New Collection
        AddTxParameterSptx("@NoteDate", System.Data.SqlDbType.DateTime, Me.NoteDate, 8, ParameterDirection.Input)
        AddTxParameterSptx("@ThirdPartyId", System.Data.SqlDbType.Int, Me.ThirdPartyId, 4, ParameterDirection.Input)
        AddTxParameterSpDec("@Value", System.Data.SqlDbType.Decimal, 9, CDec(Me.Amount), CType(18, Byte), CType(4, Byte))
        AddTxParameterSptx("@Coin", System.Data.SqlDbType.VarChar, Me.CoinIata, 4, ParameterDirection.Input)
        AddTxParameterSptx("@NoteNumber", System.Data.SqlDbType.VarChar, Me.NumberNote, 20, ParameterDirection.Input)
        AddTxParameterSptx("@TravelAgyBranchId", System.Data.SqlDbType.Int, Me.TravelAgencyBranchId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@DepositId", System.Data.SqlDbType.Int, 0, 4, ParameterDirection.ReturnValue)
        Return oParams
    End Function

    Private Function CreateCoutableMovement() As Collection
        oParams = New Collection
        AddTxParameterSptx("@DebitCreditNote", System.Data.SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
        'insert teh ticket or vaucher number
        Select Case Me.NoteCause
            Case enNoteCause.AnulFactura
                AddTxParameterSptx("@tkt", System.Data.SqlDbType.VarChar, Me.tktAnul.Tables(0).Rows(0).Item(1) & "-" & Me.tktAnul.Tables(0).Rows(0).Item(2), 50, ParameterDirection.Input) ' ANULACION TKT/RREMBOLSOS
            Case enNoteCause.AnultktFacturado
                AddTxParameterSptx("@tkt", System.Data.SqlDbType.VarChar, Me.tktAnul.Tables(0).Rows(0).Item(1) & "-" & Me.tktAnul.Tables(0).Rows(0).Item(2), 50, ParameterDirection.Input) ' ANULACION TKT/RREMBOLSOS
            Case enNoteCause.Reembolso
                AddTxParameterSptx("@tkt", System.Data.SqlDbType.VarChar, Me.tktAnul.Tables(0).Rows(0).Item(1) & "-" & Me.tktAnul.Tables(0).Rows(0).Item(2), 50, ParameterDirection.Input) ' ANULACION TKT/RREMBOLSOS
        End Select

        Return oParams
    End Function
    Private Function CreateCoutableMovementDep() As Collection
        oParams = New Collection
        AddTxParameterSptx("@DebitCreditNote", System.Data.SqlDbType.Int, Me.IdNote, 4, ParameterDirection.Input)
        AddTxParameterSptx("@TravelAgencyBranchId", System.Data.SqlDbType.Int, Me.TravelAgencyBranchId, 4, ParameterDirection.Input)
        'insert teh ticket or vaucher number
        Select Case Me.NoteCause
            Case enNoteCause.AnulFactura
                AddTxParameterSptx("@tkt", System.Data.SqlDbType.VarChar, Me.tktAnul.Tables(0).Rows(0).Item(1) & "-" & Me.tktAnul.Tables(0).Rows(0).Item(2), 50, ParameterDirection.Input) ' ANULACION TKT/RREMBOLSOS
            Case enNoteCause.AnultktFacturado
                AddTxParameterSptx("@tkt", System.Data.SqlDbType.VarChar, Me.tktAnul.Tables(0).Rows(0).Item(1) & "-" & Me.tktAnul.Tables(0).Rows(0).Item(2), 50, ParameterDirection.Input) ' ANULACION TKT/RREMBOLSOS
            Case enNoteCause.Reembolso
                AddTxParameterSptx("@tkt", System.Data.SqlDbType.VarChar, Me.tktAnul.Tables(0).Rows(0).Item(1) & "-" & Me.tktAnul.Tables(0).Rows(0).Item(2), 50, ParameterDirection.Input) ' ANULACION TKT/RREMBOLSOS
            Case Else
                AddTxParameterSptx("@tkt", System.Data.SqlDbType.VarChar, "", 50, ParameterDirection.Input)

        End Select
        'AddTxParameterSptx("@tkt", System.Data.SqlDbType.VarChar, Me.tktAnul.Tables(0).Rows(0).Item(1) & "-" & Me.tktAnul.Tables(0).Rows(0).Item(2), 50, ParameterDirection.Input)
        Return oParams
    End Function
    Private Function CreateCoutableMovementPena() As Collection
        oParams = New Collection
        AddTxParameterSptx("@DebitCreditNote", System.Data.SqlDbType.Int, Me.IdNote, 4, ParameterDirection.Input)
        AddTxParameterSptx("@TravelAgencyBranchId", System.Data.SqlDbType.Int, Me.TravelAgencyBranchId, 4, ParameterDirection.Input)
        Return oParams
    End Function
    Private Function CreateThirdPartyDepositsMovements() As Collection
        oParams = New Collection
        AddTxParameterSptx("@ThirdPartyDepositId", System.Data.SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
        AddTxParameterSpDec("@Value", System.Data.SqlDbType.Decimal, 9, CDec(Me.Amount), CType(18, Byte), CType(4, Byte))
        AddTxParameterSptx("@AfectedDocumentNumber", System.Data.SqlDbType.VarChar, Me.NumberNote, 20, ParameterDirection.Input)
        AddTxParameterSptx("@Date", System.Data.SqlDbType.DateTime, Me.NoteDate, 8, ParameterDirection.Input)
        'AddTxParameterSptx("@Sign", System.Data.SqlDbType.VarChar, "+", 10, ParameterDirection.Input)
        Return oParams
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
        AddTxParameter("@Base", System.Data.SqlDbType.Decimal, 9, "Base")
        AddTxParameter("@TaxId", System.Data.SqlDbType.Int, 4, "TaxId")
        AddTxParameter("@TaxValue", System.Data.SqlDbType.Decimal, 9, "TaxValue")
        AddTxParameter("@OtherTaxId", System.Data.SqlDbType.Decimal, 9, "OtherTaxId")
        AddTxParameter("@OtherTaxValue", System.Data.SqlDbType.Decimal, 9, "OtherTaxValue")
        AddTxParameter("@taxRetID", System.Data.SqlDbType.Int, 4, "RetTaxId")
        AddTxParameter("@taxRetValue", System.Data.SqlDbType.Decimal, 9, "RetTaxValue")
        AddTxParameter("@taxICAID", System.Data.SqlDbType.Int, 4, "ICATaxId")
        AddTxParameter("@taxICAtValue", System.Data.SqlDbType.Decimal, 9, "ICATaxValue")
        AddTxParameter("@taxRetIVAID", System.Data.SqlDbType.Int, 4, "RetIVATaxId")
        AddTxParameter("@taxRetIVAValue", System.Data.SqlDbType.Decimal, 9, "RetIVATaxValue")


        Return oParams
    End Function



    Public Function LoadOtherTaxesNc() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadOtherTaxesOtherNotes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function LoadTaxesNc() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadTaxesOtherNotes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    Public Function LoadTaxesRetNc() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadTaxesRetOtherNotes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    Public Function LoadTaxesICANc() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadTaxesICAOtherNotes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    Public Function LoadTaxesRetIVANc() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadTaxesRetIVAOtherNotes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function


    Private Function CreateDetailParamsTreasury() As Collection
        oParams = New Collection
        AddTxParameterSptx("@DebitCreditNoteId", System.Data.SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
        AddTxParameterSpDec("@Value", System.Data.SqlDbType.Decimal, 9, CDec(Me.Amount), CType(18, Byte), CType(4, Byte))
        AddTxParameterSptx("@NoteCauseId", System.Data.SqlDbType.Int, Me.NoteCause, 4, ParameterDirection.Input)
        Return oParams
    End Function

    Private Function CreateTaxesNote() As Collection
        oParams = New Collection
        AddTxParameter("@TaxId", System.Data.SqlDbType.Int, 4, "TaxId")
        AddTxParameter("@Value", System.Data.SqlDbType.Decimal, 9, "Value")
        AddTxParameter("@FileDetailId", System.Data.SqlDbType.Int, 4, "Id")
        Return oParams
    End Function
    Private Function CreateMovementParams(ByVal dr As DataRow) As Collection
        oParams = New Collection
        AddTxParameterSptx("@InvoiceNumber", System.Data.SqlDbType.VarChar, dr.Item("InvoiceNumber"), 50, ParameterDirection.Input)
        AddTxParameterSptx("@AccountingDocumentId", System.Data.SqlDbType.Int, Me.NoteType, 4, ParameterDirection.Input)
        AddTxParameterSpDec("@Value", System.Data.SqlDbType.Decimal, 9, CDec(dr.Item("ValorAplicado")), CType(18, Byte), CType(4, Byte))
        AddTxParameterSptx("@DateMovement", System.Data.SqlDbType.DateTime, Me.NoteDate, 8, ParameterDirection.Input)
        AddTxParameterSptx("@DocumentNumber", System.Data.SqlDbType.VarChar, Me.NumberNote, 50, ParameterDirection.Input)
        AddTxParameterSptx("@CoinIataCode", System.Data.SqlDbType.VarChar, Me.CoinIata, 3, ParameterDirection.Input)
        AddTxParameterSptx("@InvoiceId", System.Data.SqlDbType.Int, CInt(dr.Item("InvoiceId")), 4, ParameterDirection.Input)
        If Me.NoteCause = enNoteCause.OtherNoted Then
            AddTxParameterSptx("@Operator", System.Data.SqlDbType.Char, "+", 1, ParameterDirection.Input)
        Else
            AddTxParameterSptx("@Operator", System.Data.SqlDbType.Char, "-", 1, ParameterDirection.Input)
        End If
        AddTxParameterSptx("@TravelAgyBranchId", System.Data.SqlDbType.Int, Me.TravelAgencyBranchId, 4, ParameterDirection.Input)

        Dim oParamo As New SqlClient.SqlParameter("@intTreasuryDocumentId", System.Data.SqlDbType.Int, 4)
        oParamo.Value = Me.Id
        oParams.Add(oParamo)

        Return oParams
    End Function
    Private Function CreateBalInvoiceParams() As Collection
        oParams = New Collection
        AddTxParameter("@InvoiceId", System.Data.SqlDbType.Int, 4, "InvoiceId")
        AddTxParameter("@Value", System.Data.SqlDbType.Decimal, 9, "ValorAplicado")
        AddTxParameter("@InvoiceNumber", System.Data.SqlDbType.VarChar, 15, "InvoiceNumber")
        'AddTxParameter("@InvoiceNumber", System.Data.SqlDbType.Int, 4, "InvoiceNumber")
        Return oParams

    End Function

    Private Function CreateFileDetailParams() As Collection
        oParams = New Collection
        AddTxParameter("@FileDetailID", System.Data.SqlDbType.Int, 4, "FileDetailId")
        Return oParams
    End Function
    Private Function AddTxParameter(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
        oParams.Add(oParam)
    End Function

    Private Function AddTxParameterSpDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, _
                    ByVal Value As Object, ByVal Pres As Byte, ByVal Scale As Byte)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Precision = Pres
        oParam.Scale = Scale
        oParam.Value = Value
        oParams.Add(oParam)
    End Function
    Private Function AddTxParameterSptx(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As Object, ByVal size As Integer, ByVal Direction As Data.ParameterDirection)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Value = Value
        oParam.Direction = Direction
        oParams.Add(oParam)
    End Function

    Public Function ValidatePrint(ByVal gintTravelAgencyBranchID As Integer) As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@TRAVELAGYBRANCHID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@noteid", DbType.Int32, Id, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_ValidateNotesPrint"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function Cancel(ByVal Usuario As String) As Boolean

        Dim oDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        oDb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        oParams = New Collection
        AddTxParameterSptx("@NOTEID", SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
        AddTxParameterSptx("@DATE", SqlDbType.DateTime, Now, 9, ParameterDirection.Input)
        AddTxParameterSptx("@strUser", SqlDbType.VarChar, Usuario, 20, ParameterDirection.Input)

        If oDb.OpenCx_Tx Then
            oDb.BeginTrans()
            Try
                oDb.SPName = "SP_CANCEL_NOTE"
                oDb.ExecuteSP_Tx(oParams, False)
                oDb.CommmitTrans()

            Catch ex As Exception
                oDb.RollBackTrans()
                Me.ErrorDescription = oDb.ErrorDescription
                Return False
            End Try
        End If
        Return True
    End Function
    Public Function LoadInvoiceFromTicket(ByVal serienumber As String, ByVal ticketNumber As String, ByVal SupplierId As Integer) As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@SERIENUMBER", DbType.String, serienumber, ParameterDirection.Input)
        AddParameter("@TICKETNUMBER", DbType.String, ticketNumber, ParameterDirection.Input)
        AddParameter("@SUPPLIERID", DbType.Int32, SupplierId, ParameterDirection.Input)
        AddParameter("@TRAVELAGYBRANCHID", DbType.Int32, Me.TravelAgencyBranchId, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LOADINVOICEFROMTICKET"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    Public Function LoadTaxesFromInvoiceDetail(ByVal InvoiceId As String) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@FileDetailId", DbType.Int32, InvoiceId, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LIST_TAXESFROMFILEDETAIL"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    Public Function LoadConcepsNdNc(ByVal accountinDocId As String) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@accountinDocId", DbType.String, accountinDocId, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_Load_ConcepsNotesDbDc"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function LoadConcepsEBNC() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadConceptsEB_NC"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    Public Function List(ByVal bTop10 As Boolean) As DataSet
        Dim NumberNote As String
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
            If Me.NoteType = enNoteType.Debit Then
                AddParameter("@AccDocumentID", DbType.Int32, 2, ParameterDirection.Input)
            Else
                AddParameter("@AccDocumentID", DbType.Int32, 3, ParameterDirection.Input)
            End If

            AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
            AddParameter("@QueryType", DbType.Int32, 3, ParameterDirection.Input)
            AddParameter("@NoteType", DbType.Int32, Me.NoteType, ParameterDirection.Input)
            AddParameter("@Serie", DbType.String, "", ParameterDirection.Input)
            AddParameter("@Number", DbType.String, "", ParameterDirection.Input)

        Else '' Numero de Nota
            AddParameter("@InitialDate", DbType.Date, Now, ParameterDirection.Input)
            AddParameter("@FinalyDate", DbType.Date, Now, ParameterDirection.Input)
            AddParameter("@NumberNote", DbType.String, Me.NumberNote, ParameterDirection.Input)
            AddParameter("@AccDocumentID", DbType.Int32, Me.NoteType, ParameterDirection.Input)
            AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
            AddParameter("@QueryType", DbType.Int32, 1, ParameterDirection.Input)
            AddParameter("@NoteType", DbType.Int32, 3, ParameterDirection.Input)
            AddParameter("@Serie", DbType.String, "", ParameterDirection.Input)
            AddParameter("@Number", DbType.String, "", ParameterDirection.Input)
        End If
        AddParameter("@Cliente", DbType.Int32, 0, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_Notes_header"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function
    Public Function ListTicket() As DataSet
        Dim NumberNote As String
        Dim Serie As String
        Dim Number As String
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@InitialDate", DbType.Date, Now, ParameterDirection.Input)
        AddParameter("@FinalyDate", DbType.Date, Now, ParameterDirection.Input)
        AddParameter("@NumberNote", DbType.String, "", ParameterDirection.Input)
        AddParameter("@AccDocumentID", DbType.Int32, 3, ParameterDirection.Input)
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@QueryType", DbType.Int32, IIf(Me.CustomerId = 0, 4, 5), ParameterDirection.Input)
        AddParameter("@NoteType", DbType.Int32, Me.NoteType, ParameterDirection.Input)
        AddParameter("@Serie", DbType.String, Me.Serie, ParameterDirection.Input)
        AddParameter("@Number", DbType.String, Me.Number, ParameterDirection.Input)
        AddParameter("@Cliente", DbType.Int32, Me.CustomerId, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_Notes_header"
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
        AddParameter("@Id", DbType.Int64, Me.Id, ParameterDirection.Input)
        'AddParameter("@TravelAgyBranchId", DbType.Int16, Me.TravelAgencyBranchId, ParameterDirection.Input)
        If Me.NoteCause = enNoteCause.OtherNotec Or Me.NoteCause = enNoteCause.OtherNoted Then
            objDatabase.SPName = "SP_LOAD_DETAILSOTHERNOTES"
        Else
            objDatabase.SPName = "SP_LOAD_DETAILREEMBANDANUL"
        End If

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function


    Public Function LoadNoteNoDeposits() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objParameters = New Collection
        AddParameter("@Id", DbType.Int64, Me.Id, ParameterDirection.Input)
        AddParameter("@OnlyInvoices", DbType.Boolean, True, ParameterDirection.Input)
        'AddParameter("@TravelAgyBranchId", DbType.Int16, Me.TravelAgencyBranchId, ParameterDirection.Input)
        If Me.NoteCause = enNoteCause.OtherNotec Or Me.NoteCause = enNoteCause.OtherNoted Then
            objDatabase.SPName = "SP_LOAD_DETAILSOTHERNOTES"
        Else
            objDatabase.SPName = "SP_LOAD_DETAILREEMBANDANUL"
        End If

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
        AddParameter("@AccDocumentID", DbType.Int32, 3, ParameterDirection.Input)
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@QueryType", DbType.Int32, 2, ParameterDirection.Input)
        AddParameter("@NoteType", DbType.Int32, Me.NoteType, ParameterDirection.Input)
        AddParameter("@Serie", DbType.String, "", ParameterDirection.Input)
        AddParameter("@Number", DbType.String, "", ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_Notes_header"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function

    Public Function GeneraCUFE(ByVal noteID As Integer) As String

        ' A traves de este metodo se genera el CUFE para la Fatruacion Electronica


        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dr As SqlClient.SqlDataReader

        objParameters = New Collection
        Try
            AddParameter("@noteId", DbType.Int64, noteID, ParameterDirection.Input)

            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_GenerateCUFEDCNotes"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            If odb.ExecuteSP(objParameters) Then
                dr = odb.SqlDataReader
                If dr.Read Then
                    CUFE.numFactura = dr.Item("NumeroNota")
                    CUFE.fechFactura = dr.Item("FechaNota")
                    CUFE.HourNote=dr.Item("HorFac")
                    CUFE.valFactura = dr.Item("ValorSinImp")
                    CUFE.tipAquiriente = dr.Item("TipoAdq")
                    CUFE.numAdquiriente = dr.Item("DocAdquiriente")
                    CUFE.valImpuesto1 = dr.Item("ValorIva")
                    CUFE.valImpuesto2 = dr.Item("ValorOtrosImp")
                    CUFE.valImpuesto = dr.Item("ValNotImp")
                    CUFE.claTecnica = dr.Item("ClaveTecnica")
                    CUFE.codImpuesto1 = "01"
                    CUFE.codImpuesto2 = "02"
                    CUFE.codImpuesto3 = "03"
                    CUFE.valImpuesto3 = "0.00"
                    nit = dr.Item("Nit")
                    dr = Nothing
                End If
            End If
            odb = Nothing

            Dim GetCufe As New WebServiceSupplierEB.ClientWS
            Return GetCufe.CreateCUFEWS(CUFE.numFactura,
                                 CUFE.fechFactura,
                                 CUFE.valFactura,
                                 CUFE.codImpuesto1,
                                 CUFE.valImpuesto1,
                                 CUFE.codImpuesto2,
                                 CUFE.valImpuesto2,
                                 CUFE.codImpuesto3,
                                 CUFE.valImpuesto3,
                                 CUFE.valImpuesto,
                                 CUFE.tipAquiriente,
                                 CUFE.numAdquiriente,
                                 CUFE.claTecnica, 7)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function
    Public Function GeneraClearUUID(ByVal noteID As Integer) As String

        Dim clearUUID As String = ""

        Try

            clearUUID += CUFE.numFactura &
                        CUFE.fechFactura &
                        CUFE.valFactura &
                        CUFE.codImpuesto1 &
                        CUFE.valImpuesto1 &
                        CUFE.codImpuesto2 &
                        CUFE.valImpuesto2 &
                        CUFE.codImpuesto3 &
                        CUFE.valImpuesto3 &
                        CUFE.valImpuesto &
                        nit &
                        CUFE.tipAquiriente &
                        CUFE.numAdquiriente &
                        CUFE.claTecnica

            Return clearUUID
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try

    End Function
    Public Function notExistConsecutiveCreditNotes() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim hasConsecutiveEB As New Boolean
        hasConsecutiveEB = False
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_HasConsecutiveEBCreditNotes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            If (objDatabase.Dataset.Tables(0).Rows.Count > 0 AndAlso Not IsNothing(objDatabase.Dataset.Tables(0).Rows(0)("prefix")) AndAlso Not IsNothing(objDatabase.Dataset.Tables(0).Rows(0)("documentNumber")) AndAlso Not objDatabase.Dataset.Tables(0).Rows(0)("documentNumber").Equals("") AndAlso Not objDatabase.Dataset.Tables(0).Rows(0)("prefix").Equals("")) Then
                hasConsecutiveEB = True
            End If

        End If
        Return hasConsecutiveEB
    End Function

    '' Busqueda de Notas Debito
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
        AddParameter("@AccDocumentID", DbType.Int32, 2, ParameterDirection.Input)
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@QueryType", DbType.Int32, 2, ParameterDirection.Input)
        AddParameter("@NoteType", DbType.Int32, Me.NoteType, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_Notes_header"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function

    Public Function ListDeb(ByVal bTop10 As Boolean) As DataSet
        Dim NumberNote As String
        Dim Serie As String
        Dim Number As String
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
            AddParameter("@AccDocumentID", DbType.Int32, 2, ParameterDirection.Input)
            AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
            AddParameter("@QueryType", DbType.Int32, 3, ParameterDirection.Input)
            AddParameter("@NoteType", DbType.Int32, Me.NoteType, ParameterDirection.Input)
        Else '' Numero de Nota
            AddParameter("@InitialDate", DbType.Date, Now, ParameterDirection.Input)
            AddParameter("@FinalyDate", DbType.Date, Now, ParameterDirection.Input)
            AddParameter("@NumberNote", DbType.String, Me.NumberNote, ParameterDirection.Input)
            AddParameter("@AccDocumentID", DbType.Int32, 2, ParameterDirection.Input)
            AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
            AddParameter("@QueryType", DbType.Int32, 1, ParameterDirection.Input)
            AddParameter("@NoteType", DbType.Int32, Me.NoteType, ParameterDirection.Input)
        End If

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_Notes_header"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function

    Public Sub createQRtoprint(initNote As Object, finalNote As Object, gintTravelAgencyBranchID As Integer)
        Dim dsQR As New DataSet
        Dim objDatabase_QR As New DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@noteIni", DbType.String, initNote, ParameterDirection.Input)
        AddParameter("@noteFin", DbType.String, finalNote, ParameterDirection.Input)
        AddParameter("@TravelAgyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)

        objDatabase_QR.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase_QR.SPName = "sp_QRPrintNotes"
        objDatabase_QR.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        Dim QR As New Integra_Base.Integra_Base.QRCode
        If objDatabase_QR.ExecuteSP(objParameters) Then
            dsQR = objDatabase_QR.Dataset
            Dim row As DataRow
            Dim strFac As String
            strFac = ""
            If Directory.Exists(Directory.GetCurrentDirectory().ToString() & "\CodeQR\") Then
                System.IO.Directory.Delete(Directory.GetCurrentDirectory().ToString() & "\CodeQR\", vbYes)
            End If
            Directory.CreateDirectory(Directory.GetCurrentDirectory().ToString() & "\CodeQR\")

            For Each row In dsQR.Tables(0).Rows
                QR.GetImageCodeQR(row.Item("qrnote"), row.Item("NoteNumber"), Directory.GetCurrentDirectory().ToString() & "\CodeQR\")
            Next
        End If


    End Sub

    Public Function ListCXPNote() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        'AddParameter("@InitialDate", DbType.Date, Now, ParameterDirection.Input)
        'AddParameter("@FinalyDate", DbType.Date, Now, ParameterDirection.Input)
        'AddParameter("@NumberNote", DbType.String, "", ParameterDirection.Input)
        AddParameter("@NumberNote", DbType.String, Me.NumberNote, ParameterDirection.Input)
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)

        If Me.NoteType = Billing.clsNote.enNoteType.Debit Then
            AddParameter("@AccDocumentID", DbType.Int32, 51, ParameterDirection.Input)
        Else
            AddParameter("@AccDocumentID", DbType.Int32, 53, ParameterDirection.Input)
        End If

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_CXP_Notes_header"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function
    Public Function LoadInvoicenotes(ByVal idnotecredit As Integer) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        'AddParameter("@InitialDate", DbType.Date, Now, ParameterDirection.Input)
        'AddParameter("@FinalyDate", DbType.Date, Now, ParameterDirection.Input)
        'AddParameter("@NumberNote", DbType.String, "", ParameterDirection.Input)
        AddParameter("@idnote", DbType.Int64, idnotecredit, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_loadInvoiceFromIdnote"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

        Dim oParam = New SqlClient.SqlParameter
        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)

    End Function

    Public Function CancelDebitNote(ByVal Usuario As String) As Boolean

        Dim oDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        oDb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        oParams = New Collection
        AddTxParameterSptx("@NOTEID", SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
        AddTxParameterSptx("@DATE", SqlDbType.DateTime, Now, 9, ParameterDirection.Input)
        AddTxParameterSptx("@strUser", SqlDbType.VarChar, Usuario, 20, ParameterDirection.Input)

        If oDb.OpenCx_Tx Then
            oDb.BeginTrans()
            Try
                oDb.SPName = "SP_CANCEL_DEBITNOTE"
                oDb.ExecuteSP_Tx(oParams, False)
                oDb.CommmitTrans()

            Catch ex As Exception
                oDb.RollBackTrans()
                Me.ErrorDescription = oDb.ErrorDescription
                Return False
            End Try
        End If
        Return True
    End Function

    Public Function CancelCXPNotes(ByVal Usuario As String) As Boolean

        Dim oDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim oLOg As LogAuditoria.clsLog

        oDb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        oParams = New Collection
        AddTxParameterSptx("@NOTEID", SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
        AddTxParameterSptx("@DATE", SqlDbType.DateTime, Now, 9, ParameterDirection.Input)
        AddTxParameterSptx("@strUser", SqlDbType.VarChar, Usuario, 20, ParameterDirection.Input)
        If Me.NoteCause = 6 Then
            AddTxParameterSptx("@AccDocID", SqlDbType.Int, 53, 2, ParameterDirection.Input)
        Else
            AddTxParameterSptx("@AccDocID", SqlDbType.Int, 51, 2, ParameterDirection.Input)
        End If

        If oDb.OpenCx_Tx Then
            oDb.BeginTrans()
            Try
                oDb.SPName = "SP_CANCEL_CXPNOTES"
                If oDb.ExecuteSP_Tx(oParams, False) Then
                    oDb.CommmitTrans()
                    oLOg = New LogAuditoria.clsLog
                    oLOg.UdlFileName = mstrUdlFileName
                    If Me.NoteCause = 6 Then
                        oLOg.DocumentValue = "Nota Crédito #" & Me.NumberNote
                        oLOg.TypeCode = 220
                    Else
                        oLOg.DocumentValue = "Nota Débito #" & Me.NumberNote
                        oLOg.TypeCode = 219
                    End If
                    oLOg.User = Usuario
                    oLOg.Save()
                End If
            Catch ex As Exception
                oDb.RollBackTrans()
                Me.ErrorDescription = oDb.ErrorDescription
                Return False
            End Try
        End If
        Return True
    End Function

    Public Sub GenerateQR(uuid As String, clear_uuid As String, idnote As Integer, ByVal tipo As String)
        Dim QR As New Integra_Base.Integra_Base.QRCode
        Dim CodeQR As String = ""
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Try
            QR.InvoiceNumber = CUFE.numFactura
            QR.DateInvoice = CUFE.fechFactura
            QR.InvoiceValue = CUFE.valFactura
            QR.Nit = nit
            QR.DocumentNumber = CUFE.numAdquiriente
            QR.TaxValue = CUFE.valImpuesto1
            QR.OtherTaxValue = CUFE.valImpuesto2
            QR.OtherTaxesValue = CUFE.valImpuesto
            QR.Cufe = uuid
            QR.HourInv = CUFE.HourNote
            CodeQR = QR.GetCodeQR()

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objParameters = New Collection
            AddParameter("@noteid", DbType.Int64, idnote, ParameterDirection.Input)
            AddParameter("@uuid", DbType.String, uuid, ParameterDirection.Input)
            AddParameter("@QRNotes", DbType.String, CodeQR, ParameterDirection.Input)
            AddParameter("@Clear_uuid", DbType.String, clear_uuid, ParameterDirection.Input)
            AddParameter("@tipo", DbType.String, tipo, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "FE_SaveNotesQR"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objDatabase.ExecuteSP(objParameters)


        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Function validateDeposit(docnumber As String, travelid As Integer) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim res As Boolean = False
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection


        AddParameter("@NumberNote", DbType.String, docnumber, ParameterDirection.Input)
        AddParameter("@res", DbType.Boolean, res, ParameterDirection.Output)
        AddParameter("@intTravelAgencyBranchID", DbType.Int64, travelid, ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_ValidateDeposit"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            res = objParameters.Item(2).value()
            Return res
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ValidateNotesPrint(initNote As String, finalNote As String, gintTravelAgencyBranchID As Integer, prefix As String) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@innote", DbType.String, initNote, ParameterDirection.Input)
        AddParameter("@endnote", DbType.String, finalNote, ParameterDirection.Input)
        AddParameter("@travelid", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@prefix", DbType.String, prefix, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_ValidateNotesPrintRange"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
End Class ' END CLASS DEFINITION clsNote
