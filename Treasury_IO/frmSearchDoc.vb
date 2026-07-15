Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared
Namespace Treasury_IO
    Public Class frmSearchDoc
        'Inherits System.Windows.Forms.Form
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private mArrOptions As ArrayList
        Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Private mdsDocumentNumber As DataSet

        Public Enum TipoDocEnum
            Factura_de_Venta = 1
            Nota_Debito = 2
            Nota_Credito = 3
            Recibo_de_Caja = 4
            Egreso = 5
        End Enum
        Private mtipoDoc As TipoDocEnum
        Friend WithEvents pnlHeader As System.Windows.Forms.Panel
        Friend WithEvents pnlPrinter As System.Windows.Forms.Panel
        Private mstrNumDoc As String
        Public Property NumDoc As String
            Get
                Return mstrNumDoc
            End Get
            Set(value As String)
                mstrNumDoc = value
            End Set
        End Property
        Public Property tipoDoc As TipoDocEnum
            Get
                Return mtipoDoc
            End Get
            Set(value As TipoDocEnum)
                mtipoDoc = value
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
        Private mintRowCount As Integer
        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSearchDoc))
            Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
            Me.pnlHeader = New System.Windows.Forms.Panel()
            Me.pnlPrinter = New System.Windows.Forms.Panel()
            Me.SuspendLayout()
            '
            'lblTituloControl
            '
            '            Me.lblTituloControl.Size = New System.Drawing.Size(879, 32)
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
            'PrintViewer
            '
            Me.PrintViewer.ActiveViewIndex = -1
            Me.PrintViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.PrintViewer.Cursor = System.Windows.Forms.Cursors.Default
            Me.PrintViewer.DisplayBackgroundEdge = False
            Me.PrintViewer.DisplayToolbar = False
            Me.PrintViewer.Dock = System.Windows.Forms.DockStyle.Fill
            Me.PrintViewer.Location = New System.Drawing.Point(8, 0)
            Me.PrintViewer.Name = "PrintViewer"
            Me.PrintViewer.SelectionFormula = ""
            Me.PrintViewer.ShowCloseButton = False
            Me.PrintViewer.ShowExportButton = False
            Me.PrintViewer.ShowGroupTreeButton = False
            Me.PrintViewer.ShowPrintButton = False
            Me.PrintViewer.ShowRefreshButton = False
            Me.PrintViewer.Size = New System.Drawing.Size(951, 540)
            Me.PrintViewer.TabIndex = 1
            '
            'pnlHeader
            '
            Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlHeader.Location = New System.Drawing.Point(0, 56)
            Me.pnlHeader.Name = "pnlHeader"
            Me.pnlHeader.Size = New System.Drawing.Size(879, 34)
            Me.pnlHeader.TabIndex = 10
            '
            'pnlPrinter
            '
            Me.pnlPrinter.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlPrinter.Location = New System.Drawing.Point(0, 90)
            Me.pnlPrinter.Name = "pnlPrinter"
            Me.pnlPrinter.Size = New System.Drawing.Size(879, 578)
            Me.pnlPrinter.TabIndex = 11
            '
            'frmSearchDoc
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.pnlPrinter)
            Me.Controls.Add(Me.pnlHeader)
            Me.Name = "frmSearchDoc"
            Me.Size = New System.Drawing.Size(879, 668)
            Me.Controls.SetChildIndex(Me.pnlHeader, 0)
            Me.Controls.SetChildIndex(Me.pnlPrinter, 0)
            Me.ResumeLayout(False)

        End Sub

#End Region


        Private Sub frmTRM_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateNavigation()

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

            gTlbSaveToolBarState(Me.Name)

            Me.pnlPrinter.Controls.Add(Me.PrintViewer)


            Select Case tipoDoc
                Case TipoDocEnum.Factura_de_Venta
                    Dim frmPrint As New Billing_IO.Billing_IO.frmFPrint
                    frmPrint.NumeroFacturaGenerada = Me.mstrNumDoc
                    AddHandler frmPrint.CargarReporte, AddressOf PrintDocumentInvoice

                    frmPrint.Dock = DockStyle.Fill
                    Me.pnlHeader.Controls.Add(frmPrint)
                Case TipoDocEnum.Egreso
                Case TipoDocEnum.Nota_Credito
                    Dim frmPrint As New Notes.Notes.frmNotesPrint
                    frmPrint.NumeroNote = Me.mstrNumDoc

                    AddHandler frmPrint.CargarReporte, AddressOf PrintDocumentNotes
                    frmPrint.Dock = DockStyle.Fill
                    Me.pnlHeader.Controls.Add(frmPrint)
                Case TipoDocEnum.Nota_Debito
                    Dim frmPrint As New Notes.Notes.OtherNotesDPrint
                    frmPrint.NoteNumber = Me.mstrNumDoc

                    AddHandler frmPrint.CargarReporte, AddressOf PrintDocumentNotesD
                    frmPrint.Dock = DockStyle.Fill
                    Me.pnlHeader.Controls.Add(frmPrint)
                Case TipoDocEnum.Recibo_de_Caja
                    Dim frmPrint As New Treasury_IO.RCPrint
                    frmPrint.NumeroRC = Me.mstrNumDoc
                    AddHandler frmPrint.CargarReporte, AddressOf PrintDocumentRC
                    frmPrint.Dock = DockStyle.Fill
                    Me.pnlHeader.Controls.Add(frmPrint)
            End Select

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 ' Buscar
                Case 5 'Nuevo
                Case 6 'Editar
                Case 7 'Grabar

                Case 10 'Salir
                    gTlbActivatedEdition()
                    gTlbActivateNavigation()
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
   

        Private Sub btnOK_Click(sender As System.Object, e As System.EventArgs)
            ListGrilla()
        End Sub

        Sub ListGrilla()
            Dim objConcepts As New AccountingDocuments.clsDocuments
            Dim dsConcepts As DataSet

            Try
                objConcepts.UdlFileName = gstrBackOfficeUDLName
                objConcepts.AccountDocumentType = 0
                objConcepts.AgencyBranchID = 0
                objConcepts.DocumentNumber = 0
                dsConcepts = objConcepts.List

                mintRowCount = dsConcepts.Tables(0).Rows.Count - 1

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objConcepts = Nothing
                dsConcepts = Nothing
            End Try
        End Sub

        Private Function PrintDocumentInvoice(ByVal Report As Integra_Report.Integra_report.ReportDocument)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            NamePaper = PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName
            If NamePaper = "Amadeus" Then
                Me.PrintViewer.DisplayToolbar = True
                PrintViewer.ReportSource = Report
                PrintViewer.ParameterFieldInfo = Report.ParameterFields
            Else
                Me.PrintViewer.DisplayToolbar = False
                PrintViewer.ShowGotoPageButton = False
                PrintViewer.ShowGroupTreeButton = False
                PrintViewer.ShowZoomButton = True
                PrintViewer.ReportSource = Report
                PrintViewer.ParameterFieldInfo = Report.ParameterFields
            End If
        End Function
        Private Function PrintDocumentRC(ByVal Report As Integra_Report.Integra_report.ReportDocument)
            Me.PrintViewer.DisplayToolbar = False
            PrintViewer.ShowGotoPageButton = False
            PrintViewer.ShowGroupTreeButton = False
            PrintViewer.ShowZoomButton = True
            PrintViewer.ReportSource = Report
            PrintViewer.ParameterFieldInfo = Report.ParameterFields
        End Function
        Private Function PrintDocumentNotes(ByVal Report As Integra_Report.Integra_report.ReportDocument)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String

            Me.PrintViewer.ReportSource = Report
            Me.PrintViewer.ParameterFieldInfo = Report.ParameterFields
            Me.PrintViewer.DisplayToolbar = True


        End Function
        Private Function PrintDocumentNotesD(ByVal Report As Integra_Report.Integra_report.ReportDocument)
            Me.PrintViewer.ParameterFieldInfo = Report.ParameterFields
            Me.PrintViewer.ReportSource = Report
            Me.PrintViewer.DisplayToolbar = False
        End Function
    End Class
End Namespace

