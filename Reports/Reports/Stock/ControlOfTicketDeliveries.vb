Imports CrystalDecisions.CrystalReports.Engine
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports System.IO

Namespace Reports
    Public Class frmControlOfTicketDeliveries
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
        Friend WithEvents grdFrom As System.Windows.Forms.GroupBox
        Friend WithEvents grdEven As System.Windows.Forms.GroupBox
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblFromAirline As IntegraMenuUserC.uscLabel
        Friend WithEvents lblFromSeries As IntegraMenuUserC.uscLabel
        Friend WithEvents txtFromAerline As System.Windows.Forms.TextBox
        Friend WithEvents lblFromTicket As IntegraMenuUserC.uscLabel
        Friend WithEvents btnFindSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblEvenAirline As IntegraMenuUserC.uscLabel
        Friend WithEvents btnFindEvenSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtEvenAirline As System.Windows.Forms.TextBox
        Friend WithEvents lblEvenTicekt As IntegraMenuUserC.uscLabel
        Friend WithEvents lblEvenSerie As IntegraMenuUserC.uscLabel
        Friend WithEvents cboFromSerie As System.Windows.Forms.ComboBox
        Friend WithEvents cboFromTicket As System.Windows.Forms.ComboBox
        Friend WithEvents cboEvenTicket As System.Windows.Forms.ComboBox
        Friend WithEvents cboEvenSerie As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtIata As System.Windows.Forms.TextBox
        Friend WithEvents chkTodos As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmControlOfTicketDeliveries))
        Me.grdFrom = New System.Windows.Forms.GroupBox()
        Me.cboFromTicket = New System.Windows.Forms.ComboBox()
        Me.btnFindSupplier = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtFromAerline = New System.Windows.Forms.TextBox()
        Me.lblFromTicket = New IntegraMenuUserC.uscLabel()
        Me.lblFromSeries = New IntegraMenuUserC.uscLabel()
        Me.lblFromAirline = New IntegraMenuUserC.uscLabel()
        Me.cboFromSerie = New System.Windows.Forms.ComboBox()
        Me.grdEven = New System.Windows.Forms.GroupBox()
        Me.cboEvenTicket = New System.Windows.Forms.ComboBox()
        Me.cboEvenSerie = New System.Windows.Forms.ComboBox()
        Me.btnFindEvenSupplier = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtEvenAirline = New System.Windows.Forms.TextBox()
        Me.lblEvenTicekt = New IntegraMenuUserC.uscLabel()
        Me.lblEvenSerie = New IntegraMenuUserC.uscLabel()
        Me.lblEvenAirline = New IntegraMenuUserC.uscLabel()
        Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chkTodos = New System.Windows.Forms.CheckBox()
        Me.txtIata = New System.Windows.Forms.TextBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.grdFrom.SuspendLayout
        Me.grdEven.SuspendLayout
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
        'grdFrom
        '
        Me.grdFrom.Controls.Add(Me.cboFromTicket)
        Me.grdFrom.Controls.Add(Me.btnFindSupplier)
        Me.grdFrom.Controls.Add(Me.txtFromAerline)
        Me.grdFrom.Controls.Add(Me.lblFromTicket)
        Me.grdFrom.Controls.Add(Me.lblFromSeries)
        Me.grdFrom.Controls.Add(Me.lblFromAirline)
        Me.grdFrom.Controls.Add(Me.cboFromSerie)
        Me.grdFrom.Location = New System.Drawing.Point(4, 200)
        Me.grdFrom.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdFrom.Name = "grdFrom"
        Me.grdFrom.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdFrom.Size = New System.Drawing.Size(414, 222)
        Me.grdFrom.TabIndex = 0
        Me.grdFrom.TabStop = false
        Me.grdFrom.Text = "Desde:"
        '
        'cboFromTicket
        '
        Me.cboFromTicket.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFromTicket.Location = New System.Drawing.Point(147, 150)
        Me.cboFromTicket.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboFromTicket.Name = "cboFromTicket"
        Me.cboFromTicket.Size = New System.Drawing.Size(186, 34)
        Me.cboFromTicket.TabIndex = 4
        '
        'btnFindSupplier
        '
        Me.btnFindSupplier.Location = New System.Drawing.Point(347, 44)
        Me.btnFindSupplier.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.btnFindSupplier.Name = "btnFindSupplier"
        Me.btnFindSupplier.Size = New System.Drawing.Size(52, 38)
        Me.btnFindSupplier.TabIndex = 4
        Me.btnFindSupplier.Text = "..."
        '
        'txtFromAerline
        '
        Me.txtFromAerline.Location = New System.Drawing.Point(147, 44)
        Me.txtFromAerline.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtFromAerline.MaxLength = 3
        Me.txtFromAerline.Name = "txtFromAerline"
        Me.txtFromAerline.Size = New System.Drawing.Size(186, 32)
        Me.txtFromAerline.TabIndex = 2
        '
        'lblFromTicket
        '
        Me.lblFromTicket.AutoSize = true
        Me.lblFromTicket.Location = New System.Drawing.Point(26, 156)
        Me.lblFromTicket.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblFromTicket.Name = "lblFromTicket"
        Me.lblFromTicket.Size = New System.Drawing.Size(90, 26)
        Me.lblFromTicket.TabIndex = 2
        Me.lblFromTicket.Text = "Numero"
        '
        'lblFromSeries
        '
        Me.lblFromSeries.AutoSize = true
        Me.lblFromSeries.Location = New System.Drawing.Point(26, 102)
        Me.lblFromSeries.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblFromSeries.Name = "lblFromSeries"
        Me.lblFromSeries.Size = New System.Drawing.Size(63, 26)
        Me.lblFromSeries.TabIndex = 1
        Me.lblFromSeries.Text = "Serie"
        '
        'lblFromAirline
        '
        Me.lblFromAirline.AutoSize = true
        Me.lblFromAirline.Location = New System.Drawing.Point(26, 50)
        Me.lblFromAirline.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblFromAirline.Name = "lblFromAirline"
        Me.lblFromAirline.Size = New System.Drawing.Size(104, 26)
        Me.lblFromAirline.TabIndex = 0
        Me.lblFromAirline.Text = "Aerolínea"
        '
        'cboFromSerie
        '
        Me.cboFromSerie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFromSerie.Location = New System.Drawing.Point(147, 96)
        Me.cboFromSerie.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboFromSerie.Name = "cboFromSerie"
        Me.cboFromSerie.Size = New System.Drawing.Size(186, 34)
        Me.cboFromSerie.TabIndex = 3
        '
        'grdEven
        '
        Me.grdEven.Controls.Add(Me.cboEvenTicket)
        Me.grdEven.Controls.Add(Me.cboEvenSerie)
        Me.grdEven.Controls.Add(Me.btnFindEvenSupplier)
        Me.grdEven.Controls.Add(Me.txtEvenAirline)
        Me.grdEven.Controls.Add(Me.lblEvenTicekt)
        Me.grdEven.Controls.Add(Me.lblEvenSerie)
        Me.grdEven.Controls.Add(Me.lblEvenAirline)
        Me.grdEven.Location = New System.Drawing.Point(431, 200)
        Me.grdEven.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdEven.Name = "grdEven"
        Me.grdEven.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdEven.Size = New System.Drawing.Size(418, 222)
        Me.grdEven.TabIndex = 2
        Me.grdEven.TabStop = false
        Me.grdEven.Text = "Hasta:"
        '
        'cboEvenTicket
        '
        Me.cboEvenTicket.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboEvenTicket.Location = New System.Drawing.Point(147, 150)
        Me.cboEvenTicket.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboEvenTicket.Name = "cboEvenTicket"
        Me.cboEvenTicket.Size = New System.Drawing.Size(186, 34)
        Me.cboEvenTicket.TabIndex = 7
        '
        'cboEvenSerie
        '
        Me.cboEvenSerie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboEvenSerie.Location = New System.Drawing.Point(147, 96)
        Me.cboEvenSerie.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboEvenSerie.Name = "cboEvenSerie"
        Me.cboEvenSerie.Size = New System.Drawing.Size(186, 34)
        Me.cboEvenSerie.TabIndex = 6
        '
        'btnFindEvenSupplier
        '
        Me.btnFindEvenSupplier.Location = New System.Drawing.Point(353, 46)
        Me.btnFindEvenSupplier.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.btnFindEvenSupplier.Name = "btnFindEvenSupplier"
        Me.btnFindEvenSupplier.Size = New System.Drawing.Size(52, 38)
        Me.btnFindEvenSupplier.TabIndex = 6
        Me.btnFindEvenSupplier.Text = "..."
        '
        'txtEvenAirline
        '
        Me.txtEvenAirline.Location = New System.Drawing.Point(147, 44)
        Me.txtEvenAirline.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtEvenAirline.MaxLength = 3
        Me.txtEvenAirline.Name = "txtEvenAirline"
        Me.txtEvenAirline.Size = New System.Drawing.Size(188, 32)
        Me.txtEvenAirline.TabIndex = 5
        '
        'lblEvenTicekt
        '
        Me.lblEvenTicekt.AutoSize = true
        Me.lblEvenTicekt.Location = New System.Drawing.Point(35, 156)
        Me.lblEvenTicekt.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblEvenTicekt.Name = "lblEvenTicekt"
        Me.lblEvenTicekt.Size = New System.Drawing.Size(90, 26)
        Me.lblEvenTicekt.TabIndex = 8
        Me.lblEvenTicekt.Text = "Numero"
        '
        'lblEvenSerie
        '
        Me.lblEvenSerie.AutoSize = true
        Me.lblEvenSerie.Location = New System.Drawing.Point(35, 102)
        Me.lblEvenSerie.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblEvenSerie.Name = "lblEvenSerie"
        Me.lblEvenSerie.Size = New System.Drawing.Size(63, 26)
        Me.lblEvenSerie.TabIndex = 7
        Me.lblEvenSerie.Text = "Serie"
        '
        'lblEvenAirline
        '
        Me.lblEvenAirline.AutoSize = true
        Me.lblEvenAirline.Location = New System.Drawing.Point(35, 50)
        Me.lblEvenAirline.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblEvenAirline.Name = "lblEvenAirline"
        Me.lblEvenAirline.Size = New System.Drawing.Size(104, 26)
        Me.lblEvenAirline.TabIndex = 5
        Me.lblEvenAirline.Text = "Aerolínea"
        '
        'cmdOK
        '
        Me.cmdOK.Location = New System.Drawing.Point(674, 434)
        Me.cmdOK.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdOK.Name = "cmdOK"
        Me.cmdOK.Size = New System.Drawing.Size(163, 42)
        Me.cmdOK.TabIndex = 9
        Me.cmdOK.Text = "Confirmar"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkTodos)
        Me.GroupBox1.Controls.Add(Me.txtIata)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(4, 108)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(845, 90)
        Me.GroupBox1.TabIndex = 5
        Me.GroupBox1.TabStop = false
        '
        'chkTodos
        '
        Me.chkTodos.Checked = true
        Me.chkTodos.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkTodos.Location = New System.Drawing.Point(468, 30)
        Me.chkTodos.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkTodos.Name = "chkTodos"
        Me.chkTodos.Size = New System.Drawing.Size(225, 44)
        Me.chkTodos.TabIndex = 2
        Me.chkTodos.Text = "Todos"
        '
        'txtIata
        '
        Me.txtIata.Enabled = false
        Me.txtIata.Location = New System.Drawing.Point(87, 34)
        Me.txtIata.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtIata.MaxLength = 9
        Me.txtIata.Name = "txtIata"
        Me.txtIata.Size = New System.Drawing.Size(273, 32)
        Me.txtIata.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(17, 38)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(48, 26)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Iata"
        '
        'frmControlOfTicketDeliveries
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cmdOK)
        Me.Controls.Add(Me.grdEven)
        Me.Controls.Add(Me.grdFrom)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmControlOfTicketDeliveries"
        Me.Size = New System.Drawing.Size(2027, 1016)
        Me.Controls.SetChildIndex(Me.grdFrom, 0)
        Me.Controls.SetChildIndex(Me.grdEven, 0)
        Me.Controls.SetChildIndex(Me.cmdOK, 0)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.grdFrom.ResumeLayout(false)
        Me.grdFrom.PerformLayout
        Me.grdEven.ResumeLayout(false)
        Me.grdEven.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

#Region "Variable"
        Private dsListSuppliers As DataSet
#End Region

        Private Sub frmControlOfTicketDeliveries_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbDeActivateNavigation()
            Call gTlbDeActivatedEdition()
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        'Private Sub txtFromAerline_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFromAerline.LostFocus
        '  If Len(txtFromAerline.Text) > 0 Then
        '    Dim drSupplier As DataRow
        '    Dim bExiste As Boolean

        '    Try
        '      If Not IsNothing(dsListSuppliers) Then
        '        If dsListSuppliers.Tables(0).Rows.Count > 0 Then
        '          For Each drSupplier In dsListSuppliers.Tables(0).Rows
        '            If Not IsDBNull(drSupplier.Item("AmadeusIataCode")) Then
        '              If Me.txtFromAerline.Text = CStr(drSupplier.Item("AmadeusIataCode")) Then
        '                Me.txtFromAerline.Tag = drSupplier.Item("ID")
        '                bExiste = True
        '                Exit For
        '              End If
        '            End If
        '          Next
        '        End If
        '      End If
        '    Catch ex As Exception
        '      MessageBox.Show(ex.Message)
        '    End Try

        '    If Not bExiste Then
        '      Dim objSupplier As New Suppliers.clsSuppliers
        '      Dim ofrmSearch As New frmCustomerSearch
        '      ofrmSearch.ThirdPartyTypeID = 2
        '      ofrmSearch.LastName = False
        '      ofrmSearch.ShowDialog()
        '      If ofrmSearch.OK Then
        '        objSupplier = ofrmSearch.Supplier
        '        Me.txtFromAerline.Text = objSupplier.AmadeusIataCode
        '        Me.txtFromAerline.Tag = objSupplier.ID
        '        Call mListFromSerie()
        '      End If
        '      ofrmSearch = Nothing
        '    Else
        '      Call mListFromSerie()
        '    End If
        '  End If
        'End Sub

        Private Sub mLoadSupplier()
            Dim objSuppliers As Suppliers.clsSuppliers

            Try
                objSuppliers = New Suppliers.clsSuppliers

                With objSuppliers
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdPartyID = 2
                    .ThirdParty.DocumentNumber = "%"
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID

                    dsListSuppliers = .List
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objSuppliers = Nothing
            End Try
        End Sub 'Carga lista de Proveedores

        Private Sub btnFindSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindSupplier.Click
            Dim objSupplier As New Suppliers.clsSuppliers
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 2
            ofrmSearch.LastName = False
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objSupplier = ofrmSearch.Supplier
                Me.txtFromAerline.Text = objSupplier.AmadeusIataCode
                Me.txtFromAerline.Tag = objSupplier.ID
                Call mListFromSerie()
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub btnFindEvenSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindEvenSupplier.Click
            Dim objSupplier As New Suppliers.clsSuppliers
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 2
            ofrmSearch.LastName = False
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objSupplier = ofrmSearch.Supplier
                Me.txtEvenAirline.Text = objSupplier.AmadeusIataCode
                Me.txtEvenAirline.Tag = objSupplier.ID
                Call mListEvenSerie()
            End If
            ofrmSearch = Nothing
        End Sub

        'Private Sub txtEvenAirline_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEvenAirline.LostFocus
        '  If Len(txtEvenAirline.Text) > 0 Then
        '    Dim drSupplier As DataRow
        '    Dim bExiste As Boolean

        '    Try
        '      If Not IsNothing(dsListSuppliers) Then
        '        If dsListSuppliers.Tables(0).Rows.Count > 0 Then
        '          For Each drSupplier In dsListSuppliers.Tables(0).Rows
        '            If Not IsDBNull(drSupplier.Item("AmadeusIataCode")) Then
        '              If Me.txtEvenAirline.Text = CStr(drSupplier.Item("AmadeusIataCode")) Then
        '                Me.txtEvenAirline.Tag = drSupplier.Item("ID")
        '                bExiste = True
        '                Exit For
        '              End If
        '            End If
        '          Next
        '        End If
        '      End If
        '    Catch ex As Exception
        '      MessageBox.Show(ex.Message)
        '    End Try

        '    If Not bExiste Then
        '      Dim objSupplier As New Suppliers.clsSuppliers
        '      Dim ofrmSearch As New frmCustomerSearch
        '      ofrmSearch.ThirdPartyTypeID = 2
        '      ofrmSearch.LastName = False
        '      ofrmSearch.ShowDialog()
        '      If ofrmSearch.OK Then
        '        objSupplier = ofrmSearch.Supplier
        '        Me.txtEvenAirline.Text = objSupplier.AmadeusIataCode
        '        Me.txtEvenAirline.Tag = objSupplier.ID
        '        Call mListEvenSerie()
        '      End If
        '      ofrmSearch = Nothing
        '    Else
        '      Call mListEvenSerie()
        '    End If
        '  End If
        'End Sub

        Private Sub mListFromSerie()
            Dim objStock As New StockTicket.clsStockTicket
            Dim dsListStock As DataSet
            Dim sender As Object
            Dim e As Object

            Try
                With objStock
                    .UdlFileName = gstrBackOfficeUDLName
                    .StockTypeID = 0
                    .TravelAgencyID = gintTravelAgencyID
                    .SupplierId = 0
                    .SerieNumber = ""
                    .TicketNumber = ""
                    If Me.chkTodos.Checked = False Then
                        .IataCode = Me.txtIata.Text
                    Else
                        .IataCode = ""
                    End If
                    .AcronymSupplier = LTrim(Me.txtFromAerline.Text)

                    dsListStock = .ListSerie
                End With

                RemoveHandler cboFromSerie.SelectedIndexChanged, AddressOf cboFromSerie_SelectedIndexChanged
                Me.cboFromSerie.DataSource = Nothing
                Me.cboFromSerie.DataSource = dsListStock.Tables(0)
                Me.cboFromSerie.DisplayMember = "SerieNumber"

                If Me.cboFromSerie.Items.Count > 0 Then
                    Me.cboFromSerie.SelectedIndex = 0
                End If

                AddHandler cboFromSerie.SelectedIndexChanged, AddressOf cboFromSerie_SelectedIndexChanged

                Call cboFromSerie_SelectedIndexChanged(sender, e)

                dsListStock = Nothing
                objStock = Nothing
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
        Private Sub mListEvenSerie()
            Dim objStock As New StockTicket.clsStockTicket
            Dim dsListStock As DataSet
            Dim sender As Object
            Dim e As Object

            Try
                With objStock
                    .UdlFileName = gstrBackOfficeUDLName
                    .StockTypeID = 0
                    .TravelAgencyID = gintTravelAgencyID
                    .SupplierId = 0
                    .SerieNumber = ""
                    .TicketNumber = ""
                    .AcronymSupplier = LTrim(Me.txtEvenAirline.Text)
                    .IataCode = Me.txtIata.Text

                    dsListStock = .ListSerie
                End With

                RemoveHandler cboEvenSerie.SelectedIndexChanged, AddressOf cboEvenSerie_SelectedIndexChanged
                Me.cboEvenSerie.DataSource = Nothing
                Me.cboEvenSerie.DataSource = dsListStock.Tables(0)
                Me.cboEvenSerie.DisplayMember = "SerieNumber"

                If Me.cboEvenSerie.Items.Count > 0 Then
                    Me.cboEvenSerie.SelectedIndex = 0
                End If

                AddHandler cboEvenSerie.SelectedIndexChanged, AddressOf cboEvenSerie_SelectedIndexChanged

                Call Me.cboEvenSerie_SelectedIndexChanged(sender, e)

                dsListStock = Nothing
                objStock = Nothing
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        'Private Sub frmControlOfTicketDeliveries_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        'Private Sub frmControlOfTicketDeliveries_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                If mValidate() = True Then
                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptControlOfTicketDeliveries.rpt")
                    rptReport.SetParameterValue("@strFromAerline", Me.txtFromAerline.Text)
                    rptReport.SetParameterValue("@strFromSerie", Me.cboFromSerie.Text)
                    rptReport.SetParameterValue("@strFromTicket", Me.cboFromTicket.Text)
                    rptReport.SetParameterValue("@strEvenAerline", Me.txtEvenAirline.Text)
                    rptReport.SetParameterValue("@strEvenSerie", Me.cboEvenSerie.Text)
                    rptReport.SetParameterValue("@strEvenTicket", Me.cboEvenTicket.Text)

                    For Each MyTable In rptReport.Database.Tables
                        myLogin = MyTable.LogOnInfo
                        myLogin.ConnectionInfo.Password = gstrDBPassword
                        myLogin.ConnectionInfo.UserID = gstrDBUser

                        MyTable.ApplyLogOnInfo(myLogin)
                    Next

                    objfrmReportView = New frmReportView
                    objfrmReportView.Tittle = Me.Tittle
                    objfrmReportView.Source = rptReport
                    objfrmReportView.Show()
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.txtFromAerline.Text) = 0 Then
                MessageBox.Show("Debe Selecionar la Aerolínea Inicial", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.cboFromSerie.Text) = 0 Then
                MessageBox.Show("Debe Selecionar la Serie Inicial", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.cboFromTicket.Text) = 0 Then
                MessageBox.Show("Debe Selecionar el Boleto Inicial", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.txtEvenAirline.Text) = 0 Then
                MessageBox.Show("Debe Selecionar la Aerolínea Final", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.cboEvenSerie.Text) = 0 Then
                MessageBox.Show("Debe Selecionar la Serie Final", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.cboEvenTicket.Text) = 0 Then
                MessageBox.Show("Debe Selecionar el Boleto Final", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If
        End Function
        Private Sub cboFromSerie_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboFromSerie.SelectedIndexChanged
            Dim objStock As New StockTicket.clsStockTicket
            Dim dsListStock As DataSet
            Try
                With objStock
                    .UdlFileName = gstrBackOfficeUDLName
                    .StockTypeID = 0
                    .TravelAgencyID = gintTravelAgencyID
                    .SupplierId = 0
                    .SerieNumber = LTrim(Me.cboFromSerie.Text)
                    .TicketNumber = ""
                    .AcronymSupplier = LTrim(Me.txtFromAerline.Text)

                    If Me.chkTodos.Checked = True Then
                        .IataCode = ""
                    Else
                        .IataCode = Me.txtIata.Text
                    End If

                    dsListStock = .ListTicketNumber
                End With

                Me.cboFromTicket.DataSource = Nothing
                Me.cboFromTicket.DataSource = dsListStock.Tables(0)
                Me.cboFromTicket.DisplayMember = "TicketNumber"

                If Me.cboFromTicket.Items.Count > 0 Then
                    Me.cboFromTicket.SelectedIndex = 0
                End If

                dsListStock = Nothing
                objStock = Nothing
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
        Private Sub cboEvenSerie_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboEvenSerie.SelectedIndexChanged
            Dim objStock As New StockTicket.clsStockTicket
            Dim dsListStock As DataSet
            Try
                With objStock
                    .UdlFileName = gstrBackOfficeUDLName
                    .StockTypeID = 0
                    .TravelAgencyID = gintTravelAgencyID
                    .SupplierId = 0
                    .SerieNumber = LTrim(Me.cboEvenSerie.Text)
                    .TicketNumber = ""
                    .AcronymSupplier = LTrim(Me.txtEvenAirline.Text)
                    .IataCode = Me.txtIata.Text

                    dsListStock = .ListTicketNumber
                End With

                Me.cboEvenTicket.DataSource = Nothing
                Me.cboEvenTicket.DataSource = dsListStock.Tables(0)
                Me.cboEvenTicket.DisplayMember = "TicketNumber"

                If Me.cboEvenTicket.Items.Count > 0 Then
                    Me.cboEvenTicket.SelectedIndex = 0
                End If

                dsListStock = Nothing
                objStock = Nothing
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
        Private Sub chkTodos_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkTodos.CheckedChanged
            If Me.chkTodos.Checked = True Then
                Me.txtIata.Enabled = False
                Me.txtIata.Text = ""
            Else
                Me.txtIata.Enabled = True
                Me.txtIata.Text = ""
            End If
        End Sub

        Private Sub txtFromAerline_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFromAerline.Leave
            If Len(txtFromAerline.Text) > 0 Then
                Dim drSupplier As DataRow
                Dim bExiste As Boolean

                Try
                    If Not IsNothing(dsListSuppliers) Then
                        If dsListSuppliers.Tables(0).Rows.Count > 0 Then
                            For Each drSupplier In dsListSuppliers.Tables(0).Rows
                                If Not IsDBNull(drSupplier.Item("AmadeusIataCode")) Then
                                    If Me.txtFromAerline.Text = CStr(drSupplier.Item("AmadeusIataCode")) Then
                                        Me.txtFromAerline.Tag = drSupplier.Item("ID")
                                        bExiste = True
                                        Exit For
                                    End If
                                End If
                            Next
                        End If
                    End If
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try

                If Not bExiste Then
                    Dim objSupplier As New Suppliers.clsSuppliers
                    Dim ofrmSearch As New frmCustomerSearch
                    ofrmSearch.ThirdPartyTypeID = 2
                    ofrmSearch.LastName = False
                    ofrmSearch.ShowDialog()
                    If ofrmSearch.OK Then
                        objSupplier = ofrmSearch.Supplier
                        Me.txtFromAerline.Text = objSupplier.AmadeusIataCode
                        Me.txtFromAerline.Tag = objSupplier.ID
                        Call mListFromSerie()
                    End If
                    ofrmSearch = Nothing
                Else
                    Call mListFromSerie()
                End If
            End If
        End Sub

        Private Sub txtEvenAirline_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEvenAirline.Leave
            If Len(txtEvenAirline.Text) > 0 Then
                Dim drSupplier As DataRow
                Dim bExiste As Boolean

                Try
                    If Not IsNothing(dsListSuppliers) Then
                        If dsListSuppliers.Tables(0).Rows.Count > 0 Then
                            For Each drSupplier In dsListSuppliers.Tables(0).Rows
                                If Not IsDBNull(drSupplier.Item("AmadeusIataCode")) Then
                                    If Me.txtEvenAirline.Text = CStr(drSupplier.Item("AmadeusIataCode")) Then
                                        Me.txtEvenAirline.Tag = drSupplier.Item("ID")
                                        bExiste = True
                                        Exit For
                                    End If
                                End If
                            Next
                        End If
                    End If
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try

                If Not bExiste Then
                    Dim objSupplier As New Suppliers.clsSuppliers
                    Dim ofrmSearch As New frmCustomerSearch
                    ofrmSearch.ThirdPartyTypeID = 2
                    ofrmSearch.LastName = False
                    ofrmSearch.ShowDialog()
                    If ofrmSearch.OK Then
                        objSupplier = ofrmSearch.Supplier
                        Me.txtEvenAirline.Text = objSupplier.AmadeusIataCode
                        Me.txtEvenAirline.Tag = objSupplier.ID
                        Call mListEvenSerie()
                    End If
                    ofrmSearch = Nothing
                Else
                    Call mListEvenSerie()
                End If
            End If
        End Sub
    End Class
End Namespace

