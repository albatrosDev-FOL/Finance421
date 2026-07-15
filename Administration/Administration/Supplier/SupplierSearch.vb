Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmSupplierSearch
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
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents optALL As System.Windows.Forms.RadioButton
        Friend WithEvents optDocumentNumber As System.Windows.Forms.RadioButton
        Friend WithEvents optLastName As System.Windows.Forms.RadioButton
        Friend WithEvents optFirstName As System.Windows.Forms.RadioButton
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.optALL = New System.Windows.Forms.RadioButton()
            Me.optDocumentNumber = New System.Windows.Forms.RadioButton()
            Me.optLastName = New System.Windows.Forms.RadioButton()
            Me.optFirstName = New System.Windows.Forms.RadioButton()
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'cmdAceptar
            '
            Me.cmdAceptar.Location = New System.Drawing.Point(378, 124)
            Me.cmdAceptar.Name = "cmdAceptar"
            Me.cmdAceptar.Size = New System.Drawing.Size(90, 27)
            Me.cmdAceptar.TabIndex = 10
            Me.cmdAceptar.Text = "Aceptar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optALL)
            Me.GroupBox1.Controls.Add(Me.optDocumentNumber)
            Me.GroupBox1.Controls.Add(Me.optLastName)
            Me.GroupBox1.Controls.Add(Me.optFirstName)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(339, 139)
            Me.GroupBox1.TabIndex = 9
            Me.GroupBox1.TabStop = False
            '
            'optALL
            '
            Me.optALL.Checked = True
            Me.optALL.Location = New System.Drawing.Point(19, 102)
            Me.optALL.Name = "optALL"
            Me.optALL.Size = New System.Drawing.Size(297, 27)
            Me.optALL.TabIndex = 4
            Me.optALL.TabStop = True
            Me.optALL.Text = "Ver Todos Los Registros"
            '
            'optDocumentNumber
            '
            Me.optDocumentNumber.Location = New System.Drawing.Point(19, 74)
            Me.optDocumentNumber.Name = "optDocumentNumber"
            Me.optDocumentNumber.Size = New System.Drawing.Size(297, 28)
            Me.optDocumentNumber.TabIndex = 3
            Me.optDocumentNumber.Text = "Documento de Identificación"
            '
            'optLastName
            '
            Me.optLastName.Location = New System.Drawing.Point(19, 46)
            Me.optLastName.Name = "optLastName"
            Me.optLastName.Size = New System.Drawing.Size(297, 28)
            Me.optLastName.TabIndex = 2
            Me.optLastName.Text = "Apellido"
            '
            'optFirstName
            '
            Me.optFirstName.Location = New System.Drawing.Point(19, 18)
            Me.optFirstName.Name = "optFirstName"
            Me.optFirstName.Size = New System.Drawing.Size(293, 28)
            Me.optFirstName.TabIndex = 1
            Me.optFirstName.Text = "Nombre"
            '
            'cmdClose
            '
            Me.cmdClose.Location = New System.Drawing.Point(475, 124)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(90, 27)
            Me.cmdClose.TabIndex = 8
            Me.cmdClose.Text = "Cerrar"
            '
            'txtValue
            '
            Me.txtValue.Location = New System.Drawing.Point(349, 63)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(211, 22)
            Me.txtValue.TabIndex = 7
            '
            'frmSupplierSearch
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(572, 159)
            Me.Controls.Add(Me.cmdAceptar)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdClose)
            Me.Controls.Add(Me.txtValue)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSupplierSearch"
            Me.Text = "Buscar Proveedor"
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
                Dim objListSupplier As Suppliers.clsSuppliers

                objListSupplier = New Suppliers.clsSuppliers

                With objListSupplier
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdPartyID = 2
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

                    mdsCustomer = .List

                    Me.Close()
                End With
            End If
        End Sub

    End Class

End Namespace
