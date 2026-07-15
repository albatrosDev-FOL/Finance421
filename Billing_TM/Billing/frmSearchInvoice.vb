Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmSearchInvoice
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
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.dpRangeInitial = New System.Windows.Forms.DateTimePicker()
            Me.dpRangeFinally = New System.Windows.Forms.DateTimePicker()
            Me.grTypesSearch = New System.Windows.Forms.GroupBox()
            Me.optTicketNumber = New System.Windows.Forms.RadioButton()
            Me.txtserie = New System.Windows.Forms.TextBox()
            Me.txtNumber = New System.Windows.Forms.TextBox()
            Me.rdNumberNote = New System.Windows.Forms.RadioButton()
            Me.rdRangeNote = New System.Windows.Forms.RadioButton()
            Me.rdTenNotes = New System.Windows.Forms.RadioButton()
            Me.txtNoteNumber = New System.Windows.Forms.TextBox()
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.lblDesde = New IntegraMenuUserC.uscLabel()
            Me.btnConfirmar = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnCancela = New IntegraMenuUserC.uscIntegraBoton()
            Me.grTypesSearch.SuspendLayout()
            Me.SuspendLayout()
            '
            'dpRangeInitial
            '
            Me.dpRangeInitial.CustomFormat = "dd/MM/yyyy"
            Me.dpRangeInitial.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dpRangeInitial.Location = New System.Drawing.Point(247, 55)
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
            Me.dpRangeFinally.Location = New System.Drawing.Point(395, 56)
            Me.dpRangeFinally.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.dpRangeFinally.Name = "dpRangeFinally"
            Me.dpRangeFinally.Size = New System.Drawing.Size(80, 20)
            Me.dpRangeFinally.TabIndex = 1
            Me.dpRangeFinally.Visible = False
            '
            'grTypesSearch
            '
            Me.grTypesSearch.Controls.Add(Me.optTicketNumber)
            Me.grTypesSearch.Controls.Add(Me.txtserie)
            Me.grTypesSearch.Controls.Add(Me.txtNumber)
            Me.grTypesSearch.Controls.Add(Me.rdNumberNote)
            Me.grTypesSearch.Controls.Add(Me.rdRangeNote)
            Me.grTypesSearch.Controls.Add(Me.rdTenNotes)
            Me.grTypesSearch.Controls.Add(Me.txtNoteNumber)
            Me.grTypesSearch.Controls.Add(Me.lblHasta)
            Me.grTypesSearch.Controls.Add(Me.lblDesde)
            Me.grTypesSearch.Controls.Add(Me.dpRangeInitial)
            Me.grTypesSearch.Controls.Add(Me.dpRangeFinally)
            Me.grTypesSearch.Location = New System.Drawing.Point(2, 1)
            Me.grTypesSearch.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grTypesSearch.Name = "grTypesSearch"
            Me.grTypesSearch.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grTypesSearch.Size = New System.Drawing.Size(488, 178)
            Me.grTypesSearch.TabIndex = 2
            Me.grTypesSearch.TabStop = False
            Me.grTypesSearch.Tag = "1"
            '
            'optTicketNumber
            '
            Me.optTicketNumber.Location = New System.Drawing.Point(14, 141)
            Me.optTicketNumber.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.optTicketNumber.Name = "optTicketNumber"
            Me.optTicketNumber.Size = New System.Drawing.Size(164, 19)
            Me.optTicketNumber.TabIndex = 5
            Me.optTicketNumber.Text = "Numero de Tiquete"
            '
            'txtserie
            '
            Me.txtserie.Location = New System.Drawing.Point(196, 141)
            Me.txtserie.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtserie.MaxLength = 6
            Me.txtserie.Name = "txtserie"
            Me.txtserie.Size = New System.Drawing.Size(66, 20)
            Me.txtserie.TabIndex = 6
            Me.txtserie.Visible = False
            '
            'txtNumber
            '
            Me.txtNumber.Location = New System.Drawing.Point(266, 141)
            Me.txtNumber.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtNumber.MaxLength = 20
            Me.txtNumber.Name = "txtNumber"
            Me.txtNumber.Size = New System.Drawing.Size(91, 20)
            Me.txtNumber.TabIndex = 7
            Me.txtNumber.Visible = False
            '
            'rdNumberNote
            '
            Me.rdNumberNote.Location = New System.Drawing.Point(14, 97)
            Me.rdNumberNote.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.rdNumberNote.Name = "rdNumberNote"
            Me.rdNumberNote.Size = New System.Drawing.Size(164, 23)
            Me.rdNumberNote.TabIndex = 2
            Me.rdNumberNote.Text = "Numero de Factura"
            '
            'rdRangeNote
            '
            Me.rdRangeNote.Location = New System.Drawing.Point(14, 55)
            Me.rdRangeNote.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.rdRangeNote.Name = "rdRangeNote"
            Me.rdRangeNote.Size = New System.Drawing.Size(164, 23)
            Me.rdRangeNote.TabIndex = 1
            Me.rdRangeNote.Text = "Un rango de Fecha"
            '
            'rdTenNotes
            '
            Me.rdTenNotes.Checked = True
            Me.rdTenNotes.Location = New System.Drawing.Point(14, 15)
            Me.rdTenNotes.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.rdTenNotes.Name = "rdTenNotes"
            Me.rdTenNotes.Size = New System.Drawing.Size(164, 23)
            Me.rdTenNotes.TabIndex = 0
            Me.rdTenNotes.TabStop = True
            Me.rdTenNotes.Text = "Ultimas 10 Facturas"
            '
            'txtNoteNumber
            '
            Me.txtNoteNumber.Location = New System.Drawing.Point(196, 97)
            Me.txtNoteNumber.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtNoteNumber.Name = "txtNoteNumber"
            Me.txtNoteNumber.Size = New System.Drawing.Size(73, 20)
            Me.txtNoteNumber.TabIndex = 4
            Me.txtNoteNumber.Visible = False
            '
            'lblHasta
            '
            Me.lblHasta.AutoSize = True
            Me.lblHasta.Location = New System.Drawing.Point(343, 59)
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
            Me.lblDesde.Location = New System.Drawing.Point(196, 59)
            Me.lblDesde.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblDesde.Name = "lblDesde"
            Me.lblDesde.Size = New System.Drawing.Size(41, 13)
            Me.lblDesde.TabIndex = 6
            Me.lblDesde.Text = "Desde:"
            Me.lblDesde.Visible = False
            '
            'btnConfirmar
            '
            Me.btnConfirmar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnConfirmar.Location = New System.Drawing.Point(346, 184)
            Me.btnConfirmar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.btnConfirmar.Name = "btnConfirmar"
            Me.btnConfirmar.Size = New System.Drawing.Size(67, 21)
            Me.btnConfirmar.TabIndex = 9
            Me.btnConfirmar.Text = "Aceptar"
            Me.btnConfirmar.UseVisualStyleBackColor = False
            '
            'btnCancela
            '
            Me.btnCancela.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCancela.Location = New System.Drawing.Point(426, 184)
            Me.btnCancela.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.btnCancela.Name = "btnCancela"
            Me.btnCancela.Size = New System.Drawing.Size(67, 21)
            Me.btnCancela.TabIndex = 8
            Me.btnCancela.Text = "Cancelar"
            Me.btnCancela.UseVisualStyleBackColor = False
            '
            'frmSearchInvoice
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(502, 214)
            Me.Controls.Add(Me.btnCancela)
            Me.Controls.Add(Me.btnConfirmar)
            Me.Controls.Add(Me.grTypesSearch)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSearchInvoice"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Listar Facturas"
            Me.grTypesSearch.ResumeLayout(False)
            Me.grTypesSearch.PerformLayout()
            Me.ResumeLayout(False)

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
            Dim oinvoice As New Billing.clsInvoice

            oinvoice.UdlFileName = gstrBackOfficeUDLName
            oinvoice.TravelAgencyBranchId = gintTravelAgencyBranchID
            oinvoice.Number = ""

            Select Case grTypesSearch.Tag
                Case 1 ' Top 10
                    Me.dsInvoice = oinvoice.LIST(True)
                    Me.SearchOk = True
                    Me.Hide()

                Case 2 '' Range
                    If dpRangeFinally.Value < dpRangeInitial.Value Then
                        MessageBox.Show("Fecha final menor que fecha Inicial", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    Else
                        Dim datInDate As Date
                        Dim datFiDate As Date
                        datInDate = dpRangeInitial.Value.ToShortDateString
                        datFiDate = dpRangeFinally.Value.ToShortDateString
                        datFiDate = DateAdd(DateInterval.Day, 1, datFiDate)
                        Me.dsInvoice = oinvoice.LIST(datInDate, datFiDate)
                        Me.SearchOk = True
                        Me.Hide()
                    End If
                Case 3 '' number
                    oinvoice.Number = txtNoteNumber.Text
                    Me.dsInvoice = oinvoice.LIST(False)
                    If dsInvoice.Tables(0).Rows.Count = 0 Then
                        MessageBox.Show("Factura no Encontrada", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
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

                    Me.dsInvoice = oinvoice.ListByTicket(Trim(txtserie.Text), Trim(txtNumber.Text))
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

        Private Sub frmSearchNote_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

        Private Sub dpRangeInitial_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dpRangeInitial.ValueChanged

        End Sub

        Private Sub txtserie_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtserie.TextChanged
            If Len(txtserie.Text) = 6 Then txtNumber.Focus()
        End Sub
    End Class

End Namespace
