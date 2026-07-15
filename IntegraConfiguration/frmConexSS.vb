Imports System.Data.SqlClient
Imports System.Data
Imports System.Diagnostics
Imports System.IO
Imports System.Environment
Imports System.Management
Imports System.Text
Imports System.Data.Sql
Imports System.Security.Permissions
Imports Microsoft.Win32
Imports System.Security.AccessControl
Imports System.Windows.Forms
Imports System.Globalization
Imports System.Collections.Generic
Imports System.Collections
Imports System.ComponentModel.Component
Imports System.Configuration
Imports System.Windows
Imports IntegraGlobalVars
Imports System.Threading
Imports System.Net

Public Class frmConexSS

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
    Private mstrcadena As String
    Public Event TraerCadena(ByVal cadena As String)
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

    Private Property chkMismaConf As Object

    Public Sub init(ByVal strUrl As String, ByVal strOrigenScripts As String)
        url = strUrl
        Scripts = strOrigenScripts
    End Sub

    Private Function LoadDataFromUDL(ByRef strConexBos As String, ByRef strConexAut As String, ByRef strArchivo As String) As Boolean
        Dim blnresult As Boolean

        Try
            blnresult = False
            minTipoConex = TipoConexEnum.Combo
            Me.cboServer.Text = _serverName
            Me.txtUser.Text = _user
            Me.txtPwd.Text = _password
            Me.cboServer.Enabled = True
            Me.txtUser.Enabled = True
            Me.txtPwd.Enabled = True

            Return blnresult
        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Sub btnCrear_Click(sender As System.Object, e As System.EventArgs) Handles btnCrear.Click

        Dim Confirmacion As Integer

        If ckCliente.Checked = True Then
            Confirmacion = 1
        Else
            Dim Result As DialogResult = MessageBox.Show("Con este proceso se borrara toda la información de la base de datos, Por Favor genere una copia de respaldo antes de continuar. Desea  Continuar con el proceso de configuración?", "Configuración Amadeus Billing Manager", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If Result = DialogResult.Yes Then
                Confirmacion = 1
            Else
                MsgBox("El proceso fue cancelado por el usuario")
                Exit Sub
            End If
        End If

        If Confirmacion = 1 Then
            Me.Cursor = Cursors.WaitCursor
            If ValidarConexion() Then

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

                    mstrCadenaBOs = "Data Source=" & Me.cboServer.Text & ";Initial Catalog=Backoffice;User ID=" & Me._user & ";PWD=" & Me._password & ";"
                    mstrCadenaAut = "Data Source=" & Me.cboServer.Text & ";Initial Catalog=Autenticacion;User ID=" & Me._user & ";PWD=" & Me._password & ";"

                    ODBCManager.CrearDSN(Me.cboServer.Text)         
                    Dim blnEnblanco As Boolean
                    If Me.chkEnblanco.Checked Then
                        blnEnblanco = True
                    Else
                        blnEnblanco = False
                    End If


                    Dim WebConfig As XDocument = XDocument.Load(url)
                    WebConfig = XDocument.Parse(WebConfig.ToString())
                    Me.pgbAct.Value += 1
                    Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())
                    Me.pgbAct.Value += 1
                    Dim xelement As XElement = xelement.Load(url)
                    Dim appConfig As IEnumerable(Of XElement) = xelement.Elements()
                    Me.pgbAct.Value += 1
                    Dim objEncriop As New Global.Integra_Base.Integra_Base.Encriptar
                    For Each appset As XElement In xd.Descendants("configuration").Descendants("appSettings").Elements
                        Select Case appset.FirstAttribute.Value.ToString
                            Case "ConexBOS"
                                appset.LastAttribute.Value = objEncriop.EncriptarCadena(mstrCadenaBOs)
                                mstrcadena = mstrCadenaBOs
                                Me.pgbAct.Value += 1
                            Case "ConexAut"
                                appset.LastAttribute.Value = objEncriop.EncriptarCadena(mstrCadenaAut)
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
                                appset.LastAttribute.Value = appset.LastAttribute.Value
                            Case "LD"
                                appset.LastAttribute.Value = appset.LastAttribute.Value
                            Case "SD"
                                appset.LastAttribute.Value = appset.LastAttribute.Value
                        End Select
                    Next appset
                    Dim xdoc As System.Xml.XmlDocument = Me.ToXmlDocument(xd)
                    Me.pgbAct.Value += 1
                    xdoc.Save(url)

                    'ODBC_KeysModifier.CreateKeyCurrentUser("Bosreports", Me._serverName, Me._user, Me._password)

                    Me.pgbAct.Value += 1
                Catch ex As Exception
                    MsgBox(ex.Message)
                    ModREG()
                    Me.Cursor = Cursors.Arrow
                    Me.Close()
                    RaiseEvent Salir()
                End Try

                If ckCliente.CheckState = CheckState.Unchecked Then
                    '  Script(pgbAct)
                    'ScriptCero(pgbAct)
                    RestaurarBD()
                End If

                RaiseEvent TraerCadena(Me.mstrcadena)

                InstallSapCrystal()
                Me.Close()

            Else
                MsgBox("Error en la Conexión a la base de datos. verifique que la instancia este creada correctamente (Si ejecuto una instalación desatendida realice nuevamente el proceso)")
                Me.Cursor = Cursors.Arrow
            End If
        End If
    End Sub

    Private Function InstallSapCrystal()

        Dim ruta As String



        Dim verificaInstalacion As Integer
        verificaInstalacion = 0
        'Dim sRegKey As String = "SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"
        'Dim Keys As RegistryKey = Registry.LocalMachine.OpenSubKey(sRegKey)
        'For Each sNombreKey As String In Keys.GetSubKeyNames
        '    Dim Key As RegistryKey = Keys.OpenSubKey(sNombreKey)
        '    '       
        '    If Key.GetValue("DisplayName") <> "" Then
        '        '  MsgBox(Key.GetValue("DisplayName"))
        '        If UCase(Key.GetValue("DisplayName").ToString).Contains("SAP") Then
        '            verificaInstalacion = 1
        '        End If
        '    End If
        'Next
        verificaInstalacion = 0
        If verificaInstalacion = 1 Then
            Exit Function
        End If
        verificaInstalacion = 0
        Dim InfoArquitecturaCPU As String
        Dim Ruta2 As String
        Ruta2 = Nothing
        Dim consultaSQLArquitectura As String = "SELECT * FROM Win32_Processor"
        Dim objArquitectura As New ManagementObjectSearcher(consultaSQLArquitectura)
        For Each info As ManagementObject In objArquitectura.Get()
            Try
                InfoArquitecturaCPU = info.Properties("AddressWidth").Value.ToString()
            Catch ex As Exception
                MsgBox("Error al capturar el proceso")
            End Try

        Next

        If InfoArquitecturaCPU = "64" Then
            If File.Exists(String.Format("{0}\SAP Crystal\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SAPCrystal64"))) Then
                ruta = String.Format("{0}\SAP Crystal\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SAPCrystal64"))
            Else
                ruta = String.Format("{0}\SAP Crystal\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SAPCrystal64"))
                MessageBox.Show(ruta + " No Existe")
                Application.Exit()
            End If

            If File.Exists(String.Format("{0}\SAP Crystal\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SAPCrystal32"))) Then
                Ruta2 = String.Format("{0}\SAP Crystal\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SAPCrystal32"))
            Else
                Ruta2 = String.Format("{0}\SAP Crystal\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SAPCrystal32"))
                MessageBox.Show(ruta + " No Existe")
                Application.Exit()
            End If
        Else

            If InfoArquitecturaCPU = "32" Then
                If File.Exists(String.Format("{0}\SAP Crystal\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SAPCrystal32"))) Then
                    ruta = String.Format("{0}\SAP Crystal\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SAPCrystal32"))
                Else
                    ruta = String.Format("{0}\SAP Crystal\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SAPCrystal32"))
                    MessageBox.Show(ruta + " No Existe")
                    Application.Exit()
                End If
            Else
                MessageBox.Show("No se puede identificar la arquitectura del sistema Operativo")
                Application.Exit()
            End If
        End If
        Try
            Dim myproc As Process
            myproc = New Process()
            myproc.EnableRaisingEvents = False
            Dim psi As ProcessStartInfo = New ProcessStartInfo(ruta)
            myproc.StartInfo = psi
            Try
                myproc.Start()
            Catch ex As Exception
                MessageBox.Show("No se puede iniciar el proceso de instalacion Error: " + ex.Message)
                Application.Exit()
            End Try
            myproc.WaitForExit()


            If Ruta2 <> Nothing Then


                myproc = New Process()
                myproc.EnableRaisingEvents = False
                psi = New ProcessStartInfo(Ruta2)
                myproc.StartInfo = psi
                Try
                    myproc.Start()
                Catch ex As Exception
                    MessageBox.Show("No se puede iniciar el proceso de instalacion Error: " + ex.Message)
                    Application.Exit()
                End Try
                myproc.WaitForExit()
            End If


            verificaInstalacion = 1
            If verificaInstalacion = 1 Then
                MsgBox("Sap Crystal Instalado!", MsgBoxStyle.OkOnly, "Exito!")
            Else

                MsgBox("Error en el proceso de instalación Sap Crystal", MsgBoxStyle.Critical, "Error en Instalación")
                Application.Exit()
            End If


        Catch ex As Exception
            MessageBox.Show(ruta)
            Application.Exit()
        End Try
    End Function

    Private Sub ModREGError()
        Dim WebConfig As XDocument = XDocument.Load(url)
        WebConfig = XDocument.Parse(WebConfig.ToString())
        Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())
        Dim xelement As XElement = xelement.Load(url)
        Dim appConfig As IEnumerable(Of XElement) = xelement.Elements()
        Dim objEncriop As New Global.Integra_Base.Integra_Base.Encriptar
        For Each appset As XElement In xd.Descendants("configuration").Descendants("appSettings").Elements
            Select Case appset.FirstAttribute.Value.ToString
                Case "ERROR"
                    appset.LastAttribute.Value = "1"
            End Select
        Next appset
        Dim xdoc As System.Xml.XmlDocument = Me.ToXmlDocument(xd)
        xdoc.Save(url)
    End Sub

    Private Sub ModREG()
        Dim WebConfig As XDocument = XDocument.Load(url)
        WebConfig = XDocument.Parse(WebConfig.ToString())
        Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())
        Dim xelement As XElement = xelement.Load(url)
        Dim appConfig As IEnumerable(Of XElement) = xelement.Elements()
        Dim objEncriop As New Global.Integra_Base.Integra_Base.Encriptar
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
        Dim objEncriop As New Global.Integra_Base.Integra_Base.Encriptar
        For Each appset As XElement In xd.Descendants("configuration").Descendants("appSettings").Elements
            Select Case appset.FirstAttribute.Value.ToString
                Case "IsReportCopied"
                    appset.LastAttribute.Value = "True"
            End Select
        Next appset
        Dim xdoc As System.Xml.XmlDocument = Me.ToXmlDocument(xd)
        xdoc.Save(url)
    End Sub

    Private Function ToXmlDocument(xDocument As XDocument) As System.Xml.XmlDocument
        Dim xmlDocument = New System.Xml.XmlDocument()
        Using xmlReader = xDocument.CreateReader()
            xmlDocument.Load(xmlReader)
        End Using
        Return xmlDocument
    End Function

    Private Sub btnCancelar_Click(sender As System.Object, e As System.EventArgs) Handles btnCancelar.Click
        ModREG()
        ModREGError()
        Application.Exit()
        Environment.Exit(0)
    End Sub

    Private Sub btnCargarServidores_Click(sender As System.Object, e As System.EventArgs) Handles btnCargarServidores.Click
        Try
            If Me.cboServer.Items.Count = 0 Then
                Me.Cursor = Cursors.WaitCursor
                servidores = SqlDataSourceEnumerator.Instance
                tablaServidores = New DataTable()
                Dim listaServidores As New ArrayList()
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
        Catch ex As Exception

        End Try

    End Sub

    Private Sub chkEnblanco_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles chkEnblanco.CheckedChanged
        If chkEnblanco.CheckState = CheckState.Checked Then
            Me.txtPwd.Enabled = False
        ElseIf chkEnblanco.CheckState = CheckState.Unchecked Then
            Me.txtPwd.Enabled = True
        End If
    End Sub

    Public Sub frmConex()
        If LoadDataFromUDL(mstrCadenaBOs, mstrCadenaAut, mstrArchivoConf) Then
            Me.txtPwd.Enabled = False
            Me.txtUser.Enabled = False
            Me.cboServer.Enabled = False
            Me.btnCargarServidores.Enabled = False
            'Me.btnCrear.PerformClick()
        Else
            Me.txtPwd.Enabled = True
            Me.txtUser.Enabled = True
            Me.cboServer.Enabled = True
            Me.btnCargarServidores.Enabled = True
            MsgBox("No se ha encontrado el archivo: " & mstrArchivoConf & " se solicitará digitar los datos de conexión")
        End If
    End Sub

    Private Sub ckIntegra_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles ckIntegra.CheckedChanged
        If ckIntegra.Checked = True Then
            txtPwd.Enabled = False
            txtUser.Enabled = False
            _user = "sa"
            _password = "Amadeus_1"
            Me.txtPwd.Text = "Amadeus_1"
            Me.txtUser.Text = "sa"
        Else
            txtPwd.Enabled = True
            txtUser.Enabled = True

        End If


    End Sub

    Private Sub btnManual_Click(sender As System.Object, e As System.EventArgs) Handles btnManual.Click

        Dim ruta As String
        Dim InfoArquitecturaCPU As String
        Dim consultaSQLArquitectura As String = "SELECT * FROM Win32_Processor"
        Dim objArquitectura As New ManagementObjectSearcher(consultaSQLArquitectura)
        For Each info As ManagementObject In objArquitectura.Get()
            InfoArquitecturaCPU = info.Properties("AddressWidth").Value.ToString()
        Next

        ' MsgBox("El proceso de instalación se ha iniciado. Este proceso puede tardar varios minutos. Por favor no cierre ninguna pantalla", MsgBoxStyle.Information)
        Dim descargaSql As WebClient
        descargaSql = New WebClient
        Dim verificaInstalacion As Integer
        verificaInstalacion = 0

        verificaInstalacion = 0
        If verificaInstalacion = 1 Then

            MsgBox("Sql Server 2014 ya se encuentra instalado.  No se puede continuar con la instalación", MsgBoxStyle.Critical)
            ModREG()
            ModREGError()
            Application.Exit()
            Environment.Exit(0)
        Else
            If InfoArquitecturaCPU = "64" Then

                MsgBox("Descargando Sql Server.  La pantalla se cerrará mientras se realizan los procesos de descarga, este proceso puede tardar de 5 a 20 minutos, por favor espere un mensaje de notificación", MsgBoxStyle.Information)
                Me.Hide()

                Try
                    descargaSql.DownloadFile("https://download.microsoft.com/download/E/A/E/EAE6F7FC-767A-4038-A954-49B8B05D04EB/Express%2064BIT/SQLEXPR_x64_ENU.exe", String.Format("{0}\Sql Server\SqlServer.exe", Application.StartupPath))
                Catch ex As Exception
                    ModREG()
                    ModREGError()
                    MessageBox.Show("Error al descargar Sql Server" + ex.Message.ToString)
                    Application.Exit()
                    Environment.Exit(0)
                End Try
            Else

                If InfoArquitecturaCPU = "32" Then
                    MsgBox("Descargando Sql Server.  La pantalla se cerrará mientras se realizan los procesos de descarga, este proceso puede tardar de 5 a 20 minutos, por favor espere un mensaje de notificación", MsgBoxStyle.Information)
                    Me.Hide()
                    Try
                        descargaSql.DownloadFile("https://download.microsoft.com/download/E/A/E/EAE6F7FC-767A-4038-A954-49B8B05D04EB/Express%2032BIT/SQLEXPR_x86_ENU.exe", String.Format("{0}\Sql Server\SqlServer.exe", Application.StartupPath))
                    Catch ex As Exception
                        ModREG()
                        ModREGError()
                        MessageBox.Show("Error al descargar Sql Server" + ex.Message.ToString)
                        Application.Exit()
                        Environment.Exit(0)
                    End Try
                Else
                    MessageBox.Show("No se puede identificar la arquitectura del sistema Operativo.  Insatalación Cancelada")
                    ModREG()
                    ModREGError()
                    Application.Exit()
                    Environment.Exit(0)
                End If
            End If
            ' If (Thread.CurrentThread.CurrentCulture.Name = "en-US") Then

            '    If InfoArquitecturaCPU = "64" Then
            '        If File.Exists(String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64EN").Replace(".exe", ""))) Then
            '            ruta = String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64").Replace(".exe", ""))
            '        Else
            '            If File.Exists(String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64EN"))) Then
            '                ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64EN"))
            '            Else
            '                ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64EN"))
            '                MessageBox.Show(ruta + " No Existe")
            '                Application.Exit()
            '            End If
            '        End If
            '    Else
            '        If InfoArquitecturaCPU = "32" Then

            '            If File.Exists(String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32EN").Replace(".exe", ""))) Then
            '                ruta = String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32EN").Replace(".exe", ""))
            '            Else
            '                If File.Exists(String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32EN"))) Then

            '                    ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32EN"))
            '                Else

            '                    ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32EN"))
            '                    MessageBox.Show(ruta + " No Existe")
            '                    Application.Exit()
            '                End If
            '            End If
            '        Else
            '            MessageBox.Show("No se puede identificar la arquitectura del sistema Operativo")
            '            Application.Exit()
            '        End If
            '    End If
            'Else

            '    If InfoArquitecturaCPU = "64" Then
            '        If File.Exists(String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64").Replace(".exe", ""))) Then
            '            ruta = String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64").Replace(".exe", ""))
            '        Else
            '            If File.Exists(String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64"))) Then
            '                ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64"))
            '            Else
            '                ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64"))
            '                MessageBox.Show(ruta + " No Existe")
            '                Application.Exit()
            '            End If
            '        End If
            '    Else
            '        If InfoArquitecturaCPU = "32" Then

            '            If File.Exists(String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32").Replace(".exe", ""))) Then
            '                ruta = String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32").Replace(".exe", ""))
            '            Else
            '                If File.Exists(String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32"))) Then

            '                    ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32"))
            '                Else

            '                    ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32"))
            '                    MessageBox.Show(ruta + " No Existe")
            '                    Application.Exit()
            '                End If
            '            End If
            '        Else
            '            MessageBox.Show("No se puede identificar la arquitectura del sistema Operativo")
            '            Application.Exit()
            '        End If
            '    End If
            'End If

            Try
                Dim myproc As Process
                myproc = New Process()
                If Not File.Exists(String.Format("{0}\Sql Server\SqlServer.exe", Application.StartupPath)) Then
                    MsgBox("El instalador SqlServer no se descargo correctamente.  por favor inicie de nuevo el proceso de instalación", MsgBoxStyle.Critical)
                    ModREG()
                    ModREGError()
                    Application.Exit()
                    Environment.Exit(0)
                End If
                '      

                ruta = String.Format("{0}\Sql Server\SqlServer.exe", Application.StartupPath)
                'No se lanza un evento cuando el programa sale 
                myproc.EnableRaisingEvents = False

                'Creo la info del proceso 

                Dim psi As ProcessStartInfo = New ProcessStartInfo(ruta)
                myproc.StartInfo = psi
                'comienza 
                Try
                    btnDesasitida.Enabled = False
                    myproc.Start()
                Catch ex As Exception
                    ModREG()
                    ModREGError()
                    MsgBox("Error en el proceso de instalación Error: " + ex.Message, MsgBoxStyle.Critical)
                    Application.Exit()
                    Environment.Exit(0)
                End Try

                'Esto previene que traten de cerrar antes de que se haya abierto 
                myproc.WaitForExit()
                btnDesasitida.Enabled = True
                Me.Show()

                verificaInstalacion = 1

                If verificaInstalacion = 1 Then
                    MsgBox("SQL Server Instalado!", MsgBoxStyle.OkOnly, "Exito!")
                    TabControl1.SelectedIndex = 1
                    Me.cboServer.Text = Environment.MachineName + "\AMADEUS"
                    Me.txtPwd.Text = "Amadeus_1"
                    Me.ckIntegra.Checked = True

                Else

                    MsgBox("Error en el proceso de instalación Sql Server", MsgBoxStyle.Critical, "Error en Instalación")
                    ModREG()
                    ModREGError()
                    Application.Exit()
                    Environment.Exit(0)
                End If



                'Guardar esta info en el config

                Me.SaveConfig()


                 Dim result As Integer = MsgBox("Por favor reinicie el equipo.  Despues de que se reinicie ingrese nuevamente al icono de Amadeus Billing Manager", MsgBoxStyle.OkCancel)
                If result = DialogResult.OK Then
                    Try
                        System.Diagnostics.Process.Start("ShutDown", "/r")
                        System.Environment.Exit(-1)
                    Catch ex As Exception
                        MessageBox.Show("Se estan presentando problemas para reiniciar el equipo, si en el proximo monito el equipo no se reinicia por favo reinicielo manualmente")
                        Application.Exit()
                        Environment.Exit(0)
                    End Try
                End If
            Catch ex As Exception
                ModREG()
                ModREGError()
                MessageBox.Show(ruta + " " + ex.Message.ToString)
                Application.Exit()
                Environment.Exit(0)
            End Try

        End If
    End Sub

    Private Sub SaveConfig()

        Dim WebConfig As XDocument = XDocument.Load(url)
        WebConfig = XDocument.Parse(WebConfig.ToString())
        Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())
        Dim xelement As XElement = xelement.Load(url)
        Dim appConfig As IEnumerable(Of XElement) = xelement.Elements()
        Dim objEncriop As New Global.Integra_Base.Integra_Base.Encriptar
        For Each appset As XElement In xd.Descendants("configuration").Descendants("appSettings").Elements
            Select Case appset.FirstAttribute.Value.ToString
                Case "UserID"
                    appset.LastAttribute.Value = objEncriop.EncriptarCadena("sa")

                Case "PWD"
                    If String.IsNullOrEmpty(Me._password) Then
                        appset.LastAttribute.Value = "."
                    Else
                        appset.LastAttribute.Value = objEncriop.EncriptarCadena("Amadeus_1")
                    End If
                Case "DSN"
                    appset.LastAttribute.Value = objEncriop.EncriptarCadena(Environment.MachineName + "\AMADEUS")
            End Select
        Next appset
        Dim xdoc As System.Xml.XmlDocument = Me.ToXmlDocument(xd)

        xdoc.Save(url)

    End Sub

    Private Sub btnDesasitida_Click(sender As System.Object, e As System.EventArgs) Handles btnDesasitida.Click

        Dim ruta As String
        Dim InfoArquitecturaCPU As String
        Dim consultaSQLArquitectura As String = "SELECT * FROM Win32_Processor"
        Dim objArquitectura As New ManagementObjectSearcher(consultaSQLArquitectura)
        For Each info As ManagementObject In objArquitectura.Get()
            InfoArquitecturaCPU = info.Properties("AddressWidth").Value.ToString()
        Next

        MsgBox("El proceso de instalación se ha iniciado. Este proceso puede tardar varios minutos. Por favor no cierre ninguna pantalla", MsgBoxStyle.Information)
        Dim descargaSql As WebClient
        descargaSql = New WebClient
        Dim verificaInstalacion As Integer
        verificaInstalacion = 0

        verificaInstalacion = 0
        If verificaInstalacion = 1 Then

            MsgBox("Sql Server 2014 ya se encuentra instalado.  No se puede continuar con la instalación", MsgBoxStyle.Critical)
            ModREG()
            ModREGError()
            Application.Exit()
            Environment.Exit(0)
        Else
            If InfoArquitecturaCPU = "64" Then

                MsgBox("Descargando Sql Server.  La pantalla se cerrará mientras se realizan los procesos de descarga, este proceso puede tardar de 5 a 20 minutos, por favor espere un mensaje de notificación", MsgBoxStyle.Information)
                Me.Hide()
                Try
                    descargaSql.DownloadFile("https://download.microsoft.com/download/E/A/E/EAE6F7FC-767A-4038-A954-49B8B05D04EB/Express%2064BIT/SQLEXPR_x64_ENU.exe", String.Format("{0}\Sql Server\SqlServer.exe", Application.StartupPath))
                Catch ex As Exception
                    ModREG()
                    ModREGError()
                    MessageBox.Show("Error al descargar Sql Server" + ex.Message.ToString)
                    Application.Exit()
                    Environment.Exit(0)
                End Try
            Else

                If InfoArquitecturaCPU = "32" Then
                    MsgBox("Descargando Sql Server.  La pantalla se cerrará mientras se realizan los procesos de descarga, este proceso puede tardar de 5 a 20 minutos, por favor espere un mensaje de notificación", MsgBoxStyle.Information)
                    Me.Hide()
                    Try
                        descargaSql.DownloadFile("https://download.microsoft.com/download/E/A/E/EAE6F7FC-767A-4038-A954-49B8B05D04EB/Express%2032BIT/SQLEXPR_x86_ENU.exe", String.Format("{0}\Sql Server\SqlServer.exe", Application.StartupPath))
                    Catch ex As Exception
                        ModREG()
                        ModREGError()
                        MessageBox.Show("Error al descargar Sql Server" + ex.Message.ToString)
                        Application.Exit()
                        Environment.Exit(0)
                    End Try
                Else
                    MessageBox.Show("No se puede identificar la arquitectura del sistema Operativo.  Insatalación Cancelada")
                    ModREG()
                    ModREGError()
                    Application.Exit()
                    Environment.Exit(0)
                End If
            End If
            ' If (Thread.CurrentThread.CurrentCulture.Name = "en-US") Then

            '    If InfoArquitecturaCPU = "64" Then
            '        If File.Exists(String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64EN").Replace(".exe", ""))) Then
            '            ruta = String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64").Replace(".exe", ""))
            '        Else
            '            If File.Exists(String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64EN"))) Then
            '                ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64EN"))
            '            Else
            '                ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64EN"))
            '                MessageBox.Show(ruta + " No Existe")
            '                Application.Exit()
            '            End If
            '        End If
            '    Else
            '        If InfoArquitecturaCPU = "32" Then

            '            If File.Exists(String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32EN").Replace(".exe", ""))) Then
            '                ruta = String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32EN").Replace(".exe", ""))
            '            Else
            '                If File.Exists(String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32EN"))) Then

            '                    ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32EN"))
            '                Else

            '                    ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32EN"))
            '                    MessageBox.Show(ruta + " No Existe")
            '                    Application.Exit()
            '                End If
            '            End If
            '        Else
            '            MessageBox.Show("No se puede identificar la arquitectura del sistema Operativo")
            '            Application.Exit()
            '        End If
            '    End If
            'Else

            '    If InfoArquitecturaCPU = "64" Then
            '        If File.Exists(String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64").Replace(".exe", ""))) Then
            '            ruta = String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64").Replace(".exe", ""))
            '        Else
            '            If File.Exists(String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64"))) Then
            '                ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64"))
            '            Else
            '                ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer64"))
            '                MessageBox.Show(ruta + " No Existe")
            '                Application.Exit()
            '            End If
            '        End If
            '    Else
            '        If InfoArquitecturaCPU = "32" Then

            '            If File.Exists(String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32").Replace(".exe", ""))) Then
            '                ruta = String.Format("{0}\{1}\SETUP.exe", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32").Replace(".exe", ""))
            '            Else
            '                If File.Exists(String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32"))) Then

            '                    ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32"))
            '                Else

            '                    ruta = String.Format("{0}\Sql Server\{1}", Application.StartupPath, ConfigurationManager.AppSettings("SQLServer32"))
            '                    MessageBox.Show(ruta + " No Existe")
            '                    Application.Exit()
            '                End If
            '            End If
            '        Else
            '            MessageBox.Show("No se puede identificar la arquitectura del sistema Operativo")
            '            Application.Exit()
            '        End If
            '    End If
            'End If

            Try
                Dim myproc As Process
                myproc = New Process()
                If Not File.Exists(String.Format("{0}\Sql Server\SqlServer.exe", Application.StartupPath)) Then
                    MsgBox("El instalador de SQLServer no se descargo correctamente.  Por favor inicie de nuevo el proceso de instalación", MsgBoxStyle.Critical)
                    ModREG()
                    ModREGError()
                    Application.Exit()
                End If
                '      
                MsgBox("Iniciando instalación de Sql Server", MsgBoxStyle.Information)
                ruta = String.Format("{0}\Sql Server\SqlServer.exe", Application.StartupPath)
                'No se lanza un evento cuando el programa sale 
                myproc.EnableRaisingEvents = False

                'Creo la info del proceso 

                Dim psi As ProcessStartInfo = New ProcessStartInfo(ruta, "/QS /ACTION=Install /FEATURES=SQLEngine /INSTANCENAME=AMADEUS /SQLSVCACCOUNT=""NT AUTHORITY\NETWORKSERVICE"" /SQLSVCSTARTUPTYPE=Automatic /AGTSVCACCOUNT=""NT AUTHORITY\NETWORKSERVICE"" /AGTSVCSTARTUPTYPE=Automatic /SQLCOLLATION=SQL_Latin1_General_CP1_CI_AI /SECURITYMODE=SQL /SAPWD=""Amadeus_1"" /TCPENABLED=1 /NPENABLED=1 /ERRORREPORTING=1 /IACCEPTSQLSERVERLICENSETERMS")
                myproc.StartInfo = psi
                'comienza 
                Try
                    btnDesasitida.Enabled = False
                    myproc.Start()
                Catch ex As Exception
                    ModREG()
                    ModREGError()
                    MsgBox("Error en el proceso de instalación Error: " + ex.Message, MsgBoxStyle.Critical)
                    Application.Exit()
                    Environment.Exit(0)
                End Try

                'Esto previene que traten de cerrar antes de que se haya abierto 
                myproc.WaitForExit()
                btnDesasitida.Enabled = True
                Me.Show()

                verificaInstalacion = 1

                If verificaInstalacion = 1 Then
                    MsgBox("SQL Server Instalado!", MsgBoxStyle.OkOnly, "Exito!")
                    TabControl1.SelectedIndex = 1
                    Me.cboServer.Text = Environment.MachineName + "\AMADEUS"
                    Me.txtPwd.Text = "Amadeus_1"
                    Me.ckIntegra.Checked = True
                Else
                    MsgBox("Error en el proceso de instalación Sql Server", MsgBoxStyle.Critical, "Error en Instalación")
                    ModREG()
                    ModREGError()
                    Application.Exit()
                    Environment.Exit(0)
                End If



                'Guardar esta info en el config

                Me.SaveConfig()


                Dim result As Integer = MsgBox("Por favor reinicie el equipo.  Despues de que se reinicie ingrese nuevamente al icono de Amadeus Billing Manager", MsgBoxStyle.OkCancel)
                If result = DialogResult.OK Then
                    Try
                        System.Diagnostics.Process.Start("ShutDown", "/r")
                        System.Environment.Exit(-1)
                        Environment.Exit(0)
                    Catch ex As Exception
                        MessageBox.Show("Se estan presentando problemas para reiniciar el equipo, si en el proximo monito el equipo no se reinicia por favo reinicielo manualmente")
                        Application.Exit()
                        Environment.Exit(0)
                    End Try
                End If
            Catch ex As Exception
                ModREG()
                ModREGError()
                MessageBox.Show(ruta + " " + ex.Message.ToString)
                Application.Exit()
                Environment.Exit(0)
            End Try

        End If
    End Sub

    Private Sub RestaurarBD()

        Dim strRutaAABM As String = String.Empty
        Dim Str As String
        Dim cmd As New System.Data.SqlClient.SqlCommand()
        Dim strSQl As String
        Dim str_conexion As String
        Dim conexion As SqlConnection
        Dim consulta As String = String.Empty
        strSQl = Nothing
        If mstrCadenaBOs = String.Empty Then
            str_conexion = String.Format("Data Source={0}\AMADEUS; Initial Catalog=master; User Id=sa; Password=Amadeus_1; Persist Security Info=True;", Environment.MachineName)
            Me.cboServer.Text = String.Format("{0}\AMADEUS", Environment.MachineName)
            Me._user = "sa"
            Me._password = "Amadeus_1"
        Else
            str_conexion = mstrCadenaBOs
            str_conexion = str_conexion.Replace("Catalog=Backoffice", "Catalog=master")
        End If


        Dim sr As System.IO.StreamReader
        Dim errorsql As String = "Error al conectarse a la base de datos! Reinicie la maquina y vuelva ha intentarlo!"
        Try
            conexion = New SqlConnection(str_conexion)
            conexion.Open()
        Catch ex As Exception
            MsgBox(errorsql, MsgBoxStyle.Critical, "Error!")
            ModREG()
            ModREGError()
            Me.Close()
            Application.Exit()
            Environment.Exit(0)
        End Try
        Try


            strRutaAABM = String.Format("{0}\Sql Server\BD", Application.StartupPath)
            Dim srtRutaBO = strRutaAABM & "\BosSS.bak"
            Dim srtRutaAUT = strRutaAABM & "\AutSS.bak"
            Dim srtRutaDrop = strRutaAABM & "\DropDataBase.sql"


            Dim strRutaMDF As String = "c:\BD_BOS_SelfSs"
            If Not System.IO.Directory.Exists(strRutaMDF) Then
                System.IO.Directory.CreateDirectory(strRutaMDF)
            End If


            Try

                'BackOffice 
                Try
                    sr = System.IO.File.OpenText(srtRutaDrop)
                    consulta = sr.ReadToEnd()
                    consulta = String.Format(consulta, Me.cboServer.Text, Me._user, Me._password)
                    cmd = New SqlCommand(consulta, conexion)
                    cmd.CommandType = CommandType.Text
                    cmd.ExecuteNonQuery()


                Catch ex As Exception

                End Try

                Str = String.Format("RESTORE DATABASE Backoffice FROM DISK = '{0}' WITH FILE = 1, MOVE 'Backoffice' TO '{1}\Backoffice.mdf', MOVE 'Backoffice_log' TO '{1}\Backoffice_log.ldf', NOUNLOAD, REPLACE", srtRutaBO, strRutaMDF)
                cmd = New System.Data.SqlClient.SqlCommand(Str, conexion)
                cmd.CommandTimeout = 240000
                cmd.ExecuteNonQuery()



                'Autenticación 
                Str = String.Format("RESTORE DATABASE Autenticacion FROM DISK = '{0}' WITH FILE = 1, MOVE 'Autenticacion_Data' TO '{1}\Autenticacion_Data.mdf', MOVE 'Autenticacion_log' TO '{1}\Autenticacion_log.ldf', NOUNLOAD,  REPLACE", srtRutaAUT, strRutaMDF)
                cmd = New System.Data.SqlClient.SqlCommand(Str, conexion)
                cmd.CommandTimeout = 180000
                cmd.ExecuteNonQuery()

            Catch ex As Exception
                MsgBox("Error al Restaurar la Base de Datos", MsgBoxStyle.Critical, "Error!")
                ModREG()
                ModREGError()
                Me.Close()
                Application.Exit()
                Environment.Exit(0)
            End Try
        Catch ex As Exception
            Throw New Exception(String.Format("Ocurrio un error al restaurar la Base de Datos. {0}.", ex.Message))
            ModREG()
            ModREGError()
        End Try
    End Sub

    Private Sub ScriptCero(objpg As ProgressBar)
        Dim conexion As SqlConnection
        Dim cmd As SqlCommand
        Dim str_conexion As String
        Dim consulta As String = String.Empty

        If mstrCadenaBOs = String.Empty Then
            str_conexion = String.Format("Data Source={0}\AMADEUS; Initial Catalog=master; User Id=sa; Password=Amadeus_1; Persist Security Info=True;", Environment.MachineName)
            Me.cboServer.Text = String.Format("{0}\AMADEUS", Environment.MachineName)
            Me._user = "sa"
            Me._password = "Amadeus_1"
        Else
            str_conexion = mstrCadenaBOs
            str_conexion = str_conexion.Replace("Catalog=Backoffice", "Catalog=Backoffice")
        End If

        Dim ruta As String
        ruta = String.Format("D:\Cero.Script")
        'Dim scripts As String()

        'scripts = Directory.GetFiles(ruta)

        objpg.Minimum = 0
        objpg.Maximum = Scripts.Length
        objpg.Step = 1

        Dim sr As System.IO.StreamReader
        Dim errorsql As String = "Error al conectarse a la base de datos! Reinicie la maquina y vuelva ha intentarlo!"

        conexion = New SqlConnection(str_conexion)

        conexion.Open()
        sr = System.IO.File.OpenText(ruta)
        consulta = sr.ReadToEnd()
        cmd = New SqlCommand(consulta, conexion)
        cmd.CommandType = CommandType.Text
        errorsql = "Error al crear la base de datos!"
        '  cmd.ExecuteNonQuery()
        str_conexion = str_conexion.Replace("Catalog=master", "Catalog=Backoffice")


    End Sub

    Public Function ValidarConexion() As Boolean
        Dim conexion As SqlConnection
        conexion = New SqlConnection(String.Format("Data Source={0}; Initial Catalog=master; User Id={1}; Password={2}; Persist Security Info=True;",
                                                   cboServer.Text, txtUser.Text, txtPwd.Text))
        Try
            conexion.Open()
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Sub TabPage2_Click(sender As System.Object, e As System.EventArgs) Handles TabPage2.Click

    End Sub

    Private Sub frmConexSS_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        'Leer info desde config
        Dim objEncriop As New Global.Integra_Base.Integra_Base.Encriptar
        Dim conn, usuario, passw, instancia, strFini, strFfin As String


        If System.Configuration.ConfigurationManager.AppSettings("Isto").ToString() = "1" Then
            conn = objEncriop.DesEncriptarCadena(System.Configuration.ConfigurationManager.AppSettings("ConexBOSH").ToString())
        Else
            conn = objEncriop.DesEncriptarCadena(System.Configuration.ConfigurationManager.AppSettings("ConexBOS").ToString())
        End If

        instancia = conn.Split(";")(0).Split("=")(1)
        usuario = conn.Split(";")(2).Split("=")(1)
        passw = conn.Split(";")(3).Split("=")(1)

        Me.cboServer.Text = instancia 'objEncriop.DesEncriptarCadena(ConfigurationManager.AppSettings("DSN"))
        Me.txtPwd.Text = usuario 'objEncriop.DesEncriptarCadena(ConfigurationManager.AppSettings("PWD"))
        Me.txtUser.Text = passw 'objEncriop.DesEncriptarCadena(ConfigurationManager.AppSettings("UserID"))


        If cboServer.Text = Nothing Then
            TabControl1.SelectedIndex = 0
        Else
            TabControl1.SelectedIndex = 1
        End If


    End Sub

    Private Sub Label1_Click(sender As System.Object, e As System.EventArgs) Handles Label1.Click

    End Sub
End Class