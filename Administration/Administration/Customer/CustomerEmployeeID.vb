Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmCustomerEmployeeID
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF

#Region " Windows Form Designer generated code "

        Public Sub New()
            'MyBase.New()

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
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblName As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents txtID As System.Windows.Forms.TextBox
        Friend WithEvents tabCustomerEmployeeID As System.Windows.Forms.TabControl
        Friend WithEvents grdListEmployeeID As System.Windows.Forms.DataGrid
        Friend WithEvents txtEmployeeID As System.Windows.Forms.TextBox
        Friend WithEvents lblEmployeeID As IntegraMenuUserC.uscLabel
        Friend WithEvents txtCustomerName As System.Windows.Forms.TextBox
        Friend WithEvents DataGridBoolColumn1 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents chkInactivo As System.Windows.Forms.CheckBox
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCustomerEmployeeID))
        Me.tabCustomerEmployeeID = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdListEmployeeID = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridBoolColumn1 = New System.Windows.Forms.DataGridBoolColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chkInactivo = New System.Windows.Forms.CheckBox()
        Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtCustomerName = New System.Windows.Forms.TextBox()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.txtEmployeeID = New System.Windows.Forms.TextBox()
        Me.lblCustomer = New IntegraMenuUserC.uscLabel()
        Me.lblName = New IntegraMenuUserC.uscLabel()
        Me.lblEmployeeID = New IntegraMenuUserC.uscLabel()
        Me.tabCustomerEmployeeID.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListEmployeeID,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.SuspendLayout
        '
        'imageList1
        '
        'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"),System.Windows.Forms.ImageListStreamer)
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
        'tabCustomerEmployeeID
        '
        Me.tabCustomerEmployeeID.Controls.Add(Me.tabList)
        Me.tabCustomerEmployeeID.Controls.Add(Me.tabDetail)
        Me.tabCustomerEmployeeID.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabCustomerEmployeeID.Location = New System.Drawing.Point(0, 75)
        Me.tabCustomerEmployeeID.Multiline = true
        Me.tabCustomerEmployeeID.Name = "tabCustomerEmployeeID"
        Me.tabCustomerEmployeeID.SelectedIndex = 0
        Me.tabCustomerEmployeeID.Size = New System.Drawing.Size(744, 433)
        Me.tabCustomerEmployeeID.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdListEmployeeID)
        Me.tabList.Location = New System.Drawing.Point(4, 22)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(736, 407)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdListEmployeeID
        '
        Me.grdListEmployeeID.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListEmployeeID.DataMember = ""
        Me.grdListEmployeeID.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListEmployeeID.Location = New System.Drawing.Point(3, 3)
        Me.grdListEmployeeID.Name = "grdListEmployeeID"
        Me.grdListEmployeeID.ReadOnly = true
        Me.grdListEmployeeID.Size = New System.Drawing.Size(730, 401)
        Me.grdListEmployeeID.TabIndex = 0
        Me.grdListEmployeeID.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListEmployeeID
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridBoolColumn1})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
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
        Me.DataGridTextBoxColumn2.HeaderText = "ID Empelado"
        Me.DataGridTextBoxColumn2.Width = 150
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Descripción"
        Me.DataGridTextBoxColumn3.Width = 150
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Nombre"
        Me.DataGridTextBoxColumn4.Width = 200
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Apellido"
        Me.DataGridTextBoxColumn5.Width = 200
        '
        'DataGridBoolColumn1
        '
        Me.DataGridBoolColumn1.HeaderText = "Inactivo"
        Me.DataGridBoolColumn1.Width = 75
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Location = New System.Drawing.Point(4, 22)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(736, 426)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.chkInactivo)
        Me.GroupBox1.Controls.Add(Me.cmdSearch)
        Me.GroupBox1.Controls.Add(Me.txtCustomerName)
        Me.GroupBox1.Controls.Add(Me.txtID)
        Me.GroupBox1.Controls.Add(Me.txtName)
        Me.GroupBox1.Controls.Add(Me.txtEmployeeID)
        Me.GroupBox1.Controls.Add(Me.lblCustomer)
        Me.GroupBox1.Controls.Add(Me.lblName)
        Me.GroupBox1.Controls.Add(Me.lblEmployeeID)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 8)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(683, 239)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'chkInactivo
        '
        Me.chkInactivo.AutoSize = true
        Me.chkInactivo.Location = New System.Drawing.Point(384, 119)
        Me.chkInactivo.Name = "chkInactivo"
        Me.chkInactivo.Size = New System.Drawing.Size(64, 17)
        Me.chkInactivo.TabIndex = 5
        Me.chkInactivo.Text = "Inactivo"
        Me.chkInactivo.UseVisualStyleBackColor = true
        '
        'cmdSearch
        '
        Me.cmdSearch.Location = New System.Drawing.Point(454, 93)
        Me.cmdSearch.Name = "cmdSearch"
        Me.cmdSearch.Size = New System.Drawing.Size(28, 20)
        Me.cmdSearch.TabIndex = 4
        Me.cmdSearch.Text = "..."
        Me.cmdSearch.Visible = false
        '
        'txtCustomerName
        '
        Me.txtCustomerName.Enabled = false
        Me.txtCustomerName.Location = New System.Drawing.Point(152, 93)
        Me.txtCustomerName.Name = "txtCustomerName"
        Me.txtCustomerName.Size = New System.Drawing.Size(296, 20)
        Me.txtCustomerName.TabIndex = 3
        '
        'txtID
        '
        Me.txtID.Enabled = false
        Me.txtID.Location = New System.Drawing.Point(152, 15)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(80, 20)
        Me.txtID.TabIndex = 0
        Me.txtID.Visible = false
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(152, 67)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(296, 20)
        Me.txtName.TabIndex = 2
        '
        'txtEmployeeID
        '
        Me.txtEmployeeID.Location = New System.Drawing.Point(152, 41)
        Me.txtEmployeeID.Name = "txtEmployeeID"
        Me.txtEmployeeID.Size = New System.Drawing.Size(168, 20)
        Me.txtEmployeeID.TabIndex = 1
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = true
        Me.lblCustomer.Location = New System.Drawing.Point(16, 101)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(39, 13)
        Me.lblCustomer.TabIndex = 2
        Me.lblCustomer.Text = "Cliente"
        '
        'lblName
        '
        Me.lblName.AutoSize = true
        Me.lblName.Location = New System.Drawing.Point(16, 74)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(63, 13)
        Me.lblName.TabIndex = 1
        Me.lblName.Text = "Descripción"
        '
        'lblEmployeeID
        '
        Me.lblEmployeeID.AutoSize = true
        Me.lblEmployeeID.Location = New System.Drawing.Point(16, 48)
        Me.lblEmployeeID.Name = "lblEmployeeID"
        Me.lblEmployeeID.Size = New System.Drawing.Size(83, 13)
        Me.lblEmployeeID.TabIndex = 0
        Me.lblEmployeeID.Text = "ID de Empleado"
        '
        'frmCustomerEmployeeID
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.ClientSize = New System.Drawing.Size(744, 508)
        Me.Controls.Add(Me.tabCustomerEmployeeID)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "frmCustomerEmployeeID"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Controls.SetChildIndex(Me.tabCustomerEmployeeID, 0)
        Me.tabCustomerEmployeeID.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListEmployeeID,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private mintRowCount As Integer
        Private mintCustomerID As Integer
        Private mstrCustomerName As String

        Public Property CustomerName() As String
            Get
                Return mstrCustomerName
            End Get
            Set(ByVal Value As String)
                mstrCustomerName = Value
            End Set
        End Property

        Public Property CustomerId() As Integer
            Get
                Return mintCustomerID
            End Get
            Set(ByVal Value As Integer)
                mintCustomerID = Value
            End Set
        End Property

        Private Sub frmCustomerCenterCost_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

            Me.Tittle = "ID de Empleados de Clientes"


            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False

            Call ListGrilla()
        End Sub

        Private Sub ListGrilla()
            Dim objCustomerEmployeeID As New Customer.clsEmployeeID
            Dim dsCustomerEmployeeID As New DataSet

            Try
                objCustomerEmployeeID.UdlFileName = gstrBackOfficeUDLName
                objCustomerEmployeeID.CustomerID = CustomerId
                dsCustomerEmployeeID = objCustomerEmployeeID.ListAll

                mintRowCount = dsCustomerEmployeeID.Tables(0).Rows.Count - 1

                Me.grdListEmployeeID.DataSource = dsCustomerEmployeeID.Tables(0)
                Me.grdListEmployeeID.TableStyles(0).MappingName = dsCustomerEmployeeID.Tables(0).TableName
                Me.grdListEmployeeID.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListEmployeeID.TableStyles(0).GridColumnStyles(1).MappingName = "CustomerEmployeeID"
                Me.grdListEmployeeID.TableStyles(0).GridColumnStyles(2).MappingName = "Name"
                Me.grdListEmployeeID.TableStyles(0).GridColumnStyles(3).MappingName = "FirstName"
                Me.grdListEmployeeID.TableStyles(0).GridColumnStyles(4).MappingName = "LastName"
                Me.grdListEmployeeID.TableStyles(0).GridColumnStyles(5).MappingName = "Inactivo"

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCustomerEmployeeID = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListEmployeeID)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListEmployeeID)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListEmployeeID, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListEmployeeID, mintRowCount)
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
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True

                    Me.tabCustomerEmployeeID.SelectedTab = Me.tabDetail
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

                    Me.tabDetail.Enabled = False
                    Me.tabCustomerEmployeeID.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub

        Private Sub NewItem()
            Me.tabDetail.Enabled = True
            Me.tabCustomerEmployeeID.SelectedTab = Me.tabDetail

            Me.txtEmployeeID.Text = ""
            Me.txtName.Text = ""
            If Me.CustomerId = 0 Then
                Me.txtID.Text = "0"
                Me.txtCustomerName.Text = ""
                mintCustomerID = 0
                Me.cmdSearch.Enabled = True
                Me.txtEmployeeID.ReadOnly = False
                Me.chkInactivo.Checked = False
            Else
                Me.txtID.Text = "0"
                Me.txtCustomerName.Text = Me.CustomerName
                Me.cmdSearch.Enabled = False
                Me.txtEmployeeID.ReadOnly = False
                Me.chkInactivo.Checked = False
            End If

            If Len(Me.CustomerName) = 0 Then
                Me.cmdSearch.Enabled = True
                Me.txtEmployeeID.Enabled = True
                Me.txtEmployeeID.ReadOnly = False
            End If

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
            Dim objCustomerEmployeeID As New Customer.clsEmployeeID

            Try
                objCustomerEmployeeID.UdlFileName = gstrBackOfficeUDLName
                objCustomerEmployeeID.ID = grdListEmployeeID.Item(grdListEmployeeID.CurrentCell.RowNumber, 0)

                With objCustomerEmployeeID
                    .Load()
                    Me.txtID.Text = .ID
                    Me.txtEmployeeID.Text = .CustomerEmployeeID
                    Me.txtName.Text = .Name
                    Me.txtCustomerName.Text = .CustomerName
                    mintCustomerID = .CustomerID
                    Me.txtEmployeeID.ReadOnly = True
                    Me.chkInactivo.Checked = .Inactivo
                End With

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCustomerEmployeeID = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objCustomerEmployeeID As New Customer.clsEmployeeID

            If mValidate() = True Then
                Try
                    objCustomerEmployeeID.UdlFileName = gstrBackOfficeUDLName
                    objCustomerEmployeeID.ID = Me.txtID.Text
                    objCustomerEmployeeID.CustomerEmployeeID = Me.txtEmployeeID.Text
                    objCustomerEmployeeID.Name = Me.txtName.Text
                    objCustomerEmployeeID.CustomerID = mintCustomerID
                    objCustomerEmployeeID.Inactivo = Me.chkInactivo.Checked

                    If Me.chkInactivo.Checked Then
                        Dim result As DialogResult = MessageBox.Show("Seguro desea inactivar ID de Empleado ?", "ID Empleados", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                        If result = Windows.Forms.DialogResult.Cancel Then
                            objCustomerEmployeeID.Inactivo = False
                        End If
                    End If

                    objCustomerEmployeeID.Save(gstrUsuario)

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListGrilla()

                    Me.tabDetail.Enabled = False
                    Me.tabCustomerEmployeeID.SelectedTab = Me.tabList

                Catch ex As Exception
                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objCustomerEmployeeID = Nothing
                End Try
            End If
        End Sub

        Private Sub Search()

        End Sub

        Private Sub DeleteItem()

        End Sub

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.ThirdPartyTypeID = 1
            objFormSerachCustomer.LastName = True
            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                If objFormSerachCustomer.Customer.HEmployees = 0 Then
                    MessageBox.Show("Cliente no maneja ID de Empleado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mintCustomerID = 0
                    Me.txtCustomerName.Text = ""
                Else
                    mintCustomerID = objFormSerachCustomer.CustomerID
                    Me.txtCustomerName.Text = objFormSerachCustomer.ThirdPartyName
                End If
            Else
                mintCustomerID = 0
                Me.txtCustomerName.Text = ""
            End If
            objFormSerachCustomer = Nothing
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.txtEmployeeID.Text) = 0 Then
                MessageBox.Show("Falta Digitar el ID del Empleado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.txtName.Text) = 0 Then
                MessageBox.Show("Falta Digitar la descripción del ID del Empleado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If mintCustomerID = 0 Then
                MessageBox.Show("Falta Selecionar el cliente", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.txtEmployeeID.Text) > 0 Then
                Dim objCustomerEmployeeID As New Customer.clsEmployeeID
                Dim dsCustomerEmployeeID As New DataSet
                Dim intindex As Integer

                Try
                    objCustomerEmployeeID.UdlFileName = gstrBackOfficeUDLName
                    objCustomerEmployeeID.CustomerID = 0
                    dsCustomerEmployeeID = objCustomerEmployeeID.ListAll

                    objCustomerEmployeeID = Nothing

                    For intindex = 0 To dsCustomerEmployeeID.Tables(0).Rows.Count - 1
                        If dsCustomerEmployeeID.Tables(0).Rows(intindex).Item("CustomerEmployeeID") = Me.txtEmployeeID.Text And _
                           Me.txtID.Text = "0" Then
                            MessageBox.Show("Id de Empleado ya creado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                            mValidate = False
                            Exit Function
                        End If
                    Next
                Catch ex As Exception
                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                    MessageBox.Show(ex.Message, Me.Text)
                End Try
            End If
        End Function

        Private Sub frmCustomerEmployeeID_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmCustomerEmployeeID_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub

        Private Sub tabCustomerEmployeeID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabCustomerEmployeeID.SelectedIndexChanged
            If Me.tabCustomerEmployeeID.SelectedTab Is Me.tabDetail Then
                If Me.grdListEmployeeID.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub
    End Class
End Namespace

