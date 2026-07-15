Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class frmDepositDevolution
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
        Friend WithEvents lblCoinIATACode As System.Windows.Forms.Label
        Friend WithEvents txtCoinIATACode As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents txtBalance As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents txtInitialAmount As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtRCNumber As System.Windows.Forms.TextBox
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents lblTreasuryAccount As System.Windows.Forms.Label
        Friend WithEvents grbDevolutionPayment As System.Windows.Forms.GroupBox
        Friend WithEvents btnGiveBack As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents cboListStockCheck As System.Windows.Forms.ComboBox
        Friend WithEvents txtBeneficiary As System.Windows.Forms.TextBox
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents txtRCState As System.Windows.Forms.TextBox
        Friend WithEvents cboListTreasuryAccounts As System.Windows.Forms.ComboBox
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents optCheck As System.Windows.Forms.RadioButton
        Friend WithEvents optChash As System.Windows.Forms.RadioButton
        Friend WithEvents lblTRM As System.Windows.Forms.Label
        Friend WithEvents txtTRM As System.Windows.Forms.TextBox
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents txtValorEgreso As System.Windows.Forms.TextBox
        Friend WithEvents Label9 As System.Windows.Forms.Label
        Friend WithEvents cboListaDescuentos As System.Windows.Forms.ComboBox
        Friend WithEvents Label10 As System.Windows.Forms.Label
        Friend WithEvents txtValorDescuento As System.Windows.Forms.TextBox
        Friend WithEvents Label11 As System.Windows.Forms.Label
        Friend WithEvents txtObservation As System.Windows.Forms.TextBox
        Friend WithEvents lblMonedaCuenta As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtObservation = New System.Windows.Forms.TextBox()
            Me.Label11 = New IntegraMenuUserC.uscLabel()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.txtRCState = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtBeneficiary = New System.Windows.Forms.TextBox()
            Me.lblCoinIATACode = New IntegraMenuUserC.uscLabel()
            Me.txtCoinIATACode = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtBalance = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtInitialAmount = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtRCNumber = New System.Windows.Forms.TextBox()
            Me.lblTreasuryAccount = New IntegraMenuUserC.uscLabel()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbDevolutionPayment = New System.Windows.Forms.GroupBox()
            Me.lblMonedaCuenta = New IntegraMenuUserC.uscLabel()
            Me.txtValorDescuento = New System.Windows.Forms.TextBox()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.cboListaDescuentos = New System.Windows.Forms.ComboBox()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.txtValorEgreso = New System.Windows.Forms.TextBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.lblTRM = New IntegraMenuUserC.uscLabel()
            Me.txtTRM = New System.Windows.Forms.TextBox()
            Me.optCheck = New System.Windows.Forms.RadioButton()
            Me.optChash = New System.Windows.Forms.RadioButton()
            Me.cboListTreasuryAccounts = New System.Windows.Forms.ComboBox()
            Me.cboListStockCheck = New System.Windows.Forms.ComboBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.btnGiveBack = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            Me.grbDevolutionPayment.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtObservation)
            Me.GroupBox1.Controls.Add(Me.Label11)
            Me.GroupBox1.Controls.Add(Me.Label7)
            Me.GroupBox1.Controls.Add(Me.txtValue)
            Me.GroupBox1.Controls.Add(Me.Label6)
            Me.GroupBox1.Controls.Add(Me.txtRCState)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtBeneficiary)
            Me.GroupBox1.Controls.Add(Me.lblCoinIATACode)
            Me.GroupBox1.Controls.Add(Me.txtCoinIATACode)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.txtBalance)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.txtInitialAmount)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.txtRCNumber)
            Me.GroupBox1.Location = New System.Drawing.Point(6, -1)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(457, 235)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'txtObservation
            '
            Me.txtObservation.Location = New System.Drawing.Point(158, 111)
            Me.txtObservation.Name = "txtObservation"
            Me.txtObservation.Size = New System.Drawing.Size(288, 22)
            Me.txtObservation.TabIndex = 2210
            '
            'Label11
            '
            Me.Label11.Location = New System.Drawing.Point(14, 114)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(96, 22)
            Me.Label11.TabIndex = 2209
            Me.Label11.Text = "Observacion"
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(14, 174)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(48, 17)
            Me.Label7.TabIndex = 2207
            Me.Label7.Text = "Saldo:"
            '
            'txtValue
            '
            Me.txtValue.Location = New System.Drawing.Point(158, 201)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(147, 22)
            Me.txtValue.TabIndex = 2208
            Me.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(14, 84)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(56, 17)
            Me.Label6.TabIndex = 2205
            Me.Label6.Text = "Estado:"
            '
            'txtRCState
            '
            Me.txtRCState.Enabled = False
            Me.txtRCState.Location = New System.Drawing.Point(158, 81)
            Me.txtRCState.Name = "txtRCState"
            Me.txtRCState.Size = New System.Drawing.Size(147, 22)
            Me.txtRCState.TabIndex = 2206
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(14, 28)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(86, 17)
            Me.Label1.TabIndex = 2201
            Me.Label1.Text = "Beneficiario:"
            '
            'txtBeneficiary
            '
            Me.txtBeneficiary.Location = New System.Drawing.Point(158, 21)
            Me.txtBeneficiary.Name = "txtBeneficiary"
            Me.txtBeneficiary.Size = New System.Drawing.Size(288, 22)
            Me.txtBeneficiary.TabIndex = 2202
            '
            'lblCoinIATACode
            '
            Me.lblCoinIATACode.AutoSize = True
            Me.lblCoinIATACode.Location = New System.Drawing.Point(312, 84)
            Me.lblCoinIATACode.Name = "lblCoinIATACode"
            Me.lblCoinIATACode.Size = New System.Drawing.Size(63, 17)
            Me.lblCoinIATACode.TabIndex = 23
            Me.lblCoinIATACode.Text = "Moneda:"
            '
            'txtCoinIATACode
            '
            Me.txtCoinIATACode.Location = New System.Drawing.Point(378, 81)
            Me.txtCoinIATACode.Name = "txtCoinIATACode"
            Me.txtCoinIATACode.Size = New System.Drawing.Size(68, 22)
            Me.txtCoinIATACode.TabIndex = 2200
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(14, 204)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(117, 17)
            Me.Label4.TabIndex = 18
            Me.Label4.Text = "Valor a Devolver:"
            '
            'txtBalance
            '
            Me.txtBalance.Location = New System.Drawing.Point(158, 171)
            Me.txtBalance.Name = "txtBalance"
            Me.txtBalance.Size = New System.Drawing.Size(147, 22)
            Me.txtBalance.TabIndex = 1700
            Me.txtBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(14, 144)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(87, 17)
            Me.Label3.TabIndex = 16
            Me.Label3.Text = "Saldo Inicial:"
            '
            'txtInitialAmount
            '
            Me.txtInitialAmount.Location = New System.Drawing.Point(158, 141)
            Me.txtInitialAmount.Name = "txtInitialAmount"
            Me.txtInitialAmount.Size = New System.Drawing.Size(146, 22)
            Me.txtInitialAmount.TabIndex = 1500
            Me.txtInitialAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(14, 54)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(56, 17)
            Me.Label2.TabIndex = 14
            Me.Label2.Text = "Recibo:"
            '
            'txtRCNumber
            '
            Me.txtRCNumber.Location = New System.Drawing.Point(158, 51)
            Me.txtRCNumber.Name = "txtRCNumber"
            Me.txtRCNumber.Size = New System.Drawing.Size(288, 22)
            Me.txtRCNumber.TabIndex = 2000
            '
            'lblTreasuryAccount
            '
            Me.lblTreasuryAccount.AutoSize = True
            Me.lblTreasuryAccount.Location = New System.Drawing.Point(14, 65)
            Me.lblTreasuryAccount.Name = "lblTreasuryAccount"
            Me.lblTreasuryAccount.Size = New System.Drawing.Size(57, 17)
            Me.lblTreasuryAccount.TabIndex = 2205
            Me.lblTreasuryAccount.Text = "Cuenta:"
            '
            'btnCancel
            '
            Me.btnCancel.Location = New System.Drawing.Point(332, 501)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(120, 26)
            Me.btnCancel.TabIndex = 1
            Me.btnCancel.Text = "Cancelar"
            '
            'grbDevolutionPayment
            '
            Me.grbDevolutionPayment.Controls.Add(Me.lblMonedaCuenta)
            Me.grbDevolutionPayment.Controls.Add(Me.txtValorDescuento)
            Me.grbDevolutionPayment.Controls.Add(Me.Label10)
            Me.grbDevolutionPayment.Controls.Add(Me.cboListaDescuentos)
            Me.grbDevolutionPayment.Controls.Add(Me.Label9)
            Me.grbDevolutionPayment.Controls.Add(Me.txtValorEgreso)
            Me.grbDevolutionPayment.Controls.Add(Me.Label8)
            Me.grbDevolutionPayment.Controls.Add(Me.lblTRM)
            Me.grbDevolutionPayment.Controls.Add(Me.txtTRM)
            Me.grbDevolutionPayment.Controls.Add(Me.optCheck)
            Me.grbDevolutionPayment.Controls.Add(Me.optChash)
            Me.grbDevolutionPayment.Controls.Add(Me.cboListTreasuryAccounts)
            Me.grbDevolutionPayment.Controls.Add(Me.cboListStockCheck)
            Me.grbDevolutionPayment.Controls.Add(Me.Label5)
            Me.grbDevolutionPayment.Controls.Add(Me.lblTreasuryAccount)
            Me.grbDevolutionPayment.Location = New System.Drawing.Point(6, 235)
            Me.grbDevolutionPayment.Name = "grbDevolutionPayment"
            Me.grbDevolutionPayment.Size = New System.Drawing.Size(456, 250)
            Me.grbDevolutionPayment.TabIndex = 1
            Me.grbDevolutionPayment.TabStop = False
            '
            'lblMonedaCuenta
            '
            Me.lblMonedaCuenta.AutoSize = True
            Me.lblMonedaCuenta.Location = New System.Drawing.Point(312, 96)
            Me.lblMonedaCuenta.Name = "lblMonedaCuenta"
            Me.lblMonedaCuenta.Size = New System.Drawing.Size(37, 17)
            Me.lblMonedaCuenta.TabIndex = 2221
            Me.lblMonedaCuenta.Text = "COP"
            '
            'txtValorDescuento
            '
            Me.txtValorDescuento.Location = New System.Drawing.Point(158, 215)
            Me.txtValorDescuento.Name = "txtValorDescuento"
            Me.txtValorDescuento.Size = New System.Drawing.Size(147, 22)
            Me.txtValorDescuento.TabIndex = 2220
            Me.txtValorDescuento.Text = "0"
            Me.txtValorDescuento.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label10
            '
            Me.Label10.AutoSize = True
            Me.Label10.Location = New System.Drawing.Point(14, 218)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(113, 17)
            Me.Label10.TabIndex = 2219
            Me.Label10.Text = "Valor Descuento"
            '
            'cboListaDescuentos
            '
            Me.cboListaDescuentos.DropDownWidth = 270
            Me.cboListaDescuentos.Location = New System.Drawing.Point(158, 183)
            Me.cboListaDescuentos.Name = "cboListaDescuentos"
            Me.cboListaDescuentos.Size = New System.Drawing.Size(282, 24)
            Me.cboListaDescuentos.TabIndex = 2218
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Location = New System.Drawing.Point(14, 187)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(83, 17)
            Me.Label9.TabIndex = 2217
            Me.Label9.Text = "Descuentos"
            '
            'txtValorEgreso
            '
            Me.txtValorEgreso.Location = New System.Drawing.Point(158, 153)
            Me.txtValorEgreso.Name = "txtValorEgreso"
            Me.txtValorEgreso.Size = New System.Drawing.Size(147, 22)
            Me.txtValorEgreso.TabIndex = 2216
            Me.txtValorEgreso.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(14, 157)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(94, 17)
            Me.Label8.TabIndex = 2215
            Me.Label8.Text = "Valor Cheque"
            '
            'lblTRM
            '
            Me.lblTRM.AutoSize = True
            Me.lblTRM.Location = New System.Drawing.Point(14, 127)
            Me.lblTRM.Name = "lblTRM"
            Me.lblTRM.Size = New System.Drawing.Size(42, 17)
            Me.lblTRM.TabIndex = 2214
            Me.lblTRM.Text = "TRM:"
            '
            'txtTRM
            '
            Me.txtTRM.Location = New System.Drawing.Point(158, 123)
            Me.txtTRM.MaxLength = 12
            Me.txtTRM.Name = "txtTRM"
            Me.txtTRM.Size = New System.Drawing.Size(147, 22)
            Me.txtTRM.TabIndex = 2213
            Me.txtTRM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'optCheck
            '
            Me.optCheck.Location = New System.Drawing.Point(18, 21)
            Me.optCheck.Name = "optCheck"
            Me.optCheck.Size = New System.Drawing.Size(125, 27)
            Me.optCheck.TabIndex = 2211
            Me.optCheck.Text = "Cheque"
            '
            'optChash
            '
            Me.optChash.Location = New System.Drawing.Point(158, 21)
            Me.optChash.Name = "optChash"
            Me.optChash.Size = New System.Drawing.Size(125, 27)
            Me.optChash.TabIndex = 2212
            Me.optChash.Text = "Efectivo"
            '
            'cboListTreasuryAccounts
            '
            Me.cboListTreasuryAccounts.Location = New System.Drawing.Point(158, 61)
            Me.cboListTreasuryAccounts.Name = "cboListTreasuryAccounts"
            Me.cboListTreasuryAccounts.Size = New System.Drawing.Size(288, 24)
            Me.cboListTreasuryAccounts.TabIndex = 2210
            '
            'cboListStockCheck
            '
            Me.cboListStockCheck.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListStockCheck.Location = New System.Drawing.Point(158, 92)
            Me.cboListStockCheck.Name = "cboListStockCheck"
            Me.cboListStockCheck.Size = New System.Drawing.Size(147, 24)
            Me.cboListStockCheck.TabIndex = 2209
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(14, 95)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(135, 17)
            Me.Label5.TabIndex = 2208
            Me.Label5.Text = "Número de Cheque:"
            '
            'btnGiveBack
            '
            Me.btnGiveBack.Location = New System.Drawing.Point(205, 501)
            Me.btnGiveBack.Name = "btnGiveBack"
            Me.btnGiveBack.Size = New System.Drawing.Size(120, 26)
            Me.btnGiveBack.TabIndex = 0
            Me.btnGiveBack.Text = "Devolución"
            '
            'frmDepositDevolution
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(485, 532)
            Me.Controls.Add(Me.grbDevolutionPayment)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.btnGiveBack)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmDepositDevolution"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Devolución"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.grbDevolutionPayment.ResumeLayout(False)
            Me.grbDevolutionPayment.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "VARIABLES"
        Private objParameters As Collection
        Dim mblnNumeroManual As Boolean = False
        Private mstrRC As String
        Private mintThirdPartyID As Integer
        Private mintDepositID As Integer
        Private mdsConcepts As DataSet
        Private mintDocumentNumber As Integer
        Private mintAccountingDocumentID As Integer
        Private mstrLocalCoin As String
        Private mintDocumentID As Integer

        '*******ARRAY CHEQUES SELECCIONADOS*******
        Dim mArrCheckNumber(1) As Object
        Private mintInitialCheck As Integer = 0
        Private mintFinalCheck As Integer = 0
        Private dsCuenta As DataSet
        Private dsCheques As DataSet

        Private dteDateIssue As DateTime
        Private mintIsAnulled As Integer
#End Region

#Region "PROPERTIES"
        Public Property RC() As String
            Get
                Return mstrRC
            End Get
            Set(ByVal Value As String)
                mstrRC = Value
            End Set
        End Property

        Public Property ThirdPartyID() As Integer
            Get
                Return mintThirdPartyID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyID = Value
            End Set
        End Property
        Public Property IsAnulled() As Integer
            Get
                Return mintIsAnulled
            End Get
            Set(ByVal Value As Integer)
                mintIsAnulled = Value
            End Set
        End Property
        Public Property DepositID() As Integer
            Get
                Return mintDepositID
            End Get
            Set(ByVal Value As Integer)
                mintDepositID = Value
            End Set
        End Property

        Public Property AccountingDocumentID() As Integer
            Get
                Return mintAccountingDocumentID
            End Get
            Set(ByVal Value As Integer)
                mintAccountingDocumentID = Value
            End Set
        End Property

        Public Property DateIssue() As DateTime
            Get
                Return dteDateIssue
            End Get
            Set(ByVal Value As DateTime)
                dteDateIssue = Value
            End Set
        End Property

#End Region

#Region "EVENTS"
        Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            Me.Close()
        End Sub

        Private Sub frmDepositDevolution_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            CreateConceptDataset()
            mArrCheckNumber(0) = 0
            mArrCheckNumber(1) = 1
            mstrLocalCoin = LoadLocalCoin()
            Me.txtInitialAmount.Enabled = False
            Me.txtBalance.Enabled = False
            Me.txtCoinIATACode.Enabled = False
            Me.txtRCNumber.Enabled = False
            Me.optChash.Checked = True
            Me.cboListStockCheck.Enabled = False
            Me.txtTRM.Text = "0.00"
            Call ListAccountNumber()
            Call EditItem()
            Call LoadInitialConcepts()
        End Sub

        Public Function LoadInitialConcepts()
            'If Me.Concepts.Tables(0).Rows.Count = 0 Then
            Dim objConcepts As New Treasury.clsConcepts
            Try
                objConcepts.UdlFileName = gstrBackOfficeUDLName
                objConcepts.AccountDocumentID = 5
                objConcepts.Description = ""
                Me.cboListaDescuentos.DataSource = objConcepts.ListForWithDrawals1.Tables(0)

                Me.cboListaDescuentos.DisplayMember = "Description"
                Me.cboListaDescuentos.ValueMember = "ConceptID"
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objConcepts = Nothing
            End Try
        End Function

        Private Sub CreateConceptDataset()
            Dim objConcepts As New Treasury.clsCreateTreassuryDatasets
            mdsConcepts = objConcepts.ConceptsDataset
            objConcepts = Nothing
        End Sub

        Private Sub cboTAccountNumber_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboListTreasuryAccounts.SelectedIndexChanged
            Try
                If dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("BankAccountTypeId") = 2 Then
                    Me.optChash.Enabled = False
                    Me.optCheck.Enabled = True
                    Me.optCheck.Checked = True
                ElseIf dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("BankAccountTypeId") = 3 Or dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("BankAccountTypeId") = 4 Or dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("BankAccountTypeId") = 6 Then
                    Me.optChash.Enabled = True
                    Me.optChash.Checked = True
                    Me.optCheck.Checked = False
                    Me.optCheck.Enabled = False
                Else
                    Me.optChash.Enabled = True
                    Me.optChash.Checked = True
                    Me.optCheck.Checked = False
                    Me.optCheck.Enabled = False
                End If

                If Me.optCheck.Checked = True Then
                    Me.cboListStockCheck.Enabled = True
                    Call mLoadStock(ReturnAccountNumber(Me.cboListTreasuryAccounts.Text), ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue))
                Else
                    Me.cboListStockCheck.Enabled = False
                End If

                Call LoadTRM()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Devolución Depósito", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub optChash_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            If optChash.Checked = True Then
                Me.cboListStockCheck.Enabled = False
            End If
        End Sub

        Private Sub optCheck_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            If optCheck.Checked = True Then
                Call mLoadStock(ReturnAccountNumber(Me.cboListTreasuryAccounts.Text), ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue))
            Else
                Me.cboListStockCheck.Enabled = False
            End If
        End Sub

        Private Sub btnGiveBack_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGiveBack.Click
            If ValidateSave() = True Then
                Call SaveItem()
            End If
        End Sub

        Private Function ValidateSave() As Boolean
            If Len(Trim(Me.txtValue.Text)) = 0 Then
                MsgBox("!Debe digitar el Valor a Devolver!", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            If CDec(Me.txtBalance.Text) < CDec(Me.txtValue.Text) Then
                MsgBox("!La devolución no puede superar el saldo!", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            If Me.optCheck.Checked = True And Me.cboListStockCheck.Enabled = False Then
                MsgBox("!La cuenta no tiene cheques", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            If CDec(Me.txtValue.Text) < 0 Then
                MsgBox("!No puede realizar devoluciones negativas!", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            If CDec(Me.txtValorDescuento.Text) < 0 Then
                MsgBox("!No puede realizar devoluciones negativas!", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            If CDec(Me.txtValorEgreso.Text) < 0 Then
                MsgBox("!No puede realizar devoluciones negativas!", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            If CDec(Me.txtBalance.Text) <= 0 Then
                MsgBox("!No existe saldo a devolver!", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            If CDec(Me.txtValue.Text) > CDec(Me.txtValorEgreso.Text) + CDec(Me.txtValorDescuento.Text) Then
                MsgBox("!El Valor de la Devolución es mayor al valor del egreso mas los descuentos!", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            If Me.lblMonedaCuenta.Text <> Me.txtCoinIATACode.Text Then
                MsgBox("!No se puede Realizar la Devolución en una cuenta de moneda diferente a la del deposito", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            If Me.txtTRM.Enabled = True Then
                If Not IsNumeric(Me.txtTRM.Text) Then
                    MsgBox("!Debe ingresar una Tasa de Cambio Valida!", MsgBoxStyle.Exclamation)
                    Return False
                    Exit Function
                ElseIf CDec(Me.txtTRM.Text) <= 0 Then
                    MsgBox("!Debe ingresar una Tasa de Cambio Valida!", MsgBoxStyle.Exclamation)
                    Return False
                    Exit Function
                End If
            End If

            'If Not VerifyIfDateClosed() = True Then
            '    MsgBox("No se puede realizar la devolución" & ". ¡Ya existe cierre de esta caja!", MsgBoxStyle.Exclamation)
            '    Return False
            '    Exit Function
            'End If

            Return True
        End Function
#End Region

#Region "METHODS"

        Private Sub SaveItem()
            Dim objWithdrawals As New Treasury.TreasuryWithdrawal
            Call UpDatetConcept()
            Try
                If mValidate() = True Then
                    If ClosingCOntable(Now) = True Then
                        Dim strNumeroMan As String

                        strNumeroMan = NumeraciónManual()

                        While strNumeroMan Is Nothing
                            strNumeroMan = NumeraciónManual()
                        End While

                        If strNumeroMan = "NO" Then

                            MessageBox.Show("Problemas con su consecutivo manual",
                                "Depositos", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Exit Sub
                        End If

                        If Len(strNumeroMan) = 0 Then
                            strNumeroMan = "0"
                        End If

                        With objWithdrawals
                            .UdlFileName = gstrBackOfficeUDLName
                            .TravelAgencyBranchID = gintTravelAgencyBranchID
                            .AccountNumber = ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)
                            .BankID = ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue)
                            .Beneficiary = Me.txtBeneficiary.Text
                            .Observation = Me.txtObservation.Text
                            .CheckStockID = Me.cboListStockCheck.SelectedValue
                            .ThirdPartyID = mintThirdPartyID
							.RCToAnnulate = Me.txtRCNumber.Text
							.AccountingDocumentID = mintAccountingDocumentID
                            .Value = CType(Me.txtValue.Text, Decimal)
                            .TreasuryTransactionTypeID = 1 '**Egreso Cheque
                            .TRM = CDec(Me.txtTRM.Text)
                            .ValueChechk = CDec(Me.txtValorEgreso.Text)

                            If Me.cboListStockCheck.Enabled = True Then
                                .CheckID = Me.cboListStockCheck.SelectedValue
                                .CheckNumber = CType(Me.cboListStockCheck.Text, Integer)
                            Else
                                .CheckID = 0
                                .CheckNumber = 0
                            End If

                            'Datasets
                            .ConceptDataset = Nothing
                            .ConceptDataset = mdsConcepts
                            '*************************

                            ''''Numeración manual
                            .DocumentNumber = strNumeroMan

                            If Me.optCheck.Checked = True Then
                                If objWithdrawals.VerifyIfCheckInStock() > 0 Then
                                    If objWithdrawals.VerifyIfTreasuryBalance >= CType(Me.txtValorEgreso.Text, Decimal) Then
                                        .ISAnulled = Me.IsAnulled
                                        .SaveDepositDevolution(gstrUsuario, 1)  ' ****Cheque
                                        mintDocumentNumber = .DocumentNumber
                                        mintDocumentID = .DocumId
                                        If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                            Call OpenPrintOutcome(.BankID, .AccountNumber, .ValueChechk)
                                        End If
                                        Endtransaction()
                                    Else
                                        .SaveDepositDevolution(gstrUsuario, 2)
                                        mintDocumentNumber = .DocumentNumber
                                        mintDocumentID = .DocumId
                                        If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                            OpenPrintOutcome(.BankID, .AccountNumber, .ValueChechk)
                                        End If
                                        Endtransaction()
                                    End If
                                Else
                                    MsgBox("!Ese stock no contiene más cheques¡")
                                    Exit Sub
                                End If
                            End If

                            If Me.optChash.Checked = True Then
                                If VerifyBankAccountType(objWithdrawals.AccountNumber, objWithdrawals.BankID) <> 2 Then
                                    If objWithdrawals.VerifyIfTreasuryBalance < CType(Me.txtValorEgreso.Text, Decimal) Then
                                        MsgBox("¡En este tipo de Cuenta no se puede hacer sobre giros!")
                                        Exit Sub
                                    Else
                                        .SaveDepositDevolution(gstrUsuario, 2)
                                        mintDocumentNumber = .DocumentNumber
                                        mintDocumentID = .DocumId
                                        If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                            OpenPrintOutcome(.BankID, .AccountNumber, .ValueChechk)
                                        End If
                                        Endtransaction()
                                    End If
                                Else
                                    .SaveDepositDevolution(gstrUsuario, 2)
                                    mintDocumentNumber = .DocumentNumber
                                    mintDocumentID = .DocumId
                                    If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                        OpenPrintOutcome(.BankID, .AccountNumber, .ValueChechk)
                                    End If
                                    Endtransaction()
                                End If

                                mintDocumentNumber = .DocumentNumber
                                mdsConcepts = Nothing
                            End If
                            Me.Close()

                        End With
                        Call gTlbActivateNavigation()
                        'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                        'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                        'Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                        'Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                        'Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                        Call gTlbSaveToolBarState(Me.Name)
                        'Me.tabListDetail.SelectedTab = Me.tabList
                    Else
                        MessageBox.Show("Fecha de Devolución Depósito menor a la fecha de Cierre Contable", "Depósitos Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objWithdrawals = Nothing
            End Try
        End Sub

        Private Function NumeraciónManual() As String
            Dim strNumero As String = ""
            'verificamos si la numeración es manual
            Dim blnNumeroManual As Boolean

            'cboListTreasuryAccounts
            ' validamos si el consecutivo es el número del cheque
            If dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("bitConseCheque") = True _
                And Me.optCheck.Checked Then

                strNumero = Me.cboListStockCheck.Text

            Else

                Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments

                objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
                objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
                objAccountingDocuments.AccountingDocumentID = 5   '(Egreso)
                objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

                Try

                    objAccountingDocuments.Load()
                    blnNumeroManual = objAccountingDocuments.Manual

                    If blnNumeroManual Then

                        strNumero = "0"

                        Dim message, title, defaultValue As String

                        message = "Entre el número del Egreso"
                        title = "Número"
                        defaultValue = ""
                        strNumero = InputBox(message, title, defaultValue)

                    End If

                Catch ex As Exception

                    MessageBox.Show("Imposible validar el documento", "Egreso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Function

                End Try

            End If      ' fin del consecutivo del cheque


            ' es del cheque
            If blnNumeroManual = False And strNumero <> "" Then

                If Len(strNumero) = 0 Or Len(strNumero) > 10 Then
                    MsgBox("Número de Egreso no válido" & Chr(13) & "Mín 1 caracter, Máx 10")
                    strNumero = "NO"
                    Exit Function
                End If


                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_getNumeroCta"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                AddParameter("@intDocumento", DbType.Int32, 5, ParameterDirection.Input)
                AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)
                AddParameter("@BankID", DbType.Int32, ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue), ParameterDirection.Input)
                AddParameter("@AccountNumber", DbType.String, ReturnAccountNumber(Me.cboListTreasuryAccounts.Text), ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim intEsta As Integer

                    intEsta = objParameters.Item(4).value()

                    If intEsta = 1 Then

                        MessageBox.Show("El número del egreso ya existe",
                            "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        strNumero = "NO"
                        Return strNumero
                        Exit Function
                    End If
                End If
            End If

            ' validaciones
            If blnNumeroManual Then

                If Not IsNumeric(strNumero) Then  'que sea numerico
                    MsgBox("El número del egreso no puede contener caracteres")
                    strNumero = "NO"
                    strNumero = NumeraciónManual()
                    Exit Function
                End If

                If Len(strNumero) = 0 Or Len(strNumero) > 10 Then
                    MsgBox("Número de Egreso no válido" & Chr(13) & "Mín 1 caracter, Máx 10")
                    strNumero = "NO"
                    strNumero = NumeraciónManual()
                    Exit Function
                End If

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_getNumero"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                AddParameter("@intDocumento", DbType.Int32, 5, ParameterDirection.Input)
                AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim intEsta As Integer

                    intEsta = objParameters.Item(4).value()

                    If intEsta = 1 Then

                        MessageBox.Show("El número del egreso ya existe",
                            "Depositos", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        strNumero = "NO"
                        strNumero = NumeraciónManual()
                        Exit Function

                    End If

                End If

                'objTreasury.DocumentNumber = Val(strNumero)

            End If

            ''''''''''''''''''''''''''''''''''''''''''
            Return strNumero
        End Function


        Private Function ClosingCOntable(ByVal dtDate As DateTime) As Boolean
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            Dim datClosingDate As DateTime

            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Try
                objDateOfClosing.Load()
                datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                If DateDiff(DateInterval.Day, datClosingDate, dtDate) <= 0 Then
                    Return False
                Else
                    Return True
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible traer fecha de Cierre", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Finally
                objDateOfClosing = Nothing
            End Try
        End Function

        Private Sub Endtransaction()

        End Sub

        Private Function VerifyBankAccountType(ByVal strAccount As String, ByVal IntBankID As Integer) As Integer
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try

                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.Number = strAccount
                objTreasury.BankID = IntBankID
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.VerifyBankAccountType()
                Return objTreasury.ID()

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub OpenPrintOutcome(ByVal intBankID As Integer, ByVal strAccountNumber As String, ByVal decValue As Decimal)
            Dim objForm As New frmPrintOutcome
            objForm.DocumentNumber = mintDocumentNumber
            objForm.DocumentId = CStr(mintDocumentID)
            objForm.AccountNumber = strAccountNumber
            objForm.Value = decValue
            objForm.BankID = intBankID

            ' objForm.MdiParent = Me.MdiParent

            If Me.optCheck.Checked = True Then
                objForm.ReportType = 1
            Else
                objForm.ReportType = 2
            End If
            objForm.EnableOnlyPdf = True
            objForm.StartPosition = FormStartPosition.CenterScreen
            objForm.ShowDialog()
            'objForm.Show()
            'objForm = Nothing
        End Sub

        Private Function mValidate() As Boolean
            Dim blnValidate As Boolean = True
            If CType(Me.txtBalance.Text, Decimal) < CType(Me.txtInitialAmount.Text, Decimal) Then
                MsgBox("¡El deposito ya tiene movimientos!")
                Return False
                Exit Function
            End If

            If Len(Me.txtBeneficiary.Text) = 0 Then
                MsgBox("¡Debe digitar un beneficiario!")
                Return False
                Exit Function
            End If

            If Me.txtRCState.Text = "Anulado" Then
                MsgBox("¡El recibo ya se encuentra anulado!")
                Return False
                Exit Function
            End If

            Return blnValidate
        End Function

        Private Function VerifyIfDateClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing

            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = ReturnAccountNumber(Me.cboListTreasuryAccounts.SelectedValue)
                    .DateIssue = Me.dteDateIssue
                End With


                Return objTreasury.VerifyIFClosed

            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub EditItem()
            Dim objTreasury As New Treasury.Treasury.clsDeposits

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.ID = DepositID
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID

                With objTreasury
                    .LoadDeposit()
                    Me.txtBeneficiary.Text = .ThirdPartyName
                    Me.txtInitialAmount.Text = Format(.DepositInitialAmount, "###,###,###.00")
                    Me.txtBalance.Text = Format(.DepositSaldo, "###,###,###.00")
                    Me.txtValue.Text = Format(.DepositSaldo, "###,###,###.00")
                    Me.txtCoinIATACode.Text = .DepositCoinIATACode
                    Me.txtRCNumber.Text = .DocumentNumber
                    Me.txtObservation.Text = "Devolucion deposito " & .DocumentNumber
                    If .DocumentStateID = 1 Then
                        Me.txtRCState.Text = "Activo"
                    End If

                    If .DocumentStateID = 2 Then
                        Me.txtRCState.Text = "Anulado"
                    End If

                    mstrRC = .DocumentNumber

                    Me.txtValorEgreso.Text = FormatCurrency(CDec(Me.txtValue.Text), , TriState.UseDefault, TriState.UseDefault, TriState.UseDefault)
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Sub

        Private Function ListAccountNumber()
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                ' con el 7 tomo todas, El segundo campo corresponde a traer solo cuentas activas
                dsCuenta = objTreasury.GetCuentaXt(7, True)

                If IsNothing(dsCuenta) = False Then
                    If dsCuenta.Tables(0).Rows.Count > 0 Then
                        RemoveHandler cboListTreasuryAccounts.SelectedIndexChanged, AddressOf cboTAccountNumber_SelectedIndexChanged

                        Me.cboListTreasuryAccounts.DataSource = dsCuenta.Tables(0)
                        Me.cboListTreasuryAccounts.DisplayMember = "cuenta"
                        Me.cboListTreasuryAccounts.ValueMember = "llave"

                        AddHandler cboListTreasuryAccounts.SelectedIndexChanged, AddressOf cboTAccountNumber_SelectedIndexChanged
                    Else
                        MessageBox.Show("¡No hay cuentas bancarias creadas!")
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try

            Dim oo As Object
            Dim ii As System.EventArgs

            cboTAccountNumber_SelectedIndexChanged(oo, ii)
        End Function

        Function ReturnAccountNumber(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intLen = Len(strString)
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, intPos + 1, intLen - intPos)
            Return strBankID
        End Function
#End Region

        Private Function UpDatetConcept()
            Dim intIndex As Integer
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim objRow As DataRow

            mdsConcepts.Tables(0).Rows.Clear()

            objRow = mdsConcepts.Tables(0).NewRow
            objRow("ConceptID") = 20
            objRow("Description") = "Devolución de Deposito"
            objRow("Amount") = CDec(Me.txtValue.Text)
            mdsConcepts.Tables(0).Rows.Add(objRow)

            If CDec(Me.txtValorDescuento.Text) > 0 Then
                objRow = mdsConcepts.Tables(0).NewRow
                objRow("ConceptID") = Me.cboListaDescuentos.SelectedValue
                objRow("Description") = Me.cboListaDescuentos.SelectedText
                objRow("Amount") = CDec(Me.txtValorDescuento.Text)
                mdsConcepts.Tables(0).Rows.Add(objRow)
            End If
        End Function

        Function ReturnBankID(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, 1, intPos - 1)
            Return strBankID
        End Function

#Region "REPORT"
        Private Function PrintReport(ByVal intInitialRC As Integer, ByVal intFinalRC As Integer)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            'application.LocalUserAppDataPath
            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\OutCome.rpt")
                rptReport.SetParameterValue("InitialRC", intInitialRC)
                rptReport.SetParameterValue("FinalRC", intFinalRC)
                rptReport.SetParameterValue("BranchID", gintTravelAgencyBranchID)

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = rptReport
            'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
            'objfrmReportView.crvReportView.RefreshReport()
            'objfrmReportView = Nothing
        End Function
#End Region

#Region "MANEJO DE CHEQUES"
        Private Sub mLoadStock(ByVal strTreasuryAccounts As String,
                                 ByVal intBanckID As Integer)
            Dim objStockCheck As New Checks.clsCheckStock
            Dim dsStockCheck As DataSet

            Try
                With objStockCheck
                    .UdlFileName = gstrBackOfficeUDLName
                    .AccountNumber = strTreasuryAccounts
                    .BankID = intBanckID
                    .AgencyBranchID = gintTravelAgencyBranchID
                    dsStockCheck = .ListChecksToIssue()
                End With

                If dsStockCheck.Tables(0).Rows.Count = 0 Then
                    Me.cboListStockCheck.Enabled = False
                    Exit Sub
                Else

                    RemoveHandler cboListStockCheck.SelectedIndexChanged, AddressOf cboListStockCheck_SelectedIndexChanged

                    Me.cboListStockCheck.DataSource = Nothing
                    Me.cboListStockCheck.Items.Clear()
                    Me.cboListStockCheck.DataSource = dsStockCheck.Tables(0)
                    Me.cboListStockCheck.Refresh()
                    Me.cboListStockCheck.DisplayMember = "CheckNumber"
                    Me.cboListStockCheck.ValueMember = "ID"

                    AddHandler cboListStockCheck.SelectedIndexChanged, AddressOf cboListStockCheck_SelectedIndexChanged

                    Me.cboListStockCheck.Enabled = True
                    Me.cboListStockCheck.SelectedIndex = 1
                    Me.cboListStockCheck.SelectedIndex = 0

                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objStockCheck = Nothing
                dsStockCheck = Nothing
            End Try
        End Sub

        Private Sub UpDateCheckState(ByVal intID As Integer, ByVal intStateID As Integer)
            Dim objStockCheck As New Checks.clsCheckStock
            Dim dsStockCheck As DataSet

            Try
                With objStockCheck
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = intID
                    .StateID = intStateID
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .UpDateCheckState()
                End With
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End Sub

        Private Sub cboListStockCheck_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboListStockCheck.SelectedIndexChanged
            If Me.cboListStockCheck.Enabled = True Then
                If Me.cboListStockCheck.SelectedValue > 0 Then
                    Call CheckStates()
                End If
            End If
        End Sub

        Private Sub CheckStates()
            mArrCheckNumber(0) = mArrCheckNumber(1)
            mArrCheckNumber(1) = Me.cboListStockCheck.SelectedValue

            If mArrCheckNumber(0) > 0 Then
                Call UpDateCheckState(mArrCheckNumber(0), 1)
            End If

            Call UpDateCheckState(Me.cboListStockCheck.SelectedValue, 4)
        End Sub
#End Region

        Private Sub frmDepositDevolution_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
            If Me.cboListStockCheck.Enabled = True Then
                Call UpDateCheckState(Me.cboListStockCheck.SelectedValue, 1)
            End If
        End Sub

        Private Sub LoadTRM()
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim strCoinIATACode As String
            Me.txtTRM.Enabled = False
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.BankID = ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue)
                objTreasury.Number = ReturnAccountNumber(Me.cboListTreasuryAccounts.SelectedValue)
                objTreasury.LoadAccountCoin()
                strCoinIATACode = objTreasury.CoinIATACode

            Catch ex As Exception
                MsgBox("!No se pudo cargar la moneda de la cuenta¡")
            End Try

            Me.lblMonedaCuenta.Text = strCoinIATACode
            Me.lblMonedaCuenta.Visible = True
            If mstrLocalCoin = strCoinIATACode Then
                Me.txtTRM.Enabled = False
                Me.txtTRM.Text = "0.00"
            Else
                Try
                    Me.txtTRM.Enabled = True
                    objTreasury.UdlFileName = gstrBackOfficeUDLName
                    objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                    objTreasury.CoinIATACode = strCoinIATACode
                    objTreasury.LoadTRM()

                    If (objTreasury.TRM) > 0 Then
                        Me.txtTRM.Text = Format(objTreasury.TRM, "###,###,###.00")
                    Else
                        Me.txtTRM.Text = 0.0
                    End If

                Catch ex As Exception
                    MsgBox(ex.Message) '"!No se pudo cargar el TRM para hoy¡"
                Finally
                    objTreasury = Nothing
                End Try
            End If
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

        Private Sub txtTRM_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTRM.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtTRM_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTRM.LostFocus
            txtTRM.Text = Format(Val(txtTRM.Text), "###,###,###.00")
        End Sub

        Private Sub txtTRM_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTRM.TextChanged

        End Sub

        Private Function NumeracionManual() As Integer
            'verificamos si la numeración es manual

            Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments

            objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
            objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
            objAccountingDocuments.AccountingDocumentID = 5   '(Egreso)
            objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

            Try

                objAccountingDocuments.Load()
                mblnNumeroManual = objAccountingDocuments.Manual

            Catch ex As Exception

                MessageBox.Show("Imposible validar el documento", "Egreso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function

            End Try

            If mblnNumeroManual Then

                ' objTreasury.Manual = 1
            Else
                'objTreasury.Manual = 0

            End If

            Dim strNumero As String = ""
            If mblnNumeroManual Then

                Dim message, title, defaultValue As String

                message = "Entre el número del Egreso"
                title = "Número"
                defaultValue = ""

                strNumero = InputBox(message, title, defaultValue)

                If Not IsNumeric(strNumero) Then  'que sea numerico
                    MsgBox("El número del egreso no puede contener caracteres")
                    Exit Function
                End If

                If Len(strNumero) = 0 Then
                    MsgBox("Debe digitar el número del Egreso")
                    Exit Function

                Else

                    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.SPName = "sp_getNumero"
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                    objParameters = New Collection

                    AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                    AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                    AddParameter("@intDocumento", DbType.Int32, 5, ParameterDirection.Input)
                    AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)

                    If objDatabase.ExecuteSP(objParameters) Then
                        Dim intEsta As Integer
                        intEsta = objParameters.Item(4).value()
                        If intEsta = 1 Then
                            MsgBox("El número del egreso ya existe")
                            Exit Function
                        End If
                    End If
                    'objTreasury.DocumentNumber = Val(strNumero)
                End If
            End If

            Dim intDN As Integer = 0
            If Len(strNumero) > 0 Then
                intDN = CInt(strNumero)
            Else
                intDN = 0
            End If

            Return intDN
        End Function

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub txtValorEgreso_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValorEgreso.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtValorDescuento_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValorDescuento.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtValorDescuento_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValorDescuento.LostFocus
            Me.txtValorDescuento.Text = Format(CDec(Me.txtValorDescuento.Text), "###,###,###.00")
            Me.txtValorEgreso.Text = Format(CDec(Me.txtValue.Text) - CDec(Me.txtValorDescuento.Text), "###,###,###.00")
        End Sub

        Private Sub txtValorEgreso_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValorEgreso.LostFocus
            txtValorEgreso.Text = Format(CDec(txtValorEgreso.Text), "###,###,###.00")
        End Sub

        Private Sub txtValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValue.LostFocus
            txtValue.Text = Format(CDec(txtValue.Text), "###,###,###.00")
            txtValorEgreso.Text = Format(CDec(txtValue.Text), "###,###,###.00")
        End Sub

        Private Sub txtValorDescuento_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtValorDescuento.TextChanged

        End Sub
    End Class
End Namespace

