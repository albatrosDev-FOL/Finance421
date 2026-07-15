Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO
Imports WebServiceSupplierEB
Imports System.Configuration
Imports Billing

Namespace Notes
    Public Class frmAfectaFacturas2
        Inherits IntegraMenuUserC.IntegraForm
        Public blnFactura As Boolean
        Dim mintValueNote As Decimal 'SR 16022006 Estaba int
        Dim mintCustomerId As Integer
        Dim mDateNote As Date
        Dim mstrCoinIata As String
        Private mdsPaymentDetail As DataSet
        Dim mintNameCustomer As String
        Dim dsInvoice As DataSet
        Dim dsInvoicewithBalance As DataSet
        Dim mintDestino As Integer
        Dim mintValueapplied As Decimal 'SR 16022006 Estaba int
        Dim dtTicket As DataTable
        Dim dsTaxesTicket As DataSet
        Dim dsTktAnul As DataSet
        Dim mintNoteCause As Integer
        Dim mintConcepId As Integer
        Dim mintSettlementId As Integer
        Dim intThirdParty As Integer
        Dim intDebit As Decimal 'SR 16022006 Estaba Integer
        Dim MontoLetras As String
        Dim mbooconfirm As Boolean
        Dim intParcialtotal As Decimal 'SR 16022006 Estaba Integer
        Dim intvlrPenal As Decimal ' SR 16022006 Estaba Integer
        Dim intVlrDescu As Decimal ' SR 16022006 Estaba Integer
        Dim decBase As Decimal
        Dim decTRM As Decimal
        Dim isConceptElectronic As Integer
        Dim intSubproductId As Integer
        Dim strNameSub As String
        Public objparentform As Object
        Private frmPrim As frmMain

        ' NOTA CREDITO SIN REFERENCIA
        Dim sinReferenciaNC As Boolean

        ' add manuel
        Private blnIncluirReemEnReporte As Boolean 'SR 03032006
        Private alkosto As Boolean = False
        Private objParameters As Collection
        Private _enableOnlyPdf As Boolean = False
        Private mstrCoinIataCode As String
        Private iscancelnc As Boolean = False
        Private api As AmadeusApi.clsAmadeusApi
        Friend WithEvents cboSourceAccount As System.Windows.Forms.ComboBox
        Friend WithEvents DataGridTextBoxColumn8 As DataGridTextBoxColumn

        Friend WithEvents DataGridTextBoxColumn7 As DataGridTextBoxColumn


        Dim IdTypeEB_ As Integer

        Private PDFFile As Byte()

        'CJaramillo [EB] 18/01/2019
        Private onlyOneBilling As Boolean = False
        Public Property OneBilling() As Boolean
            Get
                Return onlyOneBilling
            End Get
            Set(ByVal value As Boolean)
                onlyOneBilling = value
            End Set
        End Property


        Private associatedInvoiceEB As Boolean = False
        Public Property IsAssociatedInvoiceEB() As Boolean
            Get
                Return associatedInvoiceEB
            End Get
            Set(ByVal value As Boolean)
                associatedInvoiceEB = value
            End Set
        End Property

        Public Property IdTypeEB() As Integer
            Get
                Return IdTypeEB_
            End Get
            Set(ByVal Value As Integer)
                IdTypeEB_ = Value
            End Set
        End Property
        Public Property CoinIATACode() As String
            Get
                Return mstrCoinIataCode
            End Get
            Set(ByVal Value As String)
                mstrCoinIataCode = Value
            End Set
        End Property
        Private mdteDteNoteCredit As DateTime
        Public Property DateNoteCredit() As DateTime
            Get
                Return mdteDteNoteCredit
            End Get
            Set(ByVal Value As DateTime)
                mdteDteNoteCredit = Value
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
        Friend WithEvents lblVlrNota As IntegraMenuUserC.uscLabel
        Friend WithEvents dtGridInvoice As System.Windows.Forms.DataGrid
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents Button3 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmbDocAfectar As System.Windows.Forms.ComboBox
        Friend WithEvents lblDocumentos As IntegraMenuUserC.uscLabel
        Friend WithEvents txtVlrNota As System.Windows.Forms.TextBox
        Friend WithEvents txtVlrPorAplicar As System.Windows.Forms.TextBox
        Friend WithEvents lblPorAplicar As IntegraMenuUserC.uscLabel
        Friend WithEvents txtVlraplicado As System.Windows.Forms.TextBox
        Friend WithEvents lblVlrAplicado As IntegraMenuUserC.uscLabel
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomerA As IntegraMenuUserC.uscLabel
        Friend WithEvents dtgrBalance As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents btnSelecInvoice As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ttipbtnSelecInvoice As System.Windows.Forms.ToolTip
        Friend WithEvents btnRemoveInvoice As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ttipbtnRemoveInvoice As System.Windows.Forms.ToolTip
        Friend WithEvents btnSaveNote As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNumberInvoice As IntegraMenuUserC.uscLabel
        Friend WithEvents txtNumberInvoice As System.Windows.Forms.TextBox
        Friend WithEvents txtObservation As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cboCashAccountNumber As System.Windows.Forms.ComboBox
        Friend WithEvents cboPaymentMethodS As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Me.lblVlrNota = New IntegraMenuUserC.uscLabel()
            Me.lblDocumentos = New IntegraMenuUserC.uscLabel()
            Me.txtVlrNota = New System.Windows.Forms.TextBox()
            Me.txtVlrPorAplicar = New System.Windows.Forms.TextBox()
            Me.lblPorAplicar = New IntegraMenuUserC.uscLabel()
            Me.cmbDocAfectar = New System.Windows.Forms.ComboBox()
            Me.dtGridInvoice = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.btnSaveNote = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnSelecInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnRemoveInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.dtgrBalance = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.txtObservation = New System.Windows.Forms.TextBox()
            Me.txtVlraplicado = New System.Windows.Forms.TextBox()
            Me.lblVlrAplicado = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.Button3 = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.lblCustomerA = New IntegraMenuUserC.uscLabel()
            Me.ttipbtnSelecInvoice = New System.Windows.Forms.ToolTip(Me.components)
            Me.ttipbtnRemoveInvoice = New System.Windows.Forms.ToolTip(Me.components)
            Me.lblNumberInvoice = New IntegraMenuUserC.uscLabel()
            Me.txtNumberInvoice = New System.Windows.Forms.TextBox()
            Me.cboCashAccountNumber = New System.Windows.Forms.ComboBox()
            Me.cboPaymentMethodS = New System.Windows.Forms.ComboBox()
            Me.cboSourceAccount = New System.Windows.Forms.ComboBox()
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dtgrBalance, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'lblVlrNota
            '
            Me.lblVlrNota.AutoSize = True
            Me.lblVlrNota.Location = New System.Drawing.Point(519, 27)
            Me.lblVlrNota.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblVlrNota.Name = "lblVlrNota"
            Me.lblVlrNota.Size = New System.Drawing.Size(131, 25)
            Me.lblVlrNota.TabIndex = 42
            Me.lblVlrNota.Text = "Valor Nota  :"
            '
            'lblDocumentos
            '
            Me.lblDocumentos.AutoSize = True
            Me.lblDocumentos.Location = New System.Drawing.Point(21, 27)
            Me.lblDocumentos.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblDocumentos.Name = "lblDocumentos"
            Me.lblDocumentos.Size = New System.Drawing.Size(133, 25)
            Me.lblDocumentos.TabIndex = 41
            Me.lblDocumentos.Text = "Documento :"
            Me.lblDocumentos.Visible = False
            '
            'txtVlrNota
            '
            Me.txtVlrNota.Location = New System.Drawing.Point(716, 22)
            Me.txtVlrNota.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.txtVlrNota.Name = "txtVlrNota"
            Me.txtVlrNota.ReadOnly = True
            Me.txtVlrNota.Size = New System.Drawing.Size(214, 31)
            Me.txtVlrNota.TabIndex = 43
            '
            'txtVlrPorAplicar
            '
            Me.txtVlrPorAplicar.Location = New System.Drawing.Point(716, 69)
            Me.txtVlrPorAplicar.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.txtVlrPorAplicar.Name = "txtVlrPorAplicar"
            Me.txtVlrPorAplicar.ReadOnly = True
            Me.txtVlrPorAplicar.Size = New System.Drawing.Size(214, 31)
            Me.txtVlrPorAplicar.TabIndex = 46
            '
            'lblPorAplicar
            '
            Me.lblPorAplicar.AutoSize = True
            Me.lblPorAplicar.Location = New System.Drawing.Point(524, 73)
            Me.lblPorAplicar.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblPorAplicar.Name = "lblPorAplicar"
            Me.lblPorAplicar.Size = New System.Drawing.Size(129, 25)
            Me.lblPorAplicar.TabIndex = 45
            Me.lblPorAplicar.Text = "Por Aplicar :"
            '
            'cmbDocAfectar
            '
            Me.cmbDocAfectar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbDocAfectar.Location = New System.Drawing.Point(291, 27)
            Me.cmbDocAfectar.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.cmbDocAfectar.Name = "cmbDocAfectar"
            Me.cmbDocAfectar.Size = New System.Drawing.Size(206, 33)
            Me.cmbDocAfectar.TabIndex = 40
            Me.cmbDocAfectar.Visible = False
            '
            'dtGridInvoice
            '
            Me.dtGridInvoice.AllowSorting = False
            Me.dtGridInvoice.CaptionText = "Factura Seleccionada"
            Me.dtGridInvoice.DataMember = ""
            Me.dtGridInvoice.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtGridInvoice.Location = New System.Drawing.Point(558, 162)
            Me.dtGridInvoice.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.dtGridInvoice.Name = "dtGridInvoice"
            Me.dtGridInvoice.ReadOnly = True
            Me.dtGridInvoice.Size = New System.Drawing.Size(374, 345)
            Me.dtGridInvoice.TabIndex = 7
            Me.dtGridInvoice.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.dtGridInvoice
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn8})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Factura"
            Me.DataGridTextBoxColumn3.Width = 65
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn4.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn4.Width = 70
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn5.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Aplicado"
            Me.DataGridTextBoxColumn5.Width = 70
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Electronic"
            Me.DataGridTextBoxColumn8.Width = 0
            '
            'btnSaveNote
            '
            Me.btnSaveNote.Location = New System.Drawing.Point(690, 691)
            Me.btnSaveNote.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.btnSaveNote.Name = "btnSaveNote"
            Me.btnSaveNote.Size = New System.Drawing.Size(116, 41)
            Me.btnSaveNote.TabIndex = 4
            Me.btnSaveNote.Text = "Aceptar"
            '
            'btnSelecInvoice
            '
            Me.btnSelecInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnSelecInvoice.Location = New System.Drawing.Point(441, 289)
            Me.btnSelecInvoice.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.btnSelecInvoice.Name = "btnSelecInvoice"
            Me.btnSelecInvoice.Size = New System.Drawing.Size(58, 41)
            Me.btnSelecInvoice.TabIndex = 0
            Me.btnSelecInvoice.Text = ">>>"
            Me.ttipbtnSelecInvoice.SetToolTip(Me.btnSelecInvoice, "Seleccionar Factura")
            '
            'btnRemoveInvoice
            '
            Me.btnRemoveInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnRemoveInvoice.Location = New System.Drawing.Point(441, 347)
            Me.btnRemoveInvoice.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.btnRemoveInvoice.Name = "btnRemoveInvoice"
            Me.btnRemoveInvoice.Size = New System.Drawing.Size(58, 41)
            Me.btnRemoveInvoice.TabIndex = 1
            Me.btnRemoveInvoice.Text = "<<<"
            Me.ttipbtnRemoveInvoice.SetToolTip(Me.btnRemoveInvoice, "Devolver Factura")
            '
            'dtgrBalance
            '
            Me.dtgrBalance.AllowSorting = False
            Me.dtgrBalance.CaptionText = "Saldo por factura"
            Me.dtgrBalance.DataMember = ""
            Me.dtgrBalance.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgrBalance.Location = New System.Drawing.Point(18, 162)
            Me.dtgrBalance.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.dtgrBalance.Name = "dtgrBalance"
            Me.dtgrBalance.ReadOnly = True
            Me.dtgrBalance.Size = New System.Drawing.Size(360, 345)
            Me.dtgrBalance.TabIndex = 11
            Me.dtgrBalance.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtgrBalance
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Factura"
            Me.DataGridTextBoxColumn1.Width = 80
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn2.Width = 80
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "InvoiceId"
            Me.DataGridTextBoxColumn6.NullText = ""
            Me.DataGridTextBoxColumn6.Width = 0
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Electronic"
            Me.DataGridTextBoxColumn7.Width = 0
            '
            'txtObservation
            '
            Me.txtObservation.Location = New System.Drawing.Point(18, 620)
            Me.txtObservation.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.txtObservation.Multiline = True
            Me.txtObservation.Name = "txtObservation"
            Me.txtObservation.Size = New System.Drawing.Size(878, 42)
            Me.txtObservation.TabIndex = 3
            '
            'txtVlraplicado
            '
            Me.txtVlraplicado.Location = New System.Drawing.Point(291, 75)
            Me.txtVlraplicado.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.txtVlraplicado.Name = "txtVlraplicado"
            Me.txtVlraplicado.ReadOnly = True
            Me.txtVlraplicado.Size = New System.Drawing.Size(199, 31)
            Me.txtVlraplicado.TabIndex = 44
            '
            'lblVlrAplicado
            '
            Me.lblVlrAplicado.AutoSize = True
            Me.lblVlrAplicado.Location = New System.Drawing.Point(21, 73)
            Me.lblVlrAplicado.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblVlrAplicado.Name = "lblVlrAplicado"
            Me.lblVlrAplicado.Size = New System.Drawing.Size(163, 25)
            Me.lblVlrAplicado.TabIndex = 13
            Me.lblVlrAplicado.Text = "Valor Aplicado :"
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(15, 583)
            Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(168, 25)
            Me.Label5.TabIndex = 17
            Me.Label5.Text = "Observaciones :"
            '
            'Button3
            '
            Me.Button3.Location = New System.Drawing.Point(816, 691)
            Me.Button3.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.Button3.Name = "Button3"
            Me.Button3.Size = New System.Drawing.Size(116, 41)
            Me.Button3.TabIndex = 5
            Me.Button3.Text = "Cancelar"
            '
            'txtCustomer
            '
            Me.txtCustomer.Enabled = False
            Me.txtCustomer.Location = New System.Drawing.Point(195, 116)
            Me.txtCustomer.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(634, 31)
            Me.txtCustomer.TabIndex = 48
            '
            'lblCustomerA
            '
            Me.lblCustomerA.AutoSize = True
            Me.lblCustomerA.Enabled = False
            Me.lblCustomerA.Location = New System.Drawing.Point(21, 120)
            Me.lblCustomerA.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblCustomerA.Name = "lblCustomerA"
            Me.lblCustomerA.Size = New System.Drawing.Size(91, 25)
            Me.lblCustomerA.TabIndex = 47
            Me.lblCustomerA.Text = "Cliente :"
            '
            'lblNumberInvoice
            '
            Me.lblNumberInvoice.AutoSize = True
            Me.lblNumberInvoice.Location = New System.Drawing.Point(15, 541)
            Me.lblNumberInvoice.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblNumberInvoice.Name = "lblNumberInvoice"
            Me.lblNumberInvoice.Size = New System.Drawing.Size(130, 25)
            Me.lblNumberInvoice.TabIndex = 68
            Me.lblNumberInvoice.Text = "No.Factura :"
            '
            'txtNumberInvoice
            '
            Me.txtNumberInvoice.Location = New System.Drawing.Point(154, 536)
            Me.txtNumberInvoice.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.txtNumberInvoice.Name = "txtNumberInvoice"
            Me.txtNumberInvoice.Size = New System.Drawing.Size(178, 31)
            Me.txtNumberInvoice.TabIndex = 2
            '
            'cboCashAccountNumber
            '
            Me.cboCashAccountNumber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCashAccountNumber.Location = New System.Drawing.Point(658, 330)
            Me.cboCashAccountNumber.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.cboCashAccountNumber.Name = "cboCashAccountNumber"
            Me.cboCashAccountNumber.Size = New System.Drawing.Size(16, 33)
            Me.cboCashAccountNumber.TabIndex = 70
            Me.cboCashAccountNumber.TabStop = False
            Me.cboCashAccountNumber.Visible = False
            '
            'cboPaymentMethodS
            '
            Me.cboPaymentMethodS.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.cboPaymentMethodS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboPaymentMethodS.Enabled = False
            Me.cboPaymentMethodS.Location = New System.Drawing.Point(906, 620)
            Me.cboPaymentMethodS.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.cboPaymentMethodS.Name = "cboPaymentMethodS"
            Me.cboPaymentMethodS.Size = New System.Drawing.Size(26, 33)
            Me.cboPaymentMethodS.TabIndex = 71
            Me.cboPaymentMethodS.Visible = False
            '
            'cboSourceAccount
            '
            Me.cboSourceAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboSourceAccount.Location = New System.Drawing.Point(756, 292)
            Me.cboSourceAccount.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.cboSourceAccount.Name = "cboSourceAccount"
            Me.cboSourceAccount.Size = New System.Drawing.Size(16, 33)
            Me.cboSourceAccount.TabIndex = 69
            Me.cboSourceAccount.Visible = False
            '
            'frmAfectaFacturas2
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
            Me.ClientSize = New System.Drawing.Size(954, 750)
            Me.Controls.Add(Me.lblNumberInvoice)
            Me.Controls.Add(Me.txtNumberInvoice)
            Me.Controls.Add(Me.txtCustomer)
            Me.Controls.Add(Me.txtVlraplicado)
            Me.Controls.Add(Me.txtObservation)
            Me.Controls.Add(Me.txtVlrPorAplicar)
            Me.Controls.Add(Me.txtVlrNota)
            Me.Controls.Add(Me.lblCustomerA)
            Me.Controls.Add(Me.Button3)
            Me.Controls.Add(Me.Label5)
            Me.Controls.Add(Me.lblVlrAplicado)
            Me.Controls.Add(Me.dtgrBalance)
            Me.Controls.Add(Me.btnRemoveInvoice)
            Me.Controls.Add(Me.btnSelecInvoice)
            Me.Controls.Add(Me.btnSaveNote)
            Me.Controls.Add(Me.dtGridInvoice)
            Me.Controls.Add(Me.cmbDocAfectar)
            Me.Controls.Add(Me.lblPorAplicar)
            Me.Controls.Add(Me.lblDocumentos)
            Me.Controls.Add(Me.lblVlrNota)
            Me.Controls.Add(Me.cboSourceAccount)
            Me.Controls.Add(Me.cboCashAccountNumber)
            Me.Controls.Add(Me.cboPaymentMethodS)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(9, 9, 9, 9)
            Me.Name = "frmAfectaFacturas2"
            Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Aplicación documentos "
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dtgrBalance, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        ' Property Tkt Anulados
        Public Property NoteCause() As Integer
            Get
                Return mintNoteCause

            End Get
            Set(ByVal Value As Integer)
                mintNoteCause = Value
            End Set
        End Property
        Public Property TktAnul() As DataSet
            Get
                Return (dsTktAnul)

            End Get
            Set(ByVal Value As DataSet)
                dsTktAnul = Value
            End Set
        End Property
        Public Property IdThirparty() As Integer
            Get
                Return intThirdParty
            End Get
            Set(ByVal Value As Integer)
                intThirdParty = Value
            End Set
        End Property
        Public Property TaxesTicket() As DataSet
            Get
                Return (dsTaxesTicket)
            End Get
            Set(ByVal Value As DataSet)
                dsTaxesTicket = Value
            End Set
        End Property
        Public Property IsElectronic() As Integer
            Get
                Return isConceptElectronic
            End Get
            Set(ByVal Value As Integer)
                isConceptElectronic = Value
            End Set
        End Property
        Public Property Ticket() As DataTable
            Get
                Return dtTicket
            End Get
            Set(ByVal Value As DataTable)
                dtTicket = Value
            End Set
        End Property
        Public Property Destino() As String
            Get
                Return mintDestino
            End Get
            Set(ByVal Value As String)
                mintDestino = Value
            End Set
        End Property
        Public Property Penalidad() As Decimal 'SR 16022006
            Get
                Return intvlrPenal
            End Get
            Set(ByVal Value As Decimal)
                intvlrPenal = Value
            End Set
        End Property
        Public Property Descuento() As Decimal ' SR 16022005
            Get
                Return intVlrDescu
            End Get
            Set(ByVal Value As Decimal)
                intVlrDescu = Value
            End Set
        End Property
        Public Property Base() As Decimal
            Get
                Return decBase
            End Get
            Set(ByVal Value As Decimal)
                decBase = Value
            End Set
        End Property
        Public Property TRM() As Decimal
            Get
                Return decTRM
            End Get
            Set(ByVal Value As Decimal)
                decTRM = Value
            End Set
        End Property
        Public Property SubproductId() As Integer
            Get
                Return intSubproductId
            End Get
            Set(ByVal Value As Integer)
                intSubproductId = Value
            End Set
        End Property
        Public Property NameSub() As Integer
            Get
                Return strNameSub
            End Get
            Set(ByVal Value As Integer)
                strNameSub = Value
            End Set
        End Property
        Public Property NoteValue() As Decimal
            Get
                Return (mintValueNote)

            End Get
            Set(ByVal Value As Decimal)
                mintValueNote = Value
            End Set
        End Property
        Public Property Customerid() As Integer
            Get
                Return (mintCustomerId)
            End Get
            Set(ByVal Value As Integer)
                mintCustomerId = Value
            End Set
        End Property
        Public Property ConceptId() As Integer
            Get
                Return (mintConcepId)
            End Get
            Set(ByVal Value As Integer)
                mintConcepId = Value
            End Set
        End Property
        Public Property SettlementId() As Integer
            Get
                Return (mintSettlementId)
            End Get
            Set(ByVal Value As Integer)
                mintSettlementId = Value
            End Set
        End Property
        Public Property DateNote() As Date
            Get
                Return (mDateNote)

            End Get
            Set(ByVal Value As Date)
                mDateNote = Value
            End Set
        End Property
        Public Property CoinIata() As String
            Get
                Return (mstrCoinIata)

            End Get
            Set(ByVal Value As String)
                mstrCoinIata = Value
            End Set
        End Property
        Public Property NameCustomer() As String
            Get
                Return (mintNameCustomer)

            End Get
            Set(ByVal Value As String)
                mintNameCustomer = Value
            End Set
        End Property
        Public Property ConfirmValue() As Boolean
            Get
                Return mbooconfirm
            End Get
            Set(ByVal Value As Boolean)
                mbooconfirm = Value
            End Set
        End Property
        Public Property IncluirReemEnReporte() As Boolean
            Get
                Return blnIncluirReemEnReporte
            End Get
            Set(ByVal Value As Boolean)
                blnIncluirReemEnReporte = Value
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

        Public Property Iscancelnc1 As Boolean
            Get
                Return iscancelnc
            End Get
            Set(value As Boolean)
                iscancelnc = value
            End Set
        End Property

#Region "Nota Credito SinReferencia"
        Public Property SinReferencia As Boolean
            Get
                Return sinReferenciaNC
            End Get
            Set(value As Boolean)
                sinReferenciaNC = value
            End Set
        End Property
#End Region




        Public Sub LoadDoc(Optional ByVal onlyElectronicBilling As Boolean = False)
            If blnFactura Then
                cmbDocAfectar.Items.Add("Facturas")
                cmbDocAfectar.Items.Add("Depósito")
                'CJaramillo [EB]
                LoadInvoicewithBalance(onlyElectronicBilling)
            Else
                cmbDocAfectar.Items.Add("Cuentas")
            End If
        End Sub
        Private Sub LoadPaymentMethods()
            Me.cboPaymentMethodS.Refresh()
            Me.cboPaymentMethodS.Items.Add("Seleccione una forma de pago")
            Me.cboPaymentMethodS.Items.Add("Tarjeta de Credito")            '1	Tarjeta de Credito(CC)
            Me.cboPaymentMethodS.Items.Add("Efectivo")                      '2  Efectivo(CA)
            Me.cboPaymentMethodS.Items.Add("Cheque")                        '3  Cheque(CH)
            Me.cboPaymentMethodS.SelectedIndex = 2
        End Sub
        Private Sub frmAfectaFacturas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbSaveToolBarState(Me.Name)
            Dim Customer As Customer.clsCustomer
            ''txtVlrNota.Text = mintValueNote
            txtVlrNota.Text = Format(CDec(mintValueNote), "###,###,###.00")
            ''txtVlrPorAplicar.Text = mintValueNote
            txtVlrPorAplicar.Text = Format(Val(mintValueNote), "###,###,###.00")
            txtCustomer.Text = mintNameCustomer
            txtCustomer.Tag = mintCustomerId
            ''LoadInvoicewithBalance()
            ListAccountNumberS()
            ListAccountNumber(True)
            LoadPaymentMethods()
            Select Case Me.Destino
                Case 0
                    Me.cmbDocAfectar.SelectedIndex = 0
                    'Case 1
                    '   Me.cmbDocAfectar.SelectedIndex = 1
                    'Case 2
                    '   Me.cmbDocAfectar.SelectedIndex = 2
            End Select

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
        Private Function DefaultAccount() As String
            Dim intBankID As Integer
            Dim strAccount As String

            Dim objTreasuryAccounts As New TreasuryAccounts.clsTreasuryAccounts

            Try
                objTreasuryAccounts.UdlFileName = gstrBackOfficeUDLName
                objTreasuryAccounts.AgencyBranchID = gintTravelAgencyBranchID
                With objTreasuryAccounts
                    .LoadDefault()
                    objTreasuryAccounts.UdlFileName = gstrBackOfficeUDLName

                    Return objTreasuryAccounts.BankID

                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasuryAccounts = Nothing
            End Try
        End Function
        Private Function ListAccountNumberS()
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                dsDataSet = objTreasury.ListCashGeneralBox(mstrCoinIata)
                Me.cboSourceAccount.DataSource = dsDataSet.Tables(0)
                Me.cboSourceAccount.DisplayMember = "Number"
                Me.cboSourceAccount.ValueMember = "AccountID"
                'Me.cboSourceAccount.SelectedValue = DefaultAccount()




            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Function
        Public Function LoadInvoicewithBalance(ByVal onlyElectronicBilling As Boolean)
            If Me.NoteCause = Billing.clsNote.enNoteCause.OtherNoted Then
                'Cargara facturas del cliente con Saldo y valores en Cero
                intDebit = 1
            Else
                ' Cargara solo facturas del cliente con Saldo 
                intDebit = 2
            End If

            Dim dt As DataColumn
            Dim Customer As New Customer.clsCustomer

            Customer.ID = mintCustomerId
            Customer.Debit = intDebit
            Customer.TravelAgencyBranchID = gintTravelAgencyBranchID
            Customer.Moneda = Me.CoinIata
            Customer.UdlFileName = gstrBackOfficeUDLName
            Customer.FechaNota = Me.DateNote

            dsInvoicewithBalance = Customer.LoadInvoicesWithBalance(onlyElectronicBilling)
            dtgrBalance.DataSource = dsInvoicewithBalance.Tables(0)
            dtgrBalance.TableStyles(0).MappingName = dsInvoicewithBalance.Tables(0).TableName
            dtgrBalance.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            dtgrBalance.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
            dtgrBalance.TableStyles(0).GridColumnStyles(2).MappingName = "InvoiceId"
            dtgrBalance.TableStyles(0).GridColumnStyles(3).MappingName = "ElectronicBilling"
            dsInvoice = New DataSet
            dsInvoice.Tables.Add("Invoice")
            dsInvoice.Tables(0).Columns.Add("Invoicenumber")
            dsInvoice.Tables(0).Columns.Add("BalanceValue")
            dt = New DataColumn("ValorAplicado")
            dt.DataType = System.Type.GetType("System.Decimal")
            dsInvoice.Tables(0).Columns.Add(dt)
            dsInvoice.Tables(0).Columns.Add("InvoiceId")
            dsInvoice.Tables(0).Columns.Add("ElectronicBilling")
        End Function

        Private Sub btnSelecInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelecInvoice.Click

            Dim frmApli As frmvlrapli

            frmApli = New frmvlrapli
            frmApli.txtValueNote.Text = txtVlrNota.Text
            frmApli.txtInvoice.Text = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 0)
            frmApli.txtInvoice.Tag = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 1)
            frmApli.txtInvoice.Tag = Format(CDec(frmApli.txtInvoice.Tag), "###,###,###.00")
            frmApli.InvoiceId = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 2)
            frmApli.txtValueNote.Tag = txtVlrPorAplicar.Text


            If Me.NoteCause = Billing.clsNote.enNoteCause.OtherNoted Then
                frmApli.txtVlrParcial.Tag = 5
            End If

            frmApli.ShowDialog()
            If frmApli.Confirm = False Then
                Exit Sub
            End If

            If dsInvoice.Tables(0).Select("InvoiceId=" & Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 2)).Length > 0 Then
                MsgBox("La factura ya se encuentra registrada", MsgBoxStyle.Information, Me.Text)
                Exit Sub
            End If
            'CJaramillo [EB] EN caso de tener solo una factura por nota, se valida que al momento
            If onlyOneBilling Then
                If dsInvoice.Tables(0).Rows.Count > 0 Then
                    If dsInvoice.Tables(0).Select("InvoiceId<>" & Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 2).ToString()).Length > 0 Then
                        MsgBox("Solo se puede ingresar una factura para este tipo de notas.", MsgBoxStyle.Information, Me.Text)
                        Exit Sub
                    End If
                End If
            End If

            Dim decValorAplicado As Decimal   'Estaba int SR 18022006
            Dim aplicadoDec As Decimal 'Estaba int SR 18022006
            ''Dim intParcialtotal As Integer

            If txtVlrPorAplicar.Text = 0 Then
                MessageBox.Show("Total de la Nota ya aplicado", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                Dim intValueInvoice As Decimal 'Estaba int SR 18022006

                If dsInvoicewithBalance.Tables(0).Rows.Count = 0 Then
                    MessageBox.Show("No hay mas información en la lista", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    intValueInvoice = intValueInvoice + Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 1)


                    If intValueInvoice = 0 Then

                        decValorAplicado = CDec(frmApli.txtVlrParcial.Text)
                        '''la origina decValorAplicado = decValorAplicado + frmApli.txtVlrParcial.Text
                        intParcialtotal = CDec(intParcialtotal) + CDec(decValorAplicado)
                        txtVlrPorAplicar.Text = CDec(txtVlrNota.Text) - CDec(intParcialtotal)
                        txtVlraplicado.Text = CDec(intParcialtotal)
                        txtVlraplicado.Text = Format(CDec(txtVlraplicado.Text), "###,###,###.00")

                        Dim poraplica As Decimal  'Estaba int SR 18022006
                        poraplica = txtVlrPorAplicar.Text
                        txtVlrPorAplicar.Text = Format(poraplica, "###,###,###.00")

                        Dim totalp As Decimal   'estaba int SR 18022006
                        totalp = Val(txtVlraplicado.Text) + CDec(decValorAplicado)

                        ''txtVlraplicado.Text = Val(txtVlraplicado.Text) + Val(decValorAplicado)

                        Dim aplicados As Decimal   'Estaba int SR 18022006
                        aplicados = txtVlraplicado.Text
                        txtVlraplicado.Text = Format(aplicados, "###,###,###.00")

                        'txtVlraplicado.Text = Val(txtVlraplicado.Text) + Val(decValorAplicado)
                        '' arrreglo aplicadoDec = CDec(txtVlraplicado.Text)
                        '' arreglo txtVlraplicado.Text = Val(aplicadoDec) + Val(decValorAplicado)


                        ''Dim aplicad As Integer
                        ''aplicad = txtVlraplicado.Text
                        ''txtVlraplicado.Text = Format(aplicad, "###,###,###.##")

                        ''' la original intParcialtotal = Val(intParcialtotal) + Val(decValorAplicado)

                        ''txtVlrPorAplicar.Text = Val(txtVlrNota.Text) - Val(intParcialtotal)
                        txtVlrPorAplicar.Text = CDec(txtVlrNota.Text) - Val(intParcialtotal)


                    Else

                        If Me.NoteCause = Billing.clsNote.enNoteCause.OtherNoted Then
                            decValorAplicado = CDec(frmApli.txtVlrParcial.Text)
                            intParcialtotal = CDec(intParcialtotal) + CDec(decValorAplicado)
                            txtVlrPorAplicar.Text = CDec(txtVlrNota.Text) - CDec(intParcialtotal)
                            txtVlraplicado.Text = CDec(intParcialtotal)
                            txtVlraplicado.Text = Format(CDec(txtVlraplicado.Text), "###,###,###.00")
                            Dim poraplicar As Decimal  'Estaba int SR 18022006
                            poraplicar = txtVlrPorAplicar.Text
                            txtVlrPorAplicar.Text = Format(poraplicar, "###,###,###.00")

                            'txtVlraplicado.Text = Val(txtVlraplicado.Text) + Val(decValorAplicado)
                            Dim aplicado As Decimal  'Estaba int SR 18022006
                            aplicado = txtVlraplicado.Text
                            txtVlraplicado.Text = Format(aplicado, "###,###,###.00")

                        Else

                            If CDec(txtVlrPorAplicar.Text) >= decValorAplicado Then

                                decValorAplicado = CDec(frmApli.txtVlrParcial.Text)
                                intParcialtotal = CDec(intParcialtotal) + CDec(decValorAplicado)

                                txtVlrPorAplicar.Text = CDec(txtVlrNota.Text) - CDec(intParcialtotal)
                                txtVlraplicado.Text = CDec(intParcialtotal)
                                txtVlraplicado.Text = Format(CDec(txtVlraplicado.Text), "###,###,###.00")

                                Dim porapli As Decimal  'Estaba int SR 18022006
                                porapli = txtVlrPorAplicar.Text
                                txtVlrPorAplicar.Text = Format(porapli, "###,###,###.00")

                                'txtVlraplicado.Text = Val(txtVlraplicado.Text) + Val(decValorAplicado)
                                Dim aplica As Decimal  'Estaba int SR 18022006
                                aplica = txtVlraplicado.Text
                                txtVlraplicado.Text = Format(aplica, "###,###,###.00")


                            Else
                                decValorAplicado = txtVlrPorAplicar.Text
                                txtVlraplicado.Text = txtVlrNota.Text
                                txtVlraplicado.Text = Format(CDec(txtVlraplicado.Text), "###,###,###.00")

                                Dim apl As Decimal  'Estaba int SR 18022006
                                apl = txtVlraplicado.Text
                                txtVlraplicado.Text = Format(apl, "###,###,###.00")

                                txtVlrPorAplicar.Text = CDec(txtVlrNota.Text) - CDec(txtVlraplicado.Text)
                                Dim por As Decimal  'Estaba int SR 18022006
                                por = txtVlrPorAplicar.Text
                                txtVlrPorAplicar.Text = Format(por, "###,###,###.00")


                            End If

                        End If

                    End If

                    Dim drInvoice As DataRow
                    Dim actRow As Integer
                    actRow = Me.dtgrBalance.CurrentCell.RowNumber
                    drInvoice = dsInvoice.Tables(0).NewRow
                    drInvoice.Item("InvoiceNumber") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 0)
                    drInvoice.Item("BalanceValue") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 1)
                    drInvoice.Item("BalanceValue") = Format(Val(drInvoice.Item("BalanceValue")), "###,###,###.00")
                    drInvoice.Item("InvoiceId") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 2)
                    drInvoice.Item("ValorAplicado") = decValorAplicado
                    drInvoice.Item("ValorAplicado") = Format(Val(drInvoice.Item("ValorAplicado")), "###,###,###.00")
                    drInvoice.Item("ElectronicBilling") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 3)

                    mintValueapplied = mintValueapplied + decValorAplicado
                    dsInvoice.Tables("Invoice").Rows.Add(drInvoice)
                    dsInvoicewithBalance.Tables(0).Rows.RemoveAt(actRow)
                    dtGridInvoice.DataSource = dsInvoice.Tables(0)
                    dtGridInvoice.TableStyles(0).MappingName = dsInvoice.Tables(0).TableName
                    dtGridInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
                    dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
                    dtGridInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "ValorAplicado"
                    dtGridInvoice.TableStyles(0).GridColumnStyles(3).MappingName = "ElectronicBilling"
                End If
            End If
        End Sub

        Private Sub btnRemoveInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveInvoice.Click

            Dim intValueDev As Decimal
            If dsInvoice.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim actRow1 As Integer
                Dim drInvoice As DataRow
                actRow1 = Me.dtGridInvoice.CurrentCell.RowNumber
                drInvoice = dsInvoicewithBalance.Tables(0).NewRow
                drInvoice.Item("InvoiceNumber") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 0)
                drInvoice.Item("BalanceValue") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 1)
                ''intValueDev = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 1)
                drInvoice.Item("InvoiceId") = dsInvoice.Tables(0).Rows(Me.dtGridInvoice.CurrentCell.RowNumber).Item("InvoiceId")

                dsInvoicewithBalance.Tables(0).Rows.Add(drInvoice)

                Dim intValueInvoice As Decimal ''' Estaba Entero SR 18022006
                intValueInvoice = CDec(intValueInvoice + dtGridInvoice.Item(dtGridInvoice.CurrentCell.RowNumber, 2))
                intParcialtotal = CDec(intParcialtotal) - intValueInvoice
                txtVlraplicado.Text = CDec(txtVlraplicado.Text) - CDec(intValueInvoice)
                txtVlraplicado.Text = Format(CDec(txtVlraplicado.Text), "###,###,###.00")
                txtVlrPorAplicar.Text = CDec(txtVlrNota.Text) - CDec(txtVlraplicado.Text)
                dsInvoice.Tables(0).Rows.RemoveAt(actRow1)
                dtgrBalance.DataSource = dsInvoicewithBalance.Tables(0)
                dtgrBalance.TableStyles(0).MappingName = dsInvoicewithBalance.Tables(0).TableName
                dtgrBalance.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
                dtgrBalance.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
            End If
        End Sub

        Public Function SaveNote()

        End Function

        Public Itinerary As Object
        Dim oParams As Collection
        Private Sub CreatePaymentMethods()
            Dim objPaymentMethods As New Treasury.clsCreateTreassuryDatasets
            mdsPaymentDetail = objPaymentMethods.CreatePaymentMethods
            objPaymentMethods = Nothing
        End Sub
        Private Function AddPaymentToGrid()
            CreatePaymentMethods()
            Dim intIndex As Integer
            Dim drRow As DataRow
            Dim decChashVal As Decimal = 0   'AddToCash()

            drRow = mdsPaymentDetail.Tables(0).NewRow
            drRow.Item(0) = 2
            drRow.Item(1) = 0  'DocumentNumber()
            drRow.Item(2) = 4   'AccountingDocumentID()
            drRow.Item(3) = gintTravelAgencyBranchID 'AgencyBranchID()

            drRow.Item(5) = decChashVal + Me.NoteValue 'Amount    
            drRow.Item(6) = 0
            drRow.Item(4) = "Deposito de Cliente En Efectivo"  'Detail
            drRow.Item(7) = "Efectivo"   'AuthorizationCode()
            drRow.Item(9) = "Efectivo"  'Number


            drRow.Item(8) = CType(Me.cboPaymentMethodS.SelectedItem, String)  'PaymentMethodName
            mdsPaymentDetail.Tables(0).Rows.Add(drRow)
        End Function


        Private Sub btnSaveNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveNote.Click
            'add manuel, 
            'verificamos si la numeración es manual

            Dim blnNumeroManual As Boolean
            Dim intAccountingDocumentID As Integer



            api = New AmadeusApi.clsAmadeusApi


            Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments
            objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
            objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

            If Me.NoteCause = 5 Then
                ' debito  2
                objAccountingDocuments.AccountingDocumentID = 2
                intAccountingDocumentID = 2
            Else
                ' credito  3
                objAccountingDocuments.AccountingDocumentID = 3
                intAccountingDocumentID = 3
            End If

            objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID


            Try
                objAccountingDocuments.Load()
                blnNumeroManual = objAccountingDocuments.Manual
            Catch ex As Exception
                MessageBox.Show("Imposible validar el documento", "Notas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End Try
            '  fin add manuel

            Dim result As Windows.Forms.DialogResult
            Dim otConcep As String
            Dim oNotes As New Billing.clsNote
            Dim resEB As Integer = 0

            'ORojas [EB]: validar Parametro Global de manejo de FE
            '26/02/2019 
            If Integra_Base.GlobalVars.MblnhandledEB Then
                If api.ExistTag("alkosto", "1") Then
                    'resEB = validateElectronicNote()
                    'If (resEB = -1) Then
                    '    MessageBox.Show("No se puede generar nota Crédito Fiscal, una de las facturas seleccionadas no es electrónica", "Notas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    '    Exit Sub
                    'ElseIf resEB = 1 Then
                    '    oNotes.IsElectronic_EB = True
                    'ElseIf resEB = 0 Then
                    '    oNotes.IsElectronic_EB = False
                    'End If
                    If NoteCause <> 4 And NoteCause <> 5 Then
                        oNotes.IsElectronic_EB = True
                    Else
                        oNotes.IsElectronic_EB = Convert.ToBoolean(Me.IsElectronic)
                    End If
                Else
                    If NoteCause <> 4 And NoteCause <> 5 Then
                        'CJAramillo [EB] Se tiene en cuenyta si la factura es EB
                        'oNotes.IsElectronic_EB = True
                        '[-Pendiente] falta otras notas debito, Solucionado
                        oNotes.IsElectronic_EB = associatedInvoiceEB
                    Else
                        oNotes.IsElectronic_EB = Convert.ToBoolean(Me.IsElectronic)
                    End If
                End If
            Else
                oNotes.IsElectronic_EB = False
            End If


            oNotes.InvoiceAsociate = dsInvoice.Tables(0)
            oNotes.NoteCause = mintNoteCause

            If oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNoted Then
                oNotes.NoteType = Billing.clsNote.enNoteType.Debit
            Else
                oNotes.NoteType = Billing.clsNote.enNoteType.Credit
            End If

            If oNotes.Penalidad Then
                oNotes.Amount = Me.Penalidad
            End If

            If oNotes.Descuento Then
                oNotes.Descuento = Me.Descuento
                oNotes.Amount = Me.Descuento
            End If

            oNotes.Base = Me.Base
            oNotes.TRM = Me.TRM
            oNotes.SubProductId = Me.SubproductId
            oNotes.Value = mintValueNote
            oNotes.NoteDate = mDateNote
            oNotes.CoinIata = mstrCoinIata
            oNotes.ObservationNote = txtObservation.Text
            oNotes.CustomerId = mintCustomerId
            oNotes.NumberNote = "             "
            oNotes.Ticket = dtTicket
            oNotes.TaxesTicket = dsTaxesTicket
            oNotes.ThirdPartyId = intThirdParty

            If Not dsTktAnul Is Nothing Then
                oNotes.tktAnul = dsTktAnul
            End If

            oNotes.Itinerary = Itinerary
            oNotes.DecimalPrecision = gintDecimalPrecision

            'SR 03032006
            oNotes.VerReembolsoenReporte = blnIncluirReemEnReporte

            ' daniel
            MontoLetras = ValorLetras(oNotes.Value, oNotes.CoinIata)
            'MontoLetras = WrittenAmount(oNotes.Value)

            ' add manuel
            oNotes.Manual = blnNumeroManual

            oNotes.Concept = mintConcepId
            Dim datClosingDate As Date
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            If alkosto Then

                If gMPhase = 2 Then

                    MessageBox.Show("Se tiene configurado la Fase 2 para facturación electrónica.", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                ElseIf gMPhase = 1 Then
                    MessageBox.Show("Se tiene configurado la Fase 1 para facturación electrónica.", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End If

            Try
                objDateOfClosing.Load()
                datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                If DateDiff(DateInterval.Day, datClosingDate, mDateNote) <= 0 Then
                    MessageBox.Show("Fecha de Nota Crédito menor a la fecha de Cierre Contable", "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible traer fecha de Cierre", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End Try

            objDateOfClosing = Nothing
            If oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNotec Or oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNoted Then
                If oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNotec Then
                    otConcep = "Otras notas crédito"
                Else
                    otConcep = "Otras notas débito"
                End If
            Else
                otConcep = "Notas"
            End If

            oNotes.Settlement = IIf(Me.SinReferencia, 1, mintSettlementId)
            oNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            oNotes.UdlFileName = gstrBackOfficeUDLName
            oNotes.AccountNumber = Me.cboCashAccountNumber.Text
            oNotes.AccountNumberID = Me.cboCashAccountNumber.SelectedValue
            AddPaymentToGrid()
            oNotes.dsPaymentDetail = mdsPaymentDetail
            oNotes.DateNote = Me.mDateNote
            oNotes.Usuario = gstrUsuario
            Dim intID As Integer
            ' Se valida para que 
            'Cjaramillo [EB]
            'If Val(txtVlrPorAplicar.Text) > 0 And oNotes.NoteCause <> Billing.clsNote.enNoteCause.OtherNoted Then
            If Val(txtVlrPorAplicar.Text) > 0 And oNotes.NoteCause <> Billing.clsNote.enNoteCause.OtherNoted And ((oNotes.NoteCause <> Billing.clsNote.enNoteCause.OtherNotec Or (oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNotec And IsElectronic <> 1)) Or alkosto) Then
                result = MessageBox.Show("El valor por aplicar tiene saldo, Se generará un Deposito al Cliente por el saldo de la Nota. Continua ?", "Aplicación de Documentos", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                If result = DialogResult.OK Then
                    If Me.cboCashAccountNumber.Items.Count > 0 Then
                        Dim intIdexfOfSelectedItem As DataRowView = Me.cboCashAccountNumber.SelectedItem
                        intID = CInt(intIdexfOfSelectedItem.Item("TreasuryAccountsID"))
                        If Not oNotes.VerifyIfClosed(mDateNote, gintTravelAgencyBranchID, Me.cboSourceAccount.Text, intID) Then
                            'If Not oNotes.VerifyIfDateClosed(mDateNote, gintTravelAgencyBranchID, Me.cboSourceAccount.Text) Then
                            MsgBox("No se puede realizar el Deposito de Clientes. ¡Ya existe cierre de caja!", MsgBoxStyle.Exclamation)
                            Exit Sub
                        End If
                    End If

                    'If oNotes.VerifyIfClosed(mDateNote, gintTravelAgencyBranchID, Me.cboSourceAccount.Text) Then
                    '    MsgBox("No se puede realizar el Deposito de Clientes. ¡Ya existe cierre de caja o contable!", MsgBoxStyle.Exclamation)
                    '    Exit Sub
                    'End If
                    oNotes.CrearDeposito = True
                    ''oNotes.Amount = Val(txtVlrPorAplicar.Text)
                    oNotes.Amount = CDec(txtVlrPorAplicar.Text)

                Else
                    Exit Sub
                End If

            ElseIf Val(txtVlrPorAplicar.Text) > 0 And oNotes.NoteCause <> Billing.clsNote.enNoteCause.OtherNoted And ((oNotes.NoteCause <> Billing.clsNote.enNoteCause.OtherNotec Or (oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNotec And IsElectronic = 1 And Me.SinReferencia = True)) Or alkosto) Then
                result = MessageBox.Show("El valor por aplicar tiene saldo, Se generará un Deposito al Cliente por el saldo de la Nota. Continua ?", "Aplicación de Documentos", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                If result = DialogResult.OK Then
                    If Me.cboCashAccountNumber.Items.Count > 0 Then
                        Dim intIdexfOfSelectedItem As DataRowView = Me.cboCashAccountNumber.SelectedItem
                        intID = CInt(intIdexfOfSelectedItem.Item("TreasuryAccountsID"))
                        If Not oNotes.VerifyIfClosed(mDateNote, gintTravelAgencyBranchID, Me.cboSourceAccount.Text, intID) Then
                            'If Not oNotes.VerifyIfDateClosed(mDateNote, gintTravelAgencyBranchID, Me.cboSourceAccount.Text) Then
                            MsgBox("No se puede realizar el Deposito de Clientes. ¡Ya existe cierre de caja!", MsgBoxStyle.Exclamation)
                            Exit Sub
                        End If
                    End If

                    'If oNotes.VerifyIfClosed(mDateNote, gintTravelAgencyBranchID, Me.cboSourceAccount.Text) Then
                    '    MsgBox("No se puede realizar el Deposito de Clientes. ¡Ya existe cierre de caja o contable!", MsgBoxStyle.Exclamation)
                    '    Exit Sub
                    'End If
                    oNotes.CrearDeposito = True
                    ''oNotes.Amount = Val(txtVlrPorAplicar.Text)
                    oNotes.Amount = CDec(txtVlrPorAplicar.Text)

                Else
                    Exit Sub
                End If
            Else
                If Val(txtVlrPorAplicar.Text And Me.SinReferencia = False) > 0 Then
                    MessageBox.Show("No ha seleccionado ningun documento a afectar", "Aplicación de Documentos", MessageBoxButtons.OK, MessageBoxIcon.Question)
                    Exit Sub
                End If
            End If


            If intvlrPenal > 0 Then
                oNotes.Penalidad = True
            End If

            If intVlrDescu > 0 Then
                oNotes.Descuento = True
            End If

            '''''''''''''''   
            ' add manuel, pedimos el numero de la nota
            Dim strNumero As String = ""
            If blnNumeroManual Then

                Dim message, title, defaultValue As String

                message = "Entre el número de la Nota"
                title = "Número"   ' Set title.
                defaultValue = ""   ' Set default value.

                ' Display message, title, and default value.
                strNumero = InputBox(message, title, defaultValue)
                If Len(strNumero) = 0 Then
                    MsgBox("Debe digitar el número de la nota")
                    Exit Sub
                Else
                    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.SPName = "sp_getNumero"
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                    objParameters = New Collection

                    AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                    AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                    AddParameter("@intDocumento", DbType.Int32, intAccountingDocumentID, ParameterDirection.Input)
                    AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)

                    If objDatabase.ExecuteSP(objParameters) Then

                        Dim intEsta As Integer

                        intEsta = objParameters.Item(4).value()

                        If intEsta = 1 Then

                            MsgBox("El número ya existe")
                            Exit Sub

                        End If

                    End If

                    oNotes.NumberNote = strNumero

                End If
            End If


            Dim elTipo As Integer


            If NoteCause <> 4 And NoteCause <> 5 Then
                If oNotes.IsElectronic_EB Then
                    selectConcepts(oNotes)
                End If
                If oNotes.IsElectronic_EB And oNotes.IdType_EB = 0 Then
                    Return
                End If
            Else
                oNotes.IdType_EB = IdTypeEB_
            End If


            If oNotes.NoteType = Billing.clsNote.enNoteType.Credit Then


                If (oNotes.IsElectronic_EB And Not oNotes.notExistConsecutiveCreditNotes()) Then
                    MessageBox.Show("No existe consecutivo o prefijo asignado las notas de crédito")
                    Return
                End If
            Else
                If (oNotes.IsElectronic_EB And Not oNotes.notExistConsecutiveDebitNotes()) Then
                    MessageBox.Show("No existe consecutivo o prefijo asignado las notas de débito")
                    Return
                End If
            End If
            oNotes.Phase = gMPhase
            If oNotes.Save(gstrUsuario) Then
                Dim notes As String

                If oNotes.NoteType = Billing.clsNote.enNoteType.Credit Then
                    notes = oNotes.NumberNote
                    elTipo = 3

                    Dim frmNotaGenerada As New frmNotaGenerada
                    frmNotaGenerada.NotaGenerada = "Nota credito Generada, Su número de nota es : " & notes
                    frmNotaGenerada.StartPosition = FormStartPosition.CenterParent
                    frmNotaGenerada.ShowDialog()
                    'MessageBox.Show("Nota credito Generada, Su número de nota es : " & notes)


                    If oNotes.CrearDeposito = True Then
                        MessageBox.Show("El valor por aplicar tiene saldo, Deposito de Cliente generado, Su número es: " & notes)
                    End If
                    'CJaramillo  - siempre se imprime la nota
                    'result = MessageBox.Show("Desea imprimir la Nota ?", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Question)
                    'result = MessageBox.Show("Se realizara la impresión de la nota.", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Question)
                    'If result = DialogResult.OK Then

                    If PrintNote(notes, otConcep, MontoLetras, True) Then
                        generateGraphicRepresentation(oNotes,true)
                        Else
                           generateGraphicRepresentation(oNotes,False)
                    End If

                    'End If
                Else
                    notes = oNotes.NumberNote
                    elTipo = 2
                    'MessageBox.Show("Nota Débito Generada, su Número de Nota es : " & notes)
                    Dim frmNotaGenerada As New frmNotaGenerada
                    frmNotaGenerada.NotaGenerada = "Nota credito Generada, Su número de nota es : " & notes
                    frmNotaGenerada.ShowDialog()
                    'CJaramillo  - siempre se imprime la nota
                    'result = MessageBox.Show("Desea imprimir la Nota ?", "Notas Crédito", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                    'result = MessageBox.Show("Se realizara la impresión de la nota", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Question)
                    'If result = DialogResult.OK Then

                    PrintNote(oNotes.NumberNote, otConcep, MontoLetras, True)
                    'oNotes.generateGraphicRepresentation(8, PDFFile)

                    generateGraphicRepresentation(oNotes,true)


                    'End If
                End If

                '''''''
                Try

                    Dim objDatabase77 As New DataBaseCompV2.clsDbOperation

                    objDatabase77.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase77.SPName = "sp_EstacionSave"
                    objDatabase77.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                    objParameters = New Collection

                    AddParameter("@intId", DbType.Int32, oNotes.Id, ParameterDirection.Input)
                    AddParameter("@intAccountingDocumentId", DbType.Int32, elTipo, ParameterDirection.Input)
                    AddParameter("@strEstacion", DbType.String, SystemInformation.ComputerName, ParameterDirection.Input)

                    If objDatabase77.ExecuteSP(objParameters) Then

                    Else

                        'Throw New System.Exception(objDatabase77.ErrorNumber.ToString + _
                        '    " " + objDatabase77.ErrorDescription)

                    End If
                    objDatabase77 = Nothing

                Catch ex As Exception

                End Try

                ''''''''''''

            Else
                MessageBox.Show(oNotes.ErrorDescription)
                'Exit Sub
                Me.Close()
            End If
            Me.Close()
        End Sub
        ''' <summary>
        ''' Metodo para enviar la representacion grafica de una nota
        ''' </summary>
        ''' <param name="oNotes"></param>
        Private Sub generateGraphicRepresentation(oNotes As clsNote, Byval generate As Boolean)
            Try
                'CJAramillo 03/09/2019
                Dim alkosto As Boolean = False
                If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                    If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                        alkosto = True
                    End If
                End If
                oNotes.generateGraphicRepresentation(8, PDFFile, alkosto,generate)
            Catch ex As Exception
                MessageBox.Show("No se logro enviar la representación grafica del documento: " & ex.Message, "Representación grafica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Function testConnectionWS() As Boolean
            Dim testCon As Boolean = True
            Dim GetCufe As New ClientWS
            Dim urlCufe As String
            Try
                urlCufe = GetCufe.getUrlWS(2, True)
                GetCufe.testConnection(urlCufe, 2)
                Return testCon
            Catch ex As Exception
                testCon = False
                Return testCon
            End Try
        End Function

        'Private Sub generateUUID(notes As Billing.clsNote, ByVal tipo As String)
        '    Dim uuid As String = ""
        '    Dim clear_uuid As String = ""
        '    Dim idnote As Integer = 0
        '    Try
        '        idnote = notes.IdNote
        '        uuid = notes.GeneraCUFE(idnote)
        '        clear_uuid = notes.GeneraClearUUID(idnote)
        '        notes.GenerateQR(uuid, clear_uuid, idnote, tipo)
        '    Catch ex As Exception
        '        MessageBox.Show(ex.Message)
        '        Return
        '    End Try
        'End Sub

        Private Sub selectConcepts(ByVal notes As Billing.clsNote)
            Dim frmConcepts As frmEBConcept
            frmConcepts = New frmEBConcept()
            frmConcepts.Notes_EB = notes
            frmConcepts.ShowDialog()


        End Sub

        Private Function validateElectronicNote() As Integer
            Dim resElectronic As Boolean = False
            Dim dsItems As DataTable = dtGridInvoice.DataSource
            Dim countNo As Integer
            Dim countYes As Integer
            Dim Electronic As String = ""
            Dim resFinal As Integer = 0


            If Not IsNothing(dsInvoice.Tables(0)) AndAlso dsInvoice.Tables(0).Rows.Count > 0 AndAlso NoteCause <> 5 Then
                For Each dr As DataRow In dsItems.Rows
                    Electronic = IIf(dr("ElectronicBilling").ToString.Equals(""), "False", dr("ElectronicBilling").ToString)
                    resElectronic = IIf(Boolean.Parse(Electronic), True, False)
                    If resElectronic Then
                        countYes += 1
                    Else
                        countNo += 1
                    End If
                Next
            End If
            If countYes > 0 And countNo > 0 Then
                resFinal = -1
            ElseIf countYes > 0 And countNo = 0 Then
                resFinal = 1
            ElseIf countNo > 0 And countYes = 0 Then
                resFinal = 0
            End If

            Return resFinal
        End Function

        Private Function ListAccountNumber(ByVal onlyActive As Boolean) As Boolean
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.CoinIATACode = Me.CoinIATACode


                dsDataSet = objTreasury.ListCashBox(onlyActive)

                If IsNothing(dsDataSet) = False Then
                    If dsDataSet.Tables(0).Rows.Count > 0 Then
                        Me.cboCashAccountNumber.DataSource = dsDataSet.Tables(0)
                        Me.cboCashAccountNumber.DisplayMember = "BankAndNumber"
                        Me.cboCashAccountNumber.ValueMember = "BankIDAndNumber"

                        Me.cboCashAccountNumber.SelectedIndex = 0
                        Me.cboCashAccountNumber.SelectedIndex = 0

                        dsDataSet = objTreasury.ListNumberAndBank(True)

                        Return True
                    Else
                        MessageBox.Show("¡No hay cuentas de caja creadas!")
                        Return False
                    End If
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
                Return False
            Finally
                objTreasury = Nothing
            End Try
        End Function
        Private Function PrintNote(ByVal IdNote As String, ByVal otConcep As String, ByVal MontoLetras As String, Optional ByVal PDF As Boolean = False) As Boolean
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim oNotesToQR As New Billing.clsNote

            If ValidateToPrint(IdNote, gintTravelAgencyBranchID) Then

                oNotesToQR.UdlFileName = gstrBackOfficeUDLName

                oNotesToQR.createQRtoprint(IdNote, IdNote, gintTravelAgencyBranchID)

                'application.LocalUserAppDataPath
                'loadQRInfo(IdNote, gintTravelAgencyBranchID)
                Try
                    Select Case otConcep
                        Case "Otras notas crédito"
                            If System.IO.File.Exists(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Notes\OtherNotes.rpt") Then
                                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Notes\OtherNotes.rpt")

                                rptReport.SetParameterValue("NotaInicial", IdNote)
                                rptReport.SetParameterValue("NotaFinal", IdNote)
                                rptReport.SetParameterValue("BranchID", gintTravelAgencyBranchID)
                                rptReport.SetParameterValue("Original", True)
                                rptReport.SetParameterValue("Manual", True)
                                rptReport.SetParameterValue("picturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                                rptReport.SetParameterValue("prefix", "' '")
                            Else
                                Return False
                            End If


                        Case "Otras notas débito"
                            If System.IO.File.Exists(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\notes\OtherNotesD.rpt") Then
                                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\notes\OtherNotesD.rpt")
                                rptReport.SetParameterValue("NotaInicial", IdNote)
                                rptReport.SetParameterValue("NotaFinal", IdNote)
                                rptReport.SetParameterValue("BranchID", gintTravelAgencyBranchID)
                                rptReport.SetParameterValue("Original", True)
                                rptReport.SetParameterValue("Manual", True)
                                rptReport.SetParameterValue("picturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                                rptReport.SetParameterValue("prefix", "' '")
                            Else
                                Return False
                            End If


                        Case "Notas"
                            If System.IO.File.Exists(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\notes\NoteRefund.rpt") Then
                                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\notes\NoteRefund.rpt")
                                rptReport.SetParameterValue("NotaInicial", IdNote)
                                rptReport.SetParameterValue("NotaFinal", IdNote)
                                rptReport.SetParameterValue("BranchID", gintTravelAgencyBranchID)
                                rptReport.SetParameterValue("Original", True)
                                rptReport.SetParameterValue("Manual", True)
                                rptReport.SetParameterValue("picturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                                rptReport.SetParameterValue("prefix", "' '")
                            Else
                                Return False
                            End If

                    End Select
                Catch ex As Exception
                    MessageBox.Show("Imposible Generar Reporte", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End Try

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                Dim random As Random = New Random()

                Dim objfrmReportView As frmReportView1
                objfrmReportView = New frmReportView1
                objfrmReportView.MdiParent = Me.MdiParent
                objfrmReportView.Source = rptReport
                objfrmReportView.EnableOnlyPdf = EnableOnlyPdf
                objfrmReportView.FileNameEB = IdNote.ToString() + "_" + random.Next(0, 1000000).ToString()
                objfrmReportView.GenerarPDF = PDF
                objfrmReportView.Show()
                PDFFile = objfrmReportView.GetPDFFile()

                objfrmReportView.Close()
                objfrmReportView.Dispose()


                objDatabase = New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "SP_InsertPrintNC"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@NoteIni", DbType.String, IdNote, ParameterDirection.Input)
                AddParameter("@NoteFin", DbType.String, IdNote, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then
                    objDatabase = Nothing
                Else
                    MsgBox("Error " &
                           objDatabase.ErrorNumber.ToString &
                           objDatabase.ErrorDescription)
                End If
                Return True
            Else
                Return False
            End If
        End Function

        Private Function ValidateToPrint(idNote As String, gintTravelAgencyBranchID As Integer) As Boolean
            Dim ds As New DataSet
            Dim message As String = ""
            Dim Res As Boolean = True
            Dim clsnotes As New clsNote With {
            .UdlFileName = gstrBackOfficeUDLName
            }
            ds = clsnotes.ValidateNotesPrint(idNote, idNote, gintTravelAgencyBranchID, "")
            If ds.Tables(0).Rows.Count > 0 Then
                message = ds.Tables(0).Rows(0)("NoteNumber").ToString()
                MsgBox("No es posible visualizar el documento " + message + " documento sin respuesta")
                Res = False
            End If

            Return Res
        End Function

        Private Sub frmAfectaFacturas_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmAfectaFacturas_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub txtNumberInvoice_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNumberInvoice.Leave
            Dim drInvoice As DataRow
            Dim i As Integer
            For i = 0 To dsInvoicewithBalance.Tables(0).Rows.Count - 1

                If dsInvoicewithBalance.Tables(0).Rows(i).Item("InvoiceNumber") = txtNumberInvoice.Text Then
                    dtgrBalance.UnSelect(dtgrBalance.CurrentCell.RowNumber)
                    dtgrBalance.CurrentRowIndex = i
                    dtgrBalance.Select(dtgrBalance.CurrentCell.RowNumber)
                    dtgrBalance.Refresh()
                End If
            Next
        End Sub

        Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
            Me.Close()
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            ' add manuel
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        'CJARamillo [EB]
        Public Function CountTableInvoice() As Integer
            Return dsInvoicewithBalance.Tables(0).Rows.Count
        End Function

    End Class
End Namespace

