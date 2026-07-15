Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System
Imports System.Drawing.Printing
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.Drawing
Imports System.IO
Imports System.Configuration

Namespace Notes
    Public Class frmNotes
        Inherits IntegraMenuUserC.ucIntegraBase

        Private dvTax As DataView
        Private dvTaxRET As DataView
        Private dvTaxICA As DataView
        Private dvTaxRetIVA As DataView
        Private msgValidateTax As String = ""
        Public Event Desechar(ByVal TagID As Integer)
        Public Event loadNoteDebit()
        Private ConceptElectronic As Integer
        Private mintIsConceptElectronic As Integer
        Private mintConceptElectronic As Integer
        Private mintTotalConcepts As Integer

        'CJaramillo 29/11/2018 - [EB]
        Private associatedInvoiceEB As Boolean = False
        Private alkosto As Boolean = False

        Private mintNotesID As Integer
        Private mintRowCount As Integer
        Private dtSupplier As System.Data.DataTable
        Private dsListSuppliers As DataSet
        Private m_Location As New Point(15, 50)
        Private m_LocationR As New Point(15, 50)
        Dim dsNoteDetail As New DataSet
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
        Dim AccountinDocId As Integer
        Dim vlrPenalid As Decimal
        Dim TotalNota As Decimal
        Dim TotalPenal As Decimal
        Dim vlrDescuento As Decimal
        Dim TotalDescuento As Decimal
        Dim intConceptId As Integer
        Dim ValueBase As Decimal
        Private bManual As Boolean 'Propiedad indica impresión opción administrador
        Private objParameters As Collection
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private blnDel As Boolean
        Dim dsLoadTypeNote As DataSet
        Dim dsLoadTaxesNote As New DataSet
        Dim dsLoadTaxesRetNote As New DataSet
        Dim dsLoadTaxesIcaNote As New DataSet
        Dim dsLoadTaxesRetIvaNote As New DataSet
        Dim dsOtherNotec As New DataSet
        Dim TotalNoteO As Decimal
        Dim dsLoadInvoiceFromTicket As DataSet
        Dim dsLoadTaxesFromInvoiceDetail As DataSet
        Dim actInvoiceDetailId As Integer
        Dim intThirdPartyID As Integer
        Dim dsNote As DataSet
        Dim dsNoteCause As DataSet
        Dim frmPrin As frmMain
        Dim objToolbar As Collection
        Private LocalCoin() As Boolean
        Dim mstrConcepto As String
        Private strTexto As String
        Private intDato As Integer
        Private bControlImp As Boolean 'Propiedad control impresión factura
        Dim decTarifa As Decimal
        Dim decImpuestos As Decimal
        Friend WithEvents Panel4 As System.Windows.Forms.Panel
        Friend WithEvents Panel5 As System.Windows.Forms.Panel
        Friend WithEvents DataGridTextBoxColumn41 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn42 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn43 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn44 As DataGridTextBoxColumn
        Friend WithEvents tbcNotas As TabControl
        Friend WithEvents tbcReembolso As TabPage
        Friend WithEvents grpReemNote As GroupBox
        Friend WithEvents grpReembolso As GroupBox
        Friend WithEvents chkIncluirEnReporte As CheckBox
        Friend WithEvents txtTRM As TextBox
        Friend WithEvents lblTRM As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpDateNote As DateTimePicker
        Friend WithEvents lblDateNote As IntegraMenuUserC.uscLabel
        Friend WithEvents txtForm As TextBox
        Friend WithEvents lblAerolinea As IntegraMenuUserC.uscLabel
        Friend WithEvents txtSupplier As TextBox
        Friend WithEvents txtnmSupplierR As TextBox
        Friend WithEvents btnSupplierFind As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNumero As IntegraMenuUserC.uscLabel
        Friend WithEvents txtNumber As TextBox
        Friend WithEvents btnLoad As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNumberInvoice As IntegraMenuUserC.uscLabel
        Friend WithEvents txtNumberInvoice As TextBox
        Friend WithEvents lblDateInvoice As IntegraMenuUserC.uscLabel
        Friend WithEvents txtDateInvoice As TextBox
        Friend WithEvents lblBalance As IntegraMenuUserC.uscLabel
        Friend WithEvents txtBalance As TextBox
        Friend WithEvents lblCustomerName As IntegraMenuUserC.uscLabel
        Friend WithEvents txtCustomerName As TextBox
        Friend WithEvents btnCancelar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtTotalR As TextBox
        Friend WithEvents lblTotalR As IntegraMenuUserC.uscLabel
        Friend WithEvents picboxReem As PictureBox
        Friend WithEvents btnAddTkt As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grpTktAdd As GroupBox
        Friend WithEvents btnCancelRee As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dtGrigTktAdd As DataGrid
        Friend WithEvents btnSaveReembolso As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblValorNota As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValorNota As TextBox
        Friend WithEvents tbcAnulacion As TabPage
        Friend WithEvents grpAnulTkt As GroupBox
        Friend WithEvents btnCancelarA As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtTotalA As TextBox
        Friend WithEvents lblTotalA As IntegraMenuUserC.uscLabel
        Friend WithEvents PictureBox1 As PictureBox
        Friend WithEvents btnAddIem As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grpAnulacionA As GroupBox
        Friend WithEvents txtTRMA As TextBox
        Friend WithEvents lblTrmA As IntegraMenuUserC.uscLabel
        Friend WithEvents txtnmSupplier As TextBox
        Friend WithEvents dtpDateNoteA As DateTimePicker
        Friend WithEvents txtCustomerA As TextBox
        Friend WithEvents lblCustomerA As IntegraMenuUserC.uscLabel
        Friend WithEvents txtBalanceA As TextBox
        Friend WithEvents lblDateNoteA As IntegraMenuUserC.uscLabel
        Friend WithEvents lblBalanceA As IntegraMenuUserC.uscLabel
        Friend WithEvents btnLoadA As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtDateInvoiceA As TextBox
        Friend WithEvents lblDateNoteAn As IntegraMenuUserC.uscLabel
        Friend WithEvents txtNumberInvoiceA As TextBox
        Friend WithEvents lblInvoiceNumberA As IntegraMenuUserC.uscLabel
        Friend WithEvents btnFindSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtNumberA As TextBox
        Friend WithEvents txtFormA As TextBox
        Friend WithEvents txtSupplierA As TextBox
        Friend WithEvents lblNumberA As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSupplierA As IntegraMenuUserC.uscLabel
        Friend WithEvents dtGridItineraryA As DataGrid
        Friend WithEvents grpTktAddA As GroupBox
        Friend WithEvents txtValueNote As TextBox
        Friend WithEvents lblValorNotaA As IntegraMenuUserC.uscLabel
        Friend WithEvents Button3 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dtGridTktAddA As DataGrid
        Friend WithEvents btnSaveAnultkt As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents tbcOther As TabPage
        Friend WithEvents grpOtherNc As GroupBox
        Friend WithEvents chkSinReferencia As CheckBox
        Friend WithEvents chkIVA As CheckBox
        Friend WithEvents cboIVA As ComboBox
        Friend WithEvents Label19 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValueIVA As TextBox
        Friend WithEvents grNoteHeader As GroupBox
        Friend WithEvents lblName As IntegraMenuUserC.uscLabel
        Friend WithEvents vlrTasa As TextBox
        Friend WithEvents lblTasa As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCoin As ComboBox
        Friend WithEvents lblNameCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCustomerCode As IntegraMenuUserC.uscLabel
        Friend WithEvents lblDateNoteB As IntegraMenuUserC.uscLabel
        Friend WithEvents btnCustomerSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dtpDateNoteO As DateTimePicker
        Friend WithEvents lblCoin As IntegraMenuUserC.uscLabel
        Friend WithEvents txtIdentification As TextBox
        Friend WithEvents Label18 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValueRegis As TextBox
        Friend WithEvents cmbTypeConceptNc As ComboBox
        Friend WithEvents txtBase As TextBox
        Friend WithEvents lblConcept As IntegraMenuUserC.uscLabel
        Friend WithEvents lblBase As IntegraMenuUserC.uscLabel
        Friend WithEvents btnAddIemO As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label15 As IntegraMenuUserC.uscLabel
        Friend WithEvents btnCancelO As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtSupplierName As TextBox
        Friend WithEvents grOtherIt As GroupBox
        Friend WithEvents btnCancelNote As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblValueNoteTo As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValueNotaTo As TextBox
        Friend WithEvents dtgrOthernote As DataGrid
        Friend WithEvents btnSaveOtherNoteC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label16 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtSupplierDoc As TextBox
        Friend WithEvents tbcNotesNCF As TabPage
        Friend WithEvents grpNCF As GroupBox
        Friend WithEvents cboIVANCF As ComboBox
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValueIVANCF As TextBox
        Friend WithEvents GroupBox4 As GroupBox
        Friend WithEvents lblCustomerNCF As IntegraMenuUserC.uscLabel
        Friend WithEvents vlrTasaOtherNCF As TextBox
        Friend WithEvents UscLabel3 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCoinNCF As ComboBox
        Friend WithEvents lblNameCustomerNCF As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel5 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel6 As IntegraMenuUserC.uscLabel
        Friend WithEvents btnCustomerSearchOtherNCF As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DateTimePicker1 As DateTimePicker
        Friend WithEvents UscLabel7 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtIdentificationNCF As TextBox
        Friend WithEvents UscLabel8 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtFare As TextBox
        Friend WithEvents cmbTypeConceptOtherNCF As ComboBox
        Friend WithEvents txtBaseNCF As TextBox
        Friend WithEvents UscLabel9 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblBaseNCF As IntegraMenuUserC.uscLabel
        Friend WithEvents btnmAddItemONCF As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents UscLabel11 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscIntegraBoton3 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtSupplierNameNCF As TextBox
        Friend WithEvents GroupBox5 As GroupBox
        Friend WithEvents btnCancelNoteNCF As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblValueNotaNCF As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValueNotaNCF As TextBox
        Friend WithEvents dtgrOthernoteNCF As DataGrid
        Friend WithEvents btnSaveOtherNoteCNCF As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdTxtSearchSupplierNCF As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents UscLabel13 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtSupplierDocNCF As TextBox
        Friend WithEvents cboReteIca As ComboBox
        Friend WithEvents cboRetefuente As ComboBox
        Friend WithEvents UscLabel17 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValueICANCF As TextBox
        Friend WithEvents UscLabel14 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel16 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValueRETNCF As TextBox
        Friend WithEvents UscLabel15 As IntegraMenuUserC.uscLabel
        Friend WithEvents rdbtnOtherNoteComision As RadioButton
        Friend WithEvents dtGridItinerary As DataGrid
        Friend WithEvents DataGridTableStyle3 As DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn8 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As DataGridTextBoxColumn
        Friend WithEvents DataGridBoolColumn1 As DataGridBoolColumn
        Friend WithEvents DataGridTableStyle5 As DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn15 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn16 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn17 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn18 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn36 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn38 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn39 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn40 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn45 As DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle2 As DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn5 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle4 As DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn11 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyleOtherNo As DataGridTableStyle
        Friend WithEvents chkICANCF As CheckBox
        Friend WithEvents chkRETNCF As CheckBox
        Friend WithEvents chkIVANCF As CheckBox
        Friend WithEvents DataGridTableStyle9 As DataGridTableStyle
        Friend WithEvents chkSinReferenciaNCF As CheckBox
        Friend WithEvents cboReteIva As ComboBox
        Friend WithEvents UscLabel2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValueReteIVANCF As TextBox
        Friend WithEvents UscLabel4 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkRetIVANCF As CheckBox
        'Friend WithEvents Panel2 As System.Windows.Forms.Panel
        'Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Dim decTotal As Decimal
#Region " Enumeradores"
        Public Enum TipoDepoistoEnum
            Anulado
            Aplicado
            Devuelto
        End Enum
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
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl

        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabNotesCredit As System.Windows.Forms.TabPage
        Friend WithEvents rdbtnReemNote As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnAnulTkt As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnOtherNote As System.Windows.Forms.RadioButton
        Friend WithEvents grpNotesOption As System.Windows.Forms.GroupBox
        Friend WithEvents grdListNotes As System.Windows.Forms.DataGrid
        Friend WithEvents txtTaxe6 As System.Windows.Forms.TextBox
        Friend WithEvents txtTaxe5 As System.Windows.Forms.TextBox
        Friend WithEvents txtTaxe4 As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTaxe3 As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents grpAnulacion As System.Windows.Forms.GroupBox
        Friend WithEvents lstItinerary As System.Windows.Forms.ListBox
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents Button1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
        Friend WithEvents Label9 As IntegraMenuUserC.uscLabel
        Friend WithEvents TextBox3 As System.Windows.Forms.TextBox
        Friend WithEvents TextBox4 As System.Windows.Forms.TextBox
        Friend WithEvents Label10 As IntegraMenuUserC.uscLabel
        Friend WithEvents TextBox5 As System.Windows.Forms.TextBox
        Friend WithEvents TextBox6 As System.Windows.Forms.TextBox
        Friend WithEvents TextBox7 As System.Windows.Forms.TextBox
        Friend WithEvents lblNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents Label11 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSupplier As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label12 As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGrid1 As System.Windows.Forms.DataGrid
        Friend WithEvents btnSaveAnulacion As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents btnAddItem As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents TextBox8 As System.Windows.Forms.TextBox
        Friend WithEvents Label13 As IntegraMenuUserC.uscLabel
        Friend WithEvents TextBox9 As System.Windows.Forms.TextBox
        Friend WithEvents txtTaxe2 As System.Windows.Forms.TextBox
        Friend WithEvents Label14 As IntegraMenuUserC.uscLabel
        Friend WithEvents tipbtnCargar As System.Windows.Forms.ToolTip

        '' Nuevo
        Friend WithEvents TlTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents DataGridTextBoxOtherN As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxOtherNc As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn19 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents tbViewDetailNote As System.Windows.Forms.TabPage
        Friend WithEvents grdDetailNote As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTextBoxColumn20 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents txtIdenti As System.Windows.Forms.TextBox
        Friend WithEvents lblCustom As IntegraMenuUserC.uscLabel
        Friend WithEvents lblIdenti As IntegraMenuUserC.uscLabel
        Friend WithEvents lblNote As IntegraMenuUserC.uscLabel
        Friend WithEvents txtNote As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTableStyle6 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn23 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn24 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn25 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grItems As System.Windows.Forms.GroupBox
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle7 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn26 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn28 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn29 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn30 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn31 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn32 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grInvoice As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle8 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn33 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn34 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Button2 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn35 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents btImprimir As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn37 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents TabPrint As System.Windows.Forms.TabPage
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Friend WithEvents Button4 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn22 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn21 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents chkOriginal As System.Windows.Forms.CheckBox
        Friend WithEvents DataGridTextBoxColumn27 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents btnExportar As IntegraMenuUserC.uscIntegraBoton

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNotes))
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.Panel5 = New System.Windows.Forms.Panel()
            Me.grdListNotes = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn20 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn37 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn22 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn21 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn27 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn41 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn42 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn43 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn44 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Panel4 = New System.Windows.Forms.Panel()
            Me.chkOriginal = New System.Windows.Forms.CheckBox()
            Me.btImprimir = New IntegraMenuUserC.uscIntegraBoton()
            Me.tabNotesCredit = New System.Windows.Forms.TabPage()
            Me.tbcNotas = New System.Windows.Forms.TabControl()
            Me.tbcReembolso = New System.Windows.Forms.TabPage()
            Me.grpReemNote = New System.Windows.Forms.GroupBox()
            Me.grpReembolso = New System.Windows.Forms.GroupBox()
            Me.dtGridItinerary = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridBoolColumn1 = New System.Windows.Forms.DataGridBoolColumn()
            Me.chkIncluirEnReporte = New System.Windows.Forms.CheckBox()
            Me.txtTRM = New System.Windows.Forms.TextBox()
            Me.lblTRM = New IntegraMenuUserC.uscLabel()
            Me.dtpDateNote = New System.Windows.Forms.DateTimePicker()
            Me.lblDateNote = New IntegraMenuUserC.uscLabel()
            Me.txtForm = New System.Windows.Forms.TextBox()
            Me.lblAerolinea = New IntegraMenuUserC.uscLabel()
            Me.txtSupplier = New System.Windows.Forms.TextBox()
            Me.txtnmSupplierR = New System.Windows.Forms.TextBox()
            Me.btnSupplierFind = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblNumero = New IntegraMenuUserC.uscLabel()
            Me.txtNumber = New System.Windows.Forms.TextBox()
            Me.btnLoad = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblNumberInvoice = New IntegraMenuUserC.uscLabel()
            Me.txtNumberInvoice = New System.Windows.Forms.TextBox()
            Me.lblDateInvoice = New IntegraMenuUserC.uscLabel()
            Me.txtDateInvoice = New System.Windows.Forms.TextBox()
            Me.lblBalance = New IntegraMenuUserC.uscLabel()
            Me.txtBalance = New System.Windows.Forms.TextBox()
            Me.lblCustomerName = New IntegraMenuUserC.uscLabel()
            Me.txtCustomerName = New System.Windows.Forms.TextBox()
            Me.btnCancelar = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtTotalR = New System.Windows.Forms.TextBox()
            Me.lblTotalR = New IntegraMenuUserC.uscLabel()
            Me.picboxReem = New System.Windows.Forms.PictureBox()
            Me.btnAddTkt = New IntegraMenuUserC.uscIntegraBoton()
            Me.grpTktAdd = New System.Windows.Forms.GroupBox()
            Me.btnCancelRee = New IntegraMenuUserC.uscIntegraBoton()
            Me.dtGrigTktAdd = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle5 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn36 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn38 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn39 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn40 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn45 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.btnSaveReembolso = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblValorNota = New IntegraMenuUserC.uscLabel()
            Me.txtValorNota = New System.Windows.Forms.TextBox()
            Me.tbcAnulacion = New System.Windows.Forms.TabPage()
            Me.grpAnulTkt = New System.Windows.Forms.GroupBox()
            Me.btnCancelarA = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtTotalA = New System.Windows.Forms.TextBox()
            Me.lblTotalA = New IntegraMenuUserC.uscLabel()
            Me.PictureBox1 = New System.Windows.Forms.PictureBox()
            Me.btnAddIem = New IntegraMenuUserC.uscIntegraBoton()
            Me.grpAnulacionA = New System.Windows.Forms.GroupBox()
            Me.txtTRMA = New System.Windows.Forms.TextBox()
            Me.lblTrmA = New IntegraMenuUserC.uscLabel()
            Me.txtnmSupplier = New System.Windows.Forms.TextBox()
            Me.dtpDateNoteA = New System.Windows.Forms.DateTimePicker()
            Me.txtCustomerA = New System.Windows.Forms.TextBox()
            Me.lblCustomerA = New IntegraMenuUserC.uscLabel()
            Me.txtBalanceA = New System.Windows.Forms.TextBox()
            Me.lblDateNoteA = New IntegraMenuUserC.uscLabel()
            Me.lblBalanceA = New IntegraMenuUserC.uscLabel()
            Me.btnLoadA = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtDateInvoiceA = New System.Windows.Forms.TextBox()
            Me.lblDateNoteAn = New IntegraMenuUserC.uscLabel()
            Me.txtNumberInvoiceA = New System.Windows.Forms.TextBox()
            Me.lblInvoiceNumberA = New IntegraMenuUserC.uscLabel()
            Me.btnFindSupplier = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtNumberA = New System.Windows.Forms.TextBox()
            Me.txtFormA = New System.Windows.Forms.TextBox()
            Me.txtSupplierA = New System.Windows.Forms.TextBox()
            Me.lblNumberA = New IntegraMenuUserC.uscLabel()
            Me.lblSupplierA = New IntegraMenuUserC.uscLabel()
            Me.dtGridItineraryA = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.grpTktAddA = New System.Windows.Forms.GroupBox()
            Me.txtValueNote = New System.Windows.Forms.TextBox()
            Me.lblValorNotaA = New IntegraMenuUserC.uscLabel()
            Me.Button3 = New IntegraMenuUserC.uscIntegraBoton()
            Me.dtGridTktAddA = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle4 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.btnSaveAnultkt = New IntegraMenuUserC.uscIntegraBoton()
            Me.tbcOther = New System.Windows.Forms.TabPage()
            Me.grpOtherNc = New System.Windows.Forms.GroupBox()
            Me.chkSinReferencia = New System.Windows.Forms.CheckBox()
            Me.chkIVA = New System.Windows.Forms.CheckBox()
            Me.cboIVA = New System.Windows.Forms.ComboBox()
            Me.Label19 = New IntegraMenuUserC.uscLabel()
            Me.txtValueIVA = New System.Windows.Forms.TextBox()
            Me.grNoteHeader = New System.Windows.Forms.GroupBox()
            Me.lblName = New IntegraMenuUserC.uscLabel()
            Me.vlrTasa = New System.Windows.Forms.TextBox()
            Me.lblTasa = New IntegraMenuUserC.uscLabel()
            Me.cboCoin = New System.Windows.Forms.ComboBox()
            Me.lblNameCustomer = New IntegraMenuUserC.uscLabel()
            Me.lblCustomerCode = New IntegraMenuUserC.uscLabel()
            Me.lblDateNoteB = New IntegraMenuUserC.uscLabel()
            Me.btnCustomerSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.dtpDateNoteO = New System.Windows.Forms.DateTimePicker()
            Me.lblCoin = New IntegraMenuUserC.uscLabel()
            Me.txtIdentification = New System.Windows.Forms.TextBox()
            Me.Label18 = New IntegraMenuUserC.uscLabel()
            Me.txtValueRegis = New System.Windows.Forms.TextBox()
            Me.cmbTypeConceptNc = New System.Windows.Forms.ComboBox()
            Me.txtBase = New System.Windows.Forms.TextBox()
            Me.lblConcept = New IntegraMenuUserC.uscLabel()
            Me.lblBase = New IntegraMenuUserC.uscLabel()
            Me.btnAddIemO = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label15 = New IntegraMenuUserC.uscLabel()
            Me.btnCancelO = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtSupplierName = New System.Windows.Forms.TextBox()
            Me.grOtherIt = New System.Windows.Forms.GroupBox()
            Me.btnCancelNote = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblValueNoteTo = New IntegraMenuUserC.uscLabel()
            Me.txtValueNotaTo = New System.Windows.Forms.TextBox()
            Me.dtgrOthernote = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyleOtherNo = New System.Windows.Forms.DataGridTableStyle()
            Me.btnSaveOtherNoteC = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label16 = New IntegraMenuUserC.uscLabel()
            Me.txtSupplierDoc = New System.Windows.Forms.TextBox()
            Me.tbcNotesNCF = New System.Windows.Forms.TabPage()
            Me.grpNCF = New System.Windows.Forms.GroupBox()
            Me.cboReteIca = New System.Windows.Forms.ComboBox()
            Me.cboRetefuente = New System.Windows.Forms.ComboBox()
            Me.UscLabel17 = New IntegraMenuUserC.uscLabel()
            Me.txtValueICANCF = New System.Windows.Forms.TextBox()
            Me.UscLabel14 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel16 = New IntegraMenuUserC.uscLabel()
            Me.txtValueRETNCF = New System.Windows.Forms.TextBox()
            Me.UscLabel15 = New IntegraMenuUserC.uscLabel()
            Me.cboIVANCF = New System.Windows.Forms.ComboBox()
            Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
            Me.txtValueIVANCF = New System.Windows.Forms.TextBox()
            Me.GroupBox4 = New System.Windows.Forms.GroupBox()
            Me.lblCustomerNCF = New IntegraMenuUserC.uscLabel()
            Me.vlrTasaOtherNCF = New System.Windows.Forms.TextBox()
            Me.UscLabel3 = New IntegraMenuUserC.uscLabel()
            Me.cboCoinNCF = New System.Windows.Forms.ComboBox()
            Me.lblNameCustomerNCF = New IntegraMenuUserC.uscLabel()
            Me.UscLabel5 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel6 = New IntegraMenuUserC.uscLabel()
            Me.btnCustomerSearchOtherNCF = New IntegraMenuUserC.uscIntegraBoton()
            Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
            Me.UscLabel7 = New IntegraMenuUserC.uscLabel()
            Me.txtIdentificationNCF = New System.Windows.Forms.TextBox()
            Me.UscLabel8 = New IntegraMenuUserC.uscLabel()
            Me.txtFare = New System.Windows.Forms.TextBox()
            Me.cmbTypeConceptOtherNCF = New System.Windows.Forms.ComboBox()
            Me.txtBaseNCF = New System.Windows.Forms.TextBox()
            Me.UscLabel9 = New IntegraMenuUserC.uscLabel()
            Me.lblBaseNCF = New IntegraMenuUserC.uscLabel()
            Me.btnmAddItemONCF = New IntegraMenuUserC.uscIntegraBoton()
            Me.UscLabel11 = New IntegraMenuUserC.uscLabel()
            Me.UscIntegraBoton3 = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtSupplierNameNCF = New System.Windows.Forms.TextBox()
            Me.GroupBox5 = New System.Windows.Forms.GroupBox()
            Me.btnCancelNoteNCF = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblValueNotaNCF = New IntegraMenuUserC.uscLabel()
            Me.txtValueNotaNCF = New System.Windows.Forms.TextBox()
            Me.dtgrOthernoteNCF = New System.Windows.Forms.DataGrid()
            Me.btnSaveOtherNoteCNCF = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdTxtSearchSupplierNCF = New IntegraMenuUserC.uscIntegraBoton()
            Me.UscLabel13 = New IntegraMenuUserC.uscLabel()
            Me.txtSupplierDocNCF = New System.Windows.Forms.TextBox()
            Me.grpNotesOption = New System.Windows.Forms.GroupBox()
            Me.rdbtnOtherNoteComision = New System.Windows.Forms.RadioButton()
            Me.txtTaxe6 = New System.Windows.Forms.TextBox()
            Me.txtTaxe5 = New System.Windows.Forms.TextBox()
            Me.txtTaxe4 = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtTaxe3 = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.TextBox8 = New System.Windows.Forms.TextBox()
            Me.Label13 = New IntegraMenuUserC.uscLabel()
            Me.TextBox9 = New System.Windows.Forms.TextBox()
            Me.txtTaxe2 = New System.Windows.Forms.TextBox()
            Me.Label14 = New IntegraMenuUserC.uscLabel()
            Me.rdbtnReemNote = New System.Windows.Forms.RadioButton()
            Me.rdbtnAnulTkt = New System.Windows.Forms.RadioButton()
            Me.rdbtnOtherNote = New System.Windows.Forms.RadioButton()
            Me.tbViewDetailNote = New System.Windows.Forms.TabPage()
            Me.grInvoice = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle8 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn33 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn34 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn35 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.grItems = New System.Windows.Forms.GroupBox()
            Me.txtNote = New System.Windows.Forms.TextBox()
            Me.lblNote = New IntegraMenuUserC.uscLabel()
            Me.lblIdenti = New IntegraMenuUserC.uscLabel()
            Me.lblCustom = New IntegraMenuUserC.uscLabel()
            Me.txtIdenti = New System.Windows.Forms.TextBox()
            Me.txtName = New System.Windows.Forms.TextBox()
            Me.grdDetailNote = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle6 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn24 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn25 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTableStyle7 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn26 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn28 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn29 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn30 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn31 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn32 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.TabPrint = New System.Windows.Forms.TabPage()
            Me.btnExportar = New IntegraMenuUserC.uscIntegraBoton()
            Me.Button4 = New IntegraMenuUserC.uscIntegraBoton()
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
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
            Me.chkIVANCF = New System.Windows.Forms.CheckBox()
            Me.chkRETNCF = New System.Windows.Forms.CheckBox()
            Me.chkICANCF = New System.Windows.Forms.CheckBox()
            Me.DataGridTableStyle9 = New System.Windows.Forms.DataGridTableStyle()
            Me.chkSinReferenciaNCF = New System.Windows.Forms.CheckBox()
            Me.cboReteIva = New System.Windows.Forms.ComboBox()
            Me.UscLabel2 = New IntegraMenuUserC.uscLabel()
            Me.txtValueReteIVANCF = New System.Windows.Forms.TextBox()
            Me.UscLabel4 = New IntegraMenuUserC.uscLabel()
            Me.chkRetIVANCF = New System.Windows.Forms.CheckBox()
            Me.tabListDetail.SuspendLayout()
            Me.tabList.SuspendLayout()
            Me.Panel5.SuspendLayout()
            CType(Me.grdListNotes, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.Panel4.SuspendLayout()
            Me.tabNotesCredit.SuspendLayout()
            Me.tbcNotas.SuspendLayout()
            Me.tbcReembolso.SuspendLayout()
            Me.grpReemNote.SuspendLayout()
            Me.grpReembolso.SuspendLayout()
            CType(Me.dtGridItinerary, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.picboxReem, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grpTktAdd.SuspendLayout()
            CType(Me.dtGrigTktAdd, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tbcAnulacion.SuspendLayout()
            Me.grpAnulTkt.SuspendLayout()
            CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grpAnulacionA.SuspendLayout()
            CType(Me.dtGridItineraryA, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grpTktAddA.SuspendLayout()
            CType(Me.dtGridTktAddA, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tbcOther.SuspendLayout()
            Me.grpOtherNc.SuspendLayout()
            Me.grNoteHeader.SuspendLayout()
            Me.grOtherIt.SuspendLayout()
            CType(Me.dtgrOthernote, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tbcNotesNCF.SuspendLayout()
            Me.grpNCF.SuspendLayout()
            Me.GroupBox4.SuspendLayout()
            Me.GroupBox5.SuspendLayout()
            CType(Me.dtgrOthernoteNCF, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grpNotesOption.SuspendLayout()
            Me.tbViewDetailNote.SuspendLayout()
            CType(Me.grInvoice, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.grdDetailNote, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabPrint.SuspendLayout()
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
            'tabListDetail
            '
            Me.tabListDetail.Controls.Add(Me.tabList)
            Me.tabListDetail.Controls.Add(Me.tabNotesCredit)
            Me.tabListDetail.Controls.Add(Me.tbViewDetailNote)
            Me.tabListDetail.Controls.Add(Me.TabPrint)
            Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(1073, 590)
            Me.tabListDetail.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.Panel5)
            Me.tabList.Controls.Add(Me.Panel4)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(1065, 564)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'Panel5
            '
            Me.Panel5.Controls.Add(Me.grdListNotes)
            Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel5.Location = New System.Drawing.Point(0, 0)
            Me.Panel5.Name = "Panel5"
            Me.Panel5.Size = New System.Drawing.Size(1065, 521)
            Me.Panel5.TabIndex = 5
            '
            'grdListNotes
            '
            Me.grdListNotes.DataMember = ""
            Me.grdListNotes.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListNotes.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListNotes.Location = New System.Drawing.Point(0, 0)
            Me.grdListNotes.Name = "grdListNotes"
            Me.grdListNotes.ReadOnly = True
            Me.grdListNotes.Size = New System.Drawing.Size(1065, 521)
            Me.grdListNotes.TabIndex = 0
            Me.grdListNotes.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListNotes
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn19, Me.DataGridTextBoxColumn20, Me.DataGridTextBoxColumn37, Me.DataGridTextBoxColumn22, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn27, Me.DataGridTextBoxColumn41, Me.DataGridTextBoxColumn42, Me.DataGridTextBoxColumn43, Me.DataGridTextBoxColumn44})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "REGISTRO"
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "NUMERO"
            Me.DataGridTextBoxColumn2.Width = 62
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "CONCEPTO"
            Me.DataGridTextBoxColumn3.Width = 115
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = "dd/MM/yyyy"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "FECHA"
            Me.DataGridTextBoxColumn4.Width = 70
            '
            'DataGridTextBoxColumn19
            '
            Me.DataGridTextBoxColumn19.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn19.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn19.FormatInfo = Nothing
            Me.DataGridTextBoxColumn19.HeaderText = "VALOR"
            Me.DataGridTextBoxColumn19.Width = 70
            '
            'DataGridTextBoxColumn20
            '
            Me.DataGridTextBoxColumn20.Format = ""
            Me.DataGridTextBoxColumn20.FormatInfo = Nothing
            Me.DataGridTextBoxColumn20.HeaderText = "NOMBRES"
            Me.DataGridTextBoxColumn20.Width = 175
            '
            'DataGridTextBoxColumn37
            '
            Me.DataGridTextBoxColumn37.Format = ""
            Me.DataGridTextBoxColumn37.FormatInfo = Nothing
            Me.DataGridTextBoxColumn37.HeaderText = "MONEDA"
            Me.DataGridTextBoxColumn37.Width = 65
            '
            'DataGridTextBoxColumn22
            '
            Me.DataGridTextBoxColumn22.Format = ""
            Me.DataGridTextBoxColumn22.FormatInfo = Nothing
            Me.DataGridTextBoxColumn22.HeaderText = "SUCURSAL"
            Me.DataGridTextBoxColumn22.Width = 175
            '
            'DataGridTextBoxColumn21
            '
            Me.DataGridTextBoxColumn21.Format = ""
            Me.DataGridTextBoxColumn21.FormatInfo = Nothing
            Me.DataGridTextBoxColumn21.HeaderText = "ESTADO"
            Me.DataGridTextBoxColumn21.Width = 75
            '
            'DataGridTextBoxColumn27
            '
            Me.DataGridTextBoxColumn27.Format = ""
            Me.DataGridTextBoxColumn27.FormatInfo = Nothing
            Me.DataGridTextBoxColumn27.HeaderText = "IDSUC"
            Me.DataGridTextBoxColumn27.Width = 75
            '
            'DataGridTextBoxColumn41
            '
            Me.DataGridTextBoxColumn41.Format = ""
            Me.DataGridTextBoxColumn41.FormatInfo = Nothing
            Me.DataGridTextBoxColumn41.HeaderText = "Tipo"
            Me.DataGridTextBoxColumn41.Width = 75
            '
            'DataGridTextBoxColumn42
            '
            Me.DataGridTextBoxColumn42.Format = ""
            Me.DataGridTextBoxColumn42.FormatInfo = Nothing
            Me.DataGridTextBoxColumn42.Width = 0
            '
            'DataGridTextBoxColumn43
            '
            Me.DataGridTextBoxColumn43.Format = ""
            Me.DataGridTextBoxColumn43.FormatInfo = Nothing
            Me.DataGridTextBoxColumn43.Width = 0
            '
            'DataGridTextBoxColumn44
            '
            Me.DataGridTextBoxColumn44.Format = ""
            Me.DataGridTextBoxColumn44.FormatInfo = Nothing
            Me.DataGridTextBoxColumn44.HeaderText = "NOTA ELECTRONICA"
            Me.DataGridTextBoxColumn44.Width = 0
            '
            'Panel4
            '
            Me.Panel4.Controls.Add(Me.chkOriginal)
            Me.Panel4.Controls.Add(Me.btImprimir)
            Me.Panel4.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.Panel4.Location = New System.Drawing.Point(0, 521)
            Me.Panel4.Name = "Panel4"
            Me.Panel4.Size = New System.Drawing.Size(1065, 43)
            Me.Panel4.TabIndex = 4
            '
            'chkOriginal
            '
            Me.chkOriginal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.chkOriginal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.chkOriginal.Location = New System.Drawing.Point(788, 13)
            Me.chkOriginal.Name = "chkOriginal"
            Me.chkOriginal.Size = New System.Drawing.Size(224, 22)
            Me.chkOriginal.TabIndex = 3
            Me.chkOriginal.Text = "Imprimir documento sin marca COPIA "
            '
            'btImprimir
            '
            Me.btImprimir.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btImprimir.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btImprimir.Image = CType(resources.GetObject("btImprimir.Image"), System.Drawing.Image)
            Me.btImprimir.Location = New System.Drawing.Point(1018, 9)
            Me.btImprimir.Name = "btImprimir"
            Me.btImprimir.Size = New System.Drawing.Size(35, 29)
            Me.btImprimir.TabIndex = 1
            Me.tipbtnCargar.SetToolTip(Me.btImprimir, "Imprimir Nota Credito")
            Me.btImprimir.UseVisualStyleBackColor = False
            '
            'tabNotesCredit
            '
            Me.tabNotesCredit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
            Me.tabNotesCredit.Controls.Add(Me.tbcNotas)
            Me.tabNotesCredit.Controls.Add(Me.grpNotesOption)
            Me.tabNotesCredit.Location = New System.Drawing.Point(4, 22)
            Me.tabNotesCredit.Name = "tabNotesCredit"
            Me.tabNotesCredit.Size = New System.Drawing.Size(1065, 564)
            Me.tabNotesCredit.TabIndex = 1
            Me.tabNotesCredit.Text = "Detalles"
            '
            'tbcNotas
            '
            Me.tbcNotas.Controls.Add(Me.tbcReembolso)
            Me.tbcNotas.Controls.Add(Me.tbcAnulacion)
            Me.tbcNotas.Controls.Add(Me.tbcOther)
            Me.tbcNotas.Controls.Add(Me.tbcNotesNCF)
            Me.tbcNotas.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tbcNotas.Location = New System.Drawing.Point(0, 45)
            Me.tbcNotas.Name = "tbcNotas"
            Me.tbcNotas.SelectedIndex = 0
            Me.tbcNotas.Size = New System.Drawing.Size(1061, 515)
            Me.tbcNotas.TabIndex = 41
            '
            'tbcReembolso
            '
            Me.tbcReembolso.Controls.Add(Me.grpReemNote)
            Me.tbcReembolso.Location = New System.Drawing.Point(4, 22)
            Me.tbcReembolso.Name = "tbcReembolso"
            Me.tbcReembolso.Padding = New System.Windows.Forms.Padding(3)
            Me.tbcReembolso.Size = New System.Drawing.Size(1053, 489)
            Me.tbcReembolso.TabIndex = 0
            Me.tbcReembolso.Text = "Reembolso"
            Me.tbcReembolso.UseVisualStyleBackColor = True
            '
            'grpReemNote
            '
            Me.grpReemNote.Controls.Add(Me.grpReembolso)
            Me.grpReemNote.Controls.Add(Me.btnCancelar)
            Me.grpReemNote.Controls.Add(Me.txtTotalR)
            Me.grpReemNote.Controls.Add(Me.lblTotalR)
            Me.grpReemNote.Controls.Add(Me.picboxReem)
            Me.grpReemNote.Controls.Add(Me.btnAddTkt)
            Me.grpReemNote.Controls.Add(Me.grpTktAdd)
            Me.grpReemNote.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grpReemNote.Location = New System.Drawing.Point(3, 3)
            Me.grpReemNote.Name = "grpReemNote"
            Me.grpReemNote.Size = New System.Drawing.Size(1047, 483)
            Me.grpReemNote.TabIndex = 41
            Me.grpReemNote.TabStop = False
            Me.grpReemNote.Text = "Reembolso"
            Me.grpReemNote.Visible = False
            '
            'grpReembolso
            '
            Me.grpReembolso.Controls.Add(Me.dtGridItinerary)
            Me.grpReembolso.Controls.Add(Me.chkIncluirEnReporte)
            Me.grpReembolso.Controls.Add(Me.txtTRM)
            Me.grpReembolso.Controls.Add(Me.lblTRM)
            Me.grpReembolso.Controls.Add(Me.dtpDateNote)
            Me.grpReembolso.Controls.Add(Me.lblDateNote)
            Me.grpReembolso.Controls.Add(Me.txtForm)
            Me.grpReembolso.Controls.Add(Me.lblAerolinea)
            Me.grpReembolso.Controls.Add(Me.txtSupplier)
            Me.grpReembolso.Controls.Add(Me.txtnmSupplierR)
            Me.grpReembolso.Controls.Add(Me.btnSupplierFind)
            Me.grpReembolso.Controls.Add(Me.lblNumero)
            Me.grpReembolso.Controls.Add(Me.txtNumber)
            Me.grpReembolso.Controls.Add(Me.btnLoad)
            Me.grpReembolso.Controls.Add(Me.lblNumberInvoice)
            Me.grpReembolso.Controls.Add(Me.txtNumberInvoice)
            Me.grpReembolso.Controls.Add(Me.lblDateInvoice)
            Me.grpReembolso.Controls.Add(Me.txtDateInvoice)
            Me.grpReembolso.Controls.Add(Me.lblBalance)
            Me.grpReembolso.Controls.Add(Me.txtBalance)
            Me.grpReembolso.Controls.Add(Me.lblCustomerName)
            Me.grpReembolso.Controls.Add(Me.txtCustomerName)
            Me.grpReembolso.Location = New System.Drawing.Point(8, 15)
            Me.grpReembolso.Name = "grpReembolso"
            Me.grpReembolso.Size = New System.Drawing.Size(405, 370)
            Me.grpReembolso.TabIndex = 66
            Me.grpReembolso.TabStop = False
            '
            'dtGridItinerary
            '
            Me.dtGridItinerary.CaptionForeColor = System.Drawing.SystemColors.HighlightText
            Me.dtGridItinerary.CaptionText = "Itinerario"
            Me.dtGridItinerary.DataMember = ""
            Me.dtGridItinerary.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtGridItinerary.LinkColor = System.Drawing.SystemColors.ActiveCaption
            Me.dtGridItinerary.Location = New System.Drawing.Point(12, 178)
            Me.dtGridItinerary.Name = "dtGridItinerary"
            Me.dtGridItinerary.Size = New System.Drawing.Size(334, 186)
            Me.dtGridItinerary.TabIndex = 49
            Me.dtGridItinerary.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.DataGrid = Me.dtGridItinerary
            Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridBoolColumn1})
            Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Origen"
            Me.DataGridTextBoxColumn8.Width = 50
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Destino"
            Me.DataGridTextBoxColumn9.Width = 50
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn10.Width = 80
            '
            'DataGridBoolColumn1
            '
            Me.DataGridBoolColumn1.HeaderText = "Reembolsar"
            Me.DataGridBoolColumn1.Width = 75
            '
            'chkIncluirEnReporte
            '
            Me.chkIncluirEnReporte.AutoSize = True
            Me.chkIncluirEnReporte.Checked = True
            Me.chkIncluirEnReporte.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkIncluirEnReporte.Location = New System.Drawing.Point(216, 109)
            Me.chkIncluirEnReporte.Name = "chkIncluirEnReporte"
            Me.chkIncluirEnReporte.Size = New System.Drawing.Size(105, 17)
            Me.chkIncluirEnReporte.TabIndex = 48
            Me.chkIncluirEnReporte.Text = "IncluirEnReporte"
            '
            'txtTRM
            '
            Me.txtTRM.Location = New System.Drawing.Point(326, 12)
            Me.txtTRM.Name = "txtTRM"
            Me.txtTRM.Size = New System.Drawing.Size(72, 20)
            Me.txtTRM.TabIndex = 2
            '
            'lblTRM
            '
            Me.lblTRM.AutoSize = True
            Me.lblTRM.Location = New System.Drawing.Point(200, 13)
            Me.lblTRM.Name = "lblTRM"
            Me.lblTRM.Size = New System.Drawing.Size(67, 13)
            Me.lblTRM.TabIndex = 45
            Me.lblTRM.Text = "Tasa del Dia"
            '
            'dtpDateNote
            '
            Me.dtpDateNote.CustomFormat = "dd/MM/yyyy"
            Me.dtpDateNote.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDateNote.Location = New System.Drawing.Point(112, 15)
            Me.dtpDateNote.Name = "dtpDateNote"
            Me.dtpDateNote.Size = New System.Drawing.Size(88, 20)
            Me.dtpDateNote.TabIndex = 1
            '
            'lblDateNote
            '
            Me.lblDateNote.AutoSize = True
            Me.lblDateNote.Location = New System.Drawing.Point(8, 15)
            Me.lblDateNote.Name = "lblDateNote"
            Me.lblDateNote.Size = New System.Drawing.Size(43, 13)
            Me.lblDateNote.TabIndex = 0
            Me.lblDateNote.Text = "Fecha :"
            '
            'txtForm
            '
            Me.txtForm.Location = New System.Drawing.Point(112, 58)
            Me.txtForm.Name = "txtForm"
            Me.txtForm.Size = New System.Drawing.Size(58, 20)
            Me.txtForm.TabIndex = 6
            '
            'lblAerolinea
            '
            Me.lblAerolinea.AutoSize = True
            Me.lblAerolinea.Location = New System.Drawing.Point(8, 37)
            Me.lblAerolinea.Name = "lblAerolinea"
            Me.lblAerolinea.Size = New System.Drawing.Size(59, 13)
            Me.lblAerolinea.TabIndex = 26
            Me.lblAerolinea.Text = "Aerolínea :"
            '
            'txtSupplier
            '
            Me.txtSupplier.Location = New System.Drawing.Point(112, 36)
            Me.txtSupplier.Name = "txtSupplier"
            Me.txtSupplier.Size = New System.Drawing.Size(58, 20)
            Me.txtSupplier.TabIndex = 3
            '
            'txtnmSupplierR
            '
            Me.txtnmSupplierR.Enabled = False
            Me.txtnmSupplierR.Location = New System.Drawing.Point(176, 36)
            Me.txtnmSupplierR.Name = "txtnmSupplierR"
            Me.txtnmSupplierR.Size = New System.Drawing.Size(186, 20)
            Me.txtnmSupplierR.TabIndex = 4
            '
            'btnSupplierFind
            '
            Me.btnSupplierFind.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnSupplierFind.Location = New System.Drawing.Point(368, 36)
            Me.btnSupplierFind.Name = "btnSupplierFind"
            Me.btnSupplierFind.Size = New System.Drawing.Size(24, 19)
            Me.btnSupplierFind.TabIndex = 5
            Me.btnSupplierFind.Text = "..."
            Me.btnSupplierFind.UseVisualStyleBackColor = False
            '
            'lblNumero
            '
            Me.lblNumero.AutoSize = True
            Me.lblNumero.Location = New System.Drawing.Point(8, 59)
            Me.lblNumero.Name = "lblNumero"
            Me.lblNumero.Size = New System.Drawing.Size(60, 13)
            Me.lblNumero.TabIndex = 29
            Me.lblNumero.Text = "Tiquete No"
            '
            'txtNumber
            '
            Me.txtNumber.Location = New System.Drawing.Point(176, 58)
            Me.txtNumber.Name = "txtNumber"
            Me.txtNumber.Size = New System.Drawing.Size(146, 20)
            Me.txtNumber.TabIndex = 7
            '
            'btnLoad
            '
            Me.btnLoad.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnLoad.Location = New System.Drawing.Point(350, 58)
            Me.btnLoad.Name = "btnLoad"
            Me.btnLoad.Size = New System.Drawing.Size(50, 19)
            Me.btnLoad.TabIndex = 8
            Me.btnLoad.Text = "Cargar"
            Me.tipbtnCargar.SetToolTip(Me.btnLoad, "Carga datos del Tiquete")
            Me.btnLoad.UseVisualStyleBackColor = False
            '
            'lblNumberInvoice
            '
            Me.lblNumberInvoice.AutoSize = True
            Me.lblNumberInvoice.Enabled = False
            Me.lblNumberInvoice.Location = New System.Drawing.Point(8, 88)
            Me.lblNumberInvoice.Name = "lblNumberInvoice"
            Me.lblNumberInvoice.Size = New System.Drawing.Size(49, 13)
            Me.lblNumberInvoice.TabIndex = 34
            Me.lblNumberInvoice.Text = "Factura :"
            '
            'txtNumberInvoice
            '
            Me.txtNumberInvoice.Enabled = False
            Me.txtNumberInvoice.Location = New System.Drawing.Point(112, 87)
            Me.txtNumberInvoice.Name = "txtNumberInvoice"
            Me.txtNumberInvoice.Size = New System.Drawing.Size(98, 20)
            Me.txtNumberInvoice.TabIndex = 9
            '
            'lblDateInvoice
            '
            Me.lblDateInvoice.AutoSize = True
            Me.lblDateInvoice.Enabled = False
            Me.lblDateInvoice.Location = New System.Drawing.Point(216, 87)
            Me.lblDateInvoice.Name = "lblDateInvoice"
            Me.lblDateInvoice.Size = New System.Drawing.Size(40, 13)
            Me.lblDateInvoice.TabIndex = 36
            Me.lblDateInvoice.Text = "Fecha:"
            '
            'txtDateInvoice
            '
            Me.txtDateInvoice.Enabled = False
            Me.txtDateInvoice.Location = New System.Drawing.Point(272, 87)
            Me.txtDateInvoice.Name = "txtDateInvoice"
            Me.txtDateInvoice.Size = New System.Drawing.Size(72, 20)
            Me.txtDateInvoice.TabIndex = 10
            '
            'lblBalance
            '
            Me.lblBalance.AutoSize = True
            Me.lblBalance.Enabled = False
            Me.lblBalance.Location = New System.Drawing.Point(8, 110)
            Me.lblBalance.Name = "lblBalance"
            Me.lblBalance.Size = New System.Drawing.Size(40, 13)
            Me.lblBalance.TabIndex = 43
            Me.lblBalance.Text = "Saldo :"
            '
            'txtBalance
            '
            Me.txtBalance.Enabled = False
            Me.txtBalance.Location = New System.Drawing.Point(112, 109)
            Me.txtBalance.Name = "txtBalance"
            Me.txtBalance.Size = New System.Drawing.Size(98, 20)
            Me.txtBalance.TabIndex = 11
            '
            'lblCustomerName
            '
            Me.lblCustomerName.AutoSize = True
            Me.lblCustomerName.Enabled = False
            Me.lblCustomerName.Location = New System.Drawing.Point(8, 132)
            Me.lblCustomerName.Name = "lblCustomerName"
            Me.lblCustomerName.Size = New System.Drawing.Size(45, 13)
            Me.lblCustomerName.TabIndex = 38
            Me.lblCustomerName.Text = "Cliente :"
            '
            'txtCustomerName
            '
            Me.txtCustomerName.Enabled = False
            Me.txtCustomerName.Location = New System.Drawing.Point(112, 131)
            Me.txtCustomerName.Name = "txtCustomerName"
            Me.txtCustomerName.Size = New System.Drawing.Size(200, 20)
            Me.txtCustomerName.TabIndex = 12
            '
            'btnCancelar
            '
            Me.btnCancelar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCancelar.Location = New System.Drawing.Point(941, 215)
            Me.btnCancelar.Name = "btnCancelar"
            Me.btnCancelar.Size = New System.Drawing.Size(88, 21)
            Me.btnCancelar.TabIndex = 14
            Me.btnCancelar.Text = "Cancelar"
            Me.tipbtnCargar.SetToolTip(Me.btnCancelar, "Borra datos del tiquete")
            Me.btnCancelar.UseVisualStyleBackColor = False
            '
            'txtTotalR
            '
            Me.txtTotalR.Enabled = False
            Me.txtTotalR.Location = New System.Drawing.Point(489, 216)
            Me.txtTotalR.Name = "txtTotalR"
            Me.txtTotalR.Size = New System.Drawing.Size(136, 20)
            Me.txtTotalR.TabIndex = 12
            Me.txtTotalR.Visible = False
            '
            'lblTotalR
            '
            Me.lblTotalR.AutoSize = True
            Me.lblTotalR.Location = New System.Drawing.Point(435, 219)
            Me.lblTotalR.Name = "lblTotalR"
            Me.lblTotalR.Size = New System.Drawing.Size(48, 13)
            Me.lblTotalR.TabIndex = 65
            Me.lblTotalR.Text = "TOTAL :"
            Me.lblTotalR.Visible = False
            '
            'picboxReem
            '
            Me.picboxReem.Location = New System.Drawing.Point(419, 21)
            Me.picboxReem.Name = "picboxReem"
            Me.picboxReem.Size = New System.Drawing.Size(610, 189)
            Me.picboxReem.TabIndex = 64
            Me.picboxReem.TabStop = False
            '
            'btnAddTkt
            '
            Me.btnAddTkt.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnAddTkt.Enabled = False
            Me.btnAddTkt.Location = New System.Drawing.Point(856, 215)
            Me.btnAddTkt.Name = "btnAddTkt"
            Me.btnAddTkt.Size = New System.Drawing.Size(88, 21)
            Me.btnAddTkt.TabIndex = 13
            Me.btnAddTkt.Text = "Adicionar Item"
            Me.tipbtnCargar.SetToolTip(Me.btnAddTkt, "Ingresa tiquete a la nota crédito")
            Me.btnAddTkt.UseVisualStyleBackColor = False
            '
            'grpTktAdd
            '
            Me.grpTktAdd.Controls.Add(Me.btnCancelRee)
            Me.grpTktAdd.Controls.Add(Me.dtGrigTktAdd)
            Me.grpTktAdd.Controls.Add(Me.btnSaveReembolso)
            Me.grpTktAdd.Controls.Add(Me.lblValorNota)
            Me.grpTktAdd.Controls.Add(Me.txtValorNota)
            Me.grpTktAdd.ForeColor = System.Drawing.SystemColors.ActiveCaption
            Me.grpTktAdd.Location = New System.Drawing.Point(416, 259)
            Me.grpTktAdd.Name = "grpTktAdd"
            Me.grpTktAdd.Size = New System.Drawing.Size(613, 126)
            Me.grpTktAdd.TabIndex = 20
            Me.grpTktAdd.TabStop = False
            '
            'btnCancelRee
            '
            Me.btnCancelRee.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCancelRee.Enabled = False
            Me.btnCancelRee.ForeColor = System.Drawing.SystemColors.ControlText
            Me.btnCancelRee.Location = New System.Drawing.Point(542, 86)
            Me.btnCancelRee.Name = "btnCancelRee"
            Me.btnCancelRee.Size = New System.Drawing.Size(64, 21)
            Me.btnCancelRee.TabIndex = 16
            Me.btnCancelRee.Text = "Cancelar"
            Me.TlTip1.SetToolTip(Me.btnCancelRee, "Cancela Reembolso")
            Me.btnCancelRee.UseVisualStyleBackColor = False
            '
            'dtGrigTktAdd
            '
            Me.dtGrigTktAdd.CaptionText = "Items Ingresados"
            Me.dtGrigTktAdd.DataMember = ""
            Me.dtGrigTktAdd.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtGrigTktAdd.LinkColor = System.Drawing.SystemColors.ActiveCaption
            Me.dtGrigTktAdd.Location = New System.Drawing.Point(8, 7)
            Me.dtGrigTktAdd.Name = "dtGrigTktAdd"
            Me.dtGrigTktAdd.ReadOnly = True
            Me.dtGrigTktAdd.Size = New System.Drawing.Size(464, 111)
            Me.dtGrigTktAdd.TabIndex = 19
            Me.dtGrigTktAdd.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle5})
            '
            'DataGridTableStyle5
            '
            Me.DataGridTableStyle5.DataGrid = Me.dtGrigTktAdd
            Me.DataGridTableStyle5.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn36, Me.DataGridTextBoxColumn38, Me.DataGridTextBoxColumn39, Me.DataGridTextBoxColumn40, Me.DataGridTextBoxColumn45})
            Me.DataGridTableStyle5.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "Aerolínea"
            Me.DataGridTextBoxColumn15.Width = 55
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = ""
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "Serie/PNR"
            Me.DataGridTextBoxColumn16.Width = 40
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Format = ""
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "Número"
            Me.DataGridTextBoxColumn17.Width = 60
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn18.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.HeaderText = "Valor"
            Me.DataGridTextBoxColumn18.Width = 90
            '
            'DataGridTextBoxColumn36
            '
            Me.DataGridTextBoxColumn36.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn36.Format = "###,###.00"
            Me.DataGridTextBoxColumn36.FormatInfo = Nothing
            Me.DataGridTextBoxColumn36.HeaderText = "-Penalidad"
            Me.DataGridTextBoxColumn36.Width = 75
            '
            'DataGridTextBoxColumn38
            '
            Me.DataGridTextBoxColumn38.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn38.Format = "###,###.00"
            Me.DataGridTextBoxColumn38.FormatInfo = Nothing
            Me.DataGridTextBoxColumn38.HeaderText = "- Descuentos"
            Me.DataGridTextBoxColumn38.Width = 75
            '
            'DataGridTextBoxColumn39
            '
            Me.DataGridTextBoxColumn39.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn39.Format = ""
            Me.DataGridTextBoxColumn39.FormatInfo = Nothing
            Me.DataGridTextBoxColumn39.HeaderText = "Id"
            Me.DataGridTextBoxColumn39.Width = 1
            '
            'DataGridTextBoxColumn40
            '
            Me.DataGridTextBoxColumn40.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn40.Format = ""
            Me.DataGridTextBoxColumn40.FormatInfo = Nothing
            Me.DataGridTextBoxColumn40.HeaderText = "Tipo"
            Me.DataGridTextBoxColumn40.Width = 120
            '
            'DataGridTextBoxColumn45
            '
            Me.DataGridTextBoxColumn45.Format = ""
            Me.DataGridTextBoxColumn45.FormatInfo = Nothing
            Me.DataGridTextBoxColumn45.HeaderText = "IdInvoice"
            Me.DataGridTextBoxColumn45.Width = 0
            '
            'btnSaveReembolso
            '
            Me.btnSaveReembolso.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnSaveReembolso.Enabled = False
            Me.btnSaveReembolso.ForeColor = System.Drawing.SystemColors.ControlText
            Me.btnSaveReembolso.Location = New System.Drawing.Point(478, 86)
            Me.btnSaveReembolso.Name = "btnSaveReembolso"
            Me.btnSaveReembolso.Size = New System.Drawing.Size(56, 21)
            Me.btnSaveReembolso.TabIndex = 15
            Me.btnSaveReembolso.Text = "Aceptar"
            Me.btnSaveReembolso.UseVisualStyleBackColor = False
            '
            'lblValorNota
            '
            Me.lblValorNota.AutoSize = True
            Me.lblValorNota.ForeColor = System.Drawing.SystemColors.ControlText
            Me.lblValorNota.Location = New System.Drawing.Point(510, 26)
            Me.lblValorNota.Name = "lblValorNota"
            Me.lblValorNota.Size = New System.Drawing.Size(60, 13)
            Me.lblValorNota.TabIndex = 67
            Me.lblValorNota.Text = "Valor Nota:"
            Me.lblValorNota.Visible = False
            '
            'txtValorNota
            '
            Me.txtValorNota.Location = New System.Drawing.Point(478, 48)
            Me.txtValorNota.Name = "txtValorNota"
            Me.txtValorNota.Size = New System.Drawing.Size(120, 20)
            Me.txtValorNota.TabIndex = 68
            Me.txtValorNota.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.txtValorNota.Visible = False
            '
            'tbcAnulacion
            '
            Me.tbcAnulacion.Controls.Add(Me.grpAnulTkt)
            Me.tbcAnulacion.Location = New System.Drawing.Point(4, 22)
            Me.tbcAnulacion.Name = "tbcAnulacion"
            Me.tbcAnulacion.Padding = New System.Windows.Forms.Padding(3)
            Me.tbcAnulacion.Size = New System.Drawing.Size(1053, 489)
            Me.tbcAnulacion.TabIndex = 1
            Me.tbcAnulacion.Text = "Anulacion"
            Me.tbcAnulacion.UseVisualStyleBackColor = True
            '
            'grpAnulTkt
            '
            Me.grpAnulTkt.Controls.Add(Me.btnCancelarA)
            Me.grpAnulTkt.Controls.Add(Me.txtTotalA)
            Me.grpAnulTkt.Controls.Add(Me.lblTotalA)
            Me.grpAnulTkt.Controls.Add(Me.PictureBox1)
            Me.grpAnulTkt.Controls.Add(Me.btnAddIem)
            Me.grpAnulTkt.Controls.Add(Me.grpAnulacionA)
            Me.grpAnulTkt.Controls.Add(Me.grpTktAddA)
            Me.grpAnulTkt.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grpAnulTkt.Location = New System.Drawing.Point(3, 3)
            Me.grpAnulTkt.Name = "grpAnulTkt"
            Me.grpAnulTkt.Size = New System.Drawing.Size(1047, 483)
            Me.grpAnulTkt.TabIndex = 22
            Me.grpAnulTkt.TabStop = False
            Me.grpAnulTkt.Text = "Anulación Tiquete "
            Me.grpAnulTkt.Visible = False
            '
            'btnCancelarA
            '
            Me.btnCancelarA.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCancelarA.Enabled = False
            Me.btnCancelarA.Location = New System.Drawing.Point(709, 141)
            Me.btnCancelarA.Name = "btnCancelarA"
            Me.btnCancelarA.Size = New System.Drawing.Size(88, 21)
            Me.btnCancelarA.TabIndex = 14
            Me.btnCancelarA.Text = "Cancelar"
            Me.tipbtnCargar.SetToolTip(Me.btnCancelarA, "Borra  datos del tiquete")
            Me.btnCancelarA.UseVisualStyleBackColor = False
            '
            'txtTotalA
            '
            Me.txtTotalA.Location = New System.Drawing.Point(488, 141)
            Me.txtTotalA.Name = "txtTotalA"
            Me.txtTotalA.Size = New System.Drawing.Size(100, 20)
            Me.txtTotalA.TabIndex = 97
            Me.txtTotalA.Visible = False
            '
            'lblTotalA
            '
            Me.lblTotalA.AutoSize = True
            Me.lblTotalA.Location = New System.Drawing.Point(360, 141)
            Me.lblTotalA.Name = "lblTotalA"
            Me.lblTotalA.Size = New System.Drawing.Size(51, 13)
            Me.lblTotalA.TabIndex = 96
            Me.lblTotalA.Text = "TOTAL  :"
            Me.lblTotalA.Visible = False
            '
            'PictureBox1
            '
            Me.PictureBox1.Location = New System.Drawing.Point(357, 15)
            Me.PictureBox1.Name = "PictureBox1"
            Me.PictureBox1.Size = New System.Drawing.Size(264, 119)
            Me.PictureBox1.TabIndex = 95
            Me.PictureBox1.TabStop = False
            '
            'btnAddIem
            '
            Me.btnAddIem.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnAddIem.Enabled = False
            Me.btnAddIem.Location = New System.Drawing.Point(616, 141)
            Me.btnAddIem.Name = "btnAddIem"
            Me.btnAddIem.Size = New System.Drawing.Size(88, 21)
            Me.btnAddIem.TabIndex = 13
            Me.btnAddIem.Text = "Adicionar Item"
            Me.tipbtnCargar.SetToolTip(Me.btnAddIem, "Ingresa tiquete a la nota credito")
            Me.btnAddIem.UseVisualStyleBackColor = False
            '
            'grpAnulacionA
            '
            Me.grpAnulacionA.Controls.Add(Me.txtTRMA)
            Me.grpAnulacionA.Controls.Add(Me.lblTrmA)
            Me.grpAnulacionA.Controls.Add(Me.txtnmSupplier)
            Me.grpAnulacionA.Controls.Add(Me.dtpDateNoteA)
            Me.grpAnulacionA.Controls.Add(Me.txtCustomerA)
            Me.grpAnulacionA.Controls.Add(Me.lblCustomerA)
            Me.grpAnulacionA.Controls.Add(Me.txtBalanceA)
            Me.grpAnulacionA.Controls.Add(Me.lblDateNoteA)
            Me.grpAnulacionA.Controls.Add(Me.lblBalanceA)
            Me.grpAnulacionA.Controls.Add(Me.btnLoadA)
            Me.grpAnulacionA.Controls.Add(Me.txtDateInvoiceA)
            Me.grpAnulacionA.Controls.Add(Me.lblDateNoteAn)
            Me.grpAnulacionA.Controls.Add(Me.txtNumberInvoiceA)
            Me.grpAnulacionA.Controls.Add(Me.lblInvoiceNumberA)
            Me.grpAnulacionA.Controls.Add(Me.btnFindSupplier)
            Me.grpAnulacionA.Controls.Add(Me.txtNumberA)
            Me.grpAnulacionA.Controls.Add(Me.txtFormA)
            Me.grpAnulacionA.Controls.Add(Me.txtSupplierA)
            Me.grpAnulacionA.Controls.Add(Me.lblNumberA)
            Me.grpAnulacionA.Controls.Add(Me.lblSupplierA)
            Me.grpAnulacionA.Controls.Add(Me.dtGridItineraryA)
            Me.grpAnulacionA.Location = New System.Drawing.Point(8, 15)
            Me.grpAnulacionA.Name = "grpAnulacionA"
            Me.grpAnulacionA.Size = New System.Drawing.Size(343, 364)
            Me.grpAnulacionA.TabIndex = 40
            Me.grpAnulacionA.TabStop = False
            '
            'txtTRMA
            '
            Me.txtTRMA.Location = New System.Drawing.Point(248, 15)
            Me.txtTRMA.Name = "txtTRMA"
            Me.txtTRMA.Size = New System.Drawing.Size(64, 20)
            Me.txtTRMA.TabIndex = 2
            '
            'lblTrmA
            '
            Me.lblTrmA.AutoSize = True
            Me.lblTrmA.Location = New System.Drawing.Point(176, 15)
            Me.lblTrmA.Name = "lblTrmA"
            Me.lblTrmA.Size = New System.Drawing.Size(67, 13)
            Me.lblTrmA.TabIndex = 62
            Me.lblTrmA.Text = "Tasa del Dia"
            '
            'txtnmSupplier
            '
            Me.txtnmSupplier.Enabled = False
            Me.txtnmSupplier.Location = New System.Drawing.Point(151, 45)
            Me.txtnmSupplier.Name = "txtnmSupplier"
            Me.txtnmSupplier.Size = New System.Drawing.Size(167, 20)
            Me.txtnmSupplier.TabIndex = 4
            '
            'dtpDateNoteA
            '
            Me.dtpDateNoteA.CustomFormat = "dd/MM/yyyy"
            Me.dtpDateNoteA.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDateNoteA.Location = New System.Drawing.Point(80, 15)
            Me.dtpDateNoteA.Name = "dtpDateNoteA"
            Me.dtpDateNoteA.Size = New System.Drawing.Size(88, 20)
            Me.dtpDateNoteA.TabIndex = 1
            '
            'txtCustomerA
            '
            Me.txtCustomerA.Enabled = False
            Me.txtCustomerA.Location = New System.Drawing.Point(80, 134)
            Me.txtCustomerA.Name = "txtCustomerA"
            Me.txtCustomerA.Size = New System.Drawing.Size(224, 20)
            Me.txtCustomerA.TabIndex = 12
            '
            'lblCustomerA
            '
            Me.lblCustomerA.AutoSize = True
            Me.lblCustomerA.Enabled = False
            Me.lblCustomerA.Location = New System.Drawing.Point(8, 134)
            Me.lblCustomerA.Name = "lblCustomerA"
            Me.lblCustomerA.Size = New System.Drawing.Size(45, 13)
            Me.lblCustomerA.TabIndex = 61
            Me.lblCustomerA.Text = "Cliente :"
            '
            'txtBalanceA
            '
            Me.txtBalanceA.Enabled = False
            Me.txtBalanceA.Location = New System.Drawing.Point(80, 111)
            Me.txtBalanceA.Name = "txtBalanceA"
            Me.txtBalanceA.Size = New System.Drawing.Size(80, 20)
            Me.txtBalanceA.TabIndex = 11
            '
            'lblDateNoteA
            '
            Me.lblDateNoteA.AutoSize = True
            Me.lblDateNoteA.Location = New System.Drawing.Point(8, 15)
            Me.lblDateNoteA.Name = "lblDateNoteA"
            Me.lblDateNoteA.Size = New System.Drawing.Size(43, 13)
            Me.lblDateNoteA.TabIndex = 45
            Me.lblDateNoteA.Text = "Fecha :"
            '
            'lblBalanceA
            '
            Me.lblBalanceA.AutoSize = True
            Me.lblBalanceA.Enabled = False
            Me.lblBalanceA.Location = New System.Drawing.Point(8, 111)
            Me.lblBalanceA.Name = "lblBalanceA"
            Me.lblBalanceA.Size = New System.Drawing.Size(40, 13)
            Me.lblBalanceA.TabIndex = 59
            Me.lblBalanceA.Text = "Saldo :"
            '
            'btnLoadA
            '
            Me.btnLoadA.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnLoadA.Location = New System.Drawing.Point(294, 67)
            Me.btnLoadA.Name = "btnLoadA"
            Me.btnLoadA.Size = New System.Drawing.Size(48, 19)
            Me.btnLoadA.TabIndex = 8
            Me.btnLoadA.Text = "Cargar"
            Me.tipbtnCargar.SetToolTip(Me.btnLoadA, "Carga datos de tiquete")
            Me.btnLoadA.UseVisualStyleBackColor = False
            '
            'txtDateInvoiceA
            '
            Me.txtDateInvoiceA.Enabled = False
            Me.txtDateInvoiceA.Location = New System.Drawing.Point(232, 89)
            Me.txtDateInvoiceA.Name = "txtDateInvoiceA"
            Me.txtDateInvoiceA.Size = New System.Drawing.Size(72, 20)
            Me.txtDateInvoiceA.TabIndex = 10
            '
            'lblDateNoteAn
            '
            Me.lblDateNoteAn.AutoSize = True
            Me.lblDateNoteAn.Enabled = False
            Me.lblDateNoteAn.Location = New System.Drawing.Point(184, 89)
            Me.lblDateNoteAn.Name = "lblDateNoteAn"
            Me.lblDateNoteAn.Size = New System.Drawing.Size(40, 13)
            Me.lblDateNoteAn.TabIndex = 56
            Me.lblDateNoteAn.Text = "Fecha:"
            '
            'txtNumberInvoiceA
            '
            Me.txtNumberInvoiceA.Enabled = False
            Me.txtNumberInvoiceA.Location = New System.Drawing.Point(80, 89)
            Me.txtNumberInvoiceA.Name = "txtNumberInvoiceA"
            Me.txtNumberInvoiceA.Size = New System.Drawing.Size(80, 20)
            Me.txtNumberInvoiceA.TabIndex = 9
            '
            'lblInvoiceNumberA
            '
            Me.lblInvoiceNumberA.AutoSize = True
            Me.lblInvoiceNumberA.Enabled = False
            Me.lblInvoiceNumberA.Location = New System.Drawing.Point(8, 89)
            Me.lblInvoiceNumberA.Name = "lblInvoiceNumberA"
            Me.lblInvoiceNumberA.Size = New System.Drawing.Size(49, 13)
            Me.lblInvoiceNumberA.TabIndex = 54
            Me.lblInvoiceNumberA.Text = "Factura :"
            '
            'btnFindSupplier
            '
            Me.btnFindSupplier.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnFindSupplier.Location = New System.Drawing.Point(318, 45)
            Me.btnFindSupplier.Name = "btnFindSupplier"
            Me.btnFindSupplier.Size = New System.Drawing.Size(24, 19)
            Me.btnFindSupplier.TabIndex = 5
            Me.btnFindSupplier.Text = "..."
            Me.btnFindSupplier.UseVisualStyleBackColor = False
            '
            'txtNumberA
            '
            Me.txtNumberA.Location = New System.Drawing.Point(151, 67)
            Me.txtNumberA.Name = "txtNumberA"
            Me.txtNumberA.Size = New System.Drawing.Size(143, 20)
            Me.txtNumberA.TabIndex = 7
            '
            'txtFormA
            '
            Me.txtFormA.Location = New System.Drawing.Point(80, 67)
            Me.txtFormA.Name = "txtFormA"
            Me.txtFormA.Size = New System.Drawing.Size(65, 20)
            Me.txtFormA.TabIndex = 6
            '
            'txtSupplierA
            '
            Me.txtSupplierA.Location = New System.Drawing.Point(80, 45)
            Me.txtSupplierA.Name = "txtSupplierA"
            Me.txtSupplierA.Size = New System.Drawing.Size(65, 20)
            Me.txtSupplierA.TabIndex = 3
            '
            'lblNumberA
            '
            Me.lblNumberA.AutoSize = True
            Me.lblNumberA.Location = New System.Drawing.Point(8, 67)
            Me.lblNumberA.Name = "lblNumberA"
            Me.lblNumberA.Size = New System.Drawing.Size(63, 13)
            Me.lblNumberA.TabIndex = 49
            Me.lblNumberA.Text = "Tiquete No."
            '
            'lblSupplierA
            '
            Me.lblSupplierA.AutoSize = True
            Me.lblSupplierA.Location = New System.Drawing.Point(8, 45)
            Me.lblSupplierA.Name = "lblSupplierA"
            Me.lblSupplierA.Size = New System.Drawing.Size(59, 13)
            Me.lblSupplierA.TabIndex = 47
            Me.lblSupplierA.Text = "Aerolínea :"
            '
            'dtGridItineraryA
            '
            Me.dtGridItineraryA.CaptionFont = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.dtGridItineraryA.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
            Me.dtGridItineraryA.CaptionText = "Itinerario"
            Me.dtGridItineraryA.DataMember = ""
            Me.dtGridItineraryA.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtGridItineraryA.LinkColor = System.Drawing.SystemColors.ActiveCaption
            Me.dtGridItineraryA.Location = New System.Drawing.Point(8, 156)
            Me.dtGridItineraryA.Name = "dtGridItineraryA"
            Me.dtGridItineraryA.ReadOnly = True
            Me.dtGridItineraryA.Size = New System.Drawing.Size(296, 184)
            Me.dtGridItineraryA.TabIndex = 21
            Me.dtGridItineraryA.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.dtGridItineraryA
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Origen"
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Destino"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn7.Width = 105
            '
            'grpTktAddA
            '
            Me.grpTktAddA.Controls.Add(Me.txtValueNote)
            Me.grpTktAddA.Controls.Add(Me.lblValorNotaA)
            Me.grpTktAddA.Controls.Add(Me.Button3)
            Me.grpTktAddA.Controls.Add(Me.dtGridTktAddA)
            Me.grpTktAddA.Controls.Add(Me.btnSaveAnultkt)
            Me.grpTktAddA.Location = New System.Drawing.Point(357, 163)
            Me.grpTktAddA.Name = "grpTktAddA"
            Me.grpTktAddA.Size = New System.Drawing.Size(616, 216)
            Me.grpTktAddA.TabIndex = 46
            Me.grpTktAddA.TabStop = False
            '
            'txtValueNote
            '
            Me.txtValueNote.Location = New System.Drawing.Point(467, 132)
            Me.txtValueNote.Name = "txtValueNote"
            Me.txtValueNote.Size = New System.Drawing.Size(120, 20)
            Me.txtValueNote.TabIndex = 23
            Me.txtValueNote.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.txtValueNote.Visible = False
            '
            'lblValorNotaA
            '
            Me.lblValorNotaA.AutoSize = True
            Me.lblValorNotaA.Location = New System.Drawing.Point(499, 118)
            Me.lblValorNotaA.Name = "lblValorNotaA"
            Me.lblValorNotaA.Size = New System.Drawing.Size(60, 13)
            Me.lblValorNotaA.TabIndex = 22
            Me.lblValorNotaA.Text = "Valor Nota:"
            Me.lblValorNotaA.Visible = False
            '
            'Button3
            '
            Me.Button3.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.Button3.Location = New System.Drawing.Point(531, 170)
            Me.Button3.Name = "Button3"
            Me.Button3.Size = New System.Drawing.Size(64, 21)
            Me.Button3.TabIndex = 24
            Me.Button3.Text = "Cancelar"
            Me.Button3.UseVisualStyleBackColor = False
            '
            'dtGridTktAddA
            '
            Me.dtGridTktAddA.CaptionText = "Items Ingresados"
            Me.dtGridTktAddA.DataMember = ""
            Me.dtGridTktAddA.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtGridTktAddA.Location = New System.Drawing.Point(8, 7)
            Me.dtGridTktAddA.Name = "dtGridTktAddA"
            Me.dtGridTktAddA.ReadOnly = True
            Me.dtGridTktAddA.Size = New System.Drawing.Size(453, 185)
            Me.dtGridTktAddA.TabIndex = 19
            Me.dtGridTktAddA.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle4})
            '
            'DataGridTableStyle4
            '
            Me.DataGridTableStyle4.DataGrid = Me.dtGridTktAddA
            Me.DataGridTableStyle4.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14})
            Me.DataGridTableStyle4.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Aerolinea"
            Me.DataGridTextBoxColumn11.Width = 55
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Serie/PNR"
            Me.DataGridTextBoxColumn12.Width = 40
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "Numero"
            Me.DataGridTextBoxColumn13.Width = 60
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn14.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "Valor"
            Me.DataGridTextBoxColumn14.Width = 80
            '
            'btnSaveAnultkt
            '
            Me.btnSaveAnultkt.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnSaveAnultkt.Enabled = False
            Me.btnSaveAnultkt.Location = New System.Drawing.Point(467, 170)
            Me.btnSaveAnultkt.Name = "btnSaveAnultkt"
            Me.btnSaveAnultkt.Size = New System.Drawing.Size(56, 21)
            Me.btnSaveAnultkt.TabIndex = 15
            Me.btnSaveAnultkt.Text = "Aceptar"
            Me.btnSaveAnultkt.UseVisualStyleBackColor = False
            '
            'tbcOther
            '
            Me.tbcOther.Controls.Add(Me.grpOtherNc)
            Me.tbcOther.Location = New System.Drawing.Point(4, 22)
            Me.tbcOther.Name = "tbcOther"
            Me.tbcOther.Size = New System.Drawing.Size(1053, 489)
            Me.tbcOther.TabIndex = 2
            Me.tbcOther.Text = "Otras Notas crédito"
            Me.tbcOther.UseVisualStyleBackColor = True
            '
            'grpOtherNc
            '
            Me.grpOtherNc.Controls.Add(Me.chkSinReferencia)
            Me.grpOtherNc.Controls.Add(Me.chkIVA)
            Me.grpOtherNc.Controls.Add(Me.cboIVA)
            Me.grpOtherNc.Controls.Add(Me.Label19)
            Me.grpOtherNc.Controls.Add(Me.txtValueIVA)
            Me.grpOtherNc.Controls.Add(Me.grNoteHeader)
            Me.grpOtherNc.Controls.Add(Me.Label18)
            Me.grpOtherNc.Controls.Add(Me.txtValueRegis)
            Me.grpOtherNc.Controls.Add(Me.cmbTypeConceptNc)
            Me.grpOtherNc.Controls.Add(Me.txtBase)
            Me.grpOtherNc.Controls.Add(Me.lblConcept)
            Me.grpOtherNc.Controls.Add(Me.lblBase)
            Me.grpOtherNc.Controls.Add(Me.btnAddIemO)
            Me.grpOtherNc.Controls.Add(Me.Label15)
            Me.grpOtherNc.Controls.Add(Me.btnCancelO)
            Me.grpOtherNc.Controls.Add(Me.txtSupplierName)
            Me.grpOtherNc.Controls.Add(Me.grOtherIt)
            Me.grpOtherNc.Controls.Add(Me.cmdSearchSupplier)
            Me.grpOtherNc.Controls.Add(Me.Label16)
            Me.grpOtherNc.Controls.Add(Me.txtSupplierDoc)
            Me.grpOtherNc.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grpOtherNc.Location = New System.Drawing.Point(0, 0)
            Me.grpOtherNc.Name = "grpOtherNc"
            Me.grpOtherNc.Size = New System.Drawing.Size(1053, 489)
            Me.grpOtherNc.TabIndex = 1
            Me.grpOtherNc.TabStop = False
            Me.grpOtherNc.Text = "Otras notas crédito"
            Me.grpOtherNc.Visible = False
            '
            'chkSinReferencia
            '
            Me.chkSinReferencia.AutoSize = True
            Me.chkSinReferencia.Location = New System.Drawing.Point(355, 291)
            Me.chkSinReferencia.Name = "chkSinReferencia"
            Me.chkSinReferencia.Size = New System.Drawing.Size(96, 17)
            Me.chkSinReferencia.TabIndex = 104
            Me.chkSinReferencia.Text = "Sin Referencia"
            Me.chkSinReferencia.UseVisualStyleBackColor = True
            '
            'chkIVA
            '
            Me.chkIVA.AutoSize = True
            Me.chkIVA.Location = New System.Drawing.Point(330, 159)
            Me.chkIVA.Name = "chkIVA"
            Me.chkIVA.Size = New System.Drawing.Size(15, 14)
            Me.chkIVA.TabIndex = 103
            Me.chkIVA.UseVisualStyleBackColor = True
            '
            'cboIVA
            '
            Me.cboIVA.ItemHeight = 13
            Me.cboIVA.Location = New System.Drawing.Point(131, 156)
            Me.cboIVA.Name = "cboIVA"
            Me.cboIVA.Size = New System.Drawing.Size(192, 21)
            Me.cboIVA.TabIndex = 102
            '
            'Label19
            '
            Me.Label19.AutoSize = True
            Me.Label19.Location = New System.Drawing.Point(25, 181)
            Me.Label19.Name = "Label19"
            Me.Label19.Size = New System.Drawing.Size(54, 13)
            Me.Label19.TabIndex = 101
            Me.Label19.Text = "Valor IVA:"
            '
            'txtValueIVA
            '
            Me.txtValueIVA.Location = New System.Drawing.Point(132, 181)
            Me.txtValueIVA.Name = "txtValueIVA"
            Me.txtValueIVA.Size = New System.Drawing.Size(100, 20)
            Me.txtValueIVA.TabIndex = 100
            '
            'grNoteHeader
            '
            Me.grNoteHeader.Controls.Add(Me.lblName)
            Me.grNoteHeader.Controls.Add(Me.vlrTasa)
            Me.grNoteHeader.Controls.Add(Me.lblTasa)
            Me.grNoteHeader.Controls.Add(Me.cboCoin)
            Me.grNoteHeader.Controls.Add(Me.lblNameCustomer)
            Me.grNoteHeader.Controls.Add(Me.lblCustomerCode)
            Me.grNoteHeader.Controls.Add(Me.lblDateNoteB)
            Me.grNoteHeader.Controls.Add(Me.btnCustomerSearch)
            Me.grNoteHeader.Controls.Add(Me.dtpDateNoteO)
            Me.grNoteHeader.Controls.Add(Me.lblCoin)
            Me.grNoteHeader.Controls.Add(Me.txtIdentification)
            Me.grNoteHeader.Location = New System.Drawing.Point(11, 23)
            Me.grNoteHeader.Name = "grNoteHeader"
            Me.grNoteHeader.Size = New System.Drawing.Size(704, 67)
            Me.grNoteHeader.TabIndex = 1
            Me.grNoteHeader.TabStop = False
            '
            'lblName
            '
            Me.lblName.AutoSize = True
            Me.lblName.Location = New System.Drawing.Point(291, 15)
            Me.lblName.Name = "lblName"
            Me.lblName.Size = New System.Drawing.Size(50, 13)
            Me.lblName.TabIndex = 92
            Me.lblName.Text = "Nombre :"
            '
            'vlrTasa
            '
            Me.vlrTasa.Location = New System.Drawing.Point(595, 37)
            Me.vlrTasa.Name = "vlrTasa"
            Me.vlrTasa.Size = New System.Drawing.Size(100, 20)
            Me.vlrTasa.TabIndex = 5
            '
            'lblTasa
            '
            Me.lblTasa.AutoSize = True
            Me.lblTasa.Location = New System.Drawing.Point(464, 37)
            Me.lblTasa.Name = "lblTasa"
            Me.lblTasa.Size = New System.Drawing.Size(90, 13)
            Me.lblTasa.TabIndex = 90
            Me.lblTasa.Text = "Tasa de Cambio :"
            '
            'cboCoin
            '
            Me.cboCoin.ItemHeight = 13
            Me.cboCoin.Location = New System.Drawing.Point(403, 37)
            Me.cboCoin.Name = "cboCoin"
            Me.cboCoin.Size = New System.Drawing.Size(56, 21)
            Me.cboCoin.TabIndex = 4
            '
            'lblNameCustomer
            '
            Me.lblNameCustomer.AutoSize = True
            Me.lblNameCustomer.Location = New System.Drawing.Point(387, 15)
            Me.lblNameCustomer.Name = "lblNameCustomer"
            Me.lblNameCustomer.Size = New System.Drawing.Size(0, 13)
            Me.lblNameCustomer.TabIndex = 89
            '
            'lblCustomerCode
            '
            Me.lblCustomerCode.AutoSize = True
            Me.lblCustomerCode.Location = New System.Drawing.Point(16, 17)
            Me.lblCustomerCode.Name = "lblCustomerCode"
            Me.lblCustomerCode.Size = New System.Drawing.Size(81, 13)
            Me.lblCustomerCode.TabIndex = 82
            Me.lblCustomerCode.Text = "Codigo Cliente :"
            '
            'lblDateNoteB
            '
            Me.lblDateNoteB.AutoSize = True
            Me.lblDateNoteB.Location = New System.Drawing.Point(16, 37)
            Me.lblDateNoteB.Name = "lblDateNoteB"
            Me.lblDateNoteB.Size = New System.Drawing.Size(43, 13)
            Me.lblDateNoteB.TabIndex = 81
            Me.lblDateNoteB.Text = "Fecha :"
            '
            'btnCustomerSearch
            '
            Me.btnCustomerSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCustomerSearch.Location = New System.Drawing.Point(254, 15)
            Me.btnCustomerSearch.Name = "btnCustomerSearch"
            Me.btnCustomerSearch.Size = New System.Drawing.Size(24, 19)
            Me.btnCustomerSearch.TabIndex = 2
            Me.btnCustomerSearch.Text = "..."
            Me.btnCustomerSearch.UseVisualStyleBackColor = False
            '
            'dtpDateNoteO
            '
            Me.dtpDateNoteO.CustomFormat = "dd/MM/yyyy"
            Me.dtpDateNoteO.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDateNoteO.Location = New System.Drawing.Point(134, 37)
            Me.dtpDateNoteO.Name = "dtpDateNoteO"
            Me.dtpDateNoteO.Size = New System.Drawing.Size(96, 20)
            Me.dtpDateNoteO.TabIndex = 3
            Me.dtpDateNoteO.Value = New Date(2005, 3, 2, 0, 0, 0, 0)
            '
            'lblCoin
            '
            Me.lblCoin.AutoSize = True
            Me.lblCoin.Location = New System.Drawing.Point(291, 37)
            Me.lblCoin.Name = "lblCoin"
            Me.lblCoin.Size = New System.Drawing.Size(52, 13)
            Me.lblCoin.TabIndex = 84
            Me.lblCoin.Text = "Moneda :"
            '
            'txtIdentification
            '
            Me.txtIdentification.Location = New System.Drawing.Point(134, 15)
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(120, 20)
            Me.txtIdentification.TabIndex = 1
            '
            'Label18
            '
            Me.Label18.AutoSize = True
            Me.Label18.Location = New System.Drawing.Point(27, 156)
            Me.Label18.Name = "Label18"
            Me.Label18.Size = New System.Drawing.Size(27, 13)
            Me.Label18.TabIndex = 99
            Me.Label18.Text = "IVA:"
            '
            'txtValueRegis
            '
            Me.txtValueRegis.Location = New System.Drawing.Point(132, 129)
            Me.txtValueRegis.Name = "txtValueRegis"
            Me.txtValueRegis.Size = New System.Drawing.Size(100, 20)
            Me.txtValueRegis.TabIndex = 7
            '
            'cmbTypeConceptNc
            '
            Me.cmbTypeConceptNc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbTypeConceptNc.ItemHeight = 13
            Me.cmbTypeConceptNc.Location = New System.Drawing.Point(132, 102)
            Me.cmbTypeConceptNc.Name = "cmbTypeConceptNc"
            Me.cmbTypeConceptNc.Size = New System.Drawing.Size(208, 21)
            Me.cmbTypeConceptNc.TabIndex = 6
            '
            'txtBase
            '
            Me.txtBase.Location = New System.Drawing.Point(132, 258)
            Me.txtBase.Name = "txtBase"
            Me.txtBase.Size = New System.Drawing.Size(68, 20)
            Me.txtBase.TabIndex = 97
            Me.txtBase.Visible = False
            '
            'lblConcept
            '
            Me.lblConcept.AutoSize = True
            Me.lblConcept.Location = New System.Drawing.Point(27, 102)
            Me.lblConcept.Name = "lblConcept"
            Me.lblConcept.Size = New System.Drawing.Size(59, 13)
            Me.lblConcept.TabIndex = 87
            Me.lblConcept.Text = "Concepto :"
            '
            'lblBase
            '
            Me.lblBase.AutoSize = True
            Me.lblBase.Location = New System.Drawing.Point(27, 260)
            Me.lblBase.Name = "lblBase"
            Me.lblBase.Size = New System.Drawing.Size(31, 13)
            Me.lblBase.TabIndex = 96
            Me.lblBase.Text = "Base"
            Me.lblBase.Visible = False
            '
            'btnAddIemO
            '
            Me.btnAddIemO.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnAddIemO.Location = New System.Drawing.Point(204, 288)
            Me.btnAddIemO.Name = "btnAddIemO"
            Me.btnAddIemO.Size = New System.Drawing.Size(64, 21)
            Me.btnAddIemO.TabIndex = 10
            Me.btnAddIemO.Text = "Adicionar"
            Me.TlTip1.SetToolTip(Me.btnAddIemO, "Adiciona concepto a nota credito")
            Me.btnAddIemO.UseVisualStyleBackColor = False
            '
            'Label15
            '
            Me.Label15.AutoSize = True
            Me.Label15.Location = New System.Drawing.Point(27, 210)
            Me.Label15.Name = "Label15"
            Me.Label15.Size = New System.Drawing.Size(47, 13)
            Me.Label15.TabIndex = 95
            Me.Label15.Text = "Tercero:"
            '
            'btnCancelO
            '
            Me.btnCancelO.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCancelO.Location = New System.Drawing.Point(276, 288)
            Me.btnCancelO.Name = "btnCancelO"
            Me.btnCancelO.Size = New System.Drawing.Size(64, 21)
            Me.btnCancelO.TabIndex = 11
            Me.btnCancelO.Text = "Cancelar"
            Me.TlTip1.SetToolTip(Me.btnCancelO, "Borra datos")
            Me.btnCancelO.UseVisualStyleBackColor = False
            '
            'txtSupplierName
            '
            Me.txtSupplierName.Location = New System.Drawing.Point(132, 233)
            Me.txtSupplierName.Name = "txtSupplierName"
            Me.txtSupplierName.ReadOnly = True
            Me.txtSupplierName.Size = New System.Drawing.Size(208, 20)
            Me.txtSupplierName.TabIndex = 94
            '
            'grOtherIt
            '
            Me.grOtherIt.Controls.Add(Me.btnCancelNote)
            Me.grOtherIt.Controls.Add(Me.lblValueNoteTo)
            Me.grOtherIt.Controls.Add(Me.txtValueNotaTo)
            Me.grOtherIt.Controls.Add(Me.dtgrOthernote)
            Me.grOtherIt.Controls.Add(Me.btnSaveOtherNoteC)
            Me.grOtherIt.Location = New System.Drawing.Point(355, 90)
            Me.grOtherIt.Name = "grOtherIt"
            Me.grOtherIt.Size = New System.Drawing.Size(360, 193)
            Me.grOtherIt.TabIndex = 74
            Me.grOtherIt.TabStop = False
            '
            'btnCancelNote
            '
            Me.btnCancelNote.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCancelNote.Enabled = False
            Me.btnCancelNote.Location = New System.Drawing.Point(288, 163)
            Me.btnCancelNote.Name = "btnCancelNote"
            Me.btnCancelNote.Size = New System.Drawing.Size(64, 21)
            Me.btnCancelNote.TabIndex = 13
            Me.btnCancelNote.Text = "Cancelar"
            Me.TlTip1.SetToolTip(Me.btnCancelNote, "Cancela documento")
            Me.btnCancelNote.UseVisualStyleBackColor = False
            '
            'lblValueNoteTo
            '
            Me.lblValueNoteTo.AutoSize = True
            Me.lblValueNoteTo.ForeColor = System.Drawing.SystemColors.ControlText
            Me.lblValueNoteTo.Location = New System.Drawing.Point(6, 165)
            Me.lblValueNoteTo.Name = "lblValueNoteTo"
            Me.lblValueNoteTo.Size = New System.Drawing.Size(60, 13)
            Me.lblValueNoteTo.TabIndex = 96
            Me.lblValueNoteTo.Text = "Valor Nota:"
            Me.lblValueNoteTo.Visible = False
            '
            'txtValueNotaTo
            '
            Me.txtValueNotaTo.Location = New System.Drawing.Point(76, 161)
            Me.txtValueNotaTo.Name = "txtValueNotaTo"
            Me.txtValueNotaTo.ReadOnly = True
            Me.txtValueNotaTo.Size = New System.Drawing.Size(128, 20)
            Me.txtValueNotaTo.TabIndex = 97
            Me.txtValueNotaTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.txtValueNotaTo.Visible = False
            '
            'dtgrOthernote
            '
            Me.dtgrOthernote.CaptionText = "Items Ingresados"
            Me.dtgrOthernote.DataMember = ""
            Me.dtgrOthernote.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgrOthernote.Location = New System.Drawing.Point(8, 15)
            Me.dtgrOthernote.Name = "dtgrOthernote"
            Me.dtgrOthernote.ReadOnly = True
            Me.dtgrOthernote.Size = New System.Drawing.Size(336, 126)
            Me.dtgrOthernote.TabIndex = 19
            Me.dtgrOthernote.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyleOtherNo})
            '
            'DataGridTableStyleOtherNo
            '
            Me.DataGridTableStyleOtherNo.DataGrid = Me.dtgrOthernote
            Me.DataGridTableStyleOtherNo.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'btnSaveOtherNoteC
            '
            Me.btnSaveOtherNoteC.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnSaveOtherNoteC.Enabled = False
            Me.btnSaveOtherNoteC.Location = New System.Drawing.Point(224, 163)
            Me.btnSaveOtherNoteC.Name = "btnSaveOtherNoteC"
            Me.btnSaveOtherNoteC.Size = New System.Drawing.Size(56, 21)
            Me.btnSaveOtherNoteC.TabIndex = 12
            Me.btnSaveOtherNoteC.Text = "Aceptar"
            Me.TlTip1.SetToolTip(Me.btnSaveOtherNoteC, "Graba nota crédito")
            Me.btnSaveOtherNoteC.UseVisualStyleBackColor = False
            '
            'cmdSearchSupplier
            '
            Me.cmdSearchSupplier.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdSearchSupplier.Location = New System.Drawing.Point(239, 206)
            Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
            Me.cmdSearchSupplier.Size = New System.Drawing.Size(24, 21)
            Me.cmdSearchSupplier.TabIndex = 9
            Me.cmdSearchSupplier.Text = "..."
            Me.cmdSearchSupplier.UseVisualStyleBackColor = False
            '
            'Label16
            '
            Me.Label16.AutoSize = True
            Me.Label16.Location = New System.Drawing.Point(27, 129)
            Me.Label16.Name = "Label16"
            Me.Label16.Size = New System.Drawing.Size(37, 13)
            Me.Label16.TabIndex = 91
            Me.Label16.Text = "Valor :"
            '
            'txtSupplierDoc
            '
            Me.txtSupplierDoc.Location = New System.Drawing.Point(132, 207)
            Me.txtSupplierDoc.Name = "txtSupplierDoc"
            Me.txtSupplierDoc.Size = New System.Drawing.Size(104, 20)
            Me.txtSupplierDoc.TabIndex = 8
            '
            'tbcNotesNCF
            '
            Me.tbcNotesNCF.Controls.Add(Me.grpNCF)
            Me.tbcNotesNCF.Location = New System.Drawing.Point(4, 22)
            Me.tbcNotesNCF.Name = "tbcNotesNCF"
            Me.tbcNotesNCF.Size = New System.Drawing.Size(1053, 489)
            Me.tbcNotesNCF.TabIndex = 3
            Me.tbcNotesNCF.Text = "NCF sin referencia Comisión"
            Me.tbcNotesNCF.UseVisualStyleBackColor = True
            '
            'grpNCF
            '
            Me.grpNCF.Controls.Add(Me.chkRetIVANCF)
            Me.grpNCF.Controls.Add(Me.cboReteIva)
            Me.grpNCF.Controls.Add(Me.UscLabel2)
            Me.grpNCF.Controls.Add(Me.txtValueReteIVANCF)
            Me.grpNCF.Controls.Add(Me.UscLabel4)
            Me.grpNCF.Controls.Add(Me.chkICANCF)
            Me.grpNCF.Controls.Add(Me.chkRETNCF)
            Me.grpNCF.Controls.Add(Me.chkIVANCF)
            Me.grpNCF.Controls.Add(Me.cboReteIca)
            Me.grpNCF.Controls.Add(Me.cboRetefuente)
            Me.grpNCF.Controls.Add(Me.UscLabel17)
            Me.grpNCF.Controls.Add(Me.txtValueICANCF)
            Me.grpNCF.Controls.Add(Me.UscLabel14)
            Me.grpNCF.Controls.Add(Me.UscLabel16)
            Me.grpNCF.Controls.Add(Me.txtValueRETNCF)
            Me.grpNCF.Controls.Add(Me.UscLabel15)
            Me.grpNCF.Controls.Add(Me.cboIVANCF)
            Me.grpNCF.Controls.Add(Me.UscLabel1)
            Me.grpNCF.Controls.Add(Me.txtValueIVANCF)
            Me.grpNCF.Controls.Add(Me.GroupBox4)
            Me.grpNCF.Controls.Add(Me.UscLabel8)
            Me.grpNCF.Controls.Add(Me.txtFare)
            Me.grpNCF.Controls.Add(Me.cmbTypeConceptOtherNCF)
            Me.grpNCF.Controls.Add(Me.txtBaseNCF)
            Me.grpNCF.Controls.Add(Me.UscLabel9)
            Me.grpNCF.Controls.Add(Me.lblBaseNCF)
            Me.grpNCF.Controls.Add(Me.btnmAddItemONCF)
            Me.grpNCF.Controls.Add(Me.UscLabel11)
            Me.grpNCF.Controls.Add(Me.UscIntegraBoton3)
            Me.grpNCF.Controls.Add(Me.txtSupplierNameNCF)
            Me.grpNCF.Controls.Add(Me.GroupBox5)
            Me.grpNCF.Controls.Add(Me.cmdTxtSearchSupplierNCF)
            Me.grpNCF.Controls.Add(Me.UscLabel13)
            Me.grpNCF.Controls.Add(Me.txtSupplierDocNCF)
            Me.grpNCF.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grpNCF.Location = New System.Drawing.Point(0, 0)
            Me.grpNCF.Name = "grpNCF"
            Me.grpNCF.Size = New System.Drawing.Size(1053, 489)
            Me.grpNCF.TabIndex = 2
            Me.grpNCF.TabStop = False
            Me.grpNCF.Text = "NCF sin referencia Comisión"
            Me.grpNCF.Visible = False
            '
            'cboReteIca
            '
            Me.cboReteIca.Enabled = False
            Me.cboReteIca.ItemHeight = 13
            Me.cboReteIca.Location = New System.Drawing.Point(131, 266)
            Me.cboReteIca.Name = "cboReteIca"
            Me.cboReteIca.Size = New System.Drawing.Size(192, 21)
            Me.cboReteIca.TabIndex = 108
            '
            'cboRetefuente
            '
            Me.cboRetefuente.Enabled = False
            Me.cboRetefuente.ItemHeight = 13
            Me.cboRetefuente.Location = New System.Drawing.Point(132, 210)
            Me.cboRetefuente.Name = "cboRetefuente"
            Me.cboRetefuente.Size = New System.Drawing.Size(192, 21)
            Me.cboRetefuente.TabIndex = 108
            '
            'UscLabel17
            '
            Me.UscLabel17.AutoSize = True
            Me.UscLabel17.Location = New System.Drawing.Point(26, 291)
            Me.UscLabel17.Name = "UscLabel17"
            Me.UscLabel17.Size = New System.Drawing.Size(77, 13)
            Me.UscLabel17.TabIndex = 107
            Me.UscLabel17.Text = "Valor ReteICA:"
            '
            'txtValueICANCF
            '
            Me.txtValueICANCF.Enabled = False
            Me.txtValueICANCF.Location = New System.Drawing.Point(132, 291)
            Me.txtValueICANCF.Name = "txtValueICANCF"
            Me.txtValueICANCF.Size = New System.Drawing.Size(100, 20)
            Me.txtValueICANCF.TabIndex = 106
            '
            'UscLabel14
            '
            Me.UscLabel14.AutoSize = True
            Me.UscLabel14.Location = New System.Drawing.Point(26, 235)
            Me.UscLabel14.Name = "UscLabel14"
            Me.UscLabel14.Size = New System.Drawing.Size(90, 13)
            Me.UscLabel14.TabIndex = 107
            Me.UscLabel14.Text = "Valor Retefuente:"
            '
            'UscLabel16
            '
            Me.UscLabel16.AutoSize = True
            Me.UscLabel16.Location = New System.Drawing.Point(26, 266)
            Me.UscLabel16.Name = "UscLabel16"
            Me.UscLabel16.Size = New System.Drawing.Size(50, 13)
            Me.UscLabel16.TabIndex = 105
            Me.UscLabel16.Text = "ReteICA:"
            '
            'txtValueRETNCF
            '
            Me.txtValueRETNCF.Enabled = False
            Me.txtValueRETNCF.Location = New System.Drawing.Point(133, 235)
            Me.txtValueRETNCF.Name = "txtValueRETNCF"
            Me.txtValueRETNCF.Size = New System.Drawing.Size(100, 20)
            Me.txtValueRETNCF.TabIndex = 106
            '
            'UscLabel15
            '
            Me.UscLabel15.AutoSize = True
            Me.UscLabel15.Location = New System.Drawing.Point(26, 210)
            Me.UscLabel15.Name = "UscLabel15"
            Me.UscLabel15.Size = New System.Drawing.Size(63, 13)
            Me.UscLabel15.TabIndex = 105
            Me.UscLabel15.Text = "Retefuente:"
            '
            'cboIVANCF
            '
            Me.cboIVANCF.Enabled = False
            Me.cboIVANCF.ItemHeight = 13
            Me.cboIVANCF.Location = New System.Drawing.Point(131, 156)
            Me.cboIVANCF.Name = "cboIVANCF"
            Me.cboIVANCF.Size = New System.Drawing.Size(192, 21)
            Me.cboIVANCF.TabIndex = 102
            '
            'UscLabel1
            '
            Me.UscLabel1.AutoSize = True
            Me.UscLabel1.Location = New System.Drawing.Point(26, 181)
            Me.UscLabel1.Name = "UscLabel1"
            Me.UscLabel1.Size = New System.Drawing.Size(54, 13)
            Me.UscLabel1.TabIndex = 101
            Me.UscLabel1.Text = "Valor IVA:"
            '
            'txtValueIVANCF
            '
            Me.txtValueIVANCF.Enabled = False
            Me.txtValueIVANCF.Location = New System.Drawing.Point(132, 181)
            Me.txtValueIVANCF.Name = "txtValueIVANCF"
            Me.txtValueIVANCF.Size = New System.Drawing.Size(100, 20)
            Me.txtValueIVANCF.TabIndex = 100
            '
            'GroupBox4
            '
            Me.GroupBox4.Controls.Add(Me.lblCustomerNCF)
            Me.GroupBox4.Controls.Add(Me.vlrTasaOtherNCF)
            Me.GroupBox4.Controls.Add(Me.UscLabel3)
            Me.GroupBox4.Controls.Add(Me.cboCoinNCF)
            Me.GroupBox4.Controls.Add(Me.lblNameCustomerNCF)
            Me.GroupBox4.Controls.Add(Me.UscLabel5)
            Me.GroupBox4.Controls.Add(Me.UscLabel6)
            Me.GroupBox4.Controls.Add(Me.btnCustomerSearchOtherNCF)
            Me.GroupBox4.Controls.Add(Me.DateTimePicker1)
            Me.GroupBox4.Controls.Add(Me.UscLabel7)
            Me.GroupBox4.Controls.Add(Me.txtIdentificationNCF)
            Me.GroupBox4.Location = New System.Drawing.Point(11, 23)
            Me.GroupBox4.Name = "GroupBox4"
            Me.GroupBox4.Size = New System.Drawing.Size(1008, 67)
            Me.GroupBox4.TabIndex = 1
            Me.GroupBox4.TabStop = False
            '
            'lblCustomerNCF
            '
            Me.lblCustomerNCF.AutoSize = True
            Me.lblCustomerNCF.Location = New System.Drawing.Point(291, 15)
            Me.lblCustomerNCF.Name = "lblCustomerNCF"
            Me.lblCustomerNCF.Size = New System.Drawing.Size(50, 13)
            Me.lblCustomerNCF.TabIndex = 92
            Me.lblCustomerNCF.Text = "Nombre :"
            '
            'vlrTasaOtherNCF
            '
            Me.vlrTasaOtherNCF.Location = New System.Drawing.Point(595, 37)
            Me.vlrTasaOtherNCF.Name = "vlrTasaOtherNCF"
            Me.vlrTasaOtherNCF.Size = New System.Drawing.Size(100, 20)
            Me.vlrTasaOtherNCF.TabIndex = 5
            '
            'UscLabel3
            '
            Me.UscLabel3.AutoSize = True
            Me.UscLabel3.Location = New System.Drawing.Point(464, 37)
            Me.UscLabel3.Name = "UscLabel3"
            Me.UscLabel3.Size = New System.Drawing.Size(90, 13)
            Me.UscLabel3.TabIndex = 90
            Me.UscLabel3.Text = "Tasa de Cambio :"
            '
            'cboCoinNCF
            '
            Me.cboCoinNCF.ItemHeight = 13
            Me.cboCoinNCF.Location = New System.Drawing.Point(403, 37)
            Me.cboCoinNCF.Name = "cboCoinNCF"
            Me.cboCoinNCF.Size = New System.Drawing.Size(56, 21)
            Me.cboCoinNCF.TabIndex = 4
            '
            'lblNameCustomerNCF
            '
            Me.lblNameCustomerNCF.AutoSize = True
            Me.lblNameCustomerNCF.Location = New System.Drawing.Point(387, 15)
            Me.lblNameCustomerNCF.Name = "lblNameCustomerNCF"
            Me.lblNameCustomerNCF.Size = New System.Drawing.Size(0, 13)
            Me.lblNameCustomerNCF.TabIndex = 89
            '
            'UscLabel5
            '
            Me.UscLabel5.AutoSize = True
            Me.UscLabel5.Location = New System.Drawing.Point(16, 17)
            Me.UscLabel5.Name = "UscLabel5"
            Me.UscLabel5.Size = New System.Drawing.Size(81, 13)
            Me.UscLabel5.TabIndex = 82
            Me.UscLabel5.Text = "Codigo Cliente :"
            '
            'UscLabel6
            '
            Me.UscLabel6.AutoSize = True
            Me.UscLabel6.Location = New System.Drawing.Point(16, 37)
            Me.UscLabel6.Name = "UscLabel6"
            Me.UscLabel6.Size = New System.Drawing.Size(43, 13)
            Me.UscLabel6.TabIndex = 81
            Me.UscLabel6.Text = "Fecha :"
            '
            'btnCustomerSearchOtherNCF
            '
            Me.btnCustomerSearchOtherNCF.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCustomerSearchOtherNCF.Location = New System.Drawing.Point(254, 15)
            Me.btnCustomerSearchOtherNCF.Name = "btnCustomerSearchOtherNCF"
            Me.btnCustomerSearchOtherNCF.Size = New System.Drawing.Size(24, 19)
            Me.btnCustomerSearchOtherNCF.TabIndex = 2
            Me.btnCustomerSearchOtherNCF.Text = "..."
            Me.btnCustomerSearchOtherNCF.UseVisualStyleBackColor = False
            '
            'DateTimePicker1
            '
            Me.DateTimePicker1.CustomFormat = "dd/MM/yyyy"
            Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.DateTimePicker1.Location = New System.Drawing.Point(134, 37)
            Me.DateTimePicker1.Name = "DateTimePicker1"
            Me.DateTimePicker1.Size = New System.Drawing.Size(96, 20)
            Me.DateTimePicker1.TabIndex = 3
            Me.DateTimePicker1.Value = New Date(2005, 3, 2, 0, 0, 0, 0)
            '
            'UscLabel7
            '
            Me.UscLabel7.AutoSize = True
            Me.UscLabel7.Location = New System.Drawing.Point(291, 37)
            Me.UscLabel7.Name = "UscLabel7"
            Me.UscLabel7.Size = New System.Drawing.Size(52, 13)
            Me.UscLabel7.TabIndex = 84
            Me.UscLabel7.Text = "Moneda :"
            '
            'txtIdentificationNCF
            '
            Me.txtIdentificationNCF.Location = New System.Drawing.Point(134, 15)
            Me.txtIdentificationNCF.Name = "txtIdentificationNCF"
            Me.txtIdentificationNCF.Size = New System.Drawing.Size(120, 20)
            Me.txtIdentificationNCF.TabIndex = 1
            '
            'UscLabel8
            '
            Me.UscLabel8.AutoSize = True
            Me.UscLabel8.Location = New System.Drawing.Point(26, 156)
            Me.UscLabel8.Name = "UscLabel8"
            Me.UscLabel8.Size = New System.Drawing.Size(27, 13)
            Me.UscLabel8.TabIndex = 99
            Me.UscLabel8.Text = "IVA:"
            '
            'txtFare
            '
            Me.txtFare.Location = New System.Drawing.Point(132, 129)
            Me.txtFare.Name = "txtFare"
            Me.txtFare.Size = New System.Drawing.Size(100, 20)
            Me.txtFare.TabIndex = 7
            '
            'cmbTypeConceptOtherNCF
            '
            Me.cmbTypeConceptOtherNCF.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbTypeConceptOtherNCF.ItemHeight = 13
            Me.cmbTypeConceptOtherNCF.Location = New System.Drawing.Point(132, 102)
            Me.cmbTypeConceptOtherNCF.Name = "cmbTypeConceptOtherNCF"
            Me.cmbTypeConceptOtherNCF.Size = New System.Drawing.Size(208, 21)
            Me.cmbTypeConceptOtherNCF.TabIndex = 6
            '
            'txtBaseNCF
            '
            Me.txtBaseNCF.Location = New System.Drawing.Point(132, 423)
            Me.txtBaseNCF.Name = "txtBaseNCF"
            Me.txtBaseNCF.Size = New System.Drawing.Size(68, 20)
            Me.txtBaseNCF.TabIndex = 97
            Me.txtBaseNCF.Visible = False
            '
            'UscLabel9
            '
            Me.UscLabel9.AutoSize = True
            Me.UscLabel9.Location = New System.Drawing.Point(26, 102)
            Me.UscLabel9.Name = "UscLabel9"
            Me.UscLabel9.Size = New System.Drawing.Size(59, 13)
            Me.UscLabel9.TabIndex = 87
            Me.UscLabel9.Text = "Concepto :"
            '
            'lblBaseNCF
            '
            Me.lblBaseNCF.AutoSize = True
            Me.lblBaseNCF.Location = New System.Drawing.Point(26, 425)
            Me.lblBaseNCF.Name = "lblBaseNCF"
            Me.lblBaseNCF.Size = New System.Drawing.Size(31, 13)
            Me.lblBaseNCF.TabIndex = 96
            Me.lblBaseNCF.Text = "Base"
            Me.lblBaseNCF.Visible = False
            '
            'btnmAddItemONCF
            '
            Me.btnmAddItemONCF.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnmAddItemONCF.Location = New System.Drawing.Point(204, 453)
            Me.btnmAddItemONCF.Name = "btnmAddItemONCF"
            Me.btnmAddItemONCF.Size = New System.Drawing.Size(64, 21)
            Me.btnmAddItemONCF.TabIndex = 10
            Me.btnmAddItemONCF.Text = "Adicionar"
            Me.TlTip1.SetToolTip(Me.btnmAddItemONCF, "Adiciona concepto a nota credito")
            Me.btnmAddItemONCF.UseVisualStyleBackColor = False
            '
            'UscLabel11
            '
            Me.UscLabel11.AutoSize = True
            Me.UscLabel11.Location = New System.Drawing.Point(26, 375)
            Me.UscLabel11.Name = "UscLabel11"
            Me.UscLabel11.Size = New System.Drawing.Size(47, 13)
            Me.UscLabel11.TabIndex = 95
            Me.UscLabel11.Text = "Tercero:"
            '
            'UscIntegraBoton3
            '
            Me.UscIntegraBoton3.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.UscIntegraBoton3.Location = New System.Drawing.Point(276, 453)
            Me.UscIntegraBoton3.Name = "UscIntegraBoton3"
            Me.UscIntegraBoton3.Size = New System.Drawing.Size(64, 21)
            Me.UscIntegraBoton3.TabIndex = 11
            Me.UscIntegraBoton3.Text = "Cancelar"
            Me.TlTip1.SetToolTip(Me.UscIntegraBoton3, "Borra datos")
            Me.UscIntegraBoton3.UseVisualStyleBackColor = False
            '
            'txtSupplierNameNCF
            '
            Me.txtSupplierNameNCF.Location = New System.Drawing.Point(132, 398)
            Me.txtSupplierNameNCF.Name = "txtSupplierNameNCF"
            Me.txtSupplierNameNCF.ReadOnly = True
            Me.txtSupplierNameNCF.Size = New System.Drawing.Size(208, 20)
            Me.txtSupplierNameNCF.TabIndex = 94
            '
            'GroupBox5
            '
            Me.GroupBox5.Controls.Add(Me.chkSinReferenciaNCF)
            Me.GroupBox5.Controls.Add(Me.btnCancelNoteNCF)
            Me.GroupBox5.Controls.Add(Me.lblValueNotaNCF)
            Me.GroupBox5.Controls.Add(Me.txtValueNotaNCF)
            Me.GroupBox5.Controls.Add(Me.dtgrOthernoteNCF)
            Me.GroupBox5.Controls.Add(Me.btnSaveOtherNoteCNCF)
            Me.GroupBox5.Location = New System.Drawing.Point(355, 90)
            Me.GroupBox5.Name = "GroupBox5"
            Me.GroupBox5.Size = New System.Drawing.Size(664, 362)
            Me.GroupBox5.TabIndex = 74
            Me.GroupBox5.TabStop = False
            '
            'btnCancelNoteNCF
            '
            Me.btnCancelNoteNCF.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCancelNoteNCF.Enabled = False
            Me.btnCancelNoteNCF.Location = New System.Drawing.Point(288, 315)
            Me.btnCancelNoteNCF.Name = "btnCancelNoteNCF"
            Me.btnCancelNoteNCF.Size = New System.Drawing.Size(64, 21)
            Me.btnCancelNoteNCF.TabIndex = 13
            Me.btnCancelNoteNCF.Text = "Cancelar"
            Me.TlTip1.SetToolTip(Me.btnCancelNoteNCF, "Cancela documento")
            Me.btnCancelNoteNCF.UseVisualStyleBackColor = False
            '
            'lblValueNotaNCF
            '
            Me.lblValueNotaNCF.AutoSize = True
            Me.lblValueNotaNCF.ForeColor = System.Drawing.SystemColors.ControlText
            Me.lblValueNotaNCF.Location = New System.Drawing.Point(6, 315)
            Me.lblValueNotaNCF.Name = "lblValueNotaNCF"
            Me.lblValueNotaNCF.Size = New System.Drawing.Size(60, 13)
            Me.lblValueNotaNCF.TabIndex = 96
            Me.lblValueNotaNCF.Text = "Valor Nota:"
            Me.lblValueNotaNCF.Visible = False
            '
            'txtValueNotaNCF
            '
            Me.txtValueNotaNCF.Location = New System.Drawing.Point(76, 315)
            Me.txtValueNotaNCF.Name = "txtValueNotaNCF"
            Me.txtValueNotaNCF.ReadOnly = True
            Me.txtValueNotaNCF.Size = New System.Drawing.Size(128, 20)
            Me.txtValueNotaNCF.TabIndex = 97
            Me.txtValueNotaNCF.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.txtValueNotaNCF.Visible = False
            '
            'dtgrOthernoteNCF
            '
            Me.dtgrOthernoteNCF.CaptionText = "Items Ingresados"
            Me.dtgrOthernoteNCF.DataMember = ""
            Me.dtgrOthernoteNCF.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgrOthernoteNCF.Location = New System.Drawing.Point(8, 15)
            Me.dtgrOthernoteNCF.Name = "dtgrOthernoteNCF"
            Me.dtgrOthernoteNCF.ReadOnly = True
            Me.dtgrOthernoteNCF.Size = New System.Drawing.Size(650, 261)
            Me.dtgrOthernoteNCF.TabIndex = 19
            Me.dtgrOthernoteNCF.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle9})
            '
            'btnSaveOtherNoteCNCF
            '
            Me.btnSaveOtherNoteCNCF.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnSaveOtherNoteCNCF.Enabled = False
            Me.btnSaveOtherNoteCNCF.Location = New System.Drawing.Point(224, 315)
            Me.btnSaveOtherNoteCNCF.Name = "btnSaveOtherNoteCNCF"
            Me.btnSaveOtherNoteCNCF.Size = New System.Drawing.Size(56, 21)
            Me.btnSaveOtherNoteCNCF.TabIndex = 12
            Me.btnSaveOtherNoteCNCF.Text = "Aceptar"
            Me.TlTip1.SetToolTip(Me.btnSaveOtherNoteCNCF, "Graba nota crédito")
            Me.btnSaveOtherNoteCNCF.UseVisualStyleBackColor = False
            '
            'cmdTxtSearchSupplierNCF
            '
            Me.cmdTxtSearchSupplierNCF.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdTxtSearchSupplierNCF.Location = New System.Drawing.Point(239, 371)
            Me.cmdTxtSearchSupplierNCF.Name = "cmdTxtSearchSupplierNCF"
            Me.cmdTxtSearchSupplierNCF.Size = New System.Drawing.Size(24, 21)
            Me.cmdTxtSearchSupplierNCF.TabIndex = 9
            Me.cmdTxtSearchSupplierNCF.Text = "..."
            Me.cmdTxtSearchSupplierNCF.UseVisualStyleBackColor = False
            '
            'UscLabel13
            '
            Me.UscLabel13.AutoSize = True
            Me.UscLabel13.Location = New System.Drawing.Point(26, 129)
            Me.UscLabel13.Name = "UscLabel13"
            Me.UscLabel13.Size = New System.Drawing.Size(37, 13)
            Me.UscLabel13.TabIndex = 91
            Me.UscLabel13.Text = "Valor :"
            '
            'txtSupplierDocNCF
            '
            Me.txtSupplierDocNCF.Location = New System.Drawing.Point(132, 372)
            Me.txtSupplierDocNCF.Name = "txtSupplierDocNCF"
            Me.txtSupplierDocNCF.Size = New System.Drawing.Size(104, 20)
            Me.txtSupplierDocNCF.TabIndex = 8
            '
            'grpNotesOption
            '
            Me.grpNotesOption.Controls.Add(Me.rdbtnOtherNoteComision)
            Me.grpNotesOption.Controls.Add(Me.txtTaxe6)
            Me.grpNotesOption.Controls.Add(Me.txtTaxe5)
            Me.grpNotesOption.Controls.Add(Me.txtTaxe4)
            Me.grpNotesOption.Controls.Add(Me.Label1)
            Me.grpNotesOption.Controls.Add(Me.Label2)
            Me.grpNotesOption.Controls.Add(Me.txtTaxe3)
            Me.grpNotesOption.Controls.Add(Me.Label3)
            Me.grpNotesOption.Controls.Add(Me.Label4)
            Me.grpNotesOption.Controls.Add(Me.Label5)
            Me.grpNotesOption.Controls.Add(Me.TextBox8)
            Me.grpNotesOption.Controls.Add(Me.Label13)
            Me.grpNotesOption.Controls.Add(Me.TextBox9)
            Me.grpNotesOption.Controls.Add(Me.txtTaxe2)
            Me.grpNotesOption.Controls.Add(Me.Label14)
            Me.grpNotesOption.Controls.Add(Me.rdbtnReemNote)
            Me.grpNotesOption.Controls.Add(Me.rdbtnAnulTkt)
            Me.grpNotesOption.Controls.Add(Me.rdbtnOtherNote)
            Me.grpNotesOption.Dock = System.Windows.Forms.DockStyle.Top
            Me.grpNotesOption.Location = New System.Drawing.Point(0, 0)
            Me.grpNotesOption.Name = "grpNotesOption"
            Me.grpNotesOption.Size = New System.Drawing.Size(1061, 45)
            Me.grpNotesOption.TabIndex = 0
            Me.grpNotesOption.TabStop = False
            Me.grpNotesOption.Text = "Opciones de Notas"
            '
            'rdbtnOtherNoteComision
            '
            Me.rdbtnOtherNoteComision.AutoSize = True
            Me.rdbtnOtherNoteComision.Location = New System.Drawing.Point(647, 15)
            Me.rdbtnOtherNoteComision.Name = "rdbtnOtherNoteComision"
            Me.rdbtnOtherNoteComision.Size = New System.Drawing.Size(157, 17)
            Me.rdbtnOtherNoteComision.TabIndex = 92
            Me.rdbtnOtherNoteComision.TabStop = True
            Me.rdbtnOtherNoteComision.Text = "NCF sin referencia Comisión"
            Me.rdbtnOtherNoteComision.UseVisualStyleBackColor = True
            '
            'txtTaxe6
            '
            Me.txtTaxe6.Location = New System.Drawing.Point(608, 141)
            Me.txtTaxe6.Name = "txtTaxe6"
            Me.txtTaxe6.Size = New System.Drawing.Size(80, 20)
            Me.txtTaxe6.TabIndex = 91
            '
            'txtTaxe5
            '
            Me.txtTaxe5.Location = New System.Drawing.Point(608, 119)
            Me.txtTaxe5.Name = "txtTaxe5"
            Me.txtTaxe5.Size = New System.Drawing.Size(80, 20)
            Me.txtTaxe5.TabIndex = 89
            '
            'txtTaxe4
            '
            Me.txtTaxe4.Location = New System.Drawing.Point(424, 178)
            Me.txtTaxe4.Name = "txtTaxe4"
            Me.txtTaxe4.Size = New System.Drawing.Size(80, 20)
            Me.txtTaxe4.TabIndex = 87
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(536, 119)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(65, 13)
            Me.Label1.TabIndex = 88
            Me.Label1.Text = "Impuesto 5 :"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(344, 178)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(65, 13)
            Me.Label2.TabIndex = 86
            Me.Label2.Text = "Impuesto 4 :"
            '
            'txtTaxe3
            '
            Me.txtTaxe3.Location = New System.Drawing.Point(424, 163)
            Me.txtTaxe3.Name = "txtTaxe3"
            Me.txtTaxe3.Size = New System.Drawing.Size(80, 20)
            Me.txtTaxe3.TabIndex = 85
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(344, 141)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(62, 13)
            Me.Label3.TabIndex = 84
            Me.Label3.Text = "Impuesto 2:"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(344, 119)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(62, 13)
            Me.Label4.TabIndex = 83
            Me.Label4.Text = "Impuesto 1:"
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(344, 97)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(67, 13)
            Me.Label5.TabIndex = 82
            Me.Label5.Text = "Valor Tarifa :"
            '
            'TextBox8
            '
            Me.TextBox8.Location = New System.Drawing.Point(424, 97)
            Me.TextBox8.Name = "TextBox8"
            Me.TextBox8.Size = New System.Drawing.Size(80, 20)
            Me.TextBox8.TabIndex = 81
            '
            'Label13
            '
            Me.Label13.AutoSize = True
            Me.Label13.Location = New System.Drawing.Point(536, 141)
            Me.Label13.Name = "Label13"
            Me.Label13.Size = New System.Drawing.Size(65, 13)
            Me.Label13.TabIndex = 90
            Me.Label13.Text = "Impuesto 6 :"
            '
            'TextBox9
            '
            Me.TextBox9.Location = New System.Drawing.Point(424, 119)
            Me.TextBox9.Name = "TextBox9"
            Me.TextBox9.Size = New System.Drawing.Size(80, 20)
            Me.TextBox9.TabIndex = 80
            '
            'txtTaxe2
            '
            Me.txtTaxe2.Location = New System.Drawing.Point(424, 141)
            Me.txtTaxe2.Name = "txtTaxe2"
            Me.txtTaxe2.Size = New System.Drawing.Size(80, 20)
            Me.txtTaxe2.TabIndex = 79
            '
            'Label14
            '
            Me.Label14.AutoSize = True
            Me.Label14.Location = New System.Drawing.Point(344, 163)
            Me.Label14.Name = "Label14"
            Me.Label14.Size = New System.Drawing.Size(65, 13)
            Me.Label14.TabIndex = 78
            Me.Label14.Text = "Impuesto 3 :"
            '
            'rdbtnReemNote
            '
            Me.rdbtnReemNote.AutoSize = True
            Me.rdbtnReemNote.Location = New System.Drawing.Point(56, 15)
            Me.rdbtnReemNote.Name = "rdbtnReemNote"
            Me.rdbtnReemNote.Size = New System.Drawing.Size(78, 17)
            Me.rdbtnReemNote.TabIndex = 1
            Me.rdbtnReemNote.Text = "Reembolso"
            '
            'rdbtnAnulTkt
            '
            Me.rdbtnAnulTkt.AutoSize = True
            Me.rdbtnAnulTkt.Location = New System.Drawing.Point(232, 15)
            Me.rdbtnAnulTkt.Name = "rdbtnAnulTkt"
            Me.rdbtnAnulTkt.Size = New System.Drawing.Size(155, 17)
            Me.rdbtnAnulTkt.TabIndex = 2
            Me.rdbtnAnulTkt.Text = "Anulación tiquete facturado"
            '
            'rdbtnOtherNote
            '
            Me.rdbtnOtherNote.AutoSize = True
            Me.rdbtnOtherNote.Location = New System.Drawing.Point(485, 15)
            Me.rdbtnOtherNote.Name = "rdbtnOtherNote"
            Me.rdbtnOtherNote.Size = New System.Drawing.Size(116, 17)
            Me.rdbtnOtherNote.TabIndex = 3
            Me.rdbtnOtherNote.Text = "Otras Notas credito"
            '
            'tbViewDetailNote
            '
            Me.tbViewDetailNote.Controls.Add(Me.grInvoice)
            Me.tbViewDetailNote.Controls.Add(Me.grItems)
            Me.tbViewDetailNote.Controls.Add(Me.txtNote)
            Me.tbViewDetailNote.Controls.Add(Me.lblNote)
            Me.tbViewDetailNote.Controls.Add(Me.lblIdenti)
            Me.tbViewDetailNote.Controls.Add(Me.lblCustom)
            Me.tbViewDetailNote.Controls.Add(Me.txtIdenti)
            Me.tbViewDetailNote.Controls.Add(Me.txtName)
            Me.tbViewDetailNote.Controls.Add(Me.grdDetailNote)
            Me.tbViewDetailNote.Location = New System.Drawing.Point(4, 22)
            Me.tbViewDetailNote.Name = "tbViewDetailNote"
            Me.tbViewDetailNote.Size = New System.Drawing.Size(1065, 564)
            Me.tbViewDetailNote.TabIndex = 2
            Me.tbViewDetailNote.Text = "Consulta Items"
            '
            'grInvoice
            '
            Me.grInvoice.CaptionText = "Valor aplicado a "
            Me.grInvoice.DataMember = ""
            Me.grInvoice.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grInvoice.Location = New System.Drawing.Point(400, 119)
            Me.grInvoice.Name = "grInvoice"
            Me.grInvoice.ReadOnly = True
            Me.grInvoice.Size = New System.Drawing.Size(320, 186)
            Me.grInvoice.TabIndex = 9
            Me.grInvoice.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle8})
            '
            'DataGridTableStyle8
            '
            Me.DataGridTableStyle8.DataGrid = Me.grInvoice
            Me.DataGridTableStyle8.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn33, Me.DataGridTextBoxColumn34, Me.DataGridTextBoxColumn35})
            Me.DataGridTableStyle8.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn33
            '
            Me.DataGridTextBoxColumn33.Format = ""
            Me.DataGridTextBoxColumn33.FormatInfo = Nothing
            Me.DataGridTextBoxColumn33.HeaderText = "DOCUMENTO"
            Me.DataGridTextBoxColumn33.Width = 105
            '
            'DataGridTextBoxColumn34
            '
            Me.DataGridTextBoxColumn34.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn34.Format = ""
            Me.DataGridTextBoxColumn34.FormatInfo = Nothing
            Me.DataGridTextBoxColumn34.HeaderText = "NUMERO"
            Me.DataGridTextBoxColumn34.Width = 85
            '
            'DataGridTextBoxColumn35
            '
            Me.DataGridTextBoxColumn35.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn35.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn35.FormatInfo = Nothing
            Me.DataGridTextBoxColumn35.HeaderText = "VALOR"
            Me.DataGridTextBoxColumn35.Width = 75
            '
            'grItems
            '
            Me.grItems.Location = New System.Drawing.Point(16, 111)
            Me.grItems.Name = "grItems"
            Me.grItems.Size = New System.Drawing.Size(336, 193)
            Me.grItems.TabIndex = 8
            Me.grItems.TabStop = False
            '
            'txtNote
            '
            Me.txtNote.Location = New System.Drawing.Point(96, 15)
            Me.txtNote.Name = "txtNote"
            Me.txtNote.ReadOnly = True
            Me.txtNote.Size = New System.Drawing.Size(96, 20)
            Me.txtNote.TabIndex = 7
            Me.txtNote.Visible = False
            '
            'lblNote
            '
            Me.lblNote.AutoSize = True
            Me.lblNote.Location = New System.Drawing.Point(16, 15)
            Me.lblNote.Name = "lblNote"
            Me.lblNote.Size = New System.Drawing.Size(74, 13)
            Me.lblNote.TabIndex = 6
            Me.lblNote.Text = "Nota número :"
            Me.lblNote.Visible = False
            '
            'lblIdenti
            '
            Me.lblIdenti.AutoSize = True
            Me.lblIdenti.Location = New System.Drawing.Point(16, 74)
            Me.lblIdenti.Name = "lblIdenti"
            Me.lblIdenti.Size = New System.Drawing.Size(73, 13)
            Me.lblIdenti.TabIndex = 5
            Me.lblIdenti.Text = "Identificación:"
            Me.lblIdenti.Visible = False
            '
            'lblCustom
            '
            Me.lblCustom.AutoSize = True
            Me.lblCustom.Location = New System.Drawing.Point(16, 37)
            Me.lblCustom.Name = "lblCustom"
            Me.lblCustom.Size = New System.Drawing.Size(45, 13)
            Me.lblCustom.TabIndex = 4
            Me.lblCustom.Text = "Cliente :"
            Me.lblCustom.Visible = False
            '
            'txtIdenti
            '
            Me.txtIdenti.Location = New System.Drawing.Point(96, 74)
            Me.txtIdenti.Name = "txtIdenti"
            Me.txtIdenti.ReadOnly = True
            Me.txtIdenti.Size = New System.Drawing.Size(112, 20)
            Me.txtIdenti.TabIndex = 2
            Me.txtIdenti.Visible = False
            '
            'txtName
            '
            Me.txtName.Location = New System.Drawing.Point(16, 52)
            Me.txtName.Name = "txtName"
            Me.txtName.ReadOnly = True
            Me.txtName.Size = New System.Drawing.Size(192, 20)
            Me.txtName.TabIndex = 1
            Me.txtName.Visible = False
            '
            'grdDetailNote
            '
            Me.grdDetailNote.DataMember = ""
            Me.grdDetailNote.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdDetailNote.Location = New System.Drawing.Point(216, 7)
            Me.grdDetailNote.Name = "grdDetailNote"
            Me.grdDetailNote.ReadOnly = True
            Me.grdDetailNote.Size = New System.Drawing.Size(504, 89)
            Me.grdDetailNote.TabIndex = 0
            Me.grdDetailNote.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle6, Me.DataGridTableStyle7})
            '
            'DataGridTableStyle6
            '
            Me.DataGridTableStyle6.DataGrid = Me.grdDetailNote
            Me.DataGridTableStyle6.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn23, Me.DataGridTextBoxColumn24, Me.DataGridTextBoxColumn25})
            Me.DataGridTableStyle6.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Format = ""
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.HeaderText = "CONCEPTO"
            Me.DataGridTextBoxColumn23.Width = 75
            '
            'DataGridTextBoxColumn24
            '
            Me.DataGridTextBoxColumn24.Format = "dd/MM/yyyy"
            Me.DataGridTextBoxColumn24.FormatInfo = Nothing
            Me.DataGridTextBoxColumn24.HeaderText = "FECHA"
            Me.DataGridTextBoxColumn24.Width = 75
            '
            'DataGridTextBoxColumn25
            '
            Me.DataGridTextBoxColumn25.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn25.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn25.FormatInfo = Nothing
            Me.DataGridTextBoxColumn25.HeaderText = "VALOR "
            Me.DataGridTextBoxColumn25.Width = 105
            '
            'DataGridTableStyle7
            '
            Me.DataGridTableStyle7.DataGrid = Me.grdDetailNote
            Me.DataGridTableStyle7.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn26, Me.DataGridTextBoxColumn28, Me.DataGridTextBoxColumn29, Me.DataGridTextBoxColumn30, Me.DataGridTextBoxColumn31, Me.DataGridTextBoxColumn32})
            Me.DataGridTableStyle7.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn26
            '
            Me.DataGridTextBoxColumn26.Format = ""
            Me.DataGridTextBoxColumn26.FormatInfo = Nothing
            Me.DataGridTextBoxColumn26.HeaderText = "CODIGO"
            Me.DataGridTextBoxColumn26.Width = 65
            '
            'DataGridTextBoxColumn28
            '
            Me.DataGridTextBoxColumn28.Format = ""
            Me.DataGridTextBoxColumn28.FormatInfo = Nothing
            Me.DataGridTextBoxColumn28.HeaderText = "NOMBRE"
            Me.DataGridTextBoxColumn28.Width = 75
            '
            'DataGridTextBoxColumn29
            '
            Me.DataGridTextBoxColumn29.Format = ""
            Me.DataGridTextBoxColumn29.FormatInfo = Nothing
            Me.DataGridTextBoxColumn29.HeaderText = "SERIE"
            Me.DataGridTextBoxColumn29.Width = 65
            '
            'DataGridTextBoxColumn30
            '
            Me.DataGridTextBoxColumn30.Format = ""
            Me.DataGridTextBoxColumn30.FormatInfo = Nothing
            Me.DataGridTextBoxColumn30.HeaderText = "NUMERO"
            Me.DataGridTextBoxColumn30.Width = 75
            '
            'DataGridTextBoxColumn31
            '
            Me.DataGridTextBoxColumn31.Format = "dd/MM/yyyy"
            Me.DataGridTextBoxColumn31.FormatInfo = Nothing
            Me.DataGridTextBoxColumn31.HeaderText = "FECHA"
            Me.DataGridTextBoxColumn31.Width = 75
            '
            'DataGridTextBoxColumn32
            '
            Me.DataGridTextBoxColumn32.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn32.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn32.FormatInfo = Nothing
            Me.DataGridTextBoxColumn32.HeaderText = "VALOR TARIFA"
            Me.DataGridTextBoxColumn32.Width = 90
            '
            'TabPrint
            '
            Me.TabPrint.Controls.Add(Me.btnExportar)
            Me.TabPrint.Controls.Add(Me.Button4)
            Me.TabPrint.Controls.Add(Me.PrintViewer)
            Me.TabPrint.Location = New System.Drawing.Point(4, 22)
            Me.TabPrint.Name = "TabPrint"
            Me.TabPrint.Size = New System.Drawing.Size(1065, 564)
            Me.TabPrint.TabIndex = 3
            Me.TabPrint.Text = "Vista de Impresión"
            '
            'btnExportar
            '
            Me.btnExportar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.btnExportar.Image = CType(resources.GetObject("btnExportar.Image"), System.Drawing.Image)
            Me.btnExportar.Location = New System.Drawing.Point(202, 3)
            Me.btnExportar.Name = "btnExportar"
            Me.btnExportar.Size = New System.Drawing.Size(32, 22)
            Me.btnExportar.TabIndex = 7
            Me.btnExportar.UseVisualStyleBackColor = False
            '
            'Button4
            '
            Me.Button4.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.Button4.ImageIndex = 11
            Me.Button4.ImageList = Me.imgListToolBar
            Me.Button4.Location = New System.Drawing.Point(240, 3)
            Me.Button4.Name = "Button4"
            Me.Button4.Size = New System.Drawing.Size(32, 22)
            Me.Button4.TabIndex = 6
            Me.Button4.UseVisualStyleBackColor = False
            '
            'imgListToolBar
            '
            Me.imgListToolBar.ImageStream = CType(resources.GetObject("imgListToolBar.ImageStream"), System.Windows.Forms.ImageListStreamer)
            Me.imgListToolBar.TransparentColor = System.Drawing.Color.Transparent
            Me.imgListToolBar.Images.SetKeyName(0, "")
            Me.imgListToolBar.Images.SetKeyName(1, "")
            Me.imgListToolBar.Images.SetKeyName(2, "")
            Me.imgListToolBar.Images.SetKeyName(3, "")
            Me.imgListToolBar.Images.SetKeyName(4, "")
            Me.imgListToolBar.Images.SetKeyName(5, "")
            Me.imgListToolBar.Images.SetKeyName(6, "")
            Me.imgListToolBar.Images.SetKeyName(7, "")
            Me.imgListToolBar.Images.SetKeyName(8, "")
            Me.imgListToolBar.Images.SetKeyName(9, "")
            Me.imgListToolBar.Images.SetKeyName(10, "")
            Me.imgListToolBar.Images.SetKeyName(11, "")
            '
            'PrintViewer
            '
            Me.PrintViewer.ActiveViewIndex = -1
            Me.PrintViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.PrintViewer.Cursor = System.Windows.Forms.Cursors.Default
            Me.PrintViewer.DisplayBackgroundEdge = False
            Me.PrintViewer.Dock = System.Windows.Forms.DockStyle.Fill
            Me.PrintViewer.Location = New System.Drawing.Point(0, 0)
            Me.PrintViewer.Name = "PrintViewer"
            Me.PrintViewer.ShowCloseButton = False
            Me.PrintViewer.ShowExportButton = False
            Me.PrintViewer.ShowGroupTreeButton = False
            Me.PrintViewer.ShowPrintButton = False
            Me.PrintViewer.ShowRefreshButton = False
            Me.PrintViewer.Size = New System.Drawing.Size(1065, 564)
            Me.PrintViewer.TabIndex = 5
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
            Me.lstItinerary.Size = New System.Drawing.Size(288, 17)
            Me.lstItinerary.TabIndex = 64
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Enabled = False
            Me.Label6.Location = New System.Drawing.Point(16, 176)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(53, 13)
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
            Me.lblCustomer.AutoSize = True
            Me.lblCustomer.Enabled = False
            Me.lblCustomer.Location = New System.Drawing.Point(16, 152)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(45, 13)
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
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(16, 16)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(43, 13)
            Me.Label7.TabIndex = 45
            Me.Label7.Text = "Fecha :"
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Enabled = False
            Me.Label8.Location = New System.Drawing.Point(16, 128)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(40, 13)
            Me.Label8.TabIndex = 59
            Me.Label8.Text = "Saldo :"
            '
            'Button1
            '
            Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.Button1.Location = New System.Drawing.Point(176, 72)
            Me.Button1.Name = "Button1"
            Me.Button1.Size = New System.Drawing.Size(48, 20)
            Me.Button1.TabIndex = 58
            Me.Button1.Text = "Cargar"
            Me.Button1.UseVisualStyleBackColor = False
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
            Me.Label9.AutoSize = True
            Me.Label9.Enabled = False
            Me.Label9.Location = New System.Drawing.Point(176, 104)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(40, 13)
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
            Me.Label10.AutoSize = True
            Me.Label10.Enabled = False
            Me.Label10.Location = New System.Drawing.Point(16, 96)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(49, 13)
            Me.Label10.TabIndex = 54
            Me.Label10.Text = "Factura :"
            '
            'Button2
            '
            Me.Button2.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.Button2.ForeColor = System.Drawing.Color.Red
            Me.Button2.Location = New System.Drawing.Point(128, 48)
            Me.Button2.Name = "Button2"
            Me.Button2.Size = New System.Drawing.Size(24, 210)
            Me.Button2.TabIndex = 53
            Me.Button2.Text = "..."
            Me.Button2.UseVisualStyleBackColor = False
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
            Me.lblNumber.AutoSize = True
            Me.lblNumber.Location = New System.Drawing.Point(16, 72)
            Me.lblNumber.Name = "lblNumber"
            Me.lblNumber.Size = New System.Drawing.Size(50, 13)
            Me.lblNumber.TabIndex = 49
            Me.lblNumber.Text = "Número :"
            '
            'Label11
            '
            Me.Label11.AutoSize = True
            Me.Label11.Location = New System.Drawing.Point(176, 48)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(42, 13)
            Me.Label11.TabIndex = 48
            Me.Label11.Text = "Forma :"
            '
            'lblSupplier
            '
            Me.lblSupplier.AutoSize = True
            Me.lblSupplier.Location = New System.Drawing.Point(16, 48)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(59, 13)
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
            Me.Label12.AutoSize = True
            Me.Label12.Location = New System.Drawing.Point(264, 24)
            Me.Label12.Name = "Label12"
            Me.Label12.Size = New System.Drawing.Size(43, 13)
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
            Me.btnSaveAnulacion.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnSaveAnulacion.Location = New System.Drawing.Point(272, 88)
            Me.btnSaveAnulacion.Name = "btnSaveAnulacion"
            Me.btnSaveAnulacion.Size = New System.Drawing.Size(88, 23)
            Me.btnSaveAnulacion.TabIndex = 18
            Me.btnSaveAnulacion.Text = "Grabar"
            Me.btnSaveAnulacion.UseVisualStyleBackColor = False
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
            Me.btnAddItem.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnAddItem.Location = New System.Drawing.Point(272, 120)
            Me.btnAddItem.Name = "btnAddItem"
            Me.btnAddItem.Size = New System.Drawing.Size(88, 23)
            Me.btnAddItem.TabIndex = 39
            Me.btnAddItem.Text = "Adiciona Item"
            Me.btnAddItem.UseVisualStyleBackColor = False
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
            'chkIVANCF
            '
            Me.chkIVANCF.AutoSize = True
            Me.chkIVANCF.Location = New System.Drawing.Point(329, 156)
            Me.chkIVANCF.Name = "chkIVANCF"
            Me.chkIVANCF.Size = New System.Drawing.Size(15, 14)
            Me.chkIVANCF.TabIndex = 109
            Me.chkIVANCF.UseVisualStyleBackColor = True
            '
            'chkRETNCF
            '
            Me.chkRETNCF.AutoSize = True
            Me.chkRETNCF.Location = New System.Drawing.Point(329, 209)
            Me.chkRETNCF.Name = "chkRETNCF"
            Me.chkRETNCF.Size = New System.Drawing.Size(15, 14)
            Me.chkRETNCF.TabIndex = 109
            Me.chkRETNCF.UseVisualStyleBackColor = True
            '
            'chkICANCF
            '
            Me.chkICANCF.AutoSize = True
            Me.chkICANCF.Location = New System.Drawing.Point(329, 265)
            Me.chkICANCF.Name = "chkICANCF"
            Me.chkICANCF.Size = New System.Drawing.Size(15, 14)
            Me.chkICANCF.TabIndex = 109
            Me.chkICANCF.UseVisualStyleBackColor = True
            '
            'DataGridTableStyle9
            '
            Me.DataGridTableStyle9.DataGrid = Me.dtgrOthernoteNCF
            Me.DataGridTableStyle9.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'chkSinReferenciaNCF
            '
            Me.chkSinReferenciaNCF.AutoSize = True
            Me.chkSinReferenciaNCF.Location = New System.Drawing.Point(9, 284)
            Me.chkSinReferenciaNCF.Name = "chkSinReferenciaNCF"
            Me.chkSinReferenciaNCF.Size = New System.Drawing.Size(96, 17)
            Me.chkSinReferenciaNCF.TabIndex = 105
            Me.chkSinReferenciaNCF.Text = "Sin Referencia"
            Me.chkSinReferenciaNCF.UseVisualStyleBackColor = True
            '
            'cboReteIva
            '
            Me.cboReteIva.Enabled = False
            Me.cboReteIva.ItemHeight = 13
            Me.cboReteIva.Location = New System.Drawing.Point(128, 317)
            Me.cboReteIva.Name = "cboReteIva"
            Me.cboReteIva.Size = New System.Drawing.Size(192, 21)
            Me.cboReteIva.TabIndex = 113
            '
            'UscLabel2
            '
            Me.UscLabel2.AutoSize = True
            Me.UscLabel2.Location = New System.Drawing.Point(23, 342)
            Me.UscLabel2.Name = "UscLabel2"
            Me.UscLabel2.Size = New System.Drawing.Size(74, 13)
            Me.UscLabel2.TabIndex = 112
            Me.UscLabel2.Text = "Valor ReteVA:"
            '
            'txtValueReteIVANCF
            '
            Me.txtValueReteIVANCF.Enabled = False
            Me.txtValueReteIVANCF.Location = New System.Drawing.Point(129, 342)
            Me.txtValueReteIVANCF.Name = "txtValueReteIVANCF"
            Me.txtValueReteIVANCF.Size = New System.Drawing.Size(100, 20)
            Me.txtValueReteIVANCF.TabIndex = 111
            '
            'UscLabel4
            '
            Me.UscLabel4.AutoSize = True
            Me.UscLabel4.Location = New System.Drawing.Point(23, 317)
            Me.UscLabel4.Name = "UscLabel4"
            Me.UscLabel4.Size = New System.Drawing.Size(50, 13)
            Me.UscLabel4.TabIndex = 110
            Me.UscLabel4.Text = "ReteIVA:"
            '
            'chkRetIVANCF
            '
            Me.chkRetIVANCF.AutoSize = True
            Me.chkRetIVANCF.Location = New System.Drawing.Point(329, 320)
            Me.chkRetIVANCF.Name = "chkRetIVANCF"
            Me.chkRetIVANCF.Size = New System.Drawing.Size(15, 14)
            Me.chkRetIVANCF.TabIndex = 114
            Me.chkRetIVANCF.UseVisualStyleBackColor = True
            '
            'frmNotes
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabListDetail)
            Me.Name = "frmNotes"
            Me.Size = New System.Drawing.Size(1073, 649)
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            Me.Panel5.ResumeLayout(False)
            CType(Me.grdListNotes, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel4.ResumeLayout(False)
            Me.tabNotesCredit.ResumeLayout(False)
            Me.tbcNotas.ResumeLayout(False)
            Me.tbcReembolso.ResumeLayout(False)
            Me.grpReemNote.ResumeLayout(False)
            Me.grpReemNote.PerformLayout()
            Me.grpReembolso.ResumeLayout(False)
            Me.grpReembolso.PerformLayout()
            CType(Me.dtGridItinerary, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.picboxReem, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grpTktAdd.ResumeLayout(False)
            Me.grpTktAdd.PerformLayout()
            CType(Me.dtGrigTktAdd, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tbcAnulacion.ResumeLayout(False)
            Me.grpAnulTkt.ResumeLayout(False)
            Me.grpAnulTkt.PerformLayout()
            CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grpAnulacionA.ResumeLayout(False)
            Me.grpAnulacionA.PerformLayout()
            CType(Me.dtGridItineraryA, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grpTktAddA.ResumeLayout(False)
            Me.grpTktAddA.PerformLayout()
            CType(Me.dtGridTktAddA, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tbcOther.ResumeLayout(False)
            Me.grpOtherNc.ResumeLayout(False)
            Me.grpOtherNc.PerformLayout()
            Me.grNoteHeader.ResumeLayout(False)
            Me.grNoteHeader.PerformLayout()
            Me.grOtherIt.ResumeLayout(False)
            Me.grOtherIt.PerformLayout()
            CType(Me.dtgrOthernote, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tbcNotesNCF.ResumeLayout(False)
            Me.grpNCF.ResumeLayout(False)
            Me.grpNCF.PerformLayout()
            Me.GroupBox4.ResumeLayout(False)
            Me.GroupBox4.PerformLayout()
            Me.GroupBox5.ResumeLayout(False)
            Me.GroupBox5.PerformLayout()
            CType(Me.dtgrOthernoteNCF, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grpNotesOption.ResumeLayout(False)
            Me.grpNotesOption.PerformLayout()
            Me.tbViewDetailNote.ResumeLayout(False)
            Me.tbViewDetailNote.PerformLayout()
            CType(Me.grInvoice, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.grdDetailNote, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabPrint.ResumeLayout(False)
            Me.grpAnulacion.ResumeLayout(False)
            Me.grpAnulacion.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox2.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub
#End Region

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



        Private Sub EstablecerFecha(ByVal dteFecha As System.Windows.Forms.DateTimePicker)
            With dteFecha
                .Value = Date.Now
                .MinDate = Date.Now.AddYears(-1)
                .MaxDate = New Date(Now.Year, Now.Month, Now.Day, 23, 59, 59, 999)
                .ShowUpDown = True
            End With
        End Sub
        Private Sub frmNotes_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbSaveToolBarState(Me.Name)
            Call mLoadSupplier()
            Call CreateDs()
            'Modificacion: Maxima fecha actual - SOR Especial COL 
            'Autor: Omar Rojas
            'Fecha: Marzo 28 2011
            'Fecha para Reembolso
            Me.EstablecerFecha(Me.dtpDateNote)
            'Fecha para Anulacion
            Me.EstablecerFecha(Me.dtpDateNoteA)
            'Fecha para Otros
            Me.EstablecerFecha(Me.dtpDateNoteO)
            'Fin Modificacion Omar Rojas
            'epiraneque, control impresión original factura 13/09/2006
            Me.chkOriginal.Checked = True
            If ControlImp Then
                Me.chkOriginal.Visible = True
                ' Se incluye validacion que no permita crear,anular facturas desde este modulo 09/01/2007
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                Call gTlbSaveToolBarState(Me.Name)
            Else
                Me.chkOriginal.Visible = False
            End If
            Dim oItem As Object
            blnDel = False
            For Each oItem In gcolPermission
                If oItem.code = AnularNot Then    'anulacion de notas
                    blnDel = True
                End If

            Next

            'CJaramillo [EB] 30/11/2018
            If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                    alkosto = True
                Else
                    alkosto = False
                End If
            Else
                alkosto = False
            End If
        End Sub



        Private Sub mLoadSupplier()
            Dim objSuppliers As Suppliers.clsSuppliers

            Try
                objSuppliers = New Suppliers.clsSuppliers

                With objSuppliers
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdPartyID = 0
                    .ThirdParty.DocumentNumber = "%"
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    dsListSuppliers = .List
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objSuppliers = Nothing
            End Try
        End Sub 'Carga lista de Proveedores

        Private Sub mLoadListNotes()
            Dim objListNotes As New Billing.clsNote
            Dim objDataSet As DataSet

            objListNotes.UdlFileName = gstrBackOfficeUDLName
            objListNotes.NoteType = Billing.clsNote.enNoteType.Credit
            objListNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            objDataSet = objListNotes.List(True)

            mintRowCount = objDataSet.Tables(0).Rows.Count - 1

            Me.grdListNotes.DataSource = objDataSet.Tables(0)
            objDataSet = Nothing
            objListNotes = Nothing
        End Sub 'Carga lista de Notas

        Private Sub dgrListNotes_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdListNotes.DoubleClick
            tabListDetail.Visible = True
            If Not IsNothing(Me.grdListNotes.CurrentCell) Then
                mintNotesID = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 0)
                mstrNoteN = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 1)
                mDate = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 3)
                mstrNameF = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 5)
                mstrNameL = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 6)
                mstrDocum = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 7)
                mConcept = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("NoteCauseId")
                'Call mLoadBasciTable()
                Me.tabListDetail.SelectedTab = Me.tbViewDetailNote
                Call ClearDetailsNote()
                Call mLoadNotes()

                '''argar documentos afectados 
                grInvoice.DataSource = dsNote.Tables(2)
                grInvoice.TableStyles(0).MappingName = dsNote.Tables(2).TableName
                grInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "Documento"
                grInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "InvoiceNumber"
                grInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "Value"
                '''

            End If
        End Sub

        Private Sub mLoadBasciTable()

        End Sub

        Private Sub ClearDetailsNote()
            txtNote.Text = ""
            txtName.Text = ""
            txtIdenti.Text = ""
            grdDetailNote.DataSource = Nothing
            grItems.Controls.Clear()
            grInvoice.DataSource = Nothing
        End Sub

        Private Sub mLoadNotes()
            grdDetailNote.DataSource = Nothing
            If mConcept = 3 Or mConcept = 2 Or mConcept = 1 Then
                Dim objNote As New Billing.clsNote
                objNote.UdlFileName = gstrBackOfficeUDLName
                objNote.Id = mintNotesID
                objNote.NoteCause = mConcept
                dsNote = objNote.LoadNote()
                grdDetailNote.DataSource = dsNote.Tables(0)
                grdDetailNote.TableStyles(1).MappingName = Nothing
                grdDetailNote.TableStyles(0).MappingName = Nothing
                grdDetailNote.TableStyles(1).MappingName = dsNote.Tables(0).TableName

                If mConcept = 3 Then
                    grdDetailNote.CaptionText = "Items Reembolsados"
                End If
                If mConcept = 2 Then
                    grdDetailNote.CaptionText = "Tiquetes Anulados"
                End If
                If mConcept = 1 Then
                    grdDetailNote.CaptionText = "Anulación Factura"
                End If

                grdDetailNote.TableStyles(1).GridColumnStyles(0).MappingName = "AmadeusIataCode"
                grdDetailNote.TableStyles(1).GridColumnStyles(1).MappingName = "FirstName"
                grdDetailNote.TableStyles(1).GridColumnStyles(2).MappingName = "SerieNumber"
                grdDetailNote.TableStyles(1).GridColumnStyles(3).MappingName = "TicketNumber"
                grdDetailNote.TableStyles(1).GridColumnStyles(4).MappingName = "NoteDate"
                grdDetailNote.TableStyles(1).GridColumnStyles(5).MappingName = "Value"
                lblNote.Visible = True
                lblCustom.Visible = True
                lblIdenti.Visible = True
                txtNote.Visible = True
                txtName.Visible = True
                txtIdenti.Visible = True
                txtNote.Text = mstrNoteN
                txtName.Text = mstrNameF & " " & mstrNameL
                txtIdenti.Text = mstrDocum
            Else
                Dim objNote As New Billing.clsNote
                objNote.UdlFileName = gstrBackOfficeUDLName
                objNote.NoteCause = mConcept
                objNote.Id = mintNotesID
                dsNote = objNote.LoadNote()
                grdDetailNote.DataSource = dsNote.Tables(0)
                grdDetailNote.CaptionText = "Items Ingresados"
                grdDetailNote.TableStyles(1).MappingName = Nothing
                grdDetailNote.TableStyles(0).MappingName = Nothing
                grdDetailNote.TableStyles(0).MappingName = dsNote.Tables(0).TableName
                grdDetailNote.TableStyles(0).GridColumnStyles(0).MappingName = "Concepto"
                grdDetailNote.TableStyles(0).GridColumnStyles(1).MappingName = "NoteDate"
                grdDetailNote.TableStyles(0).GridColumnStyles(2).MappingName = "Valor"
                lblNote.Visible = True
                lblCustom.Visible = True
                lblIdenti.Visible = True
                txtNote.Visible = True
                txtName.Visible = True
                txtIdenti.Visible = True
                txtNote.Text = mstrNoteN
                txtName.Text = mstrNameF & " " & mstrNameL
                txtIdenti.Text = mstrDocum
            End If
        End Sub

        Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            mintNotesID = 0
            Call mLoadBasciTable()
        End Sub

        '' Se quita este codigo para ver que efectos hay e
        'Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    Dim objNotes As Billing.clsNote
        '    objNotes = New Billing.clsNote

        '    Try
        '        With objNotes
        '            .UdlFileName = gstrBackOfficeUDLName
        '            .Id = mintNotesID
        '        End With
        '    Catch ex As Exception
        '        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        '    End Try

        '    objNotes = Nothing

        '    Call mLoadListNotes()

        '    Me.tabListDetail.SelectedTab = Me.tabList
        'End Sub
        '' Se quita Hasta Aqui este codigo para ver que efectos hay e

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListNotes)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListNotes)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListNotes, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListNotes, mintRowCount)
                Case 4 ' Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()
                    Me.tabListDetail.SelectedTab = Me.tabNotesCredit
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Me.tabListDetail.SelectedTab = Me.tabList
                    Call UnddoItem()
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    ''frmPrin = Me.MdiParent
                    '' frmPrin.tlbPrincipal.Buttons(0).Enabled = True

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select
        End Sub


        Private Sub NewItem()

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            Me.grpNotesOption.Enabled = True

            Me.rdbtnAnulTkt.Enabled = True
            Me.rdbtnOtherNote.Enabled = True
            Me.rdbtnReemNote.Enabled = True
            Me.rdbtnOtherNoteComision.Enabled = True
            rdbtnReemNote.Checked = False
            rdbtnAnulTkt.Checked = False
            rdbtnOtherNote.Checked = False
            rdbtnOtherNoteComision.Checked = False

            Me.grpReemNote.Visible = False
            Me.grpAnulTkt.Visible = False
            'Me.grOtherNote.Visible = False
            Me.grpOtherNc.Visible = False
            Me.tabListDetail.SelectedTab = Me.tabNotesCredit
            ClearFormsNotes()
            tbcNotas.SelectedTab = tbcReembolso
        End Sub
        Private Sub ClearFormsNotes()

            '' Other Notes

            txtIdentification.Text = Nothing
            cboCoin.Text = Nothing
            cboCoinNCF.Text = Nothing
            vlrTasa.Text = Nothing
            txtValueRegis.Text = Nothing
            dtgrOthernote.DataSource = Nothing
            txtValueNotaTo.Text = Nothing
            lblNameCustomer.Text = Nothing

            txtIdentification.Enabled = True
            btnCustomerSearch.Enabled = True
            cboCoin.Enabled = True
            cboCoinNCF.Enabled = True
            dtpDateNoteO.Enabled = True

            dtpDateNoteO.Value = Now

            '' Anulacion Tiquetes

            '' EstaNo !dtpDateNoteA.Value = Nothing

            txtSupplierA.Text = Nothing
            txtnmSupplier.Text = Nothing
            txtSupplierA.Tag = Nothing
            txtFormA.Text = Nothing
            txtNumberA.Text = Nothing
            txtNumberInvoiceA.Text = Nothing
            txtDateInvoiceA.Text = Nothing
            txtBalanceA.Text = Nothing
            txtCustomerA.Text = Nothing
            ''dtGridItinerary.DataSource = Nothing
            PictureBox1.Controls.Clear()
            txtTotalA.Text = Nothing
            ''dtGridTktAddA.DataSource = Nothing
            txtValueNote.Text = Nothing
            txtCustomer.Tag = Nothing

            '' Reembolso Tiquetes

            txtSupplier.Text = Nothing
            txtnmSupplier.Text = Nothing
            txtForm.Text = Nothing
            txtNumber.Text = Nothing
            txtNumberInvoice.Text = Nothing
            txtDateInvoice.Text = Nothing
            txtBalance.Text = Nothing
            txtCustomerName.Text = Nothing
            ''dtGridItinerary.DataSource = Nothing
            picboxReem.Controls.Clear()
            txtTotalR.Text = Nothing
            ''dtGrigTktAdd = Nothing
            txtValorNota.Text = Nothing
            txtValueIVA.Text = ""
            chkIVA.Checked = False
            cboIVA.Enabled = False
            cboIVANCF.Enabled = False
            txtValueIVA.Enabled = False
            'CJaramillo [EB]
            associatedInvoiceEB = False

        End Sub
        Private Sub UnddoItem()

            '' Desactiva botones 

            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

            rdbtnReemNote.Checked = False
            rdbtnAnulTkt.Checked = False
            rdbtnOtherNote.Checked = False
            rdbtnOtherNoteComision.Checked = False

            '' Activa botones

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

        End Sub

        Private Sub EditItem()
            'Dim objfrmNoteDetail As M
            'objfrmNoteDetail = New frmSearchNote
            'grdDetailNote.DataSource = objfrmNoteDetail
            'grdDetailNote.TableStyles(0).MappingName = objfrmNoteDetail.dsDetailNote.Tables(0).TableName
            'grdDetailNote.TableStyles(0).GridColumnStyles(0).MappingName = "Concept"
            grdDetailNote.TableStyles(0).GridColumnStyles(0).MappingName = "Value"

        End Sub


        Private Sub Search()
            Dim objfrmLoadNote As frmSearchNote
            objfrmLoadNote = New frmSearchNote
            objfrmLoadNote.ShowDialog()
            If objfrmLoadNote.SearchOk = True Then
                grdListNotes.DataSource = objfrmLoadNote.dsNotes.Tables(0)
                grdListNotes.TableStyles(0).MappingName = objfrmLoadNote.dsNotes.Tables(0).TableName
                grdListNotes.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
                grdListNotes.TableStyles(0).GridColumnStyles(1).MappingName = "NoteNumber"
                grdListNotes.TableStyles(0).GridColumnStyles(2).MappingName = "Tipo"
                grdListNotes.TableStyles(0).GridColumnStyles(3).MappingName = "NoteDate"
                grdListNotes.TableStyles(0).GridColumnStyles(4).MappingName = "Value"
                grdListNotes.TableStyles(0).GridColumnStyles(5).MappingName = "Nombres"
                grdListNotes.TableStyles(0).GridColumnStyles(6).MappingName = "Coin"
                grdListNotes.TableStyles(0).GridColumnStyles(7).MappingName = "Sucursal"
                grdListNotes.TableStyles(0).GridColumnStyles(8).MappingName = "Estado"
                grdListNotes.TableStyles(0).GridColumnStyles(9).MappingName = "IdSucursal"
                grdListNotes.TableStyles(0).GridColumnStyles(10).MappingName = "IsElectronicBilling"
                grdListNotes.TableStyles(0).GridColumnStyles(11).MappingName = "prefix"
                grdListNotes.TableStyles(0).GridColumnStyles(12).MappingName = "customerid"
                'Cjaramillo [EB] - Se indica si es una nota electronica
                grdListNotes.TableStyles(0).GridColumnStyles(13).MappingName = "NotaElectronica"



                dsNoteCause = objfrmLoadNote.dsNotes
                ''btImprimir.Visible = True
            End If
            objfrmLoadNote = Nothing
        End Sub

        Private Sub SaveItem() 'Grabar nota en la base de datos

        End Sub

        Private Sub DeleteItem()
            If blnDel = False Then
                MessageBox.Show("No esta autorizado para realizar esta operación", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            ElseIf CancelNote() Then
                MessageBox.Show("Nota credito anulada", "Notas", MessageBoxButtons.OK, MessageBoxIcon.Information)

            End If
        End Sub
        Private Function LoadThirdPartyDeposit(ByVal intDepositID As Integer, ByVal strDocument As String, ByVal TipoDeposito As TipoDepoistoEnum) As Boolean
            Dim blnResult As Boolean
            Dim objTreasury As New Treasury.Treasury.clsDeposits
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.ID = intDepositID
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID

                With objTreasury
                    Select Case TipoDeposito
                        Case TipoDepoistoEnum.Anulado
                            If .LoadDepositAnulled(intDepositID, strDocument, Treasury.Treasury.clsDeposits.TipoDepositoEnum.Anulado) Then
                                blnResult = True
                            End If
                        Case TipoDepoistoEnum.Aplicado
                            If .LoadDepositAnulled(intDepositID, strDocument, Treasury.Treasury.clsDeposits.TipoDepositoEnum.Aplicado) Then
                                blnResult = True
                            End If
                        Case TipoDepoistoEnum.Devuelto
                            If .LoadDepositAnulled(intDepositID, strDocument, Treasury.Treasury.clsDeposits.TipoDepositoEnum.Devuelto) Then
                                blnResult = True
                            End If
                    End Select
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try

            Return blnResult
        End Function
        Public Function CancelNote() As Boolean
            Dim Result As Windows.Forms.DialogResult
            Dim State As Integer
            Dim drNotes() As DataRow
            Dim intNoteId As Integer
            Dim NoteCauseId As Integer
            Dim objNote As New Billing.clsNote
            Dim noteNumber As String = ""
            Dim EstadoDoc As String
            Dim dtFechaNota As DateTime
            Dim docNumber As String = ""
            Dim name As String = ""
            Dim valueNote_ As Integer = 0
            Dim customerid As Integer
            'Cjaramillo [EB] Se agrega si es una nota electronica
            Dim electronicNote As Boolean = False
            If Not IsNothing(Me.grdListNotes.CurrentCell) And Me.grdListNotes.VisibleRowCount > 0 Then
                intNoteId = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 0)
                drNotes = dsNoteCause.Tables(0).Select("Id=" & Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 0))

                If drNotes.GetLength(0) > 0 Then
                    NoteCauseId = drNotes(0).Item("NoteCauseId")
                    noteNumber = drNotes(0).Item("Notenumber")
                    dtFechaNota = drNotes(0).Item("NoteDate")
                    docNumber = drNotes(0).Item("DocumentNumber")
                    name = drNotes(0).Item("Nombres")
                    valueNote_ = drNotes(0).Item("Value")
                    Integer.TryParse(drNotes(0).Item("customerid"), customerid)
                    'State = drInvoices(0).Item("DocStateId")
                    'CJAramillo [EB] Se tiene en cuenta si la nota es electronica
                    electronicNote = Convert.ToBoolean(drNotes(0).Item("NotaElectronica"))
                End If

                EstadoDoc = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 8)

                If EstadoDoc = "Anulado" Then
                    ''MessageBox.Show("La Nota Credito ya se Encuentra anulada !", "Anulación Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    NoteCauseId = 44
                End If
                'CJaramillo [EB] - No se puede anular la nota en caso de que sea electronica, se remueve validacion de acuerdo 10/12/2018 - Se incluye nuevamente la validacion mienttras se define el proceso en anulaicon de notas credito fiscales
                If electronicNote And Not alkosto Then
                    NoteCauseId = 45
                End If

                If Validation(dtFechaNota) = True Then
                    Select Case NoteCauseId
                        Case 2, 3, 4
                            Result = MessageBox.Show("Se dispone a anular una nota Credito" & vbNewLine &
                            "Este proceso no se puede deshacer, Desea Continuar?", "Notas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                            If Result = DialogResult.Yes Then


                                'CJAramillo [EB] - solo se crea nota debito en caso de ser alkosto o en caso de ser una nota fiscal
                                If alkosto Or electronicNote Then
                                    If (Not createDebitNote(docNumber, name, intNoteId, noteNumber, gintTravelAgencyBranchID, valueNote_, customerid)) Then
                                        Exit Function
                                    End If
                                End If


                                objNote.UdlFileName = gstrBackOfficeUDLName
                                objNote.Id = intNoteId


                                If objNote.Cancel(gstrUsuario) Then

                                    ''''''''''''
                                    'Actualizo Grilla
                                    objNote.TravelAgencyBranchId = gintTravelAgencyBranchID
                                    objNote.NoteType = Billing.clsNote.enNoteType.Credit

                                    objNote.NumberNote = noteNumber

                                    dsNoteCause = objNote.List(False)
                                    If dsNoteCause.Tables(0).Rows.Count = 0 Then
                                        MessageBox.Show("No existe numero de Nota", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                    Else
                                        ''                        
                                        'grdListNotes.DataSource = dsNoteCause.Tables(0)
                                        'grdListNotes.TableStyles(0).MappingName = dsNoteCause.Tables(0).TableName
                                        'grdListNotes.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
                                        'grdListNotes.TableStyles(0).GridColumnStyles(1).MappingName = "NoteNumber"
                                        'grdListNotes.TableStyles(0).GridColumnStyles(2).MappingName = "Tipo"
                                        'grdListNotes.TableStyles(0).GridColumnStyles(3).MappingName = "NoteDate"
                                        'grdListNotes.TableStyles(0).GridColumnStyles(4).MappingName = "Value"
                                        'grdListNotes.TableStyles(0).GridColumnStyles(5).MappingName = "FirstName"
                                        'grdListNotes.TableStyles(0).GridColumnStyles(6).MappingName = "Coin"
                                        '' 
                                        ''' nuevo Ing. Elkin f. Ramirez
                                        grdListNotes.DataSource = dsNoteCause.Tables(0)
                                        grdListNotes.TableStyles(0).MappingName = dsNoteCause.Tables(0).TableName
                                        grdListNotes.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
                                        grdListNotes.TableStyles(0).GridColumnStyles(1).MappingName = "NoteNumber"
                                        grdListNotes.TableStyles(0).GridColumnStyles(2).MappingName = "Tipo"
                                        grdListNotes.TableStyles(0).GridColumnStyles(3).MappingName = "NoteDate"
                                        grdListNotes.TableStyles(0).GridColumnStyles(4).MappingName = "Value"
                                        grdListNotes.TableStyles(0).GridColumnStyles(5).MappingName = "Nombres"
                                        grdListNotes.TableStyles(0).GridColumnStyles(6).MappingName = "Coin"
                                        grdListNotes.TableStyles(0).GridColumnStyles(7).MappingName = "Sucursal"
                                        grdListNotes.TableStyles(0).GridColumnStyles(8).MappingName = "Estado"
                                        grdListNotes.TableStyles(0).GridColumnStyles(9).MappingName = "IdSucursal"

                                        'Cjaramillo [EB] trae si es una nota electronica
                                        grdListNotes.TableStyles(0).GridColumnStyles(10).MappingName = "IsElectronicBilling"
                                        grdListNotes.TableStyles(0).GridColumnStyles(11).MappingName = "prefix"
                                        grdListNotes.TableStyles(0).GridColumnStyles(12).MappingName = "customerid"
                                        grdListNotes.TableStyles(0).GridColumnStyles(13).MappingName = "NotaElectronica"

                                        ''btImprimir.Visible = True

                                    End If
                                    ''''''''''

                                    Return True
                                Else
                                    MessageBox.Show("Imposible anular Nota Credito" & vbNewLine &
                                             objNote.ErrorDescription, "Anulacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                    Return False
                                End If

                            End If

                        Case 44
                            MessageBox.Show("Esta Nota Credito ya se encuentra Anulada. Por Favor Revise" & vbNewLine &
                                                                      " ", "Anulacion Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            'CJaramillo [EB] Se anade mensaje para la anulacion de notas fiscales
                        Case 45
                            MessageBox.Show("No es posible anular una nota fiscal", "Anulacion Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Case Else
                            MessageBox.Show("No es posible anular este tipo de Notas" & vbNewLine &
                                              "Solo se pueden anular notas por Reembolso o anulacion de Tiquetes", "Anulacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End Select
                End If
            End If
        End Function

        Private Function createDebitNote(ByVal docnumber As String, ByVal name As String, ByVal idnote As Integer, ByVal notenum As String, ByVal travelagencyid As Integer, ByVal notevalue_ As String, ByVal custid As Integer) As Boolean
            Dim res As Boolean = True
            Dim form As frmDebitNoteInherited = New frmDebitNoteInherited()
            If (validateDeposit(notenum, travelagencyid)) Then
                MessageBox.Show("No es posible anular,es un deposito ya aplicado.")
            Else
                form.NoDoc = docnumber
                form.nameCust = name
                form.customid = custid
                form.idnotecredit = idnote
                form.numNote = notenum
                form.trvAgid = travelagencyid
                form.valueNoteCredit = notevalue_
                form.ShowDialog()
                If (form.DialogResult = DialogResult.Cancel) Then
                    res = False
                End If
            End If
            Return res

        End Function

        Private Function validateDeposit(ByVal docnumber As String, ByVal travelageid As Integer) As Boolean
            Dim objNotes As New Billing.clsNote


            objNotes.UdlFileName = gstrBackOfficeUDLName
            objNotes.NoteType = Billing.clsNote.enNoteType.Credit
            objNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            Return objNotes.validateDeposit(docnumber, travelageid)
        End Function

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

        Private Sub btnSaveReembolso_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveReembolso.Click
            '  Call LoadReemTkt()
            If Len(Me.txtTRM.Text) = 0 Then
                MessageBox.Show("Debe digitar la TRM.", "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            ElseIf CDec(Me.txtTRM.Text) = 0 Then
                MessageBox.Show("Debe digitar la TRM.", "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            ElseIf CDec(Me.txtValorNota.Text) < 0 Then
                MessageBox.Show("El Valor de la Nota es Negativo", "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            Else
                Dim frmDocs As frmAfectaFacturas2
                Dim drNote As DataRow
                btnAddTkt.Enabled = False
                btnAddIem.Enabled = False
                frmDocs = New frmAfectaFacturas2
                frmDocs.blnFactura = True
                frmDocs.NoteValue = CDec(txtValorNota.Text)
                frmDocs.NoteCause = 3
                frmDocs.Customerid = txtCustomerName.Tag
                frmDocs.NameCustomer = CustomerName
                frmDocs.DateNote = dtpDateNote.Value
                frmDocs.CoinIata = txtBalance.Tag
                frmDocs.Customerid = Val(txtCustomerName.Tag)
                frmDocs.IdThirparty = intThirdPartyID
                frmDocs.ConceptId = 0
                frmDocs.SettlementId = 0
                frmDocs.TktAnul = dsNoteDetail
                frmDocs.Penalidad = vlrPenalid
                frmDocs.Descuento = vlrDescuento
                frmDocs.Ticket = dsNoteDetail.Tables(0)
                frmDocs.TaxesTicket = TaxesTicket
                frmDocs.SubproductId = txtDateInvoice.Tag
                frmDocs.Itinerary = ItineraryRee

                'CJaramillo Se indica si posee asociada una factura electronica
                frmDocs.IsAssociatedInvoiceEB = associatedInvoiceEB

                'frmDocs.MdiParent = Me.MdiParent
                frmDocs.LoadDoc()
                frmDocs.Show()
                frmDocs.Base =
                frmDocs.TRM = txtTRM.Text
                frmDocs.EnableOnlyPdf = True
                'SR 03032006
                frmDocs.IncluirReemEnReporte = chkIncluirEnReporte.Checked
                'SR 03032006


                frmDocs = Nothing
                RaiseEvent Desechar(Me.tagID)
                Me.Dispose()

            End If
        End Sub

        Private Sub rdbtnReemNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnReemNote.CheckedChanged
            Me.tbcNotas.SelectedTab = Me.tbcReembolso
            Me.grpAnulTkt.Visible = False
            Me.grpReemNote.Visible = True
            Me.rdbtnAnulTkt.Enabled = False
            Me.rdbtnOtherNote.Enabled = False
            rdbtnOtherNoteComision.Enabled = False
            loadTRM()
            dtpDateNote.Focus()
        End Sub

        Private Sub rdbtnAnulTkt_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnAnulTkt.CheckedChanged
            Me.tbcNotas.SelectedTab = Me.tbcAnulacion
            Me.grpReemNote.Visible = False
            Me.grpAnulTkt.Visible = True
            Me.rdbtnReemNote.Enabled = False
            rdbtnOtherNoteComision.Enabled = False
            Me.rdbtnOtherNote.Enabled = False
            loadTRM()
            dtpDateNoteA.Focus()
        End Sub

        Private Sub rdbtnOtherNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnOtherNote.CheckedChanged
            Me.tbcNotas.SelectedTab = Me.tbcOther
            mintTotalConcepts = 0
            ConceptElectronic = 0
            Me.grpReemNote.Visible = False
            Me.grpAnulTkt.Visible = False
            Me.grpOtherNc.Visible = True
            'Me.grOtherNote.Visible = True
            Me.rdbtnAnulTkt.Enabled = False
            Me.rdbtnReemNote.Enabled = False
            Me.grpOtherNc.Visible = True
            rdbtnOtherNoteComision.Enabled = False
            Me.chkSinReferencia.Enabled = False
            AccountinDocId = 3
            LoadTypesNote()
            LoadCoins()
            loadTRM()
            LoadTaxesNote()
            txtIdentification.Focus()
        End Sub

        Private Sub btnSaveAnulTkt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveAnultkt.Click
            If Len(Me.txtTRMA.Text) = 0 Then
                MessageBox.Show("Debe digitar la TRM.", "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            ElseIf CDec(Me.txtTRMA.Text) = 0 Then
                MessageBox.Show("Debe digitar la TRM.", "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            Else
                ''Dim frmDoco As frmAfectaFacturas
                Dim frmDoco As frmAfectaFacturas2
                Dim drNote As DataRow
                btnAddTkt.Enabled = False
                btnAddIem.Enabled = False
                ''frmDoco = New frmAfectaFacturas
                frmDoco = New frmAfectaFacturas2
                frmDoco.Itinerary = ItineraryRee '' REvisar esto, code de Reembolso
                frmDoco.blnFactura = True

                'frmDoco.Destino = Me.cmdDestinoAn.SelectedIndex

                ''frmDoco.NoteValue = Val(txtValueNote.Text)
                frmDoco.NoteValue = CDec(txtValueNote.Text)
                frmDoco.NoteCause = 2
                frmDoco.Customerid = Val(txtCustomerA.Tag)
                frmDoco.NameCustomer = CustomerName
                frmDoco.TktAnul = dsNoteDetail
                frmDoco.DateNote = dtpDateNoteA.Value
                frmDoco.CoinIata = txtBalanceA.Tag
                frmDoco.Ticket = dsNoteDetail.Tables("Items")
                frmDoco.IdThirparty = intThirdPartyID
                frmDoco.ConceptId = 0
                frmDoco.SettlementId = 0
                frmDoco.TaxesTicket = TaxesTicket

                'frmDoco.MdiParent = Me.MdiParent
                frmDoco.Base = 0
                frmDoco.TRM = txtTRMA.Text
                frmDoco.LoadDoc()

                'CJaramillo Se indica si posee asociada una factura electronica
                frmDoco.IsAssociatedInvoiceEB = associatedInvoiceEB
                frmDoco.Show()
                frmDoco = Nothing
                RaiseEvent Desechar(Me.tagID)
                Me.Dispose()

            End If
        End Sub

        Protected Overrides Sub Finalize()
            'MyBase.Finalize()
            NewItem()
        End Sub

        Private Sub txtSupplierA_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSupplierA.LostFocus
            Dim drSupplier As DataRow
            Dim bExiste As Boolean
            Try

                For Each drSupplier In dsListSuppliers.Tables(0).Rows
                    If Not IsDBNull(drSupplier.Item("AmadeusIataCode")) Then
                        If txtSupplierA.Text = CStr(drSupplier.Item("AmadeusIataCode")) Then
                            bExiste = True
                            txtnmSupplier.Text = drSupplier.Item("FirstName")
                            txtSupplierA.Tag = drSupplier.Item("ID")
                            Exit For
                        End If
                    End If
                Next

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try

            If Not bExiste Then
                Dim objSupplier As New Suppliers.clsSuppliers
                Dim ofrmSearch As New frmCustomerSearch
                ofrmSearch.ThirdPartyTypeID = 2
                ofrmSearch.LastName = False
                ofrmSearch.ShowDialog()
                If ofrmSearch.OK Then
                    objSupplier = ofrmSearch.Supplier
                    txtSupplierA.Text = objSupplier.AmadeusIataCode
                    txtnmSupplier.Text = ofrmSearch.ThirdPartyName
                    txtSupplierA.Tag = objSupplier.ID
                End If
                ofrmSearch = Nothing
                '' Se Deshabilita par no generar mensaje y deje buscar
                ''MessageBox.Show("Proveedor no existe", "Anulación tiquete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                ''txtSupplierA.Text = ""
                ''Call hbControls(False)   ' Llama Funcion para deshabilitar controles en formulario
            Else
                Call hbControls(True)   ' Llama Funcion para habilitar controles en formulario
            End If
        End Sub

        Public Function hbControls(ByVal bEnable As Boolean)
            txtFormA.Enabled = bEnable
            txtNumberA.Enabled = bEnable
        End Function

        Private Function LoadAnultkt()

            ' Carga valores de tiquetes anulados

            Dim objNotes As New Billing.clsNote
            Dim dsLoadInvoiceFromTicket As DataSet
            Dim Customer As Integer
            Dim dr0() As DataRow
            Dim dr1() As DataRow
            Dim dr2() As DataRow
            Dim TotalNota As Integer
            'Me.cmdDestinoAn.SelectedIndex = 0

            objNotes.UdlFileName = gstrBackOfficeUDLName
            objNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            Try

                dsLoadInvoiceFromTicket = objNotes.LoadInvoiceFromTicket(txtFormA.Text, txtNumberA.Text, CInt(txtSupplierA.Tag))

                If dsLoadInvoiceFromTicket.Tables(0).Rows.Count > 0 Then
                    If Not txtCustomerA.Tag Is Nothing Then
                        Customer = CInt(txtCustomerA.Tag)
                        If Customer = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("CustomerID") Then
                            dr0 = dsNoteDetail.Tables(0).Select("Serie='" & txtFormA.Text & "'")
                            dr1 = dsNoteDetail.Tables(0).Select("Numero='" & txtNumberA.Text & "'")
                            dr2 = dsNoteDetail.Tables(0).Select("Aerolinea='" & txtSupplierA.Text & "'")

                            If dr0.GetLength(0) > 0 And dr1.GetLength(0) > 0 And dr2.GetLength(0) > 0 Then
                                MessageBox.Show("Tiquete ya se adicionó en este formulario", "Anulación tiquete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Else
                                PopulateTicket(dsLoadInvoiceFromTicket, objNotes)
                            End If

                        Else
                            MessageBox.Show("Tiquete no corresponde al cliente", "Anulación tiquete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        End If

                    Else
                        PopulateTicket(dsLoadInvoiceFromTicket, objNotes)
                    End If
                Else
                    MessageBox.Show(" Tiquete no esta en Ventas o Factura se encuentra en Contigencia pendiente de envío", "Anulación tiquete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End If

                btnAddIem.Focus()
                'btnSaveAnultkt.Enabled = False

            Catch ex As Exception
                MessageBox.Show("No se pudo cargar datos del Tiquete ", "Anulación tiquete", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Function
        Private Function PopulateTicket(ByVal dsLoadInvoiceFromTicket As DataSet, ByRef objNotes As Object)
            ''        Dim dsLoadTaxesFromInvoiceDetail As DataSet
            Dim drTax As DataRow
            dtGridItineraryA.DataSource = dsLoadInvoiceFromTicket.Tables(1)
            dtGridItineraryA.TableStyles(0).MappingName = dsLoadInvoiceFromTicket.Tables(1).TableName
            dtGridItineraryA.TableStyles(0).GridColumnStyles(0).MappingName = "DepartureAirportIATACode"
            dtGridItineraryA.TableStyles(0).GridColumnStyles(1).MappingName = "ArrivalAirportIATACode"
            dtGridItineraryA.TableStyles(0).GridColumnStyles(2).MappingName = "DepartureDate"
            txtNumberInvoiceA.Text = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("InvoiceNumber")
            txtNumberInvoiceA.Tag = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("InvoiceId")
            actInvoiceDetailId = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("InvoiceDetailId")
            txtBalanceA.Text = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("BalanceValue")

            txtBalanceA.Text = Format(CDec(txtBalanceA.Text), "###,###,###.00")

            txtBalanceA.Tag = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("CoinIataCode")
            txtDateInvoiceA.Text = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("InvoiceDate")
            txtCustomerA.Text = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("FirstName") + " " + dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("LastName")
            txtCustomerA.Tag = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("CustomerID")
            '' Adicionar esta linea para Reembolsos, se graba el ThirdPartyID para los recibos de caja por DEpositos
            intThirdPartyID = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("IdThirdParty")
            '' Adicionar esta linea para Reembolsos, se graba el ThirdPartyID para los recibos de caja por DEpositos
            txtNumberA.Tag = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("FileDetailId")
            dsLoadTaxesFromInvoiceDetail = objNotes.LoadTaxesFromInvoiceDetail(CType(txtNumberA.Tag, Integer))

            'CJaramillo [EB]
            associatedInvoiceEB = Convert.ToBoolean(dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("ElectronicBilling"))

            Dim lblTarifa As New Label ' 
            lblTarifa.Text = "TARIFA :"
            lblTarifa.Name = "TARIFA "
            lblTarifa.Location = New Point(15, 25)
            lblTarifa.Size = New Size(105, lblTarifa.Height)
            PictureBox1.Controls.Add(lblTarifa)
            lblTotalA.Visible = True
            txtTotalA.Visible = True
            lblTotalA.Text = "TOTAL :"

            'Adición para que envie el valor de la nota asi no lleve impuestos, la guardaba en Null
            For Each drTax In dsLoadInvoiceFromTicket.Tables(0).Rows

                txtTotalA.Text = drTax.Item("Fare")
                txtTotalA.Text = Format(Val(txtTotalA.Text), "###,###,###.00")


                txtTotalA.TextAlign = HorizontalAlignment.Right
                txtTotalA.ReadOnly = True
                intVrlNote = intVrlNote + txtTotalA.Text
                Dim txtTarifa As New TextBox
                txtTarifa.Text = drTax.Item("Fare")
                txtTarifa.Text = Format(Val(txtTarifa.Text), "###,###,###.00")
                txtTarifa.Name = "txtTarifa"
                ''txtTarifa.Location = New Point(120, 25)
                txtTarifa.Location = New Point(150, 25)
                txtTarifa.Enabled = False
                txtTarifa.TextAlign = HorizontalAlignment.Right
                PictureBox1.Controls.Add(txtTarifa)

                '  Dim lblTax As New Label
                '  lblTax.Text = drTax.Item("Name") & ":"
                '  lblTax.Name = "lblTax" & drTax.Item("TaxId")
                '  lblTax.Location = New Point(m_Location.X, m_Location.Y)
                '  lblTax.Size = New Size(136, lblTax.Height)

                '  PictureBox1.Controls.Add(lblTax)

                ' Dim txtTax As New TextBox
                ' txtTax.Text = drTax.Item("Value")
                ' txtTax.Name = "txtTax" & drTax.Item("TaxId")

                'txtTax.Location = New Point(m_Location.X + 135, m_Location.Y)
                'txtTax.Size = New Size(100, txtTax.Height)
                'txtTax.ReadOnly = True
                'txtTax.TextAlign = HorizontalAlignment.Right
                'PictureBox1.Controls.Add(txtTax)
                'm_Location.Y += txtTax.Height + 5

            Next

            ' Load values ticket
            For Each drTax In dsLoadTaxesFromInvoiceDetail.Tables(0).Rows

                txtTotalA.Text = drTax.Item("FareWithTaxes")
                txtTotalA.Text = Format(Val(txtTotalA.Text), "###,###,###.00")

                txtTotalA.TextAlign = HorizontalAlignment.Right
                txtTotalA.ReadOnly = True
                intVrlNote = intVrlNote + txtTotalA.Text
                Dim txtTarifa As New TextBox
                txtTarifa.Text = drTax.Item("Fare")
                txtTarifa.Text = Format(Val(txtTarifa.Text), "###,###,###.00")
                txtTarifa.Name = "txtTarifa"
                ''txtTarifa.Location = New Point(120, 25)
                txtTarifa.Location = New Point(150, 25)
                txtTarifa.Enabled = False
                txtTarifa.TextAlign = HorizontalAlignment.Right
                PictureBox1.Controls.Add(txtTarifa)

                Dim lblTax As New Label
                lblTax.Text = drTax.Item("Name") & ":"
                lblTax.Name = "lblTax" & drTax.Item("TaxId")
                lblTax.Location = New Point(m_Location.X, m_Location.Y)
                lblTax.Size = New Size(136, lblTax.Height)
                ''lblTax.Size = New Size(105, lblTax.Height)
                PictureBox1.Controls.Add(lblTax)

                Dim txtTax As New TextBox
                txtTax.Text = drTax.Item("Value")
                txtTax.Text = Format(Val(txtTax.Text), "###,###,###.00")
                txtTax.Name = "txtTax" & drTax.Item("TaxId")
                'txtTax.Location = New Point(m_Location.X + 105, m_Location.Y)
                txtTax.Location = New Point(m_Location.X + 135, m_Location.Y)
                txtTax.Size = New Size(100, txtTax.Height)
                txtTax.ReadOnly = True
                txtTax.TextAlign = HorizontalAlignment.Right
                PictureBox1.Controls.Add(txtTax)
                m_Location.Y += txtTax.Height + 5

            Next
            btnLoadA.Enabled = False
            btnAddIem.Enabled = True
            btnCancelarA.Enabled = True

        End Function
        Public Function hbControlsr(ByVal bEnable As Boolean)
            txtForm.Enabled = bEnable
            txtNumber.Enabled = bEnable
        End Function

        Private Function LoadReemTkt()
            ' carga grilla de Reembolso

            Dim objNotes As New Billing.clsNote
            Dim drTax As DataRow
            Dim CustomerR As Integer
            Dim drr0() As DataRow
            Dim drr1() As DataRow
            Dim drr2() As DataRow
            Dim drr3() As DataRow

            Dim TotalNotaR As Decimal
            'Me.cmbDestino.SelectedIndex = 0
            objNotes.UdlFileName = gstrBackOfficeUDLName
            objNotes.TravelAgencyBranchId = gintTravelAgencyBranchID

            Try

                dsLoadInvoiceFromTicket = objNotes.LoadInvoiceFromTicket(txtForm.Text, txtNumber.Text, CInt(txtSupplier.Tag))
                If dsLoadInvoiceFromTicket.Tables(0).Rows.Count > 0 Then
                    If Not txtCustomerName.Tag Is Nothing Then
                        CustomerR = CInt(txtCustomerName.Tag)
                        If CustomerR = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("CustomerID") Then
                            drr0 = dsNoteDetail.Tables(0).Select("Serie='" & txtForm.Text & "'")
                            drr1 = dsNoteDetail.Tables(0).Select("Numero='" & txtNumber.Text & "'")
                            drr2 = dsNoteDetail.Tables(0).Select("Aerolinea='" & txtSupplier.Text & "'")

                            If drr0.GetLength(0) > 0 And drr1.GetLength(0) > 0 And drr2.GetLength(0) > 0 Then
                                MessageBox.Show(" Tiquete ya se adicionó en este formulario", "Reembolso tiquete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Else
                                PopulateTicketR(dsLoadInvoiceFromTicket, objNotes)
                            End If

                        Else
                            MessageBox.Show("Tiquete no corresponde al cliente", "Reembolso tiquete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        End If

                    Else
                        PopulateTicketR(dsLoadInvoiceFromTicket, objNotes)
                    End If
                Else
                    MessageBox.Show(" Tiquete no esta en Ventas o Factura se encuentra en Contingencia pendiente de envío", "Reembolso tiquetes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End If
                btnAddTkt.Focus()
                'btnSaveReembolso.Enabled = False

            Catch ex As Exception
                MessageBox.Show("No se pudo cargar datos del Tiquete ", "Reembolso tiquetes", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Function
        Private Function LoadReemTkt2()
            ' carga grilla de Reembolso

            Dim objNotes As New Billing.clsNote
            Dim drTax As DataRow
            Dim CustomerR As Integer
            Dim drr0() As DataRow
            Dim drr1() As DataRow
            Dim drr2() As DataRow
            Dim drr3() As DataRow

            Dim TotalNotaR As Decimal
            'Me.cmbDestino.SelectedIndex = 0
            objNotes.UdlFileName = gstrBackOfficeUDLName
            objNotes.TravelAgencyBranchId = gintTravelAgencyBranchID

            Try

                dsLoadInvoiceFromTicket = objNotes.LoadInvoiceFromTicket(txtForm.Text, txtNumber.Text, CInt(txtSupplier.Tag))
                If dsLoadInvoiceFromTicket.Tables(0).Rows.Count > 0 Then
                    If Not txtCustomerName.Tag Is Nothing Then
                        CustomerR = CInt(txtCustomerName.Tag)
                        If CustomerR = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("CustomerID") Then
                            drr0 = dsNoteDetail.Tables(0).Select("Serie='" & txtForm.Text & "'")
                            drr1 = dsNoteDetail.Tables(0).Select("Numero='" & txtNumber.Text & "'")
                            drr2 = dsNoteDetail.Tables(0).Select("Aerolinea='" & txtSupplier.Text & "'")

                            If drr0.GetLength(0) > 0 And drr1.GetLength(0) > 0 And drr2.GetLength(0) > 0 Then
                                MessageBox.Show(" Tiquete ya se adicionó en este formulario", "Reembolso tiquete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Else
                                PopulateTicketR(dsLoadInvoiceFromTicket, objNotes)
                            End If

                        Else
                            MessageBox.Show("Tiquete no corresponde al cliente", "Reembolso tiquete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        End If

                    End If
                Else
                    MessageBox.Show(" Tiquete no esta en Ventas", "Reembolso tiquetes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End If

                'btnSaveReembolso.Enabled = False

            Catch ex As Exception
                MessageBox.Show("No se pudo cargar datos del Tiquete ", "Reembolso tiquetes", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Function
        Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Call LoadReemTkt() '' Carga Reembolsos
        End Sub

        Private Sub btnLoadA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoadA.Click
            Call LoadAnultkt() ' Carga Anulacion de Tiquetes
        End Sub
        'mio
        Private Sub txtNumberA_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
            If (Asc(e.KeyChar)) = 13 Then '' Anulacion de Tiquetes
                If btnLoadA.Enabled = True Then
                    Call LoadAnultkt()
                End If
            End If
        End Sub

        Private Function LoadItemAnul()
            Dim ds As New DataSet
            dtGridTktAddA.DataSource = dsNoteDetail.Tables(0)
            dtGridTktAddA.TableStyles(0).MappingName = dsNoteDetail.Tables(0).TableName
            dtGridTktAddA.TableStyles(0).GridColumnStyles(0).MappingName = "Aerolinea"
            dtGridTktAddA.TableStyles(0).GridColumnStyles(1).MappingName = "Serie"
            dtGridTktAddA.TableStyles(0).GridColumnStyles(2).MappingName = "Numero"
            dtGridTktAddA.TableStyles(0).GridColumnStyles(3).MappingName = "Valor"


        End Function
        Private Function LoadItemReem()

            Dim ds As New DataSet
            dtGrigTktAdd.DataSource = dsNoteDetail.Tables(0)
            dtGrigTktAdd.TableStyles(0).MappingName = dsNoteDetail.Tables(0).TableName
            dtGrigTktAdd.TableStyles(0).GridColumnStyles(0).MappingName = "Aerolinea"
            dtGrigTktAdd.TableStyles(0).GridColumnStyles(1).MappingName = "Serie"
            dtGrigTktAdd.TableStyles(0).GridColumnStyles(2).MappingName = "Numero"
            dtGrigTktAdd.TableStyles(0).GridColumnStyles(3).MappingName = "Valor"
            dtGrigTktAdd.TableStyles(0).GridColumnStyles(4).MappingName = "ValuePenality"
            dtGrigTktAdd.TableStyles(0).GridColumnStyles(5).MappingName = "ValueDescuentos"
            dtGrigTktAdd.TableStyles(0).GridColumnStyles(6).MappingName = "SubProductId"
            dtGrigTktAdd.TableStyles(0).GridColumnStyles(7).MappingName = "NameSub"
            'Cjaramillo Se anade el id invoice
            dtGrigTktAdd.TableStyles(0).GridColumnStyles(8).MappingName = "IdInvoice"


        End Function
        Private Function CreateDs() As DataSet


            Dim dtLoaditem As New DataTable

            dsNoteDetail = New DataSet

            dtLoaditem = dsNoteDetail.Tables.Add("Items")
            dtLoaditem.Columns.Add("Aerolinea", System.Type.GetType("System.String"))
            dtLoaditem.Columns.Add("Serie", System.Type.GetType("System.String"))
            dtLoaditem.Columns.Add("Numero", System.Type.GetType("System.String"))
            ''dtLoaditem.Columns.Add("Valor", System.Type.GetType("System.Decimal")) averiguar como dejarlo decimal
            'SR 16022006 dtLoaditem.Columns.Add("Valor", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("Valor", System.Type.GetType("System.Decimal"))
            dtLoaditem.Columns.Add("InvoiceDetailId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("FileDetailId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("CustomerId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("ConceptId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("SettlementId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("DebitCreditNoteId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("NoteCauseId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("ThirdpartyId", System.Type.GetType("System.Int32"))
            ''dtLoaditem.Columns.Add("ValuePenality", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("ValuePenality", System.Type.GetType("System.Decimal"))
            ''dtLoaditem.Columns.Add("ValueDescuentos", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("ValueDescuentos", System.Type.GetType("System.Decimal"))
            dtLoaditem.Columns.Add("SubProductId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("NameSub", System.Type.GetType("System.String"))
            dtLoaditem.Columns.Add("Base", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("TRM", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("TaxId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("TaxValue", System.Type.GetType("System.Decimal"))
            'Cjaramillo [EB] - Se adicional el id de la factura
            dtLoaditem.Columns.Add("IdInvoice", System.Type.GetType("System.Int32"))

            dtLoaditem.Columns.Add("RetTaxId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("RetTaxValue", System.Type.GetType("System.Decimal"))

            dtLoaditem.Columns.Add("ICATaxId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("ICATaxValue", System.Type.GetType("System.Decimal"))

            dtLoaditem.Columns.Add("RetIVATaxId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("RetIVATaxValue", System.Type.GetType("System.Decimal"))


        End Function


        Private Sub btnAddIem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddIem.Click
            Dim dtTax As DataTable
            Dim drTaxTemp As DataRow
            Dim objTextControl As Object
            If txtSupplierA.Text = "" Then
                MessageBox.Show("No hay datos para agregar", "Anulación tiquete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                'CJAramillo [EB] Se verifica que el numero de factura no sea nuevo
                If Not ValidarFactura(Convert.ToInt32(txtNumberInvoiceA.Tag)) Then
                    MessageBox.Show("No puede ingresar un tiquete diferente al de la factura ya ingresada", "Anulación tiquete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else

                    Dim drNote As DataRow
                    drNote = dsNoteDetail.Tables(0).NewRow

                    drNote.Item("Aerolinea") = txtSupplierA.Text
                    drNote.Item("Serie") = txtFormA.Text
                    drNote.Item("Numero") = txtNumberA.Text

                    For Each objTextControl In PictureBox1.Controls
                        If TypeOf objTextControl Is TextBox Then
                            drNote.Item("Valor") = CDec(objTextControl.text)
                            Exit For
                        End If
                    Next

                    drNote.Item("InvoiceDetailId") = actInvoiceDetailId
                    drNote.Item("DebitCreditNoteId") = 0
                    drNote.Item("NoteCauseId") = 0
                    drNote.Item("FileDetailId") = txtNumberA.Tag
                    drNote.Item("CustomerId") = txtCustomerA.Tag
                    drNote.Item("Base") = 0
                    drNote.Item("TRM") = CDec(txtTRMA.Text)

                    'CJaramillo [EB] Se tiene en cuenta el id de la factura
                    drNote.Item("IdInvoice") = txtNumberInvoiceA.Tag

                    '' se adicionan estos nuevos campos para las Otras Notas,
                    '' para Anul tkt no lo utilizaremos por el momento, se dejaran en blanco
                    '' drNote.Item("ConceptId") = 0
                    '' drNote.Item("SettlementId") = 0
                    dsNoteDetail.Tables("Items").Rows.Add(drNote)
                    lblValorNotaA.Visible = True
                    txtValueNote.Visible = True
                    ValueNote = ValueNote + CDec(txtTotalA.Text)
                    '' ULT CAMBIO
                    txtValueNote.Text = CDec(ValueNote)
                    txtValueNote.Text = Format(Val(txtValueNote.Text), "###,###,###.00")


                    '' guarda Datos de Impuestos de l Tkt

                    dtTax = New DataTable
                    dtTax.Columns.Add("Id", System.Type.GetType("System.Int64"))
                    dtTax.Columns.Add("Value", System.Type.GetType("System.Decimal"))
                    dtTax.Columns.Add("TaxId", System.Type.GetType("System.Int64"))

                    dtTax.TableName = "Tax" & IndiceIt
                    IndiceIt += 1

                    For Each drNote In dsLoadTaxesFromInvoiceDetail.Tables(0).Rows
                        drTaxTemp = dtTax.NewRow
                        drTaxTemp.Item(0) = drNote.Item("Id")
                        drTaxTemp.Item(1) = drNote.Item("Value")
                        drTaxTemp.Item(2) = drNote.Item("TaxId")
                        dtTax.Rows.Add(drTaxTemp)
                    Next
                    TaxesTicket.Tables.Add(dtTax)
                    dsLoadTaxesFromInvoiceDetail = Nothing

                    Call LoadItemAnul()
                    Call ClearFormAn()
                    btnAddIem.Enabled = False
                    btnSaveAnultkt.Enabled = True

                    '' Aqui !
                    btnAddTkt.Enabled = False
                    btnSaveReembolso.Enabled = True
                    btnCancelRee.Visible = True
                    btnCancelRee.Enabled = True
                    ''
                End If
            End If
        End Sub
        Private Function ClearFormAn() '' Limpia controles de Anulacion de tkts
            txtSupplierA.Text = ""
            txtnmSupplier.Text = ""
            txtFormA.Text = ""
            txtNumberA.Text = ""
            txtTotalA.Text = ""
            txtNumberInvoiceA.Text = ""
            txtBalanceA.Text = ""
            txtDateInvoiceA.Text = ""
            CustomerName = txtCustomerA.Text
            txtCustomerA.Text = ""
            dtGridItineraryA.DataSource = Nothing
            PictureBox1.Controls.Clear()
            lblTotalA.Text = ""
            lblTotalA.Visible = True
            txtTotalA.Text = ""
            txtTotalA.Visible = False
            m_Location = New Point(15, 50)
            btnLoadA.Enabled = True
        End Function
        Private Function ClearFormRe() '' Limpia controles de Reembolso de Tkts

            txtSupplier.Text = ""
            txtnmSupplierR.Text = ""
            txtForm.Text = ""
            txtNumber.Text = ""
            txtTotalR.Text = ""
            txtNumberInvoice.Text = ""
            txtBalance.Text = ""
            txtDateInvoice.Text = ""
            CustomerName = txtCustomerName.Text
            txtCustomerName.Text = ""
            dtGridItinerary.DataSource = Nothing
            picboxReem.Controls.Clear()
            lblTotalR.Text = ""
            lblTotalR.Visible = True
            txtTotalR.Text = ""
            txtTotalR.Visible = False
            m_LocationR = New Point(15, 50)
            btnLoad.Enabled = True

            '' Para no dejar incluir tiquetes de otro cliente
            ''If dsNoteDetail.Tables(0).Rows.Count = 0 Then
            ''MessageBox.Show("No hay nada en la grilla")
            ''txtCustomerName.Tag = " "
            ''End If

        End Function
        Dim ItineraryRee() As DataTable
        Dim TaxesTicket As New DataSet
        'Dim TicketRee As DataTable
        Dim TicketRee As DataRow
        Dim IndiceIt As Integer
        Dim IndiceTk As Integer
        Dim drItine As DataRow
        Dim ItineraryRe As Boolean

        Private Function Penalidad() As Decimal
            Dim frmPena As frmPenalidad
            frmPena = New frmPenalidad
            frmPena.ShowDialog()

            If Not frmPena.bCancel Then
                Penalidad = frmPena.vlrPenalidad
            Else
                Return 0
            End If

            frmPena = Nothing
        End Function

        Private Function Descuento() As Decimal
            Dim frmDescuento As frmDescuento
            frmDescuento = New frmDescuento
            frmDescuento.ShowDialog()

            If Not frmDescuento.bCancel Then
                Descuento = frmDescuento.vlrDescuento
            Else
                Descuento = 0
            End If
            frmDescuento = Nothing
        End Function

        Private Sub btnAddTkt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddTkt.Click
            Dim dtTax As DataTable
            Dim drTaxTemp As DataRow
            Dim oTextControl As Object
            Dim blnPenalidad As Boolean
            Dim blnDescuento As Boolean

            If txtSupplier.Text = "" Then
                MessageBox.Show("No hay datos para agregar", "Reembolso tiquete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else

                'Cjaramillo [EB] Se revisa si el tiquete a ingresar es de la misma factura, en caso contrario, no permite el ingreso
                If Not ValidarFactura(Convert.ToInt32(txtNumberInvoice.Tag)) Then
                    MessageBox.Show("No puede ingresar un tiquete diferente al de la factura ya ingresada", "Reembolso tiquete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else

                    For Each drItine In dsLoadInvoiceFromTicket.Tables(1).Rows
                        If drItine.Item("Refund") = True Then
                            ItineraryRe = True
                        End If
                    Next
                    If ItineraryRe Or dsLoadInvoiceFromTicket.Tables(1).Rows.Count = 0 Then
                        Dim Pena As Windows.Forms.DialogResult
                        Pena = MessageBox.Show("Tiene Penalidad ?", "Penalidades por Reembolsos", MessageBoxButtons.YesNo)
                        If Pena = DialogResult.Yes Then
                            Do
                                vlrPenalid = Penalidad()
                                TotalPenal = TotalPenal + vlrPenalid
                                TotalPenal = Format(CDec(TotalPenal), "###,###,###.##")
                                If CDec(Me.txtTotalR.Text) - vlrPenalid > 0 Then
                                    blnPenalidad = True
                                Else
                                    MessageBox.Show("El Valor de la Penalidad Supera al valor del Tiquete", "Penalidades por Reembolsos", MessageBoxButtons.OK)
                                    TotalPenal = TotalPenal - vlrPenalid
                                    blnPenalidad = False
                                End If
                            Loop Until blnPenalidad = True
                        Else
                            vlrPenalid = 0
                        End If

                        ''' Adicionaremos la pantalla para el descuento 
                        Dim Descu As Windows.Forms.DialogResult
                        Descu = MessageBox.Show("Tiene Descuentos al Pasajero", "Descuento por Reembolsos", MessageBoxButtons.YesNo)

                        If Descu = DialogResult.Yes Then
                            Do
                                vlrDescuento = Descuento()
                                TotalDescuento = TotalDescuento + vlrDescuento
                                TotalDescuento = Format(Val(TotalDescuento), "###,###,###.##")

                                If CDec(Me.txtTotalR.Text) - vlrPenalid - vlrDescuento > 0 Then
                                    blnDescuento = True
                                Else
                                    MessageBox.Show("El Valor del Descuento Supera al valor del Tiquete", "Descuentos por Reembolsos", MessageBoxButtons.OK)
                                    TotalDescuento = TotalDescuento - vlrDescuento
                                    blnDescuento = False
                                End If
                            Loop Until blnDescuento = True
                        Else
                            vlrDescuento = 0
                        End If

                        '''
                        Dim drNoteR As DataRow
                        drNoteR = dsNoteDetail.Tables(0).NewRow
                        drNoteR.Item("Aerolinea") = txtSupplier.Text
                        drNoteR.Item("Serie") = txtForm.Text
                        drNoteR.Item("Numero") = txtNumber.Text

                        For Each oTextControl In picboxReem.Controls
                            If TypeOf oTextControl Is TextBox Then
                                If oTextControl.NAME = "txtTarifa" Then
                                    drNoteR.Item("Valor") = CDec(oTextControl.text)
                                    'drNoteR.Item("Valor") = CDec(txtTotalR.Text)
                                    Exit For
                                End If
                            End If
                        Next

                        drNoteR.Item("InvoiceDetailId") = actInvoiceDetailId
                        drNoteR.Item("DebitCreditNoteId") = 0
                        drNoteR.Item("NoteCauseId") = 0
                        drNoteR.Item("CustomerId") = txtCustomerName.Tag()
                        drNoteR.Item("FileDetailId") = txtNumber.Tag

                        'CJaramillo [EB] Se tiene en cuenta el id de la factura
                        drNoteR.Item("IdInvoice") = txtNumberInvoice.Tag
                        '' se adicionan estos nuevos campos para las Otras Notas,
                        '' para Reembolso tkt no lo utilizaremos por el momento, se dejaran en blanco
                        '' drNote.Item("ConceptId") = 0
                        '' drNote.Item("SettlementId") = 0
                        If vlrPenalid <> 0 Then
                            drNoteR.Item("ValuePenality") = CDec(vlrPenalid)
                        Else

                            drNoteR.Item("ValuePenality") = 0
                        End If

                        If vlrDescuento <> 0 Then
                            drNoteR.Item("ValueDescuentos") = CDec(vlrDescuento)
                        Else
                            drNoteR.Item("ValueDescuentos") = 0
                        End If

                        drNoteR.Item("SubProductId") = txtDateInvoice.Tag

                        drNoteR.Item("NameSub") = lblDateInvoice.Tag

                        dsNoteDetail.Tables("Items").Rows.Add(drNoteR)
                        lblValorNota.Visible = True
                        txtValorNota.Visible = True
                        ValueNote = ValueNote + txtTotalR.Text
                        TotalNota = TotalNota - TotalPenal - TotalDescuento
                        txtValorNota.Text = ValueNote - TotalPenal - TotalDescuento
                        txtValorNota.Text = Format(Val(txtValorNota.Text), "###,###,###.00")
                        Call LoadItemReem()

                        ' Guarda datos del(los) tiquetes Reembolsados

                        ' Guarda datos del(los) trayectos Reembolsados

                        ReDim Preserve ItineraryRee(IndiceIt)
                        ItineraryRee(IndiceIt) = dsLoadInvoiceFromTicket.Tables(1)
                        IndiceIt += 1

                        ' Guardo los datos de los impuestos de cada tiquete

                        dtTax = New DataTable

                        dtTax.Columns.Add("Id", System.Type.GetType("System.Int32"))
                        dtTax.Columns.Add("Value", System.Type.GetType("System.Decimal"))
                        dtTax.Columns.Add("TaxId", System.Type.GetType("System.Int32"))

                        dtTax.TableName = "Tax" & IndiceIt



                        For Each oTextControl In picboxReem.Controls
                            If TypeOf oTextControl Is TextBox And Mid(oTextControl.name, 1, 6) = "txtTax" Then

                                drTaxTemp = dtTax.NewRow

                                drTaxTemp.Item(0) = oTextControl.tag
                                drTaxTemp.Item(1) = CDec(oTextControl.text)
                                drTaxTemp.Item(2) = CInt(Mid(oTextControl.name, 7))
                                dtTax.Rows.Add(drTaxTemp)
                            End If
                        Next

                        TaxesTicket.Tables.Add(dtTax)
                        dsLoadTaxesFromInvoiceDetail = Nothing

                        Call ClearFormRe()
                        btnAddTkt.Enabled = False
                        btnSaveReembolso.Enabled = True
                        btnCancelRee.Visible = True
                        btnCancelRee.Enabled = True
                    Else
                        MessageBox.Show("No hay ningun trayecto seleccionado para Reembolsar", "Reembolso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End If
            End If
        End Sub
        ''' <summary>
        ''' Se identifica si la factura a ingresar ya se encuentra en los items
        ''' </summary>
        ''' <param name="idInvoiceNew"></param>
        ''' <returns></returns>
        Private Function ValidarFactura(idInvoiceNew As Integer) As Boolean
            If dsNoteDetail.Tables("Items").Rows.Count > 0 Then
                If dsNoteDetail.Tables("Items").Select("IdInvoice=" & idInvoiceNew.ToString()).Count() > 0 Then
                    Return True
                Else
                    Return False
                End If
            Else
                Return True
            End If
        End Function

        Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
            Me.Finalize()
        End Sub

        Private Function PopulateTicketR(ByVal dsLoadInvoiceFromTicket As DataSet, ByRef objNotes As Object)

            'Dim dsLoadTaxesFromInvoiceDetail As DataSet
            Dim drTax As DataRow

            dtGridItinerary.DataSource = dsLoadInvoiceFromTicket.Tables(1)
            dtGridItinerary.TableStyles(0).MappingName = dsLoadInvoiceFromTicket.Tables(1).TableName

            If dsLoadInvoiceFromTicket.Tables(1).Rows.Count <> 0 Then  '' Es tiquete
                dtGridItinerary.TableStyles(0).GridColumnStyles(0).MappingName = "DepartureAirportIATACode"
                dtGridItinerary.TableStyles(0).GridColumnStyles(1).MappingName = "ArrivalAirportIATACode"
                dtGridItinerary.TableStyles(0).GridColumnStyles(2).MappingName = "DepartureDate"
                dtGridItinerary.TableStyles(0).GridColumnStyles(3).MappingName = "Refund"

            Else '' Es voucher

                Dim DepartureAirportIATACode As String
                Dim ArrivalAirportIATACode As String
                Dim DepartureDate As String
                Dim Refund As String
                DepartureAirportIATACode = "Origen"
                ArrivalAirportIATACode = "Destino"
                DepartureDate = "Fecha"
                Refund = "Reembolsar"
                dtGridItinerary.TableStyles(0).MappingName = dsLoadInvoiceFromTicket.Tables(1).TableName
                dtGridItinerary.TableStyles(0).GridColumnStyles(0).MappingName = "DepartureAirportIATACode"
                dtGridItinerary.TableStyles(0).GridColumnStyles(1).MappingName = "ArrivalAirportIATACode"
                dtGridItinerary.TableStyles(0).GridColumnStyles(2).MappingName = "DepartureDate"
                dtGridItinerary.TableStyles(0).GridColumnStyles(3).MappingName = "Refund"
            End If

            txtNumberInvoice.Text = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("InvoiceNumber")
            txtNumberInvoice.Tag = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("InvoiceId")
            txtBalance.Text = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("BalanceValue")

            txtBalance.Text = Format(CDec(txtBalance.Text), "###,###,###.00")

            txtBalance.Tag = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("CoinIataCode")
            txtDateInvoice.Text = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("InvoiceDate")
            txtCustomerName.Text = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("FirstName") + " " + dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("LastName")
            txtCustomerName.Tag = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("CustomerID")
            actInvoiceDetailId = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("InvoiceDetailId")
            intThirdPartyID = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("IdThirdParty")
            txtNumber.Tag = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("FileDetailId")
            dsLoadTaxesFromInvoiceDetail = objNotes.LoadTaxesFromInvoiceDetail(CType(txtNumber.Tag, Integer))
            txtDateInvoice.Tag = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("SubProductId")
            lblDateInvoice.Tag = dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("NameSub")
            'CJaramillo [EB]
            associatedInvoiceEB = Convert.ToBoolean(dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("ElectronicBilling"))

            ''dsLoadTaxesFromInvoiceDetail = objNotes.LoadTaxesFromInvoiceDetail(CInt(txtNumberInvoice.Tag))
            Dim intValueTaxes As Decimal
            Dim lblTarifaR As New Label ' 
            lblTarifaR.Text = "TARIFA :"
            lblTarifaR.Name = "TARIFA "
            lblTarifaR.Location = New Point(15, 25)
            lblTarifaR.Size = New Size(105, lblTarifaR.Height)
            picboxReem.Controls.Add(lblTarifaR)

            ' Load values ticket
            Dim txtTarifaR As New TextBox
            txtTarifaR.Text = Format(CDec(dsLoadInvoiceFromTicket.Tables(0).Rows(0).Item("Fare")), "###,###,###.00")

            txtTotalR.Text = txtTarifaR.Text

            If rdbtnAnulTkt.Checked = True Then
                txtTarifaR.ReadOnly = True
            Else
                txtTarifaR.ReadOnly = False
            End If
            txtTarifaR.Name = "txtTarifa"
            ''txtTarifaR.Location = New Point(120, 25)
            txtTarifaR.Location = New Point(215, 25)
            txtTarifaR.TextAlign = HorizontalAlignment.Right

            picboxReem.Controls.Add(txtTarifaR)
            AddHandler txtTarifaR.Leave, AddressOf SumValuesR

            txtTarifaR.Text = Format(CDec(txtTarifaR.Text), "###,###,###.00")
            decImpuestos = 0

            For Each drTax In dsLoadTaxesFromInvoiceDetail.Tables(0).Rows

                Dim lblTaxR As New Label
                lblTaxR.Text = drTax.Item("Name") & ":"
                lblTaxR.Name = "lblTax" & drTax.Item("TaxId")
                lblTaxR.Location = New Point(m_LocationR.X, m_LocationR.Y)
                lblTaxR.Size = New Size(200, lblTaxR.Height)
                picboxReem.Controls.Add(lblTaxR)

                Dim txtTaxR As New TextBox
                decTarifa = CDec(txtTotalR.Text)
                decTotal = decTarifa + decImpuestos
                txtTarifaR.Text = Format(CDec(txtTarifaR.Text), "###,###,###.00")
                txtTaxR.Text = drTax.Item("Value")
                txtTaxR.Text = Format(CDec(txtTaxR.Text), "###,###,###.00")
                decImpuestos = decImpuestos + txtTaxR.Text

                txtTotalR.Text = decTotal
                '+ decImpuestos

                If rdbtnAnulTkt.Checked = True Then
                    txtTaxR.ReadOnly = True
                Else
                    txtTaxR.ReadOnly = False
                End If
                intVlrNoteR = intVlrNoteR + CDec(txtTotalR.Text)
                lblTotalR.Visible = True
                txtTotalR.Visible = True
                lblTotalR.Text = "TOTAL :"
                txtTotalR.TextAlign = HorizontalAlignment.Right
                txtTaxR.Name = "txtTax" & drTax.Item("TaxId")
                txtTaxR.Tag = drTax.Item("Id")
                txtTaxR.Location = New Point(215, m_LocationR.Y)
                txtTaxR.Size = New Size(100, txtTaxR.Height)
                txtTaxR.TextAlign = HorizontalAlignment.Right
                picboxReem.Controls.Add(txtTaxR)

                AddHandler txtTaxR.Leave, AddressOf SumValuesR
                txtTaxR.Text = Format(CDec(txtTaxR.Text), "###,###,###.00")
                m_LocationR.Y += txtTaxR.Height + 5
            Next

            Dim sender As Object
            Dim e As Object

            Call SumValuesR(sender, e)
            'txtTotalR.Text = Format(CDec(txtTotalR.Text), "###,###,###.00")
            btnLoad.Enabled = False
            btnAddTkt.Enabled = True
        End Function

        Private Sub SumValuesR(ByVal sender As Object, ByVal e As System.EventArgs)

            Dim ValuesSum As Decimal
            Dim valTar As Object

            For Each valTar In picboxReem.Controls
                If TypeOf valTar Is TextBox Then
                    '' Asi estaba antes ValuesSum = ValuesSum + Val(valTar.Text)

                    ValuesSum = ValuesSum + CDec(valTar.Text)
                    ValuesSum = Format(CDec(ValuesSum), "###,###,###.00")
                End If

            Next
            txtTotalR.Text = ValuesSum
            txtTotalR.Text = Format(ValuesSum, "###,###,###.00")

            intVlrNoteR = ValuesSum
        End Sub

        Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelar.Click
            ClearFormRe()
            'btnSaveReembolso.Enabled = True
            ' Me.Finalize()
        End Sub

        Private Sub btnCancelarA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelarA.Click
            ClearFormAn()
        End Sub

        Private Sub LoadConceptsNote()
            Dim objConcepsNotes As New Billing.clsNote
            Dim objDataSet As DataSet
            'objConcepsNotes.IsElectronic_EB = Integra_Base.GlobalVars.MblnhandledEB
            objConcepsNotes.UdlFileName = gstrBackOfficeUDLName
            objConcepsNotes.NoteType = Billing.clsNote.enNoteType.Credit
            objConcepsNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            objDataSet = objConcepsNotes.LoadConcepsNdNc(AccountinDocId)
            mintRowCount = objDataSet.Tables(0).Rows.Count - 1
        End Sub 'Carga lista de Notas


        Private Function LoadTaxesNote()
            Dim objNotes As New Billing.clsNote
            objNotes.UdlFileName = gstrBackOfficeUDLName
            Try
                dsLoadTaxesNote = objNotes.LoadTaxesNc()
                dsLoadTaxesRetNote = objNotes.LoadTaxesRetNc()
                dsLoadTaxesIcaNote = objNotes.LoadTaxesICANc()
                dsLoadTaxesRetIvaNote = objNotes.LoadTaxesRetIVANc()
                dvTaxRET = New DataView(dsLoadTaxesRetNote.Tables(0), "", "", DataViewRowState.CurrentRows)
                dvTaxICA = New DataView(dsLoadTaxesIcaNote.Tables(0), "", "", DataViewRowState.CurrentRows)
                dvTaxRetIVA = New DataView(dsLoadTaxesRetIvaNote.Tables(0), "", "", DataViewRowState.CurrentRows)
                If dsLoadTaxesNote.Tables(0).Rows.Count > 0 Then
                    cboIVA.DataSource = dsLoadTaxesNote.Tables(0)
                    cboIVA.DisplayMember = "Name"
                    cboIVA.ValueMember = "Id"

                    dvTax = New DataView(dsLoadTaxesNote.Tables(0), "", "", DataViewRowState.CurrentRows)
                    cboIVANCF.DataSource = dsLoadTaxesNote.Tables(0)
                    cboIVANCF.DisplayMember = "Name"
                    cboIVANCF.ValueMember = "Id"

                End If

                If dsLoadTaxesRetNote.Tables(0).Rows.Count > 0 Then
                    cboRetefuente.DataSource = dsLoadTaxesRetNote.Tables(0)
                    cboRetefuente.DisplayMember = "Name"
                    cboRetefuente.ValueMember = "Id"



                End If


                If dsLoadTaxesIcaNote.Tables(0).Rows.Count > 0 Then
                    cboReteIca.DataSource = dsLoadTaxesIcaNote.Tables(0)
                    cboReteIca.DisplayMember = "Name"
                    cboReteIca.ValueMember = "Id"



                End If

                If dsLoadTaxesRetIvaNote.Tables(0).Rows.Count > 0 Then
                    cboReteIva.DataSource = dsLoadTaxesRetIvaNote.Tables(0)
                    cboReteIva.DisplayMember = "Name"
                    cboReteIva.ValueMember = "Id"



                End If



            Catch ex As Exception
            End Try
        End Function

        Private Function LoadTypesNote()
            Dim objNotes As New Billing.clsNote

            'objNotes.IsElectronic_EB = Integra_Base.GlobalVars.MblnhandledEB
            objNotes.UdlFileName = gstrBackOfficeUDLName
            dsOtherNotec = New DataSet
            dsOtherNotec.Tables.Add("OtherNotes")
            dsOtherNotec.Tables(0).Columns.Add("Tipo")
            dsOtherNotec.Tables(0).Columns.Add("Valor")
            dsOtherNotec.Tables(0).Columns.Add("IVA")
            dsOtherNotec.Tables(0).Columns.Add("ValorIVA")
            dsOtherNotec.Tables(0).Columns.Add("RETEFUENTE")
            dsOtherNotec.Tables(0).Columns.Add("ValorRetefuente")
            dsOtherNotec.Tables(0).Columns.Add("ICA")
            dsOtherNotec.Tables(0).Columns.Add("ValorICA")
            dsOtherNotec.Tables(0).Columns.Add("RETEIVA")
            dsOtherNotec.Tables(0).Columns.Add("ValorRETEIVA")



            Dim e As EventArgs
            Try
                dsLoadTypeNote = objNotes.LoadConcepsNdNc(AccountinDocId)
                RemoveHandler cmbTypeConceptNc.SelectedIndexChanged, AddressOf cmbTypeConceptNc_SelectedIndexChanged
                RemoveHandler cmbTypeConceptOtherNCF.SelectedIndexChanged, AddressOf cmbTypeConceptOtherNCF_SelectedIndexChanged
                If dsLoadTypeNote.Tables(0).Rows.Count > 0 Then
                    cmbTypeConceptNc.DataSource = dsLoadTypeNote.Tables(0)
                    cmbTypeConceptNc.DisplayMember = "Description"
                    cmbTypeConceptNc.ValueMember = "ConceptId"

                    cmbTypeConceptOtherNCF.DataSource = dsLoadTypeNote.Tables(0)
                    cmbTypeConceptOtherNCF.DisplayMember = "Description"
                    cmbTypeConceptOtherNCF.ValueMember = "ConceptId"

                End If
                AddHandler cmbTypeConceptNc.SelectedIndexChanged, AddressOf cmbTypeConceptNc_SelectedIndexChanged

                AddHandler cmbTypeConceptOtherNCF.SelectedIndexChanged, AddressOf cmbTypeConceptOtherNCF_SelectedIndexChanged
            Catch ex As Exception
            End Try
            'Para que se dispare el evento
            Dim ev As Object
            cmbTypeConceptNc_SelectedIndexChanged(cmbTypeConceptNc, ev)

        End Function

        Private Function LoadConceptsNotes()
            Dim objNotes As New Billing.clsNote
            Dim drConcepts() As DataRow
            Dim drConcept As DataRow
            Dim totalregistro As Integer
            objNotes.UdlFileName = gstrBackOfficeUDLName
            Try
                drConcepts = dsLoadTypeNote.Tables(1).Select("ConceptID=" & cmbTypeConceptNc.SelectedValue)
                For Each drConcept In drConcepts
                    Dim lblConcepNote As New Label
                    lblConcepNote.Text = drConcept.Item("DescripSettlements") & ":"
                    lblConcepNote.Name = "lblConcepNote" & drConcept.Item("Id")
                    lblConcepNote.Location = New Point(m_LocationR.X, m_LocationR.Y)
                    lblConcepNote.Size = New Size(100, lblConcepNote.Height)
                    ''''picConceptNote.Controls.Add(lblConcepNote)
                    Dim txtConcepNote As New TextBox

                    txtConcepNote.Text = ""
                    txtConcepNote.Name = "txtValor"
                    txtConcepNote.Tag = drConcept.Item("Id")
                    txtConcepNote.Location = New Point(m_LocationR.X + 105, m_LocationR.Y)
                    txtConcepNote.Size = New Size(100, txtConcepNote.Height)
                    txtConcepNote.TextAlign = HorizontalAlignment.Right
                    ''''picConceptNote.Controls.Add(txtConcepNote)
                    ''''AddHandler txtConcepNote.Leave, AddressOf SumValues
                    m_LocationR.Y += lblConcepNote.Height + 5
                Next
                'txtValueRegis.Visible = True
                'txtValueRegis.Text = totalregistro
                btnAddIemO.Focus()
            Catch ex As Exception
                MessageBox.Show("Algo pasa No se pudo cargar datos del Tiquete " & ex.Message, "Reembolso tiquetes", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Function
        Private Sub LoadCoins()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim drCoin As SqlClient.SqlDataReader
            Dim i As Integer

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Coins"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            Try
                If objDb.ExecuteSP() Then
                    drCoin = objDb.SqlDataReader
                    Do While drCoin.Read
                        cboCoin.Items.Add(drCoin("IATACODE"))
                        cboCoinNCF.Items.Add(drCoin("IATACODE"))
                        ReDim Preserve LocalCoin(i)
                        LocalCoin(i) = drCoin("islocal")
                        i += 1
                    Loop
                    objDb = Nothing

                    '        cboCoin.SelectedIndex = 0
                    For i = 0 To LocalCoin.GetUpperBound(0)
                        If LocalCoin(i) = True Then
                            cboCoin.SelectedIndex = i
                            cboCoinNCF.SelectedIndex = i
                        End If
                    Next
                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub txtIdentification_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtIdentification.Leave
            Dim objCustomer As Customer.clsCustomer
            objCustomer = New Customer.clsCustomer
            If Len(txtIdentification.Text) > 2 Then
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        ''aqui
                        .ThirdParty.DocumentNumber = txtIdentification.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()
                        lblNameCustomer.Text = .ThirdParty.FirstName + " " + .ThirdParty.LastName
                        lblNameCustomer.Tag = objCustomer.ID
                        intThirdPartyID = objCustomer.ThirdPartyID
                    End With
                Catch ex As Exception
                    'ClearCustomerBoxes()
                    MessageBox.Show("Cliente no encontrado", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If
        End Sub

        Private Sub txtIdentificationNCF_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtIdentificationNCF.Leave
            Dim objCustomer As Customer.clsCustomer
            objCustomer = New Customer.clsCustomer
            If Len(txtIdentificationNCF.Text) > 2 Then
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        ''aqui
                        .ThirdParty.DocumentNumber = txtIdentificationNCF.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()
                        lblNameCustomerNCF.Text = .ThirdParty.FirstName + " " + .ThirdParty.LastName
                        lblNameCustomerNCF.Tag = objCustomer.ID
                        intThirdPartyID = objCustomer.ThirdPartyID
                    End With
                Catch ex As Exception
                    'ClearCustomerBoxes()
                    MessageBox.Show("Cliente no encontrado", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If
        End Sub

        Private Sub btnCustomerSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustomerSearch.Click

            Dim objCustomer As New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 1
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                'lblNameCustomer.Text = ofrmSearch.ThirdPartyName
                'txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
                'lblNameCustomer.Tag = ofrmSearch.CustomerID
                'intThirdPartyID = objCustomer.ThirdPartyID

                'CJaramillo [EB]
                Dim message As String = ""
                If Not objCustomer.ValidateCustomer(objCustomer.ThirdPartyID, message) Then
                    MessageBox.Show(message, "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    ClearOtherNote()
                    clearCustomer()
                    objCustomer = Nothing
                Else
                    lblNameCustomer.Text = ofrmSearch.ThirdPartyName
                    txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
                    lblNameCustomer.Tag = ofrmSearch.CustomerID
                    intThirdPartyID = objCustomer.ThirdPartyID
                End If


            End If
            ofrmSearch = Nothing
        End Sub

        Public Function clearCustomer()
            lblNameCustomer.Text = ""
            txtIdentification.Text = ""
            lblNameCustomer.Tag = 0
            intThirdPartyID = 0
        End Function

        Private Sub btnAddIemO_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        End Sub

        Private Function LoadOtherNote()
            Dim ds As New DataSet
            dtgrOthernote.DataSource = dsOtherNotec.Tables(0)
            dtgrOthernote.TableStyles(0).MappingName = dsOtherNotec.Tables(0).TableName
            dtgrOthernote.TableStyles(0).GridColumnStyles(0).MappingName = "Tipo"
            dtgrOthernote.TableStyles(0).GridColumnStyles(1).MappingName = "Valor"
            dtgrOthernote.TableStyles(0).GridColumnStyles(2).MappingName = "IVA"
            dtgrOthernote.TableStyles(0).GridColumnStyles(3).MappingName = "ValorIVA"
        End Function

        Private Function LoadOtherNoteNCF()
            Dim ds As New DataSet
            dtgrOthernoteNCF.DataSource = dsOtherNotec.Tables(0)
            dtgrOthernoteNCF.TableStyles(0).MappingName = dsOtherNotec.Tables(0).TableName
            dtgrOthernoteNCF.TableStyles(0).GridColumnStyles(0).MappingName = "Tipo"
            dtgrOthernoteNCF.TableStyles(0).GridColumnStyles(1).MappingName = "Valor"
            dtgrOthernoteNCF.TableStyles(0).GridColumnStyles(2).MappingName = "IVA"
            dtgrOthernoteNCF.TableStyles(0).GridColumnStyles(3).MappingName = "ValorIVA"

            dtgrOthernoteNCF.TableStyles(0).GridColumnStyles(4).MappingName = "RETEFUENTE"
            dtgrOthernoteNCF.TableStyles(0).GridColumnStyles(5).MappingName = "ValorRETEFUENTE"

            dtgrOthernoteNCF.TableStyles(0).GridColumnStyles(6).MappingName = "ICA"
            dtgrOthernoteNCF.TableStyles(0).GridColumnStyles(7).MappingName = "ValorICA"


            dtgrOthernoteNCF.TableStyles(0).GridColumnStyles(8).MappingName = "RETEIVA"
            dtgrOthernoteNCF.TableStyles(0).GridColumnStyles(9).MappingName = "ValorRETEIVA"





        End Function
        Private Function ClearOtherNote()
            'lblValuenote.Visible = False
            'txtValueRegis.Visible = False
            ''''picConceptNote.Controls.Clear()

            cmbTypeConceptNc.Text = ""
            txtValueRegis.Text = ""
            txtSupplierDoc.Text = ""
            txtSupplierDoc.Tag = 0
            txtSupplierName.Text = ""
            txtBase.Text = ""
            lblBase.Visible = False
            txtBase.Visible = False
            txtValueIVA.Text = ""
            chkIVA.Checked = False
            cboIVA.Enabled = False
            txtValueIVA.Enabled = False
            chkSinReferencia.Enabled = False

            m_LocationR = New Point(5, 20)
        End Function
        Private Function ClearOtherNoteNCF()
            'lblValuenote.Visible = False
            'txtValueRegis.Visible = False
            ''''picConceptNote.Controls.Clear()

            cmbTypeConceptOtherNCF.Text = ""
            txtFare.Text = ""
            txtSupplierDocNCF.Text = ""
            txtSupplierDocNCF.Tag = 0
            txtSupplierNameNCF.Text = ""
            txtBaseNCF.Text = ""
            lblBaseNCF.Visible = False
            txtBaseNCF.Visible = False
            txtValueIVANCF.Text = ""
            txtValueICANCF.Text = ""
            txtValueReteIVANCF.Text = ""
            txtValueRETNCF.Text = ""
            chkIVANCF.Checked = False
            chkICANCF.Checked = False
            chkRetIVANCF.Checked = False
            chkRETNCF.Checked = False
            cboIVANCF.Enabled = False
            cboRetefuente.Enabled = False
            cboReteIca.Enabled = False
            txtValueIVANCF.Enabled = False
            txtValueICANCF.Enabled = False
            txtValueRETNCF.Enabled = False
            txtValueReteIVANCF.Enabled = False
            chkSinReferenciaNCF.Enabled = False

            m_LocationR = New Point(5, 20)
        End Function
        Private Sub btnCancelO_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelO.Click
            'lblValuenote.Visible = False
            'txtValueRegis.Visible = False
            ''''picConceptNote.Controls.Clear()
            cmbTypeConceptNc.Text = ""
            'txtValueRegis.Text = ""
            m_LocationR = New Point(5, 20)
        End Sub

        Private Sub btnAddIemO_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddIemO.Click
            Dim ValueRegis As Decimal

            If txtSupplierDoc.Enabled Then
                If txtSupplierDoc.Tag = 0 Then
                    MessageBox.Show("Debe seleccionar un proveedor" & vbNewLine &
                    "El concepto seleccionado requiere datos del proveedor para su contabilizacion", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Exit Sub
                End If
            End If

            If txtValueRegis.Text = "" Then
                MessageBox.Show("No hay datos para agregar", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                If txtIdentification.Text = "" Or cboCoin.Text = "" Then
                    MessageBox.Show("Falta incluir dato de Moneda o Código de Cliente", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    If txtValueRegis.Text = 0 Then
                        MessageBox.Show("Falta incluir Valores", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Else

                        Dim drNoteC As DataRow
                        drNoteC = dsOtherNotec.Tables("OtherNotes").NewRow
                        drNoteC.Item("Tipo") = cmbTypeConceptNc.Text
                        ''drNoteC.Item("Valor") = txtValueRegis.Text
                        drNoteC.Item("Valor") = Format(CDec(txtValueRegis.Text * intSigno), "###,###,###.00")

                        're
                        If chkIVA.Checked Then
                            drNoteC.Item("IVA") = cboIVA.Text
                            drNoteC.Item("ValorIVA") = Format(CDec(txtValueIVA.Text * intSigno), "###,###,###.00")
                        Else
                            drNoteC.Item("IVA") = ""
                            drNoteC.Item("ValorIVA") = ""

                        End If
                        dsOtherNotec.Tables("OtherNotes").Rows.Add(drNoteC)
                        lblValueNoteTo.Visible = True
                        txtValueNotaTo.Visible = True

                        If chkIVA.Checked Then
                            ValueRegis = (txtValueRegis.Text * intSigno) + (txtValueIVA.Text * intSigno)
                        Else
                            ValueRegis = (txtValueRegis.Text * intSigno)
                        End If

                        TotalNoteO = TotalNoteO + ValueRegis
                        'txtValueNotaTo.Text = TotalNoteO
                        txtValueNotaTo.Text = Format(TotalNoteO, "###,###,###.00")

                        ' Se deshabilita encabezado de nota
                        txtIdentification.Enabled = False
                        btnCustomerSearch.Enabled = False
                        cboCoin.Enabled = False
                        dtpDateNoteO.Enabled = False
                        ' Se habilita botones de Grabar y Cancelar
                        btnSaveOtherNoteC.Enabled = True
                        btnCancelNote.Enabled = True
                        If Len(Trim(txtBase.Text)) <> 0 Then
                            ValueBase = txtBase.Text * intSigno
                        Else
                            ValueBase = 0
                        End If
                        If ValueBase > 0 Then
                            txtBase.Text = Format(ValueBase, "###,###,###.00")
                        End If

                        'Me.cmbDestinoO.SelectedIndex = "0"
                        'Me.cmbDestinoO.DisplayMember = "0"
                        Call SaveNoteDetail()
                        Call LoadOtherNote()
                        Call ClearOtherNote()
                        ConceptElectronic = mintConceptElectronic
                        mintTotalConcepts = mintTotalConcepts + 1

                        'DR Se valida si ConceptElectronic = 1 (concepto fiscal) se habilita el check de sin referencia
                        If mintIsConceptElectronic = 1 Then
                            chkSinReferencia.Enabled = True
                        End If

                    End If

                End If
            End If
        End Sub

        Private Function SaveNoteDetail()
            Dim drSettlements() As DataRow
            Dim drSettlement As DataRow
            Dim valTar As Object
            drSettlements = dsLoadTypeNote.Tables(1).Select("ConceptID=" & cmbTypeConceptNc.SelectedValue)

            Dim drNote As DataRow
            drNote = dsNoteDetail.Tables(0).NewRow
            drNote.Item("Valor") = CDec(txtValueRegis.Text) * intSigno
            drNote.Item("DebitCreditNoteId") = 0
            drNote.Item("NoteCauseId") = 4
            drNote.Item("ConceptId") = cmbTypeConceptNc.SelectedValue
            drNote.Item("SettlementId") = 0
            If chkIVA.Checked = False Then
                drNote.Item("TaxId") = 0
                drNote.Item("TaxValue") = 0
            Else
                drNote.Item("TaxId") = cboIVA.SelectedValue
                drNote.Item("TaxValue") = Convert.ToDecimal(txtValueIVA.Text)
            End If



            If txtSupplierDoc.Enabled Then
                drNote.Item("ThirdPartyId") = txtSupplierDoc.Tag
            End If

            If Len(Trim(txtBase.Text)) <> 0 Then
                drNote.Item("Base") = ValueBase
            Else
                drNote.Item("Base") = 0
            End If
            dsNoteDetail.Tables("Items").Rows.Add(drNote)




            'Dim dtTax As New DataTable
            'Dim drTaxTemp As DataRow

            'dtTax.Columns.Add("Id", System.Type.GetType("System.Int32"))
            'dtTax.Columns.Add("Value", System.Type.GetType("System.Int32"))
            'dtTax.Columns.Add("TaxId", System.Type.GetType("System.Int32"))

            'dtTax.TableName = "Tax" & IndiceIt


            'drTaxTemp = dtTax.NewRow

            'drTaxTemp.Item(0) = cboIVA.SelectedValue
            'drTaxTemp.Item(1) = CInt(txtValueIVA.Text)
            ''drTaxTemp.Item(2) = CInt(Mid(oTextControl.name, 7))
            'dtTax.Rows.Add(drTaxTemp)

            'TaxesTicket.Tables.Add(dtTax)


        End Function
        Private Function SaveNoteDetailNCF()
            Dim drSettlements() As DataRow
            Dim drSettlement As DataRow
            Dim valTar As Object
            drSettlements = dsLoadTypeNote.Tables(1).Select("ConceptID=" & cmbTypeConceptOtherNCF.SelectedValue)

            Dim drNote As DataRow
            drNote = dsNoteDetail.Tables(0).NewRow
            drNote.Item("Valor") = CDec(txtFare.Text) * intSigno
            drNote.Item("DebitCreditNoteId") = 0
            drNote.Item("NoteCauseId") = 4
            drNote.Item("ConceptId") = cmbTypeConceptOtherNCF.SelectedValue
            drNote.Item("SettlementId") = 0
            If chkIVANCF.Checked = False Then
                drNote.Item("TaxId") = 0
                drNote.Item("TaxValue") = 0
            Else
                drNote.Item("TaxId") = cboIVANCF.SelectedValue
                drNote.Item("TaxValue") = Convert.ToDecimal(txtValueIVANCF.Text)
            End If

            If chkRETNCF.Checked = False Then
                drNote.Item("RetTaxId") = 0
                drNote.Item("RetTaxValue") = 0
            Else
                drNote.Item("RetTaxId") = cboRetefuente.SelectedValue
                drNote.Item("RetTaxValue") = Convert.ToDecimal(txtValueRETNCF.Text)
            End If

            If chkICANCF.Checked = False Then
                drNote.Item("ICATaxId") = 0
                drNote.Item("ICATaxValue") = 0
            Else
                drNote.Item("ICATaxId") = cboReteIca.SelectedValue
                drNote.Item("ICATaxValue") = Convert.ToDecimal(txtValueICANCF.Text)
            End If

            If chkRetIVANCF.Checked = False Then
                drNote.Item("RetIVATaxId") = 0
                drNote.Item("RetIVATaxValue") = 0


            Else
                drNote.Item("RetIVATaxId") = cboReteIva.SelectedValue
                drNote.Item("RetIVATaxValue") = Convert.ToDecimal(txtValueReteIVANCF.Text)
            End If



            If txtSupplierDocNCF.Enabled Then
                drNote.Item("ThirdPartyId") = txtSupplierDocNCF.Tag
            End If

            If Len(Trim(txtBaseNCF.Text)) <> 0 Then
                drNote.Item("Base") = ValueBase
            Else
                drNote.Item("Base") = 0
            End If
            dsNoteDetail.Tables("Items").Rows.Add(drNote)
        End Function

        Private Sub btnCancelNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelNote.Click
            Me.Finalize()
        End Sub

        Private Sub btnSaveOtherNoteC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveOtherNoteC.Click

            If txtValueNotaTo.Text <= 0 Then
                MessageBox.Show("El valor de la Nota no pueder ser Cero o Negativo !! . Por favor Revise los datos ingresados" & vbNewLine &
                " ", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If

            If Len(Me.vlrTasa.Text) = 0.0 Then
                MessageBox.Show("Debe digitar la TRM.", "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            ElseIf CDec(Me.vlrTasa.Text) = 0.0 Then
                MessageBox.Show("Debe digitar la TRM.", "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            Else
                Dim frmDoc As frmAfectaFacturas2
                Dim drNoteC As DataRow
                frmDoc = New frmAfectaFacturas2
                frmDoc.blnFactura = True
                frmDoc.NoteValue = CDec(TotalNoteO)
                frmDoc.NoteCause = 4
                frmDoc.Customerid = lblNameCustomer.Tag
                frmDoc.NameCustomer = lblNameCustomer.Text
                frmDoc.DateNote = dtpDateNoteO.Value
                frmDoc.IdThirparty = intThirdPartyID
                frmDoc.CoinIata = cboCoin.Text

                frmDoc.Ticket = dsNoteDetail.Tables("Items")
                frmDoc.Base = ValueBase
                frmDoc.TRM = vlrTasa.Text
                frmDoc.IsElectronic = IIf(ConceptElectronic = 0, 0, 1)
                frmDoc.LoadDoc(IIf((ConceptElectronic = 0), False, IIf((alkosto), False, True)))
                frmDoc.IdTypeEB = mintConceptElectronic
                'CJAramillo [EB] 18/01/2018 
                frmDoc.OneBilling = IIf((ConceptElectronic = 0), False, IIf((alkosto), False, True))

                'CJaramillo Se indica si posee asociada una factura electronica
                frmDoc.IsAssociatedInvoiceEB = associatedInvoiceEB

                'frmDoc.Show()
                If chkSinReferencia.Checked And frmDoc.IsElectronic = 1 Then

                    If (frmDoc.CountTableInvoice() >= 0 And ConceptElectronic <> 0 And frmDoc.IsElectronic = 1) Then
                        frmDoc.Show()
                        RaiseEvent Desechar(Me.tagID)
                        Me.Dispose()
                        frmDoc.SinReferencia = True
                    End If
                    'frmDoc.IsElectronic = 1



                ElseIf (frmDoc.CountTableInvoice() > 0 And ConceptElectronic <> 0) Or alkosto Or ConceptElectronic = 0 Then
                    frmDoc.Show()
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
                Else
                    frmDoc.Hide()
                    frmDoc.Dispose()
                    MessageBox.Show("El usuario no posee facturas fiscales para generar la nota.", "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                'RaiseEvent Desechar(Me.tagID)
                'Me.Dispose()

            End If
        End Sub

        Private Sub btnCancelRee_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelRee.Click
            Me.Finalize()
        End Sub

        Private Sub btnFindSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindSupplier.Click
            Dim objSupplier As New Suppliers.clsSuppliers
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 2
            ofrmSearch.LastName = False
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objSupplier = ofrmSearch.Supplier
                txtSupplierA.Text = objSupplier.AmadeusIataCode
                txtnmSupplier.Text = ofrmSearch.ThirdPartyName
                txtSupplierA.Tag = objSupplier.ID
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub btnSupplierFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindSupplier.Click, btnSupplierFind.Click
            Dim objSupplier As New Suppliers.clsSuppliers
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 2
            ofrmSearch.LastName = False
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objSupplier = ofrmSearch.Supplier
                txtSupplier.Text = objSupplier.AmadeusIataCode
                txtnmSupplierR.Text = ofrmSearch.ThirdPartyName
                txtSupplier.Tag = objSupplier.ID
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub grdDetailNote_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdDetailNote.Click
            Dim drItem As DataRow
            Dim drRows() As DataRow
            Dim idConcep As Integer
            Dim strAereo As String
            Dim strSerie As String
            Dim strNumbe As String
            Dim intFare As Decimal
            Dim txtTotal As Decimal
            intFare = grdDetailNote.TableStyles(1).GridColumnStyles(5).MappingName = "Value"
            grItems.Text = "Conceptos ingresados"

            If mConcept = 2 Or mConcept = 3 Or mConcept = 1 Then
                If dsNote.Tables(0).Rows.Count > 0 Then
                    idConcep = dsNote.Tables(0).Rows(grdDetailNote.CurrentCell.RowNumber).Item("DetailId")
                    drRows = dsNote.Tables(1).Select("DetailId=" & idConcep)


                    grItems.Controls.Clear()
                    grInvoice.DataSource = dsNote.Tables(2)
                    grInvoice.TableStyles(0).MappingName = dsNote.Tables(2).TableName
                    grInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "Documento"
                    grInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "InvoiceNumber"
                    grInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "Value"

                    Dim m_Location = New Point(15, 50)
                    Dim lblTarifa As New Label

                    lblTarifa.Text = "Tarifa :"
                    lblTarifa.Location = New Point(15, 25)
                    lblTarifa.Size = New Size(105, lblTarifa.Height)
                    grItems.Controls.Add(lblTarifa)
                    Dim txtTarifa As New TextBox

                    txtTarifa.Text = drRows(0).Item("FareWithTaxes")
                    txtTarifa.Text = Format(CDec(txtTarifa.Text), "###,###,###.00")
                    txtTotal = CDec(txtTarifa.Text)
                    txtTarifa.Name = "Tarifa"
                    txtTarifa.Location = New Point(175, 25)
                    txtTarifa.ReadOnly = True
                    txtTarifa.TextAlign = HorizontalAlignment.Right
                    grItems.Controls.Add(txtTarifa)


                    For Each drItem In drRows
                        Dim lblItem As New Label
                        lblItem.Text = drItem.Item("Name") & ":"
                        lblItem.Name = "lblTax" & drItem.Item("Name")
                        lblItem.Location = New Point(m_Location.X, m_Location.Y)
                        lblItem.Size = New Size(150, lblItem.Height)
                        grItems.Controls.Add(lblItem)

                        Dim txtItem As New TextBox
                        txtItem.Text = drItem.Item("Value")
                        txtItem.Text = Format(Val(txtItem.Text), "###,###,###.00")
                        txtItem.Name = "txtTax" & drItem.Item("Value")
                        txtItem.Location = New Point(m_Location.X + 160, m_Location.Y)
                        txtItem.Size = New Size(100, txtItem.Height)
                        txtItem.ReadOnly = True
                        txtItem.TextAlign = HorizontalAlignment.Right
                        txtItem.Text.Format("000,000,000.00")
                        'If mConcept = 2 Then
                        'txtTarifa.Text = Val(txtTarifa.Text) - Val(txtItem.Text)
                        'Else
                        txtTarifa.Text = txtTarifa.Text
                        ' End If
                        txtTarifa.TextAlign = HorizontalAlignment.Right
                        txtTarifa.Text.Format("000,000,000.00")
                        grItems.Controls.Add(txtItem)
                        m_Location.Y += txtItem.Height + 5

                    Next
                End If
            Else

                idConcep = dsNote.Tables(0).Rows(grdDetailNote.CurrentCell.RowNumber).Item("ConceptId")
                drRows = dsNote.Tables(1).Select("ConceptId=" & idConcep)
                grItems.Controls.Clear()
                grInvoice.DataSource = dsNote.Tables(2)
                grInvoice.TableStyles(0).MappingName = dsNote.Tables(2).TableName
                grInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "Documento"
                grInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "InvoiceNumber"
                grInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "Value"
                ' 
                Dim m_Location = New Point(15, 50)
                For Each drItem In drRows
                    Dim lblItem As New Label
                    lblItem.Text = drItem.Item("Description") & ":"
                    lblItem.Name = "lblTax" & drItem.Item("Description")
                    lblItem.Location = New Point(m_Location.X, m_Location.Y)
                    lblItem.Size = New Size(105, lblItem.Height)
                    grItems.Controls.Add(lblItem)

                    Dim txtItem As New TextBox
                    txtItem.Text = drItem.Item("Valor")
                    txtItem.Name = "txtTax" & drItem.Item("Valor")
                    txtItem.Location = New Point(m_Location.X + 105, m_Location.Y)
                    txtItem.Size = New Size(100, txtItem.Height)
                    txtItem.ReadOnly = True
                    txtItem.TextAlign = HorizontalAlignment.Right
                    grItems.Controls.Add(txtItem)
                    m_Location.Y += txtItem.Height + 5

                Next
            End If

        End Sub

        Private Sub grdListNotes_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListNotes.Click
            If Not IsNothing(Me.grdListNotes.CurrentCell) And Me.grdListNotes.VisibleRowCount > 0 Then
                mintNotesID = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 0)
                mstrNoteN = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 1)
                mDate = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 3)
                mstrNameF = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 5)
                mstrNameL = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 6)
                mstrDocum = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 7)
                mConcept = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("NoteCauseId")
                intSuc = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 9)
                '''Me.tabListDetail.SelectedTab = Me.tbViewDetailNote
                Call ClearDetailsNote()
                '''Call mLoadNotes()
            End If
        End Sub

        Private Sub btImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btImprimir.Click

            Dim enResult As Windows.Forms.DialogResult
            Dim ofrmPrintRC As FrmPrintNotes
            Dim RCNumber As String
            Dim pref As String = ""
            Dim dr1() As DataRow
            Dim InitNote As String
            Dim FinalNote As String
            Dim otConcep As String
            Dim IdNote As Integer
            Dim ImpOrg As Boolean
            Dim IdSucu As Integer

            ImpOrg = Me.chkOriginal.CheckState
            If grdListNotes.VisibleRowCount > 0 Then

                enResult = MessageBox.Show("Desea imprimir un rango de Notas crédito?" & vbNewLine &
                   "En caso contrario se imprimira la nota crédito actual", "Impresion Notas crédito", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                IdNote = grdListNotes.Item(grdListNotes.CurrentRowIndex, 0)

                If enResult = DialogResult.Yes Then 'Rango de Datos

                    ofrmPrintRC = New FrmPrintNotes
                    ofrmPrintRC.RangoAg = True
                    ofrmPrintRC.ShowDialog()
                    pref = IIf(Not ofrmPrintRC.Prefix.Equals("' '"), ofrmPrintRC.Prefix, "")
                    If ofrmPrintRC.Ok Then

                        dr1 = dsNoteCause.Tables(0).Select("NoteNumber=" & "'" & pref & ofrmPrintRC.InitialNumber & "'", "", DataViewRowState.CurrentRows)

                        If dr1.GetLength(0) > 0 Then
                            otConcep = dr1(0).Item(7)
                        Else
                            dr1 = dsNoteCause.Tables(0).Select("NoteNumber=" & "'" & pref & ofrmPrintRC.EndNumber & "'", "", DataViewRowState.CurrentRows)

                            If dr1.GetLength(0) > 0 Then
                                otConcep = dr1(0).Item(7)
                            End If
                        End If

                        PrintNote(ofrmPrintRC.InitialNumber, ofrmPrintRC.EndNumber, otConcep, IdNote, ImpOrg, ofrmPrintRC.intTravelAgencyBranchID, Trim(ofrmPrintRC.Prefix))

                    End If

                Else 'Recibo Especifico

                    If Not IsNothing(grdListNotes.CurrentCell) Then
                        RCNumber = grdListNotes.Item(grdListNotes.CurrentCell.RowNumber, 1)
                        pref = grdListNotes.Item(grdListNotes.CurrentCell.RowNumber, 11)
                        ofrmPrintRC = New FrmPrintNotes

                        With ofrmPrintRC
                            .InitialNumber = RCNumber
                            .Prefix = pref
                            .TextPrefix.Text = pref
                            .TextPrefix.ReadOnly = True
                            .CheckWithoutPrefix.Enabled = False
                            .txtFromNumber.ReadOnly = True
                            .EndNumber = RCNumber
                            .txttoNumber.ReadOnly = True
                            .RangoAg = False
                        End With


                        ofrmPrintRC.Refresh()
                        ofrmPrintRC.ShowDialog()

                        If ofrmPrintRC.Ok Then
                            IdSucu = grdListNotes.Item(grdListNotes.CurrentCell.RowNumber, 9)
                            InitNote = ofrmPrintRC.InitialNumber
                            FinalNote = ofrmPrintRC.EndNumber
                            otConcep = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("Tipo")
                            otConcep = grdListNotes.Item(grdListNotes.CurrentRowIndex, 2)
                            PrintNote(InitNote, FinalNote, otConcep, IdNote, ImpOrg, IdSucu, "' '")
                        End If
                    Else
                        MessageBox.Show("No se encontro la nota seleccionada", "Impresion de notas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    End If
                End If
            End If

        End Sub

        Private Function PrintNote(ByVal InitNote As String, ByVal FinalNote As String, ByVal otConcep As String, ByVal IdNote As Integer, ByVal bOriginal As Boolean, ByVal IdAgency As Integer, ByVal prefix As String)
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField 'SR
            Dim objfrmReportView As frmReportView 'SR
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table ' SR
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo ' SR
            Dim objDatabase2 As New DataBaseCompV2.clsDbOperation
            Dim strReportPath As String = "                                                                    "
            Dim strReportName As String = "                                                                    "
            Dim intDefaultReport As Integer
            Dim oNotesToQR As New Billing.clsNote
            If ValidatePrint(InitNote, FinalNote, gintTravelAgencyBranchID, prefix) Then


                oNotesToQR.UdlFileName = gstrBackOfficeUDLName
                oNotesToQR.createQRtoprint(IIf(Not prefix.Equals("' '"), prefix, "") + InitNote, IIf(Not prefix.Equals("' '"), prefix, "") + FinalNote, IdAgency)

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

                        rptReport.SetParameterValue("NotaInicial", InitNote)
                        rptReport.SetParameterValue("NotaFinal", FinalNote)
                        'epiraneque se bloquea la siguiente instrucción para permitir imprimir
                        '           notas crédito de otras sucursales
                        rptReport.SetParameterValue("BranchID", IdAgency)
                        'epiraneque Control impresión nota crédito original o copia, 13/09/2006
                        rptReport.SetParameterValue("Original", bOriginal)
                        rptReport.SetParameterValue("Manual", Me.impManual)
                        'rptReport.SetParameterValue("NoteIdDetail", IdNote)
                        rptReport.SetParameterValue("picturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                        rptReport.SetParameterValue("prefix", prefix)
                        'rptReport.SetParameterValue("NoteId", IdNote)
                        'rptReport.SetParameterValue("MontoLetras", MontoLetras)
                    Else
                        rptReport.SetParameterValue("NotaInicial", InitNote)
                        rptReport.SetParameterValue("NotaFinal", FinalNote)
                        'epiraneque se bloquea la siguiente instrucción para permitir imprimir
                        '           notas crédito de otras sucursales
                        rptReport.SetParameterValue("BranchID", IdAgency)
                        'epiraneque Control impresión nota crédito original o copia, 13/09/2006
                        rptReport.SetParameterValue("Original", bOriginal)
                        rptReport.SetParameterValue("Manual", Me.impManual)
                        rptReport.SetParameterValue("picturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                        rptReport.SetParameterValue("prefix", prefix)
                        'rptReport.SetParameterValue("NoteId", IdNote)
                        'rptReport.SetParameterValue("NoteIdDetail", IdNote)
                        'rptReport.SetParameterValue("MontoLetras", MontoLetras)

                    End If

                    'Dim objfrmReportView As frmReportView
                    'objfrmReportView = New frmReportView
                    'objfrmReportView.MdiParent = Me.MdiParent
                    'objfrmReportView.Source = rptReport

                    'objfrmReportView.Show()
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
            End If
        End Function

        Private Function ValidatePrint(initNote As String, finalNote As String, gintTravelAgencyBranchID As Integer, prefix As String) As Boolean
            Dim ds As New DataSet
            Dim message As String = ""
            Dim Res As Boolean = True
            Dim clsnotes As New Billing.clsNote With {
            .UdlFileName = gstrBackOfficeUDLName
          }
            ds = clsnotes.ValidateNotesPrint(initNote, finalNote, gintTravelAgencyBranchID, prefix)
            If ds.Tables(0).Rows.Count > 0 Then
                For Each dr As DataRow In ds.Tables(0).Rows
                    message += dr("NoteNumber").ToString() + ", "
                Next

                MsgBox("No es posible visualizar el documento " + message + " documento sin respuesta")
                Res = False
            End If

            Return Res
        End Function

        '   
        ' Function PrintDocument
        ' Obj: Obtener la vista preliminar del reporte a imprimir 
        ' report: Reporte a imprimir
        '

        Private Function PrintDocument(ByVal Report As Integra_Report.Integra_report.ReportDocument)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String

            Me.PrintViewer.ReportSource = Report
            Me.PrintViewer.ParameterFieldInfo = Report.ParameterFields
            Me.PrintViewer.DisplayToolbar = True
            Me.tabListDetail.SelectedTab = Me.TabPrint
            Me.Refresh()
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

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click
            If mintNotesID <> 0 And Me.tabListDetail.SelectedTab.Name = "tbViewDetailNote" Then
                mLoadNotes()
            End If
        End Sub

        Private Sub btnLoad_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click
            Call LoadReemTkt() '' Carga Reembolsos
        End Sub

        Private Sub txtSupplier_LostFocus1(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSupplier.LostFocus
            If Len(Me.txtSupplier.Text) > 0 Then
                Dim drSupplier As DataRow
                Dim bExiste As Boolean
                Try

                    For Each drSupplier In dsListSuppliers.Tables(0).Rows
                        If Not IsDBNull(drSupplier.Item("AmadeusIataCode")) Then
                            If txtSupplier.Text = CStr(drSupplier.Item("AmadeusIataCode")) Then
                                bExiste = True
                                txtnmSupplierR.Text = drSupplier.Item("FirstName")
                                txtSupplier.Tag = drSupplier.Item("ID")
                                Exit For
                            End If
                        End If
                    Next
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try

                If Not bExiste Then
                    MessageBox.Show("Proveedor no existe", "Reembolso tiquete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    txtSupplier.Text = ""
                    Call hbControlsr(False)   ' Llama Funcion para deshabilitar controles en formulario
                Else
                    Call hbControlsr(True)   ' Llama Funcion para habilitar controles en formulario
                End If
            End If
        End Sub

        Private Sub btnSupplierFind_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim objSupplier As New Suppliers.clsSuppliers
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 2
            ofrmSearch.LastName = False
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objSupplier = ofrmSearch.Supplier
                txtSupplier.Text = objSupplier.AmadeusIataCode
                txtnmSupplierR.Text = ofrmSearch.ThirdPartyName
                txtSupplier.Tag = objSupplier.ID
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub txtNumber_KeyPress1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
            If (Asc(e.KeyChar)) = 13 Then '' Reembolso
                If btnLoad.Enabled = True Then
                    Call LoadReemTkt()
                End If
            End If
        End Sub

        Private Sub cboCoin_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCoin.SelectedIndexChanged
            If cboCoin.Text = "USD" Then
                ''lblTasa.Visible = True
                ''vlrTasa.Visible = True
            End If
        End Sub

        Private Sub loadTRM()
            Dim dsState As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparam1 As SqlClient.SqlParameter


            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objParameters = New Collection

            AddParameter("@trmDate", DbType.DateTime, dtpDateNote.Value.ToShortDateString, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@CoinIATACode", DbType.String, "USD", ParameterDirection.Input)
            AddParameter("@TRMVALUE", DbType.Double, 0, ParameterDirection.InputOutput)

            objDatabase.SPName = "sp_LOADTRMAdmin"

            If objDatabase.ExecuteSP(objParameters) Then
                txtTRM.Text = objParameters.Item(objParameters.Count).Value
                txtTRM.Text = Format(CDec(txtTRM.Text), "###,###,###.00")
                txtTRMA.Text = objParameters.Item(objParameters.Count).Value
                txtTRMA.Text = Format(CDec(txtTRMA.Text), "###,###,###.00")
                vlrTasa.Text = objParameters.Item(objParameters.Count).Value
                vlrTasa.Text = Format(CDec(vlrTasa.Text), "###,###,###.00")
                vlrTasaOtherNCF.Text = objParameters.Item(objParameters.Count).Value
                vlrTasaOtherNCF.Text = Format(CDec(vlrTasaOtherNCF.Text), "###,###,###.00")
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Sub

        Private Sub txtValueRegis_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
            txtValueRegis.Text = Format(Val(txtValueRegis.Text), "###,###,###.00") 'Modificacion rfa
        End Sub

        Private Sub cmbTypeConceptNc_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbTypeConceptNc.SelectedIndexChanged
            ''Dim intConceptId As Integer
            Dim signo As String
            Const SUPPLIERCONCEPTS_TABLE As Int16 = 2
            Dim drRows As DataRow()
            Dim drRowsSig As DataRow()

            txtValueRegis.Text = ""
            txtValueIVA.Text = ""
            intConceptId = cmbTypeConceptNc.SelectedValue
            drRows = dsLoadTypeNote.Tables(SUPPLIERCONCEPTS_TABLE).Select("ConceptId=" & intConceptId)
            drRowsSig = dsLoadTypeNote.Tables(0).Select("ConceptId=" & intConceptId)


            If drRowsSig.GetLength(0) > 0 Then
                signo = drRowsSig(0).Item("Sign")
                intSigno = signo & "1"
                mintIsConceptElectronic = CInt(IIf(CBool(drRowsSig(0).Item("IsElectronic")) = True, 1, 0))
                mintConceptElectronic = drRowsSig(0).Item("ConceptElectronic")
            End If

            If mintTotalConcepts > 0 Then

                If mintIsConceptElectronic = 0 And ConceptElectronic = 0 Then
                    txtValueRegis.Enabled = True
                Else
                    If mintConceptElectronic = ConceptElectronic Then
                        txtValueRegis.Enabled = True
                    Else
                        txtValueRegis.Enabled = False
                        MessageBox.Show("Todos los conceptos de la nota deben tener el mismo concepto electronico.  Por favor verifique su configuracion", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
            End If


            If drRows.GetLength(0) > 0 Then

                Select Case drRows(0).Item("ThirdPartyTypeID")
                    Case 1
                        strTexto = "Clientes"
                        intDato = 1
                    Case 2
                        strTexto = "Proveedores"
                        intDato = 2
                    Case 3
                        strTexto = "Tiqueteadores"
                        intDato = 3
                    Case 4
                        strTexto = "Vendedores"
                        intDato = 4
                    Case 5
                        strTexto = "Empleados Administrativos"
                        intDato = 5
                End Select
                txtSupplierDoc.Text = ""
                txtSupplierName.Text = ""
                txtSupplierDoc.Enabled = True
                txtSupplierName.Enabled = True
                cmdSearchSupplier.Enabled = True
            Else
                txtSupplierDoc.Text = ""
                txtSupplierName.Text = ""
                txtSupplierDoc.Enabled = False
                txtSupplierName.Enabled = False
                cmdSearchSupplier.Enabled = False
            End If
            LoadBaseAccounts()

        End Sub

        Private Sub cmbTypeConceptOtherNC_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            'Dim intConceptId As Integer
            Dim signo As String
            Const SUPPLIERCONCEPTS_TABLE As Int16 = 2
            Dim drRows As DataRow()
            Dim drRowsSig As DataRow()

            txtValueRegis.Text = ""
            txtValueIVA.Text = ""
            intConceptId = cmbTypeConceptOtherNCF.SelectedValue
            drRows = dsLoadTypeNote.Tables(SUPPLIERCONCEPTS_TABLE).Select("ConceptId=" & intConceptId)
            drRowsSig = dsLoadTypeNote.Tables(0).Select("ConceptId=" & intConceptId)


            If drRowsSig.GetLength(0) > 0 Then
                signo = drRowsSig(0).Item("Sign")
                intSigno = signo & "1"
                mintIsConceptElectronic = CInt(IIf(CBool(drRowsSig(0).Item("IsElectronic")) = True, 1, 0))
                mintConceptElectronic = drRowsSig(0).Item("ConceptElectronic")
            End If

            If mintTotalConcepts > 0 Then

                If mintIsConceptElectronic = 0 And ConceptElectronic = 0 Then
                    txtValueRegis.Enabled = True
                Else
                    If mintConceptElectronic = ConceptElectronic Then
                        txtValueRegis.Enabled = True
                    Else
                        txtValueRegis.Enabled = False
                        MessageBox.Show("Todos los conceptos de la nota deben tener el mismo concepto electronico.  Por favor verifique su configuracion", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
            End If


            If drRows.GetLength(0) > 0 Then

                Select Case drRows(0).Item("ThirdPartyTypeID")
                    Case 1
                        strTexto = "Clientes"
                        intDato = 1
                    Case 2
                        strTexto = "Proveedores"
                        intDato = 2
                    Case 3
                        strTexto = "Tiqueteadores"
                        intDato = 3
                    Case 4
                        strTexto = "Vendedores"
                        intDato = 4
                    Case 5
                        strTexto = "Empleados Administrativos"
                        intDato = 5
                End Select
                txtSupplierDoc.Text = ""
                txtSupplierName.Text = ""
                txtSupplierDoc.Enabled = True
                txtSupplierName.Enabled = True
                cmdSearchSupplier.Enabled = True
            Else
                txtSupplierDoc.Text = ""
                txtSupplierName.Text = ""
                txtSupplierDoc.Enabled = False
                txtSupplierName.Enabled = False
                cmdSearchSupplier.Enabled = False
            End If
            LoadBaseAccounts()

        End Sub

        Private Sub LoadBaseAccounts()
            Dim dsState As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparam1 As SqlClient.SqlParameter

            Dim Consulta As Int64

            Consulta = 0
            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@ConceptId", DbType.Int64, intConceptId, ParameterDirection.Input)
            AddParameter("@Consulta", DbType.Int64, Consulta, ParameterDirection.InputOutput)

            objDatabase.SPName = "SP_LOAD_ACCOUNT_BASE"


            If objDatabase.ExecuteSP(objParameters) Then
                Consulta = objParameters.Item(2).Value

                If Consulta = 0 Then
                    lblBase.Visible = False
                    txtBase.Visible = False
                Else
                    lblBase.Visible = True
                    txtBase.Visible = True
                End If
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Sub
        Private Sub LoadBaseAccountsNCF()
            Dim dsState As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparam1 As SqlClient.SqlParameter

            Dim Consulta As Int64

            Consulta = 0
            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@ConceptId", DbType.Int64, intConceptId, ParameterDirection.Input)
            AddParameter("@Consulta", DbType.Int64, Consulta, ParameterDirection.InputOutput)

            objDatabase.SPName = "SP_LOAD_ACCOUNT_BASE"


            If objDatabase.ExecuteSP(objParameters) Then
                Consulta = objParameters.Item(2).Value

                If Consulta = 0 Then
                    lblBaseNCF.Visible = False
                    txtBaseNCF.Visible = False
                Else
                    lblBaseNCF.Visible = True
                    txtBaseNCF.Visible = True
                End If
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Sub
        Private Sub SearchSupplier(ByVal tipo As Integer)
            Dim objFormSerachCustomer As New frmCustomerSearch

            'objFormSerachCustomer.SearchName = "Proveedores"
            'objFormSerachCustomer.ThirdPartyTypeID = 2
            objFormSerachCustomer.SearchName = strTexto
            objFormSerachCustomer.ThirdPartyTypeID = intDato

            objFormSerachCustomer.LastName = False

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                Select Case tipo
                    Case 1
                        Select Case intDato

                            Case 1
                                txtSupplierDoc.Tag = objFormSerachCustomer.Customer.ThirdPartyID
                                txtSupplierDoc.Text = objFormSerachCustomer.Customer.ThirdParty.DocumentNumber
                                Me.txtSupplierName.Text = objFormSerachCustomer.ThirdPartyName

                            Case 2
                                txtSupplierDoc.Tag = objFormSerachCustomer.Supplier.ThirdPartyID
                                txtSupplierDoc.Text = objFormSerachCustomer.Supplier.ThirdParty.DocumentNumber
                                Me.txtSupplierName.Text = objFormSerachCustomer.ThirdPartyName
                            Case 3
                                txtSupplierDoc.Tag = objFormSerachCustomer.Employee.ThirdPartyID
                                txtSupplierDoc.Text = objFormSerachCustomer.Employee.ThirdParty.DocumentNumber
                                Me.txtSupplierName.Text = objFormSerachCustomer.ThirdPartyName
                            Case 4
                                txtSupplierDoc.Tag = objFormSerachCustomer.Employee.ThirdPartyID
                                txtSupplierDoc.Text = objFormSerachCustomer.Employee.ThirdParty.DocumentNumber
                                Me.txtSupplierName.Text = objFormSerachCustomer.ThirdPartyName
                            Case 5
                                txtSupplierDoc.Tag = objFormSerachCustomer.ThridPartyID
                                txtSupplierDoc.Text = objFormSerachCustomer.DocumentNumber
                                Me.txtSupplierName.Text = objFormSerachCustomer.ThirdPartyName
                        End Select
                    Case 2
                        Select Case intDato

                            Case 1
                                txtSupplierDocNCF.Tag = objFormSerachCustomer.Customer.ThirdPartyID
                                txtSupplierDocNCF.Text = objFormSerachCustomer.Customer.ThirdParty.DocumentNumber
                                Me.txtSupplierNameNCF.Text = objFormSerachCustomer.ThirdPartyName

                            Case 2
                                txtSupplierDocNCF.Tag = objFormSerachCustomer.Supplier.ThirdPartyID
                                txtSupplierDocNCF.Text = objFormSerachCustomer.Supplier.ThirdParty.DocumentNumber
                                Me.txtSupplierNameNCF.Text = objFormSerachCustomer.ThirdPartyName
                            Case 3
                                txtSupplierDocNCF.Tag = objFormSerachCustomer.Employee.ThirdPartyID
                                txtSupplierDocNCF.Text = objFormSerachCustomer.Employee.ThirdParty.DocumentNumber
                                Me.txtSupplierNameNCF.Text = objFormSerachCustomer.ThirdPartyName
                            Case 4
                                txtSupplierDocNCF.Tag = objFormSerachCustomer.Employee.ThirdPartyID
                                txtSupplierDocNCF.Text = objFormSerachCustomer.Employee.ThirdParty.DocumentNumber
                                Me.txtSupplierNameNCF.Text = objFormSerachCustomer.ThirdPartyName
                            Case 5
                                txtSupplierDocNCF.Tag = objFormSerachCustomer.ThridPartyID
                                txtSupplierDocNCF.Text = objFormSerachCustomer.DocumentNumber
                                Me.txtSupplierNameNCF.Text = objFormSerachCustomer.ThirdPartyName
                        End Select
                End Select


            Else
                Select Case tipo
                    Case 1
                        txtSupplierDoc.Tag = 0
                        txtSupplierDoc.Text = ""
                        Me.txtSupplierName.Text = ""
                    Case 2
                        txtSupplierDocNCF.Tag = 0
                        txtSupplierDocNCF.Text = ""
                        Me.txtSupplierNameNCF.Text = ""
                End Select


            End If

            objFormSerachCustomer = Nothing
        End Sub
        Private Sub cmdSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSupplier.Click
            SearchSupplier(1)
        End Sub

        Private Sub Button4_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            Me.PrintDocument(Me.PrintViewer.ReportSource, PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName)
        End Sub

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub txtBase_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
            txtBase.Text = Format(Val(txtBase.Text), "###,###,###.00")
        End Sub

        Private Sub txtTRM_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim a As String
            a = txtTRM.Text
            a = txtTRMA.Text
        End Sub

        Private Sub txtTRMA_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim a As String
            a = txtTRM.Text
            a = txtTRMA.Text
        End Sub

        Private Sub vlrTasa_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

            vlrTasa.Text = Format(Val(vlrTasa.Text), "###,###,###.00")

        End Sub

        Private Sub txtTRM_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
            txtTRM.Text = Format(CDec(txtTRM.Text), "###,###,###.00")
        End Sub

        Private Sub txtSupplierDoc_Leave(ByVal sender As Object, ByVal e As System.EventArgs)

            Dim objThridParty As New ThirdParties.clsThirdParties
            Dim dsTercero As DataSet

            If Len(txtSupplierDoc.Text) > 2 Then
                Try
                    With objThridParty
                        .UdlFileName = gstrBackOfficeUDLName
                        .TravelAgencyBranchID = gintTravelAgencyBranchID
                        .DocumentNumber = txtSupplierDoc.Text
                        dsTercero = .ListSearch()

                        txtSupplierName.Text = dsTercero.Tables(0).Rows(0).Item(1) & " " & dsTercero.Tables(0).Rows(0).Item(2)
                        txtSupplierDoc.Tag = dsTercero.Tables(0).Rows(0).Item(0)

                    End With

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Finally
                    objThridParty = Nothing
                End Try
            End If

        End Sub

        Private Sub grdListNotes_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdListNotes.Navigate

        End Sub

        Private Sub btnExportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExportar.Click
            Dim _enableOnlyPdf As Boolean = True
            Try
                If (_enableOnlyPdf) Then
                    Dim rptSource As CrystalDecisions.CrystalReports.Engine.ReportDocument
                    rptSource = PrintViewer.ReportSource
                    rptSource.ExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat
                    PrintViewer.ReportSource = rptSource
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
                    Me.PrintViewer.ExportReport()
                End If

            Catch ex As Exception
                MessageBox.Show("Imposible Exportar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub

        Private Sub txtValueIVA_LostFocus(sender As Object, e As EventArgs)
            txtValueIVA.Text = Format(Val(txtValueIVA.Text), "###,###,###.##") 'Modificacion rfa

        End Sub

        Private Sub tabNotesCredit_Click(sender As Object, e As EventArgs) Handles tabNotesCredit.Click

        End Sub

        Private Sub chkIVA_CheckedChanged(sender As Object, e As EventArgs) Handles chkIVA.CheckedChanged
            If chkIVA.Checked = True Then
                If cboIVA.Items.Count <= 0 Then
                    MessageBox.Show("No se cuenta con impuestos tpo IVA asociados a otros productos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    chkIVA.Checked = False
                    cboIVA.Enabled = False
                    txtValueIVA.Enabled = False

                Else
                    chkIVA.Checked = True
                    cboIVA.Enabled = True
                    txtValueIVA.Enabled = True
                End If
            Else

                chkIVA.Checked = False
                cboIVA.Enabled = False
                txtValueIVA.Enabled = False
            End If
        End Sub

        Private Sub rdbtnOtherNoteComision_CheckedChanged(sender As Object, e As EventArgs) Handles rdbtnOtherNoteComision.CheckedChanged
            mintTotalConcepts = 0
            ConceptElectronic = 0
            Me.grpReemNote.Visible = False
            Me.grpAnulTkt.Visible = False
            Me.grpOtherNc.Visible = False
            Me.grpNCF.Visible = True
            Me.tbcNotas.SelectedTab = Me.tbcNotesNCF
            Me.rdbtnAnulTkt.Enabled = False
            Me.rdbtnReemNote.Enabled = False
            Me.rdbtnOtherNote.Enabled = False
            AccountinDocId = 3
            LoadTypesNote()
            LoadCoins()
            loadTRM()
            LoadTaxesNote()
            txtIdentificationNCF.Focus()
        End Sub

        Private Sub btnCustomerSearchOtherNCF_Click(sender As Object, e As EventArgs) Handles btnCustomerSearchOtherNCF.Click
            Dim objCustomer As New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 1
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer

                Dim message As String = ""
                If Not objCustomer.ValidateCustomer(objCustomer.ThirdPartyID, message) Then
                    MessageBox.Show(message, "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    ClearOtherNote()
                    clearCustomer()
                    objCustomer = Nothing
                Else
                    lblNameCustomerNCF.Text = ofrmSearch.ThirdPartyName
                    txtIdentificationNCF.Text = objCustomer.ThirdParty.DocumentNumber
                    lblNameCustomerNCF.Tag = ofrmSearch.CustomerID
                    intThirdPartyID = objCustomer.ThirdPartyID
                End If


            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub cboIVANCF_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboIVANCF.SelectedIndexChanged
            Call CalculateActualTax(False)
        End Sub
        Private Sub CalculateActualTax(ByVal farelostfocus As Boolean)
            Dim Base As Decimal
            Dim Perc As Decimal
            Dim Net As Decimal
            Dim vstype As Int32
            Dim percentdian As Int32

            If Not IsNothing(cboIVANCF.SelectedIndex) And cboIVANCF.SelectedIndex <> -1 Then
                Perc = dvTax.Item(cboIVANCF.SelectedIndex).Item("Percentage")
                Base = dvTax.Item(cboIVANCF.SelectedIndex).Item("Base")


                If vstype = 1 Then
                    If Not farelostfocus Then
                        ValidateVstype(percentdian)
                    End If
                End If
                If IsNumeric(txtFare.Text) Then
                    txtValueIVANCF.Text = Format(CDec((Base * Perc * CDec(txtFare.Text) / 10000) + Net), "###,###,###.00")
                End If
            End If
        End Sub


        Private Sub CalculateActualTaxRET(ByVal farelostfocus As Boolean)
            Dim Base As Decimal
            Dim Perc As Decimal
            Dim Net As Decimal
            Dim vstype As Int32
            Dim percentdian As Int32

            If Not IsNothing(cboRetefuente.SelectedIndex) And cboRetefuente.SelectedIndex <> -1 Then
                Perc = dvTaxRET.Item(cboRetefuente.SelectedIndex).Item("Percentage")
                Base = dvTaxRET.Item(cboRetefuente.SelectedIndex).Item("Base")


                If vstype = 1 Then
                    If Not farelostfocus Then
                        ValidateVstype(percentdian)
                    End If
                End If
                If IsNumeric(txtFare.Text) Then
                    txtValueRETNCF.Text = Format(CDec((Base * Perc * CDec(txtFare.Text) / 10000) + Net), "###,###,###.00")
                End If
            End If
        End Sub
        Private Sub CalculateActualTaxICA(ByVal farelostfocus As Boolean)
            Dim Base As Decimal
            Dim Perc As Decimal
            Dim Net As Decimal
            Dim vstype As Int32
            Dim percentdian As Int32

            If Not IsNothing(cboReteIca.SelectedIndex) And cboReteIca.SelectedIndex <> -1 Then
                Perc = dvTaxICA.Item(cboReteIca.SelectedIndex).Item("Percentage")
                Base = dvTaxICA.Item(cboReteIca.SelectedIndex).Item("Base")


                If vstype = 1 Then
                    If Not farelostfocus Then
                        ValidateVstype(percentdian)
                    End If
                End If
                If IsNumeric(txtFare.Text) Then
                    txtValueICANCF.Text = Format(CDec((Base * Perc * CDec(txtFare.Text) / 10000) + Net), "###,###,###.00")
                End If
            End If
        End Sub
        Private Sub CalculateActualTaxRetIVA(ByVal farelostfocus As Boolean)
            Dim Base As Decimal
            Dim Perc As Decimal
            Dim Net As Decimal
            Dim vstype As Int32
            Dim percentdian As Int32

            If Not IsNothing(cboReteIva.SelectedIndex) And cboReteIva.SelectedIndex <> -1 Then
                Perc = dvTaxRetIVA.Item(cboReteIva.SelectedIndex).Item("Percentage")
                Base = dvTaxRetIVA.Item(cboReteIva.SelectedIndex).Item("Base")


                If vstype = 1 Then
                    If Not farelostfocus Then
                        ValidateVstype(percentdian)
                    End If
                End If
                If IsNumeric(txtFare.Text) Then
                    txtValueReteIVANCF.Text = Format(CDec((Base * Perc * CDec(txtFare.Text) / 10000) + Net), "###,###,###.00")
                End If
            End If
        End Sub
        Private Sub ValidateVstype(ByVal percentid As Int32)

            If percentid <= 0 Then
                msgValidateTax = " El porcentaje confgurado en este impuesto no es válido para la DIAN. "
                MessageBox.Show(msgValidateTax)
            Else
                msgValidateTax = ""
            End If
        End Sub

        Private Sub cboRetefuente_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboRetefuente.SelectedIndexChanged
            CalculateActualTaxRET(False)
        End Sub

        Private Sub cboReteIca_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboReteIca.SelectedIndexChanged
            CalculateActualTaxICA(False)
        End Sub

        Private Sub cmdTxtSearchSupplierNCF_Click(sender As Object, e As EventArgs) Handles cmdTxtSearchSupplierNCF.Click
            SearchSupplier(2)
        End Sub

        Private Sub btnmAddItemONCF_Click(sender As Object, e As EventArgs) Handles btnmAddItemONCF.Click
            Dim ValueRegis As Decimal

            If txtSupplierDocNCF.Enabled Then
                If txtSupplierDocNCF.Tag = 0 Then
                    MessageBox.Show("Debe seleccionar un proveedor" & vbNewLine &
                    "El concepto seleccionado requiere datos del proveedor para su contabilizacion", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Exit Sub
                End If
            End If

            If txtFare.Text = "" Then
                MessageBox.Show("No hay datos para agregar", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                If txtIdentificationNCF.Text = "" Or cboCoinNCF.Text = "" Then
                    MessageBox.Show("Falta incluir dato de Moneda o Código de Cliente", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    If txtFare.Text = 0 Then
                        MessageBox.Show("Falta incluir Valores", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Else

                        Dim drNoteC As DataRow
                        drNoteC = dsOtherNotec.Tables("OtherNotes").NewRow
                        drNoteC.Item("Tipo") = cmbTypeConceptNc.Text
                        ''drNoteC.Item("Valor") = txtValueRegis.Text
                        drNoteC.Item("Valor") = Format(CDec(txtFare.Text * intSigno), "###,###,###.00")

                        're
                        If chkIVANCF.Checked Then
                            drNoteC.Item("IVA") = cboIVA.Text
                            drNoteC.Item("ValorIVA") = Format(CDec(txtValueIVANCF.Text * intSigno), "###,###,###.00")
                        Else
                            drNoteC.Item("IVA") = ""
                            drNoteC.Item("ValorIVA") = ""

                        End If

                        If chkRETNCF.Checked Then
                            drNoteC.Item("RETEFUENTE") = cboRetefuente.Text
                            drNoteC.Item("ValorRETEFUENTE") = Format(CDec(txtValueRETNCF.Text * intSigno), "###,###,###.00")
                        Else
                            drNoteC.Item("RETEFUENTE") = ""
                            drNoteC.Item("ValorRETEFUENTE") = ""

                        End If


                        If chkICANCF.Checked Then
                            drNoteC.Item("ICA") = cboIVANCF.Text
                            drNoteC.Item("ValorICA") = Format(CDec(txtValueICANCF.Text * intSigno), "###,###,###.00")
                        Else
                            drNoteC.Item("ICA") = ""
                            drNoteC.Item("ValorICA") = ""

                        End If
                        If chkRetIVANCF.Checked Then
                            drNoteC.Item("RETEIVA") = cboReteIva.Text
                            drNoteC.Item("ValorRETEIVA") = Format(CDec(txtValueReteIVANCF.Text * intSigno), "###,###,###.00")
                        Else
                            drNoteC.Item("RETEIVA") = ""
                            drNoteC.Item("ValorRETEIVA") = ""

                        End If



                        dsOtherNotec.Tables("OtherNotes").Rows.Add(drNoteC)

                        lblValueNotaNCF.Visible = True
                        txtValueNotaNCF.Visible = True
                        ValueRegis = (txtFare.Text * intSigno)

                        If chkIVANCF.Checked Then
                            ValueRegis = (txtFare.Text * intSigno) + (txtValueIVANCF.Text * intSigno)
                        End If

                        If chkRETNCF.Checked Then
                            ValueRegis += (txtValueRETNCF.Text * intSigno)
                        End If

                        If chkICANCF.Checked Then
                            ValueRegis += (txtValueICANCF.Text * intSigno)
                        End If
                        If chkRetIVANCF.Checked Then
                            ValueRegis += (txtValueReteIVANCF.Text * intSigno)
                        End If

                        TotalNoteO = TotalNoteO + ValueRegis
                        'txtValueNotaTo.Text = TotalNoteO
                        txtValueNotaNCF.Text = Format(TotalNoteO, "###,###,###.00")

                        ' Se deshabilita encabezado de nota
                        txtIdentificationNCF.Enabled = False
                        btnCustomerSearchOtherNCF.Enabled = False
                        cboCoinNCF.Enabled = False
                        dtpDateNoteO.Enabled = False
                        ' Se habilita botones de Grabar y Cancelar
                        btnSaveOtherNoteCNCF.Enabled = True
                        btnCancelNoteNCF.Enabled = True
                        If Len(Trim(txtBaseNCF.Text)) <> 0 Then
                            ValueBase = txtBaseNCF.Text * intSigno
                        Else
                            ValueBase = 0
                        End If
                        If ValueBase > 0 Then
                            txtBaseNCF.Text = Format(ValueBase, "###,###,###.00")
                        End If

                        'Me.cmbDestinoO.SelectedIndex = "0"
                        'Me.cmbDestinoO.DisplayMember = "0"
                        Call SaveNoteDetailNCF()
                        Call LoadOtherNoteNCF()
                        Call ClearOtherNoteNCF()
                        ConceptElectronic = mintConceptElectronic
                        mintTotalConcepts = mintTotalConcepts + 1

                        'DR Se valida si ConceptElectronic = 1 (concepto fiscal) se habilita el check de sin referencia
                        If mintIsConceptElectronic = 1 Then
                            chkSinReferenciaNCF.Enabled = True
                        End If

                    End If

                End If
            End If
        End Sub

        Private Sub chkIVANCF_CheckedChanged(sender As Object, e As EventArgs) Handles chkIVANCF.CheckedChanged
            If chkIVANCF.Checked = True Then
                If cboIVANCF.Items.Count <= 0 Then
                    MessageBox.Show("No se cuenta con impuestos tpo IVA asociados a otros productos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    chkIVANCF.Checked = False
                    cboIVANCF.Enabled = False
                    txtValueIVANCF.Enabled = False

                Else
                    chkIVANCF.Checked = True
                    cboIVANCF.Enabled = True
                    txtValueIVANCF.Enabled = True
                End If
            Else

                chkIVANCF.Checked = False
                cboIVANCF.Enabled = False
                txtValueIVANCF.Enabled = False
            End If
        End Sub

        Private Sub chkRETNCF_CheckedChanged(sender As Object, e As EventArgs) Handles chkRETNCF.CheckedChanged
            If chkRETNCF.Checked = True Then
                If cboIVANCF.Items.Count <= 0 Then
                    MessageBox.Show("No se cuenta con impuestos tipo RETEFUENTE asociados a otros productos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    chkRETNCF.Checked = False
                    cboRetefuente.Enabled = False
                    txtValueRETNCF.Enabled = False

                Else
                    chkRETNCF.Checked = True
                    cboRetefuente.Enabled = True
                    txtValueRETNCF.Enabled = True
                End If
            Else

                chkRETNCF.Checked = False
                cboRetefuente.Enabled = False
                txtValueRETNCF.Enabled = False
            End If
        End Sub

        Private Sub chkICANCF_CheckedChanged(sender As Object, e As EventArgs) Handles chkICANCF.CheckedChanged
            If chkICANCF.Checked = True Then
                If cboReteIca.Items.Count <= 0 Then
                    MessageBox.Show("No se cuenta con impuestos tpo Rete ICA asociados a otros productos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    chkICANCF.Checked = False
                    cboReteIca.Enabled = False
                    txtValueICANCF.Enabled = False

                Else
                    chkICANCF.Checked = True
                    cboReteIca.Enabled = True
                    txtValueICANCF.Enabled = True
                End If
            Else

                chkICANCF.Checked = False
                cboReteIca.Enabled = False
                txtValueICANCF.Enabled = False
            End If
        End Sub

        Private Sub cmbTypeConceptOtherNCF_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTypeConceptOtherNCF.SelectedIndexChanged
            ''Dim intConceptId As Integer
            Dim signo As String
            Const SUPPLIERCONCEPTS_TABLE As Int16 = 2
            Dim drRows As DataRow()
            Dim drRowsSig As DataRow()

            txtFare.Text = ""
            txtValueIVANCF.Text = ""
            txtValueRETNCF.Text = ""
            txtValueICANCF.Text = ""

            intConceptId = cmbTypeConceptOtherNCF.SelectedValue
            drRows = dsLoadTypeNote.Tables(SUPPLIERCONCEPTS_TABLE).Select("ConceptId=" & intConceptId)
            drRowsSig = dsLoadTypeNote.Tables(0).Select("ConceptId=" & intConceptId)


            If drRowsSig.GetLength(0) > 0 Then
                signo = drRowsSig(0).Item("Sign")
                intSigno = signo & "1"
                mintIsConceptElectronic = CInt(IIf(CBool(drRowsSig(0).Item("IsElectronic")) = True, 1, 0))
                mintConceptElectronic = drRowsSig(0).Item("ConceptElectronic")
            End If

            If mintTotalConcepts > 0 Then

                If mintIsConceptElectronic = 0 And ConceptElectronic = 0 Then
                    txtFare.Enabled = True
                Else
                    If mintConceptElectronic = ConceptElectronic Then
                        txtFare.Enabled = True
                    Else
                        txtFare.Enabled = False
                        MessageBox.Show("Todos los conceptos de la nota deben tener el mismo concepto electronico.  Por favor verifique su configuracion", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
            End If


            If drRows.GetLength(0) > 0 Then

                Select Case drRows(0).Item("ThirdPartyTypeID")
                    Case 1
                        strTexto = "Clientes"
                        intDato = 1
                    Case 2
                        strTexto = "Proveedores"
                        intDato = 2
                    Case 3
                        strTexto = "Tiqueteadores"
                        intDato = 3
                    Case 4
                        strTexto = "Vendedores"
                        intDato = 4
                    Case 5
                        strTexto = "Empleados Administrativos"
                        intDato = 5
                End Select
                txtSupplierDocNCF.Text = ""
                txtSupplierNameNCF.Text = ""
                txtSupplierDocNCF.Enabled = True
                txtSupplierNameNCF.Enabled = True
                cmdTxtSearchSupplierNCF.Enabled = True
            Else
                txtSupplierDocNCF.Text = ""
                txtSupplierNameNCF.Text = ""
                txtSupplierDocNCF.Enabled = False
                txtSupplierNameNCF.Enabled = False
                cmdTxtSearchSupplierNCF.Enabled = False
            End If
            LoadBaseAccountsNCF()
        End Sub

        Private Sub btnSaveOtherNoteCNCF_Click(sender As Object, e As EventArgs) Handles btnSaveOtherNoteCNCF.Click
            If txtValueNotaNCF.Text <= 0 Then
                MessageBox.Show("El valor de la Nota no pueder ser Cero o Negativo !! . Por favor Revise los datos ingresados" & vbNewLine &
                " ", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If

            If Len(Me.vlrTasaOtherNCF.Text) = 0.0 Then
                MessageBox.Show("Debe digitar la TRM.", "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            ElseIf CDec(Me.vlrTasaOtherNCF.Text) = 0.0 Then
                MessageBox.Show("Debe digitar la TRM.", "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            Else
                Dim frmDoc As frmAfectaFacturas2
                Dim drNoteC As DataRow
                frmDoc = New frmAfectaFacturas2
                frmDoc.blnFactura = True
                frmDoc.NoteValue = CDec(TotalNoteO)
                frmDoc.NoteCause = 4
                frmDoc.Customerid = lblNameCustomerNCF.Tag
                frmDoc.NameCustomer = lblNameCustomerNCF.Text
                frmDoc.DateNote = dtpDateNoteO.Value
                frmDoc.IdThirparty = intThirdPartyID
                frmDoc.CoinIata = cboCoin.Text

                frmDoc.Ticket = dsNoteDetail.Tables("Items")
                frmDoc.Base = ValueBase
                frmDoc.TRM = vlrTasa.Text
                frmDoc.IsElectronic = IIf(ConceptElectronic = 0, 0, 1)
                frmDoc.LoadDoc(IIf((ConceptElectronic = 0), False, IIf((alkosto), False, True)))
                frmDoc.IdTypeEB = mintConceptElectronic
                'CJAramillo [EB] 18/01/2018 
                frmDoc.OneBilling = IIf((ConceptElectronic = 0), False, IIf((alkosto), False, True))

                'CJaramillo Se indica si posee asociada una factura electronica
                frmDoc.IsAssociatedInvoiceEB = associatedInvoiceEB

                'frmDoc.Show()
                If chkSinReferenciaNCF.Checked And frmDoc.IsElectronic = 1 Then

                    If (frmDoc.CountTableInvoice() >= 0 And ConceptElectronic <> 0 And frmDoc.IsElectronic = 1) Then
                        frmDoc.Show()
                        RaiseEvent Desechar(Me.tagID)
                        Me.Dispose()
                        frmDoc.SinReferencia = True
                    End If
                    'frmDoc.IsElectronic = 1



                ElseIf (frmDoc.CountTableInvoice() > 0 And ConceptElectronic <> 0) Or alkosto Or ConceptElectronic = 0 Then
                    frmDoc.Show()
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
                Else
                    frmDoc.Hide()
                    frmDoc.Dispose()
                    MessageBox.Show("El usuario no posee facturas fiscales para generar la nota.", "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                'RaiseEvent Desechar(Me.tagID)
                'Me.Dispose()

            End If
        End Sub

        Private Sub cboReteIva_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboReteIva.SelectedIndexChanged
            CalculateActualTaxRetIVA(False)
        End Sub

        Private Sub chkRetIVANCF_CheckedChanged(sender As Object, e As EventArgs) Handles chkRetIVANCF.CheckedChanged
            If chkRetIVANCF.Checked = True Then
                If cboReteIva.Items.Count <= 0 Then
                    MessageBox.Show("No se cuenta con impuestos tpo ReteIVA asociados a otros productos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    chkRetIVANCF.Checked = False
                    cboReteIva.Enabled = False
                    txtValueReteIVANCF.Enabled = False

                Else
                    chkRetIVANCF.Checked = True
                    cboReteIva.Enabled = True
                    txtValueReteIVANCF.Enabled = True
                End If
            Else

                chkRetIVANCF.Checked = False
                cboReteIva.Enabled = False
                txtValueReteIVANCF.Enabled = False
            End If
        End Sub
    End Class
End Namespace

