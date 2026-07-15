Imports DB_Component_V2

'Autor:             Ing. Daniel Torres De Janón
'Fecha Creacion:    04/02/2004
'Proposito:         Objeto de manejo de la tabla de impuestos
'Modificado por:    
'Fecha Modificado:  

Public Class clsTaxes
#Region "Variables"
    Private mintID As Integer
    Private mstrName As String
    Private mintTypeID As Integer
    Private mstrTypeName As String
    Private mdecPercentage As Decimal
    Private mdecBase As Decimal
    Private mdecNet As Decimal
    Private mstrAmadeusCode As String
    Private mintConceptID As Integer
    Private mintVisualizationTypeID As Integer
    Private _percentageDianId As Integer
    Private mstrUdlFileName As String
    Private objParameters As Collection
    Private mintLog As Integer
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

    Public Property Name() As String
        Get
            Return mstrName
        End Get
        Set(ByVal Value As String)
            mstrName = Value
        End Set
    End Property

    Public Property TypeID() As Integer
        Get
            Return mintTypeID
        End Get
        Set(ByVal Value As Integer)
            mintTypeID = Value
        End Set
    End Property

    Public Property TypeName() As String
        Get
            Return mstrTypeName
        End Get
        Set(ByVal Value As String)
            mstrTypeName = Value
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

    Public Property Base() As Decimal
        Get
            Return mdecBase
        End Get
        Set(ByVal Value As Decimal)
            mdecBase = Value
        End Set
    End Property

    Public Property Net() As Decimal
        Get
            Return mdecNet
        End Get
        Set(ByVal Value As Decimal)
            mdecNet = Value
        End Set
    End Property

    Public Property AmadeusCode() As String
        Get
            Return mstrAmadeusCode
        End Get
        Set(ByVal Value As String)
            mstrAmadeusCode = Value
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

    Public Property UdlFileName() As String
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value As String)
            mstrUdlFileName = Value
        End Set
    End Property

    Public Property VisualizationTypeID() As Integer
        Get
            Return mintVisualizationTypeID
        End Get
        Set(ByVal Value As Integer)
            mintVisualizationTypeID = Value
        End Set
    End Property
    Public Property Logauditoria() As Integer
        Get
            Return mintLog
        End Get
        Set(ByVal Value As Integer)
            mintLog = Value
        End Set
    End Property

    Public Property PercentageDianId As Integer
        Get
            Return _percentageDianId
        End Get
        Set(value As Integer)
            _percentageDianId = value
        End Set
    End Property

#End Region

#Region "Methodos"
    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
        AddParameter("@intTypeID", DbType.Int32, mintTypeID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListTaxes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsTaxes As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadTaxes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsTaxes = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsTaxes) Then
            If dsTaxes.Tables(0).Rows.Count <> 0 Then
                objRow = dsTaxes.Tables(0).Rows.Item(0)
                If Not IsDBNull(objRow.Item("ID")) Then Me.ID = objRow.Item("ID")
                If Not IsDBNull(objRow.Item("Name")) Then Me.Name = objRow.Item("Name")
                If Not IsDBNull(objRow.Item("TypeID")) Then Me.TypeID = objRow.Item("TypeID")
                If Not IsDBNull(objRow.Item("TypeName")) Then Me.TypeName = objRow.Item("TypeName")
                If Not IsDBNull(objRow.Item("Percentage")) Then Me.Percentage = objRow.Item("Percentage")
                If Not IsDBNull(objRow.Item("Base")) Then Me.Base = objRow.Item("Base")
                If Not IsDBNull(objRow.Item("Net")) Then Me.Net = objRow.Item("Net")
                If Not IsDBNull(objRow.Item("AmadeusCode")) Then Me.AmadeusCode = objRow.Item("AmadeusCode")
                If Not IsDBNull(objRow.Item("ConceptID")) Then Me.ConceptID = objRow.Item("ConceptID")
                If Not IsDBNull(objRow.Item("VisualizationTypeId")) Then Me.VisualizationTypeID = objRow.Item("VisualizationTypeId")
                If Not IsDBNull(objRow.Item("dianpercent")) Then Me.PercentageDianId = objRow.Item("dianpercent")

                Return True
            Else
                Throw New System.Exception("Impuesto mal configurado")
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
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
        AddParameter("@intTypeID", DbType.Int32, mintTypeID, ParameterDirection.Input)
        AddTxParameterDec("@decPercentage", System.Data.SqlDbType.Decimal, mdecPercentage, ParameterDirection.Input, 9, CType(20, Byte), CType(5, Byte))
        AddTxParameterDec("@decBase", System.Data.SqlDbType.Decimal, mdecBase, ParameterDirection.Input, 9, CType(20, Byte), CType(5, Byte))
        AddTxParameterDec("@decNet", System.Data.SqlDbType.Decimal, mdecNet, ParameterDirection.Input, 9, CType(20, Byte), CType(5, Byte))
        AddParameter("@intConceptID", DbType.Int32, mintConceptID, ParameterDirection.Input)
        AddParameter("@strAmadeusCode", DbType.String, mstrAmadeusCode, ParameterDirection.Input)
        AddParameter("@intVisualizationTypeID", DbType.Int32, mintVisualizationTypeID, ParameterDirection.Input)
        AddParameter("@percentIdDIan", DbType.Int32, PercentageDianId, ParameterDirection.Input)
        AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveTaxes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else
            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)

                objAuditoria.DocumentValue = Me.Name
                objAuditoria.TypeCode = Me.mintLog
                objAuditoria.User = strUsuario

            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()

            Return True

            objAuditoria = Nothing
            Return True
        End If

        objDatabase = Nothing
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
        AddParameter("@intError", DbType.Int32, 0, ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_DeleteTaxes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then
            objParameter = objParameters.Item(objParameters.Count)

            If objParameter.Value = 0 Then
                objAuditoria = New LogAuditoria.clsLog
                objAuditoria.DocumentValue = Me.Name
                objAuditoria.TypeCode = 102
                objAuditoria.User = strUsuario
                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.Save()
                Return True
            Else
                Throw New System.Exception("Impuesto no se puede Eliminar")
                Return False
            End If
        Else
            Throw New System.Exception("Impuesto no se puede Eliminar")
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

    Private Function AddTxParameterDec(ByVal Name As String, _
                                       ByVal Type As System.Data.SqlDbType, _
                                       ByVal Value As String, _
                                       ByVal Direction As Data.ParameterDirection, _
                                       ByVal size As Integer, _
                                       ByVal Pres As Byte, _
                                       ByVal Scale As Byte)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)

        oParam.Value = Value

        oParam.Direction = Direction

        oParam.Precision = Pres

        oParam.Scale = Scale

        objParameters.Add(oParam)

    End Function

    Public Function LoadPercentageDian() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation



        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "LoadPercentageDianTaxes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

#End Region
End Class
