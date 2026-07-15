Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmCloseT
        Inherits IntegraMenuUserC.IntegraForm
        Private objParameters As Collection
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Public intTipo As Integer = 0
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents lblFechaUltimoCierre As System.Windows.Forms.Label
        Friend WithEvents dteUltimoCierre As System.Windows.Forms.DateTimePicker
        Private datFechon As DateTime

        Public Property Fechon() As Date
            Get
                Return datFechon
            End Get
            Set(ByVal Value As Date)
                datFechon = Value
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
        Friend WithEvents grbCompany As System.Windows.Forms.GroupBox
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents dtpDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkRevertir As System.Windows.Forms.CheckBox
        Friend WithEvents cboCaja As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.grbCompany = New System.Windows.Forms.GroupBox()
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.cboCaja = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.chkRevertir = New System.Windows.Forms.CheckBox()
            Me.lblFechaUltimoCierre = New IntegraMenuUserC.uscLabel()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.dteUltimoCierre = New System.Windows.Forms.DateTimePicker()
            Me.dtpDate = New System.Windows.Forms.DateTimePicker()
            Me.grbCompany.SuspendLayout()
            Me.Panel1.SuspendLayout()
            Me.SuspendLayout()
            '
            'grbCompany
            '
            Me.grbCompany.Controls.Add(Me.Panel1)
            Me.grbCompany.Controls.Add(Me.cboCaja)
            Me.grbCompany.Controls.Add(Me.Label1)
            Me.grbCompany.Controls.Add(Me.chkRevertir)
            Me.grbCompany.Controls.Add(Me.lblFechaUltimoCierre)
            Me.grbCompany.Controls.Add(Me.lblInitial)
            Me.grbCompany.Controls.Add(Me.dteUltimoCierre)
            Me.grbCompany.Controls.Add(Me.dtpDate)
            Me.grbCompany.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grbCompany.Location = New System.Drawing.Point(0, 0)
            Me.grbCompany.Name = "grbCompany"
            Me.grbCompany.Size = New System.Drawing.Size(946, 141)
            Me.grbCompany.TabIndex = 8
            Me.grbCompany.TabStop = False
            '
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.cmdAceptar)
            Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.Panel1.Location = New System.Drawing.Point(3, 107)
            Me.Panel1.Name = "Panel1"
            Me.Panel1.Size = New System.Drawing.Size(940, 31)
            Me.Panel1.TabIndex = 10
            '
            'cmdAceptar
            '
            Me.cmdAceptar.Dock = System.Windows.Forms.DockStyle.Right
            Me.cmdAceptar.Location = New System.Drawing.Point(850, 0)
            Me.cmdAceptar.Name = "cmdAceptar"
            Me.cmdAceptar.Size = New System.Drawing.Size(90, 31)
            Me.cmdAceptar.TabIndex = 9
            Me.cmdAceptar.Text = "Procesar"
            '
            'cboCaja
            '
            Me.cboCaja.Location = New System.Drawing.Point(193, 17)
            Me.cboCaja.Name = "cboCaja"
            Me.cboCaja.Size = New System.Drawing.Size(368, 24)
            Me.cboCaja.TabIndex = 8
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(14, 17)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(122, 24)
            Me.Label1.TabIndex = 9
            Me.Label1.Text = "Caja"
            '
            'chkRevertir
            '
            Me.chkRevertir.Location = New System.Drawing.Point(575, 55)
            Me.chkRevertir.Name = "chkRevertir"
            Me.chkRevertir.Size = New System.Drawing.Size(265, 28)
            Me.chkRevertir.TabIndex = 7
            Me.chkRevertir.Text = "Revertir último cierre"
            '
            'lblFechaUltimoCierre
            '
            Me.lblFechaUltimoCierre.Location = New System.Drawing.Point(588, 20)
            Me.lblFechaUltimoCierre.Name = "lblFechaUltimoCierre"
            Me.lblFechaUltimoCierre.Size = New System.Drawing.Size(216, 24)
            Me.lblFechaUltimoCierre.TabIndex = 6
            Me.lblFechaUltimoCierre.Text = "Fecha de Ultimo Cierre"
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(14, 61)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(173, 27)
            Me.lblInitial.TabIndex = 6
            Me.lblInitial.Text = "Fecha de Cierre"
            '
            'dteUltimoCierre
            '
            Me.dteUltimoCierre.CustomFormat = "dd/MM/yyyy"
            Me.dteUltimoCierre.Enabled = False
            Me.dteUltimoCierre.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dteUltimoCierre.Location = New System.Drawing.Point(810, 22)
            Me.dteUltimoCierre.Name = "dteUltimoCierre"
            Me.dteUltimoCierre.ShowUpDown = True
            Me.dteUltimoCierre.Size = New System.Drawing.Size(114, 22)
            Me.dteUltimoCierre.TabIndex = 5
            '
            'dtpDate
            '
            Me.dtpDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDate.Location = New System.Drawing.Point(193, 55)
            Me.dtpDate.Name = "dtpDate"
            Me.dtpDate.ShowUpDown = True
            Me.dtpDate.Size = New System.Drawing.Size(125, 22)
            Me.dtpDate.TabIndex = 5
            '
            'frmCloseT
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(946, 141)
            Me.Controls.Add(Me.grbCompany)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmCloseT"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Cierre de Caja"
            Me.grbCompany.ResumeLayout(False)
            Me.Panel1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmCloseT_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsCuenta As DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                ' con el 7 tomo todas, El segundo campo corresponde a traer solo cuentas activas
                'dsCuenta = objTreasury.GetCuentaXt(intTipo, True)
                dsCuenta = objTreasury.ObtenerCajas()
                If IsNothing(dsCuenta) = False Then
                    If dsCuenta.Tables(0).Rows.Count > 0 Then
                        RemoveHandler cboCaja.SelectedIndexChanged, AddressOf cboCaja_SelectedIndexChanged

                        Me.cboCaja.DataSource = dsCuenta.Tables(0)
                        Me.cboCaja.DisplayMember = "cuenta"
                        Me.cboCaja.ValueMember = "TreasuryAccountsID"

                        AddHandler cboCaja.SelectedIndexChanged, AddressOf cboCaja_SelectedIndexChanged
                    Else
                        MessageBox.Show("¡No hay cuentas bancarias creadas!")
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try

            dsCuenta = Nothing


            Dim datInicial As Date
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_GetMaxCloseCieNew"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection


            AddParameter("@TravelAgencyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@TreasuryAccountsID", DbType.Int32, CInt(Me.cboCaja.SelectedValue), ParameterDirection.Input)
            AddParameter("@datCierre", DbType.DateTime, Me.dteUltimoCierre.Value, ParameterDirection.InputOutput)
            If objDatabase.ExecuteSP(objParameters) Then
                If Not IsDBNull(objParameters.Item(3).Value()) Then
                    Me.dteUltimoCierre.Value = objParameters.Item(3).Value()
                    Me.datFechon = objParameters.Item(3).Value()
                End If
            Else
                MsgBox("Error " & objDatabase.ErrorNumber.ToString & objDatabase.ErrorDescription)
            End If

            objDatabase = Nothing
            ' '''''
            'Dim datInicial As Date
            'Dim objDatabase As New DataBaseCompV2.clsDbOperation

            'objDatabase.SPName = "sp_GetMaxCloseCie"
            'objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            'objParameters = New Collection

            'AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            'AddParameter("@intBankID", DbType.Int32, Val(ReturnBankID(Me.cboCaja.SelectedValue)), ParameterDirection.Input)
            'AddParameter("@strAccountNumber", DbType.String, ReturnAccountNumber(Me.cboCaja.SelectedValue), ParameterDirection.Input)
            'AddParameter("@datCierre", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.InputOutput)

            'If objDatabase.ExecuteSP(objParameters) Then
            '    Me.datFechon = objParameters.Item(4).Value()
            'Else
            '    MsgBox("Error " & objDatabase.ErrorNumber.ToString & objDatabase.ErrorDescription)
            'End If
            'objDatabase = Nothing
        End Sub

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click
            If Me.chkRevertir.Checked Then  ' revertir
                'Dim objDatabase As New DataBaseCompV2.clsDbOperation
                'Dim objAuditoria As LogAuditoria.clsLog

                'objDatabase.SPName = "sp_GetUndoMaxClose"
                'objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                'objParameters = New Collection

                'AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                'AddParameter("@intBankID", DbType.Int32, Val(ReturnBankID(Me.cboCaja.SelectedValue)), ParameterDirection.Input)
                'AddParameter("@strAccountNumber", DbType.String, ReturnAccountNumber(Me.cboCaja.SelectedValue), ParameterDirection.Input)
                'AddParameter("@datCierre", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.Input)
                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                Dim objAuditoria As LogAuditoria.clsLog

                objDatabase.SPName = "sp_GetUndoMaxCloseNew"
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@TreasuryAccountsID", DbType.Int32, CInt(Me.cboCaja.SelectedValue), ParameterDirection.Input)
                AddParameter("@datCierre", DbType.DateTime, Me.dteUltimoCierre.Value, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then
                    objAuditoria = New LogAuditoria.clsLog

                    objAuditoria.UdlFileName = gstrBackOfficeUDLName
                    objAuditoria.DocumentValue = ReturnAccountNumber(Me.cboCaja.SelectedValue) + Me.dtpDate.Value.ToShortDateString
                    objAuditoria.TypeCode = 201
                    objAuditoria.User = gstrUsuario
                    objAuditoria.Save()
                    objAuditoria = Nothing

                    Me.datFechon = Me.dtpDate.Value
                    Me.dteUltimoCierre.Value = Me.datFechon
                    MsgBox("Cierre reversado")

                    Me.Close()
                Else
                    MsgBox("Error " & objDatabase.ErrorNumber.ToString & objDatabase.ErrorDescription)
                End If

                objDatabase = Nothing

            Else    ' cerrar
                If Me.dtpDate.Value <= Me.datFechon Then
                    MsgBox("La fecha de cierre debe ser mayor a " & datFechon)
                    Me.dtpDate.Value = Now
                    Me.dtpDate.Focus()
                Else
                    'Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    'Dim objAuditoria As LogAuditoria.clsLog

                    'objDatabase.SPName = "sp_TClose"
                    'objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                    'objParameters = New Collection

                    'AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                    'AddParameter("@intBankID", DbType.Int32, Val(ReturnBankID(Me.cboCaja.SelectedValue)), ParameterDirection.Input)
                    'AddParameter("@strAccountNumber", DbType.String, ReturnAccountNumber(Me.cboCaja.SelectedValue), ParameterDirection.Input)
                    'AddParameter("@datCierre", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.Input)

                    'If objDatabase.ExecuteSP(objParameters) Then
                    '    objAuditoria = New LogAuditoria.clsLog

                    '    objAuditoria.UdlFileName = gstrBackOfficeUDLName
                    '    objAuditoria.DocumentValue = ReturnAccountNumber(Me.cboCaja.SelectedValue) + Me.dtpDate.Value.ToShortDateString
                    '    objAuditoria.TypeCode = 200
                    '    objAuditoria.User = gstrUsuario
                    '    objAuditoria.Save()
                    '    objAuditoria = Nothing

                    '    Me.datFechon = Me.dtpDate.Value
                    '    MsgBox("Cierre terminado")
                    '    Me.Close()
                    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    Dim objAuditoria As LogAuditoria.clsLog

                    objDatabase.SPName = "sp_InsertTreasuryDocumentsClosingDate"

                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                    objParameters = New Collection

                    AddParameter("@ClosingDate", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.Input)
                    AddParameter("@TravelAgencyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                    AddParameter("@TreasuryAccountsID", DbType.Int32, CInt(Me.cboCaja.SelectedValue), ParameterDirection.Input)
                    If objDatabase.ExecuteSP(objParameters) Then
                        objAuditoria = New LogAuditoria.clsLog

                        objAuditoria.UdlFileName = gstrBackOfficeUDLName
                        objAuditoria.DocumentValue = ReturnAccountNumber(Me.cboCaja.SelectedValue) + Me.dtpDate.Value.ToShortDateString
                        objAuditoria.TypeCode = 200
                        objAuditoria.User = gstrUsuario
                        objAuditoria.Save()
                        objAuditoria = Nothing

                        Me.datFechon = Me.dtpDate.Value
                        MsgBox("Cierre terminado")
                        Me.dteUltimoCierre.Value = Me.datFechon
                        Me.datFechon = Nothing
                        Me.Close()
                    Else
                        MsgBox("Error al generar el cierre " & objDatabase.ErrorNumber.ToString & objDatabase.ErrorDescription)
                    End If
                    objDatabase = Nothing
                End If
            End If
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub chkRevertir_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkRevertir.CheckedChanged
            'If Me.chkRevertir.Checked Then
            '    Dim datInicial As Date
            '    Dim objDatabase As New DataBaseCompV2.clsDbOperation

            '    objDatabase.SPName = "sp_GetMaxClose"
            '    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            '    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            '    objParameters = New Collection

            '    AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            '    AddParameter("@intBankID", DbType.Int32, Val(ReturnBankID(Me.cboCaja.SelectedValue)), ParameterDirection.Input)
            '    AddParameter("@strAccountNumber", DbType.String, ReturnAccountNumber(Me.cboCaja.SelectedValue), ParameterDirection.Input)
            '    AddParameter("@datCierre", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.InputOutput)

            '    If objDatabase.ExecuteSP(objParameters) Then
            '        datInicial = objParameters.Item(4).Value()
            '    Else
            '        MsgBox("Error " & objDatabase.ErrorNumber.ToString & objDatabase.ErrorDescription)
            '    End If

            '    objDatabase = Nothing

            '    'Me.dtpDate.Value = datInicial
            '    Me.dtpDate.Enabled = False
            'Else
            '    Me.cmdAceptar.Enabled = True
            '    Me.dtpDate.Enabled = True
            'End If
        End Sub

        Function ReturnBankID(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, 1, intPos - 1)
            Return strBankID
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

        Private Sub dtpDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpDate.ValueChanged
            If Me.dtpDate.Value < Me.datFechon Then
                MsgBox("La fecha de cierre debe ser mayor a " & datFechon)
                Me.dtpDate.Value = datFechon
            End If
        End Sub

        Private Sub cboCaja_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCaja.SelectedIndexChanged
            'Dim datInicial As Date
            'Dim objDatabase As New DataBaseCompV2.clsDbOperation

            'objDatabase.SPName = "sp_GetMaxCloseCie"
            'objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            'objParameters = New Collection

            'AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            'AddParameter("@intBankID", DbType.Int32, Val(ReturnBankID(Me.cboCaja.SelectedValue)), ParameterDirection.Input)
            'AddParameter("@strAccountNumber", DbType.String, ReturnAccountNumber(Me.cboCaja.SelectedValue), ParameterDirection.Input)
            'AddParameter("@datCierre", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.InputOutput)

            'If objDatabase.ExecuteSP(objParameters) Then
            '    Me.datFechon = objParameters.Item(4).Value()
            'Else
            '    MsgBox("Error " & objDatabase.ErrorNumber.ToString & objDatabase.ErrorDescription)
            'End If

            'objDatabase = Nothing



            Dim datInicial As Date
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_GetMaxCloseCieNew"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            'AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            'AddParameter("@intBankID", DbType.Int32, Val(ReturnBankID(Me.cboCaja.SelectedValue)), ParameterDirection.Input)
            'AddParameter("@strAccountNumber", DbType.String, ReturnAccountNumber(Me.cboCaja.SelectedValue), ParameterDirection.Input)
            'AddParameter("@datCierre", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.InputOutput)


            AddParameter("@TravelAgencyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@TreasuryAccountsID", DbType.Int32, CInt(Me.cboCaja.SelectedValue), ParameterDirection.Input)
            AddParameter("@datCierre", DbType.DateTime, New Date(2000, 1, 1), ParameterDirection.InputOutput)
            If objDatabase.ExecuteSP(objParameters) Then
                If Not IsDBNull(objParameters.Item(3).Value()) Then
                    Me.dteUltimoCierre.Value = objParameters.Item(3).Value()
                    Me.datFechon = objParameters.Item(3).Value()
                Else
                    Me.datFechon = New Date(2000, 1, 1)
                    Me.dteUltimoCierre.Value = New Date(2000, 1, 1)
                End If
            Else
                MsgBox("Error " & objDatabase.ErrorNumber.ToString & objDatabase.ErrorDescription)
            End If

            objDatabase = Nothing
        End Sub
    End Class
End Namespace

