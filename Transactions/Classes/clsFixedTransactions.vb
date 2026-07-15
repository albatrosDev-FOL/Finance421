'Autor:             Ing. Sandra Rincón
'Fecha Creacion:    01/03/2004
'Proposito:         Objeto de manejo de la tabla de configuración
'                   de comprobantes fijos
'Modificado por:    
'Fecha Modificado: 19/03/2004

Public Class clsFixedTransactions

#Region "Variables"

    Private mintID As Integer 'ID del Comprobante fijo

    Private mintTravelAgencyID As Integer ' ID de la Agencia
    Private mstrCode As String 'Código del Comprobante fijo
    Private mstrDescription As String 'Descripción del Comprobante fijo

    Private mintDocumentID As Integer ' Identificación del Documento
    Private mstrDocumentName As String ' Nombre del Documento

    Private mintTransactionID ' ID del Comprobante
    Private mstrTransactionName 'Nombre del Comprobante

    Private mdsFixedTransactionDetails As DataSet    'Colección de detalles de los comprobantes fijos

    Private mstrMessageError As String
    Private mstrUdlFileName As String
    Private objParameters As Collection
    Private objParametersFixedTransactionDetails As Collection

#End Region

#Region "Properties"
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

    Public Property Code() As String
        Get
            Return mstrCode
        End Get
        Set(ByVal Value As String)
            mstrCode = Value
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

    Public Property DocumentID() As Integer
        Get
            Return mintDocumentID
        End Get
        Set(ByVal Value As Integer)
            mintDocumentID = Value
        End Set
    End Property

    Public Property DocumentName() As String
        Get
            Return mstrDocumentName
        End Get
        Set(ByVal Value As String)
            mstrDocumentName = Value
        End Set
    End Property

    Public Property TransactionID() As Integer
        Get
            Return mintTransactionID
        End Get
        Set(ByVal Value As Integer)
            mintTransactionID = Value
        End Set
    End Property

    Public Property TransactionName() As String
        Get
            Return mstrTransactionName
        End Get
        Set(ByVal Value As String)
            mstrTransactionName = Value
        End Set
    End Property

    Public Property FixedTransactionDetails() As DataSet
        Get
            Return mdsFixedTransactionDetails
        End Get
        Set(ByVal Value As DataSet)
            mdsFixedTransactionDetails = Value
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
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@strCode", DbType.String, mstrCode, ParameterDirection.Input)
        AddParameter("@intDocumentID", DbType.String, mintDocumentID, ParameterDirection.Input)
        AddParameter("@intTransactionID", DbType.String, mintTransactionID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListFixedTransactions"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsFixedTransaction As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadFixedTransaction"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsFixedTransaction = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsFixedTransaction) Then
            If dsFixedTransaction.Tables(0).Rows.Count <> 0 Then
                objRow = dsFixedTransaction.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.TravelAgencyID = objRow.Item("TravelAgencyID")
                Me.Code = objRow.Item("Code")
                Me.Description = objRow.Item("Description")

                Me.DocumentID = objRow.Item("DocumentID")
                Me.DocumentName = objRow.Item("DocumentName")

                Me.TransactionID = objRow.Item("TransactionID")
                Me.TransactionName = objRow.Item("TransactionName")

                Me.FixedTransactionDetails = New DataSet
                Me.FixedTransactionDetails = dsFixedTransaction
                Me.FixedTransactionDetails.Tables.Remove(Me.FixedTransactionDetails.Tables(0))

                Return True
            Else
                Throw New System.Exception("No existe ese registro en el sistema")
                Return False

            End If
        Else
            Return False
        End If
    End Function

    Public Function Save(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter
        Dim ColParametersFixedTransactionDetails As Collection
        Dim intMaxID As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter_PTX("@intID", System.Data.SqlDbType.Int, mintID, ParameterDirection.Input)
        AddParameter_PTX("@strCode", System.Data.SqlDbType.VarChar, mstrCode, ParameterDirection.Input)
        AddParameter_PTX("@strDescription", System.Data.SqlDbType.VarChar, mstrDescription, ParameterDirection.Input)
        AddParameter_PTX("@intDocumentID", System.Data.SqlDbType.Int, mintDocumentID, ParameterDirection.Input)
        AddParameter_PTX("@intTransactionID", System.Data.SqlDbType.VarChar, mintTransactionID, ParameterDirection.Input)
        AddParameter_PTX("@intMaxID", System.Data.SqlDbType.Int, "0", ParameterDirection.Output)
        AddParameter_PTX("@intTransaction", System.Data.SqlDbType.Int, "0", ParameterDirection.Output)

        ColParametersFixedTransactionDetails = CreateFixedTransactionDetailsParams()

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            objDatabase.InsertParameters = objParameters
            objDatabase.SPName = "sp_SaveFixedTransaction"

            Try

                objDatabase.ExecuteSP_Tx(objParameters, False)

                If mintID > 0 Then
                    objParameters = Nothing
                    objParameters = New Collection

                    AddParameter_PTX("@intFixedTransactionID", System.Data.SqlDbType.Int, mintID, ParameterDirection.Input)
                    objDatabase.InsertParameters = objParameters
                    objDatabase.SPName = "sp_DeleteFixedTransactionDetails"
                    objDatabase.ExecuteSP_Tx(objParameters, False)

                    objDatabase.InsertParameters = ColParametersFixedTransactionDetails

                    objDatabase.InsertSpName_Tx = "sp_InsertFixedTransactionDetails"

                Else
                    objDatabase.InsertParameters = ColParametersFixedTransactionDetails
                    objDatabase.InsertSpName_Tx = "sp_InsertFixedTransactionDetails"

                    objParameter = objParameters.Item(objParameters.Count - 1)
                    intMaxID = objParameter.Value

                    Call mUpdateDataSet(intMaxID)
                End If

                objDatabase.UpdateDs(mdsFixedTransactionDetails.Tables(0), False)

                objDatabase.CommmitTrans()

                objAuditoria = New LogAuditoria.clsLog

                objParameter = objParameters.Item(objParameters.Count)

                If objParameter.Value = 1 Then
                    objAuditoria.DocumentValue = mstrCode
                    objAuditoria.TypeCode = 49
                    objAuditoria.User = strUsuario

                Else
                    objAuditoria.DocumentValue = mstrCode
                    objAuditoria.TypeCode = 48
                    objAuditoria.User = strUsuario
                End If

                objAuditoria.UdlFileName = mstrUdlFileName
                objAuditoria.Save()

                objAuditoria = Nothing

                Return True

            Catch ex As Exception

                objDatabase.RollBackTrans()
                Throw New System.Exception( _
                    "No se pudo guardar el registro" + ex.ToString)
                Return False

            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing

            End Try
        End If

        objDatabase = Nothing

        Return True
    End Function

    Public Function ExistFixedTransaction() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsFixedTransaction As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strCode", DbType.String, mstrCode, ParameterDirection.Input)
        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ExistFixedTransaction"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsFixedTransaction = objDatabase.Dataset

        Else
            Return False
        End If

        If Not IsNothing(dsFixedTransaction) Then
            If dsFixedTransaction.Tables(0).Rows.Count <> 0 Then
                Return True

            Else
                Return False
            End If
        Else
            Return False
        End If
    End Function

    Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)

        objParametersFixedTransactionDetails.Add(oParam)

    End Function

    Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam As New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function

    Public Function Delete(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_DeleteFixedTransaction"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else
            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)


            objAuditoria.DocumentValue = Me.ID
            objAuditoria.TypeCode = 50
            objAuditoria.User = strUsuario

            objAuditoria.Save()
            Return True
        End If

        objDatabase = Nothing
        objAuditoria = Nothing
    End Function

    Private Function CreateFixedTransactionDetailsParams() As Collection

        objParametersFixedTransactionDetails = New Collection


        AddParameter_TX("@intFixedTransactionID", System.Data.SqlDbType.Int, 4, "FixedTransactionID")
        AddParameter_TX("@strDescription", System.Data.SqlDbType.VarChar, 200, "Description")
        AddParameter_TX("@strMovementType", System.Data.SqlDbType.Char, 1, "MovementType")
        AddParameter_TX("@intAccountID", System.Data.SqlDbType.Int, 4, "AccountID")
        AddParameter_TX("@intCostCenterID", System.Data.SqlDbType.Int, 4, "CostCenterID")
        AddParameter_TX("@intThirdPartyID", System.Data.SqlDbType.Int, 4, "ThirdPartyID")

        Return objParametersFixedTransactionDetails

    End Function

    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)

    End Function

    Private Sub mUpdateDataSet(ByVal intMaxID As Integer)
        Dim intIndex As Integer

        For intIndex = 0 To mdsFixedTransactionDetails.Tables(0).Rows.Count - 1
            mdsFixedTransactionDetails.Tables(0).Rows(intIndex).Item("FixedTransactionID") = intMaxID
        Next
    End Sub

    Private Sub mRefreshDataSet(ByVal intMaxID As Integer)
        Dim intIndex As Integer
        Dim objRow As DataRow

        For intIndex = 0 To mdsFixedTransactionDetails.Tables(0).Rows.Count - 1
            mdsFixedTransactionDetails.Tables(0).Rows(intIndex).Item("FixedTransactionID") = intMaxID
        Next
    End Sub
#End Region

End Class
