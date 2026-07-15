Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class CriteriesBankingConciliation
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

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
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents txtActualBalance As System.Windows.Forms.TextBox
        Friend WithEvents lblLastBalance As System.Windows.Forms.Label
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents cboTreasuryAccount As System.Windows.Forms.ComboBox
        Friend WithEvents txtSaldoAnterior As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CriteriesBankingConciliation))
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtActualBalance = New System.Windows.Forms.TextBox()
        Me.lblLastBalance = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.cboTreasuryAccount = New System.Windows.Forms.ComboBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.txtSaldoAnterior = New System.Windows.Forms.TextBox()
        Me.SuspendLayout
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"),System.Windows.Forms.ImageListStreamer)
        Me.imageList1.Images.SetKeyName(0, "add.png")
        Me.imageList1.Images.SetKeyName(1, "back.png")
        Me.imageList1.Images.SetKeyName(2, "cancel.png")
        Me.imageList1.Images.SetKeyName(3, "delete.png")
        Me.imageList1.Images.SetKeyName(4, "edit.png")
        Me.imageList1.Images.SetKeyName(5, "i.png")
        Me.imageList1.Images.SetKeyName(6, "next.png")
        Me.imageList1.Images.SetKeyName(7, "play.png")
        Me.imageList1.Images.SetKeyName(8, "save.png")
        Me.imageList1.Images.SetKeyName(9, "search.png")
        Me.imageList1.Images.SetKeyName(10, "settings.png")
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(14, 95)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(116, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Saldo extracto anterior:"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(14, 141)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(107, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Saldo extracto actual"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(14, 170)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(88, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Fecha a conciliar"
        '
        'cmdOk
        '
        Me.cmdOk.Location = New System.Drawing.Point(300, 191)
        Me.cmdOk.Name = "cmdOk"
        Me.cmdOk.Size = New System.Drawing.Size(90, 23)
        Me.cmdOk.TabIndex = 6
        Me.cmdOk.Text = "Aceptar"
        '
        'txtActualBalance
        '
        Me.txtActualBalance.Location = New System.Drawing.Point(166, 138)
        Me.txtActualBalance.Name = "txtActualBalance"
        Me.txtActualBalance.Size = New System.Drawing.Size(224, 20)
        Me.txtActualBalance.TabIndex = 3
        '
        'lblLastBalance
        '
        Me.lblLastBalance.Location = New System.Drawing.Point(166, 115)
        Me.lblLastBalance.Name = "lblLastBalance"
        Me.lblLastBalance.Size = New System.Drawing.Size(224, 20)
        Me.lblLastBalance.TabIndex = 6
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFinalDate.Location = New System.Drawing.Point(166, 164)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(128, 20)
        Me.dtpFinalDate.TabIndex = 4
        Me.dtpFinalDate.Value = New Date(2005, 7, 22, 0, 0, 0, 0)
        '
        'cboTreasuryAccount
        '
        Me.cboTreasuryAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTreasuryAccount.Location = New System.Drawing.Point(166, 65)
        Me.cboTreasuryAccount.Name = "cboTreasuryAccount"
        Me.cboTreasuryAccount.Size = New System.Drawing.Size(224, 21)
        Me.cboTreasuryAccount.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(14, 68)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(44, 13)
        Me.Label4.TabIndex = 17
        Me.Label4.Text = "Cuenta:"
        '
        'txtSaldoAnterior
        '
        Me.txtSaldoAnterior.Location = New System.Drawing.Point(166, 92)
        Me.txtSaldoAnterior.Name = "txtSaldoAnterior"
        Me.txtSaldoAnterior.Size = New System.Drawing.Size(224, 20)
        Me.txtSaldoAnterior.TabIndex = 2
        Me.txtSaldoAnterior.Visible = false
        '
        'CriteriesBankingConciliation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.txtSaldoAnterior)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.cboTreasuryAccount)
        Me.Controls.Add(Me.dtpFinalDate)
        Me.Controls.Add(Me.lblLastBalance)
        Me.Controls.Add(Me.txtActualBalance)
        Me.Controls.Add(Me.cmdOk)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "CriteriesBankingConciliation"
        Me.Size = New System.Drawing.Size(493, 234)
        Me.Controls.SetChildIndex(Me.Label1, 0)
        Me.Controls.SetChildIndex(Me.Label2, 0)
        Me.Controls.SetChildIndex(Me.Label3, 0)
        Me.Controls.SetChildIndex(Me.cmdOk, 0)
        Me.Controls.SetChildIndex(Me.txtActualBalance, 0)
        Me.Controls.SetChildIndex(Me.lblLastBalance, 0)
        Me.Controls.SetChildIndex(Me.dtpFinalDate, 0)
        Me.Controls.SetChildIndex(Me.cboTreasuryAccount, 0)
        Me.Controls.SetChildIndex(Me.Label4, 0)
        Me.Controls.SetChildIndex(Me.txtSaldoAnterior, 0)
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

#End Region
        Dim CORNER As New Drawing.Point(0, 0)
        Public mstrDescription As String

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click

            Dim dValAntes As Decimal
            If Me.txtSaldoAnterior.Visible Then
                dValAntes = Me.txtSaldoAnterior.Text
            Else
                dValAntes = Me.lblLastBalance.Text
            End If


            If Not String.IsNullOrEmpty(dValAntes) Then

                If Not String.IsNullOrEmpty(Me.txtActualBalance.Text) Then
                    If IsNumeric(dValAntes) Then
                        If IsNumeric(Me.txtActualBalance.Text) Then
                            Dim objfrmBankingConciliation As BankingConciliation
                            mstrDescription = Me.cboTreasuryAccount.Text
                            Call LoadLastTreasuryConciliation()

                            If ValidateConciliation() = False Then
                                'If Val(Me.txtActualBalance.Text) > 0 Then

                                'If ValidateLastBalance() = False Then
                                '    '    Dim objSaveLastBalance As New SaveLastBalance

                                '    '    objSaveLastBalance.BankId = LoadBankingID()
                                '    '    objSaveLastBalance.AccountNumber = LoadAccountNumber()
                                '    Me.lblLastBalance.Visible = False
                                '    Me.txtSaldoAnterior.Visible = True

                                '    '-------------------------------------------------------------
                                'End If
                                objfrmBankingConciliation = New BankingConciliation
                                objfrmBankingConciliation.BankID = LoadBankingID()
                                objfrmBankingConciliation.AccountNumber = LoadAccountNumber()
                                objfrmBankingConciliation.BankingConciliationDate = dtpFinalDate.Value
                                If Me.lblLastBalance.Visible = True Then
                                    objfrmBankingConciliation.Balance = lblLastBalance.Text
                                ElseIf Me.txtSaldoAnterior.Visible = True Then
                                    objfrmBankingConciliation.Balance = Me.txtSaldoAnterior.Text
                                End If
                                objfrmBankingConciliation.BalanceBancos = txtActualBalance.Text
                                objfrmBankingConciliation.BankName = mstrDescription
                                ' objfrmBankingConciliation.MdiParent = Me.MdiParent

                                objfrmBankingConciliation.Show()

                                RaiseEvent Desechar(Me.tagID)
                                Me.Dispose()
                                'Else
                                '   MsgBox("Ingrese un valor para el Saldo del Extracto Actual", MsgBoxStyle.Critical, "Conciliación Bancaria Manual")

                                'End If
                            Else
                                MsgBox("El mes ingresado ya se encuentra conciliado", MsgBoxStyle.Critical, "Conciliación Bancaria Manual")

                            End If
                        End If
                    End If

                Else
                    MsgBox("Por favor digite un valor para el Saldo extracto actual", MsgBoxStyle.Critical, "Conciliación Bancaria Manual")
                End If
            Else
                MsgBox("Por favor digite un valor para el Saldo extracto anterior", MsgBoxStyle.Critical, "Conciliación Bancaria Manual")
            End If


        End Sub

        Private Function ValidateConciliation() As Boolean
            Dim objTreasuryConciliation As New TreasuryConciliation.clsTreasuryConciliation
            Dim mdecLastBankingConciliationValue As Decimal
            Dim mintBankID As Integer
            Dim mstrBankingConciliationDate As String

            objTreasuryConciliation.TravelAgencyBranchID = gintTravelAgencyBranchID
            objTreasuryConciliation.BankID = LoadBankingID()
            objTreasuryConciliation.AccountNumber = LoadAccountNumber()
            objTreasuryConciliation.BankingConciliationDate = dtpFinalDate.Value

            objTreasuryConciliation.UdlFileName = gstrBackOfficeUDLName

            ValidateConciliation = objTreasuryConciliation.ExistTreasuryConciliation

            objTreasuryConciliation = Nothing
        End Function
        Private Function ValidateLastBalance() As Boolean
            Dim objTreasuryConciliation As New TreasuryConciliation.clsTreasuryConciliation
            Dim mdecLastBankingConciliationValue As Decimal
            Dim mintBankID As Integer
            Dim mstrBankingConciliationDate As String

            objTreasuryConciliation.TravelAgencyBranchID = gintTravelAgencyBranchID
            objTreasuryConciliation.BankID = LoadBankingID()
            objTreasuryConciliation.AccountNumber = LoadAccountNumber()
            objTreasuryConciliation.BankingConciliationDate = dtpFinalDate.Value

            objTreasuryConciliation.UdlFileName = gstrBackOfficeUDLName

            ValidateLastBalance = objTreasuryConciliation.ExistLastBalance()

            objTreasuryConciliation = Nothing
        End Function

        Private Function ListAccountsNumber(ByVal onlyactive As Boolean)
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                RemoveHandler cboTreasuryAccount.SelectedValueChanged, AddressOf cboTreasuryAccount_SelectedValueChanged

                dsDataSet = objTreasury.ListNumberAndBank(onlyactive)
                Me.cboTreasuryAccount.DataSource = dsDataSet.Tables(0)
                Me.cboTreasuryAccount.DisplayMember = "BankAndNumber"
                Me.cboTreasuryAccount.ValueMember = "BankIDAndNumber"

                AddHandler cboTreasuryAccount.SelectedValueChanged, AddressOf cboTreasuryAccount_SelectedValueChanged
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub CriteriesBankingConciliation_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.dtpFinalDate.Value = Now
            Call ListAccountsNumber(True)
            If ValidateLastBalance() = False Then
                Me.lblLastBalance.Visible = False
                Me.txtSaldoAnterior.Visible = True
            Else
                Me.lblLastBalance.Visible = True
                Me.txtSaldoAnterior.Visible = False
            End If

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub LoadLastTreasuryConciliation()
            Dim objTreasuryConciliation As New TreasuryConciliation.clsTreasuryConciliation
            Dim mdecLastBankingConciliationValue As Decimal
            Dim mintBankID As Integer
            Dim mstrBankingConciliationDate As String

            objTreasuryConciliation.TravelAgencyBranchID = gintTravelAgencyBranchID
            objTreasuryConciliation.BankID = LoadBankingID()
            objTreasuryConciliation.AccountNumber = LoadAccountNumber()
            objTreasuryConciliation.BankingConciliationDate = dtpFinalDate.Value

            objTreasuryConciliation.UdlFileName = gstrBackOfficeUDLName

            mdecLastBankingConciliationValue = objTreasuryConciliation.LoadTreasuryConciliation

            If mdecLastBankingConciliationValue = -1 Then

                mdecLastBankingConciliationValue = objTreasuryConciliation.LoadInitialAmount
            End If

            lblLastBalance.Text = Format(mdecLastBankingConciliationValue, "###,###,##0.00")
            objTreasuryConciliation = Nothing
        End Sub

        Private Function LoadBankingID() As Integer
            Dim mintPosFinal As Integer

            mintPosFinal = InStr(cboTreasuryAccount.SelectedValue, "-", CompareMethod.Text)
            LoadBankingID = CInt(Mid(cboTreasuryAccount.SelectedValue, 1, mintPosFinal - 1))
        End Function

        Private Function LoadAccountNumber() As String
            Dim mintPosInitial As Integer

            mintPosInitial = InStr(cboTreasuryAccount.SelectedValue, "-", CompareMethod.Text)
            LoadAccountNumber = Mid(cboTreasuryAccount.SelectedValue, mintPosInitial + 1, Len(cboTreasuryAccount.SelectedValue))
        End Function

        Private Sub cboTreasuryAccount_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboTreasuryAccount.SelectedValueChanged
            mstrDescription = Me.cboTreasuryAccount.Text

            If ValidateLastBalance() = False Then
                Me.lblLastBalance.Visible = False
                Me.txtSaldoAnterior.Visible = True
            Else
                Me.lblLastBalance.Visible = True
                Me.txtSaldoAnterior.Visible = False
            End If
            Call LoadLastTreasuryConciliation()
        End Sub

        Public Overrides Sub ToolBarClick(intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
        'Private Sub CriteriesBankingConciliation_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub CriteriesBankingConciliation_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub
    End Class

End Namespace
