Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared
Imports System.Runtime.InteropServices
Imports System.IO

Namespace Billing_IO
    Public Class frmPrintInvoiceTravelAgencyBranch

        Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents cmdPrintInvoice As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cboListTravelAgencyBranch As System.Windows.Forms.ComboBox
        Friend WithEvents OptInvoiceNumber As System.Windows.Forms.RadioButton
        Friend WithEvents txtInvoiceNumber As System.Windows.Forms.TextBox
        Friend WithEvents CmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents OptTicketNumber As System.Windows.Forms.RadioButton
        Friend WithEvents TxtSerie As System.Windows.Forms.TextBox
        Friend WithEvents TxtNumero As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents TxtPrefix As System.Windows.Forms.TextBox
        Friend WithEvents CmbListInvoice As System.Windows.Forms.ComboBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.cmdPrintInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.CmbListInvoice = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.TxtPrefix = New System.Windows.Forms.TextBox()
            Me.CmdSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.OptTicketNumber = New System.Windows.Forms.RadioButton()
            Me.TxtSerie = New System.Windows.Forms.TextBox()
            Me.TxtNumero = New System.Windows.Forms.TextBox()
            Me.OptInvoiceNumber = New System.Windows.Forms.RadioButton()
            Me.txtInvoiceNumber = New System.Windows.Forms.TextBox()
            Me.cboListTravelAgencyBranch = New System.Windows.Forms.ComboBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'cmdPrintInvoice
            '
            Me.cmdPrintInvoice.Location = New System.Drawing.Point(220, 205)
            Me.cmdPrintInvoice.Name = "cmdPrintInvoice"
            Me.cmdPrintInvoice.Size = New System.Drawing.Size(90, 27)
            Me.cmdPrintInvoice.TabIndex = 1
            Me.cmdPrintInvoice.Text = "Aceptar"
            '
            'cmdClose
            '
            Me.cmdClose.Location = New System.Drawing.Point(317, 205)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(90, 27)
            Me.cmdClose.TabIndex = 5
            Me.cmdClose.Text = "Cancelar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.CmbListInvoice)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.TxtPrefix)
            Me.GroupBox1.Controls.Add(Me.CmdSearch)
            Me.GroupBox1.Controls.Add(Me.OptTicketNumber)
            Me.GroupBox1.Controls.Add(Me.TxtSerie)
            Me.GroupBox1.Controls.Add(Me.TxtNumero)
            Me.GroupBox1.Controls.Add(Me.OptInvoiceNumber)
            Me.GroupBox1.Controls.Add(Me.txtInvoiceNumber)
            Me.GroupBox1.Controls.Add(Me.cboListTravelAgencyBranch)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 1)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(420, 186)
            Me.GroupBox1.TabIndex = 15
            Me.GroupBox1.TabStop = False
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(25, 122)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(58, 19)
            Me.Label3.TabIndex = 20
            Me.Label3.Text = "Factura:"
            '
            'CmbListInvoice
            '
            Me.CmbListInvoice.Enabled = False
            Me.CmbListInvoice.Location = New System.Drawing.Point(173, 119)
            Me.CmbListInvoice.Name = "CmbListInvoice"
            Me.CmbListInvoice.Size = New System.Drawing.Size(170, 24)
            Me.CmbListInvoice.TabIndex = 19
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(25, 153)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 19)
            Me.Label1.TabIndex = 18
            Me.Label1.Text = "Prefijo:"
            '
            'TxtPrefix
            '
            Me.TxtPrefix.Location = New System.Drawing.Point(173, 150)
            Me.TxtPrefix.Name = "TxtPrefix"
            Me.TxtPrefix.Size = New System.Drawing.Size(170, 22)
            Me.TxtPrefix.TabIndex = 17
            '
            'CmdSearch
            '
            Me.CmdSearch.Location = New System.Drawing.Point(350, 88)
            Me.CmdSearch.Name = "CmdSearch"
            Me.CmdSearch.Size = New System.Drawing.Size(39, 24)
            Me.CmdSearch.TabIndex = 16
            Me.CmdSearch.Text = "..."
            '
            'OptTicketNumber
            '
            Me.OptTicketNumber.Location = New System.Drawing.Point(29, 90)
            Me.OptTicketNumber.Name = "OptTicketNumber"
            Me.OptTicketNumber.Size = New System.Drawing.Size(144, 18)
            Me.OptTicketNumber.TabIndex = 15
            Me.OptTicketNumber.Text = "Número de Tiquetete"
            '
            'TxtSerie
            '
            Me.TxtSerie.Location = New System.Drawing.Point(173, 89)
            Me.TxtSerie.Name = "TxtSerie"
            Me.TxtSerie.Size = New System.Drawing.Size(67, 22)
            Me.TxtSerie.TabIndex = 14
            '
            'TxtNumero
            '
            Me.TxtNumero.Location = New System.Drawing.Point(247, 89)
            Me.TxtNumero.Name = "TxtNumero"
            Me.TxtNumero.Size = New System.Drawing.Size(96, 22)
            Me.TxtNumero.TabIndex = 13
            '
            'OptInvoiceNumber
            '
            Me.OptInvoiceNumber.Checked = True
            Me.OptInvoiceNumber.Location = New System.Drawing.Point(29, 60)
            Me.OptInvoiceNumber.Name = "OptInvoiceNumber"
            Me.OptInvoiceNumber.Size = New System.Drawing.Size(144, 18)
            Me.OptInvoiceNumber.TabIndex = 12
            Me.OptInvoiceNumber.TabStop = True
            Me.OptInvoiceNumber.Text = "Número de Factura "
            '
            'txtInvoiceNumber
            '
            Me.txtInvoiceNumber.Location = New System.Drawing.Point(173, 59)
            Me.txtInvoiceNumber.Name = "txtInvoiceNumber"
            Me.txtInvoiceNumber.Size = New System.Drawing.Size(173, 22)
            Me.txtInvoiceNumber.TabIndex = 11
            '
            'cboListTravelAgencyBranch
            '
            Me.cboListTravelAgencyBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranch.Location = New System.Drawing.Point(90, 28)
            Me.cboListTravelAgencyBranch.Name = "cboListTravelAgencyBranch"
            Me.cboListTravelAgencyBranch.Size = New System.Drawing.Size(313, 24)
            Me.cboListTravelAgencyBranch.TabIndex = 5
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(25, 31)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(63, 17)
            Me.Label2.TabIndex = 3
            Me.Label2.Text = "Sucursal"
            '
            'frmPrintInvoiceTravelAgencyBranch
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(424, 239)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdClose)
            Me.Controls.Add(Me.cmdPrintInvoice)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmPrintInvoiceTravelAgencyBranch"
            Me.Text = "Imprimir Facturas con Prefijo"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private dsInvoice As DataSet
        Private frmPrim As frmMain
        Private objParameters As Collection

        Dim MontoLetras As String
        Dim oparams As Collection


        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            Me.Close()
        End Sub

        Private Sub cmdPrintInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrintInvoice.Click

            Dim odb As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim sttrName As String
            Dim strReport As String
            Dim Formato As String
            Dim AgyBranchId As String
            Dim ImpOrg As Boolean
            Dim strSp As String

            If mValidate() = True Then

                Try

                    Const INVOICEFORMAT As Integer = 1
                    odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
                    odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
                    oparams = New Collection

                    AddParameter("@travelagencybranchId", Me.cboListTravelAgencyBranch.SelectedValue, DbType.Int64)
                    odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                    odb.SPName = "sp_ListInvoiceFormats"
                    If odb.ExecuteSP(oparams) Then
                        strReport = odb.Dataset.Tables(0).Rows(0).Item("ReportPath")
                        'sttrName = odb.Dataset.Tables(0).Rows(0).Item("ReportName")
                        strSp = odb.Dataset.Tables(0).Rows(0).Item("sp")
                    End If

                    AgyBranchId = Me.cboListTravelAgencyBranch.SelectedValue
                    sttrName = "rptFacturaBTIBlankDsPrefix.rpt"

                    If Me.OptInvoiceNumber.Checked = True Then
                        Call PrintInvoice(Me.txtInvoiceNumber.Text, Me.txtInvoiceNumber.Text,
                                            sttrName, sttrName, strSp, AgyBranchId, ImpOrg)

                    ElseIf Me.OptTicketNumber.Checked = True Then
                        Call PrintInvoice(Me.CmbListInvoice.Text, Me.CmbListInvoice.Text,
                                            sttrName, sttrName, strSp, AgyBranchId, ImpOrg)
                    End If

                Catch ex As Exception

                    MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            End If

        End Sub

        Private Function mValidate() As Boolean
            Dim oinvoice As New Billing.clsInvoice
            Dim blnOK As Boolean


            oinvoice.UdlFileName = gstrBackOfficeUDLName
            oinvoice.TravelAgencyBranchId = Me.cboListTravelAgencyBranch.SelectedValue

            mValidate = True

            If Me.OptInvoiceNumber.Checked = True Then
                If Len(Me.txtInvoiceNumber.Text) = 0 Then
                    MessageBox.Show("Falta digitar el Numero de la Factura", "Imprimir Factura", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    mValidate = False

                    Exit Function
                End If
            End If

            If Me.OptTicketNumber.Checked = True Then
                If Me.CmbListInvoice.DataSource.Rows.Count < -1 Then
                    MessageBox.Show("No se encontro factura asociada a ese boleto", "Imprimir Factura", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    mValidate = False

                    Exit Function
                End If
            End If

            If Len(Me.TxtPrefix.Text) = 0 Then
                MessageBox.Show("Falta digitar el prefijo de la factura", "Imprimir Factura", MessageBoxButtons.OK, MessageBoxIcon.Information)

                mValidate = False

                Exit Function

            End If

            If Me.OptInvoiceNumber.Checked = True Then
                oinvoice.Number = Me.txtInvoiceNumber.Text
                Me.dsInvoice = oinvoice.ListInvoiceByNumber()
                If dsInvoice.Tables(0).Rows.Count = 0 Then
                    MessageBox.Show("No se encontro Factura asociada a esa sucursal", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    mValidate = False

                    Exit Function

                End If
            End If

        End Function

        Private Sub frmPrintInvoiceTravelAgencyBranch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call ListTravelAgencyBranches()
        End Sub

        Private Sub ListTravelAgencyBranches()
            Dim objTravelagencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBrnche As DataSet

            With objTravelagencyBranches
                .UdlFileName = gstrBackOfficeUDLName
                .Name = ""
                dsTravelAgencyBrnche = .List
            End With

            With Me.cboListTravelAgencyBranch
                .DataSource = dsTravelAgencyBrnche.Tables(0)
                .DisplayMember = "Name"
                .ValueMember = "ID"
            End With

        End Sub

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            ' manuel
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oparams.Add(oParam)

        End Function

        Private Sub OptTicketNumber_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles OptTicketNumber.CheckedChanged
            If Me.OptTicketNumber.Checked = True Then
                Me.TxtSerie.Enabled = True
                Me.TxtNumero.Enabled = True
                Me.TxtNumero.Text = ""
                Me.TxtSerie.Text = ""
                Me.CmbListInvoice.Enabled = True
                Me.CmdSearch.Enabled = True

                Me.txtInvoiceNumber.Enabled = False
                Me.txtInvoiceNumber.Text = ""

            End If

        End Sub

        Private Sub OptInvoiceNumber_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles OptInvoiceNumber.CheckedChanged
            If Me.OptInvoiceNumber.Checked = True Then
                Me.txtInvoiceNumber.Enabled = True
                Me.txtInvoiceNumber.Text = ""

                Me.TxtSerie.Enabled = False
                Me.TxtNumero.Enabled = False
                Me.CmbListInvoice.Enabled = False
                Me.CmdSearch.Enabled = False
                Me.TxtNumero.Text = ""
                Me.TxtSerie.Text = ""
                Me.CmbListInvoice.DataSource = Nothing

            End If

        End Sub

        Private Sub CmdSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmdSearch.Click
            Dim oinvoice As New Billing.clsInvoice

            If Len(Trim(TxtSerie.Text)) = 0 Or Len(Trim(TxtNumero.Text)) = 0 Then
                MessageBox.Show("Debe digitar serie y numero de tiquete", "Busqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            oinvoice.TravelAgencyBranchId = Me.cboListTravelAgencyBranch.SelectedValue
            oinvoice.UdlFileName = gstrBackOfficeUDLName

            Me.dsInvoice = oinvoice.ListByTicket1(Trim(TxtSerie.Text), Trim(TxtNumero.Text))
            If Not IsNothing(dsInvoice) Then
                If dsInvoice.Tables(0).Rows.Count = 0 Then
                    MessageBox.Show("Factura no Encontrada", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.TxtNumero.Text = ""
                Else
                    With Me.CmbListInvoice
                        .DataSource = Me.dsInvoice.Tables(0)
                        .DisplayMember = "InvoiceNumber"
                        .ValueMember = "TravelAgyBranchId"
                        .Enabled = True
                    End With
                End If
            Else
                MessageBox.Show("Factura no Encontrada", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End If

        End Sub
        'Function PrintInvoice
        'OBj: imprimir las facturas
        'InitialInvoiceNumber:Número de factura inicial a imprimir
        'EndInvoiceNumber:Número de factura final a imprimir
        'ReportName: Nombre del reporte a usar
        'Format: nombre del formato a usar
        'Sp Nombre del Store Procedure en el caso de ser ADO
        '
        Private Function PrintInvoice(ByVal InitialInvoiceNumber As String, ByVal EndInvoiceNumber As String, ByVal ReportName As String, ByVal Format As String, ByVal SP As String, ByVal AgyBranchId As String, ByVal vOriginal As Boolean)

            '' aqui nunca se imprimen facturas resumidas
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField

            Dim crParamDefs As CrystalDecisions.Shared.ParameterFields
            Dim crParamDef As CrystalDecisions.Shared.ParameterFields


            Try
                'If IsADOReport(Format) = False Then

                'rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Billing\" & ReportName)
                'rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                'rptReport.SetParameterValue("@InitialInvoiceNumber", InitialInvoiceNumber)
                'rptReport.SetParameterValue("@EndInvoiceNumber", EndInvoiceNumber)
                'rptReport.SetParameterValue("@travelagencybranchId", AgyBranchId.ToString)

                ''epiraneque Control de impresión factura en original o copia, 13/09/2006
                'If ReportName = "rptFacturaPanturismo.rpt" Then
                '  rptReport.SetParameterValue("@Original", vOriginal)
                'End If

                'Dim objfrmReportView As frmReportView
                'objfrmReportView = New frmReportView
                'objfrmReportView.Tittle = me.tittle
                'objfrmReportView.Source = rptReport
                'objfrmReportView.Show()
                'objfrmReportView = Nothing
                'Else

                Dim dsFac As New DataSet
                Dim objDatabase1 As New DataBaseCompV2.clsDbOperation

                objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase1.SPName = SP
                objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InvoiceIni", DbType.String, InitialInvoiceNumber, ParameterDirection.Input)
                AddParameter("@InvoiceFin", DbType.String, EndInvoiceNumber, ParameterDirection.Input)
                AddParameter("@TravelAgyBranchId", DbType.Int32, AgyBranchId, ParameterDirection.Input)

                ' Validacion de control de mensaje de copia en factura
                Dim objBranchParameter As New appAgyBranchParameter.AppAgyBranchParameter
                objBranchParameter.ParameterId = 10
                objBranchParameter.TravelAgencyBranchId = CInt(AgyBranchId)
                objBranchParameter.UdlFileName = gstrBackOfficeUDLName
                objBranchParameter.GetParameterValue()
                If objBranchParameter.booleanValue Then
                    rptReport.SetParameterValue("@Original", vOriginal)
                    'rptReport.SetParameterValue("@Manual", Me.impManual)
                End If
                objBranchParameter = Nothing

                'If ReportName = "rptFacturaPanturismo.rpt" Then
                '    AddParameter("@Original", DbType.Boolean, vOriginal, ParameterDirection.Input)
                'End If

                If objDatabase1.ExecuteSP(objParameters) Then
                    dsFac = objDatabase1.Dataset
                    Dim row As DataRow
                    Dim strFac As String
                    Dim strMoneda As String

                    strFac = ""
                    For Each row In dsFac.Tables(0).Rows
                        If row.Item("InvoiceNumber") <> strFac Then
                            strMoneda = row.Item("CoinIATACode")
                            strFac = row.Item("InvoiceNumber")
                            MontoLetras = ValorLetras(row.Item("totFactura"), strMoneda)
                        End If
                        row.BeginEdit()
                        row.Item("Monto") = MontoLetras
                        row.EndEdit()
                    Next
                    Dim rptReport1 As New ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                    rptReport1.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Billing\" & ReportName)
                    rptReport1.SetParameterValue("Prefix", Me.TxtPrefix.Text)

                    tbCurrent = rptReport1.Database.Tables(0)
                    tbCurrent.SetDataSource(dsFac.Tables(0))

                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    objfrmReportView.MdiParent = frmPrim
                    objfrmReportView.Source = rptReport1
                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                    'PrintDocument(rptReport1)
                End If
                'End If
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte ", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Function

        '
        'Function IsADOReport
        'OBj: Obtener si un reporte es elaborado haciendo uso de ADO o No
        'Format: Nombre del formato a consultar
        '

        Private Function IsADOReport(ByVal Format As String) As Boolean
            Dim odb As New DataBaseCompV2.clsDbOperation
            Dim IsADO As Boolean
            Dim strSP As String
            Dim row As DataRow
            Dim dsFormts As DataSet
            Dim strReportName As String


            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            oparams = New Collection
            AddParameter("@travelagencybranchId", Me.cboListTravelAgencyBranch.SelectedValue, DbType.Int64)

            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.SPName = "sp_ListInvoiceFormats"
            If odb.ExecuteSP(oparams) Then
                dsFormts = odb.Dataset
                For Each row In dsFormts.Tables(0).Rows
                    If row.Item("ReportName") = Format Then
                        IsADO = row.Item("IsADO")
                    End If
                Next

            End If
            Return IsADO
        End Function

        Private Sub TxtSerie_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TxtSerie.TextChanged
            If Len(TxtSerie.Text) = 4 Then TxtNumero.Focus()
        End Sub

    End Class
End Namespace

