Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports System.IO

Namespace Sabre_IO
    Public Class frmSabre
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)
        Private dsConfig As DataSet
        'Private objSab As FillSabre.clsFillSabre
        Private frmPrim As frmMain
        Private strPath1 As String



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
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtDirFil As System.Windows.Forms.TextBox
        Friend WithEvents txtDirCopia As System.Windows.Forms.TextBox
        Friend WithEvents grbUno As System.Windows.Forms.GroupBox
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtExtension As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSabre))
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.txtDirFil = New System.Windows.Forms.TextBox()
        Me.txtDirCopia = New System.Windows.Forms.TextBox()
        Me.grbUno = New System.Windows.Forms.GroupBox()
        Me.txtExtension = New System.Windows.Forms.TextBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbUno.SuspendLayout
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
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(22, 46)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(249, 26)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Dirección de archivos Fil"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(22, 98)
        Me.Label2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(253, 26)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Dirección archivos leidos"
        '
        'txtDirFil
        '
        Me.txtDirFil.Location = New System.Drawing.Point(394, 40)
        Me.txtDirFil.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtDirFil.Name = "txtDirFil"
        Me.txtDirFil.Size = New System.Drawing.Size(689, 32)
        Me.txtDirFil.TabIndex = 4
        '
        'txtDirCopia
        '
        Me.txtDirCopia.Location = New System.Drawing.Point(394, 92)
        Me.txtDirCopia.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtDirCopia.Name = "txtDirCopia"
        Me.txtDirCopia.Size = New System.Drawing.Size(689, 32)
        Me.txtDirCopia.TabIndex = 5
        '
        'grbUno
        '
        Me.grbUno.Controls.Add(Me.txtExtension)
        Me.grbUno.Controls.Add(Me.Label3)
        Me.grbUno.Controls.Add(Me.cmdAceptar)
        Me.grbUno.Controls.Add(Me.txtDirCopia)
        Me.grbUno.Controls.Add(Me.txtDirFil)
        Me.grbUno.Controls.Add(Me.Label2)
        Me.grbUno.Controls.Add(Me.Label1)
        Me.grbUno.Location = New System.Drawing.Point(7, 112)
        Me.grbUno.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grbUno.Name = "grbUno"
        Me.grbUno.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grbUno.Size = New System.Drawing.Size(1101, 260)
        Me.grbUno.TabIndex = 6
        Me.grbUno.TabStop = false
        '
        'txtExtension
        '
        Me.txtExtension.Location = New System.Drawing.Point(394, 154)
        Me.txtExtension.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtExtension.Name = "txtExtension"
        Me.txtExtension.Size = New System.Drawing.Size(82, 32)
        Me.txtExtension.TabIndex = 9
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(22, 154)
        Me.Label3.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(108, 26)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Extensión"
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Location = New System.Drawing.Point(925, 202)
        Me.cmdAceptar.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(163, 46)
        Me.cmdAceptar.TabIndex = 7
        Me.cmdAceptar.Text = "Aceptar"
        '
        'frmSabre
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.grbUno)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmSabre"
        Me.Size = New System.Drawing.Size(1497, 705)
        Me.Controls.SetChildIndex(Me.grbUno, 0)
        Me.grbUno.ResumeLayout(false)
        Me.grbUno.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmSabre_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            dsConfig = New DataSet
            Dim tblCompany As New DataTable("Sabreconfig")

            tblCompany.Columns.Add("DirFil", System.Type.GetType("System.String"))
            tblCompany.Columns.Add("DirCopy", System.Type.GetType("System.String"))
            tblCompany.Columns.Add("Extension", System.Type.GetType("System.String"))

            dsConfig.Tables.Add(tblCompany)

            '''' antojo marcela
            Dim strPath As String
            strPath = Application.StartupPath
            Dim aSlach As New Collection
            Dim intLong As Integer
            Dim n As Integer
            Dim cont As Integer
            cont = 1
            intLong = Len(strPath)

            For n = 0 To intLong - 1
                If strPath.Substring(n, 1) = "\" Then
                    aSlach.Add(n)
                    cont = cont + 1
                End If
            Next

            'strPath1 = strPath.Substring(0, aSlach(aSlach.Count()))
            'dsConfig.ReadXml(Application.StartupPath & "\Sabreconfig.xml")
            'dsConfig.ReadXml(strPath1 & "\Sabreconfig.xml")
            '''' fin antojo marcela

            ' antes como debia ser
            If Not System.IO.File.Exists(Application.StartupPath & "\Sabreconfig.xml") Then
                'MessageBox.Show("No existe el archivo Sabreconfig.xml en la ruta de la aplicación")
                Exit Sub
            End If
            dsConfig.ReadXml(Application.StartupPath & "\Sabreconfig.xml")

            Me.txtDirFil.Text = dsConfig.Tables(0).Rows(0).Item("DirFil")
            Me.txtDirCopia.Text = dsConfig.Tables(0).Rows(0).Item("DirCopy")

            If IsDBNull(dsConfig.Tables(0).Rows(0).Item("Extension")) Then

                Me.txtExtension.Text = "FIL"
            Else
                Me.txtExtension.Text = dsConfig.Tables(0).Rows(0).Item("Extension")
            End If

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
                    ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True    'salvar
                    ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True    'deshacer
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()


            End Select

        End Sub


        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

            Try

                If Not File.Exists(Application.StartupPath & "\Sabreconfig.xml") Then
                    Throw New Exception("No existe el archivo Sabreconfig.xml en la ruta de la aplicación")
                End If

                Dim drChangeRow As DataRow = dsConfig.Tables(0).Rows(0)

                drChangeRow.BeginEdit()

                drChangeRow("DirFil") = Me.txtDirFil.Text
                drChangeRow("DirCopy") = Me.txtDirCopia.Text
                drChangeRow("Extension") = Me.txtExtension.Text

                drChangeRow.EndEdit()

                ' antojo marcela
                dsConfig.WriteXml(strPath1 & "\Sabreconfig.xml")

                ' antes
                'dsConfig.WriteXml(Application.StartupPath & "\Sabreconfig.xml")

                MsgBox("Se guardó la Configuración")

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try

        End Sub
    End Class

End Namespace
