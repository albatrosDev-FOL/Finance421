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
Imports IntegraGlobalVars
Imports Integra_Base
Imports System.Reflection

Public Class frmConex

    Private _user As String
    Private _password As String
    Private _serverName As String
    Private url As String
    Private Scripts As String
    Private objDataSource As Object
    Private mArc As ArquitecturaCPUEnum
    Private mintintentos As Integer = 1
    Private tablaServidores As System.Data.DataTable
    Private servidores As SqlDataSourceEnumerator
    Private configuraHistorico As Boolean

    Private _ConnexSucceed As Boolean
    Private _FechaCorte As DateTime
    Public Property ConnexSucceed() As Boolean
        Get
            Return _ConnexSucceed
        End Get
        Set(ByVal value As Boolean)
            _ConnexSucceed = value
        End Set
    End Property
    Public Property FechaCorte() As DateTime
        Get
            Return _FechaCorte
        End Get
        Set(ByVal value As DateTime)
            _FechaCorte = value
        End Set
    End Property


    Public Event Salir()
#Region " Enumeradores"
    Public Enum ArquitecturaCPUEnum
        Oldest = 32
        Newer = 64
    End Enum
#End Region

    Public Property ConfigurarHistorico() As Boolean
        Get
            Return configuraHistorico
        End Get
        Set(ByVal Value As Boolean)
            configuraHistorico = Value
        End Set
    End Property
    Public Property DataSource As Object
        Get
            Return objDataSource
        End Get
        Set(value As Object)
            objDataSource = value
            Me.cboServer.DataSource = objDataSource
        End Set
    End Property
    Public Sub init(ByVal strUrl As String, ByVal strOrigenScripts As String)
        url = strUrl
        Scripts = strOrigenScripts
    End Sub
    Private Function ValidarConex(ByVal blnEnblanco As Boolean) As Boolean
        Dim blnResult As Boolean
        Dim cnn As New System.Data.SqlClient.SqlConnection("Server=" & Me._serverName & "; " & "Initial Catalog =backoffice;User ID=" & Convert.ToString(Me._user) & "; PWD=" & Convert.ToString(IIf(blnEnblanco, "", Me._password)))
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
    Private Sub btnCrear_Click(sender As System.Object, e As System.EventArgs) Handles btnCrear.Click
        Me.Cursor = Cursors.WaitCursor
        Try
            If [String].IsNullOrEmpty(Me.cboServer.Text) Then
                Me.errSQL.SetError(Me.cboServer, "Es Requerido")
                Me.Cursor = Cursors.Arrow
                Exit Sub
            Else
                Me.errSQL.SetError(Me.cboServer, "")
            End If
            If String.IsNullOrEmpty(Me.txtUser.Text) Then
                Me.Cursor = Cursors.Arrow
                Me.errSQL.SetError(Me.txtUser, "Es Requerido")
                Exit Sub
            Else
                Me.errSQL.SetError(Me.txtUser, "")
            End If
            If [String].IsNullOrEmpty(Me.txtPwd.Text) Then
                Me.Cursor = Cursors.Arrow
                Me.errSQL.SetError(Me.txtPwd, "Es Requerido")
                Exit Sub
            Else
                Me.errSQL.SetError(Me.txtPwd, "")
            End If
            Me.pgbAct.Value += 1

            Me._user = Me.txtUser.Text
            Me.pgbAct.Value += 1
            Me._password = Me.txtPwd.Text()
            Me.pgbAct.Value += 1
            Me._serverName = Me.cboServer.Text
            Me.pgbAct.Value += 1

            Dim blnEnblanco As Boolean
            If Me.chkEnblanco.Checked Then
                blnEnblanco = True
            Else
                blnEnblanco = False
            End If

            If Not ValidarConex(blnEnblanco) Then
                MsgBox("No se ha podido realizar la conexión a la Base de Datos de Finance, Por favor revise: Servidor/Instancia, Usuario y Password e intente de nuevo")
                mintintentos += 1
                Me.pgbAct.Value = 0
                If mintintentos = 4 Then
                    MsgBox("Ha intentado realizar 3 veces la conexión a la Base de Datos de Finance sin éxito, la aplicación se cerrará, comience de nuevo")

                    Application.Exit()
                End If
                ConnexSucceed = False
            Else
                ConnexSucceed = True
                Dim WebConfig As XDocument = XDocument.Load(url)
                WebConfig = XDocument.Parse(WebConfig.ToString())
                Me.pgbAct.Value += 1
                Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())
                Me.pgbAct.Value += 1
                Dim xelement As XElement = XElement.Load(url)
                Dim appConfig As IEnumerable(Of XElement) = xelement.Elements()
                Me.pgbAct.Value += 1
                Dim objEncriop As New Integra_Base.Integra_Base.Encriptar
                For Each appset As XElement In xd.Descendants("configuration").Descendants("appSettings").Elements
                    Select Case appset.FirstAttribute.Value.ToString
                        Case "ConexBOS"
                            If Not configuraHistorico Then
                                appset.LastAttribute.Value = objEncriop.EncriptarCadena("Data Source=" & Me._serverName & ";Initial Catalog=backoffice;User ID=" & Me._user & ";PWD=" & Me._password & ";")
                                Me.pgbAct.Value += 1
                            End If
                        Case "ConexAut"
                            If Not configuraHistorico Then
                                appset.LastAttribute.Value = objEncriop.EncriptarCadena("Data Source=" & Me._serverName & ";Initial Catalog=Autenticacion;User ID=" & Me._user & ";PWD=" & Me._password & ";")
                                Me.pgbAct.Value += 1
                            End If
                        Case "ConexBOSH"
                            If configuraHistorico Then
                                Dim csProd As String = System.Configuration.ConfigurationManager.AppSettings("ConexBOS").ToString
                                Dim csHis As String = objEncriop.EncriptarCadena("Data Source=" & Me._serverName & ";Initial Catalog=backoffice;User ID=" & Me._user & ";PWD=" & Me._password & ";")
                                If String.Equals(csProd, csHis) Then
                                    MessageBox.Show("No puede seleccionar como Base Histórica la misma Base de Producción", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                                    Me.Cursor = Cursors.Arrow
                                    Me.pgbAct.Value = 0
                                    Me.ConnexSucceed = False
                                    Exit Sub
                                Else
                                    appset.LastAttribute.Value = csHis
                                    Me.pgbAct.Value += 1
                                End If
                            End If
                        Case "ConexAutH"
                            If configuraHistorico Then
                                appset.LastAttribute.Value = objEncriop.EncriptarCadena("Data Source=" & Me._serverName & ";Initial Catalog=Autenticacion;User ID=" & Me._user & ";PWD=" & Me._password & ";")
                                Me.pgbAct.Value += 1
                            End If
                        Case "UserID"
                            appset.LastAttribute.Value = objEncriop.EncriptarCadena(Me._user)
                            Me.pgbAct.Value += 1
                        Case "PWD"
                            appset.LastAttribute.Value = objEncriop.EncriptarCadena(Me._password)
                            Me.pgbAct.Value += 1
                        Case "DSN"
                            appset.LastAttribute.Value = objEncriop.EncriptarCadena(Me._serverName)
                            Me.pgbAct.Value += 1
                    End Select
                Next appset
                Dim xdoc As System.Xml.XmlDocument = Me.ToXmlDocument(xd)
                Me.pgbAct.Value += 1
                xdoc.Save(url)

                If ConfigurarHistorico Then
                    'Modifica las ODBC de CurrentUser y LocalMachine
                    Integra_Base.Integra_Base.ODBC_KeysModifier.EditKeyCurrentUser("BOSREPORTS", Me._serverName, Me._user, Me._password)

                    Integra_Base.IstoManager.UpdateIsto(url, Not Integra_Base.IstoManager.ReadIsto)
                    Integra_Base.IstoManager.UpdateDOC(url, FechaCorte)
                End If
            End If

            If ConnexSucceed Then
                Dim version As Integra_Base.Integra_Base.Integra_Version
                version = New Integra_Base.Integra_Base.Integra_Version()
                MsgBox("Se ha configurado correctamente Finance " & version.Version() & ", por favor inicie de nuevo la aplicación")
                Dim fileName As String
                fileName = Directory.GetParent(Assembly.GetExecutingAssembly().Location).ToString + "\IntegraMenu.exe Relogin"
                Shell(fileName, vbNormalFocus)
                Me.Close()
                Me.Finalize()
                Application.Exit()
            End If

            Me.pgbAct.Value += 1
            Me.Cursor = Cursors.Arrow
            'RaiseEvent Salir()

        Catch ex As Exception
            MsgBox(ex.Message)
            ModREG()
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Sub ModREG()
        Dim WebConfig As XDocument = XDocument.Load(url)
        WebConfig = XDocument.Parse(WebConfig.ToString())
        Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())
        Dim xelement As XElement = XElement.Load(url)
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
                Case "UserID"
                    appset.LastAttribute.Value = ""
                Case "PWD"
                    appset.LastAttribute.Value = ""
                Case "DSN"
                    appset.LastAttribute.Value = ""
                Case "DSN"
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
        Dim xelement As XElement = XElement.Load(url)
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


    Private Function ToXmlDocument(xDocument As XDocument) As System.Xml.XmlDocument
        Dim xmlDocument = New System.Xml.XmlDocument()
        Using xmlReader = xDocument.CreateReader()
            xmlDocument.Load(xmlReader)
        End Using
        Return xmlDocument
    End Function
    Private Sub cboServer_Click(sender As Object, e As System.EventArgs)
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

    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles btnCancelar.Click
        Me.Close()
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
End Class