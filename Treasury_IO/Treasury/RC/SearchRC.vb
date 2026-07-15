Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmSearhRC
        Inherits System.Windows.Forms.Form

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
        Friend WithEvents lblN As System.Windows.Forms.Label
        Friend WithEvents txtC As System.Windows.Forms.TextBox
        Friend WithEvents cmdCustomerSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNCli As System.Windows.Forms.Label
        Friend WithEvents rdCliente As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.rdCliente = New System.Windows.Forms.RadioButton()
            Me.rdNumber = New System.Windows.Forms.RadioButton()
            Me.rdRange = New System.Windows.Forms.RadioButton()
            Me.rdTen = New System.Windows.Forms.RadioButton()
            Me.btnSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.lblFrom = New IntegraMenuUserC.uscLabel()
            Me.txtN = New System.Windows.Forms.TextBox()
            Me.lblN = New IntegraMenuUserC.uscLabel()
            Me.txtC = New System.Windows.Forms.TextBox()
            Me.cmdCustomerSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblNCli = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.rdCliente)
            Me.GroupBox1.Controls.Add(Me.rdNumber)
            Me.GroupBox1.Controls.Add(Me.rdRange)
            Me.GroupBox1.Controls.Add(Me.rdTen)
            Me.GroupBox1.Location = New System.Drawing.Point(6, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(685, 51)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'rdCliente
            '
            Me.rdCliente.Location = New System.Drawing.Point(570, 14)
            Me.rdCliente.Name = "rdCliente"
            Me.rdCliente.Size = New System.Drawing.Size(108, 28)
            Me.rdCliente.TabIndex = 6
            Me.rdCliente.Text = "Cliente"
            '
            'rdNumber
            '
            Me.rdNumber.Location = New System.Drawing.Point(384, 14)
            Me.rdNumber.Name = "rdNumber"
            Me.rdNumber.Size = New System.Drawing.Size(150, 28)
            Me.rdNumber.TabIndex = 5
            Me.rdNumber.Text = "Numero del Recibo"
            '
            'rdRange
            '
            Me.rdRange.Location = New System.Drawing.Point(184, 14)
            Me.rdRange.Name = "rdRange"
            Me.rdRange.Size = New System.Drawing.Size(153, 28)
            Me.rdRange.TabIndex = 4
            Me.rdRange.Text = "Un rango de Fecha"
            '
            'rdTen
            '
            Me.rdTen.Location = New System.Drawing.Point(23, 14)
            Me.rdTen.Name = "rdTen"
            Me.rdTen.Size = New System.Drawing.Size(153, 28)
            Me.rdTen.TabIndex = 3
            Me.rdTen.Text = "Ultimos 10"
            '
            'btnSearch
            '
            Me.btnSearch.Location = New System.Drawing.Point(502, 60)
            Me.btnSearch.Name = "btnSearch"
            Me.btnSearch.Size = New System.Drawing.Size(90, 27)
            Me.btnSearch.TabIndex = 1
            Me.btnSearch.Text = "Aceptar"
            '
            'btnCancel
            '
            Me.btnCancel.Location = New System.Drawing.Point(598, 60)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(90, 27)
            Me.btnCancel.TabIndex = 2
            Me.btnCancel.Text = "Cancelar"
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(80, 61)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(119, 22)
            Me.dtpInitialDate.TabIndex = 3
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(331, 63)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(119, 22)
            Me.dtpFinalDate.TabIndex = 4
            '
            'lblHasta
            '
            Me.lblHasta.AutoSize = True
            Me.lblHasta.Location = New System.Drawing.Point(282, 66)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(49, 17)
            Me.lblHasta.TabIndex = 5
            Me.lblHasta.Text = "Hasta:"
            Me.lblHasta.Visible = False
            '
            'lblFrom
            '
            Me.lblFrom.AutoSize = True
            Me.lblFrom.Location = New System.Drawing.Point(24, 63)
            Me.lblFrom.Name = "lblFrom"
            Me.lblFrom.Size = New System.Drawing.Size(53, 17)
            Me.lblFrom.TabIndex = 6
            Me.lblFrom.Text = "Desde:"
            Me.lblFrom.Visible = False
            '
            'txtN
            '
            Me.txtN.Location = New System.Drawing.Point(82, 62)
            Me.txtN.Name = "txtN"
            Me.txtN.Size = New System.Drawing.Size(120, 22)
            Me.txtN.TabIndex = 7
            '
            'lblN
            '
            Me.lblN.AutoSize = True
            Me.lblN.Location = New System.Drawing.Point(25, 63)
            Me.lblN.Name = "lblN"
            Me.lblN.Size = New System.Drawing.Size(62, 17)
            Me.lblN.TabIndex = 8
            Me.lblN.Text = "Número:"
            Me.lblN.Visible = False
            '
            'txtC
            '
            Me.txtC.Location = New System.Drawing.Point(82, 62)
            Me.txtC.Name = "txtC"
            Me.txtC.Size = New System.Drawing.Size(120, 22)
            Me.txtC.TabIndex = 10
            '
            'cmdCustomerSearch
            '
            Me.cmdCustomerSearch.Location = New System.Drawing.Point(209, 60)
            Me.cmdCustomerSearch.Name = "cmdCustomerSearch"
            Me.cmdCustomerSearch.Size = New System.Drawing.Size(29, 24)
            Me.cmdCustomerSearch.TabIndex = 11
            Me.cmdCustomerSearch.Text = "..."
            '
            'lblNCli
            '
            Me.lblNCli.AutoSize = True
            Me.lblNCli.Location = New System.Drawing.Point(245, 63)
            Me.lblNCli.Name = "lblNCli"
            Me.lblNCli.Size = New System.Drawing.Size(0, 17)
            Me.lblNCli.TabIndex = 12
            Me.lblNCli.Visible = False
            '
            'frmSearhRC
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(6, 15)
            Me.ClientSize = New System.Drawing.Size(716, 104)
            Me.Controls.Add(Me.lblNCli)
            Me.Controls.Add(Me.cmdCustomerSearch)
            Me.Controls.Add(Me.txtC)
            Me.Controls.Add(Me.lblN)
            Me.Controls.Add(Me.txtN)
            Me.Controls.Add(Me.lblFrom)
            Me.Controls.Add(Me.lblHasta)
            Me.Controls.Add(Me.dtpFinalDate)
            Me.Controls.Add(Me.dtpInitialDate)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.btnSearch)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmSearhRC"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Búsqueda de Recibos de Caja"
            Me.GroupBox1.ResumeLayout(False)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Private mintReportOp As Integer = 0
        Private mboSearch As Boolean
        Private mdsDS As DataSet
        Dim mdatInitialDate As Date
        Dim mdatFinalDate As Date
        Private objCustomer As Customer.clsCustomer

        Private mblnSearchOK As Boolean = False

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
            If Len(Me.txtN.Text) = 0 Then
                MsgBox("!¡Debe digitar un valor")
            Else
                SearchRC()
                Me.Close()
            End If
        End Sub

        Private Sub SearchRC()
            Dim objSearch As New Treasury.clsRC
            Dim dtDate As Date

            Try
                objSearch.UdlFileName = gstrBackOfficeUDLName

                objSearch.ID = mintReportOp
                objSearch.TravelAgencyBranchID = gintTravelAgencyBranchID
                objSearch.DocumentNumber = CInt(Me.txtN.Text)
                objSearch.CustDocument = Me.txtC.Text

                If Me.dtpFinalDate.Visible = True Then

                    dtDate = New Date(Year(Me.dtpInitialDate.Value), Month(Me.dtpInitialDate.Value), Me.dtpInitialDate.Value.Day)

                    objSearch.InitialDate = dtDate
                    dtDate = New Date(Me.dtpFinalDate.Value.Year, Me.dtpFinalDate.Value.Month, Me.dtpFinalDate.Value.Day, 23, 59, 0)
                    objSearch.FinalDate = dtDate
                Else
                    objSearch.InitialDate = DateAdd(DateInterval.Day, -1, Date.Now)
                    objSearch.FinalDate = DateAdd(DateInterval.Day, 1, Date.Now)
                End If

                If objSearch.SearchRC.Tables.Count > 0 Then
                    mblnSearchOK = True
                    mdsDS = objSearch.SearchRC()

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

                Me.lblN.Visible = False
                Me.lblN.Text = "Número:"
                Me.txtN.Visible = False

                Me.txtC.Visible = False
                Me.txtC.Text = ""
                Me.cmdCustomerSearch.Visible = False
                Me.lblNCli.Visible = False

                Me.txtN.Text = 0
                Me.dtpFinalDate.Visible = True
                Me.dtpInitialDate.Visible = True

                Me.lblFrom.Visible = True
                Me.lblHasta.Visible = True

                dtpInitialDate.Value = Date.Now
                dtpFinalDate.Value = Date.Now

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

                Me.lblN.Visible = True
                Me.lblN.Text = "Número:"
                Me.txtN.Visible = True
                Me.txtN.Text = 0

                Me.txtC.Visible = False
                Me.txtC.Text = ""
                Me.cmdCustomerSearch.Visible = False
                Me.lblNCli.Visible = False

                Me.dtpFinalDate.Visible = False
                Me.dtpInitialDate.Visible = False
                Me.lblFrom.Visible = False
                Me.lblHasta.Visible = False
            End If

            '3 --Top Ten
            If Me.rdTen.Checked = True Then
                mintReportOp = 3
                Me.lblN.Visible = False
                Me.lblN.Text = "Número:"
                Me.txtN.Visible = False
                Me.txtN.Text = 0
                Me.txtC.Visible = False
                Me.txtC.Text = ""
                Me.cmdCustomerSearch.Visible = False
                Me.lblNCli.Visible = False
                Me.dtpFinalDate.Visible = False
                Me.dtpInitialDate.Visible = False
                Me.lblFrom.Visible = False
                Me.lblHasta.Visible = False
            End If

            ' 3  --Cliente  
            If Me.rdCliente.Checked = True Then
                mintReportOp = 4

                Me.lblN.Visible = True
                Me.lblN.Text = "Cliente:"
                Me.txtC.Visible = True
                Me.txtC.Text = ""
                Me.cmdCustomerSearch.Visible = True
                Me.lblNCli.Visible = True

                Me.dtpFinalDate.Visible = False
                Me.dtpInitialDate.Visible = False
                Me.lblFrom.Visible = False
                Me.lblHasta.Visible = False
                Me.txtN.Visible = False
            End If

        End Function

        Private Sub SearhRC_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Me.rdTen.Checked = True
            Me.dtpFinalDate.Visible = False
            Me.dtpInitialDate.Visible = False
            Me.lblFrom.Visible = False
            Me.lblHasta.Visible = False

            Me.txtC.Visible = False
            Me.cmdCustomerSearch.Visible = False
            Me.lblNCli.Visible = False

            Me.lblN.Visible = False
            Me.txtN.Visible = False
            'Me.txtN.Text = 0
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

        Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdCliente.CheckedChanged
            SearchOption()
        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            Me.Close()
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
            txtC.Tag = objCustomer.ID

        End Function


    End Class

End Namespace
