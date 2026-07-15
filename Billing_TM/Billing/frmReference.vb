Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Billing_IO
    Public Class frmReference
        'Inherits IntegraMenuUserC.IntegraForm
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
        Friend WithEvents tabReferebce As System.Windows.Forms.TabControl
        Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
        Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
        Friend WithEvents grdListReference As System.Windows.Forms.DataGrid
        Friend WithEvents cmdPrintReference As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdFilesDetails As System.Windows.Forms.DataGrid
        Friend WithEvents lblDocumentNumber As System.Windows.Forms.Label
        Friend WithEvents lblCustomerName As System.Windows.Forms.Label
        Friend WithEvents lblAgentName As System.Windows.Forms.Label
        Friend WithEvents lblSalesManName As System.Windows.Forms.Label
        Friend WithEvents lblExpirationDate As System.Windows.Forms.Label
        Friend WithEvents lblReferenceDate As System.Windows.Forms.Label
        Friend WithEvents lblObservation As System.Windows.Forms.Label
        Friend WithEvents lblSalesTypeName As System.Windows.Forms.Label
        Friend WithEvents lblCoin As System.Windows.Forms.Label
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmReference))
            Me.tabReferebce = New System.Windows.Forms.TabControl()
            Me.TabPage1 = New System.Windows.Forms.TabPage()
            Me.cmdPrintReference = New IntegraMenuUserC.uscIntegraBoton()
            Me.grdListReference = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.TabPage2 = New System.Windows.Forms.TabPage()
            Me.lblCoin = New IntegraMenuUserC.uscLabel()
            Me.lblSalesTypeName = New IntegraMenuUserC.uscLabel()
            Me.lblObservation = New IntegraMenuUserC.uscLabel()
            Me.lblReferenceDate = New IntegraMenuUserC.uscLabel()
            Me.lblExpirationDate = New IntegraMenuUserC.uscLabel()
            Me.lblSalesManName = New IntegraMenuUserC.uscLabel()
            Me.lblAgentName = New IntegraMenuUserC.uscLabel()
            Me.lblCustomerName = New IntegraMenuUserC.uscLabel()
            Me.lblDocumentNumber = New IntegraMenuUserC.uscLabel()
            Me.grdFilesDetails = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabReferebce.SuspendLayout()
            Me.TabPage1.SuspendLayout()
            CType(Me.grdListReference, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabPage2.SuspendLayout()
            CType(Me.grdFilesDetails, System.ComponentModel.ISupportInitialize).BeginInit()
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
            'tabReferebce
            '
            Me.tabReferebce.Controls.Add(Me.TabPage1)
            Me.tabReferebce.Controls.Add(Me.TabPage2)
            Me.tabReferebce.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabReferebce.Location = New System.Drawing.Point(0, 56)
            Me.tabReferebce.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabReferebce.Name = "tabReferebce"
            Me.tabReferebce.SelectedIndex = 0
            Me.tabReferebce.Size = New System.Drawing.Size(800, 508)
            Me.tabReferebce.TabIndex = 0
            '
            'TabPage1
            '
            Me.TabPage1.Controls.Add(Me.cmdPrintReference)
            Me.TabPage1.Controls.Add(Me.grdListReference)
            Me.TabPage1.Location = New System.Drawing.Point(4, 26)
            Me.TabPage1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.TabPage1.Name = "TabPage1"
            Me.TabPage1.Size = New System.Drawing.Size(792, 478)
            Me.TabPage1.TabIndex = 0
            Me.TabPage1.Text = "Lista"
            '
            'cmdPrintReference
            '
            Me.cmdPrintReference.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdPrintReference.Location = New System.Drawing.Point(661, 439)
            Me.cmdPrintReference.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdPrintReference.Name = "cmdPrintReference"
            Me.cmdPrintReference.Size = New System.Drawing.Size(100, 27)
            Me.cmdPrintReference.TabIndex = 1
            Me.cmdPrintReference.Text = "Imprimir"
            '
            'grdListReference
            '
            Me.grdListReference.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdListReference.DataMember = ""
            Me.grdListReference.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListReference.Location = New System.Drawing.Point(11, 9)
            Me.grdListReference.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdListReference.Name = "grdListReference"
            Me.grdListReference.Size = New System.Drawing.Size(768, 419)
            Me.grdListReference.TabIndex = 0
            Me.grdListReference.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListReference
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Pre-Factura"
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Cliente"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Vencimiento"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Moneda"
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Valor"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Estado"
            Me.DataGridTextBoxColumn7.Width = 75
            '
            'TabPage2
            '
            Me.TabPage2.Controls.Add(Me.lblCoin)
            Me.TabPage2.Controls.Add(Me.lblSalesTypeName)
            Me.TabPage2.Controls.Add(Me.lblObservation)
            Me.TabPage2.Controls.Add(Me.lblReferenceDate)
            Me.TabPage2.Controls.Add(Me.lblExpirationDate)
            Me.TabPage2.Controls.Add(Me.lblSalesManName)
            Me.TabPage2.Controls.Add(Me.lblAgentName)
            Me.TabPage2.Controls.Add(Me.lblCustomerName)
            Me.TabPage2.Controls.Add(Me.lblDocumentNumber)
            Me.TabPage2.Controls.Add(Me.grdFilesDetails)
            Me.TabPage2.Location = New System.Drawing.Point(4, 26)
            Me.TabPage2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.TabPage2.Name = "TabPage2"
            Me.TabPage2.Size = New System.Drawing.Size(792, 478)
            Me.TabPage2.TabIndex = 1
            Me.TabPage2.Text = "Detalle"
            '
            'lblCoin
            '
            Me.lblCoin.AutoSize = True
            Me.lblCoin.Location = New System.Drawing.Point(21, 195)
            Me.lblCoin.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblCoin.Name = "lblCoin"
            Me.lblCoin.Size = New System.Drawing.Size(0, 17)
            Me.lblCoin.TabIndex = 9
            '
            'lblSalesTypeName
            '
            Me.lblSalesTypeName.AutoSize = True
            Me.lblSalesTypeName.Location = New System.Drawing.Point(405, 156)
            Me.lblSalesTypeName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblSalesTypeName.Name = "lblSalesTypeName"
            Me.lblSalesTypeName.Size = New System.Drawing.Size(0, 17)
            Me.lblSalesTypeName.TabIndex = 8
            '
            'lblObservation
            '
            Me.lblObservation.AutoSize = True
            Me.lblObservation.Location = New System.Drawing.Point(21, 165)
            Me.lblObservation.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblObservation.Name = "lblObservation"
            Me.lblObservation.Size = New System.Drawing.Size(0, 17)
            Me.lblObservation.TabIndex = 7
            '
            'lblReferenceDate
            '
            Me.lblReferenceDate.AutoSize = True
            Me.lblReferenceDate.Location = New System.Drawing.Point(21, 107)
            Me.lblReferenceDate.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblReferenceDate.Name = "lblReferenceDate"
            Me.lblReferenceDate.Size = New System.Drawing.Size(0, 17)
            Me.lblReferenceDate.TabIndex = 6
            '
            'lblExpirationDate
            '
            Me.lblExpirationDate.AutoSize = True
            Me.lblExpirationDate.Location = New System.Drawing.Point(405, 107)
            Me.lblExpirationDate.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblExpirationDate.Name = "lblExpirationDate"
            Me.lblExpirationDate.Size = New System.Drawing.Size(0, 17)
            Me.lblExpirationDate.TabIndex = 5
            '
            'lblSalesManName
            '
            Me.lblSalesManName.AutoSize = True
            Me.lblSalesManName.Location = New System.Drawing.Point(405, 59)
            Me.lblSalesManName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblSalesManName.Name = "lblSalesManName"
            Me.lblSalesManName.Size = New System.Drawing.Size(0, 17)
            Me.lblSalesManName.TabIndex = 4
            '
            'lblAgentName
            '
            Me.lblAgentName.AutoSize = True
            Me.lblAgentName.Location = New System.Drawing.Point(21, 59)
            Me.lblAgentName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblAgentName.Name = "lblAgentName"
            Me.lblAgentName.Size = New System.Drawing.Size(0, 17)
            Me.lblAgentName.TabIndex = 3
            '
            'lblCustomerName
            '
            Me.lblCustomerName.AutoSize = True
            Me.lblCustomerName.Location = New System.Drawing.Point(405, 9)
            Me.lblCustomerName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblCustomerName.Name = "lblCustomerName"
            Me.lblCustomerName.Size = New System.Drawing.Size(0, 17)
            Me.lblCustomerName.TabIndex = 2
            '
            'lblDocumentNumber
            '
            Me.lblDocumentNumber.AutoSize = True
            Me.lblDocumentNumber.Location = New System.Drawing.Point(21, 9)
            Me.lblDocumentNumber.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblDocumentNumber.Name = "lblDocumentNumber"
            Me.lblDocumentNumber.Size = New System.Drawing.Size(0, 17)
            Me.lblDocumentNumber.TabIndex = 1
            '
            'grdFilesDetails
            '
            Me.grdFilesDetails.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdFilesDetails.DataMember = ""
            Me.grdFilesDetails.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdFilesDetails.Location = New System.Drawing.Point(21, 244)
            Me.grdFilesDetails.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdFilesDetails.Name = "grdFilesDetails"
            Me.grdFilesDetails.Size = New System.Drawing.Size(736, 204)
            Me.grdFilesDetails.TabIndex = 0
            Me.grdFilesDetails.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdFilesDetails
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Producto"
            Me.DataGridTextBoxColumn8.Width = 150
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Documento"
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Pasajero"
            Me.DataGridTextBoxColumn10.Width = 75
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Tarifa"
            Me.DataGridTextBoxColumn11.Width = 75
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Total"
            Me.DataGridTextBoxColumn12.Width = 75
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "Reason Code"
            Me.DataGridTextBoxColumn13.Width = 75
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "Centro de Costo"
            Me.DataGridTextBoxColumn14.Width = 75
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "EmpleadoID"
            Me.DataGridTextBoxColumn15.Width = 75
            '
            'frmReference
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.tabReferebce)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmReference"
            Me.Size = New System.Drawing.Size(800, 564)
            Me.Controls.SetChildIndex(Me.tabReferebce, 0)
            Me.tabReferebce.ResumeLayout(False)
            Me.TabPage1.ResumeLayout(False)
            CType(Me.grdListReference, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabPage2.ResumeLayout(False)
            Me.TabPage2.PerformLayout()
            CType(Me.grdFilesDetails, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variable"
        Private mintRowCount As Integer
        Private mintReferenceID As Integer
        Private dsInvoice As DataSet
        Private MontoLetras As String
#End Region

        Private Sub frmReference_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.TabPage2.Enabled = False
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListReference)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListReference)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListReference, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListReference, mintRowCount)
                    Call EditItem()
                Case 4 ' Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbSaveToolBarState(Me.Name)
                    Me.TabPage2.Enabled = False
                    Me.tabReferebce.SelectedTab = Me.TabPage1
                Case 9 'Borrar
                    Call Delete()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()

        End Sub

        Private Sub EditItem()
            Dim Result As Windows.Forms.DialogResult
            If Me.tabReferebce.SelectedTab Is Me.TabPage1 Then
                If Me.grdListReference.VisibleRowCount > 0 Then
                    Result = MessageBox.Show("Las PRE-Facturas almacenadas no pueden ser modificadas" & vbNewLine &
                    "La pre-factura se presentara para Visualización, Desea Continuar?", "pre-Factura", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    If Result = DialogResult.Yes Then
                        mintReferenceID = dsInvoice.Tables(0).Rows(Me.grdListReference.CurrentCell.RowNumber).Item("ReferenceId")
                        If PopulateSaveReference(mintReferenceID) Then

                            Call gTlbDeActivateNavigation()
                            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                            Call gTlbSaveToolBarState(Me.Name)
                            Me.TabPage1.Enabled = True
                            Me.tabReferebce.SelectedTab = Me.TabPage2
                        Else
                            MessageBox.Show("Imposible cargar Pre-Factura", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End If
                Else
                    MessageBox.Show("No se encontraron items en la lista", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Else
                MessageBox.Show("Las Facturas almacenadas no pueden ser modificadas", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub

        Public Function PopulateSaveReference(ByVal intReferenceID As Integer) As Boolean
            Dim oReference As New Billing.clsReference

            oReference.ID = intReferenceID
            oReference.UdlFileName = gstrBackOfficeUDLName
            If oReference.Load Then
                Me.lblExpirationDate.Text = "Fecha Expiración: " & Format(oReference.ExpirationDate, "dd/MM/yyyy")
                Me.lblReferenceDate.Text = "Fecha Pre-Factura: " & Format(oReference.ReferenceDate, "dd/MM/yyy")
                Me.lblSalesManName.Text = "Vendedor: " & oReference.SalesManName
                Me.lblObservation.Text = "Observación: " & oReference.Observations
                Me.lblAgentName.Text = "Tiqueteador: " & oReference.AgentName
                Me.lblCoin.Text = "Moneda Pre-Factura: " & oReference.CoinIATACode
                Me.lblDocumentNumber.Text = "Identificación: " & oReference.DocumentNumber
                Me.lblCustomerName.Text = "Cliente: " & oReference.CustomerName

                Me.grdFilesDetails.DataSource = oReference.dsDetails
                With grdFilesDetails.TableStyles(0)
                    .MappingName = oReference.dsDetails.TableName
                    .GridColumnStyles(0).MappingName = "ProductName"
                    .GridColumnStyles(1).MappingName = "AmadeusValidationValue"
                    .GridColumnStyles(2).MappingName = "Pasajero"
                    .GridColumnStyles(3).MappingName = "Fare"
                    .GridColumnStyles(4).MappingName = "FareWithTaxes"
                    .GridColumnStyles(5).MappingName = "ReasonCode"
                    .GridColumnStyles(6).MappingName = "CostCenter"
                    .GridColumnStyles(7).MappingName = "EmployeeName"
                End With
                Return True
            Else
                Return False
            End If
        End Function

        Private Sub SaveItem()

        End Sub

        Private Sub Search()
            If Me.tabReferebce.SelectedTab Is Me.TabPage1 Then
                Dim objForm As New frmSearchReference
                objForm.ShowDialog()
                If objForm.SearchOk Then
                    If Not objForm.dsInvoice Is Nothing Then
                        dsInvoice = objForm.dsInvoice
                        mintRowCount = dsInvoice.Tables(0).Rows.Count - 1
                        objForm = Nothing
                        PopulateReferenceList(dsInvoice.Tables(0))
                    Else
                        MessageBox.Show("No se encontraron pre-facturas con los criterios seleccionados", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            End If
        End Sub

        Private Sub PopulateReferenceList(ByVal dtReference As DataTable)
            Me.grdListReference.DataSource = dtReference
            With grdListReference.TableStyles(0)
                .MappingName = dtReference.TableName
                .GridColumnStyles(0).MappingName = "ReferenceNumber"
                .GridColumnStyles(1).MappingName = "Nombre"
                .GridColumnStyles(2).MappingName = "ReferenceDate"
                .GridColumnStyles(3).MappingName = "ExpirationDate"
                .GridColumnStyles(4).MappingName = "CoinIATACode"
                .GridColumnStyles(5).MappingName = "ReferenceValue"
                .GridColumnStyles(6).MappingName = "Estado"
            End With
        End Sub

        Private Sub Delete()
            Dim Result As Windows.Forms.DialogResult
            Dim State As String
            If Not IsNothing(Me.grdListReference.CurrentCell) And Me.grdListReference.VisibleRowCount > 0 Then
                State = dsInvoice.Tables(0).Rows(Me.grdListReference.CurrentCell.RowNumber).Item("Estado")

                If UCase(State) = "ACTIVO" Then
                    Result = MessageBox.Show("Se dispone a anular la Pre-Factura Actual" & vbNewLine _
                    & "Este proceso no se puede deshacer, Desea Continuar?", "Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    If Result = DialogResult.Yes Then
                        mintReferenceID = dsInvoice.Tables(0).Rows(Me.grdListReference.CurrentCell.RowNumber).Item("ReferenceId")
                        CancelReference(mintReferenceID)
                    End If
                Else
                    MessageBox.Show("No puede anular una pre-factura que no se encuentre activa", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End If
        End Sub

        Private Sub CancelReference(ByVal intReferenceID As Integer)
            Dim oReference As New Billing.clsReference
            Dim Result As Windows.Forms.DialogResult
            Dim ds As DataSet
            Dim bAnulTkt As Boolean
            oReference.ID = intReferenceID
            oReference.UdlFileName = gstrBackOfficeUDLName

            Result = MessageBox.Show("Desea anular los Tiquetes contenidos en la pre-factura?", "Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If Result = DialogResult.Yes Then bAnulTkt = True
            Try
                If oReference.Cancel(bAnulTkt) Then
                    MessageBox.Show("Pre-Factura Anulada", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    oReference.Number = dsInvoice.Tables(0).Rows(Me.grdListReference.CurrentCell.RowNumber).Item("ReferenceNumber")
                    oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
                    ds = oReference.ListReference(False)
                    PopulateReferenceList(ds.Tables(0))
                Else
                    MessageBox.Show("Imposible Anular Pre-Factura", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Anular Pre-Factura", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub grdListReference_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListReference.DoubleClick
            Call EditItem()
        End Sub

        Private Sub cmdPrintReference_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrintReference.Click
            Dim enResult As Windows.Forms.DialogResult
            Dim ReferenceID As Integer
            Dim ReferenceNumber As String
            Dim dr() As DataRow
            Dim DocId As Integer
            Dim decMonto As Decimal
            Dim strIataCoin As String

            If Me.grdListReference.VisibleRowCount > 0 Then
                If Not IsNothing(Me.grdListReference.CurrentCell) Then
                    ReferenceNumber = Me.grdListReference.Item(Me.grdListReference.CurrentCell.RowNumber, 0)
                    decMonto = Me.grdListReference.Item(Me.grdListReference.CurrentCell.RowNumber, 5)
                    strIataCoin = Me.grdListReference.Item(Me.grdListReference.CurrentCell.RowNumber, 4)
                    dr = dsInvoice.Tables(0).Select("ReferenceNumber='" & ReferenceNumber & "'")
                    MontoLetras = ValorLetras(decMonto, strIataCoin)
                    If dr.GetLength(0) > 0 Then
                        ReferenceID = dr(0).Item("ReferenceId")
                        PrintReference(ReferenceID, MontoLetras)
                    End If
                Else
                    MessageBox.Show("No se encontro una pre-factura seleccionada", "Impresion pre-Facturas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                End If
            End If

        End Sub

        Private Function PrintReference(ByVal ReferenceID As Integer, ByVal Monto As String)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Try
                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Billing\rptReferenceReport.rpt")
                rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)

                rptReport.Refresh()
                rptReport.SetParameterValue("ReferenceId", ReferenceID)
                rptReport.SetParameterValue("MontoLetras", Monto)
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
            For Each MyTable In rptReport.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.Source = rptReport
            objfrmReportView.EnableOnlyPdf = True
            objfrmReportView.Show()
        End Function

        Private Sub grdListReference_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdListReference.Navigate

        End Sub
    End Class

End Namespace
