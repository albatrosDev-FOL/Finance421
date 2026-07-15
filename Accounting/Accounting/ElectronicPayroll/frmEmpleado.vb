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
    Public Class frmEmpleado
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

        Private dsListEmployees As DataSet

        Private idEmployee As Integer

        Private blnModify As Boolean
        Private minLogTransaction As Integer
        Friend WithEvents DsRolOpcion1 As Rol.dsRolOpcion
        Friend WithEvents DsRolOpcion2 As Rol.dsRolOpcion
        Friend WithEvents tabDetalle As TabPage
        Friend WithEvents grbMetodopago As GroupBox
        Friend WithEvents cmbtipocuenta As ComboBox
        Friend WithEvents txtnumerocuenta As TextBox
        Friend WithEvents UscLabel22 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel23 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmbbanco As ComboBox
        Friend WithEvents cmbmetodopago As ComboBox
        Friend WithEvents UscLabel20 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel21 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdSave As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDelete As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbInfoLaboral As GroupBox
        Friend WithEvents dtpfechainiciolabor As DateTimePicker
        Friend WithEvents cmbaltoriesgo As ComboBox
        Friend WithEvents cmbfrecuenciapago As ComboBox
        Friend WithEvents cmdsubitpotrabajador As ComboBox
        Friend WithEvents cmbtipotrabajador As ComboBox
        Friend WithEvents cmbsalariointegral As ComboBox
        Friend WithEvents cmbtipocontrato As ComboBox
        Friend WithEvents txtcargo As TextBox
        Friend WithEvents UscLabel17 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel18 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel19 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel10 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel11 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtsalario As TextBox
        Friend WithEvents UscLabel12 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel13 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel16 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel14 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel15 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblThird As IntegraMenuUserC.uscLabel
        Friend WithEvents grbInfoEmpleado As GroupBox
        Friend WithEvents cmbmunicipios As ComboBox
        Friend WithEvents cmbtipoidentificacion As ComboBox
        Friend WithEvents txtcorreoelectronico As TextBox
        Friend WithEvents UscLabel8 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtcelular As TextBox
        Friend WithEvents UscLabel9 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtdireccion As TextBox
        Friend WithEvents UscLabel6 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel7 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtnumeroidentificacion As TextBox
        Friend WithEvents UscLabel5 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel4 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtsegundoapellido As TextBox
        Friend WithEvents UscLabel2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtprimerapellido As TextBox
        Friend WithEvents UscLabel3 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtsegundonombre As TextBox
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtprimernombre As TextBox
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents tabList As TabPage
        Friend WithEvents grdListEmployees As DataGrid
        Friend WithEvents DataGridTableStyle1 As DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn23 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn1 As DataGridTextBoxColumn
        Friend WithEvents tabSelectListDetail As TabControl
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

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEmpleado))
            Me.DsRolOpcion1 = New Rol.dsRolOpcion()
            Me.DsRolOpcion2 = New Rol.dsRolOpcion()
            Me.tabDetalle = New System.Windows.Forms.TabPage()
            Me.cmdDelete = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdSave = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbMetodopago = New System.Windows.Forms.GroupBox()
            Me.cmbtipocuenta = New System.Windows.Forms.ComboBox()
            Me.txtnumerocuenta = New System.Windows.Forms.TextBox()
            Me.UscLabel22 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel23 = New IntegraMenuUserC.uscLabel()
            Me.cmbbanco = New System.Windows.Forms.ComboBox()
            Me.cmbmetodopago = New System.Windows.Forms.ComboBox()
            Me.UscLabel20 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel21 = New IntegraMenuUserC.uscLabel()
            Me.grbInfoLaboral = New System.Windows.Forms.GroupBox()
            Me.dtpfechainiciolabor = New System.Windows.Forms.DateTimePicker()
            Me.cmbaltoriesgo = New System.Windows.Forms.ComboBox()
            Me.cmbfrecuenciapago = New System.Windows.Forms.ComboBox()
            Me.cmdsubitpotrabajador = New System.Windows.Forms.ComboBox()
            Me.cmbtipotrabajador = New System.Windows.Forms.ComboBox()
            Me.cmbsalariointegral = New System.Windows.Forms.ComboBox()
            Me.cmbtipocontrato = New System.Windows.Forms.ComboBox()
            Me.txtcargo = New System.Windows.Forms.TextBox()
            Me.UscLabel17 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel18 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel19 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel10 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel11 = New IntegraMenuUserC.uscLabel()
            Me.txtsalario = New System.Windows.Forms.TextBox()
            Me.UscLabel12 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel13 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel16 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel14 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel15 = New IntegraMenuUserC.uscLabel()
            Me.lblThird = New IntegraMenuUserC.uscLabel()
            Me.grbInfoEmpleado = New System.Windows.Forms.GroupBox()
            Me.cmbmunicipios = New System.Windows.Forms.ComboBox()
            Me.cmbtipoidentificacion = New System.Windows.Forms.ComboBox()
            Me.txtcorreoelectronico = New System.Windows.Forms.TextBox()
            Me.UscLabel8 = New IntegraMenuUserC.uscLabel()
            Me.txtcelular = New System.Windows.Forms.TextBox()
            Me.UscLabel9 = New IntegraMenuUserC.uscLabel()
            Me.txtdireccion = New System.Windows.Forms.TextBox()
            Me.UscLabel6 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel7 = New IntegraMenuUserC.uscLabel()
            Me.txtnumeroidentificacion = New System.Windows.Forms.TextBox()
            Me.UscLabel5 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel4 = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.txtsegundoapellido = New System.Windows.Forms.TextBox()
            Me.txtprimernombre = New System.Windows.Forms.TextBox()
            Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel2 = New IntegraMenuUserC.uscLabel()
            Me.txtsegundonombre = New System.Windows.Forms.TextBox()
            Me.UscLabel3 = New IntegraMenuUserC.uscLabel()
            Me.txtprimerapellido = New System.Windows.Forms.TextBox()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.grdListEmployees = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabSelectListDetail = New System.Windows.Forms.TabControl()
            CType(Me.DsRolOpcion1, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.DsRolOpcion2, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetalle.SuspendLayout()
            Me.grbMetodopago.SuspendLayout()
            Me.grbInfoLaboral.SuspendLayout()
            Me.grbInfoEmpleado.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdListEmployees, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabSelectListDetail.SuspendLayout()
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
            'tabDetalle
            '
            Me.tabDetalle.Controls.Add(Me.cmdDelete)
            Me.tabDetalle.Controls.Add(Me.cmdSave)
            Me.tabDetalle.Controls.Add(Me.grbMetodopago)
            Me.tabDetalle.Controls.Add(Me.grbInfoLaboral)
            Me.tabDetalle.Controls.Add(Me.grbInfoEmpleado)
            Me.tabDetalle.Location = New System.Drawing.Point(4, 22)
            Me.tabDetalle.Name = "tabDetalle"
            Me.tabDetalle.Size = New System.Drawing.Size(743, 505)
            Me.tabDetalle.TabIndex = 2
            Me.tabDetalle.Text = "Detalle"
            '
            'cmdDelete
            '
            Me.cmdDelete.Location = New System.Drawing.Point(522, 480)
            Me.cmdDelete.Name = "cmdDelete"
            Me.cmdDelete.Size = New System.Drawing.Size(75, 21)
            Me.cmdDelete.TabIndex = 23
            Me.cmdDelete.Text = "Cancelar"
            '
            'cmdSave
            '
            Me.cmdSave.Location = New System.Drawing.Point(613, 480)
            Me.cmdSave.Name = "cmdSave"
            Me.cmdSave.Size = New System.Drawing.Size(75, 21)
            Me.cmdSave.TabIndex = 22
            Me.cmdSave.Text = "Guardar"
            '
            'grbMetodopago
            '
            Me.grbMetodopago.AutoSize = True
            Me.grbMetodopago.Controls.Add(Me.cmbtipocuenta)
            Me.grbMetodopago.Controls.Add(Me.txtnumerocuenta)
            Me.grbMetodopago.Controls.Add(Me.UscLabel22)
            Me.grbMetodopago.Controls.Add(Me.UscLabel23)
            Me.grbMetodopago.Controls.Add(Me.cmbbanco)
            Me.grbMetodopago.Controls.Add(Me.cmbmetodopago)
            Me.grbMetodopago.Controls.Add(Me.UscLabel20)
            Me.grbMetodopago.Controls.Add(Me.UscLabel21)
            Me.grbMetodopago.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.grbMetodopago.Location = New System.Drawing.Point(6, 362)
            Me.grbMetodopago.Name = "grbMetodopago"
            Me.grbMetodopago.Size = New System.Drawing.Size(725, 116)
            Me.grbMetodopago.TabIndex = 4
            Me.grbMetodopago.TabStop = False
            Me.grbMetodopago.Text = "Método de pago"
            '
            'cmbtipocuenta
            '
            Me.cmbtipocuenta.FormattingEnabled = True
            Me.cmbtipocuenta.Location = New System.Drawing.Point(6, 75)
            Me.cmbtipocuenta.Name = "cmbtipocuenta"
            Me.cmbtipocuenta.Size = New System.Drawing.Size(306, 21)
            Me.cmbtipocuenta.TabIndex = 22
            '
            'txtnumerocuenta
            '
            Me.txtnumerocuenta.Location = New System.Drawing.Point(373, 75)
            Me.txtnumerocuenta.Name = "txtnumerocuenta"
            Me.txtnumerocuenta.Size = New System.Drawing.Size(306, 20)
            Me.txtnumerocuenta.TabIndex = 23
            '
            'UscLabel22
            '
            Me.UscLabel22.AutoSize = True
            Me.UscLabel22.Location = New System.Drawing.Point(370, 59)
            Me.UscLabel22.Name = "UscLabel22"
            Me.UscLabel22.Size = New System.Drawing.Size(95, 13)
            Me.UscLabel22.TabIndex = 56
            Me.UscLabel22.Text = "Número de cuenta"
            '
            'UscLabel23
            '
            Me.UscLabel23.AutoSize = True
            Me.UscLabel23.Location = New System.Drawing.Point(4, 60)
            Me.UscLabel23.Name = "UscLabel23"
            Me.UscLabel23.Size = New System.Drawing.Size(79, 13)
            Me.UscLabel23.TabIndex = 55
            Me.UscLabel23.Text = "Tipo de cuenta"
            '
            'cmbbanco
            '
            Me.cmbbanco.FormattingEnabled = True
            Me.cmbbanco.Location = New System.Drawing.Point(373, 36)
            Me.cmbbanco.Name = "cmbbanco"
            Me.cmbbanco.Size = New System.Drawing.Size(306, 21)
            Me.cmbbanco.TabIndex = 21
            '
            'cmbmetodopago
            '
            Me.cmbmetodopago.FormattingEnabled = True
            Me.cmbmetodopago.Location = New System.Drawing.Point(6, 36)
            Me.cmbmetodopago.Name = "cmbmetodopago"
            Me.cmbmetodopago.Size = New System.Drawing.Size(306, 21)
            Me.cmbmetodopago.TabIndex = 20
            '
            'UscLabel20
            '
            Me.UscLabel20.AutoSize = True
            Me.UscLabel20.Location = New System.Drawing.Point(370, 15)
            Me.UscLabel20.Name = "UscLabel20"
            Me.UscLabel20.Size = New System.Drawing.Size(38, 13)
            Me.UscLabel20.TabIndex = 53
            Me.UscLabel20.Text = "Banco"
            '
            'UscLabel21
            '
            Me.UscLabel21.AutoSize = True
            Me.UscLabel21.Location = New System.Drawing.Point(2, 23)
            Me.UscLabel21.Name = "UscLabel21"
            Me.UscLabel21.Size = New System.Drawing.Size(85, 13)
            Me.UscLabel21.TabIndex = 52
            Me.UscLabel21.Text = "Método de pago"
            '
            'grbInfoLaboral
            '
            Me.grbInfoLaboral.AutoSize = True
            Me.grbInfoLaboral.Controls.Add(Me.dtpfechainiciolabor)
            Me.grbInfoLaboral.Controls.Add(Me.cmbaltoriesgo)
            Me.grbInfoLaboral.Controls.Add(Me.cmbfrecuenciapago)
            Me.grbInfoLaboral.Controls.Add(Me.cmdsubitpotrabajador)
            Me.grbInfoLaboral.Controls.Add(Me.cmbtipotrabajador)
            Me.grbInfoLaboral.Controls.Add(Me.cmbsalariointegral)
            Me.grbInfoLaboral.Controls.Add(Me.cmbtipocontrato)
            Me.grbInfoLaboral.Controls.Add(Me.txtcargo)
            Me.grbInfoLaboral.Controls.Add(Me.UscLabel17)
            Me.grbInfoLaboral.Controls.Add(Me.UscLabel18)
            Me.grbInfoLaboral.Controls.Add(Me.UscLabel19)
            Me.grbInfoLaboral.Controls.Add(Me.UscLabel10)
            Me.grbInfoLaboral.Controls.Add(Me.UscLabel11)
            Me.grbInfoLaboral.Controls.Add(Me.txtsalario)
            Me.grbInfoLaboral.Controls.Add(Me.UscLabel12)
            Me.grbInfoLaboral.Controls.Add(Me.UscLabel13)
            Me.grbInfoLaboral.Controls.Add(Me.UscLabel16)
            Me.grbInfoLaboral.Controls.Add(Me.UscLabel14)
            Me.grbInfoLaboral.Controls.Add(Me.UscLabel15)
            Me.grbInfoLaboral.Controls.Add(Me.lblThird)
            Me.grbInfoLaboral.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.grbInfoLaboral.Location = New System.Drawing.Point(6, 201)
            Me.grbInfoLaboral.Name = "grbInfoLaboral"
            Me.grbInfoLaboral.Size = New System.Drawing.Size(725, 159)
            Me.grbInfoLaboral.TabIndex = 1
            Me.grbInfoLaboral.TabStop = False
            Me.grbInfoLaboral.Text = "Informacion laboral"
            '
            'dtpfechainiciolabor
            '
            Me.dtpfechainiciolabor.CustomFormat = "dd/MM/yyyy"
            Me.dtpfechainiciolabor.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpfechainiciolabor.Location = New System.Drawing.Point(471, 36)
            Me.dtpfechainiciolabor.Name = "dtpfechainiciolabor"
            Me.dtpfechainiciolabor.Size = New System.Drawing.Size(210, 20)
            Me.dtpfechainiciolabor.TabIndex = 13
            '
            'cmbaltoriesgo
            '
            Me.cmbaltoriesgo.FormattingEnabled = True
            Me.cmbaltoriesgo.Location = New System.Drawing.Point(240, 119)
            Me.cmbaltoriesgo.Name = "cmbaltoriesgo"
            Me.cmbaltoriesgo.Size = New System.Drawing.Size(210, 21)
            Me.cmbaltoriesgo.TabIndex = 18
            '
            'cmbfrecuenciapago
            '
            Me.cmbfrecuenciapago.FormattingEnabled = True
            Me.cmbfrecuenciapago.Location = New System.Drawing.Point(8, 119)
            Me.cmbfrecuenciapago.Name = "cmbfrecuenciapago"
            Me.cmbfrecuenciapago.Size = New System.Drawing.Size(210, 21)
            Me.cmbfrecuenciapago.TabIndex = 17
            '
            'cmdsubitpotrabajador
            '
            Me.cmdsubitpotrabajador.FormattingEnabled = True
            Me.cmdsubitpotrabajador.Location = New System.Drawing.Point(471, 76)
            Me.cmdsubitpotrabajador.Name = "cmdsubitpotrabajador"
            Me.cmdsubitpotrabajador.Size = New System.Drawing.Size(210, 21)
            Me.cmdsubitpotrabajador.TabIndex = 16
            '
            'cmbtipotrabajador
            '
            Me.cmbtipotrabajador.FormattingEnabled = True
            Me.cmbtipotrabajador.Location = New System.Drawing.Point(240, 76)
            Me.cmbtipotrabajador.Name = "cmbtipotrabajador"
            Me.cmbtipotrabajador.Size = New System.Drawing.Size(210, 21)
            Me.cmbtipotrabajador.TabIndex = 15
            '
            'cmbsalariointegral
            '
            Me.cmbsalariointegral.FormattingEnabled = True
            Me.cmbsalariointegral.Location = New System.Drawing.Point(239, 34)
            Me.cmbsalariointegral.Name = "cmbsalariointegral"
            Me.cmbsalariointegral.Size = New System.Drawing.Size(210, 21)
            Me.cmbsalariointegral.TabIndex = 12
            '
            'cmbtipocontrato
            '
            Me.cmbtipocontrato.FormattingEnabled = True
            Me.cmbtipocontrato.Location = New System.Drawing.Point(11, 34)
            Me.cmbtipocontrato.Name = "cmbtipocontrato"
            Me.cmbtipocontrato.Size = New System.Drawing.Size(210, 21)
            Me.cmbtipocontrato.TabIndex = 11
            '
            'txtcargo
            '
            Me.txtcargo.Location = New System.Drawing.Point(472, 119)
            Me.txtcargo.Name = "txtcargo"
            Me.txtcargo.Size = New System.Drawing.Size(210, 20)
            Me.txtcargo.TabIndex = 19
            '
            'UscLabel17
            '
            Me.UscLabel17.AutoSize = True
            Me.UscLabel17.Location = New System.Drawing.Point(472, 101)
            Me.UscLabel17.Name = "UscLabel17"
            Me.UscLabel17.Size = New System.Drawing.Size(35, 13)
            Me.UscLabel17.TabIndex = 48
            Me.UscLabel17.Text = "Cargo"
            '
            'UscLabel18
            '
            Me.UscLabel18.AutoSize = True
            Me.UscLabel18.Location = New System.Drawing.Point(239, 103)
            Me.UscLabel18.Name = "UscLabel18"
            Me.UscLabel18.Size = New System.Drawing.Size(56, 13)
            Me.UscLabel18.TabIndex = 46
            Me.UscLabel18.Text = "Alto riesgo"
            '
            'UscLabel19
            '
            Me.UscLabel19.AutoSize = True
            Me.UscLabel19.Location = New System.Drawing.Point(10, 105)
            Me.UscLabel19.Name = "UscLabel19"
            Me.UscLabel19.Size = New System.Drawing.Size(102, 13)
            Me.UscLabel19.TabIndex = 44
            Me.UscLabel19.Text = "Frecuencia de pago"
            '
            'UscLabel10
            '
            Me.UscLabel10.AutoSize = True
            Me.UscLabel10.Location = New System.Drawing.Point(470, 59)
            Me.UscLabel10.Name = "UscLabel10"
            Me.UscLabel10.Size = New System.Drawing.Size(108, 13)
            Me.UscLabel10.TabIndex = 41
            Me.UscLabel10.Text = "Subtipo de trabajador"
            '
            'UscLabel11
            '
            Me.UscLabel11.AutoSize = True
            Me.UscLabel11.Location = New System.Drawing.Point(237, 61)
            Me.UscLabel11.Name = "UscLabel11"
            Me.UscLabel11.Size = New System.Drawing.Size(93, 13)
            Me.UscLabel11.TabIndex = 39
            Me.UscLabel11.Text = "Tipo de trabajador"
            '
            'txtsalario
            '
            Me.txtsalario.Location = New System.Drawing.Point(8, 78)
            Me.txtsalario.Name = "txtsalario"
            Me.txtsalario.Size = New System.Drawing.Size(210, 20)
            Me.txtsalario.TabIndex = 14
            '
            'UscLabel12
            '
            Me.UscLabel12.AutoSize = True
            Me.UscLabel12.Location = New System.Drawing.Point(8, 62)
            Me.UscLabel12.Name = "UscLabel12"
            Me.UscLabel12.Size = New System.Drawing.Size(39, 13)
            Me.UscLabel12.TabIndex = 37
            Me.UscLabel12.Text = "Salario"
            '
            'UscLabel13
            '
            Me.UscLabel13.AutoSize = True
            Me.UscLabel13.Location = New System.Drawing.Point(233, 96)
            Me.UscLabel13.Name = "UscLabel13"
            Me.UscLabel13.Size = New System.Drawing.Size(0, 13)
            Me.UscLabel13.TabIndex = 36
            '
            'UscLabel16
            '
            Me.UscLabel16.AutoSize = True
            Me.UscLabel16.Location = New System.Drawing.Point(469, 16)
            Me.UscLabel16.Name = "UscLabel16"
            Me.UscLabel16.Size = New System.Drawing.Size(102, 13)
            Me.UscLabel16.TabIndex = 34
            Me.UscLabel16.Text = "Fecha Inicio labores"
            '
            'UscLabel14
            '
            Me.UscLabel14.AutoSize = True
            Me.UscLabel14.Location = New System.Drawing.Point(237, 19)
            Me.UscLabel14.Name = "UscLabel14"
            Me.UscLabel14.Size = New System.Drawing.Size(77, 13)
            Me.UscLabel14.TabIndex = 24
            Me.UscLabel14.Text = "Salario Integral"
            '
            'UscLabel15
            '
            Me.UscLabel15.AutoSize = True
            Me.UscLabel15.Location = New System.Drawing.Point(7, 21)
            Me.UscLabel15.Name = "UscLabel15"
            Me.UscLabel15.Size = New System.Drawing.Size(85, 13)
            Me.UscLabel15.TabIndex = 22
            Me.UscLabel15.Text = "Tipo de contrato"
            '
            'lblThird
            '
            Me.lblThird.AutoSize = True
            Me.lblThird.Location = New System.Drawing.Point(232, 55)
            Me.lblThird.Name = "lblThird"
            Me.lblThird.Size = New System.Drawing.Size(0, 13)
            Me.lblThird.TabIndex = 15
            '
            'grbInfoEmpleado
            '
            Me.grbInfoEmpleado.Controls.Add(Me.cmbmunicipios)
            Me.grbInfoEmpleado.Controls.Add(Me.cmbtipoidentificacion)
            Me.grbInfoEmpleado.Controls.Add(Me.txtcorreoelectronico)
            Me.grbInfoEmpleado.Controls.Add(Me.UscLabel8)
            Me.grbInfoEmpleado.Controls.Add(Me.txtcelular)
            Me.grbInfoEmpleado.Controls.Add(Me.UscLabel9)
            Me.grbInfoEmpleado.Controls.Add(Me.txtdireccion)
            Me.grbInfoEmpleado.Controls.Add(Me.UscLabel6)
            Me.grbInfoEmpleado.Controls.Add(Me.UscLabel7)
            Me.grbInfoEmpleado.Controls.Add(Me.txtnumeroidentificacion)
            Me.grbInfoEmpleado.Controls.Add(Me.UscLabel5)
            Me.grbInfoEmpleado.Controls.Add(Me.UscLabel4)
            Me.grbInfoEmpleado.Controls.Add(Me.Label5)
            Me.grbInfoEmpleado.Controls.Add(Me.txtsegundoapellido)
            Me.grbInfoEmpleado.Controls.Add(Me.txtprimernombre)
            Me.grbInfoEmpleado.Controls.Add(Me.UscLabel1)
            Me.grbInfoEmpleado.Controls.Add(Me.UscLabel2)
            Me.grbInfoEmpleado.Controls.Add(Me.txtsegundonombre)
            Me.grbInfoEmpleado.Controls.Add(Me.UscLabel3)
            Me.grbInfoEmpleado.Controls.Add(Me.txtprimerapellido)
            Me.grbInfoEmpleado.Location = New System.Drawing.Point(7, 5)
            Me.grbInfoEmpleado.Name = "grbInfoEmpleado"
            Me.grbInfoEmpleado.Size = New System.Drawing.Size(724, 194)
            Me.grbInfoEmpleado.TabIndex = 0
            Me.grbInfoEmpleado.TabStop = False
            Me.grbInfoEmpleado.Text = "Informacion del empleado"
            '
            'cmbmunicipios
            '
            Me.cmbmunicipios.FormattingEnabled = True
            Me.cmbmunicipios.Location = New System.Drawing.Point(7, 123)
            Me.cmbmunicipios.Name = "cmbmunicipios"
            Me.cmbmunicipios.Size = New System.Drawing.Size(306, 21)
            Me.cmbmunicipios.TabIndex = 7
            '
            'cmbtipoidentificacion
            '
            Me.cmbtipoidentificacion.FormattingEnabled = True
            Me.cmbtipoidentificacion.Location = New System.Drawing.Point(6, 40)
            Me.cmbtipoidentificacion.Name = "cmbtipoidentificacion"
            Me.cmbtipoidentificacion.Size = New System.Drawing.Size(306, 21)
            Me.cmbtipoidentificacion.TabIndex = 1
            '
            'txtcorreoelectronico
            '
            Me.txtcorreoelectronico.Location = New System.Drawing.Point(371, 164)
            Me.txtcorreoelectronico.Name = "txtcorreoelectronico"
            Me.txtcorreoelectronico.Size = New System.Drawing.Size(306, 20)
            Me.txtcorreoelectronico.TabIndex = 10
            '
            'UscLabel8
            '
            Me.UscLabel8.AutoSize = True
            Me.UscLabel8.Location = New System.Drawing.Point(368, 148)
            Me.UscLabel8.Name = "UscLabel8"
            Me.UscLabel8.Size = New System.Drawing.Size(94, 13)
            Me.UscLabel8.TabIndex = 20
            Me.UscLabel8.Text = "Correo Electrónico"
            '
            'txtcelular
            '
            Me.txtcelular.Location = New System.Drawing.Point(6, 164)
            Me.txtcelular.Name = "txtcelular"
            Me.txtcelular.Size = New System.Drawing.Size(306, 20)
            Me.txtcelular.TabIndex = 9
            '
            'UscLabel9
            '
            Me.UscLabel9.AutoSize = True
            Me.UscLabel9.Location = New System.Drawing.Point(6, 148)
            Me.UscLabel9.Name = "UscLabel9"
            Me.UscLabel9.Size = New System.Drawing.Size(39, 13)
            Me.UscLabel9.TabIndex = 18
            Me.UscLabel9.Text = "Celular"
            '
            'txtdireccion
            '
            Me.txtdireccion.Location = New System.Drawing.Point(372, 124)
            Me.txtdireccion.Name = "txtdireccion"
            Me.txtdireccion.Size = New System.Drawing.Size(306, 20)
            Me.txtdireccion.TabIndex = 8
            '
            'UscLabel6
            '
            Me.UscLabel6.AutoSize = True
            Me.UscLabel6.Location = New System.Drawing.Point(369, 108)
            Me.UscLabel6.Name = "UscLabel6"
            Me.UscLabel6.Size = New System.Drawing.Size(52, 13)
            Me.UscLabel6.TabIndex = 16
            Me.UscLabel6.Text = "Dirección"
            '
            'UscLabel7
            '
            Me.UscLabel7.AutoSize = True
            Me.UscLabel7.Location = New System.Drawing.Point(7, 108)
            Me.UscLabel7.Name = "UscLabel7"
            Me.UscLabel7.Size = New System.Drawing.Size(52, 13)
            Me.UscLabel7.TabIndex = 14
            Me.UscLabel7.Text = "Municipio"
            '
            'txtnumeroidentificacion
            '
            Me.txtnumeroidentificacion.Location = New System.Drawing.Point(371, 42)
            Me.txtnumeroidentificacion.Name = "txtnumeroidentificacion"
            Me.txtnumeroidentificacion.Size = New System.Drawing.Size(306, 20)
            Me.txtnumeroidentificacion.TabIndex = 2
            '
            'UscLabel5
            '
            Me.UscLabel5.AutoSize = True
            Me.UscLabel5.Location = New System.Drawing.Point(368, 26)
            Me.UscLabel5.Name = "UscLabel5"
            Me.UscLabel5.Size = New System.Drawing.Size(124, 13)
            Me.UscLabel5.TabIndex = 12
            Me.UscLabel5.Text = "Numero de identificación"
            '
            'UscLabel4
            '
            Me.UscLabel4.AutoSize = True
            Me.UscLabel4.Location = New System.Drawing.Point(6, 26)
            Me.UscLabel4.Name = "UscLabel4"
            Me.UscLabel4.Size = New System.Drawing.Size(108, 13)
            Me.UscLabel4.TabIndex = 10
            Me.UscLabel4.Text = "Tipo de identificación"
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(7, 66)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(76, 13)
            Me.Label5.TabIndex = 0
            Me.Label5.Text = "Primer Nombre"
            '
            'txtsegundoapellido
            '
            Me.txtsegundoapellido.Location = New System.Drawing.Point(534, 84)
            Me.txtsegundoapellido.Name = "txtsegundoapellido"
            Me.txtsegundoapellido.Size = New System.Drawing.Size(144, 20)
            Me.txtsegundoapellido.TabIndex = 6
            '
            'txtprimernombre
            '
            Me.txtprimernombre.Location = New System.Drawing.Point(7, 84)
            Me.txtprimernombre.Name = "txtprimernombre"
            Me.txtprimernombre.Size = New System.Drawing.Size(144, 20)
            Me.txtprimernombre.TabIndex = 3
            '
            'UscLabel1
            '
            Me.UscLabel1.AutoSize = True
            Me.UscLabel1.Location = New System.Drawing.Point(166, 66)
            Me.UscLabel1.Name = "UscLabel1"
            Me.UscLabel1.Size = New System.Drawing.Size(90, 13)
            Me.UscLabel1.TabIndex = 4
            Me.UscLabel1.Text = "Segundo Nombre"
            '
            'UscLabel2
            '
            Me.UscLabel2.AutoSize = True
            Me.UscLabel2.Location = New System.Drawing.Point(536, 67)
            Me.UscLabel2.Name = "UscLabel2"
            Me.UscLabel2.Size = New System.Drawing.Size(90, 13)
            Me.UscLabel2.TabIndex = 8
            Me.UscLabel2.Text = "Segundo Apellido"
            '
            'txtsegundonombre
            '
            Me.txtsegundonombre.Location = New System.Drawing.Point(169, 84)
            Me.txtsegundonombre.Name = "txtsegundonombre"
            Me.txtsegundonombre.Size = New System.Drawing.Size(144, 20)
            Me.txtsegundonombre.TabIndex = 4
            '
            'UscLabel3
            '
            Me.UscLabel3.AutoSize = True
            Me.UscLabel3.Location = New System.Drawing.Point(376, 66)
            Me.UscLabel3.Name = "UscLabel3"
            Me.UscLabel3.Size = New System.Drawing.Size(76, 13)
            Me.UscLabel3.TabIndex = 6
            Me.UscLabel3.Text = "Primer Apellido"
            '
            'txtprimerapellido
            '
            Me.txtprimerapellido.Location = New System.Drawing.Point(372, 84)
            Me.txtprimerapellido.Name = "txtprimerapellido"
            Me.txtprimerapellido.Size = New System.Drawing.Size(144, 20)
            Me.txtprimerapellido.TabIndex = 5
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.grdListEmployees)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(743, 502)
            Me.tabList.TabIndex = 1
            Me.tabList.Text = "Lista"
            '
            'grdListEmployees
            '
            Me.grdListEmployees.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdListEmployees.DataMember = ""
            Me.grdListEmployees.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListEmployees.Location = New System.Drawing.Point(3, 3)
            Me.grdListEmployees.Name = "grdListEmployees"
            Me.grdListEmployees.ReadOnly = True
            Me.grdListEmployees.Size = New System.Drawing.Size(679, 444)
            Me.grdListEmployees.TabIndex = 0
            Me.grdListEmployees.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListEmployees
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Tipo documento"
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Documento"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn3.Width = 300
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Tipo Empleado"
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Celular"
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Direccion"
            Me.DataGridTextBoxColumn6.Width = 200
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Correo Electronico"
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Fecha Incio Labor"
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Format = ""
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.Width = -1
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.Width = -1
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.Width = -1
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.Width = -1
            '
            'tabSelectListDetail
            '
            Me.tabSelectListDetail.Controls.Add(Me.tabList)
            Me.tabSelectListDetail.Controls.Add(Me.tabDetalle)
            Me.tabSelectListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabSelectListDetail.Location = New System.Drawing.Point(0, 59)
            Me.tabSelectListDetail.Name = "tabSelectListDetail"
            Me.tabSelectListDetail.SelectedIndex = 0
            Me.tabSelectListDetail.Size = New System.Drawing.Size(751, 531)
            Me.tabSelectListDetail.TabIndex = 0
            '
            'frmEmpleado
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabSelectListDetail)
            Me.Name = "frmEmpleado"
            Me.Size = New System.Drawing.Size(751, 590)
            Me.Controls.SetChildIndex(Me.tabSelectListDetail, 0)
            CType(Me.DsRolOpcion1, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.DsRolOpcion2, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetalle.ResumeLayout(False)
            Me.tabDetalle.PerformLayout()
            Me.grbMetodopago.ResumeLayout(False)
            Me.grbMetodopago.PerformLayout()
            Me.grbInfoLaboral.ResumeLayout(False)
            Me.grbInfoLaboral.PerformLayout()
            Me.grbInfoEmpleado.ResumeLayout(False)
            Me.grbInfoEmpleado.PerformLayout()
            Me.tabList.ResumeLayout(False)
            CType(Me.grdListEmployees, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabSelectListDetail.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmMovement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            mblnActiva = True
            typeMov = ""

            objDatabase = New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = gstrBackOfficeUDLName

            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID



            'combo de tipo documento 
            Dim dsTypeDocuments As New DataSet
            Dim objTypeDocuments As New Transactions.clsTransactionPayroll
            objTypeDocuments.UdlFileName = gstrBackOfficeUDLName
            objTypeDocuments.TravelAgencyID = gintTravelAgencyID
            objTypeDocuments.Name = ""
            objTypeDocuments.Code = ""
            dsTypeDocuments = objTypeDocuments.ListTypeDocuments
            Me.cmbtipoidentificacion.DataSource = dsTypeDocuments.Tables(0)
            Me.cmbtipoidentificacion.DisplayMember = "Name"
            Me.cmbtipoidentificacion.ValueMember = "ID"

            dsTypeDocuments = Nothing
            objTypeDocuments = Nothing

            'Combo Ciudades 
            Dim dsListCities As New DataSet
            Dim objListCities As New Transactions.clsTransactionPayroll
            objListCities.UdlFileName = gstrBackOfficeUDLName
            objListCities.TravelAgencyID = gintTravelAgencyID
            objListCities.Name = ""
            objListCities.Code = ""
            dsListCities = objListCities.ListCities
            Me.cmbmunicipios.DataSource = dsListCities.Tables(0)
            Me.cmbmunicipios.DisplayMember = "Name"
            Me.cmbmunicipios.ValueMember = "ID"

            dsListCities = Nothing
            objListCities = Nothing

            'Combo tipo de contractos 
            Dim dsTypeContract As New DataSet
            Dim objTypeContract As New Transactions.clsTransactionPayroll
            objTypeContract.UdlFileName = gstrBackOfficeUDLName
            objTypeContract.TravelAgencyID = gintTravelAgencyID
            objTypeContract.Name = ""
            objTypeContract.Code = ""
            dsTypeContract = objTypeContract.listTypeContract
            Me.cmbtipocontrato.DataSource = dsTypeContract.Tables(0)
            Me.cmbtipocontrato.DisplayMember = "Name"
            Me.cmbtipocontrato.ValueMember = "ID"

            dsTypeContract = Nothing
            objListCities = Nothing

            'Combo tipo trabajador  
            Dim dsTypeJobs As New DataSet
            Dim objTypeJobs As New Transactions.clsTransactionPayroll
            objTypeJobs.UdlFileName = gstrBackOfficeUDLName
            objTypeJobs.TravelAgencyID = gintTravelAgencyID
            objTypeJobs.Name = ""
            objTypeJobs.Code = ""
            dsTypeJobs = objTypeJobs.listTypeJobs
            Me.cmbtipotrabajador.DataSource = dsTypeJobs.Tables(0)
            Me.cmbtipotrabajador.DisplayMember = "Name"
            Me.cmbtipotrabajador.ValueMember = "ID"

            dsTypeJobs = Nothing
            objListCities = Nothing

            'Combo subtipo trabajador  
            Dim dsSubTypeJobs As New DataSet
            Dim objSubTypeJobs As New Transactions.clsTransactionPayroll
            objSubTypeJobs.UdlFileName = gstrBackOfficeUDLName
            objSubTypeJobs.TravelAgencyID = gintTravelAgencyID
            objSubTypeJobs.Name = ""
            objSubTypeJobs.Code = ""
            dsSubTypeJobs = objSubTypeJobs.listSubTypeJobs
            Me.cmdsubitpotrabajador.DataSource = dsSubTypeJobs.Tables(0)
            Me.cmdsubitpotrabajador.DisplayMember = "Name"
            Me.cmdsubitpotrabajador.ValueMember = "ID"

            dsSubTypeJobs = Nothing
            objSubTypeJobs = Nothing

            'Combo frecuencia de pago 
            Dim dsPaymentFrequency As New DataSet
            Dim objPaymentFrequency As New Transactions.clsTransactionPayroll
            objPaymentFrequency.UdlFileName = gstrBackOfficeUDLName
            objPaymentFrequency.TravelAgencyID = gintTravelAgencyID
            objPaymentFrequency.Name = ""
            objPaymentFrequency.Code = ""
            dsPaymentFrequency = objPaymentFrequency.listPaymentFrequency
            Me.cmbfrecuenciapago.DataSource = dsPaymentFrequency.Tables(0)
            Me.cmbfrecuenciapago.DisplayMember = "Name"
            Me.cmbfrecuenciapago.ValueMember = "ID"

            dsPaymentFrequency = Nothing
            objPaymentFrequency = Nothing

            'Combo metodo de pago 
            Dim dsPaymentMethod As New DataSet
            Dim objPaymentMethod As New Transactions.clsTransactionPayroll
            objPaymentMethod.UdlFileName = gstrBackOfficeUDLName
            objPaymentMethod.TravelAgencyID = gintTravelAgencyID
            objPaymentMethod.Name = ""
            objPaymentMethod.Code = ""
            dsPaymentMethod = objPaymentMethod.listPaymentMethod
            Me.cmbmetodopago.DataSource = dsPaymentMethod.Tables(0)
            Me.cmbmetodopago.DisplayMember = "Name"
            Me.cmbmetodopago.ValueMember = "ID"

            dsPaymentMethod = Nothing
            objPaymentMethod = Nothing

            'Combo bancos 
            Dim dsBanks As New DataSet
            Dim objBanks As New Transactions.clsTransactionPayroll
            objBanks.UdlFileName = gstrBackOfficeUDLName
            objBanks.TravelAgencyID = gintTravelAgencyID
            objBanks.Name = ""
            objBanks.Code = ""
            dsBanks = objBanks.listBanks
            Me.cmbbanco.DataSource = dsBanks.Tables(0)
            Me.cmbbanco.DisplayMember = "Name"
            Me.cmbbanco.ValueMember = "ID"

            dsBanks = Nothing
            objBanks = Nothing


            'Combo salario integral
            Dim dsIntegralpay As New DataSet
            Dim objIntegralpay As New Transactions.clsTransactionPayroll
            objIntegralpay.UdlFileName = gstrBackOfficeUDLName
            objIntegralpay.Name = ""
            objIntegralpay.Code = ""
            dsIntegralpay = objIntegralpay.listIntegralSalary
            Me.cmbsalariointegral.DataSource = dsIntegralpay.Tables(0)
            Me.cmbsalariointegral.DisplayMember = "Name"
            Me.cmbsalariointegral.ValueMember = "ID"

            dsIntegralpay = Nothing
            objIntegralpay = Nothing


            'Combo Alto riesgo
            Dim dsHighRisk As New DataSet
            Dim objHighRisk As New Transactions.clsTransactionPayroll
            objHighRisk.UdlFileName = gstrBackOfficeUDLName
            objHighRisk.Name = ""
            objHighRisk.Code = ""
            dsHighRisk = objHighRisk.listHighRisk
            Me.cmbaltoriesgo.DataSource = dsHighRisk.Tables(0)
            Me.cmbaltoriesgo.DisplayMember = "Name"
            Me.cmbaltoriesgo.ValueMember = "ID"

            dsHighRisk = Nothing
            objHighRisk = Nothing



            'Combo tipo de cuenta
            Dim dstypeAccount As New DataSet
            Dim objtypeAccount As New Transactions.clsTransactionPayroll
            objtypeAccount.UdlFileName = gstrBackOfficeUDLName
            objtypeAccount.Name = ""
            objtypeAccount.Code = ""
            dstypeAccount = objtypeAccount.listAccountTypes
            Me.cmbtipocuenta.DataSource = dstypeAccount.Tables(0)
            Me.cmbtipocuenta.DisplayMember = "Name"
            Me.cmbtipocuenta.ValueMember = "ID"

            dstypeAccount = Nothing
            objtypeAccount = Nothing


        End Sub

        Private Sub NewDocument()

            Me.tabSelectListDetail.SelectedTab = Me.tabDetalle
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

            ' solo visualización detalle, poner que la grilla tenga registro
            If Me.tabSelectListDetail.SelectedTab.Name = "tabList" And
                Me.grdListEmployees.VisibleRowCount > 0 Then

                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)



                Dim objEmployee As New Transactions.clsTransactionPayroll
                objEmployee.UdlFileName = gstrBackOfficeUDLName

                ' Id, esto sustituir en pagos por workrow
                Dim workRow() As DataRow
                workRow = dsListEmployees.Tables(0).Select("Documento='" &
                   Me.grdListEmployees.Item(Me.grdListEmployees.CurrentCell.RowNumber, 1) &
                   "'")
                objEmployee.DocumentNumber = workRow(0).Item("Documento")
                objEmployee.Busqueda = 4
                workRow = Nothing
                '

                Dim dsEdicionEmployees As New DataSet
                objEmployee.DataEmployees()
                dsEdicionEmployees = objEmployee.EditionEmployees

                If dsEdicionEmployees.Tables(0).Rows.Count > 0 Then
                    Me.idEmployee = dsEdicionEmployees.Tables(0).Rows(0).Item("Id")
                    Me.cmbtipoidentificacion.SelectedValue = dsEdicionEmployees.Tables(0).Rows(0).Item("IdTipoDocumento").ToString()
                    Me.txtnumeroidentificacion.Text = dsEdicionEmployees.Tables(0).Rows(0).Item("Documento").ToString()
                    Me.txtprimernombre.Text = dsEdicionEmployees.Tables(0).Rows(0).Item("PrimerNombre").ToString()
                    Me.txtsegundonombre.Text = dsEdicionEmployees.Tables(0).Rows(0).Item("SegundoNombre").ToString()
                    Me.txtprimerapellido.Text = dsEdicionEmployees.Tables(0).Rows(0).Item("PrimerApellido").ToString()
                    Me.txtsegundoapellido.Text = dsEdicionEmployees.Tables(0).Rows(0).Item("SegundoApellido").ToString()
                    Me.cmbmunicipios.SelectedValue = dsEdicionEmployees.Tables(0).Rows(0).Item("IdMunicipio").ToString()
                    Me.txtdireccion.Text = dsEdicionEmployees.Tables(0).Rows(0).Item("Direccion").ToString()
                    Me.txtcelular.Text = dsEdicionEmployees.Tables(0).Rows(0).Item("Celular").ToString()
                    Me.txtcorreoelectronico.Text = dsEdicionEmployees.Tables(0).Rows(0).Item("CorreoElectronico").ToString()
                    Me.cmbtipocontrato.SelectedValue = dsEdicionEmployees.Tables(0).Rows(0).Item("IdTipoContrato").ToString()
                    Me.cmbsalariointegral.SelectedValue = dsEdicionEmployees.Tables(0).Rows(0).Item("SalarioIntegral").ToString()
                    Me.dtpfechainiciolabor.Value = dsEdicionEmployees.Tables(0).Rows(0).Item("fechaInicioLabores")
                    Me.cmbtipotrabajador.SelectedValue = dsEdicionEmployees.Tables(0).Rows(0).Item("IdTipoTrabajador").ToString()
                    Me.cmdsubitpotrabajador.SelectedValue = dsEdicionEmployees.Tables(0).Rows(0).Item("IdSubTipoTrabajador").ToString()
                    Me.cmbfrecuenciapago.SelectedValue = dsEdicionEmployees.Tables(0).Rows(0).Item("IdFrecuenciaPago").ToString()
                    Me.cmbaltoriesgo.SelectedValue = dsEdicionEmployees.Tables(0).Rows(0).Item("AltoRiesgo").ToString()
                    Me.txtcargo.Text = dsEdicionEmployees.Tables(0).Rows(0).Item("Cargo").ToString()
                    Me.cmbmetodopago.SelectedValue = dsEdicionEmployees.Tables(0).Rows(0).Item("IdMetodoPago").ToString()
                    Me.cmbbanco.SelectedValue = dsEdicionEmployees.Tables(0).Rows(0).Item("IdBanco").ToString()
                    Me.cmbtipocuenta.SelectedValue = dsEdicionEmployees.Tables(0).Rows(0).Item("IdTipoCuenta").ToString()
                    Me.txtnumerocuenta.Text = dsEdicionEmployees.Tables(0).Rows(0).Item("NumeroCuenta").ToString()
                    Me.txtsalario.Text = dsEdicionEmployees.Tables(0).Rows(0).Item("Salario").ToString()
                    'Me.txtValor.Text = Format(Val(Me.txtValor.Text), "###,###,###.00")
                    'If IsDBNull(dsEdicion.Tables(0).Rows(0).Item("Observation")) Then
                    '    Me.txtObservacion.Text = ""
                    'Else
                    '    Me.txtObservacion.Text = dsEdicion.Tables(0).Rows(0).Item("Observation")
                    'End If

                    Me.tabSelectListDetail.SelectedTab = Me.tabDetalle

                    Me.cmbtipoidentificacion.Enabled = False
                    Me.txtnumeroidentificacion.Enabled = False

                End If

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
                    Call gFirstitem(Me.grdListEmployees)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListEmployees)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListEmployees, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListEmployees, mintRowCount)
                Case 4 'Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewDocument()
                Case 6 'Editar
                    ''Call EditDocument()
                    Dim oo As Object
                    Dim ii As System.EventArgs
                    tabSelectListDetail_Click(oo, ii)
                Case 7 'Grabar
                   ' Call SaveDocument()

                Case 9 'Eliminar
                    'Call DeleteDocument()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub Search()
            Dim objBusca As New FrmBuscaEmployee
            Dim blnSearchOK As Boolean = False

            Me.tabSelectListDetail.SelectedTab = Me.tabList
            objBusca.tipobusqueda = 1
            objBusca.ShowDialog()


            dsListEmployees = objBusca.dsEmployees
            blnSearchOK = objBusca.SearchOk

            If blnSearchOK = True Then

                If dsListEmployees.Tables(0).Rows.Count > 0 Then

                    Me.grdListEmployees.DataSource = dsListEmployees.Tables(0)
                    Me.grdListEmployees.TableStyles(0).MappingName = dsListEmployees.Tables(0).TableName

                    Me.grdListEmployees.TableStyles(0).GridColumnStyles(0).MappingName = "tipoDocumento"
                    Me.grdListEmployees.TableStyles(0).GridColumnStyles(1).MappingName = "Documento"
                    Me.grdListEmployees.TableStyles(0).GridColumnStyles(2).MappingName = "nombre"
                    Me.grdListEmployees.TableStyles(0).GridColumnStyles(3).MappingName = "TipoTrabajor"
                    Me.grdListEmployees.TableStyles(0).GridColumnStyles(4).MappingName = "Celular"
                    Me.grdListEmployees.TableStyles(0).GridColumnStyles(5).MappingName = "Direccion"
                    Me.grdListEmployees.TableStyles(0).GridColumnStyles(6).MappingName = "CorreoElectronico"
                    Me.grdListEmployees.TableStyles(0).GridColumnStyles(7).MappingName = "fechaInicioLabores"
                    mintRowCount = dsListEmployees.Tables(0).Rows.Count - 1

                End If

            End If
            objBusca = Nothing

            If Me.grdListEmployees.VisibleRowCount > 0 Then

                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)

            End If

        End Sub


        Private Sub EditDocument()

            Me.tabSelectListDetail.SelectedTab = Me.tabDetalle

        End Sub

        Private Sub SaveDocument()

        End Sub

        Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

            If (Me.cmbtipoidentificacion.SelectedIndex.Equals(-1)) Then
                MessageBox.Show("Debe selecionar un tipo de documento", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If (String.IsNullOrEmpty(Me.txtnumeroidentificacion.Text)) Then
                MessageBox.Show("Debe ingresar el numero de documento", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If (String.IsNullOrEmpty(Me.txtprimernombre.Text)) Then
                MessageBox.Show("Debe ingresar el primer nombre", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If (String.IsNullOrEmpty(Me.txtprimerapellido.Text)) Then
                MessageBox.Show("Debe ingresar el primer apellido", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If (Me.cmbmunicipios.SelectedIndex.Equals(-1)) Then
                MessageBox.Show("Debe selecionar un municipio", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If (String.IsNullOrEmpty(Me.txtdireccion.Text)) Then
                MessageBox.Show("Debe ingresar la dirección", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If (String.IsNullOrEmpty(Me.txtcelular.Text)) Then
                MessageBox.Show("Debe ingresar el numero celular", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If


            If (String.IsNullOrEmpty(Me.txtcorreoelectronico.Text)) Then
                MessageBox.Show("Debe ingresar el Correo Electronico", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If (Me.cmbtipocontrato.SelectedIndex.Equals(-1)) Then
                MessageBox.Show("Debe selecionar un tipo de contrato", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If (Me.cmbfrecuenciapago.SelectedIndex.Equals(-1)) Then
                MessageBox.Show("Debe selecionar una frecuencia de pago", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If (String.IsNullOrEmpty(Me.txtcargo.Text)) Then
                MessageBox.Show("Debe ingresar un cargo", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If (Me.cmbtipotrabajador.SelectedIndex.Equals(-1)) Then
                MessageBox.Show("Debe selecionar un tipo de trabajador", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If (Me.cmbsalariointegral.SelectedIndex.Equals(-1)) Then
                MessageBox.Show("Debe selecionar un tipo de salario integral", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If


            If (String.IsNullOrEmpty(Me.txtcargo.Text)) Then
                MessageBox.Show("Debe ingresar un valor para el salario", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If


            If (Me.cmdsubitpotrabajador.SelectedIndex.Equals(-1)) Then
                MessageBox.Show("Debe selecionar un subtipo de trabajdor", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If


            If (Me.cmbmetodopago.SelectedIndex.Equals(-1)) Then
                MessageBox.Show("Debe selecionar un metodo de pago", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If Me.cmbmetodopago.Text <> "Efectivo" Then
                If (Me.cmbbanco.SelectedIndex.Equals(-1)) Then
                    MessageBox.Show("Debe selecionar un banco", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If (Me.cmbtipocuenta.SelectedIndex.Equals(-1)) Then
                    MessageBox.Show("Debe selecionar un tipo de cuenta", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If (String.IsNullOrEmpty(Me.txtcargo.Text)) Then
                    MessageBox.Show("Debe ingresar un numero de cuenta", "Registro Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

            End If

            Dim objElectronicPayroll As New Transactions.clsTransactionPayroll

            If (idEmployee) > 0 Then
                objElectronicPayroll.idEmployee = Me.idEmployee
            End If

            objElectronicPayroll.UdlFileName = gstrBackOfficeUDLName
            objElectronicPayroll.tipodocumento = Me.cmbtipoidentificacion.SelectedValue
            objElectronicPayroll.numerodocumento = Me.txtnumeroidentificacion.Text
            objElectronicPayroll.primerNombre = Me.txtprimernombre.Text
            objElectronicPayroll.segundoNombre = Me.txtsegundonombre.Text
            objElectronicPayroll.primerApellido = Me.txtprimerapellido.Text
            objElectronicPayroll.segundoApellido = Me.txtsegundoapellido.Text
            objElectronicPayroll.idMunicipio = Me.cmbmunicipios.SelectedValue
            objElectronicPayroll.direccion = Me.txtdireccion.Text
            objElectronicPayroll.celular = Me.txtcelular.Text
            objElectronicPayroll.correoElectronico = Me.txtcorreoelectronico.Text
            objElectronicPayroll.idtipocontrato = Me.cmbtipocontrato.SelectedValue
            objElectronicPayroll.fechaInicioLabor = Me.dtpfechainiciolabor.Value
            objElectronicPayroll.idFrecuenciaPago = Me.cmbfrecuenciapago.SelectedValue
            objElectronicPayroll.Cargo = Me.txtcargo.Text
            objElectronicPayroll.IdTipoTrabajador = Me.cmbtipotrabajador.SelectedValue
            objElectronicPayroll.idSalarioIntegral = Me.cmbsalariointegral.SelectedValue
            objElectronicPayroll.idAltoRiego = Me.cmbaltoriesgo.SelectedValue
            objElectronicPayroll.Salario = Me.txtsalario.Text
            objElectronicPayroll.IdSubTipoTrabajador = Me.cmdsubitpotrabajador.SelectedValue
            objElectronicPayroll.IdMetodoPago = Me.cmbmetodopago.SelectedValue
            objElectronicPayroll.idbanco = Me.cmbbanco.SelectedValue
            objElectronicPayroll.idTipoCuenta = Me.cmbtipocuenta.SelectedValue
            objElectronicPayroll.NumeroCuenta = Me.txtnumerocuenta.Text

            'objDocumentSupport.ProductsDocument = mdsProductsDocument

            Dim strResul As Boolean

            If (idEmployee) > 0 Then
                strResul = objElectronicPayroll.Update(gstrUsuario)
            Else
                strResul = objElectronicPayroll.Save(gstrUsuario)
            End If

            If strResul Then

                MessageBox.Show("El empleado " + txtprimernombre.Text + " " + txtprimerapellido.Text + " se registro correctamente",
                        "Empleados", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If


            '' lISTAR EL EMPLEADO DESPUES DE GUARDAR
            Me.tabSelectListDetail.SelectedTab = Me.tabList

            ' traer de la busqueda
            Dim objEmployees As New Transactions.clsTransactionPayroll
            objEmployees.UdlFileName = gstrBackOfficeUDLName
            objEmployees.Busqueda = 1

            Try
                objEmployees.SearchEmployees()
                dsListEmployees = objEmployees.Employees

                Me.grdListEmployees.DataSource = dsListEmployees.Tables(0)
                Me.grdListEmployees.TableStyles(0).MappingName = dsListEmployees.Tables(0).TableName
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(0).MappingName = "tipoDocumento"
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(1).MappingName = "Documento"
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(2).MappingName = "nombre"
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(3).MappingName = "TipoTrabajor"
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(4).MappingName = "Celular"
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(5).MappingName = "Direccion"
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(6).MappingName = "CorreoElectronico"
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(7).MappingName = "fechaInicioLabores"
                mintRowCount = dsListEmployees.Tables(0).Rows.Count - 1

            Catch ex As Exception

                MsgBox("Error al listar " & ex.Message)

            End Try

        End Sub




        Private Sub txtsalario_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

            Try

                Me.txtsalario.Text = Format(CDec(Me.txtsalario.Text), "###,###,###.00")

                'txtBase.Text = Format(CDec(txtBase.Text), "###,###,###.00") 'Modificacion rfa
            Catch ex As Exception
            End Try

        End Sub


        Private Sub txtnumeroidentificacion_LostFocus(sender As Object, e As EventArgs) Handles txtnumeroidentificacion.LostFocus

            If ((Me.txtnumeroidentificacion.Text) <> " ") Then

                Dim objEmployee As New Transactions.clsTransactionPayroll
                objEmployee.UdlFileName = gstrBackOfficeUDLName

                objEmployee.DocumentNumber = Me.txtnumeroidentificacion.Text
                objEmployee.Busqueda = 5
                '

                Dim dSearchEmployees As New DataSet
                objEmployee.SearchOldEmployees()
                dSearchEmployees = objEmployee.OldSearchEmployees

                If dSearchEmployees.Tables(0).Rows.Count > 0 Then
                    Me.cmbtipoidentificacion.SelectedValue = dSearchEmployees.Tables(0).Rows(0).Item("IdTipoDocumento").ToString()
                    Me.txtprimernombre.Text = dSearchEmployees.Tables(0).Rows(0).Item("primerNombre").ToString()
                    Me.txtsegundonombre.Text = dSearchEmployees.Tables(0).Rows(0).Item("segundoNombre").ToString()
                    Me.txtprimerapellido.Text = dSearchEmployees.Tables(0).Rows(0).Item("primerApellido").ToString()
                    Me.txtsegundoapellido.Text = dSearchEmployees.Tables(0).Rows(0).Item("SegundoApellido").ToString()
                    Me.cmbmunicipios.SelectedValue = dSearchEmployees.Tables(0).Rows(0).Item("IdMunicipio").ToString()
                    Me.txtdireccion.Text = dSearchEmployees.Tables(0).Rows(0).Item("Direccion").ToString()
                    Me.txtcelular.Text = dSearchEmployees.Tables(0).Rows(0).Item("Celular").ToString()
                    Me.txtcorreoelectronico.Text = dSearchEmployees.Tables(0).Rows(0).Item("correo").ToString()
                    'Me.txtValor.Text = Format(Val(Me.txtValor.Text), "###,###,###.00")
                    'If IsDBNull(dsEdicion.Tables(0).Rows(0).Item("Observation")) Then
                    '    Me.txtObservacion.Text = ""
                    'Else
                    '    Me.txtObservacion.Text = dsEdicion.Tables(0).Rows(0).Item("Observation")
                    'End If
                End If

            End If

        End Sub

        Private Sub cmdDelete_Click(sender As Object, e As EventArgs) Handles cmdDelete.Click

            Me.txtprimernombre.Text = ""
            Me.txtsegundonombre.Text = ""
            Me.txtprimerapellido.Text = ""
            Me.txtsegundoapellido.Text = ""
            Me.cmbtipoidentificacion.SelectedValue = 0
            Me.txtnumeroidentificacion.Text = ""
            Me.cmbmunicipios.SelectedValue = 0
            Me.txtdireccion.Text = ""
            Me.txtcelular.Text = ""
            Me.txtcorreoelectronico.Text = ""
            Me.cmbtipocontrato.SelectedValue = 0
            Me.cmbsalariointegral.SelectedValue = 0
            Me.dtpfechainiciolabor.Value = Now
            Me.cmbtipotrabajador.SelectedValue = 0
            Me.cmdsubitpotrabajador.SelectedValue = 0
            Me.cmbfrecuenciapago.SelectedValue = 0
            Me.cmbaltoriesgo.SelectedValue = 0
            Me.txtcargo.Text = ""
            Me.cmbmetodopago.SelectedValue = 0
            Me.cmbbanco.SelectedValue = 0
            Me.cmbtipocuenta.SelectedValue = 0
            Me.txtnumerocuenta.Text = ""
            Me.txtsalario.Text = ""

        End Sub

        Private Sub cmbmetodopago_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbmetodopago.SelectedIndexChanged
            If Me.cmbmetodopago.Text = "Efectivo" Then
                Me.cmbbanco.Enabled = False
                Me.cmbtipocuenta.Enabled = False
                Me.txtnumerocuenta.Enabled = False
            Else
                Me.cmbbanco.Enabled = True
                Me.cmbtipocuenta.Enabled = True
                Me.txtnumerocuenta.Enabled = True
            End If
        End Sub
    End Class
End Namespace







