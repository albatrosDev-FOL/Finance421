Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmBillValueToPayCxP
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtAmount As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnAcept = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtValueToPay = New System.Windows.Forms.TextBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtAmount = New System.Windows.Forms.TextBox()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'btnCancel
            '
            Me.btnCancel.Location = New System.Drawing.Point(134, 63)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(90, 27)
            Me.btnCancel.TabIndex = 1
            Me.btnCancel.Text = "Cancelar"
            '
            'btnAcept
            '
            Me.btnAcept.Location = New System.Drawing.Point(37, 63)
            Me.btnAcept.Name = "btnAcept"
            Me.btnAcept.Size = New System.Drawing.Size(90, 27)
            Me.btnAcept.TabIndex = 2
            Me.btnAcept.Text = "Aceptar"
            '
            'txtValueToPay
            '
            Me.txtValueToPay.Location = New System.Drawing.Point(64, 16)
            Me.txtValueToPay.Name = "txtValueToPay"
            Me.txtValueToPay.Size = New System.Drawing.Size(152, 22)
            Me.txtValueToPay.TabIndex = 1
            Me.txtValueToPay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtAmount)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 1)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(232, 56)
            Me.GroupBox1.TabIndex = 34
            Me.GroupBox1.TabStop = False
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(14, 22)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(51, 17)
            Me.Label1.TabIndex = 32
            Me.Label1.Text = "Monto:"
            '
            'txtAmount
            '
            Me.txtAmount.Location = New System.Drawing.Point(70, 18)
            Me.txtAmount.MaxLength = 25
            Me.txtAmount.Name = "txtAmount"
            Me.txtAmount.Size = New System.Drawing.Size(147, 22)
            Me.txtAmount.TabIndex = 0
            Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'frmBillValueToPayCxP
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(251, 121)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.btnAcept)
            Me.Controls.Add(Me.btnCancel)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmBillValueToPayCxP"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Valor a Cancelar"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mdecAmount As Decimal
        Friend WithEvents txtValueToPay As System.Windows.Forms.TextBox
        Friend WithEvents btnAcept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        Private mblnOK As Boolean


        Public Property Amount() As Decimal
            Get
                Return mdecAmount
            End Get
            Set(ByVal Value As Decimal)
                mdecAmount = Value
            End Set
        End Property

        Public Property OK() As Boolean
            Get
                Return mblnOK
            End Get
            Set(ByVal Value As Boolean)
                mblnOK = Value
            End Set
        End Property

        Private Sub BillValueToPay_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.txtAmount.Text = Format(Me.Amount, "###,###,###.00")
        End Sub

        Private Sub btnAcept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAcept.Click
            If Len(Trim(Me.txtAmount.Text)) = 0 Then
                MessageBox.Show("Debe Ingresar un Valor a Abonar", "Error!", MessageBoxButtons.OK)
                Exit Sub
            End If

            If CType(Me.txtAmount.Text, Decimal) = 0 Then
                If MsgBox("¡El valor del abono es mayor al saldo de la factura!", MsgBoxStyle.OkOnly) = MsgBoxResult.Ok Then
                    Exit Sub
                End If
            End If

            If CType(Me.txtAmount.Text, Decimal) > mdecAmount Then
                MsgBox("¡El valor del abono es mayor al saldo de la factura!")
                Exit Sub
            Else
                Amount = CType(Me.txtAmount.Text, Decimal)
                mblnOK = True
                Me.Close()
            End If
        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            mblnOK = False
            Me.Close()
        End Sub

        Private Sub txtAmount_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAmount.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub
    End Class
End Namespace

