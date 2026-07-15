Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class frmConsigment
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
        Friend WithEvents grdListConsigment As System.Windows.Forms.DataGrid
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents txtTRM As System.Windows.Forms.TextBox
        Friend WithEvents txtValueConsigment As System.Windows.Forms.TextBox
        Friend WithEvents txtObservation As System.Windows.Forms.TextBox
        Friend WithEvents txtNumberConsigment As System.Windows.Forms.TextBox
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdPrint As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dtpConsigmentDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents cboListAccounts As System.Windows.Forms.ComboBox
        Friend WithEvents btnAnullateConsigment As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmConsigment))
            Me.tabListDetail = New System.Windows.Forms.TabControl
            Me.tabList = New System.Windows.Forms.TabPage
            Me.grdListConsigment = New System.Windows.Forms.DataGrid
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.tabDetail = New System.Windows.Forms.TabPage
            Me.Label6 = New System.Windows.Forms.Label
            Me.txtNumberConsigment = New System.Windows.Forms.TextBox
            Me.txtObservation = New System.Windows.Forms.TextBox
            Me.txtValueConsigment = New System.Windows.Forms.TextBox
            Me.txtTRM = New System.Windows.Forms.TextBox
            Me.cboListAccounts = New System.Windows.Forms.ComboBox
            Me.dtpConsigmentDate = New System.Windows.Forms.DateTimePicker
            Me.Label5 = New System.Windows.Forms.Label
            Me.Label4 = New System.Windows.Forms.Label
            Me.Label3 = New System.Windows.Forms.Label
            Me.Label2 = New System.Windows.Forms.Label
            Me.Label1 = New System.Windows.Forms.Label
            Me.cmdPrint = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.btnAnullateConsigment = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.tabListDetail.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdListConsigment, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetail.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
            'tabListDetail
            '
            Me.tabListDetail.Controls.Add(Me.tabList)
            Me.tabListDetail.Controls.Add(Me.tabDetail)
            Me.tabListDetail.Location = New System.Drawing.Point(1, 53)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(550, 254)
            Me.tabListDetail.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.grdListConsigment)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(567, 228)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'grdListConsigment
            '
            Me.grdListConsigment.DataMember = ""
            Me.grdListConsigment.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListConsigment.Location = New System.Drawing.Point(3, 3)
            Me.grdListConsigment.Name = "grdListConsigment"
            Me.grdListConsigment.Size = New System.Drawing.Size(561, 222)
            Me.grdListConsigment.TabIndex = 0
            Me.grdListConsigment.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListConsigment
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Registro"
            Me.DataGridTextBoxColumn7.Width = 75
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Numero Consignación"
            Me.DataGridTextBoxColumn1.Width = 120
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn2.Width = 120
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn3.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Valor"
            Me.DataGridTextBoxColumn3.Width = 110
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Observaciones"
            Me.DataGridTextBoxColumn4.Width = 140
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Estado"
            Me.DataGridTextBoxColumn5.Width = 80
            '
            'tabDetail
            '
            Me.tabDetail.Controls.Add(Me.Label6)
            Me.tabDetail.Controls.Add(Me.txtNumberConsigment)
            Me.tabDetail.Controls.Add(Me.txtObservation)
            Me.tabDetail.Controls.Add(Me.txtValueConsigment)
            Me.tabDetail.Controls.Add(Me.txtTRM)
            Me.tabDetail.Controls.Add(Me.cboListAccounts)
            Me.tabDetail.Controls.Add(Me.dtpConsigmentDate)
            Me.tabDetail.Controls.Add(Me.Label5)
            Me.tabDetail.Controls.Add(Me.Label4)
            Me.tabDetail.Controls.Add(Me.Label3)
            Me.tabDetail.Controls.Add(Me.Label2)
            Me.tabDetail.Controls.Add(Me.Label1)
            Me.tabDetail.Location = New System.Drawing.Point(4, 22)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(542, 228)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(20, 23)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(129, 13)
            Me.Label6.TabIndex = 11
            Me.Label6.Text = "Numero de Consignación:"
            '
            'txtNumberConsigment
            '
            Me.txtNumberConsigment.Location = New System.Drawing.Point(167, 21)
            Me.txtNumberConsigment.MaxLength = 15
            Me.txtNumberConsigment.Name = "txtNumberConsigment"
            Me.txtNumberConsigment.Size = New System.Drawing.Size(200, 20)
            Me.txtNumberConsigment.TabIndex = 10
            '
            'txtObservation
            '
            Me.txtObservation.Location = New System.Drawing.Point(167, 152)
            Me.txtObservation.Multiline = True
            Me.txtObservation.Name = "txtObservation"
            Me.txtObservation.Size = New System.Drawing.Size(368, 50)
            Me.txtObservation.TabIndex = 9
            '
            'txtValueConsigment
            '
            Me.txtValueConsigment.Location = New System.Drawing.Point(167, 126)
            Me.txtValueConsigment.Name = "txtValueConsigment"
            Me.txtValueConsigment.Size = New System.Drawing.Size(200, 20)
            Me.txtValueConsigment.TabIndex = 8
            '
            'txtTRM
            '
            Me.txtTRM.Location = New System.Drawing.Point(167, 100)
            Me.txtTRM.Name = "txtTRM"
            Me.txtTRM.Size = New System.Drawing.Size(200, 20)
            Me.txtTRM.TabIndex = 7
            '
            'cboListAccounts
            '
            Me.cboListAccounts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListAccounts.DropDownWidth = 300
            Me.cboListAccounts.Location = New System.Drawing.Point(167, 73)
            Me.cboListAccounts.Name = "cboListAccounts"
            Me.cboListAccounts.Size = New System.Drawing.Size(200, 21)
            Me.cboListAccounts.TabIndex = 6
            '
            'dtpConsigmentDate
            '
            Me.dtpConsigmentDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtpConsigmentDate.Location = New System.Drawing.Point(167, 47)
            Me.dtpConsigmentDate.Name = "dtpConsigmentDate"
            Me.dtpConsigmentDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpConsigmentDate.TabIndex = 5
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(20, 103)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(87, 13)
            Me.Label5.TabIndex = 4
            Me.Label5.Text = "Tasa de Cambio:"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(20, 155)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(70, 13)
            Me.Label4.TabIndex = 3
            Me.Label4.Text = "Observación:"
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(20, 129)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(101, 13)
            Me.Label3.TabIndex = 2
            Me.Label3.Text = "Valor Consignación:"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(20, 76)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(111, 13)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Cuenta Consignación:"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(20, 50)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(107, 13)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Fecha Consignación:"
            '
            'cmdPrint
            '
            Me.cmdPrint.Image = CType(resources.GetObject("cmdPrint.Image"), System.Drawing.Image)
            Me.cmdPrint.Location = New System.Drawing.Point(504, 309)
            Me.cmdPrint.Name = "cmdPrint"
            Me.cmdPrint.Size = New System.Drawing.Size(36, 29)
            Me.cmdPrint.TabIndex = 1
            '
            'btnAnullateConsigment
            '
            Me.btnAnullateConsigment.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnAnullateConsigment.Location = New System.Drawing.Point(444, 342)
            Me.btnAnullateConsigment.Name = "btnAnullateConsigment"
            Me.btnAnullateConsigment.Size = New System.Drawing.Size(96, 23)
            Me.btnAnullateConsigment.TabIndex = 4
            Me.btnAnullateConsigment.Text = "Anular"
            '
            'frmConsigment
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(552, 371)
            Me.Controls.Add(Me.btnAnullateConsigment)
            Me.Controls.Add(Me.cmdPrint)
            Me.Controls.Add(Me.tabListDetail)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmConsigment"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Consignaciones"
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.Controls.SetChildIndex(Me.cmdPrint, 0)
            Me.Controls.SetChildIndex(Me.btnAnullateConsigment, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            CType(Me.grdListConsigment, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetail.ResumeLayout(False)
            Me.tabDetail.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private mintRowCount As Integer
        Private objParameters As Collection
        Private mintConsigmentID As Integer
        Private mdsContab As New DataSet
        Private mdsConsigmentDeta As DataSet
        Private blnDelConsigment As Boolean
        Const AnularConsignacion = 265

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListConsigment)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListConsigment)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListConsigment, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListConsigment, mintRowCount)
                Case 4 ' Buscar

                    Call Search()
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)

                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    gTlbSaveToolBarState(Me.Name)

                Case 5 'Nuevo
                    Call NewItem()

                Case 6 'Editar
                    Call EditItem()
                    Me.tabListDetail.SelectedTab = Me.tabDetail

                Case 7 'Grabar
                    Call SaveItem()


                Case 8 'Deshacer
                    'Me.tabListDetail.SelectedTab = Me.tabList
                    'Call UnddoItem()

                Case 9 'Borrar
                    'Call DeleteItem()

                Case 10 'Salir
                    ''frmPrin = Me.MdiParent
                    '' frmPrin.tlbPrincipal.Buttons(0).Enabled = True
                    Me.Close()

            End Select
        End Sub

        Private Sub Search()
            Dim dsDataset As New DataSet
            Dim objNewForm As New frmSearchConsigment
            Dim blnSearchOK As Boolean = False

            Me.tabListDetail.SelectedTab = Me.tabList
            Me.tabList.Enabled = True
            Me.tabDetail.Enabled = False

            objNewForm.ShowDialog()
            dsDataset = objNewForm.dsConsigment

            If objNewForm.SearchOk = True Then
                'Try
                StylesIssued(dsDataset)

                'Catch ex As Exception
                ' MsgBox("¡No se encontraron registros!" & ex.ToString)
                ' End Try
            End If
            objNewForm = Nothing
        End Sub

        Private Sub NewItem()
            Me.cboListAccounts.Enabled = True
            Me.txtNumberConsigment.Enabled = True
            Me.dtpConsigmentDate.Enabled = True
            Me.txtTRM.Enabled = True
            Me.txtValueConsigment.Enabled = True
            Me.txtObservation.Enabled = True

            Call ListAccountNumber()


            Me.txtObservation.Text = ""
            Me.txtNumberConsigment.Text = ""
            Me.txtValueConsigment.Text = 0.0
            Me.txtTRM.Text = "0.00"

            gTlbActivateNavigation()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

            gTlbSaveToolBarState(Me.Name)

            Me.tabListDetail.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True
        End Sub

        Private Sub SaveItem()
            Dim objConsigment As Treasury.clsConsigment

            Try
                If mValidate() = True Then

                    objConsigment = New Treasury.clsConsigment

                    With objConsigment
                        .Observation = Me.txtObservation.Text
                        .AccountNumber = ReturnAccountNumber(Me.cboListAccounts.Text)
                        .BankID = ReturnBankID(Me.cboListAccounts.SelectedValue)
                        .DocumentNumber = Me.txtNumberConsigment.Text
                        .Amount = CType(Me.txtValueConsigment.Text, Decimal)
                        .TravelAgencyBranchID = gintTravelAgencyBranchID
                        .TravelAgencyID = gintTravelAgencyID
                        .CompanyID = gintCompanyID
                        .ThirdPartyID = 0
                        .UdlFileName = gstrBackOfficeUDLName
                        .TRM = CType(Me.txtTRM.Text, Decimal)
                        .ConsigmentDate = Me.dtpConsigmentDate.Value

                        If MsgBox("¡Esta Seguro que desea realizar la Consignación!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                            If .Save(gstrUsuario) = True Then
                                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

                                Call gTlbSaveToolBarState(Me.Name)

                                SearchTopTen()
                                Me.tabListDetail.SelectedTab = Me.tabList
                            End If

                        End If

                    End With

                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objConsigment = Nothing
            End Try
        End Sub

        Private Function SearchTopTen()
            Dim oConsigment As New Treasury.clsConsigment
            Dim mdsConsigment As New DataSet
            Dim bosearch As Boolean
            oConsigment = New Treasury.clsConsigment
            oConsigment.UdlFileName = gstrBackOfficeUDLName
            oConsigment.TravelAgencyBranchID = gintTravelAgencyBranchID
            StylesIssued(oConsigment.List(True))
        End Function

        Private Function StylesIssued(ByVal dsDataset As DataSet)
            Me.grdListConsigment.DataSource = dsDataset.Tables(0)
            Me.grdListConsigment.Refresh()
            mintRowCount = dsDataset.Tables(0).Rows.Count - 1
            grdListConsigment.TableStyles(0).MappingName = dsDataset.Tables(0).TableName

            grdListConsigment.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
            grdListConsigment.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
            grdListConsigment.TableStyles(0).GridColumnStyles(2).MappingName = "ConsigmentDate"
            grdListConsigment.TableStyles(0).GridColumnStyles(3).MappingName = "Value"
            grdListConsigment.TableStyles(0).GridColumnStyles(4).MappingName = "Observation"
            grdListConsigment.TableStyles(0).GridColumnStyles(5).MappingName = "State"
        End Function

        Private Function mValidate() As Boolean
            mValidate = True
            Dim mintAccountType As Integer

            If Len(Me.txtNumberConsigment.Text) = 0 Then
                MessageBox.Show("Falta digitar el numero de la Consignación", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtValueConsigment.Text) = 0 Then
                MessageBox.Show("Falta digitar la cantidad a Consignar", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Me.cboListAccounts.Text = "" Then
                MessageBox.Show("No se ha seleccionado la cuenta en la que se va a Consignar", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            Try

                Dim objTreasuryAccounts As TreasuryAccounts.clsTreasuryAccounts
                objTreasuryAccounts = New TreasuryAccounts.clsTreasuryAccounts

                With objTreasuryAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .Number = ReturnAccountNumber(Me.cboListAccounts.Text)
                    .BankID = ReturnBankID(Me.cboListAccounts.SelectedValue)

                    .Load()

                    mintAccountType = .BankAccountTypeID
                End With



            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

            Try
                Dim objTransfer As Treasury.clsBankingTransfer
                objTransfer = New Treasury.clsBankingTransfer

                With objTransfer
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    .DocumentNumber = Me.txtNumberConsigment.Text
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

            Return mValidate
        End Function

        Private Function ListAccountNumber()

            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                RemoveHandler cboListAccounts.SelectedValueChanged, AddressOf cboListAccounts_SelectedValueChanged

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_ListTreasuryAccountsAndBanksT"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection
                AddParameteron("@intBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    'Dim dsDataSet As DataSet
                    dsDataSet = objDatabase.Dataset
                    Me.cboListAccounts.DataSource = dsDataSet.Tables(0)
                    Me.cboListAccounts.DisplayMember = "BankAndNumber"
                    Me.cboListAccounts.ValueMember = "BankIDAndNumber"

                Else

                    MsgBox("Error  " &
                            objDatabase.ErrorNumber.ToString &
                            objDatabase.ErrorDescription)

                End If

                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                'dsDataSet = objTreasury.ListNumberAndBank
                'Me.cboDestinationAccount.DataSource = dsDataSet.Tables(0)
                'Me.cboDestinationAccount.DisplayMember = "BankAndNumber"
                'Me.cboDestinationAccount.ValueMember = "BankIDAndNumber"

                AddHandler cboListAccounts.SelectedValueChanged, AddressOf cboListAccounts_SelectedValueChanged

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function AddParameteron(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Function EditItem()
            If Not IsNothing(Me.grdListConsigment.CurrentCell) Then
                mintConsigmentID = Me.grdListConsigment.Item(Me.grdListConsigment.CurrentCell.RowNumber, 0)
                Call mLoadConsigment()
            End If
        End Function

        Private Sub mLoadConsigment()
            ''dtgridList.DataSource = Nothing

            cboListAccounts.Enabled = False
            txtNumberConsigment.Enabled = False
            dtpConsigmentDate.Enabled = False
            txtTRM.Enabled = False
            txtValueConsigment.Enabled = False
            txtObservation.Enabled = False

            Dim objConsigmentDeta As New Treasury.clsConsigment
            objConsigmentDeta.UdlFileName = gstrBackOfficeUDLName
            objConsigmentDeta.ConsigmentID = mintConsigmentID
            dsConsigmentDeta = objConsigmentDeta.LoadConsigmentDetail
            Me.tabListDetail.SelectedTab = Me.tabDetail
            If dsConsigmentDeta.Tables(0).Rows.Count > 0 Then
                If Not IsDBNull(dsConsigmentDeta.Tables(0).Rows(0).Item("Observation")) Then txtObservation.Text = dsConsigmentDeta.Tables(0).Rows(0).Item("Observation")
                txtValueConsigment.Text = Format(dsConsigmentDeta.Tables(0).Rows(0).Item("Value"), "###,###,###.####")
                txtNumberConsigment.Text = dsConsigmentDeta.Tables(0).Rows(0).Item("DocumentNumber")
                dtpConsigmentDate.Text = dsConsigmentDeta.Tables(0).Rows(0).Item("ConsigmentDate")
                cboListAccounts.DropDownStyle = ComboBoxStyle.DropDown
                txtTRM.Text = dsConsigmentDeta.Tables(0).Rows(0).Item("TRM")

                If dsConsigmentDeta.Tables(0).Rows(0).Item("sign") = "+" Then
                    cboListAccounts.Text = dsConsigmentDeta.Tables(0).Rows(0).Item("Cuenta") + "-" + dsConsigmentDeta.Tables(0).Rows(0).Item("AccountNumber")
                End If
            End If
        End Sub

        Public Property dsConsigmentDeta() As DataSet
            Get
                Return mdsConsigmentDeta
            End Get
            Set(ByVal Value As DataSet)
                mdsConsigmentDeta = Value
            End Set
        End Property

        Private Function ReturnAccountNumber(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intLen = Len(strString)
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, intPos + 1, intLen - intPos)
            Return strBankID
        End Function

        Function ReturnBankID(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, 1, intPos - 1)
            Return strBankID
        End Function

        Private Sub cboListAccounts_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboListAccounts.SelectedValueChanged

        End Sub

        Private Sub btnContabilización_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            'If Me.txtTRM.Enabled = True And Me.txtTRM.Text = 0 Then
            'MsgBox("¡Debe ingresar el valor del TRM!")
            'Exit Sub
            'End If

            Call ConsigmentConcepts()
            'Call FillConceptsGrid()
            'Call TotalAmount()
        End Sub

        Private Sub CreateSettlementsDS()
            Dim objConsigmentMethods As New Treasury.clsCreateTreassuryDatasets
            mdsContab = objConsigmentMethods.SettlementsDataset
            objConsigmentMethods = Nothing
        End Sub

        Private Sub ConsigmentConcepts()
            Dim strName As String
            Dim objTreasuryConcepts As New frmEditSettlement
            objTreasuryConcepts.AccountingDocumentID = 50
            objTreasuryConcepts.ContabDataset = mdsContab
            objTreasuryConcepts.PaymentValue = CType(Me.txtValueConsigment.Text, Decimal)
            objTreasuryConcepts.TRM = CDec(Me.txtTRM.Text)
            objTreasuryConcepts.ShowDialog()

            objTreasuryConcepts = Nothing
        End Sub

        Private Sub btnAnullateConsigment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAnullateConsigment.Click
            If blnDelConsigment = False Then
                MessageBox.Show("No está autorizado para realizar esta operación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            Else
                If ValidarAnulacion() = True Then
                    If MsgBox("¿Está seguro que desea realizar la anulación?", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                        SaveAnulation(CType(grdListConsigment.Item(grdListConsigment.CurrentCell.RowNumber, 0), Integer))
                    End If
                End If
            End If
        End Sub

        Private Function ValidarAnulacion() As Boolean
            Dim dtRCDate As DateTime
            dtRCDate = CType(grdListConsigment.Item(grdListConsigment.CurrentCell.RowNumber, 2), Date)

            Dim DateRC As New Date(Year(dtRCDate), Month(dtRCDate), DateAndTime.Day(dtRCDate))
            Dim DateToDay As New Date(Year(Today), Month(Today), DateAndTime.Day(Today))

            If DateDiff(DateInterval.Day, DateRC, DateToDay) > 0 Then
                MsgBox("!No puede anular una consignación anterior a la fecha¡")
                Return False
                Exit Function
            End If

            If CType(grdListConsigment.Item(grdListConsigment.CurrentCell.RowNumber, 5), String) = "Anulado" Then
                MsgBox("¡La consignación ya se encuentra anulada!")
                Return False
                Exit Function
            End If

            Return True
        End Function

        Private Function SaveAnulation(ByVal intDocumentNumber)
            Dim objTreasury As New Treasury.clsConsigment

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.ID = intDocumentNumber

                If objTreasury.Anulate(gstrUsuario) = True Then
                    MsgBox("¡La consignación se anuló exitosamente!")
                    SearchTopTen()
                    Me.tabListDetail.SelectedTab = Me.tabList
                End If

            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub frmConsigment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)

            Dim oItem As Object

            For Each oItem In gcolPermission

                If oItem.code = AnularConsignacion Then    'Anulacion
                    blnDelConsigment = True
                End If

            Next

        End Sub

        Private Sub cmdPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrint.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView
            Dim intConsigmentID As Integer

            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try

                If Not IsNothing(Me.grdListConsigment.DataSource) Then

                    If Me.grdListConsigment.DataSource.Rows.Count > 0 Then
                        intConsigmentID = Me.grdListConsigment.Item(Me.grdListConsigment.CurrentCell.RowNumber, 0)
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\rptConsigment.rpt")
                        rptReport.SetParameterValue("@Id", intConsigmentID)
                        For Each MyTable In rptReport.Database.Tables
                            myLogin = MyTable.LogOnInfo
                            myLogin.ConnectionInfo.Password = gstrDBPassword
                            myLogin.ConnectionInfo.UserID = gstrDBUser
                            'myLogin.ConnectionInfo.DatabaseName = gstrDBName 'Si se quiere colocar el nombre de la base de datos
                            'myLogin.ConnectionInfo.ServerName = gstrDBServerName  'Si se quiere colocar el nombre del servidor 
                            MyTable.ApplyLogOnInfo(myLogin)
                        Next
                        objfrmReportView = New frmReportView
                        objfrmReportView.MdiParent = Me.MdiParent
                        objfrmReportView.Source = rptReport
                        objfrmReportView.Text = "Consignación"
                        objfrmReportView.Show()

                    End If

                End If

            Catch ex As Exception

                MessageBox.Show(ex.Message, "Consignaciones", MessageBoxButtons.OK, MessageBoxIcon.Information)

            End Try
        End Sub
    End Class

End Namespace
