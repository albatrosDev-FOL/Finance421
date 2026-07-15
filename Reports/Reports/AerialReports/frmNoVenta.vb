Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmNoVenta
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Private frmPrim As frmMain
        Private objParameters As Collection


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
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboAereo As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtIata As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents chkAllIata As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents dtpDatePresentation As System.Windows.Forms.DateTimePicker
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllAero As System.Windows.Forms.CheckBox
        Friend WithEvents txtReporte As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNoVenta))
        Me.grbtTransaction = New System.Windows.Forms.GroupBox()
        Me.chkAllAero = New System.Windows.Forms.CheckBox()
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtReporte = New System.Windows.Forms.TextBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.dtpDatePresentation = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.txtIata = New System.Windows.Forms.TextBox()
        Me.chkAllIata = New System.Windows.Forms.CheckBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.cboAereo = New System.Windows.Forms.ComboBox()
        Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbtTransaction.SuspendLayout
        Me.grbPeriod.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.GroupBox1.SuspendLayout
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
        Me.grbtTransaction.Controls.Add(Me.chkAllAero)
        Me.grbtTransaction.Controls.Add(Me.grbPeriod)
        Me.grbtTransaction.Controls.Add(Me.GroupBox2)
        Me.grbtTransaction.Controls.Add(Me.GroupBox1)
        Me.grbtTransaction.Controls.Add(Me.Label5)
        Me.grbtTransaction.Controls.Add(Me.cboAereo)
        Me.grbtTransaction.Location = New System.Drawing.Point(3, 62)
        Me.grbtTransaction.Name = "grbtTransaction"
        Me.grbtTransaction.Size = New System.Drawing.Size(463, 188)
        Me.grbtTransaction.TabIndex = 1
        Me.grbtTransaction.TabStop = false
        Me.grbtTransaction.Text = "Selección de Criterios"
        '
        'chkAllAero
        '
        Me.chkAllAero.AutoSize = true
        Me.chkAllAero.Location = New System.Drawing.Point(392, 27)
        Me.chkAllAero.Name = "chkAllAero"
        Me.chkAllAero.Size = New System.Drawing.Size(56, 17)
        Me.chkAllAero.TabIndex = 14
        Me.chkAllAero.Text = "Todas"
        '
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.lblInitial)
        Me.grbPeriod.Controls.Add(Me.lblFinal)
        Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
        Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
        Me.grbPeriod.Location = New System.Drawing.Point(6, 100)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Size = New System.Drawing.Size(184, 82)
        Me.grbPeriod.TabIndex = 3
        Me.grbPeriod.TabStop = false
        Me.grbPeriod.Text = "Período de Ventas"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(13, 26)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(38, 13)
        Me.lblInitial.TabIndex = 4
        Me.lblInitial.Text = "Desde"
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(14, 52)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(35, 13)
        Me.lblFinal.TabIndex = 3
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(62, 50)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(106, 20)
        Me.dtpFinalDate.TabIndex = 1
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(62, 24)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(106, 20)
        Me.dtpInitialDate.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtReporte)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.dtpDatePresentation)
        Me.GroupBox2.Location = New System.Drawing.Point(196, 100)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(260, 82)
        Me.GroupBox2.TabIndex = 12
        Me.GroupBox2.TabStop = false
        '
        'txtReporte
        '
        Me.txtReporte.Location = New System.Drawing.Point(120, 50)
        Me.txtReporte.Name = "txtReporte"
        Me.txtReporte.Size = New System.Drawing.Size(66, 20)
        Me.txtReporte.TabIndex = 8
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(8, 53)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(62, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Reporte No"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(8, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(102, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Fecha Presentación"
        '
        'dtpDatePresentation
        '
        Me.dtpDatePresentation.CustomFormat = "dd/MM/yyyy"
        Me.dtpDatePresentation.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDatePresentation.Location = New System.Drawing.Point(120, 24)
        Me.dtpDatePresentation.Name = "dtpDatePresentation"
        Me.dtpDatePresentation.Size = New System.Drawing.Size(104, 20)
        Me.dtpDatePresentation.TabIndex = 6
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtIata)
        Me.GroupBox1.Controls.Add(Me.chkAllIata)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 55)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(450, 37)
        Me.GroupBox1.TabIndex = 7
        Me.GroupBox1.TabStop = false
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(11, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(67, 13)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Código IATA"
        '
        'txtIata
        '
        Me.txtIata.Enabled = false
        Me.txtIata.Location = New System.Drawing.Point(91, 11)
        Me.txtIata.Name = "txtIata"
        Me.txtIata.Size = New System.Drawing.Size(120, 20)
        Me.txtIata.TabIndex = 4
        '
        'chkAllIata
        '
        Me.chkAllIata.AutoSize = true
        Me.chkAllIata.Checked = true
        Me.chkAllIata.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllIata.Location = New System.Drawing.Point(217, 10)
        Me.chkAllIata.Name = "chkAllIata"
        Me.chkAllIata.Size = New System.Drawing.Size(56, 17)
        Me.chkAllIata.TabIndex = 6
        Me.chkAllIata.Text = "Todos"
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(17, 31)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(51, 13)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Aerolinea"
        '
        'cboAereo
        '
        Me.cboAereo.DropDownWidth = 300
        Me.cboAereo.Location = New System.Drawing.Point(78, 28)
        Me.cboAereo.Name = "cboAereo"
        Me.cboAereo.Size = New System.Drawing.Size(304, 21)
        Me.cboAereo.TabIndex = 3
        '
        'cmdAccept
        '
        Me.cmdAccept.Location = New System.Drawing.Point(395, 256)
        Me.cmdAccept.Name = "cmdAccept"
        Me.cmdAccept.Size = New System.Drawing.Size(64, 22)
        Me.cmdAccept.TabIndex = 6
        Me.cmdAccept.Text = "Aceptar"
        '
        'frmNoVenta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.cmdAccept)
        Me.Controls.Add(Me.grbtTransaction)
        Me.Name = "frmNoVenta"
        Me.Size = New System.Drawing.Size(469, 291)
        Me.Controls.SetChildIndex(Me.grbtTransaction, 0)
        Me.Controls.SetChildIndex(Me.cmdAccept, 0)
        Me.grbtTransaction.ResumeLayout(false)
        Me.grbtTransaction.PerformLayout
        Me.grbPeriod.ResumeLayout(false)
        Me.grbPeriod.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmNoVenta_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If

            Me.cboAereo.DataSource = dsSupplier.Tables(0)
            Me.cboAereo.DisplayMember = "FirstName"
            Me.cboAereo.ValueMember = "ThirdPartyID"

            objDatabase = Nothing
            dsSupplier = Nothing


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

            Dim dsNational As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_NoVenta"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            Dim intDec As Integer
            If Me.chkAllIata.Checked Then
                intDec = 0
            Else
                intDec = 1
            End If

            Dim intAll As Integer
            If Me.chkAllAero.Checked Then
                intAll = 1
            Else
                intAll = 0
            End If

            AddParameter("@intThirdPartyID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)
            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@strIataCode", DbType.String, Me.txtIata.Text, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@datPresentacion", DbType.DateTime, Me.dtpDatePresentation.Value, ParameterDirection.Input)
            AddParameter("@intDesicion", DbType.Int32, intDec, ParameterDirection.Input)
            AddParameter("@intAll", DbType.Int32, intAll, ParameterDirection.Input)
            AddParameter("@strReportNo", DbType.String, Me.txtReporte.Text, ParameterDirection.Input)


            If objDatabase.ExecuteSP(objParameters) Then

                dsNational = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load( _
                    Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptNoVentas.rpt")


                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsNational.Tables(0))


                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                'objfrmReportView.Tittle = me.tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
                objfrmReportView = Nothing

            Else

                MsgBox("Error al generar el reporte " + objDatabase.ErrorNumber.ToString + _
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

        Private Sub chkAllIata_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllIata.CheckedChanged

            If Me.chkAllIata.Checked Then
                Me.txtIata.Enabled = False
            Else
                Me.txtIata.Enabled = True
                Me.txtIata.Focus()
            End If

        End Sub
    End Class

End Namespace

