Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports Commissions
Namespace Administration
    Public Class frmValuesOfCommissionsOfEmployees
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
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents tabCommissions As System.Windows.Forms.TabControl
        Friend WithEvents lblCommissionDate As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdCalculate As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dtpDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents grdListCommissions As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents C As System.Windows.Forms.GroupBox
        Friend WithEvents cboEmployee As System.Windows.Forms.ComboBox
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents BtnContab As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmValuesOfCommissionsOfEmployees))
        Me.tabCommissions = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdListCommissions = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.C = New System.Windows.Forms.GroupBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.BtnContab = New IntegraMenuUserC.uscIntegraBoton()
        Me.cboEmployee = New System.Windows.Forms.ComboBox()
        Me.dtpDate = New System.Windows.Forms.DateTimePicker()
        Me.cmdCalculate = New IntegraMenuUserC.uscIntegraBoton()
        Me.lblCommissionDate = New IntegraMenuUserC.uscLabel()
        Me.tabCommissions.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListCommissions,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.C.SuspendLayout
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
        'tabCommissions
        '
        Me.tabCommissions.Controls.Add(Me.tabList)
        Me.tabCommissions.Controls.Add(Me.tabDetail)
        Me.tabCommissions.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabCommissions.Location = New System.Drawing.Point(0, 59)
        Me.tabCommissions.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabCommissions.Name = "tabCommissions"
        Me.tabCommissions.SelectedIndex = 0
        Me.tabCommissions.Size = New System.Drawing.Size(4097, 1933)
        Me.tabCommissions.TabIndex = 1
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdListCommissions)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(4081, 1885)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdListCommissions
        '
        Me.grdListCommissions.DataMember = ""
        Me.grdListCommissions.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdListCommissions.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListCommissions.Location = New System.Drawing.Point(0, 0)
        Me.grdListCommissions.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdListCommissions.Name = "grdListCommissions"
        Me.grdListCommissions.ReadOnly = true
        Me.grdListCommissions.Size = New System.Drawing.Size(4081, 1885)
        Me.grdListCommissions.TabIndex = 0
        Me.grdListCommissions.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListCommissions
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "ID"
        Me.DataGridTextBoxColumn1.Width = 0
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = ""
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.HeaderText = "Empleado"
        Me.DataGridTextBoxColumn7.Width = 75
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Factura"
        Me.DataGridTextBoxColumn2.Width = 75
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = "###,###,###.00"
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Base"
        Me.DataGridTextBoxColumn3.Width = 80
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = "###,###,###.00"
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Causado"
        Me.DataGridTextBoxColumn4.Width = 80
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = "###,###,###.00"
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "Valor"
        Me.DataGridTextBoxColumn6.Width = 80
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Estado"
        Me.DataGridTextBoxColumn5.Width = 75
        '
        'DataGridTextBoxColumn8
        '
        Me.DataGridTextBoxColumn8.Format = ""
        Me.DataGridTextBoxColumn8.FormatInfo = Nothing
        Me.DataGridTextBoxColumn8.HeaderText = "Fecha Liquidación"
        Me.DataGridTextBoxColumn8.Width = 75
        '
        'DataGridTextBoxColumn9
        '
        Me.DataGridTextBoxColumn9.Format = ""
        Me.DataGridTextBoxColumn9.FormatInfo = Nothing
        Me.DataGridTextBoxColumn9.HeaderText = "Tipo Empleado"
        Me.DataGridTextBoxColumn9.Width = 75
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.C)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(1923, 906)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        Me.tabDetail.Visible = false
        '
        'C
        '
        Me.C.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.C.Controls.Add(Me.Label1)
        Me.C.Controls.Add(Me.BtnContab)
        Me.C.Controls.Add(Me.cboEmployee)
        Me.C.Controls.Add(Me.dtpDate)
        Me.C.Controls.Add(Me.cmdCalculate)
        Me.C.Controls.Add(Me.lblCommissionDate)
        Me.C.Location = New System.Drawing.Point(7, 6)
        Me.C.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.C.Name = "C"
        Me.C.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.C.Size = New System.Drawing.Size(1343, 426)
        Me.C.TabIndex = 0
        Me.C.TabStop = false
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(52, 70)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(194, 26)
        Me.Label1.TabIndex = 95
        Me.Label1.Text = "Tipo de Empleado:"
        '
        'BtnContab
        '
        Me.BtnContab.Location = New System.Drawing.Point(490, 188)
        Me.BtnContab.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.BtnContab.Name = "BtnContab"
        Me.BtnContab.Size = New System.Drawing.Size(208, 42)
        Me.BtnContab.TabIndex = 3
        Me.BtnContab.Text = "Contabilización"
        Me.BtnContab.Visible = false
        '
        'cboEmployee
        '
        Me.cboEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboEmployee.Items.AddRange(New Object() {"Vendedor", "Tiqueteador", "Ambos"})
        Me.cboEmployee.Location = New System.Drawing.Point(351, 64)
        Me.cboEmployee.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboEmployee.Name = "cboEmployee"
        Me.cboEmployee.Size = New System.Drawing.Size(342, 34)
        Me.cboEmployee.TabIndex = 0
        '
        'dtpDate
        '
        Me.dtpDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDate.Location = New System.Drawing.Point(351, 118)
        Me.dtpDate.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(342, 32)
        Me.dtpDate.TabIndex = 1
        Me.dtpDate.Value = New Date(2005, 8, 22, 0, 0, 0, 0)
        '
        'cmdCalculate
        '
        Me.cmdCalculate.Location = New System.Drawing.Point(262, 188)
        Me.cmdCalculate.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdCalculate.Name = "cmdCalculate"
        Me.cmdCalculate.Size = New System.Drawing.Size(191, 42)
        Me.cmdCalculate.TabIndex = 2
        Me.cmdCalculate.Text = "Liquidar"
        '
        'lblCommissionDate
        '
        Me.lblCommissionDate.AutoSize = true
        Me.lblCommissionDate.Location = New System.Drawing.Point(52, 130)
        Me.lblCommissionDate.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCommissionDate.Name = "lblCommissionDate"
        Me.lblCommissionDate.Size = New System.Drawing.Size(275, 26)
        Me.lblCommissionDate.TabIndex = 1
        Me.lblCommissionDate.Text = "Liquidar Comisiones hasta:"
        '
        'frmValuesOfCommissionsOfEmployees
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabCommissions)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmValuesOfCommissionsOfEmployees"
        Me.Size = New System.Drawing.Size(4097, 1992)
        Me.Controls.SetChildIndex(Me.tabCommissions, 0)
        Me.tabCommissions.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListCommissions,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.C.ResumeLayout(false)
        Me.C.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Public mintCommissionID As Integer
        Private mintRowCount As Integer

#Region "Methods"
        '********************CALCULATE COMMISSION***************
        Function CalculateCommission()
            Dim objCommissions As New clsEmployeeCommissions.clsEmployeeCommission

            Try
                objCommissions.UdlFileName = gstrBackOfficeUDLName
                objCommissions.ID = mintCommissionID

                With objCommissions

                    .TravelAgencyID = gintTravelAgencyID
                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    .CommissionDate = dtpDate.Text

                    .CalculateEmployeeCommissions(gstrUsuario)
                End With

                Call ListGrilla()

                Me.tabCommissions.SelectedTab = Me.tabList

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCommissions = Nothing
            End Try
        End Function

        '********************LIST***************
        Function ListGrilla(Optional ByVal intTravelAgencyBranchID As Integer = 0)
            Dim objCommission As New clsEmployeeCommissions.clsEmployeeCommission
            Dim dsCommission As New DataSet

            Try
                objCommission.UdlFileName = gstrBackOfficeUDLName
                objCommission.TravelAgencyBranchID = gintTravelAgencyBranchID
                objCommission.TravelAgencyID = gintTravelAgencyID

                dsCommission = objCommission.ListEmployeeCommission

                mintRowCount = dsCommission.Tables(0).Rows.Count - 1


                Me.grdListCommissions.DataSource = dsCommission.Tables(0)
                Me.grdListCommissions.TableStyles(0).MappingName = dsCommission.Tables(0).TableName
                Me.grdListCommissions.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListCommissions.TableStyles(0).GridColumnStyles(1).MappingName = "EmployeeName"
                Me.grdListCommissions.TableStyles(0).GridColumnStyles(2).MappingName = "InvoiceNumber"
                Me.grdListCommissions.TableStyles(0).GridColumnStyles(3).MappingName = "Base"
                Me.grdListCommissions.TableStyles(0).GridColumnStyles(4).MappingName = "Causado"
                Me.grdListCommissions.TableStyles(0).GridColumnStyles(5).MappingName = "CommissionValue"
                Me.grdListCommissions.TableStyles(0).GridColumnStyles(6).MappingName = "CommissionStateName"
                Me.grdListCommissions.TableStyles(0).GridColumnStyles(7).MappingName = "ComissionDate"
                Me.grdListCommissions.TableStyles(0).GridColumnStyles(8).MappingName = "EmployeeTypeName"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCommission = Nothing
            End Try
        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListCommissions)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListCommissions)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListCommissions, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListCommissions, mintRowCount)
                Case 4 ' Buscar
                Case 5 'Nuevo
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Case 6 'Editar
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Me.tabCommissions.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Case 8 'Deshacer
                    Me.tabCommissions.SelectedTab = Me.tabList
                Case 9 'Borrar
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select
        End Sub
#End Region

        Private Sub frmValuesOfCommissionsOfEmployees_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            dtpDate.Value = Now
            gTlbSaveToolBarState(Me.Name)

            Call ListGrilla()
            Me.cboEmployee.SelectedIndex = 0
        End Sub

        Private Sub cmdCalculate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCalculate.Click
            Dim objCommission As clsEmployeeCommissions.clsEmployeeCommission
            Try
                objCommission = New clsEmployeeCommissions.clsEmployeeCommission

                With objCommission
                    .UdlFileName = gstrBackOfficeUDLName

                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    .TravelAgencyID = gintTravelAgencyID
                    .CommissionDate = dtpDate.Value
                    .EmployeeID = Me.cboEmployee.SelectedIndex

                    If .CalculateEmployeeCommissions(gstrUsuario) = True Then
                        MsgBox("La Liquidación de Comisiones fue realizada exitosamente")
                        Call ListGrilla()
                        Me.tabCommissions.SelectedTab = Me.tabList
                    End If

                End With


            Catch ex As Exception
                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objCommission = Nothing
            End Try

        End Sub

        Private Sub BtnContab_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnContab.Click
            Dim objCommission As clsEmployeeCommissions.clsEmployeeCommission

            objCommission = New clsEmployeeCommissions.clsEmployeeCommission

            With objCommission
                .UdlFileName = gstrBackOfficeUDLName

                .TravelAgencyBranchID = gintTravelAgencyBranchID
                .TravelAgencyID = gintTravelAgencyID
                .CommissionDate = dtpDate.Value
                .EmployeeID = Me.cboEmployee.SelectedIndex

                If .ContabEmployeeCommissions(gstrUsuario) = True Then
                    MsgBox("La Contabilización de Comisiones fue realizada exitosamente")
                    Call ListGrilla()
                    Me.tabCommissions.SelectedTab = Me.tabList
                End If

            End With

            objCommission = Nothing
        End Sub
    End Class
End Namespace

