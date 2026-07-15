Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmAccountMovement
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

#Region " Código generado por el Diseñador de Windows Forms "

        Public Sub New()
            MyBase.New()

            'El Diseñador de Windows Forms requiere esta llamada.
            InitializeComponent()

            'Agregar cualquier inicialización después de la llamada a InitializeComponent()

        End Sub

        'Form reemplaza a Dispose para limpiar la lista de componentes.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Requerido por el Diseñador de Windows Forms
        Private components As System.ComponentModel.IContainer

        'NOTA: el Diseñador de Windows Forms requiere el siguiente procedimiento
        'Puede modificarse utilizando el Diseñador de Windows Forms. 
        'No lo modifique con el editor de código.
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents fraFromDate As System.Windows.Forms.GroupBox
        Friend WithEvents dtEvenDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtFromDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblEvenDate As System.Windows.Forms.Label
        Friend WithEvents lblFromDate As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAccountMovement))
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.fraFromDate = New System.Windows.Forms.GroupBox()
            Me.dtEvenDate = New System.Windows.Forms.DateTimePicker()
            Me.dtFromDate = New System.Windows.Forms.DateTimePicker()
            Me.lblEvenDate = New IntegraMenuUserC.uscLabel()
            Me.lblFromDate = New IntegraMenuUserC.uscLabel()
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
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(291, 140)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(75, 21)
            Me.cmdOK.TabIndex = 11
            Me.cmdOK.Text = "Aceptar"
            '
            'fraFromDate
            '
            Me.fraFromDate.Controls.Add(Me.dtEvenDate)
            Me.fraFromDate.Controls.Add(Me.dtFromDate)
            Me.fraFromDate.Controls.Add(Me.lblEvenDate)
            Me.fraFromDate.Controls.Add(Me.lblFromDate)
            Me.fraFromDate.Location = New System.Drawing.Point(3, 58)
            Me.fraFromDate.Name = "fraFromDate"
            Me.fraFromDate.Size = New System.Drawing.Size(363, 76)
            Me.fraFromDate.TabIndex = 10
            Me.fraFromDate.TabStop = False
            Me.fraFromDate.Text = "Periodo"
            '
            'dtEvenDate
            '
            Me.dtEvenDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtEvenDate.Location = New System.Drawing.Point(71, 46)
            Me.dtEvenDate.Name = "dtEvenDate"
            Me.dtEvenDate.Size = New System.Drawing.Size(170, 20)
            Me.dtEvenDate.TabIndex = 3
            Me.dtEvenDate.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
            '
            'dtFromDate
            '
            Me.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtFromDate.Location = New System.Drawing.Point(71, 20)
            Me.dtFromDate.Name = "dtFromDate"
            Me.dtFromDate.Size = New System.Drawing.Size(170, 20)
            Me.dtFromDate.TabIndex = 2
            Me.dtFromDate.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
            '
            'lblEvenDate
            '
            Me.lblEvenDate.AutoSize = True
            Me.lblEvenDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblEvenDate.Location = New System.Drawing.Point(27, 52)
            Me.lblEvenDate.Name = "lblEvenDate"
            Me.lblEvenDate.Size = New System.Drawing.Size(35, 13)
            Me.lblEvenDate.TabIndex = 1
            Me.lblEvenDate.Text = "Hasta"
            '
            'lblFromDate
            '
            Me.lblFromDate.AutoSize = True
            Me.lblFromDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblFromDate.Location = New System.Drawing.Point(27, 26)
            Me.lblFromDate.Name = "lblFromDate"
            Me.lblFromDate.Size = New System.Drawing.Size(38, 13)
            Me.lblFromDate.TabIndex = 0
            Me.lblFromDate.Text = "Desde"
            '
            'frmAccountMovement
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.cmdOK)
            Me.Controls.Add(Me.fraFromDate)
            Me.Name = "frmAccountMovement"
            Me.Size = New System.Drawing.Size(371, 164)
            Me.Controls.SetChildIndex(Me.fraFromDate, 0)
            Me.Controls.SetChildIndex(Me.cmdOK, 0)
            Me.fraFromDate.ResumeLayout(False)
            Me.fraFromDate.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmAccountMovement_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
            Me.dtFromDate.Value = Now
            Me.dtEvenDate.Value = Now
        End Sub
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub



        'Private Sub frmAccountMovement_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmAccountMovement_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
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
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\cartera\rptAccountMovement.rpt")
                rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                rptReport.Refresh()

                rptReport.SetParameterValue("@datInitialDate", Me.dtFromDate.Value)
                rptReport.SetParameterValue("@datFinalDate", Me.dtEvenDate.Value.AddDays(1))

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next
                objfrmReportView = New frmReportView
                'objfrmReportView.MdiParent = Me.MdiParent
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Class

End Namespace
