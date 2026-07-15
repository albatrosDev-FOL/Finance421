Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmBillValueToPay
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
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents txtSaldoPesos As System.Windows.Forms.TextBox
        Friend WithEvents txtSaldoDolares As System.Windows.Forms.TextBox
        Friend WithEvents txtDiferencia As System.Windows.Forms.TextBox
        Friend WithEvents lblMontoAplicar As System.Windows.Forms.Label
        Friend WithEvents txtMontoAplicar As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnAcept = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtValueToPay = New System.Windows.Forms.TextBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtDiferencia = New System.Windows.Forms.TextBox()
            Me.txtMontoAplicar = New System.Windows.Forms.TextBox()
            Me.txtSaldoDolares = New System.Windows.Forms.TextBox()
            Me.txtSaldoPesos = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.lblMontoAplicar = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'btnCancel
            '
            Me.btnCancel.Location = New System.Drawing.Point(251, 124)
            Me.btnCancel.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(68, 21)
            Me.btnCancel.TabIndex = 1
            Me.btnCancel.Text = "Cancelar"
            '
            'btnAcept
            '
            Me.btnAcept.Location = New System.Drawing.Point(178, 124)
            Me.btnAcept.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.btnAcept.Name = "btnAcept"
            Me.btnAcept.Size = New System.Drawing.Size(68, 21)
            Me.btnAcept.TabIndex = 2
            Me.btnAcept.Text = "Aceptar"
            '
            'txtValueToPay
            '
            Me.txtValueToPay.Location = New System.Drawing.Point(64, 16)
            Me.txtValueToPay.Name = "txtValueToPay"
            Me.txtValueToPay.Size = New System.Drawing.Size(152, 20)
            Me.txtValueToPay.TabIndex = 1
            Me.txtValueToPay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtDiferencia)
            Me.GroupBox1.Controls.Add(Me.txtMontoAplicar)
            Me.GroupBox1.Controls.Add(Me.txtSaldoDolares)
            Me.GroupBox1.Controls.Add(Me.txtSaldoPesos)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.lblMontoAplicar)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Location = New System.Drawing.Point(2, -2)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox1.Size = New System.Drawing.Size(321, 122)
            Me.GroupBox1.TabIndex = 3
            Me.GroupBox1.TabStop = False
            '
            'txtDiferencia
            '
            Me.txtDiferencia.Enabled = False
            Me.txtDiferencia.Location = New System.Drawing.Point(159, 93)
            Me.txtDiferencia.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtDiferencia.Name = "txtDiferencia"
            Me.txtDiferencia.Size = New System.Drawing.Size(149, 20)
            Me.txtDiferencia.TabIndex = 7
            '
            'txtMontoAplicar
            '
            Me.txtMontoAplicar.Location = New System.Drawing.Point(159, 69)
            Me.txtMontoAplicar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtMontoAplicar.Name = "txtMontoAplicar"
            Me.txtMontoAplicar.Size = New System.Drawing.Size(149, 20)
            Me.txtMontoAplicar.TabIndex = 6
            '
            'txtSaldoDolares
            '
            Me.txtSaldoDolares.Enabled = False
            Me.txtSaldoDolares.Location = New System.Drawing.Point(159, 45)
            Me.txtSaldoDolares.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtSaldoDolares.Name = "txtSaldoDolares"
            Me.txtSaldoDolares.Size = New System.Drawing.Size(149, 20)
            Me.txtSaldoDolares.TabIndex = 5
            '
            'txtSaldoPesos
            '
            Me.txtSaldoPesos.Enabled = False
            Me.txtSaldoPesos.Location = New System.Drawing.Point(159, 20)
            Me.txtSaldoPesos.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtSaldoPesos.Name = "txtSaldoPesos"
            Me.txtSaldoPesos.Size = New System.Drawing.Size(149, 20)
            Me.txtSaldoPesos.TabIndex = 4
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(13, 48)
            Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(88, 13)
            Me.Label4.TabIndex = 3
            Me.Label4.Text = "Saldo en Dolares"
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(13, 97)
            Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(55, 13)
            Me.Label3.TabIndex = 2
            Me.Label3.Text = "Diferencia"
            '
            'lblMontoAplicar
            '
            Me.lblMontoAplicar.AutoSize = True
            Me.lblMontoAplicar.Location = New System.Drawing.Point(13, 72)
            Me.lblMontoAplicar.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblMontoAplicar.Name = "lblMontoAplicar"
            Me.lblMontoAplicar.Size = New System.Drawing.Size(106, 13)
            Me.lblMontoAplicar.TabIndex = 1
            Me.lblMontoAplicar.Text = "Monto a Aplicar COP"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(13, 24)
            Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(82, 13)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Saldo En Pesos"
            '
            'frmBillValueToPay
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(331, 157)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.btnAcept)
            Me.Controls.Add(Me.btnCancel)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmBillValueToPay"
            Me.Text = "Valor a Cancelar"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Friend WithEvents txtValueToPay As System.Windows.Forms.TextBox
        Friend WithEvents btnAcept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton

#Region "Variables"
        Private mdecAmount As Decimal
        Private mblnOK As Boolean
        Private mdecTRM As Decimal
        Private mstrRCCoinIataCode As String
        Private mstrInvoiceCoinIataCode As String
        Private mstrLocalCoinIataCode As String
        Private mdecSaldoPesos As Decimal
        Private mdecSaldoDolares As Decimal
        Private mdecAmountCOP As Decimal
        Private mdecAmountUSD As Decimal
        Private mdecTrmInvoice As Decimal
#End Region

#Region "Properties"

        Public Property Amount() As Decimal
            Get
                Return mdecAmount
            End Get
            Set(ByVal Value As Decimal)
                mdecAmount = Value
            End Set
        End Property
        Public Property AmountCOP() As Decimal
            Get
                Return mdecAmountCOP
            End Get
            Set(ByVal Value As Decimal)
                mdecAmountCOP = Value
            End Set
        End Property
        Public Property AmountUSD() As Decimal
            Get
                Return mdecAmountUSD
            End Get
            Set(ByVal Value As Decimal)
                mdecAmountUSD = Value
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

        Public Property TRM() As Decimal
            Get
                Return mdecTRM
            End Get
            Set(ByVal Value As Decimal)
                mdecTRM = Value
            End Set
        End Property

        Public Property RCCoinIataCode() As String
            Get
                Return mstrRCCoinIataCode
            End Get
            Set(ByVal Value As String)
                mstrRCCoinIataCode = Value
            End Set
        End Property

        Public Property InvoiceCoinIataCode() As String
            Get
                Return mstrInvoiceCoinIataCode
            End Get
            Set(ByVal Value As String)
                mstrInvoiceCoinIataCode = Value
            End Set
        End Property

        Public Property LocalCoinIataCode() As String
            Get
                Return mstrLocalCoinIataCode
            End Get
            Set(ByVal Value As String)
                mstrLocalCoinIataCode = Value
            End Set
        End Property

        Public Property SaldoPesos() As Decimal
            Get
                Return mdecSaldoPesos
            End Get
            Set(ByVal Value As Decimal)
                mdecSaldoPesos = Value
            End Set
        End Property
        Public Property TrmInvoice() As Decimal
            Get
                Return mdecTrmInvoice
            End Get
            Set(ByVal Value As Decimal)
                mdecTrmInvoice = Value
            End Set
        End Property

        Public Property SaldoDolares() As Decimal
            Get
                Return mdecSaldoDolares
            End Get
            Set(ByVal Value As Decimal)
                mdecSaldoDolares = Value
            End Set
        End Property
#End Region

        Private Sub BillValueToPay_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.txtSaldoPesos.Text = Format(Me.SaldoPesos, "###,###,###.00")
            Me.txtSaldoDolares.Text = Format(Me.SaldoDolares, "###,###,###.00")

            'If Me.RCCoinIataCode <> Me.InvoiceCoinIataCode Then
            'MAC colocar los montos en moneda de la factura
            If Me.InvoiceCoinIataCode = Me.LocalCoinIataCode Then
                Me.txtMontoAplicar.Text = Format(Me.SaldoPesos, "###,###,###.00")
            Else
                Me.txtMontoAplicar.Text = Format(Me.SaldoDolares, "###,###,###.00")
            End If
            'If Me.RCCoinIataCode = Me.LocalCoinIataCode Then
            '    Me.txtMontoAplicar.Text = Format(Me.SaldoPesos, "###,###,###.00")
            'Else
            '    Me.txtMontoAplicar.Text = Format(Me.SaldoDolares, "###,###,###.00")
            'End If
            'END MAC
            'Else
            'If Me.RCCoinIataCode = Me.LocalCoinIataCode Then
            'Me.txtMontoAplicar.Text = Format(Me.SaldoPesos, "###,###,###.00")
            'Else
            '  Me.txtMontoAplicar.Text = Format(Me.SaldoDolares, "###,###,###.00")
            'End If
            'End If

            Me.lblMontoAplicar.Text = "Monto a Aplicar en " + Me.InvoiceCoinIataCode
            Call mValidar()
        End Sub

        Private Sub btnAcept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAcept.Click
            If Len(Trim(Me.txtMontoAplicar.Text)) = 0 Then
                MessageBox.Show("Debe Ingresar un Valor a Abonar", "Error!", MessageBoxButtons.OK)
                Exit Sub
            End If

            If CType(Me.txtMontoAplicar.Text, Decimal) = 0 Then
                If MsgBox("¡El valor del abono no puedo ser cero!", MsgBoxStyle.OkOnly) = MsgBoxResult.Ok Then
                    Exit Sub
                End If
            End If

            If CType(Me.txtDiferencia.Text, Decimal) < 0 Then
                MsgBox("¡El valor del abono es mayor al saldo de la factura!")
                Exit Sub
            Else

                If Me.RCCoinIataCode <> Me.InvoiceCoinIataCode Then
                    If Me.InvoiceCoinIataCode = Me.LocalCoinIataCode Then
                        'caso pesos
                        Amount = Format(CDec(Me.txtMontoAplicar.Text) / Me.TRM, "###,###,###.00")
                        AmountCOP = Format(CDec(Me.txtMontoAplicar.Text), "###,###,###.00")
                        AmountUSD = Format(CDec(Me.txtMontoAplicar.Text) / Me.TRM, "###,###,###.00")

                    Else
                        'caso dolares
                        Amount = Format(CDec(Me.txtMontoAplicar.Text) * Me.TRM, "###,###,###.00")
                        AmountCOP = Format(CDec(Me.txtMontoAplicar.Text) * Me.TRM, "###,###,###.00")
                        AmountUSD = Format(CDec(Me.txtMontoAplicar.Text), "###,###,###.00")

                    End If
                Else
                    If Me.InvoiceCoinIataCode = Me.LocalCoinIataCode Then
                        Amount = CDec(Me.txtMontoAplicar.Text)
                        AmountCOP = Format(CDec(Me.txtMontoAplicar.Text), "###,###,###.00")
                        AmountUSD = Format(CDec(Me.txtMontoAplicar.Text), "###,###,###.00")
                    Else
                        Amount = CDec(Me.txtMontoAplicar.Text)
                        AmountCOP = Format(CDec(Me.txtMontoAplicar.Text), "###,###,###.00")
                        AmountUSD = Format(CDec(Me.txtMontoAplicar.Text), "###,###,###.00")
                    End If
                End If
                'Amount = CType(Me.txtMontoAplicar.Text / Me.TRM, Decimal)

                mblnOK = True
                Me.Close()
            End If
        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            mblnOK = False
            Me.Close()
        End Sub

        Private Sub txtMontoAplicar_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtMontoAplicar.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtMontoAplicar_LostFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtMontoAplicar.LostFocus
            txtMontoAplicar.Text = Format(CDec(txtMontoAplicar.Text), "###,###,###.00")
            Call mValidar()
        End Sub

        Private Sub mValidar()
            Dim decValor As Decimal
            Dim TempValue As Decimal

            If Me.InvoiceCoinIataCode = "COP" Then
                decValor = CDec(Me.txtSaldoPesos.Text) - CDec(Me.txtMontoAplicar.Text)
            Else
                decValor = CDec(Me.txtSaldoDolares.Text) - CDec(Me.txtMontoAplicar.Text)
            End If

            '''comienzo validacion que se hacia antes
            '''''If Me.RCCoinIataCode <> Me.InvoiceCoinIataCode Then
            '''''    If Me.InvoiceCoinIataCode = Me.LocalCoinIataCode Then
            '''''        decValor = CDec(Me.txtMontoAplicar.Text) / Me.TRM
            '''''        decValor = CDec(Me.txtSaldoDolares.Text) - decValor
            '''''    Else
            '''''        decValor = Format(CDec(Me.txtMontoAplicar.Text) * Me.TRM, "###,###,###.00")
            '''''        decValor = Format((CDec(Me.txtSaldoPesos.Text) - decValor), "###,###,###.00")
            '''''    End If
            '''''Else
            '''''    If Me.InvoiceCoinIataCode = Me.LocalCoinIataCode Then
            '''''        decValor = CDec(Me.txtSaldoPesos.Text) - CDec(Me.txtMontoAplicar.Text)
            '''''    Else
            '''''        decValor = CDec(Me.txtSaldoDolares.Text) - CDec(Me.txtMontoAplicar.Text)
            '''''    End If
            '''''End If
            '''fin validacion que se ahcia antes

            'esto es para diferencia cuando las monedas son difeferente, ojo con la diferencia en cambio
            'If Me.RCCoinIataCode = Me.LocalCoinIataCode Then
            '    If Me.txtMontoAplicar.Text = Format(Me.SaldoPesos, "###,###,###.00") Then
            '        Me.txtDiferencia.Text = Format(0, "###,###,###.00")
            '    Else
            '        Me.txtDiferencia.Text = Format(decValor, "###,###,###.00")
            '    End If
            'Else
            '    If Me.txtMontoAplicar.Text = Format(Me.SaldoDolares, "###,###,###.00") Then
            '        Me.txtDiferencia.Text = Format(0, "###,###,###.00")
            '    Else
            '        Me.txtDiferencia.Text = Format(decValor, "###,###,###.00")
            '    End If
            'End If
            '''Me.txtDiferencia.Text = Format(decValor, "###,###,###.00")

            Me.txtDiferencia.Text = Format(CDec(decValor), "###,###,###.00")

        End Sub

        Private Sub txtMontoAplicar_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtMontoAplicar.TextChanged

        End Sub
    End Class

End Namespace
