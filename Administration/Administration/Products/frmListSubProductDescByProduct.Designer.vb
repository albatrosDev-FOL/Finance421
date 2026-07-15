Imports System.Windows.Forms
Namespace Administration
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class frmListSubProductDescByProduct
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
            Me.dgvSubProducts = New System.Windows.Forms.DataGridView()
            Me.DataGridView1 = New System.Windows.Forms.DataGridView()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.GroupBox1.SuspendLayout()
            CType(Me.dgvSubProducts, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.dgvSubProducts)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(280, 272)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Subproductos asociados al Producto"
            '
            'dgvSubProducts
            '
            Me.dgvSubProducts.AllowUserToAddRows = False
            Me.dgvSubProducts.AllowUserToDeleteRows = False
            Me.dgvSubProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.dgvSubProducts.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgvSubProducts.Location = New System.Drawing.Point(3, 16)
            Me.dgvSubProducts.Name = "dgvSubProducts"
            Me.dgvSubProducts.ReadOnly = True
            Me.dgvSubProducts.Size = New System.Drawing.Size(274, 253)
            Me.dgvSubProducts.TabIndex = 0
            '
            'DataGridView1
            '
            Me.DataGridView1.AllowUserToAddRows = False
            Me.DataGridView1.AllowUserToDeleteRows = False
            Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.DataGridView1.Location = New System.Drawing.Point(3, 16)
            Me.DataGridView1.Name = "DataGridView1"
            Me.DataGridView1.ReadOnly = True
            Me.DataGridView1.Size = New System.Drawing.Size(274, 239)
            Me.DataGridView1.TabIndex = 0
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(205, 280)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(75, 23)
            Me.btnAceptar.TabIndex = 1
            Me.btnAceptar.Text = "Aceptar"
            Me.btnAceptar.UseVisualStyleBackColor = True
            '
            'frmListSubProductDescByProduct
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(284, 306)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmListSubProductDescByProduct"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Productos"
            Me.GroupBox1.ResumeLayout(False)
            CType(Me.dgvSubProducts, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents dgvSubProducts As System.Windows.Forms.DataGridView
        Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
    End Class
End Namespace

