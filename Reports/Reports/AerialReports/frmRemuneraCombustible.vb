Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmRemuneraCombustible
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Private frmPrim As frmMain
        Private objParameters As Collection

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
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents grbtTransaction As System.Windows.Forms.GroupBox
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboAereo As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtIata As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents chkAllIata As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents dtpDatePresentation As System.Windows.Forms.DateTimePicker
        Friend WithEvents grbOption As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllAer As System.Windows.Forms.CheckBox
        Friend WithEvents optAmbos As System.Windows.Forms.RadioButton
        Friend WithEvents optInternacional As System.Windows.Forms.RadioButton
        Friend WithEvents optNacional As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents chkSucursal As System.Windows.Forms.CheckBox
        Friend WithEvents grbRangeThird As System.Windows.Forms.GroupBox
        Friend WithEvents optTiqueteador As System.Windows.Forms.RadioButton
        Friend WithEvents optVendedor As System.Windows.Forms.RadioButton
        Friend WithEvents lblNameCustomer As System.Windows.Forms.Label
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents btnfind As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRemuneraCombustible))
        Me.grbtTransaction = New System.Windows.Forms.GroupBox()
        Me.grbRangeThird = New System.Windows.Forms.GroupBox()
        Me.optTiqueteador = New System.Windows.Forms.RadioButton()
        Me.optVendedor = New System.Windows.Forms.RadioButton()
        Me.lblNameCustomer = New IntegraMenuUserC.uscLabel()
        Me.chkAll = New System.Windows.Forms.CheckBox()
        Me.txtCustomer = New System.Windows.Forms.TextBox()
        Me.btnfind = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.dtpDatePresentation = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.chkSucursal = New System.Windows.Forms.CheckBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
        Me.grbOption = New System.Windows.Forms.GroupBox()
        Me.optAmbos = New System.Windows.Forms.RadioButton()
        Me.optInternacional = New System.Windows.Forms.RadioButton()
        Me.optNacional = New System.Windows.Forms.RadioButton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.txtIata = New System.Windows.Forms.TextBox()
        Me.chkAllIata = New System.Windows.Forms.CheckBox()
        Me.cboAereo = New System.Windows.Forms.ComboBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.chkAllAer = New System.Windows.Forms.CheckBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbtTransaction.SuspendLayout
        Me.grbRangeThird.SuspendLayout
        Me.grbPeriod.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.grbOption.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.GroupBox4.SuspendLayout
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
        'grbtTransaction
        '
        Me.grbtTransaction.Controls.Add(Me.grbRangeThird)
        Me.grbtTransaction.Controls.Add(Me.grbPeriod)
        Me.grbtTransaction.Controls.Add(Me.GroupBox2)
        Me.grbtTransaction.Controls.Add(Me.grbOption)
        Me.grbtTransaction.Controls.Add(Me.GroupBox1)
        Me.grbtTransaction.Controls.Add(Me.cboAereo)
        Me.grbtTransaction.Controls.Add(Me.GroupBox4)
        Me.grbtTransaction.Location = New System.Drawing.Point(4, 57)
        Me.grbtTransaction.Name = "grbtTransaction"
        Me.grbtTransaction.Size = New System.Drawing.Size(479, 337)
        Me.grbtTransaction.TabIndex = 1
        Me.grbtTransaction.TabStop = false
        Me.grbtTransaction.Text = "Selección de Criterios"
        '
        'grbRangeThird
        '
        Me.grbRangeThird.Controls.Add(Me.optTiqueteador)
        Me.grbRangeThird.Controls.Add(Me.optVendedor)
        Me.grbRangeThird.Controls.Add(Me.lblNameCustomer)
        Me.grbRangeThird.Controls.Add(Me.chkAll)
        Me.grbRangeThird.Controls.Add(Me.txtCustomer)
        Me.grbRangeThird.Controls.Add(Me.btnfind)
        Me.grbRangeThird.Location = New System.Drawing.Point(8, 272)
        Me.grbRangeThird.Name = "grbRangeThird"
        Me.grbRangeThird.Size = New System.Drawing.Size(464, 54)
        Me.grbRangeThird.TabIndex = 16
        Me.grbRangeThird.TabStop = false
        Me.grbRangeThird.Text = "Seleccion de Empleado"
        '
        'optTiqueteador
        '
        Me.optTiqueteador.AutoSize = true
        Me.optTiqueteador.Location = New System.Drawing.Point(236, 32)
        Me.optTiqueteador.Name = "optTiqueteador"
        Me.optTiqueteador.Size = New System.Drawing.Size(93, 17)
        Me.optTiqueteador.TabIndex = 16
        Me.optTiqueteador.Text = "Tiqueteadores"
        '
        'optVendedor
        '
        Me.optVendedor.AutoSize = true
        Me.optVendedor.Checked = true
        Me.optVendedor.Location = New System.Drawing.Point(236, 11)
        Me.optVendedor.Name = "optVendedor"
        Me.optVendedor.Size = New System.Drawing.Size(82, 17)
        Me.optVendedor.TabIndex = 15
        Me.optVendedor.TabStop = true
        Me.optVendedor.Text = "Vendedores"
        '
        'lblNameCustomer
        '
        Me.lblNameCustomer.Location = New System.Drawing.Point(16, 67)
        Me.lblNameCustomer.Name = "lblNameCustomer"
        Me.lblNameCustomer.Size = New System.Drawing.Size(200, 21)
        Me.lblNameCustomer.TabIndex = 11
        '
        'chkAll
        '
        Me.chkAll.AutoSize = true
        Me.chkAll.Checked = true
        Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAll.Location = New System.Drawing.Point(386, 23)
        Me.chkAll.Name = "chkAll"
        Me.chkAll.Size = New System.Drawing.Size(59, 17)
        Me.chkAll.TabIndex = 14
        Me.chkAll.Text = "Todos "
        '
        'txtCustomer
        '
        Me.txtCustomer.Location = New System.Drawing.Point(9, 23)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(190, 20)
        Me.txtCustomer.TabIndex = 13
        '
        'btnfind
        '
        Me.btnfind.Enabled = false
        Me.btnfind.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.btnfind.Location = New System.Drawing.Point(205, 22)
        Me.btnfind.Name = "btnfind"
        Me.btnfind.Size = New System.Drawing.Size(24, 21)
        Me.btnfind.TabIndex = 10
        Me.btnfind.Text = "..."
        '
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.lblInitial)
        Me.grbPeriod.Controls.Add(Me.lblFinal)
        Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
        Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
        Me.grbPeriod.Controls.Add(Me.Label1)
        Me.grbPeriod.Controls.Add(Me.dtpDatePresentation)
        Me.grbPeriod.Location = New System.Drawing.Point(8, 98)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Size = New System.Drawing.Size(464, 74)
        Me.grbPeriod.TabIndex = 3
        Me.grbPeriod.TabStop = false
        Me.grbPeriod.Text = "Período de Ventas"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(16, 22)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(38, 13)
        Me.lblInitial.TabIndex = 4
        Me.lblInitial.Text = "Desde"
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(16, 45)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(35, 13)
        Me.lblFinal.TabIndex = 3
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(72, 45)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(104, 20)
        Me.dtpFinalDate.TabIndex = 6
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(72, 22)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(104, 20)
        Me.dtpInitialDate.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(202, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(102, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Fecha Presentación"
        Me.Label1.Visible = false
        '
        'dtpDatePresentation
        '
        Me.dtpDatePresentation.CustomFormat = "dd/MM/yyyy"
        Me.dtpDatePresentation.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDatePresentation.Location = New System.Drawing.Point(312, 22)
        Me.dtpDatePresentation.Name = "dtpDatePresentation"
        Me.dtpDatePresentation.Size = New System.Drawing.Size(104, 20)
        Me.dtpDatePresentation.TabIndex = 7
        Me.dtpDatePresentation.Visible = false
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chkSucursal)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.cboListTravelAgencyBranchs)
        Me.GroupBox2.Location = New System.Drawing.Point(8, 212)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(464, 59)
        Me.GroupBox2.TabIndex = 15
        Me.GroupBox2.TabStop = false
        '
        'chkSucursal
        '
        Me.chkSucursal.AutoSize = true
        Me.chkSucursal.Checked = true
        Me.chkSucursal.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkSucursal.Location = New System.Drawing.Point(386, 18)
        Me.chkSucursal.Name = "chkSucursal"
        Me.chkSucursal.Size = New System.Drawing.Size(56, 17)
        Me.chkSucursal.TabIndex = 12
        Me.chkSucursal.Text = "Todas"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(6, 23)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(59, 13)
        Me.Label3.TabIndex = 14
        Me.Label3.Text = "Sucursales"
        '
        'cboListTravelAgencyBranchs
        '
        Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListTravelAgencyBranchs.Enabled = false
        Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(72, 19)
        Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
        Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(308, 21)
        Me.cboListTravelAgencyBranchs.TabIndex = 11
        '
        'grbOption
        '
        Me.grbOption.Controls.Add(Me.optAmbos)
        Me.grbOption.Controls.Add(Me.optInternacional)
        Me.grbOption.Controls.Add(Me.optNacional)
        Me.grbOption.Location = New System.Drawing.Point(8, 173)
        Me.grbOption.Name = "grbOption"
        Me.grbOption.Size = New System.Drawing.Size(464, 37)
        Me.grbOption.TabIndex = 10
        Me.grbOption.TabStop = false
        Me.grbOption.Text = "Procesar"
        '
        'optAmbos
        '
        Me.optAmbos.AutoSize = true
        Me.optAmbos.Location = New System.Drawing.Point(317, 11)
        Me.optAmbos.Name = "optAmbos"
        Me.optAmbos.Size = New System.Drawing.Size(57, 17)
        Me.optAmbos.TabIndex = 10
        Me.optAmbos.Text = "Ambos"
        '
        'optInternacional
        '
        Me.optInternacional.AutoSize = true
        Me.optInternacional.Location = New System.Drawing.Point(181, 11)
        Me.optInternacional.Name = "optInternacional"
        Me.optInternacional.Size = New System.Drawing.Size(86, 17)
        Me.optInternacional.TabIndex = 9
        Me.optInternacional.Text = "Internacional"
        '
        'optNacional
        '
        Me.optNacional.AutoSize = true
        Me.optNacional.Checked = true
        Me.optNacional.Location = New System.Drawing.Point(69, 11)
        Me.optNacional.Name = "optNacional"
        Me.optNacional.Size = New System.Drawing.Size(67, 17)
        Me.optNacional.TabIndex = 8
        Me.optNacional.TabStop = true
        Me.optNacional.Text = "Nacional"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtIata)
        Me.GroupBox1.Controls.Add(Me.chkAllIata)
        Me.GroupBox1.Location = New System.Drawing.Point(8, 60)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(464, 37)
        Me.GroupBox1.TabIndex = 7
        Me.GroupBox1.TabStop = false
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(16, 13)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(67, 13)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Código IATA"
        '
        'txtIata
        '
        Me.txtIata.Enabled = false
        Me.txtIata.Location = New System.Drawing.Point(112, 9)
        Me.txtIata.Name = "txtIata"
        Me.txtIata.Size = New System.Drawing.Size(112, 20)
        Me.txtIata.TabIndex = 3
        '
        'chkAllIata
        '
        Me.chkAllIata.AutoSize = true
        Me.chkAllIata.Checked = true
        Me.chkAllIata.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllIata.Location = New System.Drawing.Point(256, 11)
        Me.chkAllIata.Name = "chkAllIata"
        Me.chkAllIata.Size = New System.Drawing.Size(56, 17)
        Me.chkAllIata.TabIndex = 4
        Me.chkAllIata.Text = "Todos"
        '
        'cboAereo
        '
        Me.cboAereo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboAereo.DropDownWidth = 300
        Me.cboAereo.Enabled = false
        Me.cboAereo.Location = New System.Drawing.Point(88, 28)
        Me.cboAereo.Name = "cboAereo"
        Me.cboAereo.Size = New System.Drawing.Size(300, 21)
        Me.cboAereo.TabIndex = 1
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.chkAllAer)
        Me.GroupBox4.Controls.Add(Me.Label5)
        Me.GroupBox4.Location = New System.Drawing.Point(9, 13)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(463, 46)
        Me.GroupBox4.TabIndex = 14
        Me.GroupBox4.TabStop = false
        '
        'chkAllAer
        '
        Me.chkAllAer.AutoSize = true
        Me.chkAllAer.Checked = true
        Me.chkAllAer.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllAer.Location = New System.Drawing.Point(385, 15)
        Me.chkAllAer.Name = "chkAllAer"
        Me.chkAllAer.Size = New System.Drawing.Size(56, 17)
        Me.chkAllAer.TabIndex = 2
        Me.chkAllAer.Text = "Todas"
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(15, 18)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(51, 13)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Aerolinea"
        '
        'cmdAccept
        '
        Me.cmdAccept.Location = New System.Drawing.Point(396, 405)
        Me.cmdAccept.Name = "cmdAccept"
        Me.cmdAccept.Size = New System.Drawing.Size(80, 22)
        Me.cmdAccept.TabIndex = 17
        Me.cmdAccept.Text = "Aceptar"
        '
        'frmRemuneraCombustible
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.cmdAccept)
        Me.Controls.Add(Me.grbtTransaction)
        Me.Name = "frmRemuneraCombustible"
        Me.Size = New System.Drawing.Size(486, 432)
        Me.Controls.SetChildIndex(Me.grbtTransaction, 0)
        Me.Controls.SetChildIndex(Me.cmdAccept, 0)
        Me.grbtTransaction.ResumeLayout(false)
        Me.grbRangeThird.ResumeLayout(false)
        Me.grbRangeThird.PerformLayout
        Me.grbPeriod.ResumeLayout(false)
        Me.grbPeriod.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.grbOption.ResumeLayout(false)
        Me.grbOption.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.GroupBox4.ResumeLayout(false)
        Me.GroupBox4.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmRemuneraCombustible_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'frmPrim = Me.ParentForm
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar


            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSupplier"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@strIataCode", DbType.String, "", ParameterDirection.Input)
            AddParameter("@intDesicion", DbType.Int32, 0, ParameterDirection.Input)

            Dim dsSupplier As DataSet

            If objDatabase.ExecuteSP(objParameters) Then

                dsSupplier = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            Me.cboAereo.DataSource = dsSupplier.Tables(0)
            Me.cboAereo.DisplayMember = "FirstName"
            Me.cboAereo.ValueMember = "ThirdPartyID"

            objDatabase = Nothing
            dsSupplier = Nothing


            ''''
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

                'Me.cboListTravelAgencyBranchs.Enabled = True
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

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir
                    ' despues quitar
                    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
                    ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True    'salvar
                    ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True    'deshacer
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True


                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click

            Dim dsRemunera As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_RemuCombustible"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            Dim intIata As Integer
            If Me.chkAllIata.Checked Then
                intIata = 0
            Else
                intIata = 1
            End If

            Dim intAer As Integer
            If Me.chkAllAer.Checked Then
                intAer = 0
            Else
                intAer = 1
            End If

            Dim intProc As Integer
            If Me.optNacional.Checked Then
                intProc = 0
            End If
            If Me.optInternacional.Checked Then
                intProc = 1
            End If
            If Me.optAmbos.Checked Then
                intProc = 2
            End If

            If Me.chkAllAer.Checked Then
                AddParameter("@intThirdPartyID", DbType.Int32, 0, ParameterDirection.Input)
            Else
                AddParameter("@intThirdPartyID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)
            End If

            AddParameter("@intAer", DbType.Int32, intAer, ParameterDirection.Input)
            AddParameter("@strIataCode", DbType.String, Me.txtIata.Text, ParameterDirection.Input)
            AddParameter("@intIata", DbType.Int32, intIata, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@datPresentationDate", DbType.DateTime, Me.dtpDatePresentation.Value, ParameterDirection.Input)
            AddParameter("@intProc", DbType.Int32, intProc, ParameterDirection.Input)
            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)

            If Me.chkSucursal.Checked Then
                AddParameter("@intSucursal", DbType.Int32, 0, ParameterDirection.Input)
            Else
                AddParameter("@intSucursal", DbType.Int32, Me.cboListTravelAgencyBranchs.SelectedValue, ParameterDirection.Input)
            End If


            Dim tipoemp As Integer
            Dim intEmpleado As Integer
            If Me.chkAll.Checked Then
                intEmpleado = 0
                tipoemp = 0
            Else
                intEmpleado = Me.txtCustomer.Tag
                If Me.optVendedor.Checked Then
                    tipoemp = 1
                Else
                    tipoemp = 2
                End If
            End If

            AddParameter("@intEmpleado", DbType.Int32, intEmpleado, ParameterDirection.Input)
            AddParameter("@intTipoemp", DbType.Int32, tipoemp, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsRemunera = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(
                    Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptRemucombustible.rpt")

                ' rptReport.SetParameterValue("numDecimal", gintDecimalPrecision)


                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsRemunera.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
                objfrmReportView = Nothing


            Else

                MsgBox("Error al generar el reporte " + objDatabase.ErrorNumber.ToString + _
                       objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub chkAllIata_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllIata.CheckedChanged

            If Me.chkAllIata.Checked Then
                Me.txtIata.Enabled = False
            Else
                Me.txtIata.Enabled = True
                Me.txtIata.Focus()
            End If

        End Sub

        Private Sub chkAllAer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllAer.CheckedChanged

            If Me.chkAllAer.Checked Then
                Me.cboAereo.Enabled = False
            Else
                Me.cboAereo.Enabled = True
                Me.cboAereo.Focus()
            End If

        End Sub

        Private Sub cmdConcilia_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim intIata As Integer
            If Me.chkAllIata.Checked Then
                intIata = 0
            Else
                intIata = 1
            End If

            Dim intAer As Integer
            If Me.chkAllAer.Checked Then
                intAer = 0
            Else
                intAer = 1
            End If

            Dim intProc As Integer
            If Me.optNacional.Checked Then
                intProc = 0
            End If
            If Me.optInternacional.Checked Then
                intProc = 1
            End If
            If Me.optAmbos.Checked Then
                intProc = 2
            End If

            Dim intThirdPartyID As Integer = 0
            If Not Me.chkAllAer.Checked Then
                intThirdPartyID = Me.cboAereo.SelectedValue
            End If

            Dim objfrmConciliaBSP As frmConciliaBSP
            objfrmConciliaBSP = New frmConciliaBSP
            objfrmConciliaBSP.intAer = intAer
            objfrmConciliaBSP.intIata = intIata
            objfrmConciliaBSP.intProc = intProc
            objfrmConciliaBSP.intThirdPartyID = intThirdPartyID
            objfrmConciliaBSP.strIataCode = Me.txtIata.Text
            objfrmConciliaBSP.datInitialDate = Me.dtpInitialDate.Value
            objfrmConciliaBSP.datFinalDate = Me.dtpFinalDate.Value
            'objfrmConciliaBSP.MdiParent = Me.MdiParent
            objfrmConciliaBSP.Show()
        End Sub

        Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged

            If chkAll.Checked = True Then
                txtCustomer.Enabled = False
                txtCustomer.Text = ""
                lblNameCustomer.Text = ""
                btnfind.Enabled = False

            Else
                txtCustomer.Enabled = True
                btnfind.Enabled = True
            End If

        End Sub


        Private Sub btnfind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnfind.Click

            Dim objFormSerachCustomer As New frmCustomerSearch

            If Me.optTiqueteador.Checked = True Then
                objFormSerachCustomer.ThirdPartyTypeID = 3
            Else
                objFormSerachCustomer.ThirdPartyTypeID = 4
            End If

            objFormSerachCustomer.LastName = True
            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK Then
                txtCustomer.Tag = objFormSerachCustomer.EmployeeID
                Me.lblNameCustomer.Text = objFormSerachCustomer.ThirdPartyName
                txtCustomer.Text = objFormSerachCustomer.Employee.ThirdParty.DocumentNumber

            Else
                txtCustomer.Tag = 0
                txtCustomer.Text = ""
                Me.lblNameCustomer.Text = ""
            End If
            objFormSerachCustomer = Nothing

        End Sub

        Private Sub chkSucursal_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkSucursal.CheckedChanged

            If chkSucursal.Checked = True Then
                cboListTravelAgencyBranchs.Enabled = False
            Else
                cboListTravelAgencyBranchs.Enabled = True
            End If

        End Sub


    End Class
End Namespace
