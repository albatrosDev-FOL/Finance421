Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Accounting
    Public Class frmCalInflation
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
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents txtNumDocument As System.Windows.Forms.TextBox
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents Label10 As System.Windows.Forms.Label
        Friend WithEvents Label9 As System.Windows.Forms.Label
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboTransaction As System.Windows.Forms.ComboBox
        Friend WithEvents cboDocument As System.Windows.Forms.ComboBox
        Friend WithEvents dptDateD As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtPorcentaje As System.Windows.Forms.TextBox
        Friend WithEvents cboCostCenter As System.Windows.Forms.ComboBox
        Friend WithEvents Label12 As System.Windows.Forms.Label
        Friend WithEvents cboMes As System.Windows.Forms.ComboBox
        Friend WithEvents spAno As System.Windows.Forms.NumericUpDown
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCalInflation))
            Me.grbCompany = New System.Windows.Forms.GroupBox()
            Me.spAno = New System.Windows.Forms.NumericUpDown()
            Me.cboMes = New System.Windows.Forms.ComboBox()
            Me.Label12 = New IntegraMenuUserC.uscLabel()
            Me.cboCostCenter = New System.Windows.Forms.ComboBox()
            Me.txtPorcentaje = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.dptDateD = New System.Windows.Forms.DateTimePicker()
            Me.txtNumDocument = New System.Windows.Forms.TextBox()
            Me.cboDocument = New System.Windows.Forms.ComboBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.cboTransaction = New System.Windows.Forms.ComboBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cboCompany = New System.Windows.Forms.ComboBox()
            Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbCompany.SuspendLayout()
            CType(Me.spAno, System.ComponentModel.ISupportInitialize).BeginInit()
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
            Me.grbCompany.Controls.Add(Me.spAno)
            Me.grbCompany.Controls.Add(Me.cboMes)
            Me.grbCompany.Controls.Add(Me.Label12)
            Me.grbCompany.Controls.Add(Me.cboCostCenter)
            Me.grbCompany.Controls.Add(Me.txtPorcentaje)
            Me.grbCompany.Controls.Add(Me.Label2)
            Me.grbCompany.Controls.Add(Me.dptDateD)
            Me.grbCompany.Controls.Add(Me.txtNumDocument)
            Me.grbCompany.Controls.Add(Me.cboDocument)
            Me.grbCompany.Controls.Add(Me.Label5)
            Me.grbCompany.Controls.Add(Me.cboTransaction)
            Me.grbCompany.Controls.Add(Me.Label7)
            Me.grbCompany.Controls.Add(Me.Label10)
            Me.grbCompany.Controls.Add(Me.Label9)
            Me.grbCompany.Controls.Add(Me.lblInitial)
            Me.grbCompany.Controls.Add(Me.Label1)
            Me.grbCompany.Controls.Add(Me.cboCompany)
            Me.grbCompany.Location = New System.Drawing.Point(4, 72)
            Me.grbCompany.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbCompany.Name = "grbCompany"
            Me.grbCompany.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbCompany.Size = New System.Drawing.Size(573, 282)
            Me.grbCompany.TabIndex = 0
            Me.grbCompany.TabStop = False
            '
            'spAno
            '
            Me.spAno.Location = New System.Drawing.Point(232, 68)
            Me.spAno.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.spAno.Maximum = New Decimal(New Integer() {2020, 0, 0, 0})
            Me.spAno.Minimum = New Decimal(New Integer() {2004, 0, 0, 0})
            Me.spAno.Name = "spAno"
            Me.spAno.Size = New System.Drawing.Size(64, 23)
            Me.spAno.TabIndex = 3
            Me.spAno.Value = New Decimal(New Integer() {2004, 0, 0, 0})
            '
            'cboMes
            '
            Me.cboMes.DisplayMember = "1"
            Me.cboMes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboMes.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12"})
            Me.cboMes.Location = New System.Drawing.Point(171, 67)
            Me.cboMes.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboMes.Name = "cboMes"
            Me.cboMes.Size = New System.Drawing.Size(52, 25)
            Me.cboMes.TabIndex = 2
            '
            'Label12
            '
            Me.Label12.Location = New System.Drawing.Point(320, 251)
            Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label12.Name = "Label12"
            Me.Label12.Size = New System.Drawing.Size(96, 20)
            Me.Label12.TabIndex = 18
            Me.Label12.Text = "Centro Costo"
            '
            'cboCostCenter
            '
            Me.cboCostCenter.DropDownWidth = 300
            Me.cboCostCenter.Location = New System.Drawing.Point(416, 246)
            Me.cboCostCenter.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboCostCenter.Name = "cboCostCenter"
            Me.cboCostCenter.Size = New System.Drawing.Size(148, 25)
            Me.cboCostCenter.TabIndex = 9
            '
            'txtPorcentaje
            '
            Me.txtPorcentaje.Location = New System.Drawing.Point(171, 246)
            Me.txtPorcentaje.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtPorcentaje.Name = "txtPorcentaje"
            Me.txtPorcentaje.Size = New System.Drawing.Size(132, 23)
            Me.txtPorcentaje.TabIndex = 8
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(21, 246)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(133, 20)
            Me.Label2.TabIndex = 12
            Me.Label2.Text = "Porcentaje"
            '
            'dptDateD
            '
            Me.dptDateD.CustomFormat = "dd/MM/yyyy"
            Me.dptDateD.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dptDateD.Location = New System.Drawing.Point(171, 212)
            Me.dptDateD.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dptDateD.Name = "dptDateD"
            Me.dptDateD.Size = New System.Drawing.Size(137, 23)
            Me.dptDateD.TabIndex = 7
            '
            'txtNumDocument
            '
            Me.txtNumDocument.Location = New System.Drawing.Point(171, 178)
            Me.txtNumDocument.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtNumDocument.Name = "txtNumDocument"
            Me.txtNumDocument.Size = New System.Drawing.Size(191, 23)
            Me.txtNumDocument.TabIndex = 6
            '
            'cboDocument
            '
            Me.cboDocument.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboDocument.DropDownWidth = 300
            Me.cboDocument.Location = New System.Drawing.Point(171, 143)
            Me.cboDocument.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboDocument.Name = "cboDocument"
            Me.cboDocument.Size = New System.Drawing.Size(191, 25)
            Me.cboDocument.TabIndex = 5
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(21, 107)
            Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(107, 27)
            Me.Label5.TabIndex = 7
            Me.Label5.Text = "Comprobante"
            '
            'cboTransaction
            '
            Me.cboTransaction.DropDownWidth = 300
            Me.cboTransaction.Location = New System.Drawing.Point(171, 107)
            Me.cboTransaction.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboTransaction.Name = "cboTransaction"
            Me.cboTransaction.Size = New System.Drawing.Size(191, 25)
            Me.cboTransaction.TabIndex = 4
            '
            'Label7
            '
            Me.Label7.Location = New System.Drawing.Point(21, 143)
            Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(85, 27)
            Me.Label7.TabIndex = 9
            Me.Label7.Text = "Documento"
            '
            'Label10
            '
            Me.Label10.Location = New System.Drawing.Point(21, 178)
            Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(85, 27)
            Me.Label10.TabIndex = 11
            Me.Label10.Text = "Número"
            '
            'Label9
            '
            Me.Label9.Location = New System.Drawing.Point(21, 212)
            Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(160, 27)
            Me.Label9.TabIndex = 10
            Me.Label9.Text = "Fecha Comprobante"
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(21, 71)
            Me.lblInitial.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(139, 27)
            Me.lblInitial.TabIndex = 6
            Me.lblInitial.Text = "Mes/año a procesar"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(21, 31)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(139, 27)
            Me.Label1.TabIndex = 5
            Me.Label1.Text = "Compañía Contable"
            '
            'cboCompany
            '
            Me.cboCompany.Location = New System.Drawing.Point(171, 29)
            Me.cboCompany.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboCompany.Name = "cboCompany"
            Me.cboCompany.Size = New System.Drawing.Size(319, 25)
            Me.cboCompany.TabIndex = 1
            '
            'cmdAceptar
            '
            Me.cmdAceptar.Location = New System.Drawing.Point(477, 376)
            Me.cmdAceptar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdAceptar.Name = "cmdAceptar"
            Me.cmdAceptar.Size = New System.Drawing.Size(100, 27)
            Me.cmdAceptar.TabIndex = 1
            Me.cmdAceptar.Text = "Procesar"
            '
            'frmCalInflation
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.cmdAceptar)
            Me.Controls.Add(Me.grbCompany)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmCalInflation"
            Me.Size = New System.Drawing.Size(581, 425)
            Me.Controls.SetChildIndex(Me.grbCompany, 0)
            Me.Controls.SetChildIndex(Me.cmdAceptar, 0)
            Me.grbCompany.ResumeLayout(False)
            Me.grbCompany.PerformLayout()
            CType(Me.spAno, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmCalInflation_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            'frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            'frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            'frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            'frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            'frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'ultimo
            'frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False    'ultimo
            'frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            'frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            'frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            'frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            'combo de cencosto
            Dim dsCencos As New DataSet
            Dim objCos As New CostCenters.clsCostCenters
            objCos.UdlFileName = gstrBackOfficeUDLName
            objCos.TravelAgencyID = gintTravelAgencyID
            objCos.Name = ""
            objCos.Code = ""
            dsCencos = objCos.List
            Me.cboCostCenter.DataSource = dsCencos.Tables(0)
            Me.cboCostCenter.DisplayMember = "Name"
            Me.cboCostCenter.ValueMember = "ID"
            dsCencos = Nothing
            objCos = Nothing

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

            RemoveHandler cboMes.SelectedIndexChanged, AddressOf cboMes_SelectedIndexChanged
            Me.cboMes.SelectedIndex = intMonth - 1
            AddHandler cboMes.SelectedIndexChanged, AddressOf cboMes_SelectedIndexChanged

            RemoveHandler spAno.ValueChanged, AddressOf spAno_ValueChanged
            Me.spAno.Value = intYear
            AddHandler spAno.ValueChanged, AddressOf spAno_ValueChanged

            Me.TraePaag()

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

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

            Dim pasa As Boolean
            pasa = True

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

            If Val(Me.txtPorcentaje.Text) = 0 Then
                MessageBox.Show("Debe digitar el porcentaje", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.txtPorcentaje.Focus()
                pasa = False
                Exit Sub
            End If

            '''''''''''''''''''''''''
            Dim intDay As Integer
            Dim intMonth As Integer
            Dim intYear As Integer

            intDay = Me.dptDateD.Value.Day
            intMonth = Me.dptDateD.Value.Month
            intYear = Me.dptDateD.Value.Year

            Dim datCierre11 As New Date(intYear, intMonth, intDay)

            If datCierre11 <= Me.validaCierre Then
                MsgBox("Le fecha del comprobante es menor al último cierre ")
                Me.dptDateD.Focus()
                pasa = False
            End If

            '''''''''''''''''''''''''''''''''

            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation

            objDatabase1.SPName = "sp_ValInflation"
            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intCompanyID", DbType.Int32, Me.cboCompany.SelectedValue, ParameterDirection.Input)
            AddParameter("@datFecha", DbType.DateTime, Me.dptDateD.Value, ParameterDirection.Input)
            AddParameter("@intComprobante", DbType.Int32, Me.cboTransaction.SelectedValue, ParameterDirection.Input)
            AddParameter("@intDocumento", DbType.Int32, Me.cboDocument.SelectedValue, ParameterDirection.Input)
            AddParameter("@intSi", DbType.Int32, 0, ParameterDirection.InputOutput)

            If objDatabase1.ExecuteSP(objParameters) Then

                Dim val As Integer
                val = objParameters.Item(5).Value

                If val = 1 Then

                    If MessageBox.Show("Este comprobante ya fué contabilizado, desea contabilizar otra vez ?", _
                        "Contabilidad", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
                        pasa = False
                        RaiseEvent Desechar(Me.tagID)
                        Me.Dispose()
                    End If

                End If

            Else

                MsgBox("Error al generar el comprobante " & _
                       objDatabase1.ErrorNumber.ToString & _
                       objDatabase1.ErrorDescription)

            End If

            objDatabase1 = Nothing

            ''''''''''''''''''''''''''''''''''''''''
            If pasa Then

                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_CalInflation"
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intCompanyID", DbType.Int32, Me.cboCompany.SelectedValue, ParameterDirection.Input)
                AddParameter("@intYear", DbType.Int32, Me.spAno.Value, ParameterDirection.Input)
                AddParameter("@intMes", DbType.Int32, Me.cboMes.SelectedIndex + 1, ParameterDirection.Input)
                AddParameter("@datFecha", DbType.DateTime, Me.dptDateD.Value, ParameterDirection.Input)
                AddParameter("@intComprobante", DbType.Int32, Me.cboTransaction.SelectedValue, ParameterDirection.Input)
                AddParameter("@intDocumento", DbType.Int32, Me.cboDocument.SelectedValue, ParameterDirection.Input)
                AddParameter("@strDocumento", DbType.String, Me.txtNumDocument.Text, ParameterDirection.Input)
                AddParameter("@decPorcentaje", DbType.Decimal, val(Me.txtPorcentaje.Text), ParameterDirection.Input)
                AddParameter("@intCCosto", DbType.Int32, Me.cboCostCenter.SelectedValue, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    MessageBox.Show("Documento generado", _
                        "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Information)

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

        Private Sub TraePaag()

            objDatabase = New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetPorcentaje"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection
            AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@decPorcentaje", DbType.Decimal, 0.0, ParameterDirection.InputOutput)
            objParameters.Item(2).Precision = 18
            objParameters.Item(2).Scale = 4
            AddParameter("@intYear", DbType.Int32, Me.spAno.Value, ParameterDirection.Input)
            AddParameter("@intMes", DbType.Int32, Me.cboMes.SelectedIndex + 1, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Me.txtPorcentaje.Text = objParameters.Item(2).value()

            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If


        End Sub

        Private Sub cboMes_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboMes.SelectedIndexChanged

            'If Me.cboMes.SelectedValue Is Nothing Then
            'Else
            Me.TraePaag()
            'End If
        End Sub

        Private Sub spAno_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles spAno.ValueChanged

            'If Me.cboMes.SelectedValue Is Nothing Then
            'Else
            Me.TraePaag()
            'End If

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

