Imports DB_Component_V2
Imports System.Data
Imports System.Data.SqlClient
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Accounting
    Public Class frmCambiaNITPay
        Inherits IntegraMenuUserC.ucIntegraBase

        Public Event Desechar(ByVal TagID As Integer)
        Private frmPrim As frmMain
        Private objParameters As Collection
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private objAccount As Accounts.clsAccounts
        Private datCierre As Date
        Private dsTercero As DataSet
        Private dsTercero1 As DataSet
        Private intTercero As Integer = 0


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
        Friend WithEvents grbRangeDate As System.Windows.Forms.GroupBox
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents grbRangeAccounts As System.Windows.Forms.GroupBox
        Friend WithEvents lblAccountName2 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblAccountName1 As IntegraMenuUserC.uscLabel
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
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents grbRangeThird As System.Windows.Forms.GroupBox
        Friend WithEvents lblThird2 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblThird1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdFindThird2 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtThirdParty2 As System.Windows.Forms.TextBox
        Friend WithEvents cmdFindThird1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtThirdParty1 As System.Windows.Forms.TextBox
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdEliminar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grTercero As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCambiaNITPay))
            Me.grbRangeDate = New System.Windows.Forms.GroupBox()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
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
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.grbRangeThird = New System.Windows.Forms.GroupBox()
            Me.lblThird2 = New IntegraMenuUserC.uscLabel()
            Me.lblThird1 = New IntegraMenuUserC.uscLabel()
            Me.cmdFindThird2 = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtThirdParty2 = New System.Windows.Forms.TextBox()
            Me.cmdFindThird1 = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtThirdParty1 = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.grTercero = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cmdEliminar = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbRangeDate.SuspendLayout()
            Me.grbRangeAccounts.SuspendLayout()
            Me.grbRangeThird.SuspendLayout()
            CType(Me.grTercero, System.ComponentModel.ISupportInitialize).BeginInit()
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
            'grbRangeDate
            '
            Me.grbRangeDate.Controls.Add(Me.dtpFinalDate)
            Me.grbRangeDate.Controls.Add(Me.dtpInitialDate)
            Me.grbRangeDate.Controls.Add(Me.Label2)
            Me.grbRangeDate.Controls.Add(Me.Label1)
            Me.grbRangeDate.Location = New System.Drawing.Point(4, 214)
            Me.grbRangeDate.Name = "grbRangeDate"
            Me.grbRangeDate.Size = New System.Drawing.Size(443, 45)
            Me.grbRangeDate.TabIndex = 1
            Me.grbRangeDate.TabStop = False
            Me.grbRangeDate.Text = "Rango de Fechas"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(262, 15)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpFinalDate.TabIndex = 15
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(80, 15)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpInitialDate.TabIndex = 14
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(228, 19)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(29, 13)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Final"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(24, 19)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(34, 13)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Inicial"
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
            Me.grbRangeAccounts.Controls.Add(Me.Label3)
            Me.grbRangeAccounts.Controls.Add(Me.Label4)
            Me.grbRangeAccounts.Location = New System.Drawing.Point(4, 56)
            Me.grbRangeAccounts.Name = "grbRangeAccounts"
            Me.grbRangeAccounts.Size = New System.Drawing.Size(443, 152)
            Me.grbRangeAccounts.TabIndex = 0
            Me.grbRangeAccounts.TabStop = False
            Me.grbRangeAccounts.Text = "Rango de Cuentas"
            '
            'lblAccountName2
            '
            Me.lblAccountName2.AutoSize = True
            Me.lblAccountName2.Location = New System.Drawing.Point(40, 123)
            Me.lblAccountName2.Name = "lblAccountName2"
            Me.lblAccountName2.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName2.TabIndex = 21
            '
            'lblAccountName1
            '
            Me.lblAccountName1.AutoSize = True
            Me.lblAccountName1.Location = New System.Drawing.Point(40, 63)
            Me.lblAccountName1.Name = "lblAccountName1"
            Me.lblAccountName1.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName1.TabIndex = 20
            '
            'chkAllAccount
            '
            Me.chkAllAccount.Location = New System.Drawing.Point(340, 32)
            Me.chkAllAccount.Name = "chkAllAccount"
            Me.chkAllAccount.Size = New System.Drawing.Size(62, 22)
            Me.chkAllAccount.TabIndex = 13
            Me.chkAllAccount.Text = "Todas"
            '
            'cmdFindAccount2
            '
            Me.cmdFindAccount2.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdFindAccount2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount2.Location = New System.Drawing.Point(290, 95)
            Me.cmdFindAccount2.Name = "cmdFindAccount2"
            Me.cmdFindAccount2.Size = New System.Drawing.Size(24, 21)
            Me.cmdFindAccount2.TabIndex = 12
            Me.cmdFindAccount2.Text = "..."
            Me.cmdFindAccount2.UseVisualStyleBackColor = False
            '
            'txtAuxiliar2
            '
            Me.txtAuxiliar2.Location = New System.Drawing.Point(160, 96)
            Me.txtAuxiliar2.Name = "txtAuxiliar2"
            Me.txtAuxiliar2.Size = New System.Drawing.Size(128, 20)
            Me.txtAuxiliar2.TabIndex = 11
            '
            'txtSub2
            '
            Me.txtSub2.Location = New System.Drawing.Point(136, 96)
            Me.txtSub2.MaxLength = 2
            Me.txtSub2.Name = "txtSub2"
            Me.txtSub2.Size = New System.Drawing.Size(24, 20)
            Me.txtSub2.TabIndex = 10
            '
            'txtGreater2
            '
            Me.txtGreater2.Location = New System.Drawing.Point(112, 96)
            Me.txtGreater2.MaxLength = 2
            Me.txtGreater2.Name = "txtGreater2"
            Me.txtGreater2.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater2.TabIndex = 9
            '
            'txtGoup2
            '
            Me.txtGoup2.Location = New System.Drawing.Point(96, 96)
            Me.txtGoup2.MaxLength = 1
            Me.txtGoup2.Name = "txtGoup2"
            Me.txtGoup2.Size = New System.Drawing.Size(16, 20)
            Me.txtGoup2.TabIndex = 8
            '
            'txtClass2
            '
            Me.txtClass2.Location = New System.Drawing.Point(80, 96)
            Me.txtClass2.MaxLength = 1
            Me.txtClass2.Name = "txtClass2"
            Me.txtClass2.Size = New System.Drawing.Size(16, 20)
            Me.txtClass2.TabIndex = 7
            '
            'cmdFindAccount1
            '
            Me.cmdFindAccount1.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdFindAccount1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount1.Location = New System.Drawing.Point(290, 33)
            Me.cmdFindAccount1.Name = "cmdFindAccount1"
            Me.cmdFindAccount1.Size = New System.Drawing.Size(24, 21)
            Me.cmdFindAccount1.TabIndex = 6
            Me.cmdFindAccount1.Text = "..."
            Me.cmdFindAccount1.UseVisualStyleBackColor = False
            '
            'txtAuxiliar1
            '
            Me.txtAuxiliar1.Location = New System.Drawing.Point(160, 33)
            Me.txtAuxiliar1.Name = "txtAuxiliar1"
            Me.txtAuxiliar1.Size = New System.Drawing.Size(128, 20)
            Me.txtAuxiliar1.TabIndex = 5
            '
            'txtSub1
            '
            Me.txtSub1.Location = New System.Drawing.Point(136, 33)
            Me.txtSub1.MaxLength = 2
            Me.txtSub1.Name = "txtSub1"
            Me.txtSub1.Size = New System.Drawing.Size(24, 20)
            Me.txtSub1.TabIndex = 4
            '
            'txtGreater1
            '
            Me.txtGreater1.Location = New System.Drawing.Point(112, 33)
            Me.txtGreater1.MaxLength = 2
            Me.txtGreater1.Name = "txtGreater1"
            Me.txtGreater1.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater1.TabIndex = 3
            '
            'txtGoup1
            '
            Me.txtGoup1.Location = New System.Drawing.Point(96, 33)
            Me.txtGoup1.MaxLength = 1
            Me.txtGoup1.Name = "txtGoup1"
            Me.txtGoup1.Size = New System.Drawing.Size(16, 20)
            Me.txtGoup1.TabIndex = 2
            '
            'txtClass1
            '
            Me.txtClass1.Location = New System.Drawing.Point(80, 33)
            Me.txtClass1.MaxLength = 1
            Me.txtClass1.Name = "txtClass1"
            Me.txtClass1.Size = New System.Drawing.Size(16, 20)
            Me.txtClass1.TabIndex = 1
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(24, 95)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(35, 13)
            Me.Label3.TabIndex = 1
            Me.Label3.Text = "Hasta"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(24, 33)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(38, 13)
            Me.Label4.TabIndex = 0
            Me.Label4.Text = "Desde"
            '
            'grbRangeThird
            '
            Me.grbRangeThird.Controls.Add(Me.lblThird2)
            Me.grbRangeThird.Controls.Add(Me.lblThird1)
            Me.grbRangeThird.Controls.Add(Me.cmdFindThird2)
            Me.grbRangeThird.Controls.Add(Me.txtThirdParty2)
            Me.grbRangeThird.Controls.Add(Me.cmdFindThird1)
            Me.grbRangeThird.Controls.Add(Me.txtThirdParty1)
            Me.grbRangeThird.Controls.Add(Me.Label5)
            Me.grbRangeThird.Controls.Add(Me.Label6)
            Me.grbRangeThird.Location = New System.Drawing.Point(4, 265)
            Me.grbRangeThird.Name = "grbRangeThird"
            Me.grbRangeThird.Size = New System.Drawing.Size(443, 67)
            Me.grbRangeThird.TabIndex = 2
            Me.grbRangeThird.TabStop = False
            Me.grbRangeThird.Text = "Cambiar"
            '
            'lblThird2
            '
            Me.lblThird2.AutoSize = True
            Me.lblThird2.Location = New System.Drawing.Point(248, 45)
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
            'cmdFindThird2
            '
            Me.cmdFindThird2.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdFindThird2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird2.Location = New System.Drawing.Point(374, 22)
            Me.cmdFindThird2.Name = "cmdFindThird2"
            Me.cmdFindThird2.Size = New System.Drawing.Size(34, 21)
            Me.cmdFindThird2.TabIndex = 19
            Me.cmdFindThird2.Text = "..."
            Me.cmdFindThird2.UseVisualStyleBackColor = False
            '
            'txtThirdParty2
            '
            Me.txtThirdParty2.Location = New System.Drawing.Point(262, 22)
            Me.txtThirdParty2.Name = "txtThirdParty2"
            Me.txtThirdParty2.Size = New System.Drawing.Size(100, 20)
            Me.txtThirdParty2.TabIndex = 18
            '
            'cmdFindThird1
            '
            Me.cmdFindThird1.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdFindThird1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird1.Location = New System.Drawing.Point(184, 21)
            Me.cmdFindThird1.Name = "cmdFindThird1"
            Me.cmdFindThird1.Size = New System.Drawing.Size(32, 21)
            Me.cmdFindThird1.TabIndex = 17
            Me.cmdFindThird1.Text = "..."
            Me.cmdFindThird1.UseVisualStyleBackColor = False
            '
            'txtThirdParty1
            '
            Me.txtThirdParty1.Location = New System.Drawing.Point(78, 23)
            Me.txtThirdParty1.Name = "txtThirdParty1"
            Me.txtThirdParty1.Size = New System.Drawing.Size(100, 20)
            Me.txtThirdParty1.TabIndex = 16
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(24, 26)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(44, 13)
            Me.Label5.TabIndex = 5
            Me.Label5.Text = "Tercero"
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(230, 25)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(23, 13)
            Me.Label6.TabIndex = 5
            Me.Label6.Text = "Por"
            '
            'grTercero
            '
            Me.grTercero.DataMember = ""
            Me.grTercero.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grTercero.Location = New System.Drawing.Point(4, 338)
            Me.grTercero.Name = "grTercero"
            Me.grTercero.Size = New System.Drawing.Size(408, 102)
            Me.grTercero.TabIndex = 3
            Me.grTercero.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grTercero
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "NIT"
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Tercero"
            Me.DataGridTextBoxColumn2.Width = 300
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Id"
            Me.DataGridTextBoxColumn3.Width = 0
            '
            'cmdEliminar
            '
            Me.cmdEliminar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdEliminar.Image = CType(resources.GetObject("cmdEliminar.Image"), System.Drawing.Image)
            Me.cmdEliminar.Location = New System.Drawing.Point(415, 343)
            Me.cmdEliminar.Name = "cmdEliminar"
            Me.cmdEliminar.Size = New System.Drawing.Size(32, 30)
            Me.cmdEliminar.TabIndex = 4
            Me.cmdEliminar.UseVisualStyleBackColor = False
            '
            'cmdAceptar
            '
            Me.cmdAceptar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAceptar.Location = New System.Drawing.Point(372, 454)
            Me.cmdAceptar.Name = "cmdAceptar"
            Me.cmdAceptar.Size = New System.Drawing.Size(75, 21)
            Me.cmdAceptar.TabIndex = 5
            Me.cmdAceptar.Text = "Procesar"
            Me.cmdAceptar.UseVisualStyleBackColor = False
            '
            'frmCambiaNITPay
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.cmdAceptar)
            Me.Controls.Add(Me.cmdEliminar)
            Me.Controls.Add(Me.grTercero)
            Me.Controls.Add(Me.grbRangeThird)
            Me.Controls.Add(Me.grbRangeAccounts)
            Me.Controls.Add(Me.grbRangeDate)
            Me.Name = "frmCambiaNITPay"
            Me.Size = New System.Drawing.Size(515, 509)
            Me.Controls.SetChildIndex(Me.grbRangeDate, 0)
            Me.Controls.SetChildIndex(Me.grbRangeAccounts, 0)
            Me.Controls.SetChildIndex(Me.grbRangeThird, 0)
            Me.Controls.SetChildIndex(Me.grTercero, 0)
            Me.Controls.SetChildIndex(Me.cmdEliminar, 0)
            Me.Controls.SetChildIndex(Me.cmdAceptar, 0)
            Me.grbRangeDate.ResumeLayout(False)
            Me.grbRangeDate.PerformLayout()
            Me.grbRangeAccounts.ResumeLayout(False)
            Me.grbRangeAccounts.PerformLayout()
            Me.grbRangeThird.ResumeLayout(False)
            Me.grbRangeThird.PerformLayout()
            CType(Me.grTercero, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmCambiaNIT_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            datCierre = New Date(intYear, intMonth, intDay)

            dsTercero1 = New DataSet
            Dim tblTercero1 As New DataTable("TempNIT")
            tblTercero1.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblTercero1.Columns.Add("usuario", System.Type.GetType("System.String"))
            dsTercero1.Tables.Add(tblTercero1)

            dsTercero = New DataSet
            Dim tblTercero As New DataTable("tercero")
            tblTercero.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblTercero.Columns.Add("Nombre", System.Type.GetType("System.String"))
            tblTercero.Columns.Add("Nit", System.Type.GetType("System.String"))
            tblTercero.Columns.Add("usuario", System.Type.GetType("System.String"))
            dsTercero.Tables.Add(tblTercero)

            Me.grTercero.DataSource = dsTercero.Tables(0)
            Me.grTercero.TableStyles(0).MappingName = dsTercero.Tables(0).TableName
            Me.grTercero.TableStyles(0).GridColumnStyles(0).MappingName = "Nit"
            Me.grTercero.TableStyles(0).GridColumnStyles(1).MappingName = "Nombre"
            Me.grTercero.TableStyles(0).GridColumnStyles(2).MappingName = "Id"

        End Sub

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

            If intTercero = 0 Then

                MessageBox.Show("Seleccione el tercero por cambiar",
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.txtThirdParty2.Focus()
                Exit Sub

            End If


            If dsTercero.Tables(0).Rows.Count = 0 Then

                MessageBox.Show("Seleccione los terceros a cambiar",
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.txtThirdParty1.Focus()
                Exit Sub

            End If


            If Not Me.chkAllAccount.Checked Then
                If Len(Me.txtClass1.Text) = 0 Or Len(Me.txtClass2.Text) = 0 Then

                    MessageBox.Show("Seleccione el rango de cuentas",
                        "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Me.txtClass1.Focus()
                    Exit Sub

                End If
            End If

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_VerifyDat"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection
            AddParameter("@datFecIni", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFecFin", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@intSI", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter("@usuario", DbType.String, gstrUsuario, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then
                If objParameters.Item(3).value = 1 Then

                    MessageBox.Show("Existe cierre en el período, reviertalo",
                        "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub

                End If
            Else

                MessageBox.Show("Error " & objDatabase.ErrorDescription,
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End If

            objDatabase = Nothing

            '''
            LoadNit()

            Dim strAcc1 As String
            Dim strAcc2 As String

            strAcc1 = Me.txtClass1.Text & Me.txtGoup1.Text & Me.txtGreater1.Text &
                                        Me.txtSub1.Text & Me.txtAuxiliar1.Text

            strAcc2 = Me.txtClass2.Text & Me.txtGoup2.Text & Me.txtGreater2.Text &
                                    Me.txtSub2.Text & Me.txtAuxiliar2.Text

            Dim intAllAccount As Integer = 0
            If Me.chkAllAccount.Checked Then
                intAllAccount = 1
            End If

            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase1.SPName = "sp_CambiaNit"

            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intThird2", DbType.Int32, intTercero, ParameterDirection.Input)
            AddParameter("@strAccount1", DbType.String, strAcc1, ParameterDirection.Input)
            AddParameter("@strAccount2", DbType.String, strAcc2, ParameterDirection.Input)
            AddParameter("@intAllAccount", DbType.Int32, intAllAccount, ParameterDirection.Input)
            AddParameter("@usuario", DbType.String, gstrUsuario, ParameterDirection.Input)
            AddParameter("@datFecIni", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFecFin", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)

            If objDatabase1.ExecuteSP(objParameters) Then

                MessageBox.Show("Cambio realizado",
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Information)

                RaiseEvent Desechar(Me.tagID)
                Me.Dispose()

            Else

                MessageBox.Show("Error " & objDatabase1.ErrorDescription,
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End If

            objDatabase1 = Nothing
            intTercero = 0

        End Sub

        Private Sub LoadNit()

            Dim row As DataRow
            For Each row In dsTercero.Tables(0).Rows

                Dim drNewRow As DataRow = dsTercero1.Tables("TempNIT").NewRow
                drNewRow("ID") = row.Item("ID")
                drNewRow("usuario") = gstrUsuario
                dsTercero1.Tables("TempNIT").Rows.Add(drNewRow)

            Next

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim daTercero As SqlClient.SqlDataAdapter
            Dim objCommInsert As New SqlClient.SqlCommand

            Dim param As SqlParameter
            Dim myTrans As SqlTransaction

            objDatabase.UDLFile =
                System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName

            Dim conString As String = objDatabase.ConnectionString()
            Dim con As New SqlConnection(conString)

            ' items
            daTercero = New SqlClient.SqlDataAdapter
            objCommInsert.Connection = con
            objCommInsert.CommandType = CommandType.StoredProcedure
            objCommInsert.CommandText = "sp_InsertTempNIT"

            daTercero.InsertCommand = objCommInsert

            daTercero.InsertCommand.Parameters.Add _
                ("@Id", System.Data.SqlDbType.Int, 4, "Id")
            daTercero.InsertCommand.Parameters.Add _
                ("@usuario", System.Data.SqlDbType.VarChar, 50, "usuario")

            con.Open()
            myTrans = con.BeginTransaction()

            daTercero.InsertCommand.Transaction = myTrans

            Try

                daTercero.Update(Me.dsTercero1, "TempNIT")
                myTrans.Commit()

            Catch ex As Exception

                myTrans.Rollback()
                MsgBox(ex.Message)

            Finally

                con.Close()

            End Try

            daTercero = Nothing
            objDatabase = Nothing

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

                intTercero = dsclient.Tables(0).Rows(0).Item("Id")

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

            intTercero = mobjThridParty.ID

            mobjThridParty = Nothing
            objfrmSearchT = Nothing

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

                    Dim drNewRow As DataRow = dsTercero.Tables("tercero").NewRow
                    drNewRow("ID") = dsclient.Tables(0).Rows(0).Item("Id")
                    drNewRow("Nombre") = Me.lblThird1.Text
                    drNewRow("Nit") = Me.txtThirdParty1.Text
                    drNewRow("usuario") = gstrUsuario
                    dsTercero.Tables("tercero").Rows.Add(drNewRow)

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

            Dim drNewRow As DataRow = dsTercero.Tables("tercero").NewRow
            drNewRow("ID") = mobjThridParty.ID
            drNewRow("Nombre") = Me.lblThird1.Text
            drNewRow("Nit") = Me.txtThirdParty1.Text
            drNewRow("usuario") = gstrUsuario
            dsTercero.Tables("tercero").Rows.Add(drNewRow)

            mobjThridParty = Nothing
            objfrmSearchT = Nothing

        End Sub

        Private Sub cmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEliminar.Click

            If Me.grTercero.VisibleRowCount > 0 Then

                Dim intTer As Integer
                intTer = Me.grTercero.Item(Me.grTercero.CurrentCell.RowNumber, 2)

                Dim workRow() As DataRow
                workRow = dsTercero.Tables(0).Select("Id='" & intTer & "'")
                workRow(0).Delete()
                workRow = Nothing

            End If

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

        Private Sub txtAuxiliar2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar2.Leave

            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"

            objAccount.AccountCode = Me.txtClass2.Text & Me.txtGoup2.Text &
                                        Me.txtGreater2.Text & Me.txtSub2.Text &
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


        Private Sub grTercero_Navigate(sender As System.Object, ne As System.Windows.Forms.NavigateEventArgs) Handles grTercero.Navigate

        End Sub
        Private Sub Label6_Click(sender As System.Object, e As System.EventArgs) Handles Label6.Click

        End Sub
        Private Sub Label5_Click(sender As System.Object, e As System.EventArgs) Handles Label5.Click

        End Sub
        Private Sub txtThirdParty1_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtThirdParty1.TextChanged

        End Sub
        Private Sub txtThirdParty2_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtThirdParty2.TextChanged

        End Sub
        Private Sub lblThird1_Click(sender As System.Object, e As System.EventArgs) Handles lblThird1.Click

        End Sub
        Private Sub lblThird2_Click(sender As System.Object, e As System.EventArgs) Handles lblThird2.Click

        End Sub
        Private Sub grbRangeThird_Enter(sender As System.Object, e As System.EventArgs) Handles grbRangeThird.Enter

        End Sub
        Private Sub Label4_Click(sender As System.Object, e As System.EventArgs) Handles Label4.Click

        End Sub
        Private Sub Label3_Click(sender As System.Object, e As System.EventArgs) Handles Label3.Click

        End Sub
        Private Sub txtAuxiliar1_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtAuxiliar1.TextChanged

        End Sub
        Private Sub txtAuxiliar2_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtAuxiliar2.TextChanged

        End Sub
        Private Sub lblAccountName1_Click(sender As System.Object, e As System.EventArgs) Handles lblAccountName1.Click

        End Sub
        Private Sub lblAccountName2_Click(sender As System.Object, e As System.EventArgs) Handles lblAccountName2.Click

        End Sub
        Private Sub Label1_Click(sender As System.Object, e As System.EventArgs) Handles Label1.Click

        End Sub
        Private Sub Label2_Click(sender As System.Object, e As System.EventArgs) Handles Label2.Click

        End Sub
        Private Sub dtpInitialDate_ValueChanged(sender As System.Object, e As System.EventArgs) Handles dtpInitialDate.ValueChanged

        End Sub
        Private Sub dtpFinalDate_ValueChanged(sender As System.Object, e As System.EventArgs) Handles dtpFinalDate.ValueChanged

        End Sub
        Private Sub grbRangeDate_Enter(sender As System.Object, e As System.EventArgs) Handles grbRangeDate.Enter

        End Sub
        Private Sub panel3_Paint(sender As System.Object, e As System.Windows.Forms.PaintEventArgs)

        End Sub
        Private Sub panel2_Paint(sender As System.Object, e As System.Windows.Forms.PaintEventArgs)

        End Sub
        Private Sub panel1_Paint(sender As System.Object, e As System.Windows.Forms.PaintEventArgs)

        End Sub
        Private Sub tlbPrincipal_ItemClicked(sender As System.Object, e As System.Windows.Forms.ToolStripItemClickedEventArgs)

        End Sub
        Private Sub lblTituloControl_Click(sender As System.Object, e As System.EventArgs)

        End Sub


    End Class

End Namespace
