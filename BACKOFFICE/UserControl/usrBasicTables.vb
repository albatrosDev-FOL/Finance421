Namespace Backoffice
    Public Class UserControlBasicTables
        Inherits System.Windows.Forms.UserControl

#Region " Windows Form Designer generated code "

        Public Sub New()
            MyBase.New()

            'This call is required by the Windows Form Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

        End Sub

        'UserControl overrides dispose to clean up the component list.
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
        Friend WithEvents lblID As System.Windows.Forms.Label
        Friend WithEvents lstDocumentType As System.Windows.Forms.ComboBox
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents lblName As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.lblID = New System.Windows.Forms.Label
            Me.lstDocumentType = New System.Windows.Forms.ComboBox
            Me.txtName = New System.Windows.Forms.TextBox
            Me.lblName = New System.Windows.Forms.Label
            Me.SuspendLayout()
            '
            'lblID
            '
            Me.lblID.AutoSize = True
            Me.lblID.Location = New System.Drawing.Point(32, 8)
            Me.lblID.Name = "lblID"
            Me.lblID.Size = New System.Drawing.Size(19, 16)
            Me.lblID.TabIndex = 115
            Me.lblID.Text = "ID:"
            Me.lblID.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'lstDocumentType
            '
            Me.lstDocumentType.Location = New System.Drawing.Point(64, 8)
            Me.lstDocumentType.Name = "lstDocumentType"
            Me.lstDocumentType.Size = New System.Drawing.Size(128, 21)
            Me.lstDocumentType.TabIndex = 116
            '
            'txtName
            '
            Me.txtName.Location = New System.Drawing.Point(64, 32)
            Me.txtName.Name = "txtName"
            Me.txtName.Size = New System.Drawing.Size(128, 20)
            Me.txtName.TabIndex = 114
            Me.txtName.Text = ""
            '
            'lblName
            '
            Me.lblName.AutoSize = True
            Me.lblName.Location = New System.Drawing.Point(8, 32)
            Me.lblName.Name = "lblName"
            Me.lblName.Size = New System.Drawing.Size(48, 16)
            Me.lblName.TabIndex = 113
            Me.lblName.Text = "Nombre:"
            Me.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'UserControlBasicTables
            '
            Me.Controls.Add(Me.lblID)
            Me.Controls.Add(Me.lstDocumentType)
            Me.Controls.Add(Me.txtName)
            Me.Controls.Add(Me.lblName)
            Me.Name = "UserControlBasicTables"
            Me.Size = New System.Drawing.Size(200, 56)
            Me.ResumeLayout(False)

        End Sub

#End Region

    End Class

End Namespace
