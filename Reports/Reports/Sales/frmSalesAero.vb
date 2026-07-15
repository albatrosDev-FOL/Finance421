Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmSalesAero
        ' Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF

        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private frmPrim As frmMain
        Private mintThirdID As Integer
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private LocalCoin() As Boolean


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
        Friend WithEvents cmdFindThird As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtThirdParty As System.Windows.Forms.TextBox
        Friend WithEvents Label11 As System.Windows.Forms.Label
        Friend WithEvents lblThird As System.Windows.Forms.Label
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cboCoin As System.Windows.Forms.ComboBox
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesAero))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox
            Me.Label1 = New System.Windows.Forms.Label
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.lblThird = New System.Windows.Forms.Label
            Me.cmdFindThird = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtThirdParty = New System.Windows.Forms.TextBox
            Me.Label11 = New System.Windows.Forms.Label
            Me.cboCoin = New System.Windows.Forms.ComboBox
            Me.GroupBox2 = New System.Windows.Forms.GroupBox
            Me.chkAll = New System.Windows.Forms.CheckBox
            Me.grbPeriod = New System.Windows.Forms.GroupBox
            Me.lblInitial = New System.Windows.Forms.Label
            Me.lblFinal = New System.Windows.Forms.Label
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.grbPeriod.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(Resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(19, 47)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 18)
            Me.Label1.TabIndex = 26
            Me.Label1.Text = "Moneda"
            '
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(276, 202)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(80, 23)
            Me.cmdAccept.TabIndex = 9
            Me.cmdAccept.Text = "Aceptar"
            '
            'lblThird
            '
            Me.lblThird.AutoSize = True
            Me.lblThird.Location = New System.Drawing.Point(24, 41)
            Me.lblThird.Name = "lblThird"
            Me.lblThird.Size = New System.Drawing.Size(0, 13)
            Me.lblThird.TabIndex = 24
            '
            'cmdFindThird
            '
            Me.cmdFindThird.Enabled = False
            Me.cmdFindThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird.Location = New System.Drawing.Point(249, 19)
            Me.cmdFindThird.Name = "cmdFindThird"
            Me.cmdFindThird.Size = New System.Drawing.Size(21, 20)
            Me.cmdFindThird.TabIndex = 2
            Me.cmdFindThird.Text = "..."
            '
            'txtThirdParty
            '
            Me.txtThirdParty.Enabled = False
            Me.txtThirdParty.Location = New System.Drawing.Point(73, 19)
            Me.txtThirdParty.Name = "txtThirdParty"
            Me.txtThirdParty.Size = New System.Drawing.Size(170, 20)
            Me.txtThirdParty.TabIndex = 1
            '
            'Label11
            '
            Me.Label11.Location = New System.Drawing.Point(19, 22)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(40, 17)
            Me.Label11.TabIndex = 21
            Me.Label11.Text = "Cliente"
            '
            'cboCoin
            '
            Me.cboCoin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCoin.Location = New System.Drawing.Point(73, 44)
            Me.cboCoin.Name = "cboCoin"
            Me.cboCoin.Size = New System.Drawing.Size(64, 21)
            Me.cboCoin.TabIndex = 8
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.chkAll)
            Me.GroupBox2.Controls.Add(Me.Label11)
            Me.GroupBox2.Controls.Add(Me.txtThirdParty)
            Me.GroupBox2.Controls.Add(Me.lblThird)
            Me.GroupBox2.Controls.Add(Me.cmdFindThird)
            Me.GroupBox2.Location = New System.Drawing.Point(1, 53)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(363, 61)
            Me.GroupBox2.TabIndex = 27
            Me.GroupBox2.TabStop = False
            '
            'chkAll
            '
            Me.chkAll.Checked = True
            Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAll.Location = New System.Drawing.Point(288, 20)
            Me.chkAll.Name = "chkAll"
            Me.chkAll.Size = New System.Drawing.Size(64, 19)
            Me.chkAll.TabIndex = 0
            Me.chkAll.Text = "Todos"
            '
            'grbPeriod
            '
            Me.grbPeriod.Controls.Add(Me.cboCoin)
            Me.grbPeriod.Controls.Add(Me.Label1)
            Me.grbPeriod.Controls.Add(Me.lblInitial)
            Me.grbPeriod.Controls.Add(Me.lblFinal)
            Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
            Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
            Me.grbPeriod.Location = New System.Drawing.Point(1, 117)
            Me.grbPeriod.Name = "grbPeriod"
            Me.grbPeriod.Size = New System.Drawing.Size(363, 76)
            Me.grbPeriod.TabIndex = 25
            Me.grbPeriod.TabStop = False
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(19, 20)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(40, 18)
            Me.lblInitial.TabIndex = 4
            Me.lblInitial.Text = "Desde"
            '
            'lblFinal
            '
            Me.lblFinal.Location = New System.Drawing.Point(184, 20)
            Me.lblFinal.Name = "lblFinal"
            Me.lblFinal.Size = New System.Drawing.Size(40, 18)
            Me.lblFinal.TabIndex = 3
            Me.lblFinal.Text = "Hasta"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(230, 18)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(108, 20)
            Me.dtpFinalDate.TabIndex = 4
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(73, 18)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpInitialDate.TabIndex = 3
            '
            'frmSalesAero
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(366, 229)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.grbPeriod)
            Me.Controls.Add(Me.cmdAccept)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmSalesAero"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Ventas de clientes por aerolínea"
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.grbPeriod, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.grbPeriod.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region


        Private Sub frmSalesAero_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            LoadCoins()

        End Sub


        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click

            Dim dsNational As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_SalesAero"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            If Me.chkAll.Checked Then

                mintThirdID = 0

            End If

            AddParameter("@intCliente", DbType.Int32, mintThirdID, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@strMoneda", DbType.String, Me.cboCoin.Text, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsNational = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table


                rptReport.Load( _
                    Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptSalesAero.rpt")

                'rptReport.SetParameterValue("ReportNo", Me.txtReporte.Text)
                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsNational.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                objfrmReportView.MdiParent = frmPrim
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
                objfrmReportView = Nothing

            Else

                MsgBox("Error al generar el reporte " + objDatabase.ErrorNumber.ToString + _
                       objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

        End Sub



        Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged

            If Me.chkAll.Checked Then

                Me.txtThirdParty.Enabled = False
                Me.cmdFindThird.Enabled = False

            Else

                Me.txtThirdParty.Enabled = True
                Me.cmdFindThird.Enabled = True
                Me.txtThirdParty.Focus()

            End If

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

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
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True

                    Me.Close()

            End Select

        End Sub

        Private Sub txtThirdParty_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtThirdParty.Leave

            Dim dsclient As DataSet
            mobjThridParty = New ThirdParties.clsThirdParties
            mobjThridParty.UdlFileName = gstrBackOfficeUDLName
            mobjThridParty.DocumentNumber = Me.txtThirdParty.Text
            mobjThridParty.FirstName = "%"
            mobjThridParty.LastName = "%"
            mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID

            dsclient = mobjThridParty.List()

            If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindThird_Click(oo, ii)

            Else

                Me.lblThird.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))
                mintThirdID = dsclient.Tables(0).Rows(0).Item("ID")

            End If

            dsclient = Nothing
            mobjThridParty = Nothing

        End Sub

        Private Sub cmdFindThird_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindThird.Click

            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc
            objfrmSearchT.objThirdParty = mobjThridParty
            objfrmSearchT.ThirdPartyTypeID = 0
            objfrmSearchT.ShowDialog()

            If mobjThridParty.DocumentNumber <> Nothing Then

                Me.txtThirdParty.Text = mobjThridParty.DocumentNumber
                Me.lblThird.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)
                mintThirdID = mobjThridParty.ID

            Else

                MsgBox("Debe seleccionar un tercero")
                Me.txtThirdParty.Focus()

            End If

            mobjThridParty = Nothing
            objfrmSearchT = Nothing

        End Sub

        Private Sub LoadCoins()

            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim drCoin As SqlClient.SqlDataReader
            Dim i As Integer

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Coins"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            Try
                If objDb.ExecuteSP() Then
                    drCoin = objDb.SqlDataReader
                    Do While drCoin.Read
                        cboCoin.Items.Add(drCoin("IATACODE"))
                        ReDim Preserve LocalCoin(i)
                        LocalCoin(i) = drCoin("islocal")
                        i += 1
                    Loop
                    objDb = Nothing

                    '        cboCoin.SelectedIndex = 0
                    For i = 0 To LocalCoin.GetUpperBound(0)
                        If LocalCoin(i) = True Then
                            cboCoin.SelectedIndex = i
                        End If
                    Next

                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub

    End Class

End Namespace
