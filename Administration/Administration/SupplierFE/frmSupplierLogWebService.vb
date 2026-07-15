
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports LogAuditoria
Imports System.IO
Namespace Administration
    Public Class frmSupplierLogWebService
        Inherits IntegraMenuUserC.ucIntegraBase
        Private mintRowCount As Integer
        Public Event Desechar(ByVal TagID As Integer)
        Public Sub New()
            InitializeComponent()
        End Sub
        Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSupplierLogWebService))
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.btnAceptar = New System.Windows.Forms.Button()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cboOrigins = New System.Windows.Forms.ComboBox()
            Me.lblOrigen = New IntegraMenuUserC.uscLabel()
            Me.grdListLog = New System.Windows.Forms.DataGrid()
            Me.TabControl1 = New System.Windows.Forms.TabControl()
            Me.TabListDetailLog = New System.Windows.Forms.TabPage()
            Me.Panel3 = New System.Windows.Forms.Panel()
            Me.TabResponses = New System.Windows.Forms.TabPage()
            Me.Panel4 = New System.Windows.Forms.Panel()
            Me.grdResponses = New System.Windows.Forms.DataGridView()
            Me.Panel2 = New System.Windows.Forms.Panel()
            Me.cboEstado = New System.Windows.Forms.ComboBox()
            Me.lblEstado = New IntegraMenuUserC.uscLabel()
            Me.btnOk = New System.Windows.Forms.Button()
            Me.dsResponseEnd = New System.Windows.Forms.DateTimePicker()
            Me.dsResponseInit = New System.Windows.Forms.DateTimePicker()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.cboTiposComprobantes = New System.Windows.Forms.ComboBox()
            Me.lblTipo = New IntegraMenuUserC.uscLabel()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.Panel1.SuspendLayout()
            CType(Me.grdListLog, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabControl1.SuspendLayout()
            Me.TabListDetailLog.SuspendLayout()
            Me.Panel3.SuspendLayout()
            Me.TabResponses.SuspendLayout()
            Me.Panel4.SuspendLayout()
            CType(Me.grdResponses, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.Panel2.SuspendLayout()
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
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.btnAceptar)
            Me.Panel1.Controls.Add(Me.dtpFinalDate)
            Me.Panel1.Controls.Add(Me.dtpInitialDate)
            Me.Panel1.Controls.Add(Me.Label2)
            Me.Panel1.Controls.Add(Me.Label1)
            Me.Panel1.Controls.Add(Me.cboOrigins)
            Me.Panel1.Controls.Add(Me.lblOrigen)
            Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
            Me.Panel1.Location = New System.Drawing.Point(4, 4)
            Me.Panel1.Margin = New System.Windows.Forms.Padding(4)
            Me.Panel1.Name = "Panel1"
            Me.Panel1.Size = New System.Drawing.Size(1197, 106)
            Me.Panel1.TabIndex = 12
            '
            'btnAceptar
            '
            Me.btnAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnAceptar.Location = New System.Drawing.Point(1086, 68)
            Me.btnAceptar.Margin = New System.Windows.Forms.Padding(4)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(100, 30)
            Me.btnAceptar.TabIndex = 8
            Me.btnAceptar.Text = "Aceptar"
            Me.btnAceptar.UseVisualStyleBackColor = True
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(369, 56)
            Me.dtpFinalDate.Margin = New System.Windows.Forms.Padding(4)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(116, 23)
            Me.dtpFinalDate.TabIndex = 7
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(167, 56)
            Me.dtpInitialDate.Margin = New System.Windows.Forms.Padding(4)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(116, 23)
            Me.dtpInitialDate.TabIndex = 6
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(305, 59)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(45, 17)
            Me.Label2.TabIndex = 5
            Me.Label2.Text = "Hasta"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(7, 59)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(125, 17)
            Me.Label1.TabIndex = 4
            Me.Label1.Text = "Incluir Logs Desde"
            '
            'cboOrigins
            '
            Me.cboOrigins.FormattingEnabled = True
            Me.cboOrigins.Location = New System.Drawing.Point(65, 16)
            Me.cboOrigins.Margin = New System.Windows.Forms.Padding(4)
            Me.cboOrigins.Name = "cboOrigins"
            Me.cboOrigins.Size = New System.Drawing.Size(276, 25)
            Me.cboOrigins.TabIndex = 1
            '
            'lblOrigen
            '
            Me.lblOrigen.AutoSize = True
            Me.lblOrigen.Location = New System.Drawing.Point(7, 16)
            Me.lblOrigen.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblOrigen.Name = "lblOrigen"
            Me.lblOrigen.Size = New System.Drawing.Size(51, 17)
            Me.lblOrigen.TabIndex = 0
            Me.lblOrigen.Text = "Origen"
            '
            'grdListLog
            '
            Me.grdListLog.DataMember = ""
            Me.grdListLog.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListLog.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListLog.Location = New System.Drawing.Point(0, 0)
            Me.grdListLog.Margin = New System.Windows.Forms.Padding(4)
            Me.grdListLog.Name = "grdListLog"
            Me.grdListLog.ReadOnly = True
            Me.grdListLog.Size = New System.Drawing.Size(1197, 734)
            Me.grdListLog.TabIndex = 3
            Me.grdListLog.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'TabControl1
            '
            Me.TabControl1.Controls.Add(Me.TabListDetailLog)
            Me.TabControl1.Controls.Add(Me.TabResponses)
            Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.TabControl1.Location = New System.Drawing.Point(0, 56)
            Me.TabControl1.Margin = New System.Windows.Forms.Padding(4)
            Me.TabControl1.Name = "TabControl1"
            Me.TabControl1.SelectedIndex = 0
            Me.TabControl1.Size = New System.Drawing.Size(1213, 878)
            Me.TabControl1.TabIndex = 9
            '
            'TabListDetailLog
            '
            Me.TabListDetailLog.Controls.Add(Me.Panel3)
            Me.TabListDetailLog.Controls.Add(Me.Panel1)
            Me.TabListDetailLog.Location = New System.Drawing.Point(4, 26)
            Me.TabListDetailLog.Margin = New System.Windows.Forms.Padding(4)
            Me.TabListDetailLog.Name = "TabListDetailLog"
            Me.TabListDetailLog.Padding = New System.Windows.Forms.Padding(4)
            Me.TabListDetailLog.Size = New System.Drawing.Size(1205, 848)
            Me.TabListDetailLog.TabIndex = 0
            Me.TabListDetailLog.Text = "Traza de Log de transacciones"
            Me.TabListDetailLog.UseVisualStyleBackColor = True
            '
            'Panel3
            '
            Me.Panel3.Controls.Add(Me.grdListLog)
            Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel3.Location = New System.Drawing.Point(4, 110)
            Me.Panel3.Margin = New System.Windows.Forms.Padding(4)
            Me.Panel3.Name = "Panel3"
            Me.Panel3.Size = New System.Drawing.Size(1197, 734)
            Me.Panel3.TabIndex = 14
            '
            'TabResponses
            '
            Me.TabResponses.Controls.Add(Me.Panel4)
            Me.TabResponses.Controls.Add(Me.Panel2)
            Me.TabResponses.Location = New System.Drawing.Point(4, 26)
            Me.TabResponses.Margin = New System.Windows.Forms.Padding(4)
            Me.TabResponses.Name = "TabResponses"
            Me.TabResponses.Padding = New System.Windows.Forms.Padding(4)
            Me.TabResponses.Size = New System.Drawing.Size(1205, 848)
            Me.TabResponses.TabIndex = 1
            Me.TabResponses.Text = "Respuestas Proveedores Facturación Electrónica"
            Me.TabResponses.UseVisualStyleBackColor = True
            '
            'Panel4
            '
            Me.Panel4.Controls.Add(Me.grdResponses)
            Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel4.Location = New System.Drawing.Point(4, 110)
            Me.Panel4.Margin = New System.Windows.Forms.Padding(4)
            Me.Panel4.Name = "Panel4"
            Me.Panel4.Size = New System.Drawing.Size(1197, 734)
            Me.Panel4.TabIndex = 15
            '
            'grdResponses
            '
            Me.grdResponses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
            Me.grdResponses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.grdResponses.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdResponses.Location = New System.Drawing.Point(0, 0)
            Me.grdResponses.Margin = New System.Windows.Forms.Padding(4)
            Me.grdResponses.Name = "grdResponses"
            Me.grdResponses.ReadOnly = True
            Me.grdResponses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.grdResponses.Size = New System.Drawing.Size(1197, 734)
            Me.grdResponses.TabIndex = 1
            '
            'Panel2
            '
            Me.Panel2.Controls.Add(Me.cboEstado)
            Me.Panel2.Controls.Add(Me.lblEstado)
            Me.Panel2.Controls.Add(Me.btnOk)
            Me.Panel2.Controls.Add(Me.dsResponseEnd)
            Me.Panel2.Controls.Add(Me.dsResponseInit)
            Me.Panel2.Controls.Add(Me.Label3)
            Me.Panel2.Controls.Add(Me.Label4)
            Me.Panel2.Controls.Add(Me.cboTiposComprobantes)
            Me.Panel2.Controls.Add(Me.lblTipo)
            Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
            Me.Panel2.Location = New System.Drawing.Point(4, 4)
            Me.Panel2.Margin = New System.Windows.Forms.Padding(4)
            Me.Panel2.Name = "Panel2"
            Me.Panel2.Size = New System.Drawing.Size(1197, 106)
            Me.Panel2.TabIndex = 13
            '
            'cboEstado
            '
            Me.cboEstado.FormattingEnabled = True
            Me.cboEstado.Location = New System.Drawing.Point(661, 16)
            Me.cboEstado.Margin = New System.Windows.Forms.Padding(4)
            Me.cboEstado.Name = "cboEstado"
            Me.cboEstado.Size = New System.Drawing.Size(312, 25)
            Me.cboEstado.TabIndex = 10
            '
            'lblEstado
            '
            Me.lblEstado.AutoSize = True
            Me.lblEstado.Location = New System.Drawing.Point(495, 16)
            Me.lblEstado.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblEstado.Name = "lblEstado"
            Me.lblEstado.Size = New System.Drawing.Size(164, 17)
            Me.lblEstado.TabIndex = 9
            Me.lblEstado.Text = "Estado del Comprobante"
            '
            'btnOk
            '
            Me.btnOk.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnOk.Location = New System.Drawing.Point(1086, 68)
            Me.btnOk.Margin = New System.Windows.Forms.Padding(4)
            Me.btnOk.Name = "btnOk"
            Me.btnOk.Size = New System.Drawing.Size(100, 30)
            Me.btnOk.TabIndex = 8
            Me.btnOk.Text = "Aceptar"
            Me.btnOk.UseVisualStyleBackColor = True
            '
            'dsResponseEnd
            '
            Me.dsResponseEnd.CustomFormat = "dd/MM/yyyy"
            Me.dsResponseEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dsResponseEnd.Location = New System.Drawing.Point(369, 56)
            Me.dsResponseEnd.Margin = New System.Windows.Forms.Padding(4)
            Me.dsResponseEnd.Name = "dsResponseEnd"
            Me.dsResponseEnd.Size = New System.Drawing.Size(116, 23)
            Me.dsResponseEnd.TabIndex = 7
            '
            'dsResponseInit
            '
            Me.dsResponseInit.CustomFormat = "dd/MM/yyyy"
            Me.dsResponseInit.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dsResponseInit.Location = New System.Drawing.Point(167, 56)
            Me.dsResponseInit.Margin = New System.Windows.Forms.Padding(4)
            Me.dsResponseInit.Name = "dsResponseInit"
            Me.dsResponseInit.Size = New System.Drawing.Size(116, 23)
            Me.dsResponseInit.TabIndex = 6
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(305, 59)
            Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(45, 17)
            Me.Label3.TabIndex = 5
            Me.Label3.Text = "Hasta"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(7, 59)
            Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(132, 17)
            Me.Label4.TabIndex = 4
            Me.Label4.Text = "Respuestas  Desde"
            '
            'cboTiposComprobantes
            '
            Me.cboTiposComprobantes.FormattingEnabled = True
            Me.cboTiposComprobantes.Location = New System.Drawing.Point(173, 16)
            Me.cboTiposComprobantes.Margin = New System.Windows.Forms.Padding(4)
            Me.cboTiposComprobantes.Name = "cboTiposComprobantes"
            Me.cboTiposComprobantes.Size = New System.Drawing.Size(312, 25)
            Me.cboTiposComprobantes.TabIndex = 1
            '
            'lblTipo
            '
            Me.lblTipo.AutoSize = True
            Me.lblTipo.Location = New System.Drawing.Point(7, 16)
            Me.lblTipo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblTipo.Name = "lblTipo"
            Me.lblTipo.Size = New System.Drawing.Size(145, 17)
            Me.lblTipo.TabIndex = 0
            Me.lblTipo.Text = "Tipo de Comprobante"
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListLog
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'frmSupplierLogWebService
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.TabControl1)
            Me.Name = "frmSupplierLogWebService"
            Me.Size = New System.Drawing.Size(1213, 934)
            Me.Controls.SetChildIndex(Me.TabControl1, 0)
            Me.Panel1.ResumeLayout(False)
            Me.Panel1.PerformLayout()
            CType(Me.grdListLog, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabControl1.ResumeLayout(False)
            Me.TabListDetailLog.ResumeLayout(False)
            Me.Panel3.ResumeLayout(False)
            Me.TabResponses.ResumeLayout(False)
            Me.Panel4.ResumeLayout(False)
            CType(Me.grdResponses, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel2.ResumeLayout(False)
            Me.Panel2.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

        Private Sub frmSupplierLogWebService_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            Me.TabListDetailLog.Enabled = True
            Dim logWS As clsLog = New clsLog()
            Dim dsReceiptsType As New DataSet
            Dim dsOriginsWS As New DataSet
            Dim dsEstados As New DataSet
            Try
                With logWS
                    .UdlFileName = gstrBackOfficeUDLName
                    dsOriginsWS = .ListOriginsEB()

                    cboOrigins.DataSource = dsOriginsWS.Tables(0)
                    cboOrigins.ValueMember = "ID"
                    cboOrigins.DisplayMember = "Name"



                    dsReceiptsType = .ListReceiptsType()
                    cboTiposComprobantes.DataSource = dsReceiptsType.Tables(0)
                    cboTiposComprobantes.ValueMember = "ID"
                    cboTiposComprobantes.DisplayMember = "TipoComprobante"


                    dsEstados = .ListStatesType()
                    cboEstado.DataSource = dsEstados.Tables(0)
                    cboEstado.ValueMember = "ID"
                    cboEstado.DisplayMember = "Estado"


                End With
            Catch ex As Exception

            End Try



            'grdResponses.DataSource=dt







        End Sub

        Private Sub ListGrilla()
            Dim logWS As clsLog = New clsLog()
            Dim dsLogWS As New DataSet
            Dim dsOriginsWS As New DataSet

            Try

                Dim intOrigin As Integer = Convert.ToInt32(cboOrigins.SelectedValue)
                Dim dsFechadesde As DateTime = dtpInitialDate.Value
                Dim dsFechaHasta As DateTime = dtpFinalDate.Value
                With logWS
                    .UdlFileName = gstrBackOfficeUDLName
                    dsLogWS = .ListLogSupplierEB(intOrigin, dsFechadesde, dsFechaHasta)



                    mintRowCount = dsLogWS.Tables(0).Rows.Count - 1

                    Me.grdListLog.DataSource = dsLogWS.Tables(0)

                    Me.grdListLog.TableStyles(0).MappingName = dsLogWS.Tables(0).TableName
                    Me.grdListLog.TableStyles(0).GridColumnStyles(0).MappingName = "Origen"
                    Me.grdListLog.TableStyles(0).GridColumnStyles(0).HeaderText = "Origen"

                    Me.grdListLog.TableStyles(0).GridColumnStyles(1).MappingName = "Fecha"
                    Me.grdListLog.TableStyles(0).GridColumnStyles(1).HeaderText = "Fecha"
                    Me.grdListLog.TableStyles(0).GridColumnStyles(1).Width = 200

                    Me.grdListLog.TableStyles(0).GridColumnStyles(2).MappingName = "Estado"
                    Me.grdListLog.TableStyles(0).GridColumnStyles(2).HeaderText = "Estado"
                    Me.grdListLog.TableStyles(0).GridColumnStyles(2).Width = 200




                    Me.grdListLog.TableStyles(0).GridColumnStyles(5).MappingName = "Identification"
                    Me.grdListLog.TableStyles(0).GridColumnStyles(5).HeaderText = "Comprobante"
                    Me.grdListLog.TableStyles(0).GridColumnStyles(5).Width = 200

                    CType(Me.grdListLog.TableStyles(0).GridColumnStyles(1), DataGridTextBoxColumn).Format = "MM/dd/yyyy HH:mm:ss"








                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        End Sub
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListLog)

                Case 1 'Anterior
                    Call gPrevItem(Me.grdListLog)

                Case 2 'Siguiente
                    Call gNextItem(Me.grdListLog, mintRowCount)

                Case 3 'Ultimo
                    Call gLastItem(Me.grdListLog, mintRowCount)

                Case 4 'Buscar
                    'Call Search()
                Case 5 'Nuevo

                Case 6 'Editar


                Case 7 'Grabar

                Case 8 'DesHacer


                Case 10 'Exit
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Friend WithEvents Panel1 As Panel
        Friend WithEvents cboOrigins As ComboBox
        Friend WithEvents lblOrigen As Label
        Friend WithEvents btnAceptar As Button
        Friend WithEvents dtpFinalDate As DateTimePicker
        Friend WithEvents dtpInitialDate As DateTimePicker
        Friend WithEvents Label2 As Label
        Friend WithEvents Label1 As Label
        Friend WithEvents grdListLog As DataGrid
        Friend WithEvents TabControl1 As TabControl
        Friend WithEvents TabListDetailLog As TabPage
        Friend WithEvents TabResponses As TabPage

        Private Sub btnAceptar_Click(sender As Object, e As EventArgs) Handles btnAceptar.Click
            ListGrilla()
        End Sub

        Friend WithEvents Panel3 As Panel
        Friend WithEvents Panel4 As Panel
        Friend WithEvents Panel2 As Panel
        Friend WithEvents btnOk As Button
        Friend WithEvents DateTimePicker1 As DateTimePicker
        Friend WithEvents DateTimePicker2 As DateTimePicker
        Friend WithEvents Label3 As Label
        Friend WithEvents Label4 As Label
        Friend WithEvents cboTiposComprobantes As ComboBox
        Friend WithEvents lblTipo As Label
        Friend WithEvents cboEstado As ComboBox
        Friend WithEvents lblEstado As Label

        Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            Dim logWS As clsLog = New clsLog()
            Dim dsResponsesWS As New DataSet
            Dim intTipo As Integer = Convert.ToInt32(cboTiposComprobantes.SelectedValue)
            Dim intEstado As Integer = Convert.ToInt32(cboEstado.SelectedValue)
            Dim dtefechadesde As DateTime = dsResponseInit.Value
            Dim dtefechahasta As DateTime = dsResponseEnd.Value
            Try
                With logWS
                    .UdlFileName = gstrBackOfficeUDLName
                    dsResponsesWS = .ListResponsesWS(intTipo, intEstado, dtefechadesde, dtefechahasta)

                    Me.grdResponses.DataSource = dsResponsesWS.Tables(0)
                    Me.grdResponses.Columns(0).HeaderText = "Tipo Comprobante"
                    Me.grdResponses.Columns(1).HeaderText = "Numero de Comprobante"
                    Me.grdResponses.Columns(2).HeaderText = "Nombre del Cliente"
                    Me.grdResponses.Columns(3).HeaderText = "Estado"
                    Me.grdResponses.Columns(4).HeaderText = "Mensaje"







                End With
            Catch ex As Exception

            End Try



        End Sub

        Friend WithEvents dsResponseEnd As DateTimePicker
        Friend WithEvents dsResponseInit As DateTimePicker
        Friend WithEvents grdResponses As DataGridView
        Friend WithEvents DataGridTableStyle1 As DataGridTableStyle
    End Class
End Namespace