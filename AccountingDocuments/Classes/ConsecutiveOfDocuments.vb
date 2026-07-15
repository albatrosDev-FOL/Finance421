'Author:         Daniel Torres De Janón
'Creation Date:  28/04/2004
'Purpose:        Guarda los consecutivos de documentos que se utilizan en la aplicación
'Modified By:    
'Update Date:    

Imports LogAuditoria
Imports DB_Component_V2

Public Class clsConsecutiveOfDocuments
#Region "Variables"
    Private mintAccountingDocumentID As Integer
    Private mintDocumentNumber As Integer
    Private mstrPrefix As String
    Private mblnManual As Boolean
    Private mintTravelAgencyBranchID As Integer

    Private mstrMessageError As String
    Private mstrUdlFileName As String
    Private objParameters As Collection
#End Region

#Region "Properties"

    Public Property Manual() As Boolean
        Get
            Return mblnManual
        End Get
        Set(ByVal Value As Boolean)
            mblnManual = Value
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

    Public Property Prefix() As String
        Get
            Return mstrPrefix
        End Get
        Set(ByVal Value As String)
            mstrPrefix = Value
        End Set
    End Property

    Public Property DocumentNumber() As Integer
        Get
            Return mintDocumentNumber
        End Get
        Set(ByVal Value As Integer)
            mintDocumentNumber = Value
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

    Public Property UdlFileName() As String
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value As String)
            mstrUdlFileName = Value
        End Set
    End Property

#End Region

#Region "Methods"
    Public Function List() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListConsecutiveOfDocuments"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    Public Function LoadElectronicDebitCredit(ByVal iTravelAgencyBranchID As Integer, ByVal iDebitCreditType As Integer) As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@TravelAgyBranchId", DbType.Int32, iTravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@DebitCreditType", DbType.Int32, iDebitCreditType, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_ExistsDebitCreditFiscal"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    Public Function LoadElectronicSupportDoc(ByVal iTravelAgencyBranchID As Integer) As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@TravelAgyBranchId", DbType.Int32, iTravelAgencyBranchID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_ExistsSupportDoc"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    Public Function LoadContingenceType() As Integer
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@resAvailability", DbType.Int32, 0, ParameterDirection.Output)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadAvailability"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then
           Return Convert.ToInt32(objParameters.Item(1).VALUE)
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsConcepts As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@AccountingDocumentID", DbType.Int32, mintAccountingDocumentID, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadConsecutiveOfDocuments"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsConcepts = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsConcepts) Then
            If dsConcepts.Tables(0).Rows.Count <> 0 Then
                objRow = dsConcepts.Tables(0).Rows.Item(0)
                Me.AccountingDocumentID = objRow.Item("AccountingDocumentID")
                Me.DocumentNumber = objRow.Item("DocumentNumber")
                Me.Prefix = objRow.Item("Prefix")
                Me.TravelAgencyBranchID = objRow.Item("TravelAgencyBranchID")

                Dim blnManu As Boolean
                If IsDBNull(objRow.Item("Manual")) Then
                    blnManu = False
                Else
                    blnManu = objRow.Item("Manual")
                End If
                Me.Manual = blnManu
                Return True
            Else
                Throw New System.Exception("No Existe o no esta creado ese Concepto")
                Return False

            End If
        Else
            Return False
        End If
    End Function
    Public Function LoadFase() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsConcepts As DataSet
        Dim blnResult As Boolean
        Dim objRow As DataRow
        Dim strFase As String
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LOADPHASE"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsConcepts = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsConcepts) Then
            If dsConcepts.Tables(0).Rows.Count <> 0 Then
                objRow = dsConcepts.Tables(0).Rows.Item(0)
                strFase = objRow.Item("Phase").ToString()

                If strFase = "Fase 1" Then
                    blnResult = True
                Else
                    blnResult = False
                End If
                Return blnResult
            Else
                Throw New System.Exception("No Existe o no esta creado ese Concepto")
                Return False

            End If
        Else
            Return True
        End If
    End Function

    Public Function Insert(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intAccountingDocumentID", DbType.String, mintAccountingDocumentID, ParameterDirection.Input)
        AddParameter("@strPrefix", DbType.String, mstrPrefix, ParameterDirection.Input)
        AddParameter("@intDocumentNumber", DbType.Int32, mintDocumentNumber, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.InputOutput)

        Dim bitManual As Integer
        Dim strMode As String
        If Me.Manual = True Then
            bitManual = 1
            strMode = "Manual"
        Else
            bitManual = 0
            strMode = "Automatico"
        End If
        AddParameter("@bitManual", DbType.Byte, bitManual, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveConsecutiveOfDocuments"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else

            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count - 1)

            If objParameter.Value = 2 Then
                objAuditoria.DocumentValue = Me.AccountingDocumentID.ToString & Space(2) & Me.DocumentNumber.ToString & Space(2) & strMode
                objAuditoria.TypeCode = 139
                objAuditoria.User = strUsuario
            End If

            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()

            Return True

            objAuditoria = Nothing
        End If

        objDatabase = Nothing
    End Function

    Public Function Update(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intAccountingDocumentID", DbType.String, mintAccountingDocumentID, ParameterDirection.Input)
        AddParameter("@strPrefix", DbType.String, mstrPrefix, ParameterDirection.Input)
        AddParameter("@intDocumentNumber", DbType.Int32, mintDocumentNumber, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
        ' AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.InputOutput)

        Dim bitManual As Integer
        Dim strMode As String
        If Me.Manual = True Then
            bitManual = 1
            strMode = "Manual"
        Else
            bitManual = 0
            strMode = "Automatico"
        End If
        AddParameter("@bitManual", DbType.Byte, bitManual, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateConsecutiveOfDocuments"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else
            objAuditoria = New LogAuditoria.clsLog
            objAuditoria.DocumentValue = Me.AccountingDocumentID.ToString & Space(2) & Me.DocumentNumber.ToString & Space(2) & strMode
            objAuditoria.TypeCode = 140
            objAuditoria.User = strUsuario
            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()
            Return True
            objAuditoria = Nothing
        End If

        objDatabase = Nothing
    End Function

    Public Function ExistConsecutive() As Integer

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intAccountingDocumentID", DbType.Int64, mintAccountingDocumentID, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.Int64, mintTravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intExist", DbType.Int64, 0, ParameterDirection.InputOutput)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_EXIST_CONSECUTIVEOFDOCUMENTS"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        Else
            objParameter = objParameters.Item(objParameters.Count - 1)
            Return objParameters.Item(3).VALUE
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
End Class
