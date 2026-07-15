Imports System.IO
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Treasury_IO
    Public Class frmDepositThirdParty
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
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents optDetallado As System.Windows.Forms.RadioButton
        Friend WithEvents optResumen As System.Windows.Forms.RadioButton
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblThirdPartyName As System.Windows.Forms.Label
        Friend WithEvents optOne As System.Windows.Forms.RadioButton
        Friend WithEvents optAll As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDepositThirdParty))
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.optDetallado = New System.Windows.Forms.RadioButton()
            Me.optResumen = New System.Windows.Forms.RadioButton()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.lblThirdPartyName = New IntegraMenuUserC.uscLabel()
            Me.optOne = New System.Windows.Forms.RadioButton()
            Me.optAll = New System.Windows.Forms.RadioButton()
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
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(412, 239)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(75, 21)
            Me.cmdOK.TabIndex = 5
            Me.cmdOK.Text = "Aceptar"
            '
            'optDetallado
            '
            Me.optDetallado.Location = New System.Drawing.Point(234, 163)
            Me.optDetallado.Name = "optDetallado"
            Me.optDetallado.Size = New System.Drawing.Size(201, 22)
            Me.optDetallado.TabIndex = 6
            Me.optDetallado.Text = "Con Movimiento"
            '
            'optResumen
            '
            Me.optResumen.Checked = True
            Me.optResumen.Location = New System.Drawing.Point(28, 163)
            Me.optResumen.Name = "optResumen"
            Me.optResumen.Size = New System.Drawing.Size(200, 22)
            Me.optResumen.TabIndex = 7
            Me.optResumen.TabStop = True
            Me.optResumen.Text = "Resumido"
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranchs.Enabled = False
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(98, 202)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(372, 21)
            Me.cboListTravelAgencyBranchs.TabIndex = 10
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(22, 202)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 13)
            Me.Label1.TabIndex = 11
            Me.Label1.Text = "Sucursal"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cmdSearch)
            Me.GroupBox1.Controls.Add(Me.lblThirdPartyName)
            Me.GroupBox1.Controls.Add(Me.optOne)
            Me.GroupBox1.Controls.Add(Me.optAll)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 57)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(483, 100)
            Me.GroupBox1.TabIndex = 12
            Me.GroupBox1.TabStop = False
            '
            'cmdSearch
            '
            Me.cmdSearch.Location = New System.Drawing.Point(434, 44)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(32, 21)
            Me.cmdSearch.TabIndex = 7
            Me.cmdSearch.Text = "..."
            Me.cmdSearch.Visible = False
            '
            'lblThirdPartyName
            '
            Me.lblThirdPartyName.Location = New System.Drawing.Point(21, 44)
            Me.lblThirdPartyName.Name = "lblThirdPartyName"
            Me.lblThirdPartyName.Size = New System.Drawing.Size(410, 39)
            Me.lblThirdPartyName.TabIndex = 6
            Me.lblThirdPartyName.Visible = False
            '
            'optOne
            '
            Me.optOne.Location = New System.Drawing.Point(230, 19)
            Me.optOne.Name = "optOne"
            Me.optOne.Size = New System.Drawing.Size(216, 22)
            Me.optOne.TabIndex = 5
            Me.optOne.Text = "Un Cliente"
            '
            'optAll
            '
            Me.optAll.Checked = True
            Me.optAll.Location = New System.Drawing.Point(24, 19)
            Me.optAll.Name = "optAll"
            Me.optAll.Size = New System.Drawing.Size(200, 22)
            Me.optAll.TabIndex = 4
            Me.optAll.TabStop = True
            Me.optAll.Text = "Todos Los Clientes"
            '
            'frmDepositThirdParty
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.Label1)
            Me.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.Controls.Add(Me.optResumen)
            Me.Controls.Add(Me.optDetallado)
            Me.Controls.Add(Me.cmdOK)
            Me.Name = "frmDepositThirdParty"
            Me.Size = New System.Drawing.Size(496, 275)
            Me.Controls.SetChildIndex(Me.cmdOK, 0)
            Me.Controls.SetChildIndex(Me.optDetallado, 0)
            Me.Controls.SetChildIndex(Me.optResumen, 0)
            Me.Controls.SetChildIndex(Me.cboListTravelAgencyBranchs, 0)
            Me.Controls.SetChildIndex(Me.Label1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

#Region "Variables"
        Private mintThirdPartyID As Integer
#End Region

#Region "Property "
        Public Property ThirdPartyID() As Integer
            Get
                Return mintThirdPartyID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyID = Value
            End Set
        End Property
#End Region

        Private Sub frmDepositThirdParty_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            If Me.ThirdPartyID = 1 Then
                Me.optAll.Text = "Todos Los Clientes"
                Me.optOne.Text = "Un Cliente"
                Me.Text = "Reporte Depósito de Cliente"
            Else
                Me.optAll.Text = "Todos Los Proveedores"
                Me.optOne.Text = "Un Proveedor"
                Me.Text = "Reporte Depósito de Proveedor"
            End If

            Me.lblThirdPartyName.Tag = 0

            Call mLoadTravelAgencyBranches()

            gTlbDeActivateNavigation()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

            gTlbSaveToolBarState(Me.Name)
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

        'Private Sub frmDepositThirdParty_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmDepositThirdParty_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            If Me.ThirdPartyID = 1 Then
                Call mSearchCustomer()
            Else
                Call mSearchSupplier()
            End If
        End Sub

        Private Sub mSearchCustomer()
            Dim objSearch As New frmCustomerForDepositsSearch
            Try
                objSearch.ThirdPartyTypeID = Me.ThirdPartyID
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    Me.lblThirdPartyName.Text = objSearch.ThirdPartyName
                    Me.lblThirdPartyName.Tag = objSearch.Customer.ThirdPartyID
                Else
                    Me.lblThirdPartyName.Text = ""
                    Me.lblThirdPartyName.Tag = 0
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Sub mSearchSupplier()
            Dim objSearch As New frmCustomerForDepositsSearch
            Try
                objSearch.ThirdPartyTypeID = Me.ThirdPartyID
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    Me.lblThirdPartyName.Text = objSearch.ThirdPartyName
                    Me.lblThirdPartyName.Tag = objSearch.Supplier.ThirdPartyID
                Else
                    Me.lblThirdPartyName.Text = ""
                    Me.lblThirdPartyName.Tag = 0
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                If Me.optResumen.Checked = True Then
                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\rptDepositThirdParty.rpt")

                    rptReport.SetParameterValue("@intThirdPartyID", Me.lblThirdPartyName.Tag)
                    rptReport.SetParameterValue("@intTravelAgencyBranchID", Me.cboListTravelAgencyBranchs.SelectedValue)
                    rptReport.SetParameterValue("@intThridPartyTypeID", Me.ThirdPartyID)
                Else
                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\rptDepositThirdParty1.rpt")

                    rptReport.SetParameterValue("@intThirdPartyID", Me.lblThirdPartyName.Tag)
                    rptReport.SetParameterValue("@intTravelAgencyBranchID", Me.cboListTravelAgencyBranchs.SelectedValue)
                    rptReport.SetParameterValue("@intThridPartyTypeID", Me.ThirdPartyID)
                End If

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
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub mLoadTravelAgencyBranches()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim drRow As DataRow
            Dim intIndex As Integer

            dtDataTable = New DataTable("TravelAgencyBranches")
            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = Nothing

            If gcolTravelAgencyBranches.Count > 1 Then
                drRow = dtDataTable.NewRow
                drRow("ID") = 0
                drRow("Name") = "Todas"
                dtDataTable.Rows.Add(drRow)

                Me.cboListTravelAgencyBranchs.Enabled = True
            End If

            For intIndex = 1 To gcolTravelAgencyBranches.Count
                drRow = dtDataTable.NewRow
                drRow("ID") = gcolTravelAgencyBranches.Item(intIndex).ID
                drRow("Name") = gcolTravelAgencyBranches.Item(intIndex).Name
                dtDataTable.Rows.Add(drRow)
            Next

            Me.cboListTravelAgencyBranchs.DataSource = dtDataTable
            Me.cboListTravelAgencyBranchs.DisplayMember = "Name"
            Me.cboListTravelAgencyBranchs.ValueMember = "ID"
        End Sub

        Private Sub optOne_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optOne.CheckedChanged
            If Me.optOne.Checked = True Then
                Me.lblThirdPartyName.Visible = True
                Me.cmdSearch.Visible = True
            Else
                Me.lblThirdPartyName.Visible = False
                Me.cmdSearch.Visible = False
            End If
        End Sub

        Private Sub optAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optAll.CheckedChanged
            If Me.optAll.Checked = True Then
                Me.lblThirdPartyName.Visible = False
                Me.cmdSearch.Visible = False
            Else
                Me.lblThirdPartyName.Visible = True
                Me.cmdSearch.Visible = True
            End If
        End Sub

        Private Sub cmdSearch_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            If Me.ThirdPartyID = 1 Then
                Call mSearchCustomer()
            Else
                Call mSearchSupplier()
            End If
        End Sub
    End Class

End Namespace

