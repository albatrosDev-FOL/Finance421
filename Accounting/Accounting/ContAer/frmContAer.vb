Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Accounting
    Public Class frmContAer
        'Inherits IntegraMenuUserC.IntegraForm

        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)

        Private frmPrim As frmMain
        Private objParameters As Collection
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private validaCierre As Date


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
        Friend WithEvents txtNumDocument As System.Windows.Forms.TextBox
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents Label10 As System.Windows.Forms.Label
        Friend WithEvents Label9 As System.Windows.Forms.Label
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboTransaction As System.Windows.Forms.ComboBox
        Friend WithEvents cboDocument As System.Windows.Forms.ComboBox
        Friend WithEvents dptDateD As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents tt As System.Windows.Forms.GroupBox
        Friend WithEvents chkNacional As System.Windows.Forms.CheckBox
        Friend WithEvents chkInternacional As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents chkRInternacional As System.Windows.Forms.CheckBox
        Friend WithEvents chkRNacional As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmContAer))
        Me.grbCompany = New System.Windows.Forms.GroupBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chkRInternacional = New System.Windows.Forms.CheckBox()
        Me.chkRNacional = New System.Windows.Forms.CheckBox()
        Me.tt = New System.Windows.Forms.GroupBox()
        Me.chkInternacional = New System.Windows.Forms.CheckBox()
        Me.chkNacional = New System.Windows.Forms.CheckBox()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.dptDateD = New System.Windows.Forms.DateTimePicker()
        Me.txtNumDocument = New System.Windows.Forms.TextBox()
        Me.cboDocument = New System.Windows.Forms.ComboBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.cboTransaction = New System.Windows.Forms.ComboBox()
        Me.Label7 = New IntegraMenuUserC.uscLabel()
        Me.Label10 = New IntegraMenuUserC.uscLabel()
        Me.Label9 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cboCompany = New System.Windows.Forms.ComboBox()
        Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbCompany.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.tt.SuspendLayout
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
        Me.grbCompany.Controls.Add(Me.GroupBox1)
        Me.grbCompany.Controls.Add(Me.tt)
        Me.grbCompany.Controls.Add(Me.lblInitial)
        Me.grbCompany.Controls.Add(Me.lblFinal)
        Me.grbCompany.Controls.Add(Me.dtpFinalDate)
        Me.grbCompany.Controls.Add(Me.dtpInitialDate)
        Me.grbCompany.Controls.Add(Me.dptDateD)
        Me.grbCompany.Controls.Add(Me.txtNumDocument)
        Me.grbCompany.Controls.Add(Me.cboDocument)
        Me.grbCompany.Controls.Add(Me.Label5)
        Me.grbCompany.Controls.Add(Me.cboTransaction)
        Me.grbCompany.Controls.Add(Me.Label7)
        Me.grbCompany.Controls.Add(Me.Label10)
        Me.grbCompany.Controls.Add(Me.Label9)
        Me.grbCompany.Controls.Add(Me.Label1)
        Me.grbCompany.Controls.Add(Me.cboCompany)
        Me.grbCompany.Location = New System.Drawing.Point(4, 55)
        Me.grbCompany.Name = "grbCompany"
        Me.grbCompany.Size = New System.Drawing.Size(433, 285)
        Me.grbCompany.TabIndex = 0
        Me.grbCompany.TabStop = false
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkRInternacional)
        Me.GroupBox1.Controls.Add(Me.chkRNacional)
        Me.GroupBox1.Location = New System.Drawing.Point(160, 203)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(128, 67)
        Me.GroupBox1.TabIndex = 8
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Reembolsos"
        '
        'chkRInternacional
        '
        Me.chkRInternacional.AutoSize = true
        Me.chkRInternacional.Checked = true
        Me.chkRInternacional.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkRInternacional.Location = New System.Drawing.Point(16, 37)
        Me.chkRInternacional.Name = "chkRInternacional"
        Me.chkRInternacional.Size = New System.Drawing.Size(87, 17)
        Me.chkRInternacional.TabIndex = 1
        Me.chkRInternacional.Text = "Internacional"
        '
        'chkRNacional
        '
        Me.chkRNacional.AutoSize = true
        Me.chkRNacional.Checked = true
        Me.chkRNacional.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkRNacional.Location = New System.Drawing.Point(16, 15)
        Me.chkRNacional.Name = "chkRNacional"
        Me.chkRNacional.Size = New System.Drawing.Size(68, 17)
        Me.chkRNacional.TabIndex = 0
        Me.chkRNacional.Text = "Nacional"
        '
        'tt
        '
        Me.tt.Controls.Add(Me.chkInternacional)
        Me.tt.Controls.Add(Me.chkNacional)
        Me.tt.Location = New System.Drawing.Point(15, 203)
        Me.tt.Name = "tt"
        Me.tt.Size = New System.Drawing.Size(128, 67)
        Me.tt.TabIndex = 7
        Me.tt.TabStop = false
        Me.tt.Text = "Ventas"
        '
        'chkInternacional
        '
        Me.chkInternacional.AutoSize = true
        Me.chkInternacional.Checked = true
        Me.chkInternacional.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkInternacional.Location = New System.Drawing.Point(16, 37)
        Me.chkInternacional.Name = "chkInternacional"
        Me.chkInternacional.Size = New System.Drawing.Size(87, 17)
        Me.chkInternacional.TabIndex = 1
        Me.chkInternacional.Text = "Internacional"
        '
        'chkNacional
        '
        Me.chkNacional.AutoSize = true
        Me.chkNacional.Checked = true
        Me.chkNacional.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkNacional.Location = New System.Drawing.Point(16, 15)
        Me.chkNacional.Name = "chkNacional"
        Me.chkNacional.Size = New System.Drawing.Size(68, 17)
        Me.chkNacional.TabIndex = 0
        Me.chkNacional.Text = "Nacional"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(12, 46)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(38, 13)
        Me.lblInitial.TabIndex = 22
        Me.lblInitial.Text = "Desde"
        '
        'lblFinal
        '
        Me.lblFinal.Location = New System.Drawing.Point(272, 46)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(40, 21)
        Me.lblFinal.TabIndex = 21
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(328, 46)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(88, 20)
        Me.dtpFinalDate.TabIndex = 2
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(160, 46)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
        Me.dtpInitialDate.TabIndex = 1
        '
        'dptDateD
        '
        Me.dptDateD.CustomFormat = "dd/MM/yyyy"
        Me.dptDateD.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dptDateD.Location = New System.Drawing.Point(160, 152)
        Me.dptDateD.Name = "dptDateD"
        Me.dptDateD.Size = New System.Drawing.Size(104, 20)
        Me.dptDateD.TabIndex = 6
        '
        'txtNumDocument
        '
        Me.txtNumDocument.Location = New System.Drawing.Point(160, 126)
        Me.txtNumDocument.MaxLength = 10
        Me.txtNumDocument.Name = "txtNumDocument"
        Me.txtNumDocument.Size = New System.Drawing.Size(256, 20)
        Me.txtNumDocument.TabIndex = 5
        '
        'cboDocument
        '
        Me.cboDocument.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDocument.DropDownWidth = 300
        Me.cboDocument.Location = New System.Drawing.Point(160, 99)
        Me.cboDocument.Name = "cboDocument"
        Me.cboDocument.Size = New System.Drawing.Size(256, 21)
        Me.cboDocument.TabIndex = 4
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(12, 72)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(70, 13)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "Comprobante"
        '
        'cboTransaction
        '
        Me.cboTransaction.DropDownWidth = 300
        Me.cboTransaction.Location = New System.Drawing.Point(160, 72)
        Me.cboTransaction.Name = "cboTransaction"
        Me.cboTransaction.Size = New System.Drawing.Size(256, 21)
        Me.cboTransaction.TabIndex = 3
        '
        'Label7
        '
        Me.Label7.AutoSize = true
        Me.Label7.Location = New System.Drawing.Point(12, 99)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(62, 13)
        Me.Label7.TabIndex = 9
        Me.Label7.Text = "Documento"
        '
        'Label10
        '
        Me.Label10.AutoSize = true
        Me.Label10.Location = New System.Drawing.Point(12, 126)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(44, 13)
        Me.Label10.TabIndex = 14
        Me.Label10.Text = "Número"
        '
        'Label9
        '
        Me.Label9.AutoSize = true
        Me.Label9.Location = New System.Drawing.Point(12, 152)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(103, 13)
        Me.Label9.TabIndex = 12
        Me.Label9.Text = "Fecha Comprobante"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(12, 21)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(101, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Compañía Contable"
        '
        'cboCompany
        '
        Me.cboCompany.Location = New System.Drawing.Point(160, 19)
        Me.cboCompany.Name = "cboCompany"
        Me.cboCompany.Size = New System.Drawing.Size(256, 21)
        Me.cboCompany.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Location = New System.Drawing.Point(309, 346)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(75, 21)
        Me.cmdAceptar.TabIndex = 1
        Me.cmdAceptar.Text = "Procesar"
        '
        'frmContAer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.cmdAceptar)
        Me.Controls.Add(Me.grbCompany)
        Me.Name = "frmContAer"
        Me.Size = New System.Drawing.Size(452, 370)
        Me.Controls.SetChildIndex(Me.grbCompany, 0)
        Me.Controls.SetChildIndex(Me.cmdAceptar, 0)
        Me.grbCompany.ResumeLayout(false)
        Me.grbCompany.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.tt.ResumeLayout(false)
        Me.tt.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmContAer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            validaCierre = New Date(intYear, intMonth, intDay)
            objDateOfClosing = Nothing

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

            If validaCierre >= Me.dptDateD.Value Then
                MessageBox.Show("La fecha del comprobante es menor al último cierre", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.dptDateD.Focus()
                Exit Sub
            End If

            If ClosingContable(Me.dptDateD.Value) = False Then
                MessageBox.Show("No se puede generar el comprobante hay cierre Contable", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If Me.cboTransaction.SelectedValue = Nothing Then
                MessageBox.Show("Debe seleccionar el comprobante", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.cboTransaction.Focus()
                Exit Sub
            End If

            If Me.cboDocument.SelectedValue = Nothing Then
                MessageBox.Show("Debe seleccionar el documento", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.cboDocument.Focus()
                Exit Sub
            End If

            If Len(Me.txtNumDocument.Text) = 0 Then
                MessageBox.Show("Debe digitar el número de documento", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.txtNumDocument.Focus()
                Exit Sub
            End If

            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation

            objDatabase1.SPName = "sp_ValConReport"
            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intCompanyID", DbType.Int32, Me.cboCompany.SelectedValue, ParameterDirection.Input)
            AddParameter("@datFecha", DbType.DateTime, Me.dptDateD.Value, ParameterDirection.Input)
            AddParameter("@intComprobante", DbType.Int32, Me.cboTransaction.SelectedValue, ParameterDirection.Input)
            AddParameter("@intDocumento", DbType.Int32, Me.cboDocument.SelectedValue, ParameterDirection.Input)
            AddParameter("@strDocumento", DbType.String, Me.txtNumDocument.Text, ParameterDirection.Input)
            AddParameter("@intSi", DbType.Int32, 0, ParameterDirection.InputOutput)

            If objDatabase1.ExecuteSP(objParameters) Then

                Dim val As Integer
                val = objParameters.Item(6).Value

                If val = 1 Then

                    If MessageBox.Show("Ya hay reportes contabilizados en este período, desea continuar ?", _
                        "Contabilidad", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then

                        Exit Sub
                        RaiseEvent Desechar(Me.tagID)
                        Me.Dispose()
                    End If
                End If
            Else

                MsgBox("Error al validar el comprobante " & _
                       objDatabase1.ErrorNumber.ToString & _
                       objDatabase1.ErrorDescription)

            End If

            objDatabase1 = Nothing


            Dim vNac As Integer = 0
            If Me.chkNacional.Checked Then
                vNac = 1
            End If

            Dim rNac As Integer = 0
            If Me.chkRNacional.Checked Then
                rNac = 1
            End If


            Dim vInt As Integer = 0
            If Me.chkInternacional.Checked Then
                vInt = 1
            End If

            Dim rInt As Integer = 0
            If Me.chkRInternacional.Checked Then
                rInt = 1
            End If

            ''''''''''''''''''''''''''''''''''''''''
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_ContAer"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intCompanyID", DbType.Int32, Me.cboCompany.SelectedValue, ParameterDirection.Input)
            AddParameter("@datFecha", DbType.DateTime, Me.dptDateD.Value, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@intComprobante", DbType.Int32, Me.cboTransaction.SelectedValue, ParameterDirection.Input)
            AddParameter("@intDocumento", DbType.Int32, Me.cboDocument.SelectedValue, ParameterDirection.Input)
            AddParameter("@strDocumento", DbType.String, Me.txtNumDocument.Text, ParameterDirection.Input)
            AddParameter("@vNac", DbType.Int32, vNac, ParameterDirection.Input)
            AddParameter("@vInt", DbType.Int32, vInt, ParameterDirection.Input)
            AddParameter("@rNac", DbType.Int32, rNac, ParameterDirection.Input)
            AddParameter("@rInt", DbType.Int32, rInt, ParameterDirection.Input)
            AddParameter("@intSI", DbType.Int32, 0, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                If objParameters.Item(13).Value = 1 Then

                    MessageBox.Show("Documento descuadrado", _
                        "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Else

                    MessageBox.Show("Documento generado", _
                        "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Dim objAuditoria As LogAuditoria.clsLog
                    Dim objParameter As SqlClient.SqlParameter

                    objAuditoria = New LogAuditoria.clsLog

                    objParameter = objParameters.Item(objParameters.Count)

                    objAuditoria.DocumentValue = Me.txtNumDocument.Text
                    objAuditoria.TypeCode = 183
                    objAuditoria.User = gstrUsuario

                    objAuditoria.UdlFileName = gstrBackOfficeUDLName
                    objAuditoria.Save()

                    objAuditoria = Nothing

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()


                End If

            Else

                MsgBox("Error al generar el comprobante " & _
                       objDatabase.ErrorNumber.ToString & _
                       objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing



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
