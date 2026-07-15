Namespace Billing_IO
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class frmChangeCorporatecustomer
        Inherits IntegraMenuUserC.ucIntegraBase

        'Form overrides dispose to clean up the component list.
        <System.Diagnostics.DebuggerNonUserCode()> _
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then
                    components.Dispose()
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> _
        Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChangeCorporatecustomer))
            Me.GrBoxItems = New System.Windows.Forms.GroupBox()
            Me.dtgItems = New System.Windows.Forms.DataGrid()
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
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.GrBoxInvoice = New System.Windows.Forms.GroupBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.CmbBoxBranches = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.BttnSearch = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.TxtInvoiceNumber = New System.Windows.Forms.TextBox()
            Me.GrBoxInvoiceData = New System.Windows.Forms.GroupBox()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.cboDestino = New System.Windows.Forms.ComboBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.cboTipoViaje = New System.Windows.Forms.ComboBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtOrden = New System.Windows.Forms.TextBox()
            Me.GrBoxChangeItems = New System.Windows.Forms.GroupBox()
            Me.GroupBox7 = New System.Windows.Forms.GroupBox()
            Me.txtConvenio = New System.Windows.Forms.TextBox()
            Me.chkConvenio = New System.Windows.Forms.CheckBox()
            Me.GroupBox6 = New System.Windows.Forms.GroupBox()
            Me.chkIdEmpleado = New System.Windows.Forms.CheckBox()
            Me.cboIdEmpleado = New System.Windows.Forms.ComboBox()
            Me.GroupBox5 = New System.Windows.Forms.GroupBox()
            Me.chkRazonesViaje = New System.Windows.Forms.CheckBox()
            Me.cboRazonesViaje = New System.Windows.Forms.ComboBox()
            Me.GroupBox4 = New System.Windows.Forms.GroupBox()
            Me.chkCCost = New System.Windows.Forms.CheckBox()
            Me.cboCCost = New System.Windows.Forms.ComboBox()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.btnCancelar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.CachedrptUniviajes1 = New BackOffice.CachedrptUniviajes()
            Me.GrBoxItems.SuspendLayout()
            CType(Me.dtgItems, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GrBoxInvoice.SuspendLayout()
            Me.GrBoxInvoiceData.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.GrBoxChangeItems.SuspendLayout()
            Me.GroupBox7.SuspendLayout()
            Me.GroupBox6.SuspendLayout()
            Me.GroupBox5.SuspendLayout()
            Me.GroupBox4.SuspendLayout()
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
            'GrBoxItems
            '
            Me.GrBoxItems.Controls.Add(Me.dtgItems)
            Me.GrBoxItems.Location = New System.Drawing.Point(3, 193)
            Me.GrBoxItems.Name = "GrBoxItems"
            Me.GrBoxItems.Size = New System.Drawing.Size(517, 149)
            Me.GrBoxItems.TabIndex = 3
            Me.GrBoxItems.TabStop = False
            '
            'dtgItems
            '
            Me.dtgItems.DataMember = ""
            Me.dtgItems.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgItems.Location = New System.Drawing.Point(8, 14)
            Me.dtgItems.Name = "dtgItems"
            Me.dtgItems.ReadOnly = True
            Me.dtgItems.Size = New System.Drawing.Size(496, 128)
            Me.dtgItems.TabIndex = 0
            Me.dtgItems.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtgItems
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn16})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Fecha Factura"
            Me.DataGridTextBoxColumn1.ReadOnly = True
            Me.DataGridTextBoxColumn1.Width = 85
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Tipo de Viaje"
            Me.DataGridTextBoxColumn2.ReadOnly = True
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Destino"
            Me.DataGridTextBoxColumn3.ReadOnly = True
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Nro. Documento"
            Me.DataGridTextBoxColumn4.ReadOnly = True
            Me.DataGridTextBoxColumn4.Width = 90
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Centro Costo"
            Me.DataGridTextBoxColumn5.ReadOnly = True
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Id Empleado"
            Me.DataGridTextBoxColumn6.ReadOnly = True
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Razones de Viaje"
            Me.DataGridTextBoxColumn7.ReadOnly = True
            Me.DataGridTextBoxColumn7.Width = 120
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Orden de Servicio"
            Me.DataGridTextBoxColumn8.ReadOnly = True
            Me.DataGridTextBoxColumn8.Width = 110
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Convenio"
            Me.DataGridTextBoxColumn9.ReadOnly = True
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "FileDetailId"
            Me.DataGridTextBoxColumn10.ReadOnly = True
            Me.DataGridTextBoxColumn10.Width = 0
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "ProductId"
            Me.DataGridTextBoxColumn11.ReadOnly = True
            Me.DataGridTextBoxColumn11.Width = 0
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "InvoiceId"
            Me.DataGridTextBoxColumn12.ReadOnly = True
            Me.DataGridTextBoxColumn12.Width = 0
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "FileId"
            Me.DataGridTextBoxColumn13.ReadOnly = True
            Me.DataGridTextBoxColumn13.Width = 0
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "CCostCenterId"
            Me.DataGridTextBoxColumn14.ReadOnly = True
            Me.DataGridTextBoxColumn14.Width = 0
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "CEmyId"
            Me.DataGridTextBoxColumn15.ReadOnly = True
            Me.DataGridTextBoxColumn15.Width = 0
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = ""
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "CReasonCodeId"
            Me.DataGridTextBoxColumn16.ReadOnly = True
            Me.DataGridTextBoxColumn16.Width = 0
            '
            'GrBoxInvoice
            '
            Me.GrBoxInvoice.Controls.Add(Me.Label2)
            Me.GrBoxInvoice.Controls.Add(Me.CmbBoxBranches)
            Me.GrBoxInvoice.Controls.Add(Me.Label1)
            Me.GrBoxInvoice.Controls.Add(Me.BttnSearch)
            Me.GrBoxInvoice.Controls.Add(Me.TxtInvoiceNumber)
            Me.GrBoxInvoice.Location = New System.Drawing.Point(3, 57)
            Me.GrBoxInvoice.Name = "GrBoxInvoice"
            Me.GrBoxInvoice.Size = New System.Drawing.Size(517, 56)
            Me.GrBoxInvoice.TabIndex = 2
            Me.GrBoxInvoice.TabStop = False
            Me.GrBoxInvoice.Text = "Seleccionar Factura :"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(195, 24)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(56, 16)
            Me.Label2.TabIndex = 4
            Me.Label2.Text = "Sucursal :"
            '
            'CmbBoxBranches
            '
            Me.CmbBoxBranches.Location = New System.Drawing.Point(251, 23)
            Me.CmbBoxBranches.Name = "CmbBoxBranches"
            Me.CmbBoxBranches.Size = New System.Drawing.Size(167, 21)
            Me.CmbBoxBranches.TabIndex = 3
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(7, 24)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(69, 23)
            Me.Label1.TabIndex = 2
            Me.Label1.Text = "No. Factura :"
            '
            'BttnSearch
            '
            Me.BttnSearch.Location = New System.Drawing.Point(432, 22)
            Me.BttnSearch.Name = "BttnSearch"
            Me.BttnSearch.Size = New System.Drawing.Size(72, 23)
            Me.BttnSearch.TabIndex = 1
            Me.BttnSearch.Text = "Buscar"
            '
            'TxtInvoiceNumber
            '
            Me.TxtInvoiceNumber.Location = New System.Drawing.Point(77, 23)
            Me.TxtInvoiceNumber.Name = "TxtInvoiceNumber"
            Me.TxtInvoiceNumber.Size = New System.Drawing.Size(100, 20)
            Me.TxtInvoiceNumber.TabIndex = 0
            '
            'GrBoxInvoiceData
            '
            Me.GrBoxInvoiceData.Controls.Add(Me.GroupBox3)
            Me.GrBoxInvoiceData.Controls.Add(Me.GroupBox2)
            Me.GrBoxInvoiceData.Controls.Add(Me.GroupBox1)
            Me.GrBoxInvoiceData.Location = New System.Drawing.Point(3, 116)
            Me.GrBoxInvoiceData.Name = "GrBoxInvoiceData"
            Me.GrBoxInvoiceData.Size = New System.Drawing.Size(517, 77)
            Me.GrBoxInvoiceData.TabIndex = 4
            Me.GrBoxInvoiceData.TabStop = False
            Me.GrBoxInvoiceData.Text = "Datos de la factura a cambiar"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.cboDestino)
            Me.GroupBox3.Location = New System.Drawing.Point(325, 19)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(178, 46)
            Me.GroupBox3.TabIndex = 18
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Destino"
            '
            'cboDestino
            '
            Me.cboDestino.Location = New System.Drawing.Point(9, 17)
            Me.cboDestino.Name = "cboDestino"
            Me.cboDestino.Size = New System.Drawing.Size(159, 21)
            Me.cboDestino.TabIndex = 15
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.cboTipoViaje)
            Me.GroupBox2.Location = New System.Drawing.Point(140, 19)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(177, 46)
            Me.GroupBox2.TabIndex = 17
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Tipo de viaje"
            '
            'cboTipoViaje
            '
            Me.cboTipoViaje.Location = New System.Drawing.Point(9, 17)
            Me.cboTipoViaje.Name = "cboTipoViaje"
            Me.cboTipoViaje.Size = New System.Drawing.Size(159, 21)
            Me.cboTipoViaje.TabIndex = 15
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtOrden)
            Me.GroupBox1.Enabled = False
            Me.GroupBox1.Location = New System.Drawing.Point(9, 19)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(123, 46)
            Me.GroupBox1.TabIndex = 16
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Orden de servicio"
            '
            'txtOrden
            '
            Me.txtOrden.Location = New System.Drawing.Point(8, 17)
            Me.txtOrden.MaxLength = 20
            Me.txtOrden.Name = "txtOrden"
            Me.txtOrden.Size = New System.Drawing.Size(106, 20)
            Me.txtOrden.TabIndex = 0
            '
            'GrBoxChangeItems
            '
            Me.GrBoxChangeItems.Controls.Add(Me.GroupBox7)
            Me.GrBoxChangeItems.Controls.Add(Me.GroupBox6)
            Me.GrBoxChangeItems.Controls.Add(Me.GroupBox5)
            Me.GrBoxChangeItems.Controls.Add(Me.GroupBox4)
            Me.GrBoxChangeItems.Location = New System.Drawing.Point(3, 345)
            Me.GrBoxChangeItems.Name = "GrBoxChangeItems"
            Me.GrBoxChangeItems.Size = New System.Drawing.Size(517, 145)
            Me.GrBoxChangeItems.TabIndex = 5
            Me.GrBoxChangeItems.TabStop = False
            Me.GrBoxChangeItems.Text = "Datos de los items a cambiar"
            '
            'GroupBox7
            '
            Me.GroupBox7.Controls.Add(Me.txtConvenio)
            Me.GroupBox7.Controls.Add(Me.chkConvenio)
            Me.GroupBox7.Enabled = False
            Me.GroupBox7.Location = New System.Drawing.Point(269, 81)
            Me.GroupBox7.Name = "GroupBox7"
            Me.GroupBox7.Size = New System.Drawing.Size(233, 56)
            Me.GroupBox7.TabIndex = 19
            Me.GroupBox7.TabStop = False
            Me.GroupBox7.Text = "Cambiar Convenio por"
            '
            'txtConvenio
            '
            Me.txtConvenio.Enabled = False
            Me.txtConvenio.Location = New System.Drawing.Point(64, 23)
            Me.txtConvenio.MaxLength = 15
            Me.txtConvenio.Name = "txtConvenio"
            Me.txtConvenio.Size = New System.Drawing.Size(129, 20)
            Me.txtConvenio.TabIndex = 17
            '
            'chkConvenio
            '
            Me.chkConvenio.Location = New System.Drawing.Point(42, 21)
            Me.chkConvenio.Name = "chkConvenio"
            Me.chkConvenio.Size = New System.Drawing.Size(16, 24)
            Me.chkConvenio.TabIndex = 16
            '
            'GroupBox6
            '
            Me.GroupBox6.Controls.Add(Me.chkIdEmpleado)
            Me.GroupBox6.Controls.Add(Me.cboIdEmpleado)
            Me.GroupBox6.Enabled = False
            Me.GroupBox6.Location = New System.Drawing.Point(269, 20)
            Me.GroupBox6.Name = "GroupBox6"
            Me.GroupBox6.Size = New System.Drawing.Size(233, 56)
            Me.GroupBox6.TabIndex = 18
            Me.GroupBox6.TabStop = False
            Me.GroupBox6.Text = "Cambiar Id Empleado por"
            '
            'chkIdEmpleado
            '
            Me.chkIdEmpleado.Location = New System.Drawing.Point(42, 21)
            Me.chkIdEmpleado.Name = "chkIdEmpleado"
            Me.chkIdEmpleado.Size = New System.Drawing.Size(16, 24)
            Me.chkIdEmpleado.TabIndex = 16
            '
            'cboIdEmpleado
            '
            Me.cboIdEmpleado.Enabled = False
            Me.cboIdEmpleado.Location = New System.Drawing.Point(64, 23)
            Me.cboIdEmpleado.Name = "cboIdEmpleado"
            Me.cboIdEmpleado.Size = New System.Drawing.Size(130, 21)
            Me.cboIdEmpleado.TabIndex = 15
            '
            'GroupBox5
            '
            Me.GroupBox5.Controls.Add(Me.chkRazonesViaje)
            Me.GroupBox5.Controls.Add(Me.cboRazonesViaje)
            Me.GroupBox5.Enabled = False
            Me.GroupBox5.Location = New System.Drawing.Point(15, 81)
            Me.GroupBox5.Name = "GroupBox5"
            Me.GroupBox5.Size = New System.Drawing.Size(235, 56)
            Me.GroupBox5.TabIndex = 17
            Me.GroupBox5.TabStop = False
            Me.GroupBox5.Text = "Cambiar Razones de viaje por"
            '
            'chkRazonesViaje
            '
            Me.chkRazonesViaje.Location = New System.Drawing.Point(29, 21)
            Me.chkRazonesViaje.Name = "chkRazonesViaje"
            Me.chkRazonesViaje.Size = New System.Drawing.Size(16, 24)
            Me.chkRazonesViaje.TabIndex = 16
            '
            'cboRazonesViaje
            '
            Me.cboRazonesViaje.Enabled = False
            Me.cboRazonesViaje.Location = New System.Drawing.Point(55, 23)
            Me.cboRazonesViaje.Name = "cboRazonesViaje"
            Me.cboRazonesViaje.Size = New System.Drawing.Size(146, 21)
            Me.cboRazonesViaje.TabIndex = 15
            '
            'GroupBox4
            '
            Me.GroupBox4.Controls.Add(Me.chkCCost)
            Me.GroupBox4.Controls.Add(Me.cboCCost)
            Me.GroupBox4.Enabled = False
            Me.GroupBox4.Location = New System.Drawing.Point(15, 19)
            Me.GroupBox4.Name = "GroupBox4"
            Me.GroupBox4.Size = New System.Drawing.Size(235, 56)
            Me.GroupBox4.TabIndex = 16
            Me.GroupBox4.TabStop = False
            Me.GroupBox4.Text = "Cambiar Centro de costo por"
            '
            'chkCCost
            '
            Me.chkCCost.Location = New System.Drawing.Point(29, 21)
            Me.chkCCost.Name = "chkCCost"
            Me.chkCCost.Size = New System.Drawing.Size(16, 24)
            Me.chkCCost.TabIndex = 16
            '
            'cboCCost
            '
            Me.cboCCost.Enabled = False
            Me.cboCCost.Location = New System.Drawing.Point(55, 23)
            Me.cboCCost.Name = "cboCCost"
            Me.cboCCost.Size = New System.Drawing.Size(146, 21)
            Me.cboCCost.TabIndex = 15
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(354, 496)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(75, 23)
            Me.btnAceptar.TabIndex = 6
            Me.btnAceptar.Text = "Aceptar"
            Me.btnAceptar.UseVisualStyleBackColor = True
            '
            'btnCancelar
            '
            Me.btnCancelar.Location = New System.Drawing.Point(435, 496)
            Me.btnCancelar.Name = "btnCancelar"
            Me.btnCancelar.Size = New System.Drawing.Size(75, 23)
            Me.btnCancelar.TabIndex = 7
            Me.btnCancelar.Text = "Cancelar"
            Me.btnCancelar.UseVisualStyleBackColor = True
            '
            'frmChangeCorporatecustomer
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.btnCancelar)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.GrBoxChangeItems)
            Me.Controls.Add(Me.GrBoxInvoiceData)
            Me.Controls.Add(Me.GrBoxItems)
            Me.Controls.Add(Me.GrBoxInvoice)
            Me.Name = "frmChangeCorporatecustomer"
            Me.Size = New System.Drawing.Size(524, 528)
            Me.Controls.SetChildIndex(Me.GrBoxInvoice, 0)
            Me.Controls.SetChildIndex(Me.GrBoxItems, 0)
            Me.Controls.SetChildIndex(Me.GrBoxInvoiceData, 0)
            Me.Controls.SetChildIndex(Me.GrBoxChangeItems, 0)
            Me.Controls.SetChildIndex(Me.btnAceptar, 0)
            Me.Controls.SetChildIndex(Me.btnCancelar, 0)
            Me.GrBoxItems.ResumeLayout(False)
            CType(Me.dtgItems, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GrBoxInvoice.ResumeLayout(False)
            Me.GrBoxInvoice.PerformLayout()
            Me.GrBoxInvoiceData.ResumeLayout(False)
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GrBoxChangeItems.ResumeLayout(False)
            Me.GroupBox7.ResumeLayout(False)
            Me.GroupBox7.PerformLayout()
            Me.GroupBox6.ResumeLayout(False)
            Me.GroupBox5.ResumeLayout(False)
            Me.GroupBox4.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents GrBoxItems As System.Windows.Forms.GroupBox
        Friend WithEvents dtgItems As System.Windows.Forms.DataGrid
        Friend WithEvents GrBoxInvoice As System.Windows.Forms.GroupBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents CmbBoxBranches As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents BttnSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents TxtInvoiceNumber As System.Windows.Forms.TextBox
        Friend WithEvents GrBoxInvoiceData As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents cboDestino As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cboTipoViaje As System.Windows.Forms.ComboBox
        Friend WithEvents txtOrden As System.Windows.Forms.TextBox
        Friend WithEvents GrBoxChangeItems As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents chkCCost As System.Windows.Forms.CheckBox
        Friend WithEvents cboCCost As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
        Friend WithEvents chkRazonesViaje As System.Windows.Forms.CheckBox
        Friend WithEvents cboRazonesViaje As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
        Friend WithEvents chkConvenio As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
        Friend WithEvents chkIdEmpleado As System.Windows.Forms.CheckBox
        Friend WithEvents cboIdEmpleado As System.Windows.Forms.ComboBox
        Friend WithEvents txtConvenio As System.Windows.Forms.TextBox
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancelar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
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
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents CachedrptUniviajes1 As BackOffice.CachedrptUniviajes
    End Class

End Namespace
