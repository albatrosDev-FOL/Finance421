
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Public Class frmSupplierFE
        Inherits System.Windows.Forms.UserControl

        'UserControl overrides dispose to clean up the component list.
        <System.Diagnostics.DebuggerNonUserCode()>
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
        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSupplierFE))
            Me.TabListDetailSupplier = New System.Windows.Forms.TabControl()
            Me.TabListEB = New System.Windows.Forms.TabPage()
            Me.grdListSupplier = New System.Windows.Forms.DataGrid()
            Me.TabDetailEB = New System.Windows.Forms.TabPage()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.TextBoxPref = New System.Windows.Forms.TextBox()
            Me.TextBoxNumberResolution = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.TabListDetailSupplier.SuspendLayout()
            Me.TabListEB.SuspendLayout()
            CType(Me.grdListSupplier, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabDetailEB.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
        '
        'imageList1
        '

        '
        'TabListDetailSupplier
        '
        Me.TabListDetailSupplier.Controls.Add(Me.TabListEB)
            Me.TabListDetailSupplier.Controls.Add(Me.TabDetailEB)
            Me.TabListDetailSupplier.Dock = System.Windows.Forms.DockStyle.Fill
            Me.TabListDetailSupplier.Location = New System.Drawing.Point(0, 56)
            Me.TabListDetailSupplier.Name = "TabListDetailSupplier"
            Me.TabListDetailSupplier.SelectedIndex = 0
            Me.TabListDetailSupplier.Size = New System.Drawing.Size(1061, 471)
            Me.TabListDetailSupplier.TabIndex = 11
            '
            'TabListEB
            '
            Me.TabListEB.BackColor = System.Drawing.Color.White
            Me.TabListEB.Controls.Add(Me.grdListSupplier)
            Me.TabListEB.Location = New System.Drawing.Point(4, 26)
            Me.TabListEB.Name = "TabListEB"
            Me.TabListEB.Padding = New System.Windows.Forms.Padding(3)
            Me.TabListEB.Size = New System.Drawing.Size(1053, 441)
            Me.TabListEB.TabIndex = 0
            Me.TabListEB.Text = "Lista"
            '
            'grdListSupplier
            '
            Me.grdListSupplier.DataMember = ""
            Me.grdListSupplier.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListSupplier.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListSupplier.Location = New System.Drawing.Point(3, 3)
            Me.grdListSupplier.Margin = New System.Windows.Forms.Padding(4)
            Me.grdListSupplier.Name = "grdListSupplier"
            Me.grdListSupplier.ReadOnly = True
            Me.grdListSupplier.Size = New System.Drawing.Size(1047, 435)
            Me.grdListSupplier.TabIndex = 1
            '
            'TabDetailEB
            '
            Me.TabDetailEB.Controls.Add(Me.GroupBox1)
            Me.TabDetailEB.Location = New System.Drawing.Point(4, 26)
            Me.TabDetailEB.Name = "TabDetailEB"
            Me.TabDetailEB.Padding = New System.Windows.Forms.Padding(3)
            Me.TabDetailEB.Size = New System.Drawing.Size(1053, 441)
            Me.TabDetailEB.TabIndex = 1
            Me.TabDetailEB.Text = "Detalle"
            Me.TabDetailEB.UseVisualStyleBackColor = True
            '
            'GroupBox1
            '
            Me.GroupBox1.BackColor = System.Drawing.Color.WhiteSmoke
            Me.GroupBox1.Controls.Add(Me.TextBoxPref)
            Me.GroupBox1.Controls.Add(Me.TextBoxNumberResolution)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.GroupBox1.Location = New System.Drawing.Point(3, 3)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4)
            Me.GroupBox1.Size = New System.Drawing.Size(1047, 435)
            Me.GroupBox1.TabIndex = 1
            Me.GroupBox1.TabStop = False
            '
            'TextBoxPref
            '
            Me.TextBoxPref.Location = New System.Drawing.Point(250, 101)
            Me.TextBoxPref.MaxLength = 4
            Me.TextBoxPref.Name = "TextBoxPref"
            Me.TextBoxPref.Size = New System.Drawing.Size(388, 23)
            Me.TextBoxPref.TabIndex = 13
            '
            'TextBoxNumberResolution
            '
            Me.TextBoxNumberResolution.Location = New System.Drawing.Point(250, 72)
            Me.TextBoxNumberResolution.MaxLength = 16
            Me.TextBoxNumberResolution.Name = "TextBoxNumberResolution"
            Me.TextBoxNumberResolution.Size = New System.Drawing.Size(388, 23)
            Me.TextBoxNumberResolution.TabIndex = 12
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(53, 101)
            Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(68, 17)
            Me.Label3.TabIndex = 5
            Me.Label3.Text = "Endpoint:"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(53, 72)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(86, 17)
            Me.Label2.TabIndex = 4
            Me.Label2.Text = "Descripción:"
            '
            'frmSupplierFE
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.TabListDetailSupplier)
            Me.Name = "frmSupplierFE"
            Me.Size = New System.Drawing.Size(1061, 527)
            Me.Controls.SetChildIndex(Me.TabListDetailSupplier, 0)
            Me.TabListDetailSupplier.ResumeLayout(False)
            Me.TabListEB.ResumeLayout(False)
            CType(Me.grdListSupplier, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabDetailEB.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents TabListDetailSupplier As Windows.Forms.TabControl
        Friend WithEvents TabListEB As Windows.Forms.TabPage
        Friend WithEvents grdListSupplier As Windows.Forms.DataGrid
        Friend WithEvents TabDetailEB As Windows.Forms.TabPage
        Friend WithEvents GroupBox1 As Windows.Forms.GroupBox
        Friend WithEvents TextBoxPref As Windows.Forms.TextBox
        Friend WithEvents TextBoxNumberResolution As Windows.Forms.TextBox
        Friend WithEvents Label3 As Windows.Forms.Label
        Friend WithEvents Label2 As Windows.Forms.Label
    End Class
