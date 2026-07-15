Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmSearchClosing
        ' Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
        Private objParameters As Collection
        Private objDatabase As DataBaseCompV2.clsDbOperation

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
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents lblCashTreassuryAccount As System.Windows.Forms.Label
        Friend WithEvents cboCashAccountNumber As System.Windows.Forms.ComboBox
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSearchClosing))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.lblCashTreassuryAccount = New IntegraMenuUserC.uscLabel()
            Me.cboCashAccountNumber = New System.Windows.Forms.ComboBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.btnSearch = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
            'Me.imageList1.Images.SetKeyName(0, "add.png")
            'Me.imageList1.Images.SetKeyName(1, "back.png")
            'Me.imageList1.Images.SetKeyName(2, "cancel.png")
            'Me.imageList1.Images.SetKeyName(3, "delete.png")
            'Me.imageList1.Images.SetKeyName(4, "edit.png")
            'Me.imageList1.Images.SetKeyName(5, "i.png")
            'Me.imageList1.Images.SetKeyName(6, "next.png")
            'Me.imageList1.Images.SetKeyName(7, "play.png")
            'Me.imageList1.Images.SetKeyName(8, "save.png")
            'Me.imageList1.Images.SetKeyName(9, "search.png")
            'Me.imageList1.Images.SetKeyName(10, "settings.png")
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.lblCashTreassuryAccount)
            Me.GroupBox1.Controls.Add(Me.cboCashAccountNumber)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.dtpFinalDate)
            Me.GroupBox1.Controls.Add(Me.dtpInitialDate)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 51)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(340, 104)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'lblCashTreassuryAccount
            '
            Me.lblCashTreassuryAccount.AutoSize = True
            Me.lblCashTreassuryAccount.Location = New System.Drawing.Point(15, 74)
            Me.lblCashTreassuryAccount.Name = "lblCashTreassuryAccount"
            Me.lblCashTreassuryAccount.Size = New System.Drawing.Size(31, 13)
            Me.lblCashTreassuryAccount.TabIndex = 58
            Me.lblCashTreassuryAccount.Text = "Caja:"
            '
            'cboCashAccountNumber
            '
            Me.cboCashAccountNumber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCashAccountNumber.Location = New System.Drawing.Point(62, 71)
            Me.cboCashAccountNumber.Name = "cboCashAccountNumber"
            Me.cboCashAccountNumber.Size = New System.Drawing.Size(266, 21)
            Me.cboCashAccountNumber.TabIndex = 57
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(15, 51)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(38, 13)
            Me.Label2.TabIndex = 3
            Me.Label2.Text = "Hasta:"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(15, 25)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(41, 13)
            Me.Label1.TabIndex = 2
            Me.Label1.Text = "Desde:"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(62, 45)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(266, 20)
            Me.dtpFinalDate.TabIndex = 1
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(62, 19)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(266, 20)
            Me.dtpInitialDate.TabIndex = 0
            '
            'btnCancel
            '
            Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnCancel.Location = New System.Drawing.Point(256, 161)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(75, 23)
            Me.btnCancel.TabIndex = 4
            Me.btnCancel.Text = "Cancelar"
            '
            'btnSearch
            '
            Me.btnSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnSearch.Location = New System.Drawing.Point(175, 161)
            Me.btnSearch.Name = "btnSearch"
            Me.btnSearch.Size = New System.Drawing.Size(75, 23)
            Me.btnSearch.TabIndex = 3
            Me.btnSearch.Text = "Aceptar"
            '
            'frmSearchClosing
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(345, 191)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.btnSearch)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
            Me.Name = "frmSearchClosing"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Búsqueda de Cierres"
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.btnSearch, 0)
            Me.Controls.SetChildIndex(Me.btnCancel, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mstrLocalCoin As String
        Private mdsBalance As DataSet
        Private mintAccountType As Integer
        Private mstrDefaultAccount As String
        Public mblnOk As Boolean = False
        Public mintSearchType As Integer = 1   'Cash

#Region "PROPERTIES"

        Public Property Balance() As DataSet
            Get
                Return mdsBalance
            End Get
            Set(ByVal Value As DataSet)
                mdsBalance = Value
            End Set
        End Property

        Public Property AccountType() As Integer
            Get
                Return mintAccountType
            End Get
            Set(ByVal Value As Integer)
                mintAccountType = Value
            End Set
        End Property


#End Region

#Region "TOOLBAR"
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    'Call gFirstitem(Me.dgrGrid)

                Case 1 'Anterior
                    'Call gPrevItem(Me.dgrGrid)

                Case 2 'Siguiente
                    'Call gNextItem(Me.dgrGrid, mintRowCount)

                Case 3 'Ultimo
                    'Call gLastItem(Me.dgrGrid, mintRowCount)

                Case 4 'Buscar  
                    'Call Search()

                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)

                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    gTlbSaveToolBarState(Me.Name)

                Case 5 'Nuevo
                    gTlbDeActivateNavigation()
                    'Call NewItem()

                    'Me.tabListDetail.SelectedTab = Me.tabDetail
                Case 6 'Editar
                    ' Call EditItem()

                Case 7 'Grabar
                    'If ValidateReadyToSave() = True And ComparePaymentsToTotal() = True Then
                    '  Call SaveItem()

                    'Else
                    '  gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    '  gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    '  gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    '  gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    '  gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)

                    '  gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    '  gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    '  gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    '  gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

                    '  gTlbSaveToolBarState(Me.Name)
                    'End If

                Case 8 'Deshacer
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

                    gTlbSaveToolBarState(Me.Name)

                    'Me.tabListDetail.SelectedTab = Me.tabList
                Case 9 'Delete
                    ' Call DeleteItem()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub
#End Region

        Private Sub frmSearchClosing_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            mstrLocalCoin = LoadLocalCoin()

            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsCuenta As DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                ' con el 7 tomo todas, El segundo campo corresponde a traer solo cuentas activas
                'dsCuenta = objTreasury.GetCuentaXt(1, False)
                dsCuenta = objTreasury.ObtenerCajas()
                If IsNothing(dsCuenta) = False Then
                    If dsCuenta.Tables(0).Rows.Count > 0 Then
                        RemoveHandler cboCashAccountNumber.SelectedIndexChanged, AddressOf cboCashAccountNumber_SelectedIndexChanged

                        Me.cboCashAccountNumber.DataSource = dsCuenta.Tables(0)
                        Me.cboCashAccountNumber.DisplayMember = "cuenta"
                        Me.cboCashAccountNumber.ValueMember = "TreasuryAccountsID"

                        AddHandler cboCashAccountNumber.SelectedIndexChanged, AddressOf cboCashAccountNumber_SelectedIndexChanged
                    Else
                        MessageBox.Show("¡No hay cuentas bancarias creadas!")
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try

            dsCuenta = Nothing
            ''''''''''''''''''''''
            Call LoadCoins()
            'Me.rdbChash.Checked = True
            'Me.rdbBank.Checked = False
        End Sub

        Private Function DefaultAccount() As String
            Dim intBankID As Integer
            Dim strAccount As String

            Dim objTreasuryAccounts As New TreasuryAccounts.clsTreasuryAccounts

            Try
                objTreasuryAccounts.UdlFileName = gstrBackOfficeUDLName
                objTreasuryAccounts.AgencyBranchID = gintTravelAgencyBranchID
                With objTreasuryAccounts
                    .LoadDefault()
                    objTreasuryAccounts.UdlFileName = gstrBackOfficeUDLName

                    Return objTreasuryAccounts.BankID & "-" & objTreasuryAccounts.Number

                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasuryAccounts = Nothing
            End Try
        End Function

        Private Sub AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Sub

        Private Function LoadCoins() As DataSet
            'Dim objCoins As New Coins.ClsCoins
            'Dim dsCoins As New DataSet

            'Try
            '    objCoins.UdlFileName = "BackOffice.udl"

            '    dsCoins = objCoins.List

            '    RemoveHandler cboListCoins.SelectedIndexChanged, AddressOf cboListCoins_SelectedIndexChanged

            '    Me.cboListCoins.DataSource = dsCoins.Tables(0)
            '    Me.cboListCoins.DisplayMember = "Name"
            '    Me.cboListCoins.ValueMember = "IATACODE"

            '    Me.cboListCoins.SelectedValue = mstrLocalCoin

            '    AddHandler cboListCoins.SelectedIndexChanged, AddressOf cboListCoins_SelectedIndexChanged

            '    Return dsCoins
            'Catch ex As Exception
            '    MessageBox.Show(ex.Message, Me.Text)
            'Finally
            '    objCoins = Nothing
            'End Try
        End Function

        Function ReturnBankID(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, 1, intPos - 1)
            Return strBankID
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

        Private Function ListBalancesBranch(ByVal intOPt As Integer)
            Dim objTreasury As New Treasury.clsClosing
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.OptSearch = intOPt
                objTreasury.InitialDate = Me.dtpInitialDate.Value
                objTreasury.FinalDate = Me.dtpFinalDate.Value

                objTreasury.BankID = ReturnBankID(Me.cboCashAccountNumber.SelectedValue)
                objTreasury.AccountNumber = ReturnAccountNumber(cboCashAccountNumber.SelectedValue)

                mdsBalance = objTreasury.ListBalanceBranch()

            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function ListBalancesAgency(ByVal intOPt As Integer)
            Dim objTreasury As New Treasury.clsClosing
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyID = gintTravelAgencyID
                objTreasury.OptSearch = intOPt
                objTreasury.InitialDate = Me.dtpInitialDate.Value
                objTreasury.FinalDate = Me.dtpFinalDate.Value
                objTreasury.BankID = ReturnBankID(Me.cboCashAccountNumber.SelectedValue)
                objTreasury.AccountNumber = ReturnAccountNumber(cboCashAccountNumber.SelectedValue)

                mdsBalance = objTreasury.ListBalanceAgency()

            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Function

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

        Private Function mListAccountNumber(ByVal onlyactive As Boolean) As Boolean
            'Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            'Dim dsDataSet As New DataSet


            'Try
            '    objTreasury.UdlFileName = gstrBackOfficeUDLName
            '    objTreasury.AgencyBranchID = gintTravelAgencyBranchID
            '    objTreasury.CoinIATACode = cboListCoins.SelectedValue

            '    dsDataSet = objTreasury.ListCashBox(onlyactive)

            '    Dim drInvoice As DataRow
            '    drInvoice = dsDataSet.Tables(0).NewRow
            '    drInvoice.Item("BankAndNumber") = "Todas las Cuentas"
            '    drInvoice.Item("BankIDAndNumber") = "0-Todas-COP"
            '    dsDataSet.Tables(0).Rows.Add(drInvoice)


            '    If IsNothing(dsDataSet) = False Then
            '        If dsDataSet.Tables(0).Rows.Count > 0 Then

            '            RemoveHandler cboCashAccountNumber.SelectedIndexChanged, AddressOf cboCashAccountNumber_SelectedIndexChanged
            '            Me.cboCashAccountNumber.DataSource = dsDataSet.Tables(0)
            '            Me.cboCashAccountNumber.DisplayMember = "BankAndNumber"
            '            Me.cboCashAccountNumber.ValueMember = "BankIDAndNumber"
            '            AddHandler cboCashAccountNumber.SelectedIndexChanged, AddressOf cboCashAccountNumber_SelectedIndexChanged

            '        Else
            '            MessageBox.Show("¡No hay cuentas de caja  creadas para esa moneda o no hay cuenta por defecto!")
            '            Return False
            '        End If
            '    End If

            'Catch ex As Exception
            '    MessageBox.Show(ex.Message, Me.Text)

            'Finally
            '    objTreasury = Nothing
            'End Try

            Return True
        End Function

        Private Function mListBanks() As Boolean
            'Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            'Dim dsDataSet As New DataSet

            'Try
            '    objTreasury.UdlFileName = gstrBackOfficeUDLName
            '    objTreasury.AgencyID = gintTravelAgencyID
            '    objTreasury.CoinIATACode = cboListCoins.SelectedValue

            '    dsDataSet = objTreasury.ListBanks

            '    Dim drInvoice As DataRow
            '    drInvoice = dsDataSet.Tables(0).NewRow
            '    drInvoice.Item("BankAndNumber") = "Todas las Cuentas"
            '    drInvoice.Item("BankIDAndNumber") = "0-Todas-COP"
            '    dsDataSet.Tables(0).Rows.Add(drInvoice)

            '    If IsNothing(dsDataSet) = False Then
            '        If dsDataSet.Tables(0).Rows.Count > 0 Then

            '            RemoveHandler cboCashAccountNumber.SelectedIndexChanged, AddressOf cboCashAccountNumber_SelectedIndexChanged
            '            Me.cboCashAccountNumber.DataSource = dsDataSet.Tables(0)
            '            Me.cboCashAccountNumber.DisplayMember = "BankAndNumber"
            '            Me.cboCashAccountNumber.ValueMember = "BankIDAndNumber"
            '            AddHandler cboCashAccountNumber.SelectedIndexChanged, AddressOf cboCashAccountNumber_SelectedIndexChanged

            '        Else
            '            MessageBox.Show("¡No hay cuentas de caja  creadas para esa moneda o no hay cuenta por defecto!")
            '            Return False
            '        End If
            '    End If

            'Catch ex As Exception
            '    MessageBox.Show(ex.Message, Me.Text)

            'Finally
            '    objTreasury = Nothing
            'End Try

            Return True
        End Function

        Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

        End Sub

        Private Sub cboCashAccountNumber_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboCashAccountNumber.SelectedIndexChanged

        End Sub

        Private Sub cboListCoins_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            'If Me.rdbChash.Checked = True Then
            '    Call mListAccountNumber(True)
            'Else
            '    Call mListBanks()
            'End If
        End Sub

        Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
            Dim intSearch As Integer = 2

            If Me.dtpInitialDate.Value > Me.dtpFinalDate.Value Then
                MsgBox("¡La fecha inicial no puede ser menor que la fecha final!")
                Exit Sub
            End If

            'If Me.cboCashAccountNumber.SelectedValue = "Todas las Cuentas" Then
            '    intSearch = 2
            'Else
            '    intSearch = 1
            'End If

            'If Me.rdbChash.Checked = True Then
            '    ListBalancesBranch(intSearch)
            '    ListBalancesBranchNew()
            '    mintSearchType = 1
            'End If

            'If Me.rdbBank.Checked = True Then
            '    ListBalancesAgency(intSearch)
            ListBalancesBranchNew()
            'mintSearchType = 2
            'End If

            If IsNothing(mdsBalance) = False Then
                If mdsBalance.Tables(0).Rows.Count > 0 Then
                    Me.Balance = Me.mdsBalance
                    mblnOk = True
                    Me.Close()
                Else
                    mblnOk = False
                    MsgBox("No se encontraron registros para ese periodo")
                End If
            Else
                mblnOk = False
                MsgBox("No se encontraron registros para ese periodo")
            End If
        End Sub
        Private Sub ListBalancesBranchNew()
            Dim objTreasury As New Treasury.clsClosing
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.OptSearch = 3
                objTreasury.InitialDate = Date.Now
                objTreasury.FinalDate = Date.Now
                objTreasury.AccountNumber = ""
                objTreasury.BankID = 0

                mdsBalance = objTreasury.ListBalanceBranchNewByAccount(CInt(Me.cboCashAccountNumber.SelectedValue), Me.dtpInitialDate.Value, Me.dtpFinalDate.Value)

                If IsNothing(mdsBalance) = False Then
                    If mdsBalance.Tables(0).Rows.Count > 0 Then
                        Me.Balance = mdsBalance
                    End If
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Sub
        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            mblnOk = False
            Me.Close()
        End Sub

        Private Sub dtpFinalDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpFinalDate.ValueChanged
            'If Me.dtpInitialDate.Value > Me.dtpFinalDate.Value Then
            '  MsgBox("¡La fecha inicial no puede ser menor que la fecha final!")
            '  Exit Sub
            'End If
        End Sub

        Private Sub rdbChash_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            'If Me.rdbChash.Checked = True Then
            '    Call mListAccountNumber(True)
            'Else
            '    Call mListBanks()
            'End If
        End Sub

        Private Sub rdbBank_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            'If Me.rdbChash.Checked = True Then
            '    Call mListAccountNumber(True)
            'Else
            '    Call mListBanks()
            'End If
        End Sub
    End Class
End Namespace

