Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmRTNew
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)


        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private frmPrim As frmMain
        Private mintRowCount As Integer = 0
        Private mintRowCount1 As Integer = 0
        Private dsRT As DataSet
        Private dsTktRT As DataSet
        Private mintRTModify As Integer = 0
        Private AccountNumber As String
        Private mstrDefaultAccount As String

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
        Friend WithEvents tabLegalizar As System.Windows.Forms.TabPage
        Friend WithEvents TabSelect As System.Windows.Forms.TabControl
        Friend WithEvents tabDetalle As System.Windows.Forms.TabPage
        Friend WithEvents grdLegalizar As System.Windows.Forms.DataGrid
        Friend WithEvents grdDetalle As System.Windows.Forms.DataGrid
        Friend WithEvents cmdLegalizar As System.Windows.Forms.Button
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn17 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn18 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridBoolColumn1 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents cmdGRetiro As System.Windows.Forms.Button
        Friend WithEvents cmdPrint As System.Windows.Forms.Button
        Friend WithEvents dtpSalida As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtTasa As System.Windows.Forms.TextBox
        Friend WithEvents grbBusca As System.Windows.Forms.GroupBox
        Friend WithEvents rdoPendiente As System.Windows.Forms.RadioButton
        Friend WithEvents rdoLegalizado As System.Windows.Forms.RadioButton
        Friend WithEvents rdoSalir As System.Windows.Forms.RadioButton
        Friend WithEvents cmdMarca As System.Windows.Forms.Button
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRTNew))
            Me.TabSelect = New System.Windows.Forms.TabControl()
            Me.tabLegalizar = New System.Windows.Forms.TabPage()
            Me.grbBusca = New System.Windows.Forms.GroupBox()
            Me.rdoSalir = New System.Windows.Forms.RadioButton()
            Me.rdoLegalizado = New System.Windows.Forms.RadioButton()
            Me.rdoPendiente = New System.Windows.Forms.RadioButton()
            Me.txtTasa = New System.Windows.Forms.TextBox()
            Me.Label2 = New System.Windows.Forms.Label()
            Me.Label1 = New System.Windows.Forms.Label()
            Me.dtpSalida = New System.Windows.Forms.DateTimePicker()
            Me.cmdPrint = New System.Windows.Forms.Button()
            Me.cmdLegalizar = New System.Windows.Forms.Button()
            Me.grdLegalizar = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetalle = New System.Windows.Forms.TabPage()
            Me.cmdMarca = New System.Windows.Forms.Button()
            Me.cmdGRetiro = New System.Windows.Forms.Button()
            Me.grdDetalle = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridBoolColumn1 = New System.Windows.Forms.DataGridBoolColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.TabSelect.SuspendLayout()
            Me.tabLegalizar.SuspendLayout()
            Me.grbBusca.SuspendLayout()
            CType(Me.grdLegalizar, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetalle.SuspendLayout()
            CType(Me.grdDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'imageList1
            '
            Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
            'TabSelect
            '
            Me.TabSelect.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.TabSelect.Controls.Add(Me.tabLegalizar)
            Me.TabSelect.Controls.Add(Me.tabDetalle)
            Me.TabSelect.Location = New System.Drawing.Point(4, 57)
            Me.TabSelect.Name = "TabSelect"
            Me.TabSelect.SelectedIndex = 0
            Me.TabSelect.Size = New System.Drawing.Size(881, 445)
            Me.TabSelect.TabIndex = 0
            '
            'tabLegalizar
            '
            Me.tabLegalizar.Controls.Add(Me.grbBusca)
            Me.tabLegalizar.Controls.Add(Me.txtTasa)
            Me.tabLegalizar.Controls.Add(Me.Label2)
            Me.tabLegalizar.Controls.Add(Me.Label1)
            Me.tabLegalizar.Controls.Add(Me.dtpSalida)
            Me.tabLegalizar.Controls.Add(Me.cmdPrint)
            Me.tabLegalizar.Controls.Add(Me.cmdLegalizar)
            Me.tabLegalizar.Controls.Add(Me.grdLegalizar)
            Me.tabLegalizar.Location = New System.Drawing.Point(4, 22)
            Me.tabLegalizar.Name = "tabLegalizar"
            Me.tabLegalizar.Size = New System.Drawing.Size(873, 419)
            Me.tabLegalizar.TabIndex = 0
            Me.tabLegalizar.Text = "Recibos sin Legalizar"
            '
            'grbBusca
            '
            Me.grbBusca.Controls.Add(Me.rdoSalir)
            Me.grbBusca.Controls.Add(Me.rdoLegalizado)
            Me.grbBusca.Controls.Add(Me.rdoPendiente)
            Me.grbBusca.Location = New System.Drawing.Point(219, 124)
            Me.grbBusca.Name = "grbBusca"
            Me.grbBusca.Size = New System.Drawing.Size(200, 115)
            Me.grbBusca.TabIndex = 31
            Me.grbBusca.TabStop = False
            Me.grbBusca.Visible = False
            '
            'rdoSalir
            '
            Me.rdoSalir.Location = New System.Drawing.Point(11, 79)
            Me.rdoSalir.Name = "rdoSalir"
            Me.rdoSalir.Size = New System.Drawing.Size(104, 24)
            Me.rdoSalir.TabIndex = 2
            Me.rdoSalir.Text = "Salir"
            '
            'rdoLegalizado
            '
            Me.rdoLegalizado.Location = New System.Drawing.Point(11, 49)
            Me.rdoLegalizado.Name = "rdoLegalizado"
            Me.rdoLegalizado.Size = New System.Drawing.Size(130, 24)
            Me.rdoLegalizado.TabIndex = 1
            Me.rdoLegalizado.Text = "Recibos Legalizados"
            '
            'rdoPendiente
            '
            Me.rdoPendiente.Location = New System.Drawing.Point(11, 19)
            Me.rdoPendiente.Name = "rdoPendiente"
            Me.rdoPendiente.Size = New System.Drawing.Size(170, 24)
            Me.rdoPendiente.TabIndex = 0
            Me.rdoPendiente.Text = "Recibos Pendientes Legalizar"
            '
            'txtTasa
            '
            Me.txtTasa.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            Me.txtTasa.Location = New System.Drawing.Point(454, 381)
            Me.txtTasa.Name = "txtTasa"
            Me.txtTasa.Size = New System.Drawing.Size(100, 20)
            Me.txtTasa.TabIndex = 30
            Me.txtTasa.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label2
            '
            Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            Me.Label2.Location = New System.Drawing.Point(120, 384)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(112, 17)
            Me.Label2.TabIndex = 29
            Me.Label2.Text = "Fecha salida de Caja"
            '
            'Label1
            '
            Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            Me.Label1.Location = New System.Drawing.Point(356, 384)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(100, 23)
            Me.Label1.TabIndex = 28
            Me.Label1.Text = "Tasa de cambio"
            '
            'dtpSalida
            '
            Me.dtpSalida.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            Me.dtpSalida.CustomFormat = "dd/MM/yyyy"
            Me.dtpSalida.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpSalida.Location = New System.Drawing.Point(238, 381)
            Me.dtpSalida.Name = "dtpSalida"
            Me.dtpSalida.Size = New System.Drawing.Size(100, 20)
            Me.dtpSalida.TabIndex = 27
            '
            'cmdPrint
            '
            Me.cmdPrint.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            Me.cmdPrint.Image = CType(resources.GetObject("cmdPrint.Image"), System.Drawing.Image)
            Me.cmdPrint.Location = New System.Drawing.Point(831, 374)
            Me.cmdPrint.Name = "cmdPrint"
            Me.cmdPrint.Size = New System.Drawing.Size(34, 28)
            Me.cmdPrint.TabIndex = 26
            '
            'cmdLegalizar
            '
            Me.cmdLegalizar.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            Me.cmdLegalizar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdLegalizar.Location = New System.Drawing.Point(729, 379)
            Me.cmdLegalizar.Name = "cmdLegalizar"
            Me.cmdLegalizar.Size = New System.Drawing.Size(96, 23)
            Me.cmdLegalizar.TabIndex = 1
            Me.cmdLegalizar.Text = "Legalizar RT"
            '
            'grdLegalizar
            '
            Me.grdLegalizar.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdLegalizar.DataMember = ""
            Me.grdLegalizar.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdLegalizar.Location = New System.Drawing.Point(3, 3)
            Me.grdLegalizar.Name = "grdLegalizar"
            Me.grdLegalizar.Size = New System.Drawing.Size(867, 365)
            Me.grdLegalizar.TabIndex = 0
            Me.grdLegalizar.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdLegalizar
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Número"
            Me.DataGridTextBoxColumn1.Width = 75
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
            Me.DataGridTextBoxColumn3.HeaderText = "Proveedor"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Fecha Inicial"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Fecha Final"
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
            Me.DataGridTextBoxColumn7.HeaderText = "IATA"
            Me.DataGridTextBoxColumn7.Width = 75
            '
            'tabDetalle
            '
            Me.tabDetalle.Controls.Add(Me.cmdMarca)
            Me.tabDetalle.Controls.Add(Me.cmdGRetiro)
            Me.tabDetalle.Controls.Add(Me.grdDetalle)
            Me.tabDetalle.Location = New System.Drawing.Point(4, 22)
            Me.tabDetalle.Name = "tabDetalle"
            Me.tabDetalle.Size = New System.Drawing.Size(873, 419)
            Me.tabDetalle.TabIndex = 1
            Me.tabDetalle.Text = "Detalle"
            '
            'cmdMarca
            '
            Me.cmdMarca.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            Me.cmdMarca.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdMarca.Location = New System.Drawing.Point(713, 389)
            Me.cmdMarca.Name = "cmdMarca"
            Me.cmdMarca.Size = New System.Drawing.Size(127, 23)
            Me.cmdMarca.TabIndex = 2
            Me.cmdMarca.Text = "Marcar Todos"
            '
            'cmdGRetiro
            '
            Me.cmdGRetiro.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            Me.cmdGRetiro.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdGRetiro.Location = New System.Drawing.Point(580, 389)
            Me.cmdGRetiro.Name = "cmdGRetiro"
            Me.cmdGRetiro.Size = New System.Drawing.Size(127, 23)
            Me.cmdGRetiro.TabIndex = 1
            Me.cmdGRetiro.Text = "Guardar Retiros"
            '
            'grdDetalle
            '
            Me.grdDetalle.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdDetalle.DataMember = ""
            Me.grdDetalle.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdDetalle.Location = New System.Drawing.Point(3, 3)
            Me.grdDetalle.Name = "grdDetalle"
            Me.grdDetalle.Size = New System.Drawing.Size(867, 380)
            Me.grdDetalle.TabIndex = 0
            Me.grdDetalle.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdDetalle
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridBoolColumn1, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridBoolColumn1
            '
            Me.DataGridBoolColumn1.AllowNull = False
            Me.DataGridBoolColumn1.HeaderText = "Retirar"
            Me.DataGridBoolColumn1.NullText = ""
            Me.DataGridBoolColumn1.NullValue = Nothing
            Me.DataGridBoolColumn1.Width = 75
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Tiquete"
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Valor"
            Me.DataGridTextBoxColumn10.Width = 75
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Tarjeta"
            Me.DataGridTextBoxColumn11.Width = 75
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Número"
            Me.DataGridTextBoxColumn12.Width = 75
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "NIT Cliente"
            Me.DataGridTextBoxColumn13.Width = 75
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "Tarjeta habiente"
            Me.DataGridTextBoxColumn14.Width = 75
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "Voucher"
            Me.DataGridTextBoxColumn15.Width = 75
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = ""
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn16.Width = 75
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Format = ""
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "Factura"
            Me.DataGridTextBoxColumn17.Width = 75
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Format = ""
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.HeaderText = "Autorización"
            Me.DataGridTextBoxColumn18.Width = 75
            '
            'frmRTNew
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.TabSelect)
            Me.Name = "frmRTNew"
            Me.Size = New System.Drawing.Size(895, 507)
            Me.Controls.SetChildIndex(Me.TabSelect, 0)
            Me.TabSelect.ResumeLayout(False)
            Me.tabLegalizar.ResumeLayout(False)
            Me.tabLegalizar.PerformLayout()
            Me.grbBusca.ResumeLayout(False)
            CType(Me.grdLegalizar, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetalle.ResumeLayout(False)
            CType(Me.grdDetalle, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmRTNew_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
            '
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True    'buscar
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
            '
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True    'eliminar

            'tasa
            Dim decTasa As Decimal = 0
            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase1.SPName = "sp_GetSDailyTRM"

            objParameters = New Collection
            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            AddParameter("@intTravelAgencyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@strCoinIATACode", DbType.String, "USD", ParameterDirection.Input)
            AddParameter("@datFecha", DbType.Date, Now, ParameterDirection.Input)
            AddParameter("@decVal", DbType.Decimal, decTasa, ParameterDirection.InputOutput)
            objParameters.Item(4).Precision = 18
            objParameters.Item(4).Scale = 3

            If objDatabase1.ExecuteSP(objParameters) Then

                Me.txtTasa.Text = objParameters.Item(4).Value
                Me.txtTasa.Text = Format(CDec(Me.txtTasa.Text), "###,###.00")

            Else

                Throw New System.Exception(objDatabase1.ErrorNumber.ToString + _
                    " " + objDatabase1.ErrorDescription)

            End If

            Me.rdoPendiente.Checked = True

        End Sub

        Private Sub TabSelect_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TabSelect.Click

            If Me.TabSelect.SelectedTab.Name = "tabDetalle" Then

                If Me.grdLegalizar.VisibleRowCount > 1 Then

                    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
                    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
                    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
                    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo

                    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.SPName = "sp_GetTktRT"

                    objParameters = New Collection
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                    AddParameter("@intRT", DbType.Int32, _
                        Me.grdLegalizar.Item(Me.grdLegalizar.CurrentCell.RowNumber, 0), _
                        ParameterDirection.Input)

                    If objDatabase.ExecuteSP(objParameters) Then

                        dsTktRT = objDatabase.Dataset
                        mintRowCount1 = dsTktRT.Tables(0).Rows.Count

                        Me.grdDetalle.DataSource = dsTktRT.Tables(0)
                        Me.grdDetalle.TableStyles(0).MappingName = dsTktRT.Tables(0).TableName

                        Me.grdDetalle.TableStyles(0).GridColumnStyles(0).MappingName = "retiro"
                        Me.grdDetalle.TableStyles(0).GridColumnStyles(1).MappingName = "tkt"
                        Me.grdDetalle.TableStyles(0).GridColumnStyles(2).MappingName = "CreditValue"
                        Me.grdDetalle.TableStyles(0).GridColumnStyles(3).MappingName = "tarjeta"
                        Me.grdDetalle.TableStyles(0).GridColumnStyles(4).MappingName = "tarjetaNumero"
                        Me.grdDetalle.TableStyles(0).GridColumnStyles(5).MappingName = "nit"
                        Me.grdDetalle.TableStyles(0).GridColumnStyles(6).MappingName = "tarjetahabiente"
                        Me.grdDetalle.TableStyles(0).GridColumnStyles(7).MappingName = "Voucher"
                        Me.grdDetalle.TableStyles(0).GridColumnStyles(8).MappingName = "InvoiceDate"
                        Me.grdDetalle.TableStyles(0).GridColumnStyles(9).MappingName = "InvoiceNumber"
                        Me.grdDetalle.TableStyles(0).GridColumnStyles(10).MappingName = "autorizacion"

                    Else

                        Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                            " " + objDatabase.ErrorDescription)

                    End If
                End If
            End If

            ' lista
            If Me.TabSelect.SelectedTab.Name = "tabList" Then
                ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
            End If

            If Me.TabSelect.SelectedTab.Name = "tabDetalle" Then
                ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False   'primero
                ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False   'anterior
                ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False   'siguiente
                ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False   'ultimo
            End If


        End Sub

        Private Sub cmdLegalizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdLegalizar.Click


            'If VerifyIfDateClosed() = True Then
            '    MsgBox("No se puede realizar el recibo de caja para el día" & "  " & Me.dtpSalida.Text & "  " & ". ¡Ya existe cierre de caja o contable!", MsgBoxStyle.Exclamation)
            '    Me.dtpSalida.Focus()
            '    Exit Sub
            'End If

            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                Dim dtFechaReporte As DateTime

                Try
                    dtFechaReporte = CDate(InputBox("Fecha Inclusion Reporte", "Legalización Recibos de Tesoreria", Now.ToShortDateString))
                Catch ex As Exception
                    MsgBox("Debe digitar Fecha Inclusion Reporte", MsgBoxStyle.Exclamation)
                    Exit Sub
                End Try


                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_RTSave"

                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                AddParameter("@intRT", DbType.Int32, _
                    Me.grdLegalizar.Item(Me.grdLegalizar.CurrentCell.RowNumber, 0), _
                    ParameterDirection.Input)

                AddParameter("@intTravelAgencyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@datFecha", DbType.Date, Me.dtpSalida.Value, ParameterDirection.Input)
                AddParameter("@decTasa", DbType.Decimal, Me.txtTasa.Text, ParameterDirection.Input)
                objParameters.Item(4).Precision = 18
                objParameters.Item(4).Scale = 3
                AddParameter("@datFechaReporte", DbType.Date, dtFechaReporte, ParameterDirection.Input)
                AddParameter("@User", DbType.String, gstrUsuario, ParameterDirection.Input)

                Dim dsRTs As DataSet

                If objDatabase.ExecuteSP(objParameters) Then

                    dsRTs = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load( _
                        System.Configuration.ConfigurationManager.AppSettings("PathReports").ToString() & "\Treasury\rptGenerado.rpt")

                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsRTs.Tables(0))

                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    objfrmReportView.Tittle = Me.tittle
                    objfrmReportView.Source = rptReport
                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                    Dim oo As Object
                    Dim ii As System.EventArgs
                    rdoPendiente_CheckedChanged(oo, ii)

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Integra", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub NewDocument()

            Dim objfrmNew As frmNewRT
            objfrmNew = New frmNewRT
            objfrmNew.mintNumeroRT = 0
            objfrmNew.ShowDialog()

            Dim oo As Object
            Dim ii As System.EventArgs
            rdoPendiente_CheckedChanged(oo, ii)

        End Sub

        Private Sub DeleteDocument()

            If Me.grdLegalizar.VisibleRowCount > 1 Then

                Dim Result As Windows.Forms.DialogResult

                Result = MessageBox.Show("Desea borrar el RT No. " & _
                    Me.grdLegalizar.Item(Me.grdLegalizar.CurrentCell.RowNumber, 0), _
                    "RT", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

                If Result = DialogResult.Yes Then

                    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.SPName = "sp_DeleteRT"

                    objParameters = New Collection
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                    AddParameter("@intRT", DbType.Int32, _
                        Me.grdLegalizar.Item(Me.grdLegalizar.CurrentCell.RowNumber, 0), _
                        ParameterDirection.Input)

                    If objDatabase.ExecuteSP(objParameters) Then

                        ' borrar del dataset
                        Dim mintDelID As New Integer
                        mintDelID = Me.grdLegalizar.CurrentCell.RowNumber
                        dsRT.Tables(0).Rows.RemoveAt(mintDelID)

                    Else

                        Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                            " " + objDatabase.ErrorDescription)

                    End If
                End If
            End If

        End Sub

        Private Sub modifyRT()

            Me.mintRTModify = 0

            If Me.grdLegalizar.VisibleRowCount > 1 Then

                Dim Result As Windows.Forms.DialogResult

                Result = MessageBox.Show("Desea modificar el RT No. " & _
                    Me.grdLegalizar.Item(Me.grdLegalizar.CurrentCell.RowNumber, 0), _
                    "RT", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

                If Result = DialogResult.Yes Then

                    ' traemos el rt
                    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.SPName = "sp_GetRTNo"

                    objParameters = New Collection
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                    AddParameter("@intRT", DbType.Int32, _
                        Me.grdLegalizar.Item(Me.grdLegalizar.CurrentCell.RowNumber, 0), _
                        ParameterDirection.Input)

                    Dim dsRR As DataSet

                    If objDatabase.ExecuteSP(objParameters) Then

                        dsRR = objDatabase.Dataset

                        If dsRR.Tables(0).Rows.Count > 0 Then

                            Dim objfrmNew As frmNewRT
                            objfrmNew = New frmNewRT
                            objfrmNew.mintNumeroRT = _
                                Me.grdLegalizar.Item(Me.grdLegalizar.CurrentCell.RowNumber, 0)

                            objfrmNew.mintThirdPartyID = dsRR.Tables(0).Rows(0).Item("ThirdPartyID")

                            Dim intTipo As Integer
                            If dsRR.Tables(0).Rows(0).Item("TypeDocument") = "P" Then
                                intTipo = 3
                            ElseIf dsRR.Tables(0).Rows(0).Item("TypeDocument") = "I" Then
                                intTipo = 2
                            Else
                                intTipo = 1
                            End If

                            objfrmNew.mintTipoProducto = intTipo
                            objfrmNew.mstrIATA = dsRR.Tables(0).Rows(0).Item("IATA")
                            objfrmNew.fecFin = dsRR.Tables(0).Rows(0).Item("FinalDate")
                            objfrmNew.fecIni = dsRR.Tables(0).Rows(0).Item("InitialDate")

                            objfrmNew.ShowDialog()

                            Dim oo As Object
                            Dim ii As System.EventArgs
                            rdoPendiente_CheckedChanged(oo, ii)

                        End If

                    Else

                        Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                            " " + objDatabase.ErrorDescription)

                    End If

                End If

            End If


        End Sub

        Private Sub cmdPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrint.Click

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ImpreRT"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intRT", DbType.Int32, _
                Me.grdLegalizar.Item(Me.grdLegalizar.CurrentCell.RowNumber, 0), _
                ParameterDirection.Input)

            Dim dsNational As DataSet

            If objDatabase.ExecuteSP(objParameters) Then

                dsNational = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load( _
                    System.Configuration.ConfigurationManager.AppSettings("PathReports").ToString() & "\Treasury\rptRT.rpt")

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsNational.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.EnableOnlyPdf = True
                objfrmReportView.Show()
                objfrmReportView = Nothing


                If Me.cmdLegalizar.Enabled = False Then
                    ' se imprimen los documentos generados

                    Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
                    objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase1.SPName = "sp_ImpreRTGenerado"
                    objParameters = New Collection
                    objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                    AddParameter("@intRT", DbType.Int32, _
                        Me.grdLegalizar.Item(Me.grdLegalizar.CurrentCell.RowNumber, 0), _
                        ParameterDirection.Input)

                    If objDatabase1.ExecuteSP(objParameters) Then

                        Dim dsRTs As New DataSet
                        dsRTs = objDatabase1.Dataset

                        Dim rptReport1 As New Integra_Report.Integra_report.ReportDocument
                        Dim tbCurrent1 As CrystalDecisions.CrystalReports.Engine.Table

                        rptReport1.Load( _
                            System.Configuration.ConfigurationManager.AppSettings("PathReports").ToString() & "\Treasury\rptGenerado.rpt")

                        tbCurrent1 = rptReport1.Database.Tables(0)
                        tbCurrent1.SetDataSource(dsRTs.Tables(0))

                        Dim objfrmReportView1 As frmReportView
                        objfrmReportView1 = New frmReportView
                        objfrmReportView1.MdiParent = frmPrim
                        objfrmReportView1.Source = rptReport1
                        objfrmReportView1.EnableOnlyPdf = True
                        objfrmReportView1.Show()
                        objfrmReportView1 = Nothing

                    End If

                End If

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            If Me.TabSelect.SelectedTab.Name = "tabDetalle" Then

                Select Case intButtomIndex
                    Case 0 'Primero
                        Call gFirstitem(Me.grdDetalle)
                    Case 1 'Anterior
                        Call gPrevItem(Me.grdDetalle)
                    Case 2 'Siguiente
                        Call gNextItem(Me.grdDetalle, mintRowCount1)
                    Case 3 'Ultimo
                        Call gLastItem(Me.grdDetalle, mintRowCount1)
                    Case 10 'Salir
                        RaiseEvent Desechar(Me.tagID)
                        Me.Dispose()
                End Select

            Else

                Select Case intButtomIndex
                    Case 0 'Primero
                        Call gFirstitem(Me.grdLegalizar)
                    Case 1 'Anterior
                        Call gPrevItem(Me.grdLegalizar)
                    Case 2 'Siguiente
                        Call gNextItem(Me.grdLegalizar, mintRowCount)
                    Case 3 'Ultimo
                        Call gLastItem(Me.grdLegalizar, mintRowCount)
                    Case 4 'Buscar
                        Me.grbBusca.Visible = True
                    Case 5 'Nuevo
                        Call NewDocument()
                    Case 6 'Editar
                        Call modifyRT()
                    Case 7 'Grabar
                        'Call SaveDocument()
                    Case 8 'Deshacer
                        'Call CancelEdition()
                    Case 9 'Eliminar
                        Call DeleteDocument()
                    Case 10 'Salir
                        RaiseEvent Desechar(Me.tagID)
                        Me.Dispose()
                End Select

            End If

        End Sub

        Private Sub cmdGRetiro_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdGRetiro.Click

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_UndoRetiro"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            AddParameter("@intRT", DbType.Int32, _
                Me.grdLegalizar.Item(Me.grdLegalizar.CurrentCell.RowNumber, 0), _
                ParameterDirection.Input)

            objDatabase.ExecuteSP(objParameters)

            Dim intID As Integer = 0
            Dim workRow() As DataRow

            workRow = dsTktRT.Tables(0).Select("retiro = true ")

            Dim i As New Integer
            For i = 0 To workRow.GetLength(0) - 1

                intID = workRow(i).Item("ID")

                Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
                objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase1.SPName = "sp_MakeRetiro"
                objParameters = New Collection
                objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                AddParameter("@intID", DbType.Int32, intID, ParameterDirection.Input)
                objDatabase1.ExecuteSP(objParameters)

                workRow(i).Delete()

            Next
            workRow = Nothing

        End Sub

        Private Sub txtTasa_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTasa.TextChanged

            'If Me.txtTasa.Text.Length > 0 Then

            '    Try
            '        txtTasa.Text = Format(CDec(txtTasa.Text), "###,###.00")
            '    Catch ex As Exception
            '        Me.txtTasa.Text = "0.00"
            '        Me.txtTasa.Focus()
            '    End Try

            'End If

        End Sub

        Private Sub rdoPendiente_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoPendiente.CheckedChanged

            'frmPrim = Me.ParentForm

            If Me.rdoPendiente.Checked Then
                Me.cmdLegalizar.Enabled = True
                ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True
                ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True
                ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetRT"

                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intTipo", DbType.Int32, 0, ParameterDirection.Input)


                If objDatabase.ExecuteSP(objParameters) Then

                    dsRT = objDatabase.Dataset
                    mintRowCount = dsRT.Tables(0).Rows.Count

                    Me.grdLegalizar.DataSource = dsRT.Tables(0)
                    Me.grdLegalizar.TableStyles(0).MappingName = dsRT.Tables(0).TableName
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(1).MappingName = "AmadeusIataCode"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(2).MappingName = "aerolinea"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(3).MappingName = "InitialDate"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(4).MappingName = "FinalDate"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(5).MappingName = "TypeDocument"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(6).MappingName = "IATA"

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If

            Else

                Me.cmdLegalizar.Enabled = False
                ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False
                ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False
                ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetRT"

                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intTipo", DbType.Int32, 1, ParameterDirection.Input)


                If objDatabase.ExecuteSP(objParameters) Then

                    dsRT = objDatabase.Dataset
                    mintRowCount = dsRT.Tables(0).Rows.Count

                    Me.grdLegalizar.DataSource = dsRT.Tables(0)
                    Me.grdLegalizar.TableStyles(0).MappingName = dsRT.Tables(0).TableName
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(1).MappingName = "AmadeusIataCode"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(2).MappingName = "aerolinea"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(3).MappingName = "InitialDate"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(4).MappingName = "FinalDate"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(5).MappingName = "TypeDocument"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(6).MappingName = "IATA"

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If

            End If

            Me.grbBusca.Visible = False

        End Sub

        Private Sub rdoLegalizado_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoLegalizado.CheckedChanged

            If Me.rdoLegalizado.Checked Then

                Me.cmdLegalizar.Enabled = False
                ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False
                ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True
                ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetRT"

                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intTipo", DbType.Int32, 1, ParameterDirection.Input)


                If objDatabase.ExecuteSP(objParameters) Then

                    dsRT = objDatabase.Dataset
                    mintRowCount = dsRT.Tables(0).Rows.Count

                    Me.grdLegalizar.DataSource = dsRT.Tables(0)
                    Me.grdLegalizar.TableStyles(0).MappingName = dsRT.Tables(0).TableName
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(1).MappingName = "AmadeusIataCode"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(2).MappingName = "aerolinea"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(3).MappingName = "InitialDate"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(4).MappingName = "FinalDate"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(5).MappingName = "TypeDocument"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(6).MappingName = "IATA"

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If


            Else

                Me.cmdLegalizar.Enabled = True
                ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True
                ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True
                ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetRT"

                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intTipo", DbType.Int32, 0, ParameterDirection.Input)


                If objDatabase.ExecuteSP(objParameters) Then

                    dsRT = objDatabase.Dataset
                    mintRowCount = dsRT.Tables(0).Rows.Count

                    Me.grdLegalizar.DataSource = dsRT.Tables(0)
                    Me.grdLegalizar.TableStyles(0).MappingName = dsRT.Tables(0).TableName
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(1).MappingName = "AmadeusIataCode"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(2).MappingName = "aerolinea"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(3).MappingName = "InitialDate"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(4).MappingName = "FinalDate"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(5).MappingName = "TypeDocument"
                    Me.grdLegalizar.TableStyles(0).GridColumnStyles(6).MappingName = "IATA"

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If

            End If
            Me.grbBusca.Visible = False

        End Sub

        Private Sub rdoSalir_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoSalir.CheckedChanged

            Me.rdoPendiente.Checked = True
            Me.grbBusca.Visible = False

        End Sub

        Private Sub cmdMarca_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdMarca.Click

            Dim row As DataRow
            For Each row In dsTktRT.Tables(0).Rows

                row.BeginEdit()
                row.Item("retiro") = True
                row.EndEdit()

            Next

        End Sub

        Private Sub grdDetalle_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdDetalle.Navigate

        End Sub

        Private Sub txtTasa_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTasa.LostFocus
            txtTasa.Text = Format(Val(txtTasa.Text), "###,###,###.00")
        End Sub


        Private Sub dtpSalida_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpSalida.Leave

            'If VerifyIfDateClosed() = True Then
            '    MsgBox("No se puede realizar el recibo de caja para el día" & "  " & Me.dtpSalida.Text & "  " & ". ¡Ya existe cierre de caja o contable!", MsgBoxStyle.Exclamation)
            '    Me.dtpSalida.Focus()
            'End If

        End Sub



    End Class

End Namespace





