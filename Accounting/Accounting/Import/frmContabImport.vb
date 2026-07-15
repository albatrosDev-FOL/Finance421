Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Accounting
    Public Class frmContabImport
        'Inherits IntegraMenuUserC.IntegraForm

        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)

        Private frmPrim As frmMain
        Private objParameters As Collection
        Friend WithEvents CachedrptUniviajes1 As BackOffice.CachedrptUniviajes
        Friend WithEvents CachedrptUniviajes2 As BackOffice.CachedrptUniviajes
        Private objImport As ImportAccounting.clsImportC

#Region " Windows Form Designer generated code "

        Public Sub New()
            MyBase.New()

            'This call is required by the Windows Form Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

        End Sub

        'Form overrides dispose to clean up the component list.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        Friend WithEvents cmdValores As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtArchivo As System.Windows.Forms.TextBox
        Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
        Friend WithEvents cmdBuscar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents cmdProcesar As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmContabImport))
            Me.cmdValores = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtArchivo = New System.Windows.Forms.TextBox()
            Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
            Me.cmdBuscar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.cmdProcesar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.CachedrptUniviajes1 = New BackOffice.CachedrptUniviajes()
            Me.CachedrptUniviajes2 = New BackOffice.CachedrptUniviajes()
            Me.SuspendLayout()
            '
            'imageList1
            '
            Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
            Me.imageList1.Images.SetKeyName(0, "add.png")
            Me.imageList1.Images.SetKeyName(1, "back.png")
            Me.imageList1.Images.SetKeyName(2, "cancel.png")
            Me.imageList1.Images.SetKeyName(3, "delete.png")
            Me.imageList1.Images.SetKeyName(4, "edit.png")
            Me.imageList1.Images.SetKeyName(5, "i.png")
            Me.imageList1.Images.SetKeyName(6, "next.png")
            Me.imageList1.Images.SetKeyName(7, "play.png")
            Me.imageList1.Images.SetKeyName(8, "save.png")
            Me.imageList1.Images.SetKeyName(9, "search.png")
            Me.imageList1.Images.SetKeyName(10, "settings.png")
            '
            'cmdValores
            '
            Me.cmdValores.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdValores.Location = New System.Drawing.Point(12, 126)
            Me.cmdValores.Name = "cmdValores"
            Me.cmdValores.Size = New System.Drawing.Size(376, 26)
            Me.cmdValores.TabIndex = 4
            Me.cmdValores.Text = "Obtener Valores de Códigos Autonuméricos"
            '
            'txtArchivo
            '
            Me.txtArchivo.Enabled = False
            Me.txtArchivo.Location = New System.Drawing.Point(12, 68)
            Me.txtArchivo.Name = "txtArchivo"
            Me.txtArchivo.Size = New System.Drawing.Size(331, 20)
            Me.txtArchivo.TabIndex = 1
            '
            'cmdBuscar
            '
            Me.cmdBuscar.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdBuscar.Location = New System.Drawing.Point(345, 67)
            Me.cmdBuscar.Name = "cmdBuscar"
            Me.cmdBuscar.Size = New System.Drawing.Size(43, 23)
            Me.cmdBuscar.TabIndex = 2
            Me.cmdBuscar.Text = "..."
            '
            'cmdProcesar
            '
            Me.cmdProcesar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdProcesar.Location = New System.Drawing.Point(12, 94)
            Me.cmdProcesar.Name = "cmdProcesar"
            Me.cmdProcesar.Size = New System.Drawing.Size(376, 26)
            Me.cmdProcesar.TabIndex = 3
            Me.cmdProcesar.Text = "Procesar Archivo"
            '
            'frmContabImport
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.cmdProcesar)
            Me.Controls.Add(Me.cmdBuscar)
            Me.Controls.Add(Me.txtArchivo)
            Me.Controls.Add(Me.cmdValores)
            Me.Name = "frmContabImport"
            Me.Size = New System.Drawing.Size(399, 158)
            Me.Controls.SetChildIndex(Me.cmdValores, 0)
            Me.Controls.SetChildIndex(Me.txtArchivo, 0)
            Me.Controls.SetChildIndex(Me.cmdBuscar, 0)
            Me.Controls.SetChildIndex(Me.cmdProcesar, 0)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private Sub frmContabImport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar


        End Sub

        Private Sub cmdProcesar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdProcesar.Click

            If Len(Me.txtArchivo.Text) > 0 Then

                objImport = New ImportAccounting.clsImportC

                objImport.Archivo = Me.txtArchivo.Text
                objImport.Usuario = gstrUsuario
                objImport.udlFile = gstrBackOfficeUDLName

                If objImport.LoadC() Then

                    Dim dsData As New DataSet
                    dsData = objImport.Resultado

                    If objImport.SError Then

                        Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                        Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                        rptReport.Load(
                            Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptErrorImport.rpt")

                        tbCurrent = rptReport.Database.Tables(0)
                        tbCurrent.SetDataSource(dsData.Tables(0))

                        Dim objfrmReportView As frmReportView
                        objfrmReportView = New frmReportView
                        objfrmReportView.Tittle = Me.Tittle
                        objfrmReportView.Source = rptReport
                        objfrmReportView.Show()

                    Else

                        Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                        Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                        rptReport.Load(
                            Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptContabilizado.rpt")

                        tbCurrent = rptReport.Database.Tables(0)
                        tbCurrent.SetDataSource(dsData.Tables(0))

                        Dim objfrmReportView As frmReportView
                        objfrmReportView = New frmReportView
                        objfrmReportView.Tittle = Me.Tittle
                        objfrmReportView.Source = rptReport
                        objfrmReportView.Show()

                    End If


                End If

            End If

        End Sub

        Private Sub cmdBuscar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdBuscar.Click

            Dim strArchivo As String = ""

            OpenFileDialog1.InitialDirectory = "c:\"
            OpenFileDialog1.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"
            OpenFileDialog1.FilterIndex = 2
            OpenFileDialog1.RestoreDirectory = True
            If OpenFileDialog1.ShowDialog() = DialogResult.OK Then

                Me.txtArchivo.Text = OpenFileDialog1.FileName.ToString

            End If

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
                    ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True    'salvar
                    ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True    'deshacer
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub cmdValores_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdValores.Click

            Dim dsValores As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ValImpoContab"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            'objParameters = New Collection

            If objDatabase.ExecuteSP() Then

                dsValores = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(
                   Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptValImpo.rpt")


                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsValores.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
                objfrmReportView = Nothing

            Else

                MsgBox("Error al generar el reporte " + objDatabase.ErrorNumber.ToString + _
                        objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing


        End Sub


    End Class

End Namespace
