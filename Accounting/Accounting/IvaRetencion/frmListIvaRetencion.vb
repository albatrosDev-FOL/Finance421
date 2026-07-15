Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Accounting

    Public Class frmListIvaRetencion
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Private frmPrim As frmMain
        Private objParameters As Collection
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private objAccount As Accounts.clsAccounts
        Friend WithEvents chkNIIF As System.Windows.Forms.CheckBox
        Friend WithEvents chkMes13 As System.Windows.Forms.CheckBox
        Friend WithEvents grpComprobantes As System.Windows.Forms.GroupBox
        Private objAccount1 As Accounts.clsAccounts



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
        Friend WithEvents cboCaracteristica As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents rbtDetallado As System.Windows.Forms.RadioButton
        Friend WithEvents rbtConsolidado As System.Windows.Forms.RadioButton
        Friend WithEvents rbtAnual As System.Windows.Forms.RadioButton
        Friend WithEvents rbtBimensual As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmListIvaRetencion))
            Me.grbOrder = New System.Windows.Forms.GroupBox()
            Me.cboCaracteristica = New System.Windows.Forms.ComboBox()
            Me.grbPeriod = New System.Windows.Forms.GroupBox()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.lblFinal = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grbCompany = New System.Windows.Forms.GroupBox()
            Me.cboCompany = New System.Windows.Forms.ComboBox()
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
            Me.grbRangeThird = New System.Windows.Forms.GroupBox()
            Me.lblThird2 = New IntegraMenuUserC.uscLabel()
            Me.lblThird1 = New IntegraMenuUserC.uscLabel()
            Me.chkAllThird = New System.Windows.Forms.CheckBox()
            Me.cmdFindThird2 = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtThirdParty2 = New System.Windows.Forms.TextBox()
            Me.cmdFindThird1 = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtThirdParty1 = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.rbtDetallado = New System.Windows.Forms.RadioButton()
            Me.rbtConsolidado = New System.Windows.Forms.RadioButton()
            Me.rbtAnual = New System.Windows.Forms.RadioButton()
            Me.rbtBimensual = New System.Windows.Forms.RadioButton()
            Me.chkNIIF = New System.Windows.Forms.CheckBox()
            Me.chkMes13 = New System.Windows.Forms.CheckBox()
            Me.grpComprobantes = New System.Windows.Forms.GroupBox()
            Me.grbOrder.SuspendLayout()
            Me.grbPeriod.SuspendLayout()
            Me.grbCompany.SuspendLayout()
            Me.grbRangeAccounts.SuspendLayout()
            Me.grbRangeThird.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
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
            Me.grbOrder.Controls.Add(Me.cboCaracteristica)
            Me.grbOrder.Location = New System.Drawing.Point(5, 280)
            Me.grbOrder.Name = "grbOrder"
            Me.grbOrder.Size = New System.Drawing.Size(288, 62)
            Me.grbOrder.TabIndex = 3
            Me.grbOrder.TabStop = False
            Me.grbOrder.Text = "Imprimir cuentas de"
            '
            'cboCaracteristica
            '
            Me.cboCaracteristica.Location = New System.Drawing.Point(12, 23)
            Me.cboCaracteristica.Name = "cboCaracteristica"
            Me.cboCaracteristica.Size = New System.Drawing.Size(251, 21)
            Me.cboCaracteristica.TabIndex = 3
            '
            'grbPeriod
            '
            Me.grbPeriod.Controls.Add(Me.lblInitial)
            Me.grbPeriod.Controls.Add(Me.lblFinal)
            Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
            Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
            Me.grbPeriod.Location = New System.Drawing.Point(5, 194)
            Me.grbPeriod.Name = "grbPeriod"
            Me.grbPeriod.Size = New System.Drawing.Size(288, 80)
            Me.grbPeriod.TabIndex = 1
            Me.grbPeriod.TabStop = False
            Me.grbPeriod.Text = "Período"
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(13, 19)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(61, 21)
            Me.lblInitial.TabIndex = 4
            Me.lblInitial.Text = "Desde"
            '
            'lblFinal
            '
            Me.lblFinal.Location = New System.Drawing.Point(13, 43)
            Me.lblFinal.Name = "lblFinal"
            Me.lblFinal.Size = New System.Drawing.Size(48, 21)
            Me.lblFinal.TabIndex = 3
            Me.lblFinal.Text = "Hasta"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(80, 43)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpFinalDate.TabIndex = 1
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(80, 19)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpInitialDate.TabIndex = 0
            '
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(504, 501)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(62, 25)
            Me.cmdAccept.TabIndex = 7
            Me.cmdAccept.Text = "Aceptar"
            '
            'grbCompany
            '
            Me.grbCompany.Controls.Add(Me.cboCompany)
            Me.grbCompany.Location = New System.Drawing.Point(5, 348)
            Me.grbCompany.Name = "grbCompany"
            Me.grbCompany.Size = New System.Drawing.Size(288, 69)
            Me.grbCompany.TabIndex = 5
            Me.grbCompany.TabStop = False
            Me.grbCompany.Text = "Compañía Contable"
            '
            'cboCompany
            '
            Me.cboCompany.Location = New System.Drawing.Point(12, 25)
            Me.cboCompany.Name = "cboCompany"
            Me.cboCompany.Size = New System.Drawing.Size(255, 21)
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
            Me.grbRangeAccounts.Location = New System.Drawing.Point(5, 57)
            Me.grbRangeAccounts.Name = "grbRangeAccounts"
            Me.grbRangeAccounts.Size = New System.Drawing.Size(561, 131)
            Me.grbRangeAccounts.TabIndex = 0
            Me.grbRangeAccounts.TabStop = False
            Me.grbRangeAccounts.Text = "Cuentas"
            '
            'lblAccountName2
            '
            Me.lblAccountName2.AutoSize = True
            Me.lblAccountName2.Location = New System.Drawing.Point(40, 110)
            Me.lblAccountName2.Name = "lblAccountName2"
            Me.lblAccountName2.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName2.TabIndex = 21
            '
            'lblAccountName1
            '
            Me.lblAccountName1.AutoSize = True
            Me.lblAccountName1.Location = New System.Drawing.Point(40, 53)
            Me.lblAccountName1.Name = "lblAccountName1"
            Me.lblAccountName1.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName1.TabIndex = 20
            '
            'chkAllAccount
            '
            Me.chkAllAccount.Checked = True
            Me.chkAllAccount.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllAccount.Location = New System.Drawing.Point(359, 22)
            Me.chkAllAccount.Name = "chkAllAccount"
            Me.chkAllAccount.Size = New System.Drawing.Size(104, 22)
            Me.chkAllAccount.TabIndex = 19
            Me.chkAllAccount.Text = "Todas"
            '
            'cmdFindAccount2
            '
            Me.cmdFindAccount2.Enabled = False
            Me.cmdFindAccount2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount2.Location = New System.Drawing.Point(290, 78)
            Me.cmdFindAccount2.Name = "cmdFindAccount2"
            Me.cmdFindAccount2.Size = New System.Drawing.Size(24, 21)
            Me.cmdFindAccount2.TabIndex = 18
            Me.cmdFindAccount2.Text = "..."
            '
            'txtAuxiliar2
            '
            Me.txtAuxiliar2.Enabled = False
            Me.txtAuxiliar2.Location = New System.Drawing.Point(160, 79)
            Me.txtAuxiliar2.Name = "txtAuxiliar2"
            Me.txtAuxiliar2.Size = New System.Drawing.Size(128, 20)
            Me.txtAuxiliar2.TabIndex = 17
            '
            'txtSub2
            '
            Me.txtSub2.Enabled = False
            Me.txtSub2.Location = New System.Drawing.Point(136, 79)
            Me.txtSub2.Name = "txtSub2"
            Me.txtSub2.Size = New System.Drawing.Size(24, 20)
            Me.txtSub2.TabIndex = 16
            '
            'txtGreater2
            '
            Me.txtGreater2.Enabled = False
            Me.txtGreater2.Location = New System.Drawing.Point(112, 79)
            Me.txtGreater2.Name = "txtGreater2"
            Me.txtGreater2.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater2.TabIndex = 15
            '
            'txtGoup2
            '
            Me.txtGoup2.Enabled = False
            Me.txtGoup2.Location = New System.Drawing.Point(96, 79)
            Me.txtGoup2.Name = "txtGoup2"
            Me.txtGoup2.Size = New System.Drawing.Size(16, 20)
            Me.txtGoup2.TabIndex = 14
            '
            'txtClass2
            '
            Me.txtClass2.Enabled = False
            Me.txtClass2.Location = New System.Drawing.Point(80, 79)
            Me.txtClass2.Name = "txtClass2"
            Me.txtClass2.Size = New System.Drawing.Size(16, 20)
            Me.txtClass2.TabIndex = 13
            '
            'cmdFindAccount1
            '
            Me.cmdFindAccount1.Enabled = False
            Me.cmdFindAccount1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount1.Location = New System.Drawing.Point(290, 25)
            Me.cmdFindAccount1.Name = "cmdFindAccount1"
            Me.cmdFindAccount1.Size = New System.Drawing.Size(24, 21)
            Me.cmdFindAccount1.TabIndex = 12
            Me.cmdFindAccount1.Text = "..."
            '
            'txtAuxiliar1
            '
            Me.txtAuxiliar1.Enabled = False
            Me.txtAuxiliar1.Location = New System.Drawing.Point(160, 25)
            Me.txtAuxiliar1.Name = "txtAuxiliar1"
            Me.txtAuxiliar1.Size = New System.Drawing.Size(128, 20)
            Me.txtAuxiliar1.TabIndex = 11
            '
            'txtSub1
            '
            Me.txtSub1.Enabled = False
            Me.txtSub1.Location = New System.Drawing.Point(136, 25)
            Me.txtSub1.Name = "txtSub1"
            Me.txtSub1.Size = New System.Drawing.Size(24, 20)
            Me.txtSub1.TabIndex = 10
            '
            'txtGreater1
            '
            Me.txtGreater1.Enabled = False
            Me.txtGreater1.Location = New System.Drawing.Point(112, 25)
            Me.txtGreater1.Name = "txtGreater1"
            Me.txtGreater1.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater1.TabIndex = 9
            '
            'txtGoup1
            '
            Me.txtGoup1.Enabled = False
            Me.txtGoup1.Location = New System.Drawing.Point(96, 25)
            Me.txtGoup1.Name = "txtGoup1"
            Me.txtGoup1.Size = New System.Drawing.Size(16, 20)
            Me.txtGoup1.TabIndex = 8
            '
            'txtClass1
            '
            Me.txtClass1.Enabled = False
            Me.txtClass1.Location = New System.Drawing.Point(80, 25)
            Me.txtClass1.Name = "txtClass1"
            Me.txtClass1.Size = New System.Drawing.Size(16, 20)
            Me.txtClass1.TabIndex = 7
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(13, 82)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(64, 21)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Hasta"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(13, 26)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(64, 21)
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
            Me.grbRangeThird.Location = New System.Drawing.Point(296, 194)
            Me.grbRangeThird.Name = "grbRangeThird"
            Me.grbRangeThird.Size = New System.Drawing.Size(270, 150)
            Me.grbRangeThird.TabIndex = 2
            Me.grbRangeThird.TabStop = False
            Me.grbRangeThird.Text = "Terceros"
            '
            'lblThird2
            '
            Me.lblThird2.AutoSize = True
            Me.lblThird2.Location = New System.Drawing.Point(16, 97)
            Me.lblThird2.Name = "lblThird2"
            Me.lblThird2.Size = New System.Drawing.Size(0, 13)
            Me.lblThird2.TabIndex = 17
            '
            'lblThird1
            '
            Me.lblThird1.AutoSize = True
            Me.lblThird1.Location = New System.Drawing.Point(16, 45)
            Me.lblThird1.Name = "lblThird1"
            Me.lblThird1.Size = New System.Drawing.Size(0, 13)
            Me.lblThird1.TabIndex = 16
            '
            'chkAllThird
            '
            Me.chkAllThird.Checked = True
            Me.chkAllThird.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllThird.Location = New System.Drawing.Point(19, 116)
            Me.chkAllThird.Name = "chkAllThird"
            Me.chkAllThird.Size = New System.Drawing.Size(56, 15)
            Me.chkAllThird.TabIndex = 15
            Me.chkAllThird.Text = "Todos"
            '
            'cmdFindThird2
            '
            Me.cmdFindThird2.Enabled = False
            Me.cmdFindThird2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird2.Location = New System.Drawing.Point(178, 73)
            Me.cmdFindThird2.Name = "cmdFindThird2"
            Me.cmdFindThird2.Size = New System.Drawing.Size(24, 21)
            Me.cmdFindThird2.TabIndex = 14
            Me.cmdFindThird2.Text = "..."
            '
            'txtThirdParty2
            '
            Me.txtThirdParty2.Enabled = False
            Me.txtThirdParty2.Location = New System.Drawing.Point(72, 73)
            Me.txtThirdParty2.Name = "txtThirdParty2"
            Me.txtThirdParty2.Size = New System.Drawing.Size(100, 20)
            Me.txtThirdParty2.TabIndex = 13
            '
            'cmdFindThird1
            '
            Me.cmdFindThird1.Enabled = False
            Me.cmdFindThird1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird1.Location = New System.Drawing.Point(178, 19)
            Me.cmdFindThird1.Name = "cmdFindThird1"
            Me.cmdFindThird1.Size = New System.Drawing.Size(24, 21)
            Me.cmdFindThird1.TabIndex = 12
            Me.cmdFindThird1.Text = "..."
            '
            'txtThirdParty1
            '
            Me.txtThirdParty1.Enabled = False
            Me.txtThirdParty1.Location = New System.Drawing.Point(72, 19)
            Me.txtThirdParty1.Name = "txtThirdParty1"
            Me.txtThirdParty1.Size = New System.Drawing.Size(100, 20)
            Me.txtThirdParty1.TabIndex = 11
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(16, 23)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(40, 21)
            Me.Label3.TabIndex = 5
            Me.Label3.Text = "Desde"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(16, 72)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(48, 21)
            Me.Label4.TabIndex = 5
            Me.Label4.Text = "Hasta"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.rbtDetallado)
            Me.GroupBox1.Controls.Add(Me.rbtConsolidado)
            Me.GroupBox1.Controls.Add(Me.rbtAnual)
            Me.GroupBox1.Controls.Add(Me.rbtBimensual)
            Me.GroupBox1.Location = New System.Drawing.Point(296, 347)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(270, 70)
            Me.GroupBox1.TabIndex = 4
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Presentación"
            '
            'rbtDetallado
            '
            Me.rbtDetallado.Checked = True
            Me.rbtDetallado.Location = New System.Drawing.Point(19, 16)
            Me.rbtDetallado.Name = "rbtDetallado"
            Me.rbtDetallado.Size = New System.Drawing.Size(104, 22)
            Me.rbtDetallado.TabIndex = 16
            Me.rbtDetallado.TabStop = True
            Me.rbtDetallado.Text = "Detallado"
            '
            'rbtConsolidado
            '
            Me.rbtConsolidado.Location = New System.Drawing.Point(147, 46)
            Me.rbtConsolidado.Name = "rbtConsolidado"
            Me.rbtConsolidado.Size = New System.Drawing.Size(104, 22)
            Me.rbtConsolidado.TabIndex = 15
            Me.rbtConsolidado.Text = "Consolidado"
            '
            'rbtAnual
            '
            Me.rbtAnual.Location = New System.Drawing.Point(147, 18)
            Me.rbtAnual.Name = "rbtAnual"
            Me.rbtAnual.Size = New System.Drawing.Size(104, 22)
            Me.rbtAnual.TabIndex = 14
            Me.rbtAnual.Text = "Anual"
            '
            'rbtBimensual
            '
            Me.rbtBimensual.Location = New System.Drawing.Point(19, 44)
            Me.rbtBimensual.Name = "rbtBimensual"
            Me.rbtBimensual.Size = New System.Drawing.Size(104, 22)
            Me.rbtBimensual.TabIndex = 13
            Me.rbtBimensual.Text = "Bimensual"
            '
            'chkNIIF
            '
            Me.chkNIIF.Location = New System.Drawing.Point(16, 44)
            Me.chkNIIF.Name = "chkNIIF"
            Me.chkNIIF.Size = New System.Drawing.Size(510, 22)
            Me.chkNIIF.TabIndex = 17
            Me.chkNIIF.Text = "Incluir Comprobante de NIIF"
            '
            'chkMes13
            '
            Me.chkMes13.Location = New System.Drawing.Point(16, 19)
            Me.chkMes13.Name = "chkMes13"
            Me.chkMes13.Size = New System.Drawing.Size(526, 22)
            Me.chkMes13.TabIndex = 18
            Me.chkMes13.Text = "Excluir Ultimo Comprobante de Cancelación"
            '
            'grpComprobantes
            '
            Me.grpComprobantes.Controls.Add(Me.chkMes13)
            Me.grpComprobantes.Controls.Add(Me.chkNIIF)
            Me.grpComprobantes.Location = New System.Drawing.Point(5, 423)
            Me.grpComprobantes.Name = "grpComprobantes"
            Me.grpComprobantes.Size = New System.Drawing.Size(561, 72)
            Me.grpComprobantes.TabIndex = 6
            Me.grpComprobantes.TabStop = False
            Me.grpComprobantes.Text = "Comprobantes"
            '
            'frmListIvaRetencion
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.grpComprobantes)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.grbRangeThird)
            Me.Controls.Add(Me.grbRangeAccounts)
            Me.Controls.Add(Me.grbCompany)
            Me.Controls.Add(Me.cmdAccept)
            Me.Controls.Add(Me.grbPeriod)
            Me.Controls.Add(Me.grbOrder)
            Me.Name = "frmListIvaRetencion"
            Me.Size = New System.Drawing.Size(585, 531)
            Me.Controls.SetChildIndex(Me.grbOrder, 0)
            Me.Controls.SetChildIndex(Me.grbPeriod, 0)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.grbCompany, 0)
            Me.Controls.SetChildIndex(Me.grbRangeAccounts, 0)
            Me.Controls.SetChildIndex(Me.grbRangeThird, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.grpComprobantes, 0)
            Me.grbOrder.ResumeLayout(False)
            Me.grbPeriod.ResumeLayout(False)
            Me.grbCompany.ResumeLayout(False)
            Me.grbRangeAccounts.ResumeLayout(False)
            Me.grbRangeAccounts.PerformLayout()
            Me.grbRangeThird.ResumeLayout(False)
            Me.grbRangeThird.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.grpComprobantes.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmListIvaRetencion_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            Dim dsCompany As New DataSet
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

            '''''
            Dim objBasicTable As New BasicTables.clsBasicTable
            Dim dsAccountCharacteristics As New DataSet
            Dim objRow As DataRow

            Try
                objBasicTable.UdlFileName = gstrBackOfficeUDLName
                objBasicTable.TableName = "AccountCharacteristics"
                objBasicTable.Name = ""

                dsAccountCharacteristics = objBasicTable.List

                objRow = dsAccountCharacteristics.Tables(0).NewRow
                objRow("ID") = "0"
                objRow("Name") = "NINGUNA"
                dsAccountCharacteristics.Tables(0).Rows.Add(objRow)

                Me.cboCaracteristica.DataSource = Nothing
                Me.cboCaracteristica.Items.Clear()
                Me.cboCaracteristica.DataSource = dsAccountCharacteristics.Tables(0)
                Me.cboCaracteristica.DisplayMember = "Name"
                Me.cboCaracteristica.ValueMember = "ID"

                Me.cboCaracteristica.SelectedValue = 0
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBasicTable = Nothing
            End Try

            ''''''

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

                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                'compañia
                Dim mintCompany As Integer
                mintCompany = Me.cboCompany.SelectedValue

                objDatabase.SPName = "sp_IvaRetention"

                Dim intOption As Integer    'NO seleccion de cuentas y terceros
                If Me.chkAllAccount.Checked And Me.chkAllThird.Checked Then
                    intOption = 1
                End If

                'todas las cuentas y rango de terceros
                If Me.chkAllAccount.Checked And Not Me.chkAllThird.Checked Then
                    intOption = 3
                End If

                ' todos los terceros y rango de cuentas
                If Me.chkAllThird.Checked And Not Me.chkAllAccount.Checked Then
                    intOption = 2
                End If

                ' ambos rangos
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

                Dim strInforme As String
                Dim strNomInforme As String
                Dim reportTypeId As Integer

                strInforme = Me.cboCaracteristica.Text

                If Me.rbtDetallado.Checked Then
                    strNomInforme = "rptIvaRetencion.rpt"
                    reportTypeId = 0
                End If
                If Me.rbtConsolidado.Checked Then
                    strNomInforme = "rptIvaRetencion.rpt"
                    reportTypeId = 1
                End If
                If Me.rbtBimensual.Checked Then
                    strNomInforme = "rptIvaRetencionBimensual.rpt"
                    reportTypeId = 2
                End If
                If Me.rbtAnual.Checked Then
                    strNomInforme = "rptIvaRetencionAnual.rpt"
                    reportTypeId = 3
                End If


                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@intCompanyID", DbType.Int32, mintCompany, ParameterDirection.Input)
                AddParameter("@strCompanyName", DbType.String, Me.cboCompany.Text, ParameterDirection.Input)
                AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
                AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
                AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intOption", DbType.Int32, intOption, ParameterDirection.Input)
                AddParameter("@strThird1", DbType.String, Me.txtThirdParty1.Text, ParameterDirection.Input)
                AddParameter("@strThird2", DbType.String, Me.txtThirdParty2.Text, ParameterDirection.Input)
                AddParameter("@strAccount1", DbType.String, strAcc1, ParameterDirection.Input)
                AddParameter("@strAccount2", DbType.String, strAcc2, ParameterDirection.Input)
                AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@intCaracteristica", DbType.Int32, Me.cboCaracteristica.SelectedValue, ParameterDirection.Input)
                AddParameter("@blnMes13", DbType.Boolean, Me.chkMes13.Checked, ParameterDirection.Input)
                AddParameter("@blnNIIF", DbType.Boolean, Me.chkNIIF.Checked, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsRetention As DataSet
                    dsRetention = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load(
              Directory.GetCurrentDirectory().ToString() & "\Reports\Accounting\" & strNomInforme)

                    rptReport.SetParameterValue("informe", strInforme)
                    rptReport.SetParameterValue("reportType", reportTypeId)
                    rptReport.SetParameterValue("ExcUCompCan", chkMes13.Checked)
                    rptReport.SetParameterValue("IncCompNiif", chkNIIF.Checked)

                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsRetention.Tables(0))

                    Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                    objfrmReportView = New frmReportView
                    objfrmReportView.Tittle = Me.Tittle
                    objfrmReportView.Source = rptReport

                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                    dsRetention = Nothing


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
                mobjThridParty.FirstName, mobjThridParty.LastName)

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

            objAccount1 = New Accounts.clsAccounts
            Dim objfrmSearchA As frmAccountsSearchc

            objfrmSearchA = New frmAccountsSearchc
            objfrmSearchA.objAccount = objAccount1
            objfrmSearchA.MostrarTodas = frmAccountsSearchc.MostrarCuentasEnum.Todas
            objfrmSearchA.ShowDialog()

            RemoveHandler txtGreater2.Leave, AddressOf txtGreater2_Leave
            RemoveHandler txtSub2.Leave, AddressOf txtSub2_Leave
            RemoveHandler txtAuxiliar2.Leave, AddressOf txtAuxiliar2_Leave

            Me.txtClass2.Text = objAccount1.AccountClass
            Me.txtGoup2.Text = objAccount1.AccountGroup
            Me.txtGreater2.Text = objAccount1.AccountGreater
            Me.txtSub2.Text = objAccount1.SubAccount
            Me.txtAuxiliar2.Text = objAccount1.AuxiliarAccount
            Me.lblAccountName2.Text = objAccount1.Name

            AddHandler txtGreater2.Leave, AddressOf txtGreater2_Leave
            AddHandler txtSub2.Leave, AddressOf txtSub2_Leave
            AddHandler txtAuxiliar2.Leave, AddressOf txtAuxiliar2_Leave

            objAccount1 = Nothing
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

        'Private Sub rbtBimensual_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtBimensual.CheckedChanged
        '    Me.rbtConsolidado.Checked = False
        '    Me.rbtAnual.Checked = False
        '    'Me.rbtBimensual.Checked = False
        '    Me.rbtDetallado.Checked = False

        'End Sub

        'Private Sub rbtDetallado_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtDetallado.CheckedChanged
        '    Me.rbtConsolidado.Checked = False
        '    Me.rbtAnual.Checked = False
        '    Me.rbtBimensual.Checked = False
        '    'Me.rbtDetallado.Checked = False

        'End Sub

        'Private Sub rbtAnual_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtAnual.CheckedChanged
        '    Me.rbtConsolidado.Checked = False
        '    'Me.rbtAnual.Checked = False
        '    Me.rbtBimensual.Checked = False
        '    Me.rbtDetallado.Checked = False

        'End Sub

        'Private Sub rbtConsolidado_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtConsolidado.CheckedChanged
        '    Me.rbtConsolidado.Checked = False
        '    Me.rbtAnual.Checked = False
        '    'Me.rbtBimensual.Checked = False
        '    Me.rbtDetallado.Checked = False

        'End Sub


        Private Sub grbRangeThird_Enter(sender As System.Object, e As System.EventArgs) Handles grbRangeThird.Enter

        End Sub
    End Class

End Namespace