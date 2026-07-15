Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmCustomerBills
        Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents txtInvoice As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents dgtcTravelAgencyBranchId As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcAgencyBranchName As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcTravelAgencyBranchIdDer As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcTravelagencyBranchNameDer As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Me.dtGridInvoice = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcTravelAgencyBranchIdDer = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcTravelagencyBranchNameDer = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.btnSaveNote = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnSelecInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnRemoveInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.dtgrBalance = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcTravelAgencyBranchId = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcAgencyBranchName = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Button3 = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.lblCustomerA = New IntegraMenuUserC.uscLabel()
            Me.ttipbtnSelecInvoice = New System.Windows.Forms.ToolTip(Me.components)
            Me.ttipbtnRemoveInvoice = New System.Windows.Forms.ToolTip(Me.components)
            Me.lblTotalBills = New IntegraMenuUserC.uscLabel()
            Me.txtNumberInvoice = New System.Windows.Forms.TextBox()
            Me.grbCustomerBills = New System.Windows.Forms.GroupBox()
            Me.txtInvoice = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dtgrBalance, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grbCustomerBills.SuspendLayout()
            Me.SuspendLayout()
            '
            'dtGridInvoice
            '
            Me.dtGridInvoice.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.dtGridInvoice.CaptionText = "Factura Seleccionada"
            Me.dtGridInvoice.DataMember = ""
            Me.dtGridInvoice.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtGridInvoice.Location = New System.Drawing.Point(524, 15)
            Me.dtGridInvoice.Name = "dtGridInvoice"
            Me.dtGridInvoice.ReadOnly = True
            Me.dtGridInvoice.Size = New System.Drawing.Size(425, 368)
            Me.dtGridInvoice.TabIndex = 7
            Me.dtGridInvoice.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.dtGridInvoice
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn7, Me.dgtcTravelAgencyBranchIdDer, Me.dgtcTravelagencyBranchNameDer, Me.DataGridTextBoxColumn15})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "InvoiceID"
            Me.DataGridTextBoxColumn3.Width = 0
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "Factura"
            Me.DataGridTextBoxColumn13.Width = 80
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Moneda"
            Me.DataGridTextBoxColumn12.Width = 50
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn4.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Saldo en Pesos"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn9.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Saldo en Dolares"
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn6.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Valor Aplicado En Pesos"
            Me.DataGridTextBoxColumn6.Width = 127
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn5.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Valor Aplicado En Dolares"
            Me.DataGridTextBoxColumn5.Width = 127
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "CustomerID"
            Me.DataGridTextBoxColumn7.Width = 0
            '
            'dgtcTravelAgencyBranchIdDer
            '
            Me.dgtcTravelAgencyBranchIdDer.Format = ""
            Me.dgtcTravelAgencyBranchIdDer.FormatInfo = Nothing
            Me.dgtcTravelAgencyBranchIdDer.Width = 0
            '
            'dgtcTravelagencyBranchNameDer
            '
            Me.dgtcTravelagencyBranchNameDer.Format = ""
            Me.dgtcTravelagencyBranchNameDer.FormatInfo = Nothing
            Me.dgtcTravelagencyBranchNameDer.HeaderText = "Sucursal"
            Me.dgtcTravelagencyBranchNameDer.Width = 75
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "TRM FACTURA"
            Me.DataGridTextBoxColumn15.Width = 75
            '
            'btnSaveNote
            '
            Me.btnSaveNote.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnSaveNote.Location = New System.Drawing.Point(765, 465)
            Me.btnSaveNote.Name = "btnSaveNote"
            Me.btnSaveNote.Size = New System.Drawing.Size(90, 26)
            Me.btnSaveNote.TabIndex = 8
            Me.btnSaveNote.Text = "Aceptar"
            '
            'btnSelecInvoice
            '
            Me.btnSelecInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnSelecInvoice.Location = New System.Drawing.Point(482, 148)
            Me.btnSelecInvoice.Name = "btnSelecInvoice"
            Me.btnSelecInvoice.Size = New System.Drawing.Size(33, 26)
            Me.btnSelecInvoice.TabIndex = 9
            Me.btnSelecInvoice.Text = ">"
            Me.ttipbtnSelecInvoice.SetToolTip(Me.btnSelecInvoice, "Seleccionar Factura")
            '
            'btnRemoveInvoice
            '
            Me.btnRemoveInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnRemoveInvoice.Location = New System.Drawing.Point(482, 181)
            Me.btnRemoveInvoice.Name = "btnRemoveInvoice"
            Me.btnRemoveInvoice.Size = New System.Drawing.Size(33, 27)
            Me.btnRemoveInvoice.TabIndex = 10
            Me.btnRemoveInvoice.Text = "<"
            Me.ttipbtnRemoveInvoice.SetToolTip(Me.btnRemoveInvoice, "Devolver Factura")
            '
            'dtgrBalance
            '
            Me.dtgrBalance.AllowNavigation = False
            Me.dtgrBalance.CaptionText = "Saldo por factura"
            Me.dtgrBalance.DataMember = ""
            Me.dtgrBalance.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgrBalance.Location = New System.Drawing.Point(6, 12)
            Me.dtgrBalance.Name = "dtgrBalance"
            Me.dtgrBalance.ReadOnly = True
            Me.dtgrBalance.Size = New System.Drawing.Size(469, 368)
            Me.dtgrBalance.TabIndex = 11
            Me.dtgrBalance.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtgrBalance
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn10, Me.dgtcTravelAgencyBranchId, Me.dgtcAgencyBranchName, Me.DataGridTextBoxColumn14})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "InvoiceID"
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Factura"
            Me.DataGridTextBoxColumn2.Width = 80
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Moneda"
            Me.DataGridTextBoxColumn11.Width = 75
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn8.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Saldo en Pesos"
            Me.DataGridTextBoxColumn8.Width = 115
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Saldo en Dolares"
            Me.DataGridTextBoxColumn10.Width = 115
            '
            'dgtcTravelAgencyBranchId
            '
            Me.dgtcTravelAgencyBranchId.Format = ""
            Me.dgtcTravelAgencyBranchId.FormatInfo = Nothing
            Me.dgtcTravelAgencyBranchId.Width = 0
            '
            'dgtcAgencyBranchName
            '
            Me.dgtcAgencyBranchName.Format = ""
            Me.dgtcAgencyBranchName.FormatInfo = Nothing
            Me.dgtcAgencyBranchName.HeaderText = "Sucursal"
            Me.dgtcAgencyBranchName.Width = 75
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "TRM FACTURA"
            Me.DataGridTextBoxColumn14.Width = 75
            '
            'Button3
            '
            Me.Button3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Button3.Location = New System.Drawing.Point(862, 465)
            Me.Button3.Name = "Button3"
            Me.Button3.Size = New System.Drawing.Size(90, 26)
            Me.Button3.TabIndex = 18
            Me.Button3.Text = "Cancelar"
            '
            'txtCustomer
            '
            Me.txtCustomer.Enabled = False
            Me.txtCustomer.Location = New System.Drawing.Point(88, 14)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(576, 22)
            Me.txtCustomer.TabIndex = 62
            '
            'lblCustomerA
            '
            Me.lblCustomerA.Enabled = False
            Me.lblCustomerA.Location = New System.Drawing.Point(18, 17)
            Me.lblCustomerA.Name = "lblCustomerA"
            Me.lblCustomerA.Size = New System.Drawing.Size(58, 27)
            Me.lblCustomerA.TabIndex = 63
            Me.lblCustomerA.Text = "Cliente :"
            '
            'lblTotalBills
            '
            Me.lblTotalBills.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblTotalBills.AutoSize = True
            Me.lblTotalBills.Location = New System.Drawing.Point(18, 470)
            Me.lblTotalBills.Name = "lblTotalBills"
            Me.lblTotalBills.Size = New System.Drawing.Size(52, 17)
            Me.lblTotalBills.TabIndex = 68
            Me.lblTotalBills.Text = "Total  :"
            '
            'txtNumberInvoice
            '
            Me.txtNumberInvoice.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.txtNumberInvoice.Enabled = False
            Me.txtNumberInvoice.Location = New System.Drawing.Point(73, 467)
            Me.txtNumberInvoice.Name = "txtNumberInvoice"
            Me.txtNumberInvoice.Size = New System.Drawing.Size(125, 22)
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
            Me.grbCustomerBills.Location = New System.Drawing.Point(4, 68)
            Me.grbCustomerBills.Name = "grbCustomerBills"
            Me.grbCustomerBills.Size = New System.Drawing.Size(956, 390)
            Me.grbCustomerBills.TabIndex = 69
            Me.grbCustomerBills.TabStop = False
            '
            'txtInvoice
            '
            Me.txtInvoice.Location = New System.Drawing.Point(88, 44)
            Me.txtInvoice.Name = "txtInvoice"
            Me.txtInvoice.Size = New System.Drawing.Size(120, 22)
            Me.txtInvoice.TabIndex = 70
            '
            'Label1
            '
            Me.Label1.Enabled = False
            Me.Label1.Location = New System.Drawing.Point(18, 47)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(58, 20)
            Me.Label1.TabIndex = 71
            Me.Label1.Text = "Factura:"
            '
            'frmCustomerBills
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(969, 500)
            Me.Controls.Add(Me.Label1)
            Me.Controls.Add(Me.txtInvoice)
            Me.Controls.Add(Me.txtCustomer)
            Me.Controls.Add(Me.lblTotalBills)
            Me.Controls.Add(Me.txtNumberInvoice)
            Me.Controls.Add(Me.grbCustomerBills)
            Me.Controls.Add(Me.lblCustomerA)
            Me.Controls.Add(Me.Button3)
            Me.Controls.Add(Me.btnSaveNote)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmCustomerBills"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Aplicación documentos"
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dtgrBalance, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grbCustomerBills.ResumeLayout(False)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

#Region "VARIABLES"
        Public mdatRCDate As DateTime
        Public mstrCoinIata As String
        Public blnFactura As Boolean
        Dim mintValueNote As Integer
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
        Public saldoDeposito As Decimal
        Private mdecTRM As Decimal
        Private mstrCoinIataCode As String
        Private mstrLocalCoinIataCode As String

        Private mdecTotalBilling As Decimal
        Private mstrNameCustomer As String

        Dim dvTax As DataView

        'Datasets
        Dim mdsInvoice As DataSet
        Dim mdsInvoicewithBalance As DataSet
        Dim mdsTaxesTicket As DataSet
        Dim mdsTktAnul As DataSet
#End Region

#Region "PROPERTIES"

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
                Return mdecTRM
            End Get
            Set(ByVal Value As Decimal)
                mdecTRM = Value
            End Set
        End Property

        Public Property CoinIataCode() As String
            Get
                Return mstrCoinIataCode
            End Get
            Set(ByVal Value As String)
                mstrCoinIataCode = Value
            End Set
        End Property

        Public Property LocalCoinIataCode() As String
            Get
                Return mstrLocalCoinIataCode
            End Get
            Set(ByVal Value As String)
                mstrLocalCoinIataCode = Value
            End Set
        End Property

#End Region

        Private Sub frmAfectaFacturas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim Customer As Customer.clsCustomer

            Call gTlbDeActivateNavigation()
            Call gTlbDeActivatedEdition()

            'Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            Call gTlbSaveToolBarState(Me.Name)

            txtCustomer.Text = mstrNameCustomer
            txtCustomer.Tag = mintCustomerId

            'Call StyleGridInvoice()
            StyleGridInvoice()
            Call LoadInvoicewithBalance()

            Call SumTotal()
        End Sub

        Public Function LoadInvoicewithBalance()
            Dim objCustomerRC As New Treasury.clsRC

            objCustomerRC.ThirdPartyID = mintThirdPartyID
            objCustomerRC.TravelAgencyBranchID = gintTravelAgencyBranchID
            objCustomerRC.RCDate = Me.mdatRCDate
            objCustomerRC.CoinIATACode = Me.CoinIataCode

            objCustomerRC.UdlFileName = gstrBackOfficeUDLName
            objCustomerRC.TRM = Me.TRM
            objCustomerRC.Tipo = 1

            If mdsInvoicewithBalance.Tables(0).Rows.Count = 0 And mdsInvoice.Tables(0).Rows.Count = 0 Then
                mdsInvoicewithBalance = objCustomerRC.LoadInvoicesWithBalancePerDate
            End If

            Call StyleBalance()
        End Function

        Private Function ValueToPay(ByVal decSaldoPesos As Decimal, _
                                    ByVal decSaldoDolares As Decimal, _
                                    ByVal strInvoiceCoinIataCode As String) As Object
            Dim objForm As New frmBillValueToPay

            Dim decValue(2) As Decimal

            With objForm
                .SaldoPesos = decSaldoPesos
                .SaldoDolares = decSaldoDolares
                .InvoiceCoinIataCode = strInvoiceCoinIataCode
                .RCCoinIataCode = Me.CoinIataCode
                .LocalCoinIataCode = Me.LocalCoinIataCode
                .TRM = Me.TRM


                .ShowDialog()
            End With

            If objForm.OK = True Then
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
        End Function

        Private Sub btnSelecInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelecInvoice.Click
            Dim decValorAplicado(2) As Decimal
            Dim decValueInvoice As Decimal
            Dim drInvoice As DataRow
            Dim actRow As Integer

            If mdsInvoicewithBalance.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else

                decValorAplicado = ValueToPay(Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 3), _
                                              Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 4), _
                                              Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 2))

                If decValorAplicado(0) > 0 And decValorAplicado(1) > 0 Then
                    drInvoice = mdsInvoice.Tables(0).NewRow
                    drInvoice.Item("InvoiceNumber") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 1)
                    drInvoice.Item("InvoiceId") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 0)
                    drInvoice.Item("Pesos") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 3)
                    drInvoice.Item("Dolares") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 4)
                    drInvoice.Item("CoinIATACode") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 2)
                    drInvoice.Item("ValorAplicadoCOP") = decValorAplicado(0)
                    drInvoice.Item("ValorAplicadoUSD") = decValorAplicado(1)
                    drInvoice.Item("CustomerID") = mintCustomerId
                    drInvoice.Item("TravelAgencyBranchId") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 5)
                    drInvoice.Item("TravelAgencyBranchName") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 6)
                    drInvoice.Item("TRMINVOICE") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 7)

                    mdsInvoice.Tables("Invoice").Rows.Add(drInvoice)
                    mdsInvoicewithBalance.Tables(0).Rows.Remove(ToRemoveFromInvoicewithBalance)

                    StyleGridInvoice()
                End If
            End If

            SumTotal()
        End Sub

        Private Function ToRemoveFromInvoicewithBalance() As DataRow
            Dim dtRow() As DataRow
            dtRow = mdsInvoicewithBalance.Tables(0).Select("InvoiceID='" & Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 0) & "'")
            Return dtRow(0)
        End Function

        Private Function ToRemoveFromInvoice() As DataRow
            Dim dtRow() As DataRow
            dtRow = mdsInvoice.Tables(0).Select("InvoiceID='" & Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 0) & "'")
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
                If Me.CoinIataCode = "COP" Then
                    decSumValueToPay = decSumValueToPay + CType(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoCOP"), Decimal)
                Else
                    decSumValueToPay = decSumValueToPay + CType(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoUSD"), Decimal)
                End If
            Next
            'Me.txtNumberInvoice.Text = decSumValueToPay.ToString
            Me.txtNumberInvoice.Text = CDec(decSumValueToPay.ToString) 'Modificacion rfa
            Me.txtNumberInvoice.Text = Format(Val(txtNumberInvoice.Text), "###,###,###.00")
            Return decSumValueToPay
        End Function

        Private Sub btnRemoveInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveInvoice.Click
            If mdsInvoice.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else

                Dim drInvoice As DataRow
                drInvoice = mdsInvoicewithBalance.Tables(0).NewRow
                drInvoice.Item("InvoiceNumber") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 1)
                drInvoice.Item("InvoiceId") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 0)
                drInvoice.Item("CoinIataCode") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 2)
                drInvoice.Item("Pesos") = CDec(Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 3))
                drInvoice.Item("Dolares") = CDec(Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 4))
                drInvoice.Item("TravelAgencyBranchId") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 8)
                drInvoice.Item("TravelAgencyBranchName") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 9)
                drInvoice.Item("TRMINVOICE") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 10)

                mdsInvoicewithBalance.Tables(0).Rows.Add(drInvoice)
                'Dim intValueInvoice As Integer
                'intValueInvoice = intValueInvoice + Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 2)

                mdsInvoice.Tables(0).Rows.Remove(ToRemoveFromInvoice)
                Call StyleBalance()
            End If
            SumTotal()
        End Sub

        Private Sub StyleGridInvoice()
            dtGridInvoice.DataSource = mdsInvoice.Tables(0)
            dtGridInvoice.TableStyles(0).MappingName = mdsInvoice.Tables(0).TableName
            dtGridInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceID"
            dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "InvoiceNumber"
            dtGridInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "CoinIataCode"
            dtGridInvoice.TableStyles(0).GridColumnStyles(3).MappingName = "Pesos"
            dtGridInvoice.TableStyles(0).GridColumnStyles(4).MappingName = "Dolares"
            dtGridInvoice.TableStyles(0).GridColumnStyles(5).MappingName = "ValorAplicadoCOP"
            dtGridInvoice.TableStyles(0).GridColumnStyles(6).MappingName = "ValorAplicadoUSD"
            dtGridInvoice.TableStyles(0).GridColumnStyles(7).MappingName = "CustomerID"
            dtGridInvoice.TableStyles(0).GridColumnStyles(8).MappingName = "TravelAgencyBranchId"
            dtGridInvoice.TableStyles(0).GridColumnStyles(9).MappingName = "TravelAgencyBranchName"
            dtGridInvoice.TableStyles(0).GridColumnStyles(10).MappingName = "TRMINVOICE"
        End Sub

        Private Sub StyleBalance()
            dtgrBalance.DataSource = mdsInvoicewithBalance.Tables(0)
            dtgrBalance.TableStyles(0).MappingName = mdsInvoicewithBalance.Tables(0).TableName
            dtgrBalance.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceID"
            dtgrBalance.TableStyles(0).GridColumnStyles(1).MappingName = "InvoiceNumber"
            dtgrBalance.TableStyles(0).GridColumnStyles(2).MappingName = "CoinIATACode"
            dtgrBalance.TableStyles(0).GridColumnStyles(3).MappingName = "Pesos"
            dtgrBalance.TableStyles(0).GridColumnStyles(4).MappingName = "Dolares"
            dtgrBalance.TableStyles(0).GridColumnStyles(5).MappingName = "TravelAgencyBranchId"
            dtgrBalance.TableStyles(0).GridColumnStyles(6).MappingName = "TravelAgencyBranchName"
            dtgrBalance.TableStyles(0).GridColumnStyles(7).MappingName = "TRMINVOICE"

        End Sub

        Public Itinerary As Object
        Dim oParams As Collection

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

        Private Sub txtNumberInvoice_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNumberInvoice.TextChanged

        End Sub

        Private Sub grbCustomerBills_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grbCustomerBills.Enter

        End Sub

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
    End Class
End Namespace

