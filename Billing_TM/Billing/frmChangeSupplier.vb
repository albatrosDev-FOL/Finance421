Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmChangeSupplier
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)

        Private objParameters As Collection
        Dim intThirdPartyNewID As Integer
        Dim intBranchID As Integer
        Dim intFileDetailID As Integer
        Dim intSupplierID As Integer
        Dim intThirdpartyID As Integer
        Dim strinvoiceNumber As String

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
        Friend WithEvents TxtInvoiceNumber As System.Windows.Forms.TextBox
        Friend WithEvents BttnSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GrBoxInvoice As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents GrBoxItems As System.Windows.Forms.GroupBox
        Friend WithEvents GrBoxSupplier As System.Windows.Forms.GroupBox
        Friend WithEvents dtgItems As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents LblNameSupplier As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents BttnSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents TxtNewSupplier As System.Windows.Forms.TextBox
        Friend WithEvents BttnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents LblNewSupplier As System.Windows.Forms.Label
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents CmbBoxBranches As System.Windows.Forms.ComboBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents BttnCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChangeSupplier))
        Me.GrBoxInvoice = New System.Windows.Forms.GroupBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.CmbBoxBranches = New System.Windows.Forms.ComboBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.BttnSearch = New IntegraMenuUserC.uscIntegraBoton()
        Me.TxtInvoiceNumber = New System.Windows.Forms.TextBox()
        Me.GrBoxItems = New System.Windows.Forms.GroupBox()
        Me.dtgItems = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.GrBoxSupplier = New System.Windows.Forms.GroupBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.LblNewSupplier = New IntegraMenuUserC.uscLabel()
        Me.BttnSearchSupplier = New IntegraMenuUserC.uscIntegraBoton()
        Me.TxtNewSupplier = New System.Windows.Forms.TextBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.LblNameSupplier = New IntegraMenuUserC.uscLabel()
        Me.BttnAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.BttnCancel = New IntegraMenuUserC.uscIntegraBoton()
        Me.GrBoxInvoice.SuspendLayout
        Me.GrBoxItems.SuspendLayout
        CType(Me.dtgItems,System.ComponentModel.ISupportInitialize).BeginInit
        Me.GrBoxSupplier.SuspendLayout
        Me.GroupBox1.SuspendLayout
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
        'GrBoxInvoice
        '
        Me.GrBoxInvoice.Controls.Add(Me.Label2)
        Me.GrBoxInvoice.Controls.Add(Me.CmbBoxBranches)
        Me.GrBoxInvoice.Controls.Add(Me.Label1)
        Me.GrBoxInvoice.Controls.Add(Me.BttnSearch)
        Me.GrBoxInvoice.Controls.Add(Me.TxtInvoiceNumber)
        Me.GrBoxInvoice.Location = New System.Drawing.Point(3, 58)
        Me.GrBoxInvoice.Name = "GrBoxInvoice"
        Me.GrBoxInvoice.Size = New System.Drawing.Size(564, 52)
        Me.GrBoxInvoice.TabIndex = 0
        Me.GrBoxInvoice.TabStop = false
        Me.GrBoxInvoice.Text = "Seleccionar Factura :"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(240, 22)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(54, 13)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Sucursal :"
        '
        'CmbBoxBranches
        '
        Me.CmbBoxBranches.Location = New System.Drawing.Point(304, 22)
        Me.CmbBoxBranches.Name = "CmbBoxBranches"
        Me.CmbBoxBranches.Size = New System.Drawing.Size(136, 21)
        Me.CmbBoxBranches.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(24, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(84, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "No. de Factura :"
        '
        'BttnSearch
        '
        Me.BttnSearch.Location = New System.Drawing.Point(464, 22)
        Me.BttnSearch.Name = "BttnSearch"
        Me.BttnSearch.Size = New System.Drawing.Size(72, 21)
        Me.BttnSearch.TabIndex = 1
        Me.BttnSearch.Text = "Buscar"
        '
        'TxtInvoiceNumber
        '
        Me.TxtInvoiceNumber.Location = New System.Drawing.Point(112, 22)
        Me.TxtInvoiceNumber.Name = "TxtInvoiceNumber"
        Me.TxtInvoiceNumber.Size = New System.Drawing.Size(100, 20)
        Me.TxtInvoiceNumber.TabIndex = 0
        '
        'GrBoxItems
        '
        Me.GrBoxItems.Controls.Add(Me.dtgItems)
        Me.GrBoxItems.Location = New System.Drawing.Point(3, 110)
        Me.GrBoxItems.Name = "GrBoxItems"
        Me.GrBoxItems.Size = New System.Drawing.Size(564, 149)
        Me.GrBoxItems.TabIndex = 1
        Me.GrBoxItems.TabStop = false
        '
        'dtgItems
        '
        Me.dtgItems.DataMember = ""
        Me.dtgItems.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.dtgItems.Location = New System.Drawing.Point(16, 22)
        Me.dtgItems.Name = "dtgItems"
        Me.dtgItems.ReadOnly = true
        Me.dtgItems.Size = New System.Drawing.Size(536, 119)
        Me.dtgItems.TabIndex = 0
        Me.dtgItems.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.dtgItems
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "Sucursal"
        Me.DataGridTextBoxColumn1.Width = 110
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "No. Factura"
        Me.DataGridTextBoxColumn2.Width = 75
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Fecha"
        Me.DataGridTextBoxColumn3.Width = 90
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Documento"
        Me.DataGridTextBoxColumn4.Width = 75
        '
        'DataGridTextBoxColumn11
        '
        Me.DataGridTextBoxColumn11.Format = "###,###,###.00"
        Me.DataGridTextBoxColumn11.FormatInfo = Nothing
        Me.DataGridTextBoxColumn11.HeaderText = "Tarifa"
        Me.DataGridTextBoxColumn11.Width = 75
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = "###,###,###.00"
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Total"
        Me.DataGridTextBoxColumn5.Width = 90
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "Proveedor"
        Me.DataGridTextBoxColumn6.Width = 140
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = ""
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.HeaderText = "FileDetailID"
        Me.DataGridTextBoxColumn7.Width = 0
        '
        'DataGridTextBoxColumn8
        '
        Me.DataGridTextBoxColumn8.Format = ""
        Me.DataGridTextBoxColumn8.FormatInfo = Nothing
        Me.DataGridTextBoxColumn8.HeaderText = "SupplierID"
        Me.DataGridTextBoxColumn8.Width = 0
        '
        'DataGridTextBoxColumn9
        '
        Me.DataGridTextBoxColumn9.Format = ""
        Me.DataGridTextBoxColumn9.FormatInfo = Nothing
        Me.DataGridTextBoxColumn9.HeaderText = "ThirdPartyID"
        Me.DataGridTextBoxColumn9.Width = 0
        '
        'DataGridTextBoxColumn10
        '
        Me.DataGridTextBoxColumn10.Format = ""
        Me.DataGridTextBoxColumn10.FormatInfo = Nothing
        Me.DataGridTextBoxColumn10.HeaderText = "TravelAgyBranchId"
        Me.DataGridTextBoxColumn10.Width = 0
        '
        'GrBoxSupplier
        '
        Me.GrBoxSupplier.Controls.Add(Me.GroupBox1)
        Me.GrBoxSupplier.Controls.Add(Me.Label3)
        Me.GrBoxSupplier.Controls.Add(Me.LblNameSupplier)
        Me.GrBoxSupplier.Location = New System.Drawing.Point(3, 263)
        Me.GrBoxSupplier.Name = "GrBoxSupplier"
        Me.GrBoxSupplier.Size = New System.Drawing.Size(564, 141)
        Me.GrBoxSupplier.TabIndex = 2
        Me.GrBoxSupplier.TabStop = false
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.LblNewSupplier)
        Me.GroupBox1.Controls.Add(Me.BttnSearchSupplier)
        Me.GroupBox1.Controls.Add(Me.TxtNewSupplier)
        Me.GroupBox1.Location = New System.Drawing.Point(16, 59)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(528, 67)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Cambiar Proveedor Por"
        '
        'LblNewSupplier
        '
        Me.LblNewSupplier.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblNewSupplier.Location = New System.Drawing.Point(112, 30)
        Me.LblNewSupplier.Name = "LblNewSupplier"
        Me.LblNewSupplier.Size = New System.Drawing.Size(384, 21)
        Me.LblNewSupplier.TabIndex = 5
        '
        'BttnSearchSupplier
        '
        Me.BttnSearchSupplier.Location = New System.Drawing.Point(72, 30)
        Me.BttnSearchSupplier.Name = "BttnSearchSupplier"
        Me.BttnSearchSupplier.Size = New System.Drawing.Size(24, 21)
        Me.BttnSearchSupplier.TabIndex = 4
        Me.BttnSearchSupplier.Text = "..."
        '
        'TxtNewSupplier
        '
        Me.TxtNewSupplier.Location = New System.Drawing.Point(16, 30)
        Me.TxtNewSupplier.Name = "TxtNewSupplier"
        Me.TxtNewSupplier.ReadOnly = true
        Me.TxtNewSupplier.Size = New System.Drawing.Size(40, 20)
        Me.TxtNewSupplier.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(16, 22)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(62, 13)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Proveedor :"
        '
        'LblNameSupplier
        '
        Me.LblNameSupplier.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblNameSupplier.Location = New System.Drawing.Point(88, 22)
        Me.LblNameSupplier.Name = "LblNameSupplier"
        Me.LblNameSupplier.Size = New System.Drawing.Size(448, 21)
        Me.LblNameSupplier.TabIndex = 0
        '
        'BttnAceptar
        '
        Me.BttnAceptar.Location = New System.Drawing.Point(399, 418)
        Me.BttnAceptar.Name = "BttnAceptar"
        Me.BttnAceptar.Size = New System.Drawing.Size(75, 22)
        Me.BttnAceptar.TabIndex = 5
        Me.BttnAceptar.Text = "Aceptar"
        '
        'BttnCancel
        '
        Me.BttnCancel.Location = New System.Drawing.Point(480, 419)
        Me.BttnCancel.Name = "BttnCancel"
        Me.BttnCancel.Size = New System.Drawing.Size(75, 21)
        Me.BttnCancel.TabIndex = 6
        Me.BttnCancel.Text = "Cancelar"
        '
        'frmChangeSupplier
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.GrBoxSupplier)
        Me.Controls.Add(Me.GrBoxItems)
        Me.Controls.Add(Me.GrBoxInvoice)
        Me.Controls.Add(Me.BttnAceptar)
        Me.Controls.Add(Me.BttnCancel)
        Me.Name = "frmChangeSupplier"
        Me.Size = New System.Drawing.Size(570, 444)
        Me.Controls.SetChildIndex(Me.BttnCancel, 0)
        Me.Controls.SetChildIndex(Me.BttnAceptar, 0)
        Me.Controls.SetChildIndex(Me.GrBoxInvoice, 0)
        Me.Controls.SetChildIndex(Me.GrBoxItems, 0)
        Me.Controls.SetChildIndex(Me.GrBoxSupplier, 0)
        Me.GrBoxInvoice.ResumeLayout(false)
        Me.GrBoxInvoice.PerformLayout
        Me.GrBoxItems.ResumeLayout(false)
        CType(Me.dtgItems,System.ComponentModel.ISupportInitialize).EndInit
        Me.GrBoxSupplier.ResumeLayout(false)
        Me.GrBoxSupplier.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmChangeSupplier_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbDeActivatedEdition()
            Call gTlbDeActivateNavigation()
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            Call gTlbSaveToolBarState(Me.Name)

            Call mLoadTravelAgencyBranches()

        End Sub

        Private Sub BttnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BttnSearch.Click
            Dim oinvoice As New Billing.clsInvoice
            Dim dsInvoice As DataSet

            oinvoice.UdlFileName = gstrBackOfficeUDLName
            oinvoice.TravelAgencyBranchId = Me.CmbBoxBranches.SelectedValue
            oinvoice.Number = Me.TxtInvoiceNumber.Text

            dsInvoice = oinvoice.ListChangeSupplier()
            If dsInvoice.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("Factura no Encontrada y/o Anulada", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                dtgItems.DataSource = Nothing

            Else

                If Not IsNothing(dsInvoice) Then

                    With dtgItems.TableStyles(0)
                        .MappingName = dsInvoice.Tables(0).TableName
                        .GridColumnStyles(0).MappingName = "Name"
                        .GridColumnStyles(1).MappingName = "InvoiceNumber"
                        .GridColumnStyles(2).MappingName = "InvoiceDate"
                        .GridColumnStyles(3).MappingName = "AmadeusValidationValue"
                        .GridColumnStyles(4).MappingName = "Fare"
                        .GridColumnStyles(5).MappingName = "FareWithTaxes"
                        .GridColumnStyles(6).MappingName = "NameSupplier"
                        .GridColumnStyles(7).MappingName = "FileDetailID"
                        .GridColumnStyles(8).MappingName = "SupplierID"
                        .GridColumnStyles(9).MappingName = "ThirdPartyID"
                        .GridColumnStyles(10).MappingName = "TravelAgyBranchId"

                    End With
                    dtgItems.DataSource = dsInvoice.Tables(0)
                End If
            End If

        End Sub

        Private Sub dtgItems_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtgItems.DoubleClick
            If dtgItems.VisibleRowCount > 0 Then
                Me.LblNameSupplier.Text = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 6)

                intBranchID = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 10)
                intFileDetailID = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 7)
                intSupplierID = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 8)
                intThirdpartyID = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 9)
                strinvoiceNumber = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 1)
            End If
        End Sub

        Private Sub dtgItems_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtgItems.Click
            If dtgItems.VisibleRowCount > 0 Then
                Me.LblNameSupplier.Text = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 6)

                intBranchID = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 10)
                intFileDetailID = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 7)
                intSupplierID = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 8)
                intThirdpartyID = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 9)
                strinvoiceNumber = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 1)
            End If
        End Sub

        Private Sub BttnSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BttnSearchSupplier.Click
            Dim objfrmSearchCustomer As New frmCustomerSearch

            objfrmSearchCustomer.SearchName = "Proveedores"
            objfrmSearchCustomer.ThirdPartyTypeID = 2
            objfrmSearchCustomer.LastName = False
            objfrmSearchCustomer.ShowDialog()

            If objfrmSearchCustomer.OK = True Then
                LblNewSupplier.Tag = objfrmSearchCustomer.SupplierID
                TxtNewSupplier.Text = objfrmSearchCustomer.Supplier.AmadeusIataCode
                LblNewSupplier.Text = objfrmSearchCustomer.ThirdPartyName
                intThirdPartyNewID = objfrmSearchCustomer.Supplier.ThirdPartyID
                objfrmSearchCustomer = Nothing
            End If
        End Sub

        Private Sub BttnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BttnAceptar.Click
            Dim strSerie As String
            Dim strNumero As String
            Dim strAmadeusValidation As String
            Dim intExitTkt As Integer
            Dim strTxtLog As String
            Dim objParameter As SqlClient.SqlParameter
            Dim objAuditoria As LogAuditoria.clsLog

            strNumero = "0"
            strSerie = "0"

            If mValidate() = True Then
                If Len(Me.TxtNewSupplier.Text) > 0 Then
                    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.SPName = "sp_UpdateSupplierInvoice"

                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                    objParameters = New Collection

                    strAmadeusValidation = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 3)
                    strTxtLog = "Factura " & strinvoiceNumber & " Inicial " & LblNameSupplier.Text & " Final " & LblNewSupplier.Text

                    intExitTkt = 0

                    If Len(strAmadeusValidation) > 0 Then
                        intExitTkt = 1
                    End If


                    AddParameter("@intFileDetailID", DbType.Int64, intFileDetailID, ParameterDirection.Input)
                    AddParameter("@intSupplierID", DbType.Int64, LblNewSupplier.Tag, ParameterDirection.Input)
                    AddParameter("@intThirdpartyNewID", DbType.Int64, intThirdPartyNewID, ParameterDirection.Input)
                    AddParameter("@intThirdpartyID", DbType.Int64, intThirdpartyID, ParameterDirection.Input)
                    AddParameter("@intBranchID", DbType.Int64, intBranchID, ParameterDirection.Input)
                    AddParameter("@strSerie", DbType.String, strSerie, ParameterDirection.Input)
                    AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                    AddParameter("@InvoiceNumber", DbType.String, strinvoiceNumber, ParameterDirection.Input)
                    AddParameter("@intTKT", DbType.Int32, intExitTkt, ParameterDirection.Input)
                    ' [aarguelles 02/01/2009] Req 008
                    ' Nuevo parámetro que indica si existe más de un item por proveedor en la factura
                    ' 0 -> Solo existe 1
                    ' 1 -> Existe más de uno
                    AddParameter("@intCount", DbType.Int32, 0, ParameterDirection.InputOutput)
                    ' Fin [aarguelles 02/01/2009]
                    AddParameter("@intOK", DbType.Int32, 0, ParameterDirection.InputOutput)

                    If objDatabase.ExecuteSP(objParameters) Then

                        objAuditoria = New LogAuditoria.clsLog

                        objParameter = objParameters.Item(objParameters.Count)

                        If objParameter.Value = 1 Then

                            objAuditoria.DocumentValue = strTxtLog
                            objAuditoria.TypeCode = 181
                            objAuditoria.User = gstrUsuario

                            objAuditoria.UdlFileName = gstrBackOfficeUDLName
                            objAuditoria.Save()
                            ' [aarguelles 02/01/2009]
                            ' Se muestra al usuario el mensaje de notificación correspondiente en caso de que tenga 
                            ' que modificar manualmente
                            If objParameters.Item(objParameters.Count - 1).Value Then
                                MsgBox("Proveedor Modificado. Realizar cambio de proveedor en el documento contable", MsgBoxStyle.Exclamation)
                            Else
                                MsgBox("Proveedor Modificado")
                            End If
                        ElseIf objParameter.Value = 2 Then
                            MsgBox("Error, Proveedor no esta configurado como nacional")
                        ElseIf objParameter.Value = 3 Then
                            MsgBox("Error, Proveedor no esta configurado como internacional")
                        Else
                            MsgBox("Error, por favor revise los cierres, e intente nuevamente")
                        End If
                    Else
                        MsgBox("Error " & _
                              objDatabase.ErrorNumber.ToString & _
                              objDatabase.ErrorDescription)
                    End If
                Else
                    MsgBox("No seleccionó factura para cambio de Proveedor")
                End If
            End If
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.LblNameSupplier.Text) = 0 Then
                MsgBox("Falta Selecionar el Proveedor a Cambiar")
                mValidate = False
                Exit Function
            End If
        End Function

        Private Sub mLoadTravelAgencyBranches()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim drRow As DataRow
            Dim intIndex As Integer

            dtDataTable = New DataTable("TravelAgencyBranches")
            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = Nothing

            If gcolTravelAgencyBranches.Count > 1 Then
                drRow = dtDataTable.NewRow
                drRow("ID") = 0
                drRow("Name") = "Todas"
                dtDataTable.Rows.Add(drRow)

                Me.CmbBoxBranches.Enabled = True
            End If

            For intIndex = 1 To gcolTravelAgencyBranches.Count
                drRow = dtDataTable.NewRow
                drRow("ID") = gcolTravelAgencyBranches.Item(intIndex).ID
                drRow("Name") = gcolTravelAgencyBranches.Item(intIndex).Name
                dtDataTable.Rows.Add(drRow)
            Next

            Me.CmbBoxBranches.DataSource = dtDataTable
            Me.CmbBoxBranches.DisplayMember = "Name"
            Me.CmbBoxBranches.ValueMember = "ID"
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 ' Buscar
                Case 5 'Nuevo
                Case 6 'Editar
                Case 7 'Grabar
                Case 8 'Deshacer
                Case 9 'Borrar
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub BttnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BttnCancel.Click
            RaiseEvent Desechar(Me.tagID)
            Me.Dispose()
        End Sub

        'Private Sub frmChangeSupplier_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmChangeSupplier_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub
    End Class

End Namespace
