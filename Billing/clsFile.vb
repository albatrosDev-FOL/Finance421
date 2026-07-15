' Static Model
Imports System.Collections.Generic
Imports System.Globalization
Imports System.ServiceModel
Imports AmadeusApi
Public Class clsFile
    Implements IDatabase

#Region "Variables"
    Private mintId As Integer
    Private mstrPNRNumber As String
    Private mintAgencyBranchId As Integer
    Private mstrCoinIATACode As String
    Private mintCustomerID As String
    Private mstrCoinDescription As String
    Private mstrUserCode As String
    'Private mobjCustomer As clsCustomer
    Private mintStateID As Integer
    'Private mdsFileStructure As New Billing.dsFilePlusAir
    Private mdsFileStructure As New Billing.dsTravelFile
    Private dsHotelSegment As DataSet
    Public dsPNR As DataSet
    Private dsPNRCopy As DataSet
    Private oParams As Collection
    Private mstrDBError As String
    Private mIntDBErrorId As Integer
    Private mstrUdlFileName As String
    Private mEnTktState As clsAmadeusApi.PNRAmadeusState
    Private mstrErrorDescription As String
    Private interrorId As Integer
    Private dsAirClasses As DataSet
    Private moCustomer As Customer.clsCustomer
    Private mintDestinationId As Integer
    Private mConditionOfSale As String
    Private mintCCostCenterId As Integer
    Private mintReasonCodeId As Integer
    Private mintEmpId As Integer
    Private mdecTMR As Decimal
    Private mstrSecondTkt As String
    Private mstrSecondValue As Decimal
    Const CARDSTABLE As Integer = 0
    Const PMETHODSTABLE As Integer = 1
    Private MSTRFILEIDS As String
    Private strFirstTktNumber As String
    Private strFirstTktSerie As String
    Private ConjunctedTKTNumber As Integer
    Private strConjunctedTkts As String
    Private dsPaymentCards As DataSet
    Public TYMode As Boolean
    Public intCountSegments As Integer
    Public mstrSupplierName As String
    'EG
    Private mblnSegmentARNK As Boolean
    Private mstrObservations As String
    Private mintAgentID As Integer
    Private mintSalesManID As Integer
    Private mIntSalesTypeId As Integer
    Private mstrServiceOrder As String
    Public mBlnError As Boolean
    Private dsTravelAgyBranches As DataSet
    Private dsPaymentMethods As DataSet
    Private dsCities As DataSet
    Private dsSubproductBySupplier As DataSet
    Private mReferenceFareDIAN As Decimal


#End Region


#Region "PROPERTIES"

    Public Property STRFILEIDS() As String
        Get
            Return MSTRFILEIDS
        End Get
        Set(ByVal Value As String)
            MSTRFILEIDS = Value
        End Set
    End Property
    Public Property CReasonCode() As Integer
        Get
            Return mintReasonCodeId
        End Get
        Set(ByVal Value As Integer)
            mintReasonCodeId = Value
        End Set
    End Property
    Public Property CCostCenterId() As Integer
        Get
            Return mintCCostCenterId
        End Get
        Set(ByVal Value As Integer)
            mintCCostCenterId = Value
        End Set
    End Property
    Public Property CEmpId() As Integer
        Get
            Return mintEmpId
        End Get
        Set(ByVal Value As Integer)
            mintEmpId = Value
        End Set
    End Property
    Public Property Observations() As String
        Get
            Return mstrObservations
        End Get
        Set(ByVal Value As String)
            mstrObservations = Value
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
    Public Property AgentID() As Integer
        Get
            Return mintAgentID
        End Get
        Set(ByVal Value As Integer)
            mintAgentID = Value
        End Set
    End Property
    Public Property SalesTypeId() As Integer
        Get
            Return mIntSalesTypeId
        End Get
        Set(ByVal Value As Integer)
            mIntSalesTypeId = Value
        End Set
    End Property
    Public Property ServiceOrder() As String
        Get
            Return mstrServiceOrder
        End Get
        Set(ByVal Value As String)
            mstrServiceOrder = Value
        End Set
    End Property
    Public Enum enError
        SaveFileHeader
        SaveFileDetail
        SaveFilePayment
        SaveFileHotel
        NoSupplier
        SaveFileTaxes
        SaveFileTickets
        SaveFileItinerary
        DownloadPNR
        NoEmitTKT
        NoError
        TicketDuplicate
    End Enum
    Public Property Id() As Integer
        Get
            Return mintId
        End Get
        Set(ByVal Value As Integer)
            mintId = Value
        End Set
    End Property

    Public Property PNRNumber() As String
        Get
            Return mstrPNRNumber
        End Get
        Set(ByVal Value As String)
            mstrPNRNumber = Value
        End Set
    End Property
    Public WriteOnly Property Customer() As Customer.clsCustomer
        Set(ByVal Value As Customer.clsCustomer)
            moCustomer = Value
        End Set
    End Property
    Public Property AgencyBranchId() As Integer
        Get
            Return mintAgencyBranchId
        End Get
        Set(ByVal Value As Integer)
            mintAgencyBranchId = Value
        End Set
    End Property
    Public Property UserCode() As String
        Get
            Return mstrUserCode
        End Get
        Set(ByVal Value As String)
            mstrUserCode = Value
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
    Public Property CustomerID() As Integer
        Get
            Return mintCustomerID
        End Get
        Set(ByVal Value As Integer)
            mintCustomerID = Value

        End Set
    End Property
    Public Property CoinDescription() As String
        Get
            Return mstrCoinDescription
        End Get
        Set(ByVal Value As String)
            mstrCoinDescription = Value
        End Set
    End Property
    'Public Property Customer() As clsCustomer
    '  Get
    '    Return mobjCustomer
    '  End Get
    '  Set(ByVal Value As clsCustomer)
    '    mobjCustomer = Value
    '  End Set
    'End Property
    Public Property StateID() As Integer
        Get
            Return mintStateID
        End Get
        Set(ByVal Value As Integer)
            mintStateID = Value
        End Set
    End Property
    Public Property TicketState() As AmadeusApi.clsAmadeusApi.PNRAmadeusState
        Get
            Return mEnTktState
        End Get
        Set(ByVal Value As AmadeusApi.clsAmadeusApi.PNRAmadeusState)
            mEnTktState = Value
        End Set
    End Property
    Public RemarkComision As String

    Public Property ReferenceFareDIAN() As Decimal
        Get
            Return mReferenceFareDIAN
        End Get
        Set(ByVal value As Decimal)
            mReferenceFareDIAN = value
        End Set
    End Property

#End Region


#Region "Methods"
    Public Function SaveTransactionLog(ByVal Funcionality As String,
                                    ByVal ProcessName As String,
                                    ByVal StoreAssociated As String,
                                    ByVal DateProcess As String,
                                    ByVal TimeStarProcess As String,
                                    ByVal TimeStarStoreAssociated As String,
                                    ByVal TimeEndProcess As String,
                                    ByVal TimeEndStoreAssociated As String,
                                    ByVal UserName As String,
                                    ByVal Error1 As String,
                                    ByVal DocumentNumber As String, ByVal inserta As Boolean) As Boolean
        Dim blnResult As Boolean = False
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUdlFileName
        odb.OpenCx_Tx()
        If inserta Then
            odb.SPName = "sp_SaveTransactLogNew"
        Else
            odb.SPName = "sp_UpdateTransactLogNew"
        End If

        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        oParams = New Collection


        AddOParameter("@Funcionality", Funcionality, DbType.String)
        AddOParameter("@ProcessName", ProcessName, DbType.String)
        AddOParameter("@StoreAssociated", StoreAssociated, DbType.String)
        AddOParameter("@DateProcess", DateProcess, DbType.String)
        AddOParameter("@TimeStarProcess", TimeStarProcess, DbType.String)
        AddOParameter("@TimeStarStoreAssociated", TimeStarStoreAssociated, DbType.String)
        AddOParameter("@TimeEndProcess", TimeEndProcess, DbType.String)
        AddOParameter("@TimeEndStoreAssociated", TimeEndStoreAssociated, DbType.String)
        AddOParameter("@UserName", UserName, DbType.String)
        AddOParameter("@Error", Error1, DbType.String)
        AddOParameter("@DocumentNumber", DocumentNumber, DbType.String)
        If odb.ExecuteSP(oParams) Then
            blnResult = True
        Else

            blnResult = False
        End If

        Me.ErrorID = enError.NoError
        odb.CloseCx_Tx()
        odb = Nothing

        Return blnResult
    End Function
    Public Function Save(ByVal CreatorUser As String) As Boolean
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        'Dim ds As New DataSet
        Dim colDetailParam As Collection
        Dim FDetailUpdParams As Collection
        Dim colDeleteItiParams As Collection
        Dim colDeletePaymParams As Collection
        Dim colDeleteTaxesParams As Collection
        Dim colFileParam As Collection
        Dim colFileUpdPArams As Collection
        Dim colPasajerosAdicionalesParam As Collection
        Dim drTaxes() As DataRow
        Dim drItinerary() As DataRow
        Dim drtTkts() As DataRow
        Dim drPayment() As DataRow
        Dim drTHIRDPARTYPLANS() As DataRow
        Dim drHotels() As DataRow
        Dim drSecondTicket() As DataRow

        Dim dr As DataRow
        Dim drDetail As DataRow
        Dim j As Integer
        Dim colparam As Collection
        Dim oLog As LogAuditoria.clsLog
        Const NEWPNR As Integer = 120
        Const FILE As Integer = 0
        Const FILEDETAILS As Integer = 1
        Const FILETAXES As Integer = 2
        Const TICKET As Integer = 3
        Const ITINERARY As Integer = 4
        Const PAYMENTS As Integer = 5
        Const THIRDPARTYPLANS As Integer = 6
        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        'odb.InsertParameters = CreateFileparams()
        colFileParam = CreateFileparams()
        colFileUpdPArams = CreateUpdFileparams()
        colDetailParam = CreateDetailparams()
        colparam = CreateTaxParams()
        colDeleteItiParams = CreateDeleteItiParams()
        colDeletePaymParams = CreateDeletePaymParams()
        colDeleteTaxesParams = CreateDeleteTaxes_Params()
        FDetailUpdParams = CreateUpd_Detailparams()

        'odb.InsertSpName_Tx = "sp_ins_File"
        Dim intindice As Integer

        If odb.OpenCx_Tx() Then
            For intindice = 0 To mdsFileStructure.Tables(FILEDETAILS).Rows.Count - 1
                Dim odb1 As New DB_Component_V2.DataBaseCompV2.clsDbOperation
                odb1.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
                odb1.SPName = "sp_ValidarTktFacturadoBill"
                odb1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                oParams = New Collection
                AddOParameter("@AmadeusValidationValue", mdsFileStructure.Tables(FILEDETAILS).Rows(intindice)("AmadeusValidationValue"), DbType.String)
                AddOParameter("@SupplierId", mdsFileStructure.Tables(FILEDETAILS).Rows(intindice)("SupplierId"), DbType.Int32)
                If odb1.ExecuteSP(oParams) Then
                    If Not IsNothing(odb1.Dataset) Then
                        If odb1.Dataset.Tables.Count = 1 Then
                            If odb1.Dataset.Tables(0).Rows.Count = 1 Then
                                If CInt(odb1.Dataset.Tables(0).Rows(0)("Result")) = 1 Then
                                    MsgBox("El tkt : " & mdsFileStructure.Tables(FILEDETAILS).Rows(intindice)("AmadeusValidationValue") & " ya se encuentra facturado")
                                    Return False
                                End If

                            End If
                        End If
                    End If

                Else
                    Return False
                End If

            Next

            odb.BeginTrans()
            Try
                'odb.InsertSpName_Tx = "sp_ins_File"
                ''STEP 1
                ''SAVE TRAVEL FILE  HEADER
                ''Posible Error PNR ya existe
                'Me.ErrorID = enError.SaveFileHeader

                'odb.UpdateDs(mdsFileStructure.Tables(FILE), False)
                'Me.Id = mdsFileStructure.Tables(FILE).Rows(0).Item("Id")
                odb.InsertParameters = colFileParam
                odb.InsertSpName_Tx = "sp_ins_File"
                'STEP 1 - SAVE TRAVEL FILE  HEADER - Posible Error PNR ya existe
                Me.ErrorID = enError.SaveFileHeader

                odb.UpdateParameters = colFileUpdPArams
                odb.UpdateSpName_Tx = "sp_upd_File"

                odb.UpdateDs(mdsFileStructure.Tables(FILE), False)
                Me.Id = mdsFileStructure.Tables(FILE).Rows(0).Item("Id")


                '----OK

                odb.InsertParameters = colDetailParam
                odb.InsertSpName_Tx = "SP_INS_FILEDETAIL"

                For Each dr In mdsFileStructure.Tables(FILEDETAILS).Rows
                    dr.Item("FileId") = mdsFileStructure.Tables(FILE).Rows(0).Item("Id")

                Next

                'STEP 2
                'SAVE TRAVEL FILE DETAILS
                Me.ErrorID = enError.SaveFileDetail
                odb.UpdateParameters = FDetailUpdParams
                odb.UpdateSpName_Tx = "sp_upd_FileDetails"




                odb.UpdateDs(mdsFileStructure.Tables(FILEDETAILS), False)

                For Each drDetail In mdsFileStructure.Tables(FILEDETAILS).Rows
                    drTaxes = mdsFileStructure.Tables(FILETAXES).Select("Element=" & drDetail.Item("Element"))
                    drItinerary = mdsFileStructure.Tables(ITINERARY).Select("Element=" & drDetail.Item("Element"))
                    drtTkts = mdsFileStructure.Tables(TICKET).Select("Element=" & drDetail.Item("Element"))
                    drPayment = mdsFileStructure.Tables(PAYMENTS).Select("Element=" & drDetail.Item("Element"))
                    drTHIRDPARTYPLANS = mdsFileStructure.Tables(THIRDPARTYPLANS).Select("Element=" & drDetail.Item("Element"))
                    drSecondTicket = mdsFileStructure.Tables("SecondTicket").Select("Element=" & drDetail.Item("Element"))

                    If Not dsHotelSegment Is Nothing Then
                        drHotels = dsHotelSegment.Tables(0).Select("Element=" & drDetail.Item("Element"))
                        For j = 0 To drHotels.GetLength(0) - 1
                            drHotels(j).Item("FileDetailID") = drDetail.Item("Id")
                        Next
                    End If

                    For j = 0 To drItinerary.GetLength(0) - 1
                        If drItinerary(j).Item("FileDetailID") <> drDetail.Item("Id") Then _
                        drItinerary(j).Item("FileDetailID") = drDetail.Item("Id")
                    Next
                    For j = 0 To drTaxes.GetLength(0) - 1
                        If drTaxes(j).Item("FileDetailsId") <> drDetail.Item("Id") Then _
                        drTaxes(j).Item("FileDetailsId") = drDetail.Item("Id")
                    Next
                    For j = 0 To drtTkts.GetLength(0) - 1
                        If drtTkts(j).Item("FileDetailId") <> drDetail.Item("Id") Then _
                        drtTkts(j).Item("FileDetailId") = drDetail.Item("Id")
                    Next
                    For j = 0 To drPayment.GetLength(0) - 1
                        If drPayment(j).Item("FileDetailId") <> drDetail.Item("Id") Then _
                        drPayment(j).Item("FileDetailId") = drDetail.Item("Id")
                    Next
                    For j = 0 To drTHIRDPARTYPLANS.GetLength(0) - 1
                        If drTHIRDPARTYPLANS(j).Item("FileDetailId") <> drDetail.Item("Id") Then _
                        drTHIRDPARTYPLANS(j).Item("FileDetailId") = drDetail.Item("Id")
                    Next
                    For j = 0 To drSecondTicket.GetLength(0) - 1
                        If drSecondTicket(j).Item("FileDetailId") <> drDetail.Item("Id") Then _
                        drSecondTicket(j).Item("FileDetailId") = drDetail.Item("Id")
                    Next

                Next


                'STEP 3
                'SAVE TRAVEL FILE TAXES
                'Posible Error Existencia de impuesto
                Me.ErrorID = enError.SaveFileTaxes
                odb.UpdateParameters = Nothing
                odb.InsertParameters = Nothing
                odb.UpdateSpName_Tx = ""
                odb.InsertParameters = colparam
                odb.InsertSpName_Tx = "SP_INS_FILE_TAXES"
                odb.UseDeleteCommand = True
                odb.DeleteParameters = Nothing
                odb.DeleteParameters = colDeleteTaxesParams
                odb.DeleteSpName_Tx = "SP_DELETEFILETAXES"
                odb.UpdateDs(mdsFileStructure.Tables(FILETAXES), False)
                colDeleteTaxesParams = Nothing
                'STEP 4
                'SAVE TRAVEL FILE  ITINERARY
                'Posible Error Existencia de de Aeropuerto
                Me.ErrorID = enError.SaveFileItinerary
                odb.InsertParameters = CreateItineraryParams()
                odb.InsertSpName_Tx = "SP_INS_FILE_ITINERARY"
                odb.UseDeleteCommand = True
                odb.DeleteParameters = Nothing
                odb.DeleteParameters = colDeleteItiParams
                odb.DeleteSpName_Tx = "SP_DELETEFILEITINERARY"


                odb.UpdateDs(mdsFileStructure.Tables(ITINERARY), False)

                'STEP 5
                'SAVE TRAVEL FILE TKT'S
                'Posible Error Existencia de Proveedor
                odb.UseDeleteCommand = False
                Me.ErrorID = enError.SaveFileTickets
                odb.UpdateParameters = CType(CreateUpd_TicketParams(), Collection)
                odb.UpdateSpName_Tx = "sp_upd_Ticket"
                odb.InsertParameters = CreatetktParams()
                odb.InsertSpName_Tx = "SP_INS_TICKET"
                odb.UpdateDs(mdsFileStructure.Tables(TICKET), False)
                odb.UpdateParameters = Nothing
                odb.InsertParameters = Nothing
                odb.UpdateSpName_Tx = Nothing


                'STEP 6
                'SAVE SECOND TICKET
                odb.InsertParameters = CreateSecondTktParams()
                odb.InsertSpName_Tx = "SP_INS_SECOND_TICKET"
                odb.UpdateDs(mdsFileStructure.Tables("SecondTicket"), False)
                odb.UpdateParameters = Nothing
                odb.InsertParameters = Nothing


                'STEP 7
                'SAVE TRAVEL FILE HOTEL'S
                If Not dsHotelSegment Is Nothing Then
                    If dsHotelSegment.Tables(0).Rows.Count > 0 Then
                        Me.ErrorID = enError.SaveFileHotel
                        odb.InsertParameters = CreateHotelParams()
                        odb.InsertSpName_Tx = "SP_INS_HOTELSEGMENT"
                        odb.UpdateDs(dsHotelSegment.Tables(0), False)
                    End If
                End If

                'STEP 8
                'SAVE TRAVEL FILE PAYMENTS

                Me.ErrorID = enError.SaveFilePayment
                odb.InsertParameters = CreatePaymentParams()
                odb.InsertSpName_Tx = "SP_INS_PAYMENT"
                odb.UseDeleteCommand = True
                odb.DeleteParameters = Nothing
                odb.DeleteParameters = colDeletePaymParams
                odb.DeleteSpName_Tx = "SP_DELETEFILEPAYMENTS"

                odb.UpdateDs(mdsFileStructure.Tables(PAYMENTS), False)
                odb.UseDeleteCommand = False
                'STEP 9
                'SAVE TRAVEL THIRDPARTY PLANS
                Me.ErrorID = enError.SaveFilePayment
                odb.InsertParameters = CreateThirdpartyPlansParams()
                odb.InsertSpName_Tx = "SP_INS_ThirdpartyPlans"
                odb.UpdateDs(mdsFileStructure.Tables(THIRDPARTYPLANS), False)

                'STEP 10
                'SAVE TRANSACTION
                oLog = New LogAuditoria.clsLog
                oLog.UdlFileName = mstrUdlFileName

                If Len(Trim(Me.PNRNumber)) > 0 Then
                    oLog.DocumentValue = Me.PNRNumber
                Else
                    'oLog.DocumentValue = "Manual"
                    Dim objREF As New clsReference
                    objREF.UdlFileName = Me.mstrUdlFileName
                    oLog.DocumentValue = objREF.LoadCustomernameFromID(mdsFileStructure.Tables("File").Rows(0).Item("Customerid")) & "-" & Me.Id
                End If
                oLog.TypeCode = NEWPNR
                oLog.User = CreatorUser
                oLog.Save()

                'STEP 11
                'EVERYTHING OK COMMIT
                Me.ErrorID = enError.NoError
                odb.CommmitTrans()

            Catch ex As Exception
                odb.RollBackTrans()
                Me.DBError = ex.Message
                MsgBox(ex.Message)
                CreateUserError()


            Finally
                'odb.CloseCx_Tx()
                odb = Nothing
            End Try
        End If
        If Me.ErrorID = enError.NoError Then
            Return True
        Else
            Return False
        End If

    End Function

    Private Sub CreateUserError()
        Select Case Me.ErrorID
            Case enError.NoError
                Me.ErrorDescription = ""
            Case enError.NoEmitTKT
                Me.ErrorDescription = "El PNR seleccionado no posee Tiquetes"
            Case enError.NoSupplier
                Me.ErrorDescription = "Proveedor no encontrado" & vbNewLine & "Verifique el el producto este asociado al proveedor"
            Case enError.SaveFileDetail
                Me.ErrorDescription = "Imposible almacenar Detalle de Expediente"
            Case enError.SaveFileHeader
                Me.ErrorDescription = "Imposible almacenar encabezado de Expediente"
            Case enError.SaveFileHotel
                Me.ErrorDescription = "Imposible almacenar Hotel en el Expediente"
            Case enError.SaveFileItinerary
                Me.ErrorDescription = "Imposible almacenar Itinerario en el Expediente" _
                & "Verifique la existencia de los aeropuertos" & vbNewLine & Me.DBError
            Case enError.SaveFileTaxes
                Me.ErrorDescription = "Imposible almacenar Impuestos en el Expediente" _
                        & "Verifique la existencia de los Impuestos en la base de Datos"
            Case enError.SaveFileTickets
                Me.ErrorDescription = "Imposible almacenar Tiquetes en el Expediente"
            Case enError.TicketDuplicate
                Me.ErrorDescription = "Ticket ya facturado"
        End Select
    End Sub

    Private Function CreateThirdpartyPlansParams() As Collection
        oParams = New Collection
        AddTxParameter("@AdultsNumber", System.Data.SqlDbType.Int, 4, "AdultsNumber")
        AddTxParameter("@ChildrenNumber", System.Data.SqlDbType.Int, 4, "ChildrenNumber")
        AddTxParameter("@Observations", System.Data.SqlDbType.VarChar, 800, "Observations")
        AddTxParameter("@FiledetailId", System.Data.SqlDbType.Int, 4, "FileDetailID")
        AddTxParameter("@Localizador", System.Data.SqlDbType.VarChar, 20, "Localizador")

        AddTxParameter("@Accomodation", System.Data.SqlDbType.VarChar, 50, "Accomodation")
        AddTxParameter("@Feeding", System.Data.SqlDbType.VarChar, 50, "Feeding")
        AddTxParameter("@Nights", System.Data.SqlDbType.Int, 4, "Nights")
        AddTxParameter("@Days", System.Data.SqlDbType.Int, 4, "Days")
        AddTxParameter("@InitialDate", System.Data.SqlDbType.DateTime, 9, "InitialDate")
        AddTxParameter("@FinalDate", System.Data.SqlDbType.DateTime, 9, "FinalDate")
        AddTxParameter("@ServiceSupplier", System.Data.SqlDbType.Int, 9, "ServiceSupplier")
        AddTxParameter("@AditionalPax", SqlDbType.VarChar, 5000, "AditionalPax")

        Return oParams
    End Function

    Private Function CreateHotelParams() As Collection

        oParams = New Collection

        AddTxParameter("@HotelIATACode", System.Data.SqlDbType.VarChar, 4, "HotelIATACode")
        AddTxParameter("@RoomsNumber", System.Data.SqlDbType.Int, 4, "RoomsNumber")
        AddTxParameter("@CheckInDate", System.Data.SqlDbType.DateTime, 8, "CheckInDate")
        AddTxParameter("@CheckOutDate", System.Data.SqlDbType.DateTime, 8, "CheckOutDate")
        AddTxParameter("@Occupancy", System.Data.SqlDbType.VarChar, 2, "Occupancy")
        AddTxParameter("@RoomType", System.Data.SqlDbType.VarChar, 4, "RoomType")
        AddTxParameter("@RoomRateType", System.Data.SqlDbType.VarChar, 10, "RoomRateType")
        AddTxParameter("@ConfirmationCode", System.Data.SqlDbType.VarChar, 20, "ConfirmationCode")
        AddTxParameter("@AditionalPersonsNumber", System.Data.SqlDbType.Int, 4, "AditionalPersonsNumber")
        AddTxParameter("@AditionalPersonsTotalValue", System.Data.SqlDbType.VarChar, 10, "AditionalPersonsTotalValue")
        AddTxParameter("@Guarantee", System.Data.SqlDbType.Bit, 1, "Guarantee")
        AddTxParameter("@GuaranteeDescription", System.Data.SqlDbType.VarChar, 100, "GuaranteeDescription")
        AddTxParameter("@FileDetailID", System.Data.SqlDbType.Int, 4, "FileDetailID")

        Return oParams

    End Function

    Private Function CreatePaymentParams() As Collection
        oParams = New Collection
        'AddTxParameter("@Id", System.Data.SqlDbType.Int, 4, "Id")
        AddTxParameter("@FileDetailId", System.Data.SqlDbType.Int, 4, "FileDetailId")
        AddTxParameter("@PaymentMethodId", System.Data.SqlDbType.Int, 4, "PaymentMethodId")
        AddTxParameterDec("@Value", System.Data.SqlDbType.Decimal, 9, "Value", CType(18, Byte), CType(4, Byte))
        AddTxParameter("@PaymentCardId", System.Data.SqlDbType.Int, 4, "CardId")
        AddTxParameter("@VoucherNumber", System.Data.SqlDbType.VarChar, 15, "VoucherNumber")
        AddTxParameter("@Authorization", System.Data.SqlDbType.VarChar, 50, "Authorization")
        Return oParams
    End Function

    Private Function CreatetktParams() As Collection
        oParams = New Collection
        AddTxParameter("@FileDetailId", System.Data.SqlDbType.Int, 4, "FileDetailId")
        AddTxParameter("@SupplierId", System.Data.SqlDbType.Int, 4, "SupplierId")
        AddTxParameter("@SerieNumber", System.Data.SqlDbType.VarChar, 6, "SerieNumber")
        AddTxParameter("@TicketNumber", System.Data.SqlDbType.VarChar, 10, "TicketNumber")
        AddTxParameter("@IsConjunted", System.Data.SqlDbType.Bit, 1, "IsConjunted")
        AddTxParameter("@IsChecked", System.Data.SqlDbType.Bit, 1, "IsChecked")
        AddTxParameter("@IsElectronic", System.Data.SqlDbType.Bit, 1, "IsElectronic")
        AddTxParameter("@SpecialStock", System.Data.SqlDbType.Int, 4, "StockSpecialId")
        'AddTxParameter("@IataCode", System.Data.SqlDbType.VarChar, 10, "IataCode")

        Dim oParam As New SqlClient.SqlParameter("@Result", "")
        oParam.Direction = ParameterDirection.ReturnValue
        oParams.Add(oParam)
        Return oParams
    End Function

    Private Function CreateSecondTktParams() As Collection
        oParams = New Collection

        AddTxParameter("@FileDetailId", System.Data.SqlDbType.Int, 4, "FileDetailId")
        AddTxParameter("@TicketNumber", System.Data.SqlDbType.VarChar, 20, "TicketNumber")
        AddTxParameterDec("@TicketValue", System.Data.SqlDbType.Decimal, 9, "TicketValue", CType(18, Byte), CType(4, Byte))
        AddTxParameter("@CouponNumber", System.Data.SqlDbType.Int, 4, "CouponNumber")


        Return oParams
    End Function

    Private Function CreateItineraryParams() As Collection
        oParams = New Collection
        AddTxParameter("@AirClassId", System.Data.SqlDbType.Int, 4, "AirClassId")
        AddTxParameter("@DepartureDate", System.Data.SqlDbType.DateTime, 8, "DepartureDate")
        AddTxParameter("@ArrivalDate", System.Data.SqlDbType.DateTime, 8, "ArrivalDate")
        AddTxParameter("@FlightNumber", System.Data.SqlDbType.VarChar, 5, "FlightNumber")
        AddTxParameter("@DetailFileId", System.Data.SqlDbType.Int, 4, "FileDetailId")
        AddTxParameter("@DepartureAirportIATACode", System.Data.SqlDbType.VarChar, 3, "DepartureAirportIATACode")
        AddTxParameter("@ArrivalAirportIATACode", System.Data.SqlDbType.VarChar, 3, "ArrivalAirportIATACode")
        AddTxParameter("@Refund", System.Data.SqlDbType.Bit, 1, "Refund")
        Return oParams
    End Function

    Private Function CreateFileparams() As Collection
        oParams = New Collection
        AddTxParameter("@Id", System.Data.SqlDbType.Int, 4, "Id")
        oParams.Item(1).Direction = ParameterDirection.InputOutput
        'AddTxParameter("@CreationDate", System.Data.SqlDbType.DateTime, 8, "CreationDate")
        AddTxParameter("@PNR", System.Data.SqlDbType.VarChar, 10, "PNR")
        AddTxParameter("@AgencyBranchId", System.Data.SqlDbType.Int, 4, "AgencyBranchId")
        AddTxParameter("@UserCode", System.Data.SqlDbType.VarChar, 10, "UserCode")
        AddTxParameter("@CustomerId", System.Data.SqlDbType.Int, 4, "CustomerId")
        AddTxParameter("@FileStateId", System.Data.SqlDbType.Int, 4, "FileStateId")
        AddTxParameter("@CoinIATACode", System.Data.SqlDbType.VarChar, 3, "CoinIATACode")
        AddTxParameter("@IATACode", System.Data.SqlDbType.VarChar, 3, "IATACode")
        'MOD. EGONZALEZ 2009/09/7 
        AddTxParameter("@Observation", System.Data.SqlDbType.VarChar, 8000, "Observation")
        AddTxParameter("@EmpSalesmanId", System.Data.SqlDbType.Int, 4, "EmpSalesmanId")
        AddTxParameter("@EmpAgentId", System.Data.SqlDbType.Int, 4, "EmpAgentId")
        AddTxParameter("@SalesTypeId", System.Data.SqlDbType.Int, 4, "SalesTypeId")
        AddTxParameter("@ServiceOrder", System.Data.SqlDbType.VarChar, 20, "ServiceOrder")
        AddTxParameter("@DestinationID", System.Data.SqlDbType.Int, 4, "DestinationID")
        AddTxParameter("@ConditionOfSale", System.Data.SqlDbType.VarChar, 20, "ConditionOfSale")

        Return oParams
    End Function

    Private Function CreateUpdFileparams() As Collection
        oParams = New Collection
        AddTxParameter("@Id", System.Data.SqlDbType.Int, 4, "Id")
        oParams.Item(1).Direction = ParameterDirection.InputOutput
        AddTxParameter("@CoinIATACode", System.Data.SqlDbType.VarChar, 3, "CoinIATACode")
        AddTxParameter("@Observation", System.Data.SqlDbType.VarChar, 8000, "Observation")
        AddTxParameter("@EmpSalesmanId", System.Data.SqlDbType.Int, 4, "EmpSalesmanId")
        AddTxParameter("@EmpAgentId", System.Data.SqlDbType.Int, 4, "EmpAgentId")
        AddTxParameter("@SalesTypeId", System.Data.SqlDbType.Int, 4, "SalesTypeId")
        AddTxParameter("@ServiceOrder", System.Data.SqlDbType.VarChar, 20, "ServiceOrder")
        AddTxParameter("@DestinationID", System.Data.SqlDbType.Int, 4, "DestinationID")
        Return oParams
    End Function



    Public Property DestinationId() As Integer
        Get
            Return mintDestinationId
        End Get
        Set(ByVal Value As Integer)
            mintDestinationId = Value
        End Set
    End Property
    Public Property ConditionOfSale() As Integer
        Get
            Return mConditionOfSale
        End Get
        Set(ByVal Value As Integer)
            mConditionOfSale = Value
        End Set
    End Property


    Private Function CreateDetailparams() As Collection
        oParams = New Collection

        AddTxParameter("@Id", System.Data.SqlDbType.Int, 4, "Id")
        oParams.Item(1).Direction = ParameterDirection.InputOutput
        AddTxParameter("@ProductId", System.Data.SqlDbType.Int, 4, "ProductId")
        AddTxParameterDec("@FareWithTaxes", System.Data.SqlDbType.Decimal, 9, "FareWithTaxes", CType(18, Byte), CType(4, Byte))
        AddTxParameterDec("@FareWithOutTaxes", System.Data.SqlDbType.Decimal, 9, "Fare", CType(18, Byte), CType(4, Byte))
        AddTxParameter("@AmadeusValidationValue", System.Data.SqlDbType.VarChar, 50, "AmadeusValidationValue")
        AddTxParameter("@FileId", System.Data.SqlDbType.Int, 4, "FileId")
        AddTxParameter("@TMR", System.Data.SqlDbType.Decimal, 9, "TMR")
        AddTxParameter("@PaxFirstName", System.Data.SqlDbType.VarChar, 30, "PaxFirstName")
        AddTxParameter("@PaxLastName", System.Data.SqlDbType.VarChar, 30, "PaxLastName")
        AddTxParameter("@PaxType", System.Data.SqlDbType.VarChar, 5, "PaxType")
        If CBool(moCustomer.HEmployees) Then AddTxParameter("@CEmyId", System.Data.SqlDbType.Int, 4, "CEmyId")
        If CBool(moCustomer.HCostCenter) Then AddTxParameter("@CCostCenterId", System.Data.SqlDbType.Int, 4, "CCostCenterId")
        If CBool(moCustomer.HReasonCode) Then AddTxParameter("@CReasonCodeId", System.Data.SqlDbType.Int, 4, "CReasonCodeId")
        AddTxParameter("@ProductStateId", System.Data.SqlDbType.Int, 4, "ProductStateId")
        AddTxParameter("@DestinationID", System.Data.SqlDbType.Int, 4, "DestinationID")
        AddTxParameter("@SupplierId", System.Data.SqlDbType.Int, 4, "SupplierId")
        AddTxParameter("@ServiceSupplierId", System.Data.SqlDbType.Int, 4, "ServiceSupplierId")
        AddTxParameter("@DiscountId", System.Data.SqlDbType.Int, 4, "DiscountID")
        AddTxParameter("@PriceRefID", System.Data.SqlDbType.Int, 4, "PriceRefID")
        AddTxParameter("@ModesPayment", System.Data.SqlDbType.Int, 4, "ModesPayment")
        AddTxParameter("@ReferenceDate", System.Data.SqlDbType.DateTime, 8, "ReferenceDate")
        AddTxParameter("@ReferenceValue", System.Data.SqlDbType.Int, 4, "ReferenceValue")
        AddTxParameter("@PaymentModified", System.Data.SqlDbType.Bit, 4, "PaymentModified")
        AddTxParameterDec("@ForeignFare", System.Data.SqlDbType.Decimal, 9, "ForeignFare", CType(18, Byte), CType(4, Byte))
        AddTxParameter("@TourCode", System.Data.SqlDbType.VarChar, 15, "TourCode")
        'ojh 12/06/2007
        AddTxParameter("@CommisionCodeId", System.Data.SqlDbType.Int, 4, "CommisionCodeId")

        AddTxParameter("@ReferenceFareDIAN", System.Data.SqlDbType.Decimal, 18, "ReferenceFareDIAN")
        AddTxParameter("@TipoIDentPax", System.Data.SqlDbType.VarChar, 10, "TipoIDentPax")
        AddTxParameter("@NumIdentPAX", System.Data.SqlDbType.VarChar, 20, "NumIdentPAX")


        'oParams.Item(1).Direction = ParameterDirection.InputOutput
        'AddTxParameter("@CreationDate", System.Data.SqlDbType.DateTime, 8, "CreationDate")
        Return oParams

    End Function

    Private Function CreateUpd_Detailparams() As Collection
        oParams = New Collection

        AddTxParameter("@Id", System.Data.SqlDbType.Int, 4, "Id")
        oParams.Item(1).Direction = ParameterDirection.InputOutput
        If CBool(moCustomer.HEmployees) Then AddTxParameter("@CEmyId", System.Data.SqlDbType.Int, 4, "CEmyId")
        If CBool(moCustomer.HCostCenter) Then AddTxParameter("@CCostCenterId", System.Data.SqlDbType.Int, 4, "CCostCenterId")
        If CBool(moCustomer.HReasonCode) Then AddTxParameter("@CReasonCodeId", System.Data.SqlDbType.Int, 4, "CReasonCodeId")
        ''''
        AddTxParameterDec("@FareWithTaxes", System.Data.SqlDbType.Decimal, 9, "FareWithTaxes", CType(18, Byte), CType(4, Byte))
        AddTxParameterDec("@FareWithOutTaxes", System.Data.SqlDbType.Decimal, 9, "Fare", CType(18, Byte), CType(4, Byte))
        AddTxParameter("@PaxFirstName", System.Data.SqlDbType.VarChar, 30, "PaxFirstName")
        AddTxParameter("@PaxLastName", System.Data.SqlDbType.VarChar, 30, "PaxLastName")
        AddTxParameter("@tourCode", System.Data.SqlDbType.VarChar, 30, "TourCode")
        AddTxParameterDec("@ForeignFare", System.Data.SqlDbType.Decimal, 9, "ForeignFare", CType(18, Byte), CType(4, Byte))


        ''''
        AddTxParameter("@DestinationID", System.Data.SqlDbType.Int, 4, "DestinationID")
        AddTxParameterDec("@TMR", System.Data.SqlDbType.Decimal, 9, "TMR", CType(18, Byte), CType(4, Byte))
        AddTxParameter("@TipoIDentPax", System.Data.SqlDbType.VarChar, 10, "TipoIDentPax")
        AddTxParameter("@NumIdentPAX", System.Data.SqlDbType.VarChar, 20, "NumIdentPAX")


        Return oParams

    End Function

    Private Function CreateUpd_TicketParams()
        oParams = New Collection

        AddTxParameter("@Id", System.Data.SqlDbType.Int, 4, "Id")
        oParams.Item(1).Direction = ParameterDirection.InputOutput
        AddTxParameter("@StockSpecialId", System.Data.SqlDbType.Int, 4, "StockSpecialId")
        AddTxParameter("@Iatacode", System.Data.SqlDbType.VarChar, 10, "Iatacode")
        'If CBool(moCustomer.HReasonCode) Then AddTxParameter("@CReasonCodeId", System.Data.SqlDbType.Int, 4, "CReasonCodeId")
        Return oParams

    End Function

    Private Function CreateTaxParams() As Collection
        oParams = New Collection
        AddTxParameter("@TaxCode", System.Data.SqlDbType.VarChar, 4, "TaxCode")
        'AddTxParameter("@Value", System.Data.SqlDbType.VarChar, 10, "Value")
        AddTxParameterDec("@Value", System.Data.SqlDbType.Decimal, 9, "Value", CType(18, Byte), CType(4, Byte))
        AddTxParameter("@FileDetailId", System.Data.SqlDbType.Int, 4, "FileDetailsId")
        AddTxParameterDec("@Base", System.Data.SqlDbType.Decimal, 9, "Base", CType(18, Byte), CType(4, Byte))
        Return oParams
    End Function

    Private Function CreateDeletePaymParams() As Collection
        oParams = New Collection
        AddTxParameter("@ID", System.Data.SqlDbType.Int, 4, "Id")
        Return oParams
    End Function

    Private Function CreateDeleteItiParams() As Collection
        oParams = New Collection
        AddTxParameter("@ID", System.Data.SqlDbType.Int, 4, "Id")
        Return oParams
    End Function

    Private Function CreateDeleteTaxes_Params() As Collection
        oParams = New Collection
        AddTxParameter("@ID", System.Data.SqlDbType.Int, 4, "Id")
        Return oParams
    End Function

    Public Function Bill() As Boolean

    End Function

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

    Private Function CreateHotelDataset() As DataSet
        Dim dsHotelSegment As New DataSet
        Dim dr As DataRow
        dsHotelSegment.Tables.Add("HotelSegment")
        dsHotelSegment.Tables("HotelSegment").Columns.Add("ID", System.Type.GetType("System.Int32"))
        dsHotelSegment.Tables("HotelSegment").Columns.Add("HotelIATACode", System.Type.GetType("System.String"))
        dsHotelSegment.Tables("HotelSegment").Columns.Add("RoomsNumber", System.Type.GetType("System.Int32"))
        dsHotelSegment.Tables("HotelSegment").Columns.Add("CheckInDate", System.Type.GetType("System.DateTime"))
        dsHotelSegment.Tables("HotelSegment").Columns.Add("CheckOutDate", System.Type.GetType("System.DateTime"))
        dsHotelSegment.Tables("HotelSegment").Columns.Add("Occupancy", System.Type.GetType("System.String"))
        dsHotelSegment.Tables("HotelSegment").Columns.Add("RoomType", System.Type.GetType("System.String"))
        dsHotelSegment.Tables("HotelSegment").Columns.Add("RoomRateType", System.Type.GetType("System.String"))
        dsHotelSegment.Tables("HotelSegment").Columns.Add("ConfirmationCode", System.Type.GetType("System.String"))
        dsHotelSegment.Tables("HotelSegment").Columns.Add("AditionalPersonsNumber", System.Type.GetType("System.String"))
        dsHotelSegment.Tables("HotelSegment").Columns.Add("AditionalPersonsTotalValue", System.Type.GetType("System.String"))
        dsHotelSegment.Tables("HotelSegment").Columns.Add("Guarantee", System.Type.GetType("System.Boolean"))
        dsHotelSegment.Tables("HotelSegment").Columns.Add("GuaranteeDescription", System.Type.GetType("System.String"))
        dsHotelSegment.Tables("HotelSegment").Columns.Add("Observations", System.Type.GetType("System.String"))
        dsHotelSegment.Tables("HotelSegment").Columns.Add("FileDetailID", System.Type.GetType("System.Int32"))
        dsHotelSegment.Tables("HotelSegment").Columns.Add("Element", System.Type.GetType("System.Int32"))
        Return dsHotelSegment
    End Function

    Public Function DownloadPNR() As DataSet
        Dim o1AApi As New clsAmadeusApi

        Try


            dsPNR = o1AApi.PNR("RT" & Me.PNRNumber)
            'Return dsPNR
        Catch ex As Exception

            Me.ErrorID = enError.DownloadPNR
            Me.ErrorDescription = ex.Message
            Return Nothing
        End Try

        mEnTktState = o1AApi.PNRTicketState
        If o1AApi.MessageError = "" Then
            If Not dsPNR Is Nothing Then
                Call AddFile()
                Try
                    Me.dsDownLoadPNR = dsPNR
                    Call addFiledetailsNuevo(Me.Id)
                    Call AddAdminFare(Me.Id)


                    'Call AddFileDetails(Me.Id)
                Catch ex As Exception
                    Me.ErrorID = Me.enError.NoSupplier
                    Me.ErrorDescription = "Proveedor no esta asociado al producto"
                    Throw New Exception(Me.ErrorDescription)
                End Try
                'Call AddTaxes()
                'Call AddItinerary(1)
                'Call AddPayment()
                'Saco la info de revisados
                'Call ExtractCheked()
            Else
                Me.ErrorID = enError.NoEmitTKT
                Me.ErrorDescription = "En el PNR seleccionado no se han emitido tiquetes"
                Return Nothing
            End If
        Else 'Error 
            Me.ErrorID = enError.NoEmitTKT
            Me.ErrorDescription = "Imposible descargar el PNR. Verifique su session con Amadeus"
            Throw New Exception(Me.ErrorDescription)
        End If
        o1AApi = Nothing
        Return mdsFileStructure
    End Function

    Private Function ExtractCheked()
        Dim drCheked As DataRow
        Dim drTicket As DataRow
        Dim PaxAssoc As String
        Dim PaxAsociationsPos As Integer
        Dim strtext As String
        Dim SpecificPayment As String
        Dim slashPos As Integer
        Dim CheckedValue As Decimal
        Dim strdocument As String
        Dim blnAll As Boolean


        For Each drCheked In dsPNR.Tables("FareOriginalIssueElement").Rows
            strtext = drCheked.Item("text")
            'Verifico asociacion de pasajeros
            If IsDBNull(drCheked.Item("PaxAssociations")) Then
                blnAll = True
            Else
                SpecificPayment = drCheked.Item("PaxAssociations")
            End If

            For Each drTicket In mdsFileStructure.Ticket.Rows

                If InStr(SpecificPayment, drTicket.Item("Element"), CompareMethod.Text) > 0 Or blnAll Then
                    strtext = Mid(drCheked.Item("SecIssuedInExcDocument"), 2)
                    slashPos = InStr(strtext, "/", CompareMethod.Text)
                    If slashPos <> 0 Then

                        strdocument = Mid(strtext, 1, slashPos)
                        '/cop12300
                        If IsNumeric(Mid(strtext, slashPos + 4)) Then
                            drTicket.Item("SecondValue") = Mid(strtext, slashPos + 4)
                        End If

                    Else
                        strdocument = strtext
                    End If
                    drTicket.Item("SecondTicket") = strdocument
                    drTicket.Item("Ischecked") = True
                End If
            Next

        Next
    End Function

    Public Property FileStructure() As Billing.dsTravelFile
        Get
            Return mdsFileStructure
        End Get
        Set(ByVal Value As Billing.dsTravelFile)
            mdsFileStructure = Value
        End Set
    End Property

    Private Function AddPayment()
        Dim drPayment As DataRow
        Dim FpElement() As String
        Const METHOD As Integer = 3
        Const CARDID As Integer = 3

        For Each drPayment In dsPNR.Tables("FareFormofPaymentElement").Rows
            If IsDBNull(drPayment.Item("SegmentAssociations")) Then

                FpElement = ParseFpText(drPayment.Item("Text"), "")

            Else
                FpElement = ParseFpText(drPayment.Item("Text"), drPayment.Item("SegmentAssociations"))
            End If

            'mdsFileStructure.Payments.AddPaymentsRow(i,i, FpElement(METHOD),me.PNRTotalValue,FpElement(CARDID),
        Next

    End Function
    Public Function DeleteFile(ByVal IdFile As Integer) As Boolean
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        odb.SPName = "sp_DeleteFile"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        oParams = New Collection
        AddOParameter("@IdExpedient", IdFile, DbType.Int64)
        AddParameterDir("@State", 0, DbType.Int16, ParameterDirection.InputOutput)

        If odb.ExecuteSP(oParams) Then
            Return oParams.Item(2).VALUE
        Else
            Me.ErrorDescription = odb.ErrorDescription
            Return False
        End If

    End Function

    Public Function LoadPaymentCharacteristics() As DataSet
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        odb.SPName = "sp_listPaymentCardsAndMethods"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        oParams = New Collection
        AddOParameter("@CUSTOMERID", Me.CustomerID, DbType.Int64)
        If odb.ExecuteSP(oParams) Then
            Return odb.Dataset
        Else
            Return Nothing
        End If
    End Function

    Public Function LoadPaymentCharacteristicsRef() As DataSet
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        odb.SPName = "sp_listPaymentCardsAndMethods"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        oParams = New Collection
        AddOParameter("@CUSTOMERID", Me.CustomerID, DbType.Int64)
        If odb.ExecuteSP(oParams) Then
            Return odb.Dataset
        Else
            Return Nothing
        End If
    End Function
    'Private Function ParseFpText(ByVal strText As String)
    '  Dim intPos As Integer
    '  Dim fp(8) As String
    '  Dim dsPaymentCards As DataSet
    '  Dim dr() As DataRow
    '  Dim strCardNumber As String
    '  Dim strCardDate As String
    '  Dim strVoucher As Integer
    '  Dim initialPax As Integer
    '  Dim LastPax As Integer
    '  Dim drFileDetail() As DataRow
    '  Dim ItemValue As Double
    '  Dim strCardClass As String
    '  Dim I As Integer
    '  Dim PaymentDesc As String

    '  Const PAYMENTMETHOD As Integer = 3
    '  Const PAYMENTCARDID As Integer = 4
    '  Const EXPIRATIONDATE As Integer = 5
    '  Const VOUCHER As Integer = 6
    '  Const SEGMENTS As Integer = 7
    '  Const PAXS As Integer = 8

    '  strText = Trim(strText)
    '  fp(0) = Mid(strText, 1, 3) 'Linea
    '  fp(1) = Mid(strText, 4, 3) 'Fp
    '  fp(2) = Mid(strText, 7, 4) 'Pax o Cash


    '  If dsPaymentCards Is Nothing Then 'Primera vez
    '    dsPaymentCards = LoadPaymentCharacteristics()
    '  End If

    '  dr = dsPaymentCards.Tables(PMETHODSTABLE).Select("code='CA'")
    '  PaymentDesc = dr(0).Item("Name")
    '  If fp(2) = "CASH" Then
    '    'Filtro la forma de Pago
    '    dr = dsPaymentCards.Tables(PMETHODSTABLE).Select("code='CA'")
    '    ParseCash(strText, dr(0).Item("Id"), PaymentDesc)
    '    Exit Function
    '  End If
    '  'Filtro la forma de Pago
    '  dr = dsPaymentCards.Tables(PMETHODSTABLE).Select("code='" & Mid(strText, 11, 2) & "'")

    '  If dr.GetLength(0) > 0 Then
    '    'Guardo id de la forma de pago
    '    fp(PAYMENTMETHOD) = dr(0).Item("Id")
    '    PaymentDesc = dr(0).Item("Name")
    '  Else
    '    Throw New Exception("Forma de Pago no encontrada")
    '  End If

    '  intPos = InStr(strText, "/")
    '  Select Case dr(0).Item("Code")
    '    Case "CC" 'Credit Card
    '      ' Si es Credit Card Busco Id de la Tarjeta del Cliente
    '      strCardNumber = Mid(strText, 15, intPos - 15)
    '      strCardClass = Mid(strText, 13, 2)
    '      dr = dsPaymentCards.Tables(CARDSTABLE).Select("code='" & strCardClass & "' AND " _
    '      & "Number='" & strCardNumber & "'")

    '      intPos = InStr(strText, "/")
    '      strText = Mid(strText, intPos + 1)
    '      intPos = InStr(strText, "/")
    '      fp(EXPIRATIONDATE) = Mid(strText, 1, intPos - 1) ' fecha de Expiracion
    '      strText = Mid(strText, intPos + 1)
    '      intPos = InStr(strText, "/")
    '      If Mid(strText, 1, 1) = "N" And IsNumeric(Mid(strText, 2, 1)) Then
    '        fp(VOUCHER) = Mid(strText, 1, intPos - 1) ' Codigo de Confirmacion

    '      Else 'SI VIENE MONEDA Y VALOR
    '        ItemValue = Mid(strText, 4, intPos - 4)
    '        strText = Mid(strText, intPos + 1)
    '      End If

    '      If dr.GetLength(0) > 0 Then
    '        'Guardo Id de la tarjeta del cliente
    '        fp(PAYMENTCARDID) = dr(0).Item("id")
    '      Else
    '        If InsertCustomerCard(strCardNumber, strCardClass, fp(EXPIRATIONDATE)) Then
    '          fp(PAYMENTCARDID) = oParams.Item(6).value
    '        Else
    '          Throw New Exception("El cliente no tiene asociada la tarjeta con la que se realiza el pago" & _
    '          vbNewLine & "Imposible Almacenar tarjeta de Cliente, intentelo Manualmente")
    '        End If
    '      End If
    '    Case "CA" 'Cash
    '      fp(PAYMENTCARDID) = "0"
    '      fp(EXPIRATIONDATE) = "0"
    '      fp(VOUCHER) = "0"

    '  End Select

    '  strText = Mid(strText, intPos + 1)
    '  intPos = InStr(strText, "/")
    '  If intPos = 0 Then
    '    fp(SEGMENTS) = Mid(strText, 2) ' guardo segmentos
    '  Else
    '    fp(SEGMENTS) = Mid(strText, 2, intPos - 2)
    '    'strText = Mid(strText, intPos + 1)
    '    'intPos = InStr(strText, "/")
    '  End If

    '  If intPos = 0 Then
    '    mdsFileStructure.Payments.AddPaymentsRow(I, I, fp(PAYMENTMETHOD), Me.PNRTotalValue, fp(PAYMENTCARDID), fp(VOUCHER), 1, PaymentDesc, "")
    '  Else
    '    strText = Mid(strText, intPos + 1)
    '    fp(PAXS) = Mid(strText, 2)
    '    'Valido para que pax aplica el pago
    '    intPos = InStr(fp(PAXS), "-")
    '    If intPos > 0 Then
    '      If InStr(fp(PAXS), ",") > 0 Then
    '        mdsFileStructure.Payments.AddPaymentsRow(I, I, fp(PAYMENTMETHOD), Me.PNRTotalValue, fp(PAYMENTCARDID), fp(VOUCHER), 1, PaymentDesc, "")
    '      Else
    '        initialPax = Val(Mid(fp(PAXS), intPos - 1, 1))
    '        LastPax = Val(Mid(fp(PAXS), intPos + 1, 1))
    '        For I = initialPax To LastPax
    '          drFileDetail = mdsFileStructure.FileDetails.Select("Element=" & I)
    '          ItemValue = drFileDetail(0).Item("fareWithTaxes")
    '          mdsFileStructure.Payments.AddPaymentsRow(I, I, fp(PAYMENTMETHOD), ItemValue, fp(PAYMENTCARDID), fp(VOUCHER), I, PaymentDesc, "")
    '        Next
    '      End If
    '    End If
    '  End If

    'End Function


    Private SpecificPayment As String

    Private Function ParseFpText(ByVal strText As String, ByVal StrSegments As String)
        Dim intPos As Integer
        Dim fp(8) As String

        'dsPaymentCards = New DataSet
        Dim dr() As DataRow
        Dim strCardNumber As String
        Dim strCardDate As String
        Dim strVoucher As Integer
        Dim initialPax As Integer
        Dim LastPax As Integer
        Dim drFileDetail() As DataRow
        Dim ItemValue As Double
        Dim strCardClass As String
        Dim I As Integer
        Dim PaymentDesc As String
        Const PAYMENTMETHOD As Integer = 3
        Const PAYMENTCARDID As Integer = 4
        Const EXPIRATIONDATE As Integer = 5
        Const VOUCHER As Integer = 6
        Const SEGMENTS As Integer = 7
        Const PAXS As Integer = 8
        Dim posCorrer As Integer
        Dim drDetail As DataRow
        Dim strFPTemp As String
        Dim k As Integer
        Dim initialPaxAssoc As Integer
        Dim EndPaxAssoc As Integer
        Dim posRev As Int16
        Dim blnrevisado As Boolean
        Dim strInfOwner As String
        'strText = strText
        SpecificPayment = ""
        posRev = InStr(strText, " O/", CompareMethod.Text)

        If posRev > 0 Then
            strText = Mid(strText, 1, posRev) & Mid(strText, InStr(strText, "+/") + 2)
        End If

        If InStr(strText, " INF ", CompareMethod.Text) > 0 Then
            'El pago esta asociado al infante
            strInfOwner = "100"
        Else
            strInfOwner = ""
        End If
        fp(0) = Mid(strText, 1, 2) 'Linea
        If CInt(fp(0)) > 9 Then posCorrer = 1

        fp(1) = Mid(strText, 3 + posCorrer, 3) 'Fp
        fp(2) = Mid(strText, 6 + posCorrer, 4) 'Pax o Cash
        Dim intSearchPos As Integer
        Dim PaxAsociations As String
        Dim PaxAsociationsPos As String
        PaxAsociationsPos = InStr(strText, "/P", CompareMethod.Text)
        If PaxAsociationsPos <> 0 Then
            strFPTemp = Mid(strText, InStr(strText, "/P", CompareMethod.Text))
            If InStr(strFPTemp, "-", CompareMethod.Text) Then
                initialPaxAssoc = Mid(strFPTemp, InStr(strFPTemp, "-", CompareMethod.Text) - 1, 1)
                EndPaxAssoc = Mid(strFPTemp, InStr(strFPTemp, "-", CompareMethod.Text) + 1, 1)

                For k = initialPaxAssoc To EndPaxAssoc
                    PaxAsociations = k
                    SpecificPayment += k & ","
                Next
            Else
                PaxAsociations = Mid(strText, PaxAsociationsPos + 2, 1)
                SpecificPayment += PaxAsociations & strInfOwner & ","
            End If
        ElseIf strInfOwner <> "" Then
            'no esta asociado por Pax ej /P1 , pero es del infante 
            'Como no se el pax con el que va el inf 
            'asocio el pago a todos los PAX que vayan con INF
            'Solo uno tendra el element igual
            For I = 1 To 9
                SpecificPayment += I & "100" & ","
                PaxAsociations += I & "100"
            Next

        End If

        If InStr(strText, "PAX", CompareMethod.Text) > 0 Or InStr(strText, " INF", CompareMethod.Text) > 0 Then
            intSearchPos = 4
            fp(2) = Mid(strText, 7 + intSearchPos, 4)
        Else
            intSearchPos = 0
        End If

        If dsPaymentCards Is Nothing Then 'Primera vez
            dsPaymentCards = LoadPaymentCharacteristics()
        End If
        dr = dsPaymentCards.Tables(PMETHODSTABLE).Select("code='CA'")
        PaymentDesc = dr(0).Item("Name")
        If fp(2) = "CASH" Then
            'Filtro la forma de Pago
            dr = dsPaymentCards.Tables(PMETHODSTABLE).Select("code='CA'")
            PaymentDesc = dr(0).Item("Name")
            ParseCash(strText, dr(0).Item("Id"), PaymentDesc, SpecificPayment)
            'PaxAsociations
            Exit Function
        End If


        'Filtro la forma de Pago
        dr = dsPaymentCards.Tables(PMETHODSTABLE).Select("code='" & Mid(strText, 7 + intSearchPos, 2) & "'")
        If dr.GetLength(0) > 0 Then
            'Guardo id de la forma de pago
            fp(PAYMENTMETHOD) = dr(0).Item("Id")
            PaymentDesc = dr(0).Item("Name")
        Else
            Throw New Exception("Forma de Pago no encontrada")
        End If
        intPos = InStr(strText, "/")
        Select Case dr(0).Item("Code")
            Case "CC" 'Credit Card
                ' Si es Credit Card Busco Id de la Tarjeta del Cliente
                strCardNumber = Mid(strText, 11 + intSearchPos, intPos - 15)
                strCardClass = Mid(strText, 9 + intSearchPos, 2)
                dr = dsPaymentCards.Tables(CARDSTABLE).Select("code='" & strCardClass & "' AND " _
                & "Number='" & strCardNumber & "'")
                intPos = InStr(strText, "/")
                strText = Mid(strText, intPos + 1)
                intPos = InStr(strText, "/")
                fp(EXPIRATIONDATE) = Mid(strText, 1, intPos - 1) ' fecha de Expiracion
                strText = Mid(strText, intPos + 1)
                intPos = InStr(strText, "/")
                If (Mid(strText, 1, 1) = "N" Or Mid(strText, 1, 1) = "A") And IsNumeric(Mid(strText, 2, 1)) Then
                    If intPos > 0 Then
                        fp(VOUCHER) = Mid(strText, 1, intPos - 1) ' Codigo de Confirmacion
                    Else
                        fp(VOUCHER) = Mid(strText, 1, Len(strText)) ' Codigo de Confirmacion
                    End If
                Else 'SI VIENE MONEDA Y VALOR
                    ItemValue = Mid(strText, 4, intPos - 4)
                    strText = Mid(strText, intPos + 1)
                End If
                If dr.GetLength(0) > 0 Then
                    'Guardo Id de la tarjeta del cliente
                    fp(PAYMENTCARDID) = dr(0).Item("id")
                Else
                    If InsertCustomerCard(strCardNumber, strCardClass, fp(EXPIRATIONDATE)) Then
                        fp(PAYMENTCARDID) = oParams.Item(6).value
                    Else
                        Throw New Exception("El cliente no tiene asociada la tarjeta con la que se realiza el pago" &
                        vbNewLine & "Imposible Almacenar tarjeta de Cliente, intentelo Manualmente")
                    End If
                End If
            Case "CA" 'Cash
                fp(PAYMENTCARDID) = "0"
                fp(EXPIRATIONDATE) = "0"
                fp(VOUCHER) = "0"
        End Select

        If InStr(strText, "/S", CompareMethod.Text) > 0 Then
            strText = Mid(strText, intPos + 1)
            intPos = InStr(strText, "/")
            If intPos = 0 Then
                fp(SEGMENTS) = Mid(strText, 2) ' guardo segmentos
            Else
                fp(SEGMENTS) = Mid(strText, 2, intPos - 2)
                'strText = Mid(strText, intPos + 1)
                'intPos = InStr(strText, "/")
            End If
        End If

        If intPos = 0 And PaxAsociations = "" Then
            For Each drDetail In mdsFileStructure.FileDetails.Rows
                I = mdsFileStructure.Payments.Rows.Count + 1
                If InStr(drDetail.Item("segmentAssociations"), StrSegments, CompareMethod.Text) > 0 Then
                    mdsFileStructure.Payments.AddPaymentsRow(I, I, fp(PAYMENTMETHOD), drDetail.Item("FarewithTaxes"), fp(PAYMENTCARDID), fp(VOUCHER), drDetail.Item("Element"), PaymentDesc, "", "")
                End If

            Next
        Else
            strText = Mid(strText, intPos + 1)

            'fp(PAXS) = Mid(strText, 2)
            fp(PAXS) = SpecificPayment

            'Valido para que pax aplica el pago
            intPos = InStr(fp(PAXS), "-")
            If intPos = 0 Then
                If InStr(fp(PAXS), ",") = 0 Then ' no viene coma (viene solo 1 pax asociado)
                    I = mdsFileStructure.Payments.Rows.Count + 1
                    mdsFileStructure.Payments.AddPaymentsRow(I, I, fp(PAYMENTMETHOD), Me.PNRTotalValue, fp(PAYMENTCARDID), fp(VOUCHER), 1, PaymentDesc, "", "")
                Else
                    For Each drDetail In mdsFileStructure.FileDetails.Rows
                        I = mdsFileStructure.Payments.Rows.Count + 1
                        If InStr(SpecificPayment, drDetail.Item("Element") & ",", CompareMethod.Text) <> 0 Then
                            mdsFileStructure.Payments.AddPaymentsRow(I, I, fp(PAYMENTMETHOD), drDetail.Item("FarewithTaxes"), fp(PAYMENTCARDID), fp(VOUCHER), drDetail.Item("Element"), PaymentDesc, "", "")
                            'retiro ese para que no vuelva a ser agregado
                            SpecificPayment = Mid(SpecificPayment, InStr(SpecificPayment, drDetail.Item("Element") & ",", CompareMethod.Text) + 1)
                        End If
                    Next
                End If
            Else ' viene - osea desde hasta
                initialPax = Val(Mid(fp(PAXS), intPos - 1, 1))
                LastPax = Val(Mid(fp(PAXS), intPos + 1, 1))

                For I = initialPax To LastPax
                    drFileDetail = mdsFileStructure.FileDetails.Select("Element=" & I)
                    ItemValue = drFileDetail(0).Item("fareWithTaxes")
                    If InStr(SpecificPayment, drDetail.Item("Element") & ",", CompareMethod.Text) <> 0 Then
                        mdsFileStructure.Payments.AddPaymentsRow(mdsFileStructure.Payments.Rows.Count + 1, I, fp(PAYMENTMETHOD), ItemValue, fp(PAYMENTCARDID), fp(VOUCHER), I, PaymentDesc, "", "")
                    End If
                Next
            End If
        End If
    End Function

    Private Function ParseCash(ByVal strLine As String, ByVal PmethodID As Integer, ByVal PaymentDesc As String, ByVal PaxAss As String)
        Dim dr As DataRow
        Dim drPaymentMethod() As DataRow
        Dim i As Integer
        Dim PlusPos As Integer
        Dim strPayment As String
        Dim strPayment1 As String
        Dim CCNumber As String
        Dim CCClass As String
        Dim PaymentValue As Decimal
        Dim CodConf As String
        Dim CCId As String
        Dim v As String
        Dim totalCashPayment As Decimal
        Dim CashMethodId As Integer
        Dim CashMethodDesc As String
        Dim PaymentsItems As Integer


        If Len(strLine) = 10 Or InStr(strLine, "+", CompareMethod.Text) = 0 Then
            For Each dr In mdsFileStructure.FileDetails.Rows
                PaymentsItems = mdsFileStructure.Payments.Rows.Count

                If InStr(SpecificPayment, dr.Item("Element") & ",", CompareMethod.Text) = 0 Then
                    mdsFileStructure.Payments.AddPaymentsRow(PaymentsItems + 1, i, PmethodID, dr.Item("FarewithTaxes"), "0", "0", dr.Item("Element"), PaymentDesc, "", "")
                End If

                If InStr(PaxAss, dr.Item("Element") & ",", CompareMethod.Text) > 0 Then
                    PaymentsItems = mdsFileStructure.Payments.Rows.Count
                    mdsFileStructure.Payments.AddPaymentsRow(PaymentsItems + 1, i, PmethodID, dr.Item("FarewithTaxes"), "0", "0", dr.Item("Element"), PaymentDesc, "", "")
                    'quito el que acabe de agregar
                    PaxAss = Mid(PaxAss, InStr(PaxAss, dr.Item("Element") & ",", CompareMethod.Text) + 2) & ","
                End If

                i += 1
            Next
        Else
            CashMethodId = PmethodID
            CashMethodDesc = PaymentDesc
            drPaymentMethod = dsPaymentCards.Tables(PMETHODSTABLE).Select("code='CC'")
            PmethodID = drPaymentMethod(0).Item("Id")
            PaymentDesc = drPaymentMethod(0).Item("Name")
            'FP PAX CASH+CCVI4513070000254347/0505/COP566506/N300+CCCA5414610000175997/1107/COP566506/N300/S2-5
            PlusPos = InStr(strLine, "+", CompareMethod.Text)

            If PlusPos = 0 Then
                For Each dr In mdsFileStructure.FileDetails.Rows
                    If PaxAss = "" Then
                        PaymentsItems = mdsFileStructure.Payments.Rows.Count
                        mdsFileStructure.Payments.AddPaymentsRow(PaymentsItems + 1, i, PmethodID, dr.Item("FarewithTaxes"), "0", "0", dr.Item("Element"), PaymentDesc, "", "")
                    ElseIf InStr(PaxAss, dr.Item("Element") & ",", CompareMethod.Text) > 0 Then
                        PaymentsItems = mdsFileStructure.Payments.Rows.Count
                        mdsFileStructure.Payments.AddPaymentsRow(PaymentsItems + 1, i, PmethodID, dr.Item("FarewithTaxes"), "0", "0", dr.Item("Element"), PaymentDesc, "", "")
                        PaxAss = Mid(PaxAss, InStr(PaxAss, dr.Item("Element") & ",", CompareMethod.Text) + 2) & ","
                    End If
                    i += 1
                Next
            Else
                strPayment = Mid(strLine, PlusPos + 1)
                'CCVI4513070000254347/0505/COP566506/N300
                PlusPos = InStr(strPayment, "+", CompareMethod.Text)
                If PlusPos = 0 Then
                    If Mid(strPayment, 1, 2) = "CC" Then
                        ExtractCCValues(strPayment, PaymentValue, CodConf, CCId, CCNumber)
                        'Adiciono Pago Tarjeta 
                        For Each dr In mdsFileStructure.FileDetails.Rows
                            PaymentsItems = mdsFileStructure.Payments.Rows.Count
                            If PaxAss = "" Then
                                mdsFileStructure.Payments.AddPaymentsRow(PaymentsItems + 1, i, PmethodID, PaymentValue, CCId, CodConf, dr.Item("Element"), PaymentDesc, "", "")
                            ElseIf InStr(PaxAss, dr.Item("Element") & ",", CompareMethod.Text) > 0 Then
                                mdsFileStructure.Payments.AddPaymentsRow(PaymentsItems + 1, i, PmethodID, PaymentValue, CCId, CodConf, dr.Item("Element"), PaymentDesc, "", "")
                                PaxAss = Mid(PaxAss, InStr(PaxAss, dr.Item("Element") & ",", CompareMethod.Text) + 2) & ","
                            End If
                            i += 1
                        Next
                        'Adiciono pago Efectivo
                        totalCashPayment = dr.Item("FarewithTaxes") - PaymentValue
                        For Each dr In mdsFileStructure.FileDetails.Rows
                            PaymentsItems = mdsFileStructure.Payments.Rows.Count
                            If PaxAss = "" Then
                                mdsFileStructure.Payments.AddPaymentsRow(PaymentsItems + 1, i, CashMethodId, totalCashPayment, CCId, CodConf, dr.Item("Element"), CashMethodDesc, "", "")
                            ElseIf InStr(PaxAss, dr.Item("Element") & ",", CompareMethod.Text) > 0 Then
                                PaymentsItems = mdsFileStructure.Payments.Rows.Count
                                mdsFileStructure.Payments.AddPaymentsRow(PaymentsItems + 1, i, CashMethodId, totalCashPayment, CCId, CodConf, dr.Item("Element"), CashMethodDesc, "", "")
                                PaxAss = Mid(PaxAss, InStr(PaxAss, dr.Item("Element") & ",", CompareMethod.Text) + 2) & ","
                            End If
                            i += 1
                        Next
                    End If
                Else 'Vienen 2 Tarjetas
                    strPayment1 = Mid(strPayment, 1, PlusPos - 1) 'Saco 1 tarjeta
                    ExtractCCValues(strPayment1, PaymentValue, CodConf, CCId, CCNumber)
                    'Adiciono Pago Tarjeta 1
                    For Each dr In mdsFileStructure.FileDetails.Rows
                        PaymentsItems = mdsFileStructure.Payments.Rows.Count
                        If PaxAss = "" Then
                            mdsFileStructure.Payments.AddPaymentsRow(PaymentsItems + 1, i, PmethodID, PaymentValue, CCId, CodConf, dr.Item("Element"), PaymentDesc, "", "")
                        ElseIf InStr(PaxAss, dr.Item("Element"), CompareMethod.Text) > 0 Then
                            mdsFileStructure.Payments.AddPaymentsRow(PaymentsItems + i, i, PmethodID, PaymentValue, CCId, CodConf, dr.Item("Element"), PaymentDesc, "", "")
                            PaxAss = Mid(PaxAss, InStr(PaxAss, dr.Item("Element") & ",", CompareMethod.Text) + 2) & ","
                        End If
                        i += 1
                    Next
                    totalCashPayment = dr.Item("FarewithTaxes") - PaymentValue

                    strPayment1 = Mid(strPayment, PlusPos + 1)  'Saco tarjeta 2
                    ExtractCCValues(strPayment1, PaymentValue, CodConf, CCId, CCNumber)
                    'Adiciono Pago Tarjeta 2
                    For Each dr In mdsFileStructure.FileDetails.Rows
                        PaymentsItems = mdsFileStructure.Payments.Rows.Count
                        If PaxAss = "" Then
                            mdsFileStructure.Payments.AddPaymentsRow(PaymentsItems + 1, i, PmethodID, PaymentValue, CCId, CodConf, dr.Item("Element"), PaymentDesc, "", "")
                        ElseIf InStr(PaxAss, CStr(dr.Item("Element")) & ",", CompareMethod.Text) > 0 Then
                            PaymentsItems = mdsFileStructure.Payments.Rows.Count
                            mdsFileStructure.Payments.AddPaymentsRow(PaymentsItems + 1, i, PmethodID, PaymentValue, CCId, CodConf, dr.Item("Element"), PaymentDesc, "", "")
                            PaxAss = Mid(PaxAss, InStr(PaxAss, dr.Item("Element") & ",", CompareMethod.Text) + 2) & ","
                        End If
                        i += 1
                    Next
                    totalCashPayment -= PaymentValue
                    'Adiciono pago Efectivo
                    For Each dr In mdsFileStructure.FileDetails.Rows
                        PaymentsItems = mdsFileStructure.Payments.Rows.Count
                        If PaxAss = "" Then
                            mdsFileStructure.Payments.AddPaymentsRow(PaymentsItems + 1, i, CashMethodId, totalCashPayment, CCId, CodConf, dr.Item("Element"), CashMethodDesc, "", "")
                        ElseIf InStr(PaxAss, dr.Item("Element") & ",", CompareMethod.Text) > 0 Then
                            PaymentsItems = mdsFileStructure.Payments.Rows.Count
                            mdsFileStructure.Payments.AddPaymentsRow(PaymentsItems + 1, i, CashMethodId, totalCashPayment, CCId, CodConf, dr.Item("Element"), CashMethodDesc, "", "")
                            PaxAss = Mid(PaxAss, InStr(PaxAss, dr.Item("Element") & ",", CompareMethod.Text) + 2) & ","
                        End If
                        i += 1
                    Next
                End If
            End If
        End If
    End Function

    Private Function ExtractCCValues(ByVal strText As String,
      ByRef PaymentValue As Decimal, ByRef CodigoConf As String, ByRef PaymentCardId As String, ByRef strCardNumber As String) As Object

        Dim slashPos As Integer
        'Dim strCardNumber As String
        Dim strCardNumbertEMP As String
        Dim strCardClass As String
        Dim ExpirationDate As String
        Dim dr() As DataRow
        Dim J As Integer


        'CCVI4513070000254347/0505/COP566506/N300
        slashPos = InStr(strText, "/", CompareMethod.Text)
        strCardNumber = Mid(strText, 5, slashPos - 5)
        For J = 1 To Len(strCardNumber)
            If IsNumeric(Mid(strCardNumber, J, 1)) Then
                strCardNumbertEMP += Mid(strCardNumber, J, 1)
            End If
        Next
        strCardNumber = strCardNumbertEMP


        strCardClass = Mid(strText, 3, 2)

        dr = dsPaymentCards.Tables(CARDSTABLE).Select("code='" & strCardClass & "' AND " _
        & "Number='" & strCardNumber & "'")

        strText = Mid(strText, slashPos + 1)
        slashPos = InStr(strText, "/")
        ExpirationDate = Mid(strText, 1, slashPos - 1)  ' fecha de Expiracion

        strText = Mid(strText, slashPos + 1)
        'COP566506/N300
        slashPos = InStr(strText, "/")
        If slashPos <> 0 Then
            If Not IsNumeric(Mid(strText, 1, 3)) Then
                If IsNumeric(Mid(strText, 4, slashPos - 4)) Then
                    PaymentValue = Mid(strText, 4, slashPos - 4)
                End If
            Else
                PaymentValue = Mid(strText, 1, slashPos - 1)
            End If
            'Tomo Codigo Confirmacion
            strText = Mid(strText, slashPos + 1)
            CodigoConf = strText
        Else
            If Mid(strText, 1, 1) = "N" Or Mid(strText, 1, 1) = "A" Then
                CodigoConf = strText
            Else
                If Len(strText) > 4 Then
                    If IsNumeric(Mid(strText, 4)) Then
                        PaymentValue = Mid(strText, 4)
                    End If
                End If

            End If


        End If

        'Guardo Id de la tarjeta del cliente
        'If dr.GetLength(0) > 0 Then
        'PaymentCardId = dr(0).Item("id")
        'Else
        If InsertCustomerCard(strCardNumber, strCardClass, ExpirationDate) Then
            PaymentCardId = oParams.Item(6).value
        Else
            Throw New Exception("El cliente no tiene asociada la tarjeta con la que se realiza el pago" &
            vbNewLine & "Imposible Almacenar tarjeta de Cliente, intentelo Manualmente")
        End If
        'End If
        '''' fin Guardo tarjeta
    End Function


    Private Function InsertCustomerCard(ByVal NUMBER As String, ByVal CARDCLASS As String, ByVal ExpDate As String) As Boolean
        Dim oDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dt As New Date(Val(2000 + Val(Mid(ExpDate, 3, 2))), Val(Mid(ExpDate, 1, 2)), 1)

        oDb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        oDb.SPName = "SP_INSERT_PAYMENTCARD"
        oParams = New Collection
        AddOParameter("@CUSTOMERID", Me.CustomerID, DbType.Int64)
        AddOParameter("@CUSTOMERNAME", moCustomer.ThirdParty.FirstName, DbType.String)
        AddOParameter("@CARDNUMBER", NUMBER, DbType.String)
        AddOParameter("@CARDCLASSCODE", CARDCLASS, DbType.String)
        AddOParameter("@EXDATE", dt, DbType.DateTime)
        AddOParameter("@paymentcardid", 0, DbType.Int64)
        oParams.Item(6).Direction = ParameterDirection.InputOutput

        If oDb.ExecuteSP(oParams) Then
            Return True
        Else
            Me.ErrorDescription = oDb.ErrorDescription
            Return False
        End If
    End Function

    Public Function ValidateIftktExistsTA(ByVal AmadeusValidationValue As String, ByVal Fileid As Integer, ByRef idTa As Integer) As Boolean
        Dim oDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet
        oDb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        oDb.SPName = "sp_ValidarTktExistentePTA"
        oParams = New Collection

        AddOParameter("@AmadeusValidationValue", AmadeusValidationValue, DbType.String)
        AddOParameter("@Fileid", Fileid, DbType.Int32)
        oDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If oDb.ExecuteSP(oParams) Then
            ds = oDb.Dataset
            If Not IsNothing(ds) Then
                If ds.Tables.Count > 0 Then
                    If ds.Tables(0).Rows.Count > 0 Then
                        If ds.Tables(0).Rows(0).Item("Result") = 1 Then
                            If ds.Tables(1).Rows.Count > 0 Then
                                idTa = ds.Tables(1).Rows(0).Item("ID")
                            End If


                            Return False
                        Else
                            Return True
                        End If
                    Else
                        Return True
                    End If
                Else
                    Return True
                End If
            Else
                Return True
            End If

        Else
            Me.ErrorDescription = oDb.ErrorDescription
            Return False
        End If
    End Function

    Public Function ValidateIfFiledetailisTktNI(ByVal Filedetailid As Integer) As Boolean
        Dim oDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet
        oDb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        oDb.SPName = "Sp_ValidateIfFiledetailisTktNI"
        oParams = New Collection
        AddOParameter("@Filedetailid", Filedetailid, DbType.Int32)
        oDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If oDb.ExecuteSP(oParams) Then
            ds = oDb.Dataset
            If Not IsNothing(ds) Then
                If ds.Tables.Count > 0 Then
                    If ds.Tables(0).Rows.Count > 0 Then
                        If ds.Tables(0).Rows(0).Item("SubProductId") = 3 Or ds.Tables(0).Rows(0).Item("SubProductId") = 12 Then
                            Return True
                        Else
                            Return False
                        End If
                    Else
                        Return False
                    End If
                Else
                    Return False
                End If
            Else
                Return False
            End If

        Else
            Me.ErrorDescription = oDb.ErrorDescription
            Return False
        End If
    End Function

    Public Function ValidateIftktExistsFEE(ByVal AmadeusValidationValue As String, ByVal Fileid As Integer, ByRef idFee As Integer) As Boolean
        Dim oDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet
        oDb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        oDb.SPName = "sp_ValidarTktExistentePFEE"
        oParams = New Collection

        AddOParameter("@AmadeusValidationValue", AmadeusValidationValue, DbType.String)
        AddOParameter("@Fileid", Fileid, DbType.Int32)
        oDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If oDb.ExecuteSP(oParams) Then
            ds = oDb.Dataset
            If Not IsNothing(ds) Then
                If ds.Tables.Count > 0 Then
                    If ds.Tables(0).Rows.Count > 0 Then
                        If ds.Tables(0).Rows(0).Item("Result") = 1 Then
                            If ds.Tables(1).Rows.Count > 0 Then
                                idFee = ds.Tables(1).Rows(0).Item("ID")
                            End If
                            Return False
                        Else
                            Return True
                        End If
                    Else
                        Return True
                    End If
                Else
                    Return True
                End If
            Else
                Return True
            End If

        Else
            Me.ErrorDescription = oDb.ErrorDescription
            Return False
        End If
    End Function

    Public Function LoadFromExp() As Boolean

        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet
        Dim dr As DataRow
        Dim drNew As DataRow
        Dim dt As DataTable

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        odb.SPName = "SP_LoadFileFromExp"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        oParams = New Collection
        AddOParameter("@STRIDS", Me.STRFILEIDS, DbType.String)      'OJO AQUI EL ID ES DE FILEDETAILS, NO DEL FILE

        If odb.ExecuteSP(oParams) Then
            'mdsFileStructure.Tables.Clear()
            dt = odb.Dataset.Tables(0).Copy

            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("File").NewRow
                    drNew(0) = dr(0)
                    drNew(1) = dr(1)
                    drNew(2) = dr(2)
                    drNew(3) = dr(3)
                    drNew(4) = dr(4)
                    drNew(5) = dr(5)
                    drNew(6) = dr(6)
                    drNew(7) = dr(7)
                    drNew(8) = dr(8)
                    drNew(9) = dr(9)
                    drNew(10) = dr(10)
                    drNew(11) = dr(11)
                    drNew(12) = dr(12)
                    drNew(13) = dr(13)
                    drNew(14) = dr(14)
                    mdsFileStructure.Tables("File").Rows.Add(drNew)
                Catch ex As Exception
                End Try
            Next
            mdsFileStructure.Tables("File").AcceptChanges()

            'dt.TableName = "File"
            'mdsFileStructure.Tables.Add(dt)

            dt = odb.Dataset.Tables(1).Copy
            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("FileDetails").NewRow
                    drNew(0) = dr(1)
                    drNew(1) = dr(2)
                    drNew(2) = dr(3)
                    drNew(3) = dr(4)
                    drNew(4) = dr(5)
                    drNew(5) = dr(6)
                    drNew(6) = dr(7)
                    drNew(7) = dr(8)
                    drNew(8) = dr(9)
                    drNew(9) = dr(10)
                    drNew(10) = dr(11)
                    drNew(11) = dr(12)
                    drNew(12) = dr(15)
                    drNew(13) = dr(16)
                    drNew(14) = dr(17)
                    drNew(15) = dr(19)
                    drNew(16) = dr(20)
                    drNew(17) = dr(0)
                    drNew(18) = dr(21)
                    drNew(19) = dr(22)
                    drNew(20) = dr(23)
                    drNew(21) = dr(13)
                    drNew(22) = dr(14)
                    drNew(23) = dr(24)
                    drNew(25) = dr(25)
                    drNew(26) = dr(26)
                    drNew(27) = dr(27)
                    drNew(28) = dr(28)
                    drNew(30) = dr(29)
                    drNew(31) = dr(30)
                    drNew(32) = dr(31)
                    drNew("ReferenceFareDIAN") = dr(31)
                    drNew("TipoIDentPax") = dr(32)
                    drNew("NumIdentPAX") = dr(33)



                    mdsFileStructure.Tables("FileDetails").Rows.Add(drNew)
                Catch ex As Exception

                End Try

            Next
            mdsFileStructure.Tables("FileDetails").AcceptChanges()
            'dt.TableName = "FileDetails"
            'mdsFileStructure.Tables.Add(dt)

            dt = odb.Dataset.Tables(2).Copy
            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("FileTaxes").NewRow
                    drNew(0) = dr(0)
                    drNew(1) = dr(1)
                    drNew(2) = dr(2)
                    drNew(3) = dr(3)
                    drNew(4) = dr(4)
                    drNew(5) = dr(5)
                    drNew(6) = dr(6)
                    mdsFileStructure.Tables("FileTaxes").Rows.Add(drNew)
                Catch ex As Exception

                End Try

            Next
            mdsFileStructure.Tables("FileTaxes").AcceptChanges()
            'dt.TableName = "FileTaxes"
            'mdsFileStructure.Tables.Add(dt)

            dt = odb.Dataset.Tables(3).Copy
            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("Ticket").NewRow
                    drNew(0) = dr(0)
                    drNew(1) = dr(1)
                    drNew(2) = dr(2)
                    drNew(3) = dr(3)
                    drNew(4) = dr(4)
                    drNew(5) = dr(5)
                    drNew(6) = dr(6)
                    drNew(7) = dr(7)
                    drNew(8) = dr(8)
                    drNew(9) = dr(9)
                    drNew(10) = dr(10)
                    drNew(11) = dr(11)
                    drNew(12) = dr(12)
                    drNew(13) = dr(13)
                    mdsFileStructure.Tables("Ticket").Rows.Add(drNew)
                Catch ex As Exception

                End Try

            Next
            mdsFileStructure.Tables("Ticket").AcceptChanges()
            'dt.TableName = "Ticket"
            'mdsFileStructure.Tables.Add(dt)

            dt = odb.Dataset.Tables(4).Copy
            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("Itinerary").NewRow
                    drNew(0) = dr(0)
                    drNew(1) = dr(1)
                    drNew(2) = dr(2)
                    drNew(3) = dr(3)
                    drNew(4) = dr(4)
                    drNew(5) = dr(5)
                    drNew(6) = dr(6)
                    drNew(7) = dr(7)
                    drNew(8) = dr(8)
                    drNew(9) = dr(9)
                    drNew(10) = dr(10)
                    mdsFileStructure.Tables("Itinerary").Rows.Add(drNew)
                Catch ex As Exception

                End Try

            Next
            mdsFileStructure.Tables("Itinerary").AcceptChanges()
            'dt.TableName = "Itinerary"
            'mdsFileStructure.Tables.Add(dt)

            dt = odb.Dataset.Tables(5).Copy
            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("Payments").NewRow
                    drNew(0) = dr(0)
                    drNew(1) = dr(1)
                    drNew(2) = dr(2)
                    drNew(3) = dr(3)
                    drNew(4) = dr(4)
                    drNew(5) = dr(5)
                    drNew(6) = dr(6)
                    drNew(7) = dr(7)
                    drNew(8) = dr(8)
                    drNew(9) = dr(9)
                    mdsFileStructure.Tables("Payments").Rows.Add(drNew)
                Catch ex As Exception

                End Try

            Next
            mdsFileStructure.Tables("Payments").AcceptChanges()
            'dt.TableName = "Payments"
            'mdsFileStructure.Tables.Add(dt)

            dt = odb.Dataset.Tables(6).Copy
            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("ThirdpartyPlans").NewRow
                    drNew(0) = dr(0)
                    drNew(1) = dr(1)
                    drNew(2) = dr(2)
                    drNew(3) = dr(3)
                    drNew(4) = dr(4)
                    drNew(5) = dr(5)
                    drNew(6) = dr(7)
                    drNew(7) = dr(8)
                    drNew(8) = dr(9)
                    drNew(9) = dr(10)
                    drNew(10) = dr(11)
                    drNew(11) = dr(6)
                    drNew(12) = dr(12)
                    drNew(13) = dr(13)
                    mdsFileStructure.Tables("ThirdpartyPlans").Rows.Add(drNew)
                Catch ex As Exception

                End Try

            Next
            mdsFileStructure.Tables("ThirdpartyPlans").AcceptChanges()
            'dt.TableName = "ThirdpartyPlans"
            'mdsFileStructure.Tables.Add(dt)

            dt = odb.Dataset.Tables(7).Copy
            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("SecondTicket").NewRow
                    drNew(0) = dr(0)
                    drNew(1) = dr(2)
                    drNew(2) = dr(3)
                    drNew(3) = dr(4)   ' 
                    drNew(4) = dr(0)   ' FileDetailID
                    mdsFileStructure.Tables("SecondTicket").Rows.Add(drNew)
                Catch ex As Exception

                End Try

            Next
            mdsFileStructure.Tables("SecondTicket").AcceptChanges()
            'dt.TableName = "SecondTicket"
            'mdsFileStructure.Tables.Add(dt)    
        Else
            Return False
        End If
    End Function



    Public Function Load() As Boolean
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet
        Dim dr As DataRow
        Dim drNew As DataRow
        Dim dt As DataTable

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        odb.SPName = "SP_LOAD_FILE"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        oParams = New Collection
        AddOParameter("@FILEID", Me.Id, DbType.Int64)
        AddOParameter("@STRIDS", Me.STRFILEIDS, DbType.String)

        If odb.ExecuteSP(oParams) Then
            'mdsFileStructure.Tables.Clear()
            dt = odb.Dataset.Tables(0).Copy

            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("File").NewRow
                    drNew(0) = dr(0)
                    drNew(1) = dr(1)
                    drNew(2) = dr(2)
                    drNew(3) = dr(3)
                    drNew(4) = dr(4)
                    drNew(5) = dr(5)
                    drNew(6) = dr(6)
                    drNew(7) = dr(7)
                    drNew(8) = dr(8)
                    drNew(9) = dr(9)
                    drNew(10) = dr(10)
                    drNew(11) = dr(11)
                    drNew(12) = dr(12)
                    drNew(13) = dr(13)
                    drNew(14) = dr(14)

                    mdsFileStructure.Tables("File").Rows.Add(drNew)
                Catch ex As Exception

                End Try

            Next
            mdsFileStructure.Tables("File").AcceptChanges()

            'dt.TableName = "File"
            'mdsFileStructure.Tables.Add(dt)

            dt = odb.Dataset.Tables(1).Copy
            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("FileDetails").NewRow
                    drNew(0) = dr(1)
                    drNew(1) = dr(2)
                    drNew(2) = dr(3)
                    drNew(3) = dr(4)
                    drNew(4) = dr(5)
                    drNew(5) = dr(6)
                    drNew(6) = dr(7)
                    drNew(7) = dr(8)
                    drNew(8) = dr(9)
                    drNew(9) = dr(10)
                    drNew(10) = dr(11)
                    drNew(11) = dr(12)
                    drNew(12) = dr(15)
                    drNew(13) = dr(16)
                    drNew(14) = dr(17)
                    drNew(15) = dr(19)
                    drNew(16) = dr(20)
                    drNew(17) = dr(0)
                    drNew(18) = dr(21)
                    drNew(19) = dr(22)
                    drNew(20) = dr(23)
                    drNew(21) = dr(13)
                    drNew(22) = dr(14)
                    drNew(23) = dr(24)
                    drNew(25) = dr(25)
                    drNew(26) = dr(26)
                    drNew(27) = dr(27)
                    drNew(28) = dr(28)  'ojh 12/06/2007
                    drNew(29) = dr(29)
                    drNew(30) = dr(30)
                    drNew(31) = dr(31)
                    drNew(32) = dr(32)
                    drNew(33) = dr(33)
                    drNew(34) = dr(34)
                    drNew(35) = dr(35)
                    drNew(36) = dr(36)
                    drNew(37) = dr(37)

                    mdsFileStructure.Tables("FileDetails").Rows.Add(drNew)
                Catch ex As Exception
                    MsgBox(ex.InnerException)
                End Try

            Next
            mdsFileStructure.Tables("FileDetails").AcceptChanges()
            'dt.TableName = "FileDetails"
            'mdsFileStructure.Tables.Add(dt)

            dt = odb.Dataset.Tables(2).Copy
            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("FileTaxes").NewRow
                    drNew(0) = dr(0)
                    drNew(1) = dr(1)
                    drNew(2) = dr(2)
                    drNew(3) = dr(3)
                    drNew(4) = dr(4)
                    drNew(5) = dr(5)
                    drNew(6) = dr(6)
                    mdsFileStructure.Tables("FileTaxes").Rows.Add(drNew)
                Catch ex As Exception

                End Try

            Next
            mdsFileStructure.Tables("FileTaxes").AcceptChanges()
            'dt.TableName = "FileTaxes"
            'mdsFileStructure.Tables.Add(dt)

            dt = odb.Dataset.Tables(3).Copy
            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("Ticket").NewRow
                    drNew(0) = dr(0)
                    drNew(1) = dr(1)
                    drNew(2) = dr(2)
                    drNew(3) = dr(3)
                    drNew(4) = dr(4)
                    drNew(5) = dr(5)
                    drNew(6) = dr(6)
                    drNew(7) = dr(7)
                    drNew(8) = dr(8)
                    drNew(9) = dr(9)
                    drNew(10) = dr(10)
                    drNew(11) = dr(11)
                    drNew(12) = dr(12)
                    drNew(13) = dr(13)
                    mdsFileStructure.Tables("Ticket").Rows.Add(drNew)
                Catch ex As Exception

                End Try

            Next
            mdsFileStructure.Tables("Ticket").AcceptChanges()
            'dt.TableName = "Ticket"
            'mdsFileStructure.Tables.Add(dt)

            dt = odb.Dataset.Tables(4).Copy
            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("Itinerary").NewRow
                    drNew(0) = dr(0)
                    drNew(1) = dr(1)
                    drNew(2) = dr(2)
                    drNew(3) = dr(3)
                    drNew(4) = dr(4)
                    drNew(5) = dr(5)
                    drNew(6) = dr(6)
                    drNew(7) = dr(7)
                    drNew(8) = dr(8)
                    drNew(9) = dr(9)
                    drNew(10) = dr(10)
                    mdsFileStructure.Tables("Itinerary").Rows.Add(drNew)
                Catch ex As Exception

                End Try

            Next
            mdsFileStructure.Tables("Itinerary").AcceptChanges()
            'dt.TableName = "Itinerary"
            'mdsFileStructure.Tables.Add(dt)

            dt = odb.Dataset.Tables(5).Copy
            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("Payments").NewRow
                    drNew(0) = dr(0)
                    drNew(1) = dr(1)
                    drNew(2) = dr(2)
                    drNew(3) = dr(3)
                    drNew(4) = dr(4)
                    drNew(5) = dr(5)
                    drNew(6) = dr(6)
                    drNew(7) = dr(7)
                    drNew(8) = dr(8)
                    drNew(9) = dr(9)
                    mdsFileStructure.Tables("Payments").Rows.Add(drNew)
                Catch ex As Exception

                End Try

            Next
            mdsFileStructure.Tables("Payments").AcceptChanges()
            'dt.TableName = "Payments"
            'mdsFileStructure.Tables.Add(dt)

            dt = odb.Dataset.Tables(6).Copy
            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("ThirdpartyPlans").NewRow
                    drNew(0) = dr(0)
                    drNew(1) = dr(1)
                    drNew(2) = dr(2)
                    drNew(3) = dr(3)
                    drNew(4) = dr(4)
                    drNew(5) = dr(5)
                    drNew(6) = dr(7)
                    drNew(7) = dr(8)
                    drNew(8) = dr(9)
                    drNew(9) = dr(10)
                    drNew(10) = dr(11)
                    drNew(11) = dr(6)
                    drNew(12) = dr(12)
                    drNew(13) = dr(13)
                    mdsFileStructure.Tables("ThirdpartyPlans").Rows.Add(drNew)
                Catch ex As Exception

                End Try

            Next
            mdsFileStructure.Tables("ThirdpartyPlans").AcceptChanges()
            'dt.TableName = "ThirdpartyPlans"
            'mdsFileStructure.Tables.Add(dt)

            dt = odb.Dataset.Tables(7).Copy
            For Each dr In dt.Rows
                Try
                    drNew = mdsFileStructure.Tables("SecondTicket").NewRow
                    drNew(0) = dr(0)
                    drNew(1) = dr(2)
                    drNew(2) = dr(3)
                    drNew(3) = dr(4)   ' 
                    drNew(4) = dr(0)   ' FileDetailID
                    mdsFileStructure.Tables("SecondTicket").Rows.Add(drNew)
                Catch ex As Exception

                End Try

            Next
            mdsFileStructure.Tables("SecondTicket").AcceptChanges()
            'dt.TableName = "SecondTicket"
            'mdsFileStructure.Tables.Add(dt)    
        Else
            Return False
        End If
    End Function

    Public Function LoadProductId() As Boolean

    End Function

    Private Function AddItinerary(ByVal FileDetailId As Integer) As Boolean
        Dim drAir As DataRow
        Dim datItin As Date
        Dim i As Integer
        Dim dr() As DataRow
        Dim ClassId As Integer
        Dim Element As Integer
        Dim drFileDetail As DataRow
        Dim ClassDesc
        Dim RowNumber As Integer
        Const DUMMYAIRPORT As String = "BOG"
        loadAirClasses()

        For Each drFileDetail In mdsFileStructure.FileDetails
            'Agrego trayectos volados
            For Each drAir In dsPNR.Tables("AirFlownSegments").Rows
                i += 1
                RowNumber = mdsFileStructure.Itinerary.Rows.Count + 1
                dr = dsAirClasses.Tables(0).Select("Name='" & drAir.Item("Class") & "'")
                If dr.GetLength(0) > 0 Then
                    ClassId = dr(0).Item("Id")
                    ClassDesc = dr(0).Item("Name")
                End If

                datItin = CDate(drAir.Item("DepartureDate"))
                'Resiso si el item actual es en conjuncion
                If InStr(strConjunctedTkts, drFileDetail.Item("Element") & ",", CompareMethod.Text) = 0 Then
                    If i <= 4 Then ' Maximo numero de trayectos
                        'Si el trayecto actual pertenece a ese Pax o TKT
                        If InStr(drFileDetail.Item("SegmentAssociations"), drAir.Item("ElementNo"), CompareMethod.Text) Then
                            mdsFileStructure.Itinerary.AddItineraryRow(RowNumber, ClassId,
                                          datItin, datItin,
                                          drAir.Item("FlightNo"), 1, drAir.Item("BoardPoint"), drAir.Item("OffPoint"), False, drFileDetail.Item("Element"), ClassDesc)
                        End If
                    End If
                Else ' Es es en conjuncion
                    If i > 4 Then ' Tomo los trayectos del tkt en conjuncion
                        If InStr(drFileDetail.Item("SegmentAssociations"), drAir.Item("ElementNo"), CompareMethod.Text) Then
                            mdsFileStructure.Itinerary.AddItineraryRow(RowNumber, ClassId,
                                          datItin, datItin, drAir.Item("FlightNo"), 1, drAir.Item("BoardPoint"), drAir.Item("OffPoint"), False, drFileDetail.Item("Element"), ClassDesc)
                        End If
                    End If
                End If
            Next
            'Agrego trayectos por Volar
            For Each drAir In dsPNR.Tables("AirSegment").Rows
                i += 1
                RowNumber = mdsFileStructure.Itinerary.Rows.Count + 1
                dr = dsAirClasses.Tables(0).Select("Name='" & drAir.Item("Class") & "'")
                If dr.GetLength(0) > 0 Then
                    ClassId = dr(0).Item("Id")
                    ClassDesc = dr(0).Item("Name")
                End If

                datItin = CDate(drAir.Item("DepartureDate"))
                'Resiso si el item actual es en conjuncion
                If InStr(strConjunctedTkts, drFileDetail.Item("Element") & ",", CompareMethod.Text) = 0 Then
                    If i <= 4 Then ' Maximo numero de trayectos
                        If InStr(drFileDetail.Item("SegmentAssociations"), drAir.Item("ElementNo"), CompareMethod.Text) Then
                            mdsFileStructure.Itinerary.AddItineraryRow(RowNumber, ClassId,
                                          datItin,
                                          DateAdd(DateInterval.Day, CDbl(drAir.Item("DayChange")), datItin),
                                          drAir.Item("FlightNo"), 1, drAir.Item("BoardPoint"), drAir.Item("OffPoint"), False, drFileDetail.Item("Element"), ClassDesc)
                        End If
                    End If
                Else ' Es es en conjuncion
                    If i > 4 Then ' Tomo los trayectos del tkt en conjuncion
                        If InStr(drFileDetail.Item("SegmentAssociations"), drAir.Item("ElementNo"), CompareMethod.Text) Then
                            mdsFileStructure.Itinerary.AddItineraryRow(RowNumber, ClassId,
                                          datItin,
                                          DateAdd(DateInterval.Day, CDbl(drAir.Item("DayChange")), datItin),
                                          drAir.Item("FlightNo"), 1, drAir.Item("BoardPoint"), drAir.Item("OffPoint"), False, drFileDetail.Item("Element"), ClassDesc)
                        End If
                    End If
                End If
            Next
            'Agrego desconocidos
            i = 0
            For Each drAir In dsPNR.Tables("AirArnkSegments").Rows
                i += 1
                RowNumber = mdsFileStructure.Itinerary.Rows.Count + 1
                'dr = dsAirClasses.Tables(0).Select("Name='" & drAir.Item("Class") & "'")
                If dr.GetLength(0) > 0 Then
                    ClassId = 1 'dr(0).Item("Id")
                    ClassDesc = "A" 'dr(0).Item("Name")
                End If
                datItin = CDate(drAir.Item("DepartureDate"))
                'Resiso si el item actual es en conjuncion
                If InStr(strConjunctedTkts, drFileDetail.Item("Element") & ",", CompareMethod.Text) = 0 Then
                    If i <= 4 Then ' Maximo numero de trayectos
                        If InStr(drFileDetail.Item("SegmentAssociations"), drAir.Item("ElementNo"), CompareMethod.Text) Then
                            mdsFileStructure.Itinerary.AddItineraryRow(RowNumber, ClassId,
                                          datItin, datItin, 0, 1, DUMMYAIRPORT, DUMMYAIRPORT, False, drFileDetail.Item("Element"), ClassDesc)
                        End If
                    End If
                Else ' Es es en conjuncion
                    If i > 4 Then ' Tomo los trayectos del tkt en conjuncion
                        If InStr(drFileDetail.Item("SegmentAssociations"), drAir.Item("ElementNo"), CompareMethod.Text) Then
                            mdsFileStructure.Itinerary.AddItineraryRow(RowNumber, ClassId,
                                          datItin, datItin, "0000", 1, DUMMYAIRPORT, DUMMYAIRPORT, False, drFileDetail.Item("Element"), ClassDesc)
                        End If
                    End If
                End If
            Next
            i = 0
        Next
    End Function
    Private Function loadAirClasses()
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation


        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName

        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        odb.SPName = "sp_List_AirClasses"
        If odb.ExecuteSP Then
            dsAirClasses = odb.Dataset
        Else
            dsAirClasses = Nothing
        End If

    End Function
    Private mdblPNRTotalValue As Double
    Public Property TMR() As Decimal
        Get
            Return mdecTMR
        End Get
        Set(ByVal Value As Decimal)
            mdecTMR = Value
        End Set
    End Property
    Public Property PNRTotalValue() As Double
        Get
            Return mdblPNRTotalValue
        End Get
        Set(ByVal Value As Double)
            mdblPNRTotalValue = Value
        End Set
    End Property
    Private Property dsDownLoadPNR() As DataSet
        Get
            Return dsPNRCopy
        End Get
        Set(ByVal Value As DataSet)
            dsPNRCopy = Value
        End Set
    End Property





    Private Function AddFileDetails(ByVal FileID As Integer) As Boolean
        Dim drName As DataRow
        Dim strSerie As String
        Dim drTicket As DataRow
        Dim drHotel As DataRow
        Dim isConjuncted As Boolean
        Dim strTktNumber As String
        'Dim strFareWithTaxes As String
        Dim element As Integer
        Dim intProductId As Integer
        Dim PaxType As String
        'Dim TMR As Integer
        Dim strAerolinea As String
        Dim i As Integer
        Dim usdfare As Integer
        Dim intSupplierId As Integer
        Dim strOldSupplier As String
        Dim HotelRow As DataRow
        Dim ConjuntedtktNumber As Integer
        Dim isElectronic As Boolean
        Dim intConsTktByPax As Integer
        Dim SecondTktByPax As String
        Dim drRows() As DataRow
        Dim strTourCode As String
        Dim commisioncodeId As Integer
        Dim commisioncode As String
        Const PORFACTURAR As Integer = 2
        Const LOCALTKT As Integer = 3
        Const INTERNATIONAL_TKT As Integer = 4
        Const LOCALHOTEL As Integer = 10
        Const INTERNATIONAL_HOTEL As Integer = 11
        Dim strAditionalPax As String

        For Each drName In dsPNRCopy.Tables("NameElement").Rows
            mdblPNRTotalValue = PNRTotalValue + Val(drName.Item("Total"))
            Me.CoinIATACode = drName.Item("CoinIata")
            'Asigno Moneda
            mdsFileStructure.Tables(0).Rows(0).Item("CoinIATACode") = Me.CoinIATACode
            If Not IsDBNull(drName.Item("Local")) Then
                If drName.Item("Local") Then
                    intProductId = LOCALTKT
                Else
                    intProductId = INTERNATIONAL_TKT
                End If
            Else
                intProductId = INTERNATIONAL_TKT
            End If

            'tARIFA EN DOLARES
            If IsDBNull(drName.Item("usdfare")) Then
                drName.Item("usdfare") = 0
            End If

            If IsDBNull(drName.Item("PassengerType")) Then
                PaxType = "ADT"
            End If
            If IsDBNull(drName.Item("tmr")) Then drName.Item("tmr") = 1
            If Len(drName.Item("tmr")) > 1 Then TMR = CInt(drName.Item("tmr"))

            Me.TMR = TMR
            Select Case mEnTktState
                Case clsAmadeusApi.PNRAmadeusState.NOTKT
                    If Me.TYMode Then

                        'ojh 12/06/2007 inclui llamado a funcion y parametros
                        commisioncode = ""
                        commisioncodeId = 0
                        ExisteRemarkComisiones(drName.Item("ElementNo"), commisioncode, commisioncodeId)
                        'fin ojh

                        mdsFileStructure.FileDetails.AddFileDetailsRow(i, CDec(intProductId), CDec(drName.Item("Total")), CDec(drName.Item("LocalFare")),
                              "0000" & "-" & "000000", FileID, TMR, drName.Item("FirstName"), drName.Item("LastName"),
                             PaxType, 0, 0, 0, PORFACTURAR, mintDestinationId, drName.Item("ElementNo"), intSupplierId, True, "-", "-", "-", 0, Now(), False, "", drName.Item("usdfare"), strTourCode, "", commisioncodeId, commisioncode, 1, "", 0, 0, 0, ReferenceFareDIAN, "", "")
                        element = 1
                        mdsFileStructure.Ticket.AddTicketRow(i, i, intSupplierId, "0000",
                                       "000000", False, False, isElectronic, drName.Item("ElementNo"), "", 0, -1, "", 0) 'cambie element por i
                    End If
                Case Else
                    For Each drTicket In dsPNRCopy.Tables("FareAutoTKTElement").Rows
                        Me.CoinIATACode = drName.Item("CoinIata")
                        'Me.CoinIATACode = drTicket.Item("Currency")
                        If strOldSupplier <> drTicket.Item("NumericAirlineCode") Then

                            intSupplierId = LoadSupplierId(intProductId, Format(CInt(drTicket.Item("NumericAirlineCode")), "0##"))
                            If intSupplierId = 0 Then Throw New Exception("Proveedor no encontrado")

                            strOldSupplier = drTicket.Item("NumericAirlineCode")
                        End If
                        strSerie = Mid(drTicket.Item("TicketNo"), 1, 4)
                        'Extract Ticket Number
                        strTktNumber = Mid(drTicket.Item("TicketNo"), 5)
                        If IsDBNull(drName.Item("USDFare")) Then usdfare = 0
                        If Not IsDBNull(drTicket.Item("ConjunctedTicketNo")) Then
                            isConjuncted = True
                            ' strSerie = Mid(drTicket.Item("ConjunctedTicketNo"), 1, 4)  ''Cambio Daniel
                            'strTktNumber = Mid(drTicket.Item("ConjunctedTicketNo"), 5)  ''Cambio Daniel
                        Else
                            isConjuncted = False
                        End If

                        If Not IsDBNull(drTicket.Item("ElectronicTicketingCarrier")) Then
                            isElectronic = True
                        Else
                            isElectronic = False
                        End If

                        drRows = mdsFileStructure.FileDetails.Select("AmadeusvalidationValue='" & strSerie & "-" & strTktNumber & "'")
                        'Verifico que ese tkt no este ya incluido
                        If drRows.GetLength(0) = 0 Then

                            'Si el TKT es de esa persona
                            If IsDBNull(drTicket.Item("PaxAssociations")) Then

                                i += 1
                                'ojh 12/06/2007 inclui llamado a funcion y parametros
                                commisioncode = ""
                                commisioncodeId = 0
                                ExisteRemarkComisiones(drName.Item("ElementNo"), commisioncode, commisioncodeId)
                                'fin ojh

                                mdsFileStructure.FileDetails.AddFileDetailsRow(i, CDec(intProductId), CDec(drName.Item("Total")), CDec(drName.Item("LocalFare")),
                                             strSerie & "-" & strTktNumber, FileID, TMR, drName.Item("FirstName"), drName.Item("LastName"),
                                            PaxType, 0, 0, 0, PORFACTURAR, mintDestinationId, drName.Item("ElementNo") & SecondTktByPax, intSupplierId, True, "-", "-", "-", 0, Now(), False, drTicket.Item("SegmentAssociations"), drName.Item("usdfare"), strTourCode, mstrSupplierName, commisioncodeId, commisioncode, 1, "", 0, 0, 0, ReferenceFareDIAN, "", "")
                                mdsFileStructure.FileDetails.AddFileDetailsRow(i, CDec(intProductId), CDec(drName.Item("Total")), CDec(drName.Item("LocalFare")),
                                             strSerie & "-" & strTktNumber, FileID, TMR, drName.Item("FirstName"), drName.Item("LastName"),
                                            PaxType, 0, 0, 0, PORFACTURAR, mintDestinationId, drName.Item("ElementNo") & SecondTktByPax, intSupplierId, True, "-", "-", "-", 0, Now(), False, drTicket.Item("SegmentAssociations"), drName.Item("usdfare"), strTourCode, mstrSupplierName, commisioncodeId, commisioncode, 0, "", 0, 0, 0, ReferenceFareDIAN, "", "")
                                element = 1
                                mdsFileStructure.Ticket.AddTicketRow(i, i, intSupplierId, strSerie,
                                               strTktNumber, False, False, isElectronic, drName.Item("ElementNo") & SecondTktByPax, "", 0, -1, "", 0) 'cambie element por i + intConsTktByPax
                                SecondTktByPax = "120"
                                If Not isConjuncted Then Exit For


                                If isConjuncted Then
                                    i += 1
                                    ConjunctedTKTNumber += 1
                                    strFirstTktSerie = strSerie
                                    strFirstTktNumber = strTktNumber
                                    strSerie = Mid(drTicket.Item("TicketNo"), 1, 4)
                                    strTktNumber = Mid(drTicket.Item("TicketNo"), 5, 4)
                                    If Len(Trim(drTicket.Item("ConjunctedTicketNo"))) = 2 Then
                                        strAerolinea = Trim(drTicket.Item("ConjunctedTicketNo"))
                                    Else
                                        strAerolinea = "0" & Trim(drTicket.Item("ConjunctedTicketNo"))
                                    End If

                                    strTktNumber = strTktNumber & strAerolinea
                                    strConjunctedTkts += drName.Item("ElementNo") + ConjunctedTKTNumber & ","

                                    'ojh 12/06/2007 inclui llamado a funcion y parametros
                                    commisioncode = ""
                                    commisioncodeId = 0
                                    ExisteRemarkComisiones(drName.Item("ElementNo"), commisioncode, commisioncodeId)
                                    'fin ojh

                                    mdsFileStructure.FileDetails.AddFileDetailsRow(i, CDec(intProductId), 0, 0,
                                                strSerie & "-" & strTktNumber, FileID, TMR, drName.Item("FirstName"), drName.Item("LastName"),
                                                 PaxType, 0, 0, 0, PORFACTURAR, mintDestinationId, drName.Item("ElementNo") & (110 + ConjunctedTKTNumber) & SecondTktByPax, intSupplierId, True, "-", "-", "-", 0, Now(), False, drTicket.Item("SegmentAssociations"), drName.Item("usdfare"), strTourCode, mstrSupplierName, commisioncodeId, commisioncode, 1, "", 0, 0, 0, ReferenceFareDIAN, "", "")
                                    mdsFileStructure.FileDetails.AddFileDetailsRow(i, CDec(intProductId), 0, 0,
                                                strSerie & "-" & strTktNumber, FileID, TMR, drName.Item("FirstName"), drName.Item("LastName"),
                                                 PaxType, 0, 0, 0, PORFACTURAR, mintDestinationId, drName.Item("ElementNo") & (110 + ConjunctedTKTNumber) & SecondTktByPax, intSupplierId, True, "-", "-", "-", 0, Now(), False, drTicket.Item("SegmentAssociations"), drName.Item("usdfare"), strTourCode, mstrSupplierName, commisioncodeId, commisioncode, 0, "", 0, 0, 0, ReferenceFareDIAN, "", "")
                                    'Agrego tkt en conjuncion y en second Tkt relaciono el tkt con valor
                                    mdsFileStructure.Ticket.AddTicketRow(i, i, intSupplierId, strSerie,
                                                                      strTktNumber, True, False, isElectronic, drName.Item("ElementNo") & (110 + ConjunctedTKTNumber) & SecondTktByPax, strFirstTktSerie & strFirstTktNumber, 0, -1, "", 0)

                                    Exit For
                                End If

                            ElseIf drName.Item("ElementNo") = drTicket.Item("PaxAssociations") Then

                                Dim valor As Object

                                i += 1
                                'ojh 12/06/2007 inclui llamado a funcion y parametros
                                commisioncode = ""
                                commisioncodeId = 0
                                ExisteRemarkComisiones(drName.Item("ElementNo"), commisioncode, commisioncodeId)
                                'fin ojh
                                mdsFileStructure.FileDetails.AddFileDetailsRow(i, CDec(intProductId), CDec(drName.Item("Total")), CDec(drName.Item("LocalFare")),
                                                            strSerie & "-" & strTktNumber, FileID, TMR, drName.Item("FirstName"), drName.Item("LastName"),
                                                            PaxType, 0, 0, 0, PORFACTURAR, mintDestinationId, drName.Item("ElementNo") & SecondTktByPax, intSupplierId, True, "-", "-", "-", 0, Now(), False, drTicket.Item("SegmentAssociations"), drName.Item("usdfare"), strTourCode, mstrSupplierName, commisioncodeId, commisioncode, 1, "", 0, 0, 0, ReferenceFareDIAN, "", "")
                                mdsFileStructure.FileDetails.AddFileDetailsRow(i, CDec(intProductId), CDec(drName.Item("Total")), CDec(drName.Item("LocalFare")),
                                                            strSerie & "-" & strTktNumber, FileID, TMR, drName.Item("FirstName"), drName.Item("LastName"),
                                                            PaxType, 0, 0, 0, PORFACTURAR, mintDestinationId, drName.Item("ElementNo") & SecondTktByPax, intSupplierId, True, "-", "-", "-", 0, Now(), False, drTicket.Item("SegmentAssociations"), drName.Item("usdfare"), strTourCode, mstrSupplierName, commisioncodeId, commisioncode, 0, "", 0, 0, 0, ReferenceFareDIAN, "", "")
                                element = drName.Item("ElementNo")
                                mdsFileStructure.Ticket.AddTicketRow(i, i, intSupplierId, strSerie,
                                               strTktNumber, isConjuncted, False, isElectronic, drName.Item("ElementNo") & SecondTktByPax, "", 0, -1, "", 0) '+ intConsTktByPax
                                SecondTktByPax = "120"

                                If isConjuncted Then
                                    i += 1
                                    ConjunctedTKTNumber += 1
                                    strSerie = strSerie
                                    strTktNumber = strTktNumber
                                    strSerie = Mid(drTicket.Item("TicketNo"), 1, 4)
                                    strTktNumber = Mid(drTicket.Item("TicketNo"), 5, 4)
                                    If Len(Trim(drTicket.Item("ConjunctedTicketNo"))) = 2 Then
                                        strAerolinea = Trim(drTicket.Item("ConjunctedTicketNo"))
                                    Else
                                        strAerolinea = "0" & Trim(drTicket.Item("ConjunctedTicketNo"))
                                    End If
                                    strTktNumber = strTktNumber & strAerolinea

                                    'ojh 12/06/2007 inclui llamado a funcion y parametros
                                    commisioncode = ""
                                    commisioncodeId = 0
                                    ExisteRemarkComisiones(drName.Item("ElementNo"), commisioncode, commisioncodeId)
                                    'fin ojh


                                    mdsFileStructure.FileDetails.AddFileDetailsRow(i, CDec(intProductId), 0, 0,
                                                strSerie & "-" & strTktNumber, FileID, TMR, drName.Item("FirstName"), drName.Item("LastName"),
                                                 PaxType, 0, 0, 0, PORFACTURAR, mintDestinationId, drName.Item("ElementNo") & (110 + ConjunctedTKTNumber) & SecondTktByPax, intSupplierId, True, "-", "-", "-", 0, Now(), False, drTicket.Item("SegmentAssociations"), drName.Item("usdfare"), strTourCode, mstrSupplierName, commisioncodeId, commisioncode, 1, "", 0, 0, 0, ReferenceFareDIAN, "", "")
                                    mdsFileStructure.Ticket.AddTicketRow(i, i, intSupplierId, strSerie,
                                                                      strTktNumber, True, False, isElectronic, drName.Item("ElementNo") & (110 + ConjunctedTKTNumber) & SecondTktByPax, "", 0, -1, "", 0) '+ intConsTktByPax 
                                End If

                            End If
                        End If
                        'Aumento Consecutivo de tkts por persona
                        intConsTktByPax += 1
                    Next
                    '''''''''''''''''''''''''
                    'Agrego tkts Manuales
                    For Each drTicket In dsPNRCopy.Tables("FareManualTktElement").Rows
                        'Me.CoinIATACode = drTicket.Item("Currency")
                        If strOldSupplier <> drTicket.Item("NumericAirlineCode") Then
                            intSupplierId = LoadSupplierId(intProductId, Format(CInt(drTicket.Item("NumericAirlineCode")), "0##"))
                            strOldSupplier = drTicket.Item("NumericAirlineCode")
                        End If
                        strSerie = Mid(drTicket.Item("TicketNo2"), 1, 4)
                        'Extract Ticket Number
                        strTktNumber = Mid(drTicket.Item("TicketNo2"), 5)
                        If IsDBNull(drName.Item("USDFare")) Then usdfare = 0
                        If drTicket.Item("ConjunctedTicketNo") <> 9999 Then
                            isConjuncted = True
                        End If

                        'If Not IsDBNull(drTicket.Item("ElectronicTicketingCarrier")) Then
                        '  isElectronic = True
                        'Else
                        '  isElectronic = False
                        'End If

                        'Si el TKT es de esa persona
                        If IsDBNull(drTicket.Item("PaxAssociations")) Then

                            i += 1

                            'ojh 12/06/2007 inclui llamado a funcion y parametros
                            commisioncode = ""
                            commisioncodeId = 0
                            ExisteRemarkComisiones(drName.Item("ElementNo"), commisioncode, commisioncodeId)
                            'fin ojh

                            mdsFileStructure.FileDetails.AddFileDetailsRow(i, CDec(intProductId), CDec(drName.Item("Total")), CDec(drName.Item("LocalFare")),
                                          strSerie & "-" & strTktNumber, FileID, TMR, drName.Item("FirstName"), drName.Item("LastName"),
                                           PaxType, 0, 0, 0, PORFACTURAR, mintDestinationId, drName.Item("ElementNo") & SecondTktByPax, intSupplierId, True, "-", "-", "-", 0, Now(),
                                              False, drTicket.Item("SegmentAssociations"), drName.Item("usdfare"), strTourCode, mstrSupplierName, commisioncodeId, commisioncode, 0, "", 0, 0, 0, ReferenceFareDIAN, "", "")
                            'element = 1
                            mdsFileStructure.Ticket.AddTicketRow(i, i, intSupplierId, strSerie,
                                                  strTktNumber, isConjuncted, False, isElectronic, drName.Item("ElementNo") & SecondTktByPax, "", 0, -1, "", 0) ' + intConsTktByPax
                            SecondTktByPax = "120"

                            If isConjuncted Then
                                i += 1
                                ConjunctedTKTNumber += 1
                                strSerie = Mid(drTicket.Item("TicketNo2"), 1, 4)
                                'strTktNumber = Mid(drTicket.Item("TicketNo"), 5, Len(drTicket.Item("TicketNo")) - 8) & Trim(drTicket.Item("ConjuntedTicketNo"))
                                strTktNumber = Mid(drTicket.Item("TicketNo2"), 5, 4)

                                If Len(Trim(drTicket.Item("ConjunctedTicketNo"))) = 2 Then
                                    strAerolinea = Trim(drTicket.Item("ConjunctedTicketNo"))
                                Else
                                    strAerolinea = "0" & Trim(drTicket.Item("ConjunctedTicketNo"))
                                End If

                                'ojh 12/06/2007 inclui llamado a funcion y parametros
                                commisioncode = ""
                                commisioncodeId = 0
                                ExisteRemarkComisiones(drName.Item("ElementNo"), commisioncode, commisioncodeId)
                                'fin ojh
                                mdsFileStructure.FileDetails.AddFileDetailsRow(i, CDec(intProductId), 0, 0,
                                                            strSerie & "-" & strTktNumber, FileID, TMR, drName.Item("FirstName"), drName.Item("LastName"),
                                                             PaxType, 0, 0, 0, PORFACTURAR, mintDestinationId, drName.Item("ElementNo") & (110 + ConjunctedTKTNumber) & SecondTktByPax, intSupplierId, True, "-", "-", "-", 0, Now(),
                                                            False, drTicket.Item("SegmentAssociations"), drName.Item("usdfare"), strTourCode, mstrSupplierName, commisioncodeId, commisioncode, 0, "", 0, 0, 0, ReferenceFareDIAN, "", "")
                                mdsFileStructure.Ticket.AddTicketRow(i, i, intSupplierId, strSerie,
                                                                  strTktNumber, True, False, isElectronic, drName.Item("ElementNo") & (110 + ConjunctedTKTNumber) & SecondTktByPax, "", 0, -1, "", 0) ' + intConsTktByPax

                                ' mdsFileStructure.Ticket.AddTicketRow(i, i, intSupplierId, strSerie, _
                                '                                  strTktNumber, True, False, False, i, "", 0) ' cambie element por i
                            End If
                        ElseIf drName.Item("ElementNo") = drTicket.Item("PaxAssociations") Then
                            'element = drName.Item("ElementNo")


                            i = +1
                            'ojh 12/06/2007 inclui llamado a funcion y parametros
                            commisioncode = ""
                            commisioncodeId = 0
                            ExisteRemarkComisiones(drName.Item("ElementNo"), commisioncode, commisioncodeId)
                            'fin ojh

                            mdsFileStructure.FileDetails.AddFileDetailsRow(i, CDec(intProductId), CDec(drName.Item("Total")), CDec(drName.Item("LocalFare")),
                                                        strSerie & "-" & strTktNumber, FileID, TMR, drName.Item("FirstName"), drName.Item("LastName"),
                                                        PaxType, 0, 0, 0, PORFACTURAR, mintDestinationId, drName.Item("ElementNo") & SecondTktByPax, intSupplierId, True, "-", "-", "-", 0, Now(),
                                                      False, drTicket.Item("SegmentAssociations"), drName.Item("usdfare"), strTourCode, mstrSupplierName, commisioncodeId, commisioncode, 0, "", 0, 0, 0, ReferenceFareDIAN, "", "") ' drName.Item("ElementNo")  '+ intConsTktByPax

                            mdsFileStructure.Ticket.AddTicketRow(i, i, intSupplierId, strSerie,
                                                              strTktNumber, False, False, isElectronic, drName.Item("ElementNo") & SecondTktByPax, "", 0, -1, "", 0) ' element por i  '+ intConsTktByPax
                            SecondTktByPax = "120"

                            If isConjuncted Then
                                i += 1
                                strSerie = Mid(drTicket.Item("TicketNo2"), 1, 4)
                                'strTktNumber = Mid(drTicket.Item("TicketNo"), 5, Len(drTicket.Item("TicketNo")) - 8) & Trim(drTicket.Item("ConjuntedTicketNo"))
                                strTktNumber = Mid(drTicket.Item("TicketNo2"), 5, 4)

                                If Len(Trim(drTicket.Item("ConjunctedTicketNo"))) = 2 Then
                                    strAerolinea = Trim(drTicket.Item("ConjunctedTicketNo"))
                                Else
                                    strAerolinea = "0" & Trim(drTicket.Item("ConjunctedTicketNo"))
                                End If

                                strTktNumber = strTktNumber & strAerolinea

                                'ojh 12/06/2007 inclui llamado a funcion y parametros
                                commisioncode = ""
                                commisioncodeId = 0
                                ExisteRemarkComisiones(drName.Item("ElementNo"), commisioncode, commisioncodeId)
                                'fin ojh

                                mdsFileStructure.FileDetails.AddFileDetailsRow(i, CDec(intProductId), 0, 0,
                                                                          strSerie & "-" & strTktNumber, FileID, TMR, drName.Item("FirstName"), drName.Item("LastName"),
                                                                          PaxType, 0, 0, 0, PORFACTURAR, mintDestinationId, drName.Item("ElementNo") & (110 + ConjunctedTKTNumber) & SecondTktByPax, intSupplierId, True, "-", "-", "-", 0, Now(),
                                                                          False, drTicket.Item("SegmentAssociations"), drName.Item("usdfare"), strTourCode, mstrSupplierName, commisioncodeId, commisioncode, 0, "", 0, 0, 0, ReferenceFareDIAN, "", "")

                                mdsFileStructure.Ticket.AddTicketRow(i, i, intSupplierId, strSerie,
                                                                     strTktNumber, True, False, isElectronic, drName.Item("ElementNo") & (110 + ConjunctedTKTNumber) & SecondTktByPax, "", 0, -1, "", 0) '+ intConsTktByPax


                            End If

                        End If
                        intConsTktByPax += 1
                    Next
            End Select

            'hotel Segments
            'If dsPNRCopy.Tables("HotelSegment").Rows.Count > 0 Then
            '  dsHotelSegment = CreateHotelDataset()
            'End If
            'For Each drHotel In dsPNRCopy.Tables("HotelSegment").Rows
            '  If drHotel.Item("CURRENCY") = "USD" Then
            '    intProductId = INTERNATIONAL_HOTEL
            '  Else
            '    intProductId = LOCALHOTEL
            '  End If
            '  i += 1
            '  mdsFileStructure.FileDetails.AddFileDetailsRow(i, intProductId, CDec(drHotel.Item("Rate")), drHotel.Item("Rate") * TMR, _
            '                                            drHotel.Item("ConfirmationNo"), FileID, TMR, drName.Item("FirstName"), drName.Item("LastName"), _
            '                                             PaxType, 0, 0, 3, 1, mintDestinationId, 10 + Val(drName.Item("ElementNo")), intSupplierId, False, "-", "-", "-", 0, Now(), False)

            '  HotelRow = dsHotelSegment.Tables("HotelSegment").NewRow
            '  HotelRow.Item(0) = i
            '  HotelRow.Item(1) = drHotel.Item("PropetyCode")
            '  HotelRow.Item(2) = drHotel.Item("NbrOfRooms")
            '  HotelRow.Item(3) = drHotel.Item("CheckInDate")
            '  HotelRow.Item(4) = drHotel.Item("CheckOutDate")
            '  HotelRow.Item(5) = drHotel.Item("Occupancy")
            '  'HotelRow(6) = drHotel.Item("RoomType")
            '  HotelRow.Item(7) = drHotel.Item("RoomRateCode")
            '  HotelRow.Item(8) = drHotel.Item("ConfirmationNo")
            '  HotelRow.Item(9) = drHotel.Item("ExtraPersonNbr")
            '  HotelRow.Item(10) = drHotel.Item("ExtraPersonAmount")
            '  If drHotel.Item("Guarantee") <> "" Then
            '    HotelRow.Item(11) = True
            '  Else
            '    HotelRow.Item(11) = False
            '  End If
            '  HotelRow.Item(12) = drHotel.Item("Guarantee") 'Guarantee Description
            '  HotelRow.Item(13) = ""
            '  HotelRow.Item(14) = i
            '  HotelRow.Item(15) = 10 + Val(drName.Item("ElementNo")) 'Element
            '  dsHotelSegment.Tables("HotelSegment").Rows.Add(HotelRow)
            'Next
            i += 1
            intConsTktByPax = 0
            SecondTktByPax = ""
        Next
    End Function

    Private Function addFiledetailsNuevo(ByVal FileID As Integer) As Boolean
        Dim drTicket As DataRow
        Dim strOldSupplier As String
        Dim intSupplierId As Integer
        Dim strPax As String
        Dim strSegments As String
        Dim intproductid As Integer
        Dim drFare As DataRow
        Const LOCALTKT As Integer = 3
        Const INTERNATIONAL_TKT As Integer = 4
        Dim intPosTemp As Integer
        Dim intPosTemp1 As Integer
        Dim Fare As String
        Dim Total As String
        Dim FareSegments As String
        Dim FarePax As String
        Dim strserie As String
        Dim strTktNumber As String
        Dim strFirstName As String
        Dim strLastName As String
        Dim strPaxType As String
        Dim USDFare As Decimal
        Dim isElectronic As Boolean
        Dim TRM As Decimal
        Dim strTktSegments As String
        Dim strAerolinea As String
        Dim bExch As Boolean
        Dim strExchangeNo As String = ""
        Dim exchValue As Decimal = 0
        Dim PORFACTURAR As Integer = 2
        Dim strTourCode As String
        Dim Cupones As Integer = 0
        Dim decValueTax As Decimal
        Dim intIndex As Integer
        Dim intTicketNumberInitial As Integer
        Dim intTicketNumberFinal As Integer
        Dim strNumber1 As String
        Dim intConjuncted As Integer = 0
        Dim strAditionalPax As String
        Dim commisioncode As String
        Dim commisioncodeid As Integer

        intCountSegments = dsPNRCopy.Tables("SegmentosAereos").Rows.Count - 1

        'Por cada Linea FA agrego un File Details
        For Each drTicket In dsPNRCopy.Tables("FareautotktElement").Rows

            If Not IsDBNull(drTicket.Item("ElectronicTicketingCarrier")) Then
                isElectronic = True
            Else
                isElectronic = False
            End If

            'Busco en tabla de tarifas 
            'el valor del tkt
            Call FindTKTFare(drTicket, Fare, Total, USDFare, FareSegments, FarePax, TRM)
            If USDFare = 0 Then
                intproductid = LOCALTKT
            Else
                intproductid = INTERNATIONAL_TKT
            End If

            If TRM = 0 Then
                TRM = Me.TMR
            End If

            If strOldSupplier <> drTicket.Item("NumericAirlineCode") Then
                intSupplierId = LoadSupplierId(intproductid, Format(CInt(drTicket.Item("NumericAirlineCode")), "0##"))

                If intSupplierId = 0 Then Throw New Exception("Proveedor no encontrado")
                strOldSupplier = drTicket.Item("NumericAirlineCode")
            End If

            Call FindTKTOwnerName(drTicket.Item("PaxAssociations"), strFirstName, strLastName, strPaxType, drTicket.Item("InfantTicket"))

            'Tomo serie  y numero
            strserie = Mid(drTicket.Item("TicketNo"), 1, 4)
            'Extract Ticket Number
            strTktNumber = Mid(drTicket.Item("TicketNo"), 5)

            'Extraer TourCode 
            strTourCode = ExtractTourCode(strTktSegments, FarePax)

            'Reviso si ese tkt tiene revisados
            Call AddExchangedTicket(strTktSegments, FarePax, bExch, strExchangeNo, exchValue, Cupones)
            'Agrego el item al file Details

            If bExch = True Then
                decValueTax = 0

                If dsPNRCopy.Tables("TAXES").Rows.Count > 0 Then ' SI ENCONTRE IMPUESTOS
                    For intIndex = 0 To dsPNRCopy.Tables("TAXES").Rows.Count - 1
                        If InStr(dsPNRCopy.Tables("TAXES").Rows(intIndex).Item("passengerAssociations"), FarePax, CompareMethod.Text) > 0 Or
                           InStr(dsPNRCopy.Tables("TAXES").Rows(intIndex).Item("SEGMENTASSOCIATIONS"), strTktSegments, CompareMethod.Text) > 0 Then
                            decValueTax = decValueTax + dsPNRCopy.Tables("TAXES").Rows(intIndex).Item("Value")
                        End If
                    Next
                End If
            End If

            If bExch And Total = 0 Then Fare = 0
            If bExch And Total = 0 Then USDFare = 0


            If bExch And CDec(Total) <> CDec(Fare) + decValueTax Then
                Fare = Total - decValueTax
                USDFare = Fare / TRM
            End If

            'ojh 12/06/2007 inclui llamado a funcion y parametros
            commisioncode = ""
            commisioncodeid = 0
            ExisteRemarkComisiones(drTicket.Item("ElementNo"), commisioncode, commisioncodeid)
            'fin ojh

            mdsFileStructure.FileDetails.AddFileDetailsRow(drTicket.Item("ElementNo"), intproductid,
              Total, Fare, strserie & "-" & strTktNumber, FileID, TRM, strFirstName, strLastName, strPaxType, 0, 0, 0, PORFACTURAR, mintDestinationId, drTicket.Item("ElementNo"),
              intSupplierId, True, "-", "-", "-", Fare, Now, False, "", USDFare, strTourCode, mstrSupplierName, commisioncodeid, commisioncode, 0, "", 0, 0, 0, ReferenceFareDIAN, "", "")
            'Agrego Tickets
            mdsFileStructure.Ticket.AddTicketRow(drTicket.Item("ElementNo"), drTicket.Item("ElementNo"), intSupplierId, strserie, strTktNumber, False, bExch, isElectronic, drTicket.Item("ElementNo"), strExchangeNo, exchValue, -1, "", Cupones)

            If bExch = True Then
                Call AddExchange(drTicket.Item("ElementNo"), strExchangeNo, exchValue, Cupones)
            End If

            If Total <> 0 Then
                'Agrego los impuestos de ese detalle
                Call AddTaxesByDetail(drTicket.Item("ElementNo"), FareSegments, FarePax, Fare, strPaxType)
            End If

            If Not IsDBNull(drTicket.Item("SegmentAssociations")) Then strTktSegments = drTicket.Item("SegmentAssociations")
            'Agrego Trayectos
            Call AddItineraryByDetail(drTicket.Item("ElementNo"), strTktSegments, FarePax, False, intConjuncted)
            Call AddPaymentsNuevo(drTicket.Item("ElementNo"), Total, FareSegments, FarePax)

            '''TKT'S EN CONJUNCION
            Dim isConjuncted As Integer
            If Not IsDBNull(drTicket.Item("ConjunctedTicketNo")) Then
                isConjuncted = True
            Else
                isConjuncted = False
            End If

            If isConjuncted Then
                strFirstTktSerie = strserie
                strFirstTktNumber = strTktNumber
                strserie = Mid(drTicket.Item("TicketNo"), 1, 4)
                strTktNumber = Mid(drTicket.Item("TicketNo"), 5, 4)
                strAerolinea = Trim(drTicket.Item("ConjunctedTicketNo"))

                strNumber1 = strTktNumber
                If Mid(strFirstTktNumber, 5, 2) = "99" Then
                    intTicketNumberInitial = 0
                Else
                    intTicketNumberInitial = CInt(Mid(strFirstTktNumber, 5, 2)) + 1
                End If

                intTicketNumberFinal = CInt(strAerolinea)

                For intIndex = intTicketNumberInitial To intTicketNumberFinal
                    intConjuncted += 1
                    strTktNumber = strNumber1
                    If intIndex = 0 Then
                        strTktNumber = CStr(CInt(strTktNumber) + 1)
                    End If

                    If Len(CStr(intIndex)) = 2 Then
                        strTktNumber = strTktNumber & intIndex.ToString
                    Else
                        strTktNumber = strTktNumber & "0" & intIndex.ToString
                    End If

                    'ojh 12/06/2007 inclui llamado a funcion y parametros
                    commisioncode = ""
                    commisioncodeid = 0
                    ExisteRemarkComisiones(drTicket.Item("ElementNo"), commisioncode, commisioncodeid)
                    'fin ojh
                    mdsFileStructure.FileDetails.AddFileDetailsRow(drTicket.Item("ElementNo") + 100 + intIndex, intproductid,
                        0, 0, strserie & "-" & strTktNumber, FileID, TMR, strFirstName, strLastName,
                         strPaxType, 0, 0, 0, PORFACTURAR, mintDestinationId, drTicket.Item("ElementNo") + 100 + intIndex, intSupplierId, True, "-", "-", "-", 0, Now(), False, "", 0, strTourCode, mstrSupplierName, commisioncodeid, commisioncode, 0, "", 0, 0, 0, ReferenceFareDIAN, "", "")
                    'Agrego tkt en conjuncion y en second Tkt relaciono el tkt con valor
                    mdsFileStructure.Ticket.AddTicketRow(drTicket.Item("ElementNo") + 100 + intIndex, drTicket.Item("ElementNo") + 100 + intIndex, intSupplierId, strserie,
                                                      strTktNumber, True, False, isElectronic, drTicket.Item("ElementNo") + 100 + intIndex, strFirstTktSerie & strFirstTktNumber, 0, -1, "", 0)

                    mdsFileStructure.SecondTicket.AddSecondTicketRow(drTicket.Item("ElementNo") + 100 + intIndex, strFirstTktSerie & strFirstTktNumber, 0, 0, drTicket.Item("ElementNo") + 100 + intIndex)


                    Call AddItineraryByDetail(drTicket.Item("ElementNo") + 100 + intIndex, strTktSegments, FarePax, True, intConjuncted)
                Next
            End If
            '''FIN TKT'S EN CONJUNCION
        Next

        For Each drTicket In dsPNRCopy.Tables("FareManualTktElement").Rows
            'Busco en tabla de tarifas 
            'el valor del tkt
            Call FindTKTFare(drTicket, Fare, Total, USDFare, FareSegments, FarePax, TRM)
            If USDFare = 0 Then
                intproductid = LOCALTKT
            Else
                intproductid = INTERNATIONAL_TKT
            End If

            If TRM = 0 Then
                TRM = Me.TMR
            End If

            If strOldSupplier <> drTicket.Item("NumericAirlineCode") Then
                intSupplierId = LoadSupplierId(intproductid, Format(CInt(drTicket.Item("NumericAirlineCode")), "0##"))

                If intSupplierId = 0 Then Throw New Exception("Proveedor no encontrado")
                strOldSupplier = drTicket.Item("NumericAirlineCode")
            End If

            Call FindTKTOwnerName(drTicket.Item("PaxAssociations"), strFirstName, strLastName, strPaxType, False)

            'Tomo serie  y numero
            strserie = Mid(drTicket.Item("TicketNo2"), 1, 4)
            'Extract Ticket Number
            strTktNumber = Mid(drTicket.Item("TicketNo2"), 5)

            'Reviso si ese tkt tiene revisados
            Call AddExchangedTicket(strTktSegments, FarePax, bExch, strExchangeNo, exchValue, Cupones)

            'ojh 12/06/2007 inclui llamado a funcion y parametros
            commisioncode = ""
            commisioncodeid = 0
            ExisteRemarkComisiones(drTicket.Item("ElementNo"), commisioncode, commisioncodeid)
            'fin ojh


            'Agrego el item al file Details
            mdsFileStructure.FileDetails.AddFileDetailsRow(drTicket.Item("ElementNo"), intproductid,
              Total, Fare, strserie & "-" & strTktNumber, FileID, TRM, strFirstName, strLastName, strPaxType, 0, 0, 0, PORFACTURAR, mintDestinationId, drTicket.Item("ElementNo"),
              intSupplierId, True, "-", "-", "-", Fare, Now, False, "", USDFare, strTourCode, mstrSupplierName, commisioncodeid, commisioncode, 0, "", 0, 0, 0, ReferenceFareDIAN, "", "")
            'Agrego Tickets
            mdsFileStructure.Ticket.AddTicketRow(drTicket.Item("ElementNo"), drTicket.Item("ElementNo"), intSupplierId, strserie, strTktNumber, False, bExch, isElectronic, drTicket.Item("ElementNo"), strExchangeNo, exchValue, -1, "", Cupones)
            'Agrego los impuestos de ese detalle
            Call AddTaxesByDetail(drTicket.Item("ElementNo"), FareSegments, FarePax, Fare, strPaxType)

            If Not IsDBNull(drTicket.Item("SegmentAssociations")) Then strTktSegments = drTicket.Item("SegmentAssociations")
            'Agrego Trayectos
            Call AddItineraryByDetail(drTicket.Item("ElementNo"), strTktSegments, FarePax, False, intConjuncted)
            Call AddPaymentsNuevo(drTicket.Item("ElementNo"), Total, FareSegments, FarePax)
        Next
    End Function

    Private Sub AddExchange(ByVal intElementNo As Integer,
                            ByVal strExchangeNo As String,
                            ByVal exchValue As Decimal,
                            ByVal intCupones As Integer)

        Dim objRow As DataRow

        objRow = mdsFileStructure.Tables("SecondTicket").NewRow
        objRow("FileDetailID") = intElementNo
        objRow("TicketNumber") = strExchangeNo
        objRow("TicketValue") = exchValue
        objRow("CouponNumber") = intCupones
        objRow("Element") = intElementNo

        mdsFileStructure.Tables("SecondTicket").Rows.Add(objRow)
    End Sub

    Private Function ExtractTourCode(ByVal strSegments As String, ByVal strPaxs As String) As String
        Dim dr As DataRow
        Dim strText As String
        Dim intAstPos As String
        Dim strTCSegment As String
        Dim strTCPax As String
        Dim intSegPos As Integer

        If dsPNRCopy.Tables("FareTourCodeElements").Rows.Count = 1 Then
            dr = dsPNRCopy.Tables("FareTourCodeElements").Rows(0)
            If dr.Item("SegmentAssociations") = "" And dr.Item("PaxAssociations") = "" Then
                intAstPos = InStr(dr.Item("text"), "*", CompareMethod.Text)
                If intAstPos <> 0 Then
                    strText = Trim(Mid(dr.Item("text"), intAstPos + 1))
                    Return strText
                End If
            Else ' esta asociado a un pax o a un segmento
                strTCSegment = Trim(dr.Item("SegmentAssociations"))
                strTCPax = Trim(dr.Item("PaxAssociations"))
                If Len(strSegments) = 0 Then ' El tourCode no esta asociado a nivel segmento
                    intSegPos = -1
                Else
                    intSegPos = InStr(strSegments, strTCSegment, CompareMethod.Text)
                End If
                If intSegPos <> 0 And InStr(strPaxs, strTCPax, CompareMethod.Text) <> 0 Then
                    intAstPos = InStr(dr.Item("text"), "*", CompareMethod.Text)
                    If intAstPos <> 0 Then
                        strText = Trim(Mid(dr.Item("text"), intAstPos + 1))
                        Return strText
                    End If
                End If
            End If
        End If
        Return ""
    End Function

    Private Sub AddExchangedTicket(ByVal Segments As String, ByVal Paxs As String, ByRef bExchange As Boolean, ByRef ExchangedNo As String, ByVal Value As String, ByVal Cupones As String)
        Dim dr As DataRow
        Dim strSegment As String
        Dim strPax As String
        Dim intSegPos As String
        For Each dr In dsPNR.Tables("FareOriginalIssueElement").Rows
            If Not IsDBNull(dr.Item("SegmentAssociations")) Then strSegment = Trim(dr.Item("SegmentAssociations"))
            If Not IsDBNull(dr.Item("PaxAssociations")) Then strPax = Trim(dr.Item("PaxAssociations"))
            If Len(Segments) = 0 Then ' la tarifa no esta asociada a nivel segmento
                intSegPos = -1
            Else
                intSegPos = InStr(Segments, strSegment, CompareMethod.Text)
            End If
            'Si el exchage corresponde al segmento y pax del tkt actual
            If intSegPos <> 0 And
              InStr(Paxs, strPax, CompareMethod.Text) <> 0 Then
                bExchange = True
                ExchangedNo = dr.Item("IssuedInExcNumericAirlineCode") & dr.Item("IssuedInExcTicketNo")
                If Not IsDBNull(dr.Item("Amount")) Then
                    If IsNumeric(dr.Item("Amount")) Then
                        Value = dr.Item("Amount")
                    Else
                        Value = 0
                    End If
                Else
                    Value = 0
                End If
                If Not IsDBNull(dr.Item("IssuedInExcCoupon")) Then
                    If IsNumeric(dr.Item("IssuedInExcCoupon")) Then
                        Cupones = dr.Item("IssuedInExcCoupon")
                    End If
                Else
                    Cupones = 0
                End If
                Exit Sub
            End If
        Next
    End Sub

    Private Sub AddPaymentsNuevo(ByVal FileDetailId As Integer, ByVal Total As String, ByVal Segments As String, ByVal Paxs As String)
        Dim drPayment As DataRow
        Dim strText As String
        Dim intPos As Integer
        Dim PaymentDesc As String
        Dim intPaymentId As Integer
        Dim BaseId As Int16
        Dim dr() As DataRow
        Dim i As Integer
        Dim intPlusPos As Integer
        Dim strTextLine As String
        Dim intPaymenttextLenght As Integer
        Dim strcheckPDesc As String
        Dim strcheckPId As Integer
        Dim TempFpLine As String

        BaseId = FileDetailId * 10

        If dsPaymentCards Is Nothing Then 'Primera vez
            dsPaymentCards = LoadPaymentCharacteristics()
        End If
        'Filtro la forma de Pago
        dr = dsPaymentCards.Tables(PMETHODSTABLE).Select("code='CA'")
        PaymentDesc = dr(0).Item("Name")
        intPaymentId = dr(0).Item("Id")

        dr = dsPaymentCards.Tables(PMETHODSTABLE).Select("code='CH'")
        strcheckPDesc = dr(0).Item("Name")
        strcheckPId = dr(0).Item("Id")

        'Si hay una sola linea FP
        If dsPNR.Tables("FareFormofPaymentElement").Rows.Count = 1 Then
            i += 1
            drPayment = dsPNR.Tables("FareFormofPaymentElement").Rows(0)
            strText = Trim(drPayment.Item("Text"))

            'Validamos si es una linea fp /O
            If InStr(strText, "FP O/", CompareMethod.Text) Then
                TempFpLine = strText.Substring(InStr(strText, "+/", CompareMethod.Text) + 1)
            End If
            If TempFpLine <> "" Then
                strText = TempFpLine
            End If

            intPos = InStr(strText, "+", CompareMethod.Text)

            'Si la unica forma de pago es cash
            If InStr(strText, "CASH", CompareMethod.Text) <> 0 And intPos = 0 Then
                mdsFileStructure.Payments.AddPaymentsRow(BaseId + i, FileDetailId, intPaymentId, Total, "0", "0", FileDetailId, PaymentDesc, "", "")
                'sI LA UNICA FORMA DE PAGO ES CHEQUE
            ElseIf InStr(strText, "CHECK", CompareMethod.Text) <> 0 And intPos = 0 Then
                mdsFileStructure.Payments.AddPaymentsRow(BaseId + i, FileDetailId, strcheckPId, Total, "0", "0", FileDetailId, strcheckPDesc, "", "")
            ElseIf InStr(strText, "CC", CompareMethod.Text) <> 0 And intPos = 0 Then
                strTextLine = Mid(strText, InStr(strText, "CC", CompareMethod.Text))
                drPayment = CreatePaymentRow(BaseId + i, FileDetailId, strTextLine, Paxs, Segments, Total, dsPaymentCards, True)
                mdsFileStructure.Payments.AddPaymentsRow(drPayment)
            End If

            If intPos <> 0 Then ' En la linea FP hay mas  de 1 forma de pago
                'se agregaran estos pagos a todos los tkts presentes
                drPayment = dsPNR.Tables("FareFormofPaymentElement").Rows(0)
                strText = Trim(drPayment.Item("Text"))
                'Busco ultimo '+' para tomar el ultimo pago
                'para saber el valor y al final si hay un cash sin valor 
                'pueda restar
                'valido la cadena para quitar cararcteres de nueva linea 
                Dim strTemp As String
                Dim j As Integer
                For j = 1 To Len(strText)
                    If Asc((Mid(strText, j, 1))) <> 13 And Asc((Mid(strText, j, 1))) <> 32 Then
                        strTemp += Mid(strText, j, 1)
                    End If
                Next

                strText = strTemp

                intPaymenttextLenght = Len(strText)
                intPlusPos = InStrRev(strText, "+", intPaymenttextLenght, CompareMethod.Text)

                'Tomo ultimo pago
                strTextLine = Mid(strText, intPlusPos + 1, intPaymenttextLenght - intPlusPos)

                Do ' Por cada forma de pago en la linea
                    i += 1
                    intPlusPos = InStrRev(strText, "+", intPaymenttextLenght, CompareMethod.Text)
                    If intPlusPos = 0 Then ' Es el pago en efectivo o es el pago del revisado
                        If Total <> 0 Then
                            If Mid(strText, 4, 2) <> "CC" Then
                                mdsFileStructure.Payments.AddPaymentsRow(BaseId + i, FileDetailId, intPaymentId, Total, "0", "0", FileDetailId, PaymentDesc, "", "")
                            Else
                                drPayment = CreatePaymentRow(BaseId + i, FileDetailId, Mid(strText, 4), Paxs, Segments, Total, dsPaymentCards, False)
                                mdsFileStructure.Payments.AddPaymentsRow(drPayment)
                            End If
                        End If
                    Else
                        drPayment = CreatePaymentRow(BaseId + i, FileDetailId, strTextLine, Paxs, Segments, Total, dsPaymentCards, False)
                        mdsFileStructure.Payments.AddPaymentsRow(drPayment)
                        If Mid(strText, intPlusPos + 1, 1) <> "/" Then
                            strText = Mid(strText, 1, intPlusPos - 1)
                            intPaymenttextLenght = Len(strText)
                        Else
                            strText = ""
                            intPaymenttextLenght = Len(strText)
                            intPlusPos = 0
                        End If
                    End If
                Loop While intPlusPos <> 0
            End If

        Else
            Dim strPaymentSegment As String
            Dim strPaymentPax As String
            Dim intSegPos As Int16
            For Each drPayment In dsPNR.Tables("FareFormofPaymentElement").Rows
                i += 1
                strText = Trim(drPayment.Item("Text"))
                intPos = InStr(strText, "+", CompareMethod.Text)
                strPaymentSegment = Trim(drPayment.Item("SegmentAssociations"))
                strPaymentPax = Trim(drPayment.Item("PaxAssociations"))
                If Len(Segments) = 0 Then ' la tarifa no esta asociada a nivel segmento
                    intSegPos = -1
                Else
                    intSegPos = InStr(Segments, strPaymentSegment, CompareMethod.Text)
                End If

                'Si el pago corresponde al segmento y pax del tkt actual
                If intSegPos <> 0 And
                    InStr(Paxs, strPaymentPax, CompareMethod.Text) <> 0 Then
                    'Si la unica forma de pago en esa linea es cash

                    If InStr(strText, "CASH", CompareMethod.Text) <> 0 And intPos = 0 Then
                        mdsFileStructure.Payments.AddPaymentsRow(BaseId + i, FileDetailId, intPaymentId, Total, "0", "0", FileDetailId, PaymentDesc, "", "")

                    ElseIf InStr(strText, "CC", CompareMethod.Text) <> 0 And intPos = 0 Then
                        strTextLine = Mid(strText, InStr(strText, "CC", CompareMethod.Text))
                        drPayment = CreatePaymentRow(BaseId + i, FileDetailId, strTextLine, Paxs, Segments, Total, dsPaymentCards, True)
                        mdsFileStructure.Payments.AddPaymentsRow(drPayment)
                    ElseIf InStr(strText, "CC", CompareMethod.Text) <> 0 And intPos <> 0 Then
                        strTextLine = Mid(strText, InStr(strText, "CC", CompareMethod.Text))
                        drPayment = CreatePaymentRow(BaseId + i, FileDetailId, strTextLine, Paxs, Segments, Total, dsPaymentCards, False)
                        mdsFileStructure.Payments.AddPaymentsRow(drPayment)

                        ''''
                        drPayment = CreatePaymentRow(BaseId + i + 1, FileDetailId, "CASH", Paxs, Segments, Total, dsPaymentCards, True)
                        mdsFileStructure.Payments.AddPaymentsRow(drPayment)
                        ''''

                    End If
                End If
            Next
        End If
    End Sub

    Private Function CreatePaymentRow(ByVal Id As Integer, ByVal FileDetailId As Integer, ByVal strText As String, ByVal strPaxs As String, ByVal strSegs As String, ByRef valorRestante As Decimal, ByVal dsPaymentCards As DataSet, ByVal bUseParamValue As Boolean) As DataRow
        Dim dr As DataRow
        Dim PaymentValue As Decimal
        Dim CodConf As String
        Dim CCId As String
        Dim CashMethodDesc As String
        Dim CashMethodId As Int16
        Dim drPaymentMethod() As DataRow
        Dim PmethodID As Integer
        Dim PaymentDesc As String
        Dim CCNumber As String

        'Filtro la forma de Pago
        drPaymentMethod = dsPaymentCards.Tables(PMETHODSTABLE).Select("code='CA'")
        CashMethodDesc = drPaymentMethod(0).Item("Name")
        CashMethodId = drPaymentMethod(0).Item("Id")

        drPaymentMethod = dsPaymentCards.Tables(PMETHODSTABLE).Select("code='CC'")
        PmethodID = drPaymentMethod(0).Item("Id")
        PaymentDesc = drPaymentMethod(0).Item("Name")

        dr = mdsFileStructure.Payments.NewRow

        dr.Item("Id") = Id
        dr.Item("Filedetailid") = FileDetailId
        dr.Item("Element") = FileDetailId

        If Mid(strText, 1, 2) = "CC" Then
            ExtractCCValues(strText, PaymentValue, CodConf, CCId, CCNumber)
            dr.Item("PaymentMethodId") = PmethodID
            If PaymentValue = 0 Then
                PaymentValue = valorRestante
            End If

            If bUseParamValue Then
                dr.Item("Value") = valorRestante
            Else
                dr.Item("Value") = PaymentValue
            End If


            dr.Item("CardId") = CCId
            dr.Item("VoucherNumber") = CodConf
            dr.Item("PaymentMethodDesc") = PaymentDesc
            dr.Item("Authorization") = CodConf
            dr.Item("CreditCardNumber") = CCNumber
            valorRestante = valorRestante - PaymentValue
        ElseIf (Mid(strText, 1, 4) = "CASH") Then
            dr.Item("PaymentMethodId") = PmethodID
            dr.Item("Value") = valorRestante
            dr.Item("PaymentMethodDesc") = CashMethodDesc
            dr.Item("PaymentMethodId") = CashMethodId
        End If

        Return dr
    End Function

    Private Function AddItineraryByDetail(ByVal FileDetailId As Integer,
                                          ByVal Segments As String,
                                          ByVal Paxs As String,
                                          ByVal bConjuntedSegments As Boolean,
                                          ByVal intConjuncted As Integer)
        Dim drItinerary() As DataRow
        Dim dr As DataRow
        Dim drAirClass() As DataRow
        Dim ClassDesc As String
        Dim ClassId As Integer
        Dim datItin As Date
        Dim i As Integer
        Dim BaseId As Integer
        Dim intPos As Integer
        Dim intIndex As Integer
        BaseId = FileDetailId * 20
        Call loadAirClasses()

        'Segmentos Volados

        'AirFlownSegments
        'todos en una sola tabla 
        For Each dr In dsPNRCopy.Tables("SegmentosAereos").Rows
            intPos = 1
            If Len(Segments) > 0 Then
                If dr.Item("TipoSegmento") = "Arnk" Then 'lo asocio siempre 
                    intPos = 1
                Else
                    intPos = InStr(Segments, dr.Item("ElementNo"), CompareMethod.Text)
                End If

            End If
            If intPos <> 0 Then
                i += 1
                drAirClass = dsAirClasses.Tables(0).Select("Name='" & dr.Item("Class") & "'")
                If drAirClass.GetLength(0) > 0 Then
                    ClassId = drAirClass(0).Item("Id")
                    ClassDesc = drAirClass(0).Item("Name")
                End If
                datItin = CDate(dr.Item("DepartureDate"))

                If Not bConjuntedSegments And i < 5 Then
                    mdsFileStructure.Itinerary.AddItineraryRow(BaseId + i, ClassId,
                                              datItin, datItin, dr.Item("FlightNo"), FileDetailId, dr.Item("BoardPoint"), dr.Item("OffPoint"), False, FileDetailId, ClassDesc)
                ElseIf bConjuntedSegments And i > 4 * intConjuncted Then
                    intIndex += 1
                    If intIndex <= 4 Then
                        mdsFileStructure.Itinerary.AddItineraryRow(BaseId + i, ClassId,
                                                            datItin, datItin, dr.Item("FlightNo"), FileDetailId, dr.Item("BoardPoint"), dr.Item("OffPoint"), False, FileDetailId, ClassDesc)
                    End If
                End If
            End If
        Next
    End Function

    Private Sub FindTKTFare(ByVal drActualTicket As DataRow, ByRef Fare As String, ByRef Total As String,
    ByRef USDFare As Decimal, ByRef Segments As String, ByRef Paxs As String, ByRef TRM As Decimal)
        Dim drfare As DataRow
        Dim strpax As String
        Dim strSegments As String
        Dim intpostemp As Integer
        Dim intpostemp1 As Integer

        'VALIDO SI EXISTE 1 SOLA TARIFA 
        If dsPNRCopy.Tables("FARES").Rows.Count = 1 Then
            drfare = dsPNRCopy.Tables("FARES").Rows(0)
            Fare = drfare.Item("LocalFare")
            Total = drfare.Item("Total")
            USDFare = drfare.Item("USDFare")
            TRM = drfare.Item("TRM")
            Segments = drfare.Item("SegmentAssociations")
            Paxs = drfare.Item("PassengerAssociations")

        Else ' EXISTE MAS DE UNA TARIFA 
            'DEBO BUSCAR ESE TKT A QUE TARIFA ESTA ASOCIADO
            strSegments = ""
            If Not IsDBNull(drActualTicket.Item("SegmentAssociations")) Then strSegments = drActualTicket.Item("SegmentAssociations")
            If Not IsDBNull(drActualTicket.Item("PaxAssociations")) Then strpax = drActualTicket.Item("PaxAssociations")

            For Each drfare In dsPNRCopy.Tables("FARES").Rows

                If Len(drfare.Item("SegmentAssociations")) = 0 Then
                    'Ni la tartifa ni el tkt tienen segmento asociado
                    intpostemp = -1
                Else
                    intpostemp = InStr(drfare.Item("SegmentAssociations"), strSegments, CompareMethod.Text)
                End If

                intpostemp1 = InStr(drfare.Item("PassengerAssociations"), strpax, CompareMethod.Text)
                'valido que tanto el pax como el segmento del tkt sean los de la tarifa
                If intpostemp <> 0 And intpostemp1 <> 0 Then
                    If drfare.Item("InfantFare") = drActualTicket.Item("InfantTicket") Then
                        Fare = drfare.Item("LocalFare")
                        Total = drfare.Item("Total")
                        Segments = drfare.Item("SegmentAssociations")
                        Paxs = drfare.Item("PassengerAssociations")
                        USDFare = drfare.Item("USDFare")
                        TRM = drfare.Item("TRM")
                        'Encontre la tarifa de ese tkt, salgo
                        Exit For
                    End If
                End If
            Next
        End If
    End Sub

    Private Sub FindTKTOwnerName(ByVal Pax As String, ByRef FirstName As String, ByRef LastName As String, ByRef PaxType As String, ByVal bInfantTicket As Boolean)
        'Dim drNames() As DataRow
        'Dim drName As DataRow

        '    ' Si es 1 solo nombre lo tomo de una vez
        '    If dsPNRCopy.Tables("NameElement").Rows.Count = 1 Or Pax = "" Then
        '        drName = dsPNRCopy.Tables("NameElement").Rows(0)
        '        If bInfantTicket Then
        '            FirstName = drName.Item("InfantInitial")
        '            LastName = drName.Item("InfantLastName")
        '            PaxType = "INF"
        '        Else
        '            FirstName = drName.Item("FirstName")
        '            LastName = drName.Item("LastName")
        '            PaxType = "ADT"
        '        End If


        '    Else
        '        drNames = dsPNRCopy.Tables("NameElement").Select("ElementNo='" & Pax & "'")
        '        If drNames.GetLength(0) > 0 Then
        '            If bInfantTicket Then
        '                FirstName = drNames(0).Item("InfantInitial")
        '                LastName = drNames(0).Item("InfantLastName")
        '                PaxType = "INF"
        '            Else
        '                FirstName = drNames(0).Item("FirstName")
        '                LastName = drNames(0).Item("LastName")
        '                If Not IsDBNull(drNames(0).Item("PassengerType")) Then
        '                    PaxType = drNames(0).Item("PassengerType")
        '                Else
        '                    PaxType = "ADT"
        '                End If
        '            End If

        '        End If
        '    End If

        Dim drNames() As DataRow
        Dim drName As DataRow

        ' Si es 1 solo nombre lo tomo de una vez
        If dsPNRCopy.Tables("NameElement").Rows.Count = 1 Or Pax = "" Then
            drName = dsPNRCopy.Tables("NameElement").Rows(0)
            If bInfantTicket Then
                FirstName = drName.Item("InfantInitial")
                If Not IsDBNull(drName.Item("InfantLastName")) Then
                    LastName = drName.Item("InfantLastName")
                Else
                    LastName = ""
                End If
                PaxType = "INF"
            Else
                FirstName = drName.Item("FirstName")
                LastName = drName.Item("LastName")
                If Not IsDBNull(drName.Item(15)) Then
                    PaxType = drName.Item(15)
                Else
                    PaxType = "ADT"
                End If

            End If

        Else
            drNames = dsPNRCopy.Tables("NameElement").Select("ElementNo='" & Pax & "'")
            If drNames.GetLength(0) > 0 Then
                If bInfantTicket Then
                    FirstName = drNames(0).Item("InfantInitial")
                    If Not IsDBNull(drNames(0).Item("InfantLastName")) Then
                        LastName = drNames(0).Item("InfantLastName")
                    Else
                        LastName = ""
                    End If
                    PaxType = "INF"
                Else
                    FirstName = drNames(0).Item("FirstName")
                    LastName = drNames(0).Item("LastName")
                    If Not IsDBNull(drNames(0).Item("PassengerType")) Then
                        PaxType = drNames(0).Item("PassengerType")
                    Else
                        PaxType = "ADT"
                    End If

                End If
            End If
        End If



    End Sub

    Private Function AddTaxesByDetail(ByVal intFileDetailId As Integer, ByVal Segments As String, ByVal Paxs As String, ByVal Base As String, ByVal PaxType As String)
        Dim drTaxes() As DataRow
        Dim drTax As DataRow
        Dim ds As DataSet
        Dim dr() As DataRow
        Dim i As Integer
        Dim baseId As Integer
        Dim decValueTax As Decimal
        Dim strTaxName As String

        decValueTax = 0
        Const FIXTAXCODE As String = "ZZ"
        ds = LoadTaxes()
        baseId = intFileDetailId * 20
        drTaxes = dsPNRCopy.Tables("TAXES").Select("passengerAssociations='" & Paxs & "' AND SEGMENTASSOCIATIONS='" & Segments & "'")
        If drTaxes.GetLength(0) > 0 Then ' SI ENCONTRE IMPUESTOS
            For Each drTax In drTaxes
                i += 1
                ' mdsFileStructure.FileTaxes.AddFileTaxesRow(drtax.Item(""),drtax.Item(""),drtax.Item(""),intFiledetailid,intFiledetailid, "",
                dr = ds.Tables(0).Select("AmadeusCode='" & drTax.Item("TaxCode") & "'")

                If dr.GetLength(0) > 0 Then
                    If drTax.Item("INF") = PaxType Then
                        If IsNumeric(drTax.Item("Value")) Then
                            mdsFileStructure.FileTaxes.AddFileTaxesRow(baseId + i, drTax.Item("TaxCode"), drTax.Item("Value"), intFileDetailId, intFileDetailId, dr(0).Item("Name"), 0)
                        End If
                    End If
                Else
                    dr = ds.Tables(0).Select("AmadeusCode='" & FIXTAXCODE & "'")
                    If dr.GetLength(0) > 0 Then
                        If drTax.Item("INF") = PaxType Then
                            If IsNumeric(drTax.Item("Value")) Then
                                strTaxName = dr(0).Item("Name")
                                decValueTax = decValueTax + drTax.Item("Value")
                            End If
                        End If
                    Else
                        Throw New Exception("Impuesto fijo no encontrado")
                    End If
                End If
            Next
            If decValueTax > 0 Then
                i += 1
                mdsFileStructure.FileTaxes.AddFileTaxesRow(baseId + i, FIXTAXCODE, decValueTax, intFileDetailId, intFileDetailId, strTaxName, 0)
            End If
        End If
    End Function
    Private Function LoadSupplierId(ByVal ProductId As Integer, ByVal SupplierCode As String) As Integer
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dr As SqlClient.SqlDataReader


        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        odb.SPName = "SP_LOAD_SUPPLIERID"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
        dr = odb.SqlDataReader
        oParams = New Collection
        AddOParameter("@ProductId", ProductId, DbType.Int64)
        AddOParameter("@SUPPLIERIATACODE", SupplierCode, DbType.String)
        If odb.ExecuteSP(oParams) Then
            dr = odb.SqlDataReader
            If dr.Read Then
                mstrSupplierName = dr.Item("SUPPLIERNAME")
                Return dr.Item("Id")

            Else
                mstrSupplierName = ""
                Return 0
            End If
        End If

    End Function
    Private Function AddFile() As Boolean
        Const INPROCESS As Integer = 1
        Me.Id = 1
        mdsFileStructure.File.AddFileRow(1, Now(), Me.PNRNumber, mintAgencyBranchId, mstrUserCode, Me.CustomerID, INPROCESS, Me.CoinIATACode, "", Observations, SalesManID, AgentID, SalesTypeId, ServiceOrder, DestinationId, ConditionOfSale)

    End Function
    Private Function AddTaxes()
        Dim drTax As DataRow
        Dim strTktNumber As String
        Dim element As Integer
        Dim i As Integer
        Dim ds As DataSet
        Dim dr() As DataRow
        Const FIXTAXCODE As String = "ZZ"
        ds = LoadTaxes()

        For Each drTax In dsPNR.Tables("Taxes").Rows
            i += 1
            'drTax.Item("Segment")
            dr = ds.Tables(0).Select("AmadeusCode='" & drTax.Item("TaxCode") & "'")

            If dr.GetLength(0) > 0 Then
                If IsNumeric(drTax.Item("Value")) Then
                    mdsFileStructure.FileTaxes.AddFileTaxesRow(i, drTax.Item("TaxCode"), drTax.Item("Value"), i, drTax.Item("Segment"), dr(0).Item("Name"), 0)
                End If
            Else
                dr = ds.Tables(0).Select("AmadeusCode='" & FIXTAXCODE & "'")
                If dr.GetLength(0) > 0 Then
                    If IsNumeric(drTax.Item("Value")) Then
                        mdsFileStructure.FileTaxes.AddFileTaxesRow(i, FIXTAXCODE, drTax.Item("Value"), i, drTax.Item("Segment"), dr(0).Item("Name"), 0)
                    End If
                Else
                    Throw New Exception("Impuesto fijo no encontrado")
                End If
            End If
        Next
    End Function
    Private Function LoadTaxes() As DataSet
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        odb.SPName = "sp_listTaxes"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        oParams = New Collection

        AddOParameter("@intTypeID", 0, DbType.Int64)
        AddOParameter("@strName ", "", DbType.String)
        If odb.ExecuteSP(oParams) Then
            Return odb.Dataset
        Else
            Return Nothing
        End If

    End Function
    'Private Function AddTicket(ByVal FileDetailId As Integer) As Boolean
    '  Dim drTicket As DataRow
    '  Dim strSerie As String
    '  Dim isConjuncted As Boolean
    '  Dim strTktNumber As String
    '  Dim element As Integer
    '  Dim i As Integer

    '  For Each drTicket In dsPNR.Tables("FareAutoTktElement").Rows
    '    i += 1
    '    If drTicket.Item("PaxAssociations") = "" Then
    '      element = 1
    '    Else
    '      element = drTicket.Item("PaxAssociations")
    '    End If
    '    'Extract Ticket Serie
    '    strSerie = Mid(drTicket.Item("TicketNo"), 1, 4)
    '    'Extract Ticket Number
    '    strTktNumber = Mid(drTicket.Item("TicketNo"), 5)
    '    If Not IsDBNull(drTicket.Item("ConjunctedTicketNo")) Then
    '      isConjuncted = True
    '      strSerie = Mid(drTicket.Item("ConjunctedTicketNo"), 1, 4)
    '      strTktNumber = Mid(drTicket.Item("ConjunctedTicketNo"), 5)
    '    End If
    '    mdsFileStructure.Ticket.AddTicketRow(i, FileDetailId, drTicket.Item("NumericAirlineCode"), strSerie, _
    '           strTktNumber, isConjuncted, False, False, element)

    '  Next
    'End Function
    Structure stItitinery
        Dim DepartureCity As String
        Dim ArrivalCity As String
        Dim DepartureAirport As String
        Dim ArrivalAirPort As String
    End Structure
    Public Function ExtractCities(ByVal strItinerary As String) As stItitinery()
        Dim i As Integer
        Dim intRouts As Integer
        intRouts = (Len(strItinerary) / 3) - 1
        Dim stIItin(intRouts) As stItitinery

        For i = 1 To intRouts
            stIItin(i).DepartureCity = Mid(strItinerary, 1, 3)
            stIItin(i).ArrivalCity = Mid(strItinerary, 4, 3)
            strItinerary = Mid(strItinerary, 4)

        Next
    End Function


    Public Function List(ByVal CustomerId As Integer, ByVal TravelAgencyBranchId As Integer) As DataSet
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet
        Const FILEHEADER As Integer = 0
        Const FILEDETAIL As Integer = 1
        Dim parentCol As DataColumn
        Dim childCol As DataColumn
        Dim dsFiles As DataSet
        Dim Relation As DataRelation

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        odb.SPName = "SP_LISTFILES_FROMCUSTOMER"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        oParams = New Collection
        AddOParameter("@CUSTOMERID", CustomerId, DbType.Int64)
        AddOParameter("@TRAVELAGENCYBRANCHID", TravelAgencyBranchId, DbType.Int64)
        If odb.ExecuteSP(oParams) Then
            dsFiles = odb.Dataset

            parentCol = dsFiles.Tables(FILEHEADER).Columns("ID")
            childCol = dsFiles.Tables(FILEDETAIL).Columns("FileId")
            ' Create DataRelation.

            Relation = New DataRelation("FileDetails", parentCol, childCol)
            ' Add the relation to the DataSet.
            dsFiles.Relations.Add(Relation)

            Return dsFiles
        Else
            Return Nothing
        End If
    End Function

    Private Function ExisteRemarkComisiones(ByVal element As Integer, ByRef CommisionCode As String, ByRef CommisionCodeId As Integer)
        Dim drPNR As DataRow
        Dim strRemarkText As String
        Dim codigoremark As String
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objparam1 As SqlClient.SqlParameter
        Dim PaxNumber As Integer
        Dim strPos As Integer
        Dim strtmp As String
        'codigoremark = Me.RemarkComision

        codigoremark = "CODCOMISION/"

        For Each drPNR In dsPNRCopy.Tables("RemarkElement").Rows
            strRemarkText = drPNR.Item("FreeFlow")
            If Mid(drPNR.Item("FreeFlow"), 1, 1) = "*" Then
                If Mid(drPNR.Item("FreeFlow"), 2, Len(codigoremark)) = codigoremark Then
                    strRemarkText = drPNR.Item("FreeFlow")
                    strtmp = Trim(Mid(strRemarkText, Len(codigoremark) + 2))
                    'strPos = InStr(strtmp, "/P", CompareMethod.Text)

                    ' viene una asociacion a un Pax Ej. /P1
                    If IsDBNull(drPNR.Item("PaxAssociations")) Then
                        CommisionCode = strtmp
                    Else
                        PaxNumber = drPNR.Item("PaxAssociations")
                        CommisionCode = strtmp
                        'CommisionCode = Mid(strtmp, 1, strPos)

                        If element = PaxNumber Then  ' Corresponde al elemento(Pax) actual

                        Else  ' No corresponde co el pax actual
                            CommisionCode = ""

                        End If
                    End If


                    '''''
                    If CommisionCode <> "" Then
                        odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
                        odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
                        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                        oParams = New Collection
                        AddParameter("@commisioncode", CommisionCode, SqlDbType.VarChar, 10, ParameterDirection.Input)
                        odb.SPName = "SP_LOAD_COMMISIONCODEID"
                        Try
                            If odb.ExecuteSP(oParams) Then
                                If odb.Dataset.Tables(0).Rows.Count > 0 Then
                                    CommisionCodeId = odb.Dataset.Tables(0).Rows(0).Item("Id")
                                End If
                            Else

                            End If
                        Catch ex As Exception

                        End Try
                    End If
                    '''''


                End If
            End If
        Next

    End Function

    Public Function AddAdminFare(ByVal FileId As Integer)
        Dim drPNR As DataRow
        Dim cont As Integer
        Dim drows() As DataRow
        Dim strRemarkText As String
        Dim PrimerSlash As Integer
        Dim SegundoSlash As Integer
        Dim TercerSlash As Integer
        Dim AdminFare As String
        Dim decTotal As Decimal
        Dim CuartoSlash As String
        Dim QuintoSlash As String
        Dim SextoSlash As String
        Dim SeptimoSlash As String
        Dim Paymentform As String
        Dim AmadeusValidationValue As String
        Dim serie As String
        Dim number As String
        Dim Element As Integer
        Dim PORFACTURAR As Integer = 2
        Dim dr() As DataRow
        Dim ProductID As Integer
        Dim SupplierId As Integer
        Const FILEDETAILS As Integer = 1

        For Each drPNR In dsPNRCopy.Tables("RemarkElement").Rows
            strRemarkText = drPNR.Item("FreeFlow")
            If Mid(drPNR.Item("FreeFlow"), 1, 1) = "*" Then
                If Mid(drPNR.Item("FreeFlow"), 2, 2) = "TA" Then
                    strRemarkText = drPNR.Item("Text")

                    SextoSlash = 0
                    SeptimoSlash = 0

                    For cont = 1 To strRemarkText.Length
                        If Mid(strRemarkText, cont, 1) = "/" Then
                            PrimerSlash = cont
                            Exit For
                        End If
                    Next

                    For cont = PrimerSlash + 1 To strRemarkText.Length
                        If Mid(strRemarkText, cont, 1) = "/" Then
                            SegundoSlash = cont
                            Exit For
                        End If
                    Next

                    For cont = SegundoSlash + 1 To strRemarkText.Length
                        If Mid(strRemarkText, cont, 1) = "/" Then
                            TercerSlash = cont
                            Exit For
                        End If
                    Next

                    For cont = TercerSlash + 1 To strRemarkText.Length
                        If Mid(strRemarkText, cont, 1) = "/" Then
                            CuartoSlash = cont
                            Exit For
                        End If
                    Next

                    For cont = CuartoSlash + 1 To strRemarkText.Length
                        If Mid(strRemarkText, cont, 1) = "/" Then
                            QuintoSlash = cont
                            Exit For
                        End If
                    Next

                    For cont = QuintoSlash + 1 To strRemarkText.Length
                        If Mid(strRemarkText, cont, 1) = "/" Then
                            SextoSlash = cont
                            Exit For
                        End If
                    Next

                    For cont = SextoSlash + 1 To strRemarkText.Length
                        If Mid(strRemarkText, cont, 1) = "/" Then
                            SeptimoSlash = cont
                            Exit For
                        End If
                    Next

                    If IsNumeric(Mid(drPNR.Item("Text"), 1, 2)) Then
                        Element = Mid(drPNR.Item("Text"), 1, 2)
                    Else
                        Element = Mid(drPNR.Item("Text"), 1, 1)
                    End If

                    AdminFare = Mid(drPNR.Item("Text"), SegundoSlash + 5, TercerSlash - (SegundoSlash + 5))

                    If SextoSlash = 0 Then
                        Paymentform = Mid(drPNR.Item("Text"), CuartoSlash + 3, QuintoSlash - (CuartoSlash + 3))
                    Else
                        Paymentform = Mid(drPNR.Item("Text"), CuartoSlash + 3, SeptimoSlash - (CuartoSlash + 3))
                    End If

                    If InStr(Paymentform, "CASH", CompareMethod.Text) > 0 Then
                        serie = Mid(drPNR.Item("Text"), QuintoSlash + 1, 4)
                        number = Mid(drPNR.Item("Text"), QuintoSlash + 5, 6)
                    Else
                        serie = Mid(drPNR.Item("Text"), SeptimoSlash + 1, 4)
                        number = Mid(drPNR.Item("Text"), SeptimoSlash + 5, 6)
                    End If

                    'Paymentform = "CASH"

                    ProductID = ExtractProductId()
                    SupplierId = ExtractSupplierId()

                    decTotal = TaxesFareAdmin(Element, ProductID, CDec(AdminFare))

                    dr = mdsFileStructure.Tables(FILEDETAILS).Select("AmadeusValidationValue ='" & serie & "-" & number & "'")

                    mdsFileStructure.FileDetails.AddFileDetailsRow(Element, ExtractProductId(),
                    decTotal, CDec(AdminFare), serie & "*" & number, FileId, dr(0).Item("TMR"), dr(0).Item("PaxFirstName"), dr(0).Item("PaxLastName"), "", 0, 0, 0, PORFACTURAR, mintDestinationId, Element,
                    ExtractSupplierId, True, "-", "-", "-", AdminFare, Now, False, "", CDec(AdminFare), "", "", 0, "", 0, 0, "", 0, 0, ReferenceFareDIAN, "", "")

                    Dim dr1 As DataRow
                    Dim PaymentValue As Decimal
                    Dim CodConf As String
                    Dim CCId As String
                    Dim CashMethodDesc As String
                    Dim CashMethodId As Int16
                    Dim drPaymentMethod() As DataRow
                    Dim PmethodID As Integer
                    Dim PaymentDesc As String
                    Dim CCNumber As String
                    Dim valorRestante As Decimal
                    Dim bUseParamValue As Boolean

                    bUseParamValue = False

                    'Filtro la forma de Pago
                    drPaymentMethod = dsPaymentCards.Tables(PMETHODSTABLE).Select("code='CA'")
                    CashMethodDesc = drPaymentMethod(0).Item("Name")
                    CashMethodId = drPaymentMethod(0).Item("Id")

                    drPaymentMethod = dsPaymentCards.Tables(PMETHODSTABLE).Select("code='CC'")
                    PmethodID = drPaymentMethod(0).Item("Id")
                    PaymentDesc = drPaymentMethod(0).Item("Name")

                    dr1 = mdsFileStructure.Payments.NewRow

                    dr1.Item("Id") = Element
                    dr1.Item("Filedetailid") = Element
                    dr1.Item("Element") = Element

                    If Mid(Paymentform, 1, 2) = "CC" Then
                        ExtractCCValues(Paymentform, PaymentValue, CodConf, CCId, CCNumber)
                        dr1.Item("PaymentMethodId") = PmethodID
                        If bUseParamValue Then
                            dr1.Item("Value") = decTotal
                        Else
                            dr1.Item("Value") = decTotal
                        End If

                        dr1.Item("CardId") = CCId
                        dr1.Item("VoucherNumber") = CodConf
                        dr1.Item("PaymentMethodDesc") = PaymentDesc
                        dr1.Item("Authorization") = CodConf
                        dr1.Item("CreditCardNumber") = CCNumber
                        valorRestante = valorRestante - PaymentValue
                    ElseIf (Mid(Paymentform, 1, 4) = "CASH") Then
                        dr1.Item("PaymentMethodId") = PmethodID
                        dr1.Item("Value") = decTotal
                        dr1.Item("PaymentMethodDesc") = CashMethodDesc
                        dr1.Item("PaymentMethodId") = CashMethodId
                    End If

                    mdsFileStructure.Payments.AddPaymentsRow(dr1)
                End If
            End If
        Next
    End Function

    Public Function ExtractProductId() As Integer
        Dim dsState As DataSet
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objparam1 As SqlClient.SqlParameter
        Dim ProductId As Integer

        odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        odb.SPName = "sp_ExtractSubProductAdminFare"
        Try
            If odb.ExecuteSP() Then
                ProductId = odb.Dataset.Tables(0).Rows(0).Item(0)
                Return ProductId
            Else
                Throw New System.Exception(odb.ErrorNumber.ToString + " " + odb.ErrorDescription)
            End If
        Catch ex As Exception
            Throw New System.Exception(odb.ErrorNumber.ToString + " " + odb.ErrorDescription)
        End Try
    End Function

    Public Function ExtractSupplierId() As Integer
        Dim dsState As DataSet
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objparam1 As SqlClient.SqlParameter
        Dim supplierId As Integer

        odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        odb.SPName = "sp_ExtractSubProductAdminFare"
        Try
            If odb.ExecuteSP() Then
                supplierId = odb.Dataset.Tables(0).Rows(0).Item(1)
                Return supplierId
            Else
                Throw New System.Exception(odb.ErrorNumber.ToString + " " + odb.ErrorDescription)
            End If
        Catch ex As Exception
            Throw New System.Exception(odb.ErrorNumber.ToString + " " + odb.ErrorDescription)
        End Try
    End Function

    Public Function TaxesFareAdmin(ByVal intFiledetailsID As Integer,
                                   ByVal intProductID As Integer,
                                   ByVal decTarifa As Decimal) As Decimal
        Dim strCodigoIva As String
        Dim decPorcentaje As Decimal
        Dim decValorIva As Decimal
        Dim strNombreIva As String
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objparam1 As SqlClient.SqlParameter

        odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        odb.SPName = "sp_ExtractTaxesAdminFare"
        oParams = New Collection
        AddParameter_PTX("@intProductID", DbType.Int64, intProductID, ParameterDirection.Input, 4)

        Try
            If odb.ExecuteSP(oParams) Then

                strCodigoIva = odb.Dataset.Tables(0).Rows(0).Item(2)
                decPorcentaje = odb.Dataset.Tables(0).Rows(0).Item(1)
                strNombreIva = odb.Dataset.Tables(0).Rows(0).Item(0)

                decValorIva = Math.Round(decTarifa * decPorcentaje / 100)

                mdsFileStructure.FileTaxes.AddFileTaxesRow(intFiledetailsID, strCodigoIva, decValorIva, intFiledetailsID, intFiledetailsID, strNombreIva, decTarifa)

                Return decValorIva + decTarifa
            Else
                Throw New System.Exception(odb.ErrorNumber.ToString + " " + odb.ErrorDescription)
            End If
        Catch ex As Exception
            Throw New System.Exception(odb.ErrorNumber.ToString + " " + odb.ErrorDescription)
        End Try
    End Function


#Region "AmadeusWS"
    Public Function DownloadPNRFromWS(dsInvoicePerform As Billing.dsTravelFile) As DataSet
        'Dim wsIntegration As BOS_WS_Integration.WS_IntegrationClient
        'Dim resultPnr As BOS_WS_Integration.AuthenticateRetrievePNRResult
        'Dim strPin As String = ""
        'Dim strEndPoint As String = ""
        'Dim dblCargoConfig As Double = False
        'Dim dr() As DataRow
        'Dim strOfficeIDSucursal As String = ""
        'Dim strOfficeIDPrincipal As String = ""

        'Try
        '    loadTravelAgyBranches()
        '    If dsTravelAgyBranches IsNot Nothing Then
        '        dblCargoConfig = GetConfigurationWS(strPin, strEndPoint)
        '        dr = dsTravelAgyBranches.Tables(0).Select("Id='" & AgencyBranchId & "'")
        '        If dr.GetLength(0) > 0 Then
        '            strOfficeIDSucursal = dr(0).Item("AmadeusOfficeID")
        '        End If
        '        dr = dsTravelAgyBranches.Tables(0).Select("IsPrincipal=1")
        '        If dr.GetLength(0) > 0 Then
        '            strOfficeIDPrincipal = dr(0).Item("AmadeusOfficeID")
        '        End If
        '    End If

        '    If dblCargoConfig = True Then
        '        wsIntegration = New BOS_WS_Integration.WS_IntegrationClient()
        '        wsIntegration.Endpoint.Address = New EndpointAddress(strEndPoint)
        '        resultPnr = wsIntegration.AuthenticateRetrievePNR(strOfficeIDPrincipal, strOfficeIDSucursal, strPin, Me.PNRNumber)
        '        If Not resultPnr Is Nothing Then
        '            dsInvoicePerform = createDataSetWS(resultPnr, dsInvoicePerform)
        '        End If
        '    ElseIf ErrorDescription <> "" Then
        '        mBlnError = True
        '        MsgBox("Ha ocurrido un error " & vbNewLine & ErrorDescription)
        '        dsInvoicePerform = Nothing
        '        Return dsInvoicePerform
        '    Else

        '        mBlnError = True
        '        MsgBox("No existe la configuración de los datos de acceso al WS" & vbNewLine & "No se puede descargar el PNR")
        '        dsInvoicePerform = Nothing
        '        Return dsInvoicePerform
        '    End If

        Return dsInvoicePerform
        'Catch ex As Exception
        '    'mBlnError = True
        '    MsgBox("Imposible descargar expediente." & vbNewLine & "El Sistema de descarga Amadeus WS no está disponible, por favor valide la configuración de los datos de acceso" & vbNewLine _
        '                    & ex.Message)
        '    Exit Function
        'End Try


    End Function

    Private Sub loadTravelAgyBranches()
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation


        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName

        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        odb.SPName = "SP_LIST_TRAVELAGENCYBRANCHES"
        If odb.ExecuteSP Then
            dsTravelAgyBranches = odb.Dataset
        Else
            dsTravelAgyBranches = Nothing
        End If

    End Sub

    Private Function GetConfigurationWS(ByRef strPin As String, ByRef strEndPoint As String) As Boolean
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dr As SqlClient.SqlDataReader
        Dim dblCargoConfig As Boolean

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        odb.SPName = "sp_GetConfigurationWS"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
        dr = odb.SqlDataReader
        If odb.ExecuteSP Then
            dr = odb.SqlDataReader
            If dr.Read Then
                strPin = dr.Item("Pin")
                strEndPoint = dr.Item("EndPoint")
                dblCargoConfig = True
            Else
                dblCargoConfig = False
            End If
        End If

        Return dblCargoConfig
    End Function

    Private Function LoadAllTaxes() As DataSet
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        odb.SPName = "sp_ListAllTaxes"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If odb.ExecuteSP() Then
            ds = odb.Dataset
        Else
            Return Nothing
        End If
        Return ds
    End Function

    Private Function LoadlistCities(ByVal strCountry As String) As DataSet
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        odb.SPName = "sp_ListCities"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        oParams = New Collection
        AddOParameter("@strCountryIataCode", strCountry, DbType.String)
        If odb.ExecuteSP(oParams) Then
            ds = odb.Dataset
        Else
            ds = Nothing
        End If
        Return ds
    End Function

    Private Function loadPaymentMethods()
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName

        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        odb.SPName = "sp_listPaymentMethods"
        If odb.ExecuteSP Then
            dsPaymentMethods = odb.Dataset
        Else
            dsPaymentMethods = Nothing
        End If


    End Function
    Private Function IsInternationalFlight(listOfFlight As List(Of String)) As Boolean
        Dim dblInternationalFlight As Boolean = False
        Dim dr() As DataRow

        If Not dsCities Is Nothing Then
            For Each flight As String In listOfFlight
                If flight <> "ARN" Then
                    dr = dsCities.Tables(0).Select("IATACode='" & flight & "'")
                    If dr.GetLength(0) = 0 Then
                        dblInternationalFlight = True
                        Return dblInternationalFlight
                    End If
                End If
            Next
        End If

        Return dblInternationalFlight

    End Function

    Private Sub GetSupplierIdName(ByVal strSupplierAcronym As String, ByRef intSupplierID As Integer, ByRef strSupplierName As String)
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dr As SqlClient.SqlDataReader


        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        odb.SPName = "sp_GetSupplierByAcronym"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
        dr = odb.SqlDataReader
        oParams = New Collection
        AddOParameter("@strAcronym", strSupplierAcronym, DbType.String)
        If odb.ExecuteSP(oParams) Then
            dr = odb.SqlDataReader
            If dr.Read Then
                strSupplierName = dr.Item("FirstName")
                intSupplierID = dr.Item("Id")

            Else
                strSupplierName = ""
                intSupplierID = 0
            End If
        End If

    End Sub
    Private Sub LoadSubProductBySupplier(intSupplier As Integer)

        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        odb.SPName = "sp_LoadSubProductBySupplier"
        oParams = New Collection
        AddOParameter("@intSupplierID", intSupplier, DbType.Int64)

        If odb.ExecuteSP(oParams) Then
            dsSubproductBySupplier = odb.Dataset
        Else
            dsSubproductBySupplier = Nothing
        End If
    End Sub

    Private Function loadPaymentCardsFromCustomer(intCustomerID As Integer, strCardNumber As String, strCardClass As String) As Integer
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsPaymentCards As DataSet
        Dim intPaymentCardID As Integer
        Dim dr() As DataRow
        Dim strExpDate As String

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName

        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        odb.SPName = "sp_listPaymentCardFromCustomer"
        oParams = New Collection
        AddOParameter("@customerId", intCustomerID, DbType.String)

        If odb.ExecuteSP(oParams) Then
            dsPaymentCards = odb.Dataset
        Else
            dsPaymentCards = Nothing
        End If

        strExpDate = Year(DateAdd("yyyy", 2, Now)).ToString & "/01/01"

        If Not dsPaymentCards Is Nothing Then
            dr = dsPaymentCards.Tables(0).Select("Number='" & strCardNumber & "'")
            If dr.GetLength(0) > 0 Then
                intPaymentCardID = dr(0).Item("Id")
            Else
                InsertCustomerPaymentCard(strCardNumber, strCardClass, strExpDate)
                intPaymentCardID = oParams.Item(6).value
            End If
        Else
            InsertCustomerPaymentCard(strCardNumber, strCardClass, strExpDate)
            intPaymentCardID = oParams.Item(6).value
        End If

        Return intPaymentCardID

    End Function
    Private Function InsertCustomerPaymentCard(ByVal NUMBER As String, ByVal CARDCLASS As String, ByVal ExpDate As String) As Boolean
        Dim oDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim oLog As LogAuditoria.clsLog
        Const NEWCC As Integer = 80

        oDb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        oDb.SPName = "SP_INSERT_PAYMENTCARD"
        oParams = New Collection
        AddOParameter("@CUSTOMERID", Me.CustomerID, DbType.Int64)
        AddOParameter("@CUSTOMERNAME", moCustomer.ThirdParty.FirstName, DbType.String)
        AddOParameter("@CARDNUMBER", NUMBER, DbType.String)
        AddOParameter("@CARDCLASSCODE", CARDCLASS, DbType.String)
        AddOParameter("@EXDATE", ExpDate, DbType.DateTime)
        AddOParameter("@paymentcardid", 0, DbType.Int64)
        oParams.Item(6).Direction = ParameterDirection.InputOutput

        If oDb.ExecuteSP(oParams) Then
            'SAVE TRANSACTION
            oLog = New LogAuditoria.clsLog
            oLog.UdlFileName = mstrUdlFileName

            If Len(Trim(Me.PNRNumber)) > 0 Then
                oLog.DocumentValue = Me.PNRNumber
            Else
                oLog.DocumentValue = "Manual"
            End If
            oLog.TypeCode = NEWCC
            oLog.User = UserCode
            oLog.Save()
            Return True
        Else
            Me.ErrorDescription = oDb.ErrorDescription
            Return False
        End If
    End Function

    '    Public Function createDataSetWS(result As BOS_WS_Integration.AuthenticateRetrievePNRResult, dsInvoicePerform As Billing.dsTravelFile) As DataSet
    '        If result Is Nothing Then
    '            Throw New ArgumentNullException(NameOf(result))
    '        End If

    '        If dsInvoicePerform Is Nothing Then
    '            Throw New ArgumentNullException(NameOf(dsInvoicePerform))
    '        End If

    '        Dim dsNewRow As DataRow
    '        Dim intCountflightSegment As Integer = 0
    '        Dim intCountPayment As Integer = 0
    '        Dim intCountTax As Integer = 0
    '        Dim intCountTicket As Integer = 0
    '        Dim dblSumTaxes As Double
    '        Dim strSupplierAcronym As String = ""
    '        Dim intTaxID As Integer = 0
    '        Dim strTaxName As String = ""
    '        Dim intSupplierID As Integer = 0
    '        Dim strSupplierName As String = ""
    '        Dim dr() As DataRow
    '        Dim dblSumOtherTaxes As Double = 0
    '        Dim strOtherTaxesCode As String = ""
    '        Dim listOfFlight As New List(Of String)
    '        Dim dblIsInternational As Boolean = False
    '        Dim intProductId As Integer
    '        Dim intSubproductId As Integer
    '        Dim strCountry As String
    '        Dim dblIsConjunted As Boolean = False
    '        Dim dblIsChecked As Boolean = False
    '        Dim reader As New System.Configuration.AppSettingsReader
    '        Dim strTktRevisado As String = ""


    '        Dim dsDatosTaxes As New DataSet
    '        dsDatosTaxes = LoadAllTaxes()




    '        '--------------------------------------------------------------------
    '        If result.ErrorMessage IsNot Nothing Then
    '            mBlnError = True
    '            MsgBox(result.ErrorMessage & vbNewLine & "No se puede descargar el PNR")
    '            dsInvoicePerform = Nothing
    '            Return dsInvoicePerform
    '        End If

    '        strCountry = result.Country
    '        dsCities = New DataSet
    '        dsCities = LoadlistCities(strCountry)
    '        'tabla File
    '        dsNewRow = dsInvoicePerform.Tables("File").NewRow
    '        dsNewRow("Id") = 1
    '        dsNewRow("CreationDate") = result.DateCreation
    '        'dsNewRow("PNR") = "" 'PNR se deja en blanco
    '        dsNewRow("AgencyBranchId") = AgencyBranchId ' 
    '        dsNewRow("UserCode") = UserCode
    '        dsNewRow("CustomerId") = Me.CustomerID '1 'falta id cliente
    '        dsNewRow("FileStateId") = 1 '2 'facturado
    '        dsNewRow("CoinIATACode") = result.COINIataCode
    '        'dsNewRow("IATACode") = dsInformationPerform.Tables(1).Rows(0).Item("officeIata")
    '        dsInvoicePerform.Tables("File").Rows.Add(dsNewRow)

    '        loadAirClasses()
    '        loadPaymentMethods()


    '        For Each passenger As BOS_WS_Integration.Passenger In result.Passengers
    '            For Each tickets As BOS_WS_Integration.Ticket In passenger.Tickets
    '                mblnSegmentARNK = False
    '                intCountTicket = intCountTicket + 1
    '                dblSumTaxes = 0
    '                dblSumOtherTaxes = 0

    '                'tabla Itinerary
    '                For Each flightSegment As BOS_WS_Integration.FlightSegment In tickets.FlightSegments

    '                    intCountflightSegment = intCountflightSegment + 1
    '                    dsNewRow = dsInvoicePerform.Tables("Itinerary").NewRow
    '                    dsNewRow("Id") = intCountflightSegment

    '                    dr = dsAirClasses.Tables(0).Select("Name='" & flightSegment.ClassCode & "'")
    '                    If dr.GetLength(0) > 0 Then
    '                        dsNewRow("AirClassId") = dr(0).Item("Id")
    '                        dsNewRow("AirClassDesc") = dr(0).Item("Name")
    '                    End If

    '                    dsNewRow("DepartureDate") = flightSegment.DepartureDateTime
    '                    dsNewRow("ArrivalDate") = flightSegment.ArrivalDateTime
    '                    dsNewRow("FlightNumber") = flightSegment.FlightNumber
    '                    dsNewRow("FiledetailId") = intCountTicket
    '                    dsNewRow("DepartureAirportIATACode") = flightSegment.DepartureAirport
    '                    dsNewRow("ArrivalAirportIATACode") = flightSegment.ArrivalAirport
    '                    dsNewRow("Refund") = False
    '                    dsNewRow("Element") = intCountTicket
    '                    listOfFlight.Add(flightSegment.DepartureAirport)
    '                    listOfFlight.Add(flightSegment.ArrivalAirport)
    '                    'If strSupplierAcronym = "" Then
    '                    If intCountflightSegment = 1 Then
    '                        strSupplierAcronym = flightSegment.ValidatingCarrier
    '                    End If

    '                    'End If
    '                    dsInvoicePerform.Tables("Itinerary").Rows.Add(dsNewRow)
    '                Next








    '                Dim foundRows() As DataRow
    '                Dim foundRows1() As DataRow
    '                Dim expression As String
    '                Dim strTax As String = ""

    '                'tabla FileTaxes
    '                If tickets.FareElements.Taxes.Count > 0 Then
    '                    For Each tax As BOS_WS_Integration.Tax In tickets.FareElements.Taxes
    '                        strTax = tax.Code
    '                        dblIsInternational = IsInternationalFlight(listOfFlight)
    '                        If dblIsInternational Then
    '                            intProductId = 4
    '                            intSubproductId = 12
    '                        Else
    '                            intProductId = 3
    '                            intSubproductId = 3
    '                        End If

    '                        If tax.Code = "YS" Then
    '                            If intSubproductId = 12 Then
    '                                strTax = "YSI"
    '                            End If
    '                        End If

    '                        'Get Tax id and name from DB
    '                        expression = "AmadeusCode='" & strTax & "'"
    '                        foundRows = dsDatosTaxes.Tables(0).Select(expression)

    '                        If foundRows.Length > 0 Then
    '                            intTaxID = foundRows(0)("Id")
    '                            strTaxName = foundRows(0)("Name")
    '                        Else
    '                            intTaxID = 0
    '                            strTaxName = ""
    '                        End If
    '                        'GetTaxIdName(tax.Code, intTaxID, strTaxName)
    '                        ' if tax dont exist in DB, Tax = ZZ o ZZI 
    '                        If intTaxID = 0 Then
    '                            dblSumOtherTaxes = dblSumOtherTaxes + tax.Amount
    '                            GoTo siguiente
    '                        End If
    '                        intCountTax = intCountTax + 1
    '                        dsNewRow = dsInvoicePerform.Tables("FileTaxes").NewRow
    '                        dsNewRow("Id") = intCountTax
    '                        dsNewRow("TaxCode") = tax.Code
    '                        dsNewRow("TaxDesc") = strTaxName
    '                        dsNewRow("Value") = tax.Amount
    '                        dsNewRow("FileDetailsId") = intCountTicket
    '                        dsNewRow("Element") = intCountTicket
    '                        dsNewRow("Base") = tax.Base
    '                        dblSumTaxes = dblSumTaxes + tax.Amount
    '                        dsInvoicePerform.Tables("FileTaxes").Rows.Add(dsNewRow)
    'siguiente:
    '                    Next
    '                Else
    '                    dblIsInternational = IsInternationalFlight(listOfFlight)
    '                    If dblIsInternational Then
    '                        intProductId = 4
    '                        intSubproductId = 12
    '                    Else
    '                        intProductId = 3
    '                        intSubproductId = 3
    '                    End If
    '                End If


    '                'dblIsInternational = IsInternationalFlight(listOfFlight)
    '                'If dblIsInternational Then
    '                '    intProductId = 4
    '                '    intSubproductId = 12
    '                'Else
    '                '    intProductId = 3
    '                '    intSubproductId = 3
    '                'End If

    '                If dblSumOtherTaxes > 0 Then
    '                    intCountTax = intCountTax + 1
    '                    If dblIsInternational = True Then strOtherTaxesCode = "ZZI" Else strOtherTaxesCode = "ZZ"


    '                    expression = "AmadeusCode='" & strOtherTaxesCode & "'"
    '                    foundRows1 = dsDatosTaxes.Tables(0).Select(expression)

    '                    If foundRows1.Length > 0 Then
    '                        intTaxID = foundRows1(0)("Id")
    '                        strTaxName = foundRows1(0)("Name")
    '                    Else
    '                        intTaxID = 0
    '                        strTaxName = ""
    '                    End If



    '                    'GetTaxIdName(strOtherTaxesCode, intTaxID, strTaxName)
    '                    If intTaxID = 0 Then
    '                        mBlnError = True
    '                        MsgBox("No existe el impuesto con código IATA ZZ, valide la configuración " & vbNewLine & "No se puede descargar el PNR")
    '                        dsInvoicePerform = Nothing
    '                        Return dsInvoicePerform
    '                    End If
    '                    dsNewRow = dsInvoicePerform.Tables("FileTaxes").NewRow
    '                    dsNewRow("Id") = intCountTax
    '                    dsNewRow("TaxCode") = strOtherTaxesCode
    '                    dsNewRow("TaxDesc") = strTaxName
    '                    dsNewRow("Value") = dblSumOtherTaxes
    '                    dsNewRow("FileDetailsId") = intCountTicket
    '                    dsNewRow("Element") = intCountTicket
    '                    dsNewRow("Base") = tickets.FareElements.Fare.Amount
    '                    dblSumTaxes = dblSumTaxes + dblSumOtherTaxes
    '                    dsInvoicePerform.Tables("FileTaxes").Rows.Add(dsNewRow)
    '                End If


    '                'table filedetails  
    '                dsNewRow = dsInvoicePerform.Tables("FileDetails").NewRow
    '                dsNewRow("Id") = intCountTicket
    '                dsNewRow("ProductId") = intProductId
    '                dsNewRow("FareWithTaxes") = tickets.FareElements.Fare.Amount + dblSumTaxes
    '                dsNewRow("Fare") = tickets.FareElements.Fare.Amount
    '                dsNewRow("AmadeusValidationValue") = tickets.TicketElement.SerieNumber.ToString + "-" + tickets.TicketElement.TicketNumber.ToString
    '                dsNewRow("FileId") = 1
    '                dsNewRow("TMR") = 1  ' TMR se deja en uno
    '                dsNewRow("PaxFirstName") = passenger.NameElements.FirstName
    '                dsNewRow("PaxLastName") = passenger.NameElements.LastName
    '                dsNewRow("PaxType") = passenger.NameElements.PaxType
    '                'dsNewRow("CEmyId") = 1 'se deja en null
    '                'dsNewRow("CReasonCodeId") = 1 'se deja en null
    '                'dsNewRow("CCostCenterId") = 1  'se deja en null
    '                dsNewRow("ProductStateId") = 2 '1 'id facturado
    '                dsNewRow("DestinationID") = DestinationId 'falta ID del destino
    '                dsNewRow("Element") = intCountTicket
    '                GetSupplierIdName(strSupplierAcronym, intSupplierID, strSupplierName)
    '                If intSupplierID = 0 Then
    '                    'mBlnError = True
    '                    MsgBox("No existe proveedor con acrónimo " & strSupplierAcronym & vbNewLine & "No se puede descargar el PNR")
    '                    dsInvoicePerform = Nothing
    '                    Return dsInvoicePerform

    '                Else
    '                    LoadSubProductBySupplier(intSupplierID)

    '                    If Not dsSubproductBySupplier Is Nothing Then
    '                        dr = dsSubproductBySupplier.Tables(0).Select("SubProductID='" & intSubproductId & "'")
    '                        If dr.GetLength(0) = 0 Then

    '                            mBlnError = True
    '                            MsgBox("Proveedor " & strSupplierName & " no se encuentra asociado al subproducto." & vbNewLine & "No se puede descargar el PNR")
    '                            dsInvoicePerform = Nothing
    '                            Return dsInvoicePerform
    '                        End If
    '                    Else
    '                        mBlnError = True
    '                        MsgBox("Proveedor no tiene asociado subproductos" & vbNewLine & "No se puede descargar el PNR")
    '                        dsInvoicePerform = Nothing
    '                        Return dsInvoicePerform
    '                    End If
    '                End If


    '                dsNewRow("SupplierId") = intSupplierID  ' supplier por acronimo si no existe no crea y muestra error
    '                dsNewRow("SupplierName") = strSupplierName

    '                dsNewRow("ServiceSupplierID") = intSupplierID
    '                dsNewRow("ServiceSupplierName") = strSupplierName


    '                dsNewRow("Facturar") = True '?????
    '                dsNewRow("ReasonCodeDesc") = "-"
    '                dsNewRow("CostCenterDesc") = "-" '????
    '                dsNewRow("EmployeeIDDesc") = "-" '????
    '                dsNewRow("ReferenceValue") = 1 'se deja en null
    '                dsNewRow("ReferenceDate") = Now 'se deja en null
    '                dsNewRow("PaymentModified") = False
    '                'dsNewRow("SegmentAssociations") = "" '?????
    '                dsNewRow("ForeignFare") = (tickets.FareElements.Fare.Amount + dblSumTaxes) / 1 'tabla transicion
    '                'dsNewRow("TourCode") = "" 'se deja en null
    '                'dsNewRow("CommisionCodeId") = 1 '????
    '                'dsNewRow("CommisionCode") = "" '????
    '                dsInvoicePerform.Tables("FileDetails").Rows.Add(dsNewRow)

    '                'tabla Payments
    '                For Each payment As BOS_WS_Integration.Payment In tickets.FareElements.Payments
    '                    intCountPayment = intCountPayment + 1
    '                    dsNewRow = dsInvoicePerform.Tables("Payments").NewRow
    '                    dsNewRow("Id") = intCountPayment
    '                    dsNewRow("FileDetailId") = intCountTicket
    '                    dr = dsPaymentMethods.Tables(0).Select("Code='" & payment.PaymentMethod & "'")
    '                    If dr.GetLength(0) > 0 Then
    '                        dsNewRow("PaymentMethodId") = dr(0).Item("Id")
    '                        dsNewRow("PaymentMethodDesc") = dr(0).Item("Name")
    '                    End If
    '                    dsNewRow("Value") = payment.Amount
    '                    dsNewRow("CardId") = loadPaymentCardsFromCustomer(Me.CustomerID, payment.CreditCardNumber, payment.Franchise) 'si no existe se crea y retorna el id
    '                    dsNewRow("VoucherNumber") = payment.Authorization ' payment.Voucher
    '                    dsNewRow("Element") = intCountTicket
    '                    'dsNewRow("Authorization") = payment.Authorization
    '                    dsNewRow("CreditCardNumber") = payment.CreditCardNumber
    '                    dsInvoicePerform.Tables("Payments").Rows.Add(dsNewRow)
    '                Next

    '                'tabla checkedTicket
    '                strTktRevisado = ""
    '                If tickets.FareElements.CheckedTickets.Count > 0 Then
    '                    dblIsChecked = True
    '                    For Each checkedTicket As BOS_WS_Integration.CheckedTicket In tickets.FareElements.CheckedTickets
    '                        intCountPayment = intCountPayment + 1
    '                        dsNewRow = dsInvoicePerform.Tables("SecondTicket").NewRow
    '                        dsNewRow("FileDetailId") = intCountTicket
    '                        dsNewRow("TicketNumber") = checkedTicket.SerieNumber & "-" & checkedTicket.TicketNumber
    '                        If strTktRevisado = "" Then
    '                            strTktRevisado = checkedTicket.SerieNumber & "-" & checkedTicket.TicketNumber
    '                        Else
    '                            strTktRevisado = strTktRevisado & " / " & checkedTicket.SerieNumber & "-" & checkedTicket.TicketNumber
    '                        End If
    '                        dsNewRow("TicketValue") = checkedTicket.TicketValue
    '                        dsNewRow("CouponNumber") = checkedTicket.CouponNumber
    '                        dsNewRow("Element") = intCountTicket
    '                        dsInvoicePerform.Tables("SecondTicket").Rows.Add(dsNewRow)
    '                    Next
    '                ElseIf tickets.TicketElement.IsConjunted = True Then
    '                    dsNewRow = dsInvoicePerform.Tables("SecondTicket").NewRow
    '                    dsNewRow("FileDetailId") = intCountTicket
    '                    dsNewRow("TicketNumber") = tickets.TicketElement.TktConjunted
    '                    dsNewRow("TicketValue") = 0
    '                    dsNewRow("CouponNumber") = 0
    '                    dsNewRow("Element") = intCountTicket
    '                    dsInvoicePerform.Tables("SecondTicket").Rows.Add(dsNewRow)
    '                End If

    '                'tabla Ticket
    '                dsNewRow = dsInvoicePerform.Tables("Ticket").NewRow
    '                dsNewRow("Id") = intCountTicket
    '                dsNewRow("FileDetailId") = intCountTicket
    '                dsNewRow("SupplierId") = intSupplierID
    '                dsNewRow("SerieNumber") = tickets.TicketElement.SerieNumber
    '                dsNewRow("TicketNumber") = tickets.TicketElement.TicketNumber
    '                dsNewRow("IsConjunted") = tickets.TicketElement.IsConjunted
    '                dsNewRow("IsChecked") = dblIsChecked
    '                dsNewRow("IsElectronic") = True
    '                dsNewRow("Element") = intCountTicket
    '                'dsNewRow("DateIssueTicket") = DateTime.ParseExact(tickets.TicketElement.IssueDate, "dd/MM/yyyy hh:mm:ss", CultureInfo.CurrentCulture)

    '                If tickets.TicketElement.IsConjunted = True Then
    '                    dsNewRow("SecondTicket") = tickets.TicketElement.TktConjunted
    '                ElseIf dblIsChecked = True Then
    '                    dsNewRow("SecondTicket") = strTktRevisado
    '                End If
    '                dsNewRow("StockSpecialId") = 0
    '                dr = dsTravelAgyBranches.Tables(0).Select("Id='" & AgencyBranchId & "'")
    '                If dr.GetLength(0) > 0 Then
    '                    dsNewRow("IataCode") = dr(0).Item("IataCode")
    '                End If
    '                dsNewRow("CouponNumber") = 1 ' de checkd ticket
    '                dsInvoicePerform.Tables("Ticket").Rows.Add(dsNewRow)

    '            Next
    '        Next

    '        Return dsInvoicePerform

    '    End Function

#End Region


#End Region

#Region "DATABASE"

    Private Overloads Function AddParameterDir(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType, ByVal Direction As Data.ParameterDirection)
        Dim oParam As New SqlClient.SqlParameter(Name, Value)
        oParam.DbType = Type
        oParam.Direction = Direction
        oParams.Add(oParam)

    End Function
    Private Function AddOParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
        Dim oParam As New SqlClient.SqlParameter(Name, Value)
        oParam.DbType = Type
        oParams.Add(oParam)
    End Function

    Private Function AddTxParameter(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
        oParams.Add(oParam)

    End Function
    Private Function AddTxParameterDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String,
              ByVal Pres As Byte, ByVal Scale As Byte)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
        oParam.Precision = Pres
        oParam.Scale = Scale
        oParams.Add(oParam)

    End Function

    Private Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal Direction As Data.ParameterDirection)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Value = Value
        oParam.Direction = Direction
        oParams.Add(oParam)

    End Function




    Public Property DBError() As String Implements IDatabase.DBError
        Get
            Return mstrDBError
        End Get
        Set(ByVal Value As String)
            mstrDBError = Value

        End Set
    End Property

    Public Property DBErrorId() As Integer Implements IDatabase.DBErrorId
        Get
            Return mIntDBErrorId
        End Get
        Set(ByVal Value As Integer)
            mIntDBErrorId = Value

        End Set
    End Property

    Public Property UdlFileName() As String Implements IDatabase.UdlFileName
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value As String)
            mstrUdlFileName = Value
        End Set
    End Property

    Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection, ByVal Size As Integer)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, Size)
        oParam.Value = Value
        oParam.Direction = Direction
        oParams.Add(oParam)
    End Function
#End Region

    Public Sub AddParameter(ByVal Name As String, ByVal Type As System.Data.DbType, ByVal Value As Object, ByVal Direction As System.Data.ParameterDirection) Implements IDatabase.AddParameter

    End Sub
End Class
' END CLASS DEFINITION clsFile
