<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmInvoiceData
    Inherits IntegraMenuUserC.IntegraForm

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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtObservations = New System.Windows.Forms.TextBox()
        Me.lblObservations = New IntegraMenuUserC.uscLabel()
        Me.lblSalesType = New IntegraMenuUserC.uscLabel()
        Me.cboSalesType = New System.Windows.Forms.ComboBox()
        Me.cbodestination = New System.Windows.Forms.ComboBox()
        Me.lblDestination = New IntegraMenuUserC.uscLabel()
        Me.cboTiqueteador = New System.Windows.Forms.ComboBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.Label7 = New IntegraMenuUserC.uscLabel()
        Me.txtServiceOrder = New System.Windows.Forms.TextBox()
        Me.lblinvoicedate = New IntegraMenuUserC.uscLabel()
        Me.lblInvoiceExpiration = New IntegraMenuUserC.uscLabel()
        Me.dtpInvoiceExpiration = New System.Windows.Forms.DateTimePicker()
        Me.dtpInvoiceDate = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.cboVendedor = New System.Windows.Forms.ComboBox()
        'Me.chkResumen = New System.Windows.Forms.CheckBox()
        Me.cmdBill = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdCancelar = New IntegraMenuUserC.uscIntegraBoton()
        Me.cboUNegocio = New System.Windows.Forms.ComboBox()
        Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.UscLabel1)
        Me.GroupBox1.Controls.Add(Me.cboUNegocio)
        Me.GroupBox1.Controls.Add(Me.txtObservations)
        Me.GroupBox1.Controls.Add(Me.lblObservations)
        Me.GroupBox1.Controls.Add(Me.lblSalesType)
        Me.GroupBox1.Controls.Add(Me.cboSalesType)
        Me.GroupBox1.Controls.Add(Me.cbodestination)
        Me.GroupBox1.Controls.Add(Me.lblDestination)
        Me.GroupBox1.Controls.Add(Me.cboTiqueteador)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.txtServiceOrder)
        Me.GroupBox1.Controls.Add(Me.lblinvoicedate)
        Me.GroupBox1.Controls.Add(Me.lblInvoiceExpiration)
        Me.GroupBox1.Controls.Add(Me.dtpInvoiceExpiration)
        Me.GroupBox1.Controls.Add(Me.dtpInvoiceDate)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.cboVendedor)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 2)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBox1.Size = New System.Drawing.Size(992, 202)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Datos de Factura"
        '
        'txtObservations
        '
        Me.txtObservations.Location = New System.Drawing.Point(613, 111)
        Me.txtObservations.Margin = New System.Windows.Forms.Padding(4)
        Me.txtObservations.Multiline = True
        Me.txtObservations.Name = "txtObservations"
        Me.txtObservations.Size = New System.Drawing.Size(363, 29)
        Me.txtObservations.TabIndex = 68
        '
        'lblObservations
        '
        Me.lblObservations.AutoSize = True
        Me.lblObservations.Location = New System.Drawing.Point(617, 91)
        Me.lblObservations.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblObservations.Name = "lblObservations"
        Me.lblObservations.Size = New System.Drawing.Size(107, 17)
        Me.lblObservations.TabIndex = 69
        Me.lblObservations.Text = "Observaciones:"
        '
        'lblSalesType
        '
        Me.lblSalesType.AutoSize = True
        Me.lblSalesType.Location = New System.Drawing.Point(349, 91)
        Me.lblSalesType.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblSalesType.Name = "lblSalesType"
        Me.lblSalesType.Size = New System.Drawing.Size(75, 17)
        Me.lblSalesType.TabIndex = 67
        Me.lblSalesType.Text = "Tipo Viaje:"
        '
        'cboSalesType
        '
        Me.cboSalesType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSalesType.DropDownWidth = 300
        Me.cboSalesType.Location = New System.Drawing.Point(351, 113)
        Me.cboSalesType.Margin = New System.Windows.Forms.Padding(4)
        Me.cboSalesType.Name = "cboSalesType"
        Me.cboSalesType.Size = New System.Drawing.Size(248, 24)
        Me.cboSalesType.TabIndex = 65
        '
        'cbodestination
        '
        Me.cbodestination.DropDownWidth = 300
        Me.cbodestination.Location = New System.Drawing.Point(19, 114)
        Me.cbodestination.Margin = New System.Windows.Forms.Padding(4)
        Me.cbodestination.Name = "cbodestination"
        Me.cbodestination.Size = New System.Drawing.Size(308, 24)
        Me.cbodestination.TabIndex = 64
        '
        'lblDestination
        '
        Me.lblDestination.AutoSize = True
        Me.lblDestination.Location = New System.Drawing.Point(21, 94)
        Me.lblDestination.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblDestination.Name = "lblDestination"
        Me.lblDestination.Size = New System.Drawing.Size(60, 17)
        Me.lblDestination.TabIndex = 66
        Me.lblDestination.Text = "Destino:"
        '
        'cboTiqueteador
        '
        Me.cboTiqueteador.DropDownWidth = 300
        Me.cboTiqueteador.Location = New System.Drawing.Point(613, 48)
        Me.cboTiqueteador.Margin = New System.Windows.Forms.Padding(4)
        Me.cboTiqueteador.Name = "cboTiqueteador"
        Me.cboTiqueteador.Size = New System.Drawing.Size(228, 24)
        Me.cboTiqueteador.TabIndex = 62
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(609, 28)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(89, 17)
        Me.Label5.TabIndex = 63
        Me.Label5.Text = "Tiqueteador:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(856, 28)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(126, 17)
        Me.Label7.TabIndex = 61
        Me.Label7.Text = "Orden de Servicio:"
        '
        'txtServiceOrder
        '
        Me.txtServiceOrder.Enabled = False
        Me.txtServiceOrder.Location = New System.Drawing.Point(860, 48)
        Me.txtServiceOrder.Margin = New System.Windows.Forms.Padding(4)
        Me.txtServiceOrder.Name = "txtServiceOrder"
        Me.txtServiceOrder.Size = New System.Drawing.Size(116, 22)
        Me.txtServiceOrder.TabIndex = 60
        '
        'lblinvoicedate
        '
        Me.lblinvoicedate.AutoSize = True
        Me.lblinvoicedate.Location = New System.Drawing.Point(19, 28)
        Me.lblinvoicedate.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblinvoicedate.Name = "lblinvoicedate"
        Me.lblinvoicedate.Size = New System.Drawing.Size(103, 17)
        Me.lblinvoicedate.TabIndex = 57
        Me.lblinvoicedate.Text = "Fecha Factura:"
        '
        'lblInvoiceExpiration
        '
        Me.lblInvoiceExpiration.AutoSize = True
        Me.lblInvoiceExpiration.Location = New System.Drawing.Point(189, 28)
        Me.lblInvoiceExpiration.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblInvoiceExpiration.Name = "lblInvoiceExpiration"
        Me.lblInvoiceExpiration.Size = New System.Drawing.Size(132, 17)
        Me.lblInvoiceExpiration.TabIndex = 58
        Me.lblInvoiceExpiration.Text = "Fecha Vencimiento:"
        '
        'dtpInvoiceExpiration
        '
        Me.dtpInvoiceExpiration.CustomFormat = "dd/MM/yyyy"
        Me.dtpInvoiceExpiration.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInvoiceExpiration.Location = New System.Drawing.Point(189, 48)
        Me.dtpInvoiceExpiration.Margin = New System.Windows.Forms.Padding(4)
        Me.dtpInvoiceExpiration.Name = "dtpInvoiceExpiration"
        Me.dtpInvoiceExpiration.Size = New System.Drawing.Size(137, 22)
        Me.dtpInvoiceExpiration.TabIndex = 55
        '
        'dtpInvoiceDate
        '
        Me.dtpInvoiceDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInvoiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInvoiceDate.Location = New System.Drawing.Point(19, 48)
        Me.dtpInvoiceDate.Margin = New System.Windows.Forms.Padding(4)
        Me.dtpInvoiceDate.Name = "dtpInvoiceDate"
        Me.dtpInvoiceDate.Size = New System.Drawing.Size(148, 22)
        Me.dtpInvoiceDate.TabIndex = 54
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(349, 28)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(74, 17)
        Me.Label6.TabIndex = 59
        Me.Label6.Text = "Vendedor:"
        '
        'cboVendedor
        '
        Me.cboVendedor.DropDownWidth = 300
        Me.cboVendedor.Location = New System.Drawing.Point(351, 48)
        Me.cboVendedor.Margin = New System.Windows.Forms.Padding(4)
        Me.cboVendedor.Name = "cboVendedor"
        Me.cboVendedor.Size = New System.Drawing.Size(249, 24)
        Me.cboVendedor.TabIndex = 56
        '
        'chkResumen
        '
        'Me.chkResumen.Location = New System.Drawing.Point(580, 229)
        'Me.chkResumen.Margin = New System.Windows.Forms.Padding(4)
        'Me.chkResumen.Name = "chkResumen"
        'Me.chkResumen.Size = New System.Drawing.Size(155, 20)
        'Me.chkResumen.TabIndex = 70
        'Me.chkResumen.Text = "Factura Resumida"
        '
        'cmdBill
        '
        Me.cmdBill.Location = New System.Drawing.Point(780, 223)
        Me.cmdBill.Margin = New System.Windows.Forms.Padding(4)
        Me.cmdBill.Name = "cmdBill"
        Me.cmdBill.Size = New System.Drawing.Size(96, 30)
        Me.cmdBill.TabIndex = 71
        Me.cmdBill.Text = "Facturar"
        '
        'cmdCancelar
        '
        Me.cmdCancelar.Location = New System.Drawing.Point(884, 223)
        Me.cmdCancelar.Margin = New System.Windows.Forms.Padding(4)
        Me.cmdCancelar.Name = "cmdCancelar"
        Me.cmdCancelar.Size = New System.Drawing.Size(96, 30)
        Me.cmdCancelar.TabIndex = 72
        Me.cmdCancelar.Text = "Cancelar"
        '
        'cboUNegocio
        '
        Me.cboUNegocio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboUNegocio.Location = New System.Drawing.Point(19, 169)
        Me.cboUNegocio.Margin = New System.Windows.Forms.Padding(5)
        Me.cboUNegocio.Name = "cboUNegocio"
        Me.cboUNegocio.Size = New System.Drawing.Size(260, 24)
        Me.cboUNegocio.TabIndex = 70
        '
        'UscLabel1
        '
        Me.UscLabel1.AutoSize = True
        Me.UscLabel1.Location = New System.Drawing.Point(16, 147)
        Me.UscLabel1.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.UscLabel1.Name = "UscLabel1"
        Me.UscLabel1.Size = New System.Drawing.Size(133, 17)
        Me.UscLabel1.TabIndex = 71
        Me.UscLabel1.Text = "Unidad de Negocio:"
        '
        'frmInvoiceData
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(999, 271)
        Me.ControlBox = False
        'Me.Controls.Add(Me.chkResumen)
        Me.Controls.Add(Me.cmdCancelar)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cmdBill)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(5)
        Me.Name = "frmInvoiceData"
        Me.ShowInTaskbar = False
        Me.Text = "Facturar Remisiones - Datos de la Factura"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

	End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtServiceOrder As System.Windows.Forms.TextBox
    Friend WithEvents dtpInvoiceExpiration As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpInvoiceDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents cboVendedor As System.Windows.Forms.ComboBox
    Friend WithEvents cboTiqueteador As System.Windows.Forms.ComboBox
    Friend WithEvents cboSalesType As System.Windows.Forms.ComboBox
    Friend WithEvents cbodestination As System.Windows.Forms.ComboBox
    Friend WithEvents txtObservations As System.Windows.Forms.TextBox
    Friend WithEvents cmdBill As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents cmdCancelar As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents cboUNegocio As Windows.Forms.ComboBox
    Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
    Friend WithEvents lblinvoicedate As IntegraMenuUserC.uscLabel
    Friend WithEvents lblInvoiceExpiration As IntegraMenuUserC.uscLabel
    Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
    Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
    Friend WithEvents lblSalesType As IntegraMenuUserC.uscLabel
    Friend WithEvents lblDestination As IntegraMenuUserC.uscLabel
    Friend WithEvents lblObservations As IntegraMenuUserC.uscLabel
    Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
End Class
