Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports Treasury_IO.Treasury_IO

Namespace CXP_IO
    Public Class frmCXPProducts
        Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents btnSaveNote As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents gbTaxes As System.Windows.Forms.GroupBox
        Friend WithEvents txtFare As System.Windows.Forms.TextBox
        Friend WithEvents lblFare As System.Windows.Forms.Label
        Friend WithEvents lblTotal As System.Windows.Forms.Label
        Friend WithEvents txtTotal As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cboProducts As System.Windows.Forms.ComboBox
        Friend WithEvents lblProducts As System.Windows.Forms.Label
        Friend WithEvents grdTaxes As System.Windows.Forms.DataGrid
        Friend WithEvents cboListSign As System.Windows.Forms.ComboBox
        Friend WithEvents cmdRemoveTax As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label10 As System.Windows.Forms.Label
        Friend WithEvents txtNet As System.Windows.Forms.TextBox
        Friend WithEvents lblPerc As System.Windows.Forms.Label
        Friend WithEvents txtPerc As System.Windows.Forms.TextBox
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents cmdAddTax As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtTaxValue As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents cboListTaxes As System.Windows.Forms.ComboBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.btnSaveNote = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.gbTaxes = New System.Windows.Forms.GroupBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cboListTaxes = New System.Windows.Forms.ComboBox()
            Me.grdTaxes = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cboListSign = New System.Windows.Forms.ComboBox()
            Me.cmdRemoveTax = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.txtNet = New System.Windows.Forms.TextBox()
            Me.lblPerc = New IntegraMenuUserC.uscLabel()
            Me.txtPerc = New System.Windows.Forms.TextBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.cmdAddTax = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtTaxValue = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtFare = New System.Windows.Forms.TextBox()
            Me.lblFare = New IntegraMenuUserC.uscLabel()
            Me.lblTotal = New IntegraMenuUserC.uscLabel()
            Me.txtTotal = New System.Windows.Forms.TextBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cboProducts = New System.Windows.Forms.ComboBox()
            Me.lblProducts = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2.SuspendLayout()
            Me.gbTaxes.SuspendLayout()
            CType(Me.grdTaxes, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'btnSaveNote
            '
            Me.btnSaveNote.Location = New System.Drawing.Point(300, 425)
            Me.btnSaveNote.Name = "btnSaveNote"
            Me.btnSaveNote.Size = New System.Drawing.Size(77, 26)
            Me.btnSaveNote.TabIndex = 8
            Me.btnSaveNote.Text = "Aceptar"
            '
            'cmdClose
            '
            Me.cmdClose.Location = New System.Drawing.Point(384, 425)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(77, 26)
            Me.cmdClose.TabIndex = 18
            Me.cmdClose.Text = "Cancelar"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.gbTaxes)
            Me.GroupBox2.Controls.Add(Me.txtFare)
            Me.GroupBox2.Controls.Add(Me.lblFare)
            Me.GroupBox2.Controls.Add(Me.lblTotal)
            Me.GroupBox2.Controls.Add(Me.txtTotal)
            Me.GroupBox2.Location = New System.Drawing.Point(1, 58)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(469, 360)
            Me.GroupBox2.TabIndex = 25
            Me.GroupBox2.TabStop = False
            '
            'gbTaxes
            '
            Me.gbTaxes.Controls.Add(Me.Label1)
            Me.gbTaxes.Controls.Add(Me.cboListTaxes)
            Me.gbTaxes.Controls.Add(Me.grdTaxes)
            Me.gbTaxes.Controls.Add(Me.cboListSign)
            Me.gbTaxes.Controls.Add(Me.cmdRemoveTax)
            Me.gbTaxes.Controls.Add(Me.Label10)
            Me.gbTaxes.Controls.Add(Me.txtNet)
            Me.gbTaxes.Controls.Add(Me.lblPerc)
            Me.gbTaxes.Controls.Add(Me.txtPerc)
            Me.gbTaxes.Controls.Add(Me.Label8)
            Me.gbTaxes.Controls.Add(Me.cmdAddTax)
            Me.gbTaxes.Controls.Add(Me.txtTaxValue)
            Me.gbTaxes.Controls.Add(Me.Label2)
            Me.gbTaxes.Location = New System.Drawing.Point(7, 46)
            Me.gbTaxes.Name = "gbTaxes"
            Me.gbTaxes.Size = New System.Drawing.Size(455, 305)
            Me.gbTaxes.TabIndex = 31
            Me.gbTaxes.TabStop = False
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(13, 22)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(72, 17)
            Me.Label1.TabIndex = 66
            Me.Label1.Text = "Impuestos"
            '
            'cboListTaxes
            '
            Me.cboListTaxes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTaxes.Location = New System.Drawing.Point(86, 18)
            Me.cboListTaxes.Name = "cboListTaxes"
            Me.cboListTaxes.Size = New System.Drawing.Size(356, 24)
            Me.cboListTaxes.TabIndex = 65
            '
            'grdTaxes
            '
            Me.grdTaxes.DataMember = ""
            Me.grdTaxes.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdTaxes.Location = New System.Drawing.Point(4, 105)
            Me.grdTaxes.Name = "grdTaxes"
            Me.grdTaxes.Size = New System.Drawing.Size(448, 193)
            Me.grdTaxes.TabIndex = 64
            Me.grdTaxes.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdTaxes
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Impuesto"
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.Width = 50
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Valor"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.Width = 0
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.Width = 0
            '
            'cboListSign
            '
            Me.cboListSign.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListSign.Items.AddRange(New Object() {"+", "-"})
            Me.cboListSign.Location = New System.Drawing.Point(10, 74)
            Me.cboListSign.Name = "cboListSign"
            Me.cboListSign.Size = New System.Drawing.Size(38, 24)
            Me.cboListSign.TabIndex = 63
            '
            'cmdRemoveTax
            '
            Me.cmdRemoveTax.Location = New System.Drawing.Point(374, 74)
            Me.cmdRemoveTax.Name = "cmdRemoveTax"
            Me.cmdRemoveTax.Size = New System.Drawing.Size(68, 25)
            Me.cmdRemoveTax.TabIndex = 61
            Me.cmdRemoveTax.Text = "Eliminar"
            '
            'Label10
            '
            Me.Label10.Location = New System.Drawing.Point(58, 55)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(57, 19)
            Me.Label10.TabIndex = 60
            Me.Label10.Text = "Neto"
            '
            'txtNet
            '
            Me.txtNet.Location = New System.Drawing.Point(58, 74)
            Me.txtNet.MaxLength = 10
            Me.txtNet.Name = "txtNet"
            Me.txtNet.Size = New System.Drawing.Size(57, 22)
            Me.txtNet.TabIndex = 54
            '
            'lblPerc
            '
            Me.lblPerc.Location = New System.Drawing.Point(122, 55)
            Me.lblPerc.Name = "lblPerc"
            Me.lblPerc.Size = New System.Drawing.Size(20, 19)
            Me.lblPerc.TabIndex = 59
            Me.lblPerc.Text = "%"
            '
            'txtPerc
            '
            Me.txtPerc.Location = New System.Drawing.Point(125, 74)
            Me.txtPerc.MaxLength = 4
            Me.txtPerc.Name = "txtPerc"
            Me.txtPerc.Size = New System.Drawing.Size(48, 22)
            Me.txtPerc.TabIndex = 55
            '
            'Label8
            '
            Me.Label8.Location = New System.Drawing.Point(180, 55)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(67, 19)
            Me.Label8.TabIndex = 58
            Me.Label8.Text = "Valor"
            '
            'cmdAddTax
            '
            Me.cmdAddTax.Location = New System.Drawing.Point(301, 74)
            Me.cmdAddTax.Name = "cmdAddTax"
            Me.cmdAddTax.Size = New System.Drawing.Size(67, 25)
            Me.cmdAddTax.TabIndex = 57
            Me.cmdAddTax.Text = "Agregar"
            '
            'txtTaxValue
            '
            Me.txtTaxValue.Location = New System.Drawing.Point(182, 74)
            Me.txtTaxValue.MaxLength = 12
            Me.txtTaxValue.Name = "txtTaxValue"
            Me.txtTaxValue.Size = New System.Drawing.Size(112, 22)
            Me.txtTaxValue.TabIndex = 56
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(10, 55)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(57, 19)
            Me.Label2.TabIndex = 62
            Me.Label2.Text = "Signo"
            '
            'txtFare
            '
            Me.txtFare.Location = New System.Drawing.Point(77, 17)
            Me.txtFare.Name = "txtFare"
            Me.txtFare.Size = New System.Drawing.Size(153, 22)
            Me.txtFare.TabIndex = 4
            '
            'lblFare
            '
            Me.lblFare.Location = New System.Drawing.Point(19, 21)
            Me.lblFare.Name = "lblFare"
            Me.lblFare.Size = New System.Drawing.Size(58, 18)
            Me.lblFare.TabIndex = 4
            Me.lblFare.Text = "Tarifa:"
            '
            'lblTotal
            '
            Me.lblTotal.Location = New System.Drawing.Point(238, 21)
            Me.lblTotal.Name = "lblTotal"
            Me.lblTotal.Size = New System.Drawing.Size(43, 18)
            Me.lblTotal.TabIndex = 5
            Me.lblTotal.Text = "Total"
            '
            'txtTotal
            '
            Me.txtTotal.Location = New System.Drawing.Point(288, 17)
            Me.txtTotal.Name = "txtTotal"
            Me.txtTotal.ReadOnly = True
            Me.txtTotal.Size = New System.Drawing.Size(163, 22)
            Me.txtTotal.TabIndex = 5
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cboProducts)
            Me.GroupBox1.Controls.Add(Me.lblProducts)
            Me.GroupBox1.Location = New System.Drawing.Point(1, 1)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(469, 56)
            Me.GroupBox1.TabIndex = 24
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Producto"
            '
            'cboProducts
            '
            Me.cboProducts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboProducts.Location = New System.Drawing.Point(86, 21)
            Me.cboProducts.Name = "cboProducts"
            Me.cboProducts.Size = New System.Drawing.Size(365, 24)
            Me.cboProducts.TabIndex = 1
            '
            'lblProducts
            '
            Me.lblProducts.Location = New System.Drawing.Point(19, 24)
            Me.lblProducts.Name = "lblProducts"
            Me.lblProducts.Size = New System.Drawing.Size(87, 19)
            Me.lblProducts.TabIndex = 8
            Me.lblProducts.Text = "Producto:"
            '
            'frmCXPProducts
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(495, 476)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdClose)
            Me.Controls.Add(Me.btnSaveNote)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmCXPProducts"
            Me.Text = "Productos"
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.gbTaxes.ResumeLayout(False)
            Me.gbTaxes.PerformLayout()
            CType(Me.grdTaxes, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Private mintSupplierID As Integer
        Private mdsTaxes As DataSet
        Private mdsItems As DataSet
        Private mdsListTaxes As DataSet
        Private mdecTotal As Decimal
        Private mintSubProductID As Integer
        Private mblnOK As Boolean
#End Region

#Region "Properties"
        Public Property OK() As Boolean
            Get
                Return mblnOK
            End Get
            Set(ByVal Value As Boolean)
                mblnOK = Value
            End Set
        End Property

        Public Property SupplierID() As Integer
            Get
                Return mintSupplierID
            End Get
            Set(ByVal Value As Integer)
                mintSupplierID = Value
            End Set
        End Property

        Public Property dsTaxes() As DataSet
            Get
                Return mdsTaxes
            End Get
            Set(ByVal Value As DataSet)
                mdsTaxes = Value
            End Set
        End Property

        Public Property Items() As DataSet
            Get
                Return mdsItems
            End Get
            Set(ByVal Value As DataSet)
                mdsItems = Value
            End Set
        End Property

        Public Property Total() As Decimal
            Get
                Return mdecTotal
            End Get
            Set(ByVal Value As Decimal)
                mdecTotal = Value
            End Set
        End Property
#End Region

        Private Sub frmAfectaFacturas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbDeActivateNavigation()

            'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)

            Call mListSubProducts()
        End Sub

        Public Function mListSubProducts()
            Dim objProducts As New Products.clsProducts
            Dim dsProducts As DataSet

            Try
                RemoveHandler cboProducts.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged
                With objProducts
                    .UdlFileName = gstrBackOfficeUDLName
                    .Description = "%"
                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    dsProducts = .List
                End With
                Dim dv As New DataView(dsProducts.Tables(0), "productTypeId=14", "", DataViewRowState.CurrentRows)

                cboProducts.DataSource = dv
                cboProducts.DisplayMember = "Description"
                cboProducts.ValueMember = "ID"
                AddHandler cboProducts.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objProducts = Nothing
            End Try
        End Function

        Private Function ValueToPay(ByVal decBalanceValue As Decimal) As Decimal
            Dim objForm As New frmConceptToAdd
            Dim decValue
            objForm.Amount = 0.0
            objForm.ShowDialog()
            decValue = objForm.Amount
            Return decValue
            objForm = Nothing
        End Function

        Private Sub frmAfectaFacturas_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmAfectaFacturas_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            mblnOK = False
            Me.Close()
        End Sub

        Private Sub btnSaveNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveNote.Click
            If mintSubProductID = 0 Then
                Dim objProducts As New Products.clsSubProducts
                Dim dsProducts As DataSet
                With objProducts
                    .UdlFileName = gstrBackOfficeUDLName
                    .Description = "%"
                    .ProductID = Me.cboProducts.SelectedValue
                    dsProducts = .List
                End With
                mintSubProductID = dsProducts.Tables(0).Rows(0).Item("ID")
            End If

            Dim drInvoice As DataRow
            drInvoice = mdsItems.Tables(0).NewRow
            drInvoice.Item(0) = 0
            drInvoice.Item(1) = 0
            drInvoice.Item(2) = Me.cboProducts.SelectedValue
            drInvoice.Item(3) = 0
            drInvoice.Item(4) = mintSubProductID
            drInvoice.Item(5) = CDec(Me.txtTotal.Text)
            drInvoice.Item(6) = CDec(Me.txtFare.Text)
            drInvoice.Item(7) = Me.cboProducts.Text

            mdsItems.Tables(0).Rows.Add(drInvoice)
            mblnOK = True
            Me.Close()
        End Sub

        Private Sub cboProducts_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboProducts.SelectedIndexChanged
            Dim objListTaxes As New CXP.clsCXP

            Try
                With objListTaxes
                    .UdlFileName = gstrBackOfficeUDLName
                    mdsListTaxes = .ListTaxesProducts(CInt(Me.cboProducts.SelectedValue))
                End With

                RemoveHandler cboListTaxes.SelectedIndexChanged, AddressOf cboListTaxes_SelectedIndexChanged
                If Not IsNothing(mdsListTaxes) Then
                    If mdsListTaxes.Tables.Count > 0 Then
                        If mdsListTaxes.Tables(0).Rows.Count > 0 Then
                            mintSubProductID = mdsListTaxes.Tables(0).Rows(0).Item("SubProductID")

                            Me.cboListTaxes.DataSource = mdsListTaxes.Tables(0)
                            Me.cboListTaxes.DisplayMember = "Name"
                            Me.cboListTaxes.ValueMember = "ID"
                        End If
                    End If
                End If
                AddHandler cboListTaxes.SelectedIndexChanged, AddressOf cboListTaxes_SelectedIndexChanged

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub cboListTaxes_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboListTaxes.SelectedIndexChanged
            Call CalculateActualTax()
        End Sub

        Private Sub CalculateActualTax()
            Dim Base As Decimal
            Dim Perc As Decimal
            Dim Net As Decimal
            Dim drRows() As DataRow

            If Not IsNothing(cboListTaxes.SelectedIndex) And cboListTaxes.SelectedIndex <> -1 Then
                drRows = mdsListTaxes.Tables(0).Select("ID=" & cboListTaxes.SelectedValue)
                If Not IsNothing(drRows) Then
                    Base = drRows(0).Item("Base")
                    Perc = drRows(0).Item("Percentage")
                    Net = drRows(0).Item("net")
                End If
                txtPerc.Text = Format(Perc, "###.0000")
                txtNet.Text = Format(Net, "###,###,###.0000")
                If IsNumeric(txtFare.Text) Then
                    txtTaxValue.Text = Format(Math.Round((Base * Perc * CDec(txtFare.Text) / 10000) + Net, gintDecimalPrecision), "###,###,###.0000")
                    Me.cboListSign.SelectedIndex = 0
                End If
            End If
        End Sub

        Private Sub txtFare_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFare.LostFocus
            Me.txtFare.Text = Format(CDec(Me.txtFare.Text), "###,###,###.0000")
            Me.txtTotal.Text = Format(CDec(Me.txtFare.Text), "###,###,###.0000")
        End Sub

        Private Sub cmdAddTax_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddTax.Click
            Dim dr As DataRow
            Dim decTotalImpuestos As Decimal

            If IsNumeric(txtTaxValue.Text) Then
                If Not IsNothing(cboListTaxes.SelectedValue) Then
                    dr = mdsTaxes.Tables("TaxesItems").NewRow()
                    dr.Item("TaxID") = Me.cboListTaxes.SelectedValue
                    dr.Item("Valor") = CDec(txtTaxValue.Text)
                    dr.Item("SignTax") = Me.cboListSign.Text
                    dr.Item("NameTax") = Me.cboListTaxes.Text
                    dr.Item("FileDetailsId") = 0
                    dr.Item("SubProductID") = mintSubProductID

                    If Me.cboListSign.Text = "+" Then
                        decTotalImpuestos += CDec(txtTaxValue.Text)
                    Else
                        decTotalImpuestos += (CDec(txtTaxValue.Text) * -1)
                    End If

                    Me.txtTotal.Text = Format(CDec(Me.txtTotal.Text) + decTotalImpuestos, "###,###,###.0000")

                    mdsTaxes.Tables("TaxesItems").Rows.Add(dr)
                    txtTaxValue.Text = ""
                    Call PopulateTaxes()
                End If
            Else
                MessageBox.Show("Valor de Impuesto no Valido", "Impuestos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub

        Private Function PopulateTaxes()
            Dim dv As DataView
            dv = New DataView(mdsTaxes.Tables("TaxesItems"), "SubProductID=" & mintSubProductID, "", DataViewRowState.CurrentRows)

            With grdTaxes.TableStyles(0)
                .MappingName = dv.Table.TableName
                .GridColumnStyles(0).MappingName = "NameTax"
                .GridColumnStyles(1).MappingName = "SignTax"
                .GridColumnStyles(2).MappingName = "Valor"
                .GridColumnStyles(3).MappingName = "TaxID"
                .GridColumnStyles(4).MappingName = "FileDetailsId"
            End With
            grdTaxes.DataSource = dv
        End Function

        Private Sub cmdRemoveTax_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRemoveTax.Click
            Dim dr As DataRow
            Dim drs()
            Dim TaxItem As Integer
            Dim decTotalImpuestos As Decimal

            If Me.grdTaxes.VisibleRowCount > 0 Then
                TaxItem = grdTaxes.Item(grdTaxes.CurrentCell.RowNumber, 3)

                drs = mdsTaxes.Tables("TaxesItems").Select("TaxID=" & TaxItem)

                If drs(0).Item("SignTax") = "+" Then
                    decTotalImpuestos -= drs(0).Item("Valor")
                Else
                    decTotalImpuestos += drs(0).Item("Valor")
                End If

                txtTotal.Text = Format(CDec(txtTotal.Text) + decTotalImpuestos, "###,###,###.0000")

                mdsTaxes.Tables("TaxesItems").Rows.Remove(drs(0))

                Call PopulateTaxes()
            End If
        End Sub
    End Class
End Namespace

