Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Accounting
    Public Class frmPeriodClose
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)
        Private frmPrim As frmMain
        Private objParameters As Collection
        Private objDatabase As DataBaseCompV2.clsDbOperation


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
        Friend WithEvents cboCompany As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents dtpDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkRevertir As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPeriodClose))
        Me.grbCompany = New System.Windows.Forms.GroupBox()
        Me.chkRevertir = New System.Windows.Forms.CheckBox()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.dtpDate = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cboCompany = New System.Windows.Forms.ComboBox()
        Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbCompany.SuspendLayout
        Me.SuspendLayout
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"),System.Windows.Forms.ImageListStreamer)
        Me.imageList1.Images.SetKeyName(0, "add.png")
        Me.imageList1.Images.SetKeyName(1, "back.png")
        Me.imageList1.Images.SetKeyName(2, "cancel.png")
        Me.imageList1.Images.SetKeyName(3, "delete.png")
        Me.imageList1.Images.SetKeyName(4, "edit.png")
        Me.imageList1.Images.SetKeyName(5, "i.png")
        Me.imageList1.Images.SetKeyName(6, "next.png")
        Me.imageList1.Images.SetKeyName(7, "play.png")
        Me.imageList1.Images.SetKeyName(8, "save.png")
        Me.imageList1.Images.SetKeyName(9, "search.png")
        Me.imageList1.Images.SetKeyName(10, "settings.png")
        '
        'grbCompany
        '
        Me.grbCompany.Controls.Add(Me.chkRevertir)
        Me.grbCompany.Controls.Add(Me.lblInitial)
        Me.grbCompany.Controls.Add(Me.dtpDate)
        Me.grbCompany.Controls.Add(Me.Label1)
        Me.grbCompany.Controls.Add(Me.cboCompany)
        Me.grbCompany.Location = New System.Drawing.Point(3, 56)
        Me.grbCompany.Name = "grbCompany"
        Me.grbCompany.Size = New System.Drawing.Size(415, 111)
        Me.grbCompany.TabIndex = 0
        Me.grbCompany.TabStop = false
        '
        'chkRevertir
        '
        Me.chkRevertir.Location = New System.Drawing.Point(21, 79)
        Me.chkRevertir.Name = "chkRevertir"
        Me.chkRevertir.Size = New System.Drawing.Size(136, 22)
        Me.chkRevertir.TabIndex = 2
        Me.chkRevertir.Text = "Revertir último cierre"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(6, 52)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(82, 13)
        Me.lblInitial.TabIndex = 6
        Me.lblInitial.Text = "Fecha de Cierre"
        '
        'dtpDate
        '
        Me.dtpDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDate.Location = New System.Drawing.Point(179, 46)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(107, 20)
        Me.dtpDate.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(6, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(101, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Compañía Contable"
        '
        'cboCompany
        '
        Me.cboCompany.Location = New System.Drawing.Point(179, 22)
        Me.cboCompany.Name = "cboCompany"
        Me.cboCompany.Size = New System.Drawing.Size(228, 21)
        Me.cboCompany.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Location = New System.Drawing.Point(343, 173)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(75, 21)
        Me.cmdAceptar.TabIndex = 1
        Me.cmdAceptar.Text = "Procesar"
        '
        'frmPeriodClose
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.cmdAceptar)
        Me.Controls.Add(Me.grbCompany)
        Me.Name = "frmPeriodClose"
        Me.Size = New System.Drawing.Size(421, 197)
        Me.Controls.SetChildIndex(Me.grbCompany, 0)
        Me.Controls.SetChildIndex(Me.cmdAceptar, 0)
        Me.grbCompany.ResumeLayout(false)
        Me.grbCompany.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmPeriodClose_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            Dim dsCompany As New DataSet
            Dim tblCompany As New DataTable("Company")
            tblCompany.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblCompany.Columns.Add("Name", System.Type.GetType("System.String"))
            tblCompany.Columns.Add("Nit", System.Type.GetType("System.String"))
            dsCompany.Tables.Add(tblCompany)

            Dim n As Integer
            Dim nitem As Integer
            For n = 1 To gcolTravelAgencyBranches.Count

                nitem = gcolTravelAgencyBranches.Item(n).ID
                Dim drNewRow As DataRow = dsCompany.Tables("Company").NewRow

                objDatabase = New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetCompany"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection
                AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intCompanyID", DbType.Int32, 0, ParameterDirection.InputOutput)
                AddParameter("@strCompanyName", DbType.String, "0", ParameterDirection.InputOutput)
                objParameters.Item(3).Size = 100
                AddParameter("@strCompanyNIT", DbType.String, "0", ParameterDirection.InputOutput)
                objParameters.Item(4).Size = 100
                AddParameter("@intTravelAgencyBranchID", DbType.Int32, nitem, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    '''''''''''''''''''''''''''''''''''''
                    'revisar que el id no este ya incluido
                    Dim workRow() As DataRow

                    workRow = dsCompany.Tables("Company").Select("ID='" & _
                        objParameters.Item(2).value & "'")


                    If workRow.GetLength(0) = 0 And objParameters.Item(2).value <> 99999 Then

                        drNewRow("ID") = objParameters.Item(2).value
                        drNewRow("Name") = objParameters.Item(3).value
                        drNewRow("Nit") = objParameters.Item(4).value
                        dsCompany.Tables("Company").Rows.Add(drNewRow)

                    End If
                    workRow = Nothing
                    ''''''''''''''''''''''''''''''''''''''''''''''''''

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If

                objDatabase = Nothing

            Next

            Me.cboCompany.DataSource = dsCompany.Tables(0)
            Me.cboCompany.DisplayMember = "Name"
            Me.cboCompany.ValueMember = "ID"


        End Sub

        Public Function ValidatePeriodClosing(ByVal closingDate As DateTime, ByRef message As String) As Boolean
            Dim validClosingDate As Boolean = True
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.SPName = "SP_ValidateClosingPeriod"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection
            AddParameter("@ClosingDate", DbType.DateTime, closingDate, ParameterDirection.Input)
            Dim dsClosingDate As DataSet = New DataSet()
            If objDatabase.ExecuteSP(objParameters) Then
                dsClosingDate = objDatabase.Dataset
                If dsClosingDate.Tables(0).Rows(0)("Validation").ToString() = "1" Then
                    validClosingDate = True
                Else
                    validClosingDate = False
                    message = dsClosingDate.Tables(0).Rows(0)("Message").ToString()
                End If
            End If
            objDatabase = Nothing
            Return validClosingDate
        End Function

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click
            Dim Result As Windows.Forms.DialogResult
            Dim message As String = ""
            If ValidatePeriodClosing(Me.dtpDate.Value, message) Then


                Result = MessageBox.Show("Antes de realizar Cierre Contable, el usuario debe asegurarse que todos los usuarios se encuentran fuera del sistema FINANCE. ¿Desea Continuar?", "Facturacion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                If Result = DialogResult.Yes Then
                    If Me.chkRevertir.Checked Then  ' revertir


                        Dim objDatabase As New DataBaseCompV2.clsDbOperation

                        objDatabase.SPName = "sp_UndoPeriodClose"
                        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                        objParameters = New Collection
                        AddParameter("@intCompanyID", DbType.Int32, Me.cboCompany.SelectedValue, ParameterDirection.Input)
                        AddParameter("@datCierre", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.Input)

                        If objDatabase.ExecuteSP(objParameters) Then

                            Dim objAuditoria As New LogAuditoria.clsLog
                            objAuditoria.UdlFileName = gstrBackOfficeUDLName
                            objAuditoria.DocumentValue = Me.dtpDate.Value
                            'Se cambia para seguridad
                            objAuditoria.TypeCode = 181
                            objAuditoria.User = gstrUsuario
                            objAuditoria.Save()

                            MessageBox.Show("Cierre realizado con exito",
                                      "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                            RaiseEvent Desechar(Me.tagID)
                            Me.Dispose()
                        Else
                            MsgBox("Error al generar el cierre " &
                                   objDatabase.ErrorNumber.ToString &
                                   objDatabase.ErrorDescription)

                        End If

                        objDatabase = Nothing

                    Else    ' cerrar

                        Dim objDateOfClosing As New CountableMovement.clDateOfClosing
                        objDateOfClosing.udlFile = gstrBackOfficeUDLName
                        objDateOfClosing.CompanyID = gintCompanyID

                        Dim intDay As Integer
                        Dim intMonth As Integer
                        Dim intYear As Integer

                        objDateOfClosing.Load()
                        intDay = objDateOfClosing.Day
                        intMonth = objDateOfClosing.Month
                        intYear = objDateOfClosing.Year
                        objDateOfClosing = Nothing

                        ' validar que la fecha sea anterior
                        Dim datCierre As New Date(intYear, intMonth, intDay)

                        Dim pasa As Boolean
                        pasa = True

                        If Me.dtpDate.Value <= datCierre Then
                            MsgBox("La fecha de cierre debe ser mayor a " &
                                Trim(Str(intDay)) & "/" & Trim(Str(intMonth)) & "/" & Str(intYear))
                            Me.dtpDate.Focus()
                            pasa = False
                        End If

                        If pasa Then

                            Dim objDatabase As New DataBaseCompV2.clsDbOperation

                            objDatabase.SPName = "sp_PeriodClose"
                            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                            objParameters = New Collection

                            AddParameter("@intCompanyID", DbType.Int32, Me.cboCompany.SelectedValue, ParameterDirection.Input)
                            AddParameter("@datCierre", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.Input)

                            If objDatabase.ExecuteSP(objParameters) Then

                                MsgBox("Proceso terminado ")
                                RaiseEvent Desechar(Me.tagID)
                                Me.Dispose()

                            Else

                                MsgBox("Error al generar el cierre " &
                                       objDatabase.ErrorNumber.ToString &
                                       objDatabase.ErrorDescription)

                            End If

                            objDatabase = Nothing

                        End If

                    End If
                Else
                    Exit Sub
                End If

            Else
                MessageBox.Show(message, "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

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

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    ' despues quitar
                    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
                    ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True    'salvar
                    ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True    'deshacer
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True    'eliminar

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub chkRevertir_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkRevertir.CheckedChanged

            If Me.chkRevertir.Checked Then

                ' fecha cierre
                Dim objDateOfClosing As New CountableMovement.clDateOfClosing
                objDateOfClosing.udlFile = gstrBackOfficeUDLName
                objDateOfClosing.CompanyID = Me.cboCompany.SelectedValue

                Dim intDay As Integer
                Dim intMonth As Integer
                Dim intYear As Integer

                objDateOfClosing.Load()
                intDay = objDateOfClosing.Day
                intMonth = objDateOfClosing.Month
                intYear = objDateOfClosing.Year
                objDateOfClosing = Nothing

                Dim datCierre As New Date(intYear, intMonth, intDay)
                Me.dtpDate.Value = datCierre

                Me.cboCompany.Enabled = False
                Me.dtpDate.Enabled = False

                ''''''''''
                Dim datInicial As Date

                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_GetMinPeriodClose"
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection
                AddParameter("@intCompanyID", DbType.Int32, Me.cboCompany.SelectedValue, ParameterDirection.Input)
                AddParameter("@datCierre", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.InputOutput)


                If objDatabase.ExecuteSP(objParameters) Then

                    datInicial = objParameters.Item(2).Value()

                Else

                    MsgBox("Error " & _
                           objDatabase.ErrorNumber.ToString & _
                           objDatabase.ErrorDescription)

                End If
                '' Se adiciona para que escriba en el LOG esta transaccion (181) . Ing. Elkin Ramirez

                objDatabase = Nothing


                If datInicial = Me.dtpDate.Value Then

                    MsgBox("Atención no es posible eliminar el primer cierre o saldos iniciales", MsgBoxStyle.Information)
                    Me.cmdAceptar.Enabled = False

                Else
                    Me.cmdAceptar.Enabled = True
                End If

                '''''''''''''''''''''

            Else

                Me.cmdAceptar.Enabled = True
                Me.cboCompany.Enabled = True
                Me.dtpDate.Enabled = True

            End If
        End Sub
    End Class

End Namespace
