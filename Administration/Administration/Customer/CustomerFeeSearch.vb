Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class CustomerFeeSearch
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
        Friend WithEvents optALL As System.Windows.Forms.RadioButton
        Friend WithEvents optDocumentNumber As System.Windows.Forms.RadioButton
        Friend WithEvents optLastName As System.Windows.Forms.RadioButton
        Friend WithEvents optFirstName As System.Windows.Forms.RadioButton
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.optALL = New System.Windows.Forms.RadioButton()
            Me.optDocumentNumber = New System.Windows.Forms.RadioButton()
            Me.optLastName = New System.Windows.Forms.RadioButton()
            Me.optFirstName = New System.Windows.Forms.RadioButton()
            Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optALL)
            Me.GroupBox1.Controls.Add(Me.optDocumentNumber)
            Me.GroupBox1.Controls.Add(Me.optLastName)
            Me.GroupBox1.Controls.Add(Me.optFirstName)
            Me.GroupBox1.Location = New System.Drawing.Point(5, 3)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(230, 139)
            Me.GroupBox1.TabIndex = 6
            Me.GroupBox1.TabStop = False
            '
            'optALL
            '
            Me.optALL.Checked = True
            Me.optALL.Location = New System.Drawing.Point(19, 102)
            Me.optALL.Name = "optALL"
            Me.optALL.Size = New System.Drawing.Size(202, 27)
            Me.optALL.TabIndex = 4
            Me.optALL.TabStop = True
            Me.optALL.Text = "Ver Todos Los Registros"
            '
            'optDocumentNumber
            '
            Me.optDocumentNumber.Location = New System.Drawing.Point(19, 74)
            Me.optDocumentNumber.Name = "optDocumentNumber"
            Me.optDocumentNumber.Size = New System.Drawing.Size(202, 28)
            Me.optDocumentNumber.TabIndex = 3
            Me.optDocumentNumber.Text = "Documento de Identificación"
            '
            'optLastName
            '
            Me.optLastName.Location = New System.Drawing.Point(19, 46)
            Me.optLastName.Name = "optLastName"
            Me.optLastName.Size = New System.Drawing.Size(125, 28)
            Me.optLastName.TabIndex = 2
            Me.optLastName.Text = "Apellido"
            '
            'optFirstName
            '
            Me.optFirstName.Location = New System.Drawing.Point(19, 18)
            Me.optFirstName.Name = "optFirstName"
            Me.optFirstName.Size = New System.Drawing.Size(125, 28)
            Me.optFirstName.TabIndex = 1
            Me.optFirstName.Text = "Nombre"
            '
            'cmdAceptar
            '
            Me.cmdAceptar.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.cmdAceptar.Location = New System.Drawing.Point(274, 112)
            Me.cmdAceptar.Name = "cmdAceptar"
            Me.cmdAceptar.Size = New System.Drawing.Size(90, 26)
            Me.cmdAceptar.TabIndex = 9
            Me.cmdAceptar.Text = "Aceptar"
            '
            'cmdClose
            '
            Me.cmdClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.cmdClose.Location = New System.Drawing.Point(380, 112)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(90, 26)
            Me.cmdClose.TabIndex = 8
            Me.cmdClose.Text = "Cerrar"
            '
            'txtValue
            '
            Me.txtValue.Location = New System.Drawing.Point(259, 55)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(211, 22)
            Me.txtValue.TabIndex = 7
            '
            'CustomerFeeSearch
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.CancelButton = Me.cmdClose
            Me.ClientSize = New System.Drawing.Size(502, 169)
            Me.Controls.Add(Me.cmdAceptar)
            Me.Controls.Add(Me.cmdClose)
            Me.Controls.Add(Me.txtValue)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "CustomerFeeSearch"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Busqueda de Clientes con FEE"
            Me.GroupBox1.ResumeLayout(False)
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

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            mdsCustomer = Nothing
            Me.Close()
        End Sub

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click
            If Me.optDocumentNumber.Checked = False And _
               Me.optFirstName.Checked = False And _
               Me.optLastName.Checked = False And _
               Me.optALL.Checked = False Then
                MessageBox.Show("Debe Selecionar un Criterio de busqueda!!", "Error BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ElseIf Len(Me.txtValue.Text) = 0 And Me.optALL.Checked = False Then
                MessageBox.Show("Debe digitar el valor a buscar!!", "Error BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                Dim objListCustomerFee As FeeCliente.clsFeeCliente

                objListCustomerFee = New FeeCliente.clsFeeCliente

                With objListCustomerFee
                    .UdlFileName = gstrBackOfficeUDLName
                    .Nombre = "%"
                    .Apellido = "%"
                    .DocumentNumber = "%"

                    If Me.optFirstName.Checked = True Then
                        .Nombre = "%" & Trim(Me.txtValue.Text) & "%"
                    ElseIf Me.optLastName.Checked = True Then
                        .Apellido = "%" & Trim(Me.txtValue.Text) & "%"
                    ElseIf Me.optDocumentNumber.Checked = True Then
                        .DocumentNumber = "%" & Trim(Me.txtValue.Text) & "%"
                    End If

                    mdsCustomer = .List(objListCustomerFee)

                    Me.Close()
                End With

                Me.DialogResult = DialogResult.OK

            End If
        End Sub

    End Class
End Namespace


