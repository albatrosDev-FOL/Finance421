Imports System.IO
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Treasury_IO
    Public Class frmAuxiliarBanksBook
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblTO As System.Windows.Forms.Label
        Friend WithEvents lblfrom As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAuxiliarBanksBook))
            Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.lblTO = New IntegraMenuUserC.uscLabel()
            Me.lblfrom = New IntegraMenuUserC.uscLabel()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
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
            Me.cmdOk.Location = New System.Drawing.Point(284, 107)
            Me.cmdOk.Name = "cmdOk"
            Me.cmdOk.Size = New System.Drawing.Size(79, 27)
            Me.cmdOk.TabIndex = 0
            Me.cmdOk.Text = "Aceptar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.lblTO)
            Me.GroupBox1.Controls.Add(Me.lblfrom)
            Me.GroupBox1.Controls.Add(Me.dtpInitialDate)
            Me.GroupBox1.Controls.Add(Me.dtpFinalDate)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 57)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(366, 44)
            Me.GroupBox1.TabIndex = 1
            Me.GroupBox1.TabStop = False
            '
            'lblTO
            '
            Me.lblTO.AutoSize = True
            Me.lblTO.Location = New System.Drawing.Point(197, 22)
            Me.lblTO.Name = "lblTO"
            Me.lblTO.Size = New System.Drawing.Size(38, 13)
            Me.lblTO.TabIndex = 5
            Me.lblTO.Text = "Hasta:"
            '
            'lblfrom
            '
            Me.lblfrom.AutoSize = True
            Me.lblfrom.Location = New System.Drawing.Point(13, 22)
            Me.lblfrom.Name = "lblfrom"
            Me.lblfrom.Size = New System.Drawing.Size(41, 13)
            Me.lblfrom.TabIndex = 4
            Me.lblfrom.Text = "Desde:"
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(68, 16)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(112, 20)
            Me.dtpInitialDate.TabIndex = 3
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(241, 16)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(112, 20)
            Me.dtpFinalDate.TabIndex = 2
            '
            'frmAuxiliarBanksBook
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdOk)
            Me.Name = "frmAuxiliarBanksBook"
            Me.Size = New System.Drawing.Size(374, 140)
            Me.Controls.SetChildIndex(Me.cmdOk, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "TOOLBAR"
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    'Call gFirstitem(Me.grdGrilla)
                    'Call EditItem()
                Case 1 'Anterior
                    'Call gPrevItem(Me.grdGrilla)
                    'Call EditItem()
                Case 2 'Siguiente
                    'Call gNextItem(Me.grdGrilla, mintRowCount)
                    'Call EditItem()
                Case 3 'Ultimo
                    'Call gLastItem(Me.grdGrilla, mintRowCount)
                    'Call EditItem()
                Case 4 'Buscar 
                    'Call Search()
                Case 5 'Nuevo
                    ''gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    ''Call NewItem()
                Case 6 'Editar
                    'Call EditItem()
                    'Me.tabListDetail.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    'Call SaveItem()
                Case 8 'Deshacer
                    'Me.tabListDetail.SelectedTab = Me.tabList
                    ' mblnValidate = False
                Case 9 'Delete
                    ' Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
#End Region

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click
            Call PrintReport()
        End Sub




        Private Sub PrintReport()
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim oStringBuilder As New System.Text.StringBuilder
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\rptAuxiliarBanksBook.rpt")

                rptReport.SetParameterValue("InitialDate", dtpInitialDate.Value)
                rptReport.SetParameterValue("FinalDate", dtpFinalDate.Value)
                rptReport.SetParameterValue("AgencyBranchId", gintTravelAgencyBranchID)

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            For Each MyTable In rptReport.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            'objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = rptReport
            'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
        End Sub

        Private Sub frmAuxiliarBanksBook_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        'Private Sub frmAuxiliarBanksBook_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmAuxiliarBanksBook_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub
    End Class
End Namespace

