' Static Model
Imports System.Configuration
Imports System.Linq
Imports System.Xml
Imports AmadeusLATAM.MBO.Model
Imports DB_Component_V2
Imports DB_Component_V2.DataBaseCompV2
Imports IntegraElectronicBilling
Imports IntegraServices.Mercado
Imports IntegraUtil
Imports WebServiceSupplierEB

Public Class clsInvoice
    Implements IDatabase

#Region "MemberVariables"
    Private mdatExpirationDate As Date
    Private mstrNumber As String
    Private mstrprefix As String
    Private mdatInvoiceDate As Date
    Private mintCustomerId As Integer
    Private mintCoinID As Integer
    Private mstrCoinDescription As String
    Private mintFileID As Integer
    Private mintStateId As Integer
    Private mstrUdlFileName As String
    Private mstrDBError As String
    Private mintDBErrorId As Integer
    Private objParameters As Collection
    Private mintTravelAgencyBranchId As Integer
    Private mintFileDetails() As Integer
    Private oParams As Collection
    Private mIntAgentID As Integer
    Private mintSalesManID As Integer
    Private mstrObservations As String
    Private mstrCoinID As String
    Private mintId As Integer
    Private mintThirdPartyId As Integer
    Private mdecTotalValue As Decimal
    Private mintThirdParyTypeId As Integer
    Private mBlnBillCompleteFile As Boolean
    Private moFile As Object
    Private mIntSalesTypeId As Integer
    Private mIntDestinationId As Integer
    Private mdtAppliedDeposits As DataTable
    'manuel
    Private mintSummarized As Byte = 0
    Private mstrNotenumber As String
    Private mstrServiceOrder As String
    Private intManual As Integer
    Private mintBUID As Integer

    Private _phase As Integer
    Private _accountDocumentId As Integer
    Private _ContingencyValue As Integer
#End Region

    Const HEADER As Integer = 0
    Const DETAILS As Integer = 1
    Dim mdtDetails As DataTable
    Dim gintDecimalPrecision As Integer
    Private mstrSerie As String
    Private mstrNumeroInicial As String
    Private mstrNumeroFinal As String
    Private mintIataNew As Integer
    Private strEstacion As String
    Private gintActiveFuncionalityLog As Integer
    Private mFacturaaTrazar As String
    Private mFechaActual As String
    Private strUsuario As String
    Private api As AmadeusApi.clsAmadeusApi
    Private haveConsecutive As Int16 = 1
    'CJaramillo [EB]
    Private objNote As Billing.clsNote
    Private Cufe As String
    Private clearCufePhase2 As String = ""


#Region "PROPERTIES"

    Public Property BUID() As Integer
        Get
            Return mintBUID
        End Get
        Set(ByVal Value As Integer)
            mintBUID = Value
        End Set
    End Property


    Public Property Usuario() As String
        Get
            Return strUsuario
        End Get
        Set(ByVal Value As String)
            strUsuario = Value
        End Set
    End Property


    Public Property FechaActual() As String
        Get
            Return mFechaActual
        End Get
        Set(ByVal Value As String)
            mFechaActual = Value
        End Set
    End Property
    Public Property Estacion() As String
        Get
            Return strEstacion
        End Get
        Set(ByVal Value As String)
            strEstacion = Value
        End Set
    End Property
    Public Property FacturaaTrazar() As String
        Get
            Return mFacturaaTrazar
        End Get
        Set(ByVal Value As String)
            mFacturaaTrazar = Value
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
    Public Property ActiveFuncionalityLog() As Integer
        Get
            Return gintActiveFuncionalityLog
        End Get
        Set(ByVal Value As Integer)
            gintActiveFuncionalityLog = Value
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
    'manuel
    Public Property Summarized() As Byte
        Get
            Return mintSummarized
        End Get
        Set(ByVal Value As Byte)
            mintSummarized = Value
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
    Public Property Number() As String
        Get
            Return mstrNumber
        End Get
        Set(ByVal Value As String)
            mstrNumber = Value
        End Set
    End Property

    Public Property ExpirationDate() As Date
        Get
            Return mdatExpirationDate
        End Get
        Set(ByVal Value As Date)
            mdatExpirationDate = Value
        End Set
    End Property
    Public Property InvoiceDate() As Date
        Get
            Return mdatInvoiceDate
        End Get
        Set(ByVal Value As Date)
            mdatInvoiceDate = Value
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
    Public Property CoinIATACode() As String
        Get
            Return mstrCoinID
        End Get
        Set(ByVal Value As String)
            mstrCoinID = Value
        End Set
    End Property
    Public Property StateID() As Integer
        Get
            Return mintStateId
        End Get
        Set(ByVal Value As Integer)
            mintStateId = Value
        End Set
    End Property
    Public Property FileID() As Integer
        Get
            Return mintFileID
        End Get
        Set(ByVal Value As Integer)
            mintFileID = Value
        End Set
    End Property
    Public Property File() As Object
        Get
            Return moFile
        End Get
        Set(ByVal Value As Object)
            moFile = Value
        End Set
    End Property
    Public Property FileDetails() As Object
        Get
            Return mintFileDetails
        End Get
        Set(ByVal Value As Object)
            mintFileDetails = Value
        End Set

    End Property

    Public Property ThirdParyId() As Integer
        Get
            Return mintThirdPartyId
        End Get
        Set(ByVal Value As Integer)
            mintThirdPartyId = Value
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
    Public Property ThirdParyTypeId() As Integer
        Get
            Return mintThirdParyTypeId
        End Get
        Set(ByVal Value As Integer)
            mintThirdParyTypeId = Value
        End Set
    End Property
    Public Property TotalFare() As Double
        Get
            Return TotalFare
        End Get
        Set(ByVal Value As Double)
            TotalFare = Value
        End Set
    End Property
    Public Property TotalValue() As Decimal
        Get
            Return mdecTotalValue
        End Get
        Set(ByVal Value As Decimal)
            mdecTotalValue = Value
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
            Return mIntAgentID
        End Get
        Set(ByVal Value As Integer)
            mIntAgentID = Value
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

    Public Property Serie() As String
        Get
            Return mstrSerie
        End Get
        Set(ByVal Value As String)
            mstrSerie = Value
        End Set
    End Property

    Public Property NumeroFinal() As String
        Get
            Return mstrNumeroFinal
        End Get
        Set(ByVal Value As String)
            mstrNumeroFinal = Value
        End Set
    End Property

    Public Property NumeroInicial() As String
        Get
            Return mstrNumeroInicial
        End Get
        Set(ByVal Value As String)
            mstrNumeroInicial = Value
        End Set
    End Property

    Public Property IataNew() As Integer
        Get
            Return mintIataNew
        End Get
        Set(ByVal Value As Integer)
            mintIataNew = Value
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

    Public Property NoteCancel() As Billing.clsNote
        Get
            Return objNote
        End Get
        Set(ByVal value As Billing.clsNote)
            objNote = value
        End Set
    End Property
#End Region

#Region "Database"
    Public Property UdlFileName() As String Implements IDatabase.UdlFileName
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value As String)
            mstrUdlFileName = Value
        End Set
    End Property
    Public Property DBErrorId() As Integer Implements IDatabase.DBErrorId
        Get
            Return mintDBErrorId
        End Get
        Set(ByVal Value As Integer)
            mintDBErrorId = Value
        End Set
    End Property
    Public Property DBError() As String Implements IDatabase.DBError
        Get
            Return mstrDBError
        End Get
        Set(ByVal Value As String)
            mstrDBError = Value
        End Set
    End Property
    Public Sub AddParameter(ByVal Name As String, ByVal Type As System.Data.DbType, ByVal Value As Object, ByVal Direction As System.Data.ParameterDirection) Implements IDatabase.AddParameter
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
    End Sub
    Private Function AddOParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
        Dim oParam As New SqlClient.SqlParameter(Name, Value)
        oParam.DbType = Type
        oParams.Add(oParam)
    End Function
    Private Function AddTxParameter(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
        If (Type = SqlDbType.Decimal) Then
            oParam.Precision = CType(18, Byte)
            oParam.Scale = CType(4, Byte)
        End If
        oParams.Add(oParam)
    End Function
    Private Function AddTxParameterSptx(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As Object, ByVal size As Integer, ByVal Direction As Data.ParameterDirection)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Value = Value
        oParam.Direction = Direction
        oParams.Add(oParam)

    End Function
    Private Function AddTxParameterSpDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer,
                         ByVal Value As Object, ByVal Pres As Byte, ByVal Scale As Byte)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Precision = Pres
        oParam.Scale = Scale
        oParam.Value = Value
        oParams.Add(oParam)

    End Function


#End Region

    Public Function SaveCambioIata(ByVal CreatorUser As String) As Boolean
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim oLog As LogAuditoria.clsLog
        Dim intIata As Integer

        objParameters = New Collection



        AddParameter("@strSerie", DbType.String, Me.Serie, ParameterDirection.Input)
        AddParameter("@strNumeroInicial", DbType.String, Me.NumeroInicial, ParameterDirection.Input)
        AddParameter("@strNumeroFinal", DbType.String, Me.NumeroFinal, ParameterDirection.Input)
        AddParameter("@intIataNew", DbType.Int32, Me.IataNew, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveModifyIataByTicket"

        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then
            oLog = New LogAuditoria.clsLog
            oLog.UdlFileName = mstrUdlFileName
            oLog.DocumentValue = Me.Serie + Me.NumeroInicial + Me.NumeroFinal
            oLog.TypeCode = 175
            oLog.User = CreatorUser
            oLog.Save()

            Return True
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return False
        End If
    End Function


    'Private Sub SaveTransaction_log(ByVal Funcionality As String,
    '                             ByVal ProcessName As String,
    '                             ByVal StoreAssociated As String,
    '                             ByVal DateProcess As String,
    '                             ByVal TimeStarProcess As String,
    '                             ByVal TimeStarStoreAssociated As String,
    '                             ByVal TimeEndProcess As String,
    '                             ByVal TimeEndStoreAssociated As String,
    '                             ByVal UserName As String,
    '                             ByVal Error1 As String,
    '                             ByVal DocumentNumber As String)
    '    Dim oclsFile As New Billing.clsFile
    '    oclsFile.UdlFileName = Me.UdlFileName
    '    oclsFile.SaveTransactionLog(Funcionality, ProcessName, StoreAssociated, DateProcess, TimeStarProcess, TimeStarStoreAssociated, TimeEndProcess, TimeEndStoreAssociated, UserName, Error1, DocumentNumber)
    '    oclsFile = Nothing
    'End Sub
    Public Function Save(ByVal CreatorUser As String) As Boolean

        Dim drDetail As DataRow
        Dim oLog As LogAuditoria.clsLog
        Const NEWINVOICE As Integer = 3
        Const NEWRC_AUT As Integer = 215 'Crear recibo de caja automatico
        Dim electronicBilling As Boolean = True
        'CJaramillo 13/02/2019 Se valida si la factura elecctronica se encuentra habilitada
        If Integra_Base.GlobalVars.MblnhandledEB Then
            electronicBilling = True
        Else
            electronicBilling = False

        End If
        ' A traves de este metodo se almacena la factura y sus detalles, 
        'adicionalmente se afectan los movimientos, saldo de cartera y 
        'Stock de tiquetes y se contabiliza factura e impuestos
        ' 
        ' sp_ins_Invoice
        ' sp_ins_upd_InvoiceDetail
        ' sp_ins_Movement
        ' sp_ins_upd_Balance
        ' sp_upd_Stock
        ' sp_upd_Accounting
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim mdsInvoiceDetail As New DataSet
        CreateDsInvoiceDetail(mdsInvoiceDetail)
        Dim colDetailParam As Collection
        Dim ds As DataSet
        Dim oLogDesposit As LogAuditoria.clsLog
        Dim LogDocument As String
        Dim strNumeroRecibo As String

        Me.Usuario = CreatorUser

        Dim colparam As Collection
        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        'CJaramillo 13/02/2019 Se especifica si es o no una factura electronica
        colparam = CreateInvoiceParam(electronicBilling)
        colDetailParam = CreateInvoiceDetailParams()
        odb.SPName = "sp_ins_Invoice"
        If odb.OpenCx_Tx() Then
            odb.BeginTrans()
            Try
                'Step 1
                odb.ExecuteSP_Tx(colparam, False) ' Almaceno encabezado de factura
                Me.Id = colparam(1).value
                Me.Number = colparam(2).value
                'Step 2
                'Guardar Saldo     Guardar Movimiento
                odb.SPName = "SP_INS_FIRST_BAL_MOV_FROMINVOICE"
                odb.ExecuteSP_Tx(CreateBalanceParamsAndDs, False)    ' Almaceno  Saldo Movimiento

                If Not Me.File.BillComplete Then

                    odb.InsertParameters = colDetailParam 'parametros del sp de insercion del detalle de factura
                    odb.InsertSpName_Tx = "SP_INS_INVOICEDETAIL"
                    For Each drDetail In mdsInvoiceDetail.Tables(0).Rows
                        drDetail.Item("InvoiceId") = Me.Id
                    Next
                    'Step 3
                    'odb.UpdateDs(mdsInvoiceDetail.Tables(0), False) 'Guardo Detalle

                    'RG: Cambio para insertar por cada detalle 
                    Dim InvoiceDetailDR As DataRow
                    For Each InvoiceDetailDR In mdsInvoiceDetail.Tables(0).Rows
                        odb.SPName = "SP_INS_INVOICEDETAIL"
                        colDetailParam = CreateInvoiceDetailParamsTx(InvoiceDetailDR(0), InvoiceDetailDR(1))
                        odb.ExecuteSP_Tx(colDetailParam, False)
                    Next

                End If

                'Step 4
                odb.SPName = "SP_UPD_STOCK_FROMINVOICE"
                odb.ExecuteSP_Tx(CreateStockParam, False)
                If oParams.Item(2).value = 1 Then 'Tkt no en contrado en Stock
                    Throw New Exception("Tiquete no se encontro en el Stock")
                End If
                'Step 5
                odb.SPName = "SP_INS_COUNT_MOV_FROMINVOICE"
                odb.ExecuteSP_Tx(CreateAccountingParam, False) ' Contabilizo factura
                'Step 6

                odb.SPName = "SP_INS_MONEYBOXRECEIPT_FROMINVOICE"
                odb.ExecuteSP_Tx(CreateMoneyBoxParam, False) ' Almaceno Recibo de Caja 


                If Not IsDBNull(oParams.Item(2).value) Then   'Tkt no en contrado en Stock
                    oLog = New LogAuditoria.clsLog
                    oLog.UdlFileName = mstrUdlFileName
                    oLog.DocumentValue = oParams.Item(2).value
                    oLog.TypeCode = NEWRC_AUT
                    oLog.User = CreatorUser
                    oLog.Save()
                End If

                ' en el caso que tenga pagos (Encabezado y Detalles)

                'Step 7
                If Not IsNothing(mdtAppliedDeposits) Then


                    Dim blnUpdate As Boolean = True
                    odb.InsertParameters = CreateDepositsParams()
                    'parametros del sp de Aplicar Depositos
                    odb.InsertSpName_Tx = "SP_UPD_INS_DEPOSITS"

                    For Each drDetail In mdtAppliedDeposits.Rows
                        If Not IsNothing(drDetail.Item("Document")) Then
                            If drDetail.Item("Document").ToString.Contains("-") Then
                                strNumeroRecibo = Mid(drDetail.Item("Document"), 1, InStr(drDetail.Item("Document"), "-", CompareMethod.Text) - 1)
                                If LogDocument = "" Then
                                    LogDocument = Me.Number & "\" & strNumeroRecibo
                                Else
                                    LogDocument = LogDocument & "," & strNumeroRecibo
                                End If
                                drDetail.Item("Document") = Me.Id
                            Else
                                blnUpdate = False
                            End If

                        Else
                            blnUpdate = False

                        End If
                    Next
                    If blnUpdate Then
                        odb.UpdateDs(mdtAppliedDeposits, False) 'Actualizo saldo de Depositos
                    End If
                End If

                ' insertamos nuevo step para comisionesn  MANUEL


                odb.SPName = "sp_InsertaComision"
                odb.ExecuteSP_Tx(CreateComision, False)


                'Step 8
                If Len(LogDocument) > 0 Then
                    oLogDesposit = New LogAuditoria.clsLog
                    oLogDesposit.UdlFileName = mstrUdlFileName
                    oLogDesposit.DocumentValue = LogDocument
                    oLogDesposit.TypeCode = 180
                    oLogDesposit.User = CreatorUser
                    oLogDesposit.Save()
                End If

                oLog = New LogAuditoria.clsLog
                oLog.UdlFileName = mstrUdlFileName
                oLog.DocumentValue = Me.Number
                oLog.TypeCode = NEWINVOICE
                oLog.User = CreatorUser
                oLog.Save()
                'Si es alkosto de entrar por generateDummyCufe, si es por mercado  generateXMLInvoice [-Pendiente-EBSolucionado] - Modificar los demas llamados 
                'CJaramillo 13/02/2019 Se valida si la factura elecctronica se encuentra habilitada

                If electronicBilling Then
                    Dim cufe As String = ""
                    Dim alkosto As Boolean = False
                    If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                        If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                            alkosto = True
                        End If
                    End If
                    If Not GenerateCUFEV2(odb, alkosto, cufe, _ContingencyValue) Then
                        odb.RollBackTrans()
                        Return False
                    Else
                        If _ContingencyValue = 0 Or _ContingencyValue = 1 Then
                            Me.Cufe = cufe
                        End If
                        odb.CommmitTrans()
                        If _ContingencyValue = 2 Or _ContingencyValue = 4 Or _ContingencyValue = 3 Then
                            InsertFEerror(Me.AccountDocumentId, Me.Number, Me.InvoiceDate, "", _ContingencyValue, Me.Id)
                        End If

                        Try
                            If _ContingencyValue = 0 Or _ContingencyValue = 1 Then
                                generateQrImage(Me.Id, Me.Cufe, alkosto)
                                If alkosto AndAlso _phase = 2 Then
                                    SendXMLFactura()
                                End If
                            End If

                        Catch ex As Exception
                            MsgBox("Error generando QR: " & ex.Message)
                        End Try
                    End If
                Else
                    odb.CommmitTrans()
                End If

                'Dim cufe As String = ""
                'Dim alkosto As Boolean = False
                'If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                '    If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                '        alkosto = True
                '    End If
                'End If
                'If Not GenerateCUFEV2(odb, alkosto, cufe) Then
                '    odb.RollBackTrans()
                '    Return False
                'Else
                '    Me.Cufe = cufe
                '    odb.CommmitTrans()
                '    Try
                '        generateQrImage(Me.Id, Me.Cufe)
                '    Catch ex As Exception
                '        MsgBox("Error generando QR: " & ex.Message)
                '    End Try
                'End If



                'If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                '    If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                '        If generateDummyCufe() Then
                '            odb.CommmitTrans()
                '            'CJaramillo Se envia el numero de la factura
                '            generateCufeQr(Me.Id, Me.Number)
                '        Else
                '            odb.RollBackTrans()
                '            Return False
                '        End If
                '    Else
                '        odb.CommmitTrans()
                '        generateXMLInvoice()
                '    End If
                'Else
                '    odb.CommmitTrans()
                '    generateXMLInvoice()
                'End If

                'odb.CommmitTrans()
                'generateXMLInvoice()
                'If generateDummyCufe() Then
                '    odb.CommmitTrans()
                '    generateCufeQr()
                'Else
                '    odb.RollBackTrans()
                '    Return False
                'End If

            Catch ex As Exception
                odb.RollBackTrans()
                'MsgBox(ex.InnerException)
                'MsgBox(If(IsNothing(ex.InnerException), "Error guardando factura", ex.InnerException.ToString()))
                MsgBox(ex.Message.ToString())

                If odb.ErrorNumber = 5 Then
                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, odb.ErrorDescription, ex.Source.ToString)
                    Throw New Exception("Imposible Guardar Factura" & vbNewLine & odb.ErrorDescription)  '& ex.Message
                Else
                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, odb.ErrorDescription, ex.Source.ToString)
                    Throw New Exception("Imposible Guardar Factura" & vbNewLine)   '& ex.Message
                End If

                'Me.ErrorDescription = ex.Message
                'Me.ErrorID = enError.SaveFile
            Finally
                odb.CloseCx_Tx()
                odb = Nothing
            End Try

        Else
            Return False
        End If

        Return True
    End Function



    Private Sub InsertFEerror(ByVal _AccID As Integer,
                              ByVal _DocNumber As String,
                              ByVal _DocDate As DateTime,
                              ByVal _Desc As String,
                              ByVal _Contingency As Integer,
                              ByVal _InvoiceID As Integer)
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Try
            objParameters = New Collection
            AddParameter("@Accid", DbType.Int32, _AccID, ParameterDirection.Input)
            AddParameter("@DocNumber", DbType.String, _DocNumber, ParameterDirection.Input)
            AddParameter("@DocDate", DbType.DateTime, _DocDate, ParameterDirection.Input)
            AddParameter("@Descr", DbType.String, _Desc, ParameterDirection.Input)
            AddParameter("@Contingency", DbType.Int32, _Contingency, ParameterDirection.Input)
            AddParameter("@Invoiceid", DbType.Int32, _InvoiceID, ParameterDirection.Input)

            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_Insert_FEDocForward"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            odb.ExecuteSP(objParameters)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub SendXMLFactura()
        Try
            Dim modelInv As New ModelInvoice()
            modelInv.Invoiceid = Me.Id.ToString()
            modelInv.InvoiceNumber = Me.Number


            modelInv.setModel(_phase, _ContingencyValue)
            modelInv.updateProcessWS()
            modelInv.callWs(_phase, Me.AccountDocumentId, Me.Number, Me.InvoiceDate.ToString())


        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try



    End Sub

    'Public Function ValidateEnabledElectronicBilling() As Boolean
    '    Try
    '        Dim supplier As Integer = 0
    '        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
    '        objParameters = New Collection
    '        odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    '        odb.SPName = "FE_GetEnabledElectronicBilling"
    '        odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    '        AddParameter("@EnabledEB", DbType.Boolean, 0, ParameterDirection.InputOutput)
    '        odb.ExecuteSP(objParameters)
    '        Return Convert.ToBoolean(objParameters(1).value)
    '    Catch ex As Exception
    '        'MsgBox(ex.Message)
    '        Throw ex
    '        'Return False
    '    End Try
    'End Function

    Private Sub generateXMLInvoice()
        'Me.Id
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsElectronicInvoiceInfo As DataSet
        'Dim generateXML As New ElectronicBillingXML
        'Se instancia la clase patra la validacion del mercado
        Dim generateXML As New ElectronicBillingXMLMercado
        Dim document As XmlDocument
        Try
            objParameters = New Collection
            AddParameter("@idinvoice", DbType.Int32, Me.Id, ParameterDirection.Input)


            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "FE_loadInfoInvoiceXML"
            objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then
                dsElectronicInvoiceInfo = objDatabase.Dataset
                objDatabase = Nothing
                document = generateXML.ObtenerXML("Amadeus_AITM_FE", "aitm_fe", "http://www.w3.org/2001/Amadeus_AITM_FE", dsElectronicInvoiceInfo)
                saveXML(document.InnerXml)
            Else
                Me.DBError = objDatabase.ErrorDescription
                Me.DBErrorId = objDatabase.ErrorNumber

            End If

        Catch ex As Exception
            MsgBox(ex.InnerException)
            MsgBox(ex.Message.ToString())
        End Try
    End Sub

    Private Sub saveXML(xml As String)
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Try
            objParameters = New Collection
            AddParameter("@originid", DbType.Int32, 0, ParameterDirection.Input)
            AddParameter("@request", DbType.Xml, New SqlTypes.SqlXml(New XmlTextReader(xml, XmlNodeType.Document, Nothing)), ParameterDirection.Input)
            AddParameter("@response", DbType.Xml, String.Empty, ParameterDirection.Input)
            AddParameter("@daterequest", DbType.DateTime, DateTime.Now, ParameterDirection.Input)
            AddParameter("@state", DbType.Boolean, False, ParameterDirection.Input)
            AddParameter("@dateresponse", DbType.DateTime, DateTime.Now, ParameterDirection.Input)
            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_SaveLogWS"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            odb.ExecuteSP(objParameters)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Function generateDummyCufe() As Boolean
        'Dim getCufeDummy As New ClientWS
        Dim res As Boolean = False
        Try
            'getCufeDummy.CreateCUFEDummyWSTest()
            'getCufeDummy.DummyWSPetition()
            res = True
        Catch ex As Exception
            'MsgBox(ex.Message)
            'Throw ex
            res = True
        End Try
        Return res
    End Function

    Private Sub generateCufeQr()
        Dim CUFE As String
        Dim ClearCUFE As String
        ClearCUFE = Me.GeneraClearCUFE(Me.Id)
        CUFE = Me.GeneraCUFE(Me.Id) 'llamado 2
        Me.GeneraQR(Me.Id, CUFE, ClearCUFE) 'llamado 2
    End Sub


#Region "Cjaramillo Generacion CUFE Alkosto"
    ''' <summary>
    ''' Genera el CUFE de una factura teniendo en cuneta una transaccion
    ''' </summary>
    ''' <param name="odb"></param>
    ''' <returns></returns>
    Private Function GenerateCUFEV2(odb As clsDbOperation, ByVal alkosto As Boolean, ByRef cufe As String, ByVal ContingencyValue As Integer) As Boolean
        Try
            Dim dsSupplier As DataSet = New DataSet
            Dim svcService As SvcElectronicBilling

            cufe = ""
            'If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
            If alkosto Then
                If ContingencyValue = 0 Or ContingencyValue = 1 Then
                    If generateDummyCufe() Then

                        'CJaramillo [EB] Solo se confirma la transaccion al momento degenerar un CUFe
                        If GeneraCUFE(Me.Id, Me.Number, odb, cufe, ContingencyValue) Then
                            'odb.CommmitTrans()
                            'generateQr(Me.Id, cufe)
                            Return True
                        Else
                            'odb.RollBackTrans()
                            Return False
                        End If
                        'odb.CommmitTrans()
                        'CJaramillo Se envia el numero de la factura
                        'generateCufeQr(Me.Id, Me.Number)
                    Else
                        'odb.RollBackTrans()
                        Return False
                    End If
                Else
                    Return True
                End If
            Else
                If ContingencyValue = 1 Or ContingencyValue = 0 Then
                    If (establishConnection(svcService, dsSupplier)) Then
                        'odb.CommmitTrans()
                        'DefineSupplierEB(Me.Id, True)
                        'DefineSupplierEB(Me.Id, True, dsSupplier, svcService)
                        'createCufeQr(dsSupplier, svcService)
                        Dim message As String = ""

                        If generaCUFE(dsSupplier, svcService, odb, cufe, message) Then
                            Return True
                        Else
                            Dim exe As New IntegraExceptions.clsException
                            exe.SaveException(message.Split("/")(0), message.Split("/")(0), System.Reflection.MethodInfo.GetCurrentMethod.Name, "ClsInvoice", "ClsInvoice")
                            Return False
                        End If
                    Else
                        Dim exe As New IntegraExceptions.clsException
                        exe.SaveException("clsInvoice.establishConnection", "clsInvoice.establishConnection", System.Reflection.MethodInfo.GetCurrentMethod.Name, "ClsInvoice", "ClsInvoice")
                        'odb.RollBackTrans()
                        Return False
                    End If

                    'generateXMLInvoice()  
                End If

            End If
            'Else
            '    'odb.CommmitTrans()
            '    'DefineSupplierEB(Me.Id, True)
            '    'createCufeQr()
            '    'generateXMLInvoice()

            '    If (establishConnection(svcService, dsSupplier)) Then
            '        'odb.CommmitTrans()
            '        'DefineSupplierEB(Me.Id, True)
            '        'DefineSupplierEB(Me.Id, True, dsSupplier, svcService)
            '        'createCufeQr(dsSupplier, svcService)
            '        If generaCUFE(dsSupplier, svcService, odb, cufe) Then
            '            Return True
            '        Else
            '            Return False
            '        End If
            '    Else
            '        'odb.RollBackTrans()
            '        Return False
            '    End If
            'End If
            Return True
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    ''' <summary>
    ''' Genera el CUFE de una factura
    ''' </summary>
    ''' <param name="odb"></param>
    ''' <returns></returns>
    Private Function GenerateCUFE(odb As clsDbOperation)
        Try
            Dim dsSupplier As DataSet
            Dim svcService As SvcElectronicBilling
            If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                    If generateDummyCufe() Then
                        odb.CommmitTrans()
                        'CJaramillo Se envia el numero de la factura
                        generateCufeQr(Me.Id, Me.Number)
                    Else
                        odb.RollBackTrans()
                        Return False
                    End If
                Else
                    If (establishConnection(svcService, dsSupplier)) Then
                        odb.CommmitTrans()
                        'DefineSupplierEB(Me.Id, True)
                        'DefineSupplierEB(Me.Id, True, dsSupplier, svcService)
                        createCufeQr(dsSupplier, svcService)
                    Else
                        odb.RollBackTrans()
                        Return False
                    End If

                    'generateXMLInvoice()
                End If
            Else
                'odb.CommmitTrans()
                'DefineSupplierEB(Me.Id, True)
                'createCufeQr()
                'generateXMLInvoice()

                If (establishConnection(svcService, dsSupplier)) Then
                    odb.CommmitTrans()
                    'DefineSupplierEB(Me.Id, True)
                    'DefineSupplierEB(Me.Id, True, dsSupplier, svcService)
                    createCufeQr(dsSupplier, svcService)
                Else
                    odb.RollBackTrans()
                    Return False
                End If
            End If
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            'Throw ex
            Return False
        End Try
    End Function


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

    ''' <summary>
    ''' Define e identifica el proveedor a utilizar en la facturacion electronica
    ''' </summary>
    Private Sub DefineSupplierEB(ByVal documentId As Integer, ByVal invoice As Boolean)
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
    Private Sub DefineSupplierEB(ByVal documentId As Integer, ByVal invoice As Boolean, ByVal dsSupplier As DataSet, ByVal svcService As SvcElectronicBilling, odb As clsDbOperation)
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
    ''' Instacia el servicio del proveedor a utilizar. Metodo utilizado por el robot
    ''' </summary>
    ''' <param name="documentId"></param>
    ''' <param name="invoice"></param>
    ''' <param name="dsSupplier"></param>
    ''' <param name="svcService"></param>
    Private Sub DefineSupplierEB(ByVal documentId As Integer, ByVal invoice As Boolean, ByVal dsSupplier As DataSet, ByVal svcService As SvcElectronicBilling)
        Try
            Dim supplier As Integer = 0
            If Not dsSupplier Is Nothing Then
                If dsSupplier.Tables.Count > 0 Then
                    supplier = Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("FE_SupplierID"))
                    Select Case supplier
                        Case SupplierType.Alkosto
                            ElectronicBilling = New ElectronicBillingAlkosto()
                        Case SupplierType.Ptesa
                            ElectronicBilling = New ElectronicBillingMercado(svcService, documentId, invoice, dsSupplier.Tables(0))
                        Case SupplierType.Innapsis
                            ElectronicBilling = New ElectronicBillingMercadoInnapsis(svcService, documentId, invoice, dsSupplier.Tables(0))
                    End Select
                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub


    ''' <summary>
    ''' Genera el QR de una factura
    ''' </summary>
    ''' <param name="numberFactura"></param>
    Private Sub generateQrImage(ByVal idInvoice As Integer, ByVal cufe As String, ByVal alkosto As Boolean)
        Try
            Dim ClearCUFE As String
            If _phase = 2 And alkosto Then
                ClearCUFE = clearCufePhase2
            Else
                ClearCUFE = Me.GeneraClearCUFE(idInvoice)
            End If

            Me.GeneraQR(idInvoice, cufe, ClearCUFE)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    ''' <summary>
    ''' Se envia el numero de la factura para generar el CUFE de la factura
    ''' </summary>
    ''' <param name="numberFactura"></param>
    Private Sub generateCufeQr(ByVal idInvoice As Integer, ByVal numberInvoice As String)
        Try


            Dim CUFE As String
            Dim ClearCUFE As String
            ClearCUFE = Me.GeneraClearCUFE(idInvoice)
            CUFE = Me.GeneraCUFE(idInvoice, numberInvoice)
            Me.GeneraQR(Me.Id, CUFE, ClearCUFE)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    ''' <summary>
    ''' Genera Cufe y facturacion electronica, se tiene en cuenta el proveedor
    ''' </summary>
    ''' <param name="id"></param>
    ''' <param name="number"></param>
    ''' <param name="idProveedor"></param>
    Private Sub createCufeQr(ByVal dsSupplier As DataSet, ByVal svcService As SvcElectronicBilling)
        Try
            Dim CUFE As String
            Dim ClearCUFE As String
            DefineSupplierEB(Me.Id, True, dsSupplier, svcService)
            ClearCUFE = Me.GeneraClearCUFE(Me.Id)
            CUFE = ElectronicBilling.GenerateCUFEInvoice()
            'CUFE = Me.GeneraCUFE(idInvoice, numberInvoice, idProveedor, nameSpaceDoc, nameRoot, prefijo, nameSpaceRoot)
            Me.GeneraQR(Me.Id, CUFE, ClearCUFE)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Function generaCUFE(ByVal dsSupplier As DataSet, ByVal svcService As SvcElectronicBilling, odb As clsDbOperation, ByRef cufe As String, ByRef message As String) As Boolean
        Try
            'Dim CUFE As String
            'Dim ClearCUFE As String
            DefineSupplierEB(Me.Id, True, dsSupplier, svcService, odb)
            'ClearCUFE = Me.GeneraClearCUFE(Me.Id)
            cufe = ElectronicBilling.GenerateCUFEInvoice(odb)
            'Me.GeneraQR(Me.Id, cufe, ClearCUFE)
            Return True
        Catch ex As Exception
            'message=ex.Message & "/" & ex.InnerException.ToString()
            message = ex.Message
            Throw ex
        End Try
    End Function
    ''' <summary>
    ''' Envia la representacion grafica de una factura
    ''' </summary>
    ''' <param name="type"></param>
    ''' <param name="archivo"></param>
    Public Sub generateGraphicRepresentation(ByVal type As Integer, ByVal archivo As Byte(), ByVal ContigencyValue As Integer,
                                             strNombrePDF As String)
        Try
            Dim alkosto As Boolean = False
            If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                    alkosto = True
                End If
            End If
            If alkosto AndAlso _phase = 2 Then
                If ContingencyValue = 0 Or ContingencyValue = 1 Then
                    GenerateGraphicRepresentationAlkosto(archivo, Me.Id, type)
                End If
            End If

            If Not IsNothing(ElectronicBilling) Then
                If ElectronicBilling.Cufe <> "" And Not IsNothing(ElectronicBilling.Cufe) Then

                    ElectronicBilling.StrNombrePDF = strNombrePDF
                    ElectronicBilling.SendGraphicRepresentation(type, archivo, True, True)

                End If
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub GenerateGraphicRepresentationAlkosto(archivo As Byte(), id As Integer, ByVal type As Integer)
        Dim dsInvoice As DataSet
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        odb.SPName = "FE_GetDataInvoicePDFAlkosto"
        odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        AddParameter("@IdInvoice", DbType.Int32, id, ParameterDirection.Input)
        odb.ExecuteSP(objParameters)
        dsInvoice = odb.Dataset

        Dim GetCufe As New WebServiceSupplierEB.ClientWS
        GetCufe.SendGraphicRepresentation(dsInvoice, archivo, type)
    End Sub

    ''' <summary>
    ''' Genera el cufe de una factura
    ''' </summary>
    ''' <param name="InvoiceID"></param>
    ''' <param name="numberInvoice"></param>
    ''' <returns></returns>
    Public Function GeneraCUFE(ByVal InvoiceID As Integer, ByVal numberInvoice As String, odb As clsDbOperation, ByRef cufe As String, ByVal ContingencyValue As Integer) As Boolean

        'Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsXML As DataSet
        Dim objIntegraXML As IntegraUtil.ElectronicBillingXMLAlkosto = New ElectronicBillingXMLAlkosto()
        Dim xmlInvoice As XmlDocument
        Dim nameSpaceUrlAlkosto As String = ""
        Dim nameSpaceRootAlkosto As Integer = 1
        Dim timeOut As Integer = 5

        objParameters = New Collection

        Try
            AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)
            'AddParameter("@phase", DbType.Int64, _phase, ParameterDirection.Input)
            'odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            If _phase = 2 Then
                AddParameter("@Contingency", DbType.Int64, ContingencyValue, ParameterDirection.Input)
                odb.SPName = "FE_loadInfoInvoiceXMLAlkostoPhase2"
            Else
                odb.SPName = "FE_loadInfoInvoiceXMLAlkosto"
            End If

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
            'xmlInvoice = objIntegraXML.ObtenerXML("WS_FEGENERAR", "gen", nameSpaceUrlAlkosto, dsXML, If(nameSpaceRootAlkosto.Equals(1), True, False))
            xmlInvoice = objIntegraXML.ObtenerXML("WS_FEGENERAR", "gen", nameSpaceUrlAlkosto, dsXML, If(nameSpaceRootAlkosto.Equals(1), True, False))
            Dim GetCufe As New WebServiceSupplierEB.ClientWS

            'Return GetCufe.CreateCUFEWS(numberInvoice, xmlInvoice, 2, timeOut)

            cufe = GetCufe.CreateCUFEWS(numberInvoice, xmlInvoice, 2, timeOut, True, _phase)

            clearCufePhase2 = GetCufe.ClearCufe
            Return True
        Catch ex As Exception
            Throw ex
            'MsgBox("No fue posible generar el CUFE, por favor vuelvalo a intentar." & Environment.NewLine & ex.Message)
            'Return False
        End Try
    End Function




    ''' <summary>
    ''' Genera el cufe de una factura
    ''' </summary>
    ''' <param name="InvoiceID"></param>
    ''' <param name="numberInvoice"></param>
    ''' <returns></returns>
    Public Function GeneraCUFE(ByVal InvoiceID As Integer, ByVal numberInvoice As String) As Boolean

        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsXML As DataSet
        Dim objIntegraXML As IntegraUtil.ElectronicBillingXMLAlkosto = New ElectronicBillingXMLAlkosto()
        Dim xmlInvoice As XmlDocument
        Dim nameSpaceUrlAlkosto As String = ""
        Dim nameSpaceRootAlkosto As Integer = 1
        Dim timeOut As Integer = 5

        objParameters = New Collection

        Try
            AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)
            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_loadInfoInvoiceXMLAlkosto"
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
            xmlInvoice = objIntegraXML.ObtenerXML("WS_FEGENERAR", "gen", nameSpaceUrlAlkosto, dsXML, If(nameSpaceRootAlkosto.Equals(1), True, False))
            Dim GetCufe As New WebServiceSupplierEB.ClientWS

            Return GetCufe.CreateCUFEWS(numberInvoice, xmlInvoice, 2, timeOut)
        Catch ex As Exception
            Throw New Exception(ex.Message)
            'MsgBox("No fue posible generar el CUFE, por favor vuelvalo a intentar." & Environment.NewLine & ex.Message)
            'Return False
        End Try
    End Function

    Public Function GeneraCUFE(ByVal InvoiceID As Integer, ByVal numberInvoice As String, idProveedor As Integer, nameSpaceDoc As String, nameRoot As String, prefijo As String, nameSpaceRoot As Boolean, timeOut As Integer)

        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsXML As DataSet
        Dim objIntegraXML As IntegraUtil.ElectronicBillingXMLAlkosto = New ElectronicBillingXMLAlkosto()
        Dim xmlInvoice As XmlDocument
        Dim nameSpaceUrlAlkosto As String = ""
        Dim nameSpaceRootAlkosto As Integer = 1

        objParameters = New Collection

        Try
            AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)
            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_loadInfoInvoiceXMLAlkosto"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            If odb.ExecuteSP(objParameters) Then
                dsXML = odb.Dataset
            End If
            odb = Nothing

            xmlInvoice = objIntegraXML.ObtenerXML(nameRoot, prefijo, nameSpaceDoc, dsXML, nameSpaceRoot)
            Dim GetCufe As New WebServiceSupplierEB.ClientWS
            Return GetCufe.CreateCUFEWS(numberInvoice, xmlInvoice, 2, timeOut)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function
#End Region

    Public Function GeneraCUFE(ByVal InvoiceID As Integer)

        ' A traves de este metodo se genera el CUFE para la Fatruacion Electronica

        Dim CLTec As String
        Dim CodeQR As String
        Dim CUFESHA As String
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dr As SqlClient.SqlDataReader
        Dim CUFE As New Integra_Base.Integra_Base.CUFE
        objParameters = New Collection
        Try
            AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)

            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_GenerateCUFE"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            If odb.ExecuteSP(objParameters) Then
                dr = odb.SqlDataReader
                If dr.Read Then
                    CUFE.numFactura = dr.Item("NumeroFactura")
                    CUFE.fechFactura = dr.Item("FechaFactura")
                    CUFE.valFactura = dr.Item("ValorFactura")
                    CUFE.tipAquiriente = dr.Item("Nit")
                    CUFE.numAdquiriente = dr.Item("DocAdquiriente")
                    CUFE.valImpuesto1 = dr.Item("ValorIva")
                    CUFE.valImpuesto2 = dr.Item("ValorOtrosImp")
                    CUFE.valImpuesto = dr.Item("ValFacImp")
                    CUFE.claTecnica = dr.Item("ClaveTecnica")
                    CUFE.codImpuesto1 = "01"
                    CUFE.codImpuesto2 = "02"
                    CUFE.codImpuesto3 = "03"
                    CUFE.valImpuesto3 = "0.00"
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
                                 CUFE.claTecnica, 2)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

    Public Function GeneraCUFETest(ByVal InvoiceID As Integer)

        Dim GetCufe As New WebServiceSupplierEB.ClientWS
        Dim urlCufe As String = ""
        Try
            urlCufe = GetCufe.getUrlWS(2, True)
            GetCufe.testConnection(urlCufe, 2)

            'Return GetCufe.CreateCUFEWSTest()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

    Public Function GeneraClearCUFE(ByVal InvoiceID As Integer)

        ' A traves de este metodo se genera el CUFE para la Fatruacion Electronica

        Dim CLTec As String
        Dim CodeQR As String
        Dim CUFESHA As String
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dr As SqlClient.SqlDataReader
        Dim CUFE As New Integra_Base.Integra_Base.CUFE
        objParameters = New Collection
        Try
            AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)

            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_GenerateCUFE"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            If odb.ExecuteSP(objParameters) Then
                dr = odb.SqlDataReader
                If dr.Read Then
                    Return dr.Item("NumeroFactura").ToString() & dr.Item("FechaFactura").ToString() &
                     dr.Item("ValorFactura").ToString() & "01" & dr.Item("ValorIva").ToString() &
                     "02" & dr.Item("ValorOtrosImp").ToString() & "03" & "0.00" &
                      dr.Item("ValFacImp").ToString() &
                      dr.Item("NitFacturador") &
                      dr.Item("Nit").ToString() &
                       dr.Item("DocAdquiriente").ToString() &
                    dr.Item("ClaveTecnica").ToString()
                    dr = Nothing
                End If
            End If
            odb = Nothing

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

    Public Function GeneraQR(ByVal InvoiceID As Integer, ByVal CUFE As String, ByVal ClearCUFE As String)

        ' A traves de este metodo se genera el CUFE para la Fatruacion Electronica

        Dim CodeQR As String
        Dim CUFESHA As String
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dr As SqlClient.SqlDataReader
        Dim QR As New Integra_Base.Integra_Base.QRCode
        objParameters = New Collection
        Try
            AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)
            AddParameter("@phase", DbType.Int32, _phase, ParameterDirection.Input)

            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_GenerateQRdata"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            If odb.ExecuteSP(objParameters) Then
                dr = odb.SqlDataReader
                If dr.Read Then
                    QR.InvoiceNumber = dr.Item("NumeroFactura").ToString
                    QR.DateInvoice = dr.Item("FechaFactura")
                    QR.InvoiceValue = dr.Item("ValorFactura")
                    QR.Nit = dr.Item("Nit")
                    QR.DocumentNumber = dr.Item("DocAdquiriente")
                    QR.TaxValue = dr.Item("ValorIva")
                    QR.OtherTaxValue = dr.Item("ValorOtrosImp")
                    QR.OtherTaxesValue = dr.Item("ValFacImp")
                    QR.HourInv = dr.Item("HorFac").ToString()
                    If _phase = 2 Then
                        'QR.HourInv = dr.Item("HorFac").ToString()
                        QR.Urlqr = dr.Item("UrlQr").ToString()
                    End If
                    dr = Nothing
                End If
            End If
            odb = Nothing
            QR.Cufe = CUFE
            CodeQR = QR.GetCodeQR()

            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection
            AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)
            AddParameter("@CUFE", DbType.String, CUFE, ParameterDirection.Input)
            AddParameter("@QR", DbType.String, CodeQR, ParameterDirection.Input)
            AddParameter("@ClearCUFE", DbType.String, ClearCUFE, ParameterDirection.Input)
            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            odb.SPName = "FE_SaveCUFE"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If odb.ExecuteSP(objParameters) Then
                Return True
            Else
                '    Return False
            End If
            'Dim x As System.Xml.Serialization.XmlSerializer = New System.Xml.Serialization.XmlSerializer(QR.GetType())
            'x.Serialize(Console.Out, QR)
            'Console.WriteLine()
            'Console.ReadLine()

        Catch ex As Exception
            Throw New Exception("Error de QR : " + ex.Message)

        End Try


    End Function


    Public Function ListChangeSupplier() As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection
        AddParameter("@intTravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@InvoiceNumber", DbType.String, Me.Number, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_ChangeInvoice"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

    Public Function ListChangeCorporateCustomer() As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection
        AddParameter("@intTravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@InvoiceNumber", DbType.String, Me.Number, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_ChangeCorporateInvoice"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

    Private Function CreateComision() As Collection
        oParams = New Collection
        AddTxParameterSptx("@InvoiceID", SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
        AddTxParameterSptx("@intNumDecimals", SqlDbType.Int, Me.DecimalPrecision, 4, ParameterDirection.Input)
        Return oParams
    End Function

    Public Function SaveReference(ByVal CreatorUser As String) As Boolean
        Dim drDetail As DataRow
        Dim oLog As LogAuditoria.clsLog
        Const NEWREFERENCE As Integer = 153

        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim mdsInvoiceDetail As New DataSet
        CreateDsInvoiceDetail(mdsInvoiceDetail)
        Dim colDetailParam As Collection
        Dim ds As DataSet
        '
        Dim colparam As Collection
        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        colparam = createReferenceParam()
        colDetailParam = CreateReferenceDetailParams()

        odb.SPName = "sp_ins_Reference"
        If odb.OpenCx_Tx() Then
            odb.BeginTrans()
            Try
                'Step 1
                odb.ExecuteSP_Tx(colparam, False) ' Almaceno encabezado de factura
                Me.Id = colparam(1).value
                Me.Number = colparam(2).value

                'If Not Me.File.BillComplete Then
                odb.InsertParameters = colDetailParam 'parametros del sp de insercion del detalle de factura

                odb.InsertSpName_Tx = "SP_INS_REFERENCEDETAIL"


                For Each drDetail In mdsInvoiceDetail.Tables(0).Rows
                    drDetail.Item("InvoiceId") = Me.Id
                Next
                'Step 2
                odb.UpdateDs(mdsInvoiceDetail.Tables(0), False) 'Guardo Detalle
                'End If

                'Step 3
                odb.SPName = "SP_UPD_STOCK_FROMREFERENCE"
                odb.ExecuteSP_Tx(CreateStockReferenceParam, False)
                If oParams.Item(2).value = 1 Then 'Tkt no en contrado en Stock
                    Throw New Exception("Tiquete no se encontro en el Stock")
                End If


                ' insertamos nuevo step para comisiones  MANUEL
                odb.SPName = "sp_InsertaComiRef"
                odb.ExecuteSP_Tx(CreateComision, False)

                'Step 4
                oLog = New LogAuditoria.clsLog
                oLog.UdlFileName = mstrUdlFileName
                oLog.DocumentValue = Me.Number
                oLog.TypeCode = NEWREFERENCE
                oLog.User = CreatorUser
                oLog.Save()

                odb.CommmitTrans()
            Catch ex As Exception
                odb.RollBackTrans()
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, CreatorUser, ex.Source.ToString)
                Throw New Exception("Imposible Guardar Remision" & vbNewLine)  '& ex.Message
                'Me.ErrorDescription = ex.Message
                'Me.ErrorID = enError.SaveFile
            Finally
                odb.CloseCx_Tx()
                odb = Nothing
            End Try
        Else
            Return False
        End If
        Return True
    End Function

    Public Function BillReferences(ByVal CreatorUser As String, ByVal dsReferencesDetails As DataTable, ByVal dsReferencesHeader As DataTable) As Boolean
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim mdsInvoiceDetail As New DataSet
        Dim colDetailParam As Collection
        Dim ds As DataSet
        Dim ItemFileD As DataRow
        Dim drDetail As DataRow
        Dim oLog As LogAuditoria.clsLog
        Const NEWINVOICEFROMREFERENCE As Integer = 162
        Dim colparam As Collection
        Dim electronicBilling As Boolean = True
        'CJaramillo 13/02/2019 Se valida si la factura elecctronica se encuentra habilitada
        If Integra_Base.GlobalVars.MblnhandledEB Then
            electronicBilling = True
        Else
            electronicBilling = False

        End If

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        Me.Usuario = CreatorUser
        'CJaramillo 13/02/2019 Se especifica si es o no una factura electronica
        colparam = CreateInvoiceParam(electronicBilling)
        colDetailParam = CreateInvoiceDetailParams()
        odb.SPName = "sp_ins_Invoice"
        If odb.OpenCx_Tx() Then

            For Each ItemFileD In dsReferencesDetails.Rows
                Dim AmadeusValidationValue As String = String.Empty
                Dim SupplierId As Integer = 0
                'Traer información de FIleDetails
                Dim odb1 As New DB_Component_V2.DataBaseCompV2.clsDbOperation
                odb1.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
                odb1.SPName = "RetrieveFileDetailInfo"
                odb1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                oParams = New Collection
                AddOParameter("@intFiledetailsId", ItemFileD("FileDetailId"), DbType.Int32)

                If odb1.ExecuteSP(oParams) Then
                    If Not IsNothing(odb1.Dataset) Then
                        If odb1.Dataset.Tables.Count = 1 Then
                            If odb1.Dataset.Tables(0).Rows.Count = 1 Then
                                AmadeusValidationValue = odb1.Dataset.Tables(0).Rows(0)("AmadeusValidationValue")
                                SupplierId = CInt(odb1.Dataset.Tables(0).Rows(0)("SupplierId"))
                            End If
                        End If
                    End If
                End If

                'odb.SPName = "RetrieveFileDetailInfo"
                'odb.ExecuteSP_Tx(CreateFileDetailsParam, False)

                'For intindice = 0 To mdsFileStructure.Tables(FileDetails).Rows.Count - 1
                odb1 = New DB_Component_V2.DataBaseCompV2.clsDbOperation
                odb1.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
                odb1.SPName = "sp_ValidarTktFacturadoBill"
                odb1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                oParams = New Collection
                AddOParameter("@AmadeusValidationValue", AmadeusValidationValue, DbType.String)
                AddOParameter("@SupplierId", SupplierId, DbType.Int32)
                If odb1.ExecuteSP(oParams) Then
                    If Not IsNothing(odb1.Dataset) Then
                        If odb1.Dataset.Tables.Count = 1 Then
                            If odb1.Dataset.Tables(0).Rows.Count = 1 Then
                                If CInt(odb1.Dataset.Tables(0).Rows(0)("Result")) = 1 Then
                                    MsgBox("El tkt : " & AmadeusValidationValue & " ya se encuentra facturado")
                                    Return False
                                End If

                            End If
                        End If
                    End If

                Else
                    Return False
                End If

                'Next
            Next



            odb.BeginTrans()
            Try
                'Step 1
                odb.ExecuteSP_Tx(colparam, False) ' Almaceno encabezado de factura
                Me.Id = colparam(1).value
                Me.Number = colparam(2).value
                'Step 2
                'Guardar Saldo     Guardar Movimiento
                odb.SPName = "SP_INS_FIRST_BAL_MOV_FROMINVOICE"
                odb.ExecuteSP_Tx(CreateBalanceParamsAndDs, False)    ' Almaceno  Saldo Movimiento

                odb.InsertParameters = colDetailParam 'parametros del sp de insercion del detalle de factura
                odb.InsertSpName_Tx = "SP_INS_INVOICEDETAIL"

                For Each drDetail In dsReferencesDetails.Rows
                    drDetail.Item("InvoiceId") = Me.Id
                Next
                'Step 3
                odb.UpdateDs(dsReferencesDetails, False) 'Guardo Detalle

                'Step 4
                For Each drDetail In dsReferencesHeader.Rows
                    drDetail.Item("InvoiceId") = Me.Id
                Next
                odb.InsertParameters = CreateReferenceInvoiceParam()
                odb.InsertSpName_Tx = "SP_INS_REFERENCEINVOICE"
                odb.UpdateDs(dsReferencesHeader, False) 'Guardo Reference-Invoice

                'Step 5
                odb.SPName = "SP_UPD_STOCK_FROMINVOICE"
                odb.ExecuteSP_Tx(CreateStockParam, False)
                'If oParams.Item(2).value = 1 Then 'Tkt no en contrado en Stock
                '  Throw New Exception("Tiquete no se encontro en el Stock")
                'End If



                'Step 5
                odb.SPName = "SP_INS_COUNT_MOV_FROMINVOICE"
                odb.ExecuteSP_Tx(CreateAccountingParam, False) ' Contabilizo factura


                'Step 7
                'If Not IsNothing(mdtAppliedDeposits) Then
                '  odb.InsertParameters = CreateDepositsParams() 'parametros del sp de Aplicar Depositos
                '  odb.InsertSpName_Tx = "SP_UPD_INS_DEPOSITS"
                '  For Each drDetail In mdtAppliedDeposits.Rows
                '    drDetail.Item("Document") = Me.Number
                '  Next
                '  odb.UpdateDs(mdtAppliedDeposits, False) 'Actualizo saldo de Depositos
                'End If

                'Step 8
                oLog = New LogAuditoria.clsLog
                oLog.UdlFileName = mstrUdlFileName
                oLog.DocumentValue = Me.Number
                oLog.TypeCode = NEWINVOICEFROMREFERENCE
                oLog.User = CreatorUser
                oLog.Save()

                'CJaramillo Se genera el CUFE de la factura
                'If Not GenerateCUFE(odb) Then
                '    Return False
                'End If
                'CJaramillo 13/02/2019 Se valida si la factura elecctronica se encuentra habilitada
                If electronicBilling Then
                    Dim cufe As String = ""
                    Dim alkosto As Boolean = False
                    If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                        If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                            alkosto = True
                        End If
                    End If
                    If Not GenerateCUFEV2(odb, alkosto, cufe, ContingencyValue) Then

                        odb.RollBackTrans()
                        Return False
                    Else
                        Me.Cufe = cufe
                        odb.CommmitTrans()
                        Try
                            generateQrImage(Me.Id, Me.Cufe, alkosto)
                            If alkosto AndAlso _phase = 2 Then
                                SendXMLFactura()
                            End If
                        Catch ex As Exception
                            MsgBox("Error generando QR: " & ex.Message)
                        End Try
                    End If
                Else
                    odb.CommmitTrans()
                End If

                'Dim cufe As String = ""
                'Dim alkosto As Boolean = False
                'If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                '    If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                '        alkosto = True
                '    End If
                'End If
                'If Not GenerateCUFEV2(odb, alkosto, cufe) Then
                '    odb.RollBackTrans()
                '    Return False
                'Else
                '    Me.Cufe = cufe
                '    odb.CommmitTrans()
                '    Try
                '        generateQrImage(Me.Id, Me.Cufe)
                '    Catch ex As Exception
                '        MsgBox("Error generando QR: " & ex.Message)
                '    End Try
                'End If
                'Antes
                'odb.CommmitTrans()
            Catch ex As Exception

                odb.RollBackTrans()
                'MsgBox(ex.InnerException)
                MsgBox(If(IsNothing(ex.InnerException), "Error guardando factura", ex.InnerException.ToString()))
                MsgBox(ex.Message.ToString())
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, CreatorUser, ex.Source.ToString)
                Throw New Exception("Imposible Guardar Factura" & vbNewLine)  '& ex.Message
                'Me.ErrorDescription = ex.Message
                'Me.ErrorID = enError.SaveFile
            Finally
                odb.CloseCx_Tx()
                odb = Nothing
            End Try
        Else
            Return False
        End If
        Return True

    End Function

    Public Function ListReferences(ByVal COINIATACODE As String, ByVal InitialDate As Date,
    ByVal EndDate As Date, ByVal ReferenceNumber As String) As DataSet
        'Para usar este metodo asiggnar TravelAgencybranch y Id
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsReference As DataSet
        Dim parentCol As DataColumn
        Dim childCol As DataColumn
        Dim Relation As DataRelation
        Const REFERENCEHEADER As Integer = 0
        Const REFERENCEDETAIL As Integer = 1

        objParameters = New Collection
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        'CUSTOMER.ID En este caso es el thirdParty
        AddParameter("@ThirdPartyId", DbType.Int32, Me.CustomerId, ParameterDirection.Input)
        AddParameter("@COINIATACODE", DbType.String, COINIATACODE, ParameterDirection.Input)
        AddParameter("@InitialDate", DbType.Date, InitialDate, ParameterDirection.Input)
        AddParameter("@EndDate", DbType.Date, EndDate, ParameterDirection.Input)
        AddParameter("@ReferenceNumber", DbType.String, ReferenceNumber, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LIST_REFERENCES_BYCUSTOMER"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsReference = objDatabase.Dataset

            parentCol = dsReference.Tables(REFERENCEHEADER).Columns("ID")
            childCol = dsReference.Tables(REFERENCEDETAIL).Columns("ID")
            ' Create DataRelation.

            Relation = New DataRelation("Detalles Remision", parentCol, childCol)
            ' Add the relation to the DataSet.
            dsReference.Relations.Add(Relation)

            objDatabase = Nothing
            Return dsReference
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

#Region "CREATEPARAMSMETHODS"

    Private Function createReferenceParam()
        Const BILLCOMPLETE As Integer = 1
        Const PARCIALBILL As Integer = 0
        Const DUMMY_ID As Integer = 0
        oParams = New Collection
        AddTxParameterSptx("@ID", SqlDbType.Int, DUMMY_ID, 4, ParameterDirection.InputOutput)
        AddTxParameterSptx("@ReferenceNumber", SqlDbType.VarChar, Me.Number, 10, ParameterDirection.InputOutput)
        AddTxParameterSptx("@CustomerThirdPartyId", SqlDbType.Int, Me.ThirdParyId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@ReferenceDate", SqlDbType.DateTime, Me.InvoiceDate, 9, ParameterDirection.Input)
        AddTxParameterSptx("@ExpirationDate", SqlDbType.DateTime, Me.ExpirationDate, 9, ParameterDirection.Input)
        AddTxParameterSptx("@CoinIATACode", SqlDbType.VarChar, Me.CoinIATACode, 3, ParameterDirection.Input)
        ' [aarguelles 08/01/2009]
        ' Ampliación de la longitud del campo de observaciones 
        AddTxParameterSptx("@Observation", SqlDbType.VarChar, Me.Observations, 200, ParameterDirection.Input)
        ' Fin [aarguelles 08/01/2009]
        AddTxParameterSptx("@EmpSalesmanId", SqlDbType.Int, Me.SalesManID, 4, ParameterDirection.Input)
        AddTxParameterSptx("@EmpAgentId", SqlDbType.Int, Me.AgentID, 4, ParameterDirection.Input)
        AddTxParameterSptx("@TravelAgyBranchId", SqlDbType.Int, Me.TravelAgencyBranchId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@DocStateId", SqlDbType.Int, Me.StateID, 4, ParameterDirection.Input)
        AddTxParameterSptx("@SalesTypeId", SqlDbType.Int, Me.SalesTypeId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@Manual", SqlDbType.Int, Me.Manual, 1, ParameterDirection.Input)
        Return oParams
    End Function

    Private Function CreateMoneyBoxParam() As Collection
        oParams = New Collection
        AddTxParameterSptx("@invoiceID", SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
        AddTxParameterSptx("@MONEYBOXRECEIPT_OUT", SqlDbType.Int, 0, 4, ParameterDirection.Output)
        Return oParams
    End Function
    Private Function CreateInvoiceDetailParamsTx(ByVal InvoiceId As Integer, ByVal FileDetailId As Integer) As Collection

        oParams = New Collection
        AddTxParameterSptx("@InvoiceId", SqlDbType.Int, InvoiceId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@FileDetailId", SqlDbType.Int, FileDetailId, 4, ParameterDirection.Input)
        Return oParams
    End Function

    Private Function CreateInvoiceDetailParams() As Collection
        oParams = New Collection
        AddTxParameter("@InvoiceId", SqlDbType.Int, 4, "InvoiceId")
        AddTxParameter("@FileDetailId", SqlDbType.Int, 4, "FileDetailId")
        Return oParams
    End Function

    Private Function CreateReferenceDetailParams() As Collection
        oParams = New Collection
        AddTxParameter("@ReferenceId", SqlDbType.Int, 4, "InvoiceId")
        AddTxParameter("@FileDetailId", SqlDbType.Int, 4, "FileDetailId")
        Return oParams
    End Function

    Private Function CreateDepositsParams() As Collection
        oParams = New Collection
        AddTxParameter("@InvoiceId", SqlDbType.Int, 4, "Document")
        AddTxParameter("@DepositId", SqlDbType.Int, 4, "ID")
        AddTxParameter("@Value", SqlDbType.Int, 4, "Value")
        AddTxParameter("@travelAgyBranch", SqlDbType.Int, 4, "TravelAgencyBranchId")

        Return oParams
    End Function

    Private Function CreateReferenceInvoiceParam() As Collection
        oParams = New Collection
        AddTxParameter("@InvoiceId", SqlDbType.Int, 4, "InvoiceId")
        AddTxParameter("@ReferenceId", SqlDbType.Int, 4, "ID")
        Return oParams
    End Function

    Private Function CreateBalanceParamsAndDs() As Collection
        oParams = New Collection
        AddTxParameterSptx("@InvoiceId", SqlDbType.Int, CInt(Me.Id), 4, ParameterDirection.Input)
        AddTxParameterSptx("@ThirdPartyId", SqlDbType.Int, Me.ThirdParyId, 4, ParameterDirection.Input)
        AddTxParameterSpDec("@InvoiceValue", System.Data.SqlDbType.Decimal, 9, CDec(Me.TotalValue), CType(18, Byte), CType(4, Byte))
        AddTxParameterSptx("@CoinIATACode", SqlDbType.VarChar, Me.CoinIATACode, 3, ParameterDirection.Input)
        AddTxParameterSptx("@InvoiceDate", SqlDbType.DateTime, Me.InvoiceDate, 8, ParameterDirection.Input)
        AddTxParameterSptx("@ExpirationDate", SqlDbType.DateTime, Me.ExpirationDate, 8, ParameterDirection.Input)
        AddTxParameterSptx("@InvoiceNumber", SqlDbType.VarChar, Me.Number, 20, ParameterDirection.Input)
        AddTxParameterSptx("@TravelAgyBranchId", SqlDbType.Int, Me.TravelAgencyBranchId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@ThirdPartyTypeId", SqlDbType.Int, Me.ThirdParyTypeId, 4, ParameterDirection.Input)
        Return oParams
    End Function

    Private Function CreateAccountingParam() As Collection

        oParams = New Collection
        AddTxParameterSptx("@invoiceID", SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
        Return oParams
    End Function

    Private Function CreateStockParam()
        oParams = New Collection
        AddTxParameterSptx("@invoiceID", SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
        AddTxParameterSptx("@Result", SqlDbType.Int, 0, 4, ParameterDirection.ReturnValue)
        Return oParams
    End Function

    Private Function CreateStockReferenceParam()
        oParams = New Collection
        AddTxParameterSptx("@ReferenceID", SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
        AddTxParameterSptx("@Result", SqlDbType.Int, 0, 4, ParameterDirection.ReturnValue)
        Return oParams
    End Function

    Private Function CreateInvoiceParam(ByVal electronicBilling As Boolean)
        Const BILLCOMPLETE As Integer = 1
        Const PARCIALBILL As Integer = 0
        Const DUMMY_ID As Integer = 0
        oParams = New Collection
        AddTxParameterSptx("@ID", SqlDbType.Int, DUMMY_ID, 4, ParameterDirection.InputOutput)
        AddTxParameterSptx("@InvoiceNumber", SqlDbType.VarChar, Me.Number, 20, ParameterDirection.InputOutput)
        AddTxParameterSptx("@CustomerThirdPartyId", SqlDbType.Int, Me.ThirdParyId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@InvoiceDate", SqlDbType.DateTime, Me.InvoiceDate, 9, ParameterDirection.Input)
        AddTxParameterSptx("@ExpirationDate", SqlDbType.DateTime, Me.ExpirationDate, 9, ParameterDirection.Input)
        AddTxParameterSptx("@CoinIATACode", SqlDbType.VarChar, Me.CoinIATACode, 3, ParameterDirection.Input)
        ' [aarguelles 08/01/2009]
        ' Cambio de la longitud del campo de observaciones de 60 a 8000 caracteres
        AddTxParameterSptx("@Observation", SqlDbType.VarChar, Me.Observations, 8000, ParameterDirection.Input)
        ' Fin [aarguelles 08/01/2009]
        AddTxParameterSptx("@EmpSalesmanId", SqlDbType.Int, Me.SalesManID, 4, ParameterDirection.Input)
        AddTxParameterSptx("@EmpAgentId", SqlDbType.Int, Me.AgentID, 4, ParameterDirection.Input)
        AddTxParameterSptx("@TravelAgyBranchId", SqlDbType.Int, Me.TravelAgencyBranchId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@DocStateId", SqlDbType.Int, Me.StateID, 4, ParameterDirection.Input)
        AddTxParameterSptx("@SalesTypeId", SqlDbType.Int, Me.SalesTypeId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@ServiceOrder", SqlDbType.VarChar, Me.ServiceOrder, 20, ParameterDirection.Input)

        If Me.File.BillComplete Then
            AddTxParameterSptx("@BILLCOMPLETE", SqlDbType.Bit, BILLCOMPLETE, 1, ParameterDirection.Input)
            AddTxParameterSptx("@FILEID", SqlDbType.Int, Me.File.Id, 4, ParameterDirection.Input)
        Else
            AddTxParameterSptx("@BILLCOMPLETE", SqlDbType.Bit, PARCIALBILL, 1, ParameterDirection.Input)
            AddTxParameterSptx("@FILEID", SqlDbType.Int, Me.File.Id, 1, ParameterDirection.Input)
        End If

        AddTxParameterSptx("@Summarized", SqlDbType.Bit, Me.Summarized, 1, ParameterDirection.Input)
        AddTxParameterSptx("@Manual", SqlDbType.Bit, Me.Manual, 1, ParameterDirection.Input)

        'CreatorUser
        AddTxParameterSptx("@CreatorUser", SqlDbType.VarChar, Me.Usuario, 100, ParameterDirection.Input)

        'CJaramillo 13/02/2019
        AddTxParameterSptx("@IsElectronicBilling", SqlDbType.Bit, electronicBilling, 100, ParameterDirection.Input)
        AddTxParameterSptx("@AccountDocumentid", SqlDbType.Int, Me.AccountDocumentId, 100, ParameterDirection.Input)
        AddTxParameterSptx("@BUnitId", SqlDbType.Int, Me.BUID, 4, ParameterDirection.Input)

        Dim cont As Boolean = True
        If _ContingencyValue = 0 Or _ContingencyValue = 1 Then
            cont = False
        End If
        AddTxParameterSptx("@Continency", SqlDbType.Bit, cont, 100, ParameterDirection.Input)

        Return oParams
    End Function

#End Region

    Private Function CreateDsInvoiceDetail(ByRef Ds As DataSet)
        Dim dr As DataRow
        Dim dc As DataColumn
        Dim i As Integer
        Const DUMMY_INVOICEID As Integer = 0
        If mintFileDetails.GetLength(0) = 0 Then
            Throw New Exception("Debe asignar un arreglo de Detalles de Expediente a relacionar")
        End If
        Ds.Tables.Add("InvoiceDetail")

        Ds.Tables(0).Columns.Add("InvoiceId", System.Type.GetType("System.String"))
        Ds.Tables(0).Columns.Add("FileDetailId", System.Type.GetType("System.Int32"))
        For i = 0 To mintFileDetails.GetLength(0) - 1
            dr = Ds.Tables(0).NewRow
            dr.Item("InvoiceId") = DUMMY_INVOICEID
            dr.Item("FileDetailId") = mintFileDetails(i)
            Ds.Tables(0).Rows.Add(dr)
        Next
    End Function

    Public Property dsDetails() As DataTable
        Get
            Return mdtDetails
        End Get
        Set(ByVal Value As DataTable)
            mdtDetails = Value
        End Set
    End Property

    Public Function Load() As Boolean
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet
        objParameters = New Collection
        AddParameter("@InvoiceId", DbType.Int32, Me.Id, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_Load_Invoice"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing

            If dsInvoice.Tables(HEADER).Rows.Count Then
                PopulateHeader(dsInvoice.Tables(HEADER).Rows(0))
                Me.dsDetails = dsInvoice.Tables(DETAILS)
                Return True
            Else
                Return False
            End If
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return False
        End If
    End Function




    Public Function LoadComplete() As DataSet
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet
        Dim dr As DataRow
        Dim drNew As DataRow
        Dim dt As DataTable
        Dim mdsFileStructure As New Billing.dsTravelFile
        Dim dtHeader As DataTable

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        odb.SPName = "SP_LOAD_COMPLETEINVOICE"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection
        AddParameter("@INVOICEID", DbType.Int64, Me.Id, ParameterDirection.Input)

        If odb.ExecuteSP(objParameters) Then
            mdsFileStructure.Tables.Clear()
            dt = odb.Dataset.Tables(0).Copy
            dt.TableName = "File"
            mdsFileStructure.Tables.Add(dt)
            dt = odb.Dataset.Tables(1).Copy
            dt.TableName = "FileDetails"
            mdsFileStructure.Tables.Add(dt)
            dt = odb.Dataset.Tables(2).Copy
            dt.TableName = "FileTaxes"
            mdsFileStructure.Tables.Add(dt)
            dt = odb.Dataset.Tables(3).Copy
            dt.TableName = "Ticket"
            mdsFileStructure.Tables.Add(dt)
            dt = odb.Dataset.Tables(4).Copy
            dt.TableName = "Itinerary"
            mdsFileStructure.Tables.Add(dt)
            dt = odb.Dataset.Tables(5).Copy
            dt.TableName = "Payments"
            mdsFileStructure.Tables.Add(dt)
            dt = odb.Dataset.Tables(6).Copy
            dt.TableName = "ThirdpartyPlans"
            mdsFileStructure.Tables.Add(dt)
            ''ENCABEZADO
            dtHeader = odb.Dataset.Tables(7)
            If dtHeader.Rows.Count > 0 Then
                dr = dtHeader.Rows(0)
                Me.CustomerId = dr.Item("CustomerId")     'Id del tercero
                Me.InvoiceDate = dr.Item("InvoiceDate")
                Me.ExpirationDate = dr.Item("ExpirationDate")
                Me.CoinIATACode = dr.Item("CoinIATACode")
                If Not IsDBNull(dr.Item("Observation")) Then Me.Observations = dr.Item("Observation")
                If Not IsDBNull(dr.Item("ServiceOrder")) Then Me.ServiceOrder = dr.Item("ServiceOrder")
                Me.SalesTypeId = dr.Item("SalesTypeId")
                Me.TravelAgencyBranchId = dr.Item("TravelAgyBranchId")
                Me.AgentID = dr.Item("EmpAgentId")
                Me.SalesManID = dr.Item("EmpSalesmanId")
                Me.BUID = IIf(IsDBNull(dr.Item("UNegocioId")), 0, dr.Item("UNegocioId"))

            End If
            ''
            Return mdsFileStructure
        Else
            Return Nothing
        End If




    End Function



    Public Function LIST(ByVal Top10 As Boolean) As DataSet
        If Top10 Then
            Const TOPTEN As Integer = 2
            Return ListInvoice(Now, Now, TOPTEN)
        Else
            Const BYNUMBER As Integer = 1
            Return ListInvoice(Now, Now, BYNUMBER)
        End If
    End Function

    Public Function LIST(ByVal InDate As Date, ByVal endDate As Date) As DataSet
        Const RANGE As Integer = 3
        Return ListInvoice(InDate, endDate, RANGE)
    End Function

    Private Function ListInvoice(ByVal InitialDate As Date, ByVal EndDate As Date, ByVal QueryType As Integer) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@InitialDate", DbType.DateTime, InitialDate, ParameterDirection.Input)
        AddParameter("@EndDate", DbType.DateTime, EndDate, ParameterDirection.Input)
        AddParameter("@InvoiceNumber", DbType.String, Me.Number, ParameterDirection.Input)
        AddParameter("@QueryType", DbType.Int32, QueryType, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_Invoice"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

    Public Function ListByTicket(ByVal Serie As String, ByVal Number As String) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@SerieNumber", DbType.String, Serie, ParameterDirection.Input)
        AddParameter("@TicketNumber", DbType.String, Number, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_InvoiceByTicket"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

    Public Function ListByTicket1(ByVal Serie As String, ByVal Number As String) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@SerieNumber", DbType.String, Serie, ParameterDirection.Input)
        AddParameter("@TicketNumber", DbType.String, Number, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_InvoiceByTicket1"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

    Public Function ListInvoiceByNumber() As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@InvoiceNumber", DbType.String, Me.Number, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_InvoiceByNumber"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

    Private Sub PopulateHeader(ByVal Row As DataRow)
        Me.AgentID = Row.Item("EmpAgentID")
        Me.ExpirationDate = Row.Item("ExpirationDate")
        Me.InvoiceDate = Row.Item("InvoiceDate")
        Me.Number = Row.Item("InvoiceNumber")
        Me.CoinIATACode = Row.Item("CoinIATACode")
        If Not IsDBNull(Row.Item("Observation")) Then Me.Observations = Row.Item("Observation")
        Me.SalesManID = Row.Item("EmpSalesManID")
        If Not IsDBNull(Row.Item("SalesTypeId")) Then Me.SalesTypeId = Row.Item("SalesTypeId")
    End Sub

    Public Property TravelAgencyBranchId() As Integer
        Get
            Return mintTravelAgencyBranchId
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyBranchId = Value
        End Set
    End Property

    Public Function Cancel(ByVal bAnulTkt As Boolean, ByVal strUsuario As String, Optional activateRef As Boolean? = Nothing) As Boolean
        ' Anulacion de factura
        ' Cambia el estado de factura, cambia el estado de los detalles de  la factura, 
        'crea nota credito  con concepto de anulacion, actualiza stock de tiquetes 
        '(anulado), actualiza cartera
        ' 
        ' sp_upd_invoiceState
        ' sp_upd_invoiceDetailState
        ' sp_ins_CreditNote
        ' sp_upd_Stock
        ' sp_ins_movement
        ' sp_upd_balance
        Dim oDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter
        Dim strNoteNumber As String
        Dim noteId As Integer
        Dim invoiceEB As Boolean
        Dim isalkosto As New Boolean

        Dim res As New Boolean
        res = True
        api = New AmadeusApi.clsAmadeusApi()
        isalkosto = api.ExistTag("alkosto", "1")


        oDb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        oParams = New Collection
        AddTxParameterSptx("@InvoiceId", SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
        AddTxParameterSptx("@ANULTKT", SqlDbType.Bit, bAnulTkt, 1, ParameterDirection.Input)
        '        AddTxParameterSptx("@NOTENUMBER", SqlDbType.VarChar, "          ", 15, ParameterDirection.InputOutput)
        ' add manuel

        AddTxParameterSptx("@isAlkosto", SqlDbType.Int, IIf(isalkosto, 1, 0), 4, ParameterDirection.Input)

        AddTxParameterSptx("@haveConsecutive", SqlDbType.Int, 1, 4, ParameterDirection.Output)

        AddTxParameterSptx("@NOTENUMBER", SqlDbType.VarChar, Me.NoteNumber, 15, ParameterDirection.InputOutput)
        AddTxParameterSptx("@blnManual", SqlDbType.Bit, Me.Manual, 1, ParameterDirection.Input)

        'Mario 25102005
        AddTxParameterSptx("@NullDate", SqlDbType.DateTime, Date.Now, 25, ParameterDirection.Input)
        AddTxParameterSptx("@estacion", SqlDbType.VarChar, Me.Estacion, 50, ParameterDirection.Input)

        'CJaramillo - Se incluye el id de la nota generada
        AddTxParameterSptx("@NOTEID", SqlDbType.Int, 0, 0, ParameterDirection.Output)
        AddTxParameterSptx("@ElectronicBilling", SqlDbType.Bit, False, 1, ParameterDirection.Output)


        If oDb.OpenCx_Tx Then
            oDb.BeginTrans()
            Try
                oDb.SPName = "SP_UPD_INS_CANCEL_INVOICE"
                oDb.ExecuteSP_Tx(oParams, False)

                'CJaramillo (oParams.Count - 4) se cambia por (4)
                objParameter = oParams.Item(4)
                Me.haveConsecutive = IIf(IsNothing(objParameter.Value) Or objParameter.Value.ToString.Equals(""), 1, objParameter.Value)
                If haveConsecutive = 1 Then

                    'CJaramillo (oParams.Count - 3) se cambia por (5)
                    objParameter = oParams.Item(5)
                    strNoteNumber = objParameter.Value

                    objParameter = oParams.Item(9)
                    noteId = objParameter.Value

                    objParameter = oParams.Item(10)
                    invoiceEB = objParameter.Value

                    objAuditoria = New LogAuditoria.clsLog

                    objAuditoria.DocumentValue = strNoteNumber
                    objAuditoria.TypeCode = 1
                    objAuditoria.User = strUsuario
                    objAuditoria.UdlFileName = Me.UdlFileName

                    objAuditoria.Save()

                    objAuditoria = Nothing

                    'Devuelvo el numero de nota generado
                    Me.NoteNumber = strNoteNumber

                    'CJaramillo - Se tiene en cuenta la generacion del UUID en la anulacion de la factura
                    Dim alkosto As Boolean = False
                    Dim uuid As String = ""
                    If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                        If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                            alkosto = True
                        End If
                    End If

                    If activateRef Then

                        oDb.SPName = "UPDATE_STATE_REFERENCE_BY_INVOICE_CANCELED"
                        oParams = New Collection
                        AddTxParameterSptx("@invoiceid", SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
                        oDb.ExecuteSP_Tx(oParams, False)

                    End If
                    objNote = New Billing.clsNote()
                    If Not GenerateCreditNote(oDb, strNoteNumber, noteId, invoiceEB, objNote, alkosto, uuid) Then
                        oDb.RollBackTrans()
                        res = False
                    Else
                        oDb.CommmitTrans()
                        Try


                            If uuid <> "" Then
                                objNote.generateQrImage(objNote.IdNote, True, alkosto, uuid)
                            End If
                            If alkosto AndAlso _phase = 2 Then
                                objNote.NumberNote = NoteNumber
                                objNote.Id = noteId
                                objNote.Phase = _phase
                                objNote.ContingencyValue = _ContingencyValue
                                objNote.SendXMLNotes()
                            End If
                            'objNote.generateQrImage(objNote.IdNote, True, alkosto, uuid)
                        Catch ex As Exception
                            MsgBox("Error generando QR: " & ex.Message)
                        End Try
                    End If
                    'Antes
                    'oDb.CommmitTrans()
                Else

                    res = False
                End If
                Return res
            Catch ex As Exception
                oDb.RollBackTrans()
                Return False
            End Try
        End If
        Return True
    End Function
    Public Function GenerateCreditNote(oDb As DB_Component_V2.DataBaseCompV2.clsDbOperation, noteNumber As String, noteId As Integer, invoiceEB As Boolean, ByVal objNote As Billing.clsNote, ByVal alkosto As Boolean, ByRef uuid As String) As Boolean
        'Dim objNote As Billing.clsNote
        Try

            'objNote = New Billing.clsNote()
            objNote.UdlFileName = mstrUdlFileName
            'CJaramillo [EB] Se asigna la nota causa 1
            objNote.NoteCause = 1
            objNote.NoteType = Billing.clsNote.enNoteType.Credit  'enNoteType.Credit
            objNote.NumberNote = noteNumber
            objNote.IdNote = noteId
            objNote.Id = noteId
            objNote.IsElectronic_EB = invoiceEB
            'Return objNote.GenerateUUID(oDb, True)
            'uuid = onotes.GeneraCUFE(idnote)
            'clear_uuid = onotes.GeneraClearUUID(idnote)
            'onotes.GenerateQR(uuid, clear_uuid, idnote, "Crédito")

            'CJaramillo 13/02/2019 Se valida si la factura elecctronica se encuentra habilitada
            If Integra_Base.GlobalVars.MblnhandledEB Then
                objNote.Phase = _phase
                If Not objNote.GenerateUUIDV2(oDb, True, alkosto, uuid) Then
                    'oDb.RollBackTrans()
                    Return False
                Else

                    objNote.Uuid = uuid

                    Return True
                End If
            Else
                Return True
            End If


        Catch ex As Exception
            Throw ex
        End Try

    End Function

    Public Property NoteNumber() As String
        Get
            Return mstrNotenumber
        End Get
        Set(ByVal Value As String)
            mstrNotenumber = Value
        End Set
    End Property

    Public Property HaveConsecutive_ As Short
        Get
            Return haveConsecutive
        End Get
        Set(value As Short)
            haveConsecutive = value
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

    Public Property AccountDocumentId As Integer
        Get
            Return _accountDocumentId
        End Get
        Set(value As Integer)
            _accountDocumentId = value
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

    Public Function ValidateCustomerInvoice(Customer As Integer) As Boolean
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@ThirdPartyId", DbType.Int32, Customer, ParameterDirection.Input)
        AddParameter("@Exist", DbType.Boolean, 0, ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_VerifyCCustomer"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then
            Return objParameters.Item(2).value
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return False
        End If

    End Function


    Public Function ValidateQRInvoice(InvoiceID As Integer) As Boolean
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@InvoiceId", DbType.Int32, InvoiceID, ParameterDirection.Input)
        AddParameter("@Exist", DbType.Boolean, 0, ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_VerifyInvoiceQC"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then
            Return objParameters.Item(2).value
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return False
        End If

    End Function



    Public Function DuplicateInvoiceNumber(ByVal Accid As Integer) As Boolean
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@intTravelAgyBranchID", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@AccID", DbType.Int32, Accid, ParameterDirection.Input)
        AddParameter("@Exist", DbType.Boolean, 0, ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ExistNextInvoiceNumber"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then
            Return objParameters.Item(3).value
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return False
        End If

    End Function

    Public Function ResFEInvoiceNumber() As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@intTravelAgyBranchID", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@Exist", DbType.Int16, 0, ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_VerifyResFEInvoice"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then
            Return objParameters.Item(2).value
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return 0
        End If

    End Function

    Public Function ResFEInvoiceNumberContigency() As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@intTravelAgyBranchID", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@Exist", DbType.Int16, 0, ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_VerifyResFEInvoiceContingencia"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then
            Return objParameters.Item(2).value
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return 0
        End If

    End Function
    Public Function ListReportsInvoiceBalance(ByVal intReportType As Integer, ByVal intOrderBy As Integer,
                    ByVal intGroupBy As Integer, ByVal intAnalisis As Integer, ByVal intRangeOfAgePortofolioID As Integer, ByVal intTravelAgencyBranchID As Integer,
                    ByVal intTravelAgencyID As Integer, ByVal intDesdeThirdPartyID As Integer, ByVal intHastaThirdPartyID As Integer, ByVal intThridPartyTypeID As Integer,
                    ByVal strDateCorte As String) As DataSet

        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation


        objParameters = New Collection

        AddParameter("@intTravelAgyBranchID", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@intReportType", DbType.Int32, intReportType, ParameterDirection.Input)
        AddParameter("@intOrderBy", DbType.Int32, intOrderBy, ParameterDirection.Input)
        AddParameter("@intAnalisis", DbType.Int32, intAnalisis, ParameterDirection.Input)
        AddParameter("@intRangeOfAgePortofolioID", DbType.Int32, intRangeOfAgePortofolioID, ParameterDirection.Input)
        AddParameter("@intTravelAgencyID", DbType.Int32, intTravelAgencyID, ParameterDirection.Input)
        AddParameter("@intDesdeThirdPartyID", DbType.Int32, intDesdeThirdPartyID, ParameterDirection.Input)
        AddParameter("@intHastaThirdPartyID", DbType.Int32, intHastaThirdPartyID, ParameterDirection.Input)
        AddParameter("@intThridPartyTypeID", DbType.Int32, intThridPartyTypeID, ParameterDirection.Input)
        AddParameter("@strDateCorte", DbType.String, strDateCorte, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListReportsInvoiceBalance"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If

    End Function

    Public Function ListInvoiceBalance(ByVal intThirdPartyTypeID As Integer,
                                       ByVal strFirstName As String,
                                       ByVal strLastName As String,
                                       ByVal strDocumentNumber As String,
                                       ByVal strInvoiceNumber As String,
                                       ByVal intCustomerTypeID As Integer) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intTravelAgyBranchID", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@intThridPartyTypeID", DbType.Int32, intThirdPartyTypeID, ParameterDirection.Input)
        AddParameter("@strFirstName", DbType.String, strFirstName, ParameterDirection.Input)
        AddParameter("@strLastName", DbType.String, strLastName, ParameterDirection.Input)
        AddParameter("@strDocumentNumber", DbType.String, strDocumentNumber, ParameterDirection.Input)
        AddParameter("@strInvoiceNumber", DbType.String, strInvoiceNumber, ParameterDirection.Input)
        AddParameter("@intCustomerType", DbType.Int32, intCustomerTypeID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        objDatabase.SPName = "sp_ListInvoiceBalance"

        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

    Public Function LoadClosingDate() As Object
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Const INVOICE As Integer = 1
        Dim dr As SqlClient.SqlDataReader
        Dim ClosingDate As Date
        objParameters = New Collection

        AddParameter("@TRAVELAGENCYBRANCHID", DbType.Int64, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@DOCUMENTID", DbType.Int64, INVOICE, ParameterDirection.Input)

        odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        odb.SPName = "SP_LOAD_DOCUMENTCLOSINGDATE"
        odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
        If odb.ExecuteSP(objParameters) Then
            dr = odb.SqlDataReader
            If dr.Read Then
                ClosingDate = dr.Item("ClosingDate")
                dr = Nothing
                odb = Nothing
                Return ClosingDate
            Else
                Return Nothing
            End If
        Else
            Return Nothing
        End If

    End Function

    Public Function LoadResFE() As Object
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Const INVOICE As Integer = 1
        Dim dr As SqlClient.SqlDataReader
        Dim ResFE As String
        objParameters = New Collection

        AddParameter("@TravelAgencyBranchId", DbType.Int64, mintTravelAgencyBranchId, ParameterDirection.Input)
        odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        odb.SPName = "FE_VerifyResFE"
        odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
        If odb.ExecuteSP(objParameters) Then
            dr = odb.SqlDataReader
            If dr.Read Then
                ResFE = dr.Item("ResFE")
                dr = Nothing
                odb = Nothing
                Return ResFE
            Else
                Return Nothing
            End If
        Else
            Return Nothing
        End If

    End Function

    Public Function LoadResFEContingency() As Object
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Const INVOICE As Integer = 1
        Dim dr As SqlClient.SqlDataReader
        Dim ResFE As String
        objParameters = New Collection

        AddParameter("@TravelAgencyBranchId", DbType.Int64, mintTravelAgencyBranchId, ParameterDirection.Input)
        odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        odb.SPName = "FE_VerifyResFEContigency"
        odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
        If odb.ExecuteSP(objParameters) Then
            dr = odb.SqlDataReader
            If dr.Read Then
                ResFE = dr.Item("ResFE")
                dr = Nothing
                odb = Nothing
                Return ResFE
            Else
                Return Nothing
            End If
        Else
            Return Nothing
        End If

    End Function
    Public Function SaveBillingClosing(ByVal NewDate As Date, ByVal strusuario As String) As Boolean
        Dim objAuditoria As LogAuditoria.clsLog

        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Const INVOICE As Integer = 1
        Dim dr As SqlClient.SqlDataReader
        Dim ClosingDate As Date
        objParameters = New Collection

        AddParameter("@TRAVELAGENCYBRANCHID", DbType.Int64, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@DOCUMENTID", DbType.Int64, INVOICE, ParameterDirection.Input)
        AddParameter("@NEWDATE", DbType.Date, NewDate, ParameterDirection.Input)

        odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        odb.SPName = "SP_UPD_DOCUMENTCLOSINGDATE"
        odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        If odb.ExecuteSP(objParameters) Then
            objAuditoria = New LogAuditoria.clsLog

            objAuditoria.DocumentValue = NewDate
            objAuditoria.TypeCode = 209
            objAuditoria.User = strusuario
            objAuditoria.UdlFileName = Me.UdlFileName

            objAuditoria.Save()

            objAuditoria = Nothing
            Return True
        Else
            Return False
        End If
    End Function

    Public Function ExistMovement(ByVal InvoiceId As Integer) As Integer

        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@INVOICEID", DbType.Int64, InvoiceId, ParameterDirection.Input)
        AddParameter("@EXIST", DbType.Int64, 0, ParameterDirection.InputOutput)


        odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        odb.SPName = "SP_EXIST_INVOICEMOVEMENT"
        odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        If odb.ExecuteSP(objParameters) Then
            Return objParameters.Item(2).VALUE
        Else
            Return 0
        End If


    End Function

    Public Function getNoteId() As Integer
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim idnote As String = ""
        objParameters = New Collection

        AddParameter("@notenumber", DbType.String, Me.NoteNumber, ParameterDirection.Input)


        odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        odb.SPName = "FE_loadNoteId"
        odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If odb.ExecuteSP(objParameters) Then
            idnote = odb.Dataset.Tables(0).Rows(0)("ID").ToString
        End If
        Return IIf(IsNumeric(idnote), Integer.Parse(idnote), 0)
    End Function

    Public Function ValidateToPrint(ByVal ininumb As String, ByVal finalnum As String, ByVal branchid As String, ByVal prefix As String) As DataSet


        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        Dim ds_states As New DataSet()
        objParameters = New Collection
        Try



            AddParameter("@initnumber", DbType.String, ininumb, ParameterDirection.Input)
            AddParameter("@finalnumber", DbType.String, finalnum, ParameterDirection.Input)
            AddParameter("@branchid", DbType.Int32, branchid, ParameterDirection.Input)
            AddParameter("@prefix", DbType.String, prefix, ParameterDirection.Input)


            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            odb.SPName = "FE_LoadStatePrint"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            If odb.ExecuteSP(objParameters) Then
                ds_states = odb.Dataset


            End If


        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
        Return ds_states
    End Function
End Class ' END CLASS DEFINITION clsInvoice
