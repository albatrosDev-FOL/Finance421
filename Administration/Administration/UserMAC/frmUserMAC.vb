Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmUserMAC
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cboSucursal As System.Windows.Forms.ComboBox
        Friend WithEvents cboUsuario As System.Windows.Forms.ComboBox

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
        Friend WithEvents txtMAC As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdListMAC As System.Windows.Forms.DataGrid
        Friend WithEvents tabAirports As System.Windows.Forms.TabControl
        Friend WithEvents tabListAirports As System.Windows.Forms.TabPage
        Friend WithEvents tabDetailAirport As System.Windows.Forms.TabPage
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUserMAC))
        Me.tabAirports = New System.Windows.Forms.TabControl()
        Me.tabListAirports = New System.Windows.Forms.TabPage()
        Me.grdListMAC = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetailAirport = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cboUsuario = New System.Windows.Forms.ComboBox()
        Me.cboSucursal = New System.Windows.Forms.ComboBox()
        Me.lblCountry = New IntegraMenuUserC.uscLabel()
        Me.lblCode = New IntegraMenuUserC.uscLabel()
        Me.txtMAC = New System.Windows.Forms.TextBox()
        Me.lblDescription = New IntegraMenuUserC.uscLabel()
        Me.tabAirports.SuspendLayout
        Me.tabListAirports.SuspendLayout
        CType(Me.grdListMAC,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetailAirport.SuspendLayout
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
        'tabAirports
        '
        Me.tabAirports.Controls.Add(Me.tabListAirports)
        Me.tabAirports.Controls.Add(Me.tabDetailAirport)
        Me.tabAirports.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabAirports.Location = New System.Drawing.Point(0, 59)
        Me.tabAirports.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabAirports.Multiline = true
        Me.tabAirports.Name = "tabAirports"
        Me.tabAirports.SelectedIndex = 0
        Me.tabAirports.Size = New System.Drawing.Size(1891, 937)
        Me.tabAirports.TabIndex = 0
        '
        'tabListAirports
        '
        Me.tabListAirports.Controls.Add(Me.grdListMAC)
        Me.tabListAirports.Location = New System.Drawing.Point(8, 40)
        Me.tabListAirports.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabListAirports.Name = "tabListAirports"
        Me.tabListAirports.Size = New System.Drawing.Size(1875, 889)
        Me.tabListAirports.TabIndex = 0
        Me.tabListAirports.Text = "Lista"
        '
        'grdListMAC
        '
        Me.grdListMAC.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListMAC.DataMember = ""
        Me.grdListMAC.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListMAC.Location = New System.Drawing.Point(7, 6)
        Me.grdListMAC.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdListMAC.Name = "grdListMAC"
        Me.grdListMAC.ReadOnly = true
        Me.grdListMAC.Size = New System.Drawing.Size(1861, 875)
        Me.grdListMAC.TabIndex = 0
        Me.grdListMAC.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListMAC
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "Sucursal"
        Me.DataGridTextBoxColumn1.Width = 150
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Usuario"
        Me.DataGridTextBoxColumn2.Width = 150
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Dirección MAC"
        Me.DataGridTextBoxColumn3.Width = 150
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "TravelAgyBranchId"
        Me.DataGridTextBoxColumn4.Width = 0
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "UserId"
        Me.DataGridTextBoxColumn5.Width = 0
        '
        'tabDetailAirport
        '
        Me.tabDetailAirport.Controls.Add(Me.GroupBox1)
        Me.tabDetailAirport.Location = New System.Drawing.Point(8, 40)
        Me.tabDetailAirport.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetailAirport.Name = "tabDetailAirport"
        Me.tabDetailAirport.Size = New System.Drawing.Size(1906, 706)
        Me.tabDetailAirport.TabIndex = 1
        Me.tabDetailAirport.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.cboUsuario)
        Me.GroupBox1.Controls.Add(Me.cboSucursal)
        Me.GroupBox1.Controls.Add(Me.lblCountry)
        Me.GroupBox1.Controls.Add(Me.lblCode)
        Me.GroupBox1.Controls.Add(Me.txtMAC)
        Me.GroupBox1.Controls.Add(Me.lblDescription)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 6)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1209, 242)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'cboUsuario
        '
        Me.cboUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboUsuario.Enabled = false
        Me.cboUsuario.Location = New System.Drawing.Point(232, 106)
        Me.cboUsuario.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboUsuario.Name = "cboUsuario"
        Me.cboUsuario.Size = New System.Drawing.Size(918, 34)
        Me.cboUsuario.TabIndex = 13
        '
        'cboSucursal
        '
        Me.cboSucursal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSucursal.Enabled = false
        Me.cboSucursal.Location = New System.Drawing.Point(232, 52)
        Me.cboSucursal.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboSucursal.Name = "cboSucursal"
        Me.cboSucursal.Size = New System.Drawing.Size(918, 34)
        Me.cboSucursal.TabIndex = 12
        '
        'lblCountry
        '
        Me.lblCountry.AutoSize = true
        Me.lblCountry.Location = New System.Drawing.Point(50, 166)
        Me.lblCountry.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCountry.Name = "lblCountry"
        Me.lblCountry.Size = New System.Drawing.Size(164, 26)
        Me.lblCountry.TabIndex = 11
        Me.lblCountry.Text = "Dirección MAC:"
        '
        'lblCode
        '
        Me.lblCode.AutoSize = true
        Me.lblCode.Location = New System.Drawing.Point(50, 58)
        Me.lblCode.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCode.Name = "lblCode"
        Me.lblCode.Size = New System.Drawing.Size(103, 26)
        Me.lblCode.TabIndex = 7
        Me.lblCode.Text = "Sucursal:"
        '
        'txtMAC
        '
        Me.txtMAC.Enabled = false
        Me.txtMAC.Location = New System.Drawing.Point(232, 160)
        Me.txtMAC.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtMAC.MaxLength = 100
        Me.txtMAC.Name = "txtMAC"
        Me.txtMAC.Size = New System.Drawing.Size(918, 32)
        Me.txtMAC.TabIndex = 14
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = true
        Me.lblDescription.Location = New System.Drawing.Point(50, 112)
        Me.lblDescription.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(93, 26)
        Me.lblDescription.TabIndex = 5
        Me.lblDescription.Text = "Usuario:"
        '
        'frmUserMAC
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabAirports)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmUserMAC"
        Me.Controls.SetChildIndex(Me.tabAirports, 0)
        Me.tabAirports.ResumeLayout(false)
        Me.tabListAirports.ResumeLayout(false)
        CType(Me.grdListMAC,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetailAirport.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private mintRowCount As Integer
        Private mintBandera As Integer
        Private mintBanderin As Integer
        Private frmPrim As frmMain

        Private Sub frmUserMAC_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)


            Call gTlbSaveToolBarState(Me.Name)
            Me.tabDetailAirport.Enabled = False

            Call ListSucursal()
            Call ListGrilla("%", "%")
            mintBanderin = 0

        End Sub

        Sub ListGrilla(ByVal Sucursal As String, ByVal Usuario As String)

            Dim objUserMAC As New Users.UserMAC
            Dim dsUserMAC As New DataSet

            Try
                objUserMAC.UdlFileName = gstrBackOfficeUDLName
                objUserMAC.Sucursal = Sucursal
                objUserMAC.Usuario = Usuario

                dsUserMAC = objUserMAC.List

                mintRowCount = dsUserMAC.Tables(0).Rows.Count - 1

                Me.grdListMAC.DataSource = dsUserMAC.Tables(0)
                Me.grdListMAC.TableStyles(0).MappingName = dsUserMAC.Tables(0).TableName
                Me.grdListMAC.TableStyles(0).GridColumnStyles(0).MappingName = "Sucursal"
                Me.grdListMAC.TableStyles(0).GridColumnStyles(1).MappingName = "Usuario"
                Me.grdListMAC.TableStyles(0).GridColumnStyles(2).MappingName = "MAC"
                Me.grdListMAC.TableStyles(0).GridColumnStyles(3).MappingName = "TravelAgyBranchId"
                Me.grdListMAC.TableStyles(0).GridColumnStyles(4).MappingName = "UserId"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objUserMAC = Nothing
            End Try
        End Sub

        Function ListSucursal(Optional ByVal strName As String = "%")

            Dim objUserMAC As New Users.UserMAC
            Dim dsSucursal As New DataSet

            Try

                objUserMAC.UdlFileName = gstrBackOfficeUDLName
                objUserMAC.Sucursal = strName
                dsSucursal = objUserMAC.ListSucursal

                RemoveHandler cboSucursal.SelectedIndexChanged, AddressOf cboSucursal_SelectedIndexChanged

                Me.cboSucursal.DataSource = Nothing
                Me.cboSucursal.Items.Clear()
                Me.cboSucursal.DataSource = dsSucursal.Tables(0)
                Me.cboSucursal.ValueMember = "ID"
                Me.cboSucursal.DisplayMember = "Name"

                AddHandler cboSucursal.SelectedIndexChanged, AddressOf cboSucursal_SelectedIndexChanged


                Me.cboSucursal.SelectedIndex = 0

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objUserMAC = Nothing
            End Try
        End Function

        Function ListUsuario(Optional ByVal strName As String = "%", Optional ByVal intSucursal As Integer = 0)

            Dim objUserMAC As New Users.UserMAC
            Dim dsUsuario As New DataSet

            Try

                objUserMAC.UdlFileName = gstrBackOfficeUDLName
                objUserMAC.TravelAgyBranchId = intSucursal
                objUserMAC.Usuario = strName
                dsUsuario = objUserMAC.ListUsuario

                RemoveHandler cboUsuario.SelectedIndexChanged, AddressOf cboUsuario_SelectedIndexChanged

                Me.cboUsuario.DataSource = Nothing
                Me.cboUsuario.Items.Clear()
                Me.cboUsuario.DataSource = dsUsuario.Tables(0)
                Me.cboUsuario.ValueMember = "CodeUser"
                Me.cboUsuario.DisplayMember = "nombre"

                AddHandler cboUsuario.SelectedIndexChanged, AddressOf cboUsuario_SelectedIndexChanged


            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objUserMAC = Nothing
            End Try
        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListMAC)
                    'Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListMAC)
                    'Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListMAC, mintRowCount)
                    'Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListMAC, mintRowCount)
                    'Call EditItem()
                Case 4 ' Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar

                    Call EditItem()
                    Call gTlbDeActivateNavigation()
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbSaveToolBarState(Me.Name)

                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    mintBanderin = 0
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetailAirport.Enabled = False

                    Me.tabAirports.SelectedTab = Me.tabListAirports
                Case 9 'Borrar
                    Call Delete()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub tabAirports_Click(sender As Object, e As System.EventArgs) Handles tabAirports.Click

            If Me.tabAirports.SelectedTab.Name = "tabDetailAirport" Then

                If Me.grdListMAC.VisibleRowCount > 0 Then

                    Me.cboSucursal.SelectedValue = Me.grdListMAC.Item(Me.grdListMAC.CurrentCell.RowNumber, 3)
                    'crear si hace falta
                    RemoveHandler cboUsuario.SelectedIndexChanged, AddressOf cboUsuario_SelectedIndexChanged
                    Call ListUsuario("%", Me.cboSucursal.SelectedValue)
                    AddHandler cboUsuario.SelectedIndexChanged, AddressOf cboUsuario_SelectedIndexChanged

                    Me.cboUsuario.SelectedValue = Me.grdListMAC.Item(Me.grdListMAC.CurrentCell.RowNumber, 4)
                    Me.txtMAC.Text = Me.grdListMAC.Item(Me.grdListMAC.CurrentCell.RowNumber, 2)

                End If

            End If


        End Sub

        Private Sub cboSucursal_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles cboSucursal.SelectedIndexChanged

            Me.ListUsuario("%", Me.cboSucursal.SelectedValue)

        End Sub

        Private Sub EditItem()

            Me.tabDetailAirport.Enabled = True
            Me.tabAirports.SelectedTab = Me.tabDetailAirport

            Dim oo As Object
            Dim ii As System.EventArgs
            tabAirports_Click(oo, ii)

            Me.cboSucursal.Enabled = False
            Me.cboUsuario.Enabled = False
            Me.txtMAC.Enabled = True
            Me.txtMAC.Focus()

        End Sub

        Private Sub NewItem()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbSaveToolBarState(Me.Name)

            Me.cboSucursal.SelectedIndex = 0
            Dim oo As Object
            Dim ii As System.EventArgs
            cboSucursal_SelectedIndexChanged(oo, ii)

            Me.txtMAC.Text = ""
            Me.cboSucursal.Enabled = True
            Me.cboUsuario.Enabled = True
            Me.txtMAC.Enabled = True
            Me.tabDetailAirport.Enabled = True
            Me.tabAirports.SelectedTab = Me.tabDetailAirport
            mintBanderin = 1

            Me.cboSucursal.Focus()

        End Sub

        Private Sub SaveItem()

            If mValidate() = True Then
                Dim objUserMAC As New Users.UserMAC

                Try

                    objUserMAC.UdlFileName = gstrBackOfficeUDLName
                    objUserMAC.UserId = Me.cboUsuario.SelectedValue
                    objUserMAC.TravelAgyBranchId = Me.cboSucursal.SelectedValue
                    objUserMAC.MAC = Me.txtMAC.Text
                    objUserMAC.Bandera = mintBanderin

                    objUserMAC.Save(gstrUsuario)
                    MessageBox.Show(objUserMAC.Mensaje)

                    Call gTlbActivateNavigation()
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbSaveToolBarState(Me.Name)
                    Call ListGrilla("%", "%")

                    Me.cboSucursal.Enabled = False
                    Me.cboUsuario.Enabled = False
                    Me.txtMAC.Enabled = False
                    Me.tabAirports.SelectedTab = Me.tabListAirports
                    mintBanderin = 0

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    mintBanderin = 0
                    objUserMAC = Nothing
                End Try
            End If

        End Sub

        Private Sub Search()

            Dim objForm As New frmSearchMAC

            objForm.ShowDialog()

            If objForm.Nombre <> Nothing Then

                Call ListGrilla("%", objForm.Nombre)
                'Call ListUsuario(objForm.Nombre, objForm.Sucursal)
                objForm = Nothing
            Else

                MsgBox("Debe seleccionar un usuario")
                objForm.ShowDialog()
            End If

        End Sub

        Private Sub Delete()

        End Sub

        Private Function mValidate() As Boolean

            Dim blnOK As Boolean
            mValidate = True

            If Len(Me.txtMAC.Text) = 0 Then
                MessageBox.Show("Falta digitar la dirección MAC", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Me.cboUsuario.SelectedValue = 0 Then
                MessageBox.Show("Falta seleccionar el Usuario", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

        End Function

        Private Sub tabDetailAirport_Click(sender As Object, e As System.EventArgs) Handles tabDetailAirport.Click

            If Me.grdListMAC.VisibleRowCount > 0 Then

                Me.cboSucursal.SelectedValue = Me.grdListMAC.Item(Me.grdListMAC.CurrentCell.RowNumber, 3)
                'crear si hace falta
                RemoveHandler cboUsuario.SelectedIndexChanged, AddressOf cboUsuario_SelectedIndexChanged
                Call ListUsuario("%", Me.cboSucursal.SelectedValue)
                AddHandler cboUsuario.SelectedIndexChanged, AddressOf cboUsuario_SelectedIndexChanged

                Me.cboUsuario.SelectedValue = Me.grdListMAC.Item(Me.grdListMAC.CurrentCell.RowNumber, 4)
                Me.txtMAC.Text = Me.grdListMAC.Item(Me.grdListMAC.CurrentCell.RowNumber, 2)

            End If


        End Sub


        Private Sub cboUsuario_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles cboUsuario.SelectedIndexChanged

        End Sub

        Friend WithEvents lblCode As IntegraMenuUserC.uscLabel

        Friend WithEvents lblDescription As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCountry As IntegraMenuUserC.uscLabel
    End Class
End Namespace

