Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmModifyIataOfTicket
        'Inherits IntegraMenuUserC.IntegraForm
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
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents txtNumeroInicial As System.Windows.Forms.TextBox
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents txtSerie As System.Windows.Forms.TextBox
        Friend WithEvents txtNumeroFinal As System.Windows.Forms.TextBox
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents txtIata As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmModifyIataOfTicket))
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.txtIata = New System.Windows.Forms.TextBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.txtNumeroFinal = New System.Windows.Forms.TextBox()
            Me.txtSerie = New System.Windows.Forms.TextBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.txtNumeroInicial = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(201, 195)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(75, 21)
            Me.cmdOK.TabIndex = 5
            Me.cmdOK.Text = "Aceptar"
            '
            'cmdClose
            '
            Me.cmdClose.Location = New System.Drawing.Point(282, 195)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(75, 21)
            Me.cmdClose.TabIndex = 6
            Me.cmdClose.Text = "Cerrar"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.txtIata)
            Me.GroupBox2.Controls.Add(Me.Label7)
            Me.GroupBox2.Controls.Add(Me.txtNumeroFinal)
            Me.GroupBox2.Controls.Add(Me.txtSerie)
            Me.GroupBox2.Controls.Add(Me.Label6)
            Me.GroupBox2.Controls.Add(Me.Label5)
            Me.GroupBox2.Controls.Add(Me.txtNumeroInicial)
            Me.GroupBox2.Controls.Add(Me.Label3)
            Me.GroupBox2.Location = New System.Drawing.Point(3, 55)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(364, 129)
            Me.GroupBox2.TabIndex = 11
            Me.GroupBox2.TabStop = False
            '
            'txtIata
            '
            Me.txtIata.Location = New System.Drawing.Point(104, 100)
            Me.txtIata.Name = "txtIata"
            Me.txtIata.Size = New System.Drawing.Size(100, 20)
            Me.txtIata.TabIndex = 4
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(8, 51)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(74, 13)
            Me.Label7.TabIndex = 6
            Me.Label7.Text = "Numero Inicial"
            '
            'txtNumeroFinal
            '
            Me.txtNumeroFinal.Location = New System.Drawing.Point(104, 74)
            Me.txtNumeroFinal.MaxLength = 6
            Me.txtNumeroFinal.Name = "txtNumeroFinal"
            Me.txtNumeroFinal.Size = New System.Drawing.Size(100, 20)
            Me.txtNumeroFinal.TabIndex = 3
            '
            'txtSerie
            '
            Me.txtSerie.Location = New System.Drawing.Point(104, 22)
            Me.txtSerie.MaxLength = 4
            Me.txtSerie.Name = "txtSerie"
            Me.txtSerie.Size = New System.Drawing.Size(48, 20)
            Me.txtSerie.TabIndex = 1
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(8, 103)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(61, 13)
            Me.Label6.TabIndex = 3
            Me.Label6.Text = "Código Iata"
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(8, 77)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(69, 13)
            Me.Label5.TabIndex = 2
            Me.Label5.Text = "Numero Final"
            '
            'txtNumeroInicial
            '
            Me.txtNumeroInicial.Location = New System.Drawing.Point(104, 48)
            Me.txtNumeroInicial.MaxLength = 6
            Me.txtNumeroInicial.Name = "txtNumeroInicial"
            Me.txtNumeroInicial.Size = New System.Drawing.Size(100, 20)
            Me.txtNumeroInicial.TabIndex = 2
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(8, 22)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(31, 13)
            Me.Label3.TabIndex = 0
            Me.Label3.Text = "Serie"
            '
            'frmModifyIataOfTicket
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.cmdClose)
            Me.Controls.Add(Me.cmdOK)
            Me.Name = "frmModifyIataOfTicket"
            Me.Size = New System.Drawing.Size(370, 220)
            Me.Controls.SetChildIndex(Me.cmdOK, 0)
            Me.Controls.SetChildIndex(Me.cmdClose, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmModifyIataOfTicket_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        'Private Sub frmModifyIataOfTicket_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmModifyIataOfTicket_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            RaiseEvent Desechar(Me.tagID)
            Me.Dispose()
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
            Dim oinvoice As New Billing.clsInvoice

            If Len(Trim(txtSerie.Text)) = 0 And Len(Trim(Me.txtNumeroInicial.Text)) = 0 And Len(Trim(Me.txtNumeroFinal.Text)) = 0 Then
                MessageBox.Show("Debe digitar serie y numero de tiquete", "Busqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If Len(Me.txtIata.Text) = 0 Then
                MessageBox.Show("Debe digitar el nuevo código Iata", "Cambio", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            With oinvoice
                .UdlFileName = gstrBackOfficeUDLName
                .Serie = Trim(Me.txtSerie.Text)
                .NumeroInicial = Trim(Me.txtNumeroInicial.Text)
                .NumeroFinal = Trim(Me.txtNumeroFinal.Text)
                .IataNew = CInt(Me.txtIata.Text)

                If .SaveCambioIata(gstrUsuario) = False Then
                    MessageBox.Show(.DBError, "Cambio", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    If MessageBox.Show("Se realizo el Cambio Exitosamente" + vbNewLine + "Quiere Modificar otro Boleto", "Cambio", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        Me.txtSerie.Text = ""
                        Me.txtNumeroInicial.Text = ""
                        Me.txtNumeroFinal.Text = ""
                        Me.txtIata.Text = ""
                        Me.txtSerie.Focus()
                    Else
                        RaiseEvent Desechar(Me.tagID)
                        Me.Dispose()
                    End If
                End If
            End With
        End Sub

        Private Sub txtSerie_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            If Len(txtSerie.Text) = 4 Then Me.txtNumeroInicial.Focus()
        End Sub

        Private Sub txtNumeroInicial_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNumeroInicial.TextChanged
            If Len(Me.txtNumeroInicial.Text) = 6 Then Me.txtNumeroFinal.Focus()
        End Sub

        Private Sub txtIata_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtIata.KeyPress

            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If

        End Sub
    End Class

End Namespace
