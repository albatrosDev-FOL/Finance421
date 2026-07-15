Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Accounting
    Public Class frmBalanceAndPyG
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
        Private frmPrincipal As frmMain
        Private objParameters As Collection
        Private objAccount As Accounts.clsAccounts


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
        Friend WithEvents grbAccountLevel As System.Windows.Forms.GroupBox
        Friend WithEvents optGreater As System.Windows.Forms.RadioButton
        Friend WithEvents optSubAccount As System.Windows.Forms.RadioButton
        Friend WithEvents optAuxiliar As System.Windows.Forms.RadioButton
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents optInventory As System.Windows.Forms.RadioButton
        Friend WithEvents optTypeGeneral As System.Windows.Forms.RadioButton
        Friend WithEvents optTypeVerification As System.Windows.Forms.RadioButton
        Friend WithEvents optBalance As System.Windows.Forms.RadioButton
        Friend WithEvents optPyG As System.Windows.Forms.RadioButton
        Friend WithEvents optBalanceAndPyG As System.Windows.Forms.RadioButton
        Friend WithEvents grbGroups As System.Windows.Forms.GroupBox
        Friend WithEvents cbolListAgencyBranches As System.Windows.Forms.ComboBox
        Friend WithEvents cboListAgencies As System.Windows.Forms.ComboBox
        Friend WithEvents optAgencyBranches As System.Windows.Forms.RadioButton
        Friend WithEvents optAgencies As System.Windows.Forms.RadioButton
        Friend WithEvents optGroupAgencies As System.Windows.Forms.RadioButton
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents GrpDetailReport As System.Windows.Forms.GroupBox
        Friend WithEvents optPyGMonth As System.Windows.Forms.RadioButton
        Friend WithEvents optPyGPorNit As System.Windows.Forms.RadioButton
        Friend WithEvents OptBalancePorNit As System.Windows.Forms.RadioButton
        Friend WithEvents grbRangeAccounts As System.Windows.Forms.GroupBox
        Friend WithEvents lblAccountName2 As System.Windows.Forms.Label
        Friend WithEvents lblAccountName1 As System.Windows.Forms.Label
        Friend WithEvents chkAllAccount As System.Windows.Forms.CheckBox
        Friend WithEvents cmdFindAccount2 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAuxiliar2 As System.Windows.Forms.TextBox
        Friend WithEvents txtSub2 As System.Windows.Forms.TextBox
        Friend WithEvents txtGreater2 As System.Windows.Forms.TextBox
        Friend WithEvents txtGoup2 As System.Windows.Forms.TextBox
        Friend WithEvents txtClass2 As System.Windows.Forms.TextBox
        Friend WithEvents cmdFindAccount1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAuxiliar1 As System.Windows.Forms.TextBox
        Friend WithEvents txtSub1 As System.Windows.Forms.TextBox
        Friend WithEvents txtGreater1 As System.Windows.Forms.TextBox
        Friend WithEvents txtGoup1 As System.Windows.Forms.TextBox
        Friend WithEvents txtClass1 As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBalanceAndPyG))
            Me.grbAccountLevel = New System.Windows.Forms.GroupBox()
            Me.optAuxiliar = New System.Windows.Forms.RadioButton()
            Me.optSubAccount = New System.Windows.Forms.RadioButton()
            Me.optGreater = New System.Windows.Forms.RadioButton()
            Me.grbGroups = New System.Windows.Forms.GroupBox()
            Me.cbolListAgencyBranches = New System.Windows.Forms.ComboBox()
            Me.cboListAgencies = New System.Windows.Forms.ComboBox()
            Me.optAgencyBranches = New System.Windows.Forms.RadioButton()
            Me.optAgencies = New System.Windows.Forms.RadioButton()
            Me.optGroupAgencies = New System.Windows.Forms.RadioButton()
            Me.grbPeriod = New System.Windows.Forms.GroupBox()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.lblFinal = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.OptBalancePorNit = New System.Windows.Forms.RadioButton()
            Me.optPyGPorNit = New System.Windows.Forms.RadioButton()
            Me.optPyGMonth = New System.Windows.Forms.RadioButton()
            Me.optInventory = New System.Windows.Forms.RadioButton()
            Me.optTypeGeneral = New System.Windows.Forms.RadioButton()
            Me.optTypeVerification = New System.Windows.Forms.RadioButton()
            Me.GrpDetailReport = New System.Windows.Forms.GroupBox()
            Me.optBalanceAndPyG = New System.Windows.Forms.RadioButton()
            Me.optPyG = New System.Windows.Forms.RadioButton()
            Me.optBalance = New System.Windows.Forms.RadioButton()
            Me.grbRangeAccounts = New System.Windows.Forms.GroupBox()
            Me.lblAccountName2 = New IntegraMenuUserC.uscLabel()
            Me.lblAccountName1 = New IntegraMenuUserC.uscLabel()
            Me.chkAllAccount = New System.Windows.Forms.CheckBox()
            Me.cmdFindAccount2 = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtAuxiliar2 = New System.Windows.Forms.TextBox()
            Me.txtSub2 = New System.Windows.Forms.TextBox()
            Me.txtGreater2 = New System.Windows.Forms.TextBox()
            Me.txtGoup2 = New System.Windows.Forms.TextBox()
            Me.txtClass2 = New System.Windows.Forms.TextBox()
            Me.cmdFindAccount1 = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtAuxiliar1 = New System.Windows.Forms.TextBox()
            Me.txtSub1 = New System.Windows.Forms.TextBox()
            Me.txtGreater1 = New System.Windows.Forms.TextBox()
            Me.txtGoup1 = New System.Windows.Forms.TextBox()
            Me.txtClass1 = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.grbAccountLevel.SuspendLayout()
            Me.grbGroups.SuspendLayout()
            Me.grbPeriod.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.GrpDetailReport.SuspendLayout()
            Me.grbRangeAccounts.SuspendLayout()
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
            'grbAccountLevel
            '
            Me.grbAccountLevel.Controls.Add(Me.optAuxiliar)
            Me.grbAccountLevel.Controls.Add(Me.optSubAccount)
            Me.grbAccountLevel.Controls.Add(Me.optGreater)
            Me.grbAccountLevel.Location = New System.Drawing.Point(3, 511)
            Me.grbAccountLevel.Name = "grbAccountLevel"
            Me.grbAccountLevel.Size = New System.Drawing.Size(432, 48)
            Me.grbAccountLevel.TabIndex = 5
            Me.grbAccountLevel.TabStop = False
            Me.grbAccountLevel.Text = "Nivel de Cuenta"
            '
            'optAuxiliar
            '
            Me.optAuxiliar.Location = New System.Drawing.Point(336, 16)
            Me.optAuxiliar.Name = "optAuxiliar"
            Me.optAuxiliar.Size = New System.Drawing.Size(64, 24)
            Me.optAuxiliar.TabIndex = 3
            Me.optAuxiliar.Text = "Auxiliar"
            '
            'optSubAccount
            '
            Me.optSubAccount.Location = New System.Drawing.Point(224, 16)
            Me.optSubAccount.Name = "optSubAccount"
            Me.optSubAccount.Size = New System.Drawing.Size(80, 24)
            Me.optSubAccount.TabIndex = 2
            Me.optSubAccount.Text = "SubCuenta"
            '
            'optGreater
            '
            Me.optGreater.Location = New System.Drawing.Point(104, 16)
            Me.optGreater.Name = "optGreater"
            Me.optGreater.Size = New System.Drawing.Size(96, 24)
            Me.optGreater.TabIndex = 1
            Me.optGreater.Text = "Cuenta Mayor"
            '
            'grbGroups
            '
            Me.grbGroups.Controls.Add(Me.cbolListAgencyBranches)
            Me.grbGroups.Controls.Add(Me.cboListAgencies)
            Me.grbGroups.Controls.Add(Me.optAgencyBranches)
            Me.grbGroups.Controls.Add(Me.optAgencies)
            Me.grbGroups.Controls.Add(Me.optGroupAgencies)
            Me.grbGroups.Location = New System.Drawing.Point(4, 53)
            Me.grbGroups.Name = "grbGroups"
            Me.grbGroups.Size = New System.Drawing.Size(432, 112)
            Me.grbGroups.TabIndex = 0
            Me.grbGroups.TabStop = False
            Me.grbGroups.Text = "Orden de Impresión"
            '
            'cbolListAgencyBranches
            '
            Me.cbolListAgencyBranches.Location = New System.Drawing.Point(152, 72)
            Me.cbolListAgencyBranches.Name = "cbolListAgencyBranches"
            Me.cbolListAgencyBranches.Size = New System.Drawing.Size(264, 21)
            Me.cbolListAgencyBranches.TabIndex = 1
            '
            'cboListAgencies
            '
            Me.cboListAgencies.Location = New System.Drawing.Point(152, 48)
            Me.cboListAgencies.Name = "cboListAgencies"
            Me.cboListAgencies.Size = New System.Drawing.Size(264, 21)
            Me.cboListAgencies.TabIndex = 0
            '
            'optAgencyBranches
            '
            Me.optAgencyBranches.Location = New System.Drawing.Point(24, 72)
            Me.optAgencyBranches.Name = "optAgencyBranches"
            Me.optAgencyBranches.Size = New System.Drawing.Size(112, 24)
            Me.optAgencyBranches.TabIndex = 2
            Me.optAgencyBranches.Text = "Sucursal"
            '
            'optAgencies
            '
            Me.optAgencies.Location = New System.Drawing.Point(24, 48)
            Me.optAgencies.Name = "optAgencies"
            Me.optAgencies.Size = New System.Drawing.Size(104, 24)
            Me.optAgencies.TabIndex = 1
            Me.optAgencies.Text = "Agencia"
            '
            'optGroupAgencies
            '
            Me.optGroupAgencies.Checked = True
            Me.optGroupAgencies.Location = New System.Drawing.Point(24, 24)
            Me.optGroupAgencies.Name = "optGroupAgencies"
            Me.optGroupAgencies.Size = New System.Drawing.Size(144, 24)
            Me.optGroupAgencies.TabIndex = 0
            Me.optGroupAgencies.TabStop = True
            Me.optGroupAgencies.Text = "Grupo de Agencias"
            Me.optGroupAgencies.Visible = False
            '
            'grbPeriod
            '
            Me.grbPeriod.Controls.Add(Me.lblInitial)
            Me.grbPeriod.Controls.Add(Me.lblFinal)
            Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
            Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
            Me.grbPeriod.Location = New System.Drawing.Point(4, 277)
            Me.grbPeriod.Name = "grbPeriod"
            Me.grbPeriod.Size = New System.Drawing.Size(432, 56)
            Me.grbPeriod.TabIndex = 2
            Me.grbPeriod.TabStop = False
            Me.grbPeriod.Text = "Período"
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(24, 29)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(40, 23)
            Me.lblInitial.TabIndex = 4
            Me.lblInitial.Text = "Desde"
            '
            'lblFinal
            '
            Me.lblFinal.Location = New System.Drawing.Point(216, 24)
            Me.lblFinal.Name = "lblFinal"
            Me.lblFinal.Size = New System.Drawing.Size(48, 23)
            Me.lblFinal.TabIndex = 3
            Me.lblFinal.Text = "Hasta"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtpFinalDate.Location = New System.Drawing.Point(264, 24)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(112, 20)
            Me.dtpFinalDate.TabIndex = 1
            Me.dtpFinalDate.Value = New Date(2004, 4, 27, 0, 0, 0, 0)
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtpInitialDate.Location = New System.Drawing.Point(80, 24)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(112, 20)
            Me.dtpInitialDate.TabIndex = 0
            Me.dtpInitialDate.Value = New Date(2004, 4, 27, 0, 0, 0, 0)
            '
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(355, 565)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(80, 24)
            Me.cmdAccept.TabIndex = 6
            Me.cmdAccept.Text = "Generar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.OptBalancePorNit)
            Me.GroupBox1.Controls.Add(Me.optPyGPorNit)
            Me.GroupBox1.Controls.Add(Me.optPyGMonth)
            Me.GroupBox1.Controls.Add(Me.optInventory)
            Me.GroupBox1.Controls.Add(Me.optTypeGeneral)
            Me.GroupBox1.Controls.Add(Me.optTypeVerification)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 337)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(216, 168)
            Me.GroupBox1.TabIndex = 3
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Tipos de Reporte"
            '
            'OptBalancePorNit
            '
            Me.OptBalancePorNit.Location = New System.Drawing.Point(8, 136)
            Me.OptBalancePorNit.Name = "OptBalancePorNit"
            Me.OptBalancePorNit.Size = New System.Drawing.Size(88, 24)
            Me.OptBalancePorNit.TabIndex = 5
            Me.OptBalancePorNit.Text = "Balance Nit"
            '
            'optPyGPorNit
            '
            Me.optPyGPorNit.Location = New System.Drawing.Point(8, 112)
            Me.optPyGPorNit.Name = "optPyGPorNit"
            Me.optPyGPorNit.Size = New System.Drawing.Size(88, 24)
            Me.optPyGPorNit.TabIndex = 4
            Me.optPyGPorNit.Text = "PyG Por Nit"
            '
            'optPyGMonth
            '
            Me.optPyGMonth.Location = New System.Drawing.Point(8, 88)
            Me.optPyGMonth.Name = "optPyGMonth"
            Me.optPyGMonth.Size = New System.Drawing.Size(136, 24)
            Me.optPyGMonth.TabIndex = 3
            Me.optPyGMonth.Text = "PyG Rango de Fechas"
            '
            'optInventory
            '
            Me.optInventory.Location = New System.Drawing.Point(8, 64)
            Me.optInventory.Name = "optInventory"
            Me.optInventory.Size = New System.Drawing.Size(128, 24)
            Me.optInventory.TabIndex = 2
            Me.optInventory.Text = "Inventario y Balance"
            '
            'optTypeGeneral
            '
            Me.optTypeGeneral.Location = New System.Drawing.Point(8, 40)
            Me.optTypeGeneral.Name = "optTypeGeneral"
            Me.optTypeGeneral.Size = New System.Drawing.Size(168, 24)
            Me.optTypeGeneral.TabIndex = 1
            Me.optTypeGeneral.Text = "Balance y/o PyG (General)"
            '
            'optTypeVerification
            '
            Me.optTypeVerification.Checked = True
            Me.optTypeVerification.Location = New System.Drawing.Point(8, 16)
            Me.optTypeVerification.Name = "optTypeVerification"
            Me.optTypeVerification.Size = New System.Drawing.Size(200, 24)
            Me.optTypeVerification.TabIndex = 0
            Me.optTypeVerification.TabStop = True
            Me.optTypeVerification.Text = "Balance y/o PyG (Comprobación)"
            '
            'GrpDetailReport
            '
            Me.GrpDetailReport.Controls.Add(Me.optBalanceAndPyG)
            Me.GrpDetailReport.Controls.Add(Me.optPyG)
            Me.GrpDetailReport.Controls.Add(Me.optBalance)
            Me.GrpDetailReport.Location = New System.Drawing.Point(232, 339)
            Me.GrpDetailReport.Name = "GrpDetailReport"
            Me.GrpDetailReport.Size = New System.Drawing.Size(200, 104)
            Me.GrpDetailReport.TabIndex = 4
            Me.GrpDetailReport.TabStop = False
            Me.GrpDetailReport.Text = "Detalle Reporte"
            '
            'optBalanceAndPyG
            '
            Me.optBalanceAndPyG.Location = New System.Drawing.Point(8, 64)
            Me.optBalanceAndPyG.Name = "optBalanceAndPyG"
            Me.optBalanceAndPyG.Size = New System.Drawing.Size(104, 24)
            Me.optBalanceAndPyG.TabIndex = 2
            Me.optBalanceAndPyG.Text = "Balance y PyG"
            '
            'optPyG
            '
            Me.optPyG.Location = New System.Drawing.Point(8, 40)
            Me.optPyG.Name = "optPyG"
            Me.optPyG.Size = New System.Drawing.Size(104, 24)
            Me.optPyG.TabIndex = 1
            Me.optPyG.Text = "Solo PyG"
            '
            'optBalance
            '
            Me.optBalance.Checked = True
            Me.optBalance.Location = New System.Drawing.Point(12, 14)
            Me.optBalance.Name = "optBalance"
            Me.optBalance.Size = New System.Drawing.Size(104, 24)
            Me.optBalance.TabIndex = 0
            Me.optBalance.TabStop = True
            Me.optBalance.Text = "Solo Balance"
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
            Me.grbRangeAccounts.Location = New System.Drawing.Point(3, 165)
            Me.grbRangeAccounts.Name = "grbRangeAccounts"
            Me.grbRangeAccounts.Size = New System.Drawing.Size(432, 111)
            Me.grbRangeAccounts.TabIndex = 1
            Me.grbRangeAccounts.TabStop = False
            Me.grbRangeAccounts.Text = "Cuentas"
            '
            'lblAccountName2
            '
            Me.lblAccountName2.AutoSize = True
            Me.lblAccountName2.Location = New System.Drawing.Point(40, 87)
            Me.lblAccountName2.Name = "lblAccountName2"
            Me.lblAccountName2.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName2.TabIndex = 21
            '
            'lblAccountName1
            '
            Me.lblAccountName1.AutoSize = True
            Me.lblAccountName1.Location = New System.Drawing.Point(40, 46)
            Me.lblAccountName1.Name = "lblAccountName1"
            Me.lblAccountName1.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName1.TabIndex = 20
            '
            'chkAllAccount
            '
            Me.chkAllAccount.Checked = True
            Me.chkAllAccount.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllAccount.Location = New System.Drawing.Point(320, 24)
            Me.chkAllAccount.Name = "chkAllAccount"
            Me.chkAllAccount.Size = New System.Drawing.Size(104, 24)
            Me.chkAllAccount.TabIndex = 6
            Me.chkAllAccount.Text = "Todas"
            '
            'cmdFindAccount2
            '
            Me.cmdFindAccount2.Enabled = False
            Me.cmdFindAccount2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount2.Location = New System.Drawing.Point(290, 63)
            Me.cmdFindAccount2.Name = "cmdFindAccount2"
            Me.cmdFindAccount2.Size = New System.Drawing.Size(24, 23)
            Me.cmdFindAccount2.TabIndex = 12
            Me.cmdFindAccount2.Text = "..."
            '
            'txtAuxiliar2
            '
            Me.txtAuxiliar2.Enabled = False
            Me.txtAuxiliar2.Location = New System.Drawing.Point(160, 65)
            Me.txtAuxiliar2.Name = "txtAuxiliar2"
            Me.txtAuxiliar2.Size = New System.Drawing.Size(128, 20)
            Me.txtAuxiliar2.TabIndex = 11
            '
            'txtSub2
            '
            Me.txtSub2.Enabled = False
            Me.txtSub2.Location = New System.Drawing.Point(136, 65)
            Me.txtSub2.MaxLength = 2
            Me.txtSub2.Name = "txtSub2"
            Me.txtSub2.Size = New System.Drawing.Size(24, 20)
            Me.txtSub2.TabIndex = 10
            '
            'txtGreater2
            '
            Me.txtGreater2.Enabled = False
            Me.txtGreater2.Location = New System.Drawing.Point(112, 65)
            Me.txtGreater2.MaxLength = 2
            Me.txtGreater2.Name = "txtGreater2"
            Me.txtGreater2.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater2.TabIndex = 9
            '
            'txtGoup2
            '
            Me.txtGoup2.Enabled = False
            Me.txtGoup2.Location = New System.Drawing.Point(96, 65)
            Me.txtGoup2.MaxLength = 1
            Me.txtGoup2.Name = "txtGoup2"
            Me.txtGoup2.Size = New System.Drawing.Size(16, 20)
            Me.txtGoup2.TabIndex = 8
            '
            'txtClass2
            '
            Me.txtClass2.Enabled = False
            Me.txtClass2.Location = New System.Drawing.Point(80, 65)
            Me.txtClass2.MaxLength = 1
            Me.txtClass2.Name = "txtClass2"
            Me.txtClass2.Size = New System.Drawing.Size(16, 20)
            Me.txtClass2.TabIndex = 7
            '
            'cmdFindAccount1
            '
            Me.cmdFindAccount1.Enabled = False
            Me.cmdFindAccount1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount1.Location = New System.Drawing.Point(290, 24)
            Me.cmdFindAccount1.Name = "cmdFindAccount1"
            Me.cmdFindAccount1.Size = New System.Drawing.Size(24, 23)
            Me.cmdFindAccount1.TabIndex = 5
            Me.cmdFindAccount1.Text = "..."
            '
            'txtAuxiliar1
            '
            Me.txtAuxiliar1.Enabled = False
            Me.txtAuxiliar1.Location = New System.Drawing.Point(160, 24)
            Me.txtAuxiliar1.Name = "txtAuxiliar1"
            Me.txtAuxiliar1.Size = New System.Drawing.Size(128, 20)
            Me.txtAuxiliar1.TabIndex = 4
            '
            'txtSub1
            '
            Me.txtSub1.Enabled = False
            Me.txtSub1.Location = New System.Drawing.Point(136, 24)
            Me.txtSub1.MaxLength = 2
            Me.txtSub1.Name = "txtSub1"
            Me.txtSub1.Size = New System.Drawing.Size(24, 20)
            Me.txtSub1.TabIndex = 3
            '
            'txtGreater1
            '
            Me.txtGreater1.Enabled = False
            Me.txtGreater1.Location = New System.Drawing.Point(112, 24)
            Me.txtGreater1.MaxLength = 2
            Me.txtGreater1.Name = "txtGreater1"
            Me.txtGreater1.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater1.TabIndex = 2
            '
            'txtGoup1
            '
            Me.txtGoup1.Enabled = False
            Me.txtGoup1.Location = New System.Drawing.Point(96, 24)
            Me.txtGoup1.MaxLength = 1
            Me.txtGoup1.Name = "txtGoup1"
            Me.txtGoup1.Size = New System.Drawing.Size(16, 20)
            Me.txtGoup1.TabIndex = 1
            '
            'txtClass1
            '
            Me.txtClass1.Enabled = False
            Me.txtClass1.Location = New System.Drawing.Point(80, 24)
            Me.txtClass1.MaxLength = 1
            Me.txtClass1.Name = "txtClass1"
            Me.txtClass1.Size = New System.Drawing.Size(16, 20)
            Me.txtClass1.TabIndex = 0
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(32, 65)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(64, 23)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Hasta"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(32, 24)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(64, 23)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Desde"
            '
            'frmBalanceAndPyG
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(439, 601)
            Me.Controls.Add(Me.grbRangeAccounts)
            Me.Controls.Add(Me.GrpDetailReport)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdAccept)
            Me.Controls.Add(Me.grbPeriod)
            Me.Controls.Add(Me.grbGroups)
            Me.Controls.Add(Me.grbAccountLevel)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmBalanceAndPyG"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Balance y PyG"
            Me.Controls.SetChildIndex(Me.grbAccountLevel, 0)
            Me.Controls.SetChildIndex(Me.grbGroups, 0)
            Me.Controls.SetChildIndex(Me.grbPeriod, 0)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GrpDetailReport, 0)
            Me.Controls.SetChildIndex(Me.grbRangeAccounts, 0)
            Me.grbAccountLevel.ResumeLayout(False)
            Me.grbGroups.ResumeLayout(False)
            Me.grbPeriod.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GrpDetailReport.ResumeLayout(False)
            Me.grbRangeAccounts.ResumeLayout(False)
            Me.grbRangeAccounts.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmBalanceAndPyG_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()

            gTlbSaveToolBarState(Me.Name)

            Me.dtpInitialDate.Value = Now
            Me.dtpFinalDate.Value = Now
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir
                    Me.Close()

            End Select

        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click
            Dim dsBalanceAndPyG As DataSet
            Dim dsPyGByNit As DataSet
            Dim dsBalanceNit As DataSet
            Dim objCountableReport As New CountableReports.clsCountableReports
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            rptReport.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperLetter
            Dim rptReportPyG As New Integra_Report.Integra_report.ReportDocument
            Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
            Dim tbCurrentPyG As CrystalDecisions.CrystalReports.Engine.Table
            Dim pasa As Boolean
            pasa = True

            If Not Me.chkAllAccount.Checked Then
                If Len(Me.txtClass1.Text) = 0 Or Len(Me.txtClass2.Text) = 0 Then
                    MsgBox("Debe seleccionar un rango de cuentas")
                    pasa = False
                    Me.txtClass1.Focus()
                End If
            End If

            If pasa = True Then
                Dim intOption As Integer    ' seleccion de cuentas y terceros
                If Me.chkAllAccount.Checked = True Then
                    intOption = 1
                ElseIf Me.chkAllAccount.Checked = False Then
                    intOption = 0
                End If

                ' completamos las cuentas al mismo tamaño
                Dim strAcc1 As String
                Dim strAcc2 As String

                strAcc1 = Me.txtClass1.Text & Me.txtGoup1.Text & Me.txtGreater1.Text & _
                                            Me.txtSub1.Text & Me.txtAuxiliar1.Text

                strAcc2 = Me.txtClass2.Text & Me.txtGoup2.Text & Me.txtGreater2.Text & _
                                        Me.txtSub2.Text & Me.txtAuxiliar2.Text


                If Not Me.chkAllAccount.Checked Then
                    objCountableReport.IntialAccountCode = strAcc1
                    objCountableReport.FinalAccountCode = strAcc2

                Else
                    objCountableReport.IntialAccountCode = ""
                    objCountableReport.FinalAccountCode = ""
                End If

                objCountableReport.ReportID = 1 'Balance y PyG
                objCountableReport.UserTravelAgencyID = gintTravelAgencyID
                objCountableReport.UserTravelAgencyBranchID = gintTravelAgencyBranchID


                If Me.optInventory.Checked = False And Me.optPyGMonth.Checked = False Then
                    'Nivel de Cuentas
                    If Me.optGreater.Checked Then
                        objCountableReport.AccountLevel = 1
                    End If
                    If Me.optSubAccount.Checked Then
                        objCountableReport.AccountLevel = 2
                    End If
                    If Me.optAuxiliar.Checked Then
                        objCountableReport.AccountLevel = 3
                    End If

                    'Detalle Reporte
                    If Me.optBalance.Checked Then
                        objCountableReport.DetailReport = 1

                        If optTypeVerification.Checked = True Then
                            objCountableReport.ReportTitle = "BALANCE DE COMPROBACION - " & Me.dtpInitialDate.Value & "AL " & Me.dtpFinalDate.Value

                        ElseIf optTypeGeneral.Checked = True Then
                            objCountableReport.ReportTitle = "BALANCE GENERAL - " & Me.dtpInitialDate.Value & "AL " & Me.dtpFinalDate.Value
                        End If
                    End If

                    If Me.optPyG.Checked Then
                        objCountableReport.DetailReport = 2
                        objCountableReport.ReportTitle = "ESTADO DE PERDIDAS Y GANANCIAS DEL " & Me.dtpInitialDate.Value & "AL " & Me.dtpFinalDate.Value
                    End If

                    If Me.optBalanceAndPyG.Checked Then
                        objCountableReport.DetailReport = 3
                        objCountableReport.ReportTitle = "BALANCE Y ESTADO DE PERDIDAS Y GANANCIAS DEL " & Me.dtpInitialDate.Value & "AL " & Me.dtpFinalDate.Value
                    End If

                Else
                    If Me.optInventory.Checked = True Then
                        objCountableReport.DetailReport = 4
                        objCountableReport.ReportTitle = "INVENTARIO Y BALANCE DEL " & Me.dtpInitialDate.Value & "AL " & Me.dtpFinalDate.Value
                    Else
                        objCountableReport.DetailReport = 2
                        objCountableReport.ReportTitle = "ESTADO DE PERDIDAS Y GANANCIAS DEL " & Me.dtpInitialDate.Value & "AL " & Me.dtpFinalDate.Value
                    End If
                End If

                If Me.optPyGPorNit.Checked = True Then
                    objCountableReport.ReportTitle = "ESTADO DE PERDIDAS Y GANANCIAS DEL " & Me.dtpInitialDate.Value & "AL " & Me.dtpFinalDate.Value
                End If

                If Me.OptBalancePorNit.Checked = True Then
                    objCountableReport.ReportTitle = "BALANCE POR NIT DEL " & Me.dtpInitialDate.Value & "AL " & Me.dtpFinalDate.Value
                End If

                'Agrupamiento
                If Me.optGroupAgencies.Checked Then
                    objCountableReport.GroupLevel = 1
                    objCountableReport.GroupTravelAgenciesID = gintGroupID
                    objCountableReport.GrouptravelAgenciesName = gstrGroupName
                    objCountableReport.HeaderReport = gstrGroupName
                    objCountableReport.TravelAgencyName = ""
                    objCountableReport.TravelAgencyBranchName = ""
                End If

                If Me.optAgencies.Checked Then
                    objCountableReport.GroupLevel = 2
                    'objCountableReport.GroupTravelAgenciesID = gintGroupID
                    objCountableReport.TravelAgencyID = Me.cboListAgencies.SelectedValue
                    objCountableReport.TravelAgencyName = Me.cboListAgencies.Text
                    objCountableReport.HeaderReport = Me.cboListAgencies.Text
                    objCountableReport.TravelAgencyBranchName = ""
                    objCountableReport.GrouptravelAgenciesName = ""
                End If

                If Me.optAgencyBranches.Checked Then
                    objCountableReport.GroupLevel = 3
                    objCountableReport.TravelAgencyBranchID = Me.cbolListAgencyBranches.SelectedValue
                    objCountableReport.TravelAgencyBranchName = Me.cbolListAgencyBranches.Text
                    objCountableReport.HeaderReport = Me.cbolListAgencyBranches.Text
                    objCountableReport.TravelAgencyName = ""
                    objCountableReport.GrouptravelAgenciesName = ""
                End If

                'Tipo de Reporte
                If Me.optTypeVerification.Checked Then
                    objCountableReport.TypeReport = 1
                    If Me.optSubAccount.Checked = True Then
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptVerificationBalanceAndPyG1.rpt")
                    ElseIf Me.optGreater.Checked = True Then
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptVerificationBalanceAndPyG2.rpt")
                    Else
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptVerificationBalanceAndPyG.rpt")
                    End If

                    If Me.optPyGPorNit.Checked = True Then
                        rptReportPyG.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptVerificationPyGByNit.rpt")
                    Else
                        If Me.optGreater.Checked = True Then
                            rptReportPyG.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptVerificationPyG2.rpt")
                        ElseIf Me.optSubAccount.Checked = True Then
                            rptReportPyG.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptVerificationPyG1.rpt")
                        Else
                            rptReportPyG.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptVerificationPyG.rpt")
                        End If
                    End If
                    'rptReport.Load("..\Accounting\Balance\rptVerificationBalanceAndPyG.rpt")
                    'rptReportPyG.Load("..\Accounting\Balance\rptVerificationBalanceAndPyG.rpt")
                End If

                If Me.optTypeGeneral.Checked Then
                    objCountableReport.TypeReport = 2
                    If Me.optGreater.Checked = True Then
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptGeneralBalanceAndPyG2.rpt")
                    ElseIf Me.optSubAccount.Checked = True Then
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptGeneralBalanceAndPyG1.rpt")
                    Else
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptGeneralBalanceAndPyG.rpt")
                    End If

                    If Me.optPyGPorNit.Checked = True Then
                        rptReportPyG.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptVerificationPyGByNit.rpt")
                    Else
                        If Me.optGreater.Checked = True Then
                            rptReportPyG.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptGeneralPyG2.rpt")
                        ElseIf Me.optSubAccount.Checked = True Then
                            rptReportPyG.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptGeneralPyG1.rpt")
                        Else
                            rptReportPyG.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptGeneralPyG.rpt")
                        End If
                    End If
                End If

                If Me.optInventory.Checked Then
                    objCountableReport.TypeReport = 3
                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptInventoryAndBalance.rpt")
                End If

                If Me.optPyGPorNit.Checked Then
                    objCountableReport.TypeReport = 0
                    rptReportPyG.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptVerificationPyGByNit.rpt")
                End If

                If Me.OptBalancePorNit.Checked Then 'Elizabeth 
                    objCountableReport.TypeReport = 0
                    rptReportPyG.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptVerificationBalanceByNit.rpt")
                End If

                If Me.optPyGMonth.Checked Then
                    objCountableReport.TypeReport = 1
                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptPyGMonth.rpt")
                End If

                If objCountableReport.DetailReport = 3 Then
                    objCountableReport.DetailReport = 1

                    If Me.optTypeVerification.Checked = True Then
                        objCountableReport.ReportTitle = "BALANCE DE COMPROBACION - " & Me.dtpInitialDate.Value & "AL " & Me.dtpFinalDate.Value

                    ElseIf Me.optTypeGeneral.Checked = True Then
                        objCountableReport.ReportTitle = "BALANCE GENERAL - " & Me.dtpInitialDate.Value & "AL " & Me.dtpFinalDate.Value
                    End If

                    objCountableReport.UdlFileName = gstrBackOfficeUDLName
                    objCountableReport.InitialDate = Me.dtpInitialDate.Value
                    objCountableReport.FinalDate = Me.dtpFinalDate.Value

                    If Me.optPyGPorNit.Checked = True Then
                        objCountableReport.AccountLevel = 3
                        dsPyGByNit = objCountableReport.PYGByNit

                    Else
                        If Me.optInventory.Checked Then
                            dsPyGByNit = objCountableReport.BalanceAndPYG 'SR 14122005
                        Else
                            dsBalanceAndPyG = objCountableReport.BalanceAndPYG
                        End If
                    End If

                    tbCurrent = rptReport.Database.Tables(0)

                    If Me.optPyGPorNit.Checked = True Then
                        tbCurrent.SetDataSource(dsPyGByNit.Tables(0))
                    Else
                        If Me.optInventory.Checked Then
                            tbCurrent.SetDataSource(dsPyGByNit.Tables(0)) 'SR 14122005
                        Else
                            tbCurrent.SetDataSource(dsBalanceAndPyG.Tables(0))
                        End If
                    End If


                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    objfrmReportView.MdiParent = Me.MdiParent
                    objfrmReportView.Source = rptReport
                    objfrmReportView.Show()
                    objfrmReportView = Nothing
                    dsBalanceAndPyG = Nothing

                    objCountableReport.DetailReport = 2
                    objCountableReport.ReportTitle = "ESTADO DE PERDIDAS Y GANANCIAS DEL " & Me.dtpInitialDate.Value & "AL " & Me.dtpFinalDate.Value
                    objCountableReport.UdlFileName = gstrBackOfficeUDLName
                    objCountableReport.InitialDate = Me.dtpInitialDate.Value
                    objCountableReport.FinalDate = Me.dtpFinalDate.Value

                    If Me.optPyGPorNit.Checked = True Then
                        objCountableReport.AccountLevel = 3
                        dsPyGByNit = objCountableReport.PYGByNit
                    Else
                        If Me.optInventory.Checked Then
                            dsPyGByNit = objCountableReport.BalanceAndPYG 'SR 14122005
                        Else
                            dsBalanceAndPyG = objCountableReport.BalanceAndPYG
                        End If
                    End If

                    tbCurrentPyG = rptReportPyG.Database.Tables(0)

                    If Me.optPyGPorNit.Checked = True Then
                        tbCurrentPyG.SetDataSource(dsPyGByNit.Tables(0))
                    Else
                        If optInventory.Checked Then
                            tbCurrentPyG.SetDataSource(dsPyGByNit.Tables(0)) 'SR 14122005
                        Else
                            tbCurrentPyG.SetDataSource(dsBalanceAndPyG.Tables(0))
                        End If
                    End If


                    objfrmReportView = New frmReportView
                    objfrmReportView.MdiParent = Me.MdiParent
                    objfrmReportView.Source = rptReportPyG
                    objfrmReportView.Show()
                    objfrmReportView = Nothing
                ElseIf objCountableReport.DetailReport = 4 Then
                    objCountableReport.UdlFileName = gstrBackOfficeUDLName
                    objCountableReport.InitialDate = Me.dtpInitialDate.Value
                    objCountableReport.FinalDate = Me.dtpFinalDate.Value

                    If Me.optPyGPorNit.Checked = True Then
                        objCountableReport.AccountLevel = 3
                        dsPyGByNit = objCountableReport.PYGByNit
                    Else
                        If optInventory.Checked Then
                            dsPyGByNit = objCountableReport.BalanceAndPYG 'SR 14122005
                        Else
                            dsBalanceAndPyG = objCountableReport.BalanceAndPYG
                        End If
                    End If

                    tbCurrent = rptReport.Database.Tables(0)

                    If Me.optPyGPorNit.Checked = True Then
                        tbCurrent.SetDataSource(dsPyGByNit.Tables(0))
                    Else
                        If optInventory.Checked Then
                            tbCurrent.SetDataSource(dsPyGByNit.Tables(0)) 'SR 14122005
                        Else
                            tbCurrent.SetDataSource(dsBalanceAndPyG.Tables(0))
                        End If
                    End If

                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    objfrmReportView.MdiParent = Me.MdiParent
                    objfrmReportView.Source = rptReport
                    objfrmReportView.Show()
                    objfrmReportView = Nothing
                Else
                    objCountableReport.UdlFileName = gstrBackOfficeUDLName
                    objCountableReport.InitialDate = Me.dtpInitialDate.Value
                    objCountableReport.FinalDate = Me.dtpFinalDate.Value

                    If Me.optPyGPorNit.Checked = True Then
                        objCountableReport.AccountLevel = 3
                        dsPyGByNit = objCountableReport.PYGByNit
                    ElseIf Me.OptBalancePorNit.Checked = True Then
                        objCountableReport.AccountLevel = 3
                        dsBalanceNit = objCountableReport.BalanceByNit
                    Else
                        If optInventory.Checked Then
                            dsPyGByNit = objCountableReport.BalanceAndPYG
                        Else
                            dsBalanceAndPyG = objCountableReport.BalanceAndPYG
                        End If
                    End If


                    If Me.optPyG.Checked Or Me.optPyGPorNit.Checked = True Or Me.OptBalancePorNit.Checked = True Then
                        tbCurrent = rptReportPyG.Database.Tables(0)

                        If Me.optPyGPorNit.Checked = True Then
                            tbCurrent.SetDataSource(dsPyGByNit.Tables(0))
                        ElseIf Me.OptBalancePorNit.Checked = True Then
                            tbCurrent.SetDataSource(dsBalanceNit.Tables(0))
                        Else
                            If optInventory.Checked Then
                                tbCurrent.SetDataSource(dsPyGByNit.Tables(0)) 'SR 14122005
                            Else
                                tbCurrent.SetDataSource(dsBalanceAndPyG.Tables(0))
                            End If
                        End If

                        Dim objfrmReportView As frmReportView
                        objfrmReportView = New frmReportView
                        objfrmReportView.MdiParent = Me.MdiParent
                        objfrmReportView.Source = rptReportPyG
                        objfrmReportView.Show()
                        objfrmReportView = Nothing
                    Else
                        tbCurrent = rptReport.Database.Tables(0)

                        If Me.optPyGPorNit.Checked = True Then
                            tbCurrent.SetDataSource(dsPyGByNit.Tables(0))
                        Else
                            If optInventory.Checked Then
                                tbCurrent.SetDataSource(dsPyGByNit.Tables(0)) 'SR 14122005
                            Else
                                tbCurrent.SetDataSource(dsBalanceAndPyG.Tables(0))
                            End If
                        End If

                        Dim objfrmReportView As frmReportView
                        objfrmReportView = New frmReportView
                        objfrmReportView.MdiParent = Me.MdiParent
                        objfrmReportView.Source = rptReport
                        objfrmReportView.Show()
                        objfrmReportView = Nothing
                    End If
                End If
            End If

        End Sub

        Private Sub optAgencies_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optAgencies.CheckedChanged
            Call ListTravelAgencies()
        End Sub

        Private Sub ListTravelAgencies()
            Dim objTravelAgencies As New TravelAgencies.clsTravelAgencies
            Dim dsTravelAgencies As New DataSet

            objTravelAgencies.UdlFileName = gstrBackOfficeUDLName

            objTravelAgencies.ID = gintTravelAgencyID
            objTravelAgencies.GetGroupTtravelAgenciesID()
            objTravelAgencies.GroupID = objTravelAgencies.GroupID
            ''objTravelAgencies.GroupTravelAgenciesID = objTravelAgencies.GroupID
            objTravelAgencies.Name = ""

            dsTravelAgencies = objTravelAgencies.List
            Me.cboListAgencies.DataSource = dsTravelAgencies.Tables(0)
            Me.cboListAgencies.DisplayMember = "Name"
            Me.cboListAgencies.ValueMember = "ID"
            Me.cboListAgencies.SelectedIndex = 0

            dsTravelAgencies = Nothing
            objTravelAgencies = Nothing
        End Sub

        Private Sub ListTravelAgencyBranches()
            Dim mTravelAgencyBranches As New Collection
            Dim dt As New DataTable
            Dim dr As DataRow
            Dim item As Object

            mTravelAgencyBranches = gcolTravelAgencyBranches

            dt.Columns.Add("Id")
            dt.Columns.Add("Name")

            For Each item In mTravelAgencyBranches
                dr = dt.NewRow
                dr.Item("Id") = item.Id
                dr.Item("Name") = item.Name
                dt.Rows.Add(dr)
            Next

            Me.cbolListAgencyBranches.DataSource = dt
            Me.cbolListAgencyBranches.ValueMember = "Id"
            Me.cbolListAgencyBranches.DisplayMember = "Name"
        End Sub

        Private Sub optAgencyBranches_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optAgencyBranches.CheckedChanged
            If cboListAgencies.Items.Count = 0 Then
                Call ListTravelAgencies()
            End If

            Call ListTravelAgencyBranches()
        End Sub

        Private Sub frmBalanceAndPyG_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmBalanceAndPyG_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub optInventory_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optInventory.CheckedChanged
            Me.grbAccountLevel.Visible = False
            Me.GrpDetailReport.Visible = False
        End Sub

        Private Sub optTypeVerification_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optTypeVerification.CheckedChanged
            Me.grbAccountLevel.Visible = True
            Me.GrpDetailReport.Visible = True
        End Sub

        Private Sub optTypeGeneral_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optTypeGeneral.CheckedChanged
            Me.grbAccountLevel.Visible = True
            Me.GrpDetailReport.Visible = True
        End Sub

        Private Sub optPyGMonth_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optPyGMonth.CheckedChanged
            Me.grbAccountLevel.Visible = False
            Me.GrpDetailReport.Visible = False
        End Sub

        Private Sub optPyGPorNit_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles optPyGPorNit.CheckedChanged
            Me.grbAccountLevel.Visible = False
            Me.GrpDetailReport.Visible = False
        End Sub

        Private Sub OptBalancePorNit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles OptBalancePorNit.Click
            Me.grbAccountLevel.Visible = False
            Me.GrpDetailReport.Visible = False
        End Sub

        Private Sub txtClass1_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtClass1.TextChanged
            If Me.txtClass1.Text.Length = 1 Then
                Me.txtGoup1.Focus()
            End If
        End Sub

        Private Sub txtClass2_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtClass2.TextChanged
            If Me.txtClass2.Text.Length = 1 Then
                Me.txtGoup2.Focus()
            End If
        End Sub

        Private Sub txtGoup1_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGoup1.TextChanged
            If txtGoup1.Text.Length = 1 Then
                txtGreater1.Focus()
            End If
        End Sub

        Private Sub txtGoup2_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGoup2.TextChanged
            If txtGoup2.Text.Length = 1 Then
                txtGreater2.Focus()
            End If
        End Sub

        Private Sub txtGreater1_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGreater1.TextChanged
            If txtGreater1.Text.Length = 2 Then
                txtSub1.Focus()
            End If
        End Sub

        Private Sub txtGreater2_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGreater2.TextChanged
            If txtGreater2.Text.Length = 2 Then
                txtSub2.Focus()
            End If
        End Sub

        Private Sub txtSub1_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub1.TextChanged
            If txtSub1.Text.Length = 2 Then
                txtAuxiliar1.Focus()
            End If
        End Sub

        Private Sub txtSub2_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub2.TextChanged
            If txtSub2.Text.Length = 2 Then
                txtAuxiliar2.Focus()
            End If
        End Sub

        Private Sub cmdFindAccount1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdFindAccount1.Click
            Dim objfrmSearchA As frmAccountsSearchc

            objAccount = New Accounts.clsAccounts
            objfrmSearchA = New frmAccountsSearchc
            objfrmSearchA.objAccount = objAccount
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

        Private Sub cmdFindAccount2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdFindAccount2.Click
            objAccount = New Accounts.clsAccounts
            Dim objfrmSearchA As frmAccountsSearchc

            objfrmSearchA = New frmAccountsSearchc
            objfrmSearchA.objAccount = objAccount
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

        Private Sub txtGreater1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGreater1.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass1.Text & Me.txtGoup1.Text & _
                                        Me.txtGreater1.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName1.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            End If

            dsAccounts = Nothing
            Me.txtSub1.Focus()
        End Sub

        Private Sub txtGreater2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGreater2.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass2.Text & Me.txtGoup2.Text & _
                                        Me.txtGreater2.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List
            If dsAccounts.Tables(0).Rows.Count <> 0 Then
                Me.lblAccountName2.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
            End If

            dsAccounts = Nothing
            Me.txtSub2.Focus()
        End Sub

        Private Sub txtSub1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub1.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass1.Text & Me.txtGoup1.Text & _
                                        Me.txtGreater1.Text & Me.txtSub1.Text
            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then
                Me.lblAccountName1.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
            End If

            dsAccounts = Nothing
            Me.txtAuxiliar1.Focus()
        End Sub

        Private Sub txtSub2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub2.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass2.Text & Me.txtGoup2.Text & _
                                        Me.txtGreater2.Text & Me.txtSub2.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName2.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            End If

            dsAccounts = Nothing
            Me.txtAuxiliar2.Focus()
        End Sub

        Private Sub txtAuxiliar1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar1.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"

            objAccount.AccountCode = Me.txtClass1.Text & Me.txtGoup1.Text & _
                                        Me.txtGreater1.Text & Me.txtSub1.Text & _
                                        Me.txtAuxiliar1.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName1.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            Else

                MsgBox("No existe la cuenta")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindAccount1_Click(oo, ii)

            End If

            dsAccounts = Nothing
            objAccount = Nothing
        End Sub

        Private Sub txtAuxiliar2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar2.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"

            objAccount.AccountCode = Me.txtClass2.Text & Me.txtGoup2.Text & _
                                        Me.txtGreater2.Text & Me.txtSub2.Text & _
                                        Me.txtAuxiliar2.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then


                Me.lblAccountName2.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            Else

                MsgBox("No existe la cuenta")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindAccount2_Click(oo, ii)

            End If

            dsAccounts = Nothing
            objAccount = Nothing
        End Sub

        Private Sub chkAllAccount_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkAllAccount.CheckedChanged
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
    End Class
End Namespace


