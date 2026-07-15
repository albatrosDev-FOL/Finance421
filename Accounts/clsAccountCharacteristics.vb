Imports DB_Component_V2

'Autor:             Manuel Borroto
'Fecha Creacion:    08/03/2004
'Proposito:         Objeto de manejo de la tabla características de grupos de cuentas (puc)
'Modificado por:    Sandra Rincón 
'Fecha Modificado:  12/04/2004

Public Class clsAccountCharacteristics

#Region "Variables"
    Private mintID As Integer

    Private mintTravelAgencyID As Integer
    Private mstrTravelAgencyName As String

    Private mstrName As String
    '
    Private mstrUDLFileName As String
    Private objParameters As Collection
    Private objAuditoria As LogAuditoria.clsLog

#End Region

#Region "Properties"

    Public Property ID() As Integer
        Get
            Return mintID
        End Get
        Set(ByVal value As Integer)
            mintID = value
        End Set
    End Property

    Public Property TravelAgencyID() As Integer
        Get
            Return mintTravelAgencyID
        End Get
        Set(ByVal value As Integer)
            mintTravelAgencyID = value
        End Set
    End Property

    Public Property TravelAgencyName() As String
        Get
            Return mstrTravelAgencyName
        End Get
        Set(ByVal Value As String)
            mstrTravelAgencyName = Value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return mstrName
        End Get
        Set(ByVal value As String)
            mstrName = value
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

    Public Function Save(ByVal strUser As String) As Boolean
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFileName
    objDatabase.SPName = "sp_SaveAccountCharacteristics"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
    'AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.Output)

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else
            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)

      If mintID <> 0 Then
        'Modificacion 
        objAuditoria.DocumentValue = Me.ID
        objAuditoria.TypeCode = 127
        objAuditoria.User = strUser

      Else
        'Creacion
        objAuditoria.DocumentValue = Me.ID
        objAuditoria.TypeCode = 63
        objAuditoria.User = strUser

      End If

      objAuditoria.UdlFileName = Me.mstrUDLFileName
      objAuditoria.Save()
      objAuditoria = Nothing
      Return True
        End If

        objDatabase = Nothing

    End Function

    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
    End Function

    Public Function Delete(ByVal CreatorUser As String) As Boolean
        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFileName
    objDatabase.SPName = "sp_DeleteAccountCharacteristics"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            objAuditoria = New LogAuditoria.clsLog
            objAuditoria.UdlFileName = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFileName
            objAuditoria.DocumentValue = mintID.ToString + mstrName
            objAuditoria.TypeCode = 64
            objAuditoria.User = CreatorUser
            objAuditoria.Save()
            Return True

        Else

            Throw New System.Exception("Error al eliminar la característica " _
                + objDatabase.ErrorNumber.ToString)
            Return False

        End If
        objDatabase = Nothing
    End Function

    Public Function List() As DataSet
        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFileName
        objDatabase.SPName = "sp_ListAccountCharacteristics"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Return objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If
        objDatabase = Nothing
    End Function

    Public Function Load() As Boolean
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim dsAccount As DataSet
        Dim objRow As DataRow

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFileName
    objDatabase.SPName = "sp_LoadAccountCharacteristics"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            dsAccount = objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If


        If Not IsNothing(dsAccount) Then
            If dsAccount.Tables(0).Rows.Count <> 0 Then
                objRow = dsAccount.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.TravelAgencyID = objRow.Item("TravelAgencyID")
        'Me.TravelAgencyName = objRow.Item("TravelAgencyName")
                Me.Name = objRow.Item("Name")


                Return True
            Else

                Throw New System.Exception("No existe esta Característica")
                Return False

            End If

        Else

            Return False

        End If

        objDatabase = Nothing

    End Function

    Public Function ExistAccountCharacteristic() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsAccountCharacteristic As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFileName
        objDatabase.SPName = "sp_ExistAccountCharacteristic"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsAccountCharacteristic = objDatabase.Dataset

        Else
            Return False
        End If

        If Not IsNothing(dsAccountCharacteristic) Then
            If dsAccountCharacteristic.Tables(0).Rows.Count <> 0 Then
                Return True
            Else
                Return False
            End If
        Else
            Return False
        End If
    End Function
#End Region

End Class
