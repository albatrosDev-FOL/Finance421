Imports BackOffice.Backoffice
Imports Users.UserMAC
Imports System.Windows.Forms

Namespace Administration
    Public Class frmSearchMAC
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents optFirstName As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cboSucursal = New System.Windows.Forms.ComboBox()
            Me.lblCode = New IntegraMenuUserC.uscLabel()
            Me.optTodos = New System.Windows.Forms.RadioButton()
            Me.chkTodos = New System.Windows.Forms.CheckBox()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.optFirstName = New System.Windows.Forms.RadioButton()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.grdListCustomer = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            CType(Me.grdListCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cboSucursal)
            Me.GroupBox1.Controls.Add(Me.lblCode)
            Me.GroupBox1.Controls.Add(Me.optTodos)
            Me.GroupBox1.Controls.Add(Me.chkTodos)
            Me.GroupBox1.Controls.Add(Me.cmdSearch)
            Me.GroupBox1.Controls.Add(Me.txtValue)
            Me.GroupBox1.Controls.Add(Me.optFirstName)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 0)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(826, 85)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'cboSucursal
            '
            Me.cboSucursal.Enabled = False
            Me.cboSucursal.Location = New System.Drawing.Point(12, 52)
            Me.cboSucursal.Name = "cboSucursal"
            Me.cboSucursal.Size = New System.Drawing.Size(503, 24)
            Me.cboSucursal.TabIndex = 14
            '
            'lblCode
            '
            Me.lblCode.AutoSize = True
            Me.lblCode.Location = New System.Drawing.Point(534, 57)
            Me.lblCode.Name = "lblCode"
            Me.lblCode.Size = New System.Drawing.Size(63, 17)
            Me.lblCode.TabIndex = 13
            Me.lblCode.Text = "Sucursal"
            '
            'optTodos
            '
            Me.optTodos.Checked = True
            Me.optTodos.Location = New System.Drawing.Point(623, 20)
            Me.optTodos.Name = "optTodos"
            Me.optTodos.Size = New System.Drawing.Size(66, 27)
            Me.optTodos.TabIndex = 7
            Me.optTodos.TabStop = True
            Me.optTodos.Text = "Todos"
            '
            'chkTodos
            '
            Me.chkTodos.AutoSize = True
            Me.chkTodos.Location = New System.Drawing.Point(623, 54)
            Me.chkTodos.Name = "chkTodos"
            Me.chkTodos.Size = New System.Drawing.Size(70, 21)
            Me.chkTodos.TabIndex = 6
            Me.chkTodos.Text = "Todas"
            Me.chkTodos.UseVisualStyleBackColor = True
            '
            'cmdSearch
            '
            Me.cmdSearch.Location = New System.Drawing.Point(724, 50)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(90, 26)
            Me.cmdSearch.TabIndex = 4
            Me.cmdSearch.Text = "Buscar"
            '
            'txtValue
            '
            Me.txtValue.Location = New System.Drawing.Point(12, 20)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(503, 22)
            Me.txtValue.TabIndex = 3
            '
            'optFirstName
            '
            Me.optFirstName.Checked = True
            Me.optFirstName.Location = New System.Drawing.Point(538, 20)
            Me.optFirstName.Name = "optFirstName"
            Me.optFirstName.Size = New System.Drawing.Size(76, 27)
            Me.optFirstName.TabIndex = 0
            Me.optFirstName.TabStop = True
            Me.optFirstName.Text = "Nombre"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.grdListCustomer)
            Me.GroupBox2.Location = New System.Drawing.Point(1, 84)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(827, 203)
            Me.GroupBox2.TabIndex = 1
            Me.GroupBox2.TabStop = False
            '
            'grdListCustomer
            '
            Me.grdListCustomer.DataMember = ""
            Me.grdListCustomer.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListCustomer.Location = New System.Drawing.Point(7, 22)
            Me.grdListCustomer.Name = "grdListCustomer"
            Me.grdListCustomer.ReadOnly = True
            Me.grdListCustomer.Size = New System.Drawing.Size(811, 174)
            Me.grdListCustomer.TabIndex = 0
            Me.grdListCustomer.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListCustomer
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Usuario"
            Me.DataGridTextBoxColumn8.Width = 500
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "CodeUser"
            Me.DataGridTextBoxColumn9.Width = 0
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Código"
            Me.DataGridTextBoxColumn7.Width = 200
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Proveedor"
            Me.DataGridTextBoxColumn6.Width = 200
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "ID"
            Me.DataGridTextBoxColumn5.Width = 0
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Apellido"
            Me.DataGridTextBoxColumn4.Width = 200
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn3.Width = 200
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Documento de Identificación"
            Me.DataGridTextBoxColumn2.Width = 200
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'frmSearchMAC
            '
            Me.AcceptButton = Me.cmdSearch
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(877, 315)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSearchMAC"
            Me.Text = "Buscar Usuarios "
            Me.TopMost = True
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            CType(Me.grdListCustomer, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"


        Private mstrNombre As String
        Private mstrSucu As String
        Private mintSucursal As Integer
        Private mblnOK As Boolean
       
        Public bClosing As Boolean
        Public bNewThirdparty As Boolean
        Public frmMdiParent As Form

#End Region

#Region "Properties"

        Public Property Sucu() As String
            Get
                Return mstrSucu
            End Get
            Set(ByVal Value As String)
                mstrSucu = Value
            End Set
        End Property

        Public Property Nombre() As String
            Get
                Return mstrNombre
            End Get
            Set(ByVal Value As String)
                mstrNombre = Value
            End Set
        End Property

        Public Property Sucursal() As Integer
            Get
                Return mintSucursal
            End Get
            Set(ByVal Value As Integer)
                mintSucursal = Value
            End Set
        End Property


        Public Property OK() As Boolean
            Get
                Return mblnOK
            End Get
            Set(ByVal Value As Boolean)
                mblnOK = Value
            End Set
        End Property

#End Region

#Region "Methods"


        Private Sub frmCustomerSearch_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Call ListSucursal()

            Me.cboSucursal.Enabled = True

            Try
                Me.cboSucursal.SelectedIndex = 1
            Catch ex As Exception

            End Try

        End Sub

        Private Sub chkTodos_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles chkTodos.CheckedChanged

            If Me.chkTodos.Checked = True Then
                Me.cboSucursal.Enabled = False
            Else
                Me.cboSucursal.Enabled = True
            End If

        End Sub

        Private Sub optTodos_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles optTodos.CheckedChanged

            If Me.optTodos.Checked = True Then
                Me.txtValue.Text = ""
                Me.txtValue.Enabled = False
            Else
                Me.txtValue.Enabled = True
            End If

        End Sub


        Function ListSucursal(Optional ByVal strName As String = "%")

            Dim objUserMAC As New Users.UserMAC
            Dim dsSucursal As New DataSet

            Try

                objUserMAC.UdlFileName = gstrBackOfficeUDLName
                objUserMAC.Sucursal = strName
                dsSucursal = objUserMAC.ListSucursal

                'RemoveHandler cboSucursal.SelectedIndexChanged, AddressOf cboSucursal_SelectedIndexChanged

                Me.cboSucursal.DataSource = Nothing
                Me.cboSucursal.Items.Clear()
                Me.cboSucursal.DataSource = dsSucursal.Tables(0)
                Me.cboSucursal.ValueMember = "ID"
                Me.cboSucursal.DisplayMember = "Name"

                'AddHandler cboSucursal.SelectedIndexChanged, AddressOf cboSucursal_SelectedIndexChanged

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objUserMAC = Nothing
            End Try
        End Function


        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click

            Dim objUserMAC As New Users.UserMAC
            Dim dsUsuario As New DataSet

            Try

                objUserMAC.UdlFileName = gstrBackOfficeUDLName

                If Me.chkTodos.Checked = True Then
                    objUserMAC.TravelAgyBranchId = 0
                Else
                    objUserMAC.TravelAgyBranchId = Me.cboSucursal.SelectedValue
                End If

                If Me.optTodos.Checked = True Then
                    objUserMAC.Usuario = "%"
                Else
                    objUserMAC.Usuario = "%" + Me.txtValue.Text + "%"
                End If

                dsUsuario = objUserMAC.ListUsuario

                Me.grdListCustomer.DataSource = dsUsuario.Tables(0)
                Me.grdListCustomer.TableStyles(0).MappingName = dsUsuario.Tables(0).TableName
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(0).MappingName = "nombre"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(1).MappingName = "CodeUser"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objUserMAC = Nothing
            End Try

        End Sub


        Private Sub grdListCustomer_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListCustomer.DoubleClick

            If Me.grdListCustomer.DataSource.Rows.Count > 0 Then

                If Me.chkTodos.Checked = True Then
                    Me.Sucu = "%"
                    Me.mintSucursal = 0
                Else
                    Me.Sucu = Me.cboSucursal.Text
                    Me.mintSucursal = Me.cboSucursal.SelectedValue
                End If

                Me.mstrNombre = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 0)

                Me.OK = True
                Me.Close()
            Else
                MessageBox.Show("No hay Items para selecionar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Sub



#End Region



        Friend WithEvents optTodos As System.Windows.Forms.RadioButton
        Friend WithEvents chkTodos As System.Windows.Forms.CheckBox
        Friend WithEvents grdListCustomer As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cboSucursal As System.Windows.Forms.ComboBox
        Friend WithEvents lblCode As System.Windows.Forms.Label
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn

      
      
    End Class

End Namespace