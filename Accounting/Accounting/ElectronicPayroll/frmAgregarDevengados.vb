Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Accounting
    Public Class frmAgregarDevengados
        Inherits IntegraMenuUserC.IntegraForm
        Private mdsProduct As DataSet
        Private objParameters As Collection
        Const PRODUCTS As Integer = 0
        Private mintProductTypeId As Integer
        Friend WithEvents txtValor As TextBox
        Private mdsDevengadosDetails As DataSet
        Private mdsTaxesDetail2 As DataSet
        Private mintTaxesByProduct As Decimal
        Private mintThirdPartyID As Integer = 0
        Friend WithEvents lbHoraFin As IntegraMenuUserC.uscLabel
        Friend WithEvents txtCantidadDias As TextBox
        Friend WithEvents lbCantidadDias As IntegraMenuUserC.uscLabel
        Friend WithEvents txtConcepto As TextBox
        Friend WithEvents lbConcepto As IntegraMenuUserC.uscLabel
        Friend WithEvents txtPorcentaje As TextBox
        Friend WithEvents lbPorcentaje As IntegraMenuUserC.uscLabel
        Friend WithEvents lbFechaFin As IntegraMenuUserC.uscLabel
        Friend WithEvents lbFechaIni As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpFechaFinal As DateTimePicker
        Friend WithEvents dtpFechaIni As DateTimePicker
        Friend WithEvents cmbHoraIni As ComboBox
        Friend WithEvents cmbHoraFin As ComboBox
        Private bCancel As Boolean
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
        Friend WithEvents cmdEliminar As IntegraMenuUserC.uscIntegraBoton

        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents grdDeduciones As DataGrid
        Friend WithEvents cmdAddTax As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As GroupBox
        Friend WithEvents lbHoraIni As IntegraMenuUserC.uscLabel
        Friend WithEvents lbValor As IntegraMenuUserC.uscLabel
        Friend WithEvents cboDeduciones As ComboBox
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
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.grdDeduciones = New System.Windows.Forms.DataGrid()
            Me.cmdEliminar = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdAddTax = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cmbHoraFin = New System.Windows.Forms.ComboBox()
            Me.cmbHoraIni = New System.Windows.Forms.ComboBox()
            Me.dtpFechaFinal = New System.Windows.Forms.DateTimePicker()
            Me.txtCantidadDias = New System.Windows.Forms.TextBox()
            Me.dtpFechaIni = New System.Windows.Forms.DateTimePicker()
            Me.lbCantidadDias = New IntegraMenuUserC.uscLabel()
            Me.txtConcepto = New System.Windows.Forms.TextBox()
            Me.lbConcepto = New IntegraMenuUserC.uscLabel()
            Me.txtPorcentaje = New System.Windows.Forms.TextBox()
            Me.lbPorcentaje = New IntegraMenuUserC.uscLabel()
            Me.lbFechaFin = New IntegraMenuUserC.uscLabel()
            Me.lbFechaIni = New IntegraMenuUserC.uscLabel()
            Me.lbHoraFin = New IntegraMenuUserC.uscLabel()
            Me.txtValor = New System.Windows.Forms.TextBox()
            Me.lbHoraIni = New IntegraMenuUserC.uscLabel()
            Me.lbValor = New IntegraMenuUserC.uscLabel()
            Me.cboDeduciones = New System.Windows.Forms.ComboBox()
            Me.lblProducts = New IntegraMenuUserC.uscLabel()
            Me.UscIntegraBoton1 = New IntegraMenuUserC.uscIntegraBoton()
            CType(Me.grdDeduciones, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'cmdSalir
            '
            Me.cmdSalir.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.cmdSalir.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdSalir.Location = New System.Drawing.Point(477, 424)
            Me.cmdSalir.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdSalir.Name = "cmdSalir"
            Me.cmdSalir.Size = New System.Drawing.Size(62, 27)
            Me.cmdSalir.TabIndex = 7
            Me.cmdSalir.Text = "Cancelar"
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Id"
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Descripcion"
            Me.DataGridTextBoxColumn2.Width = 200
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Valor"
            Me.DataGridTextBoxColumn3.Width = 85
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "HoraInicial"
            Me.DataGridTextBoxColumn4.Width = 85
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "HoraFinal"
            Me.DataGridTextBoxColumn5.Width = 80
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "FechaInicial"
            Me.DataGridTextBoxColumn6.Width = 80
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "FechaFinal"
            Me.DataGridTextBoxColumn7.Width = 80
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Cantidad"
            Me.DataGridTextBoxColumn8.Width = 80
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Porcentaje"
            Me.DataGridTextBoxColumn9.Width = 80
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Concepto"
            Me.DataGridTextBoxColumn10.Width = 80
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.AllowSorting = False
            Me.DataGridTableStyle2.DataGrid = Me.grdDeduciones
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'grdDeduciones
            '
            Me.grdDeduciones.AllowNavigation = False
            Me.grdDeduciones.AllowSorting = False
            Me.grdDeduciones.CaptionVisible = False
            Me.grdDeduciones.DataMember = ""
            Me.grdDeduciones.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdDeduciones.Location = New System.Drawing.Point(11, 189)
            Me.grdDeduciones.Name = "grdDeduciones"
            Me.grdDeduciones.Size = New System.Drawing.Size(528, 230)
            Me.grdDeduciones.TabIndex = 100090
            Me.grdDeduciones.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            Me.grdDeduciones.TabStop = False
            '
            'cmdEliminar
            '
            Me.cmdEliminar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdEliminar.Location = New System.Drawing.Point(477, 157)
            Me.cmdEliminar.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdEliminar.Name = "cmdEliminar"
            Me.cmdEliminar.Size = New System.Drawing.Size(62, 27)
            Me.cmdEliminar.TabIndex = 37
            Me.cmdEliminar.Text = "Eliminar"
            '
            'cmdAddTax
            '
            Me.cmdAddTax.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdAddTax.Location = New System.Drawing.Point(392, 157)
            Me.cmdAddTax.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdAddTax.Name = "cmdAddTax"
            Me.cmdAddTax.Size = New System.Drawing.Size(61, 27)
            Me.cmdAddTax.TabIndex = 36
            Me.cmdAddTax.Text = "Agregar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cmbHoraFin)
            Me.GroupBox1.Controls.Add(Me.cmbHoraIni)
            Me.GroupBox1.Controls.Add(Me.dtpFechaFinal)
            Me.GroupBox1.Controls.Add(Me.txtCantidadDias)
            Me.GroupBox1.Controls.Add(Me.dtpFechaIni)
            Me.GroupBox1.Controls.Add(Me.lbCantidadDias)
            Me.GroupBox1.Controls.Add(Me.txtConcepto)
            Me.GroupBox1.Controls.Add(Me.lbConcepto)
            Me.GroupBox1.Controls.Add(Me.txtPorcentaje)
            Me.GroupBox1.Controls.Add(Me.lbPorcentaje)
            Me.GroupBox1.Controls.Add(Me.lbFechaFin)
            Me.GroupBox1.Controls.Add(Me.lbFechaIni)
            Me.GroupBox1.Controls.Add(Me.lbHoraFin)
            Me.GroupBox1.Controls.Add(Me.txtValor)
            Me.GroupBox1.Controls.Add(Me.lbHoraIni)
            Me.GroupBox1.Controls.Add(Me.lbValor)
            Me.GroupBox1.Controls.Add(Me.cboDeduciones)
            Me.GroupBox1.Controls.Add(Me.lblProducts)
            Me.GroupBox1.Location = New System.Drawing.Point(11, 11)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Size = New System.Drawing.Size(529, 139)
            Me.GroupBox1.TabIndex = 33
            Me.GroupBox1.TabStop = False
            '
            'cmbHoraFin
            '
            Me.cmbHoraFin.FormattingEnabled = True
            Me.cmbHoraFin.Location = New System.Drawing.Point(270, 105)
            Me.cmbHoraFin.Name = "cmbHoraFin"
            Me.cmbHoraFin.Size = New System.Drawing.Size(101, 21)
            Me.cmbHoraFin.TabIndex = 52
            '
            'cmbHoraIni
            '
            Me.cmbHoraIni.FormattingEnabled = True
            Me.cmbHoraIni.Location = New System.Drawing.Point(79, 108)
            Me.cmbHoraIni.Name = "cmbHoraIni"
            Me.cmbHoraIni.Size = New System.Drawing.Size(96, 21)
            Me.cmbHoraIni.TabIndex = 51
            '
            'dtpFechaFinal
            '
            Me.dtpFechaFinal.CustomFormat = "dd/MM/yyyy"
            Me.dtpFechaFinal.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFechaFinal.Location = New System.Drawing.Point(270, 78)
            Me.dtpFechaFinal.Margin = New System.Windows.Forms.Padding(4)
            Me.dtpFechaFinal.Name = "dtpFechaFinal"
            Me.dtpFechaFinal.Size = New System.Drawing.Size(101, 20)
            Me.dtpFechaFinal.TabIndex = 50
            '
            'txtCantidadDias
            '
            Me.txtCantidadDias.Location = New System.Drawing.Point(270, 43)
            Me.txtCantidadDias.Margin = New System.Windows.Forms.Padding(2)
            Me.txtCantidadDias.MaxLength = 10
            Me.txtCantidadDias.Name = "txtCantidadDias"
            Me.txtCantidadDias.Size = New System.Drawing.Size(101, 20)
            Me.txtCantidadDias.TabIndex = 46
            Me.txtCantidadDias.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'dtpFechaIni
            '
            Me.dtpFechaIni.CustomFormat = "dd/MM/yyyy"
            Me.dtpFechaIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFechaIni.Location = New System.Drawing.Point(81, 81)
            Me.dtpFechaIni.Margin = New System.Windows.Forms.Padding(4)
            Me.dtpFechaIni.Name = "dtpFechaIni"
            Me.dtpFechaIni.Size = New System.Drawing.Size(94, 20)
            Me.dtpFechaIni.TabIndex = 49
            '
            'lbCantidadDias
            '
            Me.lbCantidadDias.AutoSize = True
            Me.lbCantidadDias.Location = New System.Drawing.Point(193, 43)
            Me.lbCantidadDias.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lbCantidadDias.Name = "lbCantidadDias"
            Me.lbCantidadDias.Size = New System.Drawing.Size(73, 13)
            Me.lbCantidadDias.TabIndex = 45
            Me.lbCantidadDias.Text = "Cantidad días"
            '
            'txtConcepto
            '
            Me.txtConcepto.Location = New System.Drawing.Point(270, 43)
            Me.txtConcepto.Margin = New System.Windows.Forms.Padding(2)
            Me.txtConcepto.MaxLength = 10
            Me.txtConcepto.Name = "txtConcepto"
            Me.txtConcepto.Size = New System.Drawing.Size(101, 20)
            Me.txtConcepto.TabIndex = 44
            Me.txtConcepto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lbConcepto
            '
            Me.lbConcepto.AutoSize = True
            Me.lbConcepto.Location = New System.Drawing.Point(197, 43)
            Me.lbConcepto.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lbConcepto.Name = "lbConcepto"
            Me.lbConcepto.Size = New System.Drawing.Size(53, 13)
            Me.lbConcepto.TabIndex = 43
            Me.lbConcepto.Text = "Concepto"
            '
            'txtPorcentaje
            '
            Me.txtPorcentaje.Location = New System.Drawing.Point(270, 43)
            Me.txtPorcentaje.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPorcentaje.MaxLength = 10
            Me.txtPorcentaje.Name = "txtPorcentaje"
            Me.txtPorcentaje.Size = New System.Drawing.Size(101, 20)
            Me.txtPorcentaje.TabIndex = 42
            Me.txtPorcentaje.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lbPorcentaje
            '
            Me.lbPorcentaje.AutoSize = True
            Me.lbPorcentaje.Location = New System.Drawing.Point(195, 43)
            Me.lbPorcentaje.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lbPorcentaje.Name = "lbPorcentaje"
            Me.lbPorcentaje.Size = New System.Drawing.Size(58, 13)
            Me.lbPorcentaje.TabIndex = 41
            Me.lbPorcentaje.Text = "Porcentaje"
            '
            'lbFechaFin
            '
            Me.lbFechaFin.AutoSize = True
            Me.lbFechaFin.Location = New System.Drawing.Point(193, 84)
            Me.lbFechaFin.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lbFechaFin.Name = "lbFechaFin"
            Me.lbFechaFin.Size = New System.Drawing.Size(66, 13)
            Me.lbFechaFin.TabIndex = 39
            Me.lbFechaFin.Text = "Fecha hasta"
            '
            'lbFechaIni
            '
            Me.lbFechaIni.AutoSize = True
            Me.lbFechaIni.Location = New System.Drawing.Point(5, 87)
            Me.lbFechaIni.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lbFechaIni.Name = "lbFechaIni"
            Me.lbFechaIni.Size = New System.Drawing.Size(69, 13)
            Me.lbFechaIni.TabIndex = 37
            Me.lbFechaIni.Text = "Fecha desde"
            '
            'lbHoraFin
            '
            Me.lbHoraFin.AutoSize = True
            Me.lbHoraFin.Location = New System.Drawing.Point(197, 111)
            Me.lbHoraFin.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lbHoraFin.Name = "lbHoraFin"
            Me.lbHoraFin.Size = New System.Drawing.Size(55, 13)
            Me.lbHoraFin.TabIndex = 35
            Me.lbHoraFin.Text = "Hora Final"
            '
            'txtValor
            '
            Me.txtValor.Location = New System.Drawing.Point(81, 40)
            Me.txtValor.Margin = New System.Windows.Forms.Padding(2)
            Me.txtValor.MaxLength = 10
            Me.txtValor.Name = "txtValor"
            Me.txtValor.Size = New System.Drawing.Size(94, 20)
            Me.txtValor.TabIndex = 34
            Me.txtValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lbHoraIni
            '
            Me.lbHoraIni.AutoSize = True
            Me.lbHoraIni.Location = New System.Drawing.Point(5, 113)
            Me.lbHoraIni.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lbHoraIni.Name = "lbHoraIni"
            Me.lbHoraIni.Size = New System.Drawing.Size(58, 13)
            Me.lbHoraIni.TabIndex = 12
            Me.lbHoraIni.Text = "Hora Inicio"
            '
            'lbValor
            '
            Me.lbValor.AutoSize = True
            Me.lbValor.Location = New System.Drawing.Point(4, 40)
            Me.lbValor.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lbValor.Name = "lbValor"
            Me.lbValor.Size = New System.Drawing.Size(31, 13)
            Me.lbValor.TabIndex = 10
            Me.lbValor.Text = "Valor"
            '
            'cboDeduciones
            '
            Me.cboDeduciones.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboDeduciones.Location = New System.Drawing.Point(81, 12)
            Me.cboDeduciones.Margin = New System.Windows.Forms.Padding(1)
            Me.cboDeduciones.Name = "cboDeduciones"
            Me.cboDeduciones.Size = New System.Drawing.Size(434, 21)
            Me.cboDeduciones.TabIndex = 0
            '
            'lblProducts
            '
            Me.lblProducts.AutoSize = True
            Me.lblProducts.Location = New System.Drawing.Point(3, 15)
            Me.lblProducts.Margin = New System.Windows.Forms.Padding(1, 0, 1, 0)
            Me.lblProducts.Name = "lblProducts"
            Me.lblProducts.Size = New System.Drawing.Size(56, 13)
            Me.lblProducts.TabIndex = 8
            Me.lblProducts.Text = "Concepto:"
            '
            'UscIntegraBoton1
            '
            Me.UscIntegraBoton1.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.UscIntegraBoton1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.UscIntegraBoton1.Location = New System.Drawing.Point(391, 424)
            Me.UscIntegraBoton1.Margin = New System.Windows.Forms.Padding(2)
            Me.UscIntegraBoton1.Name = "UscIntegraBoton1"
            Me.UscIntegraBoton1.Size = New System.Drawing.Size(62, 27)
            Me.UscIntegraBoton1.TabIndex = 34
            Me.UscIntegraBoton1.Text = "Aceptar"
            '
            'frmAgregarDevengados
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.CancelButton = Me.cmdSalir
            Me.ClientSize = New System.Drawing.Size(551, 461)
            Me.ControlBox = False
            Me.Controls.Add(Me.cmdEliminar)
            Me.Controls.Add(Me.UscIntegraBoton1)
            Me.Controls.Add(Me.cmdAddTax)
            Me.Controls.Add(Me.grdDeduciones)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdSalir)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2)
            Me.Name = "frmAgregarDevengados"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Selección Devengados"
            CType(Me.grdDeduciones, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Public strProveedor As String
        Public dsOption As DataSet
        Public dsAplicado As DataSet
        Public dsComision As DataSet
        Public strMoneda As String
        Private decAplicado As Decimal

        Private Valor As Integer
        Private HoraIni As Integer
        Private HoraFin As Integer
        Private FechaIni As Integer
        Private FechaFin As Integer
        Private Cantidad As Integer
        Private Porcentaje As Integer
        Private Concepto As Integer




        Private Sub frmItemFactura_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            LoadDeduciones()

            Call CreateDevengadosMethods()

        End Sub

        Private Sub LoadDeduciones()

            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsCExtendedProperties As DataSet
            'Dim intTables As Integer
            objParameters = New Collection
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_listAccruedAndDedutionsActive"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset


            'AddParameter("@bEmployeeId", True, DbType.Boolean)
            AddParameter("@IN_TIPO", DbType.Int64, 1, ParameterDirection.Input)
            'AddParameter("@CUSTOMERID", Me.CustomerId, DbType.Int64)

            If objDb.ExecuteSP(objParameters) Then
                dsCExtendedProperties = objDb.Dataset
                objDb = Nothing
                RemoveHandler cboDeduciones.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged
                'If dsCExtendedProperties.Tables.Count > 0 Then
                'cboCostCenter.DataSource = dsCExtendedProperties.Tables(intTables)
                cboDeduciones.DataSource = dsCExtendedProperties.Tables(0)
                cboDeduciones.ValueMember = "Id"
                cboDeduciones.DisplayMember = "Name"
                cboDeduciones.Refresh()
                'intTables += 1
                AddHandler cboDeduciones.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged

                LoadInfoDeduciones(cboDeduciones.SelectedValue.ToString())

            End If

        End Sub

        Private Sub LoadInfoDeduciones(ByVal id As String)

            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            'Dim intTables As Integer
            objParameters = New Collection
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_listAccruedAndDedutionsDetail"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            'AddParameter("@bEmployeeId", True, DbType.Boolean)
            AddParameter("@IN_ID", DbType.Int64, id, ParameterDirection.Input)
            'AddParameter("@CUSTOMERID", Me.CustomerId, DbType.Int64)

            If objDb.ExecuteSP(objParameters) Then

                Me.dsOption = objDb.Dataset

                If dsOption.Tables(0).Rows.Count > 0 Then
                    Me.Valor = dsOption.Tables(0).Rows(0).Item("Valor").ToString()
                    Me.HoraIni = dsOption.Tables(0).Rows(0).Item("HoraIni").ToString()
                    Me.HoraFin = dsOption.Tables(0).Rows(0).Item("HoraFin").ToString()
                    Me.FechaIni = dsOption.Tables(0).Rows(0).Item("FechaIni").ToString()
                    Me.FechaFin = dsOption.Tables(0).Rows(0).Item("FechaFin").ToString()
                    Me.Cantidad = dsOption.Tables(0).Rows(0).Item("Cantidad").ToString()
                    Me.Porcentaje = dsOption.Tables(0).Rows(0).Item("Porcentaje").ToString()
                    Me.Concepto = dsOption.Tables(0).Rows(0).Item("Concepto").ToString()


                    If (dsOption.Tables(0).Rows(0).Item("Valor") = 1) Then
                        Me.txtValor.Visible = True
                        Me.lbValor.Visible = True
                        Me.txtValor.Text = vbNullString
                    Else
                        Me.txtValor.Visible = False
                        Me.lbValor.Visible = False
                        Me.txtValor.Text = vbNullString
                    End If

                    If (dsOption.Tables(0).Rows(0).Item("HoraIni") = 1) Then
                        Me.cmbHoraIni.Visible = True
                        Me.lbHoraIni.Visible = True

                        Dim i As Integer 'Counter 1
                        For i = 0 To 24
                            cmbHoraIni.Items.Add(i.ToString("00"))
                        Next
                    Else
                        Me.cmbHoraIni.Visible = False
                        Me.lbHoraIni.Visible = False
                        Me.cmbHoraIni.Text = ""
                    End If


                    If (dsOption.Tables(0).Rows(0).Item("HoraFin") = 1) Then
                        Me.cmbHoraFin.Visible = True
                        Me.lbHoraFin.Visible = True
                        Dim i As Integer 'Counter 1
                        For i = 0 To 24
                            cmbHoraFin.Items.Add(i.ToString("00"))
                        Next
                    Else
                        Me.cmbHoraFin.Visible = False
                        Me.lbHoraFin.Visible = False
                        Me.cmbHoraFin.Text = ""
                    End If
                    If (dsOption.Tables(0).Rows(0).Item("FechaIni") = 1) Then
                        Me.dtpFechaIni.Visible = True
                        Me.lbFechaIni.Visible = True
                        Me.dtpFechaIni.Format = DateTimePickerFormat.Short
                    Else
                        Me.dtpFechaIni.Visible = False
                        Me.lbFechaIni.Visible = False
                        dtpFechaIni.Format = DateTimePickerFormat.Custom
                        dtpFechaIni.CustomFormat = "    "

                    End If
                    If (dsOption.Tables(0).Rows(0).Item("FechaFin") = 1) Then
                        Me.dtpFechaFinal.Visible = True
                        Me.lbFechaFin.Visible = True
                        Me.dtpFechaFinal.Format = DateTimePickerFormat.Short
                    Else
                        Me.dtpFechaFinal.Visible = False
                        Me.lbFechaFin.Visible = False
                        dtpFechaFinal.Format = DateTimePickerFormat.Custom
                        dtpFechaFinal.CustomFormat = "    "
                    End If
                    If (dsOption.Tables(0).Rows(0).Item("Cantidad") = 1) Then
                        Me.txtCantidadDias.Visible = True
                        Me.lbCantidadDias.Visible = True
                        Me.txtCantidadDias.Text = vbNullString
                    Else
                        Me.txtCantidadDias.Visible = False
                        Me.lbCantidadDias.Visible = False
                        Me.txtCantidadDias.Text = vbNullString
                    End If
                    If (dsOption.Tables(0).Rows(0).Item("Porcentaje") = 1) Then
                        Me.txtPorcentaje.Visible = True
                        Me.lbPorcentaje.Visible = True
                        Me.txtPorcentaje.Text = vbNullString
                    Else
                        Me.txtPorcentaje.Visible = False
                        Me.lbPorcentaje.Visible = False
                        Me.txtPorcentaje.Text = vbNullString
                    End If
                    If (dsOption.Tables(0).Rows(0).Item("Concepto") = 1) Then
                        Me.txtConcepto.Visible = True
                        Me.lbConcepto.Visible = True
                        Me.txtConcepto.Text = vbNullString
                    Else
                        Me.txtConcepto.Visible = False
                        Me.lbConcepto.Visible = False
                        Me.txtConcepto.Text = vbNullString
                    End If

                End If
            End If

        End Sub

        Private Sub cmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSalir.Click
            Me.Save = False
            Me.Close()
        End Sub

        Public Property Devengados() As DataSet
            Get
                Return mdsDevengadosDetails
            End Get
            Set(ByVal Value As DataSet)
                mdsDevengadosDetails = Value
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

        Private Sub cboProducts_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboDeduciones.SelectedIndexChanged
            Call LoadInfoDeduciones(cboDeduciones.SelectedValue.ToString())
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Dim dvTax As DataView


        Private Sub cmdAddTax_Click(sender As Object, e As EventArgs) Handles cmdAddTax.Click
            Call AddDeducionesToGrid()
        End Sub

        Private Function AddDeducionesToGrid()
            Dim drRow As DataRow

            If (Me.Valor = 1) And (String.IsNullOrWhiteSpace(Me.txtValor.Text)) = True Then
                MessageBox.Show("Debe agregar el valor", "Devengados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End If

            If (Me.HoraIni = 1) And (String.IsNullOrWhiteSpace(Me.cmbHoraIni.Text)) = True Then
                MessageBox.Show("Debe ingresar la hora inicial", "Devengados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End If

            If (Me.HoraFin = 1) And (String.IsNullOrWhiteSpace(Me.cmbHoraFin.Text)) = True Then
                MessageBox.Show("Debe ingresar la hora final", "Devengados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End If

            If (Me.FechaIni = 1) And (String.IsNullOrWhiteSpace(Me.dtpFechaIni.Text)) = True Then
                MessageBox.Show("Debe ingresar la fecha desde", "Devengados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End If

            If (Me.FechaFin = 1) And (String.IsNullOrWhiteSpace(Me.dtpFechaFinal.Text)) = True Then
                MessageBox.Show("Debe ingresar la fecha hasta", "Devengados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End If

            If (Me.Cantidad = 1) And (String.IsNullOrWhiteSpace(Me.txtCantidadDias.Text)) = True Then
                MessageBox.Show("Debe ingresar la cantidad de dias", "Devengados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End If

            If (Me.Porcentaje = 1) And (String.IsNullOrWhiteSpace(Me.txtPorcentaje.Text)) = True Then
                MessageBox.Show("Debe ingresar el porcentaje", "Devengados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End If

            If (Me.Concepto = 1) And (String.IsNullOrWhiteSpace(Me.txtConcepto.Text)) = True Then
                MessageBox.Show("Debe ingresar el porcentaje", "Devengados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End If

            'If mdsDevengadosDetails.Tables(0).Rows.Count > 0 Then

            '    For Each row As DataRow In mdsDevengadosDetails.Tables(0).Rows

            '        If (Me.cboDeduciones.SelectedValue = row("Id")) Then
            '            MessageBox.Show("No se puede repetir el concepto", "Deduciones", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '            Exit Function
            '        End If

            '    Next row
            'End If

            'datos paa dataset secundario 
            drRow = mdsDevengadosDetails.Tables("DevengadosDetails").NewRow
            drRow.Item(0) = Me.cboDeduciones.SelectedValue
            drRow.Item(1) = CType(Me.cboDeduciones.Text, String)
            drRow.Item(2) = CType(Me.txtValor.Text, Decimal)
            If (String.IsNullOrWhiteSpace(Me.cmbHoraIni.Text) = False) Then
                drRow.Item(3) = CType(Me.cmbHoraIni.Text, String)
            Else
                drRow.Item(3) = ""
            End If

            If (String.IsNullOrWhiteSpace(Me.cmbHoraFin.Text) = False) Then
                drRow.Item(4) = CType(Me.cmbHoraFin.Text, String)
            Else
                drRow.Item(4) = ""
            End If

            Dim Cantidadhoras As Integer
            If (Me.HoraIni = 1 And Me.FechaIni = 1) Then

                Cantidadhoras = Math.Abs(Convert.ToInt32(Me.cmbHoraIni.Text) - Convert.ToInt32(Me.cmbHoraFin.Text))
            End If

            If (Me.HoraIni = 1 And Me.FechaIni <> 1) Then

                Cantidadhoras = Math.Abs(Convert.ToInt32(Me.cmbHoraIni.Text) - Convert.ToInt32(Me.cmbHoraFin.Text))
            End If




            If (String.IsNullOrWhiteSpace(Me.dtpFechaIni.Text) = False) Then

                drRow.Item(5) = CType(DateTime.ParseExact(dtpFechaIni.Value.ToString("dd/MM/yyyy"), "dd/MM/yyyy", Nothing), String)
            Else
                drRow.Item(5) = ""
            End If

            If (String.IsNullOrWhiteSpace(Me.dtpFechaFinal.Text) = False) Then

                drRow.Item(6) = CType(DateTime.ParseExact(dtpFechaFinal.Value.ToString("dd/MM/yyyy"), "dd/MM/yyyy", Nothing), String)
            Else
                drRow.Item(6) = ""
            End If

            Dim Cantidaddias As Integer
            If (Me.HoraIni <> 1 And Me.FechaIni = 1) Then

                Cantidaddias = DateDiff(DateInterval.Day, Convert.ToDateTime(Me.dtpFechaIni.Text), Convert.ToDateTime(Me.dtpFechaFinal.Text))

            End If


            If (String.IsNullOrWhiteSpace(Me.txtCantidadDias.Text) = False) Then
                drRow.Item(7) = CType(Me.txtCantidadDias.Text, String)
            ElseIf (Me.HoraIni <> 1 And Me.FechaIni = 1) Then
                drRow.Item(7) = Cantidaddias
            ElseIf (Me.HoraIni = 1 And Me.FechaIni = 1) Then
                drRow.Item(7) = Cantidadhoras
            Else
                drRow.Item(7) = ""
            End If

            If (String.IsNullOrWhiteSpace(Me.txtPorcentaje.Text) = False) Then
                drRow.Item(8) = CType(Me.txtPorcentaje.Text, String)
            Else
                drRow.Item(8) = ""
            End If

            If (String.IsNullOrWhiteSpace(Me.txtConcepto.Text) = False) Then
                drRow.Item(9) = CType(Me.txtConcepto.Text, String)
            Else
                drRow.Item(9) = ""
            End If

            mdsDevengadosDetails.Tables("DevengadosDetails").Rows.Add(drRow)

            If mdsDevengadosDetails.Tables("DevengadosDetails").Rows.Count > 0 Then
                StyleTaxes()
            End If

        End Function

        Private Sub StyleTaxes()
            Me.grdDeduciones.DataSource = mdsDevengadosDetails.Tables("DevengadosDetails")
            Me.grdDeduciones.TableStyles(0).MappingName = mdsDevengadosDetails.Tables("DevengadosDetails").TableName
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(1).MappingName = "Descripcion"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(2).MappingName = "Valor"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(3).MappingName = "HoraIni"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(4).MappingName = "HoraFin"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(5).MappingName = "FechaIni"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(6).MappingName = "FehaFin"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(7).MappingName = "Dias"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(8).MappingName = "Porcentaje"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(9).MappingName = "Concepto"

        End Sub

#Region "DATASETS"
        Private Sub CreateDevengadosMethods()
            Dim objDeduciones As New Transactions.clsTransactionPayroll
            mdsDevengadosDetails = objDeduciones.CreateDevengadosDataset
            objDeduciones = Nothing
        End Sub
#End Region

        Private Sub txtValorProducto_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValor.LostFocus
            If IsNumeric(txtValor.Text) Then
                txtValor.Text = Format(CDec(txtValor.Text), "###,###,###.00")
            End If
        End Sub



        Private Sub UscIntegraBoton1_Click(sender As Object, e As EventArgs) Handles UscIntegraBoton1.Click

            Call ValidateSave()


        End Sub

        Private Function ValidateSave()

            'Dim result As Decimal
            'result = mdsTaxesDetail2.Tables("DeducionesDetails").Rows.Count

            'If IsNumeric(txtValor.Text) = False Then
            '    MessageBox.Show("Debe agregar el valor del producto", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '    Exit Function
            'End If

            'If mdsTaxesDetail2.Tables("TaxesDetail").Rows.Count > 0 Then
            '    TaxesByProduct = Convert.ToDecimal(mdsTaxesDetail2.Tables("TaxesDetail").Compute("SUM(Amount)", ""))
            'Else
            '    TaxesByProduct = 0

            'End If

            'Me.Save = True
        End Function

        Private Sub cmdEliminar_Click(sender As Object, e As EventArgs) Handles cmdEliminar.Click

            If mdsDevengadosDetails.Tables("DevengadosDetails").Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Deduciones", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim actRow1 As Integer
                actRow1 = Me.grdDeduciones.CurrentCell.RowNumber
                mdsDevengadosDetails.Tables("DevengadosDetails").Rows.RemoveAt(actRow1)
                grdDeduciones.Refresh()
            End If
        End Sub
    End Class

End Namespace
