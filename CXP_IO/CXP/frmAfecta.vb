Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports Notes.Notes
Imports System.IO

Namespace CXP_IO
    Public Class frmAfecta
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
        Public blnFactura As Boolean
        Dim mintValueNote As Decimal
        Dim mintCustomerId As Integer
        Dim mDateNote As Date
        Dim mstrCoinIata As String
        Dim mintNameCustomer As String
        Dim dsInvoice As DataSet
        Dim dsInvoicewithBalance As DataSet
        Dim mintDestino As Integer
        'Dim mintValueapplied As Integer
        Dim mintValueapplied As Decimal
        Dim dtTicket As DataTable
        Dim dsTaxesTicket As DataSet
        Dim dsTktAnul As DataSet
        Dim mintNoteCause As Integer
        Dim mintConcepId As Integer
        Dim mintSettlementId As Integer
        Dim intThirdParty As Integer
        Dim intDebit As Integer
        Dim MontoLetras As String
        Dim mbooconfirm As Boolean
        Dim intParcialtotal As Decimal
        Dim intvlrPenal As Integer
        Dim intVlrDescu As Integer
        Dim intSubproductId As Integer
        Dim strNameSub As String
        Public objparentform As Object
        Private frmPrim As frmMain
        ' add manuel
        Private objParameters As Collection
        Private decTrm As Decimal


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
        Friend WithEvents lblVlrNota As System.Windows.Forms.Label
        Friend WithEvents dtGridInvoice As System.Windows.Forms.DataGrid
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Button3 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtVlrNota As System.Windows.Forms.TextBox
        Friend WithEvents txtVlrPorAplicar As System.Windows.Forms.TextBox
        Friend WithEvents lblPorAplicar As System.Windows.Forms.Label
        Friend WithEvents txtVlraplicado As System.Windows.Forms.TextBox
        Friend WithEvents lblVlrAplicado As System.Windows.Forms.Label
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
        Friend WithEvents lblNumberInvoice As System.Windows.Forms.Label
        Friend WithEvents txtNumberInvoice As System.Windows.Forms.TextBox
        Friend WithEvents txtObservation As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAfecta))
            Me.lblVlrNota = New IntegraMenuUserC.uscLabel()
            Me.txtVlrNota = New System.Windows.Forms.TextBox()
            Me.txtVlrPorAplicar = New System.Windows.Forms.TextBox()
            Me.lblPorAplicar = New IntegraMenuUserC.uscLabel()
            Me.dtGridInvoice = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.btnSaveNote = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.btnSelecInvoice = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.btnRemoveInvoice = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.dtgrBalance = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.txtObservation = New System.Windows.Forms.TextBox()
            Me.txtVlraplicado = New System.Windows.Forms.TextBox()
            Me.lblVlrAplicado = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.Button3 = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.lblCustomerA = New IntegraMenuUserC.uscLabel()
            Me.ttipbtnSelecInvoice = New System.Windows.Forms.ToolTip(Me.components)
            Me.ttipbtnRemoveInvoice = New System.Windows.Forms.ToolTip(Me.components)
            Me.lblNumberInvoice = New IntegraMenuUserC.uscLabel()
            Me.txtNumberInvoice = New System.Windows.Forms.TextBox()
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dtgrBalance, System.ComponentModel.ISupportInitialize).BeginInit()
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
            'lblVlrNota
            '
            Me.lblVlrNota.Location = New System.Drawing.Point(8, 60)
            Me.lblVlrNota.Name = "lblVlrNota"
            Me.lblVlrNota.Size = New System.Drawing.Size(72, 16)
            Me.lblVlrNota.TabIndex = 42
            Me.lblVlrNota.Text = "Valor Nota  :"
            '
            'txtVlrNota
            '
            Me.txtVlrNota.Location = New System.Drawing.Point(98, 57)
            Me.txtVlrNota.Name = "txtVlrNota"
            Me.txtVlrNota.ReadOnly = True
            Me.txtVlrNota.Size = New System.Drawing.Size(126, 20)
            Me.txtVlrNota.TabIndex = 0
            '
            'txtVlrPorAplicar
            '
            Me.txtVlrPorAplicar.Location = New System.Drawing.Point(342, 84)
            Me.txtVlrPorAplicar.Name = "txtVlrPorAplicar"
            Me.txtVlrPorAplicar.ReadOnly = True
            Me.txtVlrPorAplicar.Size = New System.Drawing.Size(120, 20)
            Me.txtVlrPorAplicar.TabIndex = 2
            '
            'lblPorAplicar
            '
            Me.lblPorAplicar.Location = New System.Drawing.Point(269, 86)
            Me.lblPorAplicar.Name = "lblPorAplicar"
            Me.lblPorAplicar.Size = New System.Drawing.Size(72, 16)
            Me.lblPorAplicar.TabIndex = 45
            Me.lblPorAplicar.Text = "Por Aplicar :"
            '
            'dtGridInvoice
            '
            Me.dtGridInvoice.AllowSorting = False
            Me.dtGridInvoice.CaptionText = "Factura Seleccionada"
            Me.dtGridInvoice.DataMember = ""
            Me.dtGridInvoice.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtGridInvoice.Location = New System.Drawing.Point(254, 136)
            Me.dtGridInvoice.Name = "dtGridInvoice"
            Me.dtGridInvoice.ReadOnly = True
            Me.dtGridInvoice.Size = New System.Drawing.Size(208, 192)
            Me.dtGridInvoice.TabIndex = 7
            Me.dtGridInvoice.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.dtGridInvoice
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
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
            'btnSaveNote
            '
            Me.btnSaveNote.Location = New System.Drawing.Point(325, 420)
            Me.btnSaveNote.Name = "btnSaveNote"
            Me.btnSaveNote.Size = New System.Drawing.Size(64, 23)
            Me.btnSaveNote.TabIndex = 10
            Me.btnSaveNote.Text = "Aceptar"
            '
            'btnSelecInvoice
            '
            Me.btnSelecInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnSelecInvoice.Location = New System.Drawing.Point(216, 204)
            Me.btnSelecInvoice.Name = "btnSelecInvoice"
            Me.btnSelecInvoice.Size = New System.Drawing.Size(32, 23)
            Me.btnSelecInvoice.TabIndex = 5
            Me.btnSelecInvoice.Text = ">>>"
            Me.ttipbtnSelecInvoice.SetToolTip(Me.btnSelecInvoice, "Seleccionar Factura")
            '
            'btnRemoveInvoice
            '
            Me.btnRemoveInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnRemoveInvoice.Location = New System.Drawing.Point(216, 236)
            Me.btnRemoveInvoice.Name = "btnRemoveInvoice"
            Me.btnRemoveInvoice.Size = New System.Drawing.Size(32, 23)
            Me.btnRemoveInvoice.TabIndex = 6
            Me.btnRemoveInvoice.Text = "<<<"
            Me.ttipbtnRemoveInvoice.SetToolTip(Me.btnRemoveInvoice, "Devolver Factura")
            '
            'dtgrBalance
            '
            Me.dtgrBalance.AllowSorting = False
            Me.dtgrBalance.CaptionText = "Saldo por factura"
            Me.dtgrBalance.DataMember = ""
            Me.dtgrBalance.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgrBalance.Location = New System.Drawing.Point(10, 136)
            Me.dtgrBalance.Name = "dtgrBalance"
            Me.dtgrBalance.ReadOnly = True
            Me.dtgrBalance.Size = New System.Drawing.Size(200, 192)
            Me.dtgrBalance.TabIndex = 4
            Me.dtgrBalance.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtgrBalance
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn6})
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
            'txtObservation
            '
            Me.txtObservation.Location = New System.Drawing.Point(8, 388)
            Me.txtObservation.Multiline = True
            Me.txtObservation.Name = "txtObservation"
            Me.txtObservation.Size = New System.Drawing.Size(456, 24)
            Me.txtObservation.TabIndex = 9
            '
            'txtVlraplicado
            '
            Me.txtVlraplicado.Location = New System.Drawing.Point(98, 83)
            Me.txtVlraplicado.Name = "txtVlraplicado"
            Me.txtVlraplicado.ReadOnly = True
            Me.txtVlraplicado.Size = New System.Drawing.Size(126, 20)
            Me.txtVlraplicado.TabIndex = 1
            '
            'lblVlrAplicado
            '
            Me.lblVlrAplicado.Location = New System.Drawing.Point(8, 86)
            Me.lblVlrAplicado.Name = "lblVlrAplicado"
            Me.lblVlrAplicado.Size = New System.Drawing.Size(84, 18)
            Me.lblVlrAplicado.TabIndex = 13
            Me.lblVlrAplicado.Text = "Valor Aplicado :"
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(8, 366)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(100, 21)
            Me.Label5.TabIndex = 17
            Me.Label5.Text = "Observaciones :"
            '
            'Button3
            '
            Me.Button3.Location = New System.Drawing.Point(395, 420)
            Me.Button3.Name = "Button3"
            Me.Button3.Size = New System.Drawing.Size(64, 23)
            Me.Button3.TabIndex = 11
            Me.Button3.Text = "Cancelar"
            '
            'txtCustomer
            '
            Me.txtCustomer.Enabled = False
            Me.txtCustomer.Location = New System.Drawing.Point(98, 110)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(364, 20)
            Me.txtCustomer.TabIndex = 3
            '
            'lblCustomerA
            '
            Me.lblCustomerA.Enabled = False
            Me.lblCustomerA.Location = New System.Drawing.Point(8, 113)
            Me.lblCustomerA.Name = "lblCustomerA"
            Me.lblCustomerA.Size = New System.Drawing.Size(48, 23)
            Me.lblCustomerA.TabIndex = 47
            Me.lblCustomerA.Text = "Cliente :"
            '
            'lblNumberInvoice
            '
            Me.lblNumberInvoice.Location = New System.Drawing.Point(8, 341)
            Me.lblNumberInvoice.Name = "lblNumberInvoice"
            Me.lblNumberInvoice.Size = New System.Drawing.Size(72, 23)
            Me.lblNumberInvoice.TabIndex = 68
            Me.lblNumberInvoice.Text = "No.Factura :"
            '
            'txtNumberInvoice
            '
            Me.txtNumberInvoice.Location = New System.Drawing.Point(86, 338)
            Me.txtNumberInvoice.Name = "txtNumberInvoice"
            Me.txtNumberInvoice.Size = New System.Drawing.Size(124, 20)
            Me.txtNumberInvoice.TabIndex = 8
            '
            'frmAfecta
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(471, 448)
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
            Me.Controls.Add(Me.lblPorAplicar)
            Me.Controls.Add(Me.lblVlrNota)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmAfecta"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Aplicación documentos a Proveedores  "
            Me.Controls.SetChildIndex(Me.lblVlrNota, 0)
            Me.Controls.SetChildIndex(Me.lblPorAplicar, 0)
            Me.Controls.SetChildIndex(Me.dtGridInvoice, 0)
            Me.Controls.SetChildIndex(Me.btnSaveNote, 0)
            Me.Controls.SetChildIndex(Me.btnSelecInvoice, 0)
            Me.Controls.SetChildIndex(Me.btnRemoveInvoice, 0)
            Me.Controls.SetChildIndex(Me.dtgrBalance, 0)
            Me.Controls.SetChildIndex(Me.lblVlrAplicado, 0)
            Me.Controls.SetChildIndex(Me.Label5, 0)
            Me.Controls.SetChildIndex(Me.Button3, 0)
            Me.Controls.SetChildIndex(Me.lblCustomerA, 0)
            Me.Controls.SetChildIndex(Me.txtVlrNota, 0)
            Me.Controls.SetChildIndex(Me.txtVlrPorAplicar, 0)
            Me.Controls.SetChildIndex(Me.txtObservation, 0)
            Me.Controls.SetChildIndex(Me.txtVlraplicado, 0)
            Me.Controls.SetChildIndex(Me.txtCustomer, 0)
            Me.Controls.SetChildIndex(Me.txtNumberInvoice, 0)
            Me.Controls.SetChildIndex(Me.lblNumberInvoice, 0)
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

        Public Property TRM() As Decimal
            Get
                Return decTrm
            End Get
            Set(ByVal Value As Decimal)
                decTrm = Value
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

        '' End Property Tkt Anulados

        Public Property TaxesTicket() As DataSet
            Get
                Return (dsTaxesTicket)
            End Get
            Set(ByVal Value As DataSet)
                dsTaxesTicket = Value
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

        Public Property Penalidad() As Integer
            Get
                Return intvlrPenal
            End Get
            Set(ByVal Value As Integer)
                intvlrPenal = Value
            End Set
        End Property

        Public Property Descuento() As Integer
            Get
                Return intVlrDescu
            End Get
            Set(ByVal Value As Integer)
                intVlrDescu = Value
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

        Public Property Ticket() As DataTable
            Get
                Return dtTicket
            End Get
            Set(ByVal Value As DataTable)
                dtTicket = Value
            End Set
        End Property

        Private Sub frmAfectaFacturas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbSaveToolBarState(Me.Name)
            Dim Customer As Customer.clsCustomer
            txtVlrNota.Text = Format(CDec(mintValueNote), "###,###,###.00")
            txtVlrPorAplicar.Text = Format(CDec(mintValueNote), "###,###,###.00")
            txtCustomer.Text = Me.NameCustomer
            ''mintNameCustomer()
            txtCustomer.Tag = Me.Customerid
            ''        mintCustomerId()
            LoadInvoicewithBalance()
            Select Case Me.Destino
                Case 0
                    'Me.cmbDocAfectar.SelectedIndex = 0
                    'Case 1
                    '   Me.cmbDocAfectar.SelectedIndex = 1
                    'Case 2
                    '   Me.cmbDocAfectar.SelectedIndex = 2
            End Select
        End Sub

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

        Public Function LoadInvoicewithBalance()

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
            Customer.UdlFileName = gstrBackOfficeUDLName
            Customer.Moneda = Me.CoinIata

            dsInvoicewithBalance = Customer.LoadInvoiceWithBalance
            dtgrBalance.DataSource = dsInvoicewithBalance.Tables(0)
            dtgrBalance.TableStyles(0).MappingName = dsInvoicewithBalance.Tables(0).TableName
            dtgrBalance.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            dtgrBalance.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
            dtgrBalance.TableStyles(0).GridColumnStyles(2).MappingName = "InvoiceId"
            dsInvoice = New DataSet
            dsInvoice.Tables.Add("Invoice")
            dsInvoice.Tables(0).Columns.Add("Invoicenumber")
            dsInvoice.Tables(0).Columns.Add("BalanceValue")
            dt = New DataColumn("ValorAplicado")
            dt.DataType = System.Type.GetType("System.Decimal")
            dsInvoice.Tables(0).Columns.Add(dt)
            dsInvoice.Tables(0).Columns.Add("InvoiceId")
        End Function

        Private Sub btnSelecInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelecInvoice.Click
            Dim frmApli As frmvlrapli
            Try
                frmApli = New frmvlrapli
                frmApli.txtValueNote.Text = txtVlrNota.Text
                frmApli.txtInvoice.Text = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 0)
                frmApli.txtInvoice.Tag = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 1)
                frmApli.InvoiceId = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 2)
                frmApli.txtValueNote.Tag = txtVlrPorAplicar.Text

                If Me.NoteCause = Billing.clsNote.enNoteCause.OtherNoted Then
                    frmApli.txtVlrParcial.Tag = 5
                End If

                frmApli.ShowDialog()
                If frmApli.Confirm = False Then
                    Exit Sub
                End If
                Dim decValorAplicado As Decimal
                Dim aplicadoDec As Integer

                If txtVlrPorAplicar.Text = 0 Then
                    MessageBox.Show("Total de la Nota ya aplicado", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    'Dim intValueInvoice As Integer
                    Dim intValueInvoice As Decimal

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

                            Dim poraplica As Integer
                            poraplica = txtVlrPorAplicar.Text
                            txtVlrPorAplicar.Text = Format(poraplica, "###,###,###.##")

                            Dim totalp As Integer
                            totalp = Val(txtVlraplicado.Text) + CDec(decValorAplicado)

                            Dim aplicados As Integer
                            aplicados = txtVlraplicado.Text
                            txtVlraplicado.Text = Format(aplicados, "###,###,###.##")
                            txtVlrPorAplicar.Text = CDec(txtVlrNota.Text) - Val(intParcialtotal)
                        Else
                            If Me.NoteCause = Billing.clsNote.enNoteCause.OtherNoted Then
                                decValorAplicado = CDec(frmApli.txtVlrParcial.Text)
                                intParcialtotal = CDec(intParcialtotal) + CDec(decValorAplicado)
                                txtVlrPorAplicar.Text = CDec(txtVlrNota.Text) - CDec(intParcialtotal)
                                txtVlraplicado.Text = CDec(intParcialtotal)

                                Dim poraplicar As Integer
                                poraplicar = txtVlrPorAplicar.Text
                                txtVlrPorAplicar.Text = Format(poraplicar, "###,###,###.##")

                                Dim aplicado As Integer
                                aplicado = txtVlraplicado.Text
                                txtVlraplicado.Text = Format(aplicado, "###,###,###.##")
                            Else
                                If CDec(txtVlrPorAplicar.Text) >= decValorAplicado Then
                                    decValorAplicado = CDec(frmApli.txtVlrParcial.Text)
                                    intParcialtotal = CDec(intParcialtotal) + CDec(decValorAplicado)
                                    txtVlrPorAplicar.Text = CDec(txtVlrNota.Text) - CDec(intParcialtotal)
                                    txtVlraplicado.Text = CDec(intParcialtotal)

                                    Dim porapli As Decimal
                                    porapli = txtVlrPorAplicar.Text
                                    txtVlrPorAplicar.Text = Format(porapli, "###,###,###.00")

                                    Dim aplica As Decimal
                                    aplica = txtVlraplicado.Text
                                    txtVlraplicado.Text = Format(aplica, "###,###,###.00")

                                Else
                                    decValorAplicado = txtVlrPorAplicar.Text
                                    txtVlraplicado.Text = txtVlrNota.Text

                                    Dim apl As Integer
                                    apl = txtVlraplicado.Text
                                    txtVlraplicado.Text = Format(apl, "###,###,###.##")
                                    txtVlrPorAplicar.Text = CDec(txtVlrNota.Text) - CDec(txtVlraplicado.Text)

                                    Dim por As Integer
                                    por = txtVlrPorAplicar.Text
                                    txtVlrPorAplicar.Text = Format(por, "###,###,###.##")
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
                        mintValueapplied = mintValueapplied + decValorAplicado
                        dsInvoice.Tables("Invoice").Rows.Add(drInvoice)
                        dsInvoicewithBalance.Tables(0).Rows.RemoveAt(actRow)
                        dtGridInvoice.DataSource = dsInvoice.Tables(0)
                        dtGridInvoice.TableStyles(0).MappingName = dsInvoice.Tables(0).TableName
                        dtGridInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
                        dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
                        dtGridInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "ValorAplicado"
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show("Datos Inconsistentes. Por favor Revise!", "Notas Crédito ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
            End Try
        End Sub

        Private Sub btnRemoveInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveInvoice.Click

            If dsInvoice.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim actRow1 As Integer
                Dim drInvoice As DataRow
                actRow1 = Me.dtGridInvoice.CurrentCell.RowNumber
                drInvoice = dsInvoicewithBalance.Tables(0).NewRow
                drInvoice.Item("InvoiceNumber") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 0)
                drInvoice.Item("BalanceValue") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 1)
                drInvoice.Item("InvoiceId") = dsInvoice.Tables(0).Rows(Me.dtGridInvoice.CurrentCell.RowNumber).Item("InvoiceId")
                dsInvoicewithBalance.Tables(0).Rows.Add(drInvoice)

                'Dim intValueInvoice As Integer
                Dim intValueInvoice As Decimal
                intValueInvoice = intValueInvoice + Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 2)
                intParcialtotal = CDec(intParcialtotal) - intValueInvoice
                txtVlraplicado.Text = CDec(txtVlraplicado.Text) - CDec(intValueInvoice)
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
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    'Call gFirstitem(Me.grdListNotes)
                Case 1 'Anterior
                    'Call gPrevItem(Me.grdListNotes)
                Case 2 'Siguiente
                    'Call gNextItem(Me.grdListNotes, mintRowCount)
                Case 3 'Ultimo
                    'Call gLastItem(Me.grdListNotes, mintRowCount)
                Case 4 ' Buscar
                    'Call Search()
                Case 5 'Nuevo
                    'Call NewItem()
                Case 6 'Editar
                    'Call EditItem()
                    'Me.tabListDetail.SelectedTab = Me.tabNotesCredit
                Case 7 'Grabar
                    'Call SaveItem()
                Case 8 'Deshacer
                    'Me.tabListDetail.SelectedTab = Me.tabList
                    'Call UnddoItem()
                Case 9 'Borrar
                    'Call DeleteItem()
                Case 10 'Salir
                    ''frmPrin = Me.MdiParent
                    '' frmPrin.tlbPrincipal.Buttons(0).Enabled = True
                    Me.Close()
            End Select
        End Sub

        Private Sub btnSaveNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveNote.Click

            'add manuel, 
            'verificamos si la numeración es manual
            Dim blnNumeroManual As Boolean
            Dim intAccountingDocumentID As Integer
            Const NotasCredito As Integer = 53

            Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments
            objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
            objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

            'If Me.NoteCause = 5 Then
            ' debito  2
            'objAccountingDocuments.AccountingDocumentID = 2
            'intAccountingDocumentID = 2
            'Else
            ' Nota Credito credito  3

            objAccountingDocuments.AccountingDocumentID = NotasCredito
            intAccountingDocumentID = NotasCredito

            'End If

            objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

            Try

                objAccountingDocuments.Load()
                blnNumeroManual = objAccountingDocuments.Manual

            Catch ex As Exception

                MessageBox.Show("Imposible validar el documento", "Notas Proveedores", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub

            End Try
            '  fin add manuel

            Dim result As Windows.Forms.DialogResult
            Dim otConcep As String
            ''Dim oNotes As New Billing.clsNote
            Dim oNotes As New CXP.clsCXP
            oNotes.InvoiceAsociate = dsInvoice.Tables(0)

            oNotes.NoteCause = mintNoteCause

            'If oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNoted Then
            '    oNotes.NoteType = Billing.clsNote.enNoteType.Debit
            'Else
            '    oNotes.NoteType = Billing.clsNote.enNoteType.Credit
            'End If

            ''Nota Credito Proveedores
            oNotes.NoteType = Billing.clsNote.enNoteType.Credit

            'If oNotes.Penalidad Then
            'oNotes.Amount = 0
            'End If

            'If oNotes.Descuento Then
            '    oNotes.Descuento = 0
            '    oNotes.Amount = 0
            'End If

            oNotes.SubProductId = 88

            oNotes.Value = mintValueNote
            oNotes.NoteDate = mDateNote
            oNotes.CoinIATACode = mstrCoinIata
            oNotes.ObservationNote = txtObservation.Text
            oNotes.TRM = Me.TRM
            oNotes.CustomerId = mintCustomerId
            oNotes.NumberNote = "             "
            oNotes.Ticket = dtTicket
            ''oNotes.TaxesTicket = dsTaxesTicket
            oNotes.ThirdPartyID = intThirdParty
            ''oNotes.tktAnul = dsTktAnul
            ''oNotes.Itinerary = Itinerary
            oNotes.DecimalPrecision = gintDecimalPrecision
            ' daniel
            MontoLetras = ValorLetras(oNotes.Value, oNotes.CoinIATACode)
            'MontoLetras = WrittenAmount(oNotes.Value)

            ' add manuel
            oNotes.Manual = blnNumeroManual

            oNotes.Concept = mintConcepId
            Dim datClosingDate As Date
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Try
                objDateOfClosing.Load()
                datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                If DateDiff(DateInterval.Day, datClosingDate, mDateNote) <= 0 Then
                    MessageBox.Show("Fecha de Nota Crédito menor a la fecha de Cierre Contable", "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible traer fecha de Cierre", "Notas Credito Proveedores", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End Try

            objDateOfClosing = Nothing

            ''If oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNotec Or oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNoted Then
            ''    If oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNotec Then
            ''        otConcep = "Otras notas crédito"
            ''    Else
            ''        otConcep = "Otras notas débito"
            ''    End If
            ''Else
            ''    otConcep = "Notas"
            ''End If

            otConcep = "Notas crédito Proveedores"

            oNotes.Settlement = mintSettlementId
            oNotes.TravelAgencyBranchID = gintTravelAgencyBranchID
            oNotes.UdlFileName = gstrBackOfficeUDLName
            ' Se valida para que 
            If Val(txtVlrPorAplicar.Text) > 0 And oNotes.NoteCause <> Billing.clsNote.enNoteCause.OtherNoted Then
                result = MessageBox.Show("El valor por aplicar de la Nota tiene saldo, Por favor Revise !", "Aplicación de Notas Crédito a Proveedores", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)

                ''If result = DialogResult.OK Then
                ''    oNotes.CrearDeposito = True
                ''    ''oNotes.Amount = Val(txtVlrPorAplicar.Text)
                ''    oNotes.Amount = CDec(txtVlrPorAplicar.Text)
                ''Else
                ''    Exit Sub
                ''End If
                Exit Sub
            Else
                If Val(txtVlrPorAplicar.Text) > 0 Then
                    MessageBox.Show("No ha seleccionado ningun documento a afectar", "Aplicación de Notas Crédito a Proveedores", MessageBoxButtons.OK, MessageBoxIcon.Question)
                    Exit Sub
                End If
            End If
            'If intvlrPenal > 0 Then
            '    oNotes.Penalidad = True
            'End If

            'If intVlrDescu > 0 Then
            '    oNotes.Descuento = True
            'End If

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

            ' si el tkt es anulado preguntamos si se va a reembolsar
            'If Me.NoteCause = 2 Then    ' anulacion de tkt facturado

            '    result = MessageBox.Show("Desea revisar el tiquete ?", "Revisar", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
            '    If result = DialogResult.OK Then

            '        Dim objForm As frmRevisaTKT
            '        objForm = New frmRevisaTKT
            '        '                objForm.MdiParent = Me

            '        objForm.InvoiceDetail = dtTicket.Rows(0).Item("InvoiceDetailId")

            '        objForm.ShowDialog()
            '        'objForm.Show()
            '        objForm = Nothing

            '    End If

            'End If
            ''''''''''''''  fin add manuel

            If oNotes.SaveNote(gstrUsuario) Then
                If oNotes.NoteType = Billing.clsNote.enNoteType.Credit Then
                    ''MessageBox.Show("Nota Crédito a Proveedor Generada, Su número de Nota Crédito es : " & oNotes.NumberNote)
                    MessageBox.Show("Nota Crédito Generada, Su número de Nota es:" & oNotes.NumberNote, "Confirmacion Nota Crédito")
                    result = MessageBox.Show("Desea imprimir la Nota Credito?", "Impresión Notas Crédito", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                    If result = DialogResult.OK Then
                        PrintNote(oNotes.NumberNote, otConcep, MontoLetras)
                    End If
                Else
                    'MessageBox.Show("Nota Débito a Proveedor Generada, su Número de Nota Débito es : " & oNotes.NumberNote)
                    'result = MessageBox.Show("Desea imprimir la Nota ?", "Notas Debito a Proveedores", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                    'If result = DialogResult.OK Then
                    '    '' PrintInvoice(oNotes.Id, oNotes.Concept)
                    '    PrintNote(oNotes.ID, otConcep, MontoLetras)
                    'End If
                End If
            Else
                MessageBox.Show(oNotes.ErrorDescription)
            End If
            Me.Hide()
            'CallfrmPrincipal()
        End Sub

        'Private Sub CallfrmPrincipal()
        '    Me.Close()
        '    Dim frmcallNotes As frmNotes
        '    frmcallNotes = New frmNotes
        '    frmcallNotes.Show()
        'End Sub

        Private Function PrintNote(ByVal IdNote As Integer, ByVal otConcep As String, ByVal MontoLetras As String)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            'application.LocalUserAppDataPath

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Cxp\NotesSupplierDocSup.rpt")
                rptReport.SetParameterValue("@InitialNoteNumber", IdNote)
                rptReport.SetParameterValue("@FinalNoteNumber", IdNote)
                rptReport.SetParameterValue("@TravelAgyBranchId", gintTravelAgencyBranchID)
                rptReport.SetParameterValue("picturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Notas Crédito Proveedores", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.MdiParent = Me.ParentForm
            objfrmReportView.Source = rptReport
            objfrmReportView.EnableOnlyPdf = True
            ''objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()

        End Function

        Private Sub frmAfectaFacturas_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmAfectaFacturas_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub txtNumberInvoice_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNumberInvoice.TextChanged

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
            Me.Hide()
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

    End Class
End Namespace

