Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmDeskubra
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Private frmPrim As frmMain
        Private objParameters As Collection
        Private objParameters7 As Collection
        Private strCityIataCode As String
        Private intTodasCiudades As Integer = 0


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
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents grbtTransaction As System.Windows.Forms.GroupBox
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboAereo As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtIata As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents chkAllIata As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents dtpDatePresentation As System.Windows.Forms.DateTimePicker
        Friend WithEvents grbOption As System.Windows.Forms.GroupBox
        Friend WithEvents optAll As System.Windows.Forms.RadioButton
        Friend WithEvents optRefund As System.Windows.Forms.RadioButton
        Friend WithEvents optDocumentCredit As System.Windows.Forms.RadioButton
        Friend WithEvents chkAccountingComission As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents chkNotes As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents txtInitialBalance As System.Windows.Forms.TextBox
        Friend WithEvents txtRepAnterior As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents cboProducto As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents cboMon As System.Windows.Forms.ComboBox
        Friend WithEvents chkIva As System.Windows.Forms.CheckBox
        Friend WithEvents chkTasa As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
        Friend WithEvents CmbCities As System.Windows.Forms.ComboBox
        Friend WithEvents ChkAllCities As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents txtReporte As System.Windows.Forms.TextBox
        Friend WithEvents optSales As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDeskubra))
        Me.grbtTransaction = New System.Windows.Forms.GroupBox()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.txtReporte = New System.Windows.Forms.TextBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.ChkAllCities = New System.Windows.Forms.CheckBox()
        Me.CmbCities = New System.Windows.Forms.ComboBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.cboMon = New System.Windows.Forms.ComboBox()
        Me.Label8 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.cboProducto = New System.Windows.Forms.ComboBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txtRepAnterior = New System.Windows.Forms.TextBox()
        Me.txtInitialBalance = New System.Windows.Forms.TextBox()
        Me.Label7 = New IntegraMenuUserC.uscLabel()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.chkTasa = New System.Windows.Forms.CheckBox()
        Me.chkIva = New System.Windows.Forms.CheckBox()
        Me.chkAccountingComission = New System.Windows.Forms.CheckBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.dtpDatePresentation = New System.Windows.Forms.DateTimePicker()
        Me.grbOption = New System.Windows.Forms.GroupBox()
        Me.chkNotes = New System.Windows.Forms.RadioButton()
        Me.optDocumentCredit = New System.Windows.Forms.RadioButton()
        Me.optRefund = New System.Windows.Forms.RadioButton()
        Me.optSales = New System.Windows.Forms.RadioButton()
        Me.optAll = New System.Windows.Forms.RadioButton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.txtIata = New System.Windows.Forms.TextBox()
        Me.chkAllIata = New System.Windows.Forms.CheckBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.cboAereo = New System.Windows.Forms.ComboBox()
        Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbtTransaction.SuspendLayout
        Me.GroupBox6.SuspendLayout
        Me.grbPeriod.SuspendLayout
        Me.GroupBox5.SuspendLayout
        Me.GroupBox4.SuspendLayout
        Me.GroupBox3.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.grbOption.SuspendLayout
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
        'grbtTransaction
        '
        Me.grbtTransaction.Controls.Add(Me.GroupBox6)
        Me.grbtTransaction.Controls.Add(Me.grbPeriod)
        Me.grbtTransaction.Controls.Add(Me.GroupBox5)
        Me.grbtTransaction.Controls.Add(Me.GroupBox4)
        Me.grbtTransaction.Controls.Add(Me.Label3)
        Me.grbtTransaction.Controls.Add(Me.cboProducto)
        Me.grbtTransaction.Controls.Add(Me.GroupBox3)
        Me.grbtTransaction.Controls.Add(Me.GroupBox2)
        Me.grbtTransaction.Controls.Add(Me.grbOption)
        Me.grbtTransaction.Controls.Add(Me.GroupBox1)
        Me.grbtTransaction.Controls.Add(Me.Label5)
        Me.grbtTransaction.Controls.Add(Me.cboAereo)
        Me.grbtTransaction.Location = New System.Drawing.Point(5, 66)
        Me.grbtTransaction.Name = "grbtTransaction"
        Me.grbtTransaction.Size = New System.Drawing.Size(501, 374)
        Me.grbtTransaction.TabIndex = 1
        Me.grbtTransaction.TabStop = false
        Me.grbtTransaction.Text = "Selección de Criterios"
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.txtReporte)
        Me.GroupBox6.Controls.Add(Me.Label4)
        Me.GroupBox6.Location = New System.Drawing.Point(221, 119)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(274, 37)
        Me.GroupBox6.TabIndex = 18
        Me.GroupBox6.TabStop = false
        '
        'txtReporte
        '
        Me.txtReporte.Location = New System.Drawing.Point(114, 11)
        Me.txtReporte.MaxLength = 8
        Me.txtReporte.Name = "txtReporte"
        Me.txtReporte.Size = New System.Drawing.Size(150, 20)
        Me.txtReporte.TabIndex = 2
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(16, 15)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(62, 13)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "Reporte No"
        '
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.lblInitial)
        Me.grbPeriod.Controls.Add(Me.lblFinal)
        Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
        Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
        Me.grbPeriod.Location = New System.Drawing.Point(9, 199)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Size = New System.Drawing.Size(206, 104)
        Me.grbPeriod.TabIndex = 3
        Me.grbPeriod.TabStop = false
        Me.grbPeriod.Text = "Período de Ventas"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(16, 37)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(38, 13)
        Me.lblInitial.TabIndex = 4
        Me.lblInitial.Text = "Desde"
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(16, 67)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(35, 13)
        Me.lblFinal.TabIndex = 3
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(72, 67)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(118, 20)
        Me.dtpFinalDate.TabIndex = 1
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(72, 30)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(118, 20)
        Me.dtpInitialDate.TabIndex = 0
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.ChkAllCities)
        Me.GroupBox5.Controls.Add(Me.CmbCities)
        Me.GroupBox5.Location = New System.Drawing.Point(9, 74)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(206, 45)
        Me.GroupBox5.TabIndex = 17
        Me.GroupBox5.TabStop = false
        Me.GroupBox5.Text = "Ciudades"
        '
        'ChkAllCities
        '
        Me.ChkAllCities.AutoSize = true
        Me.ChkAllCities.Checked = true
        Me.ChkAllCities.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkAllCities.Location = New System.Drawing.Point(128, 19)
        Me.ChkAllCities.Name = "ChkAllCities"
        Me.ChkAllCities.Size = New System.Drawing.Size(56, 17)
        Me.ChkAllCities.TabIndex = 1
        Me.ChkAllCities.Text = "Todas"
        '
        'CmbCities
        '
        Me.CmbCities.Location = New System.Drawing.Point(8, 17)
        Me.CmbCities.Name = "CmbCities"
        Me.CmbCities.Size = New System.Drawing.Size(118, 21)
        Me.CmbCities.TabIndex = 0
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.cboMon)
        Me.GroupBox4.Controls.Add(Me.Label8)
        Me.GroupBox4.Location = New System.Drawing.Point(9, 119)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(206, 37)
        Me.GroupBox4.TabIndex = 16
        Me.GroupBox4.TabStop = false
        '
        'cboMon
        '
        Me.cboMon.Location = New System.Drawing.Point(108, 11)
        Me.cboMon.Name = "cboMon"
        Me.cboMon.Size = New System.Drawing.Size(94, 21)
        Me.cboMon.TabIndex = 1
        '
        'Label8
        '
        Me.Label8.AutoSize = true
        Me.Label8.Location = New System.Drawing.Point(16, 15)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(46, 13)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "Moneda"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(18, 51)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(68, 13)
        Me.Label3.TabIndex = 14
        Me.Label3.Text = "Subproducto"
        '
        'cboProducto
        '
        Me.cboProducto.Location = New System.Drawing.Point(117, 48)
        Me.cboProducto.Name = "cboProducto"
        Me.cboProducto.Size = New System.Drawing.Size(374, 21)
        Me.cboProducto.TabIndex = 15
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtRepAnterior)
        Me.GroupBox3.Controls.Add(Me.txtInitialBalance)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Controls.Add(Me.Label6)
        Me.GroupBox3.Location = New System.Drawing.Point(9, 158)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(486, 37)
        Me.GroupBox3.TabIndex = 13
        Me.GroupBox3.TabStop = false
        '
        'txtRepAnterior
        '
        Me.txtRepAnterior.Location = New System.Drawing.Point(326, 10)
        Me.txtRepAnterior.Name = "txtRepAnterior"
        Me.txtRepAnterior.Size = New System.Drawing.Size(150, 20)
        Me.txtRepAnterior.TabIndex = 11
        '
        'txtInitialBalance
        '
        Me.txtInitialBalance.Location = New System.Drawing.Point(108, 12)
        Me.txtInitialBalance.Name = "txtInitialBalance"
        Me.txtInitialBalance.Size = New System.Drawing.Size(94, 20)
        Me.txtInitialBalance.TabIndex = 10
        Me.txtInitialBalance.Text = "0.00"
        Me.txtInitialBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label7
        '
        Me.Label7.AutoSize = true
        Me.Label7.Location = New System.Drawing.Point(224, 15)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(52, 13)
        Me.Label7.TabIndex = 4
        Me.Label7.Text = "del R. No"
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.Location = New System.Drawing.Point(16, 15)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(73, 13)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "Saldo a Favor"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chkTasa)
        Me.GroupBox2.Controls.Add(Me.chkIva)
        Me.GroupBox2.Controls.Add(Me.chkAccountingComission)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.dtpDatePresentation)
        Me.GroupBox2.Location = New System.Drawing.Point(215, 199)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(280, 104)
        Me.GroupBox2.TabIndex = 12
        Me.GroupBox2.TabStop = false
        '
        'chkTasa
        '
        Me.chkTasa.AutoSize = true
        Me.chkTasa.Location = New System.Drawing.Point(120, 37)
        Me.chkTasa.Name = "chkTasa"
        Me.chkTasa.Size = New System.Drawing.Size(101, 17)
        Me.chkTasa.TabIndex = 13
        Me.chkTasa.Text = "Comisiona Tasa"
        '
        'chkIva
        '
        Me.chkIva.AutoSize = true
        Me.chkIva.Location = New System.Drawing.Point(12, 39)
        Me.chkIva.Name = "chkIva"
        Me.chkIva.Size = New System.Drawing.Size(94, 17)
        Me.chkIva.TabIndex = 12
        Me.chkIva.Text = "Comisiona IVA"
        '
        'chkAccountingComission
        '
        Me.chkAccountingComission.AutoSize = true
        Me.chkAccountingComission.Location = New System.Drawing.Point(12, 66)
        Me.chkAccountingComission.Name = "chkAccountingComission"
        Me.chkAccountingComission.Size = New System.Drawing.Size(125, 17)
        Me.chkAccountingComission.TabIndex = 11
        Me.chkAccountingComission.Text = "Contabilizar Comisión"
        '
        'Label1
        '
        Me.Label1.Location = New System.Drawing.Point(8, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(118, 21)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Fecha Presentación"
        '
        'dtpDatePresentation
        '
        Me.dtpDatePresentation.CustomFormat = "dd/MM/yyyy"
        Me.dtpDatePresentation.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDatePresentation.Location = New System.Drawing.Point(160, 15)
        Me.dtpDatePresentation.Name = "dtpDatePresentation"
        Me.dtpDatePresentation.Size = New System.Drawing.Size(110, 20)
        Me.dtpDatePresentation.TabIndex = 6
        '
        'grbOption
        '
        Me.grbOption.Controls.Add(Me.chkNotes)
        Me.grbOption.Controls.Add(Me.optDocumentCredit)
        Me.grbOption.Controls.Add(Me.optRefund)
        Me.grbOption.Controls.Add(Me.optSales)
        Me.grbOption.Controls.Add(Me.optAll)
        Me.grbOption.Location = New System.Drawing.Point(9, 307)
        Me.grbOption.Name = "grbOption"
        Me.grbOption.Size = New System.Drawing.Size(486, 52)
        Me.grbOption.TabIndex = 10
        Me.grbOption.TabStop = false
        Me.grbOption.Text = "Procesar"
        '
        'chkNotes
        '
        Me.chkNotes.AutoSize = true
        Me.chkNotes.Location = New System.Drawing.Point(376, 15)
        Me.chkNotes.Name = "chkNotes"
        Me.chkNotes.Size = New System.Drawing.Size(53, 17)
        Me.chkNotes.TabIndex = 4
        Me.chkNotes.Text = "Notas"
        '
        'optDocumentCredit
        '
        Me.optDocumentCredit.AutoSize = true
        Me.optDocumentCredit.Location = New System.Drawing.Point(248, 15)
        Me.optDocumentCredit.Name = "optDocumentCredit"
        Me.optDocumentCredit.Size = New System.Drawing.Size(121, 17)
        Me.optDocumentCredit.TabIndex = 3
        Me.optDocumentCredit.Text = "Documentos Crédito"
        '
        'optRefund
        '
        Me.optRefund.AutoSize = true
        Me.optRefund.Location = New System.Drawing.Point(152, 15)
        Me.optRefund.Name = "optRefund"
        Me.optRefund.Size = New System.Drawing.Size(83, 17)
        Me.optRefund.TabIndex = 2
        Me.optRefund.Text = "Reembolsos"
        '
        'optSales
        '
        Me.optSales.AutoSize = true
        Me.optSales.Location = New System.Drawing.Point(80, 15)
        Me.optSales.Name = "optSales"
        Me.optSales.Size = New System.Drawing.Size(58, 17)
        Me.optSales.TabIndex = 1
        Me.optSales.Text = "Ventas"
        '
        'optAll
        '
        Me.optAll.AutoSize = true
        Me.optAll.Checked = true
        Me.optAll.Location = New System.Drawing.Point(16, 15)
        Me.optAll.Name = "optAll"
        Me.optAll.Size = New System.Drawing.Size(50, 17)
        Me.optAll.TabIndex = 0
        Me.optAll.TabStop = true
        Me.optAll.Text = "Todo"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtIata)
        Me.GroupBox1.Controls.Add(Me.chkAllIata)
        Me.GroupBox1.Location = New System.Drawing.Point(221, 75)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(272, 45)
        Me.GroupBox1.TabIndex = 7
        Me.GroupBox1.TabStop = false
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(8, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(67, 13)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Código IATA"
        '
        'txtIata
        '
        Me.txtIata.Enabled = false
        Me.txtIata.Location = New System.Drawing.Point(114, 19)
        Me.txtIata.Name = "txtIata"
        Me.txtIata.Size = New System.Drawing.Size(86, 20)
        Me.txtIata.TabIndex = 4
        '
        'chkAllIata
        '
        Me.chkAllIata.AutoSize = true
        Me.chkAllIata.Checked = true
        Me.chkAllIata.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllIata.Location = New System.Drawing.Point(202, 19)
        Me.chkAllIata.Name = "chkAllIata"
        Me.chkAllIata.Size = New System.Drawing.Size(56, 17)
        Me.chkAllIata.TabIndex = 6
        Me.chkAllIata.Text = "Todos"
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(18, 24)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(56, 13)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Proveedor"
        '
        'cboAereo
        '
        Me.cboAereo.DropDownWidth = 300
        Me.cboAereo.Location = New System.Drawing.Point(117, 21)
        Me.cboAereo.Name = "cboAereo"
        Me.cboAereo.Size = New System.Drawing.Size(374, 21)
        Me.cboAereo.TabIndex = 3
        '
        'cmdAccept
        '
        Me.cmdAccept.Location = New System.Drawing.Point(391, 446)
        Me.cmdAccept.Name = "cmdAccept"
        Me.cmdAccept.Size = New System.Drawing.Size(86, 22)
        Me.cmdAccept.TabIndex = 6
        Me.cmdAccept.Text = "Aceptar"
        '
        'frmDeskubra
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.cmdAccept)
        Me.Controls.Add(Me.grbtTransaction)
        Me.Name = "frmDeskubra"
        Me.Size = New System.Drawing.Size(515, 471)
        Me.Controls.SetChildIndex(Me.grbtTransaction, 0)
        Me.Controls.SetChildIndex(Me.cmdAccept, 0)
        Me.grbtTransaction.ResumeLayout(false)
        Me.grbtTransaction.PerformLayout
        Me.GroupBox6.ResumeLayout(false)
        Me.GroupBox6.PerformLayout
        Me.grbPeriod.ResumeLayout(false)
        Me.grbPeriod.PerformLayout
        Me.GroupBox5.ResumeLayout(false)
        Me.GroupBox5.PerformLayout
        Me.GroupBox4.ResumeLayout(false)
        Me.GroupBox4.PerformLayout
        Me.GroupBox3.ResumeLayout(false)
        Me.GroupBox3.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.grbOption.ResumeLayout(false)
        Me.grbOption.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmDeskubra_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSupplier"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@strIataCode", DbType.String, "", ParameterDirection.Input)
            AddParameter("@intDesicion", DbType.Int32, 0, ParameterDirection.Input)

            Dim dsSupplier As DataSet

            If objDatabase.ExecuteSP(objParameters) Then

                dsSupplier = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If

            RemoveHandler cboAereo.SelectedIndexChanged, AddressOf cboAereo_SelectedIndexChanged

            Me.cboAereo.DataSource = dsSupplier.Tables(0)
            Me.cboAereo.DisplayMember = "FirstName"
            Me.cboAereo.ValueMember = "ThirdPartyID"

            AddHandler cboAereo.SelectedIndexChanged, AddressOf cboAereo_SelectedIndexChanged


            objDatabase = Nothing
            dsSupplier = Nothing

            '''''''''''''''''''''''''''''''''''''''''''''''
            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase1.SPName = "sp_GetCoin"

            objParameters = New Collection
            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            Dim dsMon As DataSet

            If objDatabase1.ExecuteSP() Then

                dsMon = objDatabase1.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If

            Me.cboMon.DataSource = dsMon.Tables(0)
            Me.cboMon.DisplayMember = "IATACode"
            Me.cboMon.ValueMember = "IATACode"

            strCityIataCode = ""
            Call ListCities()

        End Sub

        Private Sub ListCities()
            Dim objCity As New Cities.clsCities
            Dim dsCities As New DataSet

            Try
                objCity.UdlFileName = gstrBackOfficeUDLName

                dsCities = objCity.ListByBranch

                Me.CmbCities.DataSource = Nothing
                Me.CmbCities.Items.Clear()
                Me.CmbCities.DataSource = dsCities.Tables(0)
                Me.CmbCities.DisplayMember = "Name"
                Me.CmbCities.ValueMember = "IATACode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCity = Nothing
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
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click

            Dim dsNational As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_Deskubra"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection


            If String.IsNullOrEmpty(cboProducto.Text) Then
                Exit Sub
            End If

            Dim intDec As Integer
            If Me.chkAllIata.Checked Then
                intDec = 0
            Else
                intDec = 1
            End If

            'Dim intCon As Integer
            'If Me.chkAccountingComission.Checked Then
            '  intCon = 1
            'Else
            '  intCon = 0
            'End If

            ''''''''''''''''''''''''''''''''''''''''''''
            Dim intCon As Integer
            If Me.chkAccountingComission.Checked Then

                intCon = 1

                Dim objDatabase7 As New DataBaseCompV2.clsDbOperation
                objDatabase7.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase7.SPName = "sp_GetAeroContab"
                objParameters7 = New Collection
                objDatabase7.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                AddParameter7("@intThirdPartyID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)
                AddParameter7("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
                AddParameter7("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
                AddParameter7("@intTipo", DbType.Int32, 3, ParameterDirection.InputOutput)
                AddParameter7("@strIataCode", DbType.String, Me.txtIata.Text, ParameterDirection.Input)
                AddParameter7("@intDesicion", DbType.Int32, intDec, ParameterDirection.Input)

                If objDatabase7.ExecuteSP(objParameters7) Then

                    Dim intResul As Integer
                    intResul = objParameters7.Item(4).Value()

                    If intResul = 7 Then

                        If MessageBox.Show("Este reporte ya fué contabilizado, desea contabilizar otra vez ?", _
                            "Reportes", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then

                            intCon = 0

                        End If
                    End If
                Else

                    Throw New System.Exception(objDatabase7.ErrorNumber.ToString + _
                        " " + objDatabase7.ErrorDescription)

                End If

            Else
                intCon = 0
            End If
            ''''''''''''''''''''''''''''''''''''''''''







            Dim intComiIva As Integer
            If Me.chkIva.Checked Then
                intComiIva = 1
            Else
                intComiIva = 0
            End If

            Dim intComiTasa As Integer
            If Me.chkTasa.Checked Then
                intComiTasa = 1
            Else
                intComiTasa = 0
            End If

            If Me.ChkAllCities.Checked Then
                strCityIataCode = ""
            Else
                strCityIataCode = Me.CmbCities.SelectedValue
            End If

            AddParameter("@intThirdPartyID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)
            AddParameter("@intProduct", DbType.Int32, Me.cboProducto.SelectedValue, ParameterDirection.Input)
            AddParameter("@strMoneda", DbType.String, Me.cboMon.SelectedValue, ParameterDirection.Input)
            AddParameter("@intComiIva", DbType.Int32, intComiIva, ParameterDirection.Input)
            AddParameter("@intComiTasa", DbType.Int32, intComiTasa, ParameterDirection.Input)
            'AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@strIataCode", DbType.String, Me.txtIata.Text, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@intDesicion", DbType.Int32, intDec, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
            AddParameter("@blnContabilizar", DbType.Int32, intCon, ParameterDirection.InputOutput)
            AddParameter("@gintCompanyID", DbType.Int32, gintCompanyID, ParameterDirection.Input)

            Dim param = New SqlClient.SqlParameter( _
                "@decSaldoAnt", System.Data.SqlDbType.Decimal, 9)
            param.Precision = 18
            param.Scale = 2
            param.Direction = ParameterDirection.Input

            If Len(Me.txtInitialBalance.Text) = 0 Then
                Me.txtInitialBalance.Text = "0.00"
            End If
            param.Value = Me.txtInitialBalance.Text
            objParameters.Add(param)

            AddParameter("@strReportAntNo", DbType.String, Me.txtRepAnterior.Text, ParameterDirection.Input)
            AddParameter("@strOperador", DbType.String, gstrUsuario, ParameterDirection.Input)
            AddParameter("@strReportNo", DbType.String, Me.txtReporte.Text, ParameterDirection.Input)
            AddParameter("@strCityIataCode", DbType.String, strCityIataCode, ParameterDirection.Input)
            AddParameter("@intTodasCiudades", DbType.Int32, intTodasCiudades, ParameterDirection.Input)
            AddParameter("@datPresentaDate", DbType.DateTime, Me.dtpDatePresentation.Value, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsNational = objDatabase.Dataset

                If Me.optAll.Checked Or Me.optSales.Checked Then

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim rptReport1 As New ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                    Dim tbCurrent1 As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load( _
                        Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptDeskubra.rpt")

                    'rptReport.SetParameterValue("ReportNo", Me.txtReporte.Text)
                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsNational.Tables(0))

                    rptReport1 = rptReport.OpenSubreport("rptLiquidacion")
                    tbCurrent1 = rptReport1.Database.Tables(0)
                    tbCurrent1.SetDataSource(dsNational.Tables(1))

                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    objfrmReportView.Tittle = Me.Tittle
                    objfrmReportView.Source = rptReport
                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                End If

                If Me.optAll.Checked Or Me.optRefund.Checked Then

                    ' reembolsos
                    Dim rptReportN As New Integra_Report.Integra_report.ReportDocument
                    Dim rptReportN1 As New ReportDocument
                    Dim tbCurrentN As CrystalDecisions.CrystalReports.Engine.Table
                    Dim tbCurrentN1 As CrystalDecisions.CrystalReports.Engine.Table


                    rptReportN.Load( _
                         Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptDeskubraNota.rpt")


                    tbCurrentN = rptReportN.Database.Tables(0)
                    tbCurrentN.SetDataSource(dsNational.Tables(2))

                    rptReportN1 = rptReportN.OpenSubreport("rptLiquidacion")
                    tbCurrentN1 = rptReportN1.Database.Tables(0)
                    tbCurrentN1.SetDataSource(dsNational.Tables(3))

                    Dim objfrmReportView1 As frmReportView
                    objfrmReportView1 = New frmReportView
                    objfrmReportView1.MdiParent = frmPrim
                    objfrmReportView1.Source = rptReportN
                    objfrmReportView1.Tittle = Me.Tittle
                    objfrmReportView1.Show()
                    objfrmReportView1 = Nothing

                End If

                ' documentos credito
                If Me.optAll.Checked Or Me.optDocumentCredit.Checked Then

                    Dim rptReportCre As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrentCre As CrystalDecisions.CrystalReports.Engine.Table

                    rptReportCre.Load( _
                           Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptCredito.rpt")


                    tbCurrentCre = rptReportCre.Database.Tables(0)
                    tbCurrentCre.SetDataSource(dsNational.Tables(5))

                    Dim objfrmReportView2 As frmReportView
                    objfrmReportView2 = New frmReportView
                    objfrmReportView2.MdiParent = frmPrim
                    objfrmReportView2.Source = rptReportCre
                    objfrmReportView2.Tittle = Me.Tittle
                    objfrmReportView2.Show()
                    objfrmReportView2 = Nothing


                End If


                ' notas abnono y cargo
                If Me.optAll.Checked Or Me.chkNotes.Checked Then


                    Dim rptReportNot As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrentNot As CrystalDecisions.CrystalReports.Engine.Table


                    rptReportNot.Load( _
                           Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptNotaAbo.rpt")


                    tbCurrentNot = rptReportNot.Database.Tables(0)
                    tbCurrentNot.SetDataSource(dsNational.Tables(4))

                    Dim objfrmReportView3 As frmReportView
                    objfrmReportView3 = New frmReportView
                    ' objfrmReportView3.MdiParent = frmPrim
                    objfrmReportView3.Source = rptReportNot
                    objfrmReportView3.Tittle = Me.Tittle
                    objfrmReportView3.Show()
                    objfrmReportView3 = Nothing

                End If

                '' personas con nit
                'If Me.optAll.Checked Then

                '    Dim rptReportPer  As New Integra_Report.Integra_report.ReportDocument
                '    Dim tbCurrentPer As CrystalDecisions.CrystalReports.Engine.Table

                '    'rptReportNot.Load("..\AerialReports\rptNotaAbo.rpt")

                '    rptReportPer.Load( _
                '           Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptNitPerson.rpt")


                '    tbCurrentPer = rptReportPer.Database.Tables(0)
                '    tbCurrentPer.SetDataSource(dsNational.Tables(6))

                '    Dim objfrmReportView7 As frmReportView
                '    objfrmReportView7 = New frmReportView
                '    objfrmReportView7.MdiParent = frmPrim
                '    objfrmReportView7.Source = rptReportPer
                '    objfrmReportView7.Show()
                '    objfrmReportView7 = Nothing

                'End If


                If Me.chkAccountingComission.Checked Then

                    If objParameters.Item(12).value() = 1 Then

                        MsgBox("Se creó el documento tipo Reporte número: RD" & _
                           Me.txtReporte.Text)


                    ElseIf objParameters.Item(12).value() = 9 Then

                        MsgBox("No se contabilizó, movimiento descuadrado, revise el concepto de comisión")

                    ElseIf objParameters.Item(12).value() = 8 Then

                        MsgBox("No se contabilizó, transacción rechazada por el servidor")

                    End If

                End If

            Else

                MsgBox("Error al generar el reporte " + objDatabase.ErrorNumber.ToString + _
                       objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

        End Sub

        Private Function AddParameter7(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters7.Add(oParam)

        End Function

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub chkAllIata_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllIata.CheckedChanged

            If Me.chkAllIata.Checked Then
                Me.txtIata.Enabled = False
            Else
                Me.txtIata.Enabled = True
                Me.txtIata.Focus()
            End If

        End Sub

        Private Sub txtInitialBalance_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtInitialBalance.LostFocus

            If Me.txtInitialBalance.Text.Length > 0 Then

                Try
                    txtInitialBalance.Text = Format(CDec(txtInitialBalance.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtInitialBalance.Text = "0.00"
                    Me.txtInitialBalance.Focus()
                End Try

            End If

        End Sub

        Private Sub cboAereo_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboAereo.SelectedIndexChanged

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSubproductSupplier"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection
            AddParameter("@ThirdPartyID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)
            AddParameter("@intVoucher", DbType.Int32, 1, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsAuxiliar As DataSet
                dsAuxiliar = objDatabase.Dataset

                Me.cboProducto.DataSource = dsAuxiliar.Tables(0)
                Me.cboProducto.DisplayMember = "Description"
                Me.cboProducto.ValueMember = "Id"

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If

        End Sub

        Private Sub ChkAllCities_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkAllCities.CheckedChanged
            If Me.ChkAllCities.Checked = True Then
                intTodasCiudades = 1
                Me.CmbCities.Enabled = False
            Else
                Me.CmbCities.Enabled = True
                intTodasCiudades = 0
            End If
        End Sub

        Private Sub txtInitialBalance_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtInitialBalance.TextChanged

        End Sub

        Private Sub Label4_Click(sender As System.Object, e As System.EventArgs) Handles Label4.Click

        End Sub
    End Class

End Namespace

