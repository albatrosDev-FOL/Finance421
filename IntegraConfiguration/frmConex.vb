Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports System.Environment
Imports System.Management
Imports System.Text
Imports System.Data.Sql
Imports System.Security.Permissions
Imports Microsoft.Win32
Imports System.Security.AccessControl
Imports System.Windows.Forms
Imports System.Collections.Generic
Imports System.Collections
Imports System.ComponentModel.Component
Imports System.Xml.Linq
Imports Integra_Base
Imports System.Data.Odbc
Imports System.Xml
Imports System.Threading

Public Class frmConex

    Private _user As String
    Private _password As String
    Private _serverName As String
    Private url As String
    Private Scripts As String
    Private objDataSource As Object
    Private mintintentos As Integer = 1
    Private mintintentosCombo As Integer = 1
    Private tablaServidores As System.Data.DataTable
    Private servidores As SqlDataSourceEnumerator
    Private mintFirstTime As Integer
    Public Event Salir()
    Private mstrCadenaBOs As String
    Private mstrCadenaAut As String
    Private mstrArchivoConf As String
    Private minTipoConex As TipoConexEnum
    Private mstrRutaVersion1020 As String
    Private mstrReportD As String
    Private mstrLD As String
    Private mstrSD As String
    Private blnEncontroversion As Boolean

    Dim mlistaServidores As New ArrayList()

#Region " Enumeradores"


    Public Enum TipoConexEnum
        Cadena = 1
        Combo = 2
    End Enum
#End Region
    Public Property DataSource As Object
        Get
            Return objDataSource
        End Get
        Set(value As Object)
            objDataSource = value
            Me.cboServer.DataSource = objDataSource
        End Set
    End Property
    Public Property listaServidores As ArrayList
        Get
            Return mlistaServidores
        End Get
        Set(value As ArrayList)
            mlistaServidores = value
            Me.cboServer.DataSource = mlistaServidores
        End Set
    End Property


    Public Sub init(ByVal strUrl As String, ByVal strOrigenScripts As String)
        url = strUrl
        Scripts = strOrigenScripts
    End Sub

    Private Function LoadDataFromUDL(ByRef strConexBos As String, ByRef strConexAut As String, ByRef strArchivo As String) As Boolean
        Dim blnresult As Boolean
        Dim mstrRutaVersion1020ConfFile As String

        If 8 = IntPtr.Size And Not String.IsNullOrEmpty(Environment.GetEnvironmentVariable("PROCESSOR_ARCHITEW6432")) Then
            mstrRutaVersion1020ConfFile = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86).ToUpper & " \Amadeus\Finance 2.0\IntegraMenu.exe.config"
        Else
            mstrRutaVersion1020ConfFile = Environment.GetEnvironmentVariable("ProgramFiles") & " \Amadeus\Finance 2.0\IntegraMenu.exe.config"
        End If

        strArchivo = mstrRutaVersion1020
        Try
            If System.IO.File.Exists(mstrRutaVersion1020ConfFile) = True Then
                blnEncontroversion = True
                Dim WebConfig As XDocument = XDocument.Load(mstrRutaVersion1020ConfFile)
                WebConfig = XDocument.Parse(WebConfig.ToString())

                Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())

                Dim xelement As XElement = xelement.Load(mstrRutaVersion1020ConfFile)
                Dim appConfig As IEnumerable(Of XElement) = xelement.Elements()

                Dim objEncriop As New Integra_Base.Integra_Base.Encriptar
                For Each appset As XElement In xd.Descendants("configuration").Descendants("appSettings").Elements
                    Select Case appset.FirstAttribute.Value.ToString
                        Case "ConexBOS"
                            strConexBos = objEncriop.DesEncriptarCadena(appset.LastAttribute.Value)
                        Case "ConexAut"
                            strConexAut = objEncriop.DesEncriptarCadena(appset.LastAttribute.Value)
                        Case "UserID"
                            Me._user = objEncriop.DesEncriptarCadena(appset.LastAttribute.Value)
                        Case "PWD"
                            Me._password = objEncriop.DesEncriptarCadena(appset.LastAttribute.Value)
                        Case "DSN"
                            Me._serverName = objEncriop.DesEncriptarCadena(appset.LastAttribute.Value)
                        Case "ReportD"
                            Me.mstrReportD = appset.LastAttribute.Value
                        Case "LD"
                            Me.mstrLD = appset.LastAttribute.Value
                        Case "SD"
                            Me.mstrSD = appset.LastAttribute.Value
                    End Select
                Next appset
                minTipoConex = TipoConexEnum.Cadena
                blnresult = True
            Else
                blnEncontroversion = False
                Me.mstrReportD = "5"
                Me.mstrLD = "BIN"
                Me.mstrSD = "BIN"
                blnresult = False
                minTipoConex = TipoConexEnum.Combo
            End If
            Return blnresult
        Catch ex As Exception
            Return False
        End Try
    End Function
    Private Function ValidarConex(ByVal blnEnblanco As Boolean) As Boolean
        Dim blnResult As Boolean
        Dim cnn As New System.Data.SqlClient.SqlConnection("Server=" & Me._serverName & "; " & "Initial Catalog=backoffice;User ID=" & Convert.ToString(Me._user) & "; PWD=" & Convert.ToString(IIf(blnEnblanco, "", Me._password)))
        Try
            cnn.Open()
            blnResult = True
        Catch ex As Exception
            blnResult = False
        Finally
            cnn = Nothing
        End Try
        Return blnResult
    End Function
    Private Sub Conex_Salir()
        RaiseEvent Salir()
    End Sub

    Private Sub btnCrear_Click(sender As System.Object, e As System.EventArgs) Handles btnCrear.Click
        Me.Cursor = Cursors.WaitCursor
        Try
            If [String].IsNullOrEmpty(Me.cboServer.Text) Then
                Me.errSQL.SetError(Me.cboServer, "Es Requerido")
                Exit Sub
            Else
                Me.errSQL.SetError(Me.cboServer, "")
            End If
            If String.IsNullOrEmpty(Me.txtUser.Text) Then
                Me.errSQL.SetError(Me.txtUser, "Es Requerido")
                Exit Sub
            Else
                Me.errSQL.SetError(Me.txtUser, "")
            End If
            If chkEnblanco.CheckState = CheckState.Unchecked Then
                If [String].IsNullOrEmpty(Me.txtPwd.Text) Then
                    Me.errSQL.SetError(Me.txtPwd, "Es Requerido")
                    Exit Sub
                Else
                    Me.errSQL.SetError(Me.txtPwd, "")
                End If
            End If

            Me.pgbAct.Value += 1

            Me._user = Me.txtUser.Text
            Me.pgbAct.Value += 1
            Me._password = Me.txtPwd.Text()
            Me.pgbAct.Value += 1
            Try
                Me._serverName = Me.cboServer.SelectedItem.ToString()
            Catch ex As Exception
                Me._serverName = Me.cboServer.Text
            End Try

            Me.pgbAct.Value += 1

            mstrCadenaBOs = "Data Source=" & Me.cboServer.Text & ";Initial Catalog=backoffice;User ID=" & Me._user & ";PWD=" & Me._password & ";"
            mstrCadenaAut = "Data Source=" & Me.cboServer.Text & ";Initial Catalog=Autenticacion;User ID=" & Me._user & ";PWD=" & Me._password & ";"

            Dim blnEnblanco As Boolean
            If Me.chkEnblanco.Checked Then
                blnEnblanco = True
            Else
                blnEnblanco = False
            End If

            If (Not ValidarConex(blnEnblanco)) Then
                MsgBox("No se ha podido realizar la conexión a la Base de Datos de Finance, Por favor revise: " & vbNewLine & _
                     "Nombre del Servidor ó" & vbNewLine & _
                     "Nombre de la Instancia ó" & vbNewLine & _
                     "Usuario ó" & vbNewLine & _
                     "Password e intente de nuevo")
                mintintentosCombo += 1
                Me.pgbAct.Value = 0
                If mintintentosCombo = 4 Then
                    MsgBox("Ha intentado realizar 3 veces la conexión a la Base de Datos de Finance sin exito, la aplicación se cerrará, comience de nuevo")
                    Application.Exit()
                End If
                Me.Cursor = Cursors.Default
            Else
                Dim WebConfig As XDocument = XDocument.Load(url)
                WebConfig = XDocument.Parse(WebConfig.ToString())
                Me.pgbAct.Value += 1
                Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())
                Me.pgbAct.Value += 1
                Dim xelement As XElement = xelement.Load(url)
                Dim appConfig As IEnumerable(Of XElement) = xelement.Elements()
                Me.pgbAct.Value += 1
                Dim objEncriop As New Integra_Base.Integra_Base.Encriptar
                For Each appset As XElement In xd.Descendants("configuration").Descendants("appSettings").Elements
                    Select Case appset.FirstAttribute.Value.ToString
                        Case "ConexBOS"
                            appset.LastAttribute.Value = objEncriop.EncriptarCadena("Data Source=" & Me._serverName & ";Initial Catalog=backoffice;User ID=" & Me._user & ";PWD=" & Me._password & ";")
                            Me.pgbAct.Value += 1
                        Case "ConexAut"
                            appset.LastAttribute.Value = objEncriop.EncriptarCadena("Data Source=" & Me._serverName & ";Initial Catalog=Autenticacion;User ID=" & Me._user & ";PWD=" & Me._password & ";")
                            Me.pgbAct.Value += 1
                        Case "PathDlls"
                            appset.LastAttribute.Value = Application.StartupPath & "\"
                            Me.pgbAct.Value += 1
                        Case "PathReports"
                            appset.LastAttribute.Value = Application.StartupPath & "\Reports"
                            Me.pgbAct.Value += 1
                        Case "PathReportsShorts"
                            appset.LastAttribute.Value = Application.StartupPath
                            Me.pgbAct.Value += 1
                        Case "UserID"
                            appset.LastAttribute.Value = objEncriop.EncriptarCadena(Me._user)
                            Me.pgbAct.Value += 1
                        Case "PWD"
                            If String.IsNullOrEmpty(Me._password) Then
                                appset.LastAttribute.Value = "."
                            Else
                                appset.LastAttribute.Value = objEncriop.EncriptarCadena(Me._password)
                            End If
                            Me.pgbAct.Value += 1
                        Case "DSN"
                            appset.LastAttribute.Value = objEncriop.EncriptarCadena(Me._serverName)
                            Me.pgbAct.Value += 1
                        Case "ReportD"
                            appset.LastAttribute.Value = Me.mstrReportD
                        Case "LD"
                            appset.LastAttribute.Value = Me.mstrLD
                        Case "SD"
                            appset.LastAttribute.Value = Me.mstrSD
                    End Select
                Next appset
                Dim xdoc As System.Xml.XmlDocument = Me.ToXmlDocument(xd)
                Me.pgbAct.Value += 1
                xdoc.Save(url)
                Me.pgbAct.Value += 1
                Dim blnExiste As Boolean
                Dim blnExiste20 As Boolean
                Dim cnn As New System.Data.SqlClient.SqlConnection(Me.mstrCadenaAut)
                cnn.Open()
                Dim strSQl As String = "SELECT [CodeApp],[Name],[Description] FROM [Autenticacion].[dbo].[Aut_Application] Where CodeApp=9988"
                Dim cmd As New System.Data.SqlClient.SqlCommand(strSQl, cnn)
                Dim dsdatos As New DataSet
                Dim cDA As New System.Data.SqlClient.SqlDataAdapter(cmd)
                cDA.Fill(dsdatos)
                cnn.Close()
                If Not IsNothing(dsdatos) Then
                    If dsdatos.Tables.Count > 0 Then
                        If dsdatos.Tables(0).Rows.Count = 1 Then
                            blnExiste = True
                        End If
                    End If
                End If


                strSQl = "SELECT [CodeApp],[Name],[Description] FROM [Autenticacion].[dbo].[Aut_Application] Where CodeApp=9997"
                cmd = New System.Data.SqlClient.SqlCommand(strSQl, cnn)
                dsdatos = New DataSet
                cDA = New System.Data.SqlClient.SqlDataAdapter(cmd)
                cDA.Fill(dsdatos)
                cnn.Close()
                If Not IsNothing(dsdatos) Then
                    If dsdatos.Tables.Count > 0 Then
                        If dsdatos.Tables(0).Rows.Count = 1 Then
                            blnExiste20 = True
                        End If
                    End If
                End If

                If Not blnExiste20 Then
                    MsgBox("La base de datos no esta Actualizada a la versión 2.0 de Finance")
                    Me.Cursor = Cursors.Arrow
                    Me.Close()
                    RaiseEvent Salir()
                End If


                Dim blnIsReportCopied = CBool(System.Configuration.ConfigurationManager.AppSettings("IsReportCopied"))

                If blnExiste Then
                    If Not blnIsReportCopied Then
                        If Not ValidarExists1019() Then
                            Me.Cursor = Cursors.Arrow
                            'MsgBox("No se encontró la versión 2.0 de Finance, es requisito para copiar los reportes. Se copiarán los reportes por defecto")
                            CopiarReportes(True)
                            Dim frmToolsIntegra As New frmChooseaProgram
                            frmToolsIntegra.CadenaBOs = Me.mstrCadenaBOs
                            frmToolsIntegra.CadenaAut = Me.mstrCadenaAut
                            AddHandler frmToolsIntegra.Salir, AddressOf Conex_Salir
                            frmToolsIntegra.ShowDialog()
                            MsgBox("Se ha configurado correctamente Finance 2.3, por favor inicie de nuevo la aplicación")
                            RegistrarLibrerias()

                            Me.Close()
                            RaiseEvent Salir()
                        Else
                            CopiarReportes(False)
                            Dim frmToolsIntegra As New frmChooseaProgram
                            frmToolsIntegra.CadenaBOs = Me.mstrCadenaBOs
                            frmToolsIntegra.CadenaAut = Me.mstrCadenaAut
                            AddHandler frmToolsIntegra.Salir, AddressOf Conex_Salir
                            frmToolsIntegra.ShowDialog()
                            MsgBox("Se ha configurado correctamente Finance 2.3, por favor inicie de nuevo la aplicación")
                            RegistrarLibrerias()

                            Me.Cursor = Cursors.Arrow
                            MsgBox("Se ha configurado correctamente Finance 2.3, por favor inicie de nuevo la aplicación")
                            Me.Close()
                            RaiseEvent Salir()
                        End If
                    Else
                        Dim frmToolsIntegra As New frmChooseaProgram
                        frmToolsIntegra.CadenaBOs = Me.mstrCadenaBOs
                        frmToolsIntegra.CadenaAut = Me.mstrCadenaAut
                        AddHandler frmToolsIntegra.Salir, AddressOf Conex_Salir
                        frmToolsIntegra.ShowDialog()
                        RegistrarLibrerias()
                        Me.Cursor = Cursors.Arrow
                        MsgBox("Se ha configurado correctamente Finance 2.3, por favor inicie de nuevo la aplicación")
                        'Me.Close()
                        'RaiseEvent Salir()
                        Dim fileName As String
                        fileName = Application.StartupPath & "\IntegraMenu.exe Relogin"
                        Shell(fileName, vbNormalFocus)
                        Me.Close()
                        Me.Finalize()
                    End If
                Else
                    btnAceptarBD_Click()
                    Me.Close()
                    RaiseEvent Salir()
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            ModREG()
            Me.Cursor = Cursors.Arrow
            Me.Close()
            RaiseEvent Salir()
        End Try

    End Sub
    Private Function ValidarExists1019() As Boolean
        Dim blnResult As Boolean

        If 8 = IntPtr.Size And Not String.IsNullOrEmpty(Environment.GetEnvironmentVariable("PROCESSOR_ARCHITEW6432")) Then
            mstrRutaVersion1020 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86).ToUpper & " \Amadeus\Finance 2.0\"
        Else
            mstrRutaVersion1020 = Environment.GetEnvironmentVariable("ProgramFiles") & " \Amadeus\Finance 2.0\"
        End If
        Try
            If System.IO.Directory.Exists(Me.mstrRutaVersion1020) Then
                If System.IO.Directory.Exists(Me.mstrRutaVersion1020 & "Reports") Then
                    If System.IO.Directory.GetDirectories(Me.mstrRutaVersion1020 & "Reports\").Length > 10 Then
                        blnResult = True
                    Else
                        blnResult = False
                    End If
                Else
                    blnResult = False
                End If
            Else
                blnResult = False
            End If
        Catch ex As Exception
            blnResult = False
        End Try
        Return blnResult
    End Function
    Private Sub ModREG()
        Dim WebConfig As XDocument = XDocument.Load(url)
        WebConfig = XDocument.Parse(WebConfig.ToString())
        Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())
        Dim xelement As XElement = xelement.Load(url)
        Dim appConfig As IEnumerable(Of XElement) = xelement.Elements()
        Dim objEncriop As New Integra_Base.Integra_Base.Encriptar
        For Each appset As XElement In xd.Descendants("configuration").Descendants("appSettings").Elements
            Select Case appset.FirstAttribute.Value.ToString
                Case "ConexBOS"
                    appset.LastAttribute.Value = ""
                Case "ConexAut"
                    appset.LastAttribute.Value = ""
                Case "PathDlls"
                    appset.LastAttribute.Value = ""
                Case "PathReports"
                    appset.LastAttribute.Value = ""
                Case "PathReportsShorts"
                    appset.LastAttribute.Value = ""
                Case "UserID"
                    appset.LastAttribute.Value = ""
                Case "PWD"
                    appset.LastAttribute.Value = ""
                Case "DSN"
                    appset.LastAttribute.Value = ""
                Case "DSN"
                    appset.LastAttribute.Value = ""
                Case "ReportD"
                    appset.LastAttribute.Value = ""
                Case "LD"
                    appset.LastAttribute.Value = ""
                Case "SD"
                    appset.LastAttribute.Value = ""
            End Select
        Next appset
        Dim xdoc As System.Xml.XmlDocument = Me.ToXmlDocument(xd)
        xdoc.Save(url)
    End Sub
    Private Sub SaveXMLConfig()
        Dim WebConfig As XDocument = XDocument.Load(url)
        WebConfig = XDocument.Parse(WebConfig.ToString())
        Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())
        Dim xelement As XElement = xelement.Load(url)
        Dim appConfig As IEnumerable(Of XElement) = xelement.Elements()
        Dim objEncriop As New Integra_Base.Integra_Base.Encriptar
        For Each appset As XElement In xd.Descendants("configuration").Descendants("appSettings").Elements
            Select Case appset.FirstAttribute.Value.ToString
                Case "IsReportCopied"
                    appset.LastAttribute.Value = "True"
            End Select
        Next appset
        Dim xdoc As System.Xml.XmlDocument = Me.ToXmlDocument(xd)
        xdoc.Save(url)
    End Sub
    Private Sub CopiarReportes(ByVal CopiarDefault As Boolean)

        If CopiarDefault Then
            My.Computer.FileSystem.CopyDirectory(Application.StartupPath & "\Other\Reports", Application.StartupPath & "\Reports", True)
        Else
            My.Computer.FileSystem.CopyDirectory(mstrRutaVersion1020 & "\Reports", Application.StartupPath & "\Reports", True)
        End If
        My.Computer.FileSystem.CopyFile(Application.StartupPath & "\References\Interop.k1aHostInterface.dll", Application.StartupPath & "\\Interop.k1aHostInterface.dll", True)
        My.Computer.FileSystem.CopyFile(Application.StartupPath & "\References\Interop.k1aHostConstantsLib.DLL", Application.StartupPath & "\\Interop.k1aHostConstantsLib.DLL", True)
        My.Computer.FileSystem.CopyFile(Application.StartupPath & "\References\Interop.k1aHostToolKit.dll", Application.StartupPath & "\\Interop.k1aHostToolKit.dll", True)
        My.Computer.FileSystem.CopyFile(Application.StartupPath & "\References\Interop.s1aPNR.dll", Application.StartupPath & "\\Interop.s1aPNR.dll", True)
        My.Computer.FileSystem.CopyFile(Application.StartupPath & "\References\rcEstandar.rpt", Application.StartupPath & "\\Reports\treasury\rcEstandar.rpt", True)
        My.Computer.FileSystem.CopyFile(Application.StartupPath & "\References\rptCustomerAlfa.rpt", Application.StartupPath & "\\Reports\Admon\rptCustomerAlfa.rpt", True)
        My.Computer.FileSystem.CopyFile(Application.StartupPath & "\References\rptCustomerIden.rpt", Application.StartupPath & "\\Reports\Admon\rptCustomerIden.rpt", True)
        My.Computer.FileSystem.CopyFile(Application.StartupPath & "\References\rptSalesByOtherProducts.rpt", Application.StartupPath & "\\Reports\Billing\rptSalesByOtherProducts.rpt", True)


        SaveXMLConfig()

    End Sub
    Private Function ToXmlDocument(xDocument As XDocument) As System.Xml.XmlDocument
        Dim xmlDocument = New System.Xml.XmlDocument()
        Using xmlReader = xDocument.CreateReader()
            xmlDocument.Load(xmlReader)
        End Using
        Return xmlDocument
    End Function

    Private Sub btnCancelar_Click(sender As System.Object, e As System.EventArgs) Handles btnCancelar.Click
        Application.Exit()
    End Sub
    Private Sub btnCargarServidores_Click(sender As System.Object, e As System.EventArgs)


    End Sub

    Private Sub chkEnblanco_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles chkEnblanco.CheckedChanged
        If chkEnblanco.CheckState = CheckState.Checked Then
            Me.txtPwd.Enabled = False
        ElseIf chkEnblanco.CheckState = CheckState.Unchecked Then
            Me.txtPwd.Enabled = True
        End If
    End Sub
#Region " Form BD"
    Private Sub RegistrarLibrerias()
        System.Diagnostics.Process.Start(Application.StartupPath & "\Registrar_dlls_Amadeus_Api.bat")
    End Sub

    Private Function CorrerScripts() As Boolean
        Dim objDal As New DAL()

        Dim blnresult As Boolean
        Dim arrScripts As New ArrayList
        blnresult = True

        Scripts = Application.StartupPath & "\SP\"

        Dim cnn As New System.Data.SqlClient.SqlConnection(Me.mstrCadenaBOs)
        Dim strSQl As String
        cnn.Open()
        Dim trx As System.Data.SqlClient.SqlTransaction = cnn.BeginTransaction("TRX")

        Dim cnnAut As New System.Data.SqlClient.SqlConnection(Me.mstrCadenaAut)
        cnnAut.Open()
        Dim trxAut As System.Data.SqlClient.SqlTransaction = cnnAut.BeginTransaction("TRX_AUT")

        Dim cmd As New System.Data.SqlClient.SqlCommand()

        Try
            Dim doc As XmlDocument = New XmlDocument()
            doc.Load(Application.StartupPath & "\ScriptsConfig.xml")
            Dim lst As Xml.XmlNodeList = doc.GetElementsByTagName("script")

            For Each node As XmlNode In lst
                Dim isObj As Boolean
                isObj = CBool(node.Attributes("isObj").Value)
                Dim con As SqlConnection
                Dim trans As SqlTransaction

                If node.Attributes("DB").Value.ToString() = "BOS" Then
                    con = cnn
                    trans = trx
                Else
                    con = cnnAut
                    trans = trxAut
                End If

                If isObj Then
                    objDal.ExecObject(con, trans, node.Attributes("objName").Value.ToString(), node.Attributes("objType").Value.ToString(), node.Attributes("fileName").Value.ToString(), arrScripts)
                Else
                    objDal.ExecQuery(con, trans, node.Attributes("fileName").Value.ToString(), arrScripts)
                End If
            Next


            'Aut_Aplication
            strSQl = "INSERT INTO [Autenticacion].[dbo].[Aut_Application] ([CodeApp],[Name],[Description])VALUES(9988,'2_1','SUCCEDED') Update [Autenticacion].[dbo].[Aut_Application]  SET [Name]='Integra21' Where CodeApp=1"
            cmd = New System.Data.SqlClient.SqlCommand(strSQl, cnnAut, trxAut)
            cmd.ExecuteNonQuery()


            strSQl = "if exists(Select * from Aut_Application where [CodeApp]=9995) delete Aut_Application where [CodeApp]=9995"
            cmd = New System.Data.SqlClient.SqlCommand(strSQl, cnnAut, trxAut)
            cmd.ExecuteNonQuery()


            If chkManeja.CheckState = CheckState.Checked Then
                strSQl = "INSERT INTO [Autenticacion].[dbo].[Aut_Application] ([CodeApp],[Name],[Description])VALUES(9987,'2_1','With_SalesOnline')"
                cmd = New System.Data.SqlClient.SqlCommand(strSQl, cnnAut, trxAut)
                cmd.ExecuteNonQuery()
            Else
                strSQl = "INSERT INTO [Autenticacion].[dbo].[Aut_Application] ([CodeApp],[Name],[Description])VALUES(9987,'2_1','Without_SalesOnline') Delete Aut_OptionMPermission_Role Where CodeRole=1 And CodeOpM=323"
                cmd = New System.Data.SqlClient.SqlCommand(strSQl, cnnAut, trxAut)
                cmd.ExecuteNonQuery()
            End If

            trx.Commit()
            cnn.Close()

            trxAut.Commit()
            cnnAut.Close()
            cmd.Dispose()

            blnresult = True
        Catch ex As Exception

            trx.Rollback()
            cnn.Close()

            trxAut.Rollback()
            cnnAut.Close()
            cmd.Dispose()
            blnresult = False
            Dim intLastIndex As Integer
            intLastIndex = arrScripts.Count - 1
            MsgBox(arrScripts.Item(intLastIndex))
            MsgBox(ex.Message)
            ModREG()
        End Try
        Return blnresult
    End Function

    Private Sub btnAceptarBD_Click()
        Me.Cursor = Cursors.WaitCursor

        Me.btnCrear.Enabled = False
        If ValidarExists1019() Then
            If CorrerScripts() Then
                CopiarReportes(False)
                Dim frmToolsIntegra As New frmChooseaProgram
                frmToolsIntegra.CadenaBOs = Me.mstrCadenaBOs
                frmToolsIntegra.CadenaAut = Me.mstrCadenaAut
                AddHandler frmToolsIntegra.Salir, AddressOf Conex_Salir
                frmToolsIntegra.ShowDialog()
                RegistrarLibrerias()
                Me.Cursor = Cursors.Arrow
                MsgBox("Amadeus Finance 2.3 se ha configurado correctamente y esta listo para ser usado.")
                Application.Exit()
            Else
                Me.Cursor = Cursors.Arrow
                MsgBox("Amadeus Finance 2.3 no se ha configurado correctamente")
                Application.Exit()
            End If

        Else
            If CorrerScripts() Then
                CopiarReportes(True)
                Dim frmToolsIntegra As New frmChooseaProgram
                frmToolsIntegra.CadenaBOs = Me.mstrCadenaBOs
                frmToolsIntegra.CadenaAut = Me.mstrCadenaAut
                AddHandler frmToolsIntegra.Salir, AddressOf Conex_Salir
                frmToolsIntegra.ShowDialog()
                RegistrarLibrerias()
                Me.Cursor = Cursors.Arrow
                MsgBox("Amadeus Finance 2.3 se ha configurado correctamente y esta listo para ser usado.")
                Application.Exit()
            Else
                Me.Cursor = Cursors.Arrow
                MsgBox("Amadeus Finance 2.3 no se ha configurado correctamente")
                Application.Exit()
            End If
        End If


    End Sub
#End Region

    Private Sub frmConex_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not blnEncontroversion Then
            Me.errSQL.SetError(Me.lblMensaje, "No se encontró la versión 2.0 de Finance, es requisito para copiar la parametrización actual y los reportes. Se parametrizará con valores por defecto y se copiarán los reportes Estandar")
        Else
            Me.errSQL.SetError(Me.lblMensaje, "")
        End If

    End Sub

    Private Sub btncargar_Click(sender As System.Object, e As System.EventArgs) Handles btncargar.Click
        If Me.cboServer.Items.Count = 0 Then
            Me.Cursor = Cursors.WaitCursor
            servidores = SqlDataSourceEnumerator.Instance
            tablaServidores = New DataTable()

            Try
                If tablaServidores.Rows.Count = 0 Then
                    tablaServidores = servidores.GetDataSources()
                    For Each rowServidor As DataRow In tablaServidores.Rows
                        If [String].IsNullOrEmpty(rowServidor("InstanceName").ToString()) Then
                            listaServidores.Add(rowServidor("ServerName").ToString())
                        Else
                            listaServidores.Add(rowServidor("ServerName") + "\" + rowServidor("InstanceName"))
                        End If
                    Next
                End If
                Me.cboServer.DataSource = listaServidores
            Catch
            End Try
            Me.Cursor = Cursors.Arrow
        End If
    End Sub
End Class