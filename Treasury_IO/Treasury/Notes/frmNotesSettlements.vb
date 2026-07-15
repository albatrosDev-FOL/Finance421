Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmNotesSettlements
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
        Friend WithEvents grbButton As System.Windows.Forms.GroupBox
        Friend WithEvents cmdAdd As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDelete As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label17 As System.Windows.Forms.Label
        Friend WithEvents Label18 As System.Windows.Forms.Label
        Friend WithEvents grbTotal As System.Windows.Forms.GroupBox
        Friend WithEvents txtDiferencia As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents cmdModify As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSave As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAcept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grbDetalle As System.Windows.Forms.GroupBox
        Friend WithEvents cboCostCenter As System.Windows.Forms.ComboBox
        Friend WithEvents lblAccountName As System.Windows.Forms.Label
        Friend WithEvents txtDetail As System.Windows.Forms.TextBox
        Friend WithEvents Label15 As System.Windows.Forms.Label
        Friend WithEvents txtBase As System.Windows.Forms.TextBox
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents Label14 As System.Windows.Forms.Label
        Friend WithEvents Label13 As System.Windows.Forms.Label
        Friend WithEvents lblThird As System.Windows.Forms.Label
        Friend WithEvents cmdFindThird As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label12 As System.Windows.Forms.Label
        Friend WithEvents txtThirdParty As System.Windows.Forms.TextBox
        Friend WithEvents optCredito As System.Windows.Forms.RadioButton
        Friend WithEvents optDebito As System.Windows.Forms.RadioButton
        Friend WithEvents cmdFindAccount As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents grdMovDocument As System.Windows.Forms.DataGrid
        Friend WithEvents lblDoc As System.Windows.Forms.Label
        Friend WithEvents txtThirdPartyName As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtAuxiliar As System.Windows.Forms.TextBox
        Friend WithEvents txtSub As System.Windows.Forms.TextBox
        Friend WithEvents txtGreater As System.Windows.Forms.TextBox
        Friend WithEvents txtClass As System.Windows.Forms.TextBox
        Friend WithEvents txtGroup As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblTotalPayment As System.Windows.Forms.Label
        Friend WithEvents txtTotalPayment As System.Windows.Forms.TextBox
        Friend WithEvents txtMovement As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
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
        Friend WithEvents DataGridTextBoxColumn23 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn24 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcDocumento As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcNombreTercero As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNotesSettlements))
            Me.grbTotal = New System.Windows.Forms.GroupBox
            Me.txtDiferencia = New System.Windows.Forms.TextBox
            Me.txtMovement = New System.Windows.Forms.TextBox
            Me.txtTotalPayment = New System.Windows.Forms.TextBox
            Me.lblTotalPayment = New System.Windows.Forms.Label
            Me.Label17 = New System.Windows.Forms.Label
            Me.Label18 = New System.Windows.Forms.Label
            Me.grbButton = New System.Windows.Forms.GroupBox
            Me.cmdSave = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.cmdModify = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.cmdDelete = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.cmdAdd = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grdMovDocument = New System.Windows.Forms.DataGrid
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn20 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn21 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn22 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn24 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.dgtcDocumento = New System.Windows.Forms.DataGridTextBoxColumn
            Me.dgtcNombreTercero = New System.Windows.Forms.DataGridTextBoxColumn
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.cmdAcept = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grbDetalle = New System.Windows.Forms.GroupBox
            Me.optCredito = New System.Windows.Forms.RadioButton
            Me.txtAuxiliar = New System.Windows.Forms.TextBox
            Me.txtSub = New System.Windows.Forms.TextBox
            Me.txtGreater = New System.Windows.Forms.TextBox
            Me.txtGroup = New System.Windows.Forms.TextBox
            Me.txtClass = New System.Windows.Forms.TextBox
            Me.Label2 = New System.Windows.Forms.Label
            Me.txtThirdPartyName = New System.Windows.Forms.TextBox
            Me.cboCostCenter = New System.Windows.Forms.ComboBox
            Me.lblAccountName = New System.Windows.Forms.Label
            Me.txtDetail = New System.Windows.Forms.TextBox
            Me.Label15 = New System.Windows.Forms.Label
            Me.txtBase = New System.Windows.Forms.TextBox
            Me.txtValue = New System.Windows.Forms.TextBox
            Me.Label14 = New System.Windows.Forms.Label
            Me.Label13 = New System.Windows.Forms.Label
            Me.lblThird = New System.Windows.Forms.Label
            Me.cmdFindThird = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.Label12 = New System.Windows.Forms.Label
            Me.txtThirdParty = New System.Windows.Forms.TextBox
            Me.lblDoc = New System.Windows.Forms.Label
            Me.optDebito = New System.Windows.Forms.RadioButton
            Me.cmdFindAccount = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.Label8 = New System.Windows.Forms.Label
            Me.grbTotal.SuspendLayout()
            Me.grbButton.SuspendLayout()
            CType(Me.grdMovDocument, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grbDetalle.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(Resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
            'grbTotal
            '
            Me.grbTotal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grbTotal.Controls.Add(Me.txtDiferencia)
            Me.grbTotal.Controls.Add(Me.txtMovement)
            Me.grbTotal.Controls.Add(Me.txtTotalPayment)
            Me.grbTotal.Controls.Add(Me.lblTotalPayment)
            Me.grbTotal.Controls.Add(Me.Label17)
            Me.grbTotal.Controls.Add(Me.Label18)
            Me.grbTotal.Location = New System.Drawing.Point(1, 390)
            Me.grbTotal.Name = "grbTotal"
            Me.grbTotal.Size = New System.Drawing.Size(627, 56)
            Me.grbTotal.TabIndex = 10003
            Me.grbTotal.TabStop = False
            '
            'txtDiferencia
            '
            Me.txtDiferencia.Enabled = False
            Me.txtDiferencia.Location = New System.Drawing.Point(498, 23)
            Me.txtDiferencia.Name = "txtDiferencia"
            Me.txtDiferencia.Size = New System.Drawing.Size(120, 20)
            Me.txtDiferencia.TabIndex = 10006
            Me.txtDiferencia.TabStop = False
            '
            'txtMovement
            '
            Me.txtMovement.Enabled = False
            Me.txtMovement.Location = New System.Drawing.Point(264, 23)
            Me.txtMovement.Name = "txtMovement"
            Me.txtMovement.Size = New System.Drawing.Size(120, 20)
            Me.txtMovement.TabIndex = 10005
            Me.txtMovement.TabStop = False
            '
            'txtTotalPayment
            '
            Me.txtTotalPayment.Enabled = False
            Me.txtTotalPayment.Location = New System.Drawing.Point(62, 23)
            Me.txtTotalPayment.Name = "txtTotalPayment"
            Me.txtTotalPayment.Size = New System.Drawing.Size(120, 20)
            Me.txtTotalPayment.TabIndex = 10004
            Me.txtTotalPayment.TabStop = False
            '
            'lblTotalPayment
            '
            Me.lblTotalPayment.AutoSize = True
            Me.lblTotalPayment.Location = New System.Drawing.Point(10, 25)
            Me.lblTotalPayment.Name = "lblTotalPayment"
            Me.lblTotalPayment.Size = New System.Drawing.Size(40, 13)
            Me.lblTotalPayment.TabIndex = 12
            Me.lblTotalPayment.Text = "Pagos:"
            '
            'Label17
            '
            Me.Label17.AutoSize = True
            Me.Label17.Location = New System.Drawing.Point(193, 25)
            Me.Label17.Name = "Label17"
            Me.Label17.Size = New System.Drawing.Size(64, 13)
            Me.Label17.TabIndex = 13
            Me.Label17.Text = "Movimiento:"
            '
            'Label18
            '
            Me.Label18.AutoSize = True
            Me.Label18.Location = New System.Drawing.Point(431, 25)
            Me.Label18.Name = "Label18"
            Me.Label18.Size = New System.Drawing.Size(58, 13)
            Me.Label18.TabIndex = 14
            Me.Label18.Text = "Diferencia:"
            '
            'grbButton
            '
            Me.grbButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grbButton.Controls.Add(Me.cmdSave)
            Me.grbButton.Controls.Add(Me.cmdModify)
            Me.grbButton.Controls.Add(Me.cmdDelete)
            Me.grbButton.Controls.Add(Me.cmdAdd)
            Me.grbButton.Location = New System.Drawing.Point(541, 207)
            Me.grbButton.Name = "grbButton"
            Me.grbButton.Size = New System.Drawing.Size(88, 177)
            Me.grbButton.TabIndex = 10002
            Me.grbButton.TabStop = False
            '
            'cmdSave
            '
            Me.cmdSave.Location = New System.Drawing.Point(6, 94)
            Me.cmdSave.Name = "cmdSave"
            Me.cmdSave.Size = New System.Drawing.Size(75, 23)
            Me.cmdSave.TabIndex = 18
            Me.cmdSave.Text = "Guardar"
            '
            'cmdModify
            '
            Me.cmdModify.Location = New System.Drawing.Point(6, 65)
            Me.cmdModify.Name = "cmdModify"
            Me.cmdModify.Size = New System.Drawing.Size(75, 23)
            Me.cmdModify.TabIndex = 17
            Me.cmdModify.Text = "Modificar"
            '
            'cmdDelete
            '
            Me.cmdDelete.Location = New System.Drawing.Point(6, 123)
            Me.cmdDelete.Name = "cmdDelete"
            Me.cmdDelete.Size = New System.Drawing.Size(75, 23)
            Me.cmdDelete.TabIndex = 19
            Me.cmdDelete.Text = "Eliminar"
            '
            'cmdAdd
            '
            Me.cmdAdd.Location = New System.Drawing.Point(7, 36)
            Me.cmdAdd.Name = "cmdAdd"
            Me.cmdAdd.Size = New System.Drawing.Size(75, 23)
            Me.cmdAdd.TabIndex = 16
            Me.cmdAdd.Text = "Adicionar"
            '
            'grdMovDocument
            '
            Me.grdMovDocument.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdMovDocument.CaptionText = "Asientos"
            Me.grdMovDocument.DataMember = ""
            Me.grdMovDocument.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdMovDocument.Location = New System.Drawing.Point(1, 207)
            Me.grdMovDocument.Name = "grdMovDocument"
            Me.grdMovDocument.ReadOnly = True
            Me.grdMovDocument.Size = New System.Drawing.Size(534, 177)
            Me.grdMovDocument.TabIndex = 10
            Me.grdMovDocument.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            Me.grdMovDocument.TabStop = False
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.AllowSorting = False
            Me.DataGridTableStyle2.DataGrid = Me.grdMovDocument
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn20, Me.DataGridTextBoxColumn19, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn22, Me.DataGridTextBoxColumn23, Me.DataGridTextBoxColumn24, Me.dgtcDocumento, Me.dgtcNombreTercero})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle2.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "ID"
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.Width = 0
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.Width = 0
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.Width = 0
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.Width = 0
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.Width = 0
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.Width = 0
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.Width = 0
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.Width = 0
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "C"
            Me.DataGridTextBoxColumn10.Width = 30
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "u"
            Me.DataGridTextBoxColumn11.Width = 30
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "e"
            Me.DataGridTextBoxColumn12.Width = 30
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "n"
            Me.DataGridTextBoxColumn13.Width = 30
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "ta"
            Me.DataGridTextBoxColumn14.Width = 30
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
            Me.DataGridTextBoxColumn18.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.HeaderText = "Valor"
            Me.DataGridTextBoxColumn18.Width = 0
            '
            'DataGridTextBoxColumn20
            '
            Me.DataGridTextBoxColumn20.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn20.FormatInfo = Nothing
            Me.DataGridTextBoxColumn20.HeaderText = "Débito"
            Me.DataGridTextBoxColumn20.Width = 80
            '
            'DataGridTextBoxColumn19
            '
            Me.DataGridTextBoxColumn19.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn19.FormatInfo = Nothing
            Me.DataGridTextBoxColumn19.HeaderText = "Crédito"
            Me.DataGridTextBoxColumn19.Width = 80
            '
            'DataGridTextBoxColumn21
            '
            Me.DataGridTextBoxColumn21.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn21.FormatInfo = Nothing
            Me.DataGridTextBoxColumn21.HeaderText = "Base"
            Me.DataGridTextBoxColumn21.Width = 80
            '
            'DataGridTextBoxColumn22
            '
            Me.DataGridTextBoxColumn22.Format = ""
            Me.DataGridTextBoxColumn22.FormatInfo = Nothing
            Me.DataGridTextBoxColumn22.HeaderText = "Detalle"
            Me.DataGridTextBoxColumn22.Width = 120
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Format = ""
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.Width = 0
            '
            'DataGridTextBoxColumn24
            '
            Me.DataGridTextBoxColumn24.Format = ""
            Me.DataGridTextBoxColumn24.FormatInfo = Nothing
            Me.DataGridTextBoxColumn24.Width = 0
            '
            'dgtcDocumento
            '
            Me.dgtcDocumento.Format = ""
            Me.dgtcDocumento.FormatInfo = Nothing
            Me.dgtcDocumento.Width = 0
            '
            'dgtcNombreTercero
            '
            Me.dgtcNombreTercero.Format = ""
            Me.dgtcNombreTercero.FormatInfo = Nothing
            Me.dgtcNombreTercero.Width = 0
            '
            'cmdCancel
            '
            Me.cmdCancel.Location = New System.Drawing.Point(547, 460)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(75, 23)
            Me.cmdCancel.TabIndex = 21
            Me.cmdCancel.Text = "Cancelar"
            '
            'cmdAcept
            '
            Me.cmdAcept.Location = New System.Drawing.Point(466, 460)
            Me.cmdAcept.Name = "cmdAcept"
            Me.cmdAcept.Size = New System.Drawing.Size(75, 23)
            Me.cmdAcept.TabIndex = 20
            Me.cmdAcept.Text = "Aceptar"
            '
            'grbDetalle
            '
            Me.grbDetalle.Controls.Add(Me.optCredito)
            Me.grbDetalle.Controls.Add(Me.txtAuxiliar)
            Me.grbDetalle.Controls.Add(Me.txtSub)
            Me.grbDetalle.Controls.Add(Me.txtGreater)
            Me.grbDetalle.Controls.Add(Me.txtGroup)
            Me.grbDetalle.Controls.Add(Me.txtClass)
            Me.grbDetalle.Controls.Add(Me.Label2)
            Me.grbDetalle.Controls.Add(Me.txtThirdPartyName)
            Me.grbDetalle.Controls.Add(Me.cboCostCenter)
            Me.grbDetalle.Controls.Add(Me.lblAccountName)
            Me.grbDetalle.Controls.Add(Me.txtDetail)
            Me.grbDetalle.Controls.Add(Me.Label15)
            Me.grbDetalle.Controls.Add(Me.txtBase)
            Me.grbDetalle.Controls.Add(Me.txtValue)
            Me.grbDetalle.Controls.Add(Me.Label14)
            Me.grbDetalle.Controls.Add(Me.Label13)
            Me.grbDetalle.Controls.Add(Me.lblThird)
            Me.grbDetalle.Controls.Add(Me.cmdFindThird)
            Me.grbDetalle.Controls.Add(Me.Label12)
            Me.grbDetalle.Controls.Add(Me.txtThirdParty)
            Me.grbDetalle.Controls.Add(Me.lblDoc)
            Me.grbDetalle.Controls.Add(Me.optDebito)
            Me.grbDetalle.Controls.Add(Me.cmdFindAccount)
            Me.grbDetalle.Controls.Add(Me.Label8)
            Me.grbDetalle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.grbDetalle.Location = New System.Drawing.Point(1, 50)
            Me.grbDetalle.Name = "grbDetalle"
            Me.grbDetalle.Size = New System.Drawing.Size(632, 151)
            Me.grbDetalle.TabIndex = 10001
            Me.grbDetalle.TabStop = False
            '
            'optCredito
            '
            Me.optCredito.Location = New System.Drawing.Point(508, 16)
            Me.optCredito.Name = "optCredito"
            Me.optCredito.Size = New System.Drawing.Size(59, 24)
            Me.optCredito.TabIndex = 8
            Me.optCredito.TabStop = True
            Me.optCredito.Text = "Crédito"
            '
            'txtAuxiliar
            '
            Me.txtAuxiliar.Location = New System.Drawing.Point(160, 15)
            Me.txtAuxiliar.MaxLength = 10
            Me.txtAuxiliar.Name = "txtAuxiliar"
            Me.txtAuxiliar.Size = New System.Drawing.Size(114, 20)
            Me.txtAuxiliar.TabIndex = 5
            '
            'txtSub
            '
            Me.txtSub.Location = New System.Drawing.Point(136, 15)
            Me.txtSub.MaxLength = 2
            Me.txtSub.Name = "txtSub"
            Me.txtSub.Size = New System.Drawing.Size(24, 20)
            Me.txtSub.TabIndex = 4
            '
            'txtGreater
            '
            Me.txtGreater.Location = New System.Drawing.Point(112, 15)
            Me.txtGreater.MaxLength = 2
            Me.txtGreater.Name = "txtGreater"
            Me.txtGreater.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater.TabIndex = 3
            '
            'txtGroup
            '
            Me.txtGroup.Location = New System.Drawing.Point(96, 15)
            Me.txtGroup.MaxLength = 1
            Me.txtGroup.Name = "txtGroup"
            Me.txtGroup.Size = New System.Drawing.Size(16, 20)
            Me.txtGroup.TabIndex = 2
            '
            'txtClass
            '
            Me.txtClass.Location = New System.Drawing.Point(80, 15)
            Me.txtClass.MaxLength = 1
            Me.txtClass.Name = "txtClass"
            Me.txtClass.Size = New System.Drawing.Size(16, 20)
            Me.txtClass.TabIndex = 1
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(310, 70)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(47, 13)
            Me.Label2.TabIndex = 28
            Me.Label2.Text = "Nombre:"
            '
            'txtThirdPartyName
            '
            Me.txtThirdPartyName.Location = New System.Drawing.Point(386, 67)
            Me.txtThirdPartyName.MaxLength = 100
            Me.txtThirdPartyName.Name = "txtThirdPartyName"
            Me.txtThirdPartyName.Size = New System.Drawing.Size(230, 20)
            Me.txtThirdPartyName.TabIndex = 11
            '
            'cboCostCenter
            '
            Me.cboCostCenter.DropDownWidth = 300
            Me.cboCostCenter.Location = New System.Drawing.Point(386, 93)
            Me.cboCostCenter.Name = "cboCostCenter"
            Me.cboCostCenter.Size = New System.Drawing.Size(230, 21)
            Me.cboCostCenter.TabIndex = 13
            '
            'lblAccountName
            '
            Me.lblAccountName.AutoSize = True
            Me.lblAccountName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAccountName.Location = New System.Drawing.Point(87, 32)
            Me.lblAccountName.Name = "lblAccountName"
            Me.lblAccountName.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName.TabIndex = 26
            '
            'txtDetail
            '
            Me.txtDetail.Location = New System.Drawing.Point(80, 67)
            Me.txtDetail.MaxLength = 300
            Me.txtDetail.Multiline = True
            Me.txtDetail.Name = "txtDetail"
            Me.txtDetail.Size = New System.Drawing.Size(223, 38)
            Me.txtDetail.TabIndex = 12
            '
            'Label15
            '
            Me.Label15.AutoSize = True
            Me.Label15.Location = New System.Drawing.Point(11, 70)
            Me.Label15.Name = "Label15"
            Me.Label15.Size = New System.Drawing.Size(66, 13)
            Me.Label15.TabIndex = 21
            Me.Label15.Text = "Descripción:"
            '
            'txtBase
            '
            Me.txtBase.Location = New System.Drawing.Point(80, 111)
            Me.txtBase.MaxLength = 15
            Me.txtBase.Name = "txtBase"
            Me.txtBase.Size = New System.Drawing.Size(96, 20)
            Me.txtBase.TabIndex = 14
            Me.txtBase.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtValue
            '
            Me.txtValue.Location = New System.Drawing.Point(386, 120)
            Me.txtValue.MaxLength = 20
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(96, 20)
            Me.txtValue.TabIndex = 15
            Me.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label14
            '
            Me.Label14.AutoSize = True
            Me.Label14.Location = New System.Drawing.Point(11, 114)
            Me.Label14.Name = "Label14"
            Me.Label14.Size = New System.Drawing.Size(31, 13)
            Me.Label14.TabIndex = 18
            Me.Label14.Text = "Base"
            '
            'Label13
            '
            Me.Label13.AutoSize = True
            Me.Label13.Location = New System.Drawing.Point(310, 123)
            Me.Label13.Name = "Label13"
            Me.Label13.Size = New System.Drawing.Size(31, 13)
            Me.Label13.TabIndex = 17
            Me.Label13.Text = "Valor"
            '
            'lblThird
            '
            Me.lblThird.AutoSize = True
            Me.lblThird.Location = New System.Drawing.Point(239, 72)
            Me.lblThird.Name = "lblThird"
            Me.lblThird.Size = New System.Drawing.Size(0, 13)
            Me.lblThird.TabIndex = 15
            '
            'cmdFindThird
            '
            Me.cmdFindThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird.Location = New System.Drawing.Point(278, 39)
            Me.cmdFindThird.Name = "cmdFindThird"
            Me.cmdFindThird.Size = New System.Drawing.Size(24, 23)
            Me.cmdFindThird.TabIndex = 10
            Me.cmdFindThird.Text = "..."
            '
            'Label12
            '
            Me.Label12.AutoSize = True
            Me.Label12.Location = New System.Drawing.Point(310, 96)
            Me.Label12.Name = "Label12"
            Me.Label12.Size = New System.Drawing.Size(68, 13)
            Me.Label12.TabIndex = 11
            Me.Label12.Text = "Centro Costo"
            '
            'txtThirdParty
            '
            Me.txtThirdParty.Enabled = False
            Me.txtThirdParty.Location = New System.Drawing.Point(80, 41)
            Me.txtThirdParty.Name = "txtThirdParty"
            Me.txtThirdParty.Size = New System.Drawing.Size(193, 20)
            Me.txtThirdParty.TabIndex = 9
            '
            'lblDoc
            '
            Me.lblDoc.AutoSize = True
            Me.lblDoc.Location = New System.Drawing.Point(11, 44)
            Me.lblDoc.Name = "lblDoc"
            Me.lblDoc.Size = New System.Drawing.Size(47, 13)
            Me.lblDoc.TabIndex = 9
            Me.lblDoc.Text = "Tercero:"
            '
            'optDebito
            '
            Me.optDebito.Location = New System.Drawing.Point(390, 15)
            Me.optDebito.Name = "optDebito"
            Me.optDebito.Size = New System.Drawing.Size(55, 24)
            Me.optDebito.TabIndex = 7
            Me.optDebito.TabStop = True
            Me.optDebito.Text = "Débito"
            '
            'cmdFindAccount
            '
            Me.cmdFindAccount.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount.Location = New System.Drawing.Point(279, 14)
            Me.cmdFindAccount.Name = "cmdFindAccount"
            Me.cmdFindAccount.Size = New System.Drawing.Size(24, 23)
            Me.cmdFindAccount.TabIndex = 6
            Me.cmdFindAccount.Text = "..."
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(11, 18)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(44, 13)
            Me.Label8.TabIndex = 0
            Me.Label8.Text = "Cuenta:"
            '
            'frmNotesSettlements
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(636, 487)
            Me.Controls.Add(Me.grbDetalle)
            Me.Controls.Add(Me.cmdAcept)
            Me.Controls.Add(Me.cmdCancel)
            Me.Controls.Add(Me.grbButton)
            Me.Controls.Add(Me.grbTotal)
            Me.Controls.Add(Me.grdMovDocument)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmNotesSettlements"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Movimiento Contable"
            Me.Controls.SetChildIndex(Me.grdMovDocument, 0)
            Me.Controls.SetChildIndex(Me.grbTotal, 0)
            Me.Controls.SetChildIndex(Me.grbButton, 0)
            Me.Controls.SetChildIndex(Me.cmdCancel, 0)
            Me.Controls.SetChildIndex(Me.cmdAcept, 0)
            Me.Controls.SetChildIndex(Me.grbDetalle, 0)
            Me.grbTotal.ResumeLayout(False)
            Me.grbTotal.PerformLayout()
            Me.grbButton.ResumeLayout(False)
            CType(Me.grdMovDocument, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grbDetalle.ResumeLayout(False)
            Me.grbDetalle.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "VARIABLES"
        Private mdecAmount As Decimal = 0
        Private mintConceptID As Integer
        Private mIntCostCenter As Integer
        Private mintAccountCharacteristicID As Integer = 0
        Private mdecBase As Decimal = 0
        Private mintAccountingDocumentID As Integer
        Private mintCountID As Integer
        Private mintAccountID As Integer
        Private mintThirdPartyID As Integer
        Private mdsContab As New DataSet
        Private mstrThirdPartyName As String
        Private mstrThirdPartyDocument As String
        Private mintADocumentID As Integer

        Private mdecPaymentValue As Decimal
        Private mdecTotalMovement As Decimal
        Private mdecContabValue As Decimal = 0
        Private mdecTRM As Decimal
#End Region

#Region "PROPERTIES"
        Public Property ADocumentID() As Integer
            Get
                Return mintADocumentID
            End Get
            Set(ByVal Value As Integer)
                mintADocumentID = Value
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

        Public Property ThirdPartyID() As Integer
            Get
                Return mintThirdPartyID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyID = Value
            End Set
        End Property

        Public Property ThirdPartyName() As String
            Get
                Return mstrThirdPartyName
            End Get
            Set(ByVal Value As String)
                mstrThirdPartyName = Value
            End Set
        End Property

        Public Property ThirdPartyDocument() As String
            Get
                Return mstrThirdPartyDocument
            End Get
            Set(ByVal Value As String)
                mstrThirdPartyDocument = Value
            End Set
        End Property

        Public Property PaymentValue() As Decimal
            Get
                Return mdecPaymentValue
            End Get
            Set(ByVal Value As Decimal)
                mdecPaymentValue = Value
            End Set
        End Property


        Public Property AccountingDocumentID() As Integer
            Get
                Return mintAccountingDocumentID
            End Get
            Set(ByVal Value As Integer)
                mintAccountingDocumentID = Value
            End Set
        End Property

        Public Property ConceptID() As Integer
            Get
                Return mintConceptID
            End Get
            Set(ByVal Value As Integer)
                mintConceptID = Value
            End Set
        End Property

        Public Property CostCenter() As Integer
            Get
                Return mIntCostCenter
            End Get
            Set(ByVal Value As Integer)
                mIntCostCenter = Value
            End Set
        End Property

        Public Property Base() As Decimal
            Get
                Return mdecBase
            End Get
            Set(ByVal Value As Decimal)
                mdecBase = Value
            End Set
        End Property

        Public Property Amount() As Decimal
            Get
                Return mdecAmount
            End Get
            Set(ByVal Value As Decimal)
                mdecAmount = Value
            End Set
        End Property

        Public Property ContabValue() As Decimal
            Get
                Return mdecContabValue
            End Get
            Set(ByVal Value As Decimal)
                mdecContabValue = Value
            End Set
        End Property

        Public Property ContabDataset() As DataSet
            Get
                Return mdsContab
            End Get
            Set(ByVal Value As DataSet)
                mdsContab = Value
            End Set
        End Property
#End Region

#Region "TOOLBAR"
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex
                Case 0 'Primero
                    'Call gFirstitem(Me.grdListMovement)
                Case 1 'Anterior
                    'Call gPrevItem(Me.grdListMovement)
                Case 2 'Siguiente
                    'Call gNextItem(Me.grdListMovement, mintRowCount)
                Case 3 'Ultimo
                    'Call gLastItem(Me.grdListMovement, mintRowCount)
                Case 4 'Buscar

                Case 5 'Nuevo
                    'Call NewDocument()
                Case 6 'Editar
                    Call EditDocument()
                Case 7 'Grabar
                    'Call SaveDocument()
                Case 8 'Deshacer
                    ' Call CancelEdition()
                Case 9 'Eliminar
                    'Call DeleteDocument()
                Case 10 'Salir
                    Me.Close()
            End Select

        End Sub
#End Region

        Private Sub frmEditSettlement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.txtClass.TabIndex = 0

            Me.txtValue.Text = Format(Math.Abs(Me.PaymentValue + Me.Amount), "###,###,###.##")
            txtMovement.Text = 0.0
            Me.txtTotalPayment.Text = Me.PaymentValue
            Me.txtThirdPartyName.Text = Me.ThirdPartyName
            Me.txtThirdParty.Text = Me.ThirdPartyDocument

            mLoadCenterCost()
            ResetControls()
            'LoadAccounts(Me.ConceptID)
            If IsNothing(Me.ContabDataset) = False Then
                If Me.ContabDataset.Tables(0).Rows.Count > 0 Then
                    StyleConcepts(Me.ContabDataset)
                    CalcTotal()
                End If
            End If
        End Sub

        Private Sub ResetControls()
            Me.txtTotalPayment.Enabled = False
            Me.txtBase.Enabled = False
            Me.txtDetail.Enabled = True
            Me.txtValue.Enabled = True
            Me.cboCostCenter.Enabled = False
            Me.optCredito.Enabled = False
            Me.optDebito.Enabled = False
        End Sub

        Private Sub EditDocument()

        End Sub

        Private Sub mLoadCenterCost()
            Dim objCenterCost As New CostCenters.clsCostCenters
            Dim dsCenterCost As DataSet

            Try
                With objCenterCost
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyID = 0
                    .Code = ""
                    .Name = ""
                    dsCenterCost = .List
                End With

                RemoveHandler cboCostCenter.SelectedIndexChanged, AddressOf cboCostCenter_SelectedIndexChanged
                Me.cboCostCenter.DataSource = Nothing
                Me.cboCostCenter.Items.Clear()
                Me.cboCostCenter.DataSource = dsCenterCost.Tables(0)
                Me.cboCostCenter.DisplayMember = "Code"
                Me.cboCostCenter.ValueMember = "ID"
                AddHandler cboCostCenter.SelectedIndexChanged, AddressOf cboCostCenter_SelectedIndexChanged

                Me.cboCostCenter.SelectedIndex = 0

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objCenterCost = Nothing
            End Try
        End Sub

        Private Sub LoadAccountInToDataSet(ByVal intAccountID As Integer)
            Dim objAccounts As New Accounts.clsAccounts
            Dim dsAccounts As DataSet
            Dim drDataRow As DataRow

            Try
                With objAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyID = gintTravelAgencyID
                    .ID = intAccountID
                    .AccountCode = ""
                    .Name = ""
                    .Load()

                    drDataRow = mdsContab.Tables(0).NewRow
                    drDataRow.Item("ID") = .ID
                    drDataRow.Item("CompanyID") = gintCompanyID
                    drDataRow.Item("AgencyBranchID") = gintTravelAgencyBranchID
                    drDataRow.Item("DocumentID") = Me.AccountingDocumentID
                    drDataRow.Item("DocumentNumber") = 0
                    drDataRow.Item("Date") = Date.Now
                    drDataRow.Item("Month") = Month(Date.Now)
                    drDataRow.Item("Year") = Year(Date.Now)
                    drDataRow.Item("AccountID") = intAccountID
                    drDataRow.Item("AccountClass") = .AccountClass
                    drDataRow.Item("AccountGroup") = .AccountGroup
                    drDataRow.Item("AccountGreater") = .AccountGreater
                    drDataRow.Item("SubAccount") = .SubAccount
                    drDataRow.Item("Nit") = txtThirdParty.Text
                    drDataRow.Item("ThirdPartyName") = txtThirdPartyName.Text
                    If Not IsNothing(objAccounts.AuxiliarAccount) Then
                        drDataRow.Item("AuxiliarAccount") = .AuxiliarAccount
                    Else
                        drDataRow.Item("AuxiliarAccount") = ""
                    End If

                    Select Case .ThirdParty()
                        Case 0
                            drDataRow.Item("ThirdPartyID") = 0
                        Case Else
                            drDataRow.Item("ThirdPartyID") = Me.ThirdPartyID
                    End Select

                    ''''  manuel
                    If .AccountCharacteristicID > 0 Then
                        drDataRow.Item("ThirdPartyID") = Me.ThirdPartyID
                    End If

                    Select Case .CostCenter
                        Case 0
                            drDataRow.Item("CenterCostID") = 0
                        Case Else
                            drDataRow.Item("CenterCostID") = Me.cboCostCenter.SelectedValue
                    End Select

                    ''''''''''''''''''''''''''''''''''''''''''''''''''''''
                    If Me.TRM = 0 Then
                        drDataRow.Item("Value") = CDec(Me.txtValue.Text)
                    Else
                        drDataRow.Item("Value") = CDec(Me.txtValue.Text) * Me.TRM 'SR 28112005
                    End If


                    If Me.optCredito.Checked = True Then
                        drDataRow.Item("MovementType") = "C"
                        If Me.TRM = 0 Then
                            drDataRow.Item("Credit") = CDec(Me.txtValue.Text)
                        Else
                            drDataRow.Item("Credit") = CDec(Me.txtValue.Text) * Me.TRM
                        End If
                        drDataRow.Item("Debit") = 0.0
                    End If

                    If Me.optDebito.Checked = True Then
                        drDataRow.Item("MovementType") = "D"
                        drDataRow.Item("Credit") = 0.0
                        If Me.TRM = 0 Then
                            drDataRow.Item("Debit") = CDec(Me.txtValue.Text)
                        Else
                            drDataRow.Item("Debit") = CDec(Me.txtValue.Text) * Me.TRM 'SR 28112005
                        End If
                    End If

                    If Me.TRM = 0 Then
                        drDataRow.Item("Base") = CDec(Me.txtBase.Text)
                    Else
                        drDataRow.Item("Base") = CDec(Me.txtBase.Text) * Me.TRM
                    End If
                    drDataRow.Item("Detail") = Me.txtDetail.Text
                    drDataRow.Item("Closed") = 0
                    drDataRow.Item("TransactionID") = 0
                    mdsContab.Tables(0).Rows.Add(drDataRow)
                    StyleConcepts(mdsContab)
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objAccounts = Nothing
            End Try
        End Sub

        Private Function LoadAccounts(ByVal mintConceptID As Integer)
            Dim objAccounts As New Treasury.clsConcepts
            Dim dsAccounts As New DataSet
            Dim drDataRow As DataRow
            Dim intIndex As Integer = 0
            Try
                objAccounts.UdlFileName = gstrBackOfficeUDLName
                objAccounts.ID = mintConceptID

                SetControlsInitialMove(objAccounts.ListAccountsOfConcept)

            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                objAccounts = Nothing
                dsAccounts = Nothing
            End Try
        End Function

        Private Sub SetControlsInitialMove(ByVal dsAccounts As DataSet)
            Dim drDataRow As DataRow
            Dim intIndex As Integer

            If IsNothing(dsAccounts) = False Then
                If dsAccounts.Tables(0).Rows.Count > 0 Then
                    For intIndex = 0 To dsAccounts.Tables(0).Rows.Count - 1

                        drDataRow = mdsContab.Tables(0).NewRow
                        drDataRow.Item("ID") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountID"), Integer)
                        drDataRow.Item("CompanyID") = gintCompanyID
                        drDataRow.Item("AgencyBranchID") = gintTravelAgencyBranchID
                        drDataRow.Item("DocumentID") = 5
                        drDataRow.Item("DocumentNumber") = 0
                        drDataRow.Item("Date") = Date.Now
                        drDataRow.Item("Month") = Month(Date.Now)
                        drDataRow.Item("Year") = Year(Date.Now)
                        drDataRow.Item("AccountID") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountID"), Integer)
                        drDataRow.Item("AccountClass") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountClass"), String)
                        drDataRow.Item("AccountGroup") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountGroup"), String)
                        drDataRow.Item("AccountGreater") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountGreater"), String)
                        drDataRow.Item("SubAccount") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("SubAccount"), String)
                        drDataRow.Item("AuxiliarAccount") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("AuxiliarAccount"), String)

                        Select Case CType(dsAccounts.Tables(0).Rows(intIndex).Item("ThirdParty"), Integer)
                            Case 0
                                drDataRow.Item("ThirdPartyID") = 0
                            Case Else
                                drDataRow.Item("ThirdPartyID") = Me.ThirdPartyID
                        End Select

                        Select Case CType(dsAccounts.Tables(0).Rows(intIndex).Item("CostCenter"), Integer)
                            Case 0
                                drDataRow.Item("CenterCostID") = 0
                            Case Else
                                Me.cboCostCenter.Enabled = True
                                drDataRow.Item("CenterCostID") = Me.cboCostCenter.SelectedValue
                        End Select

                        drDataRow.Item("MovementType") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("CountableNature"), String)
                        Select Case CType(dsAccounts.Tables(0).Rows(intIndex).Item("CountableNature"), String)
                            Case "C"
                                Me.optCredito.Enabled = True
                                Me.optCredito.Checked = True
                            Case "D"
                                Me.optDebito.Enabled = True
                                Me.optDebito.Checked = True
                        End Select

                        Me.txtValue.Text = 0
                        drDataRow.Item("Value") = CType(Me.txtValue.Text, Decimal)

                        Select Case CType(dsAccounts.Tables(0).Rows(intIndex).Item("CountableNature"), String)
                            Case "C"
                                drDataRow.Item("Credit") = CType(Me.txtValue.Text, Decimal)
                                drDataRow.Item("Debit") = 0  'CType(dsAccounts.Tables(0).Rows(intIndex).Item("Value"), Decimal)
                            Case "D"
                                drDataRow.Item("Debit") = 0  'CType(dsAccounts.Tables(0).Rows(intIndex).Item("Value"), Decimal)
                                drDataRow.Item("Credit") = CType(Me.txtValue.Text, Decimal)
                        End Select

                        'Base()
                        Select Case CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountCharacteristicID"), Integer)
                            Case 0
                                drDataRow.Item("Base") = 0
                            Case Else
                                Me.txtBase.Enabled = True
                                Me.txtBase.Text = 0
                                drDataRow.Item("Base") = CType(Me.txtBase.Text, Decimal)
                        End Select

                        drDataRow.Item("Detail") = Me.txtDetail.Text
                        drDataRow.Item("Closed") = 0
                        drDataRow.Item("TransactionID") = 0

                        mdsContab.Tables(0).Rows.Add(drDataRow)
                    Next
                End If
            End If

            StyleConcepts(mdsContab)
        End Sub

        Private Sub InitialContabMove(ByVal dsAccounts As DataSet)
            Dim drDataRow As DataRow
            Dim intIndex As Integer

            If IsNothing(dsAccounts) = False Then
                If dsAccounts.Tables(0).Rows.Count > 0 Then
                    For intIndex = 0 To dsAccounts.Tables(0).Rows.Count - 1

                        drDataRow = mdsContab.Tables(0).NewRow
                        drDataRow.Item("ID") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountID"), Integer)
                        drDataRow.Item("CompanyID") = gintCompanyID
                        drDataRow.Item("AgencyBranchID") = gintTravelAgencyBranchID
                        drDataRow.Item("DocumentID") = 5
                        drDataRow.Item("DocumentNumber") = 0
                        drDataRow.Item("Date") = Date.Now
                        drDataRow.Item("Month") = Month(Date.Now)
                        drDataRow.Item("Year") = Year(Date.Now)
                        drDataRow.Item("AccountID") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountID"), Integer)
                        drDataRow.Item("AccountClass") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountClass"), String)
                        drDataRow.Item("AccountGroup") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountGroup"), String)
                        drDataRow.Item("AccountGreater") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountGreater"), String)
                        drDataRow.Item("SubAccount") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("SubAccount"), String)
                        drDataRow.Item("AuxiliarAccount") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("AuxiliarAccount"), String)

                        Select Case CType(dsAccounts.Tables(0).Rows(intIndex).Item("ThirdParty"), Integer)
                            Case 0
                                drDataRow.Item("ThirdPartyID") = 0
                            Case Else
                                drDataRow.Item("ThirdPartyID") = Me.ThirdPartyID
                        End Select

                        Select Case CType(dsAccounts.Tables(0).Rows(intIndex).Item("CostCenter"), Integer)
                            Case 0
                                Me.cboCostCenter.Enabled = False
                                drDataRow.Item("CenterCostID") = 0
                            Case Else
                                Me.cboCostCenter.Enabled = True
                                drDataRow.Item("CenterCostID") = Me.cboCostCenter.SelectedValue
                        End Select

                        drDataRow.Item("MovementType") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("CountableNature"), String)
                        Select Case CType(dsAccounts.Tables(0).Rows(intIndex).Item("CountableNature"), String)
                            Case "C"
                                Me.optCredito.Enabled = True
                                Me.optCredito.Checked = True
                            Case "D"
                                Me.optDebito.Enabled = True
                                Me.optDebito.Checked = True
                        End Select

                        Me.txtValue.Text = 0
                        drDataRow.Item("Value") = CType(Me.txtValue.Text, Decimal)

                        Select Case CType(dsAccounts.Tables(0).Rows(intIndex).Item("CountableNature"), String)
                            Case "C"
                                drDataRow.Item("Credit") = CType(Me.txtValue.Text, Decimal)
                                drDataRow.Item("Debit") = 0  'CType(dsAccounts.Tables(0).Rows(intIndex).Item("Value"), Decimal)
                            Case "D"
                                drDataRow.Item("Debit") = 0  'CType(dsAccounts.Tables(0).Rows(intIndex).Item("Value"), Decimal)
                                drDataRow.Item("Credit") = CType(Me.txtValue.Text, Decimal)
                        End Select

                        'Base()
                        Select Case CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountCharacteristicID"), Integer)
                            Case 0
                                drDataRow.Item("Base") = 0
                            Case Else
                                Me.txtBase.Enabled = True
                                Me.txtBase.Text = 0
                                drDataRow.Item("Base") = CType(Me.txtBase.Text, Decimal)
                        End Select

                        drDataRow.Item("Detail") = Me.txtDetail.Text
                        drDataRow.Item("Closed") = 0
                        drDataRow.Item("TransactionID") = 0

                        mdsContab.Tables(0).Rows.Add(drDataRow)
                    Next
                End If
            End If

            StyleConcepts(mdsContab)
        End Sub

        Private Function StyleConcepts(ByVal mdsDaset As DataSet)
            Me.grdMovDocument.Refresh()
            Me.grdMovDocument.DataSource = mdsDaset.Tables(0)
            Me.grdMovDocument.TableStyles(0).MappingName = mdsDaset.Tables(0).TableName
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(1).MappingName = "CompanyID"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(2).MappingName = "AgencyBranchID"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(3).MappingName = "DocumentID"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(4).MappingName = "DocumentNumber"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(5).MappingName = "Date"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(6).MappingName = "Month"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(7).MappingName = "Year"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(8).MappingName = "AccountID"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(9).MappingName = "AccountClass"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(10).MappingName = "AccountGroup"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(11).MappingName = "AccountGreater"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(12).MappingName = "SubAccount"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(13).MappingName = "AuxiliarAccount"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(14).MappingName = "ThirdPartyID"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(15).MappingName = "CenterCostID"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(16).MappingName = "MovementType"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(17).MappingName = "Value"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(18).MappingName = "Debit"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(19).MappingName = "Credit"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(20).MappingName = "Base"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(21).MappingName = "Detail"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(22).MappingName = "Closed"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(23).MappingName = "TransactionID"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(24).MappingName = "Nit"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(25).MappingName = "ThirdPartyName"
        End Function

        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
            mdsContab.Tables(0).Rows.Clear()
            ' StyleConcepts(mdsContab)
            Me.Close()
        End Sub

        Private Sub cmdAcept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAcept.Click
            If Len(txtDiferencia.Text) > 0 Then
                If CType(txtDiferencia.Text, Decimal) = 0 Then
                    Me.Close()
                End If
                If CType(txtDiferencia.Text, Decimal) < 0 Then
                    MsgBox("¡El valor del movimiento supera el valor de la nota!")
                End If
                If CType(txtDiferencia.Text, Decimal) > 0 Then
                    MsgBox("¡El valor de la nota supera el movimiento!")
                End If
            Else
                MsgBox("¡Revise el valor de la nota!")
            End If

            If Len(Me.txtTotalPayment.Text) > 0 Then
                Me.ContabValue = CDec(Me.txtTotalPayment.Text)
            End If
        End Sub

        Private Sub cmdDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDelete.Click
            RemoveItem()
            CalcTotal()
        End Sub

        Private Sub RemoveItem()
            If mdsContab.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim actRow1 As Integer
                Dim drInvoice As DataRow
                actRow1 = Me.grdMovDocument.CurrentCell.RowNumber

                mdsContab.Tables(0).Rows.RemoveAt(actRow1)
                Call StyleConcepts(mdsContab)
            End If
        End Sub

#Region "BUSQUEDAS"

        Private Sub cmdFindThird_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            SearchCustomer()
        End Sub

        Private Sub SearchCustomer()
            Dim objSearch As New frmCustomerSearch
            Try
                objSearch.ThirdPartyTypeID = 0
                objSearch.SearchName = "Buscar un Tercero"
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    mintThirdPartyID = objSearch.ThridParty.ID
                    Me.txtThirdPartyName.Text = objSearch.ThridParty.FirstName
                    'Me.txtBeneficiary.Text = Me.txtFirstName.Text
                    Me.txtThirdParty.Text = objSearch.ThridParty.DocumentNumber
                Else
                    mintThirdPartyID = 0
                    Exit Sub
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Sub cmdFindThird_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindThird.Click
            SearchCustomer()
        End Sub

        Private Sub cmdFindAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindAccount.Click
            SearchAccount()
            If mintAccountID > 0 Then
                Call ResetControls()
                LoadAccountFromLeave(mintAccountID, "")
            End If
        End Sub
        Private Sub SearchAccount()
            Dim objAccountSearch As New frmAccountsSearch
            Dim objAccount As Accounts.clsAccounts

            objAccountSearch.ShowDialog()

            If objAccountSearch.OK = True Then
                objAccount = objAccountSearch.Account

                mintAccountID = objAccount.ID

                RemoveHandler txtAuxiliar.Leave, AddressOf txtAuxiliar_Leave

                Me.txtClass.Text = objAccount.AccountClass
                txtGroup.Text = objAccount.AccountGroup
                txtGreater.Text = objAccount.AccountGreater
                txtSub.Text = objAccount.SubAccount
                txtAuxiliar.Text = objAccount.AccountClass

                AddHandler txtAuxiliar.Leave, AddressOf txtAuxiliar_Leave



            End If

            objAccount = Nothing
            objAccountSearch = Nothing
        End Sub

        Private Sub Modify()
            If IsNothing(grdMovDocument.DataSource) = False Then
                If mdsContab.Tables(0).Rows.Count > 0 Then
                    LoadToModify(CType(grdMovDocument.Item(grdMovDocument.CurrentCell.RowNumber, 0), Integer))
                Else
                    MsgBox("¡No existen items en la lista para modificar!")
                End If
            End If
        End Sub

        Private Sub LoadToModify(ByVal intAccountID As Integer)
            Dim objAccounts As New Accounts.clsAccounts

            Try
                With objAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyID = gintTravelAgencyID
                    .ID = intAccountID
                    .AccountCode = ""
                    .Name = ""
                    .Load()

                    'Me.txtAccount.Text = "" & _
                    Me.txtClass.Text = CType(.AccountClass, String)
                    Me.txtGroup.Text = CType(.AccountGroup, String)
                    Me.txtGreater.Text = CType(.AccountGreater, String)
                    Me.txtSub.Text = CType(.SubAccount, String)
                    Me.txtAuxiliar.Text = CType(.AuxiliarAccount, String)

                    Select Case .ThirdParty()
                        Case 0
                            Me.cmdFindThird.Enabled = False
                            Me.txtThirdParty.Enabled = False
                        Case Else
                            Me.cmdFindThird.Enabled = True
                            Me.txtThirdParty.Enabled = True
                    End Select

                    Select Case .CostCenter
                        Case 0
                            Me.cboCostCenter.Enabled = False
                        Case Else
                            Me.cboCostCenter.Enabled = True
                            Me.cboCostCenter.SelectedItem = CType(grdMovDocument.Item(grdMovDocument.CurrentCell.RowNumber, 15), Integer)
                    End Select

                    Select Case .CountableNature
                        Case "C"
                            Me.optDebito.Enabled = True
                            Me.optCredito.Enabled = True
                            Me.optCredito.Checked = True
                        Case "D"
                            Me.optDebito.Enabled = True
                            Me.optCredito.Enabled = True
                            Me.optDebito.Checked = True
                    End Select

                    If Me.TRM = 0 Then
                        Me.txtValue.Text = CType(grdMovDocument.Item(grdMovDocument.CurrentCell.RowNumber, 17), Decimal)
                    Else
                        Me.txtValue.Text = CType(grdMovDocument.Item(grdMovDocument.CurrentCell.RowNumber, 17), Decimal) / Me.TRM
                    End If

                    Select Case .AccountCharacteristicID
                        Case 0
                            Me.txtBase.Enabled = False
                            Me.txtBase.Text = 0
                        Case Else
                            If Me.TRM = 0 Then
                                Me.txtBase.Enabled = True
                                Me.txtBase.Text = CType(grdMovDocument.Item(grdMovDocument.CurrentCell.RowNumber, 18), Decimal)
                            Else
                                Me.txtBase.Text = CType(grdMovDocument.Item(grdMovDocument.CurrentCell.RowNumber, 18), Decimal) / Me.TRM
                            End If
                    End Select
                    Me.txtThirdParty.Text = grdMovDocument.Item(grdMovDocument.CurrentCell.RowNumber, 24)
                    Me.txtThirdPartyName.Text = grdMovDocument.Item(grdMovDocument.CurrentCell.RowNumber, 25)
                    Me.txtDetail.Text = CType(grdMovDocument.Item(grdMovDocument.CurrentCell.RowNumber, 21), String)
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objAccounts = Nothing
            End Try
        End Sub

        Private Sub LoadAccount(ByVal intAccountID As Integer)

            'TODO ' AQUI REVISAR EL TERCERO CON CARACTERISTICA

            Dim objAccounts As New Accounts.clsAccounts

            Try
                With objAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyID = gintTravelAgencyID
                    .ID = intAccountID
                    .AccountCode = ""
                    .Name = ""
                    .Load()

                    'Me.txtAccount.Text = "" & _
                    Me.txtClass.Text = CType(.AccountClass, String)
                    Me.txtGroup.Text = CType(.AccountGroup, String)
                    Me.txtGreater.Text = CType(.AccountGreater, String)
                    Me.txtSub.Text = CType(.SubAccount, String)
                    Me.txtAuxiliar.Text = CType(.AuxiliarAccount, String)
                    Me.lblAccountName.Text = .Name

                    Select Case .ThirdParty()
                        Case 0
                            Me.cmdFindThird.Enabled = False
                            Me.txtThirdParty.Enabled = False
                        Case Else
                            Me.cmdFindThird.Enabled = True
                            Me.txtThirdParty.Enabled = True
                    End Select

                    Select Case .CostCenter
                        Case 0
                            Me.cboCostCenter.Enabled = False
                        Case Else
                            Me.cboCostCenter.Enabled = True
                    End Select

                    Select Case .CountableNature
                        Case "C"
                            Me.optDebito.Enabled = True
                            Me.optCredito.Enabled = True
                            Me.optCredito.Checked = True
                        Case "D"
                            Me.optDebito.Enabled = True
                            Me.optCredito.Enabled = True
                            Me.optDebito.Checked = True
                    End Select

                    Me.txtValue.Text = Math.Abs(Me.PaymentValue + Me.Amount)
                    Me.txtBase.Text = 0.0
                    Select Case .AccountCharacteristicID
                        Case 0
                            Me.txtBase.Enabled = False
                        Case Else
                            Me.txtBase.Enabled = True
                    End Select
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objAccounts = Nothing
            End Try
        End Sub
#End Region

#Region "DATASETS"
        'Private Sub CreateContabDS()
        '  Dim objPaymentMethods As New Treasury.clsCreateTreassuryDatasets
        '  mdsContab = objPaymentMethods.ContabEgresosDataset
        '  objPaymentMethods = Nothing
        'End Sub

        Private Sub CreateSettlementsDS()
            Dim objPaymentMethods As New Treasury.clsCreateTreassuryDatasets
            mdsContab = objPaymentMethods.SettlementsDataset
            objPaymentMethods = Nothing
        End Sub
#End Region

        Private Sub cmdAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdd.Click
            If mintAccountID > 0 Then
                LoadAccountInToDataSet(mintAccountID)
                CalcTotal()
            End If
        End Sub

        Private Sub cmdModify_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdModify.Click
            Call Modify()
        End Sub

        Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click
            EditedItem()
            CalcTotal()
        End Sub

        Private Sub ModuficarItem()
            'If mdsContab.Tables(0).Rows(0).RowState <> DataRowState.Deleted Then

            '  Me.cboTransactionD.SelectedValue = mdsContab.Tables(0).Rows(0).Item("TransactionID")
            '  Me.cboDocumentD.SelectedValue = mdsContab.Tables(0).Rows(0).Item("DocumentID")
            '  Me.txtNumDocument.Text = mdsContab.Tables(0).Rows(0).Item("DocumentNumber")
            '  Me.txtDateD.Value = mdsContab.Tables(0).Rows(0).Item("Date")

            'End If

            'Me.cboTransactionD.Enabled = False
            'Me.cboDocumentD.Enabled = False
            'Me.txtNumDocument.Enabled = False
            'Me.txtDateD.Enabled = False

            '    End If

            'Me.cmdAdd.Enabled = False
            'Me.cmdModify.Enabled = False
            'Me.cmdDelete.Enabled = False
            'Me.cmdSave.Enabled = True
        End Sub

        Private Sub EditedItem()
            If mdsContab.Tables(0).Rows.Count > 0 Then
                Dim drChangeRow As DataRow = mdsContab.Tables(0).Rows(Me.grdMovDocument.CurrentCell.RowNumber)

                drChangeRow.BeginEdit()
                drChangeRow("CompanyID") = gintCompanyID
                drChangeRow("AgencyBranchID") = gintTravelAgencyBranchID
                drChangeRow("DocumentID") = Me.AccountingDocumentID
                drChangeRow("DocumentNumber") = 0
                drChangeRow("Date") = Date.Now
                drChangeRow("Month") = Month(Date.Now)
                drChangeRow("Year") = Year(Date.Now)
                drChangeRow("AccountID") = mintAccountID
                drChangeRow("AccountClass") = Me.txtClass.Text
                drChangeRow("AccountGroup") = Me.txtGroup.Text
                drChangeRow("AccountGreater") = Me.txtGreater.Text
                drChangeRow("SubAccount") = Me.txtSub.Text
                drChangeRow("AuxiliarAccount") = Me.txtAuxiliar.Text

                If IsDBNull(mintThirdPartyID) Then
                    mintThirdPartyID = 0
                End If
                drChangeRow("ThirdPartyID") = mintThirdPartyID

                If Me.cboCostCenter.SelectedValue = Nothing Then
                    drChangeRow("CenterCostID") = 0
                Else
                    drChangeRow("CenterCostID") = Me.cboCostCenter.SelectedValue
                End If

                If Me.optDebito.Checked Then
                    drChangeRow("MovementType") = "D"
                    drChangeRow("Credit") = 0.0
                    If Me.TRM = 0 Then
                        drChangeRow("Debit") = CDec(Me.txtValue.Text)
                        drChangeRow("Value") = CDec(Me.txtValue.Text)
                    Else
                        drChangeRow("Debit") = CDec(Me.txtValue.Text) * Me.TRM 'SR 28112005
                        drChangeRow("Value") = CDec(Me.txtValue.Text) * Me.TRM
                    End If
                Else
                    drChangeRow("MovementType") = "C"
                    If Me.TRM = 0 Then
                        drChangeRow("Credit") = CDec(Me.txtValue.Text)
                        drChangeRow("Value") = CDec(Me.txtValue.Text)
                    Else
                        drChangeRow("Credit") = CDec(Me.txtValue.Text) * Me.TRM 'SR 28112005
                        drChangeRow("Value") = CDec(Me.txtValue.Text) * Me.TRM
                    End If
                    drChangeRow("Debit") = 0.0
                End If

                If IsDBNull(Me.txtBase.Text) Then
                    Me.txtBase.Text = 0
                End If

                drChangeRow("Base") = Me.txtBase.Text
                drChangeRow("Detail") = Me.txtDetail.Text
                drChangeRow("TransactionID") = 0
                drChangeRow.EndEdit()
            End If
        End Sub

        Private Sub CalcTotal()
            Dim decCredit As New Decimal
            Dim decDebit As New Decimal
            decCredit = 0
            decDebit = 0

            Dim row As DataRow

            If IsNothing(mdsContab) = False Then
                For Each row In mdsContab.Tables(0).Rows
                    If Me.TRM = 0 Then
                        decDebit += CDec(row.Item("Debit"))
                        decCredit += CDec(row.Item("Credit"))
                    Else
                        decDebit += (CDec(row.Item("Debit")) / Me.TRM)
                        decCredit += (CDec(row.Item("Credit")) / Me.TRM)
                    End If
                Next
            End If


            Me.txtTotalPayment.Text = Format(Val(CType(Me.PaymentValue, String)), "###,###,###.00") 'Modificacion rfa
            If Me.AccountingDocumentID = 14 Then
                Me.Amount = decDebit - decCredit
                Me.txtMovement.Text = Format(Val(CType(Me.Amount, String)), "###,###,###.00") 'Modificacion rfa
                Me.txtDiferencia.Text = Format(Val(CType(PaymentValue + (decDebit - decCredit), String)), "###,###,###.00") 'Modificacion rfa
            Else
                Me.Amount = decCredit - decDebit
                Me.txtMovement.Text = Format(Val(CType(Me.Amount, String)), "###,###,###.00") 'Modificacion rfa
                Me.txtDiferencia.Text = Format(Val(CType(PaymentValue + (decCredit - decDebit), String)), "###,###,###.00") 'Modificacion rfa
            End If

            ' manuel  quite lo de abajo
            'Me.txtValue.Text = Format(Math.Abs(Me.PaymentValue + Me.Amount), "###,###,###.00") 'Modificacion rfa

        End Sub

        Private Sub cboCostCenter_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboCostCenter.SelectedIndexChanged

        End Sub

        Private Sub grdMovDocument_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdMovDocument.CurrentCellChanged
            Call Modify()
        End Sub

        Private Sub txtValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValue.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtTotalPayment_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTotalPayment.TextChanged

        End Sub

        Private Sub txtClass_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtClass.TextChanged

            If txtClass.Text.Length = 1 Then
                txtGroup.Focus()
            End If

        End Sub

        Private Sub txtGroup_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGroup.TextChanged

            If txtGroup.Text.Length = 1 Then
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
                Format(CDec(txtValue.Text), "###,###,###.00")
            End If
        End Sub

        Private Sub txtBase_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBase.TextChanged
            If Me.txtBase.Text.Length > 0 Then
                Format(CDec(txtBase.Text), "###,###,###.00")
            End If
        End Sub

        Private Sub txtAuxiliar_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar.Leave
            Dim strAccountCode As String

            strAccountCode = Me.txtClass.Text & Me.txtGroup.Text & Me.txtGreater.Text & Me.txtSub.Text & Me.txtAuxiliar.Text

            If Len(strAccountCode) > 0 Then
                If ValidateExistAccountCode(strAccountCode) = False Then
                    cmdFindAccount_Click(sender, e)
                Else
                    Call LoadAccountFromLeave(0, strAccountCode)

                    If mintAccountID = 0 Then
                        cmdFindAccount_Click(sender, e)
                    End If

                End If
            Else
                Call cmdFindAccount_Click(sender, e)
            End If
        End Sub

        Private Sub LoadAccountFromLeave(ByVal intAccountID As Integer, _
                              ByVal strCode As String)

            Dim objAccounts As New Accounts.clsAccounts

            Try
                With objAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyID = gintTravelAgencyID
                    .ID = intAccountID
                    .AccountCode = strCode
                    .Name = ""
                    .Load()

                    If .Affectable = False And .AccountCharacteristicID <= 0 _
                       And .ThirdParty = False Then

                        mintAccountID = 0
                        MsgBox("Cuenta no afectable")

                    Else

                        mintAccountID = .ID
                        LoadAccount(mintAccountID)

                    End If

                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objAccounts = Nothing
            End Try
        End Sub

        Function ValidateExistAccountCode(ByVal strCode As String) As Boolean
            Dim objAccounts As New Accounts.clsAccounts

            ValidateExistAccountCode = False

            objAccounts.UdlFileName = gstrBackOfficeUDLName
            objAccounts.ID = 0

            objAccounts.TravelAgencyID = gintTravelAgencyID
            objAccounts.AccountClass = Mid(strCode, 1, 1)
            objAccounts.AccountGroup = Mid(strCode, 2, 1)
            objAccounts.AccountGreater = Mid(strCode, 3, 2)
            objAccounts.SubAccount = Mid(strCode, 5, 2)
            objAccounts.AuxiliarAccount = Mid(strCode, 7, 44)

            ValidateExistAccountCode = objAccounts.ValidateExistAccount()

            objAccounts = Nothing
        End Function

        Private Sub txtBase_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBase.KeyUp
            If e.KeyCode = Keys.F2 Then
                If mdsContab Is Nothing Then

                Else
                    If mdsContab.Tables(0).Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = mdsContab.Tables(0).Rows.Count - 1

                        Me.txtBase.Text = _
                            mdsContab.Tables(0).Rows(intReg).Item("Base")

                    End If
                End If
            End If
        End Sub

        Private Sub txtValue_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtValue.KeyUp
            If e.KeyCode = Keys.F2 Then
                If mdsContab Is Nothing Then

                Else
                    If mdsContab.Tables(0).Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = mdsContab.Tables(0).Rows.Count - 1

                        Me.txtValue.Text = _
                            mdsContab.Tables(0).Rows(intReg).Item("Value")

                    End If
                End If
            End If
        End Sub

        Private Sub txtDetail_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDetail.KeyUp
            If e.KeyCode = Keys.F2 Then
                If mdsContab Is Nothing Then

                Else
                    If mdsContab.Tables(0).Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = mdsContab.Tables(0).Rows.Count - 1

                        Me.txtDetail.Text = _
                            mdsContab.Tables(0).Rows(intReg).Item("Detail")

                    End If
                End If
            End If
        End Sub

        Private Sub txtAuxiliar_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAuxiliar.KeyUp
            If e.KeyCode = Keys.F2 Then

                If mdsContab Is Nothing Then

                Else
                    If mdsContab.Tables(0).Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = mdsContab.Tables(0).Rows.Count - 1

                        Me.txtAuxiliar.Text = _
                            mdsContab.Tables(0).Rows(intReg).Item("AuxiliarAccount")
                    End If
                End If
            End If
        End Sub


        '<--Mario Castro --->
        '<--Get the third data on key press [ENTER] or [TAB]
        Private Sub txtThirdParty_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtThirdParty.Leave
            LoadCustomer()
        End Sub
        Private Sub txtThirdParty_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtThirdParty.KeyPress
            If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
                LoadCustomer()
            End If
        End Sub
        Private Sub LoadCustomer()
            Dim objThridParty As New ThirdParties.clsThirdParties

            If Len(txtThirdParty.Text) > 0 Then
                Try
                    With objThridParty
                        .UdlFileName = gstrBackOfficeUDLName
                        .DocumentNumber = txtThirdParty.Text
                        .DocumentTypeID = 0
                        .LoadByDocumentNumber()

                        mintThirdPartyID = .ID
                        Me.txtThirdPartyName.Text = .FirstName & " " & .LastName
                        Me.txtThirdParty.Text = .DocumentNumber
                        'Me.txtBeneficiary.Text = Me.txtThirdPartyName.Text

                        If mintThirdPartyID > 0 Then
                            'Me.mdsInvoice = Nothing
                            'Call ListBillsToPay()
                            'Call ListIssuedChecks(mintThirdPartyID)
                        Else
                            MsgBox("No se encontro el tercero con documento: " & Me.txtThirdParty.Text)
                        End If

                    End With

                Catch ex As Exception
                    'Call New()
                    MessageBox.Show("Tercero no encontrado")
                Finally
                    objThridParty = Nothing
                End Try
            End If
        End Sub

        '<--End Mario Castro-->

    End Class
End Namespace









