Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmViewDetail
        'Inherits IntegraMenuUserC.IntegraForm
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
        Friend WithEvents grbAnullation As System.Windows.Forms.GroupBox
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnAnullate As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblRCNumber As System.Windows.Forms.Label
        Friend WithEvents dtgRCInvoices As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents txtCustomerName As System.Windows.Forms.TextBox
        Friend WithEvents txtvalue As System.Windows.Forms.TextBox
        Friend WithEvents txtDate As System.Windows.Forms.TextBox
        Friend WithEvents txtRC As System.Windows.Forms.TextBox
        Friend WithEvents txtState As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents TabDetail As System.Windows.Forms.TabPage
        Friend WithEvents grdGrilla As System.Windows.Forms.DataGrid
        Friend WithEvents TabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents TabList As System.Windows.Forms.TabPage
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents btnEdit As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancel1 As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmViewDetail))
            Me.grbAnullation = New System.Windows.Forms.GroupBox()
            Me.txtState = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtRC = New System.Windows.Forms.TextBox()
            Me.txtDate = New System.Windows.Forms.TextBox()
            Me.txtvalue = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtCustomerName = New System.Windows.Forms.TextBox()
            Me.lblRCNumber = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.btnAnullate = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.dtgRCInvoices = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.TabListDetail = New System.Windows.Forms.TabControl()
            Me.TabList = New System.Windows.Forms.TabPage()
            Me.btnCancel1 = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.btnEdit = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.grdGrilla = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.TabDetail = New System.Windows.Forms.TabPage()
            Me.grbAnullation.SuspendLayout()
            CType(Me.dtgRCInvoices, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabListDetail.SuspendLayout()
            Me.TabList.SuspendLayout()
            CType(Me.grdGrilla, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabDetail.SuspendLayout()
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
            'grbAnullation
            '
            Me.grbAnullation.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grbAnullation.Controls.Add(Me.txtState)
            Me.grbAnullation.Controls.Add(Me.Label4)
            Me.grbAnullation.Controls.Add(Me.txtRC)
            Me.grbAnullation.Controls.Add(Me.txtDate)
            Me.grbAnullation.Controls.Add(Me.txtvalue)
            Me.grbAnullation.Controls.Add(Me.Label3)
            Me.grbAnullation.Controls.Add(Me.txtCustomerName)
            Me.grbAnullation.Controls.Add(Me.lblRCNumber)
            Me.grbAnullation.Controls.Add(Me.Label2)
            Me.grbAnullation.Controls.Add(Me.Label1)
            Me.grbAnullation.Location = New System.Drawing.Point(8, 8)
            Me.grbAnullation.Name = "grbAnullation"
            Me.grbAnullation.Size = New System.Drawing.Size(479, 145)
            Me.grbAnullation.TabIndex = 0
            Me.grbAnullation.TabStop = False
            '
            'txtState
            '
            Me.txtState.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtState.Enabled = False
            Me.txtState.Location = New System.Drawing.Point(64, 118)
            Me.txtState.Name = "txtState"
            Me.txtState.Size = New System.Drawing.Size(167, 20)
            Me.txtState.TabIndex = 11
            '
            'Label4
            '
            Me.Label4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(15, 121)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(43, 13)
            Me.Label4.TabIndex = 10
            Me.Label4.Text = "Estado:"
            '
            'txtRC
            '
            Me.txtRC.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtRC.Enabled = False
            Me.txtRC.Location = New System.Drawing.Point(64, 92)
            Me.txtRC.Name = "txtRC"
            Me.txtRC.Size = New System.Drawing.Size(167, 20)
            Me.txtRC.TabIndex = 9
            '
            'txtDate
            '
            Me.txtDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtDate.Enabled = False
            Me.txtDate.Location = New System.Drawing.Point(64, 66)
            Me.txtDate.Name = "txtDate"
            Me.txtDate.Size = New System.Drawing.Size(167, 20)
            Me.txtDate.TabIndex = 8
            '
            'txtvalue
            '
            Me.txtvalue.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtvalue.Enabled = False
            Me.txtvalue.Location = New System.Drawing.Point(64, 40)
            Me.txtvalue.Name = "txtvalue"
            Me.txtvalue.Size = New System.Drawing.Size(167, 20)
            Me.txtvalue.TabIndex = 7
            '
            'Label3
            '
            Me.Label3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(15, 95)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(44, 13)
            Me.Label3.TabIndex = 6
            Me.Label3.Text = "Recibo:"
            '
            'txtCustomerName
            '
            Me.txtCustomerName.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtCustomerName.Enabled = False
            Me.txtCustomerName.Location = New System.Drawing.Point(64, 14)
            Me.txtCustomerName.Name = "txtCustomerName"
            Me.txtCustomerName.Size = New System.Drawing.Size(319, 20)
            Me.txtCustomerName.TabIndex = 3
            '
            'lblRCNumber
            '
            Me.lblRCNumber.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblRCNumber.AutoSize = True
            Me.lblRCNumber.Location = New System.Drawing.Point(15, 16)
            Me.lblRCNumber.Name = "lblRCNumber"
            Me.lblRCNumber.Size = New System.Drawing.Size(42, 13)
            Me.lblRCNumber.TabIndex = 2
            Me.lblRCNumber.Text = "Cliente:"
            '
            'Label2
            '
            Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(15, 69)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(40, 13)
            Me.Label2.TabIndex = 5
            Me.Label2.Text = "Fecha:"
            '
            'Label1
            '
            Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(15, 43)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(34, 13)
            Me.Label1.TabIndex = 4
            Me.Label1.Text = "Valor:"
            '
            'btnCancel
            '
            Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnCancel.Location = New System.Drawing.Point(412, 417)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(75, 23)
            Me.btnCancel.TabIndex = 1
            Me.btnCancel.Text = "Cancelar"
            '
            'btnAnullate
            '
            Me.btnAnullate.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnAnullate.Location = New System.Drawing.Point(334, 417)
            Me.btnAnullate.Name = "btnAnullate"
            Me.btnAnullate.Size = New System.Drawing.Size(75, 23)
            Me.btnAnullate.TabIndex = 2
            Me.btnAnullate.Text = "Anular"
            Me.btnAnullate.Visible = False
            '
            'dtgRCInvoices
            '
            Me.dtgRCInvoices.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.dtgRCInvoices.CaptionText = "Facturas Afectadas "
            Me.dtgRCInvoices.DataMember = ""
            Me.dtgRCInvoices.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgRCInvoices.Location = New System.Drawing.Point(8, 159)
            Me.dtgRCInvoices.Name = "dtgRCInvoices"
            Me.dtgRCInvoices.ReadOnly = True
            Me.dtgRCInvoices.Size = New System.Drawing.Size(479, 252)
            Me.dtgRCInvoices.TabIndex = 3
            Me.dtgRCInvoices.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtgRCInvoices
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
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
            Me.DataGridTextBoxColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn2.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Valor Cancelado"
            Me.DataGridTextBoxColumn2.Width = 140
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Moneda"
            Me.DataGridTextBoxColumn3.Width = 60
            '
            'TabListDetail
            '
            Me.TabListDetail.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.TabListDetail.Controls.Add(Me.TabList)
            Me.TabListDetail.Controls.Add(Me.TabDetail)
            Me.TabListDetail.Location = New System.Drawing.Point(3, 53)
            Me.TabListDetail.Name = "TabListDetail"
            Me.TabListDetail.SelectedIndex = 0
            Me.TabListDetail.Size = New System.Drawing.Size(503, 473)
            Me.TabListDetail.TabIndex = 4
            '
            'TabList
            '
            Me.TabList.Controls.Add(Me.btnCancel1)
            Me.TabList.Controls.Add(Me.btnEdit)
            Me.TabList.Controls.Add(Me.grdGrilla)
            Me.TabList.Location = New System.Drawing.Point(4, 22)
            Me.TabList.Name = "TabList"
            Me.TabList.Size = New System.Drawing.Size(495, 447)
            Me.TabList.TabIndex = 0
            Me.TabList.Text = "Lista"
            '
            'btnCancel1
            '
            Me.btnCancel1.Location = New System.Drawing.Point(391, 418)
            Me.btnCancel1.Name = "btnCancel1"
            Me.btnCancel1.Size = New System.Drawing.Size(96, 23)
            Me.btnCancel1.TabIndex = 3
            Me.btnCancel1.Text = "Cancelar"
            '
            'btnEdit
            '
            Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnEdit.Location = New System.Drawing.Point(281, 417)
            Me.btnEdit.Name = "btnEdit"
            Me.btnEdit.Size = New System.Drawing.Size(104, 23)
            Me.btnEdit.TabIndex = 2
            Me.btnEdit.Text = "Detalle "
            '
            'grdGrilla
            '
            Me.grdGrilla.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdGrilla.CaptionText = "Movimientos de Deposito"
            Me.grdGrilla.DataMember = ""
            Me.grdGrilla.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdGrilla.Location = New System.Drawing.Point(3, 3)
            Me.grdGrilla.Name = "grdGrilla"
            Me.grdGrilla.Size = New System.Drawing.Size(489, 408)
            Me.grdGrilla.TabIndex = 1
            Me.grdGrilla.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdGrilla
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "ID"
            Me.DataGridTextBoxColumn4.Width = 0
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn5.Width = 65
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Recibo"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "DocumentoAfectado"
            Me.DataGridTextBoxColumn7.Width = 0
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Débito"
            Me.DataGridTextBoxColumn8.Width = 120
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Crédito"
            Me.DataGridTextBoxColumn9.Width = 120
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "MovementID"
            Me.DataGridTextBoxColumn10.Width = 0
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Estado"
            Me.DataGridTextBoxColumn11.Width = 120
            '
            'TabDetail
            '
            Me.TabDetail.Controls.Add(Me.grbAnullation)
            Me.TabDetail.Controls.Add(Me.dtgRCInvoices)
            Me.TabDetail.Controls.Add(Me.btnAnullate)
            Me.TabDetail.Controls.Add(Me.btnCancel)
            Me.TabDetail.Location = New System.Drawing.Point(4, 22)
            Me.TabDetail.Name = "TabDetail"
            Me.TabDetail.Size = New System.Drawing.Size(495, 447)
            Me.TabDetail.TabIndex = 1
            Me.TabDetail.Text = "Detalle"
            '
            'frmViewDetail
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(506, 528)
            Me.Controls.Add(Me.TabListDetail)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmViewDetail"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Movimientos de Deposito"
            Me.Controls.SetChildIndex(Me.TabListDetail, 0)
            Me.grbAnullation.ResumeLayout(False)
            Me.grbAnullation.PerformLayout()
            CType(Me.dtgRCInvoices, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabListDetail.ResumeLayout(False)
            Me.TabList.ResumeLayout(False)
            CType(Me.grdGrilla, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabDetail.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "VARIABLES"
        Private mstrMovSign As String
        Private mstrCustomerName As String
        Private mintDocumentNumber As Integer
        Private mintInvoiceID As Integer
        Private mintInvoiceNumber As Integer
        Private mintRowCount As Integer
        Private mintDepositID As Integer
        Private mintDepositStateID As Integer = 3
        Private mdsRCInvoices As New DataSet
        Private mintDepositMOvementID As Integer
#End Region

#Region "PROPERTIES"
        Public Property CustomerName() As String
            Get
                Return mstrCustomerName
            End Get
            Set(ByVal Value As String)
                mstrCustomerName = Value
            End Set
        End Property

        Public Property DocumentNumber() As Integer
            Get
                Return mintDocumentNumber
            End Get
            Set(ByVal Value As Integer)
                mintDocumentNumber = Value
            End Set
        End Property

        Public Property DepositID() As Integer
            Get
                Return mintDepositID
            End Get
            Set(ByVal Value As Integer)
                mintDepositID = Value
            End Set
        End Property

        Public Property InvoiceID() As Integer
            Get
                Return mintInvoiceID
            End Get
            Set(ByVal Value As Integer)
                mintInvoiceID = Value
            End Set
        End Property

        Public Property InvoiceNumber() As Integer
            Get
                Return mintInvoiceNumber
            End Get
            Set(ByVal Value As Integer)
                mintInvoiceNumber = Value
            End Set
        End Property

#End Region


#Region "TOOLBAR"
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdGrilla)

                Case 1 'Anterior
                    Call gPrevItem(Me.grdGrilla)

                Case 2 'Siguiente
                    Call gNextItem(Me.grdGrilla, mintRowCount)

                Case 3 'Ultimo
                    Call gLastItem(Me.grdGrilla, mintRowCount)

                Case 4 'Buscar 
                    'Call Search()
                    'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

                    'gTlbSaveToolBarState(Me.Name)
                Case 5 'Nuevo
                    'Call NewItem()
                    'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    'gTlbSaveToolBarState(Me.Name)

                    'mblnAplica = False
                Case 6 'Editar
                    Call EditItem()
                    Me.TabListDetail.SelectedTab = Me.TabDetail
                Case 7 'Grabar
                    'Call SaveItem()
                Case 8 'Deshacer
                    Me.TabListDetail.SelectedTab = Me.TabList
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    gTlbSaveToolBarState(Me.Name)
                    ' mblnValidate = False
                Case 9 'Delete
                    ' Call DeleteItem()
                Case 10 'Salir
                    ' CloseForm()
            End Select
        End Sub
#End Region

        Private Sub frmAnularRC_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.TabListDetail.SelectedTab = Me.TabList
            ListGrilla()
        End Sub


        Private Sub EditItem()
            If IsNothing(grdGrilla.DataSource) = False Then

                mintDepositMOvementID = CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 6), Integer)

                If LoadDepositApplication(mintDepositMOvementID) = False Then
                    Exit Sub
                Else
                    Me.TabListDetail.SelectedTab = Me.TabDetail
                End If

                If LoadInvoicesOfRC(mintDepositMOvementID) = True Then
                    MsgBox("¡El cliente no tiene facturas pagadas con depositos de pago!")
                End If
            End If
        End Sub

        Private Sub ListGrilla()
            Dim dsDataSet As DataSet
            Dim objSearch As New Treasury.Treasury.clsDeposits
            Try
                objSearch.UdlFileName = gstrBackOfficeUDLName

                objSearch.ID = 2
                objSearch.TravelAgencyBranchID = gintTravelAgencyBranchID
                objSearch.AccountingDocumentID = 4
                objSearch.DocumentNumber = mintDocumentNumber

                objSearch.InitialDate = DateAdd(DateInterval.Day, -1, Date.Now)
                objSearch.FinalDate = DateAdd(DateInterval.Day, 1, Date.Now)

                objSearch.elID = mintDepositID

                dsDataSet = objSearch.SearchDepositMovements()

                If IsNothing(dsDataSet) = False Then
                    If dsDataSet.Tables(0).Rows.Count > 0 Then
                        Try
                            StylesDeposits(dsDataSet)
                        Catch ex As Exception
                            MsgBox(ex.ToString)
                        End Try
                    End If
                End If

            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try

            dsDataSet = Nothing
        End Sub

        'Private Function ListGrilla()
        '  Dim objDeposits As New Treasury.clsDeposits
        '  Dim dsDataSet As New DataSet
        '  If mintThirdpartyID > 0 Then
        '    Try
        '      objDeposits.UdlFileName = gstrBackOfficeUDLName
        '      objDeposits.ThirdPartyID = mintThirdpartyID
        '      objDeposits.TravelAgencyBranchID = gintTravelAgencyBranchID
        '      dsDataSet = objDeposits.ListRCDepositBalance

        '      mintRowCount = dsDataSet.Tables(0).Rows.Count

        '      StylesDeposits(dsDataSet)

        '    Catch ex As Exception
        '      MessageBox.Show(ex.Message, Me.Text)
        '    Finally
        '      objDeposits = Nothing
        '    End Try
        '  End If
        'End Function

        Private Function StylesDeposits(ByVal dsDataSetDeposits As DataSet)
            Me.grdGrilla.Refresh()

            mintRowCount = dsDataSetDeposits.Tables(0).Rows.Count - 1
            Me.grdGrilla.DataSource = dsDataSetDeposits.Tables(0)
            Me.grdGrilla.TableStyles(0).MappingName = dsDataSetDeposits.Tables(0).TableName
            Me.grdGrilla.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(1).MappingName = "Date"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(2).MappingName = "DocumentNumber"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(3).MappingName = "AfectedDocumentNumber"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(4).MappingName = "Credit"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(5).MappingName = "Debit"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(6).MappingName = "MovementID"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(7).MappingName = "State"
        End Function


        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            Me.Close()
        End Sub

        Private Sub btnAnullate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAnullate.Click
            If MsgBox("¡Desea anular la aplicación del deposito?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                If RTrim(LTrim(Me.mstrMovSign)) = "+" Then
                    MsgBox("¡No puede anular un credito, debe anular el deposito!")
                Else
                    SaveAnulation(mintDepositMOvementID)
                End If

            Else
                MsgBox("¡Ha cancelado la anulación!")
            End If

            Me.Close()
        End Sub

        Private Function LoadDepositApplication(ByVal mintDepositMovement As Integer) As Boolean
            Dim objTreasury As New Treasury.Treasury.clsDeposits

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.ID = mintDepositMovement
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID

                With objTreasury
                    If .LoadDepositApplication() = True Then
                        Me.txtCustomerName.Text = .ThirdPartyName
                        Me.txtvalue.Text = .Value
                        Me.txtRC.Text = .DocumentNumber
                        Me.txtDate.Text = .DepositDate

                        mintDepositStateID = .DocumentStateID

                        If mintDepositStateID = 2 Then
                            Me.txtState.Text = "Anulado"
                        End If

                        If mintDepositStateID = 1 Then
                            Me.txtState.Text = "Activo"
                        End If


                        mstrMovSign = .MovSign

                        Return True
                    End If


                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
                Return False
                Exit Function
            Finally
                objTreasury = Nothing
            End Try

            Return True
        End Function

        Private Function LoadInvoicesOfRC(ByVal intDepositMovementID As Integer)
            Dim objTreasury As New Treasury.Treasury.clsDeposits

            Me.dtgRCInvoices.Enabled = False

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.ID = intDepositMovementID
                mdsRCInvoices = objTreasury.ListDepositApplMovementToAnnulate

                If IsNothing(mdsRCInvoices) = False Then
                    If mdsRCInvoices.Tables(0).Rows.Count > 0 Then
                        Me.dtgRCInvoices.Enabled = True
                        Me.dtgRCInvoices.DataSource = mdsRCInvoices.Tables(0)
                        Styles(mdsRCInvoices)
                    End If
                Else
                    mdsRCInvoices = Nothing
                End If

            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function Styles(ByVal dsDataset As DataSet)
            Try
                Me.dtgRCInvoices.DataSource = dsDataset.Tables(0)
                Me.dtgRCInvoices.Refresh()
                mintRowCount = dsDataset.Tables(0).Rows.Count - 1
                Me.dtgRCInvoices.TableStyles(0).MappingName = dsDataset.Tables(0).TableName
                Me.dtgRCInvoices.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
                Me.dtgRCInvoices.TableStyles(0).GridColumnStyles(1).MappingName = "Value"
                Me.dtgRCInvoices.TableStyles(0).GridColumnStyles(2).MappingName = "CoinIATACode"

            Catch ex As Exception
                MsgBox(ex.ToString)
            End Try
        End Function

        Private Function SaveAnulation(ByVal mintDepositMOvementID As Integer) As Boolean
            Dim blnSave As Boolean = False

            If mintDepositStateID = 2 Then
                MsgBox("¡El documento ya se encuentra anulado!")
                Me.TabListDetail.SelectedTab = Me.TabList
            Else
                Dim objTreasury As New Treasury.Treasury.clsDeposits

                Try
                    objTreasury.UdlFileName = gstrBackOfficeUDLName
                    objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                    objTreasury.ID = mintDepositMOvementID
                    If objTreasury.SaveAnullDepositApplication("mgstrUsuario") = True Then
                        Return True
                    End If

                Catch ex As Exception
                    MsgBox(ex.Message)
                    Return False
                Finally
                    objTreasury = Nothing
                    mdsRCInvoices = Nothing
                End Try
            End If
        End Function

        Private Sub Label3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label3.Click

        End Sub

        Private Sub dtgRCInvoices_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles dtgRCInvoices.Navigate

        End Sub

        Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
            Call EditItem()
        End Sub

        Private Sub btnCancel1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel1.Click
            Me.Close()
        End Sub
    End Class
End Namespace

