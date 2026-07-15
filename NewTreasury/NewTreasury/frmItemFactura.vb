Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace NewTreasury
    Public Class frmItemFactura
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
        Friend WithEvents grpAplica As System.Windows.Forms.GroupBox
        Friend WithEvents txtValAplica As System.Windows.Forms.TextBox
        Friend WithEvents cmdAplicar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblMoneda As System.Windows.Forms.Label
        Friend WithEvents cmdSalir As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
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
            Me.grdBalance = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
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
            Me.txtProveedor.Location = New System.Drawing.Point(89, 9)
            Me.txtProveedor.Name = "txtProveedor"
            Me.txtProveedor.Size = New System.Drawing.Size(726, 22)
            Me.txtProveedor.TabIndex = 0
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(14, 13)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(68, 26)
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
            Me.GroupBox1.Location = New System.Drawing.Point(4, 32)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(811, 333)
            Me.GroupBox1.TabIndex = 4
            Me.GroupBox1.TabStop = False
            '
            'grpAplica
            '
            Me.grpAplica.Controls.Add(Me.lblMoneda)
            Me.grpAplica.Controls.Add(Me.cmdAplicar)
            Me.grpAplica.Controls.Add(Me.txtValAplica)
            Me.grpAplica.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.grpAplica.Location = New System.Drawing.Point(342, 99)
            Me.grpAplica.Name = "grpAplica"
            Me.grpAplica.Size = New System.Drawing.Size(272, 111)
            Me.grpAplica.TabIndex = 7
            Me.grpAplica.TabStop = False
            Me.grpAplica.Text = "Valor a aplicar"
            Me.grpAplica.Visible = False
            '
            'lblMoneda
            '
            Me.lblMoneda.AutoSize = True
            Me.lblMoneda.Location = New System.Drawing.Point(233, 40)
            Me.lblMoneda.Name = "lblMoneda"
            Me.lblMoneda.Size = New System.Drawing.Size(0, 17)
            Me.lblMoneda.TabIndex = 2
            '
            'cmdAplicar
            '
            Me.cmdAplicar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdAplicar.Location = New System.Drawing.Point(127, 75)
            Me.cmdAplicar.Name = "cmdAplicar"
            Me.cmdAplicar.Size = New System.Drawing.Size(90, 27)
            Me.cmdAplicar.TabIndex = 1
            Me.cmdAplicar.Text = "Aplicar"
            '
            'txtValAplica
            '
            Me.txtValAplica.Location = New System.Drawing.Point(19, 37)
            Me.txtValAplica.Name = "txtValAplica"
            Me.txtValAplica.Size = New System.Drawing.Size(198, 23)
            Me.txtValAplica.TabIndex = 0
            Me.txtValAplica.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'cmdIzquierda
            '
            Me.cmdIzquierda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdIzquierda.Location = New System.Drawing.Point(428, 175)
            Me.cmdIzquierda.Name = "cmdIzquierda"
            Me.cmdIzquierda.Size = New System.Drawing.Size(39, 35)
            Me.cmdIzquierda.TabIndex = 6
            Me.cmdIzquierda.Text = "<<"
            '
            'cmdDerecha
            '
            Me.cmdDerecha.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdDerecha.Location = New System.Drawing.Point(428, 134)
            Me.cmdDerecha.Name = "cmdDerecha"
            Me.cmdDerecha.Size = New System.Drawing.Size(39, 34)
            Me.cmdDerecha.TabIndex = 5
            Me.cmdDerecha.Text = ">>"
            '
            'grdAplicada
            '
            Me.grdAplicada.AllowSorting = False
            Me.grdAplicada.CaptionText = "Facturas  Aplicadas"
            Me.grdAplicada.DataMember = ""
            Me.grdAplicada.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdAplicada.Location = New System.Drawing.Point(474, 18)
            Me.grdAplicada.Name = "grdAplicada"
            Me.grdAplicada.Size = New System.Drawing.Size(330, 305)
            Me.grdAplicada.TabIndex = 4
            Me.grdAplicada.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdAplicada
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8})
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
            Me.DataGridTextBoxColumn6.HeaderText = "Aplicado"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Producto"
            Me.DataGridTextBoxColumn7.Width = 75
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Id"
            Me.DataGridTextBoxColumn8.Width = 0
            '
            'grdBalance
            '
            Me.grdBalance.CaptionText = "Facturas "
            Me.grdBalance.DataMember = ""
            Me.grdBalance.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdBalance.Location = New System.Drawing.Point(10, 18)
            Me.grdBalance.Name = "grdBalance"
            Me.grdBalance.Size = New System.Drawing.Size(412, 305)
            Me.grdBalance.TabIndex = 3
            Me.grdBalance.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdBalance
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn9})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Factura"
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Cliente"
            Me.DataGridTextBoxColumn10.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Producto"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn2.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Tarifa"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn4.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Valor total"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = "dd/MM/yyyy"
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn11.Width = 75
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Id"
            Me.DataGridTextBoxColumn12.Width = 0
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Voucher"
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'txtAplicado
            '
            Me.txtAplicado.Enabled = False
            Me.txtAplicado.Location = New System.Drawing.Point(635, 378)
            Me.txtAplicado.Name = "txtAplicado"
            Me.txtAplicado.Size = New System.Drawing.Size(173, 22)
            Me.txtAplicado.TabIndex = 5
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(528, 382)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(96, 18)
            Me.Label2.TabIndex = 6
            Me.Label2.Text = "Total Aplicado"
            '
            'cmdSalir
            '
            Me.cmdSalir.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.cmdSalir.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdSalir.Location = New System.Drawing.Point(4, 376)
            Me.cmdSalir.Name = "cmdSalir"
            Me.cmdSalir.Size = New System.Drawing.Size(90, 27)
            Me.cmdSalir.TabIndex = 7
            Me.cmdSalir.Text = "Salir"
            '
            'frmItemFactura
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.CancelButton = Me.cmdSalir
            Me.ClientSize = New System.Drawing.Size(856, 448)
            Me.ControlBox = False
            Me.Controls.Add(Me.cmdSalir)
            Me.Controls.Add(Me.Label2)
            Me.Controls.Add(Me.txtAplicado)
            Me.Controls.Add(Me.txtProveedor)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.Label1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmItemFactura"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Aplicación Facturas de Venta"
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
        Public dsComision As DataSet
        Public strMoneda As String
        Private decAplicado As Decimal

        Private Sub frmItemFactura_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Me.txtProveedor.Text = Me.strProveedor
            Me.lblMoneda.Text = Me.strMoneda

            If dsAplicado Is Nothing Then

                dsAplicado = New DataSet
                Dim tblReaded As New DataTable("Aplicado")
                tblReaded.Columns.Add("factura", System.Type.GetType("System.String"))
                tblReaded.Columns.Add("cliente", System.Type.GetType("System.String"))
                tblReaded.Columns.Add("producto", System.Type.GetType("System.String"))
                tblReaded.Columns.Add("tarifa", System.Type.GetType("System.Decimal"))
                tblReaded.Columns.Add("total", System.Type.GetType("System.Decimal"))
                tblReaded.Columns.Add("fecha", System.Type.GetType("System.DateTime"))
                tblReaded.Columns.Add("ValorAplicado", System.Type.GetType("System.Decimal"))
                tblReaded.Columns.Add("Id", System.Type.GetType("System.Int32"))
                tblReaded.Columns.Add("usuario", System.Type.GetType("System.String"))
                tblReaded.Columns.Add("AmadeusValidationValue", System.Type.GetType("System.String"))

                dsAplicado.Tables.Add(tblReaded)

                decAplicado = 0

            ElseIf dsAplicado.Tables.Count = 0 Then

                Dim tblReaded As New DataTable("Aplicado")
                tblReaded.Columns.Add("factura", System.Type.GetType("System.String"))
                tblReaded.Columns.Add("cliente", System.Type.GetType("System.String"))
                tblReaded.Columns.Add("producto", System.Type.GetType("System.String"))
                tblReaded.Columns.Add("tarifa", System.Type.GetType("System.Decimal"))
                tblReaded.Columns.Add("total", System.Type.GetType("System.Decimal"))
                tblReaded.Columns.Add("fecha", System.Type.GetType("System.DateTime"))
                tblReaded.Columns.Add("ValorAplicado", System.Type.GetType("System.Decimal"))
                tblReaded.Columns.Add("Id", System.Type.GetType("System.Int32"))
                tblReaded.Columns.Add("usuario", System.Type.GetType("System.String"))
                tblReaded.Columns.Add("AmadeusValidationValue", System.Type.GetType("System.String"))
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
            Me.grdBalance.TableStyles(0).GridColumnStyles(0).MappingName = "factura"
            Me.grdBalance.TableStyles(0).GridColumnStyles(1).MappingName = "cliente"
            Me.grdBalance.TableStyles(0).GridColumnStyles(2).MappingName = "producto"
            Me.grdBalance.TableStyles(0).GridColumnStyles(3).MappingName = "tarifa"
            Me.grdBalance.TableStyles(0).GridColumnStyles(4).MappingName = "total"
            Me.grdBalance.TableStyles(0).GridColumnStyles(5).MappingName = "fecha"
            Me.grdBalance.TableStyles(0).GridColumnStyles(6).MappingName = "id"
            Me.grdBalance.TableStyles(0).GridColumnStyles(7).MappingName = "AmadeusValidationValue"

            Me.grdAplicada.DataSource = dsAplicado.Tables(0)
            Me.grdAplicada.TableStyles(0).MappingName = dsAplicado.Tables(0).TableName
            Me.grdAplicada.TableStyles(0).GridColumnStyles(0).MappingName = "factura"
            Me.grdAplicada.TableStyles(0).GridColumnStyles(1).MappingName = "ValorAplicado"
            Me.grdAplicada.TableStyles(0).GridColumnStyles(2).MappingName = "producto"
            Me.grdAplicada.TableStyles(0).GridColumnStyles(3).MappingName = "Id"

        End Sub

        Private Sub cmdDerecha_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDerecha.Click

            If dsCartera.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No existe factura para seleccionar", _
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                Me.txtValAplica.Text = Me.grdBalance.Item(Me.grdBalance.CurrentCell.RowNumber, 4)
                Me.txtValAplica.Text = Format(CDec(Me.txtValAplica.Text), "###,###,###.00")
                Me.grpAplica.Visible = True
                Me.txtValAplica.Focus()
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

        Private Sub cmdIzquierda_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdIzquierda.Click

            If dsAplicado.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No existe factura aplicada", _
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                Dim workRow() As DataRow
                workRow = dsAplicado.Tables(0).Select("Id='" & _
                   Me.grdAplicada.Item(Me.grdAplicada.CurrentCell.RowNumber, 3) & _
                   "'")
                Dim drAplicado As DataRow
                drAplicado = dsCartera.Tables(0).NewRow()
                drAplicado.Item("factura") = workRow(0).Item("factura")
                drAplicado.Item("cliente") = workRow(0).Item("cliente")
                drAplicado.Item("producto") = workRow(0).Item("producto")
                drAplicado.Item("tarifa") = workRow(0).Item("tarifa")
                drAplicado.Item("total") = workRow(0).Item("total")
                drAplicado.Item("fecha") = workRow(0).Item("fecha")
                drAplicado.Item("id") = workRow(0).Item("id")
                drAplicado.Item("AmadeusValidationValue") = workRow(0).Item("AmadeusValidationValue")
                dsCartera.Tables(0).Rows.Add(drAplicado)
                ' eliminamos los registros en dsComision
                Dim workRow1() As DataRow
                workRow1 = dsComision.Tables(0).Select("Id='" & _
                   workRow(0).Item("id") & "'")
                Dim n As Integer
                For n = 0 To workRow1.Length - 1
                    workRow1(n).Delete()
                Next
                Dim workRow2() As DataRow
                workRow2 = dsComision.Tables(1).Select("Id='" & _
                   workRow(0).Item("id") & "'")

                For n = 0 To workRow2.Length - 1
                    workRow2(n).Delete()
                Next

                Dim decAplic As Decimal
                decAplic = workRow(0).Item("ValorAplicado")
                workRow(0).Delete()
                decAplicado = decAplicado - decAplic
                Me.txtAplicado.Text = decAplicado

            End If

        End Sub

        Private Sub cmdAplicar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAplicar.Click
            Dim workRow() As DataRow

            workRow = dsCartera.Tables(0).Select("Id='" & _
               Me.grdBalance.Item(Me.grdBalance.CurrentCell.RowNumber, 6) & _
               "'")

            If CDec(workRow(0).Item("total")) < CDec(Me.txtValAplica.Text) Then
                MessageBox.Show("No se puede aplicar un mayor valor al de la factura", "Cuentas por pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.txtAplicado.Focus()
                Exit Sub
            End If

            Dim drAplicado As DataRow
            drAplicado = dsAplicado.Tables(0).NewRow()

            drAplicado.Item("factura") = workRow(0).Item("factura")
            drAplicado.Item("cliente") = workRow(0).Item("cliente")
            drAplicado.Item("ValorAplicado") = Me.txtValAplica.Text
            drAplicado.Item("producto") = workRow(0).Item("producto")
            drAplicado.Item("tarifa") = workRow(0).Item("tarifa")
            'drAplicado.Item("total") = workRow(0).Item("total")
            drAplicado.Item("total") = Me.txtValAplica.Text
            drAplicado.Item("fecha") = workRow(0).Item("fecha")
            drAplicado.Item("id") = workRow(0).Item("id")
            drAplicado.Item("Usuario") = gstrUsuario
            drAplicado.Item("AmadeusValidationValue") = workRow(0).Item("AmadeusValidationValue")

            ' agregar comision
            If MessageBox.Show("Desea agregar comisión ", _
                "CXP", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then

                Dim objfrmCom As frmComisionCXP
                objfrmCom = New frmComisionCXP
                objfrmCom.intId = workRow(0).Item("id")
                objfrmCom.decAplicado = Me.txtValAplica.Text

                objfrmCom.ShowDialog()

                '''''''''''''''''''''''''''''''
                Dim row As DataRow
                For Each row In objfrmCom.dsComision.Tables("Comision").Rows

                    If Not row.RowState = DataRowState.Deleted Then
                        Me.dsComision.Tables("Comision").ImportRow(row)
                    End If
                    ' ajustamos el valor del aplicado
                    'drAplicado.Item("total") = row.Item("valor")
                    drAplicado.Item("ValorAplicado") = objfrmCom.decAplicado
                Next
                Dim row1 As DataRow
                For Each row1 In objfrmCom.dsComision.Tables("Impuesto").Rows
                    If Not row1.RowState = DataRowState.Deleted Then
                        Me.dsComision.Tables("Impuesto").ImportRow(row1)
                    End If
                Next
                objfrmCom = Nothing
                decAplicado = decAplicado + drAplicado.Item("total")
            Else
                decAplicado = decAplicado + Me.txtValAplica.Text
            End If
            dsAplicado.Tables(0).Rows.Add(drAplicado)
            workRow(0).Delete()
            workRow = Nothing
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
