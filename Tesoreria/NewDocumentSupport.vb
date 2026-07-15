Imports DB_Component_V2
Imports DB_Component_V2.DataBaseCompV2
Imports IntegraElectronicBilling
Imports IntegraServices.Mercado
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Linq
Imports System.Xml
Imports WebServiceSupplierEB


Namespace Tesoreria
    Public Class NewDocumentSupport

#Region "Variables"

        Private oParams As Collection
        Private mudlFile As String
        Private objParameters As Collection
        Private objAuditoria As LogAuditoria.clsLog
        Private strDocumentNumber As String = ""
        Private intBusqueda As Integer
        Private strCheckNumber As String = ""
        Private mintAgencyBranchID As Integer
        Private intAccountingDocumentID As Integer
        Private strMoneda As String
        ' para guardar
        Private intThirdPartyID As Integer
        Private mdatInitialDate As DateTime ' tambien fecha egreso
        Private decTRM As Decimal
        Private strCuenta As String
        Private decValor As Decimal
        Private blnEfectivo As Integer
        Private intChequeId As Integer
        Private mdatFinalDate As DateTime   ' también fecha de cheque
        Private strBeneficiario As String = ""
        Private strObservacion As String
        Private dsPagos As DataSet      'las facturas de cartera proveedor 

        'dataset para guardar documentos soporte
        Private mdsPaymentDetail As DataSet
        Private mdsTaxesDetail As DataSet
        Private mdsProductsDocument As DataSet

        Dim colDetailParam As Collection
        Dim colDetailParamTaxes As Collection
        Dim colDetailParamPays As Collection
        Dim colCountable As Collection



        Private strnumeroDocumento As String
        Private idSupplierDocFiledetails As Integer
        Public idInvoice As Integer
        Private idInvoiceDocDetails As Integer
        Private Cufe As String
        Private mintId As Integer

        Private objParametersRegistriesDetails As Collection

        Private dsContab As DataSet
        Private dsComision As DataSet
        Private dsDeposito As DataSet
        Private datVence As DateTime

        Private strUsuario As String
        Private intBankId As Integer
        Private intEgreso As Integer
        Private blnAnulaCheque As Boolean
        Private strNumeroEgreso As String
        Private dsCruce As DataSet

        Private mstrNotenumber As String
        Private mstrNoteId As Integer
        Private haveConsecutive As Integer
        Private CUFENote As New Integra_Base.Integra_Base.CUFE
        Private nit As String
        Private mstrCufeuuii As String
        Private mstrClearuuii As String
        Private mstrExiste As String
        Private acumuladoSemanal As Boolean




#End Region

#Region "Propertys"


        Private ObjElectronicBilling As ElectronicBilling
        Public Property ElectronicBilling() As ElectronicBilling
            Get
                Return ObjElectronicBilling
            End Get
            Set(ByVal value As ElectronicBilling)
                ObjElectronicBilling = value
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

        Public Property Cruce() As DataSet
            Get
                Return dsCruce
            End Get
            Set(ByVal Value As DataSet)
                dsCruce = Value
            End Set
        End Property


        Public Property NumeroEgreso() As String
            Get
                Return strNumeroEgreso
            End Get
            Set(ByVal Value As String)
                strNumeroEgreso = Value
            End Set
        End Property



        Public Property Vence() As DateTime
            Get
                Return datVence
            End Get
            Set(ByVal Value As DateTime)
                datVence = Value
            End Set
        End Property

        Public Property Deposito() As DataSet
            Get
                Return dsDeposito
            End Get
            Set(ByVal Value As DataSet)
                dsDeposito = Value
            End Set
        End Property


        Public Property Comision() As DataSet
            Get
                Return dsComision
            End Get
            Set(ByVal Value As DataSet)
                dsComision = Value
            End Set
        End Property

        Public Property AnulaCheque() As Boolean
            Get
                Return blnAnulaCheque
            End Get
            Set(ByVal value As Boolean)
                blnAnulaCheque = value
            End Set
        End Property

        Public Property Egreso() As Integer
            Get
                Return intEgreso
            End Get
            Set(ByVal value As Integer)
                intEgreso = value
            End Set
        End Property

        Public Property BankId() As Integer
            Get
                Return intBankId
            End Get
            Set(ByVal value As Integer)
                intBankId = value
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

        Public Property Contab() As DataSet
            Get
                Return dsContab
            End Get
            Set(ByVal Value As DataSet)
                dsContab = Value
            End Set
        End Property

        Public Property Observacion() As String
            Get
                Return strObservacion
            End Get
            Set(ByVal Value As String)
                strObservacion = Value
            End Set
        End Property

        Public Property ChequeId() As Integer
            Get
                Return intChequeId
            End Get
            Set(ByVal value As Integer)
                intChequeId = value
            End Set
        End Property

        Public Property Efectivo() As Integer
            Get
                Return blnEfectivo
            End Get
            Set(ByVal value As Integer)
                blnEfectivo = value
            End Set
        End Property

        Public Property ValorNeto() As Decimal
            Get
                Return decValor
            End Get
            Set(ByVal value As Decimal)
                decValor = value
            End Set
        End Property

        Public Property Cuenta() As String
            Get
                Return strCuenta
            End Get
            Set(ByVal Value As String)
                strCuenta = Value
            End Set
        End Property

        Public Property TRM() As Decimal
            Get
                Return decTRM
            End Get
            Set(ByVal value As Decimal)
                decTRM = value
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

        Public Property ThirdPartyID() As Integer
            Get
                Return intThirdPartyID
            End Get
            Set(ByVal value As Integer)
                intThirdPartyID = value
            End Set
        End Property

        Public Property AccountingDocumentID() As Integer
            Get
                Return intAccountingDocumentID
            End Get
            Set(ByVal value As Integer)
                intAccountingDocumentID = value
            End Set
        End Property

        Public Property AgencyBranchID() As Integer
            Get
                Return mintAgencyBranchID
            End Get
            Set(ByVal value As Integer)
                mintAgencyBranchID = value
            End Set
        End Property

        Public Property Pagos() As DataSet
            Get
                Return dsPagos
            End Get
            Set(ByVal Value As DataSet)
                dsPagos = Value
            End Set
        End Property

        Public Property Beneficiario() As String
            Get
                Return strBeneficiario
            End Get
            Set(ByVal Value As String)
                strBeneficiario = Value
            End Set
        End Property

        Public Property CheckNumber() As String
            Get
                Return strCheckNumber
            End Get
            Set(ByVal Value As String)
                strCheckNumber = Value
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

        Public Property DocumentNumber() As String
            Get
                Return strDocumentNumber
            End Get
            Set(ByVal Value As String)
                strDocumentNumber = Value
            End Set
        End Property

        Public Property InitialDate() As DateTime
            Get
                Return mdatInitialDate
            End Get
            Set(ByVal Value As DateTime)
                mdatInitialDate = Value
            End Set
        End Property

        Public Property FinalDate() As DateTime
            Get
                Return mdatFinalDate
            End Get
            Set(ByVal Value As DateTime)
                mdatFinalDate = Value
            End Set
        End Property

        Public Property udlFile() As String
            Get
                Return mudlFile
            End Get
            Set(ByVal Value As String)
                mudlFile = Value
            End Set
        End Property

        Public Property NoteNumber() As String
            Get
                Return mstrNotenumber
            End Get
            Set(ByVal Value As String)
                mstrNotenumber = Value
            End Set
        End Property

        Public Property NoteId() As Integer
            Get
                Return mstrNoteId
            End Get
            Set(ByVal Value As Integer)
                mstrNoteId = Value
            End Set
        End Property

        Public Property CUFEUUII() As String
            Get
                Return mstrCufeuuii
            End Get
            Set(ByVal Value As String)
                mstrCufeuuii = Value
            End Set
        End Property

        Public Property Clear_UUID() As String
            Get
                Return mstrClearuuii
            End Get
            Set(ByVal Value As String)
                mstrClearuuii = Value
            End Set
        End Property

        Public Property Existe() As Integer
            Get
                Return mstrExiste
            End Get
            Set(ByVal Value As Integer)
                mstrExiste = Value
            End Set
        End Property

        Public Property Acumulado() As Boolean
            Get
                Return acumuladoSemanal
            End Get
            Set(ByVal Value As Boolean)
                acumuladoSemanal = Value
            End Set
        End Property



#End Region

#Region "Methods"

        '''''''''''''''''''''''''''''''''''''''
        '  factura proveedor
        '    Public Function AnulaFactura() As String

        '        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        '        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        '        objDatabase.SPName = "sp_AnulaFactura"
        '        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        '        objParameters = New Collection

        '        AddParameter("@intEgreso", DbType.Int32, Me.Egreso, ParameterDirection.Input)
        '        AddParameter("@intError", DbType.String,
        '"                                                                                         ",
        'ParameterDirection.InputOutput)

        '        If objDatabase.ExecuteSP(objParameters) Then
        '            Return objParameters.Item(2).Value
        '        Else
        '            Throw New System.Exception(objDatabase.ErrorNumber.ToString +
        '      " " + objDatabase.ErrorDescription)
        '            Return objParameters.Item(2).Value
        '        End If
        '    End Function
        Public Function LoadResFE() As Object
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dr As SqlClient.SqlDataReader
            Dim ResFE As String
            objParameters = New Collection

            AddParameter("@TravelAgencyBranchId", DbType.Int64, Me.AgencyBranchID.ToString(), ParameterDirection.Input)
            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            odb.SPName = "FE_VerifyResSupportDoc"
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
        Public Function ResFEInvoiceNumber() As Integer
            Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objParameters = New Collection
            AddParameter("@intTravelAgyBranchID", DbType.Int32, Me.AgencyBranchID.ToString(), ParameterDirection.Input)
            AddParameter("@Exist", DbType.Int16, 0, ParameterDirection.InputOutput)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "FE_VerifyResSupportDocNumber"
            objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            If objDatabase.ExecuteSP(objParameters) Then
                Return objParameters.Item(2).value
            Else

                Return 0
            End If

        End Function
        Private Function AddTxParameterSptx(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As Object, ByVal size As Integer, ByVal Direction As Data.ParameterDirection)

            Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
            oParam.Value = Value
            oParam.Direction = Direction
            oParams.Add(oParam)

        End Function

        Private Function CreateInvoiceDetailParams(ByVal idproduct As Integer, ByVal fare As Decimal, ByVal farewithtaxes As Decimal, ByVal InvoiceID As Integer, ByVal TRM As Decimal, ByVal ThirdPartyID As Integer) As Collection

            oParams = New Collection
            AddTxParameterSptx("@idSupplierDocFiledetails", SqlDbType.Int, 0, 4, ParameterDirection.InputOutput)
            AddTxParameterSptx("@SubproducID", SqlDbType.Int, idproduct, 4, ParameterDirection.Input)
            AddTxParameterSptx("@Fare", SqlDbType.Decimal, fare, 4, ParameterDirection.Input)
            AddTxParameterSptx("@FareWithTaxes", SqlDbType.Decimal, farewithtaxes, 4, ParameterDirection.Input)
            AddTxParameterSptx("@intInvoiceID", SqlDbType.Int, InvoiceID, 4, ParameterDirection.Input)
            AddTxParameterSptx("@TRM", SqlDbType.Decimal, TRM, 4, ParameterDirection.Input)
            AddTxParameterSptx("@ThirdPartyID", SqlDbType.Int, ThirdPartyID, 4, ParameterDirection.Input)
            Return oParams
        End Function

        Private Function CreateInvoiceDetailParamsTaxes(ByVal idSupplierDocFiledetails As Integer, ByVal Idtaxes As Integer, ByVal Value As Decimal, ByVal Base As Decimal) As Collection

            oParams = New Collection
            AddTxParameterSptx("@SupplierFileDetailsID", SqlDbType.Int, idSupplierDocFiledetails, 4, ParameterDirection.Input)
            AddTxParameterSptx("@TaxID", SqlDbType.Int, Idtaxes, 4, ParameterDirection.Input)
            AddTxParameterSptx("@Value", SqlDbType.Decimal, Value, 4, ParameterDirection.Input)
            AddTxParameterSptx("@Base", SqlDbType.Decimal, Base, 4, ParameterDirection.Input)

            Return oParams
        End Function

        Private Function CreateInvoiceDetailParamsPays(ByVal idInvoice As Integer, ByVal idPayments As Integer, ByVal Value As Decimal) As Collection

            oParams = New Collection

            AddTxParameterSptx("@InvoiceID", SqlDbType.Int, idInvoice, 4, ParameterDirection.Input)
            AddTxParameterSptx("@PaymentMethodID", SqlDbType.Int, idPayments, 4, ParameterDirection.Input)
            AddTxParameterSptx("@Value", SqlDbType.Decimal, Value, 4, ParameterDirection.Input)

            Return oParams
        End Function

        Private Function CreateInvoiceCountable(ByVal idInvoice As Integer, ByVal ValueNet As Decimal) As Collection

            oParams = New Collection

            AddTxParameterSptx("@InvoiceID", SqlDbType.Int, idInvoice, 4, ParameterDirection.Input)
            AddTxParameterSptx("@ValueNet", SqlDbType.Decimal, ValueNet, 4, ParameterDirection.Input)

            Return oParams
        End Function

        Private Function SaveDepositsParam(ByVal documentNumber As String, ByVal saldo As Decimal, ByVal aplicado As Decimal, ByVal id As Integer, ByVal usuario As String) As Collection

            oParams = New Collection
            AddTxParameterSptx("@DocumentNumber", SqlDbType.VarChar, documentNumber, 50, ParameterDirection.Input)
            AddTxParameterSptx("@saldo", SqlDbType.Decimal, saldo, 4, ParameterDirection.Input)
            AddTxParameterSptx("@aplicado", SqlDbType.Decimal, aplicado, 4, ParameterDirection.Input)
            AddTxParameterSptx("@Id", SqlDbType.Int, id, 4, ParameterDirection.Input)
            AddTxParameterSptx("@usuario", SqlDbType.VarChar, usuario, 50, ParameterDirection.Input)
            Return oParams
        End Function

        Private Function SaveTempDepositsParam() As Collection

            oParams = New Collection
            AddTxParameterSptx("@invoiceIDDeposit", SqlDbType.Int, Me.idInvoice, 4, ParameterDirection.Input)
            AddTxParameterSptx("@strUsuario1", SqlDbType.VarChar, Me.Usuario, 50, ParameterDirection.Input)
            Return oParams
        End Function

        Private Function BackNoteDepositsParam() As Collection

            oParams = New Collection
            AddTxParameterSptx("@InvoiceID", SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
            Return oParams
        End Function

        Private Function GenerateNoteQRParam(cufeuuid As String, clear_uuid As String, idnote As Integer, ByVal tipo As String, codeNoteQR As String) As Collection

            oParams = New Collection

            AddTxParameterSptx("@noteid", SqlDbType.Int, idnote, 4, ParameterDirection.Input)
            AddTxParameterSptx("@uuid", SqlDbType.VarChar, cufeuuid, 300, ParameterDirection.Input)
            AddTxParameterSptx("@QRNotes", SqlDbType.Text, codeNoteQR, -1, ParameterDirection.Input)
            AddTxParameterSptx("@Clear_uuid", SqlDbType.VarChar, clear_uuid, 150, ParameterDirection.Input)
            AddTxParameterSptx("@tipo", SqlDbType.VarChar, tipo, 50, ParameterDirection.Input)
            Return oParams
        End Function



        Private Function CreateAccountingParam() As Collection

            oParams = New Collection
            AddTxParameterSptx("@invoiceID", SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
            Return oParams
        End Function

        'Private Function CreatefromdocumentsupportCountable(ByVal idInvo As Integer)

        '    idInvoice = AddTxParameterSptx("@InvoiceID", SqlDbType.Int, idInvo, 4, ParameterDirection.Input)

        '    Return idInvoice

        'End Function

        Public Function SaveDocumentSupport(ByVal gstrUsuario As String) As String
            DeleteDeposit()
            Dim oLog As LogAuditoria.clsLog
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim sinError As Boolean = True

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "SP_INS_INVOICE_DOCUMENT_SUPPORT"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@Id", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter("@InvoiceNumber", DbType.String, "", ParameterDirection.InputOutput)
            AddParameter("@CustomerThirdPartyId", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
            AddParameter("@InvoiceDate", DbType.DateTime, Me.InitialDate, ParameterDirection.Input)
            AddParameter("@ExpirationDate", DbType.DateTime, Me.InitialDate, ParameterDirection.Input)
            AddParameter("@CoinIATACode", DbType.String, Me.Moneda, ParameterDirection.Input)
            AddParameter("@Observation", DbType.String, Me.Observacion, ParameterDirection.Input)
            AddParameter("@EmpSalesmanId", DbType.Int32, 0, ParameterDirection.Input)
            AddParameter("@EmpAgentId", DbType.Int32, 0, ParameterDirection.Input)
            AddParameter("@TravelAgyBranchId", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
            AddParameter("@DocStateId", DbType.Int32, 1, ParameterDirection.Input)
            AddParameter("@CreatorUser", DbType.String, Me.strUsuario, ParameterDirection.Input)
            AddParameter("@Acumulado", DbType.Boolean, Me.Acumulado, ParameterDirection.Input)
            'AddParameter("@intError", DbType.Int32, 0, ParameterDirection.InputOutput)
            If objDatabase.OpenCx_Tx() Then
                objDatabase.BeginTrans()
                Try
                    If objDatabase.ExecuteSP_Tx(objParameters, False) Then
                        idInvoice = objParameters.Item(1).Value
                        Me.Id = objParameters.Item(1).Value
                        strnumeroDocumento = objParameters.Item(2).Value

                        Dim row As DataRow
                        For Each row In mdsProductsDocument.Tables("ProductsDocument").Rows
                            objDatabase.SPName = "sp_InsertDocInvoiceDetails"
                            colDetailParam = CreateInvoiceDetailParams(row.Item("IdProduct"), row.Item("Valor"), row.Item("Total"), Me.idInvoice, Me.TRM, Me.ThirdPartyID)
                            objDatabase.ExecuteSP_Tx(colDetailParam, False)
                            idInvoiceDocDetails = colDetailParam.Item(1).Value

                            Dim taxes As DataRow() = mdsTaxesDetail.Tables(0).Select(String.Format("ProductID={0}", CType(row.Item("IdProduct"), Integer)))

                            Dim rowtaxes As DataRow
                            For Each rowtaxes In taxes
                                objDatabase.SPName = "sp_InsertDocTaxesDetails"
                                colDetailParamTaxes = CreateInvoiceDetailParamsTaxes(idInvoiceDocDetails, rowtaxes.Item("TaxesID"), rowtaxes.Item("Amount"), rowtaxes.Item("Base"))
                                objDatabase.ExecuteSP_Tx(colDetailParamTaxes, False)
                            Next

                        Next


                        Dim rowPays As DataRow
                        For Each rowPays In mdsPaymentDetail.Tables("PaymentMethod").Rows
                            objDatabase.SPName = "sp_InsertDocPaymentsDetails"
                            colDetailParamPays = CreateInvoiceDetailParamsPays(idInvoice, rowPays.Item("PaymentMethodID"), rowPays.Item("Amount"))
                            objDatabase.ExecuteSP_Tx(colDetailParamPays, False)
                        Next


                        objDatabase.SPName = "sp_InsertDocCountable"
                        colCountable = CreateInvoiceCountable(idInvoice, ValorNeto)
                        objDatabase.ExecuteSP_Tx(colCountable, False)


                        ''Validar servicio innapsis 
                        Dim cufe As String = ""
                        Dim alkosto As Boolean = False

                        objDatabase.SPName = "SP_INS_COUNT_MOV_FROMDOCUMENTSUPPORT"
                        objDatabase.ExecuteSP_Tx(CreateAccountingParam, False)

                        '' llamar Deposito

                        If Me.dsDeposito IsNot Nothing And Me.dsDeposito.Tables(0).Rows.Count > 0 Then
                            If SaveDeposito(objDatabase) Then
                                If SaveDeposit(gstrUsuario, idInvoice, objDatabase) Then
                                    If Not GenerateCUFEV2(objDatabase, alkosto, cufe, 0) Then
                                        objDatabase.RollBackTrans()
                                        Return False
                                    Else

                                        Me.Cufe = cufe
                                        'objDatabase.CommmitTrans()
                                    End If
                                End If

                            End If
                        Else
                            If Not GenerateCUFEV2(objDatabase, alkosto, cufe, 0) Then
                                objDatabase.RollBackTrans()
                                Return False
                            Else

                                Me.Cufe = cufe
                                'objDatabase.CommmitTrans()
                            End If
                        End If

                    Else
                        objDatabase.RollBackTrans()
                        sinError = False
                        Return objDatabase.ErrorDescription
                        'Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)

                    End If

                    objDatabase.CommmitTrans()
                Catch ex As Exception
                    objDatabase.RollBackTrans()
                    sinError = False
                    Return ex.Message.ToString()

                Finally
                    objDatabase.CloseCx_Tx()
                    objDatabase = Nothing
                End Try
            End If



        End Function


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
                If (establishConnection(svcService, dsSupplier)) Then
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



                Return True
            Catch ex As Exception
                Throw ex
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
                odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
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

        Private Function generaCUFE(ByVal dsSupplier As DataSet, ByVal svcService As SvcElectronicBilling, odb As clsDbOperation, ByRef cufe As String, ByRef message As String) As Boolean
            Try
                'Dim CUFE As String
                Dim ClearCUFE As String
                DefineSupplierEB(Me.Id, True, dsSupplier, svcService, odb)
                cufe = ElectronicBilling.GenerateCUFEDocSupport(odb)
                ClearCUFE = Me.GeneraClearCUFE(Me.Id)
                Me.GeneraQR(Me.Id, cufe, ClearCUFE)
                Return True
            Catch ex As Exception
                'message=ex.Message & "/" & ex.InnerException.ToString()
                message = ex.Message
                MsgBox(ex.Message & "/" & ex.InnerException.ToString())
                Throw ex
            End Try
        End Function

        'Private Sub generateCufeQr()
        '    Dim CUFE As String
        '    Dim ClearCUFE As String
        '    ClearCUFE = Me.GeneraClearCUFE(Me.Id)
        '    CUFE = Me.generaCUFE(Me.Id) 'llamado 2
        '    Me.GeneraQR(Me.Id, CUFE, ClearCUFE) 'llamado 2
        'End Sub
        ''' <summary>
        ''' Instacia el servicio del proveedor a utilizar
        ''' </summary>
        ''' <param name="documentId"></param>
        ''' <param name="invoice"></param>
        ''' <param name="dsSupplier"></param>
        ''' <param name="svcService"></param>
        ''' 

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

                'odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                'odb.SPName = "FE_ConsultarDocSupportCUFE"
                odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                odb.SPName = "FE_ConsultarDocSupportClearCUFE"
                odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
                If odb.ExecuteSP(objParameters) Then
                    dr = odb.SqlDataReader
                    If dr.Read Then
                        Return dr.Item("NumeroDocumento").ToString() &
                           dr.Item("FechaDocumentoSoporte").ToString() &
                           dr.Item("ValorDoc").ToString() &
                           dr.Item("ValImps").ToString() &
                           dr.Item("ValorOtrosImp").ToString() &
                           dr.Item("ValDocImp").ToString() &
                           dr.Item("TipoDocIdent") &
                           dr.Item("DocIdent").ToString() &
                           dr.Item("NumeroResDocSup").ToString() &
                           dr.Item("NitFacturador").ToString()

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
                'AddParameter("@phase", DbType.Int32, _phase, ParameterDirection.Input)

                odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                odb.SPName = "FE_GenerateQRdataDocSupport"
                odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
                If odb.ExecuteSP(objParameters) Then
                    dr = odb.SqlDataReader
                    If dr.Read Then
                        QR.InvoiceNumber = dr.Item("NumeroDocSoporte").ToString
                        QR.DateInvoice = dr.Item("FechaDocSoporte")
                        QR.InvoiceValue = dr.Item("ValorDoc")
                        QR.Nit = dr.Item("Nit")
                        QR.DocumentNumber = dr.Item("DocIdent")
                        QR.TaxValue = dr.Item("ValImps")
                        QR.OtherTaxValue = dr.Item("ValorOtrosImp")
                        QR.OtherTaxesValue = dr.Item("ValDocImp")
                        QR.HourInv = dr.Item("HorDoc").ToString()
                        QR.Urlqr = dr.Item("UrlQr").ToString()
                        'If _phase = 2 Then
                        '    'QR.HourInv = dr.Item("HorFac").ToString()
                        '    
                        'End If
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
                odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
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



#Region "Depositos Documento Soporte"
        ''' <summary>
        ''' Guarda el deposito que pueda tener el proveedor
        ''' </summary>
        ''' 
        ''' Carga los depositos que tiene el proveedor
        Private Function SaveDeposito(ByVal objDatabase As DataBaseCompV2.clsDbOperation)
            Dim row As DataRow
            Dim resultado As Boolean = True
            For Each row In Me.dsDeposito.Tables(0).Rows
                If row.Item("aplicado") > 0 Then

                    objDatabase.SPName = "sp_InsertTempDeposito"


                    objParameters = SaveDepositsParam(row.Item("DocumentNumber").ToString(), row.Item("saldo"), row.Item("aplicado"), row.Item("id"), row.Item("usuario"))



                    If objDatabase.ExecuteSP_Tx(objParameters, False) Then
                        resultado = True
                    Else
                        Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                          " " + objDatabase.ErrorDescription)
                    End If
                End If
            Next

            Return resultado
        End Function

        ''' Guarda los depositos que tiene el proveedor
        Private Function SaveDeposit(ByVal gstrUsuario As String, ByVal idInvoice As Integer, ByVal odb As DataBaseCompV2.clsDbOperation)
            Dim oLog As LogAuditoria.clsLog

            odb.SPName = "sp_DepositDocSupportSave"

            objParameters = SaveTempDepositsParam()


            If odb.ExecuteSP_Tx(objParameters, False) Then
                Return True
            Else
                Throw New System.Exception(odb.ErrorNumber.ToString +
                          " " + odb.ErrorDescription)
            End If

            Return True
        End Function

        ''' Elimina los depositos que tiene el proveedor de la tabla TEMPDEPOSITS
        Private Function DeleteDeposit()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_DeleteTempDepositDocSupport"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection
            AddParameter("@Usuario", DbType.String, Me.Usuario, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)
            End If

        End Function
#End Region


        Public Sub generateGraphicRepresentation(ByVal type As Integer, ByVal archivo As Byte(), ByVal ContigencyValue As Integer,
                                             strNombrePDF As String)
            Try

                If Not IsNothing(ElectronicBilling) Then
                    If ElectronicBilling.Cufe <> "" And Not IsNothing(ElectronicBilling.Cufe) Then

                        ElectronicBilling.StrNombrePDF = strNombrePDF
                        ElectronicBilling.DocumentType = 83
                        ElectronicBilling.SendGraphicRepresentation(type, archivo, True)
                    End If
                End If

            Catch ex As Exception
                Throw ex
            End Try
        End Sub


#Region "ANULACION DOCUMENTO SOPORTE"

        '' VALIDA SI ESE DOCUMENTO SOPORTE TIENE ALGUN OTRO DOCUMENTO O NOTA FISCAL QUE LO ESTE AFECTANDO
        Public Function ExistMovement(ByVal InvoiceID As Integer) As Integer

            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection

            AddParameter("@INVOICEID", DbType.Int64, InvoiceID, ParameterDirection.Input)
            AddParameter("@EXIST", DbType.Int64, 0, ParameterDirection.InputOutput)


            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            odb.SPName = "SP_EXIST_INVOICEMOVEMENT_DOCUMENTSUPPORT"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If odb.ExecuteSP(objParameters) Then

                Return objParameters.Item(2).VALUE '"@EXIST"

            Else
                Return 0
            End If


        End Function

        ''ANULA LA FACTURA CON SP GRANDE
        Public Function Cancel(ByVal strUsuario As String) As Boolean
            ' Anulacion de factura
            ' Cambia el estado de factura, cambia el estado de los detalles de  la factura, 
            'crea nota credito  con concepto de anulacion,  actualiza cartera

            Dim oDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim objAuditoria As LogAuditoria.clsLog
            Dim objParameter As SqlClient.SqlParameter
            Dim strNoteNumber As String
            Dim noteId As Integer
            Dim invoiceEB As Boolean

            Dim res As New Boolean
            res = True

            oDb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            oParams = New Collection
            AddTxParameterSptx("@INVOICEID", SqlDbType.Int, Me.Id, 4, ParameterDirection.Input)
            AddTxParameterSptx("@haveConsecutive", SqlDbType.Int, 1, 4, ParameterDirection.Output)
            AddTxParameterSptx("@NOTENUMBER", SqlDbType.VarChar, "", 15, ParameterDirection.Output)
            AddTxParameterSptx("@NullDate", SqlDbType.DateTime, Date.Now, 25, ParameterDirection.Input)
            AddTxParameterSptx("@NOTEID", SqlDbType.Int, 0, 0, ParameterDirection.Output)
            AddTxParameterSptx("@ElectronicBilling", SqlDbType.Bit, False, 1, ParameterDirection.Output)


            If oDb.OpenCx_Tx Then
                oDb.BeginTrans()
                Try
                    oDb.SPName = "SP_UPD_INS_CANCEL_INVOICE_DOC_SUPPORT"
                    oDb.ExecuteSP_Tx(oParams, False)
                    objParameter = oParams.Item(2)

                    Me.haveConsecutive = IIf(IsNothing(objParameter.Value) Or objParameter.Value.ToString.Equals(""), 1, objParameter.Value)
                    If haveConsecutive = 1 Then

                        objParameter = oParams.Item(3)
                        strNoteNumber = objParameter.Value

                        objParameter = oParams.Item(5)
                        noteId = objParameter.Value

                        objParameter = oParams.Item(6)
                        invoiceEB = objParameter.Value

                        objAuditoria = New LogAuditoria.clsLog

                        objAuditoria.DocumentValue = strNoteNumber
                        objAuditoria.TypeCode = 1
                        objAuditoria.User = strUsuario
                        objAuditoria.UdlFileName = Me.udlFile

                        objAuditoria.Save()

                        objAuditoria = Nothing

                        'Devuelvo el numero de nota generado
                        Me.NoteNumber = strNoteNumber
                        Me.NoteId = noteId

                        'Se tiene en cuenta la generacion del UUID en la anulacion de la factura

                        Dim cufeuuid As String = ""



                        If Not GenerateCreditNote(oDb, cufeuuid) Then

                            oDb.RollBackTrans()
                            res = False
                        Else

                            Try

                                If Me.Existe = 1 Then
                                    If BackDeposits(oDb) Then
                                        Try

                                            If Me.CUFEUUII <> "" Then
                                                generateNoteQrImage(Me.NoteId, Me.CUFEUUII, oDb)
                                            End If


                                        Catch ex As Exception
                                            MsgBox("Error generando QR: " & ex.Message)
                                            oDb.RollBackTrans()
                                            res = False
                                        End Try
                                    Else
                                        oDb.RollBackTrans()
                                        res = False
                                    End If

                                Else
                                    Try

                                        If Me.CUFEUUII <> "" Then
                                            generateNoteQrImage(Me.NoteId, Me.CUFEUUII, oDb)
                                        End If


                                    Catch ex As Exception
                                        MsgBox("Error generando QR: " & ex.Message)
                                        oDb.RollBackTrans()
                                        res = False
                                    End Try

                                End If

                            Catch ex As Exception

                                oDb.RollBackTrans()
                                res = False

                            End Try

                            If res Then
                                oDb.CommmitTrans()
                            End If



                        End If
                        'Antes
                        'oDb.CommmitTrans()
                    Else

                        res = False
                    End If
                    'Return res
                Catch ex As Exception
                    oDb.RollBackTrans()
                    res = False
                    Throw ex
                End Try
            End If


            Return res
        End Function

        Private Function BackDeposits(ByVal objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation)

            Dim oLog As LogAuditoria.clsLog
            objDatabase.SPName = "SP_BackDeposit_DocumentSupport"
            Dim resultado As Boolean = False

            objParameters = BackNoteDepositsParam()


            If objDatabase.ExecuteSP_Tx(objParameters, False) Then
                MsgBox("Depósitos reintegrados", MsgBoxStyle.OkOnly, "")
                resultado = True
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                      "Error reintegrando Depositos " + objDatabase.ErrorDescription)
            End If

            Return resultado
        End Function

        Public Function GenerateCreditNote(oDb As clsDbOperation, cufeuuid As String) As Boolean

            Try
                Dim dsSupplier As DataSet = New DataSet
                Dim svcService As SvcElectronicBilling


                If (establishConnection(svcService, dsSupplier)) Then
                    If generaNotaCUFE(dsSupplier, svcService, oDb, cufeuuid) Then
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


            Catch ex As Exception
                Throw ex
            End Try

        End Function

        Private Function generaNotaCUFE(ByVal dsSupplier As DataSet, ByVal svcService As SvcElectronicBilling, odb As clsDbOperation, ByRef cufeuuid As String) As Boolean
            Try

                'DefineSupplierEB(Me.NoteId, False)
                DefineSupplierEB(Me.NoteId, False, dsSupplier, svcService, odb)
                cufeuuid = ElectronicBilling.GenerateCUFENoteDocumentSupport(odb)
                'End If
                Me.CUFEUUII = cufeuuid
                Return True
            Catch ex As Exception
                Throw New Exception("Error generando cufe: " + ex.Message)
            End Try
        End Function

        Public Sub generateNoteQrImage(ByVal IdNote As Integer, ByVal cufeuuid As String, ByVal objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation)
            Dim clear_cufeuuid As String = ""
            Dim notetype As String = ""

            Try
                SetDataNoteCUFE(IdNote)
                clear_cufeuuid = GeneraNoteClearUUID(IdNote)

                Clear_UUID = clear_cufeuuid

                notetype = "Crédito"
                GenerateNoteQRTX(cufeuuid, clear_cufeuuid, IdNote, notetype, objDatabase)

            Catch ex As Exception
                Throw New Exception("Error generando cufe y QR: " + ex.Message)
            End Try
        End Sub

        Private Sub SetDataNoteCUFE(noteID As Integer)
            ' A traves de este metodo se genera el CUFE para la Fatruacion Electronica


            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dr As SqlClient.SqlDataReader

            objParameters = New Collection
            Try
                AddParameter("@noteId", DbType.Int64, noteID, ParameterDirection.Input)

                odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                odb.SPName = "FE_GenerateCUFEDCNotes_DocumentSupport"
                odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
                If odb.ExecuteSP(objParameters) Then
                    dr = odb.SqlDataReader
                    If dr.Read Then
                        CUFENote.numFactura = dr.Item("NumeroNota")
                        CUFENote.fechFactura = dr.Item("FechaNota")
                        CUFENote.valFactura = dr.Item("ValorSinImp")
                        CUFENote.tipAquiriente = dr.Item("TipoAdq")
                        CUFENote.numAdquiriente = dr.Item("DocAdquiriente")
                        CUFENote.valImpuesto1 = dr.Item("ValorIva")
                        CUFENote.valImpuesto2 = dr.Item("ValorOtrosImp")
                        CUFENote.valImpuesto = dr.Item("ValNotImp")
                        CUFENote.claTecnica = dr.Item("ClaveTecnicaCUFE")
                        nit = dr.Item("Nit")

                        dr = Nothing
                    End If
                End If
                odb = Nothing

            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try
        End Sub
        Public Function GeneraNoteClearUUID(ByVal noteID As Integer) As String

            Dim clearUUID As String = ""

            Try

                clearUUID += CUFENote.numFactura &
                CUFENote.fechFactura &
                CUFENote.valFactura &
                CUFENote.tipAquiriente &
                CUFENote.numAdquiriente &
                CUFENote.valImpuesto1 &
                CUFENote.valImpuesto2 &
                CUFENote.valImpuesto &
                CUFENote.claTecnica

                Return clearUUID
            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try

        End Function

        Public Sub GenerateNoteQR(cufeuuid As String, clear_uuid As String, idnote As Integer, ByVal tipo As String)
            Dim QR As New Integra_Base.Integra_Base.QRCode
            Dim codeNoteQR As String = ""
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Try
                QR.InvoiceNumber = CUFENote.numFactura
                QR.DateInvoice = CUFENote.fechFactura
                QR.InvoiceValue = CUFENote.valFactura
                QR.Nit = nit
                QR.DocumentNumber = CUFENote.numAdquiriente
                QR.TaxValue = CUFENote.valImpuesto1
                QR.OtherTaxValue = CUFENote.valImpuesto2
                QR.OtherTaxesValue = CUFENote.valImpuesto
                QR.Cufe = cufeuuid

                codeNoteQR = QR.GetCodeQR()

                If Me.udlFile = "" Then
                    Throw New System.Exception("Falta establecer la propiedad UdlFileName")
                End If

                objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

                objParameters = New Collection
                AddParameter("@noteid", DbType.Int64, idnote, ParameterDirection.Input)
                AddParameter("@uuid", DbType.String, cufeuuid, ParameterDirection.Input)
                AddParameter("@QRNotes", DbType.String, codeNoteQR, ParameterDirection.Input)
                AddParameter("@Clear_uuid", DbType.String, clear_uuid, ParameterDirection.Input)
                AddParameter("@tipo", DbType.String, tipo, ParameterDirection.Input)

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                objDatabase.SPName = "FE_SaveNotesQR"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objDatabase.ExecuteSP(objParameters)


            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try
        End Sub


        Public Sub GenerateNoteQRTX(cufeuuid As String, clear_uuid As String, idnote As Integer, ByVal tipo As String, ByVal objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation)
            Dim QR As New Integra_Base.Integra_Base.QRCode
            Dim codeNoteQR As String = ""

            Try
                QR.InvoiceNumber = CUFENote.numFactura
                QR.DateInvoice = CUFENote.fechFactura
                QR.InvoiceValue = CUFENote.valFactura
                QR.Nit = nit
                QR.DocumentNumber = CUFENote.numAdquiriente
                QR.TaxValue = CUFENote.valImpuesto1
                QR.OtherTaxValue = CUFENote.valImpuesto2
                QR.OtherTaxesValue = CUFENote.valImpuesto
                QR.Cufe = cufeuuid

                codeNoteQR = QR.GetCodeQR()

                If Me.udlFile = "" Then
                    Throw New System.Exception("Falta establecer la propiedad UdlFileName")
                End If

                objParameters = GenerateNoteQRParam(cufeuuid, clear_uuid, idnote, tipo, codeNoteQR)
                objDatabase.SPName = "FE_SaveNotesQR"

                objDatabase.ExecuteSP_Tx(objParameters, False)


            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try
        End Sub
        Public Function LIST(ByVal Top10 As Boolean) As DataSet
            If Top10 Then
                Const TOPTEN As Integer = 2
                Return ListInvoice(Now, Now, TOPTEN)
            Else
                Const BYNUMBER As Integer = 1
                Return ListInvoice(Now, Now, BYNUMBER)
            End If
        End Function

        Private Function ListInvoice(ByVal InitialDate As Date, ByVal EndDate As Date, ByVal QueryType As Integer) As DataSet
            Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsInvoice As DataSet

            Try
                objParameters = New Collection
                AddParameter("@TravelAgyBranchId", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
                AddParameter("@InitialDate", DbType.DateTime, InitialDate, ParameterDirection.Input)
                AddParameter("@EndDate", DbType.DateTime, EndDate, ParameterDirection.Input)
                AddParameter("@InvoiceNumber", DbType.String, Me.DocumentNumber, ParameterDirection.Input)
                AddParameter("@QueryType", DbType.Int32, QueryType, ParameterDirection.Input)

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                objDatabase.SPName = "SP_LIST_INVOICE_DOCUMENT_SUPPORT"
                objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                If objDatabase.ExecuteSP(objParameters) Then
                    dsInvoice = objDatabase.Dataset
                    objDatabase = Nothing
                    Return dsInvoice
                Else

                    Return Nothing
                End If
            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try

        End Function

        Public Sub generateGraphicRepresentationNote(ByVal type As Integer, ByVal archivo As Byte(), ByVal generate As Boolean, strNombrePDF As String)
            Try
                'CJAramillo 03/09/2019 Se incluye validacion para 
                If Not IsNothing(ElectronicBilling) Then
                    If ElectronicBilling.Cufe <> "" And Not IsNothing(ElectronicBilling.Cufe) Then
                        ElectronicBilling.StrNombrePDF = strNombrePDF
                        ElectronicBilling.DocumentType = 84
                        ElectronicBilling.SendGraphicRepresentation(type, archivo, generate)
                    End If
                End If

            Catch ex As Exception
                Throw ex
            End Try
        End Sub

#End Region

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

        Private Sub DefineSupplierEB(ByVal documentId As Integer, ByVal invoice As Boolean) ''
            Try
                Dim supplier As Integer = 0
                Dim dsSupplier As DataSet
                Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
                objParameters = New Collection
                odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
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

        Public Function VentaXAplicar()


            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_VentaXAplicar"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intAgencyBranchID", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
            AddParameter("@intThirdPartyID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
            AddParameter("@strMoneda", DbType.String, Me.strMoneda, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Me.dsPagos = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

            End If


        End Function

        Public Function LoadFacturaProveedor()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_LoadFacturaProveedor"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intID", DbType.Int32, Me.intBusqueda, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Me.dsPagos = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

            End If


        End Function

        Public Function SearchDocumentSupport()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_BuscaDocumentoSoporte"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intAgencyBranchID", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
            AddParameter("@intBusca", DbType.Int32, Me.Busqueda, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.mdatInitialDate, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.mdatFinalDate, ParameterDirection.Input)
            AddParameter("@strDocumentNumber", DbType.String, Me.DocumentNumber, ParameterDirection.Input)
            AddParameter("@strProveedor", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
            AddParameter("@bitPendiente", DbType.Boolean, Me.AnulaCheque, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Me.dsPagos = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

            End If

        End Function

        '''''''''''''''''''''''''''''''''''''''
        ' notas de tesoreria

        Public Function SaveNotaTesoreriaD()
            Dim objAuditoria As LogAuditoria.clsLog

            DeleteFPago()
            SaveFPago()

            DeleteCuenta()
            SaveCuenta()

            Dim strNN As String

            If Me.NumeroEgreso <> "" Then
                strNN = Me.NumeroEgreso
            Else
                strNN = "                              "
            End If

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_SaveNotaTesoreriaD"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intTravelAgencyBranchId", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
            AddParameter("@intThirdID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
            AddParameter("@datFechaEgreso", DbType.DateTime, Me.InitialDate, ParameterDirection.Input)
            AddParameter("@decTasa", DbType.Decimal, Me.TRM, ParameterDirection.Input)
            AddParameter("@strCuenta", DbType.String, Me.Cuenta, ParameterDirection.Input)
            AddParameter("@intBankId", DbType.Int32, Me.BankId, ParameterDirection.Input)
            AddParameter("@decValor", DbType.Decimal, Me.ValorNeto, ParameterDirection.Input)
            AddParameter("@strObservacion", DbType.String, Me.Observacion, ParameterDirection.Input)
            AddParameter("@strUsuario", DbType.String, Me.Usuario, ParameterDirection.Input)
            AddParameter("@strDocumento", DbType.String, strNN, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then
                objAuditoria = New LogAuditoria.clsLog

                objAuditoria.UdlFileName = mudlFile
                objAuditoria.DocumentValue = objParameters.Item(10).Value
                'objAuditoria.TypeCode = 196
                objAuditoria.TypeCode = 160
                objAuditoria.User = strUsuario
                objAuditoria.Save()
                objAuditoria = Nothing

                Return objParameters.Item(10).Value
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)
            End If
        End Function

        Public Function SaveNotaTesoreriaC()
            Dim objAuditoria As LogAuditoria.clsLog

            DeleteFPago()
            SaveFPago()

            DeleteCuenta()
            SaveCuenta()

            Dim strNN As String

            If Me.NumeroEgreso <> "" Then
                strNN = Me.NumeroEgreso
            Else
                strNN = "                              "
            End If

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_SaveNotaTesoreriaC"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intTravelAgencyBranchId", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
            AddParameter("@intThirdID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
            AddParameter("@datFechaEgreso", DbType.DateTime, Me.InitialDate, ParameterDirection.Input)
            AddParameter("@decTasa", DbType.Decimal, Me.TRM, ParameterDirection.Input)
            AddParameter("@strCuenta", DbType.String, Me.Cuenta, ParameterDirection.Input)
            AddParameter("@intBankId", DbType.Int32, Me.BankId, ParameterDirection.Input)
            AddParameter("@decValor", DbType.Decimal, Me.ValorNeto, ParameterDirection.Input)
            AddParameter("@strObservacion", DbType.String, Me.Observacion, ParameterDirection.Input)
            AddParameter("@strUsuario", DbType.String, Me.Usuario, ParameterDirection.Input)
            AddParameter("@strDocumento", DbType.String, strNN, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then
                objAuditoria = New LogAuditoria.clsLog

                objAuditoria.UdlFileName = mudlFile
                objAuditoria.DocumentValue = objParameters.Item(10).Value
                'objAuditoria.TypeCode = 197
                objAuditoria.TypeCode = 158
                objAuditoria.User = strUsuario
                objAuditoria.Save()
                objAuditoria = Nothing

                Return objParameters.Item(10).Value
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)
            End If
        End Function

        Private Function DeleteFPago()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_DeleteTempFPago"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@Usuario", DbType.String, Me.Usuario, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then


            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

            End If

        End Function

        Private Function SaveFPago()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim daMovement As SqlClient.SqlDataAdapter
            Dim objCommInsert As New SqlClient.SqlCommand
            Dim param As SqlParameter
            Dim myTrans As SqlTransaction

            objDatabase.UDLFile =
        System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

            Dim conString As String = objDatabase.ConnectionString()
            Dim con As New SqlConnection(conString)

            daMovement = New SqlClient.SqlDataAdapter

            objCommInsert.Connection = con
            objCommInsert.CommandType = CommandType.StoredProcedure
            objCommInsert.CommandText = "sp_InsertTempFPago"

            daMovement.InsertCommand = objCommInsert

            daMovement.InsertCommand.Parameters.Add _
        ("@Nombre", System.Data.SqlDbType.VarChar, 100, "Nombre")

            param = New SqlParameter("@Valor", System.Data.SqlDbType.Decimal, 9, "Valor")
            param.Precision = 18
            param.Scale = 2
            daMovement.InsertCommand.Parameters.Add(param)

            daMovement.InsertCommand.Parameters.Add _
        ("@Numero", System.Data.SqlDbType.VarChar, 100, "Numero")
            daMovement.InsertCommand.Parameters.Add _
        ("@Voucher", System.Data.SqlDbType.VarChar, 100, "Voucher")
            daMovement.InsertCommand.Parameters.Add _
        ("@Usuario", System.Data.SqlDbType.VarChar, 50, "Usuario")

            con.Open()
            myTrans = con.BeginTransaction()

            daMovement.InsertCommand.Transaction = myTrans

            Try

                daMovement.Update(Me.dsPagos, "Pago")
                myTrans.Commit()
                Return True

            Catch ex As Exception

                myTrans.Rollback()
                MsgBox(ex.Message)
                Return False

            Finally

                con.Close()

            End Try

            daMovement = Nothing
            objDatabase = Nothing


        End Function

        Public Function SearchNotaT()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_BuscaNotaT"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intAgencyBranchID", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
            AddParameter("@intBusca", DbType.Int32, Me.Busqueda, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.mdatInitialDate, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.mdatFinalDate, ParameterDirection.Input)
            AddParameter("@strDocumentNumber", DbType.String, Me.DocumentNumber, ParameterDirection.Input)
            AddParameter("@intAccountingDocumentID", DbType.Int32, Me.AccountingDocumentID, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then
                Me.dsPagos = objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)
            End If
        End Function

        Public Function AnulaNotaT()
            ' anulacion de egreso y cheque
            Dim objAuditoria As LogAuditoria.clsLog
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_NotaTAnula"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intEgreso", DbType.Int32, Me.Egreso, ParameterDirection.Input)
            AddParameter("@intAccountingDocumentID", DbType.Int32, Me.AccountingDocumentID, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then
                objAuditoria = New LogAuditoria.clsLog

                If Me.AccountingDocumentID = 13 Then
                    'objAuditoria.TypeCode = 198
                    objAuditoria.TypeCode = 168
                Else
                    'objAuditoria.TypeCode = 199
                    objAuditoria.TypeCode = 159
                End If

                objAuditoria.UdlFileName = mudlFile
                objAuditoria.DocumentValue = Me.NumeroEgreso
                objAuditoria.User = strUsuario
                objAuditoria.Save()
                objAuditoria = Nothing
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)
            End If
        End Function

        Public Function VerifyConciliation() As Boolean
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_VerificaConciliacion"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intDocumento", DbType.Int32, Me.Egreso, ParameterDirection.Input)
            AddParameter("@bitResultado", DbType.Boolean, True, ParameterDirection.Output)

            If objDatabase.ExecuteSP(objParameters) Then
                Return objParameters.Item(2).Value
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)
                Return False
            End If
        End Function

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' abajo pagos, 

        Public Function BuscaCruce() As Boolean

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_BuscaCarteraCliente"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intThirdPartyID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
            AddParameter("@strMoneda", DbType.String, Me.strMoneda, ParameterDirection.Input)
            AddParameter("@intRegis", DbType.Int32, 0, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                If objParameters(3).Value > 0 Then
                    Me.dsCruce = objDatabase.Dataset
                    Return True
                Else
                    Return False
                End If

            Else

                Return False
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

            End If

        End Function

        Public Function CarteraProveedor()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim dsMovement As DataSet

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_ListaCarteraProveedor"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intAgencyBranchID", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
            AddParameter("@intThirdPartyID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
            AddParameter("@strMoneda", DbType.String, Me.strMoneda, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Me.dsPagos = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

            End If

        End Function

        Public Function AnulaPago(ByVal strUsuario As String, ByVal strDocumento As String)
            ' anulacion de egreso y cheque

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objAuditoria As LogAuditoria.clsLog


            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_PagoAnula"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intEgreso", DbType.Int32, Me.Egreso, ParameterDirection.Input)
            AddParameter("@blnAnulaCheque", DbType.Boolean, Me.AnulaCheque, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                ' Me.dsPagos = objDatabase.Dataset
                objAuditoria = New LogAuditoria.clsLog
                objAuditoria.DocumentValue = strDocumento
                objAuditoria.TypeCode = 108
                objAuditoria.User = strUsuario
                objAuditoria.UdlFileName = mudlFile
                objAuditoria.Save()
                objAuditoria = Nothing

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

            End If

        End Function

        Private Function SavePago()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim daMovement As SqlClient.SqlDataAdapter
            Dim objCommInsert As New SqlClient.SqlCommand
            Dim param As SqlParameter
            Dim myTrans As SqlTransaction

            objDatabase.UDLFile =
        System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

            Dim conString As String = objDatabase.ConnectionString()
            Dim con As New SqlConnection(conString)

            daMovement = New SqlClient.SqlDataAdapter

            objCommInsert.Connection = con
            objCommInsert.CommandType = CommandType.StoredProcedure
            objCommInsert.CommandText = "sp_InsertTempPago"

            daMovement.InsertCommand = objCommInsert

            daMovement.InsertCommand.Parameters.Add _
        ("@InvoiceNumber", System.Data.SqlDbType.VarChar, 50, "InvoiceNumber")

            param = New SqlParameter("@BalanceValue", System.Data.SqlDbType.Decimal, 9, "BalanceValue")
            param.Precision = 18
            param.Scale = 2
            daMovement.InsertCommand.Parameters.Add(param)

            param = New SqlParameter("@ValorAplicado", System.Data.SqlDbType.Decimal, 9, "ValorAplicado")
            param.Precision = 18
            param.Scale = 2
            daMovement.InsertCommand.Parameters.Add(param)

            daMovement.InsertCommand.Parameters.Add _
        ("@BalanceId", System.Data.SqlDbType.Int, 4, "BalanceId")
            daMovement.InsertCommand.Parameters.Add _
        ("@InvoiceId", System.Data.SqlDbType.Int, 4, "InvoiceId")
            daMovement.InsertCommand.Parameters.Add _
        ("@Usuario", System.Data.SqlDbType.VarChar, 50, "Usuario")

            con.Open()
            myTrans = con.BeginTransaction()

            daMovement.InsertCommand.Transaction = myTrans

            Try

                daMovement.Update(Me.dsPagos, "Aplicado")
                myTrans.Commit()
                Return True

            Catch ex As Exception

                myTrans.Rollback()
                MsgBox(ex.Message)
                Return False

            Finally

                con.Close()

            End Try

            daMovement = Nothing
            objDatabase = Nothing

        End Function

        Private Function SavePagoCruce()

            Try

                Dim workRow() As DataRow
                workRow = dsCruce.Tables(0).Select("Aplicado > 0 ")
                Dim i As New Integer

                For i = 0 To workRow.GetLength(0) - 1

                    Dim drNewRow As DataRow = Me.dsPagos.Tables(0).NewRow
                    drNewRow("InvoiceNumber") = workRow(i).Item("InvoiceNumber")
                    ' aqui poner identificador
                    drNewRow("BalanceValue") = 1707
                    drNewRow("ValorAplicado") = workRow(i).Item("Aplicado")
                    drNewRow("BalanceId") = workRow(i).Item("Id")
                    drNewRow("InvoiceId") = workRow(i).Item("InvoiceId")
                    drNewRow("Usuario") = Me.Usuario
                    Me.dsPagos.Tables(0).Rows.Add(drNewRow)

                Next

            Catch ex As Exception

            End Try

        End Function

        Private Function DeletePago()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_DeleteTempPago"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@Usuario", DbType.String, Me.Usuario, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then


            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

            End If

        End Function

        Private Function DeleteCuenta()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_DeleteTempCuenta"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@Usuario", DbType.String, Me.Usuario, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

            End If

        End Function

        Private Function SaveCuenta()

            Try
                Dim qq As Integer
                qq = Me.dsContab.Tables(0).Rows.Count()
            Catch ex As Exception
                Exit Function
            End Try

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim daMovement As SqlClient.SqlDataAdapter
            Dim objCommInsert As New SqlClient.SqlCommand

            Dim param As SqlParameter
            Dim myTrans As SqlTransaction

            objDatabase.UDLFile =
        System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

            Dim conString As String = objDatabase.ConnectionString()
            Dim con As New SqlConnection(conString)

            daMovement = New SqlClient.SqlDataAdapter

            ' INSERT

            objCommInsert.Connection = con
            objCommInsert.CommandType = CommandType.StoredProcedure
            objCommInsert.CommandText = "sp_InsertTempCuenta"

            daMovement.InsertCommand = objCommInsert

            daMovement.InsertCommand.Parameters.Add _
        ("@intCompanyID", System.Data.SqlDbType.Int, 4, "CompanyID")
            daMovement.InsertCommand.Parameters.Add _
        ("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
            daMovement.InsertCommand.Parameters.Add _
        ("@intDocumentID", System.Data.SqlDbType.Int, 4, "DocumentID")
            daMovement.InsertCommand.Parameters.Add _
        ("@strDocumentNumber", System.Data.SqlDbType.VarChar, 10, "DocumentNumber")
            daMovement.InsertCommand.Parameters.Add _
        ("@datDate", System.Data.SqlDbType.DateTime, 8, "Date")
            daMovement.InsertCommand.Parameters.Add _
        ("@intMonth", System.Data.SqlDbType.Int, 4, "Month")
            daMovement.InsertCommand.Parameters.Add _
        ("@intYear", System.Data.SqlDbType.Int, 4, "Year")
            daMovement.InsertCommand.Parameters.Add _
        ("@intAccountID", System.Data.SqlDbType.Int, 4, "AccountID")
            daMovement.InsertCommand.Parameters.Add _
        ("@strAccountClass", System.Data.SqlDbType.VarChar, 1, "AccountClass")
            daMovement.InsertCommand.Parameters.Add _
        ("@strAccountGroup", System.Data.SqlDbType.VarChar, 1, "AccountGroup")
            daMovement.InsertCommand.Parameters.Add _
        ("@strAccountGreater", System.Data.SqlDbType.VarChar, 2, "AccountGreater")
            daMovement.InsertCommand.Parameters.Add _
        ("@strSubAccount", System.Data.SqlDbType.VarChar, 2, "SubAccount")
            daMovement.InsertCommand.Parameters.Add _
        ("@strAuxiliarAccount", System.Data.SqlDbType.VarChar, 44, "AuxiliarAccount")
            daMovement.InsertCommand.Parameters.Add _
        ("@intThirdPartyID", System.Data.SqlDbType.Int, 4, "ThirdPartyID")
            daMovement.InsertCommand.Parameters.Add _
        ("@intCenterCostID", System.Data.SqlDbType.Int, 4, "CenterCostID")
            daMovement.InsertCommand.Parameters.Add _
        ("@strMovementType", System.Data.SqlDbType.VarChar, 1, "MovementType")

            ''''''''
            param = New SqlParameter("@decValue", System.Data.SqlDbType.Decimal, 9, "Value")
            param.Precision = 18
            param.Scale = 2
            daMovement.InsertCommand.Parameters.Add(param)

            param = New SqlParameter("@decBase", System.Data.SqlDbType.Decimal, 9, "Base")
            param.Precision = 18
            param.Scale = 2
            daMovement.InsertCommand.Parameters.Add(param)

            daMovement.InsertCommand.Parameters.Add _
        ("@strDetail", System.Data.SqlDbType.VarChar, 100, "Detail")
            daMovement.InsertCommand.Parameters.Add _
        ("@blnClosed", System.Data.SqlDbType.Bit, 1, "Closed")
            daMovement.InsertCommand.Parameters.Add _
        ("@intTransactionID", System.Data.SqlDbType.Int, 4, "TransactionID")

            ' FIN UPDATE


            con.Open()
            myTrans = con.BeginTransaction()

            daMovement.InsertCommand.Transaction = myTrans

            Try

                daMovement.Update(Me.dsContab, "CountableMovement")
                myTrans.Commit()
                Return True

            Catch ex As Exception

                myTrans.Rollback()
                MsgBox(ex.Message)
                Return False

            Finally

                con.Close()

            End Try

            daMovement = Nothing
            objDatabase = Nothing


        End Function

        Public Function SaveEgreso() As String

            DeleteCuenta()
            SaveCuenta()

            Dim strNN As String

            If Me.NumeroEgreso <> "" Then
                strNN = Me.NumeroEgreso
            Else
                strNN = "                              "
            End If

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_PagoSaveEgreso"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intTravelAgencyBranchId", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
            AddParameter("@intThirdID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
            AddParameter("@datFechaEgreso", DbType.DateTime, Me.InitialDate, ParameterDirection.Input)
            AddParameter("@decTasa", DbType.Decimal, Me.TRM, ParameterDirection.Input)
            AddParameter("@strCuenta", DbType.String, Me.Cuenta, ParameterDirection.Input)
            AddParameter("@intBankId", DbType.Int32, Me.BankId, ParameterDirection.Input)
            AddParameter("@decValor", DbType.Decimal, Me.ValorNeto, ParameterDirection.Input)
            AddParameter("@intEfectivo", DbType.Int32, Me.Efectivo, ParameterDirection.Input)
            AddParameter("@intChequeId", DbType.Int32, Me.intChequeId, ParameterDirection.Input)
            AddParameter("@datFechaCheque", DbType.DateTime, Me.FinalDate, ParameterDirection.Input)
            AddParameter("@strBeneficiario", DbType.String, Me.Beneficiario, ParameterDirection.Input)
            AddParameter("@strObservacion", DbType.String, Me.Observacion, ParameterDirection.Input)
            AddParameter("@strUsuario", DbType.String, Me.Usuario, ParameterDirection.Input)
            AddParameter("@strDocumento", DbType.String, strNN, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                Return objParameters.Item(14).Value

            Else

                Throw New System.Exception(objDatabase.ErrorDescription)
            End If

        End Function

        Public Function Save() As String

            DeletePago()
            SavePagoCruce()
            SavePago()


            DeleteCuenta()
            SaveCuenta()

            Dim strNN As String
            If Me.NumeroEgreso <> "" Then
                strNN = Me.NumeroEgreso
            Else
                strNN = "                              "
            End If

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_PagoSave"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intTravelAgencyBranchId", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
            AddParameter("@intThirdID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
            AddParameter("@datFechaEgreso", DbType.DateTime, Me.InitialDate, ParameterDirection.Input)
            AddParameter("@decTasa", DbType.Decimal, Me.TRM, ParameterDirection.Input)
            AddParameter("@strCuenta", DbType.String, Me.Cuenta, ParameterDirection.Input)
            AddParameter("@intBankId", DbType.Int32, Me.BankId, ParameterDirection.Input)
            AddParameter("@decValor", DbType.Decimal, Me.ValorNeto, ParameterDirection.Input)
            AddParameter("@intEfectivo", DbType.Int32, Me.Efectivo, ParameterDirection.Input)
            AddParameter("@intChequeId", DbType.Int32, Me.intChequeId, ParameterDirection.Input)
            AddParameter("@datFechaCheque", DbType.DateTime, Me.FinalDate, ParameterDirection.Input)
            AddParameter("@strBeneficiario", DbType.String, Me.Beneficiario, ParameterDirection.Input)
            AddParameter("@strObservacion", DbType.String, Me.Observacion, ParameterDirection.Input)
            AddParameter("@strUsuario", DbType.String, Me.Usuario, ParameterDirection.Input)
            AddParameter("@strDocumento", DbType.String, strNN, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                Return objParameters.Item(14).Value

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

            End If


        End Function

        Public Function LoadPago()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_LoadPago"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intID", DbType.Int32, Me.intBusqueda, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Me.dsPagos = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

            End If

        End Function

        Public Function Search()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim dsMovement As DataSet

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_BuscaPagos"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intAccountingDocumentID", DbType.Int32, Me.AccountingDocumentID, ParameterDirection.Input)
            AddParameter("@intAgencyBranchID", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
            AddParameter("@intBusca", DbType.Int32, Me.Busqueda, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.mdatInitialDate, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.mdatFinalDate, ParameterDirection.Input)
            AddParameter("@strDocumentNumber", DbType.String, Me.DocumentNumber, ParameterDirection.Input)
            AddParameter("@strCheckNumber", DbType.String, Me.CheckNumber, ParameterDirection.Input)
            AddParameter("@strBeneficiario", DbType.String, Me.Beneficiario, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Me.dsPagos = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
          " " + objDatabase.ErrorDescription)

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

#End Region
#Region "Properties"
        Public Property PaymentDetail() As DataSet
            Get
                Return mdsPaymentDetail
            End Get
            Set(ByVal Value As DataSet)
                mdsPaymentDetail = Value
            End Set
        End Property

        Public Property TaxesDetail() As DataSet
            Get
                Return mdsTaxesDetail
            End Get
            Set(ByVal Value As DataSet)
                mdsTaxesDetail = Value
            End Set
        End Property


        Public Property ProductsDocument() As DataSet
            Get
                Return mdsProductsDocument
            End Get
            Set(ByVal Value As DataSet)
                mdsProductsDocument = Value
            End Set
        End Property


#End Region

    End Class

End Namespace