Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

'Autor:             Manuel Borroto
'Fecha Creacion:    17/03/2004
'Proposito:         Captura y modificación de movimientos contables
'Modificado por:    Ing. Daniel Alexander Torres De Janón
'Fecha Modificado:  20/05/2004 
Namespace Accounting
    Public Class frmMovement
        'Inherits System.Windows.Forms.Form
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)

        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private objAccount As Accounts.clsAccounts
        Private objDateOfClosing As CountableMovement.clDateOfClosing
        Private objMovement As New CountableMovement.clsCountableMovement
        Private dsModMovement As CountableMovement.dsCountableMovement
        Private dsMovement As DataSet
        Private frmPrim As frmMain
        Private mintRowCount As Integer
        Private typeMov As String
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private mintThirdID As Integer
        Private mintAccId As Integer
        Private dvActualDocument As DataView
        Private datClosed As Date
        Private dsDelMovement As New CountableMovement.dsCountableMovement
        Private mblnActiva As Boolean
        Private blnNew As Boolean
        Private blnModify As Boolean
        Private minLogTransaction As Integer
        Friend WithEvents DsRolOpcion1 As Rol.dsRolOpcion
        Friend WithEvents DsRolOpcion2 As Rol.dsRolOpcion
        Private intOfiOriginal As Integer = 0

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
        Friend WithEvents tabSelect As System.Windows.Forms.TabPage
        Friend WithEvents tabSelectListDetail As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetalle As System.Windows.Forms.TabPage
        Friend WithEvents grbRangeDate As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents grbTransaction As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllTransactions As System.Windows.Forms.CheckBox
        Friend WithEvents cboTransaction As System.Windows.Forms.ComboBox
        Friend WithEvents grbDocument As System.Windows.Forms.GroupBox
        Friend WithEvents cboDocument As System.Windows.Forms.ComboBox
        Friend WithEvents chkAllDocuments As System.Windows.Forms.CheckBox
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents grdListMovement As System.Windows.Forms.DataGrid
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label9 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label10 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboTransactionD As System.Windows.Forms.ComboBox
        Friend WithEvents grbTopDocument As System.Windows.Forms.GroupBox
        Friend WithEvents cboDocumentD As System.Windows.Forms.ComboBox
        Friend WithEvents txtNumDocument As System.Windows.Forms.TextBox
        Friend WithEvents grbDetalle As System.Windows.Forms.GroupBox
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtClass As System.Windows.Forms.TextBox
        Friend WithEvents txtGoup As System.Windows.Forms.TextBox
        Friend WithEvents txtGreater As System.Windows.Forms.TextBox
        Friend WithEvents txtSub As System.Windows.Forms.TextBox
        Friend WithEvents txtAuxiliar As System.Windows.Forms.TextBox
        Friend WithEvents cmdFindAccount As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents optDebito As System.Windows.Forms.RadioButton
        Friend WithEvents optCredito As System.Windows.Forms.RadioButton
        Friend WithEvents Label11 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtThirdParty As System.Windows.Forms.TextBox
        Friend WithEvents Label12 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdFindThird As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblThird As IntegraMenuUserC.uscLabel
        Friend WithEvents Label13 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label14 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label15 As IntegraMenuUserC.uscLabel
        Friend WithEvents grbButton As System.Windows.Forms.GroupBox
        Friend WithEvents cmdAdd As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDelete As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label16 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label17 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label18 As IntegraMenuUserC.uscLabel
        Friend WithEvents grbTotal As System.Windows.Forms.GroupBox
        Friend WithEvents txtDetail As System.Windows.Forms.TextBox
        Friend WithEvents txtDiferencia As System.Windows.Forms.TextBox
        Friend WithEvents txtTotalCredito As System.Windows.Forms.TextBox
        Friend WithEvents txtTotalDebito As System.Windows.Forms.TextBox
        Friend WithEvents cboTransFixed As System.Windows.Forms.ComboBox
        Friend WithEvents chkCost As System.Windows.Forms.CheckBox
        Friend WithEvents cboDistributionCost As System.Windows.Forms.ComboBox
        Friend WithEvents chkAplicTrans As System.Windows.Forms.CheckBox
        Friend WithEvents txtNDocument As System.Windows.Forms.TextBox
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdFill As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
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
        Friend WithEvents grdMovDocument As System.Windows.Forms.DataGrid
        Friend WithEvents lblAccountName As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCostCenter As System.Windows.Forms.ComboBox
        Friend WithEvents txtBase As System.Windows.Forms.TextBox
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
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
        Friend WithEvents cmdModify As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtDateD As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdSave As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAcceptFT As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAcceptDCC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdClone As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdPrint As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtPorcentaje As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn23 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label19 As IntegraMenuUserC.uscLabel

        Friend WithEvents lblSucursal As IntegraMenuUserC.uscLabel

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMovement))
            Me.tabSelectListDetail = New System.Windows.Forms.TabControl()
            Me.tabSelect = New System.Windows.Forms.TabPage()
            Me.cmdFill = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.grbDocument = New System.Windows.Forms.GroupBox()
            Me.txtNDocument = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.chkAllDocuments = New System.Windows.Forms.CheckBox()
            Me.cboDocument = New System.Windows.Forms.ComboBox()
            Me.grbTransaction = New System.Windows.Forms.GroupBox()
            Me.chkAllTransactions = New System.Windows.Forms.CheckBox()
            Me.cboTransaction = New System.Windows.Forms.ComboBox()
            Me.grbRangeDate = New System.Windows.Forms.GroupBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.grdListMovement = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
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
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetalle = New System.Windows.Forms.TabPage()
            Me.cmdPrint = New IntegraMenuUserC.uscIntegraBoton()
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
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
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
            Me.grbDetalle = New System.Windows.Forms.GroupBox()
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
            Me.Label14 = New IntegraMenuUserC.uscLabel()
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
            Me.grbTopDocument = New System.Windows.Forms.GroupBox()
            Me.cmdAcceptFT = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtDateD = New System.Windows.Forms.DateTimePicker()
            Me.chkAplicTrans = New System.Windows.Forms.CheckBox()
            Me.cboTransFixed = New System.Windows.Forms.ComboBox()
            Me.txtNumDocument = New System.Windows.Forms.TextBox()
            Me.cboDocumentD = New System.Windows.Forms.ComboBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.cboTransactionD = New System.Windows.Forms.ComboBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.cmdClone = New IntegraMenuUserC.uscIntegraBoton()
            Me.DsRolOpcion1 = New Rol.dsRolOpcion()
            Me.DsRolOpcion2 = New Rol.dsRolOpcion()
            Me.tabSelectListDetail.SuspendLayout()
            Me.tabSelect.SuspendLayout()
            Me.grbDocument.SuspendLayout()
            Me.grbTransaction.SuspendLayout()
            Me.grbRangeDate.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdListMovement, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetalle.SuspendLayout()
            Me.grbTotal.SuspendLayout()
            Me.grbButton.SuspendLayout()
            CType(Me.grdMovDocument, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grbDetalle.SuspendLayout()
            Me.grbTopDocument.SuspendLayout()
            CType(Me.DsRolOpcion1, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.DsRolOpcion2, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'imageList1
            '
            Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
            Me.imageList1.Images.SetKeyName(0, "add.png")
            Me.imageList1.Images.SetKeyName(1, "back.png")
            Me.imageList1.Images.SetKeyName(2, "cancel.png")
            Me.imageList1.Images.SetKeyName(3, "delete.png")
            Me.imageList1.Images.SetKeyName(4, "edit.png")
            Me.imageList1.Images.SetKeyName(5, "i.png")
            Me.imageList1.Images.SetKeyName(6, "next.png")
            Me.imageList1.Images.SetKeyName(7, "play.png")
            Me.imageList1.Images.SetKeyName(8, "save.png")
            Me.imageList1.Images.SetKeyName(9, "search.png")
            Me.imageList1.Images.SetKeyName(10, "settings.png")
            '
            'tabSelectListDetail
            '
            Me.tabSelectListDetail.Controls.Add(Me.tabSelect)
            Me.tabSelectListDetail.Controls.Add(Me.tabList)
            Me.tabSelectListDetail.Controls.Add(Me.tabDetalle)
            Me.tabSelectListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabSelectListDetail.Location = New System.Drawing.Point(0, 56)
            Me.tabSelectListDetail.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabSelectListDetail.Name = "tabSelectListDetail"
            Me.tabSelectListDetail.SelectedIndex = 0
            Me.tabSelectListDetail.Size = New System.Drawing.Size(1001, 717)
            Me.tabSelectListDetail.TabIndex = 0
            '
            'tabSelect
            '
            Me.tabSelect.Controls.Add(Me.cmdFill)
            Me.tabSelect.Controls.Add(Me.Label4)
            Me.tabSelect.Controls.Add(Me.grbDocument)
            Me.tabSelect.Controls.Add(Me.grbTransaction)
            Me.tabSelect.Controls.Add(Me.grbRangeDate)
            Me.tabSelect.Location = New System.Drawing.Point(4, 26)
            Me.tabSelect.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabSelect.Name = "tabSelect"
            Me.tabSelect.Size = New System.Drawing.Size(993, 687)
            Me.tabSelect.TabIndex = 0
            Me.tabSelect.Text = "Selección"
            '
            'cmdFill
            '
            Me.cmdFill.Location = New System.Drawing.Point(481, 228)
            Me.cmdFill.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdFill.Name = "cmdFill"
            Me.cmdFill.Size = New System.Drawing.Size(100, 27)
            Me.cmdFill.TabIndex = 3
            Me.cmdFill.Text = "Cargar"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label4.Location = New System.Drawing.Point(17, 13)
            Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(283, 18)
            Me.Label4.TabIndex = 3
            Me.Label4.Text = "Seleccione sus criterios para llenar la lista"
            '
            'grbDocument
            '
            Me.grbDocument.Controls.Add(Me.txtNDocument)
            Me.grbDocument.Controls.Add(Me.Label3)
            Me.grbDocument.Controls.Add(Me.chkAllDocuments)
            Me.grbDocument.Controls.Add(Me.cboDocument)
            Me.grbDocument.Location = New System.Drawing.Point(581, 44)
            Me.grbDocument.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbDocument.Name = "grbDocument"
            Me.grbDocument.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbDocument.Size = New System.Drawing.Size(368, 116)
            Me.grbDocument.TabIndex = 2
            Me.grbDocument.TabStop = False
            Me.grbDocument.Text = "Documentos"
            '
            'txtNDocument
            '
            Me.txtNDocument.Location = New System.Drawing.Point(84, 71)
            Me.txtNDocument.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtNDocument.Name = "txtNDocument"
            Me.txtNDocument.Size = New System.Drawing.Size(185, 23)
            Me.txtNDocument.TabIndex = 7
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(5, 75)
            Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(58, 17)
            Me.Label3.TabIndex = 2
            Me.Label3.Text = "Número"
            '
            'chkAllDocuments
            '
            Me.chkAllDocuments.AutoSize = True
            Me.chkAllDocuments.Location = New System.Drawing.Point(279, 38)
            Me.chkAllDocuments.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAllDocuments.Name = "chkAllDocuments"
            Me.chkAllDocuments.Size = New System.Drawing.Size(70, 21)
            Me.chkAllDocuments.TabIndex = 6
            Me.chkAllDocuments.Text = "Todos"
            '
            'cboDocument
            '
            Me.cboDocument.DropDownWidth = 200
            Me.cboDocument.Location = New System.Drawing.Point(9, 35)
            Me.cboDocument.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboDocument.Name = "cboDocument"
            Me.cboDocument.Size = New System.Drawing.Size(260, 25)
            Me.cboDocument.TabIndex = 5
            '
            'grbTransaction
            '
            Me.grbTransaction.Controls.Add(Me.chkAllTransactions)
            Me.grbTransaction.Controls.Add(Me.cboTransaction)
            Me.grbTransaction.Location = New System.Drawing.Point(285, 44)
            Me.grbTransaction.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbTransaction.Name = "grbTransaction"
            Me.grbTransaction.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbTransaction.Size = New System.Drawing.Size(296, 116)
            Me.grbTransaction.TabIndex = 1
            Me.grbTransaction.TabStop = False
            Me.grbTransaction.Text = "Comprobantes"
            '
            'chkAllTransactions
            '
            Me.chkAllTransactions.AutoSize = True
            Me.chkAllTransactions.Location = New System.Drawing.Point(11, 75)
            Me.chkAllTransactions.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAllTransactions.Name = "chkAllTransactions"
            Me.chkAllTransactions.Size = New System.Drawing.Size(70, 21)
            Me.chkAllTransactions.TabIndex = 4
            Me.chkAllTransactions.Text = "Todos"
            '
            'cboTransaction
            '
            Me.cboTransaction.DropDownWidth = 300
            Me.cboTransaction.Location = New System.Drawing.Point(11, 39)
            Me.cboTransaction.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboTransaction.Name = "cboTransaction"
            Me.cboTransaction.Size = New System.Drawing.Size(277, 25)
            Me.cboTransaction.TabIndex = 3
            '
            'grbRangeDate
            '
            Me.grbRangeDate.Controls.Add(Me.Label2)
            Me.grbRangeDate.Controls.Add(Me.dtpFinalDate)
            Me.grbRangeDate.Controls.Add(Me.Label1)
            Me.grbRangeDate.Controls.Add(Me.dtpInitialDate)
            Me.grbRangeDate.Location = New System.Drawing.Point(8, 44)
            Me.grbRangeDate.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbRangeDate.Name = "grbRangeDate"
            Me.grbRangeDate.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbRangeDate.Size = New System.Drawing.Size(269, 116)
            Me.grbRangeDate.TabIndex = 0
            Me.grbRangeDate.TabStop = False
            Me.grbRangeDate.Text = "Rango de Fechas"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(9, 81)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(38, 17)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Final"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(117, 73)
            Me.dtpFinalDate.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(133, 23)
            Me.dtpFinalDate.TabIndex = 2
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(9, 39)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(43, 17)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Inicial"
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(117, 39)
            Me.dtpInitialDate.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(133, 23)
            Me.dtpInitialDate.TabIndex = 1
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.grdListMovement)
            Me.tabList.Location = New System.Drawing.Point(4, 26)
            Me.tabList.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(993, 687)
            Me.tabList.TabIndex = 1
            Me.tabList.Text = "Lista"
            '
            'grdListMovement
            '
            Me.grdListMovement.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdListMovement.DataMember = ""
            Me.grdListMovement.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListMovement.Location = New System.Drawing.Point(4, 4)
            Me.grdListMovement.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdListMovement.Name = "grdListMovement"
            Me.grdListMovement.ReadOnly = True
            Me.grdListMovement.Size = New System.Drawing.Size(905, 658)
            Me.grdListMovement.TabIndex = 0
            Me.grdListMovement.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListMovement
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn23})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Comprobante"
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "T.documento"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Documento"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = "dd/MM/yyyy"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Cuenta"
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn6.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Débito"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn7.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Crédito"
            Me.DataGridTextBoxColumn7.Width = 75
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn8.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Base"
            Me.DataGridTextBoxColumn8.Width = 75
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Tercero"
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Centro de costo"
            Me.DataGridTextBoxColumn10.Width = 80
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "ID"
            Me.DataGridTextBoxColumn11.Width = 0
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Format = ""
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.HeaderText = "Sucursal"
            Me.DataGridTextBoxColumn23.Width = 150
            '
            'tabDetalle
            '
            Me.tabDetalle.Controls.Add(Me.cmdPrint)
            Me.tabDetalle.Controls.Add(Me.grbTotal)
            Me.tabDetalle.Controls.Add(Me.grbButton)
            Me.tabDetalle.Controls.Add(Me.grdMovDocument)
            Me.tabDetalle.Controls.Add(Me.grbDetalle)
            Me.tabDetalle.Controls.Add(Me.grbTopDocument)
            Me.tabDetalle.Controls.Add(Me.cmdClone)
            Me.tabDetalle.Location = New System.Drawing.Point(4, 26)
            Me.tabDetalle.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabDetalle.Name = "tabDetalle"
            Me.tabDetalle.Size = New System.Drawing.Size(993, 687)
            Me.tabDetalle.TabIndex = 2
            Me.tabDetalle.Text = "Detalle"
            '
            'cmdPrint
            '
            Me.cmdPrint.Image = CType(resources.GetObject("cmdPrint.Image"), System.Drawing.Image)
            Me.cmdPrint.Location = New System.Drawing.Point(775, 485)
            Me.cmdPrint.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdPrint.Name = "cmdPrint"
            Me.cmdPrint.Size = New System.Drawing.Size(52, 38)
            Me.cmdPrint.TabIndex = 5
            '
            'grbTotal
            '
            Me.grbTotal.Controls.Add(Me.txtDiferencia)
            Me.grbTotal.Controls.Add(Me.txtTotalCredito)
            Me.grbTotal.Controls.Add(Me.txtTotalDebito)
            Me.grbTotal.Controls.Add(Me.Label16)
            Me.grbTotal.Controls.Add(Me.Label17)
            Me.grbTotal.Controls.Add(Me.Label18)
            Me.grbTotal.Location = New System.Drawing.Point(9, 479)
            Me.grbTotal.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbTotal.Name = "grbTotal"
            Me.grbTotal.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbTotal.Size = New System.Drawing.Size(757, 47)
            Me.grbTotal.TabIndex = 4
            Me.grbTotal.TabStop = False
            '
            'txtDiferencia
            '
            Me.txtDiferencia.Enabled = False
            Me.txtDiferencia.Location = New System.Drawing.Point(608, 12)
            Me.txtDiferencia.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtDiferencia.Name = "txtDiferencia"
            Me.txtDiferencia.Size = New System.Drawing.Size(132, 23)
            Me.txtDiferencia.TabIndex = 17
            '
            'txtTotalCredito
            '
            Me.txtTotalCredito.Enabled = False
            Me.txtTotalCredito.Location = New System.Drawing.Point(363, 12)
            Me.txtTotalCredito.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtTotalCredito.Name = "txtTotalCredito"
            Me.txtTotalCredito.Size = New System.Drawing.Size(132, 23)
            Me.txtTotalCredito.TabIndex = 16
            '
            'txtTotalDebito
            '
            Me.txtTotalDebito.Enabled = False
            Me.txtTotalDebito.Location = New System.Drawing.Point(117, 12)
            Me.txtTotalDebito.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtTotalDebito.Name = "txtTotalDebito"
            Me.txtTotalDebito.Size = New System.Drawing.Size(132, 23)
            Me.txtTotalDebito.TabIndex = 15
            '
            'Label16
            '
            Me.Label16.AutoSize = True
            Me.Label16.Location = New System.Drawing.Point(21, 17)
            Me.Label16.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label16.Name = "Label16"
            Me.Label16.Size = New System.Drawing.Size(90, 17)
            Me.Label16.TabIndex = 12
            Me.Label16.Text = "Total débitos"
            '
            'Label17
            '
            Me.Label17.AutoSize = True
            Me.Label17.Location = New System.Drawing.Point(267, 17)
            Me.Label17.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label17.Name = "Label17"
            Me.Label17.Size = New System.Drawing.Size(94, 17)
            Me.Label17.TabIndex = 13
            Me.Label17.Text = "Total créditos"
            '
            'Label18
            '
            Me.Label18.AutoSize = True
            Me.Label18.Location = New System.Drawing.Point(508, 17)
            Me.Label18.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label18.Name = "Label18"
            Me.Label18.Size = New System.Drawing.Size(72, 17)
            Me.Label18.TabIndex = 14
            Me.Label18.Text = "Diferencia"
            '
            'grbButton
            '
            Me.grbButton.Controls.Add(Me.cmdSave)
            Me.grbButton.Controls.Add(Me.cmdModify)
            Me.grbButton.Controls.Add(Me.cmdDelete)
            Me.grbButton.Controls.Add(Me.cmdAdd)
            Me.grbButton.Location = New System.Drawing.Point(771, 315)
            Me.grbButton.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbButton.Name = "grbButton"
            Me.grbButton.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbButton.Size = New System.Drawing.Size(139, 165)
            Me.grbButton.TabIndex = 3
            Me.grbButton.TabStop = False
            '
            'cmdSave
            '
            Me.cmdSave.Location = New System.Drawing.Point(21, 92)
            Me.cmdSave.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdSave.Name = "cmdSave"
            Me.cmdSave.Size = New System.Drawing.Size(100, 27)
            Me.cmdSave.TabIndex = 22
            Me.cmdSave.Text = "Guardar"
            '
            'cmdModify
            '
            Me.cmdModify.Location = New System.Drawing.Point(21, 55)
            Me.cmdModify.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdModify.Name = "cmdModify"
            Me.cmdModify.Size = New System.Drawing.Size(100, 27)
            Me.cmdModify.TabIndex = 21
            Me.cmdModify.Text = "Modificar"
            '
            'cmdDelete
            '
            Me.cmdDelete.Location = New System.Drawing.Point(21, 127)
            Me.cmdDelete.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdDelete.Name = "cmdDelete"
            Me.cmdDelete.Size = New System.Drawing.Size(100, 27)
            Me.cmdDelete.TabIndex = 23
            Me.cmdDelete.Text = "Eliminar"
            '
            'cmdAdd
            '
            Me.cmdAdd.Location = New System.Drawing.Point(21, 20)
            Me.cmdAdd.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdAdd.Name = "cmdAdd"
            Me.cmdAdd.Size = New System.Drawing.Size(100, 27)
            Me.cmdAdd.TabIndex = 20
            Me.cmdAdd.Text = "Adicionar"
            '
            'grdMovDocument
            '
            Me.grdMovDocument.DataMember = ""
            Me.grdMovDocument.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdMovDocument.Location = New System.Drawing.Point(9, 324)
            Me.grdMovDocument.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdMovDocument.Name = "grdMovDocument"
            Me.grdMovDocument.ReadOnly = True
            Me.grdMovDocument.Size = New System.Drawing.Size(757, 156)
            Me.grdMovDocument.TabIndex = 2
            Me.grdMovDocument.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            Me.grdMovDocument.TabStop = False
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdMovDocument
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn19, Me.DataGridTextBoxColumn20, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn22})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Documento"
            Me.DataGridTextBoxColumn12.Width = 75
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = "dd/MM/yyyy"
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn13.Width = 75
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "C"
            Me.DataGridTextBoxColumn14.Width = 20
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "u"
            Me.DataGridTextBoxColumn15.Width = 20
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = ""
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "en"
            Me.DataGridTextBoxColumn16.Width = 25
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Format = ""
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "ta"
            Me.DataGridTextBoxColumn17.Width = 25
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Format = ""
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.Width = 40
            '
            'DataGridTextBoxColumn19
            '
            Me.DataGridTextBoxColumn19.Format = ""
            Me.DataGridTextBoxColumn19.FormatInfo = Nothing
            Me.DataGridTextBoxColumn19.HeaderText = "Mov"
            Me.DataGridTextBoxColumn19.Width = 20
            '
            'DataGridTextBoxColumn20
            '
            Me.DataGridTextBoxColumn20.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn20.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn20.FormatInfo = Nothing
            Me.DataGridTextBoxColumn20.HeaderText = "Valor"
            Me.DataGridTextBoxColumn20.Width = 75
            '
            'DataGridTextBoxColumn21
            '
            Me.DataGridTextBoxColumn21.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn21.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn21.FormatInfo = Nothing
            Me.DataGridTextBoxColumn21.HeaderText = "Base"
            Me.DataGridTextBoxColumn21.Width = 75
            '
            'DataGridTextBoxColumn22
            '
            Me.DataGridTextBoxColumn22.Format = ""
            Me.DataGridTextBoxColumn22.FormatInfo = Nothing
            Me.DataGridTextBoxColumn22.HeaderText = "Detalle"
            Me.DataGridTextBoxColumn22.Width = 200
            '
            'grbDetalle
            '
            Me.grbDetalle.AutoSize = True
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
            Me.grbDetalle.Controls.Add(Me.Label14)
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
            Me.grbDetalle.Location = New System.Drawing.Point(301, 4)
            Me.grbDetalle.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbDetalle.Name = "grbDetalle"
            Me.grbDetalle.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbDetalle.Size = New System.Drawing.Size(611, 333)
            Me.grbDetalle.TabIndex = 1
            Me.grbDetalle.TabStop = False
            Me.grbDetalle.Text = "Detalle"
            '
            'lblSucursal
            '
            Me.lblSucursal.AutoSize = True
            Me.lblSucursal.Location = New System.Drawing.Point(373, 107)
            Me.lblSucursal.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblSucursal.Name = "lblSucursal"
            Me.lblSucursal.Size = New System.Drawing.Size(0, 17)
            Me.lblSucursal.TabIndex = 29
            '
            'Label19
            '
            Me.Label19.AutoSize = True
            Me.Label19.Location = New System.Drawing.Point(379, 107)
            Me.Label19.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label19.Name = "Label19"
            Me.Label19.Size = New System.Drawing.Size(0, 17)
            Me.Label19.TabIndex = 28
            '
            'txtPorcentaje
            '
            Me.txtPorcentaje.Location = New System.Drawing.Point(256, 136)
            Me.txtPorcentaje.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtPorcentaje.Name = "txtPorcentaje"
            Me.txtPorcentaje.Size = New System.Drawing.Size(52, 23)
            Me.txtPorcentaje.TabIndex = 14
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(235, 145)
            Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(20, 17)
            Me.Label6.TabIndex = 27
            Me.Label6.Text = "%"
            '
            'cmdAcceptDCC
            '
            Me.cmdAcceptDCC.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdAcceptDCC.Location = New System.Drawing.Point(568, 271)
            Me.cmdAcceptDCC.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdAcceptDCC.Name = "cmdAcceptDCC"
            Me.cmdAcceptDCC.Size = New System.Drawing.Size(32, 27)
            Me.cmdAcceptDCC.TabIndex = 19
            Me.cmdAcceptDCC.Text = "A"
            '
            'cboCostCenter
            '
            Me.cboCostCenter.DropDownWidth = 300
            Me.cboCostCenter.Location = New System.Drawing.Point(117, 101)
            Me.cboCostCenter.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboCostCenter.Name = "cboCostCenter"
            Me.cboCostCenter.Size = New System.Drawing.Size(257, 25)
            Me.cboCostCenter.TabIndex = 11
            '
            'lblAccountName
            '
            Me.lblAccountName.AutoSize = True
            Me.lblAccountName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAccountName.Location = New System.Drawing.Point(23, 47)
            Me.lblAccountName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblAccountName.Name = "lblAccountName"
            Me.lblAccountName.Size = New System.Drawing.Size(0, 15)
            Me.lblAccountName.TabIndex = 26
            '
            'cboDistributionCost
            '
            Me.cboDistributionCost.DropDownWidth = 300
            Me.cboDistributionCost.Location = New System.Drawing.Point(160, 272)
            Me.cboDistributionCost.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboDistributionCost.Name = "cboDistributionCost"
            Me.cboDistributionCost.Size = New System.Drawing.Size(399, 25)
            Me.cboDistributionCost.TabIndex = 18
            '
            'chkCost
            '
            Me.chkCost.AutoSize = True
            Me.chkCost.Location = New System.Drawing.Point(21, 272)
            Me.chkCost.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkCost.Name = "chkCost"
            Me.chkCost.Size = New System.Drawing.Size(133, 21)
            Me.chkCost.TabIndex = 17
            Me.chkCost.Text = "Distribuir Costos"
            '
            'txtDetail
            '
            Me.txtDetail.Location = New System.Drawing.Point(117, 175)
            Me.txtDetail.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtDetail.MaxLength = 4000
            Me.txtDetail.Multiline = True
            Me.txtDetail.Name = "txtDetail"
            Me.txtDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.txtDetail.Size = New System.Drawing.Size(481, 86)
            Me.txtDetail.TabIndex = 16
            '
            'Label15
            '
            Me.Label15.AutoSize = True
            Me.Label15.Location = New System.Drawing.Point(21, 175)
            Me.Label15.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label15.Name = "Label15"
            Me.Label15.Size = New System.Drawing.Size(82, 17)
            Me.Label15.TabIndex = 21
            Me.Label15.Text = "Descripción"
            '
            'txtBase
            '
            Me.txtBase.Location = New System.Drawing.Point(117, 136)
            Me.txtBase.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtBase.Name = "txtBase"
            Me.txtBase.Size = New System.Drawing.Size(105, 23)
            Me.txtBase.TabIndex = 13
            Me.txtBase.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtValue
            '
            Me.txtValue.Location = New System.Drawing.Point(373, 136)
            Me.txtValue.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(225, 23)
            Me.txtValue.TabIndex = 15
            Me.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label14
            '
            Me.Label14.AutoSize = True
            Me.Label14.Location = New System.Drawing.Point(23, 140)
            Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label14.Name = "Label14"
            Me.Label14.Size = New System.Drawing.Size(40, 17)
            Me.Label14.TabIndex = 18
            Me.Label14.Text = "Base"
            '
            'Label13
            '
            Me.Label13.AutoSize = True
            Me.Label13.Location = New System.Drawing.Point(320, 136)
            Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label13.Name = "Label13"
            Me.Label13.Size = New System.Drawing.Size(41, 17)
            Me.Label13.TabIndex = 17
            Me.Label13.Text = "Valor"
            '
            'lblThird
            '
            Me.lblThird.AutoSize = True
            Me.lblThird.Location = New System.Drawing.Point(309, 72)
            Me.lblThird.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblThird.Name = "lblThird"
            Me.lblThird.Size = New System.Drawing.Size(0, 17)
            Me.lblThird.TabIndex = 15
            '
            'cmdFindThird
            '
            Me.cmdFindThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird.Location = New System.Drawing.Point(256, 67)
            Me.cmdFindThird.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdFindThird.Name = "cmdFindThird"
            Me.cmdFindThird.Size = New System.Drawing.Size(32, 27)
            Me.cmdFindThird.TabIndex = 10
            Me.cmdFindThird.Text = "..."
            '
            'Label12
            '
            Me.Label12.AutoSize = True
            Me.Label12.Location = New System.Drawing.Point(21, 107)
            Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label12.Name = "Label12"
            Me.Label12.Size = New System.Drawing.Size(90, 17)
            Me.Label12.TabIndex = 11
            Me.Label12.Text = "Centro Costo"
            '
            'txtThirdParty
            '
            Me.txtThirdParty.Location = New System.Drawing.Point(117, 68)
            Me.txtThirdParty.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtThirdParty.Name = "txtThirdParty"
            Me.txtThirdParty.Size = New System.Drawing.Size(132, 23)
            Me.txtThirdParty.TabIndex = 9
            '
            'Label11
            '
            Me.Label11.AutoSize = True
            Me.Label11.Location = New System.Drawing.Point(21, 68)
            Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(58, 17)
            Me.Label11.TabIndex = 9
            Me.Label11.Text = "Tercero"
            '
            'optCredito
            '
            Me.optCredito.Location = New System.Drawing.Point(523, 29)
            Me.optCredito.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optCredito.Name = "optCredito"
            Me.optCredito.Size = New System.Drawing.Size(79, 29)
            Me.optCredito.TabIndex = 8
            Me.optCredito.Text = "Crédito"
            '
            'optDebito
            '
            Me.optDebito.Location = New System.Drawing.Point(435, 29)
            Me.optDebito.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optDebito.Name = "optDebito"
            Me.optDebito.Size = New System.Drawing.Size(87, 29)
            Me.optDebito.TabIndex = 7
            Me.optDebito.Text = "Débito"
            '
            'cmdFindAccount
            '
            Me.cmdFindAccount.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount.Location = New System.Drawing.Point(395, 26)
            Me.cmdFindAccount.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdFindAccount.Name = "cmdFindAccount"
            Me.cmdFindAccount.Size = New System.Drawing.Size(32, 27)
            Me.cmdFindAccount.TabIndex = 6
            Me.cmdFindAccount.Text = "..."
            '
            'txtAuxiliar
            '
            Me.txtAuxiliar.Location = New System.Drawing.Point(224, 29)
            Me.txtAuxiliar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtAuxiliar.Name = "txtAuxiliar"
            Me.txtAuxiliar.Size = New System.Drawing.Size(169, 23)
            Me.txtAuxiliar.TabIndex = 5
            '
            'txtSub
            '
            Me.txtSub.Location = New System.Drawing.Point(192, 29)
            Me.txtSub.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtSub.Name = "txtSub"
            Me.txtSub.Size = New System.Drawing.Size(31, 23)
            Me.txtSub.TabIndex = 4
            '
            'txtGreater
            '
            Me.txtGreater.Location = New System.Drawing.Point(160, 29)
            Me.txtGreater.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtGreater.Name = "txtGreater"
            Me.txtGreater.Size = New System.Drawing.Size(31, 23)
            Me.txtGreater.TabIndex = 3
            '
            'txtGoup
            '
            Me.txtGoup.Location = New System.Drawing.Point(139, 29)
            Me.txtGoup.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtGoup.Name = "txtGoup"
            Me.txtGoup.Size = New System.Drawing.Size(20, 23)
            Me.txtGoup.TabIndex = 2
            '
            'txtClass
            '
            Me.txtClass.Location = New System.Drawing.Point(117, 29)
            Me.txtClass.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtClass.Name = "txtClass"
            Me.txtClass.Size = New System.Drawing.Size(20, 23)
            Me.txtClass.TabIndex = 1
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(21, 34)
            Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(53, 17)
            Me.Label8.TabIndex = 0
            Me.Label8.Text = "Cuenta"
            '
            'grbTopDocument
            '
            Me.grbTopDocument.Controls.Add(Me.cmdAcceptFT)
            Me.grbTopDocument.Controls.Add(Me.txtDateD)
            Me.grbTopDocument.Controls.Add(Me.chkAplicTrans)
            Me.grbTopDocument.Controls.Add(Me.cboTransFixed)
            Me.grbTopDocument.Controls.Add(Me.txtNumDocument)
            Me.grbTopDocument.Controls.Add(Me.cboDocumentD)
            Me.grbTopDocument.Controls.Add(Me.Label5)
            Me.grbTopDocument.Controls.Add(Me.cboTransactionD)
            Me.grbTopDocument.Controls.Add(Me.Label7)
            Me.grbTopDocument.Controls.Add(Me.Label10)
            Me.grbTopDocument.Controls.Add(Me.Label9)
            Me.grbTopDocument.Location = New System.Drawing.Point(9, 4)
            Me.grbTopDocument.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbTopDocument.Name = "grbTopDocument"
            Me.grbTopDocument.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbTopDocument.Size = New System.Drawing.Size(284, 216)
            Me.grbTopDocument.TabIndex = 0
            Me.grbTopDocument.TabStop = False
            Me.grbTopDocument.Text = "Encabezado Documento"
            '
            'cmdAcceptFT
            '
            Me.cmdAcceptFT.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdAcceptFT.Location = New System.Drawing.Point(235, 175)
            Me.cmdAcceptFT.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdAcceptFT.Name = "cmdAcceptFT"
            Me.cmdAcceptFT.Size = New System.Drawing.Size(32, 27)
            Me.cmdAcceptFT.TabIndex = 7
            Me.cmdAcceptFT.Text = "A"
            '
            'txtDateD
            '
            Me.txtDateD.CustomFormat = "dd/MM/yyyy"
            Me.txtDateD.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.txtDateD.Location = New System.Drawing.Point(128, 140)
            Me.txtDateD.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtDateD.Name = "txtDateD"
            Me.txtDateD.Size = New System.Drawing.Size(137, 23)
            Me.txtDateD.TabIndex = 4
            '
            'chkAplicTrans
            '
            Me.chkAplicTrans.AutoSize = True
            Me.chkAplicTrans.Location = New System.Drawing.Point(25, 175)
            Me.chkAplicTrans.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAplicTrans.Name = "chkAplicTrans"
            Me.chkAplicTrans.Size = New System.Drawing.Size(93, 21)
            Me.chkAplicTrans.TabIndex = 5
            Me.chkAplicTrans.Text = "Trans.Fija"
            '
            'cboTransFixed
            '
            Me.cboTransFixed.DropDownWidth = 300
            Me.cboTransFixed.Location = New System.Drawing.Point(128, 175)
            Me.cboTransFixed.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboTransFixed.Name = "cboTransFixed"
            Me.cboTransFixed.Size = New System.Drawing.Size(104, 25)
            Me.cboTransFixed.TabIndex = 6
            '
            'txtNumDocument
            '
            Me.txtNumDocument.Location = New System.Drawing.Point(128, 106)
            Me.txtNumDocument.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtNumDocument.Name = "txtNumDocument"
            Me.txtNumDocument.Size = New System.Drawing.Size(137, 23)
            Me.txtNumDocument.TabIndex = 3
            '
            'cboDocumentD
            '
            Me.cboDocumentD.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboDocumentD.DropDownWidth = 300
            Me.cboDocumentD.Location = New System.Drawing.Point(128, 71)
            Me.cboDocumentD.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboDocumentD.Name = "cboDocumentD"
            Me.cboDocumentD.Size = New System.Drawing.Size(137, 25)
            Me.cboDocumentD.TabIndex = 2
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(21, 35)
            Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(93, 17)
            Me.Label5.TabIndex = 0
            Me.Label5.Text = "Comprobante"
            '
            'cboTransactionD
            '
            Me.cboTransactionD.DropDownWidth = 300
            Me.cboTransactionD.Location = New System.Drawing.Point(128, 35)
            Me.cboTransactionD.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboTransactionD.Name = "cboTransactionD"
            Me.cboTransactionD.Size = New System.Drawing.Size(137, 25)
            Me.cboTransactionD.TabIndex = 1
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(21, 71)
            Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(80, 17)
            Me.Label7.TabIndex = 2
            Me.Label7.Text = "Documento"
            '
            'Label10
            '
            Me.Label10.AutoSize = True
            Me.Label10.Location = New System.Drawing.Point(21, 110)
            Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(58, 17)
            Me.Label10.TabIndex = 5
            Me.Label10.Text = "Número"
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Location = New System.Drawing.Point(21, 148)
            Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(47, 17)
            Me.Label9.TabIndex = 4
            Me.Label9.Text = "Fecha"
            '
            'cmdClone
            '
            Me.cmdClone.Enabled = False
            Me.cmdClone.Location = New System.Drawing.Point(831, 485)
            Me.cmdClone.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdClone.Name = "cmdClone"
            Me.cmdClone.Size = New System.Drawing.Size(79, 38)
            Me.cmdClone.TabIndex = 6
            Me.cmdClone.Text = "Clonar"
            '
            'DsRolOpcion1
            '
            Me.DsRolOpcion1.DataSetName = "dsRolOpcion"
            Me.DsRolOpcion1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
            '
            'DsRolOpcion2
            '
            Me.DsRolOpcion2.DataSetName = "dsRolOpcion"
            Me.DsRolOpcion2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
            '
            'frmMovement
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.tabSelectListDetail)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmMovement"
            Me.Size = New System.Drawing.Size(1001, 773)
            Me.Controls.SetChildIndex(Me.tabSelectListDetail, 0)
            Me.tabSelectListDetail.ResumeLayout(False)
            Me.tabSelect.ResumeLayout(False)
            Me.tabSelect.PerformLayout()
            Me.grbDocument.ResumeLayout(False)
            Me.grbDocument.PerformLayout()
            Me.grbTransaction.ResumeLayout(False)
            Me.grbTransaction.PerformLayout()
            Me.grbRangeDate.ResumeLayout(False)
            Me.grbRangeDate.PerformLayout()
            Me.tabList.ResumeLayout(False)
            CType(Me.grdListMovement, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetalle.ResumeLayout(False)
            Me.tabDetalle.PerformLayout()
            Me.grbTotal.ResumeLayout(False)
            Me.grbTotal.PerformLayout()
            Me.grbButton.ResumeLayout(False)
            CType(Me.grdMovDocument, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grbDetalle.ResumeLayout(False)
            Me.grbDetalle.PerformLayout()
            Me.grbTopDocument.ResumeLayout(False)
            Me.grbTopDocument.PerformLayout()
            CType(Me.DsRolOpcion1, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.DsRolOpcion2, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmMovement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            mblnActiva = True
            typeMov = ""
            'frmPrim = Me.ParentForm
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            objDatabase = New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = gstrBackOfficeUDLName

            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Dim intDay As Integer
            Dim intMonth As Integer
            Dim intYear As Integer

            objDateOfClosing.Load()
            intDay = objDateOfClosing.Day
            intMonth = objDateOfClosing.Month
            intYear = objDateOfClosing.Year
            objDateOfClosing = Nothing

            ' el período inicial por defecto es la última fecha de cierre + 1
            Dim datInitial As New Date(intYear, intMonth, intDay)
            ' sumo un dia para que no se hagan documentos con el último dia de cierre
            datInitial = DateAdd(DateInterval.Day, 1, datInitial)
            datClosed = datInitial

            Me.dtpInitialDate.Value = datInitial

            ' combo de transacciones fijas
            Dim dsTransac As New DataSet
            Dim objTransF As New Transactions.clsFixedTransactions
            objTransF.UdlFileName = gstrBackOfficeUDLName
            objTransF.TravelAgencyID = gintTravelAgencyID
            objTransF.Code = ""
            objTransF.TransactionID = 0
            objTransF.DocumentID = 0
            dsTransac = objTransF.List
            Me.cboTransFixed.DataSource = dsTransac.Tables(0)
            Me.cboTransFixed.DisplayMember = "Description"
            Me.cboTransFixed.ValueMember = "ID"
            dsTransac = Nothing
            objTransF = Nothing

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

            'combo de comprobantes
            Dim dsTransas As New DataSet
            Dim objTrans As New Transactions.clsTransaction
            objTrans.UdlFileName = gstrBackOfficeUDLName
            objTrans.TravelAgencyID = gintTravelAgencyID
            objTrans.Name = ""
            objTrans.Code = ""
            dsTransas = objTrans.List
            Me.cboTransaction.DataSource = dsTransas.Tables(0)
            Me.cboTransaction.DisplayMember = "Name"
            Me.cboTransaction.ValueMember = "ID"

            RemoveHandler cboTransactionD.SelectedIndexChanged, AddressOf cboTransactionD_SelectedIndexChanged
            dsTransas = New DataSet
            dsTransas = objTrans.ListTransperAgency()
            Me.cboTransactionD.DataSource = dsTransas.Tables(0)
            Me.cboTransactionD.DisplayMember = "Name"
            Me.cboTransactionD.ValueMember = "ID"
            AddHandler cboTransactionD.SelectedIndexChanged, AddressOf cboTransactionD_SelectedIndexChanged

            Dim intTransactionID As Integer
            intTransactionID = dsTransas.Tables(0).Rows(0)("ID")
            LoadAccDocByTrans(intTransactionID)

            dsTransas = Nothing
            objTrans = Nothing

            '-----------------------------------------------
            'combo de cencosto
            Dim dsCencos As New DataSet
            Dim objCos As New CostCenters.clsCostCenters
            objCos.UdlFileName = gstrBackOfficeUDLName
            objCos.TravelAgencyID = gintTravelAgencyID
            objCos.IG = 0
            objCos.NoBranch = 0
            dsCencos = objCos.ListBuCC
            Me.cboCostCenter.DataSource = dsCencos.Tables(0)
            Me.cboCostCenter.DisplayMember = "Name"
            Me.cboCostCenter.ValueMember = "ID"
            dsCencos = Nothing
            objCos = Nothing
            '----------------------------------------------------

            'cargamos los combos de documentos
            gLoadComboBoxWithBasicTablesForConcepts("AccountingDocuments", Me.cboDocument)
            'gLoadComboBoxWithBasicTables("AccountingDocuments", Me.cboDocumentD)

            Me.grdMovDocument.TableStyles(0).GridColumnStyles(0).MappingName = "DocumentNumber"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(1).MappingName = "Date"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(2).MappingName = "AccountClass"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(3).MappingName = "AccountGroup"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(4).MappingName = "AccountGreater"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(5).MappingName = "SubAccount"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(6).MappingName = "AuxiliarAccount"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(7).MappingName = "MovementType"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(8).MappingName = "Value"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(9).MappingName = "Base"
            Me.grdMovDocument.TableStyles(0).GridColumnStyles(10).MappingName = "Detail"

            Dim oItem As Object
            For Each oItem In gcolPermission

                If oItem.code = 247 Then    'creacion
                    blnNew = True
                ElseIf oItem.code = 248 Then    ' modificacion
                    blnModify = True
                End If

            Next

            Me.NoEdition()

        End Sub

        Private Sub cmdFill_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFill.Click
            objMovement.CompanyID = gintCompanyID
            objMovement.InitialDate = Me.dtpInitialDate.Value
            objMovement.FinalDate = Me.dtpFinalDate.Value
            objMovement.udlFile = gstrBackOfficeUDLName

            If Me.chkAllTransactions.Checked Then
                objMovement.TransactionID = 0
            Else
                objMovement.TransactionID = Me.cboTransaction.SelectedValue
            End If

            If Me.chkAllDocuments.Checked Then
                objMovement.DocumentID = 0
                objMovement.DocumentNumber = ""
            Else
                objMovement.DocumentID = Me.cboDocument.SelectedValue
                objMovement.DocumentNumber = Me.txtNDocument.Text
            End If

            dsMovement = objMovement.List()

            mintRowCount = dsMovement.Tables(0).Rows.Count - 1

            Me.grdListMovement.DataSource = dsMovement.Tables(0)
            Me.grdListMovement.TableStyles(0).MappingName = dsMovement.Tables(0).TableName
            Me.grdListMovement.TableStyles(0).GridColumnStyles(0).MappingName = "TransactionName"
            Me.grdListMovement.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentName"
            Me.grdListMovement.TableStyles(0).GridColumnStyles(2).MappingName = "DocumentNumber"
            Me.grdListMovement.TableStyles(0).GridColumnStyles(3).MappingName = "Date"
            Me.grdListMovement.TableStyles(0).GridColumnStyles(4).MappingName = "Account"
            Me.grdListMovement.TableStyles(0).GridColumnStyles(5).MappingName = "Debito"
            Me.grdListMovement.TableStyles(0).GridColumnStyles(6).MappingName = "Credito"
            Me.grdListMovement.TableStyles(0).GridColumnStyles(7).MappingName = "Base"
            Me.grdListMovement.TableStyles(0).GridColumnStyles(8).MappingName = "ThirdPartyName"
            Me.grdListMovement.TableStyles(0).GridColumnStyles(9).MappingName = "CenterCostName"
            Me.grdListMovement.TableStyles(0).GridColumnStyles(10).MappingName = "ID"
            Me.grdListMovement.TableStyles(0).GridColumnStyles(11).MappingName = "oficina"

            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
            If Me.blnModify = True Then
                ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
                '''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True   'new
                Me.cmdClone.Enabled = True
            Else
                ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
                '''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False   'new
                Me.cmdClone.Enabled = False
            End If
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False   'eliminar
            Me.tabSelectListDetail.SelectedTab = Me.tabList

        End Sub

        Private Sub chkAllTransactions_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllTransactions.CheckedChanged
            If Me.chkAllTransactions.Checked Then
                Me.cboTransaction.Enabled = False
            Else
                Me.cboTransaction.Enabled = True
            End If
        End Sub

        Private Sub chkAllDocuments_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllDocuments.CheckedChanged
            If Me.chkAllDocuments.Checked Then
                Me.cboDocument.Enabled = False
                Me.txtNDocument.Enabled = False
            Else
                Me.cboDocument.Enabled = True
                Me.txtNDocument.Enabled = True
            End If
        End Sub

        Private Sub chkAplicTrans_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAplicTrans.CheckedChanged
            If Me.chkAplicTrans.Checked Then
                Me.cboTransFixed.Enabled = True
                Me.cmdAcceptFT.Enabled = True
            Else
                Me.cboTransFixed.Enabled = False
                Me.cmdAcceptFT.Enabled = False
            End If
        End Sub

        Private Sub chkCost_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkCost.CheckedChanged
            If Me.chkCost.Checked Then
                Me.cboDistributionCost.Enabled = True
                Me.cmdAcceptDCC.Enabled = True
            Else
                Me.cboDistributionCost.Enabled = False
                Me.cmdAcceptDCC.Enabled = False
            End If
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub tabSelectListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabSelectListDetail.Click

            ' si no dije llenar el dataset dsmovement no existe
            If dsMovement Is Nothing Then
                dsMovement = New CountableMovement.dsCountableMovement
            End If

            ' solo visualización detalle
            If Me.tabSelectListDetail.SelectedTab.Name = "tabDetalle" Then

                ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
                ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
                ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
                ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo

                dvActualDocument = New DataView
                Dim dsCopy As DataSet = dsMovement.Clone()

                If Me.grdListMovement.VisibleRowCount > 0 Then

                    Dim workRow() As DataRow

                    ' ESTE ES EL REAL
                    workRow = dsMovement.Tables(0).Select("DocumentNumber='" &
                        Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 2) &
                        "' AND DocumentName = '" &
                        Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 1) &
                        "'")

                    Dim vdia As Integer
                    Dim vmes As Integer
                    Dim vano As Integer

                    If workRow.GetLength(0) > 0 Then

                        vdia = Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 3).day
                        vmes = Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 3).month
                        vano = Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 3).year

                    Else

                        vdia = 0
                        vmes = 0
                        vano = 0

                    End If


                    Dim i As New Integer
                    For i = 0 To workRow.GetLength(0) - 1

                        If (workRow(i).Item("date")).day = vdia And
                            (workRow(i).Item("date")).month = vmes And
                            (workRow(i).Item("date")).year = vano Then

                            dsCopy.Tables(0).ImportRow(workRow(i))

                        End If

                    Next
                    workRow = Nothing

                    mintThirdID = dsCopy.Tables(0).Rows(0).Item("ThirdPartyID")
                    mintAccId = dsCopy.Tables(0).Rows(0).Item("AccountID")
                    Me.cboTransactionD.SelectedValue = dsCopy.Tables(0).Rows(0).Item("TransactionID")
                    Me.LoadAccDocByTrans(CInt(dsCopy.Tables(0).Rows(0).Item("TransactionID")))
                    Me.cboDocumentD.SelectedValue = dsCopy.Tables(0).Rows(0).Item("DocumentID")
                    Me.txtNumDocument.Text = dsCopy.Tables(0).Rows(0).Item("DocumentNumber")
                    Me.txtDateD.Text = dsCopy.Tables(0).Rows(0).Item("Date")
                    Me.txtClass.Text = dsCopy.Tables(0).Rows(0).Item("AccountClass")
                    Me.txtGoup.Text = dsCopy.Tables(0).Rows(0).Item("AccountGroup")
                    Me.txtGreater.Text = dsCopy.Tables(0).Rows(0).Item("AccountGreater")
                    Me.txtSub.Text = dsCopy.Tables(0).Rows(0).Item("SubAccount")
                    Me.txtAuxiliar.Text = dsCopy.Tables(0).Rows(0).Item("AuxiliarAccount")
                    If dsCopy.Tables(0).Rows(0).Item("MovementType") = "D" Then
                        Me.optDebito.Checked = True
                    Else
                        Me.optCredito.Checked = True
                    End If
                    Me.lblAccountName.Text = dsCopy.Tables(0).Rows(0).Item("AccountName")
                    Me.txtThirdParty.Text = dsCopy.Tables(0).Rows(0).Item("Nit")
                    Me.lblThird.Text = dsCopy.Tables(0).Rows(0).Item("ThirdPartyName")
                    Me.cboCostCenter.SelectedValue = dsCopy.Tables(0).Rows(0).Item("CenterCostID")
                    Me.txtValue.Text = dsCopy.Tables(0).Rows(0).Item("Value")
                    Me.txtValue.Text = Format(CDec(Me.txtValue.Text), "###,###,###.00")

                    Me.txtBase.Text = dsCopy.Tables(0).Rows(0).Item("Base")
                    Me.txtBase.Text = Format(CDec(Me.txtBase.Text), "###,###.###.00")
                    Me.txtDetail.Text = dsCopy.Tables(0).Rows(0).Item("Detail")

                    If dsCopy.Tables(0).Rows(0).Item("oficina") <> Nothing Then
                        Me.lblSucursal.Text = dsCopy.Tables(0).Rows(0).Item("oficina")
                    End If


                End If

                dvActualDocument.Table = dsCopy.Tables(0)
                dsCopy = Nothing


                'POR  FILTRO EN EL FOR EACH DE CALCULO QUEDAN TODOS
                'dvActualDocument.Table = dsMovement.Tables(0)

                'If Me.grdListMovement.VisibleRowCount > 0 Then

                '    dvActualDocument.RowFilter = "DocumentNumber='" & _
                '    dsMovement.Tables(0).Rows(mintCustomerID).Item("DocumentNumber") & _
                '    "' AND DocumentID = " & _
                '    dsMovement.Tables(0).Rows(mintCustomerID).Item("DocumentID")

                'End If

                Me.grdMovDocument.DataSource = dvActualDocument
                Me.grdMovDocument.TableStyles(0).MappingName = dvActualDocument.Table.TableName

                Me.CalcTotal()


            End If

            ' lista
            If Me.tabSelectListDetail.SelectedTab.Name = "tabList" Then
                ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
            End If

            If Me.tabSelectListDetail.SelectedTab.Name = "tabSelect" Then
                ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False   'primero
                ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False   'anterior
                ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False   'siguiente
                ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False   'ultimo
            End If

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListMovement)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListMovement)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListMovement, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListMovement, mintRowCount)
                Case 4 'Buscar

                Case 5 'Nuevo
                    Call NewDocument()
                Case 6 'Editar
                    Call EditDocument()
                Case 7 'Grabar
                    Call SaveDocument()
                Case 8 'Deshacer
                    Call CancelEdition()
                Case 9 'Eliminar
                    'Call DeleteDocument()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewDocument()
            mintThirdID = 0
            mintAccId = 0
            typeMov = "1"   ' es documento nuevo
            Me.minLogTransaction = 119

            dsDelMovement.Tables(0).Rows.Clear()
            dsModMovement = New CountableMovement.dsCountableMovement

            Me.grdMovDocument.DataSource = dsModMovement.CountableMovement
            Me.grdMovDocument.TableStyles(0).MappingName = dsModMovement.CountableMovement.TableName

            Me.tabSelectListDetail.SelectedTab = Me.tabDetalle
            RemoveHandler cboTransactionD.SelectedIndexChanged, AddressOf cboTransactionD_SelectedIndexChanged
            Me.cboTransactionD.SelectedValue = 0
            AddHandler cboTransactionD.SelectedIndexChanged, AddressOf cboTransactionD_SelectedIndexChanged
            'Me.cboDocumentD.SelectedValue = 0
            Me.txtNumDocument.Text = ""
            Me.txtDateD.Value = Now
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
            Me.txtTotalDebito.Text = 0
            Me.txtTotalCredito.Text = 0
            Me.txtDiferencia.Text = 0

            Format(CDec(Me.txtValue.Text), "###,###,###.00")
            Format(CDec(Me.txtBase.Text), "###,###,###.00")

            Me.Edition()

            Me.cmdAdd.Enabled = False
            Me.cmdModify.Enabled = False
            Me.cmdDelete.Enabled = False
            Me.cmdSave.Enabled = True
        End Sub

        Private Sub EditDocument()


            If Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 1) = "Deterioro de Cartera" Or
                Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 1) = "Cartera a Largo Plazo" Or
                Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 1) = "Intereses de Mora" Or
                Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 1) = "Valor Presente Neto" Then

                MessageBox.Show("Este documento no puede ser editado",
                   "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Exit Sub

            End If

            If Me.grdListMovement.VisibleRowCount > 0 Then

                ''''''''''''''''''''''''''''''''
                Try

                    objMovement.udlFile = gstrBackOfficeUDLName
                    objMovement.OfiID =
                        Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 10)
                    objMovement.TraeOfi()

                    intOfiOriginal = objMovement.Ofi1ID

                Catch ex As Exception
                    intOfiOriginal = 0
                End Try
                '''''''''''''''''''''''''

                typeMov = "2"   ' modificacion
                Me.minLogTransaction = 213

                Dim workRow() As DataRow

                workRow = dsMovement.Tables(0).Select("DocumentNumber='" &
                     Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 2) &
                     "' AND DocumentName = '" &
                     Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 1) & "'")


                Dim vdia As Integer
                Dim vmes As Integer
                Dim vano As Integer
                If workRow.GetLength(0) > 0 Then

                    vdia = Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 3).day
                    vmes = Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 3).month
                    vano = Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 3).year

                Else

                    vdia = 0
                    vmes = 0
                    vano = 0

                End If


                dsModMovement = New CountableMovement.dsCountableMovement
                dsDelMovement = New CountableMovement.dsCountableMovement

                Dim i As New Integer
                For i = 0 To workRow.GetLength(0) - 1

                    If (workRow(i).Item("date")).day = vdia And
                        (workRow(i).Item("date")).month = vmes And
                        (workRow(i).Item("date")).year = vano Then

                        dsModMovement.CountableMovement.ImportRow(workRow(i))

                    End If

                Next

                Me.grdMovDocument.DataSource = dsModMovement.CountableMovement
                Me.grdMovDocument.TableStyles(0).MappingName = dsModMovement.CountableMovement.TableName

                Me.Edition()
                Me.tabSelectListDetail.SelectedTab = Me.tabDetalle

                If Me.grdMovDocument.VisibleRowCount > 0 Then   'ya esta el primer registro

                    Me.cboTransactionD.SelectedValue = dsModMovement.Tables(0).Rows(0).Item("TransactionID")
                    Me.LoadAccDocByTrans(CInt(dsModMovement.Tables(0).Rows(0).Item("TransactionID")))
                    Me.cboDocumentD.SelectedValue = dsModMovement.Tables(0).Rows(0).Item("DocumentID")
                    Me.txtNumDocument.Text = dsModMovement.Tables(0).Rows(0).Item("DocumentNumber")
                    Me.txtDateD.Value = dsModMovement.Tables(0).Rows(0).Item("Date")
                    Me.cboTransactionD.Enabled = False
                    Me.cboDocumentD.Enabled = False
                    Me.txtNumDocument.Enabled = False
                    Me.txtDateD.Enabled = False

                    If Me.grdListMovement.VisibleColumnCount = 9 Then


                        Me.lblSucursal.Text =
                           Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 11)
                    End If


                    Dim oo As Object
                    Dim ii As System.EventArgs
                    grdMovDocument_CurrentCellChanged(oo, ii)

                End If

                Me.CalcTotal()

            End If

        End Sub

        Private Sub SaveDocument()
            ' [aarguelles 09/01/2009]
            ' Agregado para impresión de documento luego de guardar
            Dim intDocument As Integer
            ' Fin [aarguelles 09/01/2009]

            If Me.txtNumDocument.Text = "" Then

                MessageBox.Show("Su documento no se puede guardar, falta número de documento",
                    "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Exit Sub

            End If

            CalcTotal()

            If Me.txtDiferencia.Text = 0 Then

                If Me.txtDateD.Value > datClosed Then

                    ' guardo dos variables para el caso de que se borre todo el documento
                    Dim intNomerId As Integer
                    Dim strNomerDoc As String

                    If dsDelMovement.CountableMovement.Count > 0 Then

                        intNomerId = dsDelMovement.CountableMovement.Rows(0).Item("DocumentID")
                        strNomerDoc = dsDelMovement.CountableMovement.Rows(0).Item("DocumentNumber")

                        Dim intCantReg As Integer
                        intCantReg = dsModMovement.CountableMovement.Count

                        Dim row As DataRow
                        For Each row In dsDelMovement.Tables(0).Rows

                            dsModMovement.CountableMovement.ImportRow(row)
                            dsModMovement.CountableMovement.Rows(intCantReg).Delete()

                            If dsModMovement.CountableMovement.Count > intCantReg Then
                                intCantReg += 1
                            End If

                        Next
                    End If

                    objMovement.udlFile = gstrBackOfficeUDLName
                    objMovement.CompanyID = gintCompanyID
                    objMovement.CountableMovement = dsModMovement

                    If objMovement.Save() Then

                        intOfiOriginal = 0

                        Dim si As Boolean
                        si = False

                        Dim objAuditoria As New LogAuditoria.clsLog
                        objAuditoria.UdlFileName = gstrBackOfficeUDLName

                        If dsModMovement.Tables(0).Rows.Count > 0 Then

                            'objAuditoria.DocumentValue = _
                            '  Str(dsModMovement.Tables(0).Rows(0).Item("DocumentID")) & " " & _
                            ' dsModMovement.Tables(0).Rows(0).Item("DocumentNumber")
                            objAuditoria.DocumentValue = Me.cboDocumentD.Text & " " & dsModMovement.Tables(0).Rows(0).Item("DocumentNumber")
                        Else
                            objAuditoria.DocumentValue = Me.cboDocumentD.Text & " " & strNomerDoc
                            'Str(intNomerId)
                        End If

                        objAuditoria.TypeCode = minLogTransaction
                        objAuditoria.User = gstrUsuario
                        objAuditoria.Save()






                        'borramos el documento de la lista externa y lo recreamos a 
                        'partir de dsModMovement    `''''''''''''''''''''''''''''''''''

                        If dsModMovement.CountableMovement.Rows.Count > 0 Then

                            If dsMovement Is Nothing Then


                                dsMovement = New DataSet
                                Dim tblCompany As New DataTable("CountableMovement")
                                tblCompany.Columns.Add("ID", System.Type.GetType("System.Int32"))
                                tblCompany.Columns.Add("TransactionID", System.Type.GetType("System.Int32"))
                                tblCompany.Columns.Add("TransactionName", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("DocumentID", System.Type.GetType("System.Int32"))
                                tblCompany.Columns.Add("DocumentName", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("DocumentNumber", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("Date", System.Type.GetType("System.DateTime"))
                                tblCompany.Columns.Add("AccountID", System.Type.GetType("System.Int32"))
                                tblCompany.Columns.Add("AccountClass", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("AccountGroup", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("AccountGreater", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("SubAccount", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("AuxiliarAccount", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("account", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("AccountName", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("ThirdPartyID", System.Type.GetType("System.Int32"))
                                tblCompany.Columns.Add("Nit", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("ThirdPartyName", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("CenterCostID", System.Type.GetType("System.Int32"))
                                tblCompany.Columns.Add("CenterCostName", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("MovementType", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("Value", System.Type.GetType("System.Double"))
                                tblCompany.Columns.Add("Debito", System.Type.GetType("System.Double"))
                                tblCompany.Columns.Add("Credito", System.Type.GetType("System.Double"))
                                tblCompany.Columns.Add("Base", System.Type.GetType("System.Double"))
                                tblCompany.Columns.Add("Detail", System.Type.GetType("System.String"))

                                tblCompany.Columns.Add("oficina", System.Type.GetType("System.String"))



                                dsMovement.Tables.Add(tblCompany)

                                'dsMovement = New CountableMovement.dsCountableMovement
                                si = True

                            ElseIf dsMovement.Tables(0).Columns.Count = 22 Then  ' antes 22

                                dsMovement = New DataSet
                                Dim tblCompany As New DataTable("CountableMovement")
                                tblCompany.Columns.Add("ID", System.Type.GetType("System.Int32"))
                                tblCompany.Columns.Add("TransactionID", System.Type.GetType("System.Int32"))
                                tblCompany.Columns.Add("TransactionName", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("DocumentID", System.Type.GetType("System.Int32"))
                                tblCompany.Columns.Add("DocumentName", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("DocumentNumber", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("Date", System.Type.GetType("System.DateTime"))
                                tblCompany.Columns.Add("AccountID", System.Type.GetType("System.Int32"))
                                tblCompany.Columns.Add("AccountClass", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("AccountGroup", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("AccountGreater", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("SubAccount", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("AuxiliarAccount", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("account", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("AccountName", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("ThirdPartyID", System.Type.GetType("System.Int32"))
                                tblCompany.Columns.Add("Nit", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("ThirdPartyName", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("CenterCostID", System.Type.GetType("System.Int32"))
                                tblCompany.Columns.Add("CenterCostName", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("MovementType", System.Type.GetType("System.String"))
                                tblCompany.Columns.Add("Value", System.Type.GetType("System.Double"))
                                tblCompany.Columns.Add("Debito", System.Type.GetType("System.Double"))
                                tblCompany.Columns.Add("Credito", System.Type.GetType("System.Double"))
                                tblCompany.Columns.Add("Base", System.Type.GetType("System.Double"))
                                tblCompany.Columns.Add("Detail", System.Type.GetType("System.String"))

                                tblCompany.Columns.Add("oficina", System.Type.GetType("System.String"))

                                dsMovement.Tables.Add(tblCompany)

                                'dsMovement = New CountableMovement.dsCountableMovement
                                si = True

                            Else

                                Dim dvHasta As New DataView(dsMovement.Tables(0),
                                    "DocumentNumber='" &
                                    dsModMovement.CountableMovement.Rows(0).Item("DocumentNumber") &
                                    "' AND DocumentID = '" &
                                    dsModMovement.CountableMovement.Rows(0).Item("DocumentID") & "'",
                                    "ID", DataViewRowState.CurrentRows)

                                Dim uu As Integer

                                For uu = 0 To dsModMovement.CountableMovement.Rows.Count - 1

                                    Dim i As Integer
                                    i = dvHasta.Find(
                                            dsModMovement.CountableMovement.Rows(uu).Item("ID"))
                                    If i <> -1 Then
                                        dvHasta.Delete(i)

                                    End If

                                Next

                                ' los borrados
                                For uu = 0 To dsDelMovement.CountableMovement.Rows.Count - 1

                                    Dim i As Integer
                                    i = dvHasta.Find(
                                            dsDelMovement.CountableMovement.Rows(uu).Item("ID"))
                                    If i <> -1 Then

                                        dvHasta.Delete(i)
                                        mintRowCount = mintRowCount - 1

                                    End If

                                Next

                                ''''''''''''''''''''''''''''''''''''''''''''''''''''

                            End If

                            '

                            objMovement.CompanyID = gintCompanyID
                            objMovement.udlFile = gstrBackOfficeUDLName
                            objMovement.TransactionID = 0

                            objMovement.InitialDate =
                                dsModMovement.CountableMovement.Rows(0).Item("Date")
                            objMovement.FinalDate =
                                dsModMovement.CountableMovement.Rows(0).Item("Date")
                            objMovement.DocumentID =
                                dsModMovement.CountableMovement.Rows(0).Item("DocumentID")
                            objMovement.DocumentNumber =
                                dsModMovement.CountableMovement.Rows(0).Item("DocumentNumber")

                            Dim dsTemp As DataSet
                            dsTemp = objMovement.List()

                            ' [aarguelles 09/01/2009]
                            ' Agregado para impresión de documento luego de guardar
                            intDocument = dsTemp.Tables(0).Rows(0).Item("id")
                            ' Fin [aarguelles 09/01/2009]

                            Dim row As DataRow
                            For Each row In dsTemp.Tables(0).Rows

                                dsMovement.Tables(0).ImportRow(row)

                            Next
                            dsTemp = Nothing


                        Else    ' ADICIONADO cuando lo borraron todo

                            If dsMovement Is Nothing Then
                            Else
                                '''''''''''''''''''''''''''''OJOJOJOJOJOJ

                                ' necesito el documento y el id
                                If dsDelMovement.CountableMovement.Rows.Count > 0 Then

                                    Dim dvHasta As New DataView(dsMovement.Tables(0),
                                       "DocumentNumber='" &
                                        dsDelMovement.CountableMovement.Rows(0).Item("DocumentNumber") &
                                       "' AND DocumentID = '" &
                                       dsDelMovement.CountableMovement.Rows(0).Item("DocumentID") & "'",
                                      "ID", DataViewRowState.CurrentRows)

                                    Dim uu As Integer
                                    For uu = 0 To dsDelMovement.CountableMovement.Rows.Count - 1

                                        Dim i As Integer
                                        i = dvHasta.Find(
                                                dsDelMovement.CountableMovement.Rows(uu).Item("ID"))
                                        If i <> -1 Then

                                            dvHasta.Delete(i)
                                            mintRowCount = mintRowCount - 1

                                        End If

                                    Next


                                End If
                            End If


                        End If

                        If si = True Then   'Or Me.grdListMovement.CurrentRowIndex = -1

                            Me.grdListMovement.DataSource = dsMovement.Tables(0)
                            Me.grdListMovement.TableStyles(0).MappingName = dsMovement.Tables(0).TableName
                            Me.grdListMovement.TableStyles(0).GridColumnStyles(0).MappingName = "TransactionName"
                            Me.grdListMovement.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentName"
                            Me.grdListMovement.TableStyles(0).GridColumnStyles(2).MappingName = "DocumentNumber"
                            Me.grdListMovement.TableStyles(0).GridColumnStyles(3).MappingName = "Date"
                            Me.grdListMovement.TableStyles(0).GridColumnStyles(4).MappingName = "Account"
                            Me.grdListMovement.TableStyles(0).GridColumnStyles(5).MappingName = "Debito"
                            Me.grdListMovement.TableStyles(0).GridColumnStyles(6).MappingName = "Credito"
                            Me.grdListMovement.TableStyles(0).GridColumnStyles(7).MappingName = "Base"
                            Me.grdListMovement.TableStyles(0).GridColumnStyles(8).MappingName = "ThirdPartyName"
                            Me.grdListMovement.TableStyles(0).GridColumnStyles(9).MappingName = "CenterCostName"
                            Me.grdListMovement.TableStyles(0).GridColumnStyles(10).MappingName = "ID"

                        End If
                        ' fin adicion   ''''''''''''''''''''''''''''''''''''''''''''

                    End If

                    Me.NoEdition()


                    ' cuando se modifica cuenta los borrados 
                    dsMovement.AcceptChanges()
                    mintRowCount = dsMovement.Tables(0).Rows.Count - 1
                    If mintRowCount > 0 Then

                        Call gLastItem(Me.grdListMovement, mintRowCount)

                    End If
                    Me.tabSelectListDetail.SelectedTab = Me.tabList
                    PrintDocument(intDocument)

                Else
                    MsgBox("La fecha debe ser mayor al cierre")
                End If
            Else
                MsgBox("Documento descuadrado")
            End If
        End Sub

        Private Sub CancelEdition()
            dsDelMovement = New CountableMovement.dsCountableMovement
            Me.NoEdition()
        End Sub

        Private Sub cmdAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdd.Click
            typeMov = "1"   ' es documento nuevo

            mintThirdID = 0
            mintAccId = 0
            Me.tabSelectListDetail.SelectedTab = Me.tabDetalle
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

            Me.Edition()

            If Me.grdMovDocument.VisibleRowCount > 0 Then   'ya esta el primer registro

                Me.cboTransactionD.SelectedValue = dsModMovement.Tables(0).Rows(0).Item("TransactionID")
                Me.LoadAccDocByTrans(CInt(dsModMovement.Tables(0).Rows(0).Item("TransactionID")))
                Me.cboDocumentD.SelectedValue = dsModMovement.Tables(0).Rows(0).Item("DocumentID")
                Me.txtNumDocument.Text = dsModMovement.Tables(0).Rows(0).Item("DocumentNumber")
                Me.txtDateD.Value = dsModMovement.Tables(0).Rows(0).Item("Date")

                Me.cboTransactionD.Enabled = False
                Me.cboDocumentD.Enabled = False
                Me.txtNumDocument.Enabled = False
                Me.txtDateD.Enabled = False

            Else

                Me.cboTransactionD.SelectedValue = 0
                Me.cboDocumentD.SelectedValue = 0
                Me.txtNumDocument.Text = ""
                Me.txtDateD.Value = Now

            End If

            Me.cmdAdd.Enabled = False
            Me.cmdModify.Enabled = False
            Me.cmdDelete.Enabled = False
            Me.cmdSave.Enabled = True

        End Sub

        Private Sub cmdDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDelete.Click
            ' ver que el dataset no este vacio
            If Me.grdMovDocument.VisibleRowCount > 0 Then

                Dim mintDelID As New Integer
                mintDelID = Me.grdMovDocument.CurrentCell.RowNumber

                If dsModMovement.CountableMovement.Rows(mintDelID).Item("id") <> 0 Then

                    dsDelMovement.CountableMovement.ImportRow(dsModMovement.CountableMovement.Rows(mintDelID))

                End If
                dsModMovement.CountableMovement.Rows.RemoveAt(mintDelID)
                CalcTotal()

            End If

        End Sub

        Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

            If Me.txtNumDocument.Text = "" Then

                MessageBox.Show("Debe digitar el número de documento",
                        "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                Me.txtNumDocument.Focus()
                Exit Sub

            End If

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass.Text & Me.txtGoup.Text &
                                        Me.txtGreater.Text & Me.txtSub.Text &
                                        Me.txtAuxiliar.Text

            If Me.txtThirdParty.Enabled And Len(Trim(Me.txtThirdParty.Text)) = 0 Then

                MessageBox.Show("Debe seleccionar el tercero",
                    "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.txtThirdParty.Focus()
                Exit Sub

            End If

            If Me.cboTransactionD.SelectedValue = Nothing Then

                MessageBox.Show("Debe seleccionar el comprobante",
                   "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.cboTransactionD.Focus()
                Exit Sub

            End If

            If Me.cboDocumentD.SelectedValue = Nothing Then

                MessageBox.Show("Debe seleccionar el documento",
                   "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.cboDocumentD.Focus()
                Exit Sub

            End If

            If Me.cboCostCenter.Enabled And Me.cboCostCenter.SelectedValue = Nothing Then

                MessageBox.Show("Debe seleccionar el centro de costo",
                    "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.cboCostCenter.Focus()
                Exit Sub

            End If

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If Me.txtDateD.Value < datClosed Then

                MsgBox("La fecha debe ser mayor al cierre")
                Me.txtClass.Focus()
                Exit Sub

            Else

                If dsAccounts.Tables(0).Rows.Count = 0 Then

                    MsgBox("Error en la cuenta")
                    Me.txtClass.Focus()
                    Exit Sub

                Else

                    mintAccId = dsAccounts.Tables(0).Rows(0).Item("ID")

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

                If typeMov = "1" Then   ' es documento nuevo

                    Dim drNewRow As DataRow = dsModMovement.CountableMovement.NewRow
                    drNewRow("CompanyID") = gintCompanyID
                    drNewRow("AgencyBranchID") = gintTravelAgencyBranchID
                    drNewRow("DocumentID") = Me.cboDocumentD.SelectedValue
                    drNewRow("DocumentNumber") = Me.txtNumDocument.Text
                    drNewRow("Date") = Me.txtDateD.Value
                    drNewRow("Month") = Month(Me.txtDateD.Value)
                    drNewRow("Year") = Year(Me.txtDateD.Value)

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

                    If Me.optDebito.Checked Then
                        drNewRow("MovementType") = "D"
                    Else
                        drNewRow("MovementType") = "C"
                    End If
                    drNewRow("Value") = Me.txtValue.Text

                    If IsDBNull(Me.txtBase.Text) Then
                        Me.txtBase.Text = 0
                    End If
                    drNewRow("Base") = Me.txtBase.Text

                    drNewRow("Detail") = Me.txtDetail.Text
                    drNewRow("TransactionID") = Me.cboTransactionD.SelectedValue

                    dsModMovement.CountableMovement.Rows.Add(drNewRow)

                End If

                If typeMov = "2" Then   ' modificacion

                    Dim mintModID As New Integer
                    mintModID = Me.grdMovDocument.CurrentCell.RowNumber

                    If dsModMovement.CountableMovement.Rows.Count > 0 Then
                        Dim drChangeRow As DataRow = dsModMovement.CountableMovement.Rows(mintModID)

                        drChangeRow.BeginEdit()

                        drChangeRow("CompanyID") = gintCompanyID

                        If intOfiOriginal = 0 Then
                            drChangeRow("AgencyBranchID") = gintTravelAgencyBranchID
                        Else
                            drChangeRow("AgencyBranchID") = intOfiOriginal
                        End If

                        drChangeRow("DocumentID") = Me.cboDocumentD.SelectedValue
                        drChangeRow("DocumentNumber") = Me.txtNumDocument.Text
                        drChangeRow("Date") = Me.txtDateD.Value
                        drChangeRow("Month") = Month(Me.txtDateD.Value)
                        drChangeRow("Year") = Year(Me.txtDateD.Value)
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
                            drChangeRow("CenterCostID") = Me.cboCostCenter.SelectedValue
                        End If

                        If Me.optDebito.Checked Then
                            drChangeRow("MovementType") = "D"
                        Else
                            drChangeRow("MovementType") = "C"
                        End If
                        drChangeRow("Value") = Me.txtValue.Text

                        If IsDBNull(Me.txtBase.Text) Then
                            Me.txtBase.Text = 0
                        End If
                        drChangeRow("Base") = Me.txtBase.Text

                        drChangeRow("Detail") = Me.txtDetail.Text
                        drChangeRow("TransactionID") = Me.cboTransactionD.SelectedValue

                        drChangeRow.EndEdit()

                    End If

                End If

                CalcTotal()

                typeMov = ""
                Me.cmdAdd.Enabled = True
                Me.cmdModify.Enabled = True
                Me.cmdDelete.Enabled = True
                Me.cmdSave.Enabled = False

            End If  '  validacion de fecha


        End Sub

        Private Sub cmdModify_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdModify.Click
            typeMov = "2"   ' modificacion

            Me.Edition()

            If Me.grdMovDocument.VisibleRowCount > 0 Then   'ya esta el primer registro

                If dsModMovement.Tables(0).Rows(0).RowState <> DataRowState.Deleted Then

                    Me.cboTransactionD.SelectedValue = dsModMovement.Tables(0).Rows(0).Item("TransactionID")
                    Me.LoadAccDocByTrans(CInt(dsModMovement.Tables(0).Rows(0).Item("TransactionID")))
                    Me.cboDocumentD.SelectedValue = dsModMovement.Tables(0).Rows(0).Item("DocumentID")
                    Me.txtNumDocument.Text = dsModMovement.Tables(0).Rows(0).Item("DocumentNumber")
                    Me.txtDateD.Value = dsModMovement.Tables(0).Rows(0).Item("Date")


                    ''''''''''''''''''''''''''''''''''''
                    Dim mintCustomerID As New Integer
                    mintCustomerID = Me.grdMovDocument.CurrentCell.RowNumber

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

                    If objAccount.ThirdParty = False And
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
                        'Me.cboCostCenter.SelectedValue = Nothing
                        Me.chkCost.Enabled = False
                    Else
                        Me.cboCostCenter.Enabled = True
                        Me.chkCost.Enabled = True
                    End If

                    If objAccount.AccountCharacteristicID <> 0 Then
                        Me.txtBase.Enabled = True
                    Else
                        Me.txtBase.Enabled = False
                        Me.txtBase.Text = 0
                    End If

                    ''''''''''''''''''''''''''''''''''''''''''''''''

                End If

                Me.cboTransactionD.Enabled = False
                Me.cboDocumentD.Enabled = False
                Me.txtNumDocument.Enabled = False
                Me.txtDateD.Enabled = False

            End If

            Me.cmdAdd.Enabled = False
            Me.cmdModify.Enabled = False
            Me.cmdDelete.Enabled = False
            Me.cmdSave.Enabled = True

        End Sub

        Private Sub Edition()   'habilitacion de botones y campos en edicion
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'buscar
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False   'new
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            Me.tabList.Enabled = False
            Me.tabSelect.Enabled = False
            Me.chkAplicTrans.Enabled = True
            Me.cboTransFixed.Enabled = False
            Me.cboTransactionD.Enabled = True
            Me.cboDocumentD.Enabled = True
            Me.txtNumDocument.Enabled = True
            Me.txtDateD.Enabled = True
            Me.txtClass.Enabled = True
            Me.txtGoup.Enabled = True
            Me.txtGreater.Enabled = True
            Me.txtSub.Enabled = True
            Me.txtAuxiliar.Enabled = True
            Me.cmdFindAccount.Enabled = True
            Me.optDebito.Enabled = True
            Me.optCredito.Enabled = True
            Me.txtThirdParty.Enabled = True
            Me.cmdFindThird.Enabled = True
            Me.cboCostCenter.Enabled = True
            Me.chkCost.Enabled = True
            Me.cboDistributionCost.Enabled = False
            Me.txtValue.Enabled = True
            Me.txtBase.Enabled = True
            Me.txtDetail.Enabled = True
            Me.cmdAdd.Enabled = True
            Me.cmdModify.Enabled = True
            Me.cmdDelete.Enabled = True
            Me.cmdSave.Enabled = True
            Me.cboTransactionD.Focus()

        End Sub

        Private Sub NoEdition() 'deshabilitacion de botones y campos en no edicion
            Me.txtDetail.Focus()

            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True    'buscar

            If Me.blnModify = True Then
                ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True   'new
                ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
                Me.cmdClone.Enabled = True
            Else
                ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
                ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False   'new
                Me.cmdClone.Enabled = False
            End If

            If Me.blnNew = True Then
                ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True   'new
                Me.cmdClone.Enabled = True
            Else
                ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False   'new
                Me.cmdClone.Enabled = False
            End If

            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            Me.tabList.Enabled = True
            Me.grdListMovement.Enabled = True
            Me.tabSelect.Enabled = True
            Me.chkAplicTrans.Enabled = False
            Me.cboTransFixed.Enabled = False
            Me.cboTransactionD.Enabled = False
            Me.cboDocumentD.Enabled = False
            Me.txtNumDocument.Enabled = False
            Me.txtDateD.Enabled = False
            Me.txtClass.Enabled = False
            Me.txtGoup.Enabled = False
            Me.txtGreater.Enabled = False
            Me.txtSub.Enabled = False
            Me.txtAuxiliar.Enabled = False
            Me.cmdFindAccount.Enabled = False
            Me.optDebito.Enabled = False
            Me.optCredito.Enabled = False
            Me.txtThirdParty.Enabled = False
            Me.cmdFindThird.Enabled = False
            Me.cboCostCenter.Enabled = False
            Me.chkCost.Enabled = False
            Me.cboDistributionCost.Enabled = False
            Me.txtValue.Enabled = False
            Me.txtBase.Enabled = False
            Me.txtDetail.Enabled = False
            Me.cmdAdd.Enabled = False
            Me.cmdModify.Enabled = False
            Me.cmdSave.Enabled = False
            Me.cmdDelete.Enabled = False
            Me.cmdAcceptFT.Enabled = False
            Me.cmdAcceptDCC.Enabled = False

        End Sub

        Private Sub txtThirdParty_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtThirdParty.Leave
            Dim dsclient As DataSet
            mobjThridParty = New ThirdParties.clsThirdParties
            mobjThridParty.UdlFileName = gstrBackOfficeUDLName

            'mobjThridParty.ThirdPartyTypeID = 0
            mobjThridParty.DocumentNumber = Me.txtThirdParty.Text
            mobjThridParty.FirstName = "%"
            mobjThridParty.LastName = "%"
            mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID


            dsclient = mobjThridParty.List()

            If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                'MsgBox("No existe el tercero")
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

                MsgBox("Debe seleccionar un tercero")
                Me.txtThirdParty.Focus()

            End If

            mobjThridParty = Nothing
            objfrmSearchT = Nothing
        End Sub

        Private Sub txtAuxiliar_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar.Leave

            If mblnActiva Then
                objAccount = New Accounts.clsAccounts
                objAccount.UdlFileName = gstrBackOfficeUDLName
                objAccount.TravelAgencyID = gintTravelAgencyID
                objAccount.Name = "%"
                objAccount.AccountCode = Me.txtClass.Text & Me.txtGoup.Text &
                                            Me.txtGreater.Text & Me.txtSub.Text &
                                            Me.txtAuxiliar.Text

                Dim dsAccounts As DataSet
                dsAccounts = objAccount.List

                If dsAccounts.Tables(0).Rows.Count <> 0 Then

                    If dsAccounts.Tables(0).Rows(0).Item("Affectable") = False And
                        dsAccounts.Tables(0).Rows(0).Item("AccountCharacteristicID") = 0 _
                        And dsAccounts.Tables(0).Rows(0).Item("ThirdParty") = False Then

                        MsgBox("Cuenta no afectable")
                        Dim oo As Object
                        Dim ii As System.EventArgs
                        cmdFindAccount_Click(oo, ii)

                    Else

                        Me.lblAccountName.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
                        mintAccId = dsAccounts.Tables(0).Rows(0).Item("ID")

                        If dsAccounts.Tables(0).Rows(0).Item("ThirdParty") = False And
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
                        If dsAccounts.Tables(0).Rows(0).Item("CountableNature") = "D" Then
                            Me.optDebito.Checked = True
                            Me.optDebito.Focus()
                        Else
                            Me.optCredito.Checked = True
                            Me.optCredito.Focus()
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
                    Me.txtAuxiliar.Text = objAccount.AuxiliarAccount
                    Me.lblAccountName.Text = objAccount.Name
                    mintAccId = objAccount.ID

                    If objAccount.ThirdParty = False And
                        objAccount.AccountCharacteristicID = 0 Then
                        Me.txtThirdParty.Text = ""
                        Me.txtThirdParty.Enabled = False
                        Me.cmdFindThird.Enabled = False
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

                    If objAccount.CountableNature = "D" Then
                        Me.optDebito.Checked = True
                        Me.optDebito.Focus()
                    Else
                        Me.optCredito.Checked = True
                        Me.optCredito.Focus()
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
            'If mblnActiva Then

            '    objAccount = New Accounts.clsAccounts
            '    objAccount.UdlFileName = gstrBackOfficeUDLName
            '    objAccount.TravelAgencyID = gintTravelAgencyID
            '    objAccount.Name = "%"
            '    objAccount.AccountCode = Me.txtClass.Text & Me.txtGoup.Text & _
            '                                Me.txtGreater.Text & Me.txtSub.Text

            '    Dim dsAccounts As DataSet
            '    dsAccounts = objAccount.List

            '    If dsAccounts.Tables(0).Rows.Count <> 0 Then   ' no existe la cuenta

            '        Me.lblAccountName.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
            '        mintAccId = dsAccounts.Tables(0).Rows(0).Item("ID")

            '    End If

            '    dsAccounts = Nothing
            '    mobjThridParty = Nothing

            'End If
            Me.txtAuxiliar.Focus()

        End Sub

        Private Sub txtDateD_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDateD.Leave

            If Me.txtDateD.Value < datClosed Then
                MsgBox("La fecha debe ser mayor al cierre")
            Else
                Me.txtClass.Focus()
            End If

        End Sub

        Private Sub grdMovDocument_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdMovDocument.CurrentCellChanged

            Dim mintCustomerID As New Integer
            mintCustomerID = Me.grdMovDocument.CurrentCell.RowNumber

            If Me.grdMovDocument.DataSource.GetType.Name = "DataView" Then

                mintThirdID = dvActualDocument.Table.Rows(mintCustomerID).Item("ThirdPartyID")
                mintAccId = dvActualDocument.Table.Rows(mintCustomerID).Item("AccountID")
                Me.cboTransactionD.SelectedValue = dvActualDocument.Table.Rows(mintCustomerID).Item("TransactionID")
                Me.LoadAccDocByTrans(CInt(dvActualDocument.Table.Rows(mintCustomerID).Item("TransactionID")))
                Me.cboDocumentD.SelectedValue = dvActualDocument.Table.Rows(mintCustomerID).Item("DocumentID")
                Me.txtNumDocument.Text = dvActualDocument.Table.Rows(mintCustomerID).Item("DocumentNumber")
                Me.txtDateD.Text = dvActualDocument.Table.Rows(mintCustomerID).Item("Date")
                Me.txtClass.Text = dvActualDocument.Table.Rows(mintCustomerID).Item("AccountClass")
                Me.txtGoup.Text = dvActualDocument.Table.Rows(mintCustomerID).Item("AccountGroup")
                Me.txtGreater.Text = dvActualDocument.Table.Rows(mintCustomerID).Item("AccountGreater")
                Me.txtSub.Text = dvActualDocument.Table.Rows(mintCustomerID).Item("SubAccount")
                Me.txtAuxiliar.Text = dvActualDocument.Table.Rows(mintCustomerID).Item("AuxiliarAccount")
                If dvActualDocument.Table.Rows(mintCustomerID).Item("MovementType") = "D" Then
                    Me.optDebito.Checked = True
                Else
                    Me.optCredito.Checked = True
                End If
                Me.lblAccountName.Text = dvActualDocument.Table.Rows(mintCustomerID).Item("AccountName")
                Me.txtThirdParty.Text = dvActualDocument.Table.Rows(mintCustomerID).Item("Nit")
                Me.lblThird.Text = dvActualDocument.Table.Rows(mintCustomerID).Item("ThirdPartyName")
                Dim reco As Integer
                reco = dvActualDocument.Table.Rows(mintCustomerID).Item("CenterCostID")
                If reco = 0 Then
                    Me.cboCostCenter.SelectedValue = 0
                    Me.cboCostCenter.SelectedValue = 0
                Else
                    Me.cboCostCenter.SelectedValue = dvActualDocument.Table.Rows(mintCustomerID).Item("CenterCostID")
                End If
                Me.txtValue.Text = dvActualDocument.Table.Rows(mintCustomerID).Item("Value")
                Me.txtValue.Text = Format(CDec(Me.txtValue.Text), "###,###,###.00")
                Me.txtBase.Text = dvActualDocument.Table.Rows(mintCustomerID).Item("Base")
                Me.txtBase.Text = Format(CDec(Me.txtBase.Text), "###,###,###.00")
                Me.txtDetail.Text = dvActualDocument.Table.Rows(mintCustomerID).Item("Detail")

            Else

                mintThirdID = dsModMovement.Tables(0).Rows(mintCustomerID).Item("ThirdPartyID")
                mintAccId = dsModMovement.Tables(0).Rows(mintCustomerID).Item("AccountID")
                Me.cboTransactionD.SelectedValue = dsModMovement.Tables(0).Rows(mintCustomerID).Item("TransactionID")
                Me.cboDocumentD.SelectedValue = dsModMovement.Tables(0).Rows(mintCustomerID).Item("DocumentID")
                Me.txtNumDocument.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("DocumentNumber")
                Me.txtDateD.Value = dsModMovement.Tables(0).Rows(mintCustomerID).Item("Date")
                Me.txtClass.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("AccountClass")
                Me.txtGoup.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("AccountGroup")
                Me.txtGreater.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("AccountGreater")
                Me.txtSub.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("SubAccount")
                Me.txtAuxiliar.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("AuxiliarAccount")
                If dsModMovement.Tables(0).Rows(mintCustomerID).Item("MovementType") = "D" Then
                    Me.optDebito.Checked = True
                Else
                    Me.optCredito.Checked = True
                End If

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

                If objAccount.ThirdParty = False And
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
                    'Me.cboCostCenter.SelectedValue = Nothing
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
                Me.txtValue.Text = Format(CDec(Me.txtValue.Text), "###,###,###.00")
                Me.txtBase.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("Base")
                Me.txtBase.Text = Format(CDec(Me.txtBase.Text), "###,###,###.00")
                Me.txtDetail.Text = dsModMovement.Tables(0).Rows(mintCustomerID).Item("Detail")
                objAccount = Nothing

            End If

        End Sub

        Private Sub CalcTotal()

            Dim decCredit As New Decimal
            Dim decDebit As New Decimal
            decCredit = 0
            decDebit = 0

            Dim row As DataRow

            If Me.grdMovDocument.DataSource.GetType.Name = "DataView" Then

                For Each row In dvActualDocument.Table.Rows

                    If row.Item("MovementType") = "D" Then
                        decDebit += CDec(row.Item("Value"))
                    Else
                        decCredit += CDec(row.Item("Value"))
                    End If

                Next

            Else

                For Each row In dsModMovement.Tables(0).Rows

                    If Not row.RowState = DataRowState.Deleted Then

                        If row.Item("MovementType") = "D" Then
                            decDebit += CDec(row.Item("Value"))
                        Else
                            decCredit += CDec(row.Item("Value"))
                        End If

                    End If

                Next

            End If

            'Me.txtTotalDebito.Text = decDebit
            'Me.txtTotalCredito.Text = decCredit
            'Me.txtDiferencia.Text = decDebit - decCredit

            Me.txtTotalDebito.Text = Format(decDebit, "###,###,###.00") 'Modificacion rfa
            Me.txtTotalCredito.Text = Format(decCredit, "###,###,###.00") 'Modificacion rfa
            Me.txtDiferencia.Text = Format((decDebit - decCredit), "###,###,###.00") 'Modificacion rfa

        End Sub

        Private Sub cmdAcceptFT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAcceptFT.Click

            If Me.txtNumDocument.Text = "" Then

                MessageBox.Show("Debe digitar el número de documento",
                    "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                Me.txtNumDocument.Focus()
                Exit Sub

            End If

            If Me.cboTransFixed.SelectedValue <> Nothing And
                txtNumDocument.Text <> "" Then

                Dim dsTransasD As New DataSet
                Dim intTran As New Integer
                Dim intDoc As New Integer

                Dim objTransF As New Transactions.clsFixedTransactions
                objTransF.UdlFileName = gstrBackOfficeUDLName
                objTransF.TravelAgencyID = gintTravelAgencyID
                objTransF.ID = Me.cboTransFixed.SelectedValue
                objTransF.Load()

                intTran = objTransF.DocumentID
                intDoc = objTransF.TransactionID
                dsTransasD = objTransF.FixedTransactionDetails

                objTransF = Nothing

                Dim row As DataRow

                For Each row In dsTransasD.Tables(0).Rows

                    Dim drNewRow As DataRow = dsModMovement.CountableMovement.NewRow

                    drNewRow("CompanyID") = gintCompanyID
                    drNewRow("AgencyBranchID") = gintTravelAgencyBranchID
                    drNewRow("DocumentID") = intTran    'intDoc
                    drNewRow("DocumentNumber") = Me.txtNumDocument.Text
                    drNewRow("Date") = Me.txtDateD.Value
                    drNewRow("Month") = Month(Me.txtDateD.Value)
                    drNewRow("Year") = Year(Me.txtDateD.Value)
                    drNewRow("AccountID") = row.Item("AccountID")

                    objAccount = New Accounts.clsAccounts
                    objAccount.UdlFileName = gstrBackOfficeUDLName
                    objAccount.TravelAgencyID = gintTravelAgencyID
                    objAccount.AccountClass = ""
                    objAccount.AccountGroup = ""
                    objAccount.AccountGreater = ""
                    objAccount.SubAccount = ""
                    objAccount.AuxiliarAccount = ""

                    objAccount.ID = row.Item("AccountID")
                    objAccount.Load()
                    drNewRow("AccountClass") = objAccount.AccountClass
                    drNewRow("AccountGroup") = objAccount.AccountGroup
                    drNewRow("AccountGreater") = objAccount.AccountGreater
                    drNewRow("SubAccount") = objAccount.SubAccount
                    drNewRow("AuxiliarAccount") = objAccount.AuxiliarAccount

                    objAccount = Nothing

                    If IsDBNull(row.Item("ThirdPartyID")) Then
                        drNewRow("ThirdPartyID") = 0
                    Else
                        drNewRow("ThirdPartyID") = row.Item("ThirdPartyID")
                    End If

                    If IsDBNull(row.Item("CostCenterID")) Then
                        drNewRow("CenterCostID") = 0
                    Else
                        drNewRow("CenterCostID") = row.Item("CostCenterID")
                    End If

                    drNewRow("MovementType") = row.Item("MovementType")
                    drNewRow("Value") = 0
                    drNewRow("Base") = 0
                    drNewRow("Detail") = row.Item("Description")
                    drNewRow("TransactionID") = intDoc  'intTran

                    dsModMovement.CountableMovement.Rows.Add(drNewRow)

                Next

                dsTransasD = Nothing
                objAccount = Nothing

                Dim oo As Object
                Dim ii As System.EventArgs
                Me.grdMovDocument_CurrentCellChanged(oo, ii)
                Me.cmdModify_Click(oo, ii)


            Else
                If txtNumDocument.Text = "" Then
                    MsgBox("Debe digitar el número de documento")
                End If

            End If

        End Sub

        Private Sub cmdAcceptDCC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAcceptDCC.Click

            If Me.txtNumDocument.Text = "" Then

                MessageBox.Show("Debe digitar el número de documento",
                    "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                Me.txtNumDocument.Focus()
                Exit Sub

            End If

            If Me.cboDistributionCost.SelectedValue <> Nothing And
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
                    drNewRow("DocumentID") = Me.cboDocumentD.SelectedValue
                    drNewRow("DocumentNumber") = Me.txtNumDocument.Text
                    drNewRow("Date") = Me.txtDateD.Value
                    drNewRow("Month") = Month(Me.txtDateD.Value)
                    drNewRow("Year") = Year(Me.txtDateD.Value)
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

                    'drNewRow("Detail") = row.Item("Description")
                    drNewRow("Detail") = Me.txtDetail.Text

                    drNewRow("TransactionID") = Me.cboTransactionD.SelectedValue

                    dsModMovement.CountableMovement.Rows.Add(drNewRow)

                Next

                dsTransasD = Nothing
                objTrans = Nothing

                If dsModMovement.CountableMovement.Rows(mintCustomerID).Item("id") <> 0 Then

                    dsDelMovement.CountableMovement.ImportRow(dsModMovement.CountableMovement.Rows(mintCustomerID))

                End If

                'dsModMovement.CountableMovement.Rows(mintCustomerID).Delete()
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
                    Me.txtValue.Text = 0.0
                    Me.txtValue.Focus()
                End Try
                'txtValue.Text = Format(Val(txtValue.Text), "###,###,###.00") 'Modificacion rfa

            End If

        End Sub

        Private Sub txtBase_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBase.TextChanged

            If Me.txtBase.Text.Length > 0 Then

                Try
                    Format(CDec(txtBase.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtBase.Text = 0
                    Me.txtBase.Focus()
                End Try
                'txtBase.Text = Format(Val(txtBase.Text), "###,###,###.00") 'Modificacion rfa
                'If IsNumeric(txtBase.Text) Then
                '    Dim decValor As Decimal
                '    If IsNumeric(txtPorcentaje.Text) And IsNumeric(txtBase.Text) Then
                '        decValor = (CDec(txtPorcentaje.Text) * CDec(txtBase.Text)) / 100
                '        txtValue.Text = Format(decValor, "###,###,###.00")
                '    End If
                'End If
            End If

        End Sub

        Private Sub txtDetail_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDetail.Leave

            Me.cmdSave.Focus()

        End Sub

        Private Sub cmdClone_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClone.Click

            Dim strNumerdoc As String
            Dim datFechdoc As Date

            Dim objfrmClone As frmClone

            objfrmClone = New frmClone
            objfrmClone.ShowDialog()

            strNumerdoc = objfrmClone.txtNumero.Text
            datFechdoc = objfrmClone.txtDate.Value

            If datFechdoc <= datClosed Then


                MsgBox("No se puede clonar un documento con fecha menor al cierre")

            Else

                If strNumerdoc = "" Then

                    MessageBox.Show("Debe digitar el número de documento",
                        "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                    Exit Sub

                End If


                objfrmClone = Nothing

                Dim sigue As Boolean = False
                Dim dsCopyClon As New CountableMovement.dsCountableMovement
                Dim dvClone As New DataView


                If Me.grdMovDocument.DataSource.ToString = "CountableMovement" Then

                    dvClone.Table = dsModMovement.Tables(0)

                Else

                    dvClone = Me.grdMovDocument.DataSource

                End If


                If Me.grdMovDocument.VisibleRowCount > 0 Then

                    Me.txtDateD.Value = datFechdoc

                    Dim workRow() As DataRow

                    workRow = dvClone.Table.Select()

                    Dim i As New Integer
                    For i = 0 To workRow.GetLength(0) - 1

                        Dim drNewRow As DataRow = dsCopyClon.CountableMovement.NewRow

                        drNewRow("CompanyID") = gintCompanyID
                        drNewRow("AgencyBranchID") = gintTravelAgencyBranchID
                        drNewRow("DocumentID") = workRow(i).Item("DocumentID")
                        drNewRow("DocumentNumber") = strNumerdoc
                        drNewRow("Date") = datFechdoc
                        drNewRow("Month") = Month(datFechdoc)
                        drNewRow("Year") = Year(datFechdoc)

                        drNewRow("AccountID") = workRow(i).Item("AccountID")
                        drNewRow("AccountClass") = workRow(i).Item("AccountClass")
                        drNewRow("AccountGroup") = workRow(i).Item("AccountGroup")
                        drNewRow("AccountGreater") = workRow(i).Item("AccountGreater")
                        drNewRow("SubAccount") = workRow(i).Item("SubAccount")
                        drNewRow("AuxiliarAccount") = workRow(i).Item("AuxiliarAccount")
                        drNewRow("ThirdPartyID") = workRow(i).Item("ThirdPartyID")
                        drNewRow("CenterCostID") = workRow(i).Item("CenterCostID")
                        drNewRow("MovementType") = workRow(i).Item("MovementType")
                        drNewRow("Value") = workRow(i).Item("Value")
                        drNewRow("Base") = workRow(i).Item("Base")
                        drNewRow("Detail") = workRow(i).Item("Detail")
                        drNewRow("TransactionID") = workRow(i).Item("TransactionID")

                        dsCopyClon.CountableMovement.Rows.Add(drNewRow)

                        'dsCopyClon.Tables(0).ImportRow(workRow(i))

                    Next

                    workRow = Nothing
                    sigue = True

                End If

                '''''''''''''''''''''   GUARDAR
                If Me.txtDiferencia.Text = 0 And sigue Then

                    If Me.txtDateD.Value > datClosed Then

                        objMovement.udlFile = gstrBackOfficeUDLName
                        objMovement.CompanyID = gintCompanyID
                        objMovement.CountableMovement = dsCopyClon

                        If objMovement.Save() Then

                            Dim objAuditoria As New LogAuditoria.clsLog
                            objAuditoria.UdlFileName = gstrBackOfficeUDLName

                            If dsCopyClon.Tables(0).Rows.Count > 0 Then

                                objAuditoria.DocumentValue =
                                   Str(dsCopyClon.Tables(0).Rows(0).Item("DocumentID")) & " " &
                                   dsCopyClon.Tables(0).Rows(0).Item("DocumentNumber")

                            End If

                            '''objAuditoria.TypeCode = 119
                            objAuditoria.TypeCode = minLogTransaction
                            objAuditoria.User = gstrUsuario
                            objAuditoria.Save()

                        End If

                    Else

                        MsgBox("La fecha debe ser mayor al cierre")

                    End If

                Else

                    MsgBox("Documento descuadrado")

                End If

                dsCopyClon = Nothing
                dvClone = Nothing


            End If




        End Sub

        Private Sub txtClass_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtClass.KeyUp

            If e.KeyCode = Keys.F2 Then

                If dsModMovement Is Nothing Then

                Else
                    If dsModMovement.CountableMovement.Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = dsModMovement.CountableMovement.Rows.Count - 1

                        Me.txtClass.Text =
                            dsModMovement.Tables(0).Rows(intReg).Item("AccountClass")
                        Me.txtGoup.Focus()

                    End If

                End If

            End If

        End Sub

        Private Sub txtGoup_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtGoup.KeyUp

            If e.KeyCode = Keys.F2 Then

                If dsModMovement Is Nothing Then

                Else
                    If dsModMovement.CountableMovement.Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = dsModMovement.CountableMovement.Rows.Count - 1

                        Me.txtGoup.Text =
                            dsModMovement.Tables(0).Rows(intReg).Item("AccountGroup")
                        Me.txtGreater.Focus()

                    End If

                End If

            End If

        End Sub

        Private Sub txtGreater_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtGreater.KeyUp

            If e.KeyCode = Keys.F2 Then

                If dsModMovement Is Nothing Then

                Else
                    If dsModMovement.CountableMovement.Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = dsModMovement.CountableMovement.Rows.Count - 1

                        Me.txtGreater.Text =
                            dsModMovement.Tables(0).Rows(intReg).Item("AccountGreater")
                        Me.txtSub.Focus()

                    End If

                End If

            End If

        End Sub

        Private Sub txtSub_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSub.KeyUp

            If e.KeyCode = Keys.F2 Then

                If dsModMovement Is Nothing Then

                Else
                    If dsModMovement.CountableMovement.Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = dsModMovement.CountableMovement.Rows.Count - 1

                        Me.txtSub.Text =
                            dsModMovement.Tables(0).Rows(intReg).Item("SubAccount")
                        Me.txtAuxiliar.Focus()

                    End If

                End If

            End If

        End Sub

        Private Sub txtAuxiliar_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAuxiliar.KeyUp

            If e.KeyCode = Keys.F2 Then

                If dsModMovement Is Nothing Then

                Else
                    If dsModMovement.CountableMovement.Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = dsModMovement.CountableMovement.Rows.Count - 1

                        Me.txtAuxiliar.Text =
                            dsModMovement.Tables(0).Rows(intReg).Item("AuxiliarAccount")

                    End If

                End If

            End If

        End Sub

        Private Sub txtThirdParty_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtThirdParty.KeyUp

            If e.KeyCode = Keys.F2 Then

                If dsModMovement Is Nothing Then

                Else
                    If dsModMovement.CountableMovement.Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = dsModMovement.CountableMovement.Rows.Count - 1

                        '''''''''''''''''''''''''''''''''''''''''''''''''
                        mobjThridParty = New ThirdParties.clsThirdParties
                        mobjThridParty.UdlFileName = gstrBackOfficeUDLName
                        mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        mobjThridParty.ID =
                            dsModMovement.Tables(0).Rows(intReg).Item("ThirdPartyID")

                        mobjThridParty.Load()

                        Me.txtThirdParty.Text = mobjThridParty.DocumentNumber
                        mobjThridParty = Nothing
                        ''''

                    End If

                End If

            End If

        End Sub

        Private Sub txtValue_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtValue.KeyUp

            If e.KeyCode = Keys.F2 Then

                If dsModMovement Is Nothing Then

                Else
                    If dsModMovement.CountableMovement.Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = dsModMovement.CountableMovement.Rows.Count - 1

                        Me.txtValue.Text =
                            dsModMovement.Tables(0).Rows(intReg).Item("Value")

                    End If

                End If

            End If

        End Sub

        Private Sub txtBase_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBase.KeyUp

            If e.KeyCode = Keys.F2 Then

                If dsModMovement Is Nothing Then

                Else
                    If dsModMovement.CountableMovement.Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = dsModMovement.CountableMovement.Rows.Count - 1

                        Me.txtBase.Text =
                            dsModMovement.Tables(0).Rows(intReg).Item("Base")
                        Me.txtDetail.Focus()

                    End If

                End If

            End If

        End Sub

        Private Sub txtDetail_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDetail.KeyUp

            If e.KeyCode = Keys.F2 Then

                If dsModMovement Is Nothing Then

                Else
                    If dsModMovement.CountableMovement.Rows.Count > 0 Then
                        Dim intReg As Integer
                        intReg = dsModMovement.CountableMovement.Rows.Count - 1

                        Me.txtDetail.Text =
                            dsModMovement.Tables(0).Rows(intReg).Item("Detail")

                    End If

                End If

            End If

        End Sub

        Private Sub grdMovDocument_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdMovDocument.Click

            ' por rfa
            txtValue.Text = Format(CDec(txtValue.Text), "###,###,###.00") 'Modificacion rfa
            txtBase.Text = Format(CDec(txtBase.Text), "###,###,###.00") 'Modificacion rfa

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

        Private Sub cmdPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrint.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim objfrmReportView As frmReportView
            Dim intID As Integer
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try

                If Me.grdMovDocument.DataSource.GetType.Name = "DataView" Then
                    intID = dvActualDocument.Table.Rows(0).Item("ID")
                Else
                    intID = dsModMovement.Tables(0).Rows(0).Item("ID")
                End If

                PrintDocument(intID)


				'PrintDocument(intID)

			Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub


        Private Sub PrintDocument(ByVal intDocumentId As Integer)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim objfrmReportView As frmReportView
            Dim intID As Integer
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try



                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rpt_CountableMovementByDocumentNumber.rpt")
                rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                rptReport.Refresh()

                rptReport.SetParameterValue("@intID", intDocumentId)

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                objfrmReportView = New frmReportView
                'objfrmReportView.MdiParent = Me.MdiParent
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub


        Private Sub txtBase_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBase.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtPorcentaje_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPorcentaje.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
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

        Private Sub txtNumDocument_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNumDocument.LostFocus

            If Me.txtNumDocument.Text = "" Then

                MessageBox.Show("Debe digitar el número de documento",
                    "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                Me.txtNumDocument.Focus()
                Exit Sub

            End If

        End Sub


        Private Sub cboTransactionD_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboTransactionD.SelectedIndexChanged
            If cboTransactionD.SelectedIndex > -1 Then
                Call LoadAccDocByTrans()
            Else
                Me.cboTransactionD.DataSource = Nothing
            End If
        End Sub

        Private Sub LoadAccDocByTrans(Optional TranasactionID As Integer = 0)

            Dim dsDocuments As New DataSet
            Dim objDocuments As New AccountingDocuments.AccountingDocuments

            Try
                objDocuments.UdlFileName = gstrBackOfficeUDLName
                objDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
                If TranasactionID = 0 Then
                    objDocuments.TransactionID = cboTransactionD.SelectedValue
                Else
                    objDocuments.TransactionID = TranasactionID
                End If
                dsDocuments = objDocuments.List
                If dsDocuments.Tables(0).Rows.Count > 0 Then
                    Me.cboDocumentD.DataSource = dsDocuments.Tables(0)
                    Me.cboDocumentD.DisplayMember = "Name"
                    Me.cboDocumentD.ValueMember = "ID"
                Else

                    Me.cboDocumentD.DataSource = Nothing
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            Finally
                dsDocuments = Nothing
                objDocuments = Nothing
            End Try

        End Sub
    End Class
End Namespace







