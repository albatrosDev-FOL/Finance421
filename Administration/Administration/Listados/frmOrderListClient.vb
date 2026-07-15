Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmOrderListClient
        Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grpAgencia As System.Windows.Forms.GroupBox
        Friend WithEvents cboListTravelAgencyBranch As System.Windows.Forms.ComboBox
        Friend WithEvents lblSucursal As System.Windows.Forms.Label
        Friend WithEvents chkOne As System.Windows.Forms.CheckBox
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        Friend WithEvents grpOrder As System.Windows.Forms.GroupBox
        Friend WithEvents chkAlfabetico As System.Windows.Forms.CheckBox
        Friend WithEvents chkDocumento As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents cboListType As System.Windows.Forms.ComboBox
        Friend WithEvents chkOneType As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllType As System.Windows.Forms.CheckBox
        Friend WithEvents lblType As System.Windows.Forms.Label
        Friend WithEvents cboSalesMan As System.Windows.Forms.ComboBox
        Friend WithEvents cboAgent As System.Windows.Forms.ComboBox
        Friend WithEvents lblAgent As System.Windows.Forms.Label
        Friend WithEvents chkOneAgent As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllAgent As System.Windows.Forms.CheckBox
        Friend WithEvents lblSalesMan As System.Windows.Forms.Label
        Friend WithEvents chkOneSalesMan As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllSalesMan As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.grpAgencia = New System.Windows.Forms.GroupBox()
            Me.cboListTravelAgencyBranch = New System.Windows.Forms.ComboBox()
            Me.lblSucursal = New IntegraMenuUserC.uscLabel()
            Me.chkOne = New System.Windows.Forms.CheckBox()
            Me.chkAll = New System.Windows.Forms.CheckBox()
            Me.grpOrder = New System.Windows.Forms.GroupBox()
            Me.chkAlfabetico = New System.Windows.Forms.CheckBox()
            Me.chkDocumento = New System.Windows.Forms.CheckBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cboListType = New System.Windows.Forms.ComboBox()
            Me.lblType = New IntegraMenuUserC.uscLabel()
            Me.chkOneType = New System.Windows.Forms.CheckBox()
            Me.chkAllType = New System.Windows.Forms.CheckBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.cboAgent = New System.Windows.Forms.ComboBox()
            Me.lblAgent = New IntegraMenuUserC.uscLabel()
            Me.chkOneAgent = New System.Windows.Forms.CheckBox()
            Me.chkAllAgent = New System.Windows.Forms.CheckBox()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.cboSalesMan = New System.Windows.Forms.ComboBox()
            Me.lblSalesMan = New IntegraMenuUserC.uscLabel()
            Me.chkOneSalesMan = New System.Windows.Forms.CheckBox()
            Me.chkAllSalesMan = New System.Windows.Forms.CheckBox()
            Me.grpAgencia.SuspendLayout()
            Me.grpOrder.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            Me.SuspendLayout()
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(259, 368)
            Me.btnAceptar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(68, 22)
            Me.btnAceptar.TabIndex = 5
            Me.btnAceptar.Text = "Aceptar"
            '
            'grpAgencia
            '
            Me.grpAgencia.Controls.Add(Me.cboListTravelAgencyBranch)
            Me.grpAgencia.Controls.Add(Me.lblSucursal)
            Me.grpAgencia.Controls.Add(Me.chkOne)
            Me.grpAgencia.Controls.Add(Me.chkAll)
            Me.grpAgencia.Location = New System.Drawing.Point(4, 288)
            Me.grpAgencia.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grpAgencia.Name = "grpAgencia"
            Me.grpAgencia.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grpAgencia.Size = New System.Drawing.Size(327, 67)
            Me.grpAgencia.TabIndex = 4
            Me.grpAgencia.TabStop = False
            Me.grpAgencia.Text = "Oficinas"
            '
            'cboListTravelAgencyBranch
            '
            Me.cboListTravelAgencyBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranch.Location = New System.Drawing.Point(72, 42)
            Me.cboListTravelAgencyBranch.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cboListTravelAgencyBranch.Name = "cboListTravelAgencyBranch"
            Me.cboListTravelAgencyBranch.Size = New System.Drawing.Size(138, 21)
            Me.cboListTravelAgencyBranch.TabIndex = 3
            Me.cboListTravelAgencyBranch.Visible = False
            '
            'lblSucursal
            '
            Me.lblSucursal.Location = New System.Drawing.Point(12, 45)
            Me.lblSucursal.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblSucursal.Name = "lblSucursal"
            Me.lblSucursal.Size = New System.Drawing.Size(50, 15)
            Me.lblSucursal.TabIndex = 2
            Me.lblSucursal.Text = "Sucursal"
            Me.lblSucursal.Visible = False
            '
            'chkOne
            '
            Me.chkOne.Location = New System.Drawing.Point(190, 15)
            Me.chkOne.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.chkOne.Name = "chkOne"
            Me.chkOne.Size = New System.Drawing.Size(122, 23)
            Me.chkOne.TabIndex = 1
            Me.chkOne.Text = "Una Oficina"
            '
            'chkAll
            '
            Me.chkAll.Checked = True
            Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAll.Location = New System.Drawing.Point(14, 15)
            Me.chkAll.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.chkAll.Name = "chkAll"
            Me.chkAll.Size = New System.Drawing.Size(125, 23)
            Me.chkAll.TabIndex = 0
            Me.chkAll.Text = "Todas"
            '
            'grpOrder
            '
            Me.grpOrder.Controls.Add(Me.chkAlfabetico)
            Me.grpOrder.Controls.Add(Me.chkDocumento)
            Me.grpOrder.Location = New System.Drawing.Point(4, 4)
            Me.grpOrder.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grpOrder.Name = "grpOrder"
            Me.grpOrder.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grpOrder.Size = New System.Drawing.Size(327, 59)
            Me.grpOrder.TabIndex = 3
            Me.grpOrder.TabStop = False
            Me.grpOrder.Text = "Ordenamiento"
            '
            'chkAlfabetico
            '
            Me.chkAlfabetico.Location = New System.Drawing.Point(190, 23)
            Me.chkAlfabetico.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.chkAlfabetico.Name = "chkAlfabetico"
            Me.chkAlfabetico.Size = New System.Drawing.Size(133, 22)
            Me.chkAlfabetico.TabIndex = 1
            Me.chkAlfabetico.Text = "Alfabetico"
            '
            'chkDocumento
            '
            Me.chkDocumento.Checked = True
            Me.chkDocumento.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkDocumento.Location = New System.Drawing.Point(14, 23)
            Me.chkDocumento.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.chkDocumento.Name = "chkDocumento"
            Me.chkDocumento.Size = New System.Drawing.Size(169, 22)
            Me.chkDocumento.TabIndex = 0
            Me.chkDocumento.Text = "Por Documento"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cboListType)
            Me.GroupBox1.Controls.Add(Me.lblType)
            Me.GroupBox1.Controls.Add(Me.chkOneType)
            Me.GroupBox1.Controls.Add(Me.chkAllType)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 69)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox1.Size = New System.Drawing.Size(327, 67)
            Me.GroupBox1.TabIndex = 6
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Tipo de cliente"
            '
            'cboListType
            '
            Me.cboListType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListType.Location = New System.Drawing.Point(72, 42)
            Me.cboListType.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cboListType.Name = "cboListType"
            Me.cboListType.Size = New System.Drawing.Size(138, 21)
            Me.cboListType.TabIndex = 3
            Me.cboListType.Visible = False
            '
            'lblType
            '
            Me.lblType.Location = New System.Drawing.Point(12, 45)
            Me.lblType.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblType.Name = "lblType"
            Me.lblType.Size = New System.Drawing.Size(50, 15)
            Me.lblType.TabIndex = 2
            Me.lblType.Text = "Tipos"
            Me.lblType.Visible = False
            '
            'chkOneType
            '
            Me.chkOneType.Location = New System.Drawing.Point(190, 15)
            Me.chkOneType.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.chkOneType.Name = "chkOneType"
            Me.chkOneType.Size = New System.Drawing.Size(134, 23)
            Me.chkOneType.TabIndex = 1
            Me.chkOneType.Text = "Un tipo"
            '
            'chkAllType
            '
            Me.chkAllType.Checked = True
            Me.chkAllType.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllType.Location = New System.Drawing.Point(14, 15)
            Me.chkAllType.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.chkAllType.Name = "chkAllType"
            Me.chkAllType.Size = New System.Drawing.Size(125, 23)
            Me.chkAllType.TabIndex = 0
            Me.chkAllType.Text = "Todos"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.cboAgent)
            Me.GroupBox2.Controls.Add(Me.lblAgent)
            Me.GroupBox2.Controls.Add(Me.chkOneAgent)
            Me.GroupBox2.Controls.Add(Me.chkAllAgent)
            Me.GroupBox2.Location = New System.Drawing.Point(4, 215)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox2.Size = New System.Drawing.Size(327, 67)
            Me.GroupBox2.TabIndex = 7
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Tiqueteadores"
            '
            'cboAgent
            '
            Me.cboAgent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboAgent.Location = New System.Drawing.Point(72, 42)
            Me.cboAgent.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cboAgent.Name = "cboAgent"
            Me.cboAgent.Size = New System.Drawing.Size(138, 21)
            Me.cboAgent.TabIndex = 14
            Me.cboAgent.Visible = False
            '
            'lblAgent
            '
            Me.lblAgent.Location = New System.Drawing.Point(12, 45)
            Me.lblAgent.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblAgent.Name = "lblAgent"
            Me.lblAgent.Size = New System.Drawing.Size(50, 15)
            Me.lblAgent.TabIndex = 2
            Me.lblAgent.Text = "Tiqueador"
            Me.lblAgent.Visible = False
            '
            'chkOneAgent
            '
            Me.chkOneAgent.Location = New System.Drawing.Point(190, 9)
            Me.chkOneAgent.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.chkOneAgent.Name = "chkOneAgent"
            Me.chkOneAgent.Size = New System.Drawing.Size(122, 23)
            Me.chkOneAgent.TabIndex = 1
            Me.chkOneAgent.Text = "Un tiqueteador"
            '
            'chkAllAgent
            '
            Me.chkAllAgent.Checked = True
            Me.chkAllAgent.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllAgent.Location = New System.Drawing.Point(14, 15)
            Me.chkAllAgent.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.chkAllAgent.Name = "chkAllAgent"
            Me.chkAllAgent.Size = New System.Drawing.Size(125, 23)
            Me.chkAllAgent.TabIndex = 0
            Me.chkAllAgent.Text = "Todos"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.cboSalesMan)
            Me.GroupBox3.Controls.Add(Me.lblSalesMan)
            Me.GroupBox3.Controls.Add(Me.chkOneSalesMan)
            Me.GroupBox3.Controls.Add(Me.chkAllSalesMan)
            Me.GroupBox3.Location = New System.Drawing.Point(4, 142)
            Me.GroupBox3.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox3.Size = New System.Drawing.Size(327, 67)
            Me.GroupBox3.TabIndex = 8
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Vendedores"
            '
            'cboSalesMan
            '
            Me.cboSalesMan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboSalesMan.Location = New System.Drawing.Point(72, 43)
            Me.cboSalesMan.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cboSalesMan.Name = "cboSalesMan"
            Me.cboSalesMan.Size = New System.Drawing.Size(138, 21)
            Me.cboSalesMan.TabIndex = 9
            Me.cboSalesMan.Visible = False
            '
            'lblSalesMan
            '
            Me.lblSalesMan.Location = New System.Drawing.Point(12, 46)
            Me.lblSalesMan.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblSalesMan.Name = "lblSalesMan"
            Me.lblSalesMan.Size = New System.Drawing.Size(50, 15)
            Me.lblSalesMan.TabIndex = 2
            Me.lblSalesMan.Text = "Vendedor"
            Me.lblSalesMan.Visible = False
            '
            'chkOneSalesMan
            '
            Me.chkOneSalesMan.Location = New System.Drawing.Point(190, 15)
            Me.chkOneSalesMan.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.chkOneSalesMan.Name = "chkOneSalesMan"
            Me.chkOneSalesMan.Size = New System.Drawing.Size(122, 23)
            Me.chkOneSalesMan.TabIndex = 1
            Me.chkOneSalesMan.Text = "Un vendedor"
            '
            'chkAllSalesMan
            '
            Me.chkAllSalesMan.Checked = True
            Me.chkAllSalesMan.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllSalesMan.Location = New System.Drawing.Point(14, 15)
            Me.chkAllSalesMan.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.chkAllSalesMan.Name = "chkAllSalesMan"
            Me.chkAllSalesMan.Size = New System.Drawing.Size(125, 23)
            Me.chkAllSalesMan.TabIndex = 0
            Me.chkAllSalesMan.Text = "Todos"
            '
            'frmOrderListClient
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(342, 401)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.grpAgencia)
            Me.Controls.Add(Me.grpOrder)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmOrderListClient"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Seleccion Reporte"
            Me.grpAgencia.ResumeLayout(False)
            Me.grpOrder.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox3.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Dim intOrderList As Integer
        Dim intAgency As Integer
        Dim intSalesMan As Integer
        Dim intAgent As Integer
        Dim intCustomerType As Integer
        Dim strFilterText As String
        Dim oParams As Collection

        Public Property OrderList() As Integer
            Get
                Return intOrderList
            End Get
            Set(ByVal Value As Integer)
                intOrderList = Value
            End Set
        End Property
        Public Property Agency() As Integer
            Get
                Return intAgency
            End Get
            Set(ByVal Value As Integer)
                intAgency = Value
            End Set
        End Property

        Public Property SalesMan() As Integer
            Get
                Return intSalesMan
            End Get
            Set(ByVal Value As Integer)
                intSalesMan = Value
            End Set
        End Property

        Public Property Agent() As Integer
            Get
                Return intAgent
            End Get
            Set(ByVal Value As Integer)
                intAgent = Value
            End Set
        End Property
        Public Property CustomerType() As Integer
            Get
                Return intCustomerType
            End Get
            Set(ByVal Value As Integer)
                intCustomerType = Value
            End Set
        End Property
        Public ReadOnly Property FilterText() As String
            Get
                'Call GenerateFilterText()
                Return strFilterText
            End Get
        End Property
        Private Sub chkOne_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkOne.CheckedChanged
            If chkOne.Checked = True Then
                chkAll.Checked = False
                lblSucursal.Visible = True
                cboListTravelAgencyBranch.Visible = True
            End If
            Dim dsTravelAgencyBranches As New DataSet
            Dim tblBranches As New DataTable("Branches")
            tblBranches.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblBranches.Columns.Add("Name", System.Type.GetType("System.String"))
            dsTravelAgencyBranches.Tables.Add(tblBranches)
            Dim dsCopy As DataSet = dsTravelAgencyBranches.Clone()

            Dim objOficce As Object

            For Each objOficce In gcolTravelAgencyBranches

                Dim drNewRow As DataRow = _
                    dsTravelAgencyBranches.Tables("Branches").NewRow

                drNewRow("ID") = objOficce.ID
                drNewRow("Name") = objOficce.Name
                dsTravelAgencyBranches.Tables("Branches").Rows.Add(drNewRow)

                Dim drNewRow1 As DataRow = _
                                dsCopy.Tables("Branches").NewRow

                drNewRow1("ID") = objOficce.ID
                drNewRow1("Name") = objOficce.Name
                dsCopy.Tables("Branches").Rows.Add(drNewRow1)

            Next
            objOficce = Nothing
            Me.cboListTravelAgencyBranch.DataSource = dsTravelAgencyBranches.Tables(0)
            Me.cboListTravelAgencyBranch.DisplayMember = "Name"
            Me.cboListTravelAgencyBranch.ValueMember = "ID"

        End Sub

        Private Sub chkDocumento_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkDocumento.CheckedChanged
            If chkDocumento.Checked = True Then
                chkAlfabetico.Checked = False
            Else
                chkAlfabetico.Checked = True
            End If
        End Sub

        Private Sub chkAlfabetico_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAlfabetico.CheckedChanged
            If chkAlfabetico.Checked = True Then
                chkDocumento.Checked = False
            End If
        End Sub

        Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged
            If chkAll.Checked = True Then
                chkOne.Checked = False
                lblSucursal.Visible = False
                cboListTravelAgencyBranch.Visible = False
            Else
                chkOne.Checked = True
                lblSucursal.Visible = True
                cboListTravelAgencyBranch.Visible = True
            End If
        End Sub

        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
            Call AssignProperties()
            Me.Hide()
        End Sub
        Private Sub AssignProperties()
            If chkDocumento.Checked = True Then
                Me.OrderList = 0
            Else
                Me.OrderList = 1
            End If
            If chkAll.Checked = True Then
                Me.Agency = 0
            Else
                Me.Agency = Me.cboListTravelAgencyBranch.SelectedValue
            End If

            If chkAllAgent.Checked = True Then
                Me.Agent = 0
            Else
                Me.Agent = Me.cboAgent.SelectedValue
            End If

            If chkAllSalesMan.Checked = True Then
                Me.SalesMan = 0
            Else
                Me.SalesMan = Me.cboSalesMan.SelectedValue
            End If

            If chkAllType.Checked = True Then
                Me.CustomerType = 0
            Else
                Me.CustomerType = Me.cboListType.SelectedValue
            End If

            If Me.Agency = 0 Then
                strFilterText = "Sucursal: Todas "
            Else
                strFilterText = "Sucursal: " & Me.cboListTravelAgencyBranch.Text
            End If

            If Me.Agent = 0 Then
                strFilterText = strFilterText & " - " & " Tiqueteador: Todos"
            Else
                strFilterText = strFilterText & " - " & " Tiqueteador: " & Me.cboAgent.Text
            End If

            If Me.SalesMan = 0 Then
                strFilterText = strFilterText & " - " & " Vendedor: Todos"
            Else
                strFilterText = strFilterText & " - " & " Vendedor: " & Me.cboSalesMan.Text
            End If

            If Me.CustomerType = 0 Then
                strFilterText = strFilterText & " - " & " Tipo cliente: Todos"
            Else
                strFilterText = strFilterText & " - " & " Tipo cliente: " & Me.cboListType.Text
            End If

        End Sub
        Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Me.Hide()
        End Sub

        Private Sub chkOneType_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkOneType.CheckedChanged
            If chkOneType.Checked = True Then
                chkAllType.Checked = False
                If (cboListType.Items.Count = 0) Then
                    Call gLoadComboBoxWithBasicTables("CustomerType", cboListType)
                End If
                lblType.Visible = True
                cboListType.Visible = True
            End If


        End Sub

        Private Sub chkAllType_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllType.CheckedChanged
            If chkAllType.Checked = True Then
                chkOneType.Checked = False
                lblType.Visible = False
                cboListType.Visible = False
            Else
                chkOneType.Checked = True
                lblType.Visible = True
                cboListType.Visible = True
            End If
        End Sub
        Private Sub LoadEmployees()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation


            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "SP_LIST_SALES_AGENT_EMPLOYEES"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            oParams = New Collection
            AddParameter("@TRAVELAGENCYBRANCHID", gintTravelAgencyBranchID, DbType.Int64)

            Try

                If objDb.ExecuteSP(oParams) Then

                    cboAgent.DataSource = objDb.Dataset.Tables(0)
                    cboAgent.ValueMember = "ID"
                    cboAgent.DisplayMember = "NAME"

                    cboSalesMan.DataSource = objDb.Dataset.Tables(1)
                    cboSalesMan.ValueMember = "ID"
                    cboSalesMan.DisplayMember = "NAME"

                    objDb = Nothing
                Else
                    MessageBox.Show("Imposible Traer listado Empleados", "Listado Empleados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Empleados", "Listado Empleados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub
        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)

        End Function

        Private Sub chkAllSalesMan_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSalesMan.CheckedChanged
            If chkAllSalesMan.Checked = True Then
                chkOneSalesMan.Checked = False
                lblSalesMan.Visible = False
                cboSalesMan.Visible = False
            Else
                chkOneSalesMan.Checked = True
                lblSalesMan.Visible = True
                cboSalesMan.Visible = True
            End If
        End Sub
        Private Sub chkOneSalesMan_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkOneSalesMan.CheckedChanged
            If chkOneSalesMan.Checked = True Then
                chkAllSalesMan.Checked = False
                If (cboSalesMan.Items.Count = 0) Then
                    Call LoadEmployees()
                End If
                lblSalesMan.Visible = True
                cboSalesMan.Visible = True
            End If
        End Sub

        Private Sub chkAllAgent_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllAgent.CheckedChanged
            If chkAllAgent.Checked = True Then
                chkOneAgent.Checked = False
                lblAgent.Visible = False
                cboAgent.Visible = False
            Else
                chkOneAgent.Checked = True
                lblAgent.Visible = True
                cboAgent.Visible = True
            End If
        End Sub

        Private Sub chkOneAgent_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkOneAgent.CheckedChanged
            If chkOneAgent.Checked = True Then
                chkAllAgent.Checked = False
                If (cboAgent.Items.Count = 0) Then
                    Call LoadEmployees()
                End If
                lblAgent.Visible = True
                cboAgent.Visible = True
            End If
        End Sub
        Private Sub GenerateFilterText()

            Call AssignProperties()
            strFilterText = ""


            If Me.Agency = 0 Then
                strFilterText = "Sucursal: Todas "
            Else
                strFilterText = "Sucursal: " & Me.cboListTravelAgencyBranch.SelectedText
            End If

            If Me.Agent = 0 Then
                strFilterText = strFilterText & " - " & " Tiqueteador: Todos"
            Else
                strFilterText = strFilterText & " - " & " Tiqueteador: " & Me.cboAgent.SelectedText
            End If

            If Me.SalesMan = 0 Then
                strFilterText = strFilterText & " - " & " Vendedor: Todos"
            Else
                strFilterText = strFilterText & " - " & " Vendedor: " & Me.cboSalesMan.SelectedText
            End If

            If Me.CustomerType = 0 Then
                strFilterText = strFilterText & " - " & " Tipo cliente: Todos"
            Else
                strFilterText = strFilterText & " - " & " Tipo cliente: " & Me.cboListType.SelectedText
            End If
        End Sub
    End Class
End Namespace

