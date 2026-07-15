Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmSearchCustomer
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
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents optALL As System.Windows.Forms.RadioButton
        Friend WithEvents optTipo As System.Windows.Forms.RadioButton
        Friend WithEvents cboTipoCliente As System.Windows.Forms.ComboBox
        Friend WithEvents optCreditCard As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.optTipo = New System.Windows.Forms.RadioButton()
            Me.optCreditCard = New System.Windows.Forms.RadioButton()
            Me.optALL = New System.Windows.Forms.RadioButton()
            Me.optDocumentNumber = New System.Windows.Forms.RadioButton()
            Me.optLastName = New System.Windows.Forms.RadioButton()
            Me.optFirstName = New System.Windows.Forms.RadioButton()
            Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.cboTipoCliente = New System.Windows.Forms.ComboBox()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'txtValue
            '
            Me.txtValue.Location = New System.Drawing.Point(303, 105)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(211, 22)
            Me.txtValue.TabIndex = 3
            '
            'cmdClose
            '
            Me.cmdClose.Location = New System.Drawing.Point(424, 169)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(90, 27)
            Me.cmdClose.TabIndex = 4
            Me.cmdClose.Text = "Cerrar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optTipo)
            Me.GroupBox1.Controls.Add(Me.optCreditCard)
            Me.GroupBox1.Controls.Add(Me.optALL)
            Me.GroupBox1.Controls.Add(Me.optDocumentNumber)
            Me.GroupBox1.Controls.Add(Me.optLastName)
            Me.GroupBox1.Controls.Add(Me.optFirstName)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 0)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(293, 196)
            Me.GroupBox1.TabIndex = 5
            Me.GroupBox1.TabStop = False
            '
            'optTipo
            '
            Me.optTipo.AutoSize = True
            Me.optTipo.Location = New System.Drawing.Point(19, 133)
            Me.optTipo.Name = "optTipo"
            Me.optTipo.Size = New System.Drawing.Size(124, 21)
            Me.optTipo.TabIndex = 6
            Me.optTipo.TabStop = True
            Me.optTipo.Text = "Tipo de Cliente"
            Me.optTipo.UseVisualStyleBackColor = True
            '
            'optCreditCard
            '
            Me.optCreditCard.Location = New System.Drawing.Point(19, 102)
            Me.optCreditCard.Name = "optCreditCard"
            Me.optCreditCard.Size = New System.Drawing.Size(268, 27)
            Me.optCreditCard.TabIndex = 5
            Me.optCreditCard.Text = "Tarjeta de crédito"
            '
            'optALL
            '
            Me.optALL.Checked = True
            Me.optALL.Location = New System.Drawing.Point(19, 157)
            Me.optALL.Name = "optALL"
            Me.optALL.Size = New System.Drawing.Size(268, 28)
            Me.optALL.TabIndex = 4
            Me.optALL.TabStop = True
            Me.optALL.Text = "Ver Todos Los Registros"
            '
            'optDocumentNumber
            '
            Me.optDocumentNumber.Location = New System.Drawing.Point(19, 74)
            Me.optDocumentNumber.Name = "optDocumentNumber"
            Me.optDocumentNumber.Size = New System.Drawing.Size(268, 28)
            Me.optDocumentNumber.TabIndex = 3
            Me.optDocumentNumber.Text = "Documento de Identificación"
            '
            'optLastName
            '
            Me.optLastName.Location = New System.Drawing.Point(19, 46)
            Me.optLastName.Name = "optLastName"
            Me.optLastName.Size = New System.Drawing.Size(268, 28)
            Me.optLastName.TabIndex = 2
            Me.optLastName.Text = "Apellido"
            '
            'optFirstName
            '
            Me.optFirstName.Location = New System.Drawing.Point(19, 18)
            Me.optFirstName.Name = "optFirstName"
            Me.optFirstName.Size = New System.Drawing.Size(268, 28)
            Me.optFirstName.TabIndex = 1
            Me.optFirstName.Text = "Nombre"
            '
            'cmdAceptar
            '
            Me.cmdAceptar.Location = New System.Drawing.Point(327, 169)
            Me.cmdAceptar.Name = "cmdAceptar"
            Me.cmdAceptar.Size = New System.Drawing.Size(90, 27)
            Me.cmdAceptar.TabIndex = 6
            Me.cmdAceptar.Text = "Aceptar"
            '
            'cboTipoCliente
            '
            Me.cboTipoCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTipoCliente.FormattingEnabled = True
            Me.cboTipoCliente.Location = New System.Drawing.Point(304, 105)
            Me.cboTipoCliente.Name = "cboTipoCliente"
            Me.cboTipoCliente.Size = New System.Drawing.Size(209, 24)
            Me.cboTipoCliente.TabIndex = 7
            Me.cboTipoCliente.Visible = False
            '
            'frmSearchCustomer
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(531, 216)
            Me.Controls.Add(Me.cboTipoCliente)
            Me.Controls.Add(Me.cmdAceptar)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdClose)
            Me.Controls.Add(Me.txtValue)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSearchCustomer"
            Me.Text = "Buscar Cliente"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

#Region "Variables"
        Private mdsCustomer As DataSet
#End Region

#Region "Properties"
        Public ReadOnly Property dsCustomer() As DataSet
            Get
                Return mdsCustomer
            End Get
        End Property

#End Region

        Private Sub frmSearchCustomer_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Call LoadCustomerType()
        End Sub

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            mdsCustomer = Nothing
            Me.Close()
        End Sub

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click
            If (Me.optDocumentNumber.Checked = False And _
               Me.optFirstName.Checked = False And _
               Me.optLastName.Checked = False And _
               Me.optCreditCard.Checked = False And _
               Me.optALL.Checked = False And _
               Me.optTipo.Checked = False) Then
                MessageBox.Show("Debe Selecionar un Criterio de busqueda!!", "Error BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ElseIf Len(Me.txtValue.Text) = 0 And (Me.optALL.Checked = False And Me.optTipo.Checked = False) Then
                MessageBox.Show("Debe digitar el valor a buscar!!", "Error BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                Dim objListCustomer As Customer.clsCustomer
                objListCustomer = New Customer.clsCustomer

                With objListCustomer
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdPartyID = 1
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"
                    .ThirdParty.DocumentNumber = "%"
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID

                    If Me.optFirstName.Checked = True Then
                        .ThirdParty.FirstName = "%" & Trim(Me.txtValue.Text) & "%"
                    ElseIf Me.optLastName.Checked = True Then
                        .ThirdParty.LastName = "%" & Trim(Me.txtValue.Text) & "%"
                    ElseIf Me.optDocumentNumber.Checked = True Then
                        .ThirdParty.DocumentNumber = "%" & Trim(Me.txtValue.Text) & "%"
                    End If

                    If (Me.optCreditCard.Checked = False And Me.optTipo.Checked = False) Then
                        mdsCustomer = .List
                    ElseIf Me.optTipo.Checked = True Then
                        mdsCustomer = .ListByCustomerType(Me.cboTipoCliente.SelectedValue)
                    Else
                        mdsCustomer = .ListByCreditCard(Trim(Me.txtValue.Text))
                    End If

                    Me.Close()
                End With
            End If
        End Sub

        Private Sub optTipo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optTipo.CheckedChanged
            If optTipo.Checked = True Then
                txtValue.Text = String.Empty
                txtValue.Visible = False
                cboTipoCliente.Visible = True
            End If
        End Sub

        Private Sub LoadCustomerType()
            Dim dsDataset As DataSet
            Dim objCustomerType As Customer.clsCustomer
            objCustomerType = New Customer.clsCustomer
            objCustomerType.UdlFileName = gstrBackOfficeUDLName
            dsDataset = objCustomerType.LoadCustomerType
            cboTipoCliente.DataSource = dsDataset.Tables(0)
            cboTipoCliente.DisplayMember = "Name"
            cboTipoCliente.ValueMember = "ID"
            cboTipoCliente.SelectedValue = 1
        End Sub

        'Private Sub ListByCustomerType()
        '    Dim objCustomerType As Customer.clsCustomer
        '    objCustomerType = New Customer.clsCustomer
        '    'objCustomerType.CustomerTypeID = cboTipoCliente.SelectedValue
        '    mdsCustomer = objCustomerType.ListByCustomerType(Me.cboTipoCliente.SelectedValue)
        'End Sub

        Private Sub optFirstName_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optFirstName.CheckedChanged, optLastName.CheckedChanged, _
                                                                                                                    optDocumentNumber.CheckedChanged, optCreditCard.CheckedChanged, optALL.CheckedChanged
            cboTipoCliente.Visible = False
            cboTipoCliente.SelectedValue = 1
            txtValue.Visible = True
            txtValue.Focus()
        End Sub


    End Class

End Namespace
