Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmAccountCharacteristics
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
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents lblAddress As IntegraMenuUserC.uscLabel
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAccountCharacteristics))
        Me.tabListDetail = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdList = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblAddress = New IntegraMenuUserC.uscLabel()
        Me.tabListDetail.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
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
        'tabListDetail
        '
        Me.tabListDetail.Controls.Add(Me.tabList)
        Me.tabListDetail.Controls.Add(Me.tabDetail)
        Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
        Me.tabListDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabListDetail.Name = "tabListDetail"
        Me.tabListDetail.SelectedIndex = 0
        Me.tabListDetail.Size = New System.Drawing.Size(4097, 1933)
        Me.tabListDetail.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdList)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(4081, 1885)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdList
        '
        Me.grdList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdList.DataMember = ""
        Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdList.Location = New System.Drawing.Point(7, 6)
        Me.grdList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdList.Name = "grdList"
        Me.grdList.Size = New System.Drawing.Size(4067, 1869)
        Me.grdList.TabIndex = 0
        Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdList
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn3})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.Width = 0
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.Width = 450
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(4081, 1885)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.txtName)
        Me.GroupBox1.Controls.Add(Me.lblAddress)
        Me.GroupBox1.Location = New System.Drawing.Point(17, 16)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(3044, 1269)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(145, 38)
        Me.txtName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtName.MaxLength = 100
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(689, 32)
        Me.txtName.TabIndex = 38
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = true
        Me.lblAddress.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblAddress.Location = New System.Drawing.Point(30, 44)
        Me.lblAddress.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(96, 26)
        Me.lblAddress.TabIndex = 36
        Me.lblAddress.Text = "Nombre:"
        Me.lblAddress.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'frmAccountCharacteristics
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabListDetail)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmAccountCharacteristics"
        Me.Size = New System.Drawing.Size(4097, 1992)
        Me.Controls.SetChildIndex(Me.tabListDetail, 0)
        Me.tabListDetail.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private mintAccountCharacteristicsID As Integer
        Private mintRowCount As Integer
        Private mblnEdit As Boolean


#Region "Event Handling"
        Private Sub frmAccountCharacteristics_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            gTlbSaveToolBarState(Me.Name)

            Call ListGrilla()
        End Sub

        Private Sub tabList_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabList.Click
            Call ListGrilla()
        End Sub

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click
            Call ListGrilla()
        End Sub

        Private Sub grdList_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdList.Click
            Call EditItem()

            txtName.Enabled = False
        End Sub

        Private Sub tabDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabDetail.Click
            mintAccountCharacteristicsID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)
        End Sub

#End Region

#Region "Methods"
        '********************SAVE ITEM***************
        Function SaveItem()

            If ExistAccountCharacteristics(Me.txtName.Text) = False Or (ExistAccountCharacteristics(Me.txtName.Text) = True And mblnEdit = True) Then
                Dim objAccountCharacteristics As New Accounts.clsAccountCharacteristics

                Try
                    objAccountCharacteristics.UdlFileName = gstrBackOfficeUDLName
                    objAccountCharacteristics.ID = mintAccountCharacteristicsID

                    With objAccountCharacteristics

                        .TravelAgencyID = gintTravelAgencyID
                        .Name = Me.txtName.Text

                        .Save(gstrUsuario)
                    End With

                    Call ListGrilla()

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.tabListDetail.SelectedTab = Me.tabList

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objAccountCharacteristics = Nothing
                End Try
            Else
                MsgBox("Ya existe esta Característica")
            End If
        End Function

        '**********************DELETE ITEM**********
        Function DeleteItem()

            Dim objAccountCharacteristics As New Accounts.clsAccountCharacteristics

            Try
                objAccountCharacteristics.UdlFileName = gstrBackOfficeUDLName
                objAccountCharacteristics.ID = mintAccountCharacteristicsID

                With objAccountCharacteristics
                    .Delete(gstrUsuario)
                End With

                Call ListGrilla()

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAccountCharacteristics = Nothing
            End Try
        End Function

        '********************LOAD ITEM***************
        Function EditItem()
            Dim objAccountCharacteristics As New Accounts.clsAccountCharacteristics
            mintAccountCharacteristicsID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)

            Try
                objAccountCharacteristics.UdlFileName = gstrBackOfficeUDLName
                objAccountCharacteristics.ID = mintAccountCharacteristicsID

                With objAccountCharacteristics
                    .Load()

                    Me.txtName.Text = .Name
                    Me.txtName.Enabled = True
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAccountCharacteristics = Nothing
            End Try
        End Function

        '********************LIST***************
        Function ListGrilla(Optional ByVal intCompanyID As Integer = 0, Optional ByVal strCode As String = "", Optional ByVal strName As String = "")
            Dim objAccountCharacteristics As New Accounts.clsAccountCharacteristics
            Dim dsAccountCharacteristics As New DataSet

            Try
                objAccountCharacteristics.UdlFileName = gstrBackOfficeUDLName
                objAccountCharacteristics.TravelAgencyID = gintTravelAgencyID
                objAccountCharacteristics.Name = strName

                dsAccountCharacteristics = objAccountCharacteristics.List

                mintRowCount = dsAccountCharacteristics.Tables(0).Rows.Count - 1

                Me.grdList.DataSource = dsAccountCharacteristics.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsAccountCharacteristics.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "Name"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAccountCharacteristics = Nothing
            End Try
        End Function

        Private Sub NewItem()
            Me.tabListDetail.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True

            mintAccountCharacteristicsID = 0

            Me.txtName.Text = ""
            Me.txtName.Enabled = True

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub Search()

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdList)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdList, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdList, mintRowCount)
                    Call EditItem()
                Case 4 ' Buscar
                    Call Search()
                Case 5 'Nuevo
                    mblnEdit = False

                    Call NewItem()
                Case 6 'Editar
                    mblnEdit = True

                    Call EditItem()

                    Call gTlbDeActivateNavigation()

                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True
                    Me.tabListDetail.SelectedTab = Me.tabDetail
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

                    Me.tabDetail.Enabled = False
                    Me.tabListDetail.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select
        End Sub
#End Region
        Private Sub frmAccountCharacteristics_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub
        Private Function ExistAccountCharacteristics(ByVal strName As String) As Boolean
            Dim objAccountCharacteristics As New Accounts.clsAccountCharacteristics

            Try
                objAccountCharacteristics.UdlFileName = gstrBackOfficeUDLName

                objAccountCharacteristics.TravelAgencyID = gintTravelAgencyID
                objAccountCharacteristics.Name = strName
                ExistAccountCharacteristics = objAccountCharacteristics.ExistAccountCharacteristic
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAccountCharacteristics = Nothing
            End Try
        End Function

    End Class

End Namespace
