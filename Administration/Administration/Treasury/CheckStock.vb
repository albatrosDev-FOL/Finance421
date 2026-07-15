Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmCheckStock
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents dtpIssueDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblAccountNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCreationDate As IntegraMenuUserC.uscLabel
        Friend WithEvents lblFinal As IntegraMenuUserC.uscLabel
        Friend WithEvents txtInitial As System.Windows.Forms.TextBox
        Friend WithEvents lblInitial As IntegraMenuUserC.uscLabel
        Friend WithEvents txtFinal As System.Windows.Forms.TextBox
        Friend WithEvents cboAccountNumber As System.Windows.Forms.ComboBox
        Friend WithEvents lblRemaining As IntegraMenuUserC.uscLabel
        Friend WithEvents txtRemaining As System.Windows.Forms.TextBox
        Friend WithEvents tabListStockCheck As System.Windows.Forms.TabControl
        Friend WithEvents grdListChecks As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents btnRefresh As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCheckStock))
        Me.tabListStockCheck = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.btnRefresh = New IntegraMenuUserC.uscIntegraBoton()
        Me.grdListChecks = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblRemaining = New IntegraMenuUserC.uscLabel()
        Me.txtRemaining = New System.Windows.Forms.TextBox()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.cboAccountNumber = New System.Windows.Forms.ComboBox()
        Me.txtInitial = New System.Windows.Forms.TextBox()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.dtpIssueDate = New System.Windows.Forms.DateTimePicker()
        Me.txtFinal = New System.Windows.Forms.TextBox()
        Me.lblAccountNumber = New IntegraMenuUserC.uscLabel()
        Me.lblCreationDate = New IntegraMenuUserC.uscLabel()
        Me.tabListStockCheck.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListChecks,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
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
        'tabListStockCheck
        '
        Me.tabListStockCheck.Controls.Add(Me.tabList)
        Me.tabListStockCheck.Controls.Add(Me.tabDetail)
        Me.tabListStockCheck.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabListStockCheck.Location = New System.Drawing.Point(0, 59)
        Me.tabListStockCheck.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabListStockCheck.Multiline = true
        Me.tabListStockCheck.Name = "tabListStockCheck"
        Me.tabListStockCheck.SelectedIndex = 0
        Me.tabListStockCheck.Size = New System.Drawing.Size(4097, 1933)
        Me.tabListStockCheck.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.btnRefresh)
        Me.tabList.Controls.Add(Me.grdListChecks)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(4081, 1885)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Location = New System.Drawing.Point(3733, 1831)
        Me.btnRefresh.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(329, 42)
        Me.btnRefresh.TabIndex = 1
        Me.btnRefresh.Text = "Refrescar Lista"
        '
        'grdListChecks
        '
        Me.grdListChecks.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListChecks.DataMember = ""
        Me.grdListChecks.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListChecks.Location = New System.Drawing.Point(7, 6)
        Me.grdListChecks.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdListChecks.Name = "grdListChecks"
        Me.grdListChecks.ReadOnly = true
        Me.grdListChecks.Size = New System.Drawing.Size(4066, 1813)
        Me.grdListChecks.TabIndex = 0
        Me.grdListChecks.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1, Me.DataGridTableStyle2})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListChecks
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn16})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.Width = 0
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "Banco"
        Me.DataGridTextBoxColumn6.Width = 120
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Cuenta"
        Me.DataGridTextBoxColumn2.Width = 0
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Inicial"
        Me.DataGridTextBoxColumn3.Width = 200
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Final"
        Me.DataGridTextBoxColumn4.Width = 150
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Saldo"
        Me.DataGridTextBoxColumn5.Width = 75
        '
        'DataGridTextBoxColumn14
        '
        Me.DataGridTextBoxColumn14.Format = ""
        Me.DataGridTextBoxColumn14.FormatInfo = Nothing
        Me.DataGridTextBoxColumn14.HeaderText = "Fecha de Creación"
        Me.DataGridTextBoxColumn14.Width = 75
        '
        'DataGridTextBoxColumn16
        '
        Me.DataGridTextBoxColumn16.Format = ""
        Me.DataGridTextBoxColumn16.FormatInfo = Nothing
        Me.DataGridTextBoxColumn16.HeaderText = "BankAccountTypeID"
        Me.DataGridTextBoxColumn16.Width = 0
        '
        'DataGridTableStyle2
        '
        Me.DataGridTableStyle2.DataGrid = Me.grdListChecks
        Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13})
        Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle2.ReadOnly = true
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = ""
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.HeaderText = "ID"
        Me.DataGridTextBoxColumn7.Width = 0
        '
        'DataGridTextBoxColumn8
        '
        Me.DataGridTextBoxColumn8.Format = ""
        Me.DataGridTextBoxColumn8.FormatInfo = Nothing
        Me.DataGridTextBoxColumn8.HeaderText = "Fecha de Emisión"
        Me.DataGridTextBoxColumn8.Width = 70
        '
        'DataGridTextBoxColumn15
        '
        Me.DataGridTextBoxColumn15.Format = ""
        Me.DataGridTextBoxColumn15.FormatInfo = Nothing
        Me.DataGridTextBoxColumn15.HeaderText = "CheckID"
        Me.DataGridTextBoxColumn15.Width = 50
        '
        'DataGridTextBoxColumn9
        '
        Me.DataGridTextBoxColumn9.Format = ""
        Me.DataGridTextBoxColumn9.FormatInfo = Nothing
        Me.DataGridTextBoxColumn9.HeaderText = "Número"
        Me.DataGridTextBoxColumn9.Width = 70
        '
        'DataGridTextBoxColumn10
        '
        Me.DataGridTextBoxColumn10.Format = ""
        Me.DataGridTextBoxColumn10.FormatInfo = Nothing
        Me.DataGridTextBoxColumn10.HeaderText = "Valor"
        Me.DataGridTextBoxColumn10.Width = 80
        '
        'DataGridTextBoxColumn11
        '
        Me.DataGridTextBoxColumn11.Format = ""
        Me.DataGridTextBoxColumn11.FormatInfo = Nothing
        Me.DataGridTextBoxColumn11.HeaderText = "Beneficiaro"
        Me.DataGridTextBoxColumn11.Width = 75
        '
        'DataGridTextBoxColumn12
        '
        Me.DataGridTextBoxColumn12.Format = ""
        Me.DataGridTextBoxColumn12.FormatInfo = Nothing
        Me.DataGridTextBoxColumn12.HeaderText = "No Egreso"
        Me.DataGridTextBoxColumn12.Width = 70
        '
        'DataGridTextBoxColumn13
        '
        Me.DataGridTextBoxColumn13.Format = ""
        Me.DataGridTextBoxColumn13.FormatInfo = Nothing
        Me.DataGridTextBoxColumn13.HeaderText = "Estado"
        Me.DataGridTextBoxColumn13.Width = 70
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(1917, 900)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.lblRemaining)
        Me.GroupBox1.Controls.Add(Me.txtRemaining)
        Me.GroupBox1.Controls.Add(Me.lblFinal)
        Me.GroupBox1.Controls.Add(Me.cboAccountNumber)
        Me.GroupBox1.Controls.Add(Me.txtInitial)
        Me.GroupBox1.Controls.Add(Me.lblInitial)
        Me.GroupBox1.Controls.Add(Me.dtpIssueDate)
        Me.GroupBox1.Controls.Add(Me.txtFinal)
        Me.GroupBox1.Controls.Add(Me.lblAccountNumber)
        Me.GroupBox1.Controls.Add(Me.lblCreationDate)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 14)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1077, 404)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'lblRemaining
        '
        Me.lblRemaining.AutoSize = true
        Me.lblRemaining.Location = New System.Drawing.Point(37, 256)
        Me.lblRemaining.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblRemaining.Name = "lblRemaining"
        Me.lblRemaining.Size = New System.Drawing.Size(73, 26)
        Me.lblRemaining.TabIndex = 37
        Me.lblRemaining.Text = "Stock:"
        '
        'txtRemaining
        '
        Me.txtRemaining.Enabled = false
        Me.txtRemaining.Location = New System.Drawing.Point(280, 250)
        Me.txtRemaining.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtRemaining.MaxLength = 50
        Me.txtRemaining.Name = "txtRemaining"
        Me.txtRemaining.Size = New System.Drawing.Size(212, 32)
        Me.txtRemaining.TabIndex = 4
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(37, 204)
        Me.lblFinal.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(149, 26)
        Me.lblFinal.TabIndex = 33
        Me.lblFinal.Text = "Número Final:"
        '
        'cboAccountNumber
        '
        Me.cboAccountNumber.ItemHeight = 26
        Me.cboAccountNumber.Location = New System.Drawing.Point(280, 92)
        Me.cboAccountNumber.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboAccountNumber.Name = "cboAccountNumber"
        Me.cboAccountNumber.Size = New System.Drawing.Size(758, 34)
        Me.cboAccountNumber.TabIndex = 1
        '
        'txtInitial
        '
        Me.txtInitial.Location = New System.Drawing.Point(280, 146)
        Me.txtInitial.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtInitial.MaxLength = 50
        Me.txtInitial.Name = "txtInitial"
        Me.txtInitial.Size = New System.Drawing.Size(212, 32)
        Me.txtInitial.TabIndex = 2
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(37, 152)
        Me.lblInitial.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(158, 26)
        Me.lblInitial.TabIndex = 28
        Me.lblInitial.Text = "Número Inicial:"
        '
        'dtpIssueDate
        '
        Me.dtpIssueDate.Enabled = false
        Me.dtpIssueDate.Location = New System.Drawing.Point(280, 40)
        Me.dtpIssueDate.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.dtpIssueDate.Name = "dtpIssueDate"
        Me.dtpIssueDate.Size = New System.Drawing.Size(463, 32)
        Me.dtpIssueDate.TabIndex = 0
        '
        'txtFinal
        '
        Me.txtFinal.Location = New System.Drawing.Point(280, 198)
        Me.txtFinal.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtFinal.MaxLength = 50
        Me.txtFinal.Name = "txtFinal"
        Me.txtFinal.Size = New System.Drawing.Size(212, 32)
        Me.txtFinal.TabIndex = 3
        '
        'lblAccountNumber
        '
        Me.lblAccountNumber.AutoSize = true
        Me.lblAccountNumber.Location = New System.Drawing.Point(37, 98)
        Me.lblAccountNumber.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblAccountNumber.Name = "lblAccountNumber"
        Me.lblAccountNumber.Size = New System.Drawing.Size(202, 26)
        Me.lblAccountNumber.TabIndex = 6
        Me.lblAccountNumber.Text = "Número de Cuenta:"
        '
        'lblCreationDate
        '
        Me.lblCreationDate.AutoSize = true
        Me.lblCreationDate.Location = New System.Drawing.Point(37, 52)
        Me.lblCreationDate.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCreationDate.Name = "lblCreationDate"
        Me.lblCreationDate.Size = New System.Drawing.Size(195, 26)
        Me.lblCreationDate.TabIndex = 3
        Me.lblCreationDate.Text = "Fecha deCreación:"
        '
        'frmCheckStock
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabListStockCheck)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmCheckStock"
        Me.Size = New System.Drawing.Size(4097, 1992)
        Me.Controls.SetChildIndex(Me.tabListStockCheck, 0)
        Me.tabListStockCheck.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListChecks,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region   
     Private mintItemNumber As Integer
        Private mintRowCount As Integer

        Private Sub frmCheckStock_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call LoadForm()
        End Sub

        Private Sub LoadForm()
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)


            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False

            Call ListGrilla()
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListChecks)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListChecks)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListChecks, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListChecks, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar              
                    Call gTlbDeActivateNavigation()
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbSaveToolBarState(Me.Name)

                    Me.txtInitial.Enabled = False
                    Me.txtFinal.Enabled = False
                    Call EditItem()
                    Me.tabDetail.Enabled = True
                    Me.tabListStockCheck.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.tabListStockCheck.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()
            If ListAccountNumber(True) = False Then
                Exit Sub
            End If

            Me.txtInitial.Enabled = True
            Me.txtFinal.Enabled = True
            Me.tabListStockCheck.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True

            mintItemNumber = 0
            Me.txtFinal.Text = "0"
            Me.txtInitial.Text = "0"
            Me.txtRemaining.Text = "0"
            Me.cboAccountNumber.Enabled = True
            Me.cboAccountNumber.SelectedIndex = 0

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub EditItem()
            Me.cboAccountNumber.Enabled = False
            Call ListAccountNumber(False)
            Dim objStockCheck As Checks.clsCheckStock
            Dim strAccountNumber As String
            Dim intBankID As Integer

            mintItemNumber = Me.grdListChecks.Item(Me.grdListChecks.CurrentCell.RowNumber, 0)

            Try
                objStockCheck = New Checks.clsCheckStock

                With objStockCheck
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintItemNumber
                    .Load()

                    Me.txtFinal.Text = CType(.Final, String)
                    Me.txtInitial.Text = CType(.Initial, String)
                    Me.txtRemaining.Text = CType(.Remaining, String)
                    strAccountNumber = .AccountNumber
                    intBankID = .BankID
                    Me.cboAccountNumber.SelectedValue = .BankID & "-" & .AccountNumber
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objStockCheck = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objStockCheck As Checks.clsCheckStock
            Dim intNumberCheck As Integer
            Dim bAhorros As Boolean
            bAhorros = False
            Dim sMessage As String

            Try
                objStockCheck = New Checks.clsCheckStock
                intNumberCheck = CType(Me.txtFinal.Text, Integer) - CType(Me.txtInitial.Text, Integer) + 1

                With objStockCheck
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintItemNumber
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .CreationDate = CType(Format(Me.dtpIssueDate.Value, "MM/dd/yyyy"), String)
                    .Final = CType(Me.txtFinal.Text, Integer)
                    .Initial = CType(Me.txtInitial.Text, Integer)
                    .Remaining = CType(Me.txtInitial.Text, Integer)
                    .AccountNumber = CType(ReturnAccountNumber(Me.cboAccountNumber.SelectedValue), String)
                    .BankID = CType(ReturnBankID(Me.cboAccountNumber.SelectedValue), Integer)

                    If Me.cboAccountNumber.Text.ToUpper().EndsWith("-(AHORROS)") Then bAhorros = True

                    If .VerifyIfCheckStockExists.Tables(0).Rows.Count = 0 Then
                        If bAhorros Then
                            sMessage = "Se ingresaran " & intNumberCheck.ToString & " comprobantes, Esta seguro?"
                        Else
                            sMessage = "Se ingresaran " & intNumberCheck.ToString & " Cheques, Esta seguro?"
                        End If
                        If MessageBox.Show(sMessage, "Información", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                            .Save(gstrUsuario)
                        End If
                    Else
                        If bAhorros Then
                            MsgBox("¡El stock ya existe o algún comprobante se encuentra en un stock ya creado!")
                        Else
                            MsgBox("¡El stock ya existe o algún cheque se encuentra en un stock ya creado!")
                        End If
                        Exit Sub
                    End If
                End With

                Call gTlbActivateNavigation()
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                Call gTlbSaveToolBarState(Me.Name)

                Call ListGrilla()

                Me.tabDetail.Enabled = False
                Me.tabListStockCheck.SelectedTab = Me.tabList

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objStockCheck = Nothing
            End Try
        End Sub

        Private Function ListGrilla()
            Dim objCheckStock As New Checks.clsCheckStock
            Dim dsDataSet As New DataSet

            Try
                objCheckStock.UdlFileName = gstrBackOfficeUDLName
                objCheckStock.AgencyBranchID = gintTravelAgencyBranchID
                objCheckStock.BankID = 0
                objCheckStock.AccountNumber = ""
                dsDataSet = objCheckStock.List

                mintRowCount = dsDataSet.Tables(0).Rows.Count - 1

                Dim RelSubProductsSupplier As New DataRelation("Cheques-Cupones", dsDataSet.Tables(0).Columns(0), _
                dsDataSet.Tables(1).Columns(0))

                dsDataSet.Relations.Add(RelSubProductsSupplier)
                Me.grdListChecks.DataSource = dsDataSet.Tables(0)

                Me.grdListChecks.TableStyles(0).MappingName = dsDataSet.Tables(0).TableName
                Me.grdListChecks.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListChecks.TableStyles(0).GridColumnStyles(1).MappingName = "BankName"
                Me.grdListChecks.TableStyles(0).GridColumnStyles(2).MappingName = "AccountNumber"
                Me.grdListChecks.TableStyles(0).GridColumnStyles(3).MappingName = "Initial"
                Me.grdListChecks.TableStyles(0).GridColumnStyles(4).MappingName = "Final"
                Me.grdListChecks.TableStyles(0).GridColumnStyles(5).MappingName = "Remaining"
                Me.grdListChecks.TableStyles(0).GridColumnStyles(6).MappingName = "CreationDate"
                Me.grdListChecks.TableStyles(0).GridColumnStyles(7).MappingName = "BankAccountTypeID"

                Me.grdListChecks.TableStyles(1).MappingName = dsDataSet.Tables(1).TableName
                Me.grdListChecks.TableStyles(1).GridColumnStyles(0).MappingName = "CheckStockID"
                Me.grdListChecks.TableStyles(1).GridColumnStyles(1).MappingName = "IssueDate"
                Me.grdListChecks.TableStyles(1).GridColumnStyles(2).MappingName = "CheckID"
                Me.grdListChecks.TableStyles(1).GridColumnStyles(3).MappingName = "CheckNumber"
                Me.grdListChecks.TableStyles(1).GridColumnStyles(4).MappingName = "Amount"
                Me.grdListChecks.TableStyles(1).GridColumnStyles(5).MappingName = "Beneficiary"
                Me.grdListChecks.TableStyles(1).GridColumnStyles(6).MappingName = "EgresoNumber"
                Me.grdListChecks.TableStyles(1).GridColumnStyles(7).MappingName = "Name"
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCheckStock = Nothing
            End Try
        End Function

        Private Sub DisableControls()
            Dim mintItemNumber As Integer = grdListChecks.Item(grdListChecks.CurrentCell.RowNumber, 0)
            If mintItemNumber > 0 Then
                Me.txtInitial.Enabled = False
                Me.txtFinal.Enabled = False
                Me.cboAccountNumber.Enabled = False
                Me.dtpIssueDate.Enabled = False
            End If
        End Sub

        Private Function ListAccountNumber(ByVal onlyActive As Boolean) As Boolean
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.BankAccountTypeID = 0 ' AARENAS 20070104 Se cargan cuentas de ahorros y corrientes

                dsDataSet = objTreasury.ListNumberAndBankPerType(onlyActive)

                If IsNothing(dsDataSet) = False Then
                    If dsDataSet.Tables(0).Rows.Count > 0 Then
                        ' cboAccountNumber.Items.Clear()
                        Me.cboAccountNumber.DataSource = dsDataSet.Tables(0)
                        Me.cboAccountNumber.DisplayMember = "BankAndNumber"
                        Me.cboAccountNumber.ValueMember = "BankIDAndNumber"
                        Return True
                    Else
                        MessageBox.Show("¡No hay cuentas de ahorros o corrientes creadas!")
                        Return False
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show("¡Ocurrio un error al cargar las cuentas!")
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Function ReturnBankID(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, 1, intPos - 1)
            Return strBankID
        End Function

        Function ReturnAccountNumber(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intLen = Len(strString)
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, intPos + 1, intLen - intPos)
            Return strBankID
        End Function

        Private Sub tabListStockCheck_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListStockCheck.SelectedIndexChanged
            'If Me.tabListStockCheck.SelectedTab Is Me.tabDetail Then
            '    If Me.grdListChecks.DataSource.Rows.Count > 0 Then
            '        Call EditItem()
            '    End If
            'End If
        End Sub

        Private Sub Search()
        End Sub

        Private Sub DeleteItem()
            Dim strMessage As String
            Dim intChechkID As Integer
            Dim objStockCheck As Checks.clsCheckStock
            Dim bAhorros As Boolean
            Dim strMsgTitle As String = ""
            Dim blnCheck As Boolean
            If Not Me.grdListChecks.DataSource Is Nothing Then
                If Me.grdListChecks.DataSource.Rows.count > 0 Then

                    ''If CType(Me.grdListChecks.Item(grdListChecks.CurrentCell.RowNumber, 7), Integer) = 1 Then
                    ''    bAhorros = True
                    ''    strMsgTitle = "Talonera"
                    ''Else
                    ''    bAhorros = False
                    ''    strMsgTitle = "Chequera"
                    ''End If
                    blnCheck = Integer.TryParse(Me.grdListChecks.Item(grdListChecks.CurrentCell.RowNumber, 7), 0)
                    If blnCheck = True Then
                        If CType(Me.grdListChecks.Item(grdListChecks.CurrentCell.RowNumber, 7), Integer) = 1 Then
                            bAhorros = True
                            strMsgTitle = "Talonera"
                        Else
                            bAhorros = False
                            strMsgTitle = "Chequera"
                        End If
                    Else
                        Exit Sub
                    End If

                    strMessage = " Esta Seguro de eliminar la " & strMsgTitle & " de la Cuenta: " & Me.grdListChecks.Item(grdListChecks.CurrentCell.RowNumber, 2) & vbLf
                    strMessage = strMessage & " del Banco " & Me.grdListChecks.Item(grdListChecks.CurrentCell.RowNumber, 1) & vbLf
                    strMessage = strMessage & " Iniciando con el Numero: " & Me.grdListChecks.Item(grdListChecks.CurrentCell.RowNumber, 3) & vbLf
                    strMessage = strMessage & " Finaliza  con el Numero: " & Me.grdListChecks.Item(grdListChecks.CurrentCell.RowNumber, 4)

                    If MessageBox.Show(strMessage, strMsgTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                        intChechkID = Me.grdListChecks.Item(grdListChecks.CurrentCell.RowNumber, 0)
                        Try
                            objStockCheck = New Checks.clsCheckStock
                            With objStockCheck
                                .UdlFileName = gstrBackOfficeUDLName
                                .ID = intChechkID
                                If .VerifyIfCheckStockUse = True Then
                                    If bAhorros Then
                                        MessageBox.Show("Ya existen recibos utilizados de esta talonera", strMsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
                                    Else
                                        MessageBox.Show("Ya existen cheques utilizados de esta chequera", strMsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
                                    End If
                                Else
                                    .UdlFileName = gstrBackOfficeUDLName
                                    .ID = intChechkID
                                    If .Delete(gstrUsuario) = False Then
                                        MessageBox.Show("No se pudo eliminar la " & strMsgTitle.ToLower() & ", Intente mas tarde", strMsgTitle, MessageBoxButtons.OK)
                                    Else
                                        MessageBox.Show(strMsgTitle & " eliminada", strMsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
                                        Call ListGrilla()
                                    End If
                                End If
                            End With
                        Catch ex As Exception
                            MessageBox.Show(ex.Message, strMsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End Try
                    End If
                Else
                    MessageBox.Show("No Hay ninguna chequera o talonera para eliminar", strMsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Else
                MessageBox.Show("No Hay ninguna chequera o talonera para eliminar", strMsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub btnRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click
            Call LoadForm()
        End Sub
    End Class
End Namespace


