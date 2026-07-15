Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class FrmActivitiesEconomicas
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
        Friend WithEvents GrdListActivitiesEconomicas As System.Windows.Forms.DataGrid
        Friend WithEvents TabListActivitiesEconomics As System.Windows.Forms.TabPage
        Friend WithEvents TabDetailsActivitiesEconomis As System.Windows.Forms.TabPage
        Friend WithEvents TabActivitiesEconomics As System.Windows.Forms.TabControl
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents TxtName As System.Windows.Forms.TextBox
        Friend WithEvents TxtCodeDANE As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel

        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmActivitiesEconomicas))
        Me.TabActivitiesEconomics = New System.Windows.Forms.TabControl()
        Me.TabListActivitiesEconomics = New System.Windows.Forms.TabPage()
        Me.GrdListActivitiesEconomicas = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.TabDetailsActivitiesEconomis = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.TxtName = New System.Windows.Forms.TextBox()
        Me.TxtCodeDANE = New System.Windows.Forms.TextBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.TabActivitiesEconomics.SuspendLayout
        Me.TabListActivitiesEconomics.SuspendLayout
        CType(Me.GrdListActivitiesEconomicas,System.ComponentModel.ISupportInitialize).BeginInit
        Me.TabDetailsActivitiesEconomis.SuspendLayout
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
        'TabActivitiesEconomics
        '
        Me.TabActivitiesEconomics.Controls.Add(Me.TabListActivitiesEconomics)
        Me.TabActivitiesEconomics.Controls.Add(Me.TabDetailsActivitiesEconomis)
        Me.TabActivitiesEconomics.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabActivitiesEconomics.Location = New System.Drawing.Point(0, 59)
        Me.TabActivitiesEconomics.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TabActivitiesEconomics.Name = "TabActivitiesEconomics"
        Me.TabActivitiesEconomics.SelectedIndex = 0
        Me.TabActivitiesEconomics.Size = New System.Drawing.Size(1891, 937)
        Me.TabActivitiesEconomics.TabIndex = 0
        '
        'TabListActivitiesEconomics
        '
        Me.TabListActivitiesEconomics.Controls.Add(Me.GrdListActivitiesEconomicas)
        Me.TabListActivitiesEconomics.Location = New System.Drawing.Point(8, 40)
        Me.TabListActivitiesEconomics.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TabListActivitiesEconomics.Name = "TabListActivitiesEconomics"
        Me.TabListActivitiesEconomics.Size = New System.Drawing.Size(1875, 889)
        Me.TabListActivitiesEconomics.TabIndex = 0
        Me.TabListActivitiesEconomics.Text = "Lista"
        '
        'GrdListActivitiesEconomicas
        '
        Me.GrdListActivitiesEconomicas.DataMember = ""
        Me.GrdListActivitiesEconomicas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GrdListActivitiesEconomicas.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.GrdListActivitiesEconomicas.Location = New System.Drawing.Point(0, 0)
        Me.GrdListActivitiesEconomicas.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GrdListActivitiesEconomicas.Name = "GrdListActivitiesEconomicas"
        Me.GrdListActivitiesEconomicas.ReadOnly = true
        Me.GrdListActivitiesEconomicas.Size = New System.Drawing.Size(1875, 889)
        Me.GrdListActivitiesEconomicas.TabIndex = 0
        Me.GrdListActivitiesEconomicas.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.GrdListActivitiesEconomicas
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "ID"
        Me.DataGridTextBoxColumn1.Width = 0
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Código DANE"
        Me.DataGridTextBoxColumn2.Width = 110
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Descripción"
        Me.DataGridTextBoxColumn3.Width = 250
        '
        'TabDetailsActivitiesEconomis
        '
        Me.TabDetailsActivitiesEconomis.Controls.Add(Me.GroupBox1)
        Me.TabDetailsActivitiesEconomis.Location = New System.Drawing.Point(8, 40)
        Me.TabDetailsActivitiesEconomis.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TabDetailsActivitiesEconomis.Name = "TabDetailsActivitiesEconomis"
        Me.TabDetailsActivitiesEconomis.Size = New System.Drawing.Size(1875, 889)
        Me.TabDetailsActivitiesEconomis.TabIndex = 1
        Me.TabDetailsActivitiesEconomis.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.TxtName)
        Me.GroupBox1.Controls.Add(Me.TxtCodeDANE)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(26, 6)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(891, 198)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'TxtName
        '
        Me.TxtName.Location = New System.Drawing.Point(232, 110)
        Me.TxtName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TxtName.MaxLength = 100
        Me.TxtName.Name = "TxtName"
        Me.TxtName.Size = New System.Drawing.Size(602, 32)
        Me.TxtName.TabIndex = 1
        '
        'TxtCodeDANE
        '
        Me.TxtCodeDANE.Location = New System.Drawing.Point(232, 52)
        Me.TxtCodeDANE.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TxtCodeDANE.Name = "TxtCodeDANE"
        Me.TxtCodeDANE.Size = New System.Drawing.Size(151, 32)
        Me.TxtCodeDANE.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(41, 110)
        Me.Label2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(138, 26)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Descripción :"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(41, 52)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(167, 26)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Código DANE : "
        '
        'FrmActivitiesEconomicas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.TabActivitiesEconomics)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "FrmActivitiesEconomicas"
        Me.Controls.SetChildIndex(Me.TabActivitiesEconomics, 0)
        Me.TabActivitiesEconomics.ResumeLayout(false)
        Me.TabListActivitiesEconomics.ResumeLayout(false)
        CType(Me.GrdListActivitiesEconomicas,System.ComponentModel.ISupportInitialize).EndInit
        Me.TabDetailsActivitiesEconomis.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private mintRowCount
        Private mintID As Integer
        Const ECONOMICACTIVITIES As Integer = 1
        Private mdsActivities As DataSet

        Private Sub FrmActivitiesEconomicas_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbSaveToolBarState(Me.Name)

            Call ListGrilla()
        End Sub

        Sub ListGrilla()

            Dim objActivities As New ActivitiesEconomics.ActivitiesEconomics
            Dim dsActivities As New DataSet

            Try
                objActivities.UdlFileName = gstrBackOfficeUDLName

                dsActivities = objActivities.List

                mintRowCount = dsActivities.Tables(0).Rows.Count - 1

                Me.GrdListActivitiesEconomicas.DataSource = dsActivities.Tables(0)
                Me.GrdListActivitiesEconomicas.TableStyles(0).MappingName = dsActivities.Tables(0).TableName
                Me.GrdListActivitiesEconomicas.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.GrdListActivitiesEconomicas.TableStyles(0).GridColumnStyles(1).MappingName = "CodeDANE"
                Me.GrdListActivitiesEconomicas.TableStyles(0).GridColumnStyles(2).MappingName = "Name"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objActivities = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.GrdListActivitiesEconomicas)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.GrdListActivitiesEconomicas)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.GrdListActivitiesEconomicas, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.GrdListActivitiesEconomicas, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()

                    Call gTlbDeActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.TabDetailsActivitiesEconomis.Enabled = True

                    Me.TabActivitiesEconomics.SelectedTab = Me.TabDetailsActivitiesEconomis
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.TabDetailsActivitiesEconomis.Enabled = False

                    Me.TabActivitiesEconomics.SelectedTab = Me.TabListActivitiesEconomics
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select

        End Sub


        Private Sub NewItem()

            Me.TabActivitiesEconomics.SelectedTab = Me.TabDetailsActivitiesEconomis
            Me.TabDetailsActivitiesEconomis.Enabled = True

            Me.TxtCodeDANE.Text = ""
            Me.TxtName.Text = ""
            mintID = 0

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)

        End Sub

        Private Sub EditItem()
            Dim objActivitiesEconomics As New ActivitiesEconomics.ActivitiesEconomics
            Dim objDataSet As DataSet

            Try
                objActivitiesEconomics.UdlFileName = gstrBackOfficeUDLName
                mintID = Me.GrdListActivitiesEconomicas.Item(Me.GrdListActivitiesEconomicas.CurrentCell.RowNumber, 0)
                objActivitiesEconomics.ID = mintID

                With objActivitiesEconomics

                    .Load()
                    Me.TxtCodeDANE.Text = .CodeDANE
                    Me.TxtName.Text = .Name

                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objActivitiesEconomics = Nothing
                objDataSet = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objActivities As New ActivitiesEconomics.ActivitiesEconomics

            If mValidate() = True Then

                Try
                    objActivities.UdlFileName = gstrBackOfficeUDLName
                    objActivities.ID = mintID
                    objActivities.CodeDANE = Me.TxtCodeDANE.Text
                    objActivities.Name = TxtName.Text

                    objActivities.Save(gstrUsuario)

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListGrilla()

                    Me.TabDetailsActivitiesEconomis.Enabled = False
                    Me.TabActivitiesEconomics.SelectedTab = Me.TabListActivitiesEconomics

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objActivities = Nothing
                End Try
            End If
        End Sub

        Private Sub Search()

        End Sub

        Private Sub DeleteItem()

        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.TxtCodeDANE.Text) = 0 Then
                MessageBox.Show("Falta el código DANE de la Actividad Economica", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function
            End If

            If Not IsNumeric(Me.TxtCodeDANE.Text) Then
                MessageBox.Show("Código no válido", "Código!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If


            If Len(Me.TxtName.Text) = 0 Then
                MessageBox.Show("Falta la descripción de la Actividad Economica", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function
            End If

        End Function

        Private Sub TabActivitiesEconomics_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TabActivitiesEconomics.SelectedIndexChanged
            If Me.TabActivitiesEconomics.SelectedTab Is Me.TabDetailsActivitiesEconomis Then
                If Me.GrdListActivitiesEconomicas.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

        End Sub
    End Class

End Namespace
