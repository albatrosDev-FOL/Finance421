Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmRCCustomerSearch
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
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents grdListCustomer As System.Windows.Forms.DataGrid
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtLastname As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents txtFirstName As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.txtLastname = New System.Windows.Forms.TextBox()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.txtFirstName = New System.Windows.Forms.TextBox()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.grdListCustomer = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            CType(Me.grdListCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Controls.Add(Me.txtLastname)
            Me.GroupBox1.Controls.Add(Me.lblCustomer)
            Me.GroupBox1.Controls.Add(Me.txtFirstName)
            Me.GroupBox1.Controls.Add(Me.cmdSearch)
            Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox1.Size = New System.Drawing.Size(440, 45)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(192, 18)
            Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(47, 13)
            Me.Label5.TabIndex = 66
            Me.Label5.Text = "Apellido:"
            '
            'txtLastname
            '
            Me.txtLastname.Location = New System.Drawing.Point(243, 16)
            Me.txtLastname.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtLastname.MaxLength = 20
            Me.txtLastname.Name = "txtLastname"
            Me.txtLastname.Size = New System.Drawing.Size(121, 20)
            Me.txtLastname.TabIndex = 1
            '
            'lblCustomer
            '
            Me.lblCustomer.AutoSize = True
            Me.lblCustomer.Location = New System.Drawing.Point(11, 17)
            Me.lblCustomer.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(47, 13)
            Me.lblCustomer.TabIndex = 64
            Me.lblCustomer.Text = "Nombre:"
            '
            'txtFirstName
            '
            Me.txtFirstName.Location = New System.Drawing.Point(84, 15)
            Me.txtFirstName.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtFirstName.MaxLength = 20
            Me.txtFirstName.Name = "txtFirstName"
            Me.txtFirstName.Size = New System.Drawing.Size(104, 20)
            Me.txtFirstName.TabIndex = 0
            '
            'cmdSearch
            '
            Me.cmdSearch.Location = New System.Drawing.Point(368, 14)
            Me.cmdSearch.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(68, 22)
            Me.cmdSearch.TabIndex = 2
            Me.cmdSearch.Text = "Buscar"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.grdListCustomer)
            Me.GroupBox2.Location = New System.Drawing.Point(0, 45)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox2.Size = New System.Drawing.Size(440, 150)
            Me.GroupBox2.TabIndex = 1
            Me.GroupBox2.TabStop = False
            '
            'grdListCustomer
            '
            Me.grdListCustomer.DataMember = ""
            Me.grdListCustomer.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListCustomer.Location = New System.Drawing.Point(8, 15)
            Me.grdListCustomer.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grdListCustomer.Name = "grdListCustomer"
            Me.grdListCustomer.Size = New System.Drawing.Size(428, 128)
            Me.grdListCustomer.TabIndex = 0
            Me.grdListCustomer.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListCustomer
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4})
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
            'frmRCCustomerSearch
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(451, 203)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmRCCustomerSearch"
            Me.Text = "Buscar Cliente"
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
        Private mstrFirstName As String
        Private mstrLastName As String
        Private mstrIdentificationNumber As String

#End Region

#Region "Properties"
        Public Property FirstName() As String
            Get
                Return mstrFirstName
            End Get
            Set(ByVal Value As String)
                mstrFirstName = Value
            End Set
        End Property

        Public Property LastName() As String
            Get
                Return mstrLastName
            End Get
            Set(ByVal Value As String)
                mstrLastName = Value
            End Set
        End Property

        Public Property IdentificationNumber() As String
            Get
                Return mstrIdentificationNumber
            End Get
            Set(ByVal Value As String)
                mstrIdentificationNumber = Value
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

        'Public Property LastName() As Boolean
        '    Get
        '        Return mblnLastName
        '    End Get
        '    Set(ByVal Value As Boolean)
        '        Me.optLastName.Visible = Value
        '    End Set
        'End Property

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
            Select Case Me.ThirdPartyTypeID
                Case 1 'Clientes
                    Call mListCustomer()

                Case Else 'Terceros en General
                    Call mListThridParty()
            End Select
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

                    .ThirdParty.FirstName = .ThirdParty.FirstName & Me.txtFirstName.Text & "%"
                    .ThirdParty.LastName = .ThirdParty.LastName & Me.txtLastname.Text & "%"

                    objDataSet = .List
                End With

                Me.grdListCustomer.DataSource = objDataSet.Tables(0)
                Me.grdListCustomer.TableStyles(0).MappingName = objDataSet.Tables(0).TableName
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objCustomer = Nothing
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
                    .FirstName = "%" & Me.txtFirstName.Text & "%"
                    .LastName = "%" & Me.txtLastname.Text & "%"
                    objDataSet = .List
                End With

                Me.grdListCustomer.DataSource = objDataSet.Tables(0)
                Me.grdListCustomer.TableStyles(0).MappingName = objDataSet.Tables(0).TableName
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objThridParty = Nothing
                objDataSet = Nothing
            End Try
        End Sub

        Private Sub grdListCustomer_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListCustomer.DoubleClick

            Select Case Me.ThirdPartyTypeID
                Case 1 'Clientes
                    Call mLoadCustomer()

                Case Else 'Otros Terceros
                    Call mLoadThridParty()
            End Select

            Me.OK = True

            Me.Close()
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
            Me.IdentificationNumber = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 1)
            Me.FirstName = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 2)
            Me.LastName = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 3)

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
                    Me.FirstName = .FirstName
                    Me.LastName = .LastName
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objThridParty = Nothing
            End Try

            Me.ThridPartyID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 0)
            Me.FirstName = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 2)
            Me.LastName = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 3)
        End Sub

        Private Sub frmCustomerSearch_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.txtFirstName.Text = Me.FirstName
            Me.txtLastname.Text = Me.LastName
            Call mListCustomer()
            Me.OK = False
        End Sub
#End Region


    End Class
End Namespace

