Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmEmployeeSearchOne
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
        Friend WithEvents optPIN As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.optPIN = New System.Windows.Forms.RadioButton()
            Me.optALL = New System.Windows.Forms.RadioButton()
            Me.optDocumentNumber = New System.Windows.Forms.RadioButton()
            Me.optLastName = New System.Windows.Forms.RadioButton()
            Me.optFirstName = New System.Windows.Forms.RadioButton()
            Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'txtValue
            '
            Me.txtValue.Location = New System.Drawing.Point(364, 80)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(211, 22)
            Me.txtValue.TabIndex = 3
            '
            'cmdClose
            '
            Me.cmdClose.Location = New System.Drawing.Point(485, 142)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(90, 26)
            Me.cmdClose.TabIndex = 4
            Me.cmdClose.Text = "Cerrar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optPIN)
            Me.GroupBox1.Controls.Add(Me.optALL)
            Me.GroupBox1.Controls.Add(Me.optDocumentNumber)
            Me.GroupBox1.Controls.Add(Me.optLastName)
            Me.GroupBox1.Controls.Add(Me.optFirstName)
            Me.GroupBox1.Location = New System.Drawing.Point(5, 0)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(334, 166)
            Me.GroupBox1.TabIndex = 5
            Me.GroupBox1.TabStop = False
            '
            'optPIN
            '
            Me.optPIN.Location = New System.Drawing.Point(19, 111)
            Me.optPIN.Name = "optPIN"
            Me.optPIN.Size = New System.Drawing.Size(309, 21)
            Me.optPIN.TabIndex = 5
            Me.optPIN.Text = "No. PIN"
            '
            'optALL
            '
            Me.optALL.Checked = True
            Me.optALL.Location = New System.Drawing.Point(19, 138)
            Me.optALL.Name = "optALL"
            Me.optALL.Size = New System.Drawing.Size(299, 22)
            Me.optALL.TabIndex = 4
            Me.optALL.TabStop = True
            Me.optALL.Text = "Ver Todos Los Registros"
            '
            'optDocumentNumber
            '
            Me.optDocumentNumber.Location = New System.Drawing.Point(19, 74)
            Me.optDocumentNumber.Name = "optDocumentNumber"
            Me.optDocumentNumber.Size = New System.Drawing.Size(309, 28)
            Me.optDocumentNumber.TabIndex = 3
            Me.optDocumentNumber.Text = "Documento de Identificación"
            '
            'optLastName
            '
            Me.optLastName.Location = New System.Drawing.Point(19, 46)
            Me.optLastName.Name = "optLastName"
            Me.optLastName.Size = New System.Drawing.Size(287, 28)
            Me.optLastName.TabIndex = 2
            Me.optLastName.Text = "Apellido"
            '
            'optFirstName
            '
            Me.optFirstName.Location = New System.Drawing.Point(19, 18)
            Me.optFirstName.Name = "optFirstName"
            Me.optFirstName.Size = New System.Drawing.Size(287, 28)
            Me.optFirstName.TabIndex = 1
            Me.optFirstName.Text = "Nombre"
            '
            'cmdAceptar
            '
            Me.cmdAceptar.Location = New System.Drawing.Point(388, 142)
            Me.cmdAceptar.Name = "cmdAceptar"
            Me.cmdAceptar.Size = New System.Drawing.Size(90, 26)
            Me.cmdAceptar.TabIndex = 6
            Me.cmdAceptar.Text = "Aceptar"
            '
            'frmEmployeeSearchOne
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(629, 203)
            Me.Controls.Add(Me.cmdAceptar)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdClose)
            Me.Controls.Add(Me.txtValue)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmEmployeeSearchOne"
            Me.Text = "Buscar Empleado"
            Me.GroupBox1.ResumeLayout(False)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

#Region "Variables"
        Private mdsEmployee As DataSet
        Private mintEmployeeTypeID As Integer
#End Region

#Region "Properties"
        Public ReadOnly Property dsEmployee() As DataSet
            Get
                Return mdsEmployee
            End Get
        End Property

        Public Property EmployeeTypeID() As Integer
            Get
                Return mintEmployeeTypeID
            End Get
            Set(ByVal Value As Integer)
                mintEmployeeTypeID = Value
            End Set
        End Property

#End Region

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            mdsEmployee = Nothing
            Me.Close()
        End Sub

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click
            If Me.optDocumentNumber.Checked = False And _
               Me.optFirstName.Checked = False And _
               Me.optLastName.Checked = False And _
               Me.optPIN.Checked = False And _
               Me.optALL.Checked = False Then
                MessageBox.Show("Debe Selecionar un Criterio de busqueda!!", "Error BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ElseIf Len(Me.txtValue.Text) = 0 And Me.optALL.Checked = False Then
                MessageBox.Show("Debe digitar el valor a buscar!!", "Error BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                Dim objListEmployee As Employees.clsEmployees

                objListEmployee = New Employees.clsEmployees

                With objListEmployee
                    .UdlFileName = gstrBackOfficeUDLName
                    .EmployeeTypeID = mintEmployeeTypeID
                    .ThirdParty.Email = "%"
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
                    ElseIf Me.optPIN.Checked = True Then
                        .ThirdParty.Email = "%" & Trim(Me.txtValue.Text) & "%"
                    End If

                    mdsEmployee = .ListOne

                    Me.Close()
                End With
            End If
        End Sub

        Private Sub optFirstName_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optFirstName.CheckedChanged

        End Sub

        Private Sub optLastName_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optLastName.CheckedChanged

        End Sub
    End Class
End Namespace

