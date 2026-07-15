Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports IntegraMenuUserC.DateTimePickerExtensions
Imports System.IO

Namespace Accounting

    Public Class frmAuxiliarBook
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private frmPrim As frmMain
        Private objParameters As Collection
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private objAccount As Accounts.clsAccounts
        Friend WithEvents chkNIIF As System.Windows.Forms.CheckBox
        Private dsCompany As DataSet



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
        Private components As System.ComponentModel.IContainer = Nothing

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        Friend WithEvents grbOrder As System.Windows.Forms.GroupBox
        Friend WithEvents optAccount As System.Windows.Forms.RadioButton
        Friend WithEvents optTransaction As System.Windows.Forms.RadioButton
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
        Friend WithEvents chkAllThird As System.Windows.Forms.CheckBox
        Friend WithEvents cmdFindThird1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtThirdParty1 As System.Windows.Forms.TextBox
        Friend WithEvents cmdFindThird2 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtThirdParty2 As System.Windows.Forms.TextBox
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
        Friend WithEvents lblThird1 As System.Windows.Forms.Label
        Friend WithEvents lblThird2 As System.Windows.Forms.Label
        Friend WithEvents lblAccountName2 As System.Windows.Forms.Label
        Friend WithEvents lblAccountName1 As System.Windows.Forms.Label
        Friend WithEvents chkAccountMov As System.Windows.Forms.CheckBox
        Friend WithEvents optMonth As System.Windows.Forms.RadioButton
        Friend WithEvents chkAgrupa As System.Windows.Forms.CheckBox
        Friend WithEvents chkMes13 As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAuxiliarBook))
        Me.grbOrder = New System.Windows.Forms.GroupBox()
        Me.chkAgrupa = New System.Windows.Forms.CheckBox()
        Me.optMonth = New System.Windows.Forms.RadioButton()
        Me.optTransaction = New System.Windows.Forms.RadioButton()
        Me.optAccount = New System.Windows.Forms.RadioButton()
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbCompany = New System.Windows.Forms.GroupBox()
        Me.cboCompany = New System.Windows.Forms.ComboBox()
        Me.grbRangeAccounts = New System.Windows.Forms.GroupBox()
        Me.chkAccountMov = New System.Windows.Forms.CheckBox()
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
        Me.lblThird2 = New IntegraMenuUserC.uscLabel()
        Me.lblThird1 = New IntegraMenuUserC.uscLabel()
        Me.chkAllThird = New System.Windows.Forms.CheckBox()
        Me.cmdFindThird2 = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtThirdParty2 = New System.Windows.Forms.TextBox()
        Me.cmdFindThird1 = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtThirdParty1 = New System.Windows.Forms.TextBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.chkMes13 = New System.Windows.Forms.CheckBox()
        Me.chkNIIF = New System.Windows.Forms.CheckBox()
        Me.grbOrder.SuspendLayout
        Me.grbPeriod.SuspendLayout
        Me.grbCompany.SuspendLayout
        Me.grbRangeAccounts.SuspendLayout
        Me.grbRangeThird.SuspendLayout
        Me.SuspendLayout
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"),System.Windows.Forms.ImageListStreamer)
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
        Me.grbOrder.Controls.Add(Me.chkAgrupa)
        Me.grbOrder.Controls.Add(Me.optMonth)
        Me.grbOrder.Controls.Add(Me.optTransaction)
        Me.grbOrder.Controls.Add(Me.optAccount)
        Me.grbOrder.Location = New System.Drawing.Point(3, 303)
        Me.grbOrder.Name = "grbOrder"
        Me.grbOrder.Size = New System.Drawing.Size(208, 111)
        Me.grbOrder.TabIndex = 3
        Me.grbOrder.TabStop = false
        Me.grbOrder.Text = "Orden de Impresión"
        '
        'chkAgrupa
        '
        Me.chkAgrupa.AutoSize = true
        Me.chkAgrupa.Location = New System.Drawing.Point(120, 28)
        Me.chkAgrupa.Name = "chkAgrupa"
        Me.chkAgrupa.Size = New System.Drawing.Size(72, 17)
        Me.chkAgrupa.TabIndex = 3
        Me.chkAgrupa.Text = "Agrupado"
        '
        'optMonth
        '
        Me.optMonth.AutoSize = true
        Me.optMonth.Location = New System.Drawing.Point(14, 83)
        Me.optMonth.Name = "optMonth"
        Me.optMonth.Size = New System.Drawing.Size(79, 17)
        Me.optMonth.TabIndex = 2
        Me.optMonth.Text = "Movimiento"
        '
        'optTransaction
        '
        Me.optTransaction.AutoSize = true
        Me.optTransaction.Location = New System.Drawing.Point(14, 55)
        Me.optTransaction.Name = "optTransaction"
        Me.optTransaction.Size = New System.Drawing.Size(91, 17)
        Me.optTransaction.TabIndex = 1
        Me.optTransaction.Text = "Mes - Tercero"
        '
        'optAccount
        '
        Me.optAccount.AutoSize = true
        Me.optAccount.Checked = true
        Me.optAccount.Location = New System.Drawing.Point(14, 27)
        Me.optAccount.Name = "optAccount"
        Me.optAccount.Size = New System.Drawing.Size(91, 17)
        Me.optAccount.TabIndex = 0
        Me.optAccount.TabStop = true
        Me.optAccount.Text = "Tercero - Mes"
        '
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.lblInitial)
        Me.grbPeriod.Controls.Add(Me.lblFinal)
        Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
        Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
        Me.grbPeriod.Location = New System.Drawing.Point(3, 193)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Size = New System.Drawing.Size(208, 104)
        Me.grbPeriod.TabIndex = 1
        Me.grbPeriod.TabStop = false
        Me.grbPeriod.Text = "Período"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(11, 28)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(38, 13)
        Me.lblInitial.TabIndex = 4
        Me.lblInitial.Text = "Desde"
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(11, 59)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(35, 13)
        Me.lblFinal.TabIndex = 3
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(70, 53)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(88, 20)
        Me.dtpFinalDate.TabIndex = 1
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(70, 27)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
        Me.dtpInitialDate.TabIndex = 0
        '
        'cmdAccept
        '
        Me.cmdAccept.Location = New System.Drawing.Point(481, 489)
        Me.cmdAccept.Name = "cmdAccept"
        Me.cmdAccept.Size = New System.Drawing.Size(70, 22)
        Me.cmdAccept.TabIndex = 7
        Me.cmdAccept.Text = "Aceptar"
        '
        'grbCompany
        '
        Me.grbCompany.Controls.Add(Me.cboCompany)
        Me.grbCompany.Location = New System.Drawing.Point(217, 355)
        Me.grbCompany.Name = "grbCompany"
        Me.grbCompany.Size = New System.Drawing.Size(324, 59)
        Me.grbCompany.TabIndex = 4
        Me.grbCompany.TabStop = false
        Me.grbCompany.Text = "Compañía Contable"
        '
        'cboCompany
        '
        Me.cboCompany.Location = New System.Drawing.Point(8, 27)
        Me.cboCompany.Name = "cboCompany"
        Me.cboCompany.Size = New System.Drawing.Size(216, 21)
        Me.cboCompany.TabIndex = 0
        '
        'grbRangeAccounts
        '
        Me.grbRangeAccounts.Controls.Add(Me.chkAccountMov)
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
        Me.grbRangeAccounts.Location = New System.Drawing.Point(3, 56)
        Me.grbRangeAccounts.Name = "grbRangeAccounts"
        Me.grbRangeAccounts.Size = New System.Drawing.Size(538, 131)
        Me.grbRangeAccounts.TabIndex = 0
        Me.grbRangeAccounts.TabStop = false
        Me.grbRangeAccounts.Text = "Cuentas"
        '
        'chkAccountMov
        '
        Me.chkAccountMov.AutoSize = true
        Me.chkAccountMov.Checked = true
        Me.chkAccountMov.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAccountMov.Location = New System.Drawing.Point(307, 71)
        Me.chkAccountMov.Name = "chkAccountMov"
        Me.chkAccountMov.Size = New System.Drawing.Size(125, 17)
        Me.chkAccountMov.TabIndex = 12
        Me.chkAccountMov.Text = "Solo con Movimiento"
        '
        'lblAccountName2
        '
        Me.lblAccountName2.AutoSize = true
        Me.lblAccountName2.Location = New System.Drawing.Point(40, 108)
        Me.lblAccountName2.Name = "lblAccountName2"
        Me.lblAccountName2.Size = New System.Drawing.Size(0, 13)
        Me.lblAccountName2.TabIndex = 21
        '
        'lblAccountName1
        '
        Me.lblAccountName1.AutoSize = true
        Me.lblAccountName1.Location = New System.Drawing.Point(28, 54)
        Me.lblAccountName1.Name = "lblAccountName1"
        Me.lblAccountName1.Size = New System.Drawing.Size(0, 13)
        Me.lblAccountName1.TabIndex = 20
        '
        'chkAllAccount
        '
        Me.chkAllAccount.AutoSize = true
        Me.chkAllAccount.Checked = true
        Me.chkAllAccount.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllAccount.Location = New System.Drawing.Point(307, 27)
        Me.chkAllAccount.Name = "chkAllAccount"
        Me.chkAllAccount.Size = New System.Drawing.Size(56, 17)
        Me.chkAllAccount.TabIndex = 11
        Me.chkAllAccount.Text = "Todas"
        '
        'cmdFindAccount2
        '
        Me.cmdFindAccount2.Enabled = false
        Me.cmdFindAccount2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdFindAccount2.Location = New System.Drawing.Point(272, 75)
        Me.cmdFindAccount2.Name = "cmdFindAccount2"
        Me.cmdFindAccount2.Size = New System.Drawing.Size(24, 21)
        Me.cmdFindAccount2.TabIndex = 18
        Me.cmdFindAccount2.Text = "..."
        '
        'txtAuxiliar2
        '
        Me.txtAuxiliar2.Enabled = false
        Me.txtAuxiliar2.Location = New System.Drawing.Point(139, 76)
        Me.txtAuxiliar2.Name = "txtAuxiliar2"
        Me.txtAuxiliar2.Size = New System.Drawing.Size(128, 20)
        Me.txtAuxiliar2.TabIndex = 10
        '
        'txtSub2
        '
        Me.txtSub2.Enabled = false
        Me.txtSub2.Location = New System.Drawing.Point(115, 76)
        Me.txtSub2.MaxLength = 2
        Me.txtSub2.Name = "txtSub2"
        Me.txtSub2.Size = New System.Drawing.Size(24, 20)
        Me.txtSub2.TabIndex = 9
        '
        'txtGreater2
        '
        Me.txtGreater2.Enabled = false
        Me.txtGreater2.Location = New System.Drawing.Point(91, 76)
        Me.txtGreater2.MaxLength = 2
        Me.txtGreater2.Name = "txtGreater2"
        Me.txtGreater2.Size = New System.Drawing.Size(24, 20)
        Me.txtGreater2.TabIndex = 8
        '
        'txtGoup2
        '
        Me.txtGoup2.Enabled = false
        Me.txtGoup2.Location = New System.Drawing.Point(75, 76)
        Me.txtGoup2.MaxLength = 1
        Me.txtGoup2.Name = "txtGoup2"
        Me.txtGoup2.Size = New System.Drawing.Size(16, 20)
        Me.txtGoup2.TabIndex = 7
        '
        'txtClass2
        '
        Me.txtClass2.Enabled = false
        Me.txtClass2.Location = New System.Drawing.Point(59, 76)
        Me.txtClass2.MaxLength = 1
        Me.txtClass2.Name = "txtClass2"
        Me.txtClass2.Size = New System.Drawing.Size(16, 20)
        Me.txtClass2.TabIndex = 6
        '
        'cmdFindAccount1
        '
        Me.cmdFindAccount1.Enabled = false
        Me.cmdFindAccount1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdFindAccount1.Location = New System.Drawing.Point(272, 27)
        Me.cmdFindAccount1.Name = "cmdFindAccount1"
        Me.cmdFindAccount1.Size = New System.Drawing.Size(24, 21)
        Me.cmdFindAccount1.TabIndex = 12
        Me.cmdFindAccount1.Text = "..."
        '
        'txtAuxiliar1
        '
        Me.txtAuxiliar1.Enabled = false
        Me.txtAuxiliar1.Location = New System.Drawing.Point(139, 27)
        Me.txtAuxiliar1.Name = "txtAuxiliar1"
        Me.txtAuxiliar1.Size = New System.Drawing.Size(128, 20)
        Me.txtAuxiliar1.TabIndex = 5
        '
        'txtSub1
        '
        Me.txtSub1.Enabled = false
        Me.txtSub1.Location = New System.Drawing.Point(115, 27)
        Me.txtSub1.MaxLength = 2
        Me.txtSub1.Name = "txtSub1"
        Me.txtSub1.Size = New System.Drawing.Size(24, 20)
        Me.txtSub1.TabIndex = 3
        '
        'txtGreater1
        '
        Me.txtGreater1.Enabled = false
        Me.txtGreater1.Location = New System.Drawing.Point(91, 27)
        Me.txtGreater1.MaxLength = 2
        Me.txtGreater1.Name = "txtGreater1"
        Me.txtGreater1.Size = New System.Drawing.Size(24, 20)
        Me.txtGreater1.TabIndex = 2
        '
        'txtGoup1
        '
        Me.txtGoup1.Enabled = false
        Me.txtGoup1.Location = New System.Drawing.Point(75, 27)
        Me.txtGoup1.MaxLength = 1
        Me.txtGoup1.Name = "txtGoup1"
        Me.txtGoup1.Size = New System.Drawing.Size(16, 20)
        Me.txtGoup1.TabIndex = 1
        '
        'txtClass1
        '
        Me.txtClass1.Enabled = false
        Me.txtClass1.Location = New System.Drawing.Point(59, 27)
        Me.txtClass1.MaxLength = 1
        Me.txtClass1.Name = "txtClass1"
        Me.txtClass1.Size = New System.Drawing.Size(16, 20)
        Me.txtClass1.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(11, 75)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(35, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Hasta"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(11, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(38, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Desde"
        '
        'grbRangeThird
        '
        Me.grbRangeThird.Controls.Add(Me.lblThird2)
        Me.grbRangeThird.Controls.Add(Me.lblThird1)
        Me.grbRangeThird.Controls.Add(Me.chkAllThird)
        Me.grbRangeThird.Controls.Add(Me.cmdFindThird2)
        Me.grbRangeThird.Controls.Add(Me.txtThirdParty2)
        Me.grbRangeThird.Controls.Add(Me.cmdFindThird1)
        Me.grbRangeThird.Controls.Add(Me.txtThirdParty1)
        Me.grbRangeThird.Controls.Add(Me.Label3)
        Me.grbRangeThird.Controls.Add(Me.Label4)
        Me.grbRangeThird.Location = New System.Drawing.Point(217, 194)
        Me.grbRangeThird.Name = "grbRangeThird"
        Me.grbRangeThird.Size = New System.Drawing.Size(324, 153)
        Me.grbRangeThird.TabIndex = 2
        Me.grbRangeThird.TabStop = false
        Me.grbRangeThird.Text = "Terceros"
        '
        'lblThird2
        '
        Me.lblThird2.AutoSize = true
        Me.lblThird2.Location = New System.Drawing.Point(16, 104)
        Me.lblThird2.Name = "lblThird2"
        Me.lblThird2.Size = New System.Drawing.Size(0, 13)
        Me.lblThird2.TabIndex = 17
        '
        'lblThird1
        '
        Me.lblThird1.AutoSize = true
        Me.lblThird1.Location = New System.Drawing.Point(16, 56)
        Me.lblThird1.Name = "lblThird1"
        Me.lblThird1.Size = New System.Drawing.Size(0, 13)
        Me.lblThird1.TabIndex = 16
        '
        'chkAllThird
        '
        Me.chkAllThird.AutoSize = true
        Me.chkAllThird.Checked = true
        Me.chkAllThird.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllThird.Location = New System.Drawing.Point(19, 130)
        Me.chkAllThird.Name = "chkAllThird"
        Me.chkAllThird.Size = New System.Drawing.Size(56, 17)
        Me.chkAllThird.TabIndex = 2
        Me.chkAllThird.Text = "Todos"
        '
        'cmdFindThird2
        '
        Me.cmdFindThird2.Enabled = false
        Me.cmdFindThird2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdFindThird2.Location = New System.Drawing.Point(176, 78)
        Me.cmdFindThird2.Name = "cmdFindThird2"
        Me.cmdFindThird2.Size = New System.Drawing.Size(24, 21)
        Me.cmdFindThird2.TabIndex = 14
        Me.cmdFindThird2.Text = "..."
        '
        'txtThirdParty2
        '
        Me.txtThirdParty2.Enabled = false
        Me.txtThirdParty2.Location = New System.Drawing.Point(72, 78)
        Me.txtThirdParty2.Name = "txtThirdParty2"
        Me.txtThirdParty2.Size = New System.Drawing.Size(100, 20)
        Me.txtThirdParty2.TabIndex = 1
        '
        'cmdFindThird1
        '
        Me.cmdFindThird1.Enabled = false
        Me.cmdFindThird1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdFindThird1.Location = New System.Drawing.Point(176, 28)
        Me.cmdFindThird1.Name = "cmdFindThird1"
        Me.cmdFindThird1.Size = New System.Drawing.Size(24, 21)
        Me.cmdFindThird1.TabIndex = 12
        Me.cmdFindThird1.Text = "..."
        '
        'txtThirdParty1
        '
        Me.txtThirdParty1.Enabled = false
        Me.txtThirdParty1.Location = New System.Drawing.Point(72, 28)
        Me.txtThirdParty1.Name = "txtThirdParty1"
        Me.txtThirdParty1.Size = New System.Drawing.Size(100, 20)
        Me.txtThirdParty1.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(16, 28)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(38, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Desde"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(16, 78)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(35, 13)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Hasta"
        '
        'chkMes13
        '
        Me.chkMes13.AutoSize = true
        Me.chkMes13.Location = New System.Drawing.Point(217, 420)
        Me.chkMes13.Name = "chkMes13"
        Me.chkMes13.Size = New System.Drawing.Size(232, 17)
        Me.chkMes13.TabIndex = 5
        Me.chkMes13.Text = "Excluir Ultimo Comprobante de Cancelación"
        '
        'chkNIIF
        '
        Me.chkNIIF.AutoSize = true
        Me.chkNIIF.Location = New System.Drawing.Point(217, 443)
        Me.chkNIIF.Name = "chkNIIF"
        Me.chkNIIF.Size = New System.Drawing.Size(158, 17)
        Me.chkNIIF.TabIndex = 6
        Me.chkNIIF.Text = "Incluir Comprobante de NIIF"
        '
        'frmAuxiliarBook
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScroll = true
        Me.Controls.Add(Me.chkNIIF)
        Me.Controls.Add(Me.chkMes13)
        Me.Controls.Add(Me.grbRangeThird)
        Me.Controls.Add(Me.grbRangeAccounts)
        Me.Controls.Add(Me.grbCompany)
        Me.Controls.Add(Me.cmdAccept)
        Me.Controls.Add(Me.grbPeriod)
        Me.Controls.Add(Me.grbOrder)
        Me.Name = "frmAuxiliarBook"
        Me.Size = New System.Drawing.Size(554, 522)
        Me.Controls.SetChildIndex(Me.grbOrder, 0)
        Me.Controls.SetChildIndex(Me.grbPeriod, 0)
        Me.Controls.SetChildIndex(Me.cmdAccept, 0)
        Me.Controls.SetChildIndex(Me.grbCompany, 0)
        Me.Controls.SetChildIndex(Me.grbRangeAccounts, 0)
        Me.Controls.SetChildIndex(Me.grbRangeThird, 0)
        Me.Controls.SetChildIndex(Me.chkMes13, 0)
        Me.Controls.SetChildIndex(Me.chkNIIF, 0)
        Me.grbOrder.ResumeLayout(false)
        Me.grbOrder.PerformLayout
        Me.grbPeriod.ResumeLayout(false)
        Me.grbPeriod.PerformLayout
        Me.grbCompany.ResumeLayout(false)
        Me.grbRangeAccounts.ResumeLayout(false)
        Me.grbRangeAccounts.PerformLayout
        Me.grbRangeThird.ResumeLayout(false)
        Me.grbRangeThird.PerformLayout
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

#End Region

        Private Sub frmDiaryBook_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            '  'frmPrim = Me.ParentForm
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
            Me.dtpInitialDate.DropDownAlign = LeftRightAlignment.Right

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

            If Not Me.chkAllThird.Checked Then
                If Len(Me.txtThirdParty1.Text) = 0 Or Len(Me.txtThirdParty2.Text) = 0 Then
                    MsgBox("Debe seleccionar un rango de terceros")
                    pasa = False
                    Me.txtThirdParty1.Focus()
                End If
            End If

            If pasa Then

                'compañia
                Dim mintCompany As Integer
                Dim strNIT As String
                mintCompany = Me.cboCompany.SelectedValue

                Dim workRow() As DataRow
                workRow = dsCompany.Tables(0).Select("ID='" & mintCompany & "'")
                strNIT = workRow(0).Item("Nit")

                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                ' orden presentacion
                Dim mintOrder As Integer
                Dim strDescri As String

                Dim intAllAccount As Integer
                If Me.chkAccountMov.Checked Then    ' ctas con mov
                    intAllAccount = 1
                Else
                    intAllAccount = 2
                End If

                If Me.chkAgrupa.Checked Then
                    ' para cuentas con terceros que no lo manejan
                    objDatabase.SPName = "sp_AuxiliarBook1"
                Else
                    objDatabase.SPName = "sp_AuxiliarBook"
                End If

                If Me.optAccount.Checked Then
                    mintOrder = 1
                    strDescri = " Tercero - Mes"
                End If

                If Me.optTransaction.Checked Then
                    mintOrder = 2
                    strDescri = " Mes - Tercero"
                    'objDatabase.SPName = "sp_AuxiliarBook1"
                End If

                If Me.optMonth.Checked Then
                    mintOrder = 3
                    strDescri = " Mes"
                End If

                Dim intOption As Integer    ' seleccion de cuentas y terceros
                If Me.chkAllAccount.Checked And Me.chkAllThird.Checked Then
                    intOption = 1
                End If

                If Me.chkAllAccount.Checked And Not Me.chkAllThird.Checked Then
                    intOption = 3
                End If

                If Me.chkAllThird.Checked And Not Me.chkAllAccount.Checked Then
                    intOption = 2
                End If

                If Not Me.chkAllThird.Checked And Not Me.chkAllAccount.Checked Then
                    intOption = 4
                End If


                ' completamos las cuentas al mismo tamaño
                Dim strAcc1 As String
                Dim strAcc2 As String

                strAcc1 = Me.txtClass1.Text & Me.txtGoup1.Text & Me.txtGreater1.Text &
                                            Me.txtSub1.Text & Me.txtAuxiliar1.Text

                strAcc2 = Me.txtClass2.Text & Me.txtGoup2.Text & Me.txtGreater2.Text &
                                        Me.txtSub2.Text & Me.txtAuxiliar2.Text

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@intCompanyID", DbType.Int32, mintCompany, ParameterDirection.Input)
                AddParameter("@strCompanyName", DbType.String, Me.cboCompany.Text, ParameterDirection.Input)
                AddParameter("@strTitle", DbType.String, "Libro Auxiliar" & strDescri, ParameterDirection.Input)
                AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
                AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
                AddParameter("@intOrder", DbType.Int32, mintOrder, ParameterDirection.Input)
                AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intOption", DbType.Int32, intOption, ParameterDirection.Input)
                AddParameter("@strThird1", DbType.String, Me.txtThirdParty1.Text, ParameterDirection.Input)
                AddParameter("@strThird2", DbType.String, Me.txtThirdParty2.Text, ParameterDirection.Input)
                AddParameter("@strAccount1", DbType.String, strAcc1, ParameterDirection.Input)
                AddParameter("@strAccount2", DbType.String, strAcc2, ParameterDirection.Input)
                AddParameter("@intAllAccount", DbType.Int32, intAllAccount, ParameterDirection.Input)
                AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
                AddParameter("@blnMes13", DbType.Boolean, Me.chkMes13.Checked, ParameterDirection.Input)
                AddParameter("@blnNIIF", DbType.Boolean, Me.chkNIIF.Checked, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsAuxiliar As DataSet
                    dsAuxiliar = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    If mintOrder = 1 Then

                        If Me.chkAgrupa.Checked Then

                            rptReport.Load(
                                Directory.GetCurrentDirectory().ToString() & "\Reports\Accounting\rptAuxiliarBookTer.rpt")

                        Else

                            rptReport.Load(
                                Directory.GetCurrentDirectory().ToString() & "\Reports\Accounting\rptAuxiliarBook.rpt")

                        End If

                    Else
                        If Me.optMonth.Checked = False Then

                            If Me.chkAgrupa.Checked Then

                                rptReport.Load(
                                    Directory.GetCurrentDirectory().ToString() & "\Reports\Accounting\rptAuxiliarBookTer1.rpt")

                            Else

                                rptReport.Load(
                                    Directory.GetCurrentDirectory().ToString() & "\Reports\Accounting\rptAuxiliarBook1.rpt")

                            End If

                        Else
                            rptReport.Load(
                               Directory.GetCurrentDirectory().ToString() & "\Reports\Accounting\rptAuxiliarBook2.rpt")
                        End If
                    End If
                    rptReport.SetParameterValue("nit", strNIT)
                    rptReport.SetParameterValue("ExcUCompCan", chkMes13.Checked)
                    rptReport.SetParameterValue("IncCompNiif", chkNIIF.Checked)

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

                    MsgBox("Error al generar el reporte " &
                            objDatabase.ErrorNumber.ToString &
                            objDatabase.ErrorDescription)


                End If

                objDatabase = Nothing

            End If  ' pasa

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub chkAllThird_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllThird.CheckedChanged

            If Me.chkAllThird.Checked Then

                Me.txtThirdParty1.Enabled = False
                Me.txtThirdParty2.Enabled = False
                Me.cmdFindThird1.Enabled = False
                Me.cmdFindThird2.Enabled = False

            Else

                Me.txtThirdParty1.Enabled = True
                Me.txtThirdParty2.Enabled = True
                Me.cmdFindThird1.Enabled = True
                Me.cmdFindThird2.Enabled = True
                Me.txtThirdParty1.Focus()

            End If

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

        Private Sub txtThirdParty1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtThirdParty1.Leave
            Dim dsclient As DataSet
            mobjThridParty = New ThirdParties.clsThirdParties

            If Len(Me.txtThirdParty1.Text) > 0 Then
                mobjThridParty.UdlFileName = gstrBackOfficeUDLName

                'mobjThridParty.ThirdPartyTypeID = 0
                mobjThridParty.DocumentNumber = Me.txtThirdParty1.Text
                mobjThridParty.FirstName = "%"
                mobjThridParty.LastName = "%"
                mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID

                dsclient = mobjThridParty.List()

                If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                    MsgBox("No existe el tercero")
                    Dim oo As Object
                    Dim ii As System.EventArgs
                    cmdFindThird1_Click(oo, ii)

                Else
                    Me.lblThird1.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                                dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))

                End If
            End If

            dsclient = Nothing
            mobjThridParty = Nothing
        End Sub

        Private Sub cmdFindThird1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindThird1.Click

            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc
            objfrmSearchT.objThirdParty = mobjThridParty
            objfrmSearchT.ThirdPartyTypeID = 0
            objfrmSearchT.ShowDialog()

            Me.txtThirdParty1.Text = mobjThridParty.DocumentNumber
            Me.lblThird1.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)

            mobjThridParty = Nothing
            objfrmSearchT = Nothing

        End Sub

        Private Sub txtThirdParty2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtThirdParty2.Leave

            Dim dsclient As DataSet
            mobjThridParty = New ThirdParties.clsThirdParties
            mobjThridParty.UdlFileName = gstrBackOfficeUDLName

            'mobjThridParty.ThirdPartyTypeID = 0
            mobjThridParty.DocumentNumber = Me.txtThirdParty2.Text
            mobjThridParty.FirstName = "%"
            mobjThridParty.LastName = "%"
            mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID

            dsclient = mobjThridParty.List()

            If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                MsgBox("No existe el tercero")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindThird2_Click(oo, ii)

            Else

                Me.lblThird2.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))


            End If

            dsclient = Nothing
            mobjThridParty = Nothing


        End Sub

        Private Sub cmdFindThird2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindThird2.Click

            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc

            objfrmSearchT.objThirdParty = mobjThridParty

            objfrmSearchT.ThirdPartyTypeID = 0

            objfrmSearchT.ShowDialog()

            Me.txtThirdParty2.Text = mobjThridParty.DocumentNumber
            Me.lblThird2.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)

            mobjThridParty = Nothing
            objfrmSearchT = Nothing

        End Sub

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

        Private Sub optMonth_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optMonth.CheckedChanged

            If Me.optMonth.Checked Then
                Me.chkAgrupa.Checked = False
                Me.chkAgrupa.Enabled = False
            Else
                Me.chkAgrupa.Enabled = True

            End If


        End Sub

        Private Sub txtThirdParty2_TextChanged(sender As Object, e As EventArgs) Handles txtThirdParty2.TextChanged

        End Sub

        Private Sub txtThirdParty1_TextChanged(sender As Object, e As EventArgs) Handles txtThirdParty1.TextChanged

        End Sub
    End Class

End Namespace






