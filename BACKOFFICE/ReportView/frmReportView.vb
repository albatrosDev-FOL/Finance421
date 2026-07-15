Imports CrystalDecisions.CrystalReports.Engine
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared
Imports System.Runtime.InteropServices
Imports System.IO

Namespace Backoffice
    Public Class frmReportView
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
        'IntegraMenuUserC.ContainerUFReportView

        'CJaramillo [EB]
        Private PDFFile As Byte()
        Private fileName As String
        Public Property FileNameEB() As String
            Get
                Return fileName
            End Get
            Set(ByVal value As String)
                fileName = value
            End Set
        End Property
        Private generarPDFEB As Boolean = False
        Public Property GenerarPDF() As Boolean
            Get
                Return generarPDFEB
            End Get
            Set(ByVal value As Boolean)
                generarPDFEB = value
            End Set
        End Property

        Private rptSource As New Integra_Report.Integra_report.ReportDocument
        Private rptSourceClass As New Integra_Report.Integra_report.ReportClass
        Private rptParameters As CrystalDecisions.Shared.ParameterFields
        Private WithEvents crvReportView As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Private _enableOnlyPdf As Boolean = False
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        'Public WithEvents imageList1 As System.Windows.Forms.ImageList
        Friend WithEvents Panel2 As System.Windows.Forms.Panel
        Friend WithEvents Panel3 As System.Windows.Forms.Panel
        Private WithEvents tlbPrincipal As System.Windows.Forms.ToolStrip
        Private WithEvents tlbcmdExit As System.Windows.Forms.ToolStripButton
        Friend WithEvents lblTituloControl As IntegraMenuUserC.uscLabel
        Friend WithEvents Panel4 As Panel
        Friend WithEvents cmdPrint As IntegraMenuUserC.uscIntegraBoton
        Private mTipoRep As TipoRep
        Public Enum TipoRep
            ReportDocument
            ReportClass
        End Enum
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
        Friend WithEvents btnExportar As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmReportView))
        Me.btnExportar = New IntegraMenuUserC.uscIntegraBoton()
        Me.crvReportView = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.tlbPrincipal = New System.Windows.Forms.ToolStrip()
        Me.tlbcmdExit = New System.Windows.Forms.ToolStripButton()
        Me.lblTituloControl = New IntegraMenuUserC.uscLabel()
        Me.cmdPrint = New IntegraMenuUserC.uscIntegraBoton()
        Me.Panel1.SuspendLayout
        Me.Panel4.SuspendLayout
        Me.Panel2.SuspendLayout
        Me.Panel3.SuspendLayout
        Me.tlbPrincipal.SuspendLayout
        Me.SuspendLayout
        '
        'imageList1
        '
        'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"),System.Windows.Forms.ImageListStreamer)
        'Me.imageList1.Images.SetKeyName(0, "add.png")
        'Me.imageList1.Images.SetKeyName(1, "back.png")
        'Me.imageList1.Images.SetKeyName(2, "cancel.png")
        'Me.imageList1.Images.SetKeyName(3, "delete.png")
        'Me.imageList1.Images.SetKeyName(4, "edit.png")
        'Me.imageList1.Images.SetKeyName(5, "i.png")
        'Me.imageList1.Images.SetKeyName(6, "next.png")
        'Me.imageList1.Images.SetKeyName(7, "play.png")
        'Me.imageList1.Images.SetKeyName(8, "save.png")
        'Me.imageList1.Images.SetKeyName(9, "search.png")
        'Me.imageList1.Images.SetKeyName(10, "settings.png")
        '
        'btnExportar
        '
        Me.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnExportar.Image = CType(resources.GetObject("btnExportar.Image"),System.Drawing.Image)
        Me.btnExportar.Location = New System.Drawing.Point(399, 0)
        Me.btnExportar.Name = "btnExportar"
        Me.btnExportar.Size = New System.Drawing.Size(37, 27)
        Me.btnExportar.TabIndex = 1
        '
        'crvReportView
        '
        Me.crvReportView.ActiveViewIndex = -1
        Me.crvReportView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.crvReportView.Cursor = System.Windows.Forms.Cursors.Default
        Me.crvReportView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.crvReportView.EnableRefresh = false
        Me.crvReportView.Location = New System.Drawing.Point(0, 0)
        Me.crvReportView.Name = "crvReportView"
        Me.crvReportView.ShowExportButton = false
        Me.crvReportView.ShowParameterPanelButton = false
        Me.crvReportView.ShowRefreshButton = false
        Me.crvReportView.Size = New System.Drawing.Size(795, 447)
        Me.crvReportView.TabIndex = 2
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(802, 450)
        Me.Panel1.TabIndex = 9
        '
        'Panel4
        '
        Me.Panel4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Panel4.Controls.Add(Me.cmdPrint)
        Me.Panel4.Controls.Add(Me.btnExportar)
        Me.Panel4.Controls.Add(Me.crvReportView)
        Me.Panel4.Location = New System.Drawing.Point(4, 3)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(795, 447)
        Me.Panel4.TabIndex = 3
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Panel3)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 40)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(802, 450)
        Me.Panel2.TabIndex = 10
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Panel1)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(802, 450)
        Me.Panel3.TabIndex = 12
        '
        'tlbPrincipal
        '
        Me.tlbPrincipal.AccessibleRole = System.Windows.Forms.AccessibleRole.Application
        Me.tlbPrincipal.AutoSize = false
        Me.tlbPrincipal.BackColor = System.Drawing.Color.LightSteelBlue
        Me.tlbPrincipal.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.tlbPrincipal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tlbcmdExit})
        Me.tlbPrincipal.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.tlbPrincipal.Location = New System.Drawing.Point(0, 24)
        Me.tlbPrincipal.Name = "tlbPrincipal"
        Me.tlbPrincipal.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tlbPrincipal.Size = New System.Drawing.Size(802, 32)
        Me.tlbPrincipal.TabIndex = 11
        Me.tlbPrincipal.Text = "toolStrip1"
        '
        'tlbcmdExit
        '
        Me.tlbcmdExit.AutoSize = false
        Me.tlbcmdExit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tlbcmdExit.Image = Global.BackOffice.My.Resources.Resources.ipod
        Me.tlbcmdExit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tlbcmdExit.Name = "tlbcmdExit"
        Me.tlbcmdExit.Size = New System.Drawing.Size(32, 32)
        Me.tlbcmdExit.Text = "Salir"
        '
        'lblTituloControl
        '
        Me.lblTituloControl.AutoSize = true
        Me.lblTituloControl.BackColor = System.Drawing.Color.LightSkyBlue
        Me.lblTituloControl.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblTituloControl.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTituloControl.Font = New System.Drawing.Font("Georgia", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.lblTituloControl.ForeColor = System.Drawing.Color.RoyalBlue
        Me.lblTituloControl.Location = New System.Drawing.Point(0, 0)
        Me.lblTituloControl.Name = "lblTituloControl"
        Me.lblTituloControl.Size = New System.Drawing.Size(802, 24)
        Me.lblTituloControl.TabIndex = 10
        Me.lblTituloControl.Text = "Titulo"
        Me.lblTituloControl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cmdPrint
        '
        Me.cmdPrint.Image = CType(resources.GetObject("cmdPrint.Image"),System.Drawing.Image)
        Me.cmdPrint.Location = New System.Drawing.Point(442, 3)
        Me.cmdPrint.Name = "cmdPrint"
        Me.cmdPrint.Size = New System.Drawing.Size(32, 24)
        Me.cmdPrint.TabIndex = 5
        Me.cmdPrint.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.cmdPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'frmReportView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.ClientSize = New System.Drawing.Size(802, 490)
        Me.Controls.Add(Me.Panel2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Location = New System.Drawing.Point(100, 100)
        Me.Name = "frmReportView"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Visor"
        Me.Controls.SetChildIndex(Me.Panel2, 0)
        Me.Panel1.ResumeLayout(false)
        Me.Panel4.ResumeLayout(false)
        Me.Panel2.ResumeLayout(false)
        Me.Panel3.ResumeLayout(false)
        Me.tlbPrincipal.ResumeLayout(false)
        Me.tlbPrincipal.PerformLayout
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

#End Region
        Private mstrTittle As String
        Private Sub frmReportView_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Me.MdiParent = Backoffice.frmMain
            'Me.Location = New Point(0, 0)
            Select Case Me.mTipoRep
                Case TipoRep.ReportClass
                    Me.crvReportView.ReportSource = Me.rptSourceClass
                Case TipoRep.ReportDocument
                    Me.crvReportView.ReportSource = Me.rptSource
            End Select
            Me.crvReportView.ParameterFieldInfo = Me.rptParameters
        End Sub

        ''' <summary>
        ''' Genera el reporte en PDF [CJaramillo] [EB]
        ''' </summary>
        ''' <param name="nombreArchivo"></param>
        ''' <param name="report"></param>
        Private Sub GeneratePDF(nombreArchivo As String, report As Integra_Report.Integra_report.ReportDocument)
            Try
                Dim bytes As Byte() = New Byte(-1) {}
                Dim rutaTemp As String = Configuration.ConfigurationManager.AppSettings("pdfpath").ToString()
                Dim rutaFile As String = Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & nombreArchivo & ".pdf"
                If (Not Directory.Exists(rutaTemp)) Then
                    Directory.CreateDirectory(rutaTemp)
                End If
                report.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, rutaFile)
                bytes = System.IO.File.ReadAllBytes(rutaFile)
                PDFFile = bytes
            Catch ex As Exception
                Throw ex
            End Try
        End Sub

        ''' <summary>
        ''' Retorna el archivo PDF generado en bytes
        ''' </summary>
        ''' <returns></returns>
        Public Function GetPDFFile() As Byte()
            'CJaramillo [EB] revisamos si dse debe o no generar el PDF
            If GenerarPDF Then
                crvReportView.Refresh()
                GeneratePDF(FileNameEB, rptSource)
                Return PDFFile
            End If

        End Function

        Public WriteOnly Property TipoReporte() As TipoRep
            Set(ByVal Value As TipoRep)
                Me.mTipoRep = Value
            End Set
        End Property
        Public Property Source() As ReportDocument
            Get

                Return rptSource
            End Get
            Set(ByVal Value As ReportDocument)
                Me.rptSource = Value
                Me.Parameters = Me.rptSource.ParameterFields
            End Set
        End Property
        Public Property SourceClass() As ReportClass
            Get

                Return rptSourceClass
            End Get
            Set(ByVal Value As ReportClass)
                Me.rptSourceClass = Value
                Me.Parameters = Me.rptSourceClass.ParameterFields
            End Set
        End Property

        Public WriteOnly Property Parameters() As CrystalDecisions.Shared.ParameterFields

            Set(ByVal Value As CrystalDecisions.Shared.ParameterFields)
                Me.rptParameters = Value
            End Set
        End Property
        Public Property EnableOnlyPdf() As Boolean
            Get
                Return _enableOnlyPdf
            End Get
            Set(ByVal Value As Boolean)
                _enableOnlyPdf = Value
            End Set
        End Property
        Public Property Tittle() As String
            Get
                Return mstrTittle
            End Get
            Set(ByVal Value As String)
                mstrTittle = Value
                Me.lblTituloControl.Text = mstrTittle
                Me.Text = mstrTittle
            End Set
        End Property

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir
                    Me.Close()

            End Select

        End Sub

        Private Sub btnExportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExportar.Click
            Try
                If (_enableOnlyPdf) Then
                    rptSource.ExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat
                    Dim savePdfDialog As New SaveFileDialog
                    savePdfDialog.Filter = "Formato Pdf|*.pdf"
                    If (savePdfDialog.ShowDialog() = DialogResult.OK) And (savePdfDialog.FileName.Trim().Length <> 0) Then
                        Dim fileName As String = savePdfDialog.FileName
                        If (fileName.IndexOf("pdf") = -1) Then
                            fileName = fileName & ".pdf"
                        End If
                        rptSource.ExportToDisk(ExportFormatType.PortableDocFormat, fileName)
                        MessageBox.Show("Exportacion Completa", "Reportes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If
                Else

                    Me.crvReportView.ExportReport()

                End If

            Catch ex As Exception
                MessageBox.Show("Imposible Exportar Reporte", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try


        End Sub

        Private Sub tlbcmdExit_Click(sender As System.Object, e As System.EventArgs) Handles tlbcmdExit.Click
            Me.Close()
        End Sub

        Private Sub cmdPrint_Click(sender As Object, e As EventArgs) Handles cmdPrint.Click
                Me.PrintDocument(Me.crvReportView.ReportSource, "Amadeus")
        End Sub
         '   
        ' Function PrintDocument (SOBRECARGA)
        ' Obj: Enviar a cola de impresion el reporte bajo un papel definido  
        ' report: Reporte a imprimir
        ' Paper: nombre papel a imprimir predefinido en la impresora
        '
        Private Function PrintDocument(ByVal report As ReportDocument, ByVal Paper As Object)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            NamePaper = PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName

            Dim Print As New PrintToPrint
            'Print.End_.Value = report.FormatEngine.GetLastPageNumber(New CrystalDecisions.Shared.ReportPageRequestContext) - 1
            Print.End_.Value = 1
            Print.ShowDialog()

            If Print.Ok Then
                If NamePaper = Print.PaperDefault Then
                    report.PrintOptions.PrinterName = Print.PrintDefault
                    report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                Else
                    If MsgBox("No existe el papel definido para impresión, o este no esta como defecto " &
                        Chr(13) & "Puede que la impresion no coincida con el formato, Realmente desea imprimir?", MsgBoxStyle.YesNo, "Papel No definido") = MsgBoxResult.Yes Then
                        report.PrintOptions.PrinterName = Print.PrintDefault
                        report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                    End If

                End If


            End If

        End Function
    End Class

End Namespace
