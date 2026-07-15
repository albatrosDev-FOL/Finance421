Imports System.Data.SqlClient

Namespace BusinessUnit


    Public Class clsBusinessUnit

#Region "Variables"
        Private mintID As Integer
        Private mstrCode As String
        Private mstrName As String
        Private mdsTravelAgencyBranches As DataTable
        Private mdsCostCenter As DataTable
        Private mdsTravelAgencyBranches1 As DataTable
        Private mdsCostCenter1 As DataTable
        Private mstrUdlFileName As String
        Private mstrUsuario As String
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

        Public Property Usuario() As String
            Get
                Return mstrUsuario
            End Get
            Set(ByVal Value As String)
                mstrUsuario = Value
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

        Public Property Name() As String
            Get
                Return mstrName
            End Get
            Set(ByVal Value As String)
                mstrName = Value
            End Set
        End Property

        Public Property TravelAgencyBranches() As DataTable
            Get
                Return mdsTravelAgencyBranches
            End Get
            Set(ByVal Value As DataTable)
                mdsTravelAgencyBranches = Value
            End Set
        End Property

        Public Property TravelAgencyBranches1() As DataTable
            Get
                Return mdsTravelAgencyBranches1
            End Get
            Set(ByVal Value As DataTable)
                mdsTravelAgencyBranches1 = Value
            End Set
        End Property

        Public Property CostCenter() As DataTable
            Get
                Return mdsCostCenter
            End Get
            Set(ByVal Value As DataTable)
                mdsCostCenter = Value
            End Set
        End Property

        Public Property CostCenter1() As DataTable
            Get
                Return mdsCostCenter1
            End Get
            Set(ByVal Value As DataTable)
                mdsCostCenter1 = Value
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

        Public Function ListAll() As DataSet

            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection

            'AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
            'AddParameter("@strCode", DbType.String, mstrCode, ParameterDirection.Input)
            'AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "sp_ListBusinessUnitAll"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then
                Return objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If

        End Function


        Public Function List() As DataSet

            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection

            'AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
            'AddParameter("@strCode", DbType.String, mstrCode, ParameterDirection.Input)
            'AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "sp_ListBusinessUnit"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then
                Return objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If

        End Function

        Public Function Load() As Boolean

            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsBusinessUnit As DataSet
            Dim objRow As DataRow

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection

            AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "sp_LoadBusinessUnit"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then
                dsBusinessUnit = objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                Return False
            End If

            If Not IsNothing(dsBusinessUnit) Then
                If dsBusinessUnit.Tables(0).Rows.Count <> 0 Then
                    objRow = dsBusinessUnit.Tables(0).Rows.Item(0)
                    Me.ID = objRow.Item("ID")
                    Me.Code = objRow.Item("Code")
                    Me.Name = objRow.Item("UnitName")
                End If
                Me.TravelAgencyBranches = dsBusinessUnit.Tables(1)
                Me.CostCenter = dsBusinessUnit.Tables(3)
                Me.CostCenter1 = dsBusinessUnit.Tables(4)
                Me.TravelAgencyBranches1 = dsBusinessUnit.Tables(2)
                Return True
            Else
                Return False
            End If


        End Function

        Public Function Save() As Boolean

            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If
            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = Me.UdlFileName

            Dim dataA As SqlClient.SqlDataAdapter
            Dim dataA1 As SqlClient.SqlDataAdapter
            Dim objCommInsert As New SqlClient.SqlCommand
            Dim objCommInsert1 As New SqlClient.SqlCommand
            Dim objCommUpdate As New SqlClient.SqlCommand
            Dim objCommUpdate1 As New SqlClient.SqlCommand
            'Dim param As SqlParameter
            Dim myTrans As SqlTransaction
            Dim conString As String = objDatabase.ConnectionString()
            Dim con As New SqlConnection(conString)
            dataA = New SqlClient.SqlDataAdapter
            dataA1 = New SqlClient.SqlDataAdapter


            '----------------------------------------
            Dim objCommBU As New SqlClient.SqlCommand
            objCommBU.Connection = con
            objCommBU.CommandType = CommandType.StoredProcedure
            objCommBU.CommandText = "sp_SaveBusinessUnit"

            Dim param As SqlParameter
            param = New SqlParameter("@intID", mintID)
            param.DbType = DbType.Int32
            param.Direction = ParameterDirection.InputOutput
            objCommBU.Parameters.Add(param)

            Dim param1 As SqlParameter
            param1 = New SqlParameter("@strCode", mstrCode)
            param1.DbType = DbType.String
            param1.Direction = ParameterDirection.Input
            objCommBU.Parameters.Add(param1)

            Dim param2 As SqlParameter
            param2 = New SqlParameter("@strName", mstrName)
            param2.DbType = DbType.String
            param2.Direction = ParameterDirection.Input
            objCommBU.Parameters.Add(param2)

            Dim param3 As SqlParameter
            param3 = New SqlParameter("@strUser", mstrUsuario)
            param3.DbType = DbType.String
            param3.Direction = ParameterDirection.Input
            objCommBU.Parameters.Add(param3)

            '--------------
            '' INSERT
            objCommInsert.Connection = con
            objCommInsert.CommandType = CommandType.StoredProcedure
            objCommInsert.CommandText = "sp_InsertBusinessUnitBranch"
            dataA.InsertCommand = objCommInsert
            dataA.InsertCommand.Parameters.Add("@TravelAgencyBranchesId", System.Data.SqlDbType.Int, 4, "TravelAgencyBranchesId")

            objCommInsert1.Connection = con
            objCommInsert1.CommandType = CommandType.StoredProcedure
            objCommInsert1.CommandText = "sp_InsertBusinessUnitCostCenter"
            dataA1.InsertCommand = objCommInsert
            dataA1.InsertCommand.Parameters.Add("@CostCenterID", System.Data.SqlDbType.Int, 4, "CostCenterID")

            ' --- update 
            objCommUpdate.Connection = con
            objCommUpdate.CommandType = CommandType.StoredProcedure
            objCommUpdate.CommandText = "sp_InsertBusinessUnitBranch"
            dataA.UpdateCommand = objCommUpdate
            dataA.UpdateCommand.Parameters.Add("@TravelAgencyBranchesId", System.Data.SqlDbType.Int, 4, "TravelAgencyBranchesId")

            objCommUpdate1.Connection = con
            objCommUpdate1.CommandType = CommandType.StoredProcedure
            objCommUpdate1.CommandText = "sp_InsertBusinessUnitCostCenter"
            dataA1.UpdateCommand = objCommUpdate1
            dataA1.UpdateCommand.Parameters.Add("@CostCenterID", System.Data.SqlDbType.Int, 4, "CostCenterID")


            Dim paramB As SqlParameter
            paramB = New SqlParameter("@BusinessUnitId", DbType.Int32)
            paramB.Size = 4
            paramB.Direction = ParameterDirection.Input
            paramB.SourceColumn = "BusinessUnitId"

            Dim paramC As SqlParameter
            paramC = New SqlParameter("@BusinessUnitId", DbType.Int32)
            paramC.Size = 4
            paramC.Direction = ParameterDirection.Input
            paramC.SourceColumn = "BusinessUnitId"


            Dim paramB1 As SqlParameter
            paramB1 = New SqlParameter("@BusinessUnitId", DbType.Int32)
            paramB1.Size = 4
            paramB1.Direction = ParameterDirection.Input
            paramB1.SourceColumn = "BusinessUnitId"

            Dim paramC1 As SqlParameter
            paramC1 = New SqlParameter("@BusinessUnitId", DbType.Int32)
            paramC1.Size = 4
            paramC1.Direction = ParameterDirection.Input
            paramC1.SourceColumn = "BusinessUnitId"


            con.Open()
            myTrans = con.BeginTransaction()
            objCommBU.Transaction = myTrans
            dataA.InsertCommand.Transaction = myTrans
            dataA1.InsertCommand.Transaction = myTrans
            dataA.UpdateCommand.Transaction = myTrans
            dataA1.UpdateCommand.Transaction = myTrans

            Dim row As DataRow

            Try

                objCommBU.ExecuteNonQuery()
                Me.mintID = objCommBU.Parameters.Item(0).Value

                For Each row In Me.mdsTravelAgencyBranches.Rows
                    row.Item("BusinessUnitId") = Me.mintID
                Next

                For Each row In Me.mdsCostCenter.Rows
                    row.Item("BusinessUnitId") = Me.mintID
                Next

                dataA.InsertCommand.Parameters.Add(paramB)
                dataA1.InsertCommand.Parameters.Add(paramC)
                dataA.UpdateCommand.Parameters.Add(paramB1)
                dataA1.UpdateCommand.Parameters.Add(paramC1)

                dataA.Update(Me.mdsTravelAgencyBranches)
                dataA1.Update(Me.mdsCostCenter)
                myTrans.Commit()
                Return True

            Catch ex As Exception

                myTrans.Rollback()
                MsgBox(ex.Message)
                Return False

            Finally

                con.Close()

            End Try

            dataA = Nothing
            dataA1 = Nothing
            objDatabase = Nothing

        End Function

        Public Function Delete() As Boolean

            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If
            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = Me.UdlFileName

            Dim conString As String = objDatabase.ConnectionString()
            Dim con As New SqlConnection(conString)
            Dim myTrans As SqlTransaction

            Dim objCommBU As New SqlClient.SqlCommand
            objCommBU.Connection = con
            objCommBU.CommandType = CommandType.StoredProcedure
            objCommBU.CommandText = "sp_DeleteBusinessUnit"

            Dim param As SqlParameter
            param = New SqlParameter("@intID", mintID)
            param.DbType = DbType.Int32
            param.Direction = ParameterDirection.Input
            objCommBU.Parameters.Add(param)

            Dim param1 As SqlParameter
            param1 = New SqlParameter("@resul", False)
            param1.DbType = DbType.Boolean
            param1.Direction = ParameterDirection.InputOutput
            objCommBU.Parameters.Add(param1)

            Dim param3 As SqlParameter
            param3 = New SqlParameter("@strUser", mstrUsuario)
            param3.DbType = DbType.String
            param3.Direction = ParameterDirection.Input
            objCommBU.Parameters.Add(param3)

            con.Open()
            myTrans = con.BeginTransaction()
            objCommBU.Transaction = myTrans

            Try

                objCommBU.ExecuteNonQuery()
                myTrans.Commit()
                If objCommBU.Parameters.Item(1).Value = True Then
                    Return True
                Else
                    Return False
                End If

            Catch ex As Exception

                myTrans.Rollback()
                MsgBox(ex.Message)
                Return False

            Finally

                con.Close()

            End Try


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

End Namespace