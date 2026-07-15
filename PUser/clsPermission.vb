Imports DB_Component_V2
Public Class clsPermission
    'Autor:             Ing. OSCAR JAVIER HERNANDEZ
    'Empresa:           Amadeus Colombia
    'Fecha Creacion:    29/01/2004
    'Proposito:         Carga coleccion de permisos de usuario, Carga Agencias
    'Modificado por:    
    'Fecha Modificado:   07/04/2004
    Private mstrlogin As String
    Private mcolPermission As New Collection
    Private oParams As Collection
    Private mstrUDLFile As String
    Private mStrDbError As String
    Private mIntApplicationCode As String
    Private mstrApplicationName As String
    Private mcolTravelAgencyBranches As Collection

    Public Structure stTab
        Public Id As Integer
        Public Name As String
    End Structure

    Public Sub Load()
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        Dim dsPermission As Data.DataSet
        Dim oRow As DataRow
        Dim i As Integer
        Dim OMItem As clsUser.stPermission
        Dim oTABs As stTab

        Try
            oParams = New Collection
            oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFile
            AddParameter("@LOGIN", DbType.String, mstrlogin, ParameterDirection.Input)
            AddParameter("@APPNAME", DbType.String, mstrApplicationName, ParameterDirection.Input)
            oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            oDatabase.SPName = "SP_LIST_PERMISSION"
            If oDatabase.ExecuteSP(oParams) Then
                dsPermission = oDatabase.Dataset
                If Not IsNothing(dsPermission) Then
                    If dsPermission.Tables(0).Rows.Count <> 0 Then
                        For i = 0 To dsPermission.Tables(0).Rows.Count - 1
                            OMItem = New clsUser.stPermission
                            oRow = dsPermission.Tables(0).Rows.Item(i)
                            OMItem.Code = oRow.Item("CodeOpM")
                            OMItem.Name = oRow.Item("name")
                            OMItem.MAlias = oRow.Item("alias")
                            mcolPermission.Add(OMItem, OMItem.MAlias)
                        Next
                    End If
                    mcolTravelAgencyBranches = New Collection
                    For i = 0 To dsPermission.Tables(1).Rows.Count - 1
                        oTABs = New stTab

                        oRow = dsPermission.Tables(1).Rows.Item(i)
                        oTABs.Id = oRow.Item("TravelAgencyBranchId")
                        oTABs.Name = oRow.Item("Name")
                        mcolTravelAgencyBranches.Add(oTABs)
                    Next

                    If dsPermission.Tables.Count > 2 Then
                        If dsPermission.Tables(2).Rows.Count > 0 Then
                            oRow = dsPermission.Tables(2).Rows.Item(0)
                            If Not IsDBNull(oRow.Item("APPLICATIONCODE")) Then ApplicationCode = oRow.Item("APPLICATIONCODE")
                        End If
                    End If
                End If
            Else
                mStrDbError = oDatabase.ErrorDescription
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Public Function DifF(ByVal df As String) As Boolean
        Dim dfE As New Integra_Base.Integra_Base.Encriptar()

        If df = "1/1/1" Then
            Return False
        End If
        Dim dteF As Date = New Date(Convert.ToInt32(dfE.DesEncriptarCadena(df.Split("/")(2))), Convert.ToInt32(dfE.DesEncriptarCadena(df.Split("/")(1))), Convert.ToInt32(dfE.DesEncriptarCadena(df.Split("/")(0))))
        If DateDiff(DateInterval.Day, dteF, Now.Date) >= 0 Then
            Return False
        Else
            Return True
        End If
    End Function
    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam As New SqlClient.SqlParameter
        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        oParams.Add(oParam)
    End Function

    Public Property Permission() As Collection
        Get
            Return mcolPermission
        End Get
        Set(ByVal Value As Collection)
            mcolPermission = Value
        End Set
    End Property

    Public Property TravelAgencyBranches() As Collection
        Get
            Return mcolTravelAgencyBranches
        End Get
        Set(ByVal Value As Collection)
            mcolTravelAgencyBranches = Value
        End Set
    End Property

    Public Property Login() As String
        Get
            Return mstrlogin
        End Get
        Set(ByVal Value As String)
            mstrlogin = Value
        End Set
    End Property

    Public Property autUDLFileName() As String
        Get
            Return mstrUDLFile
        End Get
        Set(ByVal Value As String)
            mstrUDLFile = Value
        End Set
    End Property

    Public Property DBError() As String
        Get
            Return mStrDbError
        End Get
        Set(ByVal Value As String)
            mStrDbError = Value
        End Set
    End Property

    Public Property ApplicationCode() As Integer
        Get
            Return mIntApplicationCode
        End Get
        Set(ByVal Value As Integer)
            mIntApplicationCode = Value
        End Set
    End Property

    Public Property ApplicationName() As String
        Get
            Return mstrApplicationName
        End Get
        Set(ByVal Value As String)
            mstrApplicationName = Value
        End Set
    End Property

End Class
