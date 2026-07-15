Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace AutomaticUpdate
    Public Class frmupdateConfig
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
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents txtUpdateURL As System.Windows.Forms.TextBox
        Friend WithEvents txtFrequency As System.Windows.Forms.TextBox
        Friend WithEvents txtdownloadRetryAttemps As System.Windows.Forms.TextBox
        Friend WithEvents cmdOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdCancel As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmupdateConfig))
            Me.Label1 = New System.Windows.Forms.Label
            Me.txtUpdateURL = New System.Windows.Forms.TextBox
            Me.txtdownloadRetryAttemps = New System.Windows.Forms.TextBox
            Me.txtFrequency = New System.Windows.Forms.TextBox
            Me.Label2 = New System.Windows.Forms.Label
            Me.Label3 = New System.Windows.Forms.Label
            Me.GroupBox1 = New System.Windows.Forms.GroupBox
            Me.Label4 = New System.Windows.Forms.Label
            Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton(true)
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
            Me.Label1.Location = New System.Drawing.Point(16, 64)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(184, 24)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Frecuencia de verificacion de actualizaciones  de Actualizacion"
            '
            'txtUpdateURL
            '
            Me.txtUpdateURL.Location = New System.Drawing.Point(210, 26)
            Me.txtUpdateURL.Name = "txtUpdateURL"
            Me.txtUpdateURL.Size = New System.Drawing.Size(240, 20)
            Me.txtUpdateURL.TabIndex = 1
            '
            'txtdownloadRetryAttemps
            '
            Me.txtdownloadRetryAttemps.Location = New System.Drawing.Point(210, 98)
            Me.txtdownloadRetryAttemps.Name = "txtdownloadRetryAttemps"
            Me.txtdownloadRetryAttemps.Size = New System.Drawing.Size(100, 20)
            Me.txtdownloadRetryAttemps.TabIndex = 2
            '
            'txtFrequency
            '
            Me.txtFrequency.Location = New System.Drawing.Point(210, 61)
            Me.txtFrequency.Name = "txtFrequency"
            Me.txtFrequency.Size = New System.Drawing.Size(100, 20)
            Me.txtFrequency.TabIndex = 3
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(16, 101)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(176, 16)
            Me.Label2.TabIndex = 4
            Me.Label2.Text = "Numero de intentos de Descarga:"
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(16, 20)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(192, 32)
            Me.Label3.TabIndex = 5
            Me.Label3.Text = "Direccion servidor de Actualizaciones (Manifiesto de actualizaciones)"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.txtUpdateURL)
            Me.GroupBox1.Controls.Add(Me.txtdownloadRetryAttemps)
            Me.GroupBox1.Controls.Add(Me.txtFrequency)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 53)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(456, 129)
            Me.GroupBox1.TabIndex = 6
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Valores"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(316, 64)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(56, 16)
            Me.Label4.TabIndex = 6
            Me.Label4.Text = "Segundos"
            '
            'cmdOk
            '
            Me.cmdOk.Location = New System.Drawing.Point(304, 198)
            Me.cmdOk.Name = "cmdOk"
            Me.cmdOk.Size = New System.Drawing.Size(75, 23)
            Me.cmdOk.TabIndex = 7
            Me.cmdOk.Text = "Aceptar"
            '
            'cmdCancel
            '
            Me.cmdCancel.Location = New System.Drawing.Point(385, 198)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(75, 23)
            Me.cmdCancel.TabIndex = 8
            Me.cmdCancel.Text = "Cancelar"
            '
            'frmupdateConfig
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(464, 225)
            Me.Controls.Add(Me.cmdCancel)
            Me.Controls.Add(Me.cmdOk)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
            Me.Name = "frmupdateConfig"
            Me.Text = "Configuracion de actualizaciones"
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.cmdOk, 0)
            Me.Controls.SetChildIndex(Me.cmdCancel, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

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

                Case 8 'Deshacer
                Case 9 'Borrar
                Case 10 'Salir
                    gTlbActivatedEdition()
                    gTlbActivateNavigation()
                    Me.Close()
            End Select
        End Sub

        Private Sub Label4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label4.Click

        End Sub

        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
            Me.Close()
        End Sub

        Private Sub frmupdateConfig_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim oUpdateConfig As New clsAutomaticUpdates
            gTlbDeActivatedEdition()
            gTlbDeActivateNavigation()
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbSaveToolBarState(Me.Name)

            oUpdateConfig.UdlFileName = gstrBackOfficeUDLName
            oUpdateConfig.TravelAgencyBranchId = gintTravelAgencyBranchID

            If oUpdateConfig.Load Then
                txtUpdateURL.Text = oUpdateConfig.UpdateURL
                txtFrequency.Text = oUpdateConfig.PollInterval
                txtdownloadRetryAttemps.Text = oUpdateConfig.DownloadRetryAttemps
            End If


        End Sub

        Private Sub frmupdateConfig_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmupdateConfig_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click
            Dim oUpdateConfig As New clsAutomaticUpdates


            If Not Mid(txtUpdateURL.Text.ToLower, 1, 4) = "http" Then
                MessageBox.Show("Formato de URL no valido")
                Exit Sub
            End If

            If Len(txtFrequency.Text) = 0 Or Not IsNumeric(txtFrequency.Text) Then
                MessageBox.Show("Frecuencia de revision de actualizaciones")
                Exit Sub
            End If

            If Not IsNumeric(txtdownloadRetryAttemps.Text) Then
                MessageBox.Show("Numero de intentos de descarga no valido")
                Exit Sub
            End If

            oUpdateConfig.UdlFileName = gstrBackOfficeUDLName
            oUpdateConfig.TravelAgencyBranchId = gintTravelAgencyBranchID

            oUpdateConfig.UpdateURL = txtUpdateURL.Text
            oUpdateConfig.PollInterval = txtFrequency.Text
            oUpdateConfig.DownloadRetryAttemps = txtdownloadRetryAttemps.Text


            If oUpdateConfig.Save() Then
                Dim ofrmmain As frmMain
                ofrmmain = Me.MdiParent
                ofrmmain.PollInterval = txtFrequency.Text
                ofrmmain.UpdateUrl = txtUpdateURL.Text
                ofrmmain.DownloadRetryAttempts = txtdownloadRetryAttemps.Text
                MessageBox.Show("Parametros almacenados", "Actualizacion", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub
    End Class
End Namespace


