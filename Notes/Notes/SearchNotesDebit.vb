Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Notes
    Public Class frmSearchNoteDebit
        Inherits IntegraMenuUserC.IntegraForm
        Dim oNotes As New Billing.clsNote
        Dim dsNote As DataSet
        Dim dsDetaNote As DataSet
        Dim dsTaxesNote As DataSet
        Dim bosearch As Boolean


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
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.dpRangeInitial = New System.Windows.Forms.DateTimePicker()
            Me.dpRangeFinally = New System.Windows.Forms.DateTimePicker()
            Me.grTypesSearch = New System.Windows.Forms.GroupBox()
            Me.rdNumberNote = New System.Windows.Forms.RadioButton()
            Me.rdRangeNote = New System.Windows.Forms.RadioButton()
            Me.rdTenNotes = New System.Windows.Forms.RadioButton()
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.lblNoteNumber = New IntegraMenuUserC.uscLabel()
            Me.txtNoteNumber = New System.Windows.Forms.TextBox()
            Me.btnConfirmar = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblDesde = New IntegraMenuUserC.uscLabel()
            Me.btnCancela = New IntegraMenuUserC.uscIntegraBoton()
            Me.grTypesSearch.SuspendLayout()
            Me.SuspendLayout()
            '
            'dpRangeInitial
            '
            Me.dpRangeInitial.CustomFormat = "dd/MM/yyyy"
            Me.dpRangeInitial.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dpRangeInitial.Location = New System.Drawing.Point(151, 79)
            Me.dpRangeInitial.Name = "dpRangeInitial"
            Me.dpRangeInitial.Size = New System.Drawing.Size(106, 22)
            Me.dpRangeInitial.TabIndex = 0
            Me.dpRangeInitial.Visible = False
            '
            'dpRangeFinally
            '
            Me.dpRangeFinally.CustomFormat = "dd/MM/yyyy"
            Me.dpRangeFinally.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dpRangeFinally.Location = New System.Drawing.Point(339, 79)
            Me.dpRangeFinally.Name = "dpRangeFinally"
            Me.dpRangeFinally.Size = New System.Drawing.Size(105, 22)
            Me.dpRangeFinally.TabIndex = 1
            Me.dpRangeFinally.Visible = False
            '
            'grTypesSearch
            '
            Me.grTypesSearch.Controls.Add(Me.rdNumberNote)
            Me.grTypesSearch.Controls.Add(Me.rdRangeNote)
            Me.grTypesSearch.Controls.Add(Me.rdTenNotes)
            Me.grTypesSearch.Location = New System.Drawing.Point(4, -1)
            Me.grTypesSearch.Name = "grTypesSearch"
            Me.grTypesSearch.Size = New System.Drawing.Size(631, 59)
            Me.grTypesSearch.TabIndex = 2
            Me.grTypesSearch.TabStop = False
            '
            'rdNumberNote
            '
            Me.rdNumberNote.Location = New System.Drawing.Point(413, 18)
            Me.rdNumberNote.Name = "rdNumberNote"
            Me.rdNumberNote.Size = New System.Drawing.Size(212, 28)
            Me.rdNumberNote.TabIndex = 2
            Me.rdNumberNote.Text = "Numero de Nota"
            '
            'rdRangeNote
            '
            Me.rdRangeNote.Location = New System.Drawing.Point(182, 18)
            Me.rdRangeNote.Name = "rdRangeNote"
            Me.rdRangeNote.Size = New System.Drawing.Size(225, 28)
            Me.rdRangeNote.TabIndex = 1
            Me.rdRangeNote.Text = "Un rango de Fecha"
            '
            'rdTenNotes
            '
            Me.rdTenNotes.Checked = True
            Me.rdTenNotes.Location = New System.Drawing.Point(8, 18)
            Me.rdTenNotes.Name = "rdTenNotes"
            Me.rdTenNotes.Size = New System.Drawing.Size(168, 28)
            Me.rdTenNotes.TabIndex = 0
            Me.rdTenNotes.TabStop = True
            Me.rdTenNotes.Text = "Ultimas 10 Notas"
            '
            'lblHasta
            '
            Me.lblHasta.Location = New System.Drawing.Point(282, 79)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(57, 26)
            Me.lblHasta.TabIndex = 3
            Me.lblHasta.Text = "Hasta:"
            Me.lblHasta.Visible = False
            '
            'lblNoteNumber
            '
            Me.lblNoteNumber.Location = New System.Drawing.Point(78, 79)
            Me.lblNoteNumber.Name = "lblNoteNumber"
            Me.lblNoteNumber.Size = New System.Drawing.Size(96, 26)
            Me.lblNoteNumber.TabIndex = 3
            Me.lblNoteNumber.Text = "Nota número :"
            Me.lblNoteNumber.Visible = False
            '
            'txtNoteNumber
            '
            Me.txtNoteNumber.Location = New System.Drawing.Point(180, 79)
            Me.txtNoteNumber.Name = "txtNoteNumber"
            Me.txtNoteNumber.Size = New System.Drawing.Size(96, 22)
            Me.txtNoteNumber.TabIndex = 4
            Me.txtNoteNumber.Visible = False
            '
            'btnConfirmar
            '
            Me.btnConfirmar.Location = New System.Drawing.Point(478, 88)
            Me.btnConfirmar.Name = "btnConfirmar"
            Me.btnConfirmar.Size = New System.Drawing.Size(76, 27)
            Me.btnConfirmar.TabIndex = 5
            Me.btnConfirmar.Text = "Aceptar"
            '
            'lblDesde
            '
            Me.lblDesde.Location = New System.Drawing.Point(84, 76)
            Me.lblDesde.Name = "lblDesde"
            Me.lblDesde.Size = New System.Drawing.Size(70, 26)
            Me.lblDesde.TabIndex = 6
            Me.lblDesde.Text = "Desde:"
            Me.lblDesde.Visible = False
            '
            'btnCancela
            '
            Me.btnCancela.Location = New System.Drawing.Point(560, 88)
            Me.btnCancela.Name = "btnCancela"
            Me.btnCancela.Size = New System.Drawing.Size(77, 27)
            Me.btnCancela.TabIndex = 7
            Me.btnCancela.Text = "Cancelar"
            '
            'frmSearchNoteDebit
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(647, 123)
            Me.Controls.Add(Me.btnCancela)
            Me.Controls.Add(Me.lblDesde)
            Me.Controls.Add(Me.btnConfirmar)
            Me.Controls.Add(Me.txtNoteNumber)
            Me.Controls.Add(Me.lblHasta)
            Me.Controls.Add(Me.grTypesSearch)
            Me.Controls.Add(Me.dpRangeFinally)
            Me.Controls.Add(Me.dpRangeInitial)
            Me.Controls.Add(Me.lblNoteNumber)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSearchNoteDebit"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Listar Notas"
            Me.grTypesSearch.ResumeLayout(False)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private Sub rdTenNotes_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdTenNotes.CheckedChanged
            grTypesSearch.Tag = 1
            lblDesde.Visible = False
            lblHasta.Visible = False
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            lblNoteNumber.Visible = False
            txtNoteNumber.Visible = False

        End Sub

        Private Sub rdRangeNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdRangeNote.CheckedChanged
            grTypesSearch.Tag = 2
            lblDesde.Visible = True
            lblHasta.Visible = True
            dpRangeInitial.Visible = True
            dpRangeFinally.Visible = True
            lblNoteNumber.Visible = False
            txtNoteNumber.Visible = False
            dpRangeInitial.Focus()
        End Sub

        Private Sub rdNumberNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdNumberNote.CheckedChanged
            grTypesSearch.Tag = 3
            lblNoteNumber.Visible = True
            txtNoteNumber.Visible = True
            lblDesde.Visible = False
            lblHasta.Visible = False
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            txtNoteNumber.Focus()
        End Sub

        Private Sub btnConfirmar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirmar.Click
            oNotes = New Billing.clsNote
            oNotes.UdlFileName = gstrBackOfficeUDLName
            oNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            oNotes.NoteType = Billing.clsNote.enNoteType.Debit
            Dim dateIn As Date
            Dim dateFi As Date

            dateIn = dpRangeInitial.Value
            dateFi = dpRangeFinally.Value.ToShortDateString

            dateIn = dateIn.ToShortDateString
            dateFi = DateAdd(DateInterval.Day, 1, dateFi)

            Select Case grTypesSearch.Tag
                Case 1 ' Top 10
                    Me.dsNote = oNotes.ListDeb(True)
                    Me.SearchOk = True
                    Me.Hide()
                Case 2 '' Range
                    If dpRangeFinally.Value < dpRangeInitial.Value Then
                        MessageBox.Show("Fecha final menor que fecha Inicial", "Notas Débito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    End If

                    'Me.dsNote = oNotes.List(dpRangeInitial.Value, dpRangeFinally.Value)
                    Me.dsNote = oNotes.ListDeb(dateIn, dateFi)
                    If dsNote.Tables(0).Rows.Count = 0 Then
                        MessageBox.Show("No hay información entre ese rango de fecha", "Notas Débito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    Else
                        Me.SearchOk = True
                        Me.Hide()
                    End If

                Case 3 '' number
                    oNotes.NumberNote = txtNoteNumber.Text
                    'oNotes.List(False)
                    Me.dsNote = oNotes.ListDeb(False)
                    If dsNote.Tables(0).Rows.Count = 0 Then
                        MessageBox.Show("No existe numero de Nota", "Notas Débito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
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

        Private Sub frmSearchNoteDebit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbSaveToolBarState(Me.Name)

        End Sub

        Private Sub frmSearchNoteDebit_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmSearchNoteDebit_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub
    End Class
End Namespace



