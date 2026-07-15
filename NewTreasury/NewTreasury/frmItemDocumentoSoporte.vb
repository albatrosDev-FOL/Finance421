Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace NewTreasury
    Public Class frmItemDocumentoSoporte
        Inherits IntegraMenuUserC.IntegraForm
        Private mdsProduct As DataSet
        Private objParameters As Collection
        Const PRODUCTS As Integer = 0
        Private mintProductTypeId As Integer
        Friend WithEvents txtValorProducto As TextBox
        Private mdsTaxesDetail As DataSet
        Private mdsTaxesDetail2 As DataSet
        Private idProduct As Integer
        Private nameProduct As String
        Private mintTaxesByProduct As Decimal

        Friend WithEvents txtbase As TextBox
        Private mintThirdPartyID As Integer = 0
        Private bCancel As Boolean
        Private TypeTaxe As Integer
        Private porcentaje As Decimal
        Private neto As Decimal
        Public mdsProductsDocumentItem As DataSet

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
        Friend WithEvents gbTaxes As GroupBox
        Friend WithEvents cmdRemoveTax As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label10 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtNet As TextBox
        Friend WithEvents lblPerc As IntegraMenuUserC.uscLabel

        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle

        Friend WithEvents txtPerc As TextBox
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboTaxes As ComboBox
        Friend WithEvents grdTaxes As DataGrid
        Friend WithEvents cmdAddTax As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtTaxValue As TextBox
        Friend WithEvents UscLabel3 As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox1 As GroupBox
        Friend WithEvents UscLabel2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValorNetoProducto As TextBox
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboProducts As ComboBox
        Friend WithEvents lblProducts As IntegraMenuUserC.uscLabel
        Friend WithEvents UscIntegraBoton1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSalir As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.cmdSalir = New IntegraMenuUserC.uscIntegraBoton()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.grdTaxes = New System.Windows.Forms.DataGrid()
            Me.gbTaxes = New System.Windows.Forms.GroupBox()
            Me.txtbase = New System.Windows.Forms.TextBox()
            Me.UscLabel3 = New IntegraMenuUserC.uscLabel()
            Me.cmdRemoveTax = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.txtNet = New System.Windows.Forms.TextBox()
            Me.lblPerc = New IntegraMenuUserC.uscLabel()
            Me.txtPerc = New System.Windows.Forms.TextBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.cboTaxes = New System.Windows.Forms.ComboBox()
            Me.cmdAddTax = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtTaxValue = New System.Windows.Forms.TextBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtValorProducto = New System.Windows.Forms.TextBox()
            Me.UscLabel2 = New IntegraMenuUserC.uscLabel()
            Me.txtValorNetoProducto = New System.Windows.Forms.TextBox()
            Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
            Me.cboProducts = New System.Windows.Forms.ComboBox()
            Me.lblProducts = New IntegraMenuUserC.uscLabel()
            Me.UscIntegraBoton1 = New IntegraMenuUserC.uscIntegraBoton()
            CType(Me.grdTaxes, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.gbTaxes.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'cmdSalir
            '
            Me.cmdSalir.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdSalir.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.cmdSalir.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdSalir.Location = New System.Drawing.Point(304, 276)
            Me.cmdSalir.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdSalir.Name = "cmdSalir"
            Me.cmdSalir.Size = New System.Drawing.Size(68, 22)
            Me.cmdSalir.TabIndex = 7
            Me.cmdSalir.Text = "Cancelar"
            Me.cmdSalir.UseVisualStyleBackColor = False
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Impuesto"
            Me.DataGridTextBoxColumn1.Width = 85
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = "###,###,###,###.0000"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Parcentaje"
            Me.DataGridTextBoxColumn2.Width = 85
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = "###,###,###,###.0000"
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Base"
            Me.DataGridTextBoxColumn3.Width = 85
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = "###,###,###,###.0000"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Neto"
            Me.DataGridTextBoxColumn4.Width = 85
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Valor"
            Me.DataGridTextBoxColumn5.Width = 80
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.AllowSorting = False
            Me.DataGridTableStyle2.DataGrid = Me.grdTaxes
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'grdTaxes
            '
            Me.grdTaxes.AllowNavigation = False
            Me.grdTaxes.AllowSorting = False
            Me.grdTaxes.CaptionVisible = False
            Me.grdTaxes.DataMember = ""
            Me.grdTaxes.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdTaxes.Location = New System.Drawing.Point(7, 90)
            Me.grdTaxes.Name = "grdTaxes"
            Me.grdTaxes.Size = New System.Drawing.Size(340, 86)
            Me.grdTaxes.TabIndex = 100090
            Me.grdTaxes.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            Me.grdTaxes.TabStop = False
            '
            'gbTaxes
            '
            Me.gbTaxes.Controls.Add(Me.txtbase)
            Me.gbTaxes.Controls.Add(Me.UscLabel3)
            Me.gbTaxes.Controls.Add(Me.cmdRemoveTax)
            Me.gbTaxes.Controls.Add(Me.Label10)
            Me.gbTaxes.Controls.Add(Me.txtNet)
            Me.gbTaxes.Controls.Add(Me.lblPerc)
            Me.gbTaxes.Controls.Add(Me.txtPerc)
            Me.gbTaxes.Controls.Add(Me.Label8)
            Me.gbTaxes.Controls.Add(Me.Label7)
            Me.gbTaxes.Controls.Add(Me.cboTaxes)
            Me.gbTaxes.Controls.Add(Me.grdTaxes)
            Me.gbTaxes.Controls.Add(Me.cmdAddTax)
            Me.gbTaxes.Controls.Add(Me.txtTaxValue)
            Me.gbTaxes.Location = New System.Drawing.Point(11, 86)
            Me.gbTaxes.Margin = New System.Windows.Forms.Padding(2)
            Me.gbTaxes.Name = "gbTaxes"
            Me.gbTaxes.Padding = New System.Windows.Forms.Padding(2)
            Me.gbTaxes.Size = New System.Drawing.Size(365, 186)
            Me.gbTaxes.TabIndex = 32
            Me.gbTaxes.TabStop = False
            '
            'txtbase
            '
            Me.txtbase.Location = New System.Drawing.Point(285, 12)
            Me.txtbase.Margin = New System.Windows.Forms.Padding(2)
            Me.txtbase.MaxLength = 12
            Me.txtbase.Name = "txtbase"
            Me.txtbase.ReadOnly = True
            Me.txtbase.Size = New System.Drawing.Size(62, 20)
            Me.txtbase.TabIndex = 100091
            Me.txtbase.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'UscLabel3
            '
            Me.UscLabel3.AutoSize = True
            Me.UscLabel3.Location = New System.Drawing.Point(250, 15)
            Me.UscLabel3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel3.Name = "UscLabel3"
            Me.UscLabel3.Size = New System.Drawing.Size(31, 13)
            Me.UscLabel3.TabIndex = 39
            Me.UscLabel3.Text = "Base"
            '
            'cmdRemoveTax
            '
            Me.cmdRemoveTax.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdRemoveTax.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdRemoveTax.Location = New System.Drawing.Point(285, 58)
            Me.cmdRemoveTax.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdRemoveTax.Name = "cmdRemoveTax"
            Me.cmdRemoveTax.Size = New System.Drawing.Size(62, 20)
            Me.cmdRemoveTax.TabIndex = 37
            Me.cmdRemoveTax.Text = "Eliminar"
            Me.cmdRemoveTax.UseVisualStyleBackColor = False
            '
            'Label10
            '
            Me.Label10.AutoSize = True
            Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label10.Location = New System.Drawing.Point(4, 38)
            Me.Label10.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(30, 13)
            Me.Label10.TabIndex = 37
            Me.Label10.Text = "Neto"
            '
            'txtNet
            '
            Me.txtNet.Location = New System.Drawing.Point(7, 59)
            Me.txtNet.Margin = New System.Windows.Forms.Padding(2)
            Me.txtNet.MaxLength = 10
            Me.txtNet.Name = "txtNet"
            Me.txtNet.Size = New System.Drawing.Size(49, 20)
            Me.txtNet.TabIndex = 33
            Me.txtNet.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblPerc
            '
            Me.lblPerc.AutoSize = True
            Me.lblPerc.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPerc.Location = New System.Drawing.Point(78, 38)
            Me.lblPerc.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblPerc.Name = "lblPerc"
            Me.lblPerc.Size = New System.Drawing.Size(15, 13)
            Me.lblPerc.TabIndex = 35
            Me.lblPerc.Text = "%"
            '
            'txtPerc
            '
            Me.txtPerc.Location = New System.Drawing.Point(63, 58)
            Me.txtPerc.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPerc.MaxLength = 6
            Me.txtPerc.Name = "txtPerc"
            Me.txtPerc.Size = New System.Drawing.Size(59, 20)
            Me.txtPerc.TabIndex = 34
            Me.txtPerc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label8.Location = New System.Drawing.Point(129, 38)
            Me.Label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(31, 13)
            Me.Label8.TabIndex = 33
            Me.Label8.Text = "Valor"
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label7.Location = New System.Drawing.Point(3, 14)
            Me.Label7.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(50, 13)
            Me.Label7.TabIndex = 32
            Me.Label7.Text = "Impuesto"
            '
            'cboTaxes
            '
            Me.cboTaxes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTaxes.Location = New System.Drawing.Point(57, 11)
            Me.cboTaxes.Margin = New System.Windows.Forms.Padding(2)
            Me.cboTaxes.Name = "cboTaxes"
            Me.cboTaxes.Size = New System.Drawing.Size(179, 21)
            Me.cboTaxes.TabIndex = 31
            '
            'cmdAddTax
            '
            Me.cmdAddTax.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddTax.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdAddTax.Location = New System.Drawing.Point(220, 58)
            Me.cmdAddTax.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdAddTax.Name = "cmdAddTax"
            Me.cmdAddTax.Size = New System.Drawing.Size(61, 20)
            Me.cmdAddTax.TabIndex = 36
            Me.cmdAddTax.Text = "Agregar"
            Me.cmdAddTax.UseVisualStyleBackColor = False
            '
            'txtTaxValue
            '
            Me.txtTaxValue.Location = New System.Drawing.Point(132, 58)
            Me.txtTaxValue.Margin = New System.Windows.Forms.Padding(2)
            Me.txtTaxValue.MaxLength = 12
            Me.txtTaxValue.Name = "txtTaxValue"
            Me.txtTaxValue.Size = New System.Drawing.Size(60, 20)
            Me.txtTaxValue.TabIndex = 35
            Me.txtTaxValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtValorProducto)
            Me.GroupBox1.Controls.Add(Me.UscLabel2)
            Me.GroupBox1.Controls.Add(Me.txtValorNetoProducto)
            Me.GroupBox1.Controls.Add(Me.UscLabel1)
            Me.GroupBox1.Controls.Add(Me.cboProducts)
            Me.GroupBox1.Controls.Add(Me.lblProducts)
            Me.GroupBox1.Location = New System.Drawing.Point(11, 11)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Size = New System.Drawing.Size(365, 71)
            Me.GroupBox1.TabIndex = 33
            Me.GroupBox1.TabStop = False
            '
            'txtValorProducto
            '
            Me.txtValorProducto.Location = New System.Drawing.Point(63, 40)
            Me.txtValorProducto.Margin = New System.Windows.Forms.Padding(2)
            Me.txtValorProducto.MaxLength = 15
            Me.txtValorProducto.Name = "txtValorProducto"
            Me.txtValorProducto.Size = New System.Drawing.Size(112, 20)
            Me.txtValorProducto.TabIndex = 34
            Me.txtValorProducto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'UscLabel2
            '
            Me.UscLabel2.AutoSize = True
            Me.UscLabel2.Location = New System.Drawing.Point(179, 40)
            Me.UscLabel2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel2.Name = "UscLabel2"
            Me.UscLabel2.Size = New System.Drawing.Size(57, 13)
            Me.UscLabel2.TabIndex = 12
            Me.UscLabel2.Text = "Valor Neto"
            '
            'txtValorNetoProducto
            '
            Me.txtValorNetoProducto.Enabled = False
            Me.txtValorNetoProducto.Location = New System.Drawing.Point(252, 37)
            Me.txtValorNetoProducto.Margin = New System.Windows.Forms.Padding(2)
            Me.txtValorNetoProducto.Name = "txtValorNetoProducto"
            Me.txtValorNetoProducto.Size = New System.Drawing.Size(95, 20)
            Me.txtValorNetoProducto.TabIndex = 11
            '
            'UscLabel1
            '
            Me.UscLabel1.AutoSize = True
            Me.UscLabel1.Location = New System.Drawing.Point(4, 40)
            Me.UscLabel1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel1.Name = "UscLabel1"
            Me.UscLabel1.Size = New System.Drawing.Size(31, 13)
            Me.UscLabel1.TabIndex = 10
            Me.UscLabel1.Text = "Valor"
            '
            'cboProducts
            '
            Me.cboProducts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboProducts.Location = New System.Drawing.Point(63, 12)
            Me.cboProducts.Margin = New System.Windows.Forms.Padding(1)
            Me.cboProducts.Name = "cboProducts"
            Me.cboProducts.Size = New System.Drawing.Size(284, 21)
            Me.cboProducts.TabIndex = 0
            '
            'lblProducts
            '
            Me.lblProducts.AutoSize = True
            Me.lblProducts.Location = New System.Drawing.Point(3, 15)
            Me.lblProducts.Margin = New System.Windows.Forms.Padding(1, 0, 1, 0)
            Me.lblProducts.Name = "lblProducts"
            Me.lblProducts.Size = New System.Drawing.Size(53, 13)
            Me.lblProducts.TabIndex = 8
            Me.lblProducts.Text = "Producto:"
            '
            'UscIntegraBoton1
            '
            Me.UscIntegraBoton1.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.UscIntegraBoton1.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.UscIntegraBoton1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.UscIntegraBoton1.Location = New System.Drawing.Point(218, 276)
            Me.UscIntegraBoton1.Margin = New System.Windows.Forms.Padding(2)
            Me.UscIntegraBoton1.Name = "UscIntegraBoton1"
            Me.UscIntegraBoton1.Size = New System.Drawing.Size(68, 22)
            Me.UscIntegraBoton1.TabIndex = 34
            Me.UscIntegraBoton1.Text = "Aceptar"
            Me.UscIntegraBoton1.UseVisualStyleBackColor = False
            '
            'frmItemDocumentoSoporte
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.CancelButton = Me.cmdSalir
            Me.ClientSize = New System.Drawing.Size(387, 315)
            Me.ControlBox = False
            Me.Controls.Add(Me.UscIntegraBoton1)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.gbTaxes)
            Me.Controls.Add(Me.cmdSalir)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2)
            Me.Name = "frmItemDocumentoSoporte"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Selección de productos"
            CType(Me.grdTaxes, System.ComponentModel.ISupportInitialize).EndInit()
            Me.gbTaxes.ResumeLayout(False)
            Me.gbTaxes.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Public strProveedor As String
        Public dsCartera As DataSet
        Public dsAplicado As DataSet
        Public dsComision As DataSet
        Public strMoneda As String
        Private decAplicado As Decimal

        Private Sub frmItemFactura_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            LoadProducts()
            Call CreateTaxes2tMethods()
        End Sub

        Private Sub LoadProducts()

            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsCExtendedProperties As DataSet
            'Dim intTables As Integer
            objParameters = New Collection
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_ListAllProductsByThird"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset


            'AddParameter("@bEmployeeId", True, DbType.Boolean)
            AddParameter("@idcustomer", DbType.Int64, Me.mintThirdPartyID, ParameterDirection.Input)
            'AddParameter("@CUSTOMERID", Me.CustomerId, DbType.Int64)

            If objDb.ExecuteSP(objParameters) Then
                dsCExtendedProperties = objDb.Dataset
                objDb = Nothing
                RemoveHandler cboProducts.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged
                'If dsCExtendedProperties.Tables.Count > 0 Then
                'cboCostCenter.DataSource = dsCExtendedProperties.Tables(intTables)
                If dsCExtendedProperties.Tables(0).Rows.Count <= 0 Then
                    MessageBox.Show("El proveedor no tiene asociado subproducto. Por favor agregue subproducto", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Me.Dispose()
                    Exit Sub
                End If

                cboProducts.DataSource = dsCExtendedProperties.Tables(0)
                cboProducts.ValueMember = "idProduct"
                cboProducts.DisplayMember = "Description"
                cboProducts.Refresh()
                'intTables += 1
                AddHandler cboProducts.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged

                LoadTaxes(cboProducts.SelectedValue.ToString())

            End If

        End Sub

        Private Sub LoadTaxes(ByVal idproduct As String)

            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsCExtendedProperties As DataSet
            'Dim intTables As Integer
            objParameters = New Collection
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_ListTaxesSubProduct"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            'AddParameter("@bEmployeeId", True, DbType.Boolean)
            AddParameter("@intProductID", DbType.Int64, idproduct, ParameterDirection.Input)
            'AddParameter("@CUSTOMERID", Me.CustomerId, DbType.Int64)

            If objDb.ExecuteSP(objParameters) Then
                dsCExtendedProperties = objDb.Dataset
                objDb = Nothing
                RemoveHandler cboTaxes.SelectedIndexChanged, AddressOf cboTaxes_SelectedIndexChanged
                'If dsCExtendedProperties.Tables.Count > 0 Then
                'cboCostCenter.DataSource = dsCExtendedProperties.Tables(intTables)
                cboTaxes.DataSource = dsCExtendedProperties.Tables(0)
                cboTaxes.ValueMember = "ID"
                cboTaxes.DisplayMember = "Name"
                cboTaxes.Refresh()
                'intTables += 1
                AddHandler cboTaxes.SelectedIndexChanged, AddressOf cboTaxes_SelectedIndexChanged

                Call CalculateActualTax(False)
            End If

        End Sub

        Private Sub cmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSalir.Click

            'dtGridInvoice.Refresh()
            If mdsTaxesDetail2.Tables("TaxesDetail").Rows.Count > 0 Then
                For index2 As Integer = 0 To mdsTaxesDetail2.Tables("TaxesDetail").Rows.Count - 1

                    Dim row As DataRow() = mdsTaxesDetail.Tables("TaxesDetail").Select(String.Format("TaxesID={0} and ProductID={1}", mdsTaxesDetail2.Tables("TaxesDetail").Rows.Item(0).ItemArray(0), mdsTaxesDetail2.Tables("TaxesDetail").Rows.Item(0).ItemArray(6)))

                    If row.Count() > 0 Then
                        mdsTaxesDetail.Tables("TaxesDetail").Rows.Remove(row(0))
                    End If


                    mdsTaxesDetail2.Tables("TaxesDetail").Rows.RemoveAt(0)
                Next
            End If



            Me.Save = False
            Me.Close()
        End Sub

        Public Property Taxes() As DataSet
            Get
                Return mdsTaxesDetail
            End Get
            Set(ByVal Value As DataSet)
                mdsTaxesDetail = Value
            End Set
        End Property


        Public Property Product() As DataSet
            Get
                Return mdsProduct
            End Get
            Set(ByVal Value As DataSet)
                mdsProduct = Value
            End Set
        End Property

        Public Property Product1() As Integer
            Get
                Return idProduct
            End Get
            Set(ByVal Value As Integer)
                idProduct = Value
            End Set
        End Property

        Public Property ProductName() As String
            Get
                Return nameProduct
            End Get
            Set(ByVal Value As String)
                nameProduct = Value
            End Set
        End Property

        Public Property TaxesByProduct() As Decimal
            Get
                Return mintTaxesByProduct
            End Get
            Set(ByVal Value As Decimal)
                mintTaxesByProduct = Value
            End Set
        End Property


        Public Property ThirdPartyID() As Integer
            Get
                Return mintThirdPartyID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyID = Value
            End Set
        End Property


        Public Property Save() As Boolean
            Get
                Return bCancel
            End Get
            Set(ByVal Value As Boolean)
                bCancel = Value
            End Set
        End Property

        Private Sub cboProducts_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboProducts.SelectedIndexChanged
            txtValorProducto.Text = String.Empty
            txtTaxValue.Text = String.Empty

            Call LoadTaxes(cboProducts.SelectedValue.ToString())

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub cboTaxes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTaxes.SelectedIndexChanged
            'Dim idproduct As String = cboProducts.SelectedValue.ToString()

            If txtValorProducto.Text = "" Then
                MessageBox.Show("Debe ingresar el valor del producto", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            Else
                Call CalculateActualTax(False)
            End If
            'Call calculateTexbox()
        End Sub

        Dim dvTax As DataView
        Private Sub CalculateActualTax(ByVal farelostfocus As Boolean)
            Dim Base As Decimal
            Dim Perc As Decimal
            Dim Net As Decimal
            Dim percentdian As Int32

            If cboTaxes.SelectedValue IsNot Nothing Then 'Agregue este if
                Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
                Dim dsCExtendedProperties As DataSet
                'Dim intTables As Integer
                objParameters = New Collection
                objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
                objDb.SPName = "sp_LoadTaxes"
                objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset


                'AddParameter("@bEmployeeId", True, DbType.Boolean) --ajustar si no tiene impuestos que lo deje pasar 
                AddParameter("@intID", DbType.Int64, cboTaxes.SelectedValue.ToString(), ParameterDirection.Input)
                'AddParameter("@CUSTOMERID", Me.CustomerId, DbType.Int64)

                If objDb.ExecuteSP(objParameters) Then
                    dsCExtendedProperties = objDb.Dataset
                    objDb = Nothing

                    Perc = dsCExtendedProperties.Tables(0).Rows(0)("Percentage")
                    Base = dsCExtendedProperties.Tables(0).Rows(0)("Base")
                    Net = dsCExtendedProperties.Tables(0).Rows(0)("Net")
                    TypeTaxe = dsCExtendedProperties.Tables(0).Rows(0)("TypeID")
                    porcentaje = Perc
                    neto = Net


                    txtPerc.Text = Format(Perc, "###.0000")
                    txtNet.Text = Format(Net, "###,###,###.0000")
                    txtbase.Text = Format(Base, "###.0000")

                    If Net > 0 Then
                        txtTaxValue.Text = Net
                    End If

                    'If IsNumeric(txtFare.Text) Then
                    '    'txtTaxValue.Text = Format(Math.Round((Base * Perc * CDec(txtFare.Text) / 10000) + Net, gintDecimalPrecision, MidpointRounding.AwayFromZero), "###,###,###.00")
                    '    txtTaxValue.Text = Format(CDec((Base * Perc * CDec(txtFare.Text) / 10000) + Net), "###,###,###.00")
                    'End If

                End If

                If txtValorProducto.Text <> "" Then

                    If TypeTaxe = 11 Or TypeTaxe = 12 Or TypeTaxe = 13 Or TypeTaxe = 1 Then
                        txtTaxValue.Text = Format(Base * Perc * CDec(txtValorProducto.Text) / 10000 + Net, "###,###,###.0000")

                        If TypeTaxe = 1 Then
                            txtTaxValue.Text = Format(CDec(txtTaxValue.Text))
                        Else
                            txtTaxValue.Text = Format(CDec(txtTaxValue.Text) * -1)
                        End If

                    End If

                    End If

            End If 'Agregue este end if

        End Sub

        Private Sub cmdAddTax_Click(sender As Object, e As EventArgs) Handles cmdAddTax.Click

            If IsNumeric(txtValorProducto.Text) = False Then
                MessageBox.Show("Debe agregar el valor del producto", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub

            End If

            'If mdsTaxesDetail2.Tables("TaxesDetail").Rows.Count > 0 And cboProducts.SelectedValue.ToString() = idproduct Then
            If mdsTaxesDetail2.Tables("TaxesDetail").Rows.Count > 0 Then
                'mdsTaxesDetail2.Tables("TaxesDetail").Select(String.Format("ProductID={0}", cboProducts.SelectedValue)).Count() > 0
                If mdsTaxesDetail2.Tables("TaxesDetail").Select(String.Format("TaxesID={0} and ProductID={1}", Me.cboTaxes.SelectedValue, cboProducts.SelectedValue)).Count() > 0 Then
                    MessageBox.Show(String.Format("El impuesto ya esta agregado para el producto {0}", cboProducts.Text), "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If

            If mdsTaxesDetail.Tables("TaxesDetail").Rows.Count > 0 Then
                'mdsTaxesDetail2.Tables("TaxesDetail").Select(String.Format("ProductID={0}", cboProducts.SelectedValue)).Count() > 0
                If mdsTaxesDetail.Tables("TaxesDetail").Select(String.Format("TaxesID={0} and ProductID={1}", Me.cboTaxes.SelectedValue, cboProducts.SelectedValue)).Count() > 0 Then
                    MessageBox.Show(String.Format("El impuesto ya esta agregado para el producto {0}", cboProducts.Text), "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If

            'If mdsProductsDocumentItem.Tables("ProductsDocument").Rows.Count > 0 Then
            '    'mdsTaxesDetail2.Tables("TaxesDetail").Select(String.Format("ProductID={0}", cboProducts.SelectedValue)).Count() > 0
            '    If mdsProductsDocumentItem.Tables("ProductsDocument").Select(String.Format("TaxesID={0} and ProductID={1}", Me.cboTaxes.SelectedValue, cboProducts.SelectedValue)).Count() > 0 Then
            '        MessageBox.Show(String.Format("El impuesto ya esta agregado para el producto {0}", cboProducts.Text), "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '        Exit Sub
            '    End If
            'End If

            Call calculateTexbox()
            Call AddTaxesToGrid()

        End Sub

        Private Function AddTaxesToGrid()

            Dim drRow As DataRow

            'Agregue este bloque
            Dim taxe As String = "0"

            If Me.cboTaxes.SelectedValue IsNot Nothing Then
                taxe = Me.cboTaxes.SelectedValue
            End If
            'hasta aqui este bloque

            'datos paa dataset secundario 
            drRow = mdsTaxesDetail2.Tables("TaxesDetail").NewRow
            drRow.Item(0) = taxe  'PaymentMethodID ' use la variable que cree arriba
            drRow.Item(1) = CType(Me.cboTaxes.Text, String)  'PaymentMethodName
            drRow.Item(2) = CType(Me.txtPerc.Text, Decimal) 'Amount    
            drRow.Item(3) = CType(Me.txtbase.Text, Decimal) 'Amount   
            drRow.Item(4) = CType(Me.txtNet.Text, Decimal) 'Amount   
            drRow.Item(5) = CType(Me.txtTaxValue.Text, Decimal) 'Amount   
            drRow.Item(6) = Me.cboProducts.SelectedValue 'ProductID  
            drRow.Item(7) = Me.cboProducts.Text 'Product
            drRow.Item(8) = CType(Me.txtValorProducto.Text, Decimal) 'ValorProducto 
            mdsTaxesDetail2.Tables("TaxesDetail").Rows.Add(drRow)

            'datos para dataset principal

            drRow = mdsTaxesDetail.Tables("TaxesDetail").NewRow
            drRow.Item(0) = taxe  'PaymentMethodID ' use la variable que cree arriba
            drRow.Item(1) = CType(Me.cboTaxes.Text, String)  'PaymentMethodName
            drRow.Item(2) = CType(Me.txtPerc.Text, Decimal) 'Amount    
            drRow.Item(3) = CType(Me.txtbase.Text, Decimal) 'Amount   
            drRow.Item(4) = CType(Me.txtNet.Text, Decimal) 'Amount   
            drRow.Item(5) = CType(Me.txtTaxValue.Text, Decimal) 'Amount
            drRow.Item(6) = Me.cboProducts.SelectedValue 'Product
            drRow.Item(7) = Me.cboProducts.Text 'Product
            drRow.Item(8) = CType(Me.txtValorProducto.Text, Decimal) 'ValorProducto
            mdsTaxesDetail.Tables("TaxesDetail").Rows.Add(drRow)
            idProduct = cboProducts.SelectedValue.ToString()

            If mdsTaxesDetail2.Tables("TaxesDetail").Rows.Count > 0 Then
                StyleTaxes()
                Dim taxes As Decimal = 0

                taxes = Convert.ToDecimal(mdsTaxesDetail2.Tables("TaxesDetail").Compute("SUM(Amount)", ""))
                txtValorNetoProducto.Text = Format(CDec(txtValorProducto.Text) + taxes, "###,###,###.0000")

            End If
        End Function

        Private Sub StyleTaxes()
            Me.grdTaxes.DataSource = mdsTaxesDetail2.Tables("TaxesDetail")
            Me.grdTaxes.TableStyles(0).MappingName = mdsTaxesDetail2.Tables("TaxesDetail").TableName
            Me.grdTaxes.TableStyles(0).GridColumnStyles(0).MappingName = "Description"
            Me.grdTaxes.TableStyles(0).GridColumnStyles(1).MappingName = "Amount"
            Me.grdTaxes.TableStyles(0).GridColumnStyles(2).MappingName = "Percentage"
            Me.grdTaxes.TableStyles(0).GridColumnStyles(3).MappingName = "Base"
            Me.grdTaxes.TableStyles(0).GridColumnStyles(4).MappingName = "Net"

            'Me.grdTaxes.TableStyles(0).GridColumnStyles(7).MappingName = "Product"

        End Sub


        Private Sub calculateTexbox()
            Dim Base As Decimal
            Dim Perc As Decimal
            Dim Net As Decimal
            Dim TaxValue As Decimal = 0


            If IsNumeric(txtValorProducto.Text) Then
                If IsNumeric(txtbase.Text) Then
                    Base = CDec(txtbase.Text)
                    Perc = CDec(txtPerc.Text)
                    Net = CDec(txtNet.Text)
                    If txtTaxValue.Text IsNot Nothing And txtTaxValue.Text <> "" Then
                        TaxValue = CDec(txtTaxValue.Text)
                    End If


                    'txtValorNetoProducto.Text = Format((CDec(txtValorProducto.Text) * CDec(txtPerc.Text) / 100) + CDec(txtNet.Text), "###,###,###.00")
                    'txtTaxValue.Text = Format(Math.Round((Base * Perc * CDec(txtValorProducto.Text) / 10000) + Net, gintDecimalPrecision, MidpointRounding.AwayFromZero), "###,###,###.00")

                    'este if calcula el porcentaje del valor ingresado en txtTaxValue
                    If txtTaxValue.Text IsNot Nothing And txtTaxValue.Text <> "" And txtTaxValue.Text <> "0" Then
                        If TaxValue <> 0 Then
                            txtPerc.Text = Format(TaxValue * 100 / CDec(txtValorProducto.Text), "###,###,###.0000")

                        End If

                    Else
                        txtTaxValue.Text = Format(CDec(txtbase.Text) * CDec(txtPerc.Text) * CDec(txtValorProducto.Text) / 10000 + CDec(txtNet.Text), "###,###,###.0000")
                        TaxValue = CDec(txtbase.Text) * CDec(txtPerc.Text) * CDec(txtValorProducto.Text) / 10000 + CDec(txtNet.Text)
                    End If
                    Base = Format(CDec(txtValorProducto.Text * Base) / 100)





                    If TypeTaxe = 11 Or TypeTaxe = 12 Or TypeTaxe = 13 Then

                        If CDec(TaxValue) < 0 Then
                            TaxValue = CDec(TaxValue) * 1
                            txtTaxValue.Text = CDec(TaxValue) * 1
                        Else
                            txtTaxValue.Text = CDec(TaxValue) * -1
                            TaxValue = CDec(TaxValue) * -1
                        End If

                    End If

                    txtValorNetoProducto.Text = Format((CDec(txtValorProducto.Text) + CDec(TaxValue)), "###,###,###.0000")
                    txtbase.Text = Format(Base, "###.0000")
                End If
            End If

        End Sub


#Region "DATASETS"
        Private Sub CreateTaxes2tMethods()
            Dim objTaxesMethods2 As New Treasury.clsCreateTreassuryDatasets
            mdsTaxesDetail2 = objTaxesMethods2.CreateTaxesDataset
            objTaxesMethods2 = Nothing
        End Sub
#End Region

        Private Sub txtValorProducto_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtValorProducto.TextChanged
            'Call calculateTexbox()
            txtValorNetoProducto.Text = txtValorProducto.Text

        End Sub

        Private Sub txtPerc_TextChanged(sender As Object, e As EventArgs) Handles txtPerc.TextChanged

            'Call calculateTexbox()

            If txtValorProducto.Text <> "" And porcentaje <> txtPerc.Text Then
                txtTaxValue.Text = Format(CDec(txtbase.Text) * CDec(txtPerc.Text) * CDec(txtValorProducto.Text) / 10000 + CDec(txtNet.Text), "###,###,###.0000")
                If TypeTaxe = 11 Or TypeTaxe = 12 Or TypeTaxe = 13 Then
                    txtTaxValue.Text = Format(CDec(txtTaxValue.Text) * -1)
                End If

            End If

        End Sub

        Private Sub txtbase_TextChanged(sender As Object, e As EventArgs) Handles txtbase.TextChanged
            'Call calculateTexbox()
        End Sub

        Private Sub txtValorProducto_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValorProducto.LostFocus
            If IsNumeric(txtValorProducto.Text) Then
                txtValorProducto.Text = Format(CDec(txtValorProducto.Text), "###,###,###.00")
            End If
        End Sub

        Private Sub txtbase_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtbase.LostFocus
            If IsNumeric(txtValorProducto.Text) Then
                txtbase.Text = Format(CDec(txtbase.Text), "###.00")
                Call calculateTexbox()
            End If
        End Sub

        Private Sub UscIntegraBoton1_Click(sender As Object, e As EventArgs) Handles UscIntegraBoton1.Click

            Call ValidateSave()


        End Sub

        Private Function ValidateSave()

            Dim result As Decimal
            result = mdsTaxesDetail2.Tables("TaxesDetail").Rows.Count

            If IsNumeric(txtValorProducto.Text) = False Then
                MessageBox.Show("Debe agregar el valor del producto", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End If

            If mdsTaxesDetail2.Tables("TaxesDetail").Rows.Count > 0 Then
                TaxesByProduct = Convert.ToDecimal(mdsTaxesDetail2.Tables("TaxesDetail").Compute("SUM(Amount)", ""))
            Else
                TaxesByProduct = 0

            End If
            Product1 = cboProducts.SelectedValue.ToString()
            ProductName = cboProducts.SelectedText.ToString()
            Me.Save = True
        End Function

        Private Sub cmdRemoveTax_Click(sender As Object, e As EventArgs) Handles cmdRemoveTax.Click
            If mdsTaxesDetail2.Tables("TaxesDetail").Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Impuestos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else

                Dim actRow1 As Integer
                Dim taxes As Decimal = 0
                actRow1 = Me.grdTaxes.CurrentCell.RowNumber
                mdsTaxesDetail2.Tables("TaxesDetail").Rows.RemoveAt(actRow1)
                'dtGridInvoice.Refresh()
                If mdsTaxesDetail2.Tables("TaxesDetail").Rows.Count > 0 Then
                    taxes = Convert.ToDecimal(mdsTaxesDetail2.Tables("TaxesDetail").Compute("SUM(Amount)", ""))
                End If

                mdsTaxesDetail.Tables("TaxesDetail").Rows.RemoveAt(actRow1)

                Call calculateTexbox()
                txtValorNetoProducto.Text = Convert.ToDecimal(txtValorProducto.Text) - taxes
            End If
        End Sub

        Private Sub txtNet_TextChanged(sender As Object, e As EventArgs) Handles txtNet.TextChanged

            If Not txtNet.Text.StartsWith(",") Then
                If txtValorProducto.Text <> "" And neto <> Format(CDec(txtNet.Text), "###,###,###.00") Then
                    txtTaxValue.Text = Format(CDec(txtNet.Text), "###,###,###.00")
                    txtValorNetoProducto.Text = Format(CDec(txtValorProducto.Text) + CDec(txtNet.Text))

                End If
            End If

        End Sub

        Private Sub txtTaxValue_TextChanged(sender As Object, e As EventArgs) Handles txtTaxValue.TextChanged

        End Sub
    End Class

End Namespace
