Imports System.IO
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Treasury_IO
    Public Class frmBanksBalance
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
        Friend WithEvents btnPrint As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBanksBalance))
            Me.btnPrint = New IntegraMenuUserC.uscIntegraBoton(True)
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
            'btnPrint
            '
            Me.btnPrint.Location = New System.Drawing.Point(278, 81)
            Me.btnPrint.Name = "btnPrint"
            Me.btnPrint.Size = New System.Drawing.Size(79, 31)
            Me.btnPrint.TabIndex = 0
            Me.btnPrint.Text = "Imprimir "
            '
            'frmBanksBalance
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.btnPrint)
            Me.Name = "frmBanksBalance"
            Me.Size = New System.Drawing.Size(369, 121)
            Me.Controls.SetChildIndex(Me.btnPrint, 0)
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

        Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
            Call PrintReport()
        End Sub

        Private Function PrintReport()
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim oStringBuilder As New System.Text.StringBuilder
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\rptBanksBalance.rpt")

                rptReport.SetParameterValue("AgencyBranchID", gintTravelAgencyBranchID)

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte" & ex.ToString, "Libro de Bancos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            For Each MyTable In rptReport.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.Tittle = Me.Tittle
            objfrmReportView.Source = rptReport
            'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
        End Function

        Private Sub frmBanksBalance_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

        'Private Sub frmBanksBalance_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmBanksBalance_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub
    End Class
End Namespace

