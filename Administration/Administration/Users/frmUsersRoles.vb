Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Administration
    Public Class frmUsersRoles
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)



        Private frmPrim As frmMain
        Private CodeUser As Integer
        Private objParameters As Collection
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
        Friend WithEvents grpBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents rdbtnOneUser As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnAllUser As System.Windows.Forms.RadioButton
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblUser As System.Windows.Forms.Label
        Friend WithEvents cboUser As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUsersRoles))
            Me.grpBox2 = New System.Windows.Forms.GroupBox()
            Me.cboUser = New System.Windows.Forms.ComboBox()
            Me.rdbtnOneUser = New System.Windows.Forms.RadioButton()
            Me.rdbtnAllUser = New System.Windows.Forms.RadioButton()
            Me.lblUser = New IntegraMenuUserC.uscLabel()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grpBox2.SuspendLayout()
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
            'grpBox2
            '
            Me.grpBox2.Controls.Add(Me.cboUser)
            Me.grpBox2.Controls.Add(Me.rdbtnOneUser)
            Me.grpBox2.Controls.Add(Me.rdbtnAllUser)
            Me.grpBox2.Controls.Add(Me.lblUser)
            Me.grpBox2.Location = New System.Drawing.Point(3, 57)
            Me.grpBox2.Name = "grpBox2"
            Me.grpBox2.Size = New System.Drawing.Size(448, 82)
            Me.grpBox2.TabIndex = 7
            Me.grpBox2.TabStop = False
            Me.grpBox2.Text = "Selección Usuario"
            '
            'cboUser
            '
            Me.cboUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboUser.Location = New System.Drawing.Point(70, 53)
            Me.cboUser.Name = "cboUser"
            Me.cboUser.Size = New System.Drawing.Size(370, 21)
            Me.cboUser.TabIndex = 13
            Me.cboUser.Visible = False
            '
            'rdbtnOneUser
            '
            Me.rdbtnOneUser.Location = New System.Drawing.Point(184, 22)
            Me.rdbtnOneUser.Name = "rdbtnOneUser"
            Me.rdbtnOneUser.Size = New System.Drawing.Size(256, 15)
            Me.rdbtnOneUser.TabIndex = 5
            Me.rdbtnOneUser.Text = "Un usuario"
            '
            'rdbtnAllUser
            '
            Me.rdbtnAllUser.Checked = True
            Me.rdbtnAllUser.Location = New System.Drawing.Point(19, 22)
            Me.rdbtnAllUser.Name = "rdbtnAllUser"
            Me.rdbtnAllUser.Size = New System.Drawing.Size(139, 15)
            Me.rdbtnAllUser.TabIndex = 4
            Me.rdbtnAllUser.TabStop = True
            Me.rdbtnAllUser.Text = "Todos los Usuarios"
            '
            'lblUser
            '
            Me.lblUser.Location = New System.Drawing.Point(16, 56)
            Me.lblUser.Name = "lblUser"
            Me.lblUser.Size = New System.Drawing.Size(48, 15)
            Me.lblUser.TabIndex = 12
            Me.lblUser.Text = "Usuario :"
            Me.lblUser.Visible = False
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(363, 145)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(88, 21)
            Me.btnAceptar.TabIndex = 24
            Me.btnAceptar.Text = "Aceptar"
            '
            'frmUsersRoles
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.grpBox2)
            Me.Name = "frmUsersRoles"
            Me.Size = New System.Drawing.Size(454, 169)
            Me.Controls.SetChildIndex(Me.grpBox2, 0)
            Me.Controls.SetChildIndex(Me.btnAceptar, 0)
            Me.grpBox2.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region




        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
            If rdbtnAllUser.Checked = True Then
                CodeUser = 0
            Else
                CodeUser = cboUser.SelectedValue
            End If
            PrintReport()
        End Sub
        Private Sub LoadUsers()



            Dim objUser As Users.clsUsers
            Dim dsListUsers As DataSet

            Try
                objUser = New Users.clsUsers

                With objUser
                    .UdlFileName = gstrAutheticationUDLName
                    .RoleID = 0
                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    dsListUsers = .List
                End With

                cboUser.DataSource = dsListUsers.Tables(0)
                cboUser.ValueMember = "CodeUser"
                cboUser.DisplayMember = "Login"


            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objUser = Nothing
            End Try
        End Sub

        Private Sub rdbtnAllUser_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnAllUser.CheckedChanged
            If rdbtnAllUser.Checked = True Then
                rdbtnOneUser.Checked = False
                lblUser.Visible = False
                cboUser.Visible = False
            Else
                rdbtnOneUser.Checked = True
                lblUser.Visible = True
                cboUser.Visible = True
            End If
        End Sub

        Private Sub rdbtnOneUser_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnOneUser.CheckedChanged
            If rdbtnOneUser.Checked = True Then
                rdbtnAllUser.Checked = False
                If (cboUser.Items.Count = 0) Then
                    Call LoadUsers()
                End If
                lblUser.Visible = True
                cboUser.Visible = True
            End If
        End Sub
        Private Sub PrintReport()

            Dim dsUsers As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrAutheticationUDLName
            objDatabase.SPName = "sp_UsersRolesReport"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection



            AddParameter("@CodeUser", DbType.Int32, CodeUser, ParameterDirection.Input)
            If objDatabase.ExecuteSP(objParameters) Then

                dsUsers = objDatabase.Dataset


                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrentUser As CrystalDecisions.CrystalReports.Engine.Table
                Dim tbCurrentAgency As CrystalDecisions.CrystalReports.Engine.Table
                Dim tbCurrentRol As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(
                    Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptUserRoles.rpt")

                tbCurrentUser = rptReport.Database.Tables(0)
                tbCurrentUser.SetDataSource(dsUsers.Tables(0))

                tbCurrentAgency = rptReport.Database.Tables(1)
                tbCurrentAgency.SetDataSource(dsUsers.Tables(1))

                tbCurrentRol = rptReport.Database.Tables(2)
                tbCurrentRol.SetDataSource(dsUsers.Tables(2))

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
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub


    End Class
End Namespace

