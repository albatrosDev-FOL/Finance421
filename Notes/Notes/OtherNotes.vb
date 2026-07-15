Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.Drawing

Namespace Notes
    Public Class OtherNotes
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
        Friend WithEvents grpOtherNc As System.Windows.Forms.GroupBox
        Friend WithEvents cmbTypeConceptNc As System.Windows.Forms.ComboBox
        Friend WithEvents lblConcept As System.Windows.Forms.Label
        Friend WithEvents lblCoin As System.Windows.Forms.Label
        Friend WithEvents lblCustomerCode As System.Windows.Forms.Label
        Friend WithEvents lblDateNoteB As System.Windows.Forms.Label
        Friend WithEvents cboCoin As System.Windows.Forms.ComboBox
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents lblNameCustomer As System.Windows.Forms.Label
        Friend WithEvents btnCancelO As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnAddIemO As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCustomerSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grNoteHeader As System.Windows.Forms.GroupBox
        Friend WithEvents btnCancelNote As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblValueNoteTo As System.Windows.Forms.Label
        Friend WithEvents txtValueNotaTo As System.Windows.Forms.TextBox
        Friend WithEvents dtgrOthernote As System.Windows.Forms.DataGrid
        Friend WithEvents btnSaveOtherNoteC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmbDestinoO As System.Windows.Forms.ComboBox
        Friend WithEvents txtValueRegis As System.Windows.Forms.TextBox
        Friend WithEvents lblValuenote As System.Windows.Forms.Label
        Friend WithEvents picConceptNote As System.Windows.Forms.PictureBox
        Friend WithEvents TlTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents grOtherNote As System.Windows.Forms.GroupBox
        Friend WithEvents grOtherIt As System.Windows.Forms.GroupBox
        Friend WithEvents lblDestinoO As System.Windows.Forms.Label
        Friend WithEvents DataGridTableStyleOtherNo As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents grpValueItems As System.Windows.Forms.GroupBox
        Friend WithEvents DataGridTextBoxOtherN As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxOtherNc As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dtpDateNoteO As System.Windows.Forms.DateTimePicker
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Me.grpOtherNc = New System.Windows.Forms.GroupBox()
            Me.grOtherNote = New System.Windows.Forms.GroupBox()
            Me.grOtherIt = New System.Windows.Forms.GroupBox()
            Me.btnCancelNote = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblValueNoteTo = New IntegraMenuUserC.uscLabel()
            Me.txtValueNotaTo = New System.Windows.Forms.TextBox()
            Me.lblDestinoO = New IntegraMenuUserC.uscLabel()
            Me.dtgrOthernote = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyleOtherNo = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxOtherN = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxOtherNc = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.btnSaveOtherNoteC = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmbDestinoO = New System.Windows.Forms.ComboBox()
            Me.grpValueItems = New System.Windows.Forms.GroupBox()
            Me.txtValueRegis = New System.Windows.Forms.TextBox()
            Me.lblValuenote = New IntegraMenuUserC.uscLabel()
            Me.picConceptNote = New System.Windows.Forms.PictureBox()
            Me.grNoteHeader = New System.Windows.Forms.GroupBox()
            Me.cboCoin = New System.Windows.Forms.ComboBox()
            Me.lblNameCustomer = New IntegraMenuUserC.uscLabel()
            Me.lblConcept = New IntegraMenuUserC.uscLabel()
            Me.cmbTypeConceptNc = New System.Windows.Forms.ComboBox()
            Me.btnCustomerSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblCoin = New IntegraMenuUserC.uscLabel()
            Me.dtpDateNoteO = New System.Windows.Forms.DateTimePicker()
            Me.lblDateNoteB = New IntegraMenuUserC.uscLabel()
            Me.txtIdentification = New System.Windows.Forms.TextBox()
            Me.lblCustomerCode = New IntegraMenuUserC.uscLabel()
            Me.TlTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.btnCancelO = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnAddIemO = New IntegraMenuUserC.uscIntegraBoton()
            Me.grpOtherNc.SuspendLayout()
            Me.grOtherNote.SuspendLayout()
            Me.grOtherIt.SuspendLayout()
            CType(Me.dtgrOthernote, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grpValueItems.SuspendLayout()
            CType(Me.picConceptNote, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grNoteHeader.SuspendLayout()
            Me.SuspendLayout()
            '
            'grpOtherNc
            '
            Me.grpOtherNc.Controls.Add(Me.grOtherNote)
            Me.grpOtherNc.Location = New System.Drawing.Point(6, 6)
            Me.grpOtherNc.Name = "grpOtherNc"
            Me.grpOtherNc.Size = New System.Drawing.Size(864, 368)
            Me.grpOtherNc.TabIndex = 0
            Me.grpOtherNc.TabStop = False
            Me.grpOtherNc.Text = "Otras notas crédito"
            '
            'grOtherNote
            '
            Me.grOtherNote.Controls.Add(Me.grOtherIt)
            Me.grOtherNote.Controls.Add(Me.grpValueItems)
            Me.grOtherNote.Location = New System.Drawing.Point(10, 18)
            Me.grOtherNote.Name = "grOtherNote"
            Me.grOtherNote.Size = New System.Drawing.Size(844, 341)
            Me.grOtherNote.TabIndex = 90
            Me.grOtherNote.TabStop = False
            '
            'grOtherIt
            '
            Me.grOtherIt.Controls.Add(Me.btnCancelNote)
            Me.grOtherIt.Controls.Add(Me.lblValueNoteTo)
            Me.grOtherIt.Controls.Add(Me.txtValueNotaTo)
            Me.grOtherIt.Controls.Add(Me.lblDestinoO)
            Me.grOtherIt.Controls.Add(Me.dtgrOthernote)
            Me.grOtherIt.Controls.Add(Me.btnSaveOtherNoteC)
            Me.grOtherIt.Controls.Add(Me.cmbDestinoO)
            Me.grOtherIt.Location = New System.Drawing.Point(422, 92)
            Me.grOtherIt.Name = "grOtherIt"
            Me.grOtherIt.Size = New System.Drawing.Size(416, 240)
            Me.grOtherIt.TabIndex = 74
            Me.grOtherIt.TabStop = False
            '
            'btnCancelNote
            '
            Me.btnCancelNote.Location = New System.Drawing.Point(348, 203)
            Me.btnCancelNote.Name = "btnCancelNote"
            Me.btnCancelNote.Size = New System.Drawing.Size(67, 27)
            Me.btnCancelNote.TabIndex = 98
            Me.btnCancelNote.Text = "Cancela"
            Me.TlTip1.SetToolTip(Me.btnCancelNote, "Cancela documento")
            '
            'lblValueNoteTo
            '
            Me.lblValueNoteTo.ForeColor = System.Drawing.SystemColors.ControlText
            Me.lblValueNoteTo.Location = New System.Drawing.Point(278, 148)
            Me.lblValueNoteTo.Name = "lblValueNoteTo"
            Me.lblValueNoteTo.Size = New System.Drawing.Size(96, 18)
            Me.lblValueNoteTo.TabIndex = 96
            Me.lblValueNoteTo.Text = "Valor Nota:"
            Me.lblValueNoteTo.Visible = False
            '
            'txtValueNotaTo
            '
            Me.txtValueNotaTo.Location = New System.Drawing.Point(278, 166)
            Me.txtValueNotaTo.Name = "txtValueNotaTo"
            Me.txtValueNotaTo.Size = New System.Drawing.Size(125, 22)
            Me.txtValueNotaTo.TabIndex = 97
            Me.txtValueNotaTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.txtValueNotaTo.Visible = False
            '
            'lblDestinoO
            '
            Me.lblDestinoO.Location = New System.Drawing.Point(278, 102)
            Me.lblDestinoO.Name = "lblDestinoO"
            Me.lblDestinoO.Size = New System.Drawing.Size(77, 18)
            Me.lblDestinoO.TabIndex = 20
            Me.lblDestinoO.Text = "Destino"
            '
            'dtgrOthernote
            '
            Me.dtgrOthernote.CaptionText = "Items Ingresados"
            Me.dtgrOthernote.DataMember = ""
            Me.dtgrOthernote.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgrOthernote.Location = New System.Drawing.Point(10, 18)
            Me.dtgrOthernote.Name = "dtgrOthernote"
            Me.dtgrOthernote.Size = New System.Drawing.Size(259, 213)
            Me.dtgrOthernote.TabIndex = 19
            Me.dtgrOthernote.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyleOtherNo})
            '
            'DataGridTableStyleOtherNo
            '
            Me.DataGridTableStyleOtherNo.DataGrid = Me.dtgrOthernote
            Me.DataGridTableStyleOtherNo.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxOtherN, Me.DataGridTextBoxOtherNc})
            Me.DataGridTableStyleOtherNo.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxOtherN
            '
            Me.DataGridTextBoxOtherN.Format = ""
            Me.DataGridTextBoxOtherN.FormatInfo = Nothing
            Me.DataGridTextBoxOtherN.HeaderText = "Tipo"
            Me.DataGridTextBoxOtherN.Width = 90
            '
            'DataGridTextBoxOtherNc
            '
            Me.DataGridTextBoxOtherNc.Format = ""
            Me.DataGridTextBoxOtherNc.FormatInfo = Nothing
            Me.DataGridTextBoxOtherNc.HeaderText = "Valor"
            Me.DataGridTextBoxOtherNc.Width = 90
            '
            'btnSaveOtherNoteC
            '
            Me.btnSaveOtherNoteC.Location = New System.Drawing.Point(276, 203)
            Me.btnSaveOtherNoteC.Name = "btnSaveOtherNoteC"
            Me.btnSaveOtherNoteC.Size = New System.Drawing.Size(67, 27)
            Me.btnSaveOtherNoteC.TabIndex = 18
            Me.btnSaveOtherNoteC.Text = "Grabar"
            Me.TlTip1.SetToolTip(Me.btnSaveOtherNoteC, "Graba nota crédito")
            '
            'cmbDestinoO
            '
            Me.cmbDestinoO.ItemHeight = 16
            Me.cmbDestinoO.Items.AddRange(New Object() {"1.Abonar o cancelar factura", "2.Generar depósito Cliente", "3.Generar Egreso"})
            Me.cmbDestinoO.Location = New System.Drawing.Point(278, 120)
            Me.cmbDestinoO.Name = "cmbDestinoO"
            Me.cmbDestinoO.Size = New System.Drawing.Size(125, 24)
            Me.cmbDestinoO.TabIndex = 10
            '
            'grpValueItems
            '
            Me.grpValueItems.Controls.Add(Me.txtValueRegis)
            Me.grpValueItems.Controls.Add(Me.lblValuenote)
            Me.grpValueItems.Controls.Add(Me.picConceptNote)
            Me.grpValueItems.Location = New System.Drawing.Point(10, 92)
            Me.grpValueItems.Name = "grpValueItems"
            Me.grpValueItems.Size = New System.Drawing.Size(316, 240)
            Me.grpValueItems.TabIndex = 73
            Me.grpValueItems.TabStop = False
            '
            'txtValueRegis
            '
            Me.txtValueRegis.Location = New System.Drawing.Point(114, 200)
            Me.txtValueRegis.Name = "txtValueRegis"
            Me.txtValueRegis.ReadOnly = True
            Me.txtValueRegis.Size = New System.Drawing.Size(120, 22)
            Me.txtValueRegis.TabIndex = 2
            Me.txtValueRegis.Visible = False
            '
            'lblValuenote
            '
            Me.lblValuenote.Location = New System.Drawing.Point(20, 203)
            Me.lblValuenote.Name = "lblValuenote"
            Me.lblValuenote.Size = New System.Drawing.Size(87, 27)
            Me.lblValuenote.TabIndex = 1
            Me.lblValuenote.Text = "Valor Total :"
            Me.lblValuenote.Visible = False
            '
            'picConceptNote
            '
            Me.picConceptNote.Location = New System.Drawing.Point(10, 18)
            Me.picConceptNote.Name = "picConceptNote"
            Me.picConceptNote.Size = New System.Drawing.Size(297, 213)
            Me.picConceptNote.TabIndex = 0
            Me.picConceptNote.TabStop = False
            '
            'grNoteHeader
            '
            Me.grNoteHeader.Controls.Add(Me.cboCoin)
            Me.grNoteHeader.Controls.Add(Me.lblNameCustomer)
            Me.grNoteHeader.Controls.Add(Me.lblConcept)
            Me.grNoteHeader.Controls.Add(Me.cmbTypeConceptNc)
            Me.grNoteHeader.Controls.Add(Me.btnCustomerSearch)
            Me.grNoteHeader.Controls.Add(Me.lblCoin)
            Me.grNoteHeader.Controls.Add(Me.dtpDateNoteO)
            Me.grNoteHeader.Controls.Add(Me.lblDateNoteB)
            Me.grNoteHeader.Location = New System.Drawing.Point(24, 39)
            Me.grNoteHeader.Name = "grNoteHeader"
            Me.grNoteHeader.Size = New System.Drawing.Size(829, 78)
            Me.grNoteHeader.TabIndex = 1
            Me.grNoteHeader.TabStop = False
            '
            'cboCoin
            '
            Me.cboCoin.Location = New System.Drawing.Point(497, 44)
            Me.cboCoin.Name = "cboCoin"
            Me.cboCoin.Size = New System.Drawing.Size(67, 24)
            Me.cboCoin.TabIndex = 12
            '
            'lblNameCustomer
            '
            Me.lblNameCustomer.Location = New System.Drawing.Point(302, 16)
            Me.lblNameCustomer.Name = "lblNameCustomer"
            Me.lblNameCustomer.Size = New System.Drawing.Size(520, 19)
            Me.lblNameCustomer.TabIndex = 89
            '
            'lblConcept
            '
            Me.lblConcept.Location = New System.Drawing.Point(10, 47)
            Me.lblConcept.Name = "lblConcept"
            Me.lblConcept.Size = New System.Drawing.Size(76, 27)
            Me.lblConcept.TabIndex = 87
            Me.lblConcept.Text = "Concepto :"
            '
            'cmbTypeConceptNc
            '
            Me.cmbTypeConceptNc.Location = New System.Drawing.Point(115, 44)
            Me.cmbTypeConceptNc.Name = "cmbTypeConceptNc"
            Me.cmbTypeConceptNc.Size = New System.Drawing.Size(269, 24)
            Me.cmbTypeConceptNc.TabIndex = 11
            '
            'btnCustomerSearch
            '
            Me.btnCustomerSearch.Location = New System.Drawing.Point(266, 12)
            Me.btnCustomerSearch.Name = "btnCustomerSearch"
            Me.btnCustomerSearch.Size = New System.Drawing.Size(29, 24)
            Me.btnCustomerSearch.TabIndex = 80
            Me.btnCustomerSearch.Text = "..."
            '
            'lblCoin
            '
            Me.lblCoin.Location = New System.Drawing.Point(420, 44)
            Me.lblCoin.Name = "lblCoin"
            Me.lblCoin.Size = New System.Drawing.Size(67, 26)
            Me.lblCoin.TabIndex = 84
            Me.lblCoin.Text = "Moneda :"
            '
            'dtpDateNoteO
            '
            Me.dtpDateNoteO.CustomFormat = "dd/MM/yyyy"
            Me.dtpDateNoteO.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDateNoteO.Location = New System.Drawing.Point(702, 40)
            Me.dtpDateNoteO.Name = "dtpDateNoteO"
            Me.dtpDateNoteO.Size = New System.Drawing.Size(115, 22)
            Me.dtpDateNoteO.TabIndex = 13
            '
            'lblDateNoteB
            '
            Me.lblDateNoteB.Location = New System.Drawing.Point(637, 44)
            Me.lblDateNoteB.Name = "lblDateNoteB"
            Me.lblDateNoteB.Size = New System.Drawing.Size(58, 26)
            Me.lblDateNoteB.TabIndex = 81
            Me.lblDateNoteB.Text = "Fecha :"
            '
            'txtIdentification
            '
            Me.txtIdentification.Location = New System.Drawing.Point(139, 52)
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(144, 22)
            Me.txtIdentification.TabIndex = 10
            '
            'lblCustomerCode
            '
            Me.lblCustomerCode.Location = New System.Drawing.Point(34, 52)
            Me.lblCustomerCode.Name = "lblCustomerCode"
            Me.lblCustomerCode.Size = New System.Drawing.Size(105, 18)
            Me.lblCustomerCode.TabIndex = 82
            Me.lblCustomerCode.Text = "Codigo Cliente :"
            '
            'btnCancelO
            '
            Me.btnCancelO.Location = New System.Drawing.Point(350, 246)
            Me.btnCancelO.Name = "btnCancelO"
            Me.btnCancelO.Size = New System.Drawing.Size(77, 26)
            Me.btnCancelO.TabIndex = 97
            Me.btnCancelO.Text = "Cancelar"
            Me.TlTip1.SetToolTip(Me.btnCancelO, "Borra datos")
            '
            'btnAddIemO
            '
            Me.btnAddIemO.Location = New System.Drawing.Point(350, 218)
            Me.btnAddIemO.Name = "btnAddIemO"
            Me.btnAddIemO.Size = New System.Drawing.Size(77, 27)
            Me.btnAddIemO.TabIndex = 14
            Me.btnAddIemO.Text = "Adicionar"
            Me.TlTip1.SetToolTip(Me.btnAddIemO, "Adiciona concepto a nota credito")
            '
            'OtherNotes
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(894, 399)
            Me.Controls.Add(Me.btnCancelO)
            Me.Controls.Add(Me.btnAddIemO)
            Me.Controls.Add(Me.txtIdentification)
            Me.Controls.Add(Me.lblCustomerCode)
            Me.Controls.Add(Me.grNoteHeader)
            Me.Controls.Add(Me.grpOtherNc)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
            Me.Name = "OtherNotes"
            Me.Text = "Notas Crédito"
            Me.grpOtherNc.ResumeLayout(False)
            Me.grOtherNote.ResumeLayout(False)
            Me.grOtherIt.ResumeLayout(False)
            Me.grOtherIt.PerformLayout()
            CType(Me.dtgrOthernote, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grpValueItems.ResumeLayout(False)
            Me.grpValueItems.PerformLayout()
            CType(Me.picConceptNote, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grNoteHeader.ResumeLayout(False)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Dim AccountinDocId As Integer
        Private mintRowCount As Integer
        Private m_LocationR As New Point(5, 20)
        Dim dsLoadTypeNote As DataSet
        Dim dsOtherNotec As New DataSet
        Dim TotalNoteO As Decimal

        Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            AccountinDocId = 3
            LoadTypesNote()
            LoadCoins()
            txtIdentification.Focus()
        End Sub
        Private Sub LoadConceptsNote()
            Dim objConcepsNotes As New Billing.clsNote
            Dim objDataSet As DataSet
            objConcepsNotes.UdlFileName = gstrBackOfficeUDLName
            objConcepsNotes.NoteType = Billing.clsNote.enNoteType.Credit
            objConcepsNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            objDataSet = objConcepsNotes.LoadConcepsNdNc(AccountinDocId)
            mintRowCount = objDataSet.Tables(0).Rows.Count - 1
        End Sub 'Carga lista de Notas
        Private Function LoadTypesNote()
            Dim objNotes As New Billing.clsNote
            objNotes.UdlFileName = gstrBackOfficeUDLName
            dsOtherNotec = New DataSet
            dsOtherNotec.Tables.Add("OtherNotes")
            dsOtherNotec.Tables(0).Columns.Add("Tipo")
            dsOtherNotec.Tables(0).Columns.Add("Valor")
            Dim e As EventArgs
            Try
                dsLoadTypeNote = objNotes.LoadConcepsNdNc(AccountinDocId)
                RemoveHandler cmbTypeConceptNc.SelectedIndexChanged, AddressOf cmbTypeConceptNc_SelectedIndexChanged
                If dsLoadTypeNote.Tables(0).Rows.Count > 0 Then
                    cmbTypeConceptNc.DataSource = dsLoadTypeNote.Tables(0)
                    cmbTypeConceptNc.DisplayMember = "Description"
                    cmbTypeConceptNc.ValueMember = "ConceptId"
                End If
                AddHandler cmbTypeConceptNc.SelectedIndexChanged, AddressOf cmbTypeConceptNc_SelectedIndexChanged
            Catch ex As Exception
            End Try
        End Function

        Private Function LoadConceptsNotes()
            Dim objNotes As New Billing.clsNote
            Dim drConcepts() As DataRow
            Dim drConcept As DataRow
            Dim totalregistro As Integer
            objNotes.UdlFileName = gstrBackOfficeUDLName
            Try
                drConcepts = dsLoadTypeNote.Tables(1).Select("ConceptID=" & cmbTypeConceptNc.SelectedValue)
                For Each drConcept In drConcepts
                    Dim lblConcepNote As New Label
                    lblConcepNote.Text = drConcept.Item("DescripSettlements") & ":"
                    lblConcepNote.Name = "lblConcepNote" & drConcept.Item("Id")
                    lblConcepNote.Location = New Point(m_LocationR.X, m_LocationR.Y)
                    lblConcepNote.Size = New Size(100, lblConcepNote.Height)
                    picConceptNote.Controls.Add(lblConcepNote)
                    Dim txtConcepNote As New TextBox
                    ''        AQUI(TOY)
                    txtConcepNote.Text = ""
                    txtConcepNote.Name = "txtValor"
                    txtConcepNote.Location = New Point(m_LocationR.X + 105, m_LocationR.Y)
                    txtConcepNote.Tag = drConcept.Item("Id")
                    txtConcepNote.Size = New Size(100, txtConcepNote.Height)
                    txtConcepNote.TextAlign = HorizontalAlignment.Right
                    picConceptNote.Controls.Add(txtConcepNote)
                    AddHandler txtConcepNote.Leave, AddressOf SumValues
                    m_LocationR.Y += lblConcepNote.Height + 5
                Next
                txtValueRegis.Visible = True
                txtValueRegis.Text = totalregistro
                btnAddIemO.Focus()
            Catch ex As Exception
                MessageBox.Show("Algo pasa No se pudo cargar datos del Tiquete " & ex.Message, "Reembolso tiquetes", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Function

        Private Sub SumValues(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim ValuesSum As Decimal
            Dim valTxt As Object

            For Each valTxt In picConceptNote.Controls
                If TypeOf valTxt Is TextBox Then
                    ValuesSum = ValuesSum + Val(valTxt.Text)
                End If

            Next
            txtValueRegis.Text = ValuesSum
            lblValuenote.Visible = True
        End Sub

        Private Sub cmbTypeConceptNc_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbTypeConceptNc.SelectedIndexChanged
            picConceptNote.Controls.Clear()
            m_LocationR = New Point(5, 20)
            LoadConceptsNotes()
        End Sub
        Private Sub LoadCoins()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim drCoin As SqlClient.SqlDataReader
            Dim i As Integer
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Coins"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            Try
                If objDb.ExecuteSP() Then
                    drCoin = objDb.SqlDataReader
                    Do While drCoin.Read
                        cboCoin.Items.Add(drCoin("IATACODE"))
                        i += 1
                    Loop
                    objDb = Nothing
                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub txtIdentification_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIdentification.Leave
            Dim objCustomer As Customer.clsCustomer
            objCustomer = New Customer.clsCustomer
            If Len(txtIdentification.Text) > 2 Then
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = txtIdentification.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()
                        lblNameCustomer.Text = .ThirdParty.FirstName + " " + .ThirdParty.LastName
                    End With
                Catch ex As Exception
                    'ClearCustomerBoxes()
                    MessageBox.Show("Cliente no encontrado", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If
        End Sub
        Private Sub btnCustomerSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustomerSearch.Click

            Dim objCustomer As New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 1
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                lblNameCustomer.Text = ofrmSearch.ThirdPartyName
                txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
                lblNameCustomer.Tag = ofrmSearch.CustomerID
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub btnAddIemO_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        End Sub
        Private Function LoadOtherNote()
            Dim ds As New DataSet
            dtgrOthernote.DataSource = dsOtherNotec.Tables(0)
            dtgrOthernote.TableStyles(0).MappingName = dsOtherNotec.Tables(0).TableName
            dtgrOthernote.TableStyles(0).GridColumnStyles(0).MappingName = "Tipo"
            dtgrOthernote.TableStyles(0).GridColumnStyles(1).MappingName = "Valor"
        End Function
        Private Function ClearOtherNote()
            lblValuenote.Visible = False
            txtValueRegis.Visible = False
            picConceptNote.Controls.Clear()
            cmbTypeConceptNc.Text = ""
            txtValueRegis.Text = ""
            m_LocationR = New Point(5, 20)
        End Function

        Private Sub btnCancelO_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelO.Click
            lblValuenote.Visible = False
            txtValueRegis.Visible = False
            picConceptNote.Controls.Clear()
            cmbTypeConceptNc.Text = ""
            txtValueRegis.Text = ""
            m_LocationR = New Point(5, 20)
        End Sub

        Private Sub btnAddIemO_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddIemO.Click
            If txtValueRegis.Text = "" Then
                MessageBox.Show("No hay datos para agregar", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                If txtIdentification.Text = "" Or cboCoin.Text = "" Then
                    MessageBox.Show("Falta incluir dato de Moneda o Código de Cliente", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    If txtValueRegis.Text = 0 Then
                        MessageBox.Show("Falta incluir Valores", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Else

                        Dim drNoteC As DataRow
                        drNoteC = dsOtherNotec.Tables("OtherNotes").NewRow
                        drNoteC.Item("Tipo") = cmbTypeConceptNc.Text
                        drNoteC.Item("Valor") = txtValueRegis.Text
                        dsOtherNotec.Tables("OtherNotes").Rows.Add(drNoteC)
                        lblValueNoteTo.Visible = True
                        txtValueNotaTo.Visible = True
                        TotalNoteO = TotalNoteO + txtValueRegis.Text
                        txtValueNotaTo.Text = TotalNoteO

                        ' Se deshabilita encabezado de nota
                        txtIdentification.Enabled = False
                        btnCustomerSearch.Enabled = False
                        cboCoin.Enabled = False
                        dtpDateNoteO.Enabled = False
                        '
                        Me.cmbDestinoO.SelectedIndex = "0"
                        Me.cmbDestinoO.DisplayMember = "0"
                        Call LoadOtherNote()
                        Call ClearOtherNote()
                    End If

                End If
            End If
        End Sub

        Private Sub btnCancelNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelNote.Click
            Me.Finalize()
        End Sub

        Private Sub btnSaveOtherNoteC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveOtherNoteC.Click
            Dim frmDoc As frmAfectaFacturas

            Select Case cmbDestinoO.SelectedIndex
                Case 0
                    Dim drNoteC As DataRow
                    frmDoc = New frmAfectaFacturas
                    frmDoc.blnFactura = True

                Case 2
                    'Hace Deposito Cliente
                Case 3
                    frmDoc = New frmAfectaFacturas
                    frmDoc.blnFactura = False
            End Select
            frmDoc.Destino = Me.cmbDestinoO.SelectedIndex
            frmDoc.NoteValue = CDec(TotalNoteO) 'SR 04032006 Estaba Val(TotalNoteO)
            frmDoc.Customerid = lblNameCustomer.Tag
            frmDoc.NameCustomer = lblNameCustomer.Text
            frmDoc.LoadDoc()
            frmDoc.ShowDialog()

        End Sub

        Private Sub txtIdentification_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtIdentification.TextChanged

        End Sub
    End Class

End Namespace
