Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace CXP_IO
    Public Class frmCxPDeposits
        ' Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF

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
        Friend WithEvents cmdCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtValuetoApply As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dtgDeposits As System.Windows.Forms.DataGrid
        Friend WithEvents cmdAddDeposit As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents lblDeposits As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cboDeposits As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCxPDeposits))
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.Label1 = New System.Windows.Forms.Label
            Me.cmdok = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtValuetoApply = New System.Windows.Forms.TextBox
            Me.dtgDeposits = New System.Windows.Forms.DataGrid
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.cmdAddDeposit = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtValue = New System.Windows.Forms.TextBox
            Me.lblDeposits = New System.Windows.Forms.Label
            Me.Label2 = New System.Windows.Forms.Label
            Me.cboDeposits = New System.Windows.Forms.ComboBox
            CType(Me.dtgDeposits, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
            'Me.imageList1.Images.SetKeyName(0, "add.png")
            'Me.imageList1.Images.SetKeyName(1, "back.png")
            'Me.imageList1.Images.SetKeyName(2, "cancel.png")
            'Me.imageList1.Images.SetKeyName(3, "delete.png")
            'Me.imageList1.Images.SetKeyName(4, "edit.png")
            'Me.imageList1.Images.SetKeyName(5, "i.png")
            'Me.imageList1.Images.SetKeyName(6, "next.png")
            'Me.imageList1.Images.SetKeyName(7, "play.png")
            'Me.imageList1.Images.SetKeyName(8, "save.png")
            'Me.imageList1.Images.SetKeyName(9, "search.png")
            'Me.imageList1.Images.SetKeyName(10, "settings.png")
            '
            'cmdCancel
            '
            Me.cmdCancel.Location = New System.Drawing.Point(301, 295)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(75, 23)
            Me.cmdCancel.TabIndex = 6
            Me.cmdCancel.Text = "Cancelar"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(5, 300)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(112, 16)
            Me.Label1.TabIndex = 2
            Me.Label1.Text = "Valor Total a Aplicar"
            '
            'cmdok
            '
            Me.cmdok.Location = New System.Drawing.Point(220, 295)
            Me.cmdok.Name = "cmdok"
            Me.cmdok.Size = New System.Drawing.Size(75, 23)
            Me.cmdok.TabIndex = 5
            Me.cmdok.Text = "Aceptar"
            '
            'txtValuetoApply
            '
            Me.txtValuetoApply.Location = New System.Drawing.Point(123, 297)
            Me.txtValuetoApply.Name = "txtValuetoApply"
            Me.txtValuetoApply.ReadOnly = True
            Me.txtValuetoApply.Size = New System.Drawing.Size(80, 20)
            Me.txtValuetoApply.TabIndex = 4
            '
            'dtgDeposits
            '
            Me.dtgDeposits.AllowNavigation = False
            Me.dtgDeposits.CaptionText = "Depositos Aplicados"
            Me.dtgDeposits.DataMember = ""
            Me.dtgDeposits.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgDeposits.Location = New System.Drawing.Point(8, 107)
            Me.dtgDeposits.Name = "dtgDeposits"
            Me.dtgDeposits.Size = New System.Drawing.Size(368, 185)
            Me.dtgDeposits.TabIndex = 3
            Me.dtgDeposits.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtgDeposits
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn4})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Codigo"
            Me.DataGridTextBoxColumn1.ReadOnly = True
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Aplicado"
            Me.DataGridTextBoxColumn4.Width = 150
            '
            'cmdAddDeposit
            '
            Me.cmdAddDeposit.Location = New System.Drawing.Point(301, 78)
            Me.cmdAddDeposit.Name = "cmdAddDeposit"
            Me.cmdAddDeposit.Size = New System.Drawing.Size(75, 23)
            Me.cmdAddDeposit.TabIndex = 2
            Me.cmdAddDeposit.Text = "Agregar"
            '
            'txtValue
            '
            Me.txtValue.Location = New System.Drawing.Point(190, 80)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(96, 20)
            Me.txtValue.TabIndex = 1
            '
            'lblDeposits
            '
            Me.lblDeposits.Location = New System.Drawing.Point(8, 60)
            Me.lblDeposits.Name = "lblDeposits"
            Me.lblDeposits.Size = New System.Drawing.Size(120, 16)
            Me.lblDeposits.TabIndex = 19
            Me.lblDeposits.Text = "Depositos Existentes"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(192, 60)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(72, 16)
            Me.Label2.TabIndex = 20
            Me.Label2.Text = "Valor Aplicar"
            '
            'cboDeposits
            '
            Me.cboDeposits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboDeposits.Location = New System.Drawing.Point(8, 80)
            Me.cboDeposits.Name = "cboDeposits"
            Me.cboDeposits.Size = New System.Drawing.Size(176, 21)
            Me.cboDeposits.TabIndex = 0
            '
            'frmCxPDeposits
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(384, 324)
            Me.Controls.Add(Me.cboDeposits)
            Me.Controls.Add(Me.Label2)
            Me.Controls.Add(Me.lblDeposits)
            Me.Controls.Add(Me.txtValue)
            Me.Controls.Add(Me.txtValuetoApply)
            Me.Controls.Add(Me.cmdAddDeposit)
            Me.Controls.Add(Me.dtgDeposits)
            Me.Controls.Add(Me.cmdok)
            Me.Controls.Add(Me.Label1)
            Me.Controls.Add(Me.cmdCancel)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmCxPDeposits"
            Me.Text = "Depositos de Clientes"
            Me.Controls.SetChildIndex(Me.cmdCancel, 0)
            Me.Controls.SetChildIndex(Me.Label1, 0)
            Me.Controls.SetChildIndex(Me.cmdok, 0)
            Me.Controls.SetChildIndex(Me.dtgDeposits, 0)
            Me.Controls.SetChildIndex(Me.cmdAddDeposit, 0)
            Me.Controls.SetChildIndex(Me.txtValuetoApply, 0)
            Me.Controls.SetChildIndex(Me.txtValue, 0)
            Me.Controls.SetChildIndex(Me.lblDeposits, 0)
            Me.Controls.SetChildIndex(Me.Label2, 0)
            Me.Controls.SetChildIndex(Me.cboDeposits, 0)
            CType(Me.dtgDeposits, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Public dsDeposits As DataSet
        Private DEPOSITSTABLE As Integer = 2
        Public dtDepositsApplied As DataTable
        Public OK As Boolean
        Public TotalCashValue As Decimal

        Private Sub CreateDataTable()
            Dim ocolumn As DataColumn
            dtDepositsApplied = New DataTable

            ocolumn = New DataColumn
            ocolumn.DataType = System.Type.GetType("System.Int64")
            ocolumn.ColumnName = "ID"
            dtDepositsApplied.Columns.Add(ocolumn)

            ocolumn = New DataColumn
            ocolumn.DataType = System.Type.GetType("System.Decimal")
            ocolumn.ColumnName = "Value"
            dtDepositsApplied.Columns.Add(ocolumn)

            ocolumn = New DataColumn
            ocolumn.DataType = System.Type.GetType("System.String")
            ocolumn.ColumnName = "Document"
            dtDepositsApplied.Columns.Add(ocolumn)

        End Sub

        Private Sub frmCxPDeposits_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivatedEdition()
            gTlbDeActivateNavigation()
            CreateDataTable()
            cboDeposits.DataSource = dsDeposits.Tables(0)
            cboDeposits.ValueMember = "ID"
            cboDeposits.DisplayMember = "Display"

            Me.txtValue.Text = Me.TotalCashValue

            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
            Me.Close()
        End Sub

#Region "Toolbar"
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero

                Case 1 'Anterior

                Case 2 'Siguiente

                Case 3 'Ultimo

                Case 4 ' Buscar

                Case 5 'Nuevo

                Case 6 'Editar

                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer

                Case 9 'Borrar

                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub
        Private Sub SaveItem()

        End Sub
#End Region

        Private Sub frmCxPDeposits_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub cboDeposits_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim dr() As DataRow
            Dim ActualAppliedDeposits As Decimal

            ActualAppliedDeposits = CalculateAppliedDeposits()

            dr = dsDeposits.Tables(DEPOSITSTABLE).Select("ID=" & cboDeposits.SelectedValue)

            If dr(0).Item("Saldo") > Me.TotalCashValue - ActualAppliedDeposits Then
                txtValue.Text = Format(Me.TotalCashValue - ActualAppliedDeposits, "###,###,###,###.00")
            Else
                txtValue.Text = Format(dr(0).Item("Saldo"), "###,###,###,###.00")
            End If
        End Sub

        Private Function CalculateAppliedDeposits() As Decimal
            Dim dr As DataRow
            Dim AppliedDeposits As Decimal

            For Each dr In dtDepositsApplied.Rows
                AppliedDeposits = AppliedDeposits + dr.Item("Value")
            Next
            txtValuetoApply.Text = Format(AppliedDeposits, "###,###,###.00")
            Return AppliedDeposits
        End Function

        Private Function ValidateAppliedDeposits(ByVal DepositId As Integer) As Boolean
            Dim dr() As DataRow
            dr = dtDepositsApplied.Select("ID=" & DepositId)
            If dr.GetLength(0) > 0 Then
                Return True
            Else
                Return False
            End If

        End Function

        Private Sub cmdAddDeposit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddDeposit.Click
            Dim dr As DataRow
            Dim result As Windows.Forms.DialogResult
            Dim DepositValueById As Decimal
            Dim drs() As DataRow

            drs = dsDeposits.Tables(0).Select("ID=" & cboDeposits.SelectedValue)

            DepositValueById = drs(0).Item("Saldo")

            If IsNumeric(txtValue.Text) Then
                If CDec(txtValue.Text) > DepositValueById Then
                    MessageBox.Show("El valor aplicar supera el valor del deposito seleccionado ", "Depositos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If Not ValidateAppliedDeposits(cboDeposits.SelectedValue) Then 'yA FUE APLICADO
                    If CDec(txtValue.Text) <= Me.TotalCashValue - CalculateAppliedDeposits() Then
                        dr = dtDepositsApplied.NewRow()
                        dr.Item("ID") = cboDeposits.SelectedValue
                        dr.Item("Value") = CDec(txtValue.Text)
                        dtDepositsApplied.Rows.Add(dr)
                        txtValue.Text = ""
                    Else
                        MessageBox.Show("El total de depositos supera el total de pagos en efectivo de la factura", "Depositos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                Else ' El deposito ya esta aplicado
                    result = MessageBox.Show("El deposito seleccionado ya esta aplicado a la factura actual" & _
                      vbNewLine & "Desea reemplarzarlo?", "Aplicar Depositos", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    If result = DialogResult.Yes Then

                        drs = dtDepositsApplied.Select("ID=" & cboDeposits.SelectedValue)

                        DepositValueById = drs(0).Item("Value")
                        'Valido que el nuevo valor no supere el total de pagos en efectivo
                        If CDec(txtValue.Text) <= Me.TotalCashValue - (CalculateAppliedDeposits() - DepositValueById) Then
                            drs(0).Item("Value") = CDec(txtValue.Text)
                            txtValue.Text = ""
                        Else
                            MessageBox.Show("El total de depositos supera el total de pagos en efectivo de la factura", "Depositos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End If
                End If
            End If
            PopulateAppliedDeposit()
        End Sub
        Private Sub PopulateAppliedDeposit()
            dtgDeposits.DataSource = dtDepositsApplied
            With dtgDeposits.TableStyles(0)
                .MappingName = dtDepositsApplied.TableName
                .GridColumnStyles(0).MappingName = "ID"
                .GridColumnStyles(1).MappingName = "Value"
            End With
            CalculateAppliedDeposits()
        End Sub

        Private Sub cmdok_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdok.Click
            Me.OK = True
            Me.Hide()
        End Sub
    End Class
End Namespace

