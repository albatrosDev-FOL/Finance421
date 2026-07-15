Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmFixedTransactions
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
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cboListCostCenters As System.Windows.Forms.ComboBox
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents txtCode As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents cboListAccountingDocuments As System.Windows.Forms.ComboBox
        Friend WithEvents txtDescriptionFixedTransaction As System.Windows.Forms.TextBox
        Friend WithEvents cmdGetThirdParty As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtThirdPartyName As System.Windows.Forms.TextBox
        Friend WithEvents cmdGetAccount As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAccount As System.Windows.Forms.TextBox
        Friend WithEvents optCreditMovement As System.Windows.Forms.RadioButton
        Friend WithEvents optDebitMovement As System.Windows.Forms.RadioButton
        Friend WithEvents txtDescriptionFixedDetail As System.Windows.Forms.TextBox
        Friend WithEvents grdSettlements As System.Windows.Forms.DataGrid
        Friend WithEvents cmdAddSettlement As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblThirdParty As System.Windows.Forms.Label
        Friend WithEvents lblCostCenter As System.Windows.Forms.Label
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFixedTransactions))
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.grdList = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetail = New System.Windows.Forms.TabPage()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.cboListAccountingDocuments = New System.Windows.Forms.ComboBox()
            Me.txtCode = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.grdSettlements = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.cmdGetThirdParty = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtThirdPartyName = New System.Windows.Forms.TextBox()
            Me.lblThirdParty = New IntegraMenuUserC.uscLabel()
            Me.cmdGetAccount = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtAccount = New System.Windows.Forms.TextBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.optCreditMovement = New System.Windows.Forms.RadioButton()
            Me.optDebitMovement = New System.Windows.Forms.RadioButton()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.txtDescriptionFixedDetail = New System.Windows.Forms.TextBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.cmdAddSettlement = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.lblCostCenter = New IntegraMenuUserC.uscLabel()
            Me.cboListCostCenters = New System.Windows.Forms.ComboBox()
            Me.txtDescriptionFixedTransaction = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.tabListDetail.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetail.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            CType(Me.grdSettlements, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox2.SuspendLayout()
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
            'tabListDetail
            '
            Me.tabListDetail.Controls.Add(Me.tabList)
            Me.tabListDetail.Controls.Add(Me.tabDetail)
            Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabListDetail.Location = New System.Drawing.Point(0, 56)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(911, 456)
            Me.tabListDetail.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.grdList)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(903, 408)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'grdList
            '
            Me.grdList.DataMember = ""
            Me.grdList.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdList.Location = New System.Drawing.Point(0, 0)
            Me.grdList.Name = "grdList"
            Me.grdList.ReadOnly = True
            Me.grdList.Size = New System.Drawing.Size(903, 408)
            Me.grdList.TabIndex = 0
            Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdList
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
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
            Me.DataGridTextBoxColumn2.HeaderText = "Código"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Descripción"
            Me.DataGridTextBoxColumn3.Width = 450
            '
            'tabDetail
            '
            Me.tabDetail.Controls.Add(Me.GroupBox1)
            Me.tabDetail.Location = New System.Drawing.Point(4, 22)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(903, 430)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.cboListAccountingDocuments)
            Me.GroupBox1.Controls.Add(Me.txtCode)
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Controls.Add(Me.grdSettlements)
            Me.GroupBox1.Controls.Add(Me.GroupBox2)
            Me.GroupBox1.Controls.Add(Me.txtDescriptionFixedTransaction)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 5)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(897, 398)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(14, 50)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(72, 15)
            Me.Label4.TabIndex = 7
            Me.Label4.Text = "Documento:"
            '
            'cboListAccountingDocuments
            '
            Me.cboListAccountingDocuments.Location = New System.Drawing.Point(91, 47)
            Me.cboListAccountingDocuments.Name = "cboListAccountingDocuments"
            Me.cboListAccountingDocuments.Size = New System.Drawing.Size(474, 21)
            Me.cboListAccountingDocuments.TabIndex = 3
            '
            'txtCode
            '
            Me.txtCode.Location = New System.Drawing.Point(91, 19)
            Me.txtCode.Name = "txtCode"
            Me.txtCode.Size = New System.Drawing.Size(111, 20)
            Me.txtCode.TabIndex = 1
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(14, 22)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(48, 15)
            Me.Label5.TabIndex = 4
            Me.Label5.Text = "Código:"
            '
            'grdSettlements
            '
            Me.grdSettlements.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdSettlements.DataMember = ""
            Me.grdSettlements.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdSettlements.Location = New System.Drawing.Point(6, 266)
            Me.grdSettlements.Name = "grdSettlements"
            Me.grdSettlements.Size = New System.Drawing.Size(885, 147)
            Me.grdSettlements.TabIndex = 3
            Me.grdSettlements.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdSettlements
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.Width = 0
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.Width = 0
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Descripción"
            Me.DataGridTextBoxColumn5.Width = 125
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Tipo Movimiento"
            Me.DataGridTextBoxColumn6.Width = 20
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.Width = 0
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Cuenta"
            Me.DataGridTextBoxColumn8.Width = 125
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.Width = 0
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Centro de Costo"
            Me.DataGridTextBoxColumn10.Width = 125
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.Width = 0
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Tercero"
            Me.DataGridTextBoxColumn12.Width = 200
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.cmdGetThirdParty)
            Me.GroupBox2.Controls.Add(Me.txtThirdPartyName)
            Me.GroupBox2.Controls.Add(Me.lblThirdParty)
            Me.GroupBox2.Controls.Add(Me.cmdGetAccount)
            Me.GroupBox2.Controls.Add(Me.txtAccount)
            Me.GroupBox2.Controls.Add(Me.Label8)
            Me.GroupBox2.Controls.Add(Me.optCreditMovement)
            Me.GroupBox2.Controls.Add(Me.optDebitMovement)
            Me.GroupBox2.Controls.Add(Me.Label7)
            Me.GroupBox2.Controls.Add(Me.txtDescriptionFixedDetail)
            Me.GroupBox2.Controls.Add(Me.Label6)
            Me.GroupBox2.Controls.Add(Me.cmdAddSettlement)
            Me.GroupBox2.Controls.Add(Me.lblCostCenter)
            Me.GroupBox2.Controls.Add(Me.cboListCostCenters)
            Me.GroupBox2.Location = New System.Drawing.Point(6, 80)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(559, 171)
            Me.GroupBox2.TabIndex = 0
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Asientos "
            '
            'cmdGetThirdParty
            '
            Me.cmdGetThirdParty.Location = New System.Drawing.Point(520, 100)
            Me.cmdGetThirdParty.Name = "cmdGetThirdParty"
            Me.cmdGetThirdParty.Size = New System.Drawing.Size(24, 21)
            Me.cmdGetThirdParty.TabIndex = 11
            Me.cmdGetThirdParty.Text = "..."
            Me.cmdGetThirdParty.Visible = False
            '
            'txtThirdPartyName
            '
            Me.txtThirdPartyName.Enabled = False
            Me.txtThirdPartyName.Location = New System.Drawing.Point(124, 101)
            Me.txtThirdPartyName.Name = "txtThirdPartyName"
            Me.txtThirdPartyName.Size = New System.Drawing.Size(390, 20)
            Me.txtThirdPartyName.TabIndex = 10
            Me.txtThirdPartyName.Visible = False
            '
            'lblThirdParty
            '
            Me.lblThirdParty.Location = New System.Drawing.Point(8, 104)
            Me.lblThirdParty.Name = "lblThirdParty"
            Me.lblThirdParty.Size = New System.Drawing.Size(96, 15)
            Me.lblThirdParty.TabIndex = 14
            Me.lblThirdParty.Text = "Tercero:"
            Me.lblThirdParty.Visible = False
            '
            'cmdGetAccount
            '
            Me.cmdGetAccount.Location = New System.Drawing.Point(520, 47)
            Me.cmdGetAccount.Name = "cmdGetAccount"
            Me.cmdGetAccount.Size = New System.Drawing.Size(24, 21)
            Me.cmdGetAccount.TabIndex = 8
            Me.cmdGetAccount.Text = "..."
            '
            'txtAccount
            '
            Me.txtAccount.Location = New System.Drawing.Point(346, 48)
            Me.txtAccount.Name = "txtAccount"
            Me.txtAccount.Size = New System.Drawing.Size(168, 20)
            Me.txtAccount.TabIndex = 7
            '
            'Label8
            '
            Me.Label8.Location = New System.Drawing.Point(292, 51)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(48, 15)
            Me.Label8.TabIndex = 10
            Me.Label8.Text = "Cuenta:"
            '
            'optCreditMovement
            '
            Me.optCreditMovement.Location = New System.Drawing.Point(186, 46)
            Me.optCreditMovement.Name = "optCreditMovement"
            Me.optCreditMovement.Size = New System.Drawing.Size(64, 22)
            Me.optCreditMovement.TabIndex = 6
            Me.optCreditMovement.Text = "Crédito"
            '
            'optDebitMovement
            '
            Me.optDebitMovement.Location = New System.Drawing.Point(124, 46)
            Me.optDebitMovement.Name = "optDebitMovement"
            Me.optDebitMovement.Size = New System.Drawing.Size(56, 22)
            Me.optDebitMovement.TabIndex = 5
            Me.optDebitMovement.Text = "Débito"
            '
            'Label7
            '
            Me.Label7.Location = New System.Drawing.Point(8, 51)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(112, 15)
            Me.Label7.TabIndex = 7
            Me.Label7.Text = "Tipo de Movimiento:"
            '
            'txtDescriptionFixedDetail
            '
            Me.txtDescriptionFixedDetail.Location = New System.Drawing.Point(124, 22)
            Me.txtDescriptionFixedDetail.Name = "txtDescriptionFixedDetail"
            Me.txtDescriptionFixedDetail.Size = New System.Drawing.Size(420, 20)
            Me.txtDescriptionFixedDetail.TabIndex = 4
            '
            'Label6
            '
            Me.Label6.Location = New System.Drawing.Point(8, 25)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(72, 21)
            Me.Label6.TabIndex = 5
            Me.Label6.Text = "Descripción:"
            '
            'cmdAddSettlement
            '
            Me.cmdAddSettlement.Location = New System.Drawing.Point(424, 144)
            Me.cmdAddSettlement.Name = "cmdAddSettlement"
            Me.cmdAddSettlement.Size = New System.Drawing.Size(120, 21)
            Me.cmdAddSettlement.TabIndex = 12
            Me.cmdAddSettlement.Text = "Adicionar Asiento"
            '
            'lblCostCenter
            '
            Me.lblCostCenter.Location = New System.Drawing.Point(8, 77)
            Me.lblCostCenter.Name = "lblCostCenter"
            Me.lblCostCenter.Size = New System.Drawing.Size(96, 15)
            Me.lblCostCenter.TabIndex = 1
            Me.lblCostCenter.Text = "Centro de Costo:"
            Me.lblCostCenter.Visible = False
            '
            'cboListCostCenters
            '
            Me.cboListCostCenters.Location = New System.Drawing.Point(124, 74)
            Me.cboListCostCenters.Name = "cboListCostCenters"
            Me.cboListCostCenters.Size = New System.Drawing.Size(420, 21)
            Me.cboListCostCenters.TabIndex = 9
            Me.cboListCostCenters.Visible = False
            '
            'txtDescriptionFixedTransaction
            '
            Me.txtDescriptionFixedTransaction.Location = New System.Drawing.Point(286, 17)
            Me.txtDescriptionFixedTransaction.Name = "txtDescriptionFixedTransaction"
            Me.txtDescriptionFixedTransaction.Size = New System.Drawing.Size(279, 20)
            Me.txtDescriptionFixedTransaction.TabIndex = 2
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(208, 22)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(72, 15)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Descripción:"
            '
            'frmFixedTransactions
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabListDetail)
            Me.Name = "frmFixedTransactions"
            Me.Size = New System.Drawing.Size(911, 512)
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetail.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            CType(Me.grdSettlements, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mintRowCount As Integer
        Private mintFixedTransactionID As Integer
        Private mintAccountID As Integer
        Private mintThirdPartyID As Integer
        Private mdsSettlements As DataSet
        Private mblnEdit As Boolean
        Private mblnTerceros As Boolean
        Private mblnCcostos As Boolean

        Sub ListGrilla()
            Dim objFixedTransactions As New Transactions.clsFixedTransactions
            Dim dsFixedTransactions As DataSet

            Try
                objFixedTransactions.UdlFileName = gstrBackOfficeUDLName
                objFixedTransactions.TravelAgencyID = gintTravelAgencyID
                objFixedTransactions.Code = ""
                objFixedTransactions.DocumentID = 0
                objFixedTransactions.TransactionID = 0

                dsFixedTransactions = objFixedTransactions.List

                mintRowCount = dsFixedTransactions.Tables(0).Rows.Count - 1

                Me.grdList.DataSource = dsFixedTransactions.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsFixedTransactions.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "Code"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Description"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objFixedTransactions = Nothing
                dsFixedTransactions = Nothing
            End Try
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
                    Call NewItem()

                Case 6 'Editar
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

        Private Sub NewItem()
            Call ListAccountingDocuments()

            Me.tabDetail.Enabled = True
            Me.tabListDetail.SelectedTab = Me.tabDetail

            Call mCreateDataSet()

            mintFixedTransactionID = 0
            mblnEdit = False
            Me.txtCode.Text = ""
            Me.txtDescriptionFixedTransaction.Text = ""
            Me.cboListAccountingDocuments.SelectedIndex = 0
            Me.optDebitMovement.Checked = True
            Me.txtAccount.Text = ""
            Me.txtDescriptionFixedDetail.Text = ""
            Me.txtThirdPartyName.Text = ""

            Me.grdSettlements.DataSource = mdsSettlements.Tables(0)
            Me.grdSettlements.TableStyles(0).MappingName = mdsSettlements.Tables(0).TableName
            Me.grdSettlements.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(1).MappingName = "FixedTransactionID"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(2).MappingName = "Description"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(3).MappingName = "MovementType"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(4).MappingName = "AccountID"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(5).MappingName = "AccountCode"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(6).MappingName = "CostCenterID"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(7).MappingName = "CostCenterCode"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(8).MappingName = "ThirdPartyID"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(9).MappingName = "ThirdPartyName"

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub EditItem()
            Dim objFixedTransaction As New Transactions.clsFixedTransactions

            Call ListAccountingDocuments()
            Call mCreateDataSet()

            mintFixedTransactionID = grdList.Item(grdList.CurrentCell.RowNumber, 0)

            Try
                With objFixedTransaction
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintFixedTransactionID
                    .Load()

                    Me.txtCode.Text = .Code
                    Me.txtDescriptionFixedTransaction.Text = .Description
                    Me.cboListAccountingDocuments.SelectedValue = .DocumentID

                    mdsSettlements = .FixedTransactionDetails
                End With

                If mdsSettlements.Tables.Count > 0 Then

                    mdsSettlements.Tables(0).TableName = "Settlements"

                    Me.grdSettlements.DataSource = mdsSettlements.Tables(0)
                    Me.grdSettlements.TableStyles(0).MappingName = mdsSettlements.Tables(0).TableName
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(1).MappingName = "FixedTransactionID"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(2).MappingName = "Description"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(3).MappingName = "MovementType"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(4).MappingName = "AccountID"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(5).MappingName = "AccountCode"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(6).MappingName = "CostCenterID"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(7).MappingName = "CostCenterCode"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(8).MappingName = "ThirdPartyID"
                    Me.grdSettlements.TableStyles(0).GridColumnStyles(9).MappingName = "ThirdPartyName"

                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objFixedTransaction = Nothing
            End Try
        End Sub

        Private Sub SaveItem()

            If mValidate() = True Then

                If ExistFixedTransaction(Me.txtCode.Text) = False Or mintFixedTransactionID > 0 Then
                    Dim objFixedTransactions As New Transactions.clsFixedTransactions
                    Dim dsTemp As DataSet
                    Dim intIndex As Integer
                    Dim objRow As DataRow

                    dsTemp = mdsSettlements
                    mdsSettlements = Nothing

                    Call mCreateDataSet()

                    For intIndex = 0 To dsTemp.Tables(0).Rows.Count - 1
                        Select Case dsTemp.Tables(0).Rows(intIndex).RowState
                            Case DataRowState.Added
                                objRow = mdsSettlements.Tables("Settlements").NewRow
                                objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item("ID")
                                objRow("FixedTransactionID") = dsTemp.Tables(0).Rows(intIndex).Item("FixedTransactionID")
                                objRow("Description") = dsTemp.Tables(0).Rows(intIndex).Item("Description")
                                objRow("MovementType") = dsTemp.Tables(0).Rows(intIndex).Item("MovementType")
                                objRow("AccountID") = dsTemp.Tables(0).Rows(intIndex).Item("AccountID")
                                objRow("CostCenterID") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterID")
                                objRow("ThirdPartyID") = dsTemp.Tables(0).Rows(intIndex).Item("ThirdPartyID")
                                objRow("AccountCode") = dsTemp.Tables(0).Rows(intIndex).Item("AccountCode")
                                objRow("CostCenterCode") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterCode")
                                objRow("ThirdPartyName") = dsTemp.Tables(0).Rows(intIndex).Item("ThirdPartyName")


                                mdsSettlements.Tables("Settlements").Rows.Add(objRow)

                                objRow = Nothing
                            Case DataRowState.Modified
                                objRow = mdsSettlements.Tables("Settlements").NewRow
                                objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item("ID")
                                objRow("FixedTransactionID") = dsTemp.Tables(0).Rows(intIndex).Item("FixedTransactionID")
                                objRow("Description") = dsTemp.Tables(0).Rows(intIndex).Item("Description")
                                objRow("MovementType") = dsTemp.Tables(0).Rows(intIndex).Item("MovementType")
                                objRow("AccountID") = dsTemp.Tables(0).Rows(intIndex).Item("AccountID")
                                objRow("CostCenterID") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterID")
                                objRow("ThirdPartyID") = dsTemp.Tables(0).Rows(intIndex).Item("ThirdPartyID")
                                objRow("AccountCode") = dsTemp.Tables(0).Rows(intIndex).Item("AccountCode")
                                objRow("CostCenterCode") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterCode")
                                objRow("ThirdPartyName") = dsTemp.Tables(0).Rows(intIndex).Item("ThirdPartyName")

                                mdsSettlements.Tables("Settlements").Rows.Add(objRow)

                                objRow = Nothing
                            Case DataRowState.Unchanged
                                objRow = mdsSettlements.Tables("Settlements").NewRow
                                objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item("ID")
                                objRow("FixedTransactionID") = dsTemp.Tables(0).Rows(intIndex).Item("FixedTransactionID")
                                objRow("Description") = dsTemp.Tables(0).Rows(intIndex).Item("Description")
                                objRow("MovementType") = dsTemp.Tables(0).Rows(intIndex).Item("MovementType")
                                objRow("AccountID") = dsTemp.Tables(0).Rows(intIndex).Item("AccountID")
                                objRow("CostCenterID") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterID")
                                objRow("ThirdPartyID") = dsTemp.Tables(0).Rows(intIndex).Item("ThirdPartyID")
                                objRow("AccountCode") = dsTemp.Tables(0).Rows(intIndex).Item("AccountCode")
                                objRow("CostCenterCode") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterCode")
                                objRow("ThirdPartyName") = dsTemp.Tables(0).Rows(intIndex).Item("ThirdPartyName")

                                mdsSettlements.Tables("Settlements").Rows.Add(objRow)

                                objRow = Nothing
                        End Select
                    Next

                    Try
                        With objFixedTransactions
                            .UdlFileName = gstrBackOfficeUDLName
                            .TravelAgencyID = gintTravelAgencyID
                            .ID = mintFixedTransactionID
                            .Code = txtCode.Text
                            .Description = txtDescriptionFixedTransaction.Text
                            .DocumentID = cboListAccountingDocuments.SelectedValue
                            .TransactionID = GetTransactionID(cboListAccountingDocuments.SelectedValue)
                            .FixedTransactionDetails = mdsSettlements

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
                        objFixedTransactions = Nothing
                    End Try
                Else
                    MsgBox("Ya existe el código digitado para el comprobante fijo")
                End If

            End If
        End Sub

        Private Sub Search()

        End Sub

        Private Sub DeleteItem()

        End Sub

        Private Sub mCreateDataSet()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsSettlements = New DataSet

            dtDataTable = New DataTable("Settlements")

            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("FixedTransactionID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Description", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("MovementType", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("AccountID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("AccountCode", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("CostCenterID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("CostCenterCode", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("ThirdPartyID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("ThirdPartyName", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsSettlements.Tables.Add(dtDataTable)
            dtDataTable = Nothing
        End Sub

        Private Function ExistFixedTransaction(ByVal strCode As String) As Boolean
            Dim objFixedTransaction As New Transactions.clsFixedTransactions

            Try
                objFixedTransaction.UdlFileName = gstrBackOfficeUDLName

                objFixedTransaction.TravelAgencyID = gintTravelAgencyID
                objFixedTransaction.Code = strCode
                ExistFixedTransaction = objFixedTransaction.ExistFixedTransaction
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objFixedTransaction = Nothing
            End Try
        End Function

        Function ListCostCenters()
            Dim objCostCenters As CostCenters.clsCostCenters
            Dim dsCostCenter As DataSet

            If cboListCostCenters.Items.Count = 0 Then
                Try
                    objCostCenters = New CostCenters.clsCostCenters
                    dsCostCenter = New DataSet

                    objCostCenters.UdlFileName = gstrBackOfficeUDLName
                    objCostCenters.TravelAgencyID = gintTravelAgencyID
                    objCostCenters.Name = ""
                    objCostCenters.Code = ""

                    dsCostCenter = objCostCenters.List

                    Me.cboListCostCenters.Items.Clear()
                    Me.cboListCostCenters.DataSource = dsCostCenter.Tables(0)
                    Me.cboListCostCenters.DisplayMember = "Code"
                    Me.cboListCostCenters.ValueMember = "ID"

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objCostCenters = Nothing
                End Try
            End If
        End Function

        Function ListAccountingDocuments()
            Dim objAccountingDocuments As AccountingDocuments.AccountingDocuments
            Dim dsAccountingDocuments As DataSet

            If cboListAccountingDocuments.Items.Count = 0 Then
                Try
                    objAccountingDocuments = New AccountingDocuments.AccountingDocuments
                    dsAccountingDocuments = New DataSet

                    objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
                    objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
                    objAccountingDocuments.TransactionID = 0

                    dsAccountingDocuments = objAccountingDocuments.List

                    Me.cboListAccountingDocuments.Items.Clear()

                    Me.cboListAccountingDocuments.DataSource = dsAccountingDocuments.Tables(0)
                    Me.cboListAccountingDocuments.DisplayMember = "Name"
                    Me.cboListAccountingDocuments.ValueMember = "ID"

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    dsAccountingDocuments = Nothing
                    objAccountingDocuments = Nothing
                End Try
            End If
        End Function

        Private Sub frmFixedTransactions_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            gTlbSaveToolBarState(Me.Name)

            Call ListGrilla()
        End Sub

        Private Sub grdSettlements_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdSettlements.DoubleClick

            If IsDBNull(Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 2)) Then
                Me.txtDescriptionFixedDetail.Text = ""
            Else
                Me.txtDescriptionFixedDetail.Text = Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 2)
            End If

            If Not IsDBNull(Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 3)) Then
                If Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 3) = "D" Then
                    Me.optDebitMovement.Checked = True

                ElseIf Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 3) = "C" Then
                    Me.optCreditMovement.Checked = True
                End If
            End If

            If IsDBNull(Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 5)) Then
                mintAccountID = 0
                Me.txtAccount.Text = ""
            Else
                mintAccountID = Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 4)
                Me.txtAccount.Text = Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 5)
            End If

            If Not IsDBNull(Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 7)) Then
                Me.cboListCostCenters.SelectedValue = Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 6)
            End If

            If Not IsDBNull(Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 9)) Then
                mintThirdPartyID = Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 8)
                Me.txtThirdPartyName.Text = Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 9)
            End If
            mblnEdit = True
        End Sub

        Private Sub cmdAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddSettlement.Click
            Dim objRow As DataRow

            If mValidateSettlements() = True Then

                If ValidateExistAccountCode(txtAccount.Text) = True Then
                    If mblnEdit = True Then
                        Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 2) = Me.txtDescriptionFixedDetail.Text

                        If Me.optDebitMovement.Checked = True Then
                            Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 3) = "D"
                        ElseIf Me.optCreditMovement.Checked = True Then
                            Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 3) = "C"
                        End If

                        Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 4) = mintAccountID
                        Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 5) = Me.txtAccount.Text

                        Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 6) = IIf(Me.cboListCostCenters.SelectedValue = 0, 0, Me.cboListCostCenters.SelectedValue)
                        Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 7) = IIf(Me.cboListCostCenters.SelectedValue = 0, "", Me.cboListCostCenters.Text)

                        Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 8) = mintThirdPartyID
                        Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 9) = Me.txtThirdPartyName.Text

                    Else
                        objRow = mdsSettlements.Tables("Settlements").NewRow
                        objRow("ID") = 0
                        objRow("FixedTransactionID") = mintFixedTransactionID
                        objRow("Description") = Me.txtDescriptionFixedDetail.Text
                        If Me.optDebitMovement.Checked = True Then
                            objRow("MovementType") = "D"

                        Else
                            objRow("MovementType") = "C"
                        End If

                        objRow("AccountID") = mintAccountID
                        objRow("CostCenterID") = IIf(Me.cboListCostCenters.SelectedValue = 0, 0, Me.cboListCostCenters.SelectedValue)
                        objRow("ThirdPartyID") = mintThirdPartyID
                        objRow("AccountCode") = Me.txtAccount.Text
                        objRow("CostCenterCode") = IIf(Me.cboListCostCenters.SelectedValue = 0, "", Me.cboListCostCenters.Text)
                        objRow("ThirdPartyName") = Me.txtThirdPartyName.Text

                        mdsSettlements.Tables("Settlements").Rows.Add(objRow)
                    End If

                    'txtDescriptionFixedDetail.Text = ""
                    optDebitMovement.Checked = False
                    optCreditMovement.Checked = False
                    txtAccount.Text = ""
                    cboListCostCenters.SelectedValue = 0
                    txtThirdPartyName.Text = ""
                End If

            End If
            mblnEdit = False
        End Sub

        Private Sub cmdGetAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdGetAccount.Click
            Dim objAccountSearch As New frmAccountsSearch
            Dim objAccount As Accounts.clsAccounts

            gTlbSaveToolBarState(Me.Name)

            objAccountSearch.ShowDialog()

            If objAccountSearch.OK = True Then
                objAccount = objAccountSearch.Account

                mintAccountID = objAccount.ID

                If objAccount.CostCenter = True Then
                    Me.lblCostCenter.Visible = True
                    Me.cboListCostCenters.Visible = True
                    mblnCcostos = True
                    Call ListCostCenters()

                ElseIf objAccount.CostCenter = False Then
                    Me.lblCostCenter.Visible = False
                    Me.cboListCostCenters.Visible = False
                    mblnCcostos = False
                End If

                If objAccount.ThirdParty = True Then
                    mblnTerceros = True
                    Me.lblThirdParty.Visible = True
                    Me.txtThirdPartyName.Visible = True
                    Me.cmdGetThirdParty.Visible = True

                ElseIf objAccount.ThirdParty = False Then
                    mblnTerceros = False
                    Me.lblThirdParty.Visible = False
                    Me.txtThirdPartyName.Visible = False
                    Me.cmdGetThirdParty.Visible = False
                End If

                Me.txtAccount.Text = objAccount.AccountCode
            End If

            objAccount = Nothing
            objAccountSearch = Nothing

            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub cmdGetThirdParty_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdGetThirdParty.Click
            Dim objThirdPartySearch As New frmCustomerSearch
            Dim objThirdParty As ThirdParties.clsThirdParties

            gTlbSaveToolBarState(Me.Name)

            objThirdPartySearch.ShowDialog()

            If objThirdPartySearch.OK = True Then
                objThirdPartySearch.ThirdPartyTypeID = 0
                objThirdParty = objThirdPartySearch.ThridParty

                mintThirdPartyID = objThirdParty.ID
                Me.txtThirdPartyName.Text = objThirdParty.FirstName & " " & objThirdParty.LastName
            End If

            objThirdParty = Nothing
            objThirdPartySearch = Nothing

            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Function GetTransactionID(ByVal intDocumentID As Integer) As Integer
            Dim objAccountingDocuments As AccountingDocuments.AccountingDocuments

            Try
                objAccountingDocuments = New AccountingDocuments.AccountingDocuments

                objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
                objAccountingDocuments.ID = intDocumentID
                objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

                objAccountingDocuments.Load()

                GetTransactionID = objAccountingDocuments.TransactionID

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAccountingDocuments = Nothing
            End Try
        End Function
        Function ValidateExistAccountCode(ByVal strCode As String) As Boolean
            Dim objAccounts As New Accounts.clsAccounts

            ValidateExistAccountCode = False

            objAccounts.UdlFileName = gstrBackOfficeUDLName
            objAccounts.ID = 0

            objAccounts.TravelAgencyID = gintTravelAgencyID
            objAccounts.AccountClass = Mid(strCode, 1, 1)
            objAccounts.AccountGroup = Mid(strCode, 2, 1)
            objAccounts.AccountGreater = Mid(strCode, 3, 2)
            objAccounts.SubAccount = Mid(strCode, 5, 2)
            objAccounts.AuxiliarAccount = Mid(strCode, 7, 44)

            ValidateExistAccountCode = objAccounts.ValidateExistAccountSinInactivo()

            objAccounts = Nothing
        End Function

        Private Sub txtAccount_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAccount.Leave
            If Len(txtAccount.Text) > 0 Then
                If ValidateExistAccountCode(txtAccount.Text) = False Then
                    cmdGetAccount_Click(sender, e)
                Else
                    Call mAccount(txtAccount.Text)
                End If
            Else
                Call cmdGetAccount_Click(sender, e)
            End If
        End Sub

        Private Sub tabListDetail_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tabListDetail.SelectedIndexChanged
            If Me.tabListDetail.SelectedTab Is Me.tabDetail Then
                If Me.grdList.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Sub mAccount(ByVal strCode As String)
            Dim objAccounts As New Accounts.clsAccounts


            With objAccounts
                .UdlFileName = gstrBackOfficeUDLName
                .ID = 0
                .TravelAgencyID = gintTravelAgencyID
                .AccountCode = strCode
                .Load()

                mintAccountID = .ID

                If .CostCenter = True Then
                    Me.lblCostCenter.Visible = True
                    Me.cboListCostCenters.Visible = True
                    mblnCcostos = True
                    Call ListCostCenters()

                ElseIf .CostCenter = False Then
                    Me.lblCostCenter.Visible = False
                    Me.cboListCostCenters.Visible = False
                    mblnCcostos = False
                End If

                If .ThirdParty = True Then
                    mblnTerceros = True
                    Me.lblThirdParty.Visible = True
                    Me.txtThirdPartyName.Visible = True
                    Me.cmdGetThirdParty.Visible = True
                ElseIf .ThirdParty = False Then
                    mblnTerceros = False
                    Me.lblThirdParty.Visible = False
                    Me.txtThirdPartyName.Visible = False
                    Me.cmdGetThirdParty.Visible = False
                End If

            End With
            objAccounts = Nothing
        End Sub
        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.txtCode.Text) = 0 Then
                MessageBox.Show("Por favor digite el código de la transacción ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Return False

                Exit Function
            End If

            If Len(Me.txtDescriptionFixedTransaction.Text) = 0 Then
                MessageBox.Show("Por favor digite la descripción de la transacción ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Return False

                Exit Function
            End If

            If Me.cboListAccountingDocuments.SelectedValue = Nothing Then
                MessageBox.Show("Por favor seleccione un Documento de la lista", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Return False

                Exit Function
            End If

            If mdsSettlements.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("Por favor ingrese los asientos contables de la transacción", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function

            End If

        End Function
        Private Function mValidateSettlements() As Boolean

            mValidateSettlements = True

            If Len(Me.txtDescriptionFixedDetail.Text) = 0 Then
                MessageBox.Show("Por favor digite la descripción del asiento ", "Descripción!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Return False

                Exit Function
            End If

            If Len(Me.txtAccount.Text) = 0 Then
                MessageBox.Show("Por favor seleccione la cuenta contable", "Cuenta Contable!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Return False

                Exit Function
            End If

            If Me.cboListCostCenters.SelectedValue = Nothing And mblnCcostos = True Then
                MessageBox.Show("Por favor seleccione un centro de costo de la lista", "Centro de Costo!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Return False

                Exit Function
            End If

            If mblnTerceros = True Then
                If Len(Me.txtThirdPartyName.Text) = 0 Then
                    MessageBox.Show("Por favor seleccione el Tercero", "Terceros!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    Return False

                    Exit Function
                End If
            End If

        End Function

    End Class
End Namespace

