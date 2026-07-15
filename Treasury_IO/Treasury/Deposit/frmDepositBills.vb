Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmDepositBills
        Inherits IntegraMenuUserC.IntegraForm

#Region "VARIABLES"
        Public mdatRCDate As DateTime
        Public mstrCoinIata As String
        Public blnFactura As Boolean
        Public mdecDepositValue As Decimal

        Dim mintCustomerId As Integer
        Dim mDateNote As DateTime
        Dim mintNameCustomer As String

        Dim mintDestino As Integer
        Dim mintValueapplied As Integer
        Dim dtTicket As DataTable

        Dim mintNoteCause As Integer
        Dim mintConcepId As Integer
        Dim mintSettlementId As Integer
        Dim mintThirdPartyID As Integer
        Dim intDebit As Integer
        Dim mdecSaldoDeposito As Decimal

        Private mdecTotalBilling As Decimal
        Private mstrNameCustomer As String

        Dim dvTax As DataView
        Dim mdecValueToApply As Decimal = 0.0
        'Datasets
        Dim mdsInvoice As DataSet
        Dim mdsInvoicewithBalance As DataSet
        Dim mdsTaxesTicket As DataSet
        Dim mdsTktAnul As DataSet
        Dim TRMValue As Decimal
        Public Itinerary As Object
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Dim oParams As Collection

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
        Friend WithEvents dtGridInvoice As System.Windows.Forms.DataGrid
        Friend WithEvents Button3 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomerA As System.Windows.Forms.Label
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
        Friend WithEvents txtNumberInvoice As System.Windows.Forms.TextBox
        Friend WithEvents grbCustomerBills As System.Windows.Forms.GroupBox
        Friend WithEvents lblTotalBills As System.Windows.Forms.Label
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblDepBalance As System.Windows.Forms.Label
        Friend WithEvents lblValueToApply As System.Windows.Forms.Label
        Friend WithEvents txtValueToApply As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents txtBalanceFinal As System.Windows.Forms.TextBox
        Friend WithEvents txtDepositValue As System.Windows.Forms.TextBox
        Friend WithEvents txtInvoice As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn17 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn18 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn19 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Me.dtGridInvoice = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.btnSaveNote = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnSelecInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnRemoveInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.dtgrBalance = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Button3 = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.lblCustomerA = New IntegraMenuUserC.uscLabel()
            Me.ttipbtnSelecInvoice = New System.Windows.Forms.ToolTip(Me.components)
            Me.ttipbtnRemoveInvoice = New System.Windows.Forms.ToolTip(Me.components)
            Me.lblTotalBills = New IntegraMenuUserC.uscLabel()
            Me.txtNumberInvoice = New System.Windows.Forms.TextBox()
            Me.grbCustomerBills = New System.Windows.Forms.GroupBox()
            Me.txtDepositValue = New System.Windows.Forms.TextBox()
            Me.lblDepBalance = New IntegraMenuUserC.uscLabel()
            Me.lblValueToApply = New IntegraMenuUserC.uscLabel()
            Me.txtValueToApply = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtBalanceFinal = New System.Windows.Forms.TextBox()
            Me.txtInvoice = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dtgrBalance, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grbCustomerBills.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'dtGridInvoice
            '
            Me.dtGridInvoice.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.dtGridInvoice.CaptionText = "Factura Seleccionada"
            Me.dtGridInvoice.DataMember = ""
            Me.dtGridInvoice.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtGridInvoice.Location = New System.Drawing.Point(526, 13)
            Me.dtGridInvoice.Name = "dtGridInvoice"
            Me.dtGridInvoice.ReadOnly = True
            Me.dtGridInvoice.Size = New System.Drawing.Size(510, 380)
            Me.dtGridInvoice.TabIndex = 7
            Me.dtGridInvoice.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.dtGridInvoice
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn19})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Factura No"
            Me.DataGridTextBoxColumn3.Width = 50
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn4.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Saldo Dolares"
            Me.DataGridTextBoxColumn4.Width = 50
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn5.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Saldo Pesos"
            Me.DataGridTextBoxColumn5.Width = 80
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Moneda"
            Me.DataGridTextBoxColumn6.Width = 50
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "Agencia"
            Me.DataGridTextBoxColumn13.Width = 150
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "Idagencia"
            Me.DataGridTextBoxColumn14.Width = 0
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "idFactura"
            Me.DataGridTextBoxColumn15.Width = 0
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "Valor aplicado COP"
            Me.DataGridTextBoxColumn16.Width = 80
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "Valor aplicado USD"
            Me.DataGridTextBoxColumn17.Width = 80
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "CustomerID"
            Me.DataGridTextBoxColumn7.Width = 0
            '
            'DataGridTextBoxColumn19
            '
            Me.DataGridTextBoxColumn19.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn19.FormatInfo = Nothing
            Me.DataGridTextBoxColumn19.HeaderText = "TRM INVOICE"
            Me.DataGridTextBoxColumn19.Width = 75
            '
            'btnSaveNote
            '
            Me.btnSaveNote.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            Me.btnSaveNote.Location = New System.Drawing.Point(790, 553)
            Me.btnSaveNote.Name = "btnSaveNote"
            Me.btnSaveNote.Size = New System.Drawing.Size(90, 26)
            Me.btnSaveNote.TabIndex = 8
            Me.btnSaveNote.Text = "Aceptar"
            '
            'btnSelecInvoice
            '
            Me.btnSelecInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnSelecInvoice.Location = New System.Drawing.Point(453, 137)
            Me.btnSelecInvoice.Name = "btnSelecInvoice"
            Me.btnSelecInvoice.Size = New System.Drawing.Size(48, 38)
            Me.btnSelecInvoice.TabIndex = 9
            Me.btnSelecInvoice.Text = ">>>"
            Me.ttipbtnSelecInvoice.SetToolTip(Me.btnSelecInvoice, "Seleccionar Factura")
            '
            'btnRemoveInvoice
            '
            Me.btnRemoveInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnRemoveInvoice.Location = New System.Drawing.Point(453, 182)
            Me.btnRemoveInvoice.Name = "btnRemoveInvoice"
            Me.btnRemoveInvoice.Size = New System.Drawing.Size(48, 39)
            Me.btnRemoveInvoice.TabIndex = 10
            Me.btnRemoveInvoice.Text = "<<<"
            Me.ttipbtnRemoveInvoice.SetToolTip(Me.btnRemoveInvoice, "Devolver Factura")
            '
            'dtgrBalance
            '
            Me.dtgrBalance.AllowNavigation = False
            Me.dtgrBalance.CaptionText = "Saldo por factura"
            Me.dtgrBalance.DataMember = ""
            Me.dtgrBalance.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgrBalance.Location = New System.Drawing.Point(6, 13)
            Me.dtgrBalance.Name = "dtgrBalance"
            Me.dtgrBalance.ReadOnly = True
            Me.dtgrBalance.Size = New System.Drawing.Size(420, 380)
            Me.dtgrBalance.TabIndex = 11
            Me.dtgrBalance.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtgrBalance
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn18})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Factura"
            Me.DataGridTextBoxColumn1.Width = 50
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn2.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Saldo Dólares"
            Me.DataGridTextBoxColumn2.Width = 80
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn8.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Saldo Pesos"
            Me.DataGridTextBoxColumn8.Width = 115
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Moneda"
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Agencia"
            Me.DataGridTextBoxColumn10.Width = 75
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "AgencyId"
            Me.DataGridTextBoxColumn11.Width = 0
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "InvoiceID"
            Me.DataGridTextBoxColumn12.Width = 0
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.HeaderText = "TRM FACTURA"
            Me.DataGridTextBoxColumn18.Width = 75
            '
            'Button3
            '
            Me.Button3.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            Me.Button3.Location = New System.Drawing.Point(887, 553)
            Me.Button3.Name = "Button3"
            Me.Button3.Size = New System.Drawing.Size(90, 26)
            Me.Button3.TabIndex = 18
            Me.Button3.Text = "Cancelar"
            '
            'txtCustomer
            '
            Me.txtCustomer.Enabled = False
            Me.txtCustomer.Location = New System.Drawing.Point(127, 60)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(547, 22)
            Me.txtCustomer.TabIndex = 62
            '
            'lblCustomerA
            '
            Me.lblCustomerA.Enabled = False
            Me.lblCustomerA.Location = New System.Drawing.Point(22, 63)
            Me.lblCustomerA.Name = "lblCustomerA"
            Me.lblCustomerA.Size = New System.Drawing.Size(57, 27)
            Me.lblCustomerA.TabIndex = 63
            Me.lblCustomerA.Text = "Cliente :"
            '
            'lblTotalBills
            '
            Me.lblTotalBills.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblTotalBills.AutoSize = True
            Me.lblTotalBills.Location = New System.Drawing.Point(22, 415)
            Me.lblTotalBills.Name = "lblTotalBills"
            Me.lblTotalBills.Size = New System.Drawing.Size(52, 17)
            Me.lblTotalBills.TabIndex = 68
            Me.lblTotalBills.Text = "Total  :"
            '
            'txtNumberInvoice
            '
            Me.txtNumberInvoice.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.txtNumberInvoice.Enabled = False
            Me.txtNumberInvoice.Location = New System.Drawing.Point(77, 412)
            Me.txtNumberInvoice.Name = "txtNumberInvoice"
            Me.txtNumberInvoice.Size = New System.Drawing.Size(165, 22)
            Me.txtNumberInvoice.TabIndex = 67
            '
            'grbCustomerBills
            '
            Me.grbCustomerBills.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grbCustomerBills.Controls.Add(Me.dtGridInvoice)
            Me.grbCustomerBills.Controls.Add(Me.dtgrBalance)
            Me.grbCustomerBills.Controls.Add(Me.btnSelecInvoice)
            Me.grbCustomerBills.Controls.Add(Me.btnRemoveInvoice)
            Me.grbCustomerBills.Controls.Add(Me.txtNumberInvoice)
            Me.grbCustomerBills.Controls.Add(Me.lblTotalBills)
            Me.grbCustomerBills.Location = New System.Drawing.Point(4, 132)
            Me.grbCustomerBills.Name = "grbCustomerBills"
            Me.grbCustomerBills.Size = New System.Drawing.Size(1043, 414)
            Me.grbCustomerBills.TabIndex = 69
            Me.grbCustomerBills.TabStop = False
            '
            'txtDepositValue
            '
            Me.txtDepositValue.Location = New System.Drawing.Point(127, 29)
            Me.txtDepositValue.Name = "txtDepositValue"
            Me.txtDepositValue.Size = New System.Drawing.Size(115, 22)
            Me.txtDepositValue.TabIndex = 70
            Me.txtDepositValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblDepBalance
            '
            Me.lblDepBalance.AutoSize = True
            Me.lblDepBalance.Enabled = False
            Me.lblDepBalance.Location = New System.Drawing.Point(22, 32)
            Me.lblDepBalance.Name = "lblDepBalance"
            Me.lblDepBalance.Size = New System.Drawing.Size(107, 17)
            Me.lblDepBalance.TabIndex = 71
            Me.lblDepBalance.Text = "Valor deposito :"
            '
            'lblValueToApply
            '
            Me.lblValueToApply.AutoSize = True
            Me.lblValueToApply.Enabled = False
            Me.lblValueToApply.Location = New System.Drawing.Point(272, 33)
            Me.lblValueToApply.Name = "lblValueToApply"
            Me.lblValueToApply.Size = New System.Drawing.Size(107, 17)
            Me.lblValueToApply.TabIndex = 73
            Me.lblValueToApply.Text = "Valor Aplicado :"
            '
            'txtValueToApply
            '
            Me.txtValueToApply.Location = New System.Drawing.Point(377, 30)
            Me.txtValueToApply.Name = "txtValueToApply"
            Me.txtValueToApply.Size = New System.Drawing.Size(96, 22)
            Me.txtValueToApply.TabIndex = 72
            Me.txtValueToApply.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Enabled = False
            Me.Label3.Location = New System.Drawing.Point(523, 32)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(52, 17)
            Me.Label3.TabIndex = 75
            Me.Label3.Text = "Saldo :"
            '
            'txtBalanceFinal
            '
            Me.txtBalanceFinal.Location = New System.Drawing.Point(578, 29)
            Me.txtBalanceFinal.Name = "txtBalanceFinal"
            Me.txtBalanceFinal.Size = New System.Drawing.Size(96, 22)
            Me.txtBalanceFinal.TabIndex = 74
            Me.txtBalanceFinal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtInvoice
            '
            Me.txtInvoice.Location = New System.Drawing.Point(127, 90)
            Me.txtInvoice.Name = "txtInvoice"
            Me.txtInvoice.Size = New System.Drawing.Size(120, 22)
            Me.txtInvoice.TabIndex = 76
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(22, 93)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(67, 19)
            Me.Label1.TabIndex = 77
            Me.Label1.Text = "Factura:"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.lblCustomerA)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtCustomer)
            Me.GroupBox1.Controls.Add(Me.txtInvoice)
            Me.GroupBox1.Controls.Add(Me.txtDepositValue)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.lblDepBalance)
            Me.GroupBox1.Controls.Add(Me.txtBalanceFinal)
            Me.GroupBox1.Controls.Add(Me.txtValueToApply)
            Me.GroupBox1.Controls.Add(Me.lblValueToApply)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(919, 128)
            Me.GroupBox1.TabIndex = 78
            Me.GroupBox1.TabStop = False
            '
            'frmDepositBills
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(1050, 587)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.grbCustomerBills)
            Me.Controls.Add(Me.Button3)
            Me.Controls.Add(Me.btnSaveNote)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmDepositBills"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Aplicación documentos"
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dtgrBalance, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grbCustomerBills.ResumeLayout(False)
            Me.grbCustomerBills.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "PROPERTIES"
        Public Property DepositValue() As Decimal
            Get
                Return mdecDepositValue
            End Get
            Set(ByVal Value As Decimal)
                mdecDepositValue = Value
            End Set
        End Property

        Public Property TotalBilling() As Decimal
            Get
                Return mdecTotalBilling
            End Get
            Set(ByVal Value As Decimal)
                mdecTotalBilling = Value
            End Set
        End Property

        Public Property Invoice() As DataSet
            Get
                Return mdsInvoice
            End Get
            Set(ByVal Value As DataSet)
                mdsInvoice = Value
            End Set
        End Property

        Public Property InvoicewithBalance() As DataSet
            Get
                Return mdsInvoicewithBalance
            End Get
            Set(ByVal Value As DataSet)
                mdsInvoicewithBalance = Value
            End Set
        End Property

        Public Property NoteCause() As Integer
            Get
                Return mintNoteCause

            End Get
            Set(ByVal Value As Integer)
                mintNoteCause = Value
            End Set
        End Property


        Public Property ThirdPartyID() As Integer
            Get
                Return mintThirdPartyID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyID = Value
            End Set
        End Property

        '' End Property Tkt Anulados

        Public Property Customerid() As Integer
            Get
                Return (mintCustomerId)
            End Get
            Set(ByVal Value As Integer)
                mintCustomerId = Value
            End Set
        End Property

        Public Property CustomerName() As String
            Get
                Return (mstrNameCustomer)

            End Get
            Set(ByVal Value As String)
                mstrNameCustomer = Value
            End Set
        End Property

        Public Property TRM() As Decimal
            Get
                Return (TRMValue)

            End Get
            Set(ByVal Value As Decimal)
                TRMValue = Value
            End Set
        End Property


#End Region

        Private Sub frmAfectaFacturas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            mdecSaldoDeposito = mdecDepositValue
            Me.txtDepositValue.Text = Format(mdecDepositValue, "###,###,###.00")
            Me.txtValueToApply.Text = Format(mdecValueToApply, "###,###,###.00")
            Me.txtBalanceFinal.Text = Format(mdecSaldoDeposito, "###,###,###.00")

            StyleGridInvoice()
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbSaveToolBarState(Me.Name)
            Dim Customer As Customer.clsCustomer

            txtCustomer.Text = mstrNameCustomer
            txtCustomer.Tag = mintCustomerId
            Call LoadInvoicewithBalance()
            SumTotal()
        End Sub

        Public Function LoadInvoicewithBalance()
            Dim objCustomerRC As New Treasury.clsRC
            objCustomerRC.ThirdPartyID = mintThirdPartyID
            objCustomerRC.TravelAgencyBranchID = gintTravelAgencyBranchID
            objCustomerRC.RCDate = Me.mdatRCDate
            objCustomerRC.CoinIATACode = Me.mstrCoinIata
            objCustomerRC.UdlFileName = gstrBackOfficeUDLName
            objCustomerRC.TRM = Me.TRM
            objCustomerRC.Tipo = 2

            If mdsInvoicewithBalance.Tables(0).Rows.Count = 0 Then
                mdsInvoicewithBalance = objCustomerRC.LoadInvoicesWithBalancePerDate
            End If

            Call StyleBalance()
        End Function

        Private Sub txtInvoice_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtInvoice.Leave
            Dim drInvoice As DataRow
            Dim i As Integer
            For i = 0 To mdsInvoicewithBalance.Tables(0).Rows.Count - 1

                If mdsInvoicewithBalance.Tables(0).Rows(i).Item("InvoiceNumber") = txtInvoice.Text Then
                    dtgrBalance.UnSelect(dtgrBalance.CurrentCell.RowNumber)
                    dtgrBalance.CurrentRowIndex = i
                    dtgrBalance.Select(dtgrBalance.CurrentCell.RowNumber)
                    dtgrBalance.Refresh()
                End If
            Next
        End Sub

        Private Function ValueToPay(ByVal USDValue As Decimal, _
                                    ByVal COPValue As Decimal, _
                                    ByVal Money As String) As Object

            If CDec(Me.txtBalanceFinal.Text) = 0 Then
                MsgBox("!El saldo por aplicar del deposito tiene valor cero!")
                Exit Function
            End If

            Dim objForm As New frmDepositValueToApply

            Dim decValue(2) As Decimal
            objForm.DepositValue = CDec(Me.txtBalanceFinal.Text)
            'objForm.mintInvoice = intInvoiceNumber
            objForm.CPOValue = COPValue
            objForm.SaldoDeposit = CDec(Me.txtBalanceFinal.Text)
            objForm.USDValue = USDValue
            objForm.MoneyFac = Money
            objForm.MoneyDep = mstrCoinIata
            objForm.TRM = Me.TRM
            objForm.ShowDialog()

            If objForm.Ok = True Then
                'valor en pesos a aplicar
                decValue(0) = objForm.AmountCOP
                'valor en dolares a aplicar
                decValue(1) = objForm.AmountUSD
                Return decValue
            Else
                decValue(0) = 0
                decValue(1) = 0
                Return decValue
            End If

            objForm = Nothing
            objForm = Nothing
        End Function

        Private Sub btnSelecInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelecInvoice.Click
            Dim intValorAplicado As Integer
            Dim intValueInvoice As Integer
            Dim drInvoice As DataRow
            Dim actRow As Integer
            Dim decValorAplicado(2) As Decimal
            Dim drRow As DataRow

            If mdsInvoicewithBalance.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                decValorAplicado = ValueToPay(Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 1), _
                                  Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 2), _
                                  Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 3))

                If Not decValorAplicado Is Nothing Then
                    If decValorAplicado(0) > 0 And decValorAplicado(1) > 0 Then
                        drInvoice = mdsInvoice.Tables(0).NewRow
                        drInvoice.Item("InvoiceNumber") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 0)
                        drInvoice.Item("Dolares") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 1)
                        drInvoice.Item("Pesos") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 2)
                        drInvoice.Item("coinIATACode") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 3)
                        drInvoice.Item("TravelAgencyBranchName") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 4)
                        drInvoice.Item("TravelAgencyBranchId") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 5)
                        drInvoice.Item("InvoiceId") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 6)
                        drInvoice.Item("ValorAplicadoCOP") = decValorAplicado(0)
                        drInvoice.Item("ValorAplicadoUSD") = decValorAplicado(1)
                        drInvoice.Item("CustomerID") = mintCustomerId
                        drInvoice.Item("TRMINVOICE") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 7)

                        mdsInvoice.Tables("Invoice").Rows.Add(drInvoice)
                        StyleGridInvoice()

                        'DT 28/05/2007 Se agrego de que elimine la factura del costado izquierdo una vez selecionada
                        mdsInvoicewithBalance.Tables(0).Rows.Remove(ToRemoveFromInvoicewithBalance)
                        Call StyleBalance()
                    End If
                End If
            End If
            SumTotal()
        End Sub

        Private Function ToRemoveFromInvoicewithBalance() As DataRow
            Dim dtRow() As DataRow
            dtRow = mdsInvoicewithBalance.Tables(0).Select("InvoiceID='" & Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 6) & "'")
            Return dtRow(0)
        End Function

        Private Function ToRemoveFromInvoice() As DataRow
            Dim dtRow() As DataRow
            Dim decValToRemove As Decimal

            dtRow = mdsInvoice.Tables(0).Select("InvoiceID='" & Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 6) & "'")

            If Me.mstrCoinIata = "COP" Then
                decValToRemove = CDec(Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 7))
            Else
                decValToRemove = CDec(Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 8))
            End If

            Me.txtValueToApply.Text = Format(CDec(Me.txtValueToApply.Text) - decValToRemove, "###,###,###,####.00")
            Me.txtBalanceFinal.Text = Format(mdecDepositValue - CDec(Me.txtValueToApply.Text), "###,###,###,####.00")

            Return dtRow(0)
        End Function

        Private Function SelectFromGrilla() As Integer
            Dim dtRow() As DataRow
            Dim intItem As Integer
            Dim intItemToReturn As Integer
            Dim intIndex As Integer

            dtRow = mdsInvoicewithBalance.Tables(0).Select("InvoiceID='" & Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 0) & "'")

            intItem = dtRow(0).Item(0)

            For intIndex = 0 To mdsInvoicewithBalance.Tables(0).Rows.Count - 1
                If mdsInvoicewithBalance.Tables(0).Rows(intIndex).Item(0) = intItem Then
                    intItemToReturn = intIndex
                    Exit For
                End If
            Next

            Return intItemToReturn
        End Function

        Public Function SumTotal() As Decimal
            Dim intIndex As Integer
            Dim decSumValueToPay As Decimal = 0.0

            For intIndex = 0 To mdsInvoice.Tables(0).Rows.Count - 1
                If Me.mstrCoinIata = "COP" Then
                    decSumValueToPay = decSumValueToPay + CType(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoCOP"), Decimal)
                Else
                    decSumValueToPay = decSumValueToPay + CType(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoUSD"), Decimal)
                End If
            Next
            'Me.txtNumberInvoice.Text = decSumValueToPay.ToString
            Me.txtNumberInvoice.Text = CDec(decSumValueToPay.ToString) 'Modificacion rfa

            Me.txtValueToApply.Text = Format(decSumValueToPay, "###,###,###,###.00")
            Me.txtBalanceFinal.Text = Format((CDec(Me.txtDepositValue.Text) - decSumValueToPay), "###,###,###,###.00")

            Return decSumValueToPay
        End Function

        Public Function SumTotal1(ByVal strMoneda As String, _
                                  ByVal decPesos As Decimal, _
                                  ByVal decDolares As Decimal) As Decimal
            Dim intIndex As Integer
            Dim decSumValueToPay As Decimal = 0.0

            If Me.mstrCoinIata = "COP" Then
                decSumValueToPay = decSumValueToPay + decPesos
            Else
                decSumValueToPay = decSumValueToPay + decDolares
            End If

            Me.txtNumberInvoice.Text = CDec(decSumValueToPay.ToString) 'Modificacion rfa

            Return decSumValueToPay
        End Function

        Private Function RemoveFromDeposit(ByVal decBalanceValue As Decimal, ByVal intInvoiceNumber As Integer) As Decimal
            Dim objForm As New frmDepositValueToApply
            Dim decValue
            objForm.BalanceValue = decBalanceValue
            objForm.DepositValue = CDec(Me.txtBalanceFinal.Text)
            objForm.mintInvoice = intInvoiceNumber
            objForm.ShowDialog()

            If objForm.Ok = True Then
                decValue = objForm.ParcialTotal

                mdecValueToApply = mdecValueToApply + decValue
                Me.txtValueToApply.Text = Format(mdecValueToApply, "###,###,###,####")
                Me.txtBalanceFinal.Text = Format(mdecDepositValue - mdecValueToApply, "###,###,###,####")
                Return decValue
            Else
                Return 0
            End If
            objForm = Nothing
        End Function

        Private Sub btnRemoveInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveInvoice.Click
            If mdsInvoice.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else

                Dim drInvoice As DataRow
                drInvoice = mdsInvoicewithBalance.Tables(0).NewRow
                'easto es lo nuevo
                drInvoice.Item("InvoiceNumber") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 0)
                drInvoice.Item("Dolares") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 1)
                drInvoice.Item("Pesos") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 2)
                drInvoice.Item("coinIATACode") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 3)
                drInvoice.Item("TravelAgencyBranchName") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 4)
                drInvoice.Item("TravelAgencyBranchId") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 5)
                drInvoice.Item("InvoiceId") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 6)
                drInvoice.Item("TRMINVOICE") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 10)

                SumTotal1(Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 3), Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 7), Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 8))

                mdsInvoicewithBalance.Tables(0).Rows.Add(drInvoice)
                Call StyleBalance()

                mdsInvoice.Tables(0).Rows.Remove(ToRemoveFromInvoice)
                Call StyleGridInvoice()
            End If
        End Sub

        Private Sub StyleGridInvoice()
            dtGridInvoice.DataSource = mdsInvoice.Tables(0)
            dtGridInvoice.TableStyles(0).MappingName = mdsInvoice.Tables(0).TableName
            dtGridInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "Dolares"
            dtGridInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "Pesos"
            dtGridInvoice.TableStyles(0).GridColumnStyles(3).MappingName = "coinIATACode"
            dtGridInvoice.TableStyles(0).GridColumnStyles(4).MappingName = "TravelAgencyBranchName"
            dtGridInvoice.TableStyles(0).GridColumnStyles(5).MappingName = "TravelAgencyBranchId"
            dtGridInvoice.TableStyles(0).GridColumnStyles(6).MappingName = "InvoiceId"
            'dtGridInvoice.TableStyles(0).GridColumnStyles(7).MappingName = "ValorAplicado"
            dtGridInvoice.TableStyles(0).GridColumnStyles(7).MappingName = "ValorAplicadoCOP"
            dtGridInvoice.TableStyles(0).GridColumnStyles(8).MappingName = "ValorAplicadoUSD"
            dtGridInvoice.TableStyles(0).GridColumnStyles(9).MappingName = "CustomerID"
            dtGridInvoice.TableStyles(0).GridColumnStyles(10).MappingName = "TRMINVOICE"
        End Sub

        'esta es la de la forma para seleccionar las facturas
        Private Sub StyleBalance()
            dtgrBalance.DataSource = mdsInvoicewithBalance.Tables(0)
            dtgrBalance.TableStyles(0).MappingName = mdsInvoicewithBalance.Tables(0).TableName
            dtgrBalance.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            dtgrBalance.TableStyles(0).GridColumnStyles(1).MappingName = "Dolares"
            dtgrBalance.TableStyles(0).GridColumnStyles(2).MappingName = "Pesos"
            dtgrBalance.TableStyles(0).GridColumnStyles(3).MappingName = "coinIATACode"
            dtgrBalance.TableStyles(0).GridColumnStyles(4).MappingName = "TravelAgencyBranchName"
            dtgrBalance.TableStyles(0).GridColumnStyles(5).MappingName = "TravelAgencyBranchId"
            dtgrBalance.TableStyles(0).GridColumnStyles(6).MappingName = "InvoiceId"
            dtgrBalance.TableStyles(0).GridColumnStyles(7).MappingName = "TRMINVOICE"
        End Sub

        Private Sub frmAfectaFacturas_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmAfectaFacturas_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
            Me.Close()
        End Sub

        Private Sub btnSaveNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveNote.Click
            Me.Close()
        End Sub
    End Class
End Namespace

