Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.Drawing

Namespace Treasury_IO
    Public Class frmSearchDeposit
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
        Friend WithEvents grptipoB As System.Windows.Forms.GroupBox
        Friend WithEvents btnSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents rdNumber As System.Windows.Forms.RadioButton
        Friend WithEvents rdRange As System.Windows.Forms.RadioButton
        Friend WithEvents rdTen As System.Windows.Forms.RadioButton
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblHasta As IntegraMenuUserC.uscLabel
        Friend WithEvents lblFrom As IntegraMenuUserC.uscLabel
        Friend WithEvents txtN As System.Windows.Forms.TextBox
        Friend WithEvents txtThirdParty As System.Windows.Forms.TextBox
        Friend WithEvents rdThirdParty As System.Windows.Forms.RadioButton
        Friend WithEvents grpTipoDeposito As System.Windows.Forms.GroupBox
        Friend WithEvents rdbRC As System.Windows.Forms.RadioButton
        Friend WithEvents rdbDepositos As System.Windows.Forms.RadioButton
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents Panel2 As Panel
        Friend WithEvents rdbNC As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.grptipoB = New System.Windows.Forms.GroupBox()
            Me.rdThirdParty = New System.Windows.Forms.RadioButton()
            Me.txtThirdParty = New System.Windows.Forms.TextBox()
            Me.rdNumber = New System.Windows.Forms.RadioButton()
            Me.rdRange = New System.Windows.Forms.RadioButton()
            Me.rdTen = New System.Windows.Forms.RadioButton()
            Me.txtN = New System.Windows.Forms.TextBox()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.lblFrom = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.btnSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.grpTipoDeposito = New System.Windows.Forms.GroupBox()
            Me.rdbDepositos = New System.Windows.Forms.RadioButton()
            Me.rdbNC = New System.Windows.Forms.RadioButton()
            Me.rdbRC = New System.Windows.Forms.RadioButton()
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.Panel2 = New System.Windows.Forms.Panel()
            Me.grptipoB.SuspendLayout()
            Me.grpTipoDeposito.SuspendLayout()
            Me.Panel1.SuspendLayout()
            Me.Panel2.SuspendLayout()
            Me.SuspendLayout()
            '
            'grptipoB
            '
            Me.grptipoB.Controls.Add(Me.rdThirdParty)
            Me.grptipoB.Controls.Add(Me.txtThirdParty)
            Me.grptipoB.Controls.Add(Me.rdNumber)
            Me.grptipoB.Controls.Add(Me.rdRange)
            Me.grptipoB.Controls.Add(Me.rdTen)
            Me.grptipoB.Controls.Add(Me.txtN)
            Me.grptipoB.Controls.Add(Me.dtpInitialDate)
            Me.grptipoB.Controls.Add(Me.lblFrom)
            Me.grptipoB.Controls.Add(Me.dtpFinalDate)
            Me.grptipoB.Controls.Add(Me.lblHasta)
            Me.grptipoB.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.grptipoB.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.grptipoB.Location = New System.Drawing.Point(0, 118)
            Me.grptipoB.Name = "grptipoB"
            Me.grptipoB.Size = New System.Drawing.Size(648, 210)
            Me.grptipoB.TabIndex = 0
            Me.grptipoB.TabStop = False
            Me.grptipoB.Text = "Tipo de Búsqueda"
            '
            'rdThirdParty
            '
            Me.rdThirdParty.AutoSize = True
            Me.rdThirdParty.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.rdThirdParty.Location = New System.Drawing.Point(19, 110)
            Me.rdThirdParty.Name = "rdThirdParty"
            Me.rdThirdParty.Size = New System.Drawing.Size(156, 21)
            Me.rdThirdParty.TabIndex = 9
            Me.rdThirdParty.Text = "Nombre del Tercero"
            '
            'txtThirdParty
            '
            Me.txtThirdParty.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtThirdParty.Location = New System.Drawing.Point(205, 113)
            Me.txtThirdParty.Name = "txtThirdParty"
            Me.txtThirdParty.Size = New System.Drawing.Size(342, 23)
            Me.txtThirdParty.TabIndex = 8
            '
            'rdNumber
            '
            Me.rdNumber.AutoSize = True
            Me.rdNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.rdNumber.Location = New System.Drawing.Point(19, 83)
            Me.rdNumber.Name = "rdNumber"
            Me.rdNumber.Size = New System.Drawing.Size(150, 21)
            Me.rdNumber.TabIndex = 5
            Me.rdNumber.Text = "Número del Recibo"
            '
            'rdRange
            '
            Me.rdRange.AutoSize = True
            Me.rdRange.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.rdRange.Location = New System.Drawing.Point(19, 55)
            Me.rdRange.Name = "rdRange"
            Me.rdRange.Size = New System.Drawing.Size(151, 21)
            Me.rdRange.TabIndex = 4
            Me.rdRange.Text = "Un rango de Fecha"
            '
            'rdTen
            '
            Me.rdTen.AutoSize = True
            Me.rdTen.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.rdTen.Location = New System.Drawing.Point(19, 27)
            Me.rdTen.Name = "rdTen"
            Me.rdTen.Size = New System.Drawing.Size(95, 21)
            Me.rdTen.TabIndex = 3
            Me.rdTen.Text = "Ultimos 10"
            '
            'txtN
            '
            Me.txtN.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtN.Location = New System.Drawing.Point(204, 84)
            Me.txtN.Name = "txtN"
            Me.txtN.Size = New System.Drawing.Size(91, 23)
            Me.txtN.TabIndex = 7
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(204, 55)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(119, 23)
            Me.dtpInitialDate.TabIndex = 3
            '
            'lblFrom
            '
            Me.lblFrom.AutoSize = True
            Me.lblFrom.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblFrom.Location = New System.Drawing.Point(204, 35)
            Me.lblFrom.Name = "lblFrom"
            Me.lblFrom.Size = New System.Drawing.Size(53, 17)
            Me.lblFrom.TabIndex = 6
            Me.lblFrom.Text = "Desde:"
            Me.lblFrom.Visible = False
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(354, 55)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(119, 23)
            Me.dtpFinalDate.TabIndex = 4
            '
            'lblHasta
            '
            Me.lblHasta.AutoSize = True
            Me.lblHasta.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblHasta.Location = New System.Drawing.Point(354, 32)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(49, 17)
            Me.lblHasta.TabIndex = 5
            Me.lblHasta.Text = "Hasta:"
            Me.lblHasta.Visible = False
            '
            'btnSearch
            '
            Me.btnSearch.Dock = System.Windows.Forms.DockStyle.Right
            Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnSearch.Location = New System.Drawing.Point(468, 0)
            Me.btnSearch.Name = "btnSearch"
            Me.btnSearch.Size = New System.Drawing.Size(90, 36)
            Me.btnSearch.TabIndex = 1
            Me.btnSearch.Text = "Aceptar"
            '
            'btnCancel
            '
            Me.btnCancel.Dock = System.Windows.Forms.DockStyle.Right
            Me.btnCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnCancel.Location = New System.Drawing.Point(558, 0)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(90, 36)
            Me.btnCancel.TabIndex = 2
            Me.btnCancel.Text = "Cancelar"
            '
            'grpTipoDeposito
            '
            Me.grpTipoDeposito.Controls.Add(Me.rdbDepositos)
            Me.grpTipoDeposito.Controls.Add(Me.rdbNC)
            Me.grpTipoDeposito.Controls.Add(Me.rdbRC)
            Me.grpTipoDeposito.Dock = System.Windows.Forms.DockStyle.Top
            Me.grpTipoDeposito.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.grpTipoDeposito.Location = New System.Drawing.Point(0, 0)
            Me.grpTipoDeposito.Name = "grpTipoDeposito"
            Me.grpTipoDeposito.Size = New System.Drawing.Size(648, 106)
            Me.grpTipoDeposito.TabIndex = 3
            Me.grpTipoDeposito.TabStop = False
            Me.grpTipoDeposito.Text = "Tipo de Depósitos"
            '
            'rdbDepositos
            '
            Me.rdbDepositos.AutoSize = True
            Me.rdbDepositos.Checked = True
            Me.rdbDepositos.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.rdbDepositos.Location = New System.Drawing.Point(12, 31)
            Me.rdbDepositos.Name = "rdbDepositos"
            Me.rdbDepositos.Size = New System.Drawing.Size(92, 21)
            Me.rdbDepositos.TabIndex = 2
            Me.rdbDepositos.TabStop = True
            Me.rdbDepositos.Text = "Dépositos"
            Me.rdbDepositos.UseVisualStyleBackColor = True
            '
            'rdbNC
            '
            Me.rdbNC.AutoSize = True
            Me.rdbNC.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.rdbNC.Location = New System.Drawing.Point(12, 77)
            Me.rdbNC.Name = "rdbNC"
            Me.rdbNC.Size = New System.Drawing.Size(230, 21)
            Me.rdbNC.TabIndex = 1
            Me.rdbNC.Text = "Depósitos generados por Notas"
            '
            'rdbRC
            '
            Me.rdbRC.AutoSize = True
            Me.rdbRC.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.rdbRC.Location = New System.Drawing.Point(12, 54)
            Me.rdbRC.Name = "rdbRC"
            Me.rdbRC.Size = New System.Drawing.Size(294, 21)
            Me.rdbRC.TabIndex = 0
            Me.rdbRC.Text = "Depósitos generados por Recibos de caja"
            '
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.btnSearch)
            Me.Panel1.Controls.Add(Me.btnCancel)
            Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.Panel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Panel1.Location = New System.Drawing.Point(0, 328)
            Me.Panel1.Name = "Panel1"
            Me.Panel1.Size = New System.Drawing.Size(648, 36)
            Me.Panel1.TabIndex = 4
            '
            'Panel2
            '
            Me.Panel2.Controls.Add(Me.grpTipoDeposito)
            Me.Panel2.Controls.Add(Me.grptipoB)
            Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Panel2.Location = New System.Drawing.Point(0, 0)
            Me.Panel2.Name = "Panel2"
            Me.Panel2.Size = New System.Drawing.Size(648, 328)
            Me.Panel2.TabIndex = 5
            '
            'frmSearchDeposit
            '
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
            Me.ClientSize = New System.Drawing.Size(648, 364)
            Me.Controls.Add(Me.Panel2)
            Me.Controls.Add(Me.Panel1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.HelpButton = True
            Me.Name = "frmSearchDeposit"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Búsqueda de Depósitos"
            Me.grptipoB.ResumeLayout(False)
            Me.grptipoB.PerformLayout()
            Me.grpTipoDeposito.ResumeLayout(False)
            Me.grpTipoDeposito.PerformLayout()
            Me.Panel1.ResumeLayout(False)
            Me.Panel2.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mintReportOp As Integer = 0
        Private mintAccountingDocumentID As Integer = 0
        Private mdsDS As DataSet
        Private mdatInitialDate As Date = Date.Now
        Private mdatFinalDate As Date = Date.Now

        Private mblnSearchOK As Boolean = False

        Public Event ObtainsDocumentChoose(ByVal intDocID As Integer)
        Private mTipoDepositoEnum As TipoDepositoEnum

        Public Enum TipoDepositoEnum
            Cliente
            Proveedor
        End Enum

        Public Property TipoDeposito() As TipoDepositoEnum
            Get
                Return mTipoDepositoEnum
            End Get
            Set(ByVal Value As TipoDepositoEnum)
                mTipoDepositoEnum = Value
                Select Case TipoDeposito
                    Case TipoDepositoEnum.Cliente
                        Me.rdbRC.Visible = True
                        Me.rdbNC.Visible = True

                        Me.grptipoB.Location = New Point(0, 80)
                    Case TipoDepositoEnum.Proveedor
                        Me.rdbRC.Visible = False
                        Me.rdbNC.Visible = False
                        'grpTipoDeposito.Size = New Size(468, 36)
                        Me.grptipoB.Location = New Point(0, 80)

                End Select



            End Set
        End Property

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
            If Len(Me.txtN.Text) = 0 Then
                MsgBox("!¡Debe digitar un valor")
            Else
                Search()
                Me.Close()
            End If
        End Sub

        Private Sub Search()
            Dim objSearch As New Treasury.Treasury.clsDeposits
            Try
                objSearch.UdlFileName = gstrBackOfficeUDLName
                objSearch.ID = mintReportOp
                objSearch.TravelAgencyBranchID = gintTravelAgencyBranchID



                If Me.rdbRC.Checked = True Then
                    objSearch.AccountingDocumentID = 4
                    RaiseEvent ObtainsDocumentChoose(4)
                ElseIf Me.rdbNC.Checked = True Then
                    objSearch.AccountingDocumentID = 3
                    RaiseEvent ObtainsDocumentChoose(3)
                ElseIf Me.rdbDepositos.Checked = True Then
                    Select Case TipoDeposito
                        Case TipoDepositoEnum.Cliente
                            objSearch.AccountingDocumentID = 4
                            RaiseEvent ObtainsDocumentChoose(4)
                        Case TipoDepositoEnum.Proveedor
                            objSearch.AccountingDocumentID = 5
                            RaiseEvent ObtainsDocumentChoose(5)
                    End Select
                    'objSearch.AccountingDocumentID = 5
                    'RaiseEvent ObtainsDocumentChoose(5)
                End If


                objSearch.DocumentNumber = Me.txtN.Text
                objSearch.ThirdPartyName = txtThirdParty.Text

                If Me.dtpFinalDate.Visible = True Then
                    Dim datDate As Date
                    datDate = New Date(Me.dtpInitialDate.Value.Year, Me.dtpInitialDate.Value.Month, Me.dtpInitialDate.Value.Day)
                    objSearch.InitialDate = datDate
                    datDate = New Date(Me.dtpFinalDate.Value.Year, Me.dtpFinalDate.Value.Month, Me.dtpFinalDate.Value.Day, 23, 59, 0)
                    objSearch.FinalDate = datDate
                Else
                    objSearch.InitialDate = DateAdd(DateInterval.Day, -1, Date.Now)
                    objSearch.FinalDate = DateAdd(DateInterval.Day, 1, Date.Now)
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

                'Me.lblN.Visible = False
                'Me.lblN.Text = "Número:"
                Me.txtN.Visible = False
                Me.txtN.Text = 0
                Me.dtpFinalDate.Visible = True
                Me.dtpInitialDate.Visible = True
                Me.lblFrom.Visible = True
                Me.lblHasta.Visible = True
                Me.txtThirdParty.Visible = False
                'dtpInitialDate.Value = DateAdd(DateInterval.Day, -2, Date.Now)
                'dtpFinalDate.Value = DateAdd(DateInterval.Day, 2, Date.Now)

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

                'Me.lblN.Visible = True
                'Me.lblN.Text = "Número:"
                Me.txtN.Visible = True
                Me.txtN.Text = 0

                Me.dtpFinalDate.Visible = False
                Me.dtpInitialDate.Visible = False
                Me.lblFrom.Visible = False
                Me.lblHasta.Visible = False
                Me.txtThirdParty.Visible = False
            End If

            '3 --Top Ten
            If Me.rdTen.Checked = True Then
                mintReportOp = 3
                'Me.lblN.Visible = False
                'Me.lblN.Text = "Número:"
                Me.txtN.Visible = False
                Me.txtN.Text = 0
                Me.dtpFinalDate.Visible = False
                Me.dtpInitialDate.Visible = False
                Me.lblFrom.Visible = False
                Me.lblHasta.Visible = False
                Me.txtThirdParty.Visible = False
            End If

            If Me.rdThirdParty.Checked = True Then
                mintReportOp = 4
                Me.txtN.Visible = False
                Me.txtN.Text = 0
                Me.dtpFinalDate.Visible = False
                Me.dtpInitialDate.Visible = False
                Me.lblFrom.Visible = False
                Me.lblHasta.Visible = False
                Me.txtThirdParty.Visible = True
            End If

        End Function

        Private Sub SearhRC_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Select Case Me.AccountingDocumentID
                Case 4
                    Me.Text = "Búsqueda de Depósitos"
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

            'Me.lblN.Visible = False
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
            'Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            'KeyAscii = CShort(gSingleNumbers(KeyAscii))
            'If KeyAscii = 0 Then
            '    e.Handled = True
            'End If
        End Sub

        Private Sub rdThirdParty_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdThirdParty.CheckedChanged
            SearchOption()
        End Sub

        Private Sub rdbRC_CheckedChanged(sender As Object, e As EventArgs) Handles rdbRC.CheckedChanged

        End Sub
    End Class
End Namespace

