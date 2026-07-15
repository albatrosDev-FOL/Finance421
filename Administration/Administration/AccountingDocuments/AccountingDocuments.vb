#Region "Creation And Modification Information"
'********************CREATION DATE: FEBRUARY 10 2004***************
'********************DEVELOPED BY:  ELKIN RODRIGUEZ M**************
'********************MODIFIED BY:  Ing. Daniel Torres *************
'********************Modified Date: 05/03/2004 ********************
#End Region
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmAccountingDocuments
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)


   
        Private mintRowCount As Integer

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
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdListBasicTable As System.Windows.Forms.DataGrid
        Friend WithEvents tabBasicTable As System.Windows.Forms.TabControl
        Friend WithEvents tabListBasicTable As System.Windows.Forms.TabPage
        Friend WithEvents tabDetailBasicTable As System.Windows.Forms.TabPage
        Friend WithEvents cboListTransaction As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCode As IntegraMenuUserC.uscLabel
        Friend WithEvents txtCode As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAccountingDocuments))
        Me.tabBasicTable = New System.Windows.Forms.TabControl()
        Me.tabListBasicTable = New System.Windows.Forms.TabPage()
        Me.grdListBasicTable = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetailBasicTable = New System.Windows.Forms.TabPage()
        Me.Básicos = New System.Windows.Forms.GroupBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cboListTransaction = New System.Windows.Forms.ComboBox()
        Me.txtCode = New System.Windows.Forms.TextBox()
        Me.lblCode = New IntegraMenuUserC.uscLabel()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblDescription = New IntegraMenuUserC.uscLabel()
        Me.tabBasicTable.SuspendLayout
        Me.tabListBasicTable.SuspendLayout
        CType(Me.grdListBasicTable,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetailBasicTable.SuspendLayout
        Me.Básicos.SuspendLayout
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
        'tabBasicTable
        '
        Me.tabBasicTable.Controls.Add(Me.tabListBasicTable)
        Me.tabBasicTable.Controls.Add(Me.tabDetailBasicTable)
        Me.tabBasicTable.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabBasicTable.Location = New System.Drawing.Point(0, 59)
        Me.tabBasicTable.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabBasicTable.Multiline = true
        Me.tabBasicTable.Name = "tabBasicTable"
        Me.tabBasicTable.SelectedIndex = 0
        Me.tabBasicTable.Size = New System.Drawing.Size(4097, 1933)
        Me.tabBasicTable.TabIndex = 0
        '
        'tabListBasicTable
        '
        Me.tabListBasicTable.Controls.Add(Me.grdListBasicTable)
        Me.tabListBasicTable.Location = New System.Drawing.Point(8, 40)
        Me.tabListBasicTable.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabListBasicTable.Name = "tabListBasicTable"
        Me.tabListBasicTable.Size = New System.Drawing.Size(4081, 1885)
        Me.tabListBasicTable.TabIndex = 0
        Me.tabListBasicTable.Text = "Lista"
        '
        'grdListBasicTable
        '
        Me.grdListBasicTable.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListBasicTable.DataMember = ""
        Me.grdListBasicTable.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListBasicTable.Location = New System.Drawing.Point(7, 16)
        Me.grdListBasicTable.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdListBasicTable.Name = "grdListBasicTable"
        Me.grdListBasicTable.ReadOnly = true
        Me.grdListBasicTable.Size = New System.Drawing.Size(4067, 1859)
        Me.grdListBasicTable.TabIndex = 0
        Me.grdListBasicTable.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        Me.grdListBasicTable.Tag = "Documentos"
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListBasicTable
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2})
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
        Me.DataGridTextBoxColumn2.HeaderText = "Nombre"
        Me.DataGridTextBoxColumn2.Width = 250
        '
        'tabDetailBasicTable
        '
        Me.tabDetailBasicTable.Controls.Add(Me.Básicos)
        Me.tabDetailBasicTable.Location = New System.Drawing.Point(8, 40)
        Me.tabDetailBasicTable.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetailBasicTable.Name = "tabDetailBasicTable"
        Me.tabDetailBasicTable.Size = New System.Drawing.Size(1923, 850)
        Me.tabDetailBasicTable.TabIndex = 1
        Me.tabDetailBasicTable.Text = "Detalle"
        '
        'Básicos
        '
        Me.Básicos.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Básicos.Controls.Add(Me.Label1)
        Me.Básicos.Controls.Add(Me.cboListTransaction)
        Me.Básicos.Controls.Add(Me.txtCode)
        Me.Básicos.Controls.Add(Me.lblCode)
        Me.Básicos.Controls.Add(Me.txtName)
        Me.Básicos.Controls.Add(Me.lblDescription)
        Me.Básicos.Location = New System.Drawing.Point(17, 16)
        Me.Básicos.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Básicos.Name = "Básicos"
        Me.Básicos.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Básicos.Size = New System.Drawing.Size(1898, 234)
        Me.Básicos.TabIndex = 0
        Me.Básicos.TabStop = false
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(35, 158)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(144, 26)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Comprobante"
        '
        'cboListTransaction
        '
        Me.cboListTransaction.Location = New System.Drawing.Point(199, 152)
        Me.cboListTransaction.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboListTransaction.Name = "cboListTransaction"
        Me.cboListTransaction.Size = New System.Drawing.Size(585, 34)
        Me.cboListTransaction.TabIndex = 2
        '
        'txtCode
        '
        Me.txtCode.Enabled = false
        Me.txtCode.Location = New System.Drawing.Point(199, 48)
        Me.txtCode.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Size = New System.Drawing.Size(73, 32)
        Me.txtCode.TabIndex = 0
        Me.txtCode.Visible = false
        '
        'lblCode
        '
        Me.lblCode.AutoSize = true
        Me.lblCode.Location = New System.Drawing.Point(35, 54)
        Me.lblCode.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCode.Name = "lblCode"
        Me.lblCode.Size = New System.Drawing.Size(81, 26)
        Me.lblCode.TabIndex = 2
        Me.lblCode.Text = "Código"
        Me.lblCode.Visible = false
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(199, 100)
        Me.txtName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(342, 32)
        Me.txtName.TabIndex = 1
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = true
        Me.lblDescription.Location = New System.Drawing.Point(35, 106)
        Me.lblDescription.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(126, 26)
        Me.lblDescription.TabIndex = 0
        Me.lblDescription.Text = "Descripcion"
        '
        'frmAccountingDocuments
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabBasicTable)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmAccountingDocuments"
        Me.Size = New System.Drawing.Size(4097, 1992)
        Me.Controls.SetChildIndex(Me.tabBasicTable, 0)
        Me.tabBasicTable.ResumeLayout(false)
        Me.tabListBasicTable.ResumeLayout(false)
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

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetailBasicTable.Enabled = False

            Call ListGrilla()
        End Sub

        Function ListGrilla()
            Dim objAccountingDocuments As New AccountingDocuments.AccountingDocuments
            Dim dsAccountingDocuments As DataSet

            Try
                objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
                objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

                dsAccountingDocuments = objAccountingDocuments.List
                mintRowCount = dsAccountingDocuments.Tables(0).Rows.Count - 1

                Me.grdListBasicTable.DataSource = dsAccountingDocuments.Tables(0)
                Me.grdListBasicTable.TableStyles(0).MappingName = dsAccountingDocuments.Tables(0).TableName
                Me.grdListBasicTable.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListBasicTable.TableStyles(0).GridColumnStyles(1).MappingName = "Name"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAccountingDocuments = Nothing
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
                    Call gTlbDeActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetailBasicTable.Enabled = True

                    Me.tabBasicTable.SelectedTab = Me.tabDetailBasicTable

                    Call EditItem()

                Case 7 'Grabar
                    Call SaveItem()

                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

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
            Call mListTransaction()

            Me.tabDetailBasicTable.Enabled = True
            Me.tabBasicTable.SelectedTab = Me.tabDetailBasicTable

            Me.txtCode.Text = 0
            Me.txtName.Text = ""
            Me.txtName.Enabled = True
            Me.cboListTransaction.SelectedIndex = 0

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub EditItem()
            Dim objAccountingDocuments As New AccountingDocuments.AccountingDocuments

            Call mListTransaction()

            Try
                objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
                objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
                objAccountingDocuments.ID = grdListBasicTable.Item(grdListBasicTable.CurrentCell.RowNumber, 0)

                With objAccountingDocuments
                    .Load()
                    Me.txtCode.Text = .ID
                    Me.txtName.Text = .Name
                    If .ID <= 6 Then
                        Me.txtName.Enabled = False
                    Else
                        Me.txtName.Enabled = True
                    End If
                    Me.cboListTransaction.SelectedValue = .TransactionID
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAccountingDocuments = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objAccountingDocuments As New AccountingDocuments.AccountingDocuments

            If mValidate() = True Then
                Try
                    objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName

                    objAccountingDocuments.ID = Me.txtCode.Text
                    objAccountingDocuments.Name = Me.txtName.Text
                    objAccountingDocuments.TransactionID = Me.cboListTransaction.SelectedValue
                    objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

                    objAccountingDocuments.Save(gstrUsuario)

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListGrilla()

                    Me.tabDetailBasicTable.Enabled = False
                    Me.tabBasicTable.SelectedTab = Me.tabListBasicTable

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objAccountingDocuments = Nothing
                End Try
            End If
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.txtName.Text) = 0 Then
                MessageBox.Show("Falta Digitar el nombre del documento", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Return False

                Exit Function
            End If

            If Me.cboListTransaction.SelectedValue = Nothing Then
                MessageBox.Show("Por favor seleccione un Comprobante de la lista", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Return False

                Exit Function
            End If

            If Me.txtCode.Text = 0 Then
                Dim objAccountingDocuments As New AccountingDocuments.AccountingDocuments

                Try
                    objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
                    objAccountingDocuments.Name = Me.txtName.Text
                    objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

                    If objAccountingDocuments.ValidateName = False Then
                        MessageBox.Show("Documento ya creado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                        Return False

                        Exit Function
                    End If
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Function

        Private Sub Search()

        End Sub

        Private Sub DeleteItem()

        End Sub

        Private Sub mListTransaction()
            Dim dsTransas As New DataSet
            Dim objTrans As New Transactions.clsTransaction

            Try
                objTrans.UdlFileName = gstrBackOfficeUDLName
                objTrans.TravelAgencyID = gintTravelAgencyID
                objTrans.Name = ""
                objTrans.Code = ""
                dsTransas = objTrans.List

                Me.cboListTransaction.DataSource = Nothing
                Me.cboListTransaction.Items.Clear()

                With Me.cboListTransaction
                    .DataSource = dsTransas.Tables(0)
                    .DisplayMember = "Name"
                    .ValueMember = "ID"
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objTrans = Nothing
                dsTransas = Nothing
            End Try
        End Sub

        Private Sub tabBasicTable_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabBasicTable.SelectedIndexChanged
            If Me.tabBasicTable.SelectedTab Is Me.tabDetailBasicTable Then
                If Me.grdListBasicTable.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub
    End Class
End Namespace

