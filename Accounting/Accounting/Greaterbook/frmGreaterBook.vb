Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Accounting

    Public Class frmGreaterBook
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private frmPrim As frmMain
        Private objParameters As Collection
        Friend WithEvents chkNIIF As System.Windows.Forms.CheckBox
        Private dsCompany As DataSet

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
        Friend WithEvents grbAccountLevel As System.Windows.Forms.GroupBox
        Friend WithEvents optGroup As System.Windows.Forms.RadioButton
        Friend WithEvents optGreater As System.Windows.Forms.RadioButton
        Friend WithEvents optSubAccount As System.Windows.Forms.RadioButton
        Friend WithEvents optAuxiliar As System.Windows.Forms.RadioButton
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbCompany As System.Windows.Forms.GroupBox
        Friend WithEvents cboCompany As System.Windows.Forms.ComboBox
        Friend WithEvents chkMes13 As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmGreaterBook))
        Me.grbAccountLevel = New System.Windows.Forms.GroupBox()
        Me.optAuxiliar = New System.Windows.Forms.RadioButton()
        Me.optSubAccount = New System.Windows.Forms.RadioButton()
        Me.optGreater = New System.Windows.Forms.RadioButton()
        Me.optGroup = New System.Windows.Forms.RadioButton()
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbCompany = New System.Windows.Forms.GroupBox()
        Me.cboCompany = New System.Windows.Forms.ComboBox()
        Me.chkMes13 = New System.Windows.Forms.CheckBox()
        Me.chkNIIF = New System.Windows.Forms.CheckBox()
        Me.grbAccountLevel.SuspendLayout
        Me.grbPeriod.SuspendLayout
        Me.grbCompany.SuspendLayout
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
        'grbAccountLevel
        '
        Me.grbAccountLevel.Controls.Add(Me.optAuxiliar)
        Me.grbAccountLevel.Controls.Add(Me.optSubAccount)
        Me.grbAccountLevel.Controls.Add(Me.optGreater)
        Me.grbAccountLevel.Controls.Add(Me.optGroup)
        Me.grbAccountLevel.Location = New System.Drawing.Point(4, 57)
        Me.grbAccountLevel.Name = "grbAccountLevel"
        Me.grbAccountLevel.Size = New System.Drawing.Size(344, 48)
        Me.grbAccountLevel.TabIndex = 0
        Me.grbAccountLevel.TabStop = false
        Me.grbAccountLevel.Text = "Nivel de Cuenta"
        '
        'optAuxiliar
        '
        Me.optAuxiliar.AutoSize = true
        Me.optAuxiliar.Location = New System.Drawing.Point(272, 16)
        Me.optAuxiliar.Name = "optAuxiliar"
        Me.optAuxiliar.Size = New System.Drawing.Size(58, 17)
        Me.optAuxiliar.TabIndex = 3
        Me.optAuxiliar.Text = "Auxiliar"
        '
        'optSubAccount
        '
        Me.optSubAccount.AutoSize = true
        Me.optSubAccount.Location = New System.Drawing.Point(184, 16)
        Me.optSubAccount.Name = "optSubAccount"
        Me.optSubAccount.Size = New System.Drawing.Size(78, 17)
        Me.optSubAccount.TabIndex = 2
        Me.optSubAccount.Text = "SubCuenta"
        '
        'optGreater
        '
        Me.optGreater.AutoSize = true
        Me.optGreater.Location = New System.Drawing.Point(104, 16)
        Me.optGreater.Name = "optGreater"
        Me.optGreater.Size = New System.Drawing.Size(59, 17)
        Me.optGreater.TabIndex = 1
        Me.optGreater.Text = "Cuenta"
        '
        'optGroup
        '
        Me.optGroup.AutoSize = true
        Me.optGroup.Checked = true
        Me.optGroup.Location = New System.Drawing.Point(24, 16)
        Me.optGroup.Name = "optGroup"
        Me.optGroup.Size = New System.Drawing.Size(54, 17)
        Me.optGroup.TabIndex = 0
        Me.optGroup.TabStop = true
        Me.optGroup.Text = "Grupo"
        '
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.lblFinal)
        Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
        Me.grbPeriod.Location = New System.Drawing.Point(4, 111)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Size = New System.Drawing.Size(344, 60)
        Me.grbPeriod.TabIndex = 1
        Me.grbPeriod.TabStop = false
        Me.grbPeriod.Text = "Período"
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(21, 31)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(35, 13)
        Me.lblFinal.TabIndex = 3
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(75, 25)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(116, 20)
        Me.dtpFinalDate.TabIndex = 1
        '
        'cmdAccept
        '
        Me.cmdAccept.Location = New System.Drawing.Point(276, 268)
        Me.cmdAccept.Name = "cmdAccept"
        Me.cmdAccept.Size = New System.Drawing.Size(72, 23)
        Me.cmdAccept.TabIndex = 5
        Me.cmdAccept.Text = "Aceptar"
        '
        'grbCompany
        '
        Me.grbCompany.Controls.Add(Me.cboCompany)
        Me.grbCompany.Location = New System.Drawing.Point(4, 177)
        Me.grbCompany.Name = "grbCompany"
        Me.grbCompany.Size = New System.Drawing.Size(344, 54)
        Me.grbCompany.TabIndex = 2
        Me.grbCompany.TabStop = false
        Me.grbCompany.Text = "Compañía Contable"
        '
        'cboCompany
        '
        Me.cboCompany.Location = New System.Drawing.Point(6, 24)
        Me.cboCompany.Name = "cboCompany"
        Me.cboCompany.Size = New System.Drawing.Size(330, 21)
        Me.cboCompany.TabIndex = 0
        '
        'chkMes13
        '
        Me.chkMes13.AutoSize = true
        Me.chkMes13.Location = New System.Drawing.Point(10, 237)
        Me.chkMes13.Name = "chkMes13"
        Me.chkMes13.Size = New System.Drawing.Size(232, 17)
        Me.chkMes13.TabIndex = 3
        Me.chkMes13.Text = "Excluir Ultimo Comprobante de Cancelación"
        '
        'chkNIIF
        '
        Me.chkNIIF.AutoSize = true
        Me.chkNIIF.Location = New System.Drawing.Point(10, 267)
        Me.chkNIIF.Name = "chkNIIF"
        Me.chkNIIF.Size = New System.Drawing.Size(158, 17)
        Me.chkNIIF.TabIndex = 4
        Me.chkNIIF.Text = "Incluir Comprobante de NIIF"
        '
        'frmGreaterBook
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.chkNIIF)
        Me.Controls.Add(Me.chkMes13)
        Me.Controls.Add(Me.grbCompany)
        Me.Controls.Add(Me.cmdAccept)
        Me.Controls.Add(Me.grbPeriod)
        Me.Controls.Add(Me.grbAccountLevel)
        Me.Name = "frmGreaterBook"
        Me.Size = New System.Drawing.Size(384, 321)
        Me.Controls.SetChildIndex(Me.grbAccountLevel, 0)
        Me.Controls.SetChildIndex(Me.grbPeriod, 0)
        Me.Controls.SetChildIndex(Me.cmdAccept, 0)
        Me.Controls.SetChildIndex(Me.grbCompany, 0)
        Me.Controls.SetChildIndex(Me.chkMes13, 0)
        Me.Controls.SetChildIndex(Me.chkNIIF, 0)
        Me.grbAccountLevel.ResumeLayout(false)
        Me.grbAccountLevel.PerformLayout
        Me.grbPeriod.ResumeLayout(false)
        Me.grbPeriod.PerformLayout
        Me.grbCompany.ResumeLayout(false)
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

#End Region

        Private Sub frmDiaryBook_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            'Dim datInitial As New Date(intYear, intMonth, intDay)
            'datInitial = DateAdd(DateInterval.Day, 1, datInitial)

            dsCompany = New DataSet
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

                objParameters = New Collection

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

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

                    workRow = dsCompany.Tables("Company").Select("ID='" &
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

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString +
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

                    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
                    ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True    'salvar
                    ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True    'deshacer
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select

        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click

            Dim dsGreater As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim mintLevel As Integer
            Dim mintCompany As Integer

            ' compañia
            mintCompany = Me.cboCompany.SelectedValue
            Dim strNIT As String
            Dim workRow() As DataRow
            workRow = dsCompany.Tables(0).Select("ID='" & mintCompany & "'")
            strNIT = workRow(0).Item("Nit")

            ' nivel
            If Me.optGroup.Checked Then
                mintLevel = 1
            End If
            If Me.optGreater.Checked Then
                mintLevel = 2
            End If
            If Me.optSubAccount.Checked Then
                mintLevel = 3
            End If
            If Me.optAuxiliar.Checked Then
                mintLevel = 4
            End If

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GreaterBook"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection
            AddParameter("@intCompanyID", DbType.Int32, mintCompany, ParameterDirection.Input)
            AddParameter("@strCompanyName", DbType.String, Me.cboCompany.Text, ParameterDirection.Input)
            AddParameter("@strTitle", DbType.String, "Libro Mayor y Balances", ParameterDirection.Input)
            AddParameter("@intLevel", DbType.Int32, mintLevel, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
            AddParameter("@blnMes13", DbType.Boolean, Me.chkMes13.Checked, ParameterDirection.Input)
            AddParameter("@blnNIIF", DbType.Boolean, Me.chkNIIF.Checked, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsGreater = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(
          Directory.GetCurrentDirectory().ToString() & "\Reports\Accounting\rptGreaterBook.rpt")

                rptReport.SetParameterValue("nit", strNIT)
                rptReport.SetParameterValue("ExcUCompCan", chkMes13.Checked)
                rptReport.SetParameterValue("IncCompNiif", chkNIIF.Checked)

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsGreater.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
                objfrmReportView = Nothing

            Else

                MsgBox("Error al generar el reporte " + objDatabase.ErrorNumber.ToString +
                        objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function



    End Class

End Namespace