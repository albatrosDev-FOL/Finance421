Namespace Backoffice
    Public Class ProductsBasicData
        Inherits System.Windows.Forms.UserControl

#Region " Windows Form Designer generated code "

        Public Sub New()
            MyBase.New()

            'This call is required by the Windows Form Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

        End Sub

        'UserControl overrides dispose to clean up the component list.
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
        Friend WithEvents txtDescription As System.Windows.Forms.TextBox
        Friend WithEvents txtObservations As System.Windows.Forms.TextBox
        Friend WithEvents lblSupplier As System.Windows.Forms.Label
        Friend WithEvents lstSupplier As System.Windows.Forms.ComboBox
        Friend WithEvents lstCostType As System.Windows.Forms.ComboBox
        Friend WithEvents lblCostType As System.Windows.Forms.Label
        Friend WithEvents lblObservations As System.Windows.Forms.Label
        Friend WithEvents lblDescription As System.Windows.Forms.Label
        Friend WithEvents lblProductType As System.Windows.Forms.Label
        Friend WithEvents txtProductType As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.txtDescription = New System.Windows.Forms.TextBox()
            Me.lblObservations = New IntegraMenuUserC.uscLabel()
            Me.txtObservations = New System.Windows.Forms.TextBox()
            Me.lblDescription = New IntegraMenuUserC.uscLabel()
            Me.lblSupplier = New IntegraMenuUserC.uscLabel()
            Me.lstSupplier = New System.Windows.Forms.ComboBox()
            Me.lstCostType = New System.Windows.Forms.ComboBox()
            Me.lblCostType = New IntegraMenuUserC.uscLabel()
            Me.lblProductType = New IntegraMenuUserC.uscLabel()
            Me.txtProductType = New System.Windows.Forms.ComboBox()
            Me.SuspendLayout()
            '
            'txtDescription
            '
            Me.txtDescription.Location = New System.Drawing.Point(109, 8)
            Me.txtDescription.Name = "txtDescription"
            Me.txtDescription.Size = New System.Drawing.Size(248, 22)
            Me.txtDescription.TabIndex = 44
            '
            'lblObservations
            '
            Me.lblObservations.AutoSize = True
            Me.lblObservations.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!)
            Me.lblObservations.Location = New System.Drawing.Point(6, 91)
            Me.lblObservations.Name = "lblObservations"
            Me.lblObservations.Size = New System.Drawing.Size(91, 15)
            Me.lblObservations.TabIndex = 48
            Me.lblObservations.Text = "Observaciones:"
            Me.lblObservations.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'txtObservations
            '
            Me.txtObservations.Location = New System.Drawing.Point(109, 88)
            Me.txtObservations.Name = "txtObservations"
            Me.txtObservations.Size = New System.Drawing.Size(248, 22)
            Me.txtObservations.TabIndex = 47
            '
            'lblDescription
            '
            Me.lblDescription.AutoSize = True
            Me.lblDescription.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!)
            Me.lblDescription.Location = New System.Drawing.Point(6, 11)
            Me.lblDescription.Name = "lblDescription"
            Me.lblDescription.Size = New System.Drawing.Size(75, 15)
            Me.lblDescription.TabIndex = 41
            Me.lblDescription.Text = "Descripción:"
            Me.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'lblSupplier
            '
            Me.lblSupplier.AutoSize = True
            Me.lblSupplier.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!)
            Me.lblSupplier.Location = New System.Drawing.Point(6, 64)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(66, 15)
            Me.lblSupplier.TabIndex = 57
            Me.lblSupplier.Text = "Proveedor:"
            Me.lblSupplier.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'lstSupplier
            '
            Me.lstSupplier.Location = New System.Drawing.Point(109, 61)
            Me.lstSupplier.Name = "lstSupplier"
            Me.lstSupplier.Size = New System.Drawing.Size(248, 24)
            Me.lstSupplier.TabIndex = 58
            '
            'lstCostType
            '
            Me.lstCostType.Location = New System.Drawing.Point(109, 114)
            Me.lstCostType.Name = "lstCostType"
            Me.lstCostType.Size = New System.Drawing.Size(248, 24)
            Me.lstCostType.TabIndex = 60
            '
            'lblCostType
            '
            Me.lblCostType.AutoSize = True
            Me.lblCostType.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!)
            Me.lblCostType.Location = New System.Drawing.Point(6, 117)
            Me.lblCostType.Name = "lblCostType"
            Me.lblCostType.Size = New System.Drawing.Size(85, 15)
            Me.lblCostType.TabIndex = 61
            Me.lblCostType.Text = "Tipo de Costo:"
            Me.lblCostType.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'lblProductType
            '
            Me.lblProductType.AutoSize = True
            Me.lblProductType.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!)
            Me.lblProductType.Location = New System.Drawing.Point(6, 37)
            Me.lblProductType.Name = "lblProductType"
            Me.lblProductType.Size = New System.Drawing.Size(103, 15)
            Me.lblProductType.TabIndex = 65
            Me.lblProductType.Text = "Tipo de Producto:"
            Me.lblProductType.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'txtProductType
            '
            Me.txtProductType.Location = New System.Drawing.Point(109, 34)
            Me.txtProductType.Name = "txtProductType"
            Me.txtProductType.Size = New System.Drawing.Size(248, 24)
            Me.txtProductType.TabIndex = 64
            '
            'ProductsBasicData
            '
            Me.Controls.Add(Me.lblProductType)
            Me.Controls.Add(Me.txtProductType)
            Me.Controls.Add(Me.lblCostType)
            Me.Controls.Add(Me.lstCostType)
            Me.Controls.Add(Me.lblSupplier)
            Me.Controls.Add(Me.lstSupplier)
            Me.Controls.Add(Me.txtDescription)
            Me.Controls.Add(Me.lblObservations)
            Me.Controls.Add(Me.txtObservations)
            Me.Controls.Add(Me.lblDescription)
            Me.Name = "ProductsBasicData"
            Me.Size = New System.Drawing.Size(371, 145)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

    End Class

End Namespace
