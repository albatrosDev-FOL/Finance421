Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Data
Imports System.Data.SqlClient
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmBSP
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Private objParameters As Collection
        Private strNomNit As String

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
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents grbtTransaction As System.Windows.Forms.GroupBox
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblFinal As IntegraMenuUserC.uscLabel
        Friend WithEvents lblInitial As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboAereo As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtIata As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkAllIata As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents dtpDatePresentation As System.Windows.Forms.DateTimePicker
        Friend WithEvents grbOption As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllAer As System.Windows.Forms.CheckBox
        Friend WithEvents optAmbos As System.Windows.Forms.RadioButton
        Friend WithEvents optInternacional As System.Windows.Forms.RadioButton
        Friend WithEvents optNacional As System.Windows.Forms.RadioButton
        Friend WithEvents txtReporte As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents optBSP As System.Windows.Forms.RadioButton
        Friend WithEvents optConsecutivo As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBSP))
        Me.grbtTransaction = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.optConsecutivo = New System.Windows.Forms.RadioButton()
        Me.optBSP = New System.Windows.Forms.RadioButton()
        Me.grbOption = New System.Windows.Forms.GroupBox()
        Me.optAmbos = New System.Windows.Forms.RadioButton()
        Me.optInternacional = New System.Windows.Forms.RadioButton()
        Me.optNacional = New System.Windows.Forms.RadioButton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.txtIata = New System.Windows.Forms.TextBox()
        Me.chkAllIata = New System.Windows.Forms.CheckBox()
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.txtReporte = New System.Windows.Forms.TextBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.dtpDatePresentation = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.chkAllAer = New System.Windows.Forms.CheckBox()
        Me.cboAereo = New System.Windows.Forms.ComboBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbtTransaction.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.grbOption.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.grbPeriod.SuspendLayout
        Me.GroupBox4.SuspendLayout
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
        'grbtTransaction
        '
        Me.grbtTransaction.Controls.Add(Me.GroupBox2)
        Me.grbtTransaction.Controls.Add(Me.grbOption)
        Me.grbtTransaction.Controls.Add(Me.GroupBox1)
        Me.grbtTransaction.Controls.Add(Me.grbPeriod)
        Me.grbtTransaction.Controls.Add(Me.GroupBox4)
        Me.grbtTransaction.Location = New System.Drawing.Point(9, 103)
        Me.grbtTransaction.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbtTransaction.Name = "grbtTransaction"
        Me.grbtTransaction.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbtTransaction.Size = New System.Drawing.Size(820, 576)
        Me.grbtTransaction.TabIndex = 1
        Me.grbtTransaction.TabStop = false
        Me.grbtTransaction.Text = "Selección de Criterios"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.optConsecutivo)
        Me.GroupBox2.Controls.Add(Me.optBSP)
        Me.GroupBox2.Location = New System.Drawing.Point(17, 30)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox2.Size = New System.Drawing.Size(790, 83)
        Me.GroupBox2.TabIndex = 15
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Reporte"
        '
        'optConsecutivo
        '
        Me.optConsecutivo.AutoSize = true
        Me.optConsecutivo.Location = New System.Drawing.Point(425, 28)
        Me.optConsecutivo.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.optConsecutivo.Name = "optConsecutivo"
        Me.optConsecutivo.Size = New System.Drawing.Size(237, 29)
        Me.optConsecutivo.TabIndex = 1
        Me.optConsecutivo.Text = "Consecutivo por boleto"
        '
        'optBSP
        '
        Me.optBSP.AutoSize = true
        Me.optBSP.Checked = true
        Me.optBSP.Location = New System.Drawing.Point(132, 28)
        Me.optBSP.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.optBSP.Name = "optBSP"
        Me.optBSP.Size = New System.Drawing.Size(77, 29)
        Me.optBSP.TabIndex = 0
        Me.optBSP.TabStop = true
        Me.optBSP.Text = "BSP"
        '
        'grbOption
        '
        Me.grbOption.Controls.Add(Me.optAmbos)
        Me.grbOption.Controls.Add(Me.optInternacional)
        Me.grbOption.Controls.Add(Me.optNacional)
        Me.grbOption.Location = New System.Drawing.Point(17, 482)
        Me.grbOption.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbOption.Name = "grbOption"
        Me.grbOption.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbOption.Size = New System.Drawing.Size(790, 83)
        Me.grbOption.TabIndex = 10
        Me.grbOption.TabStop = false
        Me.grbOption.Text = "Procesar"
        '
        'optAmbos
        '
        Me.optAmbos.AutoSize = true
        Me.optAmbos.Location = New System.Drawing.Point(601, 28)
        Me.optAmbos.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.optAmbos.Name = "optAmbos"
        Me.optAmbos.Size = New System.Drawing.Size(99, 29)
        Me.optAmbos.TabIndex = 10
        Me.optAmbos.Text = "Ambos"
        '
        'optInternacional
        '
        Me.optInternacional.AutoSize = true
        Me.optInternacional.Location = New System.Drawing.Point(308, 28)
        Me.optInternacional.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.optInternacional.Name = "optInternacional"
        Me.optInternacional.Size = New System.Drawing.Size(148, 29)
        Me.optInternacional.TabIndex = 9
        Me.optInternacional.Text = "Internacional"
        '
        'optNacional
        '
        Me.optNacional.AutoSize = true
        Me.optNacional.Checked = true
        Me.optNacional.Location = New System.Drawing.Point(35, 28)
        Me.optNacional.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.optNacional.Name = "optNacional"
        Me.optNacional.Size = New System.Drawing.Size(113, 29)
        Me.optNacional.TabIndex = 8
        Me.optNacional.TabStop = true
        Me.optNacional.Text = "Nacional"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtIata)
        Me.GroupBox1.Controls.Add(Me.chkAllIata)
        Me.GroupBox1.Location = New System.Drawing.Point(17, 209)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(790, 83)
        Me.GroupBox1.TabIndex = 7
        Me.GroupBox1.TabStop = false
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(29, 35)
        Me.Label2.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(126, 25)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Código IATA"
        '
        'txtIata
        '
        Me.txtIata.Enabled = false
        Me.txtIata.Location = New System.Drawing.Point(205, 28)
        Me.txtIata.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtIata.Name = "txtIata"
        Me.txtIata.Size = New System.Drawing.Size(202, 29)
        Me.txtIata.TabIndex = 3
        '
        'chkAllIata
        '
        Me.chkAllIata.Checked = true
        Me.chkAllIata.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllIata.Location = New System.Drawing.Point(469, 28)
        Me.chkAllIata.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.chkAllIata.Name = "chkAllIata"
        Me.chkAllIata.Size = New System.Drawing.Size(132, 41)
        Me.chkAllIata.TabIndex = 4
        Me.chkAllIata.Text = "Todos"
        '
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.txtReporte)
        Me.grbPeriod.Controls.Add(Me.Label4)
        Me.grbPeriod.Controls.Add(Me.lblInitial)
        Me.grbPeriod.Controls.Add(Me.lblFinal)
        Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
        Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
        Me.grbPeriod.Controls.Add(Me.Label1)
        Me.grbPeriod.Controls.Add(Me.dtpDatePresentation)
        Me.grbPeriod.Location = New System.Drawing.Point(17, 308)
        Me.grbPeriod.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbPeriod.Size = New System.Drawing.Size(790, 164)
        Me.grbPeriod.TabIndex = 3
        Me.grbPeriod.TabStop = false
        Me.grbPeriod.Text = "Período de Ventas"
        '
        'txtReporte
        '
        Me.txtReporte.Location = New System.Drawing.Point(587, 109)
        Me.txtReporte.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtReporte.Name = "txtReporte"
        Me.txtReporte.Size = New System.Drawing.Size(182, 29)
        Me.txtReporte.TabIndex = 9
        Me.txtReporte.Visible = false
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(367, 109)
        Me.Label4.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(110, 25)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Reporte No"
        Me.Label4.Visible = false
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(29, 48)
        Me.lblInitial.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(69, 25)
        Me.lblInitial.TabIndex = 4
        Me.lblInitial.Text = "Desde"
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(29, 109)
        Me.lblFinal.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(63, 25)
        Me.lblFinal.TabIndex = 3
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(132, 109)
        Me.dtpFinalDate.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(187, 29)
        Me.dtpFinalDate.TabIndex = 6
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(132, 48)
        Me.dtpInitialDate.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(187, 29)
        Me.dtpInitialDate.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(367, 48)
        Me.Label1.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(186, 25)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Fecha Presentación"
        '
        'dtpDatePresentation
        '
        Me.dtpDatePresentation.CustomFormat = "dd/MM/yyyy"
        Me.dtpDatePresentation.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDatePresentation.Location = New System.Drawing.Point(587, 48)
        Me.dtpDatePresentation.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.dtpDatePresentation.Name = "dtpDatePresentation"
        Me.dtpDatePresentation.Size = New System.Drawing.Size(182, 29)
        Me.dtpDatePresentation.TabIndex = 7
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.chkAllAer)
        Me.GroupBox4.Controls.Add(Me.cboAereo)
        Me.GroupBox4.Controls.Add(Me.Label5)
        Me.GroupBox4.Location = New System.Drawing.Point(17, 113)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox4.Size = New System.Drawing.Size(790, 83)
        Me.GroupBox4.TabIndex = 14
        Me.GroupBox4.TabStop = false
        '
        'chkAllAer
        '
        Me.chkAllAer.AutoSize = true
        Me.chkAllAer.Checked = true
        Me.chkAllAer.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllAer.Location = New System.Drawing.Point(669, 28)
        Me.chkAllAer.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.chkAllAer.Name = "chkAllAer"
        Me.chkAllAer.Size = New System.Drawing.Size(94, 29)
        Me.chkAllAer.TabIndex = 2
        Me.chkAllAer.Text = "Todas"
        '
        'cboAereo
        '
        Me.cboAereo.DropDownWidth = 300
        Me.cboAereo.Enabled = false
        Me.cboAereo.Location = New System.Drawing.Point(156, 28)
        Me.cboAereo.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboAereo.Name = "cboAereo"
        Me.cboAereo.Size = New System.Drawing.Size(466, 32)
        Me.cboAereo.TabIndex = 1
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(29, 33)
        Me.Label5.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(95, 25)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Aerolinea"
        '
        'cmdAccept
        '
        Me.cmdAccept.Location = New System.Drawing.Point(669, 690)
        Me.cmdAccept.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdAccept.Name = "cmdAccept"
        Me.cmdAccept.Size = New System.Drawing.Size(128, 46)
        Me.cmdAccept.TabIndex = 11
        Me.cmdAccept.Text = "Aceptar"
        '
        'frmBSP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11!, 24!)
        Me.Controls.Add(Me.cmdAccept)
        Me.Controls.Add(Me.grbtTransaction)
        Me.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Name = "frmBSP"
        Me.Size = New System.Drawing.Size(926, 827)
        Me.Controls.SetChildIndex(Me.grbtTransaction, 0)
        Me.Controls.SetChildIndex(Me.cmdAccept, 0)
        Me.grbtTransaction.ResumeLayout(false)
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.grbOption.ResumeLayout(false)
        Me.grbOption.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.grbPeriod.ResumeLayout(false)
        Me.grbPeriod.PerformLayout
        Me.GroupBox4.ResumeLayout(false)
        Me.GroupBox4.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmBSP_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)

            ''''
            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase1.SPName = "sp_GetNomNit"

            objParameters = New Collection
            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            AddParameter("@strNomNit", DbType.String, "                                                  ", ParameterDirection.InputOutput)

            If objDatabase1.ExecuteSP(objParameters) Then
                strNomNit = objParameters.Item(1).Value()
            Else
                strNomNit = 0
            End If

            ''''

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

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If

            Me.cboAereo.DataSource = dsSupplier.Tables(0)
            Me.cboAereo.DisplayMember = "FirstName"
            Me.cboAereo.ValueMember = "ThirdPartyID"

            objDatabase1 = Nothing
            objDatabase = Nothing
            dsSupplier = Nothing

        End Sub

        'Private Sub frmBSP_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmBSP_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    ' despues quitar
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click

            If Me.optConsecutivo.Checked Then

                Call ShowBSPConsecutivo()

            Else

                Dim dsState As DataSet
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_BSP"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                Dim intIata As Integer
                If Me.chkAllIata.Checked Then
                    intIata = 0
                Else
                    intIata = 1
                End If

                Dim intAer As Integer
                If Me.chkAllAer.Checked Then
                    intAer = 0
                Else
                    intAer = 1
                End If

                Dim intProc As Integer
                If Me.optNacional.Checked Then
                    intProc = 0
                End If
                If Me.optInternacional.Checked Then
                    intProc = 1
                End If
                If Me.optAmbos.Checked Then
                    intProc = 2
                End If

                Dim intReporte As Integer
                If Me.optBSP.Checked Then
                    intReporte = 1
                Else
                    intReporte = 2
                End If

                AddParameter("@intThirdPartyID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)
                AddParameter("@intAer", DbType.Int32, intAer, ParameterDirection.Input)
                AddParameter("@strIataCode", DbType.String, Me.txtIata.Text, ParameterDirection.Input)
                AddParameter("@intIata", DbType.Int32, intIata, ParameterDirection.Input)
                AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
                AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
                AddParameter("@datPresentationDate", DbType.DateTime, Me.dtpDatePresentation.Value, ParameterDirection.Input)
                AddParameter("@intProc", DbType.Int32, intProc, ParameterDirection.Input)

                '      AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)

                AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)



                AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
                AddParameter("@strReporNo", DbType.String, Me.txtReporte.Text, ParameterDirection.Input)
                AddParameter("@intReporte", DbType.Int32, intReporte, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then
                    ''  abajo pendiente
                    dsState = objDatabase.Dataset

                    Dim strNoventa As String
                    strNoventa = ""
                    If dsState.Tables(0).Rows.Count = 0 Then
                        strNoventa = "X"
                    End If

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                    Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
                    Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

                    rptReport.Load( _
                          Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptBSPNew.rpt")


                    rptReport.SetParameterValue("NoVenta", strNoventa)

                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsState.Tables(0))

                    For Each MyTable In rptReport.Database.Tables
                        myLogin = MyTable.LogOnInfo
                        myLogin.ConnectionInfo.Password = gstrDBPassword
                        myLogin.ConnectionInfo.UserID = gstrDBUser
                        MyTable.ApplyLogOnInfo(myLogin)
                    Next

                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    objfrmReportView.Tittle = Me.Tittle
                    objfrmReportView.Source = rptReport
                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                Else

                    MsgBox("Error al generar el reporte " + objDatabase.ErrorNumber.ToString + _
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

        Private Sub chkAllIata_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllIata.CheckedChanged

            If Me.chkAllIata.Checked Then
                Me.txtIata.Enabled = False
            Else
                Me.txtIata.Enabled = True
                Me.txtIata.Focus()
            End If

        End Sub

        Private Sub chkAllAer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllAer.CheckedChanged

            If Me.chkAllAer.Checked Then
                Me.cboAereo.Enabled = False
            Else
                Me.cboAereo.Enabled = True
                Me.cboAereo.Focus()
            End If

        End Sub

        Private Function ShowBSPConsecutivo()
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim objfrmReportView As frmReportView
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim strTitulo As String
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_ConsPorBoleto"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                If Me.optNacional.Checked Then
                    AddParameter("@intSubProductType", DbType.Int32, 1, ParameterDirection.Input)
                    AddParameter("@intSubProductType1", DbType.Int32, 1, ParameterDirection.Input)
                    strTitulo = "VENTAS DOMESTICAS"
                End If

                If Me.optInternacional.Checked Then
                    AddParameter("@intSubProductType", DbType.Int32, 7, ParameterDirection.Input)
                    AddParameter("@intSubProductType1", DbType.Int32, 7, ParameterDirection.Input)
                    strTitulo = "VENTAS INTERNACIONALES"
                End If

                If Me.optAmbos.Checked Then
                    AddParameter("@intSubProductType", DbType.Int32, 1, ParameterDirection.Input)
                    AddParameter("@intSubProductType1", DbType.Int32, 7, ParameterDirection.Input)
                    strTitulo = "VENTAS INTERNACIONALES Y DOMESTICAS"
                End If

                If Me.chkAllIata.Checked = False Then
                    AddParameter("@intIataCode", DbType.Int32, CType(Me.txtIata.Text, Integer), ParameterDirection.Input)
                Else
                    AddParameter("@intIataCode", DbType.Int32, 0, ParameterDirection.Input)
                End If

                AddParameter("@strInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
                AddParameter("@strFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)

                If Me.chkAllAer.Checked = False Then
                    AddParameter("@intSupplierID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)
                Else
                    AddParameter("@intSupplierID", DbType.Int32, 0, ParameterDirection.Input)
                End If

                objDatabase.ExecuteSP(objParameters)

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Billing\rpt_ConsPorBoleto.rpt")
                rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                'rptReport.Refresh()

                If Me.chkAllIata.Checked = False Then
                    rptReport.SetParameterValue("strIataCode", Me.txtIata.Text)
                Else
                    rptReport.SetParameterValue("strIataCode", "TODOS")
                End If


                rptReport.SetParameterValue("strEmisionDate", Format(dtpDatePresentation.Value, "dd/MM/yyyy"))
                rptReport.SetParameterValue("strTravelAgencyName", gstrtravelAgencyName)
                rptReport.SetParameterValue("strTitulo", strTitulo)
                rptReport.SetParameterValue("strInitialDate", Format(dtpInitialDate.Value, "dd/MM/yyyy"))
                rptReport.SetParameterValue("strFinalDate", Format(dtpFinalDate.Value, "dd/MM/yyyy"))

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Function
    End Class
End Namespace

