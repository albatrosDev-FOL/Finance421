Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Accounting
    Public Class frmCenCosto
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)






        Private frmPrim As frmMain
        Private objParameters As Collection
        Private mobjThridParty As ThirdParties.clsThirdParties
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
        Friend WithEvents grbOrder As System.Windows.Forms.GroupBox
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbCompany As System.Windows.Forms.GroupBox
        Friend WithEvents cboCompany As System.Windows.Forms.ComboBox
        Friend WithEvents grbRangeAccounts As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents chkAllAccount As System.Windows.Forms.CheckBox
        Friend WithEvents grbRangeThird As System.Windows.Forms.GroupBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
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
        Friend WithEvents lblAccountName2 As System.Windows.Forms.Label
        Friend WithEvents lblAccountName1 As System.Windows.Forms.Label
        Friend WithEvents optAcumulado As System.Windows.Forms.RadioButton
        Friend WithEvents optMovimiento As System.Windows.Forms.RadioButton
        Friend WithEvents chkAcumulaNit As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllsucursal As System.Windows.Forms.CheckBox
        Friend WithEvents chkResumido As System.Windows.Forms.CheckBox
        Friend WithEvents cboCosto1 As System.Windows.Forms.ComboBox
        Friend WithEvents cboCosto2 As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCenCosto))
            Me.grbOrder = New System.Windows.Forms.GroupBox()
            Me.chkResumido = New System.Windows.Forms.CheckBox()
            Me.chkAcumulaNit = New System.Windows.Forms.CheckBox()
            Me.optAcumulado = New System.Windows.Forms.RadioButton()
            Me.optMovimiento = New System.Windows.Forms.RadioButton()
            Me.grbPeriod = New System.Windows.Forms.GroupBox()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.lblFinal = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbCompany = New System.Windows.Forms.GroupBox()
            Me.chkAllsucursal = New System.Windows.Forms.CheckBox()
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
            Me.grbRangeThird = New System.Windows.Forms.GroupBox()
            Me.cboCosto2 = New System.Windows.Forms.ComboBox()
            Me.cboCosto1 = New System.Windows.Forms.ComboBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.grbOrder.SuspendLayout()
            Me.grbPeriod.SuspendLayout()
            Me.grbCompany.SuspendLayout()
            Me.grbRangeAccounts.SuspendLayout()
            Me.grbRangeThird.SuspendLayout()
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
            Me.grbOrder.Controls.Add(Me.chkResumido)
            Me.grbOrder.Controls.Add(Me.chkAcumulaNit)
            Me.grbOrder.Controls.Add(Me.optAcumulado)
            Me.grbOrder.Controls.Add(Me.optMovimiento)
            Me.grbOrder.Location = New System.Drawing.Point(4, 394)
            Me.grbOrder.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbOrder.Name = "grbOrder"
            Me.grbOrder.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbOrder.Size = New System.Drawing.Size(354, 98)
            Me.grbOrder.TabIndex = 3
            Me.grbOrder.TabStop = False
            Me.grbOrder.Text = "Informe"
            '
            'chkResumido
            '
            Me.chkResumido.Location = New System.Drawing.Point(189, 64)
            Me.chkResumido.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkResumido.Name = "chkResumido"
            Me.chkResumido.Size = New System.Drawing.Size(113, 29)
            Me.chkResumido.TabIndex = 3
            Me.chkResumido.Text = "Resumido"
            Me.chkResumido.Visible = False
            '
            'chkAcumulaNit
            '
            Me.chkAcumulaNit.Location = New System.Drawing.Point(189, 18)
            Me.chkAcumulaNit.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAcumulaNit.Name = "chkAcumulaNit"
            Me.chkAcumulaNit.Size = New System.Drawing.Size(157, 39)
            Me.chkAcumulaNit.TabIndex = 2
            Me.chkAcumulaNit.Text = "Tercero acumulado"
            '
            'optAcumulado
            '
            Me.optAcumulado.Location = New System.Drawing.Point(36, 64)
            Me.optAcumulado.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optAcumulado.Name = "optAcumulado"
            Me.optAcumulado.Size = New System.Drawing.Size(145, 29)
            Me.optAcumulado.TabIndex = 1
            Me.optAcumulado.Text = "Acumulado"
            '
            'optMovimiento
            '
            Me.optMovimiento.Checked = True
            Me.optMovimiento.Location = New System.Drawing.Point(36, 22)
            Me.optMovimiento.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optMovimiento.Name = "optMovimiento"
            Me.optMovimiento.Size = New System.Drawing.Size(145, 29)
            Me.optMovimiento.TabIndex = 0
            Me.optMovimiento.TabStop = True
            Me.optMovimiento.Text = "Movimiento"
            '
            'grbPeriod
            '
            Me.grbPeriod.Controls.Add(Me.lblInitial)
            Me.grbPeriod.Controls.Add(Me.lblFinal)
            Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
            Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
            Me.grbPeriod.Location = New System.Drawing.Point(4, 250)
            Me.grbPeriod.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbPeriod.Name = "grbPeriod"
            Me.grbPeriod.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbPeriod.Size = New System.Drawing.Size(354, 136)
            Me.grbPeriod.TabIndex = 1
            Me.grbPeriod.TabStop = False
            Me.grbPeriod.Text = "Período"
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(32, 37)
            Me.lblInitial.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(64, 27)
            Me.lblInitial.TabIndex = 4
            Me.lblInitial.Text = "Desde"
            '
            'lblFinal
            '
            Me.lblFinal.Location = New System.Drawing.Point(32, 82)
            Me.lblFinal.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblFinal.Name = "lblFinal"
            Me.lblFinal.Size = New System.Drawing.Size(64, 27)
            Me.lblFinal.TabIndex = 3
            Me.lblFinal.Text = "Hasta"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(96, 80)
            Me.dtpFinalDate.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(116, 23)
            Me.dtpFinalDate.TabIndex = 1
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(96, 35)
            Me.dtpInitialDate.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(116, 23)
            Me.dtpInitialDate.TabIndex = 0
            '
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(603, 511)
            Me.cmdAccept.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(85, 29)
            Me.cmdAccept.TabIndex = 5
            Me.cmdAccept.Text = "Aceptar"
            '
            'grbCompany
            '
            Me.grbCompany.Controls.Add(Me.chkAllsucursal)
            Me.grbCompany.Controls.Add(Me.cboCompany)
            Me.grbCompany.Location = New System.Drawing.Point(366, 394)
            Me.grbCompany.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbCompany.Name = "grbCompany"
            Me.grbCompany.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbCompany.Size = New System.Drawing.Size(383, 98)
            Me.grbCompany.TabIndex = 4
            Me.grbCompany.TabStop = False
            Me.grbCompany.Text = "Sucursal"
            '
            'chkAllsucursal
            '
            Me.chkAllsucursal.Checked = True
            Me.chkAllsucursal.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllsucursal.Location = New System.Drawing.Point(265, 59)
            Me.chkAllsucursal.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAllsucursal.Name = "chkAllsucursal"
            Me.chkAllsucursal.Size = New System.Drawing.Size(96, 29)
            Me.chkAllsucursal.TabIndex = 1
            Me.chkAllsucursal.Text = "Todas"
            '
            'cboCompany
            '
            Me.cboCompany.Enabled = False
            Me.cboCompany.Location = New System.Drawing.Point(8, 25)
            Me.cboCompany.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboCompany.Name = "cboCompany"
            Me.cboCompany.Size = New System.Drawing.Size(352, 25)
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
            Me.grbRangeAccounts.Location = New System.Drawing.Point(4, 75)
            Me.grbRangeAccounts.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbRangeAccounts.Name = "grbRangeAccounts"
            Me.grbRangeAccounts.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbRangeAccounts.Size = New System.Drawing.Size(751, 167)
            Me.grbRangeAccounts.TabIndex = 0
            Me.grbRangeAccounts.TabStop = False
            Me.grbRangeAccounts.Text = "Cuentas"
            '
            'lblAccountName2
            '
            Me.lblAccountName2.AutoSize = True
            Me.lblAccountName2.Location = New System.Drawing.Point(41, 143)
            Me.lblAccountName2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblAccountName2.Name = "lblAccountName2"
            Me.lblAccountName2.Size = New System.Drawing.Size(0, 17)
            Me.lblAccountName2.TabIndex = 21
            '
            'lblAccountName1
            '
            Me.lblAccountName1.AutoSize = True
            Me.lblAccountName1.Location = New System.Drawing.Point(43, 67)
            Me.lblAccountName1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblAccountName1.Name = "lblAccountName1"
            Me.lblAccountName1.Size = New System.Drawing.Size(0, 17)
            Me.lblAccountName1.TabIndex = 20
            '
            'chkAllAccount
            '
            Me.chkAllAccount.Checked = True
            Me.chkAllAccount.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllAccount.Location = New System.Drawing.Point(489, 29)
            Me.chkAllAccount.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAllAccount.Name = "chkAllAccount"
            Me.chkAllAccount.Size = New System.Drawing.Size(91, 29)
            Me.chkAllAccount.TabIndex = 19
            Me.chkAllAccount.Text = "Todas"
            '
            'cmdFindAccount2
            '
            Me.cmdFindAccount2.Enabled = False
            Me.cmdFindAccount2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount2.Location = New System.Drawing.Point(376, 97)
            Me.cmdFindAccount2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdFindAccount2.Name = "cmdFindAccount2"
            Me.cmdFindAccount2.Size = New System.Drawing.Size(32, 27)
            Me.cmdFindAccount2.TabIndex = 18
            Me.cmdFindAccount2.Text = "..."
            '
            'txtAuxiliar2
            '
            Me.txtAuxiliar2.Enabled = False
            Me.txtAuxiliar2.Location = New System.Drawing.Point(203, 98)
            Me.txtAuxiliar2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtAuxiliar2.Name = "txtAuxiliar2"
            Me.txtAuxiliar2.Size = New System.Drawing.Size(169, 23)
            Me.txtAuxiliar2.TabIndex = 17
            '
            'txtSub2
            '
            Me.txtSub2.Enabled = False
            Me.txtSub2.Location = New System.Drawing.Point(171, 98)
            Me.txtSub2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtSub2.Name = "txtSub2"
            Me.txtSub2.Size = New System.Drawing.Size(31, 23)
            Me.txtSub2.TabIndex = 16
            '
            'txtGreater2
            '
            Me.txtGreater2.Enabled = False
            Me.txtGreater2.Location = New System.Drawing.Point(139, 98)
            Me.txtGreater2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtGreater2.Name = "txtGreater2"
            Me.txtGreater2.Size = New System.Drawing.Size(31, 23)
            Me.txtGreater2.TabIndex = 15
            '
            'txtGoup2
            '
            Me.txtGoup2.Enabled = False
            Me.txtGoup2.Location = New System.Drawing.Point(117, 98)
            Me.txtGoup2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtGoup2.Name = "txtGoup2"
            Me.txtGoup2.Size = New System.Drawing.Size(20, 23)
            Me.txtGoup2.TabIndex = 14
            '
            'txtClass2
            '
            Me.txtClass2.Enabled = False
            Me.txtClass2.Location = New System.Drawing.Point(96, 98)
            Me.txtClass2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtClass2.Name = "txtClass2"
            Me.txtClass2.Size = New System.Drawing.Size(20, 23)
            Me.txtClass2.TabIndex = 13
            '
            'cmdFindAccount1
            '
            Me.cmdFindAccount1.Enabled = False
            Me.cmdFindAccount1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount1.Location = New System.Drawing.Point(376, 29)
            Me.cmdFindAccount1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdFindAccount1.Name = "cmdFindAccount1"
            Me.cmdFindAccount1.Size = New System.Drawing.Size(32, 27)
            Me.cmdFindAccount1.TabIndex = 12
            Me.cmdFindAccount1.Text = "..."
            '
            'txtAuxiliar1
            '
            Me.txtAuxiliar1.Enabled = False
            Me.txtAuxiliar1.Location = New System.Drawing.Point(203, 29)
            Me.txtAuxiliar1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtAuxiliar1.Name = "txtAuxiliar1"
            Me.txtAuxiliar1.Size = New System.Drawing.Size(169, 23)
            Me.txtAuxiliar1.TabIndex = 11
            '
            'txtSub1
            '
            Me.txtSub1.Enabled = False
            Me.txtSub1.Location = New System.Drawing.Point(171, 29)
            Me.txtSub1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtSub1.Name = "txtSub1"
            Me.txtSub1.Size = New System.Drawing.Size(31, 23)
            Me.txtSub1.TabIndex = 10
            '
            'txtGreater1
            '
            Me.txtGreater1.Enabled = False
            Me.txtGreater1.Location = New System.Drawing.Point(139, 29)
            Me.txtGreater1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtGreater1.Name = "txtGreater1"
            Me.txtGreater1.Size = New System.Drawing.Size(31, 23)
            Me.txtGreater1.TabIndex = 9
            '
            'txtGoup1
            '
            Me.txtGoup1.Enabled = False
            Me.txtGoup1.Location = New System.Drawing.Point(117, 29)
            Me.txtGoup1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtGoup1.Name = "txtGoup1"
            Me.txtGoup1.Size = New System.Drawing.Size(20, 23)
            Me.txtGoup1.TabIndex = 8
            '
            'txtClass1
            '
            Me.txtClass1.Enabled = False
            Me.txtClass1.Location = New System.Drawing.Point(96, 29)
            Me.txtClass1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtClass1.Name = "txtClass1"
            Me.txtClass1.Size = New System.Drawing.Size(20, 23)
            Me.txtClass1.TabIndex = 7
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(32, 102)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(64, 27)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Hasta"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(32, 29)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(56, 27)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Desde"
            '
            'grbRangeThird
            '
            Me.grbRangeThird.Controls.Add(Me.cboCosto2)
            Me.grbRangeThird.Controls.Add(Me.cboCosto1)
            Me.grbRangeThird.Controls.Add(Me.Label3)
            Me.grbRangeThird.Controls.Add(Me.Label4)
            Me.grbRangeThird.Location = New System.Drawing.Point(366, 250)
            Me.grbRangeThird.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbRangeThird.Name = "grbRangeThird"
            Me.grbRangeThird.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbRangeThird.Size = New System.Drawing.Size(383, 136)
            Me.grbRangeThird.TabIndex = 2
            Me.grbRangeThird.TabStop = False
            Me.grbRangeThird.Text = "Centros de Costo"
            '
            'cboCosto2
            '
            Me.cboCosto2.DropDownWidth = 230
            Me.cboCosto2.Location = New System.Drawing.Point(121, 88)
            Me.cboCosto2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboCosto2.Name = "cboCosto2"
            Me.cboCosto2.Size = New System.Drawing.Size(239, 25)
            Me.cboCosto2.TabIndex = 1
            '
            'cboCosto1
            '
            Me.cboCosto1.DropDownWidth = 230
            Me.cboCosto1.Location = New System.Drawing.Point(121, 43)
            Me.cboCosto1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboCosto1.Name = "cboCosto1"
            Me.cboCosto1.Size = New System.Drawing.Size(239, 25)
            Me.cboCosto1.TabIndex = 0
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(21, 43)
            Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(92, 27)
            Me.Label3.TabIndex = 5
            Me.Label3.Text = "Desde"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(21, 88)
            Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(64, 27)
            Me.Label4.TabIndex = 5
            Me.Label4.Text = "Hasta"
            '
            'frmCenCosto
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.grbRangeThird)
            Me.Controls.Add(Me.grbRangeAccounts)
            Me.Controls.Add(Me.grbCompany)
            Me.Controls.Add(Me.cmdAccept)
            Me.Controls.Add(Me.grbPeriod)
            Me.Controls.Add(Me.grbOrder)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmCenCosto"
            Me.Size = New System.Drawing.Size(759, 544)
            Me.Controls.SetChildIndex(Me.grbOrder, 0)
            Me.Controls.SetChildIndex(Me.grbPeriod, 0)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.grbCompany, 0)
            Me.Controls.SetChildIndex(Me.grbRangeAccounts, 0)
            Me.Controls.SetChildIndex(Me.grbRangeThird, 0)
            Me.grbOrder.ResumeLayout(False)
            Me.grbPeriod.ResumeLayout(False)
            Me.grbCompany.ResumeLayout(False)
            Me.grbRangeAccounts.ResumeLayout(False)
            Me.grbRangeAccounts.PerformLayout()
            Me.grbRangeThird.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmCenCosto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
            objDateOfClosing = Nothing

            Dim datInitial As New Date(intYear, intMonth, intDay)

            datInitial = DateAdd(DateInterval.Day, 1, datInitial)
            Me.dtpInitialDate.Value = datInitial

            ''''''''''''''''''''''''''''''''''''''
            Dim dsTravelAgencyBranches As New DataSet
            Dim tblBranches As New DataTable("Branches")
            tblBranches.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblBranches.Columns.Add("Name", System.Type.GetType("System.String"))
            dsTravelAgencyBranches.Tables.Add(tblBranches)

            Dim objOficce As Object

            For Each objOficce In gcolTravelAgencyBranches

                Dim drNewRow As DataRow =
                    dsTravelAgencyBranches.Tables("Branches").NewRow

                drNewRow("ID") = objOficce.ID
                drNewRow("Name") = objOficce.Name
                dsTravelAgencyBranches.Tables("Branches").Rows.Add(drNewRow)


            Next
            objOficce = Nothing

            Me.cboCompany.DataSource = dsTravelAgencyBranches.Tables(0)
            Me.cboCompany.DisplayMember = "Name"
            Me.cboCompany.ValueMember = "ID"

            '''''''''''''''''''''
            'combo de cencosto
            Dim dsCencos As New DataSet
            Dim objCos As New CostCenters.clsCostCenters
            objCos.UdlFileName = gstrBackOfficeUDLName
            objCos.TravelAgencyID = gintTravelAgencyID
            objCos.Name = ""
            objCos.Code = ""
            dsCencos = objCos.List

            Dim dvDesde As New DataView(dsCencos.Tables(0),
                "", "ID", DataViewRowState.CurrentRows)

            Dim dvHasta As New DataView(dsCencos.Tables(0),
                "", "ID", DataViewRowState.CurrentRows)

            Me.cboCosto1.DataSource = dvDesde
            Me.cboCosto1.DisplayMember = "Name"
            Me.cboCosto1.ValueMember = "ID"

            Me.cboCosto2.DataSource = dvHasta
            Me.cboCosto2.DisplayMember = "Name"
            Me.cboCosto2.ValueMember = "ID"

            Dim intCant As Integer
            intCant = Me.cboCosto2.Items.Count()
            Me.cboCosto2.SelectedIndex = intCant - 1

            dsCencos = Nothing
            objCos = Nothing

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

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click
            Dim pasa As Boolean

            pasa = True

            If Not Me.chkAllAccount.Checked Then

                If Len(Me.txtClass1.Text) = 0 Or Len(Me.txtClass2.Text) = 0 Then
                    MsgBox("Debe seleccionar un rango de cuentas")
                    pasa = False
                    Me.txtClass1.Focus()
                End If

            End If

            If pasa Then

                Dim blnResumido As Boolean
                Dim blnReporteMov As Boolean
                Dim blnAcumulaTercero As Boolean
                blnAcumulaTercero = False

                If Me.chkResumido.Checked Then
                    blnResumido = True
                Else
                    blnResumido = False
                End If

                If Me.optMovimiento.Checked Then
                    ' reporte de movimiento
                    blnReporteMov = True

                    If Me.chkAcumulaNit.Checked Then
                        blnAcumulaTercero = True
                    Else
                        blnAcumulaTercero = False
                    End If

                Else
                    'reporte acumulado
                    blnReporteMov = False

                End If

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.SPName = "sp_CenCostoRpt"

                ' completamos las cuentas al mismo tamaño
                Dim strAcc1 As String
                Dim strAcc2 As String

                If Me.chkAllAccount.Checked Then
                    strAcc1 = ""
                    strAcc2 = ""
                Else
                    strAcc1 = Me.txtClass1.Text & Me.txtGoup1.Text & Me.txtGreater1.Text &
                                                          Me.txtSub1.Text & Me.txtAuxiliar1.Text
                    strAcc2 = Me.txtClass2.Text & Me.txtGoup2.Text & Me.txtGreater2.Text &
                                            Me.txtSub2.Text & Me.txtAuxiliar2.Text
                End If

                Dim intSucursal As Integer
                If Me.chkAllsucursal.Checked Then
                    intSucursal = 0
                Else
                    intSucursal = Me.cboCompany.SelectedValue
                End If


                Dim intInforme As Integer
                If Me.optMovimiento.Checked Then
                    intInforme = 0

                    If Me.chkAcumulaNit.Checked Then
                        intInforme = 2
                    End If

                Else
                    intInforme = 1
                End If

                Dim intResumen As Integer
                If Me.chkResumido.Checked Then
                    intResumen = 1
                Else
                    intResumen = 0
                End If

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
                AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
                AddParameter("@strAccount1", DbType.String, strAcc1, ParameterDirection.Input)
                AddParameter("@strAccount2", DbType.String, strAcc2, ParameterDirection.Input)
                AddParameter("@intCosto1", DbType.Int32, Me.cboCosto1.SelectedValue, ParameterDirection.Input)
                AddParameter("@intCosto2", DbType.Int32, Me.cboCosto2.SelectedValue, ParameterDirection.Input)
                AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intSucursal", DbType.Int32, intSucursal, ParameterDirection.Input)
                AddParameter("@intInforme", DbType.Int32, intInforme, ParameterDirection.Input)
                AddParameter("@intResumen", DbType.Int32, intResumen, ParameterDirection.Input)


                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsAuxiliar As DataSet
                    dsAuxiliar = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table


                    If intInforme = 0 Then

                        'If Me.chkResumido.Checked Then
                        'Else
                        rptReport.Load(
                            Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptCencos0.rpt")
                        'End If

                    ElseIf intInforme = 1 Then

                        'If Me.chkResumido.Checked Then
                        'Else
                        rptReport.Load(
                           Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptCencos1.rpt")
                        'End If

                    ElseIf intInforme = 2 Then

                        'If Me.chkResumido.Checked Then
                        'Else
                        rptReport.Load(
                            Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptCencos2.rpt")
                        'End If

                    End If


                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsAuxiliar.Tables(0))

                    Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                    objfrmReportView = New frmReportView
                    objfrmReportView.Tittle = Me.Tittle
                    objfrmReportView.Source = rptReport

                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                    dsAuxiliar = Nothing

                Else

                    MsgBox("Error al generar el reporte " & _
                            objDatabase.ErrorNumber.ToString & _
                            objDatabase.ErrorDescription)

                End If

                objDatabase = Nothing


            End If  ' fin del pasa


        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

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

        Private Sub txtAuxiliar1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar1.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"

            objAccount.AccountCode = Me.txtClass1.Text & Me.txtGoup1.Text & _
                                        Me.txtGreater1.Text & Me.txtSub1.Text & _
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
            objAccount = New Accounts.clsAccounts
            Dim objfrmSearchA As frmAccountsSearchc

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

        Private Sub txtAuxiliar2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar2.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"

            objAccount.AccountCode = Me.txtClass2.Text & Me.txtGoup2.Text & _
                                        Me.txtGreater2.Text & Me.txtSub2.Text & _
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
            objAccount.AccountCode = Me.txtClass1.Text & Me.txtGoup1.Text & _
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
            objAccount.AccountCode = Me.txtClass2.Text & Me.txtGoup2.Text & _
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
            objAccount.AccountCode = Me.txtClass1.Text & Me.txtGoup1.Text & _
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
            objAccount.AccountCode = Me.txtClass2.Text & Me.txtGoup2.Text & _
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

        Private Sub optAcumulado_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optAcumulado.CheckedChanged

            If Me.optAcumulado.Checked Then
                Me.chkAcumulaNit.Enabled = False
            Else
                Me.chkAcumulaNit.Enabled = True
            End If

        End Sub

        Private Sub optMovimiento_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optMovimiento.CheckedChanged

            If Me.optMovimiento.Checked Then
                Me.chkAcumulaNit.Enabled = True
            Else
                Me.chkAcumulaNit.Enabled = False
            End If

        End Sub

        Private Sub chkAllsucursal_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllsucursal.CheckedChanged

            If Me.chkAllsucursal.Checked Then
                Me.cboCompany.Enabled = False
            Else
                Me.cboCompany.Enabled = True
            End If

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
    End Class

End Namespace
