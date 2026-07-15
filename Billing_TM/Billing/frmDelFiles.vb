Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.Xml.Linq
Imports System.Linq
Imports System.Collections
Namespace Billing_IO
    Public Class frmDelFiles
        Inherits IntegraMenuUserC.ucIntegraBase


        Private oParams As Collection
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridBoolColumn1 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents btnMarcar As IntegraMenuUserC.uscIntegraBoton
        Public Event Desechar(ByVal TagID As Integer)
        Private mintTipo As TipoBusqueda
        Friend WithEvents btnDesmarcar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents pgbBar As System.Windows.Forms.ProgressBar
        Private dsGrid As DataSet
        Public Enum TipoBusqueda
            Todos
            Cliente
        End Enum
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

        Friend WithEvents tbcFATrace As System.Windows.Forms.TabControl
        Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
        Friend WithEvents grdTrazaLog As System.Windows.Forms.DataGrid
        Friend WithEvents pnlDElFiles1 As System.Windows.Forms.Panel
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents dteFechaIni As System.Windows.Forms.DateTimePicker
        Friend WithEvents dteFechaFin As System.Windows.Forms.DateTimePicker
        Friend WithEvents gpbCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents txtPhone As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents lblAddress As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents cmdCustomerSearch As System.Windows.Forms.Button
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents txtAddress As System.Windows.Forms.TextBox
        Friend WithEvents rdbCliente As System.Windows.Forms.RadioButton
        Friend WithEvents rdbTodos As System.Windows.Forms.RadioButton
        Friend WithEvents pnlCliente As System.Windows.Forms.Panel
        Friend WithEvents pnlDelfiles4 As System.Windows.Forms.Panel
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDelFiles))
        Me.tbcFATrace = New System.Windows.Forms.TabControl()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.pnlDelfiles4 = New System.Windows.Forms.Panel()
        Me.grdTrazaLog = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridBoolColumn1 = New System.Windows.Forms.DataGridBoolColumn()
        Me.pnlDElFiles1 = New System.Windows.Forms.Panel()
        Me.pgbBar = New System.Windows.Forms.ProgressBar()
        Me.btnDesmarcar = New IntegraMenuUserC.uscIntegraBoton()
        Me.btnMarcar = New IntegraMenuUserC.uscIntegraBoton()
        Me.gpbCustomer = New System.Windows.Forms.GroupBox()
        Me.rdbCliente = New System.Windows.Forms.RadioButton()
        Me.rdbTodos = New System.Windows.Forms.RadioButton()
        Me.pnlCliente = New System.Windows.Forms.Panel()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.txtPhone = New System.Windows.Forms.TextBox()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.txtIdentification = New System.Windows.Forms.TextBox()
        Me.lblAddress = New IntegraMenuUserC.uscLabel()
        Me.txtCustomer = New System.Windows.Forms.TextBox()
        Me.lblCustomer = New IntegraMenuUserC.uscLabel()
        Me.cmdCustomerSearch = New System.Windows.Forms.Button()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.dteFechaIni = New System.Windows.Forms.DateTimePicker()
        Me.dteFechaFin = New System.Windows.Forms.DateTimePicker()
        Me.tbcFATrace.SuspendLayout
        Me.TabPage3.SuspendLayout
        Me.pnlDelfiles4.SuspendLayout
        CType(Me.grdTrazaLog,System.ComponentModel.ISupportInitialize).BeginInit
        Me.pnlDElFiles1.SuspendLayout
        Me.gpbCustomer.SuspendLayout
        Me.pnlCliente.SuspendLayout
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
        'tbcFATrace
        '
        Me.tbcFATrace.Controls.Add(Me.TabPage3)
        Me.tbcFATrace.Location = New System.Drawing.Point(0, 58)
        Me.tbcFATrace.Name = "tbcFATrace"
        Me.tbcFATrace.SelectedIndex = 0
        Me.tbcFATrace.Size = New System.Drawing.Size(1058, 547)
        Me.tbcFATrace.TabIndex = 2
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.pnlDelfiles4)
        Me.TabPage3.Location = New System.Drawing.Point(4, 22)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(1050, 521)
        Me.TabPage3.TabIndex = 0
        Me.TabPage3.Text = "Expedientes a Eliminar"
        Me.TabPage3.UseVisualStyleBackColor = true
        '
        'pnlDelfiles4
        '
        Me.pnlDelfiles4.Controls.Add(Me.grdTrazaLog)
        Me.pnlDelfiles4.Controls.Add(Me.pnlDElFiles1)
        Me.pnlDelfiles4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDelfiles4.Location = New System.Drawing.Point(3, 3)
        Me.pnlDelfiles4.Name = "pnlDelfiles4"
        Me.pnlDelfiles4.Size = New System.Drawing.Size(1044, 515)
        Me.pnlDelfiles4.TabIndex = 1
        '
        'grdTrazaLog
        '
        Me.grdTrazaLog.DataMember = ""
        Me.grdTrazaLog.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdTrazaLog.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdTrazaLog.Location = New System.Drawing.Point(0, 149)
        Me.grdTrazaLog.Name = "grdTrazaLog"
        Me.grdTrazaLog.Size = New System.Drawing.Size(1044, 366)
        Me.grdTrazaLog.TabIndex = 1
        Me.grdTrazaLog.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdTrazaLog
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridBoolColumn1})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "Consecutivo"
        Me.DataGridTextBoxColumn1.Width = 75
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "NroTkt"
        Me.DataGridTextBoxColumn2.Width = 75
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Fecha Creación"
        Me.DataGridTextBoxColumn3.Width = 75
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Cliente"
        Me.DataGridTextBoxColumn4.Width = 75
        '
        'DataGridBoolColumn1
        '
        Me.DataGridBoolColumn1.HeaderText = "Eliminar"
        Me.DataGridBoolColumn1.Width = 75
        '
        'pnlDElFiles1
        '
        Me.pnlDElFiles1.Controls.Add(Me.pgbBar)
        Me.pnlDElFiles1.Controls.Add(Me.btnDesmarcar)
        Me.pnlDElFiles1.Controls.Add(Me.btnMarcar)
        Me.pnlDElFiles1.Controls.Add(Me.gpbCustomer)
        Me.pnlDElFiles1.Controls.Add(Me.Label2)
        Me.pnlDElFiles1.Controls.Add(Me.Label3)
        Me.pnlDElFiles1.Controls.Add(Me.dteFechaIni)
        Me.pnlDElFiles1.Controls.Add(Me.dteFechaFin)
        Me.pnlDElFiles1.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlDElFiles1.Location = New System.Drawing.Point(0, 0)
        Me.pnlDElFiles1.Name = "pnlDElFiles1"
        Me.pnlDElFiles1.Size = New System.Drawing.Size(1044, 149)
        Me.pnlDElFiles1.TabIndex = 0
        '
        'pgbBar
        '
        Me.pgbBar.Location = New System.Drawing.Point(353, 123)
        Me.pgbBar.Name = "pgbBar"
        Me.pgbBar.Size = New System.Drawing.Size(673, 15)
        Me.pgbBar.TabIndex = 31
        Me.pgbBar.Visible = false
        '
        'btnDesmarcar
        '
        Me.btnDesmarcar.Location = New System.Drawing.Point(239, 120)
        Me.btnDesmarcar.Name = "btnDesmarcar"
        Me.btnDesmarcar.Size = New System.Drawing.Size(107, 23)
        Me.btnDesmarcar.TabIndex = 30
        Me.btnDesmarcar.Text = "Desmarcar Todos"
        Me.btnDesmarcar.UseVisualStyleBackColor = true
        '
        'btnMarcar
        '
        Me.btnMarcar.Location = New System.Drawing.Point(239, 120)
        Me.btnMarcar.Name = "btnMarcar"
        Me.btnMarcar.Size = New System.Drawing.Size(107, 23)
        Me.btnMarcar.TabIndex = 29
        Me.btnMarcar.Text = "Marcar Todos"
        Me.btnMarcar.UseVisualStyleBackColor = true
        '
        'gpbCustomer
        '
        Me.gpbCustomer.Controls.Add(Me.rdbCliente)
        Me.gpbCustomer.Controls.Add(Me.rdbTodos)
        Me.gpbCustomer.Controls.Add(Me.pnlCliente)
        Me.gpbCustomer.Dock = System.Windows.Forms.DockStyle.Top
        Me.gpbCustomer.Location = New System.Drawing.Point(0, 0)
        Me.gpbCustomer.Name = "gpbCustomer"
        Me.gpbCustomer.Size = New System.Drawing.Size(1044, 100)
        Me.gpbCustomer.TabIndex = 27
        Me.gpbCustomer.TabStop = false
        Me.gpbCustomer.Text = "Datos del Cliente"
        '
        'rdbCliente
        '
        Me.rdbCliente.AutoSize = true
        Me.rdbCliente.Location = New System.Drawing.Point(70, 25)
        Me.rdbCliente.Name = "rdbCliente"
        Me.rdbCliente.Size = New System.Drawing.Size(74, 17)
        Me.rdbCliente.TabIndex = 19
        Me.rdbCliente.Text = "Un Cliente"
        Me.rdbCliente.UseVisualStyleBackColor = true
        '
        'rdbTodos
        '
        Me.rdbTodos.AutoSize = true
        Me.rdbTodos.Checked = true
        Me.rdbTodos.Location = New System.Drawing.Point(9, 25)
        Me.rdbTodos.Name = "rdbTodos"
        Me.rdbTodos.Size = New System.Drawing.Size(55, 17)
        Me.rdbTodos.TabIndex = 19
        Me.rdbTodos.TabStop = true
        Me.rdbTodos.Text = "Todos"
        Me.rdbTodos.UseVisualStyleBackColor = true
        '
        'pnlCliente
        '
        Me.pnlCliente.Controls.Add(Me.Label5)
        Me.pnlCliente.Controls.Add(Me.txtPhone)
        Me.pnlCliente.Controls.Add(Me.txtAddress)
        Me.pnlCliente.Controls.Add(Me.Label4)
        Me.pnlCliente.Controls.Add(Me.txtIdentification)
        Me.pnlCliente.Controls.Add(Me.lblAddress)
        Me.pnlCliente.Controls.Add(Me.txtCustomer)
        Me.pnlCliente.Controls.Add(Me.lblCustomer)
        Me.pnlCliente.Controls.Add(Me.cmdCustomerSearch)
        Me.pnlCliente.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlCliente.Enabled = false
        Me.pnlCliente.Location = New System.Drawing.Point(3, 50)
        Me.pnlCliente.Name = "pnlCliente"
        Me.pnlCliente.Size = New System.Drawing.Size(1038, 47)
        Me.pnlCliente.TabIndex = 18
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(3, 6)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(73, 13)
        Me.Label5.TabIndex = 15
        Me.Label5.Text = "Identificación:"
        '
        'txtPhone
        '
        Me.txtPhone.Location = New System.Drawing.Point(483, 22)
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.ReadOnly = true
        Me.txtPhone.Size = New System.Drawing.Size(100, 20)
        Me.txtPhone.TabIndex = 5
        '
        'txtAddress
        '
        Me.txtAddress.Location = New System.Drawing.Point(347, 22)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.ReadOnly = true
        Me.txtAddress.Size = New System.Drawing.Size(120, 20)
        Me.txtAddress.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(483, 6)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(52, 13)
        Me.Label4.TabIndex = 17
        Me.Label4.Text = "Telefono:"
        '
        'txtIdentification
        '
        Me.txtIdentification.Location = New System.Drawing.Point(3, 22)
        Me.txtIdentification.Name = "txtIdentification"
        Me.txtIdentification.Size = New System.Drawing.Size(104, 20)
        Me.txtIdentification.TabIndex = 1
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = true
        Me.lblAddress.Location = New System.Drawing.Point(347, 6)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(55, 13)
        Me.lblAddress.TabIndex = 16
        Me.lblAddress.Text = "Dirección:"
        '
        'txtCustomer
        '
        Me.txtCustomer.Location = New System.Drawing.Point(155, 22)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.ReadOnly = true
        Me.txtCustomer.Size = New System.Drawing.Size(168, 20)
        Me.txtCustomer.TabIndex = 3
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = true
        Me.lblCustomer.Location = New System.Drawing.Point(155, 6)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(82, 13)
        Me.lblCustomer.TabIndex = 7
        Me.lblCustomer.Text = "Nombre Cliente:"
        '
        'cmdCustomerSearch
        '
        Me.cmdCustomerSearch.Location = New System.Drawing.Point(113, 22)
        Me.cmdCustomerSearch.Name = "cmdCustomerSearch"
        Me.cmdCustomerSearch.Size = New System.Drawing.Size(24, 21)
        Me.cmdCustomerSearch.TabIndex = 2
        Me.cmdCustomerSearch.Text = "..."
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(103, 107)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(59, 13)
        Me.Label2.TabIndex = 17
        Me.Label2.Text = "Fecha final"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(5, 107)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 13)
        Me.Label3.TabIndex = 18
        Me.Label3.Text = "Fecha Inicial"
        '
        'dteFechaIni
        '
        Me.dteFechaIni.CustomFormat = "dd/MM/yyyy"
        Me.dteFechaIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dteFechaIni.Location = New System.Drawing.Point(8, 127)
        Me.dteFechaIni.Name = "dteFechaIni"
        Me.dteFechaIni.Size = New System.Drawing.Size(88, 20)
        Me.dteFechaIni.TabIndex = 15
        '
        'dteFechaFin
        '
        Me.dteFechaFin.CustomFormat = "dd/MM/yyyy"
        Me.dteFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dteFechaFin.Location = New System.Drawing.Point(106, 127)
        Me.dteFechaFin.Name = "dteFechaFin"
        Me.dteFechaFin.RightToLeftLayout = true
        Me.dteFechaFin.Size = New System.Drawing.Size(88, 20)
        Me.dteFechaFin.TabIndex = 16
        '
        'frmDelFiles
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScroll = true
        Me.Controls.Add(Me.tbcFATrace)
        Me.Name = "frmDelFiles"
        Me.Size = New System.Drawing.Size(1061, 614)
        Me.Controls.SetChildIndex(Me.tbcFATrace, 0)
        Me.tbcFATrace.ResumeLayout(false)
        Me.TabPage3.ResumeLayout(false)
        Me.pnlDelfiles4.ResumeLayout(false)
        CType(Me.grdTrazaLog,System.ComponentModel.ISupportInitialize).EndInit
        Me.pnlDElFiles1.ResumeLayout(false)
        Me.pnlDElFiles1.PerformLayout
        Me.gpbCustomer.ResumeLayout(false)
        Me.gpbCustomer.PerformLayout
        Me.pnlCliente.ResumeLayout(false)
        Me.pnlCliente.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

#Region "Variable"
        Private mintRowCount As Integer
        Private mintReferenceID As Integer
        Private dsInvoice As DataSet
        Private dsInvoiceC As DataSet
        Private MontoLetras As String
        Private oReference As Billing.clsReference
        Public Event MostrarFacturas(ByVal FileIds As ArrayList, ByVal strCustomerDoc As String)
        Private mstrUser As String
        Private objCustomer As Customer.clsCustomer
        Public Property User As String
            Get
                Return mstrUser
            End Get
            Set(value As String)
                mstrUser = value
            End Set
        End Property

#End Region

        Private Sub frmFAManagement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


            gTlbActivateButton(enButtons.FirstButton)
            gTlbActivateButton(enButtons.LastButton)
            gTlbActivateButton(enButtons.PreviousButton)
            gTlbActivateButton(enButtons.SearchButton)
            gTlbActivateButton(enButtons.NextButton)
            gTlbActivateButton(enButtons.EditButton)
            gTlbActivateButton(enButtons.DeleteButton)
            gTlbActivateButton(enButtons.CloseButton)

            gTlbDeActivateButton(enButtons.UndoButton)
            gTlbDeActivateButton(enButtons.SaveButton)
            gTlbDeActivateButton(enButtons.NewButton)

            gTlbSaveToolBarState(Me.Name)
            oReference = New Billing.clsReference
            oReference.UdlFileName = gstrBackOfficeUDLName
            oReference.TravelAgencyBranchId = gintTravelAgencyBranchID





            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation


            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "SP_LIST_SALES_AGENT_EMPLOYEES_forDoc"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            oParams = New Collection
            'AddParameter("@TRAVELAGENCYBRANCHID", gintTravelAgencyBranchID, DbType.Int64)


            If objDb.ExecuteSP(oParams) Then
                'cboAgent.DataSource = objDb.Dataset.Tables(0)
                'cboAgent.ValueMember = "ID"
                'cboAgent.DisplayMember = "NAME"
            End If




            oReference = New Billing.clsReference
            oReference.UdlFileName = "BackOffice.udl"
            oReference.TravelAgencyBranchId = gintTravelAgencyBranchID


        End Sub


        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)

        End Function
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    'Call gFirstitem(Me.grdListReference)
                    'Call EditItem()
                Case 1 'Anterior
                    ' Call gPrevItem(Me.grdListReference)
                    ' Call EditItem()
                Case 2 'Siguiente
                    '  Call gNextItem(Me.grdListReference, mintRowCount)
                    ' Call EditItem()
                Case 3 'Ultimo
                    '    Call gLastItem(Me.grdListReference, mintRowCount)
                    ' Call EditItem()
                Case 4 ' Buscar
                    Me.Search()
                Case 5 'Nuevo

                Case 6 'Editar
                    '  Call EditItem()


                Case 7 'Grabar
                    ' Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    'Call gTlbDeActivateButton(General.enButtons.UndoButton)
                    'Call gTlbActivateButton(General.enButtons.EditButton)
                    'Call gTlbActivateButton(General.enButtons.SearchButton)
                    'Call gTlbActivateButton(General.enButtons.DeleteButton)

                    'Call gTlbSaveToolBarState(Me.Name)

                    'Me.TabPage2.Enabled = False

                    'Me.tabReferebce.SelectedTab = Me.TabPage1
                Case 9 'Borrar
                    Delete()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
        Private Sub Search()
            Me.Cursor = Cursors.WaitCursor
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "SP_ListFilestoDelete"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            oParams = New Collection
            AddParameter("@FechaInicial", Me.dteFechaIni.Value, DbType.Date)
            AddParameter("@FechaFinal", Me.dteFechaFin.Value, DbType.Date)

            Dim intCustomerID As Integer
            If Not IsNothing(objCustomer) Then
                intCustomerID = objCustomer.ID
            End If
            AddParameter("@CustomerID", IIf(mintTipo = TipoBusqueda.Todos, 0, intCustomerID), DbType.Int32)
            AddParameter("@Tipo", mintTipo, DbType.Int32)

            If objDb.ExecuteSP(oParams) Then
                dsGrid = objDb.Dataset
                grdTrazaLog.DataSource = dsGrid.Tables(0)
                Me.grdTrazaLog.DataSource = objDb.Dataset.Tables(0)
                Me.grdTrazaLog.TableStyles(0).MappingName = dsGrid.Tables(0).TableName
                Me.grdTrazaLog.TableStyles(0).GridColumnStyles(0).MappingName = "Consecutivo"
                Me.grdTrazaLog.TableStyles(0).GridColumnStyles(1).MappingName = "NroTkt"
                Me.grdTrazaLog.TableStyles(0).GridColumnStyles(2).MappingName = "FechaCreacion"
                Me.grdTrazaLog.TableStyles(0).GridColumnStyles(3).MappingName = "Cliente"
                Me.grdTrazaLog.TableStyles(0).GridColumnStyles(4).MappingName = "Eliminar"
            End If
            Me.Cursor = Cursors.Default
            Me.btnDesmarcar.Visible = True
            Me.btnMarcar.Visible = False


        End Sub
        Private Sub Delete()
            Me.grdTrazaLog.Update()
            Me.grdTrazaLog.Refresh()
            'Dim blnShowElie As Boolean = gcolPermission.Contains("BorraExp")
            Dim blnShowElie As Boolean = gcolPermission.Contains("mnuFilesDel")
            If blnShowElie Then
                Dim Result As Windows.Forms.DialogResult
                Result = MessageBox.Show("Esta seguro que desea Eliminar estos Expedientes" & vbNewLine & _
                "Este proceso no se puede reversar, Desea Continuar?", "Facturacion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                If Result = DialogResult.Yes Then
                    Dim workRow() As DataRow
                    Dim i As Integer
                    workRow = dsGrid.Tables(0).Select("Eliminar = True")
                    Me.pgbBar.Maximum = workRow.Length + 1
                    Me.pgbBar.Value = 0
                    Me.pgbBar.Visible = True
                    Dim intID As Integer
                    Dim intIndice As Integer
                    For i = 0 To workRow.GetLength(0) - 1
                        intID = Convert.ToInt32(workRow(i)("Consecutivo").ToString().Trim())
                        Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
                        objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
                        objDb.SPName = "SP_DeleteFiles"
                        objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                        oParams = New Collection
                        AddParameter("@Consecutivo", intID, DbType.Int32)

                        If objDb.ExecuteSP(oParams) Then
                            intIndice += 1
                            Me.pgbBar.Value += 1
                        End If

                    Next

                    If workRow.GetLength(0) = 0 Then
                        MessageBox.Show("No se tiene seleccionado ningun expediente")
                    Else

                        If intIndice = workRow.Length Then
                            MessageBox.Show("Expedientes eliminados con Exito")
                            Search()
                            Me.pgbBar.Visible = False
                        Else
                            MessageBox.Show("Ocurrió un error eliminando los expedientes")
                        End If
                    End If





                End If
            Else
                MessageBox.Show("No esta autorizado para eliminar Expedientes")
                Exit Sub
            End If
        End Sub

        Private Sub cmdCustomerSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCustomerSearch.Click
            objCustomer = New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            Const CUSTOMER As Integer = 1
            ofrmSearch.ThirdPartyTypeID = CUSTOMER
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                PopulateCustomer()
            End If
            ofrmSearch = Nothing
        End Sub
        Private Sub PopulateCustomer()
            txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
            txtCustomer.Text =  IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
            txtCustomer.Tag = objCustomer.ID
            txtAddress.Text = objCustomer.ThirdParty.Address
            txtPhone.Text = objCustomer.ThirdParty.PhoneNumber
        End Sub

        Private Sub rdbTodos_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rdbTodos.CheckedChanged
            If rdbTodos.Checked Then
                rdbCliente.Checked = False
                pnlCliente.Enabled = False
                mintTipo = TipoBusqueda.Todos
                txtCustomer.Text = String.Empty
                txtAddress.Text = String.Empty
                txtIdentification.Text = String.Empty
                txtPhone.Text = String.Empty
            End If
        End Sub

        Private Sub rdbCliente_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rdbCliente.CheckedChanged
            If rdbCliente.Checked Then
                rdbTodos.Checked = False
                pnlCliente.Enabled = True
                mintTipo = TipoBusqueda.Cliente
            End If
        End Sub

        Private Sub btnMarcar_Click(sender As System.Object, e As System.EventArgs) Handles btnMarcar.Click
            Dim row As DataRow
            If Not IsNothing(dsGrid) Then
                If dsGrid.Tables(0).Rows.Count > 0 Then
                    For Each row In dsGrid.Tables(0).Rows
                        row.Item("Eliminar") = True
                    Next
                    grdTrazaLog.Refresh()
                    Me.btnMarcar.Visible = False
                    Me.btnDesmarcar.Visible = True
                End If
            End If
        End Sub

        Private Sub btnDesmarcar_Click(sender As System.Object, e As System.EventArgs) Handles btnDesmarcar.Click
            Dim row As DataRow
            If Not IsNothing(dsGrid) Then
                If dsGrid.Tables(0).Rows.Count > 0 Then
                    For Each row In dsGrid.Tables(0).Rows
                        row.Item("Eliminar") = False
                    Next
                    grdTrazaLog.Refresh()
                    Me.btnMarcar.Visible = True
                    Me.btnDesmarcar.Visible = False
                End If
            End If
        End Sub



    End Class
End Namespace

