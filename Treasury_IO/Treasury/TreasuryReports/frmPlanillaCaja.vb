Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class frmPlanillaCaja
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Private objParameters As Collection
        Private frmPrim As frmMain
        Friend WithEvents CachedrptUniviajes1 As BackOffice.CachedrptUniviajes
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
        Friend WithEvents grbCompany As System.Windows.Forms.GroupBox
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents dtpDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboCaja As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents dptFin As System.Windows.Forms.DateTimePicker
        Friend WithEvents ckTodas As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPlanillaCaja))
        Me.grbCompany = New System.Windows.Forms.GroupBox()
        Me.ckTodas = New System.Windows.Forms.CheckBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.dptFin = New System.Windows.Forms.DateTimePicker()
        Me.cboCaja = New System.Windows.Forms.ComboBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.dtpDate = New System.Windows.Forms.DateTimePicker()
        Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.CachedrptUniviajes1 = New BackOffice.CachedrptUniviajes()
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
        'grbCompany
        '
        Me.grbCompany.Controls.Add(Me.ckTodas)
        Me.grbCompany.Controls.Add(Me.Label2)
        Me.grbCompany.Controls.Add(Me.dptFin)
        Me.grbCompany.Controls.Add(Me.cboCaja)
        Me.grbCompany.Controls.Add(Me.Label1)
        Me.grbCompany.Controls.Add(Me.lblInitial)
        Me.grbCompany.Controls.Add(Me.dtpDate)
        Me.grbCompany.Location = New System.Drawing.Point(3, 56)
        Me.grbCompany.Name = "grbCompany"
        Me.grbCompany.Size = New System.Drawing.Size(365, 101)
        Me.grbCompany.TabIndex = 8
        Me.grbCompany.TabStop = false
        '
        'ckTodas
        '
        Me.ckTodas.AutoSize = true
        Me.ckTodas.Location = New System.Drawing.Point(72, 52)
        Me.ckTodas.Name = "ckTodas"
        Me.ckTodas.Size = New System.Drawing.Size(100, 17)
        Me.ckTodas.TabIndex = 12
        Me.ckTodas.Text = "Todas las cajas"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(214, 79)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(35, 13)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "Hasta"
        '
        'dptFin
        '
        Me.dptFin.CustomFormat = "dd/MM/yyyy"
        Me.dptFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dptFin.Location = New System.Drawing.Point(253, 73)
        Me.dptFin.Name = "dptFin"
        Me.dptFin.Size = New System.Drawing.Size(104, 20)
        Me.dptFin.TabIndex = 10
        '
        'cboCaja
        '
        Me.cboCaja.Location = New System.Drawing.Point(72, 25)
        Me.cboCaja.Name = "cboCaja"
        Me.cboCaja.Size = New System.Drawing.Size(285, 21)
        Me.cboCaja.TabIndex = 8
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(18, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(28, 13)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Caja"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(18, 79)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(38, 13)
        Me.lblInitial.TabIndex = 6
        Me.lblInitial.Text = "Desde"
        '
        'dtpDate
        '
        Me.dtpDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDate.Location = New System.Drawing.Point(72, 73)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(104, 20)
        Me.dtpDate.TabIndex = 5
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Location = New System.Drawing.Point(285, 163)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(75, 25)
        Me.cmdAceptar.TabIndex = 9
        Me.cmdAceptar.Text = "Procesar"
        '
        'frmPlanillaCaja
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.cmdAceptar)
        Me.Controls.Add(Me.grbCompany)
        Me.Name = "frmPlanillaCaja"
        Me.Size = New System.Drawing.Size(371, 194)
        Me.Controls.SetChildIndex(Me.grbCompany, 0)
        Me.Controls.SetChildIndex(Me.cmdAceptar, 0)
        Me.grbCompany.ResumeLayout(false)
        Me.grbCompany.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmPlanillaCaja_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

            ' traer cuentas de caja
            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase1.SPName = "sp_GetCuentaXtPlanillaCaja"
            'objDatabase1.SPName = "sp_ListAccountsByAgency"

            objParameters = New Collection
            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intTipo", DbType.Int32, 1, ParameterDirection.Input)
            AddParameter("@intUserId", DbType.String, gintUserCode, ParameterDirection.Input)

            Dim dsCuenta As DataSet

            If objDatabase1.ExecuteSP(objParameters) Then

                dsCuenta = objDatabase1.Dataset

            Else

                Throw New System.Exception(objDatabase1.ErrorNumber.ToString +
                    " " + objDatabase1.ErrorDescription)

            End If

            RemoveHandler cboCaja.SelectedIndexChanged, AddressOf cboCaja_SelectedIndexChanged

            Me.cboCaja.DataSource = dsCuenta.Tables(0)
            Me.cboCaja.DisplayMember = "cuenta"
            Me.cboCaja.ValueMember = "llave"

            AddHandler cboCaja.SelectedIndexChanged, AddressOf cboCaja_SelectedIndexChanged

            objDatabase1 = Nothing
            dsCuenta = Nothing

            '''  ultimo cierre

            Dim datInicial As Date
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_GetMaxClose"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intBankID", DbType.Int32, Val(ReturnBankID(Me.cboCaja.SelectedValue)), ParameterDirection.Input)
            AddParameter("@strAccountNumber", DbType.String, ReturnAccountNumber(Me.cboCaja.SelectedValue), ParameterDirection.Input)
            AddParameter("@datCierre", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                datInicial = objParameters.Item(4).Value()

            Else

                MsgBox("Error " &
                        objDatabase.ErrorNumber.ToString &
                        objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

            Me.dtpDate.Value = datInicial

        End Sub

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

            If Me.ckTodas.Checked Then

                Call EjecutarReporteTodas()
            Else
                Call EjecutarReportePorCaja()

            End If


            'Dim objDatabase As New DataBaseCompV2.clsDbOperation

            'objDatabase.SPName = "sp_PlanillaCaja"
            'objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            'objParameters = New Collection

            'AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            'AddParameter("@intBankID", DbType.Int32, Val(ReturnBankID(Me.cboCaja.SelectedValue)), ParameterDirection.Input)
            'AddParameter("@strAccountNumber", DbType.String, ReturnAccountNumber(Me.cboCaja.SelectedValue), ParameterDirection.Input)
            'AddParameter("@datIni", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.Input)
            'AddParameter("@datFin", DbType.DateTime, Me.dptFin.Value, ParameterDirection.Input)

            'If objDatabase.ExecuteSP(objParameters) Then

            '    Dim dsAuxiliar As DataSet
            '    dsAuxiliar = objDatabase.Dataset

            '    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            '    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

            '    rptReport.Load( _
            '     Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\rptPlanillaCaja.rpt")

            '    tbCurrent = rptReport.Database.Tables(0)
            '    tbCurrent.SetDataSource(dsAuxiliar.Tables(0))

            '    Dim objfrmReportView As frmReportView  'cambiar y abajo el report
            '    objfrmReportView = New frmReportView
            '    objfrmReportView.Tittle = me.tittle
            '    objfrmReportView.Source = rptReport

            '    objfrmReportView.Show()
            '    objfrmReportView = Nothing

            '    dsAuxiliar = Nothing

            'Else

            '    MsgBox("Error al generar el cierre " & _
            '           objDatabase.ErrorNumber.ToString & _
            '           objDatabase.ErrorDescription)

            'End If

            'objDatabase = Nothing




        End Sub

        Private Sub EjecutarReportePorCaja()
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_PlanillaCaja"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intBankID", DbType.Int32, Val(ReturnBankID(Me.cboCaja.SelectedValue)), ParameterDirection.Input)
            AddParameter("@strAccountNumber", DbType.String, ReturnAccountNumber(Me.cboCaja.SelectedValue), ParameterDirection.Input)
            AddParameter("@datIni", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.Input)
            AddParameter("@datFin", DbType.DateTime, Me.dptFin.Value, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsAuxiliar As DataSet
                dsAuxiliar = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(
                 Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\rptPlanillaCaja.rpt")

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsAuxiliar.Tables(0))

                Dim objfrmReportView As frmReportView             'cambiar y abajo el report
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport

                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsAuxiliar = Nothing

            Else

                MsgBox("Error al generar el cierre " &
                 objDatabase.ErrorNumber.ToString &
                 objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing
        End Sub

        Private Sub EjecutarReporteTodas()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_PlanillaCajaTodas"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            'AddParameter("@intBankID", DbType.Int32, Val(ReturnBankID(Me.cboCaja.SelectedValue)), ParameterDirection.Input)
            'AddParameter("@strAccountNumber", DbType.String, ReturnAccountNumber(Me.cboCaja.SelectedValue), ParameterDirection.Input)
            AddParameter("@userID", DbType.Int32, gintUserCode, ParameterDirection.Input)
            AddParameter("@datIni", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.Input)
            AddParameter("@datFin", DbType.DateTime, Me.dptFin.Value, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsAuxiliar As DataSet
                dsAuxiliar = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\rptPlanillaCajaTodas.rpt")

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsAuxiliar.Tables(0))

                Dim objfrmReportView As frmReportView             'cambiar y abajo el report
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport

                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsAuxiliar = Nothing

            Else

                MsgBox("Error al generar el cierre " & _
                 objDatabase.ErrorNumber.ToString & _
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

        Private Sub cboCaja_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCaja.SelectedIndexChanged

            Dim datInicial As Date
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_GetMaxClose"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intBankID", DbType.Int32, Val(ReturnBankID(Me.cboCaja.SelectedValue)), ParameterDirection.Input)
            AddParameter("@strAccountNumber", DbType.String, ReturnAccountNumber(Me.cboCaja.SelectedValue), ParameterDirection.Input)
            AddParameter("@datCierre", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                datInicial = objParameters.Item(4).Value()

            Else

                MsgBox("Error " & _
                 objDatabase.ErrorNumber.ToString & _
                 objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

            Me.dtpDate.Value = datInicial

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10          'Salir

                    ' despues quitar
                    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True             'primero
                    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True             'anterior
                    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True             'siguiente
                    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True             'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True             'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True             'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True             'editar
                    ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True             'salvar
                    ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True             'deshacer
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True             'eliminar

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub ckTodas_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ckTodas.CheckedChanged
            If ckTodas.Checked Then
                Me.cboCaja.Enabled = False
            Else
                Me.cboCaja.Enabled = True

            End If
        End Sub
    End Class
End Namespace

