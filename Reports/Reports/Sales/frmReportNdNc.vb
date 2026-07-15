Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmReportNdNc
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)


        Dim oficina As Integer
        Dim aerolinea As Integer
        Dim cliente As Integer
        Dim iata As String
        Private frmPrim As frmMain
        Private objCustomer As Customer.clsCustomer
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
        Friend WithEvents grbGeneral As System.Windows.Forms.GroupBox
        Friend WithEvents grbTypeReporte As System.Windows.Forms.GroupBox
        Friend WithEvents rdbCredito As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtDebito As System.Windows.Forms.RadioButton
        Friend WithEvents btnAcepta As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grpPeriodo As System.Windows.Forms.GroupBox
        Friend WithEvents lblDesde As System.Windows.Forms.Label
        Friend WithEvents lblHasta As System.Windows.Forms.Label
        Friend WithEvents dtpicHasta As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpicDesde As System.Windows.Forms.DateTimePicker
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        Friend WithEvents chkRefund As System.Windows.Forms.CheckBox
        Friend WithEvents chkAnulados As System.Windows.Forms.CheckBox
        Friend WithEvents chkOthers As System.Windows.Forms.CheckBox
        Friend WithEvents grpOficinas As System.Windows.Forms.GroupBox
        Friend WithEvents chlAllOficina As System.Windows.Forms.CheckBox
        Friend WithEvents cboOficina As System.Windows.Forms.ComboBox
        Friend WithEvents chkAnulFac As System.Windows.Forms.CheckBox
        Friend WithEvents grpSupplier As System.Windows.Forms.GroupBox
        Friend WithEvents grpCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents grpIATA As System.Windows.Forms.GroupBox
        Friend WithEvents txtIATA As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearchCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkAllIATA As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllAerolineas As System.Windows.Forms.CheckBox
        Friend WithEvents CheckBox1 As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmReportNdNc))
            Me.grbGeneral = New System.Windows.Forms.GroupBox()
            Me.grpIATA = New System.Windows.Forms.GroupBox()
            Me.chkAllIATA = New System.Windows.Forms.CheckBox()
            Me.txtIATA = New System.Windows.Forms.TextBox()
            Me.grpCustomer = New System.Windows.Forms.GroupBox()
            Me.CheckBox1 = New System.Windows.Forms.CheckBox()
            Me.cmdSearchCustomer = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.grpSupplier = New System.Windows.Forms.GroupBox()
            Me.chkAllAerolineas = New System.Windows.Forms.CheckBox()
            Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtSupplier = New System.Windows.Forms.TextBox()
            Me.grpOficinas = New System.Windows.Forms.GroupBox()
            Me.cboOficina = New System.Windows.Forms.ComboBox()
            Me.chlAllOficina = New System.Windows.Forms.CheckBox()
            Me.grpPeriodo = New System.Windows.Forms.GroupBox()
            Me.dtpicHasta = New System.Windows.Forms.DateTimePicker()
            Me.dtpicDesde = New System.Windows.Forms.DateTimePicker()
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.lblDesde = New IntegraMenuUserC.uscLabel()
            Me.grbTypeReporte = New System.Windows.Forms.GroupBox()
            Me.chkAnulFac = New System.Windows.Forms.CheckBox()
            Me.chkOthers = New System.Windows.Forms.CheckBox()
            Me.chkAnulados = New System.Windows.Forms.CheckBox()
            Me.chkRefund = New System.Windows.Forms.CheckBox()
            Me.chkAll = New System.Windows.Forms.CheckBox()
            Me.rdbtDebito = New System.Windows.Forms.RadioButton()
            Me.rdbCredito = New System.Windows.Forms.RadioButton()
            Me.btnAcepta = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grbGeneral.SuspendLayout()
            Me.grpIATA.SuspendLayout()
            Me.grpCustomer.SuspendLayout()
            Me.grpSupplier.SuspendLayout()
            Me.grpOficinas.SuspendLayout()
            Me.grpPeriodo.SuspendLayout()
            Me.grbTypeReporte.SuspendLayout()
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
            'grbGeneral
            '
            Me.grbGeneral.Controls.Add(Me.grpIATA)
            Me.grbGeneral.Controls.Add(Me.grpCustomer)
            Me.grbGeneral.Controls.Add(Me.grpSupplier)
            Me.grbGeneral.Controls.Add(Me.grpOficinas)
            Me.grbGeneral.Controls.Add(Me.grpPeriodo)
            Me.grbGeneral.Controls.Add(Me.grbTypeReporte)
            Me.grbGeneral.Location = New System.Drawing.Point(5, 56)
            Me.grbGeneral.Name = "grbGeneral"
            Me.grbGeneral.Size = New System.Drawing.Size(353, 404)
            Me.grbGeneral.TabIndex = 0
            Me.grbGeneral.TabStop = False
            '
            'grpIATA
            '
            Me.grpIATA.Controls.Add(Me.chkAllIATA)
            Me.grpIATA.Controls.Add(Me.txtIATA)
            Me.grpIATA.Location = New System.Drawing.Point(7, 265)
            Me.grpIATA.Name = "grpIATA"
            Me.grpIATA.Size = New System.Drawing.Size(342, 45)
            Me.grpIATA.TabIndex = 22
            Me.grpIATA.TabStop = False
            Me.grpIATA.Text = "Codigo IATA"
            '
            'chkAllIATA
            '
            Me.chkAllIATA.Checked = True
            Me.chkAllIATA.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllIATA.Location = New System.Drawing.Point(18, 20)
            Me.chkAllIATA.Name = "chkAllIATA"
            Me.chkAllIATA.Size = New System.Drawing.Size(60, 15)
            Me.chkAllIATA.TabIndex = 16
            Me.chkAllIATA.Text = "Todas"
            '
            'txtIATA
            '
            Me.txtIATA.Location = New System.Drawing.Point(80, 17)
            Me.txtIATA.Name = "txtIATA"
            Me.txtIATA.Size = New System.Drawing.Size(136, 20)
            Me.txtIATA.TabIndex = 2
            Me.txtIATA.Visible = False
            '
            'grpCustomer
            '
            Me.grpCustomer.Controls.Add(Me.CheckBox1)
            Me.grpCustomer.Controls.Add(Me.cmdSearchCustomer)
            Me.grpCustomer.Controls.Add(Me.txtCustomer)
            Me.grpCustomer.Location = New System.Drawing.Point(7, 354)
            Me.grpCustomer.Name = "grpCustomer"
            Me.grpCustomer.Size = New System.Drawing.Size(342, 45)
            Me.grpCustomer.TabIndex = 21
            Me.grpCustomer.TabStop = False
            Me.grpCustomer.Text = "Clientes"
            '
            'CheckBox1
            '
            Me.CheckBox1.Checked = True
            Me.CheckBox1.CheckState = System.Windows.Forms.CheckState.Checked
            Me.CheckBox1.Location = New System.Drawing.Point(18, 16)
            Me.CheckBox1.Name = "CheckBox1"
            Me.CheckBox1.Size = New System.Drawing.Size(58, 22)
            Me.CheckBox1.TabIndex = 4
            Me.CheckBox1.Text = "Todos"
            '
            'cmdSearchCustomer
            '
            Me.cmdSearchCustomer.Location = New System.Drawing.Point(303, 16)
            Me.cmdSearchCustomer.Name = "cmdSearchCustomer"
            Me.cmdSearchCustomer.Size = New System.Drawing.Size(25, 22)
            Me.cmdSearchCustomer.TabIndex = 3
            Me.cmdSearchCustomer.Text = "..."
            '
            'txtCustomer
            '
            Me.txtCustomer.Enabled = False
            Me.txtCustomer.Location = New System.Drawing.Point(80, 17)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(216, 20)
            Me.txtCustomer.TabIndex = 2
            Me.txtCustomer.Visible = False
            '
            'grpSupplier
            '
            Me.grpSupplier.Controls.Add(Me.chkAllAerolineas)
            Me.grpSupplier.Controls.Add(Me.cmdSearchSupplier)
            Me.grpSupplier.Controls.Add(Me.txtSupplier)
            Me.grpSupplier.Location = New System.Drawing.Point(7, 310)
            Me.grpSupplier.Name = "grpSupplier"
            Me.grpSupplier.Size = New System.Drawing.Size(342, 45)
            Me.grpSupplier.TabIndex = 20
            Me.grpSupplier.TabStop = False
            Me.grpSupplier.Text = "Aerolineas"
            '
            'chkAllAerolineas
            '
            Me.chkAllAerolineas.Checked = True
            Me.chkAllAerolineas.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllAerolineas.Location = New System.Drawing.Point(18, 19)
            Me.chkAllAerolineas.Name = "chkAllAerolineas"
            Me.chkAllAerolineas.Size = New System.Drawing.Size(58, 15)
            Me.chkAllAerolineas.TabIndex = 16
            Me.chkAllAerolineas.Text = "Todas"
            '
            'cmdSearchSupplier
            '
            Me.cmdSearchSupplier.Location = New System.Drawing.Point(302, 16)
            Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
            Me.cmdSearchSupplier.Size = New System.Drawing.Size(26, 20)
            Me.cmdSearchSupplier.TabIndex = 1
            Me.cmdSearchSupplier.Text = "..."
            '
            'txtSupplier
            '
            Me.txtSupplier.Enabled = False
            Me.txtSupplier.Location = New System.Drawing.Point(78, 16)
            Me.txtSupplier.Name = "txtSupplier"
            Me.txtSupplier.Size = New System.Drawing.Size(218, 20)
            Me.txtSupplier.TabIndex = 0
            Me.txtSupplier.Visible = False
            '
            'grpOficinas
            '
            Me.grpOficinas.Controls.Add(Me.cboOficina)
            Me.grpOficinas.Controls.Add(Me.chlAllOficina)
            Me.grpOficinas.Location = New System.Drawing.Point(6, 213)
            Me.grpOficinas.Name = "grpOficinas"
            Me.grpOficinas.Size = New System.Drawing.Size(342, 52)
            Me.grpOficinas.TabIndex = 14
            Me.grpOficinas.TabStop = False
            Me.grpOficinas.Text = "Sucursales"
            '
            'cboOficina
            '
            Me.cboOficina.Location = New System.Drawing.Point(81, 16)
            Me.cboOficina.Name = "cboOficina"
            Me.cboOficina.Size = New System.Drawing.Size(136, 21)
            Me.cboOficina.TabIndex = 17
            Me.cboOficina.Visible = False
            '
            'chlAllOficina
            '
            Me.chlAllOficina.Checked = True
            Me.chlAllOficina.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chlAllOficina.Location = New System.Drawing.Point(19, 22)
            Me.chlAllOficina.Name = "chlAllOficina"
            Me.chlAllOficina.Size = New System.Drawing.Size(58, 15)
            Me.chlAllOficina.TabIndex = 15
            Me.chlAllOficina.Text = "Todas"
            '
            'grpPeriodo
            '
            Me.grpPeriodo.Controls.Add(Me.dtpicHasta)
            Me.grpPeriodo.Controls.Add(Me.dtpicDesde)
            Me.grpPeriodo.Controls.Add(Me.lblHasta)
            Me.grpPeriodo.Controls.Add(Me.lblDesde)
            Me.grpPeriodo.Location = New System.Drawing.Point(6, 130)
            Me.grpPeriodo.Name = "grpPeriodo"
            Me.grpPeriodo.Size = New System.Drawing.Size(342, 82)
            Me.grpPeriodo.TabIndex = 9
            Me.grpPeriodo.TabStop = False
            Me.grpPeriodo.Text = "Periódo"
            '
            'dtpicHasta
            '
            Me.dtpicHasta.CustomFormat = "dd/MM/yyyy"
            Me.dtpicHasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpicHasta.Location = New System.Drawing.Point(81, 48)
            Me.dtpicHasta.Name = "dtpicHasta"
            Me.dtpicHasta.Size = New System.Drawing.Size(136, 20)
            Me.dtpicHasta.TabIndex = 13
            '
            'dtpicDesde
            '
            Me.dtpicDesde.CustomFormat = "dd/MM/yyyy"
            Me.dtpicDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpicDesde.Location = New System.Drawing.Point(81, 22)
            Me.dtpicDesde.Name = "dtpicDesde"
            Me.dtpicDesde.Size = New System.Drawing.Size(136, 20)
            Me.dtpicDesde.TabIndex = 11
            '
            'lblHasta
            '
            Me.lblHasta.Location = New System.Drawing.Point(16, 54)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(40, 21)
            Me.lblHasta.TabIndex = 12
            Me.lblHasta.Text = "Hasta"
            '
            'lblDesde
            '
            Me.lblDesde.Location = New System.Drawing.Point(16, 28)
            Me.lblDesde.Name = "lblDesde"
            Me.lblDesde.Size = New System.Drawing.Size(56, 21)
            Me.lblDesde.TabIndex = 10
            Me.lblDesde.Text = "Desde"
            '
            'grbTypeReporte
            '
            Me.grbTypeReporte.Controls.Add(Me.chkAnulFac)
            Me.grbTypeReporte.Controls.Add(Me.chkOthers)
            Me.grbTypeReporte.Controls.Add(Me.chkAnulados)
            Me.grbTypeReporte.Controls.Add(Me.chkRefund)
            Me.grbTypeReporte.Controls.Add(Me.chkAll)
            Me.grbTypeReporte.Controls.Add(Me.rdbtDebito)
            Me.grbTypeReporte.Controls.Add(Me.rdbCredito)
            Me.grbTypeReporte.Location = New System.Drawing.Point(6, 10)
            Me.grbTypeReporte.Name = "grbTypeReporte"
            Me.grbTypeReporte.Size = New System.Drawing.Size(342, 119)
            Me.grbTypeReporte.TabIndex = 1
            Me.grbTypeReporte.TabStop = False
            Me.grbTypeReporte.Text = "Tipo de Nota"
            '
            'chkAnulFac
            '
            Me.chkAnulFac.Location = New System.Drawing.Point(19, 52)
            Me.chkAnulFac.Name = "chkAnulFac"
            Me.chkAnulFac.Size = New System.Drawing.Size(203, 15)
            Me.chkAnulFac.TabIndex = 8
            Me.chkAnulFac.Text = "Anulación de facturas"
            '
            'chkOthers
            '
            Me.chkOthers.Location = New System.Drawing.Point(19, 97)
            Me.chkOthers.Name = "chkOthers"
            Me.chkOthers.Size = New System.Drawing.Size(112, 15)
            Me.chkOthers.TabIndex = 7
            Me.chkOthers.Text = "Otros Conceptos"
            '
            'chkAnulados
            '
            Me.chkAnulados.Location = New System.Drawing.Point(19, 82)
            Me.chkAnulados.Name = "chkAnulados"
            Me.chkAnulados.Size = New System.Drawing.Size(203, 15)
            Me.chkAnulados.TabIndex = 6
            Me.chkAnulados.Text = "Anulacion de Tiquetes"
            '
            'chkRefund
            '
            Me.chkRefund.Location = New System.Drawing.Point(19, 67)
            Me.chkRefund.Name = "chkRefund"
            Me.chkRefund.Size = New System.Drawing.Size(160, 15)
            Me.chkRefund.TabIndex = 5
            Me.chkRefund.Text = "Reembolsos"
            '
            'chkAll
            '
            Me.chkAll.Checked = True
            Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAll.Location = New System.Drawing.Point(19, 37)
            Me.chkAll.Name = "chkAll"
            Me.chkAll.Size = New System.Drawing.Size(56, 15)
            Me.chkAll.TabIndex = 4
            Me.chkAll.Text = "Todas"
            '
            'rdbtDebito
            '
            Me.rdbtDebito.Location = New System.Drawing.Point(115, 15)
            Me.rdbtDebito.Name = "rdbtDebito"
            Me.rdbtDebito.Size = New System.Drawing.Size(64, 22)
            Me.rdbtDebito.TabIndex = 3
            Me.rdbtDebito.Text = "Débito"
            '
            'rdbCredito
            '
            Me.rdbCredito.Checked = True
            Me.rdbCredito.Location = New System.Drawing.Point(19, 15)
            Me.rdbCredito.Name = "rdbCredito"
            Me.rdbCredito.Size = New System.Drawing.Size(80, 22)
            Me.rdbCredito.TabIndex = 2
            Me.rdbCredito.TabStop = True
            Me.rdbCredito.Text = "Crédito"
            '
            'btnAcepta
            '
            Me.btnAcepta.Location = New System.Drawing.Point(263, 466)
            Me.btnAcepta.Name = "btnAcepta"
            Me.btnAcepta.Size = New System.Drawing.Size(75, 21)
            Me.btnAcepta.TabIndex = 18
            Me.btnAcepta.Text = "Aceptar"
            '
            'frmReportNdNc
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.grbGeneral)
            Me.Controls.Add(Me.btnAcepta)
            Me.Name = "frmReportNdNc"
            Me.Size = New System.Drawing.Size(363, 490)
            Me.Controls.SetChildIndex(Me.btnAcepta, 0)
            Me.Controls.SetChildIndex(Me.grbGeneral, 0)
            Me.grbGeneral.ResumeLayout(False)
            Me.grpIATA.ResumeLayout(False)
            Me.grpIATA.PerformLayout()
            Me.grpCustomer.ResumeLayout(False)
            Me.grpCustomer.PerformLayout()
            Me.grpSupplier.ResumeLayout(False)
            Me.grpSupplier.PerformLayout()
            Me.grpOficinas.ResumeLayout(False)
            Me.grpPeriodo.ResumeLayout(False)
            Me.grbTypeReporte.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 'Buscar
                Case 5 'Nuevo
                Case 6 'Editar
                Case 7 'Grabar
                Case 8 'Deshacer
                Case 9 'Borrar
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub rdbtDebito_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtDebito.CheckedChanged
            If rdbtDebito.Checked = True Then
                rdbCredito.Checked = False
                chkAll.Checked = False
                chkRefund.Checked = False
                chkAnulados.Checked = False
                chkAll.Enabled = False
                chkRefund.Enabled = False
                chkAnulados.Enabled = False
                chkAnulFac.Enabled = False
                chkOthers.Checked = True
            End If
        End Sub

        Private Sub rdbCredito_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbCredito.CheckedChanged
            If rdbCredito.Checked = True Then
                rdbtDebito.Checked = False
                chkAll.Checked = True
                chkRefund.Checked = False
                chkAnulados.Checked = False
                chkOthers.Checked = False
                chkAll.Enabled = True
                chkRefund.Enabled = True
                chkAnulados.Enabled = True
                chkAnulFac.Enabled = True
            End If
        End Sub

        Private Sub btnAcepta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAcepta.Click
            Dim Desde As Date
            Dim Hasta As Date
            Dim Tiponota As Integer
            Desde = dtpicDesde.Value
            Hasta = dtpicHasta.Value

            'Tipo nota
            If chkAll.Checked = True Then
                Tiponota = 0
            End If
            If chkAnulFac.Checked = True Then
                Tiponota = 1
            End If
            If chkAnulados.Checked = True Then
                Tiponota = 2
            End If
            If chkRefund.Checked = True Then
                Tiponota = 3
            End If
            If chkOthers.Checked = True Then
                Tiponota = 4
            End If

            'Oficina
            If chlAllOficina.Checked = True Then
                oficina = -1
            Else
                oficina = cboOficina.SelectedValue
            End If

            'Aerolinea
            If chkAllAerolineas.Checked = True Then
                aerolinea = -1
            Else
                If Me.txtSupplier.Tag > 0 Then
                    aerolinea = txtSupplier.Tag
                Else
                    MsgBox("Seleccione una aerolínea", MsgBoxStyle.Information, Me.Text)
                    Exit Sub
                End If
            End If

            'Cliente
            If CheckBox1.Checked = True Then
                cliente = -1
            Else
                If Me.txtCustomer.Tag > 0 Then
                    cliente = txtCustomer.Tag
                Else
                    MsgBox("Seleccione un cliente", MsgBoxStyle.Information, Me.Text)
                    Exit Sub
                End If
            End If

            'iata
            If chkAllIATA.Checked = True Then
                iata = -1
            Else
                iata = txtIATA.Text
            End If

            If rdbtDebito.Checked = True Then '' Para las NOTAS DEBITO
                Tiponota = 0
                PrintListNotesDb(Desde, Hasta, oficina, aerolinea, cliente, iata)
            Else
                PrintListNotes(Desde, Hasta, Tiponota, oficina, aerolinea, cliente, iata)
            End If
        End Sub

        Private Sub PrintListNotes(ByVal Desde As Date, ByVal Hasta As Date, ByVal Tiponota As Integer, ByVal Oficina As Integer, ByVal Aerolinea As Integer, ByVal Cliente As Integer, ByVal CodIATA As Integer)
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            'objDatabase.SPName = "usp_ReportNotes"

            Dim strReporte As String
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            strReporte = "ReportsNotes.rpt"

            'objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            'objParameters = New Collection

            'AddParameter("@FechaInicial", DbType.DateTime, Desde, ParameterDirection.Input)
            'AddParameter("@FechaFinal", DbType.DateTime, Hasta, ParameterDirection.Input)
            'AddParameter("@Tipo", DbType.Int32, Tiponota, ParameterDirection.Input)
            'AddParameter("@Sucursal", DbType.Int32, Oficina, ParameterDirection.Input)
            'AddParameter("@Aerolinea", DbType.Int32, Aerolinea, ParameterDirection.Input)
            'AddParameter("@Cliente", DbType.Int32, Cliente, ParameterDirection.Input)
            'AddParameter("@CodigoIATA", DbType.String, CodIATA, ParameterDirection.Input)

            'If objDatabase.ExecuteSP(objParameters) Then

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument

            rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Notes\" & strReporte)

            rptReport.SetParameterValue("@FechaInicial", Desde)
            rptReport.SetParameterValue("@FechaFinal", Hasta)
            rptReport.SetParameterValue("@Tipo", Tiponota)
            rptReport.SetParameterValue("@Sucursal", Oficina)
            rptReport.SetParameterValue("@Aerolinea", Aerolinea)
            rptReport.SetParameterValue("@Cliente", Cliente)
            rptReport.SetParameterValue("@CodigoIATA", CodIATA)
            rptReport.SetParameterValue("Agency", gstrtravelAgencyName)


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

            'Else

            '    MsgBox("Error al generar el reporte " & _
            '            objDatabase.ErrorNumber.ToString & _
            '            objDatabase.ErrorDescription)

            'End If

            'objDatabase = Nothing
        End Sub

        Private Function PrintListNotesDb(ByVal Desde As Date, ByVal Hasta As Date, ByVal Oficina As Integer, ByVal Aerolinea As Integer, ByVal Cliente As Integer, ByVal CodIATA As Integer)
            'Dim objDatabase As New DataBaseCompV2.clsDbOperation

            'objDatabase.SPName = "usp_ReportNotesDb"

            Dim strReporte As String
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            strReporte = "ReportNotesDb.rpt"

            'objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            'objParameters = New Collection

            'AddParameter("@FechaInicial", DbType.DateTime, Desde, ParameterDirection.Input)
            'AddParameter("@FechaFinal", DbType.DateTime, Hasta, ParameterDirection.Input)
            'AddParameter("@Tipo", DbType.Int32, -1, ParameterDirection.Input)
            'AddParameter("@Sucursal", DbType.Int32, Oficina, ParameterDirection.Input)
            'AddParameter("@Aerolinea", DbType.Int32, Aerolinea, ParameterDirection.Input)
            'AddParameter("@Cliente", DbType.Int32, Cliente, ParameterDirection.Input)
            'AddParameter("@CodigoIATA", DbType.String, CodIATA, ParameterDirection.Input)

            'If objDatabase.ExecuteSP(objParameters) Then

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument

            rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Notes\" & strReporte)

            rptReport.SetParameterValue("@FechaInicial", Desde)
            rptReport.SetParameterValue("@FechaFinal", Hasta)
            rptReport.SetParameterValue("@Tipo", -1)
            rptReport.SetParameterValue("@Sucursal", Oficina)
            rptReport.SetParameterValue("@Aerolinea", Aerolinea)
            rptReport.SetParameterValue("@Cliente", Cliente)
            rptReport.SetParameterValue("@CodigoIATA", CodIATA)
            rptReport.SetParameterValue("Agency", gstrtravelAgencyName)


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

            'Else

            '  MsgBox("Error al generar el reporte " & _
            '          objDatabase.ErrorNumber.ToString & _
            '          objDatabase.ErrorDescription)

            'End If

            'objDatabase = Nothing
        End Function

        Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged
            If chkAll.Checked = True Then
                chkRefund.Checked = False
                chkAnulados.Checked = False
                chkOthers.Checked = False
                chkAnulFac.Checked = False
            End If
        End Sub

        Private Sub chkRefund_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkRefund.CheckedChanged
            If chkRefund.Checked = True Then
                chkAll.Checked = False
                chkAnulados.Checked = False
                chkOthers.Checked = False
                chkAnulFac.Checked = False
                txtCustomer.Enabled = True
                cmdSearchCustomer.Enabled = True
                txtSupplier.Enabled = True
                cmdSearchSupplier.Enabled = True
                txtIATA.Enabled = True
            Else
                txtCustomer.Enabled = False
                cmdSearchCustomer.Enabled = False
                txtSupplier.Enabled = False
                cmdSearchSupplier.Enabled = False
                txtIATA.Enabled = False
            End If
        End Sub

        Private Sub chkAnulados_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAnulados.CheckedChanged
            If chkAnulados.Checked = True Then
                chkAll.Checked = False
                chkRefund.Checked = False
                chkOthers.Checked = False
                chkAnulFac.Checked = False
            End If
        End Sub

        Private Sub chkOthers_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkOthers.CheckedChanged
            If chkOthers.Checked = True Then
                chkAll.Checked = False
                chkRefund.Checked = False
                chkAnulados.Checked = False
                chkAnulFac.Checked = False
            End If
        End Sub

        Private Sub chlAllOficina_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chlAllOficina.CheckedChanged
            Me.cboOficina.Visible = Not Me.chlAllOficina.Checked
            'If chlAllOficina.Checked = True Then
            'oficina = -1
            'cboOficina.Visible = False
            'Else
            'cboOficina.Visible = True
            'Call mLoadTravelAgencyBranches()
            'End If
        End Sub

        Private Sub chkAllIATA_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllIATA.CheckedChanged
            Me.txtIATA.Visible = Not Me.chkAllIATA.Checked
        End Sub

        Private Sub chkAllAerolineas_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllAerolineas.CheckedChanged
            Me.txtSupplier.Visible = Not Me.chkAllAerolineas.Checked
            Me.cmdSearchSupplier.Visible = Not Me.chkAllAerolineas.Checked
        End Sub

        Private Sub mLoadTravelAgencyBranches()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim drRow As DataRow
            Dim intIndex As Integer

            dtDataTable = New DataTable("TravelAgencyBranches")
            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = Nothing

            For intIndex = 1 To gcolTravelAgencyBranches.Count
                drRow = dtDataTable.NewRow
                drRow("ID") = gcolTravelAgencyBranches.Item(intIndex).ID
                drRow("Name") = gcolTravelAgencyBranches.Item(intIndex).Name
                dtDataTable.Rows.Add(drRow)
            Next
            Me.cboOficina.DataSource = dtDataTable
            Me.cboOficina.DisplayMember = "Name"
            Me.cboOficina.ValueMember = "ID"
        End Sub

        Private Sub chkAnulFac_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAnulFac.CheckedChanged
            If chkAnulFac.Checked = True Then
                chkRefund.Checked = False
                chkAnulados.Checked = False
                chkOthers.Checked = False
                chkAll.Checked = False
            End If
        End Sub



        Private Sub cmdSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSupplier.Click
            ShowCustomerSupplierForm()
            Dim objfrmSearchCustomer As New frmCustomerSearch
        End Sub

        Private Sub ShowCustomerSupplierForm()
            Dim objFormSearchCustomer As New frmCustomerSearch

            objFormSearchCustomer.ThirdPartyTypeID = 2
            objFormSearchCustomer.LastName = True
            objFormSearchCustomer.SearchName = "Buscar Proveedor"
            objFormSearchCustomer.ShowDialog()

            If objFormSearchCustomer.OK = True Then
                Me.txtSupplier.Text = objFormSearchCustomer.ThirdPartyName
                Me.txtSupplier.Tag = objFormSearchCustomer.SupplierID
            Else
                Me.txtSupplier.Text = ""
            End If

            objFormSearchCustomer = Nothing
        End Sub

        Private Sub cmdSearchCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchCustomer.Click
            ShowCustomerSearchForm()
        End Sub

        Private Sub ShowCustomerSearchForm()
            Dim ofrmSearch As New frmCustomerSearch
            Const CUSTOMER As Integer = 1
            ofrmSearch.ThirdPartyTypeID = CUSTOMER
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                PopulateCustomer()
            End If
            ofrmSearch = Nothing
        End Sub

        Private Function PopulateCustomer()
            txtCustomer.Text =  IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
            txtCustomer.Tag = objCustomer.ID
        End Function

        Private Sub txtCustomer_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomer.Leave
            If Len(txtCustomer.Text) > 2 Then
                objCustomer = New Customer.clsCustomer
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = txtCustomer.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()

                        PopulateCustomer()
                    End With
                Catch ex As Exception
                    objCustomer = Nothing
                    ShowCustomerSearchForm()
                End Try
            End If
        End Sub

        Private Sub txtSupplier_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSupplier.Leave
            If Len(txtSupplier.Text) > 2 Then
                objCustomer = New Customer.clsCustomer
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = txtSupplier.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()

                        Me.txtSupplier.Text =  IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
                        Me.txtSupplier.Tag = objCustomer.ID
                    End With
                Catch ex As Exception
                    objCustomer = Nothing
                    ShowCustomerSearchForm()
                End Try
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

        Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
            Me.txtCustomer.Visible = Not Me.CheckBox1.Checked
            Me.cmdSearchCustomer.Visible = Not Me.CheckBox1.Checked
        End Sub

        Private Sub frmReportNdNc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'frmPrim = Me.ParentForm
            mLoadTravelAgencyBranches()
        End Sub
    End Class

End Namespace
