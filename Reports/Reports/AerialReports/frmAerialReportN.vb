Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmAerialReportN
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
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents grbtTransaction As System.Windows.Forms.GroupBox
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblFinal As IntegraMenuUserC.uscLabel
        Friend WithEvents lblInitial As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboAereo As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtIata As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkAllIata As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents dtpDatePresentation As System.Windows.Forms.DateTimePicker
        Friend WithEvents grbOption As System.Windows.Forms.GroupBox
        Friend WithEvents optAll As System.Windows.Forms.RadioButton
        Friend WithEvents optSales As System.Windows.Forms.RadioButton
        Friend WithEvents optRefund As System.Windows.Forms.RadioButton
        Friend WithEvents optDocumentCredit As System.Windows.Forms.RadioButton
        Friend WithEvents chkAccountingComission As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents chkNotes As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtInitialBalance As System.Windows.Forms.TextBox
        Friend WithEvents txtReporte As System.Windows.Forms.TextBox
        Friend WithEvents txtRepAnterior As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents cboStockSpecial As System.Windows.Forms.ComboBox
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkAllStock As System.Windows.Forms.CheckBox
        Friend WithEvents chkSinStock As System.Windows.Forms.CheckBox
        Friend WithEvents cmdRT As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
        Friend WithEvents CmbCities As System.Windows.Forms.ComboBox
        Friend WithEvents ChkAllCities As System.Windows.Forms.CheckBox
        Friend WithEvents chkSatena As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAerialReportN))
        Me.grbtTransaction = New System.Windows.Forms.GroupBox()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.ChkAllCities = New System.Windows.Forms.CheckBox()
        Me.CmbCities = New System.Windows.Forms.ComboBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.chkSinStock = New System.Windows.Forms.CheckBox()
        Me.chkAllStock = New System.Windows.Forms.CheckBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.cboStockSpecial = New System.Windows.Forms.ComboBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txtRepAnterior = New System.Windows.Forms.TextBox()
        Me.txtInitialBalance = New System.Windows.Forms.TextBox()
        Me.Label7 = New IntegraMenuUserC.uscLabel()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.txtReporte = New System.Windows.Forms.TextBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.chkSatena = New System.Windows.Forms.CheckBox()
        Me.chkAccountingComission = New System.Windows.Forms.CheckBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.dtpDatePresentation = New System.Windows.Forms.DateTimePicker()
        Me.grbOption = New System.Windows.Forms.GroupBox()
        Me.cmdRT = New IntegraMenuUserC.uscIntegraBoton()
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
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbtTransaction.SuspendLayout
        Me.GroupBox5.SuspendLayout
        Me.GroupBox4.SuspendLayout
        Me.GroupBox3.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.grbOption.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.grbPeriod.SuspendLayout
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
        Me.grbtTransaction.Controls.Add(Me.GroupBox5)
        Me.grbtTransaction.Controls.Add(Me.GroupBox4)
        Me.grbtTransaction.Controls.Add(Me.GroupBox3)
        Me.grbtTransaction.Controls.Add(Me.GroupBox2)
        Me.grbtTransaction.Controls.Add(Me.grbOption)
        Me.grbtTransaction.Controls.Add(Me.GroupBox1)
        Me.grbtTransaction.Controls.Add(Me.Label5)
        Me.grbtTransaction.Controls.Add(Me.cboAereo)
        Me.grbtTransaction.Location = New System.Drawing.Point(9, 113)
        Me.grbtTransaction.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbtTransaction.Name = "grbtTransaction"
        Me.grbtTransaction.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbtTransaction.Size = New System.Drawing.Size(941, 659)
        Me.grbtTransaction.TabIndex = 1
        Me.grbtTransaction.TabStop = false
        Me.grbtTransaction.Text = "Selección de Criterios"
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.ChkAllCities)
        Me.GroupBox5.Controls.Add(Me.CmbCities)
        Me.GroupBox5.Location = New System.Drawing.Point(26, 151)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox5.Size = New System.Drawing.Size(367, 81)
        Me.GroupBox5.TabIndex = 15
        Me.GroupBox5.TabStop = false
        Me.GroupBox5.Text = "Ciudades"
        '
        'ChkAllCities
        '
        Me.ChkAllCities.Checked = true
        Me.ChkAllCities.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkAllCities.Location = New System.Drawing.Point(249, 28)
        Me.ChkAllCities.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.ChkAllCities.Name = "ChkAllCities"
        Me.ChkAllCities.Size = New System.Drawing.Size(103, 28)
        Me.ChkAllCities.TabIndex = 1
        Me.ChkAllCities.Text = "Todas"
        '
        'CmbCities
        '
        Me.CmbCities.Location = New System.Drawing.Point(15, 30)
        Me.CmbCities.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.CmbCities.Name = "CmbCities"
        Me.CmbCities.Size = New System.Drawing.Size(217, 32)
        Me.CmbCities.TabIndex = 0
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.chkSinStock)
        Me.GroupBox4.Controls.Add(Me.chkAllStock)
        Me.GroupBox4.Controls.Add(Me.Label3)
        Me.GroupBox4.Controls.Add(Me.cboStockSpecial)
        Me.GroupBox4.Location = New System.Drawing.Point(26, 68)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox4.Size = New System.Drawing.Size(902, 68)
        Me.GroupBox4.TabIndex = 14
        Me.GroupBox4.TabStop = false
        '
        'chkSinStock
        '
        Me.chkSinStock.Location = New System.Drawing.Point(689, 20)
        Me.chkSinStock.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.chkSinStock.Name = "chkSinStock"
        Me.chkSinStock.Size = New System.Drawing.Size(132, 41)
        Me.chkSinStock.TabIndex = 3
        Me.chkSinStock.Text = "Sin S.E."
        '
        'chkAllStock
        '
        Me.chkAllStock.Checked = true
        Me.chkAllStock.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllStock.Location = New System.Drawing.Point(587, 20)
        Me.chkAllStock.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.chkAllStock.Name = "chkAllStock"
        Me.chkAllStock.Size = New System.Drawing.Size(117, 41)
        Me.chkAllStock.TabIndex = 2
        Me.chkAllStock.Text = "Todos"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(29, 28)
        Me.Label3.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(186, 25)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Solo Stock Especial"
        '
        'cboStockSpecial
        '
        Me.cboStockSpecial.Enabled = false
        Me.cboStockSpecial.Location = New System.Drawing.Point(235, 20)
        Me.cboStockSpecial.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboStockSpecial.Name = "cboStockSpecial"
        Me.cboStockSpecial.Size = New System.Drawing.Size(319, 32)
        Me.cboStockSpecial.TabIndex = 0
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtRepAnterior)
        Me.GroupBox3.Controls.Add(Me.txtInitialBalance)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Controls.Add(Me.Label6)
        Me.GroupBox3.Controls.Add(Me.txtReporte)
        Me.GroupBox3.Controls.Add(Me.Label4)
        Me.GroupBox3.Location = New System.Drawing.Point(26, 227)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox3.Size = New System.Drawing.Size(902, 76)
        Me.GroupBox3.TabIndex = 13
        Me.GroupBox3.TabStop = false
        '
        'txtRepAnterior
        '
        Me.txtRepAnterior.Location = New System.Drawing.Point(719, 22)
        Me.txtRepAnterior.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtRepAnterior.Name = "txtRepAnterior"
        Me.txtRepAnterior.Size = New System.Drawing.Size(99, 29)
        Me.txtRepAnterior.TabIndex = 11
        '
        'txtInitialBalance
        '
        Me.txtInitialBalance.Location = New System.Drawing.Point(411, 22)
        Me.txtInitialBalance.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtInitialBalance.Name = "txtInitialBalance"
        Me.txtInitialBalance.Size = New System.Drawing.Size(180, 29)
        Me.txtInitialBalance.TabIndex = 10
        Me.txtInitialBalance.Text = "0"
        Me.txtInitialBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label7
        '
        Me.Label7.AutoSize = true
        Me.Label7.Location = New System.Drawing.Point(601, 28)
        Me.Label7.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(91, 25)
        Me.Label7.TabIndex = 4
        Me.Label7.Text = "del R. No"
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.Location = New System.Drawing.Point(279, 28)
        Me.Label6.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(134, 25)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "Saldo a Favor"
        '
        'txtReporte
        '
        Me.txtReporte.Location = New System.Drawing.Point(161, 22)
        Me.txtReporte.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtReporte.MaxLength = 8
        Me.txtReporte.Name = "txtReporte"
        Me.txtReporte.Size = New System.Drawing.Size(85, 29)
        Me.txtReporte.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(29, 28)
        Me.Label4.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(110, 25)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Reporte No"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chkSatena)
        Me.GroupBox2.Controls.Add(Me.chkAccountingComission)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.dtpDatePresentation)
        Me.GroupBox2.Location = New System.Drawing.Point(425, 310)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox2.Size = New System.Drawing.Size(502, 192)
        Me.GroupBox2.TabIndex = 12
        Me.GroupBox2.TabStop = false
        '
        'chkSatena
        '
        Me.chkSatena.AutoSize = true
        Me.chkSatena.Location = New System.Drawing.Point(15, 137)
        Me.chkSatena.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.chkSatena.Name = "chkSatena"
        Me.chkSatena.Size = New System.Drawing.Size(197, 29)
        Me.chkSatena.TabIndex = 12
        Me.chkSatena.Text = "Formato SATENA"
        '
        'chkAccountingComission
        '
        Me.chkAccountingComission.AutoSize = true
        Me.chkAccountingComission.Location = New System.Drawing.Point(15, 96)
        Me.chkAccountingComission.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.chkAccountingComission.Name = "chkAccountingComission"
        Me.chkAccountingComission.Size = New System.Drawing.Size(228, 29)
        Me.chkAccountingComission.TabIndex = 11
        Me.chkAccountingComission.Text = "Contabilizar Comisión"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(15, 42)
        Me.Label1.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(186, 25)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Fecha Presentación"
        '
        'dtpDatePresentation
        '
        Me.dtpDatePresentation.CustomFormat = "dd/MM/yyyy"
        Me.dtpDatePresentation.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDatePresentation.Location = New System.Drawing.Point(231, 41)
        Me.dtpDatePresentation.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.dtpDatePresentation.Name = "dtpDatePresentation"
        Me.dtpDatePresentation.Size = New System.Drawing.Size(187, 29)
        Me.dtpDatePresentation.TabIndex = 6
        '
        'grbOption
        '
        Me.grbOption.Controls.Add(Me.cmdRT)
        Me.grbOption.Controls.Add(Me.chkNotes)
        Me.grbOption.Controls.Add(Me.optDocumentCredit)
        Me.grbOption.Controls.Add(Me.optRefund)
        Me.grbOption.Controls.Add(Me.optSales)
        Me.grbOption.Controls.Add(Me.optAll)
        Me.grbOption.Location = New System.Drawing.Point(26, 513)
        Me.grbOption.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbOption.Name = "grbOption"
        Me.grbOption.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbOption.Size = New System.Drawing.Size(902, 127)
        Me.grbOption.TabIndex = 10
        Me.grbOption.TabStop = false
        Me.grbOption.Text = "Procesar"
        '
        'cmdRT
        '
        Me.cmdRT.Location = New System.Drawing.Point(469, 68)
        Me.cmdRT.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdRT.Name = "cmdRT"
        Me.cmdRT.Size = New System.Drawing.Size(88, 48)
        Me.cmdRT.TabIndex = 5
        Me.cmdRT.Text = "RT"
        '
        'chkNotes
        '
        Me.chkNotes.AutoSize = true
        Me.chkNotes.Location = New System.Drawing.Point(755, 28)
        Me.chkNotes.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.chkNotes.Name = "chkNotes"
        Me.chkNotes.Size = New System.Drawing.Size(88, 29)
        Me.chkNotes.TabIndex = 4
        Me.chkNotes.Text = "Notas"
        '
        'optDocumentCredit
        '
        Me.optDocumentCredit.AutoSize = true
        Me.optDocumentCredit.Location = New System.Drawing.Point(469, 28)
        Me.optDocumentCredit.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.optDocumentCredit.Name = "optDocumentCredit"
        Me.optDocumentCredit.Size = New System.Drawing.Size(215, 29)
        Me.optDocumentCredit.TabIndex = 3
        Me.optDocumentCredit.Text = "Documentos Crédito"
        '
        'optRefund
        '
        Me.optRefund.AutoSize = true
        Me.optRefund.Location = New System.Drawing.Point(293, 28)
        Me.optRefund.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.optRefund.Name = "optRefund"
        Me.optRefund.Size = New System.Drawing.Size(145, 29)
        Me.optRefund.TabIndex = 2
        Me.optRefund.Text = "Reembolsos"
        '
        'optSales
        '
        Me.optSales.AutoSize = true
        Me.optSales.Location = New System.Drawing.Point(161, 28)
        Me.optSales.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.optSales.Name = "optSales"
        Me.optSales.Size = New System.Drawing.Size(99, 29)
        Me.optSales.TabIndex = 1
        Me.optSales.Text = "Ventas"
        '
        'optAll
        '
        Me.optAll.AutoSize = true
        Me.optAll.Checked = true
        Me.optAll.Location = New System.Drawing.Point(29, 28)
        Me.optAll.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.optAll.Name = "optAll"
        Me.optAll.Size = New System.Drawing.Size(83, 29)
        Me.optAll.TabIndex = 0
        Me.optAll.TabStop = true
        Me.optAll.Text = "Todo"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtIata)
        Me.GroupBox1.Controls.Add(Me.chkAllIata)
        Me.GroupBox1.Location = New System.Drawing.Point(411, 151)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(517, 81)
        Me.GroupBox1.TabIndex = 7
        Me.GroupBox1.TabStop = false
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(15, 28)
        Me.Label2.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(126, 25)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Código IATA"
        '
        'txtIata
        '
        Me.txtIata.Enabled = false
        Me.txtIata.Location = New System.Drawing.Point(147, 30)
        Me.txtIata.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtIata.Name = "txtIata"
        Me.txtIata.Size = New System.Drawing.Size(173, 29)
        Me.txtIata.TabIndex = 4
        '
        'chkAllIata
        '
        Me.chkAllIata.Checked = true
        Me.chkAllIata.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllIata.Location = New System.Drawing.Point(352, 28)
        Me.chkAllIata.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.chkAllIata.Name = "chkAllIata"
        Me.chkAllIata.Size = New System.Drawing.Size(123, 28)
        Me.chkAllIata.TabIndex = 6
        Me.chkAllIata.Text = "Todos"
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(26, 33)
        Me.Label5.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(95, 25)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Aerolinea"
        '
        'cboAereo
        '
        Me.cboAereo.DropDownWidth = 300
        Me.cboAereo.Location = New System.Drawing.Point(158, 28)
        Me.cboAereo.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboAereo.Name = "cboAereo"
        Me.cboAereo.Size = New System.Drawing.Size(767, 32)
        Me.cboAereo.TabIndex = 3
        '
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.lblInitial)
        Me.grbPeriod.Controls.Add(Me.lblFinal)
        Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
        Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
        Me.grbPeriod.Location = New System.Drawing.Point(37, 423)
        Me.grbPeriod.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbPeriod.Size = New System.Drawing.Size(383, 192)
        Me.grbPeriod.TabIndex = 3
        Me.grbPeriod.TabStop = false
        Me.grbPeriod.Text = "Período de Ventas"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(29, 68)
        Me.lblInitial.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(69, 25)
        Me.lblInitial.TabIndex = 4
        Me.lblInitial.Text = "Desde"
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(29, 124)
        Me.lblFinal.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(63, 25)
        Me.lblFinal.TabIndex = 3
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(132, 124)
        Me.dtpFinalDate.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(158, 29)
        Me.dtpFinalDate.TabIndex = 1
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(132, 55)
        Me.dtpInitialDate.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(158, 29)
        Me.dtpInitialDate.TabIndex = 0
        '
        'cmdAccept
        '
        Me.cmdAccept.Location = New System.Drawing.Point(772, 783)
        Me.cmdAccept.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdAccept.Name = "cmdAccept"
        Me.cmdAccept.Size = New System.Drawing.Size(147, 41)
        Me.cmdAccept.TabIndex = 6
        Me.cmdAccept.Text = "Aceptar"
        '
        'frmAerialReportN
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11!, 24!)
        Me.Controls.Add(Me.cmdAccept)
        Me.Controls.Add(Me.grbPeriod)
        Me.Controls.Add(Me.grbtTransaction)
        Me.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Name = "frmAerialReportN"
        Me.Size = New System.Drawing.Size(988, 870)
        Me.Controls.SetChildIndex(Me.grbtTransaction, 0)
        Me.Controls.SetChildIndex(Me.grbPeriod, 0)
        Me.Controls.SetChildIndex(Me.cmdAccept, 0)
        Me.grbtTransaction.ResumeLayout(false)
        Me.grbtTransaction.PerformLayout
        Me.GroupBox5.ResumeLayout(false)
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
        Me.grbPeriod.ResumeLayout(false)
        Me.grbPeriod.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmAerialReportN_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            Me.cboAereo.DataSource = dsSupplier.Tables(0)
            Me.cboAereo.DisplayMember = "FirstName"
            Me.cboAereo.ValueMember = "ThirdPartyID"

            objDatabase = Nothing
            dsSupplier = Nothing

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

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click

            Dim dsNational As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName

            If Me.chkSatena.Checked Then
                objDatabase.SPName = "sp_AerialReportNSatena"
            Else
                objDatabase.SPName = "sp_AerialReportNational"
            End If

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            Dim intDec As Integer
            If Me.chkAllIata.Checked Then
                intDec = 0
            Else
                intDec = 1
            End If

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
                AddParameter7("@intTipo", DbType.Int32, 1, ParameterDirection.InputOutput)
                AddParameter7("@strIataCode", DbType.String, Me.txtIata.Text, ParameterDirection.Input)
                AddParameter7("@intDesicion", DbType.Int32, intDec, ParameterDirection.Input)

                If objDatabase7.ExecuteSP(objParameters7) Then

                    Dim intResul As Integer
                    intResul = objParameters7.Item(4).Value()

                    If intResul = 7 Then

                        If MessageBox.Show("Este reporte ya fué contabilizado, desea contabilizar otra vez ?",
                            "Reportes", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then

                            intCon = 0

                        End If
                    End If
                Else

                    Throw New System.Exception(objDatabase7.ErrorNumber.ToString +
                        " " + objDatabase7.ErrorDescription)

                End If

            Else
                intCon = 0
            End If
            ''''''''''''''''''''''''''''''''''''''''''

            If intCon = 1 Then
                If ClosingContable(Me.dtpDatePresentation.Value) = False Then
                    MessageBox.Show("No se puede contabilizar el reporte hay Cierre Contable, Solo se genera el reporte",
                              "Reporte Nacional", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    intCon = 0
                End If
            End If

            Dim intStock As Integer
            If Me.chkAllStock.Checked Then
                intStock = 0
            Else
                intStock = Me.cboStockSpecial.SelectedValue
            End If

            Dim intSinStock As Integer = 0
            If Me.chkSinStock.Checked Then
                intSinStock = 1
            End If

            If Me.ChkAllCities.Checked Then
                strCityIataCode = ""
            Else
                strCityIataCode = Me.CmbCities.SelectedValue
            End If

            AddParameter("@intThirdPartyID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)
            'AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            ' ahora pasa la oficina local en la misma variable que antes era oficina
            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)

            AddParameter("@strIataCode", DbType.String, Me.txtIata.Text, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@intDesicion", DbType.Int32, intDec, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
            AddParameter("@blnContabilizar", DbType.Int32, intCon, ParameterDirection.InputOutput)
            AddParameter("@gintCompanyID", DbType.Int32, gintCompanyID, ParameterDirection.Input)

            Dim param = New SqlClient.SqlParameter(
                "@decSaldoAnt", System.Data.SqlDbType.Decimal, 9)
            param.Precision = 18
            param.Scale = 2
            param.Direction = ParameterDirection.Input

            If Len(Me.txtInitialBalance.Text) = 0 Then
                Me.txtInitialBalance.Text = 0
            End If
            param.Value = Me.txtInitialBalance.Text
            objParameters.Add(param)

            AddParameter("@strReportAntNo", DbType.String, Me.txtRepAnterior.Text, ParameterDirection.Input)
            AddParameter("@strOperador", DbType.String, gstrUsuario, ParameterDirection.Input)
            AddParameter("@gintStockSpecial", DbType.Int32, intStock, ParameterDirection.Input)
            AddParameter("@gintSinStock", DbType.Int32, intSinStock, ParameterDirection.Input)
            AddParameter("@strReportNo", DbType.String, Me.txtReporte.Text, ParameterDirection.Input)
            AddParameter("@strCityIataCode", DbType.String, strCityIataCode, ParameterDirection.Input)
            AddParameter("@intTodasCiudades", DbType.Int32, intTodasCiudades, ParameterDirection.Input)


            If objDatabase.ExecuteSP(objParameters) Then

                dsNational = objDatabase.Dataset

                If Me.optAll.Checked Or Me.optSales.Checked Then

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim rptReport1 As New ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                    Dim tbCurrent1 As CrystalDecisions.CrystalReports.Engine.Table

                    'rptReport.Load("..\AerialReports\rptAerialN.rpt")

                    rptReport.Load(
                        Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptAerialN.rpt")

                    rptReport.SetParameterValue("ReportNo", Me.txtReporte.Text)
                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsNational.Tables(0))

                    rptReport1 = rptReport.OpenSubreport("rptLiquidacion")
                    tbCurrent1 = rptReport1.Database.Tables(0)
                    tbCurrent1.SetDataSource(dsNational.Tables(1))

                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    'objfrmReportView.Tittle = me.tittle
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

                    'rptReportN.Load("..\AerialReports\rptAerialNota.rpt")

                    rptReportN.Load(
                         Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptAerialNota.rpt")


                    tbCurrentN = rptReportN.Database.Tables(0)
                    tbCurrentN.SetDataSource(dsNational.Tables(2))

                    rptReportN1 = rptReportN.OpenSubreport("rptLiquidacion")
                    tbCurrentN1 = rptReportN1.Database.Tables(0)
                    tbCurrentN1.SetDataSource(dsNational.Tables(3))

                    Dim objfrmReportView1 As frmReportView
                    objfrmReportView1 = New frmReportView
                    ' objfrmReportView1.MdiParent = frmPrim
                    objfrmReportView1.Source = rptReportN
                    objfrmReportView1.Show()
                    objfrmReportView1 = Nothing

                End If

                ' documentos credito
                If Me.optAll.Checked Or Me.optDocumentCredit.Checked Then

                    Dim rptReportCre As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrentCre As CrystalDecisions.CrystalReports.Engine.Table

                    'rptReportCre.Load("..\AerialReports\rptCredito.rpt")

                    rptReportCre.Load(
                           Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptCredito.rpt")


                    tbCurrentCre = rptReportCre.Database.Tables(0)
                    tbCurrentCre.SetDataSource(dsNational.Tables(5))

                    Dim objfrmReportView2 As frmReportView
                    objfrmReportView2 = New frmReportView
                    ' objfrmReportView2.MdiParent = frmPrim
                    objfrmReportView2.Source = rptReportCre
                    objfrmReportView2.Show()
                    objfrmReportView2 = Nothing

                End If


                ' notas abnono y cargo
                If Me.optAll.Checked Or Me.chkNotes.Checked Then


                    Dim rptReportNot As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrentNot As CrystalDecisions.CrystalReports.Engine.Table

                    'rptReportNot.Load("..\AerialReports\rptNotaAbo.rpt")

                    rptReportNot.Load(
                           Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptNotaAbo.rpt")


                    tbCurrentNot = rptReportNot.Database.Tables(0)
                    tbCurrentNot.SetDataSource(dsNational.Tables(4))

                    Dim objfrmReportView3 As frmReportView
                    objfrmReportView3 = New frmReportView
                    ' objfrmReportView3.MdiParent = frmPrim
                    objfrmReportView3.Source = rptReportNot
                    objfrmReportView3.Show()
                    objfrmReportView3 = Nothing

                End If

                ' personas con nit
                If Me.optAll.Checked Then

                    Dim rptReportPer As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrentPer As CrystalDecisions.CrystalReports.Engine.Table

                    'rptReportNot.Load("..\AerialReports\rptNotaAbo.rpt")

                    rptReportPer.Load(
                           Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptNitPerson.rpt")


                    tbCurrentPer = rptReportPer.Database.Tables(0)
                    tbCurrentPer.SetDataSource(dsNational.Tables(6))

                    Dim objfrmReportView7 As frmReportView
                    objfrmReportView7 = New frmReportView
                    ' objfrmReportView7.MdiParent = frmPrim
                    objfrmReportView7.Source = rptReportPer
                    objfrmReportView7.Show()
                    objfrmReportView7 = Nothing

                End If


                If Me.chkAccountingComission.Checked Then

                    If objParameters.Item(8).value() = 1 Then

                        Dim objAuditoria As LogAuditoria.clsLog
                        objAuditoria = New LogAuditoria.clsLog
                        objAuditoria.DocumentValue = Me.txtReporte.Text
                        objAuditoria.TypeCode = 183
                        objAuditoria.User = gstrUsuario
                        objAuditoria.UdlFileName = gstrBackOfficeUDLName
                        objAuditoria.Save()

                        MsgBox("Se creó el documento tipo Reporte número: RN" &
                            Me.txtReporte.Text)


                    ElseIf objParameters.Item(8).value() = 9 Then

                        MsgBox("No se contabilizó, movimiento descuadrado, revise el concepto de comisión")

                    ElseIf objParameters.Item(8).value() = 8 Then

                        MsgBox("No se contabilizó, transacción rechazada por el servidor")

                    End If

                End If

            Else

                MsgBox("Error al generar el reporte " + objDatabase.ErrorNumber.ToString +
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
                Me.txtIata.Text = ""
            Else
                Me.txtIata.Enabled = True
                Me.txtIata.Focus()
            End If

        End Sub

        Private Sub txtInitialBalance_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtInitialBalance.TextChanged
            If Me.txtInitialBalance.Text.Length > 0 Then

                Format(CDec(txtInitialBalance.Text), "###,###,###.00")

            End If
        End Sub

        Private Sub chkAllStock_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllStock.CheckedChanged

            If Me.chkAllStock.Checked Then
                Me.cboStockSpecial.Enabled = False
                Me.chkSinStock.Checked = False
                Me.chkSinStock.Enabled = True
            Else
                Me.chkSinStock.Checked = False
                Me.chkSinStock.Enabled = False
                '''''
                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetStockSpecial"

                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                AddParameter("@intSupplierID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)
                AddParameter("@intTravelAgenciesID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)

                Dim dsStockSpecial As DataSet

                If objDatabase.ExecuteSP(objParameters) Then

                    dsStockSpecial = objDatabase.Dataset

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                        " " + objDatabase.ErrorDescription)

                End If

                Me.cboStockSpecial.DataSource = dsStockSpecial.Tables(0)
                Me.cboStockSpecial.DisplayMember = "Name"
                Me.cboStockSpecial.ValueMember = "ID"

                objDatabase = Nothing
                dsStockSpecial = Nothing

                '''''

                Me.cboStockSpecial.Enabled = True
                Me.cboStockSpecial.Focus()
            End If


        End Sub

        Private Sub txtInitialBalance_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtInitialBalance.LostFocus
            'rodolfo
            txtInitialBalance.Text = Format(Val(txtInitialBalance.Text), "###,###,###.00") 'Modificacion rfa
        End Sub

        Private Sub cmdRT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRT.Click

            Dim dsNational As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ImpreRT1"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            Dim intDec As Integer
            If Me.chkAllIata.Checked Then
                intDec = 0
            Else
                intDec = 1
            End If

            AddParameter("@intThirdPartyID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)
            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@strIataCode", DbType.String, Me.txtIata.Text, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
            AddParameter("@intDesicion", DbType.Int32, intDec, ParameterDirection.Input)
            AddParameter("@strReportNo", DbType.String, Me.txtReporte.Text, ParameterDirection.Input)
            AddParameter("@strReportTipo", DbType.String, "N", ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsNational = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(
                    Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\rptRT1.rpt")

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsNational.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
                objfrmReportView = Nothing

            Else

                MsgBox("Error al generar el reporte " + objDatabase.ErrorNumber.ToString + _
                       objDatabase.ErrorDescription)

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
    End Class
End Namespace


