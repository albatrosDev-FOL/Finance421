Namespace Backoffice
    Public Class frmCustomerSearch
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
        Friend WithEvents optLastName As System.Windows.Forms.RadioButton
        Friend WithEvents optDocumentNumber As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents grdListCustomer As System.Windows.Forms.DataGrid
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdNew As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cmdNew = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.optDocumentNumber = New System.Windows.Forms.RadioButton()
            Me.optLastName = New System.Windows.Forms.RadioButton()
            Me.optFirstName = New System.Windows.Forms.RadioButton()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.grdListCustomer = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            CType(Me.grdListCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cmdNew)
            Me.GroupBox1.Controls.Add(Me.cmdSearch)
            Me.GroupBox1.Controls.Add(Me.txtValue)
            Me.GroupBox1.Controls.Add(Me.optDocumentNumber)
            Me.GroupBox1.Controls.Add(Me.optLastName)
            Me.GroupBox1.Controls.Add(Me.optFirstName)
            Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(959, 55)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'cmdNew
            '
            Me.cmdNew.Location = New System.Drawing.Point(808, 21)
            Me.cmdNew.Name = "cmdNew"
            Me.cmdNew.Size = New System.Drawing.Size(38, 28)
            Me.cmdNew.TabIndex = 5
            Me.cmdNew.Text = "Button1"
            Me.cmdNew.Visible = False
            '
            'cmdSearch
            '
            Me.cmdSearch.Location = New System.Drawing.Point(852, 22)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(90, 27)
            Me.cmdSearch.TabIndex = 4
            Me.cmdSearch.Text = "Buscar"
            '
            'txtValue
            '
            Me.txtValue.Location = New System.Drawing.Point(10, 20)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(268, 22)
            Me.txtValue.TabIndex = 3
            '
            'optDocumentNumber
            '
            Me.optDocumentNumber.Location = New System.Drawing.Point(284, 20)
            Me.optDocumentNumber.Name = "optDocumentNumber"
            Me.optDocumentNumber.Size = New System.Drawing.Size(264, 28)
            Me.optDocumentNumber.TabIndex = 2
            Me.optDocumentNumber.Text = "Documento de Identificación"
            '
            'optLastName
            '
            Me.optLastName.Location = New System.Drawing.Point(692, 21)
            Me.optLastName.Name = "optLastName"
            Me.optLastName.Size = New System.Drawing.Size(110, 28)
            Me.optLastName.TabIndex = 1
            Me.optLastName.Text = "Apellido"
            '
            'optFirstName
            '
            Me.optFirstName.Checked = True
            Me.optFirstName.Location = New System.Drawing.Point(558, 20)
            Me.optFirstName.Name = "optFirstName"
            Me.optFirstName.Size = New System.Drawing.Size(112, 28)
            Me.optFirstName.TabIndex = 0
            Me.optFirstName.TabStop = True
            Me.optFirstName.Text = "Nombre"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.grdListCustomer)
            Me.GroupBox2.Location = New System.Drawing.Point(0, 55)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(959, 231)
            Me.GroupBox2.TabIndex = 1
            Me.GroupBox2.TabStop = False
            '
            'grdListCustomer
            '
            Me.grdListCustomer.DataMember = ""
            Me.grdListCustomer.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListCustomer.Location = New System.Drawing.Point(10, 18)
            Me.grdListCustomer.Name = "grdListCustomer"
            Me.grdListCustomer.ReadOnly = True
            Me.grdListCustomer.Size = New System.Drawing.Size(907, 207)
            Me.grdListCustomer.TabIndex = 0
            Me.grdListCustomer.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1, Me.DataGridTableStyle2})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListCustomer
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn8})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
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
            Me.DataGridTextBoxColumn2.HeaderText = "Documento de Identificación"
            Me.DataGridTextBoxColumn2.Width = 200
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn3.Width = 200
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Apellido"
            Me.DataGridTextBoxColumn4.Width = 200

            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "ID"
            Me.DataGridTextBoxColumn5.Width = 0
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdListCustomer
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Tipo de Documento"
            Me.DataGridTextBoxColumn8.Width = 0
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Proveedor"
            Me.DataGridTextBoxColumn6.Width = 200
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Código"
            Me.DataGridTextBoxColumn7.Width = 200
            '
            'frmCustomerSearch
            '
            Me.AcceptButton = Me.cmdSearch
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(971, 298)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmCustomerSearch"
            Me.Text = "Buscar Terceros"
            Me.TopMost = True
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            CType(Me.grdListCustomer, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Private mstrThirdPartyName As String
        Private mintCustomerID As Integer
        Private mintSupplierID As Integer
        Private mintEmployeeID As Integer
        Private mintThridPartyID As Integer
        Private mobjCustomer As Customer.clsCustomer
        Private mobjSupplier As Suppliers.clsSuppliers
        Private mobjEmployee As Employees.clsEmployees
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private mblnOK As Boolean
        Private mblnLastName As Boolean
        Private mintThirdPartyTypeID As Integer
        Private mstrDocumentNumber As String
        Private mstrSearchName As String
        Public bClosing As Boolean
        Public bNewThirdparty As Boolean
        Public frmMdiParent As Form

#End Region

#Region "Properties"
        Public Property ThirdPartyName() As String
            Get
                Return mstrThirdPartyName
            End Get
            Set(ByVal Value As String)
                mstrThirdPartyName = Value
            End Set
        End Property

        Public Property SearchName() As String
            Get
                Return mstrSearchName
            End Get
            Set(ByVal Value As String)
                mstrSearchName = Value
            End Set
        End Property

        Public Property DocumentNumber() As String
            Get
                Return mstrDocumentNumber
            End Get
            Set(ByVal Value As String)
                mstrDocumentNumber = Value
            End Set
        End Property

        Public Property CustomerID() As Integer
            Get
                Return mintCustomerID
            End Get
            Set(ByVal Value As Integer)
                mintCustomerID = Value
            End Set
        End Property

        Public Property SupplierID() As Integer
            Get
                Return mintSupplierID
            End Get
            Set(ByVal Value As Integer)
                mintSupplierID = Value
            End Set
        End Property

        Public Property EmployeeID() As Integer
            Get
                Return mintEmployeeID
            End Get
            Set(ByVal Value As Integer)
                mintEmployeeID = Value
            End Set
        End Property

        Public Property ThridPartyID() As Integer
            Get
                Return mintThridPartyID
            End Get
            Set(ByVal Value As Integer)
                mintThridPartyID = Value
            End Set
        End Property

        Public Property Customer() As Customer.clsCustomer
            Get
                Return mobjCustomer
            End Get
            Set(ByVal Value As Customer.clsCustomer)
                mobjCustomer = Value
            End Set
        End Property

        Public Property Supplier() As Suppliers.clsSuppliers
            Get
                Return mobjSupplier
            End Get
            Set(ByVal Value As Suppliers.clsSuppliers)
                mobjSupplier = Value
            End Set
        End Property

        Public Property Employee() As Employees.clsEmployees
            Get
                Return mobjEmployee
            End Get
            Set(ByVal Value As Employees.clsEmployees)
                mobjEmployee = Value
            End Set
        End Property

        Public Property ThridParty() As ThirdParties.clsThirdParties
            Get
                Return mobjThridParty
            End Get
            Set(ByVal Value As ThirdParties.clsThirdParties)
                mobjThridParty = Value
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

        Public Property LastName() As Boolean
            Get
                Return mblnLastName
            End Get
            Set(ByVal Value As Boolean)
                Me.optLastName.Visible = Value
            End Set
        End Property

        Public Property ThirdPartyTypeID() As Integer
            Get
                Return mintThirdPartyTypeID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyTypeID = Value
            End Set
        End Property
#End Region

#Region "Methods"
        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            If Me.optDocumentNumber.Checked = False And _
               Me.optFirstName.Checked = False And _
               Me.optLastName.Checked = False Then
                MessageBox.Show("Falta Selecionar un criterio de busqueda", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Else
                Select Case Me.ThirdPartyTypeID
                    Case 1 'Clientes
                        Call mListCustomer()

                    Case 2 'Proveedores
                        Call mListSupplier()

                    Case 3 'Tiqueteadores
                        Call mListAgent()

                    Case 4 'Vendedores
                        Call mListSalesMan()

                    Case Else 'Terceros en General
                        Call mListThridParty()
                End Select
            End If
        End Sub

        Private Sub mListCustomer()
            Dim objCustomer As New Customer.clsCustomer
            Dim objDataSet As DataSet

            Try
                With objCustomer
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    .ThirdParty.DocumentNumber = "%"
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"

                    If Me.optDocumentNumber.Checked = True Then
                        .ThirdParty.DocumentNumber = .ThirdParty.DocumentNumber & Me.txtValue.Text & "%"
                    End If

                    If Me.optFirstName.Checked = True Then
                        .ThirdParty.FirstName = .ThirdParty.FirstName & Me.txtValue.Text & "%"

                    End If

                    If Me.optLastName.Checked = True Then
                        .ThirdParty.LastName = .ThirdParty.LastName & Me.txtValue.Text & "%"

                    End If

                    objDataSet = .List
                End With

                Me.grdListCustomer.DataSource = objDataSet.Tables(0)
                Me.grdListCustomer.TableStyles(0).MappingName = objDataSet.Tables(0).TableName
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(4).MappingName = "DocumentTypeID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objCustomer = Nothing
                objDataSet = Nothing
            End Try
        End Sub

        Private Sub mListSupplier()
            Dim objSupplier As New Suppliers.clsSuppliers
            Dim objDataSet As DataSet

            Try
                With objSupplier
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    .ThirdParty.DocumentNumber = "%"
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"

                    If Me.optDocumentNumber.Checked = True Then
                        .ThirdParty.DocumentNumber = .ThirdParty.DocumentNumber & Me.txtValue.Text & "%"
                    End If

                    If Me.optFirstName.Checked = True Then
                        .ThirdParty.FirstName = .ThirdParty.FirstName & Me.txtValue.Text & "%"

                    End If

                    If Me.optLastName.Checked = True Then
                        .ThirdParty.LastName = .ThirdParty.LastName & Me.txtValue.Text & "%"

                    End If

                    objDataSet = .List
                End With

                Me.grdListCustomer.DataSource = objDataSet.Tables(0)
                Me.grdListCustomer.TableStyles(1).MappingName = objDataSet.Tables(0).TableName
                Me.grdListCustomer.TableStyles(1).GridColumnStyles(0).MappingName = "ID"
                Me.grdListCustomer.TableStyles(1).GridColumnStyles(1).MappingName = "FirstName"
                Me.grdListCustomer.TableStyles(1).GridColumnStyles(2).MappingName = "AmadeusIataCode"
                Me.grdListCustomer.TableStyles(1).GridColumnStyles(3).MappingName = "DocumentTypeID"



            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objSupplier = Nothing
                objDataSet = Nothing
            End Try
        End Sub

        Private Sub mListAgent()
            Dim objEmployee As Employees.clsEmployees
            Dim objDataSet As DataSet

            Try
                objEmployee = New Employees.clsEmployees
                With objEmployee
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    .EmployeeTypeID = 2
                    .ThirdParty.DocumentNumber = "%"
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"

                    If Me.optDocumentNumber.Checked = True Then
                        .ThirdParty.DocumentNumber = .ThirdParty.DocumentNumber & Me.txtValue.Text & "%"
                    End If

                    If Me.optFirstName.Checked = True Then
                        .ThirdParty.FirstName = .ThirdParty.FirstName & Me.txtValue.Text & "%"

                    End If

                    If Me.optLastName.Checked = True Then
                        .ThirdParty.LastName = .ThirdParty.LastName & Me.txtValue.Text & "%"

                    End If

                    objDataSet = .List
                End With

                Me.grdListCustomer.DataSource = objDataSet.Tables(0)
                Me.grdListCustomer.TableStyles(0).MappingName = objDataSet.Tables(0).TableName
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(4).MappingName = "DocumentTypeID"
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objEmployee = Nothing
                objDataSet = Nothing
            End Try
        End Sub

        Private Sub mListSalesMan()
            Dim objEmployee As New Employees.clsEmployees
            Dim objDataSet As DataSet

            Try
                With objEmployee
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    .EmployeeTypeID = 1
                    .ThirdParty.DocumentNumber = "%"
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"

                    If Me.optDocumentNumber.Checked = True Then
                        .ThirdParty.DocumentNumber = .ThirdParty.DocumentNumber & Me.txtValue.Text & "%"
                    End If

                    If Me.optFirstName.Checked = True Then
                        .ThirdParty.FirstName = .ThirdParty.FirstName & Me.txtValue.Text & "%"

                    End If

                    If Me.optLastName.Checked = True Then
                        .ThirdParty.LastName = .ThirdParty.LastName & Me.txtValue.Text & "%"

                    End If

                    objDataSet = .List
                End With

                Me.grdListCustomer.DataSource = objDataSet.Tables(0)
                Me.grdListCustomer.TableStyles(0).MappingName = objDataSet.Tables(0).TableName
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(4).MappingName = "DocumentTypeID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objEmployee = Nothing
                objDataSet = Nothing
            End Try
        End Sub

        Private Sub mListThridParty()
            Dim objThridParty As New ThirdParties.clsThirdParties
            Dim objDataSet As DataSet

            Try
                With objThridParty
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    .DocumentNumber = "%"
                    .FirstName = "%"
                    .LastName = "%"

                    If Me.optDocumentNumber.Checked = True Then
                        .DocumentNumber = .DocumentNumber & Me.txtValue.Text & "%"
                    End If

                    If Me.optFirstName.Checked = True Then
                        .FirstName = .FirstName & Me.txtValue.Text & "%"

                    End If

                    If Me.optLastName.Checked = True Then
                        .LastName = .LastName & Me.txtValue.Text & "%"

                    End If

                    objDataSet = .List
                End With

                Me.grdListCustomer.DataSource = objDataSet.Tables(0)
                Me.grdListCustomer.TableStyles(0).MappingName = objDataSet.Tables(0).TableName
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(4).MappingName = "DocumentTypeID"
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objThridParty = Nothing
                objDataSet = Nothing
            End Try
        End Sub

        Private Sub grdListCustomer_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListCustomer.DoubleClick
            If Me.grdListCustomer.DataSource.Rows.Count > 0 Then
                Select Case Me.ThirdPartyTypeID
                    Case 1 'Clientes
                        Call mLoadCustomer()

                    Case 2 'Proveedores
                        Call mLoadSupplier()

                    Case 3 'Tiqueteadores
                        Call mLoadAgent()

                    Case 4 'Vendedores
                        Call mLoadAgent()

                    Case Else 'Otros Terceros
                        Call mLoadThridParty()
                End Select

                Me.OK = True

                Me.Close()
            Else
                MessageBox.Show("No hay Items para selecionar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Sub

        Private Sub mLoadCustomer()
            Dim objCustomer As New Customer.clsCustomer

            Try
                With objCustomer
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 0)
                    .ThirdParty.DocumentNumber = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 1)
                    .Load()

                    mobjCustomer = objCustomer
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objCustomer = Nothing
            End Try

            Me.CustomerID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 0)
            Me.ThirdPartyName = IIf(Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 4) <> 4, Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 2) & " " & Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 3), Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 2))

        End Sub

        Private Sub mLoadSupplier()
            Dim objSupplier As New Suppliers.clsSuppliers

            Try
                With objSupplier
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 0)
                    .Load()

                    mobjSupplier = objSupplier
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objSupplier = Nothing
            End Try

            Me.SupplierID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 0)
            Me.ThirdPartyName = IIf(Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 3) <> 4, Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 1) & " " & Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 2), Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 1))

        End Sub

        Private Sub mLoadAgent()
            Dim objEmployee As New Employees.clsEmployees

            Try
                With objEmployee
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 0)
                    .Load()

                    Me.Employee = objEmployee
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objEmployee = Nothing
            End Try

            Me.EmployeeID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 0)
            Me.ThirdPartyName = IIf(Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 4) <> 4, Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 2) & " " & Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 3), Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 2))

        End Sub

        Private Sub mLoadThridParty()
            Dim objThridParty As New ThirdParties.clsThirdParties

            Try
                With objThridParty
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 0)
                    .Load()

                    Me.ThridParty = objThridParty
                    Me.ThridPartyID = .ID
                    Me.ThirdPartyName = IIf(.DocumentTypeID <> 4, .FirstName & Space(2) & .LastName, .FirstName)
                    Me.DocumentNumber = .DocumentNumber

                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objThridParty = Nothing
            End Try

            Me.ThridPartyID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 0)

        End Sub

        Private Sub frmCustomerSearch_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Me.Text = mstrSearchName
            Me.OK = False

        End Sub
#End Region


        Private Sub cmdNew_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdNew.Click
            bNewThirdparty = True
            Me.Hide()


            'Dim ofrmCustomer As New frmCustomer
            'ofrmCustomer.MdiParent = Me.frmMdiParent
            'ofrmCustomer.Show()
            'ACA
        End Sub

        Private Sub grdListCustomer_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdListCustomer.Navigate

        End Sub
    End Class

End Namespace
