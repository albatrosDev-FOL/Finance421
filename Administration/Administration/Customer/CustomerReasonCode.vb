Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmCustomerReasonCode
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
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents tabCustomerReasonCode As System.Windows.Forms.TabControl
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCustomerName As System.Windows.Forms.TextBox
        Friend WithEvents txtID As System.Windows.Forms.TextBox
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents txtReasonCode As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents lblName As IntegraMenuUserC.uscLabel
        Friend WithEvents lblReasonCode As IntegraMenuUserC.uscLabel
        Friend WithEvents chkInactivo As System.Windows.Forms.CheckBox
        Friend WithEvents DataGridBoolColumn1 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents grdListCustomerReasonCode As System.Windows.Forms.DataGrid
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.tabCustomerReasonCode = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdListCustomerReasonCode = New System.Windows.Forms.DataGrid()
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
        Me.txtReasonCode = New System.Windows.Forms.TextBox()
        Me.lblCustomer = New IntegraMenuUserC.uscLabel()
        Me.lblName = New IntegraMenuUserC.uscLabel()
        Me.lblReasonCode = New IntegraMenuUserC.uscLabel()
        Me.tabCustomerReasonCode.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListCustomerReasonCode,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.SuspendLayout
        '
        'tabCustomerReasonCode
        '
        Me.tabCustomerReasonCode.Controls.Add(Me.tabList)
        Me.tabCustomerReasonCode.Controls.Add(Me.tabDetail)
        Me.tabCustomerReasonCode.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabCustomerReasonCode.Location = New System.Drawing.Point(0, 75)
        Me.tabCustomerReasonCode.Multiline = true
        Me.tabCustomerReasonCode.Name = "tabCustomerReasonCode"
        Me.tabCustomerReasonCode.SelectedIndex = 0
        Me.tabCustomerReasonCode.Size = New System.Drawing.Size(651, 425)
        Me.tabCustomerReasonCode.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdListCustomerReasonCode)
        Me.tabList.Location = New System.Drawing.Point(4, 22)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(643, 399)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdListCustomerReasonCode
        '
        Me.grdListCustomerReasonCode.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListCustomerReasonCode.DataMember = ""
        Me.grdListCustomerReasonCode.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListCustomerReasonCode.Location = New System.Drawing.Point(3, 3)
        Me.grdListCustomerReasonCode.Name = "grdListCustomerReasonCode"
        Me.grdListCustomerReasonCode.ReadOnly = true
        Me.grdListCustomerReasonCode.Size = New System.Drawing.Size(637, 393)
        Me.grdListCustomerReasonCode.TabIndex = 0
        Me.grdListCustomerReasonCode.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListCustomerReasonCode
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
        Me.DataGridTextBoxColumn2.HeaderText = "Código Razón de Viaje"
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
        Me.tabDetail.Size = New System.Drawing.Size(643, 417)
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
        Me.GroupBox1.Controls.Add(Me.txtReasonCode)
        Me.GroupBox1.Controls.Add(Me.lblCustomer)
        Me.GroupBox1.Controls.Add(Me.lblName)
        Me.GroupBox1.Controls.Add(Me.lblReasonCode)
        Me.GroupBox1.Location = New System.Drawing.Point(4, 3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(617, 204)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'chkInactivo
        '
        Me.chkInactivo.AutoSize = true
        Me.chkInactivo.Location = New System.Drawing.Point(404, 123)
        Me.chkInactivo.Name = "chkInactivo"
        Me.chkInactivo.Size = New System.Drawing.Size(64, 17)
        Me.chkInactivo.TabIndex = 5
        Me.chkInactivo.Text = "Inactivo"
        Me.chkInactivo.UseVisualStyleBackColor = true
        '
        'cmdSearch
        '
        Me.cmdSearch.Location = New System.Drawing.Point(474, 97)
        Me.cmdSearch.Name = "cmdSearch"
        Me.cmdSearch.Size = New System.Drawing.Size(28, 20)
        Me.cmdSearch.TabIndex = 4
        Me.cmdSearch.Text = "..."
        Me.cmdSearch.Visible = false
        '
        'txtCustomerName
        '
        Me.txtCustomerName.Enabled = false
        Me.txtCustomerName.Location = New System.Drawing.Point(172, 97)
        Me.txtCustomerName.Name = "txtCustomerName"
        Me.txtCustomerName.Size = New System.Drawing.Size(296, 20)
        Me.txtCustomerName.TabIndex = 3
        '
        'txtID
        '
        Me.txtID.Enabled = false
        Me.txtID.Location = New System.Drawing.Point(172, 19)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(80, 20)
        Me.txtID.TabIndex = 0
        Me.txtID.Visible = false
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(172, 71)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(296, 20)
        Me.txtName.TabIndex = 2
        '
        'txtReasonCode
        '
        Me.txtReasonCode.Location = New System.Drawing.Point(172, 45)
        Me.txtReasonCode.Name = "txtReasonCode"
        Me.txtReasonCode.Size = New System.Drawing.Size(168, 20)
        Me.txtReasonCode.TabIndex = 1
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = true
        Me.lblCustomer.Location = New System.Drawing.Point(18, 101)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(39, 13)
        Me.lblCustomer.TabIndex = 2
        Me.lblCustomer.Text = "Cliente"
        '
        'lblName
        '
        Me.lblName.AutoSize = true
        Me.lblName.Location = New System.Drawing.Point(18, 74)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(63, 13)
        Me.lblName.TabIndex = 1
        Me.lblName.Text = "Descripción"
        '
        'lblReasonCode
        '
        Me.lblReasonCode.AutoSize = true
        Me.lblReasonCode.Location = New System.Drawing.Point(18, 48)
        Me.lblReasonCode.Name = "lblReasonCode"
        Me.lblReasonCode.Size = New System.Drawing.Size(115, 13)
        Me.lblReasonCode.TabIndex = 0
        Me.lblReasonCode.Text = "Código Razón de Viaje"
        '
        'frmCustomerReasonCode
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.ClientSize = New System.Drawing.Size(651, 500)
        Me.Controls.Add(Me.tabCustomerReasonCode)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "frmCustomerReasonCode"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Controls.SetChildIndex(Me.tabCustomerReasonCode, 0)
        Me.tabCustomerReasonCode.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListCustomerReasonCode,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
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

            Me.Tittle = "Razones de viaje de Clientes"

            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False

            Call ListGrilla()
        End Sub

        Private Sub ListGrilla()
            Dim objCustomerReasonCode As New Customer.clsReasonCode
            Dim dsCustomerReasonCode As New DataSet

            Try
                objCustomerReasonCode.UdlFileName = gstrBackOfficeUDLName
                objCustomerReasonCode.CustomerID = CustomerId
                dsCustomerReasonCode = objCustomerReasonCode.ListAll

                mintRowCount = dsCustomerReasonCode.Tables(0).Rows.Count - 1

                Me.grdListCustomerReasonCode.DataSource = dsCustomerReasonCode.Tables(0)
                Me.grdListCustomerReasonCode.TableStyles(0).MappingName = dsCustomerReasonCode.Tables(0).TableName
                Me.grdListCustomerReasonCode.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListCustomerReasonCode.TableStyles(0).GridColumnStyles(1).MappingName = "Code"
                Me.grdListCustomerReasonCode.TableStyles(0).GridColumnStyles(2).MappingName = "Name"
                Me.grdListCustomerReasonCode.TableStyles(0).GridColumnStyles(3).MappingName = "FirstName"
                Me.grdListCustomerReasonCode.TableStyles(0).GridColumnStyles(4).MappingName = "LastName"
                Me.grdListCustomerReasonCode.TableStyles(0).GridColumnStyles(5).MappingName = "Inactivo"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCustomerReasonCode = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListCustomerReasonCode)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListCustomerReasonCode)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListCustomerReasonCode, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListCustomerReasonCode, mintRowCount)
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
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True

                    Me.tabCustomerReasonCode.SelectedTab = Me.tabDetail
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
                    Me.tabCustomerReasonCode.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub

        Private Sub NewItem()
            Me.tabDetail.Enabled = True
            Me.tabCustomerReasonCode.SelectedTab = Me.tabDetail

            If Me.CustomerId = 0 Then
                Me.txtID.Text = "0"
                Me.txtReasonCode.Text = ""
                Me.txtReasonCode.ReadOnly = False
                Me.txtName.Text = ""
                Me.txtCustomerName.Text = ""
                mintCustomerID = 0
                Me.cmdSearch.Enabled = True
                Me.chkInactivo.Checked = False
            Else
                Me.txtID.Text = "0"
                Me.txtReasonCode.Text = ""
                Me.txtReasonCode.ReadOnly = False
                Me.txtName.Text = ""
                Me.txtCustomerName.Text = Me.CustomerName
                Me.cmdSearch.Enabled = False
                Me.chkInactivo.Checked = False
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
            Dim objCustomerReasonCode As New Customer.clsReasonCode

            Try
                objCustomerReasonCode.UdlFileName = gstrBackOfficeUDLName
                objCustomerReasonCode.ID = grdListCustomerReasonCode.Item(grdListCustomerReasonCode.CurrentCell.RowNumber, 0)

                With objCustomerReasonCode
                    .Load()
                    Me.txtID.Text = .ID
                    Me.txtReasonCode.Text = .Code
                    Me.txtName.Text = .Name
                    Me.txtCustomerName.Text = .CustomerName
                    mintCustomerID = .CustomerID
                    Me.txtReasonCode.ReadOnly = True
                    Me.chkInactivo.Checked = .Inactivo
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCustomerReasonCode = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objCustomerReasonCode As New Customer.clsReasonCode

            If mValidate() = True Then
                Try
                    objCustomerReasonCode.UdlFileName = gstrBackOfficeUDLName
                    objCustomerReasonCode.ID = Me.txtID.Text
                    objCustomerReasonCode.Code = Me.txtReasonCode.Text
                    objCustomerReasonCode.Name = Me.txtName.Text
                    objCustomerReasonCode.CustomerID = mintCustomerID
                    objCustomerReasonCode.Inactivo = Me.chkInactivo.Checked

                    If Me.chkInactivo.Checked Then
                        Dim result As DialogResult = MessageBox.Show("Seguro desea inactivar la razón de viaje ?", "Razones de viaje de Clientes", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                        If result = Windows.Forms.DialogResult.Cancel Then
                            objCustomerReasonCode.Inactivo = False
                        End If
                    End If

                    objCustomerReasonCode.Save(gstrUsuario)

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
                    Me.tabCustomerReasonCode.SelectedTab = Me.tabList

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objCustomerReasonCode = Nothing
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
                If objFormSerachCustomer.Customer.HReasonCode = 0 Then
                    MessageBox.Show("Cliente Selecionado no Maneja Razón de Viaje", "Erro!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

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

        Private Sub frmCustomerReasonCode_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmCustomerReasonCode_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub

        Private Sub tabCustomerReasonCode_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabCustomerReasonCode.SelectedIndexChanged
            If Not IsNothing(Me.grdListCustomerReasonCode.DataSource) Then
                If Me.tabCustomerReasonCode.SelectedTab Is Me.tabDetail Then
                    If Me.grdListCustomerReasonCode.DataSource.Rows.Count > 0 Then
                        Call EditItem()
                    End If
                End If
            End If

        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.txtReasonCode.Text) = 0 Then
                MessageBox.Show("Falta digitar el código de la razón de viaje", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.txtName.Text) = 0 Then
                MessageBox.Show("Falta digitar la descripción de la razón de viaje", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If mintCustomerID = 0 Then
                MessageBox.Show("Falta selecionar el cliente", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.txtReasonCode.Text) > 0 And Me.txtID.Text = "0" Then
                Dim objCustomerReasonCode As New Customer.clsReasonCode
                Dim dsCustomerReasonCode As New DataSet
                Dim intindex As Integer

                Try
                    objCustomerReasonCode.UdlFileName = gstrBackOfficeUDLName
                    objCustomerReasonCode.CustomerID = mintCustomerID
                    dsCustomerReasonCode = objCustomerReasonCode.ListAll

                    objCustomerReasonCode = Nothing

                    For intindex = 0 To dsCustomerReasonCode.Tables(0).Rows.Count - 1
                        If dsCustomerReasonCode.Tables(0).Rows(intindex).Item("code") = Me.txtReasonCode.Text Then
                            MessageBox.Show("Razón de Viaje ya creada", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                            mValidate = False
                            Exit Function
                        End If
                    Next
                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                End Try
            End If
        End Function
    End Class

End Namespace
