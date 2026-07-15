Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmProductType
        Inherits IntegraMenuUserC.IntegraForm
        Private mdsProductype As DataTable
        Private mbOkResponse As Boolean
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
        Friend WithEvents cboProductypes As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdCancel As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.cboProductypes = New System.Windows.Forms.ComboBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'cboProductypes
            '
            Me.cboProductypes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboProductypes.Location = New System.Drawing.Point(13, 18)
            Me.cboProductypes.Name = "cboProductypes"
            Me.cboProductypes.Size = New System.Drawing.Size(270, 24)
            Me.cboProductypes.TabIndex = 0
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cboProductypes)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(298, 59)
            Me.GroupBox1.TabIndex = 1
            Me.GroupBox1.TabStop = False
            '
            'cmdCancel
            '
            Me.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.cmdCancel.Location = New System.Drawing.Point(200, 73)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(87, 27)
            Me.cmdCancel.TabIndex = 2
            Me.cmdCancel.Text = "Cancelar"
            '
            'cmdOk
            '
            Me.cmdOk.Location = New System.Drawing.Point(107, 73)
            Me.cmdOk.Name = "cmdOk"
            Me.cmdOk.Size = New System.Drawing.Size(86, 27)
            Me.cmdOk.TabIndex = 1
            Me.cmdOk.Text = "Aceptar"
            '
            'frmProductType
            '
            Me.AcceptButton = Me.cmdOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.CancelButton = Me.cmdCancel
            Me.ClientSize = New System.Drawing.Size(320, 132)
            Me.Controls.Add(Me.cmdCancel)
            Me.Controls.Add(Me.cmdOk)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmProductType"
            Me.Text = "Tipos de Producto"
            Me.GroupBox1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region
        Public Property DtProductType() As DataTable
            Get
                Return mdsProductype
            End Get
            Set(ByVal Value As DataTable)
                mdsProductype = Value
            End Set
        End Property
        Private Sub frmProductType_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            cboProductypes.DataSource = mdsProductype
            cboProductypes.DisplayMember = "Name"
            cboProductypes.ValueMember = "Id"
        End Sub

        Public Property OkResponse() As Boolean
            Get
                Return mbOkResponse
            End Get
            Set(ByVal Value As Boolean)
                mbOkResponse = Value
            End Set
        End Property

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click
            Me.OkResponse = True
            Me.Hide()
        End Sub

        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
            Me.OkResponse = False
            Me.Hide()
        End Sub

        Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

        End Sub
    End Class

End Namespace
