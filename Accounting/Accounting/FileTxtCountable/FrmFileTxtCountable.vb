Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Accounting
    Public Class FrmFileTxtCountable
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

#Region " Código generado por el Diseñador de Windows Forms "

        Public Sub New()
            MyBase.New()

            'El Diseñador de Windows Forms requiere esta llamada.
            InitializeComponent()

            'Agregar cualquier inicialización después de la llamada a InitializeComponent()

        End Sub

        'Form reemplaza a Dispose para limpiar la lista de componentes.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Requerido por el Diseñador de Windows Forms
        Private components As System.ComponentModel.IContainer

        'NOTA: el Diseñador de Windows Forms requiere el siguiente procedimiento
        'Puede modificarse utilizando el Diseñador de Windows Forms. 
        'No lo modifique con el editor de código.
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents BttnAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents CmbSeparator As System.Windows.Forms.ComboBox
        Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmFileTxtCountable))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.CmbSeparator = New System.Windows.Forms.ComboBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.BttnAccept = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
            Me.GroupBox1.SuspendLayout()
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
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.dtpFinalDate)
            Me.GroupBox1.Controls.Add(Me.dtpInitialDate)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.CmbSeparator)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Location = New System.Drawing.Point(0, 62)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(368, 114)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Rango de fechas"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtpFinalDate.Location = New System.Drawing.Point(89, 76)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(273, 20)
            Me.dtpFinalDate.TabIndex = 2
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtpInitialDate.Location = New System.Drawing.Point(89, 50)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(273, 20)
            Me.dtpInitialDate.TabIndex = 1
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(17, 23)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(64, 21)
            Me.Label3.TabIndex = 5
            Me.Label3.Text = "Separador:"
            '
            'CmbSeparator
            '
            Me.CmbSeparator.Items.AddRange(New Object() {"TAB", "Punto y Coma (;)", "Coma (,)", "Pipe (|)"})
            Me.CmbSeparator.Location = New System.Drawing.Point(89, 23)
            Me.CmbSeparator.Name = "CmbSeparator"
            Me.CmbSeparator.Size = New System.Drawing.Size(273, 21)
            Me.CmbSeparator.TabIndex = 0
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(17, 82)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(40, 21)
            Me.Label2.TabIndex = 3
            Me.Label2.Text = "Hasta:"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(17, 55)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(40, 15)
            Me.Label1.TabIndex = 2
            Me.Label1.Text = "Desde:"
            '
            'BttnAccept
            '
            Me.BttnAccept.Location = New System.Drawing.Point(302, 180)
            Me.BttnAccept.Name = "BttnAccept"
            Me.BttnAccept.Size = New System.Drawing.Size(70, 21)
            Me.BttnAccept.TabIndex = 1
            Me.BttnAccept.Text = "Aceptar"
            '
            'FrmFileTxtCountable
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.BttnAccept)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "FrmFileTxtCountable"
            Me.Size = New System.Drawing.Size(375, 204)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.BttnAccept, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub BttnAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BttnAccept.Click
            Dim objDatosTxt As New DatosArchivoTxt.ExportarTexto
            Dim strSeparator As String
            Dim strArchi As String



            'Me.SaveFileDialog1.FileName = Me.txtFileName.Text
            SaveFileDialog1.Filter = "Texto|*.txt|All|*.*"

            Me.SaveFileDialog1.ShowDialog()
            Me.SaveFileDialog1.DefaultExt = "txt"

            strArchi = Me.SaveFileDialog1.FileName()

            If strArchi <> "" Then

                objDatosTxt.FileName = strArchi

                Try



                    Select Case Me.CmbSeparator.SelectedIndex
                        Case 0
                            strSeparator = vbTab
                        Case 1
                            strSeparator = ";"
                        Case 2
                            strSeparator = ","
                        Case 3
                            strSeparator = "|"

                    End Select


                    objDatosTxt.Desde = Me.dtpInitialDate.Value
                    objDatosTxt.Hasta = Me.dtpFinalDate.Value
                    objDatosTxt.Separator = strSeparator
                    objDatosTxt.UdlFileName = gstrBackOfficeUDLName

                    objDatosTxt.FileTxtMovCountable()
                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                End Try
            Else

            End If




        End Sub

        Private Sub FrmFileTxtCountable_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            Me.dtpInitialDate.Value = System.DateTime.Now
            Me.dtpFinalDate.Value = System.DateTime.Now

            Me.CmbSeparator.SelectedIndex = 0

        End Sub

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
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
        

        'Private Sub FrmFileTxtCountable_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub FrmFileTxtCountable_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub
    End Class
End Namespace

