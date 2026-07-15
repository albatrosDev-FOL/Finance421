Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class BankingConciliation
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
        Public dsBankingConciliation As DataSet
        Public decChequesDebitos As Decimal
        Public decDepositosCreditos As Decimal
        Public decDiferencia As Decimal
        Public decBalance As Decimal
        Public decBalanceBancos As Decimal
        Public decTotalBalance As Decimal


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
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblDiferencia As IntegraMenuUserC.uscLabel
        Friend WithEvents lblBalanceBancos As IntegraMenuUserC.uscLabel
        Friend WithEvents lblBalance As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents lblCheckCredits As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCheckDebits As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdSave As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents CmdGrabarSeleccionados As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents grdListBankingConciliation As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridBoolColumn1 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdRefresh As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lblDiferencia = New IntegraMenuUserC.uscLabel()
        Me.lblBalanceBancos = New IntegraMenuUserC.uscLabel()
        Me.lblBalance = New IntegraMenuUserC.uscLabel()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblCheckCredits = New IntegraMenuUserC.uscLabel()
        Me.lblCheckDebits = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cmdSave = New IntegraMenuUserC.uscIntegraBoton()
        Me.CmdGrabarSeleccionados = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.grdListBankingConciliation = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridBoolColumn1 = New System.Windows.Forms.DataGridBoolColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.cmdRefresh = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox2.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.GroupBox3.SuspendLayout
        CType(Me.grdListBankingConciliation,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lblDiferencia)
        Me.GroupBox2.Controls.Add(Me.lblBalanceBancos)
        Me.GroupBox2.Controls.Add(Me.lblBalance)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Location = New System.Drawing.Point(4, 572)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox2.Size = New System.Drawing.Size(711, 190)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = false
        '
        'lblDiferencia
        '
        Me.lblDiferencia.AutoSize = true
        Me.lblDiferencia.Location = New System.Drawing.Point(267, 140)
        Me.lblDiferencia.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblDiferencia.Name = "lblDiferencia"
        Me.lblDiferencia.Size = New System.Drawing.Size(24, 26)
        Me.lblDiferencia.TabIndex = 5
        Me.lblDiferencia.Text = "0"
        '
        'lblBalanceBancos
        '
        Me.lblBalanceBancos.AutoSize = true
        Me.lblBalanceBancos.Location = New System.Drawing.Point(273, 94)
        Me.lblBalanceBancos.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblBalanceBancos.Name = "lblBalanceBancos"
        Me.lblBalanceBancos.Size = New System.Drawing.Size(0, 26)
        Me.lblBalanceBancos.TabIndex = 4
        '
        'lblBalance
        '
        Me.lblBalance.AutoSize = true
        Me.lblBalance.Location = New System.Drawing.Point(267, 48)
        Me.lblBalance.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblBalance.Name = "lblBalance"
        Me.lblBalance.Size = New System.Drawing.Size(0, 26)
        Me.lblBalance.TabIndex = 3
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(48, 140)
        Me.Label5.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(122, 26)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Diferencia :"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(48, 94)
        Me.Label4.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(182, 26)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "Balance Bancos :"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(48, 48)
        Me.Label3.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(103, 26)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Balance :"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblCheckCredits)
        Me.GroupBox1.Controls.Add(Me.lblCheckDebits)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(728, 572)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(715, 190)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Items que usted ha marcado con *"
        '
        'lblCheckCredits
        '
        Me.lblCheckCredits.AutoSize = true
        Me.lblCheckCredits.Location = New System.Drawing.Point(319, 94)
        Me.lblCheckCredits.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCheckCredits.Name = "lblCheckCredits"
        Me.lblCheckCredits.Size = New System.Drawing.Size(24, 26)
        Me.lblCheckCredits.TabIndex = 3
        Me.lblCheckCredits.Text = "0"
        '
        'lblCheckDebits
        '
        Me.lblCheckDebits.AutoSize = true
        Me.lblCheckDebits.Location = New System.Drawing.Point(312, 48)
        Me.lblCheckDebits.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCheckDebits.Name = "lblCheckDebits"
        Me.lblCheckDebits.Size = New System.Drawing.Size(24, 26)
        Me.lblCheckDebits.TabIndex = 2
        Me.lblCheckDebits.Text = "0"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(52, 94)
        Me.Label2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(214, 26)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Depósitos, Créditos :"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(52, 48)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(197, 26)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Cheques, Débitos :"
        '
        'cmdSave
        '
        Me.cmdSave.Location = New System.Drawing.Point(1255, 786)
        Me.cmdSave.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdSave.Name = "cmdSave"
        Me.cmdSave.Size = New System.Drawing.Size(173, 48)
        Me.cmdSave.TabIndex = 4
        Me.cmdSave.Text = "Conciliar"
        '
        'CmdGrabarSeleccionados
        '
        Me.CmdGrabarSeleccionados.Location = New System.Drawing.Point(1068, 786)
        Me.CmdGrabarSeleccionados.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.CmdGrabarSeleccionados.Name = "CmdGrabarSeleccionados"
        Me.CmdGrabarSeleccionados.Size = New System.Drawing.Size(173, 48)
        Me.CmdGrabarSeleccionados.TabIndex = 5
        Me.CmdGrabarSeleccionados.Text = "Grabar"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.grdListBankingConciliation)
        Me.GroupBox3.Location = New System.Drawing.Point(4, 106)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox3.Size = New System.Drawing.Size(1437, 464)
        Me.GroupBox3.TabIndex = 6
        Me.GroupBox3.TabStop = false
        '
        'grdListBankingConciliation
        '
        Me.grdListBankingConciliation.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListBankingConciliation.DataMember = ""
        Me.grdListBankingConciliation.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListBankingConciliation.Location = New System.Drawing.Point(13, -25)
        Me.grdListBankingConciliation.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdListBankingConciliation.Name = "grdListBankingConciliation"
        Me.grdListBankingConciliation.Size = New System.Drawing.Size(1411, 483)
        Me.grdListBankingConciliation.TabIndex = 2
        Me.grdListBankingConciliation.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListBankingConciliation
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridBoolColumn1, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "Fecha"
        Me.DataGridTextBoxColumn1.NullText = ""
        Me.DataGridTextBoxColumn1.ReadOnly = true
        Me.DataGridTextBoxColumn1.Width = 75
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "No. Docto"
        Me.DataGridTextBoxColumn2.NullText = ""
        Me.DataGridTextBoxColumn2.ReadOnly = true
        Me.DataGridTextBoxColumn2.Width = 75
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Tipo Docto"
        Me.DataGridTextBoxColumn3.NullText = ""
        Me.DataGridTextBoxColumn3.ReadOnly = true
        Me.DataGridTextBoxColumn3.Width = 75
        '
        'DataGridBoolColumn1
        '
        Me.DataGridBoolColumn1.HeaderText = "Conciliar"
        Me.DataGridBoolColumn1.NullText = "0"
        Me.DataGridBoolColumn1.Width = 75
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Beneficiario"
        Me.DataGridTextBoxColumn4.ReadOnly = true
        Me.DataGridTextBoxColumn4.Width = 75
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Pagos"
        Me.DataGridTextBoxColumn5.ReadOnly = true
        Me.DataGridTextBoxColumn5.Width = 75
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "Depositos"
        Me.DataGridTextBoxColumn6.ReadOnly = true
        Me.DataGridTextBoxColumn6.Width = 75
        '
        'cmdRefresh
        '
        Me.cmdRefresh.Location = New System.Drawing.Point(778, 788)
        Me.cmdRefresh.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdRefresh.Name = "cmdRefresh"
        Me.cmdRefresh.Size = New System.Drawing.Size(277, 46)
        Me.cmdRefresh.TabIndex = 7
        Me.cmdRefresh.Text = "Refrescar Movimiento"
        '
        'BankingConciliation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.ClientSize = New System.Drawing.Size(1450, 840)
        Me.Controls.Add(Me.cmdRefresh)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.CmdGrabarSeleccionados)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.cmdSave)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "BankingConciliation"
        Me.Controls.SetChildIndex(Me.cmdSave, 0)
        Me.Controls.SetChildIndex(Me.GroupBox2, 0)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.Controls.SetChildIndex(Me.CmdGrabarSeleccionados, 0)
        Me.Controls.SetChildIndex(Me.GroupBox3, 0)
        Me.Controls.SetChildIndex(Me.cmdRefresh, 0)
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.GroupBox3.ResumeLayout(false)
        CType(Me.grdListBankingConciliation,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

#End Region
        Dim CORNER As New Drawing.Point(0, 0)

        Private mdsItemsSelected As DataSet
        Private mintBankID As Integer
        Private mstrAccountNumber As String
        Private mdtBankingConciliationDate As DateTime
        Private mdecBalance As Decimal
        Private mdecBalanceBancos As Decimal
        Private mstrBankName As String
        Private mintRowCount As Integer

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

        Public Property BankName() As String
            Get
                Return mstrBankName
            End Get
            Set(ByVal Value As String)
                mstrBankName = Value
            End Set
        End Property

        Public Property Items() As DataSet
            Get
                Return mdsItemsSelected
            End Get
            Set(ByVal Value As DataSet)
                mdsItemsSelected = Value
            End Set
        End Property

        Private Sub BankingConciliation_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.Location = CORNER

            Me.Text = "Conciliacion Bancaria Manual " & "      " & mstrBankName
            Me.lblBalance.Text = Format(Balance, "###,###,##0.00")
            decBalance = Balance
            Me.lblBalanceBancos.Text = Format(BalanceBancos, "###,###,##0.00")
            decBalanceBancos = BalanceBancos

            Call LoadGridBankingConciliation()
            Call LoadTotales()

        End Sub

        Private Sub LoadGridBankingConciliation()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbSaveToolBarState(Me.Name)

            Call ListBankingConciliation()
        End Sub

        Private Sub ListBankingConciliation()
            Dim drDataRow As DataRow
            Dim objBankingConciliation As New TreasuryConciliation.clsTreasuryConciliation
            Dim intRows As Integer

            Try
                objBankingConciliation.UdlFileName = gstrBackOfficeUDLName

                'objBankingConciliation.TravelAgencyBranchID = gintTravelAgencyBranchID
                objBankingConciliation.BankID = mintBankID
                objBankingConciliation.AccountNumber = mstrAccountNumber
                'objBankingConciliation.BankingConciliationDate = mdtBankingConciliationDate

                With objBankingConciliation
                    dsBankingConciliation = .ListTreasuryConciliation
                End With

                intRows = dsBankingConciliation.Tables(0).Rows.Count

                If dsBankingConciliation.Tables(0).Rows.Count > 0 Then
                    Me.grdListBankingConciliation.Refresh()
                    Me.grdListBankingConciliation.DataSource = dsBankingConciliation.Tables(0)
                    Me.grdListBankingConciliation.TableStyles(0).MappingName = dsBankingConciliation.Tables(0).TableName
                    Me.grdListBankingConciliation.TableStyles(0).GridColumnStyles(0).MappingName = "Date"
                    Me.grdListBankingConciliation.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
                    Me.grdListBankingConciliation.TableStyles(0).GridColumnStyles(2).MappingName = "DocumentTypeName"
                    Me.grdListBankingConciliation.TableStyles(0).GridColumnStyles(3).MappingName = "E"
                    Me.grdListBankingConciliation.TableStyles(0).GridColumnStyles(4).MappingName = "Beneficiario"
                    Me.grdListBankingConciliation.TableStyles(0).GridColumnStyles(5).MappingName = "Pagos"
                    Me.grdListBankingConciliation.TableStyles(0).GridColumnStyles(6).MappingName = "Depositos"
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBankingConciliation = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListBankingConciliation)

                Case 1 'Anterior
                    Call gPrevItem(Me.grdListBankingConciliation)

                Case 2 'Siguiente
                    Call gNextItem(Me.grdListBankingConciliation, mintRowCount)

                Case 3 'Ultimo
                    Call gLastItem(Me.grdListBankingConciliation, mintRowCount)

                Case 4 'Buscar 
                    'Call Search()

                Case 5 'Nuevo
                    'Call NewItem()
                Case 6 'Editar
                    'Call EditItem()

                Case 7 'Grabar
                    Call SaveItem()

                Case 8 'Deshacer

                Case 9 'Delete
                    ' Call DeleteItem()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub

        Private Sub SaveItem()
            Dim objConciliation As New TreasuryConciliation.clsTreasuryConciliation
            Dim objfrmReports As FrmReportsBankingConciliation
            Dim i As New Integer
            Dim workRow() As DataRow
            Dim drConcilation As DataRow
            Dim decDiferenciaSaldos As Decimal
            Dim decDiferenciaSaldosChequesDepositos As Decimal

            decDiferenciaSaldos = CDec(lblBalance.Text) - CDec(lblBalanceBancos.Text)
            decDiferenciaSaldosChequesDepositos = CDec(lblBalance.Text) - CDec(lblBalanceBancos.Text) - decChequesDebitos + decDepositosCreditos

            'If decDiferencia = 0 And (decChequesDebitos > 0 Or decDepositosCreditos > 0) Then
            If decDiferencia = 0 Then
                'If decDiferenciaSaldos <> 0 And (decChequesDebitos = 0 Or decDepositosCreditos = 0) Then
                If decDiferenciaSaldos <> 0 And decDiferenciaSaldosChequesDepositos <> 0 Then
                    MsgBox("Existe diferencia en saldos la conciliación no se puede realizar", MsgBoxStyle.Critical, "Conciliación Bancaria")
                Else

                    workRow = dsBankingConciliation.Tables(0).Select("E=" & True)

                    For i = 0 To workRow.GetLength(0) - 1
                        drConcilation = mdsItemsSelected.Tables(0).NewRow
                        drConcilation.Item("BankID") = Me.BankID
                        drConcilation.Item("AccountNumber") = Me.AccountNumber 'Adición SR 29112005
                        drConcilation.Item("DocumentNumber") = workRow(i).Item("DocumentNumber")
                        drConcilation.Item("DocumentType") = workRow(i).Item("DocumentTypeName")
                        drConcilation.Item("Clearing") = 1
                        drConcilation.Item("DateClearing") = Me.BankingConciliationDate
                        drConcilation.Item("Selected") = 1

                        mdsItemsSelected.Tables(0).Rows.Add(drConcilation)

                    Next
                    workRow = Nothing

                    Try
                        With objConciliation
                            .UdlFileName = gstrBackOfficeUDLName
                            .TravelAgencyBranchID = gintTravelAgencyBranchID
                            .AccountNumber = Me.AccountNumber
                            .BankID = Me.BankID
                            .BankingConciliationDate = Me.BankingConciliationDate
                            .Balance = Me.lblBalanceBancos.Text
                            .LastBalance = Me.lblBalance.Text
                            .Items = mdsItemsSelected

                            If .SaveItems(gstrUsuario) Then
                                MessageBox.Show("El proceso de Conciliación fue realizado con exito", "Conciliación Bancaria", MessageBoxButtons.OK)

                                objfrmReports = New FrmReportsBankingConciliation
                                objfrmReports.BankID = mintBankID
                                objfrmReports.AccountNumber = mstrAccountNumber
                                objfrmReports.BankingConciliationDate = mdtBankingConciliationDate
                                objfrmReports.Balance = mdecBalance
                                objfrmReports.BalanceBancos = Me.lblBalanceBancos.Text
                                objfrmReports.MdiParent = Me.MdiParent

                                objfrmReports.Show()
                            Else
                                MessageBox.Show("Imposible realizar la Conciliación")
                            End If
                        End With

                        Call gTlbActivateNavigation()
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                        Call gTlbSaveToolBarState(Me.Name)

                    Catch ex As Exception
                        MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Finally
                        objConciliation = Nothing
                    End Try
                End If
            Else
                MsgBox("Conciliación No cuadrada, verifique que la diferencia sea igual a 0", MsgBoxStyle.Exclamation, "Conciliación Bancaria Manual")
            End If
        End Sub

        Private Sub SaveNoSelectedItems()

            Dim objConciliation As New TreasuryConciliation.clsTreasuryConciliation
            Dim i As New Integer
            Dim workRow() As DataRow
            Dim drConcilation As DataRow


            workRow = dsBankingConciliation.Tables(0).Select("E=" & False)

            For i = 0 To workRow.GetLength(0) - 1

                drConcilation = mdsItemsSelected.Tables(0).NewRow
                drConcilation.Item("BankID") = Me.BankID
                drConcilation.Item("AccountNumber") = Me.AccountNumber
                drConcilation.Item("DocumentNumber") = workRow(i).Item("DocumentNumber")
                drConcilation.Item("DocumentType") = workRow(i).Item("DocumentTypeID")
                drConcilation.Item("Selected") = 0

                mdsItemsSelected.Tables(0).Rows.Add(drConcilation)
            Next
            workRow = Nothing

            Try
                With objConciliation
                    .UdlFileName = gstrBackOfficeUDLName
                    .Items = mdsItemsSelected

                    .SaveNoSelectedItems(gstrUsuario)
                End With

                Call gTlbActivateNavigation()
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                Call gTlbSaveToolBarState(Me.Name)

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objConciliation = Nothing
            End Try

        End Sub

        Private Sub SaveSelectedItems()
            Dim objConciliation As New TreasuryConciliation.clsTreasuryConciliation
            Dim i As New Integer
            Dim workRow() As DataRow
            Dim drConcilation As DataRow

            workRow = dsBankingConciliation.Tables(0).Select("E=" & True)

            For i = 0 To workRow.GetLength(0) - 1
                drConcilation = mdsItemsSelected.Tables(0).NewRow
                drConcilation.Item("BankID") = Me.BankID
                drConcilation.Item("AccountNumber") = Me.AccountNumber
                drConcilation.Item("DocumentNumber") = workRow(i).Item("DocumentNumber")
                drConcilation.Item("DocumentType") = workRow(i).Item("DocumentTypeName")
                drConcilation.Item("Selected") = 1

                mdsItemsSelected.Tables(0).Rows.Add(drConcilation)
            Next
            workRow = Nothing

            Try
                With objConciliation
                    .UdlFileName = gstrBackOfficeUDLName
                    .Items = mdsItemsSelected

                    .SaveSelectedItems(gstrUsuario)
                End With

                Call gTlbActivateNavigation()
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                Call gTlbSaveToolBarState(Me.Name)

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objConciliation = Nothing
            End Try

        End Sub

        Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click
            Dim objfrmReports As FrmReportsBankingConciliation

            Call CreateDataSetItemsSelected()
            Call SaveItem()

            Me.Close()
        End Sub

        Private Sub LoadTotales()
            Dim i As New Integer
            Dim workRow() As DataRow
            Dim intDocumentTypeID As Integer

            decChequesDebitos = 0
            decDepositosCreditos = 0

            workRow = dsBankingConciliation.Tables(0).Select("E=" & True)

            For i = 0 To workRow.GetLength(0) - 1

                decChequesDebitos = decChequesDebitos + workRow(i).Item("Pagos")
                lblCheckDebits.Text = decChequesDebitos
                decDepositosCreditos = decDepositosCreditos + workRow(i).Item("Depositos")
                lblCheckCredits.Text = decDepositosCreditos

                decTotalBalance = decBalance + decDepositosCreditos - decChequesDebitos
                ' lblBalance.Text = Format(decTotalBalance, "###,###,###.00")

                decDiferencia = decTotalBalance - decBalanceBancos
                Me.lblDiferencia.Text = Format(decDiferencia, "###,###,##0.00")

            Next
            workRow = Nothing

        End Sub

        Private Sub CreateDataSetItemsSelected()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsItemsSelected = Nothing
            mdsItemsSelected = New DataSet

            dtDataTable = New DataTable("TreasuryAccountMovements")

            dcDataColumn = New DataColumn("BankID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("AccountNumber", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("DocumentType", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Clearing", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("DateClearing", System.Type.GetType("System.DateTime"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Selected", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsItemsSelected.Tables.Add(dtDataTable)

            dtDataTable = Nothing
            dcDataColumn = Nothing

        End Sub

        Private Sub CreateDatasetItems()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsItemsSelected = Nothing
            mdsItemsSelected = New DataSet

            dtDataTable = New DataTable("TreasuryAccountMovements")

            dcDataColumn = New DataColumn("BankID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("AccountNumber", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("DocumentType", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Selected", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsItemsSelected.Tables.Add(dtDataTable)

            dtDataTable = Nothing
            dcDataColumn = Nothing

        End Sub

        Private Sub CmdGrabarSeleccionados_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabarSeleccionados.Click
            Try


                Call CreateDatasetItems()

                Call SaveSelectedItems()

                Call SaveNoSelectedItems()

                MessageBox.Show("Movimiento guardado", "Finance - Conciliación Bancaria", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

            Me.Close()
        End Sub

        Private Sub grdListBankingConciliation_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListBankingConciliation.Click
            Dim intFileDetailId As Integer = 0
            Dim i As New Integer
            Dim workRow() As DataRow
            Dim intDocumentTypeID As Integer


            decChequesDebitos = 0
            decDepositosCreditos = 0
            decTotalBalance = 0
            decDiferencia = 0

            workRow = dsBankingConciliation.Tables(0).Select("E=" & True)

            For i = 0 To workRow.GetLength(0) - 1

                intDocumentTypeID = workRow(i).Item("DocumentTypeID")

                decChequesDebitos = decChequesDebitos + workRow(i).Item("Pagos")
                ' lblCheckDebits.Text = decChequesDebitos
                decDepositosCreditos = decDepositosCreditos + workRow(i).Item("Depositos")
                ' lblCheckCredits.Text = decDepositosCreditos

                decTotalBalance = decBalance + decDepositosCreditos - decChequesDebitos
                'lblBalance.Text = Format(decTotalBalance, "###,###,###.00")

                decDiferencia = decTotalBalance - decBalanceBancos
                ' Me.lblDiferencia.Text = Format(decDiferencia, "###,###,##0.00")
            Next
            workRow = Nothing

            lblCheckDebits.Text = decChequesDebitos
            lblCheckCredits.Text = decDepositosCreditos
            Me.lblDiferencia.Text = Format(decDiferencia, "###,###,##0.00")
        End Sub

        Private Sub cmdRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRefresh.Click
            Try
                Call CreateDatasetItems()
                Call SaveSelectedItems()
                Call SaveNoSelectedItems()
                Call LoadGridBankingConciliation()
                Call LoadTotales()

                MessageBox.Show("Movimiento Actualizado", "Finance - Conciliación Bancaria", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Class

End Namespace
