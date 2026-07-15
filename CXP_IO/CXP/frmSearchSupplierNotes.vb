Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace CXP_IO
    Public Class frmSearchSupplierNotes
        Inherits IntegraMenuUserC.IntegraForm
        Dim oNotes As New CXP.clsCXP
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
            Me.dpRangeInitial.Location = New System.Drawing.Point(67, 77)
            Me.dpRangeInitial.Name = "dpRangeInitial"
            Me.dpRangeInitial.Size = New System.Drawing.Size(106, 22)
            Me.dpRangeInitial.TabIndex = 0
            Me.dpRangeInitial.Visible = False
            '
            'dpRangeFinally
            '
            Me.dpRangeFinally.CustomFormat = "dd/MM/yyyy"
            Me.dpRangeFinally.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dpRangeFinally.Location = New System.Drawing.Point(257, 77)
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
            Me.grTypesSearch.Location = New System.Drawing.Point(2, 12)
            Me.grTypesSearch.Name = "grTypesSearch"
            Me.grTypesSearch.Size = New System.Drawing.Size(838, 46)
            Me.grTypesSearch.TabIndex = 2
            Me.grTypesSearch.TabStop = False
            '
            'rdNumberNote
            '
            Me.rdNumberNote.Location = New System.Drawing.Point(630, 9)
            Me.rdNumberNote.Name = "rdNumberNote"
            Me.rdNumberNote.Size = New System.Drawing.Size(202, 28)
            Me.rdNumberNote.TabIndex = 2
            Me.rdNumberNote.Text = "Numero de Nota"
            '
            'rdRangeNote
            '
            Me.rdRangeNote.Location = New System.Drawing.Point(306, 9)
            Me.rdRangeNote.Name = "rdRangeNote"
            Me.rdRangeNote.Size = New System.Drawing.Size(254, 28)
            Me.rdRangeNote.TabIndex = 1
            Me.rdRangeNote.Text = "Un rango de Fecha"
            '
            'rdTenNotes
            '
            Me.rdTenNotes.Location = New System.Drawing.Point(19, 9)
            Me.rdTenNotes.Name = "rdTenNotes"
            Me.rdTenNotes.Size = New System.Drawing.Size(212, 28)
            Me.rdTenNotes.TabIndex = 0
            Me.rdTenNotes.Text = "Ultimas 10 Notas"
            '
            'lblHasta
            '
            Me.lblHasta.Location = New System.Drawing.Point(209, 77)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(48, 26)
            Me.lblHasta.TabIndex = 3
            Me.lblHasta.Text = "Hasta:"
            Me.lblHasta.Visible = False
            '
            'lblNoteNumber
            '
            Me.lblNoteNumber.Location = New System.Drawing.Point(19, 77)
            Me.lblNoteNumber.Name = "lblNoteNumber"
            Me.lblNoteNumber.Size = New System.Drawing.Size(96, 26)
            Me.lblNoteNumber.TabIndex = 3
            Me.lblNoteNumber.Text = "Nota número :"
            Me.lblNoteNumber.Visible = False
            '
            'txtNoteNumber
            '
            Me.txtNoteNumber.Location = New System.Drawing.Point(106, 77)
            Me.txtNoteNumber.Name = "txtNoteNumber"
            Me.txtNoteNumber.Size = New System.Drawing.Size(96, 22)
            Me.txtNoteNumber.TabIndex = 4
            Me.txtNoteNumber.Visible = False
            '
            'btnConfirmar
            '
            Me.btnConfirmar.Location = New System.Drawing.Point(679, 114)
            Me.btnConfirmar.Name = "btnConfirmar"
            Me.btnConfirmar.Size = New System.Drawing.Size(77, 27)
            Me.btnConfirmar.TabIndex = 5
            Me.btnConfirmar.Text = "Aceptar"
            '
            'lblDesde
            '
            Me.lblDesde.Location = New System.Drawing.Point(19, 77)
            Me.lblDesde.Name = "lblDesde"
            Me.lblDesde.Size = New System.Drawing.Size(48, 18)
            Me.lblDesde.TabIndex = 6
            Me.lblDesde.Text = "Desde:"
            Me.lblDesde.Visible = False
            '
            'btnCancela
            '
            Me.btnCancela.Location = New System.Drawing.Point(763, 114)
            Me.btnCancela.Name = "btnCancela"
            Me.btnCancela.Size = New System.Drawing.Size(77, 27)
            Me.btnCancela.TabIndex = 7
            Me.btnCancela.Text = "Cancelar"
            '
            'frmSearchSupplierNotes
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(866, 163)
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
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSearchSupplierNotes"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Listar Notas de Proveedores"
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
        End Sub

        Private Sub rdRangeNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdRangeNote.CheckedChanged
            grTypesSearch.Tag = 2
            lblDesde.Visible = True
            lblHasta.Visible = True
            lblNoteNumber.Visible = False
            txtNoteNumber.Visible = False
            dpRangeInitial.Visible = True
            dpRangeFinally.Visible = True
            dpRangeInitial.Focus()
        End Sub

        Private Sub rdNumberNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdNumberNote.CheckedChanged
            grTypesSearch.Tag = 3
            lblNoteNumber.Visible = True
            txtNoteNumber.Visible = True
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            lblDesde.Visible = False
            lblHasta.Visible = False
            txtNoteNumber.Focus()
        End Sub

        Private Sub rdbtTicket_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            grTypesSearch.Tag = 4
            lblNoteNumber.Visible = False
            txtNoteNumber.Visible = False
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            lblDesde.Visible = False
            lblHasta.Visible = False
        End Sub

        Private Sub btnConfirmar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirmar.Click
            oNotes = New CXP.clsCXP
            oNotes.UdlFileName = gstrBackOfficeUDLName
            oNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            oNotes.NoteType = 3
            Dim dateIn As DateTime
            Dim dateFi As DateTime
            Dim debitcredit As Integer
            Select Case grTypesSearch.Tag
                Case 1 ' Top 10
                    Me.dsNote = oNotes.List(True)
                    Me.SearchOk = True
                    Me.Hide()
                Case 2 '' Range
                    'dateIn = dpRangeInitial.Value
                    'dateFi = dpRangeFinally.Value

                    Dim yyi As Int32 = dpRangeInitial.Value.Year
                    Dim mmi As Int32 = dpRangeInitial.Value.Month
                    Dim ddi As Int32 = dpRangeInitial.Value.Day
                    Dim yyf As Int32 = dpRangeFinally.Value.Year
                    Dim mmf As Int32 = dpRangeFinally.Value.Month
                    Dim ddf As Int32 = dpRangeFinally.Value.Day

                    dateIn = New DateTime(yyi, mmi, ddi, 1, 1, 1)
                    dateFi = New DateTime(yyf, mmf, ddf, 23, 59, 59)

                    oNotes.NoteDate = dateIn
                    oNotes.DateFinal = dateFi

                    If dateFi < dateIn Then
                        MessageBox.Show("Fecha final menor que fecha Inicial", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    End If
                    Me.dsNote = oNotes.List(dateIn, dateFi)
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
    End Class
End Namespace

