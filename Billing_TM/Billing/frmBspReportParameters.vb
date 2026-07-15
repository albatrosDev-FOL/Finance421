Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Billing_IO
    Public Class frmBspReportParameters
        Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents optBsp As System.Windows.Forms.RadioButton
        Friend WithEvents cboIATA As System.Windows.Forms.ComboBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents cboreport As System.Windows.Forms.ComboBox
        Friend WithEvents dtpFrom As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpTo As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpPresentation As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents optCons As System.Windows.Forms.RadioButton
        Friend WithEvents chkAllIataCode As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.optCons = New System.Windows.Forms.RadioButton()
            Me.optBsp = New System.Windows.Forms.RadioButton()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.chkAllIataCode = New System.Windows.Forms.CheckBox()
            Me.dtpPresentation = New System.Windows.Forms.DateTimePicker()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.dtpTo = New System.Windows.Forms.DateTimePicker()
            Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.cboreport = New System.Windows.Forms.ComboBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cboIATA = New System.Windows.Forms.ComboBox()
            Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optCons)
            Me.GroupBox1.Controls.Add(Me.optBsp)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 3)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(393, 56)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'optCons
            '
            Me.optCons.Location = New System.Drawing.Point(192, 18)
            Me.optCons.Name = "optCons"
            Me.optCons.Size = New System.Drawing.Size(182, 28)
            Me.optCons.TabIndex = 1
            Me.optCons.Text = "Consecutivo por Boleto"
            '
            'optBsp
            '
            Me.optBsp.Checked = True
            Me.optBsp.Location = New System.Drawing.Point(19, 18)
            Me.optBsp.Name = "optBsp"
            Me.optBsp.Size = New System.Drawing.Size(125, 28)
            Me.optBsp.TabIndex = 0
            Me.optBsp.TabStop = True
            Me.optBsp.Text = "Reporte Bsp"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.chkAllIataCode)
            Me.GroupBox2.Controls.Add(Me.dtpPresentation)
            Me.GroupBox2.Controls.Add(Me.Label5)
            Me.GroupBox2.Controls.Add(Me.dtpTo)
            Me.GroupBox2.Controls.Add(Me.dtpFrom)
            Me.GroupBox2.Controls.Add(Me.Label4)
            Me.GroupBox2.Controls.Add(Me.Label3)
            Me.GroupBox2.Controls.Add(Me.cboreport)
            Me.GroupBox2.Controls.Add(Me.Label2)
            Me.GroupBox2.Controls.Add(Me.Label1)
            Me.GroupBox2.Controls.Add(Me.cboIATA)
            Me.GroupBox2.Location = New System.Drawing.Point(5, 60)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(393, 175)
            Me.GroupBox2.TabIndex = 1
            Me.GroupBox2.TabStop = False
            '
            'chkAllIataCode
            '
            Me.chkAllIataCode.Checked = True
            Me.chkAllIataCode.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllIataCode.Location = New System.Drawing.Point(221, 35)
            Me.chkAllIataCode.Name = "chkAllIataCode"
            Me.chkAllIataCode.Size = New System.Drawing.Size(125, 27)
            Me.chkAllIataCode.TabIndex = 13
            Me.chkAllIataCode.Text = "Todos Los Iatas"
            '
            'dtpPresentation
            '
            Me.dtpPresentation.CustomFormat = "dd/MM/yyyy"
            Me.dtpPresentation.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpPresentation.Location = New System.Drawing.Point(19, 138)
            Me.dtpPresentation.Name = "dtpPresentation"
            Me.dtpPresentation.Size = New System.Drawing.Size(163, 22)
            Me.dtpPresentation.TabIndex = 12
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(19, 120)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(154, 18)
            Me.Label5.TabIndex = 11
            Me.Label5.Text = "Fecha de Presentación:"
            '
            'dtpTo
            '
            Me.dtpTo.CustomFormat = "dd/MM/yyyy"
            Me.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpTo.Location = New System.Drawing.Point(211, 92)
            Me.dtpTo.Name = "dtpTo"
            Me.dtpTo.Size = New System.Drawing.Size(163, 22)
            Me.dtpTo.TabIndex = 10
            '
            'dtpFrom
            '
            Me.dtpFrom.CustomFormat = "dd/MM/yyyy"
            Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFrom.Location = New System.Drawing.Point(19, 92)
            Me.dtpFrom.Name = "dtpFrom"
            Me.dtpFrom.Size = New System.Drawing.Size(163, 22)
            Me.dtpFrom.TabIndex = 9
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(19, 74)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(106, 18)
            Me.Label4.TabIndex = 8
            Me.Label4.Text = "Ventas Desde:"
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(211, 74)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(58, 18)
            Me.Label3.TabIndex = 7
            Me.Label3.Text = "Hasta:"
            '
            'cboreport
            '
            Me.cboreport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboreport.Items.AddRange(New Object() {"Domestico", "Internacional", "Ambos"})
            Me.cboreport.Location = New System.Drawing.Point(211, 138)
            Me.cboreport.Name = "cboreport"
            Me.cboreport.Size = New System.Drawing.Size(163, 24)
            Me.cboreport.TabIndex = 4
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(211, 120)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(120, 18)
            Me.Label2.TabIndex = 3
            Me.Label2.Text = "Reporte:"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(19, 18)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(154, 19)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Ventas del Codigo IATA:"
            '
            'cboIATA
            '
            Me.cboIATA.Enabled = False
            Me.cboIATA.Location = New System.Drawing.Point(19, 37)
            Me.cboIATA.Name = "cboIATA"
            Me.cboIATA.Size = New System.Drawing.Size(163, 24)
            Me.cboIATA.TabIndex = 0
            '
            'cmdOk
            '
            Me.cmdOk.Location = New System.Drawing.Point(196, 252)
            Me.cmdOk.Name = "cmdOk"
            Me.cmdOk.Size = New System.Drawing.Size(90, 26)
            Me.cmdOk.TabIndex = 2
            Me.cmdOk.Text = "Aceptar"
            '
            'cmdCancel
            '
            Me.cmdCancel.Location = New System.Drawing.Point(289, 252)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(90, 26)
            Me.cmdCancel.TabIndex = 3
            Me.cmdCancel.Text = "Cancelar"
            '
            'frmBspReportParameters
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(413, 296)
            Me.Controls.Add(Me.cmdCancel)
            Me.Controls.Add(Me.cmdOk)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmBspReportParameters"
            Me.Text = "Reporte BSP y Consecutivo por Boleto"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private oParams As Collection
        Private intNatAnulTKT As Integer
        Private intIntAnulTKT As Integer
        Private intNatReemTKT As Integer
        Private intIntReemTKT As Integer
        Private intNatConjTKT As Integer
        Private intIntConjTKT As Integer
        Private intNatCheckedTKT As Integer
        Private intIntCheckedTKT As Integer

        Private Sub frmBspReportParameters_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            LoadIataCodes()
            gTlbDeActivatedEdition()
            gTlbDeActivateNavigation()
            cboreport.SelectedIndex = 1
        End Sub
        Private Sub LoadIataCodes()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsIata As DataSet
            Dim DR As DataRow

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_IATAS_FROM_AGENCY"
            oParams = New Collection
            AddParameter("@TRAVELAGENCY_ID", gintTravelAgencyID, DbType.Int64)

            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            Try

                If objDb.ExecuteSP(oParams) Then
                    dsIata = objDb.Dataset
                    'DR = dsIata.Tables(0).NewRow
                    'DR.Item("IataCode") = "- TODOS -"
                    'DR.Item("TRAVELAGENCYBRANCHID") = -1

                    'dsIata.Tables(0).Rows.Add(DR)

                    cboIATA.DataSource = dsIata.Tables(0)
                    cboIATA.DisplayMember = "IataCode"
                    cboIATA.ValueMember = "TRAVELAGENCYBRANCHID"
                    dsIata = Nothing
                    objDb = Nothing


                Else
                    MessageBox.Show("Imposible Traer listado de Destinos", "Listado Destinos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Destinos", "Listado Destinos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)

        End Function

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click
            If optBsp.Checked Then
                Call CreateBspReport()
            Else
                Call ShowBSPConsecutivo()
            End If
        End Sub

        Private Function ShowBSPConsecutivo()
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView
            Dim datFin As Date
            datFin = DateAdd(DateInterval.Day, 1, dtpTo.Value)

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Billing\rpt_ConsPorBoleto.rpt")

                If Me.chkAllIataCode.Checked = False Then
                    rptReport.SetParameterValue("IataCode", cboIATA.Text)
                Else
                    rptReport.SetParameterValue("IataCode", 0)
                End If

                Select Case cboreport.SelectedIndex
                    Case -1
                    Case 0  'Domestico
                        rptReport.SetParameterValue("SubproductTypeId", 1)
                        rptReport.SetParameterValue("SubProductTypeId1", 1)
                    Case 1 'Internacional
                        rptReport.SetParameterValue("SubproductTypeId", 7)
                        rptReport.SetParameterValue("SubProductTypeId1", 7)
                    Case 2 'Ambos
                        rptReport.SetParameterValue("SubproductTypeId", 1)
                        rptReport.SetParameterValue("SubProductTypeId1", 7)
                End Select

                rptReport.SetParameterValue("InitialDate", dtpFrom.Value.ToShortDateString)
                rptReport.SetParameterValue("EndDate", datFin.ToShortDateString)
                rptReport.SetParameterValue("EmisionDate", dtpPresentation.Value)

                objfrmReportView = New frmReportView
                objfrmReportView.MdiParent = Me.MdiParent
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Function
        '
        Private Sub CreateBspReport()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsIata As DataSet
            Dim dsReport As DataSet
            Dim DR As DataRow
            Dim Type As Integer
            Const REEM_ANUL_TABLE As Int16 = 0
            Const CHECKED_TABLE As Int16 = 1
            Const CONJUNTED_TABLE As Int16 = 2
            Const ISNATIONAL As Int16 = 1
            Const ISINTERNATIONAL As Int16 = 7
            Const ISREFUND As Int16 = 4
            Const ISANUL As Int16 = 3
            Dim enddate As Date

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName

            oParams = New Collection
            If cboIATA.SelectedValue = -1 Then
            Else
                objDb.SPName = "SP_CREATE_BSP_REPORT_BY_TAB"
                If Me.chkAllIataCode.Checked = False Then
                    AddParameter("@IataCode", cboIATA.Text, DbType.String)
                Else
                    AddParameter("@IataCode", "", DbType.String)
                End If
            End If
            enddate = DateAdd(DateInterval.Day, 1, dtpTo.Value)

            AddParameter("@INITIALDATE", dtpFrom.Value.ToShortDateString, DbType.DateTime)
            AddParameter("@ENDDATE", enddate.ToShortDateString, DbType.DateTime)
            Select Case cboreport.Text
                Case "Domestico"
                    Type = 1
                Case "Internacional"
                    Type = 2
                Case "Ambos"
                    Type = 3
            End Select
            AddParameter("@TKTTYPE", Type, DbType.Int64)
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            Try
                If objDb.ExecuteSP(oParams) Then
                    dsReport = objDb.Dataset

                    For Each DR In dsReport.Tables(REEM_ANUL_TABLE).Rows
                        If DR.Item("SubProductTypeID") = ISNATIONAL And
                                DR.Item("ProductStateId") = ISREFUND Then
                            intNatReemTKT = DR.Item("Number")
                        End If
                        If DR.Item("SubProductTypeID") = ISINTERNATIONAL And
                                          DR.Item("ProductStateId") = ISREFUND Then
                            intIntReemTKT = DR.Item("Number")
                        End If
                        If DR.Item("SubProductTypeID") = ISNATIONAL And
                                          DR.Item("ProductStateId") = ISANUL Then
                            intNatAnulTKT = DR.Item("Number")
                        End If
                        If DR.Item("SubProductTypeID") = ISINTERNATIONAL And
                                          DR.Item("ProductStateId") = ISANUL Then
                            intIntAnulTKT = DR.Item("Number")
                        End If
                    Next

                    For Each DR In dsReport.Tables(CHECKED_TABLE).Rows
                        If DR.Item("SubProductTypeID") = ISNATIONAL Then
                            intNatCheckedTKT = DR.Item("Checked")
                        End If
                        If DR.Item("SubProductTypeID") = ISINTERNATIONAL Then
                            intIntCheckedTKT = DR.Item("Checked")
                        End If
                    Next

                    For Each DR In dsReport.Tables(CONJUNTED_TABLE).Rows
                        If DR.Item("SubProductTypeID") = ISNATIONAL Then
                            intNatConjTKT = DR.Item("conjunted")
                        End If
                        If DR.Item("SubProductTypeID") = ISINTERNATIONAL Then
                            intIntConjTKT = DR.Item("conjunted")
                        End If
                    Next


                    ShowBSPReport()
                End If


            Catch ex As Exception
                MessageBox.Show("Imposible presentar Reporte", "Reporte BSP", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            End Try

        End Sub

        Private Function ShowBSPReport()
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField

            Dim datFin As Date
            datFin = DateAdd(DateInterval.Day, 1, dtpTo.Value)


            'application.LocalUserAppDataPath
            Try
                'MessageBox.Show(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Billing\rptBSPReport.rpt")
                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Billing\rptBSPReport.rpt")
                rptReport.SetParameterValue("NatAnul", intNatAnulTKT)
                rptReport.SetParameterValue("NatRefund", intNatReemTKT)
                rptReport.SetParameterValue("NatConj", intNatConjTKT)
                rptReport.SetParameterValue("NatChecked", intNatCheckedTKT)
                rptReport.SetParameterValue("IntAnul", intIntAnulTKT)
                rptReport.SetParameterValue("IntRefund", intIntReemTKT)
                rptReport.SetParameterValue("IntConj", intIntConjTKT)
                rptReport.SetParameterValue("IntChecked", intIntCheckedTKT)

                rptReport.SetParameterValue("InitialDate", dtpFrom.Value.ToShortDateString)
                rptReport.SetParameterValue("EndDate", datFin.ToShortDateString)

                rptReport.SetParameterValue("EmisionDate", dtpPresentation.Value)

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte" & ex.Message, "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = rptReport
            ' 'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
            ''objfrmReportView.crvReportView.RefreshReport()
            'objfrmReportView = Nothing

        End Function

        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
            Me.Close()
        End Sub

        Private Sub chkAllIataCode_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllIataCode.CheckedChanged
            If Me.chkAllIataCode.Checked = True Then
                Me.cboIATA.Enabled = False
            Else
                Me.cboIATA.Enabled = True
            End If
        End Sub
    End Class

End Namespace
