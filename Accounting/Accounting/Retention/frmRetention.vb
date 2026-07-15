Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports System.IO

Namespace Accounting
    Public Class frmRetention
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
        Friend WithEvents chkBimestral As System.Windows.Forms.CheckBox
        Friend WithEvents txtNota As System.Windows.Forms.TextBox
        Friend WithEvents lblNota As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents dtExpedicion As System.Windows.Forms.DateTimePicker
        Friend WithEvents chkFirmado As System.Windows.Forms.CheckBox
        Friend WithEvents optRenta As System.Windows.Forms.RadioButton
        Friend WithEvents optIva As System.Windows.Forms.RadioButton
        Friend WithEvents optOtro As System.Windows.Forms.RadioButton
        Friend WithEvents groCosto As System.Windows.Forms.GroupBox
        Friend WithEvents cmdFindAccount3 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAuxiliar3 As System.Windows.Forms.TextBox
        Friend WithEvents txtSub3 As System.Windows.Forms.TextBox
        Friend WithEvents txtGreater3 As System.Windows.Forms.TextBox
        Friend WithEvents txtGoup3 As System.Windows.Forms.TextBox
        Friend WithEvents txtClass3 As System.Windows.Forms.TextBox
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents cmdFindAccount4 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAuxiliar4 As System.Windows.Forms.TextBox
        Friend WithEvents txtSub4 As System.Windows.Forms.TextBox
        Friend WithEvents txtGreater4 As System.Windows.Forms.TextBox
        Friend WithEvents txtGoup4 As System.Windows.Forms.TextBox
        Friend WithEvents txtClass4 As System.Windows.Forms.TextBox
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents optICA As System.Windows.Forms.RadioButton
        Friend WithEvents lbl3 As System.Windows.Forms.Label
        Friend WithEvents lbl4 As System.Windows.Forms.Label
        Friend WithEvents chkAnual As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRetention))
            Me.grbOrder = New System.Windows.Forms.GroupBox()
            Me.chkAnual = New System.Windows.Forms.CheckBox()
            Me.optICA = New System.Windows.Forms.RadioButton()
            Me.optOtro = New System.Windows.Forms.RadioButton()
            Me.optIva = New System.Windows.Forms.RadioButton()
            Me.optRenta = New System.Windows.Forms.RadioButton()
            Me.chkBimestral = New System.Windows.Forms.CheckBox()
            Me.cboCaracteristica = New System.Windows.Forms.ComboBox()
            Me.grbPeriod = New System.Windows.Forms.GroupBox()
            Me.dtExpedicion = New System.Windows.Forms.DateTimePicker()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.lblFinal = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbCompany = New System.Windows.Forms.GroupBox()
            Me.chkFirmado = New System.Windows.Forms.CheckBox()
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
            Me.lblThird2 = New IntegraMenuUserC.uscLabel()
            Me.lblThird1 = New IntegraMenuUserC.uscLabel()
            Me.chkAllThird = New System.Windows.Forms.CheckBox()
            Me.cmdFindThird2 = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtThirdParty2 = New System.Windows.Forms.TextBox()
            Me.cmdFindThird1 = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtThirdParty1 = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtNota = New System.Windows.Forms.TextBox()
            Me.lblNota = New IntegraMenuUserC.uscLabel()
            Me.groCosto = New System.Windows.Forms.GroupBox()
            Me.lbl4 = New IntegraMenuUserC.uscLabel()
            Me.lbl3 = New IntegraMenuUserC.uscLabel()
            Me.cmdFindAccount4 = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtAuxiliar4 = New System.Windows.Forms.TextBox()
            Me.txtSub4 = New System.Windows.Forms.TextBox()
            Me.txtGreater4 = New System.Windows.Forms.TextBox()
            Me.txtGoup4 = New System.Windows.Forms.TextBox()
            Me.txtClass4 = New System.Windows.Forms.TextBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.cmdFindAccount3 = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtAuxiliar3 = New System.Windows.Forms.TextBox()
            Me.txtSub3 = New System.Windows.Forms.TextBox()
            Me.txtGreater3 = New System.Windows.Forms.TextBox()
            Me.txtGoup3 = New System.Windows.Forms.TextBox()
            Me.txtClass3 = New System.Windows.Forms.TextBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.grbOrder.SuspendLayout()
            Me.grbPeriod.SuspendLayout()
            Me.grbCompany.SuspendLayout()
            Me.grbRangeAccounts.SuspendLayout()
            Me.grbRangeThird.SuspendLayout()
            Me.groCosto.SuspendLayout()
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
            Me.grbOrder.Controls.Add(Me.chkAnual)
            Me.grbOrder.Controls.Add(Me.optICA)
            Me.grbOrder.Controls.Add(Me.optOtro)
            Me.grbOrder.Controls.Add(Me.optIva)
            Me.grbOrder.Controls.Add(Me.optRenta)
            Me.grbOrder.Controls.Add(Me.chkBimestral)
            Me.grbOrder.Controls.Add(Me.cboCaracteristica)
            Me.grbOrder.Location = New System.Drawing.Point(4, 385)
            Me.grbOrder.Name = "grbOrder"
            Me.grbOrder.Size = New System.Drawing.Size(224, 157)
            Me.grbOrder.TabIndex = 4
            Me.grbOrder.TabStop = False
            Me.grbOrder.Text = "Certificados de Retención en la Fuente"
            '
            'chkAnual
            '
            Me.chkAnual.Enabled = False
            Me.chkAnual.Location = New System.Drawing.Point(8, 119)
            Me.chkAnual.Name = "chkAnual"
            Me.chkAnual.Size = New System.Drawing.Size(56, 16)
            Me.chkAnual.TabIndex = 7
            Me.chkAnual.Text = "Anual"
            '
            'optICA
            '
            Me.optICA.Location = New System.Drawing.Point(8, 81)
            Me.optICA.Name = "optICA"
            Me.optICA.Size = New System.Drawing.Size(56, 24)
            Me.optICA.TabIndex = 6
            Me.optICA.Text = "ICA"
            '
            'optOtro
            '
            Me.optOtro.Location = New System.Drawing.Point(120, 81)
            Me.optOtro.Name = "optOtro"
            Me.optOtro.Size = New System.Drawing.Size(56, 24)
            Me.optOtro.TabIndex = 5
            Me.optOtro.Text = "Otros"
            '
            'optIva
            '
            Me.optIva.Location = New System.Drawing.Point(121, 51)
            Me.optIva.Name = "optIva"
            Me.optIva.Size = New System.Drawing.Size(96, 24)
            Me.optIva.TabIndex = 4
            Me.optIva.Text = "A título de IVA"
            '
            'optRenta
            '
            Me.optRenta.Checked = True
            Me.optRenta.Location = New System.Drawing.Point(8, 51)
            Me.optRenta.Name = "optRenta"
            Me.optRenta.Size = New System.Drawing.Size(104, 24)
            Me.optRenta.TabIndex = 3
            Me.optRenta.TabStop = True
            Me.optRenta.Text = "A título de renta"
            '
            'chkBimestral
            '
            Me.chkBimestral.Checked = True
            Me.chkBimestral.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkBimestral.Enabled = False
            Me.chkBimestral.Location = New System.Drawing.Point(121, 115)
            Me.chkBimestral.Name = "chkBimestral"
            Me.chkBimestral.Size = New System.Drawing.Size(72, 24)
            Me.chkBimestral.TabIndex = 2
            Me.chkBimestral.Text = "Bimestral"
            '
            'cboCaracteristica
            '
            Me.cboCaracteristica.Location = New System.Drawing.Point(8, 24)
            Me.cboCaracteristica.Name = "cboCaracteristica"
            Me.cboCaracteristica.Size = New System.Drawing.Size(200, 21)
            Me.cboCaracteristica.TabIndex = 1
            '
            'grbPeriod
            '
            Me.grbPeriod.Controls.Add(Me.dtExpedicion)
            Me.grbPeriod.Controls.Add(Me.Label5)
            Me.grbPeriod.Controls.Add(Me.lblInitial)
            Me.grbPeriod.Controls.Add(Me.lblFinal)
            Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
            Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
            Me.grbPeriod.Location = New System.Drawing.Point(4, 283)
            Me.grbPeriod.Name = "grbPeriod"
            Me.grbPeriod.Size = New System.Drawing.Size(224, 96)
            Me.grbPeriod.TabIndex = 2
            Me.grbPeriod.TabStop = False
            Me.grbPeriod.Text = "Período"
            '
            'dtExpedicion
            '
            Me.dtExpedicion.CustomFormat = "dd/MM/yyyy"
            Me.dtExpedicion.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtExpedicion.Location = New System.Drawing.Point(104, 70)
            Me.dtExpedicion.Name = "dtExpedicion"
            Me.dtExpedicion.Size = New System.Drawing.Size(104, 20)
            Me.dtExpedicion.TabIndex = 6
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(16, 73)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(82, 15)
            Me.Label5.TabIndex = 5
            Me.Label5.Text = "F.Expedición"
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(16, 25)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(40, 23)
            Me.lblInitial.TabIndex = 4
            Me.lblInitial.Text = "Desde"
            '
            'lblFinal
            '
            Me.lblFinal.Location = New System.Drawing.Point(16, 49)
            Me.lblFinal.Name = "lblFinal"
            Me.lblFinal.Size = New System.Drawing.Size(48, 23)
            Me.lblFinal.TabIndex = 3
            Me.lblFinal.Text = "Hasta"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(104, 43)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(104, 20)
            Me.dtpFinalDate.TabIndex = 1
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(104, 16)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(104, 20)
            Me.dtpInitialDate.TabIndex = 0
            '
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(421, 585)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(71, 29)
            Me.cmdAccept.TabIndex = 8
            Me.cmdAccept.Text = "Aceptar"
            '
            'grbCompany
            '
            Me.grbCompany.Controls.Add(Me.chkFirmado)
            Me.grbCompany.Controls.Add(Me.cboCompany)
            Me.grbCompany.Location = New System.Drawing.Point(234, 457)
            Me.grbCompany.Name = "grbCompany"
            Me.grbCompany.Size = New System.Drawing.Size(258, 85)
            Me.grbCompany.TabIndex = 5
            Me.grbCompany.TabStop = False
            Me.grbCompany.Text = "Compañía Contable"
            '
            'chkFirmado
            '
            Me.chkFirmado.Location = New System.Drawing.Point(66, 59)
            Me.chkFirmado.Name = "chkFirmado"
            Me.chkFirmado.Size = New System.Drawing.Size(144, 16)
            Me.chkFirmado.TabIndex = 4
            Me.chkFirmado.Text = "Certificado Firmado"
            '
            'cboCompany
            '
            Me.cboCompany.Location = New System.Drawing.Point(19, 24)
            Me.cboCompany.Name = "cboCompany"
            Me.cboCompany.Size = New System.Drawing.Size(232, 21)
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
            Me.grbRangeAccounts.Location = New System.Drawing.Point(4, 59)
            Me.grbRangeAccounts.Name = "grbRangeAccounts"
            Me.grbRangeAccounts.Size = New System.Drawing.Size(488, 127)
            Me.grbRangeAccounts.TabIndex = 0
            Me.grbRangeAccounts.TabStop = False
            Me.grbRangeAccounts.Text = "Cuentas"
            '
            'lblAccountName2
            '
            Me.lblAccountName2.AutoSize = True
            Me.lblAccountName2.Location = New System.Drawing.Point(24, 100)
            Me.lblAccountName2.Name = "lblAccountName2"
            Me.lblAccountName2.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName2.TabIndex = 21
            '
            'lblAccountName1
            '
            Me.lblAccountName1.AutoSize = True
            Me.lblAccountName1.Location = New System.Drawing.Point(24, 51)
            Me.lblAccountName1.Name = "lblAccountName1"
            Me.lblAccountName1.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName1.TabIndex = 20
            '
            'chkAllAccount
            '
            Me.chkAllAccount.Checked = True
            Me.chkAllAccount.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllAccount.Location = New System.Drawing.Point(353, 23)
            Me.chkAllAccount.Name = "chkAllAccount"
            Me.chkAllAccount.Size = New System.Drawing.Size(104, 24)
            Me.chkAllAccount.TabIndex = 19
            Me.chkAllAccount.Text = "Todas"
            '
            'cmdFindAccount2
            '
            Me.cmdFindAccount2.Enabled = False
            Me.cmdFindAccount2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount2.Location = New System.Drawing.Point(299, 69)
            Me.cmdFindAccount2.Name = "cmdFindAccount2"
            Me.cmdFindAccount2.Size = New System.Drawing.Size(24, 23)
            Me.cmdFindAccount2.TabIndex = 18
            Me.cmdFindAccount2.Text = "..."
            '
            'txtAuxiliar2
            '
            Me.txtAuxiliar2.Enabled = False
            Me.txtAuxiliar2.Location = New System.Drawing.Point(169, 71)
            Me.txtAuxiliar2.Name = "txtAuxiliar2"
            Me.txtAuxiliar2.Size = New System.Drawing.Size(128, 20)
            Me.txtAuxiliar2.TabIndex = 17
            '
            'txtSub2
            '
            Me.txtSub2.Enabled = False
            Me.txtSub2.Location = New System.Drawing.Point(145, 71)
            Me.txtSub2.Name = "txtSub2"
            Me.txtSub2.Size = New System.Drawing.Size(24, 20)
            Me.txtSub2.TabIndex = 16
            '
            'txtGreater2
            '
            Me.txtGreater2.Enabled = False
            Me.txtGreater2.Location = New System.Drawing.Point(121, 71)
            Me.txtGreater2.Name = "txtGreater2"
            Me.txtGreater2.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater2.TabIndex = 15
            '
            'txtGoup2
            '
            Me.txtGoup2.Enabled = False
            Me.txtGoup2.Location = New System.Drawing.Point(105, 71)
            Me.txtGoup2.Name = "txtGoup2"
            Me.txtGoup2.Size = New System.Drawing.Size(16, 20)
            Me.txtGoup2.TabIndex = 14
            '
            'txtClass2
            '
            Me.txtClass2.Enabled = False
            Me.txtClass2.Location = New System.Drawing.Point(89, 71)
            Me.txtClass2.Name = "txtClass2"
            Me.txtClass2.Size = New System.Drawing.Size(16, 20)
            Me.txtClass2.TabIndex = 13
            '
            'cmdFindAccount1
            '
            Me.cmdFindAccount1.Enabled = False
            Me.cmdFindAccount1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount1.Location = New System.Drawing.Point(299, 23)
            Me.cmdFindAccount1.Name = "cmdFindAccount1"
            Me.cmdFindAccount1.Size = New System.Drawing.Size(24, 23)
            Me.cmdFindAccount1.TabIndex = 12
            Me.cmdFindAccount1.Text = "..."
            '
            'txtAuxiliar1
            '
            Me.txtAuxiliar1.Enabled = False
            Me.txtAuxiliar1.Location = New System.Drawing.Point(169, 23)
            Me.txtAuxiliar1.Name = "txtAuxiliar1"
            Me.txtAuxiliar1.Size = New System.Drawing.Size(128, 20)
            Me.txtAuxiliar1.TabIndex = 11
            '
            'txtSub1
            '
            Me.txtSub1.Enabled = False
            Me.txtSub1.Location = New System.Drawing.Point(145, 23)
            Me.txtSub1.Name = "txtSub1"
            Me.txtSub1.Size = New System.Drawing.Size(24, 20)
            Me.txtSub1.TabIndex = 10
            '
            'txtGreater1
            '
            Me.txtGreater1.Enabled = False
            Me.txtGreater1.Location = New System.Drawing.Point(121, 23)
            Me.txtGreater1.Name = "txtGreater1"
            Me.txtGreater1.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater1.TabIndex = 9
            '
            'txtGoup1
            '
            Me.txtGoup1.Enabled = False
            Me.txtGoup1.Location = New System.Drawing.Point(105, 23)
            Me.txtGoup1.Name = "txtGoup1"
            Me.txtGoup1.Size = New System.Drawing.Size(16, 20)
            Me.txtGoup1.TabIndex = 8
            '
            'txtClass1
            '
            Me.txtClass1.Enabled = False
            Me.txtClass1.Location = New System.Drawing.Point(89, 23)
            Me.txtClass1.Name = "txtClass1"
            Me.txtClass1.Size = New System.Drawing.Size(16, 20)
            Me.txtClass1.TabIndex = 7
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(16, 71)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(64, 23)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Hasta"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(16, 23)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(64, 23)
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
            Me.grbRangeThird.Location = New System.Drawing.Point(234, 284)
            Me.grbRangeThird.Name = "grbRangeThird"
            Me.grbRangeThird.Size = New System.Drawing.Size(258, 167)
            Me.grbRangeThird.TabIndex = 3
            Me.grbRangeThird.TabStop = False
            Me.grbRangeThird.Text = "Terceros"
            '
            'lblThird2
            '
            Me.lblThird2.AutoSize = True
            Me.lblThird2.Location = New System.Drawing.Point(23, 103)
            Me.lblThird2.Name = "lblThird2"
            Me.lblThird2.Size = New System.Drawing.Size(0, 13)
            Me.lblThird2.TabIndex = 17
            '
            'lblThird1
            '
            Me.lblThird1.AutoSize = True
            Me.lblThird1.Location = New System.Drawing.Point(18, 51)
            Me.lblThird1.Name = "lblThird1"
            Me.lblThird1.Size = New System.Drawing.Size(0, 13)
            Me.lblThird1.TabIndex = 16
            '
            'chkAllThird
            '
            Me.chkAllThird.Checked = True
            Me.chkAllThird.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllThird.Location = New System.Drawing.Point(19, 130)
            Me.chkAllThird.Name = "chkAllThird"
            Me.chkAllThird.Size = New System.Drawing.Size(104, 16)
            Me.chkAllThird.TabIndex = 15
            Me.chkAllThird.Text = "Todos"
            '
            'cmdFindThird2
            '
            Me.cmdFindThird2.Enabled = False
            Me.cmdFindThird2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird2.Location = New System.Drawing.Point(215, 72)
            Me.cmdFindThird2.Name = "cmdFindThird2"
            Me.cmdFindThird2.Size = New System.Drawing.Size(24, 23)
            Me.cmdFindThird2.TabIndex = 14
            Me.cmdFindThird2.Text = "..."
            '
            'txtThirdParty2
            '
            Me.txtThirdParty2.Enabled = False
            Me.txtThirdParty2.Location = New System.Drawing.Point(71, 73)
            Me.txtThirdParty2.Name = "txtThirdParty2"
            Me.txtThirdParty2.Size = New System.Drawing.Size(138, 20)
            Me.txtThirdParty2.TabIndex = 13
            '
            'cmdFindThird1
            '
            Me.cmdFindThird1.Enabled = False
            Me.cmdFindThird1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird1.Location = New System.Drawing.Point(216, 21)
            Me.cmdFindThird1.Name = "cmdFindThird1"
            Me.cmdFindThird1.Size = New System.Drawing.Size(24, 23)
            Me.cmdFindThird1.TabIndex = 12
            Me.cmdFindThird1.Text = "..."
            '
            'txtThirdParty1
            '
            Me.txtThirdParty1.Enabled = False
            Me.txtThirdParty1.Location = New System.Drawing.Point(72, 24)
            Me.txtThirdParty1.Name = "txtThirdParty1"
            Me.txtThirdParty1.Size = New System.Drawing.Size(138, 20)
            Me.txtThirdParty1.TabIndex = 11
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(16, 24)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(40, 23)
            Me.Label3.TabIndex = 5
            Me.Label3.Text = "Desde"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(15, 73)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(48, 23)
            Me.Label4.TabIndex = 5
            Me.Label4.Text = "Hasta"
            '
            'txtNota
            '
            Me.txtNota.Location = New System.Drawing.Point(4, 559)
            Me.txtNota.Name = "txtNota"
            Me.txtNota.Size = New System.Drawing.Size(488, 20)
            Me.txtNota.TabIndex = 7
            Me.txtNota.Text = "Se omite firma autógrafa del certificado de acuerdo a lo dispuesto en el artículo" &
    " 10 del Decreto Reglamentario 836 de 1991"
            Me.txtNota.Visible = False
            '
            'lblNota
            '
            Me.lblNota.Location = New System.Drawing.Point(3, 545)
            Me.lblNota.Name = "lblNota"
            Me.lblNota.Size = New System.Drawing.Size(40, 11)
            Me.lblNota.TabIndex = 6
            Me.lblNota.Text = "Nota"
            Me.lblNota.Visible = False
            '
            'groCosto
            '
            Me.groCosto.Controls.Add(Me.lbl4)
            Me.groCosto.Controls.Add(Me.lbl3)
            Me.groCosto.Controls.Add(Me.cmdFindAccount4)
            Me.groCosto.Controls.Add(Me.txtAuxiliar4)
            Me.groCosto.Controls.Add(Me.txtSub4)
            Me.groCosto.Controls.Add(Me.txtGreater4)
            Me.groCosto.Controls.Add(Me.txtGoup4)
            Me.groCosto.Controls.Add(Me.txtClass4)
            Me.groCosto.Controls.Add(Me.Label7)
            Me.groCosto.Controls.Add(Me.cmdFindAccount3)
            Me.groCosto.Controls.Add(Me.txtAuxiliar3)
            Me.groCosto.Controls.Add(Me.txtSub3)
            Me.groCosto.Controls.Add(Me.txtGreater3)
            Me.groCosto.Controls.Add(Me.txtGoup3)
            Me.groCosto.Controls.Add(Me.txtClass3)
            Me.groCosto.Controls.Add(Me.Label6)
            Me.groCosto.Location = New System.Drawing.Point(4, 192)
            Me.groCosto.Name = "groCosto"
            Me.groCosto.Size = New System.Drawing.Size(488, 85)
            Me.groCosto.TabIndex = 1
            Me.groCosto.TabStop = False
            Me.groCosto.Text = "Cuentas de IVA"
            Me.groCosto.Visible = False
            '
            'lbl4
            '
            Me.lbl4.AutoSize = True
            Me.lbl4.Location = New System.Drawing.Point(267, 61)
            Me.lbl4.Name = "lbl4"
            Me.lbl4.Size = New System.Drawing.Size(0, 13)
            Me.lbl4.TabIndex = 28
            '
            'lbl3
            '
            Me.lbl3.AutoSize = True
            Me.lbl3.Location = New System.Drawing.Point(23, 60)
            Me.lbl3.Name = "lbl3"
            Me.lbl3.Size = New System.Drawing.Size(0, 13)
            Me.lbl3.TabIndex = 27
            '
            'cmdFindAccount4
            '
            Me.cmdFindAccount4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount4.Location = New System.Drawing.Point(446, 25)
            Me.cmdFindAccount4.Name = "cmdFindAccount4"
            Me.cmdFindAccount4.Size = New System.Drawing.Size(24, 23)
            Me.cmdFindAccount4.TabIndex = 26
            Me.cmdFindAccount4.Text = "..."
            '
            'txtAuxiliar4
            '
            Me.txtAuxiliar4.Location = New System.Drawing.Point(384, 27)
            Me.txtAuxiliar4.Name = "txtAuxiliar4"
            Me.txtAuxiliar4.Size = New System.Drawing.Size(56, 20)
            Me.txtAuxiliar4.TabIndex = 25
            '
            'txtSub4
            '
            Me.txtSub4.Location = New System.Drawing.Point(360, 27)
            Me.txtSub4.Name = "txtSub4"
            Me.txtSub4.Size = New System.Drawing.Size(24, 20)
            Me.txtSub4.TabIndex = 24
            '
            'txtGreater4
            '
            Me.txtGreater4.Location = New System.Drawing.Point(336, 27)
            Me.txtGreater4.Name = "txtGreater4"
            Me.txtGreater4.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater4.TabIndex = 23
            '
            'txtGoup4
            '
            Me.txtGoup4.Location = New System.Drawing.Point(320, 27)
            Me.txtGoup4.Name = "txtGoup4"
            Me.txtGoup4.Size = New System.Drawing.Size(16, 20)
            Me.txtGoup4.TabIndex = 22
            '
            'txtClass4
            '
            Me.txtClass4.Location = New System.Drawing.Point(304, 27)
            Me.txtClass4.Name = "txtClass4"
            Me.txtClass4.Size = New System.Drawing.Size(16, 20)
            Me.txtClass4.TabIndex = 21
            '
            'Label7
            '
            Me.Label7.Location = New System.Drawing.Point(261, 30)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(41, 23)
            Me.Label7.TabIndex = 20
            Me.Label7.Text = "Hasta"
            '
            'cmdFindAccount3
            '
            Me.cmdFindAccount3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount3.Location = New System.Drawing.Point(206, 27)
            Me.cmdFindAccount3.Name = "cmdFindAccount3"
            Me.cmdFindAccount3.Size = New System.Drawing.Size(24, 23)
            Me.cmdFindAccount3.TabIndex = 19
            Me.cmdFindAccount3.Text = "..."
            '
            'txtAuxiliar3
            '
            Me.txtAuxiliar3.Location = New System.Drawing.Point(144, 30)
            Me.txtAuxiliar3.Name = "txtAuxiliar3"
            Me.txtAuxiliar3.Size = New System.Drawing.Size(56, 20)
            Me.txtAuxiliar3.TabIndex = 18
            '
            'txtSub3
            '
            Me.txtSub3.Location = New System.Drawing.Point(120, 30)
            Me.txtSub3.Name = "txtSub3"
            Me.txtSub3.Size = New System.Drawing.Size(24, 20)
            Me.txtSub3.TabIndex = 17
            '
            'txtGreater3
            '
            Me.txtGreater3.Location = New System.Drawing.Point(96, 30)
            Me.txtGreater3.Name = "txtGreater3"
            Me.txtGreater3.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater3.TabIndex = 16
            '
            'txtGoup3
            '
            Me.txtGoup3.Location = New System.Drawing.Point(80, 30)
            Me.txtGoup3.Name = "txtGoup3"
            Me.txtGoup3.Size = New System.Drawing.Size(16, 20)
            Me.txtGoup3.TabIndex = 15
            '
            'txtClass3
            '
            Me.txtClass3.Location = New System.Drawing.Point(64, 30)
            Me.txtClass3.Name = "txtClass3"
            Me.txtClass3.Size = New System.Drawing.Size(16, 20)
            Me.txtClass3.TabIndex = 14
            '
            'Label6
            '
            Me.Label6.Location = New System.Drawing.Point(16, 30)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(41, 23)
            Me.Label6.TabIndex = 13
            Me.Label6.Text = "Desde"
            '
            'frmRetention
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.groCosto)
            Me.Controls.Add(Me.lblNota)
            Me.Controls.Add(Me.txtNota)
            Me.Controls.Add(Me.grbRangeThird)
            Me.Controls.Add(Me.grbRangeAccounts)
            Me.Controls.Add(Me.grbCompany)
            Me.Controls.Add(Me.cmdAccept)
            Me.Controls.Add(Me.grbPeriod)
            Me.Controls.Add(Me.grbOrder)
            Me.Name = "frmRetention"
            Me.Size = New System.Drawing.Size(503, 632)
            Me.Controls.SetChildIndex(Me.grbOrder, 0)
            Me.Controls.SetChildIndex(Me.grbPeriod, 0)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.grbCompany, 0)
            Me.Controls.SetChildIndex(Me.grbRangeAccounts, 0)
            Me.Controls.SetChildIndex(Me.grbRangeThird, 0)
            Me.Controls.SetChildIndex(Me.txtNota, 0)
            Me.Controls.SetChildIndex(Me.lblNota, 0)
            Me.Controls.SetChildIndex(Me.groCosto, 0)
            Me.grbOrder.ResumeLayout(False)
            Me.grbPeriod.ResumeLayout(False)
            Me.grbCompany.ResumeLayout(False)
            Me.grbRangeAccounts.ResumeLayout(False)
            Me.grbRangeAccounts.PerformLayout()
            Me.grbRangeThird.ResumeLayout(False)
            Me.grbRangeThird.PerformLayout()
            Me.groCosto.ResumeLayout(False)
            Me.groCosto.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Private Sub frmRetention_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            '''''
            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase1.SPName = "sp_GetParameter"
            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            objParameters = New Collection
            ' 9 es el comentario para la no firma de la retencion
            AddParameter("@intId", DbType.Int32, 9, ParameterDirection.Input)
            AddParameter("@strParameter", DbType.String,
                "                                                  " &
                "                                                  " &
                "                                                  " &
                "                                                  ",
                ParameterDirection.InputOutput)

            If objDatabase1.ExecuteSP(objParameters) Then

                Me.txtNota.Text = objParameters.Item(2).value

            End If
            objDatabase1 = Nothing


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

                Dim strInforme As String
                Dim blnMensaje As Integer = 0

                If Me.optRenta.Checked Then
                    objDatabase.SPName = "sp_Retention"
                    strInforme = "rptRetencion.rpt"
                ElseIf Me.optIva.Checked Then
                    objDatabase.SPName = "sp_RetentionIVABis"
                    strInforme = "rptRetencionIVABis.rpt"
                    blnMensaje = 0
                ElseIf Me.optICA.Checked Then
                    If Me.chkAnual.Checked = True Then
                        objDatabase.SPName = "sp_RetentionICA1"
                        strInforme = "rptRetencionICA1.rpt"
                    Else
                        objDatabase.SPName = "sp_RetentionICA"
                        strInforme = "rptRetencionICA.rpt"
                    End If
                Else
                    If Me.chkBimestral.Checked Then
                        objDatabase.SPName = "sp_RetentionIVABis"
                        strInforme = "rptRetencionIVABis1.rpt"
                    Else
                        objDatabase.SPName = "sp_Retention"
                        strInforme = "rptRetencion1.rpt"
                    End If
                    If Me.optIva.Checked = False Then
                        blnMensaje = 1
                    End If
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

                Dim strAcc3 As String
                Dim strAcc4 As String

                strAcc3 = Me.txtClass3.Text & Me.txtGoup3.Text & Me.txtGreater3.Text &
                                            Me.txtSub3.Text & Me.txtAuxiliar3.Text

                strAcc4 = Me.txtClass4.Text & Me.txtGoup4.Text & Me.txtGreater4.Text &
                                        Me.txtSub4.Text & Me.txtAuxiliar4.Text


                Dim strNota As String
                If Me.chkFirmado.Checked Then
                    strNota = ""
                Else
                    strNota = Me.txtNota.Text
                End If

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@intCompanyID", DbType.Int32, mintCompany, ParameterDirection.Input)
                AddParameter("@strCompanyName", DbType.String, Me.cboCompany.Text, ParameterDirection.Input)
                AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
                AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
                AddParameter("@intOrder", DbType.Int32, Me.cboCaracteristica.SelectedValue, ParameterDirection.Input)
                AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intOption", DbType.Int32, intOption, ParameterDirection.Input)
                AddParameter("@strThird1", DbType.String, Me.txtThirdParty1.Text, ParameterDirection.Input)
                AddParameter("@strThird2", DbType.String, Me.txtThirdParty2.Text, ParameterDirection.Input)
                AddParameter("@strAccount1", DbType.String, strAcc1, ParameterDirection.Input)
                AddParameter("@strAccount2", DbType.String, strAcc2, ParameterDirection.Input)
                AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@blnMensaje", DbType.Int32, blnMensaje, ParameterDirection.Input)

                If objDatabase.SPName = "sp_RetentionIVABis" Then

                    AddParameter("@strAccount3", DbType.String, strAcc3, ParameterDirection.Input)
                    AddParameter("@strAccount4", DbType.String, strAcc4, ParameterDirection.Input)

                End If



                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsRetention As DataSet
                    dsRetention = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load(
                        Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\" & strInforme)

                    rptReport.SetParameterValue("Nota", strNota)

                    rptReport.SetParameterValue("FechaExpd", Me.dtExpedicion.Value)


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

            Dim objAccount1 As Accounts.clsAccounts
            objAccount1 = New Accounts.clsAccounts
            Dim objfrmSearchA As frmAccountsSearchc

            objfrmSearchA = New frmAccountsSearchc
            objfrmSearchA.objAccount = objAccount1
            objfrmSearchA.MostrarTodas = frmAccountsSearchc.MostrarCuentasEnum.Todas
            objfrmSearchA.ShowDialog()

            Me.txtClass1.Text = objAccount1.AccountClass
            Me.txtGoup1.Text = objAccount1.AccountGroup
            Me.txtGreater1.Text = objAccount1.AccountGreater
            Me.txtSub1.Text = objAccount1.SubAccount
            Me.txtAuxiliar1.Text = objAccount1.AuxiliarAccount
            Me.lblAccountName1.Text = objAccount1.Name

            objAccount1 = Nothing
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

            Dim objAccount9 As Accounts.clsAccounts
            objAccount9 = New Accounts.clsAccounts
            Dim objfrmSearchA As frmAccountsSearchc

            objfrmSearchA = New frmAccountsSearchc
            objfrmSearchA.objAccount = objAccount9
            objfrmSearchA.MostrarTodas = frmAccountsSearchc.MostrarCuentasEnum.Todas
            objfrmSearchA.ShowDialog()

            Me.txtClass2.Text = objAccount9.AccountClass
            Me.txtGoup2.Text = objAccount9.AccountGroup
            Me.txtGreater2.Text = objAccount9.AccountGreater
            Me.txtSub2.Text = objAccount9.SubAccount
            Me.txtAuxiliar2.Text = objAccount9.AuxiliarAccount
            Me.lblAccountName2.Text = objAccount9.Name

            objAccount9 = Nothing
            objfrmSearchA = Nothing

        End Sub

        Private Sub txtAuxiliar3_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar3.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"

            objAccount.AccountCode = Me.txtClass3.Text & Me.txtGoup3.Text &
                                        Me.txtGreater3.Text & Me.txtSub3.Text &
                                        Me.txtAuxiliar3.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.ListAll

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lbl3.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            Else

                MsgBox("No existe la cuenta")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindAccount3_Click(oo, ii)

            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            objAccount = Nothing

        End Sub

        Private Sub txtAuxiliar4_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar4.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"

            objAccount.AccountCode = Me.txtClass4.Text & Me.txtGoup4.Text &
                                        Me.txtGreater4.Text & Me.txtSub4.Text &
                                        Me.txtAuxiliar4.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.ListAll

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lbl4.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            Else

                MsgBox("No existe la cuenta")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindAccount3_Click(oo, ii)

            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            objAccount = Nothing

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

        Private Sub txtSub3_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub3.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass3.Text & Me.txtGoup3.Text &
                                        Me.txtGreater3.Text & Me.txtSub3.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lbl3.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            Me.txtAuxiliar3.Focus()

        End Sub

        Private Sub txtSub4_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub4.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass4.Text & Me.txtGoup4.Text &
                                        Me.txtGreater4.Text & Me.txtSub4.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lbl4.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            Me.txtAuxiliar4.Focus()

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

        Private Sub txtGreater3_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGreater3.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass3.Text & Me.txtGoup3.Text &
                                        Me.txtGreater3.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lbl3.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            Me.txtSub3.Focus()

        End Sub

        Private Sub txtGreater4_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGreater4.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass4.Text & Me.txtGoup4.Text &
                                        Me.txtGreater4.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lbl4.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            Me.txtSub4.Focus()

        End Sub

        Private Sub chkFirmado_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkFirmado.CheckedChanged

            'If Me.chkFirmado.Checked Then
            '    Me.txtNota.Visible = False
            '    Me.lblNota.Visible = False
            'Else
            '    Me.txtNota.Visible = True
            '    Me.lblNota.Visible = True
            'End If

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

        Private Sub txtClass3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtClass3.TextChanged
            If Me.txtClass3.Text.Length = 1 Then
                Me.txtGoup3.Focus()
            End If
        End Sub

        Private Sub txtClass4_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtClass4.TextChanged
            If Me.txtClass4.Text.Length = 1 Then
                Me.txtGoup4.Focus()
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

        Private Sub txtGoup3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGoup3.TextChanged
            If txtGoup3.Text.Length = 1 Then
                txtGreater3.Focus()
            End If
        End Sub

        Private Sub txtGoup4_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGoup4.TextChanged
            If txtGoup4.Text.Length = 1 Then
                txtGreater4.Focus()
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

        Private Sub txtGreater3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGreater3.TextChanged
            If txtGreater3.Text.Length = 2 Then
                txtSub3.Focus()
            End If
        End Sub

        Private Sub txtGreater4_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGreater4.TextChanged
            If txtGreater4.Text.Length = 2 Then
                txtSub4.Focus()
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

        Private Sub txtSub3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSub3.TextChanged
            If txtSub3.Text.Length = 2 Then
                txtAuxiliar3.Focus()
            End If
        End Sub

        Private Sub txtSub4_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSub4.TextChanged
            If txtSub4.Text.Length = 2 Then
                txtAuxiliar4.Focus()
            End If
        End Sub

        Private Sub optRenta_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optRenta.CheckedChanged

            If Me.optRenta.Checked Then
                Me.chkBimestral.Checked = False
                Me.chkBimestral.Enabled = False
            Else
                Me.chkBimestral.Enabled = True
                Me.chkBimestral.Checked = True
            End If

        End Sub

        Private Sub optIva_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optIva.CheckedChanged

            If Me.optIva.Checked Then
                Me.chkBimestral.Checked = True
                Me.chkBimestral.Enabled = False
                Me.groCosto.Visible = True
            Else
                Me.groCosto.Visible = False
            End If

        End Sub

        Private Sub optOtro_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optOtro.CheckedChanged

            If Me.optOtro.Checked Then
                Me.chkBimestral.Checked = False
                Me.chkBimestral.Enabled = True
            End If

        End Sub

        Private Sub cmdFindAccount3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindAccount3.Click

            Dim objAccount1 As Accounts.clsAccounts
            objAccount1 = New Accounts.clsAccounts
            Dim objfrmSearchA As frmAccountsSearchc

            objfrmSearchA = New frmAccountsSearchc
            objfrmSearchA.objAccount = objAccount1
            objfrmSearchA.MostrarTodas = frmAccountsSearchc.MostrarCuentasEnum.Todas
            objfrmSearchA.ShowDialog()


            Me.txtClass3.Text = objAccount1.AccountClass
            Me.txtGoup3.Text = objAccount1.AccountGroup
            Me.txtGreater3.Text = objAccount1.AccountGreater
            Me.txtSub3.Text = objAccount1.SubAccount
            Me.txtAuxiliar3.Text = objAccount1.AuxiliarAccount
            Me.lbl3.Text = objAccount1.Name

            objAccount1 = Nothing
            objfrmSearchA = Nothing

        End Sub

        Private Sub cmdFindAccount4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindAccount4.Click

            Dim objAccount9 As Accounts.clsAccounts
            objAccount9 = New Accounts.clsAccounts
            Dim objfrmSearchA As frmAccountsSearchc

            objfrmSearchA = New frmAccountsSearchc
            objfrmSearchA.objAccount = objAccount9
            objfrmSearchA.MostrarTodas = frmAccountsSearchc.MostrarCuentasEnum.Todas
            objfrmSearchA.ShowDialog()


            Me.txtClass4.Text = objAccount9.AccountClass
            Me.txtGoup4.Text = objAccount9.AccountGroup
            Me.txtGreater4.Text = objAccount9.AccountGreater
            Me.txtSub4.Text = objAccount9.SubAccount
            Me.txtAuxiliar4.Text = objAccount9.AuxiliarAccount
            Me.lbl4.Text = objAccount9.Name

            objAccount9 = Nothing
            objfrmSearchA = Nothing

        End Sub

        Private Sub optICA_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optICA.CheckedChanged
            If Me.optICA.Checked Then
                Me.chkBimestral.Checked = False
                Me.chkBimestral.Enabled = True
                Me.chkAnual.Enabled = True
            End If
        End Sub

        Private Sub chkBimestral_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkBimestral.CheckedChanged

            If Me.chkBimestral.Checked Then

                Me.chkAnual.Checked = False

            End If

        End Sub

        Private Sub chkAnual_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAnual.CheckedChanged

            If Me.chkAnual.Checked Then

                Me.chkBimestral.Checked = False

            End If

        End Sub

        Private Sub grbRangeThird_Enter(sender As Object, e As EventArgs) Handles grbRangeThird.Enter

        End Sub
    End Class

End Namespace

