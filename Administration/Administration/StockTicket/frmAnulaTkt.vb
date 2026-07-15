Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmAnulaTkt
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)


   
        Private objParameters As Collection
        Friend WithEvents TxtUtilizadoPor As System.Windows.Forms.TextBox
        Friend WithEvents lblUtilizado As System.Windows.Forms.Label
        Friend WithEvents cmdBuscaUtilizado As IntegraMenuUserC.uscIntegraBoton
        Private datInitial As Date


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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents txtSerie As System.Windows.Forms.TextBox
        Friend WithEvents txtNumero As System.Windows.Forms.TextBox
        Friend WithEvents txtAereo As System.Windows.Forms.TextBox
        Friend WithEvents datFecha As System.Windows.Forms.DateTimePicker
        Friend WithEvents cboTiqueteador As System.Windows.Forms.ComboBox
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdBusca As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents CmbTicketType As System.Windows.Forms.ComboBox
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents cboSpecialStock As System.Windows.Forms.ComboBox
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents cboProducto As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAnulaTkt))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cmdBuscaUtilizado = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.TxtUtilizadoPor = New System.Windows.Forms.TextBox()
            Me.lblUtilizado = New IntegraMenuUserC.uscLabel()
            Me.cboProducto = New System.Windows.Forms.ComboBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.cboSpecialStock = New System.Windows.Forms.ComboBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.CmbTicketType = New System.Windows.Forms.ComboBox()
            Me.cboTiqueteador = New System.Windows.Forms.ComboBox()
            Me.datFecha = New System.Windows.Forms.DateTimePicker()
            Me.txtNumero = New System.Windows.Forms.TextBox()
            Me.txtSerie = New System.Windows.Forms.TextBox()
            Me.cmdBusca = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtAereo = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.GroupBox1.SuspendLayout()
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
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cmdBuscaUtilizado)
            Me.GroupBox1.Controls.Add(Me.TxtUtilizadoPor)
            Me.GroupBox1.Controls.Add(Me.lblUtilizado)
            Me.GroupBox1.Controls.Add(Me.cboProducto)
            Me.GroupBox1.Controls.Add(Me.Label8)
            Me.GroupBox1.Controls.Add(Me.cboSpecialStock)
            Me.GroupBox1.Controls.Add(Me.Label7)
            Me.GroupBox1.Controls.Add(Me.CmbTicketType)
            Me.GroupBox1.Controls.Add(Me.cboTiqueteador)
            Me.GroupBox1.Controls.Add(Me.datFecha)
            Me.GroupBox1.Controls.Add(Me.txtNumero)
            Me.GroupBox1.Controls.Add(Me.txtSerie)
            Me.GroupBox1.Controls.Add(Me.cmdBusca)
            Me.GroupBox1.Controls.Add(Me.txtAereo)
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.Label6)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 55)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(391, 264)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'cmdBuscaUtilizado
            '
            Me.cmdBuscaUtilizado.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdBuscaUtilizado.Location = New System.Drawing.Point(216, 102)
            Me.cmdBuscaUtilizado.Name = "cmdBuscaUtilizado"
            Me.cmdBuscaUtilizado.Size = New System.Drawing.Size(24, 21)
            Me.cmdBuscaUtilizado.TabIndex = 6
            Me.cmdBuscaUtilizado.Text = "..."
            '
            'TxtUtilizadoPor
            '
            Me.TxtUtilizadoPor.Location = New System.Drawing.Point(163, 102)
            Me.TxtUtilizadoPor.MaxLength = 6
            Me.TxtUtilizadoPor.Name = "TxtUtilizadoPor"
            Me.TxtUtilizadoPor.Size = New System.Drawing.Size(47, 20)
            Me.TxtUtilizadoPor.TabIndex = 5
            '
            'lblUtilizado
            '
            Me.lblUtilizado.Location = New System.Drawing.Point(20, 103)
            Me.lblUtilizado.Name = "lblUtilizado"
            Me.lblUtilizado.Size = New System.Drawing.Size(70, 17)
            Me.lblUtilizado.TabIndex = 14
            Me.lblUtilizado.Text = "Utilizado por"
            Me.lblUtilizado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'cboProducto
            '
            Me.cboProducto.DropDownWidth = 300
            Me.cboProducto.Enabled = False
            Me.cboProducto.ItemHeight = 13
            Me.cboProducto.Location = New System.Drawing.Point(163, 234)
            Me.cboProducto.Name = "cboProducto"
            Me.cboProducto.Size = New System.Drawing.Size(222, 21)
            Me.cboProducto.TabIndex = 11
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(20, 237)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(72, 13)
            Me.Label8.TabIndex = 13
            Me.Label8.Text = "Sub Producto"
            Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'cboSpecialStock
            '
            Me.cboSpecialStock.ItemHeight = 13
            Me.cboSpecialStock.Location = New System.Drawing.Point(163, 207)
            Me.cboSpecialStock.Name = "cboSpecialStock"
            Me.cboSpecialStock.Size = New System.Drawing.Size(222, 21)
            Me.cboSpecialStock.TabIndex = 10
            '
            'Label7
            '
            Me.Label7.Location = New System.Drawing.Point(20, 201)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(104, 30)
            Me.Label7.TabIndex = 11
            Me.Label7.Text = "Tiquetes Promoción"
            Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'CmbTicketType
            '
            Me.CmbTicketType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.CmbTicketType.Location = New System.Drawing.Point(163, 128)
            Me.CmbTicketType.Name = "CmbTicketType"
            Me.CmbTicketType.Size = New System.Drawing.Size(136, 21)
            Me.CmbTicketType.TabIndex = 7
            '
            'cboTiqueteador
            '
            Me.cboTiqueteador.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTiqueteador.ItemHeight = 13
            Me.cboTiqueteador.Location = New System.Drawing.Point(163, 181)
            Me.cboTiqueteador.Name = "cboTiqueteador"
            Me.cboTiqueteador.Size = New System.Drawing.Size(222, 21)
            Me.cboTiqueteador.TabIndex = 9
            '
            'datFecha
            '
            Me.datFecha.CustomFormat = "dd/MM/yyyy"
            Me.datFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.datFecha.Location = New System.Drawing.Point(163, 155)
            Me.datFecha.Name = "datFecha"
            Me.datFecha.Size = New System.Drawing.Size(136, 20)
            Me.datFecha.TabIndex = 8
            '
            'txtNumero
            '
            Me.txtNumero.Location = New System.Drawing.Point(163, 76)
            Me.txtNumero.MaxLength = 6
            Me.txtNumero.Name = "txtNumero"
            Me.txtNumero.Size = New System.Drawing.Size(100, 20)
            Me.txtNumero.TabIndex = 4
            '
            'txtSerie
            '
            Me.txtSerie.Location = New System.Drawing.Point(163, 50)
            Me.txtSerie.MaxLength = 4
            Me.txtSerie.Name = "txtSerie"
            Me.txtSerie.Size = New System.Drawing.Size(100, 20)
            Me.txtSerie.TabIndex = 3
            '
            'cmdBusca
            '
            Me.cmdBusca.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdBusca.Location = New System.Drawing.Point(217, 24)
            Me.cmdBusca.Name = "cmdBusca"
            Me.cmdBusca.Size = New System.Drawing.Size(24, 21)
            Me.cmdBusca.TabIndex = 2
            Me.cmdBusca.Text = "..."
            '
            'txtAereo
            '
            Me.txtAereo.Location = New System.Drawing.Point(163, 24)
            Me.txtAereo.MaxLength = 3
            Me.txtAereo.Name = "txtAereo"
            Me.txtAereo.Size = New System.Drawing.Size(48, 20)
            Me.txtAereo.TabIndex = 1
            '
            'Label5
            '
            Me.Label5.AllowDrop = True
            Me.Label5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(20, 183)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(64, 13)
            Me.Label5.TabIndex = 8
            Me.Label5.Text = "Tiqueteador"
            Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(20, 159)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(104, 15)
            Me.Label4.TabIndex = 7
            Me.Label4.Text = "Fecha de anulación"
            Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'Label6
            '
            Me.Label6.Location = New System.Drawing.Point(20, 129)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(32, 15)
            Me.Label6.TabIndex = 6
            Me.Label6.Text = "Tipo"
            Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(20, 77)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(48, 15)
            Me.Label3.TabIndex = 3
            Me.Label3.Text = "Número"
            Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(20, 51)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(32, 15)
            Me.Label2.TabIndex = 2
            Me.Label2.Text = "Serie"
            Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(20, 26)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(56, 15)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Aerolinea"
            Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'cmdAceptar
            '
            Me.cmdAceptar.Location = New System.Drawing.Point(314, 325)
            Me.cmdAceptar.Name = "cmdAceptar"
            Me.cmdAceptar.Size = New System.Drawing.Size(75, 21)
            Me.cmdAceptar.TabIndex = 12
            Me.cmdAceptar.Text = "Aceptar"
            '
            'frmAnulaTkt
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.cmdAceptar)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmAnulaTkt"
            Me.Size = New System.Drawing.Size(412, 351)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.cmdAceptar, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub
#End Region
        Private Sub frmAnulaTkt_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)

            Call gTlbSaveToolBarState(Me.Name)

            RemoveHandler CmbTicketType.SelectedIndexChanged, AddressOf CmbTicketType_SelectedIndexChanged
            Call gLoadComboBoxWithBasicTables("TicketType", Me.CmbTicketType)
            AddHandler CmbTicketType.SelectedIndexChanged, AddressOf CmbTicketType_SelectedIndexChanged

            ' fecha de cierre
            Dim objDatabase As DataBaseCompV2.clsDbOperation
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            objDatabase = New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = gstrBackOfficeUDLName
            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID
            Dim intDay As Integer
            Dim intMonth As Integer
            Dim intYear As Integer
            objDateOfClosing.Load()
            intDay = objDateOfClosing.Day
            intMonth = objDateOfClosing.Month
            intYear = objDateOfClosing.Year
            objDateOfClosing = Nothing
            datInitial = New Date(intYear, intMonth, intDay)
            datInitial = DateAdd(DateInterval.Day, 1, datInitial)

            Dim objEmployee As New Employees.clsEmployees
            Dim objDataset As DataSet

            Try
                With objEmployee
                    .UdlFileName = gstrBackOfficeUDLName
                    '.ThirdParty.ThirdPartyTypeID = 3
                    .EmployeeTypeID = 2
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    .ThirdParty.DocumentNumber = "%"
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"

                    objDataset = .List()
                End With

                Me.cboTiqueteador.DataSource = Nothing
                Me.cboTiqueteador.Items.Clear()

                Me.cboTiqueteador.DataSource = objDataset.Tables(0)
                Me.cboTiqueteador.DisplayMember = "EmployeeName"
                Me.cboTiqueteador.ValueMember = "ID"

                If Me.cboTiqueteador.Items.Count > 0 Then
                    Me.cboTiqueteador.SelectedIndex = 0
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

            'objDataset = nothing

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub


        Private Sub txtAereo_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAereo.Leave
            Dim objSupplier As New Suppliers.clsSuppliers

            Try
                If Len(Me.txtAereo.Text) > 0 Then
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .AmadeusIataCode = Me.txtAereo.Text

                        Dim uu As Boolean

                        uu = .LoadIataCode()
                        If uu Then
                            'Me.txtAereo.Text = .AmadeusIataCode
                            Me.txtAereo.Tag = .ID
                            Me.Label1.Tag = .ThirdPartyID
                        Else
                            Call cmdBusca_Click(sender, e)
                        End If
                    End With
                    'Else
                    ' Call cmdBusca_Click(sender, e)
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub cmdBusca_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdBusca.Click
            Dim objFormSerachCustomer As New frmCustomerSearch
            objFormSerachCustomer.SearchName = "Proveedores"
            objFormSerachCustomer.ThirdPartyTypeID = 2
            objFormSerachCustomer.LastName = False

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                Me.txtAereo.Tag = objFormSerachCustomer.SupplierID
                Me.txtAereo.Text = objFormSerachCustomer.Supplier.AmadeusIataCode
                Me.Label1.Tag = objFormSerachCustomer.Supplier.ThirdPartyID
            Else
                Me.txtAereo.Tag = 0
                Me.Label1.Tag = 0
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

            If Me.datFecha.Value < datInitial Then

                MessageBox.Show("La fecha debe ser mayor al cierre contable", _
                "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.datFecha.Focus()
                Exit Sub

            End If

            Dim objStock As New StockTicket.clsStockTicket
            Dim blnValidate As Integer
            Try
                If mValidate() = True Then
                    If Len(Me.txtAereo.Text) = 0 Then
                        MessageBox.Show("Debe Selecionar el proveedor", "Anulación Tiquete Manual", MessageBoxButtons.OK)
                        Exit Sub
                    End If

                    If Len(Me.txtAereo.Text) = 0 Then
                        MessageBox.Show("Debe Selecionar Utilizado Por", "Anulación Tiquete Manual", MessageBoxButtons.OK)
                        Exit Sub
                    End If

                    With objStock
                        .UdlFileName = gstrBackOfficeUDLName
                        .ProductStateId = 6
                        .SerieNumber = Me.txtSerie.Text
                        .SupplierId = Me.txtAereo.Tag
                        .TicketNumber = Me.txtNumero.Text
                        .UseDate = Me.datFecha.Value
                        .AgencyBranchId = gintTravelAgencyBranchID
                        .TicketTypeID = Me.CmbTicketType.SelectedValue
                        .TicketPromotion = Me.cboSpecialStock.SelectedValue
                        .UseSupplierId = Me.TxtUtilizadoPor.Tag

                        If Me.cboProducto.Enabled = True Then
                            .SubProductID = Me.cboProducto.SelectedValue
                        Else
                            .SubProductID = -1
                        End If

                        blnValidate = .TicketCancellation(Me.cboTiqueteador.SelectedValue, gstrUsuario)
                        If blnValidate = 0 Then
                            MsgBox("No se pudo Anular, el Tiquete está en ventas o no existe")
                        ElseIf blnValidate = 2 Then
                            MsgBox("No se pudo Anular, por favor verifique los datos de entrada")
                        End If
                    End With

                    If MessageBox.Show("Desea Anular Otro Tiquete", "Información", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        Me.txtAereo.Text = ""
                        Me.txtAereo.Tag = 0
                        Me.txtSerie.Text = ""
                        Me.txtNumero.Text = ""
                        Me.cboTiqueteador.SelectedIndex = 0
                        Me.cboSpecialStock.SelectedIndex = 0
                    Else
                        RaiseEvent Desechar(Me.tagID)
                        Me.Dispose()
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objStock = Nothing
            End Try
        End Sub

        Private Sub txtAereo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAereo.TextChanged
            If txtAereo.Text.Length = 3 Then
                txtSerie.Focus()
                LoadSpecialStock()
            End If
        End Sub

        Private Sub txtSerie_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSerie.TextChanged
            If txtSerie.Text.Length = 4 Then
                txtNumero.Focus()
            End If
        End Sub

        Private Function mValidate() As Boolean
            Dim objStock As New StockTicket.clsStockTicket
            Dim dsTicket As DataSet
            mValidate = True

            Try
                With objStock
                    .UdlFileName = gstrBackOfficeUDLName
                    .StockTypeID = 0
                    .TravelAgencyID = gintTravelAgencyID
                    .SupplierId = 0
                    .SerieNumber = LTrim(Me.txtSerie.Text)
                    .TicketNumber = LTrim(Me.txtNumero.Text)
                    .AcronymSupplier = LTrim(Me.txtAereo.Text)
                    dsTicket = .List

                    If dsTicket.Tables(0).Rows.Count > 0 Then
                        If dsTicket.Tables(0).Rows.Count = 1 Then
                            Select Case dsTicket.Tables(0).Rows(0).Item("ProductStateId")
                                Case 1
                                    MessageBox.Show("Tiquete Facturado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    mValidate = False
                                    Exit Function
                                Case 3
                                    MessageBox.Show("Tiquete Anulado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    mValidate = False
                                    Exit Function
                                Case 4
                                    MessageBox.Show("Tiquete Reembolsado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    mValidate = False
                                    Exit Function
                                Case 5
                                    MessageBox.Show("Tiquete en Proceso de facturación no se puede anular", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    mValidate = False
                                    Exit Function
                                Case 6
                                    MessageBox.Show("Tiquete Anulado Manualmente", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    mValidate = False
                                    Exit Function
                            End Select

                            If Me.CmbTicketType.SelectedValue = 1 Then
                                Select Case dsTicket.Tables(0).Rows(0).Item("StockTypeID")
                                    Case 2
                                        MessageBox.Show("El Tiquete no corresponde al Tipo seleccionado ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                        mValidate = False
                                        Exit Function
                                    Case 4
                                        MessageBox.Show("El Tiquete no corresponde al Tipo seleccionado ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                        mValidate = False
                                        Exit Function
                                End Select
                            ElseIf Me.CmbTicketType.SelectedValue = 2 Then
                                Select Case dsTicket.Tables(0).Rows(0).Item("StockTypeID")
                                    Case 1
                                        MessageBox.Show("El Tiquete no corresponde al Tipo seleccionado ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                        mValidate = False
                                        Exit Function
                                    Case 4
                                        MessageBox.Show("El Tiquete no corresponde al Tipo seleccionado ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                        mValidate = False
                                        Exit Function
                                End Select
                            ElseIf Me.CmbTicketType.SelectedValue = 3 Then
                                Select Case dsTicket.Tables(0).Rows(0).Item("StockTypeID")
                                    Case 1
                                        MessageBox.Show("El Tiquete no corresponde al Tipo seleccionado ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                        mValidate = False
                                        Exit Function
                                    Case 2
                                        MessageBox.Show("El Tiquete no corresponde al Tipo seleccionado ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                        mValidate = False
                                        Exit Function
                                    Case 3
                                        MessageBox.Show("El Tiquete no corresponde al Tipo seleccionado ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                        mValidate = False
                                        Exit Function
                                End Select
                            End If
                        Else
                            MessageBox.Show("Hay más de un tiquete en la base de datos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            mValidate = False
                            Exit Function
                        End If
                    Else
                        MessageBox.Show("No Existe ese tiquete en la base de datos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        mValidate = False
                        Exit Function
                    End If
                End With

                If Me.CmbTicketType.SelectedValue = 3 And IsNothing(Me.cboProducto.DataSource) Then
                    MessageBox.Show("No hay Sub Productos para la anulacion de este Voucher", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Function

        Private Sub txtNumero_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNumero.TextChanged
            If Len(Me.txtNumero.Text) >= 6 Then Me.CmbTicketType.Focus()
        End Sub

        Private Function LoadSpecialStock()
            Dim oSpecialStock As New StockSpecial.clsStockSpecial
            Dim mdsSpecialStock As DataSet
            Dim rc As DataRowCollection
            Dim newRow As DataRow

            oSpecialStock.UdlFileName = gstrBackOfficeUDLName
            oSpecialStock.SupplierID = 0
            oSpecialStock.TravelAgencyID = gintTravelAgencyID
            mdsSpecialStock = oSpecialStock.List
            'Adicionar el item Ninguno
            rc = mdsSpecialStock.Tables(0).Rows
            newRow = mdsSpecialStock.Tables(0).NewRow()
            newRow(0) = "-1"
            newRow(1) = "Ninguno"
            If Not IsNothing(Me.txtAereo.Tag) Then
                newRow(2) = Me.txtAereo.Tag
            End If


            newRow(3) = ""
            rc.Add(newRow)

            If Not IsNothing(mdsSpecialStock) Then
                Dim dvSpecialStock As DataView
                If Not txtAereo.Text Is Nothing Then
                    dvSpecialStock = New DataView(mdsSpecialStock.Tables(0), "SupplierID=" & Me.txtAereo.Tag, "", DataViewRowState.CurrentRows)
                    cboSpecialStock.DataSource = dvSpecialStock
                    cboSpecialStock.DisplayMember = "Name"
                    cboSpecialStock.ValueMember = "ID"
                End If
            End If
        End Function
        Private Function LoadSpecialStockUtilizado()
            Dim oSpecialStock As New StockSpecial.clsStockSpecial
            Dim mdsSpecialStock As DataSet
            Dim rc As DataRowCollection
            Dim newRow As DataRow

            oSpecialStock.UdlFileName = gstrBackOfficeUDLName
            oSpecialStock.SupplierID = 0
            oSpecialStock.TravelAgencyID = gintTravelAgencyID
            mdsSpecialStock = oSpecialStock.List
            'Adicionar el item Ninguno
            rc = mdsSpecialStock.Tables(0).Rows
            newRow = mdsSpecialStock.Tables(0).NewRow()
            newRow(0) = "-1"
            newRow(1) = "Ninguno"
            If Not IsNothing(Me.TxtUtilizadoPor.Tag) Then
                newRow(2) = Me.TxtUtilizadoPor.Tag
            End If


            newRow(3) = ""
            rc.Add(newRow)

            If Not IsNothing(mdsSpecialStock) Then
                Dim dvSpecialStock As DataView
                If Not TxtUtilizadoPor.Text Is Nothing Then
                    dvSpecialStock = New DataView(mdsSpecialStock.Tables(0), "SupplierID=" & Me.TxtUtilizadoPor.Tag, "", DataViewRowState.CurrentRows)
                    cboSpecialStock.DataSource = dvSpecialStock
                    cboSpecialStock.DisplayMember = "Name"
                    cboSpecialStock.ValueMember = "ID"
                End If
            End If
        End Function
        Private Sub CmbTicketType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbTicketType.SelectedIndexChanged
            If Me.CmbTicketType.SelectedValue = 3 Then
                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetSubproductSupplier"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection
                AddParameter("@ThirdPartyID", DbType.Int32, Me.Label1.Tag, ParameterDirection.Input)
                AddParameter("@intVoucher", DbType.Int32, 1, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then
                    Dim dsAuxiliar As DataSet
                    dsAuxiliar = objDatabase.Dataset

                    Me.cboProducto.DataSource = dsAuxiliar.Tables(0)
                    Me.cboProducto.DisplayMember = "Description"
                    Me.cboProducto.ValueMember = "Id"
                    Me.cboProducto.Enabled = True
                Else
                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)
                End If
            Else
                Me.cboProducto.DataSource = Nothing
                Me.cboProducto.Enabled = False
            End If
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub datFecha_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles datFecha.Leave

            If Me.datFecha.Value < datInitial Then

                MessageBox.Show("La fecha debe ser mayor al cierre contable", _
                "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.datFecha.Focus()

            End If

        End Sub

        Private Sub cmdBuscaUtilizado_Click(sender As System.Object, e As System.EventArgs) Handles cmdBuscaUtilizado.Click
            Dim objFormSerachCustomer As New frmCustomerSearch
            objFormSerachCustomer.SearchName = "Proveedores"
            objFormSerachCustomer.ThirdPartyTypeID = 2
            objFormSerachCustomer.LastName = False

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                Me.TxtUtilizadoPor.Tag = objFormSerachCustomer.SupplierID
                Me.TxtUtilizadoPor.Text = objFormSerachCustomer.Supplier.AmadeusIataCode
                Me.lblUtilizado.Tag = objFormSerachCustomer.Supplier.ThirdPartyID
            Else
                Me.TxtUtilizadoPor.Tag = 0
                Me.lblUtilizado.Tag = 0
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub TxtUtilizadoPor_Leave(sender As Object, e As System.EventArgs) Handles TxtUtilizadoPor.Leave
            Dim objSupplier As New Suppliers.clsSuppliers

            Try
                If Len(Me.TxtUtilizadoPor.Text) > 0 Then
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .AmadeusIataCode = Me.TxtUtilizadoPor.Text

                        Dim uu As Boolean

                        uu = .LoadIataCode()
                        If uu Then
                            'Me.txtAereo.Text = .AmadeusIataCode
                            Me.TxtUtilizadoPor.Tag = .ID
                            Me.lblUtilizado.Tag = .ThirdPartyID
                        Else
                            Call cmdBuscaUtilizado_Click(sender, e)
                        End If
                    End With
                    'Else
                    ' Call cmdBusca_Click(sender, e)
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub TxtUtilizadoPor_TextChanged(sender As System.Object, e As System.EventArgs) Handles TxtUtilizadoPor.TextChanged
            If TxtUtilizadoPor.Text.Length = 3 Then
                CmbTicketType.Focus()
                LoadSpecialStockUtilizado()
            End If
        End Sub
    End Class
End Namespace

