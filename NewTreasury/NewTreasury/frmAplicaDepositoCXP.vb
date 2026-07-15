Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace NewTreasury
    Public Class frmAplicaDepositoCXP
        Inherits IntegraMenuUserC.IntegraForm

        Public dsDeposito As DataSet
        Public totalVal As Decimal



#Region " Windows Form Designer generated code "

        Public Sub New()
            MyBase.New()

            'This call is required by the Windows Form Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

        End Sub

        'Form overrides dispose to clean up the component list.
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents grdImpuesto As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdModificar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents txtValor As System.Windows.Forms.TextBox
        Friend WithEvents cmdGuardar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSalir As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents txtTotal As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtTotal = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.grdImpuesto = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cmdModificar = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtValor = New System.Windows.Forms.TextBox()
            Me.cmdGuardar = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdSalir = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            CType(Me.grdImpuesto, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtTotal)
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Controls.Add(Me.grdImpuesto)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 1)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(624, 252)
            Me.GroupBox1.TabIndex = 4
            Me.GroupBox1.TabStop = False
            '
            'txtTotal
            '
            Me.txtTotal.Enabled = False
            Me.txtTotal.Location = New System.Drawing.Point(497, 217)
            Me.txtTotal.Name = "txtTotal"
            Me.txtTotal.Size = New System.Drawing.Size(120, 22)
            Me.txtTotal.TabIndex = 4
            Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(384, 220)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(106, 19)
            Me.Label5.TabIndex = 3
            Me.Label5.Text = "Total Aplicado"
            '
            'grdImpuesto
            '
            Me.grdImpuesto.DataMember = ""
            Me.grdImpuesto.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdImpuesto.Location = New System.Drawing.Point(7, 13)
            Me.grdImpuesto.Name = "grdImpuesto"
            Me.grdImpuesto.ReadOnly = True
            Me.grdImpuesto.Size = New System.Drawing.Size(610, 190)
            Me.grdImpuesto.TabIndex = 2
            Me.grdImpuesto.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdImpuesto
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Depósito"
            Me.DataGridTextBoxColumn1.Width = 150
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn2.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn3.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Aplicado"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Id"
            Me.DataGridTextBoxColumn4.Width = 0
            '
            'cmdModificar
            '
            Me.cmdModificar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdModificar.Location = New System.Drawing.Point(2, 272)
            Me.cmdModificar.Name = "cmdModificar"
            Me.cmdModificar.Size = New System.Drawing.Size(90, 27)
            Me.cmdModificar.TabIndex = 4
            Me.cmdModificar.Text = "Aplicar"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(143, 278)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(38, 27)
            Me.Label4.TabIndex = 9
            Me.Label4.Text = "Valor"
            Me.Label4.Visible = False
            '
            'txtValor
            '
            Me.txtValor.Location = New System.Drawing.Point(188, 276)
            Me.txtValor.Name = "txtValor"
            Me.txtValor.Size = New System.Drawing.Size(120, 22)
            Me.txtValor.TabIndex = 6
            Me.txtValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.txtValor.Visible = False
            '
            'cmdGuardar
            '
            Me.cmdGuardar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdGuardar.Location = New System.Drawing.Point(443, 273)
            Me.cmdGuardar.Name = "cmdGuardar"
            Me.cmdGuardar.Size = New System.Drawing.Size(86, 27)
            Me.cmdGuardar.TabIndex = 3
            Me.cmdGuardar.Text = "Guardar"
            Me.cmdGuardar.Visible = False
            '
            'cmdSalir
            '
            Me.cmdSalir.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdSalir.Location = New System.Drawing.Point(536, 273)
            Me.cmdSalir.Name = "cmdSalir"
            Me.cmdSalir.Size = New System.Drawing.Size(90, 27)
            Me.cmdSalir.TabIndex = 7
            Me.cmdSalir.Text = "Salir"
            '
            'frmAplicaDepositoCXP
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(636, 323)
            Me.Controls.Add(Me.cmdSalir)
            Me.Controls.Add(Me.cmdGuardar)
            Me.Controls.Add(Me.txtValor)
            Me.Controls.Add(Me.Label4)
            Me.Controls.Add(Me.cmdModificar)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmAplicaDepositoCXP"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Depósitos a Proveedores"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            CType(Me.grdImpuesto, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private Sub frmAplicaDepositoCXP_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            ' grilla
            Me.grdImpuesto.DataSource = dsDeposito.Tables(0)
            Me.grdImpuesto.TableStyles(0).MappingName = dsDeposito.Tables(0).TableName
            Me.grdImpuesto.TableStyles(0).GridColumnStyles(0).MappingName = "DocumentNumber"
            Me.grdImpuesto.TableStyles(0).GridColumnStyles(1).MappingName = "Saldo"
            Me.grdImpuesto.TableStyles(0).GridColumnStyles(2).MappingName = "aplicado"
            Me.grdImpuesto.TableStyles(0).GridColumnStyles(3).MappingName = "Id"

        End Sub

        Private Sub cmdGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdGuardar.Click

            Dim workRow() As DataRow
            workRow = dsDeposito.Tables(0).Select("Id='" & _
               Me.grdImpuesto.Item(Me.grdImpuesto.CurrentCell.RowNumber, 3) & _
               "'")

            If Me.txtValor.Text > workRow(0).Item("Saldo") Then

                MessageBox.Show("El valor a aplicar no puede ser mayor al depósito", _
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                Me.txtValor.Focus()
                Exit Sub

            End If

            workRow(0).BeginEdit()
            workRow(0).Item("aplicado") = Me.txtValor.Text
            workRow(0).EndEdit()

            Me.Label4.Visible = False
            Me.txtValor.Visible = False
            Me.cmdGuardar.Visible = False

            Suma()

        End Sub

        Private Sub cmdModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdModificar.Click

            If Me.grdImpuesto.VisibleRowCount > 0 Then

                Me.Label4.Visible = True
                Me.txtValor.Visible = True
                Me.cmdGuardar.Visible = True

                Dim workRow() As DataRow
                workRow = dsDeposito.Tables(0).Select("Id='" & _
                   Me.grdImpuesto.Item(Me.grdImpuesto.CurrentCell.RowNumber, 3) & _
                   "'")

                If Len(Me.txtTotal.Text) = 0 Then
                    Me.txtTotal.Text = 0
                End If

                If Me.totalVal - Me.txtTotal.Text >= workRow(0).Item("saldo") Then
                    Me.txtValor.Text = workRow(0).Item("saldo")
                Else
                    Me.txtValor.Text = Me.totalVal - Me.txtTotal.Text
                End If

                Me.txtValor.Text = Format(CDec(txtValor.Text), "###,###,###.00")
                Me.txtValor.Focus()

            End If

        End Sub

        Private Sub Suma()

            Dim decTotal As Decimal = 0
            Dim row As DataRow
            For Each row In dsDeposito.Tables(0).Rows
                decTotal = decTotal + row.Item("aplicado")

            Next
            Me.txtTotal.Text = decTotal
            Me.txtTotal.Text = Format(CDec(txtTotal.Text), "###,###,###.00")

        End Sub

        Private Sub cmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSalir.Click

            If Len(Me.txtTotal.Text) = 0 Then
                Me.txtTotal.Text = 0
            End If

            If Me.totalVal < Me.txtTotal.Text Then

                MessageBox.Show("El valor a aplicar no puede ser mayor a la factura", _
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            Else
                Me.Close()
            End If

        End Sub

        Private Sub txtValor_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValor.LostFocus

            If Len(Me.txtTotal.Text) = 0 Then
                Me.txtTotal.Text = 0
            End If

            If Me.totalVal - Me.txtTotal.Text < Me.txtValor.Text Then

                MessageBox.Show("El valor a aplicar no puede ser mayor a la factura", _
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                Me.txtValor.Text = Me.totalVal - Me.txtTotal.Text
                Me.txtValor.Focus()

            End If

            Me.txtValor.Text = Format(CDec(txtValor.Text), "###,###,###.00")

        End Sub

    End Class
End Namespace


