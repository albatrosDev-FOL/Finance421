Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class clsTASetup

        Public UdlFileName As String
        Public oParams As Collection
        Public TravelAgencyBranchId As Integer
        Dim objParameter As SqlClient.SqlParameter

        Public Function Save(ByVal Sucursal As String, ByVal Status As String) As Boolean
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection

            AddParameterSp("@BRANCH", SqlDbType.Int, Sucursal)
            AddParameterSp("@STATUS", SqlDbType.VarChar, Status)
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "SP_SaveTA"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If objDatabase.ExecuteSP(oParams) Then
                Return True
            Else
                objDatabase = Nothing
                Return False
            End If

        End Function

        Private Function AddParameterSp(ByVal Name As String, ByVal Type As System.Data.SqlDbType, _
                               ByVal Value As Object)

            Dim oParam As New SqlClient.SqlParameter(Name, Type)
            oParam.Value = Value
            oParams.Add(oParam)
        End Function

    End Class
End Namespace

