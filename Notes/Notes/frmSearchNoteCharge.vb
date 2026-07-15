Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Notes
    Public Class frmSearchNoteChargue
        Inherits IntegraMenuUserC.IntegraForm
        Dim oNotes As New Billing.clsNoteSales
        Dim dsNote As DataSet
        Dim dsDetaNote As DataSet
        Dim dsTaxesNote As DataSet
        Dim bosearch As Boolean
        Dim DateIn As DateTime
        Dim dateFi As DateTime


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
            Me.dpRangeInitial.Location = New System.Drawing.Point(52, 50)
            Me.dpRangeInitial.Margin = New System.Windows.Forms.Padding(2)
            Me.dpRangeInitial.Name = "dpRangeInitial"
            Me.dpRangeInitial.Size = New System.Drawing.Size(80, 20)
            Me.dpRangeInitial.TabIndex = 0
            Me.dpRangeInitial.Visible = False
            '
            'dpRangeFinally
            '
            Me.dpRangeFinally.CustomFormat = "dd/MM/yyyy"
            Me.dpRangeFinally.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dpRangeFinally.Location = New System.Drawing.Point(237, 53)
            Me.dpRangeFinally.Margin = New System.Windows.Forms.Padding(2)
            Me.dpRangeFinally.Name = "dpRangeFinally"
            Me.dpRangeFinally.Size = New System.Drawing.Size(80, 20)
            Me.dpRangeFinally.TabIndex = 1
            Me.dpRangeFinally.Visible = False
            '
            'grTypesSearch
            '
            Me.grTypesSearch.Controls.Add(Me.rdNumberNote)
            Me.grTypesSearch.Controls.Add(Me.rdRangeNote)
            Me.grTypesSearch.Controls.Add(Me.rdTenNotes)
            Me.grTypesSearch.Location = New System.Drawing.Point(2, 2)
            Me.grTypesSearch.Margin = New System.Windows.Forms.Padding(2)
            Me.grTypesSearch.Name = "grTypesSearch"
            Me.grTypesSearch.Padding = New System.Windows.Forms.Padding(2)
            Me.grTypesSearch.Size = New System.Drawing.Size(546, 46)
            Me.grTypesSearch.TabIndex = 2
            Me.grTypesSearch.TabStop = False
            '
            'rdNumberNote
            '
            Me.rdNumberNote.Location = New System.Drawing.Point(377, 15)
            Me.rdNumberNote.Margin = New System.Windows.Forms.Padding(2)
            Me.rdNumberNote.Name = "rdNumberNote"
            Me.rdNumberNote.Size = New System.Drawing.Size(163, 23)
            Me.rdNumberNote.TabIndex = 2
            Me.rdNumberNote.Text = "Numero de Nota"
            '
            'rdRangeNote
            '
            Me.rdRangeNote.Location = New System.Drawing.Point(152, 15)
            Me.rdRangeNote.Margin = New System.Windows.Forms.Padding(2)
            Me.rdRangeNote.Name = "rdRangeNote"
            Me.rdRangeNote.Size = New System.Drawing.Size(190, 23)
            Me.rdRangeNote.TabIndex = 1
            Me.rdRangeNote.Text = "Un rango de Fecha"
            '
            'rdTenNotes
            '
            Me.rdTenNotes.Checked = True
            Me.rdTenNotes.Location = New System.Drawing.Point(14, 15)
            Me.rdTenNotes.Margin = New System.Windows.Forms.Padding(2)
            Me.rdTenNotes.Name = "rdTenNotes"
            Me.rdTenNotes.Size = New System.Drawing.Size(116, 23)
            Me.rdTenNotes.TabIndex = 0
            Me.rdTenNotes.TabStop = True
            Me.rdTenNotes.Text = "Ultimas 10 Notas"
            '
            'lblHasta
            '
            Me.lblHasta.Location = New System.Drawing.Point(201, 53)
            Me.lblHasta.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(36, 21)
            Me.lblHasta.TabIndex = 3
            Me.lblHasta.Text = "Hasta:"
            Me.lblHasta.Visible = False
            '
            'lblNoteNumber
            '
            Me.lblNoteNumber.Location = New System.Drawing.Point(10, 53)
            Me.lblNoteNumber.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblNoteNumber.Name = "lblNoteNumber"
            Me.lblNoteNumber.Size = New System.Drawing.Size(72, 21)
            Me.lblNoteNumber.TabIndex = 3
            Me.lblNoteNumber.Text = "Nota número :"
            Me.lblNoteNumber.Visible = False
            '
            'txtNoteNumber
            '
            Me.txtNoteNumber.Location = New System.Drawing.Point(88, 52)
            Me.txtNoteNumber.Margin = New System.Windows.Forms.Padding(2)
            Me.txtNoteNumber.Name = "txtNoteNumber"
            Me.txtNoteNumber.Size = New System.Drawing.Size(73, 20)
            Me.txtNoteNumber.TabIndex = 4
            Me.txtNoteNumber.Visible = False
            '
            'btnConfirmar
            '
            Me.btnConfirmar.Location = New System.Drawing.Point(394, 74)
            Me.btnConfirmar.Margin = New System.Windows.Forms.Padding(2)
            Me.btnConfirmar.Name = "btnConfirmar"
            Me.btnConfirmar.Size = New System.Drawing.Size(78, 21)
            Me.btnConfirmar.TabIndex = 5
            Me.btnConfirmar.Text = "Aceptar"
            '
            'lblDesde
            '
            Me.lblDesde.Location = New System.Drawing.Point(10, 53)
            Me.lblDesde.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblDesde.Name = "lblDesde"
            Me.lblDesde.Size = New System.Drawing.Size(36, 21)
            Me.lblDesde.TabIndex = 6
            Me.lblDesde.Text = "Desde:"
            Me.lblDesde.Visible = False
            '
            'btnCancela
            '
            Me.btnCancela.Location = New System.Drawing.Point(476, 74)
            Me.btnCancela.Margin = New System.Windows.Forms.Padding(2)
            Me.btnCancela.Name = "btnCancela"
            Me.btnCancela.Size = New System.Drawing.Size(73, 21)
            Me.btnCancela.TabIndex = 7
            Me.btnCancela.Text = "Cancelar"
            '
            'frmSearchNoteChargue
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(560, 106)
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
            Me.Margin = New System.Windows.Forms.Padding(2)
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSearchNoteChargue"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Listar Notas Abono ó Cargo"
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

        Private Sub btnConfirmar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirmar.Click

            oNotes = New Billing.clsNoteSales
            oNotes.UdlFileName = gstrBackOfficeUDLName
            oNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            Select Case grTypesSearch.Tag
                Case 1 ' Top 10
                    Me.dsNote = oNotes.List(True)
                    Me.SearchOk = True
                    Me.Hide()
                Case 2 '' Range
                    Dim DateIni As New Date(dpRangeInitial.Value.Year, dpRangeInitial.Value.Month, dpRangeInitial.Value.Day)
                    Dim DateFin As New Date(dpRangeFinally.Value.Year, dpRangeFinally.Value.Month, dpRangeFinally.Value.Day)
                    If dpRangeFinally.Value < dpRangeInitial.Value Then
                        MessageBox.Show("Fecha final menor que fecha Inicial", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    End If

                    Me.dsNote = oNotes.List(DateIni, DateFin)
                    If dsNote.Tables(0).Rows.Count = 0 Then
                        MessageBox.Show("No hay información entre ese rango de fecha", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    Else
                        Me.SearchOk = True
                        Me.Hide()
                    End If

                Case 3 '' number
                    oNotes.NumberNote = txtNoteNumber.Text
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
            gTlbSaveToolBarState(Me.Name)

        End Sub

        Private Sub frmSearchNote_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmSearchNote_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)

        End Sub
    End Class

End Namespace
