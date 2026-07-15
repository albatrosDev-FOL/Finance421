Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmNewRT
        Inherits System.Windows.Forms.Form
        'Private frmPrim As frmMain
        Private objParameters As Collection

        Public mintThirdPartyID As Integer  ' aerolinea
        Public mstrIATA As String
        Public mintTipoProducto As Integer
        Public fecIni As Date
        Public fecFin As Date
        Public mintNumeroRT As Integer
        Private mstrAccountNumber As String

        Public Property AccountNumber() As String
            Get
                Return mstrAccountNumber
            End Get
            Set(ByVal Value As String)
                mstrAccountNumber = Value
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
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents grbtTransaction As System.Windows.Forms.GroupBox
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As System.Windows.Forms.Button
        Friend WithEvents cboAereo As System.Windows.Forms.ComboBox
        Friend WithEvents txtIata As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents chkAllIata As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents cboTipo As System.Windows.Forms.ComboBox
        Friend WithEvents cboSourceAccount As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.grbtTransaction = New System.Windows.Forms.GroupBox()
            Me.cboAereo = New System.Windows.Forms.ComboBox()
            Me.grbPeriod = New System.Windows.Forms.GroupBox()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.lblFinal = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cboTipo = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtIata = New System.Windows.Forms.TextBox()
            Me.chkAllIata = New System.Windows.Forms.CheckBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.cboSourceAccount = New System.Windows.Forms.ComboBox()
            Me.cmdAccept = New System.Windows.Forms.Button()
            Me.grbtTransaction.SuspendLayout()
            Me.grbPeriod.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'grbtTransaction
            '
            Me.grbtTransaction.Controls.Add(Me.cboAereo)
            Me.grbtTransaction.Controls.Add(Me.grbPeriod)
            Me.grbtTransaction.Controls.Add(Me.GroupBox1)
            Me.grbtTransaction.Controls.Add(Me.Label5)
            Me.grbtTransaction.Controls.Add(Me.cboSourceAccount)
            Me.grbtTransaction.Location = New System.Drawing.Point(2, 2)
            Me.grbtTransaction.Name = "grbtTransaction"
            Me.grbtTransaction.Size = New System.Drawing.Size(397, 186)
            Me.grbtTransaction.TabIndex = 1
            Me.grbtTransaction.TabStop = False
            Me.grbtTransaction.Text = "Selección de Criterios"
            '
            'cboAereo
            '
            Me.cboAereo.DropDownWidth = 300
            Me.cboAereo.Location = New System.Drawing.Point(68, 23)
            Me.cboAereo.Name = "cboAereo"
            Me.cboAereo.Size = New System.Drawing.Size(322, 21)
            Me.cboAereo.TabIndex = 3
            '
            'grbPeriod
            '
            Me.grbPeriod.Controls.Add(Me.lblInitial)
            Me.grbPeriod.Controls.Add(Me.lblFinal)
            Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
            Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
            Me.grbPeriod.Location = New System.Drawing.Point(5, 117)
            Me.grbPeriod.Name = "grbPeriod"
            Me.grbPeriod.Size = New System.Drawing.Size(386, 64)
            Me.grbPeriod.TabIndex = 3
            Me.grbPeriod.TabStop = False
            Me.grbPeriod.Text = "Período de Ventas"
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(16, 35)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(40, 23)
            Me.lblInitial.TabIndex = 4
            Me.lblInitial.Text = "Desde"
            '
            'lblFinal
            '
            Me.lblFinal.Location = New System.Drawing.Point(183, 35)
            Me.lblFinal.Name = "lblFinal"
            Me.lblFinal.Size = New System.Drawing.Size(40, 23)
            Me.lblFinal.TabIndex = 3
            Me.lblFinal.Text = "Hasta"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(229, 29)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(100, 20)
            Me.dtpFinalDate.TabIndex = 1
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(63, 29)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(98, 20)
            Me.dtpInitialDate.TabIndex = 0
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cboTipo)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.txtIata)
            Me.GroupBox1.Controls.Add(Me.chkAllIata)
            Me.GroupBox1.Location = New System.Drawing.Point(5, 45)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(386, 71)
            Me.GroupBox1.TabIndex = 7
            Me.GroupBox1.TabStop = False
            '
            'cboTipo
            '
            Me.cboTipo.Items.AddRange(New Object() {"Nacional", "Internacional", "P.Terrestre"})
            Me.cboTipo.Location = New System.Drawing.Point(102, 44)
            Me.cboTipo.Name = "cboTipo"
            Me.cboTipo.Size = New System.Drawing.Size(121, 21)
            Me.cboTipo.TabIndex = 8
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(16, 47)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(80, 18)
            Me.Label1.TabIndex = 7
            Me.Label1.Text = "Tipo Producto"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(16, 20)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(72, 16)
            Me.Label2.TabIndex = 5
            Me.Label2.Text = "Código IATA"
            '
            'txtIata
            '
            Me.txtIata.Location = New System.Drawing.Point(102, 18)
            Me.txtIata.Name = "txtIata"
            Me.txtIata.Size = New System.Drawing.Size(120, 20)
            Me.txtIata.TabIndex = 4
            '
            'chkAllIata
            '
            Me.chkAllIata.Location = New System.Drawing.Point(319, 16)
            Me.chkAllIata.Name = "chkAllIata"
            Me.chkAllIata.Size = New System.Drawing.Size(56, 24)
            Me.chkAllIata.TabIndex = 6
            Me.chkAllIata.Text = "Todos"
            Me.chkAllIata.Visible = False
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(10, 26)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(52, 18)
            Me.Label5.TabIndex = 2
            Me.Label5.Text = "Aerolinea"
            '
            'cboSourceAccount
            '
            Me.cboSourceAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboSourceAccount.Location = New System.Drawing.Point(324, 23)
            Me.cboSourceAccount.Name = "cboSourceAccount"
            Me.cboSourceAccount.Size = New System.Drawing.Size(66, 21)
            Me.cboSourceAccount.TabIndex = 71
            Me.cboSourceAccount.Visible = False
            '
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(312, 192)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(80, 26)
            Me.cmdAccept.TabIndex = 6
            Me.cmdAccept.Text = "Aceptar"
            '
            'frmNewRT
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.ClientSize = New System.Drawing.Size(400, 221)
            Me.Controls.Add(Me.cmdAccept)
            Me.Controls.Add(Me.grbtTransaction)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmNewRT"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Crear Nuevo Recibos de Tesorería"
            Me.grbtTransaction.ResumeLayout(False)
            Me.grbPeriod.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmNewRT_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSupplier"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@strIataCode", DbType.String, "", ParameterDirection.Input)
            AddParameter("@intDesicion", DbType.Int32, 0, ParameterDirection.Input)
            ListAccountNumberS()
            Dim dsSupplier As DataSet

            If objDatabase.ExecuteSP(objParameters) Then

                dsSupplier = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            Me.cboAereo.DataSource = dsSupplier.Tables(0)
            Me.cboAereo.DisplayMember = "FirstName"
            Me.cboAereo.ValueMember = "ThirdPartyID"

            objDatabase = Nothing
            dsSupplier = Nothing

            Me.cboTipo.SelectedText = "Nacional"

            '' es rt modificado
            If Me.mintNumeroRT > 0 Then

                Me.cboAereo.SelectedValue = Me.mintThirdPartyID
                Me.txtIata.Text = Me.mstrIATA
                If Len(Trim(Me.mstrIATA)) > 0 Then
                    Me.chkAllIata.Checked = False
                Else
                    Me.chkAllIata.Checked = True
                End If

                If Me.mintTipoProducto = 3 Then
                    Me.cboTipo.Text = "P.Terrestre"
                ElseIf Me.mintTipoProducto = 2 Then
                    Me.cboTipo.Text = "Internacional"
                Else
                    Me.cboTipo.Text = "Nacional"
                End If

                Me.dtpInitialDate.Value = Me.fecIni
                Me.dtpFinalDate.Value = Me.fecFin

            End If


        End Sub
        Private Function ListAccountNumberS()
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                dsDataSet = objTreasury.ListCashGeneralBox("COP")
                dsDataSet = objTreasury.ListCashBox(True)
                Me.cboSourceAccount.DataSource = dsDataSet.Tables(0)
                Me.cboSourceAccount.DisplayMember = "Number"
                Me.cboSourceAccount.ValueMember = "Number"
                'Me.cboSourceAccount.SelectedValue = DefaultAccount()




            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Function
        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            If (Me.txtIata.Text.Trim().Length() = 0) Then
                MessageBox.Show("Por favor ingrese un código IATA", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
            If Me.VerifyIfDateClosed(Me.dtpInitialDate.Value) Then
                If Me.VerifyIfDateClosed(Me.dtpFinalDate.Value) Then
                    If Me.ClosingContable(Me.dtpInitialDate.Value) Then
                        If Me.ClosingContable(Me.dtpFinalDate.Value) Then
                            Try
                                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                                objDatabase.SPName = "sp_RTNew"

                                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                                objParameters = New Collection

                                Dim intDec As Integer
                                If Me.chkAllIata.Checked Then
                                    intDec = 0
                                Else
                                    intDec = 1
                                End If

                                Dim intTipo As Integer
                                If Me.cboTipo.Text = "P.Terrestre" Then
                                    intTipo = 3
                                ElseIf Me.cboTipo.Text = "Internacional" Then
                                    intTipo = 2
                                Else
                                    intTipo = 1
                                End If

                                AddParameter("@intThirdPartyID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)
                                AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                                AddParameter("@strIataCode", DbType.String, Me.txtIata.Text, ParameterDirection.Input)
                                AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
                                AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
                                AddParameter("@intDesicion", DbType.Int32, intDec, ParameterDirection.Input)
                                AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
                                AddParameter("@intTipo", DbType.Int32, intTipo, ParameterDirection.Input)
                                AddParameter("@intNumeroRT", DbType.Int32, Me.mintNumeroRT, ParameterDirection.Input)

                                If objDatabase.ExecuteSP(objParameters) Then

                                    Me.Close()

                                Else
                                    If objDatabase.ErrorNumber <> 16 Then
                                        MessageBox.Show(objDatabase.ErrorDescription, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    End If

                                End If

                                objDatabase = Nothing


                            Catch ex As Exception
                                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Finally
                                objDatabase = Nothing
                            End Try

                        Else
                            MsgBox("Esta Intentando realizar un Proceso de Recibos de tesoreria, pero ya existe un cierre contable")
                            Exit Sub
                        End If
                    Else
                        MsgBox("Esta Intentando realizar un Proceso de Recibos de tesoreria, pero ya existe un cierre contable")
                        Exit Sub
                    End If
                Else
                    MsgBox("Esta Intentando realizar un Proceso de Recibos de tesoreria, pero ya se realizó el cierre de caja para esta cuenta")
                    Exit Sub
                End If
            Else
                MsgBox("Esta Intentando realizar un Proceso de Recibos de tesoreria, pero ya se realizó el cierre de caja para esta cuenta")
                Exit Sub
            End If

        End Sub
        'Private Function VerifyIfDateClosed(ByVal dtpInitialDate As DateTime) As Boolean
        '    Dim objTreasury As New Treasury.clsClosing

        '    Try
        '        objTreasury.UdlFileName = gstrBackOfficeUDLName
        '        objTreasury.AgencyBranchID = gintTravelAgencyBranchID
        '        objTreasury.DateIssue = dtpInitialDate

        '        objTreasury.AccountNumber = Me.cboSourceAccount.Text 'Me.ReturnAccountNumber(Me.mstrAccountNumber)

        '        Return objTreasury.VerifyIFClosed

        '    Catch ex As Exception
        '        MsgBox(ex.ToString)
        '    Finally
        '        objTreasury = Nothing
        '    End Try
        'End Function

        Private Function ClosingContable(ByVal dtDate As DateTime) As Boolean
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            Dim datClosingDate As DateTime

            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Try
                objDateOfClosing.Load()
                datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                If DateDiff(DateInterval.Day, datClosingDate, dtDate) <= 0 Then
                    Return False
                Else
                    Return True
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible traer fecha de Cierre", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Finally
                objDateOfClosing = Nothing
            End Try
        End Function

        Private Function VerifyIfDateClosed(ByVal dtpInitialDate As DateTime) As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Try
                Dim intID As Integer
                Dim intIdexfOfSelectedItem As DataRowView = Me.cboSourceAccount.SelectedItem
                intID = CInt(intIdexfOfSelectedItem.Item("TreasuryAccountsID"))
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = Me.AccountNumber
                    .DateIssue = dtpInitialDate
                    .TreasuryAccountsID = intID

                End With

                Return objTreasury.VerifyIFClosedNew()
            Catch ex As Exception
                MsgBox(ex.ToString)
                Return True
            Finally
                objTreasury = Nothing
            End Try
        End Function
        Function ReturnAccountNumber(ByVal strString As String) As String

            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intLen = Len(strString)
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, intPos + 1, intLen - intPos)
            Return strBankID

        End Function
        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function
        Private Sub txtIata_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtIata.KeyPress
            Try
                If Not e.KeyChar.IsNumber(e.KeyChar) Then
                    If Not e.KeyChar.IsPunctuation(e.KeyChar) And Not e.KeyChar.IsControl(e.KeyChar) Then
                        e.Handled = True
                    End If

                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
        'Quito el evento porque el check va a estar invisible
        'Private Sub chkAllIata_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllIata.CheckedChanged

        '    If Me.chkAllIata.Checked Then
        '        Me.txtIata.Enabled = False
        '    Else
        '        Me.txtIata.Enabled = True
        '        Me.txtIata.Focus()
        '    End If

        'End Sub


    End Class
End Namespace



