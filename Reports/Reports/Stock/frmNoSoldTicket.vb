Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports System.IO

Namespace Reports
    Public Class frmNoSoldTicket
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
        Friend WithEvents cmdOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtIata As System.Windows.Forms.TextBox
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNoSoldTicket))
            Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtIata = New System.Windows.Forms.TextBox()
            Me.chkAll = New System.Windows.Forms.CheckBox()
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
            'cmdOk
            '
            Me.cmdOk.Location = New System.Drawing.Point(292, 152)
            Me.cmdOk.Name = "cmdOk"
            Me.cmdOk.Size = New System.Drawing.Size(75, 21)
            Me.cmdOk.TabIndex = 2
            Me.cmdOk.Text = "Aceptar"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(16, 22)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(347, 37)
            Me.Label1.TabIndex = 3
            Me.Label1.Text = "Listado de tiquetes en el stock que se encuentran  por facturar, organizados por " &
        "serie y numero"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 57)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(369, 67)
            Me.GroupBox1.TabIndex = 4
            Me.GroupBox1.TabStop = False
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(20, 129)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(25, 13)
            Me.Label2.TabIndex = 5
            Me.Label2.Text = "Iata"
            '
            'txtIata
            '
            Me.txtIata.Enabled = False
            Me.txtIata.Location = New System.Drawing.Point(51, 126)
            Me.txtIata.MaxLength = 10
            Me.txtIata.Name = "txtIata"
            Me.txtIata.Size = New System.Drawing.Size(100, 20)
            Me.txtIata.TabIndex = 6
            '
            'chkAll
            '
            Me.chkAll.Checked = True
            Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAll.Location = New System.Drawing.Point(263, 124)
            Me.chkAll.Name = "chkAll"
            Me.chkAll.Size = New System.Drawing.Size(104, 22)
            Me.chkAll.TabIndex = 7
            Me.chkAll.Text = "Todos"
            '
            'frmNoSoldTicket
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.chkAll)
            Me.Controls.Add(Me.txtIata)
            Me.Controls.Add(Me.Label2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdOk)
            Me.Name = "frmNoSoldTicket"
            Me.Size = New System.Drawing.Size(376, 176)
            Me.Controls.SetChildIndex(Me.cmdOk, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.Label2, 0)
            Me.Controls.SetChildIndex(Me.txtIata, 0)
            Me.Controls.SetChildIndex(Me.chkAll, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private objParameters As Collection

        Private Sub frmNoSoldTicket_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbDeActivateNavigation()
            Call gTlbDeActivatedEdition()
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        'Private Sub frmNoSoldTicket_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmNoSoldTicket_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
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




        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click
            Dim dsReport As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparameter As SqlClient.SqlParameter
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim objfrmReportView As frmReportView

            Try
                objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objParameters = New Collection

                objDatabase.SPName = "SP_SALTOS_DE_TKTS"

                If Me.chkAll.Checked = False Then
                    If Len(Me.txtIata.Text) = 0 Then
                        MessageBox.Show("Debe digitar un código IATA !", "Saltos de Tiquete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    Else
                        AddParameter("@strIataCode", DbType.String, Me.txtIata.Text, ParameterDirection.Input)
                    End If
                Else
                    AddParameter("@strIataCode", DbType.String, Me.txtIata.Text, ParameterDirection.Input)
                End If


                If objDatabase.ExecuteSP(objParameters) Then
                    dsReport = objDatabase.Dataset
                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument

                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\stock\rptSaltos.rpt")
                    rptReport.Refresh()

                    For Each MyTable In rptReport.Database.Tables
                        myLogin = MyTable.LogOnInfo
                        myLogin.ConnectionInfo.Password = gstrDBPassword
                        myLogin.ConnectionInfo.UserID = gstrDBUser

                        MyTable.ApplyLogOnInfo(myLogin)
                    Next

                    objfrmReportView = New frmReportView
                    objfrmReportView.Source = rptReport
                    'objfrmReportView.MdiParent = Me.MdiParent
                    objfrmReportView.Text = "Informe Saltos de Tiquetes"
                    objfrmReportView.Show()
                    objfrmReportView = Nothing
                Else
                    MessageBox.Show(objDatabase.ErrorNumber.ToString & " " & objDatabase.ErrorDescription, "Reporte Saltos de Tiquetes!!", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Informes", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Try
        End Sub

        Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged
            If Me.chkAll.Checked = True Then
                Me.txtIata.Text = ""
                Me.txtIata.Enabled = False
            Else
                Me.txtIata.Text = ""
                Me.txtIata.Enabled = True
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
    End Class
End Namespace

