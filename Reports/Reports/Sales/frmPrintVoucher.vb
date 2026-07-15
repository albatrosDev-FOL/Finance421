Imports CrystalDecisions.CrystalReports.Engine
Imports System
Imports System.Drawing.Printing
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmPrintVoucher
        'Inherits IntegraMenuUserC.IntegraForm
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
        Friend WithEvents optInvoice As System.Windows.Forms.RadioButton
        Friend WithEvents optNumberVoucher As System.Windows.Forms.RadioButton
        Friend WithEvents txtSerie As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtNumber As System.Windows.Forms.TextBox
        Friend WithEvents txtInvoiceNumber As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdPrint As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdVouchers As System.Windows.Forms.DataGrid
        Friend WithEvents cboStateFormat As System.Windows.Forms.ComboBox
        Friend WithEvents lblformat As System.Windows.Forms.Label
        Friend WithEvents chkOriginal As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPrintVoucher))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblformat = New IntegraMenuUserC.uscLabel()
        Me.cboStateFormat = New System.Windows.Forms.ComboBox()
        Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton()
        Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.txtNumber = New System.Windows.Forms.TextBox()
        Me.txtSerie = New System.Windows.Forms.TextBox()
        Me.txtInvoiceNumber = New System.Windows.Forms.TextBox()
        Me.optNumberVoucher = New System.Windows.Forms.RadioButton()
        Me.optInvoice = New System.Windows.Forms.RadioButton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.grdVouchers = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.cmdPrint = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton()
        Me.chkOriginal = New System.Windows.Forms.CheckBox()
        Me.GroupBox1.SuspendLayout
        Me.GroupBox2.SuspendLayout
        CType(Me.grdVouchers,System.ComponentModel.ISupportInitialize).BeginInit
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
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblformat)
        Me.GroupBox1.Controls.Add(Me.cboStateFormat)
        Me.GroupBox1.Controls.Add(Me.cmdSearch)
        Me.GroupBox1.Controls.Add(Me.cboListTravelAgencyBranchs)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtNumber)
        Me.GroupBox1.Controls.Add(Me.txtSerie)
        Me.GroupBox1.Controls.Add(Me.txtInvoiceNumber)
        Me.GroupBox1.Controls.Add(Me.optNumberVoucher)
        Me.GroupBox1.Controls.Add(Me.optInvoice)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 55)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(507, 172)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'lblformat
        '
        Me.lblformat.AutoSize = true
        Me.lblformat.Location = New System.Drawing.Point(6, 54)
        Me.lblformat.Name = "lblformat"
        Me.lblformat.Size = New System.Drawing.Size(45, 13)
        Me.lblformat.TabIndex = 11
        Me.lblformat.Text = "Formato"
        '
        'cboStateFormat
        '
        Me.cboStateFormat.Location = New System.Drawing.Point(227, 54)
        Me.cboStateFormat.Name = "cboStateFormat"
        Me.cboStateFormat.Size = New System.Drawing.Size(212, 21)
        Me.cboStateFormat.TabIndex = 10
        '
        'cmdSearch
        '
        Me.cmdSearch.Location = New System.Drawing.Point(364, 144)
        Me.cmdSearch.Name = "cmdSearch"
        Me.cmdSearch.Size = New System.Drawing.Size(75, 21)
        Me.cmdSearch.TabIndex = 9
        Me.cmdSearch.Text = "Buscar"
        '
        'cboListTravelAgencyBranchs
        '
        Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListTravelAgencyBranchs.Enabled = false
        Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(227, 17)
        Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
        Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(212, 21)
        Me.cboListTravelAgencyBranchs.TabIndex = 8
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(6, 20)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(48, 13)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Sucursal"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(313, 120)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 13)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Numero"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(225, 120)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(31, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Serie"
        '
        'txtNumber
        '
        Me.txtNumber.Enabled = false
        Me.txtNumber.Location = New System.Drawing.Point(361, 118)
        Me.txtNumber.MaxLength = 10
        Me.txtNumber.Name = "txtNumber"
        Me.txtNumber.Size = New System.Drawing.Size(72, 20)
        Me.txtNumber.TabIndex = 4
        '
        'txtSerie
        '
        Me.txtSerie.Enabled = false
        Me.txtSerie.Location = New System.Drawing.Point(265, 118)
        Me.txtSerie.MaxLength = 4
        Me.txtSerie.Name = "txtSerie"
        Me.txtSerie.Size = New System.Drawing.Size(40, 20)
        Me.txtSerie.TabIndex = 3
        '
        'txtInvoiceNumber
        '
        Me.txtInvoiceNumber.Location = New System.Drawing.Point(227, 84)
        Me.txtInvoiceNumber.Name = "txtInvoiceNumber"
        Me.txtInvoiceNumber.Size = New System.Drawing.Size(212, 20)
        Me.txtInvoiceNumber.TabIndex = 2
        '
        'optNumberVoucher
        '
        Me.optNumberVoucher.AutoSize = true
        Me.optNumberVoucher.Location = New System.Drawing.Point(6, 105)
        Me.optNumberVoucher.Name = "optNumberVoucher"
        Me.optNumberVoucher.Size = New System.Drawing.Size(120, 17)
        Me.optNumberVoucher.TabIndex = 1
        Me.optNumberVoucher.Text = "Numero de Voucher"
        '
        'optInvoice
        '
        Me.optInvoice.AutoSize = true
        Me.optInvoice.Checked = true
        Me.optInvoice.Location = New System.Drawing.Point(9, 82)
        Me.optInvoice.Name = "optInvoice"
        Me.optInvoice.Size = New System.Drawing.Size(61, 17)
        Me.optInvoice.TabIndex = 0
        Me.optInvoice.TabStop = true
        Me.optInvoice.Text = "Factura"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.grdVouchers)
        Me.GroupBox2.Location = New System.Drawing.Point(3, 227)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(664, 193)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = false
        '
        'grdVouchers
        '
        Me.grdVouchers.DataMember = ""
        Me.grdVouchers.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdVouchers.Location = New System.Drawing.Point(8, 14)
        Me.grdVouchers.Name = "grdVouchers"
        Me.grdVouchers.ReadOnly = true
        Me.grdVouchers.Size = New System.Drawing.Size(648, 173)
        Me.grdVouchers.TabIndex = 0
        Me.grdVouchers.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdVouchers
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "FileDetailID"
        Me.DataGridTextBoxColumn1.Width = 0
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Numero de Factura"
        Me.DataGridTextBoxColumn2.Width = 75
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Cliente"
        Me.DataGridTextBoxColumn3.Width = 150
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Voucher"
        Me.DataGridTextBoxColumn4.Width = 75
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Proveedor Servicio"
        Me.DataGridTextBoxColumn5.Width = 150
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "Observaciones"
        Me.DataGridTextBoxColumn6.Width = 150
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = ""
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.HeaderText = "Pasajero"
        Me.DataGridTextBoxColumn7.Width = 150
        '
        'DataGridTextBoxColumn8
        '
        Me.DataGridTextBoxColumn8.Format = "###,###,###.00"
        Me.DataGridTextBoxColumn8.FormatInfo = Nothing
        Me.DataGridTextBoxColumn8.HeaderText = "Valor"
        Me.DataGridTextBoxColumn8.Width = 75
        '
        'cmdPrint
        '
        Me.cmdPrint.Location = New System.Drawing.Point(496, 438)
        Me.cmdPrint.Name = "cmdPrint"
        Me.cmdPrint.Size = New System.Drawing.Size(75, 21)
        Me.cmdPrint.TabIndex = 2
        Me.cmdPrint.Text = "Aceptar"
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(577, 438)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 21)
        Me.cmdClose.TabIndex = 3
        Me.cmdClose.Text = "Cancelar"
        '
        'chkOriginal
        '
        Me.chkOriginal.AutoSize = true
        Me.chkOriginal.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkOriginal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.chkOriginal.Location = New System.Drawing.Point(212, 437)
        Me.chkOriginal.Name = "chkOriginal"
        Me.chkOriginal.Size = New System.Drawing.Size(203, 17)
        Me.chkOriginal.TabIndex = 4
        Me.chkOriginal.Text = "Imprimir documento sin marca COPIA "
        Me.chkOriginal.Visible = false
        '
        'frmPrintVoucher
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.chkOriginal)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdPrint)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmPrintVoucher"
        Me.Size = New System.Drawing.Size(671, 479)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.Controls.SetChildIndex(Me.GroupBox2, 0)
        Me.Controls.SetChildIndex(Me.cmdPrint, 0)
        Me.Controls.SetChildIndex(Me.cmdClose, 0)
        Me.Controls.SetChildIndex(Me.chkOriginal, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        CType(Me.grdVouchers,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

#End Region
        Dim oparams As Collection
        Private dsFormts As DataSet
        Private isado As Boolean = False
        Private sp As String
        Private objParameters As Collection
        Private frmPrim As frmMain
        Private bControlImp As Boolean 'Propiedad control impresión factura
        Private bManual As Boolean
        Private mcheckVisible As Boolean
        Private mCheckChecked As Boolean
        Public Property ControlImp() As Boolean  ' add epiraneque 13/09/2006
            Get
                Return bControlImp
            End Get
            Set(ByVal Value As Boolean)
                bControlImp = Value
                Me.chkOriginal.Checked = True
                If bControlImp Then
                    Me.chkOriginal.Visible = True
                Else
                    Me.chkOriginal.Visible = False
                End If
            End Set
        End Property
        Public Property impManual() As Boolean  ' add epiraneque
            Get
                Return bManual
            End Get
            Set(ByVal Value As Boolean)
                bManual = Value
            End Set
        End Property
        Public Property checkVisible() As Boolean
            Get
                Return mcheckVisible
            End Get
            Set(ByVal Value As Boolean)
                mcheckVisible = Value
                chkOriginal.Visible = mcheckVisible
            End Set
        End Property
        Public Property CheckChecked() As Boolean
            Get
                Return mCheckChecked
            End Get
            Set(ByVal Value As Boolean)
                mCheckChecked = Value
                chkOriginal.Checked = mCheckChecked
            End Set
        End Property


        Private Sub frmPrintVoucher_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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
            '' Elkin ramirez sp_ListStatusFormatsVoucher
            'Obtain the default format report

            Dim odb As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Const REPORTFORMAT As Integer = 5
            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            oparams = New Collection
            AddParameter("@travelagencybranchId", gintTravelAgencyBranchID, DbType.Int64)

            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.SPName = "sp_ListStatusFormatsVoucher"
            If odb.ExecuteSP(oparams) Then
                dsFormts = odb.Dataset

                RemoveHandler cboStateFormat.SelectedIndexChanged, AddressOf cboStateFormat_SelectedIndexChanged

                cboStateFormat.DisplayMember = "FormatName"
                cboStateFormat.ValueMember = "ReportName"
                cboStateFormat.DataSource = dsFormts.Tables(0)

                AddHandler cboStateFormat.SelectedIndexChanged, AddressOf cboStateFormat_SelectedIndexChanged


            End If
            'epiraneque, control impresión original factura 13/09/2006
            'Me.chkOriginal.Checked = True
            'If ControlImp Then
            '    Me.chkOriginal.Visible = True
            'Else
            '    Me.chkOriginal.Visible = False
            'End If

            '' Fin Elkin Ramirez
            Call gTlbSaveToolBarState(Me.Name)

            Call mLoadTravelAgencyBranches()
        End Sub

        'Private Sub frmPrintVoucher_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmPrintVoucher_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '  Call gTlbActivateNavigation()
        '  Call gTlbActivatedEdition()
        'End Sub

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oparams.Add(oParam)
        End Function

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

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            RaiseEvent Desechar(Me.tagID)
            Me.Dispose()
        End Sub

        Private Function PrintDocument(ByVal Report As ReportDocument)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String

            '''Me.PrintViewer.ReportSource = Report
            '''Me.tabListDetail.SelectedTab = Me.TabPrint
            '''Me.Refresh()
        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub optInvoice_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optInvoice.CheckedChanged
            If Me.optInvoice.Checked = True Then
                Me.txtInvoiceNumber.Enabled = True
                Me.txtSerie.Enabled = False
                Me.txtNumber.Enabled = False
                Me.txtSerie.Text = ""
                Me.txtNumber.Text = ""
            Else
                Me.txtInvoiceNumber.Enabled = False
                Me.txtSerie.Enabled = True
                Me.txtNumber.Enabled = True
                Me.txtInvoiceNumber.Text = ""
            End If
        End Sub

        Private Sub optNumberVoucher_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optNumberVoucher.CheckedChanged
            If Me.optNumberVoucher.Checked = True Then
                Me.txtInvoiceNumber.Enabled = False
                Me.txtSerie.Enabled = True
                Me.txtNumber.Enabled = True
                Me.txtInvoiceNumber.Text = ""
                Me.cboListTravelAgencyBranchs.Enabled = False
                Me.cboListTravelAgencyBranchs.SelectedIndex = 0
            Else
                Me.txtInvoiceNumber.Enabled = True
                Me.txtSerie.Enabled = False
                Me.txtNumber.Enabled = False
                Me.txtSerie.Text = ""
                Me.txtNumber.Text = ""
                Me.cboListTravelAgencyBranchs.Enabled = True
                Me.cboListTravelAgencyBranchs.SelectedIndex = 0
            End If
        End Sub

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            Dim objReportsSales As ReportsSales.clsReports
            Dim dsVouchers As DataSet

            Try
                If mValidate() = True Then
                    objReportsSales = New ReportsSales.clsReports

                    With objReportsSales
                        .UdlFileName = gstrBackOfficeUDLName
                        .FromTravelAgencyBranchID = Me.cboListTravelAgencyBranchs.SelectedValue
                        .InvoiceNumber = Me.txtInvoiceNumber.Text
                        .SerieVoucher = Me.txtSerie.Text
                        .NumberVoucher = Me.txtNumber.Text

                        dsVouchers = .ListVouchersByInvoice

                        Call mGrilla(dsVouchers)
                    End With
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objReportsSales = Nothing
            End Try
        End Sub

        Private Sub mGrilla(ByVal dsVouchers As DataSet)
            With Me.grdVouchers()
                .DataSource = dsVouchers.Tables(0)
                With .TableStyles(0)
                    .MappingName = dsVouchers.Tables(0).TableName
                    .GridColumnStyles(0).MappingName = "FileDetailId"
                    .GridColumnStyles(1).MappingName = "InvoiceNumber"
                    .GridColumnStyles(2).MappingName = "CustomerName"
                    .GridColumnStyles(3).MappingName = "AmadeusValidationValue"
                    .GridColumnStyles(4).MappingName = "ServiceSupplierName"
                    .GridColumnStyles(5).MappingName = "Observations"
                    .GridColumnStyles(6).MappingName = "PaxName"
                    .GridColumnStyles(7).MappingName = "FareWithTaxes"
                End With
            End With
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            'If Me.optInvoice.Checked = True Then
            '    If Len(Me.txtInvoiceNumber.Text) = 0 Then
            '        MessageBox.Show("Falta Digitar el Numero de la Factura a Buscar", "Impresión Vouchers", MessageBoxButtons.OK, MessageBoxIcon.Information)
            '        mValidate = False
            '        Exit Function
            '    End If
            'End If

            If Me.optNumberVoucher.Checked = True Then
                If Len(Me.txtSerie.Text) = 0 Then
                    MessageBox.Show("Falta Digitar la Serie del Voucher a Buscar", "Impresión Vouchers", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    mValidate = False
                    Exit Function
                End If

                If Len(Me.txtNumber.Text) = 0 Then
                    MessageBox.Show("Falta Digitar el Numero del Voucher a Buscar", "Impresión Vouchers", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    mValidate = False
                    Exit Function
                End If
            End If
        End Function

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function


        Private Sub cmdPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrint.Click
            Dim ImpOrg As Boolean
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim bolSinFacturar As Boolean

            ImpOrg = Me.chkOriginal.CheckState
            bolSinFacturar = False
            If Me.grdVouchers.VisibleRowCount > 0 Then
                If Me.grdVouchers.CurrentCell.RowNumber > -1 Then

                    Dim reporte As String
                    reporte = cboStateFormat.SelectedValue

                    If grdVouchers.Item(Me.grdVouchers.CurrentCell.RowNumber, 1).GetType().ToString() = "System.DBNull" Then
                        bolSinFacturar = True
                    End If
                    If Me.isado Then

                        Dim dsNational As DataSet
                        Dim objDatabase As New DataBaseCompV2.clsDbOperation
                        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                        objDatabase.SPName = sp

                        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                        objParameters = New Collection

                        AddParameter("@intFileDetailId", DbType.Int32, Me.grdVouchers.Item(Me.grdVouchers.CurrentCell.RowNumber, 0), ParameterDirection.Input)
                        If reporte.ToLower = "printvoucherpanturismo.rpt" Or reporte.ToLower = "printvoucher.rpt" Then
                            AddParameter("@Original", DbType.Boolean, ImpOrg, ParameterDirection.Input)
                            AddParameter("@Manual", DbType.Boolean, Me.impManual, ParameterDirection.Input)
                        End If
                        If objDatabase.ExecuteSP(objParameters) Then

                            dsNational = objDatabase.Dataset
                            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                            Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                            rptReport.Load(
                                Directory.GetCurrentDirectory().ToString() & reporte)

                            tbCurrent = rptReport.Database.Tables(0)
                            tbCurrent.SetDataSource(dsNational.Tables(0))

                            For Each MyTable In rptReport.Database.Tables
                                myLogin = MyTable.LogOnInfo
                                myLogin.ConnectionInfo.Password = gstrDBPassword
                                myLogin.ConnectionInfo.UserID = gstrDBUser
                                MyTable.ApplyLogOnInfo(myLogin)
                            Next

                            Dim objfrmReportView As frmReportView1
                            objfrmReportView = New frmReportView1

                            objfrmReportView.Text = "Imprimir"
                            objfrmReportView.Tittle = Me.Tittle
                            objfrmReportView.Source = rptReport
                            objfrmReportView.Show()
                            objfrmReportView = Nothing


                        Else

                            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                                " " + objDatabase.ErrorDescription)

                        End If

                    Else


                        Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                        Dim oCrParam As New CrystalDecisions.Shared.ParameterField
                        Dim objfrmReportView As frmReportView

                        Try
                            'rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\PrintVoucherNoma.rpt")

                            rptReport.Load(Directory.GetCurrentDirectory().ToString() & reporte)


                            rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                            rptReport.Refresh()

                            rptReport.SetParameterValue("@intFileDetailId", Me.grdVouchers.Item(Me.grdVouchers.CurrentCell.RowNumber, 0))
                            'epiraneque Control impresión voucher original o copia
                            If reporte.ToLower = "printvoucherpanturismo.rpt" Or reporte.ToLower = "printvoucher.rpt" Then
                                rptReport.SetParameterValue("@Original", ImpOrg)
                            End If
                            If reporte.ToLower = "printvoucherpanturismo.rpt" Then
                                rptReport.SetParameterValue("@Manual", Me.impManual)
                            End If

                            For Each MyTable In rptReport.Database.Tables
                                myLogin = MyTable.LogOnInfo
                                myLogin.ConnectionInfo.Password = gstrDBPassword
                                myLogin.ConnectionInfo.UserID = gstrDBUser
                                MyTable.ApplyLogOnInfo(myLogin)
                            Next

                            objfrmReportView = New frmReportView
                            'objfrmReportView.MdiParent = Me.MdiParent
                            'objfrmReportView.PrintViewer.ReportSource = rptReport
                            objfrmReportView.Source = rptReport

                            objfrmReportView.Show()

                        Catch ex As Exception
                            MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End Try

                    End If

                Else
                    MessageBox.Show("No Seleccionó el Voucher para Imprimir", "Impresión Voucher", MessageBoxButtons.OK)
                End If

            Else
                MessageBox.Show("No hay Ningun Voucher para Imprimir", "Impresión Voucher", MessageBoxButtons.OK)
            End If


        End Sub

        Private Sub cboStateFormat_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboStateFormat.SelectedIndexChanged

            isado = dsFormts.Tables(0).Rows(cboStateFormat.SelectedIndex).Item("IsADO")
            If IsDBNull(dsFormts.Tables(0).Rows(cboStateFormat.SelectedIndex).Item("sp")) Then
                sp = ""
            Else
                sp = dsFormts.Tables(0).Rows(cboStateFormat.SelectedIndex).Item("sp")
            End If

        End Sub


        Private Sub chkOriginal_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles chkOriginal.CheckedChanged

        End Sub
    End Class
End Namespace

