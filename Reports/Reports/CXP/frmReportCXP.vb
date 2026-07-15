Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmReportCXP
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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents optOne As System.Windows.Forms.RadioButton
        Friend WithEvents optAll As System.Windows.Forms.RadioButton
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblSupplierName As System.Windows.Forms.Label
        Friend WithEvents txtCodSupplier As System.Windows.Forms.TextBox
        Friend WithEvents dtFromDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtEvenDate As System.Windows.Forms.DateTimePicker
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmReportCXP))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.dtEvenDate = New System.Windows.Forms.DateTimePicker()
            Me.dtFromDate = New System.Windows.Forms.DateTimePicker()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.lblSupplierName = New IntegraMenuUserC.uscLabel()
            Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtCodSupplier = New System.Windows.Forms.TextBox()
            Me.optOne = New System.Windows.Forms.RadioButton()
            Me.optAll = New System.Windows.Forms.RadioButton()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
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
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.dtEvenDate)
            Me.GroupBox1.Controls.Add(Me.dtFromDate)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Location = New System.Drawing.Point(6, 58)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(331, 48)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Fechas"
            '
            'dtEvenDate
            '
            Me.dtEvenDate.CustomFormat = "dd/MM/yyyy"
            Me.dtEvenDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtEvenDate.Location = New System.Drawing.Point(216, 18)
            Me.dtEvenDate.Name = "dtEvenDate"
            Me.dtEvenDate.Size = New System.Drawing.Size(108, 20)
            Me.dtEvenDate.TabIndex = 3
            '
            'dtFromDate
            '
            Me.dtFromDate.CustomFormat = "dd/MM/yyyy"
            Me.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtFromDate.Location = New System.Drawing.Point(56, 18)
            Me.dtFromDate.Name = "dtFromDate"
            Me.dtFromDate.Size = New System.Drawing.Size(105, 20)
            Me.dtFromDate.TabIndex = 2
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(175, 23)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(35, 13)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Hasta"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(12, 23)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(38, 13)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Desde"
            '
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(266, 234)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(64, 24)
            Me.cmdOK.TabIndex = 5
            Me.cmdOK.Text = "Aceptar"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.lblSupplierName)
            Me.GroupBox2.Controls.Add(Me.cmdSearchSupplier)
            Me.GroupBox2.Controls.Add(Me.txtCodSupplier)
            Me.GroupBox2.Controls.Add(Me.optOne)
            Me.GroupBox2.Controls.Add(Me.optAll)
            Me.GroupBox2.Location = New System.Drawing.Point(6, 107)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(331, 121)
            Me.GroupBox2.TabIndex = 7
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Proveedor"
            '
            'lblSupplierName
            '
            Me.lblSupplierName.AutoSize = True
            Me.lblSupplierName.Location = New System.Drawing.Point(12, 72)
            Me.lblSupplierName.Name = "lblSupplierName"
            Me.lblSupplierName.Size = New System.Drawing.Size(56, 13)
            Me.lblSupplierName.TabIndex = 9
            Me.lblSupplierName.Text = "Proveedor"
            '
            'cmdSearchSupplier
            '
            Me.cmdSearchSupplier.Location = New System.Drawing.Point(297, 49)
            Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
            Me.cmdSearchSupplier.Size = New System.Drawing.Size(27, 20)
            Me.cmdSearchSupplier.TabIndex = 8
            Me.cmdSearchSupplier.Text = "..."
            '
            'txtCodSupplier
            '
            Me.txtCodSupplier.Location = New System.Drawing.Point(15, 49)
            Me.txtCodSupplier.Name = "txtCodSupplier"
            Me.txtCodSupplier.Size = New System.Drawing.Size(276, 20)
            Me.txtCodSupplier.TabIndex = 7
            '
            'optOne
            '
            Me.optOne.Location = New System.Drawing.Point(133, 23)
            Me.optOne.Name = "optOne"
            Me.optOne.Size = New System.Drawing.Size(144, 24)
            Me.optOne.TabIndex = 6
            Me.optOne.Text = "Un Proveedor"
            '
            'optAll
            '
            Me.optAll.Checked = True
            Me.optAll.Location = New System.Drawing.Point(15, 27)
            Me.optAll.Name = "optAll"
            Me.optAll.Size = New System.Drawing.Size(88, 16)
            Me.optAll.TabIndex = 5
            Me.optAll.TabStop = True
            Me.optAll.Text = "Todos"
            '
            'frmReportCXP
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.cmdOK)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmReportCXP"
            Me.Size = New System.Drawing.Size(341, 279)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.cmdOK, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmReportCXP_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)



            Call gTlbSaveToolBarState(Me.Name)

            Me.lblSupplierName.Tag = 0
            Me.txtCodSupplier.Tag = 0
        End Sub
        Private Sub optAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optAll.CheckedChanged
            If Me.optAll.Checked = True Then
                Me.txtCodSupplier.Enabled = False
                Me.txtCodSupplier.Tag = 0
                Me.txtCodSupplier.Text = ""
                Me.lblSupplierName.Enabled = False
                Me.lblSupplierName.Tag = 0
                Me.lblSupplierName.Text = "Proveedor"
                Me.cmdSearchSupplier.Enabled = False
            Else
                Me.txtCodSupplier.Enabled = True
                Me.lblSupplierName.Enabled = True
                Me.cmdSearchSupplier.Enabled = True
            End If
        End Sub

        Private Sub optOne_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optOne.CheckedChanged
            If Me.optOne.Checked = True Then
                Me.txtCodSupplier.Enabled = True
                Me.lblSupplierName.Enabled = True
                Me.cmdSearchSupplier.Enabled = True
            Else
                Me.txtCodSupplier.Enabled = False
                Me.txtCodSupplier.Tag = 0
                Me.txtCodSupplier.Text = ""
                Me.lblSupplierName.Enabled = False
                Me.lblSupplierName.Tag = 0
                Me.lblSupplierName.Text = "Proveedor"
                Me.cmdSearchSupplier.Enabled = False
            End If
        End Sub

        Private Sub txtCodSupplier_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCodSupplier.LostFocus
            Dim objSupplier As New Suppliers.clsSuppliers

            Try
                If Len(Me.txtCodSupplier.Text) > 0 Then
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .AmadeusIataCode = Me.txtCodSupplier.Text
                        .LoadIataCode()

                        If .ID > 0 Then
                            Me.lblSupplierName.Text = .ThirdParty.FirstName
                            Me.lblSupplierName.Tag = .ID
                            Me.txtCodSupplier.Tag = .ThirdPartyID
                        Else
                            Call cmdSearchSupplier_Click(sender, e)
                        End If
                    End With
                Else
                    Call cmdSearchSupplier_Click(sender, e)
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub cmdSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSupplier.Click
            Dim objfrmSearchCustomer As New frmCustomerSearch
            objfrmSearchCustomer.SearchName = "Proveedores"
            objfrmSearchCustomer.ThirdPartyTypeID = 2
            objfrmSearchCustomer.LastName = False
            objfrmSearchCustomer.ShowDialog()

            If objfrmSearchCustomer.OK = True Then
                Me.lblSupplierName.Tag = objfrmSearchCustomer.SupplierID
                Me.txtCodSupplier.Tag = objfrmSearchCustomer.Supplier.ThirdPartyID
                Me.lblSupplierName.Text = objfrmSearchCustomer.ThirdPartyName
                Me.txtCodSupplier.Text = objfrmSearchCustomer.Supplier.AmadeusIataCode

                objfrmSearchCustomer = Nothing
            End If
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
                Case 9 'Delete
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        'Private Sub frmReportCXP_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmReportCXP_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\CXP\rptPAgosCXP.rpt")
                rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                rptReport.Refresh()

                If Me.optAll.Checked = True Then
                    rptReport.SetParameterValue("@intSupplierID", 0)
                Else
                    If Me.txtCodSupplier.Tag = 0 Then
                        MessageBox.Show("Debe Selecionar un Proveedor!!", "Reporte CxP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    Else
                        rptReport.SetParameterValue("@intSupplierID", Me.txtCodSupplier.Tag)
                    End If
                End If
                rptReport.SetParameterValue("@strFromDate", Me.dtFromDate.Value)
                rptReport.SetParameterValue("@strEvenDate", Me.dtEvenDate.Value)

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

