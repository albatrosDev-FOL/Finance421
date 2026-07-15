Namespace Billing_IO
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class uscCustomerServiceOrder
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
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uscCustomerServiceOrder))
            Me.gpbCustomer = New System.Windows.Forms.GroupBox()
            Me.txtServiceOrder = New System.Windows.Forms.TextBox()
            Me.lblCCenter = New IntegraMenuUserC.uscLabel()
            Me.btnCambiar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.errP = New System.Windows.Forms.ErrorProvider(Me.components)
            Me.gpbCustomer.SuspendLayout()
            CType(Me.errP, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
            'Me.imageList1.Images.SetKeyName(0, "add.png")
            'Me.imageList1.Images.SetKeyName(1, "back.png")
            'Me.imageList1.Images.SetKeyName(2, "cancel.png")
            'Me.imageList1.Images.SetKeyName(3, "delete.png")
            'Me.imageList1.Images.SetKeyName(4, "edit.png")
            'Me.imageList1.Images.SetKeyName(5, "i.png")
            'Me.imageList1.Images.SetKeyName(6, "next.png")
            'Me.imageList1.Images.SetKeyName(7, "play.png")
            'Me.imageList1.Images.SetKeyName(8, "save.png")
            'Me.imageList1.Images.SetKeyName(9, "search.png")
            'Me.imageList1.Images.SetKeyName(10, "settings.png")
            '
            'gpbCustomer
            '
            Me.gpbCustomer.Controls.Add(Me.txtServiceOrder)
            Me.gpbCustomer.Controls.Add(Me.lblCCenter)
            Me.gpbCustomer.Controls.Add(Me.btnCambiar)
            Me.gpbCustomer.Dock = System.Windows.Forms.DockStyle.Top
            Me.gpbCustomer.Location = New System.Drawing.Point(0, 30)
            Me.gpbCustomer.Name = "gpbCustomer"
            Me.gpbCustomer.Size = New System.Drawing.Size(516, 80)
            Me.gpbCustomer.TabIndex = 26
            Me.gpbCustomer.TabStop = False
            Me.gpbCustomer.Text = "Orden de Servicio"
            '
            'txtServiceOrder
            '
            Me.txtServiceOrder.Location = New System.Drawing.Point(129, 25)
            Me.txtServiceOrder.MaxLength = 20
            Me.txtServiceOrder.Name = "txtServiceOrder"
            Me.txtServiceOrder.Size = New System.Drawing.Size(189, 20)
            Me.txtServiceOrder.TabIndex = 27
            '
            'lblCCenter
            '
            Me.lblCCenter.Location = New System.Drawing.Point(22, 28)
            Me.lblCCenter.Name = "lblCCenter"
            Me.lblCCenter.Size = New System.Drawing.Size(101, 16)
            Me.lblCCenter.TabIndex = 26
            Me.lblCCenter.Text = "Orden de Servicio"
            '
            'btnCambiar
            '
            Me.btnCambiar.Location = New System.Drawing.Point(447, 49)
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
            'uscCustomerServiceOrder
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.gpbCustomer)
            Me.Name = "uscCustomerServiceOrder"
            Me.Size = New System.Drawing.Size(516, 110)
            Me.Controls.SetChildIndex(Me.gpbCustomer, 0)
            Me.gpbCustomer.ResumeLayout(False)
            Me.gpbCustomer.PerformLayout()
            CType(Me.errP, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents gpbCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents btnCambiar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblCCenter As System.Windows.Forms.Label
        Friend WithEvents txtServiceOrder As System.Windows.Forms.TextBox
        Friend WithEvents errP As System.Windows.Forms.ErrorProvider

    End Class

End Namespace
