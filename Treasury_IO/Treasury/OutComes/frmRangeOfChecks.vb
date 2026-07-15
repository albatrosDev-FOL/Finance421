Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class frmRangeOfChecks
        'Inherits IntegraMenuUserC.IntegraForm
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
        Friend WithEvents lblCheckNumber As System.Windows.Forms.Label
        Friend WithEvents cboListStockCheck As System.Windows.Forms.ComboBox
        Friend WithEvents cboListTreasuryAccounts As System.Windows.Forms.ComboBox
        Friend WithEvents lblAccountNumber As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboListStockCheckFinal As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRangeOfChecks))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox
            Me.Label1 = New System.Windows.Forms.Label
            Me.cboListStockCheckFinal = New System.Windows.Forms.ComboBox
            Me.lblCheckNumber = New System.Windows.Forms.Label
            Me.cboListStockCheck = New System.Windows.Forms.ComboBox
            Me.cboListTreasuryAccounts = New System.Windows.Forms.ComboBox
            Me.lblAccountNumber = New System.Windows.Forms.Label
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton(True)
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
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.cboListStockCheckFinal)
            Me.GroupBox1.Controls.Add(Me.lblCheckNumber)
            Me.GroupBox1.Controls.Add(Me.cboListStockCheck)
            Me.GroupBox1.Controls.Add(Me.cboListTreasuryAccounts)
            Me.GroupBox1.Controls.Add(Me.lblAccountNumber)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 52)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(368, 78)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(64, 80)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(32, 13)
            Me.Label1.TabIndex = 23
            Me.Label1.Text = "Final:"
            Me.Label1.Visible = False
            '
            'cboListStockCheckFinal
            '
            Me.cboListStockCheckFinal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListStockCheckFinal.Enabled = False
            Me.cboListStockCheckFinal.Location = New System.Drawing.Point(112, 80)
            Me.cboListStockCheckFinal.Name = "cboListStockCheckFinal"
            Me.cboListStockCheckFinal.Size = New System.Drawing.Size(167, 21)
            Me.cboListStockCheckFinal.TabIndex = 22
            Me.cboListStockCheckFinal.Visible = False
            '
            'lblCheckNumber
            '
            Me.lblCheckNumber.AutoSize = True
            Me.lblCheckNumber.Location = New System.Drawing.Point(8, 46)
            Me.lblCheckNumber.Name = "lblCheckNumber"
            Me.lblCheckNumber.Size = New System.Drawing.Size(37, 13)
            Me.lblCheckNumber.TabIndex = 21
            Me.lblCheckNumber.Text = "Inicial:"
            '
            'cboListStockCheck
            '
            Me.cboListStockCheck.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListStockCheck.Enabled = False
            Me.cboListStockCheck.Location = New System.Drawing.Point(112, 43)
            Me.cboListStockCheck.Name = "cboListStockCheck"
            Me.cboListStockCheck.Size = New System.Drawing.Size(167, 21)
            Me.cboListStockCheck.TabIndex = 20
            '
            'cboListTreasuryAccounts
            '
            Me.cboListTreasuryAccounts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTreasuryAccounts.Location = New System.Drawing.Point(112, 16)
            Me.cboListTreasuryAccounts.Name = "cboListTreasuryAccounts"
            Me.cboListTreasuryAccounts.Size = New System.Drawing.Size(248, 21)
            Me.cboListTreasuryAccounts.TabIndex = 18
            '
            'lblAccountNumber
            '
            Me.lblAccountNumber.AutoSize = True
            Me.lblAccountNumber.Location = New System.Drawing.Point(8, 16)
            Me.lblAccountNumber.Name = "lblAccountNumber"
            Me.lblAccountNumber.Size = New System.Drawing.Size(99, 13)
            Me.lblAccountNumber.TabIndex = 19
            Me.lblAccountNumber.Text = "Número de Cuenta:"
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(209, 136)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(75, 23)
            Me.btnAceptar.TabIndex = 1
            Me.btnAceptar.Text = "Aceptar"
            '
            'btnCancel
            '
            Me.btnCancel.Location = New System.Drawing.Point(290, 136)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(75, 23)
            Me.btnCancel.TabIndex = 2
            Me.btnCancel.Text = "Cancelar"
            '
            'frmRangeOfChecks
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(372, 163)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmRangeOfChecks"
            Me.Text = "Cheques"
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.btnAceptar, 0)
            Me.Controls.SetChildIndex(Me.btnCancel, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub
#End Region

#Region "Variables"
        Private mstrReportName As String
        Private objParameters As Collection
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
                    ' Call EditItem()
                Case 3 'Ultimo
                    'Call gLastItem(Me.grdGrilla, mintRowCount)
                    'Call EditItem()
                Case 4 'Buscar  
                    'Call Search()
                Case 5 'Nuevo
                    'Call NewItem()
                Case 6 'Editar
                    'Call EditItem()
                Case 7 'Grabar
                    'Call SaveItem()
                Case 8 'Deshacer
                    ' mblnValidate = False
                Case 9 'Delete
                    ' Call DeleteItem()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub
#End Region
        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
            If Me.cboListStockCheck.Enabled = True Then
                If Not IsNothing(Me.cboListStockCheck.SelectedValue) Then
                    If LoadReportToPrint() = True Then
                        Call PrintReportOutCome(CType(Me.cboListStockCheck.SelectedValue, Integer), CType(Me.cboListStockCheck.SelectedValue, Integer))
                    End If
                Else
                    MsgBox("¡Debe seleccionar un rango válido!")
                End If
            End If
        End Sub

#Region "REPORT"

        Private Function LoadReportToPrint() As Boolean
            Dim strReportPath As String
            Dim strReportName As String
            Dim blnOk As Boolean = True
            Dim objReportFormats As New Checks.clsChecksPrinting

            Try
                objReportFormats.UdlFileName = gstrBackOfficeUDLName
                objReportFormats.AgencyID = gintTravelAgencyID
                objReportFormats.ReportTypeID = 2
                objReportFormats.AccountNumber = ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)
                objReportFormats.BankID = ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue)
                objReportFormats.LoadReportToPrint()

                With objReportFormats
                    mstrReportName = .ReportName
                End With

                If Len(mstrReportName) > 0 Then
                    Return True
                Else
                    Throw New System.Exception("La cuenta Selecionada no tiene Formato de Cheque, revise la configuración en Impresión de Cheques y Egresos")
                    Return False
                End If

            Catch ex As Exception
                MessageBox.Show("La cuenta Selecionada no tiene Formato de Cheque, revise la configuración en Impresión de Cheques y Egresos", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Finally
                objReportFormats = Nothing
            End Try
        End Function

        Private Function PrintReportOutCome(ByVal intInitial As Integer, ByVal intFinal As Integer)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim oStringBuilder As New System.Text.StringBuilder
            Dim strReportPath As String = "\Reports\Treasury\"
            Dim strMontoLetras As String
            Dim objfrmReportView As frmReportView
            Dim checkFile As String
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparameter As SqlClient.SqlParameter
            Dim decAmount As Decimal
            Dim strNameCoin As String

            Try
                objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objParameters = New Collection

                AddParameter("@DocumentNumber", DbType.String, Me.cboListStockCheck.Text, ParameterDirection.Input)
                AddTxParameterDec("@Amount", System.Data.SqlDbType.Decimal, 0, ParameterDirection.Output, CType(18, Byte), CType(4, Byte))
                AddParameter("@NameCoin", DbType.String, "xxxxxxxxxxxxxxxxxxxx", ParameterDirection.InputOutput)

                objDatabase.SPName = "sp_AmountforCheck"

                If objDatabase.ExecuteSP(objParameters) Then
                    objparameter = objParameters.Item(2)
                    decAmount = objparameter.Value
                    objparameter = objParameters.Item(3)
                    strNameCoin = objparameter.Value
                Else
                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                    Return False
                End If

                strNameCoin = strNameCoin.ToUpper()

                strMontoLetras = ValorLetras(decAmount, strNameCoin)

                checkFile = Dir$(Application.StartupPath & strReportPath & mstrReportName)

                If checkFile.ToUpper = mstrReportName.ToUpper Then
                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportPath & mstrReportName)
                    rptReport.SetParameterValue("InitialDN", intInitial)
                    rptReport.SetParameterValue("FinalDN", intInitial)
                    rptReport.SetParameterValue("AgencyBranchID", gintTravelAgencyBranchID)
                    rptReport.SetParameterValue("MontoLetras", strMontoLetras)

                    objfrmReportView = New frmReportView
                    objfrmReportView.MdiParent = Me.MdiParent
                    objfrmReportView.Source = rptReport
                    'objfrmReportView.crvReportView.RefreshReport()
                    objfrmReportView.Show()
                Else
                    MessageBox.Show("El Archivo de Impresión " & mstrReportName & " No Se encuentra Instalado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Function
#End Region

        Private Sub frmRangeOfChecks_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbSaveToolBarState(Me.Name)
            Me.cboListStockCheck.Enabled = False
            Me.cboListStockCheckFinal.Enabled = False
            ListAccountNumber()
        End Sub

        Private Function ListAccountNumber()
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                RemoveHandler cboListTreasuryAccounts.SelectedIndexChanged, AddressOf cboListTreasuryAccounts_SelectedIndexChanged

                dsDataSet = objTreasury.ListNumberAndBank(False)
                Me.cboListTreasuryAccounts.DataSource = dsDataSet.Tables(0)
                Me.cboListTreasuryAccounts.DisplayMember = "BankAndNumber"
                Me.cboListTreasuryAccounts.ValueMember = "BankIDAndNumber"

                AddHandler cboListTreasuryAccounts.SelectedIndexChanged, AddressOf cboListTreasuryAccounts_SelectedIndexChanged

                cboListTreasuryAccounts.SelectedIndex = 0
                cboListTreasuryAccounts.SelectedIndex = 0
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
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

        Private Function ReturnAccountNumber(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intLen = Len(strString)
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, intPos + 1, intLen - intPos)
            Return strBankID
        End Function

        Private Sub FillInitial(ByVal strTreasuryAccounts As String, ByVal intBanckID As Integer)
            Dim objStockCheck As New Checks.clsCheckStock
            Dim dsStockCheck As DataSet
            Try
                With objStockCheck
                    .UdlFileName = gstrBackOfficeUDLName
                    .AccountNumber = strTreasuryAccounts
                    .BankID = intBanckID
                    .AgencyBranchID = gintTravelAgencyBranchID
                    dsStockCheck = .ListIssuedChecks()
                End With
                If dsStockCheck.Tables(0).Rows.Count = 0 Then
                    Me.cboListStockCheck.Enabled = False
                    Me.cboListStockCheckFinal.Enabled = False
                    Exit Sub
                Else
                    Me.cboListStockCheck.DataSource = dsStockCheck.Tables(0)
                    Me.cboListStockCheck.Refresh()
                    Me.cboListStockCheck.DisplayMember = "CheckNumber"
                    Me.cboListStockCheck.ValueMember = "EgresoNumber"

                    Me.cboListStockCheck.Enabled = True
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objStockCheck = Nothing
                dsStockCheck = Nothing
            End Try
        End Sub

        Private Sub FillFinal(ByVal strTreasuryAccounts As String, ByVal intBanckID As Integer)
            Dim objStockCheck As New Checks.clsCheckStock
            Dim dsStockCheck As DataSet

            Try
                With objStockCheck
                    .UdlFileName = gstrBackOfficeUDLName
                    .AccountNumber = strTreasuryAccounts
                    .BankID = intBanckID
                    .AgencyBranchID = gintTravelAgencyBranchID
                    dsStockCheck = .ListIssuedChecks()
                End With

                If dsStockCheck.Tables(0).Rows.Count = 0 Then
                    Me.cboListStockCheck.Enabled = False
                    Me.cboListStockCheckFinal.Enabled = False
                    Exit Sub
                Else
                    'Me.cboListStockCheckFinal.DataSource = Nothing
                    'Me.cboListStockCheckFinal.Items.Clear()
                    Me.cboListStockCheckFinal.DataSource = dsStockCheck.Tables(0)
                    Me.cboListStockCheckFinal.Refresh()
                    Me.cboListStockCheckFinal.DisplayMember = "CheckNumber"
                    Me.cboListStockCheckFinal.ValueMember = "EgresoNumber"

                    Me.cboListStockCheckFinal.Enabled = True
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objStockCheck = Nothing
                dsStockCheck = Nothing
            End Try
        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            Me.Close()
        End Sub

        Private Sub frmRangeOfChecks_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub

        Private Sub frmRangeOfChecks_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub cboListTreasuryAccounts_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboListTreasuryAccounts.SelectedIndexChanged
            Try
                Call FillInitial(ReturnAccountNumber(Me.cboListTreasuryAccounts.Text), ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue))
                '  Call FillFinal(ReturnAccountNumber(Me.cboListTreasuryAccounts.Text), ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue))
            Catch ex As Exception
                MsgBox(ex.ToString)
            End Try
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Function AddTxParameterDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal Direction As Data.ParameterDirection, ByVal Pres As Byte, ByVal Scale As Byte)
            Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
            oParam.Precision = Pres
            oParam.Scale = Scale
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function
    End Class

End Namespace
