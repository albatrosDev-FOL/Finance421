Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmSearchReference
        Inherits IntegraMenuUserC.IntegraForm
        Dim oNotes As New Billing.clsNote
        Dim mdsInvoice As DataSet
        Dim bosearch As Boolean

        Public Property SearchOk() As Boolean
            Get
                Return bosearch
            End Get
            Set(ByVal Value As Boolean)
                bosearch = Value
            End Set
        End Property

        Public Property dsInvoice() As DataSet
            Get
                Return mdsInvoice
            End Get
            Set(ByVal Value As DataSet)
                mdsInvoice = Value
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
        Friend WithEvents lblHasta As IntegraMenuUserC.uscLabel
        Friend WithEvents txtNoteNumber As System.Windows.Forms.TextBox
        Friend WithEvents btnConfirmar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblDesde As IntegraMenuUserC.uscLabel
        Friend WithEvents grTypesSearch As System.Windows.Forms.GroupBox
        Friend WithEvents btnCancela As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtNumber As System.Windows.Forms.TextBox
        Friend WithEvents txtserie As System.Windows.Forms.TextBox
        Friend WithEvents optTicketNumber As System.Windows.Forms.RadioButton
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.dpRangeInitial = New System.Windows.Forms.DateTimePicker()
        Me.dpRangeFinally = New System.Windows.Forms.DateTimePicker()
        Me.grTypesSearch = New System.Windows.Forms.GroupBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
        Me.optTicketNumber = New System.Windows.Forms.RadioButton()
        Me.txtserie = New System.Windows.Forms.TextBox()
        Me.txtNumber = New System.Windows.Forms.TextBox()
        Me.rdRangeNote = New System.Windows.Forms.RadioButton()
        Me.rdTenNotes = New System.Windows.Forms.RadioButton()
        Me.txtNoteNumber = New System.Windows.Forms.TextBox()
        Me.lblHasta = New IntegraMenuUserC.uscLabel()
        Me.lblDesde = New IntegraMenuUserC.uscLabel()
        Me.rdNumberNote = New System.Windows.Forms.RadioButton()
        Me.btnConfirmar = New IntegraMenuUserC.uscIntegraBoton()
        Me.btnCancela = New IntegraMenuUserC.uscIntegraBoton()
        Me.grTypesSearch.SuspendLayout
        Me.SuspendLayout
        '
        'dpRangeInitial
        '
        Me.dpRangeInitial.CustomFormat = "dd/MM/yyyy"
        Me.dpRangeInitial.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dpRangeInitial.Location = New System.Drawing.Point(302, 102)
            Me.dpRangeInitial.Margin = New System.Windows.Forms.Padding(2)
            Me.dpRangeInitial.Name = "dpRangeInitial"
            Me.dpRangeInitial.Size = New System.Drawing.Size(80, 20)
            Me.dpRangeInitial.TabIndex = 4
            Me.dpRangeInitial.Visible = False
            '
            'dpRangeFinally
            '
            Me.dpRangeFinally.CustomFormat = "dd/MM/yyyy"
            Me.dpRangeFinally.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dpRangeFinally.Location = New System.Drawing.Point(428, 102)
            Me.dpRangeFinally.Margin = New System.Windows.Forms.Padding(2)
            Me.dpRangeFinally.Name = "dpRangeFinally"
            Me.dpRangeFinally.Size = New System.Drawing.Size(80, 20)
            Me.dpRangeFinally.TabIndex = 5
            Me.dpRangeFinally.Visible = False
            '
            'grTypesSearch
            '
            Me.grTypesSearch.Controls.Add(Me.Label1)
            Me.grTypesSearch.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.grTypesSearch.Controls.Add(Me.optTicketNumber)
            Me.grTypesSearch.Controls.Add(Me.txtserie)
            Me.grTypesSearch.Controls.Add(Me.txtNumber)
            Me.grTypesSearch.Controls.Add(Me.rdRangeNote)
            Me.grTypesSearch.Controls.Add(Me.rdTenNotes)
            Me.grTypesSearch.Controls.Add(Me.txtNoteNumber)
            Me.grTypesSearch.Controls.Add(Me.lblHasta)
            Me.grTypesSearch.Controls.Add(Me.lblDesde)
            Me.grTypesSearch.Controls.Add(Me.dpRangeInitial)
            Me.grTypesSearch.Controls.Add(Me.dpRangeFinally)
            Me.grTypesSearch.Controls.Add(Me.rdNumberNote)
            Me.grTypesSearch.Location = New System.Drawing.Point(2, 1)
            Me.grTypesSearch.Margin = New System.Windows.Forms.Padding(2)
            Me.grTypesSearch.Name = "grTypesSearch"
            Me.grTypesSearch.Padding = New System.Windows.Forms.Padding(2)
            Me.grTypesSearch.Size = New System.Drawing.Size(562, 220)
            Me.grTypesSearch.TabIndex = 2
            Me.grTypesSearch.TabStop = False
            Me.grTypesSearch.Tag = "1"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(14, 23)
            Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(59, 13)
            Me.Label1.TabIndex = 11
            Me.Label1.Text = "Sucursales"
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(85, 17)
            Me.cboListTravelAgencyBranchs.Margin = New System.Windows.Forms.Padding(2)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(296, 21)
            Me.cboListTravelAgencyBranchs.TabIndex = 1
            '
            'optTicketNumber
            '
            Me.optTicketNumber.Location = New System.Drawing.Point(16, 185)
            Me.optTicketNumber.Margin = New System.Windows.Forms.Padding(2)
            Me.optTicketNumber.Name = "optTicketNumber"
            Me.optTicketNumber.Size = New System.Drawing.Size(234, 18)
            Me.optTicketNumber.TabIndex = 8
            Me.optTicketNumber.Text = "Numero de Tiquete"
            '
            'txtserie
            '
            Me.txtserie.Location = New System.Drawing.Point(257, 184)
            Me.txtserie.Margin = New System.Windows.Forms.Padding(2)
            Me.txtserie.MaxLength = 6
            Me.txtserie.Name = "txtserie"
            Me.txtserie.Size = New System.Drawing.Size(62, 20)
            Me.txtserie.TabIndex = 9
            Me.txtserie.Visible = False
            '
            'txtNumber
            '
            Me.txtNumber.Location = New System.Drawing.Point(323, 184)
            Me.txtNumber.Margin = New System.Windows.Forms.Padding(2)
            Me.txtNumber.MaxLength = 20
            Me.txtNumber.Name = "txtNumber"
            Me.txtNumber.Size = New System.Drawing.Size(91, 20)
            Me.txtNumber.TabIndex = 10
            Me.txtNumber.Visible = False
            '
            'rdRangeNote
            '
            Me.rdRangeNote.Location = New System.Drawing.Point(14, 98)
            Me.rdRangeNote.Margin = New System.Windows.Forms.Padding(2)
            Me.rdRangeNote.Name = "rdRangeNote"
            Me.rdRangeNote.Size = New System.Drawing.Size(236, 22)
            Me.rdRangeNote.TabIndex = 3
            Me.rdRangeNote.Text = "Un rango de Fecha"
            '
            'rdTenNotes
            '
            Me.rdTenNotes.Checked = True
            Me.rdTenNotes.Location = New System.Drawing.Point(14, 54)
            Me.rdTenNotes.Margin = New System.Windows.Forms.Padding(2)
            Me.rdTenNotes.Name = "rdTenNotes"
            Me.rdTenNotes.Size = New System.Drawing.Size(236, 23)
            Me.rdTenNotes.TabIndex = 2
            Me.rdTenNotes.TabStop = True
            Me.rdTenNotes.Text = "Ultimas 10 Pre-Facturas"
            '
            'txtNoteNumber
            '
            Me.txtNoteNumber.Location = New System.Drawing.Point(256, 141)
            Me.txtNoteNumber.Margin = New System.Windows.Forms.Padding(2)
            Me.txtNoteNumber.Name = "txtNoteNumber"
            Me.txtNoteNumber.Size = New System.Drawing.Size(137, 20)
            Me.txtNoteNumber.TabIndex = 7
            Me.txtNoteNumber.Visible = False
            '
            'lblHasta
            '
            Me.lblHasta.AutoSize = True
            Me.lblHasta.Location = New System.Drawing.Point(386, 102)
            Me.lblHasta.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(38, 13)
            Me.lblHasta.TabIndex = 3
            Me.lblHasta.Text = "Hasta:"
            Me.lblHasta.Visible = False
            '
            'lblDesde
            '
            Me.lblDesde.AutoSize = True
            Me.lblDesde.Location = New System.Drawing.Point(254, 103)
            Me.lblDesde.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblDesde.Name = "lblDesde"
            Me.lblDesde.Size = New System.Drawing.Size(41, 13)
            Me.lblDesde.TabIndex = 6
            Me.lblDesde.Text = "Desde:"
            Me.lblDesde.Visible = False
            '
            'rdNumberNote
            '
            Me.rdNumberNote.Location = New System.Drawing.Point(14, 139)
            Me.rdNumberNote.Margin = New System.Windows.Forms.Padding(2)
            Me.rdNumberNote.Name = "rdNumberNote"
            Me.rdNumberNote.Size = New System.Drawing.Size(236, 23)
            Me.rdNumberNote.TabIndex = 6
            Me.rdNumberNote.Text = "Numero de Pre-Factura"
            '
            'btnConfirmar
            '
            Me.btnConfirmar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnConfirmar.Location = New System.Drawing.Point(406, 235)
            Me.btnConfirmar.Margin = New System.Windows.Forms.Padding(2)
            Me.btnConfirmar.Name = "btnConfirmar"
            Me.btnConfirmar.Size = New System.Drawing.Size(80, 21)
            Me.btnConfirmar.TabIndex = 11
            Me.btnConfirmar.Text = "Aceptar"
            Me.btnConfirmar.UseVisualStyleBackColor = False
            '
            'btnCancela
            '
            Me.btnCancela.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCancela.Location = New System.Drawing.Point(490, 235)
            Me.btnCancela.Margin = New System.Windows.Forms.Padding(2)
            Me.btnCancela.Name = "btnCancela"
            Me.btnCancela.Size = New System.Drawing.Size(80, 21)
            Me.btnCancela.TabIndex = 12
            Me.btnCancela.Text = "Cancelar"
            Me.btnCancela.UseVisualStyleBackColor = False
            '
            'frmSearchReference
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(573, 266)
            Me.Controls.Add(Me.btnCancela)
            Me.Controls.Add(Me.btnConfirmar)
            Me.Controls.Add(Me.grTypesSearch)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2)
            Me.MaximizeBox = false
        Me.MinimizeBox = false
        Me.Name = "frmSearchReference"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Listar Pre-Facturas"
        Me.grTypesSearch.ResumeLayout(false)
        Me.grTypesSearch.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub rdTenNotes_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdTenNotes.CheckedChanged
            grTypesSearch.Tag = 1
            lblDesde.Visible = False
            lblHasta.Visible = False
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            txtNoteNumber.Visible = False
            txtserie.Visible = False
            txtNumber.Visible = False
        End Sub

        Private Sub rdRangeNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdRangeNote.CheckedChanged
            grTypesSearch.Tag = 2
            lblDesde.Visible = True
            lblHasta.Visible = True
            dpRangeInitial.Visible = True
            dpRangeFinally.Visible = True
            txtNoteNumber.Visible = False
            txtserie.Visible = False
            txtNumber.Visible = False

            dpRangeInitial.Focus()
        End Sub

        Private Sub rdNumberNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdNumberNote.CheckedChanged
            grTypesSearch.Tag = 3
            lblDesde.Visible = False
            lblHasta.Visible = False
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            txtNoteNumber.Visible = True
            txtserie.Visible = False
            txtNumber.Visible = False

            txtNoteNumber.Focus()
        End Sub

        Private Sub btnConfirmar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirmar.Click
            Dim oReference As New Billing.clsReference

            oReference.UdlFileName = gstrBackOfficeUDLName
            oReference.TravelAgencyBranchId = Me.cboListTravelAgencyBranchs.SelectedValue
            oReference.Number = ""

            Select Case grTypesSearch.Tag
                Case 1 ' Top 10
                    Me.dsInvoice = oReference.ListReference(True)
                    Me.SearchOk = True
                    Me.Hide()

                Case 2 '' Range
                    If dpRangeFinally.Value < dpRangeInitial.Value Then
                        MessageBox.Show("Fecha final menor que fecha Inicial", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    Else
                        Me.dsInvoice = oReference.ListReference(dpRangeInitial.Value, dpRangeFinally.Value)
                        Me.SearchOk = True
                        Me.Hide()
                    End If
                Case 3 '' number
                    oReference.Number = txtNoteNumber.Text
                    Me.dsInvoice = oReference.ListReference(False)
                    If dsInvoice.Tables(0).Rows.Count = 0 Then
                        MessageBox.Show("Pre-Factura no Encontrada", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    Else
                        Me.SearchOk = True
                        Me.Hide()
                    End If
                Case 4 'Ticket Number
                    If Len(Trim(txtserie.Text)) = 0 And Len(Trim(txtNumber.Text)) = 0 Then
                        MessageBox.Show("Debe digitar serie y numero de tiquete", "Busqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    Me.dsInvoice = oReference.ListByTicket(Trim(txtserie.Text), Trim(txtNumber.Text))
                    If dsInvoice.Tables(0).Rows.Count = 0 Then
                        MessageBox.Show("Factura no Encontrada", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    Else
                        Me.SearchOk = True
                        Me.Hide()
                    End If
            End Select
        End Sub

        Private Sub btnCancela_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancela.Click
            Me.SearchOk = False
            Me.Hide()
        End Sub

        Private Sub optTicketNumber_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optTicketNumber.CheckedChanged
            grTypesSearch.Tag = 4
            lblDesde.Visible = False
            lblHasta.Visible = False
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            txtNoteNumber.Visible = False
            txtserie.Visible = True
            txtNumber.Visible = True

            txtserie.Focus()
        End Sub

        Private Sub frmSearchReference_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call ListTravelAgencyBranches()
        End Sub

        Private Sub ListTravelAgencyBranches()
            Dim objTravelagencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBrnche As DataSet

            With objTravelagencyBranches
                .UdlFileName = gstrBackOfficeUDLName
                .Name = ""
                dsTravelAgencyBrnche = .List
            End With

            With Me.cboListTravelAgencyBranchs
                .DataSource = dsTravelAgencyBrnche.Tables(0)
                .DisplayMember = "Name"
                .ValueMember = "ID"
            End With
        End Sub

        Private Sub lblHasta_Click(sender As Object, e As EventArgs) Handles lblHasta.Click

        End Sub

        Private Sub txtserie_TextChanged(sender As Object, e As EventArgs) Handles txtserie.TextChanged
            If Len(txtserie.Text) = 6 Then txtNumber.Focus()
        End Sub
    End Class
End Namespace

