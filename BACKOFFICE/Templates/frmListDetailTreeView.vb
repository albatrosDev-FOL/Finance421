Namespace Backoffice
    Public Class frmListDetailTreeView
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
        Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
        Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents dgrList As System.Windows.Forms.DataGrid
        Friend WithEvents grbDetail As System.Windows.Forms.GroupBox
        Friend WithEvents grbBasics As System.Windows.Forms.GroupBox
        Friend WithEvents trvDetails As System.Windows.Forms.TreeView
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.tabListDetail = New System.Windows.Forms.TabControl
            Me.TabPage1 = New System.Windows.Forms.TabPage
            Me.dgrList = New System.Windows.Forms.DataGrid
            Me.TabPage2 = New System.Windows.Forms.TabPage
            Me.grbBasics = New System.Windows.Forms.GroupBox
            Me.grbDetail = New System.Windows.Forms.GroupBox
            Me.trvDetails = New System.Windows.Forms.TreeView
            Me.tabListDetail.SuspendLayout()
            Me.TabPage1.SuspendLayout()
            CType(Me.dgrList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabPage2.SuspendLayout()
            Me.grbDetail.SuspendLayout()
            Me.SuspendLayout()
            '
            'tabListDetail
            '
            Me.tabListDetail.Controls.Add(Me.TabPage1)
            Me.tabListDetail.Controls.Add(Me.TabPage2)
            Me.tabListDetail.Location = New System.Drawing.Point(0, 8)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(584, 423)
            Me.tabListDetail.TabIndex = 0
            '
            'TabPage1
            '
            Me.TabPage1.Controls.Add(Me.dgrList)
            Me.TabPage1.Location = New System.Drawing.Point(4, 22)
            Me.TabPage1.Name = "TabPage1"
            Me.TabPage1.Size = New System.Drawing.Size(576, 397)
            Me.TabPage1.TabIndex = 0
            Me.TabPage1.Text = "Lista"
            '
            'dgrList
            '
            Me.dgrList.DataMember = ""
            Me.dgrList.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dgrList.Location = New System.Drawing.Point(3, 3)
            Me.dgrList.Name = "dgrList"
            Me.dgrList.Size = New System.Drawing.Size(570, 394)
            Me.dgrList.TabIndex = 0
            '
            'TabPage2
            '
            Me.TabPage2.Controls.Add(Me.grbBasics)
            Me.TabPage2.Controls.Add(Me.grbDetail)
            Me.TabPage2.Location = New System.Drawing.Point(4, 22)
            Me.TabPage2.Name = "TabPage2"
            Me.TabPage2.Size = New System.Drawing.Size(576, 397)
            Me.TabPage2.TabIndex = 1
            Me.TabPage2.Text = "Detalle"
            '
            'grbBasics
            '
            Me.grbBasics.Location = New System.Drawing.Point(185, 4)
            Me.grbBasics.Name = "grbBasics"
            Me.grbBasics.Size = New System.Drawing.Size(388, 390)
            Me.grbBasics.TabIndex = 1
            Me.grbBasics.TabStop = False
            Me.grbBasics.Text = "Básicas"
            '
            'grbDetail
            '
            Me.grbDetail.Controls.Add(Me.trvDetails)
            Me.grbDetail.Location = New System.Drawing.Point(5, 4)
            Me.grbDetail.Name = "grbDetail"
            Me.grbDetail.Size = New System.Drawing.Size(176, 390)
            Me.grbDetail.TabIndex = 0
            Me.grbDetail.TabStop = False
            '
            'trvDetails
            '
            Me.trvDetails.Location = New System.Drawing.Point(8, 16)
            Me.trvDetails.Name = "trvDetails"
            Me.trvDetails.Size = New System.Drawing.Size(160, 368)
            Me.trvDetails.TabIndex = 0
            '
            'frmListDetailTreeView
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.ClientSize = New System.Drawing.Size(592, 433)
            Me.Controls.Add(Me.tabListDetail)
            Me.Name = "frmListDetailTreeView"
            Me.Text = "ListDetail"
            Me.tabListDetail.ResumeLayout(False)
            Me.TabPage1.ResumeLayout(False)
            CType(Me.dgrList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabPage2.ResumeLayout(False)
            Me.grbDetail.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub ListDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        End Sub
    End Class
End Namespace

