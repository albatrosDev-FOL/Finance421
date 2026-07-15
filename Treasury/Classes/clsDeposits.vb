'Author:         ELKIN RODRIGUEZ M
'Creation Date:  11/02/2004
'Purpose:        Customer Deposits
'Modified By:    ELKIN RODRIGUEZ M
'Update Date:    19/03/2004

Imports LogAuditoria
Imports DB_Component_V2

Namespace Treasury


    Public Class clsDeposits

#Region "Variables"
        Private mdsSettlements As New DataSet
        Private mintBankID As Integer
        Private mstrMovSign As String = ""
        Private mintConceptID As Integer
        Private mstrTreasuryAccountNumber As String
        Private mintDocumentnumber As String
        Private mintDocumentStateID As Integer
        Private mstrDepositDate As String
        Private mdecAmount As Decimal
        Private mdecSaldo As Decimal
        Private mstrCoinIATACode As String
        Private mstrThirdPartyName As String
        Private mintPaymentMethodID As Integer
        Private mstrAuthorizationCode As String
        Private mintID As Integer
        Private mintCompanyID As Integer
        Private mintAgencyBranchID As Integer
        Private mintDocumentId As Integer
        Private mstrDocumentnumber As String
        Private mintAccountingDocumentID As Integer
        Private mintThirdPartyID As Integer
        Private mintCenterCostID As Integer
        Private mintMovementType As Integer
        Private mdecValue As Decimal
        Private decBase As Decimal
        Private mstrDetail As String
        Private mblnClosed As Boolean
        Private intTransactionID As Integer
        Private mintDocumentTypeID As Integer
        Private mintThirdPartyDepositID As Integer
        Private mintDepositMovementID As Integer
        Private mstrObservation As String

        Private objParametersRegistriesDetails As Collection
        Private mintTreasuryTransactionTypeID As Integer
        Private mdsCountableMovements As DataSet

        Private mstrMessageError As String
        Private mstrUdlFileName As String
        Private objParameters As Collection

        '********Datasets Deposit Application**********
        Private mdsBalance As DataSet
        Private mdsInvoice As DataSet
        Private mdsPaymentDetail As DataSet
        Private mdatFinalDate As DateTime
        Private mdatInitialDate As DateTime
        Private mdsBalance1 As DataSet
        Public elID As Integer

        '*******TRM************
        Private mdecTRM As Decimal
        Private intTreasuryId As Integer
        Private ApplyTRM As Decimal

        Private mstrOldThirdPartyDocNum As String
        Private mstrNewThirdPartyDocNum As String

#End Region

#Region "Properties"

        Public Property OldThirdPartyDocNum() As String
            Get
                Return mstrOldThirdPartyDocNum
            End Get
            Set(ByVal Value As String)
                mstrOldThirdPartyDocNum = Value
            End Set
        End Property
        Public Property NewThirdPartyDocNum() As String
            Get
                Return mstrNewThirdPartyDocNum
            End Get
            Set(ByVal Value As String)
                mstrNewThirdPartyDocNum = Value
            End Set
        End Property
        Public Property TRM() As Decimal
            Get
                Return mdecTRM
            End Get
            Set(ByVal Value As Decimal)
                mdecTRM = Value
            End Set
        End Property
        Public Property TRMAForApply() As Decimal
            Get
                Return ApplyTRM
            End Get
            Set(ByVal Value As Decimal)
                ApplyTRM = Value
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

        Public Property InitialDate() As DateTime
            Get
                Return mdatInitialDate
            End Get
            Set(ByVal Value As DateTime)
                mdatInitialDate = Value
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

        Public Property PaymentDetail() As DataSet
            Get
                Return mdsPaymentDetail
            End Get
            Set(ByVal Value As DataSet)
                mdsPaymentDetail = Value
            End Set
        End Property

        Public Property Invoices() As DataSet
            Get
                Return mdsInvoice
            End Get
            Set(ByVal Value As DataSet)
                mdsInvoice = Value
            End Set
        End Property

        Public Property AccountingDocumentID() As Integer
            Get
                Return mintAccountingDocumentID
            End Get
            Set(ByVal Value As Integer)
                mintAccountingDocumentID = Value
            End Set
        End Property

        Public Property DocumentStateID() As Integer
            Get
                Return mintDocumentStateID
            End Get
            Set(ByVal Value As Integer)
                mintDocumentStateID = Value
            End Set
        End Property

        Public Property ThirdPartyDepositID() As Integer
            Get
                Return mintThirdPartyDepositID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyDepositID = Value
            End Set
        End Property

        Public Property Balance() As DataSet
            Get
                Return mdsBalance
            End Get
            Set(ByVal Value As DataSet)
                mdsBalance = Value
            End Set
        End Property

        Public Property ConceptID() As Integer
            Get
                Return mintConceptID
            End Get
            Set(ByVal Value As Integer)
                mintConceptID = Value
            End Set
        End Property

        Public Property AuthorizationCode() As String
            Get
                Return mstrAuthorizationCode
            End Get
            Set(ByVal Value As String)
                mstrAuthorizationCode = Value
            End Set
        End Property

        Public Property MovSign() As String
            Get
                Return mstrMovSign
            End Get
            Set(ByVal Value As String)
                mstrMovSign = Value
            End Set
        End Property

        Public Property DocumentTypeID() As Integer
            Get
                Return mintDocumentTypeID
            End Get
            Set(ByVal Value As Integer)
                mintDocumentTypeID = Value
            End Set
        End Property

        Public Property PaymentMethodID() As Integer
            Get
                Return mintPaymentMethodID
            End Get
            Set(ByVal Value As Integer)
                mintPaymentMethodID = Value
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
                Return mintAgencyBranchID
            End Get
            Set(ByVal Value As Integer)
                mintAgencyBranchID = Value
            End Set
        End Property

        Public Property BankID() As Integer
            Get
                Return mintBankID
            End Get
            Set(ByVal Value As Integer)
                mintBankID = Value
            End Set
        End Property

        Public Property Observation() As String
            Get
                Return mstrObservation
            End Get
            Set(ByVal Value As String)
                mstrObservation = Value
            End Set
        End Property

        Public Property AccountNumber() As String
            Get
                Return mstrTreasuryAccountNumber
            End Get
            Set(ByVal Value As String)
                mstrTreasuryAccountNumber = Value
            End Set
        End Property

        Public Property DocumentNumber() As String
            Get
                Return mintDocumentnumber
            End Get
            Set(ByVal Value As String)
                mintDocumentnumber = Value
            End Set
        End Property

        Public Property CountableMovements() As DataSet
            Get
                Return mdsCountableMovements
            End Get
            Set(ByVal Value As DataSet)
                mdsCountableMovements = Value
            End Set
        End Property

        Public Property Value() As Decimal
            Get
                Return mdecValue
            End Get
            Set(ByVal Value As Decimal)
                mdecValue = Value
            End Set
        End Property

        Public Property TreasuryTransactionTypeID() As Integer
            Get
                Return mintTreasuryTransactionTypeID
            End Get
            Set(ByVal Value As Integer)
                mintTreasuryTransactionTypeID = Value
            End Set
        End Property

        Public Property DepositDate() As Date
            Get
                Return mstrDepositDate
            End Get
            Set(ByVal Value As Date)
                mstrDepositDate = Value
            End Set
        End Property

        Public Property DepositInitialAmount() As Decimal
            Get
                Return mdecAmount
            End Get
            Set(ByVal Value As Decimal)
                mdecAmount = Value
            End Set
        End Property
        Public Property DepositSaldo() As Decimal
            Get
                Return mdecAmount
            End Get
            Set(ByVal Value As Decimal)
                mdecAmount = Value
            End Set
        End Property

        Public Property ThirdPartyName() As String
            Get
                Return mstrThirdPartyName
            End Get
            Set(ByVal Value As String)
                mstrThirdPartyName = Value
            End Set
        End Property

        Public Property DepositCoinIATACode() As String
            Get
                Return mstrCoinIATACode
            End Get
            Set(ByVal Value As String)
                mstrCoinIATACode = Value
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

#Region " Enumeradores"
        Public Enum TipoDepositoEnum
            Anulado = 0
            Aplicado = 1
            Devuelto = 2
        End Enum
#End Region

#Region "Methods"
        Public Function ListRCDepositBalanceDevolution() As DataSet
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objParameters = New Collection

            AddParameter("@intThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
            AddParameter("@intAgencyBranchID", DbType.Int32, Me.TravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@strCoinIataCode", DbType.String, Me.DepositCoinIATACode, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "sp_ListRCDepositBalanceDevolution"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then
                Return objDatabase.Dataset

            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Function

        Public Function ListDepositApplMovementToAnnulate() As DataSet
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objParameters = New Collection

            AddParameter("@intAgencyBranchId", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intDepositMovementID", DbType.Int32, Me.ID, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "SP_ListDepositAppAnullationMovement"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then
                Return objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Function

        Public Function Search() As DataSet
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If
            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection


            AddParameter("@intQueryType", DbType.Int32, mintID, ParameterDirection.Input)
            AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intAccountingDocumentID", DbType.Int32, mintAccountingDocumentID, ParameterDirection.Input)
            AddParameter("@intDocumentNumber", DbType.String, mintDocumentnumber, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, mdatInitialDate, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, mdatFinalDate, ParameterDirection.Input)
            AddParameter("@ThirdPartyName", DbType.String, Me.ThirdPartyName, ParameterDirection.Input)


            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "SP_ListCustomerDepositsSearch"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then
                Return objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Function

        Public Function SearchDepositMovements() As DataSet
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If
            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection


            AddParameter("@intQueryType", DbType.Int32, mintID, ParameterDirection.Input)
            AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intAccountingDocumentID", DbType.Int32, mintAccountingDocumentID, ParameterDirection.Input)
            AddParameter("@intDocumentNumber", DbType.String, mintDocumentnumber, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, mdatInitialDate, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, mdatFinalDate, ParameterDirection.Input)

            AddParameter("@intID", DbType.Int32, elID, ParameterDirection.Input)


            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "Sp_ListDepositMovements"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then
                Return objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Function

        Public Function ListRCDepositBalance() As DataSet
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objParameters = New Collection

            AddParameter("@intThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
            AddParameter("@intAgencyBranchID", DbType.Int32, Me.TravelAgencyBranchID, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "sp_ListRCDepositBalance"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then
                Return objDatabase.Dataset

            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Function

        Private Function LoadCoinIATACode() As String
            Dim objDataBase As DataBaseCompV2.clsDbOperation
            Dim dsBasicTable As DataSet
            Dim objRow As DataRow
            Dim strCoin As String

            objDataBase = New DataBaseCompV2.clsDbOperation

            objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

            objParameters = New Collection
            AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
            AddParameter("@strAccountNumber", DbType.String, Me.AccountNumber, ParameterDirection.Input)
            objDataBase.SPName = "SP_LoadCoinIATACode"

            If objDataBase.ExecuteSP(objParameters) Then
                dsBasicTable = objDataBase.Dataset
            Else
                Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
                Return False
            End If

            If Not IsNothing(dsBasicTable) Then
                If dsBasicTable.Tables(0).Rows.Count <> 0 Then
                    objRow = dsBasicTable.Tables(0).Rows.Item(0)
                    strCoin = objRow.Item("CoinIATACode")
                End If
            End If

            Return strCoin

            objDataBase = Nothing
        End Function

        Public Function LoadDeposit() As Boolean
            Dim objDataBase As DataBaseCompV2.clsDbOperation
            Dim dsBasicTable As DataSet
            Dim objRow As DataRow

            objDataBase = New DataBaseCompV2.clsDbOperation

            objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

            objDataBase.SPName = "sp_LoadRCDepositBalance"

            objParameters = New Collection

            AddParameter("@intID", DbType.String, mintID, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

            If objDataBase.ExecuteSP(objParameters) Then
                dsBasicTable = objDataBase.Dataset
            Else
                Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
                Return False
            End If

            If Not IsNothing(dsBasicTable) Then
                If dsBasicTable.Tables(0).Rows.Count <> 0 Then
                    objRow = dsBasicTable.Tables(0).Rows.Item(0)
                    ThirdPartyID = objRow.Item("ThirdPartyID")
                    ThirdPartyName = objRow.Item("ThirdPartyName")
                    DepositDate = objRow.Item("DepositDate")
                    DepositInitialAmount = objRow.Item("Amount")
                    DepositSaldo = objRow.Item("Saldo")
                    DepositCoinIATACode = objRow.Item("CoinIATACode")
                    DocumentNumber = objRow.Item("DocumentNumber")
                    DocumentStateID = objRow.Item("DocumentStateID")
                    TRM = objRow.Item("TRM")
                End If
            Else
                Return False
            End If

            objDataBase = Nothing
        End Function
        Public Function LoadDepositAnulled(ByVal intIDRc As Integer, ByVal mstrDocument As String, ByVal TipoDeposito As TipoDepositoEnum) As Boolean
            Dim blnisAnulled As Boolean
            Dim objDataBase As DataBaseCompV2.clsDbOperation
            Dim dsBasicTable As DataSet
            Dim objRow As DataRow
            objDataBase = New DataBaseCompV2.clsDbOperation

            objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
            Select Case TipoDeposito
                Case TipoDepositoEnum.Anulado
                    objDataBase.SPName = "sp_ObtainIfDepositIsAnulled"
                Case TipoDepositoEnum.Aplicado
                    objDataBase.SPName = "sp_ObtainIfDepositIsAplicated"
                Case TipoDepositoEnum.Devuelto
                    objDataBase.SPName = "sp_ObtainIfDepositIsRejected"

            End Select


            objParameters = New Collection

            AddParameter("@intidRC", DbType.Int32, intIDRc, ParameterDirection.Input)
            AddParameter("@strDocumentNumber", DbType.String, mstrDocument, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

            If objDataBase.ExecuteSP(objParameters) Then
                dsBasicTable = objDataBase.Dataset
                If dsBasicTable.Tables.Count > 0 Then
                    If dsBasicTable.Tables(0).Rows.Count > 0 Then
                        Select Case TipoDeposito
                            Case TipoDepositoEnum.Anulado
                                If CInt(dsBasicTable.Tables(0).Rows(0).Item("Estado")) = 2 Then
                                    blnisAnulled = True
                                End If
                            Case TipoDepositoEnum.Aplicado
                                If Not CInt(dsBasicTable.Tables(0).Rows(0).Item("Amount")) = CInt(dsBasicTable.Tables(0).Rows(0).Item("Saldo")) Then
                                    blnisAnulled = True
                                End If
                            Case TipoDepositoEnum.Devuelto
                                If CInt(dsBasicTable.Tables(0).Rows(0).Item("Saldo")) = 0 Then
                                    blnisAnulled = True
                                End If

                        End Select

                    End If
                End If
            Else
                Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
                Return False
            End If
            objDataBase = Nothing
            Return blnisAnulled
        End Function
        Public Function SaveAnullDepositApplication(ByVal strUsuario As String) As Boolean
            Dim objDatabase As DataBaseCompV2.clsDbOperation
            Dim objAuditoria As LogAuditoria.clsLog
            Dim objParameter As SqlClient.SqlParameter
            Dim ColParametersRegistryDetails As Collection
            Dim intDocumentNumber As Integer
            Dim intIndex As Integer
            Dim objCountableMovement As CountableMovement.clsCountableMovement
            Dim objValidateResult As CountableMovement.clsCountableMovement.enResul

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
                Return False
            End If

            objDatabase = New DataBaseCompV2.clsDbOperation
            objParameters = New Collection

            AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
            AddParameter_PTX("@intDepositMovementID", System.Data.SqlDbType.Int, Me.ID, ParameterDirection.Input, 4)
            AddParameter_PTX("@strObservation", System.Data.SqlDbType.VarChar, "Anulación", ParameterDirection.Input, 4)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            If objDatabase.OpenCx_Tx() Then
                objDatabase.BeginTrans()
                Try
                    objDatabase.SPName = "SP_AnnulApplicDeposit"
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                    objDatabase.ExecuteSP_Tx(objParameters, False)

                    objParameter = objParameters.Item(objParameters.Count)
                    mintDocumentnumber = objParameter.Value
                    objParameter = Nothing

                    '************Auditoria*************************
                    objAuditoria = New LogAuditoria.clsLog
                    objParameter = objParameters.Item(objParameters.Count)

                    '131 Recibo de Caja
                    objAuditoria.UdlFileName = Me.UdlFileName
                    objAuditoria.DocumentValue = CType(mintDocumentnumber, String)
                    objAuditoria.TypeCode = 131
                    objAuditoria.User = strUsuario
                    objAuditoria.Save()

                    objDatabase.CommmitTrans()

                    Return True

                    objAuditoria = Nothing

                Catch ex As Exception
                    objDatabase.RollBackTrans()
                    Throw New System.Exception("No se pudo anular la aplicación del deposito con recibo:" + mintDocumentnumber.ToString + ex.Message)
                    Return False

                Finally
                    objDatabase.CloseCx_Tx()
                    objDatabase = Nothing
                End Try
            End If

            objDatabase = Nothing
        End Function

        Public Function LoadDepositApplication() As Boolean
            Dim objDataBase As DataBaseCompV2.clsDbOperation
            Dim dsBasicTable As DataSet
            Dim objRow As DataRow

            Dim datDate As DateTime

            objDataBase = New DataBaseCompV2.clsDbOperation

            objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

            'Sp_LoadDepositApplication(@intDepositMovement
            objDataBase.SPName = "Sp_LoadDepositApplication"

            objParameters = New Collection


            AddParameter("@intDepositMovement", DbType.Int32, Me.ID, ParameterDirection.Input)
            AddParameter("@intAgencyBranchID", DbType.Int32, Me.TravelAgencyBranchID, ParameterDirection.Input)

            If objDataBase.ExecuteSP(objParameters) Then
                dsBasicTable = objDataBase.Dataset

                If Not IsNothing(dsBasicTable) Then
                    If dsBasicTable.Tables(0).Rows.Count <> 0 Then
                        objRow = dsBasicTable.Tables(0).Rows.Item(0)
                        ID = objRow.Item("ID")
                        ThirdPartyDepositID = objRow.Item("ThirdPartyDepositID")
                        Value = objRow.Item("Value")
                        DocumentNumber = objRow.Item("AfectedDocumentNumber")

                        If IsDBNull(objRow.Item("DepositDate")) = False Then
                            datDate = objRow.Item("DepositDate")
                            Me.DepositDate = datDate
                        End If


                        If IsDBNull(objRow.Item("StateID")) = False Then
                            Me.DocumentStateID = objRow.Item("StateID")
                        Else
                            Me.DocumentStateID = 1
                        End If

                        If IsDBNull(objRow.Item("MovSign")) = False Then
                            Me.MovSign = objRow.Item("MovSign")
                        End If

                        Me.ThirdPartyName = objRow.Item("ThirdParthyName")
                    End If
                End If

                Return True
            Else
                Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
                Return False
            End If

            objDataBase = Nothing
        End Function

        Public Function ListAccount() As DataSet
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objParameters = New Collection

            AddParameter("@intConceptID", DbType.Int32, mintConceptID, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "sp_ListCountableAccountsByConcept"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then
                Return objDatabase.Dataset

            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Function

        Public Function Save(ByVal strUsuario As String) As Boolean
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim objAuditoria As LogAuditoria.clsLog
            Dim objParameter As SqlClient.SqlParameter

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
                Return False
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objParameters = New Collection

            AddParameter_PTX("@intAccountingDocumentID", System.Data.SqlDbType.Int, mintAccountingDocumentID, ParameterDirection.Input, 4)
            AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
            AddParameter_PTX("@decAmount", System.Data.SqlDbType.Decimal, mdecValue, ParameterDirection.Input, 8)
            AddParameter_PTX("@decTRM", System.Data.SqlDbType.Decimal, mdecTRM, ParameterDirection.Input, 8)
            AddParameter_PTX("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
            AddParameter_PTX("@intTransactionTypeID", System.Data.SqlDbType.Int, mintTreasuryTransactionTypeID, ParameterDirection.Input, 4)
            AddParameter_PTX("@intConceptID", System.Data.SqlDbType.Int, mintConceptID, ParameterDirection.Input, 4)
            AddParameter_PTX("@strAuthorizationCode", System.Data.SqlDbType.VarChar, mstrAuthorizationCode, ParameterDirection.Input, 50)
            AddParameter_PTX("@intDocumentTypeID", System.Data.SqlDbType.Int, mintDocumentTypeID, ParameterDirection.Input, 4)
            AddParameter_PTX("@strCoinIATACode", System.Data.SqlDbType.VarChar, mstrCoinIATACode, ParameterDirection.Input, 3)
            AddParameter_PTX("@intBankID", System.Data.SqlDbType.Int, mintBankID, ParameterDirection.Input, 4)
            AddParameter_PTX("@strAccountNumber", System.Data.SqlDbType.VarChar, mstrTreasuryAccountNumber, ParameterDirection.Input, 50)
            AddParameter_PTX("@strObservation", System.Data.SqlDbType.VarChar, mstrObservation, ParameterDirection.Input, 100)
            AddParameter_PTX("@datDate", System.Data.SqlDbType.DateTime, Me.InitialDate, ParameterDirection.Input, 10)
            AddParameter_PTX("@intDocumentNumber", System.Data.SqlDbType.VarChar, Me.DocumentNumber, ParameterDirection.InputOutput, 50)
            AddParameter_PTX("@intTreasuryID", System.Data.SqlDbType.Int, intTreasuryId, ParameterDirection.InputOutput, 8)


            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

            If objDatabase.OpenCx_Tx() Then
                objDatabase.BeginTrans()
                Try
                    objDatabase.SPName = "Sp_SaveDeposits"
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                    If objDatabase.ExecuteSP_Tx(objParameters, True) = False Then
                        Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                        Return False
                    End If

                    objParameter = objParameters.Item(objParameters.Count - 1)
                    mintDocumentnumber = objParameter.Value
                    objParameter = objParameters.Item(objParameters.Count)
                    intTreasuryId = objParameter.Value
                    objParameter = Nothing


                    If mintDocumentnumber = -1 Or mintDocumentnumber = 0 Then
                        Throw New System.Exception("El Número de recibo ya existe, verifique el consecutivo")
                        Return False
                    End If

                    '******************DATASET DE MEDIOS DE PAGO****************************
                    objDatabase.InsertParameters = CreateRegistryPaymentDetail()
                    objDatabase.InsertSpName_Tx = "SP_InsertTreasuryPaymentsDetail"

                    Call UpDatePaymentDetails(intTreasuryId)
                    objDatabase.UpdateDs(mdsPaymentDetail.Tables(0), False)  '***DATASET

                    objAuditoria = New LogAuditoria.clsLog

                    If mintID > 0 Then
                        objAuditoria.DocumentValue = CType(mintDocumentnumber, String)
                        objAuditoria.TypeCode = 113
                        objAuditoria.User = strUsuario

                    Else
                        objAuditoria.DocumentValue = CType(mintDocumentnumber, String)
                        objAuditoria.TypeCode = 112
                        objAuditoria.User = strUsuario
                    End If

                    objAuditoria.UdlFileName = Me.UdlFileName
                    objAuditoria.Save()
                    objDatabase.CommmitTrans()

                    Return True
                    objAuditoria = Nothing

                Catch ex As Exception
                    objDatabase.RollBackTrans()

                    Throw New System.Exception("No se pudo guardar el pago " + ex.Message)
                    Return False
                Finally
                    objDatabase.CloseCx_Tx()
                    objDatabase = Nothing
                End Try
            End If
        End Function

        Private Function CreateRegistryPaymentDetail() As Collection
            objParametersRegistriesDetails = New Collection
            AddParameter_TX("@strDocumentNumber", System.Data.SqlDbType.VarChar, 50, "DocumentNumber")
            AddParameter_TX("@intAccountingDocumentID", System.Data.SqlDbType.Int, 4, "AccountingDocumentID")
            AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
            AddParameter_TX("@strDetail", System.Data.SqlDbType.VarChar, 50, "Detail")
            AddParameter_TX("@decAmount", System.Data.SqlDbType.Decimal, 9, "Amount")
            AddParameter_TX("@intCustomerCardsID", System.Data.SqlDbType.Int, 4, "CustomerCardsID")
            AddParameter_TX("@intPaymentMethodID", System.Data.SqlDbType.Int, 4, "PaymentMethodID")
            AddParameter_TX("@strAuthorizationCode", System.Data.SqlDbType.VarChar, 50, "AuthorizationCode")
            AddParameter_TX("@datPaymentDate", System.Data.SqlDbType.DateTime, 8, "Fecha")
            AddParameter_TX("@intTreasuryDocumentsID", System.Data.SqlDbType.Int, 4, "TreasuryDocumentId")

            Return objParametersRegistriesDetails
        End Function

        Private Function UpDatePaymentDetails(ByVal intTreasuryId As Integer)
            Dim intIndex As Integer
            For intIndex = 0 To mdsPaymentDetail.Tables(0).Rows.Count - 1
                mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Documentnumber") = CType(mintDocumentnumber, String)
                mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Fecha") = Me.InitialDate
                mdsPaymentDetail.Tables(0).Rows(intIndex).Item("TreasuryDocumentId") = intTreasuryId
            Next
        End Function

        Public Function SavePre(ByVal strUsuario As String) As Boolean
            Dim objDatabase As DataBaseCompV2.clsDbOperation
            Dim objAuditoria As LogAuditoria.clsLog
            Dim objParameter As SqlClient.SqlParameter
            Dim ColParametersRegistryDetails As Collection
            Dim intDocumentNumber As Integer
            Dim objCountableMovement As CountableMovement.clsCountableMovement
            Dim objValidateResult As CountableMovement.clsCountableMovement.enResul
            Dim dtDate As Date = Date.Now

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
                Return False
            End If

            objDatabase = New DataBaseCompV2.clsDbOperation

            objParameters = New Collection

            AddParameter("@intAccountingDocumentID", DbType.Int32, mintAccountingDocumentID, ParameterDirection.Input)
            AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
            AddParameter("@decAmount", DbType.Decimal, mdecValue, ParameterDirection.Input)
            AddParameter("@intThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
            AddParameter("@intTransactionTypeID", DbType.Int32, mintTreasuryTransactionTypeID, ParameterDirection.Input)
            AddParameter("@intConceptID", DbType.Int32, mintConceptID, ParameterDirection.Input)
            AddParameter("@intPaymentMethodID", DbType.Int32, mintPaymentMethodID, ParameterDirection.Input)
            AddParameter("@strAuthorizationCode", DbType.String, "", ParameterDirection.Input)
            AddParameter("@intDocumentTypeID", DbType.Int32, mintDocumentTypeID, ParameterDirection.Input)
            AddParameter("@strCoinIATACode", DbType.String, mstrCoinIATACode, ParameterDirection.Input)
            AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
            AddParameter("@strAccountNumber", DbType.String, mstrTreasuryAccountNumber, ParameterDirection.Input)
            AddParameter("@intDocumentNumber", DbType.Int32, "0", ParameterDirection.InputOutput)

            ColParametersRegistryDetails = CreateRegistryDetailsParams()

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

            If objDatabase.OpenCx_Tx() Then
                objDatabase.BeginTrans()
                objDatabase.InsertParameters = objParameters
                objDatabase.SPName = "Sp_SaveThirdPartiesDeposits"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                Try
                    objDatabase.ExecuteSP_Tx(objParameters, False)
                    objParameter = objParameters.Item(objParameters.Count)
                    mintDocumentnumber = objParameter.Value

                    objDatabase.InsertParameters = ColParametersRegistryDetails
                    objDatabase.InsertSpName_Tx = "sp_InsertCountableMovement"

                    objDatabase.UpdateDs(Fill.Tables(0), False)

                    objDatabase.CommmitTrans()

                    objAuditoria = New LogAuditoria.clsLog

                    objParameter = objParameters.Item(objParameters.Count)

                    '112	Deposito a Clientes	3
                    '113	Devolucion a un Cliente	4
                    '114	Deposito a Proveedor	3
                    '115	Devolución a Proveedor	4

                    If mintID > 0 Then
                        objAuditoria.DocumentValue = CType(mintDocumentnumber, String)
                        objAuditoria.TypeCode = 113
                        objAuditoria.User = strUsuario

                    Else
                        objAuditoria.DocumentValue = CType(mintDocumentnumber, String)
                        objAuditoria.TypeCode = 112
                        objAuditoria.User = strUsuario
                    End If

                    objAuditoria.UdlFileName = Me.UdlFileName
                    objAuditoria.Save()

                    objAuditoria = Nothing

                    Return True

                Catch ex As Exception
                    objDatabase.RollBackTrans()

                    Throw New System.Exception("No se pudo guardar el pago " + ex.ToString)
                    Return False

                Finally
                    objDatabase.CloseCx_Tx()
                    objDatabase = Nothing
                End Try
            End If

            objDatabase = Nothing
        End Function

        Private Function Fill() As DataSet
            Dim dsSettlements As New DataSet
            Dim intIndex As Integer
            Dim objRow As DataRow
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim dsAccount As New DataSet

            Dim objTreasury As New clsCreateTreassuryDatasets
            dsSettlements = objTreasury.SettlementsDataset
            objTreasury = Nothing

            dsAccount = ListAccount()

            For intIndex = 0 To dsAccount.Tables(0).Rows.Count - 1

                objRow = dsSettlements.Tables("Settlements").NewRow

                objRow("ID") = 0
                objRow("CompanyID") = Me.CompanyID
                objRow("AgencyBranchID") = TravelAgencyBranchID
                objRow("DocumentID") = Me.AccountingDocumentID
                objRow("DocumentNumber") = CType(Me.DocumentNumber, String)
                objRow("[Date]") = Date.Now
                objRow("[Month]") = Month(Date.Now)
                objRow("[Year]") = Year(Date.Now)
                objRow("AccountID") = dsAccount.Tables(0).Rows(intIndex).Item("AccountID")
                objRow("AccountClass") = dsAccount.Tables(0).Rows(intIndex).Item("AccountClass")
                objRow("AccountGroup") = dsAccount.Tables(0).Rows(intIndex).Item("AccountGroup")
                objRow("AccountGreater") = dsAccount.Tables(0).Rows(intIndex).Item("AccountGreater")
                objRow("SubAccount") = dsAccount.Tables(0).Rows(intIndex).Item("SubAccount")
                objRow("AuxiliarAccount") = dsAccount.Tables(0).Rows(intIndex).Item("AuxiliarAccount")

                If dsAccount.Tables(0).Rows(intIndex).Item("ThirdParty") = True Then
                    objRow("ThirdPartyID") = Me.ThirdPartyID
                Else
                    objRow("ThirdPartyID") = 0
                End If

                If dsAccount.Tables(0).Rows(intIndex).Item("CostCenter") = True Then
                    objRow("CenterCostID") = 1
                Else
                    objRow("CenterCostID") = 0
                End If

                objRow("MovementType") = dsAccount.Tables(0).Rows(intIndex).Item("CountableNature")
                objRow("[Value]") = Me.Value
                objRow("Base") = 0.0
                Dim objConcepts As New Concepts.clsConcepts

                objConcepts.UdlFileName = UdlFileName
                objConcepts.ID = ConceptID
                objConcepts.Load()
                objRow("Detail") = objConcepts.Description

                objConcepts = Nothing
                objRow("Closed") = False
                objRow("TransactionID") = 1

                dsSettlements.Tables("Settlements").Rows.Add(objRow)
            Next

            dsAccount = Nothing
            objRow = Nothing
            Return dsSettlements
        End Function

        Public Function ListDeposit() As DataSet
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objParameters = New Collection

            AddParameter("@intDocumentTypeID", DbType.Int32, mintDocumentTypeID, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "sp_ListDepositNumber"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then
                Return objDatabase.Dataset

            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Function

        Private Function ValidateDataSet()

        End Function

        Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection, ByVal Size As Integer)
            Dim oParam As New SqlClient.SqlParameter(Name, Type, Size)
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Function CreateRegistryDetailsParams() As Collection

            objParametersRegistriesDetails = New Collection

            AddParameter_TX("@intCompanyID", System.Data.SqlDbType.Int, 4, "CompanyID")
            AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
            AddParameter_TX("@intDocumentID", System.Data.SqlDbType.Int, 4, "DocumentID")
            AddParameter_TX("@strDocumentNumber", System.Data.SqlDbType.VarChar, 50, "Documentnumber")
            AddParameter_TX("@datDate", System.Data.SqlDbType.DateTime, 8, "[Date]")
            AddParameter_TX("@intMonth", System.Data.SqlDbType.Int, 4, "[Month]")
            AddParameter_TX("@intYear", System.Data.SqlDbType.Int, 4, "[Year]")
            AddParameter_TX("@intAccountID", System.Data.SqlDbType.Int, 4, "AccountID")
            AddParameter_TX("@strAccountClass", System.Data.SqlDbType.Char, 1, "AccountClass")
            AddParameter_TX("@strAccountGroup", System.Data.SqlDbType.Char, 1, "AccountGroup")
            AddParameter_TX("@strAccountGreater", System.Data.SqlDbType.Char, 2, "AccountGreater")
            AddParameter_TX("@strSubAccount", System.Data.SqlDbType.Char, 2, "SubAccount")
            AddParameter_TX("@strAuxiliarAccount", System.Data.SqlDbType.Char, 44, "AuxiliarAccount")
            AddParameter_TX("@intThirdPartyID", System.Data.SqlDbType.Int, 4, "ThirdPartyID")
            AddParameter_TX("@intCenterCostID", System.Data.SqlDbType.Int, 4, "CenterCostID")
            AddParameter_TX("@strMovementType", System.Data.SqlDbType.Char, 1, "MovementType")
            AddParameter_TX("@decValue", System.Data.SqlDbType.Decimal, 9, "[Value]")
            AddParameter_TX("@decBase", System.Data.SqlDbType.Decimal, 9, "Base")
            AddParameter_TX("@strDetail", System.Data.SqlDbType.VarChar, 100, "Detail")
            AddParameter_TX("@blnClosed", System.Data.SqlDbType.Bit, 100, "Closed")
            AddParameter_TX("@intTransactionID", System.Data.SqlDbType.Int, 4, "TransactionID")

            Return objParametersRegistriesDetails
        End Function

        Public Function LoadAccountByOutCome(ByVal mintDocumentNumber As String) As DataSet
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objParameters = New Collection

            AddParameter("@DocumentNumber", DbType.String, mintDocumentNumber, ParameterDirection.Input)
            AddParameter("@TravelAgyBranchId", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "sp_LoadAccountByOutCome"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then
                Return objDatabase.Dataset

            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Function

        Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)
            Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
            objParametersRegistriesDetails.Add(oParam)
        End Function

        Public Function ChangeCustomerDeposit(ByVal strUsuario As String) As Boolean
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim objAuditoria As LogAuditoria.clsLog

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objParameters = New Collection

            AddParameter("@DocumentNumber", DbType.String, Me.DocumentNumber, ParameterDirection.Input)
            AddParameter("@DepositID", DbType.Int32, Me.ID, ParameterDirection.Input)
            AddParameter("@ThirdPartyID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
            AddParameter("@intErr", DbType.Int32, 0, ParameterDirection.InputOutput)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "sp_ChangeCustomerDeposit"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            If objDatabase.ExecuteSP(objParameters) Then
                If objParameters.Item(4).Value = 0 Then
                    objAuditoria = New LogAuditoria.clsLog
                    objAuditoria.DocumentValue = "Doc. #" + CType(Me.DocumentNumber, String) + " - NIT anterior: " + Me.mstrOldThirdPartyDocNum + " / NIT actual: " + Me.mstrNewThirdPartyDocNum
                    objAuditoria.TypeCode = 178
                    objAuditoria.User = strUsuario

                    objAuditoria.UdlFileName = Me.UdlFileName
                    objAuditoria.Save()

                    objAuditoria = Nothing

                    Return True
                Else
                    Return False
                End If
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                Return False
            End If


        End Function
#End Region

#Region "APPLICATION OF DEPOSITS"
        Public Function SaveDepositApplication(ByVal strUsuario As String) As Boolean
            Dim objDatabase As DataBaseCompV2.clsDbOperation
            Dim objAuditoria As LogAuditoria.clsLog
            Dim objParameter As SqlClient.SqlParameter
            Dim ColParametersRegistryDetails As Collection
            Dim intDocumentNumber As Integer
            Dim objCountableMovement As CountableMovement.clsCountableMovement
            Dim objValidateResult As CountableMovement.clsCountableMovement.enResul
            Dim dtDate As Date = Date.Now
            Dim Copvalue As Decimal
            Dim intIndex

            'calcular el total de la aplicacion
            For intIndex = 0 To Me.Invoices.Tables(0).Rows.Count - 1
                Copvalue = Copvalue + CType(Me.Invoices.Tables(0).Rows(intIndex).Item(4), Decimal)
            Next

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
                Return False
            End If

            objDatabase = New DataBaseCompV2.clsDbOperation

            ColParametersRegistryDetails = CreateRegistryDetailsParams()
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

            If objDatabase.OpenCx_Tx() Then
                objDatabase.BeginTrans()
                Try
                    '*****************Inserta la aplicación del Deposito ***************************
                    objParameters = New Collection
                    AddParameter_PTX("@intDocumentNumber", System.Data.SqlDbType.VarChar, mintDocumentnumber, ParameterDirection.Input, 15)
                    AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
                    AddParameter_PTX("@decAmount", System.Data.SqlDbType.Decimal, mdecValue, ParameterDirection.Input, 20)
                    AddParameter_PTX("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
                    AddParameter_PTX("@intConceptID", System.Data.SqlDbType.Int, mintConceptID, ParameterDirection.Input, 4)
                    AddParameter_PTX("@intThirdPartyDepositID", System.Data.SqlDbType.Int, mintThirdPartyDepositID, ParameterDirection.Input, 4)
                    AddParameter_PTX("@intDepositMovementID", System.Data.SqlDbType.Int, mintDepositMovementID, ParameterDirection.Output, 4)
                    AddParameter_PTX("@TRMToApply", System.Data.SqlDbType.Decimal, ApplyTRM, ParameterDirection.Input, 20)
                    AddParameter_PTX("@AmountCOP", SqlDbType.Decimal, Copvalue, ParameterDirection.Input, 20)


                    objDatabase.InsertParameters = objParameters
                    objDatabase.SPName = "SP_SaveTreasuryDepositApplication"
                    objDatabase.ExecuteSP_Tx(objParameters, False)

                    mintDepositMovementID = objParameters.Item(7).Value

                    objParameters = Nothing

                    '************Balance************************************
                    objDatabase.InsertParameters = CreateRegistryDetailParamsBalance()
                    objDatabase.InsertSpName_Tx = "sp_InsertInvoiceMovFromAppDeposit"
                    Call UpDatetBalance()
                    objDatabase.UpdateDs(Balance.Tables("Balance"), False)

                    '***********Borra Temporal************************
                    objParameters = New Collection
                    AddParameter_PTX("@intThirdPartyDepositID", System.Data.SqlDbType.Int, mintThirdPartyDepositID, ParameterDirection.Input, 4)
                    objDatabase.InsertParameters = objParameters
                    objDatabase.SPName = "sp_DeleteTemporal"
                    objDatabase.ExecuteSP_Tx(objParameters, False)

                    '***********'Temporal*******************************
                    objDatabase.InsertParameters = CreateRegistryDetailParamsBalance1()
                    objDatabase.InsertSpName_Tx = "sp_InsertInvoiceMovFromAppDepositTemp"
                    Call UpDatetBalance1()
                    objDatabase.UpdateDs(mdsBalance1.Tables(0), False)

                    objParameters = New Collection
                    AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
                    AddParameter_PTX("@intAccountingDocumentID", System.Data.SqlDbType.Int, 11, ParameterDirection.Input, 4)
                    AddParameter_PTX("@intDNDeposit", System.Data.SqlDbType.VarChar, mintDocumentnumber, ParameterDirection.Input, 15)
                    AddParameter_PTX("@decAmount", System.Data.SqlDbType.Decimal, mdecValue, ParameterDirection.Input, 20)
                    AddParameter_PTX("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
                    AddParameter_PTX("@intThirdPartyDepositID", System.Data.SqlDbType.Int, mintThirdPartyDepositID, ParameterDirection.Input, 4)

                    objDatabase.InsertParameters = objParameters
                    objDatabase.SPName = "sp_ContaAplicacion"
                    objDatabase.ExecuteSP_Tx(objParameters, False)

                    objAuditoria = New LogAuditoria.clsLog

                    Dim drDetail As DataRow
                    Dim LogDocument As String

                    For Each drDetail In mdsBalance.Tables(0).Rows
                        If LogDocument = "" Then
                            LogDocument = mintDocumentnumber & "\" & drDetail.Item("InvoiceNumber")
                        Else
                            LogDocument = LogDocument & "," & mintDocumentnumber & "\" & drDetail.Item("InvoiceNumber")
                        End If
                    Next

                    objAuditoria.DocumentValue = CType(LogDocument, String)
                    objAuditoria.TypeCode = 179
                    objAuditoria.User = strUsuario

                    objAuditoria.UdlFileName = Me.UdlFileName
                    objAuditoria.Save()
                    objAuditoria = Nothing

                    objDatabase.CommmitTrans()
                    Return True
                Catch ex As Exception
                    objDatabase.RollBackTrans()
                    Throw New System.Exception("No se pudo guardar la aplicación del deposito " + ex.ToString)
                    Return False
                Finally
                    objDatabase.CloseCx_Tx()
                    objDatabase = Nothing
                End Try
            End If
            objDatabase = Nothing
        End Function

        Private Function CreateRegistryDetailParamsBalance() As Collection
            objParametersRegistriesDetails = New Collection

            AddParameter_TX("@strInvoiceNumber", System.Data.SqlDbType.VarChar, 100, "InvoiceNumber")
            AddParameter_TX("@decValue", System.Data.SqlDbType.Decimal, 9, "ValueToPay")
            AddParameter_TX("@Pesos", System.Data.SqlDbType.Decimal, 9, "pesos")
            AddParameter_TX("@Dolares", System.Data.SqlDbType.Decimal, 9, "Dolares")
            AddParameter_TX("@strCoinIATACode", System.Data.SqlDbType.VarChar, 3, "CoinIATACode")
            AddParameter_TX("@intInvoiceId", System.Data.SqlDbType.Int, 4, "InvoiceID")
            AddParameter_TX("@intTravelAgencyBranchId", System.Data.SqlDbType.Int, 4, "TravelAgencyBranchId")
            AddParameter_TX("@intThirdPartyID", System.Data.SqlDbType.Int, 10, "ThirdPartyID")
            AddParameter_TX("@intNumero", System.Data.SqlDbType.VarChar, 50, "Numero")
            AddParameter_TX("@TRMtoApply", SqlDbType.Decimal, 20, "TRMForApply")

            Dim oParamo As New SqlClient.SqlParameter("@DocumentId", System.Data.SqlDbType.Int, 4)
            oParamo.Value = Me.ThirdPartyDepositID
            objParametersRegistriesDetails.Add(oParamo)


            Return objParametersRegistriesDetails
        End Function

        Private Function CreateRegistryDetailParamsBalance1() As Collection
            objParametersRegistriesDetails = New Collection

            AddParameter_TX("@intInvoiceId", System.Data.SqlDbType.Int, 4, "InvoiceID")
            AddParameter_TX("@strCoinIATACode", System.Data.SqlDbType.VarChar, 3, "CoinIATACode")
            AddParameter_TX("@TRMtoApply", SqlDbType.Decimal, 20, "TRM")
            AddParameter_TX("@decValue", System.Data.SqlDbType.Decimal, 9, "Valor")
            AddParameter_TX("@DepositID", System.Data.SqlDbType.Int, 4, "DepositID")

            Return objParametersRegistriesDetails
        End Function

        Private Function UpDatetBalance()
            Dim objTreasuryMovement As New clsCreateTreassuryDatasets
            mdsBalance = objTreasuryMovement.CreateDataSetBalance
            objTreasuryMovement = Nothing
            Dim intIndex As Integer

            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim objRow As DataRow

            For intIndex = 0 To mdsInvoice.Tables(0).Rows.Count - 1
                objRow = mdsBalance.Tables(0).NewRow
                objRow("InvoiceNumber") = mdsInvoice.Tables(0).Rows(intIndex).Item("InvoiceNumber")
                objRow("Pesos") = Format(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoCOP"), "###,###,###.00")
                objRow("Dolares") = Format(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoUSD"), "###,###,###.00")
                If Me.DepositCoinIATACode = "COP" Then
                    objRow("ValueToPay") = Format(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoCOP"), "###,###,###.00")
                Else
                    objRow("ValueToPay") = Format(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoUSD"), "###,###,###.00")
                End If
                'objRow("ValueToPay") = mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicado")
                objRow("CoinIATACode") = Me.DepositCoinIATACode
                objRow("InvoiceId") = mdsInvoice.Tables(0).Rows(intIndex).Item("InvoiceId")
                objRow("TravelAgencyBranchId") = Me.mintAgencyBranchID
                objRow("ThirdPartyID") = Me.ThirdPartyID
                objRow("Numero") = Me.DocumentNumber
                objRow("TRMForApply") = Me.TRMAForApply
                'objRow("Numero") = mintDepositMovementID
                mdsBalance.Tables(0).Rows.Add(objRow)
            Next
        End Function

        Private Function UpDatetBalance1()
            Dim objTreasuryMovement As New clsCreateTreassuryDatasets
            mdsBalance1 = objTreasuryMovement.CreateDataSetBalance1
            objTreasuryMovement = Nothing
            Dim intIndex As Integer

            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim objRow As DataRow

            For intIndex = 0 To mdsInvoice.Tables(0).Rows.Count - 1
                objRow = mdsBalance1.Tables(0).NewRow
                objRow("InvoiceId") = mdsInvoice.Tables(0).Rows(intIndex).Item("InvoiceId")
                objRow("CoinIATACode") = mdsInvoice.Tables(0).Rows(intIndex).Item("CoinIataCode")
                objRow("TRM") = mdsInvoice.Tables(0).Rows(intIndex).Item("TRMINVOICE")

                If Me.DepositCoinIATACode = "COP" Then
                    objRow("Valor") = mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoCOP")
                Else
                    objRow("Valor") = mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoUSD")
                End If

                objRow("DepositID") = Me.ThirdPartyDepositID

                mdsBalance1.Tables(0).Rows.Add(objRow)
            Next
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

    End Class

End Namespace
