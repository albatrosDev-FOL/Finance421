Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmTreasuryClosing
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
        Friend WithEvents grdGrilla As System.Windows.Forms.DataGrid
        Friend WithEvents TabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents prgCloseBranch As System.Windows.Forms.ProgressBar
        Friend WithEvents btnClosing As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents tabCajas As System.Windows.Forms.TabPage
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents CachedrptUniviajes1 As BackOffice.CachedrptUniviajes
        Friend WithEvents btnDeleteLastBranch As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTreasuryClosing))
            Me.grdGrilla = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.TabListDetail = New System.Windows.Forms.TabControl()
            Me.tabCajas = New System.Windows.Forms.TabPage()
            Me.btnDeleteLastBranch = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.prgCloseBranch = New System.Windows.Forms.ProgressBar()
            Me.btnClosing = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.CachedrptUniviajes1 = New BackOffice.CachedrptUniviajes()
            CType(Me.grdGrilla, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabListDetail.SuspendLayout()
            Me.tabCajas.SuspendLayout()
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
            'grdGrilla
            '
            Me.grdGrilla.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdGrilla.CaptionText = "Cierres de Caja"
            Me.grdGrilla.DataMember = ""
            Me.grdGrilla.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdGrilla.Location = New System.Drawing.Point(3, 7)
            Me.grdGrilla.Name = "grdGrilla"
            Me.grdGrilla.Size = New System.Drawing.Size(876, 335)
            Me.grdGrilla.TabIndex = 2
            Me.grdGrilla.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdGrilla
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Banco"
            Me.DataGridTextBoxColumn1.Width = 65
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Caja"
            Me.DataGridTextBoxColumn2.Width = 120
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Balance"
            Me.DataGridTextBoxColumn3.Width = 140
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Fecha de Cierre"
            Me.DataGridTextBoxColumn4.Width = 120
            '
            'TabListDetail
            '
            Me.TabListDetail.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.TabListDetail.Controls.Add(Me.tabCajas)
            Me.TabListDetail.ItemSize = New System.Drawing.Size(45, 18)
            Me.TabListDetail.Location = New System.Drawing.Point(4, 58)
            Me.TabListDetail.Name = "TabListDetail"
            Me.TabListDetail.SelectedIndex = 0
            Me.TabListDetail.Size = New System.Drawing.Size(891, 429)
            Me.TabListDetail.TabIndex = 1
            '
            'tabCajas
            '
            Me.tabCajas.Controls.Add(Me.btnDeleteLastBranch)
            Me.tabCajas.Controls.Add(Me.prgCloseBranch)
            Me.tabCajas.Controls.Add(Me.btnClosing)
            Me.tabCajas.Controls.Add(Me.grdGrilla)
            Me.tabCajas.Location = New System.Drawing.Point(4, 22)
            Me.tabCajas.Name = "tabCajas"
            Me.tabCajas.Size = New System.Drawing.Size(883, 403)
            Me.tabCajas.TabIndex = 1
            Me.tabCajas.Text = "Cierre Caja    "
            '
            'btnDeleteLastBranch
            '
            Me.btnDeleteLastBranch.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.btnDeleteLastBranch.Location = New System.Drawing.Point(765, 348)
            Me.btnDeleteLastBranch.Name = "btnDeleteLastBranch"
            Me.btnDeleteLastBranch.Size = New System.Drawing.Size(106, 21)
            Me.btnDeleteLastBranch.TabIndex = 6
            Me.btnDeleteLastBranch.Text = "Eliminar Último"
            Me.btnDeleteLastBranch.Visible = False
            '
            'prgCloseBranch
            '
            Me.prgCloseBranch.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.prgCloseBranch.Location = New System.Drawing.Point(5, 378)
            Me.prgCloseBranch.Name = "prgCloseBranch"
            Me.prgCloseBranch.Size = New System.Drawing.Size(874, 21)
            Me.prgCloseBranch.TabIndex = 5
            '
            'btnClosing
            '
            Me.btnClosing.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.btnClosing.Location = New System.Drawing.Point(656, 348)
            Me.btnClosing.Name = "btnClosing"
            Me.btnClosing.Size = New System.Drawing.Size(103, 21)
            Me.btnClosing.TabIndex = 4
            Me.btnClosing.Text = "Cerrar Sucursal"
            '
            'frmTreasuryClosing
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.TabListDetail)
            Me.Name = "frmTreasuryClosing"
            Me.Size = New System.Drawing.Size(895, 488)
            Me.Controls.SetChildIndex(Me.TabListDetail, 0)
            CType(Me.grdGrilla, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabListDetail.ResumeLayout(False)
            Me.tabCajas.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private mdsBalance As New DataSet
        Private mintRowCount As Integer

#Region "TOOLBAR"
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdGrilla)

                Case 1 'Anterior
                    Call gPrevItem(Me.grdGrilla)

                Case 2 'Siguiente
                    Call gNextItem(Me.grdGrilla, mintRowCount)

                Case 3 'Ultimo
                    Call gLastItem(Me.grdGrilla, mintRowCount)

                Case 4 'Buscar 
                    Call Search()
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

                    gTlbSaveToolBarState(Me.Name)
                Case 5 'Nuevo
                    'Call NewItem()
                Case 6 'Editar
                    'Call EditItem()
                    'Me.tabListDetail.SelectedTab = Me.TabDetail
                Case 7 'Grabar
                    'If Me.tabListDetail.SelectedTab Is Me.TabDetail Then
                    '  'Call SaveItem()
                    'Else
                    '  MsgBox("¡Debe hacer clic en el boton nuevo de la barra, para ingresar un nuevo deposito!")
                    'End If
                Case 8 'Deshacer
                    'Me.tabListDetail.SelectedTab = Me.TabList
                    ' mblnValidate = False
                Case 9 'Delete
                    Call DeleteITem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
#End Region

        Private Sub Search()
            Dim dsRC As New DataSet
            Dim objNewForm As New frmSearchClosing
            Dim blnSearchOK As Boolean = False

            objNewForm.ShowDialog()
            dsRC = objNewForm.Balance

            If objNewForm.mblnOk = True Then
                Try
                    If IsNothing(dsRC) = False Then
                        If dsRC.Tables(0).Rows.Count > 0 Then
                            StylesDepositsNew(dsRC, Me.grdGrilla)
                        End If
                    End If





                    'If objNewForm.mintSearchType = 1 Then
                    '    StylesDeposits(dsRC, grdGrilla);
                    '    Me.TabListDetail.SelectedTab = Me.tabCajas 'Cajas
                    'End If

                    'If objNewForm.mintSearchType = 2 Then  'Bancos
                    '    ' StylesDeposits(dsRC, dgrGrillaAgency)
                    '    ' Me.TabListDetail.SelectedTab = Me.tabBancos
                    'End If
                Catch ex As Exception
                    MsgBox("¡Imposible realizar la búsqueda!")
                End Try
            End If
            objNewForm = Nothing
        End Sub

     
        Private Sub ClosingTreBranch()
            Dim objTreasury As New Treasury.clsClosing
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.BalanceBranch(gstrUsuario)
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Sub

        Private Sub ListBalancesBranch()
            Dim objTreasury As New Treasury.clsClosing
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.OptSearch = 3
                objTreasury.InitialDate = Date.Now
                objTreasury.FinalDate = Date.Now
                objTreasury.AccountNumber = ""
                objTreasury.BankID = 0

                mdsBalance = objTreasury.ListBalanceBranch()

                If IsNothing(mdsBalance) = False Then
                    If mdsBalance.Tables(0).Rows.Count > 0 Then
                        StylesDeposits(mdsBalance, Me.grdGrilla)
                    End If
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Sub
        Private Sub ListBalancesBranchNew()
            Dim objTreasury As New Treasury.clsClosing
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.OptSearch = 3
                objTreasury.InitialDate = Date.Now
                objTreasury.FinalDate = Date.Now
                objTreasury.AccountNumber = ""
                objTreasury.BankID = 0

                mdsBalance = objTreasury.ListBalanceBranchNew()

                If IsNothing(mdsBalance) = False Then
                    If mdsBalance.Tables(0).Rows.Count > 0 Then
                        StylesDepositsNew(mdsBalance, Me.grdGrilla)
                    End If
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Sub

        Private Sub ListBalancesAgency()
            Dim objTreasury As New Treasury.clsClosing
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyID = gintTravelAgencyID
                objTreasury.OptSearch = 3
                objTreasury.InitialDate = Date.Now
                objTreasury.FinalDate = Date.Now
                objTreasury.AccountNumber = ""
                objTreasury.BankID = 0

                mdsBalance = objTreasury.ListBalanceAgency()

                If IsNothing(mdsBalance) = False Then
                    If mdsBalance.Tables(0).Rows.Count > 0 Then
                        'StylesDeposits(mdsBalance, Me.dgrGrillaAgency)
                    End If
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Sub

        Private Function StylesDeposits(ByVal dsDataSetDeposits As DataSet, ByVal objGrilla As DataGrid)
            Me.grdGrilla.Refresh()
            mintRowCount = dsDataSetDeposits.Tables(0).Rows.Count - 1
            objGrilla.DataSource = dsDataSetDeposits.Tables(0)
            objGrilla.TableStyles(0).MappingName = dsDataSetDeposits.Tables(0).TableName
            objGrilla.TableStyles(0).GridColumnStyles(0).MappingName = "Date"
            objGrilla.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
            objGrilla.TableStyles(0).GridColumnStyles(2).MappingName = "BankName"
            objGrilla.TableStyles(0).GridColumnStyles(3).MappingName = "AccountNumber"
            objGrilla.TableStyles(0).GridColumnStyles(4).MappingName = "NetValue"
            objGrilla.TableStyles(0).GridColumnStyles(5).MappingName = "Balance"
        End Function
        Private Function StylesDepositsNew(ByVal dsDataSetDeposits As DataSet, ByVal objGrilla As DataGrid)
            Me.grdGrilla.Refresh()
            mintRowCount = dsDataSetDeposits.Tables(0).Rows.Count - 1
            objGrilla.DataSource = dsDataSetDeposits.Tables(0)
            objGrilla.TableStyles(0).MappingName = dsDataSetDeposits.Tables(0).TableName
            objGrilla.TableStyles(0).GridColumnStyles(0).MappingName = "Banco"
            objGrilla.TableStyles(0).GridColumnStyles(1).MappingName = "Caja"
            objGrilla.TableStyles(0).GridColumnStyles(2).MappingName = "Balance"
            objGrilla.TableStyles(0).GridColumnStyles(3).MappingName = "FechaCierre"
        End Function

        Private Sub frmTreasuryClosing_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'If Me.TabListDetail.SelectedTab Is Me.tabCajas Then
            '  ListBalancesBranch()
            'End If

            'If Me.TabListDetail.SelectedTab Is Me.tabBancos Then
            '  ListBalancesAgency()
            'End If
        End Sub

        Private Sub btnAgencyClosing_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim objTreasury As New Treasury.clsClosing
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyID = gintTravelAgencyID
                objTreasury.InsertBalanceAGENCY("gstruser")
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
            ListBalancesAgency()
        End Sub

        Private Sub btnClosing_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClosing.Click
            Dim frmCierra As frmCloseT

            frmCierra = New frmCloseT
            frmCierra.intTipo = 1
            frmCierra.ShowDialog()

            frmCierra = Nothing
            '    ClosingTreBranch()
            'ListBalancesBranch()
            ListBalancesBranchNew()
        End Sub

        Private Sub btnDeleteLastBranch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDeleteLastBranch.Click
            If MsgBox("¡Se dispone a eliminar el último día de cierre para todas las cuentas de caja!", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                DeleteChash()
                ListBalancesBranch()
            End If
        End Sub

        Private Sub btnDeleteLastAgency_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            If MsgBox("¡Se dispone a eliminar el último día de cierre para todos los bancos!", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                DeleteBanks()
                ListBalancesAgency()
            End If
        End Sub

        Private Sub DeleteChash()
            Dim objTreasury As New Treasury.clsClosing
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.DeleteLastBalanceBranch("Rodrigueze")
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Sub

        Private Sub DeleteBanks()
            Dim objTreasury As New Treasury.clsClosing
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyID = gintTravelAgencyID
                objTreasury.DeleteLastBalanceAGENCY("gstruser")
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Sub

        Private Sub DeleteITem()
            If Me.TabListDetail.SelectedTab Is Me.tabCajas Then
                If MsgBox("¡Se dispone a eliminar el último día de cierre para todas las cuentas de caja!", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                    DeleteChash()
                    ListBalancesBranch()
                End If
            End If

            'If Me.TabListDetail.SelectedTab Is Me.tabBancos Then
            '    If MsgBox("¡Se dispone a eliminar el último día de cierre para todos los bancos!", MsgBoxStyle.OKCancel) = MsgBoxResult.OK Then
            '        DeleteBanks()
            '        ListBalancesAgency()
            '    End If
            'End If
        End Sub
    End Class

End Namespace
