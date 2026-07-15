Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace CXP_IO
    Public Class frmCxPSettlementProducts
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
        Friend WithEvents Label18 As System.Windows.Forms.Label
        Friend WithEvents grbTotal As System.Windows.Forms.GroupBox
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
        Friend WithEvents txtTotal As System.Windows.Forms.TextBox
        Friend WithEvents txtDebitos As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtCreditos As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents txtPorcentaje As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCxPSettlementProducts))
            Me.grbTotal = New System.Windows.Forms.GroupBox()
            Me.txtCreditos = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtDebitos = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtTotal = New System.Windows.Forms.TextBox()
            Me.Label18 = New IntegraMenuUserC.uscLabel()
            Me.grbButton = New System.Windows.Forms.GroupBox()
            Me.cmdSave = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdModify = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdDelete = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdAdd = New IntegraMenuUserC.uscIntegraBoton()
            Me.grdMovDocument = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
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
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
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
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn24 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdAcept = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbDetalle = New System.Windows.Forms.GroupBox()
            Me.txtPorcentaje = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtAuxiliar = New System.Windows.Forms.TextBox()
            Me.txtSub = New System.Windows.Forms.TextBox()
            Me.txtGreater = New System.Windows.Forms.TextBox()
            Me.txtGroup = New System.Windows.Forms.TextBox()
            Me.txtClass = New System.Windows.Forms.TextBox()
            Me.cboCostCenter = New System.Windows.Forms.ComboBox()
            Me.lblAccountName = New IntegraMenuUserC.uscLabel()
            Me.txtDetail = New System.Windows.Forms.TextBox()
            Me.Label15 = New IntegraMenuUserC.uscLabel()
            Me.txtBase = New System.Windows.Forms.TextBox()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.Label14 = New IntegraMenuUserC.uscLabel()
            Me.Label13 = New IntegraMenuUserC.uscLabel()
            Me.lblThird = New IntegraMenuUserC.uscLabel()
            Me.cmdFindThird = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label12 = New IntegraMenuUserC.uscLabel()
            Me.txtThirdParty = New System.Windows.Forms.TextBox()
            Me.lblDoc = New IntegraMenuUserC.uscLabel()
            Me.optCredito = New System.Windows.Forms.RadioButton()
            Me.optDebito = New System.Windows.Forms.RadioButton()
            Me.cmdFindAccount = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.grbTotal.SuspendLayout()
            Me.grbButton.SuspendLayout()
            CType(Me.grdMovDocument, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grbDetalle.SuspendLayout()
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
            'grbTotal
            '
            Me.grbTotal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grbTotal.Controls.Add(Me.txtCreditos)
            Me.grbTotal.Controls.Add(Me.Label2)
            Me.grbTotal.Controls.Add(Me.txtDebitos)
            Me.grbTotal.Controls.Add(Me.Label1)
            Me.grbTotal.Controls.Add(Me.txtTotal)
            Me.grbTotal.Controls.Add(Me.Label18)
            Me.grbTotal.Location = New System.Drawing.Point(3, 510)
            Me.grbTotal.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbTotal.Name = "grbTotal"
            Me.grbTotal.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbTotal.Size = New System.Drawing.Size(710, 143)
            Me.grbTotal.TabIndex = 15
            Me.grbTotal.TabStop = False
            '
            'txtCreditos
            '
            Me.txtCreditos.Enabled = False
            Me.txtCreditos.Location = New System.Drawing.Point(181, 61)
            Me.txtCreditos.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtCreditos.Name = "txtCreditos"
            Me.txtCreditos.Size = New System.Drawing.Size(159, 23)
            Me.txtCreditos.TabIndex = 22
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(20, 65)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(64, 17)
            Me.Label2.TabIndex = 20
            Me.Label2.Text = "Créditos:"
            '
            'txtDebitos
            '
            Me.txtDebitos.Enabled = False
            Me.txtDebitos.Location = New System.Drawing.Point(181, 27)
            Me.txtDebitos.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtDebitos.Name = "txtDebitos"
            Me.txtDebitos.Size = New System.Drawing.Size(159, 23)
            Me.txtDebitos.TabIndex = 21
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(20, 31)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(60, 17)
            Me.Label1.TabIndex = 18
            Me.Label1.Text = "Débitos:"
            '
            'txtTotal
            '
            Me.txtTotal.Enabled = False
            Me.txtTotal.Location = New System.Drawing.Point(181, 95)
            Me.txtTotal.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtTotal.Name = "txtTotal"
            Me.txtTotal.Size = New System.Drawing.Size(159, 23)
            Me.txtTotal.TabIndex = 23
            '
            'Label18
            '
            Me.Label18.AutoSize = True
            Me.Label18.Location = New System.Drawing.Point(20, 99)
            Me.Label18.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label18.Name = "Label18"
            Me.Label18.Size = New System.Drawing.Size(151, 17)
            Me.Label18.TabIndex = 14
            Me.Label18.Text = "Diferencia Movimiento:"
            '
            'grbButton
            '
            Me.grbButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grbButton.Controls.Add(Me.cmdSave)
            Me.grbButton.Controls.Add(Me.cmdModify)
            Me.grbButton.Controls.Add(Me.cmdDelete)
            Me.grbButton.Controls.Add(Me.cmdAdd)
            Me.grbButton.Location = New System.Drawing.Point(82, 276)
            Me.grbButton.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbButton.Name = "grbButton"
            Me.grbButton.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbButton.Size = New System.Drawing.Size(631, 61)
            Me.grbButton.TabIndex = 11
            Me.grbButton.TabStop = False
            '
            'cmdSave
            '
            Me.cmdSave.Location = New System.Drawing.Point(316, 18)
            Me.cmdSave.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdSave.Name = "cmdSave"
            Me.cmdSave.Size = New System.Drawing.Size(100, 30)
            Me.cmdSave.TabIndex = 18
            Me.cmdSave.Text = "Guardar"
            '
            'cmdModify
            '
            Me.cmdModify.Location = New System.Drawing.Point(208, 18)
            Me.cmdModify.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdModify.Name = "cmdModify"
            Me.cmdModify.Size = New System.Drawing.Size(100, 30)
            Me.cmdModify.TabIndex = 17
            Me.cmdModify.Text = "Modificar"
            '
            'cmdDelete
            '
            Me.cmdDelete.Location = New System.Drawing.Point(424, 18)
            Me.cmdDelete.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdDelete.Name = "cmdDelete"
            Me.cmdDelete.Size = New System.Drawing.Size(100, 30)
            Me.cmdDelete.TabIndex = 19
            Me.cmdDelete.Text = "Eliminar"
            '
            'cmdAdd
            '
            Me.cmdAdd.Location = New System.Drawing.Point(100, 18)
            Me.cmdAdd.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdAdd.Name = "cmdAdd"
            Me.cmdAdd.Size = New System.Drawing.Size(100, 30)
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
            Me.grdMovDocument.Location = New System.Drawing.Point(3, 345)
            Me.grdMovDocument.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdMovDocument.Name = "grdMovDocument"
            Me.grdMovDocument.ReadOnly = True
            Me.grdMovDocument.Size = New System.Drawing.Size(710, 163)
            Me.grdMovDocument.TabIndex = 20
            Me.grdMovDocument.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdMovDocument
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn19, Me.DataGridTextBoxColumn20, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn22, Me.DataGridTextBoxColumn23, Me.DataGridTextBoxColumn24})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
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
            Me.DataGridTextBoxColumn10.Width = 0
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "C"
            Me.DataGridTextBoxColumn11.Width = 30
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "u"
            Me.DataGridTextBoxColumn12.Width = 30
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "e"
            Me.DataGridTextBoxColumn13.Width = 30
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "n"
            Me.DataGridTextBoxColumn14.Width = 30
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "ta"
            Me.DataGridTextBoxColumn15.Width = 30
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
            'DataGridTextBoxColumn19
            '
            Me.DataGridTextBoxColumn19.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn19.FormatInfo = Nothing
            Me.DataGridTextBoxColumn19.HeaderText = "Crédito"
            Me.DataGridTextBoxColumn19.Width = 80
            '
            'DataGridTextBoxColumn20
            '
            Me.DataGridTextBoxColumn20.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn20.FormatInfo = Nothing
            Me.DataGridTextBoxColumn20.HeaderText = "Débito"
            Me.DataGridTextBoxColumn20.Width = 80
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
            'cmdCancel
            '
            Me.cmdCancel.Location = New System.Drawing.Point(533, 672)
            Me.cmdCancel.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(100, 30)
            Me.cmdCancel.TabIndex = 15
            Me.cmdCancel.Text = "Cancelar"
            '
            'cmdAcept
            '
            Me.cmdAcept.Location = New System.Drawing.Point(425, 672)
            Me.cmdAcept.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdAcept.Name = "cmdAcept"
            Me.cmdAcept.Size = New System.Drawing.Size(100, 30)
            Me.cmdAcept.TabIndex = 14
            Me.cmdAcept.Text = "Aceptar"
            '
            'grbDetalle
            '
            Me.grbDetalle.Controls.Add(Me.txtPorcentaje)
            Me.grbDetalle.Controls.Add(Me.Label3)
            Me.grbDetalle.Controls.Add(Me.txtAuxiliar)
            Me.grbDetalle.Controls.Add(Me.txtSub)
            Me.grbDetalle.Controls.Add(Me.txtGreater)
            Me.grbDetalle.Controls.Add(Me.txtGroup)
            Me.grbDetalle.Controls.Add(Me.txtClass)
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
            Me.grbDetalle.Controls.Add(Me.optCredito)
            Me.grbDetalle.Controls.Add(Me.optDebito)
            Me.grbDetalle.Controls.Add(Me.cmdFindAccount)
            Me.grbDetalle.Controls.Add(Me.Label8)
            Me.grbDetalle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.grbDetalle.Location = New System.Drawing.Point(3, 68)
            Me.grbDetalle.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbDetalle.Name = "grbDetalle"
            Me.grbDetalle.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbDetalle.Size = New System.Drawing.Size(699, 207)
            Me.grbDetalle.TabIndex = 22
            Me.grbDetalle.TabStop = False
            '
            'txtPorcentaje
            '
            Me.txtPorcentaje.Location = New System.Drawing.Point(610, 134)
            Me.txtPorcentaje.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtPorcentaje.Name = "txtPorcentaje"
            Me.txtPorcentaje.Size = New System.Drawing.Size(51, 23)
            Me.txtPorcentaje.TabIndex = 14
            Me.txtPorcentaje.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(520, 138)
            Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(80, 17)
            Me.Label3.TabIndex = 35
            Me.Label3.Text = "Porcentaje:"
            '
            'txtAuxiliar
            '
            Me.txtAuxiliar.Location = New System.Drawing.Point(272, 29)
            Me.txtAuxiliar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtAuxiliar.Name = "txtAuxiliar"
            Me.txtAuxiliar.Size = New System.Drawing.Size(147, 23)
            Me.txtAuxiliar.TabIndex = 5
            '
            'txtSub
            '
            Me.txtSub.Location = New System.Drawing.Point(238, 29)
            Me.txtSub.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtSub.Name = "txtSub"
            Me.txtSub.Size = New System.Drawing.Size(31, 23)
            Me.txtSub.TabIndex = 4
            '
            'txtGreater
            '
            Me.txtGreater.Location = New System.Drawing.Point(204, 29)
            Me.txtGreater.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtGreater.Name = "txtGreater"
            Me.txtGreater.Size = New System.Drawing.Size(31, 23)
            Me.txtGreater.TabIndex = 3
            '
            'txtGroup
            '
            Me.txtGroup.Location = New System.Drawing.Point(179, 29)
            Me.txtGroup.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtGroup.Name = "txtGroup"
            Me.txtGroup.Size = New System.Drawing.Size(20, 23)
            Me.txtGroup.TabIndex = 2
            '
            'txtClass
            '
            Me.txtClass.Location = New System.Drawing.Point(156, 29)
            Me.txtClass.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtClass.Name = "txtClass"
            Me.txtClass.Size = New System.Drawing.Size(20, 23)
            Me.txtClass.TabIndex = 1
            '
            'cboCostCenter
            '
            Me.cboCostCenter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCostCenter.DropDownWidth = 300
            Me.cboCostCenter.Location = New System.Drawing.Point(156, 99)
            Me.cboCostCenter.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboCostCenter.Name = "cboCostCenter"
            Me.cboCostCenter.Size = New System.Drawing.Size(305, 25)
            Me.cboCostCenter.TabIndex = 11
            '
            'lblAccountName
            '
            Me.lblAccountName.AutoSize = True
            Me.lblAccountName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAccountName.Location = New System.Drawing.Point(113, 63)
            Me.lblAccountName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblAccountName.Name = "lblAccountName"
            Me.lblAccountName.Size = New System.Drawing.Size(0, 17)
            Me.lblAccountName.TabIndex = 26
            '
            'txtDetail
            '
            Me.txtDetail.Location = New System.Drawing.Point(158, 168)
            Me.txtDetail.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtDetail.Name = "txtDetail"
            Me.txtDetail.Size = New System.Drawing.Size(339, 23)
            Me.txtDetail.TabIndex = 15
            '
            'Label15
            '
            Me.Label15.AutoSize = True
            Me.Label15.Location = New System.Drawing.Point(20, 174)
            Me.Label15.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label15.Name = "Label15"
            Me.Label15.Size = New System.Drawing.Size(86, 17)
            Me.Label15.TabIndex = 21
            Me.Label15.Text = "Descripción:"
            '
            'txtBase
            '
            Me.txtBase.Location = New System.Drawing.Point(370, 134)
            Me.txtBase.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtBase.Name = "txtBase"
            Me.txtBase.Size = New System.Drawing.Size(127, 23)
            Me.txtBase.TabIndex = 13
            Me.txtBase.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtValue
            '
            Me.txtValue.Location = New System.Drawing.Point(156, 134)
            Me.txtValue.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(127, 23)
            Me.txtValue.TabIndex = 12
            Me.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label14
            '
            Me.Label14.AutoSize = True
            Me.Label14.Location = New System.Drawing.Point(320, 138)
            Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label14.Name = "Label14"
            Me.Label14.Size = New System.Drawing.Size(40, 17)
            Me.Label14.TabIndex = 18
            Me.Label14.Text = "Base"
            '
            'Label13
            '
            Me.Label13.AutoSize = True
            Me.Label13.Location = New System.Drawing.Point(20, 140)
            Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label13.Name = "Label13"
            Me.Label13.Size = New System.Drawing.Size(41, 17)
            Me.Label13.TabIndex = 17
            Me.Label13.Text = "Valor"
            '
            'lblThird
            '
            Me.lblThird.AutoSize = True
            Me.lblThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblThird.Location = New System.Drawing.Point(462, 67)
            Me.lblThird.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblThird.Name = "lblThird"
            Me.lblThird.Size = New System.Drawing.Size(0, 17)
            Me.lblThird.TabIndex = 15
            '
            'cmdFindThird
            '
            Me.cmdFindThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird.Location = New System.Drawing.Point(423, 61)
            Me.cmdFindThird.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdFindThird.Name = "cmdFindThird"
            Me.cmdFindThird.Size = New System.Drawing.Size(32, 30)
            Me.cmdFindThird.TabIndex = 10
            Me.cmdFindThird.Text = "..."
            '
            'Label12
            '
            Me.Label12.AutoSize = True
            Me.Label12.Location = New System.Drawing.Point(20, 105)
            Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label12.Name = "Label12"
            Me.Label12.Size = New System.Drawing.Size(90, 17)
            Me.Label12.TabIndex = 11
            Me.Label12.Text = "Centro Costo"
            '
            'txtThirdParty
            '
            Me.txtThirdParty.Location = New System.Drawing.Point(156, 65)
            Me.txtThirdParty.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtThirdParty.Name = "txtThirdParty"
            Me.txtThirdParty.Size = New System.Drawing.Size(263, 23)
            Me.txtThirdParty.TabIndex = 9
            '
            'lblDoc
            '
            Me.lblDoc.AutoSize = True
            Me.lblDoc.Location = New System.Drawing.Point(20, 71)
            Me.lblDoc.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblDoc.Name = "lblDoc"
            Me.lblDoc.Size = New System.Drawing.Size(62, 17)
            Me.lblDoc.TabIndex = 9
            Me.lblDoc.Text = "Tercero:"
            '
            'optCredito
            '
            Me.optCredito.Location = New System.Drawing.Point(595, 25)
            Me.optCredito.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optCredito.Name = "optCredito"
            Me.optCredito.Size = New System.Drawing.Size(79, 31)
            Me.optCredito.TabIndex = 8
            Me.optCredito.Text = "Crédito"
            '
            'optDebito
            '
            Me.optDebito.Location = New System.Drawing.Point(490, 27)
            Me.optDebito.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optDebito.Name = "optDebito"
            Me.optDebito.Size = New System.Drawing.Size(73, 31)
            Me.optDebito.TabIndex = 7
            Me.optDebito.Text = "Débito"
            '
            'cmdFindAccount
            '
            Me.cmdFindAccount.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount.Location = New System.Drawing.Point(423, 28)
            Me.cmdFindAccount.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdFindAccount.Name = "cmdFindAccount"
            Me.cmdFindAccount.Size = New System.Drawing.Size(32, 30)
            Me.cmdFindAccount.TabIndex = 6
            Me.cmdFindAccount.Text = "..."
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(20, 35)
            Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(57, 17)
            Me.Label8.TabIndex = 0
            Me.Label8.Text = "Cuenta:"
            '
            'frmCxPSettlementProducts
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.ClientSize = New System.Drawing.Size(715, 706)
            Me.Controls.Add(Me.grbDetalle)
            Me.Controls.Add(Me.cmdAcept)
            Me.Controls.Add(Me.cmdCancel)
            Me.Controls.Add(Me.grbButton)
            Me.Controls.Add(Me.grbTotal)
            Me.Controls.Add(Me.grdMovDocument)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmCxPSettlementProducts"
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
        Private mstrThirdPartyName As String
        Private mstrThirdPartyDocument As String
        Private decTRM As Decimal

        Private mdsTemp As New DataSet
        Private mdsSettlement As New DataSet
        Private mdsItems As DataSet
        Private mdsTaxesItems As DataSet
        Private mdsManualTaxesItems As DataSet

        Private mdecPaymentValue As Decimal
        Private mdecTotalMovement As Decimal
        Private mdecContabValue As Decimal = 0
        Private mdecTotalCxP As Decimal

        Private mblnOK As Boolean
#End Region

#Region "PROPERTIES"
        Public Property OK() As Boolean
            Get
                Return mblnOK
            End Get
            Set(ByVal Value As Boolean)
                mblnOK = Value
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

        Public Property Items() As DataSet
            Get
                Return mdsItems
            End Get
            Set(ByVal Value As DataSet)
                mdsItems = Value
            End Set
        End Property

        Public Property TaxesItems() As DataSet
            Get
                Return mdsTaxesItems
            End Get
            Set(ByVal Value As DataSet)
                mdsTaxesItems = Value
            End Set
        End Property

        Public Property ManualTaxesItems() As DataSet
            Get
                Return mdsManualTaxesItems
            End Get
            Set(ByVal Value As DataSet)
                mdsManualTaxesItems = Value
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

        Public Property TotalCxP() As Decimal
            Get
                Return mdecTotalCxP
            End Get
            Set(ByVal Value As Decimal)
                mdecTotalCxP = Value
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
                Return mdsSettlement
            End Get
            Set(ByVal Value As DataSet)
                mdsSettlement = Value
            End Set
        End Property

        Public Property CalculateDataset() As DataSet
            Get
                Return mdsTemp
            End Get
            Set(ByVal Value As DataSet)
                mdsTemp = Value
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

        Private Sub ResetControls()
            Me.txtBase.Enabled = False
            Me.txtPorcentaje.Enabled = False
            Me.txtDetail.Enabled = True
            Me.txtValue.Enabled = True
            Me.cboCostCenter.Enabled = False
            Me.optCredito.Enabled = False
            Me.optDebito.Enabled = False
            Me.txtBase.Text = 0.0
            Me.txtPorcentaje.Text = 0
            Me.txtDetail.Text = ""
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

                    drDataRow = mdsSettlement.Tables(0).NewRow
                    drDataRow.Item("ID") = .ID
                    drDataRow.Item("CompanyID") = gintCompanyID
                    drDataRow.Item("AgencyBranchID") = gintTravelAgencyBranchID
                    drDataRow.Item("DocumentID") = 6
                    drDataRow.Item("DocumentNumber") = 0
                    drDataRow.Item("Date") = Date.Now
                    drDataRow.Item("Month") = Month(Date.Now)
                    drDataRow.Item("Year") = Year(Date.Now)
                    drDataRow.Item("AccountID") = intAccountID

                    If Len(.AccountClass) > 0 Then
                        drDataRow.Item("AccountClass") = .AccountClass
                    Else
                        drDataRow.Item("AccountClass") = ""
                    End If

                    If Len(.AccountGroup) > 0 Then
                        drDataRow.Item("AccountGroup") = .AccountGroup
                    Else
                        drDataRow.Item("AccountGroup") = ""
                    End If

                    If Len(.AccountGreater) > 0 Then
                        drDataRow.Item("AccountGreater") = .AccountGreater
                    Else
                        drDataRow.Item("AccountGreater") = ""
                    End If

                    If Len(.SubAccount) > 0 Then
                        drDataRow.Item("SubAccount") = .SubAccount
                    Else
                        drDataRow.Item("SubAccount") = ""
                    End If


                    If Len(.AuxiliarAccount) > 0 Then
                        drDataRow.Item("AuxiliarAccount") = .AuxiliarAccount
                    Else
                        drDataRow.Item("AuxiliarAccount") = ""
                    End If

                    Select Case .ThirdParty()
                        Case 0
                            Select Case .Affectable
                                Case 0
                                    drDataRow.Item("ThirdPartyID") = 0
                                Case Else
                                    drDataRow.Item("ThirdPartyID") = mintThirdPartyID
                            End Select

                        Case Else
                            drDataRow.Item("ThirdPartyID") = mintThirdPartyID
                    End Select



                    Select Case .CostCenter
                        Case 0
                            drDataRow.Item("CenterCostID") = 0
                        Case Else
                            drDataRow.Item("CenterCostID") = Me.cboCostCenter.SelectedValue
                    End Select

                    If Me.optCredito.Checked = True Then
                        drDataRow.Item("MovementType") = "C"
                    ElseIf Me.optDebito.Checked = True Then
                        drDataRow.Item("MovementType") = "D"
                    End If

                    drDataRow.Item("Value") = CDec(Me.txtValue.Text)

                    If Me.optCredito.Checked = True Then
                        drDataRow.Item("Credit") = CDec(Me.txtValue.Text)
                        drDataRow.Item("Debit") = 0.0
                    End If

                    If Me.optDebito.Checked = True Then
                        drDataRow.Item("Credit") = 0.0
                        drDataRow.Item("Debit") = CDec(Me.txtValue.Text)
                    End If

                    drDataRow.Item("Base") = CDec(Me.txtBase.Text)
                    drDataRow.Item("Detail") = Me.txtDetail.Text
                    drDataRow.Item("Closed") = 0
                    drDataRow.Item("TransactionID") = 0
                    mdsSettlement.Tables(0).Rows.Add(drDataRow)
                    StyleConcepts(mdsSettlement)


                    'adicionar registros al dataset para calculo
                    drDataRow = mdsTemp.Tables(0).NewRow
                    drDataRow.Item("AccountID") = intAccountID
                    drDataRow.Item("AccountCharacteristicID") = .AccountCharacteristicID
                    drDataRow.Item("Value") = CDec(Me.txtValue.Text)
                    mdsTemp.Tables(0).Rows.Add(drDataRow)

                    'adicionar registros al dataset de Impuestos Manuales

                    If .AccountCharacteristicID > 0 Then
                        drDataRow = mdsManualTaxesItems.Tables(0).NewRow
                        drDataRow.Item("TotalValue") = 0
                        drDataRow.Item("Base") = CDec(Me.txtBase.Text)
                        drDataRow.Item("Percentage") = CDec(Me.txtPorcentaje.Text)
                        drDataRow.Item("TaxValue") = CDec(Me.txtValue.Text)
                        drDataRow.Item("InvoiceID") = 0
                        mdsManualTaxesItems.Tables(0).Rows.Add(drDataRow)
                    End If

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

                        drDataRow = mdsSettlement.Tables(0).NewRow
                        drDataRow.Item("ID") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountID"), Integer)
                        drDataRow.Item("CompanyID") = gintCompanyID
                        drDataRow.Item("AgencyBranchID") = gintTravelAgencyBranchID
                        drDataRow.Item("DocumentID") = 6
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
                                drDataRow.Item("ThirdPartyID") = mintThirdPartyID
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

                        mdsSettlement.Tables(0).Rows.Add(drDataRow)
                    Next
                End If
            End If

            StyleConcepts(mdsSettlement)
        End Sub

        Private Sub CreateDataSetCalculateValues()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsTemp = Nothing
            mdsTemp = New DataSet

            dtDataTable = New DataTable("CalculateDataset")

            dcDataColumn = New DataColumn("AccountId", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("AccountCharacteristicID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Value", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsTemp.Tables.Add(dtDataTable)
            dtDataTable = Nothing
            dcDataColumn = Nothing
        End Sub

        Private Sub InitialContabMove(ByVal dsAccounts As DataSet)
            Dim drDataRow As DataRow
            Dim intIndex As Integer

            If IsNothing(dsAccounts) = False Then
                If dsAccounts.Tables(0).Rows.Count > 0 Then
                    For intIndex = 0 To dsAccounts.Tables(0).Rows.Count - 1

                        drDataRow = mdsSettlement.Tables(0).NewRow
                        drDataRow.Item("ID") = CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountID"), Integer)
                        drDataRow.Item("CompanyID") = gintCompanyID
                        drDataRow.Item("AgencyBranchID") = gintTravelAgencyBranchID
                        drDataRow.Item("DocumentID") = 6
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
                                drDataRow.Item("ThirdPartyID") = mintThirdPartyID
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
                                Me.txtBase.Text = 0.0
                                Me.txtPorcentaje.Enabled = True
                                Me.txtPorcentaje.Text = 0
                                drDataRow.Item("Base") = CType(Me.txtBase.Text, Decimal)
                        End Select

                        drDataRow.Item("Detail") = Me.txtDetail.Text
                        drDataRow.Item("Closed") = 0
                        drDataRow.Item("TransactionID") = 0

                        mdsSettlement.Tables(0).Rows.Add(drDataRow)
                    Next
                End If
            End If

            StyleConcepts(mdsSettlement)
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
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(9).MappingName = "ThirdPartyID"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(10).MappingName = "AccountClass"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(11).MappingName = "AccountGroup"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(12).MappingName = "AccountGreater"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(13).MappingName = "SubAccount"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(14).MappingName = "AuxiliarAccount"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(15).MappingName = "CenterCostID"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(16).MappingName = "MovementType"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(17).MappingName = "Value"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(18).MappingName = "Credit"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(19).MappingName = "Debit"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(20).MappingName = "Base"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(21).MappingName = "Detail"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(22).MappingName = "Closed"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(23).MappingName = "TransactionID"
        End Function

        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
            Me.Close()
        End Sub

        Private Sub cmdAcept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAcept.Click
            Dim objSubProducts As New Products.clsSubProducts
            Dim objAccount As New Accounts.clsAccounts
            Dim dsCuentas As DataSet
            Dim intIndex As Integer

            objSubProducts.UdlFileName = gstrBackOfficeUDLName
            objAccount.UdlFileName = gstrBackOfficeUDLName

            With objSubProducts
                .ID = 50
                .Load()

                Dim drInvoice As DataRow

                drInvoice = mdsItems.Tables(0).NewRow
                drInvoice.Item(0) = 0
                drInvoice.Item(1) = 0
                drInvoice.Item(2) = 0
                drInvoice.Item(3) = 0
                drInvoice.Item(4) = 0
                drInvoice.Item(5) = CDec(Me.txtDebitos.Text)
                drInvoice.Item(6) = CDec(Me.txtDebitos.Text)
                drInvoice.Item(7) = "Factura Proveedor"

                mdsItems.Tables(0).Rows.Add(drInvoice)
            End With

            objSubProducts = Nothing

            Me.TotalCxP = 0

            For intIndex = 0 To mdsTemp.Tables(0).Rows.Count - 1
                objAccount.ID = mdsTemp.Tables(0).Rows(intIndex).Item("AccountID")
                If objAccount.LoadAccountSupplier() = True Then
                    Me.TotalCxP = Me.TotalCxP + mdsTemp.Tables(0).Rows(intIndex).Item("Value")
                End If
            Next

            ''Me.TotalCxP = Me.txtDebitos.Text

            If Me.TotalCxP = 0 Then
                MsgBox("La Cuenta que tiene el total de la factura al Crédito no esta configurada, no podrá guardarse la factura")
            Else
                If CDec(Me.txtTotal.Text) = 0 Then
                    mblnOK = True
                    mdsTemp = Nothing
                    objAccount = Nothing
                    Me.Close()
                Else
                    MsgBox("Movimiento Descuadrado Verifique por favor")
                End If
            End If
        End Sub

        Private Sub cmdDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDelete.Click
            RemoveItem()
            CalcTotal()
        End Sub

        Private Sub RemoveItem()
            If mdsSettlement.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim actRow1 As Integer
                Dim drInvoice As DataRow
                actRow1 = Me.grdMovDocument.CurrentCell.RowNumber

                mdsSettlement.Tables(0).Rows.RemoveAt(actRow1)

                If mdsSettlement.Tables(0).Rows.Count > 0 Then
                    mdsTemp.Tables(0).Rows.RemoveAt(actRow1)
                End If

                If mdsManualTaxesItems.Tables(0).Rows.Count > 0 Then
                    mdsManualTaxesItems.Tables(0).Rows.RemoveAt(actRow1)
                End If

                Call StyleConcepts(mdsSettlement)
            End If
        End Sub

#Region "BUSQUEDAS"

        Private Sub cmdFindThird_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            SearchCustomer()
        End Sub

        Private Sub SearchCustomer()

            Dim objSearch As New frmCustomerSearch
            Try

                objSearch.ThirdPartyTypeID = 2 ''' SE CAMBIO...
                objSearch.SearchName = "Buscar Tercero"
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    mintThirdPartyID = objSearch.Supplier.ThirdPartyID
                    Me.txtThirdParty.Text = objSearch.Supplier.ThirdParty.DocumentNumber
                    Me.lblThird.Text = objSearch.Supplier.ThirdParty.FirstName & Space(2) & objSearch.Supplier.ThirdParty.LastName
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
            Call SearchAccount()
            If mintAccountID > 0 Then
                Call ResetControls()
                Call LoadAccount(mintAccountID, "")
            End If
        End Sub

        Private Sub SearchAccount()
            Dim objAccountSearch As New frmAccountsSearch
            Dim objAccount As Accounts.clsAccounts

            objAccountSearch.ShowDialog()

            If objAccountSearch.OK = True Then
                txtClass.Text = ""
                txtGroup.Text = ""
                txtGreater.Text = ""
                txtSub.Text = ""
                txtAuxiliar.Text = ""

                objAccount = objAccountSearch.Account

                mintAccountID = objAccount.ID

                RemoveHandler txtAuxiliar.Leave, AddressOf txtAuxiliar_Leave

                txtClass.Text = objAccount.AccountClass
                txtGroup.Text = objAccount.AccountGroup
                txtGreater.Text = objAccount.AccountGreater
                txtSub.Text = objAccount.SubAccount
                txtAuxiliar.Text = Trim(objAccount.AuxiliarAccount)
                AddHandler txtAuxiliar.Leave, AddressOf txtAuxiliar_Leave
            End If

            objAccount = Nothing
            objAccountSearch = Nothing
        End Sub

        Private Sub Modify()
            If IsNothing(grdMovDocument.DataSource) = False Then
                If mdsSettlement.Tables(0).Rows.Count > 0 Then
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

                            Call LoadThirdParty(CType(grdMovDocument.Item(grdMovDocument.CurrentCell.RowNumber, 9), Integer))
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

                    Me.txtValue.Text = CType(grdMovDocument.Item(grdMovDocument.CurrentCell.RowNumber, 17), Decimal)

                    Select Case .AccountCharacteristicID
                        Case 0
                            Me.txtBase.Enabled = False
                            Me.txtBase.Text = 0
                        Case Else
                            Me.txtBase.Enabled = True
                            Me.txtBase.Text = CType(grdMovDocument.Item(grdMovDocument.CurrentCell.RowNumber, 18), Decimal)
                    End Select

                    Me.txtDetail.Text = CType(grdMovDocument.Item(grdMovDocument.CurrentCell.RowNumber, 21), String)
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objAccounts = Nothing
            End Try
        End Sub

        Private Sub LoadThirdParty(ByVal intThirdPartyID As Integer)
            Dim objThirdParty As New ThirdParties.clsThirdParties

            Try
                With objThirdParty
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = intThirdPartyID
                    .Load()

                    Me.txtThirdParty.Text = .DocumentNumber
                    Me.lblThird.Text = .FirstName & Space(2) & .LastName

                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objThirdParty = Nothing
            End Try
        End Sub

        Private Sub LoadAccount(ByVal intAccountID As Integer, _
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

                    If .Affectable = True Or .ThirdParty = True Or .AccountCharacteristicID > 0 Then
                        mintAccountID = .ID

                        Me.txtClass.Text = CType(.AccountClass, String)
                        Me.txtGroup.Text = CType(.AccountGroup, String)
                        Me.txtGreater.Text = CType(.AccountGreater, String)
                        Me.txtSub.Text = CType(.SubAccount, String)
                        Me.txtAuxiliar.Text = Trim(CType(.AuxiliarAccount, String))
                        Me.lblAccountName.Text = .Name
                        Me.lblAccountName.Visible = True

                        Select Case .ThirdParty() Or .AccountCharacteristicID > 0
                            Case 0
                                Me.cmdFindThird.Enabled = False
                                Me.txtThirdParty.Enabled = False
                            Case Else
                                Me.cmdFindThird.Enabled = True
                                Me.txtThirdParty.Enabled = True
                                Call LoadThirdParty(Me.ThirdPartyID)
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

                        Me.txtValue.Text = Me.PaymentValue + Me.Amount
                        Me.txtBase.Text = 0.0
                        Select Case .AccountCharacteristicID
                            Case 0
                                Me.txtBase.Enabled = False
                                Me.txtPorcentaje.Enabled = False
                                Me.txtValue.Enabled = True
                            Case Else
                                Me.txtBase.Enabled = True
                                Me.txtPorcentaje.Enabled = True
                                Me.txtValue.Enabled = False
                        End Select

                    Else
                        mintAccountID = 0

                        Me.txtClass.Text = ""
                        Me.txtGroup.Text = ""
                        Me.txtGreater.Text = ""
                        Me.txtSub.Text = ""
                        Me.txtAuxiliar.Text = ""

                        MessageBox.Show("Cuenta no Afectable", "Errror!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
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
            Dim objCxPSettlements As New CXP.clsCreateDataset
            mdsSettlement = objCxPSettlements.SettlementsDataset
            objCxPSettlements = Nothing
        End Sub
#End Region

        Private Sub cmdAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdd.Click
            If mintAccountID > 0 Then
                LoadAccountInToDataSet(mintAccountID)
                CalcTotal()

                Me.txtClass.Text = ""
                Me.txtGreater.Text = ""
                Me.txtGroup.Text = ""
                Me.txtSub.Text = ""
                Me.txtAuxiliar.Text = ""
                Me.txtThirdParty.Text = ""
                Me.cboCostCenter.SelectedIndex = 0
                Me.txtValue.Text = 0
                Me.txtBase.Text = 0
                Me.txtPorcentaje.Text = 0
                Me.txtDetail.Text = ""
                Me.lblAccountName.Text = ""
                Me.lblThird.Text = ""
            Else
                MsgBox("No se ha seleccionado ninguna cuenta", MsgBoxStyle.Critical, "Cuentas por Pagar")
            End If
        End Sub

        Private Sub Edition()   'habilitacion de botones y campos en edicion
            Me.txtClass.Enabled = True
            Me.txtGroup.Enabled = True
            Me.txtGreater.Enabled = True
            Me.txtSub.Enabled = True
            Me.txtAuxiliar.Enabled = True
            Me.cmdFindAccount.Enabled = True
            Me.optDebito.Enabled = True
            Me.optCredito.Enabled = True
            Me.txtThirdParty.Enabled = True
            Me.cmdFindThird.Enabled = True
            Me.cboCostCenter.Enabled = True
            Me.txtValue.Enabled = True
            Me.txtBase.Enabled = True
            Me.txtDetail.Enabled = True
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
            If mdsSettlement.Tables(0).Rows.Count > 0 Then
                Dim drChangeRow As DataRow = mdsSettlement.Tables(0).Rows(Me.grdMovDocument.CurrentCell.RowNumber)

                drChangeRow.BeginEdit()
                drChangeRow("CompanyID") = gintCompanyID
                drChangeRow("AgencyBranchID") = gintTravelAgencyBranchID
                drChangeRow("DocumentID") = 6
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
                    drChangeRow("Debit") = Me.txtValue.Text
                Else
                    drChangeRow("MovementType") = "C"
                    drChangeRow("Value") = Me.txtValue.Text
                    drChangeRow("Credit") = Me.txtValue.Text
                    drChangeRow("Debit") = 0.0
                End If

                drChangeRow("Value") = Me.txtValue.Text

                If IsDBNull(Me.txtBase.Text) Then
                    Me.txtBase.Text = 0
                End If

                drChangeRow("Base") = Me.txtBase.Text
                drChangeRow("Detail") = Me.txtDetail.Text
                drChangeRow("TransactionID") = 0
                drChangeRow.EndEdit()

                'Edición del Calculo
                Dim drChangeCalculateRow As DataRow = mdsTemp.Tables(0).Rows(Me.grdMovDocument.CurrentCell.RowNumber)
                Dim objAccount As New Accounts.clsAccounts

                objAccount.UdlFileName = gstrBackOfficeUDLName
                objAccount.TravelAgencyID = gintTravelAgencyID
                objAccount.ID = mintAccountID
                objAccount.AccountCode = ""
                objAccount.Name = ""

                objAccount.Load()

                drChangeCalculateRow.BeginEdit()
                drChangeCalculateRow("AccountID") = mintAccountID
                drChangeCalculateRow("AccountCharacteristicID") = objAccount.AccountCharacteristicID
                drChangeCalculateRow("Value") = txtValue.Text

                drChangeCalculateRow.EndEdit()


                'Edición registros al dataset de Impuestos Manuales
                If mdsManualTaxesItems.Tables(0).Rows.Count > 0 Then
                    Dim drChangeManualTaxesRow As DataRow = mdsManualTaxesItems.Tables(0).Rows(Me.grdMovDocument.CurrentCell.RowNumber)

                    objAccount.UdlFileName = gstrBackOfficeUDLName
                    objAccount.TravelAgencyID = gintTravelAgencyID
                    objAccount.ID = mintAccountID
                    objAccount.AccountCode = ""
                    objAccount.Name = ""

                    objAccount.Load()

                    drChangeManualTaxesRow.BeginEdit()
                    drChangeManualTaxesRow("TotalValue") = 0
                    drChangeManualTaxesRow("Base") = CDec(Me.txtBase.Text)
                    drChangeManualTaxesRow("Percentage") = CDec(Me.txtPorcentaje.Text)
                    drChangeManualTaxesRow("TaxValue") = CDec(Me.txtValue.Text)
                    drChangeManualTaxesRow("InvoiceID") = 0

                    drChangeManualTaxesRow.EndEdit()
                End If

                objAccount = Nothing
            End If
        End Sub

        Private Sub CalcTotal()
            Dim decCredit As New Decimal
            Dim decDebit As New Decimal
            decCredit = 0
            decDebit = 0

            Dim row As DataRow

            For Each row In mdsSettlement.Tables(0).Rows

                If Not row.RowState = DataRowState.Deleted Then

                    If row.Item("MovementType") = "D" Then
                        decDebit += CDec(row.Item("Value"))
                    Else
                        decCredit += CDec(row.Item("Value"))
                    End If

                End If

            Next

            Me.txtDebitos.Text = decDebit
            Me.txtCreditos.Text = decCredit
            Me.txtTotal.Text = decDebit - decCredit
        End Sub

        Private Sub cboCostCenter_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboCostCenter.SelectedIndexChanged

        End Sub

        Private Sub grdMovDocument_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdMovDocument.CurrentCellChanged
            Call Modify()
        End Sub

        Private Sub frmCxPSettlementProducts_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            mLoadCenterCost()
            ResetControls()
            CreateDataSetCalculateValues()

            'LoadAccounts(Me.ConceptID)
            If IsNothing(Me.ContabDataset) = False Then
                If Me.ContabDataset.Tables(0).Rows.Count > 0 Then
                    StyleConcepts(Me.ContabDataset)
                    CalcTotal()
                End If
            End If
        End Sub

        Private Sub txtPorcentaje_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPorcentaje.TextChanged
            If Len(txtBase.Text) > 0 Then
                If Len(txtPorcentaje.Text) > 0 Then
                    Me.txtValue.Text = Math.Round(((Me.txtBase.Text * Me.txtPorcentaje.Text) / 100), gintDecimalPrecision)
                End If
            End If
        End Sub

        Private Sub txtAuxiliar_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar.Leave
            Dim strAccountCode As String

            strAccountCode = Me.txtClass.Text & Me.txtGroup.Text & Me.txtGreater.Text & Me.txtSub.Text & Me.txtAuxiliar.Text

            If Len(strAccountCode) > 0 Then
                If ValidateExistAccountCode(strAccountCode) = False Then
                    cmdFindAccount_Click(sender, e)
                Else
                    Call LoadAccount(0, strAccountCode)
                End If
            Else
                Call cmdFindAccount_Click(sender, e)
            End If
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

        Private Sub txtGroup_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGroup.TextChanged
            If txtGroup.Text.Length = 1 Then
                txtGreater.Focus()
            End If
        End Sub

        Private Sub txtGreater_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGreater.TextChanged
            If txtGreater.Text.Length = 2 Then
                txtSub.Focus()
            End If
        End Sub

        Private Sub txtClass_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtClass.TextChanged
            If txtClass.Text.Length = 1 Then
                txtGroup.Focus()
            End If
        End Sub

        Private Sub txtSub_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub.TextChanged
            If txtSub.Text.Length = 2 Then
                txtAuxiliar.Focus()
            End If
        End Sub

        Private Sub txtThirdParty_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtThirdParty.Leave
            Dim dsclient As DataSet
            Dim mobjSupplier As New Suppliers.clsSuppliers

            mobjSupplier.UdlFileName = gstrBackOfficeUDLName

            mobjSupplier.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
            mobjSupplier.ThirdParty.DocumentNumber = Me.txtThirdParty.Text
            mobjSupplier.ThirdParty.FirstName = "%"
            mobjSupplier.ThirdParty.LastName = "%"

            dsclient = mobjSupplier.List()

            If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindThird_Click(oo, ii)

            Else

                Me.lblThird.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))
                mintThirdPartyID = dsclient.Tables(0).Rows(0).Item("ThirdPartyID")

            End If

            dsclient = Nothing
            mobjSupplier = Nothing
        End Sub

        Private Sub txtClass_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtClass.KeyUp
            If e.KeyCode = Keys.F2 Then

                If mdsSettlement Is Nothing Then

                Else
                    If mdsSettlement.Tables(0).Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = mdsSettlement.Tables(0).Rows.Count - 1

                        Me.txtClass.Text = _
                            mdsSettlement.Tables(0).Rows(intReg).Item("AccountClass")
                        Me.txtGroup.Focus()

                    End If
                End If
            End If
        End Sub

        Private Sub txtGroup_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtGroup.KeyUp
            If e.KeyCode = Keys.F2 Then

                If mdsSettlement Is Nothing Then

                Else
                    If mdsSettlement.Tables(0).Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = mdsSettlement.Tables(0).Rows.Count - 1

                        Me.txtGroup.Text = _
                            mdsSettlement.Tables(0).Rows(intReg).Item("AccountGroup")
                        Me.txtGreater.Focus()

                    End If
                End If
            End If
        End Sub

        Private Sub txtGreater_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtGreater.KeyUp
            If e.KeyCode = Keys.F2 Then

                If mdsSettlement Is Nothing Then

                Else
                    If mdsSettlement.Tables(0).Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = mdsSettlement.Tables(0).Rows.Count - 1

                        Me.txtGreater.Text = _
                            mdsSettlement.Tables(0).Rows(intReg).Item("AccountGreater")
                        Me.txtSub.Focus()
                    End If
                End If
            End If
        End Sub

        Private Sub txtSub_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSub.KeyUp
            If e.KeyCode = Keys.F2 Then

                If mdsSettlement Is Nothing Then

                Else
                    If mdsSettlement.Tables(0).Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = mdsSettlement.Tables(0).Rows.Count - 1

                        Me.txtSub.Text = _
                            mdsSettlement.Tables(0).Rows(intReg).Item("SubAccount")
                        Me.txtAuxiliar.Focus()

                    End If
                End If
            End If
        End Sub

        Private Sub txtAuxiliar_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAuxiliar.KeyUp
            If e.KeyCode = Keys.F2 Then

                If mdsSettlement Is Nothing Then

                Else
                    If mdsSettlement.Tables(0).Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = mdsSettlement.Tables(0).Rows.Count - 1

                        Me.txtAuxiliar.Text = _
                            mdsSettlement.Tables(0).Rows(intReg).Item("AuxiliarAccount")

                    End If
                End If
            End If
        End Sub

        Private Sub LoadThirdParyBYID(ByVal intID As Integer)
            Dim objThridParty As New ThirdParties.clsThirdParties

            Try
                With objThridParty
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = intID
                    .Load()

                    mintThirdPartyID = .ID
                    Me.txtThirdParty.Text = .DocumentNumber
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objThridParty = Nothing
            End Try
        End Sub

        Private Sub txtThirdParty_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtThirdParty.KeyUp
            If e.KeyCode = Keys.F2 Then

                If mdsSettlement Is Nothing Then

                Else
                    If mdsSettlement.Tables(0).Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = mdsSettlement.Tables(0).Rows.Count - 1

                        Call LoadThirdParyBYID(mdsSettlement.Tables(0).Rows(intReg).Item("ThirdPartyID"))
                    End If
                End If
            End If
        End Sub

        Private Sub cboCostCenter_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cboCostCenter.KeyUp
            If e.KeyCode = Keys.F2 Then

                If mdsSettlement Is Nothing Then

                Else
                    If mdsSettlement.Tables(0).Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = mdsSettlement.Tables(0).Rows.Count - 1

                        Me.cboCostCenter.SelectedValue = _
                            mdsSettlement.Tables(0).Rows(intReg).Item("CenterCostID")
                    End If
                End If
            End If
        End Sub

        Private Sub txtValue_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtValue.KeyUp
            If e.KeyCode = Keys.F2 Then
                If mdsSettlement Is Nothing Then

                Else
                    If mdsSettlement.Tables(0).Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = mdsSettlement.Tables(0).Rows.Count - 1

                        Me.txtValue.Text = _
                            mdsSettlement.Tables(0).Rows(intReg).Item("Value")
                    End If
                End If
            End If
        End Sub

        Private Sub txtDetail_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDetail.KeyUp
            If e.KeyCode = Keys.F2 Then

                If mdsSettlement Is Nothing Then

                Else
                    If mdsSettlement.Tables(0).Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = mdsSettlement.Tables(0).Rows.Count - 1

                        Me.txtDetail.Text = _
                            mdsSettlement.Tables(0).Rows(intReg).Item("Detail")
                    End If
                End If
            End If
        End Sub

        Private Sub txtBase_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBase.KeyUp
            If e.KeyCode = Keys.F2 Then

                If mdsSettlement Is Nothing Then

                Else
                    If mdsSettlement.Tables(0).Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = mdsSettlement.Tables(0).Rows.Count - 1

                        Me.txtBase.Text = _
                            mdsSettlement.Tables(0).Rows(intReg).Item("Base")
                    End If
                End If
            End If
        End Sub

        Private Sub txtValue_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValue.Leave
            If CType(Me.txtValue.Text, Decimal) = 0 Then
                Me.txtValue.Text = "0.00"
            Else
                Me.txtValue.Text = Format(CType(Me.txtValue.Text, Decimal), "###,###,###.####")
            End If
        End Sub

        Private Sub txtValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValue.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtBase_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBase.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtBase_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBase.Leave
            If CType(Me.txtBase.Text, Decimal) = 0 Then
                Me.txtValue.Text = "0.00"
            Else
                Me.txtBase.Text = Format(CType(Me.txtBase.Text, Decimal), "###,###,###.####")
            End If
        End Sub

        Private Sub txtPorcentaje_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPorcentaje.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtPorcentaje_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPorcentaje.Leave
            If CType(Me.txtPorcentaje.Text, Decimal) = 0 Then
                Me.txtPorcentaje.Text = "0.00"
            Else
                Me.txtPorcentaje.Text = Format(CType(Me.txtPorcentaje.Text, Decimal), "###,###,###.####")
            End If
        End Sub
    End Class
End Namespace







