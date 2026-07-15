Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmChecksFormats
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
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents tabBankingAccounts As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cboListTreasuryAccounts As System.Windows.Forms.ComboBox
        Friend WithEvents lblAccountNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents lblFormat As IntegraMenuUserC.uscLabel
        Friend WithEvents txtFormat As System.Windows.Forms.TextBox
        Friend WithEvents lblDescription As IntegraMenuUserC.uscLabel
        Friend WithEvents txtDescription As System.Windows.Forms.TextBox
        Friend WithEvents grdGrilla As System.Windows.Forms.DataGrid
        Friend WithEvents cboReportType As System.Windows.Forms.ComboBox
        Friend WithEvents lblReportType As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChecksFormats))
        Me.tabBankingAccounts = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdGrilla = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cboReportType = New System.Windows.Forms.ComboBox()
        Me.lblReportType = New IntegraMenuUserC.uscLabel()
        Me.lblDescription = New IntegraMenuUserC.uscLabel()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.lblFormat = New IntegraMenuUserC.uscLabel()
        Me.txtFormat = New System.Windows.Forms.TextBox()
        Me.cboListTreasuryAccounts = New System.Windows.Forms.ComboBox()
        Me.lblAccountNumber = New IntegraMenuUserC.uscLabel()
        Me.tabBankingAccounts.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdGrilla,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.GroupBox1.SuspendLayout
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
        'tabBankingAccounts
        '
        Me.tabBankingAccounts.Controls.Add(Me.tabList)
        Me.tabBankingAccounts.Controls.Add(Me.tabDetail)
        Me.tabBankingAccounts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabBankingAccounts.Location = New System.Drawing.Point(0, 59)
        Me.tabBankingAccounts.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabBankingAccounts.Multiline = true
        Me.tabBankingAccounts.Name = "tabBankingAccounts"
        Me.tabBankingAccounts.SelectedIndex = 0
        Me.tabBankingAccounts.Size = New System.Drawing.Size(3073, 1464)
        Me.tabBankingAccounts.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdGrilla)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(3057, 1416)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdGrilla
        '
        Me.grdGrilla.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdGrilla.CaptionText = "Formatos"
        Me.grdGrilla.DataMember = ""
        Me.grdGrilla.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdGrilla.Location = New System.Drawing.Point(6, 6)
        Me.grdGrilla.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grdGrilla.Name = "grdGrilla"
        Me.grdGrilla.ReadOnly = true
        Me.grdGrilla.Size = New System.Drawing.Size(3043, 1400)
        Me.grdGrilla.TabIndex = 0
        Me.grdGrilla.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdGrilla
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn8})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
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
        Me.DataGridTextBoxColumn7.HeaderText = "Banco"
        Me.DataGridTextBoxColumn7.Width = 80
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Cuenta"
        Me.DataGridTextBoxColumn2.Width = 75
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Tipo"
        Me.DataGridTextBoxColumn3.Width = 75
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Reporte"
        Me.DataGridTextBoxColumn4.Width = 120
        '
        'DataGridTextBoxColumn8
        '
        Me.DataGridTextBoxColumn8.Format = ""
        Me.DataGridTextBoxColumn8.FormatInfo = Nothing
        Me.DataGridTextBoxColumn8.HeaderText = "Descripción"
        Me.DataGridTextBoxColumn8.Width = 75
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(1910, 952)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.cboReportType)
        Me.GroupBox1.Controls.Add(Me.lblReportType)
        Me.GroupBox1.Controls.Add(Me.lblDescription)
        Me.GroupBox1.Controls.Add(Me.txtDescription)
        Me.GroupBox1.Controls.Add(Me.lblFormat)
        Me.GroupBox1.Controls.Add(Me.txtFormat)
        Me.GroupBox1.Controls.Add(Me.cboListTreasuryAccounts)
        Me.GroupBox1.Controls.Add(Me.lblAccountNumber)
        Me.GroupBox1.Location = New System.Drawing.Point(11, 5)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1120, 511)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'cboReportType
        '
        Me.cboReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboReportType.Location = New System.Drawing.Point(273, 92)
        Me.cboReportType.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboReportType.Name = "cboReportType"
        Me.cboReportType.Size = New System.Drawing.Size(797, 34)
        Me.cboReportType.TabIndex = 1
        '
        'lblReportType
        '
        Me.lblReportType.AutoSize = true
        Me.lblReportType.Location = New System.Drawing.Point(46, 98)
        Me.lblReportType.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblReportType.Name = "lblReportType"
        Me.lblReportType.Size = New System.Drawing.Size(172, 26)
        Me.lblReportType.TabIndex = 3015
        Me.lblReportType.Text = "Tipo de Reporte:"
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = true
        Me.lblDescription.Location = New System.Drawing.Point(46, 203)
        Me.lblDescription.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(132, 26)
        Me.lblDescription.TabIndex = 3013
        Me.lblDescription.Text = "Descripción:"
        '
        'txtDescription
        '
        Me.txtDescription.Enabled = false
        Me.txtDescription.Location = New System.Drawing.Point(273, 197)
        Me.txtDescription.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtDescription.MaxLength = 50
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(797, 32)
        Me.txtDescription.TabIndex = 3
        '
        'lblFormat
        '
        Me.lblFormat.AutoSize = true
        Me.lblFormat.Location = New System.Drawing.Point(46, 151)
        Me.lblFormat.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblFormat.Name = "lblFormat"
        Me.lblFormat.Size = New System.Drawing.Size(99, 26)
        Me.lblFormat.TabIndex = 3011
        Me.lblFormat.Text = "Formato:"
        '
        'txtFormat
        '
        Me.txtFormat.Enabled = false
        Me.txtFormat.Location = New System.Drawing.Point(273, 145)
        Me.txtFormat.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtFormat.MaxLength = 50
        Me.txtFormat.Name = "txtFormat"
        Me.txtFormat.Size = New System.Drawing.Size(797, 32)
        Me.txtFormat.TabIndex = 2
        '
        'cboListTreasuryAccounts
        '
        Me.cboListTreasuryAccounts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListTreasuryAccounts.Location = New System.Drawing.Point(273, 38)
        Me.cboListTreasuryAccounts.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboListTreasuryAccounts.Name = "cboListTreasuryAccounts"
        Me.cboListTreasuryAccounts.Size = New System.Drawing.Size(797, 34)
        Me.cboListTreasuryAccounts.TabIndex = 0
        '
        'lblAccountNumber
        '
        Me.lblAccountNumber.AutoSize = true
        Me.lblAccountNumber.Location = New System.Drawing.Point(46, 44)
        Me.lblAccountNumber.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblAccountNumber.Name = "lblAccountNumber"
        Me.lblAccountNumber.Size = New System.Drawing.Size(202, 26)
        Me.lblAccountNumber.TabIndex = 12
        Me.lblAccountNumber.Text = "Número de Cuenta:"
        '
        'frmChecksFormats
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabBankingAccounts)
        Me.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Name = "frmChecksFormats"
        Me.Size = New System.Drawing.Size(3073, 1523)
        Me.Controls.SetChildIndex(Me.tabBankingAccounts, 0)
        Me.tabBankingAccounts.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdGrilla,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private mintRowCount As Integer
        Private mintAccountID As Integer

        Private Sub frmBT_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call LoadReportTypes()
            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False
            Call ListGrilla()
        End Sub
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdGrilla)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdGrilla)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdGrilla, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdGrilla, mintRowCount)
                Case 4 'Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()
                    Call gTlbDeActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True
                    Me.tabBankingAccounts.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call Save()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.tabBankingAccounts.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()
            Me.tabBankingAccounts.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True
            Me.txtDescription.Enabled = True
            Me.txtFormat.Enabled = True
            Me.cboListTreasuryAccounts.Enabled = True
            Me.cboReportType.Enabled = True

            Me.txtDescription.Text = ""
            Me.txtFormat.Text = ""

            Call ListAccountNumber(True)

            Call gTlbDeActivateNavigation()
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub Save()
            If ValidateForm() = True Then
                Dim objReports As New Checks.clsChecksPrinting

                Try
                    objReports.UdlFileName = gstrBackOfficeUDLName
                    objReports.ReportName = Me.txtFormat.Text
                    objReports.Description = Me.txtDescription.Text
                    objReports.ReportTypeID = Me.cboReportType.SelectedIndex
                    If Me.cboListTreasuryAccounts.Text = String.Empty Then
                        MessageBox.Show("Debe seleccionar una cuenta bancaria", "Formatos de Impresión de Cheques y egresos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                    objReports.AccountNumber = ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)
                    objReports.BankID = ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue)
                    objReports.AgencyID = gintTravelAgencyID

                    If objReports.VeryfyIfReportExists = True Then
                        objReports.Save(gstrUsuario)
                    Else
                        objReports.UpDate(gstrUsuario)
                    End If

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListGrilla()

                    Me.tabDetail.Enabled = False
                    Me.tabBankingAccounts.SelectedTab = Me.tabList

                Catch ex As Exception
                    MsgBox(ex.ToString)

                Finally
                    objReports = Nothing
                End Try
            End If
        End Sub

        Private Sub EditItem()
            Call ListAccountNumber(True)
            Me.tabBankingAccounts.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True
            Me.txtDescription.Enabled = True
            Me.txtFormat.Enabled = True
            Me.cboListTreasuryAccounts.Enabled = True
            Me.cboReportType.Enabled = True
            Try
                LoadReport(CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 0), Integer))
            Catch ex As Exception
                MsgBox("¡No se pudo cargar  el tipo de reporte!")
            End Try
        End Sub

        Private Sub LoadReport(ByVal intID As Integer)
            Dim objFormats As New Checks.clsChecksPrinting
            Dim dsDataSet As New DataSet
            Dim strBankAndAccount As String

            Try
                objFormats.UdlFileName = gstrBackOfficeUDLName
                objFormats.ID = intID
                objFormats.Load()

                Me.cboReportType.SelectedIndex = objFormats.ReportTypeID
                Me.cboListTreasuryAccounts.SelectedValue = objFormats.BankID & "-" & objFormats.AccountNumber
                Me.txtDescription.Text = objFormats.Description
                Me.txtFormat.Text = objFormats.ReportName
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objFormats = Nothing
            End Try
        End Sub

        Private Function ValidateForm() As Boolean
            Dim blnVar As Boolean = True

            If Len(Me.txtFormat.Text) = 0 Then
                blnVar = False
                MsgBox("¡Debe digitar el nombre del formato!")
            End If

            If Len(Me.txtDescription.Text) = 0 Then
                blnVar = False
                MsgBox("¡Digite la descripción del formato!")
            End If

            If Me.cboReportType.SelectedIndex = 0 Then
                blnVar = False
                MsgBox("¡Debe seleccionar un tipo de formato!")
            End If
            Return blnVar
        End Function

        Private Function ListGrilla()
            Dim objFormats As New Checks.clsChecksPrinting
            Dim dsDataSet As New DataSet

            Try
                objFormats.UdlFileName = gstrBackOfficeUDLName
                objFormats.AgencyID = gintTravelAgencyID
                dsDataSet = objFormats.List

                mintRowCount = dsDataSet.Tables(0).Rows.Count - 1

                Me.grdGrilla.DataSource = dsDataSet.Tables(0)
                Me.grdGrilla.TableStyles(0).MappingName = dsDataSet.Tables(0).TableName
                Me.grdGrilla.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdGrilla.TableStyles(0).GridColumnStyles(1).MappingName = "BankName"
                Me.grdGrilla.TableStyles(0).GridColumnStyles(2).MappingName = "AccountNumber"
                Me.grdGrilla.TableStyles(0).GridColumnStyles(3).MappingName = "AccountType"
                Me.grdGrilla.TableStyles(0).GridColumnStyles(4).MappingName = "ReportName"
                Me.grdGrilla.TableStyles(0).GridColumnStyles(5).MappingName = "Description"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objFormats = Nothing
            End Try
        End Function

        Private Sub LoadReportTypes()
            Me.cboReportType.Refresh()
            Me.cboReportType.Items.Add("Seleccione Formato")
            Me.cboReportType.Items.Add("Egreso")            '1	Egreso
            Me.cboReportType.Items.Add("Cheque")            '2  Cheque
            Me.cboReportType.SelectedIndex = 0
        End Sub

        Private Sub Search()
        End Sub

        Private Sub DeleteItem()
            Dim objReports As New Checks.clsChecksPrinting

            Try
                objReports.UdlFileName = gstrBackOfficeUDLName
                objReports.ID = CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 0), Integer)
                objReports.AccountNumber = grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 2)
                objReports.ReportName = grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 4)

                If MsgBox("¿Está seguro que desea borrar el reporte?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    objReports.Delete(gstrUsuario)
                Else
                    Exit Sub
                End If

                Call gTlbActivateNavigation()

                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                Call gTlbSaveToolBarState(Me.Name)
                Call ListGrilla()

                Me.tabDetail.Enabled = False
                Me.tabBankingAccounts.SelectedTab = Me.tabList

            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objReports = Nothing
            End Try

        End Sub

        Private Sub cmdSearchAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            'Dim objAccountSearch As New frmAccountsSearch
            'Dim objAccount As Accounts.clsAccounts

            'objAccountSearch.ShowDialog()

            'If objAccountSearch.OK = True Then
            '  objAccount = objAccountSearch.Account

            '  mintAccountID = objAccount.ID
            '  Me.txtAccount.Text = objAccount.AccountCode
            'End If

            'objAccount = Nothing
            'objAccountSearch = Nothing
        End Sub

        Private Sub tabBankingAccounts_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabBankingAccounts.SelectedIndexChanged
            If tabBankingAccounts.SelectedTab Is Me.tabDetail Then
                If Me.grdGrilla.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

        End Sub

        Private Function ListAccountNumber(ByVal onlyActive As Boolean)
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try

                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                RemoveHandler cboListTreasuryAccounts.SelectedValueChanged, AddressOf cboListTreasuryAccounts_SelectedValueChanged

                dsDataSet = objTreasury.ListNumberAndBank(onlyActive)
                Me.cboListTreasuryAccounts.DataSource = dsDataSet.Tables(0)
                Me.cboListTreasuryAccounts.DisplayMember = "BankAndNumber"
                Me.cboListTreasuryAccounts.ValueMember = "BankIDAndNumber"

                AddHandler cboListTreasuryAccounts.SelectedValueChanged, AddressOf cboListTreasuryAccounts_SelectedValueChanged

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function ReturnAccountNumber(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intLen = Len(strString)
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, intPos + 1, intLen - intPos)
            Return strBankID
        End Function

        Function ReturnBankID(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, 1, intPos - 1)
            Return strBankID
        End Function

        Private Sub cboListTreasuryAccounts_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboListTreasuryAccounts.SelectedValueChanged

        End Sub

        Private Sub tabBankingAccounts_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabBankingAccounts.Click
            If Me.tabBankingAccounts.SelectedTab Is Me.tabDetail Then
                Call ListAccountNumber(True)
                Me.txtDescription.Enabled = True
                Me.txtFormat.Enabled = True
                Me.cboReportType.Enabled = True
                Me.cboListTreasuryAccounts.Enabled = True
                Me.tabDetail.Enabled = False
            End If
        End Sub
    End Class
End Namespace


