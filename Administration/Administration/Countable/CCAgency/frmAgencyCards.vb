Imports BackOffice.Backoffice
Imports System.Windows.Forms

Namespace Administration

    Public Class frmAgencyCards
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents lblOwner As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCardClass As IntegraMenuUserC.uscLabel
        Friend WithEvents lblIssuerBank As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCardType As IntegraMenuUserC.uscLabel
        Friend WithEvents lblNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents txtOwner As System.Windows.Forms.TextBox
        Friend WithEvents txtNumber As System.Windows.Forms.TextBox
        Friend WithEvents cboCardClass As System.Windows.Forms.ComboBox
        Friend WithEvents cboCardType As System.Windows.Forms.ComboBox
        Friend WithEvents cboBank As System.Windows.Forms.ComboBox
        Friend WithEvents lblCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents tabCustomerCards As System.Windows.Forms.TabControl
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdListCustomerCards As System.Windows.Forms.DataGrid
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents chkInactivo As System.Windows.Forms.CheckBox
        Friend WithEvents DataGridBoolColumn1 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents cmdSearchCustomer As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.tabCustomerCards = New System.Windows.Forms.TabControl()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.grdListCustomerCards = New System.Windows.Forms.DataGrid()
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
            Me.cmdSearchCustomer = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.cboCardClass = New System.Windows.Forms.ComboBox()
            Me.cboCardType = New System.Windows.Forms.ComboBox()
            Me.cboBank = New System.Windows.Forms.ComboBox()
            Me.txtNumber = New System.Windows.Forms.TextBox()
            Me.txtOwner = New System.Windows.Forms.TextBox()
            Me.lblCardType = New IntegraMenuUserC.uscLabel()
            Me.lblNumber = New IntegraMenuUserC.uscLabel()
            Me.lblIssuerBank = New IntegraMenuUserC.uscLabel()
            Me.lblCardClass = New IntegraMenuUserC.uscLabel()
            Me.lblOwner = New IntegraMenuUserC.uscLabel()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.tabCustomerCards.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdListCustomerCards, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetail.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            Me.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth16Bit
            Me.imageList1.ImageSize = New System.Drawing.Size(25, 25)
            Me.imageList1.ImageStream = Nothing
            '
            'tabCustomerCards
            '
            Me.tabCustomerCards.Controls.Add(Me.tabList)
            Me.tabCustomerCards.Controls.Add(Me.tabDetail)
            Me.tabCustomerCards.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabCustomerCards.Location = New System.Drawing.Point(0, 59)
            Me.tabCustomerCards.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabCustomerCards.Multiline = True
            Me.tabCustomerCards.Name = "tabCustomerCards"
            Me.tabCustomerCards.SelectedIndex = 0
            Me.tabCustomerCards.Size = New System.Drawing.Size(2521, 1243)
            Me.tabCustomerCards.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.grdListCustomerCards)
            Me.tabList.Location = New System.Drawing.Point(4, 26)
            Me.tabList.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(2513, 1213)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'grdListCustomerCards
            '
            Me.grdListCustomerCards.DataMember = ""
            Me.grdListCustomerCards.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListCustomerCards.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListCustomerCards.Location = New System.Drawing.Point(0, 0)
            Me.grdListCustomerCards.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdListCustomerCards.Name = "grdListCustomerCards"
            Me.grdListCustomerCards.ReadOnly = True
            Me.grdListCustomerCards.Size = New System.Drawing.Size(2513, 1213)
            Me.grdListCustomerCards.TabIndex = 0
            Me.grdListCustomerCards.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListCustomerCards
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridBoolColumn1})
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
            Me.DataGridTextBoxColumn2.HeaderText = "Numero de Tarjeta"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Tarjeta Habiente"
            Me.DataGridTextBoxColumn3.Width = 150
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Nombre Cliente"
            Me.DataGridTextBoxColumn4.Width = 150
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Apellido Cliente"
            Me.DataGridTextBoxColumn5.Width = 150
            '
            'DataGridBoolColumn1
            '
            Me.DataGridBoolColumn1.HeaderText = "Inactivo"
            Me.DataGridBoolColumn1.Width = 75
            '
            'tabDetail
            '
            Me.tabDetail.Controls.Add(Me.GroupBox1)
            Me.tabDetail.Location = New System.Drawing.Point(4, 26)
            Me.tabDetail.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(2513, 1213)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'GroupBox1
            '
            Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox1.Controls.Add(Me.chkInactivo)
            Me.GroupBox1.Controls.Add(Me.cmdSearchCustomer)
            Me.GroupBox1.Controls.Add(Me.txtCustomer)
            Me.GroupBox1.Controls.Add(Me.cboCardClass)
            Me.GroupBox1.Controls.Add(Me.cboCardType)
            Me.GroupBox1.Controls.Add(Me.cboBank)
            Me.GroupBox1.Controls.Add(Me.txtNumber)
            Me.GroupBox1.Controls.Add(Me.txtOwner)
            Me.GroupBox1.Controls.Add(Me.lblCardType)
            Me.GroupBox1.Controls.Add(Me.lblNumber)
            Me.GroupBox1.Controls.Add(Me.lblIssuerBank)
            Me.GroupBox1.Controls.Add(Me.lblCardClass)
            Me.GroupBox1.Controls.Add(Me.lblOwner)
            Me.GroupBox1.Controls.Add(Me.lblCustomer)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 4)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Size = New System.Drawing.Size(2277, 1057)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'chkInactivo
            '
            Me.chkInactivo.AutoSize = True
            Me.chkInactivo.Location = New System.Drawing.Point(513, 237)
            Me.chkInactivo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkInactivo.Name = "chkInactivo"
            Me.chkInactivo.Size = New System.Drawing.Size(78, 21)
            Me.chkInactivo.TabIndex = 10
            Me.chkInactivo.Text = "Inactivo"
            Me.chkInactivo.UseVisualStyleBackColor = True
            '
            'cmdSearchCustomer
            '
            Me.cmdSearchCustomer.Location = New System.Drawing.Point(600, 39)
            Me.cmdSearchCustomer.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdSearchCustomer.Name = "cmdSearchCustomer"
            Me.cmdSearchCustomer.Size = New System.Drawing.Size(40, 26)
            Me.cmdSearchCustomer.TabIndex = 1
            Me.cmdSearchCustomer.Text = "..."
            Me.cmdSearchCustomer.Visible = False
            '
            'txtCustomer
            '
            Me.txtCustomer.Enabled = False
            Me.txtCustomer.Location = New System.Drawing.Point(304, 39)
            Me.txtCustomer.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(287, 23)
            Me.txtCustomer.TabIndex = 0
            '
            'cboCardClass
            '
            Me.cboCardClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCardClass.Location = New System.Drawing.Point(304, 191)
            Me.cboCardClass.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboCardClass.Name = "cboCardClass"
            Me.cboCardClass.Size = New System.Drawing.Size(287, 25)
            Me.cboCardClass.TabIndex = 6
            '
            'cboCardType
            '
            Me.cboCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCardType.Location = New System.Drawing.Point(304, 175)
            Me.cboCardType.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboCardType.Name = "cboCardType"
            Me.cboCardType.Size = New System.Drawing.Size(287, 25)
            Me.cboCardType.TabIndex = 5
            Me.cboCardType.Visible = False
            '
            'cboBank
            '
            Me.cboBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboBank.Location = New System.Drawing.Point(304, 106)
            Me.cboBank.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboBank.Name = "cboBank"
            Me.cboBank.Size = New System.Drawing.Size(287, 25)
            Me.cboBank.TabIndex = 3
            '
            'txtNumber
            '
            Me.txtNumber.Location = New System.Drawing.Point(304, 141)
            Me.txtNumber.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtNumber.MaxLength = 4
            Me.txtNumber.Name = "txtNumber"
            Me.txtNumber.Size = New System.Drawing.Size(287, 23)
            Me.txtNumber.TabIndex = 4
            '
            'txtOwner
            '
            Me.txtOwner.Location = New System.Drawing.Point(304, 72)
            Me.txtOwner.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtOwner.MaxLength = 50
            Me.txtOwner.Name = "txtOwner"
            Me.txtOwner.Size = New System.Drawing.Size(287, 23)
            Me.txtOwner.TabIndex = 2
            '
            'lblCardType
            '
            Me.lblCardType.AutoSize = True
            Me.lblCardType.Location = New System.Drawing.Point(36, 174)
            Me.lblCardType.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblCardType.Name = "lblCardType"
            Me.lblCardType.Size = New System.Drawing.Size(109, 17)
            Me.lblCardType.TabIndex = 7
            Me.lblCardType.Text = "Tipo de Tarjeta:"
            Me.lblCardType.Visible = False
            '
            'lblNumber
            '
            Me.lblNumber.AutoSize = True
            Me.lblNumber.Location = New System.Drawing.Point(36, 140)
            Me.lblNumber.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblNumber.Name = "lblNumber"
            Me.lblNumber.Size = New System.Drawing.Size(193, 17)
            Me.lblNumber.TabIndex = 6
            Me.lblNumber.Text = "4 últimos digitos de la Tarjeta"
            '
            'lblIssuerBank
            '
            Me.lblIssuerBank.AutoSize = True
            Me.lblIssuerBank.Location = New System.Drawing.Point(36, 105)
            Me.lblIssuerBank.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblIssuerBank.Name = "lblIssuerBank"
            Me.lblIssuerBank.Size = New System.Drawing.Size(60, 17)
            Me.lblIssuerBank.TabIndex = 4
            Me.lblIssuerBank.Text = "Entidad:"
            '
            'lblCardClass
            '
            Me.lblCardClass.AutoSize = True
            Me.lblCardClass.Location = New System.Drawing.Point(36, 190)
            Me.lblCardClass.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblCardClass.Name = "lblCardClass"
            Me.lblCardClass.Size = New System.Drawing.Size(47, 17)
            Me.lblCardClass.TabIndex = 2
            Me.lblCardClass.Text = "Clase:"
            '
            'lblOwner
            '
            Me.lblOwner.AutoSize = True
            Me.lblOwner.Location = New System.Drawing.Point(36, 71)
            Me.lblOwner.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblOwner.Name = "lblOwner"
            Me.lblOwner.Size = New System.Drawing.Size(118, 17)
            Me.lblOwner.TabIndex = 1
            Me.lblOwner.Text = "Tarjeta Habiente:"
            '
            'lblCustomer
            '
            Me.lblCustomer.AutoSize = True
            Me.lblCustomer.Location = New System.Drawing.Point(36, 39)
            Me.lblCustomer.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(55, 17)
            Me.lblCustomer.TabIndex = 0
            Me.lblCustomer.Text = "Cliente:"
            '
            'frmAgencyCards
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.tabCustomerCards)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmAgencyCards"
            Me.Size = New System.Drawing.Size(2521, 1302)
            Me.Controls.SetChildIndex(Me.tabCustomerCards, 0)
            Me.tabCustomerCards.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            CType(Me.grdListCustomerCards, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetail.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub
#End Region
#Region "Variables"
        Private mintItemNumber As Integer
        Private mintRowCount As Integer
        Private mintCustomerID As Integer
        Private mstrCustomerName As String

        Dim strNumeroTCant As String
#End Region
#Region "Propiedades"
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
#End Region
#Region "Methods"

        Private Sub frmCustomerCards_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

            Me.Tittle = "Tarjetas Crédito Agencia"

            ''   AQUI COLOCAR EL CUSTOMER DE LA AGENCIA, CREAR SCRIPT Y VALIDAR QUE EXISTA O CREARLO
            Dim objCCA As New Customer.clsCustomer

            Try
                objCCA.UdlFileName = gstrBackOfficeUDLName
                objCCA.LoadCustomerAgency()

                CustomerId = objCCA.SalesManID
                CustomerName = objCCA.SalesManName

            Catch ex As Exception
                CustomerId = 0
            Finally
                objCCA = Nothing
            End Try

            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False

            Call ListGrilla()
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListCustomerCards)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListCustomerCards)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListCustomerCards, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListCustomerCards, mintRowCount)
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

                    Me.tabCustomerCards.SelectedTab = Me.tabDetail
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
                    Me.tabCustomerCards.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Function ListGrilla(Optional ByVal strName As String = "")
            Dim objCustomerCards As New Customer.clsCards
            Dim dsCustomerCards As New DataSet

            Try
                objCustomerCards.UdlFileName = gstrBackOfficeUDLName
                objCustomerCards.CustomerID = CustomerId

                dsCustomerCards = objCustomerCards.List

                mintRowCount = dsCustomerCards.Tables(0).Rows.Count - 1

                Me.grdListCustomerCards.DataSource = dsCustomerCards.Tables(0)
                Me.grdListCustomerCards.TableStyles(0).MappingName = dsCustomerCards.Tables(0).TableName
                Me.grdListCustomerCards.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListCustomerCards.TableStyles(0).GridColumnStyles(1).MappingName = "Number"
                Me.grdListCustomerCards.TableStyles(0).GridColumnStyles(2).MappingName = "OwnerName"
                Me.grdListCustomerCards.TableStyles(0).GridColumnStyles(3).MappingName = "FirstName"
                Me.grdListCustomerCards.TableStyles(0).GridColumnStyles(4).MappingName = "LastName"
                Me.grdListCustomerCards.TableStyles(0).GridColumnStyles(5).MappingName = "Inactivo"

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCustomerCards = Nothing
            End Try
        End Function

        Private Function ListBasicTable(ByVal strTableName As String) As DataSet
            Dim objBasicTables As New BasicTables.clsBasicTable
            Dim dsThirdParty As New DataSet

            Try
                objBasicTables.UdlFileName = "BackOffice.udl"
                objBasicTables.TableName = strTableName
                objBasicTables.Name = ""

                dsThirdParty = objBasicTables.List

                Return dsThirdParty
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBasicTables = Nothing
            End Try
        End Function

        Public Sub mLoadComboBoxWithBasicTables(ByVal strTableName As String, ByRef objComboBox As ComboBox)
            objComboBox.DataSource = Nothing
            objComboBox.Items.Clear()
            objComboBox.DataSource = ListBasicTable(strTableName).Tables(0)
            objComboBox.DisplayMember = "Name"
            objComboBox.ValueMember = "ID"
        End Sub

        Private Sub NewItem()
            Me.tabDetail.Enabled = True
            Me.tabCustomerCards.SelectedTab = Me.tabDetail

            Call mLoadComboBoxWithBasicTables("Banks", Me.cboBank)
            Call mLoadComboBoxWithBasicTables("PaymentCardClasses", Me.cboCardClass)
            Call mLoadComboBoxWithBasicTables("PaymentCardType", Me.cboCardType)

            mintItemNumber = 0
            Me.cboBank.SelectedIndex = 0
            Me.cboCardClass.SelectedIndex = 0
            Me.cboCardType.SelectedIndex = 0
            'If Me.CustomerId = 0 Then
            Me.txtCustomer.Text = ""

            'End If

            If Len(Me.CustomerName) > 0 Then
                Me.cmdSearchCustomer.Enabled = False
                Me.txtCustomer.Text = Me.CustomerName
            Else
                Me.cmdSearchCustomer.Enabled = True
            End If

            Me.txtNumber.Text = ""
            Me.txtOwner.Text = ""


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
            Dim objCustomerCard As New Customer.clsCards

            Try
                Call mLoadComboBoxWithBasicTables("Banks", Me.cboBank)
                Call mLoadComboBoxWithBasicTables("PaymentCardClasses", Me.cboCardClass)
                Call mLoadComboBoxWithBasicTables("PaymentCardType", Me.cboCardType)

                mintItemNumber = grdListCustomerCards.Item(grdListCustomerCards.CurrentCell.RowNumber, 0)

                With objCustomerCard
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintItemNumber
                    .Load()

                    Me.txtNumber.Text = CType(.Number, String)
                    strNumeroTCant = Me.txtNumber.Text

                    Me.txtOwner.Text = .OwnerName

                    mintCustomerID = .CustomerID
                    Me.txtCustomer.Text = .CustomerName
                    Me.cboCardType.SelectedValue = .CardTypeID
                    Me.cboCardClass.SelectedValue = .CardClassID
                    Me.cboBank.SelectedValue = .IssuerBankID
                    Me.chkInactivo.Checked = .Inactivo
                End With

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)

            Finally
                objCustomerCard = Nothing
            End Try
        End Sub

        Private Sub SaveItem()


            Dim objCustomerCards As New Customer.clsCards

            If mValidate() = True Then
                Try
                    objCustomerCards.UdlFileName = gstrBackOfficeUDLName
                    objCustomerCards.ID = mintItemNumber
                    objCustomerCards.CustomerID = mintCustomerID
                    objCustomerCards.OwnerName = Me.txtOwner.Text
                    objCustomerCards.IssuerBankID = Me.cboBank.SelectedValue
                    objCustomerCards.Number = Me.txtNumber.Text
                    objCustomerCards.CardTypeID = Me.cboCardType.SelectedValue
                    objCustomerCards.CardClassID = Me.cboCardClass.SelectedValue
                    objCustomerCards.Inactivo = Me.chkInactivo.Checked

                    If Me.chkInactivo.Checked Then
                        Dim result As DialogResult = MessageBox.Show("Seguro desea inactivar la tarjeta ?", "Tarjetas Cliente", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                        If result = Windows.Forms.DialogResult.Cancel Then
                            objCustomerCards.Inactivo = False
                        End If
                    End If

                    objCustomerCards.Save(gstrUsuario)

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
                    Me.tabCustomerCards.SelectedTab = Me.tabList

                Catch ex As Exception
                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objCustomerCards = Nothing
                End Try
            End If
        End Sub

        Private Sub cmdSearchCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchCustomer.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.ThirdPartyTypeID = 1
            objFormSerachCustomer.LastName = True

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                mintCustomerID = objFormSerachCustomer.CustomerID
                Me.txtCustomer.Text = objFormSerachCustomer.ThirdPartyName
                Me.txtOwner.Text = objFormSerachCustomer.ThirdPartyName
            Else
                mintCustomerID = 0
                Me.txtCustomer.Text = ""
                Me.txtOwner.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub Search()

        End Sub

        Private Sub DeleteItem()

        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If mintCustomerID = 0 Then
                MessageBox.Show("Falta Selecionar el Cliente", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtNumber.Text) = 0 Then
                MessageBox.Show("Falta el número de la tarjeta", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If (mintItemNumber <> 0) And (strNumeroTCant <> Me.txtNumber.Text) Then
                MessageBox.Show("No es posible modificar el número de la tarjeta", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.txtNumber.Text = strNumeroTCant
                mValidate = False
                Exit Function
            End If

            Dim strValidaExist As String = ValidateExistCard()

            If Not String.IsNullOrEmpty(strValidaExist) Then
                MessageBox.Show(strValidaExist, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.txtNumber.Text = strNumeroTCant
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtNumber.Text) > 0 And mintItemNumber = 0 Then
                Dim objCustomerCards As New Customer.clsCards
                Dim dsCustomerCards As New DataSet
                Dim intIndex As Integer

                Try
                    objCustomerCards.UdlFileName = gstrBackOfficeUDLName
                    objCustomerCards.CustomerID = mintCustomerID

                    dsCustomerCards = objCustomerCards.List
                    objCustomerCards = Nothing

                    For intIndex = 0 To dsCustomerCards.Tables(0).Rows.Count - 1
                        If (dsCustomerCards.Tables(0).Rows(intIndex).Item("Number") = Me.txtNumber.Text) And (dsCustomerCards.Tables(0).Rows(intIndex).Item("CardClassID") = Convert.ToInt32(cboCardClass.SelectedValue.ToString())) Then
                            MessageBox.Show("Tarjeta ya creada", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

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

        'Private Sub frmCustomerCards_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmCustomerCards_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub tabCustomerCards_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabCustomerCards.SelectedIndexChanged
            If Me.tabCustomerCards.SelectedTab Is Me.tabDetail Then
                If Me.grdListCustomerCards.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Function ValidateExistCard() As String
            Try
                Dim objCustomerCards As New Customer.clsCards
                objCustomerCards.UdlFileName = gstrBackOfficeUDLName
                objCustomerCards.ID = mintItemNumber
                objCustomerCards.CustomerID = mintCustomerID
                objCustomerCards.OwnerName = Me.txtOwner.Text
                objCustomerCards.IssuerBankID = Me.cboBank.SelectedValue
                objCustomerCards.Number = Me.txtNumber.Text
                objCustomerCards.CardTypeID = Me.cboCardType.SelectedValue
                objCustomerCards.CardClassID = Me.cboCardClass.SelectedValue

                Dim dsResulCard = objCustomerCards.ExistPaymentCard()

                If dsResulCard.Tables.Count > 0 Then
                    If dsResulCard.Tables(0).Rows.Count > 0 AndAlso dsResulCard.Tables(0).Rows(0)("ID").ToString() <> mintItemNumber.ToString() Then
                        Return "Ya existe una tarjeta con la información ingresada"
                    End If
                End If

            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try
        End Function

#End Region

    End Class

End Namespace
