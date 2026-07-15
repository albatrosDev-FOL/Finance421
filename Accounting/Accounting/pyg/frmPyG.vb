Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO
Imports BusinessUnit

Namespace Accounting

    Public Class frmPyG
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private frmPrim As frmMain
        Private objParameters As Collection
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private objAccount As Accounts.clsAccounts
        Friend WithEvents chkNIIF As System.Windows.Forms.CheckBox
        Friend WithEvents grpComprobantes As System.Windows.Forms.GroupBox
        Private dsCompany As DataSet
        Friend WithEvents optUNegocio As RadioButton
        Friend WithEvents cboUNegocio As ComboBox
        Private blnIsBunit As Boolean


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
        Friend WithEvents grbOrder As System.Windows.Forms.GroupBox
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblFinal As IntegraMenuUserC.uscLabel
        Friend WithEvents lblInitial As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbCompany As System.Windows.Forms.GroupBox
        Friend WithEvents cboCompany As System.Windows.Forms.ComboBox
        Friend WithEvents grbRangeAccounts As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkAllAccount As System.Windows.Forms.CheckBox
        Friend WithEvents txtClass1 As System.Windows.Forms.TextBox
        Friend WithEvents txtAuxiliar1 As System.Windows.Forms.TextBox
        Friend WithEvents txtSub1 As System.Windows.Forms.TextBox
        Friend WithEvents txtGreater1 As System.Windows.Forms.TextBox
        Friend WithEvents txtGoup1 As System.Windows.Forms.TextBox
        Friend WithEvents txtAuxiliar2 As System.Windows.Forms.TextBox
        Friend WithEvents txtSub2 As System.Windows.Forms.TextBox
        Friend WithEvents txtGreater2 As System.Windows.Forms.TextBox
        Friend WithEvents txtGoup2 As System.Windows.Forms.TextBox
        Friend WithEvents txtClass2 As System.Windows.Forms.TextBox
        Friend WithEvents cmdFindAccount1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdFindAccount2 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblAccountName2 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblAccountName1 As IntegraMenuUserC.uscLabel
        Friend WithEvents optInventario As System.Windows.Forms.RadioButton
        Friend WithEvents optGeneral As System.Windows.Forms.RadioButton
        Friend WithEvents optComprobacion As System.Windows.Forms.RadioButton
        Friend WithEvents optSucursal As System.Windows.Forms.RadioButton
        Friend WithEvents optAgencia As System.Windows.Forms.RadioButton
        Friend WithEvents optCompania As System.Windows.Forms.RadioButton
        Friend WithEvents optPYGFecha As System.Windows.Forms.RadioButton
        Friend WithEvents optBalanceNIT As System.Windows.Forms.RadioButton
        Friend WithEvents optPYGNIT As System.Windows.Forms.RadioButton
        Friend WithEvents optSoloBalance As System.Windows.Forms.RadioButton
        Friend WithEvents optSoloPYG As System.Windows.Forms.RadioButton
        Friend WithEvents optBalancePYG As System.Windows.Forms.RadioButton
        Friend WithEvents grbAccountLevel As System.Windows.Forms.GroupBox
        Friend WithEvents optAuxiliar As System.Windows.Forms.RadioButton
        Friend WithEvents optSubAccount As System.Windows.Forms.RadioButton
        Friend WithEvents optGreater As System.Windows.Forms.RadioButton
        Friend WithEvents grdDetalle As System.Windows.Forms.GroupBox
        Friend WithEvents cboListAgencies As System.Windows.Forms.ComboBox
        Friend WithEvents cboOficce1 As System.Windows.Forms.ComboBox
        Friend WithEvents optBalancePYG1 As System.Windows.Forms.RadioButton
        Friend WithEvents chkMes13 As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPyG))
            Me.grbOrder = New System.Windows.Forms.GroupBox()
            Me.optPYGNIT = New System.Windows.Forms.RadioButton()
            Me.optBalanceNIT = New System.Windows.Forms.RadioButton()
            Me.optPYGFecha = New System.Windows.Forms.RadioButton()
            Me.optInventario = New System.Windows.Forms.RadioButton()
            Me.optGeneral = New System.Windows.Forms.RadioButton()
            Me.optComprobacion = New System.Windows.Forms.RadioButton()
            Me.grbPeriod = New System.Windows.Forms.GroupBox()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.lblFinal = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbCompany = New System.Windows.Forms.GroupBox()
            Me.cboOficce1 = New System.Windows.Forms.ComboBox()
            Me.cboListAgencies = New System.Windows.Forms.ComboBox()
            Me.optCompania = New System.Windows.Forms.RadioButton()
            Me.optAgencia = New System.Windows.Forms.RadioButton()
            Me.optSucursal = New System.Windows.Forms.RadioButton()
            Me.cboCompany = New System.Windows.Forms.ComboBox()
            Me.grbRangeAccounts = New System.Windows.Forms.GroupBox()
            Me.lblAccountName2 = New IntegraMenuUserC.uscLabel()
            Me.lblAccountName1 = New IntegraMenuUserC.uscLabel()
            Me.chkAllAccount = New System.Windows.Forms.CheckBox()
            Me.cmdFindAccount2 = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtAuxiliar2 = New System.Windows.Forms.TextBox()
            Me.txtSub2 = New System.Windows.Forms.TextBox()
            Me.txtGreater2 = New System.Windows.Forms.TextBox()
            Me.txtGoup2 = New System.Windows.Forms.TextBox()
            Me.txtClass2 = New System.Windows.Forms.TextBox()
            Me.cmdFindAccount1 = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtAuxiliar1 = New System.Windows.Forms.TextBox()
            Me.txtSub1 = New System.Windows.Forms.TextBox()
            Me.txtGreater1 = New System.Windows.Forms.TextBox()
            Me.txtGoup1 = New System.Windows.Forms.TextBox()
            Me.txtClass1 = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.grdDetalle = New System.Windows.Forms.GroupBox()
            Me.optBalancePYG1 = New System.Windows.Forms.RadioButton()
            Me.optBalancePYG = New System.Windows.Forms.RadioButton()
            Me.optSoloPYG = New System.Windows.Forms.RadioButton()
            Me.optSoloBalance = New System.Windows.Forms.RadioButton()
            Me.grbAccountLevel = New System.Windows.Forms.GroupBox()
            Me.optAuxiliar = New System.Windows.Forms.RadioButton()
            Me.optSubAccount = New System.Windows.Forms.RadioButton()
            Me.optGreater = New System.Windows.Forms.RadioButton()
            Me.chkMes13 = New System.Windows.Forms.CheckBox()
            Me.chkNIIF = New System.Windows.Forms.CheckBox()
            Me.grpComprobantes = New System.Windows.Forms.GroupBox()
            Me.optUNegocio = New System.Windows.Forms.RadioButton()
            Me.cboUNegocio = New System.Windows.Forms.ComboBox()
            Me.grbOrder.SuspendLayout()
            Me.grbPeriod.SuspendLayout()
            Me.grbCompany.SuspendLayout()
            Me.grbRangeAccounts.SuspendLayout()
            Me.grdDetalle.SuspendLayout()
            Me.grbAccountLevel.SuspendLayout()
            Me.grpComprobantes.SuspendLayout()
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
            'grbOrder
            '
            Me.grbOrder.Controls.Add(Me.optPYGNIT)
            Me.grbOrder.Controls.Add(Me.optBalanceNIT)
            Me.grbOrder.Controls.Add(Me.optPYGFecha)
            Me.grbOrder.Controls.Add(Me.optInventario)
            Me.grbOrder.Controls.Add(Me.optGeneral)
            Me.grbOrder.Controls.Add(Me.optComprobacion)
            Me.grbOrder.Location = New System.Drawing.Point(5, 359)
            Me.grbOrder.Name = "grbOrder"
            Me.grbOrder.Size = New System.Drawing.Size(317, 158)
            Me.grbOrder.TabIndex = 3
            Me.grbOrder.TabStop = False
            Me.grbOrder.Text = "Tipos de Reporte"
            '
            'optPYGNIT
            '
            Me.optPYGNIT.AutoSize = True
            Me.optPYGNIT.Location = New System.Drawing.Point(16, 107)
            Me.optPYGNIT.Name = "optPYGNIT"
            Me.optPYGNIT.Size = New System.Drawing.Size(168, 17)
            Me.optPYGNIT.TabIndex = 5
            Me.optPYGNIT.Text = "Estado de Resultados por NIT"
            '
            'optBalanceNIT
            '
            Me.optBalanceNIT.AutoSize = True
            Me.optBalanceNIT.Location = New System.Drawing.Point(16, 128)
            Me.optBalanceNIT.Name = "optBalanceNIT"
            Me.optBalanceNIT.Size = New System.Drawing.Size(103, 17)
            Me.optBalanceNIT.TabIndex = 4
            Me.optBalanceNIT.Text = "Balance por NIT"
            '
            'optPYGFecha
            '
            Me.optPYGFecha.AutoSize = True
            Me.optPYGFecha.Location = New System.Drawing.Point(16, 86)
            Me.optPYGFecha.Name = "optPYGFecha"
            Me.optPYGFecha.Size = New System.Drawing.Size(217, 17)
            Me.optPYGFecha.TabIndex = 3
            Me.optPYGFecha.Text = "Estado de Resultados Rango de Fechas"
            '
            'optInventario
            '
            Me.optInventario.AutoSize = True
            Me.optInventario.Location = New System.Drawing.Point(16, 63)
            Me.optInventario.Name = "optInventario"
            Me.optInventario.Size = New System.Drawing.Size(122, 17)
            Me.optInventario.TabIndex = 2
            Me.optInventario.Text = "Inventario y Balance"
            '
            'optGeneral
            '
            Me.optGeneral.AutoSize = True
            Me.optGeneral.Location = New System.Drawing.Point(16, 41)
            Me.optGeneral.Name = "optGeneral"
            Me.optGeneral.Size = New System.Drawing.Size(236, 17)
            Me.optGeneral.TabIndex = 1
            Me.optGeneral.Text = "Balance y/o Estado de Resultados (General)"
            '
            'optComprobacion
            '
            Me.optComprobacion.AutoSize = True
            Me.optComprobacion.Checked = True
            Me.optComprobacion.Location = New System.Drawing.Point(16, 19)
            Me.optComprobacion.Name = "optComprobacion"
            Me.optComprobacion.Size = New System.Drawing.Size(267, 17)
            Me.optComprobacion.TabIndex = 0
            Me.optComprobacion.TabStop = True
            Me.optComprobacion.Text = "Balance y/o Estado de Resultados (Comprobación)"
            '
            'grbPeriod
            '
            Me.grbPeriod.Controls.Add(Me.lblInitial)
            Me.grbPeriod.Controls.Add(Me.lblFinal)
            Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
            Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
            Me.grbPeriod.Location = New System.Drawing.Point(5, 313)
            Me.grbPeriod.Name = "grbPeriod"
            Me.grbPeriod.Size = New System.Drawing.Size(540, 45)
            Me.grbPeriod.TabIndex = 2
            Me.grbPeriod.TabStop = False
            Me.grbPeriod.Text = "Período"
            '
            'lblInitial
            '
            Me.lblInitial.AutoSize = True
            Me.lblInitial.Location = New System.Drawing.Point(13, 21)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(38, 13)
            Me.lblInitial.TabIndex = 4
            Me.lblInitial.Text = "Desde"
            '
            'lblFinal
            '
            Me.lblFinal.AutoSize = True
            Me.lblFinal.Location = New System.Drawing.Point(215, 21)
            Me.lblFinal.Name = "lblFinal"
            Me.lblFinal.Size = New System.Drawing.Size(35, 13)
            Me.lblFinal.TabIndex = 3
            Me.lblFinal.Text = "Hasta"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(269, 15)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpFinalDate.TabIndex = 1
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(70, 15)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpInitialDate.TabIndex = 0
            '
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(476, 638)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(69, 25)
            Me.cmdAccept.TabIndex = 7
            Me.cmdAccept.Text = "Aceptar"
            '
            'grbCompany
            '
            Me.grbCompany.Controls.Add(Me.cboUNegocio)
            Me.grbCompany.Controls.Add(Me.optUNegocio)
            Me.grbCompany.Controls.Add(Me.cboOficce1)
            Me.grbCompany.Controls.Add(Me.cboListAgencies)
            Me.grbCompany.Controls.Add(Me.optCompania)
            Me.grbCompany.Controls.Add(Me.optAgencia)
            Me.grbCompany.Controls.Add(Me.optSucursal)
            Me.grbCompany.Controls.Add(Me.cboCompany)
            Me.grbCompany.Location = New System.Drawing.Point(5, 61)
            Me.grbCompany.Name = "grbCompany"
            Me.grbCompany.Size = New System.Drawing.Size(540, 132)
            Me.grbCompany.TabIndex = 0
            Me.grbCompany.TabStop = False
            Me.grbCompany.Text = "Orden de Impresión"
            '
            'cboOficce1
            '
            Me.cboOficce1.Enabled = False
            Me.cboOficce1.Location = New System.Drawing.Point(150, 73)
            Me.cboOficce1.Name = "cboOficce1"
            Me.cboOficce1.Size = New System.Drawing.Size(378, 21)
            Me.cboOficce1.TabIndex = 7
            '
            'cboListAgencies
            '
            Me.cboListAgencies.Enabled = False
            Me.cboListAgencies.Location = New System.Drawing.Point(150, 47)
            Me.cboListAgencies.Name = "cboListAgencies"
            Me.cboListAgencies.Size = New System.Drawing.Size(378, 21)
            Me.cboListAgencies.TabIndex = 6
            '
            'optCompania
            '
            Me.optCompania.AutoSize = True
            Me.optCompania.Checked = True
            Me.optCompania.Location = New System.Drawing.Point(16, 19)
            Me.optCompania.Name = "optCompania"
            Me.optCompania.Size = New System.Drawing.Size(119, 17)
            Me.optCompania.TabIndex = 3
            Me.optCompania.TabStop = True
            Me.optCompania.Text = "Compañía Contable"
            '
            'optAgencia
            '
            Me.optAgencia.AutoSize = True
            Me.optAgencia.Location = New System.Drawing.Point(16, 45)
            Me.optAgencia.Name = "optAgencia"
            Me.optAgencia.Size = New System.Drawing.Size(64, 17)
            Me.optAgencia.TabIndex = 2
            Me.optAgencia.Text = "Agencia"
            '
            'optSucursal
            '
            Me.optSucursal.AutoSize = True
            Me.optSucursal.Location = New System.Drawing.Point(16, 72)
            Me.optSucursal.Name = "optSucursal"
            Me.optSucursal.Size = New System.Drawing.Size(66, 17)
            Me.optSucursal.TabIndex = 1
            Me.optSucursal.Text = "Sucursal"
            '
            'cboCompany
            '
            Me.cboCompany.Location = New System.Drawing.Point(150, 21)
            Me.cboCompany.Name = "cboCompany"
            Me.cboCompany.Size = New System.Drawing.Size(378, 21)
            Me.cboCompany.TabIndex = 0
            '
            'grbRangeAccounts
            '
            Me.grbRangeAccounts.Controls.Add(Me.lblAccountName2)
            Me.grbRangeAccounts.Controls.Add(Me.lblAccountName1)
            Me.grbRangeAccounts.Controls.Add(Me.chkAllAccount)
            Me.grbRangeAccounts.Controls.Add(Me.cmdFindAccount2)
            Me.grbRangeAccounts.Controls.Add(Me.txtAuxiliar2)
            Me.grbRangeAccounts.Controls.Add(Me.txtSub2)
            Me.grbRangeAccounts.Controls.Add(Me.txtGreater2)
            Me.grbRangeAccounts.Controls.Add(Me.txtGoup2)
            Me.grbRangeAccounts.Controls.Add(Me.txtClass2)
            Me.grbRangeAccounts.Controls.Add(Me.cmdFindAccount1)
            Me.grbRangeAccounts.Controls.Add(Me.txtAuxiliar1)
            Me.grbRangeAccounts.Controls.Add(Me.txtSub1)
            Me.grbRangeAccounts.Controls.Add(Me.txtGreater1)
            Me.grbRangeAccounts.Controls.Add(Me.txtGoup1)
            Me.grbRangeAccounts.Controls.Add(Me.txtClass1)
            Me.grbRangeAccounts.Controls.Add(Me.Label2)
            Me.grbRangeAccounts.Controls.Add(Me.Label1)
            Me.grbRangeAccounts.Location = New System.Drawing.Point(5, 196)
            Me.grbRangeAccounts.Name = "grbRangeAccounts"
            Me.grbRangeAccounts.Size = New System.Drawing.Size(540, 113)
            Me.grbRangeAccounts.TabIndex = 1
            Me.grbRangeAccounts.TabStop = False
            Me.grbRangeAccounts.Text = "Cuentas"
            '
            'lblAccountName2
            '
            Me.lblAccountName2.AutoSize = True
            Me.lblAccountName2.Location = New System.Drawing.Point(33, 91)
            Me.lblAccountName2.Name = "lblAccountName2"
            Me.lblAccountName2.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName2.TabIndex = 21
            '
            'lblAccountName1
            '
            Me.lblAccountName1.AutoSize = True
            Me.lblAccountName1.Location = New System.Drawing.Point(33, 42)
            Me.lblAccountName1.Name = "lblAccountName1"
            Me.lblAccountName1.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName1.TabIndex = 20
            '
            'chkAllAccount
            '
            Me.chkAllAccount.AutoSize = True
            Me.chkAllAccount.Checked = True
            Me.chkAllAccount.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllAccount.Location = New System.Drawing.Point(342, 18)
            Me.chkAllAccount.Name = "chkAllAccount"
            Me.chkAllAccount.Size = New System.Drawing.Size(56, 17)
            Me.chkAllAccount.TabIndex = 19
            Me.chkAllAccount.Text = "Todas"
            '
            'cmdFindAccount2
            '
            Me.cmdFindAccount2.Enabled = False
            Me.cmdFindAccount2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount2.Location = New System.Drawing.Point(288, 66)
            Me.cmdFindAccount2.Name = "cmdFindAccount2"
            Me.cmdFindAccount2.Size = New System.Drawing.Size(24, 21)
            Me.cmdFindAccount2.TabIndex = 18
            Me.cmdFindAccount2.Text = "..."
            '
            'txtAuxiliar2
            '
            Me.txtAuxiliar2.Enabled = False
            Me.txtAuxiliar2.Location = New System.Drawing.Point(158, 67)
            Me.txtAuxiliar2.Name = "txtAuxiliar2"
            Me.txtAuxiliar2.Size = New System.Drawing.Size(128, 20)
            Me.txtAuxiliar2.TabIndex = 17
            '
            'txtSub2
            '
            Me.txtSub2.Enabled = False
            Me.txtSub2.Location = New System.Drawing.Point(134, 67)
            Me.txtSub2.MaxLength = 2
            Me.txtSub2.Name = "txtSub2"
            Me.txtSub2.Size = New System.Drawing.Size(24, 20)
            Me.txtSub2.TabIndex = 16
            '
            'txtGreater2
            '
            Me.txtGreater2.Enabled = False
            Me.txtGreater2.Location = New System.Drawing.Point(110, 67)
            Me.txtGreater2.MaxLength = 2
            Me.txtGreater2.Name = "txtGreater2"
            Me.txtGreater2.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater2.TabIndex = 15
            '
            'txtGoup2
            '
            Me.txtGoup2.Enabled = False
            Me.txtGoup2.Location = New System.Drawing.Point(94, 67)
            Me.txtGoup2.MaxLength = 1
            Me.txtGoup2.Name = "txtGoup2"
            Me.txtGoup2.Size = New System.Drawing.Size(16, 20)
            Me.txtGoup2.TabIndex = 14
            '
            'txtClass2
            '
            Me.txtClass2.Enabled = False
            Me.txtClass2.Location = New System.Drawing.Point(78, 67)
            Me.txtClass2.MaxLength = 1
            Me.txtClass2.Name = "txtClass2"
            Me.txtClass2.Size = New System.Drawing.Size(16, 20)
            Me.txtClass2.TabIndex = 13
            '
            'cmdFindAccount1
            '
            Me.cmdFindAccount1.Enabled = False
            Me.cmdFindAccount1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount1.Location = New System.Drawing.Point(288, 18)
            Me.cmdFindAccount1.Name = "cmdFindAccount1"
            Me.cmdFindAccount1.Size = New System.Drawing.Size(24, 21)
            Me.cmdFindAccount1.TabIndex = 12
            Me.cmdFindAccount1.Text = "..."
            '
            'txtAuxiliar1
            '
            Me.txtAuxiliar1.Enabled = False
            Me.txtAuxiliar1.Location = New System.Drawing.Point(158, 18)
            Me.txtAuxiliar1.Name = "txtAuxiliar1"
            Me.txtAuxiliar1.Size = New System.Drawing.Size(128, 20)
            Me.txtAuxiliar1.TabIndex = 11
            '
            'txtSub1
            '
            Me.txtSub1.Enabled = False
            Me.txtSub1.Location = New System.Drawing.Point(134, 18)
            Me.txtSub1.MaxLength = 2
            Me.txtSub1.Name = "txtSub1"
            Me.txtSub1.Size = New System.Drawing.Size(24, 20)
            Me.txtSub1.TabIndex = 10
            '
            'txtGreater1
            '
            Me.txtGreater1.Enabled = False
            Me.txtGreater1.Location = New System.Drawing.Point(110, 18)
            Me.txtGreater1.MaxLength = 2
            Me.txtGreater1.Name = "txtGreater1"
            Me.txtGreater1.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater1.TabIndex = 9
            '
            'txtGoup1
            '
            Me.txtGoup1.Enabled = False
            Me.txtGoup1.Location = New System.Drawing.Point(94, 18)
            Me.txtGoup1.MaxLength = 1
            Me.txtGoup1.Name = "txtGoup1"
            Me.txtGoup1.Size = New System.Drawing.Size(16, 20)
            Me.txtGoup1.TabIndex = 8
            '
            'txtClass1
            '
            Me.txtClass1.Enabled = False
            Me.txtClass1.Location = New System.Drawing.Point(78, 18)
            Me.txtClass1.MaxLength = 1
            Me.txtClass1.Name = "txtClass1"
            Me.txtClass1.Size = New System.Drawing.Size(16, 20)
            Me.txtClass1.TabIndex = 7
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(13, 66)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(35, 13)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Hasta"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(13, 21)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(38, 13)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Desde"
            '
            'grdDetalle
            '
            Me.grdDetalle.Controls.Add(Me.optBalancePYG1)
            Me.grdDetalle.Controls.Add(Me.optBalancePYG)
            Me.grdDetalle.Controls.Add(Me.optSoloPYG)
            Me.grdDetalle.Controls.Add(Me.optSoloBalance)
            Me.grdDetalle.Location = New System.Drawing.Point(328, 359)
            Me.grdDetalle.Name = "grdDetalle"
            Me.grdDetalle.Size = New System.Drawing.Size(217, 158)
            Me.grdDetalle.TabIndex = 4
            Me.grdDetalle.TabStop = False
            Me.grdDetalle.Text = "Detalle Reporte"
            '
            'optBalancePYG1
            '
            Me.optBalancePYG1.AutoSize = True
            Me.optBalancePYG1.Location = New System.Drawing.Point(12, 85)
            Me.optBalancePYG1.Name = "optBalancePYG1"
            Me.optBalancePYG1.Size = New System.Drawing.Size(116, 17)
            Me.optBalancePYG1.TabIndex = 3
            Me.optBalancePYG1.Text = "Balance Totalizado"
            '
            'optBalancePYG
            '
            Me.optBalancePYG.AutoSize = True
            Me.optBalancePYG.Location = New System.Drawing.Point(12, 62)
            Me.optBalancePYG.Name = "optBalancePYG"
            Me.optBalancePYG.Size = New System.Drawing.Size(179, 17)
            Me.optBalancePYG.TabIndex = 2
            Me.optBalancePYG.Text = "Balance y Estado de Resultados"
            '
            'optSoloPYG
            '
            Me.optSoloPYG.AutoSize = True
            Me.optSoloPYG.Location = New System.Drawing.Point(12, 40)
            Me.optSoloPYG.Name = "optSoloPYG"
            Me.optSoloPYG.Size = New System.Drawing.Size(153, 17)
            Me.optSoloPYG.TabIndex = 1
            Me.optSoloPYG.Text = "Solo Estado de Resultados"
            '
            'optSoloBalance
            '
            Me.optSoloBalance.AutoSize = True
            Me.optSoloBalance.Checked = True
            Me.optSoloBalance.Location = New System.Drawing.Point(12, 18)
            Me.optSoloBalance.Name = "optSoloBalance"
            Me.optSoloBalance.Size = New System.Drawing.Size(88, 17)
            Me.optSoloBalance.TabIndex = 0
            Me.optSoloBalance.TabStop = True
            Me.optSoloBalance.Text = "Solo Balance"
            '
            'grbAccountLevel
            '
            Me.grbAccountLevel.Controls.Add(Me.optAuxiliar)
            Me.grbAccountLevel.Controls.Add(Me.optSubAccount)
            Me.grbAccountLevel.Controls.Add(Me.optGreater)
            Me.grbAccountLevel.Location = New System.Drawing.Point(5, 518)
            Me.grbAccountLevel.Name = "grbAccountLevel"
            Me.grbAccountLevel.Size = New System.Drawing.Size(540, 45)
            Me.grbAccountLevel.TabIndex = 5
            Me.grbAccountLevel.TabStop = False
            Me.grbAccountLevel.Text = "Nivel de Cuenta"
            '
            'optAuxiliar
            '
            Me.optAuxiliar.AutoSize = True
            Me.optAuxiliar.Location = New System.Drawing.Point(190, 19)
            Me.optAuxiliar.Name = "optAuxiliar"
            Me.optAuxiliar.Size = New System.Drawing.Size(58, 17)
            Me.optAuxiliar.TabIndex = 3
            Me.optAuxiliar.Text = "Auxiliar"
            '
            'optSubAccount
            '
            Me.optSubAccount.AutoSize = True
            Me.optSubAccount.Location = New System.Drawing.Point(110, 19)
            Me.optSubAccount.Name = "optSubAccount"
            Me.optSubAccount.Size = New System.Drawing.Size(78, 17)
            Me.optSubAccount.TabIndex = 2
            Me.optSubAccount.Text = "SubCuenta"
            '
            'optGreater
            '
            Me.optGreater.AutoSize = True
            Me.optGreater.Checked = True
            Me.optGreater.Location = New System.Drawing.Point(16, 19)
            Me.optGreater.Name = "optGreater"
            Me.optGreater.Size = New System.Drawing.Size(91, 17)
            Me.optGreater.TabIndex = 1
            Me.optGreater.TabStop = True
            Me.optGreater.Text = "Cuenta Mayor"
            '
            'chkMes13
            '
            Me.chkMes13.AutoSize = True
            Me.chkMes13.Location = New System.Drawing.Point(16, 19)
            Me.chkMes13.Name = "chkMes13"
            Me.chkMes13.Size = New System.Drawing.Size(232, 17)
            Me.chkMes13.TabIndex = 11
            Me.chkMes13.Text = "Excluir Ultimo Comprobante de Cancelación"
            '
            'chkNIIF
            '
            Me.chkNIIF.AutoSize = True
            Me.chkNIIF.Location = New System.Drawing.Point(16, 40)
            Me.chkNIIF.Name = "chkNIIF"
            Me.chkNIIF.Size = New System.Drawing.Size(158, 17)
            Me.chkNIIF.TabIndex = 16
            Me.chkNIIF.Text = "Incluir Comprobante de NIIF"
            '
            'grpComprobantes
            '
            Me.grpComprobantes.Controls.Add(Me.chkMes13)
            Me.grpComprobantes.Controls.Add(Me.chkNIIF)
            Me.grpComprobantes.Location = New System.Drawing.Point(5, 566)
            Me.grpComprobantes.Name = "grpComprobantes"
            Me.grpComprobantes.Size = New System.Drawing.Size(540, 66)
            Me.grpComprobantes.TabIndex = 6
            Me.grpComprobantes.TabStop = False
            Me.grpComprobantes.Text = "Comprobantes"
            '
            'optUNegocio
            '
            Me.optUNegocio.AutoSize = True
            Me.optUNegocio.Location = New System.Drawing.Point(16, 100)
            Me.optUNegocio.Name = "optUNegocio"
            Me.optUNegocio.Size = New System.Drawing.Size(117, 17)
            Me.optUNegocio.TabIndex = 8
            Me.optUNegocio.Text = "Unidad de Negocio"
            Me.optUNegocio.Visible = False
            '
            'cboUNegocio
            '
            Me.cboUNegocio.Enabled = False
            Me.cboUNegocio.Location = New System.Drawing.Point(150, 100)
            Me.cboUNegocio.Name = "cboUNegocio"
            Me.cboUNegocio.Size = New System.Drawing.Size(378, 21)
            Me.cboUNegocio.TabIndex = 9
            Me.cboUNegocio.Visible = False
            '
            'frmPyG
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.grpComprobantes)
            Me.Controls.Add(Me.grbAccountLevel)
            Me.Controls.Add(Me.grdDetalle)
            Me.Controls.Add(Me.grbRangeAccounts)
            Me.Controls.Add(Me.grbCompany)
            Me.Controls.Add(Me.cmdAccept)
            Me.Controls.Add(Me.grbPeriod)
            Me.Controls.Add(Me.grbOrder)
            Me.Name = "frmPyG"
            Me.Size = New System.Drawing.Size(567, 666)
            Me.Controls.SetChildIndex(Me.grbOrder, 0)
            Me.Controls.SetChildIndex(Me.grbPeriod, 0)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.grbCompany, 0)
            Me.Controls.SetChildIndex(Me.grbRangeAccounts, 0)
            Me.Controls.SetChildIndex(Me.grdDetalle, 0)
            Me.Controls.SetChildIndex(Me.grbAccountLevel, 0)
            Me.Controls.SetChildIndex(Me.grpComprobantes, 0)
            Me.grbOrder.ResumeLayout(False)
            Me.grbOrder.PerformLayout()
            Me.grbPeriod.ResumeLayout(False)
            Me.grbPeriod.PerformLayout()
            Me.grbCompany.ResumeLayout(False)
            Me.grbCompany.PerformLayout()
            Me.grbRangeAccounts.ResumeLayout(False)
            Me.grbRangeAccounts.PerformLayout()
            Me.grdDetalle.ResumeLayout(False)
            Me.grdDetalle.PerformLayout()
            Me.grbAccountLevel.ResumeLayout(False)
            Me.grbAccountLevel.PerformLayout()
            Me.grpComprobantes.ResumeLayout(False)
            Me.grpComprobantes.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Public Property IsBunit As Boolean
            Get
                Return blnIsBunit
            End Get
            Set(value As Boolean)
                blnIsBunit = value
            End Set
        End Property

        Private Sub frmPyG_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
           
            'frmPrim = Me.ParentForm
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            Dim objDateOfClosing As CountableMovement.clDateOfClosing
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

            If Not IsNothing(objDateOfClosing.FechaDQ) Then
                Me.dtpInitialDate.MinDate = objDateOfClosing.FechaDQ
            End If


            objDateOfClosing = Nothing

            Dim datInitial As New Date(intYear, intMonth, intDay)

            datInitial = DateAdd(DateInterval.Day, 1, datInitial)
            Me.dtpInitialDate.Value = datInitial
           
            dsCompany = New DataSet
            Dim tblCompany As New DataTable("Company")
            tblCompany.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblCompany.Columns.Add("Name", System.Type.GetType("System.String"))
            tblCompany.Columns.Add("Nit", System.Type.GetType("System.String"))
            dsCompany.Tables.Add(tblCompany)

            Dim n As Integer
            Dim nitem As Integer
           

            For n = 1 To gcolTravelAgencyBranches.Count
                
                nitem = gcolTravelAgencyBranches.Item(n).ID
                Dim drNewRow As DataRow = dsCompany.Tables("Company").NewRow

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetCompany"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection
                AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intCompanyID", DbType.Int32, 0, ParameterDirection.InputOutput)
                AddParameter("@strCompanyName", DbType.String, "0", ParameterDirection.InputOutput)
                objParameters.Item(3).Size = 100
                AddParameter("@strCompanyNIT", DbType.String, "0", ParameterDirection.InputOutput)
                objParameters.Item(4).Size = 100
                AddParameter("@intTravelAgencyBranchID", DbType.Int32, nitem, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    '''''''''''''''''''''''''''''''''''''
                    'revisar que el id no este ya incluido
                    Dim workRow() As DataRow

                    workRow = dsCompany.Tables("Company").Select("ID='" &
                        objParameters.Item(2).value & "'")


                    If workRow.GetLength(0) = 0 And objParameters.Item(2).value <> 99999 Then

                        drNewRow("ID") = objParameters.Item(2).value
                        drNewRow("Name") = objParameters.Item(3).value
                        drNewRow("Nit") = objParameters.Item(4).value
                        dsCompany.Tables("Company").Rows.Add(drNewRow)

                    End If
                    workRow = Nothing
                    ''''''''''''''''''''''''''''''''''''''''''''''''''

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                        " " + objDatabase.ErrorDescription)

                End If

                objDatabase = Nothing

            Next

            Me.cboCompany.DataSource = dsCompany.Tables(0)
            Me.cboCompany.DisplayMember = "Name"
            Me.cboCompany.ValueMember = "ID"

            '  oficinas
            Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim intIndex As Integer

            Dim dsTravelAgencyBranches As New DataSet
            Dim tblBranches As New DataTable("Branches")
            tblBranches.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblBranches.Columns.Add("Name", System.Type.GetType("System.String"))
            dsTravelAgencyBranches.Tables.Add(tblBranches)
            Dim dsCopy As DataSet = dsTravelAgencyBranches.Clone()

            Dim objOficce As Object

            For Each objOficce In gcolTravelAgencyBranches

                Dim drNewRow As DataRow =
                    dsTravelAgencyBranches.Tables("Branches").NewRow

                drNewRow("ID") = objOficce.ID
                drNewRow("Name") = objOficce.Name
                dsTravelAgencyBranches.Tables("Branches").Rows.Add(drNewRow)

                Dim drNewRow1 As DataRow =
                                dsCopy.Tables("Branches").NewRow

                drNewRow1("ID") = objOficce.ID
                drNewRow1("Name") = objOficce.Name
                dsCopy.Tables("Branches").Rows.Add(drNewRow1)

            Next
            objOficce = Nothing

            Me.cboOficce1.DataSource = dsTravelAgencyBranches.Tables(0)
            Me.cboOficce1.DisplayMember = "Name"
            Me.cboOficce1.ValueMember = "ID"

            '' agencia
            Dim objTravelAgencies As New TravelAgencies.clsTravelAgencies
            Dim dsTravelAgencies As New DataSet

            objTravelAgencies.UdlFileName = gstrBackOfficeUDLName

            objTravelAgencies.ID = gintTravelAgencyID
            objTravelAgencies.GetGroupTtravelAgenciesID()
            objTravelAgencies.GroupID = objTravelAgencies.GroupID
            objTravelAgencies.Name = ""

            dsTravelAgencies = objTravelAgencies.List
            Me.cboListAgencies.DataSource = dsTravelAgencies.Tables(0)
            Me.cboListAgencies.DisplayMember = "Name"
            Me.cboListAgencies.ValueMember = "ID"
            Me.cboListAgencies.SelectedIndex = 0

            dsTravelAgencies = Nothing
            objTravelAgencies = Nothing


            If IsBunit Then

                optUNegocio.Visible = True
                cboUNegocio.Visible = True
                Call LoadBUnit()
            End If

            If gbolUEN = False Then
                optUNegocio.Text = "Centro de Costo"
            Else
                optUNegocio.Text = "unidad de negocio"
            End If

        End Sub

        Private Sub LoadBUnit()

            Dim objBusinessUnit As New BusinessUnit.BusinessUnit.clsBusinessUnit
            Dim dsBusinessUnit As New DataSet
            Dim foundRows As DataRow()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            dtDataTable = New DataTable("Table")
            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dtDataTable.Columns.Add(dcDataColumn)
            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dtDataTable.Columns.Add(dcDataColumn)

            Dim dr As DataRow
            'dr = dtDataTable.NewRow
            'dr.Item("ID") = 0
            'dr.Item("Name") = "Seleccione..."
            'dtDataTable.Rows.Add(dr)

            Try
                objBusinessUnit.UdlFileName = gstrBackOfficeUDLName
                dsBusinessUnit = objBusinessUnit.ListAll
                'foundRows = dsBusinessUnit.Tables(0).Select("Tipo = 1 And TravelAgencyBranchesId = " & gintTravelAgencyBranchID)
                foundRows = dsBusinessUnit.Tables(0).Select()

                If foundRows.GetLength(0) > 0 Then
                    Dim i As New Integer

                    For i = 0 To foundRows.GetLength(0) - 1
                        dr = dtDataTable.NewRow
                        dr.Item("ID") = foundRows(i).Item("ID")
                        dr.Item("Name") = foundRows(i).Item("UnitName")
                        dtDataTable.Rows.Add(dr)
                    Next

                End If

                cboUNegocio.DataSource = dtDataTable
                cboUNegocio.ValueMember = "ID"
                cboUNegocio.DisplayMember = "Name"

            Catch ex As Exception
                'MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBusinessUnit = Nothing
            End Try


        End Sub


        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    ' despues quitar
                    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
                    ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True    'salvar
                    ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True    'deshacer
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True    'eliminar

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub chkAllAccount_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllAccount.CheckedChanged
            If Me.chkAllAccount.Checked Then
                Me.txtClass1.Enabled = False
                Me.txtClass2.Enabled = False
                Me.txtGoup1.Enabled = False
                Me.txtGoup2.Enabled = False
                Me.txtGreater1.Enabled = False
                Me.txtGreater2.Enabled = False
                Me.txtSub1.Enabled = False
                Me.txtSub2.Enabled = False
                Me.txtAuxiliar1.Enabled = False
                Me.txtAuxiliar2.Enabled = False
                Me.cmdFindAccount1.Enabled = False
                Me.cmdFindAccount2.Enabled = False

                Me.txtClass1.Text = ""
                Me.txtClass2.Text = ""
                Me.txtGoup1.Text = ""
                Me.txtGoup2.Text = ""
                Me.txtGreater1.Text = ""
                Me.txtGreater2.Text = ""
                Me.txtSub1.Text = ""
                Me.txtSub2.Text = ""
                Me.txtAuxiliar1.Text = ""
                Me.txtAuxiliar2.Text = ""
                Me.cmdFindAccount1.Text = ""
                Me.cmdFindAccount2.Text = ""
            Else
                Me.txtClass1.Enabled = True
                Me.txtClass2.Enabled = True
                Me.txtGoup1.Enabled = True
                Me.txtGoup2.Enabled = True
                Me.txtGreater1.Enabled = True
                Me.txtGreater2.Enabled = True
                Me.txtSub1.Enabled = True
                Me.txtSub2.Enabled = True
                Me.txtAuxiliar1.Enabled = True
                Me.txtAuxiliar2.Enabled = True
                Me.cmdFindAccount1.Enabled = True
                Me.cmdFindAccount2.Enabled = True
                Me.txtClass1.Focus()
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

        Private Sub txtAuxiliar1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar1.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"

            objAccount.AccountCode = Me.txtClass1.Text & Me.txtGoup1.Text &
                                  Me.txtGreater1.Text & Me.txtSub1.Text &
                                  Me.txtAuxiliar1.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.ListAll

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName1.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            Else

                MsgBox("No existe la cuenta")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindAccount1_Click(oo, ii)

            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            objAccount = Nothing

        End Sub

        Private Sub cmdFindAccount1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindAccount1.Click
            Dim objfrmSearchA As frmAccountsSearchc

            objAccount = New Accounts.clsAccounts
            objfrmSearchA = New frmAccountsSearchc
            objfrmSearchA.objAccount = objAccount
            objfrmSearchA.MostrarTodas = frmAccountsSearchc.MostrarCuentasEnum.Todas
            objfrmSearchA.ShowDialog()

            RemoveHandler txtGreater1.Leave, AddressOf txtGreater1_Leave
            RemoveHandler txtSub1.Leave, AddressOf txtSub1_Leave
            RemoveHandler txtAuxiliar1.Leave, AddressOf txtAuxiliar1_Leave

            Me.txtClass1.Text = objAccount.AccountClass
            Me.txtGoup1.Text = objAccount.AccountGroup
            Me.txtGreater1.Text = objAccount.AccountGreater
            Me.txtSub1.Text = objAccount.SubAccount
            Me.txtAuxiliar1.Text = objAccount.AuxiliarAccount
            Me.lblAccountName1.Text = objAccount.Name

            AddHandler txtGreater1.Leave, AddressOf txtGreater1_Leave
            AddHandler txtSub1.Leave, AddressOf txtSub1_Leave
            AddHandler txtAuxiliar1.Leave, AddressOf txtAuxiliar1_Leave

            objAccount = Nothing
            objfrmSearchA = Nothing
        End Sub


        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click
            If Not Me.chkAllAccount.Checked Then
                If Len(Me.txtClass1.Text) = 0 Or Len(Me.txtClass2.Text) = 0 Then
                    MsgBox("Debe seleccionar un rango de cuentas")
                    Me.txtClass1.Focus()
                    Exit Sub
                End If
            End If

            If Me.optBalancePYG.Checked = True And (Me.optComprobacion.Checked = True Or Me.optGeneral.Checked = True) Then
                Call mBalance()
                Call mPYG()
            Else
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objDatabase.SPName = "sp_BalancePyG"

                Dim strRazon As String
                strRazon = ""
                ' compañia
                Dim intCompany As Integer
                If Me.optCompania.Checked Then
                    intCompany = Me.cboCompany.SelectedValue
                    strRazon = "Compañía: " & Me.cboCompany.Text
                Else
                    intCompany = 0
                End If

                ' agencia
                Dim intAgencia As Integer
                If Me.optAgencia.Checked Then
                    intAgencia = Me.cboListAgencies.SelectedValue
                    strRazon = "Agencia: " & Me.cboListAgencies.Text
                Else
                    intAgencia = 0
                End If

                'sucursal
                Dim intSucursal As Integer
                If Me.optSucursal.Checked Then
                    intSucursal = Me.cboOficce1.SelectedValue
                    strRazon = "Sucursal: " & Me.cboOficce1.Text
                Else
                    intSucursal = 0
                End If

                If optUNegocio.Checked Then
                    strRazon = "Unidad de Negocio: " & Me.cboUNegocio.Text
                End If

                ' cuentas
                Dim strAcc1 As String
                Dim strAcc2 As String

                If Me.chkAllAccount.Checked = False Then
                    strAcc1 = Me.txtClass1.Text & Me.txtGoup1.Text & Me.txtGreater1.Text &
                                  Me.txtSub1.Text & Me.txtAuxiliar1.Text
                    strAcc2 = Me.txtClass2.Text & Me.txtGoup2.Text & Me.txtGreater2.Text &
                                  Me.txtSub2.Text & Me.txtAuxiliar2.Text
                Else
                    strAcc1 = ""
                    strAcc2 = ""
                End If


                Dim strTitulo As String
                Dim strReporte As String
                Dim strCuenta As String
                If strAcc1 <> "" Then
                    strCuenta = "Desde cta. " & strAcc1 & " a " & strAcc2
                Else
                    strCuenta = ""
                End If

                ' reportes
                Dim intReporte As Integer
                If Me.optComprobacion.Checked Then
                    intReporte = 1
                    strTitulo = "BALANCE DE COMPROBACION"
                    If Me.optSoloPYG.Checked Then
                        strTitulo = ""
                        strReporte = "\Reports\Accounting\rptBalComprobacionPyG.rpt"
                    Else
                        strReporte = "\Reports\Accounting\rptBalComprobacion.rpt"
                    End If
                ElseIf Me.optGeneral.Checked Then
                    intReporte = 2
                    strTitulo = "BALANCE GENERAL"
                    If Me.optSoloPYG.Checked Then
                        strTitulo = ""
                        strReporte = "\Reports\Accounting\rptBalGeneralPyG.rpt"
                    Else
                        strReporte = "\Reports\Accounting\rptBalGeneral.rpt"
                    End If
                ElseIf Me.optInventario.Checked Then
                    intReporte = 3
                    strTitulo = "INVENTARIO Y BALANCES"
                    strReporte = "\Reports\Accounting\rptBalInventario.rpt"
                ElseIf Me.optPYGFecha.Checked Then
                    'intReporte = 4
                    intReporte = 1
                    strTitulo = "ESTADO DE RESULTADOS"
                    strReporte = "\Reports\Accounting\rptBalPyGRango.rpt"
                ElseIf Me.optPYGNIT.Checked Then
                    intReporte = 5
                    strTitulo = "ESTADO DE RESULTADOS POR NIT"
                    strReporte = "\Reports\Accounting\rptBalPyG.rpt"
                Else
                    intReporte = 6
                    strTitulo = "BALANCE POR NIT"
                    strReporte = "\Reports\Accounting\rptBalNIT.rpt"
                End If

                Dim intNivel As Integer
                Dim intDetalle As Integer

                If (intReporte = 1 Or intReporte = 2) And Me.optPYGFecha.Checked = False Then
                    If Me.optSoloBalance.Checked Then
                        intDetalle = 1
                        strTitulo = strTitulo & "   Balance"
                    ElseIf Me.optSoloPYG.Checked Then
                        intDetalle = 2
                        strTitulo = strTitulo & "Estado de Resultados"
                    Else
                        intDetalle = 3
                        strTitulo = strTitulo & "   Balance y Estado de Resultados"
                    End If

                    If Me.optGreater.Checked Then
                        intNivel = 1
                    ElseIf Me.optSubAccount.Checked Then
                        intNivel = 2
                    Else
                        intNivel = 3
                    End If
                Else
                    intNivel = 0
                    intDetalle = 0
                End If

                If Me.optPYGFecha.Checked = True Then
                    intDetalle = 2
                    intNivel = 3
                End If

                Dim strFecha As String
                strFecha = "Desde " & Me.dtpInitialDate.Text & " Hasta " & Me.dtpFinalDate.Text

                objParameters = New Collection
                AddParameter("@intCompanyID", DbType.Int32, intCompany, ParameterDirection.Input)
                AddParameter("@intAgencia", DbType.Int32, intAgencia, ParameterDirection.Input)
                AddParameter("@intSucursal", DbType.Int32, intSucursal, ParameterDirection.Input)
                AddParameter("@strAccount1", DbType.String, strAcc1, ParameterDirection.Input)
                AddParameter("@strAccount2", DbType.String, strAcc2, ParameterDirection.Input)
                AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
                AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
                AddParameter("@intReporte", DbType.Int32, intReporte, ParameterDirection.Input)
                AddParameter("@intDetalle", DbType.Int32, intDetalle, ParameterDirection.Input)
                AddParameter("@intNivel", DbType.Int32, intNivel, ParameterDirection.Input)
                AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
                AddParameter("@blnMes13", DbType.Boolean, Me.chkMes13.Checked, ParameterDirection.Input)
                AddParameter("@blnNIIF", DbType.Boolean, Me.chkNIIF.Checked, ParameterDirection.Input)

                Dim intUnegocio As Int32 = 0
                If cboUNegocio.Enabled = True Then

                    objDatabase.SPName = "sp_BalancePyGUNegocio"
                    intUnegocio = cboUNegocio.SelectedValue
                    AddParameter("@intUNegocio", DbType.Int32, intUnegocio, ParameterDirection.Input)

                End If

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsBalance As DataSet
                    dsBalance = objDatabase.Dataset

                    'compañia
                    Dim mintCompany1 As Integer
                    Dim strNIT As String
                    mintCompany1 = Me.cboCompany.SelectedValue
                    Dim workRow() As DataRow
                    workRow = dsCompany.Tables(0).Select("ID='" & mintCompany1 & "'")
                    strNIT = workRow(0).Item("Nit")
                    '''''''''''''''

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument

                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                    Dim rptReport1 As New ReportDocument
                    Dim tbCurrent1 As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load(
                       Directory.GetCurrentDirectory().ToString() & strReporte)
                    rptReport.SetParameterValue("Razon", strRazon)
                    rptReport.SetParameterValue("Titulo", strTitulo)
                    rptReport.SetParameterValue("Desde", strFecha)
                    rptReport.SetParameterValue("Cuenta", strCuenta)
                    rptReport.SetParameterValue("nit", strNIT)
                    rptReport.SetParameterValue("ExcUCompCan", chkMes13.Checked)
                    rptReport.SetParameterValue("IncCompNiif", chkNIIF.Checked)

                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsBalance.Tables(0))

                    rptReport1 = rptReport.OpenSubreport("rptPasivo")
                    tbCurrent1 = rptReport1.Database.Tables(0)
                    tbCurrent1.SetDataSource(dsBalance.Tables(1))

                    Dim objfrmReportView As frmReportView 'cambiar y abajo el report
                    objfrmReportView = New frmReportView()
                    objfrmReportView.Tittle = Me.Tittle

                    objfrmReportView.Source = rptReport
                    'objfrmReportView.Parameters = rptReport.ParameterFields
                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                    dsBalance = Nothing

                Else
                    MsgBox("Error al generar el reporte " &
                            objDatabase.ErrorNumber.ToString &
                            objDatabase.ErrorDescription)

                End If
            End If
        End Sub

        Private Sub mBalance()
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objDatabase.SPName = "sp_BalancePyG"

            Dim strRazon As String
            strRazon = ""
            ' compañia
            Dim intCompany As Integer
            If Me.optCompania.Checked Then
                intCompany = Me.cboCompany.SelectedValue
                strRazon = "Compañía: " & Me.cboCompany.Text
            Else
                intCompany = 0
            End If

            ' agencia
            Dim intAgencia As Integer
            If Me.optAgencia.Checked Then
                intAgencia = Me.cboListAgencies.SelectedValue
                strRazon = "Agencia: " & Me.cboListAgencies.Text
            Else
                intAgencia = 0
            End If

            'sucursal
            Dim intSucursal As Integer
            If Me.optSucursal.Checked Then
                intSucursal = Me.cboOficce1.SelectedValue
                strRazon = "Sucursal: " & Me.cboOficce1.Text
            Else
                intSucursal = 0
            End If

            ' cuentas
            Dim strAcc1 As String
            Dim strAcc2 As String

            If Me.chkAllAccount.Checked = False Then
                strAcc1 = Me.txtClass1.Text & Me.txtGoup1.Text & Me.txtGreater1.Text &
                                        Me.txtSub1.Text & Me.txtAuxiliar1.Text
                strAcc2 = Me.txtClass2.Text & Me.txtGoup2.Text & Me.txtGreater2.Text &
                                        Me.txtSub2.Text & Me.txtAuxiliar2.Text
            Else
                strAcc1 = ""
                strAcc2 = ""
            End If

            Dim strTitulo As String
            Dim strReporte As String
            Dim strCuenta As String
            If strAcc1 <> "" Then
                strCuenta = "Desde cta. " & strAcc1 & " a " & strAcc2
            Else
                strCuenta = ""
            End If

            ' reportes
            Dim intReporte As Integer
            If Me.optComprobacion.Checked Then
                intReporte = 1
                strTitulo = "BALANCE DE COMPROBACION"
                strReporte = "\Reports\Accounting\rptBalComprobacion.rpt"
            ElseIf Me.optGeneral.Checked Then
                intReporte = 2
                strTitulo = "BALANCE GENERAL"
                strReporte = "\Reports\Accounting\rptBalGeneral.rpt"
            End If

            Dim intNivel As Integer
            Dim intDetalle As Integer

            If (intReporte = 1 Or intReporte = 2) Then
                intDetalle = 1
                strTitulo = strTitulo & "   Balance"

                If Me.optGreater.Checked Then
                    intNivel = 1
                ElseIf Me.optSubAccount.Checked Then
                    intNivel = 2
                Else
                    intNivel = 3
                End If
            End If

            Dim strFecha As String
            strFecha = "Desde " & Me.dtpInitialDate.Text & " Hasta " & Me.dtpFinalDate.Text

            objParameters = New Collection
            AddParameter("@intCompanyID", DbType.Int32, intCompany, ParameterDirection.Input)
            AddParameter("@intAgencia", DbType.Int32, intAgencia, ParameterDirection.Input)
            AddParameter("@intSucursal", DbType.Int32, intSucursal, ParameterDirection.Input)
            AddParameter("@strAccount1", DbType.String, strAcc1, ParameterDirection.Input)
            AddParameter("@strAccount2", DbType.String, strAcc2, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@intReporte", DbType.Int32, intReporte, ParameterDirection.Input)
            AddParameter("@intDetalle", DbType.Int32, intDetalle, ParameterDirection.Input)
            AddParameter("@intNivel", DbType.Int32, intNivel, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
            AddParameter("@blnMes13", DbType.Boolean, Me.chkMes13.Checked, ParameterDirection.Input)
            AddParameter("@blnNIIF", DbType.Boolean, Me.chkNIIF.Checked, ParameterDirection.Input)


            If objDatabase.ExecuteSP(objParameters) Then
                Dim dsBalance As DataSet
                dsBalance = objDatabase.Dataset

                'compañia
                Dim mintCompany1 As Integer
                Dim strNIT As String
                mintCompany1 = Me.cboCompany.SelectedValue
                Dim workRow() As DataRow
                workRow = dsCompany.Tables(0).Select("ID='" & mintCompany1 & "'")
                strNIT = workRow(0).Item("Nit")
                '''''''''''''''

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                Dim rptReport1 As New ReportDocument
                Dim tbCurrent1 As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReporte)

                rptReport.SetParameterValue("Razon", strRazon)
                rptReport.SetParameterValue("Titulo", strTitulo)
                rptReport.SetParameterValue("Desde", strFecha)
                rptReport.SetParameterValue("Cuenta", strCuenta)
                rptReport.SetParameterValue("nit", strNIT)
                rptReport.SetParameterValue("ExcUCompCan", chkMes13.Checked)
                rptReport.SetParameterValue("IncCompNiif", chkNIIF.Checked)

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsBalance.Tables(0))

                rptReport1 = rptReport.OpenSubreport("rptPasivo")
                tbCurrent1 = rptReport1.Database.Tables(0)
                tbCurrent1.SetDataSource(dsBalance.Tables(1))

                Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsBalance = Nothing

            Else
                MsgBox("Error al generar el reporte " &
                        objDatabase.ErrorNumber.ToString &
                        objDatabase.ErrorDescription)

            End If
        End Sub

        Private Sub mPYG()
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objDatabase.SPName = "sp_BalancePyG"

            Dim strRazon As String
            strRazon = ""
            ' compañia
            Dim intCompany As Integer
            If Me.optCompania.Checked Then
                intCompany = Me.cboCompany.SelectedValue
                strRazon = "Compañía: " & Me.cboCompany.Text
            Else
                intCompany = 0
            End If

            ' agencia
            Dim intAgencia As Integer
            If Me.optAgencia.Checked Then
                intAgencia = Me.cboListAgencies.SelectedValue
                strRazon = "Agencia: " & Me.cboListAgencies.Text
            Else
                intAgencia = 0
            End If

            'sucursal
            Dim intSucursal As Integer
            If Me.optSucursal.Checked Then
                intSucursal = Me.cboOficce1.SelectedValue
                strRazon = "Sucursal: " & Me.cboOficce1.Text
            Else
                intSucursal = 0
            End If

            ' cuentas
            Dim strAcc1 As String
            Dim strAcc2 As String

            If Me.chkAllAccount.Checked = False Then
                strAcc1 = Me.txtClass1.Text & Me.txtGoup1.Text & Me.txtGreater1.Text &
                                        Me.txtSub1.Text & Me.txtAuxiliar1.Text
                strAcc2 = Me.txtClass2.Text & Me.txtGoup2.Text & Me.txtGreater2.Text &
                                        Me.txtSub2.Text & Me.txtAuxiliar2.Text
            Else
                strAcc1 = ""
                strAcc2 = ""
            End If


            Dim strTitulo As String
            Dim strReporte As String
            Dim strCuenta As String
            If strAcc1 <> "" Then
                strCuenta = "Desde cta. " & strAcc1 & " a " & strAcc2
            Else
                strCuenta = ""
            End If

            ' reportes
            Dim intReporte As Integer
            If Me.optComprobacion.Checked Then
                intReporte = 1
                strTitulo = ""
                strReporte = "\Reports\Accounting\rptBalComprobacionPyG.rpt"
            ElseIf Me.optGeneral.Checked Then
                intReporte = 2
                strTitulo = ""
                strReporte = "\Reports\Accounting\rptBalGeneralPyG.rpt"
            End If

            Dim intNivel As Integer
            Dim intDetalle As Integer

            If (intReporte = 1 Or intReporte = 2) Then
                intDetalle = 2
                strTitulo = strTitulo & "Estado de Resultados"
            End If

            If Me.optGreater.Checked Then
                intNivel = 1
            ElseIf Me.optSubAccount.Checked Then
                intNivel = 2
            Else
                intNivel = 3
            End If

            Dim strFecha As String
            strFecha = "Desde " & Me.dtpInitialDate.Text & " Hasta " & Me.dtpFinalDate.Text

            objParameters = New Collection
            AddParameter("@intCompanyID", DbType.Int32, intCompany, ParameterDirection.Input)
            AddParameter("@intAgencia", DbType.Int32, intAgencia, ParameterDirection.Input)
            AddParameter("@intSucursal", DbType.Int32, intSucursal, ParameterDirection.Input)
            AddParameter("@strAccount1", DbType.String, strAcc1, ParameterDirection.Input)
            AddParameter("@strAccount2", DbType.String, strAcc2, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@intReporte", DbType.Int32, intReporte, ParameterDirection.Input)
            AddParameter("@intDetalle", DbType.Int32, intDetalle, ParameterDirection.Input)
            AddParameter("@intNivel", DbType.Int32, intNivel, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
            AddParameter("@blnMes13", DbType.Boolean, Me.chkMes13.Checked, ParameterDirection.Input)
            AddParameter("@blnNIIF", DbType.Boolean, Me.chkNIIF.Checked, ParameterDirection.Input)


            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsBalance As DataSet
                dsBalance = objDatabase.Dataset

                '''''''''''
                'compañia
                Dim mintCompany1 As Integer
                Dim strNIT As String
                mintCompany1 = Me.cboCompany.SelectedValue
                Dim workRow() As DataRow
                workRow = dsCompany.Tables(0).Select("ID='" & mintCompany1 & "'")
                strNIT = workRow(0).Item("Nit")
                '''''''''''''''

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                Dim rptReport1 As ReportDocument
                Dim tbCurrent1 As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReporte)

                rptReport.SetParameterValue("Razon", strRazon)
                rptReport.SetParameterValue("Titulo", strTitulo)
                rptReport.SetParameterValue("Desde", strFecha)
                rptReport.SetParameterValue("Cuenta", strCuenta)
                rptReport.SetParameterValue("nit", strNIT)
                rptReport.SetParameterValue("ExcUCompCan", chkMes13.Checked)
                rptReport.SetParameterValue("IncCompNiif", chkNIIF.Checked)

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsBalance.Tables(0))

                rptReport1 = rptReport.OpenSubreport("rptPasivo")
                tbCurrent1 = rptReport1.Database.Tables(0)
                tbCurrent1.SetDataSource(dsBalance.Tables(1))

                Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsBalance = Nothing

            Else
                MsgBox("Error al generar el reporte " &
                        objDatabase.ErrorNumber.ToString &
                        objDatabase.ErrorDescription)

            End If
        End Sub

        ' abajo ok

        Private Sub txtAuxiliar2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar2.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"

            objAccount.AccountCode = Me.txtClass2.Text & Me.txtGoup2.Text &
                                  Me.txtGreater2.Text & Me.txtSub2.Text &
                                  Me.txtAuxiliar2.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.ListAll

            If dsAccounts.Tables(0).Rows.Count <> 0 Then
                Me.lblAccountName2.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
            Else

                MsgBox("No existe la cuenta")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindAccount2_Click(oo, ii)

            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            objAccount = Nothing

        End Sub

        Private Sub cmdFindAccount2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindAccount2.Click
            objAccount = New Accounts.clsAccounts
            Dim objfrmSearchA As frmAccountsSearchc

            objfrmSearchA = New frmAccountsSearchc
            objfrmSearchA.objAccount = objAccount
            objfrmSearchA.MostrarTodas = frmAccountsSearchc.MostrarCuentasEnum.Todas
            objfrmSearchA.ShowDialog()

            RemoveHandler txtGreater2.Leave, AddressOf txtGreater2_Leave
            RemoveHandler txtSub2.Leave, AddressOf txtSub2_Leave
            RemoveHandler txtAuxiliar2.Leave, AddressOf txtAuxiliar2_Leave

            Me.txtClass2.Text = objAccount.AccountClass
            Me.txtGoup2.Text = objAccount.AccountGroup
            Me.txtGreater2.Text = objAccount.AccountGreater
            Me.txtSub2.Text = objAccount.SubAccount
            Me.txtAuxiliar2.Text = objAccount.AuxiliarAccount
            Me.lblAccountName2.Text = objAccount.Name

            AddHandler txtGreater2.Leave, AddressOf txtGreater2_Leave
            AddHandler txtSub2.Leave, AddressOf txtSub2_Leave
            AddHandler txtAuxiliar2.Leave, AddressOf txtAuxiliar2_Leave

            objAccount = Nothing
            objfrmSearchA = Nothing

        End Sub

        Private Sub txtSub1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub1.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass1.Text & Me.txtGoup1.Text &
                                  Me.txtGreater1.Text & Me.txtSub1.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName1.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            Me.txtAuxiliar1.Focus()

        End Sub

        Private Sub txtSub2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub2.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass2.Text & Me.txtGoup2.Text &
                                  Me.txtGreater2.Text & Me.txtSub2.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName2.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            Me.txtAuxiliar2.Focus()

        End Sub

        Private Sub txtGreater1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGreater1.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass1.Text & Me.txtGoup1.Text &
                                  Me.txtGreater1.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName1.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            Me.txtSub1.Focus()

        End Sub

        Private Sub txtGreater2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGreater2.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass2.Text & Me.txtGoup2.Text &
                                  Me.txtGreater2.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName2.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            Me.txtSub2.Focus()
        End Sub

        Private Sub txtClass1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtClass1.TextChanged
            If Me.txtClass1.Text.Length = 1 Then
                Me.txtGoup1.Focus()
            End If
        End Sub

        Private Sub txtClass2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtClass2.TextChanged
            If Me.txtClass2.Text.Length = 1 Then
                Me.txtGoup2.Focus()
            End If
        End Sub

        Private Sub txtGoup1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGoup1.TextChanged
            If txtGoup1.Text.Length = 1 Then
                txtGreater1.Focus()
            End If
        End Sub

        Private Sub txtGoup2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGoup2.TextChanged
            If txtGoup2.Text.Length = 1 Then
                txtGreater2.Focus()
            End If
        End Sub

        Private Sub txtGreater1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGreater1.TextChanged
            If txtGreater1.Text.Length = 2 Then
                txtSub1.Focus()
            End If
        End Sub

        Private Sub txtGreater2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGreater2.TextChanged
            If txtGreater2.Text.Length = 2 Then
                txtSub2.Focus()
            End If
        End Sub

        Private Sub txtSub1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSub1.TextChanged
            If txtSub1.Text.Length = 2 Then
                txtAuxiliar1.Focus()
            End If
        End Sub

        Private Sub txtSub2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSub2.TextChanged
            If txtSub2.Text.Length = 2 Then
                txtAuxiliar2.Focus()
            End If
        End Sub

        Private Sub optCompania_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optCompania.CheckedChanged

            If Me.optCompania.Checked Then
                Me.cboCompany.Enabled = True
            Else
                Me.cboCompany.Enabled = False
            End If

        End Sub

        Private Sub optAgencia_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optAgencia.CheckedChanged

            If Me.optAgencia.Checked Then
                Me.cboListAgencies.Enabled = True
            Else
                Me.cboListAgencies.Enabled = False
            End If

        End Sub

        Private Sub optSucursal_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optSucursal.CheckedChanged

            If Me.optSucursal.Checked Then
                Me.cboOficce1.Enabled = True
            Else
                Me.cboOficce1.Enabled = False
            End If

        End Sub

        Private Sub optComprobacion_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optComprobacion.CheckedChanged

            If Me.optComprobacion.Checked Then
                Me.grdDetalle.Visible = True
                Me.grbAccountLevel.Visible = True
            Else
                Me.grdDetalle.Visible = False
                Me.grbAccountLevel.Visible = False
            End If

        End Sub

        Private Sub optGeneral_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optGeneral.CheckedChanged

            If Me.optGeneral.Checked Then
                Me.grdDetalle.Visible = True
                Me.grbAccountLevel.Visible = True
            Else
                Me.grdDetalle.Visible = False
                Me.grbAccountLevel.Visible = False
            End If

        End Sub

        Private Sub optInventario_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optInventario.CheckedChanged

            If Me.optInventario.Checked Then
                Me.grdDetalle.Visible = False
                Me.grbAccountLevel.Visible = False
            End If

        End Sub

        Private Sub optPYGFecha_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optPYGFecha.CheckedChanged

            If Me.optPYGFecha.Checked Then
                Me.grdDetalle.Visible = False
                Me.grbAccountLevel.Visible = False
            End If

        End Sub

        Private Sub optPYGNIT_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optPYGNIT.CheckedChanged

            If Me.optPYGNIT.Checked Then
                Me.grdDetalle.Visible = False
                Me.grbAccountLevel.Visible = False
            End If

        End Sub

        Private Sub optBalanceNIT_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optBalanceNIT.CheckedChanged
            If Me.optBalanceNIT.Checked Then
                Me.grdDetalle.Visible = False
                Me.grbAccountLevel.Visible = False
            End If
        End Sub

        Private Sub optBalancePYG1_CheckedChanged(sender As Object, e As EventArgs) Handles optBalancePYG1.CheckedChanged

        End Sub

        Private Sub optUNegocio_CheckedChanged(sender As Object, e As EventArgs) Handles optUNegocio.CheckedChanged

            If Me.optUNegocio.Checked Then
                Me.cboUNegocio.Enabled = True
            Else
                Me.cboUNegocio.Enabled = False
            End If

        End Sub
    End Class

End Namespace