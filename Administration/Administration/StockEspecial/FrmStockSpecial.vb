Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports StockSpecial
Namespace Administration
    Public Class FrmStockSpecial
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase
		Public Event Desechar(ByVal TagID As Integer)
#Region " Código generado por el Diseñador de Windows Forms "

        Public Sub New()
            MyBase.New()

            'El Diseñador de Windows Forms requiere esta llamada.
            InitializeComponent()

            'Agregar cualquier inicialización después de la llamada a InitializeComponent()

        End Sub

        'Form reemplaza a Dispose para limpiar la lista de componentes.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Requerido por el Diseñador de Windows Forms
        Private components As System.ComponentModel.IContainer

        'NOTA: el Diseñador de Windows Forms requiere el siguiente procedimiento
        'Puede modificarse utilizando el Diseñador de Windows Forms. 
        'No lo modifique con el editor de código.
        Friend WithEvents TabListStockSpecial As System.Windows.Forms.TabPage
        Friend WithEvents TabDetailStockSpecial As System.Windows.Forms.TabPage
        Friend WithEvents grdListStockSpecial As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents TabSpecialStock As System.Windows.Forms.TabControl
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtSupplierName As System.Windows.Forms.TextBox
        Friend WithEvents TxtName As System.Windows.Forms.TextBox
        Friend WithEvents LblSupplier As IntegraMenuUserC.uscLabel
        Friend WithEvents LblName As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtPorcentaje As System.Windows.Forms.TextBox
        Friend WithEvents txtNeto As System.Windows.Forms.TextBox
        Friend WithEvents txtNetPrestacion As System.Windows.Forms.TextBox
        Friend WithEvents txtPorPrestacion As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkExento As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmStockSpecial))
        Me.TabSpecialStock = New System.Windows.Forms.TabControl()
        Me.TabListStockSpecial = New System.Windows.Forms.TabPage()
        Me.grdListStockSpecial = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.TabDetailStockSpecial = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chkExento = New System.Windows.Forms.CheckBox()
        Me.txtNetPrestacion = New System.Windows.Forms.TextBox()
        Me.txtPorPrestacion = New System.Windows.Forms.TextBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.txtNeto = New System.Windows.Forms.TextBox()
        Me.txtPorcentaje = New System.Windows.Forms.TextBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtSupplierName = New System.Windows.Forms.TextBox()
        Me.TxtName = New System.Windows.Forms.TextBox()
        Me.LblSupplier = New IntegraMenuUserC.uscLabel()
        Me.LblName = New IntegraMenuUserC.uscLabel()
        Me.TabSpecialStock.SuspendLayout
        Me.TabListStockSpecial.SuspendLayout
        CType(Me.grdListStockSpecial,System.ComponentModel.ISupportInitialize).BeginInit
        Me.TabDetailStockSpecial.SuspendLayout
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
        'TabSpecialStock
        '
        Me.TabSpecialStock.Controls.Add(Me.TabListStockSpecial)
        Me.TabSpecialStock.Controls.Add(Me.TabDetailStockSpecial)
        Me.TabSpecialStock.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabSpecialStock.Location = New System.Drawing.Point(0, 59)
        Me.TabSpecialStock.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TabSpecialStock.Name = "TabSpecialStock"
        Me.TabSpecialStock.SelectedIndex = 0
        Me.TabSpecialStock.Size = New System.Drawing.Size(4097, 1933)
        Me.TabSpecialStock.TabIndex = 0
        '
        'TabListStockSpecial
        '
        Me.TabListStockSpecial.Controls.Add(Me.grdListStockSpecial)
        Me.TabListStockSpecial.Location = New System.Drawing.Point(8, 40)
        Me.TabListStockSpecial.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TabListStockSpecial.Name = "TabListStockSpecial"
        Me.TabListStockSpecial.Size = New System.Drawing.Size(4081, 1885)
        Me.TabListStockSpecial.TabIndex = 0
        Me.TabListStockSpecial.Text = "Lista"
        '
        'grdListStockSpecial
        '
        Me.grdListStockSpecial.DataMember = ""
        Me.grdListStockSpecial.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdListStockSpecial.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListStockSpecial.Location = New System.Drawing.Point(0, 0)
        Me.grdListStockSpecial.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdListStockSpecial.Name = "grdListStockSpecial"
        Me.grdListStockSpecial.ReadOnly = true
        Me.grdListStockSpecial.Size = New System.Drawing.Size(4081, 1885)
        Me.grdListStockSpecial.TabIndex = 0
        Me.grdListStockSpecial.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListStockSpecial
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "Código"
        Me.DataGridTextBoxColumn1.NullText = ""
        Me.DataGridTextBoxColumn1.Width = 50
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Descripción"
        Me.DataGridTextBoxColumn2.NullText = ""
        Me.DataGridTextBoxColumn2.Width = 230
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "SupplierID"
        Me.DataGridTextBoxColumn3.NullText = ""
        Me.DataGridTextBoxColumn3.Width = 0
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Proveedor"
        Me.DataGridTextBoxColumn4.NullText = ""
        Me.DataGridTextBoxColumn4.Width = 220
        '
        'TabDetailStockSpecial
        '
        Me.TabDetailStockSpecial.Controls.Add(Me.GroupBox1)
        Me.TabDetailStockSpecial.Location = New System.Drawing.Point(8, 40)
        Me.TabDetailStockSpecial.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TabDetailStockSpecial.Name = "TabDetailStockSpecial"
        Me.TabDetailStockSpecial.Size = New System.Drawing.Size(4081, 1885)
        Me.TabDetailStockSpecial.TabIndex = 1
        Me.TabDetailStockSpecial.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkExento)
        Me.GroupBox1.Controls.Add(Me.txtNetPrestacion)
        Me.GroupBox1.Controls.Add(Me.txtPorPrestacion)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.txtNeto)
        Me.GroupBox1.Controls.Add(Me.txtPorcentaje)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.cmdSearchSupplier)
        Me.GroupBox1.Controls.Add(Me.txtSupplierName)
        Me.GroupBox1.Controls.Add(Me.TxtName)
        Me.GroupBox1.Controls.Add(Me.LblSupplier)
        Me.GroupBox1.Controls.Add(Me.LblName)
        Me.GroupBox1.Location = New System.Drawing.Point(11, 4)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1233, 658)
        Me.GroupBox1.TabIndex = 20
        Me.GroupBox1.TabStop = false
        '
        'chkExento
        '
        Me.chkExento.Location = New System.Drawing.Point(657, 352)
        Me.chkExento.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkExento.Name = "chkExento"
        Me.chkExento.Size = New System.Drawing.Size(225, 48)
        Me.chkExento.TabIndex = 7
        Me.chkExento.Text = "Exento de IVA"
        '
        'txtNetPrestacion
        '
        Me.txtNetPrestacion.Location = New System.Drawing.Point(327, 300)
        Me.txtNetPrestacion.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtNetPrestacion.Name = "txtNetPrestacion"
        Me.txtNetPrestacion.Size = New System.Drawing.Size(255, 32)
        Me.txtNetPrestacion.TabIndex = 6
        Me.txtNetPrestacion.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtPorPrestacion
        '
        Me.txtPorPrestacion.Location = New System.Drawing.Point(327, 248)
        Me.txtPorPrestacion.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtPorPrestacion.Name = "txtPorPrestacion"
        Me.txtPorPrestacion.Size = New System.Drawing.Size(255, 32)
        Me.txtPorPrestacion.TabIndex = 5
        Me.txtPorPrestacion.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(33, 306)
        Me.Label3.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(167, 26)
        Me.Label3.TabIndex = 30
        Me.Label3.Text = "Prestación Neta"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(33, 254)
        Me.Label4.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(255, 26)
        Me.Label4.TabIndex = 29
        Me.Label4.Text = "Porcentaje de Prestación"
        '
        'txtNeto
        '
        Me.txtNeto.Location = New System.Drawing.Point(327, 196)
        Me.txtNeto.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtNeto.Name = "txtNeto"
        Me.txtNeto.Size = New System.Drawing.Size(255, 32)
        Me.txtNeto.TabIndex = 4
        Me.txtNeto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtPorcentaje
        '
        Me.txtPorcentaje.Location = New System.Drawing.Point(327, 144)
        Me.txtPorcentaje.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtPorcentaje.Name = "txtPorcentaje"
        Me.txtPorcentaje.Size = New System.Drawing.Size(255, 32)
        Me.txtPorcentaje.TabIndex = 3
        Me.txtPorcentaje.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(33, 202)
        Me.Label2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(156, 26)
        Me.Label2.TabIndex = 26
        Me.Label2.Text = "Comisión Neta"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(33, 150)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(244, 26)
        Me.Label1.TabIndex = 25
        Me.Label1.Text = "Porcentaje de Comisión"
        '
        'cmdSearchSupplier
        '
        Me.cmdSearchSupplier.Location = New System.Drawing.Point(895, 88)
        Me.cmdSearchSupplier.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
        Me.cmdSearchSupplier.Size = New System.Drawing.Size(63, 46)
        Me.cmdSearchSupplier.TabIndex = 2
        Me.cmdSearchSupplier.Text = "..."
        '
        'txtSupplierName
        '
        Me.txtSupplierName.Location = New System.Drawing.Point(327, 92)
        Me.txtSupplierName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtSupplierName.MaxLength = 50
        Me.txtSupplierName.Name = "txtSupplierName"
        Me.txtSupplierName.ReadOnly = true
        Me.txtSupplierName.Size = New System.Drawing.Size(550, 32)
        Me.txtSupplierName.TabIndex = 1
        '
        'TxtName
        '
        Me.TxtName.Location = New System.Drawing.Point(327, 40)
        Me.TxtName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TxtName.Name = "TxtName"
        Me.TxtName.Size = New System.Drawing.Size(550, 32)
        Me.TxtName.TabIndex = 0
        '
        'LblSupplier
        '
        Me.LblSupplier.AutoSize = true
        Me.LblSupplier.Location = New System.Drawing.Point(33, 98)
        Me.LblSupplier.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.LblSupplier.Name = "LblSupplier"
        Me.LblSupplier.Size = New System.Drawing.Size(124, 26)
        Me.LblSupplier.TabIndex = 21
        Me.LblSupplier.Text = "Proveedor :"
        '
        'LblName
        '
        Me.LblName.AutoSize = true
        Me.LblName.Location = New System.Drawing.Point(33, 46)
        Me.LblName.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.LblName.Name = "LblName"
        Me.LblName.Size = New System.Drawing.Size(138, 26)
        Me.LblName.TabIndex = 20
        Me.LblName.Text = "Descripción :"
        '
        'FrmStockSpecial
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.TabSpecialStock)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "FrmStockSpecial"
        Me.Size = New System.Drawing.Size(4097, 1992)
        Me.Controls.SetChildIndex(Me.TabSpecialStock, 0)
        Me.TabSpecialStock.ResumeLayout(false)
        Me.TabListStockSpecial.ResumeLayout(false)
        CType(Me.grdListStockSpecial,System.ComponentModel.ISupportInitialize).EndInit
        Me.TabDetailStockSpecial.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

#Region "Variables"
        Private mintRowCount As Integer
        Private mintSupplierID As Integer
        Private mintID As Integer
#End Region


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

        Private Sub FrmSpecialStock_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.TabDetailStockSpecial.Enabled = False


            Call ListGrilla()
        End Sub

        Private Sub ListGrilla()
            Dim objStockSpecial As New StockSpecial.clsStockSpecial
            Dim dsStockSpecial As New DataSet

            Try

                objStockSpecial.UdlFileName = gstrBackOfficeUDLName
                objStockSpecial.SupplierID = 0
                objStockSpecial.TravelAgencyID = gintTravelAgencyID

                dsStockSpecial = objStockSpecial.List

                mintRowCount = dsStockSpecial.Tables(0).Rows.Count - 1

                Me.grdListStockSpecial.DataSource = dsStockSpecial.Tables(0)
                Me.grdListStockSpecial.TableStyles(0).MappingName = dsStockSpecial.Tables(0).TableName
                Me.grdListStockSpecial.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListStockSpecial.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
                Me.grdListStockSpecial.TableStyles(0).GridColumnStyles(2).MappingName = "SupplierID"
                Me.grdListStockSpecial.TableStyles(0).GridColumnStyles(3).MappingName = "SupplierName"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objStockSpecial = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListStockSpecial)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListStockSpecial)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListStockSpecial, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListStockSpecial, mintRowCount)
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
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.TabDetailStockSpecial.Enabled = True

                    Me.TabSpecialStock.SelectedTab = Me.TabDetailStockSpecial
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.TabDetailStockSpecial.Enabled = False

                    Me.TabSpecialStock.SelectedTab = Me.TabListStockSpecial
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()


            Me.TabDetailStockSpecial.Enabled = True
            Me.TabSpecialStock.SelectedTab = Me.TabDetailStockSpecial
            Me.cmdSearchSupplier.Enabled = True

            Me.TxtName.Text = ""
            Me.txtSupplierName.Text = ""
            Me.txtPorcentaje.Text = ""
            Me.txtNeto.Text = ""
            Me.txtPorPrestacion.Text = ""
            Me.txtNetPrestacion.Text = ""
            Me.chkExento.Checked = False

            mintSupplierID = 0
            mintID = 0

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub SaveItem()
            Dim objStockSpecial As New StockSpecial.clsStockSpecial

            Try
                Val(Me.txtPorcentaje.Text)
            Catch ex As Exception
                Me.txtPorcentaje.Text = 0
            End Try

            Try
                Val(Me.txtNeto.Text)
            Catch ex As Exception
                Me.txtNeto.Text = 0
            End Try


            If mValidate() = True Then
                Try
                    With objStockSpecial
                        .UdlFileName = gstrBackOfficeUDLName
                        .ID = mintID
                        .Name = Me.TxtName.Text
                        .SupplierID = mintSupplierID
                        .TravelAgencyID = gintTravelAgencyID
                        .Porciento = Val(Me.txtPorcentaje.Text)
                        .Neto = Val(Me.txtNeto.Text)
                        .Porciento1 = Val(Me.txtPorPrestacion.Text)
                        .Neto1 = Val(Me.txtNetPrestacion.Text)

                        If Me.chkExento.Checked Then
                            .Exento = True
                        Else
                            .Exento = False
                        End If

                        .Save(gstrUsuario)

                    End With

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListGrilla()

                    Me.TabDetailStockSpecial.Enabled = False
                    Me.TabSpecialStock.SelectedTab = Me.TabListStockSpecial

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objStockSpecial = Nothing
                End Try
            End If
        End Sub

        Private Sub DeleteItem()
            Dim intError As Integer
            Dim objStockSpecial As StockSpecial.clsStockSpecial


            If Me.grdListStockSpecial.DataSource.Rows.Count > 0 Then

                mintID = Me.grdListStockSpecial.Item(Me.grdListStockSpecial.CurrentCell.RowNumber, 0)

                objStockSpecial = New StockSpecial.clsStockSpecial

                With objStockSpecial
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintID
                    .Name = Me.grdListStockSpecial.Item(Me.grdListStockSpecial.CurrentCell.RowNumber, 1)
                    intError = .Delete(gstrUsuario)

                    If intError > 0 Then
                        MessageBox.Show("No se puede eliminar el Stock Especial", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        Call ListGrilla()
                    End If
                End With

                objStockSpecial = Nothing
            Else
                MessageBox.Show("No hay ningún Stock Especial para borrar", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub EditItem()
            Dim objStockSpecial As New StockSpecial.clsStockSpecial

            Me.cmdSearchSupplier.Enabled = False

            mintID = Me.grdListStockSpecial.Item(Me.grdListStockSpecial.CurrentCell.RowNumber, 0)

            Try

                With objStockSpecial
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintID
                    .Load()
                    mintSupplierID = .SupplierID
                    Me.TxtName.Text = .Name
                    Me.txtPorcentaje.Text = .Porciento
                    Me.txtNeto.Text = .Neto
                    Me.txtPorPrestacion.Text = .Porciento1
                    Me.txtNetPrestacion.Text = .Neto1
                    Me.chkExento.Checked = .Exento

                End With

                Call LoadSupplier()

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objStockSpecial = Nothing
            End Try
        End Sub

        'Private Sub frmStockSpecial_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmStock_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub TabSpecialStock_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TabSpecialStock.SelectedIndexChanged
            If Me.TabSpecialStock.SelectedTab Is Me.TabDetailStockSpecial Then
                If Me.grdListStockSpecial.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.TxtName.Text) <= 0 Then
                MessageBox.Show("Falta digitar la descripción del stock special", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If mintSupplierID = 0 Then
                MessageBox.Show("Falta selecionar el proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If


        End Function

        Private Sub cmdSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSupplier.Click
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

        Private Sub txtPorcentaje_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPorcentaje.TextChanged

            If Me.txtPorcentaje.Text.Length > 0 Then
                Try
                    Format(CDec(txtPorcentaje.Text), "###.0000")
                Catch ex As Exception
                    Me.txtPorcentaje.Text = 0
                    Me.txtPorcentaje.Focus()
                End Try
            End If

        End Sub

        Private Sub txtNeto_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNeto.TextChanged
            If Me.txtNeto.Text.Length > 0 Then
                Try
                    Format(CDec(txtNeto.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtNeto.Text = 0
                    Me.txtNeto.Focus()
                End Try
            End If
        End Sub

        Private Sub txtPorcentaje_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPorcentaje.GotFocus
            Me.txtPorcentaje.SelectAll()
        End Sub

        Private Sub txtNeto_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNeto.GotFocus
            Me.txtNeto.SelectAll()
        End Sub

        Private Sub txtNeto_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNeto.LostFocus
            txtNeto.Text = Format(Val(txtNeto.Text), "###,###,###.00")

        End Sub

        Private Sub txtPorcentaje_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPorcentaje.LostFocus
            txtPorcentaje.Text = Format(Val(txtPorcentaje.Text), "###.0000")
        End Sub

        Private Sub txtPorPrestacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPorPrestacion.TextChanged

            If Me.txtPorPrestacion.Text.Length > 0 Then
                Try
                    Format(CDec(txtPorPrestacion.Text), "###.0000")
                Catch ex As Exception
                    Me.txtPorPrestacion.Text = 0
                    Me.txtPorPrestacion.Focus()
                End Try
            End If
        End Sub

        Private Sub txtNetPrestacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNetPrestacion.TextChanged

            If Me.txtNetPrestacion.Text.Length > 0 Then
                Try
                    Format(CDec(txtNetPrestacion.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtNetPrestacion.Text = 0
                    Me.txtNetPrestacion.Focus()
                End Try
            End If
        End Sub

        Private Sub txtPorPrestacion_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPorPrestacion.GotFocus

            Me.txtPorPrestacion.SelectAll()

        End Sub

        Private Sub txtNetPrestacion_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNetPrestacion.GotFocus
            Me.txtNetPrestacion.SelectAll()
        End Sub

        Private Sub txtPorPrestacion_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPorPrestacion.LostFocus
            txtPorPrestacion.Text = Format(Val(txtPorPrestacion.Text), "###.0000")

        End Sub

        Private Sub txtNetPrestacion_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNetPrestacion.LostFocus
            txtNetPrestacion.Text = Format(Val(txtNetPrestacion.Text), "###,###,###.00")
        End Sub

    End Class
End Namespace


