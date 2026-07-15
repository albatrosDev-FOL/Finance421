Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmStockTicket
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)  
        Private mintRowCount As Integer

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
        Friend WithEvents Básicos As System.Windows.Forms.GroupBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblTicketNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents lblTicketType As IntegraMenuUserC.uscLabel
        Friend WithEvents lblProductState As IntegraMenuUserC.uscLabel
        Friend WithEvents lblUseDate As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSerieNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSupplier As IntegraMenuUserC.uscLabel
        Friend WithEvents cboSuppliers As System.Windows.Forms.ComboBox
        Friend WithEvents cboTicketType As System.Windows.Forms.ComboBox
        Friend WithEvents cboProductState As System.Windows.Forms.ComboBox
        Friend WithEvents grdListStock As System.Windows.Forms.DataGrid
        Friend WithEvents tabStock As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents txtUseDate As System.Windows.Forms.TextBox
        Friend WithEvents txtTicketNumber As System.Windows.Forms.TextBox
        Friend WithEvents txtSerieNumber As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmStockTicket))
        Me.tabStock = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdListStock = New System.Windows.Forms.DataGrid()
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
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.Básicos = New System.Windows.Forms.GroupBox()
        Me.cboProductState = New System.Windows.Forms.ComboBox()
        Me.cboTicketType = New System.Windows.Forms.ComboBox()
        Me.cboSuppliers = New System.Windows.Forms.ComboBox()
        Me.txtUseDate = New System.Windows.Forms.TextBox()
        Me.txtTicketNumber = New System.Windows.Forms.TextBox()
        Me.lblSupplier = New IntegraMenuUserC.uscLabel()
        Me.lblSerieNumber = New IntegraMenuUserC.uscLabel()
        Me.lblUseDate = New IntegraMenuUserC.uscLabel()
        Me.lblProductState = New IntegraMenuUserC.uscLabel()
        Me.lblTicketType = New IntegraMenuUserC.uscLabel()
        Me.txtSerieNumber = New System.Windows.Forms.TextBox()
        Me.lblTicketNumber = New IntegraMenuUserC.uscLabel()
        Me.tabStock.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListStock,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.Básicos.SuspendLayout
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
        'tabStock
        '
        Me.tabStock.Controls.Add(Me.tabList)
        Me.tabStock.Controls.Add(Me.tabDetail)
        Me.tabStock.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabStock.Location = New System.Drawing.Point(0, 59)
        Me.tabStock.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabStock.Multiline = true
        Me.tabStock.Name = "tabStock"
        Me.tabStock.SelectedIndex = 0
        Me.tabStock.Size = New System.Drawing.Size(1891, 937)
        Me.tabStock.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdListStock)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(1875, 889)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdListStock
        '
        Me.grdListStock.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListStock.DataMember = ""
        Me.grdListStock.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListStock.Location = New System.Drawing.Point(6, 6)
        Me.grdListStock.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grdListStock.Name = "grdListStock"
        Me.grdListStock.ReadOnly = true
        Me.grdListStock.Size = New System.Drawing.Size(1840, 872)
        Me.grdListStock.TabIndex = 0
        Me.grdListStock.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListStock
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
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
        Me.DataGridTextBoxColumn2.HeaderText = "Provedor"
        Me.DataGridTextBoxColumn2.Width = 250
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Serie"
        Me.DataGridTextBoxColumn3.Width = 75
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Número"
        Me.DataGridTextBoxColumn4.Width = 75
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Estado"
        Me.DataGridTextBoxColumn5.Width = 75
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "Tipo"
        Me.DataGridTextBoxColumn6.Width = 75
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = ""
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.HeaderText = "No. Factura"
        Me.DataGridTextBoxColumn7.NullText = ""
        Me.DataGridTextBoxColumn7.Width = 75
        '
        'DataGridTextBoxColumn8
        '
        Me.DataGridTextBoxColumn8.Format = ""
        Me.DataGridTextBoxColumn8.FormatInfo = Nothing
        Me.DataGridTextBoxColumn8.HeaderText = "Utilizado Por"
        Me.DataGridTextBoxColumn8.NullText = ""
        Me.DataGridTextBoxColumn8.Width = 75
        '
        'DataGridTextBoxColumn9
        '
        Me.DataGridTextBoxColumn9.Format = ""
        Me.DataGridTextBoxColumn9.FormatInfo = Nothing
        Me.DataGridTextBoxColumn9.HeaderText = "Fecha Uso"
        Me.DataGridTextBoxColumn9.NullText = ""
        Me.DataGridTextBoxColumn9.Width = 75
        '
        'DataGridTextBoxColumn10
        '
        Me.DataGridTextBoxColumn10.Format = ""
        Me.DataGridTextBoxColumn10.FormatInfo = Nothing
        Me.DataGridTextBoxColumn10.HeaderText = "Sucursal "
        Me.DataGridTextBoxColumn10.Width = 75
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.Básicos)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(1875, 889)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'Básicos
        '
        Me.Básicos.Controls.Add(Me.cboProductState)
        Me.Básicos.Controls.Add(Me.cboTicketType)
        Me.Básicos.Controls.Add(Me.cboSuppliers)
        Me.Básicos.Controls.Add(Me.txtUseDate)
        Me.Básicos.Controls.Add(Me.txtTicketNumber)
        Me.Básicos.Controls.Add(Me.lblSupplier)
        Me.Básicos.Controls.Add(Me.lblSerieNumber)
        Me.Básicos.Controls.Add(Me.lblUseDate)
        Me.Básicos.Controls.Add(Me.lblProductState)
        Me.Básicos.Controls.Add(Me.lblTicketType)
        Me.Básicos.Controls.Add(Me.txtSerieNumber)
        Me.Básicos.Controls.Add(Me.lblTicketNumber)
        Me.Básicos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Básicos.Location = New System.Drawing.Point(0, 0)
        Me.Básicos.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Básicos.Name = "Básicos"
        Me.Básicos.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Básicos.Size = New System.Drawing.Size(1875, 889)
        Me.Básicos.TabIndex = 0
        Me.Básicos.TabStop = false
        '
        'cboProductState
        '
        Me.cboProductState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboProductState.Enabled = false
        Me.cboProductState.Location = New System.Drawing.Point(268, 260)
        Me.cboProductState.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboProductState.Name = "cboProductState"
        Me.cboProductState.Size = New System.Drawing.Size(602, 34)
        Me.cboProductState.TabIndex = 4
        '
        'cboTicketType
        '
        Me.cboTicketType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTicketType.Enabled = false
        Me.cboTicketType.Location = New System.Drawing.Point(268, 314)
        Me.cboTicketType.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboTicketType.Name = "cboTicketType"
        Me.cboTicketType.Size = New System.Drawing.Size(602, 34)
        Me.cboTicketType.TabIndex = 5
        '
        'cboSuppliers
        '
        Me.cboSuppliers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSuppliers.Enabled = false
        Me.cboSuppliers.Location = New System.Drawing.Point(268, 50)
        Me.cboSuppliers.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboSuppliers.Name = "cboSuppliers"
        Me.cboSuppliers.Size = New System.Drawing.Size(602, 34)
        Me.cboSuppliers.TabIndex = 0
        '
        'txtUseDate
        '
        Me.txtUseDate.Enabled = false
        Me.txtUseDate.Location = New System.Drawing.Point(268, 208)
        Me.txtUseDate.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtUseDate.Name = "txtUseDate"
        Me.txtUseDate.Size = New System.Drawing.Size(342, 32)
        Me.txtUseDate.TabIndex = 3
        '
        'txtTicketNumber
        '
        Me.txtTicketNumber.Enabled = false
        Me.txtTicketNumber.Location = New System.Drawing.Point(268, 156)
        Me.txtTicketNumber.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtTicketNumber.Name = "txtTicketNumber"
        Me.txtTicketNumber.Size = New System.Drawing.Size(342, 32)
        Me.txtTicketNumber.TabIndex = 2
        '
        'lblSupplier
        '
        Me.lblSupplier.AutoSize = true
        Me.lblSupplier.Location = New System.Drawing.Point(37, 57)
        Me.lblSupplier.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblSupplier.Name = "lblSupplier"
        Me.lblSupplier.Size = New System.Drawing.Size(112, 26)
        Me.lblSupplier.TabIndex = 7
        Me.lblSupplier.Text = "Proveedor"
        '
        'lblSerieNumber
        '
        Me.lblSerieNumber.AutoSize = true
        Me.lblSerieNumber.Location = New System.Drawing.Point(37, 110)
        Me.lblSerieNumber.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblSerieNumber.Name = "lblSerieNumber"
        Me.lblSerieNumber.Size = New System.Drawing.Size(63, 26)
        Me.lblSerieNumber.TabIndex = 6
        Me.lblSerieNumber.Text = "Serie"
        '
        'lblUseDate
        '
        Me.lblUseDate.AutoSize = true
        Me.lblUseDate.Location = New System.Drawing.Point(37, 214)
        Me.lblUseDate.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblUseDate.Name = "lblUseDate"
        Me.lblUseDate.Size = New System.Drawing.Size(208, 26)
        Me.lblUseDate.TabIndex = 5
        Me.lblUseDate.Text = "Fecha de Utilización"
        '
        'lblProductState
        '
        Me.lblProductState.AutoSize = true
        Me.lblProductState.Location = New System.Drawing.Point(37, 266)
        Me.lblProductState.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblProductState.Name = "lblProductState"
        Me.lblProductState.Size = New System.Drawing.Size(80, 26)
        Me.lblProductState.TabIndex = 4
        Me.lblProductState.Text = "Estado"
        '
        'lblTicketType
        '
        Me.lblTicketType.AutoSize = true
        Me.lblTicketType.Location = New System.Drawing.Point(37, 320)
        Me.lblTicketType.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblTicketType.Name = "lblTicketType"
        Me.lblTicketType.Size = New System.Drawing.Size(160, 26)
        Me.lblTicketType.TabIndex = 3
        Me.lblTicketType.Text = "Tipo de Tiquete"
        '
        'txtSerieNumber
        '
        Me.txtSerieNumber.Enabled = false
        Me.txtSerieNumber.Location = New System.Drawing.Point(268, 104)
        Me.txtSerieNumber.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtSerieNumber.Name = "txtSerieNumber"
        Me.txtSerieNumber.Size = New System.Drawing.Size(342, 32)
        Me.txtSerieNumber.TabIndex = 1
        '
        'lblTicketNumber
        '
        Me.lblTicketNumber.AutoSize = true
        Me.lblTicketNumber.Location = New System.Drawing.Point(37, 162)
        Me.lblTicketNumber.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblTicketNumber.Name = "lblTicketNumber"
        Me.lblTicketNumber.Size = New System.Drawing.Size(83, 26)
        Me.lblTicketNumber.TabIndex = 0
        Me.lblTicketNumber.Text = "Tiquete"
        '
        'frmStockTicket
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabStock)
        Me.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Name = "frmStockTicket"
        Me.Controls.SetChildIndex(Me.tabStock, 0)
        Me.tabStock.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListStock,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.Básicos.ResumeLayout(false)
        Me.Básicos.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmBasicTable_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False

            'Call ListGrilla()
        End Sub

        Function ListGrilla()
            Dim objStock As New StockTicket.clsStockTicket
            Dim dsStock As DataSet

            Try
                With objStock
                    .UdlFileName = gstrBackOfficeUDLName
                    .SupplierId = 0
                    .SerieNumber = ""
                    .TicketNumber = ""
                    .StockTypeID = 0
                    .AcronymSupplier = ""
                    .TravelAgencyID = gintTravelAgencyID

                    dsStock = .List
                End With

                mintRowCount = dsStock.Tables(0).Rows.Count - 1

                Me.grdListStock.DataSource = dsStock.Tables(0)
                Me.grdListStock.TableStyles(0).MappingName = dsStock.Tables(0).TableName
                Me.grdListStock.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListStock.TableStyles(0).GridColumnStyles(1).MappingName = "SupplierName"
                Me.grdListStock.TableStyles(0).GridColumnStyles(2).MappingName = "SerieNumber"
                Me.grdListStock.TableStyles(0).GridColumnStyles(3).MappingName = "TicketNumber"
                Me.grdListStock.TableStyles(0).GridColumnStyles(4).MappingName = "ProductStateName"
                Me.grdListStock.TableStyles(0).GridColumnStyles(5).MappingName = "StockTypeName"
                Me.grdListStock.TableStyles(0).GridColumnStyles(6).MappingName = "InvoiceNumber"

                Me.grdListStock.TableStyles(0).GridColumnStyles(7).MappingName = "UseSupplier"
                Me.grdListStock.TableStyles(0).GridColumnStyles(8).MappingName = "UseDate"
                Me.grdListStock.TableStyles(0).GridColumnStyles(9).MappingName = "TravelAgencyBranchName"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objStock = Nothing
            End Try
        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListStock)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListStock)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListStock, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListStock, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()

                    Call gTlbDeActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True
                    Me.tabStock.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.tabStock.SelectedTab = Me.tabList
                Case 9 ' Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()
            Dim objForm As New frmNewStock

            objForm.ShowDialog()

            objForm = Nothing

            'Call ListGrilla()
        End Sub

        Private Sub EditItem()
            Dim objStock As New StockTicket.clsStockTicket

            Call mListSuppliers()
            Call gLoadComboBoxWithBasicTables("StockType", Me.cboTicketType)
            Call gLoadComboBoxWithBasicTables("ProductState", Me.cboProductState)

            Try
                With objStock
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = grdListStock.Item(grdListStock.CurrentCell.RowNumber, 0)

                    .Load()

                    Me.cboSuppliers.SelectedValue = .SupplierId
                    Me.txtSerieNumber.Text = .SerieNumber
                    Me.txtTicketNumber.Text = .TicketNumber
                    Me.txtUseDate.Text = CType(.UseDate, String)
                    Me.cboProductState.SelectedValue = .ProductStateId
                    Me.cboTicketType.SelectedValue = .StockTypeID
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objStock = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objStock As New StockTicket.clsStockTicket

            Try
                With objStock
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = grdListStock.Item(grdListStock.CurrentCell.RowNumber, 0)
                    .ProductStateId = Me.cboProductState.SelectedValue
                    .SerieNumber = Me.txtSerieNumber.Text
                    .StockTypeID = Me.cboTicketType.SelectedValue
                    .SupplierId = Me.cboSuppliers.SelectedValue
                    .TicketNumber = Me.txtTicketNumber.Text
                    .TravelAgencyID = gintTravelAgencyID

                    .Save(gstrUsuario)
                End With

                Call ListGrilla()

                Me.tabStock.SelectedTab = Me.tabList

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objStock = Nothing
            End Try
        End Sub

        Private Sub Search()
            Dim objForm As New frmSearchStock

            objForm.ShowDialog()

            If Not (objForm.ListStock Is Nothing) Then
                mintRowCount = objForm.ListStock.Tables(0).Rows.Count - 1

                Me.grdListStock.DataSource = objForm.ListStock.Tables(0)
                Me.grdListStock.TableStyles(0).MappingName = objForm.ListStock.Tables(0).TableName
                Me.grdListStock.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListStock.TableStyles(0).GridColumnStyles(1).MappingName = "SupplierName"
                Me.grdListStock.TableStyles(0).GridColumnStyles(2).MappingName = "SerieNumber"
                Me.grdListStock.TableStyles(0).GridColumnStyles(3).MappingName = "TicketNumber"
                Me.grdListStock.TableStyles(0).GridColumnStyles(4).MappingName = "ProductStateName"
                Me.grdListStock.TableStyles(0).GridColumnStyles(5).MappingName = "StockTypeName"
                Me.grdListStock.TableStyles(0).GridColumnStyles(6).MappingName = "InvoiceNumber"
                Me.grdListStock.TableStyles(0).GridColumnStyles(7).MappingName = "UseSupplier"
                Me.grdListStock.TableStyles(0).GridColumnStyles(8).MappingName = "UseDate"
                Me.grdListStock.TableStyles(0).GridColumnStyles(9).MappingName = "TravelAgencyBranchName"
            End If

            objForm = Nothing
        End Sub

        Private Sub DeleteItem()
            Dim objForm As New frmDeleteStock

            objForm.ShowDialog()

            Call ListGrilla()

            objForm = Nothing
        End Sub

        Private Sub mListSuppliers()
            Dim objSuppliers As New Suppliers.clsSuppliers
            Dim dsSuppliers As DataSet

            Try
                With objSuppliers
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    .ThirdParty.DocumentNumber = "%"
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"

                    dsSuppliers = .List
                End With

                Me.cboSuppliers.DataSource = Nothing
                Me.cboSuppliers.Items.Clear()

                Me.cboSuppliers.DataSource = dsSuppliers.Tables(0)
                Me.cboSuppliers.DisplayMember = "FirstName"
                Me.cboSuppliers.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objSuppliers = Nothing
            End Try
        End Sub

        'Private Sub frmStockTicket_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmStockTicket_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub tabStock_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabStock.SelectedIndexChanged
            If Me.tabStock.SelectedTab Is Me.tabDetail Then
                If Not IsNothing(Me.grdListStock.DataSource) Then
                    If Me.grdListStock.DataSource.Rows.Count > 0 Then
                        Call EditItem()
                    End If
                End If
            End If
        End Sub
    End Class

End Namespace
