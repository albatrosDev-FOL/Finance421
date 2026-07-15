Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmDifferedTransaction
        ' Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF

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
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents lblDate As System.Windows.Forms.Label
        Friend WithEvents grbOutCome As System.Windows.Forms.GroupBox
        Friend WithEvents dtpDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents btnAdd As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents grdSettlements As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblActived As System.Windows.Forms.Label
        Friend WithEvents optActivedYes As System.Windows.Forms.RadioButton
        Friend WithEvents optActivedNo As System.Windows.Forms.RadioButton
        Friend WithEvents cboListAccountingDocument As System.Windows.Forms.ComboBox
        Friend WithEvents lblAccountingDocument As System.Windows.Forms.Label
        Friend WithEvents lblCode As System.Windows.Forms.Label
        Friend WithEvents lblDescription As System.Windows.Forms.Label
        Friend WithEvents txtCode As System.Windows.Forms.TextBox
        Friend WithEvents txtQuota As System.Windows.Forms.TextBox
        Friend WithEvents lblQuota As System.Windows.Forms.Label
        Friend WithEvents txtBalance As System.Windows.Forms.TextBox
        Friend WithEvents lblBalance As System.Windows.Forms.Label
        Friend WithEvents txtAmount As System.Windows.Forms.TextBox
        Friend WithEvents lblAmount As System.Windows.Forms.Label
        Friend WithEvents lblTotalValue As System.Windows.Forms.Label
        Friend WithEvents grpValues As System.Windows.Forms.GroupBox
        Friend WithEvents txtDescription As System.Windows.Forms.TextBox
        Friend WithEvents txtTotalValue As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDifferedTransaction))
            Me.tabListDetail = New System.Windows.Forms.TabControl
            Me.tabList = New System.Windows.Forms.TabPage
            Me.grdList = New System.Windows.Forms.DataGrid
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.tabDetail = New System.Windows.Forms.TabPage
            Me.GroupBox1 = New System.Windows.Forms.GroupBox
            Me.grdSettlements = New System.Windows.Forms.DataGrid
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.grbOutCome = New System.Windows.Forms.GroupBox
            Me.grpValues = New System.Windows.Forms.GroupBox
            Me.txtQuota = New System.Windows.Forms.TextBox
            Me.lblQuota = New System.Windows.Forms.Label
            Me.txtBalance = New System.Windows.Forms.TextBox
            Me.lblBalance = New System.Windows.Forms.Label
            Me.txtAmount = New System.Windows.Forms.TextBox
            Me.lblAmount = New System.Windows.Forms.Label
            Me.txtTotalValue = New System.Windows.Forms.TextBox
            Me.lblTotalValue = New System.Windows.Forms.Label
            Me.optActivedNo = New System.Windows.Forms.RadioButton
            Me.optActivedYes = New System.Windows.Forms.RadioButton
            Me.cboListAccountingDocument = New System.Windows.Forms.ComboBox
            Me.btnAdd = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.lblAccountingDocument = New System.Windows.Forms.Label
            Me.txtDescription = New System.Windows.Forms.TextBox
            Me.lblDescription = New System.Windows.Forms.Label
            Me.lblDate = New System.Windows.Forms.Label
            Me.dtpDate = New System.Windows.Forms.DateTimePicker
            Me.lblActived = New System.Windows.Forms.Label
            Me.txtCode = New System.Windows.Forms.TextBox
            Me.lblCode = New System.Windows.Forms.Label
            Me.tabListDetail.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetail.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            CType(Me.grdSettlements, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grbOutCome.SuspendLayout()
            Me.grpValues.SuspendLayout()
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
            'tabListDetail
            '
            Me.tabListDetail.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.tabListDetail.Controls.Add(Me.tabList)
            Me.tabListDetail.Controls.Add(Me.tabDetail)
            Me.tabListDetail.Location = New System.Drawing.Point(0, 55)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(592, 377)
            Me.tabListDetail.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.grdList)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(584, 351)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'grdList
            '
            Me.grdList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdList.DataMember = ""
            Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdList.Location = New System.Drawing.Point(3, 3)
            Me.grdList.Name = "grdList"
            Me.grdList.ReadOnly = True
            Me.grdList.Size = New System.Drawing.Size(578, 345)
            Me.grdList.TabIndex = 0
            Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdList
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Código"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Descripción"
            Me.DataGridTextBoxColumn3.Width = 430
            '
            'tabDetail
            '
            Me.tabDetail.Controls.Add(Me.GroupBox1)
            Me.tabDetail.Location = New System.Drawing.Point(4, 22)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(584, 351)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'GroupBox1
            '
            Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox1.Controls.Add(Me.grdSettlements)
            Me.GroupBox1.Controls.Add(Me.grbOutCome)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(577, 340)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'grdSettlements
            '
            Me.grdSettlements.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdSettlements.DataMember = ""
            Me.grdSettlements.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdSettlements.Location = New System.Drawing.Point(8, 209)
            Me.grdSettlements.Name = "grdSettlements"
            Me.grdSettlements.Size = New System.Drawing.Size(561, 123)
            Me.grdSettlements.TabIndex = 1
            Me.grdSettlements.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdSettlements
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.Width = 0
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Tipo"
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.Width = 0
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Cuenta"
            Me.DataGridTextBoxColumn7.Width = 150
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.Width = 0
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Centro de Costo"
            Me.DataGridTextBoxColumn9.Width = 150
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.Width = 0
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Tercero"
            Me.DataGridTextBoxColumn11.Width = 200
            '
            'grbOutCome
            '
            Me.grbOutCome.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grbOutCome.Controls.Add(Me.grpValues)
            Me.grbOutCome.Controls.Add(Me.optActivedNo)
            Me.grbOutCome.Controls.Add(Me.optActivedYes)
            Me.grbOutCome.Controls.Add(Me.cboListAccountingDocument)
            Me.grbOutCome.Controls.Add(Me.btnAdd)
            Me.grbOutCome.Controls.Add(Me.lblAccountingDocument)
            Me.grbOutCome.Controls.Add(Me.txtDescription)
            Me.grbOutCome.Controls.Add(Me.lblDescription)
            Me.grbOutCome.Controls.Add(Me.lblDate)
            Me.grbOutCome.Controls.Add(Me.dtpDate)
            Me.grbOutCome.Controls.Add(Me.lblActived)
            Me.grbOutCome.Controls.Add(Me.txtCode)
            Me.grbOutCome.Controls.Add(Me.lblCode)
            Me.grbOutCome.Location = New System.Drawing.Point(8, 8)
            Me.grbOutCome.Name = "grbOutCome"
            Me.grbOutCome.Size = New System.Drawing.Size(561, 206)
            Me.grbOutCome.TabIndex = 0
            Me.grbOutCome.TabStop = False
            '
            'grpValues
            '
            Me.grpValues.Controls.Add(Me.txtQuota)
            Me.grpValues.Controls.Add(Me.lblQuota)
            Me.grpValues.Controls.Add(Me.txtBalance)
            Me.grpValues.Controls.Add(Me.lblBalance)
            Me.grpValues.Controls.Add(Me.txtAmount)
            Me.grpValues.Controls.Add(Me.lblAmount)
            Me.grpValues.Controls.Add(Me.txtTotalValue)
            Me.grpValues.Controls.Add(Me.lblTotalValue)
            Me.grpValues.Location = New System.Drawing.Point(8, 112)
            Me.grpValues.Name = "grpValues"
            Me.grpValues.Size = New System.Drawing.Size(547, 82)
            Me.grpValues.TabIndex = 1
            Me.grpValues.TabStop = False
            Me.grpValues.Text = "Valores"
            '
            'txtQuota
            '
            Me.txtQuota.Location = New System.Drawing.Point(368, 45)
            Me.txtQuota.Name = "txtQuota"
            Me.txtQuota.Size = New System.Drawing.Size(96, 20)
            Me.txtQuota.TabIndex = 33
            '
            'lblQuota
            '
            Me.lblQuota.AutoSize = True
            Me.lblQuota.Location = New System.Drawing.Point(264, 48)
            Me.lblQuota.Name = "lblQuota"
            Me.lblQuota.Size = New System.Drawing.Size(98, 13)
            Me.lblQuota.TabIndex = 34
            Me.lblQuota.Text = "Numero de Cuotas:"
            '
            'txtBalance
            '
            Me.txtBalance.Location = New System.Drawing.Point(81, 45)
            Me.txtBalance.Name = "txtBalance"
            Me.txtBalance.Size = New System.Drawing.Size(127, 20)
            Me.txtBalance.TabIndex = 31
            '
            'lblBalance
            '
            Me.lblBalance.AutoSize = True
            Me.lblBalance.Location = New System.Drawing.Point(7, 48)
            Me.lblBalance.Name = "lblBalance"
            Me.lblBalance.Size = New System.Drawing.Size(37, 13)
            Me.lblBalance.TabIndex = 32
            Me.lblBalance.Text = "Saldo:"
            '
            'txtAmount
            '
            Me.txtAmount.Location = New System.Drawing.Point(368, 20)
            Me.txtAmount.Name = "txtAmount"
            Me.txtAmount.Size = New System.Drawing.Size(96, 20)
            Me.txtAmount.TabIndex = 29
            '
            'lblAmount
            '
            Me.lblAmount.AutoSize = True
            Me.lblAmount.Location = New System.Drawing.Point(264, 23)
            Me.lblAmount.Name = "lblAmount"
            Me.lblAmount.Size = New System.Drawing.Size(40, 13)
            Me.lblAmount.TabIndex = 30
            Me.lblAmount.Text = "Monto:"
            '
            'txtTotalValue
            '
            Me.txtTotalValue.Location = New System.Drawing.Point(81, 20)
            Me.txtTotalValue.Name = "txtTotalValue"
            Me.txtTotalValue.Size = New System.Drawing.Size(127, 20)
            Me.txtTotalValue.TabIndex = 27
            '
            'lblTotalValue
            '
            Me.lblTotalValue.AutoSize = True
            Me.lblTotalValue.Location = New System.Drawing.Point(7, 23)
            Me.lblTotalValue.Name = "lblTotalValue"
            Me.lblTotalValue.Size = New System.Drawing.Size(34, 13)
            Me.lblTotalValue.TabIndex = 28
            Me.lblTotalValue.Text = "Total:"
            '
            'optActivedNo
            '
            Me.optActivedNo.Location = New System.Drawing.Point(147, 16)
            Me.optActivedNo.Name = "optActivedNo"
            Me.optActivedNo.Size = New System.Drawing.Size(40, 16)
            Me.optActivedNo.TabIndex = 18
            Me.optActivedNo.Text = "No"
            '
            'optActivedYes
            '
            Me.optActivedYes.Location = New System.Drawing.Point(89, 15)
            Me.optActivedYes.Name = "optActivedYes"
            Me.optActivedYes.Size = New System.Drawing.Size(40, 16)
            Me.optActivedYes.TabIndex = 17
            Me.optActivedYes.Text = "Si"
            '
            'cboListAccountingDocument
            '
            Me.cboListAccountingDocument.Location = New System.Drawing.Point(89, 40)
            Me.cboListAccountingDocument.Name = "cboListAccountingDocument"
            Me.cboListAccountingDocument.Size = New System.Drawing.Size(466, 21)
            Me.cboListAccountingDocument.TabIndex = 2
            '
            'btnAdd
            '
            Me.btnAdd.Location = New System.Drawing.Point(440, 200)
            Me.btnAdd.Name = "btnAdd"
            Me.btnAdd.Size = New System.Drawing.Size(96, 23)
            Me.btnAdd.TabIndex = 2
            Me.btnAdd.Text = "Agregar"
            '
            'lblAccountingDocument
            '
            Me.lblAccountingDocument.AutoSize = True
            Me.lblAccountingDocument.Location = New System.Drawing.Point(15, 43)
            Me.lblAccountingDocument.Name = "lblAccountingDocument"
            Me.lblAccountingDocument.Size = New System.Drawing.Size(65, 13)
            Me.lblAccountingDocument.TabIndex = 10
            Me.lblAccountingDocument.Text = "Documento:"
            '
            'txtDescription
            '
            Me.txtDescription.Location = New System.Drawing.Point(89, 93)
            Me.txtDescription.Name = "txtDescription"
            Me.txtDescription.Size = New System.Drawing.Size(466, 20)
            Me.txtDescription.TabIndex = 4
            '
            'lblDescription
            '
            Me.lblDescription.AutoSize = True
            Me.lblDescription.Location = New System.Drawing.Point(15, 91)
            Me.lblDescription.Name = "lblDescription"
            Me.lblDescription.Size = New System.Drawing.Size(66, 13)
            Me.lblDescription.TabIndex = 8
            Me.lblDescription.Text = "Descripción:"
            '
            'lblDate
            '
            Me.lblDate.AutoSize = True
            Me.lblDate.Location = New System.Drawing.Point(280, 16)
            Me.lblDate.Name = "lblDate"
            Me.lblDate.Size = New System.Drawing.Size(93, 13)
            Me.lblDate.TabIndex = 7
            Me.lblDate.Text = "Fecha Activación:"
            '
            'dtpDate
            '
            Me.dtpDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDate.Location = New System.Drawing.Point(376, 16)
            Me.dtpDate.Name = "dtpDate"
            Me.dtpDate.Size = New System.Drawing.Size(179, 20)
            Me.dtpDate.TabIndex = 1
            Me.dtpDate.Value = New Date(2004, 3, 29, 0, 0, 0, 0)
            '
            'lblActived
            '
            Me.lblActived.AutoSize = True
            Me.lblActived.Location = New System.Drawing.Point(15, 17)
            Me.lblActived.Name = "lblActived"
            Me.lblActived.Size = New System.Drawing.Size(40, 13)
            Me.lblActived.TabIndex = 0
            Me.lblActived.Text = "Activo:"
            '
            'txtCode
            '
            Me.txtCode.Location = New System.Drawing.Point(89, 67)
            Me.txtCode.Name = "txtCode"
            Me.txtCode.Size = New System.Drawing.Size(87, 20)
            Me.txtCode.TabIndex = 3
            '
            'lblCode
            '
            Me.lblCode.AutoSize = True
            Me.lblCode.Location = New System.Drawing.Point(15, 67)
            Me.lblCode.Name = "lblCode"
            Me.lblCode.Size = New System.Drawing.Size(43, 13)
            Me.lblCode.TabIndex = 0
            Me.lblCode.Text = "Código:"
            '
            'frmDifferedTransaction
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(592, 433)
            Me.Controls.Add(Me.tabListDetail)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmDifferedTransaction"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Comprobantes Diferidos"
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetail.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            CType(Me.grdSettlements, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grbOutCome.ResumeLayout(False)
            Me.grbOutCome.PerformLayout()
            Me.grpValues.ResumeLayout(False)
            Me.grpValues.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mintRowCount As Integer
        Private mintAccountingDocument As Integer
        Private mstrAccountingDocumentName As String
        Private mintThirdPartyID As Integer
        Private mstrThirdPartyName As String
        Private mintID As Integer
        Private mdsDetails As DataSet
        Private mblnValidate As Boolean
        Private mblnEdit As Boolean
        Private mblnOK As Boolean

        Public Property AccountingDocument() As Integer
            Get
                Return mintAccountingDocument
            End Get
            Set(ByVal Value As Integer)
                mintAccountingDocument = Value
            End Set
        End Property

        Public Property AccountingDocumentName() As String
            Get
                Return mstrAccountingDocumentName
            End Get
            Set(ByVal Value As String)
                mstrAccountingDocumentName = Value
            End Set
        End Property

        Public Property OK() As Boolean
            Get
                Return mblnOK
            End Get
            Set(ByVal Value As Boolean)
                mblnOK = Value
            End Set
        End Property

        Private Sub frmTransactions_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            gTlbSaveToolBarState(Me.Name)

            ListGrilla()
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdList)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdList, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdList, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar 
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()
                    Me.tabListDetail.SelectedTab = Me.tabDetail

                    Call gTlbDeActivateNavigation()

                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True
                    Me.tabListDetail.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.tabListDetail.SelectedTab = Me.tabList

                    mblnValidate = False
                Case 9 'Delete
                    Call DeleteItem()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub

        Private Sub NewItem()
            Call mListAccountingDocuments()
            Call mCreateDataSet()

            mintID = 0
            mintAccountingDocument = 0
            Me.txtCode.Text = ""
            Me.txtDescription.Text = ""
            Me.dtpDate.Text = ""
            Me.txtTotalValue.Text = ""
            Me.txtAmount.Text = ""
            Me.txtBalance.Text = ""
            Me.txtQuota.Text = ""
            Me.optActivedNo.Checked = True

            Me.grdSettlements.DataSource = mdsDetails.Tables("Details")
            Me.grdSettlements.TableStyles(0).MappingName = mdsDetails.Tables("Details").TableName
            Me.grdSettlements.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(1).MappingName = "Type"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(2).MappingName = "AccountID"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(3).MappingName = "AccountCode"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(4).MappingName = "CostCenterID"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(5).MappingName = "CostCenterCode"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(6).MappingName = "ThirdPartyID"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(7).MappingName = "ThirdPartyName"


            mblnValidate = True

            Me.tabDetail.Enabled = True
            Me.tabListDetail.SelectedTab = Me.tabDetail
        End Sub

        Private Sub EditItem()
            Dim objDifferedTransaction As New Transactions.clsDiffereds

            Call mListAccountingDocuments()
            Call mCreateDataSet()

            mintID = grdList.Item(grdList.CurrentCell.RowNumber, 0)

            Try
                With objDifferedTransaction
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintID
                    .Load()


                    Me.txtCode.Text = .Code
                    Me.cboListAccountingDocument.SelectedValue = .DocumentID
                    Me.txtDescription.Text = .Description
                    Me.dtpDate.Text = .ActivationDate
                    Me.txtTotalValue.Text = .TotalValue
                    Me.txtAmount.Text = .Amount
                    Me.txtBalance.Text = .Balance
                    Me.txtQuota.Text = .Quota

                    If .Actived = True Then
                        Me.optActivedYes.Checked = True

                    ElseIf .Actived = False Then
                        Me.optActivedNo.Checked = False
                    End If

                    mdsDetails = .DifferedTransactionDetails
                End With

                If mdsDetails.Tables.Count > 0 Then

                    mdsDetails.Tables(0).TableName = "Details"

                    Me.grdSettlements.DataSource = mdsDetails.Tables(0)
                    Me.grdSettlements.TableStyles(0).MappingName = mdsDetails.Tables(0).TableName
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(1).MappingName = "Type"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(2).MappingName = "AccountID"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(3).MappingName = "AccountCode"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(4).MappingName = "CostCenterID"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(5).MappingName = "CostCenterCode"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(6).MappingName = "ThirdPartyID"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(7).MappingName = "ThirdPartyName"

                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objDifferedTransaction = Nothing
            End Try

            mblnValidate = True

        End Sub

        Private Sub SaveItem()

            Dim objDiffered As New Transactions.clsDiffereds
            Dim dsTemp As DataSet
            Dim intIndex As Integer
            Dim objRow As DataRow

            dsTemp = mdsDetails
            mdsDetails = Nothing

            Call mCreateDataSet()

            For intIndex = 0 To dsTemp.Tables(0).Rows.Count - 1
                Select Case dsTemp.Tables(0).Rows(intIndex).RowState
                    Case DataRowState.Added
                        objRow = mdsDetails.Tables("Details").NewRow
                        objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item("ID")
                        objRow("DifferedID") = dsTemp.Tables(0).Rows(intIndex).Item("DifferedID")
                        objRow("Type") = dsTemp.Tables(0).Rows(intIndex).Item("Type")
                        objRow("AccountID") = dsTemp.Tables(0).Rows(intIndex).Item("AccountID")
                        objRow("AccountCode") = dsTemp.Tables(0).Rows(intIndex).Item("AccountCode")
                        objRow("CostCenterID") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterID")
                        objRow("CostCenterCode") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterCode")
                        objRow("ThirdPartyID") = dsTemp.Tables(0).Rows(intIndex).Item("ThirdPartyID")
                        objRow("ThirdPartyName") = dsTemp.Tables(0).Rows(intIndex).Item("ThirdPartyName")
                        objRow("Detail") = dsTemp.Tables(0).Rows(intIndex).Item("Detail")
                        objRow("Base") = dsTemp.Tables(0).Rows(intIndex).Item("Base")

                        mdsDetails.Tables("Details").Rows.Add(objRow)

                        objRow = Nothing
                    Case DataRowState.Modified
                        objRow = mdsDetails.Tables("Details").NewRow
                        objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item("ID")
                        objRow("DifferedID") = dsTemp.Tables(0).Rows(intIndex).Item("DifferedID")
                        objRow("Type") = dsTemp.Tables(0).Rows(intIndex).Item("Type")
                        objRow("AccountID") = dsTemp.Tables(0).Rows(intIndex).Item("AccountID")
                        objRow("AccountCode") = dsTemp.Tables(0).Rows(intIndex).Item("AccountCode")
                        objRow("CostCenterID") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterID")
                        objRow("CostCenterCode") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterCode")
                        objRow("ThirdPartyID") = dsTemp.Tables(0).Rows(intIndex).Item("ThirdPartyID")
                        objRow("ThirdPartyName") = dsTemp.Tables(0).Rows(intIndex).Item("ThirdPartyName")
                        objRow("Detail") = dsTemp.Tables(0).Rows(intIndex).Item("Detail")
                        objRow("Base") = dsTemp.Tables(0).Rows(intIndex).Item("Base")

                        mdsDetails.Tables("Details").Rows.Add(objRow)

                        objRow = Nothing
                    Case DataRowState.Unchanged
                        objRow = mdsDetails.Tables("Details").NewRow
                        objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item("ID")
                        objRow("DifferedID") = dsTemp.Tables(0).Rows(intIndex).Item("DifferedID")
                        objRow("Type") = dsTemp.Tables(0).Rows(intIndex).Item("Type")
                        objRow("AccountID") = dsTemp.Tables(0).Rows(intIndex).Item("AccountID")
                        objRow("AccountCode") = dsTemp.Tables(0).Rows(intIndex).Item("AccountCode")
                        objRow("CostCenterID") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterID")
                        objRow("CostCenterCode") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterCode")
                        objRow("ThirdPartyID") = dsTemp.Tables(0).Rows(intIndex).Item("ThirdPartyID")
                        objRow("ThirdPartyName") = dsTemp.Tables(0).Rows(intIndex).Item("ThirdPartyName")
                        objRow("Detail") = dsTemp.Tables(0).Rows(intIndex).Item("Detail")
                        objRow("Base") = dsTemp.Tables(0).Rows(intIndex).Item("Base")
                        mdsDetails.Tables("Details").Rows.Add(objRow)

                        objRow = Nothing
                End Select
            Next

            Try
                With objDiffered
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintID
                    .TransactionID = ReturnTransactionID(Me.cboListAccountingDocument.SelectedValue)
                    .Code = txtCode.Text
                    .DocumentID = Me.cboListAccountingDocument.SelectedValue
                    .Description = Me.txtDescription.Text
                    .ActivationDate = Me.dtpDate.Value

                    If Len(Me.txtTotalValue.Text) > 0 Then
                        .TotalValue = CType(Me.txtTotalValue.Text, Decimal)

                    Else
                        .TotalValue = 0
                    End If

                    If Len(Me.txtAmount.Text) > 0 Then
                        .Amount = CType(Me.txtAmount.Text, Decimal)

                    Else
                        .Amount = 0
                    End If

                    If Len(txtBalance.Text) > 0 Then
                        .Balance = CType(Me.txtBalance.Text, Decimal)

                    Else
                        .Balance = 0
                    End If

                    If Len(txtQuota.Text) > 0 Then
                        .Quota = CType(Me.txtQuota.Text, Decimal)

                    Else
                        .Quota = 0
                    End If

                    .Actived = optActivedYes.Checked

                    .DifferedTransactionDetails = mdsDetails

                    .Save(gstrUsuario)

                    Call ListGrilla()

                    Me.tabListDetail.SelectedTab = Me.tabList
                    'Me.tabDetail.Enabled = False

                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objDiffered = Nothing
            End Try

            mblnValidate = False
        End Sub

        Private Sub DeleteItem()

        End Sub

        Private Sub Search()

        End Sub

        Private Sub mListAccountingDocuments()
            Dim objListAccountingDocuments As AccountingDocuments.AccountingDocuments
            Dim dsAccountingDocuments As DataSet

            Try
                objListAccountingDocuments = New AccountingDocuments.AccountingDocuments

                With objListAccountingDocuments
                    .UdlFileName = gstrBackOfficeUDLName
                    .TransactionID = 0
                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    dsAccountingDocuments = .List()
                End With

                Me.cboListAccountingDocument.DataSource = Nothing
                Me.cboListAccountingDocument.Items.Clear()

                Me.cboListAccountingDocument.DataSource = dsAccountingDocuments.Tables(0)
                Me.cboListAccountingDocument.DisplayMember = "Name"
                Me.cboListAccountingDocument.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListAccountingDocuments = Nothing
            End Try
        End Sub

        Private Sub ListGrilla()
            Dim objDiffereds As New Transactions.clsDiffereds
            Dim dsDataSet As New DataSet

            Try
                objDiffereds.UdlFileName = gstrBackOfficeUDLName
                objDiffereds.Code = ""
                objDiffereds.TransactionID = 0
                objDiffereds.DocumentID = 0
                objDiffereds.TravelAgencyID = gintTravelAgencyID

                dsDataSet = objDiffereds.List

                Me.grdList.DataSource = dsDataSet.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsDataSet.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "Code"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Description"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objDiffereds = Nothing
            End Try
        End Sub

        Private Sub mCreateDataSet()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsDetails = New DataSet

            dtDataTable = New DataTable("Details")

            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("DifferedID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Type", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("AccountID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("AccountCode", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("CostCenterID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("CostCenterCode", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("ThirdPartyID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("ThirdPartyName", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Detail", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Base", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsDetails.Tables.Add(dtDataTable)
            dtDataTable = Nothing
            dcDataColumn = Nothing
        End Sub

        Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
            Dim objNewForm As New frmDifferedTransactionsDetail

            objNewForm.DifferedTransactionID = mintID
            objNewForm.blnEdit = False
            objNewForm.Details = mdsDetails
            objNewForm.ShowDialog()

            mdsDetails = objNewForm.Details

            objNewForm = Nothing

        End Sub

        Private Sub grdSettlements_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdSettlements.Click
            If IsDBNull(grdSettlements.CurrentCell.RowNumber) = False Then
                Dim objNewForm As New frmDifferedTransactionsDetail
                objNewForm.RowNumber = grdSettlements.CurrentCell.RowNumber
                objNewForm.Details = mdsDetails
                objNewForm.blnEdit = True
                objNewForm.ShowDialog()

                mdsDetails = objNewForm.Details

                objNewForm = Nothing

                grdSettlements.Refresh()
            End If
        End Sub

        Private Function ReturnTransactionID(ByVal intDocumentID As Integer) As Integer
            Dim objAccountingDocument As AccountingDocuments.AccountingDocuments
            Dim dsAccountingDocument As DataSet

            Try
                objAccountingDocument = New AccountingDocuments.AccountingDocuments

                With objAccountingDocument
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = intDocumentID
                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    .Load()

                    Return .TransactionID
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objAccountingDocument = Nothing
            End Try
        End Function

        Private Sub frmDifferedTransaction_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmDifferedTransaction_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub frmDifferedTransaction_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            gTlbActivateNavigation()
            gTlbActivatedEdition()
        End Sub

        Private Sub txtTotalValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTotalValue.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtQuota_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtQuota.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtAmount_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAmount.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtBalance_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBalance.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtTotalValue_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTotalValue.TextChanged
            Me.txtBalance.Text = Me.txtTotalValue.Text
        End Sub

        Private Sub tabListDetail_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tabListDetail.SelectedIndexChanged
            If Me.tabListDetail.SelectedTab Is Me.tabDetail Then
                If Me.grdList.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub
    End Class

End Namespace

