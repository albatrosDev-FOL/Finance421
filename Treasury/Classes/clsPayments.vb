'Author:         ELKIN RODRIGUEZ M
'Creation Date:  11/02/2004
'Purpose:        Customer Deposits
'Modified By:    ELKIN RODRIGUEZ M
'Update Date:    19/03/2004

Imports LogAuditoria
Imports DB_Component_V2
Imports Treasury.Treasury

Namespace Treasury

    Public Class clsPayments

#Region "Variables"
  Private mdatCheckDate As DateTime
  Private mdatPaymentDate As DateTime

  Private mintBankID As Integer
  Private mstrBeneficiary As String
  Private mstrObservation As String
  Private mstrAccountNumber As String
  Private mintCheckNumber As Integer
  Private mstrConceptSign As String
  Private mintCashBankID As Integer
  Private mstrCashAccountNumber As String
  Private mintTCBankID As Integer
  Private mstrTCAccountNumber As String
  Private mintCompanyID As Integer
  Private mintInitialRC As Integer
  Private mintFinalRC As Integer
  Private mintConceptID As Integer
  Private mintRCToAnnulate As Integer
  Private mstrBankName As String
  Private mdecTRM As Decimal

  'Datasets**************
  Private mdsDocumentDetail As DataSet
  Private mdsContab As DataSet
  Private mdsPaymentDetail As DataSet
  Private mdsAccountMovement As DataSet
  Private mdsBalance As DataSet
  Private mdsCont As DataSet
  Private mdsInvoice As DataSet

  Private mintID As Integer
  Private mintAgencyBranchID As Integer
  Private mintDocumentId As Integer
    Private mintDocumentnumber As String = "0"
  Private mintDocumentNumberID As Integer
  Private mintThirdPartyID As Integer
  Private mintCenterCostID As Integer
  Private mintMovementType As Integer
  Private mdecValue As Decimal
  Private decBase As Decimal
  Private mstrDetail As String
  Private mblnClosed As Boolean
  Private intTransactionID As Integer
  Private mintAccountingDocumentID As Integer = 4 'Recibo de Caja
  Private objParametersRegistriesDetails As Collection
  Private mintTreasuryTransactionTypeID As Integer
  Private mintCheckId As Integer

  Private mstrMessageError As String
  Private mstrDate As String
  Private mstrUdlFileName As String
  Private objParameters As Collection
  Private mdatFinalDate As DateTime
  Private mdatInitialDate As DateTime
  Private mintCheckStockID As Integer
  Private mdecBase As Decimal
  Private mstrCoinIATACode As String
    Private mstrDocumentNumber1 As String

    Private mintDocumId As Integer

#End Region

#Region "Properties"

    Public Property DocumId() As Integer
        Get
            Return mintDocumId
        End Get
        Set(ByVal Value As Integer)
            mintDocumId = Value
        End Set
    End Property

    Public Property Documentnumber1() As String
        Get
            Return mstrDocumentNumber1
        End Get
        Set(ByVal Value As String)
            mstrDocumentNumber1 = Value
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

    Public Property CoinIATACode() As String
        Get
            Return mstrCoinIATACode
        End Get
        Set(ByVal Value As String)
            mstrCoinIATACode = Value
        End Set
    End Property

    Public Property Base() As Decimal
        Get
            Return mdecBase
        End Get
        Set(ByVal Value As Decimal)
            mdecBase = Value
        End Set
    End Property

    Public Property CheckDate() As DateTime
        Get
            Return mdatCheckDate
        End Get
        Set(ByVal Value As DateTime)
            mdatCheckDate = Value
        End Set
    End Property

    Public Property PaymentDate() As DateTime
        Get
            Return mdatPaymentDate
        End Get
        Set(ByVal Value As DateTime)
            mdatPaymentDate = Value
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

    Public Property RCToAnnulate() As Integer
        Get
            Return mintRCToAnnulate
        End Get

        Set(ByVal Value As Integer)
            mintRCToAnnulate = Value
        End Set
    End Property

    Public Property IssueDate() As String
        Get
            Return mstrDate
        End Get
        Set(ByVal Value As String)
            mstrDate = Value
        End Set
    End Property

    Public Property BankID() As Integer
        Get
            Return mintBankID
        End Get
        Set(ByVal Value As Integer)
            mintBankID = Value
        End Set
    End Property '

    Public Property CheckStockID() As Integer
        Get
            Return mintCheckStockID
        End Get
        Set(ByVal Value As Integer)
            mintCheckStockID = Value
        End Set
    End Property

    Public Property CheckID() As Integer
        Get
            Return mintCheckId
        End Get
        Set(ByVal Value As Integer)
            mintCheckId = Value
        End Set
    End Property
    Public Property Beneficiary() As String
        Get
            Return mstrBeneficiary
        End Get
        Set(ByVal Value As String)
            mstrBeneficiary = Value
        End Set
    End Property

    Public Property BankName() As String
        Get
            Return mstrBankName
        End Get
        Set(ByVal Value As String)
            mstrBankName = Value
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
            Return mstrAccountNumber
        End Get
        Set(ByVal Value As String)
            mstrAccountNumber = Value
        End Set
    End Property

    Public Property CheckNumber() As Integer
        Get
            Return mintCheckNumber
        End Get
        Set(ByVal Value As Integer)
            mintCheckNumber = Value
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
    Public Property InitialRC() As Integer
        Get
            Return mintInitialRC
        End Get
        Set(ByVal Value As Integer)
            mintInitialRC = Value
        End Set
    End Property

    Public Property FinalRC() As Integer
        Get
            Return mintFinalRC
        End Get
        Set(ByVal Value As Integer)
            mintFinalRC = Value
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

    Public Property DocumentNumber() As String
        Get
            Return mintDocumentnumber
        End Get
        Set(ByVal Value As String)
            mintDocumentnumber = Value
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

    Public Property CompanyID() As Integer
        Get
            Return mintCompanyID
        End Get
        Set(ByVal Value As Integer)
            mintCompanyID = Value
        End Set
    End Property

    Public Property ConceptSign() As String
        Get
            Return mstrConceptSign
        End Get
        Set(ByVal Value As String)
            mstrConceptSign = Value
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

    Public Property AccountingDocumentID() As Integer
        Get
            Return mintAccountingDocumentID
        End Get
        Set(ByVal Value As Integer)
            mintAccountingDocumentID = Value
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

    Public Property Invoices() As DataSet
        Get
            Return mdsInvoice
        End Get
        Set(ByVal Value As DataSet)
            mdsInvoice = Value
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

    Public Property AccountMovement() As DataSet
        Get
            Return mdsAccountMovement
        End Get
        Set(ByVal Value As DataSet)
            mdsAccountMovement = Value
        End Set
    End Property

    Public Property DocumentDetail() As DataSet
        Get
            Return mdsDocumentDetail
        End Get
        Set(ByVal Value As DataSet)
            mdsDocumentDetail = Value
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

    Public Property Contabilization() As DataSet
        Get
            Return mdsContab
        End Get
        Set(ByVal Value As DataSet)
            mdsContab = Value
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

#Region "SAVE PAYMENTS"
    Public Function SavePayment(ByVal strUsuario As String) As Boolean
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

        AddParameter_PTX("@intCheckID", System.Data.SqlDbType.Int, mintCheckId, ParameterDirection.Input, 4)
        AddParameter_PTX("@intCheckNumber", System.Data.SqlDbType.Int, mintCheckNumber, ParameterDirection.Input, 4)
        AddParameter_PTX("@strAccountNumber", System.Data.SqlDbType.VarChar, mstrAccountNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strObservation", System.Data.SqlDbType.VarChar, mstrObservation, ParameterDirection.Input, 500)
        AddParameter_PTX("@decAmount", System.Data.SqlDbType.Decimal, mdecValue, ParameterDirection.Input, 8)
        AddParameter_PTX("@strBeneficiary", System.Data.SqlDbType.VarChar, mstrBeneficiary, ParameterDirection.Input, 50)
        AddParameter_PTX("@intBankID", System.Data.SqlDbType.Int, mintBankID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intAccountingDocumentID", System.Data.SqlDbType.Int, mintAccountingDocumentID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intTransactionTypeID", System.Data.SqlDbType.Int, mintTreasuryTransactionTypeID, ParameterDirection.Input, 4)
        AddParameter_PTX("@decTRM", System.Data.SqlDbType.Decimal, mdecTRM, ParameterDirection.Input, 8)
        AddParameter_PTX("@datPaymentDate", System.Data.SqlDbType.DateTime, mdatPaymentDate, ParameterDirection.Input, 10)
        AddParameter_PTX("@datCheckDate", System.Data.SqlDbType.DateTime, mdatCheckDate, ParameterDirection.Input, 10)
        AddParameter_PTX("@intDocumentNumber", System.Data.SqlDbType.VarChar, mintDocumentnumber, ParameterDirection.InputOutput, 50)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "sp_SaveWithdrawal"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objDatabase.ExecuteSP(objParameters)

                objParameter = objParameters.Item(objParameters.Count)
                mintDocumentnumber = objParameter.Value
                objParameter = Nothing

                If mintDocumentnumber = -1 Or mintDocumentnumber = 0 Then
                    Throw New System.Exception("El Número de egreso ya existe, verifique el consecutivo")
                    Return False
                End If

                '************Balance************************************
                If UpDatetBalance() > 0 Then
                    objDatabase.InsertParameters = CreateRegistryDetailParamsBalance()
                    objDatabase.InsertSpName_Tx = "sp_PayToThirdParty"

                    objDatabase.UpdateDs(Balance.Tables("Balance"), False)

                    objAuditoria = New LogAuditoria.clsLog
                    objParameter = objParameters.Item(objParameters.Count)
                End If

                '******************INSERTA EL MOVIMIENTO****************************
                objDatabase.InsertParameters = CreateRegistryContabParams()
                objDatabase.InsertSpName_Tx = "sp_InsertCountableMovementOutCome"

                objDatabase.UpdateDs(UpDateContabEgreso.Tables(0), False)  '***DATASET      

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
                Throw New System.Exception("No se pudo guardar el egreso " + ex.Message)
                objDatabase.RollBackTrans()
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If

        objDatabase = Nothing
    End Function
#End Region

#Region "SAVE OUTCOME ANNULATION"

    Public Function SavePaymentAnnulation(ByVal bAnulCheque As Boolean, _
                                          ByVal strUsuario As String) As Boolean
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
        AddParameter_PTX("@intDocumentNumber", System.Data.SqlDbType.VarChar, mstrDocumentNumber1, ParameterDirection.Input, 50)
        AddParameter_PTX("@blnAnularCheque", System.Data.SqlDbType.Bit, bAnulCheque, ParameterDirection.Input, 1)

        If IsDBNull(Me.DocumId) Then
            Me.DocumId = 5
        End If
        AddParameter_PTX("@intDocumId", System.Data.SqlDbType.Int, Me.DocumId, ParameterDirection.Input, 4)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                objDatabase.SPName = "Sp_SavePaymentAnnulation"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                objDatabase.ExecuteSP_Tx(objParameters, False)

                objParameter = objParameters.Item(objParameters.Count)
                mstrDocumentNumber1 = objParameter.Value
                objParameter = Nothing

                '************Auditoria*************************
                objAuditoria = New LogAuditoria.clsLog
                objParameter = objParameters.Item(objParameters.Count)

                '131 Recibo de Caja
                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.DocumentValue = mstrDocumentNumber1
                objAuditoria.TypeCode = 131
                objAuditoria.User = strUsuario
                objAuditoria.Save()

                objDatabase.CommmitTrans()

                Return True

                objAuditoria = Nothing

            Catch ex As Exception
                objDatabase.RollBackTrans()
                Throw New System.Exception("No se pudo anular el recibo " + ex.ToString)
                Return False

            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If

        objDatabase = Nothing
    End Function

#End Region

#Region "Verificaciones"
    Public Function VerifyDocumentState() As Integer
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsAgencies As DataSet
        Dim objRow As DataRow
        Dim mintCount As Integer
        Dim intRemainning As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intDocumentNumber", DbType.Int32, mintDocumentnumber, ParameterDirection.Input)
        AddParameter("@intAccountingDocumentID", DbType.Int32, mintAccountingDocumentID, ParameterDirection.Input)
        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_VerifyDocumentState"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsAgencies = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsAgencies) Then
            If dsAgencies.Tables(0).Rows.Count > 0 Then
                objRow = dsAgencies.Tables(0).Rows.Item(0)
                intRemainning = CType(objRow.Item("StateID"), Integer)
            Else
                intRemainning = 0
            End If
        End If

        Return intRemainning
        objDatabase = Nothing
    End Function

    Public Function ValidateExistChecks() As Integer
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsAgencies As DataSet
        Dim objRow As DataRow
        Dim mintCount As Integer
        Dim intRemainning As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intDocumentNumber", DbType.Int32, mintDocumentnumber, ParameterDirection.Input)
        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intCount", DbType.Int32, 0, ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_ValidatePaymentWithChecks"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset


        If objDatabase.ExecuteSP(objParameters) Then
            ValidateExistChecks = objParameters.Item(2).Value

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        objDatabase = Nothing
    End Function


    Public Function VerifyIfDocumentExists() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsAgencies As DataSet
        Dim objRow As DataRow
        Dim mintCount As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intDocumentNumber", DbType.Int32, mintDocumentnumber, ParameterDirection.Input)
        AddParameter("@intAccountingDocumentID", DbType.Int32, mintAccountingDocumentID, ParameterDirection.Input)
        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_VerifyIfDocumentExists"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsAgencies = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsAgencies) Then
            If dsAgencies.Tables(0).Rows.Count <> 0 Then
                objRow = dsAgencies.Tables(0).Rows.Item(0)

                'Number of DeffaultAccounts Already Defined
                Select Case objRow.Item("CountND")
                    Case Is = 0
                        Return True
                    Case Is > 0
                        Return False
                End Select
            End If
        End If
        objDatabase = Nothing
    End Function

    Public Function VerifyIfCheckInStock() As Integer
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsAgencies As DataSet
        Dim objRow As DataRow
        Dim mintCount As Integer
        Dim intRemainning As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_VerifyIFCheckInStock"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsAgencies = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsAgencies) Then
            If dsAgencies.Tables(0).Rows.Count <> 0 Then
                objRow = dsAgencies.Tables(0).Rows.Item(0)
                intRemainning = objRow.Item("Remainning")
            End If
        End If

        Return intRemainning
        objDatabase = Nothing
    End Function

    Public Function VerifyIfTreasuryBalance() As Decimal
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsAgencies As DataSet
        Dim objRow As DataRow
        Dim mintCount As Integer
        Dim decRemainning As Decimal

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_VerifyIfTreasuryBalance"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsAgencies = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsAgencies) Then
            If dsAgencies.Tables(0).Rows.Count <> 0 Then
                objRow = dsAgencies.Tables(0).Rows.Item(0)
                decRemainning = objRow.Item("Balance")
            End If
        End If
        objDatabase = Nothing
        Return decRemainning
    End Function
#End Region

#Region "Methods"

    Public Function ListBalanceSupplier() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@datDate", DbType.DateTime, Me.PaymentDate, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListBalanceSupplierPerDate"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Private Function UpDatetBalance() As Integer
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
            objRow("ValueToPay") = mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicado")
            objRow("CoinIATACode") = Me.CoinIATACode
            objRow("InvoiceId") = mdsInvoice.Tables(0).Rows(intIndex).Item("InvoiceId")
            objRow("TravelAgencyBranchId") = Me.mintAgencyBranchID
            mdsBalance.Tables(0).Rows.Add(objRow)
        Next
        Return intIndex
    End Function

    Private Function UpDateContabEgreso() As DataSet
        Dim dsCountableMovement As New DataSet
            Dim objEgreso As New clsCreateTreassuryDatasets
            dsCountableMovement = objEgreso.EgresoDataset
        objEgreso = Nothing

        Dim decBase As Decimal

        Dim intIndex As Integer
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn
        Dim objRow As DataRow

        For intIndex = 0 To mdsContab.Tables(0).Rows.Count - 1
            objRow = dsCountableMovement.Tables(0).NewRow

            objRow("CompanyID") = mdsContab.Tables(0).Rows(intIndex).Item("CompanyID")
            objRow("AgencyBranchID") = mdsContab.Tables(0).Rows(intIndex).Item("AgencyBranchID")
            objRow("DocumentID") = 5
            objRow("DocumentNumber") = CStr(mintDocumentnumber)
            objRow("Date") = Me.PaymentDate
            objRow("Month") = Month(Me.PaymentDate)
            objRow("Year") = Year(Me.PaymentDate)
            objRow("AccountID") = mdsContab.Tables(0).Rows(intIndex).Item("AccountID")
            objRow("AccountClass") = mdsContab.Tables(0).Rows(intIndex).Item("AccountClass")
            objRow("AccountGroup") = mdsContab.Tables(0).Rows(intIndex).Item("AccountGroup")
            objRow("AccountGreater") = mdsContab.Tables(0).Rows(intIndex).Item("AccountGreater")
            objRow("SubAccount") = mdsContab.Tables(0).Rows(intIndex).Item("SubAccount")
            objRow("AuxiliarAccount") = mdsContab.Tables(0).Rows(intIndex).Item("AuxiliarAccount")
            objRow("ThirdPartyID") = mdsContab.Tables(0).Rows(intIndex).Item("ThirdPartyID")
            objRow("CenterCostID") = mdsContab.Tables(0).Rows(intIndex).Item("CenterCostID")
            objRow("MovementType") = mdsContab.Tables(0).Rows(intIndex).Item("MovementType")
            objRow("Value") = mdsContab.Tables(0).Rows(intIndex).Item("Value")
            objRow("Base") = mdsContab.Tables(0).Rows(intIndex).Item("Base")
            objRow("Detail") = mdsContab.Tables(0).Rows(intIndex).Item("Detail")
            objRow("Closed") = mdsContab.Tables(0).Rows(intIndex).Item("Closed")
            objRow("TransactionID") = 8 'mdsContab.Tables(0).Rows(intIndex).Item("TransactionID")

            dsCountableMovement.Tables(0).Rows.Add(objRow)
        Next

        Return dsCountableMovement
        dsCountableMovement = Nothing
        objEgreso = Nothing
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

    Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
        objParametersRegistriesDetails.Add(oParam)
    End Function
#End Region

    Private Sub InsertDocumentNumberIntoDataSets(ByVal dsDataset As DataSet, ByVal intDocumentNumber As Integer)
        Dim intIndex As Integer
        For intIndex = 0 To dsDataset.Tables(0).Rows.Count - 1
            dsDataset.Tables(0).Rows(intIndex).Item("DocumentNumber") = objParameters.Item("DocumentNumber").value()
        Next
    End Sub

#Region "DATASETS"
    Private Sub CreateDocumentDetail()
            Dim objPaymentMethods As New clsCreateTreassuryDatasets
            mdsDocumentDetail = objPaymentMethods.DocumentDetailsDataset
        objPaymentMethods = Nothing
    End Sub

    Private Sub CreateContabilizationDS()
            Dim objCont As New clsCreateTreassuryDatasets
            mdsCont = objCont.ContabilizationDataset
        objCont = Nothing
    End Sub
#End Region

#Region "CreateRegistryDetailsParams"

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

    Private Function CreateRegistryDetailParamsBalance() As Collection
        objParametersRegistriesDetails = New Collection
        AddParameter_TX("@strInvoiceNumber", System.Data.SqlDbType.VarChar, 100, "InvoiceNumber")
        AddParameter_TX("@decValue", System.Data.SqlDbType.Decimal, 9, "ValueToPay")
        AddParameter_TX("@strCoinIATACode", System.Data.SqlDbType.VarChar, 3, "CoinIATACode")
        AddParameter_TX("@intInvoiceId", System.Data.SqlDbType.Int, 4, "InvoiceID")
        AddParameter_TX("@intTravelAgencyBranchId", System.Data.SqlDbType.Int, 4, "TravelAgencyBranchId")
        Return objParametersRegistriesDetails
    End Function
#End Region

End Class


End Namespace
