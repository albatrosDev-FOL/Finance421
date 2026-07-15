Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace CXP_IO
    Public Class frmSearchSupplierInvoice
        Inherits IntegraMenuUserC.IntegraForm
        Dim oNotes As New Billing.clsNote
        Dim mdsInvoice As DataSet
        Dim bosearch As Boolean
        Dim mintSupplierID As Integer

        Public Property SupplierID() As Integer
            Get
                Return mintSupplierID
            End Get
            Set(ByVal Value As Integer)
                mintSupplierID = Value
            End Set
        End Property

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
        Friend WithEvents lblHasta As System.Windows.Forms.Label
        Friend WithEvents txtNoteNumber As System.Windows.Forms.TextBox
        Friend WithEvents btnConfirmar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblDesde As System.Windows.Forms.Label
        Friend WithEvents grTypesSearch As System.Windows.Forms.GroupBox
        Friend WithEvents btnCancela As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents optSupplier As System.Windows.Forms.RadioButton
        Friend WithEvents txtSupplierCode As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.dpRangeInitial = New System.Windows.Forms.DateTimePicker()
            Me.dpRangeFinally = New System.Windows.Forms.DateTimePicker()
            Me.grTypesSearch = New System.Windows.Forms.GroupBox()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.optSupplier = New System.Windows.Forms.RadioButton()
            Me.txtSupplierCode = New System.Windows.Forms.TextBox()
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
            Me.dpRangeInitial.Location = New System.Drawing.Point(251, 51)
            Me.dpRangeInitial.Name = "dpRangeInitial"
            Me.dpRangeInitial.Size = New System.Drawing.Size(127, 22)
            Me.dpRangeInitial.TabIndex = 0
            Me.dpRangeInitial.Visible = False
            '
            'dpRangeFinally
            '
            Me.dpRangeFinally.CustomFormat = "dd/MM/yyyy"
            Me.dpRangeFinally.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dpRangeFinally.Location = New System.Drawing.Point(441, 51)
            Me.dpRangeFinally.Name = "dpRangeFinally"
            Me.dpRangeFinally.Size = New System.Drawing.Size(126, 22)
            Me.dpRangeFinally.TabIndex = 1
            Me.dpRangeFinally.Visible = False
            '
            'grTypesSearch
            '
            Me.grTypesSearch.Controls.Add(Me.cmdSearch)
            Me.grTypesSearch.Controls.Add(Me.optSupplier)
            Me.grTypesSearch.Controls.Add(Me.txtSupplierCode)
            Me.grTypesSearch.Controls.Add(Me.rdNumberNote)
            Me.grTypesSearch.Controls.Add(Me.rdRangeNote)
            Me.grTypesSearch.Controls.Add(Me.rdTenNotes)
            Me.grTypesSearch.Controls.Add(Me.txtNoteNumber)
            Me.grTypesSearch.Controls.Add(Me.lblHasta)
            Me.grTypesSearch.Controls.Add(Me.lblDesde)
            Me.grTypesSearch.Controls.Add(Me.dpRangeInitial)
            Me.grTypesSearch.Controls.Add(Me.dpRangeFinally)
            Me.grTypesSearch.Location = New System.Drawing.Point(2, -1)
            Me.grTypesSearch.Name = "grTypesSearch"
            Me.grTypesSearch.Size = New System.Drawing.Size(595, 154)
            Me.grTypesSearch.TabIndex = 2
            Me.grTypesSearch.TabStop = False
            Me.grTypesSearch.Tag = "1"
            '
            'cmdSearch
            '
            Me.cmdSearch.Location = New System.Drawing.Point(274, 111)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(28, 26)
            Me.cmdSearch.TabIndex = 8
            Me.cmdSearch.Text = "..."
            '
            'optSupplier
            '
            Me.optSupplier.Location = New System.Drawing.Point(19, 114)
            Me.optSupplier.Name = "optSupplier"
            Me.optSupplier.Size = New System.Drawing.Size(96, 18)
            Me.optSupplier.TabIndex = 5
            Me.optSupplier.Text = "Proveedor"
            '
            'txtSupplierCode
            '
            Me.txtSupplierCode.Location = New System.Drawing.Point(170, 113)
            Me.txtSupplierCode.MaxLength = 20
            Me.txtSupplierCode.Name = "txtSupplierCode"
            Me.txtSupplierCode.Size = New System.Drawing.Size(96, 22)
            Me.txtSupplierCode.TabIndex = 7
            Me.txtSupplierCode.Visible = False
            '
            'rdNumberNote
            '
            Me.rdNumberNote.Location = New System.Drawing.Point(19, 79)
            Me.rdNumberNote.Name = "rdNumberNote"
            Me.rdNumberNote.Size = New System.Drawing.Size(144, 28)
            Me.rdNumberNote.TabIndex = 2
            Me.rdNumberNote.Text = "Numero de Factura"
            '
            'rdRangeNote
            '
            Me.rdRangeNote.Location = New System.Drawing.Point(19, 47)
            Me.rdRangeNote.Name = "rdRangeNote"
            Me.rdRangeNote.Size = New System.Drawing.Size(154, 27)
            Me.rdRangeNote.TabIndex = 1
            Me.rdRangeNote.Text = "Un rango de Fecha"
            '
            'rdTenNotes
            '
            Me.rdTenNotes.Checked = True
            Me.rdTenNotes.Location = New System.Drawing.Point(19, 18)
            Me.rdTenNotes.Name = "rdTenNotes"
            Me.rdTenNotes.Size = New System.Drawing.Size(154, 28)
            Me.rdTenNotes.TabIndex = 0
            Me.rdTenNotes.TabStop = True
            Me.rdTenNotes.Text = "Ultimas 10 Facturas"
            '
            'txtNoteNumber
            '
            Me.txtNoteNumber.Location = New System.Drawing.Point(170, 83)
            Me.txtNoteNumber.Name = "txtNoteNumber"
            Me.txtNoteNumber.Size = New System.Drawing.Size(96, 22)
            Me.txtNoteNumber.TabIndex = 4
            Me.txtNoteNumber.Visible = False
            '
            'lblHasta
            '
            Me.lblHasta.Location = New System.Drawing.Point(386, 53)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(48, 20)
            Me.lblHasta.TabIndex = 3
            Me.lblHasta.Text = "Hasta:"
            Me.lblHasta.Visible = False
            '
            'lblDesde
            '
            Me.lblDesde.Location = New System.Drawing.Point(177, 52)
            Me.lblDesde.Name = "lblDesde"
            Me.lblDesde.Size = New System.Drawing.Size(67, 28)
            Me.lblDesde.TabIndex = 6
            Me.lblDesde.Text = "Desde:"
            Me.lblDesde.Visible = False
            '
            'btnConfirmar
            '
            Me.btnConfirmar.Location = New System.Drawing.Point(378, 165)
            Me.btnConfirmar.Name = "btnConfirmar"
            Me.btnConfirmar.Size = New System.Drawing.Size(77, 27)
            Me.btnConfirmar.TabIndex = 9
            Me.btnConfirmar.Text = "Confirmar"
            '
            'btnCancela
            '
            Me.btnCancela.Location = New System.Drawing.Point(462, 165)
            Me.btnCancela.Name = "btnCancela"
            Me.btnCancela.Size = New System.Drawing.Size(86, 27)
            Me.btnCancela.TabIndex = 8
            Me.btnCancela.Text = "Cancelar"
            '
            'frmSearchSupplierInvoice
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(608, 205)
            Me.Controls.Add(Me.btnCancela)
            Me.Controls.Add(Me.btnConfirmar)
            Me.Controls.Add(Me.grTypesSearch)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSearchSupplierInvoice"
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
            txtSupplierCode.Visible = False
        End Sub

        Private Sub rdRangeNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdRangeNote.CheckedChanged
            grTypesSearch.Tag = 2
            lblDesde.Visible = True
            lblHasta.Visible = True
            dpRangeInitial.Visible = True
            dpRangeFinally.Visible = True
            txtNoteNumber.Visible = False
            txtSupplierCode.Visible = False

            dpRangeInitial.Focus()
        End Sub

        Private Sub rdNumberNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdNumberNote.CheckedChanged
            grTypesSearch.Tag = 3
            lblDesde.Visible = False
            lblHasta.Visible = False
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            txtNoteNumber.Visible = True
            txtSupplierCode.Visible = False

            txtNoteNumber.Focus()
        End Sub

        Private Sub btnConfirmar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirmar.Click
            Dim oinvoice As New CXP.clsCXP

            oinvoice.UdlFileName = gstrBackOfficeUDLName
            oinvoice.TravelAgencyBranchID = gintTravelAgencyBranchID
            oinvoice.InvoiceNumber = ""

            Select Case grTypesSearch.Tag
                Case 1 ' Top 10
                    Me.dsInvoice = oinvoice.LISTSUPPLIERINVOICE(True)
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
                        Me.dsInvoice = oinvoice.LISTSUPPLIERINVOICE(datInDate, datFiDate)
                        Me.SearchOk = True
                        Me.Hide()
                    End If
                Case 3 '' number
                    oinvoice.InvoiceNumber = txtNoteNumber.Text
                    Me.dsInvoice = oinvoice.LISTSUPPLIERINVOICE(False)
                    If dsInvoice.Tables(0).Rows.Count = 0 Then
                        MessageBox.Show("Factura no Encontrada", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    Else
                        Me.SearchOk = True
                        Me.Hide()
                    End If
                Case 4 'Supplier Code
                    If mintSupplierID = 0 Then
                        MessageBox.Show("Debe escoger un Proveedor", "Busqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    Me.dsInvoice = oinvoice.ListBySupplier(mintSupplierID)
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

        Private Sub dpRangeInitial_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dpRangeInitial.ValueChanged

        End Sub

        Private Sub optSupplier_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles optSupplier.CheckedChanged
            grTypesSearch.Tag = 4
            lblDesde.Visible = False
            lblHasta.Visible = False
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            txtNoteNumber.Visible = False
            txtSupplierCode.Visible = True

            txtSupplierCode.Focus()
        End Sub

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            Dim objfrmSearchCustomer As New frmCustomerSearch
            objfrmSearchCustomer.SearchName = "Proveedores"
            objfrmSearchCustomer.ThirdPartyTypeID = 2
            objfrmSearchCustomer.LastName = False
            objfrmSearchCustomer.ShowDialog()

            If objfrmSearchCustomer.OK = True Then
                Me.mintSupplierID = objfrmSearchCustomer.Supplier.ID
                Me.txtSupplierCode.Text = objfrmSearchCustomer.Supplier.AmadeusIataCode

                objfrmSearchCustomer = Nothing
            End If
        End Sub
    End Class
End Namespace

