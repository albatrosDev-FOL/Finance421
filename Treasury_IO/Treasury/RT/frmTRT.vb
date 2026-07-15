Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmTRT
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Private frmPrim As frmMain
        Private objParameters As Collection
        Private objAccount As Accounts.clsAccounts
        Private mintAccId As Integer
        Private mblnActiva As Boolean = True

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
        Friend WithEvents cmdAccept As System.Windows.Forms.Button
        Friend WithEvents cboAereo As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents optNacional As System.Windows.Forms.RadioButton
        Friend WithEvents optInternacional As System.Windows.Forms.RadioButton
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents cboCaja As System.Windows.Forms.ComboBox
        Friend WithEvents txtDocumento As System.Windows.Forms.TextBox
        Friend WithEvents txtValor As System.Windows.Forms.TextBox
        Friend WithEvents optCuenta As System.Windows.Forms.RadioButton
        Friend WithEvents grCuenta As System.Windows.Forms.GroupBox
        Friend WithEvents cmdFindAccount As System.Windows.Forms.Button
        Friend WithEvents txtAuxiliar As System.Windows.Forms.TextBox
        Friend WithEvents txtSub As System.Windows.Forms.TextBox
        Friend WithEvents txtGreater As System.Windows.Forms.TextBox
        Friend WithEvents txtGoup As System.Windows.Forms.TextBox
        Friend WithEvents txtClass As System.Windows.Forms.TextBox
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents lblAccountName As System.Windows.Forms.Label
        Friend WithEvents cboCostCenter As System.Windows.Forms.ComboBox
        Friend WithEvents Label12 As System.Windows.Forms.Label
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents txtIata As System.Windows.Forms.TextBox
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents dtFechaReporte As System.Windows.Forms.DateTimePicker
        Friend WithEvents dteFechaEgreso As System.Windows.Forms.DateTimePicker
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTRT))
            Me.grbtTransaction = New System.Windows.Forms.GroupBox()
            Me.dtFechaReporte = New System.Windows.Forms.DateTimePicker()
            Me.Label7 = New System.Windows.Forms.Label()
            Me.Label6 = New System.Windows.Forms.Label()
            Me.txtIata = New System.Windows.Forms.TextBox()
            Me.grCuenta = New System.Windows.Forms.GroupBox()
            Me.cboCostCenter = New System.Windows.Forms.ComboBox()
            Me.Label12 = New System.Windows.Forms.Label()
            Me.lblAccountName = New System.Windows.Forms.Label()
            Me.cmdFindAccount = New System.Windows.Forms.Button()
            Me.txtAuxiliar = New System.Windows.Forms.TextBox()
            Me.txtSub = New System.Windows.Forms.TextBox()
            Me.txtGreater = New System.Windows.Forms.TextBox()
            Me.txtGoup = New System.Windows.Forms.TextBox()
            Me.txtClass = New System.Windows.Forms.TextBox()
            Me.Label8 = New System.Windows.Forms.Label()
            Me.dteFechaEgreso = New System.Windows.Forms.DateTimePicker()
            Me.txtValor = New System.Windows.Forms.TextBox()
            Me.txtDocumento = New System.Windows.Forms.TextBox()
            Me.Label4 = New System.Windows.Forms.Label()
            Me.Label3 = New System.Windows.Forms.Label()
            Me.Label2 = New System.Windows.Forms.Label()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.optCuenta = New System.Windows.Forms.RadioButton()
            Me.optInternacional = New System.Windows.Forms.RadioButton()
            Me.optNacional = New System.Windows.Forms.RadioButton()
            Me.cboCaja = New System.Windows.Forms.ComboBox()
            Me.Label1 = New System.Windows.Forms.Label()
            Me.Label5 = New System.Windows.Forms.Label()
            Me.cboAereo = New System.Windows.Forms.ComboBox()
            Me.cmdAccept = New System.Windows.Forms.Button()
            Me.grbtTransaction.SuspendLayout()
            Me.grCuenta.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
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
            'grbtTransaction
            '
            Me.grbtTransaction.Controls.Add(Me.dtFechaReporte)
            Me.grbtTransaction.Controls.Add(Me.Label7)
            Me.grbtTransaction.Controls.Add(Me.Label6)
            Me.grbtTransaction.Controls.Add(Me.txtIata)
            Me.grbtTransaction.Controls.Add(Me.grCuenta)
            Me.grbtTransaction.Controls.Add(Me.dteFechaEgreso)
            Me.grbtTransaction.Controls.Add(Me.txtValor)
            Me.grbtTransaction.Controls.Add(Me.txtDocumento)
            Me.grbtTransaction.Controls.Add(Me.Label4)
            Me.grbtTransaction.Controls.Add(Me.Label3)
            Me.grbtTransaction.Controls.Add(Me.Label2)
            Me.grbtTransaction.Controls.Add(Me.GroupBox1)
            Me.grbtTransaction.Controls.Add(Me.cboCaja)
            Me.grbtTransaction.Controls.Add(Me.Label1)
            Me.grbtTransaction.Controls.Add(Me.Label5)
            Me.grbtTransaction.Controls.Add(Me.cboAereo)
            Me.grbtTransaction.Location = New System.Drawing.Point(3, 56)
            Me.grbtTransaction.Name = "grbtTransaction"
            Me.grbtTransaction.Size = New System.Drawing.Size(437, 265)
            Me.grbtTransaction.TabIndex = 1
            Me.grbtTransaction.TabStop = False
            '
            'dtFechaReporte
            '
            Me.dtFechaReporte.CustomFormat = "dd/MM/yyyy"
            Me.dtFechaReporte.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtFechaReporte.Location = New System.Drawing.Point(328, 239)
            Me.dtFechaReporte.Name = "dtFechaReporte"
            Me.dtFechaReporte.Size = New System.Drawing.Size(104, 20)
            Me.dtFechaReporte.TabIndex = 35
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(240, 245)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(78, 13)
            Me.Label7.TabIndex = 34
            Me.Label7.Text = "Fecha Reporte"
            '
            'Label6
            '
            Me.Label6.Location = New System.Drawing.Point(16, 163)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(72, 15)
            Me.Label6.TabIndex = 33
            Me.Label6.Text = "Código IATA"
            '
            'txtIata
            '
            Me.txtIata.Location = New System.Drawing.Point(96, 160)
            Me.txtIata.Name = "txtIata"
            Me.txtIata.Size = New System.Drawing.Size(120, 20)
            Me.txtIata.TabIndex = 32
            '
            'grCuenta
            '
            Me.grCuenta.Controls.Add(Me.cboCostCenter)
            Me.grCuenta.Controls.Add(Me.Label12)
            Me.grCuenta.Controls.Add(Me.lblAccountName)
            Me.grCuenta.Controls.Add(Me.cmdFindAccount)
            Me.grCuenta.Controls.Add(Me.txtAuxiliar)
            Me.grCuenta.Controls.Add(Me.txtSub)
            Me.grCuenta.Controls.Add(Me.txtGreater)
            Me.grCuenta.Controls.Add(Me.txtGoup)
            Me.grCuenta.Controls.Add(Me.txtClass)
            Me.grCuenta.Controls.Add(Me.Label8)
            Me.grCuenta.Enabled = False
            Me.grCuenta.Location = New System.Drawing.Point(6, 75)
            Me.grCuenta.Name = "grCuenta"
            Me.grCuenta.Size = New System.Drawing.Size(426, 72)
            Me.grCuenta.TabIndex = 12
            Me.grCuenta.TabStop = False
            '
            'cboCostCenter
            '
            Me.cboCostCenter.DropDownWidth = 300
            Me.cboCostCenter.Enabled = False
            Me.cboCostCenter.Location = New System.Drawing.Point(84, 43)
            Me.cboCostCenter.Name = "cboCostCenter"
            Me.cboCostCenter.Size = New System.Drawing.Size(241, 21)
            Me.cboCostCenter.TabIndex = 29
            '
            'Label12
            '
            Me.Label12.Location = New System.Drawing.Point(10, 46)
            Me.Label12.Name = "Label12"
            Me.Label12.Size = New System.Drawing.Size(72, 15)
            Me.Label12.TabIndex = 28
            Me.Label12.Text = "Centro Costo"
            '
            'lblAccountName
            '
            Me.lblAccountName.AutoSize = True
            Me.lblAccountName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAccountName.Location = New System.Drawing.Point(16, 37)
            Me.lblAccountName.Name = "lblAccountName"
            Me.lblAccountName.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName.TabIndex = 27
            '
            'cmdFindAccount
            '
            Me.cmdFindAccount.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount.Location = New System.Drawing.Point(298, 16)
            Me.cmdFindAccount.Name = "cmdFindAccount"
            Me.cmdFindAccount.Size = New System.Drawing.Size(27, 21)
            Me.cmdFindAccount.TabIndex = 13
            Me.cmdFindAccount.Text = "..."
            '
            'txtAuxiliar
            '
            Me.txtAuxiliar.Location = New System.Drawing.Point(164, 17)
            Me.txtAuxiliar.Name = "txtAuxiliar"
            Me.txtAuxiliar.Size = New System.Drawing.Size(128, 20)
            Me.txtAuxiliar.TabIndex = 12
            '
            'txtSub
            '
            Me.txtSub.Location = New System.Drawing.Point(140, 17)
            Me.txtSub.Name = "txtSub"
            Me.txtSub.Size = New System.Drawing.Size(24, 20)
            Me.txtSub.TabIndex = 11
            '
            'txtGreater
            '
            Me.txtGreater.Location = New System.Drawing.Point(116, 17)
            Me.txtGreater.Name = "txtGreater"
            Me.txtGreater.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater.TabIndex = 10
            '
            'txtGoup
            '
            Me.txtGoup.Location = New System.Drawing.Point(100, 17)
            Me.txtGoup.Name = "txtGoup"
            Me.txtGoup.Size = New System.Drawing.Size(16, 20)
            Me.txtGoup.TabIndex = 9
            '
            'txtClass
            '
            Me.txtClass.Location = New System.Drawing.Point(84, 17)
            Me.txtClass.Name = "txtClass"
            Me.txtClass.Size = New System.Drawing.Size(16, 20)
            Me.txtClass.TabIndex = 8
            '
            'Label8
            '
            Me.Label8.Location = New System.Drawing.Point(10, 20)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(48, 21)
            Me.Label8.TabIndex = 7
            Me.Label8.Text = "Cuenta"
            '
            'dteFechaEgreso
            '
            Me.dteFechaEgreso.CustomFormat = "dd/MM/yyyy"
            Me.dteFechaEgreso.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dteFechaEgreso.Location = New System.Drawing.Point(328, 213)
            Me.dteFechaEgreso.Name = "dteFechaEgreso"
            Me.dteFechaEgreso.Size = New System.Drawing.Size(104, 20)
            Me.dteFechaEgreso.TabIndex = 5
            '
            'txtValor
            '
            Me.txtValor.Location = New System.Drawing.Point(94, 239)
            Me.txtValor.Name = "txtValor"
            Me.txtValor.Size = New System.Drawing.Size(122, 20)
            Me.txtValor.TabIndex = 6
            Me.txtValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtDocumento
            '
            Me.txtDocumento.Location = New System.Drawing.Point(96, 213)
            Me.txtDocumento.MaxLength = 10
            Me.txtDocumento.Name = "txtDocumento"
            Me.txtDocumento.Size = New System.Drawing.Size(120, 20)
            Me.txtDocumento.TabIndex = 4
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(16, 242)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(48, 21)
            Me.Label4.TabIndex = 11
            Me.Label4.Text = "Valor"
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(240, 219)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(73, 13)
            Me.Label3.TabIndex = 10
            Me.Label3.Text = "Fecha Egreso"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(16, 216)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(64, 21)
            Me.Label2.TabIndex = 9
            Me.Label2.Text = "Documento"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optCuenta)
            Me.GroupBox1.Controls.Add(Me.optInternacional)
            Me.GroupBox1.Controls.Add(Me.optNacional)
            Me.GroupBox1.Location = New System.Drawing.Point(6, 37)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(426, 37)
            Me.GroupBox1.TabIndex = 2
            Me.GroupBox1.TabStop = False
            '
            'optCuenta
            '
            Me.optCuenta.Location = New System.Drawing.Point(263, 10)
            Me.optCuenta.Name = "optCuenta"
            Me.optCuenta.Size = New System.Drawing.Size(94, 21)
            Me.optCuenta.TabIndex = 4
            Me.optCuenta.Text = "Otra cuenta"
            '
            'optInternacional
            '
            Me.optInternacional.Location = New System.Drawing.Point(126, 10)
            Me.optInternacional.Name = "optInternacional"
            Me.optInternacional.Size = New System.Drawing.Size(108, 21)
            Me.optInternacional.TabIndex = 3
            Me.optInternacional.Text = "Internacional"
            '
            'optNacional
            '
            Me.optNacional.Checked = True
            Me.optNacional.Location = New System.Drawing.Point(13, 10)
            Me.optNacional.Name = "optNacional"
            Me.optNacional.Size = New System.Drawing.Size(88, 21)
            Me.optNacional.TabIndex = 2
            Me.optNacional.TabStop = True
            Me.optNacional.Text = "Nacional"
            '
            'cboCaja
            '
            Me.cboCaja.Location = New System.Drawing.Point(96, 186)
            Me.cboCaja.Name = "cboCaja"
            Me.cboCaja.Size = New System.Drawing.Size(336, 21)
            Me.cboCaja.TabIndex = 3
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(16, 189)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 15)
            Me.Label1.TabIndex = 6
            Me.Label1.Text = "Caja"
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(16, 18)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(58, 21)
            Me.Label5.TabIndex = 2
            Me.Label5.Text = "Aerolinea"
            '
            'cboAereo
            '
            Me.cboAereo.DropDownWidth = 300
            Me.cboAereo.Location = New System.Drawing.Point(80, 15)
            Me.cboAereo.Name = "cboAereo"
            Me.cboAereo.Size = New System.Drawing.Size(352, 21)
            Me.cboAereo.TabIndex = 1
            '
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(360, 327)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(74, 25)
            Me.cmdAccept.TabIndex = 7
            Me.cmdAccept.Text = "Aceptar"
            '
            'frmTRT
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.cmdAccept)
            Me.Controls.Add(Me.grbtTransaction)
            Me.Name = "frmTRT"
            Me.Size = New System.Drawing.Size(443, 355)
            Me.Controls.SetChildIndex(Me.grbtTransaction, 0)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.grbtTransaction.ResumeLayout(False)
            Me.grbtTransaction.PerformLayout()
            Me.grCuenta.ResumeLayout(False)
            Me.grCuenta.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmTRT_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSupplier"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@strIataCode", DbType.String, "", ParameterDirection.Input)
            AddParameter("@intDesicion", DbType.Int32, 0, ParameterDirection.Input)

            Dim dsSupplier As DataSet

            If objDatabase.ExecuteSP(objParameters) Then
                dsSupplier = objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If

            Me.cboAereo.DataSource = dsSupplier.Tables(0)
            Me.cboAereo.DisplayMember = "FirstName"
            Me.cboAereo.ValueMember = "ThirdPartyID"

            'Carga las cajas (True) -> Equivale a las cuentas activas 
            listCboCaja(True)

            dsSupplier = Nothing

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
            Me.dteFechaEgreso.Value = Date.Now
            Me.dteFechaEgreso.MaxDate = New Date(Now.Year, Now.Month, Now.Day, 23, 59, 59, 999)
            Me.dteFechaEgreso.ShowUpDown = True

        End Sub

        Public Sub listCboCaja(ByVal onlyActive As Boolean)
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            objTreasury.UdlFileName = gstrBackOfficeUDLName
            objTreasury.AgencyBranchID = gintTravelAgencyBranchID
            Dim dsCuenta As DataSet

            Try
                dsCuenta = objTreasury.getCuentaEg(True)
                Me.cboCaja.DataSource = dsCuenta.Tables(0)
                Me.cboCaja.DisplayMember = "cuenta"
                Me.cboCaja.ValueMember = "llave"
            Catch ex As Exception
                MessageBox.Show("Se ha presentado un problema recuperando la información de las cajas: " + ex.Message, "Egresos de Tarjeta de credito", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
            dsCuenta = Nothing
        End Sub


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
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click
            If (Me.txtIata.Text.Trim().Length() = 0) Then
                MessageBox.Show("Por favor ingrese un código IATA", "Integra", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If

            If Not VerifyIfDateClosed() Then
                MsgBox("No se puede realizar el egreso de tarjeta de credito" & ". ¡Ya existe cierre de caja o contable!", MsgBoxStyle.Exclamation)
                dteFechaEgreso.Focus()
                Exit Sub
            End If

            If Len(txtDocumento.Text) = 0 Then
                MsgBox("Por favor digite el Numero del Documento")
            Else
                If Me.optCuenta.Checked And mintAccId = 0 Then
                    MsgBox("Debe seleccionar una cuenta!", MsgBoxStyle.Exclamation)
                    Exit Sub
                End If
                If ClosingContable(Me.dteFechaEgreso.Value) = False Then
                    MsgBox("No se puede realizar el  Egreso de Tesoreria hay cierre contable!", MsgBoxStyle.Exclamation)
                    dteFechaEgreso.Focus()
                    Exit Sub
                Else
                    Dim intNacInter As Integer

                    If Me.optNacional.Checked Then
                        intNacInter = 0
                    ElseIf Me.optInternacional.Checked Then
                        intNacInter = 1
                    Else    '' MANEJA OTRA CUENTA
                        intNacInter = 2
                    End If

                    Dim intCencosto As Integer
                    If Me.cboCostCenter.Enabled Then
                        intCencosto = Me.cboCostCenter.SelectedValue
                    Else
                        intCencosto = 0
                    End If

                    Dim dsNational As DataSet
                    Dim objDatabase As New DataBaseCompV2.clsDbOperation

                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.SPName = "sp_EgresoSave"

                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                    objParameters = New Collection

                    '''''''''''''''''''''''''''''''''''''''''''''
                    AddParameter("@intThirdPartyID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)
                    AddParameter("@intNacInter", DbType.Int32, intNacInter, ParameterDirection.Input)
                    AddParameter("@intBankID", DbType.Int32, Val(ReturnBankID(Me.cboCaja.SelectedValue)), ParameterDirection.Input)
                    AddParameter("@strAccountNumber", DbType.String, ReturnAccountNumber(Me.cboCaja.SelectedValue), ParameterDirection.Input)
                    AddParameter("@strDocument", DbType.String, Me.txtDocumento.Text, ParameterDirection.Input)
                    AddParameter("@datDate", DbType.DateTime, Me.dteFechaEgreso.Value, ParameterDirection.Input)
                    AddParameter("@decValue", DbType.Decimal, Me.txtValor.Text, ParameterDirection.Input)
                    objParameters.Item(7).Precision = 18
                    objParameters.Item(7).Scale = 2
                    AddParameter("@intError", DbType.Int32, 0, ParameterDirection.InputOutput)
                    AddParameter("@intAccountId", DbType.Int32, mintAccId, ParameterDirection.Input)
                    AddParameter("@intCCId", DbType.Int32, intCencosto, ParameterDirection.Input)
                    AddParameter("@strIataCode", DbType.String, Me.txtIata.Text, ParameterDirection.Input)
                    AddParameter("@DatDateReport", DbType.DateTime, Me.dtFechaReporte.Value, ParameterDirection.Input)


                    '''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                    If objDatabase.ExecuteSP(objParameters) Then
                        If objParameters.Item(8).value > 0 Then ' error
                            If objParameters.Item(8).value = 99 Then

                                MsgBox("El número de documento ya existe", MsgBoxStyle.Information, "Tesoreria")
                                Me.txtDocumento.Focus()
                            ElseIf objParameters.Item(8).value = 100 Then
                                MsgBox("Falta configurar la TRM", MsgBoxStyle.Information, "Tesoreria")
                            Else
                                MsgBox("Error al guardar el documento, revise sus datos y reintente", MsgBoxStyle.Information, "Tesoreria")
                            End If

                        Else
                            Dim oLog As LogAuditoria.clsLog
                            oLog = New LogAuditoria.clsLog
                            oLog.UdlFileName = gstrBackOfficeUDLName
                            oLog.DocumentValue = "Documento #" & Me.txtDocumento.Text
                            oLog.TypeCode = 221
                            oLog.User = gstrUsuario
                            oLog.Save()

                            Me.txtDocumento.Text = ""
                            Me.txtValor.Text = 0.0
                            MsgBox("El documento fué guardado exitosamente", MsgBoxStyle.Information, "Tesoreria")

                        End If

                    Else
                        If objDatabase.ErrorNumber <> 16 Then
                            MsgBox("" + objDatabase.ErrorDescription)
                        End If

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

        Private Sub txtValor_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValor.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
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

        Private Sub txtDocumento_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtDocumento.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If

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

        Private Function VerifyIfDateClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Dim intID As Integer
            Dim intIdexfOfSelectedItem As DataRowView = Me.cboCaja.SelectedItem
            intID = CInt(intIdexfOfSelectedItem.Item("TreasuryAccountsID"))
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = ReturnAccountNumber(Me.cboCaja.SelectedValue)
                    .DateIssue = Me.dteFechaEgreso.Value
                    .TreasuryAccountsID = intID
                End With
                Return objTreasury.VerifyIFClosedNew

            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub txtValor_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValor.GotFocus
            Me.txtValor.SelectAll()
        End Sub
        Private Sub txtValor_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValor.LostFocus
            txtValor.Text = Format(CDec(txtValor.Text), "###,###,###.00") 'Modificacion rfa
        End Sub

        Private Sub txtClass_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtClass.TextChanged

            If txtClass.Text.Length = 1 Then
                txtGoup.Focus()
            End If

        End Sub

        Private Sub txtGoup_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGoup.TextChanged

            If txtGoup.Text.Length = 1 Then
                txtGreater.Focus()
            End If

        End Sub

        Private Sub txtGreater_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGreater.TextChanged

            If txtGreater.Text.Length = 2 Then
                txtSub.Focus()
            End If

        End Sub

        Private Sub txtSub_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSub.TextChanged

            If txtSub.Text.Length = 2 Then
                txtAuxiliar.Focus()
            End If

        End Sub

        Private Sub txtAuxiliar_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar.Leave

            If mblnActiva Then
                objAccount = New Accounts.clsAccounts
                objAccount.UdlFileName = gstrBackOfficeUDLName
                objAccount.TravelAgencyID = gintTravelAgencyID
                objAccount.Name = "%"
                objAccount.AccountCode = Me.txtClass.Text & Me.txtGoup.Text & _
                                            Me.txtGreater.Text & Me.txtSub.Text & _
                                            Me.txtAuxiliar.Text

                Dim dsAccounts As DataSet
                dsAccounts = objAccount.List

                If dsAccounts.Tables(0).Rows.Count <> 0 Then

                    If dsAccounts.Tables(0).Rows(0).Item("Affectable") = False And _
                        dsAccounts.Tables(0).Rows(0).Item("AccountCharacteristicID") = 0 _
                        And dsAccounts.Tables(0).Rows(0).Item("ThirdParty") = False Then

                        MsgBox("Cuenta no afectable")
                        Dim oo As Object
                        Dim ii As System.EventArgs
                        cmdFindAccount_Click(oo, ii)

                    Else

                        Me.lblAccountName.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
                        mintAccId = dsAccounts.Tables(0).Rows(0).Item("ID")

                        If dsAccounts.Tables(0).Rows(0).Item("CostCenter") = False Then
                            Me.cboCostCenter.SelectedValue = 0
                            Me.cboCostCenter.Enabled = False
                        Else
                            Me.cboCostCenter.Enabled = True
                        End If


                    End If

                Else

                    MsgBox("No existe la cuenta")
                    Dim oo As Object
                    Dim ii As System.EventArgs
                    cmdFindAccount_Click(oo, ii)

                End If

                dsAccounts = Nothing
                objAccount = Nothing

            End If  ' del activa

        End Sub

        Private Sub optCuenta_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optCuenta.CheckedChanged

            If Me.optCuenta.Checked Then
                Me.grCuenta.Enabled = True
            Else
                Me.grCuenta.Enabled = False
            End If

        End Sub

        Private Sub cmdFindAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindAccount.Click

            objAccount = New Accounts.clsAccounts
            Dim objfrmSearchA As frmAccountsSearchc

            objfrmSearchA = New frmAccountsSearchc
            objfrmSearchA.objAccount = objAccount
            objfrmSearchA.ShowDialog()

            If objAccount.AccountClass <> Nothing Then

                If objAccount.Affectable = False And objAccount.AccountCharacteristicID = 0 _
                   And objAccount.ThirdParty = False Then

                    MsgBox("Cuenta no afectable")
                    Dim oo As Object
                    Dim ii As System.EventArgs
                    cmdFindAccount_Click(oo, ii)

                Else

                    mblnActiva = False

                    Me.txtClass.Text = objAccount.AccountClass
                    Me.txtGoup.Text = objAccount.AccountGroup
                    Me.txtGreater.Text = objAccount.AccountGreater
                    Me.txtSub.Text = objAccount.SubAccount
                    Me.txtAuxiliar.Text = objAccount.AuxiliarAccount
                    Me.lblAccountName.Text = objAccount.Name
                    mintAccId = objAccount.ID

                    If objAccount.CostCenter = False Then
                        Me.cboCostCenter.SelectedValue = 0
                        Me.cboCostCenter.Enabled = False
                    Else
                        Me.cboCostCenter.Enabled = True
                    End If

                    mblnActiva = True

                End If

            Else

                MsgBox("Debe seleccionar una cuenta")
                Me.txtClass.Focus()

            End If

            objAccount = Nothing
            objfrmSearchA = Nothing

        End Sub

        Private Sub txtClass_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtClass.GotFocus

            Me.txtClass.SelectAll()

        End Sub

        Private Sub txtGoup_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGoup.GotFocus
            Me.txtGoup.SelectAll()
        End Sub

        Private Sub txtGreater_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGreater.GotFocus

            Me.txtGreater.SelectAll()

        End Sub

        Private Sub txtSub_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub.GotFocus
            Me.txtSub.SelectAll()

        End Sub

        Private Sub txtAuxiliar_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar.GotFocus
            Me.txtAuxiliar.SelectAll()
        End Sub

        Private Sub txtIata_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
            Try
                If Not e.KeyChar.IsNumber(e.KeyChar) Then
                    If Not e.KeyChar.IsPunctuation(e.KeyChar) And Not e.KeyChar.IsControl(e.KeyChar) Then
                        e.Handled = True
                    End If

                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Integra", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub


        Private Sub DateTimePicker1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dteFechaEgreso.ValueChanged

        End Sub
    End Class
End Namespace


