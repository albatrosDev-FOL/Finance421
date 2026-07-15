
Imports DB_Component_V2
Imports CRYPTO = System.Security.Cryptography
Imports System.Text
Imports LogAuditoria
Imports System.Globalization

Public Class clsAgency

#Region "Variables"

    Public officeId As String
    Public nit As String
    Public gstrBackOfficeUDLName As String = "BackOffice.udl" 'Guarda el UDL de conexión a la base de datos de backoffice
    Public mstrUDLFile As String = "AutConnection.udl"
    Public gstrDBName As String ' Nombre de la Base de Datos
    Public gstrDBServerName As String ' Nombre del servidor
    Public gstrDBUser As String ' Usuario del UDL
    Public gstrDBPassword As String ' Password del UDL
    Public DateSupport As String 'Fecha de Soporte
    Public DateValidity As String 'Fecha de Validación
    Public DaysValidation As String 'Dias de validación
    Public DateUpdateWebService As String 'Actualización 
    Public DateBloc As String 'Fecha de bloqueo
    Private oParams As Collection
    Private oParam As SqlClient.SqlParameter

#End Region

#Region "Properties"

    Public Property Office_Id() As String
        Get
            Return officeId
        End Get
        Set(ByVal Value As String)
            officeId = Value
        End Set
    End Property

    Public Property Nit_() As String
        Get
            Return nit
        End Get
        Set(ByVal Value As String)
            nit = Value
        End Set
    End Property
#End Region


#Region "Methods"
    ''' <summary>
    ''' Descripción:  Consulta el OfficeID y Nit de la agencia
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetAgency() As clsAgency
        Dim objAuthetication As New clsAuthentication
        Dim objPermission As New clsPermission
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsConnection
        Dim oDbOperation As New DataBaseCompV2.clsDbOperation
        Dim dsInfo As DataSet
        Dim Agency As New clsAgency

        Try
            oDbOperation.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            oDbOperation.SPName = "SP_GETOFFICEID"
            oDbOperation.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If oDbOperation.ExecuteSP() Then
                dsInfo = oDbOperation.Dataset
                oDbOperation = Nothing
                If dsInfo.Tables.Count > 0 Then
                    If dsInfo.Tables(0).Rows.Count <> 0 Then
                        Agency.Nit_ = dsInfo.Tables(0).Rows(0).Item(0).ToString()
                        Agency.Office_Id = dsInfo.Tables(0).Rows(1).Item(0).ToString()
                    End If
                End If
            End If
            Return Agency
        Catch ex As Exception
            Return Agency
            MsgBox(ex.Message)
        End Try
    End Function
    ''' <summary>
    ''' Descripción:  Valida la fecha de soporte contra los días de validación. Si el campo Fud no es null o "" indica que ya se envio correo
    ''' </summary>
    ''' <param name="sentmail">Indica si se debe enviar mensaje al comercial</param>
    ''' <param name="viewmessaje">Indica si se debe mostrar mensaje al usuario de Finance</param>
    ''' <param name="generate">Indica si permite generar facturas</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetDateSupport(ByRef sentmail As Boolean, ByRef viewmessaje As Boolean, ByRef nogenerate As Boolean) As Boolean


        Dim odb As New DB_Component_V2.DataBaseCompV2.clsConnection
        Dim oDbOperation As New DataBaseCompV2.clsDbOperation
        Dim dsInfo As DataSet
        Dim Agency As New clsAgency
        Dim dDateSupport As Date = Date.Now
        Dim rta As Boolean = False
        Dim difDays As Long = 0
        Dim validate As Boolean = False
        Dim dec As New Integra_Base.Integra_Base.Encriptar
        Dim MyCultureInfo As CultureInfo = New CultureInfo("en-US")
        Dim daysMessage As Integer = 0
        Dim KeyDv As String = System.Configuration.ConfigurationManager.AppSettings("ReportD")

        If (String.IsNullOrEmpty(KeyDv)) Then
            daysMessage = 5
        Else
            daysMessage = Convert.ToInt32(KeyDv)
        End If


        Try
            oDbOperation.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & mstrUDLFile
            oDbOperation.SPName = "SP_GETAPPLICATION"
            oDbOperation.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If oDbOperation.ExecuteSP() Then

                dsInfo = oDbOperation.Dataset
                oDbOperation = Nothing
                If dsInfo.Tables.Count > 0 And dsInfo.Tables(0).Rows.Count > 0 Then

                    'Si Fud es nullo indica que no se ha enviado correo al comercial informando que está proximo a vencer el soporte
                    If (IsDBNull(dsInfo.Tables(0).Rows(0)("Fud")) And
                        Not IsDBNull(dsInfo.Tables(0).Rows(0)("Svd")) And
                        Not IsDBNull(dsInfo.Tables(0).Rows(0)("Dv"))) Then

                        'Si este campo es vacio se debe enviar correo avizando al 
                        sentmail = True
                        DateSupport = dec.DesEncriptarCadena(dsInfo.Tables(0).Rows(0)("Svd").ToString())
                        DaysValidation = dec.DesEncriptarCadena(dsInfo.Tables(0).Rows(0)("Dv").ToString())
                        difDays = DateDiff(DateInterval.Day, Date.Now, Date.Parse(DateSupport, MyCultureInfo))

                        'Esta validacion indica que se encuentra en la fecha de validacion de soporte
                        If (difDays <= Int(DaysValidation)) Then

                            'En caso que la fecha de soporte sea menor a la fecha actual indica que ya no debe dejar facturar
                            If (difDays < 0) Then
                                nogenerate = True
                            Else
                                'Validar si se debe mostrar mensaje al usuario:  Esto se da cuando no hay datos en el campo Fm
                                'o cuando la diferencia entre la fecha actual y utlima 
                                If (IsDBNull(dsInfo.Tables(0).Rows(0)("Fm"))) Then
                                    viewmessaje = True
                                ElseIf (String.IsNullOrEmpty(dsInfo.Tables(0).Rows(0)("Fm"))) Then
                                    viewmessaje = True
                                Else
                                    If (DateDiff(DateInterval.Day, Date.Parse(dsInfo.Tables(0).Rows(0)("Fm")), Date.Now) >= KeyDv) Then
                                        viewmessaje = True
                                    End If
                                End If
                            End If

                            Return True
                        End If

                        'Este es el caso que ya envio correo al comercial Fud
                    ElseIf (Not IsDBNull(dsInfo.Tables(0).Rows(0)("Fud")) And
                    Not IsDBNull(dsInfo.Tables(0).Rows(0)("Svd")) And
                    Not IsDBNull(dsInfo.Tables(0).Rows(0)("Dv"))) Then

                        If (String.IsNullOrEmpty(dsInfo.Tables(0).Rows(0)("Fud"))) Then
                            sentmail = True
                        End If

                        DateSupport = dec.DesEncriptarCadena(dsInfo.Tables(0).Rows(0)("Svd").ToString())
                        DaysValidation = dec.DesEncriptarCadena(dsInfo.Tables(0).Rows(0)("Dv").ToString())
                        difDays = DateDiff(DateInterval.Day, Date.Now, Date.Parse(DateSupport, MyCultureInfo))


                        'Esta validacion indica que se encuentra en la fecha de validacion de soporte
                        If (difDays <= Int(DaysValidation)) Then
                            'En caso que la fecha de soporte sea menor a la fecha actual indica que ya no debe dejar facturar
                            If (difDays < 0) Then
                                nogenerate = True
                            End If

                            'Validar si se debe mostrar mensaje al usuario:  Esto se da cuando no hay datos en el campo Fm
                            'o cuando la diferencia entre la fecha actual y utlima 
                            If (IsDBNull(dsInfo.Tables(0).Rows(0)("Fm"))) Then
                                viewmessaje = True
                            ElseIf (String.IsNullOrEmpty(dsInfo.Tables(0).Rows(0)("Fm"))) Then
                                viewmessaje = True
                            Else
                                If (DateDiff(DateInterval.Day, Date.Parse(dsInfo.Tables(0).Rows(0)("Fm")), Date.Now) >= KeyDv) Then
                                    viewmessaje = True
                                End If
                            End If
                            Return True
                        End If


                    End If

                End If

            End If
            Return rta
        Catch ex As Exception
            Return rta
            MsgBox(ex.Message)
        End Try
    End Function

    ''' <summary>
    ''' Descripción:  Valida la fecha de bloqueo contra la fecha actual.  Si el campo Fb no el null o "" no envia más correos
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetDateLimit(ByRef sentinfo As Boolean) As Boolean
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsConnection
        Dim oDbOperation As New DataBaseCompV2.clsDbOperation
        Dim dsInfo As DataSet
        Dim Agency As New clsAgency
        Dim dDateLimit As Date = Date.Now
        Dim rta As Boolean = False
        Dim difDays As Long = 0
        Dim validate As Boolean = False
        Dim dec As New Integra_Base.Integra_Base.Encriptar
        Dim MyCultureInfo As CultureInfo = New CultureInfo("en-US")
        Try
            oDbOperation.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & mstrUDLFile
            oDbOperation.SPName = "SP_GETAPPLICATION"
            oDbOperation.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If oDbOperation.ExecuteSP() Then
                dsInfo = oDbOperation.Dataset
                oDbOperation = Nothing
                If dsInfo.Tables.Count > 0 Then
                    If dsInfo.Tables(0).Rows.Count <> 0 Then

                        If (IsDBNull(dsInfo.Tables(0).Rows(0)("Fb")) And
                           Not IsDBNull(dsInfo.Tables(0).Rows(0)("Vvd"))) Then
                            sentinfo = True
                            DateValidity = dec.DesEncriptarCadena(dsInfo.Tables(0).Rows(0)("Vvd").ToString())
                            difDays = DateDiff(DateInterval.Day, Date.Now, Date.Parse(DateValidity, MyCultureInfo))
                            If (difDays < 0) Then
                                Return True
                            End If

                        ElseIf (Not IsDBNull(dsInfo.Tables(0).Rows(0)("Fb")) And
                        Not IsDBNull(dsInfo.Tables(0).Rows(0)("Vvd"))) Then
                            If (String.IsNullOrEmpty(dsInfo.Tables(0).Rows(0)("Fud"))) Then
                                sentinfo = True
                            End If

                            DateValidity = dec.DesEncriptarCadena(dsInfo.Tables(0).Rows(0)("Vvd").ToString())
                            difDays = DateDiff(DateInterval.Day, Date.Now, Date.Parse(DateValidity, MyCultureInfo))
                            If (difDays <= 0) Then
                                Return True
                            End If

                        End If

                    End If
                End If
            End If

            Return rta
        Catch ex As Exception
            Return rta
            MsgBox(ex.Message)
        End Try
    End Function
    ''' <summary>
    ''' Descripción:  Esta función valida si ya se actualizaron en Finance los campos fechas de validación
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function ValidWebService() As Boolean
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsConnection
        Dim oDbOperation As New DataBaseCompV2.clsDbOperation
        Dim dsInfo As DataSet
        Dim rta As Boolean = False
        Try
            oDbOperation.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & mstrUDLFile
            oDbOperation.SPName = "SP_GETAPPLICATION"
            oDbOperation.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If oDbOperation.ExecuteSP() Then
                dsInfo = oDbOperation.Dataset
                oDbOperation = Nothing
                If dsInfo.Tables.Count > 0 Then
                    If dsInfo.Tables(0).Rows.Count <> 0 Then
                        If (IsDBNull(dsInfo.Tables(0).Rows(0)("Dv")) Or
                            IsDBNull(dsInfo.Tables(0).Rows(0)("Svd")) Or
                            IsDBNull(dsInfo.Tables(0).Rows(0)("Vvd"))) Then
                            Return True
                        Else
                            If (String.IsNullOrEmpty(dsInfo.Tables(0).Rows(0)("Dv")) Or
                            String.IsNullOrEmpty(dsInfo.Tables(0).Rows(0)("Svd")) Or
                            String.IsNullOrEmpty(dsInfo.Tables(0).Rows(0)("Vvd"))) Then
                                Return True
                            End If
                            Return False
                        End If
                    End If
                End If
            End If

            Return rta
        Catch ex As Exception
            Return rta
            MsgBox(ex.Message)
        End Try
    End Function

    Public Sub UpdateDate(ByVal svd As String, ByVal vvd As String, ByVal dv As String)
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        Dim enc As New Integra_Base.Integra_Base.Encriptar
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFile
        oParams = New Collection
        AddParameter("@svd", DbType.String, svd, ParameterDirection.Input)
        AddParameter("@vvd", DbType.String, vvd, ParameterDirection.Input)
        AddParameter("@dv", DbType.String, dv, ParameterDirection.Input)
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        oDatabase.SPName = "sp_UpdateAutApplication"
        oDatabase.ExecuteSP(oParams)
        oDatabase = Nothing

    End Sub
    ''' <summary>
    ''' Descripción: Esta función actualiza el campo Fud que indica que ya se valido la fecha de soporte y se envio correo
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub UpdateDateS()
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        Dim enc As New Integra_Base.Integra_Base.Encriptar
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFile
        oParams = New Collection
        AddParameter("@Fud", DbType.String, enc.EncriptarCadena(Date.Now.ToString()), ParameterDirection.Input)
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        oDatabase.SPName = "sp_UpdateAutApplicationS"
        oDatabase.ExecuteSP(oParams)
        oDatabase = Nothing

    End Sub

    ''' <summary>
    ''' Descripción:  Esta función actuliza el campo Fb que indica que ya se valido la fecha de bloqueo y ya se envio correo
    ''' </summary>
    ''' <remarks></remarks>

    Public Sub UpdateDateB()
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        Dim enc As New Integra_Base.Integra_Base.Encriptar
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFile
        oParams = New Collection
        AddParameter("@Fb", DbType.String, enc.EncriptarCadena(Date.Now.ToString()), ParameterDirection.Input)
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        oDatabase.SPName = "sp_UpdateAutApplicationB"
        oDatabase.ExecuteSP(oParams)
        oDatabase = Nothing

    End Sub

    ''' <summary>
    ''' Descripción: Esta función actualiza el campo Fud que indica que ya se valido la fecha de soporte y se envio correo
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub UpdateDateM()
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        Dim enc As New Integra_Base.Integra_Base.Encriptar
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFile
        oParams = New Collection
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        oDatabase.SPName = "sp_UpdateAutApplicationM"
        oDatabase.ExecuteSP(oParams)
        oDatabase = Nothing

    End Sub


    ''' <summary>
    ''' Descripción: Actualiza a null AITM
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub UpdateDateN()
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        Dim enc As New Integra_Base.Integra_Base.Encriptar
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFile
        oParams = New Collection
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        oDatabase.SPName = "sp_UpdateAutApplicationN"
        oDatabase.ExecuteSP(oParams)
        oDatabase = Nothing

    End Sub





    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        oParam = New SqlClient.SqlParameter
        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        oParams.Add(oParam)
    End Function


#End Region

End Class
