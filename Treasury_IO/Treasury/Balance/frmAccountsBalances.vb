Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmAccountsBalances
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
        Friend WithEvents btnRefresh As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grdGrilla As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAccountsBalances))
            Me.btnRefresh = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.grdGrilla = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            CType(Me.grdGrilla, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(Resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
            'btnRefresh
            '
            Me.btnRefresh.Location = New System.Drawing.Point(558, 401)
            Me.btnRefresh.Name = "btnRefresh"
            Me.btnRefresh.Size = New System.Drawing.Size(70, 23)
            Me.btnRefresh.TabIndex = 3
            Me.btnRefresh.Text = "Refrescar"
            '
            'grdGrilla
            '
            Me.grdGrilla.CaptionText = "Saldos de Tesorería"
            Me.grdGrilla.DataMember = ""
            Me.grdGrilla.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdGrilla.Location = New System.Drawing.Point(3, 58)
            Me.grdGrilla.Name = "grdGrilla"
            Me.grdGrilla.Size = New System.Drawing.Size(625, 337)
            Me.grdGrilla.TabIndex = 2
            Me.grdGrilla.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdGrilla
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Agencia"
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Dirección"
            Me.DataGridTextBoxColumn2.Width = 0
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Banco"
            Me.DataGridTextBoxColumn3.Width = 110
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Cuenta"
            Me.DataGridTextBoxColumn4.Width = 80
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Moneda"
            Me.DataGridTextBoxColumn5.Width = 50
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn6.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Apertura"
            Me.DataGridTextBoxColumn6.Width = 110
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn7.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn7.Width = 110
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Tipo"
            Me.DataGridTextBoxColumn8.Width = 70
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "AgencyID"
            Me.DataGridTextBoxColumn9.Width = 0
            '
            'frmAccountsBalances
            '
            'Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.ClientSize = New System.Drawing.Size(632, 429)
            Me.Controls.Add(Me.btnRefresh)
            Me.Controls.Add(Me.grdGrilla)
            Me.Name = "frmAccountsBalances"
            Me.Size = New System.Drawing.Size(632, 429)
            Me.Controls.SetChildIndex(Me.grdGrilla, 0)
            Me.Controls.SetChildIndex(Me.btnRefresh, 0)
            CType(Me.grdGrilla, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mintRowCount As Integer
        Private Sub AccountsBalances_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)

            gTlbSaveToolBarState(Me.Name)
            Call AccountBalance()
        End Sub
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
                    'Call Search()

                Case 5 'Nuevo
                    'Call NewItem()
                Case 6 'Editar
                    'Call EditItem()

                Case 7 'Grabar
                    'Call SaveItem()

                Case 8 'Deshacer

                Case 9 'Delete
                    ' Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
#End Region
        Private Sub AccountBalance()
            Dim objListBalance As TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataset As New DataSet

            Try
                objListBalance = New TreasuryAccounts.clsTreasuryAccounts
                objListBalance.UdlFileName = gstrBackOfficeUDLName
                objListBalance.AgencyBranchID = gintTravelAgencyID
                dsDataset = objListBalance.ListAccountsBalance

                mintRowCount = dsDataset.Tables(0).Rows.Count - 1

                Me.grdGrilla.Refresh()
                Me.grdGrilla.DataSource = dsDataset.Tables(0)
                Me.grdGrilla.Refresh()

                'BranchName()
                'BranchAddress()
                'BankName()
                'Number()
                'CoinIATACode()
                'InitialAmount()
                'Balance()
                'BankAccountType()
                'AgencyID()

                Me.grdGrilla.TableStyles(0).MappingName = dsDataset.Tables(0).TableName
                Me.grdGrilla.TableStyles(0).GridColumnStyles(0).MappingName = "BranchName"
                Me.grdGrilla.TableStyles(0).GridColumnStyles(1).MappingName = "BranchAddress"
                Me.grdGrilla.TableStyles(0).GridColumnStyles(2).MappingName = "BankName"
                Me.grdGrilla.TableStyles(0).GridColumnStyles(3).MappingName = "Number"
                Me.grdGrilla.TableStyles(0).GridColumnStyles(4).MappingName = "CoinIATACode"
                Me.grdGrilla.TableStyles(0).GridColumnStyles(5).MappingName = "InitialAmount"
                Me.grdGrilla.TableStyles(0).GridColumnStyles(6).MappingName = "Balance"
                Me.grdGrilla.TableStyles(0).GridColumnStyles(7).MappingName = "BankAccountType"
                Me.grdGrilla.TableStyles(0).GridColumnStyles(8).MappingName = "AgencyID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListBalance = Nothing
            End Try
        End Sub

     


        'Private Sub frmAccountsBalances_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmAccountsBalances_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub btnRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click
            Call AccountBalance()
        End Sub
    End Class
End Namespace


