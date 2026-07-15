Imports CrystalDecisions.CrystalReports.Engine
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared
Imports System.Runtime.InteropServices
Imports System.IO
Imports System.ComponentModel

Namespace Backoffice
    Public Class frmReportView1
        ' Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF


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
        Friend WithEvents ImageList11 As System.Windows.Forms.ImageList
        Private WithEvents crvReportView As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents cmdPrint As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnExportar As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmReportView1))
            Me.btnExportar = New IntegraMenuUserC.uscIntegraBoton()
            Me.crvReportView = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.cmdPrint = New IntegraMenuUserC.uscIntegraBoton()
            Me.Panel1.SuspendLayout()
            Me.SuspendLayout()
            '
            'btnExportar
            '
            Me.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.btnExportar.Image = CType(resources.GetObject("btnExportar.Image"), System.Drawing.Image)
            Me.btnExportar.Location = New System.Drawing.Point(524, 5)
            Me.btnExportar.Margin = New System.Windows.Forms.Padding(4)
            Me.btnExportar.Name = "btnExportar"
            Me.btnExportar.Size = New System.Drawing.Size(32, 31)
            Me.btnExportar.TabIndex = 2
            '
            'crvReportView
            '
            Me.crvReportView.ActiveViewIndex = -1
            Me.crvReportView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.crvReportView.Cursor = System.Windows.Forms.Cursors.Default
            Me.crvReportView.Dock = System.Windows.Forms.DockStyle.Fill
            Me.crvReportView.Location = New System.Drawing.Point(0, 0)
            Me.crvReportView.Margin = New System.Windows.Forms.Padding(4)
            Me.crvReportView.Name = "crvReportView"
            Me.crvReportView.ShowExportButton = False
            Me.crvReportView.ShowPrintButton = False
            Me.crvReportView.ShowRefreshButton = False
            Me.crvReportView.Size = New System.Drawing.Size(1059, 506)
            Me.crvReportView.TabIndex = 3
            Me.crvReportView.ToolPanelWidth = 267
            '
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.cmdPrint)
            Me.Panel1.Controls.Add(Me.btnExportar)
            Me.Panel1.Controls.Add(Me.crvReportView)
            Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel1.Location = New System.Drawing.Point(0, 75)
            Me.Panel1.Margin = New System.Windows.Forms.Padding(4)
            Me.Panel1.Name = "Panel1"
            Me.Panel1.Size = New System.Drawing.Size(1059, 506)
            Me.Panel1.TabIndex = 13
            '
            'cmdPrint
            '
            Me.cmdPrint.Image = CType(resources.GetObject("cmdPrint.Image"), System.Drawing.Image)
            Me.cmdPrint.Location = New System.Drawing.Point(564, 5)
            Me.cmdPrint.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdPrint.Name = "cmdPrint"
            Me.cmdPrint.Size = New System.Drawing.Size(43, 31)
            Me.cmdPrint.TabIndex = 4
            Me.cmdPrint.TextAlign = System.Drawing.ContentAlignment.TopLeft
            Me.cmdPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
            '
            'frmReportView1
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.ClientSize = New System.Drawing.Size(1059, 581)
            Me.Controls.Add(Me.Panel1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
            Me.Margin = New System.Windows.Forms.Padding(4)
            Me.Name = "frmReportView1"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Impresion"
            Me.Controls.SetChildIndex(Me.Panel1, 0)
            Me.Panel1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Private rptSource As New Integra_Report.Integra_report.ReportDocument
        Private rptParameters As CrystalDecisions.Shared.ParameterFields
        Private _enableOnlyPdf As Boolean = False
        Private mstrTittle As String
#End Region

#Region "Properties"
        Public Property Tittle() As String
            Get
                Return mstrTittle
            End Get
            Set(ByVal Value As String)
                mstrTittle = Value
                'Me.lblTituloControl.Text = mstrTittle
            End Set
        End Property
        Public WriteOnly Property Parameters() As CrystalDecisions.Shared.ParameterFields

            Set(ByVal Value As CrystalDecisions.Shared.ParameterFields)
                Me.rptParameters = Value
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
        Public Property EnableOnlyPdf() As Boolean
            Get
                Return _enableOnlyPdf
            End Get
            Set(ByVal Value As Boolean)
                _enableOnlyPdf = Value
            End Set
        End Property

#End Region

        Private Sub frmReportView1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Me.crvReportView.ReportSource = rptSource
            'Me.crvReportView.RefreshReport()
            Me.crvReportView.ReportSource = Me.rptSource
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
                Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, nombreArchivo, ex.Source.ToString)
                    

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

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    Me.Close()
            End Select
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

        Private Sub tlbcmdExit_Click(sender As System.Object, e As System.EventArgs)
            Me.Close()
        End Sub

        Private Sub cmdPrint_Click(sender As Object, e As EventArgs) Handles cmdPrint.Click
            Me.PrintDocument(Me.crvReportView.ReportSource, "Amadeus")
        End Sub
    End Class

End Namespace


