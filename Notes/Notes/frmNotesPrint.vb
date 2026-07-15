Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System
Imports System.Drawing.Printing
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.Drawing
Imports System.IO

Namespace Notes
    Public Class frmNotesPrint
        Inherits IntegraMenuUserC.ucIntegraBase

#Region " Variables de modulo"


        Private oNotes As New Billing.clsNote
        Private dsNote As DataSet
        Private dsDetaNote As DataSet
        Private dsTaxesNote As DataSet
        Private bosearch As Boolean
        Private objCustomer As Customer.clsCustomer
        Private ItineraryRee() As DataTable
        Private TaxesTicket As DataSet
        'Dim TicketRee As DataTable
        Private TicketRee As DataRow
        Private IndiceIt As Integer
        Private IndiceTk As Integer
        Private drItine As DataRow
        Private ItineraryRe As Boolean

        Public Event Desechar(ByVal TagID As Integer)
        Public Event CargarReporte(ByVal Report As Integra_Report.Integra_report.ReportDocument)
        Private mintNotesID As Integer
        Private mintRowCount As Integer
        Private dtSupplier As System.Data.DataTable
        Private dsListSuppliers As DataSet
        Private m_Location As New Point(15, 50)
        Private m_LocationR As New Point(15, 50)
        Private dsNoteDetail As DataSet
        Private intVrlNote = 0
        Private intVlrNoteR = 0
        Private Const AnularNot = 255
        Private ValueNote As Decimal
        Private CustomerName As String
        Private CustomerId As Integer

        '' Datos para consulta de nota
        Private intSigno As Integer
        Private mstrNameF As String
        Private mstrNameL As String
        Private mstrDocum As String
        Private mstrNoteN As String
        Private mDate As Date
        Private mConcept As String
        Private intSuc As Integer
        Private AccountinDocId As Integer
        Private vlrPenalid As Decimal
        Private TotalNota As Decimal
        Private TotalPenal As Decimal
        Private vlrDescuento As Decimal
        Private TotalDescuento As Decimal
        Private intConceptId As Integer
        Private ValueBase As Decimal
        Private bManual As Boolean 'Propiedad indica impresión opción administrador
        Private objParameters As Collection
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private blnDel As Boolean
        Private dsLoadTypeNote As DataSet
        Private dsOtherNotec As DataSet
        Private TotalNoteO As Decimal
        Private dsLoadInvoiceFromTicket As DataSet
        Private dsLoadTaxesFromInvoiceDetail As DataSet
        Private actInvoiceDetailId As Integer
        Private intThirdPartyID As Integer
        Private dsNoteCause As DataSet
        Private frmPrin As frmMain
        Private objToolbar As Collection
        Private LocalCoin() As Boolean
        Private mstrConcepto As String
        Private strTexto As String
        Private intDato As Integer
        Private bControlImp As Boolean 'Propiedad control impresión factura
        Private decTarifa As Decimal
        Private decImpuestos As Decimal
        Private decTotal As Decimal
        Private mstrNumeroNote As String
#End Region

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

        Friend WithEvents grpAnulacion As System.Windows.Forms.GroupBox
        Friend WithEvents lstItinerary As System.Windows.Forms.ListBox
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents Button1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
        Friend WithEvents Label9 As System.Windows.Forms.Label
        Friend WithEvents TextBox3 As System.Windows.Forms.TextBox
        Friend WithEvents TextBox4 As System.Windows.Forms.TextBox
        Friend WithEvents Label10 As System.Windows.Forms.Label
        Friend WithEvents TextBox5 As System.Windows.Forms.TextBox
        Friend WithEvents TextBox6 As System.Windows.Forms.TextBox
        Friend WithEvents TextBox7 As System.Windows.Forms.TextBox
        Friend WithEvents lblNumber As System.Windows.Forms.Label
        Friend WithEvents Label11 As System.Windows.Forms.Label
        Friend WithEvents lblSupplier As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label12 As System.Windows.Forms.Label
        Friend WithEvents DataGrid1 As System.Windows.Forms.DataGrid
        Friend WithEvents btnSaveAnulacion As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents btnAddItem As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents tipbtnCargar As System.Windows.Forms.ToolTip

        '' Nuevo
        Friend WithEvents TlTip1 As System.Windows.Forms.ToolTip
        '' nuevo hasta aqui
        Friend WithEvents DataGridTextBoxOtherN As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxOtherNc As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Button2 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btImprimir As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNotesPrint))
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.btImprimir = New IntegraMenuUserC.uscIntegraBoton()
            Me.grpAnulacion = New System.Windows.Forms.GroupBox()
            Me.lstItinerary = New System.Windows.Forms.ListBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.TextBox1 = New System.Windows.Forms.TextBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.Button1 = New IntegraMenuUserC.uscIntegraBoton()
            Me.TextBox2 = New System.Windows.Forms.TextBox()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.TextBox3 = New System.Windows.Forms.TextBox()
            Me.TextBox4 = New System.Windows.Forms.TextBox()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.Button2 = New IntegraMenuUserC.uscIntegraBoton()
            Me.TextBox5 = New System.Windows.Forms.TextBox()
            Me.TextBox6 = New System.Windows.Forms.TextBox()
            Me.TextBox7 = New System.Windows.Forms.TextBox()
            Me.lblNumber = New IntegraMenuUserC.uscLabel()
            Me.Label11 = New IntegraMenuUserC.uscLabel()
            Me.lblSupplier = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label12 = New IntegraMenuUserC.uscLabel()
            Me.DataGrid1 = New System.Windows.Forms.DataGrid()
            Me.btnSaveAnulacion = New IntegraMenuUserC.uscIntegraBoton()
            Me.ComboBox1 = New System.Windows.Forms.ComboBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.btnAddItem = New IntegraMenuUserC.uscIntegraBoton()
            Me.tipbtnCargar = New System.Windows.Forms.ToolTip(Me.components)
            Me.TlTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.DataGridTextBoxOtherN = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxOtherNc = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.grpAnulacion.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox2.SuspendLayout()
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
            'imgListToolBar
            '
            Me.imgListToolBar.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit
            Me.imgListToolBar.ImageSize = New System.Drawing.Size(16, 16)
            Me.imgListToolBar.TransparentColor = System.Drawing.Color.Transparent
            '
            'btImprimir
            '
            Me.btImprimir.Location = New System.Drawing.Point(8, 58)
            Me.btImprimir.Name = "btImprimir"
            Me.btImprimir.Size = New System.Drawing.Size(48, 24)
            Me.btImprimir.TabIndex = 1
            Me.btImprimir.Text = "Ver..."
            Me.tipbtnCargar.SetToolTip(Me.btImprimir, "Imprimir Nota Credito")
            '
            'grpAnulacion
            '
            Me.grpAnulacion.Controls.Add(Me.lstItinerary)
            Me.grpAnulacion.Controls.Add(Me.Label6)
            Me.grpAnulacion.Controls.Add(Me.txtCustomer)
            Me.grpAnulacion.Controls.Add(Me.lblCustomer)
            Me.grpAnulacion.Controls.Add(Me.TextBox1)
            Me.grpAnulacion.Controls.Add(Me.Label7)
            Me.grpAnulacion.Controls.Add(Me.Label8)
            Me.grpAnulacion.Controls.Add(Me.Button1)
            Me.grpAnulacion.Controls.Add(Me.TextBox2)
            Me.grpAnulacion.Controls.Add(Me.Label9)
            Me.grpAnulacion.Controls.Add(Me.TextBox3)
            Me.grpAnulacion.Controls.Add(Me.TextBox4)
            Me.grpAnulacion.Controls.Add(Me.Label10)
            Me.grpAnulacion.Controls.Add(Me.Button2)
            Me.grpAnulacion.Controls.Add(Me.TextBox5)
            Me.grpAnulacion.Controls.Add(Me.TextBox6)
            Me.grpAnulacion.Controls.Add(Me.TextBox7)
            Me.grpAnulacion.Controls.Add(Me.lblNumber)
            Me.grpAnulacion.Controls.Add(Me.Label11)
            Me.grpAnulacion.Controls.Add(Me.lblSupplier)
            Me.grpAnulacion.Location = New System.Drawing.Point(8, 16)
            Me.grpAnulacion.Name = "grpAnulacion"
            Me.grpAnulacion.Size = New System.Drawing.Size(320, 280)
            Me.grpAnulacion.TabIndex = 40
            Me.grpAnulacion.TabStop = False
            '
            'lstItinerary
            '
            Me.lstItinerary.Location = New System.Drawing.Point(16, 200)
            Me.lstItinerary.Name = "lstItinerary"
            Me.lstItinerary.Size = New System.Drawing.Size(288, 56)
            Me.lstItinerary.TabIndex = 64
            '
            'Label6
            '
            Me.Label6.Enabled = False
            Me.Label6.Location = New System.Drawing.Point(16, 176)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(56, 23)
            Me.Label6.TabIndex = 63
            Me.Label6.Text = "Itinerario :"
            '
            'txtCustomer
            '
            Me.txtCustomer.Enabled = False
            Me.txtCustomer.Location = New System.Drawing.Point(80, 152)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(224, 20)
            Me.txtCustomer.TabIndex = 62
            '
            'lblCustomer
            '
            Me.lblCustomer.Enabled = False
            Me.lblCustomer.Location = New System.Drawing.Point(16, 152)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(48, 23)
            Me.lblCustomer.TabIndex = 61
            Me.lblCustomer.Text = "Cliente :"
            '
            'TextBox1
            '
            Me.TextBox1.Enabled = False
            Me.TextBox1.Location = New System.Drawing.Point(80, 128)
            Me.TextBox1.Name = "TextBox1"
            Me.TextBox1.Size = New System.Drawing.Size(80, 20)
            Me.TextBox1.TabIndex = 60
            '
            'Label7
            '
            Me.Label7.Location = New System.Drawing.Point(16, 16)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(56, 23)
            Me.Label7.TabIndex = 45
            Me.Label7.Text = "Fecha :"
            '
            'Label8
            '
            Me.Label8.Enabled = False
            Me.Label8.Location = New System.Drawing.Point(16, 128)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(48, 23)
            Me.Label8.TabIndex = 59
            Me.Label8.Text = "Saldo :"
            '
            'Button1
            '
            Me.Button1.Location = New System.Drawing.Point(176, 72)
            Me.Button1.Name = "Button1"
            Me.Button1.Size = New System.Drawing.Size(48, 20)
            Me.Button1.TabIndex = 58
            Me.Button1.Text = "Cargar"
            '
            'TextBox2
            '
            Me.TextBox2.Enabled = False
            Me.TextBox2.Location = New System.Drawing.Point(224, 104)
            Me.TextBox2.Name = "TextBox2"
            Me.TextBox2.Size = New System.Drawing.Size(80, 20)
            Me.TextBox2.TabIndex = 57
            '
            'Label9
            '
            Me.Label9.Enabled = False
            Me.Label9.Location = New System.Drawing.Point(176, 104)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(40, 23)
            Me.Label9.TabIndex = 56
            Me.Label9.Text = "Fecha:"
            '
            'TextBox3
            '
            Me.TextBox3.Location = New System.Drawing.Point(80, 16)
            Me.TextBox3.Name = "TextBox3"
            Me.TextBox3.Size = New System.Drawing.Size(80, 20)
            Me.TextBox3.TabIndex = 46
            '
            'TextBox4
            '
            Me.TextBox4.Enabled = False
            Me.TextBox4.Location = New System.Drawing.Point(80, 96)
            Me.TextBox4.Name = "TextBox4"
            Me.TextBox4.Size = New System.Drawing.Size(80, 20)
            Me.TextBox4.TabIndex = 55
            '
            'Label10
            '
            Me.Label10.Enabled = False
            Me.Label10.Location = New System.Drawing.Point(16, 96)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(56, 23)
            Me.Label10.TabIndex = 54
            Me.Label10.Text = "Factura :"
            '
            'Button2
            '
            Me.Button2.ForeColor = System.Drawing.Color.Red
            Me.Button2.Location = New System.Drawing.Point(128, 48)
            Me.Button2.Name = "Button2"
            Me.Button2.Size = New System.Drawing.Size(24, 210)
            Me.Button2.TabIndex = 53
            Me.Button2.Text = "..."
            '
            'TextBox5
            '
            Me.TextBox5.Location = New System.Drawing.Point(80, 72)
            Me.TextBox5.Name = "TextBox5"
            Me.TextBox5.Size = New System.Drawing.Size(80, 20)
            Me.TextBox5.TabIndex = 52
            '
            'TextBox6
            '
            Me.TextBox6.Location = New System.Drawing.Point(232, 48)
            Me.TextBox6.Name = "TextBox6"
            Me.TextBox6.Size = New System.Drawing.Size(48, 20)
            Me.TextBox6.TabIndex = 51
            '
            'TextBox7
            '
            Me.TextBox7.Location = New System.Drawing.Point(80, 48)
            Me.TextBox7.Name = "TextBox7"
            Me.TextBox7.Size = New System.Drawing.Size(48, 20)
            Me.TextBox7.TabIndex = 50
            '
            'lblNumber
            '
            Me.lblNumber.Location = New System.Drawing.Point(16, 72)
            Me.lblNumber.Name = "lblNumber"
            Me.lblNumber.Size = New System.Drawing.Size(56, 23)
            Me.lblNumber.TabIndex = 49
            Me.lblNumber.Text = "Número :"
            '
            'Label11
            '
            Me.Label11.Location = New System.Drawing.Point(176, 48)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(48, 23)
            Me.Label11.TabIndex = 48
            Me.Label11.Text = "Forma :"
            '
            'lblSupplier
            '
            Me.lblSupplier.Location = New System.Drawing.Point(16, 48)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(64, 23)
            Me.lblSupplier.TabIndex = 47
            Me.lblSupplier.Text = "Aerolínea :"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label12)
            Me.GroupBox1.Controls.Add(Me.DataGrid1)
            Me.GroupBox1.Controls.Add(Me.btnSaveAnulacion)
            Me.GroupBox1.Controls.Add(Me.ComboBox1)
            Me.GroupBox1.Location = New System.Drawing.Point(336, 176)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(368, 120)
            Me.GroupBox1.TabIndex = 46
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Item Agregados"
            '
            'Label12
            '
            Me.Label12.Location = New System.Drawing.Point(264, 24)
            Me.Label12.Name = "Label12"
            Me.Label12.Size = New System.Drawing.Size(64, 16)
            Me.Label12.TabIndex = 20
            Me.Label12.Text = "Destino"
            '
            'DataGrid1
            '
            Me.DataGrid1.DataMember = ""
            Me.DataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGrid1.Location = New System.Drawing.Point(8, 32)
            Me.DataGrid1.Name = "DataGrid1"
            Me.DataGrid1.Size = New System.Drawing.Size(248, 80)
            Me.DataGrid1.TabIndex = 19
            '
            'btnSaveAnulacion
            '
            Me.btnSaveAnulacion.Location = New System.Drawing.Point(272, 88)
            Me.btnSaveAnulacion.Name = "btnSaveAnulacion"
            Me.btnSaveAnulacion.Size = New System.Drawing.Size(88, 23)
            Me.btnSaveAnulacion.TabIndex = 18
            Me.btnSaveAnulacion.Text = "Grabar"
            '
            'ComboBox1
            '
            Me.ComboBox1.Items.AddRange(New Object() {"1.Abonar o cancelar factura", "2.Generar depósito Cliente", "3.Generar Egreso"})
            Me.ComboBox1.Location = New System.Drawing.Point(264, 48)
            Me.ComboBox1.Name = "ComboBox1"
            Me.ComboBox1.Size = New System.Drawing.Size(96, 21)
            Me.ComboBox1.TabIndex = 3
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.btnAddItem)
            Me.GroupBox2.Location = New System.Drawing.Point(336, 16)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(368, 152)
            Me.GroupBox2.TabIndex = 47
            Me.GroupBox2.TabStop = False
            '
            'btnAddItem
            '
            Me.btnAddItem.Location = New System.Drawing.Point(272, 120)
            Me.btnAddItem.Name = "btnAddItem"
            Me.btnAddItem.Size = New System.Drawing.Size(88, 23)
            Me.btnAddItem.TabIndex = 39
            Me.btnAddItem.Text = "Adiciona Item"
            '
            'DataGridTextBoxOtherN
            '
            Me.DataGridTextBoxOtherN.Format = ""
            Me.DataGridTextBoxOtherN.FormatInfo = Nothing
            Me.DataGridTextBoxOtherN.HeaderText = "Tipo"
            Me.DataGridTextBoxOtherN.Width = 90
            '
            'DataGridTextBoxOtherNc
            '
            Me.DataGridTextBoxOtherNc.Format = ""
            Me.DataGridTextBoxOtherNc.FormatInfo = Nothing
            Me.DataGridTextBoxOtherNc.HeaderText = "Valor"
            Me.DataGridTextBoxOtherNc.Width = 90
            '
            'frmNotesPrint
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.btImprimir)
            Me.Name = "frmNotesPrint"
            Me.Size = New System.Drawing.Size(643, 102)
            Me.Controls.SetChildIndex(Me.btImprimir, 0)
            Me.grpAnulacion.ResumeLayout(False)
            Me.grpAnulacion.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox2.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub
#End Region
#Region " Propiedades"
        Public Property ControlImp() As Boolean  ' add epiraneque 13/09/2006
            Get
                Return bControlImp
            End Get
            Set(ByVal Value As Boolean)
                bControlImp = Value
            End Set
        End Property

        Public Property impManual() As Boolean  ' add epiraneque 
            Get
                Return bManual
            End Get
            Set(ByVal Value As Boolean)
                bManual = Value
            End Set
        End Property
        Public Property NumeroNote() As String
            Get
                Return mstrNumeroNote
            End Get
            Set(ByVal Value As String)
                mstrNumeroNote = Value
            End Set
        End Property
        Private Sub EstablecerFecha(ByVal dteFecha As System.Windows.Forms.DateTimePicker)
            With dteFecha
                .Value = Date.Now
                .MinDate = Date.Now.AddYears(-1)
                .MaxDate = New Date(Now.Year, Now.Month, Now.Day, 23, 59, 59, 999)
                .ShowUpDown = True
            End With
        End Sub
#End Region
#Region " Metodos y funciones"
        Private Sub frmNotes_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Me.lblTituloControl.Visible = False
            'Me.tlbPrincipal.Visible = False
            Me.btImprimir.Location = New System.Drawing.Point(8, 2)
            Me.btImprimir.Visible = True



            oNotes = New Billing.clsNote
            oNotes.UdlFileName = gstrBackOfficeUDLName
            oNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            oNotes.NoteType = Billing.clsNote.enNoteType.Credit
            oNotes.NumberNote = Me.NumeroNote
            Me.dsNote = oNotes.List(False)
            dsNoteCause = Me.dsNote

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex

            End Select
        End Sub
        Private Sub SaveItem() 'Grabar nota en la base de datos

        End Sub

        Private Function Validation(ByVal dtFechaNota As DateTime) As Boolean
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            Dim datClosingDate As Date

            Try
                objDateOfClosing = New CountableMovement.clDateOfClosing
                objDateOfClosing.udlFile = gstrBackOfficeUDLName
                objDateOfClosing.CompanyID = gintCompanyID
                objDateOfClosing.Load()

                datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                If DateDiff(DateInterval.Day, datClosingDate, dtFechaNota) <= 0 Then
                    MessageBox.Show("Para La Fecha de anulación de la Nota ya existe un Cierre Contable", "Anulación Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                Else
                    Return True
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible traer fecha de Cierre", "Notas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End Try
        End Function

        Private Sub btImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btImprimir.Click
            Dim enResult As Windows.Forms.DialogResult
            Dim ofrmPrintRC As FrmPrintNotes
            Dim RCId As Integer
            Dim RCNumber As String
            Dim dr() As DataRow
            Dim dr1() As DataRow
            Dim DocId As Integer
            Dim decMonto As Decimal
            Dim strIataCoin As String
            Dim dsRC As DataSet
            Dim InitNote As Integer
            Dim FinalNote As Integer
            Dim otConcep As String
            Dim IdNote As Integer
            Dim ImpOrg As Boolean
            Dim IdSucu As Integer

            ImpOrg = False
            If Not IsNothing(dsNoteCause) Then
                If dsNoteCause.Tables.Count > 0 Then
                    If dsNoteCause.Tables(0).Rows.Count > 0 Then
                        RCNumber = Me.NumeroNote

                        IdSucu = dsNoteCause.Tables(0).Rows(0)("idSucursal")
                        InitNote = Me.NumeroNote
                        FinalNote = Me.NumeroNote
                        otConcep = dsNoteCause.Tables(0).Rows(0)("Tipo")
                        PrintNote(InitNote, FinalNote, otConcep, IdNote, ImpOrg, IdSucu)
                        PrintNote(InitNote, FinalNote, otConcep, IdNote, ImpOrg, IdSucu)
                    End If
                End If

            End If



        End Sub
        Private Sub Search()
            Dim objfrmLoadNote As frmSearchNote
            objfrmLoadNote = New frmSearchNote
            objfrmLoadNote.ShowDialog()
            If objfrmLoadNote.SearchOk = True Then


                dsNoteCause = objfrmLoadNote.dsNotes
                ''btImprimir.Visible = True
            End If
            objfrmLoadNote = Nothing
        End Sub




        Private Function PrintNote(ByVal InitNote As Integer, ByVal FinalNote As String, ByVal otConcep As String, ByVal IdNote As Integer, ByVal bOriginal As Boolean, ByVal IdAgency As Integer)
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField 'SR
            Dim objfrmReportView As frmReportView 'SR
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table ' SR
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo ' SR
            Dim objDatabase2 As New DataBaseCompV2.clsDbOperation
            Dim strReportPath As String = "                                                                    "
            Dim strReportName As String = "                                                                    "
            Dim intDefaultReport As Integer

            If otConcep = "Otras notas crédito" Then
                intDefaultReport = 0
            Else
                intDefaultReport = 1
            End If

            objDatabase = New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetFormat"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intFormatTypeID", DbType.Int32, 5, ParameterDirection.Input)
            AddParameter("@intDefaultReport", DbType.Int32, intDefaultReport, ParameterDirection.Input)
            AddParameter("@strReportPath", DbType.String, strReportPath, ParameterDirection.InputOutput)
            AddParameter("@strReportName", DbType.String, strReportName, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                If Trim(objParameters.Item(5).value()) = "" Then
                    strReportPath = "\Reports\Notes\"
                    If otConcep = "Otras notas credito" Or otConcep = "Otras notas crédito" Then
                        strReportName = "OtherNotes.rpt"
                    Else
                        strReportName = "NoteRefund.rpt"
                    End If

                Else
                    strReportPath = objParameters.Item(4).value()
                    strReportName = objParameters.Item(5).value()
                End If


                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportPath & strReportName)

                If otConcep = "Otras notas credito" Or otConcep = "Otras notas crédito" Then

                    rptReport.SetParameterValue("NoteIdInitial", InitNote)
                    rptReport.SetParameterValue("NoteIdFinal", FinalNote)
                    rptReport.SetParameterValue("BranchID", IdAgency)
                    rptReport.SetParameterValue("Original", bOriginal)
                    rptReport.SetParameterValue("Manual", Me.impManual)
                Else
                    rptReport.SetParameterValue("NoteIdInitial", InitNote)
                    rptReport.SetParameterValue("NoteIdFinal", FinalNote)
                    rptReport.SetParameterValue("BranchID", IdAgency)
                    rptReport.SetParameterValue("Original", bOriginal)
                    rptReport.SetParameterValue("Manual", Me.impManual)
                End If
                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser

                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                PrintDocument(rptReport)
            Else
                MsgBox("Error " &
                       objDatabase.ErrorNumber.ToString &
                       objDatabase.ErrorDescription)
            End If

            objDatabase = Nothing
            objDatabase2 = New DataBaseCompV2.clsDbOperation
            objDatabase2.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase2.SPName = "SP_InsertPrintNC"
            objDatabase2.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@NoteIni", DbType.String, InitNote, ParameterDirection.Input)
            AddParameter("@NoteFin", DbType.String, FinalNote, ParameterDirection.Input)

            If objDatabase2.ExecuteSP(objParameters) Then
                objDatabase2 = Nothing
            Else
                MsgBox("Error " &
                       objDatabase2.ErrorNumber.ToString &
                       objDatabase2.ErrorDescription)
            End If
        End Function

        '   
        ' Function PrintDocument
        ' Obj: Obtener la vista preliminar del reporte a imprimir 
        ' report: Reporte a imprimir
        '

        Private Function PrintDocument(ByVal Report As Integra_Report.Integra_report.ReportDocument)
            RaiseEvent CargarReporte(Report)
            'Dim PaperDefault As New PrintDocument
            'Dim NamePaper As String

            'Me.PrintViewer.ReportSource = Report
            'Me.PrintViewer.ParameterFieldInfo = Report.ParameterFields
            'Me.PrintViewer.DisplayToolbar = True
            'Me.tabListDetail.SelectedTab = Me.TabPrint
            'Me.Refresh()
        End Function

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
                        Chr(13) & "Puede que la impresion no coincida con el formato, Realmente desea imprimir al factura?", MsgBoxStyle.YesNo, "Papel No definido") = MsgBoxResult.Yes Then
                        report.PrintOptions.PrinterName = Print.PrintDefault
                        report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                    End If

                End If


            End If

        End Function

        '   
        ' Function GetPrint
        ' Obj: Obtener la impresora predeterminada en el SO 
        '

        Private Function GetPrint() As String
            Dim pd As New PrintDocument
            Return pd.PrinterSettings.PrinterName
        End Function

        'Private Sub frmNotes_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    gTlbRestoreToolBarState(Me.Name)
        'End Sub

        Private Sub frmNotes_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub



        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function




#End Region
    End Class
End Namespace

