'Autor:             Ing. Elkin F. Ramirez 
'Fecha Creacion:    05/06/2004
'Proposito:         Manejo de Notas Abono/Cargo ( Reportes )
' Static Model
Imports DB_Component_V2

Public Class clsNoteSales

#Region "Variables"

    Private mstrUdlFileName As String
    Private objParameters As Collection
    Dim oParams As Collection
    Dim interrorId As enError
    Dim mstrErrorDescription As String
    Private mstrNumberNote As String
    Dim intSupplierID As Integer
    Dim mintTypeNote As Integer
    Dim mintSubProductId As Integer
    Private mstrCoinIata As String
    Dim mstrValueTmr As String
    Private mstrValueNote As String
    Private mdatNoteDate As Date
    Private mintTypeNoteReport As Integer
    Private mintTravelAgencyBranchId As String
    Private mintSubProductTypeId As Integer
    Dim NoteModify As Boolean
    Dim mintPromocion As Integer
    Dim intThirdpartyID As Integer
    Dim intConceptID As Integer

    Private mintConcepto As Integer
    Private mintTercero As Integer


    Public Enum enNoteCause
        Abono = 1
        Cargo = 2
    End Enum

    Public Enum enError
        SaveInsertNoteofReport
        UpdateNoteofReport
        DeleteNoteofReport
        NoError
    End Enum
#End Region

#Region "Properties"

    Public Property Promocion() As Integer
        Get
            Return mintPromocion
        End Get
        Set(ByVal Value As Integer)
            mintPromocion = Value
        End Set
    End Property


    Public Property NumberNote() As String
        Get
            Return (mstrNumberNote)
        End Get
        Set(ByVal Value As String)
            mstrNumberNote = Value
        End Set
    End Property

    Public Property SubProductTypeId() As Integer
        Get
            Return mintSubProductTypeId
        End Get
        Set(ByVal Value As Integer)
            mintSubProductTypeId = Value
        End Set
    End Property
    Public Property SubProductId() As Integer
        Get
            Return mintSubProductId
        End Get
        Set(ByVal Value As Integer)
            mintSubProductId = Value
        End Set
    End Property

    Public Property SupplierId() As Integer
        Get
            Return intSupplierID
        End Get
        Set(ByVal Value As Integer)
            intSupplierID = Value
        End Set
    End Property

    Public Property TypeNote() As Integer
        Get
            Return mintTypeNote
        End Get
        Set(ByVal Value As Integer)
            mintTypeNote = Value
        End Set
    End Property
    Public Property TypeNoteReport() As Integer
        Get
            Return mintTypeNoteReport
        End Get
        Set(ByVal Value As Integer)
            mintTypeNoteReport = Value
        End Set
    End Property

    Public Property CoinIata() As String
        Get
            Return (mstrCoinIata)

        End Get
        Set(ByVal Value As String)
            mstrCoinIata = Value
        End Set
    End Property

    Public Property ValueTMR() As String
        Get
            Return mstrValueTmr
        End Get
        Set(ByVal Value As String)
            mstrValueTmr = Value
        End Set
    End Property

    Public Property ValueNote() As String
        Get
            Return mstrValueNote
        End Get
        Set(ByVal Value As String)
            mstrValueNote = Value
        End Set
    End Property

    Public Property DateNote() As Date
        Get
            Return mdatNoteDate
        End Get
        Set(ByVal Value As Date)
            mdatNoteDate = Value
        End Set
    End Property

    Public Property TravelAgencyBranchId() As Integer
        Get
            Return mintTravelAgencyBranchId
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyBranchId = Value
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

    Public Property DBError() As String
        Get

        End Get
        Set(ByVal Value As String)

        End Set
    End Property
    Public Property DBErrorId() As Integer
        Get

        End Get
        Set(ByVal Value As Integer)

        End Set
    End Property

    Public Property ErrorID() As enError
        Get
            Return interrorId
        End Get
        Set(ByVal Value As enError)
            interrorId = Value
        End Set
    End Property
    Public Property ErrorDescription() As String
        Get
            Return mstrErrorDescription
        End Get
        Set(ByVal Value As String)
            mstrErrorDescription = Value
        End Set
    End Property

    Public Property ThirdpartyId() As Integer
        Get
            Return intThirdpartyID
        End Get
        Set(ByVal Value As Integer)
            intThirdpartyID = Value
        End Set
    End Property

    Public Property ConceptId() As Integer
        Get
            Return intConceptID
        End Get
        Set(ByVal Value As Integer)
            intConceptID = Value
        End Set
    End Property

#End Region

  Public Function Save(ByVal CreatorUser As String) As Boolean
    Dim Result As Boolean
    Dim MoveCollection As Collection
    Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
    odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUdlFileName
    If odb.OpenCx_Tx() Then
      odb.BeginTrans()
      Try
        'Step 1 Insert NotesOfReport
        Me.ErrorID = enError.SaveInsertNoteofReport
        odb.SPName = "SP_INSERT_NOTESOFREPORT"
        odb.ExecuteSP_Tx(CreateNoteParams, False)
        oParams.Item(1).Value()
        If oParams.Item(1).Value() = -1 Then
          Me.ErrorDescription = "Numero de Nota ya Existe"
          Return False
        End If
        Dim oLOg As LogAuditoria.clsLog
        oLOg = New LogAuditoria.clsLog
        oLOg.UdlFileName = mstrUdlFileName
        oLOg.DocumentValue = Me.NumberNote

        If Me.TypeNote = 1 Then
          oLOg.TypeCode = 147
        Else
          oLOg.TypeCode = 149
        End If

        oLOg.User = CreatorUser
        oLOg.Save()

        odb.CommmitTrans()
        Me.ErrorID = enError.NoError
        Result = True

      Catch ex As Exception
        Me.ErrorDescription = ex.Message
        odb.RollBackTrans()
        Result = False
      Finally
        odb.CloseCx_Tx()
        odb = Nothing
      End Try
      Return Result
    End If
  End Function

  Public Function UpdateNote(ByVal CreatorUser As String) As Boolean
    Dim Result As Boolean
    Dim MoveCollection As Collection
    NoteModify = True
    Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
    odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUdlFileName
    If odb.OpenCx_Tx() Then
      odb.BeginTrans()
      Try
        'Step 1 Update NotesOfReport
        Me.ErrorID = enError.UpdateNoteofReport
        odb.SPName = "SP_UPDATE_NOTESOFREPORT"
        odb.ExecuteSP_Tx(CreateNoteParams, False)
        'oParams.Item(1).Value()
        'If oParams.Item(1).Value() = -1 Then
        '    Me.ErrorDescription = "Numero de Nota ya Existe"
        '    Return False
        'End If
        Dim oLOg As LogAuditoria.clsLog
        oLOg = New LogAuditoria.clsLog
        oLOg.UdlFileName = mstrUdlFileName
        oLOg.DocumentValue = Me.NumberNote

        If Me.TypeNote = 1 Then
          oLOg.TypeCode = 151
        Else
          oLOg.TypeCode = 152
        End If

        oLOg.User = CreatorUser
        oLOg.Save()

        odb.CommmitTrans()
        Me.ErrorID = enError.NoError
        Result = True

      Catch ex As Exception
        Me.ErrorDescription = ex.Message
        odb.RollBackTrans()
        Result = False
      Finally
        odb.CloseCx_Tx()
        odb = Nothing
      End Try
      Return Result
    End If
    End Function

    Public Function DeleteNote(ByVal CreatorUser As String) As Boolean
        Dim Result As Boolean
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUdlFileName

        If odb.OpenCx_Tx() Then
            odb.BeginTrans()
            Try
                'Step 1 Delete NotesOfReport
                Me.ErrorID = enError.DeleteNoteofReport
                odb.SPName = "Sp_DeleteNotesChargue"
                oParams = New Collection
                AddTxParameterSptx("@NoteNumber", System.Data.SqlDbType.VarChar, Me.NumberNote, 20, ParameterDirection.Input)
                AddTxParameterSptx("@TravelAgyBranchId", System.Data.SqlDbType.Int, Me.mintTravelAgencyBranchId, 20, ParameterDirection.Input)
                AddTxParameterSptx("@Type", System.Data.SqlDbType.Int, Me.mintTypeNote, 1, ParameterDirection.Input)
                If odb.ExecuteSP_Tx(oParams, False) Then
                    Dim oLOg As LogAuditoria.clsLog
                    oLOg = New LogAuditoria.clsLog
                    oLOg.UdlFileName = mstrUdlFileName
                    oLOg.DocumentValue = Me.NumberNote
                    If Me.TypeNote = 1 Then
                        oLOg.TypeCode = 148
                    Else
                        oLOg.TypeCode = 150
                    End If

                    oLOg.User = CreatorUser
                    oLOg.Save()

                    odb.CommmitTrans()

                    Me.ErrorID = enError.NoError
                    Result = True
                End If
            Catch ex As Exception
                Me.ErrorDescription = ex.Message
                odb.RollBackTrans()
                Result = False
            Finally
                odb.CloseCx_Tx()
                odb = Nothing
            End Try
            Return Result
        End If
    End Function

    Private Function CreateNoteParams() As Collection
        oParams = New Collection
        AddTxParameterSptx("@NoteNumber", System.Data.SqlDbType.VarChar, Me.NumberNote, 20, ParameterDirection.InputOutput)
        AddTxParameterSptx("@SubProductTypeId", System.Data.SqlDbType.Int, Me.SubProductTypeId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@SupplierID", System.Data.SqlDbType.Int, Me.SupplierId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@Type", System.Data.SqlDbType.Int, Me.TypeNote, 4, ParameterDirection.Input)
        AddTxParameterSptx("@Coin", System.Data.SqlDbType.VarChar, Me.CoinIata, 4, ParameterDirection.Input)
        AddTxParameterSpDec("@ValueTmr", System.Data.SqlDbType.Decimal, 18, CDec(Me.ValueTMR), CType(18, Byte), CType(4, Byte))
        AddTxParameterSpDec("@Value", System.Data.SqlDbType.Decimal, 18, CDec(Me.ValueNote), CType(18, Byte), CType(4, Byte))
        AddTxParameterSptx("@DateNote", System.Data.SqlDbType.DateTime, Me.DateNote, 8, ParameterDirection.Input)
        AddTxParameterSptx("@TravelAgyBranchId", System.Data.SqlDbType.Int, Me.TravelAgencyBranchId, 4, ParameterDirection.Input)
        If Me.SubProductId <> 0 Then
            AddTxParameterSptx("@SubProductId", System.Data.SqlDbType.Int, Me.SubProductId, 4, ParameterDirection.Input)
        End If
        AddTxParameterSptx("@StockSpecialId", System.Data.SqlDbType.Int, Me.Promocion, 4, ParameterDirection.Input)
        AddTxParameterSptx("@ThirdpartyID", System.Data.SqlDbType.Int, Me.ThirdpartyId, 4, ParameterDirection.Input)
        AddTxParameterSptx("@ConceptID", System.Data.SqlDbType.Int, Me.ConceptId, 4, ParameterDirection.Input)

        Return oParams
    End Function

    Public Function List(ByVal bTop10 As Boolean) As DataSet
        Dim NumberNote As String
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        If bTop10 = True Then '' Top 10
            AddParameter("@InitialDate", DbType.Date, Now, ParameterDirection.Input)
            AddParameter("@FinalyDate", DbType.Date, Now, ParameterDirection.Input)
            AddParameter("@NumberNote", DbType.String, "", ParameterDirection.Input)
            AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
            AddParameter("@QueryType", DbType.Int32, 3, ParameterDirection.Input)
        Else '' Numero de Nota
            AddParameter("@InitialDate", DbType.Date, Now, ParameterDirection.Input)
            AddParameter("@FinalyDate", DbType.Date, Now, ParameterDirection.Input)
            AddParameter("@NumberNote", DbType.String, Me.NumberNote, ParameterDirection.Input)
            AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
            AddParameter("@QueryType", DbType.Int32, 1, ParameterDirection.Input)
        End If

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_Notes_Chargue"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function

    Public Function List(ByVal InitialDate As Date, ByVal EndDate As Date) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@InitialDate", DbType.Date, InitialDate, ParameterDirection.Input)
        AddParameter("@FinalyDate", DbType.Date, EndDate, ParameterDirection.Input)
        AddParameter("@NumberNote", DbType.String, "", ParameterDirection.Input)
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@QueryType", DbType.Int32, 2, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_Notes_Chargue"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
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

    Private Function AddTxParameter(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
        oParams.Add(oParam)
    End Function

    Private Function AddTxParameterSpDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, _
                    ByVal Value As Object, ByVal Pres As Byte, ByVal Scale As Byte)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Precision = Pres
        oParam.Scale = Scale
        oParam.Value = Value
        oParams.Add(oParam)
    End Function

    Private Function AddTxParameterSptx(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As Object, ByVal size As Integer, ByVal Direction As Data.ParameterDirection)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Value = Value
        oParam.Direction = Direction
        oParams.Add(oParam)
    End Function

    Public Function LoadConcepsNabonoNcargo(ByVal accountinDocId As String) As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@accountinDocId", DbType.String, accountinDocId, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_Load_ConceptsNotesAbonoCargo"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

End Class ' END CLASS DEFINITION clsNote

