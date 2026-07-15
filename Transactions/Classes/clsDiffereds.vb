'Autor:             Ing. Sandra Rincón
'Fecha Creacion:    01/03/2004
'Proposito:         Objeto de manejo de la tabla de registro de 
'                   comprobantes diferidos
'Modificado por:    
'Fecha Modificado:

Public Class clsDiffereds

#Region "Variables"

    Private mintID As Integer 'ID del Comprobante Diferido

    Private mintTravelAgencyID As Integer

    Private mintTransactionID As Integer ' ID del comprobante
    Private mstrTransactionName As String

    Private mstrCode As String 'Código del Comprobante diferido

    Private mintDocumentID As Integer ' Identificación del Documento
    Private mstrDocumentName As String ' Nombre del Documento

    Private mstrDescription As String 'Descripción del Comprobante fijo
    Private mdtActivationDate As DateTime   ' Fecha de Activación

    Private mdecTotalValue As Decimal 'Valor Total
    Private mdecAmount As Decimal
    Private mdecBalance As Decimal
    Private mdecQuota As Decimal
    Private mblnActived As Boolean

    Private mdsDifferedTransactionDetails As DataSet    'Colección de detalles de los comprobantes diferidos

    Private mstrMessageError As String
    Private mstrUdlFileName As String
    Private objParameters As Collection
    Private objParametersDifferedTransactionDetails As Collection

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

    Public Property Code() As String
        Get
            Return mstrCode
        End Get
        Set(ByVal Value As String)
            mstrCode = Value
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

    Public Property Description() As String
        Get
            Return mstrDescription
        End Get
        Set(ByVal Value As String)
            mstrDescription = Value
        End Set
    End Property

    Public Property ActivationDate() As Date
        Get
            Return mdtActivationDate
        End Get
        Set(ByVal Value As Date)
            mdtActivationDate = Value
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

    Public Property Amount() As Decimal
        Get
            Return mdecAmount
        End Get
        Set(ByVal Value As Decimal)
            mdecAmount = Value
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

    Public Property Quota() As Decimal
        Get
            Return mdecquota
        End Get
        Set(ByVal Value As Decimal)
            mdecQuota = Value
        End Set
    End Property

    Public Property Actived() As Boolean
        Get
            Return mblnActived
        End Get
        Set(ByVal Value As Boolean)
            mblnActived = Value
        End Set
    End Property

    Public Property DifferedTransactionDetails() As DataSet
        Get
            Return mdsDifferedTransactionDetails
        End Get
        Set(ByVal Value As DataSet)
            mdsDifferedTransactionDetails = Value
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
        AddParameter("@strDifferedCode", DbType.String, mstrCode, ParameterDirection.Input)
        AddParameter("@intDocumentID", DbType.String, mintDocumentID, ParameterDirection.Input)
        AddParameter("@intTransactionID", DbType.String, mintTransactionID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListDiffereds"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsDifferedTransaction As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadDiffered"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsDifferedTransaction = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsDifferedTransaction) Then
            If dsDifferedTransaction.Tables(0).Rows.Count <> 0 Then
                objRow = dsDifferedTransaction.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.TravelAgencyID = objRow.Item("TravelAgencyID")

                Me.TransactionID = objRow.Item("TransactionID")
                Me.TransactionName = objRow.Item("TransactionName")

                Me.Code = objRow.Item("Code")

                Me.DocumentID = objRow.Item("DocumentID")
                Me.DocumentName = objRow.Item("DocumentName")

                Me.Description = objRow.Item("Description")
                Me.ActivationDate = objRow.Item("ActivationDate")
                Me.TotalValue = objRow.Item("TotalValue")
                Me.Amount = objRow.Item("Amount")
                Me.Balance = objRow.Item("Balance")
                Me.Quota = objRow.Item("Quota")
                Me.Actived = objRow.Item("Actived")

                Me.DifferedTransactionDetails = New DataSet
                Me.DifferedTransactionDetails = dsDifferedTransaction
                Me.DifferedTransactionDetails.Tables.Remove(Me.DifferedTransactionDetails.Tables(0))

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
        Dim ColParametersDifferedTransactionDetails As Collection
        Dim intMaxID As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter_PTX("@intID", System.Data.SqlDbType.Int, mintID, ParameterDirection.Input)
        AddParameter_PTX("@intTransactionID", System.Data.SqlDbType.Int, mintTransactionID, ParameterDirection.Input)
        AddParameter_PTX("@strDifferedCode", System.Data.SqlDbType.VarChar, mstrCode, ParameterDirection.Input)
        AddParameter_PTX("@intDocumentID", System.Data.SqlDbType.Int, mintDocumentID, ParameterDirection.Input)
        AddParameter_PTX("@strDescription", System.Data.SqlDbType.VarChar, mstrDescription, ParameterDirection.Input)
        AddParameter_PTX("@dtActivationDate", System.Data.SqlDbType.DateTime, mdtActivationDate, ParameterDirection.Input)
        AddParameter_PTX("@decTotalValue", System.Data.SqlDbType.Decimal, mdecTotalValue, ParameterDirection.Input)
        AddParameter_PTX("@decAmount", System.Data.SqlDbType.Decimal, mdecAmount, ParameterDirection.Input)
        AddParameter_PTX("@decBalance", System.Data.SqlDbType.Decimal, mdecBalance, ParameterDirection.Input)
        AddParameter_PTX("@decQuota", System.Data.SqlDbType.Decimal, mdecQuota, ParameterDirection.Input)
        AddParameter_PTX("@blnActived", System.Data.SqlDbType.Bit, mblnActived, ParameterDirection.Input)
        AddParameter_PTX("@intMaxID", System.Data.SqlDbType.Int, "0", ParameterDirection.Output)
        AddParameter_PTX("@intTransaction", System.Data.SqlDbType.Int, "0", ParameterDirection.Output)

        ColParametersDifferedTransactionDetails = CreateDifferedTransactionDetailsParams()

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            objDatabase.InsertParameters = objParameters
            objDatabase.SPName = "sp_SaveDiffered"

            Try

                objDatabase.ExecuteSP_Tx(objParameters, False)

        If mintID > 0 Then
          objParameters = Nothing
          objParameters = New Collection

          AddParameter_PTX("@intDifferedTransactionID", System.Data.SqlDbType.Int, mintID, ParameterDirection.Input)
          objDatabase.InsertParameters = objParameters
          objDatabase.SPName = "sp_DeleteDifferedTransactionDetails"
          objDatabase.ExecuteSP_Tx(objParameters, False)

          objDatabase.InsertParameters = ColParametersDifferedTransactionDetails

          objDatabase.InsertSpName_Tx = "sp_InsertDifferedDetails"

        Else
          objDatabase.InsertParameters = ColParametersDifferedTransactionDetails
          objDatabase.InsertSpName_Tx = "sp_InsertDifferedDetails"

          objParameter = objParameters.Item(objParameters.Count - 1)
          intMaxID = objParameter.Value

          Call mUpdateDataSet(intMaxID)
        End If

        objDatabase.UpdateDs(mdsDifferedTransactionDetails.Tables(0), False)

        objDatabase.CommmitTrans()

        objAuditoria = New LogAuditoria.clsLog

        objParameter = objParameters.Item(objParameters.Count)

        If objParameter.Value = 1 Then
          objAuditoria.DocumentValue = Me.ID
          objAuditoria.TypeCode = 46
          objAuditoria.User = strUsuario

        Else
          objAuditoria.DocumentValue = Me.ID
          objAuditoria.TypeCode = 45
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

    Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)

        objParametersDifferedTransactionDetails.Add(oParam)

    End Function

    Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam As New SqlClient.SqlParameter(Name, Type)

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

    Private Function CreateDifferedTransactionDetailsParams() As Collection

        objParametersDifferedTransactionDetails = New Collection


        AddParameter_TX("@intDifferedID", System.Data.SqlDbType.Int, 4, "DifferedID")
        AddParameter_TX("@strType", System.Data.SqlDbType.Char, 1, "Type")
        AddParameter_TX("@intAccountID", System.Data.SqlDbType.Int, 4, "AccountID")
        AddParameter_TX("@intCostCenterID", System.Data.SqlDbType.Int, 4, "CostCenterID")
        AddParameter_TX("@intThirdPartyID", System.Data.SqlDbType.Int, 4, "ThirdPartyID")
        AddParameter_TX("@strDetail", System.Data.SqlDbType.VarChar, 100, "Detail")
        AddParameter_TX("@decBase", System.Data.SqlDbType.Decimal, 9, "Base")

        Return objParametersDifferedTransactionDetails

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

        For intIndex = 0 To mdsDifferedTransactionDetails.Tables(0).Rows.Count - 1
            mdsDifferedTransactionDetails.Tables(0).Rows(intIndex).Item("DifferedID") = intMaxID
        Next
    End Sub

#End Region
End Class
