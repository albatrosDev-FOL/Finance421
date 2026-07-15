Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace CXP_IO
    Public Class frmCXPCommission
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
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdRemoveTax As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label10 As System.Windows.Forms.Label
        Friend WithEvents txtNet As System.Windows.Forms.TextBox
        Friend WithEvents lblPerc As System.Windows.Forms.Label
        Friend WithEvents txtPerc As System.Windows.Forms.TextBox
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents cmdAddTax As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtTaxValue As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents cboListTaxes As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cboListSign As System.Windows.Forms.ComboBox
        Friend WithEvents txtTotalImpuestos As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdTaxes As System.Windows.Forms.DataGrid
        Friend WithEvents txtCommision As System.Windows.Forms.TextBox
        Friend WithEvents txtFare As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox4 = New System.Windows.Forms.GroupBox()
            Me.txtFare = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.grdTaxes = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cboListSign = New System.Windows.Forms.ComboBox()
            Me.txtCommision = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cmdRemoveTax = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.txtNet = New System.Windows.Forms.TextBox()
            Me.lblPerc = New IntegraMenuUserC.uscLabel()
            Me.txtPerc = New System.Windows.Forms.TextBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.cmdAddTax = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtTaxValue = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.cboListTaxes = New System.Windows.Forms.ComboBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtTotalImpuestos = New System.Windows.Forms.TextBox()
            Me.GroupBox4.SuspendLayout()
            CType(Me.grdTaxes, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'GroupBox4
            '
            Me.GroupBox4.Controls.Add(Me.txtFare)
            Me.GroupBox4.Controls.Add(Me.Label3)
            Me.GroupBox4.Controls.Add(Me.grdTaxes)
            Me.GroupBox4.Controls.Add(Me.cboListSign)
            Me.GroupBox4.Controls.Add(Me.txtCommision)
            Me.GroupBox4.Controls.Add(Me.Label1)
            Me.GroupBox4.Controls.Add(Me.cmdRemoveTax)
            Me.GroupBox4.Controls.Add(Me.Label10)
            Me.GroupBox4.Controls.Add(Me.txtNet)
            Me.GroupBox4.Controls.Add(Me.lblPerc)
            Me.GroupBox4.Controls.Add(Me.txtPerc)
            Me.GroupBox4.Controls.Add(Me.Label8)
            Me.GroupBox4.Controls.Add(Me.cmdAddTax)
            Me.GroupBox4.Controls.Add(Me.txtTaxValue)
            Me.GroupBox4.Controls.Add(Me.Label4)
            Me.GroupBox4.Controls.Add(Me.cboListTaxes)
            Me.GroupBox4.Controls.Add(Me.Label2)
            Me.GroupBox4.Location = New System.Drawing.Point(4, 3)
            Me.GroupBox4.Name = "GroupBox4"
            Me.GroupBox4.Size = New System.Drawing.Size(652, 296)
            Me.GroupBox4.TabIndex = 77
            Me.GroupBox4.TabStop = False
            Me.GroupBox4.Text = "Comisión"
            '
            'txtFare
            '
            Me.txtFare.Enabled = False
            Me.txtFare.Location = New System.Drawing.Point(67, 23)
            Me.txtFare.Name = "txtFare"
            Me.txtFare.Size = New System.Drawing.Size(202, 22)
            Me.txtFare.TabIndex = 53
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(19, 27)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(44, 17)
            Me.Label3.TabIndex = 52
            Me.Label3.Text = "Total "
            '
            'grdTaxes
            '
            Me.grdTaxes.DataMember = ""
            Me.grdTaxes.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdTaxes.Location = New System.Drawing.Point(0, 110)
            Me.grdTaxes.Name = "grdTaxes"
            Me.grdTaxes.Size = New System.Drawing.Size(653, 178)
            Me.grdTaxes.TabIndex = 51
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
            Me.DataGridTextBoxColumn1.Width = 150
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Signo"
            Me.DataGridTextBoxColumn2.Width = 75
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
            Me.cboListSign.Location = New System.Drawing.Point(230, 73)
            Me.cboListSign.Name = "cboListSign"
            Me.cboListSign.Size = New System.Drawing.Size(39, 24)
            Me.cboListSign.TabIndex = 50
            '
            'txtCommision
            '
            Me.txtCommision.Location = New System.Drawing.Point(23, 73)
            Me.txtCommision.Name = "txtCommision"
            Me.txtCommision.Size = New System.Drawing.Size(201, 22)
            Me.txtCommision.TabIndex = 48
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(19, 54)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(65, 17)
            Me.Label1.TabIndex = 47
            Me.Label1.Text = "Comisión"
            '
            'cmdRemoveTax
            '
            Me.cmdRemoveTax.Location = New System.Drawing.Point(576, 73)
            Me.cmdRemoveTax.Name = "cmdRemoveTax"
            Me.cmdRemoveTax.Size = New System.Drawing.Size(67, 25)
            Me.cmdRemoveTax.TabIndex = 46
            Me.cmdRemoveTax.Text = "Eliminar"
            '
            'Label10
            '
            Me.Label10.Location = New System.Drawing.Point(275, 54)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(57, 19)
            Me.Label10.TabIndex = 45
            Me.Label10.Text = "Neto"
            '
            'txtNet
            '
            Me.txtNet.Location = New System.Drawing.Point(278, 73)
            Me.txtNet.MaxLength = 10
            Me.txtNet.Name = "txtNet"
            Me.txtNet.Size = New System.Drawing.Size(58, 22)
            Me.txtNet.TabIndex = 39
            '
            'lblPerc
            '
            Me.lblPerc.Location = New System.Drawing.Point(348, 54)
            Me.lblPerc.Name = "lblPerc"
            Me.lblPerc.Size = New System.Drawing.Size(19, 19)
            Me.lblPerc.TabIndex = 44
            Me.lblPerc.Text = "%"
            '
            'txtPerc
            '
            Me.txtPerc.Location = New System.Drawing.Point(346, 73)
            Me.txtPerc.MaxLength = 4
            Me.txtPerc.Name = "txtPerc"
            Me.txtPerc.Size = New System.Drawing.Size(48, 22)
            Me.txtPerc.TabIndex = 40
            '
            'Label8
            '
            Me.Label8.Location = New System.Drawing.Point(400, 54)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(67, 19)
            Me.Label8.TabIndex = 43
            Me.Label8.Text = "Valor"
            '
            'cmdAddTax
            '
            Me.cmdAddTax.Location = New System.Drawing.Point(502, 73)
            Me.cmdAddTax.Name = "cmdAddTax"
            Me.cmdAddTax.Size = New System.Drawing.Size(67, 25)
            Me.cmdAddTax.TabIndex = 42
            Me.cmdAddTax.Text = "Agregar"
            '
            'txtTaxValue
            '
            Me.txtTaxValue.Location = New System.Drawing.Point(403, 73)
            Me.txtTaxValue.MaxLength = 12
            Me.txtTaxValue.Name = "txtTaxValue"
            Me.txtTaxValue.Size = New System.Drawing.Size(87, 22)
            Me.txtTaxValue.TabIndex = 41
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(301, 27)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(72, 17)
            Me.Label4.TabIndex = 1
            Me.Label4.Text = "Impuestos"
            '
            'cboListTaxes
            '
            Me.cboListTaxes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTaxes.Location = New System.Drawing.Point(374, 23)
            Me.cboListTaxes.Name = "cboListTaxes"
            Me.cboListTaxes.Size = New System.Drawing.Size(269, 24)
            Me.cboListTaxes.TabIndex = 0
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(227, 54)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(44, 19)
            Me.Label2.TabIndex = 49
            Me.Label2.Text = "Signo"
            '
            'cmdClose
            '
            Me.cmdClose.Location = New System.Drawing.Point(566, 336)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(90, 26)
            Me.cmdClose.TabIndex = 78
            Me.cmdClose.Text = "Cancelar"
            '
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(469, 336)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(90, 26)
            Me.cmdOK.TabIndex = 79
            Me.cmdOK.Text = "Aceptar"
            '
            'txtTotalImpuestos
            '
            Me.txtTotalImpuestos.Enabled = False
            Me.txtTotalImpuestos.Location = New System.Drawing.Point(493, 306)
            Me.txtTotalImpuestos.Name = "txtTotalImpuestos"
            Me.txtTotalImpuestos.Size = New System.Drawing.Size(163, 22)
            Me.txtTotalImpuestos.TabIndex = 80
            '
            'frmCXPCommission
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(685, 391)
            Me.Controls.Add(Me.txtTotalImpuestos)
            Me.Controls.Add(Me.cmdOK)
            Me.Controls.Add(Me.cmdClose)
            Me.Controls.Add(Me.GroupBox4)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmCXPCommission"
            Me.Text = "Impuestos Cuentas por Pagar"
            Me.GroupBox4.ResumeLayout(False)
            Me.GroupBox4.PerformLayout()
            CType(Me.grdTaxes, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

#Region "Variables"
        Private mdecFare As Decimal
        Private mdecTotalImpuestos As Decimal
        Private mdecTotal As Decimal
        Private mdsTaxes As DataSet
        Private mintFileDetailsID As Integer
        Private mintSubProductID As Integer
        Private mdsItems As DataSet
#End Region

#Region "Properties"
        Public Property Fare() As Decimal
            Get
                Return mdecFare
            End Get
            Set(ByVal Value As Decimal)
                mdecFare = Value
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

        Public Property TotalImpuestos() As Decimal
            Get
                Return mdecTotalImpuestos
            End Get
            Set(ByVal Value As Decimal)
                mdecTotalImpuestos = Value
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

        Public Property FileDetailsID() As Integer
            Get
                Return mintFileDetailsID
            End Get
            Set(ByVal Value As Integer)
                mintFileDetailsID = Value
            End Set
        End Property

        Public Property SubProductID() As Integer
            Get
                Return mintSubProductID
            End Get
            Set(ByVal Value As Integer)
                mintSubProductID = Value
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
#End Region

        Private Sub frmCXPTaxes_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.txtFare.Text = Format(Me.Total, "###,###,##0.0000")
            Me.txtTotalImpuestos.Text = "0.00"

            Call mLoadComission()
        End Sub

        Private Sub mLoadComission()
            Dim objProducts As New Products.clsSubProducts
            Dim decCommision As Decimal
            Dim dsTaxes As DataSet

            Try
                With objProducts
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintSubProductID
                    .Load()

                    If .NetComission > 0 Then
                        decCommision = Math.Round(.NetComission, gintDecimalPrecision)
                    Else
                        decCommision = Math.Round((Me.Fare * .ComissionPercentage) / 100, gintDecimalPrecision)
                    End If

                    Me.txtCommision.Text = Format(decCommision, "###,###,##0.0000")

                    .ID = 50
                    .Load()

                    dsTaxes = .ListTaxes
                End With

                RemoveHandler cboListTaxes.SelectedIndexChanged, AddressOf cboListTaxes_SelectedIndexChanged

                Me.cboListTaxes.DataSource = dsTaxes.Tables(0)
                Me.cboListTaxes.ValueMember = "ID"
                Me.cboListTaxes.DisplayMember = "Name"

                AddHandler cboListTaxes.SelectedIndexChanged, AddressOf cboListTaxes_SelectedIndexChanged
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                dsTaxes = Nothing
            End Try
        End Sub

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            Me.dsTaxes = Nothing
            Me.TotalImpuestos = 0

            Me.Close()
        End Sub

        Private Sub cboListTaxes_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboListTaxes.SelectedIndexChanged
            Dim objTaxes As New Taxes.clsTaxes
            Dim Base As Decimal

            If Not IsNothing(cboListTaxes.SelectedIndex) And cboListTaxes.SelectedIndex <> -1 Then
                Try
                    With objTaxes
                        .ID = cboListTaxes.SelectedValue
                        .UdlFileName = gstrBackOfficeUDLName
                        .Load()

                        Me.txtNet.Text = Format(.Net, "###,###,###.0000")
                        Me.txtPerc.Text = Format(.Percentage, "###.0000")
                        Base = .Base

                        txtTaxValue.Text = Format(Math.Round((Base * .Percentage * CDec(Me.txtCommision.Text) / 10000) + .Net, gintDecimalPrecision), "###,###,###.0000")
                    End With

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error Impuetos Items", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Sub

        Private Sub cmdAddTax_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddTax.Click
            Dim dr As DataRow

            If IsNumeric(txtTaxValue.Text) Then
                If Not IsNothing(cboListTaxes.SelectedValue) Then
                    dr = mdsTaxes.Tables("TaxesItems").NewRow()
                    dr.Item("TaxID") = Me.cboListTaxes.SelectedValue
                    dr.Item("Valor") = CDec(txtTaxValue.Text)
                    dr.Item("SignTax") = Me.cboListSign.Text
                    dr.Item("NameTax") = Me.cboListTaxes.Text
                    dr.Item("SubProductID") = 50
                    dr.Item("FileDetailsId") = mintFileDetailsID

                    If Me.cboListSign.Text = "+" Then
                        mdecTotalImpuestos += CDec(txtTaxValue.Text)
                    Else
                        mdecTotalImpuestos += (CDec(txtTaxValue.Text) * -1)
                    End If

                    Me.txtTotalImpuestos.Text = mdecTotalImpuestos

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
            dv = New DataView(mdsTaxes.Tables("TaxesItems"), "FileDetailsId=" & mintFileDetailsID, "", DataViewRowState.CurrentRows)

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
            If grdTaxes.VisibleRowCount > 0 Then
                TaxItem = grdTaxes.Item(grdTaxes.CurrentCell.RowNumber, 3)

                drs = mdsTaxes.Tables("TaxesItems").Select("TaxID=" & TaxItem)

                If drs(0).Item("SignTax") = "+" Then
                    mdecTotalImpuestos -= drs(0).Item("Valor")
                Else
                    mdecTotalImpuestos += drs(0).Item("Valor")
                End If

                txtTotalImpuestos.Text = mdecTotalImpuestos
                mdsTaxes.Tables("TaxesItems").Rows.Remove(drs(0))

                Call PopulateTaxes()
            End If
        End Sub

        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
            Dim drInvoice As DataRow
            Dim intIndex As Integer

            For intIndex = 0 To mdsItems.Tables(0).Rows.Count - 1
                If mdsItems.Tables(0).Rows(intIndex).Item("InvoiceDetailID") = mintFileDetailsID Then
                    mdsItems.Tables(0).Rows(intIndex).Item("FareWithTaxes") = mdsItems.Tables(0).Rows(intIndex).Item("FareWithTaxes") + CDec(Me.txtTotalImpuestos.Text)
                    mdsItems.Tables(0).Rows(intIndex).Item("Fare") = mdsItems.Tables(0).Rows(intIndex).Item("FareWithTaxes") + CDec(Me.txtTotalImpuestos.Text)
                    ''mdsItems.Tables(0).Rows(intIndex).Item("Fare") = mdsItems.Tables(0).Rows(intIndex).Item("Fare") + CDec(Me.txtTotalImpuestos.Text)
                End If
            Next

            drInvoice = mdsItems.Tables(0).NewRow
            drInvoice.Item("Id") = 0
            drInvoice.Item("InvoiceId") = 0
            drInvoice.Item("InvoiceDetailID") = mintFileDetailsID
            drInvoice.Item("SupplierID") = 0
            drInvoice.Item("SubProductID") = 50
            ''drInvoice.Item("FareWithTaxes") = CDec(Me.txtCommision.Text) + CDec(Me.txtTotalImpuestos.Text)
            drInvoice.Item("FareWithTaxes") = CDec(Me.txtTotalImpuestos.Text)
            ''drInvoice.Item("Fare") = CDec(Me.txtCommision.Text)
            drInvoice.Item("Fare") = CDec(Me.txtTotalImpuestos.Text)
            Dim Tarifa As Integer
            Dim Neto As Integer
            Tarifa = Me.txtFare.Text
            Neto = Me.txtNet.Text

            drInvoice.Item("Description") = "Comisión"
            mdsItems.Tables(0).Rows.Add(drInvoice)
            Me.Close()
        End Sub

    End Class
End Namespace
