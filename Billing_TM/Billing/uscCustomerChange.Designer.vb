Namespace Billing_IO
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class uscCustomerChange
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
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uscCustomerChange))
            Me.gpbCustomer = New System.Windows.Forms.GroupBox()
            Me.btnCambiar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtPhone = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.lblAddress = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.cmdCustomerSearch = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.txtIdentification = New System.Windows.Forms.TextBox()
            Me.txtAddress = New System.Windows.Forms.TextBox()
            Me.errP = New System.Windows.Forms.ErrorProvider(Me.components)
            Me.CachedrptUniviajes1 = New BackOffice.CachedrptUniviajes()
            Me.CachedrptUniviajes2 = New BackOffice.CachedrptUniviajes()
            Me.gpbCustomer.SuspendLayout()
            CType(Me.errP, System.ComponentModel.ISupportInitialize).BeginInit()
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
            Me.gpbCustomer.Controls.Add(Me.btnCambiar)
            Me.gpbCustomer.Controls.Add(Me.txtPhone)
            Me.gpbCustomer.Controls.Add(Me.Label4)
            Me.gpbCustomer.Controls.Add(Me.lblAddress)
            Me.gpbCustomer.Controls.Add(Me.Label5)
            Me.gpbCustomer.Controls.Add(Me.cmdCustomerSearch)
            Me.gpbCustomer.Controls.Add(Me.lblCustomer)
            Me.gpbCustomer.Controls.Add(Me.txtCustomer)
            Me.gpbCustomer.Controls.Add(Me.txtIdentification)
            Me.gpbCustomer.Controls.Add(Me.txtAddress)
            Me.gpbCustomer.Dock = System.Windows.Forms.DockStyle.Top
            Me.gpbCustomer.Location = New System.Drawing.Point(0, 30)
            Me.gpbCustomer.Name = "gpbCustomer"
            Me.gpbCustomer.Size = New System.Drawing.Size(604, 103)
            Me.gpbCustomer.TabIndex = 26
            Me.gpbCustomer.TabStop = False
            Me.gpbCustomer.Text = "Datos del Cliente"
            '
            'btnCambiar
            '
            Me.btnCambiar.Location = New System.Drawing.Point(536, 58)
            Me.btnCambiar.Name = "btnCambiar"
            Me.btnCambiar.Size = New System.Drawing.Size(60, 24)
            Me.btnCambiar.TabIndex = 18
            Me.btnCambiar.Text = "Cambiar"
            Me.btnCambiar.UseVisualStyleBackColor = True
            '
            'txtPhone
            '
            Me.txtPhone.Location = New System.Drawing.Point(496, 32)
            Me.txtPhone.Name = "txtPhone"
            Me.txtPhone.ReadOnly = True
            Me.txtPhone.Size = New System.Drawing.Size(100, 20)
            Me.txtPhone.TabIndex = 5
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(496, 16)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(100, 16)
            Me.Label4.TabIndex = 17
            Me.Label4.Text = "Telefono:"
            '
            'lblAddress
            '
            Me.lblAddress.Location = New System.Drawing.Point(360, 16)
            Me.lblAddress.Name = "lblAddress"
            Me.lblAddress.Size = New System.Drawing.Size(100, 16)
            Me.lblAddress.TabIndex = 16
            Me.lblAddress.Text = "Dirección:"
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(16, 16)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(100, 16)
            Me.Label5.TabIndex = 15
            Me.Label5.Text = "Identificación:"
            '
            'cmdCustomerSearch
            '
            Me.cmdCustomerSearch.Location = New System.Drawing.Point(126, 32)
            Me.cmdCustomerSearch.Name = "cmdCustomerSearch"
            Me.cmdCustomerSearch.Size = New System.Drawing.Size(24, 21)
            Me.cmdCustomerSearch.TabIndex = 2
            Me.cmdCustomerSearch.Text = "..."
            '
            'lblCustomer
            '
            Me.lblCustomer.Location = New System.Drawing.Point(168, 16)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(88, 16)
            Me.lblCustomer.TabIndex = 7
            Me.lblCustomer.Text = "Nombre Cliente:"
            '
            'txtCustomer
            '
            Me.txtCustomer.Location = New System.Drawing.Point(168, 32)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.ReadOnly = True
            Me.txtCustomer.Size = New System.Drawing.Size(168, 20)
            Me.txtCustomer.TabIndex = 3
            '
            'txtIdentification
            '
            Me.txtIdentification.Location = New System.Drawing.Point(16, 32)
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(104, 20)
            Me.txtIdentification.TabIndex = 1
            '
            'txtAddress
            '
            Me.txtAddress.Location = New System.Drawing.Point(360, 32)
            Me.txtAddress.Name = "txtAddress"
            Me.txtAddress.ReadOnly = True
            Me.txtAddress.Size = New System.Drawing.Size(120, 20)
            Me.txtAddress.TabIndex = 4
            '
            'errP
            '
            Me.errP.ContainerControl = Me
            '
            'uscCustomerChange
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.gpbCustomer)
            Me.Name = "uscCustomerChange"
            Me.Size = New System.Drawing.Size(604, 133)
            Me.Controls.SetChildIndex(Me.gpbCustomer, 0)
            Me.gpbCustomer.ResumeLayout(False)
            Me.gpbCustomer.PerformLayout()
            CType(Me.errP, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents gpbCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents btnCambiar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtPhone As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents lblAddress As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents cmdCustomerSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents txtAddress As System.Windows.Forms.TextBox
        Friend WithEvents errP As System.Windows.Forms.ErrorProvider
        Friend WithEvents CachedrptUniviajes1 As BackOffice.CachedrptUniviajes
        Friend WithEvents CachedrptUniviajes2 As BackOffice.CachedrptUniviajes

    End Class

End Namespace
