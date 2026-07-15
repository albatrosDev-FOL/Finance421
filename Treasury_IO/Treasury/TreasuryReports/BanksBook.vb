Imports CrystalDecisions.CrystalReports.Engine
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports System.IO

Namespace Treasury_IO
    Public Class frmBanksBook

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
        Friend WithEvents grbBanksBook As System.Windows.Forms.GroupBox
        Friend WithEvents lblInitialDate As System.Windows.Forms.Label
        Friend WithEvents lblFinalDate As System.Windows.Forms.Label
        Friend WithEvents lblAccount As System.Windows.Forms.Label
        Friend WithEvents cboBankAccount As System.Windows.Forms.ComboBox
        Friend WithEvents btnReport As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBanksBook))
            Me.grbBanksBook = New System.Windows.Forms.GroupBox()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.cboBankAccount = New System.Windows.Forms.ComboBox()
            Me.lblAccount = New IntegraMenuUserC.uscLabel()
            Me.lblFinalDate = New IntegraMenuUserC.uscLabel()
            Me.lblInitialDate = New IntegraMenuUserC.uscLabel()
            Me.btnReport = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grbBanksBook.SuspendLayout()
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
            'grbBanksBook
            '
            Me.grbBanksBook.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grbBanksBook.Controls.Add(Me.dtpInitialDate)
            Me.grbBanksBook.Controls.Add(Me.dtpFinalDate)
            Me.grbBanksBook.Controls.Add(Me.cboBankAccount)
            Me.grbBanksBook.Controls.Add(Me.lblAccount)
            Me.grbBanksBook.Controls.Add(Me.lblFinalDate)
            Me.grbBanksBook.Controls.Add(Me.lblInitialDate)
            Me.grbBanksBook.Location = New System.Drawing.Point(1, 57)
            Me.grbBanksBook.Name = "grbBanksBook"
            Me.grbBanksBook.Size = New System.Drawing.Size(417, 72)
            Me.grbBanksBook.TabIndex = 0
            Me.grbBanksBook.TabStop = False
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(89, 13)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(112, 20)
            Me.dtpInitialDate.TabIndex = 9
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(300, 13)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(112, 20)
            Me.dtpFinalDate.TabIndex = 8
            '
            'cboBankAccount
            '
            Me.cboBankAccount.Location = New System.Drawing.Point(89, 39)
            Me.cboBankAccount.Name = "cboBankAccount"
            Me.cboBankAccount.Size = New System.Drawing.Size(323, 21)
            Me.cboBankAccount.TabIndex = 7
            '
            'lblAccount
            '
            Me.lblAccount.AutoSize = True
            Me.lblAccount.Location = New System.Drawing.Point(13, 42)
            Me.lblAccount.Name = "lblAccount"
            Me.lblAccount.Size = New System.Drawing.Size(44, 13)
            Me.lblAccount.TabIndex = 6
            Me.lblAccount.Text = "Cuenta:"
            '
            'lblFinalDate
            '
            Me.lblFinalDate.AutoSize = True
            Me.lblFinalDate.Location = New System.Drawing.Point(224, 19)
            Me.lblFinalDate.Name = "lblFinalDate"
            Me.lblFinalDate.Size = New System.Drawing.Size(65, 13)
            Me.lblFinalDate.TabIndex = 1
            Me.lblFinalDate.Text = "Fecha Final:"
            '
            'lblInitialDate
            '
            Me.lblInitialDate.AutoSize = True
            Me.lblInitialDate.Location = New System.Drawing.Point(13, 19)
            Me.lblInitialDate.Name = "lblInitialDate"
            Me.lblInitialDate.Size = New System.Drawing.Size(70, 13)
            Me.lblInitialDate.TabIndex = 0
            Me.lblInitialDate.Text = "Fecha Inicial:"
            '
            'btnReport
            '
            Me.btnReport.Location = New System.Drawing.Point(338, 135)
            Me.btnReport.Name = "btnReport"
            Me.btnReport.Size = New System.Drawing.Size(75, 23)
            Me.btnReport.TabIndex = 8
            Me.btnReport.Text = "Aceptar"
            '
            'frmBanksBook
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.grbBanksBook)
            Me.Controls.Add(Me.btnReport)
            Me.Name = "frmBanksBook"
            Me.Size = New System.Drawing.Size(418, 162)
            Me.Controls.SetChildIndex(Me.btnReport, 0)
            Me.Controls.SetChildIndex(Me.grbBanksBook, 0)
            Me.grbBanksBook.ResumeLayout(False)
            Me.grbBanksBook.PerformLayout()
            Me.ResumeLayout(False)

        End Sub
#End Region

#Region "VARIABLES"
        Private mdsDataSet As New DataSet

#End Region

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
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
#End Region

        Private Sub frmBanksBook_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

            Call ListAccountNumber() 'Loads bank and account number
        End Sub

        Function LoadSaldo()
            Dim initialDate As New Date(dtpInitialDate.Value.Year, dtpInitialDate.Value.Month, dtpInitialDate.Value.Day)
            Dim endDate As New Date(dtpFinalDate.Value.Year, dtpFinalDate.Value.Month, dtpFinalDate.Value.Day)
            Dim decSaldo As Decimal
            Dim objReport As New Treasury.clsTreasuryReports

            objReport.UdlFileName = gstrBackOfficeUDLName
            objReport.BankID = ReturnBankID(Me.cboBankAccount.SelectedValue)
            objReport.AccountNumber = ReturnAccountNumber(Me.cboBankAccount.SelectedValue)
            objReport.AgencyBranchID = gintTravelAgencyBranchID
            objReport.FinalDate = Me.dtpFinalDate.Value
            objReport.InitialDate = Me.dtpInitialDate.Value
            mdsDataSet = objReport.LibroDebancos
            objReport = Nothing
        End Function

#Region "METHODS"
        Private Function ListAccountNumber()
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                dsDataSet = objTreasury.ListNumberAndBank(False)
                Me.cboBankAccount.DataSource = dsDataSet.Tables(0)
                Me.cboBankAccount.DisplayMember = "BankAndNumber"
                Me.cboBankAccount.ValueMember = "BankIDAndNumber"
            Catch ex As Exception
                MessageBox.Show("No se pudo cargar la lista de Cuentas" & ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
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
#End Region

        Private Sub btnReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReport.Click
            If InsertBanksBook() = True Then
                Call PrintReport()
            Else
                MsgBox("¡Imposible generar el reporte!")
            End If
        End Sub

        Private Function InsertBanksBook() As Boolean
            Dim blnRet As Boolean = False
            Dim objTreasury As New Treasury.clsClosing
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.InitialDate = Me.dtpInitialDate.Value
                objTreasury.FinalDate = Me.dtpFinalDate.Value
                objTreasury.BankID = ReturnBankID(Me.cboBankAccount.SelectedValue)
                objTreasury.AccountNumber = ReturnAccountNumber(Me.cboBankAccount.SelectedValue)

                blnRet = objTreasury.InsertBanksBook()

            Catch ex As Exception
                MessageBox.Show("No se pudo cargar la lista de Cuentas" & ex.Message, Me.Text)

            Finally
                objTreasury = Nothing
            End Try

            Return blnRet
        End Function

        'Private Sub frmBanksBook_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmBanksBook_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Function PrintReport()
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim strReportPath As String
            Dim strReportName As String
            Dim objReportFormats As New ReportFormats.clsFormats


            Try
                objReportFormats.UdlFileName = gstrBackOfficeUDLName

                objReportFormats.FormatTypeID = 2   'Recibo de Caja
                objReportFormats.DefaultReport = True

                objReportFormats.LoadReportFormats()

                With objReportFormats
                    strReportPath = .ReportPath
                    strReportName = .ReportName
                End With
            Catch ex As Exception
                MessageBox.Show("No se pudo cargar los datos del reporte", "Libro de Bancos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            Finally
                objReportFormats = Nothing
            End Try

            'application.LocalUserAppDataPath
            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportPath & "rptBanksBook.rpt")
                rptReport.SetParameterValue("@datInitialDate", Me.dtpInitialDate.Value)
                rptReport.SetParameterValue("@datFinalDate", Me.dtpFinalDate.Value)
                rptReport.SetParameterValue("@intBankID", ReturnBankID(Me.cboBankAccount.SelectedValue))
                rptReport.SetParameterValue("@strAccountNumber", ReturnAccountNumber(Me.cboBankAccount.SelectedValue))
                rptReport.SetParameterValue("@intAgencyBranchID", gintTravelAgencyBranchID)

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Libro de bancos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End Try

            For Each MyTable In rptReport.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.Tittle = Me.Tittle
            objfrmReportView.Source = rptReport
            'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
            ''objfrmReportView.crvReportView.RefreshReport()
            'objfrmReportView = Nothing
        End Function
    End Class

End Namespace
