Imports DB_Component_V2
Imports AmadeusApi
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class CustomerFEE
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase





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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdCustomerSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents txtCustomerName As System.Windows.Forms.TextBox
        Friend WithEvents tabConfigurarFEE As System.Windows.Forms.TabControl
        Friend WithEvents grdCustomerFee As System.Windows.Forms.DataGrid
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboFeeNal As System.Windows.Forms.ComboBox
        Friend WithEvents cboFeeInt As System.Windows.Forms.ComboBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents CachedrptUniviajes1 As BackOffice.CachedrptUniviajes
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CustomerFEE))
        Me.tabConfigurarFEE = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdCustomerFee = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cboFeeInt = New System.Windows.Forms.ComboBox()
        Me.cboFeeNal = New System.Windows.Forms.ComboBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cmdCustomerSearch = New IntegraMenuUserC.uscIntegraBoton()
        Me.lblCustomer = New IntegraMenuUserC.uscLabel()
        Me.txtCustomerName = New System.Windows.Forms.TextBox()
        Me.txtIdentification = New System.Windows.Forms.TextBox()
        Me.CachedrptUniviajes1 = New BackOffice.CachedrptUniviajes()
        Me.tabConfigurarFEE.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdCustomerFee,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.GroupBox2.SuspendLayout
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
        'tabConfigurarFEE
        '
        Me.tabConfigurarFEE.Controls.Add(Me.tabList)
        Me.tabConfigurarFEE.Controls.Add(Me.tabDetail)
        Me.tabConfigurarFEE.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabConfigurarFEE.Location = New System.Drawing.Point(0, 59)
        Me.tabConfigurarFEE.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabConfigurarFEE.Name = "tabConfigurarFEE"
        Me.tabConfigurarFEE.SelectedIndex = 0
        Me.tabConfigurarFEE.Size = New System.Drawing.Size(1891, 937)
        Me.tabConfigurarFEE.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdCustomerFee)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(1875, 889)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdCustomerFee
        '
        Me.grdCustomerFee.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdCustomerFee.DataMember = ""
        Me.grdCustomerFee.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdCustomerFee.Location = New System.Drawing.Point(7, 6)
        Me.grdCustomerFee.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdCustomerFee.Name = "grdCustomerFee"
        Me.grdCustomerFee.ReadOnly = true
        Me.grdCustomerFee.Size = New System.Drawing.Size(1867, 879)
        Me.grdCustomerFee.TabIndex = 0
        Me.grdCustomerFee.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdCustomerFee
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.Width = 0
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.Width = 0
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Nombres"
        Me.DataGridTextBoxColumn3.Width = 75
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Apellidos"
        Me.DataGridTextBoxColumn4.Width = 110
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Fee Nacional"
        Me.DataGridTextBoxColumn5.Width = 110
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "Fee Internacional"
        Me.DataGridTextBoxColumn6.Width = 110
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox2)
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(1875, 889)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        Me.tabDetail.Visible = false
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cboFeeInt)
        Me.GroupBox2.Controls.Add(Me.cboFeeNal)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Location = New System.Drawing.Point(7, 238)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox2.Size = New System.Drawing.Size(917, 192)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Asignar Fee"
        '
        'cboFeeInt
        '
        Me.cboFeeInt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFeeInt.Location = New System.Drawing.Point(260, 114)
        Me.cboFeeInt.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboFeeInt.Name = "cboFeeInt"
        Me.cboFeeInt.Size = New System.Drawing.Size(585, 34)
        Me.cboFeeInt.TabIndex = 12
        '
        'cboFeeNal
        '
        Me.cboFeeNal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFeeNal.Location = New System.Drawing.Point(260, 60)
        Me.cboFeeNal.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboFeeNal.Name = "cboFeeNal"
        Me.cboFeeNal.Size = New System.Drawing.Size(585, 34)
        Me.cboFeeNal.TabIndex = 11
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(28, 66)
        Me.Label4.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(140, 26)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "Fee Nacional"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(28, 120)
        Me.Label3.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(179, 26)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "Fee Internacional"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.cmdCustomerSearch)
        Me.GroupBox1.Controls.Add(Me.lblCustomer)
        Me.GroupBox1.Controls.Add(Me.txtCustomerName)
        Me.GroupBox1.Controls.Add(Me.txtIdentification)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 48)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(917, 178)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Datos del Cliente"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(28, 54)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(145, 26)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = "Identificación:"
        '
        'cmdCustomerSearch
        '
        Me.cmdCustomerSearch.Location = New System.Drawing.Point(277, 90)
        Me.cmdCustomerSearch.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdCustomerSearch.Name = "cmdCustomerSearch"
        Me.cmdCustomerSearch.Size = New System.Drawing.Size(56, 38)
        Me.cmdCustomerSearch.TabIndex = 17
        Me.cmdCustomerSearch.Text = "..."
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = true
        Me.lblCustomer.Location = New System.Drawing.Point(358, 54)
        Me.lblCustomer.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(170, 26)
        Me.lblCustomer.TabIndex = 19
        Me.lblCustomer.Text = "Nombre Cliente:"
        '
        'txtCustomerName
        '
        Me.txtCustomerName.Location = New System.Drawing.Point(364, 90)
        Me.txtCustomerName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtCustomerName.Name = "txtCustomerName"
        Me.txtCustomerName.ReadOnly = true
        Me.txtCustomerName.Size = New System.Drawing.Size(481, 32)
        Me.txtCustomerName.TabIndex = 18
        Me.txtCustomerName.TabStop = false
        '
        'txtIdentification
        '
        Me.txtIdentification.Location = New System.Drawing.Point(35, 90)
        Me.txtIdentification.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtIdentification.MaxLength = 20
        Me.txtIdentification.Name = "txtIdentification"
        Me.txtIdentification.Size = New System.Drawing.Size(221, 32)
        Me.txtIdentification.TabIndex = 16
        '
        'CustomerFEE
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabConfigurarFEE)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "CustomerFEE"
        Me.Controls.SetChildIndex(Me.tabConfigurarFEE, 0)
        Me.tabConfigurarFEE.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdCustomerFee,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private objParameters As Collection
        Public objCustomer As Customer.clsCustomer
        Dim dvFeeNal As DataView, dvFeeInt As DataView
        Dim mintID As Integer
        Dim mintCustomerID As Integer
        Private mintRowCount As Integer

        Dim intFeeNalPrev As Integer
        Dim intFeeIntNalPrev As Integer
        Dim intFeeNalPost As Integer
        Dim intFeeIntNalPost As Integer
        Dim strFeeNalPrev As String
        Dim strFeeIntNalPrev As String
        Dim strFeeNalPost As String
        Dim strFeeIntNalPost As String
        Public Event Desechar(ByVal TagID As Integer)
        Private Sub CustomerFEE_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            Call gTlbSaveToolBarState(Me.Name)
            Me.tabDetail.Enabled = False
            Call loadFEE()
            Call ListFeeGrilla()

        End Sub

        Public Sub loadFEE()

            Dim objFee As FeeCliente.clsFeeCliente
            Dim dsLoadFee As DataSet
            'Variables Subproducto fee Nacional/Internacional
            Dim intIdNacional As Integer
            Dim intIdInternacional As Integer
            intIdNacional = 27
            intIdInternacional = 28

            Try
                objFee = New FeeCliente.clsFeeCliente

                With objFee
                    .UdlFileName = gstrBackOfficeUDLName
                    dsLoadFee = .LoadFee
                End With

                'Inicio - Agregando la opcion seleccione a los combos
                Dim dtDataTable As DataTable
                Dim dtDataTable2 As DataTable
                Dim dcDataColumn As DataColumn
                Dim drRow As DataRow
                Dim intIndex As Integer

                dtDataTable = New DataTable()
                dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
                dcDataColumn.ReadOnly = False
                dtDataTable.Columns.Add(dcDataColumn)
                dcDataColumn = New DataColumn("Description", System.Type.GetType("System.String"))
                dcDataColumn.ReadOnly = False
                dtDataTable.Columns.Add(dcDataColumn)
                dcDataColumn = Nothing

                If dsLoadFee.Tables(0).Rows.Count > 1 Then
                    drRow = dtDataTable.NewRow
                    drRow("ID") = 0
                    drRow("Description") = "Seleccione..."
                    dtDataTable.Rows.Add(drRow)
                End If

                dtDataTable2 = New DataTable()
                dtDataTable2 = dtDataTable.Copy

                dvFeeNal = New DataView(dsLoadFee.Tables(0), "SubProductTypeID = " & intIdNacional.ToString, "Description ASC", DataViewRowState.CurrentRows)
                dvFeeInt = New DataView(dsLoadFee.Tables(0), "SubProductTypeID = " & intIdInternacional.ToString, "Description ASC", DataViewRowState.CurrentRows)

                For intIndex = 0 To dvFeeNal.Count - 1
                    drRow = dtDataTable.NewRow
                    drRow("ID") = dvFeeNal.Item(intIndex).Item("ID")
                    drRow("Description") = dvFeeNal.Item(intIndex).Item("Description")
                    dtDataTable.Rows.Add(drRow)
                Next

                Me.cboFeeNal.DataSource = dtDataTable
                Me.cboFeeNal.DisplayMember = "Description"
                Me.cboFeeNal.ValueMember = "ID"
                Me.cboFeeNal.SelectedValue = 0

                For intIndex = 0 To dvFeeInt.Count - 1
                    drRow = dtDataTable2.NewRow
                    drRow("ID") = dvFeeInt.Item(intIndex).Item("ID")
                    drRow("Description") = dvFeeInt.Item(intIndex).Item("Description")
                    dtDataTable2.Rows.Add(drRow)
                Next

                Me.cboFeeInt.DataSource = dtDataTable2
                Me.cboFeeInt.DisplayMember = "Description"
                Me.cboFeeInt.ValueMember = "ID"
                Me.cboFeeInt.SelectedValue = 0
                'Fin - Agregando la opcion seleccione a los combos

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objFee = Nothing
            End Try

        End Sub

        Public Sub loadSelectedFEE()

            Dim objFee As FeeCliente.clsFeeCliente
            Dim dsLoadFee As DataSet
            'Variables Subproducto fee Nacional/Internacional
            Dim intIdNacional As Integer
            Dim intIdInternacional As Integer
            intIdNacional = 27
            intIdInternacional = 28

            Try
                objFee = New FeeCliente.clsFeeCliente

                With objFee
                    .UdlFileName = gstrBackOfficeUDLName
                    dsLoadFee = .LoadFee
                End With

                'Sin la opcion seleccione en los combos
                If dsLoadFee.Tables(0).Rows.Count > 0 Then
                    'dvFeeNal = New DataView(dsLoadFee.Tables(0), "SubProductTypeID = 27", "Description ASC", DataViewRowState.CurrentRows)
                    dvFeeNal = New DataView(dsLoadFee.Tables(0), "SubProductTypeID = " & intIdNacional.ToString, "Description ASC", DataViewRowState.CurrentRows)
                    cboFeeNal.DataSource = dvFeeNal
                    cboFeeNal.DisplayMember = "Description"
                    cboFeeNal.ValueMember = "ID"
                    'dvFeeInt = New DataView(dsLoadFee.Tables(0), "SubProductTypeID = 28", "Description ASC", DataViewRowState.CurrentRows)
                    dvFeeInt = New DataView(dsLoadFee.Tables(0), "SubProductTypeID = " & intIdInternacional.ToString, "Description ASC", DataViewRowState.CurrentRows)
                    cboFeeInt.DataSource = dvFeeInt
                    cboFeeInt.DisplayMember = "Description"
                    cboFeeInt.ValueMember = "ID"
                Else
                    MessageBox.Show("Revise la configuración del Producto Fee", "Configuración del Fee", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objFee = Nothing
            End Try

        End Sub

        Public Sub ListFeeGrilla()

            Dim objFee As FeeCliente.clsFeeCliente
            Dim dsListFee As DataSet

            Try
                objFee = New FeeCliente.clsFeeCliente

                With objFee
                    .UdlFileName = gstrBackOfficeUDLName
                    dsListFee = .List
                End With

                If dsListFee.Tables(0).Rows.Count > 0 Then
                    mintRowCount = dsListFee.Tables(0).Rows.Count - 1
                    Me.grdCustomerFee.DataSource = dsListFee.Tables(0)
                    Me.grdCustomerFee.TableStyles(0).MappingName = dsListFee.Tables(0).TableName
                    Me.grdCustomerFee.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                    Me.grdCustomerFee.TableStyles(0).GridColumnStyles(1).MappingName = "CustomerID"
                    Me.grdCustomerFee.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                    Me.grdCustomerFee.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"
                    Me.grdCustomerFee.TableStyles(0).GridColumnStyles(4).MappingName = "FeeNal"
                    Me.grdCustomerFee.TableStyles(0).GridColumnStyles(5).MappingName = "FeeInt"
                    'Else
                    '    MessageBox.Show("Revise la configuración del Producto Fee", "Configuración del Fee", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objFee = Nothing
            End Try

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdCustomerFee)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdCustomerFee)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdCustomerFee, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdCustomerFee, mintRowCount)
                    Call EditItem()
                Case 4 ' Buscar
                    Call SearchItem()
                Case 5 'Nuevo
                    Call NewItem()
                    Me.txtIdentification.Enabled = True
                    Me.cmdCustomerSearch.Enabled = True
                    'Me.cboFeeNal.SelectedIndex = 0
                    'Me.cboFeeInt.SelectedIndex = 0
                Case 6 'Editar
                    If grdCustomerFee.VisibleRowCount > 0 Then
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
                        Me.tabConfigurarFEE.SelectedTab = Me.tabDetail
                        Me.txtIdentification.Enabled = False
                        Me.cmdCustomerSearch.Enabled = False
                        Me.cboFeeNal.Enabled = True
                        Me.cboFeeInt.Enabled = True
                    End If

                Case 7 'Grabar
                    Call SaveItem()
                    'Me.tabDetail.Enabled = False
                    'Me.tabConfigurarFEE.SelectedTab = Me.tabList
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)


                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.tabConfigurarFEE.SelectedTab = Me.tabList
                Case 9 'Borrar
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            RemoveHandler tabConfigurarFEE.SelectedIndexChanged, AddressOf tabConfigurarFEE_SelectedIndexChanged
            Me.tabConfigurarFEE.SelectedTab = Me.tabDetail
            AddHandler tabConfigurarFEE.SelectedIndexChanged, AddressOf tabConfigurarFEE_SelectedIndexChanged
            'Me.tabConfigurarFEE.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True
            mintID = 0

            Call loadFEE()
            Me.cboFeeNal.Enabled = True
            Me.cboFeeInt.Enabled = True
            Me.cboFeeNal.SelectedValue = 0
            Me.cboFeeInt.SelectedValue = 0

            Call limpiar()

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)

        End Sub

        Public Sub limpiar()

            txtIdentification.Text = ""
            txtCustomerName.Text = ""
            txtCustomerName.Tag = ""

        End Sub

        Private Sub SaveItem()

            If checkDataOK() Then

                Dim fechaCustomerFEE As Date
                Dim objFee As FeeCliente.clsFeeCliente
                fechaCustomerFEE = System.DateTime.Now

                Try

                    If mintID <> 0 Then
                        If intFeeNalPrev <> Me.cboFeeNal.SelectedValue Then
                            intFeeNalPost = Me.cboFeeNal.SelectedValue
                            strFeeNalPost = Me.cboFeeNal.Text
                        Else
                            intFeeNalPost = intFeeNalPrev
                            strFeeNalPost = strFeeNalPrev
                        End If
                        If intFeeIntNalPrev <> Me.cboFeeInt.SelectedValue Then
                            intFeeIntNalPost = Me.cboFeeInt.SelectedValue
                            strFeeIntNalPost = Me.cboFeeInt.Text
                        Else
                            intFeeIntNalPost = intFeeIntNalPrev
                            strFeeIntNalPost = strFeeIntNalPrev
                        End If
                    Else
                        intFeeNalPost = Me.cboFeeNal.SelectedValue
                        strFeeNalPost = Me.cboFeeNal.Text
                        intFeeIntNalPost = Me.cboFeeInt.SelectedValue
                        strFeeIntNalPost = Me.cboFeeInt.Text
                    End If

                    objFee = New FeeCliente.clsFeeCliente
                    objFee.ID = mintID
                    objFee.UdlFileName = gstrBackOfficeUDLName
                    objFee.CustomerID = txtCustomerName.Tag
                    objFee.DocumentNumber = txtIdentification.Text
                    objFee.FeeNal = cboFeeNal.SelectedValue
                    objFee.FeeInt = cboFeeInt.SelectedValue
                    objFee.DateFee = fechaCustomerFEE

                    objFee.IdFeeNalPrev = intFeeNalPrev
                    objFee.IdFeeIntNalPrev = intFeeIntNalPrev
                    objFee.IdFeeNalPost = intFeeNalPost
                    objFee.IdFeeIntNalPost = intFeeIntNalPost

                    objFee.FeeNalPrev = strFeeNalPrev
                    objFee.FeeIntNalPrev = strFeeIntNalPrev
                    objFee.FeeNalPost = strFeeNalPost
                    objFee.FeeIntNalPost = strFeeIntNalPost

                    If objFee.SaveItem(gstrUsuario) Then
                        MessageBox.Show("Asignación de Fee exitosa", "Configuración del Fee", MessageBoxButtons.OK)
                    End If

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call ListFeeGrilla()

                    Me.tabDetail.Enabled = False
                    Me.tabConfigurarFEE.SelectedTab = Me.tabList

                Catch ex As Exception
                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                    MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    objFee = Nothing
                End Try
            End If
        End Sub

        Public Function checkDataOK() As Boolean

            If txtCustomerName.Text = "" Then
                MessageBox.Show("Debe seleccionar un Cliente", "Configuración del Fee", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
                Exit Function
            End If

            If dvFeeNal Is Nothing Then
                MessageBox.Show("Verifique que existan Subproductos asociados a Fee Nacional", "Configuración del Fee", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
                Exit Function
            End If

            If dvFeeInt Is Nothing Then
                MessageBox.Show("Verifique que existan Subproductos asociados a Fee Internacional", "Configuración del Fee", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
                Exit Function
            End If

            If cboFeeNal.SelectedValue = 0 Then
                MessageBox.Show("Seleccione el Fee Nacional del Cliente", "Configuración del Fee", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
                Exit Function
            End If

            If cboFeeInt.SelectedValue = 0 Then
                MessageBox.Show("Seleccione el Fee Internacional del Cliente", "Configuración del Fee", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
                Exit Function
            End If

            Return True

        End Function

        Private Sub cmdCustomerSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCustomerSearch.Click
            Dim objFormSearchCustomer As frmCustomerSearch
            objFormSearchCustomer = New frmCustomerSearch
            objFormSearchCustomer.ThirdPartyTypeID = 1
            objFormSearchCustomer.LastName = True
            objFormSearchCustomer.ShowDialog()

            If objFormSearchCustomer.OK = True Then
                objCustomer = objFormSearchCustomer.Customer
                Me.txtCustomerName.Text = objFormSearchCustomer.ThirdPartyName
                Me.txtCustomerName.Tag = objFormSearchCustomer.CustomerID
                Me.txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber

                Dim objFee As FeeCliente.clsFeeCliente
                objFee = New FeeCliente.clsFeeCliente
                objFee.UdlFileName = gstrBackOfficeUDLName
                objFee.CustomerID = txtCustomerName.Tag
                Try
                    If objFee.LoadCustomerFee() Then
                        Call loadSelectedFEE()
                        Me.cboFeeNal.SelectedValue = objFee.FeeNal
                        Me.cboFeeInt.SelectedValue = objFee.FeeInt
                        mintID = 1 'se setea de 0 a 1 porque el cliente tiene fee configurado.
                    End If
                Catch ex As Exception
                    Call loadFEE()
                    cboFeeNal.SelectedValue = 0
                    cboFeeInt.SelectedValue = 0
                End Try

                intFeeNalPrev = Me.cboFeeNal.SelectedValue
                strFeeNalPrev = Me.cboFeeNal.Text
                intFeeIntNalPrev = Me.cboFeeInt.SelectedValue
                strFeeIntNalPrev = Me.cboFeeInt.Text

            Else
                Me.txtCustomerName.Text = ""
                Me.txtCustomerName.Tag = ""
            End If
            objCustomer = Nothing
            objFormSearchCustomer = Nothing

        End Sub


        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam As SqlClient.SqlParameter
            oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function


        Private Sub SearchItem()

            Dim objForm As New CustomerFeeSearch

            objForm.ShowDialog()
            If objForm.DialogResult = DialogResult.OK Then
                If Not IsNothing(objForm.dsCustomer) Then
                    mintRowCount = objForm.dsCustomer.Tables(0).Rows.Count - 1
                    Me.grdCustomerFee.DataSource = objForm.dsCustomer.Tables(0)
                    Me.grdCustomerFee.TableStyles(0).MappingName = objForm.dsCustomer.Tables(0).TableName
                    Me.grdCustomerFee.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                    Me.grdCustomerFee.TableStyles(0).GridColumnStyles(1).MappingName = "CustomerID"
                    Me.grdCustomerFee.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                    Me.grdCustomerFee.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"
                    Me.grdCustomerFee.TableStyles(0).GridColumnStyles(4).MappingName = "FeeNal"
                    Me.grdCustomerFee.TableStyles(0).GridColumnStyles(5).MappingName = "FeeInt"
                    objForm = Nothing
                Else
                    MessageBox.Show("No se encontro ningun registro que cumpla con la condición solicitada", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
        End Sub

        Private Sub EditItem()
            Dim objFee As FeeCliente.clsFeeCliente

            mintID = Me.grdCustomerFee.Item(Me.grdCustomerFee.CurrentCell.RowNumber, 0)
            mintCustomerID = Me.grdCustomerFee.Item(Me.grdCustomerFee.CurrentCell.RowNumber, 1)

            Try
                Call loadSelectedFEE()
                objFee = New FeeCliente.clsFeeCliente
                objFee.UdlFileName = gstrBackOfficeUDLName
                objFee.ID = mintID
                objFee.CustomerID = mintCustomerID
                objFee.LoadCustomerFee()
                Me.txtIdentification.Text = objFee.DocumentNumber
                Me.txtCustomerName.Text = Trim(objFee.Nombre) & " " & Trim(objFee.Apellido)
                Me.txtCustomerName.Tag = objFee.CustomerID
                Me.cboFeeNal.SelectedValue = objFee.FeeNal
                Me.cboFeeInt.SelectedValue = objFee.FeeInt
                Me.txtIdentification.Enabled = False
                Me.cmdCustomerSearch.Enabled = False
                'Me.cboFeeNal.Enabled = True
                'Me.cboFeeInt.Enabled = True

                'Para saber los campos que se modificaron y almacenarlos para enviarlos al log
                intFeeNalPrev = Me.cboFeeNal.SelectedValue
                strFeeNalPrev = Me.cboFeeNal.Text
                intFeeIntNalPrev = Me.cboFeeInt.SelectedValue
                strFeeIntNalPrev = Me.cboFeeInt.Text

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objFee = Nothing
            End Try

        End Sub


        Private Sub tabConfigurarFEE_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabConfigurarFEE.SelectedIndexChanged
            If Me.tabConfigurarFEE.SelectedTab Is Me.tabDetail Then
                If Not Me.grdCustomerFee.DataSource Is Nothing Then
                    If Me.grdCustomerFee.DataSource.Rows.Count > 0 Then
                        Call EditItem()
                        Me.cboFeeNal.Enabled = False
                        Me.cboFeeInt.Enabled = False
                    End If
                End If
            Else
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            End If

        End Sub

        Private Sub tabDetail_Click(sender As System.Object, e As System.EventArgs) Handles tabDetail.Click

        End Sub
    End Class
End Namespace

