Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports Integra_Report
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Notes
    Public Class frmGuaranteeChargeNotes
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private objParameters As Collection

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
        Friend WithEvents grGeneral As System.Windows.Forms.GroupBox
        Friend WithEvents txtnmSupplier As System.Windows.Forms.TextBox
        Friend WithEvents btnFindSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblSupplierA As System.Windows.Forms.Label
        Friend WithEvents lblTypeProduct As System.Windows.Forms.Label
        Friend WithEvents cboTypeProduct As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents cboCoin As System.Windows.Forms.ComboBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtVlrTasa As System.Windows.Forms.TextBox
        Friend WithEvents txtNoDocument As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents cboTypeNote As System.Windows.Forms.ComboBox
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        Friend WithEvents dtDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents btnConfirmar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblDocument As System.Windows.Forms.Label
        Friend WithEvents lblValue As System.Windows.Forms.Label
        Friend WithEvents txtValueNote As System.Windows.Forms.TextBox
        Friend WithEvents cboPlan As System.Windows.Forms.ComboBox
        Friend WithEvents lblPlan As System.Windows.Forms.Label
        Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
        Friend WithEvents tbDetails As System.Windows.Forms.TabPage
        Friend WithEvents tbListNotes As System.Windows.Forms.TabPage
        Friend WithEvents drListNotes As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cboStockSpecial As System.Windows.Forms.ComboBox
        Friend WithEvents txtSupplierName As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtSupplierDoc As System.Windows.Forms.TextBox
        Friend WithEvents CboConcepts As System.Windows.Forms.ComboBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents cmdPrint As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents chkAllStock As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmGuaranteeChargeNotes))
        Me.grGeneral = New System.Windows.Forms.GroupBox()
        Me.txtSupplierName = New System.Windows.Forms.TextBox()
        Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtSupplierDoc = New System.Windows.Forms.TextBox()
        Me.CboConcepts = New System.Windows.Forms.ComboBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.chkAllStock = New System.Windows.Forms.CheckBox()
        Me.cboStockSpecial = New System.Windows.Forms.ComboBox()
        Me.cboPlan = New System.Windows.Forms.ComboBox()
        Me.lblPlan = New IntegraMenuUserC.uscLabel()
        Me.lblValue = New IntegraMenuUserC.uscLabel()
        Me.txtValueNote = New System.Windows.Forms.TextBox()
        Me.cboTypeNote = New System.Windows.Forms.ComboBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.dtDate = New System.Windows.Forms.DateTimePicker()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.lblDocument = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.cboCoin = New System.Windows.Forms.ComboBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cboTypeProduct = New System.Windows.Forms.ComboBox()
        Me.lblTypeProduct = New IntegraMenuUserC.uscLabel()
        Me.txtnmSupplier = New System.Windows.Forms.TextBox()
        Me.btnFindSupplier = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtSupplier = New System.Windows.Forms.TextBox()
        Me.lblSupplierA = New IntegraMenuUserC.uscLabel()
        Me.txtNoDocument = New System.Windows.Forms.TextBox()
        Me.txtVlrTasa = New System.Windows.Forms.TextBox()
        Me.btnConfirmar = New IntegraMenuUserC.uscIntegraBoton()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.tbListNotes = New System.Windows.Forms.TabPage()
        Me.cmdPrint = New IntegraMenuUserC.uscIntegraBoton()
        Me.drListNotes = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tbDetails = New System.Windows.Forms.TabPage()
        Me.grGeneral.SuspendLayout
        Me.TabControl1.SuspendLayout
        Me.tbListNotes.SuspendLayout
        CType(Me.drListNotes,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tbDetails.SuspendLayout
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
        'grGeneral
        '
        Me.grGeneral.Controls.Add(Me.txtSupplierName)
        Me.grGeneral.Controls.Add(Me.cmdSearchSupplier)
        Me.grGeneral.Controls.Add(Me.txtSupplierDoc)
        Me.grGeneral.Controls.Add(Me.CboConcepts)
        Me.grGeneral.Controls.Add(Me.Label3)
        Me.grGeneral.Controls.Add(Me.chkAllStock)
        Me.grGeneral.Controls.Add(Me.cboStockSpecial)
        Me.grGeneral.Controls.Add(Me.cboPlan)
        Me.grGeneral.Controls.Add(Me.lblPlan)
        Me.grGeneral.Controls.Add(Me.lblValue)
        Me.grGeneral.Controls.Add(Me.txtValueNote)
        Me.grGeneral.Controls.Add(Me.cboTypeNote)
        Me.grGeneral.Controls.Add(Me.Label5)
        Me.grGeneral.Controls.Add(Me.dtDate)
        Me.grGeneral.Controls.Add(Me.Label4)
        Me.grGeneral.Controls.Add(Me.lblDocument)
        Me.grGeneral.Controls.Add(Me.Label2)
        Me.grGeneral.Controls.Add(Me.cboCoin)
        Me.grGeneral.Controls.Add(Me.Label1)
        Me.grGeneral.Controls.Add(Me.cboTypeProduct)
        Me.grGeneral.Controls.Add(Me.lblTypeProduct)
        Me.grGeneral.Controls.Add(Me.txtnmSupplier)
        Me.grGeneral.Controls.Add(Me.btnFindSupplier)
        Me.grGeneral.Controls.Add(Me.txtSupplier)
        Me.grGeneral.Controls.Add(Me.lblSupplierA)
        Me.grGeneral.Controls.Add(Me.txtNoDocument)
        Me.grGeneral.Controls.Add(Me.txtVlrTasa)
        Me.grGeneral.Controls.Add(Me.btnConfirmar)
        Me.grGeneral.Location = New System.Drawing.Point(3, -1)
        Me.grGeneral.Name = "grGeneral"
        Me.grGeneral.Size = New System.Drawing.Size(652, 338)
        Me.grGeneral.TabIndex = 1
        Me.grGeneral.TabStop = false
        '
        'txtSupplierName
        '
        Me.txtSupplierName.Location = New System.Drawing.Point(159, 209)
        Me.txtSupplierName.Name = "txtSupplierName"
        Me.txtSupplierName.ReadOnly = true
        Me.txtSupplierName.Size = New System.Drawing.Size(280, 20)
        Me.txtSupplierName.TabIndex = 72
        '
        'cmdSearchSupplier
        '
        Me.cmdSearchSupplier.Enabled = false
        Me.cmdSearchSupplier.Location = New System.Drawing.Point(414, 182)
        Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
        Me.cmdSearchSupplier.Size = New System.Drawing.Size(25, 21)
        Me.cmdSearchSupplier.TabIndex = 71
        Me.cmdSearchSupplier.Text = "..."
        Me.cmdSearchSupplier.UseVisualStyleBackColor = true
        '
        'txtSupplierDoc
        '
        Me.txtSupplierDoc.Enabled = false
        Me.txtSupplierDoc.Location = New System.Drawing.Point(159, 183)
        Me.txtSupplierDoc.Name = "txtSupplierDoc"
        Me.txtSupplierDoc.Size = New System.Drawing.Size(249, 20)
        Me.txtSupplierDoc.TabIndex = 70
        '
        'CboConcepts
        '
        Me.CboConcepts.Enabled = false
        Me.CboConcepts.FormattingEnabled = true
        Me.CboConcepts.Location = New System.Drawing.Point(159, 156)
        Me.CboConcepts.Name = "CboConcepts"
        Me.CboConcepts.Size = New System.Drawing.Size(280, 21)
        Me.CboConcepts.TabIndex = 69
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(12, 159)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(59, 13)
        Me.Label3.TabIndex = 68
        Me.Label3.Text = "Concepto :"
        '
        'chkAllStock
        '
        Me.chkAllStock.AutoSize = true
        Me.chkAllStock.Enabled = false
        Me.chkAllStock.Location = New System.Drawing.Point(15, 129)
        Me.chkAllStock.Name = "chkAllStock"
        Me.chkAllStock.Size = New System.Drawing.Size(76, 17)
        Me.chkAllStock.TabIndex = 67
        Me.chkAllStock.Text = "Promoción"
        '
        'cboStockSpecial
        '
        Me.cboStockSpecial.Enabled = false
        Me.cboStockSpecial.Location = New System.Drawing.Point(159, 129)
        Me.cboStockSpecial.Name = "cboStockSpecial"
        Me.cboStockSpecial.Size = New System.Drawing.Size(280, 21)
        Me.cboStockSpecial.TabIndex = 65
        '
        'cboPlan
        '
        Me.cboPlan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPlan.Location = New System.Drawing.Point(159, 102)
        Me.cboPlan.Name = "cboPlan"
        Me.cboPlan.Size = New System.Drawing.Size(280, 21)
        Me.cboPlan.TabIndex = 7
        Me.cboPlan.Visible = false
        '
        'lblPlan
        '
        Me.lblPlan.AutoSize = true
        Me.lblPlan.Location = New System.Drawing.Point(12, 105)
        Me.lblPlan.Name = "lblPlan"
        Me.lblPlan.Size = New System.Drawing.Size(34, 13)
        Me.lblPlan.TabIndex = 64
        Me.lblPlan.Text = "Plan :"
        Me.lblPlan.Visible = false
        '
        'lblValue
        '
        Me.lblValue.AutoSize = true
        Me.lblValue.Location = New System.Drawing.Point(12, 238)
        Me.lblValue.Name = "lblValue"
        Me.lblValue.Size = New System.Drawing.Size(37, 13)
        Me.lblValue.TabIndex = 62
        Me.lblValue.Text = "Valor :"
        '
        'txtValueNote
        '
        Me.txtValueNote.Location = New System.Drawing.Point(159, 235)
        Me.txtValueNote.Name = "txtValueNote"
        Me.txtValueNote.Size = New System.Drawing.Size(88, 20)
        Me.txtValueNote.TabIndex = 8
        '
        'cboTypeNote
        '
        Me.cboTypeNote.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTypeNote.Items.AddRange(New Object() {"Abono", "Cargo"})
        Me.cboTypeNote.Location = New System.Drawing.Point(159, 22)
        Me.cboTypeNote.Name = "cboTypeNote"
        Me.cboTypeNote.Size = New System.Drawing.Size(161, 21)
        Me.cboTypeNote.TabIndex = 2
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(12, 22)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(75, 13)
        Me.Label5.TabIndex = 60
        Me.Label5.Text = "Tipo de Nota :"
        '
        'dtDate
        '
        Me.dtDate.CustomFormat = "dd/MM/yyyy"
        Me.dtDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtDate.Location = New System.Drawing.Point(351, 261)
        Me.dtDate.Name = "dtDate"
        Me.dtDate.Size = New System.Drawing.Size(88, 20)
        Me.dtDate.TabIndex = 11
        '
        'Label4
        '
        Me.Label4.Location = New System.Drawing.Point(263, 267)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(88, 21)
        Me.Label4.TabIndex = 58
        Me.Label4.Text = "Fecha Reporte :"
        '
        'lblDocument
        '
        Me.lblDocument.Location = New System.Drawing.Point(263, 238)
        Me.lblDocument.Name = "lblDocument"
        Me.lblDocument.Size = New System.Drawing.Size(88, 21)
        Me.lblDocument.TabIndex = 57
        Me.lblDocument.Text = "Documento No. :"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(12, 264)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(90, 13)
        Me.Label2.TabIndex = 56
        Me.Label2.Text = "Tasa de Cambio :"
        '
        'cboCoin
        '
        Me.cboCoin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCoin.Location = New System.Drawing.Point(320, 75)
        Me.cboCoin.Name = "cboCoin"
        Me.cboCoin.Size = New System.Drawing.Size(119, 21)
        Me.cboCoin.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(263, 78)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(46, 13)
        Me.Label1.TabIndex = 54
        Me.Label1.Text = "Moneda"
        '
        'cboTypeProduct
        '
        Me.cboTypeProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTypeProduct.Enabled = false
        Me.cboTypeProduct.Items.AddRange(New Object() {"Nacional", "Internacional", "P.Terrestre"})
        Me.cboTypeProduct.Location = New System.Drawing.Point(159, 75)
        Me.cboTypeProduct.Name = "cboTypeProduct"
        Me.cboTypeProduct.Size = New System.Drawing.Size(88, 21)
        Me.cboTypeProduct.TabIndex = 5
        '
        'lblTypeProduct
        '
        Me.lblTypeProduct.AutoSize = true
        Me.lblTypeProduct.Location = New System.Drawing.Point(12, 78)
        Me.lblTypeProduct.Name = "lblTypeProduct"
        Me.lblTypeProduct.Size = New System.Drawing.Size(34, 13)
        Me.lblTypeProduct.TabIndex = 52
        Me.lblTypeProduct.Text = "Tipo :"
        '
        'txtnmSupplier
        '
        Me.txtnmSupplier.Enabled = false
        Me.txtnmSupplier.Location = New System.Drawing.Point(191, 49)
        Me.txtnmSupplier.Name = "txtnmSupplier"
        Me.txtnmSupplier.Size = New System.Drawing.Size(104, 20)
        Me.txtnmSupplier.TabIndex = 50
        '
        'btnFindSupplier
        '
        Me.btnFindSupplier.Location = New System.Drawing.Point(296, 49)
        Me.btnFindSupplier.Name = "btnFindSupplier"
        Me.btnFindSupplier.Size = New System.Drawing.Size(24, 19)
        Me.btnFindSupplier.TabIndex = 4
        Me.btnFindSupplier.Text = "..."
        '
        'txtSupplier
        '
        Me.txtSupplier.Location = New System.Drawing.Point(159, 49)
        Me.txtSupplier.Name = "txtSupplier"
        Me.txtSupplier.Size = New System.Drawing.Size(32, 20)
        Me.txtSupplier.TabIndex = 3
        '
        'lblSupplierA
        '
        Me.lblSupplierA.AutoSize = true
        Me.lblSupplierA.Location = New System.Drawing.Point(12, 52)
        Me.lblSupplierA.Name = "lblSupplierA"
        Me.lblSupplierA.Size = New System.Drawing.Size(59, 13)
        Me.lblSupplierA.TabIndex = 51
        Me.lblSupplierA.Text = "Aerolínea :"
        '
        'txtNoDocument
        '
        Me.txtNoDocument.Location = New System.Drawing.Point(351, 235)
        Me.txtNoDocument.MaxLength = 10
        Me.txtNoDocument.Name = "txtNoDocument"
        Me.txtNoDocument.Size = New System.Drawing.Size(88, 20)
        Me.txtNoDocument.TabIndex = 9
        '
        'txtVlrTasa
        '
        Me.txtVlrTasa.Location = New System.Drawing.Point(159, 261)
        Me.txtVlrTasa.Name = "txtVlrTasa"
        Me.txtVlrTasa.Size = New System.Drawing.Size(88, 20)
        Me.txtVlrTasa.TabIndex = 10
        '
        'btnConfirmar
        '
        Me.btnConfirmar.Location = New System.Drawing.Point(375, 300)
        Me.btnConfirmar.Name = "btnConfirmar"
        Me.btnConfirmar.Size = New System.Drawing.Size(64, 21)
        Me.btnConfirmar.TabIndex = 13
        Me.btnConfirmar.Text = "Aceptar"
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.tbListNotes)
        Me.TabControl1.Controls.Add(Me.tbDetails)
        Me.TabControl1.Location = New System.Drawing.Point(3, 62)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(798, 364)
        Me.TabControl1.TabIndex = 0
        '
        'tbListNotes
        '
        Me.tbListNotes.Controls.Add(Me.cmdPrint)
        Me.tbListNotes.Controls.Add(Me.drListNotes)
        Me.tbListNotes.Location = New System.Drawing.Point(4, 22)
        Me.tbListNotes.Name = "tbListNotes"
        Me.tbListNotes.Size = New System.Drawing.Size(790, 338)
        Me.tbListNotes.TabIndex = 1
        Me.tbListNotes.Text = "Lista"
        '
        'cmdPrint
        '
        Me.cmdPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.cmdPrint.Image = CType(resources.GetObject("cmdPrint.Image"),System.Drawing.Image)
        Me.cmdPrint.Location = New System.Drawing.Point(754, 304)
        Me.cmdPrint.Name = "cmdPrint"
        Me.cmdPrint.Size = New System.Drawing.Size(33, 31)
        Me.cmdPrint.TabIndex = 6
        '
        'drListNotes
        '
        Me.drListNotes.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.drListNotes.DataMember = ""
        Me.drListNotes.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.drListNotes.Location = New System.Drawing.Point(3, 3)
        Me.drListNotes.Name = "drListNotes"
        Me.drListNotes.ReadOnly = true
        Me.drListNotes.Size = New System.Drawing.Size(784, 295)
        Me.drListNotes.TabIndex = 0
        Me.drListNotes.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.drListNotes
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "No.NOTA"
        Me.DataGridTextBoxColumn1.Width = 70
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "TIPO"
        Me.DataGridTextBoxColumn2.Width = 60
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = "###,###,###.00"
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "VALOR"
        Me.DataGridTextBoxColumn3.Width = 75
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = "dd/MM/yyyy"
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "FECHA"
        Me.DataGridTextBoxColumn4.Width = 70
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "PROVEEDOR"
        Me.DataGridTextBoxColumn5.Width = 80
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = "###,###,###.00"
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "TASA"
        Me.DataGridTextBoxColumn6.Width = 65
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = ""
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.HeaderText = "PLAN"
        Me.DataGridTextBoxColumn7.NullText = ""
        Me.DataGridTextBoxColumn7.Width = 70
        '
        'DataGridTextBoxColumn8
        '
        Me.DataGridTextBoxColumn8.Format = ""
        Me.DataGridTextBoxColumn8.FormatInfo = Nothing
        Me.DataGridTextBoxColumn8.HeaderText = "MONEDA"
        Me.DataGridTextBoxColumn8.NullText = ""
        Me.DataGridTextBoxColumn8.Width = 30
        '
        'DataGridTextBoxColumn9
        '
        Me.DataGridTextBoxColumn9.Format = ""
        Me.DataGridTextBoxColumn9.FormatInfo = Nothing
        Me.DataGridTextBoxColumn9.HeaderText = "SupplierId"
        Me.DataGridTextBoxColumn9.Width = 0
        '
        'DataGridTextBoxColumn10
        '
        Me.DataGridTextBoxColumn10.Format = ""
        Me.DataGridTextBoxColumn10.FormatInfo = Nothing
        Me.DataGridTextBoxColumn10.HeaderText = "SubProductTypeId"
        Me.DataGridTextBoxColumn10.Width = 0
        '
        'DataGridTextBoxColumn11
        '
        Me.DataGridTextBoxColumn11.Format = ""
        Me.DataGridTextBoxColumn11.FormatInfo = Nothing
        Me.DataGridTextBoxColumn11.HeaderText = "StockSpecialId"
        Me.DataGridTextBoxColumn11.Width = 0
        '
        'DataGridTextBoxColumn12
        '
        Me.DataGridTextBoxColumn12.Format = ""
        Me.DataGridTextBoxColumn12.FormatInfo = Nothing
        Me.DataGridTextBoxColumn12.HeaderText = "ConceptId"
        Me.DataGridTextBoxColumn12.Width = 0
        '
        'DataGridTextBoxColumn13
        '
        Me.DataGridTextBoxColumn13.Format = ""
        Me.DataGridTextBoxColumn13.FormatInfo = Nothing
        Me.DataGridTextBoxColumn13.HeaderText = "ThirdPartyID"
        Me.DataGridTextBoxColumn13.Width = 0
        '
        'tbDetails
        '
        Me.tbDetails.Controls.Add(Me.grGeneral)
        Me.tbDetails.Location = New System.Drawing.Point(4, 22)
        Me.tbDetails.Name = "tbDetails"
        Me.tbDetails.Size = New System.Drawing.Size(790, 338)
        Me.tbDetails.TabIndex = 0
        Me.tbDetails.Text = "Detalles"
        '
        'frmGuaranteeChargeNotes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.TabControl1)
        Me.Name = "frmGuaranteeChargeNotes"
        Me.Size = New System.Drawing.Size(1035, 630)
        Me.Controls.SetChildIndex(Me.TabControl1, 0)
        Me.grGeneral.ResumeLayout(false)
        Me.grGeneral.PerformLayout
        Me.TabControl1.ResumeLayout(false)
        Me.tbListNotes.ResumeLayout(false)
        CType(Me.drListNotes,System.ComponentModel.ISupportInitialize).EndInit
        Me.tbDetails.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub

#End Region

#Region "Variables"
        Private dsListSuppliers As DataSet
        Dim oParams As Collection
        Private mintRowCount As Integer
        Private promo As Integer = 0
        Dim mstrTypeNote As String
        Dim mIntSupplier As Integer
        Dim mstrName As String
        Dim mintTypeReport As Integer
        Dim mvarCoin As String
        Dim mstrPlan As String
        Dim mIntValue As Decimal
        Dim mStrNoteNumber As String
        Dim mIntTMR As Decimal
        Dim mvaCoin As String
        Dim mdpDate As DateTime
        Dim intSupplier As Integer
        Dim intTypeReport As Integer
        Dim dsNotesC As DataSet
        Dim ModifyNote As Boolean
        Dim result As Windows.Forms.DialogResult
        Dim conceptId As Integer
        'Dim thirdpartyId As Integer

        Dim blnThirdParty As Boolean
        Dim strTypeNote As String
        Dim mstrNoteAboCarNumber As String

        Public Enum enNoteDocID
            Abono = 22
            Cargo = 23
        End Enum

#End Region

        Private Sub frmGuaranteeChargeNotes_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateNavigation()
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)

            gTlbSaveToolBarState(Me.Name)

            mLoadSupplier()
            LoadCoins()

            Me.tbDetails.Enabled = False
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    If Not IsNothing(Me.drListNotes.DataSource) Then
                        Call gFirstitem(Me.drListNotes)
                        Call EditItem()
                    End If
                Case 1 'Anterior
                    If Not IsNothing(Me.drListNotes.DataSource) Then
                        Call gPrevItem(Me.drListNotes)
                        Call EditItem()
                    End If
                Case 2 'Siguiente
                    If Not IsNothing(Me.drListNotes.DataSource) Then
                        Call gNextItem(Me.drListNotes, mintRowCount)
                        Call EditItem()
                    End If
                Case 3 'Ultimo
                    If Not IsNothing(Me.drListNotes.DataSource) Then
                        Call gLastItem(Me.drListNotes, mintRowCount)
                        Call EditItem()
                    End If
                Case 4 ' Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    'If Me.drListNotes.VisibleRowCount > 0 Then

                    '    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                    '    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    '    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    '    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    '    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    '    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    '    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    '    gTlbDeActivateNavigation()

                    '    gTlbSaveToolBarState(Me.Name)

                    '    Call EditItem()

                    '    Me.tbDetails.Enabled = True
                    '    Me.TabControl1.SelectedTab = Me.tbDetails
                    'Else
                    '    MessageBox.Show("Seleccione una nota de Abono / Cargo para Editar", "Edición de Notas de Abono / Cargo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    'End If
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    gTlbActivateNavigation()

                    gTlbSaveToolBarState(Me.Name)

                    Me.tbDetails.Enabled = False
                    Me.TabControl1.SelectedTab = Me.tbListNotes
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub SaveItem()
            If SaveNote() Then
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                gTlbActivateNavigation()

                gTlbSaveToolBarState(Me.Name)

                Me.TabControl1.SelectedTab = Me.tbListNotes
                Me.tbDetails.Enabled = False
            End If

        End Sub

        Private Sub DeleteItem()
            Dim oNotes As Billing.clsNoteSales
            If Not IsNothing(Me.drListNotes.CurrentCell) And Me.drListNotes.VisibleRowCount > 0 Then

                ''Cierre de Facturacion
                'Dim datClosingSalesDate As Date
                'Dim oInvoice As New Billing.clsInvoice
                'oInvoice.UdlFileName = gstrBackOfficeUDLName
                'oInvoice.TravelAgencyBranchId = gintTravelAgencyBranchID
                'oInvoice.DecimalPrecision = gintDecimalPrecision
                'datClosingSalesDate = oInvoice.LoadClosingDate()
                'If DateDiff(DateInterval.Day, datClosingSalesDate.Date, drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 3)) <= 0 Then
                '    MessageBox.Show("La fecha de Nota de Abono / Cargo es menor a la fecha de Cierre de Facturación", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                '    Exit Sub
                'End If
                ''Cierre de Facturacion

                'inicio Cierre Contable
                Dim datClosingDate As Date
                Dim objDateOfClosing As CountableMovement.clDateOfClosing
                objDateOfClosing = New CountableMovement.clDateOfClosing
                objDateOfClosing.udlFile = gstrBackOfficeUDLName
                objDateOfClosing.CompanyID = gintCompanyID

                Try
                    objDateOfClosing.Load()
                    datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                    If DateDiff(DateInterval.Day, datClosingDate, drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 3)) <= 0 Then
                        MessageBox.Show("Fecha de Nota menor a la fecha de Cierre Contable", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                Catch ex As Exception
                    MessageBox.Show("Imposible traer fecha de Cierre", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End Try

                objDateOfClosing = Nothing
                'fin cierre contable



                result = MessageBox.Show("Se dispone a eliminar una Nota de Abono/Cargo. Esta seguro que desea continuar?", "Eliminación Notas de Abono / Cargo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                If result = DialogResult.OK Then
                    mStrNoteNumber = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 0)
                    oNotes = New Billing.clsNoteSales
                    oNotes.NumberNote = mStrNoteNumber
                    oNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
                    oNotes.UdlFileName = gstrBackOfficeUDLName

                    strTypeNote = drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 1)

                    If strTypeNote = "Abono" Then
                        oNotes.TypeNote = 1 'Abono
                    Else
                        oNotes.TypeNote = 2 'Cargo
                    End If

                    If oNotes.DeleteNote(gstrUsuario) Then
                        If oNotes.TypeNote = 1 Then
                            MessageBox.Show("Nota de Abono Eliminada", "Eliminacion notas de Abono/Cargo", MessageBoxButtons.OK, MessageBoxIcon.None)
                        Else
                            MessageBox.Show("Nota de Cargo Eliminada", "Eliminacion notas de Abono/Cargo", MessageBoxButtons.OK, MessageBoxIcon.None)
                        End If
                    Else
                        MessageBox.Show(oNotes.ErrorDescription)
                    End If
                    Me.Hide()
                End If
            Else
                Exit Sub
            End If
        End Sub

        Private Sub NewItem()
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateNavigation()

            gTlbSaveToolBarState(Me.Name)

            Call ClearDetailsNote()

            Me.tbDetails.Enabled = True
            Me.TabControl1.SelectedTab = Me.tbDetails
            Me.txtNoDocument.Enabled = True
            cboTypeNote.Focus()
            btnConfirmar.Enabled = True
        End Sub

        Private Sub EditItem()
            'ModifyNote = True
            'If Not IsNothing(Me.drListNotes.CurrentCell) And Me.drListNotes.VisibleRowCount > 0 Then
            '    txtNoDocument.Enabled = False
            '    mStrNoteNumber = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 0)
            '    mstrTypeNote = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 1)
            '    mIntValue = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 2)
            '    mdpDate = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 3)
            '    mstrName = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 4)
            '    mIntTMR = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 5)
            '    mvaCoin = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 7)

            '    If Not IsDBNull(Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 6)) Then
            '        mstrPlan = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 6)
            '    End If

            '    'intSupplier = dsNotesC.Tables(0).Rows(Me.drListNotes.CurrentCell.RowNumber).Item("SupplierId")
            '    'intTypeReport = dsNotesC.Tables(0).Rows(Me.drListNotes.CurrentCell.RowNumber).Item("SubProductTypeId")
            '    'promo = dsNotesC.Tables(0).Rows(Me.drListNotes.CurrentCell.RowNumber).Item("StockSpecialId")

            '    intSupplier = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 8)
            '    intTypeReport = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 9)
            '    promo = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 10)
            '    conceptId = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 11)
            '    'thirdpartyId = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 12)

            '    Call ClearDetailsNote()
            '    Call LoadNotes()
            '    btnConfirmar.Enabled = True

            '    'RemoveHandler CboConcepts.SelectedIndexChanged, AddressOf CboConcepts_SelectedIndexChanged
            '    Me.CboConcepts.SelectedValue = conceptId
            '    'AddHandler CboConcepts.SelectedIndexChanged, AddressOf CboConcepts_SelectedIndexChanged
            'End If
        End Sub

        Private Sub Search()
            gTlbActivateNavigation()
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Dim objfrmLoadNote As frmSearchNoteChargue
            objfrmLoadNote = New frmSearchNoteChargue
            objfrmLoadNote.ShowDialog()
            If objfrmLoadNote.SearchOk = True Then
                drListNotes.DataSource = objfrmLoadNote.dsNotes.Tables(0)
                dsNotesC = objfrmLoadNote.dsNotes

                mintRowCount = dsNotesC.Tables(0).Rows.Count - 1

                drListNotes.TableStyles(0).MappingName = objfrmLoadNote.dsNotes.Tables(0).TableName
                drListNotes.TableStyles(0).GridColumnStyles(0).MappingName = "No.Nota"
                drListNotes.TableStyles(0).GridColumnStyles(1).MappingName = "Tipo"
                drListNotes.TableStyles(0).GridColumnStyles(2).MappingName = "Valor"
                drListNotes.TableStyles(0).GridColumnStyles(3).MappingName = "Fecha"
                drListNotes.TableStyles(0).GridColumnStyles(4).MappingName = "Proveedor"
                drListNotes.TableStyles(0).GridColumnStyles(5).MappingName = "Tasa"
                drListNotes.TableStyles(0).GridColumnStyles(6).MappingName = "Description"
                drListNotes.TableStyles(0).GridColumnStyles(7).MappingName = "Coin"
                drListNotes.TableStyles(0).GridColumnStyles(8).MappingName = "SupplierID"
                drListNotes.TableStyles(0).GridColumnStyles(9).MappingName = "SubProductTypeId"
                drListNotes.TableStyles(0).GridColumnStyles(10).MappingName = "StockSpecialId"
                drListNotes.TableStyles(0).GridColumnStyles(11).MappingName = "ConceptId"
                drListNotes.TableStyles(0).GridColumnStyles(12).MappingName = "ThirdPartyID"
            End If
        End Sub

        Private Sub btnFindSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindSupplier.Click
            Dim objSupplier As New Suppliers.clsSuppliers
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 2
            ofrmSearch.LastName = False
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objSupplier = ofrmSearch.Supplier
                txtSupplier.Text = objSupplier.AmadeusIataCode
                txtnmSupplier.Text = ofrmSearch.ThirdPartyName
                txtSupplier.Tag = objSupplier.ID
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub LoadCoins()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim drCoin As SqlClient.SqlDataReader
            Dim i As Integer

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Coins"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            Try
                If objDb.ExecuteSP() Then
                    drCoin = objDb.SqlDataReader
                    Do While drCoin.Read
                        cboCoin.Items.Add(drCoin("IATACODE"))
                        i += 1
                    Loop
                    objDb = Nothing

                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub LoadPlans()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsPlan As DataSet
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Plans"
            oParams = New Collection
            AddParameter("@SupplierID", txtSupplier.Tag, DbType.Int64)
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            Try
                If objDb.ExecuteSP(oParams) Then
                    dsPlan = objDb.Dataset
                    cboPlan.DataSource = Nothing
                    cboPlan.Items.Clear()
                    cboPlan.DisplayMember = "Plan"
                    cboPlan.ValueMember = "SubProductID"

                    cboPlan.DataSource = dsPlan.Tables(0)
                    objDb = Nothing

                Else
                    MessageBox.Show("Imposible Traer listado de Planes" & objDb.ErrorDescription, "Planes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Planes" & ex.Message, "Listado Planes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub mLoadListNotes()
            Dim objListNotes As New Billing.clsNoteSales
            Dim objDataSet As DataSet

            objListNotes.UdlFileName = gstrBackOfficeUDLName
            objListNotes.TypeNote = Billing.clsNoteSales.enNoteCause.Abono And Billing.clsNoteSales.enNoteCause.Cargo
            objListNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            objDataSet = objListNotes.List(True)

            mintRowCount = objDataSet.Tables(0).Rows.Count - 1

            Me.drListNotes.DataSource = objDataSet.Tables(0)
            objDataSet = Nothing
            objListNotes = Nothing
        End Sub 'Carga lista de Notas

        Private Sub txtSupplier_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSupplier.LostFocus
            Dim drSupplier As DataRow
            Dim bExiste As Boolean
            Try

                For Each drSupplier In dsListSuppliers.Tables(0).Rows
                    If Not IsDBNull(drSupplier.Item("AmadeusIataCode")) Then
                        If txtSupplier.Text = CStr(drSupplier.Item("AmadeusIataCode")) Then
                            bExiste = True
                            txtnmSupplier.Text = drSupplier.Item("FirstName")
                            txtSupplier.Tag = drSupplier.Item("ID")
                            Exit For
                        End If
                    End If
                Next
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Sub

        Private Sub mLoadSupplier()
            Dim objSuppliers As Suppliers.clsSuppliers

            Try
                objSuppliers = New Suppliers.clsSuppliers

                With objSuppliers
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdPartyID = 0
                    .ThirdParty.DocumentNumber = "%"
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    dsListSuppliers = .List
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objSuppliers = Nothing
            End Try
        End Sub

        Private Sub btnConfirmar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirmar.Click
            If SaveNote() Then
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                gTlbActivateNavigation()

                gTlbSaveToolBarState(Me.Name)

                Me.tbDetails.Enabled = False
                Me.TabControl1.SelectedTab = Me.tbListNotes
            End If
        End Sub

        Private Sub CreateDs()

            dsNotesC = New DataSet

            Dim tblArr As New DataTable("Abo")
            tblArr.Columns.Add("No.Nota", System.Type.GetType("System.String"))
            tblArr.Columns.Add("Tipo", System.Type.GetType("System.String"))
            tblArr.Columns.Add("Valor", System.Type.GetType("System.Decimal"))
            tblArr.Columns.Add("Fecha", System.Type.GetType("System.DateTime"))
            tblArr.Columns.Add("Proveedor", System.Type.GetType("System.String"))
            tblArr.Columns.Add("SupplierID", System.Type.GetType("System.Int32"))
            tblArr.Columns.Add("SubProductTypeId", System.Type.GetType("System.Int32"))
            tblArr.Columns.Add("Description", System.Type.GetType("System.String"))
            tblArr.Columns.Add("Tasa", System.Type.GetType("System.Decimal"))
            tblArr.Columns.Add("Coin", System.Type.GetType("System.String"))
            tblArr.Columns.Add("StockSpecialId", System.Type.GetType("System.Int32"))
            tblArr.Columns.Add("ConceptId", System.Type.GetType("System.Int32"))
            tblArr.Columns.Add("ThirdPartyID", System.Type.GetType("System.Int32"))
            dsNotesC.Tables.Add(tblArr)

            mintRowCount = 0
            drListNotes.DataSource = dsNotesC.Tables(0)
            drListNotes.TableStyles(0).MappingName = dsNotesC.Tables(0).TableName
            drListNotes.TableStyles(0).GridColumnStyles(0).MappingName = "No.Nota"
            drListNotes.TableStyles(0).GridColumnStyles(1).MappingName = "Tipo"
            drListNotes.TableStyles(0).GridColumnStyles(2).MappingName = "Valor"
            drListNotes.TableStyles(0).GridColumnStyles(3).MappingName = "Fecha"
            drListNotes.TableStyles(0).GridColumnStyles(4).MappingName = "Proveedor"
            drListNotes.TableStyles(0).GridColumnStyles(5).MappingName = "Tasa"
            drListNotes.TableStyles(0).GridColumnStyles(6).MappingName = "Description"
            drListNotes.TableStyles(0).GridColumnStyles(7).MappingName = "Coin"
            drListNotes.TableStyles(0).GridColumnStyles(7).MappingName = "SupplierID"
            drListNotes.TableStyles(0).GridColumnStyles(7).MappingName = "SubProductTypeId"
            drListNotes.TableStyles(0).GridColumnStyles(7).MappingName = "StockSpecialId"
            drListNotes.TableStyles(0).GridColumnStyles(7).MappingName = "ConceptId"
            drListNotes.TableStyles(0).GridColumnStyles(7).MappingName = "ThirdPartyID"

        End Sub

        Private Function SaveNote() As Boolean

            Dim Result As Windows.Forms.DialogResult

            If cboTypeNote.Text = "" Or txtSupplier.Text = "" Or cboTypeProduct.Text = "" Or cboCoin.Text = "" Or txtValueNote.Text = "" Or txtNoDocument.Text = "" Or txtVlrTasa.Text = "" Then
                MessageBox.Show("Revise la información ingresada", "Notas de Abono ó Cargo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return False
            Else

                'Cierre de Facturacion
                'Dim datClosingSalesDate As Date
                'Dim oInvoice As New Billing.clsInvoice
                'oInvoice.UdlFileName = gstrBackOfficeUDLName
                'oInvoice.TravelAgencyBranchId = gintTravelAgencyBranchID
                'oInvoice.DecimalPrecision = gintDecimalPrecision
                'datClosingSalesDate = oInvoice.LoadClosingDate()
                ''If DateDiff(DateInterval.Day, datClosingSalesDate.Date, drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 3)) <= 0 Then
                Dim fechaDataPicker As DateTime
                fechaDataPicker = DateTime.ParseExact(dtDate.Value.ToString("dd/MM/yyyy"), "dd/MM/yyyy", Nothing)
                'If DateDiff(DateInterval.Day, datClosingSalesDate.Date, fechaDataPicker) <= 0 Then
                '    MessageBox.Show("La fecha de Nota de Abono / Cargo es menor a la fecha de Cierre de Facturación", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                '    Return False
                'End If
                'Cierre de Facturacion

                'inicio Cierre Contable
                Dim datClosingDate As Date
                Dim objDateOfClosing As CountableMovement.clDateOfClosing
                objDateOfClosing = New CountableMovement.clDateOfClosing
                objDateOfClosing.udlFile = gstrBackOfficeUDLName
                objDateOfClosing.CompanyID = gintCompanyID

                Try
                    objDateOfClosing.Load()
                    datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                    'If DateDiff(DateInterval.Day, datClosingDate, drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 3)) <= 0 Then
                    If DateDiff(DateInterval.Day, datClosingDate, fechaDataPicker) <= 0 Then
                        MessageBox.Show("Fecha de Nota menor a la fecha de Cierre Contable", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                    End If
                Catch ex As Exception
                    MessageBox.Show("Imposible traer fecha de Cierre", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End Try

                objDateOfClosing = Nothing
                'fin cierre contable

                Dim oNotes As New Billing.clsNoteSales
                oNotes.NumberNote = txtNoDocument.Text
                oNotes.SupplierId = txtSupplier.Tag
                oNotes.CoinIata = cboCoin.Text
                oNotes.DateNote = dtDate.Value
                If cboTypeNote.Text = "Abono" Then
                    oNotes.TypeNote = 1
                Else
                    oNotes.TypeNote = 2
                End If
                If cboTypeProduct.SelectedIndex = 0 Then
                    oNotes.SubProductTypeId = 1
                End If
                If cboTypeProduct.SelectedIndex = 1 Then
                    oNotes.SubProductTypeId = 7
                End If
                If cboTypeProduct.SelectedIndex = 2 Then
                    oNotes.SubProductTypeId = 8
                End If
                oNotes.ValueTMR = txtVlrTasa.Text
                oNotes.ValueNote = txtValueNote.Text
                oNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
                oNotes.UdlFileName = gstrBackOfficeUDLName
                If cboPlan.Visible = True Then
                    oNotes.SubProductId = cboPlan.SelectedValue
                End If

                If Me.chkAllStock.Checked Then
                    oNotes.Promocion = Me.cboStockSpecial.SelectedValue
                Else
                    oNotes.Promocion = 0
                End If

                oNotes.ConceptId = CboConcepts.SelectedValue

                If cmdSearchSupplier.Enabled = True Then
                    oNotes.ThirdpartyId = txtSupplierDoc.Tag
                Else
                    oNotes.ThirdpartyId = 0
                End If

                If ModifyNote = False Then
                    '' Graba Nota Nueva
                    If oNotes.Save(gstrUsuario) Then

                        'UNA VEZ CREADA LA NOTA, CARGA DATAROW CON DICHO VALORE Y LA MUESTTRA
                        'SE HACE ESTO????

                        'If dsNotesC Is Nothing Then
                        '    CreateDs()
                        'End If

                        'Dim drNewRow1 As DataRow = dsNotesC.Tables(0).NewRow
                        'drNewRow1("No.Nota") = txtNoDocument.Text
                        'drNewRow1("Tipo") = cboTypeNote.Text
                        'drNewRow1("Valor") = txtValueNote.Text
                        'drNewRow1("Fecha") = dtDate.Value
                        'drNewRow1("Proveedor") = txtnmSupplier.Text
                        'drNewRow1("Tasa") = txtVlrTasa.Text
                        'drNewRow1("Description") = cboPlan.Text
                        'drNewRow1("Coin") = cboCoin.Text
                        'drNewRow1("SupplierID") = txtSupplier.Tag
                        'drNewRow1("SubProductTypeId") = oNotes.SubProductTypeId
                        'drNewRow1("StockSpecialId") = oNotes.Promocion
                        'dsNotesC.Tables(0).Rows.Add(drNewRow1)

                        If oNotes.TypeNote = 1 Then
                            Result = MessageBox.Show("Nota de Abono grabada, Su número de nota es : " & oNotes.NumberNote & vbCrLf _
                                        & "Desea Imprimir la nota?", "Notas de Abono/Cargo", MessageBoxButtons.YesNo)
                        Else
                            Result = MessageBox.Show("Nota de Cargo grabada, Su número de nota es : " & oNotes.NumberNote & vbCrLf _
                                        & "Desea Imprimir la nota?", "Notas de Abono/Cargo", MessageBoxButtons.YesNo)
                        End If
                    Else
                        MessageBox.Show(oNotes.ErrorDescription)
                    End If
                Else
                    '' Modificacion Nota 
                    If oNotes.UpdateNote(gstrUsuario) Then

                        'UNA VEZ CREADA LA NOTA, CARGA DATAROW CON DICHO VALORE Y LA MUESTTRA
                        'SE HACE ESTO????

                        'Dim mintModID As New Integer
                        'mintModID = Me.drListNotes.CurrentCell.RowNumber

                        'Dim drChangeRow As DataRow = dsNotesC.Tables(0).Rows(mintModID)
                        'drChangeRow.BeginEdit()
                        'drChangeRow("No.Nota") = txtNoDocument.Text
                        'drChangeRow("Tipo") = cboTypeNote.Text
                        'drChangeRow("Valor") = txtValueNote.Text
                        'drChangeRow("Fecha") = dtDate.Value
                        'drChangeRow("Proveedor") = txtnmSupplier.Text
                        'drChangeRow("Tasa") = txtVlrTasa.Text
                        'drChangeRow("Description") = cboPlan.Text
                        'drChangeRow("Coin") = cboCoin.Text
                        'drChangeRow("SupplierID") = txtSupplier.Tag
                        'drChangeRow("SubProductTypeId") = oNotes.SubProductTypeId
                        'drChangeRow("StockSpecialId") = oNotes.Promocion
                        'drChangeRow.EndEdit()

                        If oNotes.TypeNote = 1 Then
                            Result = MessageBox.Show("Nota de Abono " & oNotes.NumberNote & " Modificada" & vbCrLf _
                                        & "Desea Imprimir la nota?", "Modificación Notas de Abono/Cargo", MessageBoxButtons.YesNo)
                        Else
                            Result = MessageBox.Show("Nota de Cargo " & oNotes.NumberNote & " Modificada" & vbCrLf _
                                        & "Desea Imprimir la nota?", "Modificación Notas de Abono/Cargo", MessageBoxButtons.YesNo)
                        End If
                    End If
                End If

                If Result = DialogResult.Yes Then
                    PrintMovements(oNotes.NumberNote)
                End If

                Return True

            End If

        End Function

        Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            RaiseEvent Desechar(Me.tagID)
            Me.Dispose()
        End Sub

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)
        End Function

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub cboTypeProduct_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboTypeProduct.SelectedIndexChanged
            If cboTypeProduct.Text = "P.Terrestre" Then
                lblPlan.Visible = True
                cboPlan.Visible = True

                chkAllStock.Checked = False
                chkAllStock.Enabled = False
                cboStockSpecial.Enabled = False

                LoadPlans()
            Else
                lblPlan.Visible = False
                cboPlan.Visible = False

                chkAllStock.Enabled = True

            End If
        End Sub

        Private Sub ClearDetailsNote()
            cboTypeNote.Text = ""
            cboTypeNote.SelectedIndex = -1
            txtSupplier.Text = ""
            txtnmSupplier.Text = ""
            cboTypeProduct.Text = ""
            cboTypeProduct.SelectedIndex = -1
            cboCoin.Text = ""
            cboCoin.SelectedIndex = -1
            cboPlan.Text = ""
            cboPlan.SelectedIndex = -1
            txtValueNote.Text = ""
            txtNoDocument.Text = ""
            txtVlrTasa.Text = ""
            dtDate.Text = ""
            Me.chkAllStock.Checked = False
            cboStockSpecial.DataSource = Nothing
            RemoveHandler CboConcepts.SelectedIndexChanged, AddressOf CboConcepts_SelectedIndexChanged
            CboConcepts.DataSource = Nothing
            AddHandler CboConcepts.SelectedIndexChanged, AddressOf CboConcepts_SelectedIndexChanged
            CboConcepts.Enabled = False
            txtSupplierDoc.Text = ""
            txtSupplierName.Text = ""
            txtSupplierDoc.Enabled = False
            txtSupplierName.Enabled = False
            cmdSearchSupplier.Enabled = False
        End Sub

        Private Sub LoadNotes()
            cboTypeNote.Text = mstrTypeNote
            If Len(Trim(intSupplier)) <> 0 Then
                LoadSupplier()
            End If

            If intTypeReport = 1 Then
                cboTypeProduct.Text = "Nacional"
            End If
            If intTypeReport = 7 Then
                cboTypeProduct.Text = "Internacional"
            End If
            If intTypeReport = 8 Then
                txtSupplier.Tag = intSupplier
                LoadPlans()
                cboTypeProduct.Text = "P.Terrestre"
            End If
            cboCoin.Text = mvaCoin
            If Len(Trim(mstrPlan)) <> 0 Then
                cboPlan.Text = mstrPlan
            End If
            txtValueNote.Text = Format(mIntValue, "###,###,###.00")
            txtNoDocument.Text = mStrNoteNumber
            txtVlrTasa.Text = Format(mIntTMR, "###,###,###.00")
            dtDate.Text = mdpDate

            If promo > 0 Then
                Me.chkAllStock.Checked = True
                Me.cboStockSpecial.SelectedValue = promo
            End If

            LoadConceptInfo()

        End Sub

        Private Sub LoadSupplier()
            Dim objSupplier As New Suppliers.clsSuppliers

            Try
                With objSupplier
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = intSupplier
                    .Load()
                    txtSupplier.Tag = intSupplier
                    txtnmSupplier.Text = objSupplier.ThirdParty.FirstName
                    txtSupplier.Text = objSupplier.AmadeusIataCode
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objSupplier = Nothing
            End Try
        End Sub

        Private Sub LoadConceptInfo()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetAboCarNotesConceptInfo"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If cboTypeNote.Text = "Abono" Then
                AddParameter("@intDocId", DbType.Int32, enNoteDocID.Abono, ParameterDirection.Input)
            Else
                AddParameter("@intDocId", DbType.Int32, enNoteDocID.Cargo, ParameterDirection.Input)
            End If

            AddParameter("@StrNoteNumber", DbType.String, mStrNoteNumber, ParameterDirection.Input)

            Dim dsConceptInfo As DataSet

            If objDatabase.ExecuteSP(objParameters) Then
                dsConceptInfo = objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If

            If dsConceptInfo.Tables(0).Rows.Count > 0 Then
                RemoveHandler CboConcepts.SelectedIndexChanged, AddressOf CboConcepts_SelectedIndexChanged
                Me.CboConcepts.DataSource = dsConceptInfo.Tables(0)
                Me.CboConcepts.DisplayMember = "Description"
                Me.CboConcepts.ValueMember = "ID"
                'Me.CboConcepts.SelectedValue = conceptId
                AddHandler CboConcepts.SelectedIndexChanged, AddressOf CboConcepts_SelectedIndexChanged
            End If

            If dsConceptInfo.Tables(1).Rows.Count > 0 Then
                Me.txtSupplierDoc.Tag = dsConceptInfo.Tables(1).Rows(0).Item("ID")
                Me.txtSupplierDoc.Text = dsConceptInfo.Tables(1).Rows(0).Item("DocumentNumber")
                Me.txtSupplierName.Text = dsConceptInfo.Tables(1).Rows(0).Item("SupplierName")
            End If

            objDatabase = Nothing
            dsConceptInfo = Nothing

        End Sub

        Private Sub txtValueNote_StyleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValueNote.StyleChanged
            Format(txtValueNote.Text, "###,###,###.00")
        End Sub

        Private Sub TabControl1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TabControl1.Click

            'If Not IsNothing(Me.drListNotes.CurrentCell) And Me.drListNotes.VisibleRowCount > 0 Then
            If Me.TabControl1.SelectedTab Is Me.tbDetails Then
                If Me.drListNotes.VisibleRowCount > 0 Then
                    gTlbActivateNavigation()
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    gTlbSaveToolBarState(Me.Name)

                    mStrNoteNumber = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 0)
                    mstrTypeNote = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 1)
                    mIntValue = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 2)
                    mdpDate = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 3)
                    mstrName = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 4)
                    mIntTMR = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 5)
                    mvaCoin = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 7)

                    If Not IsDBNull(Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 6)) Then
                        mstrPlan = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 6)
                    End If

                    'intSupplier = dsNotesC.Tables(0).Rows(Me.drListNotes.CurrentCell.RowNumber).Item("SupplierId")
                    'intTypeReport = dsNotesC.Tables(0).Rows(Me.drListNotes.CurrentCell.RowNumber).Item("SubProductTypeId")
                    'promo = dsNotesC.Tables(0).Rows(Me.drListNotes.CurrentCell.RowNumber).Item("StockSpecialId")

                    intSupplier = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 8)
                    intTypeReport = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 9)
                    promo = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 10)
                    conceptId = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 11)
                    'thirdpartyId = Me.drListNotes.Item(Me.drListNotes.CurrentCell.RowNumber, 12)

                    Call ClearDetailsNote()
                    Call LoadNotes()
                    Me.tbDetails.Enabled = False
                    btnConfirmar.Enabled = False

                    RemoveHandler CboConcepts.SelectedIndexChanged, AddressOf CboConcepts_SelectedIndexChanged
                    Me.CboConcepts.SelectedValue = conceptId
                    AddHandler CboConcepts.SelectedIndexChanged, AddressOf CboConcepts_SelectedIndexChanged
                End If
            Else
                Call ClearDetailsNote()
                Me.tbDetails.Enabled = False

                gTlbActivateNavigation()
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                gTlbSaveToolBarState(Me.Name)
            End If
        End Sub

        Private Sub txtnmSupplier_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtnmSupplier.TextChanged
            If Len(Trim(txtnmSupplier.Text)) <> 0 Then
                cboTypeProduct.Enabled = True
            End If
        End Sub

        'Private Sub frmGuaranteeChargeNotes_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    gTlbRestoreToolBarState(Me.Name)
        'End Sub

        Private Sub frmGuaranteeChargeNotes_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub txtValueNote_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValueNote.LostFocus
            txtValueNote.Text = Format(Val(txtValueNote.Text), "###,###,###.##") 'Modificacion rfa
        End Sub

        Private Sub txtVlrTasa_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtVlrTasa.LostFocus
            txtVlrTasa.Text = Format(Val(txtVlrTasa.Text), "###,###,###.##")
        End Sub

        Private Sub chkAllStock_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllStock.CheckedChanged

            If chkAllStock.Checked = True Then

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetStockSpecial1"

                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                AddParameter("@intSupplierID", DbType.Int32, txtSupplier.Tag, ParameterDirection.Input)
                AddParameter("@intTravelAgenciesID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)

                Dim dsStockSpecial As DataSet

                If objDatabase.ExecuteSP(objParameters) Then

                    dsStockSpecial = objDatabase.Dataset

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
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

            Else
                Me.cboStockSpecial.Enabled = False
            End If

        End Sub

        Private Sub txtValueNote_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtValueNote.TextChanged

        End Sub

        Private Sub txtVlrTasa_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtVlrTasa.TextChanged

        End Sub

        Private Sub cboTypeNote_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboTypeNote.SelectedIndexChanged
            Try
                RemoveHandler CboConcepts.SelectedIndexChanged, AddressOf CboConcepts_SelectedIndexChanged

                If cboTypeNote.Text = "Abono" Then
                    LoadConceptsNote(enNoteDocID.Abono)
                Else
                    LoadConceptsNote(enNoteDocID.Cargo)
                End If

                AddHandler CboConcepts.SelectedIndexChanged, AddressOf CboConcepts_SelectedIndexChanged

            Catch ex As Exception
                MsgBox(ex.Message)

            End Try
        End Sub

        'Carga lista de Notas
        Private Sub LoadConceptsNote(ByVal AccountingDocID As Integer)
            Dim objConcepsNotes As New Billing.clsNoteSales
            Dim objDataSet As DataSet
            objConcepsNotes.UdlFileName = gstrBackOfficeUDLName
            objDataSet = objConcepsNotes.LoadConcepsNabonoNcargo(AccountingDocID)

            If objDataSet.Tables(0).Rows.Count > 0 Then
                CboConcepts.DataSource = objDataSet.Tables(0)
                CboConcepts.ValueMember = "ConceptId"
                CboConcepts.DisplayMember = "Description"
                CboConcepts.Enabled = True
            End If

            objDataSet = Nothing
            objConcepsNotes = Nothing

        End Sub

        Private Sub CboConcepts_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboConcepts.SelectedIndexChanged
            blnThirdParty = False

            'If ModifyNote = False Then
            '    LoadAccounts(Me.conceptId)
            'Else
            LoadAccounts(Me.CboConcepts.SelectedValue)
            'End If

            If blnThirdParty Then
                Me.txtSupplierDoc.Enabled = True
                Me.txtSupplierName.Enabled = True
                Me.cmdSearchSupplier.Enabled = True
            Else
                Me.txtSupplierDoc.Enabled = False
                Me.txtSupplierName.Enabled = False
                Me.cmdSearchSupplier.Enabled = False
            End If
        End Sub

        Private Function LoadAccounts(ByVal mintConceptID As Integer)
            Dim objAccounts As New Treasury.clsConcepts
            Dim dsAccounts As New DataSet

            Dim intIndex As Integer = 0

            Try
                objAccounts.UdlFileName = gstrBackOfficeUDLName
                objAccounts.ID = mintConceptID
                dsAccounts = objAccounts.ListAccountsOfConcept()

                For intIndex = 0 To dsAccounts.Tables(0).Rows.Count - 1
                    If CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountCharacteristicID"), Boolean) = True Or _
                            CType(dsAccounts.Tables(0).Rows(intIndex).Item("ThirdParty"), Boolean) = True Then
                        blnThirdParty = True
                    End If
                Next
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                objAccounts = Nothing
                dsAccounts = Nothing
            End Try
        End Function

        Private Sub cmdSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSupplier.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.SearchName = "Terceros"
            objFormSerachCustomer.ThirdPartyTypeID = 5
            objFormSerachCustomer.LastName = False

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                txtSupplierDoc.Tag = objFormSerachCustomer.ThridParty.ID
                txtSupplierDoc.Text = objFormSerachCustomer.ThridParty.DocumentNumber
                txtSupplierName.Text = objFormSerachCustomer.ThridParty.FirstName + " " + objFormSerachCustomer.ThridParty.LastName
            Else
                txtSupplierDoc.Tag = 0
                txtSupplierDoc.Text = ""
                Me.txtSupplierName.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub cmdPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrint.Click
            'If IsNothing(drListNotes.DataSource) = False Then
            If drListNotes.VisibleRowCount > 0 Then
                mstrNoteAboCarNumber = drListNotes.Item(drListNotes.CurrentCell.RowNumber, 0)
                PrintMovements(mstrNoteAboCarNumber)
            Else
                MsgBox("Seleccione una Nota de abono/Cargo")
            End If
        End Sub

        Private Sub PrintMovements(ByVal NumNoteAboCar As String)
            'Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Notes\AboCarNotes.rpt")
                'rptReport.SetParameterValue("@strNumberNote", mstrNoteAboCarNumber)
                rptReport.SetParameterValue("@strNumberNote", NumNoteAboCar)

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = Trim(gstrDBPassword)
                    myLogin.ConnectionInfo.UserID = Trim(gstrDBUser)
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Notas de Abono/Cargo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            'objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = rptReport
            'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
        End Sub
    End Class
End Namespace











