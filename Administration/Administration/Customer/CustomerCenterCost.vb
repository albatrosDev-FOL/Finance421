Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmCustomerCenterCost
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
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents tabCustomerCenterCost As System.Windows.Forms.TabControl
        Friend WithEvents grdListCustomerCenterCost As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblCenterCost As IntegraMenuUserC.uscLabel
        Friend WithEvents lblName As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents txtCenterCost As System.Windows.Forms.TextBox
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents txtID As System.Windows.Forms.TextBox
        Friend WithEvents txtCustomerName As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents TxtAddress As System.Windows.Forms.TextBox
        Friend WithEvents txtPhone As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridBoolColumn1 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents chkInactivo As System.Windows.Forms.CheckBox
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.tabCustomerCenterCost = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdListCustomerCenterCost = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridBoolColumn1 = New System.Windows.Forms.DataGridBoolColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.lblName = New IntegraMenuUserC.uscLabel()
        Me.TxtAddress = New System.Windows.Forms.TextBox()
        Me.lblCenterCost = New IntegraMenuUserC.uscLabel()
        Me.chkInactivo = New System.Windows.Forms.CheckBox()
        Me.txtCenterCost = New System.Windows.Forms.TextBox()
        Me.txtPhone = New System.Windows.Forms.TextBox()
        Me.lblCustomer = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtCustomerName = New System.Windows.Forms.TextBox()
        Me.tabCustomerCenterCost.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListCustomerCenterCost,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.SuspendLayout
        '
        'tabCustomerCenterCost
        '
        Me.tabCustomerCenterCost.Controls.Add(Me.tabList)
        Me.tabCustomerCenterCost.Controls.Add(Me.tabDetail)
        Me.tabCustomerCenterCost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabCustomerCenterCost.Location = New System.Drawing.Point(0, 75)
        Me.tabCustomerCenterCost.Multiline = true
        Me.tabCustomerCenterCost.Name = "tabCustomerCenterCost"
        Me.tabCustomerCenterCost.SelectedIndex = 0
        Me.tabCustomerCenterCost.Size = New System.Drawing.Size(710, 439)
        Me.tabCustomerCenterCost.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdListCustomerCenterCost)
        Me.tabList.Location = New System.Drawing.Point(4, 22)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(702, 413)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdListCustomerCenterCost
        '
        Me.grdListCustomerCenterCost.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListCustomerCenterCost.DataMember = ""
        Me.grdListCustomerCenterCost.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListCustomerCenterCost.Location = New System.Drawing.Point(3, 2)
        Me.grdListCustomerCenterCost.Name = "grdListCustomerCenterCost"
        Me.grdListCustomerCenterCost.ReadOnly = true
        Me.grdListCustomerCenterCost.Size = New System.Drawing.Size(696, 413)
        Me.grdListCustomerCenterCost.TabIndex = 0
        Me.grdListCustomerCenterCost.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListCustomerCenterCost
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridBoolColumn1})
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
        Me.DataGridTextBoxColumn2.HeaderText = "Centro de Costo"
        Me.DataGridTextBoxColumn2.Width = 75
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
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "Dirección"
        Me.DataGridTextBoxColumn6.Width = 200
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = ""
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.HeaderText = "Teléfono"
        Me.DataGridTextBoxColumn7.Width = 75
        '
        'DataGridBoolColumn1
        '
        Me.DataGridBoolColumn1.HeaderText = "Inactivo"
        Me.DataGridBoolColumn1.Width = 75
        '
        'tabDetail
        '
        Me.tabDetail.BackColor = System.Drawing.SystemColors.Control
        Me.tabDetail.Controls.Add(Me.lblName)
        Me.tabDetail.Controls.Add(Me.TxtAddress)
        Me.tabDetail.Controls.Add(Me.lblCenterCost)
        Me.tabDetail.Controls.Add(Me.chkInactivo)
        Me.tabDetail.Controls.Add(Me.txtCenterCost)
        Me.tabDetail.Controls.Add(Me.txtPhone)
        Me.tabDetail.Controls.Add(Me.lblCustomer)
        Me.tabDetail.Controls.Add(Me.Label2)
        Me.tabDetail.Controls.Add(Me.txtName)
        Me.tabDetail.Controls.Add(Me.Label1)
        Me.tabDetail.Controls.Add(Me.txtID)
        Me.tabDetail.Controls.Add(Me.cmdSearch)
        Me.tabDetail.Controls.Add(Me.txtCustomerName)
        Me.tabDetail.Location = New System.Drawing.Point(4, 22)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(702, 433)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'lblName
        '
        Me.lblName.AutoSize = true
        Me.lblName.Location = New System.Drawing.Point(9, 127)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(63, 13)
        Me.lblName.TabIndex = 1
        Me.lblName.Text = "Descripción"
        '
        'TxtAddress
        '
        Me.TxtAddress.Location = New System.Drawing.Point(148, 72)
        Me.TxtAddress.Name = "TxtAddress"
        Me.TxtAddress.Size = New System.Drawing.Size(168, 20)
        Me.TxtAddress.TabIndex = 2
        '
        'lblCenterCost
        '
        Me.lblCenterCost.AutoSize = true
        Me.lblCenterCost.Location = New System.Drawing.Point(9, 49)
        Me.lblCenterCost.Name = "lblCenterCost"
        Me.lblCenterCost.Size = New System.Drawing.Size(83, 13)
        Me.lblCenterCost.TabIndex = 0
        Me.lblCenterCost.Text = "Centro de Costo"
        '
        'chkInactivo
        '
        Me.chkInactivo.AutoSize = true
        Me.chkInactivo.Location = New System.Drawing.Point(480, 150)
        Me.chkInactivo.Name = "chkInactivo"
        Me.chkInactivo.Size = New System.Drawing.Size(64, 17)
        Me.chkInactivo.TabIndex = 7
        Me.chkInactivo.Text = "Inactivo"
        Me.chkInactivo.UseVisualStyleBackColor = true
        '
        'txtCenterCost
        '
        Me.txtCenterCost.Location = New System.Drawing.Point(148, 46)
        Me.txtCenterCost.Name = "txtCenterCost"
        Me.txtCenterCost.Size = New System.Drawing.Size(396, 20)
        Me.txtCenterCost.TabIndex = 1
        '
        'txtPhone
        '
        Me.txtPhone.Location = New System.Drawing.Point(148, 98)
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.Size = New System.Drawing.Size(396, 20)
        Me.txtPhone.TabIndex = 3
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = true
        Me.lblCustomer.Location = New System.Drawing.Point(9, 154)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(39, 13)
        Me.lblCustomer.TabIndex = 2
        Me.lblCustomer.Text = "Cliente"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(9, 101)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(49, 13)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "Teléfono"
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(148, 124)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(296, 20)
        Me.txtName.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(9, 75)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(52, 13)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Dirección"
        '
        'txtID
        '
        Me.txtID.Enabled = false
        Me.txtID.Location = New System.Drawing.Point(148, 20)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(80, 20)
        Me.txtID.TabIndex = 0
        Me.txtID.Visible = false
        '
        'cmdSearch
        '
        Me.cmdSearch.Location = New System.Drawing.Point(450, 150)
        Me.cmdSearch.Name = "cmdSearch"
        Me.cmdSearch.Size = New System.Drawing.Size(24, 20)
        Me.cmdSearch.TabIndex = 6
        Me.cmdSearch.Text = "..."
        Me.cmdSearch.Visible = false
        '
        'txtCustomerName
        '
        Me.txtCustomerName.Enabled = false
        Me.txtCustomerName.Location = New System.Drawing.Point(148, 150)
        Me.txtCustomerName.Name = "txtCustomerName"
        Me.txtCustomerName.Size = New System.Drawing.Size(296, 20)
        Me.txtCustomerName.TabIndex = 5
        '
        'frmCustomerCenterCost
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScroll = true
        Me.ClientSize = New System.Drawing.Size(710, 514)
        Me.Controls.Add(Me.tabCustomerCenterCost)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmCustomerCenterCost"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Controls.SetChildIndex(Me.tabCustomerCenterCost, 0)
        Me.tabCustomerCenterCost.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListCustomerCenterCost,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.tabDetail.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private mintRowCount As Integer
        Private mintCustomerID As Integer
        Private mstrCustomerName As String

        Public Property CustomerId() As Integer
            Get
                Return mintCustomerID
            End Get
            Set(ByVal Value As Integer)
                mintCustomerID = Value
            End Set
        End Property

        Public Property CustomerName() As String
            Get
                Return mstrCustomerName
            End Get
            Set(ByVal Value As String)
                mstrCustomerName = Value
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

            Me.Tittle = "Centros de Costo Clientes"
            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False
            Call ListGrilla()
        End Sub

        Private Sub ListGrilla()
            Dim objCustomerCenterCost As New Customer.clsCustomerCenterCost
            Dim dsCustomerCenterCost As New DataSet

            Try
                objCustomerCenterCost.UdlFileName = gstrBackOfficeUDLName
                objCustomerCenterCost.CustomerID = CustomerId
                dsCustomerCenterCost = objCustomerCenterCost.List

                mintRowCount = dsCustomerCenterCost.Tables(0).Rows.Count - 1

                Me.grdListCustomerCenterCost.DataSource = dsCustomerCenterCost.Tables(0)
                Me.grdListCustomerCenterCost.TableStyles(0).MappingName = dsCustomerCenterCost.Tables(0).TableName
                Me.grdListCustomerCenterCost.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListCustomerCenterCost.TableStyles(0).GridColumnStyles(1).MappingName = "CostCenter"
                Me.grdListCustomerCenterCost.TableStyles(0).GridColumnStyles(2).MappingName = "Name"
                Me.grdListCustomerCenterCost.TableStyles(0).GridColumnStyles(3).MappingName = "FirstName"
                Me.grdListCustomerCenterCost.TableStyles(0).GridColumnStyles(4).MappingName = "LastName"
                Me.grdListCustomerCenterCost.TableStyles(0).GridColumnStyles(5).MappingName = "Address"
                Me.grdListCustomerCenterCost.TableStyles(0).GridColumnStyles(6).MappingName = "Phone"
                Me.grdListCustomerCenterCost.TableStyles(0).GridColumnStyles(7).MappingName = "Inactivo"


            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCustomerCenterCost = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListCustomerCenterCost)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListCustomerCenterCost)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListCustomerCenterCost, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListCustomerCenterCost, mintRowCount)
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

                    Me.tabCustomerCenterCost.SelectedTab = Me.tabDetail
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
                    Me.tabCustomerCenterCost.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub

        Private Sub NewItem()
            Me.tabDetail.Enabled = True
            Me.tabCustomerCenterCost.SelectedTab = Me.tabDetail

            If mintCustomerID = 0 Then
                Me.txtID.Text = "0"
                Me.txtCenterCost.Text = ""
                Me.txtCenterCost.ReadOnly = False
                Me.txtName.Text = ""
                Me.txtCustomerName.Text = ""
                mintCustomerID = 0
                Me.cmdSearch.Enabled = True
                Me.chkInactivo.Enabled = True
                Me.chkInactivo.Checked = False
            Else
                Me.txtID.Text = "0"
                Me.txtCenterCost.Text = ""
                Me.txtCenterCost.ReadOnly = False
                Me.txtName.Text = ""
                Me.TxtAddress.Text = ""
                Me.txtPhone.Text = ""
                Me.txtCustomerName.Text = Me.CustomerName
                Me.cmdSearch.Enabled = False
                Me.chkInactivo.Checked = False
            End If

            If Len(Me.CustomerName) = 0 Then
                Me.cmdSearch.Enabled = True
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
            Dim objCustomerCenterCost As New Customer.clsCustomerCenterCost

            Try
                objCustomerCenterCost.UdlFileName = gstrBackOfficeUDLName
                objCustomerCenterCost.ID = grdListCustomerCenterCost.Item(grdListCustomerCenterCost.CurrentCell.RowNumber, 0)

                With objCustomerCenterCost
                    .Load()
                    Me.txtID.Text = .ID
                    Me.txtCenterCost.Text = .CostCenter
                    Me.txtName.Text = .Name
                    mintCustomerID = .CustomerID
                    Me.txtCustomerName.Text = .CustomerName
                    Me.txtCenterCost.ReadOnly = True
                    Me.TxtAddress.Text = .Address
                    Me.txtPhone.Text = .Phone
                    Me.chkInactivo.Checked = .Inactivo
                End With

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCustomerCenterCost = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objCustomerCenterCost As New Customer.clsCustomerCenterCost

            If mValidate() = True Then
                Try
                    objCustomerCenterCost.UdlFileName = gstrBackOfficeUDLName
                    objCustomerCenterCost.ID = Me.txtID.Text
                    objCustomerCenterCost.CostCenter = Me.txtCenterCost.Text
                    objCustomerCenterCost.Name = Me.txtName.Text
                    objCustomerCenterCost.CustomerID = mintCustomerID
                    objCustomerCenterCost.Phone = Me.txtPhone.Text
                    objCustomerCenterCost.Address = Me.TxtAddress.Text
                    objCustomerCenterCost.Inactivo = Me.chkInactivo.Checked

                    If Me.chkInactivo.Checked Then
                        Dim result As DialogResult = MessageBox.Show("Seguro desea inactivar el centro de costo ?", "Centros de Costo Clientes", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                        If result = Windows.Forms.DialogResult.Cancel Then
                            objCustomerCenterCost.Inactivo = False
                        End If
                    End If

                    objCustomerCenterCost.Save(gstrUsuario)

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListGrilla()

                    Me.tabDetail.Enabled = False
                    Me.tabCustomerCenterCost.SelectedTab = Me.tabList
                    Me.txtPhone.Text = ""
                    Me.TxtAddress.Text = ""

                Catch ex As Exception
                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objCustomerCenterCost = Nothing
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
                If objFormSerachCustomer.Customer.HCostCenter = 0 Then
                    mintCustomerID = 0
                    Me.txtCustomerName.Text = ""

                    MessageBox.Show("Cliente Selecionado no maneja Centro de Costo", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

            If Len(Me.txtCenterCost.Text) = 0 Then
                MessageBox.Show("Falta Digitar el centro de costo!!", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.txtName.Text) = 0 Then
                MessageBox.Show("Falta Digitar la descripción del centro de costo!!", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If mintCustomerID = 0 Then
                MessageBox.Show("Falta Selecionar el Cliente", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.txtCenterCost.Text) > 0 Then
                Dim objCustomerCenterCost As New Customer.clsCustomerCenterCost
                Dim dsCustomerCenterCost As New DataSet
                Dim intIndex As Integer

                Try
                    objCustomerCenterCost.UdlFileName = gstrBackOfficeUDLName
                    objCustomerCenterCost.CustomerID = mintCustomerID
                    dsCustomerCenterCost = objCustomerCenterCost.List

                    objCustomerCenterCost = Nothing

                    For intIndex = 0 To dsCustomerCenterCost.Tables(0).Rows.Count - 1
                        If dsCustomerCenterCost.Tables(0).Rows(intIndex).Item("CostCenter") = Me.txtCenterCost.Text And _
                           Me.txtID.Text = "0" Then
                            MessageBox.Show("Centro de Costo ya Creado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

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

        Private Sub tabCustomerCenterCost_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabCustomerCenterCost.SelectedIndexChanged
            If Me.tabCustomerCenterCost.SelectedTab Is Me.tabDetail Then
                If Me.grdListCustomerCenterCost.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Sub frmCustomerCenterCost_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmCustomerCenterCost_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub

        Private Sub tabList_Click(sender As System.Object, e As System.EventArgs) Handles tabList.Click

        End Sub
    End Class

End Namespace
