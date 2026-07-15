'Autor:             Ing. Sandra Rincón
'Fecha Creacion:    01/03/2004
'Proposito:         Objeto de manejo de la tabla de Compañías contables
'Modificado por:    
'Fecha Modificado:

Public Class clsCountableCompanies

#Region "Variables"
    Private mintID As Integer 'Identificación de la compañía

    Private mintTravelAgencyID As Integer 'Identificación de la Agencia
    Private mintTravelAgencyBranchID As Integer ' Identificación de la Sucursal

    Private mstrName As String 'Nombre de la compañía
    Private mstrNIT As String ' Nit de la compañía
    Private intDocumentIDCancel As Integer
    Private intTransactionIDNIIF As Integer
    Private strSuperIntendencia As String
    Private strPlanCuentas As String
    'Campos FE Company
    Private mthirdpartyid As Integer
    Private mtaxpayertypr As String = "0"
    Private mdocumentTypeid As Integer
    Private midentNumber As Integer
    Private mnameCom As String
    Private mbusinessName As String
    Private mcityiatacode As String = "-1"
    Private maddress As String
    Private mregFE As String = "0"
    Private mverificationDigit As Integer = "-1"
    Private mstablishmentid As Integer = 0
    Private mcameraid As Integer = 0
    Private mtributaryid As Integer = 0
    Private mupdInsertFE As Integer
    Private mConsolidada_ As Boolean
    Private mManejaEB_ As Boolean
    Private mstrUdlFileName As String
    Private mContingencia_ As Boolean
    Private objParameters As Collection
#End Region

#Region "Properties"

    Public Property SuperIntendencia() As String
        Get
            Return strSuperIntendencia
        End Get
        Set(ByVal Value As String)
            strSuperIntendencia = Value
        End Set
    End Property

    Public Property PlanCuentas() As String
        Get
            Return strPlanCuentas
        End Get
        Set(ByVal Value As String)
            strPlanCuentas = Value
        End Set
    End Property
    Public Property TransactionIDNIIF() As Integer
        Get
            Return intTransactionIDNIIF
        End Get
        Set(ByVal Value As Integer)
            intTransactionIDNIIF = Value
        End Set
    End Property

    Public Property DocumentIDCancel() As Integer
        Get
            Return intDocumentIDCancel
        End Get
        Set(ByVal Value As Integer)
            intDocumentIDCancel = Value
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

    Public Property TravelAgencyID() As Integer
        Get
            Return mintTravelAgencyID
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyID = Value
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

    Public Property Name() As String
        Get
            Return mstrName
        End Get
        Set(ByVal Value As String)
            mstrName = Value
        End Set
    End Property

    Public Property NIT() As String
        Get
            Return mstrNIT
        End Get
        Set(ByVal Value As String)
            mstrNIT = Value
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

    Public Property Thirdpartyid As Integer
        Get
            Return mthirdpartyid
        End Get
        Set(value As Integer)
            mthirdpartyid = value
        End Set
    End Property

    Public Property Taxpayertypr As String
        Get
            Return mtaxpayertypr
        End Get
        Set(value As String)
            mtaxpayertypr = value
        End Set
    End Property

    Public Property DocumentTypeid As Integer
        Get
            Return mdocumentTypeid
        End Get
        Set(value As Integer)
            mdocumentTypeid = value
        End Set
    End Property

    Public Property IdentNumber As Integer
        Get
            Return midentNumber
        End Get
        Set(value As Integer)
            midentNumber = value
        End Set
    End Property

    Public Property NameCom As String
        Get
            Return mnameCom
        End Get
        Set(value As String)
            mnameCom = value
        End Set
    End Property

    Public Property BusinessName As String
        Get
            Return mbusinessName
        End Get
        Set(value As String)
            mbusinessName = value
        End Set
    End Property

    Public Property Cityiatacode As String
        Get
            Return mcityiatacode
        End Get
        Set(value As String)
            mcityiatacode = value
        End Set
    End Property

    Public Property Address As String
        Get
            Return maddress
        End Get
        Set(value As String)
            maddress = value
        End Set
    End Property

    Public Property RegFE As String
        Get
            Return mregFE
        End Get
        Set(value As String)
            mregFE = value
        End Set
    End Property

    Public Property VerificationDigit As Integer
        Get
            Return mverificationDigit
        End Get
        Set(value As Integer)
            mverificationDigit = value
        End Set
    End Property

    Public Property Stablishmentid As Integer
        Get
            Return mstablishmentid
        End Get
        Set(value As Integer)
            mstablishmentid = value
        End Set
    End Property

    Public Property Cameraid As Integer
        Get
            Return mcameraid
        End Get
        Set(value As Integer)
            mcameraid = value
        End Set
    End Property

    Public Property Tributaryid As Integer
        Get
            Return mtributaryid
        End Get
        Set(value As Integer)
            mtributaryid = value
        End Set
    End Property

    Public Property UpdInsertFE As Integer
        Get
            Return mupdInsertFE
        End Get
        Set(value As Integer)
            mupdInsertFE = value
        End Set
    End Property

    Public Property MConsolidada As Boolean
        Get
            Return mConsolidada_
        End Get
        Set(value As Boolean)
            mConsolidada_ = value
        End Set
    End Property
    Public Property MManejaEB As Boolean
        Get
            Return mManejaEB_
        End Get
        Set(value As Boolean)
            mManejaEB_ = value
        End Set
    End Property

    Public Property MContingencia() As Boolean
        Get
            Return mContingencia_
        End Get
        Set(ByVal value As Boolean)
            mContingencia_ = value
        End Set
    End Property

    Private intConcepcContingency As Integer
    Public Property ConceptContingency() As Integer
        Get
            Return intConcepcContingency
        End Get
        Set(ByVal value As Integer)
            intConcepcContingency = value
        End Set
    End Property

#End Region

#Region "Methods"

    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@intAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
        AddParameter("@strNit", DbType.String, mstrNIT, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCompanies"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsCompany As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadCompany"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsCompany = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsCompany) Then
            If dsCompany.Tables(0).Rows.Count <> 0 Then
                objRow = dsCompany.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.Name = objRow.Item("Name")
                Me.NIT = objRow.Item("NIT")
                Me.intDocumentIDCancel = objRow.Item("DocumentIDCancel")
                Me.intTransactionIDNIIF = objRow.Item("TransactionIDNIIF")
                Me.strSuperIntendencia = objRow.Item("SuperIntendencia")
                Me.strPlanCuentas = objRow.Item("PlanCuentas")
                Me.mConsolidada_ = IIf(String.IsNullOrEmpty(objRow.Item("AgenConsolidada").ToString()), False, objRow.Item("AgenConsolidada"))
                Me.mManejaEB_ = IIf(String.IsNullOrEmpty(objRow.Item("HandleEB").ToString()), False, objRow.Item("HandleEB"))
                Me.mContingencia_ = IIf(String.IsNullOrEmpty(objRow.Item("Contingencia").ToString()), False, objRow.Item("Contingencia"))
                Return True
            Else
                Throw New System.Exception("No existe ese código alterno en el sistema")
                Return False

            End If
        Else
            Return False
        End If
    End Function

    Public Function Save(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        ' Dim objAuditoria As LogAuditoria.clsLog
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
        AddParameter("@strNIT", DbType.String, mstrNIT, ParameterDirection.Input)
        AddParameter("@intDocumentIDCancel", DbType.Int32, intDocumentIDCancel, ParameterDirection.Input)
        AddParameter("@intTransactionIDNIIF", DbType.Int32, intTransactionIDNIIF, ParameterDirection.Input)
        AddParameter("@strSuper", DbType.String, strSuperIntendencia, ParameterDirection.Input)
        AddParameter("@strPlan", DbType.String, strPlanCuentas, ParameterDirection.Input)
        AddParameter("@strUsuario", DbType.String, strUsuario, ParameterDirection.Input)
        AddParameter("@consolidada", DbType.Boolean, mConsolidada_.ToString(), ParameterDirection.Input)
        AddParameter("@manejaEB", DbType.Boolean, mManejaEB_.ToString(), ParameterDirection.Input)
        AddParameter("@btContingencia", DbType.Boolean, MContingencia, ParameterDirection.Input)
        AddParameter("@intConceptId", DbType.Int32, ConceptContingency, ParameterDirection.Input)
        AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveCompany"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

            'Else
            '    objAuditoria = New LogAuditoria.clsLog

            '    objParameter = objParameters.Item(objParameters.Count)

            '    If objParameter.Value = 1 Then
            '        objAuditoria.DocumentValue = Me.ID.ToString
            '        objAuditoria.TypeCode = 30
            '        objAuditoria.User = strUsuario

            '    Else
            '        objAuditoria.DocumentValue = Me.ID.ToString
            '        objAuditoria.TypeCode = 31
            '        objAuditoria.User = strUsuario

            '    End If

            '    objAuditoria.Save()
            '    Return True
        End If

        objDatabase = Nothing
        'objAuditoria = Nothing
    End Function

    Public Function Delete(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        'Dim objAuditoria As LogAuditoria.clsLog
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@intExistCompany", DbType.Int32, "0", ParameterDirection.Output)
        AddParameter("@strUsuario", DbType.String, strUsuario, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_DeleteCompany"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

            'Else
            '    objAuditoria = New LogAuditoria.clsLog

            '    objParameter = objParameters.Item(objParameters.Count)


            '    objAuditoria.DocumentValue = Me.ID.ToString
            '    objAuditoria.TypeCode = 32
            '    objAuditoria.User = strUsuario

            '    objAuditoria.Save()
            '    Return True
        End If

        objDatabase = Nothing
        'objAuditoria = Nothing
    End Function

    Public Function ExistCompany() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsCompany As DataSet

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strNit", DbType.String, mstrNIT, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ExistCompany"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsCompany = objDatabase.Dataset

        Else
            Return False
        End If

        If Not IsNothing(dsCompany) Then
            If dsCompany.Tables(0).Rows.Count <> 0 Then
                Return True

            Else
                Return False
            End If
        Else
            Return False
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

    Public Function LoadInfoFE() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsCompany As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_loadCompany"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsCompany = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsCompany) Then

            If dsCompany.Tables(1).Rows.Count <> 0 Then
                objRow = dsCompany.Tables(1).Rows.Item(0)

                Me.Taxpayertypr = IIf(String.IsNullOrEmpty(objRow.Item("Taxpayertype").ToString()), "", objRow.Item("Taxpayertype"))
                Me.DocumentTypeid = IIf(String.IsNullOrEmpty(objRow.Item("DocumentTypeid").ToString()), 0, objRow.Item("DocumentTypeid"))
                Me.IdentNumber = IIf(String.IsNullOrEmpty(objRow.Item("IdentificationNumber").ToString()), 0, objRow.Item("IdentificationNumber"))
                Me.NameCom = IIf(String.IsNullOrEmpty(objRow.Item("NameCom").ToString()), "", objRow.Item("NameCom"))
                Me.BusinessName = IIf(String.IsNullOrEmpty(objRow.Item("BusinessName").ToString()), "", objRow.Item("BusinessName"))
                Me.Cityiatacode = IIf(String.IsNullOrEmpty(objRow.Item("Cityiatacode").ToString()), "", objRow.Item("Cityiatacode"))
                Me.Address = IIf(String.IsNullOrEmpty(objRow.Item("Address").ToString()), "", objRow.Item("Address"))
                Me.RegFE = IIf(String.IsNullOrEmpty(objRow.Item("RegFE").ToString()), "", objRow.Item("RegFE"))

                Me.VerificationDigit = IIf(String.IsNullOrEmpty(objRow.Item("VerificationDigit").ToString()), -1, objRow.Item("VerificationDigit"))
                Me.Stablishmentid = IIf(String.IsNullOrEmpty(objRow.Item("Stablishmentinfoid").ToString()), 0, objRow.Item("Stablishmentinfoid"))
                Me.Cameraid = IIf(String.IsNullOrEmpty(objRow.Item("Camerainfoid").ToString()), 0, objRow.Item("Camerainfoid"))
                Me.Tributaryid = IIf(String.IsNullOrEmpty(objRow.Item("Tributaryinfoid").ToString()), 0, objRow.Item("Tributaryinfoid"))
                Me.Thirdpartyid = IIf(String.IsNullOrEmpty(objRow.Item("thirdpartyID").ToString()), 0, objRow.Item("thirdpartyID"))





            End If
            If dsCompany.Tables(0).Rows.Count <> 0 Then
                Me.Thirdpartyid = dsCompany.Tables(0).Rows.Item(0)("thirdparties")
            End If
            Return True
        Else
            Return False
        End If
    End Function

    Public Function saveFE(ByVal usu As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@taxpayertype", DbType.String, Taxpayertypr, ParameterDirection.Input)
        AddParameter("@documenttypeid", DbType.Int32, DocumentTypeid, ParameterDirection.Input)
        AddParameter("@identnum", DbType.Int32, IdentNumber, ParameterDirection.Input)
        AddParameter("@namecom", DbType.String, NameCom, ParameterDirection.Input)
        AddParameter("@bussname", DbType.String, BusinessName, ParameterDirection.Input)
        AddParameter("@citycode", DbType.String, Cityiatacode, ParameterDirection.Input)
        AddParameter("@address", DbType.String, Address, ParameterDirection.Input)
        AddParameter("@regfe", DbType.String, RegFE, ParameterDirection.Input)
        AddParameter("@thid", DbType.Int32, Thirdpartyid, ParameterDirection.Input)
        AddParameter("@dv", DbType.Int32, VerificationDigit, ParameterDirection.Input)
        AddParameter("@updateInsert", DbType.Int32, 0, ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_savecompanyInfo"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False


        Else
            objAuditoria = New LogAuditoria.clsLog
            objAuditoria.UdlFileName = mstrUdlFileName

            UpdInsertFE = objParameters.Item(objParameters.Count).Value
            If UpdInsertFE = 1 Then
                objAuditoria.DocumentValue = NameCom
                objAuditoria.TypeCode = 853
                objAuditoria.User = usu

            Else
                objAuditoria.DocumentValue = NameCom
                objAuditoria.TypeCode = 854
                objAuditoria.User = usu

            End If

            objAuditoria.Save()
            Return True
        End If

        objDatabase = Nothing
    End Function

    Public Function savePaymentsDianMode(cash As Object, creditcard As Object, chpay As Object, acpay As Object, usu As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@cashmodedian", DbType.Int32, cash, ParameterDirection.Input)
        AddParameter("@ccmodedian", DbType.Int32, creditcard, ParameterDirection.Input)
        AddParameter("@chmodedian", DbType.Int32, chpay, ParameterDirection.Input)
        AddParameter("@crmodedian", DbType.Int32, acpay, ParameterDirection.Input)
        AddParameter("@res", DbType.Int32, 0, ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "UpdateModePaymentDian"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False


        Else
            objAuditoria = New LogAuditoria.clsLog
            objAuditoria.UdlFileName = mstrUdlFileName

            UpdInsertFE = objParameters.Item(objParameters.Count).Value
            If UpdInsertFE = 1 Then
                objAuditoria.DocumentValue = NameCom
                objAuditoria.TypeCode = 857
                objAuditoria.User = usu
            Else
                Return False
            End If

            objAuditoria.Save()
            Return True
        End If

        objDatabase = Nothing
    End Function

    Public Function savePaymentsDianForm(cash As Object, creditcard As Object, chpay As Object, acpay As Object, usu As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@cashformdian", DbType.Int32, cash, ParameterDirection.Input)
        AddParameter("@ccformdian", DbType.Int32, creditcard, ParameterDirection.Input)
        AddParameter("@chformdian", DbType.Int32, chpay, ParameterDirection.Input)
        AddParameter("@crformdian", DbType.Int32, acpay, ParameterDirection.Input)
        AddParameter("@res", DbType.Int32, 0, ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "UpdateFormPaymentDian"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False


        Else
            Return True
        End If

        objDatabase = Nothing
    End Function

    Public Function SaveCompanyDataFE(checked As Boolean, productTypeId As Object, booContingencia As Boolean) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim phase As String = ""
        If (checked) Then
            phase = "Fase 1"
        Else
            phase = "Fase 2"

        End If

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@typeproductdian", DbType.Int32, productTypeId, ParameterDirection.Input)
        AddParameter("@phase", DbType.String, phase, ParameterDirection.Input)
        AddParameter("@res", DbType.Int32, 0, ParameterDirection.Output)
        AddParameter("@booContingencia", DbType.Boolean, booContingencia, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "UpdateCompanyInfoDian"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False


        Else
            Return True
        End If

        objDatabase = Nothing
    End Function

    Public Function loadDataDian() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation



        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "LoadDataDian"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function saveDocumentsTypeDian(invoiceCode As String, contingencyCode As String, creditCode As String, debitCode As String) As Boolean

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@invoicecode", DbType.String, invoiceCode, ParameterDirection.Input)
        AddParameter("@nccode", DbType.String, creditCode, ParameterDirection.Input)
        AddParameter("@ndcode", DbType.String, debitCode, ParameterDirection.Input)
        AddParameter("@invoiceconcode", DbType.String, contingencyCode, ParameterDirection.Input)
        AddParameter("@res", DbType.Int32, 0, ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "UpdateAccountingDocumentsDian"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False


        Else
            Return True
        End If

        objDatabase = Nothing


    End Function

#End Region

End Class