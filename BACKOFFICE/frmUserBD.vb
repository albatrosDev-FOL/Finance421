
Namespace Backoffice
    Public Class frmUserBD
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUFO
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
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtPassword As System.Windows.Forms.TextBox
        Friend WithEvents txtUserBD As System.Windows.Forms.TextBox
        Friend WithEvents CachedrptUniviajes1 As CachedrptUniviajes
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUserBD))
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtPassword = New System.Windows.Forms.TextBox()
            Me.txtUserBD = New System.Windows.Forms.TextBox()
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.CachedrptUniviajes1 = New Global.BackOffice.CachedrptUniviajes()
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
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(11, 43)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(72, 14)
            Me.Label1.TabIndex = 3
            Me.Label1.Text = "Contraseña:"
            '
            'txtPassword
            '
            Me.txtPassword.Location = New System.Drawing.Point(86, 40)
            Me.txtPassword.MaxLength = 50
            Me.txtPassword.Name = "txtPassword"
            Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
            Me.txtPassword.Size = New System.Drawing.Size(304, 22)
            Me.txtPassword.TabIndex = 4
            '
            'txtUserBD
            '
            Me.txtUserBD.Location = New System.Drawing.Point(86, 12)
            Me.txtUserBD.MaxLength = 50
            Me.txtUserBD.Name = "txtUserBD"
            Me.txtUserBD.Size = New System.Drawing.Size(304, 22)
            Me.txtUserBD.TabIndex = 2
            '
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(315, 77)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(75, 25)
            Me.cmdOK.TabIndex = 5
            Me.cmdOK.Text = "Aceptar"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(12, 15)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(53, 14)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Usuario:"
            '
            'frmUserBD
            '
            Me.AcceptButton = Me.cmdOK
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 14.0!)
            Me.ClientSize = New System.Drawing.Size(396, 106)
            Me.Controls.Add(Me.Label2)
            Me.Controls.Add(Me.txtUserBD)
            Me.Controls.Add(Me.txtPassword)
            Me.Controls.Add(Me.Label1)
            Me.Controls.Add(Me.cmdOK)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmUserBD"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Usuario Base de Datos Reportes"
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Public Event Desechar(ByVal TagID As Integer)

        Private Sub frmUserBD_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            'Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)

            Call mLoadUserBD()
        End Sub

        Private Sub frmUserBD_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmUserBD_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub

        Private Sub mLoadUserBD()
            Dim objUserBD As New Users.ClsUserBD

            Try
                With objUserBD
                    .UdlFileBackOffice = gstrBackOfficeUDLName
                    .Load()

                    Me.txtUserBD.Text = .UserBD
                    Me.txtPassword.Text = .PasswordBD
                End With

                objUserBD = Nothing
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Usuario BD", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Try
        End Sub

        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
            Dim objUserBD As New Users.ClsUserBD

            Try
                If Len(Me.txtUserBD.Text) > 0 Then
                    With objUserBD
                        .UdlFileBackOffice = gstrBackOfficeUDLName
                        .UserBD = Trim(Me.txtUserBD.Text)
                        .PasswordBD = Trim(Me.txtPassword.Text)

                        gstrDBUser = Trim(Me.txtUserBD.Text)
                        gstrDBPassword = Trim(Me.txtPassword.Text)

                        If Not .Save(gstrUsuario) Then
                            MessageBox.Show("Cambio de Usuario BD se ha realizado con exito", "Cambio Usuario en Base de Datos", MessageBoxButtons.OK)
                            Me.Close()
                        End If
                    End With

                    objUserBD = Nothing
                Else
                    MessageBox.Show("Falta Digitar el Usuario y el password", "Usuario BD", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Usuario BD", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Try
        End Sub

        'Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
        '    Select Case intButtomIndex
        '        Case 10 'Salir

        '            Me.Close()
        '    End Select
        'End Sub
    End Class
End Namespace

