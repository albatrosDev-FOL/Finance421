Imports DB_Component_V2

Public Class DataQualityBD

#Region "Variables"
    Private _con As SqlClient.SqlConnection
    Private Shared sqlComm As SqlClient.SqlCommand
    Private Shared dr As SqlClient.SqlDataReader
    Private Shared dt As DataTable
    Private Shared objEncriop As Integra_Base.Integra_Base.Encriptar = New Integra_Base.Integra_Base.Encriptar()
#End Region

    Public Shared Function DataQuality(ByVal fCorte As Date, ByVal user As String) As DataTable
        Using _con As New SqlClient.SqlConnection(objEncriop.DesEncriptarCadena(System.Configuration.ConfigurationManager.AppSettings("ConexBOS")))
            sqlComm = New SqlClient.SqlCommand("sp_DataQuality", _con)
            sqlComm.CommandTimeout = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings("TimeOut"))
            'sqlComm = New SqlClient.SqlCommand("Testdataquality", _con) 'Comentar esta linea para produccion *******************************************
            sqlComm.CommandType = CommandType.StoredProcedure
            sqlComm.Parameters.AddWithValue("@Fecha", fCorte)
            sqlComm.Parameters.AddWithValue("@strUser", user)
            _con.Open()
            dr = sqlComm.ExecuteReader()
            dt = New DataTable
            dt.Load(dr)
            Return dt
        End Using
    End Function

End Class
