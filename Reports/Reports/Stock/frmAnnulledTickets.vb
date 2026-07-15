Imports System.IO
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Reports
    Public Class frmAnnulledTickets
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
        Friend WithEvents dtpTo As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFrom As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents cboIATA As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAnnulledTickets))
            Me.dtpTo = New System.Windows.Forms.DateTimePicker()
            Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cboIATA = New System.Windows.Forms.ComboBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.chkAll = New System.Windows.Forms.CheckBox()
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox1.SuspendLayout()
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
            'dtpTo
            '
            Me.dtpTo.CustomFormat = "dd/MM/yyyy"
            Me.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpTo.Location = New System.Drawing.Point(163, 67)
            Me.dtpTo.Name = "dtpTo"
            Me.dtpTo.Size = New System.Drawing.Size(136, 20)
            Me.dtpTo.TabIndex = 16
            '
            'dtpFrom
            '
            Me.dtpFrom.CustomFormat = "dd/MM/yyyy"
            Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFrom.Location = New System.Drawing.Point(11, 67)
            Me.dtpFrom.Name = "dtpFrom"
            Me.dtpFrom.Size = New System.Drawing.Size(136, 20)
            Me.dtpFrom.TabIndex = 15
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(8, 51)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(77, 13)
            Me.Label4.TabIndex = 14
            Me.Label4.Text = "Ventas Desde:"
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(160, 51)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(38, 13)
            Me.Label3.TabIndex = 13
            Me.Label3.Text = "Hasta:"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(8, 19)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(123, 13)
            Me.Label1.TabIndex = 12
            Me.Label1.Text = "Ventas del Codigo IATA:"
            '
            'cboIATA
            '
            Me.cboIATA.Enabled = False
            Me.cboIATA.Location = New System.Drawing.Point(137, 16)
            Me.cboIATA.Name = "cboIATA"
            Me.cboIATA.Size = New System.Drawing.Size(150, 21)
            Me.cboIATA.TabIndex = 11
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.chkAll)
            Me.GroupBox1.Controls.Add(Me.dtpTo)
            Me.GroupBox1.Controls.Add(Me.dtpFrom)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.cboIATA)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 57)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(368, 95)
            Me.GroupBox1.TabIndex = 17
            Me.GroupBox1.TabStop = False
            '
            'chkAll
            '
            Me.chkAll.Checked = True
            Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAll.Location = New System.Drawing.Point(293, 15)
            Me.chkAll.Name = "chkAll"
            Me.chkAll.Size = New System.Drawing.Size(61, 22)
            Me.chkAll.TabIndex = 17
            Me.chkAll.Text = "Todos"
            '
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(290, 159)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(75, 21)
            Me.cmdOK.TabIndex = 18
            Me.cmdOK.Text = "Aceptar"
            '
            'frmAnnulledTickets
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.cmdOK)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmAnnulledTickets"
            Me.Size = New System.Drawing.Size(374, 183)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.cmdOK, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Private oParams As Collection
#End Region




        Private Sub frmAnnulledTickets_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)

            Call LoadIataCodes()
        End Sub

        Private Sub LoadIataCodes()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsIata As DataSet

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_IATAS_FROM_AGENCY"
            oParams = New Collection
            AddParameter("@TRAVELAGENCY_ID", gintTravelAgencyID, DbType.Int64)

            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            Try
                If objDb.ExecuteSP(oParams) Then
                    dsIata = objDb.Dataset

                    cboIATA.DataSource = dsIata.Tables(0)
                    cboIATA.DisplayMember = "IataCode"
                    cboIATA.ValueMember = "TRAVELAGENCYBRANCHID"
                    dsIata = Nothing
                    objDb = Nothing
                Else
                    MessageBox.Show("Imposible Traer listado de Códigos Iata", "Listado Códigos Iata", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Códigos Iata", "Listado Códigos Iata", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)
        End Function

        Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged
            If Me.chkAll.Checked = False Then
                Me.cboIATA.Enabled = True
            Else
                Me.cboIATA.Enabled = False
            End If
        End Sub

        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
            Dim intTravelAgencyBranch As Integer
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                If Me.chkAll.Checked = True Then
                    intTravelAgencyBranch = 0
                Else
                    If Me.cboIATA.SelectedValue Is Nothing Then
                        MessageBox.Show("Falta Selecionar el Código Iata", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        intTravelAgencyBranch = Me.cboIATA.SelectedValue
                    End If
                End If

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptAnnulledTickets.rpt")
                rptReport.SetParameterValue("@intTravelAgencyBranch", intTravelAgencyBranch)
                rptReport.SetParameterValue("@dtInitialDate", Me.dtpFrom.Value)
                rptReport.SetParameterValue("@dtFinalDate", Me.dtpTo.Value)

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser

                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                objfrmReportView = New frmReportView
                '  objfrmReportView.MdiParent = Me.MdiParent
                objfrmReportView.Text = "Reporte de Tiquetes Anulados"
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub




        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 'Buscar
                Case 5 'Nuevo
                Case 6 'Editar
                Case 7 'Grabar
                Case 8 'Deshacer
                Case 9 ' Borrar
                Case 10 'Salir
                    Call gTlbActivateNavigation()
                    Call gTlbActivatedEdition()

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
    End Class
End Namespace

