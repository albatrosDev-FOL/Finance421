Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmBillingClosing
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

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
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton 'System.Windows.Forms.Button
        Friend WithEvents dtpClosingDate As System.Windows.Forms.DateTimePicker
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBillingClosing))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dtpClosingDate = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cmdok = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox1.SuspendLayout
        Me.SuspendLayout
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"),System.Windows.Forms.ImageListStreamer)
        Me.imageList1.Images.SetKeyName(0, "add.png")
        Me.imageList1.Images.SetKeyName(1, "back.png")
        Me.imageList1.Images.SetKeyName(2, "cancel.png")
        Me.imageList1.Images.SetKeyName(3, "delete.png")
        Me.imageList1.Images.SetKeyName(4, "edit.png")
        Me.imageList1.Images.SetKeyName(5, "i.png")
        Me.imageList1.Images.SetKeyName(6, "next.png")
        Me.imageList1.Images.SetKeyName(7, "play.png")
        Me.imageList1.Images.SetKeyName(8, "save.png")
        Me.imageList1.Images.SetKeyName(9, "search.png")
        Me.imageList1.Images.SetKeyName(10, "settings.png")
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dtpClosingDate)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.cmdok)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 122)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(847, 164)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'dtpClosingDate
        '
        Me.dtpClosingDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpClosingDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpClosingDate.Location = New System.Drawing.Point(403, 38)
        Me.dtpClosingDate.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.dtpClosingDate.Name = "dtpClosingDate"
        Me.dtpClosingDate.Size = New System.Drawing.Size(394, 32)
        Me.dtpClosingDate.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(13, 46)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(293, 26)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Fecha de Corte  de Facturas:"
        '
        'cmdok
        '
        Me.cmdok.Location = New System.Drawing.Point(639, 100)
        Me.cmdok.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdok.Name = "cmdok"
        Me.cmdok.Size = New System.Drawing.Size(163, 42)
        Me.cmdok.TabIndex = 1
        Me.cmdok.Text = "Aceptar"
        '
        'frmBillingClosing
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.GroupBox1)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmBillingClosing"
        Me.Size = New System.Drawing.Size(1174, 434)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Dim oinvoice As Billing.clsInvoice
        Private Sub frmBillingClosing_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
            LoadClosingDate()
        End Sub

        Private Function LoadClosingDate()
            Dim datClosing As Object
            datClosing = Now
            oinvoice = New Billing.clsInvoice
            oinvoice.UdlFileName = gstrBackOfficeUDLName
            oinvoice.TravelAgencyBranchId = gintTravelAgencyBranchID

            datClosing = oinvoice.LoadClosingDate()

            If IsNothing(datClosing) Then
                MessageBox.Show("Fecha de Corte de Facturas no almacenada", "Facturas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                dtpClosingDate.Value = Now
            Else
                dtpClosingDate.Value = datClosing
            End If
        End Function

        Private Function SaveClosingDate()
            oinvoice = New Billing.clsInvoice
            oinvoice.UdlFileName = gstrBackOfficeUDLName
            oinvoice.TravelAgencyBranchId = gintTravelAgencyBranchID
            If oinvoice.SaveBillingClosing(dtpClosingDate.Value, gstrUsuario) Then
                MessageBox.Show("Fecha Almacenada", "Corte de Facturas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                MessageBox.Show("Imposible Almacenar Fecha", "Corte de Facturas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Function


        

        'Private Sub frmBillingClosing_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    gTlbRestoreToolBarState(Me.Name)
        'End Sub
#Region "Toolbar"
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero

                Case 1 'Anterior

                Case 2 'Siguiente

                Case 3 'Ultimo

                Case 4 ' Buscar

                Case 5 'Nuevo

                Case 6 'Editar

                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer

                Case 9 'Borrar

                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select
        End Sub
        Private Sub SaveItem()
            SaveClosingDate()
        End Sub
#End Region

        Private Sub cmdok_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdok.Click
            SaveClosingDate()
        End Sub

    End Class
End Namespace

