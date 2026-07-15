Public Class frmTAReport
    Inherits IntegraMenuUserC.IntegraForm

    Dim CORNER As New Drawing.Point(0, 0)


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
    Friend WithEvents MainMenu1 As System.Windows.Forms.MainMenu
    Friend WithEvents mnuTA As System.Windows.Forms.MenuItem
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmTAReport))
        Me.MainMenu1 = New System.Windows.Forms.MainMenu
        Me.mnuTA = New System.Windows.Forms.MenuItem
        '
        'MainMenu1
        '
        Me.MainMenu1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuTA})
        '
        'mnuTA
        '
        Me.mnuTA.Index = 0
        Me.mnuTA.Text = "Tarifa Administrativa Aerocivil"
        '
        'frmTAReport
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(792, 433)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.Menu = Me.MainMenu1
        Me.Name = "frmTAReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Informe Tarifa Administrativa Aeronáutica Civil"

    End Sub

#End Region

    Private Sub mnuTA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuTA.Click

        Dim objForm As frmTAAero
        objForm = New frmTAAero
        objForm.MdiParent = Me
        objForm.Location = CORNER
        objForm.Show()
        objForm = Nothing

    End Sub

End Class
