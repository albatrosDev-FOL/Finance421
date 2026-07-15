'Author:         ELKIN RODRIGUEZ M
'Creation Date:  11/02/2004
'Purpose:        Customer Deposits
'Modified By:    ELKIN RODRIGUEZ M
'Update Date:    19/03/2004

Imports LogAuditoria
Imports DB_Component_V2
Imports Treasury.Treasury


Public Class TreasuryWithdrawal

#Region "Variables"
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
    Private mintRCToAnnulate As String
    Private mintRCToAnnulates As String
    Private mstrBankName As String


    'Datasets**************
    Private mdsDocumentDetail As DataSet
    Private mdsConcepts As DataSet
    Private mdsPaymentDetail As DataSet
    Private mdsAccountMovement As DataSet
    Private mdsBalance As DataSet
    Private mdsCont As DataSet
    Private mdsDeposit As DataSet

    Private mintID As Integer
    Private mintAgencyBranchID As Integer
    Private mintDocumentId As Integer
    Private mstrDocumentnumber As String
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
    Private mdatDate As DateTime
    Private mdatInitialDate As DateTime
    Private mintCheckStockID As Integer
    Private mdecBase As Decimal
    Private mdecTRM As Decimal
    Private mdatPaymentDate As DateTime
    Private mdecValueChechk As Decimal

    '*********Dataset Nuevos
    Private mdsContabilidad As DataSet
    Private mdsFormasdePago As DataSet
    Private mintDocumId As Integer


    Private mintISAnulled As Integer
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
    Public Property ISAnulled() As Integer
        Get
            Return mintISAnulled
        End Get
        Set(ByVal Value As Integer)
            mintISAnulled = Value
        End Set
    End Property
    Public Property dsDeposit() As DataSet
        Get
            Return mdsDeposit
        End Get
        Set(ByVal Value As DataSet)
            mdsDeposit = Value
        End Set
    End Property

    Public Property ValueChechk() As Decimal
        Get
            Return mdecValueChechk
        End Get
        Set(ByVal Value As Decimal)
            mdecValueChechk = Value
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

    Public Property Base() As Decimal
        Get
            Return mdecBase
        End Get
        Set(ByVal Value As Decimal)
            mdecBase = Value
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

    Public Property NoteDate() As DateTime
        Get
            Return mdatDate
        End Get
        Set(ByVal Value As DateTime)
            mdatDate = Value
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

    Public Property RCToAnnulate() As String
        Get
            Return mintRCToAnnulate
        End Get
        Set(ByVal Value As String)
            mintRCToAnnulate = Value
        End Set
    End Property
    Public Property RCToAnnulates() As String
        Get
            Return mintRCToAnnulates
        End Get
        Set(ByVal Value As String)
            mintRCToAnnulates = Value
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
            Return mstrDocumentnumber
        End Get
        Set(ByVal Value As String)
            mstrDocumentnumber = Value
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

    Public Property ConceptDataset() As DataSet
        Get
            Return mdsConcepts
        End Get
        Set(ByVal Value As DataSet)
            mdsConcepts = Value
        End Set
    End Property

    Public Property ContabilidadNotas() As DataSet
        Get
            Return mdsContabilidad
        End Get
        Set(ByVal Value As DataSet)
            mdsContabilidad = Value
        End Set
    End Property

    Public Property Formasdepago() As DataSet
        Get
            Return mdsFormasdePago
        End Get
        Set(ByVal Value As DataSet)
            mdsFormasdePago = Value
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

#Region "SAVE CHECKS"
    Public Function SaveChecks(ByVal strUsuario As String) As Boolean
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
        AddParameter_PTX("@strObservation", System.Data.SqlDbType.VarChar, mstrObservation, ParameterDirection.Input, 50)
        AddParameter_PTX("@decAmount", System.Data.SqlDbType.Decimal, mdecValue, ParameterDirection.Input, 8)
        AddParameter_PTX("@strBeneficiary", System.Data.SqlDbType.VarChar, mstrBeneficiary, ParameterDirection.Input, 50)
        AddParameter_PTX("@intBankID", System.Data.SqlDbType.Int, mintBankID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intAccountingDocumentID", System.Data.SqlDbType.Int, mintAccountingDocumentID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intTransactionTypeID", System.Data.SqlDbType.Int, mintTreasuryTransactionTypeID, ParameterDirection.Input, 4)
        AddParameter_PTX("@decTRM", System.Data.SqlDbType.Decimal, mdecTRM, ParameterDirection.Input, 8)
        AddParameter_PTX("@datPaymentDate", System.Data.SqlDbType.DateTime, mdatPaymentDate, ParameterDirection.Input, 10)
        AddParameter_PTX("@datCheckDate", System.Data.SqlDbType.DateTime, mdatPaymentDate, ParameterDirection.Input, 10)
        AddParameter_PTX("@intConceptID", System.Data.SqlDbType.Int, mintConceptID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intDocumentNumber", System.Data.SqlDbType.Int, CInt(Me.DocumentNumber), ParameterDirection.InputOutput, 15)
        AddParameter_PTX("@intID", System.Data.SqlDbType.Int, 0, ParameterDirection.Output, 15)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "sp_SaveDepositSupplier"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objDatabase.ExecuteSP(objParameters)

                objParameter = objParameters.Item(objParameters.Count - 1)
                mstrDocumentnumber = objParameter.Value
                objParameter = Nothing

                If mstrDocumentnumber = -1 Or mstrDocumentnumber = 0 Then
                    Throw New System.Exception("El Número de egreso ya existe, verifique el consecutivo")
                    Return False
                Else
                    Me.ConceptID = objParameters.Item(objParameters.Count).Value
                End If

                '******************DATASET DE DETALLES DEL DOCUMENTO****************************
                'objDatabase.InsertParameters = CreateRegistryDocumentDetail()
                'objDatabase.InsertSpName_Tx = "SP_InsertDocumentDetailOutcomes"

                'Call UpDateConceptDetails()
                'objDatabase.UpdateDs(mdsDocumentDetail.Tables(0), False)  '***DATASET    



                '************Auditoria*************************
                objAuditoria = New LogAuditoria.clsLog
                objParameter = objParameters.Item(objParameters.Count)

                '131 Recibo de Caja
                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.DocumentValue = mstrDocumentnumber
                objAuditoria.TypeCode = 106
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

#Region "SAVE TREASURY NOTES"

    Public Function SaveNotes(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter
        Dim ColParametersRegistryDetails As Collection
        Dim intDocumentNumber As Integer
        Dim intIndex As Integer
        Dim objCountableMovement As CountableMovement.clsCountableMovement
        Dim objValidateResult As CountableMovement.clsCountableMovement.enResul
        Dim intTreasuryDocumentID As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter_PTX("@strAccountNumber", System.Data.SqlDbType.VarChar, mstrAccountNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strObservation", System.Data.SqlDbType.VarChar, mstrObservation, ParameterDirection.Input, 50)
        AddParameter_PTX("@decAmount", System.Data.SqlDbType.Decimal, mdecValue, ParameterDirection.Input, 8)
        AddParameter_PTX("@intBankID", System.Data.SqlDbType.Int, mintBankID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intAccountingDocumentID", System.Data.SqlDbType.Int, mintAccountingDocumentID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intTransactionTypeID", System.Data.SqlDbType.Int, mintTreasuryTransactionTypeID, ParameterDirection.Input, 4)
        AddParameter_PTX("@decTRM", System.Data.SqlDbType.Decimal, mdecTRM, ParameterDirection.Input, 8)
        AddParameter_PTX("@datDate", System.Data.SqlDbType.DateTime, Me.NoteDate, ParameterDirection.Input, 10)
        AddParameter_PTX("@strDocumentNumber", System.Data.SqlDbType.VarChar, mstrDocumentnumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intTreasuryDocumentID", System.Data.SqlDbType.BigInt, intTreasuryDocumentID, ParameterDirection.InputOutput, 4)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()
                objDatabase.SPName = "sp_SaveTreasuryNotes"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                If objDatabase.ExecuteSP(objParameters) = False Then
                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                    Return False
                End If

                objParameter = objParameters.Item(objParameters.Count)
                intTreasuryDocumentID = objParameter.Value
                objParameter = Nothing

                '******************DATASET DE DETALLES DEL DOCUMENTO****************************
                'objDatabase.InsertParameters = CreateRegistryDocumentDetailNotes()
                'objDatabase.InsertSpName_Tx = "SP_InsertTreasuryDocumentDetailNotes"
                'Call UpDateConceptDetails(intTreasuryDocumentID)
                'objDatabase.UpdateDs(mdsDocumentDetail.Tables(0), False) '***DATASET 

                '******************* Dataset Formas de Pago *************************************
                objDatabase.InsertParameters = CreateRegistryPaymentsNotes()
                objDatabase.InsertSpName_Tx = "SP_InsertTreasuryPaymentsNotes"
                Call UpDatePayments(intTreasuryDocumentID)
                objDatabase.UpdateDs(mdsFormasdePago.Tables(0), False)

                '******************Contabilización Nota ************************
                'objParameters = New Collection
                'AddParameter_PTX("@intDocumentNumber", System.Data.SqlDbType.Int, CInt(mstrDocumentnumber), ParameterDirection.Input, 4)
                'AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
                'AddParameter_PTX("@intAccountingDocumentID", System.Data.SqlDbType.Int, mintAccountingDocumentID, ParameterDirection.Input, 4)
                'AddParameter_PTX("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
                'objDatabase.SPName = "SP_ContabNotes"
                'objDatabase.InsertSpName_Tx = "SP_ContabNotes"
                'If objDatabase.ExecuteSP_Tx(objParameters, False) = False Then
                'Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                'Return False
                'End If

                '******************Contabilización Nota ************************
                objDatabase.InsertParameters = CreateRegistryDetailsParams()
                objDatabase.InsertSpName_Tx = "sp_InsertCountableMovementNotes"
                Call UpDateCountable()
                Call UpdateConta1()
                objDatabase.UpdateDs(mdsContabilidad.Tables(0), False)

                '************Auditoria*************************
                objAuditoria = New LogAuditoria.clsLog

                objParameter = objParameters.Item(objParameters.Count)

                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.DocumentValue = mstrDocumentnumber

                If Me.AccountingDocumentID = 14 Then
                    objAuditoria.TypeCode = 158
                Else
                    objAuditoria.TypeCode = 160
                End If

                objAuditoria.User = strUsuario
                objAuditoria.Save()

                objDatabase.CommmitTrans()

                Return True

                objAuditoria = Nothing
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
#End Region

#Region "SAVE ANNULLATION"
    Public Function SaveDocumentDevolution(ByVal strUsuario As String, ByVal intCheckOrCashID As Integer) As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter
        Dim ColParametersRegistryDetails As Collection
        Dim intDocumentNumber As Integer
        Dim intIndex As Integer
        Dim objCountableMovement As CountableMovement.clsCountableMovement
        Dim objValidateResult As CountableMovement.clsCountableMovement.enResul
        Dim intTreasuryDocumentID As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        '@intCheckOrCash int,
        AddParameter_PTX("@intCheckOrCash", System.Data.SqlDbType.Int, intCheckOrCashID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intCheckStockID", System.Data.SqlDbType.Int, mintCheckStockID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strAccountNumber", System.Data.SqlDbType.VarChar, mstrAccountNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strObservation", System.Data.SqlDbType.VarChar, mstrObservation, ParameterDirection.Input, 50)
        AddParameter_PTX("@decAmount", System.Data.SqlDbType.Decimal, mdecValue, ParameterDirection.Input, 8)
        AddParameter_PTX("@strBeneficiary", System.Data.SqlDbType.VarChar, mstrBeneficiary, ParameterDirection.Input, 50)
        AddParameter_PTX("@intBankID", System.Data.SqlDbType.Int, mintBankID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intAccountingDocumentID", System.Data.SqlDbType.Int, mintAccountingDocumentID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intTransactionTypeID", System.Data.SqlDbType.Int, mintTreasuryTransactionTypeID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intRCToAnnulate", System.Data.SqlDbType.Int, mintRCToAnnulate, ParameterDirection.Input, 4)
        AddParameter_PTX("@intDocumentNumber", System.Data.SqlDbType.VarChar, "0", ParameterDirection.InputOutput, 20)
        AddParameter_PTX("@intTreasuryDocumentID", System.Data.SqlDbType.Int, intTreasuryDocumentID, ParameterDirection.InputOutput, 4)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "sp_SaveTreasuryDevolution"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                If objDatabase.ExecuteSP(objParameters) = False Then
                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                    Return False
                End If

                objParameter = objParameters.Item(objParameters.Count)
                mstrDocumentnumber = objParameter.Value
                objParameter = Nothing

                '******************DATASET DE DETALLES DEL DOCUMENTO****************************
                objDatabase.InsertParameters = CreateRegistryDocumentDetail()
                objDatabase.InsertSpName_Tx = "SP_InsertTreasuryDocumentDetail"

                Call UpDateConceptDetails(intTreasuryDocumentID)
                objDatabase.UpdateDs(mdsDocumentDetail.Tables(0), False)  '***DATASET      

                ''******************CONTABILIZACIÓN************************************
                objDatabase.InsertParameters = CreateRegistryCont()
                objDatabase.InsertSpName_Tx = "SP_INS_COUNT_MOV_FROM_TREAS_WITHDRAWALS"

                Call UpDatetContabilization()
                objDatabase.UpdateDs(mdsCont.Tables(0), False)  '***DATASET  


                '************Auditoria*************************
                objAuditoria = New LogAuditoria.clsLog
                objParameter = objParameters.Item(objParameters.Count)

                '131 Recibo de Caja
                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.DocumentValue = mstrDocumentnumber
                objAuditoria.TypeCode = 131
                objAuditoria.User = strUsuario
                objAuditoria.Save()

                objDatabase.CommmitTrans()
                Return True
                objAuditoria = Nothing

            Catch ex As Exception
                objDatabase.RollBackTrans()
                Throw New System.Exception("No se pudo guardar el egreso " + ex.ToString)
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If

        objDatabase = Nothing
    End Function

    Public Function SaveAnullationNotes(ByVal strusuario As String)
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intAccountingDocumentID", System.Data.SqlDbType.Int, mintAccountingDocumentID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intDocumentNumber", System.Data.SqlDbType.VarChar, mstrDocumentnumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intTransactionTypeID", System.Data.SqlDbType.Int, Me.TreasuryTransactionTypeID, ParameterDirection.Input, 4)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                objDatabase.SPName = "SP_SaveNotesAnullation"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                objDatabase.ExecuteSP_Tx(objParameters, False)

                '************Auditoria*************************
                objAuditoria = New LogAuditoria.clsLog

                '131 Recibo de Caja
                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.DocumentValue = mstrDocumentnumber
                If Me.AccountingDocumentID = 14 Then
                    objAuditoria.TypeCode = 159
                Else
                    objAuditoria.TypeCode = 168
                End If
                objAuditoria.User = strusuario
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

#Region "SAVE OUTCOME ANNULATION"
    Public Function SaveAnullation(ByVal strUsuario As String) As Boolean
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
        AddParameter_PTX("@intDocumentNumber", System.Data.SqlDbType.VarChar, mstrDocumentnumber, ParameterDirection.Input, 50)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                objDatabase.SPName = "SP_SaveOutcomeAnullation"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                objDatabase.ExecuteSP_Tx(objParameters, False)

                objParameter = objParameters.Item(objParameters.Count)
                mstrDocumentnumber = objParameter.Value
                objParameter = Nothing

                '************Auditoria*************************
                objAuditoria = New LogAuditoria.clsLog
                objParameter = objParameters.Item(objParameters.Count)

                '131 Recibo de Caja
                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.DocumentValue = mstrDocumentnumber
                'objAuditoria.TypeCode = 131
                objAuditoria.TypeCode = 223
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

#Region "SAVE DEVOLUCION DE DEPOSITO"
    Public Function SaveDepositDevolution(ByVal strUsuario As String, ByVal intCheckOrCashID As Integer) As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter
        Dim ColParametersRegistryDetails As Collection
        Dim intDocumentNumber As Integer
        Dim intIndex As Integer
        Dim objCountableMovement As CountableMovement.clsCountableMovement
        Dim objValidateResult As CountableMovement.clsCountableMovement.enResul
        Dim intTreasuryDocumentID As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        '@intCheckOrCash int,
        AddParameter_PTX("@intCheckOrCash", System.Data.SqlDbType.Int, intCheckOrCashID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intCheckID", System.Data.SqlDbType.Int, mintCheckId, ParameterDirection.Input, 4)
        AddParameter_PTX("@intCheckNumber", System.Data.SqlDbType.Int, mintCheckNumber, ParameterDirection.Input, 4)
        AddParameter_PTX("@strAccountNumber", System.Data.SqlDbType.VarChar, mstrAccountNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strObservation", System.Data.SqlDbType.VarChar, mstrObservation, ParameterDirection.Input, 50)
        AddParameter_PTX("@decAmount", System.Data.SqlDbType.Decimal, mdecValue, ParameterDirection.Input, 8)
        AddParameter_PTX("@strBeneficiary", System.Data.SqlDbType.VarChar, mstrBeneficiary, ParameterDirection.Input, 50)
        AddParameter_PTX("@intBankID", System.Data.SqlDbType.Int, mintBankID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intAccountingDocumentID", System.Data.SqlDbType.Int, mintAccountingDocumentID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intTransactionTypeID", System.Data.SqlDbType.Int, mintTreasuryTransactionTypeID, ParameterDirection.Input, 4)

        If mintRCToAnnulate = "0" Then
            AddParameter_PTX("@intRCToAnnulate", System.Data.SqlDbType.VarChar, mintRCToAnnulates, ParameterDirection.Input, 20)
        Else
            AddParameter_PTX("@intRCToAnnulate", System.Data.SqlDbType.VarChar, mintRCToAnnulate, ParameterDirection.Input, 20)
        End If



        AddParameter_PTX("@decTRM", System.Data.SqlDbType.Decimal, mdecTRM, ParameterDirection.Input, 9)
        AddParameter_PTX("@intDocumentNumber", System.Data.SqlDbType.VarChar, Me.DocumentNumber, ParameterDirection.InputOutput, 20)
        AddParameter_PTX("@intTreasuryDocumentID", System.Data.SqlDbType.Int, intTreasuryDocumentID, ParameterDirection.InputOutput, 4)
        AddParameter_PTX("@devolutionDate", System.Data.SqlDbType.DateTime, Now, ParameterDirection.Input, 9)
        AddParameter_PTX("@decValueChechk", System.Data.SqlDbType.Decimal, mdecValueChechk, ParameterDirection.Input, 8)
        AddParameter_PTX("@IsAnulled", System.Data.SqlDbType.Int, mintISAnulled, ParameterDirection.Input, 4)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "sp_SaveTreasuryDevolution"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                If objDatabase.ExecuteSP_Tx(objParameters, False) = False Then
                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                    Return False
                End If

                objParameter = objParameters.Item(objParameters.Count - 4)
                mstrDocumentnumber = objParameter.Value
                objParameter = objParameters.Item(objParameters.Count - 3)
                intTreasuryDocumentID = objParameter.Value
                mintDocumId = objParameter.Value 'ID del documento

                objParameter = Nothing

                If mstrDocumentnumber > 0 Then
                    '******************DATASET DE DETALLES DEL DOCUMENTO****************************
                    objDatabase.InsertParameters = CreateRegistryDocumentDetail()
                    objDatabase.InsertSpName_Tx = "SP_InsertDocumentDetailOutcomes"

                    Call UpDateConceptDetails(intTreasuryDocumentID)
                    objDatabase.UpdateDs(mdsDocumentDetail.Tables(0), False)  '***DATASET 

                    '******************* Contabilizamos los detalles del documento *******************
                    objParameters = New Collection

                    AddParameter_PTX("@intDocumentNumber", System.Data.SqlDbType.VarChar, mstrDocumentnumber, ParameterDirection.Input, 50)
                    AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
                    AddParameter_PTX("@intAccountingDocumentID", System.Data.SqlDbType.Int, mintAccountingDocumentID, ParameterDirection.Input, 4)
                    AddParameter_PTX("@CCENTER", System.Data.SqlDbType.Int, 0, ParameterDirection.Input, 4)
                    AddParameter_PTX("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
                    AddParameter_PTX("@intTreasuryDocumentID", System.Data.SqlDbType.Int, intTreasuryDocumentID, ParameterDirection.Input, 4)

                    objDatabase.SPName = "SP_ContabOutcomes"
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                    If objDatabase.ExecuteSP_Tx(objParameters, False) = False Then
                        Throw New System.Exception("No se pudo realizar la transaccion satisfactoriamente, este comprobante de egreso ya existe")
                        '(REQ-31 Finance V16 gonzalezc)Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                        Return False
                    End If

                    '************Auditoria*************************
                    objAuditoria = New LogAuditoria.clsLog
                    objParameter = objParameters.Item(objParameters.Count)

                    '131 Recibo de Caja
                    objAuditoria.UdlFileName = Me.UdlFileName
                    objAuditoria.DocumentValue = mstrDocumentnumber
                    objAuditoria.TypeCode = 214
                    objAuditoria.User = strUsuario
                    objAuditoria.Save()

                    objDatabase.CommmitTrans()
                    Return True
                    objAuditoria = Nothing
                Else
                    Throw New System.Exception("No se pudo guardar el egreso numero ya en la base de datos")
                End If
            Catch ex As Exception
                objDatabase.RollBackTrans()
                Throw ex
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If

        objDatabase = Nothing
    End Function

    Public Function SaveDepositDevolution1(ByVal strUsuario As String, ByVal intCheckOrCashID As Integer) As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter
        Dim ColParametersRegistryDetails As Collection
        Dim intDocumentNumber As Integer
        Dim intIndex As Integer
        Dim objCountableMovement As CountableMovement.clsCountableMovement
        Dim objValidateResult As CountableMovement.clsCountableMovement.enResul
        Dim intTreasuryDocumentID As Integer
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        '@intCheckOrCash int,
        AddParameter_PTX("@intCheckOrCash", System.Data.SqlDbType.Int, intCheckOrCashID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intCheckID", System.Data.SqlDbType.Int, mintCheckId, ParameterDirection.Input, 4)
        AddParameter_PTX("@intCheckNumber", System.Data.SqlDbType.Int, mintCheckNumber, ParameterDirection.Input, 4)
        AddParameter_PTX("@strAccountNumber", System.Data.SqlDbType.VarChar, mstrAccountNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strObservation", System.Data.SqlDbType.VarChar, mstrObservation, ParameterDirection.Input, 50)
        AddParameter_PTX("@decAmount", System.Data.SqlDbType.Decimal, mdecValue, ParameterDirection.Input, 8)
        AddParameter_PTX("@strBeneficiary", System.Data.SqlDbType.VarChar, mstrBeneficiary, ParameterDirection.Input, 50)
        AddParameter_PTX("@intBankID", System.Data.SqlDbType.Int, mintBankID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intAccountingDocumentID", System.Data.SqlDbType.Int, mintAccountingDocumentID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intTransactionTypeID", System.Data.SqlDbType.Int, mintTreasuryTransactionTypeID, ParameterDirection.Input, 4)
        AddParameter_PTX("@decTRM", System.Data.SqlDbType.Decimal, mdecTRM, ParameterDirection.Input, 9)
        AddParameter_PTX("@intDocumentNumber", System.Data.SqlDbType.Int, CInt(Me.DocumentNumber), ParameterDirection.InputOutput, 4)
        AddParameter_PTX("@intTreasuryDocumentID", System.Data.SqlDbType.Int, intTreasuryDocumentID, ParameterDirection.InputOutput, 4)
        AddParameter_PTX("@devolutionDate", System.Data.SqlDbType.DateTime, Now, ParameterDirection.Input, 9)
        AddParameter_PTX("@decValueChechk", System.Data.SqlDbType.Decimal, mdecValueChechk, ParameterDirection.Input, 8)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName



        Dim objTreasury As New clsClosing
        objTreasury.UdlFileName = Me.UdlFileName
        Call UpDateConceptDetails(1)
        Dim intTotalConceptsFixes As Integer
        If mdsDocumentDetail.Tables(0).Rows.Count > 1 Then
            For Each drConcepts As DataRow In mdsDocumentDetail.Tables(0).Rows
                If intTotalConceptsFixes <= 1 Then
                    If drConcepts("ConceptID") <> 20 Then
                        If drConcepts("ConceptAmount") > 0 Then
                            If Not objTreasury.VerifyDiscountConceptOKForDep(CInt(drConcepts("ConceptID"))) Then
                                'MsgBox("No se puede realizar la devolución" & ". ¡Revise la configuración del concepto seleccionado en el campo Descuentos!", MsgBoxStyle.Exclamation)
                                Throw New Exception("No se puede realizar la devolución" & ". ¡Revise la configuración del concepto seleccionado en el campo Descuentos!")
                            End If
                        End If
                    Else
                        intTotalConceptsFixes += 1
                        If intTotalConceptsFixes = 2 Then
                            If drConcepts("ConceptAmount") > 0 Then
                                If Not objTreasury.VerifyDiscountConceptOKForDep(CInt(drConcepts("ConceptID"))) Then
                                    'MsgBox("No se puede realizar la devolución" & ". ¡Revise la configuración del concepto seleccionado en el campo Descuentos!", MsgBoxStyle.Exclamation)
                                    Throw New Exception("No se puede realizar la devolución" & ". ¡Revise la configuración del concepto seleccionado en el campo Descuentos!")
                                End If
                            End If
                        End If
                    End If
                Else

                End If

            Next
        End If




        If objDatabase.OpenCx_Tx() Then
            Try
                objDatabase.BeginTrans()

                objDatabase.SPName = "sp_SaveTreasuryDevolution1"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                If objDatabase.ExecuteSP(objParameters) = False Then
                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                    Return False
                End If

                objParameter = objParameters.Item(objParameters.Count - 3)
                mstrDocumentnumber = objParameter.Value
                objParameter = objParameters.Item(objParameters.Count - 2)
                intTreasuryDocumentID = objParameter.Value
                mintDocumId = intTreasuryDocumentID
                objParameter = Nothing

                If mstrDocumentnumber > 0 Then
                    '******************DATASET DE DETALLES DEL DOCUMENTO****************************
                    objDatabase.InsertParameters = CreateRegistryDocumentDetail()
                    objDatabase.InsertSpName_Tx = "SP_InsertDocumentDetailOutcomes"

                    Call UpDateConceptDetails(intTreasuryDocumentID)
                    objDatabase.UpdateDs(mdsDocumentDetail.Tables(0), False)  '***DATASET 

                    objDatabase.InsertParameters = CreateRegistryDeposit()
                    objDatabase.InsertSpName_Tx = "SP_InsertDepositDevolution"

                    Call UpDateDeposit(mstrDocumentnumber)
                    objDatabase.UpdateDs(mdsDocumentDetail.Tables(0), False)  '***DATASET 


                    '******************* Contabilizamos los detalles del documento *******************
                    objParameters = New Collection

                    AddParameter_PTX("@intDocumentNumber", System.Data.SqlDbType.VarChar, mstrDocumentnumber, ParameterDirection.Input, 50)
                    AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, mintAgencyBranchID, ParameterDirection.Input, 4)
                    AddParameter_PTX("@intAccountingDocumentID", System.Data.SqlDbType.Int, mintAccountingDocumentID, ParameterDirection.Input, 4)
                    AddParameter_PTX("@CCENTER", System.Data.SqlDbType.Int, 0, ParameterDirection.Input, 4)
                    AddParameter_PTX("@intThirdPartyID", System.Data.SqlDbType.Int, mintThirdPartyID, ParameterDirection.Input, 4)
                    AddParameter_PTX("@intTreasuryDocumentID", System.Data.SqlDbType.Int, intTreasuryDocumentID, ParameterDirection.Input, 4)




                    objDatabase.SPName = "SP_ContabOutcomes"
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                    If objDatabase.ExecuteSP_Tx(objParameters, False) = False Then
                        Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                        Return False
                    End If

                    '************Auditoria*************************
                    objAuditoria = New LogAuditoria.clsLog
                    objParameter = objParameters.Item(objParameters.Count)

                    '131 Recibo de Caja
                    objAuditoria.UdlFileName = Me.UdlFileName
                    objAuditoria.DocumentValue = mstrDocumentnumber
                    objAuditoria.TypeCode = 214
                    objAuditoria.User = strUsuario
                    objAuditoria.Save()

                    objDatabase.CommmitTrans()
                    Return True
                    objAuditoria = Nothing
                Else
                    Throw New System.Exception("No se pudo guardar el egreso numero ya en la base de datos")
                End If
            Catch ex As Exception
                objDatabase.RollBackTrans()
                Throw New System.Exception("No se pudo guardar el egreso " + ex.ToString)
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

        AddParameter("@intDocumentNumber", DbType.String, mstrDocumentnumber, ParameterDirection.Input)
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

    Public Function VerifyIfDocumentExists() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intDocumentNumber", DbType.String, mstrDocumentnumber, ParameterDirection.Input)
        AddParameter("@intAccountingDocumentID", DbType.Int32, mintAccountingDocumentID, ParameterDirection.Input)
        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intCount", DbType.Int32, mintAgencyBranchID, ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_VerifyIfDocumentExists"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            objParameter = objParameters.Item(objParameters.Count)

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If objParameter.Value = 0 Then
            Return True
        Else
            Return False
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

        AddParameter("@intDocumentNumber", DbType.String, mstrDocumentnumber, ParameterDirection.Input)
        AddParameter("@datInitialDate", DbType.DateTime, mdatInitialDate, ParameterDirection.Input)
        AddParameter("@datFinalDate", DbType.DateTime, mdatFinalDate, ParameterDirection.Input)
        AddParameter("@INTCHECKNUMBER", DbType.Int64, mintCheckNumber, ParameterDirection.Input)
        AddParameter("@strBeneficiary", DbType.String, Me.Beneficiary, ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_ListOutComeSearch"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing
    End Function

    Public Function SearchChecks() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection


        AddParameter("@intQueryType", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intAccountingDocumentID", DbType.Int32, mintAccountingDocumentID, ParameterDirection.Input)
        AddParameter("@intDocumentNumber", DbType.Int32, mintAccountingDocumentID, ParameterDirection.Input)
        AddParameter("@datInitialDate", DbType.DateTime, mdatInitialDate, ParameterDirection.Input)
        AddParameter("@datFinalDate", DbType.DateTime, mdatFinalDate, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_ListOutComeSearch"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
        objDatabase = Nothing
    End Function

    Public Function ListCostCenters() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        'AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCountableCostCenters"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    Public Function ListIssuedChecks() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation


        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListOutComes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ListNotes() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation


        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
        AddParameter("@intAccountingDocumentID", DbType.Int32, mintAccountingDocumentID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListTreasuryNotes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    Public Function ListTreasuryDocumentsNumbers() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intAccountingDocumentID", DbType.Int32, mintAccountingDocumentID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListTreasuryDocumentsNumbers"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function LoadNota() As DataSet
        Dim objDataBase As DataBaseCompV2.clsDbOperation

        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
        objDataBase.SPName = "SP_LoadNota"
        objParameters = New Collection

        AddParameter("@strDocumentNumber", DbType.String, mstrDocumentnumber, ParameterDirection.Input)
        AddParameter("@intAccountNumber", DbType.String, Me.AccountNumber, ParameterDirection.Input)
        AddParameter("@intBankID", DbType.Int32, Me.BankID, ParameterDirection.Input)
        AddParameter("@intAccountingDocumentID", DbType.Int32, Me.AccountingDocumentID, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            Return objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return Nothing
        End If

        objDataBase = Nothing
    End Function

    Public Function LoadOutCome() As Boolean
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsBasicTable As DataSet
        Dim objRow As DataRow

        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
        objDataBase.SPName = "SP_LoadOutCome"
        objParameters = New Collection

        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intDocumentNumber", DbType.String, mstrDocumentnumber, ParameterDirection.Input)

        If IsDBNull(Me.DocumId) Then
            Me.DocumId = 5
        End If

        AddParameter("@intDocId", DbType.String, Me.DocumId, ParameterDirection.Input)



        If objDataBase.ExecuteSP(objParameters) Then
            dsBasicTable = objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsBasicTable) Then
            If dsBasicTable.Tables(0).Rows.Count <> 0 Then
                objRow = dsBasicTable.Tables(0).Rows.Item(0)

                Me.DocumentNumber = objRow.Item("DocumentNumber")
                Me.IssueDate = objRow.Item("IssueDate")
                Me.Value = objRow.Item("Amount")
                Me.ConceptSign = objRow.Item("StateID")

                If IsDBNull(objRow.Item("AccountNumber")) = False Then
                    Me.AccountNumber = objRow.Item("AccountNumber")
                Else
                    Me.AccountNumber = ""
                End If

                If IsDBNull(objRow.Item("BankName")) = False Then
                    Me.BankName = objRow.Item("BankName")
                Else
                    Me.BankName = ""
                End If

                If IsDBNull(objRow.Item("CustomerName")) = False Then
                    Me.Beneficiary = objRow.Item("CustomerName")
                Else
                    Me.Beneficiary = ""
                End If
            End If

            If dsBasicTable.Tables(1).Rows.Count <> 0 Then
                objRow = dsBasicTable.Tables(1).Rows.Item(0)

                If IsDBNull(objRow.Item("CheckNumber")) = False Then
                    Me.CheckStockID = objRow.Item("CheckNumber")
                Else
                    Me.CheckStockID = 0
                End If

                If IsDBNull(objRow.Item("Beneficiary")) = False Then
                    'Me.CheckStockID = objRow.Item("Beneficiary")
                Else
                    'Me.CheckStockID = 0
                End If
            End If
        Else
            Return False
        End If

        objDataBase = Nothing
    End Function

    Public Function ListConceptsToEdit() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")

            '*************************Estaba aqui*******
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intDocumentNumber", DbType.Int32, mstrDocumentnumber, ParameterDirection.Input)
        AddParameter("@intAccountingDocumentID", DbType.Int32, mintAccountingDocumentID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_ListTreasuryDocumentsDetail"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function


    Private Sub UpDateDeposit(ByVal strDocumentNumber As String)
        Dim objDocumetsDetail As New clsCreateTreassuryDatasets
        mdsDocumentDetail = objDocumetsDetail.DepositDataset
        objDocumetsDetail = Nothing

        Dim intIndex As Integer
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn
        Dim objRow As DataRow

        For intIndex = 0 To mdsDeposit.Tables(0).Rows.Count - 1
            objRow = mdsDocumentDetail.Tables(0).NewRow

            objRow("DocumentNumber") = strDocumentNumber                'DocumentNumber
            objRow("TravelAgencyBranchID") = mdsDeposit.Tables(0).Rows(intIndex).Item("TravelAgencyBranchID")
            objRow("DepositID") = mdsDeposit.Tables(0).Rows(intIndex).Item("DepositID")  'ConceptID
            objRow("Saldo") = mdsDeposit.Tables(0).Rows(intIndex).Item("Saldo")  'ConceptAmount

            mdsDocumentDetail.Tables(0).Rows.Add(objRow)
        Next
    End Sub

    Private Sub UpDateConceptDetails(ByVal intTreasuryDocumentID As Integer)
        Dim objDocumetsDetail As New clsCreateTreassuryDatasets
        mdsDocumentDetail = objDocumetsDetail.NotesDocumentDetailsDataset
        objDocumetsDetail = Nothing

        Dim intIndex As Integer
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn
        Dim objRow As DataRow

        For intIndex = 0 To mdsConcepts.Tables(0).Rows.Count - 1
            objRow = mdsDocumentDetail.Tables(0).NewRow

            objRow("DocumentNumber") = mstrDocumentnumber                'DocumentNumber
            objRow("AccountingDocumentID") = mintAccountingDocumentID 'AccountingDocumentID
            objRow("AgencyBranchID") = Me.mintAgencyBranchID             'AgencyBranchID
            objRow("ConceptID") = ConceptDataset.Tables(0).Rows(intIndex).Item("ConceptID")  'ConceptID
            objRow("ConceptAmount") = mdsConcepts.Tables(0).Rows(intIndex).Item("Amount")  'ConceptAmount
            objRow("CostCenter") = mdsConcepts.Tables(0).Rows(intIndex).Item("CostCenter")  'CostCenter
            objRow("Base") = mdsConcepts.Tables(0).Rows(intIndex).Item("Base")  'Base
            objRow("ConceptThirdPartyID") = Me.ThirdPartyID
            objRow("TreasuryDocumentID") = intTreasuryDocumentID

            mdsDocumentDetail.Tables(0).Rows.Add(objRow)
        Next
    End Sub

    Private Function UpDatePaymentDetails()
        Dim intIndex As Integer
        For intIndex = 0 To mdsPaymentDetail.Tables(0).Rows.Count - 1
            mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Documentnumber") = mstrDocumentnumber
        Next
    End Function

    Private Function UpDatetTreasuryMovements()
        Dim objTreasuryMovement As New clsCreateTreassuryDatasets
        mdsAccountMovement = objTreasuryMovement.CreateTreasuryMovementsDataset
        Dim intIndex As Integer

        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn
        Dim objRow As DataRow

        For intIndex = 0 To mdsPaymentDetail.Tables(0).Rows.Count - 1
            objRow = mdsAccountMovement.Tables(0).NewRow

            objRow("BankID") = Me.BankID
            objRow("AccountNumber") = Me.AccountNumber
            objRow("Amount") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Amount")   'Amount
            objRow("DocumentNumber") = mstrDocumentnumber                                 'DocumentNumber 
            objRow("ThirdPartyID") = Me.ThirdPartyID                                      'ThirdPartyID 
            objRow("AgencyBranchID") = Me.mintAgencyBranchID                              'AgencyBranchID
            mdsAccountMovement.Tables(0).Rows.Add(objRow)
        Next
        objTreasuryMovement = Nothing
    End Function

    Private Function UpDatetContabilization()
        Call CreateContabilizationDS()
        Dim intIndex As Integer
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn
        Dim objRow As DataRow

        objRow = mdsCont.Tables(0).NewRow
        objRow("DocumentNumber") = mstrDocumentnumber
        objRow("AgencyBranchID") = Me.mintAgencyBranchID
        objRow("AccountingDocumentID") = Me.AccountingDocumentID
        objRow("ThirdPartyID") = Me.ThirdPartyID
        mdsCont.Tables(0).Rows.Add(objRow)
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

#Region "DATASETS"

    Private Sub UpDateCountable()
        Try
            Dim dr As DataRow
            Dim objTreasuryAccount As TreasuryAccounts.clsTreasuryAccounts
            Dim objAccounts As Accounts.clsAccounts

            objTreasuryAccount = New TreasuryAccounts.clsTreasuryAccounts

            With objTreasuryAccount
                .UdlFileName = mstrUdlFileName
                .BankID = mintBankID
                .Number = mstrAccountNumber

                .Load()
            End With

            objAccounts = New Accounts.clsAccounts

            With objAccounts
                .UdlFileName = mstrUdlFileName
                .ID = objTreasuryAccount.Account

                .Load()
            End With

            dr = mdsContabilidad.Tables(0).NewRow
            dr("CompanyID") = mdsContabilidad.Tables(0).Rows(0).Item("CompanyID")
            dr("AgencyBranchID") = mdsContabilidad.Tables(0).Rows(0).Item("AgencyBranchID")
            dr("DocumentID") = mdsContabilidad.Tables(0).Rows(0).Item("DocumentID")
            dr("DocumentNumber") = mdsContabilidad.Tables(0).Rows(0).Item("DocumentNumber")
            dr("Date") = mdsContabilidad.Tables(0).Rows(0).Item("Date")
            dr("Month") = mdsContabilidad.Tables(0).Rows(0).Item("Month")
            dr("Year") = mdsContabilidad.Tables(0).Rows(0).Item("Year")
            dr("AccountID") = objTreasuryAccount.Account
            dr("AccountClass") = objAccounts.AccountClass
            dr("AccountGroup") = objAccounts.AccountGroup
            dr("AccountGreater") = objAccounts.AccountGreater
            dr("SubAccount") = objAccounts.SubAccount
            dr("AuxiliarAccount") = objAccounts.AuxiliarAccount
            dr("ThirdPartyID") = 0
            dr("CenterCostID") = 0

            If Me.AccountingDocumentID = 14 Then
                dr("MovementType") = "D"
            Else
                dr("MovementType") = "C"
            End If

            If Me.TRM = 0 Then
                dr("Value") = mdecValue
            Else
                dr("Value") = mdecValue * Me.TRM
            End If
            dr("Base") = 0
            dr("Detail") = mstrObservation
            dr("Closed") = 0
            dr("TransactionID") = mdsContabilidad.Tables(0).Rows(0).Item("TransactionID")

            mdsContabilidad.Tables(0).Rows.Add(dr)

            objTreasuryAccount = Nothing
            objAccounts = Nothing
        Catch ex As Exception
            Throw New System.Exception("No se pudo guardar el pago " + ex.ToString)
        End Try
    End Sub

    Private Sub UpdateConta1()
        Dim intIndex As Integer
        Dim objAccountingDocuments As AccountingDocuments.AccountingDocuments
        objAccountingDocuments = New AccountingDocuments.AccountingDocuments

        With objAccountingDocuments
            .UdlFileName = mstrUdlFileName
            .ID = Me.AccountingDocumentID
            .TravelAgencyBranchID = Me.TravelAgencyBranchID

            .Load()
        End With
        For intIndex = 0 To mdsContabilidad.Tables(0).Rows.Count - 1
            mdsContabilidad.Tables(0).Rows(intIndex).Item("DocumentID") = Me.AccountingDocumentID
            mdsContabilidad.Tables(0).Rows(intIndex).Item("AgencyBranchID") = Me.TravelAgencyBranchID
            mdsContabilidad.Tables(0).Rows(intIndex).Item("DocumentNumber") = Me.DocumentNumber
            mdsContabilidad.Tables(0).Rows(intIndex).Item("Date") = Me.NoteDate
            mdsContabilidad.Tables(0).Rows(intIndex).Item("TransactionID") = objAccountingDocuments.TransactionID
        Next

        objAccountingDocuments = Nothing
    End Sub

    Private Sub UpDatePayments(ByVal intTreasuryDocumentID As Integer)
        Dim intIndex As Integer

        For intIndex = 0 To mdsFormasdePago.Tables(0).Rows.Count - 1
            mdsFormasdePago.Tables(0).Rows(intIndex).Item("TreasuryDocumentId") = intTreasuryDocumentID
        Next
    End Sub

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

    Private Function CreateRegistryPaymentsNotes() As Collection
        objParametersRegistriesDetails = New Collection
        AddParameter_TX("@intPaymentMethodID", System.Data.SqlDbType.Int, 4, "PaymentMethodID")
        AddParameter_TX("@strDocumentNumber", System.Data.SqlDbType.VarChar, 50, "DocumentNumber")
        AddParameter_TX("@intAccountingDocumentID", System.Data.SqlDbType.Int, 4, "AccountingDocumentID")
        AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
        AddParameter_TX("@strDetail", System.Data.SqlDbType.VarChar, 50, "Detail")
        AddParameter_TX("@decAmount", System.Data.SqlDbType.Decimal, 9, "Amount")
        AddParameter_TX("@strAuthorizationCode", System.Data.SqlDbType.VarChar, 50, "AuthorizationCode")
        AddParameter_TX("@strNumber", System.Data.SqlDbType.VarChar, 50, "Number")
        AddParameter_TX("@dtFecha", System.Data.SqlDbType.DateTime, 8, "Fecha")
        AddParameter_TX("@intTreasuryDocumentId", System.Data.SqlDbType.Int, 4, "TreasuryDocumentId")
        Return objParametersRegistriesDetails
    End Function

    Private Function CreateRegistryDetailsParams() As Collection
        objParametersRegistriesDetails = New Collection
        AddParameter_TX("@intCompanyID", System.Data.SqlDbType.Int, 4, "CompanyID")
        AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
        AddParameter_TX("@intDocumentID", System.Data.SqlDbType.Int, 4, "DocumentID")
        AddParameter_TX("@strDocumentNumber", System.Data.SqlDbType.VarChar, 10, "DocumentNumber")
        AddParameter_TX("@datDate", System.Data.SqlDbType.DateTime, 9, "Date")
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

    Private Function CreateRegistryAccountMovement() As Collection
        objParametersRegistriesDetails = New Collection
        AddParameter_TX("@intBankID", System.Data.SqlDbType.Int, 4, "BankID")
        AddParameter_TX("@strAccountNumber", System.Data.SqlDbType.VarChar, 50, "AccountNumber")
        AddParameter_TX("@decAmount", System.Data.SqlDbType.Decimal, 9, "Amount")
        AddParameter_TX("@intDocumentNumber", System.Data.SqlDbType.Int, 4, "DocumentNumber")
        AddParameter_TX("@intThirdPartyID", System.Data.SqlDbType.Int, 4, "ThirdPartyID")
        AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
        Return objParametersRegistriesDetails
    End Function

    Private Function CreateRegistryPaymentDetail() As Collection
        objParametersRegistriesDetails = New Collection
        AddParameter_TX("@intDocumentNumber", System.Data.SqlDbType.Int, 4, "DocumentNumber")
        AddParameter_TX("@intAccountingDocumentID", System.Data.SqlDbType.Int, 4, "AccountingDocumentID")
        AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
        AddParameter_TX("@strDetail", System.Data.SqlDbType.VarChar, 50, "Detail")
        AddParameter_TX("@decAmount", System.Data.SqlDbType.Decimal, 9, "Amount")
        AddParameter_TX("@intCustomerCardsID", System.Data.SqlDbType.Int, 4, "CustomerCardsID")
        AddParameter_TX("@intPaymentMethodID", System.Data.SqlDbType.Int, 4, "PaymentMethodID")
        AddParameter_TX("@strAuthorizationCode", System.Data.SqlDbType.VarChar, 50, "AuthorizationCode")
        Return objParametersRegistriesDetails
    End Function

    Private Function CreateRegistryDocumentDetail() As Collection
        objParametersRegistriesDetails = New Collection
        AddParameter_TX("@intDocumentNumber", System.Data.SqlDbType.Int, 4, "DocumentNumber")
        AddParameter_TX("@intAccountingDocumentID", System.Data.SqlDbType.Int, 4, "AccountingDocumentID")
        AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
        AddParameter_TX("@intConceptID", System.Data.SqlDbType.Int, 4, "ConceptID")
        AddParameter_TX("@decConceptAmount", System.Data.SqlDbType.Decimal, 9, "ConceptAmount")
        AddParameter_TX("@intCostCenter", System.Data.SqlDbType.Int, 4, "CostCenter")
        AddParameter_TX("@intTreasuryDocumentID", System.Data.SqlDbType.Int, 4, "TreasuryDocumentID")
        Return objParametersRegistriesDetails
    End Function

    Private Function CreateRegistryDeposit() As Collection
        objParametersRegistriesDetails = New Collection
        AddParameter_TX("@intDepositID", System.Data.SqlDbType.Int, 4, "DepositID")
        AddParameter_TX("@strDocumentNumber ", System.Data.SqlDbType.VarChar, 50, "DocumentNumber")
        AddParameter_TX("@decAmount", System.Data.SqlDbType.Decimal, 9, "Saldo")

        Return objParametersRegistriesDetails
    End Function

    Private Function CreateRegistryDocumentDetailNotes() As Collection
        objParametersRegistriesDetails = New Collection
        AddParameter_TX("@intDocumentNumber", System.Data.SqlDbType.Int, 4, "DocumentNumber")
        AddParameter_TX("@intAccountingDocumentID", System.Data.SqlDbType.Int, 4, "AccountingDocumentID")
        AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
        AddParameter_TX("@intConceptID", System.Data.SqlDbType.Int, 4, "ConceptID")
        AddParameter_TX("@decConceptAmount", System.Data.SqlDbType.Decimal, 9, "ConceptAmount")
        AddParameter_TX("@intCostCenter", System.Data.SqlDbType.Int, 4, "CostCenter")
        AddParameter_TX("@decBase", System.Data.SqlDbType.Decimal, 9, "Base")
        AddParameter_TX("@intConceptThirdpartyID", System.Data.SqlDbType.Int, 4, "ConceptThirdPartyID")
        AddParameter_TX("@intTreasuryDocumentID", System.Data.SqlDbType.Int, 4, "TreasuryDocumentID")

        Return objParametersRegistriesDetails
    End Function

    Private Function CreateRegistryCont() As Collection
        objParametersRegistriesDetails = New Collection
        AddParameter_TX("@intDocumentNumber", System.Data.SqlDbType.Int, 4, "DocumentNumber")
        AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
        AddParameter_TX("@intAccountingDocumentID", System.Data.SqlDbType.Int, 4, "AccountingDocumentID")
        AddParameter_TX("@intThirdPartyID", System.Data.SqlDbType.Int, 4, "ThirdPartyID")
        Return objParametersRegistriesDetails
    End Function
#End Region

End Class

