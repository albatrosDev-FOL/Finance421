Imports System.IO
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace PortafolioManagement
    Public Class frmEstadodeCuentaFull
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Dim IdCustomer As Integer
        Dim FechaCorte As Date
        Dim Comentario As String
        Dim oparams As Collection
        Private dsFormts As DataSet
        Public Report As String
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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents dtpCorte As System.Windows.Forms.DateTimePicker
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents btnFind As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents rdbtnAllCustomer As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnOneCustomer As System.Windows.Forms.RadioButton
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents btnConfirma As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNameCustomer As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEstadodeCuentaFull))
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.dtpCorte = New System.Windows.Forms.DateTimePicker()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.lblNameCustomer = New IntegraMenuUserC.uscLabel()
            Me.btnFind = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.rdbtnAllCustomer = New System.Windows.Forms.RadioButton()
            Me.rdbtnOneCustomer = New System.Windows.Forms.RadioButton()
            Me.btnConfirma = New IntegraMenuUserC.uscIntegraBoton(True)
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
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(14, 24)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(88, 22)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Fecha de Corte :"
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(13, 48)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(120, 15)
            Me.Label3.TabIndex = 5
            Me.Label3.Text = "Desea Estados para :"
            '
            'dtpCorte
            '
            Me.dtpCorte.CustomFormat = "dd/MM/yyyy"
            Me.dtpCorte.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpCorte.Location = New System.Drawing.Point(108, 18)
            Me.dtpCorte.Name = "dtpCorte"
            Me.dtpCorte.Size = New System.Drawing.Size(152, 20)
            Me.dtpCorte.TabIndex = 1
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.lblNameCustomer)
            Me.GroupBox1.Controls.Add(Me.btnFind)
            Me.GroupBox1.Controls.Add(Me.txtCustomer)
            Me.GroupBox1.Controls.Add(Me.lblCustomer)
            Me.GroupBox1.Controls.Add(Me.rdbtnAllCustomer)
            Me.GroupBox1.Controls.Add(Me.rdbtnOneCustomer)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.dtpCorte)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 56)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(465, 106)
            Me.GroupBox1.TabIndex = 4
            Me.GroupBox1.TabStop = False
            '
            'lblNameCustomer
            '
            Me.lblNameCustomer.Location = New System.Drawing.Point(214, 70)
            Me.lblNameCustomer.Name = "lblNameCustomer"
            Me.lblNameCustomer.Size = New System.Drawing.Size(245, 21)
            Me.lblNameCustomer.TabIndex = 15
            Me.lblNameCustomer.Visible = False
            '
            'btnFind
            '
            Me.btnFind.Location = New System.Drawing.Point(186, 72)
            Me.btnFind.Name = "btnFind"
            Me.btnFind.Size = New System.Drawing.Size(22, 19)
            Me.btnFind.TabIndex = 14
            Me.btnFind.Text = "..."
            Me.btnFind.Visible = False
            '
            'txtCustomer
            '
            Me.txtCustomer.Location = New System.Drawing.Point(68, 72)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(112, 20)
            Me.txtCustomer.TabIndex = 13
            Me.txtCustomer.Visible = False
            '
            'lblCustomer
            '
            Me.lblCustomer.Location = New System.Drawing.Point(14, 75)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(48, 15)
            Me.lblCustomer.TabIndex = 12
            Me.lblCustomer.Text = "Cliente :"
            Me.lblCustomer.Visible = False
            '
            'rdbtnAllCustomer
            '
            Me.rdbtnAllCustomer.Checked = True
            Me.rdbtnAllCustomer.Location = New System.Drawing.Point(142, 48)
            Me.rdbtnAllCustomer.Name = "rdbtnAllCustomer"
            Me.rdbtnAllCustomer.Size = New System.Drawing.Size(133, 15)
            Me.rdbtnAllCustomer.TabIndex = 0
            Me.rdbtnAllCustomer.TabStop = True
            Me.rdbtnAllCustomer.Text = "Todos los Clientes"
            '
            'rdbtnOneCustomer
            '
            Me.rdbtnOneCustomer.Location = New System.Drawing.Point(286, 48)
            Me.rdbtnOneCustomer.Name = "rdbtnOneCustomer"
            Me.rdbtnOneCustomer.Size = New System.Drawing.Size(128, 15)
            Me.rdbtnOneCustomer.TabIndex = 1
            Me.rdbtnOneCustomer.Text = "Un cliente"
            '
            'btnConfirma
            '
            Me.btnConfirma.Location = New System.Drawing.Point(405, 171)
            Me.btnConfirma.Name = "btnConfirma"
            Me.btnConfirma.Size = New System.Drawing.Size(64, 21)
            Me.btnConfirma.TabIndex = 20
            Me.btnConfirma.Text = "Aceptar"
            '
            'frmEstadodeCuentaFull
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.btnConfirma)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmEstadodeCuentaFull"
            Me.Size = New System.Drawing.Size(472, 197)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.btnConfirma, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region



        Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
            Dim objCustomer As New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 1
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                lblCustomer.Tag = objCustomer.ThirdParty.ID
                txtCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                lblNameCustomer.Text = IIf(objCustomer.TipoDocumento <> 4, Trim(objCustomer.ThirdParty.FirstName) + " " + Trim(objCustomer.ThirdParty.LastName), Trim(objCustomer.ThirdParty.FirstName))
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub rdbtnOneCustomer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnOneCustomer.CheckedChanged
            If rdbtnOneCustomer.Checked Then
                lblCustomer.Visible = True
                txtCustomer.Visible = True
                btnFind.Visible = True
                lblNameCustomer.Visible = True
            Else
                lblCustomer.Visible = False
                txtCustomer.Visible = False
                btnFind.Visible = False
                lblNameCustomer.Visible = False
            End If
        End Sub

        Private Sub btnConfirma_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirma.Click

            Report = "EstadodeCuentaFull.rpt"
            If rdbtnAllCustomer.Checked = True Then
                IdCustomer = 0
            Else
                IdCustomer = lblCustomer.Tag
            End If
            FechaCorte = dtpCorte.Value
            'Comentario = txtLeyenda.Text
            PrintEstadodeCuenta(IdCustomer, FechaCorte, Comentario, Report)
        End Sub

        Private Function PrintEstadodeCuenta(ByVal IdCustomer As Integer, ByVal FechaCorte As Date, ByVal Comentario As String, ByVal Report As String)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            'application.LocalUserAppDataPath

            Try
                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Cartera\" & Report)
                rptReport.SetParameterValue("IdCustomer", IdCustomer)
                rptReport.SetParameterValue("FechaCorte", FechaCorte)
                'rptReport.SetParameterValue("Comentario", Comentario)
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            'objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = rptReport
            'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
            ''objfrmReportView.crvReportView.RefreshReport()
            'objfrmReportView = Nothing

        End Function

        Private Sub frmEstadodeCuenta_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
            'Obtain the default format report
            'Dim odb As DB_Component_V2.DataBaseCompV2.clsDbOperation
            'Const REPORTFORMAT As Integer = 5
            'odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            'odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            'oparams = New Collection
            'AddParameter("@travelagencybranchId", gintTravelAgencyBranchID, DbType.Int64)

            'odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            'odb.SPName = "sp_ListStatusFormats"
            'If odb.ExecuteSP(oparams) Then
            '    dsFormts = odb.Dataset
            '    cboStateFormat.DisplayMember = "FormatName"
            '    cboStateFormat.ValueMember = "ReportName"
            '    cboStateFormat.DataSource = dsFormts.Tables(0)
            'End If
        End Sub
        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oparams.Add(oParam)
        End Function
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex

                Case 0 'Primero

                Case 1 'Anterior

                Case 2 'Siguiente

                Case 3 'Ultimo

                Case 4 ' Buscar

                Case 5 'Nuevo

                Case 6 'Editar

                Case 7 'Grabar

                Case 8 'Deshacer

                Case 9 'Borrar

                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()


            End Select
        End Sub

        Private Sub txtCustomer_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustomer.TextChanged

        End Sub

        Private Sub txtCustomer_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomer.Leave
            Dim objCustomer As Customer.clsCustomer
            objCustomer = New Customer.clsCustomer
            If Len(txtCustomer.Text) > 2 Then
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = txtCustomer.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()

                        lblCustomer.Tag = objCustomer.ThirdParty.ID
                        txtCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                        lblNameCustomer.Text = IIf(objCustomer.TipoDocumento <> 4, Trim(objCustomer.ThirdParty.FirstName) + " " + Trim(objCustomer.ThirdParty.LastName), Trim(objCustomer.ThirdParty.FirstName))
                    End With
                Catch ex As Exception
                    MessageBox.Show("Cliente no encontrado", "Reporte Estado de Cuenta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If
        End Sub

        Private Sub rdbtnAllCustomer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnAllCustomer.CheckedChanged

        End Sub

        Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

        End Sub
    End Class
End Namespace

