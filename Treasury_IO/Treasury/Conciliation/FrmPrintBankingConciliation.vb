Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class FrmPrintBankingConciliation
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

#Region " Código generado por el Diseñador de Windows Forms "

        Public Sub New()
            MyBase.New()

            'El Diseñador de Windows Forms requiere esta llamada.
            InitializeComponent()

            'Agregar cualquier inicialización después de la llamada a InitializeComponent()

        End Sub

        'Form reemplaza a Dispose para limpiar la lista de componentes.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Requerido por el Diseñador de Windows Forms
        Private components As System.ComponentModel.IContainer

        'NOTA: el Diseñador de Windows Forms requiere el siguiente procedimiento
        'Puede modificarse utilizando el Diseñador de Windows Forms. 
        'No lo modifique con el editor de código.
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblAccount As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cboTreasuryAccount As System.Windows.Forms.ComboBox
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPrintBankingConciliation))
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.lblAccount = New IntegraMenuUserC.uscLabel()
            Me.cboTreasuryAccount = New System.Windows.Forms.ComboBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.SuspendLayout()
            '
            'imageList1
            '
            Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(360, 100)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(72, 22)
            Me.btnAceptar.TabIndex = 0
            Me.btnAceptar.Text = "Aceptar"
            '
            'lblAccount
            '
            Me.lblAccount.AutoSize = True
            Me.lblAccount.Location = New System.Drawing.Point(12, 74)
            Me.lblAccount.Name = "lblAccount"
            Me.lblAccount.Size = New System.Drawing.Size(41, 13)
            Me.lblAccount.TabIndex = 3
            Me.lblAccount.Text = "Cuenta"
            '
            'cboTreasuryAccount
            '
            Me.cboTreasuryAccount.Location = New System.Drawing.Point(128, 71)
            Me.cboTreasuryAccount.Name = "cboTreasuryAccount"
            Me.cboTreasuryAccount.Size = New System.Drawing.Size(304, 21)
            Me.cboTreasuryAccount.TabIndex = 4
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(12, 104)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(97, 13)
            Me.Label2.TabIndex = 5
            Me.Label2.Text = "Fecha Conciliación"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(128, 98)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpFinalDate.TabIndex = 8
            '
            'FrmPrintBankingConciliation
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.dtpFinalDate)
            Me.Controls.Add(Me.Label2)
            Me.Controls.Add(Me.cboTreasuryAccount)
            Me.Controls.Add(Me.lblAccount)
            Me.Controls.Add(Me.btnAceptar)
            Me.Name = "FrmPrintBankingConciliation"
            Me.Size = New System.Drawing.Size(441, 127)
            Me.Controls.SetChildIndex(Me.btnAceptar, 0)
            Me.Controls.SetChildIndex(Me.lblAccount, 0)
            Me.Controls.SetChildIndex(Me.cboTreasuryAccount, 0)
            Me.Controls.SetChildIndex(Me.Label2, 0)
            Me.Controls.SetChildIndex(Me.dtpFinalDate, 0)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

#Region "Variables"
        Private mstrDescription As String
        Private mintBankID As Integer
        Private mstrAccountNumber As String
        Private mdtBankingConciliationDate As DateTime
        Private mdecBalance As Decimal
        Private mdecBalanceBancos As Decimal
        Private objParameters As Collection
        Private mstrUdlFileName As String
#End Region

#Region "Propiedades"
        Public Property BankID() As Integer
            Get
                Return mintBankID
            End Get
            Set(ByVal Value As Integer)
                mintBankID = Value
            End Set
        End Property

        Public Property AccountNumber() As String
            Get
                Return mstrAccountNumber
            End Get
            Set(ByVal Value As String)
                mstrAccountNumber = Value
            End Set
        End Property

        Public Property BankingConciliationDate() As DateTime
            Get
                Return mdtBankingConciliationDate
            End Get
            Set(ByVal Value As DateTime)
                mdtBankingConciliationDate = Value
            End Set
        End Property

        Public Property Balance() As Decimal
            Get
                Return mdecBalance
            End Get
            Set(ByVal Value As Decimal)
                mdecBalance = Value
            End Set
        End Property

        Public Property BalanceBancos() As Decimal
            Get
                Return mdecBalanceBancos
            End Get
            Set(ByVal Value As Decimal)
                mdecBalanceBancos = Value
            End Set
        End Property
        Public Property UdlFileName() As String
            Get
                Return mstrUdlFileName
            End Get
            Set(ByVal Value As String)
                mstrUdlFileName = Value
            End Set
        End Property
#End Region

        Private Sub FrmPrintBankingConciliation_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
            Call ListAccountsNumber(False)
        End Sub

        Private Function ListAccountsNumber(ByVal onlyActive As Boolean)
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                RemoveHandler cboTreasuryAccount.SelectedValueChanged, AddressOf cboTreasuryAccount_SelectedValueChanged

                dsDataSet = objTreasury.ListNumberAndBank(onlyActive)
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

        Private Sub cboTreasuryAccount_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboTreasuryAccount.SelectedValueChanged
            mstrDescription = Me.cboTreasuryAccount.Text
        End Sub

        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
            Dim objfrmBankingConciliation As FrmReportsBankingConciliation
            Dim decSaldoInicial As Decimal

            mstrDescription = Me.cboTreasuryAccount.Text

            decSaldoInicial = LoadInitialAmount()

            'If decSaldoInicial <> 0 Then
            objfrmBankingConciliation = New FrmReportsBankingConciliation
            objfrmBankingConciliation.isPost = 1
            objfrmBankingConciliation.BankID = LoadBankingID()
            objfrmBankingConciliation.AccountNumber = LoadAccountNumber()
            objfrmBankingConciliation.BankingConciliationDate = dtpFinalDate.Value
            objfrmBankingConciliation.Balance = decSaldoInicial
            'objfrmBankingConciliation.MdiParent = Me.MdiParent

            objfrmBankingConciliation.Show()

            RaiseEvent Desechar(Me.tagID)
            Me.Dispose()
            '   'Else
            'MessageBox.Show("No hay Movimiento Conciliado para la cuenta en esa fecha", "Conciliacion Bancaria", MessageBoxButtons.OK, MessageBoxIcon.Information)
            'End If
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

        Private Function LoadInitialAmount() As Decimal
            Dim objDataBase As DataBaseCompV2.clsDbOperation
            Dim dsAmountTreasuryAccount As DataSet
            Dim objRow As DataRow

            objDataBase = New DataBaseCompV2.clsDbOperation

            objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & gstrBackOfficeUDLName

            objDataBase.SPName = "sp_GetBalanceFromBankingConciliation"

            objParameters = New Collection

            AddParameter("@intTravelAgyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intBankId", DbType.Int32, LoadBankingID(), ParameterDirection.Input)
            AddParameter("@strAccountNumber", DbType.String, LoadAccountNumber(), ParameterDirection.Input)
            AddParameter("@dtBankingConciliationDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)

            If objDataBase.ExecuteSP(objParameters) Then
                dsAmountTreasuryAccount = objDataBase.Dataset
            Else
                Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
                Return False
            End If

            If Not IsNothing(dsAmountTreasuryAccount) Then
                If dsAmountTreasuryAccount.Tables(0).Rows.Count <> 0 Then
                    objRow = dsAmountTreasuryAccount.Tables(0).Rows.Item(0)
                    LoadInitialAmount = CType(objRow.Item("InitialAmount"), Decimal)
                Else
                    LoadInitialAmount = 0
                End If
            Else
                Return 0
            End If

            objDataBase = Nothing
        End Function

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name

            oParam.DbType = Type

            oParam.Value = Value

            oParam.Direction = Direction

            objParameters.Add(oParam)

        End Function

        Public Overrides Sub ToolBarClick(intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub



    End Class

End Namespace
