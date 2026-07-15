Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace NewTreasury
    Public Class frmCruce
        Inherits IntegraMenuUserC.IntegraForm

        Public dsCruce As DataSet
        Public decPago As Decimal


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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cmdSalir As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtPago As System.Windows.Forms.TextBox
        Friend WithEvents txtAplicado As System.Windows.Forms.TextBox
        Friend WithEvents grdFactura As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdGuardar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtValor As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents ll As System.Windows.Forms.GroupBox
        Friend WithEvents cmdModificar As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.grdFactura = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtPago = New System.Windows.Forms.TextBox()
            Me.txtAplicado = New System.Windows.Forms.TextBox()
            Me.cmdSalir = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdModificar = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdGuardar = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtValor = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.ll = New System.Windows.Forms.GroupBox()
            CType(Me.grdFactura, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.ll.SuspendLayout()
            Me.SuspendLayout()
            '
            'grdFactura
            '
            Me.grdFactura.DataMember = ""
            Me.grdFactura.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdFactura.Location = New System.Drawing.Point(2, 3)
            Me.grdFactura.Name = "grdFactura"
            Me.grdFactura.Size = New System.Drawing.Size(611, 305)
            Me.grdFactura.TabIndex = 0
            Me.grdFactura.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdFactura
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Factura"
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn3.Format = "#,###,###,###.00"
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn4.Format = "#,###,###,###.00"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Aplicado"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "id"
            Me.DataGridTextBoxColumn5.Width = 0
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "invoiceid"
            Me.DataGridTextBoxColumn6.Width = 0
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(211, 18)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(58, 27)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Aplicado"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(18, 18)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(48, 19)
            Me.Label2.TabIndex = 2
            Me.Label2.Text = "Pagos"
            '
            'txtPago
            '
            Me.txtPago.Enabled = False
            Me.txtPago.Location = New System.Drawing.Point(73, 15)
            Me.txtPago.Name = "txtPago"
            Me.txtPago.Size = New System.Drawing.Size(120, 22)
            Me.txtPago.TabIndex = 3
            Me.txtPago.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtAplicado
            '
            Me.txtAplicado.Enabled = False
            Me.txtAplicado.Location = New System.Drawing.Point(276, 15)
            Me.txtAplicado.Name = "txtAplicado"
            Me.txtAplicado.Size = New System.Drawing.Size(120, 22)
            Me.txtAplicado.TabIndex = 4
            Me.txtAplicado.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'cmdSalir
            '
            Me.cmdSalir.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdSalir.Location = New System.Drawing.Point(2, 367)
            Me.cmdSalir.Name = "cmdSalir"
            Me.cmdSalir.Size = New System.Drawing.Size(90, 26)
            Me.cmdSalir.TabIndex = 5
            Me.cmdSalir.Text = "Salir"
            '
            'cmdModificar
            '
            Me.cmdModificar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdModificar.Location = New System.Drawing.Point(2, 321)
            Me.cmdModificar.Name = "cmdModificar"
            Me.cmdModificar.Size = New System.Drawing.Size(90, 26)
            Me.cmdModificar.TabIndex = 6
            Me.cmdModificar.Text = "Aplicar"
            '
            'cmdGuardar
            '
            Me.cmdGuardar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdGuardar.Location = New System.Drawing.Point(527, 321)
            Me.cmdGuardar.Name = "cmdGuardar"
            Me.cmdGuardar.Size = New System.Drawing.Size(86, 26)
            Me.cmdGuardar.TabIndex = 10
            Me.cmdGuardar.Text = "Guardar"
            Me.cmdGuardar.Visible = False
            '
            'txtValor
            '
            Me.txtValor.Location = New System.Drawing.Point(163, 323)
            Me.txtValor.Name = "txtValor"
            Me.txtValor.Size = New System.Drawing.Size(120, 22)
            Me.txtValor.TabIndex = 11
            Me.txtValor.Text = "0"
            Me.txtValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.txtValor.Visible = False
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(118, 327)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(38, 26)
            Me.Label4.TabIndex = 12
            Me.Label4.Text = "Valor"
            Me.Label4.Visible = False
            '
            'll
            '
            Me.ll.Controls.Add(Me.txtAplicado)
            Me.ll.Controls.Add(Me.Label1)
            Me.ll.Controls.Add(Me.txtPago)
            Me.ll.Controls.Add(Me.Label2)
            Me.ll.Location = New System.Drawing.Point(163, 348)
            Me.ll.Name = "ll"
            Me.ll.Size = New System.Drawing.Size(450, 50)
            Me.ll.TabIndex = 13
            Me.ll.TabStop = False
            '
            'frmCruce
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(635, 399)
            Me.Controls.Add(Me.cmdGuardar)
            Me.Controls.Add(Me.txtValor)
            Me.Controls.Add(Me.Label4)
            Me.Controls.Add(Me.cmdModificar)
            Me.Controls.Add(Me.cmdSalir)
            Me.Controls.Add(Me.grdFactura)
            Me.Controls.Add(Me.ll)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmCruce"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Facturas de ventas a aplicar"
            CType(Me.grdFactura, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ll.ResumeLayout(False)
            Me.ll.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private Sub frmCruce_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Me.txtPago.Text = Me.decPago
            txtPago.Text = Format(CDec(txtPago.Text), "#,###,###,###.00")

            Me.grdFactura.DataSource = dsCruce.Tables(0)
            Me.grdFactura.TableStyles(0).MappingName = dsCruce.Tables(0).TableName
            'Me.grdFactura.TableStyles(0).GridColumnStyles(0).MappingName = "aplicar"
            Me.grdFactura.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            Me.grdFactura.TableStyles(0).GridColumnStyles(1).MappingName = "InvoiceDate"
            Me.grdFactura.TableStyles(0).GridColumnStyles(2).MappingName = "BalanceValue"
            Me.grdFactura.TableStyles(0).GridColumnStyles(3).MappingName = "Aplicado"
            Me.grdFactura.TableStyles(0).GridColumnStyles(4).MappingName = "Id"
            Me.grdFactura.TableStyles(0).GridColumnStyles(5).MappingName = "InvoiceId"

            Try
                Calcular()
            Catch ex As Exception
                Me.txtAplicado.Text = 0
            End Try

        End Sub

        Private Sub Calcular()

            Dim decVal As Decimal = 0
            Dim workRow1() As DataRow
            workRow1 = dsCruce.Tables(0).Select("Aplicado > 0 ")
            Dim i As New Integer

            For i = 0 To workRow1.GetLength(0) - 1

                decVal = decVal + workRow1(i).Item("Aplicado")

            Next

            If decVal > Me.txtPago.Text Then

                MessageBox.Show("Valor aplicado mayor al pago, modifique valores", _
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Else

                Me.txtAplicado.Text = decVal
                txtAplicado.Text = Format(CDec(txtAplicado.Text), "#,###,###,###.00")

            End If

            workRow1 = Nothing


        End Sub

        Private Sub cmdGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdGuardar.Click


            If Me.txtValor.Text > (CDec(Me.txtPago.Text) - CDec(Me.txtAplicado.Text)) Then

                MessageBox.Show("El valor aplicado es mayor al pago ", _
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                Me.txtValor.Focus()
                Exit Sub

            End If


            Me.Label4.Visible = False
            Me.txtValor.Visible = False
            Me.cmdGuardar.Visible = False

            Dim workRow() As DataRow
            workRow = dsCruce.Tables(0).Select("Id = " & _
                Me.grdFactura.Item(Me.grdFactura.CurrentCell.RowNumber, 4))

            workRow(0).BeginEdit()
            workRow(0).Item("aplicado") = Me.txtValor.Text
            workRow(0).EndEdit()

            Calcular()

        End Sub

        Private Sub cmdModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdModificar.Click

            If Me.grdFactura.VisibleRowCount > 0 Then

                Me.Label4.Visible = True
                Me.txtValor.Visible = True
                Me.cmdGuardar.Visible = True

                Dim workRow() As DataRow
                workRow = dsCruce.Tables(0).Select("Id = " & _
                    Me.grdFactura.Item(Me.grdFactura.CurrentCell.RowNumber, 4))

                If workRow(0).Item("BalanceValue") >= _
                    (CDec(Me.txtPago.Text) - CDec(Me.txtAplicado.Text)) Then

                    Me.txtValor.Text = CDec(Me.txtPago.Text) - CDec(Me.txtAplicado.Text)

                Else

                    Me.txtValor.Text = workRow(0).Item("BalanceValue")

                End If


            End If
        End Sub

        Private Sub cmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSalir.Click

            Dim decVal As Decimal = 0
            Dim workRow1() As DataRow
            workRow1 = dsCruce.Tables(0).Select("Aplicado > 0 ")
            Dim i As New Integer

            For i = 0 To workRow1.GetLength(0) - 1

                decVal = decVal + workRow1(i).Item("Aplicado")

            Next

            If decVal > Me.txtPago.Text Then

                MessageBox.Show("Valor aplicado mayor al pago, modifique valores", _
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Else

                Me.Close()

            End If

        End Sub

    End Class
End Namespace

