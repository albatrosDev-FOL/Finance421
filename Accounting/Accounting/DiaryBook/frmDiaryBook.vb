Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Accounting


    Public Class frmDiaryBook
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private frmPrim As frmMain
        Private objParameters As Collection
        Friend WithEvents chkNIIF As System.Windows.Forms.CheckBox
        Private dsCompany As DataSet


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
        Friend WithEvents grbAccountLevel As System.Windows.Forms.GroupBox
        Friend WithEvents optGroup As System.Windows.Forms.RadioButton
        Friend WithEvents optGreater As System.Windows.Forms.RadioButton
        Friend WithEvents optSubAccount As System.Windows.Forms.RadioButton
        Friend WithEvents optAuxiliar As System.Windows.Forms.RadioButton
        Friend WithEvents chkAllTransaction As System.Windows.Forms.CheckBox
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents grbtTransaction As System.Windows.Forms.GroupBox
        Friend WithEvents grbOrder As System.Windows.Forms.GroupBox
        Friend WithEvents optAccount As System.Windows.Forms.RadioButton
        Friend WithEvents optTransaction As System.Windows.Forms.RadioButton
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents chkDetail As System.Windows.Forms.CheckBox
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cboTransaction As System.Windows.Forms.ComboBox
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbCompany As System.Windows.Forms.GroupBox
        Friend WithEvents cboCompany As System.Windows.Forms.ComboBox
        Friend WithEvents chkMes13 As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDiaryBook))
        Me.grbAccountLevel = New System.Windows.Forms.GroupBox()
        Me.optAuxiliar = New System.Windows.Forms.RadioButton()
        Me.optSubAccount = New System.Windows.Forms.RadioButton()
        Me.optGreater = New System.Windows.Forms.RadioButton()
        Me.optGroup = New System.Windows.Forms.RadioButton()
        Me.grbtTransaction = New System.Windows.Forms.GroupBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.cboTransaction = New System.Windows.Forms.ComboBox()
        Me.chkAllTransaction = New System.Windows.Forms.CheckBox()
        Me.grbOrder = New System.Windows.Forms.GroupBox()
        Me.optTransaction = New System.Windows.Forms.RadioButton()
        Me.optAccount = New System.Windows.Forms.RadioButton()
        Me.chkDetail = New System.Windows.Forms.CheckBox()
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbCompany = New System.Windows.Forms.GroupBox()
        Me.cboCompany = New System.Windows.Forms.ComboBox()
        Me.chkMes13 = New System.Windows.Forms.CheckBox()
        Me.chkNIIF = New System.Windows.Forms.CheckBox()
        Me.grbAccountLevel.SuspendLayout
        Me.grbtTransaction.SuspendLayout
        Me.grbOrder.SuspendLayout
        Me.grbPeriod.SuspendLayout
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
        'grbAccountLevel
        '
        Me.grbAccountLevel.Controls.Add(Me.optAuxiliar)
        Me.grbAccountLevel.Controls.Add(Me.optSubAccount)
        Me.grbAccountLevel.Controls.Add(Me.optGreater)
        Me.grbAccountLevel.Controls.Add(Me.optGroup)
        Me.grbAccountLevel.Location = New System.Drawing.Point(5, 57)
        Me.grbAccountLevel.Name = "grbAccountLevel"
        Me.grbAccountLevel.Size = New System.Drawing.Size(440, 48)
        Me.grbAccountLevel.TabIndex = 0
        Me.grbAccountLevel.TabStop = false
        Me.grbAccountLevel.Text = "Nivel de Cuenta"
        '
        'optAuxiliar
        '
        Me.optAuxiliar.AutoSize = true
        Me.optAuxiliar.Location = New System.Drawing.Point(272, 16)
        Me.optAuxiliar.Name = "optAuxiliar"
        Me.optAuxiliar.Size = New System.Drawing.Size(58, 17)
        Me.optAuxiliar.TabIndex = 3
        Me.optAuxiliar.Text = "Auxiliar"
        '
        'optSubAccount
        '
        Me.optSubAccount.AutoSize = true
        Me.optSubAccount.Location = New System.Drawing.Point(184, 16)
        Me.optSubAccount.Name = "optSubAccount"
        Me.optSubAccount.Size = New System.Drawing.Size(78, 17)
        Me.optSubAccount.TabIndex = 2
        Me.optSubAccount.Text = "SubCuenta"
        '
        'optGreater
        '
        Me.optGreater.AutoSize = true
        Me.optGreater.Location = New System.Drawing.Point(104, 16)
        Me.optGreater.Name = "optGreater"
        Me.optGreater.Size = New System.Drawing.Size(59, 17)
        Me.optGreater.TabIndex = 1
        Me.optGreater.Text = "Cuenta"
        '
        'optGroup
        '
        Me.optGroup.AutoSize = true
        Me.optGroup.Checked = true
        Me.optGroup.Location = New System.Drawing.Point(24, 16)
        Me.optGroup.Name = "optGroup"
        Me.optGroup.Size = New System.Drawing.Size(54, 17)
        Me.optGroup.TabIndex = 0
        Me.optGroup.TabStop = true
        Me.optGroup.Text = "Grupo"
        '
        'grbtTransaction
        '
        Me.grbtTransaction.Controls.Add(Me.Label5)
        Me.grbtTransaction.Controls.Add(Me.cboTransaction)
        Me.grbtTransaction.Controls.Add(Me.chkAllTransaction)
        Me.grbtTransaction.Location = New System.Drawing.Point(5, 107)
        Me.grbtTransaction.Name = "grbtTransaction"
        Me.grbtTransaction.Size = New System.Drawing.Size(440, 64)
        Me.grbtTransaction.TabIndex = 1
        Me.grbtTransaction.TabStop = false
        Me.grbtTransaction.Text = "Comprobante"
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(104, 30)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(70, 13)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Comprobante"
        '
        'cboTransaction
        '
        Me.cboTransaction.DropDownWidth = 300
        Me.cboTransaction.Enabled = false
        Me.cboTransaction.Location = New System.Drawing.Point(184, 26)
        Me.cboTransaction.Name = "cboTransaction"
        Me.cboTransaction.Size = New System.Drawing.Size(240, 21)
        Me.cboTransaction.TabIndex = 3
        '
        'chkAllTransaction
        '
        Me.chkAllTransaction.AutoSize = true
        Me.chkAllTransaction.Checked = true
        Me.chkAllTransaction.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllTransaction.Location = New System.Drawing.Point(24, 25)
        Me.chkAllTransaction.Name = "chkAllTransaction"
        Me.chkAllTransaction.Size = New System.Drawing.Size(56, 17)
        Me.chkAllTransaction.TabIndex = 0
        Me.chkAllTransaction.Text = "Todos"
        '
        'grbOrder
        '
        Me.grbOrder.Controls.Add(Me.optTransaction)
        Me.grbOrder.Controls.Add(Me.optAccount)
        Me.grbOrder.Controls.Add(Me.chkDetail)
        Me.grbOrder.Location = New System.Drawing.Point(203, 173)
        Me.grbOrder.Name = "grbOrder"
        Me.grbOrder.Size = New System.Drawing.Size(242, 112)
        Me.grbOrder.TabIndex = 3
        Me.grbOrder.TabStop = false
        Me.grbOrder.Text = "Orden de Impresión"
        '
        'optTransaction
        '
        Me.optTransaction.AutoSize = true
        Me.optTransaction.Location = New System.Drawing.Point(24, 48)
        Me.optTransaction.Name = "optTransaction"
        Me.optTransaction.Size = New System.Drawing.Size(131, 17)
        Me.optTransaction.TabIndex = 1
        Me.optTransaction.Text = "Comprobante - Cuenta"
        '
        'optAccount
        '
        Me.optAccount.AutoSize = true
        Me.optAccount.Checked = true
        Me.optAccount.Location = New System.Drawing.Point(24, 24)
        Me.optAccount.Name = "optAccount"
        Me.optAccount.Size = New System.Drawing.Size(131, 17)
        Me.optAccount.TabIndex = 0
        Me.optAccount.TabStop = true
        Me.optAccount.Text = "Cuenta - Comprobante"
        '
        'chkDetail
        '
        Me.chkDetail.AutoSize = true
        Me.chkDetail.Location = New System.Drawing.Point(24, 76)
        Me.chkDetail.Name = "chkDetail"
        Me.chkDetail.Size = New System.Drawing.Size(71, 17)
        Me.chkDetail.TabIndex = 0
        Me.chkDetail.Text = "Detallado"
        '
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.lblInitial)
        Me.grbPeriod.Controls.Add(Me.lblFinal)
        Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
        Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
        Me.grbPeriod.Location = New System.Drawing.Point(5, 173)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Size = New System.Drawing.Size(192, 112)
        Me.grbPeriod.TabIndex = 2
        Me.grbPeriod.TabStop = false
        Me.grbPeriod.Text = "Período"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(24, 29)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(38, 13)
        Me.lblInitial.TabIndex = 4
        Me.lblInitial.Text = "Desde"
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(24, 64)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(35, 13)
        Me.lblFinal.TabIndex = 3
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(80, 64)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(88, 20)
        Me.dtpFinalDate.TabIndex = 1
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(80, 24)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
        Me.dtpInitialDate.TabIndex = 0
        '
        'cmdAccept
        '
        Me.cmdAccept.Location = New System.Drawing.Point(365, 372)
        Me.cmdAccept.Name = "cmdAccept"
        Me.cmdAccept.Size = New System.Drawing.Size(80, 25)
        Me.cmdAccept.TabIndex = 7
        Me.cmdAccept.Text = "Aceptar"
        '
        'grbCompany
        '
        Me.grbCompany.Controls.Add(Me.cboCompany)
        Me.grbCompany.Location = New System.Drawing.Point(5, 287)
        Me.grbCompany.Name = "grbCompany"
        Me.grbCompany.Size = New System.Drawing.Size(440, 50)
        Me.grbCompany.TabIndex = 4
        Me.grbCompany.TabStop = false
        Me.grbCompany.Text = "Compañía Contable"
        '
        'cboCompany
        '
        Me.cboCompany.Location = New System.Drawing.Point(24, 18)
        Me.cboCompany.Name = "cboCompany"
        Me.cboCompany.Size = New System.Drawing.Size(400, 21)
        Me.cboCompany.TabIndex = 0
        '
        'chkMes13
        '
        Me.chkMes13.AutoSize = true
        Me.chkMes13.Location = New System.Drawing.Point(8, 343)
        Me.chkMes13.Name = "chkMes13"
        Me.chkMes13.Size = New System.Drawing.Size(232, 17)
        Me.chkMes13.TabIndex = 5
        Me.chkMes13.Text = "Excluir Ultimo Comprobante de Cancelación"
        '
        'chkNIIF
        '
        Me.chkNIIF.AutoSize = true
        Me.chkNIIF.Location = New System.Drawing.Point(8, 365)
        Me.chkNIIF.Name = "chkNIIF"
        Me.chkNIIF.Size = New System.Drawing.Size(158, 17)
        Me.chkNIIF.TabIndex = 6
        Me.chkNIIF.Text = "Incluir Comprobante de NIIF"
        '
        'frmDiaryBook
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.chkNIIF)
        Me.Controls.Add(Me.chkMes13)
        Me.Controls.Add(Me.grbCompany)
        Me.Controls.Add(Me.cmdAccept)
        Me.Controls.Add(Me.grbPeriod)
        Me.Controls.Add(Me.grbOrder)
        Me.Controls.Add(Me.grbtTransaction)
        Me.Controls.Add(Me.grbAccountLevel)
        Me.Name = "frmDiaryBook"
        Me.Size = New System.Drawing.Size(449, 401)
        Me.Controls.SetChildIndex(Me.grbAccountLevel, 0)
        Me.Controls.SetChildIndex(Me.grbtTransaction, 0)
        Me.Controls.SetChildIndex(Me.grbOrder, 0)
        Me.Controls.SetChildIndex(Me.grbPeriod, 0)
        Me.Controls.SetChildIndex(Me.cmdAccept, 0)
        Me.Controls.SetChildIndex(Me.grbCompany, 0)
        Me.Controls.SetChildIndex(Me.chkMes13, 0)
        Me.Controls.SetChildIndex(Me.chkNIIF, 0)
        Me.grbAccountLevel.ResumeLayout(false)
        Me.grbAccountLevel.PerformLayout
        Me.grbtTransaction.ResumeLayout(false)
        Me.grbtTransaction.PerformLayout
        Me.grbOrder.ResumeLayout(false)
        Me.grbOrder.PerformLayout
        Me.grbPeriod.ResumeLayout(false)
        Me.grbPeriod.PerformLayout
        Me.grbCompany.ResumeLayout(false)
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

#End Region

        Private Sub frmDiaryBook_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
            Dim objDateOfClosing As CountableMovement.clDateOfClosing

            objDateOfClosing = New CountableMovement.clDateOfClosing


            objDateOfClosing.udlFile = gstrBackOfficeUDLName

            objDateOfClosing.CompanyID = gintCompanyID

            Dim intDay As Integer
            Dim intMonth As Integer
            Dim intYear As Integer
            Dim fechaDQ As Date

            objDateOfClosing.Load()
            intDay = objDateOfClosing.Day
            intMonth = objDateOfClosing.Month
            intYear = objDateOfClosing.Year


            If Not IsNothing(objDateOfClosing.FechaDQ) Then
                Me.dtpInitialDate.MinDate = objDateOfClosing.FechaDQ
            End If


            objDateOfClosing = Nothing

            Dim datInitial As New Date(intYear, intMonth, intDay)

            datInitial = DateAdd(DateInterval.Day, 1, datInitial)
            Me.dtpInitialDate.Value = datInitial

            'combo de comprobantes
            Dim dsTransas As New DataSet
            Dim objTrans As New Transactions.clsTransaction
            objTrans.UdlFileName = gstrBackOfficeUDLName
            objTrans.TravelAgencyID = gintTravelAgencyID
            objTrans.Name = ""
            objTrans.Code = ""
            dsTransas = objTrans.List
            Me.cboTransaction.DataSource = dsTransas.Tables(0)
            Me.cboTransaction.DisplayMember = "Name"
            Me.cboTransaction.ValueMember = "ID"

            dsTransas = Nothing
            objTrans = Nothing

            dsCompany = New DataSet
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

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetCompany"

                objParameters = New Collection

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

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

                    workRow = dsCompany.Tables("Company").Select("ID='" &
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

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                        " " + objDatabase.ErrorDescription)

                End If
                objDatabase = Nothing

            Next

            Me.cboCompany.DataSource = dsCompany.Tables(0)
            Me.cboCompany.DisplayMember = "Name"
            Me.cboCompany.ValueMember = "ID"



        End Sub

        Private Sub chkDetail_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkDetail.CheckedChanged
            If Me.chkDetail.Checked Then
                Me.optAuxiliar.Checked = True
            End If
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

            Dim dsDiary As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim mintLevel As Integer
            Dim mintTransaction As Integer
            Dim mintOrder As Integer
            Dim mintCompany As Integer
            Dim mblnDetail As Boolean

            ' compañia
            mintCompany = Me.cboCompany.SelectedValue

            Dim strNIT As String
            Dim workRow() As DataRow
            workRow = dsCompany.Tables(0).Select("ID='" & mintCompany & "'")
            strNIT = workRow(0).Item("Nit")

            ' nivel
            If Me.optGroup.Checked Then
                mintLevel = 1
            End If
            If Me.optGreater.Checked Then
                mintLevel = 2
            End If
            If Me.optSubAccount.Checked Then
                mintLevel = 3
            End If
            If Me.optAuxiliar.Checked Then
                mintLevel = 4
            End If
            'comprobante
            If Me.chkAllTransaction.Checked Then
                mintTransaction = 0
            Else
                mintTransaction = Me.cboTransaction.SelectedValue
            End If

            ' orden presentacion
            Dim strDescri As String
            If Me.optAccount.Checked Then
                mintOrder = 1
                strDescri = " Cuenta-Comprobante"
            End If
            If Me.optTransaction.Checked Then
                mintOrder = 2
                strDescri = " Comprobante - Cuenta"
            End If

            ' detallado
            If Me.chkDetail.Checked Then
                strDescri = strDescri & " Detallado"
                mblnDetail = True
            Else
                mblnDetail = False
            End If

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName

            Select Case mintOrder
                Case 1
                    objDatabase.SPName = "sp_DiaryBook"
                Case 2
                    objDatabase.SPName = "sp_DiaryBook1"
            End Select

            If Me.chkDetail.Checked Then
                objDatabase.SPName = "sp_DiaryBookD"
            End If

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection
            AddParameter("@intCompanyID", DbType.Int32, mintCompany, ParameterDirection.Input)
            AddParameter("@strCompanyName", DbType.String, Me.cboCompany.Text, ParameterDirection.Input)
            AddParameter("@strTitle", DbType.String, "LIBRO DIARIO - " & strDescri, ParameterDirection.Input)
            AddParameter("@intTransactionID", DbType.Int32, mintTransaction, ParameterDirection.Input)
            AddParameter("@intLevel", DbType.Int32, mintLevel, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@intOrder", DbType.Int32, mintOrder, ParameterDirection.Input)
            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
            AddParameter("@blnMes13", DbType.Boolean, Me.chkMes13.Checked, ParameterDirection.Input)
            AddParameter("@blnNIIF", DbType.Boolean, Me.chkNIIF.Checked, ParameterDirection.Input)


            If objDatabase.ExecuteSP(objParameters) Then

                dsDiary = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                If Me.chkDetail.Checked Then
                    rptReport.Load(
              Directory.GetCurrentDirectory().ToString() & "\Reports\Accounting\rptDiaryBookD.rpt")
                    'rptReport.Load("..\Accounting\Diarybook\rptDiaryBookD.rpt")

                Else

                    rptReport.Load(
                Directory.GetCurrentDirectory().ToString() & "\Reports\Accounting\rptDiaryBook.rpt")

                    'rptReport.Load("..\Accounting\Diarybook\rptDiaryBook.rpt")


                End If

                rptReport.SetParameterValue("nit", strNIT)
                rptReport.SetParameterValue("ExcUCompCan", chkMes13.Checked)
                rptReport.SetParameterValue("IncCompNiif", chkNIIF.Checked)
                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsDiary.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
                objfrmReportView = Nothing

            Else

                MsgBox("Error al generar el reporte " + objDatabase.ErrorNumber.ToString +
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

        Private Sub chkAllTransaction_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllTransaction.CheckedChanged
            If Me.chkAllTransaction.Checked Then
                Me.cboTransaction.Enabled = False
            Else
                Me.cboTransaction.Enabled = True
            End If
        End Sub

    End Class

End Namespace