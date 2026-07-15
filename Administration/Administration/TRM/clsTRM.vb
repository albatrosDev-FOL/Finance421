Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class clsTRM
        Public LocalCoinIATACode As String
        Public TRM As Decimal
        Public CoinIATACode As String
        Public TRMDAte As Date
        Public FinalTRMDate As Date
        Public UdlFileName As String
        Public oParams As Collection
        Public TravelAgencyBranchId As Integer
        Dim objParameter As SqlClient.SqlParameter

        'LOADTRM
        Public Function LOADTRM()
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim objAuditoria As LogAuditoria.clsLog
            Dim objParameter As SqlClient.SqlParameter
            Const NEWTRM As Integer = 166

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            oParams = New Collection

            AddTxParameterSptx("@trmDate", SqlDbType.DateTime, Me.TRMDAte, 9, ParameterDirection.Input)
            AddTxParameterSptx("@intTravelAgencyBranchID", SqlDbType.Int, Me.TravelAgencyBranchId, 4, ParameterDirection.Input)
            AddTxParameterSptx("@CoinIATACode", SqlDbType.VarChar, Me.CoinIATACode, 4, ParameterDirection.Input)
            AddTxParameterSptx("@TRMVALUE", SqlDbType.VarChar, 0, 4, ParameterDirection.ReturnValue)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "SP_LOADTRM"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            If objDatabase.ExecuteSP(oParams) Then
                Return True
            Else
                objDatabase = Nothing
                Return False
            End If

        End Function

        Public Function Save(ByVal strUsuario As String) As Boolean
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim objAuditoria As LogAuditoria.clsLog
            Dim objParameter As SqlClient.SqlParameter
            Const NEWTRM As Integer = 166
            Const OLDTRM As Integer = 204

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            oParams = New Collection

            AddTxParameterSptx("@InitialTRMDATE", SqlDbType.DateTime, Me.TRMDAte, 9, ParameterDirection.Input)
            AddTxParameterSptx("@FinalTRMDATE", SqlDbType.DateTime, Me.FinalTRMDate, 9, ParameterDirection.Input)
            AddTxParameterSptx("@intTravelAgencyBranchID", SqlDbType.Int, Me.TravelAgencyBranchId, 4, ParameterDirection.Input)
            AddTxParameterSptx("@CoinIATACode", SqlDbType.VarChar, Me.CoinIATACode, 4, ParameterDirection.Input)
            AddTxParameterSpDec("@TRMValue", SqlDbType.Decimal, 9, Me.TRM, CType(18, Byte), CType(4, Byte)) 'Mod. 01032006
            AddTxParameterSptx("@Respuesta", SqlDbType.VarChar, "", 2, ParameterDirection.Output)


            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "sp_SaveTRM"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            If objDatabase.ExecuteSP(oParams) Then
                objParameter = oParams.Item(6)
                Dim mstrRespuesta As String
                mstrRespuesta = objParameter.Value

                If mstrRespuesta = "SI" Then
                    objAuditoria = New LogAuditoria.clsLog
                    objAuditoria.DocumentValue = Me.TRMDAte & "-" & Me.FinalTRMDate & "-" & Me.TRM
                    objAuditoria.TypeCode = OLDTRM
                    objAuditoria.User = strUsuario
                Else
                    objAuditoria = New LogAuditoria.clsLog
                    objAuditoria.DocumentValue = Me.TRMDAte & "-" & Me.FinalTRMDate & "-" & Me.TRM
                    objAuditoria.TypeCode = NEWTRM
                    objAuditoria.User = strUsuario
                End If


                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.Save()
                objAuditoria = Nothing
                Return True
            Else
                objDatabase = Nothing
                Return False
            End If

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

        Public Function Load() As Date

        End Function

    End Class
End Namespace

