Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports Treasury_IO.Treasury_IO

Namespace CXP_IO
    Public Class frmCXPItems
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
        Friend WithEvents grbCustomerBills As System.Windows.Forms.GroupBox
        Friend WithEvents grdItemsSelecionados As System.Windows.Forms.DataGrid
        Friend WithEvents btnSelecInvoice As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnRemoveInvoice As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblTotalBills As System.Windows.Forms.Label
        Friend WithEvents txtNumberInvoice As System.Windows.Forms.TextBox
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnSaveNote As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grdItems As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.grbCustomerBills = New System.Windows.Forms.GroupBox()
            Me.grdItemsSelecionados = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.grdItems = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.btnSelecInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnRemoveInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblTotalBills = New IntegraMenuUserC.uscLabel()
            Me.txtNumberInvoice = New System.Windows.Forms.TextBox()
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnSaveNote = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbCustomerBills.SuspendLayout()
            CType(Me.grdItemsSelecionados, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.grdItems, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'grbCustomerBills
            '
            Me.grbCustomerBills.Controls.Add(Me.grdItemsSelecionados)
            Me.grbCustomerBills.Controls.Add(Me.grdItems)
            Me.grbCustomerBills.Controls.Add(Me.btnSelecInvoice)
            Me.grbCustomerBills.Controls.Add(Me.btnRemoveInvoice)
            Me.grbCustomerBills.Location = New System.Drawing.Point(1, 2)
            Me.grbCustomerBills.Name = "grbCustomerBills"
            Me.grbCustomerBills.Size = New System.Drawing.Size(869, 305)
            Me.grbCustomerBills.TabIndex = 74
            Me.grbCustomerBills.TabStop = False
            '
            'grdItemsSelecionados
            '
            Me.grdItemsSelecionados.CaptionText = "Items Selecionados"
            Me.grdItemsSelecionados.DataMember = ""
            Me.grdItemsSelecionados.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdItemsSelecionados.Location = New System.Drawing.Point(470, 9)
            Me.grdItemsSelecionados.Name = "grdItemsSelecionados"
            Me.grdItemsSelecionados.ReadOnly = True
            Me.grdItemsSelecionados.Size = New System.Drawing.Size(394, 286)
            Me.grdItemsSelecionados.TabIndex = 7
            Me.grdItemsSelecionados.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdItemsSelecionados
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn12})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.Width = 0
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.Width = 150
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.Width = 75
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.Width = 0
            '
            'grdItems
            '
            Me.grdItems.CaptionText = "Items"
            Me.grdItems.DataMember = ""
            Me.grdItems.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdItems.Location = New System.Drawing.Point(5, 9)
            Me.grdItems.Name = "grdItems"
            Me.grdItems.ReadOnly = True
            Me.grdItems.Size = New System.Drawing.Size(413, 286)
            Me.grdItems.TabIndex = 11
            Me.grdItems.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdItems
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "Factura"
            Me.DataGridTextBoxColumn13.Width = 75
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "Cliente"
            Me.DataGridTextBoxColumn14.Width = 150
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Descripción"
            Me.DataGridTextBoxColumn2.Width = 150
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Tarifa"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn4.Width = 150
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "InvoiceID"
            Me.DataGridTextBoxColumn5.Width = 0
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "ProductID"
            Me.DataGridTextBoxColumn9.Width = 0
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "FileDetailsID"
            Me.DataGridTextBoxColumn10.Width = 0
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Total"
            Me.DataGridTextBoxColumn11.Width = 75
            '
            'btnSelecInvoice
            '
            Me.btnSelecInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnSelecInvoice.Location = New System.Drawing.Point(425, 115)
            Me.btnSelecInvoice.Name = "btnSelecInvoice"
            Me.btnSelecInvoice.Size = New System.Drawing.Size(38, 27)
            Me.btnSelecInvoice.TabIndex = 9
            Me.btnSelecInvoice.Text = ">>>"
            '
            'btnRemoveInvoice
            '
            Me.btnRemoveInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnRemoveInvoice.Location = New System.Drawing.Point(425, 149)
            Me.btnRemoveInvoice.Name = "btnRemoveInvoice"
            Me.btnRemoveInvoice.Size = New System.Drawing.Size(38, 26)
            Me.btnRemoveInvoice.TabIndex = 10
            Me.btnRemoveInvoice.Text = "<<<"
            '
            'lblTotalBills
            '
            Me.lblTotalBills.AutoSize = True
            Me.lblTotalBills.Location = New System.Drawing.Point(680, 318)
            Me.lblTotalBills.Name = "lblTotalBills"
            Me.lblTotalBills.Size = New System.Drawing.Size(52, 17)
            Me.lblTotalBills.TabIndex = 73
            Me.lblTotalBills.Text = "Total  :"
            '
            'txtNumberInvoice
            '
            Me.txtNumberInvoice.Location = New System.Drawing.Point(736, 315)
            Me.txtNumberInvoice.Name = "txtNumberInvoice"
            Me.txtNumberInvoice.Size = New System.Drawing.Size(124, 22)
            Me.txtNumberInvoice.TabIndex = 72
            Me.txtNumberInvoice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'cmdClose
            '
            Me.cmdClose.Location = New System.Drawing.Point(784, 345)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(76, 27)
            Me.cmdClose.TabIndex = 71
            Me.cmdClose.Text = "Cancelar"
            '
            'btnSaveNote
            '
            Me.btnSaveNote.Location = New System.Drawing.Point(700, 345)
            Me.btnSaveNote.Name = "btnSaveNote"
            Me.btnSaveNote.Size = New System.Drawing.Size(76, 27)
            Me.btnSaveNote.TabIndex = 70
            Me.btnSaveNote.Text = "Aceptar"
            '
            'frmCXPItems
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(888, 390)
            Me.Controls.Add(Me.grbCustomerBills)
            Me.Controls.Add(Me.lblTotalBills)
            Me.Controls.Add(Me.txtNumberInvoice)
            Me.Controls.Add(Me.cmdClose)
            Me.Controls.Add(Me.btnSaveNote)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmCXPItems"
            Me.Text = "Agregar Items"
            Me.grbCustomerBills.ResumeLayout(False)
            CType(Me.grdItemsSelecionados, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.grdItems, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

#Region "Variables"
        Private mintSupplierID As Integer
        Private mdsItems As DataSet
        Private mdsTaxesItems As DataSet
        Private mdsSupplierPayment As DataSet
        Private mdecTotal As Decimal
        Private mblnOK As Boolean
        Private decModifyFare As Decimal
        Private intSubProductItemID As Integer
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

        Public Property Items() As DataSet
            Get
                Return mdsItems
            End Get
            Set(ByVal Value As DataSet)
                mdsItems = Value
            End Set
        End Property

        Public Property TaxesItems() As DataSet
            Get
                Return mdsTaxesItems
            End Get
            Set(ByVal Value As DataSet)
                mdsTaxesItems = Value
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

        Private Sub frmCXPItems_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call mListSupplierPayment()
        End Sub

        Private Sub mListSupplierPayment()
            Dim objSupplier As Suppliers.clsSuppliers

            Try
                objSupplier = New Suppliers.clsSuppliers

                With objSupplier
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintSupplierID
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID

                    mdsSupplierPayment = .ListSupplierPayment
                End With

                Me.grdItems.DataSource = Nothing

                Me.grdItems.DataSource = mdsSupplierPayment.Tables(0)
                Me.grdItems.TableStyles(0).MappingName = mdsSupplierPayment.Tables(0).TableName
                Me.grdItems.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
                Me.grdItems.TableStyles(0).GridColumnStyles(1).MappingName = "InvoiceNumber"
                Me.grdItems.TableStyles(0).GridColumnStyles(2).MappingName = "CustomerName"
                Me.grdItems.TableStyles(0).GridColumnStyles(3).MappingName = "Description"
                Me.grdItems.TableStyles(0).GridColumnStyles(4).MappingName = "Fare"
                Me.grdItems.TableStyles(0).GridColumnStyles(5).MappingName = "CreationDate"
                Me.grdItems.TableStyles(0).GridColumnStyles(6).MappingName = "InvoiceId"
                Me.grdItems.TableStyles(0).GridColumnStyles(7).MappingName = "SubProductId"
                Me.grdItems.TableStyles(0).GridColumnStyles(8).MappingName = "FileDetailsID"
                Me.grdItems.TableStyles(0).GridColumnStyles(9).MappingName = "FareWithTaxes"


            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objSupplier = Nothing
            End Try
        End Sub

        Private Sub btnSelecInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelecInvoice.Click
            Dim intValorAplicado As Integer
            Dim drInvoice As DataRow
            Dim actRow As Integer
            Dim dv As DataView 'Sandra R. 03032005


            If mdsSupplierPayment.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else

                Call ModifyInvoiceValue(Me.grdItems.Item(Me.grdItems.CurrentCell.RowNumber, 9))

                actRow = Me.grdItems.CurrentCell.RowNumber

                drInvoice = mdsItems.Tables(0).NewRow
                drInvoice.Item("Id") = Me.grdItems.Item(Me.grdItems.CurrentCell.RowNumber, 1)

                'Sandra R. 02032005
                drInvoice.Item("InvoiceNumber") = Me.grdItems.Item(Me.grdItems.CurrentCell.RowNumber, 1)
                drInvoice.Item("CustomerName") = Me.grdItems.Item(Me.grdItems.CurrentCell.RowNumber, 2)
                'Sandra R. 02032005

                drInvoice.Item("InvoiceId") = Me.grdItems.Item(Me.grdItems.CurrentCell.RowNumber, 6)
                drInvoice.Item("InvoiceDetailID") = Me.grdItems.Item(Me.grdItems.CurrentCell.RowNumber, 8)
                drInvoice.Item("SupplierID") = mintSupplierID
                'drInvoice.Item("SubProductID") = Me.grdItems.Item(Me.grdItems.CurrentCell.RowNumber, 7)
                If Me.grdItems.Item(Me.grdItems.CurrentCell.RowNumber, 7) <> 38 Then
                    intSubProductItemID = Me.grdItems.Item(Me.grdItems.CurrentCell.RowNumber, 7)
                End If

                drInvoice.Item("SubProductID") = 38
                drInvoice.Item("Fare") = decModifyFare
                'Daniel Torres 30062005
                '''''drInvoice.Item("Fare") = Me.grdItems.Item(Me.grdItems.CurrentCell.RowNumber, 4)
                drInvoice.Item("FareWithTaxes") = decModifyFare
                drInvoice.Item("Description") = Me.grdItems.Item(Me.grdItems.CurrentCell.RowNumber, 3)

                mdecTotal = mdecTotal + CType(Me.grdItems.Item(Me.grdItems.CurrentCell.RowNumber, 9), Decimal)
                mdsItems.Tables(0).Rows.Add(drInvoice)

                Call AddCommision(Me.grdItems.Item(Me.grdItems.CurrentCell.RowNumber, 4), _
                                  decModifyFare, _
                                  Me.grdItems.Item(Me.grdItems.CurrentCell.RowNumber, 8), _
                                  intSubProductItemID)

                dv = New DataView(mdsSupplierPayment.Tables(0), "FileDetailsID=" & Me.grdItems.Item(Me.grdItems.CurrentCell.RowNumber, 8), "", DataViewRowState.CurrentRows)
                mdsSupplierPayment.Tables(0).Rows.Remove(dv.Item(0).Row)

                Call StyleGridConcepts()

                Call SumTotal()
            End If
        End Sub

        Private Sub StyleGridConcepts()
            Dim dv As New DataView(mdsItems.Tables(0), "SubProductID =" & 38, "", DataViewRowState.CurrentRows)
            Me.grdItemsSelecionados.DataSource = dv
            Me.grdItemsSelecionados.TableStyles(0).MappingName = dv.Table.TableName
            Me.grdItemsSelecionados.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
            Me.grdItemsSelecionados.TableStyles(0).GridColumnStyles(1).MappingName = "Description"
            Me.grdItemsSelecionados.TableStyles(0).GridColumnStyles(2).MappingName = "FareWithTaxes"
            Me.grdItemsSelecionados.TableStyles(0).GridColumnStyles(3).MappingName = "InvoiceDetailID"

            '******************* 
            Me.grdItems.DataSource = Nothing

            Me.grdItems.DataSource = mdsSupplierPayment.Tables(0)
            Me.grdItems.TableStyles(0).MappingName = mdsSupplierPayment.Tables(0).TableName
            Me.grdItems.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
            Me.grdItems.TableStyles(0).GridColumnStyles(1).MappingName = "InvoiceNumber"
            Me.grdItems.TableStyles(0).GridColumnStyles(2).MappingName = "CustomerName"
            Me.grdItems.TableStyles(0).GridColumnStyles(3).MappingName = "Description"
            Me.grdItems.TableStyles(0).GridColumnStyles(4).MappingName = "Fare"
            Me.grdItems.TableStyles(0).GridColumnStyles(5).MappingName = "CreationDate"
            Me.grdItems.TableStyles(0).GridColumnStyles(6).MappingName = "InvoiceId"
            Me.grdItems.TableStyles(0).GridColumnStyles(7).MappingName = "SubProductId"
            Me.grdItems.TableStyles(0).GridColumnStyles(8).MappingName = "FileDetailsID"
            Me.grdItems.TableStyles(0).GridColumnStyles(9).MappingName = "FareWithTaxes"
        End Sub

        Public Sub SumTotal()
            Dim intIndex As Integer
            Dim decTotalAmount As Decimal = 0.0

            For intIndex = 0 To mdsItems.Tables(0).Rows.Count - 1
                If mdsItems.Tables(0).Rows(intIndex).Item("SubProductID") = 38 Then
                    decTotalAmount = decTotalAmount + mdsItems.Tables(0).Rows(intIndex).Item("FareWithTaxes")
                    'Else
                    ' decTotalAmount = decTotalAmount + mdsItems.Tables(0).Rows(intIndex).Item("FareWithTaxes")
                End If
            Next
            mdecTotal = decTotalAmount
            Me.txtNumberInvoice.Text = Format(decTotalAmount, "###,###,##0.0000")
        End Sub

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            mblnOK = False
            Me.Close()
        End Sub

        Private Sub AddCommision(ByVal decFare As Decimal, _
                                 ByVal decTotal As Decimal, _
                                 ByVal intFileDetailsID As Integer, _
                                 ByVal intSubProductId As Integer)
            If MessageBox.Show("Agrega Comisión!!", "Factura Proveedores", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Dim objNewForm As New frmCXPCommission
                objNewForm.Fare = decFare
                objNewForm.Total = decTotal
                objNewForm.dsTaxes = mdsTaxesItems
                objNewForm.Items = mdsItems
                objNewForm.FileDetailsID = intFileDetailsID
                objNewForm.SubProductID = intSubProductId
                objNewForm.ShowDialog()
                mdsTaxesItems = objNewForm.dsTaxes
                mdsItems = objNewForm.Items
                mdecTotal = mdecTotal + objNewForm.TotalImpuestos

                'Me.txtNumberInvoice.Text = Format(mdecTotal, "###,###,##0.0000")
                Call SumTotal()
                objNewForm = Nothing
            End If
        End Sub

        Private Sub ModifyInvoiceValue(ByVal decFare As Decimal)
            Dim objForm As New frmBillValueToPay

            objForm.Amount = decFare
            objForm.SaldoPesos = decFare
            objForm.ShowDialog()
            decModifyFare = objForm.Amount
            objForm = Nothing
        End Sub

        Private Sub btnSaveNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveNote.Click
            mblnOK = True
            Me.Close()
        End Sub

        Private Sub btnRemoveInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveInvoice.Click
            If mdsItems.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim actRow1 As Integer
                Dim drInvoice As DataRow
                Dim intFileDetailsID As Integer
                Dim intIndex As Integer
                Dim intIndex1 As Integer
                Dim colIndex As New Collection
                Dim dv As DataView 'Sandra R. 02032005
                dv = New DataView(mdsItems.Tables(0), "InvoiceDetailId=" & Me.grdItemsSelecionados.Item(Me.grdItemsSelecionados.CurrentCell.RowNumber, 3), "", DataViewRowState.CurrentRows)

                'actRow1 = Me.grdItemsSelecionados.CurrentCell.RowNumber

                drInvoice = mdsSupplierPayment.Tables(0).NewRow

                drInvoice.Item("Id") = dv.Item(0).Row.Item(0)
                drInvoice.Item("InvoiceNumber") = dv.Item(0).Row.Item("InvoiceNumber")
                drInvoice.Item("CustomerName") = dv.Item(0).Row.Item("CustomerName")
                drInvoice.Item("InvoiceId") = dv.Item(0).Row.Item("InvoiceID")
                drInvoice.Item("FileDetailsID") = dv.Item(0).Row.Item("InvoiceDetailID")
                drInvoice.Item("SubProductID") = dv.Item(0).Row.Item("SubProductID")
                drInvoice.Item("Fare") = dv.Item(0).Row.Item("Fare")
                drInvoice.Item("FareWithTaxes") = dv.Item(0).Row.Item("FareWithTaxes")
                drInvoice.Item("Description") = dv.Item(0).Row.Item("Description")



                'drInvoice.Item("Id") = Me.grdItemsSelecionados.Item(Me.grdItemsSelecionados.CurrentCell.RowNumber, 0)
                'drInvoice.Item("Description") = Me.grdItemsSelecionados.Item(Me.grdItemsSelecionados.CurrentCell.RowNumber, 1)
                'drInvoice.Item("FileDetailsID") = Me.grdItemsSelecionados.Item(Me.grdItemsSelecionados.CurrentCell.RowNumber, 3)
                'drInvoice.Item("FareWithTaxes") = Me.grdItemsSelecionados.Item(Me.grdItemsSelecionados.CurrentCell.RowNumber, 2)

                mdsSupplierPayment.Tables(0).Rows.Add(drInvoice)
                intFileDetailsID = dv.Item(0).Row.Item("InvoiceDetailID")
                intIndex1 = mdsItems.Tables(0).Rows.Count - 1

                For intIndex = 0 To intIndex1
                    If intIndex <= intIndex1 Then
                        If mdsItems.Tables(0).Rows(intIndex).Item("InvoiceDetailID") = intFileDetailsID Then
                            'colIndex.Add(intIndex)
                            mdsItems.Tables(0).Rows.RemoveAt(intIndex)

                            intIndex = -1
                            intIndex1 = intIndex1 - 1
                        End If
                    Else
                        Exit For
                    End If
                Next

                intIndex1 = mdsTaxesItems.Tables(0).Rows.Count - 1

                For intIndex = 0 To intIndex1
                    If intIndex <= intIndex1 Then
                        If mdsTaxesItems.Tables(0).Rows(intIndex).Item("FileDetailsId") = intFileDetailsID Then
                            'colIndex.Add(intIndex)
                            mdsTaxesItems.Tables(0).Rows.RemoveAt(intIndex)

                            intIndex = -1
                            intIndex1 = intIndex1 - 1
                        End If
                    Else
                        Exit For
                    End If
                Next

                'For intIndex = 1 To colIndex.Count
                'mdsTaxesItems.Tables(0).Rows.RemoveAt(intIndex)
                '  Next

                dv = Nothing

                Call StyleGridConcepts()
            End If

            SumTotal()
        End Sub

    End Class

End Namespace
