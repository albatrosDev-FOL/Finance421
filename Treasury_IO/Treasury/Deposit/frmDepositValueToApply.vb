Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmDepositValueToApply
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
        Friend WithEvents btnCancelValue As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents BtnSaveValue As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtDepositValue As System.Windows.Forms.TextBox
        Friend WithEvents txtAplica As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents txtCPO As System.Windows.Forms.TextBox
        Friend WithEvents txtUSD As System.Windows.Forms.TextBox
        Friend WithEvents txtAmount As System.Windows.Forms.TextBox
        Friend WithEvents txtDiff As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.lblInvoice = New IntegraMenuUserC.uscLabel()
            Me.txtInvoice = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtAplica = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtDepositValue = New System.Windows.Forms.TextBox()
            Me.btnCancelValue = New IntegraMenuUserC.uscIntegraBoton()
            Me.BtnSaveValue = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtDiff = New System.Windows.Forms.TextBox()
            Me.txtAmount = New System.Windows.Forms.TextBox()
            Me.txtUSD = New System.Windows.Forms.TextBox()
            Me.txtCPO = New System.Windows.Forms.TextBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'lblInvoice
            '
            Me.lblInvoice.Location = New System.Drawing.Point(-96, 304)
            Me.lblInvoice.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblInvoice.Name = "lblInvoice"
            Me.lblInvoice.Size = New System.Drawing.Size(61, 15)
            Me.lblInvoice.TabIndex = 5
            Me.lblInvoice.Text = "Factura No:"
            '
            'txtInvoice
            '
            Me.txtInvoice.Location = New System.Drawing.Point(6, 306)
            Me.txtInvoice.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtInvoice.Name = "txtInvoice"
            Me.txtInvoice.ReadOnly = True
            Me.txtInvoice.Size = New System.Drawing.Size(66, 20)
            Me.txtInvoice.TabIndex = 6
            Me.txtInvoice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(-96, 334)
            Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(82, 15)
            Me.Label1.TabIndex = 7
            Me.Label1.Text = "Cuanto Aplica ?"
            '
            'txtAplica
            '
            Me.txtAplica.Location = New System.Drawing.Point(6, 336)
            Me.txtAplica.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtAplica.Name = "txtAplica"
            Me.txtAplica.Size = New System.Drawing.Size(66, 20)
            Me.txtAplica.TabIndex = 0
            Me.txtAplica.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(-96, 274)
            Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(82, 13)
            Me.Label2.TabIndex = 3
            Me.Label2.Text = "Valor Deposito :"
            '
            'txtDepositValue
            '
            Me.txtDepositValue.Location = New System.Drawing.Point(6, 275)
            Me.txtDepositValue.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtDepositValue.Name = "txtDepositValue"
            Me.txtDepositValue.ReadOnly = True
            Me.txtDepositValue.Size = New System.Drawing.Size(66, 20)
            Me.txtDepositValue.TabIndex = 4
            Me.txtDepositValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'btnCancelValue
            '
            Me.btnCancelValue.Location = New System.Drawing.Point(305, 128)
            Me.btnCancelValue.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.btnCancelValue.Name = "btnCancelValue"
            Me.btnCancelValue.Size = New System.Drawing.Size(64, 26)
            Me.btnCancelValue.TabIndex = 2
            Me.btnCancelValue.Text = "Cancelar"
            '
            'BtnSaveValue
            '
            Me.BtnSaveValue.Location = New System.Drawing.Point(242, 128)
            Me.BtnSaveValue.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.BtnSaveValue.Name = "BtnSaveValue"
            Me.BtnSaveValue.Size = New System.Drawing.Size(58, 26)
            Me.BtnSaveValue.TabIndex = 1
            Me.BtnSaveValue.Text = "Aceptar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtDiff)
            Me.GroupBox1.Controls.Add(Me.txtAmount)
            Me.GroupBox1.Controls.Add(Me.txtUSD)
            Me.GroupBox1.Controls.Add(Me.txtCPO)
            Me.GroupBox1.Controls.Add(Me.Label6)
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.lblInvoice)
            Me.GroupBox1.Controls.Add(Me.txtDepositValue)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.txtAplica)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtInvoice)
            Me.GroupBox1.Location = New System.Drawing.Point(2, -1)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox1.Size = New System.Drawing.Size(366, 122)
            Me.GroupBox1.TabIndex = 8
            Me.GroupBox1.TabStop = False
            '
            'txtDiff
            '
            Me.txtDiff.Enabled = False
            Me.txtDiff.Location = New System.Drawing.Point(230, 90)
            Me.txtDiff.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtDiff.Name = "txtDiff"
            Me.txtDiff.Size = New System.Drawing.Size(132, 20)
            Me.txtDiff.TabIndex = 15
            '
            'txtAmount
            '
            Me.txtAmount.Location = New System.Drawing.Point(230, 66)
            Me.txtAmount.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtAmount.Name = "txtAmount"
            Me.txtAmount.Size = New System.Drawing.Size(132, 20)
            Me.txtAmount.TabIndex = 14
            '
            'txtUSD
            '
            Me.txtUSD.Enabled = False
            Me.txtUSD.Location = New System.Drawing.Point(230, 41)
            Me.txtUSD.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtUSD.Name = "txtUSD"
            Me.txtUSD.Size = New System.Drawing.Size(132, 20)
            Me.txtUSD.TabIndex = 13
            '
            'txtCPO
            '
            Me.txtCPO.Enabled = False
            Me.txtCPO.Location = New System.Drawing.Point(230, 17)
            Me.txtCPO.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtCPO.Name = "txtCPO"
            Me.txtCPO.Size = New System.Drawing.Size(132, 20)
            Me.txtCPO.TabIndex = 12
            '
            'Label6
            '
            Me.Label6.Location = New System.Drawing.Point(17, 93)
            Me.Label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(209, 26)
            Me.Label6.TabIndex = 11
            Me.Label6.Text = "Diferencia"
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(17, 69)
            Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(209, 20)
            Me.Label5.TabIndex = 10
            Me.Label5.Text = "Monto a aplicar"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(17, 45)
            Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(185, 20)
            Me.Label4.TabIndex = 9
            Me.Label4.Text = "Saldo en Dólares"
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(17, 20)
            Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(156, 15)
            Me.Label3.TabIndex = 8
            Me.Label3.Text = "Saldo en pesos"
            '
            'frmDepositValueToApply
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(379, 165)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.btnCancelValue)
            Me.Controls.Add(Me.BtnSaveValue)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.Name = "frmDepositValueToApply"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Valor a aplicar a factura"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Dim mdecDepositValue As Decimal
        Dim mblOk As Boolean = False
        Dim mdecParcialTotal As Decimal
        Dim mdecSaldoDeposit As Decimal
        Dim mdecBalanceValue As Decimal
        Public mintInvoice As Integer
        Dim CPOamount As Decimal
        Dim USDamount As Decimal
        Dim MoneyCodeFac As String
        Dim MoneyCodeDep As String
        Dim TRMDeposit As Decimal
        Private mdecAmountCOP As Decimal
        Private mdecAmountUSD As Decimal
        Private mdecAmount As Decimal

        Public Property ParcialTotal() As Decimal
            Get
                Return mdecParcialTotal
            End Get
            Set(ByVal Value As Decimal)
                mdecParcialTotal = Value
            End Set
        End Property

        Public Property BalanceValue() As Decimal
            Get
                Return mdecBalanceValue
            End Get
            Set(ByVal Value As Decimal)
                mdecBalanceValue = Value
            End Set
        End Property

        Public Property DepositValue() As Decimal
            Get
                Return mdecDepositValue
            End Get
            Set(ByVal Value As Decimal)
                mdecDepositValue = Value
            End Set
        End Property

        Public Property Ok() As Boolean
            Get
                Return mblOk
            End Get
            Set(ByVal Value As Boolean)
                mblOk = Value
            End Set
        End Property

        Public Property SaldoDeposit() As Decimal
            Get
                Return mdecSaldoDeposit
            End Get
            Set(ByVal Value As Decimal)
                mdecSaldoDeposit = Value
            End Set
        End Property

        Public Property CPOValue() As Decimal
            Get
                Return CPOamount
            End Get
            Set(ByVal Value As Decimal)
                CPOamount = Value
            End Set
        End Property

        Public Property USDValue() As Decimal
            Get
                Return USDamount
            End Get
            Set(ByVal Value As Decimal)
                USDamount = Value
            End Set
        End Property

        Public Property MoneyFac() As String
            Get
                Return MoneyCodeFac
            End Get
            Set(ByVal Value As String)
                MoneyCodeFac = Value
            End Set
        End Property

        Public Property MoneyDep() As String
            Get
                Return MoneyCodeDep
            End Get
            Set(ByVal Value As String)
                MoneyCodeDep = Value
            End Set
        End Property

        Public Property TRM() As Decimal
            Get
                Return TRMDeposit
            End Get
            Set(ByVal Value As Decimal)
                TRMDeposit = Value
            End Set
        End Property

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

        Private Sub frmDepositValueToApply_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'cargar los valores

            Me.txtCPO.Text = Format(Me.CPOValue, "###,###,###.00")
            Me.txtUSD.Text = Format(Me.USDValue, "###,###,###.00")

            'poner los valores del monto a aplicar
            If Me.MoneyFac = LoadLocalCoin() Then
                If Me.MoneyDep = LoadLocalCoin() Then
                    Me.txtAmount.Text = Format(Me.CPOValue, "###,###,###.00")
                Else
                    Me.txtAmount.Text = Format(Me.USDValue * Me.TRMDeposit, "###,###,###.00")
                End If
            Else
                If Me.MoneyDep = LoadLocalCoin() Then
                    Me.txtAmount.Text = Format(Me.CPOValue / Me.TRMDeposit, "###,###,###.00")
                Else
                    Me.txtAmount.Text = Format(Me.USDValue, "###,###,###.00")
                End If
            End If

            Call mValidar()
            'poner el valor de la diferencia
            Me.Label5.Text = "Monto a Aplicar en " & MoneyFac
        End Sub

        Private Sub mValidar()
            Dim decValor As Decimal
            Dim TempValue As Decimal

            Me.txtAmount.Text = Format(CDec(Me.txtAmount.Text), "###,###,###.00")

            If Me.MoneyDep <> Me.MoneyFac Then
                If Me.MoneyFac = LoadLocalCoin() Then
                    decValor = CDec(Me.txtAmount.Text) ' / Me.TRM
                    decValor = CDec(Me.txtCPO.Text) - decValor
                Else
                    decValor = CDec(Me.txtAmount.Text) '* Me.TRM, "###,###,###.00")
                    decValor = CDec(Me.txtUSD.Text) - decValor  ', "###,###,###.00")
                End If
            Else
                If Me.MoneyFac = LoadLocalCoin() Then
                    decValor = CDec(Me.txtCPO.Text) - CDec(Me.txtAmount.Text)
                Else
                    decValor = CDec(Me.txtUSD.Text) - CDec(Me.txtAmount.Text)
                End If
            End If

            Me.txtDiff.Text = Format(decValor, "###,###,###.00")
        End Sub

        Private Sub BtnSaveValue_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnSaveValue.Click
            If Len(Trim(Me.txtAmount.Text)) = 0 Then
                MessageBox.Show("Debe Ingresar un Valor a Abonar", "Error!", MessageBoxButtons.OK)
                Exit Sub
            End If

            If CType(Me.txtAmount.Text, Decimal) = 0 Then
                If MsgBox("¡El valor del abono no puedo ser cero!", MsgBoxStyle.OkOnly) = MsgBoxResult.Ok Then
                    Exit Sub
                End If
            End If

            If CType(Me.txtDiff.Text, Decimal) < 0 Then
                MsgBox("¡El valor del abono es mayor al saldo de la factura!")
                Exit Sub
            Else

                If Me.MoneyDep <> Me.MoneyFac Then
                    If Me.MoneyFac = LoadLocalCoin() Then
                        'caso pesos
                        Amount = Format(CDec(Me.txtAmount.Text) / Me.TRM, "###,###,###.00")
                        AmountCOP = Format(CDec(Me.txtAmount.Text), "###,###,###.00")
                        AmountUSD = Format(CDec(Me.txtAmount.Text) / Me.TRM, "###,###,###.00")

                    Else
                        'caso dolares
                        Amount = Format(CDec(Me.txtAmount.Text) * Me.TRM, "###,###,###.00")
                        AmountCOP = Format(CDec(Me.txtAmount.Text) * Me.TRM, "###,###,###.00")
                        AmountUSD = Format(CDec(Me.txtAmount.Text), "###,###,###.00")

                    End If
                Else
                    If Me.MoneyFac = LoadLocalCoin() Then
                        Amount = CDec(Me.txtAmount.Text)
                        AmountCOP = Format(CDec(Me.txtAmount.Text), "###,###,###.00")
                        AmountUSD = Format(CDec(Me.txtAmount.Text), "###,###,###.00")
                    Else
                        Amount = CDec(Me.txtAmount.Text)
                        AmountCOP = Format(CDec(Me.txtAmount.Text), "###,###,###.00")
                        AmountUSD = Format(CDec(Me.txtAmount.Text), "###,###,###.00")
                    End If
                End If

                If Me.MoneyDep = LoadLocalCoin() Then
                    If CDec(AmountCOP) > Me.SaldoDeposit Then
                        MsgBox("¡El valor del abono es mayor al saldo del Depósito!")
                        Exit Sub
                    End If
                Else
                    If CDec(AmountUSD) > Me.SaldoDeposit Then
                        MsgBox("¡El valor del abono es mayor al saldo del Depósito!")
                        Exit Sub
                    End If
                End If

                'Amount = CType(Me.txtMontoAplicar.Text / Me.TRM, Decimal)
                Me.Ok = True
                Me.Close()
            End If
        End Sub

        Private Sub btnCancelValue_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelValue.Click
            Me.Ok = False
            Me.Close()
        End Sub
        Private Function LoadLocalCoin() As String
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.LoadLocalCoin()

                Return objTreasury.CoinIATACode

            Catch ex As Exception
                MsgBox(ex.Message) '"!No se pudo cargar la moneda local¡"
            Finally
                objTreasury = Nothing
            End Try
        End Function


        Private Sub txtAmount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAmount.LostFocus
            mValidar()
        End Sub
    End Class

End Namespace
