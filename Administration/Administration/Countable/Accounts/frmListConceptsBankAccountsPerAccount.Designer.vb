Namespace Administration
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class frmListConceptsBankAccountsPerAccount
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
            Me.tcConcepts_BankAccounts = New System.Windows.Forms.TabControl()
            Me.tpConcepts = New System.Windows.Forms.TabPage()
            Me.dgvConcepts = New System.Windows.Forms.DataGridView()
            Me.tpBankAccounts = New System.Windows.Forms.TabPage()
            Me.dgvBankAccounts = New System.Windows.Forms.DataGridView()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.tcConcepts_BankAccounts.SuspendLayout()
            Me.tpConcepts.SuspendLayout()
            CType(Me.dgvConcepts, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tpBankAccounts.SuspendLayout()
            CType(Me.dgvBankAccounts, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'tcConcepts_BankAccounts
            '
            Me.tcConcepts_BankAccounts.Controls.Add(Me.tpConcepts)
            Me.tcConcepts_BankAccounts.Controls.Add(Me.tpBankAccounts)
            Me.tcConcepts_BankAccounts.Location = New System.Drawing.Point(3, 6)
            Me.tcConcepts_BankAccounts.Name = "tcConcepts_BankAccounts"
            Me.tcConcepts_BankAccounts.SelectedIndex = 0
            Me.tcConcepts_BankAccounts.Size = New System.Drawing.Size(365, 217)
            Me.tcConcepts_BankAccounts.TabIndex = 0
            '
            'tpConcepts
            '
            Me.tpConcepts.Controls.Add(Me.dgvConcepts)
            Me.tpConcepts.Location = New System.Drawing.Point(4, 22)
            Me.tpConcepts.Name = "tpConcepts"
            Me.tpConcepts.Padding = New System.Windows.Forms.Padding(3)
            Me.tpConcepts.Size = New System.Drawing.Size(357, 191)
            Me.tpConcepts.TabIndex = 0
            Me.tpConcepts.Text = "Conceptos"
            Me.tpConcepts.UseVisualStyleBackColor = True
            '
            'dgvConcepts
            '
            Me.dgvConcepts.AllowUserToAddRows = False
            Me.dgvConcepts.AllowUserToDeleteRows = False
            Me.dgvConcepts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.dgvConcepts.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgvConcepts.Location = New System.Drawing.Point(3, 3)
            Me.dgvConcepts.Name = "dgvConcepts"
            Me.dgvConcepts.ReadOnly = True
            Me.dgvConcepts.Size = New System.Drawing.Size(351, 185)
            Me.dgvConcepts.TabIndex = 0
            '
            'tpBankAccounts
            '
            Me.tpBankAccounts.Controls.Add(Me.dgvBankAccounts)
            Me.tpBankAccounts.Location = New System.Drawing.Point(4, 22)
            Me.tpBankAccounts.Name = "tpBankAccounts"
            Me.tpBankAccounts.Padding = New System.Windows.Forms.Padding(3)
            Me.tpBankAccounts.Size = New System.Drawing.Size(357, 191)
            Me.tpBankAccounts.TabIndex = 1
            Me.tpBankAccounts.Text = "Cuentas Bancarias"
            Me.tpBankAccounts.UseVisualStyleBackColor = True
            '
            'dgvBankAccounts
            '
            Me.dgvBankAccounts.AllowUserToAddRows = False
            Me.dgvBankAccounts.AllowUserToDeleteRows = False
            Me.dgvBankAccounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.dgvBankAccounts.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgvBankAccounts.Location = New System.Drawing.Point(3, 3)
            Me.dgvBankAccounts.Name = "dgvBankAccounts"
            Me.dgvBankAccounts.ReadOnly = True
            Me.dgvBankAccounts.Size = New System.Drawing.Size(351, 185)
            Me.dgvBankAccounts.TabIndex = 0
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(289, 229)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(75, 23)
            Me.btnAceptar.TabIndex = 1
            Me.btnAceptar.Text = "Aceptar"
            Me.btnAceptar.UseVisualStyleBackColor = True
            '
            'frmListConceptsBankAccountsPerAccount
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(368, 257)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.tcConcepts_BankAccounts)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmListConceptsBankAccountsPerAccount"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Conceptos y Cuentas Bancarias Relacionadas"
            Me.tcConcepts_BankAccounts.ResumeLayout(False)
            Me.tpConcepts.ResumeLayout(False)
            CType(Me.dgvConcepts, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tpBankAccounts.ResumeLayout(False)
            CType(Me.dgvBankAccounts, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents tcConcepts_BankAccounts As System.Windows.Forms.TabControl
        Friend WithEvents tpConcepts As System.Windows.Forms.TabPage
        Friend WithEvents tpBankAccounts As System.Windows.Forms.TabPage
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dgvConcepts As System.Windows.Forms.DataGridView
        Friend WithEvents dgvBankAccounts As System.Windows.Forms.DataGridView
    End Class
End Namespace

