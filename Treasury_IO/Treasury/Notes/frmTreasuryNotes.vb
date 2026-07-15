Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System
Imports System.Drawing.Printing
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class frmTreasuryNotes
        ' Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF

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
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents cmdAnullationNote As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtTotalAmount As System.Windows.Forms.TextBox
        Friend WithEvents dgrConcepts As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents grbOutCome As System.Windows.Forms.GroupBox
        Friend WithEvents lblRCDate As System.Windows.Forms.Label
        Friend WithEvents dtmDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblTRM As System.Windows.Forms.Label
        Friend WithEvents txtTRM As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtSaldo As System.Windows.Forms.TextBox
        Friend WithEvents txtNoteNumber As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents txtFirstName As System.Windows.Forms.TextBox
        Friend WithEvents lblNotaNumber As System.Windows.Forms.Label
        Friend WithEvents cmdSearchThridParty As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboListTreasuryAccounts As System.Windows.Forms.ComboBox
        Friend WithEvents lblAccountNumber As System.Windows.Forms.Label
        Friend WithEvents txtObservation As System.Windows.Forms.TextBox
        Friend WithEvents lblObservation As System.Windows.Forms.Label
        Friend WithEvents lblValue As System.Windows.Forms.Label
        Friend WithEvents btnRemove As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents gbPayments As System.Windows.Forms.GroupBox
        Friend WithEvents grdPayment As System.Windows.Forms.DataGrid
        Friend WithEvents lblCards As System.Windows.Forms.Label
        Friend WithEvents btnDelete As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCheckNumber As System.Windows.Forms.TextBox
        Friend WithEvents lblVoucher As System.Windows.Forms.Label
        Friend WithEvents txtVoucher As System.Windows.Forms.TextBox
        Friend WithEvents cmdAddPayment As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents txtValueToPay As System.Windows.Forms.TextBox
        Friend WithEvents lblPayment As System.Windows.Forms.Label
        Friend WithEvents cboPaymentMethodS As System.Windows.Forms.ComboBox
        Friend WithEvents txtTotalPaymetMethods As System.Windows.Forms.TextBox
        Friend WithEvents lblTotalPaymentAmount As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtValorNota As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn17 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn18 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn19 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn20 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn21 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn22 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn23 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn24 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn25 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn26 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn27 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn28 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn29 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents TabPrintView As System.Windows.Forms.TabPage
        Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Friend WithEvents btnExportar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ButtonSendPrinter As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdPrint As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn30 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTreasuryNotes))
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.cmdPrint = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.cmdAnullationNote = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grdList = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn24 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn25 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn26 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn27 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn28 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn29 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn30 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetail = New System.Windows.Forms.TabPage()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.gbPayments = New System.Windows.Forms.GroupBox()
            Me.grdPayment = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn20 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn21 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn22 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.lblCards = New IntegraMenuUserC.uscLabel()
            Me.btnDelete = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtCheckNumber = New System.Windows.Forms.TextBox()
            Me.lblVoucher = New IntegraMenuUserC.uscLabel()
            Me.txtVoucher = New System.Windows.Forms.TextBox()
            Me.cmdAddPayment = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtValueToPay = New System.Windows.Forms.TextBox()
            Me.lblPayment = New IntegraMenuUserC.uscLabel()
            Me.cboPaymentMethodS = New System.Windows.Forms.ComboBox()
            Me.txtTotalPaymetMethods = New System.Windows.Forms.TextBox()
            Me.lblTotalPaymentAmount = New IntegraMenuUserC.uscLabel()
            Me.txtTotalAmount = New System.Windows.Forms.TextBox()
            Me.grbOutCome = New System.Windows.Forms.GroupBox()
            Me.txtValorNota = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.dgrConcepts = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.lblRCDate = New IntegraMenuUserC.uscLabel()
            Me.dtmDate = New System.Windows.Forms.DateTimePicker()
            Me.lblTRM = New IntegraMenuUserC.uscLabel()
            Me.txtTRM = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtSaldo = New System.Windows.Forms.TextBox()
            Me.txtNoteNumber = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtIdentification = New System.Windows.Forms.TextBox()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.txtFirstName = New System.Windows.Forms.TextBox()
            Me.lblNotaNumber = New IntegraMenuUserC.uscLabel()
            Me.cmdSearchThridParty = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.cboListTreasuryAccounts = New System.Windows.Forms.ComboBox()
            Me.lblAccountNumber = New IntegraMenuUserC.uscLabel()
            Me.txtObservation = New System.Windows.Forms.TextBox()
            Me.lblObservation = New IntegraMenuUserC.uscLabel()
            Me.lblValue = New IntegraMenuUserC.uscLabel()
            Me.btnRemove = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.TabPrintView = New System.Windows.Forms.TabPage()
            Me.ButtonSendPrinter = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.btnExportar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabListDetail.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetail.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.gbPayments.SuspendLayout()
            CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dgrConcepts, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grbOutCome.SuspendLayout()
            Me.TabPrintView.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
            'tabListDetail
            '
            Me.tabListDetail.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.tabListDetail.Controls.Add(Me.tabList)
            Me.tabListDetail.Controls.Add(Me.tabDetail)
            Me.tabListDetail.Controls.Add(Me.TabPrintView)
            Me.tabListDetail.Location = New System.Drawing.Point(0, 54)
            Me.tabListDetail.Multiline = True
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(715, 581)
            Me.tabListDetail.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.cmdPrint)
            Me.tabList.Controls.Add(Me.cmdAnullationNote)
            Me.tabList.Controls.Add(Me.grdList)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(707, 555)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'cmdPrint
            '
            Me.cmdPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdPrint.Image = CType(resources.GetObject("cmdPrint.Image"), System.Drawing.Image)
            Me.cmdPrint.Location = New System.Drawing.Point(661, 492)
            Me.cmdPrint.Name = "cmdPrint"
            Me.cmdPrint.Size = New System.Drawing.Size(38, 27)
            Me.cmdPrint.TabIndex = 7
            '
            'cmdAnullationNote
            '
            Me.cmdAnullationNote.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdAnullationNote.Location = New System.Drawing.Point(595, 525)
            Me.cmdAnullationNote.Name = "cmdAnullationNote"
            Me.cmdAnullationNote.Size = New System.Drawing.Size(104, 23)
            Me.cmdAnullationNote.TabIndex = 2
            Me.cmdAnullationNote.Text = "Anular Nota"
            '
            'grdList
            '
            Me.grdList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdList.DataMember = ""
            Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdList.Location = New System.Drawing.Point(3, 3)
            Me.grdList.Name = "grdList"
            Me.grdList.Size = New System.Drawing.Size(701, 483)
            Me.grdList.TabIndex = 1
            Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.DataGrid = Me.grdList
            Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn23, Me.DataGridTextBoxColumn24, Me.DataGridTextBoxColumn25, Me.DataGridTextBoxColumn26, Me.DataGridTextBoxColumn27, Me.DataGridTextBoxColumn28, Me.DataGridTextBoxColumn29, Me.DataGridTextBoxColumn30})
            Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Format = ""
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn23.Width = 75
            '
            'DataGridTextBoxColumn24
            '
            Me.DataGridTextBoxColumn24.Format = ""
            Me.DataGridTextBoxColumn24.FormatInfo = Nothing
            Me.DataGridTextBoxColumn24.HeaderText = "Nota"
            Me.DataGridTextBoxColumn24.Width = 75
            '
            'DataGridTextBoxColumn25
            '
            Me.DataGridTextBoxColumn25.Format = ""
            Me.DataGridTextBoxColumn25.FormatInfo = Nothing
            Me.DataGridTextBoxColumn25.HeaderText = "Banco"
            Me.DataGridTextBoxColumn25.Width = 75
            '
            'DataGridTextBoxColumn26
            '
            Me.DataGridTextBoxColumn26.Format = ""
            Me.DataGridTextBoxColumn26.FormatInfo = Nothing
            Me.DataGridTextBoxColumn26.HeaderText = "Cuenta"
            Me.DataGridTextBoxColumn26.Width = 75
            '
            'DataGridTextBoxColumn27
            '
            Me.DataGridTextBoxColumn27.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn27.FormatInfo = Nothing
            Me.DataGridTextBoxColumn27.HeaderText = "Valor"
            Me.DataGridTextBoxColumn27.Width = 75
            '
            'DataGridTextBoxColumn28
            '
            Me.DataGridTextBoxColumn28.Format = ""
            Me.DataGridTextBoxColumn28.FormatInfo = Nothing
            Me.DataGridTextBoxColumn28.HeaderText = "Estado"
            Me.DataGridTextBoxColumn28.Width = 75
            '
            'DataGridTextBoxColumn29
            '
            Me.DataGridTextBoxColumn29.Format = ""
            Me.DataGridTextBoxColumn29.FormatInfo = Nothing
            Me.DataGridTextBoxColumn29.HeaderText = "Observacion"
            Me.DataGridTextBoxColumn29.Width = 75
            '
            'DataGridTextBoxColumn30
            '
            Me.DataGridTextBoxColumn30.Format = ""
            Me.DataGridTextBoxColumn30.FormatInfo = Nothing
            Me.DataGridTextBoxColumn30.HeaderText = "0"
            Me.DataGridTextBoxColumn30.Width = 0
            '
            'tabDetail
            '
            Me.tabDetail.Controls.Add(Me.GroupBox1)
            Me.tabDetail.Location = New System.Drawing.Point(4, 22)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(707, 555)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'GroupBox1
            '
            Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox1.Controls.Add(Me.gbPayments)
            Me.GroupBox1.Controls.Add(Me.txtTotalAmount)
            Me.GroupBox1.Controls.Add(Me.grbOutCome)
            Me.GroupBox1.Controls.Add(Me.lblValue)
            Me.GroupBox1.Controls.Add(Me.btnRemove)
            Me.GroupBox1.Location = New System.Drawing.Point(8, 8)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(606, 536)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'gbPayments
            '
            Me.gbPayments.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.gbPayments.Controls.Add(Me.grdPayment)
            Me.gbPayments.Controls.Add(Me.lblCards)
            Me.gbPayments.Controls.Add(Me.btnDelete)
            Me.gbPayments.Controls.Add(Me.txtCheckNumber)
            Me.gbPayments.Controls.Add(Me.lblVoucher)
            Me.gbPayments.Controls.Add(Me.txtVoucher)
            Me.gbPayments.Controls.Add(Me.cmdAddPayment)
            Me.gbPayments.Controls.Add(Me.Label3)
            Me.gbPayments.Controls.Add(Me.txtValueToPay)
            Me.gbPayments.Controls.Add(Me.lblPayment)
            Me.gbPayments.Controls.Add(Me.cboPaymentMethodS)
            Me.gbPayments.Controls.Add(Me.txtTotalPaymetMethods)
            Me.gbPayments.Controls.Add(Me.lblTotalPaymentAmount)
            Me.gbPayments.Location = New System.Drawing.Point(8, 289)
            Me.gbPayments.Name = "gbPayments"
            Me.gbPayments.Size = New System.Drawing.Size(588, 184)
            Me.gbPayments.TabIndex = 10004
            Me.gbPayments.TabStop = False
            '
            'grdPayment
            '
            Me.grdPayment.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdPayment.DataMember = ""
            Me.grdPayment.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdPayment.Location = New System.Drawing.Point(305, 14)
            Me.grdPayment.Name = "grdPayment"
            Me.grdPayment.ReadOnly = True
            Me.grdPayment.Size = New System.Drawing.Size(277, 123)
            Me.grdPayment.TabIndex = 10005
            Me.grdPayment.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            Me.grdPayment.TabStop = False
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdPayment
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn19, Me.DataGridTextBoxColumn20, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn22})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.Width = 0
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.Width = 0
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.Width = 0
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = ""
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.Width = 0
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Format = ""
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.Width = 0
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Format = ""
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.Width = 75
            '
            'DataGridTextBoxColumn19
            '
            Me.DataGridTextBoxColumn19.Format = ""
            Me.DataGridTextBoxColumn19.FormatInfo = Nothing
            Me.DataGridTextBoxColumn19.Width = 0
            '
            'DataGridTextBoxColumn20
            '
            Me.DataGridTextBoxColumn20.Format = ""
            Me.DataGridTextBoxColumn20.FormatInfo = Nothing
            Me.DataGridTextBoxColumn20.Width = 0
            '
            'DataGridTextBoxColumn21
            '
            Me.DataGridTextBoxColumn21.Format = ""
            Me.DataGridTextBoxColumn21.FormatInfo = Nothing
            Me.DataGridTextBoxColumn21.Width = 75
            '
            'DataGridTextBoxColumn22
            '
            Me.DataGridTextBoxColumn22.Format = ""
            Me.DataGridTextBoxColumn22.FormatInfo = Nothing
            Me.DataGridTextBoxColumn22.Width = 75
            '
            'lblCards
            '
            Me.lblCards.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblCards.AutoSize = True
            Me.lblCards.Location = New System.Drawing.Point(9, 64)
            Me.lblCards.Name = "lblCards"
            Me.lblCards.Size = New System.Drawing.Size(44, 13)
            Me.lblCards.TabIndex = 1000014
            Me.lblCards.Text = "Cheque"
            '
            'btnDelete
            '
            Me.btnDelete.Location = New System.Drawing.Point(143, 114)
            Me.btnDelete.Name = "btnDelete"
            Me.btnDelete.Size = New System.Drawing.Size(75, 23)
            Me.btnDelete.TabIndex = 14
            Me.btnDelete.Text = "Quitar"
            '
            'txtCheckNumber
            '
            Me.txtCheckNumber.Location = New System.Drawing.Point(12, 80)
            Me.txtCheckNumber.MaxLength = 8
            Me.txtCheckNumber.Name = "txtCheckNumber"
            Me.txtCheckNumber.Size = New System.Drawing.Size(172, 20)
            Me.txtCheckNumber.TabIndex = 11
            '
            'lblVoucher
            '
            Me.lblVoucher.AutoSize = True
            Me.lblVoucher.Location = New System.Drawing.Point(191, 64)
            Me.lblVoucher.Name = "lblVoucher"
            Me.lblVoucher.Size = New System.Drawing.Size(47, 13)
            Me.lblVoucher.TabIndex = 6666666
            Me.lblVoucher.Text = "Voucher"
            '
            'txtVoucher
            '
            Me.txtVoucher.Location = New System.Drawing.Point(194, 80)
            Me.txtVoucher.Name = "txtVoucher"
            Me.txtVoucher.Size = New System.Drawing.Size(101, 20)
            Me.txtVoucher.TabIndex = 12
            '
            'cmdAddPayment
            '
            Me.cmdAddPayment.Location = New System.Drawing.Point(224, 114)
            Me.cmdAddPayment.Name = "cmdAddPayment"
            Me.cmdAddPayment.Size = New System.Drawing.Size(75, 23)
            Me.cmdAddPayment.TabIndex = 13
            Me.cmdAddPayment.Text = "Agregar "
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(192, 17)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(31, 13)
            Me.Label3.TabIndex = 8888888
            Me.Label3.Text = "Valor"
            '
            'txtValueToPay
            '
            Me.txtValueToPay.Location = New System.Drawing.Point(195, 33)
            Me.txtValueToPay.Name = "txtValueToPay"
            Me.txtValueToPay.Size = New System.Drawing.Size(100, 20)
            Me.txtValueToPay.TabIndex = 10
            Me.txtValueToPay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblPayment
            '
            Me.lblPayment.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblPayment.AutoSize = True
            Me.lblPayment.Location = New System.Drawing.Point(9, 17)
            Me.lblPayment.Name = "lblPayment"
            Me.lblPayment.Size = New System.Drawing.Size(79, 13)
            Me.lblPayment.TabIndex = 99999999
            Me.lblPayment.Text = "Forma de Pago"
            '
            'cboPaymentMethodS
            '
            Me.cboPaymentMethodS.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.cboPaymentMethodS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboPaymentMethodS.Location = New System.Drawing.Point(11, 33)
            Me.cboPaymentMethodS.Name = "cboPaymentMethodS"
            Me.cboPaymentMethodS.Size = New System.Drawing.Size(178, 21)
            Me.cboPaymentMethodS.TabIndex = 9
            '
            'txtTotalPaymetMethods
            '
            Me.txtTotalPaymetMethods.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtTotalPaymetMethods.Enabled = False
            Me.txtTotalPaymetMethods.Location = New System.Drawing.Point(456, 151)
            Me.txtTotalPaymetMethods.Name = "txtTotalPaymetMethods"
            Me.txtTotalPaymetMethods.Size = New System.Drawing.Size(120, 20)
            Me.txtTotalPaymetMethods.TabIndex = 10007
            Me.txtTotalPaymetMethods.TabStop = False
            Me.txtTotalPaymetMethods.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblTotalPaymentAmount
            '
            Me.lblTotalPaymentAmount.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblTotalPaymentAmount.AutoSize = True
            Me.lblTotalPaymentAmount.Location = New System.Drawing.Point(400, 153)
            Me.lblTotalPaymentAmount.Name = "lblTotalPaymentAmount"
            Me.lblTotalPaymentAmount.Size = New System.Drawing.Size(34, 13)
            Me.lblTotalPaymentAmount.TabIndex = 33333337
            Me.lblTotalPaymentAmount.Text = "Total:"
            '
            'txtTotalAmount
            '
            Me.txtTotalAmount.Enabled = False
            Me.txtTotalAmount.Location = New System.Drawing.Point(384, 264)
            Me.txtTotalAmount.Name = "txtTotalAmount"
            Me.txtTotalAmount.Size = New System.Drawing.Size(152, 20)
            Me.txtTotalAmount.TabIndex = 13
            Me.txtTotalAmount.TabStop = False
            Me.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'grbOutCome
            '
            Me.grbOutCome.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grbOutCome.Controls.Add(Me.txtValorNota)
            Me.grbOutCome.Controls.Add(Me.Label2)
            Me.grbOutCome.Controls.Add(Me.dgrConcepts)
            Me.grbOutCome.Controls.Add(Me.lblRCDate)
            Me.grbOutCome.Controls.Add(Me.dtmDate)
            Me.grbOutCome.Controls.Add(Me.lblTRM)
            Me.grbOutCome.Controls.Add(Me.txtTRM)
            Me.grbOutCome.Controls.Add(Me.Label1)
            Me.grbOutCome.Controls.Add(Me.txtSaldo)
            Me.grbOutCome.Controls.Add(Me.txtNoteNumber)
            Me.grbOutCome.Controls.Add(Me.Label4)
            Me.grbOutCome.Controls.Add(Me.txtIdentification)
            Me.grbOutCome.Controls.Add(Me.lblCustomer)
            Me.grbOutCome.Controls.Add(Me.txtFirstName)
            Me.grbOutCome.Controls.Add(Me.lblNotaNumber)
            Me.grbOutCome.Controls.Add(Me.cmdSearchThridParty)
            Me.grbOutCome.Controls.Add(Me.cboListTreasuryAccounts)
            Me.grbOutCome.Controls.Add(Me.lblAccountNumber)
            Me.grbOutCome.Controls.Add(Me.txtObservation)
            Me.grbOutCome.Controls.Add(Me.lblObservation)
            Me.grbOutCome.Location = New System.Drawing.Point(8, 8)
            Me.grbOutCome.Name = "grbOutCome"
            Me.grbOutCome.Size = New System.Drawing.Size(588, 250)
            Me.grbOutCome.TabIndex = 2
            Me.grbOutCome.TabStop = False
            '
            'txtValorNota
            '
            Me.txtValorNota.Location = New System.Drawing.Point(398, 118)
            Me.txtValorNota.Name = "txtValorNota"
            Me.txtValorNota.Size = New System.Drawing.Size(172, 20)
            Me.txtValorNota.TabIndex = 6
            Me.txtValorNota.Text = "0"
            Me.txtValorNota.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(335, 122)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(60, 13)
            Me.Label2.TabIndex = 3016
            Me.Label2.Text = "Valor Nota:"
            '
            'dgrConcepts
            '
            Me.dgrConcepts.DataMember = ""
            Me.dgrConcepts.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dgrConcepts.Location = New System.Drawing.Point(6, 145)
            Me.dgrConcepts.Name = "dgrConcepts"
            Me.dgrConcepts.Size = New System.Drawing.Size(564, 96)
            Me.dgrConcepts.TabIndex = 9
            Me.dgrConcepts.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.dgrConcepts
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle2.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "C"
            Me.DataGridTextBoxColumn2.Width = 50
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "u"
            Me.DataGridTextBoxColumn3.Width = 50
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "e"
            Me.DataGridTextBoxColumn7.Width = 50
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "n"
            Me.DataGridTextBoxColumn8.Width = 50
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "ta"
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Debito"
            Me.DataGridTextBoxColumn10.Width = 75
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Credito"
            Me.DataGridTextBoxColumn11.Width = 75
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Detalle"
            Me.DataGridTextBoxColumn12.Width = 75
            '
            'grbOutCome
            '
            Me.grbOutCome.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grbOutCome.Controls.Add(Me.txtValorNota)
            Me.grbOutCome.Controls.Add(Me.Label2)
            Me.grbOutCome.Controls.Add(Me.lblRCDate)
            Me.grbOutCome.Controls.Add(Me.dtmDate)
            Me.grbOutCome.Controls.Add(Me.lblTRM)
            Me.grbOutCome.Controls.Add(Me.txtTRM)
            Me.grbOutCome.Controls.Add(Me.Label1)
            Me.grbOutCome.Controls.Add(Me.txtSaldo)
            Me.grbOutCome.Controls.Add(Me.txtNoteNumber)
            Me.grbOutCome.Controls.Add(Me.Label4)
            Me.grbOutCome.Controls.Add(Me.txtIdentification)
            Me.grbOutCome.Controls.Add(Me.lblCustomer)
            Me.grbOutCome.Controls.Add(Me.txtFirstName)
            Me.grbOutCome.Controls.Add(Me.lblNotaNumber)
            Me.grbOutCome.Controls.Add(Me.cmdSearchThridParty)
            Me.grbOutCome.Controls.Add(Me.cboListTreasuryAccounts)
            Me.grbOutCome.Controls.Add(Me.lblAccountNumber)
            Me.grbOutCome.Controls.Add(Me.txtObservation)
            Me.grbOutCome.Controls.Add(Me.lblObservation)
            Me.grbOutCome.Location = New System.Drawing.Point(8, 8)
            Me.grbOutCome.Name = "grbOutCome"
            Me.grbOutCome.Size = New System.Drawing.Size(568, 146)
            Me.grbOutCome.TabIndex = 2
            Me.grbOutCome.TabStop = False
            '
            'txtValorNota
            '
            Me.txtValorNota.Location = New System.Drawing.Point(368, 113)
            Me.txtValorNota.Name = "txtValorNota"
            Me.txtValorNota.Size = New System.Drawing.Size(172, 20)
            Me.txtValorNota.TabIndex = 6
            Me.txtValorNota.Text = "0"
            Me.txtValorNota.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(300, 115)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(60, 13)
            Me.Label2.TabIndex = 3016
            Me.Label2.Text = "Valor Nota:"
            '
            'lblRCDate
            '
            Me.lblRCDate.AutoSize = True
            Me.lblRCDate.Location = New System.Drawing.Point(15, 20)
            Me.lblRCDate.Name = "lblRCDate"
            Me.lblRCDate.Size = New System.Drawing.Size(40, 13)
            Me.lblRCDate.TabIndex = 3015
            Me.lblRCDate.Text = "Fecha:"
            '
            'dtmDate
            '
            Me.dtmDate.Location = New System.Drawing.Point(112, 14)
            Me.dtmDate.Name = "dtmDate"
            Me.dtmDate.Size = New System.Drawing.Size(212, 20)
            Me.dtmDate.TabIndex = 1
            Me.dtmDate.Value = New Date(2006, 2, 26, 21, 38, 6, 640)
            '
            'lblTRM
            '
            Me.lblTRM.AutoSize = True
            Me.lblTRM.Location = New System.Drawing.Point(15, 122)
            Me.lblTRM.Name = "lblTRM"
            Me.lblTRM.Size = New System.Drawing.Size(34, 13)
            Me.lblTRM.TabIndex = 3013
            Me.lblTRM.Text = "TRM:"
            '
            'txtTRM
            '
            Me.txtTRM.Enabled = False
            Me.txtTRM.Location = New System.Drawing.Point(112, 119)
            Me.txtTRM.MaxLength = 12
            Me.txtTRM.Name = "txtTRM"
            Me.txtTRM.Size = New System.Drawing.Size(136, 20)
            Me.txtTRM.TabIndex = 7
            Me.txtTRM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(335, 69)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(37, 13)
            Me.Label1.TabIndex = 3011
            Me.Label1.Text = "Saldo:"
            '
            'txtSaldo
            '
            Me.txtSaldo.Enabled = False
            Me.txtSaldo.Location = New System.Drawing.Point(398, 66)
            Me.txtSaldo.MaxLength = 20
            Me.txtSaldo.Name = "txtSaldo"
            Me.txtSaldo.Size = New System.Drawing.Size(172, 20)
            Me.txtSaldo.TabIndex = 3010
            Me.txtSaldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtNoteNumber
            '
            Me.txtNoteNumber.Enabled = False
            Me.txtNoteNumber.Location = New System.Drawing.Point(398, 92)
            Me.txtNoteNumber.MaxLength = 12
            Me.txtNoteNumber.Name = "txtNoteNumber"
            Me.txtNoteNumber.Size = New System.Drawing.Size(172, 20)
            Me.txtNoteNumber.TabIndex = 5
            Me.txtNoteNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(15, 44)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(73, 13)
            Me.Label4.TabIndex = 3005
            Me.Label4.Text = "Identificación:"
            '
            'txtIdentification
            '
            Me.txtIdentification.Enabled = False
            Me.txtIdentification.Location = New System.Drawing.Point(112, 40)
            Me.txtIdentification.MaxLength = 20
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(164, 20)
            Me.txtIdentification.TabIndex = 3001
            '
            'lblCustomer
            '
            Me.lblCustomer.AutoSize = True
            Me.lblCustomer.Location = New System.Drawing.Point(335, 42)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(47, 13)
            Me.lblCustomer.TabIndex = 3004
            Me.lblCustomer.Text = "Nombre:"
            '
            'txtFirstName
            '
            Me.txtFirstName.Enabled = False
            Me.txtFirstName.Location = New System.Drawing.Point(398, 40)
            Me.txtFirstName.MaxLength = 50
            Me.txtFirstName.Name = "txtFirstName"
            Me.txtFirstName.Size = New System.Drawing.Size(172, 20)
            Me.txtFirstName.TabIndex = 3002
            '
            'lblNotaNumber
            '
            Me.lblNotaNumber.AutoSize = True
            Me.lblNotaNumber.Location = New System.Drawing.Point(335, 95)
            Me.lblNotaNumber.Name = "lblNotaNumber"
            Me.lblNotaNumber.Size = New System.Drawing.Size(50, 13)
            Me.lblNotaNumber.TabIndex = 17
            Me.lblNotaNumber.Text = "Nota No:"
            '
            'cmdSearchThridParty
            '
            Me.cmdSearchThridParty.Location = New System.Drawing.Point(280, 39)
            Me.cmdSearchThridParty.Name = "cmdSearchThridParty"
            Me.cmdSearchThridParty.Size = New System.Drawing.Size(24, 23)
            Me.cmdSearchThridParty.TabIndex = 2
            Me.cmdSearchThridParty.Text = "..."
            '
            'cboListTreasuryAccounts
            '
            Me.cboListTreasuryAccounts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTreasuryAccounts.ItemHeight = 13
            Me.cboListTreasuryAccounts.Location = New System.Drawing.Point(112, 66)
            Me.cboListTreasuryAccounts.Name = "cboListTreasuryAccounts"
            Me.cboListTreasuryAccounts.Size = New System.Drawing.Size(192, 21)
            Me.cboListTreasuryAccounts.TabIndex = 3
            '
            'lblAccountNumber
            '
            Me.lblAccountNumber.AutoSize = True
            Me.lblAccountNumber.Location = New System.Drawing.Point(15, 69)
            Me.lblAccountNumber.Name = "lblAccountNumber"
            Me.lblAccountNumber.Size = New System.Drawing.Size(99, 13)
            Me.lblAccountNumber.TabIndex = 10
            Me.lblAccountNumber.Text = "Número de Cuenta:"
            '
            'txtObservation
            '
            Me.txtObservation.Location = New System.Drawing.Point(112, 93)
            Me.txtObservation.Name = "txtObservation"
            Me.txtObservation.Size = New System.Drawing.Size(192, 20)
            Me.txtObservation.TabIndex = 4
            '
            'lblObservation
            '
            Me.lblObservation.AutoSize = True
            Me.lblObservation.Location = New System.Drawing.Point(15, 96)
            Me.lblObservation.Name = "lblObservation"
            Me.lblObservation.Size = New System.Drawing.Size(70, 13)
            Me.lblObservation.TabIndex = 8
            Me.lblObservation.Text = "Observación:"
            '
            'lblValue
            '
            Me.lblValue.AutoSize = True
            Me.lblValue.Location = New System.Drawing.Point(304, 266)
            Me.lblValue.Name = "lblValue"
            Me.lblValue.Size = New System.Drawing.Size(61, 13)
            Me.lblValue.TabIndex = 4
            Me.lblValue.Text = "Valor Total:"
            '
            'btnRemove
            '
            Me.btnRemove.Location = New System.Drawing.Point(200, 263)
            Me.btnRemove.Name = "btnRemove"
            Me.btnRemove.Size = New System.Drawing.Size(96, 23)
            Me.btnRemove.TabIndex = 8
            Me.btnRemove.Text = "Contabilización"
            '
            'TabPrintView
            '
            Me.TabPrintView.Controls.Add(Me.ButtonSendPrinter)
            Me.TabPrintView.Controls.Add(Me.btnExportar)
            Me.TabPrintView.Controls.Add(Me.PrintViewer)
            Me.TabPrintView.Location = New System.Drawing.Point(4, 22)
            Me.TabPrintView.Name = "TabPrintView"
            Me.TabPrintView.Padding = New System.Windows.Forms.Padding(3)
            Me.TabPrintView.Size = New System.Drawing.Size(707, 555)
            Me.TabPrintView.TabIndex = 2
            Me.TabPrintView.Text = "Vista de Impresión"
            Me.TabPrintView.UseVisualStyleBackColor = True
            '
            'ButtonSendPrinter
            '
            Me.ButtonSendPrinter.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.ButtonSendPrinter.ImageIndex = 11
            Me.ButtonSendPrinter.ImageList = Me.imgListToolBar
            Me.ButtonSendPrinter.Location = New System.Drawing.Point(248, 6)
            Me.ButtonSendPrinter.Name = "ButtonSendPrinter"
            Me.ButtonSendPrinter.Size = New System.Drawing.Size(32, 24)
            Me.ButtonSendPrinter.TabIndex = 10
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
            'btnExportar
            '
            Me.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.btnExportar.Image = CType(resources.GetObject("btnExportar.Image"), System.Drawing.Image)
            Me.btnExportar.Location = New System.Drawing.Point(210, 6)
            Me.btnExportar.Name = "btnExportar"
            Me.btnExportar.Size = New System.Drawing.Size(32, 24)
            Me.btnExportar.TabIndex = 9
            '
            'PrintViewer
            '
            Me.PrintViewer.ActiveViewIndex = -1
            Me.PrintViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.PrintViewer.Cursor = System.Windows.Forms.Cursors.Default
            Me.PrintViewer.DisplayBackgroundEdge = False
            Me.PrintViewer.Dock = System.Windows.Forms.DockStyle.Fill
            Me.PrintViewer.Location = New System.Drawing.Point(3, 3)
            Me.PrintViewer.Name = "PrintViewer"
            Me.PrintViewer.SelectionFormula = ""
            Me.PrintViewer.ShowCloseButton = False
            Me.PrintViewer.ShowExportButton = False
            Me.PrintViewer.ShowGroupTreeButton = False
            Me.PrintViewer.ShowPrintButton = False
            Me.PrintViewer.ShowRefreshButton = False
            Me.PrintViewer.Size = New System.Drawing.Size(701, 549)
            Me.PrintViewer.TabIndex = 7
            Me.PrintViewer.ViewTimeSelectionFormula = ""
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.Width = 0
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Descripción"
            Me.DataGridTextBoxColumn5.Width = 350
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn6.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Valor"
            Me.DataGridTextBoxColumn6.Width = 155
            '
            'frmTreasuryNotes
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(715, 637)
            Me.Controls.Add(Me.tabListDetail)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmTreasuryNotes"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Notas de Tesorería"
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetail.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.gbPayments.ResumeLayout(False)
            Me.gbPayments.PerformLayout()
            CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dgrConcepts, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grbOutCome.ResumeLayout(False)
            Me.grbOutCome.PerformLayout()
            Me.TabPrintView.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variable"
        Private mintAccountingDocumentID As Integer
        Private mintRowCount As Integer
        Private mstrAccountNumber As String
        Private mintThirdPartyID As Integer
        Private mintID As Integer
        Private mstrAccountDocumentName As String
        Private mintDocumentNumber As Integer
        Private mdsSettlements As DataSet
        Private mdsConcepts As DataSet
        Private mintTransactionTypeID As Integer
        Private mdsDSRC As DataSet
        Private mstrLocalCoin As String
        Private mdsPaymentDetail As DataSet
        Private mdecTotalPayment As Decimal
        Private mdecRemainningPayment As Decimal
        Private mdecValueToPay As Decimal
#End Region

#Region "Properties"
        Public Property AccountingDocumentID() As Integer
            Get
                Return mintAccountingDocumentID
            End Get
            Set(ByVal Value As Integer)
                mintAccountingDocumentID = Value
            End Set
        End Property

        Public Property TransactionTypeID() As Integer
            Get
                Return mintTransactionTypeID
            End Get
            Set(ByVal Value As Integer)
                mintTransactionTypeID = Value
            End Set
        End Property

        Public Property AccountDocumentName() As String
            Get
                Return mstrAccountDocumentName
            End Get
            Set(ByVal Value As String)
                mstrAccountDocumentName = Value
            End Set
        End Property
#End Region

        Private Sub frmTransactions_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.tabListDetail.SelectedTab = Me.tabList
            mstrLocalCoin = LoadLocalCoin()

            Me.Text = Me.AccountDocumentName

            Call LoadPaymentMethods()
        End Sub

        Private Sub LoadPaymentMethods()
            Me.cboPaymentMethodS.Refresh()
            Me.cboPaymentMethodS.Items.Add("Seleccione una forma de pago")
            Me.cboPaymentMethodS.Items.Add("Tarjeta de Credito")            '1  Tarjeta de Credito(CA)
            Me.cboPaymentMethodS.Items.Add("Efectivo")                      '2  Efectivo(CA)
            Me.cboPaymentMethodS.Items.Add("Cheque")                        '3  Cheque(CH)

            Me.cboPaymentMethodS.SelectedIndex = 0
        End Sub

        Private Function LoadLocalCoin() As String
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.LoadLocalCoin()

                Return objTreasury.CoinIATACode

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MsgBox(ex.Message) '"!No se pudo cargar la moneda local¡"
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdList)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdList, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdList, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar 
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()

                    Call gTlbDeActivateNavigation()
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True
                    Me.tabListDetail.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.tabListDetail.SelectedTab = Me.tabList
                    'Me.cboListStockCheck.Enabled = False
                Case 9 'Delete
                    Call DeleteItem()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub

        Private Sub ResetForm()
            txtTotalAmount.Text = "0.0"
            Me.txtFirstName.Text = ""
            Me.txtIdentification.Text = ""
            Me.txtObservation.Text = ""
            Me.txtTotalAmount.Text = ""
            Me.txtSaldo.Text = ""
            Me.txtNoteNumber.Text = ""
            Me.dgrConcepts.Refresh()
        End Sub

        Private Sub NewItem()
            Me.txtNoteNumber.Enabled = True
            Me.Text = Me.AccountDocumentName

            Call gTlbDeActivateNavigation()
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.txtTRM.Text = "0.00"

            Me.tabDetail.Enabled = True
            Me.tabListDetail.SelectedTab = Me.tabDetail

            'Call SearchCustomer()
            Call ListAccountNumber(True)

            'Call CreateSettlementsDataset()
            Call mCreateDataSet()
            Call CreatePaymentMethods()

            StylesSettlements()

            Call LoadTRM()

            Me.txtSaldo.Text = Format(VerifyAccountBalance(ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue), ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)), "###,###,###.00")
        End Sub

        Private Function StylesSettlements()
            Me.dgrConcepts.DataSource = mdsSettlements.Tables(0)
            Me.dgrConcepts.Refresh()
            Me.dgrConcepts.TableStyles(0).MappingName = mdsSettlements.Tables(0).TableName
            Me.dgrConcepts.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
            Me.dgrConcepts.TableStyles(0).GridColumnStyles(1).MappingName = "AccountClass"
            Me.dgrConcepts.TableStyles(0).GridColumnStyles(2).MappingName = "AccountGroup"
            Me.dgrConcepts.TableStyles(0).GridColumnStyles(3).MappingName = "AccountGreater"
            Me.dgrConcepts.TableStyles(0).GridColumnStyles(4).MappingName = "SubAccount"
            Me.dgrConcepts.TableStyles(0).GridColumnStyles(5).MappingName = "AuxiliarAccount"
            Me.dgrConcepts.TableStyles(0).GridColumnStyles(6).MappingName = "Debit"
            Me.dgrConcepts.TableStyles(0).GridColumnStyles(7).MappingName = "Credit"
            Me.dgrConcepts.TableStyles(0).GridColumnStyles(8).MappingName = "Detail"
        End Function

        Private Sub EditItem()
            If MsgBox("No se puede editar una nota. ¿Desea Ver el Detalle de la nota?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                Call mLoadNota()
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Call gTlbSaveToolBarState(Me.Name)

                Me.tabDetail.Enabled = False
                Me.tabListDetail.SelectedTab = Me.tabDetail
            End If
        End Sub

        Private Sub mLoadNota()
            Dim objTreasury As Treasury.TreasuryWithdrawal
            Dim dsNota As DataSet

            objTreasury = New Treasury.TreasuryWithdrawal

            With objTreasury
                .UdlFileName = gstrBackOfficeUDLName
                .DocumentNumber = grdList.Item(grdList.CurrentCell.RowNumber, 1)
                .AccountingDocumentID = Me.AccountingDocumentID
                .BankID = grdList.Item(grdList.CurrentCell.RowNumber, 7)
                .AccountNumber = grdList.Item(grdList.CurrentCell.RowNumber, 3)

                dsNota = .LoadNota
            End With

            Call ListAccountNumber(False)

            If Not IsNothing(dsNota) Then
                Me.dtmDate.Value = dsNota.Tables(0).Rows(0).Item("IssueDate")
                Me.txtIdentification.Text = dsNota.Tables(0).Rows(0).Item("DocumentoTercero")
                Me.txtFirstName.Text = dsNota.Tables(0).Rows(0).Item("Nombre")
                Me.txtNoteNumber.Text = dsNota.Tables(0).Rows(0).Item("DocumentNumber")
                Me.txtObservation.Text = dsNota.Tables(0).Rows(0).Item("Observation")
                Me.txtTRM.Text = dsNota.Tables(0).Rows(0).Item("TRM")
                Me.txtValorNota.Text = Format(dsNota.Tables(0).Rows(0).Item("Amount"), "###,###,###.00")
                Me.cboListTreasuryAccounts.SelectedValue = CType(grdList.Item(grdList.CurrentCell.RowNumber, 7), String) + "-" + grdList.Item(grdList.CurrentCell.RowNumber, 3)
            End If
        End Sub


        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click
            If Me.tabListDetail.SelectedTab Is Me.tabDetail Then
                Me.tabDetail.Enabled = False
            End If
        End Sub

        Private Sub SaveItem()
            Dim objWithdrawals As New Treasury.TreasuryWithdrawal

            Try
                If mValidate() = True Then
                    If ClosingContable(Now) = True Then
                        With objWithdrawals
                            .UdlFileName = gstrBackOfficeUDLName
                            .ID = mintID
                            .TravelAgencyBranchID = gintTravelAgencyBranchID
                            .AccountNumber = ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)
                            .BankID = ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue)
                            .Observation = Me.txtObservation.Text
                            .CheckStockID = 0
                            .ThirdPartyID = mintThirdPartyID

                            'AccountingDocumentID
                            .AccountingDocumentID = Me.AccountingDocumentID
                            .Value = CType(Me.txtValorNota.Text, Decimal)
                            .TreasuryTransactionTypeID = Me.TransactionTypeID
                            .TRM = CDec(Me.txtTRM.Text)
                            .NoteDate = Me.dtmDate.Value
                            'Datasets
                            .ContabilidadNotas = mdsSettlements
                            .Formasdepago = mdsPaymentDetail

                            .DocumentNumber = Me.txtNoteNumber.Text

                            If mdsSettlements.Tables(0).Rows.Count > 0 Then

                                If .VerifyIfDocumentExists() = True Then
                                    .SaveNotes(gstrUsuario)
                                    MsgBox("!La " & Me.AccountDocumentName & " Número: " & Me.txtNoteNumber.Text & " ha sido Guardado!")
                                    Endtransaction()
                                Else
                                    MsgBox("¡El Numero de la nota ya existe!")
                                    Exit Sub
                                End If
                            Else
                                MsgBox("¡No se ha ingresado Movimiento Contable!")
                                Exit Sub
                            End If
                            mdsConcepts = Nothing
                        End With

                        Call gTlbActivateNavigation()
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                        Call gTlbSaveToolBarState(Me.Name)
                        Me.tabListDetail.SelectedTab = Me.tabList
                    Else
                        MessageBox.Show("Fecha de Nota de Tesoreria menor a la fecha de Cierre Contable", "Nota de Tesoreria", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objWithdrawals = Nothing
            End Try
        End Sub

        Private Function ClosingContable(ByVal dtDate As DateTime) As Boolean
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            Dim datClosingDate As DateTime

            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Try
                objDateOfClosing.Load()
                datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                If DateDiff(DateInterval.Day, datClosingDate, dtDate) <= 0 Then
                    Return False
                Else
                    Return True
                End If
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show("Imposible traer fecha de Cierre", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Finally
                objDateOfClosing = Nothing
            End Try
        End Function

        Private Sub Endtransaction()
            Call mCreateDataSet()
            Call ResetForm()
            Me.tabListDetail.SelectedTab = Me.tabList
            ListNotes(mintThirdPartyID)

            Call gTlbActivateNavigation()
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbSaveToolBarState(Me.Name)
            Me.tabListDetail.SelectedTab = Me.tabList
        End Sub

        Private Sub DeleteItem()

        End Sub

        Private Sub Search()
            Dim objNewForm As New frmSearchOutComes
            Dim blnSearchOK As Boolean = False
            Dim dsOutComes As New DataSet

            Me.tabListDetail.SelectedTab = Me.tabList
            Me.tabList.Enabled = True
            Me.tabDetail.Enabled = False

            objNewForm.AccountingDocumentID = Me.AccountingDocumentID
            objNewForm.IssuedRC = dsOutComes
            objNewForm.ShowDialog()

            dsOutComes = objNewForm.IssuedRC
            blnSearchOK = objNewForm.SearchOk

            If blnSearchOK = True Then
                Try
                    Styles(dsOutComes)

                Catch ex As Exception
                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                    MsgBox(ex.ToString)
                End Try
            End If
            objNewForm = Nothing
        End Sub

        Private Function ListAccountNumber(ByVal onlyActive As Boolean)
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                RemoveHandler cboListTreasuryAccounts.SelectedValueChanged, AddressOf cboListTreasuryAccounts_SelectedValueChanged

                dsDataSet = objTreasury.ListNumberAndBank(onlyActive)
                Me.cboListTreasuryAccounts.DataSource = dsDataSet.Tables(0)
                Me.cboListTreasuryAccounts.DisplayMember = "BankAndNumber"
                Me.cboListTreasuryAccounts.ValueMember = "BankIDAndNumber"

                AddHandler cboListTreasuryAccounts.SelectedValueChanged, AddressOf cboListTreasuryAccounts_SelectedValueChanged
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function LoadAccountType() As Integer
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.Number = ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)
                objTreasury.BankID = ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue)

                objTreasury.Load()

                Return objTreasury.BankAccountTypeID

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            FillConceptsGrid()
            Call TotalAmount()
        End Sub

        Private Sub FillConceptsGrid()
            If Not IsNothing(mdsSettlements) Then
                StylesSettlements()
            End If
        End Sub

        Private Sub TotalAmount()
            Dim intIndex As Integer
            Dim decTotalAmount As Decimal

            decTotalAmount = 0.0

            For intIndex = 0 To mdsSettlements.Tables(0).Rows.Count - 1
                decTotalAmount = decTotalAmount + mdsSettlements.Tables(0).Rows(intIndex).Item("Value")
            Next

            Me.txtTotalAmount.Text = Format(decTotalAmount, "###,###,###.00")
        End Sub

        Private Function ReturnAccountNumber(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intLen = Len(strString)
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, intPos + 1, intLen - intPos)
            Return strBankID
        End Function

        Private Sub cmdSearchThridParty_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchThridParty.Click
            Call SearchCustomer()
        End Sub

        Private Sub SearchCustomer()
            Dim objSearch As New frmCustomerSearch
            Try
                objSearch.ThirdPartyTypeID = 0
                objSearch.SearchName = "Buscar un Tercero"
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    mintThirdPartyID = objSearch.ThridParty.ID
                    Me.txtFirstName.Text = objSearch.ThridParty.FirstName
                    'Me.txtBeneficiary.Text = Me.txtFirstName.Text
                    Me.txtIdentification.Text = objSearch.ThridParty.DocumentNumber

                Else
                    Me.txtFirstName.Text = ""
                    Me.txtIdentification.Text = ""
                    mintThirdPartyID = 0
                    Exit Sub
                End If
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Sub LoadThirdParty()
            Dim objThirdParties As New ThirdParties.clsThirdParties
            If Len(txtIdentification.Text) > 2 Then
                Try
                    With objThirdParties
                        .UdlFileName = gstrBackOfficeUDLName

                        .TravelAgencyBranchID = gintTravelAgencyBranchID
                        .DocumentNumber = txtIdentification.Text
                        .FirstName = "%"
                        .LastName = "%"
                        .Load()

                        txtIdentification.Text = objThirdParties.DocumentNumber
                        Me.txtFirstName.Text = objThirdParties.FirstName

                        mintThirdPartyID = objThirdParties.ID

                        If mintThirdPartyID = 0 Then
                            MsgBox("Debe seleccionar un Tercero")
                        End If


                    End With
                Catch ex As Exception
                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                    Me.txtFirstName.Text = ""
                    Me.txtIdentification.Text = ""
                    mintThirdPartyID = 0
                    Call NewItem()
                    MessageBox.Show("Usuario no encontrado")
                End Try
            End If
            objThirdParties = Nothing
        End Sub

        Private Sub txtDocumentNumber_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtConceptAmount_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub tabListDetail_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.SelectedIndexChanged
            If Me.tabListDetail.SelectedTab Is Me.tabList Then
                If mintThirdPartyID > 0 Then
                    Call ListNotes(mintThirdPartyID)
                End If
            End If
        End Sub

        Private Function mValidate() As Boolean
            Dim intIndex As Integer
            Dim decTotalPagos As Decimal

            mValidate = True

            If mintThirdPartyID = 0 Then
                MessageBox.Show("Falta Selecionar el tercero ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            Else
                If Len(Me.txtTotalAmount.Text) = 0 Then
                    MsgBox("¡No ha colocado ningún concepto para grabar!")
                    mValidate = False
                    Exit Function
                End If

                If Me.txtObservation.Text = "" Then
                    MsgBox("¡Debe digitar la obeservación!")
                    mValidate = False
                    Exit Function
                End If

                If mintTransactionTypeID = 3 Then
                    If CType(Me.txtSaldo.Text, Decimal) < CType(Me.txtValorNota.Text, Decimal) Then
                        If LoadAccountType() > 2 Then
                            MsgBox("¡La Cuenta no tiene suficiente saldo!")
                            mValidate = False
                            Exit Function
                        End If
                    End If
                End If

                If Len(Me.txtNoteNumber.Text) = 0 Then
                    MsgBox("¡Debe digitar el número de la nota!")
                    mValidate = False
                    Exit Function
                End If
            End If

            For intIndex = 0 To mdsPaymentDetail.Tables(0).Rows.Count - 1
                decTotalPagos += mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Amount")
            Next

            If decTotalPagos <> CDec(Me.txtValorNota.Text) Then
                MsgBox("¡El Valor de la Nota no coincide con las formas de pago!")
                mValidate = False
                Exit Function
            End If
        End Function

        Private Sub mCreateDataSet()
            Dim objSettlement As New Treasury.clsCreateTreassuryDatasets
            mdsSettlements = objSettlement.SettlementsDataset
            objSettlement = Nothing
        End Sub

        Private Function ListNotes(ByVal intThridPartyID As Integer)
            Dim objNotes As New Treasury.TreasuryWithdrawal
            Dim dsDataset As DataSet

            Try
                objNotes.UdlFileName = gstrBackOfficeUDLName
                objNotes.ThirdPartyID = intThridPartyID
                objNotes.TravelAgencyBranchID = gintTravelAgencyBranchID
                objNotes.AccountingDocumentID = mintAccountingDocumentID

                dsDataset = objNotes.ListNotes

                Styles(dsDataset)

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objNotes = Nothing
            End Try
        End Function

        Private Function Styles(ByVal dsDataset As DataSet)
            Try
                Me.grdList.DataSource = dsDataset.Tables(0)
                Me.grdList.Refresh()
                mintRowCount = dsDataset.Tables(0).Rows.Count - 1
                Me.grdList.TableStyles(0).MappingName = dsDataset.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "IssueDate"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Banco"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "AccountNumber"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "Amount"
                Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "State"
                Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "observation"
                Me.grdList.TableStyles(0).GridColumnStyles(7).MappingName = "BankID"
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MsgBox(ex.ToString)
            End Try
        End Function

        Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
            'TreasuryConcepts()
            AddConcepts()
            TotalAmount()
        End Sub

        Private Sub AddConcepts()
            If Me.txtTRM.Enabled = True And Me.txtTRM.Text = 0 Then
                MsgBox("¡Debe ingresar el valor del TRM!")
                Exit Sub
            End If

            If mintThirdPartyID > 0 Then
                Dim strName As String
                Dim objTreasuryConcepts As New frmNotesSettlements
                objTreasuryConcepts.AccountingDocumentID = Me.AccountingDocumentID
                objTreasuryConcepts.ThirdPartyName = Me.txtFirstName.Text
                objTreasuryConcepts.ThirdPartyDocument = Me.txtIdentification.Text
                objTreasuryConcepts.ThirdPartyID = mintThirdPartyID
                objTreasuryConcepts.ContabDataset = mdsSettlements
                objTreasuryConcepts.PaymentValue = CType(Me.txtValorNota.Text, Decimal)
                objTreasuryConcepts.TRM = CDec(Me.txtTRM.Text)
                objTreasuryConcepts.ShowDialog()

                mdsSettlements = objTreasuryConcepts.ContabDataset

                If Me.txtTRM.Enabled = False Then
                    Me.txtTotalAmount.Text = Format(objTreasuryConcepts.ContabValue, "###,###,###.00")
                Else
                    Me.txtTotalAmount.Text = Format((objTreasuryConcepts.ContabValue / CDec(Me.txtTRM.Text)), "###,###,###.00")
                End If

                objTreasuryConcepts = Nothing
            Else
                MsgBox("¡Debe seleccionar un tercero!")
            End If
        End Sub

        Private Sub frmTransactions_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmTransactions_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub

        Private Sub cboListTreasuryAccounts_SelectedValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboListTreasuryAccounts.SelectedValueChanged
            Me.txtSaldo.Text = Format(VerifyAccountBalance(ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue), ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)), "###,###,###.00")
            Call LoadTRM()
        End Sub

        Private Function VerifyAccountBalance(ByVal IntBankID As Integer, ByVal strAccount As String) As Decimal
            Dim Parametros As String
            Parametros = IntBankID.ToString + "  " + strAccount
            Dim objListTreasuryAccounts As TreasuryAccounts.clsTreasuryAccounts

            Try
                objListTreasuryAccounts = New TreasuryAccounts.clsTreasuryAccounts

                With objListTreasuryAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .Number = strAccount
                    .BankID = IntBankID
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .Load()
                End With

                Return objListTreasuryAccounts.Balance

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, Parametros, ex.Source.ToString)
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListTreasuryAccounts = Nothing
            End Try
        End Function

        Function ReturnBankID(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, 1, intPos - 1)
            Return strBankID
        End Function

        Private Sub LoadTRM()
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim strCoinIATACode As String
            Me.txtTRM.Enabled = False
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.BankID = ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue)
                objTreasury.Number = ReturnAccountNumber(Me.cboListTreasuryAccounts.SelectedValue)
                objTreasury.LoadAccountCoin()
                strCoinIATACode = objTreasury.CoinIATACode

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MsgBox("!No se pudo cargar la moneda de la cuenta¡")
            End Try

            If mstrLocalCoin = strCoinIATACode Then
                Me.txtTRM.Enabled = False
                Me.txtTRM.Text = 0.0
            Else
                Try
                    Me.txtTRM.Enabled = True
                    objTreasury.UdlFileName = gstrBackOfficeUDLName
                    objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                    objTreasury.CoinIATACode = strCoinIATACode
                    objTreasury.LoadTRM()

                    If (objTreasury.TRM) > 0 Then
                        Me.txtTRM.Text = Format(objTreasury.TRM, "###,###,###.00")
                    Else
                        Me.txtTRM.Text = 0.0
                    End If

                Catch ex As Exception
                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                    MsgBox(ex.Message) '"!No se pudo cargar el TRM para hoy¡"
                Finally
                    objTreasury = Nothing
                End Try
            End If
        End Sub

        Private Sub txtTRM_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTRM.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtTRM_LostFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTRM.LostFocus
            txtTRM.Text = Format(CDec(txtTRM.Text), "###,###,##0.00") 'Modificacion rfa
        End Sub

        Private Function VerifyIfDateClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.InitialDate = Me.dtmDate.Value
                objTreasury.AccountNumber = Me.ReturnAccountNumber(cboListTreasuryAccounts.Text)

                Return objTreasury.VerifyIFClosedByTime

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub dtmDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtmDate.ValueChanged
            If DateDiff(DateInterval.DayOfYear, Date.Today, Me.dtmDate.Value) < 0 Then
                If VerifyIfDateClosed() = True Then
                    MsgBox("No se puede realizar el recibo de caja para el día" & "  " & Me.dtmDate.Text & "  " & ". ¡Ya existe cierre de caja o contable!", MsgBoxStyle.Exclamation)
                    SetNewDate()
                End If
            End If
        End Sub

        Private Function SetNewDate()
            RemoveHandler dtmDate.ValueChanged, AddressOf dtmDate_ValueChanged

            Me.dtmDate.Value = New DateTime(Year(Date.Today), Month(Date.Today), Microsoft.VisualBasic.DateAndTime.Day(Date.Today))
            Me.dtmDate.Refresh()

            If DateDiff(DateInterval.DayOfYear, Date.Today, Me.dtmDate.Value) < 0 Then
                SetNewDate()
            End If
            AddHandler dtmDate.ValueChanged, AddressOf dtmDate_ValueChanged
        End Function

        Private Sub cmdAnullationNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAnullationNote.Click
            Dim dtRCDate As DateTime
            dtRCDate = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Date)

            Dim DateRC As New Date(Year(dtRCDate), Month(dtRCDate), DateAndTime.Day(dtRCDate))
            Dim DateToDay As New Date(Year(Today), Month(Today), DateAndTime.Day(Today))

            If DateDiff(DateInterval.Day, DateRC, DateToDay) > 0 Then
                MsgBox("!No puede anular una nota anterior a la fecha¡")
                Exit Sub
            End If

            Call Devolution()
        End Sub

        Private Function Devolution()
            Dim intDocToAnnul As Integer
            Dim objTreasuryNotes As New Treasury.TreasuryWithdrawal
            Dim strEstado As String

            strEstado = CType(grdList.Item(grdList.CurrentCell.RowNumber, 5), String)
            Try
                If strEstado.ToUpper <> "ACTIVO" Then
                    MsgBox("¡La Nota ya se encuentra anulada!")
                    Exit Function
                Else
                    objTreasuryNotes.UdlFileName = gstrBackOfficeUDLName
                    objTreasuryNotes.DocumentNumber = grdList.Item(grdList.CurrentCell.RowNumber, 1)
                    objTreasuryNotes.AccountingDocumentID = AccountingDocumentID
                    objTreasuryNotes.TravelAgencyBranchID = gintTravelAgencyBranchID
                    objTreasuryNotes.TreasuryTransactionTypeID = Me.TransactionTypeID

                    objTreasuryNotes.SaveAnullationNotes(gstrUsuario)

                    MsgBox("Nota:" & CType(grdList.Item(grdList.CurrentCell.RowNumber, 1), String) & " Anulada")

                    Endtransaction()
                End If
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MsgBox("!Error al Anular la Nota¡" & vbCr + ex.Message)
            Finally
                objTreasuryNotes = Nothing
            End Try
        End Function

        Private Sub txtValorNota_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValorNota.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtValueToPay_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValueToPay.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub cmdAddPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddPayment.Click
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            If ValidatePayments() = True Then
                Call AddPaymentToGrid()
                Call PaymentTotalAmount()
                Call Totalice()
            End If
        End Sub

        Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
            DeletepaymentFromGrid()
            Call PaymentTotalAmount()
            Call Totalice()
            Me.grdPayment.Refresh()
        End Sub

        Private Function ValidatePayments() As Boolean
            Dim blnValidate As Boolean = True
            If Len(Me.txtValueToPay.Text) > 0 Then
                If CType(Me.txtValueToPay.Text, Decimal) <= 0 Then
                    If ComparePaymentsToTotal() = True Then
                        blnValidate = False
                        MsgBox("¡Verifique las formas de pago!")
                        Exit Function
                    End If
                End If
            Else
                blnValidate = False
                MsgBox("¡Verifique las formas de pago!")
                Exit Function
            End If

            If Len(Me.txtValorNota.Text) > 0 Then
                If CDec(Me.txtValorNota.Text) <= 0 Then
                    blnValidate = False
                    MsgBox("¡Debe digitar una cantidad!")
                    Exit Function
                End If
            End If

            If CType(Me.txtValueToPay.Text, Decimal) > mdecRemainningPayment Then
                MsgBox("¡El valor digitado supera el saldo!")
                blnValidate = False
                Exit Function
            End If

            If Me.txtCheckNumber.Enabled = True Then
                If Me.txtCheckNumber.Text = "" Then
                    blnValidate = False
                    MsgBox("¡Digite el número del cheque!")
                    Exit Function
                End If
            End If

            If Me.cboPaymentMethodS.SelectedIndex = 0 Then
                blnValidate = False
                MsgBox("Seleccione una Forma de pago")
                Exit Function
            End If
            Return blnValidate
        End Function

        Private Function AddPaymentToGrid()
            Dim intIndex As Integer
            Dim drRow As DataRow
            Dim decChashVal As Decimal = 0   'AddToCash()

            drRow = mdsPaymentDetail.Tables(0).NewRow
            drRow.Item(0) = Me.cboPaymentMethodS.SelectedIndex  'PaymentMethodID
            drRow.Item(1) = 0  'DocumentNumber()
            drRow.Item(2) = Me.AccountingDocumentID   'AccountingDocumentID()
            drRow.Item(3) = gintTravelAgencyBranchID 'AgencyBranchID()

            drRow.Item(5) = decChashVal + CType(Me.txtValueToPay.Text, Decimal) 'Amount    
            drRow.Item(6) = 0

            Select Case cboPaymentMethodS.SelectedIndex

                Case 1  'Tarjeta 
                    drRow.Item(4) = Me.txtCheckNumber.Text 'Number
                    drRow.Item(7) = Me.txtVoucher.Text  'AuthorizationCode()
                    drRow.Item(9) = Me.txtCheckNumber.Text 'Number

                Case 2  'Cash
                    drRow.Item(4) = "Nota de Tesoreria en Efectivo"  'Detail
                    drRow.Item(7) = "Efectivo"   'AuthorizationCode()
                    drRow.Item(9) = "Efectivo"  'Number
                Case 3  'Check  
                    drRow.Item(4) = Me.txtCheckNumber.Text 'Number
                    drRow.Item(7) = Me.txtVoucher.Text  'AuthorizationCode()
                    drRow.Item(9) = Me.txtCheckNumber.Text 'Number
                Case Else
            End Select

            drRow.Item(8) = CType(Me.cboPaymentMethodS.SelectedItem, String)  'PaymentMethodName
            mdsPaymentDetail.Tables(0).Rows.Add(drRow)

            If mdsPaymentDetail.Tables(0).Rows.Count > 0 Then
                Call StylePayments()
            End If
        End Function

        Private Sub StylePayments()
            Me.grdPayment.DataSource = mdsPaymentDetail.Tables("PaymentMethod")
            Me.grdPayment.TableStyles(0).MappingName = mdsPaymentDetail.Tables("PaymentMethod").TableName
            Me.grdPayment.TableStyles(0).GridColumnStyles(0).MappingName = "PaymentMethodID"
            Me.grdPayment.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
            Me.grdPayment.TableStyles(0).GridColumnStyles(2).MappingName = "AccountingDocumentID"
            Me.grdPayment.TableStyles(0).GridColumnStyles(3).MappingName = "AgencyBranchID"
            Me.grdPayment.TableStyles(0).GridColumnStyles(4).MappingName = "Detail"
            Me.grdPayment.TableStyles(0).GridColumnStyles(5).MappingName = "Amount"
            Me.grdPayment.TableStyles(0).GridColumnStyles(6).MappingName = "CustomerCardsID"
            Me.grdPayment.TableStyles(0).GridColumnStyles(7).MappingName = "AuthorizationCode"
            Me.grdPayment.TableStyles(0).GridColumnStyles(8).MappingName = "PaymentMethodName"
            Me.grdPayment.TableStyles(0).GridColumnStyles(9).MappingName = "Number"
        End Sub

        Private Sub PaymentTotalAmount()
            Dim intIndex As Integer
            Dim decTotalAmount As Decimal

            decTotalAmount = 0.0
            If mdsPaymentDetail.Tables(0).Rows.Count > 0 Then
                For intIndex = 0 To mdsPaymentDetail.Tables(0).Rows.Count - 1
                    decTotalAmount = decTotalAmount + mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Amount")
                Next
            End If

            mdecTotalPayment = Math.Round(decTotalAmount, gintDecimalPrecision)
            Me.txtTotalPaymetMethods.Text = Format(decTotalAmount, "###,###,###.00")
        End Sub

        Private Sub DeletepaymentFromGrid()
            If mdsPaymentDetail.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Métodos de Pago", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim actRow1 As Integer
                Dim drInvoice As DataRow
                actRow1 = Me.grdPayment.CurrentCell.RowNumber
                mdsPaymentDetail.Tables(0).Rows.RemoveAt(actRow1)
                Me.grdPayment.Refresh()
            End If
        End Sub

        Private Sub Totalice()
            mdecValueToPay = CDec(Me.txtValorNota.Text)
            mdecRemainningPayment = Math.Round(mdecValueToPay, gintDecimalPrecision) - Math.Round(mdecTotalPayment, gintDecimalPrecision)
            '***Este es el total a pagar*********************
            'Me.txtTotal.Text = Format(mdecValueToPay, "###,###,##0.00")
            Me.txtValueToPay.Text = Format(mdecRemainningPayment, "###,###,###.00")
        End Sub

        Private Sub cboPaymentMethodS_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPaymentMethodS.SelectedIndexChanged
            Select Case cboPaymentMethodS.SelectedIndex

                Case 1  'Tarjeta de credito
                    Me.lblCards.Enabled = True
                    Me.lblCards.Text = "Número de Tarjeta:"
                    Me.txtVoucher.Enabled = True
                    Me.txtVoucher.Text = ""
                    lblVoucher.Enabled = True
                    lblVoucher.Text = "Voucher:"
                    Me.txtCheckNumber.Enabled = True
                    Me.txtValueToPay.Enabled = True
                    Me.txtValueToPay.Enabled = True
                    Me.cmdAddPayment.Enabled = True

                Case 2  'Cash
                    Me.lblCards.Enabled = False
                    Me.txtVoucher.Enabled = False
                    Me.txtCheckNumber.Enabled = False
                    lblVoucher.Enabled = False
                    Me.txtValueToPay.Enabled = True
                    Me.txtValueToPay.Enabled = True
                    Me.cmdAddPayment.Enabled = True

                Case 3  'Check
                    Me.lblCards.Enabled = True
                    Me.lblCards.Text = "Número de Cheque:"
                    Me.txtVoucher.Enabled = True
                    Me.txtVoucher.Text = ""
                    lblVoucher.Enabled = True
                    lblVoucher.Text = "Código:"
                    Me.txtCheckNumber.Enabled = True
                    Me.txtValueToPay.Enabled = True
                    Me.txtValueToPay.Enabled = True
                    Me.cmdAddPayment.Enabled = True
                Case Else
                    Me.lblCards.Enabled = True
                    Me.txtVoucher.Enabled = False
                    lblVoucher.Enabled = False
                    Me.lblCards.Enabled = True
                    Me.txtCheckNumber.Enabled = False
                    Me.txtValueToPay.Enabled = False
                    Me.cmdAddPayment.Enabled = True
            End Select
        End Sub

        Private Sub txtValorNota_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValorNota.LostFocus
            Me.txtValorNota.Text = Format(CDec(Me.txtValorNota.Text), "###,###,###.00")
            Me.txtValueToPay.Text = Format(CDec(Me.txtValorNota.Text), "###,###,###.00")
            mdecRemainningPayment = CDec(Me.txtValorNota.Text)
        End Sub

        Private Sub txtValueToPay_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValueToPay.LostFocus
            Me.txtValueToPay.Text = Format(CDec(Me.txtValueToPay.Text), "###,###,###.00")
        End Sub

        Private Sub CreatePaymentMethods()
            Dim objPaymentMethods As New Treasury.clsCreateTreassuryDatasets
            mdsPaymentDetail = objPaymentMethods.CreatePaymentMethods
            objPaymentMethods = Nothing
        End Sub

        Private Function ComparePaymentsToTotal() As Boolean
            Dim decCompare As Decimal
            Dim blnCompare As Boolean = True

            decCompare = Math.Round(mdecValueToPay, 2) - Math.Round(mdecTotalPayment, 2)

            Select Case decCompare
                Case Is > 0
                    MsgBox("Verifique el pago")
                    'Me.lblValidate.Text = "¡El total de medios de pago es menor que el total a pagar!"
                    blnCompare = False

                Case Is < 0
                    MsgBox("Verifique el pago")
                    'Me.lblValidate.Text = "¡El total de pagos es mayor al total a pagar!"
                    blnCompare = False

                Case Is = 0
                    blnCompare = True
            End Select

            Return blnCompare
        End Function

        Private Sub cmdPrint_Click(sender As System.Object, e As System.EventArgs) Handles cmdPrint.Click
            Dim enResult As Windows.Forms.DialogResult

            Dim TheAssembly As System.Reflection.Assembly
            TheAssembly = System.Reflection.Assembly.LoadFile("D:\Personal\BOS_INTEGRA\IntegraSolution\NewTreasury\bin\Debug\NewTreasury.dll")
            Dim FrmPrintNTRange As System.Windows.Forms.Form = CType(TheAssembly.CreateInstance("MyDLLNamespace.MyDLLForm"), System.Windows.Forms.Form)
            'ACA
            'Dim ofrmPrintNT As FrmPrintNTRange
            Dim NTId As Integer
            Dim NTNumber As String
            Dim dr() As DataRow
            Dim DocId As Integer
            Dim decMonto As Decimal
            Dim strIataCoin As String
            Dim dsNT As DataSet

            If grdList.VisibleRowCount > 0 Then
                enResult = MessageBox.Show("Desea imprimir un rango de Notas?" & vbNewLine & "En caso contrario se imprimirá la Nota actual", "Impresión Notas", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If enResult = DialogResult.Yes Then 'Rango de Datos

                    'ofrmPrintNT = New FrmPrintNTRange
                    Dim ofrmPrintNT As System.Windows.Forms.Form = CType(TheAssembly.CreateInstance("MyDLLNamespace.MyDLLForm"), System.Windows.Forms.Form)
                    ofrmPrintNT.ShowDialog()
                    'ACA
                    Dim prop As System.Reflection.PropertyInfo
                    prop = ofrmPrintNT.GetType().GetProperty("Ok")
                    Dim OK As Boolean
                    OK = CType(prop.GetValue(ofrmPrintNT, Nothing), Boolean)

                    If OK Then
                        'PrintReport(ofrmPrintNT.initialNumber, ofrmPrintNT.endNumber)
                        Dim propinitialNumber As System.Reflection.PropertyInfo
                        propinitialNumber = ofrmPrintNT.GetType().GetProperty("initialNumber")

                        Dim propendNumber As System.Reflection.PropertyInfo
                        propendNumber = ofrmPrintNT.GetType().GetProperty("endNumber")

                        PrintReport(CType(propinitialNumber.GetValue(ofrmPrintNT, Nothing), String), CType(propendNumber.GetValue(ofrmPrintNT, Nothing), String))
                    End If
                Else 'Recibo Especifico
                    If Not IsNothing(grdList.CurrentCell) Then
                        NTNumber = grdList.Item(grdList.CurrentCell.RowNumber, 1)
                        'ofrmPrintNT = New FrmPrintNTRange
                        Dim ofrmPrintNT As System.Windows.Forms.Form = CType(TheAssembly.CreateInstance("MyDLLNamespace.MyDLLForm"), System.Windows.Forms.Form)
                        'ofrmPrintNT.ShowDialog()

                        Dim propinitialNumber As System.Reflection.PropertyInfo
                        propinitialNumber = ofrmPrintNT.GetType().GetProperty("initialNumber")

                        Dim propendNumber As System.Reflection.PropertyInfo
                        propendNumber = ofrmPrintNT.GetType().GetProperty("endNumber")



                        Dim propReadOnlyFrom As System.Reflection.PropertyInfo
                        propinitialNumber = ofrmPrintNT.GetType().GetProperty("IsReadOnlytxtFrom")

                        Dim propReadOnlyTo As System.Reflection.PropertyInfo
                        propendNumber = ofrmPrintNT.GetType().GetProperty("IsReadOnlytxtTo")


                        propinitialNumber.SetValue(ofrmPrintNT, NTNumber, Nothing)
                        propendNumber.SetValue(ofrmPrintNT, NTNumber, Nothing)
                        propReadOnlyFrom.SetValue(ofrmPrintNT, True, Nothing)
                        propReadOnlyTo.SetValue(ofrmPrintNT, True, Nothing)

                        'With ofrmPrintNT
                        '    .initialNumber = NTNumber
                        '    .txtFromNumber.ReadOnly = True
                        '    .endNumber = NTNumber
                        '    .txttoNumber.ReadOnly = True
                        'End With

                        ofrmPrintNT.Refresh()
                        ofrmPrintNT.ShowDialog()

                        Dim prop As System.Reflection.PropertyInfo
                        prop = ofrmPrintNT.GetType().GetProperty("Ok")
                        Dim OK As Boolean
                        OK = CType(prop.GetValue(ofrmPrintNT, Nothing), Boolean)

                        'If ofrmPrintNT.Ok Then
                        If OK Then
                            'PrintReport(NTNumber, NTNumber)
                            PrintReport(CType(propinitialNumber.GetValue(ofrmPrintNT, Nothing), String), CType(propendNumber.GetValue(ofrmPrintNT, Nothing), String))
                        End If
                    Else
                        MessageBox.Show("No se encontró la Nota seleccionado", "Impresión de Notas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    End If
                End If
            End If
        End Sub

        Private Sub PrintReport(ByVal initialNumber As String, ByVal finalNumber As String)
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField 'SR
            Dim objfrmReportView As frmReportView 'SR
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table ' SR
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo ' SR
            Dim objDatabase2 As New DataBaseCompV2.clsDbOperation
            Dim strReportPath As String = "/reports/Treasury/"
            Dim strReportName As String = "DeditTreasuryNoteReport.rpt"
            Dim intDefaultReport As Integer

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument

            rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportPath & strReportName)

            rptReport.SetParameterValue("@initialDocumentNumber", initialNumber)
            rptReport.SetParameterValue("@finalDocumentNumber", finalNumber)

            For Each MyTable In rptReport.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            PrintDocument(rptReport)
        End Sub

        Private Function PrintDocument(ByVal Report As ReportDocument)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String

            Me.PrintViewer.ReportSource = Report
            Me.PrintViewer.DisplayToolbar = True
            Me.tabListDetail.SelectedTab = Me.TabPrintView
            Me.Refresh()
        End Function
    End Class
End Namespace
