Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmSecondTicket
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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents dgSecondTicket As System.Windows.Forms.DataGrid
        Friend WithEvents cmdDelete As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAdd As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCoupon As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents txtTicket As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtTicket = New System.Windows.Forms.TextBox()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.dgSecondTicket = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cmdDelete = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdAdd = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtCoupon = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdok = New IntegraMenuUserC.uscIntegraBoton()
            CType(Me.dgSecondTicket, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(154, 28)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(86, 18)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Valor"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(19, 28)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(87, 18)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Boleto"
            '
            'txtTicket
            '
            Me.txtTicket.Location = New System.Drawing.Point(19, 46)
            Me.txtTicket.Name = "txtTicket"
            Me.txtTicket.Size = New System.Drawing.Size(115, 22)
            Me.txtTicket.TabIndex = 2
            '
            'txtValue
            '
            Me.txtValue.Location = New System.Drawing.Point(154, 46)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(105, 22)
            Me.txtValue.TabIndex = 3
            '
            'dgSecondTicket
            '
            Me.dgSecondTicket.AllowNavigation = False
            Me.dgSecondTicket.AllowSorting = False
            Me.dgSecondTicket.DataMember = ""
            Me.dgSecondTicket.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dgSecondTicket.Location = New System.Drawing.Point(19, 129)
            Me.dgSecondTicket.Name = "dgSecondTicket"
            Me.dgSecondTicket.ReadOnly = True
            Me.dgSecondTicket.Size = New System.Drawing.Size(355, 111)
            Me.dgSecondTicket.TabIndex = 7
            Me.dgSecondTicket.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.AllowSorting = False
            Me.DataGridTableStyle1.DataGrid = Me.dgSecondTicket
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "FileDetail"
            Me.DataGridTextBoxColumn4.Width = 0
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Boleto"
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Valor"
            Me.DataGridTextBoxColumn2.NullText = "No Aplica"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Cupones"
            Me.DataGridTextBoxColumn3.NullText = "No Aplica"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'cmdDelete
            '
            Me.cmdDelete.Location = New System.Drawing.Point(187, 83)
            Me.cmdDelete.Name = "cmdDelete"
            Me.cmdDelete.Size = New System.Drawing.Size(90, 24)
            Me.cmdDelete.TabIndex = 5
            Me.cmdDelete.Text = "Eliminar"
            '
            'cmdAdd
            '
            Me.cmdAdd.Location = New System.Drawing.Point(284, 83)
            Me.cmdAdd.Name = "cmdAdd"
            Me.cmdAdd.Size = New System.Drawing.Size(90, 24)
            Me.cmdAdd.TabIndex = 6
            Me.cmdAdd.Text = "Agregar"
            '
            'txtCoupon
            '
            Me.txtCoupon.Location = New System.Drawing.Point(278, 46)
            Me.txtCoupon.Name = "txtCoupon"
            Me.txtCoupon.Size = New System.Drawing.Size(96, 22)
            Me.txtCoupon.TabIndex = 4
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(278, 28)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(77, 18)
            Me.Label3.TabIndex = 8
            Me.Label3.Text = "Cupones"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.txtValue)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.cmdAdd)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.txtTicket)
            Me.GroupBox1.Controls.Add(Me.dgSecondTicket)
            Me.GroupBox1.Controls.Add(Me.txtCoupon)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.cmdDelete)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(394, 250)
            Me.GroupBox1.TabIndex = 9
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Datos del segundo Boleto"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(19, 111)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(192, 18)
            Me.Label4.TabIndex = 9
            Me.Label4.Text = "Boletos asociados"
            '
            'cmdCancel
            '
            Me.cmdCancel.Location = New System.Drawing.Point(271, 268)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(106, 26)
            Me.cmdCancel.TabIndex = 8
            Me.cmdCancel.Text = "Cancelar"
            '
            'cmdok
            '
            Me.cmdok.Location = New System.Drawing.Point(158, 268)
            Me.cmdok.Name = "cmdok"
            Me.cmdok.Size = New System.Drawing.Size(106, 26)
            Me.cmdok.TabIndex = 9
            Me.cmdok.Text = "Aceptar"
            '
            'frmSecondTicket
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(452, 323)
            Me.Controls.Add(Me.cmdok)
            Me.Controls.Add(Me.cmdCancel)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmSecondTicket"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Agregar Boletos"
            CType(Me.dgSecondTicket, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Public bConjunction As Boolean
        Private dtSecondTicket As Billing.dsTravelFile.SecondTicketDataTable
        Public FileDetailId As Integer

        Public Function MapDataTable(ByRef TableSecondTicket As DataTable)
            If TableSecondTicket.GetType.FullName = "Billing.dsTravelFile+SecondTicketDataTable" Then
                dtSecondTicket = TableSecondTicket
            Else
                dtSecondTicket = TableSecondTicket
            End If
        End Function

        Private Sub frmSecondTicket_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            PopulateGrid()

            If bConjunction Then
                txtCoupon.Enabled = False
                txtValue.ReadOnly = True
                txtValue.Text = "0"
            Else
                txtCoupon.Enabled = True
                txtValue.ReadOnly = False
                txtValue.Text = ""
            End If
        End Sub

        Private Sub cmdAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdd.Click
            Dim dr As DataRow
            If Len(txtTicket.Text) > 0 Then

                dr = dtSecondTicket.NewRow
                dr.Item("FileDetailid") = FileDetailId
                dr.Item("Element") = FileDetailId
                dr.Item("TicketNumber") = txtTicket.Text

                If Not bConjunction Then
                    dr.Item("TicketValue") = txtValue.Text
                    dr.Item("CouponNumber") = txtCoupon.Text
                End If
                dtSecondTicket.AddSecondTicketRow(dr)
                Call PopulateGrid()
            End If

        End Sub
        Public Sub PopulateGrid()
            Dim dvCheckedTicket As New DataView(dtSecondTicket, "FileDetailId=" & FileDetailId, "", DataViewRowState.CurrentRows)

            If Not IsNothing(dtSecondTicket) Then
                With dgSecondTicket.TableStyles(0)
                    .MappingName = dtSecondTicket.TableName
                    .GridColumnStyles(0).MappingName = "FileDetailId"
                    .GridColumnStyles(1).MappingName = "TicketNumber"
                    .GridColumnStyles(2).MappingName = "TicketValue"
                    .GridColumnStyles(3).MappingName = "CouponNumber"

                End With
                dgSecondTicket.DataSource = dvCheckedTicket
            End If

        End Sub

        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
            Dim drs() As DataRow
            Dim i As Integer

            drs = dtSecondTicket.Select("FileDetailId=" & FileDetailId)

            If drs.GetLength(0) > 0 Then
                For i = 0 To drs.GetLength(0) - 1
                    dtSecondTicket.RemoveSecondTicketRow(drs(i))
                Next
            End If
            Me.Hide()

        End Sub

        Private Sub cmdok_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdok.Click
            If dgSecondTicket.VisibleRowCount < 1 Then
                MessageBox.Show("No hay ningun dato de Tiquete a Revisar. Verifique", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If

            Me.Hide()
        End Sub

        Private Sub txtValue_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtValue.TextChanged

        End Sub

        Private Sub txtValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValue.LostFocus
            If IsNumeric(txtValue.Text) Then
                txtValue.Text = Format(CDec(txtValue.Text), "###,###,###.00")
            End If
        End Sub

        Private Sub txtValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValue.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtCoupon_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtCoupon.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub cmdDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDelete.Click
            Dim dr As DataRow
            Dim i As Integer

            dr = dtSecondTicket.Rows(dgSecondTicket.CurrentCell.RowNumber)
            dtSecondTicket.RemoveSecondTicketRow(dr)


        End Sub

    End Class
End Namespace

