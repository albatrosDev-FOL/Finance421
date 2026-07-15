Imports System.Data.Sql
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.Text.RegularExpressions

Namespace Administration
    Public Class frmConsecutiveOfDocuments
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase


        Private mintRowCount As Integer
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
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblAccountingDocument As IntegraMenuUserC.uscLabel
        Friend WithEvents txtConsecutive As System.Windows.Forms.TextBox
        Friend WithEvents lblConsecutive As IntegraMenuUserC.uscLabel
        Friend WithEvents cboListAccountingDocuments As System.Windows.Forms.ComboBox
        Friend WithEvents tabAccountingDocuments As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents grdListConsecutiveOfDocuments As System.Windows.Forms.DataGrid
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents grpDetails As System.Windows.Forms.GroupBox
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents txtPrefix As System.Windows.Forms.TextBox
        Friend WithEvents lblPrefix As IntegraMenuUserC.uscLabel
        Friend WithEvents chkManual As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmConsecutiveOfDocuments))
        Me.tabAccountingDocuments = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdListConsecutiveOfDocuments = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.grpDetails = New System.Windows.Forms.GroupBox()
        Me.chkManual = New System.Windows.Forms.CheckBox()
        Me.cboListAccountingDocuments = New System.Windows.Forms.ComboBox()
        Me.txtPrefix = New System.Windows.Forms.TextBox()
        Me.lblPrefix = New IntegraMenuUserC.uscLabel()
        Me.lblAccountingDocument = New IntegraMenuUserC.uscLabel()
        Me.txtConsecutive = New System.Windows.Forms.TextBox()
        Me.lblConsecutive = New IntegraMenuUserC.uscLabel()
        Me.tabAccountingDocuments.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListConsecutiveOfDocuments,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.grpDetails.SuspendLayout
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
        'tabAccountingDocuments
        '
        Me.tabAccountingDocuments.Controls.Add(Me.tabList)
        Me.tabAccountingDocuments.Controls.Add(Me.tabDetail)
        Me.tabAccountingDocuments.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabAccountingDocuments.Location = New System.Drawing.Point(0, 59)
        Me.tabAccountingDocuments.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabAccountingDocuments.Multiline = true
        Me.tabAccountingDocuments.Name = "tabAccountingDocuments"
        Me.tabAccountingDocuments.SelectedIndex = 0
        Me.tabAccountingDocuments.Size = New System.Drawing.Size(3073, 1464)
        Me.tabAccountingDocuments.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdListConsecutiveOfDocuments)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(3057, 1416)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdListConsecutiveOfDocuments
        '
        Me.grdListConsecutiveOfDocuments.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListConsecutiveOfDocuments.DataMember = ""
        Me.grdListConsecutiveOfDocuments.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListConsecutiveOfDocuments.Location = New System.Drawing.Point(6, 6)
        Me.grdListConsecutiveOfDocuments.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grdListConsecutiveOfDocuments.Name = "grdListConsecutiveOfDocuments"
        Me.grdListConsecutiveOfDocuments.ReadOnly = true
        Me.grdListConsecutiveOfDocuments.Size = New System.Drawing.Size(3042, 1396)
        Me.grdListConsecutiveOfDocuments.TabIndex = 0
        Me.grdListConsecutiveOfDocuments.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListConsecutiveOfDocuments
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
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
        Me.DataGridTextBoxColumn2.HeaderText = "Documento"
        Me.DataGridTextBoxColumn2.Width = 200
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Prefijo"
        Me.DataGridTextBoxColumn3.Width = 75
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Consecutivo"
        Me.DataGridTextBoxColumn4.Width = 75
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.grpDetails)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(3057, 1416)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'grpDetails
        '
        Me.grpDetails.Controls.Add(Me.chkManual)
        Me.grpDetails.Controls.Add(Me.cboListAccountingDocuments)
        Me.grpDetails.Controls.Add(Me.txtPrefix)
        Me.grpDetails.Controls.Add(Me.lblPrefix)
        Me.grpDetails.Controls.Add(Me.lblAccountingDocument)
        Me.grpDetails.Controls.Add(Me.txtConsecutive)
        Me.grpDetails.Controls.Add(Me.lblConsecutive)
        Me.grpDetails.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpDetails.Location = New System.Drawing.Point(0, 0)
        Me.grpDetails.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grpDetails.Name = "grpDetails"
        Me.grpDetails.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grpDetails.Size = New System.Drawing.Size(3057, 1416)
        Me.grpDetails.TabIndex = 0
        Me.grpDetails.TabStop = false
        '
        'chkManual
        '
        Me.chkManual.Location = New System.Drawing.Point(190, 213)
        Me.chkManual.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.chkManual.Name = "chkManual"
        Me.chkManual.Size = New System.Drawing.Size(330, 44)
        Me.chkManual.TabIndex = 3
        Me.chkManual.Text = "Consecutivo manual"
        '
        'cboListAccountingDocuments
        '
        Me.cboListAccountingDocuments.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListAccountingDocuments.Location = New System.Drawing.Point(190, 54)
        Me.cboListAccountingDocuments.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboListAccountingDocuments.Name = "cboListAccountingDocuments"
        Me.cboListAccountingDocuments.Size = New System.Drawing.Size(532, 34)
        Me.cboListAccountingDocuments.TabIndex = 0
        '
        'txtPrefix
        '
        Me.txtPrefix.Location = New System.Drawing.Point(190, 109)
        Me.txtPrefix.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtPrefix.MaxLength = 5
        Me.txtPrefix.Name = "txtPrefix"
        Me.txtPrefix.Size = New System.Drawing.Size(168, 32)
        Me.txtPrefix.TabIndex = 1
        '
        'lblPrefix
        '
        Me.lblPrefix.AutoSize = true
        Me.lblPrefix.Location = New System.Drawing.Point(46, 115)
        Me.lblPrefix.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblPrefix.Name = "lblPrefix"
        Me.lblPrefix.Size = New System.Drawing.Size(74, 26)
        Me.lblPrefix.TabIndex = 4
        Me.lblPrefix.Text = "Prefijo"
        '
        'lblAccountingDocument
        '
        Me.lblAccountingDocument.AutoSize = true
        Me.lblAccountingDocument.Location = New System.Drawing.Point(46, 57)
        Me.lblAccountingDocument.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblAccountingDocument.Name = "lblAccountingDocument"
        Me.lblAccountingDocument.Size = New System.Drawing.Size(124, 26)
        Me.lblAccountingDocument.TabIndex = 2
        Me.lblAccountingDocument.Text = "Documento"
        '
        'txtConsecutive
        '
        Me.txtConsecutive.Location = New System.Drawing.Point(190, 161)
        Me.txtConsecutive.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtConsecutive.Name = "txtConsecutive"
        Me.txtConsecutive.Size = New System.Drawing.Size(342, 32)
        Me.txtConsecutive.TabIndex = 2
        '
        'lblConsecutive
        '
        Me.lblConsecutive.AutoSize = true
        Me.lblConsecutive.Location = New System.Drawing.Point(46, 167)
        Me.lblConsecutive.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblConsecutive.Name = "lblConsecutive"
        Me.lblConsecutive.Size = New System.Drawing.Size(132, 26)
        Me.lblConsecutive.TabIndex = 0
        Me.lblConsecutive.Text = "Consecutivo"
        '
        'frmConsecutiveOfDocuments
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabAccountingDocuments)
        Me.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Name = "frmConsecutiveOfDocuments"
        Me.Size = New System.Drawing.Size(3073, 1523)
        Me.Controls.SetChildIndex(Me.tabAccountingDocuments, 0)
        Me.tabAccountingDocuments.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListConsecutiveOfDocuments,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.grpDetails.ResumeLayout(false)
        Me.grpDetails.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmConsecutiveOfDocuments_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)



            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False

            Call ListGrilla()
        End Sub

        Function ListGrilla()
            Dim objConsecutiveOfDocuments As New AccountingDocuments.clsConsecutiveOfDocuments
            Dim dsConsecutiveOfDocuments As New DataSet

            Try
                With objConsecutiveOfDocuments
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyBranchID = gintTravelAgencyBranchID

                    dsConsecutiveOfDocuments = .List
                End With

                mintRowCount = dsConsecutiveOfDocuments.Tables(0).Rows.Count - 1

                Me.grdListConsecutiveOfDocuments.DataSource = dsConsecutiveOfDocuments.Tables(0)
                Me.grdListConsecutiveOfDocuments.TableStyles(0).MappingName = dsConsecutiveOfDocuments.Tables(0).TableName
                Me.grdListConsecutiveOfDocuments.TableStyles(0).GridColumnStyles(0).MappingName = "AccountingDocumentID"
                Me.grdListConsecutiveOfDocuments.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentName"
                Me.grdListConsecutiveOfDocuments.TableStyles(0).GridColumnStyles(2).MappingName = "Prefix"
                Me.grdListConsecutiveOfDocuments.TableStyles(0).GridColumnStyles(3).MappingName = "DocumentNumber"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objConsecutiveOfDocuments = Nothing
            End Try
        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListConsecutiveOfDocuments)
                   ' Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListConsecutiveOfDocuments)
                    'Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListConsecutiveOfDocuments, mintRowCount)
                    'Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListConsecutiveOfDocuments, mintRowCount)
                    'Call EditItem()
                Case 4 'Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    If EditItem() Then
                        Call gTlbDeActivateNavigation()

                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                        Call gTlbSaveToolBarState(Me.Name)

                        Me.tabDetail.Enabled = True

                        Me.tabAccountingDocuments.SelectedTab = Me.tabDetail
                    End If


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

                    Me.tabAccountingDocuments.SelectedTab = Me.tabList
                Case 9 ' Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()
            Call mListAccountingDocuments()

            Me.tabDetail.Enabled = True
            Me.tabAccountingDocuments.SelectedTab = Me.tabDetail

            Me.txtConsecutive.Text = 0
            Me.txtPrefix.Text = ""
            Me.cboListAccountingDocuments.SelectedIndex = 0

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub
        Private Function ExistsFiscalCreditNote(byval intNoteType As integer) As Boolean
            Dim blnresult As Boolean = True

            Dim objConsecutiveOfDocument As New AccountingDocuments.clsConsecutiveOfDocuments
            objConsecutiveOfDocument.UdlFileName = gstrBackOfficeUDLName
            
            Dim dsdatos As DataSet
           


            dsdatos = objConsecutiveOfDocument.LoadElectronicDebitCredit(gintTravelAgencyBranchID,intNoteType)
            If Not IsNothing(dsdatos) Then

                If dsdatos.Tables.Count > 0 Then

                    If dsdatos.Tables(0).Rows.Count > 0 Then

                        If CInt(dsdatos.Tables(0).Rows(0)(0)) = 0 Then
                            blnresult = False
                        End If
                    End If
                End If

            End If
            Return blnresult
        End Function
        Private Function ExistsSupportDoc() As Boolean
            Dim blnresult As Boolean = True

            Dim objConsecutiveOfDocument As New AccountingDocuments.clsConsecutiveOfDocuments
            objConsecutiveOfDocument.UdlFileName = gstrBackOfficeUDLName
            
            Dim dsdatos As DataSet
           


            dsdatos = objConsecutiveOfDocument.LoadElectronicSupportDoc(gintTravelAgencyBranchID)
            If Not IsNothing(dsdatos) Then

                If dsdatos.Tables.Count > 0 Then

                    If dsdatos.Tables(0).Rows.Count > 0 Then

                        If CInt(dsdatos.Tables(0).Rows(0)(0)) = 0 Then
                            blnresult = False
                        End If
                    End If
                End If

            End If
            Return blnresult
        End Function
                Private Function EditItem() As Boolean
            Dim objConsecutiveOfDocument As New AccountingDocuments.clsConsecutiveOfDocuments
            Dim blnResult As Boolean
            Try
                Call mListAccountingDocuments()

                With objConsecutiveOfDocument





                    .UdlFileName = gstrBackOfficeUDLName
                    .AccountingDocumentID = Me.grdListConsecutiveOfDocuments.Item(Me.grdListConsecutiveOfDocuments.CurrentCell.RowNumber, 0)


                    .TravelAgencyBranchID = gintTravelAgencyBranchID

                    .Load()

                    Me.cboListAccountingDocuments.SelectedValue = .AccountingDocumentID
                    Me.txtPrefix.Text = .Prefix
                    Me.txtConsecutive.Text = CType(.DocumentNumber, String)

                    If .Manual = True Then
                        Me.chkManual.Checked = True
                    Else
                        Me.chkManual.Checked = False
                    End If

                    Select Case .AccountingDocumentID
                        Case 80
                            If Not ExistsFiscalCreditNote(3) Then
                                Return False
                            End If
    Case 81
                            If Not ExistsFiscalCreditNote(2) Then
                                Return False
                            End If

                        Case 83
                            If Not ExistsSupportDoc() Then
                                Return False
                            End If
                    End Select
                    Select Case .AccountingDocumentID
                        Case 1
                            Me.txtPrefix.Visible = True
                            Me.lblPrefix.Visible = True
                        Case 80
                            Me.txtPrefix.Visible = True
                            Me.lblPrefix.Visible = True
                        Case 81
                            Me.txtPrefix.Visible = True
                            Me.lblPrefix.Visible = True
                        Case 82
                            Me.txtPrefix.Visible = True
                            Me.lblPrefix.Visible = True
                        Case 83
                            Me.txtPrefix.Visible = True
                            Me.lblPrefix.Visible = True
                                 Me.chkManual.Enabled = False
                        Case Else
                            Me.txtPrefix.Visible = False
                            Me.lblPrefix.Visible = False
                    End Select

                    blnResult = True

                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
                blnResult = False
            Finally
                objConsecutiveOfDocument = Nothing
            End Try
            Return blnResult
        End Function

        Private Sub SaveItem()
            Dim objConsecutiveOfDocument As New AccountingDocuments.clsConsecutiveOfDocuments
            Dim Result As Windows.Forms.DialogResult

            Try
                If ValidateConsecutiveNumber() = True Then
                    With objConsecutiveOfDocument
                        .UdlFileName = gstrBackOfficeUDLName
                        .AccountingDocumentID = Me.cboListAccountingDocuments.SelectedValue
                        .DocumentNumber = CType(Me.txtConsecutive.Text, Integer)
                        If Me.txtPrefix.Visible = True Then
                            .Prefix = Me.txtPrefix.Text
                        Else
                            .Prefix = " "
                        End If

                        .TravelAgencyBranchID = gintTravelAgencyBranchID

                        .Manual = Me.chkManual.Checked

                        If objConsecutiveOfDocument.ExistConsecutive = 1 Then
                            Result = MessageBox.Show("Ya existe un consecutivo para ese documento" & vbNewLine _
                                                  & "Desea Actualizarlo ?", "Consecutivos", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                            If Result = DialogResult.Yes Then

                                .Update(gstrUsuario)
                            End If
                        Else
                            .Insert(gstrUsuario)

                        End If

                    End With

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListGrilla()

                    Me.tabAccountingDocuments.SelectedTab = Me.tabList
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objConsecutiveOfDocument = Nothing
            End Try
        End Sub

        Private Sub Search()

        End Sub

        Private Sub DeleteItem()

        End Sub

        Public Function ValidateConsecutiveNumber() As Boolean
            If Len(Me.txtConsecutive.Text) = 0 Then
                MessageBox.Show("Falta Digitar el consecutivo", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
                Exit Function
            End If

            If IsNumeric(Me.txtConsecutive.Text) = False Then
                MessageBox.Show("El consecutivo debe ser un valor numérico", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
                Exit Function
            End If

            Dim lngConsecutivo As Long
            lngConsecutivo = CLng(Me.txtConsecutive.Text)
            If lngConsecutivo > 2147483647 Then
                MessageBox.Show("El máximo valor para el campo consecutivo es de 2147483647", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
                Exit Function
            End If


            'Validación de prefijo Obligatorio para DocumentoID 80(Notas Credito Fiscales)
            'orojas
            'Sprint 4 FE
            '23/05/2018
            'Start
            Dim AccountingDocumentID As Integer = Convert.ToInt32(Me.cboListAccountingDocuments.SelectedValue)
            If AccountingDocumentID = 80 Then
                If String.IsNullOrEmpty(Me.txtPrefix.Text) Then
                    MessageBox.Show("El prefijo es obligatorio para los documentos tipos Nota Crédito Fiscal", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return False
                    Exit Function
                End If
            End If
              If AccountingDocumentID = 81 Then
                If String.IsNullOrEmpty(Me.txtPrefix.Text) Then
                    MessageBox.Show("El prefijo es obligatorio para los documentos tipos Nota Débito Fiscal", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return False
                    Exit Function
                End If
            End If
            'End



            Return True

        End Function

        Private Sub mListAccountingDocuments()
            Dim objAccountingDocuments As New AccountingDocuments.AccountingDocuments
            Dim dsAccountingDocuments As DataSet

            Try
                With objAccountingDocuments
                    .UdlFileName = gstrBackOfficeUDLName
                    .TransactionID = 0
                    .TravelAgencyBranchID = gintTravelAgencyBranchID

                    dsAccountingDocuments = .List1
                End With

                Me.cboListAccountingDocuments.DataSource = Nothing
                Me.cboListAccountingDocuments.Items.Clear()

                RemoveHandler cboListAccountingDocuments.SelectedIndexChanged, AddressOf cboListAccountingDocuments_SelectedIndexChanged

                Me.cboListAccountingDocuments.DataSource = dsAccountingDocuments.Tables(0)
                Me.cboListAccountingDocuments.DisplayMember = "Name"
                Me.cboListAccountingDocuments.ValueMember = "ID"

                AddHandler cboListAccountingDocuments.SelectedIndexChanged, AddressOf cboListAccountingDocuments_SelectedIndexChanged

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objAccountingDocuments = Nothing
                dsAccountingDocuments = Nothing
            End Try
        End Sub

        Private Sub txtConsecutive_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtConsecutive.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        'Private Sub frmConsecutiveOfDocuments_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmConsecutiveOfDocuments_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub tabAccountingDocuments_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabAccountingDocuments.SelectedIndexChanged
            If Me.tabAccountingDocuments.SelectedTab Is Me.tabDetail Then
                If Me.grdListConsecutiveOfDocuments.DataSource.Rows.Count > 0 Then
                    If Not EditItem() Then
                        Return
                    End If
                End If
            End If
        End Sub

        Private Sub cboListAccountingDocuments_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboListAccountingDocuments.SelectedIndexChanged
            'Validación de prefijo Obligatorio para DocumentoID 80(Notas Credito Fiscales)
            'orojas
            'Sprint 4 FE
            '23/05/2018
            'Start 
            Dim intDocID As Integer = Convert.ToInt32(Me.cboListAccountingDocuments.SelectedValue)

            Select Case intDocID
                Case 1
                    Me.txtPrefix.Visible = True
                    Me.lblPrefix.Visible = True
                    Me.chkManual.Enabled = True
                Case 80
                    Me.txtPrefix.Visible = True
                    Me.lblPrefix.Visible = True
                    Me.chkManual.CheckState = CheckState.Unchecked
                    Me.chkManual.Enabled = False
                    Case 81
                    Me.txtPrefix.Visible = True
                    Me.lblPrefix.Visible = True
                    Me.chkManual.CheckState = CheckState.Unchecked
                    Me.chkManual.Enabled = False
                    Case 82
                    Me.txtPrefix.Visible = True
                    Me.lblPrefix.Visible = True
                    Me.chkManual.Enabled = True
                      Case 83
                    Me.txtPrefix.Visible = True
                    Me.lblPrefix.Visible = True
                    Me.chkManual.Enabled = False
                Case Else
                    Me.txtPrefix.Visible = False
                    Me.lblPrefix.Visible = False
                    Me.chkManual.Enabled = True
                    Me.chkManual.CheckState = CheckState.Unchecked
            End Select


        End Sub

        Private Sub txtPrefix_TextChanged(sender As Object, e As EventArgs) Handles txtPrefix.TextChanged
            Dim prefix As String = ""
            Dim exprOnlyAlphanumeric As String = "[^a-zA-Z0-9]"
            prefix = Trim((txtPrefix.Text))
            If (Regex.IsMatch(prefix, exprOnlyAlphanumeric)) Then
                prefix = prefix.Remove(prefix.Length - 1)

            End If
            txtPrefix.Text = prefix
        End Sub
    End Class
End Namespace

