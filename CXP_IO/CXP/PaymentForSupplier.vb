
Imports BackOffice.Backoffice

Imports System.Windows.Forms
Imports Treasury_IO.Treasury_IO

Namespace CXP_IO
    Public Class frmPaymentForSupplier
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdSave As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents lblSupplierName As System.Windows.Forms.Label
        Friend WithEvents txtSupplierCode As System.Windows.Forms.TextBox
        Friend WithEvents lblSupplier As System.Windows.Forms.Label
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents lblTotal As System.Windows.Forms.Label
        Friend WithEvents btnBills As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents lblStock As System.Windows.Forms.Label
        Friend WithEvents cboListStockCheck As System.Windows.Forms.ComboBox
        Friend WithEvents cboListTreasuryAccounts As System.Windows.Forms.ComboBox
        Friend WithEvents lblTreasury As System.Windows.Forms.Label
        Friend WithEvents dtGridInvoice As System.Windows.Forms.DataGrid
        Friend WithEvents txtTotalBills As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents optCheck As System.Windows.Forms.RadioButton
        Friend WithEvents optChash As System.Windows.Forms.RadioButton
        Friend WithEvents lblBalance As System.Windows.Forms.Label
        Friend WithEvents txtSaldo As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPaymentForSupplier))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox
            Me.GroupBox4 = New System.Windows.Forms.GroupBox
            Me.lblBalance = New System.Windows.Forms.Label
            Me.txtSaldo = New System.Windows.Forms.TextBox
            Me.optCheck = New System.Windows.Forms.RadioButton
            Me.optChash = New System.Windows.Forms.RadioButton
            Me.lblStock = New System.Windows.Forms.Label
            Me.cboListStockCheck = New System.Windows.Forms.ComboBox
            Me.cboListTreasuryAccounts = New System.Windows.Forms.ComboBox
            Me.lblTreasury = New System.Windows.Forms.Label
            Me.GroupBox3 = New System.Windows.Forms.GroupBox
            Me.btnBills = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.lblTotal = New System.Windows.Forms.Label
            Me.txtTotalBills = New System.Windows.Forms.TextBox
            Me.dtGridInvoice = New System.Windows.Forms.DataGrid
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn
            Me.GroupBox2 = New System.Windows.Forms.GroupBox
            Me.lblSupplierName = New System.Windows.Forms.Label
            Me.txtSupplierCode = New System.Windows.Forms.TextBox
            Me.lblSupplier = New System.Windows.Forms.Label
            Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.cmdSave = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox4.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox2.SuspendLayout()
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
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.GroupBox4)
            Me.GroupBox1.Controls.Add(Me.GroupBox3)
            Me.GroupBox1.Controls.Add(Me.GroupBox2)
            Me.GroupBox1.Controls.Add(Me.cmdClose)
            Me.GroupBox1.Controls.Add(Me.cmdSave)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 52)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(496, 447)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'GroupBox4
            '
            Me.GroupBox4.Controls.Add(Me.lblBalance)
            Me.GroupBox4.Controls.Add(Me.txtSaldo)
            Me.GroupBox4.Controls.Add(Me.optCheck)
            Me.GroupBox4.Controls.Add(Me.optChash)
            Me.GroupBox4.Controls.Add(Me.lblStock)
            Me.GroupBox4.Controls.Add(Me.cboListStockCheck)
            Me.GroupBox4.Controls.Add(Me.cboListTreasuryAccounts)
            Me.GroupBox4.Controls.Add(Me.lblTreasury)
            Me.GroupBox4.Location = New System.Drawing.Point(8, 267)
            Me.GroupBox4.Name = "GroupBox4"
            Me.GroupBox4.Size = New System.Drawing.Size(480, 136)
            Me.GroupBox4.TabIndex = 2
            Me.GroupBox4.TabStop = False
            '
            'lblBalance
            '
            Me.lblBalance.AutoSize = True
            Me.lblBalance.Location = New System.Drawing.Point(18, 97)
            Me.lblBalance.Name = "lblBalance"
            Me.lblBalance.Size = New System.Drawing.Size(37, 13)
            Me.lblBalance.TabIndex = 3011
            Me.lblBalance.Text = "Saldo:"
            '
            'txtSaldo
            '
            Me.txtSaldo.Enabled = False
            Me.txtSaldo.Location = New System.Drawing.Point(80, 94)
            Me.txtSaldo.MaxLength = 20
            Me.txtSaldo.Name = "txtSaldo"
            Me.txtSaldo.Size = New System.Drawing.Size(184, 20)
            Me.txtSaldo.TabIndex = 3010
            Me.txtSaldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'optCheck
            '
            Me.optCheck.Location = New System.Drawing.Point(80, 10)
            Me.optCheck.Name = "optCheck"
            Me.optCheck.Size = New System.Drawing.Size(80, 24)
            Me.optCheck.TabIndex = 3008
            Me.optCheck.Text = "Cheque"
            '
            'optChash
            '
            Me.optChash.Location = New System.Drawing.Point(177, 10)
            Me.optChash.Name = "optChash"
            Me.optChash.Size = New System.Drawing.Size(69, 24)
            Me.optChash.TabIndex = 3009
            Me.optChash.Text = "Efectivo"
            '
            'lblStock
            '
            Me.lblStock.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblStock.AutoSize = True
            Me.lblStock.Location = New System.Drawing.Point(18, 70)
            Me.lblStock.Name = "lblStock"
            Me.lblStock.Size = New System.Drawing.Size(53, 13)
            Me.lblStock.TabIndex = 13
            Me.lblStock.Text = "Chequera"
            '
            'cboListStockCheck
            '
            Me.cboListStockCheck.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboListStockCheck.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListStockCheck.Location = New System.Drawing.Point(80, 67)
            Me.cboListStockCheck.Name = "cboListStockCheck"
            Me.cboListStockCheck.Size = New System.Drawing.Size(184, 21)
            Me.cboListStockCheck.TabIndex = 12
            '
            'cboListTreasuryAccounts
            '
            Me.cboListTreasuryAccounts.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboListTreasuryAccounts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTreasuryAccounts.Location = New System.Drawing.Point(80, 40)
            Me.cboListTreasuryAccounts.Name = "cboListTreasuryAccounts"
            Me.cboListTreasuryAccounts.Size = New System.Drawing.Size(184, 21)
            Me.cboListTreasuryAccounts.TabIndex = 11
            '
            'lblTreasury
            '
            Me.lblTreasury.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblTreasury.AutoSize = True
            Me.lblTreasury.Location = New System.Drawing.Point(18, 43)
            Me.lblTreasury.Name = "lblTreasury"
            Me.lblTreasury.Size = New System.Drawing.Size(41, 13)
            Me.lblTreasury.TabIndex = 10
            Me.lblTreasury.Text = "Cuenta"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.btnBills)
            Me.GroupBox3.Controls.Add(Me.lblTotal)
            Me.GroupBox3.Controls.Add(Me.txtTotalBills)
            Me.GroupBox3.Controls.Add(Me.dtGridInvoice)
            Me.GroupBox3.Location = New System.Drawing.Point(8, 56)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(480, 210)
            Me.GroupBox3.TabIndex = 1
            Me.GroupBox3.TabStop = False
            '
            'btnBills
            '
            Me.btnBills.Location = New System.Drawing.Point(97, 178)
            Me.btnBills.Name = "btnBills"
            Me.btnBills.Size = New System.Drawing.Size(118, 23)
            Me.btnBills.TabIndex = 70
            Me.btnBills.Text = "Agregar Facturas"
            '
            'lblTotal
            '
            Me.lblTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblTotal.AutoSize = True
            Me.lblTotal.Location = New System.Drawing.Point(227, 183)
            Me.lblTotal.Name = "lblTotal"
            Me.lblTotal.Size = New System.Drawing.Size(71, 13)
            Me.lblTotal.TabIndex = 7
            Me.lblTotal.Text = "Total a Pagar"
            '
            'txtTotalBills
            '
            Me.txtTotalBills.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtTotalBills.Enabled = False
            Me.txtTotalBills.Location = New System.Drawing.Point(304, 180)
            Me.txtTotalBills.Name = "txtTotalBills"
            Me.txtTotalBills.Size = New System.Drawing.Size(168, 20)
            Me.txtTotalBills.TabIndex = 6
            Me.txtTotalBills.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'dtGridInvoice
            '
            Me.dtGridInvoice.DataMember = ""
            Me.dtGridInvoice.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtGridInvoice.Location = New System.Drawing.Point(8, 16)
            Me.dtGridInvoice.Name = "dtGridInvoice"
            Me.dtGridInvoice.ReadOnly = True
            Me.dtGridInvoice.Size = New System.Drawing.Size(464, 152)
            Me.dtGridInvoice.TabIndex = 4
            Me.dtGridInvoice.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtGridInvoice
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Factura"
            Me.DataGridTextBoxColumn1.Width = 85
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Valor Aplicado"
            Me.DataGridTextBoxColumn3.Width = 150
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.lblSupplierName)
            Me.GroupBox2.Controls.Add(Me.txtSupplierCode)
            Me.GroupBox2.Controls.Add(Me.lblSupplier)
            Me.GroupBox2.Controls.Add(Me.cmdSearchSupplier)
            Me.GroupBox2.Location = New System.Drawing.Point(8, 8)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(480, 48)
            Me.GroupBox2.TabIndex = 0
            Me.GroupBox2.TabStop = False
            '
            'lblSupplierName
            '
            Me.lblSupplierName.AutoSize = True
            Me.lblSupplierName.Location = New System.Drawing.Point(160, 16)
            Me.lblSupplierName.Name = "lblSupplierName"
            Me.lblSupplierName.Size = New System.Drawing.Size(0, 13)
            Me.lblSupplierName.TabIndex = 27
            '
            'txtSupplierCode
            '
            Me.txtSupplierCode.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtSupplierCode.Location = New System.Drawing.Point(80, 21)
            Me.txtSupplierCode.Name = "txtSupplierCode"
            Me.txtSupplierCode.Size = New System.Drawing.Size(50, 20)
            Me.txtSupplierCode.TabIndex = 25
            '
            'lblSupplier
            '
            Me.lblSupplier.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblSupplier.AutoSize = True
            Me.lblSupplier.Location = New System.Drawing.Point(18, 24)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(59, 13)
            Me.lblSupplier.TabIndex = 26
            Me.lblSupplier.Text = "Proveedor:"
            '
            'cmdSearchSupplier
            '
            Me.cmdSearchSupplier.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdSearchSupplier.Location = New System.Drawing.Point(136, 19)
            Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
            Me.cmdSearchSupplier.Size = New System.Drawing.Size(24, 23)
            Me.cmdSearchSupplier.TabIndex = 24
            Me.cmdSearchSupplier.Text = "..."
            '
            'cmdClose
            '
            Me.cmdClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdClose.Location = New System.Drawing.Point(413, 417)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(75, 24)
            Me.cmdClose.TabIndex = 4
            Me.cmdClose.Text = "Cancelar"
            '
            'cmdSave
            '
            Me.cmdSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdSave.Location = New System.Drawing.Point(332, 417)
            Me.cmdSave.Name = "cmdSave"
            Me.cmdSave.Size = New System.Drawing.Size(75, 24)
            Me.cmdSave.TabIndex = 3
            Me.cmdSave.Text = "Aceptar"
            '
            'frmPaymentForSupplier
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(501, 500)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmPaymentForSupplier"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Pago a Proveedores"
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox4.ResumeLayout(False)
            Me.GroupBox4.PerformLayout()
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox3.PerformLayout()
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Private mintSupplierID As Integer
        Private mintThirdPartyID As Integer
        Private mblnValidate As Boolean
        '******Sumas*****************
        Private mdecTotalBills As Decimal = 0.0
        Private mdecTotalBilling As Decimal = 0.0
        '****Datasets****
        Private mdsInvoice As DataSet
        Private mdsPayment As DataSet
        Private mdsPaymentForSupplier As DataSet

        Dim mArrCheckNumber(1) As Object
        Private mintInitialCheck As Integer = 0
        Private mintFinalCheck As Integer = 0
#End Region

        Private Sub frmPaymentForSupplier_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)

            Call CreateDataBaseInvoice()

            Call mListTreasuryAccounts()

            mArrCheckNumber(0) = 0
            mArrCheckNumber(1) = 1
        End Sub

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            Me.Close()
        End Sub

        Private Sub mListTreasuryAccounts()
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                RemoveHandler cboListTreasuryAccounts.SelectedValueChanged, AddressOf cboListTreasuryAccounts_SelectedIndexChanged

                dsDataSet = objTreasury.ListNumberAndBank(True)
                Me.cboListTreasuryAccounts.DataSource = dsDataSet.Tables(0)
                Me.cboListTreasuryAccounts.DisplayMember = "BankAndNumber"
                Me.cboListTreasuryAccounts.ValueMember = "BankIDAndNumber"

                AddHandler cboListTreasuryAccounts.SelectedValueChanged, AddressOf cboListTreasuryAccounts_SelectedIndexChanged
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Sub

        Private Function ReturnAccountNumber(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intLen = Len(strString)
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, intPos + 1, intLen - intPos)
            Return strBankID
        End Function

        Private Sub mLoadStock(ByVal strTreasuryAccounts As String, ByVal intBanckID As Integer)
            Dim objStockCheck As New Checks.clsCheckStock
            Dim dsStockCheck As DataSet

            Try
                With objStockCheck
                    .UdlFileName = gstrBackOfficeUDLName
                    .AccountNumber = "%" & strTreasuryAccounts & "%"
                    .BankID = intBanckID
                    .AgencyBranchID = gintTravelAgencyBranchID
                    dsStockCheck = .List()
                End With

                Me.cboListStockCheck.DataSource = Nothing
                Me.cboListStockCheck.Items.Clear()
                Me.cboListStockCheck.DataSource = dsStockCheck.Tables(0)
                Me.cboListStockCheck.DisplayMember = "CheckNumber"
                Me.cboListStockCheck.ValueMember = "ID"
                Me.cboListStockCheck.Enabled = True
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objStockCheck = Nothing
                dsStockCheck = Nothing
            End Try
        End Sub

        Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click
            Dim objCxp As New CXP.clsPaymentForSupplier
            Dim intIndex As Integer
            Dim objrow As DataRow

            Call mCreateDataSet()

            For intIndex = 0 To mdsPayment.Tables(0).Rows.Count - 1
                If mdsPayment.Tables(0).Rows(intIndex).Item("CheckToPay") = True Then
                    objrow = mdsPaymentForSupplier.Tables("PaymentForSupplier").NewRow
                    objrow("ID") = 0
                    objrow("InvoiceNumber") = mdsPayment.Tables(0).Rows(intIndex).Item("InvoiceNumber")
                    objrow("AccountingDocumentId") = 5
                    objrow("[Value]") = mdsPayment.Tables(0).Rows(intIndex).Item("PayValue")
                    objrow("DateMovement") = Now
                    objrow("DocumentNumber") = 0
                    objrow("CoinIATACode") = mdsPayment.Tables(0).Rows(intIndex).Item("CoinIATACode")
                    objrow("TravelAgyBranchId") = gintTravelAgencyBranchID
                    objrow("InvoiceId") = mdsPayment.Tables(0).Rows(intIndex).Item("InvoiceId")
                    objrow("Operator") = "-"

                    mdsPaymentForSupplier.Tables("PaymentForSupplier").Rows.Add(objrow)
                End If
            Next

            Try
                With objCxp
                    .UdlFileName = gstrBackOfficeUDLName
                    .CompanyID = gintCompanyID
                    .ThirdPartyID = mintThirdPartyID
                    .TotalAmount = CType(Me.txtTotalBills.Text, Decimal)
                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    .TravelAgencyID = gintTravelAgencyID
                    .ThirdPartyName = Me.lblSupplierName.Text
                    .BankID = Me.cboListTreasuryAccounts.SelectedValue
                    .StockChekID = Me.cboListStockCheck.SelectedValue
                    .TreasuryAccount = ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)
                    .SupplierPayment = mdsPaymentForSupplier

                    .Save(gstrUsuario)
                End With

                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                Call gTlbSaveToolBarState(Me.Name)
                Me.Close()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub mCreateDataSet()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsPaymentForSupplier = New DataSet

            dtDataTable = New DataTable("PaymentForSupplier")

            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("InvoiceNumber", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("AccountingDocumentId", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("DateMovement", System.Type.GetType("System.DateTime"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("[Value]", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("CoinIATACode", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("TravelAgyBranchId", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("InvoiceId", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Operator", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsPaymentForSupplier.Tables.Add(dtDataTable)

            dtDataTable = Nothing
            dcDataColumn = Nothing
        End Sub

        Private Sub frmPaymentForSupplier_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmPaymentForSupplier_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub

        Private Sub btnBills_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBills.Click
            If mintThirdPartyID > 0 Then
                Dim objNewForm As New frmSupplierBills
                objNewForm.Invoice = mdsInvoice
                objNewForm.CustomerName = Me.lblSupplierName.Text
                objNewForm.ThirdPartyID = mintThirdPartyID
                objNewForm.Customerid = mintSupplierID
                objNewForm.ShowDialog()
                mdsInvoice = objNewForm.Invoice
                Call ListBillsToPay()
                mdecTotalBilling = objNewForm.TotalBilling
                txtTotalBills.Text = Format(mdecTotalBilling, "###,###,##0.00")
                objNewForm = Nothing
            Else
                MsgBox("¡Debe seleccionar un Proveedor!")
            End If
        End Sub

        Private Sub ListBillsToPay(Optional ByVal strName As String = "")
            Dim dsDataSet As New DataSet

            If mintThirdPartyID > 0 Then
                If IsNothing(mdsInvoice) = False Then
                    dtGridInvoice.DataSource = mdsInvoice.Tables(0)
                    dtGridInvoice.TableStyles(0).MappingName = mdsInvoice.Tables(0).TableName
                    dtGridInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
                    dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
                    dtGridInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "ValorAplicado"
                End If
            End If
        End Sub

        Private Sub cmdSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSupplier.Click
            Dim objfrmSearchCustomer As New frmCustomerSearch
            objfrmSearchCustomer.SearchName = "Proveedores"
            objfrmSearchCustomer.ThirdPartyTypeID = 2
            objfrmSearchCustomer.LastName = False
            objfrmSearchCustomer.ShowDialog()

            mintSupplierID = objfrmSearchCustomer.SupplierID
            mintThirdPartyID = objfrmSearchCustomer.Supplier.ThirdPartyID
            Me.lblSupplierName.Text = objfrmSearchCustomer.ThirdPartyName
            Me.txtSupplierCode.Text = objfrmSearchCustomer.Supplier.AmadeusIataCode

            objfrmSearchCustomer = Nothing
        End Sub

        Private Sub txtSupplierCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSupplierCode.LostFocus
            Dim objSupplier As New Suppliers.clsSuppliers

            Try
                If Len(Me.txtSupplierCode.Text) > 0 Then
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .AmadeusIataCode = Me.txtSupplierCode.Text
                        .LoadIataCode()

                        If Not IsDBNull(.ThirdParty.FirstName) Then
                            Me.lblSupplierName.Text = .ThirdParty.FirstName
                            mintSupplierID = .ID
                            mintThirdPartyID = .ThirdPartyID
                        Else
                            Call cmdSearchSupplier_Click(sender, e)
                        End If
                    End With
                Else
                    Call cmdSearchSupplier_Click(sender, e)
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub CreateDataBaseInvoice()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsInvoice = New DataSet

            dtDataTable = New DataTable("Invoices")

            dcDataColumn = New DataColumn("InvoiceNumber", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("BalanceValue", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("ValorAplicado", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("InvoiceID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("SupplierID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("CoinIATACode", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsInvoice.Tables.Add(dtDataTable)

            dtDataTable = Nothing
            dcDataColumn = Nothing
        End Sub

        Private Sub cboListTreasuryAccounts_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboListTreasuryAccounts.SelectedIndexChanged
            Try
                If Me.optCheck.Checked = True Then
                    Me.cboListStockCheck.Enabled = True
                    Call mLoadStock(ReturnAccountNumber(Me.cboListTreasuryAccounts.Text), ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue))
                Else
                    Me.cboListStockCheck.Enabled = False
                End If
            Catch ex As Exception
            End Try
            Me.txtSaldo.Text = Format(VerifyAccountBalance(ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue), ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)), "###,###,###.00")
        End Sub

        Private Sub optCheck_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optCheck.CheckedChanged
            If optCheck.Checked = True Then
                Call mLoadStock(ReturnAccountNumber(Me.cboListTreasuryAccounts.Text), ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue))
                If Me.cboListStockCheck.Enabled = True Then
                    If Me.cboListStockCheck.Items.Count > 0 Then
                        Me.cboListStockCheck.SelectedIndex = 0
                        Call CheckStates()
                    End If
                End If
            Else
                Me.cboListStockCheck.Enabled = False
            End If
        End Sub

        Private Sub CheckStates()
            mArrCheckNumber(0) = mArrCheckNumber(1)
            mArrCheckNumber(1) = Me.cboListStockCheck.SelectedValue

            If mArrCheckNumber(0) > 0 Then
                Call UpDateCheckState(mArrCheckNumber(0), 1)
            End If

            Call UpDateCheckState(Me.cboListStockCheck.SelectedValue, 4)
        End Sub

        Private Function VerifyAccountBalance(ByVal IntBankID As Integer, ByVal strAccount As String) As Decimal
            Dim objListTreasuryAccounts As TreasuryAccounts.clsTreasuryAccounts

            Try
                objListTreasuryAccounts = New TreasuryAccounts.clsTreasuryAccounts

                With objListTreasuryAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .Number = strAccount
                    .BankID = IntBankID
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .Load()
                End With

                Return objListTreasuryAccounts.Balance

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListTreasuryAccounts = Nothing
            End Try
        End Function

        Function ReturnBankID(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, 1, intPos - 1)
            Return strBankID
        End Function

        Private Sub UpDateCheckState(ByVal intID As Integer, ByVal intStateID As Integer)
            Dim objStockCheck As New Checks.clsCheckStock
            Dim dsStockCheck As DataSet

            Try
                With objStockCheck
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = intID
                    .StateID = intStateID
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .UpDateCheckState()
                End With
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End Sub

        Private Sub optChash_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optChash.CheckedChanged
            If optChash.Checked = True Then
                Call UpDateCheckState(Me.cboListStockCheck.SelectedValue, 1)
                Me.cboListStockCheck.Enabled = False
            End If
        End Sub
    End Class

End Namespace
