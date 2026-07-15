Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Reports
    Public Class frmPortafolioForInvoice
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF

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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents cboOrden As System.Windows.Forms.ComboBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPortafolioForInvoice))
            Me.Label1 = New System.Windows.Forms.Label
            Me.cboOrden = New System.Windows.Forms.ComboBox
            Me.Label2 = New System.Windows.Forms.Label
            Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
            'Me.imageList1.Images.SetKeyName(0, "add.png")
            'Me.imageList1.Images.SetKeyName(1, "back.png")
            'Me.imageList1.Images.SetKeyName(2, "cancel.png")
            'Me.imageList1.Images.SetKeyName(3, "delete.png")
            'Me.imageList1.Images.SetKeyName(4, "edit.png")
            'Me.imageList1.Images.SetKeyName(5, "i.png")
            'Me.imageList1.Images.SetKeyName(6, "next.png")
            'Me.imageList1.Images.SetKeyName(7, "play.png")
            'Me.imageList1.Images.SetKeyName(8, "save.png")
            'Me.imageList1.Images.SetKeyName(9, "search.png")
            'Me.imageList1.Images.SetKeyName(10, "settings.png")
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(12, 22)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(42, 13)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Imprimir"
            '
            'cboOrden
            '
            Me.cboOrden.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboOrden.Items.AddRange(New Object() {"Ordenado por Factura", "Ordenado por Cliente Factura"})
            Me.cboOrden.Location = New System.Drawing.Point(60, 19)
            Me.cboOrden.Name = "cboOrden"
            Me.cboOrden.Size = New System.Drawing.Size(266, 21)
            Me.cboOrden.TabIndex = 1
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(10, 52)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(80, 13)
            Me.Label2.TabIndex = 2
            Me.Label2.Text = "Fecha de Corte"
            '
            'DateTimePicker1
            '
            Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.DateTimePicker1.Location = New System.Drawing.Point(96, 46)
            Me.DateTimePicker1.Name = "DateTimePicker1"
            Me.DateTimePicker1.Size = New System.Drawing.Size(88, 20)
            Me.DateTimePicker1.TabIndex = 3
            Me.DateTimePicker1.Value = New Date(2004, 6, 4, 0, 0, 0, 0)
            '
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(279, 143)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(75, 23)
            Me.cmdOK.TabIndex = 4
            Me.cmdOK.Text = "Aceptar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cboOrden)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.DateTimePicker1)
            Me.GroupBox1.Location = New System.Drawing.Point(0, 53)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(360, 76)
            Me.GroupBox1.TabIndex = 7
            Me.GroupBox1.TabStop = False
            '
            'frmPortafolioForInvoice
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(363, 169)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdOK)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmPortafolioForInvoice"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Cuentas por Cobrar ordenas por Facturas"
            Me.Controls.SetChildIndex(Me.cmdOK, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub PortafolioForInvoice_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub frmPortafolioForInvoice_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmPortafolioForInvoice_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub
        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            Me.Close()
        End Sub
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub

    End Class

End Namespace
