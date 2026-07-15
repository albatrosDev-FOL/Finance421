'Autor:             Ing. Carlos Ferrer
'Fecha Creacion:    14/05/2007
'Proposito:         Objeto de manejo de parámetros de la agencia
'Modificado por:    
'Fecha Modificado:  

Public Class AppAgyBranchParameter

#Region "Variables"
    Private m_ParameterId As Integer
    Private m_TravelAgencyBranchId As Integer
    Private m_numericValue As Integer
    Private m_stringValue As String
    Private m_dateValue As DateTime
    Private m_booleanValue As Boolean

    Private mstrUdlFileName As String
    Private objParameters As Collection

#End Region

#Region "Properties"

    Public Property TravelAgencyBranchId() As Integer
        Get
            Return m_TravelAgencyBranchId
        End Get
        Set(ByVal Value As Integer)
            m_TravelAgencyBranchId = Value
        End Set
    End Property

    Public Property ParameterId() As Integer
        Get
            Return m_ParameterId
        End Get
        Set(ByVal Value As Integer)
            m_ParameterId = Value
        End Set
    End Property

    Public Property numericValue() As Integer
        Get
            Return m_numericValue
        End Get
        Set(ByVal Value As Integer)
            m_numericValue = Value
        End Set
    End Property

    Public Property stringValue() As String
        Get
            Return m_stringValue
        End Get
        Set(ByVal Value As String)
            m_stringValue = Value
        End Set
    End Property

    Public Property dateValue() As DateTime
        Get
            Return m_dateValue
        End Get
        Set(ByVal Value As DateTime)
            m_dateValue = Value
        End Set
    End Property

    Public Property booleanValue() As Boolean
        Get
            Return m_booleanValue
        End Get
        Set(ByVal Value As Boolean)
            m_booleanValue = Value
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

#Region "Methodos"

    Public Function GetParameterValue() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsTravelAgyParameter As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@TravelAgencyBranchId", DbType.Int32, m_TravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@ParameterId", DbType.Int32, m_ParameterId, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_getAgyBranchParameterValue"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset



        If objDatabase.ExecuteSP(objParameters) Then
            dsTravelAgyParameter = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsTravelAgyParameter) Then
            If dsTravelAgyParameter.Tables(0).Rows.Count <> 0 Then
                objRow = dsTravelAgyParameter.Tables(0).Rows.Item(0)
                If Not objRow.Item("NumericValue") Is DBNull.Value Then
                    m_numericValue = objRow.Item("NumericValue")
                End If
                If Not objRow.Item("StringValue") Is DBNull.Value Then
                    m_stringValue = objRow.Item("StringValue")
                End If
                If Not objRow.Item("DateValue") Is DBNull.Value Then
                    m_dateValue = objRow.Item("DateValue")
                End If
                If Not objRow.Item("booleanValue") Is DBNull.Value Then
                    m_booleanValue = objRow.Item("booleanValue")
                End If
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

#End Region

End Class
