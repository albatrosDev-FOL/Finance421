Namespace Billing_IO
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class uscCustomerIDEmployeeChange
        Inherits IntegraMenuUserC.uscContainerUCR

        'UserControl overrides dispose to clean up the component list.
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
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uscCustomerIDEmployeeChange))
            Me.gpbCustomer = New System.Windows.Forms.GroupBox()
            Me.lblTiquete = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.btnTerminar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.lblCCenter = New IntegraMenuUserC.uscLabel()
            Me.cboIDEmpleado = New System.Windows.Forms.ComboBox()
            Me.btnCambiar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.errP = New System.Windows.Forms.ErrorProvider(Me.components)
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.grdTkts = New System.Windows.Forms.DataGridView()
            Me.Panel2 = New System.Windows.Forms.Panel()
            Me.gpbCustomer.SuspendLayout()
            CType(Me.errP, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.Panel1.SuspendLayout()
            CType(Me.grdTkts, System.ComponentModel.ISupportInitialize).BeginInit()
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
            'gpbCustomer
            '
            Me.gpbCustomer.Controls.Add(Me.lblTiquete)
            Me.gpbCustomer.Controls.Add(Me.btnTerminar)
            Me.gpbCustomer.Controls.Add(Me.Label1)
            Me.gpbCustomer.Controls.Add(Me.lblCCenter)
            Me.gpbCustomer.Controls.Add(Me.cboIDEmpleado)
            Me.gpbCustomer.Controls.Add(Me.btnCambiar)
            Me.gpbCustomer.Dock = System.Windows.Forms.DockStyle.Fill
            Me.gpbCustomer.Location = New System.Drawing.Point(0, 0)
            Me.gpbCustomer.Name = "gpbCustomer"
            Me.gpbCustomer.Size = New System.Drawing.Size(518, 93)
            Me.gpbCustomer.TabIndex = 26
            Me.gpbCustomer.TabStop = False
            Me.gpbCustomer.Text = "Datos del ID de Empleado"
            Me.gpbCustomer.Visible = False
            '
            'lblTiquete
            '
            Me.lblTiquete.Location = New System.Drawing.Point(75, 16)
            Me.lblTiquete.Name = "lblTiquete"
            Me.lblTiquete.Size = New System.Drawing.Size(394, 20)
            Me.lblTiquete.TabIndex = 32
            Me.lblTiquete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnTerminar
            '
            Me.btnTerminar.Location = New System.Drawing.Point(440, 66)
            Me.btnTerminar.Name = "btnTerminar"
            Me.btnTerminar.Size = New System.Drawing.Size(72, 24)
            Me.btnTerminar.TabIndex = 30
            Me.btnTerminar.Text = "Terminar"
            Me.btnTerminar.UseVisualStyleBackColor = True
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(7, 20)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(46, 13)
            Me.Label1.TabIndex = 31
            Me.Label1.Text = "Tiquete:"
            '
            'lblCCenter
            '
            Me.lblCCenter.Location = New System.Drawing.Point(7, 45)
            Me.lblCCenter.Name = "lblCCenter"
            Me.lblCCenter.Size = New System.Drawing.Size(90, 16)
            Me.lblCCenter.TabIndex = 26
            Me.lblCCenter.Text = "ID de Empleado"
            '
            'cboIDEmpleado
            '
            Me.cboIDEmpleado.DropDownWidth = 300
            Me.cboIDEmpleado.Location = New System.Drawing.Point(114, 42)
            Me.cboIDEmpleado.Name = "cboIDEmpleado"
            Me.cboIDEmpleado.Size = New System.Drawing.Size(394, 21)
            Me.cboIDEmpleado.TabIndex = 25
            '
            'btnCambiar
            '
            Me.btnCambiar.Location = New System.Drawing.Point(380, 66)
            Me.btnCambiar.Name = "btnCambiar"
            Me.btnCambiar.Size = New System.Drawing.Size(60, 24)
            Me.btnCambiar.TabIndex = 18
            Me.btnCambiar.Text = "Cambiar"
            Me.btnCambiar.UseVisualStyleBackColor = True
            '
            'errP
            '
            Me.errP.ContainerControl = Me
            '
            'Panel1
            '
            Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.Panel1.Controls.Add(Me.grdTkts)
            Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
            Me.Panel1.Location = New System.Drawing.Point(0, 30)
            Me.Panel1.Name = "Panel1"
            Me.Panel1.Size = New System.Drawing.Size(520, 96)
            Me.Panel1.TabIndex = 28
            '
            'grdTkts
            '
            Me.grdTkts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.grdTkts.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdTkts.Location = New System.Drawing.Point(0, 0)
            Me.grdTkts.Name = "grdTkts"
            Me.grdTkts.Size = New System.Drawing.Size(518, 94)
            Me.grdTkts.TabIndex = 34
            '
            'Panel2
            '
            Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.Panel2.Controls.Add(Me.gpbCustomer)
            Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
            Me.Panel2.Location = New System.Drawing.Point(0, 126)
            Me.Panel2.Name = "Panel2"
            Me.Panel2.Size = New System.Drawing.Size(520, 95)
            Me.Panel2.TabIndex = 29
            '
            'uscCustomerIDEmployeeChange
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.Panel2)
            Me.Controls.Add(Me.Panel1)
            Me.Name = "uscCustomerIDEmployeeChange"
            Me.Size = New System.Drawing.Size(520, 221)
            Me.Controls.SetChildIndex(Me.Panel1, 0)
            Me.Controls.SetChildIndex(Me.Panel2, 0)
            Me.gpbCustomer.ResumeLayout(False)
            Me.gpbCustomer.PerformLayout()
            CType(Me.errP, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel1.ResumeLayout(False)
            CType(Me.grdTkts, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel2.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents gpbCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents btnCambiar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboIDEmpleado As System.Windows.Forms.ComboBox
        Friend WithEvents lblCCenter As System.Windows.Forms.Label
        Friend WithEvents errP As System.Windows.Forms.ErrorProvider
        Friend WithEvents Panel2 As System.Windows.Forms.Panel
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents grdTkts As System.Windows.Forms.DataGridView
        Friend WithEvents btnTerminar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblTiquete As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label

    End Class

End Namespace
