Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmBillDeposits
        'Inherits IntegraMenuUserC.IntegraForm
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
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtValuetoApply As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dtgDeposits As System.Windows.Forms.DataGrid
        Friend WithEvents cboDeposits As System.Windows.Forms.ComboBox
        Friend WithEvents cmdAddDeposit As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox1 As GroupBox

        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cmdok = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtValuetoApply = New System.Windows.Forms.TextBox()
        Me.dtgDeposits = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.cboDeposits = New System.Windows.Forms.ComboBox()
        Me.cmdAddDeposit = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtValue = New System.Windows.Forms.TextBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        CType(Me.dtgDeposits,System.ComponentModel.ISupportInitialize).BeginInit
        Me.GroupBox1.SuspendLayout
        Me.SuspendLayout
        '
        'cmdCancel
        '
        Me.cmdCancel.Location = New System.Drawing.Point(854, 279)
        Me.cmdCancel.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdCancel.Name = "cmdCancel"
        Me.cmdCancel.Size = New System.Drawing.Size(163, 46)
        Me.cmdCancel.TabIndex = 5
        Me.cmdCancel.Text = "Cancelar"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(849, 145)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(207, 26)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Valor Total a Aplicar"
        '
        'cmdok
        '
        Me.cmdok.Location = New System.Drawing.Point(854, 221)
        Me.cmdok.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdok.Name = "cmdok"
        Me.cmdok.Size = New System.Drawing.Size(163, 46)
        Me.cmdok.TabIndex = 6
        Me.cmdok.Text = "Aceptar"
        '
        'txtValuetoApply
        '
        Me.txtValuetoApply.Enabled = false
        Me.txtValuetoApply.Location = New System.Drawing.Point(849, 177)
        Me.txtValuetoApply.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtValuetoApply.Name = "txtValuetoApply"
        Me.txtValuetoApply.ReadOnly = true
        Me.txtValuetoApply.Size = New System.Drawing.Size(169, 32)
        Me.txtValuetoApply.TabIndex = 4
        '
        'dtgDeposits
        '
        Me.dtgDeposits.AllowNavigation = false
        Me.dtgDeposits.CaptionText = "Depositos Aplicados"
        Me.dtgDeposits.DataMember = ""
        Me.dtgDeposits.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.dtgDeposits.Location = New System.Drawing.Point(26, 136)
        Me.dtgDeposits.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.dtgDeposits.Name = "dtgDeposits"
        Me.dtgDeposits.Size = New System.Drawing.Size(809, 320)
        Me.dtgDeposits.TabIndex = 15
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
        Me.DataGridTextBoxColumn1.ReadOnly = true
        Me.DataGridTextBoxColumn1.Width = 75
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Aplicado"
        Me.DataGridTextBoxColumn4.ReadOnly = true
        Me.DataGridTextBoxColumn4.Width = 150
        '
        'cboDeposits
        '
        Me.cboDeposits.Location = New System.Drawing.Point(16, 40)
        Me.cboDeposits.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboDeposits.Name = "cboDeposits"
        Me.cboDeposits.Size = New System.Drawing.Size(442, 34)
        Me.cboDeposits.TabIndex = 1
        Me.cboDeposits.Text = "ComboBox1"
        '
        'cmdAddDeposit
        '
        Me.cmdAddDeposit.Location = New System.Drawing.Point(672, 78)
        Me.cmdAddDeposit.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdAddDeposit.Name = "cmdAddDeposit"
        Me.cmdAddDeposit.Size = New System.Drawing.Size(163, 46)
        Me.cmdAddDeposit.TabIndex = 3
        Me.cmdAddDeposit.Text = "Agregar"
        '
        'txtValue
        '
        Me.txtValue.Location = New System.Drawing.Point(622, 40)
        Me.txtValue.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtValue.Name = "txtValue"
        Me.txtValue.Size = New System.Drawing.Size(213, 32)
        Me.txtValue.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(472, 40)
        Me.Label2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(136, 26)
        Me.Label2.TabIndex = 20
        Me.Label2.Text = "Valor Aplicar"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.cmdCancel)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtValue)
        Me.GroupBox1.Controls.Add(Me.cmdok)
        Me.GroupBox1.Controls.Add(Me.txtValuetoApply)
        Me.GroupBox1.Controls.Add(Me.dtgDeposits)
        Me.GroupBox1.Controls.Add(Me.cmdAddDeposit)
        Me.GroupBox1.Controls.Add(Me.cboDeposits)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(0, 75)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1098, 483)
        Me.GroupBox1.TabIndex = 21
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Depositos existentes"
        '
        'frmBillDeposits
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.ClientSize = New System.Drawing.Size(1098, 558)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmBillDeposits"
        Me.Text = "Depositos de Clientes"
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        CType(Me.dtgDeposits,System.ComponentModel.ISupportInitialize).EndInit
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Public dsDeposits As DataSet
        Private DEPOSITSTABLE As Integer = 2
        Public dtDepositsApplied As DataTable
        Public OK As Boolean
        Public TotalCashValue As Decimal
        Public CoinIataCode As String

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

            ocolumn = New DataColumn
            ocolumn.DataType = System.Type.GetType("System.String")
            ocolumn.ColumnName = "TravelAgencyBranchId"
            dtDepositsApplied.Columns.Add(ocolumn)

        End Sub

        Private Sub frmBillDeposits_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivatedEdition()
            gTlbDeActivateNavigation()
            CreateDataTable()
            cboDeposits.DisplayMember = "Display"
            cboDeposits.ValueMember = "ID"
            'filtrar solo depositos del mismo iata coin
            Dim DataCoin As New DataView(dsDeposits.Tables(DEPOSITSTABLE), "COINIATACode='" & Me.CoinIataCode & "'", dsDeposits.Tables(DEPOSITSTABLE).Columns(2).ToString, DataViewRowState.CurrentRows)

            cboDeposits.DataSource = DataCoin

            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
            Me.OK = False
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

        Private Sub frmBillDeposits_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub cboDeposits_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboDeposits.SelectedIndexChanged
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

            drs = dsDeposits.Tables(2).Select("ID=" & cboDeposits.SelectedValue)

            DepositValueById = drs(0).Item("Saldo")

            If IsNumeric(txtValue.Text) Then
                If CDec(txtValue.Text) > DepositValueById Then
                    MessageBox.Show("El valor aplicar supera el valor del deposito seleccionado ", "Depositos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    'epiraneque 15/09/2006 Control vr depósito mayor que valor factura
                    cmdok.Enabled = False
                    Exit Sub

                Else
                    If Not cmdok.Enabled Then cmdok.Enabled = True
                End If

                If Not ValidateAppliedDeposits(cboDeposits.SelectedValue) Then 'yA FUE APLICADO
                    If CDec(txtValue.Text) <= Me.TotalCashValue - CalculateAppliedDeposits() Then
                        dr = dtDepositsApplied.NewRow()

                        dr.Item("ID") = cboDeposits.SelectedValue
                        dr.Item("Value") = CDec(txtValue.Text)
                        dr.Item("Document") = cboDeposits.Text
                        dr.Item("TravelAgencyBranchId") = gintTravelAgencyBranchID
                        dtDepositsApplied.Rows.Add(dr)
                        txtValue.Text = "0.00"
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

        Private Sub txtValue_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValue.Leave
            Me.txtValue.Text = Format(CDec(Me.txtValue.Text), "###,###,###,###.00")
        End Sub
    End Class
End Namespace

