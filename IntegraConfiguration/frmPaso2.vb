Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.Management
Imports System.Configuration
Imports System.IO
Imports Microsoft.Win32

Public Class frmPaso2

    Private objParameters As Collection

    Private Sub frmPaso2_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        Dim objCity As New Cities.clsCities
        Dim dsCities As New DataSet

        If String.Format("{0}", ConfigurationManager.AppSettings("ERROR")) = "1" Then
            Application.Exit()
        End If
        '  InstallSapCrystal()

        Try
            objCity.UdlFileName = gstrBackOfficeUDLName
            objCity.CountryID = 35
            dsCities = objCity.ListByCountry

            Me.cboCiudad.DataSource = Nothing
            Me.cboCiudad.Items.Clear()
            Me.cboCiudad.DataSource = dsCities.Tables(0)
            Me.cboCiudad.DisplayMember = "Name"
            Me.cboCiudad.ValueMember = "IATACode"

        Catch ex As Exception
            MessageBox.Show(ex.Message, Me.Text)
            Application.Exit()

        Finally
            objCity = Nothing
        End Try

    End Sub

    Private Sub validacion()

        Dim errores As Integer

        errores = 0
        If txtNombre.Text = "" Then
            txtNombre.Focus()
            errores = 1
        End If
        If txtNIT.Text = "" Then
            txtNIT.Focus()
            errores = 1
        End If

        If txtDireccion.Text = "" Then
            txtDireccion.Focus()
            errores = 1
        End If

        If txtTelefono.Text = "" Then
            txtTelefono.Focus()
            errores = 1
        End If
        If txtMovil.Text = "" Then
            txtMovil.Focus()
            errores = 1
        End If
        If txtIATA.Text = "" Then
            txtIATA.Focus()
            errores = 1
        End If
        If txtOfficeID.Text = "" Then
            txtOfficeID.Focus()
            errores = 1
        End If

        If errores = 0 Then
            cmdAceptar.Enabled = True
        End If
        If errores = 0 Then
            Dim ok As New Int32
            ok = 0
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = "BackOffice.udl"
            objDatabase.SPName = "sp_InsInitial"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            AddParameter("@txtNombre", DbType.String, txtNombre.Text, ParameterDirection.Input)
            AddParameter("@txtNIT", DbType.String, txtNIT.Text, ParameterDirection.Input)
            AddParameter("@txtDireccion", DbType.String, txtDireccion.Text, ParameterDirection.Input)
            AddParameter("@txtTelefono", DbType.String, txtTelefono.Text, ParameterDirection.Input)
            AddParameter("@txtMovil", DbType.String, txtMovil.Text, ParameterDirection.Input)
            AddParameter("@txtMail", DbType.String, txtMail.Text, ParameterDirection.Input)
            AddParameter("@txtPostal", DbType.String, txtPostal.Text, ParameterDirection.Input)
            AddParameter("@txtWeb", DbType.String, txtWeb.Text, ParameterDirection.Input)
            If ChkOtraCiudad.CheckState = CheckState.Checked Then
                AddParameter("@cboCiudad", DbType.String, txtCiudad.Text, ParameterDirection.Input)
                AddParameter("@cboCityIATAcode", DbType.String, txtCodDane.Text, ParameterDirection.Input)
            Else
                AddParameter("@cboCiudad", DbType.String, cboCiudad.SelectedValue.ToString, ParameterDirection.Input)
                AddParameter("@cboCityIATAcode", DbType.String, String.Empty, ParameterDirection.Input)
            End If

            AddParameter("@txtIATA", DbType.String, txtIATA.Text, ParameterDirection.Input)
            AddParameter("@txtOfficeID", DbType.String, txtOfficeID.Text, ParameterDirection.Input)
            AddParameter("@intError", DbType.Int32, "0", ParameterDirection.InputOutput)

            If rdbFEEsi.Checked Then
                AddParameter("@intFEE", DbType.Int32, 1, ParameterDirection.Input)
            End If
            If rdbFEEno.Checked Then
                AddParameter("@intFEE", DbType.Int32, 0, ParameterDirection.Input)
            End If

            Dim obj As New Integra_Base.Integra_Base.Encriptar

            AddParameter("@FechaSoporte", DbType.String, obj.EncriptarCadena(Date.Now.ToString), ParameterDirection.Input)
            AddParameter("@DiasValidacion", DbType.String, obj.EncriptarCadena("5"), ParameterDirection.Input)
            AddParameter("@FechaLimite", DbType.String, obj.EncriptarCadena(Date.Now.AddDays(20).ToString), ParameterDirection.Input)
            If objDatabase.ExecuteSP(objParameters) Then

                MsgBox("Datos guardados", MsgBoxStyle.Information, "")

                MsgBox("El proceso de configuración ha terminado. Por favor ingrese nuevamente a la aplicación con las credenciales correspondientes", MsgBoxStyle.Information, "")

                MsgBox("Antes de ingresar por favor revise su configuración regional del idioma, el separador decimal debe ser coma y el separador de miles punto.  Esta configuracion la puede relaizar desde el panel de control (Region, Idioma y Control) ", MsgBoxStyle.Information, "")

                MsgBox("Para el buen funcionamiento de los reportes es necesario que se registren los DSN correspondientes.  Para realizar este proceso diríjase al icono DSN que se encuentra en el escritorio ", MsgBoxStyle.Information, "")

                Application.Exit()
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

                Application.Exit()

            End If
            Me.Close()
        Else
            MsgBox("Todos los campos son obligatorios")
        End If
    End Sub

    Private Sub cmdAceptar_Click(sender As System.Object, e As System.EventArgs) Handles cmdAceptar.Click
        validacion()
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

    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)

    End Function

    Private Sub txtIATA_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs)

        If e.KeyChar.IsDigit(e.KeyChar) Then
            e.Handled = False
        ElseIf e.KeyChar.IsControl(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If

    End Sub

    Private Sub txtTelefono_TextChanged(sender As System.Object, e As System.EventArgs)

    End Sub

    Private Sub cboCiudad_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cboCiudad.SelectedIndexChanged

    End Sub

    Private Sub ChkOtraCiudad_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles ChkOtraCiudad.CheckedChanged
        If ChkOtraCiudad.CheckState = CheckState.Checked Then
            Me.txtCiudad.Enabled = True
            Me.txtCodDane.Enabled = True
            Me.cboCiudad.Enabled = False
        Else
            Me.txtCiudad.Enabled = False
            Me.txtCodDane.Enabled = False
            Me.cboCiudad.Enabled = True
        End If
    End Sub

    Private Sub txtWeb_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtWeb.TextChanged

    End Sub

    Private Sub txtNombre_Validating(sender As System.Object, e As System.ComponentModel.CancelEventArgs)
        If txtNombre.Text = "" Then
            ErrorProvider1.SetError(txtNombre, "Dato Obligatorio")
            txtNombre.Focus()
        End If
    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        validacion()

    End Sub

    Private Sub txtDireccion_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtDireccion.TextChanged

    End Sub

    Private Sub FrmRptAnalisisOfPortfolio1_Load(sender As System.Object, e As System.EventArgs)

    End Sub

End Class