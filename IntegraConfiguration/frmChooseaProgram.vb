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
Imports System.Xml.Linq
Imports System.Windows
Imports IntegraGlobalVars
Imports System.Threading
Imports System.ServiceProcess
Imports System.Net
Public Class frmChooseaProgram
    Public Event Salir()
    Private mstrCadenaBOs As String
    Private mstrCadenaAut As String
    Private blnA As Boolean
    Public Property CadenaAut As String
        Get
            Return mstrCadenaAut
        End Get
        Set(value As String)
            mstrCadenaAut = value
        End Set
    End Property
    Public Property CadenaBOs As String
        Get
            Return mstrCadenaBOs
        End Get
        Set(value As String)
            mstrCadenaBOs = value
        End Set
    End Property
    Private Sub btnAceptar_Click(sender As System.Object, e As System.EventArgs) Handles btnAceptar.Click
        Try
            If chkRobot.CheckState = CheckState.Checked Then
                Me.Hide()
                Try
                    Dim myproc As Process
                    myproc = New Process()

                    'No se lanza un evento cuando el programa sale 
                    myproc.EnableRaisingEvents = False

                    'Creo la info del proceso 
                    Dim strRutaSetupRobot As String
                    strRutaSetupRobot = Application.StartupPath & "\Other\Robot\Setup.exe"

                    'Dim psi As ProcessStartInfo = New ProcessStartInfo("C:\Projects\AITM20\.NET\IntegraSolution\IntegraMenu\bin\Debug\Others\Robot\Setup.exe", "/quiet /norestart")
                    Dim psi As ProcessStartInfo = New ProcessStartInfo(strRutaSetupRobot, "/quiet /norestart")
                    myproc.StartInfo = psi
                    'comienza 
                    myproc.Start()


                    'Esto previene que traten de cerrar antes de que se haya abierto 
                    myproc.WaitForExit()

                    Me.Show()
                    MsgBox("Robot documentador ha sido instalado con exito!", MsgBoxStyle.OkOnly, "Exito!")
                    Me.SaveConfigs(Environment.GetFolderPath(System.Environment.SpecialFolder.ProgramFilesX86) & "\Amadeus\Lector AIR-Sabre\Robot.exe.config")
                    Dim frmPaths As New IntegraMenuUserC.frmConfig
                    frmPaths.CadenaAut = mstrCadenaBOs
                    frmPaths.Ruta = Environment.GetFolderPath(System.Environment.SpecialFolder.ProgramFilesX86) & "\Amadeus\Lector AIR-Sabre"
                    frmPaths.ShowDialog()


                    Dim cnn As New System.Data.SqlClient.SqlConnection(Me.mstrCadenaAut)
                    cnn.Open()

                    Dim strSQl As String = "INSERT INTO [Autenticacion].[dbo].[Aut_Application] ([CodeApp],[Name],[Description])VALUES(9995,'Robot','Already Installed')"
                    Dim cmd As New System.Data.SqlClient.SqlCommand(strSQl, cnn)
                    Dim dsdatos As New DataSet
                    Dim cDA As New System.Data.SqlClient.SqlDataAdapter(cmd)
                    cDA.Fill(dsdatos)
                    cnn.Close()

                Catch ex As Exception

                    RaiseEvent Salir()
                    Me.Close()
                End Try
            End If



            If chkScript.CheckState = CheckState.Checked Then
                Me.Hide()
                Try
                    Dim myproc As Process
                    myproc = New Process()

                    'No se lanza un evento cuando el programa sale 
                    myproc.EnableRaisingEvents = False

                    'Creo la info del proceso 
                    Dim strRutaSetupMisc As String
                    strRutaSetupMisc = Application.StartupPath & "\Other\Misc\Setup.exe"
                    Dim psi As ProcessStartInfo = New ProcessStartInfo(strRutaSetupMisc, "/quiet /norestart")
                    myproc.StartInfo = psi
                    'comienza 
                    Try
                        myproc.Start()
                    Catch ex As Exception

                    End Try

                    'Esto previene que traten de cerrar antes de que se haya abierto 
                    myproc.WaitForExit()

                    Me.Show()
                    MsgBox("Script Amadeus Miscelaneos ha sido instalado con exito!", MsgBoxStyle.OkOnly, "Exito!")
                    Me.SaveConfigs(Environment.GetFolderPath(System.Environment.SpecialFolder.ProgramFilesX86) & "\Amadeus\Miscelaneos\Miscelaneos.exe.config")




                Catch ex As Exception
                    RaiseEvent Salir()
                    Me.Close()
                End Try
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            MsgBox(ex.InnerException)
        End Try

        Me.Close()


    End Sub
    Private Sub SaveConfigs(ByVal url As String)
        Dim WebConfig As XDocument = XDocument.Load(url)
        WebConfig = XDocument.Parse(WebConfig.ToString())
        Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())
        Dim xelement As XElement = xelement.Load(url)
        Dim appConfig As IEnumerable(Of XElement) = xelement.Elements()



        For Each appset As XElement In xd.Descendants("configuration").Descendants("connectionStrings").Elements
            Select Case appset.FirstAttribute.Value.ToString
                Case "dbDocAut"
                    appset.Attribute("connectionString").Value = Me.mstrCadenaBOs
                Case "SqlConnectionStringBackoffice"
                    appset.Attribute("connectionString").Value = Me.mstrCadenaBOs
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
    Private Sub frmChooseaProgram_Load(sender As Object, e As System.EventArgs) Handles Me.Load


    End Sub



    Private Sub chkRobot_MouseEnter(sender As System.Object, e As System.EventArgs) Handles chkRobot.MouseEnter
        Me.tlpPrograms.SetToolTip(Me.chkRobot, "El Robot se debe instalar" & vbCrLf & "en la máquina donde caen" & vbCrLf & "los Airs de Amadeus y/o Fil" & vbCrLf & "de Sabre. Recuerde que para" & vbCrLf & "Amadeus debe tener el" & vbCrLf & "Proprinter Instalado.")
    End Sub

    Private Sub chkScript_MouseEnter(sender As System.Object, e As System.EventArgs) Handles chkScript.MouseEnter
        Me.tlpPrograms.SetToolTip(Me.chkScript, "El Script de Miscelaneos se " & vbCrLf & "debe instalar en la máquina" & vbCrLf & "que tenga pantalla de " & vbCrLf & "Amadeus Selling Platform.")
    End Sub


    Private Sub chkRobot_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles chkRobot.CheckedChanged

        Dim cnn As New System.Data.SqlClient.SqlConnection(Me.mstrCadenaAut)
        cnn.Open()
        Dim blnResult As Boolean
        Try
            Dim strSQl As String = "Select * from Aut_Application Where CodeApp = 9995"
            Dim cmd As New System.Data.SqlClient.SqlCommand(strSQl, cnn)
            Dim dsdatos As New DataSet
            Dim cDA As New System.Data.SqlClient.SqlDataAdapter(cmd)
            cDA.Fill(dsdatos)
            If Not IsNothing(dsdatos) Then
                If dsdatos.Tables.Count > 0 Then
                    If dsdatos.Tables(0).Rows.Count = 1 Then
                        blnResult = True
                    End If
                End If
            End If
            cnn.Close()
        Catch ex As Exception

        End Try
        If blnResult Then
            If Not blnA Then
                MessageBox.Show("Ya tiene instalado el robot Documentador en otra máquina, solo debe haber una instalación del Robot." & vbNewLine & _
                                                            "El robot Documentador no se instalará en esta máquina", "Configuración Finance 2.0", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            blnA = True
            chkRobot.CheckState = CheckState.Unchecked

        Else
            If chkRobot.CheckState = CheckState.Checked Then
                Dim ctl As ServiceController = ServiceController.GetServices().FirstOrDefault(Function(s) s.ServiceName = "AmadeusProPrinter")
                If ctl Is Nothing Then
                    Dim result As Windows.Forms.DialogResult
                    result = MessageBox.Show("Esta máquina no tiene Amadeus ProPrinter Instalado." & vbNewLine & _
                                             "Amadeus ProPrinter es requerido para que genere" & vbNewLine & _
                                             "los archivos tipo AIR necesarios para el robot Documentador" & vbNewLine & _
                                             "¿Desea Instalar el Robot Documentador?", "Configuración Finance 2.0", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    If result = DialogResult.Yes Then
                        chkRobot.CheckState = CheckState.Checked
                    Else
                        chkRobot.CheckState = CheckState.Unchecked
                    End If
                Else
                    chkRobot.CheckState = CheckState.Checked
                End If
            End If
        End If


    End Sub
End Class