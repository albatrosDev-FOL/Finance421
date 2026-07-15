#Region "Creation And Modification Information"
'********************CREATION DATE: FEBRUARY 10 2004***************
'********************DEVELOPED BY:  ELKIN RODRIGUEZ M**************
'********************MODIFIED BY:  Ing. Daniel Torres *************
'********************Modified Date: 05/03/2004 ********************
#End Region
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports BasicTables
Namespace Administration
    Public Class frmBasicTable
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)


   

#Region "Variables"
        Private mstrTableName As String
        Private mintRowCount As Integer
        Friend WithEvents chkActivo As CheckBox
        Private mstrFormName As String
#End Region

#Region "Properties"
        Public Property TableName() As String
            Get
                Return mstrTableName
            End Get

            Set(ByVal strName As String)
                mstrTableName = strName
            End Set
        End Property
        Public Property FormName() As String
            Get
                Return mstrFormName
            End Get

            Set(ByVal value As String)
                mstrFormName = value
                Me.Text = mstrFormName
            End Set
        End Property
#End Region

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
        Friend WithEvents Básicos As System.Windows.Forms.GroupBox
        Friend WithEvents lblDescription As IntegraMenuUserC.uscLabel
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents txtCode As System.Windows.Forms.TextBox
        Friend WithEvents lblCode As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdListBasicTable As System.Windows.Forms.DataGrid
        Friend WithEvents tabBasicTable As System.Windows.Forms.TabControl
        Friend WithEvents tabListBasicTable As System.Windows.Forms.TabPage
        Friend WithEvents tabDetailBasicTable As System.Windows.Forms.TabPage
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBasicTable))
        Me.tabBasicTable = New System.Windows.Forms.TabControl()
        Me.tabListBasicTable = New System.Windows.Forms.TabPage()
        Me.grdListBasicTable = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetailBasicTable = New System.Windows.Forms.TabPage()
        Me.Básicos = New System.Windows.Forms.GroupBox()
        Me.txtCode = New System.Windows.Forms.TextBox()
        Me.lblCode = New IntegraMenuUserC.uscLabel()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblDescription = New IntegraMenuUserC.uscLabel()
            Me.chkActivo = New System.Windows.Forms.CheckBox()
            Me.tabBasicTable.SuspendLayout()
            Me.tabListBasicTable.SuspendLayout()
            CType(Me.grdListBasicTable, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetailBasicTable.SuspendLayout()
            Me.Básicos.SuspendLayout()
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
            'tabBasicTable
            '
            Me.tabBasicTable.Controls.Add(Me.tabListBasicTable)
            Me.tabBasicTable.Controls.Add(Me.tabDetailBasicTable)
            Me.tabBasicTable.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabBasicTable.Location = New System.Drawing.Point(0, 59)
            Me.tabBasicTable.Multiline = True
            Me.tabBasicTable.Name = "tabBasicTable"
            Me.tabBasicTable.SelectedIndex = 0
            Me.tabBasicTable.Size = New System.Drawing.Size(1891, 937)
            Me.tabBasicTable.TabIndex = 0
            '
            'tabListBasicTable
            '
            Me.tabListBasicTable.Controls.Add(Me.grdListBasicTable)
            Me.tabListBasicTable.Location = New System.Drawing.Point(4, 22)
            Me.tabListBasicTable.Name = "tabListBasicTable"
            Me.tabListBasicTable.Size = New System.Drawing.Size(1883, 911)
            Me.tabListBasicTable.TabIndex = 0
            Me.tabListBasicTable.Text = "Lista"
            '
            'grdListBasicTable
            '
            Me.grdListBasicTable.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdListBasicTable.DataMember = ""
            Me.grdListBasicTable.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListBasicTable.Location = New System.Drawing.Point(3, 8)
            Me.grdListBasicTable.Name = "grdListBasicTable"
            Me.grdListBasicTable.ReadOnly = True
            Me.grdListBasicTable.Size = New System.Drawing.Size(1877, 901)
            Me.grdListBasicTable.TabIndex = 0
            Me.grdListBasicTable.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListBasicTable
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.Width = 250
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.Width = 250
            '
            'tabDetailBasicTable
            '
            Me.tabDetailBasicTable.Controls.Add(Me.Básicos)
            Me.tabDetailBasicTable.Location = New System.Drawing.Point(4, 22)
            Me.tabDetailBasicTable.Name = "tabDetailBasicTable"
            Me.tabDetailBasicTable.Size = New System.Drawing.Size(1883, 911)
            Me.tabDetailBasicTable.TabIndex = 1
            Me.tabDetailBasicTable.Text = "Detalle"
            '
            'Básicos
            '
            Me.Básicos.Controls.Add(Me.chkActivo)
            Me.Básicos.Controls.Add(Me.txtCode)
            Me.Básicos.Controls.Add(Me.lblCode)
            Me.Básicos.Controls.Add(Me.txtName)
            Me.Básicos.Controls.Add(Me.lblDescription)
            Me.Básicos.Dock = System.Windows.Forms.DockStyle.Top
            Me.Básicos.Location = New System.Drawing.Point(0, 0)
            Me.Básicos.Name = "Básicos"
            Me.Básicos.Size = New System.Drawing.Size(1883, 142)
            Me.Básicos.TabIndex = 0
            Me.Básicos.TabStop = False
            '
            'txtCode
            '
            Me.txtCode.Enabled = False
            Me.txtCode.Location = New System.Drawing.Point(83, 22)
            Me.txtCode.Name = "txtCode"
            Me.txtCode.Size = New System.Drawing.Size(40, 20)
            Me.txtCode.TabIndex = 0
            '
            'lblCode
            '
            Me.lblCode.AutoSize = True
            Me.lblCode.Location = New System.Drawing.Point(15, 24)
            Me.lblCode.Name = "lblCode"
            Me.lblCode.Size = New System.Drawing.Size(43, 13)
            Me.lblCode.TabIndex = 2
            Me.lblCode.Text = "Código:"
            '
            'txtName
            '
            Me.txtName.Location = New System.Drawing.Point(84, 48)
            Me.txtName.MaxLength = 50
            Me.txtName.Name = "txtName"
            Me.txtName.Size = New System.Drawing.Size(160, 20)
            Me.txtName.TabIndex = 1
            '
            'lblDescription
            '
            Me.lblDescription.AutoSize = True
            Me.lblDescription.Location = New System.Drawing.Point(15, 51)
            Me.lblDescription.Name = "lblDescription"
            Me.lblDescription.Size = New System.Drawing.Size(63, 13)
            Me.lblDescription.TabIndex = 0
            Me.lblDescription.Text = "Descripción"
            '
            'chkActivo
            '
            Me.chkActivo.AutoSize = True
            Me.chkActivo.Location = New System.Drawing.Point(15, 74)
            Me.chkActivo.Name = "chkActivo"
            Me.chkActivo.Size = New System.Drawing.Size(56, 17)
            Me.chkActivo.TabIndex = 1
            Me.chkActivo.Text = "Activo"
            Me.chkActivo.UseVisualStyleBackColor = True
            '
            'frmBasicTable
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabBasicTable)
            Me.Name = "frmBasicTable"
            Me.Controls.SetChildIndex(Me.tabBasicTable, 0)
            Me.tabBasicTable.ResumeLayout(False)
            Me.tabListBasicTable.ResumeLayout(False)
            CType(Me.grdListBasicTable,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetailBasicTable.ResumeLayout(false)
        Me.Básicos.ResumeLayout(false)
        Me.Básicos.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmBasicTable_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetailBasicTable.Enabled = False

            Call ListGrilla(mstrTableName)

            If TableName = "Destinations" Or TableName = "SalesType" Then
                chkActivo.Visible = True
            Else
                chkActivo.Visible = False
            End If
        End Sub

        Function ListGrilla(ByVal strTableName As String, Optional ByVal strName As String = "")
            Dim objBasicTables As New BasicTables.clsBasicTable
            Dim dsBasicTable As New DataSet

            Try
                objBasicTables.UdlFileName = gstrBackOfficeUDLName
                objBasicTables.TableName = strTableName
                objBasicTables.Name = strName

                dsBasicTable = objBasicTables.List
                mintRowCount = dsBasicTable.Tables(0).Rows.Count - 1

                Me.grdListBasicTable.DataSource = dsBasicTable.Tables(0)
                Me.grdListBasicTable.TableStyles(0).MappingName = dsBasicTable.Tables(0).TableName
                Me.grdListBasicTable.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListBasicTable.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
                Me.grdListBasicTable.TableStyles(0).GridColumnStyles(2).MappingName = "Estado"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBasicTables = Nothing
            End Try
        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListBasicTable)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListBasicTable)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListBasicTable, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListBasicTable, mintRowCount)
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
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetailBasicTable.Enabled = True
                    Me.tabBasicTable.SelectedTab = Me.tabDetailBasicTable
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

                    Me.tabDetailBasicTable.Enabled = False

                    Me.tabBasicTable.SelectedTab = Me.tabListBasicTable
                Case 9 ' Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()
            Me.tabDetailBasicTable.Enabled = True
            Me.tabBasicTable.SelectedTab = Me.tabDetailBasicTable

            Me.txtCode.Text = 0
            Me.txtName.Text = ""

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub EditItem()
            Dim objBasicTables As New BasicTables.clsBasicTable
            Try

                objBasicTables.UdlFileName = gstrBackOfficeUDLName
                    objBasicTables.TableName = mstrTableName
                    objBasicTables.ID = grdListBasicTable.Item(grdListBasicTable.CurrentCell.RowNumber, 0)

                    With objBasicTables
                        .Load()
                        Me.txtCode.Text = .ID
                    Me.txtName.Text = .Name
                    If mstrTableName = "Destinations" Or mstrTableName = "SalesType" Then
                        chkActivo.Checked = .Active

                    End If
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBasicTables = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objBasicTables As New BasicTables.clsBasicTable

            If mValidate() = True Then
                Try
                    objBasicTables.UdlFileName = gstrBackOfficeUDLName
                    objBasicTables.TableName = Me.TableName
                    objBasicTables.ID = Me.txtCode.Text
                    objBasicTables.Name = Me.txtName.Text
                    objBasicTables.OtherName = Me.Text
                    If Me.TableName = "Destinations" Or Me.TableName = "SalesType" Then
                        objBasicTables.Active = chkActivo.Checked
                    End If
                    objBasicTables.Save(gstrUsuario)

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListGrilla(mstrTableName)

                    Me.tabDetailBasicTable.Enabled = False
                    Me.tabBasicTable.SelectedTab = Me.tabListBasicTable

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objBasicTables = Nothing
                End Try
            End If
        End Sub

        Private Sub Search()

        End Sub

        Private Sub DeleteItem()
            If (Not validateTable()) Then
                Dim objBasicTables As New BasicTables.clsBasicTable
                Try
                    objBasicTables.UdlFileName = gstrBackOfficeUDLName
                    objBasicTables.TableName = Me.TableName
                    objBasicTables.ID = grdListBasicTable.Item(grdListBasicTable.CurrentCell.RowNumber, 0)
                    objBasicTables.Name = grdListBasicTable.Item(grdListBasicTable.CurrentCell.RowNumber, 1)
                    objBasicTables.OtherName = Me.TableName
                    objBasicTables.Delete(gstrUsuario)
                    Call ListGrilla(mstrTableName)
                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objBasicTables = Nothing
                End Try
            Else

                Exit Sub

            End If
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.txtName.Text) = 0 Then
                MessageBox.Show("Falta escribir la descripción", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function
            End If
            If (validateTable()) Then
                Exit Function
            End If

            If Me.txtCode.Text = 0 Then
                Dim objBasicTables As New BasicTables.clsBasicTable
                Dim dsBasicTable As New DataSet

                Try
                    objBasicTables.UdlFileName = gstrBackOfficeUDLName
                    objBasicTables.TableName = mstrTableName
                    objBasicTables.Name = Me.txtName.Text
                    dsBasicTable = objBasicTables.List

                    If Not (dsBasicTable Is Nothing) Then
                        If dsBasicTable.Tables(0).Rows.Count > 0 Then
                            mValidate = False

                            Exit Function
                        End If
                    End If
                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objBasicTables = Nothing
                End Try
            End If
        End Function

        Private Function validateTable() As Boolean
            Dim res As Boolean = False
            If Me.TableName.Equals("FE_SupplierType") Then
                Dim objBasicTables As New BasicTables.clsBasicTable
                objBasicTables.UdlFileName = gstrBackOfficeUDLName
                objBasicTables.TableName = mstrTableName
                objBasicTables.ID = grdListBasicTable.Item(grdListBasicTable.CurrentCell.RowNumber, 0)
                res = objBasicTables.isAssociateSupplier()
                If res Then
                    MessageBox.Show("Se encuentra asociado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
            Return res
        End Function

        Private Sub tabBasicTable_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabBasicTable.SelectedIndexChanged
            If Me.tabBasicTable.SelectedTab Is Me.tabDetailBasicTable Then
                If Me.grdListBasicTable.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub
    End Class
End Namespace

