Namespace Billing_IO
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class uscCustomerObservations
        Inherits uscControlBaseChanges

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
            Me.gpbCustomer = New System.Windows.Forms.GroupBox()
            Me.txtServiceOrder = New System.Windows.Forms.TextBox()
            Me.lblCCenter = New IntegraMenuUserC.uscLabel()
            Me.btnCambiar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.errP = New System.Windows.Forms.ErrorProvider(Me.components)
            Me.gpbCustomer.SuspendLayout()
            CType(Me.errP, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'gpbCustomer
            '
            Me.gpbCustomer.Controls.Add(Me.txtServiceOrder)
            Me.gpbCustomer.Controls.Add(Me.lblCCenter)
            Me.gpbCustomer.Controls.Add(Me.btnCambiar)
            Me.gpbCustomer.Dock = System.Windows.Forms.DockStyle.Top
            Me.gpbCustomer.Location = New System.Drawing.Point(0, 24)
            Me.gpbCustomer.Name = "gpbCustomer"
            Me.gpbCustomer.Size = New System.Drawing.Size(541, 121)
            Me.gpbCustomer.TabIndex = 26
            Me.gpbCustomer.TabStop = False
            Me.gpbCustomer.Text = "Observaciones"
            '
            'txtServiceOrder
            '
            Me.txtServiceOrder.Location = New System.Drawing.Point(100, 21)
            Me.txtServiceOrder.MaxLength = 8000
            Me.txtServiceOrder.Multiline = True
            Me.txtServiceOrder.Name = "txtServiceOrder"
            Me.txtServiceOrder.ScrollBars = System.Windows.Forms.ScrollBars.Both
            Me.txtServiceOrder.Size = New System.Drawing.Size(435, 64)
            Me.txtServiceOrder.TabIndex = 27
            '
            'lblCCenter
            '
            Me.lblCCenter.Location = New System.Drawing.Point(16, 24)
            Me.lblCCenter.Name = "lblCCenter"
            Me.lblCCenter.Size = New System.Drawing.Size(78, 16)
            Me.lblCCenter.TabIndex = 26
            Me.lblCCenter.Text = "Observaciones"
            '
            'btnCambiar
            '
            Me.btnCambiar.Location = New System.Drawing.Point(464, 91)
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
            'uscCustomerObservations
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.gpbCustomer)
            Me.Name = "uscCustomerObservations"
            Me.Size = New System.Drawing.Size(541, 153)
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
