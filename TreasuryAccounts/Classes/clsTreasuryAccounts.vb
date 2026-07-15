'Author:             ELKIN RODRIGUEZ M
'Creation Date:    11/02/2004
'Purpose:        Travel Agencies table
'Modified By:    
'Update Date:  

Imports LogAuditoria
Imports DB_Component_V2

Public Class clsTreasuryAccounts

#Region "Variables"
    Private mintID As Integer
    Private mstrNumber As String
    Private mstrBank As String
    Private mstrOpeningDate As String
    Private mintAccountID As Integer
    Private mstrAddress As String
    Private mstrDescription As String
    Private mstrPhoneNumber As String
    Private mblnClearingFile As Boolean
    Private mdecInitialAmount As Decimal
    Private mintBankID As Integer
    Private mintAccountTypeID As Integer
    Private mstrCoinIATACode As String
    Private mstrCityIATACode As String
    Private mintAgencyBranchID As Integer
    Private mintAgencyID As Integer
    Private mdecBalance As Decimal
    Private mintObservationID As Integer
    Private mintDefaultAccount As Integer
    Private mblnVisibleInTransfer As Boolean
    Private mstrUdlFileName As String
    Private objParameters As Collection
    Private bitConsecutivo As Boolean
    Private mblnInactive As Boolean

    Public mintExistDefault As Integer = 0
    Public mintCount As Integer = 0

    '*******TRM************
    Private mdecTRM As Decimal
#End Region

#Region "Properties"

    Public Property Consecutivo() As Boolean
        Get
            Return bitConsecutivo
        End Get
        Set(ByVal Value As Boolean)
            bitConsecutivo = Value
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

    Public Property Bank() As String
        Get
            Return mstrBank
        End Get
        Set(ByVal Value As String)
            mstrBank = Value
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

    Public Property DefaultAccount() As Integer
        Get
            Return mintDefaultAccount
        End Get
        Set(ByVal Value As Integer)
            mintDefaultAccount = Value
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

    Public Property OpeningDate() As String
        Get
            Return mstrOpeningDate
        End Get
        Set(ByVal Value As String)
            mstrOpeningDate = Value
        End Set
    End Property

    Public Property Account() As Integer
        Get
            Return mintAccountID
        End Get
        Set(ByVal Value As Integer)
            mintAccountID = Value
        End Set
    End Property

    Public Property Address() As String
        Get
            Return mstrAddress
        End Get
        Set(ByVal Value As String)
            mstrAddress = Value
        End Set
    End Property

    Public Property Description() As String
        Get
            Return mstrDescription
        End Get
        Set(ByVal Value As String)
            mstrDescription = Value
        End Set
    End Property

    Public Property PhoneNumber() As String
        Get
            Return mstrPhoneNumber
        End Get
        Set(ByVal Value As String)
            mstrPhoneNumber = Value
        End Set
    End Property

    Public Property ClearingFile() As Boolean
        Get
            Return mblnClearingFile
        End Get
        Set(ByVal Value As Boolean)
            mblnClearingFile = Value
        End Set
    End Property

    Public Property InitialAmount() As Decimal
        Get
            Return mdecInitialAmount
        End Get
        Set(ByVal Value As Decimal)
            mdecInitialAmount = Value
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

    Public Property BankAccountTypeID() As Integer
        Get
            Return mintAccountTypeID
        End Get
        Set(ByVal Value As Integer)
            mintAccountTypeID = Value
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

    Public Property CityIATACode() As String
        Get
            Return mstrCityIATACode
        End Get
        Set(ByVal Value As String)
            mstrCityIATACode = Value
        End Set
    End Property

    Public Property AgencyBranchID() As Integer
        Get
            Return mintAgencyBranchID
        End Get
        Set(ByVal Value As Integer)
            mintAgencyBranchID = Value
        End Set
    End Property

    Public Property AgencyID() As Integer
        Get
            Return mintAgencyID
        End Get
        Set(ByVal Value As Integer)
            mintAgencyID = Value
        End Set
    End Property

    Public Property Balance() As Decimal
        Get
            Return mdecBalance
        End Get
        Set(ByVal Value As Decimal)
            mdecBalance = Value
        End Set
    End Property

    Public Property ObservationID() As Integer
        Get
            Return mintObservationID
        End Get
        Set(ByVal Value As Integer)
            mintObservationID = Value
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

    Public Property VisibleInTransfer() As Boolean
        Get
            Return mblnVisibleInTransfer
        End Get
        Set(ByVal Value As Boolean)
            mblnVisibleInTransfer = Value
        End Set
    End Property

    Public Property Inactive() As Boolean
        Get
            Return mblnInactive
        End Get
        Set(ByVal value As Boolean)
            mblnInactive = value
        End Set
    End Property

#End Region

#Region "Methods"

    Public Function LoadTRM() As Boolean
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsBasicTable As DataSet
        Dim objRow As DataRow

        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

        objDataBase.SPName = "SP_LoadTRMforRC"

        objParameters = New Collection

        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@strCoinIATACode", DbType.String, mstrCoinIATACode, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            dsBasicTable = objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsBasicTable) Then
            If dsBasicTable.Tables(0).Rows.Count <> 0 Then
                objRow = dsBasicTable.Tables(0).Rows.Item(0)
                Me.TRM = CType(objRow.Item("TRMValue"), Decimal)
            Else
                Me.TRM = 0
            End If
        Else
            Return False
        End If
        objDataBase = Nothing
    End Function

    Public Function LoadLocalCoin() As Boolean
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsBasicTable As DataSet
        Dim objRow As DataRow

        objDataBase = New DataBaseCompV2.clsDbOperation

        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

        objDataBase.SPName = "SP_LoadLocalCoin"

        objParameters = New Collection

        If objDataBase.ExecuteSP(objParameters) Then
            dsBasicTable = objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsBasicTable) Then
            If dsBasicTable.Tables(0).Rows.Count <> 0 Then
                objRow = dsBasicTable.Tables(0).Rows.Item(0)
                Me.CoinIATACode = CType(objRow.Item("CoinIATACode"), String)
            Else
                Me.CoinIATACode = ""
            End If
        Else
            Return False
        End If

        objDataBase = Nothing
    End Function

    Public Function LoadAccountCoin() As Boolean
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsBasicTable As DataSet
        Dim objRow As DataRow

        objDataBase = New DataBaseCompV2.clsDbOperation

        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

        objDataBase.SPName = "SP_LoadAccountCoin"

        objParameters = New Collection

        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@strAccountNumber", DbType.String, mstrNumber, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            dsBasicTable = objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsBasicTable) Then
            If dsBasicTable.Tables(0).Rows.Count <> 0 Then
                objRow = dsBasicTable.Tables(0).Rows.Item(0)
                Me.CoinIATACode = CType(objRow.Item("CoinIATACode"), String)
            Else
                Me.CoinIATACode = ""
            End If
        Else
            Return False
        End If

        objDataBase = Nothing
    End Function

    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strTreasuryAccountsNumber", DbType.String, mstrNumber, ParameterDirection.Input)
        AddParameter("@intAccountTypeID", DbType.Int32, mintAccountTypeID, ParameterDirection.Input)
        AddParameter("@intBanksID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@intBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListTreasuryAccounts"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function ListADMIN() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListTreasuryAccountsADMIN"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function ListCashBox(ByVal onlyActive As Boolean) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@strCoinIATACode", DbType.String, mstrCoinIATACode, ParameterDirection.Input)
        AddParameter("@onlyActive", DbType.Boolean, onlyActive, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListTreasuryCashBox"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function GetCuentaXt(ByVal intTipo As Integer, ByVal onlyActive As Boolean) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intTravelagencyID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intTipo", DbType.Int32, intTipo, ParameterDirection.Input)
        AddParameter("@onlyActive", DbType.Boolean, onlyActive, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_GetCuentaXt"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function
    Public Function ObtenerCajas() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intTravelagencyID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_GetCuentaXtNew"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function getCuentaEg(ByVal onlyActive As Boolean) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intTravelagencyID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@onlyActive", DbType.Boolean, onlyActive, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_GetCuentaEg"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ListCashGeneralBox(ByVal strCoinIATACode As String) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@strCoinIATACode", DbType.String, strCoinIATACode, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListTreasuryGeneralBox"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function ListCreditCards() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@intBranchID", DbType.Int64, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@strCoinIATACode", DbType.String, mstrCoinIATACode, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListTreasuryTCBoxes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function ListNumberAndBank(ByVal onlyActive As Boolean) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@intBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@strCoinIATACode", DbType.String, mstrCoinIATACode, ParameterDirection.Input)
        AddParameter("@onlyActive", DbType.Boolean, onlyActive, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListTreasuryAccountsAndBanks"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function ListNumberAndBankTransfer(ByVal onlyActive As Boolean) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@intBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@strCoinIATACode", DbType.String, mstrCoinIATACode, ParameterDirection.Input)
        AddParameter("@onlyActive", DbType.Boolean, onlyActive, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListTreasuryAccountsAndBanksTransferIATA"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function ListNumberAndBankPerType(ByVal onlyActive As Boolean) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intAccountTypeID", DbType.Int32, mintAccountTypeID, ParameterDirection.Input)
        AddParameter("@onlyActive", DbType.Boolean, onlyActive, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListNumberAndBankPerType"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function ListAgencyBranches() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        'sp_ListAgencyBranches(@intAgencyID Int, @intCountableCompanyID int, @strName Varchar(50)) As
        AddParameter("@intAgencyID", DbType.Int32, mintAgencyID, ParameterDirection.Input)
        AddParameter("@intCountableCompanyID", DbType.Int32, 0, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, "", ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListAgencyBranches"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function ListBankAccountWithCheckStock() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strTreasuryAccountsNumber", DbType.String, mstrNumber, ParameterDirection.Input)
        AddParameter("@intAccountTypeID", DbType.Int32, mintAccountTypeID, ParameterDirection.Input)
        AddParameter("@intBanksID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@intBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListAccountsAndBanksWithCheckStock"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function ListAccountsBalance() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intAgencyID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_ListTreasuryAccountsBalance"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsAgencies As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@strTreasuryAccount", DbType.String, mstrNumber, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadTreasuryAccounts"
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

                Me.Number = objRow.Item("Number")
                Me.OpeningDate = objRow.Item("OpeningDate")
                Me.Account = objRow.Item("AccountID")
                Me.Address = objRow.Item("Address")
                Me.Description = objRow.Item("Description")
                Me.PhoneNumber = objRow.Item("PhoneNumber")
                Me.ClearingFile = objRow.Item("ClearingFile")
                Me.InitialAmount = objRow.Item("InitialAmount")
                Me.BankID = objRow.Item("BankID")
                Me.BankAccountTypeID = objRow.Item("BankAccountTypeID")
                Me.CoinIATACode = objRow.Item("CoinIATACode")
                Me.CityIATACode = objRow.Item("CityIATACode")
                Me.AgencyBranchID = objRow.Item("AgencyBranchID")
                Me.Balance = objRow.Item("Balance")
                Me.ObservationID = objRow.Item("ObservationID")
                Me.DefaultAccount = objRow.Item("DefaultAccount")
                Me.VisibleInTransfer = objRow.Item("VisibleInTransfer")
                Me.Inactive = objRow.Item("Inactive")
                If IsDBNull(objRow.Item("bitConseCheque")) Then
                    Me.Consecutivo = False
                Else
                    Me.Consecutivo = objRow.Item("bitConseCheque")
                End If

                Return True
            Else
                Throw New System.Exception("No Existe esa Cuenta")
                Return False
            End If
        Else
            Return False
        End If

        objDatabase = Nothing
    End Function

    Public Function LoadDefault() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsAgencies As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadDefaultAccount"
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

                Me.Number = objRow.Item("Number")
                Me.Bank = objRow.Item("Bank")
                Me.OpeningDate = objRow.Item("OpeningDate")
                Me.Account = objRow.Item("AccountID")
                Me.Address = objRow.Item("Address")
                Me.Description = objRow.Item("Description")
                Me.PhoneNumber = objRow.Item("PhoneNumber")
                Me.ClearingFile = objRow.Item("ClearingFile")
                Me.InitialAmount = objRow.Item("InitialAmount")
                Me.BankID = objRow.Item("BankID")
                Me.BankAccountTypeID = objRow.Item("BankAccountTypeID")
                Me.CoinIATACode = objRow.Item("CoinIATACode")
                Me.CityIATACode = objRow.Item("CityIATACode")
                Me.AgencyBranchID = objRow.Item("AgencyBranchID")
                Me.Balance = objRow.Item("Balance")
                Me.ObservationID = objRow.Item("ObservationID")
                Me.DefaultAccount = objRow.Item("DefaultAccount")

                Return True
            Else
                Me.Number = ""
                Me.Bank = ""
                Me.OpeningDate = "01/01/1900"
                Me.Account = 0
                Me.Address = ""
                Me.Description = ""
                Me.PhoneNumber = ""
                Me.ClearingFile = False
                Me.InitialAmount = 0
                Me.BankID = 0
                Me.BankAccountTypeID = 0
                Me.CoinIATACode = ""
                Me.CityIATACode = ""
                Me.AgencyBranchID = 0
                Me.Balance = 0
                Me.ObservationID = 0
                Me.DefaultAccount = False
                Return False
            End If
        Else
            Return False
        End If

        objDatabase = Nothing
    End Function

    Public Function VerifyBankAccountType() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsAgencies As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@strAccountNumber", DbType.String, mstrNumber, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_VerifyBankAccountType"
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

                Me.ID = objRow.Item("BankAccountTypeID")

                Return True
            Else
                Throw New System.Exception("No Existe esa Cuenta")
                Return False
            End If
        Else
            Return False
        End If

        objDatabase = Nothing
    End Function

    Public Function Delete(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        Try
            AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
            AddParameter("@strAccountNumber", DbType.String, mstrNumber, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "Sp_DeleteTreasuryAccounts"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            If objDatabase.ExecuteSP(objParameters) = False Then
                Throw New System.Exception("probablemente porque existen movimientos")
                Return False
            Else
                objAuditoria = New LogAuditoria.clsLog
                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.DocumentValue = Me.Number
                objAuditoria.TypeCode = 14
                objAuditoria.User = strUsuario

                objAuditoria.Save()
                Return True
            End If
        Catch ex As Exception
            Throw New System.Exception("No se puede eliminar la cuenta," + ex.Message)
        End Try

        objDatabase = Nothing
    End Function

    Public Function Save(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If IsDBNull(Me.Consecutivo) Then
            Me.Consecutivo = False
        End If

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@blnInactive", DbType.Boolean, Me.Inactive, ParameterDirection.Input)
        AddParameter("@strNumber", DbType.String, mstrNumber, ParameterDirection.Input)
        AddParameter("@strOpeningDate", DbType.String, mstrOpeningDate, ParameterDirection.Input)
        AddParameter("@intAccountID", DbType.Int32, mintAccountID, ParameterDirection.Input)
        AddParameter("@strAddress", DbType.String, mstrAddress, ParameterDirection.Input)
        AddParameter("@strDescription", DbType.String, mstrDescription, ParameterDirection.Input)
        AddParameter("@strPhoneNumber", DbType.String, mstrPhoneNumber, ParameterDirection.Input)
        AddParameter("@blnClearingFile", DbType.Boolean, mblnClearingFile, ParameterDirection.Input)
        AddParameter("@decInitialAmount", DbType.Decimal, mdecInitialAmount, ParameterDirection.Input)
        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@intBankAccountTypeID", DbType.Int32, mintAccountTypeID, ParameterDirection.Input)
        AddParameter("@strCoinIATACode", DbType.String, mstrCoinIATACode, ParameterDirection.Input)
        AddParameter("@strCityIATACode", DbType.String, mstrCityIATACode, ParameterDirection.Input)
        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intAgencyID", DbType.Int32, mintAgencyID, ParameterDirection.Input)
        AddParameter("@decBalance", DbType.Decimal, mdecBalance, ParameterDirection.Input)
        AddParameter("@intObservationID", DbType.Int32, mintObservationID, ParameterDirection.Input)
        AddParameter("@intDefaultAccount", DbType.Int32, mintDefaultAccount, ParameterDirection.Input)
        AddParameter("@blnVisibleInTransfer", DbType.Boolean, mblnVisibleInTransfer, ParameterDirection.Input)
        AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.Output)
        AddParameter("@bitConseCheque", DbType.Boolean, Me.Consecutivo, ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveTreasuryAccounts"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        Else
            objAuditoria = New LogAuditoria.clsLog
            objParameter = objParameters.Item(objParameters.Count - 1)

            If objParameter.Value = 1 Then
                objAuditoria.TypeCode = 13
                objAuditoria.User = strUsuario
            Else
                objAuditoria.DocumentValue = Me.Number
                objAuditoria.TypeCode = 12
                objAuditoria.User = strUsuario
            End If
            If mblnInactive Then
                objAuditoria.DocumentValue = Me.Number + " - Estado: Inactivado"
            Else
                objAuditoria.DocumentValue = Me.Number + " - Estado: Activado"
            End If
            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()
            Return True
        End If

        objDatabase = Nothing
    End Function

    Public Function ListBanks() As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intAgencyID", DbType.Int32, mintAgencyID, ParameterDirection.Input)

        AddParameter("@strCoinIATACode", DbType.String, mstrCoinIATACode, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        objDatabase.SPName = "sp_ListTreasuryBanks"

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function


    Private Function VerifyDefaultAccount() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsAgencies As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_VerifyDefaultAccount"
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
                Select Case CInt(objRow.Item("CountDA"))
                    Case Is = 1
                        Throw New System.Exception("¡Ya existe una cuenta de caja por defecto para la sucursal!")
                    Case Is > 1
                        Throw New System.Exception("¡Existe más de una cuenta de caja por defecto para la sucursal!")
                End Select
            End If
        End If
        objDatabase = Nothing
    End Function

    Private Sub AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam As New SqlClient.SqlParameter

        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
    End Sub

    Public Function HasMovements() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strNumber", DbType.String, mstrNumber, ParameterDirection.Input)
        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@blnHasMovements", DbType.Boolean, 1, ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "BankAccountHasMovements"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        Else
            objParameter = objParameters.Item(objParameters.Count)
            Return objParameter.Value
        End If
        objDatabase = Nothing
    End Function

    Public Function ExistDefaultBankAccountType() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intAccountTypeID", DbType.Int32, mintAccountTypeID, ParameterDirection.Input)
        AddParameter("@strCoinIATACode", DbType.String, mstrCoinIATACode, ParameterDirection.Input)
        AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
        AddParameter("@blnExists", DbType.Boolean, 1, ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "ExistDefaultBoxBankAccount"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        Else
            objParameter = objParameters.Item(objParameters.Count)
            Return objParameter.Value
        End If
        objDatabase = Nothing
    End Function

#End Region
End Class

