Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace SalesBudget_IO
    Public Class frmSalesBudget
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase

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
        Friend WithEvents tabListBudget As System.Windows.Forms.TabPage
        Friend WithEvents grdListSalesBudget As System.Windows.Forms.DataGrid
        Friend WithEvents tabDetailBudget As System.Windows.Forms.TabPage
        Friend WithEvents cboProductType As System.Windows.Forms.ComboBox
        Friend WithEvents txtEmployeeDocument As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents dtpBudgetMonth As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents txtEmployeeName As System.Windows.Forms.TextBox
        Friend WithEvents txtBudget As System.Windows.Forms.TextBox
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents dgtcEmployee As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcEmployeeType As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcProductType As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcMonth As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcBudgetValue As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdSearchEmployee As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents optAgent As System.Windows.Forms.RadioButton
        Friend WithEvents optSalesman As System.Windows.Forms.RadioButton
        Friend WithEvents tabSalesBudget As System.Windows.Forms.TabControl
        Friend WithEvents cmdSalesReport As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dgtcEmployeeID As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcProductTypeId As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesBudget))
        Me.tabSalesBudget = New System.Windows.Forms.TabControl()
        Me.tabListBudget = New System.Windows.Forms.TabPage()
        Me.grdListSalesBudget = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.dgtcEmployee = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.dgtcEmployeeType = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.dgtcProductType = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.dgtcMonth = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.dgtcBudgetValue = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.dgtcEmployeeID = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.dgtcProductTypeId = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetailBudget = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmdSalesReport = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.dtpBudgetMonth = New System.Windows.Forms.DateTimePicker()
        Me.txtBudget = New System.Windows.Forms.TextBox()
        Me.cboProductType = New System.Windows.Forms.ComboBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.cmdSearchEmployee = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtEmployeeDocument = New System.Windows.Forms.TextBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.txtEmployeeName = New System.Windows.Forms.TextBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.optAgent = New System.Windows.Forms.RadioButton()
        Me.optSalesman = New System.Windows.Forms.RadioButton()
        Me.tabSalesBudget.SuspendLayout
        Me.tabListBudget.SuspendLayout
        CType(Me.grdListSalesBudget,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetailBudget.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.GroupBox4.SuspendLayout
        Me.GroupBox3.SuspendLayout
        Me.GroupBox2.SuspendLayout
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
        'tabSalesBudget
        '
        Me.tabSalesBudget.Controls.Add(Me.tabListBudget)
        Me.tabSalesBudget.Controls.Add(Me.tabDetailBudget)
        Me.tabSalesBudget.Location = New System.Drawing.Point(0, 59)
        Me.tabSalesBudget.Multiline = true
        Me.tabSalesBudget.Name = "tabSalesBudget"
        Me.tabSalesBudget.SelectedIndex = 0
        Me.tabSalesBudget.Size = New System.Drawing.Size(448, 342)
        Me.tabSalesBudget.TabIndex = 1
        '
        'tabListBudget
        '
        Me.tabListBudget.Controls.Add(Me.grdListSalesBudget)
        Me.tabListBudget.Location = New System.Drawing.Point(4, 22)
        Me.tabListBudget.Name = "tabListBudget"
        Me.tabListBudget.Size = New System.Drawing.Size(440, 316)
        Me.tabListBudget.TabIndex = 0
        Me.tabListBudget.Text = "Lista"
        '
        'grdListSalesBudget
        '
        Me.grdListSalesBudget.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListSalesBudget.DataMember = ""
        Me.grdListSalesBudget.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListSalesBudget.Location = New System.Drawing.Point(3, 3)
        Me.grdListSalesBudget.Name = "grdListSalesBudget"
        Me.grdListSalesBudget.ReadOnly = true
        Me.grdListSalesBudget.Size = New System.Drawing.Size(431, 310)
        Me.grdListSalesBudget.TabIndex = 0
        Me.grdListSalesBudget.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListSalesBudget
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.dgtcEmployee, Me.dgtcEmployeeType, Me.dgtcProductType, Me.dgtcMonth, Me.dgtcBudgetValue, Me.dgtcEmployeeID, Me.dgtcProductTypeId})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'dgtcEmployee
        '
        Me.dgtcEmployee.Format = ""
        Me.dgtcEmployee.FormatInfo = Nothing
        Me.dgtcEmployee.HeaderText = "Empleado"
        Me.dgtcEmployee.Width = 75
        '
        'dgtcEmployeeType
        '
        Me.dgtcEmployeeType.Format = ""
        Me.dgtcEmployeeType.FormatInfo = Nothing
        Me.dgtcEmployeeType.HeaderText = "Tipo"
        Me.dgtcEmployeeType.Width = 75
        '
        'dgtcProductType
        '
        Me.dgtcProductType.Format = ""
        Me.dgtcProductType.FormatInfo = Nothing
        Me.dgtcProductType.HeaderText = "Tipo Producto"
        Me.dgtcProductType.Width = 75
        '
        'dgtcMonth
        '
        Me.dgtcMonth.Format = ""
        Me.dgtcMonth.FormatInfo = Nothing
        Me.dgtcMonth.HeaderText = "Mes"
        Me.dgtcMonth.Width = 75
        '
        'dgtcBudgetValue
        '
        Me.dgtcBudgetValue.Alignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.dgtcBudgetValue.Format = "###,###,###.00"
        Me.dgtcBudgetValue.FormatInfo = Nothing
        Me.dgtcBudgetValue.HeaderText = "Valor"
        Me.dgtcBudgetValue.Width = 110
        '
        'dgtcEmployeeID
        '
        Me.dgtcEmployeeID.Format = ""
        Me.dgtcEmployeeID.FormatInfo = Nothing
        Me.dgtcEmployeeID.Width = 0
        '
        'dgtcProductTypeId
        '
        Me.dgtcProductTypeId.Format = ""
        Me.dgtcProductTypeId.FormatInfo = Nothing
        Me.dgtcProductTypeId.Width = 0
        '
        'tabDetailBudget
        '
        Me.tabDetailBudget.Controls.Add(Me.GroupBox1)
        Me.tabDetailBudget.Location = New System.Drawing.Point(4, 22)
        Me.tabDetailBudget.Name = "tabDetailBudget"
        Me.tabDetailBudget.Size = New System.Drawing.Size(440, 316)
        Me.tabDetailBudget.TabIndex = 1
        Me.tabDetailBudget.Text = "Detalle"
        Me.tabDetailBudget.Visible = false
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.cmdSalesReport)
        Me.GroupBox1.Controls.Add(Me.GroupBox4)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 1)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(431, 312)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'cmdSalesReport
        '
        Me.cmdSalesReport.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.cmdSalesReport.Location = New System.Drawing.Point(326, 287)
        Me.cmdSalesReport.Name = "cmdSalesReport"
        Me.cmdSalesReport.Size = New System.Drawing.Size(96, 21)
        Me.cmdSalesReport.TabIndex = 27
        Me.cmdSalesReport.Text = "Ver Ejecución"
        Me.cmdSalesReport.Visible = false
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.Label2)
        Me.GroupBox4.Controls.Add(Me.Label5)
        Me.GroupBox4.Controls.Add(Me.dtpBudgetMonth)
        Me.GroupBox4.Controls.Add(Me.txtBudget)
        Me.GroupBox4.Controls.Add(Me.cboProductType)
        Me.GroupBox4.Controls.Add(Me.Label4)
        Me.GroupBox4.Location = New System.Drawing.Point(6, 146)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(416, 126)
        Me.GroupBox4.TabIndex = 26
        Me.GroupBox4.TabStop = false
        Me.GroupBox4.Text = "Datos del Presupuesto"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(16, 33)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(89, 13)
        Me.Label2.TabIndex = 15
        Me.Label2.Text = "Tipo de Producto"
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(16, 86)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(93, 13)
        Me.Label5.TabIndex = 23
        Me.Label5.Text = "Valor Presupuesto"
        '
        'dtpBudgetMonth
        '
        Me.dtpBudgetMonth.CustomFormat = "MM/yyyy"
        Me.dtpBudgetMonth.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpBudgetMonth.Location = New System.Drawing.Point(172, 57)
        Me.dtpBudgetMonth.Name = "dtpBudgetMonth"
        Me.dtpBudgetMonth.Size = New System.Drawing.Size(157, 20)
        Me.dtpBudgetMonth.TabIndex = 19
        '
        'txtBudget
        '
        Me.txtBudget.Location = New System.Drawing.Point(172, 83)
        Me.txtBudget.Name = "txtBudget"
        Me.txtBudget.Size = New System.Drawing.Size(157, 20)
        Me.txtBudget.TabIndex = 22
        '
        'cboProductType
        '
        Me.cboProductType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboProductType.Location = New System.Drawing.Point(172, 30)
        Me.cboProductType.Name = "cboProductType"
        Me.cboProductType.Size = New System.Drawing.Size(157, 21)
        Me.cboProductType.TabIndex = 3
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(16, 63)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(27, 13)
        Me.Label4.TabIndex = 18
        Me.Label4.Text = "Mes"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.cmdSearchEmployee)
        Me.GroupBox3.Controls.Add(Me.txtEmployeeDocument)
        Me.GroupBox3.Controls.Add(Me.Label1)
        Me.GroupBox3.Controls.Add(Me.txtEmployeeName)
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Location = New System.Drawing.Point(6, 62)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(416, 82)
        Me.GroupBox3.TabIndex = 25
        Me.GroupBox3.TabStop = false
        Me.GroupBox3.Text = "Datos del Empleado"
        '
        'cmdSearchEmployee
        '
        Me.cmdSearchEmployee.Location = New System.Drawing.Point(294, 25)
        Me.cmdSearchEmployee.Name = "cmdSearchEmployee"
        Me.cmdSearchEmployee.Size = New System.Drawing.Size(26, 21)
        Me.cmdSearchEmployee.TabIndex = 17
        Me.cmdSearchEmployee.Text = "..."
        '
        'txtEmployeeDocument
        '
        Me.txtEmployeeDocument.Location = New System.Drawing.Point(142, 26)
        Me.txtEmployeeDocument.MaxLength = 20
        Me.txtEmployeeDocument.Name = "txtEmployeeDocument"
        Me.txtEmployeeDocument.Size = New System.Drawing.Size(146, 20)
        Me.txtEmployeeDocument.TabIndex = 1
        Me.txtEmployeeDocument.Tag = "0"
        '
        'Label1
        '
        Me.Label1.Location = New System.Drawing.Point(16, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(72, 15)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Documento"
        '
        'txtEmployeeName
        '
        Me.txtEmployeeName.Location = New System.Drawing.Point(142, 52)
        Me.txtEmployeeName.Name = "txtEmployeeName"
        Me.txtEmployeeName.ReadOnly = true
        Me.txtEmployeeName.Size = New System.Drawing.Size(268, 20)
        Me.txtEmployeeName.TabIndex = 21
        '
        'Label3
        '
        Me.Label3.Location = New System.Drawing.Point(16, 52)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(98, 15)
        Me.Label3.TabIndex = 20
        Me.Label3.Text = "Nombre Empleado"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.optAgent)
        Me.GroupBox2.Controls.Add(Me.optSalesman)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 16)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(416, 45)
        Me.GroupBox2.TabIndex = 24
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Tipo Empleado"
        '
        'optAgent
        '
        Me.optAgent.Location = New System.Drawing.Point(19, 19)
        Me.optAgent.Name = "optAgent"
        Me.optAgent.Size = New System.Drawing.Size(104, 21)
        Me.optAgent.TabIndex = 13
        Me.optAgent.Text = "Tiqueteador"
        '
        'optSalesman
        '
        Me.optSalesman.Location = New System.Drawing.Point(216, 19)
        Me.optSalesman.Name = "optSalesman"
        Me.optSalesman.Size = New System.Drawing.Size(104, 15)
        Me.optSalesman.TabIndex = 12
        Me.optSalesman.Text = "Vendedor"
        '
        'frmSalesBudget
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.tabSalesBudget)
        Me.Name = "frmSalesBudget"
        Me.Size = New System.Drawing.Size(451, 404)
        Me.Controls.SetChildIndex(Me.tabSalesBudget, 0)
        Me.tabSalesBudget.ResumeLayout(false)
        Me.tabListBudget.ResumeLayout(false)
        CType(Me.grdListSalesBudget,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetailBudget.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox4.ResumeLayout(false)
        Me.GroupBox4.PerformLayout
        Me.GroupBox3.ResumeLayout(false)
        Me.GroupBox3.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub

#End Region

        Private mintRowCount As Integer
        Public Event Desechar(ByVal TagID As Integer)

        Private Sub frmSalesBudget_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetailBudget.Enabled = False

            LoadProductType()

            ListSalesBudget()
        End Sub

        Public Function ListSalesBudget()
            Dim oSalesBudget As New SalesBudget.clsSalesBudget
            Dim ds As DataSet
            oSalesBudget.UdlFileName = gstrBackOfficeUDLName

            ds = oSalesBudget.List(gintTravelAgencyBranchID)

            If Not IsNothing(ds) Then
                mintRowCount = ds.Tables(0).Rows.Count - 1

                grdListSalesBudget.DataSource = ds.Tables(0)
                With grdListSalesBudget.TableStyles(0)
                    .MappingName = ds.Tables(0).TableName
                    .GridColumnStyles(0).MappingName = "EmployeeName"
                    .GridColumnStyles(1).MappingName = "EmployeeType"
                    .GridColumnStyles(2).MappingName = "Name"
                    .GridColumnStyles(3).MappingName = "Month"
                    .GridColumnStyles(4).MappingName = "BudgetValue"
                    .GridColumnStyles(5).MappingName = "EmployeeId"
                    .GridColumnStyles(6).MappingName = "ProductTypeId"
                End With
            End If
        End Function

        Public Function LoadProductType()
            Dim osalesBudget As New SalesBudget.clsSalesBudget
            Dim dsProductType As DataSet
            osalesBudget.UdlFileName = gstrBackOfficeUDLName
            dsProductType = osalesBudget.ListSalesProductTypes
            If Not IsNothing(dsProductType) Then
                cboProductType.DataSource = dsProductType.Tables(0)
                cboProductType.ValueMember = "Id"
                cboProductType.DisplayMember = "Name"
            End If
        End Function

        Private Sub cmdSearchEmployee_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchEmployee.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            If Me.optAgent.Checked = True Then
                objFormSerachCustomer.ThirdPartyTypeID = 3
            Else
                objFormSerachCustomer.ThirdPartyTypeID = 4
            End If

            objFormSerachCustomer.LastName = True
            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK Then
                txtEmployeeDocument.Tag = objFormSerachCustomer.EmployeeID
                Me.txtEmployeeName.Text = objFormSerachCustomer.ThirdPartyName
                txtEmployeeDocument.Text = objFormSerachCustomer.Employee.ThirdParty.DocumentNumber

            Else
                txtEmployeeDocument.Tag = 0
                txtEmployeeDocument.Text = ""
                Me.txtEmployeeName.Text = ""
            End If
            objFormSerachCustomer = Nothing
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListSalesBudget)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListSalesBudget)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListSalesBudget, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListSalesBudget, mintRowCount)
                    Call EditItem()
                Case 4 ' Buscar
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()

                    Call gTlbDeActivateNavigation()
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetailBudget.Enabled = True

                    Me.tabSalesBudget.SelectedTab = Me.tabDetailBudget
                Case 7 'Grabar
                    Call SaveBudget()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetailBudget.Enabled = False

                    Me.tabSalesBudget.SelectedTab = Me.tabListBudget
                Case 9 'Borrar

                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Public Function SaveBudget()
            Dim oSalesBudget As New SalesBudget.clsSalesBudget
            Dim dtMonth As Date

            If Len(txtBudget.Text) = 0 Then
                MessageBox.Show("Falta digitar el valor del presupuesto", "Presupuesto", MessageBoxButtons.OK)
                Exit Function
            End If

            If CDec(txtBudget.Text) < 0 Then
                MessageBox.Show("El valor del presupuesto debe ser positivo", "Presupuesto", MessageBoxButtons.OK)
                Exit Function
            End If

            If CDec(txtBudget.Text) = 0 Then
                MessageBox.Show("El valor del presupuesto debe ser mayor a Cero", "Presupuesto", MessageBoxButtons.OK)
                Exit Function
            End If

            If txtEmployeeDocument.Tag <> 0 Then
                oSalesBudget.UdlFileName = gstrBackOfficeUDLName
                oSalesBudget.ProductTypeId = cboProductType.SelectedValue
                oSalesBudget.ProductTypeName = cboProductType.Text
                oSalesBudget.EmployeeId = txtEmployeeDocument.Tag
                oSalesBudget.BudgetValue = CDec(txtBudget.Text)
                dtMonth = New Date(dtpBudgetMonth.Value.Year, dtpBudgetMonth.Value.Month, 1)
                oSalesBudget.Month = dtMonth
                oSalesBudget.EmployeeName = Me.txtEmployeeName.Text

                If oSalesBudget.Save(gstrUsuario) Then
                    MessageBox.Show("Presupuesto almacenado", "Presupuesto", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.tabSalesBudget.SelectedTab = Me.tabListBudget
                    ListSalesBudget()
                Else
                    MessageBox.Show("Imposible almacenar Presupuesto", "Presupuesto", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Else
                MessageBox.Show("Debe seleccionar un empleado", "Presupuesto", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Function

        Private Sub tabSalesBudget_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tabSalesBudget.SelectedIndexChanged
            If Me.tabSalesBudget.SelectedTab Is Me.tabDetailBudget Then
                If Me.grdListSalesBudget.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            Else
                Call gTlbActivateNavigation()

                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                Call gTlbSaveToolBarState(Me.Name)

                Me.tabDetailBudget.Enabled = False
            End If
        End Sub

        Private Sub cmdSalesReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSalesReport.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView

            Try
                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\SalesBudget\rptSalesBudget.rpt")

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte" & ex.Message, "Presupuesto", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            objfrmReportView = New frmReportView
            'objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Text = "Reporte Presupuesto de Ventas"
            objfrmReportView.Source = rptReport
            'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
        End Sub

        Private Sub txtBudget_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBudget.LostFocus
            'txtBudget.Text = Format(Val(txtBudget.Text), "###,###,###.00") 'Modificacion rfa
        End Sub

        Private Sub EditItem()
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Dim oSalesBudget As New SalesBudget.clsSalesBudget
            Try
                With oSalesBudget
                    .UdlFileName = gstrBackOfficeUDLName
                    .EmployeeId = grdListSalesBudget.Item(grdListSalesBudget.CurrentCell.RowNumber, 5)
                    .ProductTypeId = grdListSalesBudget.Item(grdListSalesBudget.CurrentCell.RowNumber, 6)
                    .Load(CInt(Mid(grdListSalesBudget.Item(grdListSalesBudget.CurrentCell.RowNumber, 3), 1, 2)), _
                          CInt(Mid(grdListSalesBudget.Item(grdListSalesBudget.CurrentCell.RowNumber, 3), 5)))

                    Me.cboProductType.SelectedValue = .ProductTypeId
                    Me.dtpBudgetMonth.Value = .Month
                    Me.txtEmployeeDocument.Tag = .EmployeeId
                    Me.txtBudget.Text = Format(.BudgetValue, "###,###,###.00")

                    Call mLoadEmployee()

                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                oSalesBudget = Nothing
            End Try
        End Sub

        Private Sub mLoadEmployee()
            Dim objEmployees As Employees.clsEmployees

            objEmployees = New Employees.clsEmployees

            Try
                objEmployees.UdlFileName = gstrBackOfficeUDLName
                objEmployees.ID = CInt(Me.txtEmployeeDocument.Tag)
                'objEmployees.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                objEmployees.Load()

                Me.txtEmployeeDocument.Text = objEmployees.ThirdParty.DocumentNumber
                Me.txtEmployeeName.Text = objEmployees.ThirdParty.FirstName & Space(2) & objEmployees.ThirdParty.LastName

                If objEmployees.EmployeeTypeID = 2 Then
                    Me.optAgent.Checked = True
                    Me.optSalesman.Checked = False
                Else
                    Me.optAgent.Checked = False
                    Me.optSalesman.Checked = True
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objEmployees = Nothing
            End Try
        End Sub

        'Private Sub frmSalesBudget_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmSalesBudget_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub NewItem()
            Call gTlbDeActivateNavigation()
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetailBudget.Enabled = True
            Me.tabSalesBudget.SelectedTab = Me.tabDetailBudget

            Me.txtEmployeeDocument.Tag = 0
            Me.txtEmployeeDocument.Text = ""
            Me.txtBudget.Text = "0.00"
            Me.txtEmployeeName.Text = ""
        End Sub

        Private Sub txtEmployeeDocument_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEmployeeDocument.LostFocus
            If txtEmployeeDocument.Text.Length > 0 Then
                Dim objEmployee As Employees.clsEmployees
                Dim objDataSet As DataSet
                Dim drRow As DataRow
                Const VENDEDOR As Integer = 1
                Const TIQUETEADOR As Integer = 2

                objEmployee = New Employees.clsEmployees
                With objEmployee
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID

                    If Me.optAgent.Checked Then
                        .EmployeeTypeID = TIQUETEADOR
                    Else
                        .EmployeeTypeID = VENDEDOR
                    End If

                    .ThirdParty.DocumentNumber = txtEmployeeDocument.Text
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"

                End With

                Try
                    objDataSet = objEmployee.List

                Catch ex As Exception
                    MessageBox.Show("Imposible buscar empleado", "Busqueda Empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End Try

                If Not IsNothing(objDataSet) Then
                    If objDataSet.Tables(0).Rows.Count > 0 Then
                        drRow = objDataSet.Tables(0).Rows(0)
                        txtEmployeeDocument.Text = drRow.Item("DocumentNumber")
                        txtEmployeeDocument.Tag = drRow.Item("ID")
                        txtEmployeeName.Text = drRow.Item("FirstName") & " " & drRow.Item("LastName")
                    Else
                        txtEmployeeDocument.Text = ""
                        txtEmployeeDocument.Tag = 0
                        txtEmployeeName.Text = ""
                    End If
                Else
                    txtEmployeeDocument.Text = ""
                    txtEmployeeDocument.Tag = 0
                    txtEmployeeName.Text = ""
                End If
                objDataSet = Nothing
                objEmployee = Nothing
            End If
        End Sub

        Private Sub grdListSalesBudget_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListSalesBudget.Resize
            dgtcBudgetValue.Width = grdListSalesBudget.Width * 0.1
            dgtcEmployee.Width = grdListSalesBudget.Width * 0.3
            dgtcEmployeeType.Width = grdListSalesBudget.Width * 0.2
            dgtcMonth.Width = grdListSalesBudget.Width * 0.1
            dgtcProductType.Width = grdListSalesBudget.Width * 0.2
        End Sub
    End Class

End Namespace
