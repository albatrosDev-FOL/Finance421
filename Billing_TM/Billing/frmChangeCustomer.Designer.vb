Namespace Billing_IO
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class frmChangeCustomer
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
            Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Me.grdListIssues = New System.Windows.Forms.DataGridView()
            Me.btnTerminar = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnCargar = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblExpedienteNo = New IntegraMenuUserC.uscLabel()
            Me.txtExpedienteNo = New System.Windows.Forms.TextBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.lblCliente = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.pnlChangesControl = New System.Windows.Forms.Panel()
            CType(Me.grdListIssues, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'grdListIssues
            '
            DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
            DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
            DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
            Me.grdListIssues.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
            Me.grdListIssues.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
            DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
            DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
            Me.grdListIssues.DefaultCellStyle = DataGridViewCellStyle2
            Me.grdListIssues.Location = New System.Drawing.Point(12, 88)
            Me.grdListIssues.Name = "grdListIssues"
            DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
            DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
            DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
            Me.grdListIssues.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
            Me.grdListIssues.Size = New System.Drawing.Size(905, 197)
            Me.grdListIssues.TabIndex = 29
            '
            'btnTerminar
            '
            Me.btnTerminar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnTerminar.Location = New System.Drawing.Point(826, 18)
            Me.btnTerminar.Name = "btnTerminar"
            Me.btnTerminar.Size = New System.Drawing.Size(73, 26)
            Me.btnTerminar.TabIndex = 29
            Me.btnTerminar.Text = "Terminar"
            Me.btnTerminar.UseVisualStyleBackColor = True
            '
            'btnCargar
            '
            Me.btnCargar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCargar.Location = New System.Drawing.Point(700, 18)
            Me.btnCargar.Name = "btnCargar"
            Me.btnCargar.Size = New System.Drawing.Size(120, 26)
            Me.btnCargar.TabIndex = 30
            Me.btnCargar.Text = "Cargar Expedientes"
            Me.btnCargar.UseVisualStyleBackColor = True
            '
            'lblExpedienteNo
            '
            Me.lblExpedienteNo.AutoSize = True
            Me.lblExpedienteNo.Location = New System.Drawing.Point(9, 22)
            Me.lblExpedienteNo.Name = "lblExpedienteNo"
            Me.lblExpedienteNo.Size = New System.Drawing.Size(77, 13)
            Me.lblExpedienteNo.TabIndex = 27
            Me.lblExpedienteNo.Text = "Expediente No"
            '
            'txtExpedienteNo
            '
            Me.txtExpedienteNo.Enabled = False
            Me.txtExpedienteNo.Location = New System.Drawing.Point(94, 18)
            Me.txtExpedienteNo.Name = "txtExpedienteNo"
            Me.txtExpedienteNo.Size = New System.Drawing.Size(100, 20)
            Me.txtExpedienteNo.TabIndex = 28
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.lblCliente)
            Me.GroupBox1.Controls.Add(Me.txtExpedienteNo)
            Me.GroupBox1.Controls.Add(Me.lblExpedienteNo)
            Me.GroupBox1.Controls.Add(Me.btnTerminar)
            Me.GroupBox1.Controls.Add(Me.btnCargar)
            Me.GroupBox1.Location = New System.Drawing.Point(12, 13)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(905, 56)
            Me.GroupBox1.TabIndex = 31
            Me.GroupBox1.TabStop = False
            '
            'lblCliente
            '
            Me.lblCliente.Location = New System.Drawing.Point(201, 16)
            Me.lblCliente.Name = "lblCliente"
            Me.lblCliente.Size = New System.Drawing.Size(425, 17)
            Me.lblCliente.TabIndex = 31
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(12, 72)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(80, 13)
            Me.Label1.TabIndex = 27
            Me.Label1.Text = "Inconsistencias"
            '
            'pnlChangesControl
            '
            Me.pnlChangesControl.Location = New System.Drawing.Point(12, 291)
            Me.pnlChangesControl.Name = "pnlChangesControl"
            Me.pnlChangesControl.Size = New System.Drawing.Size(905, 352)
            Me.pnlChangesControl.TabIndex = 32
            '
            'frmChangeCustomer
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.AutoScroll = True
            Me.ClientSize = New System.Drawing.Size(929, 655)
            Me.Controls.Add(Me.pnlChangesControl)
            Me.Controls.Add(Me.Label1)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.grdListIssues)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmChangeCustomer"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Observaciones a Expediente Incompleto"
            CType(Me.grdListIssues, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub
        Friend WithEvents grdListIssues As System.Windows.Forms.DataGridView
        Friend WithEvents btnTerminar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCargar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtExpedienteNo As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents pnlChangesControl As System.Windows.Forms.Panel
        Friend WithEvents lblExpedienteNo As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCliente As IntegraMenuUserC.uscLabel
    End Class

End Namespace
