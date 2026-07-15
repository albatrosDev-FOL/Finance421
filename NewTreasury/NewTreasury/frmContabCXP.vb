Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace NewTreasury
    Public Class frmContabCXP
        Inherits IntegraMenuUserC.IntegraForm

#Region " Windows Form Designer generated code "

        Public Sub New()
            MyBase.New()

            'This call is required by the Windows Form Designer.
            InitializeComponent()
            'por defecto obligar debito es falso
            Me.blnObligarDebito = False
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
        Friend WithEvents tabSelectListDetail As System.Windows.Forms.TabControl
        Friend WithEvents tabDetalle As System.Windows.Forms.TabPage
        Friend WithEvents grbTotal As System.Windows.Forms.GroupBox
        Friend WithEvents txtDiferencia As System.Windows.Forms.TextBox
        Friend WithEvents txtTotalCredito As System.Windows.Forms.TextBox
        Friend WithEvents txtTotalDebito As System.Windows.Forms.TextBox
        Friend WithEvents Label16 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label17 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label18 As IntegraMenuUserC.uscLabel
        Friend WithEvents grbButton As System.Windows.Forms.GroupBox
        Friend WithEvents cmdSave As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdModify As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDelete As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAdd As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grdMovDocument As System.Windows.Forms.DataGrid
        Friend WithEvents grbDetalle As System.Windows.Forms.GroupBox
        Friend WithEvents lblSucursal As IntegraMenuUserC.uscLabel
        Friend WithEvents Label19 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtPorcentaje As System.Windows.Forms.TextBox
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdAcceptDCC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboCostCenter As System.Windows.Forms.ComboBox
        Friend WithEvents lblAccountName As IntegraMenuUserC.uscLabel
        Friend WithEvents cboDistributionCost As System.Windows.Forms.ComboBox
        Friend WithEvents chkCost As System.Windows.Forms.CheckBox
        Friend WithEvents txtDetail As System.Windows.Forms.TextBox
        Friend WithEvents Label15 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtBase As System.Windows.Forms.TextBox
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents Label14 As System.Windows.Forms.Label
        Friend WithEvents Label13 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblThird As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdFindThird As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label12 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtThirdParty As System.Windows.Forms.TextBox
        Friend WithEvents Label11 As IntegraMenuUserC.uscLabel
        Friend WithEvents optCredito As System.Windows.Forms.RadioButton
        Friend WithEvents optDebito As System.Windows.Forms.RadioButton
        Friend WithEvents cmdFindAccount As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAuxiliar As System.Windows.Forms.TextBox
        Friend WithEvents txtSub As System.Windows.Forms.TextBox
        Friend WithEvents txtGreater As System.Windows.Forms.TextBox
        Friend WithEvents txtGoup As System.Windows.Forms.TextBox
        Friend WithEvents txtClass As System.Windows.Forms.TextBox
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdSalir As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.tabSelectListDetail = New System.Windows.Forms.TabControl()
            Me.tabDetalle = New System.Windows.Forms.TabPage()
            Me.cmdSalir = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbTotal = New System.Windows.Forms.GroupBox()
            Me.txtDiferencia = New System.Windows.Forms.TextBox()
            Me.txtTotalCredito = New System.Windows.Forms.TextBox()
            Me.txtTotalDebito = New System.Windows.Forms.TextBox()
            Me.Label16 = New IntegraMenuUserC.uscLabel()
            Me.Label17 = New IntegraMenuUserC.uscLabel()
            Me.Label18 = New IntegraMenuUserC.uscLabel()
            Me.grbButton = New System.Windows.Forms.GroupBox()
            Me.cmdSave = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdModify = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdDelete = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdAdd = New IntegraMenuUserC.uscIntegraBoton()
            Me.grdMovDocument = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.grbDetalle = New System.Windows.Forms.GroupBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.lblSucursal = New IntegraMenuUserC.uscLabel()
            Me.Label19 = New IntegraMenuUserC.uscLabel()
            Me.txtPorcentaje = New System.Windows.Forms.TextBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.cmdAcceptDCC = New IntegraMenuUserC.uscIntegraBoton()
            Me.cboCostCenter = New System.Windows.Forms.ComboBox()
            Me.lblAccountName = New IntegraMenuUserC.uscLabel()
            Me.cboDistributionCost = New System.Windows.Forms.ComboBox()
            Me.chkCost = New System.Windows.Forms.CheckBox()
            Me.txtDetail = New System.Windows.Forms.TextBox()
            Me.Label15 = New IntegraMenuUserC.uscLabel()
            Me.txtBase = New System.Windows.Forms.TextBox()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.Label13 = New IntegraMenuUserC.uscLabel()
            Me.lblThird = New IntegraMenuUserC.uscLabel()
            Me.cmdFindThird = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label12 = New IntegraMenuUserC.uscLabel()
            Me.txtThirdParty = New System.Windows.Forms.TextBox()
            Me.Label11 = New IntegraMenuUserC.uscLabel()
            Me.optCredito = New System.Windows.Forms.RadioButton()
            Me.optDebito = New System.Windows.Forms.RadioButton()
            Me.cmdFindAccount = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtAuxiliar = New System.Windows.Forms.TextBox()
            Me.txtSub = New System.Windows.Forms.TextBox()
            Me.txtGreater = New System.Windows.Forms.TextBox()
            Me.txtGoup = New System.Windows.Forms.TextBox()
            Me.txtClass = New System.Windows.Forms.TextBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.tabSelectListDetail.SuspendLayout()
            Me.tabDetalle.SuspendLayout()
            Me.grbTotal.SuspendLayout()
            Me.grbButton.SuspendLayout()
            CType(Me.grdMovDocument, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grbDetalle.SuspendLayout()
            Me.SuspendLayout()
            '
            'tabSelectListDetail
            '
            Me.tabSelectListDetail.Controls.Add(Me.tabDetalle)
            Me.tabSelectListDetail.Location = New System.Drawing.Point(1, -20)
            Me.tabSelectListDetail.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.tabSelectListDetail.Name = "tabSelectListDetail"
            Me.tabSelectListDetail.SelectedIndex = 0
            Me.tabSelectListDetail.Size = New System.Drawing.Size(614, 443)
            Me.tabSelectListDetail.TabIndex = 0
            '
            'tabDetalle
            '
            Me.tabDetalle.Controls.Add(Me.cmdSalir)
            Me.tabDetalle.Controls.Add(Me.grbTotal)
            Me.tabDetalle.Controls.Add(Me.grbButton)
            Me.tabDetalle.Controls.Add(Me.grdMovDocument)
            Me.tabDetalle.Controls.Add(Me.grbDetalle)
            Me.tabDetalle.Location = New System.Drawing.Point(4, 22)
            Me.tabDetalle.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.tabDetalle.Name = "tabDetalle"
            Me.tabDetalle.Size = New System.Drawing.Size(606, 417)
            Me.tabDetalle.TabIndex = 3
            '
            'cmdSalir
            '
            Me.cmdSalir.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.cmdSalir.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdSalir.Location = New System.Drawing.Point(517, 141)
            Me.cmdSalir.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdSalir.Name = "cmdSalir"
            Me.cmdSalir.Size = New System.Drawing.Size(68, 22)
            Me.cmdSalir.TabIndex = 16
            Me.cmdSalir.Text = "Salir"
            '
            'grbTotal
            '
            Me.grbTotal.Controls.Add(Me.txtDiferencia)
            Me.grbTotal.Controls.Add(Me.txtTotalCredito)
            Me.grbTotal.Controls.Add(Me.txtTotalDebito)
            Me.grbTotal.Controls.Add(Me.Label16)
            Me.grbTotal.Controls.Add(Me.Label17)
            Me.grbTotal.Controls.Add(Me.Label18)
            Me.grbTotal.Location = New System.Drawing.Point(4, 340)
            Me.grbTotal.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grbTotal.Name = "grbTotal"
            Me.grbTotal.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grbTotal.Size = New System.Drawing.Size(544, 37)
            Me.grbTotal.TabIndex = 3
            Me.grbTotal.TabStop = False
            '
            'txtDiferencia
            '
            Me.txtDiferencia.Enabled = False
            Me.txtDiferencia.Location = New System.Drawing.Point(450, 11)
            Me.txtDiferencia.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtDiferencia.Name = "txtDiferencia"
            Me.txtDiferencia.Size = New System.Drawing.Size(91, 20)
            Me.txtDiferencia.TabIndex = 17
            '
            'txtTotalCredito
            '
            Me.txtTotalCredito.Enabled = False
            Me.txtTotalCredito.Location = New System.Drawing.Point(232, 11)
            Me.txtTotalCredito.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtTotalCredito.Name = "txtTotalCredito"
            Me.txtTotalCredito.Size = New System.Drawing.Size(91, 20)
            Me.txtTotalCredito.TabIndex = 16
            '
            'txtTotalDebito
            '
            Me.txtTotalDebito.Enabled = False
            Me.txtTotalDebito.Location = New System.Drawing.Point(53, 11)
            Me.txtTotalDebito.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtTotalDebito.Name = "txtTotalDebito"
            Me.txtTotalDebito.Size = New System.Drawing.Size(91, 20)
            Me.txtTotalDebito.TabIndex = 15
            '
            'Label16
            '
            Me.Label16.AutoSize = True
            Me.Label16.Location = New System.Drawing.Point(14, 13)
            Me.Label16.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label16.Name = "Label16"
            Me.Label16.Size = New System.Drawing.Size(37, 13)
            Me.Label16.TabIndex = 12
            Me.Label16.Text = "Pagos"
            '
            'Label17
            '
            Me.Label17.AutoSize = True
            Me.Label17.Location = New System.Drawing.Point(170, 13)
            Me.Label17.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label17.Name = "Label17"
            Me.Label17.Size = New System.Drawing.Size(61, 13)
            Me.Label17.TabIndex = 13
            Me.Label17.Text = "Movimiento"
            '
            'Label18
            '
            Me.Label18.AutoSize = True
            Me.Label18.Location = New System.Drawing.Point(370, 11)
            Me.Label18.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label18.Name = "Label18"
            Me.Label18.Size = New System.Drawing.Size(55, 13)
            Me.Label18.TabIndex = 14
            Me.Label18.Text = "Diferencia"
            '
            'grbButton
            '
            Me.grbButton.Controls.Add(Me.cmdSave)
            Me.grbButton.Controls.Add(Me.cmdModify)
            Me.grbButton.Controls.Add(Me.cmdDelete)
            Me.grbButton.Controls.Add(Me.cmdAdd)
            Me.grbButton.Location = New System.Drawing.Point(502, 9)
            Me.grbButton.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grbButton.Name = "grbButton"
            Me.grbButton.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grbButton.Size = New System.Drawing.Size(94, 128)
            Me.grbButton.TabIndex = 1
            Me.grbButton.TabStop = False
            '
            'cmdSave
            '
            Me.cmdSave.Enabled = False
            Me.cmdSave.Location = New System.Drawing.Point(14, 71)
            Me.cmdSave.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdSave.Name = "cmdSave"
            Me.cmdSave.Size = New System.Drawing.Size(68, 21)
            Me.cmdSave.TabIndex = 22
            Me.cmdSave.Text = "Guardar"
            '
            'cmdModify
            '
            Me.cmdModify.Location = New System.Drawing.Point(14, 42)
            Me.cmdModify.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdModify.Name = "cmdModify"
            Me.cmdModify.Size = New System.Drawing.Size(68, 21)
            Me.cmdModify.TabIndex = 21
            Me.cmdModify.Text = "Modificar"
            '
            'cmdDelete
            '
            Me.cmdDelete.Location = New System.Drawing.Point(14, 98)
            Me.cmdDelete.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdDelete.Name = "cmdDelete"
            Me.cmdDelete.Size = New System.Drawing.Size(68, 22)
            Me.cmdDelete.TabIndex = 23
            Me.cmdDelete.Text = "Eliminar"
            '
            'cmdAdd
            '
            Me.cmdAdd.Location = New System.Drawing.Point(14, 15)
            Me.cmdAdd.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdAdd.Name = "cmdAdd"
            Me.cmdAdd.Size = New System.Drawing.Size(68, 22)
            Me.cmdAdd.TabIndex = 20
            Me.cmdAdd.Text = "Adicionar"
            '
            'grdMovDocument
            '
            Me.grdMovDocument.DataMember = ""
            Me.grdMovDocument.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdMovDocument.Location = New System.Drawing.Point(4, 214)
            Me.grdMovDocument.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grdMovDocument.Name = "grdMovDocument"
            Me.grdMovDocument.ReadOnly = True
            Me.grdMovDocument.Size = New System.Drawing.Size(592, 120)
            Me.grdMovDocument.TabIndex = 2
            Me.grdMovDocument.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            Me.grdMovDocument.TabStop = False
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdMovDocument
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = "dd/MM/yyyy"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Fecha "
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "C"
            Me.DataGridTextBoxColumn3.Width = 20
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "u"
            Me.DataGridTextBoxColumn4.Width = 20
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "en"
            Me.DataGridTextBoxColumn5.Width = 25
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "ta"
            Me.DataGridTextBoxColumn6.Width = 25
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.Width = 40
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Mov"
            Me.DataGridTextBoxColumn8.Width = 20
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn9.Format = " ###,###,###.00"
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Valor"
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn10.Format = " ###,###,###.00"
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Base"
            Me.DataGridTextBoxColumn10.Width = 75
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Detalle "
            Me.DataGridTextBoxColumn11.Width = 200
            '
            'grbDetalle
            '
            Me.grbDetalle.Controls.Add(Me.Label1)
            Me.grbDetalle.Controls.Add(Me.lblSucursal)
            Me.grbDetalle.Controls.Add(Me.Label19)
            Me.grbDetalle.Controls.Add(Me.txtPorcentaje)
            Me.grbDetalle.Controls.Add(Me.Label6)
            Me.grbDetalle.Controls.Add(Me.cmdAcceptDCC)
            Me.grbDetalle.Controls.Add(Me.cboCostCenter)
            Me.grbDetalle.Controls.Add(Me.lblAccountName)
            Me.grbDetalle.Controls.Add(Me.cboDistributionCost)
            Me.grbDetalle.Controls.Add(Me.chkCost)
            Me.grbDetalle.Controls.Add(Me.txtDetail)
            Me.grbDetalle.Controls.Add(Me.Label15)
            Me.grbDetalle.Controls.Add(Me.txtBase)
            Me.grbDetalle.Controls.Add(Me.txtValue)
            Me.grbDetalle.Controls.Add(Me.Label13)
            Me.grbDetalle.Controls.Add(Me.lblThird)
            Me.grbDetalle.Controls.Add(Me.cmdFindThird)
            Me.grbDetalle.Controls.Add(Me.Label12)
            Me.grbDetalle.Controls.Add(Me.txtThirdParty)
            Me.grbDetalle.Controls.Add(Me.Label11)
            Me.grbDetalle.Controls.Add(Me.optCredito)
            Me.grbDetalle.Controls.Add(Me.optDebito)
            Me.grbDetalle.Controls.Add(Me.cmdFindAccount)
            Me.grbDetalle.Controls.Add(Me.txtAuxiliar)
            Me.grbDetalle.Controls.Add(Me.txtSub)
            Me.grbDetalle.Controls.Add(Me.txtGreater)
            Me.grbDetalle.Controls.Add(Me.txtGoup)
            Me.grbDetalle.Controls.Add(Me.txtClass)
            Me.grbDetalle.Controls.Add(Me.Label8)
            Me.grbDetalle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.grbDetalle.Location = New System.Drawing.Point(4, 2)
            Me.grbDetalle.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grbDetalle.Name = "grbDetalle"
            Me.grbDetalle.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grbDetalle.Size = New System.Drawing.Size(486, 207)
            Me.grbDetalle.TabIndex = 0
            Me.grbDetalle.TabStop = False
            Me.grbDetalle.Text = "Detalle"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(14, 136)
            Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(31, 13)
            Me.Label1.TabIndex = 30
            Me.Label1.Text = "Base"
            '
            'lblSucursal
            '
            Me.lblSucursal.AutoSize = True
            Me.lblSucursal.Location = New System.Drawing.Point(322, 113)
            Me.lblSucursal.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblSucursal.Name = "lblSucursal"
            Me.lblSucursal.Size = New System.Drawing.Size(0, 13)
            Me.lblSucursal.TabIndex = 29
            '
            'Label19
            '
            Me.Label19.AutoSize = True
            Me.Label19.Location = New System.Drawing.Point(331, 113)
            Me.Label19.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label19.Name = "Label19"
            Me.Label19.Size = New System.Drawing.Size(0, 13)
            Me.Label19.TabIndex = 28
            '
            'txtPorcentaje
            '
            Me.txtPorcentaje.Enabled = False
            Me.txtPorcentaje.Location = New System.Drawing.Point(207, 136)
            Me.txtPorcentaje.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtPorcentaje.Name = "txtPorcentaje"
            Me.txtPorcentaje.Size = New System.Drawing.Size(37, 20)
            Me.txtPorcentaje.TabIndex = 14
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(191, 138)
            Me.Label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(15, 13)
            Me.Label6.TabIndex = 27
            Me.Label6.Text = "%"
            '
            'cmdAcceptDCC
            '
            Me.cmdAcceptDCC.Enabled = False
            Me.cmdAcceptDCC.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdAcceptDCC.Location = New System.Drawing.Point(407, 184)
            Me.cmdAcceptDCC.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdAcceptDCC.Name = "cmdAcceptDCC"
            Me.cmdAcceptDCC.Size = New System.Drawing.Size(22, 21)
            Me.cmdAcceptDCC.TabIndex = 19
            Me.cmdAcceptDCC.Text = "A"
            '
            'cboCostCenter
            '
            Me.cboCostCenter.DropDownWidth = 300
            Me.cboCostCenter.Enabled = False
            Me.cboCostCenter.Location = New System.Drawing.Point(114, 110)
            Me.cboCostCenter.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cboCostCenter.Name = "cboCostCenter"
            Me.cboCostCenter.Size = New System.Drawing.Size(212, 21)
            Me.cboCostCenter.TabIndex = 11
            '
            'lblAccountName
            '
            Me.lblAccountName.AutoSize = True
            Me.lblAccountName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAccountName.Location = New System.Drawing.Point(15, 43)
            Me.lblAccountName.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblAccountName.Name = "lblAccountName"
            Me.lblAccountName.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName.TabIndex = 26
            '
            'cboDistributionCost
            '
            Me.cboDistributionCost.DropDownWidth = 300
            Me.cboDistributionCost.Enabled = False
            Me.cboDistributionCost.Location = New System.Drawing.Point(164, 184)
            Me.cboDistributionCost.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cboDistributionCost.Name = "cboDistributionCost"
            Me.cboDistributionCost.Size = New System.Drawing.Size(239, 21)
            Me.cboDistributionCost.TabIndex = 18
            '
            'chkCost
            '
            Me.chkCost.Enabled = False
            Me.chkCost.Location = New System.Drawing.Point(17, 180)
            Me.chkCost.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.chkCost.Name = "chkCost"
            Me.chkCost.Size = New System.Drawing.Size(132, 22)
            Me.chkCost.TabIndex = 17
            Me.chkCost.Text = "Distribuir Costos"
            '
            'txtDetail
            '
            Me.txtDetail.Enabled = False
            Me.txtDetail.Location = New System.Drawing.Point(114, 160)
            Me.txtDetail.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtDetail.Name = "txtDetail"
            Me.txtDetail.Size = New System.Drawing.Size(289, 20)
            Me.txtDetail.TabIndex = 16
            '
            'Label15
            '
            Me.Label15.AutoSize = True
            Me.Label15.Location = New System.Drawing.Point(14, 160)
            Me.Label15.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label15.Name = "Label15"
            Me.Label15.Size = New System.Drawing.Size(63, 13)
            Me.Label15.TabIndex = 21
            Me.Label15.Text = "Descripción"
            '
            'txtBase
            '
            Me.txtBase.Enabled = False
            Me.txtBase.Location = New System.Drawing.Point(114, 136)
            Me.txtBase.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtBase.Name = "txtBase"
            Me.txtBase.Size = New System.Drawing.Size(73, 20)
            Me.txtBase.TabIndex = 13
            Me.txtBase.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtValue
            '
            Me.txtValue.Enabled = False
            Me.txtValue.Location = New System.Drawing.Point(286, 136)
            Me.txtValue.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(116, 20)
            Me.txtValue.TabIndex = 15
            Me.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label13
            '
            Me.Label13.AutoSize = True
            Me.Label13.Location = New System.Drawing.Point(249, 138)
            Me.Label13.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label13.Name = "Label13"
            Me.Label13.Size = New System.Drawing.Size(31, 13)
            Me.Label13.TabIndex = 17
            Me.Label13.Text = "Valor"
            '
            'lblThird
            '
            Me.lblThird.AutoSize = True
            Me.lblThird.Location = New System.Drawing.Point(17, 92)
            Me.lblThird.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblThird.Name = "lblThird"
            Me.lblThird.Size = New System.Drawing.Size(0, 13)
            Me.lblThird.TabIndex = 15
            '
            'cmdFindThird
            '
            Me.cmdFindThird.Enabled = False
            Me.cmdFindThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird.Location = New System.Drawing.Point(308, 63)
            Me.cmdFindThird.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdFindThird.Name = "cmdFindThird"
            Me.cmdFindThird.Size = New System.Drawing.Size(21, 22)
            Me.cmdFindThird.TabIndex = 10
            Me.cmdFindThird.Text = "..."
            '
            'Label12
            '
            Me.Label12.AutoSize = True
            Me.Label12.Location = New System.Drawing.Point(15, 110)
            Me.Label12.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label12.Name = "Label12"
            Me.Label12.Size = New System.Drawing.Size(68, 13)
            Me.Label12.TabIndex = 11
            Me.Label12.Text = "Centro Costo"
            '
            'txtThirdParty
            '
            Me.txtThirdParty.Enabled = False
            Me.txtThirdParty.Location = New System.Drawing.Point(115, 66)
            Me.txtThirdParty.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtThirdParty.Name = "txtThirdParty"
            Me.txtThirdParty.Size = New System.Drawing.Size(188, 20)
            Me.txtThirdParty.TabIndex = 9
            '
            'Label11
            '
            Me.Label11.AutoSize = True
            Me.Label11.Location = New System.Drawing.Point(15, 71)
            Me.Label11.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(44, 13)
            Me.Label11.TabIndex = 9
            Me.Label11.Text = "Tercero"
            '
            'optCredito
            '
            Me.optCredito.Enabled = False
            Me.optCredito.Location = New System.Drawing.Point(411, 18)
            Me.optCredito.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.optCredito.Name = "optCredito"
            Me.optCredito.Size = New System.Drawing.Size(70, 23)
            Me.optCredito.TabIndex = 8
            Me.optCredito.Text = "Crédito"
            '
            'optDebito
            '
            Me.optDebito.Enabled = False
            Me.optDebito.Location = New System.Drawing.Point(337, 18)
            Me.optDebito.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.optDebito.Name = "optDebito"
            Me.optDebito.Size = New System.Drawing.Size(65, 23)
            Me.optDebito.TabIndex = 7
            Me.optDebito.Text = "Débito"
            '
            'cmdFindAccount
            '
            Me.cmdFindAccount.Enabled = False
            Me.cmdFindAccount.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount.Location = New System.Drawing.Point(306, 16)
            Me.cmdFindAccount.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdFindAccount.Name = "cmdFindAccount"
            Me.cmdFindAccount.Size = New System.Drawing.Size(22, 21)
            Me.cmdFindAccount.TabIndex = 6
            Me.cmdFindAccount.Text = "..."
            '
            'txtAuxiliar
            '
            Me.txtAuxiliar.Enabled = False
            Me.txtAuxiliar.Location = New System.Drawing.Point(186, 18)
            Me.txtAuxiliar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtAuxiliar.Name = "txtAuxiliar"
            Me.txtAuxiliar.Size = New System.Drawing.Size(116, 20)
            Me.txtAuxiliar.TabIndex = 5
            '
            'txtSub
            '
            Me.txtSub.Enabled = False
            Me.txtSub.Location = New System.Drawing.Point(164, 18)
            Me.txtSub.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtSub.Name = "txtSub"
            Me.txtSub.Size = New System.Drawing.Size(23, 20)
            Me.txtSub.TabIndex = 4
            '
            'txtGreater
            '
            Me.txtGreater.Enabled = False
            Me.txtGreater.Location = New System.Drawing.Point(142, 18)
            Me.txtGreater.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtGreater.Name = "txtGreater"
            Me.txtGreater.Size = New System.Drawing.Size(23, 20)
            Me.txtGreater.TabIndex = 3
            '
            'txtGoup
            '
            Me.txtGoup.Enabled = False
            Me.txtGoup.Location = New System.Drawing.Point(128, 18)
            Me.txtGoup.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtGoup.Name = "txtGoup"
            Me.txtGoup.Size = New System.Drawing.Size(15, 20)
            Me.txtGoup.TabIndex = 2
            '
            'txtClass
            '
            Me.txtClass.Enabled = False
            Me.txtClass.Location = New System.Drawing.Point(114, 18)
            Me.txtClass.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtClass.Name = "txtClass"
            Me.txtClass.Size = New System.Drawing.Size(15, 20)
            Me.txtClass.TabIndex = 1
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(14, 22)
            Me.Label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(41, 13)
            Me.Label8.TabIndex = 0
            Me.Label8.Text = "Cuenta"
            '
            'frmContabCXP
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.CancelButton = Me.cmdSalir
            Me.ClientSize = New System.Drawing.Size(623, 433)
            Me.ControlBox = False
            Me.Controls.Add(Me.tabSelectListDetail)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.Name = "frmContabCXP"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "CXP"
            Me.tabSelectListDetail.ResumeLayout(False)
            Me.tabDetalle.ResumeLayout(False)
            Me.grbTotal.ResumeLayout(False)
            Me.grbTotal.PerformLayout()
            Me.grbButton.ResumeLayout(False)
            CType(Me.grdMovDocument, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grbDetalle.ResumeLayout(False)
            Me.grbDetalle.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Public dsModMovement As CountableMovement.dsCountableMovement
        Public mintThirdID As Integer
        Public strTercero As String
        Public strNit As String
        Public decPago As Decimal
        Public diferencia As Decimal
        Public blnObligarDebito As Boolean = False
        Private intTerce1 As Integer

        Public origen As Integer = 0
        Public fecDoc As Date  ' pasar como parametro
        Private mintAccId As Integer
        Private objAccount As Accounts.clsAccounts
        Private typeMov As String
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private mblnActiva As Boolean



        Private Sub frmContabCXP_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Me.intTerce1 = Me.mintThirdID
            mblnActiva = True
            'comdo de distribucion c.costos
            Dim dsReg As New DataSet
            Dim objReg As New Registries.clsRegistries
            objReg.UdlFileName = gstrBackOfficeUDLName
            objReg.TravelAgencyID = gintTravelAgencyID
            objReg.Name = ""
            dsReg = objReg.List
            Me.cboDistributionCost.DataSource = dsReg.Tables(0)
            Me.cboDistributionCost.DisplayMember = "Name"
            Me.cboDistributionCost.ValueMember = "ID"

            'combo de cencosto
            Dim dsCencos As New DataSet
            Dim objCos As New CostCenters.clsCostCenters
            objCos.UdlFileName = gstrBackOfficeUDLName
            objCos.TravelAgencyID = gintTravelAgencyID
            objCos.Name = ""
            objCos.Code = ""
            objCos.IG = 0
            objCos.NoBranch = 1

            dsCencos = objCos.ListBuCC
            Me.cboCostCenter.DataSource = dsCencos.Tables(0)
            Me.cboCostCenter.DisplayMember = "Name"
            Me.cboCostCenter.ValueMember = "ID"
            dsCencos = Nothing
            objCos = Nothing

            Me.grdMovDocument.DataSource = dsModMovement.CountableMovement
            Me.grdMovDocument.TableStyles(0).MappingName = dsModMovement.CountableMovement.TableName
            'Me.grdMovDocument.TableStyles(0).GridColumnStyles(0).MappingName = "DocumentNumber"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(0).MappingName = "Date"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(1).MappingName = "AccountClass"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(2).MappingName = "AccountGroup"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(3).MappingName = "AccountGreater"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(4).MappingName = "SubAccount"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(5).MappingName = "AuxiliarAccount"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(6).MappingName = "MovementType"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(7).MappingName = "Value"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(8).MappingName = "Base"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(9).MappingName = "Detail"

            Me.txtTotalDebito.Text = decPago

            If Me.grdMovDocument.VisibleRowCount = 0 Then
                Me.cmdModify.Enabled = False
                Me.cmdDelete.Enabled = False
            Else
                CalcTotal()
            End If

            If origen = 1 Then

                Me.Label16.Text = "Débito"
                Me.Label17.Text = "Crédito"

            End If



        End Sub

        Private Sub txtThirdParty_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtThirdParty.Leave

            Dim dsclient As DataSet
            mobjThridParty = New ThirdParties.clsThirdParties
            mobjThridParty.UdlFileName = gstrBackOfficeUDLName
            mobjThridParty.DocumentNumber = Me.txtThirdParty.Text
            mobjThridParty.FirstName = "%"
            mobjThridParty.LastName = "%"
            mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID
            dsclient = mobjThridParty.List()

            If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindThird_Click(oo, ii)

            Else

                Me.lblThird.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))
                mintThirdID = dsclient.Tables(0).Rows(0).Item("ID")

            End If

            dsclient = Nothing
            mobjThridParty = Nothing

        End Sub

        Private Sub cmdFindThird_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindThird.Click

            mobjThridParty = New ThirdParties.clsThirdParties
            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc
            objfrmSearchT.objThirdParty = mobjThridParty
            objfrmSearchT.ThirdPartyTypeID = 0
            objfrmSearchT.ShowDialog()

            If mobjThridParty.DocumentNumber <> Nothing Then

                Me.txtThirdParty.Text = mobjThridParty.DocumentNumber
                Me.lblThird.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)
                mintThirdID = mobjThridParty.ID

            Else

                Me.lblThird.Text = ""
                mintThirdID = 0

                MsgBox("Debe seleccionar un tercero")
                Me.txtThirdParty.Focus()

            End If

            mobjThridParty = Nothing
            objfrmSearchT = Nothing

        End Sub

        Private Sub cmdAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdd.Click

            typeMov = "1"
            mintThirdID = 0
            mintAccId = 0
            Me.txtClass.Text = ""
            Me.txtGoup.Text = ""
            Me.txtGreater.Text = ""
            Me.txtSub.Text = ""
            Me.txtAuxiliar.Text = ""
            Me.optDebito.Checked = True
            Me.lblAccountName.Text = ""
            Me.txtThirdParty.Text = ""
            Me.lblThird.Text = ""
            Me.cboCostCenter.SelectedValue = 0
            Me.txtValue.Text = 0
            Me.txtBase.Text = 0
            Me.txtDetail.Text = ""

            Me.cmdFindAccount.Enabled = True
            Me.txtClass.Enabled = True
            Me.txtGoup.Enabled = True
            Me.txtGreater.Enabled = True
            Me.txtSub.Enabled = True
            Me.txtAuxiliar.Enabled = True
            Me.optDebito.Enabled = True
            Me.optCredito.Enabled = True
            Me.txtValue.Enabled = True
            Me.txtDetail.Enabled = True

            Me.cmdAdd.Enabled = False
            Me.cmdModify.Enabled = False
            Me.cmdDelete.Enabled = False
            Me.cmdSave.Enabled = True
            Me.txtClass.Focus()

        End Sub

        Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

            If Me.txtValue.Text = "" Then
                Exit Sub
            End If

            If Me.cboCostCenter.Enabled And Me.cboCostCenter.SelectedValue = Nothing Then

                MessageBox.Show("Debe seleccionar el centro de costo", _
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.cboCostCenter.Focus()
                Exit Sub

            End If


            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass.Text & Me.txtGoup.Text & _
                                        Me.txtGreater.Text & Me.txtSub.Text & _
                                        Me.txtAuxiliar.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List
            Dim cXp As Boolean = False

            If dsAccounts.Tables(0).Rows.Count = 0 Then

                MsgBox("Error en la cuenta")
                Me.txtClass.Focus()
                Exit Sub

            Else

                mintAccId = dsAccounts.Tables(0).Rows(0).Item("ID")

                If origen = 1 Then
                    If IsDBNull(dsAccounts.Tables(0).Rows(0).Item("AccountGasto")) Then
                    Else
                        If dsAccounts.Tables(0).Rows(0).Item("AccountGasto") > 0 Then
                            cXp = True
                        End If
                    End If
                End If

            End If


            '//////////////
            If Me.txtBase.Enabled Then

                If IsNumeric(Me.txtBase.Text) Then

                    If Val(Me.txtBase.Text) = 0 Then
                        MsgBox("Debe digitar la base")
                        Me.txtBase.Focus()
                        Exit Sub
                    End If

                Else
                    MsgBox("Debe digitar la base")
                    Me.txtBase.Text = 0
                    Me.txtBase.Focus()
                    Exit Sub
                End If
            End If

            '///////////////////////



            objAccount = Nothing
            dsAccounts = Nothing

            If typeMov = "1" Then   ' es nuevo

                Dim drNewRow As DataRow = dsModMovement.CountableMovement.NewRow
                drNewRow("CompanyID") = gintCompanyID
                drNewRow("AgencyBranchID") = gintTravelAgencyBranchID

                drNewRow("DocumentID") = 5
                ' pendiente al guardar
                drNewRow("DocumentNumber") = gstrUsuario
                drNewRow("Date") = Me.fecDoc
                drNewRow("Month") = Month(Me.fecDoc)
                drNewRow("Year") = Year(Me.fecDoc)
                drNewRow("AccountID") = mintAccId
                drNewRow("AccountClass") = Me.txtClass.Text
                drNewRow("AccountGroup") = Me.txtGoup.Text
                drNewRow("AccountGreater") = Me.txtGreater.Text
                drNewRow("SubAccount") = Me.txtSub.Text
                drNewRow("AuxiliarAccount") = Me.txtAuxiliar.Text

                If IsDBNull(mintThirdID) Then
                    mintThirdID = 0
                End If
                drNewRow("ThirdPartyID") = mintThirdID

                If Me.cboCostCenter.SelectedValue = Nothing Then
                    drNewRow("CenterCostID") = 0
                Else
                    drNewRow("CenterCostID") = Me.cboCostCenter.SelectedValue
                End If

                ''   quitar las T y las U, ahora las voy a guardar en transactionid
                If Me.optDebito.Checked Then
                    drNewRow("MovementType") = "D"
                    'If origen = 1 And cXp = True Then
                    '    drNewRow("MovementType") = "T"
                    'End If
                Else
                    drNewRow("MovementType") = "C"
                    'If origen = 1 And cXp = True Then
                    '    drNewRow("MovementType") = "U"
                    'End If
                End If

                drNewRow("Value") = Me.txtValue.Text

                If IsDBNull(Me.txtBase.Text) Then
                    Me.txtBase.Text = 0
                End If
                drNewRow("Base") = Me.txtBase.Text

                drNewRow("Detail") = Me.txtDetail.Text
                ' este debo sacarlo de AccountingDocument-Transaction

                drNewRow("TransactionID") = 0
                If Me.optDebito.Checked Then
                    If origen = 1 And cXp = True Then
                        drNewRow("TransactionID") = 1   'debito de costo
                    End If
                Else
                    If origen = 1 And cXp = True Then
                        drNewRow("TransactionID") = 2   'credito de costo
                    End If
                End If
                dsModMovement.CountableMovement.Rows.Add(drNewRow)
            End If

            If typeMov = "2" Then   ' modificacion

                Dim mintModID As New Integer
                mintModID = Me.grdMovDocument.CurrentCell.RowNumber

                If dsModMovement.CountableMovement.Rows.Count > 0 Then
                    Dim drChangeRow As DataRow = dsModMovement.CountableMovement.Rows(mintModID)

                    drChangeRow.BeginEdit()

                    drChangeRow("CompanyID") = gintCompanyID
                    drChangeRow("AgencyBranchID") = gintTravelAgencyBranchID
                    drChangeRow("DocumentID") = 5
                    drChangeRow("DocumentNumber") = gstrUsuario
                    drChangeRow("Date") = Me.fecDoc
                    drChangeRow("Month") = Month(Me.fecDoc)
                    drChangeRow("Year") = Year(Me.fecDoc)
                    drChangeRow("AccountID") = mintAccId
                    drChangeRow("AccountClass") = Me.txtClass.Text
                    drChangeRow("AccountGroup") = Me.txtGoup.Text
                    drChangeRow("AccountGreater") = Me.txtGreater.Text
                    drChangeRow("SubAccount") = Me.txtSub.Text
                    drChangeRow("AuxiliarAccount") = Me.txtAuxiliar.Text

                    If IsDBNull(mintThirdID) Then
                        mintThirdID = 0
                    End If
                    drChangeRow("ThirdPartyID") = mintThirdID

                    If Me.cboCostCenter.SelectedValue = Nothing Then
                        drChangeRow("CenterCostID") = 0
                    Else
                        If Me.cboCostCenter.Enabled Then
                            drChangeRow("CenterCostID") = Me.cboCostCenter.SelectedValue
                        Else
                            drChangeRow("CenterCostID") = 0
                        End If
                    End If

                    If Me.optDebito.Checked Then
                        drChangeRow("MovementType") = "D"
                        'If origen = 1 And cXp = True Then
                        '    drChangeRow("MovementType") = "T"
                        'End If
                    Else
                        drChangeRow("MovementType") = "C"
                        'If origen = 1 And cXp = True Then
                        '    drChangeRow("MovementType") = "U"
                        'End If
                    End If
                    drChangeRow("Value") = Me.txtValue.Text

                    If IsDBNull(Me.txtBase.Text) Then
                        Me.txtBase.Text = 0
                    End If
                    drChangeRow("Base") = Me.txtBase.Text
                    drChangeRow("Detail") = Me.txtDetail.Text

                    drChangeRow("TransactionID") = 0
                    If Me.optDebito.Checked Then
                        If origen = 1 And cXp = True Then
                            drChangeRow("TransactionID") = 1
                        End If
                    Else
                        If origen = 1 And cXp = True Then
                            drChangeRow("TransactionID") = 2
                        End If
                    End If
                    drChangeRow.EndEdit()

                End If

            End If

            CalcTotal()

            typeMov = ""
            Me.cmdAdd.Enabled = True
            Me.cmdModify.Enabled = True
            Me.cmdDelete.Enabled = True
            Me.cmdSave.Enabled = False

        End Sub

        Private Sub cmdDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDelete.Click

            If Me.grdMovDocument.VisibleRowCount > 0 Then

                Dim mintDelID As New Integer
                mintDelID = Me.grdMovDocument.CurrentCell.RowNumber
                dsModMovement.CountableMovement.Rows.RemoveAt(mintDelID)
                CalcTotal()

            End If

        End Sub

        Private Sub cmdModify_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdModify.Click

            grdMovDocument_CurrentCellChanged(sender, e)

            typeMov = "2"   ' modificacion

            Me.cmdFindAccount.Enabled = True
            Me.txtClass.Enabled = True
            Me.txtGoup.Enabled = True
            Me.txtGreater.Enabled = True
            Me.txtSub.Enabled = True
            Me.txtAuxiliar.Enabled = True
            Me.optDebito.Enabled = True
            Me.optCredito.Enabled = True
            Me.txtValue.Enabled = True
            Me.txtDetail.Enabled = True

            Me.cmdAdd.Enabled = False
            Me.cmdModify.Enabled = False
            Me.cmdDelete.Enabled = False
            Me.cmdSave.Enabled = True
            Me.txtClass.Focus()

        End Sub

        Private Sub txtAuxiliar_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar.Leave

            If mblnActiva Then

                objAccount = New Accounts.clsAccounts
                objAccount.UdlFileName = gstrBackOfficeUDLName
                objAccount.TravelAgencyID = gintTravelAgencyID
                objAccount.Name = "%"
                objAccount.AccountCode = Me.txtClass.Text & Me.txtGoup.Text & _
                                            Me.txtGreater.Text & Me.txtSub.Text & _
                                            Me.txtAuxiliar.Text

                Dim dsAccounts As DataSet
                dsAccounts = objAccount.List

                If dsAccounts.Tables(0).Rows.Count <> 0 Then

                    If dsAccounts.Tables(0).Rows(0).Item("Affectable") = False And _
                        dsAccounts.Tables(0).Rows(0).Item("AccountCharacteristicID") = 0 _
                        And dsAccounts.Tables(0).Rows(0).Item("ThirdParty") = False Then

                        MsgBox("Cuenta no afectable")
                        Dim oo As Object
                        Dim ii As System.EventArgs
                        cmdFindAccount_Click(oo, ii)

                    Else

                        Me.lblAccountName.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
                        mintAccId = dsAccounts.Tables(0).Rows(0).Item("ID")

                        If dsAccounts.Tables(0).Rows(0).Item("ThirdParty") = False And _
                            dsAccounts.Tables(0).Rows(0).Item("AccountCharacteristicID") = 0 Then
                            Me.txtThirdParty.Text = ""
                            Me.txtThirdParty.Enabled = False
                            Me.cmdFindThird.Enabled = False
                            Me.lblThird.Text = ""
                            mintThirdID = 0
                        Else
                            Me.txtThirdParty.Enabled = True
                            Me.cmdFindThird.Enabled = True
                        End If

                        If dsAccounts.Tables(0).Rows(0).Item("CostCenter") = False Then
                            Me.cboCostCenter.SelectedValue = 0
                            Me.cboCostCenter.Enabled = False
                            Me.chkCost.Enabled = False
                        Else
                            Me.cboCostCenter.Enabled = True
                            Me.chkCost.Enabled = True
                        End If

                        If dsAccounts.Tables(0).Rows(0).Item("AccountCharacteristicID") <> 0 Then
                            Me.txtBase.Enabled = True
                            Me.txtThirdParty.Enabled = True
                            Me.txtPorcentaje.Enabled = True
                            Me.cmdFindThird.Enabled = True
                        Else
                            Me.txtBase.Text = 0
                            Me.txtBase.Enabled = False
                            Me.txtPorcentaje.Enabled = False
                            Me.txtPorcentaje.Text = "0"

                            If dsAccounts.Tables(0).Rows(0).Item("ThirdParty") = False Then
                                Me.txtThirdParty.Text = ""
                                Me.txtThirdParty.Enabled = False
                                Me.cmdFindThird.Enabled = False
                            End If
                        End If

                        ''
                        'Este segmento de código obliga a maracar la opcion debito
                        If Me.blnObligarDebito Then
                            Me.optDebito.Checked = True
                            Me.optDebito.Focus()
                        Else
                            If dsAccounts.Tables(0).Rows(0).Item("CountableNature") = "D" Then
                                Me.optDebito.Checked = True
                                Me.optDebito.Focus()
                            Else
                                Me.optCredito.Checked = True
                                Me.optCredito.Focus()
                            End If
                        End If

                        If Me.txtThirdParty.Enabled Then
                            Me.txtTotalDebito.Text = Me.decPago
                            Me.txtThirdParty.Text = Me.strNit
                            Me.lblThird.Text = Me.strTercero
                            mintThirdID = Me.intTerce1
                        End If
                    End If
                Else
                    MsgBox("No existe la cuenta")
                    Dim oo As Object
                    Dim ii As System.EventArgs
                    cmdFindAccount_Click(oo, ii)
                End If
                dsAccounts = Nothing
                mobjThridParty = Nothing
                objAccount = Nothing

            End If  ' del activa
        End Sub

        Private Sub cmdFindAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindAccount.Click
            objAccount = New Accounts.clsAccounts
            Dim objfrmSearchA As frmAccountsSearchc

            objfrmSearchA = New frmAccountsSearchc
            objfrmSearchA.objAccount = objAccount
            objfrmSearchA.ShowDialog()

            If objAccount.AccountClass <> Nothing Then
                If objAccount.Affectable = False And objAccount.AccountCharacteristicID = 0 _
                   And objAccount.ThirdParty = False Then

                    MsgBox("Cuenta no afectable")
                    Dim oo As Object
                    Dim ii As System.EventArgs
                    cmdFindAccount_Click(oo, ii)
                Else
                    mblnActiva = False

                    Me.txtClass.Text = objAccount.AccountClass
                    Me.txtGoup.Text = objAccount.AccountGroup
                    Me.txtGreater.Text = objAccount.AccountGreater
                    Me.txtSub.Text = objAccount.SubAccount
                    Me.txtAuxiliar.Text = LTrim(RTrim(objAccount.AuxiliarAccount))
                    Me.lblAccountName.Text = objAccount.Name
                    mintAccId = objAccount.ID

                    If objAccount.ThirdParty = False And _
                      objAccount.AccountCharacteristicID = 0 Then
                        Me.txtThirdParty.Text = ""
                        Me.txtThirdParty.Enabled = False
                        Me.cmdFindThird.Enabled = False
                        Me.lblThird.Text = ""
                        mintThirdID = 0
                    Else
                        Me.txtThirdParty.Enabled = True
                        Me.cmdFindThird.Enabled = True
                    End If

                    If objAccount.CostCenter = False Then
                        Me.cboCostCenter.SelectedValue = 0
                        Me.cboCostCenter.Enabled = False
                        Me.chkCost.Enabled = False
                    Else
                        Me.cboCostCenter.Enabled = True
                        Me.chkCost.Enabled = True
                    End If

                    If objAccount.AccountCharacteristicID <> 0 Then
                        Me.txtThirdParty.Enabled = True
                        Me.cmdFindThird.Enabled = True
                        Me.txtBase.Enabled = True
                        Me.txtPorcentaje.Enabled = True
                    Else
                        Me.txtBase.Text = 0
                        Me.txtBase.Enabled = False
                        Me.txtPorcentaje.Enabled = False
                        Me.txtPorcentaje.Text = "0"
                        If objAccount.ThirdParty = False Then
                            Me.txtThirdParty.Text = ""
                            Me.txtThirdParty.Enabled = False
                            Me.cmdFindThird.Enabled = False
                        End If

                    End If

                    'Este segmento de código obliga a maracar la opcion debito
                    If Me.blnObligarDebito Then
                        Me.optDebito.Checked = True
                        Me.optDebito.Focus()
                    Else
                        If objAccount.CountableNature = "D" Then
                            Me.optDebito.Checked = True
                            Me.optDebito.Focus()
                        Else
                            Me.optCredito.Checked = True
                            Me.optCredito.Focus()
                        End If
                    End If

                    If Me.txtThirdParty.Enabled Then

                        Me.txtTotalDebito.Text = Me.decPago
                        Me.txtThirdParty.Text = Me.strNit
                        Me.lblThird.Text = Me.strTercero
                        mintThirdID = Me.intTerce1

                    End If


                    mblnActiva = True

                End If
            Else

                MsgBox("Debe seleccionar una cuenta")
                Me.txtClass.Focus()

            End If

            objAccount = Nothing
            objfrmSearchA = Nothing

        End Sub

        Private Sub txtSub_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub.Leave

            Me.txtAuxiliar.Focus()

        End Sub

        Private Sub grdMovDocument_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdMovDocument.CurrentCellChanged

            If Me.grdMovDocument.VisibleRowCount > 0 Then

                Dim mintCustomerID As New Integer
                mintCustomerID = Me.grdMovDocument.CurrentCell.RowNumber

                mintThirdID = dsModMovement.Tables(0).Rows(mintCustomerID).Item("ThirdPartyID")
                mintAccId = dsModMovement.Tables(0).Rows(mintCustomerID).Item("AccountID")
                Me.txtClass.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("AccountClass")
                Me.txtGoup.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("AccountGroup")
                Me.txtGreater.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("AccountGreater")
                Me.txtSub.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("SubAccount")
                Me.txtAuxiliar.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("AuxiliarAccount")
                'If dsModMovement.Tables(0).Rows(mintCustomerID).Item("MovementType") = "D" Then
                '    Me.optDebito.Checked = True
                'Else
                '    Me.optCredito.Checked = True
                'End If
                objAccount = New Accounts.clsAccounts
                objAccount.UdlFileName = gstrBackOfficeUDLName
                objAccount.TravelAgencyID = gintTravelAgencyID
                objAccount.ID = dsModMovement.Tables(0).Rows(mintCustomerID).Item("AccountID")
                objAccount.AccountClass = ""
                objAccount.AccountGroup = ""
                objAccount.AccountGreater = ""
                objAccount.SubAccount = ""
                objAccount.AuxiliarAccount = ""
                objAccount.Load()
                Me.lblAccountName.Text = objAccount.Name

                If objAccount.ThirdParty = False And _
                    objAccount.AccountCharacteristicID = 0 Then

                    Me.txtThirdParty.Enabled = False
                    Me.txtThirdParty.Text = ""
                    Me.cmdFindThird.Enabled = False

                Else
                    Me.txtThirdParty.Enabled = True
                    Me.cmdFindThird.Enabled = True
                End If

                If objAccount.CostCenter = False Then
                    Me.cboCostCenter.Enabled = False
                    Me.chkCost.Enabled = False
                Else
                    Me.cboCostCenter.Enabled = True
                    Me.chkCost.Enabled = True
                End If

                If objAccount.AccountCharacteristicID <> 0 Then
                    Me.txtBase.Enabled = True
                Else
                    Me.txtBase.Enabled = False
                End If

                If dsModMovement.Tables(0).Rows(mintCustomerID).Item("ThirdPartyID") > 0 Then

                    mobjThridParty = New ThirdParties.clsThirdParties
                    mobjThridParty.UdlFileName = gstrBackOfficeUDLName
                    mobjThridParty.ID = dsModMovement.Tables(0).Rows(mintCustomerID).Item("ThirdPartyID")
                    mobjThridParty.Load()
                    Me.txtThirdParty.Text = mobjThridParty.DocumentNumber
                    Me.lblThird.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)
                    mobjThridParty = Nothing

                End If

                Me.cboCostCenter.SelectedValue = dsModMovement.Tables(0).Rows(mintCustomerID).Item("CenterCostID")
                Me.txtValue.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("Value")
                Me.txtBase.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("Base")
                Me.txtDetail.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("Detail")
                objAccount = Nothing

                If dsModMovement.Tables(0).Rows(mintCustomerID).Item("MovementType") = "D" Then
                    Me.optDebito.Checked = True
                Else
                    Me.optCredito.Checked = True
                End If

            End If

        End Sub

        Private Sub CalcTotal()

            ' aqui el cuadre debe ser diferente

            Dim decCredit As New Decimal
            Dim decDebit As New Decimal
            decCredit = 0
            decDebit = 0

            Dim row As DataRow


            For Each row In dsModMovement.Tables(0).Rows

                If Not row.RowState = DataRowState.Deleted Then

                    If row.Item("MovementType") = "D" Then  'Or row.Item("MovementType") = "T" Then
                        decDebit += CDec(row.Item("Value"))
                    Else
                        decCredit += CDec(row.Item("Value"))
                    End If

                End If

            Next

            If Me.origen = 0 Then

                'Format(CDec(txtValue.Text), "###,###,###.00")

                Me.txtTotalCredito.Text = decCredit - decDebit
                ' Me.txtDiferencia.Text = Me.txtTotalDebito.Text - decDebit + decCredit
                Me.diferencia = Me.txtTotalDebito.Text - decDebit + decCredit
                Me.txtTotalCredito.Text = Format(CDec(txtTotalCredito.Text), "###,###,###.00")

                'Me.txtTotalCredito.Text = Format(decCredit - decDebit, "###,###,###.00") 'Modificacion rfa
                'Me.txtDiferencia.Text = Format((Me.txtTotalDebito.Text - decDebit + decCredit), "###,###,###.00") 'Modificacion rfa
                'Me.diferencia = Me.txtTotalDebito.Text - decDebit + decCredit
            Else

                Me.txtTotalDebito.Text = Format(decDebit, "###,###,###.00")
                Me.txtTotalCredito.Text = Format(decCredit, "###,###,###.00") 'Modificacion rfa
                Me.diferencia = decDebit - decCredit

            End If

            Me.txtDiferencia.Text = Me.diferencia
            Me.txtDiferencia.Text = Format(CDec(Me.txtDiferencia.Text), "###,###,###.00")

        End Sub

        Private Sub cmdAcceptDCC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAcceptDCC.Click

            If Me.cboDistributionCost.SelectedValue <> Nothing And _
                dsModMovement.CountableMovement.Rows.Count > 0 Then

                Dim mintCustomerID As New Integer
                mintCustomerID = Me.grdMovDocument.CurrentCell.RowNumber

                Dim dsTransasD As New DataSet
                Dim objTrans As New Registries.clsRegistries
                objTrans.UdlFileName = gstrBackOfficeUDLName
                objTrans.TravelAgencyID = gintTravelAgencyID
                objTrans.ID = Me.cboDistributionCost.SelectedValue
                objTrans.Load()
                dsTransasD = objTrans.RegistriesDetails
                Dim row As DataRow

                For Each row In dsTransasD.Tables(0).Rows

                    Dim drNewRow As DataRow = dsModMovement.CountableMovement.NewRow

                    drNewRow("CompanyID") = gintCompanyID
                    drNewRow("AgencyBranchID") = gintTravelAgencyBranchID

                    drNewRow("DocumentID") = 5
                    drNewRow("DocumentNumber") = gstrUsuario
                    drNewRow("Date") = Me.fecDoc
                    drNewRow("Month") = Month(Me.fecDoc)
                    drNewRow("Year") = Year(Me.fecDoc)
                    drNewRow("AccountID") = mintAccId
                    drNewRow("AccountClass") = Me.txtClass.Text
                    drNewRow("AccountGroup") = Me.txtGoup.Text
                    drNewRow("AccountGreater") = Me.txtGreater.Text
                    drNewRow("SubAccount") = Me.txtSub.Text
                    drNewRow("AuxiliarAccount") = Me.txtAuxiliar.Text

                    If IsDBNull(mintThirdID) Then
                        mintThirdID = 0
                    End If
                    drNewRow("ThirdPartyID") = mintThirdID

                    If Me.optDebito.Checked Then
                        drNewRow("MovementType") = "D"
                    Else
                        drNewRow("MovementType") = "C"
                    End If

                    drNewRow("CenterCostID") = row.Item("CostCenterID")
                    drNewRow("Value") = Math.Round(Me.txtValue.Text * row.Item("Percentage") / 100, 0)

                    If Me.txtBase.Text > 0 Then
                        drNewRow("Base") = Math.Round(Me.txtBase.Text * row.Item("Percentage") / 100, 0)
                    Else
                        drNewRow("Base") = 0
                    End If
                    drNewRow("Detail") = Me.txtDetail.Text
                    drNewRow("TransactionID") = 0
                    dsModMovement.CountableMovement.Rows.Add(drNewRow)

                Next

                dsTransasD = Nothing
                objTrans = Nothing

                dsModMovement.CountableMovement.Rows.RemoveAt(mintCustomerID)

                Me.CalcTotal()
                Dim oo As Object
                Dim ii As System.EventArgs
                Me.grdMovDocument_CurrentCellChanged(oo, ii)

                Me.cmdAdd.Enabled = True
                Me.cmdModify.Enabled = True
                Me.cmdDelete.Enabled = True
                Me.cmdSave.Enabled = False

            End If


        End Sub

        Private Sub txtClass_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtClass.TextChanged

            If txtClass.Text.Length = 1 Then
                txtGoup.Focus()
            End If

        End Sub

        Private Sub txtGoup_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGoup.TextChanged

            If txtGoup.Text.Length = 1 Then
                txtGreater.Focus()
            End If

        End Sub

        Private Sub txtGreater_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGreater.TextChanged

            If txtGreater.Text.Length = 2 Then
                txtSub.Focus()
            End If

        End Sub

        Private Sub txtSub_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSub.TextChanged

            If txtSub.Text.Length = 2 Then
                txtAuxiliar.Focus()
            End If

        End Sub

        Private Sub txtValue_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtValue.TextChanged

            If Me.txtValue.Text.Length > 0 Then

                Try
                    Format(CDec(txtValue.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtValue.Text = 0
                    Me.txtValue.Focus()
                End Try

            End If

        End Sub

        Private Sub txtBase_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBase.TextChanged
            If Me.txtBase.Text.Length > 0 Then
                Try
                    Format(CDec(txtBase.Text), "###,###,###.00")
                    Dim decValor As Decimal
                    If IsNumeric(txtPorcentaje.Text) Then
                        If IsNumeric(txtPorcentaje.Text) And IsNumeric(txtBase.Text) Then
                            If CDec(txtBase.Text) > 0 And CDec(txtBase.Text) > 0 Then
                                decValor = (CDec(txtPorcentaje.Text) * CDec(txtBase.Text)) / 100
                                decValor = CInt(decValor)
                                txtValue.Text = Format(decValor, "###,###,###.00")
                            End If
                        End If
                    End If
                Catch ex As Exception
                    Me.txtBase.Text = 0
                    Me.txtBase.Focus()
                End Try
            End If
        End Sub

        Private Sub txtDetail_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDetail.Leave

            Me.cmdSave.Focus()

        End Sub

        Private Sub grdMovDocument_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdMovDocument.Click

            If Me.grdMovDocument.VisibleRowCount > 0 Then

                Dim mintCustomerID As New Integer
                mintCustomerID = Me.grdMovDocument.CurrentCell.RowNumber
                Me.txtValue.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("Value")
                Me.txtBase.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("Base")
                txtValue.Text = Format(CDec(txtValue.Text), "###,###,###.00") 'Modificacion rfa
                txtBase.Text = Format(CDec(txtBase.Text), "###,###,###.00") 'Modificacion rfa

            End If

        End Sub

        Private Sub txtValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValue.LostFocus

            txtValue.Text = Format(CDec(txtValue.Text), "###,###,###.00") 'Modificacion rfa

        End Sub

        Private Sub txtBase_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBase.LostFocus

            Try
                txtBase.Text = Format(CDec(txtBase.Text), "###,###,###.00") 'Modificacion rfa

            Catch ex As Exception

            End Try


        End Sub

        Private Sub txtValue_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValue.GotFocus

            Me.txtValue.SelectAll()

        End Sub

        Private Sub txtBase_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBase.GotFocus

            Me.txtBase.SelectAll()

        End Sub

        Private Sub txtPorcentaje_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPorcentaje.TextChanged
            Dim decValor As Decimal
            If IsNumeric(txtPorcentaje.Text) And IsNumeric(txtBase.Text) Then
                If CDec(txtBase.Text) > 0 And CDec(txtBase.Text) > 0 Then
                    decValor = (CDec(txtPorcentaje.Text) * CDec(txtBase.Text)) / 100
                    decValor = CInt(decValor)
                    txtValue.Text = Format(decValor, "###,###,###.00")
                End If
            End If
        End Sub

        Private Sub chkCost_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkCost.CheckedChanged

            If Me.chkCost.Checked Then
                Me.cmdAcceptDCC.Enabled = True
                Me.cboDistributionCost.Enabled = True
            Else
                Me.cmdAcceptDCC.Enabled = False
                Me.cboDistributionCost.Enabled = False
            End If

        End Sub

        Private Sub cmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSalir.Click

            If origen = 1 Then

                Dim si As Boolean
                Dim row As DataRow

                For Each row In dsModMovement.Tables(0).Rows

                    If Not row.RowState = DataRowState.Deleted Then
                        If row.Item("TransactionID") = 2 Then
                            si = True
                        End If

                        If row.Item("TransactionID") = 1 Then
                            si = True
                        End If
                    End If
                Next

                If si = False Then
                    MessageBox.Show("Falta cuenta de costos en el crédito", _
                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Me.txtClass.Focus()
                    Exit Sub
                End If
            End If
            Me.Close()
        End Sub
    End Class

End Namespace
