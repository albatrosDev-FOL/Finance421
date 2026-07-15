Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports SalesOnline.clsOnline
Imports SalesOnline

Namespace Administration
    Public Class frmOfficeID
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
        Friend WithEvents lblOffice As System.Windows.Forms.Label
        Friend WithEvents Button1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents errObligatorios As System.Windows.Forms.ErrorProvider
        Friend WithEvents tbxOfficeId As System.Windows.Forms.TextBox

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Me.lblOffice = New IntegraMenuUserC.uscLabel()
            Me.Button1 = New IntegraMenuUserC.uscIntegraBoton()
            Me.errObligatorios = New System.Windows.Forms.ErrorProvider(Me.components)
            Me.tbxOfficeId = New System.Windows.Forms.TextBox()
            CType(Me.errObligatorios, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'lblOffice
            '
            Me.lblOffice.AutoSize = True
            Me.lblOffice.Location = New System.Drawing.Point(14, 18)
            Me.lblOffice.Name = "lblOffice"
            Me.lblOffice.Size = New System.Drawing.Size(62, 17)
            Me.lblOffice.TabIndex = 0
            Me.lblOffice.Text = "Office ID"
            '
            'Button1
            '
            Me.Button1.Location = New System.Drawing.Point(142, 40)
            Me.Button1.Name = "Button1"
            Me.Button1.Size = New System.Drawing.Size(90, 27)
            Me.Button1.TabIndex = 4
            Me.Button1.Text = "Agregar"
            Me.Button1.UseVisualStyleBackColor = True
            '
            'errObligatorios
            '
            Me.errObligatorios.ContainerControl = Me
            '
            'tbxOfficeId
            '
            Me.tbxOfficeId.Location = New System.Drawing.Point(96, 10)
            Me.tbxOfficeId.MaxLength = 10
            Me.tbxOfficeId.Name = "tbxOfficeId"
            Me.tbxOfficeId.Size = New System.Drawing.Size(136, 22)
            Me.tbxOfficeId.TabIndex = 1
            '
            'frmOfficeID
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(268, 91)
            Me.Controls.Add(Me.Button1)
            Me.Controls.Add(Me.tbxOfficeId)
            Me.Controls.Add(Me.lblOffice)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmOfficeID"
            Me.Text = "Agregar OfficeID"
            CType(Me.errObligatorios, System.ComponentModel.ISupportInitialize).EndInit()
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

#Region " Metodos"

#End Region
#Region " Funciones"

#End Region

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            mdsCustomer = Nothing
            Me.Close()
        End Sub



        Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click

            If Me.tbxOfficeId.Text = "" Then
                Me.errObligatorios.SetError(Me.tbxOfficeId, "Debe digitar un OfficeID")
                Return
            End If

            Dim oOfficeId As New clsOnline
            oOfficeId.UdlFileName = gstrBackOfficeUDLName
            oOfficeId.TravelAgencyBranchId = gintTravelAgencyBranchID
            oOfficeId.SaveOfficeID(tbxOfficeId.Text)
            Dim objAuditoria As LogAuditoria.clsLog
            objAuditoria = New LogAuditoria.clsLog
            objAuditoria.DocumentValue = "Agregado OfficeID: " & Me.tbxOfficeId.Text
            objAuditoria.TypeCode = 251
            objAuditoria.User = gstrUsuario
            objAuditoria.UdlFileName = gstrBackOfficeUDLName
            objAuditoria.Save()
            MessageBox.Show("Proceso Finalizado", "Configuracion OfficeID", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()
        End Sub

        Private Sub frmSign_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        End Sub
    End Class

End Namespace
