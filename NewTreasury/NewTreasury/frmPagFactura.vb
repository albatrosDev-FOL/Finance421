Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace NewTreasury
    Public Class frmPagFactura
        Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents txtProveedor As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdDerecha As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdIzquierda As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAplicado As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents grdBalance As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdAplicada As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grpAplica As System.Windows.Forms.GroupBox
        Friend WithEvents txtValAplica As System.Windows.Forms.TextBox
        Friend WithEvents cmdAplicar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblMoneda As System.Windows.Forms.Label
        Friend WithEvents cmdSalir As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.txtProveedor = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.grpAplica = New System.Windows.Forms.GroupBox()
            Me.lblMoneda = New IntegraMenuUserC.uscLabel()
            Me.cmdAplicar = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtValAplica = New System.Windows.Forms.TextBox()
            Me.cmdIzquierda = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdDerecha = New IntegraMenuUserC.uscIntegraBoton()
            Me.grdAplicada = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.grdBalance = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.txtAplicado = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.cmdSalir = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            Me.grpAplica.SuspendLayout()
            CType(Me.grdAplicada, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.grdBalance, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'txtProveedor
            '
            Me.txtProveedor.Enabled = False
            Me.txtProveedor.Location = New System.Drawing.Point(125, 9)
            Me.txtProveedor.Name = "txtProveedor"
            Me.txtProveedor.Size = New System.Drawing.Size(662, 22)
            Me.txtProveedor.TabIndex = 0
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(19, 13)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(67, 26)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Proveedor"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.grpAplica)
            Me.GroupBox1.Controls.Add(Me.cmdIzquierda)
            Me.GroupBox1.Controls.Add(Me.cmdDerecha)
            Me.GroupBox1.Controls.Add(Me.grdAplicada)
            Me.GroupBox1.Controls.Add(Me.grdBalance)
            Me.GroupBox1.Location = New System.Drawing.Point(5, 37)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(782, 332)
            Me.GroupBox1.TabIndex = 4
            Me.GroupBox1.TabStop = False
            '
            'grpAplica
            '
            Me.grpAplica.Controls.Add(Me.lblMoneda)
            Me.grpAplica.Controls.Add(Me.cmdAplicar)
            Me.grpAplica.Controls.Add(Me.txtValAplica)
            Me.grpAplica.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.grpAplica.Location = New System.Drawing.Point(425, 178)
            Me.grpAplica.Name = "grpAplica"
            Me.grpAplica.Size = New System.Drawing.Size(297, 111)
            Me.grpAplica.TabIndex = 7
            Me.grpAplica.TabStop = False
            Me.grpAplica.Text = "Valor a aplicar"
            Me.grpAplica.Visible = False
            '
            'lblMoneda
            '
            Me.lblMoneda.AutoSize = True
            Me.lblMoneda.Location = New System.Drawing.Point(211, 38)
            Me.lblMoneda.Name = "lblMoneda"
            Me.lblMoneda.Size = New System.Drawing.Size(0, 17)
            Me.lblMoneda.TabIndex = 2
            '
            'cmdAplicar
            '
            Me.cmdAplicar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdAplicar.Location = New System.Drawing.Point(134, 75)
            Me.cmdAplicar.Name = "cmdAplicar"
            Me.cmdAplicar.Size = New System.Drawing.Size(90, 27)
            Me.cmdAplicar.TabIndex = 1
            Me.cmdAplicar.Text = "Aplicar"
            '
            'txtValAplica
            '
            Me.txtValAplica.Location = New System.Drawing.Point(45, 35)
            Me.txtValAplica.Name = "txtValAplica"
            Me.txtValAplica.Size = New System.Drawing.Size(141, 23)
            Me.txtValAplica.TabIndex = 0
            Me.txtValAplica.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'cmdIzquierda
            '
            Me.cmdIzquierda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdIzquierda.Location = New System.Drawing.Point(348, 155)
            Me.cmdIzquierda.Name = "cmdIzquierda"
            Me.cmdIzquierda.Size = New System.Drawing.Size(38, 37)
            Me.cmdIzquierda.TabIndex = 6
            Me.cmdIzquierda.Text = "<<"
            '
            'cmdDerecha
            '
            Me.cmdDerecha.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdDerecha.Location = New System.Drawing.Point(348, 111)
            Me.cmdDerecha.Name = "cmdDerecha"
            Me.cmdDerecha.Size = New System.Drawing.Size(38, 37)
            Me.cmdDerecha.TabIndex = 5
            Me.cmdDerecha.Text = ">>"
            '
            'grdAplicada
            '
            Me.grdAplicada.AllowSorting = False
            Me.grdAplicada.CaptionText = "Facturas  Aplicadas"
            Me.grdAplicada.DataMember = ""
            Me.grdAplicada.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdAplicada.Location = New System.Drawing.Point(394, 18)
            Me.grdAplicada.Name = "grdAplicada"
            Me.grdAplicada.Size = New System.Drawing.Size(381, 305)
            Me.grdAplicada.TabIndex = 4
            Me.grdAplicada.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdAplicada
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Factura"
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn6.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn7.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Aplicado"
            Me.DataGridTextBoxColumn7.Width = 75
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "BalanceId"
            Me.DataGridTextBoxColumn8.Width = 0
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "InvoiceId"
            Me.DataGridTextBoxColumn9.Width = 0
            '
            'grdBalance
            '
            Me.grdBalance.AllowSorting = False
            Me.grdBalance.CaptionText = "Facturas con Saldo"
            Me.grdBalance.DataMember = ""
            Me.grdBalance.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdBalance.Location = New System.Drawing.Point(10, 18)
            Me.grdBalance.Name = "grdBalance"
            Me.grdBalance.Size = New System.Drawing.Size(331, 305)
            Me.grdBalance.TabIndex = 3
            Me.grdBalance.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdBalance
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4})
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
            Me.DataGridTextBoxColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn2.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "BalanceId"
            Me.DataGridTextBoxColumn3.Width = 0
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "InvoiceId"
            Me.DataGridTextBoxColumn4.Width = 0
            '
            'txtAplicado
            '
            Me.txtAplicado.Enabled = False
            Me.txtAplicado.Location = New System.Drawing.Point(614, 384)
            Me.txtAplicado.Name = "txtAplicado"
            Me.txtAplicado.Size = New System.Drawing.Size(173, 22)
            Me.txtAplicado.TabIndex = 5
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(511, 388)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(96, 18)
            Me.Label2.TabIndex = 6
            Me.Label2.Text = "Total Aplicado"
            '
            'cmdSalir
            '
            Me.cmdSalir.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.cmdSalir.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdSalir.Location = New System.Drawing.Point(5, 381)
            Me.cmdSalir.Name = "cmdSalir"
            Me.cmdSalir.Size = New System.Drawing.Size(90, 26)
            Me.cmdSalir.TabIndex = 7
            Me.cmdSalir.Text = "Salir"
            '
            'frmPagFactura
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.CancelButton = Me.cmdSalir
            Me.ClientSize = New System.Drawing.Size(841, 442)
            Me.ControlBox = False
            Me.Controls.Add(Me.cmdSalir)
            Me.Controls.Add(Me.Label2)
            Me.Controls.Add(Me.txtAplicado)
            Me.Controls.Add(Me.txtProveedor)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.Label1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmPagFactura"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Aplicación de Facturas"
            Me.GroupBox1.ResumeLayout(False)
            Me.grpAplica.ResumeLayout(False)
            Me.grpAplica.PerformLayout()
            CType(Me.grdAplicada, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.grdBalance, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Public strProveedor As String
        Public dsCartera As DataSet
        Public dsAplicado As DataSet
        Public strMoneda As String
        Private decAplicado As Decimal


        Private Sub frmPagFactura_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Me.txtProveedor.Text = Me.strProveedor
            Me.lblMoneda.Text = Me.strMoneda

            If dsAplicado Is Nothing Then

                dsAplicado = New DataSet
                Dim tblReaded As New DataTable("Aplicado")
                tblReaded.Columns.Add("InvoiceNumber", System.Type.GetType("System.String"))
                tblReaded.Columns.Add("BalanceValue", System.Type.GetType("System.Decimal"))
                tblReaded.Columns.Add("ValorAplicado", System.Type.GetType("System.Decimal"))
                tblReaded.Columns.Add("BalanceId", System.Type.GetType("System.Int32"))
                tblReaded.Columns.Add("InvoiceId", System.Type.GetType("System.Int32"))
                tblReaded.Columns.Add("Usuario", System.Type.GetType("System.String"))
                dsAplicado.Tables.Add(tblReaded)

                decAplicado = 0

            Else

                Dim row As DataRow
                For Each row In dsAplicado.Tables(0).Rows
                    If Not row.RowState = DataRowState.Deleted Then
                        decAplicado += CDec(row.Item("ValorAplicado"))
                    End If
                Next

                Me.txtAplicado.Text = decAplicado

            End If

            Me.grdBalance.DataSource = dsCartera.Tables(0)
            Me.grdBalance.TableStyles(0).MappingName = dsCartera.Tables(0).TableName
            Me.grdBalance.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            Me.grdBalance.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
            Me.grdBalance.TableStyles(0).GridColumnStyles(2).MappingName = "BalanceId"
            Me.grdBalance.TableStyles(0).GridColumnStyles(3).MappingName = "InvoiceId"
            Me.grdBalance.ReadOnly = True

            Me.grdAplicada.DataSource = dsAplicado.Tables(0)
            Me.grdAplicada.TableStyles(0).MappingName = dsAplicado.Tables(0).TableName
            Me.grdAplicada.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            Me.grdAplicada.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
            Me.grdAplicada.TableStyles(0).GridColumnStyles(2).MappingName = "ValorAplicado"
            Me.grdAplicada.TableStyles(0).GridColumnStyles(3).MappingName = "BalanceId"
            Me.grdAplicada.TableStyles(0).GridColumnStyles(4).MappingName = "InvoiceId"
            Me.grdAplicada.ReadOnly = True

        End Sub

        Private Sub cmdDerecha_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDerecha.Click

            If dsCartera.Tables(0).Rows.Count = 0 Then

                MessageBox.Show("No existe factura para seleccionar", _
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            Else


                Me.grpAplica.Visible = True
                Me.txtValAplica.Text = 0
                Me.txtValAplica.Focus()

            End If

        End Sub

        Private Sub cmdIzquierda_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdIzquierda.Click

            If dsAplicado.Tables(0).Rows.Count = 0 Then

                MessageBox.Show("No existe factura aplicada", _
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            Else

                Dim workRow() As DataRow

                workRow = dsAplicado.Tables(0).Select("InvoiceId='" & _
                   Me.grdAplicada.Item(Me.grdAplicada.CurrentCell.RowNumber, 4) & _
                   "'")

                Dim drAplicado As DataRow
                drAplicado = dsCartera.Tables(0).NewRow()
                drAplicado.Item("InvoiceNumber") = workRow(0).Item("InvoiceNumber")
                drAplicado.Item("BalanceValue") = workRow(0).Item("BalanceValue")
                drAplicado.Item("BalanceId") = workRow(0).Item("BalanceId")
                drAplicado.Item("InvoiceId") = workRow(0).Item("InvoiceId")
                dsCartera.Tables(0).Rows.Add(drAplicado)

                Dim decAplic As Decimal
                decAplic = workRow(0).Item("ValorAplicado")
                workRow(0).Delete()
                decAplicado = decAplicado - decAplic
                Me.txtAplicado.Text = decAplicado

            End If

        End Sub

        Private Sub txtValAplica_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtValAplica.TextChanged

            If Me.txtValAplica.Text.Length > 0 Then

                Try
                    Format(CDec(txtValAplica.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtValAplica.Text = 0
                    Me.txtValAplica.Focus()
                End Try
            End If

        End Sub

        Private Sub txtValAplica_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValAplica.GotFocus

            Me.txtValAplica.SelectAll()

        End Sub

        Private Sub cmdAplicar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAplicar.Click

            Dim workRow() As DataRow

            workRow = dsCartera.Tables(0).Select("InvoiceId='" & _
               Me.grdBalance.Item(Me.grdBalance.CurrentCell.RowNumber, 3) & _
               "'")

            '31/07/2007 Se agrega validación de que no se aplique un valor mayor al saldo
            If CDec(workRow(0).Item("BalanceValue")) < CDec(txtValAplica.Text) Then
                MessageBox.Show("No puede aplicar un valor mayor al saldo", "Pago factura proveedor", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.txtValAplica.Focus()
                Exit Sub
            End If

            Dim drAplicado As DataRow
            drAplicado = dsAplicado.Tables(0).NewRow()
            drAplicado.Item("InvoiceNumber") = workRow(0).Item("InvoiceNumber")
            drAplicado.Item("BalanceValue") = workRow(0).Item("BalanceValue")
            drAplicado.Item("ValorAplicado") = Me.txtValAplica.Text
            drAplicado.Item("BalanceId") = workRow(0).Item("BalanceId")
            drAplicado.Item("InvoiceId") = workRow(0).Item("InvoiceId")
            drAplicado.Item("Usuario") = gstrUsuario
            dsAplicado.Tables(0).Rows.Add(drAplicado)

            workRow(0).Delete()

            decAplicado = decAplicado + Me.txtValAplica.Text
            Me.grpAplica.Visible = False
            Me.txtAplicado.Text = decAplicado

        End Sub

        Private Sub txtAplicado_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAplicado.TextChanged

            If Me.txtAplicado.Text.Length > 0 Then

                Try
                    Me.txtAplicado.Text = Format(CDec(txtAplicado.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtAplicado.Text = 0
                    Me.txtAplicado.Focus()
                End Try
            End If

        End Sub

        Private Sub txtValAplica_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValAplica.LostFocus

            Me.txtValAplica.Text = Format(CDec(Me.txtValAplica.Text), "###,###,###.00")

        End Sub

        Private Sub cmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSalir.Click
            Me.Close()
        End Sub

    End Class
End Namespace

