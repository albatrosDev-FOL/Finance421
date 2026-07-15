Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmInactiveCustomer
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
        Friend WithEvents grbPeriodo As System.Windows.Forms.GroupBox
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents dtInactivedate As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents dtpFirstDate As System.Windows.Forms.DateTimePicker
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmInactiveCustomer))
        Me.grbPeriodo = New System.Windows.Forms.GroupBox()
        Me.dtpFirstDate = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.dtInactivedate = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbPeriodo.SuspendLayout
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
        'grbPeriodo
        '
        Me.grbPeriodo.Controls.Add(Me.dtpFirstDate)
        Me.grbPeriodo.Controls.Add(Me.Label2)
        Me.grbPeriodo.Controls.Add(Me.dtInactivedate)
        Me.grbPeriodo.Controls.Add(Me.Label1)
        Me.grbPeriodo.Location = New System.Drawing.Point(4, 56)
        Me.grbPeriodo.Name = "grbPeriodo"
        Me.grbPeriodo.Size = New System.Drawing.Size(375, 81)
        Me.grbPeriodo.TabIndex = 0
        Me.grbPeriodo.TabStop = false
        Me.grbPeriodo.Text = "Periodo"
        '
        'dtpFirstDate
        '
        Me.dtpFirstDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFirstDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFirstDate.Location = New System.Drawing.Point(180, 24)
        Me.dtpFirstDate.Name = "dtpFirstDate"
        Me.dtpFirstDate.Size = New System.Drawing.Size(105, 20)
        Me.dtpFirstDate.TabIndex = 3
        Me.dtpFirstDate.Value = New Date(2007, 4, 24, 0, 0, 0, 0)
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(6, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(115, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Compras Posteriores a:"
        '
        'dtInactivedate
        '
        Me.dtInactivedate.CustomFormat = "dd/MM/yyyy"
        Me.dtInactivedate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtInactivedate.Location = New System.Drawing.Point(180, 50)
        Me.dtInactivedate.Name = "dtInactivedate"
        Me.dtInactivedate.Size = New System.Drawing.Size(105, 20)
        Me.dtInactivedate.TabIndex = 1
        Me.dtInactivedate.Value = New Date(2007, 4, 24, 0, 0, 0, 0)
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(6, 56)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(82, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Inactivo Desde:"
        '
        'cmdOK
        '
        Me.cmdOK.Location = New System.Drawing.Point(295, 143)
        Me.cmdOK.Name = "cmdOK"
        Me.cmdOK.Size = New System.Drawing.Size(75, 21)
        Me.cmdOK.TabIndex = 7
        Me.cmdOK.Text = "Aceptar"
        '
        'frmInactiveCustomer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.cmdOK)
        Me.Controls.Add(Me.grbPeriodo)
        Me.Name = "frmInactiveCustomer"
        Me.Size = New System.Drawing.Size(382, 167)
        Me.Controls.SetChildIndex(Me.grbPeriodo, 0)
        Me.Controls.SetChildIndex(Me.cmdOK, 0)
        Me.grbPeriodo.ResumeLayout(false)
        Me.grbPeriodo.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmInactiveCustomer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

            Me.dtInactivedate.Value = Now
            Me.dtpFirstDate.Value = Now
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        'Private Sub frmDestiny_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmDestiny_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub




        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim objfrmReportView As frmReportView

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Customer\rptInactiveCustomers.rpt")
                rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                rptReport.Refresh()

                rptReport.SetParameterValue("@TravelAgency", gstrtravelAgencyName)
                rptReport.SetParameterValue("@InactiveDate", Format(Me.dtInactivedate.Value, "yyyyMMdd"))
                rptReport.SetParameterValue("@FirstDate", Format(Me.dtpFirstDate.Value, "yyyyMMdd"))
                rptReport.SetParameterValue("@Agency", gstrtravelAgencyName)


                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport

                objfrmReportView.Show()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Class
End Namespace

