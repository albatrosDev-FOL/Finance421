Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmSearchOutComes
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents btnSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents rdNumber As System.Windows.Forms.RadioButton
        Friend WithEvents rdRange As System.Windows.Forms.RadioButton
        Friend WithEvents rdTen As System.Windows.Forms.RadioButton
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblHasta As System.Windows.Forms.Label
        Friend WithEvents lblFrom As System.Windows.Forms.Label
        Friend WithEvents txtN As System.Windows.Forms.TextBox
        Friend WithEvents rdCheckNumber As System.Windows.Forms.RadioButton
        Friend WithEvents txtCheckNumber As System.Windows.Forms.TextBox
        Friend WithEvents rdBeneficiario As System.Windows.Forms.RadioButton
        Friend WithEvents txtBeneficiario As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtBeneficiario = New System.Windows.Forms.TextBox()
            Me.rdBeneficiario = New System.Windows.Forms.RadioButton()
            Me.txtCheckNumber = New System.Windows.Forms.TextBox()
            Me.rdCheckNumber = New System.Windows.Forms.RadioButton()
            Me.rdNumber = New System.Windows.Forms.RadioButton()
            Me.rdRange = New System.Windows.Forms.RadioButton()
            Me.rdTen = New System.Windows.Forms.RadioButton()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.lblFrom = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.txtN = New System.Windows.Forms.TextBox()
            Me.btnSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtBeneficiario)
            Me.GroupBox1.Controls.Add(Me.rdBeneficiario)
            Me.GroupBox1.Controls.Add(Me.txtCheckNumber)
            Me.GroupBox1.Controls.Add(Me.rdCheckNumber)
            Me.GroupBox1.Controls.Add(Me.rdNumber)
            Me.GroupBox1.Controls.Add(Me.rdRange)
            Me.GroupBox1.Controls.Add(Me.rdTen)
            Me.GroupBox1.Controls.Add(Me.dtpInitialDate)
            Me.GroupBox1.Controls.Add(Me.lblFrom)
            Me.GroupBox1.Controls.Add(Me.dtpFinalDate)
            Me.GroupBox1.Controls.Add(Me.lblHasta)
            Me.GroupBox1.Controls.Add(Me.txtN)
            Me.GroupBox1.Location = New System.Drawing.Point(2, -1)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(524, 171)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'txtBeneficiario
            '
            Me.txtBeneficiario.Location = New System.Drawing.Point(234, 134)
            Me.txtBeneficiario.Name = "txtBeneficiario"
            Me.txtBeneficiario.Size = New System.Drawing.Size(279, 22)
            Me.txtBeneficiario.TabIndex = 11
            '
            'rdBeneficiario
            '
            Me.rdBeneficiario.Location = New System.Drawing.Point(19, 133)
            Me.rdBeneficiario.Name = "rdBeneficiario"
            Me.rdBeneficiario.Size = New System.Drawing.Size(209, 27)
            Me.rdBeneficiario.TabIndex = 10
            Me.rdBeneficiario.Text = "Beneficiario"
            '
            'txtCheckNumber
            '
            Me.txtCheckNumber.Location = New System.Drawing.Point(234, 104)
            Me.txtCheckNumber.Name = "txtCheckNumber"
            Me.txtCheckNumber.Size = New System.Drawing.Size(116, 22)
            Me.txtCheckNumber.TabIndex = 9
            '
            'rdCheckNumber
            '
            Me.rdCheckNumber.Location = New System.Drawing.Point(19, 103)
            Me.rdCheckNumber.Name = "rdCheckNumber"
            Me.rdCheckNumber.Size = New System.Drawing.Size(209, 27)
            Me.rdCheckNumber.TabIndex = 8
            Me.rdCheckNumber.Text = "Numero de Cheque "
            '
            'rdNumber
            '
            Me.rdNumber.Location = New System.Drawing.Point(19, 73)
            Me.rdNumber.Name = "rdNumber"
            Me.rdNumber.Size = New System.Drawing.Size(209, 27)
            Me.rdNumber.TabIndex = 5
            Me.rdNumber.Text = "Numero del Recibo"
            '
            'rdRange
            '
            Me.rdRange.Location = New System.Drawing.Point(19, 46)
            Me.rdRange.Name = "rdRange"
            Me.rdRange.Size = New System.Drawing.Size(209, 28)
            Me.rdRange.TabIndex = 4
            Me.rdRange.Text = "Un rango de Fecha"
            '
            'rdTen
            '
            Me.rdTen.Location = New System.Drawing.Point(19, 14)
            Me.rdTen.Name = "rdTen"
            Me.rdTen.Size = New System.Drawing.Size(206, 28)
            Me.rdTen.TabIndex = 3
            Me.rdTen.Text = "Ultimos 10"
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(234, 44)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(119, 22)
            Me.dtpInitialDate.TabIndex = 3
            '
            'lblFrom
            '
            Me.lblFrom.AutoSize = True
            Me.lblFrom.Location = New System.Drawing.Point(231, 25)
            Me.lblFrom.Name = "lblFrom"
            Me.lblFrom.Size = New System.Drawing.Size(53, 17)
            Me.lblFrom.TabIndex = 6
            Me.lblFrom.Text = "Desde:"
            Me.lblFrom.Visible = False
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(388, 44)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(119, 22)
            Me.dtpFinalDate.TabIndex = 4
            '
            'lblHasta
            '
            Me.lblHasta.AutoSize = True
            Me.lblHasta.Location = New System.Drawing.Point(384, 25)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(49, 17)
            Me.lblHasta.TabIndex = 5
            Me.lblHasta.Text = "Hasta:"
            Me.lblHasta.Visible = False
            '
            'txtN
            '
            Me.txtN.Location = New System.Drawing.Point(234, 74)
            Me.txtN.Name = "txtN"
            Me.txtN.Size = New System.Drawing.Size(116, 22)
            Me.txtN.TabIndex = 7
            '
            'btnSearch
            '
            Me.btnSearch.Location = New System.Drawing.Point(345, 176)
            Me.btnSearch.Name = "btnSearch"
            Me.btnSearch.Size = New System.Drawing.Size(90, 26)
            Me.btnSearch.TabIndex = 1
            Me.btnSearch.Text = "Aceptar"
            '
            'btnCancel
            '
            Me.btnCancel.Location = New System.Drawing.Point(442, 176)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(90, 26)
            Me.btnCancel.TabIndex = 2
            Me.btnCancel.Text = "Cancelar"
            '
            'frmSearchOutComes
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(538, 221)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.btnSearch)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmSearchOutComes"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Búsqueda de Depositos"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mintReportOp As Integer = 0
        Private mintAccountingDocumentID As Integer = 0
        Private mdsDS As DataSet
        Private mdatInitialDate As Date = Date.Now
        Private mdatFinalDate As Date = Date.Now

        Private mblnSearchOK As Boolean = False

        Public Property AccountingDocumentID() As Integer
            Get
                Return mintAccountingDocumentID
            End Get
            Set(ByVal Value As Integer)
                mintAccountingDocumentID = Value
            End Set
        End Property

        Public Property SearchOk() As Boolean
            Get
                Return mblnSearchOK
            End Get
            Set(ByVal Value As Boolean)
                mblnSearchOK = Value
            End Set
        End Property
        Public Property IssuedRC() As DataSet
            Get
                Return mdsDS
            End Get
            Set(ByVal Value As DataSet)
                mdsDS = Value
            End Set
        End Property

        Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click

            Select Case mintReportOp
                Case 2 'NUMERO DEL RECIBO
                    If Len(txtN.Text) = 0 Or txtN.Text = 0 Then
                        MessageBox.Show("Debe digitar el numero de documento", "Busqueda", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    End If
                Case 4 'NUMERO DE CHEQUE
                    If Len(txtCheckNumber.Text) = 0 Then
                        MessageBox.Show("Debe digitar el numero de cheque", "Busqueda", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    End If
                Case 5 'BENEFICIARIO
                    If Len(txtBeneficiario.Text) = 0 Then
                        MessageBox.Show("Debe digitar el beneficiario", "Busqueda", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    End If
            End Select
            If Len(Me.txtN.Text) = 0 Then
                MsgBox("!¡Debe digitar un valor")
            Else
                Search()
                Me.Close()
            End If
        End Sub

        Private Sub Search()
            Dim objSearch As New Treasury.TreasuryWithdrawal
            Try
                objSearch.UdlFileName = gstrBackOfficeUDLName

                objSearch.ID = mintReportOp
                objSearch.TravelAgencyBranchID = gintTravelAgencyBranchID
                objSearch.AccountingDocumentID = AccountingDocumentID
                objSearch.DocumentNumber = Me.txtN.Text
                If Len(txtCheckNumber.Text) > 0 Then
                    objSearch.CheckNumber = CInt(txtCheckNumber.Text)
                End If

                objSearch.Beneficiary = txtBeneficiario.Text

                If Me.dtpFinalDate.Visible = True Then
                    Dim datdate As Date
                    datdate = New Date(Me.dtpInitialDate.Value.Year, Me.dtpInitialDate.Value.Month, Me.dtpInitialDate.Value.Day)
                    objSearch.InitialDate = datdate
                    datdate = New Date(Me.dtpFinalDate.Value.Year, Me.dtpFinalDate.Value.Month, Me.dtpFinalDate.Value.Day, 23, 59, 0)
                    objSearch.FinalDate = datdate
                    'Else
                    '  objSearch.InitialDate = DateAdd(DateInterval.Day, -1, Date.Now)
                    '  objSearch.FinalDate = DateAdd(DateInterval.Day, 1, Date.Now)
                End If

                If objSearch.Search.Tables.Count > 0 Then
                    mblnSearchOK = True
                    mdsDS = objSearch.Search()

                    If ValidateSearch(mdsDS) = False Then
                        mblnSearchOK = False
                        MsgBox("No se encontró ningún registro")
                        Exit Sub
                    End If
                Else
                    mblnSearchOK = False
                End If

            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Function ValidateSearch(ByVal dsDS As DataSet) As Boolean
            If IsNothing(dsDS) = False Then
                If mdsDS.Tables(0).Rows.Count = 0 Then
                    Return False
                End If
            End If
            Return True
        End Function


        Private Function SearchOption()
            ' 1  --Rango de Fechas 
            If Me.rdRange.Checked = True Then
                mintReportOp = 1

                Me.txtN.Visible = False
                Me.txtN.Text = 0
                Me.dtpFinalDate.Visible = True
                Me.dtpInitialDate.Visible = True
                Me.lblFrom.Visible = True
                Me.lblHasta.Visible = True
                Me.txtCheckNumber.Visible = False
                Me.txtBeneficiario.Visible = False
                dtpInitialDate.Value = DateAdd(DateInterval.Day, -2, Date.Now)
                dtpFinalDate.Value = DateAdd(DateInterval.Day, 2, Date.Now)

                Dim mdatInitialDate As New Date(dtpInitialDate.Value.Year, dtpInitialDate.Value.Month, dtpInitialDate.Value.Day)
                Dim mdatFinalDate As New Date(dtpFinalDate.Value.Year, dtpFinalDate.Value.Month, dtpFinalDate.Value.Day)

                If dtpFinalDate.Value < dtpInitialDate.Value Then
                    MessageBox.Show("Fecha final menor que fecha Inicial", "Recibos de Caja", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Exit Function
                    Me.SearchOk = False
                End If
            End If

            ' 2  --Número de Recibo  
            If Me.rdNumber.Checked = True Then
                mintReportOp = 2

                Me.txtN.Visible = True
                Me.txtN.Text = 0
                Me.dtpFinalDate.Visible = False
                Me.dtpInitialDate.Visible = False
                Me.lblFrom.Visible = False
                Me.lblHasta.Visible = False
                Me.txtCheckNumber.Visible = False
                Me.txtBeneficiario.Visible = False
            End If
            '3 --Top Ten
            If Me.rdTen.Checked = True Then
                mintReportOp = 3
                Me.txtN.Visible = False
                Me.txtN.Text = 0
                Me.dtpFinalDate.Visible = False
                Me.dtpInitialDate.Visible = False
                Me.lblFrom.Visible = False
                Me.lblHasta.Visible = False
                Me.txtCheckNumber.Visible = False
                Me.txtBeneficiario.Visible = False

            End If

            '4 --Numero de Cheque

            If Me.rdCheckNumber.Checked Then
                mintReportOp = 4
                Me.txtN.Visible = False
                Me.txtN.Text = 0
                Me.dtpFinalDate.Visible = False
                Me.dtpInitialDate.Visible = False
                Me.lblFrom.Visible = False
                Me.lblHasta.Visible = False
                Me.txtCheckNumber.Visible = True
                Me.txtBeneficiario.Visible = False
            End If

            '5 --Beneficiario

            If Me.rdBeneficiario.Checked Then
                mintReportOp = 5
                Me.txtN.Visible = False
                Me.txtN.Text = 0
                Me.dtpFinalDate.Visible = False
                Me.dtpInitialDate.Visible = False
                Me.lblFrom.Visible = False
                Me.lblHasta.Visible = False
                Me.txtCheckNumber.Visible = False
                Me.txtBeneficiario.Visible = True
            End If



        End Function

        Private Sub SearhRC_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Select Case Me.AccountingDocumentID
                Case 4
                    Me.Text = "Búsqueda Recibo de Caja"
                    rdNumber.Text = "Número de Recibo:"
                Case 5
                    Me.Text = "Búsqueda de Egreso"
                    rdNumber.Text = "Número de Egreso:"
                Case 8
                    Me.Text = "Búsqueda de Transferencia"
                    rdNumber.Text = "Transferencia:"
                Case 10
                    Me.Text = "Búsqueda de Ingreso"
                Case 11
                    Me.Text = "Búsqueda de Aplicación de Deposito"
                    rdNumber.Text = "Número de Recibo:"
                Case 13
                    Me.Text = "Búsqueda de Nota Débito de Tesorería"
                    rdNumber.Text = "Número de Nota:"
                Case 14
                    Me.Text = "Búsqueda de Nota Crédito  de Tesorería"
                    rdNumber.Text = "Número de Nota:"
                Case Else
                    Me.Text = ""
            End Select

            Me.rdTen.Checked = True
            Me.dtpFinalDate.Visible = False
            Me.dtpInitialDate.Visible = False
            Me.lblFrom.Visible = False
            Me.lblHasta.Visible = False


            Me.txtN.Visible = False
            Me.txtN.Text = 0
        End Sub

        Private Sub rdNumber_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdNumber.CheckedChanged
            SearchOption()
        End Sub

        Private Sub rdRange_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdRange.CheckedChanged
            SearchOption()
        End Sub

        Private Sub rdTen_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdTen.CheckedChanged
            SearchOption()
        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            mblnSearchOK = False
            Me.Close()
        End Sub

        Private Sub txtN_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtN.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub rdCheckNumber_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdCheckNumber.CheckedChanged
            SearchOption()
        End Sub

        Private Sub rdBeneficiario_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdBeneficiario.CheckedChanged
            SearchOption()
        End Sub

        Private Sub txtCheckNumber_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtCheckNumber.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub
    End Class

End Namespace
