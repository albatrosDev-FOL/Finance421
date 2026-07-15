Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmAnularOutCome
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
        Friend WithEvents grbAnullation As System.Windows.Forms.GroupBox
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnAnullate As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblName As System.Windows.Forms.Label
        Friend WithEvents lblEgresoNumber As System.Windows.Forms.Label
        Friend WithEvents txtAccountNumber As System.Windows.Forms.TextBox
        Friend WithEvents lblAccountNumber As System.Windows.Forms.Label
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents lblValue As System.Windows.Forms.Label
        Friend WithEvents lblIssueDate As System.Windows.Forms.Label
        Friend WithEvents txtEgresoNumber As System.Windows.Forms.TextBox
        Friend WithEvents txtName1 As System.Windows.Forms.TextBox
        Friend WithEvents txtIssueDate1 As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.grbAnullation = New System.Windows.Forms.GroupBox()
            Me.txtIssueDate1 = New System.Windows.Forms.TextBox()
            Me.txtEgresoNumber = New System.Windows.Forms.TextBox()
            Me.txtName1 = New System.Windows.Forms.TextBox()
            Me.lblIssueDate = New IntegraMenuUserC.uscLabel()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.lblValue = New IntegraMenuUserC.uscLabel()
            Me.txtAccountNumber = New System.Windows.Forms.TextBox()
            Me.lblAccountNumber = New IntegraMenuUserC.uscLabel()
            Me.lblEgresoNumber = New IntegraMenuUserC.uscLabel()
            Me.lblName = New IntegraMenuUserC.uscLabel()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnAnullate = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbAnullation.SuspendLayout()
            Me.SuspendLayout()
            '
            'grbAnullation
            '
            Me.grbAnullation.Controls.Add(Me.txtIssueDate1)
            Me.grbAnullation.Controls.Add(Me.txtEgresoNumber)
            Me.grbAnullation.Controls.Add(Me.txtName1)
            Me.grbAnullation.Controls.Add(Me.lblIssueDate)
            Me.grbAnullation.Controls.Add(Me.txtValue)
            Me.grbAnullation.Controls.Add(Me.lblValue)
            Me.grbAnullation.Controls.Add(Me.txtAccountNumber)
            Me.grbAnullation.Controls.Add(Me.lblAccountNumber)
            Me.grbAnullation.Controls.Add(Me.lblEgresoNumber)
            Me.grbAnullation.Controls.Add(Me.lblName)
            Me.grbAnullation.Location = New System.Drawing.Point(1, 1)
            Me.grbAnullation.Name = "grbAnullation"
            Me.grbAnullation.Size = New System.Drawing.Size(375, 172)
            Me.grbAnullation.TabIndex = 0
            Me.grbAnullation.TabStop = False
            '
            'txtIssueDate1
            '
            Me.txtIssueDate1.Enabled = False
            Me.txtIssueDate1.Location = New System.Drawing.Point(152, 80)
            Me.txtIssueDate1.Name = "txtIssueDate1"
            Me.txtIssueDate1.Size = New System.Drawing.Size(207, 22)
            Me.txtIssueDate1.TabIndex = 16
            '
            'txtEgresoNumber
            '
            Me.txtEgresoNumber.Enabled = False
            Me.txtEgresoNumber.Location = New System.Drawing.Point(152, 50)
            Me.txtEgresoNumber.Name = "txtEgresoNumber"
            Me.txtEgresoNumber.Size = New System.Drawing.Size(207, 22)
            Me.txtEgresoNumber.TabIndex = 15
            '
            'txtName1
            '
            Me.txtName1.Enabled = False
            Me.txtName1.Location = New System.Drawing.Point(152, 20)
            Me.txtName1.Name = "txtName1"
            Me.txtName1.Size = New System.Drawing.Size(207, 22)
            Me.txtName1.TabIndex = 14
            '
            'lblIssueDate
            '
            Me.lblIssueDate.AutoSize = True
            Me.lblIssueDate.Location = New System.Drawing.Point(25, 83)
            Me.lblIssueDate.Name = "lblIssueDate"
            Me.lblIssueDate.Size = New System.Drawing.Size(124, 17)
            Me.lblIssueDate.TabIndex = 12
            Me.lblIssueDate.Text = "Fecha de Emisión:"
            '
            'txtValue
            '
            Me.txtValue.Enabled = False
            Me.txtValue.Location = New System.Drawing.Point(152, 140)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(118, 22)
            Me.txtValue.TabIndex = 11
            '
            'lblValue
            '
            Me.lblValue.AutoSize = True
            Me.lblValue.Location = New System.Drawing.Point(25, 143)
            Me.lblValue.Name = "lblValue"
            Me.lblValue.Size = New System.Drawing.Size(45, 17)
            Me.lblValue.TabIndex = 10
            Me.lblValue.Text = "Valor:"
            '
            'txtAccountNumber
            '
            Me.txtAccountNumber.Enabled = False
            Me.txtAccountNumber.Location = New System.Drawing.Point(152, 110)
            Me.txtAccountNumber.Name = "txtAccountNumber"
            Me.txtAccountNumber.Size = New System.Drawing.Size(207, 22)
            Me.txtAccountNumber.TabIndex = 7
            '
            'lblAccountNumber
            '
            Me.lblAccountNumber.AutoSize = True
            Me.lblAccountNumber.Location = New System.Drawing.Point(25, 113)
            Me.lblAccountNumber.Name = "lblAccountNumber"
            Me.lblAccountNumber.Size = New System.Drawing.Size(57, 17)
            Me.lblAccountNumber.TabIndex = 6
            Me.lblAccountNumber.Text = "Cuenta:"
            '
            'lblEgresoNumber
            '
            Me.lblEgresoNumber.AutoSize = True
            Me.lblEgresoNumber.Location = New System.Drawing.Point(25, 53)
            Me.lblEgresoNumber.Name = "lblEgresoNumber"
            Me.lblEgresoNumber.Size = New System.Drawing.Size(131, 17)
            Me.lblEgresoNumber.TabIndex = 2
            Me.lblEgresoNumber.Text = "Número de Egreso:"
            '
            'lblName
            '
            Me.lblName.AutoSize = True
            Me.lblName.Location = New System.Drawing.Point(25, 23)
            Me.lblName.Name = "lblName"
            Me.lblName.Size = New System.Drawing.Size(55, 17)
            Me.lblName.TabIndex = 0
            Me.lblName.Text = "Cliente:"
            '
            'btnCancel
            '
            Me.btnCancel.Location = New System.Drawing.Point(275, 188)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(90, 27)
            Me.btnCancel.TabIndex = 1
            Me.btnCancel.Text = "Cancelar"
            '
            'btnAnullate
            '
            Me.btnAnullate.Location = New System.Drawing.Point(178, 188)
            Me.btnAnullate.Name = "btnAnullate"
            Me.btnAnullate.Size = New System.Drawing.Size(90, 27)
            Me.btnAnullate.TabIndex = 2
            Me.btnAnullate.Text = "Anular"
            '
            'frmAnularOutCome
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(393, 237)
            Me.Controls.Add(Me.btnAnullate)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.grbAnullation)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmAnularOutCome"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Anulación de Egresos"
            Me.grbAnullation.ResumeLayout(False)
            Me.grbAnullation.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "VARIABLES"
        Private mstrCustomerName As String
        Private mintDocumentNumber As Integer
        Private mintInvoiceID As Integer
        Private mintInvoiceNumber As Integer
        Private mintAccountingDocumentID As Integer
        Private strIssueDate As String
        Private strCheck As String
        Private strAccountNumber As String
        Private decValue As Decimal
        Private strBank As String
#End Region

#Region "PROPERTIES"
        Public Property CustomerName() As String
            Get
                Return mstrCustomerName
            End Get
            Set(ByVal Value As String)
                mstrCustomerName = Value
            End Set
        End Property

        Public Property DocumentNumber() As Integer
            Get
                Return mintDocumentNumber
            End Get
            Set(ByVal Value As Integer)
                mintDocumentNumber = Value
            End Set
        End Property

        Public Property InvoiceID() As Integer
            Get
                Return mintInvoiceID
            End Get
            Set(ByVal Value As Integer)
                mintInvoiceID = Value
            End Set
        End Property

        Public Property InvoiceNumber() As Integer
            Get
                Return mintInvoiceNumber
            End Get
            Set(ByVal Value As Integer)
                mintInvoiceNumber = Value
            End Set
        End Property
        Public Property IssueDate() As String
            Get
                Return strIssueDate
            End Get
            Set(ByVal Value As String)
                strIssueDate = Value
            End Set
        End Property
        Public Property Check() As String
            Get
                Return strCheck
            End Get
            Set(ByVal Value As String)
                strCheck = Value
            End Set
        End Property
        Public Property AccountNumber() As String
            Get
                Return strAccountNumber
            End Get
            Set(ByVal Value As String)
                strAccountNumber = Value
            End Set
        End Property
        Public Property Value() As Decimal
            Get
                Return decValue
            End Get
            Set(ByVal Value As Decimal)
                decValue = Value
            End Set
        End Property
        Public Property Bank() As String
            Get
                Return strBank
            End Get
            Set(ByVal Value As String)
                strBank = Value
            End Set
        End Property

#End Region

        Private Sub frmAnularOutCome_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.txtName1.Text = CustomerName
            Me.txtEgresoNumber.Text = DocumentNumber
            Me.txtIssueDate1.Text = IssueDate
            'Me.txtCheck1.Text = Check
            Me.txtAccountNumber.Text = AccountNumber
            Me.txtValue.Text = Value
            Me.txtValue.Text = Format(Val(txtValue.Text), "###,###,###.00")
            'Me.txtBankNumber.Text = Bank
            LoadOutCome(Me.DocumentNumber)
        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            Me.Close()
        End Sub

        Private Sub btnAnullate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAnullate.Click
            If MsgBox("¡Desea anular el egreso?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                Call SaveAnulation()
                Me.Close()
            Else
                MsgBox("¡Ha cancelado la anulación!")
                Me.Close()
            End If
        End Sub

        Private Sub SaveAnulation()
            Dim objTreasury As New Treasury.TreasuryWithdrawal

            Try
                If ClosingCOntable(Now) = True Then
                    objTreasury.UdlFileName = gstrBackOfficeUDLName
                    objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                    objTreasury.DocumentNumber = Me.DocumentNumber
                    objTreasury.SaveAnullation(gstrUsuario)
                Else
                    MessageBox.Show("Fecha de Anulación Egreso menor a la fecha de Cierre Contable", "Depósitos Proveedor", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Sub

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

        Private Sub LoadOutCome(ByVal intOutCome As Integer)
            Dim objTreasury As New Treasury.TreasuryWithdrawal

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.DocumentNumber = intOutCome
                objTreasury.LoadOutCome()
                With objTreasury

                    'DocumentNumber()
                    'IssueDate()
                    'Amount()
                    'StateID()
                    'CheckNumber()
                    'AccountingDocumentID()
                    'BankName()
                    'AccountNumber

                    'Me.txtBankNumber.Text = .BankName
                    'Me.txtAccountNumber.Text = .AccountNumber
                    'Me.txtCheck1.Text = .CheckStockID
                    'Me.txtIssueDate1.Text = .IssueDate
                    'Me.txtValue.Text = .Value
                    'Me.txtEgresoNumber.Text = .DocumentNumber.ToString
                    'Me.txtName1.Text = .Beneficiary
                    Me.txtName1.Text = CustomerName
                    Me.txtEgresoNumber.Text = DocumentNumber
                    Me.txtIssueDate1.Text = IssueDate
                    'Me.txtCheck1.Text = Check
                    Me.txtAccountNumber.Text = AccountNumber
                    Me.txtValue.Text = Value
                    Me.txtValue.Text = Format(Val(txtValue.Text), "###,###,###.00")
                    'Me.txtBankNumber.Text = Bank

                End With

            Catch ex As Exception
                MsgBox("No se pudo cargar el egreso a anular" & ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Sub
    End Class

End Namespace
