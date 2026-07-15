Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Accounting
    Public Class frmAlternatingBook
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)






        Private frmPrim As frmMain
        Private objParameters As Collection
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private objAccount As AlternatingCodes.clsAlternatingCodes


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
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbCompany As System.Windows.Forms.GroupBox
        Friend WithEvents cboCompany As System.Windows.Forms.ComboBox
        Friend WithEvents grbRangeAccounts As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtAuxiliar1 As System.Windows.Forms.TextBox
        Friend WithEvents txtAuxiliar2 As System.Windows.Forms.TextBox
        Friend WithEvents cmdFindAccount1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdFindAccount2 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblAccountName1 As System.Windows.Forms.Label
        Friend WithEvents lblAccountName2 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAlternatingBook))
            Me.grbPeriod = New System.Windows.Forms.GroupBox()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.lblFinal = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grbCompany = New System.Windows.Forms.GroupBox()
            Me.cboCompany = New System.Windows.Forms.ComboBox()
            Me.grbRangeAccounts = New System.Windows.Forms.GroupBox()
            Me.lblAccountName2 = New IntegraMenuUserC.uscLabel()
            Me.lblAccountName1 = New IntegraMenuUserC.uscLabel()
            Me.cmdFindAccount2 = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtAuxiliar2 = New System.Windows.Forms.TextBox()
            Me.cmdFindAccount1 = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtAuxiliar1 = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.grbPeriod.SuspendLayout()
            Me.grbCompany.SuspendLayout()
            Me.grbRangeAccounts.SuspendLayout()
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
            'grbPeriod
            '
            Me.grbPeriod.Controls.Add(Me.lblInitial)
            Me.grbPeriod.Controls.Add(Me.lblFinal)
            Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
            Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
            Me.grbPeriod.Location = New System.Drawing.Point(3, 144)
            Me.grbPeriod.Name = "grbPeriod"
            Me.grbPeriod.Size = New System.Drawing.Size(379, 52)
            Me.grbPeriod.TabIndex = 1
            Me.grbPeriod.TabStop = False
            Me.grbPeriod.Text = "Período"
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(16, 27)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(40, 21)
            Me.lblInitial.TabIndex = 4
            Me.lblInitial.Text = "Desde"
            '
            'lblFinal
            '
            Me.lblFinal.Location = New System.Drawing.Point(176, 27)
            Me.lblFinal.Name = "lblFinal"
            Me.lblFinal.Size = New System.Drawing.Size(48, 21)
            Me.lblFinal.TabIndex = 3
            Me.lblFinal.Text = "Hasta"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(232, 22)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpFinalDate.TabIndex = 1
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(72, 22)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpInitialDate.TabIndex = 0
            '
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(310, 260)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(72, 22)
            Me.cmdAccept.TabIndex = 4
            Me.cmdAccept.Text = "Aceptar"
            '
            'grbCompany
            '
            Me.grbCompany.Controls.Add(Me.cboCompany)
            Me.grbCompany.Location = New System.Drawing.Point(3, 201)
            Me.grbCompany.Name = "grbCompany"
            Me.grbCompany.Size = New System.Drawing.Size(379, 52)
            Me.grbCompany.TabIndex = 3
            Me.grbCompany.TabStop = False
            Me.grbCompany.Text = "Compañía Contable"
            '
            'cboCompany
            '
            Me.cboCompany.Location = New System.Drawing.Point(8, 22)
            Me.cboCompany.Name = "cboCompany"
            Me.cboCompany.Size = New System.Drawing.Size(365, 21)
            Me.cboCompany.TabIndex = 0
            '
            'grbRangeAccounts
            '
            Me.grbRangeAccounts.Controls.Add(Me.lblAccountName2)
            Me.grbRangeAccounts.Controls.Add(Me.lblAccountName1)
            Me.grbRangeAccounts.Controls.Add(Me.cmdFindAccount2)
            Me.grbRangeAccounts.Controls.Add(Me.txtAuxiliar2)
            Me.grbRangeAccounts.Controls.Add(Me.cmdFindAccount1)
            Me.grbRangeAccounts.Controls.Add(Me.txtAuxiliar1)
            Me.grbRangeAccounts.Controls.Add(Me.Label2)
            Me.grbRangeAccounts.Controls.Add(Me.Label1)
            Me.grbRangeAccounts.Location = New System.Drawing.Point(3, 56)
            Me.grbRangeAccounts.Name = "grbRangeAccounts"
            Me.grbRangeAccounts.Size = New System.Drawing.Size(379, 86)
            Me.grbRangeAccounts.TabIndex = 0
            Me.grbRangeAccounts.TabStop = False
            Me.grbRangeAccounts.Text = "Códigos Alternos"
            '
            'lblAccountName2
            '
            Me.lblAccountName2.AutoSize = True
            Me.lblAccountName2.Location = New System.Drawing.Point(32, 89)
            Me.lblAccountName2.Name = "lblAccountName2"
            Me.lblAccountName2.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName2.TabIndex = 20
            '
            'lblAccountName1
            '
            Me.lblAccountName1.AutoSize = True
            Me.lblAccountName1.Location = New System.Drawing.Point(32, 45)
            Me.lblAccountName1.Name = "lblAccountName1"
            Me.lblAccountName1.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName1.TabIndex = 19
            '
            'cmdFindAccount2
            '
            Me.cmdFindAccount2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount2.Location = New System.Drawing.Point(264, 55)
            Me.cmdFindAccount2.Name = "cmdFindAccount2"
            Me.cmdFindAccount2.Size = New System.Drawing.Size(24, 21)
            Me.cmdFindAccount2.TabIndex = 4
            Me.cmdFindAccount2.Text = "..."
            '
            'txtAuxiliar2
            '
            Me.txtAuxiliar2.Location = New System.Drawing.Point(80, 55)
            Me.txtAuxiliar2.Name = "txtAuxiliar2"
            Me.txtAuxiliar2.Size = New System.Drawing.Size(168, 20)
            Me.txtAuxiliar2.TabIndex = 2
            '
            'cmdFindAccount1
            '
            Me.cmdFindAccount1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount1.Location = New System.Drawing.Point(264, 22)
            Me.cmdFindAccount1.Name = "cmdFindAccount1"
            Me.cmdFindAccount1.Size = New System.Drawing.Size(24, 21)
            Me.cmdFindAccount1.TabIndex = 2
            Me.cmdFindAccount1.Text = "..."
            '
            'txtAuxiliar1
            '
            Me.txtAuxiliar1.Location = New System.Drawing.Point(80, 22)
            Me.txtAuxiliar1.Name = "txtAuxiliar1"
            Me.txtAuxiliar1.Size = New System.Drawing.Size(168, 20)
            Me.txtAuxiliar1.TabIndex = 1
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(6, 55)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(64, 21)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Hasta"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(6, 22)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(64, 21)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Desde"
            '
            'frmAlternatingBook
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.grbRangeAccounts)
            Me.Controls.Add(Me.grbCompany)
            Me.Controls.Add(Me.cmdAccept)
            Me.Controls.Add(Me.grbPeriod)
            Me.Name = "frmAlternatingBook"
            Me.Size = New System.Drawing.Size(385, 287)
            Me.Controls.SetChildIndex(Me.grbPeriod, 0)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.grbCompany, 0)
            Me.Controls.SetChildIndex(Me.grbRangeAccounts, 0)
            Me.grbPeriod.ResumeLayout(False)
            Me.grbCompany.ResumeLayout(False)
            Me.grbRangeAccounts.ResumeLayout(False)
            Me.grbRangeAccounts.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmAlternatingBook_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            '
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Dim intDay As Integer
            Dim intMonth As Integer
            Dim intYear As Integer

            objDateOfClosing.Load()

            intDay = objDateOfClosing.Day
            intMonth = objDateOfClosing.Month
            intYear = objDateOfClosing.Year
            objDateOfClosing = Nothing

            Dim datInitial As New Date(intYear, intMonth, intDay)

            datInitial = DateAdd(DateInterval.Day, 1, datInitial)
            Me.dtpInitialDate.Value = datInitial

            Dim dsCompany As New DataSet
            Dim tblCompany As New DataTable("Company")
            tblCompany.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblCompany.Columns.Add("Name", System.Type.GetType("System.String"))
            tblCompany.Columns.Add("Nit", System.Type.GetType("System.String"))
            dsCompany.Tables.Add(tblCompany)

            Dim n As Integer
            Dim nitem As Integer
            For n = 1 To gcolTravelAgencyBranches.Count

                nitem = gcolTravelAgencyBranches.Item(n).ID
                Dim drNewRow As DataRow = dsCompany.Tables("Company").NewRow

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetCompany"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection
                AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intCompanyID", DbType.Int32, 0, ParameterDirection.InputOutput)
                AddParameter("@strCompanyName", DbType.String, "0", ParameterDirection.InputOutput)
                objParameters.Item(3).Size = 100
                AddParameter("@strCompanyNIT", DbType.String, "0", ParameterDirection.InputOutput)
                objParameters.Item(4).Size = 100
                AddParameter("@intTravelAgencyBranchID", DbType.Int32, nitem, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    '''''''''''''''''''''''''''''''''''''
                    'revisar que el id no este ya incluido
                    Dim workRow() As DataRow

                    workRow = dsCompany.Tables("Company").Select("ID='" & _
                        objParameters.Item(2).value & "'")


                    If workRow.GetLength(0) = 0 And objParameters.Item(2).value <> 99999 Then

                        drNewRow("ID") = objParameters.Item(2).value
                        drNewRow("Name") = objParameters.Item(3).value
                        drNewRow("Nit") = objParameters.Item(4).value
                        dsCompany.Tables("Company").Rows.Add(drNewRow)

                    End If
                    workRow = Nothing
                    ''''''''''''''''''''''''''''''''''''''''''''''''''

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If

                objDatabase = Nothing

            Next

            Me.cboCompany.DataSource = dsCompany.Tables(0)
            Me.cboCompany.DisplayMember = "Name"
            Me.cboCompany.ValueMember = "ID"

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    ' despues quitar
                    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
                    ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True    'salvar
                    ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True    'deshacer
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True    'eliminar

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        ' pendiente
        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click

            Dim pasa As Boolean
            pasa = True

            If Len(Me.txtAuxiliar1.Text) = 0 Or Len(Me.txtAuxiliar2.Text) = 0 Then
                MsgBox("Debe seleccionar un rango de cuentas")
                pasa = False
                Me.txtAuxiliar1.Focus()
            End If

            If pasa Then

                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                'compañia
                Dim mintCompany As Integer
                mintCompany = Me.cboCompany.SelectedValue

                Dim strAcc1 As String
                Dim strAcc2 As String

                strAcc1 = Me.txtAuxiliar1.Text
                strAcc2 = Me.txtAuxiliar2.Text

                objDatabase.SPName = "sp_AlternatingBook"
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@intCompanyID", DbType.Int32, mintCompany, ParameterDirection.Input)
                AddParameter("@strCompanyName", DbType.String, Me.cboCompany.Text, ParameterDirection.Input)
                AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
                AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
                AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@strAccount1", DbType.String, strAcc1, ParameterDirection.Input)
                AddParameter("@strAccount2", DbType.String, strAcc2, ParameterDirection.Input)
                AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsAuxiliar As DataSet
                    dsAuxiliar = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load( _
                     Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptAlternatingBook.rpt")

                    ' rptReport.Load("..\Accounting\AlternatingBook\rptAlternatingBook.rpt")


                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsAuxiliar.Tables(0))

                    Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                    objfrmReportView = New frmReportView()
                    objfrmReportView.Tittle = Me.Tittle
                    objfrmReportView.Source = rptReport

                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                    dsAuxiliar = Nothing

                Else

                    MsgBox("Error al generar el reporte " & _
                            objDatabase.ErrorNumber.ToString & _
                            objDatabase.ErrorDescription)

                End If

                objDatabase = Nothing

            End If  ' pasa

        End Sub


        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub txtAuxiliar1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar1.Leave
            If Len(Me.txtAuxiliar1.Text) > 0 Then
                objAccount = New AlternatingCodes.clsAlternatingCodes

                objAccount.UdlFileName = gstrBackOfficeUDLName
                objAccount.TravelAgencyID = gintTravelAgencyID
                objAccount.Name = ""
                'objAccount.ID = 0

                objAccount.Code = Me.txtAuxiliar1.Text

                Dim dsAccounts As DataSet
                dsAccounts = objAccount.List

                If dsAccounts.Tables(0).Rows.Count <> 0 Then
                    Me.lblAccountName1.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
                Else
                    MsgBox("No existe la cuenta")
                    Dim oo As Object
                    Dim ii As System.EventArgs
                    cmdFindAccount1_Click(oo, ii)
                End If

                dsAccounts = Nothing
                objAccount = Nothing
            End If

        End Sub

        Private Sub cmdFindAccount1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindAccount1.Click

            objAccount = New AlternatingCodes.clsAlternatingCodes

            Dim objfrmSearchA As frmAccountsSearchAl

            objfrmSearchA = New frmAccountsSearchAl
            objfrmSearchA.objAccount = objAccount
            objfrmSearchA.ShowDialog()

            Me.txtAuxiliar1.Text = objAccount.Code
            Me.lblAccountName1.Text = objAccount.Name

            objAccount = Nothing
            objfrmSearchA = Nothing

        End Sub

        Private Sub txtAuxiliar2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar2.Leave

            objAccount = New AlternatingCodes.clsAlternatingCodes

            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = ""

            objAccount.Code = Me.txtAuxiliar2.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName2.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

            Else

                MsgBox("No existe la cuenta")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindAccount2_Click(oo, ii)

            End If

            dsAccounts = Nothing
            objAccount = Nothing

        End Sub

        Private Sub cmdFindAccount2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindAccount2.Click


            objAccount = New AlternatingCodes.clsAlternatingCodes

            Dim objfrmSearchA As frmAccountsSearchAl

            objfrmSearchA = New frmAccountsSearchAl
            objfrmSearchA.objAccount = objAccount
            objfrmSearchA.ShowDialog()

            Me.txtAuxiliar2.Text = objAccount.Code
            Me.lblAccountName2.Text = objAccount.Name

            objAccount = Nothing
            objfrmSearchA = Nothing


        End Sub

        Private Sub txtAuxiliar1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAuxiliar1.TextChanged

        End Sub
    End Class
End Namespace


