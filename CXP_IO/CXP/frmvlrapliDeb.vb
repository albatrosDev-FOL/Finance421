Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace CXP_IO
    Public Class frmvlrapliDeb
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
        Friend WithEvents lblInvoice As System.Windows.Forms.Label
        Friend WithEvents txtInvoice As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtValueNote As System.Windows.Forms.TextBox
        Friend WithEvents btnCancelValue As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents BtnSaveValue As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtVlrParcial As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.lblInvoice = New IntegraMenuUserC.uscLabel()
            Me.txtInvoice = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtVlrParcial = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtValueNote = New System.Windows.Forms.TextBox()
            Me.btnCancelValue = New IntegraMenuUserC.uscIntegraBoton()
            Me.BtnSaveValue = New IntegraMenuUserC.uscIntegraBoton()
            Me.SuspendLayout()
            '
            'lblInvoice
            '
            Me.lblInvoice.Location = New System.Drawing.Point(8, 37)
            Me.lblInvoice.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblInvoice.Name = "lblInvoice"
            Me.lblInvoice.Size = New System.Drawing.Size(124, 20)
            Me.lblInvoice.TabIndex = 5
            Me.lblInvoice.Text = "Factura No:"
            '
            'txtInvoice
            '
            Me.txtInvoice.Location = New System.Drawing.Point(158, 37)
            Me.txtInvoice.Margin = New System.Windows.Forms.Padding(2)
            Me.txtInvoice.Name = "txtInvoice"
            Me.txtInvoice.ReadOnly = True
            Me.txtInvoice.Size = New System.Drawing.Size(66, 20)
            Me.txtInvoice.TabIndex = 6
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(8, 62)
            Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(141, 20)
            Me.Label1.TabIndex = 7
            Me.Label1.Text = "Cuanto Aplica ?"
            '
            'txtVlrParcial
            '
            Me.txtVlrParcial.Location = New System.Drawing.Point(158, 61)
            Me.txtVlrParcial.Margin = New System.Windows.Forms.Padding(2)
            Me.txtVlrParcial.Name = "txtVlrParcial"
            Me.txtVlrParcial.Size = New System.Drawing.Size(66, 20)
            Me.txtVlrParcial.TabIndex = 0
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(8, 11)
            Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(124, 20)
            Me.Label2.TabIndex = 3
            Me.Label2.Text = "Valor Nota :"
            '
            'txtValueNote
            '
            Me.txtValueNote.Location = New System.Drawing.Point(158, 13)
            Me.txtValueNote.Margin = New System.Windows.Forms.Padding(2)
            Me.txtValueNote.Name = "txtValueNote"
            Me.txtValueNote.ReadOnly = True
            Me.txtValueNote.Size = New System.Drawing.Size(66, 20)
            Me.txtValueNote.TabIndex = 4
            '
            'btnCancelValue
            '
            Me.btnCancelValue.Location = New System.Drawing.Point(163, 100)
            Me.btnCancelValue.Margin = New System.Windows.Forms.Padding(2)
            Me.btnCancelValue.Name = "btnCancelValue"
            Me.btnCancelValue.Size = New System.Drawing.Size(58, 22)
            Me.btnCancelValue.TabIndex = 2
            Me.btnCancelValue.Text = "Cancelar"
            '
            'BtnSaveValue
            '
            Me.BtnSaveValue.Location = New System.Drawing.Point(100, 100)
            Me.BtnSaveValue.Margin = New System.Windows.Forms.Padding(2)
            Me.BtnSaveValue.Name = "BtnSaveValue"
            Me.BtnSaveValue.Size = New System.Drawing.Size(58, 22)
            Me.BtnSaveValue.TabIndex = 1
            Me.BtnSaveValue.Text = "Aceptar"
            '
            'frmvlrapliDeb
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(240, 127)
            Me.Controls.Add(Me.btnCancelValue)
            Me.Controls.Add(Me.BtnSaveValue)
            Me.Controls.Add(Me.txtValueNote)
            Me.Controls.Add(Me.Label2)
            Me.Controls.Add(Me.txtVlrParcial)
            Me.Controls.Add(Me.Label1)
            Me.Controls.Add(Me.txtInvoice)
            Me.Controls.Add(Me.lblInvoice)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2)
            Me.Name = "frmvlrapliDeb"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Valor a aplicar a factura"
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Dim mintValueNote As Integer
        Dim mbooconfirm As Boolean
        Dim intParcialTotal As Decimal
        Dim intSaldoNota As Integer
        Public InvoiceId As Integer
#Region "Propiedades"
        Public Property ValueNote() As Integer
            Get
                Return (mintValueNote)
            End Get
            Set(ByVal Value As Integer)
                mintValueNote = Value
            End Set
        End Property
        Public Property Confirm() As Boolean
            Get
                Return mbooconfirm
            End Get
            Set(ByVal Value As Boolean)
                mbooconfirm = Value
            End Set
        End Property
        Public Property SaldoNota() As Integer
            Get
                Return intSaldoNota
            End Get
            Set(ByVal Value As Integer)
                intSaldoNota = Value
            End Set
        End Property
#End Region

        Private Sub frmvlrapli_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        End Sub

        Private Sub btnSaveNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnSaveValue.Click
            '' No se valida el saldo de la factura cuando es Nota DEBITO , solo aplica para notas Credito
            '' para que el saldo en cartera no quede negativo
            If Len(txtVlrParcial.Text) = 0 Then
                MessageBox.Show("Por favor digite valor ", "Valor a aplicar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            Else
                If CDec(txtInvoice.Tag) < CDec(txtVlrParcial.Text) And Me.txtVlrParcial.Tag <> 5 Then
                    ''MessageBox.Show("El valor digitado es mayor al Saldo de la Factura " & Val(txtInvoice.Tag), "Valor a aplicar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    MessageBox.Show("El valor digitado es mayor al Saldo de la Factura. Saldo: " & Format(CDec(txtInvoice.Tag), "###,###,###.00"), "Valor a aplicar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                If CDec(txtVlrParcial.Text) > CDec(txtValueNote.Tag) Then
                    MessageBox.Show("El valor digitado es mayor al Saldo de la nota. Por Aplicar: " & Format(CDec(txtValueNote.Tag), "###,###,###.00"), "Valor a aplicar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                If Trim(txtVlrParcial.Text) = "" Or Not IsNumeric(txtVlrParcial.Text) Then
                    MessageBox.Show("Por favor digite valor ", "Valor a aplicar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                intParcialTotal = Val(intParcialTotal) + Val(txtVlrParcial.Text)
                '''intParcialTotal = CDec(intParcialTotal) + CDec(txtVlrParcial.Text)

                If CDec(txtVlrParcial.Text) > CDec(txtValueNote.Text) Then
                    MessageBox.Show("Valor aplicar mayor que el Total de la Nota ", "Valor a Aplicar", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    mbooconfirm = True
                    Me.Hide()
                End If
            End If
        End Sub

        Private Sub btnCancelValue_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelValue.Click
            ''intParcialTotal = Val(intParcialTotal) - Val(txtVlrParcial.Text)
            mbooconfirm = False
            Me.Hide()
        End Sub

        Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtVlrParcial.TextChanged

        End Sub

        Private Sub txtVlrParcial_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtVlrParcial.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtVlrParcial_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtVlrParcial.LostFocus
            If IsNumeric(txtVlrParcial.Text) Then
                txtVlrParcial.Text = Format(CDec(txtVlrParcial.Text), "##,###,###,###,###.##")
            End If
        End Sub

    End Class

End Namespace
