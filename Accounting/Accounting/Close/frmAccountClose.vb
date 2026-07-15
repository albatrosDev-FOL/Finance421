Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Accounting
    Public Class frmAccountClose
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)
        Private frmPrim As frmMain
        Private objParameters As Collection
        Private objAccount As Accounts.clsAccounts
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private mintThirdID As Integer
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
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        Friend WithEvents grbCompany As System.Windows.Forms.GroupBox
        Friend WithEvents cboCompany As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents dtpDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents txtNumDocument As System.Windows.Forms.TextBox
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents Label10 As System.Windows.Forms.Label
        Friend WithEvents Label9 As System.Windows.Forms.Label
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboTransaction As System.Windows.Forms.ComboBox
        Friend WithEvents cboDocument As System.Windows.Forms.ComboBox
        Friend WithEvents dptDateD As System.Windows.Forms.DateTimePicker
        Friend WithEvents grbRangeAccounts As System.Windows.Forms.GroupBox
        Friend WithEvents lblAccountName2 As System.Windows.Forms.Label
        Friend WithEvents lblAccountName1 As System.Windows.Forms.Label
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
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdFindAccount3 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAuxiliar3 As System.Windows.Forms.TextBox
        Friend WithEvents txtSub3 As System.Windows.Forms.TextBox
        Friend WithEvents txtGreater3 As System.Windows.Forms.TextBox
        Friend WithEvents txtGoup3 As System.Windows.Forms.TextBox
        Friend WithEvents txtClass3 As System.Windows.Forms.TextBox
        Friend WithEvents lblAccountName3 As System.Windows.Forms.Label
        Friend WithEvents cmdFindThird As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtThirdParty As System.Windows.Forms.TextBox
        Friend WithEvents Label11 As System.Windows.Forms.Label
        Friend WithEvents lblThird As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAccountClose))
        Me.grbCompany = New System.Windows.Forms.GroupBox()
        Me.dptDateD = New System.Windows.Forms.DateTimePicker()
        Me.txtNumDocument = New System.Windows.Forms.TextBox()
        Me.cboDocument = New System.Windows.Forms.ComboBox()
        Me.cboTransaction = New System.Windows.Forms.ComboBox()
        Me.Label7 = New IntegraMenuUserC.uscLabel()
        Me.Label10 = New IntegraMenuUserC.uscLabel()
        Me.Label9 = New IntegraMenuUserC.uscLabel()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.dtpDate = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cboCompany = New System.Windows.Forms.ComboBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbRangeAccounts = New System.Windows.Forms.GroupBox()
        Me.lblAccountName2 = New IntegraMenuUserC.uscLabel()
        Me.lblAccountName1 = New IntegraMenuUserC.uscLabel()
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
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblThird = New IntegraMenuUserC.uscLabel()
        Me.cmdFindThird = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtThirdParty = New System.Windows.Forms.TextBox()
        Me.Label11 = New IntegraMenuUserC.uscLabel()
        Me.lblAccountName3 = New IntegraMenuUserC.uscLabel()
        Me.cmdFindAccount3 = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtAuxiliar3 = New System.Windows.Forms.TextBox()
        Me.txtSub3 = New System.Windows.Forms.TextBox()
        Me.txtGreater3 = New System.Windows.Forms.TextBox()
        Me.txtGoup3 = New System.Windows.Forms.TextBox()
        Me.txtClass3 = New System.Windows.Forms.TextBox()
        Me.grbCompany.SuspendLayout
        Me.grbRangeAccounts.SuspendLayout
        Me.GroupBox1.SuspendLayout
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
        'grbCompany
        '
        Me.grbCompany.Controls.Add(Me.dptDateD)
        Me.grbCompany.Controls.Add(Me.txtNumDocument)
        Me.grbCompany.Controls.Add(Me.cboDocument)
        Me.grbCompany.Controls.Add(Me.cboTransaction)
        Me.grbCompany.Controls.Add(Me.Label7)
        Me.grbCompany.Controls.Add(Me.Label10)
        Me.grbCompany.Controls.Add(Me.Label9)
        Me.grbCompany.Controls.Add(Me.lblInitial)
        Me.grbCompany.Controls.Add(Me.dtpDate)
        Me.grbCompany.Controls.Add(Me.Label1)
        Me.grbCompany.Controls.Add(Me.cboCompany)
        Me.grbCompany.Controls.Add(Me.Label5)
        Me.grbCompany.Location = New System.Drawing.Point(4, 55)
        Me.grbCompany.Name = "grbCompany"
        Me.grbCompany.Size = New System.Drawing.Size(504, 142)
        Me.grbCompany.TabIndex = 0
        Me.grbCompany.TabStop = false
        '
        'dptDateD
        '
        Me.dptDateD.CustomFormat = "dd/MM/yyyy"
        Me.dptDateD.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dptDateD.Location = New System.Drawing.Point(120, 112)
        Me.dptDateD.Name = "dptDateD"
        Me.dptDateD.Size = New System.Drawing.Size(104, 20)
        Me.dptDateD.TabIndex = 4
        '
        'txtNumDocument
        '
        Me.txtNumDocument.Location = New System.Drawing.Point(354, 82)
        Me.txtNumDocument.MaxLength = 10
        Me.txtNumDocument.Name = "txtNumDocument"
        Me.txtNumDocument.Size = New System.Drawing.Size(144, 20)
        Me.txtNumDocument.TabIndex = 3
        '
        'cboDocument
        '
        Me.cboDocument.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDocument.DropDownWidth = 300
        Me.cboDocument.Location = New System.Drawing.Point(120, 82)
        Me.cboDocument.Name = "cboDocument"
        Me.cboDocument.Size = New System.Drawing.Size(144, 21)
        Me.cboDocument.TabIndex = 2
        '
        'cboTransaction
        '
        Me.cboTransaction.DropDownWidth = 300
        Me.cboTransaction.Location = New System.Drawing.Point(354, 55)
        Me.cboTransaction.Name = "cboTransaction"
        Me.cboTransaction.Size = New System.Drawing.Size(144, 21)
        Me.cboTransaction.TabIndex = 1
        '
        'Label7
        '
        Me.Label7.AutoSize = true
        Me.Label7.Location = New System.Drawing.Point(7, 82)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(62, 13)
        Me.Label7.TabIndex = 9
        Me.Label7.Text = "Documento"
        '
        'Label10
        '
        Me.Label10.AutoSize = true
        Me.Label10.Location = New System.Drawing.Point(272, 85)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(44, 13)
        Me.Label10.TabIndex = 14
        Me.Label10.Text = "Número"
        '
        'Label9
        '
        Me.Label9.AutoSize = true
        Me.Label9.Location = New System.Drawing.Point(7, 112)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(37, 13)
        Me.Label9.TabIndex = 12
        Me.Label9.Text = "Fecha"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(7, 54)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(82, 13)
        Me.lblInitial.TabIndex = 6
        Me.lblInitial.Text = "Fecha de Cierre"
        '
        'dtpDate
        '
        Me.dtpDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDate.Location = New System.Drawing.Point(120, 52)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(104, 20)
        Me.dtpDate.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(7, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(101, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Compañía Contable"
        '
        'cboCompany
        '
        Me.cboCompany.Location = New System.Drawing.Point(120, 22)
        Me.cboCompany.Name = "cboCompany"
        Me.cboCompany.Size = New System.Drawing.Size(378, 21)
        Me.cboCompany.TabIndex = 0
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(272, 54)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(70, 13)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "Comprobante"
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Location = New System.Drawing.Point(438, 477)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(75, 21)
        Me.cmdAceptar.TabIndex = 3
        Me.cmdAceptar.Text = "Procesar"
        '
        'grbRangeAccounts
        '
        Me.grbRangeAccounts.Controls.Add(Me.lblAccountName2)
        Me.grbRangeAccounts.Controls.Add(Me.lblAccountName1)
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
        Me.grbRangeAccounts.Controls.Add(Me.Label3)
        Me.grbRangeAccounts.Location = New System.Drawing.Point(4, 199)
        Me.grbRangeAccounts.Name = "grbRangeAccounts"
        Me.grbRangeAccounts.Size = New System.Drawing.Size(504, 137)
        Me.grbRangeAccounts.TabIndex = 1
        Me.grbRangeAccounts.TabStop = false
        Me.grbRangeAccounts.Text = "Cuentas a cerrar"
        '
        'lblAccountName2
        '
        Me.lblAccountName2.AutoSize = true
        Me.lblAccountName2.Location = New System.Drawing.Point(25, 116)
        Me.lblAccountName2.Name = "lblAccountName2"
        Me.lblAccountName2.Size = New System.Drawing.Size(0, 13)
        Me.lblAccountName2.TabIndex = 21
        '
        'lblAccountName1
        '
        Me.lblAccountName1.AutoSize = true
        Me.lblAccountName1.Location = New System.Drawing.Point(27, 57)
        Me.lblAccountName1.Name = "lblAccountName1"
        Me.lblAccountName1.Size = New System.Drawing.Size(0, 13)
        Me.lblAccountName1.TabIndex = 20
        '
        'cmdFindAccount2
        '
        Me.cmdFindAccount2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdFindAccount2.Location = New System.Drawing.Point(277, 81)
        Me.cmdFindAccount2.Name = "cmdFindAccount2"
        Me.cmdFindAccount2.Size = New System.Drawing.Size(24, 21)
        Me.cmdFindAccount2.TabIndex = 18
        Me.cmdFindAccount2.Text = "..."
        '
        'txtAuxiliar2
        '
        Me.txtAuxiliar2.Location = New System.Drawing.Point(147, 82)
        Me.txtAuxiliar2.Name = "txtAuxiliar2"
        Me.txtAuxiliar2.Size = New System.Drawing.Size(128, 20)
        Me.txtAuxiliar2.TabIndex = 17
        '
        'txtSub2
        '
        Me.txtSub2.Location = New System.Drawing.Point(123, 82)
        Me.txtSub2.MaxLength = 2
        Me.txtSub2.Name = "txtSub2"
        Me.txtSub2.Size = New System.Drawing.Size(24, 20)
        Me.txtSub2.TabIndex = 16
        '
        'txtGreater2
        '
        Me.txtGreater2.Location = New System.Drawing.Point(99, 82)
        Me.txtGreater2.MaxLength = 2
        Me.txtGreater2.Name = "txtGreater2"
        Me.txtGreater2.Size = New System.Drawing.Size(24, 20)
        Me.txtGreater2.TabIndex = 15
        '
        'txtGoup2
        '
        Me.txtGoup2.Location = New System.Drawing.Point(83, 82)
        Me.txtGoup2.MaxLength = 1
        Me.txtGoup2.Name = "txtGoup2"
        Me.txtGoup2.Size = New System.Drawing.Size(16, 20)
        Me.txtGoup2.TabIndex = 14
        '
        'txtClass2
        '
        Me.txtClass2.Location = New System.Drawing.Point(67, 82)
        Me.txtClass2.MaxLength = 1
        Me.txtClass2.Name = "txtClass2"
        Me.txtClass2.Size = New System.Drawing.Size(16, 20)
        Me.txtClass2.TabIndex = 13
        '
        'cmdFindAccount1
        '
        Me.cmdFindAccount1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdFindAccount1.Location = New System.Drawing.Point(277, 30)
        Me.cmdFindAccount1.Name = "cmdFindAccount1"
        Me.cmdFindAccount1.Size = New System.Drawing.Size(24, 21)
        Me.cmdFindAccount1.TabIndex = 12
        Me.cmdFindAccount1.Text = "..."
        '
        'txtAuxiliar1
        '
        Me.txtAuxiliar1.Location = New System.Drawing.Point(147, 30)
        Me.txtAuxiliar1.Name = "txtAuxiliar1"
        Me.txtAuxiliar1.Size = New System.Drawing.Size(128, 20)
        Me.txtAuxiliar1.TabIndex = 11
        '
        'txtSub1
        '
        Me.txtSub1.Location = New System.Drawing.Point(123, 30)
        Me.txtSub1.MaxLength = 2
        Me.txtSub1.Name = "txtSub1"
        Me.txtSub1.Size = New System.Drawing.Size(24, 20)
        Me.txtSub1.TabIndex = 10
        '
        'txtGreater1
        '
        Me.txtGreater1.Location = New System.Drawing.Point(99, 30)
        Me.txtGreater1.MaxLength = 2
        Me.txtGreater1.Name = "txtGreater1"
        Me.txtGreater1.Size = New System.Drawing.Size(24, 20)
        Me.txtGreater1.TabIndex = 9
        '
        'txtGoup1
        '
        Me.txtGoup1.Location = New System.Drawing.Point(83, 30)
        Me.txtGoup1.MaxLength = 1
        Me.txtGoup1.Name = "txtGoup1"
        Me.txtGoup1.Size = New System.Drawing.Size(16, 20)
        Me.txtGoup1.TabIndex = 8
        '
        'txtClass1
        '
        Me.txtClass1.Location = New System.Drawing.Point(67, 30)
        Me.txtClass1.MaxLength = 1
        Me.txtClass1.Name = "txtClass1"
        Me.txtClass1.Size = New System.Drawing.Size(16, 20)
        Me.txtClass1.TabIndex = 7
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(12, 82)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(35, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Hasta"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(12, 30)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(38, 13)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Desde"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblThird)
        Me.GroupBox1.Controls.Add(Me.cmdFindThird)
        Me.GroupBox1.Controls.Add(Me.txtThirdParty)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.lblAccountName3)
        Me.GroupBox1.Controls.Add(Me.cmdFindAccount3)
        Me.GroupBox1.Controls.Add(Me.txtAuxiliar3)
        Me.GroupBox1.Controls.Add(Me.txtSub3)
        Me.GroupBox1.Controls.Add(Me.txtGreater3)
        Me.GroupBox1.Controls.Add(Me.txtGoup3)
        Me.GroupBox1.Controls.Add(Me.txtClass3)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 342)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(504, 129)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Cuenta Contrapartida"
        '
        'lblThird
        '
        Me.lblThird.AutoSize = true
        Me.lblThird.Location = New System.Drawing.Point(240, 84)
        Me.lblThird.Name = "lblThird"
        Me.lblThird.Size = New System.Drawing.Size(0, 13)
        Me.lblThird.TabIndex = 24
        '
        'cmdFindThird
        '
        Me.cmdFindThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdFindThird.Location = New System.Drawing.Point(200, 81)
        Me.cmdFindThird.Name = "cmdFindThird"
        Me.cmdFindThird.Size = New System.Drawing.Size(24, 21)
        Me.cmdFindThird.TabIndex = 23
        Me.cmdFindThird.Text = "..."
        '
        'txtThirdParty
        '
        Me.txtThirdParty.Location = New System.Drawing.Point(67, 81)
        Me.txtThirdParty.Name = "txtThirdParty"
        Me.txtThirdParty.Size = New System.Drawing.Size(127, 20)
        Me.txtThirdParty.TabIndex = 22
        '
        'Label11
        '
        Me.Label11.AutoSize = true
        Me.Label11.Location = New System.Drawing.Point(4, 81)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(44, 13)
        Me.Label11.TabIndex = 21
        Me.Label11.Text = "Tercero"
        '
        'lblAccountName3
        '
        Me.lblAccountName3.AutoSize = true
        Me.lblAccountName3.Location = New System.Drawing.Point(71, 57)
        Me.lblAccountName3.Name = "lblAccountName3"
        Me.lblAccountName3.Size = New System.Drawing.Size(0, 13)
        Me.lblAccountName3.TabIndex = 20
        '
        'cmdFindAccount3
        '
        Me.cmdFindAccount3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdFindAccount3.Location = New System.Drawing.Point(277, 28)
        Me.cmdFindAccount3.Name = "cmdFindAccount3"
        Me.cmdFindAccount3.Size = New System.Drawing.Size(24, 21)
        Me.cmdFindAccount3.TabIndex = 12
        Me.cmdFindAccount3.Text = "..."
        '
        'txtAuxiliar3
        '
        Me.txtAuxiliar3.Location = New System.Drawing.Point(147, 28)
        Me.txtAuxiliar3.Name = "txtAuxiliar3"
        Me.txtAuxiliar3.Size = New System.Drawing.Size(128, 20)
        Me.txtAuxiliar3.TabIndex = 11
        '
        'txtSub3
        '
        Me.txtSub3.Location = New System.Drawing.Point(123, 28)
        Me.txtSub3.MaxLength = 2
        Me.txtSub3.Name = "txtSub3"
        Me.txtSub3.Size = New System.Drawing.Size(24, 20)
        Me.txtSub3.TabIndex = 10
        '
        'txtGreater3
        '
        Me.txtGreater3.Location = New System.Drawing.Point(99, 28)
        Me.txtGreater3.MaxLength = 2
        Me.txtGreater3.Name = "txtGreater3"
        Me.txtGreater3.Size = New System.Drawing.Size(24, 20)
        Me.txtGreater3.TabIndex = 9
        '
        'txtGoup3
        '
        Me.txtGoup3.Location = New System.Drawing.Point(83, 28)
        Me.txtGoup3.MaxLength = 1
        Me.txtGoup3.Name = "txtGoup3"
        Me.txtGoup3.Size = New System.Drawing.Size(16, 20)
        Me.txtGoup3.TabIndex = 8
        '
        'txtClass3
        '
        Me.txtClass3.Location = New System.Drawing.Point(67, 28)
        Me.txtClass3.MaxLength = 1
        Me.txtClass3.Name = "txtClass3"
        Me.txtClass3.Size = New System.Drawing.Size(16, 20)
        Me.txtClass3.TabIndex = 7
        '
        'frmAccountClose
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.grbRangeAccounts)
        Me.Controls.Add(Me.cmdAceptar)
        Me.Controls.Add(Me.grbCompany)
        Me.Name = "frmAccountClose"
        Me.Size = New System.Drawing.Size(516, 509)
        Me.Controls.SetChildIndex(Me.grbCompany, 0)
        Me.Controls.SetChildIndex(Me.cmdAceptar, 0)
        Me.Controls.SetChildIndex(Me.grbRangeAccounts, 0)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.grbCompany.ResumeLayout(false)
        Me.grbCompany.PerformLayout
        Me.grbRangeAccounts.ResumeLayout(false)
        Me.grbRangeAccounts.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmAccountClose_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            Dim dsCompany As New DataSet
            Dim tblCompany As New DataTable("Company")
            tblCompany.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblCompany.Columns.Add("Name", System.Type.GetType("System.String"))
            tblCompany.Columns.Add("Nit", System.Type.GetType("System.String"))
            tblCompany.Columns.Add("DocumentIDCancel", System.Type.GetType("System.Int32"))
            dsCompany.Tables.Add(tblCompany)

            Dim n As Integer
            Dim nitem As Integer
            For n = 1 To gcolTravelAgencyBranches.Count

                nitem = gcolTravelAgencyBranches.Item(n).ID
                Dim drNewRow As DataRow = dsCompany.Tables("Company").NewRow

                objDatabase = New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetCompany1"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection
                AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intCompanyID", DbType.Int32, 0, ParameterDirection.InputOutput)
                AddParameter("@strCompanyName", DbType.String, "0", ParameterDirection.InputOutput)
                objParameters.Item(3).Size = 100
                AddParameter("@strCompanyNIT", DbType.String, "0", ParameterDirection.InputOutput)
                objParameters.Item(4).Size = 100
                AddParameter("@intTravelAgencyBranchID", DbType.Int32, nitem, ParameterDirection.Input)
                AddParameter("@DocumentIDCancel", DbType.Int32, 0, ParameterDirection.InputOutput)


                If objDatabase.ExecuteSP(objParameters) Then

                    '''''''''''''''''''''''''''''''''''''
                    'revisar que el id no este ya incluido
                    Dim workRow() As DataRow

                    workRow = dsCompany.Tables("Company").Select("ID='" & _
                        objParameters.Item(2).value & "'")


                    If workRow.GetLength(0) = 0 And objParameters.Item(2).value <> 99999 Then

                        drNewRow("ID") = objParameters.Item(2).value
                        drNewRow("Name") = objParameters.Item(3).value
                        drNewRow("Nit") = objParameters.Item(4).value
                        drNewRow("DocumentIDCancel") = objParameters.Item(5).value
                        dsCompany.Tables("Company").Rows.Add(drNewRow)

                    End If
                    workRow = Nothing
                    ''''''''''''''''''''''''''''''''''''''''''''''''''

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If

                objDatabase = Nothing

            Next


            'RemoveHandler cboCompany.SelectedIndexChanged, AddressOf cboCompany_SelectedIndexChanged

            Me.cboCompany.DataSource = dsCompany.Tables(0)
            Me.cboCompany.DisplayMember = "Name"
            Me.cboCompany.ValueMember = "ID"

            'AddHandler cboCompany.SelectedIndexChanged, AddressOf cboCompany_SelectedIndexChanged

            ' fecha cierre
            Dim objDateOfClosing As New CountableMovement.clDateOfClosing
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

            Dim datCierre As New Date(intYear, intMonth, intDay)
            Me.dtpDate.Value = datCierre

            'combo de comprobantes
            Dim dsTransas As New DataSet
            Dim objTrans As New Transactions.clsTransaction
            objTrans.UdlFileName = gstrBackOfficeUDLName
            objTrans.TravelAgencyID = gintTravelAgencyID
            objTrans.Name = ""
            objTrans.Code = ""
            dsTransas = objTrans.List
            RemoveHandler cboTransaction.SelectedIndexChanged, AddressOf cboTransaction_SelectedIndexChanged
            Me.cboTransaction.DataSource = dsTransas.Tables(0)
            Me.cboTransaction.DisplayMember = "Name"
            Me.cboTransaction.ValueMember = "ID"
            Me.cboTransaction.SelectedValue = 0
            AddHandler cboTransaction.SelectedIndexChanged, AddressOf cboTransaction_SelectedIndexChanged

            dsTransas = Nothing
            objTrans = Nothing

            'cargamos  combo de documentos
            'gLoadComboBoxWithBasicTables("AccountingDocuments", Me.cboDocument)

            'Dim oo As Object
            'Dim ii As System.EventArgs
            'cboCompany_SelectedIndexChanged(oo, ii)
            'DocumentIDCancel


        End Sub

        Private Function ClosingContable(ByVal dtDate As DateTime) As Boolean
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            Dim datClosingDate As DateTime

            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Try
                objDateOfClosing.Load()
                datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                If DateDiff(DateInterval.Day, datClosingDate, dtDate) <= 0 Then
                    Return False
                Else
                    Return True
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible traer fecha de Cierre", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Finally
                objDateOfClosing = Nothing
            End Try
        End Function

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click
            Dim pasa As Boolean
            pasa = True

            If ClosingContable(Me.dptDateD.Value) = False Then
                MessageBox.Show("No se puede realizar el cierre ya hay cierre Contable", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If Me.cboTransaction.SelectedValue = Nothing Then
                MessageBox.Show("Debe seleccionar el comprobante", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.cboTransaction.Focus()
                pasa = False
                Exit Sub
            End If

            If Me.cboDocument.SelectedValue = Nothing Then
                MessageBox.Show("Debe seleccionar el documento", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.cboDocument.Focus()
                pasa = False
                Exit Sub
            End If

            If Len(Me.txtNumDocument.Text) = 0 Then
                MessageBox.Show("Debe digitar el número de documento", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.txtNumDocument.Focus()
                pasa = False
                Exit Sub
            End If


            Dim strAcc1, strAcc2, strAcc3, strTercero As String

            strAcc1 = Me.txtClass1.Text & Me.txtGoup1.Text & Me.txtGreater1.Text & _
                                   Me.txtSub1.Text & Me.txtAuxiliar1.Text
            strAcc2 = Me.txtClass2.Text & Me.txtGoup2.Text & Me.txtGreater2.Text & _
                                   Me.txtSub2.Text & Me.txtAuxiliar2.Text
            strAcc3 = Me.txtClass3.Text & Me.txtGoup3.Text & Me.txtGreater3.Text & _
                                           Me.txtSub3.Text & Me.txtAuxiliar3.Text

            strTercero = Me.txtThirdParty.Text

            If Len(strAcc1) = 0 Or Len(strAcc2) = 0 Or Len(strAcc3) = 0 Or Len(strTercero) = 0 Then

                MsgBox("Debe digitar las cuentas o el tercero")
                Me.txtNumDocument.Focus()
                pasa = False

            End If


            If pasa Then
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_AccountCloseOther"
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@intCompanyID", DbType.Int32, Me.cboCompany.SelectedValue, ParameterDirection.Input)
                AddParameter("@datCierre", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.Input)
                AddParameter("@datFecha", DbType.DateTime, Me.dptDateD.Value, ParameterDirection.Input)
                AddParameter("@intComprobante", DbType.Int32, Me.cboTransaction.SelectedValue, ParameterDirection.Input)
                AddParameter("@intDocumento", DbType.Int32, Me.cboDocument.SelectedValue, ParameterDirection.Input)
                AddParameter("@strDocumento", DbType.String, Me.txtNumDocument.Text, ParameterDirection.Input)
                AddParameter("@strAccount1", DbType.String, strAcc1, ParameterDirection.Input)
                AddParameter("@strAccount2", DbType.String, strAcc2, ParameterDirection.Input)
                AddParameter("@strAccount3", DbType.String, strAcc3, ParameterDirection.Input)
                AddParameter("@intTercero", DbType.Int32, mintThirdID, ParameterDirection.Input)


                If objDatabase.ExecuteSP(objParameters) Then
                    MessageBox.Show("Cierre realizado con exito", _
                              "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
				Else
                    MsgBox("Error al generar el comprobante " & _
                           objDatabase.ErrorNumber.ToString & _
                           objDatabase.ErrorDescription)
                End If
                objDatabase = Nothing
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

        Private Sub txtSub1_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub1.TextChanged
            If txtSub1.Text.Length = 2 Then
                txtAuxiliar1.Focus()
            End If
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

            Else

                MsgBox("No existe la cuenta")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindAccount3_Click(oo, ii)

            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            Me.txtAuxiliar1.Focus()

        End Sub


        Private Sub txtSub2_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub2.TextChanged
            If txtSub2.Text.Length = 2 Then
                txtAuxiliar2.Focus()
            End If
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
            Else
                MsgBox("No existe la cuenta")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindAccount2_Click(oo, ii)

            End If
            dsAccounts = Nothing
            mobjThridParty = Nothing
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
            mobjThridParty = Nothing
            objAccount = Nothing

        End Sub

        Private Sub cmdFindAccount1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindAccount1.Click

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

        Private Sub txtGreater2_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGreater2.TextChanged

            If txtGreater2.Text.Length = 2 Then
                txtSub2.Focus()
            End If

        End Sub

        Private Sub cmdFindAccount2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindAccount2.Click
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
            mobjThridParty = Nothing
            objAccount = Nothing

        End Sub

        Private Sub txtClass3_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtClass3.TextChanged
            If Me.txtClass3.Text.Length = 1 Then
                Me.txtGoup3.Focus()
            End If
        End Sub

        Private Sub txtGoup3_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGoup3.TextChanged
            If txtGoup3.Text.Length = 1 Then
                txtGreater3.Focus()
            End If
        End Sub

        Private Sub txtGreater3_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGreater3.TextChanged
            If txtGreater3.Text.Length = 2 Then
                txtSub3.Focus()
            End If
        End Sub


        Private Sub txtGreater3_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGreater3.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass3.Text & Me.txtGoup3.Text & _
                                        Me.txtGreater3.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName3.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            Me.txtSub3.Focus()

        End Sub

        Private Sub txtSub3_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub3.TextChanged

            If txtSub3.Text.Length = 2 Then
                txtAuxiliar3.Focus()
            End If
        End Sub

        Private Sub txtSub3_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub3.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass3.Text & Me.txtGoup3.Text & _
                                        Me.txtGreater3.Text & Me.txtSub3.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName3.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            Else

                MsgBox("No existe la cuenta")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindAccount3_Click(oo, ii)

            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            Me.txtAuxiliar3.Focus()

        End Sub

        Private Sub txtAuxiliar3_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar3.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"

            objAccount.AccountCode = Me.txtClass3.Text & Me.txtGoup3.Text & _
                                        Me.txtGreater3.Text & Me.txtSub3.Text & _
                                        Me.txtAuxiliar3.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                If dsAccounts.Tables(0).Rows(0).Item("Affectable") = False And _
                    dsAccounts.Tables(0).Rows(0).Item("AccountCharacteristicID") = 0 And _
                    dsAccounts.Tables(0).Rows(0).Item("ThirdParty") = False Then

                    MsgBox("Cuenta no afectable")
                    Dim oo As Object
                    Dim ii As System.EventArgs
                    cmdFindAccount3_Click(oo, ii)

                Else

                    Me.lblAccountName3.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

                End If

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


        Private Sub cmdFindAccount3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindAccount3.Click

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
                    cmdFindAccount3_Click(oo, ii)
                Else

                    RemoveHandler txtGreater3.Leave, AddressOf txtGreater3_Leave
                    RemoveHandler txtSub3.Leave, AddressOf txtSub3_Leave
                    RemoveHandler txtAuxiliar3.Leave, AddressOf txtAuxiliar3_Leave

                    Me.txtClass3.Text = objAccount.AccountClass
                    Me.txtGoup3.Text = objAccount.AccountGroup
                    Me.txtGreater3.Text = objAccount.AccountGreater
                    Me.txtSub3.Text = objAccount.SubAccount
                    Me.txtAuxiliar3.Text = objAccount.AuxiliarAccount
                    Me.lblAccountName3.Text = objAccount.Name

                    AddHandler txtGreater3.Leave, AddressOf txtGreater3_Leave
                    AddHandler txtSub3.Leave, AddressOf txtSub3_Leave
                    AddHandler txtAuxiliar3.Leave, AddressOf txtAuxiliar3_Leave

                    objAccount = Nothing
                    objfrmSearchA = Nothing

                End If

            End If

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

        'Private Sub cboCompany_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCompany.SelectedIndexChanged

        'Dim workRow() As DataRow
        'workRow = dsCompany.Tables("Company").Select("ID='" & _
        '    Me.cboCompany.SelectedValue & "'")
        'Me.cboDocument.SelectedValue = workRow(0).Item(3)

        'End Sub

        Private Sub cboTransaction_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboTransaction.SelectedIndexChanged
            If cboTransaction.SelectedIndex > -1 Then
                Call LoadAccDocByTrans()
            Else
                Me.cboTransaction.DataSource = Nothing
            End If
        End Sub

        Private Sub LoadAccDocByTrans()

            Dim dsDocuments As New DataSet
            Dim objDocuments As New AccountingDocuments.AccountingDocuments

            Try
                objDocuments.UdlFileName = gstrBackOfficeUDLName
                objDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
                objDocuments.TransactionID = cboTransaction.SelectedValue
                dsDocuments = objDocuments.List
                If dsDocuments.Tables(0).Rows.Count > 0 Then
                    Me.cboDocument.DataSource = dsDocuments.Tables(0)
                    Me.cboDocument.DisplayMember = "Name"
                    Me.cboDocument.ValueMember = "ID"
                Else
                    Me.cboDocument.DataSource = Nothing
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

