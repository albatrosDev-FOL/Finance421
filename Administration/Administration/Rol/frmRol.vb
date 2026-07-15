Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmRol
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)


  
        Private frmPrim As frmMain
        Private objRol As Rol.clsRol
        Private mintRowCount As Integer
        Private dsSalida As Rol.dsRolOpcion
        Private dsRol As DataSet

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
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents TabList As System.Windows.Forms.TabPage
        Friend WithEvents TabDetalle As System.Windows.Forms.TabPage
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents trvRol As System.Windows.Forms.TreeView
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtRol As System.Windows.Forms.TextBox
        Friend WithEvents txtDescription As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRol))
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.TabList = New System.Windows.Forms.TabPage()
            Me.grdList = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.TabDetalle = New System.Windows.Forms.TabPage()
            Me.txtDescription = New System.Windows.Forms.TextBox()
            Me.txtRol = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.trvRol = New System.Windows.Forms.TreeView()
            Me.tabListDetail.SuspendLayout()
            Me.TabList.SuspendLayout()
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabDetalle.SuspendLayout()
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
            'tabListDetail
            '
            Me.tabListDetail.Controls.Add(Me.TabList)
            Me.tabListDetail.Controls.Add(Me.TabDetalle)
            Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
            Me.tabListDetail.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(975, 669)
            Me.tabListDetail.TabIndex = 0
            '
            'TabList
            '
            Me.TabList.Controls.Add(Me.grdList)
            Me.TabList.Location = New System.Drawing.Point(4, 26)
            Me.TabList.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.TabList.Name = "TabList"
            Me.TabList.Size = New System.Drawing.Size(967, 639)
            Me.TabList.TabIndex = 0
            Me.TabList.Text = "Lista"
            '
            'grdList
            '
            Me.grdList.DataMember = ""
            Me.grdList.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdList.Location = New System.Drawing.Point(0, 0)
            Me.grdList.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdList.Name = "grdList"
            Me.grdList.ReadOnly = True
            Me.grdList.Size = New System.Drawing.Size(967, 639)
            Me.grdList.TabIndex = 0
            Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdList
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Código"
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Rol"
            Me.DataGridTextBoxColumn2.Width = 200
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Descripción"
            Me.DataGridTextBoxColumn3.Width = 200
            '
            'TabDetalle
            '
            Me.TabDetalle.Controls.Add(Me.txtDescription)
            Me.TabDetalle.Controls.Add(Me.txtRol)
            Me.TabDetalle.Controls.Add(Me.Label2)
            Me.TabDetalle.Controls.Add(Me.Label1)
            Me.TabDetalle.Controls.Add(Me.trvRol)
            Me.TabDetalle.Location = New System.Drawing.Point(4, 26)
            Me.TabDetalle.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.TabDetalle.Name = "TabDetalle"
            Me.TabDetalle.Size = New System.Drawing.Size(984, 638)
            Me.TabDetalle.TabIndex = 1
            Me.TabDetalle.Text = "Detalle"
            '
            'txtDescription
            '
            Me.txtDescription.Location = New System.Drawing.Point(120, 73)
            Me.txtDescription.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtDescription.Name = "txtDescription"
            Me.txtDescription.Size = New System.Drawing.Size(476, 23)
            Me.txtDescription.TabIndex = 4
            '
            'txtRol
            '
            Me.txtRol.Location = New System.Drawing.Point(120, 31)
            Me.txtRol.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtRol.Name = "txtRol"
            Me.txtRol.Size = New System.Drawing.Size(476, 23)
            Me.txtRol.TabIndex = 3
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(20, 78)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(82, 17)
            Me.Label2.TabIndex = 2
            Me.Label2.Text = "Descripción"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(20, 35)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(29, 17)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Rol"
            '
            'trvRol
            '
            Me.trvRol.CheckBoxes = True
            Me.trvRol.Location = New System.Drawing.Point(4, 112)
            Me.trvRol.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.trvRol.Name = "trvRol"
            Me.trvRol.Size = New System.Drawing.Size(972, 517)
            Me.trvRol.TabIndex = 0
            '
            'frmRol
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.tabListDetail)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmRol"
            Me.Size = New System.Drawing.Size(975, 728)
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.TabList.ResumeLayout(False)
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabDetalle.ResumeLayout(False)
            Me.TabDetalle.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmRol_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)


            objRol = New Rol.clsRol
            objRol.udlFile = gstrAutheticationUDLName

            dsRol = New DataSet
            dsRol = objRol.ListRol

            mintRowCount = dsRol.Tables(0).Rows.Count - 1

            Me.grdList.DataSource = dsRol.Tables(0)
            Me.grdList.TableStyles(0).MappingName = dsRol.Tables(0).TableName
            Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "CodeRole"
            Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
            Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Description"
            Me.tabListDetail.SelectedTab = Me.TabList
        End Sub

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click

            If Me.tabListDetail.SelectedTab.Name = "TabDetalle" Then
                '''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
                '''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
                '''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
                '''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
                '''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True

                ' cargar el treeview

                ' cargamos el rol activo al componente
                objRol.CodeRole = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 0)
                Me.txtRol.Text = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 1)
                Me.txtDescription.Text = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 2)

                trvRol.Nodes.Clear()

                Dim dsMenu As New DataSet
                dsMenu = objRol.ListMenu

                Dim NodeMenu As TreeNode

                Dim row As DataRow
                For Each row In dsMenu.Tables(0).Rows

                    NodeMenu = New TreeNode
                    NodeMenu.Text = row.Item("Name")
                    NodeMenu.Tag = row.Item("Code")
                    If row.Item("Activo") = 0 Then
                        NodeMenu.Checked = False
                    Else
                        NodeMenu.Checked = True
                    End If

                    trvRol.Nodes.Add(NodeMenu)

                    objRol.Menu = row.Item("Code")
                    Dim dsSubMenu As New DataSet
                    dsSubMenu = objRol.ListSubMenu

                    'submenu
                    Dim rowS As DataRow
                    Dim NodeSubMenu As TreeNode
                    For Each rowS In dsSubMenu.Tables(0).Rows

                        NodeSubMenu = New TreeNode

                        NodeSubMenu.Text = rowS.Item("Name")
                        NodeSubMenu.Tag = rowS.Item("Code")
                        If rowS.Item("Activo") = 0 Then
                            NodeSubMenu.Checked = False
                        Else
                            NodeSubMenu.Checked = True
                        End If

                        NodeMenu.Nodes.Add(NodeSubMenu)

                        'item
                        objRol.SubMenu = rowS.Item("Code")
                        Dim dsItem As New DataSet
                        dsItem = objRol.ListItem

                        Dim rowI As DataRow
                        Dim NodeItem As TreeNode

                        For Each rowI In dsItem.Tables(0).Rows

                            NodeItem = New TreeNode

                            NodeItem.Text = rowI.Item("Name")
                            NodeItem.Tag = rowI.Item("Code")
                            If rowI.Item("Activo") = 0 Then
                                NodeItem.Checked = False
                            Else
                                NodeItem.Checked = True
                            End If

                            NodeSubMenu.Nodes.Add(NodeItem)

                            'subitem
                            objRol.Item = rowI.Item("Code")
                            Dim dsSubItem As New DataSet
                            dsSubItem = objRol.ListSubItem

                            Dim rowSI As DataRow
                            Dim NodeSubItem As TreeNode

                            For Each rowSI In dsSubItem.Tables(0).Rows

                                NodeSubItem = New TreeNode

                                NodeSubItem.Text = rowSI.Item("Name")
                                NodeSubItem.Tag = rowSI.Item("Code")
                                If rowSI.Item("Activo") = 0 Then
                                    NodeSubItem.Checked = False
                                Else
                                    NodeSubItem.Checked = True
                                End If

                                NodeItem.Nodes.Add(NodeSubItem)

                            Next    'subitem

                        Next    ' item

                    Next    'submenu

                Next    'menu

            Else    ' lista

                '''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                '''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                '''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                '''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
                '''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False
                Call NoEdition()
            End If
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdList)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdList, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdList, mintRowCount)
                Case 4 'Buscar

                Case 5 'Nuevo

                    Call NewRol()

                Case 6 'Editar

                    Me.Edition()
                    Me.tabListDetail.SelectedTab = Me.TabDetalle
                    Dim oo As Object
                    Dim ee As System.EventArgs
                    tabListDetail_Click(oo, ee)

                Case 7 'Grabar

                    Call SaveRol()

                Case 8 'Deshacer

                    Me.NoEdition()
                    Me.tabListDetail.SelectedTab = Me.TabList

                Case 9 'Eliminar
                    Call DeleteDocument()

                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select

        End Sub

        Private Sub Edition()   'habilitacion de botones y campos en edicion
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub NoEdition() 'deshabilitacion de botones y campos en no edicion
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Public Sub NewRol()

            Me.Edition()
            '''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True
            objRol.CodeRole = 0
            Me.tabListDetail.SelectedTab = Me.TabDetalle
            Me.txtRol.Text = ""
            Me.txtDescription.Text = ""

            Dim dsMenu As New DataSet
            dsMenu = objRol.ListMenu

            Dim NodeMenu As TreeNode

            Dim row As DataRow
            For Each row In dsMenu.Tables(0).Rows

                NodeMenu = New TreeNode
                NodeMenu.Text = row.Item("Name")
                NodeMenu.Tag = row.Item("Code")
                If row.Item("Activo") = 0 Then
                    NodeMenu.Checked = False
                Else
                    NodeMenu.Checked = True
                End If

                trvRol.Nodes.Add(NodeMenu)

                objRol.Menu = row.Item("Code")
                Dim dsSubMenu As New DataSet
                dsSubMenu = objRol.ListSubMenu

                'submenu
                Dim rowS As DataRow
                Dim NodeSubMenu As TreeNode
                For Each rowS In dsSubMenu.Tables(0).Rows

                    NodeSubMenu = New TreeNode

                    NodeSubMenu.Text = rowS.Item("Name")
                    NodeSubMenu.Tag = rowS.Item("Code")
                    If rowS.Item("Activo") = 0 Then
                        NodeSubMenu.Checked = False
                    Else
                        NodeSubMenu.Checked = True
                    End If

                    NodeMenu.Nodes.Add(NodeSubMenu)

                    'item
                    objRol.SubMenu = rowS.Item("Code")
                    Dim dsItem As New DataSet
                    dsItem = objRol.ListItem

                    Dim rowI As DataRow
                    Dim NodeItem As TreeNode

                    For Each rowI In dsItem.Tables(0).Rows

                        NodeItem = New TreeNode

                        NodeItem.Text = rowI.Item("Name")
                        NodeItem.Tag = rowI.Item("Code")
                        If rowI.Item("Activo") = 0 Then
                            NodeItem.Checked = False
                        Else
                            NodeItem.Checked = True
                        End If

                        NodeSubMenu.Nodes.Add(NodeItem)

                        'subitem
                        objRol.Item = rowI.Item("Code")
                        Dim dsSubItem As New DataSet
                        dsSubItem = objRol.ListSubItem

                        Dim rowSI As DataRow
                        Dim NodeSubItem As TreeNode

                        For Each rowSI In dsSubItem.Tables(0).Rows

                            NodeSubItem = New TreeNode

                            NodeSubItem.Text = rowSI.Item("Name")
                            NodeSubItem.Tag = rowSI.Item("Code")
                            If rowSI.Item("Activo") = 0 Then
                                NodeSubItem.Checked = False
                            Else
                                NodeSubItem.Checked = True
                            End If

                            NodeItem.Nodes.Add(NodeSubItem)

                        Next    'subitem

                    Next    ' item

                Next    'submenu

            Next    'menu

            Me.txtRol.Focus()

        End Sub

        Private Sub trvRol_AfterCheck(ByVal sender As Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles trvRol.AfterCheck
            ' intentar validación de padre no desmarque cuando tiene hijo marcado

            If e.Node.Checked Then
                If e.Node.Parent Is Nothing Then
                Else
                    If e.Node.Parent.Checked Then
                    Else
                        e.Node.Parent.Checked = True
                    End If
                End If
            End If

        End Sub

        Public Sub SaveRol()
            Try
                If Me.txtRol.Text <> "" And Me.txtDescription.Text <> "" Then
                    Me.NoEdition()
                    'objRol.CodeRole ya está asignado, si es nuevo es 0
                    objRol.Description = Me.txtDescription.Text
                    objRol.Name = Me.txtRol.Text
                    objRol.udlFileBackOffice = gstrBackOfficeUDLName

                    ' recorrer el treeview
                    dsSalida = New Rol.dsRolOpcion
                    Dim nodeM As TreeNode
                    Try
                        For Each nodeM In trvRol.Nodes

                            If nodeM.Checked Then

                                Dim drNewRow As DataRow =
                                    dsSalida.Aut_OptionMPermission_Role.NewRow
                                ' el problema es cuando esta repetido algun code
                                ' en jerarquia
                                'If nodeM.Tag = 66 Then
                                '    MsgBox("yuyu")
                                'End If
                                drNewRow("CodeRole") = objRol.CodeRole
                                drNewRow("CodeOpM") = nodeM.Tag
                                dsSalida.Tables(0).Rows.Add(drNewRow)
                            End If
                            Recorre(nodeM, dsSalida)
                        Next
                    Catch ex As Exception
                        
                    End Try
                    objRol.RolOp = dsSalida
                    If objRol.Save(gstrUsuario) Then
                        If objRol.CodeRole = 0 Then
                            Dim drNewRow As DataRow = dsRol.Tables(0).NewRow
                            drNewRow("CodeRole") = objRol.NewReg
                            drNewRow("Name") = objRol.Name
                            drNewRow("Description") = objRol.Description
                            dsRol.Tables(0).Rows.Add(drNewRow)
                        End If
                        Me.tabListDetail.SelectedTab = Me.TabList
                    Else
                        MsgBox("Error, reintente")
                    End If
                Else
                    MsgBox("Debe digitar el rol y la descripción")
                End If
            Catch ex As Exception
                MsgBox("Existe inconsistencia en las tablas de usuarios - roles y opciones")
            End Try
        End Sub

        Public Sub DeleteDocument()

            'MsgBox("No se puede borrar")
            ' aqui debe borrar un rol completo, ver cual es el problema

            objRol.CodeRole = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 0)
            objRol.Name = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 1)
            objRol.udlFileBackOffice = gstrBackOfficeUDLName
            If objRol.DeleteRol(gstrUsuario) Then

                Dim intUU As Integer
                intUU = Me.grdList.CurrentCell.RowNumber()
                dsRol.Tables(0).Rows.RemoveAt(intUU)
            Else
                MsgBox("Error")
            End If

        End Sub

        Public Sub Recorre(ByRef nodeI As TreeNode, ByRef dsSalida As DataSet)
            Dim nodeS As TreeNode
            For Each nodeS In nodeI.Nodes

                If nodeS.Checked Then

                    Dim drNewRow As DataRow = dsSalida.Tables(0).NewRow
                    drNewRow("CodeRole") = objRol.CodeRole
                    drNewRow("CodeOpM") = nodeS.Tag
                    dsSalida.Tables(0).Rows.Add(drNewRow)

                    drNewRow = Nothing
                End If

                Recorre(nodeS, dsSalida)
            Next
        End Sub
    End Class
End Namespace

