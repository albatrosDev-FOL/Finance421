Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Accounting
    Public Class frmYearClose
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
        Friend WithEvents txtNumDocument As System.Windows.Forms.TextBox
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents Label10 As System.Windows.Forms.Label
        Friend WithEvents Label9 As System.Windows.Forms.Label
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboTransaction As System.Windows.Forms.ComboBox
        Friend WithEvents cboDocument As System.Windows.Forms.ComboBox
        Friend WithEvents dptDateD As System.Windows.Forms.DateTimePicker
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmYearClose))
            Me.grbCompany = New System.Windows.Forms.GroupBox()
            Me.dptDateD = New System.Windows.Forms.DateTimePicker()
            Me.txtNumDocument = New System.Windows.Forms.TextBox()
            Me.cboDocument = New System.Windows.Forms.ComboBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.cboTransaction = New System.Windows.Forms.ComboBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.dtpDate = New System.Windows.Forms.DateTimePicker()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cboCompany = New System.Windows.Forms.ComboBox()
            Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grbCompany.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
            Me.grbCompany.Controls.Add(Me.dptDateD)
            Me.grbCompany.Controls.Add(Me.txtNumDocument)
            Me.grbCompany.Controls.Add(Me.cboDocument)
            Me.grbCompany.Controls.Add(Me.Label5)
            Me.grbCompany.Controls.Add(Me.cboTransaction)
            Me.grbCompany.Controls.Add(Me.Label7)
            Me.grbCompany.Controls.Add(Me.Label10)
            Me.grbCompany.Controls.Add(Me.Label9)
            Me.grbCompany.Controls.Add(Me.lblInitial)
            Me.grbCompany.Controls.Add(Me.dtpDate)
            Me.grbCompany.Controls.Add(Me.Label1)
            Me.grbCompany.Controls.Add(Me.cboCompany)
            Me.grbCompany.Location = New System.Drawing.Point(3, 55)
            Me.grbCompany.Name = "grbCompany"
            Me.grbCompany.Size = New System.Drawing.Size(406, 183)
            Me.grbCompany.TabIndex = 0
            Me.grbCompany.TabStop = False
            '
            'dptDateD
            '
            Me.dptDateD.CustomFormat = "dd/MM/yyyy"
            Me.dptDateD.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dptDateD.Location = New System.Drawing.Point(135, 155)
            Me.dptDateD.Name = "dptDateD"
            Me.dptDateD.Size = New System.Drawing.Size(104, 20)
            Me.dptDateD.TabIndex = 5
            '
            'txtNumDocument
            '
            Me.txtNumDocument.Location = New System.Drawing.Point(135, 129)
            Me.txtNumDocument.Name = "txtNumDocument"
            Me.txtNumDocument.Size = New System.Drawing.Size(144, 20)
            Me.txtNumDocument.TabIndex = 4
            '
            'cboDocument
            '
            Me.cboDocument.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboDocument.DropDownWidth = 300
            Me.cboDocument.Location = New System.Drawing.Point(135, 102)
            Me.cboDocument.Name = "cboDocument"
            Me.cboDocument.Size = New System.Drawing.Size(144, 21)
            Me.cboDocument.TabIndex = 3
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(11, 78)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(70, 13)
            Me.Label5.TabIndex = 7
            Me.Label5.Text = "Comprobante"
            '
            'cboTransaction
            '
            Me.cboTransaction.DropDownWidth = 300
            Me.cboTransaction.Location = New System.Drawing.Point(135, 75)
            Me.cboTransaction.Name = "cboTransaction"
            Me.cboTransaction.Size = New System.Drawing.Size(144, 21)
            Me.cboTransaction.TabIndex = 2
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(11, 105)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(62, 13)
            Me.Label7.TabIndex = 9
            Me.Label7.Text = "Documento"
            '
            'Label10
            '
            Me.Label10.AutoSize = True
            Me.Label10.Location = New System.Drawing.Point(11, 131)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(44, 13)
            Me.Label10.TabIndex = 14
            Me.Label10.Text = "Número"
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Location = New System.Drawing.Point(11, 157)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(37, 13)
            Me.Label9.TabIndex = 12
            Me.Label9.Text = "Fecha"
            '
            'lblInitial
            '
            Me.lblInitial.AutoSize = True
            Me.lblInitial.Location = New System.Drawing.Point(11, 51)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(82, 13)
            Me.lblInitial.TabIndex = 6
            Me.lblInitial.Text = "Fecha de Cierre"
            '
            'dtpDate
            '
            Me.dtpDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDate.Location = New System.Drawing.Point(135, 49)
            Me.dtpDate.Name = "dtpDate"
            Me.dtpDate.Size = New System.Drawing.Size(104, 20)
            Me.dtpDate.TabIndex = 1
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(11, 25)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(101, 13)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Compañía Contable"
            '
            'cboCompany
            '
            Me.cboCompany.Location = New System.Drawing.Point(135, 22)
            Me.cboCompany.Name = "cboCompany"
            Me.cboCompany.Size = New System.Drawing.Size(265, 21)
            Me.cboCompany.TabIndex = 0
            '
            'cmdAceptar
            '
            Me.cmdAceptar.Location = New System.Drawing.Point(334, 244)
            Me.cmdAceptar.Name = "cmdAceptar"
            Me.cmdAceptar.Size = New System.Drawing.Size(75, 21)
            Me.cmdAceptar.TabIndex = 1
            Me.cmdAceptar.Text = "Procesar"
            '
            'frmYearClose
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.cmdAceptar)
            Me.Controls.Add(Me.grbCompany)
            Me.Name = "frmYearClose"
            Me.Size = New System.Drawing.Size(412, 269)
            Me.Controls.SetChildIndex(Me.grbCompany, 0)
            Me.Controls.SetChildIndex(Me.cmdAceptar, 0)
            Me.grbCompany.ResumeLayout(False)
            Me.grbCompany.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmYearClose_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

            ' fecha cierre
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

            Dim datCierre As New Date(intYear, intMonth, intDay)
            Me.dtpDate.Value = datCierre

            'combo de comprobantes
            Dim dsTransas As New DataSet
            Dim objTrans As New Transactions.clsTransaction
            objTrans.UdlFileName = gstrBackOfficeUDLName
            objTrans.TravelAgencyID = gintTravelAgencyID
            objTrans.Name = ""
            objTrans.Code = ""
            dsTransas = objTrans.List
            RemoveHandler cboTransaction.SelectedIndexChanged, AddressOf cboTransaction_SelectedIndexChanged
            Me.cboTransaction.DataSource = dsTransas.Tables(0)
            Me.cboTransaction.DisplayMember = "Name"
            Me.cboTransaction.ValueMember = "ID"
            Me.cboTransaction.SelectedValue = 0
            AddHandler cboTransaction.SelectedIndexChanged, AddressOf cboTransaction_SelectedIndexChanged
            dsTransas = Nothing
            objTrans = Nothing

            'cargamos  combo de documentos
            'gLoadComboBoxWithBasicTables("AccountingDocuments", Me.cboDocument)

        End Sub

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

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click
            Dim pasa As Boolean
            pasa = True

            If ClosingContable(Me.dptDateD.Value) = False Then
                MessageBox.Show("No se puede realizar el cierre ya hay cierre Contable", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                pasa = False
                Exit Sub
            End If

            If Me.cboTransaction.SelectedValue = Nothing Then
                MessageBox.Show("Debe seleccionar el comprobante", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.cboTransaction.Focus()
                pasa = False
                Exit Sub
            End If

            If Me.cboDocument.SelectedValue = Nothing Then
                MessageBox.Show("Debe seleccionar el documento", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.cboDocument.Focus()
                pasa = False
                Exit Sub
            End If

            If Len(Me.txtNumDocument.Text) = 0 Then
                MessageBox.Show("Debe digitar el número de documento", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.txtNumDocument.Focus()
                pasa = False
                Exit Sub
            End If

            If pasa Then
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_YearCloseC"
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@intCompanyID", DbType.Int32, Me.cboCompany.SelectedValue, ParameterDirection.Input)
                AddParameter("@datCierre", DbType.DateTime, Me.dtpDate.Value, ParameterDirection.Input)
                AddParameter("@datFecha", DbType.DateTime, Me.dptDateD.Value, ParameterDirection.Input)
                AddParameter("@intComprobante", DbType.Int32, Me.cboTransaction.SelectedValue, ParameterDirection.Input)
                AddParameter("@intDocumento", DbType.Int32, Me.cboDocument.SelectedValue, ParameterDirection.Input)
                AddParameter("@strDocumento", DbType.String, Me.txtNumDocument.Text, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then
                    MessageBox.Show("Cierre realizado con exito", _
                              "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

                Else

                    MsgBox("Error al generar el comprobante " & _
                           objDatabase.ErrorNumber.ToString & _
                           objDatabase.ErrorDescription)

                End If

                objDatabase = Nothing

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

        Private Sub cboTransaction_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboTransaction.SelectedIndexChanged
            If cboTransaction.SelectedIndex > -1 Then
                Call LoadAccDocByTrans()
            Else
                Me.cboTransaction.DataSource = Nothing
            End If
        End Sub

        Private Sub LoadAccDocByTrans()

            Dim dsDocuments As New DataSet
            Dim objDocuments As New AccountingDocuments.AccountingDocuments

            Try
                objDocuments.UdlFileName = gstrBackOfficeUDLName
                objDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
                objDocuments.TransactionID = cboTransaction.SelectedValue
                dsDocuments = objDocuments.List
                If dsDocuments.Tables(0).Rows.Count > 0 Then
                    Me.cboDocument.DataSource = dsDocuments.Tables(0)
                    Me.cboDocument.DisplayMember = "Name"
                    Me.cboDocument.ValueMember = "ID"
                Else
                    Me.cboDocument.DataSource = Nothing
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            Finally
                dsDocuments = Nothing
                objDocuments = Nothing
            End Try

        End Sub

    End Class

End Namespace
