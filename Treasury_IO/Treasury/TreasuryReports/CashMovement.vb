Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class frmCashMovement
        ' Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF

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
        Friend WithEvents cmdOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblTO As System.Windows.Forms.Label
        Friend WithEvents lblfrom As System.Windows.Forms.Label
        Friend WithEvents lblAccount As System.Windows.Forms.Label
        Friend WithEvents cboCashAccountNumber As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCashMovement))
            Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox1 = New System.Windows.Forms.GroupBox
            Me.cboCashAccountNumber = New System.Windows.Forms.ComboBox
            Me.lblAccount = New System.Windows.Forms.Label
            Me.lblTO = New System.Windows.Forms.Label
            Me.lblfrom = New System.Windows.Forms.Label
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton(True)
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
            'cmdOk
            '
            Me.cmdOk.Location = New System.Drawing.Point(231, 131)
            Me.cmdOk.Name = "cmdOk"
            Me.cmdOk.Size = New System.Drawing.Size(75, 23)
            Me.cmdOk.TabIndex = 0
            Me.cmdOk.Text = "Aceptar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cboCashAccountNumber)
            Me.GroupBox1.Controls.Add(Me.lblAccount)
            Me.GroupBox1.Controls.Add(Me.lblTO)
            Me.GroupBox1.Controls.Add(Me.lblfrom)
            Me.GroupBox1.Controls.Add(Me.dtpInitialDate)
            Me.GroupBox1.Controls.Add(Me.dtpFinalDate)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 51)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(394, 73)
            Me.GroupBox1.TabIndex = 1
            Me.GroupBox1.TabStop = False
            '
            'cboCashAccountNumber
            '
            Me.cboCashAccountNumber.Location = New System.Drawing.Point(62, 45)
            Me.cboCashAccountNumber.Name = "cboCashAccountNumber"
            Me.cboCashAccountNumber.Size = New System.Drawing.Size(323, 21)
            Me.cboCashAccountNumber.TabIndex = 11
            '
            'lblAccount
            '
            Me.lblAccount.AutoSize = True
            Me.lblAccount.Location = New System.Drawing.Point(15, 48)
            Me.lblAccount.Name = "lblAccount"
            Me.lblAccount.Size = New System.Drawing.Size(44, 13)
            Me.lblAccount.TabIndex = 10
            Me.lblAccount.Text = "Cuenta:"
            '
            'lblTO
            '
            Me.lblTO.AutoSize = True
            Me.lblTO.Location = New System.Drawing.Point(209, 25)
            Me.lblTO.Name = "lblTO"
            Me.lblTO.Size = New System.Drawing.Size(38, 13)
            Me.lblTO.TabIndex = 5
            Me.lblTO.Text = "Hasta:"
            '
            'lblfrom
            '
            Me.lblfrom.AutoSize = True
            Me.lblfrom.Location = New System.Drawing.Point(15, 25)
            Me.lblfrom.Name = "lblfrom"
            Me.lblfrom.Size = New System.Drawing.Size(41, 13)
            Me.lblfrom.TabIndex = 4
            Me.lblfrom.Text = "Desde:"
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(62, 19)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(130, 20)
            Me.dtpInitialDate.TabIndex = 3
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(253, 19)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(132, 20)
            Me.dtpFinalDate.TabIndex = 2
            '
            'cmdCancel
            '
            Me.cmdCancel.Location = New System.Drawing.Point(312, 131)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(75, 23)
            Me.cmdCancel.TabIndex = 6
            Me.cmdCancel.Text = "Cancelar"
            '
            'frmCashMovement
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(399, 159)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdCancel)
            Me.Controls.Add(Me.cmdOk)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.Name = "frmCashMovement"
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Movimiento de Caja"
            Me.Controls.SetChildIndex(Me.cmdOk, 0)
            Me.Controls.SetChildIndex(Me.cmdCancel, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private objParameters As Collection

#Region "TOOLBAR"
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    'Call gFirstitem(Me.grdGrilla)
                    'Call EditItem()
                Case 1 'Anterior
                    'Call gPrevItem(Me.grdGrilla)
                    'Call EditItem()
                Case 2 'Siguiente
                    'Call gNextItem(Me.grdGrilla, mintRowCount)
                    'Call EditItem()
                Case 3 'Ultimo
                    'Call gLastItem(Me.grdGrilla, mintRowCount)
                    'Call EditItem()
                Case 4 'Buscar 
                    'Call Search()
                Case 5 'Nuevo
                    ''gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    ''Call NewItem()
                Case 6 'Editar
                    'Call EditItem()
                    'Me.tabListDetail.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    'Call SaveItem()
                Case 8 'Deshacer
                    'Me.tabListDetail.SelectedTab = Me.tabList
                    ' mblnValidate = False
                Case 9 'Delete
                    ' Call DeleteItem()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub
#End Region

        Private mstrDefaultAccount As String

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click
            Call PrintReportCASH()
        End Sub

        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
            Me.Close()
        End Sub

        Private Sub PrintReportCASH()
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim oStringBuilder As New System.Text.StringBuilder
            Dim objfrmReportView As frmReportView
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            Try
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_ResumPC"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@BankID", DbType.Int32, ReturnBankID(Me.cboCashAccountNumber.SelectedValue), ParameterDirection.Input)
                AddParameter("@strAccountNumber", DbType.String, ReturnAccountNumber(cboCashAccountNumber.SelectedValue), ParameterDirection.Input)
                AddParameter("@datInitialDate", DbType.DateTime, dtpInitialDate.Value, ParameterDirection.Input)
                AddParameter("@datFinalDate", DbType.DateTime, dtpFinalDate.Value, ParameterDirection.Input)

                objDatabase.ExecuteSP(objParameters)

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\MovimientodeCaja.rpt")

                rptReport.SetParameterValue("InitialDate", dtpInitialDate.Value)
                rptReport.SetParameterValue("FinalDate", dtpFinalDate.Value)
                rptReport.SetParameterValue("AgencyBranchId", gintTravelAgencyBranchID)
                rptReport.SetParameterValue("AccountNumber", ReturnAccountNumber(cboCashAccountNumber.SelectedValue))
                rptReport.SetParameterValue("BankID", ReturnBankID(Me.cboCashAccountNumber.SelectedValue))

                objfrmReportView = New BackOffice.Backoffice.frmReportView
                objfrmReportView.MdiParent = Me.MdiParent
                objfrmReportView.Source = rptReport
                'objfrmReportView.crvReportView.RefreshReport()
                objfrmReportView.Show()
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Palnilla de Caja", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub frmAuxiliarBanksBook_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbSaveToolBarState(Me.Name)

            mstrDefaultAccount = DefaultAccount()
            Call mListAccountNumber(False)
        End Sub

        Private Sub frmAuxiliarBanksBook_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmAuxiliarBanksBook_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub

        Function ReturnBankID(ByVal strString As String) As Integer
            Dim intPos As Integer
            Dim intLen As Integer
            Dim intBankID As Integer
            intPos = InStr(strString, "-")
            intBankID = CType(Mid(strString, 1, intPos - 1), Integer)
            Return intBankID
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

        Private Function mListAccountNumber(ByVal onlyActive As Boolean) As Boolean
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                dsDataSet = objTreasury.ListCashBox(onlyActive)

                If IsNothing(dsDataSet) = False Then
                    If dsDataSet.Tables(0).Rows.Count > 0 Then
                        Me.cboCashAccountNumber.Refresh()
                        Me.cboCashAccountNumber.DataSource = dsDataSet.Tables(0)
                        Me.cboCashAccountNumber.DisplayMember = "BankAndNumber"
                        Me.cboCashAccountNumber.ValueMember = "BankIDAndNumber"
                        'Me.cboCashAccountNumber.SelectedValue = mstrDefaultAccount

                        Return True
                    Else
                        MessageBox.Show("¡No hay cuentas de caja  creadas!")
                        Return False
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
                Return False
            Finally
                objTreasury = Nothing
            End Try
        End Function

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

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub rdbCash_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            mListAccountNumber(False)
        End Sub

        Private Sub rdbTC_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            mListAccountNumber(False)
        End Sub
    End Class
End Namespace

