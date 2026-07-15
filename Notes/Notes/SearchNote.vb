Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Notes
    Public Class frmSearchNote
        Inherits IntegraMenuUserC.IntegraForm
        Dim oNotes As New Billing.clsNote
        Dim dsNote As DataSet
        Dim dsDetaNote As DataSet
        Dim dsTaxesNote As DataSet
        Dim bosearch As Boolean
        Private objCustomer As Customer.clsCustomer

        Public Property SearchOk() As Boolean
            Get
                Return bosearch
            End Get
            Set(ByVal Value As Boolean)
                bosearch = Value
            End Set
        End Property
        Public Property dsDetailNote() As DataSet
            Get
                Return dsDetaNote
            End Get
            Set(ByVal Value As DataSet)
                dsDetaNote = Value
            End Set
        End Property
        Public Property dsNotes() As DataSet
            Get
                Return dsNote
            End Get
            Set(ByVal Value As DataSet)
                dsNote = Value
            End Set
        End Property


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
        Friend WithEvents rdNumberNote As System.Windows.Forms.RadioButton
        Friend WithEvents rdRangeNote As System.Windows.Forms.RadioButton
        Friend WithEvents rdTenNotes As System.Windows.Forms.RadioButton
        Friend WithEvents dpRangeInitial As System.Windows.Forms.DateTimePicker
        Friend WithEvents dpRangeFinally As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblHasta As System.Windows.Forms.Label
        Friend WithEvents lblNoteNumber As System.Windows.Forms.Label
        Friend WithEvents txtNoteNumber As System.Windows.Forms.TextBox
        Friend WithEvents btnConfirmar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblDesde As System.Windows.Forms.Label
        Friend WithEvents grTypesSearch As System.Windows.Forms.GroupBox
        Friend WithEvents btnCancela As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents rdbtTicket As System.Windows.Forms.RadioButton
        Friend WithEvents txtSerie As System.Windows.Forms.TextBox
        Friend WithEvents txtNumber As System.Windows.Forms.TextBox
        Friend WithEvents lblTicket As System.Windows.Forms.Label
        Friend WithEvents rdCliente As System.Windows.Forms.RadioButton
        Friend WithEvents lblCliente As System.Windows.Forms.Label
        Friend WithEvents txtC As System.Windows.Forms.TextBox
        Friend WithEvents cmdCustomerSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNCli As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.dpRangeInitial = New System.Windows.Forms.DateTimePicker()
            Me.dpRangeFinally = New System.Windows.Forms.DateTimePicker()
            Me.grTypesSearch = New System.Windows.Forms.GroupBox()
            Me.rdCliente = New System.Windows.Forms.RadioButton()
            Me.rdbtTicket = New System.Windows.Forms.RadioButton()
            Me.rdNumberNote = New System.Windows.Forms.RadioButton()
            Me.rdRangeNote = New System.Windows.Forms.RadioButton()
            Me.rdTenNotes = New System.Windows.Forms.RadioButton()
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.lblNoteNumber = New IntegraMenuUserC.uscLabel()
            Me.txtNoteNumber = New System.Windows.Forms.TextBox()
            Me.btnConfirmar = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblDesde = New IntegraMenuUserC.uscLabel()
            Me.btnCancela = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtSerie = New System.Windows.Forms.TextBox()
            Me.txtNumber = New System.Windows.Forms.TextBox()
            Me.lblTicket = New IntegraMenuUserC.uscLabel()
            Me.lblCliente = New IntegraMenuUserC.uscLabel()
            Me.txtC = New System.Windows.Forms.TextBox()
            Me.cmdCustomerSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblNCli = New IntegraMenuUserC.uscLabel()
            Me.grTypesSearch.SuspendLayout()
            Me.SuspendLayout()
            '
            'dpRangeInitial
            '
            Me.dpRangeInitial.CustomFormat = "dd/MM/yyyy"
            Me.dpRangeInitial.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dpRangeInitial.Location = New System.Drawing.Point(58, 75)
            Me.dpRangeInitial.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.dpRangeInitial.Name = "dpRangeInitial"
            Me.dpRangeInitial.Size = New System.Drawing.Size(80, 20)
            Me.dpRangeInitial.TabIndex = 0
            Me.dpRangeInitial.Visible = False
            '
            'dpRangeFinally
            '
            Me.dpRangeFinally.CustomFormat = "dd/MM/yyyy"
            Me.dpRangeFinally.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dpRangeFinally.Location = New System.Drawing.Point(172, 75)
            Me.dpRangeFinally.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.dpRangeFinally.Name = "dpRangeFinally"
            Me.dpRangeFinally.Size = New System.Drawing.Size(80, 20)
            Me.dpRangeFinally.TabIndex = 1
            Me.dpRangeFinally.Visible = False
            '
            'grTypesSearch
            '
            Me.grTypesSearch.Controls.Add(Me.rdCliente)
            Me.grTypesSearch.Controls.Add(Me.rdbtTicket)
            Me.grTypesSearch.Controls.Add(Me.rdNumberNote)
            Me.grTypesSearch.Controls.Add(Me.rdRangeNote)
            Me.grTypesSearch.Controls.Add(Me.rdTenNotes)
            Me.grTypesSearch.Location = New System.Drawing.Point(2, -1)
            Me.grTypesSearch.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grTypesSearch.Name = "grTypesSearch"
            Me.grTypesSearch.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grTypesSearch.Size = New System.Drawing.Size(460, 67)
            Me.grTypesSearch.TabIndex = 2
            Me.grTypesSearch.TabStop = False
            '
            'rdCliente
            '
            Me.rdCliente.Location = New System.Drawing.Point(144, 37)
            Me.rdCliente.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.rdCliente.Name = "rdCliente"
            Me.rdCliente.Size = New System.Drawing.Size(154, 23)
            Me.rdCliente.TabIndex = 7
            Me.rdCliente.Text = "Cliente"
            '
            'rdbtTicket
            '
            Me.rdbtTicket.Location = New System.Drawing.Point(8, 37)
            Me.rdbtTicket.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.rdbtTicket.Name = "rdbtTicket"
            Me.rdbtTicket.Size = New System.Drawing.Size(132, 23)
            Me.rdbtTicket.TabIndex = 3
            Me.rdbtTicket.Text = "Numero de tiquete"
            '
            'rdNumberNote
            '
            Me.rdNumberNote.Location = New System.Drawing.Point(144, 15)
            Me.rdNumberNote.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.rdNumberNote.Name = "rdNumberNote"
            Me.rdNumberNote.Size = New System.Drawing.Size(152, 23)
            Me.rdNumberNote.TabIndex = 2
            Me.rdNumberNote.Text = "Numero de Nota"
            '
            'rdRangeNote
            '
            Me.rdRangeNote.Location = New System.Drawing.Point(303, 15)
            Me.rdRangeNote.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.rdRangeNote.Name = "rdRangeNote"
            Me.rdRangeNote.Size = New System.Drawing.Size(151, 23)
            Me.rdRangeNote.TabIndex = 1
            Me.rdRangeNote.Text = "Un rango de Fecha"
            '
            'rdTenNotes
            '
            Me.rdTenNotes.Location = New System.Drawing.Point(8, 15)
            Me.rdTenNotes.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.rdTenNotes.Name = "rdTenNotes"
            Me.rdTenNotes.Size = New System.Drawing.Size(132, 23)
            Me.rdTenNotes.TabIndex = 0
            Me.rdTenNotes.Text = "Ultimas 10 Notas"
            '
            'lblHasta
            '
            Me.lblHasta.Location = New System.Drawing.Point(136, 75)
            Me.lblHasta.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(36, 22)
            Me.lblHasta.TabIndex = 3
            Me.lblHasta.Text = "Hasta:"
            Me.lblHasta.Visible = False
            '
            'lblNoteNumber
            '
            Me.lblNoteNumber.Location = New System.Drawing.Point(14, 75)
            Me.lblNoteNumber.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblNoteNumber.Name = "lblNoteNumber"
            Me.lblNoteNumber.Size = New System.Drawing.Size(72, 22)
            Me.lblNoteNumber.TabIndex = 3
            Me.lblNoteNumber.Text = "Nota número :"
            Me.lblNoteNumber.Visible = False
            '
            'txtNoteNumber
            '
            Me.txtNoteNumber.Location = New System.Drawing.Point(80, 75)
            Me.txtNoteNumber.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtNoteNumber.Name = "txtNoteNumber"
            Me.txtNoteNumber.Size = New System.Drawing.Size(73, 20)
            Me.txtNoteNumber.TabIndex = 4
            Me.txtNoteNumber.Visible = False
            '
            'btnConfirmar
            '
            Me.btnConfirmar.Location = New System.Drawing.Point(305, 73)
            Me.btnConfirmar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.btnConfirmar.Name = "btnConfirmar"
            Me.btnConfirmar.Size = New System.Drawing.Size(74, 21)
            Me.btnConfirmar.TabIndex = 5
            Me.btnConfirmar.Text = "Aceptar"
            '
            'lblDesde
            '
            Me.lblDesde.Location = New System.Drawing.Point(14, 75)
            Me.lblDesde.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblDesde.Name = "lblDesde"
            Me.lblDesde.Size = New System.Drawing.Size(36, 22)
            Me.lblDesde.TabIndex = 6
            Me.lblDesde.Text = "Desde:"
            Me.lblDesde.Visible = False
            '
            'btnCancela
            '
            Me.btnCancela.Location = New System.Drawing.Point(383, 73)
            Me.btnCancela.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.btnCancela.Name = "btnCancela"
            Me.btnCancela.Size = New System.Drawing.Size(73, 21)
            Me.btnCancela.TabIndex = 7
            Me.btnCancela.Text = "Cancelar"
            '
            'txtSerie
            '
            Me.txtSerie.Location = New System.Drawing.Point(58, 75)
            Me.txtSerie.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtSerie.Name = "txtSerie"
            Me.txtSerie.Size = New System.Drawing.Size(44, 20)
            Me.txtSerie.TabIndex = 8
            Me.txtSerie.Visible = False
            '
            'txtNumber
            '
            Me.txtNumber.Location = New System.Drawing.Point(100, 75)
            Me.txtNumber.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtNumber.Name = "txtNumber"
            Me.txtNumber.Size = New System.Drawing.Size(91, 20)
            Me.txtNumber.TabIndex = 9
            Me.txtNumber.Visible = False
            '
            'lblTicket
            '
            Me.lblTicket.Location = New System.Drawing.Point(14, 75)
            Me.lblTicket.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblTicket.Name = "lblTicket"
            Me.lblTicket.Size = New System.Drawing.Size(44, 22)
            Me.lblTicket.TabIndex = 10
            Me.lblTicket.Text = "Tiquete :"
            Me.lblTicket.Visible = False
            '
            'lblCliente
            '
            Me.lblCliente.Location = New System.Drawing.Point(14, 75)
            Me.lblCliente.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblCliente.Name = "lblCliente"
            Me.lblCliente.Size = New System.Drawing.Size(44, 22)
            Me.lblCliente.TabIndex = 11
            Me.lblCliente.Text = "Cliente:"
            Me.lblCliente.Visible = False
            '
            'txtC
            '
            Me.txtC.Location = New System.Drawing.Point(58, 75)
            Me.txtC.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtC.Name = "txtC"
            Me.txtC.Size = New System.Drawing.Size(91, 20)
            Me.txtC.TabIndex = 12
            '
            'cmdCustomerSearch
            '
            Me.cmdCustomerSearch.Location = New System.Drawing.Point(152, 75)
            Me.cmdCustomerSearch.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdCustomerSearch.Name = "cmdCustomerSearch"
            Me.cmdCustomerSearch.Size = New System.Drawing.Size(21, 20)
            Me.cmdCustomerSearch.TabIndex = 13
            Me.cmdCustomerSearch.Text = "..."
            '
            'lblNCli
            '
            Me.lblNCli.AutoSize = True
            Me.lblNCli.Location = New System.Drawing.Point(180, 75)
            Me.lblNCli.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblNCli.Name = "lblNCli"
            Me.lblNCli.Size = New System.Drawing.Size(0, 13)
            Me.lblNCli.TabIndex = 14
            Me.lblNCli.Visible = False
            '
            'frmSearchNote
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(474, 112)
            Me.Controls.Add(Me.lblNCli)
            Me.Controls.Add(Me.cmdCustomerSearch)
            Me.Controls.Add(Me.txtC)
            Me.Controls.Add(Me.lblCliente)
            Me.Controls.Add(Me.lblTicket)
            Me.Controls.Add(Me.txtNumber)
            Me.Controls.Add(Me.txtSerie)
            Me.Controls.Add(Me.txtNoteNumber)
            Me.Controls.Add(Me.btnCancela)
            Me.Controls.Add(Me.lblDesde)
            Me.Controls.Add(Me.btnConfirmar)
            Me.Controls.Add(Me.lblHasta)
            Me.Controls.Add(Me.grTypesSearch)
            Me.Controls.Add(Me.dpRangeFinally)
            Me.Controls.Add(Me.dpRangeInitial)
            Me.Controls.Add(Me.lblNoteNumber)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSearchNote"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Listar Notas"
            Me.grTypesSearch.ResumeLayout(False)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private Sub rdTenNotes_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdTenNotes.CheckedChanged
            grTypesSearch.Tag = 1
            lblNoteNumber.Visible = False
            txtNoteNumber.Visible = False
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            lblDesde.Visible = False
            lblHasta.Visible = False
            lblTicket.Visible = False
            txtSerie.Visible = False
            txtNumber.Visible = False
            lblCliente.Visible = False
            txtC.Visible = False
            lblNCli.Visible = False
            cmdCustomerSearch.Visible = False
        End Sub

        Private Sub rdRangeNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdRangeNote.CheckedChanged
            grTypesSearch.Tag = 2
            lblDesde.Visible = True
            lblHasta.Visible = True
            lblNoteNumber.Visible = False
            txtNoteNumber.Visible = False
            dpRangeInitial.Visible = True
            dpRangeFinally.Visible = True
            lblTicket.Visible = False
            txtSerie.Visible = False
            txtNumber.Visible = False
            dpRangeInitial.Focus()
            lblCliente.Visible = False
            txtC.Visible = False
            lblNCli.Visible = False
            cmdCustomerSearch.Visible = False
        End Sub

        Private Sub rdNumberNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdNumberNote.CheckedChanged
            grTypesSearch.Tag = 3
            lblNoteNumber.Visible = True
            txtNoteNumber.Visible = True
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            lblDesde.Visible = False
            lblHasta.Visible = False
            lblTicket.Visible = False
            txtSerie.Visible = False
            txtNumber.Visible = False
            lblCliente.Visible = False
            txtNoteNumber.Focus()
            txtC.Visible = False
            lblNCli.Visible = False
            cmdCustomerSearch.Visible = False
        End Sub

        Private Sub rdbtTicket_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtTicket.CheckedChanged
            grTypesSearch.Tag = 4
            lblNoteNumber.Visible = False
            txtNoteNumber.Visible = False
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            lblDesde.Visible = False
            lblHasta.Visible = False
            lblTicket.Visible = True
            txtSerie.Visible = True
            txtNumber.Visible = True
            lblCliente.Visible = False
            txtSerie.Focus()
            txtC.Visible = False
            lblNCli.Visible = False
            cmdCustomerSearch.Visible = False
        End Sub

        Private Sub btnConfirmar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirmar.Click
            oNotes = New Billing.clsNote
            oNotes.UdlFileName = gstrBackOfficeUDLName
            oNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            oNotes.NoteType = Billing.clsNote.enNoteType.Credit
            Dim dateIn As Date
            Dim dateFi As Date
            Dim debitcredit As Integer
            Select Case grTypesSearch.Tag
                Case 1 ' Top 10
                    Me.dsNote = oNotes.List(True)
                    Me.SearchOk = True
                    Me.Hide()
                Case 2 '' Range
                    dateIn = dpRangeInitial.Value
                    dateFi = dpRangeFinally.Value
                    oNotes.NoteDate = dateIn
                    oNotes.DateFinal = dateFi
                    If dpRangeFinally.Value < dpRangeInitial.Value Then
                        MessageBox.Show("Fecha final menor que fecha Inicial", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    End If
                    Me.dsNote = oNotes.List(dpRangeInitial.Value, dpRangeFinally.Value)
                    If dsNote.Tables(0).Rows.Count = 0 Then
                        MessageBox.Show("No hay información entre ese rango de fecha", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    Else
                        Me.SearchOk = True
                        Me.Hide()
                    End If

                Case 3 '' number
                    oNotes.NumberNote = txtNoteNumber.Text
                    'oNotes.List(False)
                    Me.dsNote = oNotes.List(False)
                    If dsNote.Tables(0).Rows.Count = 0 Then
                        MessageBox.Show("No existe numero de Nota", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    Else
                        Me.SearchOk = True
                        Me.Hide()
                    End If
                Case 4 '' Numbet Ticket
                    oNotes.Serie = txtSerie.Text
                    oNotes.Number = txtNumber.Text
                    Me.dsNote = oNotes.ListTicket
                    If dsNote.Tables(0).Rows.Count = 0 Then
                        MessageBox.Show("No se econtro numero de Tiquete", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    Else
                        Me.SearchOk = True
                        Me.Hide()
                    End If
                Case 5 '' Cliente
                    oNotes.CustomerId = txtC.Tag
                    Me.dsNote = oNotes.ListTicket
                    If dsNote.Tables(0).Rows.Count = 0 Then
                        MessageBox.Show("No se econtro cliente ", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    Else
                        Me.SearchOk = True
                        Me.Hide()
                    End If
                Case Else
                    MessageBox.Show("No ha seleccionado Criterio de busqueda", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.SearchOk = False
            End Select

        End Sub

        Private Sub btnCancela_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancela.Click
            Me.SearchOk = False
            Me.Hide()
        End Sub

        Private Sub frmSearchNote_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            rdTenNotes.Checked = True
        End Sub

        Private Sub rdCliente_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdCliente.CheckedChanged
            grTypesSearch.Tag = 5
            lblNoteNumber.Visible = False
            txtNoteNumber.Visible = False
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            lblDesde.Visible = False
            lblHasta.Visible = False
            lblTicket.Visible = False
            txtSerie.Visible = False
            txtNumber.Visible = False
            lblCliente.Visible = True
            cmdCustomerSearch.Visible = True
            txtC.Visible = True
            lblNCli.Visible = True
            txtC.Focus()
        End Sub

        Private Sub cmdCustomerSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCustomerSearch.Click
            ShowCustomerSearchForm()
        End Sub
        Private Sub ShowCustomerSearchForm()
            Dim ofrmSearch As New frmCustomerSearch
            Dim bLoadReasonCode As Boolean
            Dim bLoadCCenter As Boolean
            Dim bLoadEmployeeId As Boolean
            Const CUSTOMER As Integer = 1
            ofrmSearch.ThirdPartyTypeID = CUSTOMER
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                PopulateCustomer()
            End If
            ofrmSearch = Nothing
        End Sub
        Private Function PopulateCustomer()
            txtC.Text = objCustomer.ThirdParty.DocumentNumber
            lblNCli.Text =  IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
            txtC.Tag = objCustomer.ThirdPartyID
        End Function
    End Class
End Namespace

