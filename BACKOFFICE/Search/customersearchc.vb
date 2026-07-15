Namespace Backoffice
    Public Class frmCustomerSearchc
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
        Friend WithEvents cmdExit As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cmdExit = New IntegraMenuUserC.uscIntegraBoton()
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
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            CType(Me.grdListCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cmdExit)
            Me.GroupBox1.Controls.Add(Me.cmdSearch)
            Me.GroupBox1.Controls.Add(Me.txtValue)
            Me.GroupBox1.Controls.Add(Me.optDocumentNumber)
            Me.GroupBox1.Controls.Add(Me.optLastName)
            Me.GroupBox1.Controls.Add(Me.optFirstName)
            Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(1004, 55)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'cmdExit
            '
            Me.cmdExit.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.cmdExit.Location = New System.Drawing.Point(872, 15)
            Me.cmdExit.Name = "cmdExit"
            Me.cmdExit.Size = New System.Drawing.Size(77, 27)
            Me.cmdExit.TabIndex = 5
            Me.cmdExit.Text = "Cancelar"
            '
            'cmdSearch
            '
            Me.cmdSearch.Location = New System.Drawing.Point(795, 15)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(68, 27)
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
            Me.optDocumentNumber.Location = New System.Drawing.Point(298, 17)
            Me.optDocumentNumber.Name = "optDocumentNumber"
            Me.optDocumentNumber.Size = New System.Drawing.Size(271, 28)
            Me.optDocumentNumber.TabIndex = 2
            Me.optDocumentNumber.Text = "Documento de Identificación"
            '
            'optLastName
            '
            Me.optLastName.Location = New System.Drawing.Point(689, 17)
            Me.optLastName.Name = "optLastName"
            Me.optLastName.Size = New System.Drawing.Size(100, 28)
            Me.optLastName.TabIndex = 1
            Me.optLastName.Text = "Apellido"
            '
            'optFirstName
            '
            Me.optFirstName.Checked = True
            Me.optFirstName.Location = New System.Drawing.Point(575, 17)
            Me.optFirstName.Name = "optFirstName"
            Me.optFirstName.Size = New System.Drawing.Size(95, 28)
            Me.optFirstName.TabIndex = 0
            Me.optFirstName.TabStop = True
            Me.optFirstName.Text = "Nombre"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.grdListCustomer)
            Me.GroupBox2.Location = New System.Drawing.Point(0, 55)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(1010, 264)
            Me.GroupBox2.TabIndex = 1
            Me.GroupBox2.TabStop = False
            '
            'grdListCustomer
            '
            Me.grdListCustomer.DataMember = ""
            Me.grdListCustomer.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListCustomer.Location = New System.Drawing.Point(10, 18)
            Me.grdListCustomer.Name = "grdListCustomer"
            Me.grdListCustomer.Size = New System.Drawing.Size(994, 240)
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
            'frmCustomerSearchc
            '
            Me.AcceptButton = Me.cmdSearch
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.CancelButton = Me.cmdExit
            Me.ClientSize = New System.Drawing.Size(1022, 331)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmCustomerSearchc"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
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
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private mblnOK As Boolean
        Private mblnLastName As Boolean
        Private mintThirdPartyTypeID As Integer

#End Region

#Region "Properties"

        Public Property objThirdParty() As ThirdParties.clsThirdParties
            Get
                Return mobjThridParty
            End Get
            Set(ByVal Value As ThirdParties.clsThirdParties)
                mobjThridParty = Value
            End Set
        End Property


        Public Property ThirdPartyName() As String
            Get
                Return mstrThirdPartyName
            End Get
            Set(ByVal Value As String)
                mstrThirdPartyName = Value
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
            If Me.optDocumentNumber.Checked = False And
               Me.optFirstName.Checked = False And
               Me.optLastName.Checked = False Then
                MessageBox.Show("Falta Selecionar un criterio de busqueda", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Else

                Call mListThridParty()

            End If
        End Sub

        Private Sub mListThridParty()
            Dim objThridParty As New ThirdParties.clsThirdParties
            Dim objDataSet As DataSet

            Try
                With objThridParty

                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    '.ThirdPartyTypeID = Me.ThirdPartyTypeID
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

                ' real antes de orden
                'Me.grdListCustomer.DataSource = objDataSet.Tables(0)
                'Me.grdListCustomer.TableStyles(0).MappingName = objDataSet.Tables(0).TableName
                'Me.grdListCustomer.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                'Me.grdListCustomer.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
                'Me.grdListCustomer.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                'Me.grdListCustomer.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"

                ' adicion para ordenar por documento


                Dim dvHasta As New DataView(objDataSet.Tables(0),
                    "", "DocumentNumber", DataViewRowState.CurrentRows)

                Me.grdListCustomer.DataSource = dvHasta
                Me.grdListCustomer.TableStyles(0).MappingName = dvHasta.Table.TableName
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"

            Catch ex As Exception
                'MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objThridParty = Nothing
                objDataSet = Nothing

            End Try
        End Sub

        Private Sub mLoadThridParty()

            Try
                With mobjThridParty
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 0)
                    .Load()
                End With

            Catch ex As Exception
                'MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                'objThridParty = Nothing
            End Try


        End Sub

        Private Sub frmCustomerSearchc_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.OK = False
            txtValue.Focus()
        End Sub

        Private Sub cmdExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdExit.Click

            Call mLoadThridParty()
            Me.OK = True
            Me.Close()

        End Sub

        Private Sub grdListCustomer_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListCustomer.DoubleClick

            Dim oo As Object
            Dim ii As System.EventArgs
            cmdExit_Click(oo, ii)

        End Sub

        Private Sub grdListCustomer_Navigate(sender As Object, ne As NavigateEventArgs) Handles grdListCustomer.Navigate

        End Sub

#End Region


    End Class

End Namespace
