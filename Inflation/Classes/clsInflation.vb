'Autor:             Ing. Sandra Rincón
'Fecha Creacion:    01/03/2004
'Proposito:         Objeto de manejo de la tabla de configuración de
'                   ajuste por inflación
'Modificado por:    
'Fecha Modificado:

Public Class clsInflation

#Region "Variables"
    Private mintID As Integer 'Identificación del item de Inflación
    
    Private mintTravelAgencyID As Integer 'Identificación de la Agencia
    Private mstrTravelAgencyName As String 'Nombre de la Agencia

    Private mintMonth As Integer  'Mes de inflación
    Private mintYear As Integer 'Año de inflación
    Private mdecPercentage As Decimal 'Porcentaje de la inflación

    Private mstrUdlFileName As String
    Private objParameters As Collection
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

    Public Property TravelAgencyName() As String
        Get
            Return mstrTravelAgencyName
        End Get
        Set(ByVal Value As String)
            mstrTravelAgencyName = Value
        End Set
    End Property

    Public Property Month() As Integer
        Get
            Return mintMonth
        End Get
        Set(ByVal Value As Integer)
            mintMonth = Value
        End Set
    End Property

    Public Property Year() As Integer
        Get
            Return mintYear
        End Get
        Set(ByVal Value As Integer)
            mintYear = Value
        End Set
    End Property

    Public Property Percentage() As Decimal
        Get
            Return mdecPercentage
        End Get
        Set(ByVal Value As Decimal)
            mdecPercentage = Value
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
        AddParameter("@intYear", DbType.Int32, mintYear, ParameterDirection.Input)
        AddParameter("@intMonth", DbType.Int32, mintMonth, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListInflation"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInflation As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadInflation"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInflation = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsInflation) Then
            If dsInflation.Tables(0).Rows.Count <> 0 Then
                objRow = dsInflation.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.TravelAgencyID = objRow.Item("TravelAgencyID")
                Me.TravelAgencyName = objRow.Item("TravelAgencyName")
                Me.Month = objRow.Item("Month")
                Me.Year = objRow.Item("Year")
                Me.Percentage = objRow.Item("Percentage")

                Return True
            Else
                Throw New System.Exception("No existe registro de inflación para este período en el sistema")
                Return False

            End If
        Else
            Return False
        End If
    End Function

  Public Function LoadPercentage() As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim dsInflation As DataSet
    Dim objRow As DataRow

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intYear", DbType.Int32, mintYear, ParameterDirection.Input)
    AddParameter("@intMonth", DbType.Int32, mintMonth, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_LoadPercentageInflation"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      dsInflation = objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False
    End If

    If Not IsNothing(dsInflation) Then
      If dsInflation.Tables(0).Rows.Count <> 0 Then
        objRow = dsInflation.Tables(0).Rows.Item(0)

        Me.ID = objRow.Item("ID")
        Me.TravelAgencyID = objRow.Item("TravelAgencyID")
        Me.TravelAgencyName = objRow.Item("TravelAgencyName")
        Me.Month = objRow.Item("Month")
        Me.Year = objRow.Item("Year")
        Me.Percentage = objRow.Item("Percentage")

        Return True
      Else
        ' Throw New System.Exception("No existe registro de inflación para este período en el sistema")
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

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
    AddParameter("@intMonth", DbType.Int32, mintMonth, ParameterDirection.Input)
    AddParameter("@intYear", DbType.Int32, mintYear, ParameterDirection.Input)
    AddParameter("@decPercentage", DbType.Decimal, mdecPercentage, ParameterDirection.Input)
    AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.Output)


    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_SaveInflation"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False

    Else
      objAuditoria = New LogAuditoria.clsLog

      objParameter = objParameters.Item(objParameters.Count - 1)

      If objParameter.Value = 1 Then
        objAuditoria.DocumentValue = Me.ID
        objAuditoria.TypeCode = 33
        objAuditoria.User = strUsuario

      Else
        objAuditoria.DocumentValue = Me.ID
        objAuditoria.TypeCode = 34
        objAuditoria.User = strUsuario

      End If

      objAuditoria.Save()
      Return True
    End If

    objDatabase = Nothing
    objAuditoria = Nothing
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
    objDatabase.SPName = "sp_DeleteInflation"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False

    Else
      objAuditoria = New LogAuditoria.clsLog

      objParameter = objParameters.Item(objParameters.Count - 1)


      objAuditoria.DocumentValue = Me.ID
      objAuditoria.TypeCode = 35
      objAuditoria.User = strUsuario

      objAuditoria.Save()
      Return True
    End If

    objDatabase = Nothing
    objAuditoria = Nothing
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
