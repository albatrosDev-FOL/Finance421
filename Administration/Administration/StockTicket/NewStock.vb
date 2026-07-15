Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmNewStock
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
        Friend WithEvents lblSupplier As System.Windows.Forms.Label
        Friend WithEvents lblSerieNumber As System.Windows.Forms.Label
        Friend WithEvents lblInitialTicket As System.Windows.Forms.Label
        Friend WithEvents lblFinalTicket As System.Windows.Forms.Label
        Friend WithEvents lblStockType As System.Windows.Forms.Label
        Friend WithEvents txtSerieNumber As System.Windows.Forms.TextBox
        Friend WithEvents txtInitialTicket As System.Windows.Forms.TextBox
        Friend WithEvents txtFinalTicket As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSave As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboListStockType As System.Windows.Forms.ComboBox
        Friend WithEvents txtSuplierIataCode As System.Windows.Forms.TextBox
        Friend WithEvents lblSupplierName As System.Windows.Forms.Label
        Friend WithEvents cboListTravelAgencyBranches As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents lblTravelAgencyBranches As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.lblSupplier = New IntegraMenuUserC.uscLabel()
            Me.lblSerieNumber = New IntegraMenuUserC.uscLabel()
            Me.lblInitialTicket = New IntegraMenuUserC.uscLabel()
            Me.lblFinalTicket = New IntegraMenuUserC.uscLabel()
            Me.lblStockType = New IntegraMenuUserC.uscLabel()
            Me.txtSuplierIataCode = New System.Windows.Forms.TextBox()
            Me.txtSerieNumber = New System.Windows.Forms.TextBox()
            Me.txtInitialTicket = New System.Windows.Forms.TextBox()
            Me.txtFinalTicket = New System.Windows.Forms.TextBox()
            Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton()
            Me.cboListStockType = New System.Windows.Forms.ComboBox()
            Me.cmdSave = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblSupplierName = New IntegraMenuUserC.uscLabel()
            Me.cboListTravelAgencyBranches = New System.Windows.Forms.ComboBox()
            Me.lblTravelAgencyBranches = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'lblSupplier
            '
            Me.lblSupplier.AutoSize = True
            Me.lblSupplier.Location = New System.Drawing.Point(26, 36)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(74, 17)
            Me.lblSupplier.TabIndex = 0
            Me.lblSupplier.Text = "Proveedor"
            '
            'lblSerieNumber
            '
            Me.lblSerieNumber.AutoSize = True
            Me.lblSerieNumber.Location = New System.Drawing.Point(26, 66)
            Me.lblSerieNumber.Name = "lblSerieNumber"
            Me.lblSerieNumber.Size = New System.Drawing.Size(41, 17)
            Me.lblSerieNumber.TabIndex = 1
            Me.lblSerieNumber.Text = "Serie"
            '
            'lblInitialTicket
            '
            Me.lblInitialTicket.AutoSize = True
            Me.lblInitialTicket.Location = New System.Drawing.Point(26, 96)
            Me.lblInitialTicket.Name = "lblInitialTicket"
            Me.lblInitialTicket.Size = New System.Drawing.Size(95, 17)
            Me.lblInitialTicket.TabIndex = 2
            Me.lblInitialTicket.Text = "Tiquete Inicial"
            '
            'lblFinalTicket
            '
            Me.lblFinalTicket.AutoSize = True
            Me.lblFinalTicket.Location = New System.Drawing.Point(26, 126)
            Me.lblFinalTicket.Name = "lblFinalTicket"
            Me.lblFinalTicket.Size = New System.Drawing.Size(90, 17)
            Me.lblFinalTicket.TabIndex = 3
            Me.lblFinalTicket.Text = "Tiquete Final"
            '
            'lblStockType
            '
            Me.lblStockType.AutoSize = True
            Me.lblStockType.Location = New System.Drawing.Point(26, 156)
            Me.lblStockType.Name = "lblStockType"
            Me.lblStockType.Size = New System.Drawing.Size(108, 17)
            Me.lblStockType.TabIndex = 4
            Me.lblStockType.Text = "Tipo de Tiquete"
            '
            'txtSuplierIataCode
            '
            Me.txtSuplierIataCode.Location = New System.Drawing.Point(150, 32)
            Me.txtSuplierIataCode.MaxLength = 3
            Me.txtSuplierIataCode.Name = "txtSuplierIataCode"
            Me.txtSuplierIataCode.Size = New System.Drawing.Size(48, 22)
            Me.txtSuplierIataCode.TabIndex = 5
            '
            'txtSerieNumber
            '
            Me.txtSerieNumber.Location = New System.Drawing.Point(150, 62)
            Me.txtSerieNumber.MaxLength = 4
            Me.txtSerieNumber.Name = "txtSerieNumber"
            Me.txtSerieNumber.Size = New System.Drawing.Size(67, 22)
            Me.txtSerieNumber.TabIndex = 6
            '
            'txtInitialTicket
            '
            Me.txtInitialTicket.Location = New System.Drawing.Point(150, 92)
            Me.txtInitialTicket.MaxLength = 7
            Me.txtInitialTicket.Name = "txtInitialTicket"
            Me.txtInitialTicket.Size = New System.Drawing.Size(124, 22)
            Me.txtInitialTicket.TabIndex = 7
            '
            'txtFinalTicket
            '
            Me.txtFinalTicket.Location = New System.Drawing.Point(150, 122)
            Me.txtFinalTicket.MaxLength = 7
            Me.txtFinalTicket.Name = "txtFinalTicket"
            Me.txtFinalTicket.Size = New System.Drawing.Size(124, 22)
            Me.txtFinalTicket.TabIndex = 8
            '
            'cmdSearchSupplier
            '
            Me.cmdSearchSupplier.Location = New System.Drawing.Point(200, 30)
            Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
            Me.cmdSearchSupplier.Size = New System.Drawing.Size(29, 27)
            Me.cmdSearchSupplier.TabIndex = 9
            Me.cmdSearchSupplier.Text = "..."
            '
            'cboListStockType
            '
            Me.cboListStockType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListStockType.Location = New System.Drawing.Point(150, 152)
            Me.cboListStockType.Name = "cboListStockType"
            Me.cboListStockType.Size = New System.Drawing.Size(356, 24)
            Me.cboListStockType.TabIndex = 10
            '
            'cmdSave
            '
            Me.cmdSave.Location = New System.Drawing.Point(368, 217)
            Me.cmdSave.Name = "cmdSave"
            Me.cmdSave.Size = New System.Drawing.Size(90, 26)
            Me.cmdSave.TabIndex = 11
            Me.cmdSave.Text = "Aceptar"
            '
            'cmdClose
            '
            Me.cmdClose.Location = New System.Drawing.Point(466, 217)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(90, 26)
            Me.cmdClose.TabIndex = 12
            Me.cmdClose.Text = "Cancelar"
            '
            'lblSupplierName
            '
            Me.lblSupplierName.AutoSize = True
            Me.lblSupplierName.Location = New System.Drawing.Point(239, 36)
            Me.lblSupplierName.Name = "lblSupplierName"
            Me.lblSupplierName.Size = New System.Drawing.Size(0, 17)
            Me.lblSupplierName.TabIndex = 13
            '
            'cboListTravelAgencyBranches
            '
            Me.cboListTravelAgencyBranches.Location = New System.Drawing.Point(150, 183)
            Me.cboListTravelAgencyBranches.Name = "cboListTravelAgencyBranches"
            Me.cboListTravelAgencyBranches.Size = New System.Drawing.Size(356, 24)
            Me.cboListTravelAgencyBranches.TabIndex = 15
            '
            'lblTravelAgencyBranches
            '
            Me.lblTravelAgencyBranches.AutoSize = True
            Me.lblTravelAgencyBranches.Location = New System.Drawing.Point(26, 187)
            Me.lblTravelAgencyBranches.Name = "lblTravelAgencyBranches"
            Me.lblTravelAgencyBranches.Size = New System.Drawing.Size(78, 17)
            Me.lblTravelAgencyBranches.TabIndex = 14
            Me.lblTravelAgencyBranches.Text = "Sucursales"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtSerieNumber)
            Me.GroupBox1.Controls.Add(Me.cboListTravelAgencyBranches)
            Me.GroupBox1.Controls.Add(Me.lblSupplier)
            Me.GroupBox1.Controls.Add(Me.lblTravelAgencyBranches)
            Me.GroupBox1.Controls.Add(Me.lblSerieNumber)
            Me.GroupBox1.Controls.Add(Me.lblSupplierName)
            Me.GroupBox1.Controls.Add(Me.lblInitialTicket)
            Me.GroupBox1.Controls.Add(Me.cmdClose)
            Me.GroupBox1.Controls.Add(Me.lblFinalTicket)
            Me.GroupBox1.Controls.Add(Me.cmdSave)
            Me.GroupBox1.Controls.Add(Me.lblStockType)
            Me.GroupBox1.Controls.Add(Me.cboListStockType)
            Me.GroupBox1.Controls.Add(Me.txtSuplierIataCode)
            Me.GroupBox1.Controls.Add(Me.cmdSearchSupplier)
            Me.GroupBox1.Controls.Add(Me.txtInitialTicket)
            Me.GroupBox1.Controls.Add(Me.txtFinalTicket)
            Me.GroupBox1.Location = New System.Drawing.Point(1, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(586, 251)
            Me.GroupBox1.TabIndex = 16
            Me.GroupBox1.TabStop = False
            '
            'frmNewStock
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(607, 264)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmNewStock"
            Me.Text = "Cargar Stock "
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mintSupplierID As Integer
        Private mdsStockTicket As DataSet

        Private Sub frmNewStock_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gLoadComboBoxWithBasicTables("StockType", Me.cboListStockType)
            Call mListTravelAgencyBranches()
        End Sub

        Private Sub cmdSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSupplier.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.SearchName = "Proveedores"
            objFormSerachCustomer.ThirdPartyTypeID = 2
            objFormSerachCustomer.LastName = False

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                mintSupplierID = objFormSerachCustomer.SupplierID
                Me.lblSupplierName.Text = objFormSerachCustomer.ThirdPartyName
                Me.txtSuplierIataCode.Text = objFormSerachCustomer.Supplier.AmadeusIataCode
            Else
                mintSupplierID = 0
                Me.lblSupplierName.Text = ""
                Me.txtSuplierIataCode.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            Me.Close()
        End Sub

        Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click
            Dim objStock As StockTicket.clsStockTicket
            Dim intTicketNumber As Integer

            Try
                If mValidate() = True Then
                    intTicketNumber = CType(Me.txtFinalTicket.Text, Integer) - CType(Me.txtInitialTicket.Text, Integer) + 1
                    If MessageBox.Show("Va ingresar " & intTicketNumber.ToString & " Tiquetes Esta Seguro!!", "Información", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        objStock = New StockTicket.clsStockTicket

                        If Len(Me.txtInitialTicket.Text) > 0 And _
                           Len(Me.txtFinalTicket.Text) > 0 And _
                           Me.txtFinalTicket.Text = Me.txtInitialTicket.Text Then

                            With objStock
                                .UdlFileName = gstrBackOfficeUDLName
                                .SupplierId = mintSupplierID
                                .SerieNumber = Me.txtSerieNumber.Text
                                .TicketNumber = Me.txtFinalTicket.Text
                                .ProductStateId = 2
                                .StockTypeID = Me.cboListStockType.SelectedValue
                                .TravelAgencyID = gintTravelAgencyID
                                .AgencyBranchId = Me.cboListTravelAgencyBranches.SelectedValue

                                .Save(gstrUsuario)
                            End With
                        Else
                            Call mCreateDataSet()
                            Call mInsertDataSet()

                            With objStock
                                .UdlFileName = gstrBackOfficeUDLName
                                .SupplierId = mintSupplierID
                                .SerieNumber = Me.txtSerieNumber.Text
                                .StockTicket = mdsStockTicket

                                .InsertDataSetStock(gstrUsuario)
                            End With

                        End If
                        Me.Close()
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objStock = Nothing
            End Try
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If mintSupplierID = 0 Then
                MessageBox.Show("Falta Proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function
            End If

            If Len(Me.txtSerieNumber.Text) = 0 Then
                MessageBox.Show("Falta la Serie", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function
            End If

            If Len(Me.txtInitialTicket.Text) = 0 Then
                MessageBox.Show("Falta el Numero del tiquete inicial", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function
            End If

            If Len(Me.txtFinalTicket.Text) = 0 Then
                MessageBox.Show("Faltael Numero del tiquete final", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function
            End If

            If Len(Me.txtInitialTicket.Text) > 0 And Len(Me.txtFinalTicket.Text) > 0 Then
                Dim objStock As StockTicket.clsStockTicket
                Dim dsStock As DataSet

                objStock = New StockTicket.clsStockTicket

                With objStock
                    .UdlFileName = gstrBackOfficeUDLName
                    .SupplierId = mintSupplierID
                    .SerieNumber = Me.txtSerieNumber.Text
                    .TicketNumber = Me.txtInitialTicket.Text
                    .TravelAgencyID = gintTravelAgencyID
                    .AcronymSupplier = ""
                    .StockTypeID = 0

                    dsStock = .List
                End With

                If dsStock.Tables.Count > 0 Then
                    If dsStock.Tables(0).Rows.Count > 0 Then
                        MessageBox.Show("Tiquete ya en el Stock", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                        mValidate = False

                        Exit Function
                    End If
                End If
            End If
        End Function

        Private Sub mCreateDataSet()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsStockTicket = New DataSet

            dtDataTable = New DataTable("StockTicket")

            dcDataColumn = New DataColumn("SupplierId", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("SerieNumber", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("TicketNumber", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("ProductStateId", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("TravelAgencyID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("TypeTicketID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("AgencyBrancID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsStockTicket.Tables.Add(dtDataTable)
            dtDataTable = Nothing
        End Sub

        Private Sub mInsertDataSet()
            Dim intInitialTicket As Integer
            Dim intFinalTicket As Integer
            Dim intIndex As Integer
            Dim intLenInitialTicket As Integer
            Dim intLenTicket As Integer
            Dim strTicket As String
            Dim objRow As DataRow

            intInitialTicket = CType(Me.txtInitialTicket.Text, Integer)
            intFinalTicket = CType(Me.txtFinalTicket.Text, Integer)

            intLenInitialTicket = Len(Me.txtInitialTicket.Text)

            For intIndex = intInitialTicket To intFinalTicket
                objRow = mdsStockTicket.Tables("StockTicket").NewRow
                strTicket = CType(intIndex, String)

                intLenTicket = Len(strTicket)

                strTicket = mCeros(intLenInitialTicket - intLenTicket) & strTicket

                objRow("SupplierId") = mintSupplierID
                objRow("SerieNumber") = Me.txtSerieNumber.Text
                objRow("TicketNumber") = Trim(strTicket)
                objRow("ProductStateId") = 2
                objRow("TravelAgencyID") = gintTravelAgencyID
                objRow("TypeTicketID") = Me.cboListStockType.SelectedValue
                objRow("AgencyBrancID") = Me.cboListTravelAgencyBranches.SelectedValue

                mdsStockTicket.Tables("StockTicket").Rows.Add(objRow)
                objRow = Nothing
            Next
        End Sub

        Private Function mCeros(ByVal intCount As Integer) As String
            Dim strCeros As String
            Dim intIndex As Integer

            strCeros = ""
            For intIndex = 1 To intCount
                strCeros = strCeros & "0"
            Next

            Return strCeros
        End Function

        Private Sub txtSuplierIataCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSuplierIataCode.LostFocus
            Dim objSupplier As New Suppliers.clsSuppliers

            Try
                If Len(Me.txtSuplierIataCode.Text) > 0 Then
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .AmadeusIataCode = Me.txtSuplierIataCode.Text
                        .LoadIataCode()

                        If Not IsDBNull(.ThirdParty.FirstName) Then
                            Me.lblSupplierName.Text = .ThirdParty.FirstName
                            mintSupplierID = .ID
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

        Private Sub mListTravelAgencyBranches()
            Dim dt As New DataTable
            Dim dr As DataRow
            Dim item As Object

            dt.Columns.Add("Id")
            dt.Columns.Add("Name")

            For Each item In gcolTravelAgencyBranches
                dr = dt.NewRow
                dr.Item("Id") = item.Id
                dr.Item("Name") = item.Name
                dt.Rows.Add(dr)
            Next

            Me.cboListTravelAgencyBranches.DataSource = dt
            Me.cboListTravelAgencyBranches.ValueMember = "Id"
            Me.cboListTravelAgencyBranches.DisplayMember = "Name"
        End Sub

        Private Sub txtSuplierIataCode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSuplierIataCode.TextChanged
            If Len(Me.txtSuplierIataCode.Text) = 3 Then Me.txtSerieNumber.Focus()
        End Sub

        Private Sub txtSerieNumber_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSerieNumber.TextChanged
            If Len(Me.txtSerieNumber.Text) = 4 Then Me.txtInitialTicket.Focus()
        End Sub

        Private Sub txtInitialTicket_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtInitialTicket.TextChanged
            If Len(Me.txtInitialTicket.Text) >= 6 Then Me.txtFinalTicket.Focus()
        End Sub

        Private Sub txtFinalTicket_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFinalTicket.TextChanged
            If Len(Me.txtFinalTicket.Text) >= 6 Then Me.cboListStockType.Focus()
        End Sub

        Private Sub txtSerieNumber_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSerieNumber.KeyPress
            If ((Asc(e.KeyChar) < Asc("0")) Or (Asc(e.KeyChar) > Asc("9"))) And (Asc(e.KeyChar) <> Keys.Back) Then
                e.Handled = True
            End If

        End Sub

        Private Sub txtInitialTicket_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtInitialTicket.KeyPress
            If ((Asc(e.KeyChar) < Asc("0")) Or (Asc(e.KeyChar) > Asc("9"))) And (Asc(e.KeyChar) <> Keys.Back) Then
                e.Handled = True
            End If

        End Sub

        Private Sub txtFinalTicket_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtFinalTicket.KeyPress
            If ((Asc(e.KeyChar) < Asc("0")) Or (Asc(e.KeyChar) > Asc("9"))) And (Asc(e.KeyChar) <> Keys.Back) Then
                e.Handled = True
            End If

        End Sub
    End Class

End Namespace
