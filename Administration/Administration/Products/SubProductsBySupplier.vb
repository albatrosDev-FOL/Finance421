Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmSubProductsBySupplier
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
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents grdListSubProductsBySupplier As System.Windows.Forms.DataGrid
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents txtSupplierName As System.Windows.Forms.TextBox
        Friend WithEvents lblSupplier As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAll As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdQUno As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdQAll As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdUno As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lstSubProductsBySupplier As System.Windows.Forms.ListBox
        Friend WithEvents lblSubProducts As IntegraMenuUserC.uscLabel
        Friend WithEvents lstSubProducts As System.Windows.Forms.ListBox
        Friend WithEvents tabSubProductsSupplier As System.Windows.Forms.TabControl
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSubProductsBySupplier))
        Me.tabSubProductsSupplier = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdListSubProductsBySupplier = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cmdAll = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdQUno = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdQAll = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdUno = New IntegraMenuUserC.uscIntegraBoton()
        Me.lstSubProductsBySupplier = New System.Windows.Forms.ListBox()
        Me.lblSubProducts = New IntegraMenuUserC.uscLabel()
        Me.lstSubProducts = New System.Windows.Forms.ListBox()
        Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtSupplierName = New System.Windows.Forms.TextBox()
        Me.lblSupplier = New IntegraMenuUserC.uscLabel()
        Me.tabSubProductsSupplier.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListSubProductsBySupplier,System.ComponentModel.ISupportInitialize).BeginInit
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
        'tabSubProductsSupplier
        '
        Me.tabSubProductsSupplier.Controls.Add(Me.tabList)
        Me.tabSubProductsSupplier.Controls.Add(Me.tabDetail)
        Me.tabSubProductsSupplier.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabSubProductsSupplier.Location = New System.Drawing.Point(0, 59)
        Me.tabSubProductsSupplier.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabSubProductsSupplier.Multiline = true
        Me.tabSubProductsSupplier.Name = "tabSubProductsSupplier"
        Me.tabSubProductsSupplier.SelectedIndex = 0
        Me.tabSubProductsSupplier.Size = New System.Drawing.Size(1584, 1207)
        Me.tabSubProductsSupplier.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdListSubProductsBySupplier)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(1568, 1159)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdListSubProductsBySupplier
        '
        Me.grdListSubProductsBySupplier.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListSubProductsBySupplier.DataMember = ""
        Me.grdListSubProductsBySupplier.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListSubProductsBySupplier.Location = New System.Drawing.Point(0, 6)
        Me.grdListSubProductsBySupplier.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdListSubProductsBySupplier.Name = "grdListSubProductsBySupplier"
        Me.grdListSubProductsBySupplier.ReadOnly = true
        Me.grdListSubProductsBySupplier.Size = New System.Drawing.Size(1896, 1265)
        Me.grdListSubProductsBySupplier.TabIndex = 0
        Me.grdListSubProductsBySupplier.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1, Me.DataGridTableStyle2})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListSubProductsBySupplier
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "SupplierID"
        Me.DataGridTextBoxColumn1.Width = 0
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Proveedor"
        Me.DataGridTextBoxColumn2.Width = 150
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Sigla"
        Me.DataGridTextBoxColumn3.Width = 75
        '
        'DataGridTableStyle2
        '
        Me.DataGridTableStyle2.DataGrid = Me.grdListSubProductsBySupplier
        Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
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
        Me.DataGridTextBoxColumn5.HeaderText = "Sub Producto"
        Me.DataGridTextBoxColumn5.Width = 200
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(1568, 1159)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.cmdAll)
        Me.GroupBox1.Controls.Add(Me.cmdQUno)
        Me.GroupBox1.Controls.Add(Me.cmdQAll)
        Me.GroupBox1.Controls.Add(Me.cmdUno)
        Me.GroupBox1.Controls.Add(Me.lstSubProductsBySupplier)
        Me.GroupBox1.Controls.Add(Me.lblSubProducts)
        Me.GroupBox1.Controls.Add(Me.lstSubProducts)
        Me.GroupBox1.Controls.Add(Me.cmdSearchSupplier)
        Me.GroupBox1.Controls.Add(Me.txtSupplierName)
        Me.GroupBox1.Controls.Add(Me.lblSupplier)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1568, 1159)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(659, 120)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(304, 26)
        Me.Label1.TabIndex = 28
        Me.Label1.Text = "Sub-Productos Seleccionados"
        '
        'cmdAll
        '
        Me.cmdAll.Location = New System.Drawing.Point(704, 460)
        Me.cmdAll.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdAll.Name = "cmdAll"
        Me.cmdAll.Size = New System.Drawing.Size(69, 42)
        Me.cmdAll.TabIndex = 27
        Me.cmdAll.Text = ">>"
        '
        'cmdQUno
        '
        Me.cmdQUno.Location = New System.Drawing.Point(704, 550)
        Me.cmdQUno.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdQUno.Name = "cmdQUno"
        Me.cmdQUno.Size = New System.Drawing.Size(69, 42)
        Me.cmdQUno.TabIndex = 26
        Me.cmdQUno.Text = "<"
        '
        'cmdQAll
        '
        Me.cmdQAll.Location = New System.Drawing.Point(704, 640)
        Me.cmdQAll.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdQAll.Name = "cmdQAll"
        Me.cmdQAll.Size = New System.Drawing.Size(69, 42)
        Me.cmdQAll.TabIndex = 25
        Me.cmdQAll.Text = "<<"
        '
        'cmdUno
        '
        Me.cmdUno.Location = New System.Drawing.Point(704, 370)
        Me.cmdUno.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdUno.Name = "cmdUno"
        Me.cmdUno.Size = New System.Drawing.Size(69, 42)
        Me.cmdUno.TabIndex = 24
        Me.cmdUno.Text = ">"
        '
        'lstSubProductsBySupplier
        '
        Me.lstSubProductsBySupplier.HorizontalScrollbar = true
        Me.lstSubProductsBySupplier.ItemHeight = 26
        Me.lstSubProductsBySupplier.Location = New System.Drawing.Point(787, 164)
        Me.lstSubProductsBySupplier.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.lstSubProductsBySupplier.Name = "lstSubProductsBySupplier"
        Me.lstSubProductsBySupplier.ScrollAlwaysVisible = true
        Me.lstSubProductsBySupplier.Size = New System.Drawing.Size(639, 784)
        Me.lstSubProductsBySupplier.TabIndex = 23
        '
        'lblSubProducts
        '
        Me.lblSubProducts.AutoSize = true
        Me.lblSubProducts.Location = New System.Drawing.Point(35, 120)
        Me.lblSubProducts.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblSubProducts.Name = "lblSubProducts"
        Me.lblSubProducts.Size = New System.Drawing.Size(275, 26)
        Me.lblSubProducts.TabIndex = 22
        Me.lblSubProducts.Text = "Sub-Productos Disponibles"
        '
        'lstSubProducts
        '
        Me.lstSubProducts.HorizontalScrollbar = true
        Me.lstSubProducts.ItemHeight = 26
        Me.lstSubProducts.Location = New System.Drawing.Point(35, 164)
        Me.lstSubProducts.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.lstSubProducts.Name = "lstSubProducts"
        Me.lstSubProducts.ScrollAlwaysVisible = true
        Me.lstSubProducts.Size = New System.Drawing.Size(639, 784)
        Me.lstSubProducts.TabIndex = 21
        '
        'cmdSearchSupplier
        '
        Me.cmdSearchSupplier.Location = New System.Drawing.Point(810, 52)
        Me.cmdSearchSupplier.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
        Me.cmdSearchSupplier.Size = New System.Drawing.Size(61, 42)
        Me.cmdSearchSupplier.TabIndex = 6
        Me.cmdSearchSupplier.Text = "..."
        '
        'txtSupplierName
        '
        Me.txtSupplierName.Enabled = false
        Me.txtSupplierName.Location = New System.Drawing.Point(191, 52)
        Me.txtSupplierName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtSupplierName.MaxLength = 50
        Me.txtSupplierName.Name = "txtSupplierName"
        Me.txtSupplierName.Size = New System.Drawing.Size(602, 32)
        Me.txtSupplierName.TabIndex = 2
        '
        'lblSupplier
        '
        Me.lblSupplier.AutoSize = true
        Me.lblSupplier.Location = New System.Drawing.Point(35, 58)
        Me.lblSupplier.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblSupplier.Name = "lblSupplier"
        Me.lblSupplier.Size = New System.Drawing.Size(112, 26)
        Me.lblSupplier.TabIndex = 5
        Me.lblSupplier.Text = "Proveedor"
        '
        'frmSubProductsBySupplier
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabSubProductsSupplier)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmSubProductsBySupplier"
        Me.Size = New System.Drawing.Size(1584, 1266)
        Me.Controls.SetChildIndex(Me.tabSubProductsSupplier, 0)
        Me.tabSubProductsSupplier.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListSubProductsBySupplier,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private mintSupplierID As Integer
        Private mintRowCount As Integer
        Private mdsSubProductsSupplier As DataSet

        Private Sub frmSubProductsBySupplier_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False

            Call ListGrilla()
        End Sub

        Sub ListGrilla()
            Dim objSubProductSSupplier As New Products.clsSubProductsBySupplier
            Dim dsSubProductsSupplier As New DataSet

            Try
                With objSubProductSSupplier
                    .UdlFileName = gstrBackOfficeUDLName
                    .SupplierID = 0
                    .TravelAgencyBranchID = gintTravelAgencyBranchID

                    dsSubProductsSupplier = .List
                End With

                mintRowCount = dsSubProductsSupplier.Tables(0).Rows.Count - 1

                Dim RelSubProductsSupplier As New DataRelation("SubProductos", dsSubProductsSupplier.Tables(0).Columns("ID"), _
                  dsSubProductsSupplier.Tables(1).Columns("SupplierID"))

                dsSubProductsSupplier.Relations.Add(RelSubProductsSupplier)


                Me.grdListSubProductsBySupplier.DataSource = dsSubProductsSupplier.Tables(0)
                Me.grdListSubProductsBySupplier.TableStyles(0).MappingName = dsSubProductsSupplier.Tables(0).TableName
                Me.grdListSubProductsBySupplier.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListSubProductsBySupplier.TableStyles(0).GridColumnStyles(1).MappingName = "SupplierName"
                Me.grdListSubProductsBySupplier.TableStyles(0).GridColumnStyles(2).MappingName = "AmadeusIataCode"

                Me.grdListSubProductsBySupplier.TableStyles(1).MappingName = dsSubProductsSupplier.Tables(1).TableName
                Me.grdListSubProductsBySupplier.TableStyles(1).GridColumnStyles(0).MappingName = "SubProductID"
                Me.grdListSubProductsBySupplier.TableStyles(1).GridColumnStyles(1).MappingName = "SubProductName"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objSubProductSSupplier = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Dim intSupplierID As Integer = 0
            If Me.grdListSubProductsBySupplier.VisibleRowCount > 0 Then
                intSupplierID = Me.grdListSubProductsBySupplier.Item(grdListSubProductsBySupplier.CurrentCell.RowNumber, 0)
            End If
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListSubProductsBySupplier)
                    Call EditItem(intSupplierID)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListSubProductsBySupplier)
                    Call EditItem(intSupplierID)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListSubProductsBySupplier, mintRowCount)
                    Call EditItem(intSupplierID)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListSubProductsBySupplier, mintRowCount)
                    Call EditItem(intSupplierID)
                Case 4 ' Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem(intSupplierID)

                    Call gTlbDeActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True
                    Me.tabSubProductsSupplier.SelectedTab = Me.tabDetail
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
                    Me.tabSubProductsSupplier.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call Delete()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select
        End Sub

        Private Sub NewItem()
            Me.tabSubProductsSupplier.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True

            'Me.txtSupplierName.Text = ""
            ' mintSupplierID = 0
            Call ListSubProducts()
            Me.lstSubProductsBySupplier.Items.Clear()

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub EditItem(ByVal intSupplierID As Integer)
            Dim objSubProductSSupplier As New Products.clsSubProductsBySupplier
            Dim intIndex As Integer
            Dim intIndex1 As Integer

            Try
                Call ListSubProducts()

                objSubProductSSupplier.UdlFileName = gstrBackOfficeUDLName
                objSubProductSSupplier.SupplierID = intSupplierID
                With objSubProductSSupplier
                    .Load()
                    mintSupplierID = .SupplierID
                End With

                Me.lstSubProductsBySupplier.Items.Clear()

                For intIndex1 = 0 To objSubProductSSupplier.SubProductsBySupplier.Tables(0).Rows.Count - 1
                    For intIndex = 0 To Me.lstSubProducts.Items.Count - 1
                        'If CType(Mid(Me.lstSubProducts.Items.Item(intIndex), 1, 5), Integer) = objSubProductSSupplier.SubProductsBySupplier.Tables(0).Rows(intIndex1).Item("SubProductID") Then
                              If CInt(Me.lstSubProducts.Items.Item(intIndex).split(" ")(0)) = objSubProductSSupplier.SubProductsBySupplier.Tables(0).Rows(intIndex1).Item("SubProductID") Then
                            Me.lstSubProductsBySupplier.Items.Add(Me.lstSubProducts.Items.Item(intIndex))

                            Me.lstSubProducts.Items.RemoveAt(intIndex)

                            Exit For
                        End If
                    Next
                Next

                Call LoadSupplier()

            Catch ex As Exception
                'MessageBox.Show(ex.Message, Me.Text)
            Finally
                objSubProductSSupplier = Nothing
            End Try
        End Sub

        Private Function ValidateSubProducts(ByVal intSupplierID As Integer) As Boolean
            Dim objSubProductSSupplier As New Products.clsSubProductsBySupplier
            Dim intIndex As Integer
            Dim intIndex1 As Integer

            Try
                objSubProductSSupplier.UdlFileName = gstrBackOfficeUDLName
                objSubProductSSupplier.SupplierID = intSupplierID

                If objSubProductSSupplier.Load() = True Then
                    If objSubProductSSupplier.SubProductsBySupplier.Tables(0).Rows.Count > 0 Then
                        If MsgBox("¡El proveedor " & Me.txtSupplierName.Text & " ya tiene sub productos asociados, ¿Desea editarlos?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                            Call EditItem(mintSupplierID)

                        Else
                            NewItem()
                        End If
                    End If
                Else
                    NewItem()
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objSubProductSSupplier = Nothing
            End Try
        End Function

        Private Sub SaveItem()
            Dim objSubProductSSupplier As New Products.clsSubProductsBySupplier
            Dim intIndex As Integer
            Dim objRow As DataRow

            Try
                If mValidate() = True Then
                    Call CreateDataset()

                    For intIndex = 0 To Me.lstSubProductsBySupplier.Items.Count - 1
                        objRow = mdsSubProductsSupplier.Tables("SubProductsSupplier").NewRow
                        objRow("SupplierID") = mintSupplierID
                        'objRow("SubProductID") = CType(Mid(Me.lstSubProductsBySupplier.Items.Item(intIndex), 1,5), Integer)
                         objRow("SubProductID") =Cint(Me.lstSubProductsBySupplier.Items.Item(intIndex).ToString().Split(" ")(0))
                        mdsSubProductsSupplier.Tables("SubProductsSupplier").Rows.Add(objRow)
                    Next

                    objSubProductSSupplier.UdlFileName = gstrBackOfficeUDLName
                    objSubProductSSupplier.SupplierID = mintSupplierID
                    objSubProductSSupplier.SubProductsBySupplier = mdsSubProductsSupplier
                    objSubProductSSupplier.SupplierName = Me.txtSupplierName.Text
                    objSubProductSSupplier.Save(gstrUsuario)

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListGrilla()

                    Me.tabDetail.Enabled = False
                    Me.tabSubProductsSupplier.SelectedTab = Me.tabList
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objSubProductSSupplier = Nothing
            End Try
        End Sub

        Private Sub Search()

        End Sub

        Private Sub Delete()

        End Sub

        Private Sub cmdUno_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdUno.Click
            Try
                Me.lstSubProductsBySupplier.Items.Add(Me.lstSubProducts.SelectedItem)

                Me.lstSubProducts.Items.RemoveAt(Me.lstSubProducts.SelectedIndex)
            Catch ex As Exception
                'MessageBox.Show(ex.Message, Me.Text)
            End Try
        End Sub

        Private Sub ListSubProducts()
            Dim objSubProducts As New Products.clsSubProducts
            Dim dsSubProducts As DataSet
            Dim intIndex As Integer

            Try
                objSubProducts.UdlFileName = gstrBackOfficeUDLName
                objSubProducts.ProductID = 0
                objSubProducts.ProductTypeID = 0

                dsSubProducts = objSubProducts.List

                Me.lstSubProducts.Items.Clear()
                If Not IsNothing(dsSubProducts) Then
                    If dsSubProducts.Tables.Count > 0 Then
                        If dsSubProducts.Tables(0).Rows.Count > 0 Then
                            For intIndex = 0 To dsSubProducts.Tables(0).Rows.Count - 1
                                Me.lstSubProducts.Items.Add(CType(dsSubProducts.Tables(0).Rows(intIndex).Item("ID"), String) & Space(3) & dsSubProducts.Tables(0).Rows(intIndex).Item("Description"))
                            Next
                        End If

                    End If
                End If
                

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objSubProducts = Nothing
                dsSubProducts = Nothing
            End Try
        End Sub

        Private Sub CreateDataset()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsSubProductsSupplier = New DataSet

            dtDataTable = New DataTable("SubProductsSupplier")

            dcDataColumn = New DataColumn("SupplierID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("SubProductID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsSubProductsSupplier.Tables.Add(dtDataTable)
            dtDataTable = Nothing
            dcDataColumn = Nothing
        End Sub

        Private Sub cmdAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAll.Click
            Dim intIndex As Integer

            For intIndex = 0 To Me.lstSubProducts.Items.Count - 1
                Me.lstSubProductsBySupplier.Items.Add(Me.lstSubProducts.Items.Item(intIndex))
            Next

            Me.lstSubProducts.Items.Clear()
        End Sub

        Private Sub cmdQUno_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdQUno.Click
            Me.lstSubProducts.Items.Add(Me.lstSubProductsBySupplier.SelectedItem)

            Me.lstSubProductsBySupplier.Items.RemoveAt(Me.lstSubProductsBySupplier.SelectedIndex)
        End Sub

        Private Sub cmdQAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdQAll.Click
            Dim intIndex As Integer

            For intIndex = 0 To Me.lstSubProductsBySupplier.Items.Count - 1
                Me.lstSubProducts.Items.Add(Me.lstSubProductsBySupplier.Items.Item(intIndex))
            Next

            Me.lstSubProductsBySupplier.Items.Clear()
        End Sub

        Private Sub cmdSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSupplier.Click
            SearchSupplier()
            ValidateSubProducts(mintSupplierID)
        End Sub

        Private Sub SearchSupplier()
            Dim objFormSerachCustomer As New frmCustomerSearch
            objFormSerachCustomer.SearchName = "Proveedores"
            objFormSerachCustomer.ThirdPartyTypeID = 2
            objFormSerachCustomer.LastName = False

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                mintSupplierID = objFormSerachCustomer.SupplierID
                Me.txtSupplierName.Text = objFormSerachCustomer.ThirdPartyName
            Else
                mintSupplierID = 0
                Me.txtSupplierName.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub

        'Private Sub frmSubProductsBySupplier_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmSubProductsBySupplier_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub tabSubProductsSupplier_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabSubProductsSupplier.SelectedIndexChanged
            If Me.tabSubProductsSupplier.SelectedTab Is Me.tabDetail Then
                If grdListSubProductsBySupplier.VisibleRowCount > 0 Then
                    Call EditItem(Me.grdListSubProductsBySupplier.Item(grdListSubProductsBySupplier.CurrentCell.RowNumber, 0))
                End If
            End If
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If mintSupplierID = 0 Then
                MessageBox.Show("Falta Selecionar el proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Me.lstSubProductsBySupplier.Items.Count = 0 Then
                MessageBox.Show("Falta Selecionar los Sub-Productos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If
        End Function

        Private Sub LoadSupplier()
            Dim objSupplier As New Suppliers.clsSuppliers

            Try
                With objSupplier
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintSupplierID
                    .Load()

                    Me.txtSupplierName.Text = .ThirdParty.FirstName & Space(2) & .ThirdParty.LastName
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Rttor!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objSupplier = Nothing
            End Try
        End Sub
    End Class
End Namespace

