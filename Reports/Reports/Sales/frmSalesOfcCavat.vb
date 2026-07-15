Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Reports
    Public Class frmSalesOfcCavat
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
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents LblBranches As System.Windows.Forms.Label
        Friend WithEvents CmbTravelAgyBranches As System.Windows.Forms.ComboBox
        Friend WithEvents chkAllBranch As System.Windows.Forms.CheckBox
        Friend WithEvents fraFromDate As System.Windows.Forms.GroupBox
        Friend WithEvents dtEvenDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtFromDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblEvenDate As System.Windows.Forms.Label
        Friend WithEvents lblFromDate As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesOfcCavat))
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.CmbTravelAgyBranches = New System.Windows.Forms.ComboBox()
            Me.chkAllBranch = New System.Windows.Forms.CheckBox()
            Me.LblBranches = New IntegraMenuUserC.uscLabel()
            Me.fraFromDate = New System.Windows.Forms.GroupBox()
            Me.dtEvenDate = New System.Windows.Forms.DateTimePicker()
            Me.dtFromDate = New System.Windows.Forms.DateTimePicker()
            Me.lblEvenDate = New IntegraMenuUserC.uscLabel()
            Me.lblFromDate = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2.SuspendLayout()
            Me.fraFromDate.SuspendLayout()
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
            Me.btnAceptar.Location = New System.Drawing.Point(272, 194)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(88, 24)
            Me.btnAceptar.TabIndex = 8
            Me.btnAceptar.Text = "&Aceptar"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.CmbTravelAgyBranches)
            Me.GroupBox2.Controls.Add(Me.chkAllBranch)
            Me.GroupBox2.Location = New System.Drawing.Point(4, 62)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(358, 57)
            Me.GroupBox2.TabIndex = 20
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Sucursal"
            '
            'CmbTravelAgyBranches
            '
            Me.CmbTravelAgyBranches.Enabled = False
            Me.CmbTravelAgyBranches.ItemHeight = 13
            Me.CmbTravelAgyBranches.Location = New System.Drawing.Point(20, 21)
            Me.CmbTravelAgyBranches.Name = "CmbTravelAgyBranches"
            Me.CmbTravelAgyBranches.Size = New System.Drawing.Size(260, 21)
            Me.CmbTravelAgyBranches.TabIndex = 11
            '
            'chkAllBranch
            '
            Me.chkAllBranch.Location = New System.Drawing.Point(286, 19)
            Me.chkAllBranch.Name = "chkAllBranch"
            Me.chkAllBranch.Size = New System.Drawing.Size(60, 24)
            Me.chkAllBranch.TabIndex = 12
            Me.chkAllBranch.Text = "Todas"
            '
            'LblBranches
            '
            Me.LblBranches.Location = New System.Drawing.Point(16, 48)
            Me.LblBranches.Name = "LblBranches"
            Me.LblBranches.Size = New System.Drawing.Size(48, 16)
            Me.LblBranches.TabIndex = 10
            Me.LblBranches.Text = "Sucursal :"
            '
            'fraFromDate
            '
            Me.fraFromDate.Controls.Add(Me.dtEvenDate)
            Me.fraFromDate.Controls.Add(Me.dtFromDate)
            Me.fraFromDate.Controls.Add(Me.lblEvenDate)
            Me.fraFromDate.Controls.Add(Me.lblFromDate)
            Me.fraFromDate.Location = New System.Drawing.Point(4, 120)
            Me.fraFromDate.Name = "fraFromDate"
            Me.fraFromDate.Size = New System.Drawing.Size(356, 54)
            Me.fraFromDate.TabIndex = 21
            Me.fraFromDate.TabStop = False
            Me.fraFromDate.Text = "Periodo"
            '
            'dtEvenDate
            '
            Me.dtEvenDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtEvenDate.Location = New System.Drawing.Point(229, 24)
            Me.dtEvenDate.Name = "dtEvenDate"
            Me.dtEvenDate.Size = New System.Drawing.Size(95, 20)
            Me.dtEvenDate.TabIndex = 3
            Me.dtEvenDate.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
            '
            'dtFromDate
            '
            Me.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtFromDate.Location = New System.Drawing.Point(61, 24)
            Me.dtFromDate.Name = "dtFromDate"
            Me.dtFromDate.Size = New System.Drawing.Size(97, 20)
            Me.dtFromDate.TabIndex = 2
            Me.dtFromDate.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
            '
            'lblEvenDate
            '
            Me.lblEvenDate.AutoSize = True
            Me.lblEvenDate.Location = New System.Drawing.Point(179, 30)
            Me.lblEvenDate.Name = "lblEvenDate"
            Me.lblEvenDate.Size = New System.Drawing.Size(35, 13)
            Me.lblEvenDate.TabIndex = 1
            Me.lblEvenDate.Text = "Hasta"
            '
            'lblFromDate
            '
            Me.lblFromDate.AutoSize = True
            Me.lblFromDate.Location = New System.Drawing.Point(17, 30)
            Me.lblFromDate.Name = "lblFromDate"
            Me.lblFromDate.Size = New System.Drawing.Size(38, 13)
            Me.lblFromDate.TabIndex = 0
            Me.lblFromDate.Text = "Desde"
            '
            'frmSalesOfcCavat
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.fraFromDate)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.btnAceptar)
            Me.Name = "frmSalesOfcCavat"
            Me.Size = New System.Drawing.Size(365, 221)
            Me.Controls.SetChildIndex(Me.btnAceptar, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.fraFromDate, 0)
            Me.GroupBox2.ResumeLayout(False)
            Me.fraFromDate.ResumeLayout(False)
            Me.fraFromDate.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private objParameters As Collection

        Private Sub btnAceptar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAceptar.Click

            Dim vBranchId As Integer
            If Me.chkAllBranch.Checked Then
                vBranchId = 0
            Else
                vBranchId = Me.CmbTravelAgyBranches.SelectedValue
            End If

            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_ReadInvoiceDetail"

                Dim strNomInforme As String
                strNomInforme = "\Reports\Sales\rptSalesOfcRange.rpt"

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialDocDate", DbType.DateTime, Me.dtFromDate.Value, ParameterDirection.Input)
                AddParameter("@FinalDocDate", DbType.DateTime, Me.dtEvenDate.Value, ParameterDirection.Input)
                AddParameter("@TravelAgencyBranchId", DbType.Int32, vBranchId, ParameterDirection.Input)
                AddParameter("@ShowAllInvoiceAndActiveReference", DbType.Boolean, True, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsDetailSales As DataSet
                    dsDetailSales = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load(Windows.Forms.Application.StartupPath & strNomInforme)
                    rptReport.SetParameterValue("InitialDate", Me.dtFromDate.Value)
                    rptReport.SetParameterValue("FinalDate", Me.dtEvenDate.Value)
                    rptReport.SetParameterValue("Agency", gstrtravelAgencyName)


                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsDetailSales.Tables(0))

                    Dim objfrmReportView As BackOffice.Backoffice.frmReportView
                    objfrmReportView = New frmReportView
                    objfrmReportView.Tittle = Me.Tittle
                    objfrmReportView.Source = rptReport
                    objfrmReportView.WindowState = FormWindowState.Maximized

                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                    dsDetailSales = Nothing

                Else
                    MsgBox("Error al generar el reporte " & _
                            objDatabase.ErrorNumber.ToString & _
                            objDatabase.ErrorDescription)
                End If
            Catch ex As Exception
                MsgBox("Error al generar reporte " & ex.Message, MsgBoxStyle.Critical)
            End Try
            Me.Cursor = System.Windows.Forms.Cursors.Default

        End Sub

        Private Sub frmSalesOfcCavat_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)
            Call mListTravelAgencyBranches()
            Me.chkAllBranch.Checked = True
            Me.dtEvenDate.Value = Now()
            Me.dtFromDate.Value = Now


        End Sub


        Private Sub mListTravelAgencyBranches()
            Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBranches As DataSet
            Dim intIndex As Integer

            Try
                objTravelAgencyBranches.UdlFileName = gstrBackOfficeUDLName
                objTravelAgencyBranches.AgencyID = gintTravelAgencyID
                objTravelAgencyBranches.Name = "%"

                dsTravelAgencyBranches = objTravelAgencyBranches.List


                Me.CmbTravelAgyBranches.DataSource = Nothing
                Me.CmbTravelAgyBranches.Items.Clear()

                Me.CmbTravelAgyBranches.DataSource = dsTravelAgencyBranches.Tables(0)
                Me.CmbTravelAgyBranches.DisplayMember = "Name"
                Me.CmbTravelAgyBranches.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objTravelAgencyBranches = Nothing
                dsTravelAgencyBranches = Nothing
            End Try

        End Sub

       

        'Private Sub frmSalesOfcCavat_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmSalesOfcCavat_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub chkAllBranch_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllBranch.CheckedChanged
            Me.CmbTravelAgyBranches.Enabled = Not Me.chkAllBranch.Checked
        End Sub

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

    End Class

End Namespace

