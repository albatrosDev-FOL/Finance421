Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmSupplierBills
        Inherits IntegraMenuUserC.IntegraForm
#Region "VARIABLES"
        Public mdatDate As Date
        Public blnFactura As Boolean
        Dim mintValueNote As Integer
        Dim mintCustomerId As Integer
        Dim mDateNote As DateTime
        Dim mstrCoinIata As String
        Dim mintNameCustomer As String

        Dim mintDestino As Integer
        Dim mintValueapplied As Integer
        Dim dtTicket As DataTable

        Dim mintNoteCause As Integer
        Dim mintConcepId As Integer
        Dim mintSettlementId As Integer
        Dim mintThirdPartyID As Integer
        Dim mstrThirdPartyDocument As String
        Dim intDebit As Integer

        Private mdecTotalBilling As Decimal
        Private mstrNameCustomer As String


        'Datasets
        Dim mdsInvoice As DataSet
        Dim mdsInvoicewithBalance As DataSet
        Dim mdsTaxesTicket As DataSet
        Dim mdsTktAnul As DataSet

#End Region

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
        Friend WithEvents dtGridInvoice As System.Windows.Forms.DataGrid
        Friend WithEvents Button3 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomerA As System.Windows.Forms.Label
        Friend WithEvents dtgrBalance As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents btnSelecInvoice As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ttipbtnSelecInvoice As System.Windows.Forms.ToolTip
        Friend WithEvents btnRemoveInvoice As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ttipbtnRemoveInvoice As System.Windows.Forms.ToolTip
        Friend WithEvents btnSaveNote As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtNumberInvoice As System.Windows.Forms.TextBox
        Friend WithEvents grbCustomerBills As System.Windows.Forms.GroupBox
        Friend WithEvents lblTotalBills As System.Windows.Forms.Label
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Me.dtGridInvoice = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.btnSaveNote = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnSelecInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnRemoveInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.dtgrBalance = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Button3 = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.lblCustomerA = New IntegraMenuUserC.uscLabel()
            Me.ttipbtnSelecInvoice = New System.Windows.Forms.ToolTip(Me.components)
            Me.ttipbtnRemoveInvoice = New System.Windows.Forms.ToolTip(Me.components)
            Me.lblTotalBills = New IntegraMenuUserC.uscLabel()
            Me.txtNumberInvoice = New System.Windows.Forms.TextBox()
            Me.grbCustomerBills = New System.Windows.Forms.GroupBox()
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dtgrBalance, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grbCustomerBills.SuspendLayout()
            Me.SuspendLayout()
            '
            'dtGridInvoice
            '
            Me.dtGridInvoice.CaptionText = "Factura Seleccionada"
            Me.dtGridInvoice.DataMember = ""
            Me.dtGridInvoice.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtGridInvoice.Location = New System.Drawing.Point(350, 18)
            Me.dtGridInvoice.Name = "dtGridInvoice"
            Me.dtGridInvoice.ReadOnly = True
            Me.dtGridInvoice.Size = New System.Drawing.Size(296, 277)
            Me.dtGridInvoice.TabIndex = 7
            Me.dtGridInvoice.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.dtGridInvoice
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Factura"
            Me.DataGridTextBoxColumn3.Width = 50
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn4.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn5.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Aplicado"
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "CustomerID"
            Me.DataGridTextBoxColumn6.Width = 50
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.Width = 75
            '
            'btnSaveNote
            '
            Me.btnSaveNote.Location = New System.Drawing.Point(487, 381)
            Me.btnSaveNote.Name = "btnSaveNote"
            Me.btnSaveNote.Size = New System.Drawing.Size(77, 26)
            Me.btnSaveNote.TabIndex = 8
            Me.btnSaveNote.Text = "Aceptar"
            '
            'btnSelecInvoice
            '
            Me.btnSelecInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnSelecInvoice.Location = New System.Drawing.Point(305, 122)
            Me.btnSelecInvoice.Name = "btnSelecInvoice"
            Me.btnSelecInvoice.Size = New System.Drawing.Size(38, 28)
            Me.btnSelecInvoice.TabIndex = 9
            Me.btnSelecInvoice.Text = ">>>"
            Me.ttipbtnSelecInvoice.SetToolTip(Me.btnSelecInvoice, "Seleccionar Factura")
            '
            'btnRemoveInvoice
            '
            Me.btnRemoveInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnRemoveInvoice.Location = New System.Drawing.Point(305, 157)
            Me.btnRemoveInvoice.Name = "btnRemoveInvoice"
            Me.btnRemoveInvoice.Size = New System.Drawing.Size(38, 28)
            Me.btnRemoveInvoice.TabIndex = 10
            Me.btnRemoveInvoice.Text = "<<<"
            Me.ttipbtnRemoveInvoice.SetToolTip(Me.btnRemoveInvoice, "Devolver Factura")
            '
            'dtgrBalance
            '
            Me.dtgrBalance.CaptionText = "Saldo por factura"
            Me.dtgrBalance.DataMember = ""
            Me.dtgrBalance.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgrBalance.Location = New System.Drawing.Point(10, 18)
            Me.dtgrBalance.Name = "dtgrBalance"
            Me.dtgrBalance.ReadOnly = True
            Me.dtgrBalance.Size = New System.Drawing.Size(288, 277)
            Me.dtgrBalance.TabIndex = 11
            Me.dtgrBalance.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtgrBalance
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Factura"
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn2.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn2.Width = 125
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.Width = 75
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'Button3
            '
            Me.Button3.Location = New System.Drawing.Point(571, 381)
            Me.Button3.Name = "Button3"
            Me.Button3.Size = New System.Drawing.Size(77, 26)
            Me.Button3.TabIndex = 18
            Me.Button3.Text = "Cancelar"
            '
            'txtCustomer
            '
            Me.txtCustomer.Enabled = False
            Me.txtCustomer.Location = New System.Drawing.Point(77, 9)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(576, 22)
            Me.txtCustomer.TabIndex = 62
            '
            'lblCustomerA
            '
            Me.lblCustomerA.Enabled = False
            Me.lblCustomerA.Location = New System.Drawing.Point(16, 13)
            Me.lblCustomerA.Name = "lblCustomerA"
            Me.lblCustomerA.Size = New System.Drawing.Size(57, 26)
            Me.lblCustomerA.TabIndex = 63
            Me.lblCustomerA.Text = "Cliente :"
            '
            'lblTotalBills
            '
            Me.lblTotalBills.AutoSize = True
            Me.lblTotalBills.Location = New System.Drawing.Point(468, 350)
            Me.lblTotalBills.Name = "lblTotalBills"
            Me.lblTotalBills.Size = New System.Drawing.Size(52, 17)
            Me.lblTotalBills.TabIndex = 68
            Me.lblTotalBills.Text = "Total  :"
            '
            'txtNumberInvoice
            '
            Me.txtNumberInvoice.Location = New System.Drawing.Point(523, 346)
            Me.txtNumberInvoice.Name = "txtNumberInvoice"
            Me.txtNumberInvoice.Size = New System.Drawing.Size(125, 22)
            Me.txtNumberInvoice.TabIndex = 67
            '
            'grbCustomerBills
            '
            Me.grbCustomerBills.Controls.Add(Me.dtGridInvoice)
            Me.grbCustomerBills.Controls.Add(Me.dtgrBalance)
            Me.grbCustomerBills.Controls.Add(Me.btnSelecInvoice)
            Me.grbCustomerBills.Controls.Add(Me.btnRemoveInvoice)
            Me.grbCustomerBills.Location = New System.Drawing.Point(5, 35)
            Me.grbCustomerBills.Name = "grbCustomerBills"
            Me.grbCustomerBills.Size = New System.Drawing.Size(653, 304)
            Me.grbCustomerBills.TabIndex = 69
            Me.grbCustomerBills.TabStop = False
            '
            'frmSupplierBills
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(660, 413)
            Me.Controls.Add(Me.grbCustomerBills)
            Me.Controls.Add(Me.lblTotalBills)
            Me.Controls.Add(Me.txtCustomer)
            Me.Controls.Add(Me.txtNumberInvoice)
            Me.Controls.Add(Me.lblCustomerA)
            Me.Controls.Add(Me.Button3)
            Me.Controls.Add(Me.btnSaveNote)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmSupplierBills"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Aplicación documentos"
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dtgrBalance, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grbCustomerBills.ResumeLayout(False)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
#Region "PROPERTIES"

        Public Property TotalBilling() As Decimal
            Get
                Return mdecTotalBilling
            End Get
            Set(ByVal Value As Decimal)
                mdecTotalBilling = Value
            End Set
        End Property

        Public Property Invoice() As DataSet
            Get
                Return mdsInvoice
            End Get
            Set(ByVal Value As DataSet)
                mdsInvoice = Value
            End Set
        End Property

        Public Property InvoicewithBalance() As DataSet
            Get
                Return mdsInvoicewithBalance
            End Get
            Set(ByVal Value As DataSet)
                mdsInvoicewithBalance = Value
            End Set
        End Property

        Public Property NoteCause() As Integer
            Get
                Return mintNoteCause

            End Get
            Set(ByVal Value As Integer)
                mintNoteCause = Value
            End Set
        End Property


        Public Property ThirdPartyID() As Integer
            Get
                Return mintThirdPartyID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyID = Value
            End Set
        End Property

        '' End Property Tkt Anulados

        Public Property Customerid() As Integer
            Get
                Return (mintCustomerId)
            End Get
            Set(ByVal Value As Integer)
                mintCustomerId = Value
            End Set
        End Property

        Public Property CustomerName() As String
            Get
                Return (mstrNameCustomer)

            End Get
            Set(ByVal Value As String)
                mstrNameCustomer = Value
            End Set
        End Property

#End Region

        Private Sub frmAfectaFacturas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            StyleGridInvoice()
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbSaveToolBarState(Me.Name)
            Dim Customer As Customer.clsCustomer

            txtCustomer.Text = mstrNameCustomer
            txtCustomer.Tag = mintCustomerId
            Call LoadInvoicewithBalance()
            SumTotal()
        End Sub

        Private Sub StyleGridInvoice()
            dtGridInvoice.DataSource = mdsInvoice.Tables(0)
            dtGridInvoice.TableStyles(0).MappingName = mdsInvoice.Tables(0).TableName
            dtGridInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
            dtGridInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "ValorAplicado"
        End Sub

        Public Function LoadInvoicewithBalance()
            Dim objListSupplierBalance As Treasury.Treasury.clsPayments
            Try
                objListSupplierBalance = New Treasury.Treasury.clsPayments
                With objListSupplierBalance
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    .ThirdPartyID = mintThirdPartyID
                    .PaymentDate = mdatDate
                    If mdsInvoicewithBalance.Tables(0).Rows.Count = 0 Then
                        mdsInvoicewithBalance = .ListBalanceSupplier
                    End If
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListSupplierBalance = Nothing
            End Try
            Call StyleBalance()
        End Function

        Private Function ValueToPay(ByVal decBalanceValue As Decimal) As Decimal
            Dim objForm As New frmBillValueToPayCxP
            Dim decValue
            objForm.Amount = decBalanceValue

            objForm.ShowDialog()
            decValue = objForm.Amount
            Return decValue
            objForm = Nothing
        End Function

        Private Sub btnSelecInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelecInvoice.Click
            Dim intValorAplicado As Integer
            Dim intValueInvoice As Integer
            Dim drInvoice As DataRow
            Dim actRow As Integer

            If mdsInvoicewithBalance.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else

                intValueInvoice = intValueInvoice + Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 1)

                actRow = Me.dtgrBalance.CurrentCell.RowNumber
                drInvoice = mdsInvoice.Tables(0).NewRow
                drInvoice.Item("InvoiceNumber") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 0)
                drInvoice.Item("BalanceValue") = Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 1)
                drInvoice.Item("InvoiceId") = mdsInvoicewithBalance.Tables(0).Rows(Me.dtgrBalance.CurrentCell.RowNumber).Item("InvoiceId")
                drInvoice.Item("ValorAplicado") = ValueToPay(Me.dtgrBalance.Item(Me.dtgrBalance.CurrentCell.RowNumber, 1))
                drInvoice.Item("CustomerID") = mintCustomerId

                mintValueapplied = mintValueapplied + intValorAplicado
                mdsInvoice.Tables("Invoice").Rows.Add(drInvoice)
                mdsInvoicewithBalance.Tables(0).Rows.RemoveAt(actRow)

                StyleGridInvoice()
            End If
            SumTotal()
        End Sub

        Public Function SumTotal() As Decimal
            Dim intIndex As Integer
            Dim decSumValueToPay As Decimal = 0.0

            For intIndex = 0 To mdsInvoice.Tables(0).Rows.Count - 1
                decSumValueToPay = decSumValueToPay + CType(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicado"), Decimal)
            Next
            Me.txtNumberInvoice.Text = decSumValueToPay.ToString
            Dim valor As Integer
            valor = Me.txtNumberInvoice.Text
            Me.txtNumberInvoice.Text = Format(valor, "###,###,###.##")
            Return decSumValueToPay
        End Function

        Private Sub btnRemoveInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveInvoice.Click
            If mdsInvoice.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim actRow1 As Integer
                Dim drInvoice As DataRow
                actRow1 = Me.dtGridInvoice.CurrentCell.RowNumber
                drInvoice = mdsInvoicewithBalance.Tables(0).NewRow
                drInvoice.Item("InvoiceNumber") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 0)
                drInvoice.Item("BalanceValue") = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 1)
                mdsInvoicewithBalance.Tables(0).Rows.Add(drInvoice)
                Dim intValueInvoice As Integer
                intValueInvoice = intValueInvoice + Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 2)

                mdsInvoice.Tables(0).Rows.RemoveAt(actRow1)
                Call StyleBalance()
            End If
            SumTotal()
        End Sub

        Private Sub StyleBalance()
            dtgrBalance.DataSource = mdsInvoicewithBalance.Tables(0)
            dtgrBalance.TableStyles(0).MappingName = mdsInvoicewithBalance.Tables(0).TableName
            dtgrBalance.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            dtgrBalance.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
        End Sub

        Public Itinerary As Object
        Dim oParams As Collection

        Private Sub frmAfectaFacturas_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmAfectaFacturas_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
            Me.Close()
        End Sub

        Private Sub btnSaveNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveNote.Click
            Me.Close()
        End Sub
    End Class

End Namespace
