Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Notes
    Public Class frmAfectaFacturas
        Inherits IntegraMenuUserC.IntegraForm
        Public blnFactura As Boolean
        Dim mintValueNote As Decimal
        Dim mintCustomerId As Integer
        Dim mDateNote As DateTime
        Dim mstrCoinIata As String
        Dim mintNameCustomer As String
        Dim dsInvoice As DataSet
        Dim dsInvoicewithBalance As DataSet
        Dim mintDestino As Integer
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
        Friend WithEvents cmbDocAfectar As System.Windows.Forms.ComboBox
        Friend WithEvents lblDocumentos As System.Windows.Forms.Label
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
            Me.btnSaveNote = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnSelecInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnRemoveInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.dtgrBalance = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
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
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dtgrBalance, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'lblVlrNota
            '
            Me.lblVlrNota.Location = New System.Drawing.Point(307, 14)
            Me.lblVlrNota.Name = "lblVlrNota"
            Me.lblVlrNota.Size = New System.Drawing.Size(87, 26)
            Me.lblVlrNota.TabIndex = 0
            Me.lblVlrNota.Text = "Valor Nota  :"
            '
            'lblDocumentos
            '
            Me.lblDocumentos.Location = New System.Drawing.Point(14, 14)
            Me.lblDocumentos.Name = "lblDocumentos"
            Me.lblDocumentos.Size = New System.Drawing.Size(106, 18)
            Me.lblDocumentos.TabIndex = 1
            Me.lblDocumentos.Text = "Documento :"
            '
            'txtVlrNota
            '
            Me.txtVlrNota.Location = New System.Drawing.Point(401, 10)
            Me.txtVlrNota.Name = "txtVlrNota"
            Me.txtVlrNota.ReadOnly = True
            Me.txtVlrNota.Size = New System.Drawing.Size(156, 22)
            Me.txtVlrNota.TabIndex = 1
            '
            'txtVlrPorAplicar
            '
            Me.txtVlrPorAplicar.Location = New System.Drawing.Point(401, 40)
            Me.txtVlrPorAplicar.Name = "txtVlrPorAplicar"
            Me.txtVlrPorAplicar.ReadOnly = True
            Me.txtVlrPorAplicar.Size = New System.Drawing.Size(156, 22)
            Me.txtVlrPorAplicar.TabIndex = 4
            '
            'lblPorAplicar
            '
            Me.lblPorAplicar.Location = New System.Drawing.Point(307, 44)
            Me.lblPorAplicar.Name = "lblPorAplicar"
            Me.lblPorAplicar.Size = New System.Drawing.Size(87, 18)
            Me.lblPorAplicar.TabIndex = 4
            Me.lblPorAplicar.Text = "Por Aplicar :"
            '
            'cmbDocAfectar
            '
            Me.cmbDocAfectar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbDocAfectar.Location = New System.Drawing.Point(127, 10)
            Me.cmbDocAfectar.Name = "cmbDocAfectar"
            Me.cmbDocAfectar.Size = New System.Drawing.Size(142, 24)
            Me.cmbDocAfectar.TabIndex = 5
            '
            'dtGridInvoice
            '
            Me.dtGridInvoice.AllowSorting = False
            Me.dtGridInvoice.CaptionText = "Factura Seleccionada"
            Me.dtGridInvoice.DataMember = ""
            Me.dtGridInvoice.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtGridInvoice.Location = New System.Drawing.Point(307, 102)
            Me.dtGridInvoice.Name = "dtGridInvoice"
            Me.dtGridInvoice.ReadOnly = True
            Me.dtGridInvoice.Size = New System.Drawing.Size(250, 221)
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
            Me.DataGridTextBoxColumn4.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn4.Width = 70
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn5.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Aplicado"
            Me.DataGridTextBoxColumn5.Width = 70
            '
            'btnSaveNote
            '
            Me.btnSaveNote.Location = New System.Drawing.Point(396, 432)
            Me.btnSaveNote.Name = "btnSaveNote"
            Me.btnSaveNote.Size = New System.Drawing.Size(77, 26)
            Me.btnSaveNote.TabIndex = 8
            Me.btnSaveNote.Text = "Aceptar"
            '
            'btnSelecInvoice
            '
            Me.btnSelecInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnSelecInvoice.Location = New System.Drawing.Point(259, 185)
            Me.btnSelecInvoice.Name = "btnSelecInvoice"
            Me.btnSelecInvoice.Size = New System.Drawing.Size(39, 26)
            Me.btnSelecInvoice.TabIndex = 9
            Me.btnSelecInvoice.Text = ">>>"
            Me.ttipbtnSelecInvoice.SetToolTip(Me.btnSelecInvoice, "Seleccionar Factura")
            '
            'btnRemoveInvoice
            '
            Me.btnRemoveInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnRemoveInvoice.Location = New System.Drawing.Point(259, 222)
            Me.btnRemoveInvoice.Name = "btnRemoveInvoice"
            Me.btnRemoveInvoice.Size = New System.Drawing.Size(39, 26)
            Me.btnRemoveInvoice.TabIndex = 10
            Me.btnRemoveInvoice.Text = "<<<"
            Me.ttipbtnRemoveInvoice.SetToolTip(Me.btnRemoveInvoice, "Devolver Factura")
            '
            'dtgrBalance
            '
            Me.dtgrBalance.AllowSorting = False
            Me.dtgrBalance.CaptionText = "Saldo por factura"
            Me.dtgrBalance.DataMember = ""
            Me.dtgrBalance.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgrBalance.Location = New System.Drawing.Point(10, 102)
            Me.dtgrBalance.Name = "dtgrBalance"
            Me.dtgrBalance.ReadOnly = True
            Me.dtgrBalance.Size = New System.Drawing.Size(240, 221)
            Me.dtgrBalance.TabIndex = 11
            Me.dtgrBalance.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtgrBalance
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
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
            Me.DataGridTextBoxColumn2.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn2.Width = 80
            '
            'txtObservation
            '
            Me.txtObservation.Location = New System.Drawing.Point(10, 397)
            Me.txtObservation.Multiline = True
            Me.txtObservation.Name = "txtObservation"
            Me.txtObservation.Size = New System.Drawing.Size(547, 28)
            Me.txtObservation.TabIndex = 12
            '
            'txtVlraplicado
            '
            Me.txtVlraplicado.Location = New System.Drawing.Point(127, 40)
            Me.txtVlraplicado.Name = "txtVlraplicado"
            Me.txtVlraplicado.ReadOnly = True
            Me.txtVlraplicado.Size = New System.Drawing.Size(137, 22)
            Me.txtVlraplicado.TabIndex = 3
            '
            'lblVlrAplicado
            '
            Me.lblVlrAplicado.Location = New System.Drawing.Point(14, 44)
            Me.lblVlrAplicado.Name = "lblVlrAplicado"
            Me.lblVlrAplicado.Size = New System.Drawing.Size(106, 26)
            Me.lblVlrAplicado.TabIndex = 13
            Me.lblVlrAplicado.Text = "Valor Aplicado :"
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(10, 369)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(110, 27)
            Me.Label5.TabIndex = 17
            Me.Label5.Text = "Observaciones :"
            '
            'Button3
            '
            Me.Button3.Location = New System.Drawing.Point(480, 432)
            Me.Button3.Name = "Button3"
            Me.Button3.Size = New System.Drawing.Size(77, 26)
            Me.Button3.TabIndex = 18
            Me.Button3.Text = "Cancelar"
            '
            'txtCustomer
            '
            Me.txtCustomer.Enabled = False
            Me.txtCustomer.Location = New System.Drawing.Point(127, 68)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(430, 22)
            Me.txtCustomer.TabIndex = 62
            '
            'lblCustomerA
            '
            Me.lblCustomerA.Enabled = False
            Me.lblCustomerA.Location = New System.Drawing.Point(14, 72)
            Me.lblCustomerA.Name = "lblCustomerA"
            Me.lblCustomerA.Size = New System.Drawing.Size(58, 26)
            Me.lblCustomerA.TabIndex = 63
            Me.lblCustomerA.Text = "Cliente :"
            '
            'lblNumberInvoice
            '
            Me.lblNumberInvoice.Location = New System.Drawing.Point(10, 336)
            Me.lblNumberInvoice.Name = "lblNumberInvoice"
            Me.lblNumberInvoice.Size = New System.Drawing.Size(86, 26)
            Me.lblNumberInvoice.TabIndex = 68
            Me.lblNumberInvoice.Text = "No.Factura :"
            '
            'txtNumberInvoice
            '
            Me.txtNumberInvoice.Location = New System.Drawing.Point(103, 332)
            Me.txtNumberInvoice.Name = "txtNumberInvoice"
            Me.txtNumberInvoice.Size = New System.Drawing.Size(147, 22)
            Me.txtNumberInvoice.TabIndex = 67
            '
            'frmAfectaFacturas
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(583, 484)
            Me.Controls.Add(Me.lblNumberInvoice)
            Me.Controls.Add(Me.txtNumberInvoice)
            Me.Controls.Add(Me.txtCustomer)
            Me.Controls.Add(Me.lblCustomerA)
            Me.Controls.Add(Me.Button3)
            Me.Controls.Add(Me.Label5)
            Me.Controls.Add(Me.txtVlraplicado)
            Me.Controls.Add(Me.lblVlrAplicado)
            Me.Controls.Add(Me.txtObservation)
            Me.Controls.Add(Me.dtgrBalance)
            Me.Controls.Add(Me.btnRemoveInvoice)
            Me.Controls.Add(Me.btnSelecInvoice)
            Me.Controls.Add(Me.btnSaveNote)
            Me.Controls.Add(Me.dtGridInvoice)
            Me.Controls.Add(Me.cmbDocAfectar)
            Me.Controls.Add(Me.txtVlrPorAplicar)
            Me.Controls.Add(Me.lblPorAplicar)
            Me.Controls.Add(Me.txtVlrNota)
            Me.Controls.Add(Me.lblDocumentos)
            Me.Controls.Add(Me.lblVlrNota)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmAfectaFacturas"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Aplicación documentos"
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

        '' End Property Tkt Anulados

        Public Property TaxesTicket() As DataSet
            Get
                Return (dsTaxesTicket)
            End Get
            Set(ByVal Value As DataSet)
                dsTaxesTicket = Value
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

        Public Sub LoadDoc()
            If blnFactura Then
                cmbDocAfectar.Items.Add("Facturas")
                cmbDocAfectar.Items.Add("Depósito")
                LoadInvoicewithBalance()
            Else
                cmbDocAfectar.Items.Add("Cuentas")
            End If

        End Sub

        Private Sub frmAfectaFacturas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbSaveToolBarState(Me.Name)
            Dim Customer As Customer.clsCustomer
            txtVlrNota.Text = mintValueNote
            txtVlrPorAplicar.Text = mintValueNote
            txtCustomer.Text = mintNameCustomer
            txtCustomer.Tag = mintCustomerId
            Select Case Me.Destino
                Case 0
                    Me.cmbDocAfectar.SelectedIndex = 0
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

        Public Function LoadInvoicewithBalance()

            If Me.NoteCause = Billing.clsNote.enNoteCause.OtherNoted Then
                'Cargara facturas del cliente con Saldo y valores en Cero
                intDebit = 1
            Else
                ' Cargara solo facturas del cliente con Saldo 
                intDebit = 2
            End If
            Dim Customer As New Customer.clsCustomer
            Customer.ID = mintCustomerId
            Customer.Debit = intDebit
            Customer.UdlFileName = gstrBackOfficeUDLName
            dsInvoicewithBalance = Customer.LoadInvoicesWithBalance
            dtgrBalance.DataSource = dsInvoicewithBalance.Tables(0)
            dtgrBalance.TableStyles(0).MappingName = dsInvoicewithBalance.Tables(0).TableName
            dtgrBalance.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            dtgrBalance.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
            dsInvoice = New DataSet
            dsInvoice.Tables.Add("Invoice")
            dsInvoice.Tables(0).Columns.Add("Invoicenumber")
            dsInvoice.Tables(0).Columns.Add("BalanceValue")
            dsInvoice.Tables(0).Columns.Add("ValorAplicado")
            dsInvoice.Tables(0).Columns.Add("InvoiceId")
        End Function

        Private Sub btnSelecInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelecInvoice.Click
            Dim intValorAplicado As Decimal

            If txtVlrPorAplicar.Text = 0 Then
                MessageBox.Show("Total de la Nota ya aplicado", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                Dim intValueInvoice As Integer

                If dsInvoicewithBalance.Tables(0).Rows.Count = 0 Then
                    MessageBox.Show("No hay mas información en la lista", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    intValueInvoice = intValueInvoice + Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 1)

                    If intValueInvoice = 0 Then
                        intValorAplicado = CDec(txtVlrNota.Text)
                        txtVlraplicado.Text = CDec(txtVlrNota.Text)
                        txtVlrPorAplicar.Text = CDec(txtVlrNota.Text) - CDec(txtVlraplicado.Text)
                    Else
                        If Me.NoteCause = Billing.clsNote.enNoteCause.OtherNoted Then
                            intValorAplicado = CDec(txtVlrNota.Text)
                            txtVlrPorAplicar.Text = CDec(txtVlrNota.Text) - CDec(intValorAplicado)
                        Else
                            intValorAplicado = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 1)

                            If txtVlrPorAplicar.Text >= intValorAplicado Then
                                'intValorAplicado = intValorAplicado - txtVlrPorAplicar.Text
                                If txtVlraplicado.Text = "" Then txtVlraplicado.Text = 0
                                If Not IsNumeric(txtVlraplicado.Text) Then txtVlraplicado.Text = 0
                                txtVlraplicado.Text = CDec(txtVlraplicado.Text) + Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 1)
                                txtVlrPorAplicar.Text = CDec(txtVlrNota.Text) - CDec(txtVlraplicado.Text)
                            Else
                                intValorAplicado = CDec(txtVlrPorAplicar.Text)
                                txtVlraplicado.Text = CDec(txtVlrNota.Text)
                                txtVlrPorAplicar.Text = CDec(txtVlrNota.Text) - CDec(txtVlraplicado.Text)
                            End If
                        End If
                    End If
                    Dim drInvoice As DataRow
                    Dim actRow As Integer
                    actRow = Me.dtgrBalance.CurrentCell.RowNumber
                    drInvoice = dsInvoice.Tables(0).NewRow
                    drInvoice.Item("InvoiceNumber") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 0)
                    drInvoice.Item("BalanceValue") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 1)
                    drInvoice.Item("InvoiceId") = dsInvoicewithBalance.Tables(0).Rows(Me.dtgrBalance.CurrentCell.RowNumber).Item("InvoiceId")
                    drInvoice.Item("ValorAplicado") = intValorAplicado
                    mintValueapplied = mintValueapplied + intValorAplicado
                    dsInvoice.Tables("Invoice").Rows.Add(drInvoice)
                    dsInvoicewithBalance.Tables(0).Rows.RemoveAt(actRow)
                    dtGridInvoice.DataSource = dsInvoice.Tables(0)
                    dtGridInvoice.TableStyles(0).MappingName = dsInvoice.Tables(0).TableName
                    dtGridInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
                    dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
                    dtGridInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "ValorAplicado"
                End If
            End If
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

                Dim intValueInvoice As Decimal

                intValueInvoice = intValueInvoice + Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 2)
                If intValueInvoice >= txtVlrNota.Text Then
                    '' Revisar al realizar devolucion de un numero de factura 
                    txtVlraplicado.Text = Val(txtVlraplicado.Text) - txtVlrNota.Text
                    txtVlrPorAplicar.Text = Val(txtVlrPorAplicar.Text) + txtVlrNota.Text
                Else

                    txtVlraplicado.Text = Val(txtVlraplicado.Text) - Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 2)
                    txtVlrPorAplicar.Text = Val(txtVlrPorAplicar.Text) + Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 2)

                    ''''txtVlraplicado.Text = Val(txtVlraplicado.Text) - Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 1)
                    ''''txtVlrPorAplicar.Text = Val(txtVlrPorAplicar.Text) + Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 1)
                End If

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

        Private Sub btnSaveNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveNote.Click

            Dim result As Windows.Forms.DialogResult
            Dim otConcep As String
            Dim oNotes As New Billing.clsNote
            oNotes.InvoiceAsociate = dsInvoice.Tables(0)
            oNotes.NoteCause = mintNoteCause

            If oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNoted Then
                oNotes.NoteType = Billing.clsNote.enNoteType.Debit
            Else
                oNotes.NoteType = Billing.clsNote.enNoteType.Credit
            End If

            oNotes.Value = CDec(mintValueNote)
            oNotes.NoteDate = mDateNote
            oNotes.CoinIata = mstrCoinIata
            oNotes.ObservationNote = txtObservation.Text
            oNotes.CustomerId = mintCustomerId
            oNotes.NumberNote = "             "
            oNotes.Ticket = dtTicket
            oNotes.TaxesTicket = dsTaxesTicket
            oNotes.ThirdPartyId = intThirdParty
            oNotes.tktAnul = dsTktAnul
            oNotes.Itinerary = Itinerary
            MontoLetras = WrittenAmount(oNotes.Value)
            oNotes.Concept = mintConcepId

            If oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNotec Or oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNoted Then
                If oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNotec Then
                    otConcep = "Otras notas crédito"
                Else
                    otConcep = "Otras notas débito"
                End If
            Else
                otConcep = "Notas"
            End If

            oNotes.Settlement = mintSettlementId
            oNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            oNotes.UdlFileName = gstrBackOfficeUDLName
            ' Se valida para que 
            If Val(txtVlrPorAplicar.Text) > 0 And oNotes.NoteCause <> Billing.clsNote.enNoteCause.OtherNoted Then
                result = MessageBox.Show("El valor por aplicar tiene saldo, Se generará un Deposito al Cliente por el saldo de la Nota. Continua ?", "Aplicación de Documentos", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                If result = DialogResult.OK Then
                    oNotes.CrearDeposito = True
                    oNotes.Amount = CDec(txtVlrPorAplicar.Text)
                Else
                    Exit Sub
                End If
            Else
                If Val(txtVlrPorAplicar.Text) > 0 Then
                    MessageBox.Show("No ha seleccionado ningun documento a afectar", "Aplicación de Documentos", MessageBoxButtons.OK, MessageBoxIcon.Question)
                    Exit Sub
                End If
            End If

            If oNotes.Save(gstrUsuario) Then
                If oNotes.NoteType = Billing.clsNote.enNoteType.Credit Then
                    MessageBox.Show("Nota credito Generada, Su número de nota es : " & oNotes.NumberNote)
                    result = MessageBox.Show("Desea imprimir la Nota?", "Notas Crédito", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                    If result = DialogResult.OK Then
                        ''PrintInvoice(oNotes.Id, oNotes.Concept)
                        PrintNote(oNotes.Id, otConcep, MontoLetras)
                    End If
                Else
                    MessageBox.Show("Nota Débito Generada, su Número de Nota es : " & oNotes.NumberNote)
                    result = MessageBox.Show("Desea imprimir la Nota?", "Notas Crédito", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                    If result = DialogResult.OK Then
                        '' PrintInvoice(oNotes.Id, oNotes.Concept)
                        PrintNote(oNotes.Id, otConcep, MontoLetras)
                    End If
                End If
            Else
                MessageBox.Show(oNotes.ErrorDescription)
            End If
            Me.Hide()
            CallfrmPrincipal()
        End Sub

        Private Sub CallfrmPrincipal()
            Me.Hide()
            'Dim frmcallNotes As frmNotes
            'frmcallNotes = New frmNotes
            'frmcallNotes.Show()
        End Sub

        Private Function PrintNote(ByVal IdNote As Integer, ByVal otConcep As String, ByVal MontoLetras As String)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            'application.LocalUserAppDataPath

            Try
                Select Case otConcep
                    Case "Otras notas crédito"
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\OtherNotes.rpt")
                        rptReport.SetParameterValue("NoteId", IdNote)
                        rptReport.SetParameterValue("MontoLetras", MontoLetras)
                    Case "Otras notas débito"
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Notes\OtherNotesD.rpt")
                        rptReport.SetParameterValue("NoteId", IdNote)
                        rptReport.SetParameterValue("MontoLetras", MontoLetras)
                    Case "Notas"
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Notes\NoteRefund.rpt")
                        rptReport.SetParameterValue("NoteId", IdNote)
                        rptReport.SetParameterValue("NoteIdDetail", IdNote)
                        rptReport.SetParameterValue("MontoLetras", MontoLetras)
                End Select

                '''''If otConcep = "Otras notas crédito" Then
                '''''rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\OtherNotes.rpt")
                '''''Else
                '''''rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\NoteRefund.rpt")
                '''''End If
                '''''rptReport.SetParameterValue("NoteId", IdNote)
                '''''rptReport.SetParameterValue("NoteIdDetail", IdNote)
                '''Anterior rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\NoteRefund.rpt")
                '''Anterior rptReport.SetParameterValue("NoteId", IdNote)
                '''Anterior rptReport.SetParameterValue("NoteIdDetail", IdNote)
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = rptReport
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

        Private Sub lblVlrNota_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblVlrNota.Click

        End Sub
    End Class
End Namespace

