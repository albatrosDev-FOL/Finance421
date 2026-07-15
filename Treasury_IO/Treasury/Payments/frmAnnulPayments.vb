Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmAnnulPayments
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
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents txtEgresoNumber As System.Windows.Forms.TextBox
        Friend WithEvents lblEgresoNumber As System.Windows.Forms.Label
        Friend WithEvents txtCheck As System.Windows.Forms.TextBox
        Friend WithEvents lblCheckNumber As System.Windows.Forms.Label
        Friend WithEvents txtAccountNumber As System.Windows.Forms.TextBox
        Friend WithEvents lblAccountNumber As System.Windows.Forms.Label
        Friend WithEvents txtBankNumber As System.Windows.Forms.TextBox
        Friend WithEvents lblBankNumber As System.Windows.Forms.Label
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents lblValue As System.Windows.Forms.Label
        Friend WithEvents lblIssueDate As System.Windows.Forms.Label
        Friend WithEvents txtIssueDate As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.grbAnullation = New System.Windows.Forms.GroupBox()
            Me.txtIssueDate = New System.Windows.Forms.TextBox()
            Me.lblIssueDate = New IntegraMenuUserC.uscLabel()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.lblValue = New IntegraMenuUserC.uscLabel()
            Me.txtBankNumber = New System.Windows.Forms.TextBox()
            Me.lblBankNumber = New IntegraMenuUserC.uscLabel()
            Me.txtAccountNumber = New System.Windows.Forms.TextBox()
            Me.lblAccountNumber = New IntegraMenuUserC.uscLabel()
            Me.txtCheck = New System.Windows.Forms.TextBox()
            Me.lblCheckNumber = New IntegraMenuUserC.uscLabel()
            Me.txtEgresoNumber = New System.Windows.Forms.TextBox()
            Me.lblEgresoNumber = New IntegraMenuUserC.uscLabel()
            Me.txtName = New System.Windows.Forms.TextBox()
            Me.lblName = New IntegraMenuUserC.uscLabel()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnAnullate = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbAnullation.SuspendLayout()
            Me.SuspendLayout()
            '
            'grbAnullation
            '
            Me.grbAnullation.Controls.Add(Me.txtIssueDate)
            Me.grbAnullation.Controls.Add(Me.lblIssueDate)
            Me.grbAnullation.Controls.Add(Me.txtValue)
            Me.grbAnullation.Controls.Add(Me.lblValue)
            Me.grbAnullation.Controls.Add(Me.txtBankNumber)
            Me.grbAnullation.Controls.Add(Me.lblBankNumber)
            Me.grbAnullation.Controls.Add(Me.txtAccountNumber)
            Me.grbAnullation.Controls.Add(Me.lblAccountNumber)
            Me.grbAnullation.Controls.Add(Me.txtCheck)
            Me.grbAnullation.Controls.Add(Me.lblCheckNumber)
            Me.grbAnullation.Controls.Add(Me.txtEgresoNumber)
            Me.grbAnullation.Controls.Add(Me.lblEgresoNumber)
            Me.grbAnullation.Controls.Add(Me.txtName)
            Me.grbAnullation.Controls.Add(Me.lblName)
            Me.grbAnullation.Location = New System.Drawing.Point(2, 0)
            Me.grbAnullation.Name = "grbAnullation"
            Me.grbAnullation.Size = New System.Drawing.Size(390, 231)
            Me.grbAnullation.TabIndex = 0
            Me.grbAnullation.TabStop = False
            '
            'txtIssueDate
            '
            Me.txtIssueDate.Enabled = False
            Me.txtIssueDate.Location = New System.Drawing.Point(144, 78)
            Me.txtIssueDate.Name = "txtIssueDate"
            Me.txtIssueDate.Size = New System.Drawing.Size(102, 22)
            Me.txtIssueDate.TabIndex = 13
            '
            'lblIssueDate
            '
            Me.lblIssueDate.AutoSize = True
            Me.lblIssueDate.Location = New System.Drawing.Point(10, 82)
            Me.lblIssueDate.Name = "lblIssueDate"
            Me.lblIssueDate.Size = New System.Drawing.Size(124, 17)
            Me.lblIssueDate.TabIndex = 12
            Me.lblIssueDate.Text = "Fecha de Emisión:"
            '
            'txtValue
            '
            Me.txtValue.Enabled = False
            Me.txtValue.Location = New System.Drawing.Point(143, 198)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(102, 22)
            Me.txtValue.TabIndex = 11
            '
            'lblValue
            '
            Me.lblValue.AutoSize = True
            Me.lblValue.Location = New System.Drawing.Point(10, 202)
            Me.lblValue.Name = "lblValue"
            Me.lblValue.Size = New System.Drawing.Size(45, 17)
            Me.lblValue.TabIndex = 10
            Me.lblValue.Text = "Valor:"
            '
            'txtBankNumber
            '
            Me.txtBankNumber.Enabled = False
            Me.txtBankNumber.Location = New System.Drawing.Point(143, 168)
            Me.txtBankNumber.Name = "txtBankNumber"
            Me.txtBankNumber.Size = New System.Drawing.Size(102, 22)
            Me.txtBankNumber.TabIndex = 9
            '
            'lblBankNumber
            '
            Me.lblBankNumber.AutoSize = True
            Me.lblBankNumber.Location = New System.Drawing.Point(10, 172)
            Me.lblBankNumber.Name = "lblBankNumber"
            Me.lblBankNumber.Size = New System.Drawing.Size(52, 17)
            Me.lblBankNumber.TabIndex = 8
            Me.lblBankNumber.Text = "Banco:"
            '
            'txtAccountNumber
            '
            Me.txtAccountNumber.Enabled = False
            Me.txtAccountNumber.Location = New System.Drawing.Point(144, 138)
            Me.txtAccountNumber.Name = "txtAccountNumber"
            Me.txtAccountNumber.Size = New System.Drawing.Size(237, 22)
            Me.txtAccountNumber.TabIndex = 7
            '
            'lblAccountNumber
            '
            Me.lblAccountNumber.AutoSize = True
            Me.lblAccountNumber.Location = New System.Drawing.Point(10, 142)
            Me.lblAccountNumber.Name = "lblAccountNumber"
            Me.lblAccountNumber.Size = New System.Drawing.Size(57, 17)
            Me.lblAccountNumber.TabIndex = 6
            Me.lblAccountNumber.Text = "Cuenta:"
            '
            'txtCheck
            '
            Me.txtCheck.Enabled = False
            Me.txtCheck.Location = New System.Drawing.Point(143, 108)
            Me.txtCheck.Name = "txtCheck"
            Me.txtCheck.Size = New System.Drawing.Size(237, 22)
            Me.txtCheck.TabIndex = 5
            '
            'lblCheckNumber
            '
            Me.lblCheckNumber.AutoSize = True
            Me.lblCheckNumber.Location = New System.Drawing.Point(10, 112)
            Me.lblCheckNumber.Name = "lblCheckNumber"
            Me.lblCheckNumber.Size = New System.Drawing.Size(61, 17)
            Me.lblCheckNumber.TabIndex = 4
            Me.lblCheckNumber.Text = "Cheque:"
            '
            'txtEgresoNumber
            '
            Me.txtEgresoNumber.Enabled = False
            Me.txtEgresoNumber.Location = New System.Drawing.Point(144, 48)
            Me.txtEgresoNumber.Name = "txtEgresoNumber"
            Me.txtEgresoNumber.Size = New System.Drawing.Size(102, 22)
            Me.txtEgresoNumber.TabIndex = 3
            '
            'lblEgresoNumber
            '
            Me.lblEgresoNumber.AutoSize = True
            Me.lblEgresoNumber.Location = New System.Drawing.Point(10, 52)
            Me.lblEgresoNumber.Name = "lblEgresoNumber"
            Me.lblEgresoNumber.Size = New System.Drawing.Size(131, 17)
            Me.lblEgresoNumber.TabIndex = 2
            Me.lblEgresoNumber.Text = "Número de Egreso:"
            '
            'txtName
            '
            Me.txtName.Enabled = False
            Me.txtName.Location = New System.Drawing.Point(144, 18)
            Me.txtName.Name = "txtName"
            Me.txtName.Size = New System.Drawing.Size(237, 22)
            Me.txtName.TabIndex = 1
            '
            'lblName
            '
            Me.lblName.AutoSize = True
            Me.lblName.Location = New System.Drawing.Point(10, 21)
            Me.lblName.Name = "lblName"
            Me.lblName.Size = New System.Drawing.Size(55, 17)
            Me.lblName.TabIndex = 0
            Me.lblName.Text = "Cliente:"
            '
            'btnCancel
            '
            Me.btnCancel.Location = New System.Drawing.Point(280, 249)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(90, 27)
            Me.btnCancel.TabIndex = 1
            Me.btnCancel.Text = "Cancelar"
            '
            'btnAnullate
            '
            Me.btnAnullate.Location = New System.Drawing.Point(182, 249)
            Me.btnAnullate.Name = "btnAnullate"
            Me.btnAnullate.Size = New System.Drawing.Size(90, 27)
            Me.btnAnullate.TabIndex = 2
            Me.btnAnullate.Text = "Anular"
            '
            'frmAnnulPayments
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(404, 242)
            Me.Controls.Add(Me.btnAnullate)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.grbAnullation)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmAnnulPayments"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Anulación de Egresos"
            Me.grbAnullation.ResumeLayout(False)
            Me.grbAnullation.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
#Region "VARIABLES"
        Private mstrCustomerName As String
        Private mintDocumentNumber As String
        Private mintInvoiceID As Integer
        Private mintInvoiceNumber As Integer
        Private mintAccountingDocumentID As Integer
        Private mintDocumId As Integer


        Private mblnOk As Boolean = False
#End Region

#Region "PROPERTIES"

        Public Property DocumId() As Integer
            Get
                Return mintDocumId
            End Get
            Set(ByVal Value As Integer)
                mintDocumId = Value
            End Set
        End Property


        Public Property Ok() As Boolean
            Get
                Return mblnOk
            End Get
            Set(ByVal Value As Boolean)
                mblnOk = Value
            End Set
        End Property

        Public Property CustomerName() As String
            Get
                Return mstrCustomerName
            End Get
            Set(ByVal Value As String)
                mstrCustomerName = Value
            End Set
        End Property

        Public Property DocumentNumber() As String
            Get
                Return mintDocumentNumber
            End Get
            Set(ByVal Value As String)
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

#End Region

        Private Sub frmAnularOutCome_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.txtName.Text = Me.CustomerName
            Me.txtValue.Text = Me.DocumentNumber.ToString
            LoadOutCome(Me.DocumentNumber)
        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            Me.Close()
        End Sub

        Private Sub btnAnullate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAnullate.Click
            Dim Result As Windows.Forms.DialogResult
            Dim bAnulCheque As Boolean

            If MsgBox("¡Desea anular el egreso?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                If ValidateExistChecks() > 0 Then
                    Result = MessageBox.Show("Desea anular los cheques asociados al egreso?", "Tesoreria", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    If Result = DialogResult.Yes Then
                        Result = MessageBox.Show("El proceso de anulacion de cheques no se puede deshacer" & vbNewLine & _
                                                  "Desea anular los cheques contenidos en el egreso?", "Tesoreria", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                        If Result = DialogResult.Yes Then
                            bAnulCheque = True
                        End If
                    End If
                End If

                If SaveAnulation(bAnulCheque) = False Then
                    MsgBox("¡No se pudo anular el egreso!")
                    mblnOk = False
                Else
                    mblnOk = True
                End If
            Else
                MsgBox("¡Ha cancelado la anulación!")
                mblnOk = False
            End If

            Me.Close()
        End Sub

        Function ValidateExistChecks() As Integer

            Dim objTreasury As New Treasury.Treasury.clsPayments

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.Documentnumber1 = Me.DocumentNumber
                ValidateExistChecks = objTreasury.ValidateExistChecks()

            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function SaveAnulation(ByVal bAnulCheque As Boolean) As Boolean
            Dim objTreasury As New Treasury.Treasury.clsPayments
            Dim blnOk As Boolean = False

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.Documentnumber1 = Me.DocumentNumber

                If IsDBNull(Me.DocumId) Then
                    Me.DocumId = 5
                End If
                objTreasury.DocumId = Me.DocumId

                objTreasury.SavePaymentAnnulation(bAnulCheque, gstrUsuario)
                blnOk = True

            Catch ex As Exception
                MsgBox(ex.ToString)
                blnOk = False
            Finally
                objTreasury = Nothing
            End Try
            Return blnOk
        End Function

        Private Sub LoadOutCome(ByVal intOutCome As String)
            Dim objTreasury As New Treasury.TreasuryWithdrawal

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.DocumentNumber = intOutCome

                If IsDBNull(Me.DocumId) Then
                    Me.DocumId = 5
                End If
                objTreasury.DocumId = Me.DocumId

                objTreasury.LoadOutCome()
                With objTreasury

                    Me.txtBankNumber.Text = .BankName
                    Me.txtAccountNumber.Text = .AccountNumber
                    Me.txtCheck.Text = .CheckStockID
                    Me.txtIssueDate.Text = .IssueDate
                    Me.txtValue.Text = .Value
                    Me.txtEgresoNumber.Text = .DocumentNumber.ToString
                    Me.txtName.Text = .Beneficiary

                End With

            Catch ex As Exception
                MsgBox("No se pudo cargar el egreso a anular" & ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Sub
    End Class
End Namespace

