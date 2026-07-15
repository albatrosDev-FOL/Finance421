Imports System.Windows.Forms
Public Class frmLog
    'Inherits IntegraMenuUserC.IntegraForm
    Inherits IntegraMenuUserC.ucIntegraBase
#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Create an instance of a ListView column sorter and assign it 
        ' to the ListView control.
        lvwColumnSorter = New ListViewColumnSorter
        'Me.ListView1.ListViewItemSorter = lvwColumnSorter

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
    Friend WithEvents TreeView1 As System.Windows.Forms.TreeView
    Friend WithEvents dtpicDesde As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpicHasta As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblDesde As System.Windows.Forms.Label
    Friend WithEvents lblHasta As System.Windows.Forms.Label
    Friend WithEvents btnFiltrar As System.Windows.Forms.Button
    Friend WithEvents cboGeneral As System.Windows.Forms.ComboBox
    Friend WithEvents LogDG As System.Windows.Forms.DataGrid
    Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
  Friend WithEvents CboGeneral2 As System.Windows.Forms.ComboBox
    Friend WithEvents CheckBox1 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox2 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox3 As System.Windows.Forms.CheckBox
    Friend WithEvents chkNumeroD As System.Windows.Forms.CheckBox
    Friend WithEvents txtDocumento As System.Windows.Forms.TextBox
    Friend WithEvents Transaccion As System.Windows.Forms.DataGridTextBoxColumn
    Friend WithEvents Usuario As System.Windows.Forms.DataGridTextBoxColumn
    Friend WithEvents Fecha As System.Windows.Forms.DataGridTextBoxColumn
    Friend WithEvents Documento As System.Windows.Forms.DataGridTextBoxColumn
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents ImageListLog As System.Windows.Forms.ImageList
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLog))
        Dim TreeNode1 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Finance Travel Managment")
        Me.TreeView1 = New System.Windows.Forms.TreeView()
        Me.ImageListLog = New System.Windows.Forms.ImageList(Me.components)
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtDocumento = New System.Windows.Forms.TextBox()
        Me.chkNumeroD = New System.Windows.Forms.CheckBox()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        Me.dtpicHasta = New System.Windows.Forms.DateTimePicker()
        Me.lblHasta = New IntegraMenuUserC.uscLabel()
        Me.dtpicDesde = New System.Windows.Forms.DateTimePicker()
        Me.lblDesde = New IntegraMenuUserC.uscLabel()
        Me.CheckBox3 = New System.Windows.Forms.CheckBox()
        Me.cboGeneral = New System.Windows.Forms.ComboBox()
        Me.CboGeneral2 = New System.Windows.Forms.ComboBox()
        Me.CheckBox2 = New System.Windows.Forms.CheckBox()
        Me.btnFiltrar = New System.Windows.Forms.Button()
        Me.LogDG = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.Transaccion = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.Usuario = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.Fecha = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.Documento = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.GroupBox2.SuspendLayout()
        CType(Me.LogDG, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel5.SuspendLayout()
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
        'TreeView1
        '
        Me.TreeView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TreeView1.ImageIndex = 0
        Me.TreeView1.ImageList = Me.ImageListLog
        Me.TreeView1.Location = New System.Drawing.Point(0, 0)
        Me.TreeView1.Name = "TreeView1"
        TreeNode1.Name = ""
        TreeNode1.Text = "Finance Travel Managment"
        Me.TreeView1.Nodes.AddRange(New System.Windows.Forms.TreeNode() {TreeNode1})
        Me.TreeView1.SelectedImageIndex = 0
        Me.TreeView1.Size = New System.Drawing.Size(200, 489)
        Me.TreeView1.TabIndex = 0
        '
        'ImageListLog
        '
        Me.ImageListLog.ImageStream = CType(resources.GetObject("ImageListLog.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageListLog.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageListLog.Images.SetKeyName(0, "")
        Me.ImageListLog.Images.SetKeyName(1, "")
        Me.ImageListLog.Images.SetKeyName(2, "")
        Me.ImageListLog.Images.SetKeyName(3, "")
        Me.ImageListLog.Images.SetKeyName(4, "")
        Me.ImageListLog.Images.SetKeyName(5, "")
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtDocumento)
        Me.GroupBox2.Controls.Add(Me.chkNumeroD)
        Me.GroupBox2.Controls.Add(Me.CheckBox1)
        Me.GroupBox2.Controls.Add(Me.dtpicHasta)
        Me.GroupBox2.Controls.Add(Me.lblHasta)
        Me.GroupBox2.Controls.Add(Me.dtpicDesde)
        Me.GroupBox2.Controls.Add(Me.lblDesde)
        Me.GroupBox2.Controls.Add(Me.CheckBox3)
        Me.GroupBox2.Controls.Add(Me.cboGeneral)
        Me.GroupBox2.Controls.Add(Me.CboGeneral2)
        Me.GroupBox2.Controls.Add(Me.CheckBox2)
        Me.GroupBox2.Controls.Add(Me.btnFiltrar)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(961, 151)
        Me.GroupBox2.TabIndex = 17
        Me.GroupBox2.TabStop = False
        '
        'txtDocumento
        '
        Me.txtDocumento.Enabled = False
        Me.txtDocumento.Location = New System.Drawing.Point(184, 98)
        Me.txtDocumento.Name = "txtDocumento"
        Me.txtDocumento.Size = New System.Drawing.Size(243, 20)
        Me.txtDocumento.TabIndex = 4
        '
        'chkNumeroD
        '
        Me.chkNumeroD.Enabled = False
        Me.chkNumeroD.Location = New System.Drawing.Point(16, 91)
        Me.chkNumeroD.Name = "chkNumeroD"
        Me.chkNumeroD.Size = New System.Drawing.Size(171, 34)
        Me.chkNumeroD.TabIndex = 22
        Me.chkNumeroD.Text = "No.Documento / Descripción"
        '
        'CheckBox1
        '
        Me.CheckBox1.Location = New System.Drawing.Point(16, 21)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(128, 18)
        Me.CheckBox1.TabIndex = 0
        Me.CheckBox1.Text = "Rango de fechas"
        '
        'dtpicHasta
        '
        Me.dtpicHasta.CustomFormat = "dd/MM/yyyy"
        Me.dtpicHasta.Enabled = False
        Me.dtpicHasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpicHasta.Location = New System.Drawing.Point(394, 17)
        Me.dtpicHasta.Name = "dtpicHasta"
        Me.dtpicHasta.Size = New System.Drawing.Size(98, 20)
        Me.dtpicHasta.TabIndex = 1
        Me.dtpicHasta.Value = New Date(2005, 3, 28, 0, 0, 0, 0)
        '
        'lblHasta
        '
        Me.lblHasta.Location = New System.Drawing.Point(348, 23)
        Me.lblHasta.Name = "lblHasta"
        Me.lblHasta.Size = New System.Drawing.Size(40, 18)
        Me.lblHasta.TabIndex = 9
        Me.lblHasta.Text = "Hasta"
        '
        'dtpicDesde
        '
        Me.dtpicDesde.CustomFormat = "dd/MM/yyyy"
        Me.dtpicDesde.Enabled = False
        Me.dtpicDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpicDesde.Location = New System.Drawing.Point(228, 17)
        Me.dtpicDesde.Name = "dtpicDesde"
        Me.dtpicDesde.Size = New System.Drawing.Size(96, 20)
        Me.dtpicDesde.TabIndex = 0
        Me.dtpicDesde.Value = New Date(2005, 3, 28, 0, 0, 0, 0)
        '
        'lblDesde
        '
        Me.lblDesde.Location = New System.Drawing.Point(182, 23)
        Me.lblDesde.Name = "lblDesde"
        Me.lblDesde.Size = New System.Drawing.Size(40, 18)
        Me.lblDesde.TabIndex = 8
        Me.lblDesde.Text = "Desde"
        '
        'CheckBox3
        '
        Me.CheckBox3.Location = New System.Drawing.Point(16, 45)
        Me.CheckBox3.Name = "CheckBox3"
        Me.CheckBox3.Size = New System.Drawing.Size(122, 18)
        Me.CheckBox3.TabIndex = 0
        Me.CheckBox3.Text = "Usuario"
        '
        'cboGeneral
        '
        Me.cboGeneral.Enabled = False
        Me.cboGeneral.Location = New System.Drawing.Point(184, 44)
        Me.cboGeneral.Name = "cboGeneral"
        Me.cboGeneral.Size = New System.Drawing.Size(309, 21)
        Me.cboGeneral.TabIndex = 2
        '
        'CboGeneral2
        '
        Me.CboGeneral2.Enabled = False
        Me.CboGeneral2.Location = New System.Drawing.Point(184, 71)
        Me.CboGeneral2.Name = "CboGeneral2"
        Me.CboGeneral2.Size = New System.Drawing.Size(309, 21)
        Me.CboGeneral2.TabIndex = 3
        '
        'CheckBox2
        '
        Me.CheckBox2.Location = New System.Drawing.Point(16, 68)
        Me.CheckBox2.Name = "CheckBox2"
        Me.CheckBox2.Size = New System.Drawing.Size(128, 26)
        Me.CheckBox2.TabIndex = 21
        Me.CheckBox2.Text = "Tipo de Transacción"
        '
        'btnFiltrar
        '
        Me.btnFiltrar.Location = New System.Drawing.Point(433, 95)
        Me.btnFiltrar.Name = "btnFiltrar"
        Me.btnFiltrar.Size = New System.Drawing.Size(60, 24)
        Me.btnFiltrar.TabIndex = 5
        Me.btnFiltrar.Text = "Filtrar"
        Me.ToolTip1.SetToolTip(Me.btnFiltrar, "Realiza la busqueda en LOG AUDITORIA")
        '
        'LogDG
        '
        Me.LogDG.DataMember = ""
        Me.LogDG.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LogDG.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.LogDG.Location = New System.Drawing.Point(0, 0)
        Me.LogDG.Name = "LogDG"
        Me.LogDG.Size = New System.Drawing.Size(761, 489)
        Me.LogDG.TabIndex = 0
        Me.LogDG.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.LogDG
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.Transaccion, Me.Usuario, Me.Fecha, Me.Documento})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = True
        '
        'Transaccion
        '
        Me.Transaccion.Format = ""
        Me.Transaccion.FormatInfo = Nothing
        Me.Transaccion.HeaderText = "Transacción"
        Me.Transaccion.ReadOnly = True
        Me.Transaccion.Width = 160
        '
        'Usuario
        '
        Me.Usuario.Format = ""
        Me.Usuario.FormatInfo = Nothing
        Me.Usuario.HeaderText = "Usuario"
        Me.Usuario.ReadOnly = True
        Me.Usuario.Width = 120
        '
        'Fecha
        '
        Me.Fecha.Format = ""
        Me.Fecha.FormatInfo = Nothing
        Me.Fecha.HeaderText = "Fecha"
        Me.Fecha.ReadOnly = True
        Me.Fecha.Width = 95
        '
        'Documento
        '
        Me.Documento.Format = ""
        Me.Documento.FormatInfo = Nothing
        Me.Documento.HeaderText = "Documento/Descripción"
        Me.Documento.ReadOnly = True
        Me.Documento.Width = 250
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 56)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(961, 151)
        Me.Panel1.TabIndex = 7
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Panel4)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 207)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(961, 489)
        Me.Panel2.TabIndex = 8
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.Panel5)
        Me.Panel4.Controls.Add(Me.Panel3)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(961, 489)
        Me.Panel4.TabIndex = 5
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.TreeView1)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(200, 489)
        Me.Panel3.TabIndex = 4
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.LogDG)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel5.Location = New System.Drawing.Point(200, 0)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(761, 489)
        Me.Panel5.TabIndex = 5
        '
        'frmLog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "frmLog"
        Me.Size = New System.Drawing.Size(961, 696)
        Me.Controls.SetChildIndex(Me.Panel1, 0)
        Me.Controls.SetChildIndex(Me.Panel2, 0)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.LogDG, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region
    Private lvwColumnSorter As ListViewColumnSorter
    Private mstrAplication As String
    Dim oParams As Collection
    Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
    Public Event Desechar(ByVal TagID As Integer)

    Public Property Application() As String
        Get
            Return mstrAplication
        End Get
        Set(ByVal Value As String)
            mstrAplication = Value
            Dim Nodo As New Windows.Forms.TreeNode
            Nodo.Text = mstrAplication
            Nodo.ImageIndex = 1
            Nodo.SelectedImageIndex = 1
            TreeView1.Nodes.Item(0).Nodes.Add(Nodo)
        End Set
    End Property
    Private strUdlFile As String
    Private strUdlfileAut As String
    Private intTravelAgyBranchId As Integer

    Public Property UdlfileAut() As String
        Get
            Return strUdlfileAut
        End Get
        Set(ByVal Value As String)
            strUdlfileAut = Value
        End Set
    End Property


    Public Property UdlFile() As String
        Get
            Return strUdlFile
        End Get
        Set(ByVal Value As String)
            strUdlFile = Value
        End Set
    End Property
    Public Property TravelAgyBranchId() As Integer
        Get
            Return intTravelAgyBranchId
        End Get
        Set(ByVal Value As Integer)
            intTravelAgyBranchId = Value
        End Set
    End Property
    Public Function LoadLogs()
        Dim Log As New LogAuditoria.clsLog
        Dim dsLog As DataSet
        Log.UdlFileName = strUdlFile
        With Log
            ''.TypeList = 0
            .InitialDate = New Date(1900, 1, 1)
            .FinalDate = Now
            .UserName = ""
            .TypeTran = 0
            .Documento = ""
        End With
        With Log
            'POR FECHA
            If CheckBox1.Checked = True Then
                .TypeList = 1
                .InitialDate = Me.dtpicDesde.Value
                .FinalDate = Me.dtpicHasta.Value
                '.UserName = ""
                '.TypeTran = 0
            End If
            'POR USUARIO
            If CheckBox3.Checked = True Then
                .TypeList = 2
                '.InitialDate = ""
                '.FinalDate = ""
                .UserName = Me.cboGeneral.Text
                '.TypeTran = 0
            End If
            'POR TRANSACCION
            If CheckBox2.Checked = True Then
                .TypeList = 3
                '.InitialDate = ""
                '.FinalDate = ""
                '.UserName = ""
                .TypeTran = Me.CboGeneral2.SelectedValue
                If chkNumeroD.Checked = True Then
                    .TypeList = 4
                    .Documento = Me.txtDocumento.Text
                End If
            End If
        End With
        dsLog = Log.ListLog
        If Not dsLog Is Nothing Then
            LogGrid(dsLog.Tables(0), dsLog)
        End If
    End Function
    Private Sub LogGrid(ByVal dtLog As DataTable, ByVal dsLog As DataSet)
        Me.LogDG.DataSource = dtLog
        With LogDG.TableStyles(0)
            .MappingName = dsLog.Tables(0).TableName
            '.GridColumnStyles(0).MappingName = "Description"
            '.GridColumnStyles(1).MappingName = "UserName"
            '.GridColumnStyles(2).MappingName = "TransDate"
            '.GridColumnStyles(3).MappingName = "DocumentValue"

            .GridColumnStyles(0).MappingName = "Transaccion"
            .GridColumnStyles(1).MappingName = "Usuario"
            .GridColumnStyles(2).MappingName = "Fecha"
            .GridColumnStyles(3).MappingName = "Documento"

        End With
    End Sub

    Private Sub TreeView1_AfterSelect(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles TreeView1.AfterSelect
        If e.Node.Text = mstrAplication Then
            ''LoadLogs()
        Else
            'ListView1.Items.Clear()
        End If
    End Sub

    Private Sub frmLog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LIstTran()
        ListUsers()
        Me.dtpicDesde.Value = DateTime.Today
        Me.dtpicHasta.Value = DateTime.Today

    End Sub

    Private Sub frmLog_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Resize

        'ListView1.Width = Me.Width - (TreeView1.Width + 40)
        'ListView1.Left = TreeView1.Width + 30
    End Sub

    Private Sub btnFiltrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFiltrar.Click
        If chkNumeroD.Checked = True And txtDocumento.Text = "" Then
            MessageBox.Show("Por Favor Ingrese el Numero del Documento a Buscar" & objDb.ErrorDescription, "Busquedas Log de Auditoria", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            If CheckBox1.Checked = False And CheckBox2.Checked = False And CheckBox3.Checked = False And chkNumeroD.Checked = False Then
                MessageBox.Show("Por Favor Seleccione un Criterio de Búsqueda" & objDb.ErrorDescription, "Busquedas Log de Auditoria", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                Call LoadLogs()
            End If
        End If

    End Sub

    Public Function ListUsers()

        Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsUsers As DataSet
        objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & strUdlfileAut
        objDb.SPName = "SP_LIS_USERS"
        oParams = New Collection
        AddParameter("@TravelAgyBranchId", DbType.Int64, Me.TravelAgyBranchId)
        objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        Try
            If objDb.ExecuteSP(oParams) Then
                dsUsers = objDb.Dataset
                cboGeneral.DataSource = Nothing
                cboGeneral.Items.Clear()
                cboGeneral.DisplayMember = "Login"
                cboGeneral.DataSource = dsUsers.Tables(0)
                objDb = Nothing
            Else
                MessageBox.Show("Imposible Cargar Lista de Usuarios" & objDb.ErrorDescription, "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Imposible Cargar Lista de Usuarios" & ex.Message, "Lista de Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

        'Dim Log As New LogAuditoria.clsLog
        'Dim dsUser As DataSet
        'Dim fRow As DataRow
        'Log.UdlFileName = strUdlfileAut
        'dsUser = Log.ListUsers
        'cboGeneral.Items.Clear()
        'cboGeneral.DisplayMember = "Login"

    End Function

    Private Function AddParameter(ByVal strName As String, ByVal Type As DbType, ByVal Value As String)
        Dim oParam As New SqlClient.SqlParameter
        oParam.ParameterName = strName
        oParam.DbType = Type
        oParam.Value = Value
        oParams.Add(oParam)
    End Function
    Private Function LIstTran()
        Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsTrans As DataSet
        objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & strUdlFile
        objDb.SPName = "SP_LIST_AUT_TRANSACCION"
        oParams = New Collection
        objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        Try
            If objDb.ExecuteSP(oParams) Then
                dsTrans = objDb.Dataset
                CboGeneral2.DataSource = Nothing
                CboGeneral2.Items.Clear()
                CboGeneral2.DisplayMember = "Description"
                CboGeneral2.ValueMember = "TransTypeCode"
                'cboPlan.ValueMember = "SubProductID"
                CboGeneral2.DataSource = dsTrans.Tables(0)
                objDb = Nothing
            Else
                MessageBox.Show("Imposible Cargar Lista de Transacciones" & objDb.ErrorDescription, "Transacciones", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Imposible Cargar Lista de Transacciones" & ex.Message, "Lista de Transacciones", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Function




    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            CheckBox1.Checked = True
            dtpicDesde.Enabled = True
            dtpicHasta.Enabled = True
            CheckBox3.Checked = False
            CheckBox2.Checked = False
            cboGeneral.Enabled = False
            CboGeneral2.Enabled = False
            chkNumeroD.Enabled = False
            txtDocumento.Enabled = False
        End If
    End Sub

    Private Sub CheckBox3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox3.CheckedChanged
        If CheckBox3.Checked = True Then
            CheckBox3.Checked = True
            CheckBox1.Checked = False
            CheckBox2.Checked = False
            dtpicDesde.Enabled = False
            dtpicHasta.Enabled = False
            cboGeneral.Enabled = True
            CboGeneral2.Enabled = False
            chkNumeroD.Enabled = False
            txtDocumento.Enabled = False
        End If
        
    End Sub

    Private Sub CheckBox2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox2.CheckedChanged
        If CheckBox2.Checked = True Then
            CheckBox2.Checked = True
            CboGeneral2.Enabled = True
            cboGeneral.Enabled = False
            CheckBox3.Checked = False
            CheckBox1.Checked = False
            dtpicDesde.Enabled = False
            dtpicHasta.Enabled = False
            chkNumeroD.Enabled = True
        Else
            chkNumeroD.Checked = False
            chkNumeroD.Enabled = False
        End If
    End Sub

    Private Sub chkNumeroD_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkNumeroD.CheckedChanged
        If chkNumeroD.Checked = True Then
            chkNumeroD.Checked = True
            txtDocumento.Enabled = True
        Else
            txtDocumento.Enabled = False
            txtDocumento.Text = ""
            chkNumeroD.Checked = False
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

            Case 9 'Borrar

            Case 10 'Salir

                RaiseEvent Desechar(Me.tagID)
                Me.Dispose()
        End Select
    End Sub
End Class
