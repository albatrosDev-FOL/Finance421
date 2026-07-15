Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmDifferedTransactionsDetail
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
        Friend WithEvents lblAccount As System.Windows.Forms.Label
        Friend WithEvents lblObservation As System.Windows.Forms.Label
        Friend WithEvents lblAmount As System.Windows.Forms.Label
        Friend WithEvents lblThridParty As System.Windows.Forms.Label
        Friend WithEvents lblBase As System.Windows.Forms.Label
        Friend WithEvents txtAccount As System.Windows.Forms.TextBox
        Friend WithEvents txtThridParty As System.Windows.Forms.TextBox
        Friend WithEvents txtBase As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearchAccount As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSearchThridParty As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSave As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents optDebit As System.Windows.Forms.RadioButton
        Friend WithEvents optCredit As System.Windows.Forms.RadioButton
        Friend WithEvents txtDetail As System.Windows.Forms.TextBox
        Friend WithEvents cboListCostCenter As System.Windows.Forms.ComboBox
        Friend WithEvents lblCostCenter As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.optCredit = New System.Windows.Forms.RadioButton()
            Me.optDebit = New System.Windows.Forms.RadioButton()
            Me.cmdSave = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdSearchThridParty = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdSearchAccount = New IntegraMenuUserC.uscIntegraBoton()
            Me.cboListCostCenter = New System.Windows.Forms.ComboBox()
            Me.txtBase = New System.Windows.Forms.TextBox()
            Me.txtThridParty = New System.Windows.Forms.TextBox()
            Me.txtDetail = New System.Windows.Forms.TextBox()
            Me.txtAccount = New System.Windows.Forms.TextBox()
            Me.lblBase = New IntegraMenuUserC.uscLabel()
            Me.lblCostCenter = New IntegraMenuUserC.uscLabel()
            Me.lblThridParty = New IntegraMenuUserC.uscLabel()
            Me.lblAmount = New IntegraMenuUserC.uscLabel()
            Me.lblObservation = New IntegraMenuUserC.uscLabel()
            Me.lblAccount = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optCredit)
            Me.GroupBox1.Controls.Add(Me.optDebit)
            Me.GroupBox1.Controls.Add(Me.cmdSave)
            Me.GroupBox1.Controls.Add(Me.cmdSearchThridParty)
            Me.GroupBox1.Controls.Add(Me.cmdSearchAccount)
            Me.GroupBox1.Controls.Add(Me.cboListCostCenter)
            Me.GroupBox1.Controls.Add(Me.txtBase)
            Me.GroupBox1.Controls.Add(Me.txtThridParty)
            Me.GroupBox1.Controls.Add(Me.txtDetail)
            Me.GroupBox1.Controls.Add(Me.txtAccount)
            Me.GroupBox1.Controls.Add(Me.lblBase)
            Me.GroupBox1.Controls.Add(Me.lblCostCenter)
            Me.GroupBox1.Controls.Add(Me.lblThridParty)
            Me.GroupBox1.Controls.Add(Me.lblAmount)
            Me.GroupBox1.Controls.Add(Me.lblObservation)
            Me.GroupBox1.Controls.Add(Me.lblAccount)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(542, 261)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'optCredit
            '
            Me.optCredit.Location = New System.Drawing.Point(210, 149)
            Me.optCredit.Name = "optCredit"
            Me.optCredit.Size = New System.Drawing.Size(77, 28)
            Me.optCredit.TabIndex = 7
            Me.optCredit.Text = "Crédito"
            '
            'optDebit
            '
            Me.optDebit.Location = New System.Drawing.Point(126, 149)
            Me.optDebit.Name = "optDebit"
            Me.optDebit.Size = New System.Drawing.Size(77, 28)
            Me.optDebit.TabIndex = 6
            Me.optDebit.Text = "Débito"
            '
            'cmdSave
            '
            Me.cmdSave.Location = New System.Drawing.Point(440, 227)
            Me.cmdSave.Name = "cmdSave"
            Me.cmdSave.Size = New System.Drawing.Size(90, 27)
            Me.cmdSave.TabIndex = 9
            Me.cmdSave.Text = "Grabar"
            '
            'cmdSearchThridParty
            '
            Me.cmdSearchThridParty.Location = New System.Drawing.Point(497, 87)
            Me.cmdSearchThridParty.Name = "cmdSearchThridParty"
            Me.cmdSearchThridParty.Size = New System.Drawing.Size(33, 26)
            Me.cmdSearchThridParty.TabIndex = 4
            Me.cmdSearchThridParty.Text = "..."
            Me.cmdSearchThridParty.Visible = False
            '
            'cmdSearchAccount
            '
            Me.cmdSearchAccount.Location = New System.Drawing.Point(497, 25)
            Me.cmdSearchAccount.Name = "cmdSearchAccount"
            Me.cmdSearchAccount.Size = New System.Drawing.Size(33, 27)
            Me.cmdSearchAccount.TabIndex = 1
            Me.cmdSearchAccount.Text = "..."
            '
            'cboListCostCenter
            '
            Me.cboListCostCenter.Location = New System.Drawing.Point(126, 58)
            Me.cboListCostCenter.Name = "cboListCostCenter"
            Me.cboListCostCenter.Size = New System.Drawing.Size(364, 24)
            Me.cboListCostCenter.TabIndex = 2
            Me.cboListCostCenter.Visible = False
            '
            'txtBase
            '
            Me.txtBase.Location = New System.Drawing.Point(126, 183)
            Me.txtBase.Name = "txtBase"
            Me.txtBase.Size = New System.Drawing.Size(364, 22)
            Me.txtBase.TabIndex = 8
            Me.txtBase.Visible = False
            '
            'txtThridParty
            '
            Me.txtThridParty.Enabled = False
            Me.txtThridParty.Location = New System.Drawing.Point(126, 89)
            Me.txtThridParty.Name = "txtThridParty"
            Me.txtThridParty.Size = New System.Drawing.Size(364, 22)
            Me.txtThridParty.TabIndex = 3
            Me.txtThridParty.Visible = False
            '
            'txtDetail
            '
            Me.txtDetail.Location = New System.Drawing.Point(126, 119)
            Me.txtDetail.Name = "txtDetail"
            Me.txtDetail.Size = New System.Drawing.Size(364, 22)
            Me.txtDetail.TabIndex = 5
            '
            'txtAccount
            '
            Me.txtAccount.Enabled = False
            Me.txtAccount.Location = New System.Drawing.Point(126, 28)
            Me.txtAccount.Name = "txtAccount"
            Me.txtAccount.Size = New System.Drawing.Size(364, 22)
            Me.txtAccount.TabIndex = 0
            '
            'lblBase
            '
            Me.lblBase.AutoSize = True
            Me.lblBase.Location = New System.Drawing.Point(16, 187)
            Me.lblBase.Name = "lblBase"
            Me.lblBase.Size = New System.Drawing.Size(40, 17)
            Me.lblBase.TabIndex = 5
            Me.lblBase.Text = "Base"
            Me.lblBase.Visible = False
            '
            'lblCostCenter
            '
            Me.lblCostCenter.AutoSize = True
            Me.lblCostCenter.Location = New System.Drawing.Point(16, 61)
            Me.lblCostCenter.Name = "lblCostCenter"
            Me.lblCostCenter.Size = New System.Drawing.Size(110, 17)
            Me.lblCostCenter.TabIndex = 4
            Me.lblCostCenter.Text = "Centro de Costo"
            Me.lblCostCenter.Visible = False
            '
            'lblThridParty
            '
            Me.lblThridParty.AutoSize = True
            Me.lblThridParty.Location = New System.Drawing.Point(16, 92)
            Me.lblThridParty.Name = "lblThridParty"
            Me.lblThridParty.Size = New System.Drawing.Size(58, 17)
            Me.lblThridParty.TabIndex = 3
            Me.lblThridParty.Text = "Tercero"
            Me.lblThridParty.Visible = False
            '
            'lblAmount
            '
            Me.lblAmount.AutoSize = True
            Me.lblAmount.Location = New System.Drawing.Point(16, 122)
            Me.lblAmount.Name = "lblAmount"
            Me.lblAmount.Size = New System.Drawing.Size(52, 17)
            Me.lblAmount.TabIndex = 2
            Me.lblAmount.Text = "Detalle"
            '
            'lblObservation
            '
            Me.lblObservation.AutoSize = True
            Me.lblObservation.Location = New System.Drawing.Point(16, 156)
            Me.lblObservation.Name = "lblObservation"
            Me.lblObservation.Size = New System.Drawing.Size(36, 17)
            Me.lblObservation.TabIndex = 1
            Me.lblObservation.Text = "Tipo"
            '
            'lblAccount
            '
            Me.lblAccount.AutoSize = True
            Me.lblAccount.Location = New System.Drawing.Point(16, 30)
            Me.lblAccount.Name = "lblAccount"
            Me.lblAccount.Size = New System.Drawing.Size(113, 17)
            Me.lblAccount.TabIndex = 0
            Me.lblAccount.Text = "Cuenta Contable"
            '
            'frmDifferedTransactionsDetail
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(565, 283)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmDifferedTransactionsDetail"
            Me.Text = "Diferidos"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mintRowNumber As Integer
        Private mblnEdit As Boolean
        Private mdsDetails As DataSet
        Private mobjAccount As Accounts.clsAccounts
        Private mintThirdPartyID As Integer
        Private mstrThirdPartyName As String
        Private mintDifferedTransactionID As Integer

        Public Property RowNumber() As Integer
            Get
                Return mintRowNumber
            End Get
            Set(ByVal Value As Integer)
                mintRowNumber = Value
            End Set
        End Property

        Public Property blnEdit() As Boolean
            Get
                Return mblnEdit
            End Get
            Set(ByVal Value As Boolean)
                mblnEdit = Value
            End Set
        End Property

        Public Property Details() As DataSet
            Get
                Return mdsDetails
            End Get
            Set(ByVal Value As DataSet)
                mdsDetails = Value
            End Set
        End Property

        Public Property DifferedTransactionID() As Integer
            Get
                Return mintDifferedTransactionID
            End Get
            Set(ByVal Value As Integer)
                mintDifferedTransactionID = Value
            End Set
        End Property

        Private Sub cmdSearchAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchAccount.Click
            Dim objfrmSearchAccount As New frmAccountsSearch

            gTlbSaveToolBarState(Me.Name)

            objfrmSearchAccount.ShowDialog()

            If objfrmSearchAccount.OK = True Then
                mobjAccount = objfrmSearchAccount.Account

                Me.txtAccount.Text = mobjAccount.AccountCode

                Call mValidateAccount()
            End If

            objfrmSearchAccount = Nothing

            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub cmdSearchThridParty_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchThridParty.Click
            Dim objfrmSearchCustomer As New frmCustomerSearch

            objfrmSearchCustomer.ThirdPartyTypeID = 0

            gTlbSaveToolBarState(Me.Name)

            objfrmSearchCustomer.ShowDialog()

            If objfrmSearchCustomer.OK = True Then
                mintThirdPartyID = objfrmSearchCustomer.ThridPartyID
                mstrThirdPartyName = objfrmSearchCustomer.ThirdPartyName
                Me.txtThridParty.Text = objfrmSearchCustomer.ThirdPartyName
            End If

            objfrmSearchCustomer = Nothing

            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmDifferedTransactionsDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbSaveToolBarState(Me.Name)

            If blnEdit = True Then
                Call mLoadAccount()

                Call mLoadDetails()

                Call mValidateAccount()
            End If

            Call mLoadCostCenter()
        End Sub

        Private Sub mLoadCostCenter()
            Dim objCostCenter As New CostCenters.clsCostCenters
            Dim dsCostCenter As DataSet

            Try
                With objCostCenter
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyID = gintTravelAgencyID
                    .Code = ""
                    .Name = ""

                    dsCostCenter = .List
                End With

                Me.cboListCostCenter.DataSource = Nothing
                Me.cboListCostCenter.Items.Clear()

                Me.cboListCostCenter.DataSource = dsCostCenter.Tables(0)
                Me.cboListCostCenter.DisplayMember = "Code"
                Me.cboListCostCenter.ValueMember = "ID"

                If mdsDetails.Tables(0).Rows.Count > 0 Then
                    Me.cboListCostCenter.SelectedValue = mdsDetails.Tables(0).Rows(mintRowNumber).Item("CostCenterID")
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objCostCenter = Nothing
            End Try
        End Sub

        Private Sub mLoadDetails()
            Me.txtAccount.Text = mobjAccount.Name
            If Not IsDBNull(mdsDetails.Tables(0).Rows(mintRowNumber).Item("ThirdPartyName")) Then Me.txtThridParty.Text = mdsDetails.Tables(0).Rows(mintRowNumber).Item("ThirdPartyName")
            If Not IsDBNull(mdsDetails.Tables(0).Rows(mintRowNumber).Item("ThirdPartyID")) Then mintThirdPartyID = mdsDetails.Tables(0).Rows(mintRowNumber).Item("ThirdPartyID")
            If Not IsDBNull(mdsDetails.Tables(0).Rows(mintRowNumber).Item("ThirdPartyName")) Then mstrThirdPartyName = mdsDetails.Tables(0).Rows(mintRowNumber).Item("ThirdPartyName")

            If Not IsDBNull(mdsDetails.Tables(0).Rows(mintRowNumber).Item("CostCenterID")) Then Me.cboListCostCenter.SelectedValue = mdsDetails.Tables(0).Rows(mintRowNumber).Item("CostCenterID")
            If Not IsDBNull(mdsDetails.Tables(0).Rows(mintRowNumber).Item("Detail")) Then Me.txtDetail.Text = mdsDetails.Tables(0).Rows(mintRowNumber).Item("Detail")

            If Not IsDBNull(mdsDetails.Tables(0).Rows(mintRowNumber).Item("Type")) Then
                If mdsDetails.Tables(0).Rows(mintRowNumber).Item("Type") = "D" Then
                    Me.optDebit.Checked = True

                ElseIf mdsDetails.Tables(0).Rows(mintRowNumber).Item("Type") = "C" Then
                    Me.optCredit.Checked = True
                End If
            End If

            If Not IsDBNull(mdsDetails.Tables(0).Rows(mintRowNumber).Item("Base")) Then
                Me.txtBase.Text = mdsDetails.Tables(0).Rows(mintRowNumber).Item("Base")
            End If
        End Sub

        Private Sub mLoadAccount()
            Dim objAccount As New Accounts.clsAccounts

            Try
                With objAccount
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mdsDetails.Tables(0).Rows(mintRowNumber).Item("AccountID")

                    .Load()

                    mobjAccount = objAccount
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objAccount = Nothing
            End Try
        End Sub

        Private Sub mLoadThridParty()
            Dim objThridParty As New ThirdParties.clsThirdParties

            Try
                With objThridParty
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mdsDetails.Tables(0).Rows(mintRowNumber).Item("ThridPartyID")

                    .Load()

                    mstrThirdPartyName = .FirstName & Space(2) & .LastName
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objThridParty = Nothing
            End Try
        End Sub

        Private Sub mValidateAccount()
            If mobjAccount.AccountCharacteristicID > 0 Then
                Me.lblBase.Visible = True
                Me.txtBase.Visible = True
                Me.lblThridParty.Visible = True
                Me.txtThridParty.Visible = True
                Me.cmdSearchThridParty.Visible = True
            End If

            If mobjAccount.ThirdParty = True Then
                Me.lblThridParty.Visible = True
                Me.txtThridParty.Visible = True
                Me.cmdSearchThridParty.Visible = True
            End If

            If mobjAccount.CostCenter = True Then
                Me.lblCostCenter.Visible = True
                Me.cboListCostCenter.Visible = True
            End If
        End Sub

        Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click
            Dim objRow As DataRow

            If mblnEdit = True Then
                mdsDetails.Tables(0).Rows(mintRowNumber).Item("AccountID") = mobjAccount.ID
                mdsDetails.Tables(0).Rows(mintRowNumber).Item("AccountCode") = mobjAccount.AccountCode

                If Me.cboListCostCenter.Visible = True Then
                    mdsDetails.Tables(0).Rows(mintRowNumber).Item("CostCenterID") = Me.cboListCostCenter.SelectedValue
                    mdsDetails.Tables(0).Rows(mintRowNumber).Item("CostCenterCode") = Me.cboListCostCenter.Text

                Else
                    mdsDetails.Tables(0).Rows(mintRowNumber).Item("CostCenterID") = 0
                End If

                If Me.txtThridParty.Visible = True Then
                    mdsDetails.Tables(0).Rows(mintRowNumber).Item("ThirdPartyID") = mintThirdPartyID
                    mdsDetails.Tables(0).Rows(mintRowNumber).Item("ThirdPartyName") = mstrThirdPartyName

                Else
                    mdsDetails.Tables(0).Rows(mintRowNumber).Item("ThirdPartyID") = 0
                End If

                mdsDetails.Tables(0).Rows(mintRowNumber).Item("Detail") = Me.txtDetail.Text

                If Me.optCredit.Checked = True Then
                    mdsDetails.Tables(0).Rows(mintRowNumber).Item("Type") = "C"

                ElseIf Me.optDebit.Checked = True Then
                    mdsDetails.Tables(0).Rows(mintRowNumber).Item("Type") = "D"
                End If

                If Me.txtBase.Visible = True Then
                    mdsDetails.Tables(0).Rows(mintRowNumber).Item("Base") = CType(Me.txtBase.Text, Decimal)
                Else
                    mdsDetails.Tables(0).Rows(mintRowNumber).Item("Base") = 0.0
                End If

            Else
                objRow = mdsDetails.Tables("Details").NewRow
                objRow("ID") = 0
                objRow("DifferedID") = mintDifferedTransactionID
                objRow("AccountID") = mobjAccount.ID
                objRow("AccountCode") = mobjAccount.AccountCode

                If Me.cboListCostCenter.Visible = True Then
                    objRow("CostCenterID") = Me.cboListCostCenter.SelectedValue
                    objRow("CostCenterCode") = Me.cboListCostCenter.Text
                Else
                    objRow("CostCenterID") = 0
                End If

                If Me.txtThridParty.Visible = True Then
                    objRow("ThirdPartyID") = mintThirdPartyID
                    objRow("ThirdPartyName") = mstrThirdPartyName
                Else
                    objRow("ThirdPartyID") = 0
                End If

                objRow("Detail") = Me.txtDetail.Text

                If Me.optCredit.Checked = True Then
                    objRow("Type") = "C"

                ElseIf Me.optDebit.Checked = True Then
                    objRow("Type") = "D"
                End If

                If Me.txtBase.Visible = True Then
                    objRow("Base") = CType(Me.txtBase.Text, Decimal)
                Else
                    objRow("Base") = 0.0
                End If

                mdsDetails.Tables("Details").Rows.Add(objRow)
            End If

            mblnEdit = False

            Me.Close()
        End Sub

        Private Sub frmDifferedTransactionsDetail_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmDifferedTransactionsDetail_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub frmDifferedTransactionsDetail_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            gTlbActivateNavigation()
            gTlbActivatedEdition()
        End Sub

        Private Sub txtBase_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBase.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub
    End Class
End Namespace

