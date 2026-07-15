Imports DB_Component_V2
Imports LogAuditoria
Imports PUser
Imports System.Configuration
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
Imports System.ComponentModel
Imports System.Xml.Linq
Namespace AITM
    Public Module Initial
#Region "Methodos"
        Private tablaServidores As System.Data.DataTable
        Private servidores As SqlDataSourceEnumerator

        Public Sub Main(ByVal CmdArgs() As String)
            Dim strCadenaBOS As String = ""
            Dim strCadenaAut As String = ""
            Dim strPathDlls As String = ""
            Dim strPathReports As String = ""
            Dim strPathReportsShorts As String = ""
            Dim strUser As String = ""
            Dim strPWD As String = ""
            Dim strDSN As String = ""

            strCadenaBOS = System.Configuration.ConfigurationManager.AppSettings("ConexBOS").ToString
            strCadenaAut = System.Configuration.ConfigurationManager.AppSettings("ConexAut").ToString
            strPathDlls = System.Configuration.ConfigurationManager.AppSettings("PathDlls").ToString
            strPathReports = System.Configuration.ConfigurationManager.AppSettings("PathReports").ToString
            strPathReportsShorts = System.Configuration.ConfigurationManager.AppSettings("PathReportsShorts").ToString
            strUser = System.Configuration.ConfigurationManager.AppSettings("UserID").ToString
            strPWD = System.Configuration.ConfigurationManager.AppSettings("PWD").ToString
            strDSN = System.Configuration.ConfigurationManager.AppSettings("DSN").ToString

            Dim a As New Integra_Base.Integra_Base.Encriptar
            a.DesEncriptarCadena("A6iMdHiPq$C.8Wi0_2j0-m!rA_jgZbbOc,fENV{pCJ)ra9¿sb=cb8mFLK9Te|l#iQ-k1A¿m7Isr a4E*P$KKD8E5")
            a.EncriptarCadena("Data Source=BOGDRGONZALEZ\SQL2012\;Initial Catalog=BackOffice;User ID=sa;PWD=SQL2012.;")
            a.EncriptarCadena("Data Source=BOGDRGONZALEZ\SQL2012;Initial Catalog=Autenticacion;User ID=sa;PWD=SQL2012.;")
            'Data Source=10.200.243.200\INTEGRA;Initial Catalog=BackOffice;User ID=sa;PWD=MDEZ12156*;

            If String.IsNullOrEmpty(strCadenaBOS) Or _
               String.IsNullOrEmpty(strCadenaAut) Or _
                String.IsNullOrEmpty(strPathDlls) Or _
                 String.IsNullOrEmpty(strPathReports) Or _
                  String.IsNullOrEmpty(strPathReportsShorts) Or _
                  String.IsNullOrEmpty(strUser) Or _
                  String.IsNullOrEmpty(strPWD) Or _
                  String.IsNullOrEmpty(strDSN) Then
                Dim result As Windows.Forms.DialogResult

                result = MessageBox.Show("Integra 1.0.2.0 no ha sido configurado correctamente para ejecutarse o es la primera vez que ejecuta Integra 1.0.2.0" & vbNewLine & _
                      "¿Desea Configurar Integra 1.0.2.0 en este momento?", "Configuración Integra 1.0.2.0", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If result = DialogResult.Yes Then
                    Dim objFormCadena As New IntegraConfiguration.frmConex

                    'Esta linea se activa solo para debug y se digita la ruta local
                    objFormCadena.init("D:\Proyectos\TS\BOS_INTEGRA_1020\IntegraSolution\AITM\app.config", "")



                    'Esta linea se activa solo para release
                    'objFormCadena.init(Application.StartupPath & "\AITM.exe.config", "")

                    AddHandler objFormCadena.Salir, AddressOf Salir
                    'AddHandler objFormCadena, AddressOf Salir
                    objFormCadena.ShowDialog()
                Else
                    End
                End If
            Else
                Dim args As String() = {}
                BackOffice.Backoffice.General.Main(args)
            End If

        End Sub
        Public Sub Salir()
            End
        End Sub
       
       
#End Region
    End Module
End Namespace


