'Autor:             Ing. Daniel Torres De Janón
'Fecha Creacion:    04/02/2004
'Proposito:         Objeto de manejo de la tabla de aeropuertos
'Modificado por:    
'Fecha Modificado:  

Imports DB_Component_V2

Public Class clsConcepts

#Region "Variables"
    Private mintID As Integer
    Private mstrDescription As String

    Private mintAccountDocumentID As Integer
    Private mstrAccountDocumentName As String
    Private mdsSettlements As DataSet


    Private mstrMessageError As String
    Private mstrUdlFileName As String
    Private objParameters As Collection
    Private objParametersRegistriesDetails As Collection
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

    Public Property Description() As String
        Get
            Return mstrDescription
        End Get
        Set(ByVal Value As String)
            mstrDescription = Value
        End Set
    End Property

    Public Property AccountDocumentName() As String
        Get
            Return mstrAccountDocumentName
        End Get
        Set(ByVal Value As String)
            mstrAccountDocumentName = Value
        End Set
    End Property

    Public Property AccountDocumentID() As Integer
        Get
            Return mintAccountDocumentID
        End Get
        Set(ByVal Value As Integer)
            mintAccountDocumentID = Value
        End Set
    End Property

    Public Property Settlements() As DataSet
        Get
            Return mdsSettlements
        End Get
        Set(ByVal Value As DataSet)
            mdsSettlements = Value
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

#Region "Methoos"

  Public Function List() As DataSet
    Dim objDatabase As DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@strDescription", DbType.String, mstrDescription, ParameterDirection.Input)
    AddParameter("@intAccountDocumentID", DbType.Int32, mintAccountDocumentID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListConcepts"
    objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function ListAccountsOfConcept() As DataSet
    Dim objDatabase As DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DataBaseCompV2.clsDbOperation

    objParameters = New Collection


    AddParameter("@intConceptID", DbType.Int32, mintID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListAccountsOfConcept"
    objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function ListContabMovofConcept() As DataSet
    Dim objDatabase As DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DataBaseCompV2.clsDbOperation

    objParameters = New Collection


    AddParameter("@intConceptID", DbType.Int32, mintID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListAccountsOfConcept"
    objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function


  Public Function ListForWithDrawals() As DataSet
    Dim objDatabase As DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@strDescription", DbType.String, mstrDescription, ParameterDirection.Input)
    AddParameter("@intAccountDocumentID", DbType.Int32, mintAccountDocumentID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListConceptsForWithdrawals"
    objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
    End Function
    Public Function ListForWithDrawals1() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strDescription", DbType.String, mstrDescription, ParameterDirection.Input)
        AddParameter("@intAccountDocumentID", DbType.Int32, mintAccountDocumentID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListConceptsForWithdrawals1"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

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

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadConcept"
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
                Me.ID = objRow.Item("ID")
                Me.Description = objRow.Item("Description")
                Me.AccountDocumentID = objRow.Item("AccountDocumentID")
                Me.AccountDocumentName = objRow.Item("AccountDocumentName")
                Me.Settlements = New DataSet
                Me.Settlements = dsConcepts
                Me.Settlements.Tables.Remove(Me.Settlements.Tables(0))

                Return True
            Else
                Throw New System.Exception("No Hay existe o no esta creado ese Concepto")
                Return False

            End If
        Else
            Return False
        End If
    End Function

    Public Function Save(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter
        Dim ColParametersRegistryDetails As Collection
        Dim intMaxID As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter_PTX("@intID", System.Data.SqlDbType.Int, mintID, ParameterDirection.Input)
        AddParameter_PTX("@strDescription", System.Data.SqlDbType.VarChar, mstrDescription, ParameterDirection.Input)
        AddParameter_PTX("@intAccountDocumentID", System.Data.SqlDbType.Int, mintAccountDocumentID, ParameterDirection.Input)
        AddParameter_PTX("@intMaxID", System.Data.SqlDbType.Int, "0", ParameterDirection.Output)
        AddParameter_PTX("@intTransaction", System.Data.SqlDbType.Int, "0", ParameterDirection.Output)

        ColParametersRegistryDetails = CreateRegistryDetailsParams()

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            objDatabase.InsertParameters = objParameters
            objDatabase.SPName = "sp_SaveConcepts"
            Try
                objDatabase.ExecuteSP_Tx(objParameters, False)

                If mintID > 0 Then
                    objParameters = Nothing
                    objParameters = New Collection

                    AddParameter_PTX("@intConceptID", System.Data.SqlDbType.Int, mintID, ParameterDirection.Input)
                    objDatabase.InsertParameters = objParameters
                    objDatabase.SPName = "sp_DeleteSettlements"
                    objDatabase.ExecuteSP_Tx(objParameters, False)

                    objDatabase.InsertParameters = ColParametersRegistryDetails
                    objDatabase.InsertSpName_Tx = "sp_InsertSettlements"

                Else
                    objDatabase.InsertParameters = ColParametersRegistryDetails
                    objDatabase.InsertSpName_Tx = "sp_InsertSettlements"

                    objParameter = objParameters.Item(objParameters.Count - 1)
                    intMaxID = objParameter.Value

                    Call mUpdateDataSet(intMaxID)
                End If

                objDatabase.UpdateDs(mdsSettlements.Tables(0), False)

                objDatabase.CommmitTrans()

                objAuditoria = New LogAuditoria.clsLog

                objParameter = objParameters.Item(objParameters.Count)

                If objParameter.Value = 1 Then
                    objAuditoria.DocumentValue = Me.ID
                    objAuditoria.TypeCode = 104
                    objAuditoria.User = strUsuario

                Else
                    objAuditoria.DocumentValue = Me.ID
                    objAuditoria.TypeCode = 103
                    objAuditoria.User = strUsuario

                End If

                objAuditoria.Save()

                objAuditoria = Nothing

                Return True
            Catch ex As Exception
                objDatabase.RollBackTrans()

                Throw New System.Exception("No se pudo guardar el Concepto " + ex.ToString)
                Return False

            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If

        objDatabase = Nothing
    End Function

    Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)

        objParametersRegistriesDetails.Add(oParam)

    End Function

    Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam As New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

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

    Private Function CreateRegistryDetailsParams() As Collection

        objParametersRegistriesDetails = New Collection

        AddParameter_TX("@intID", System.Data.SqlDbType.Int, 4, "ID")
        AddParameter_TX("@intConceptID", System.Data.SqlDbType.Int, 4, "ConceptID")
        AddParameter_TX("@strDescription", System.Data.SqlDbType.VarChar, 50, "Description")
        AddParameter_TX("@strObservation", System.Data.SqlDbType.VarChar, 100, "Observation")
        AddParameter_TX("@intAccountID", System.Data.SqlDbType.Int, 4, "AccountID")
        AddParameter_TX("@intSettlementTypeID", System.Data.SqlDbType.Int, 4, "SettlementTypeID")
        AddParameter_TX("@strSign", System.Data.SqlDbType.VarChar, 1, "Sign")
        AddParameter_TX("@intThirdPartyTypeID", System.Data.SqlDbType.VarChar, 1, "ThirdPartyTypeID")

        Return objParametersRegistriesDetails
    End Function

    Private Sub mUpdateDataSet(ByVal intMaxID As Integer)
        Dim intIndex As Integer

        For intIndex = 0 To mdsSettlements.Tables(0).Rows.Count - 1
            mdsSettlements.Tables(0).Rows(intIndex).Item("ConceptID") = intMaxID
        Next
    End Sub

#End Region
End Class
