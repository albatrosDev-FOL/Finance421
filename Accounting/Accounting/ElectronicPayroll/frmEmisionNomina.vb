Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO
Imports IntegraServices.Mercado.Innapsis
Imports System.Globalization

'Autor:             Manuel Borroto
'Fecha Creacion:    17/03/2004
'Proposito:         Captura y modificación de movimientos contables
'Modificado por:    Ing. Daniel Alexander Torres De Janón
'Fecha Modificado:  20/05/2004 
Namespace Accounting
    Public Class frmEmisionNomina
        'Inherits System.Windows.Forms.Form
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)

        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private objAccount As Accounts.clsAccounts
        Private objDateOfClosing As CountableMovement.clDateOfClosing
        Private objMovement As New CountableMovement.clsCountableMovement
        Private dsModMovement As CountableMovement.dsCountableMovement
        Private dsMovement As DataSet
        Private dsSupplier As DataSet

        Private dsXmlPayroll As DataSet

        ''variables respuesta servicio

        Dim documentoEmpleado As String
        Dim documentoPayroll As String
        Private idPayrollByEmployee As Integer
        Private typePayroll As Integer
        Dim idpayroll As Integer

        Private xmlrequest As String
        Private daterequest As DateTime
        Private state As Integer
        Private dateresponde As DateTime
        Private jsresponse As String

        Private xmlPayroll As String
        Private urlservicio As String
        Private tokenServicico As String


        Private frmPrim As frmMain
        Private mintRowCount As Integer
        Private typeMov As String
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private mintThirdID As Integer
        Private mintAccId As Integer
        Private dvActualDocument As DataView
        Private datClosed As Date
        Private dsDelMovement As New CountableMovement.dsCountableMovement
        Private mblnActiva As Boolean
        Private blnNew As Boolean

        Private dsListEmployees As DataSet

        Private mdsNominaEmpleados As DataSet

        Private dsAccruedAndDedution As DataSet

        Private idEmployee As Integer

        Private blnModify As Boolean
        Private minLogTransaction As Integer
        Friend WithEvents DsRolOpcion1 As Rol.dsRolOpcion
        Friend WithEvents DsRolOpcion2 As Rol.dsRolOpcion
        Friend WithEvents tabList As TabPage
        Friend WithEvents DataGridTextBoxColumn23 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn1 As DataGridTextBoxColumn

        Friend WithEvents tabSelectListDetail As TabControl
        Friend WithEvents grdListNomina As DataGrid
        Friend WithEvents DataGridTableStyle1 As DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn11 As DataGridTextBoxColumn
        Friend WithEvents DataGridBoolColumn1 As DataGridBoolColumn
        Friend WithEvents DataGridTextBoxColumn9 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As DataGridTextBoxColumn
        Friend WithEvents UbtnImprimir As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnEnviarNomina As IntegraMenuUserC.uscIntegraBoton
        Private intOfiOriginal As Integer = 0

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

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEmisionNomina))
            Me.DsRolOpcion1 = New Rol.dsRolOpcion()
            Me.DsRolOpcion2 = New Rol.dsRolOpcion()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.UbtnImprimir = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnEnviarNomina = New IntegraMenuUserC.uscIntegraBoton()
            Me.grdListNomina = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabSelectListDetail = New System.Windows.Forms.TabControl()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridBoolColumn1 = New System.Windows.Forms.DataGridBoolColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            CType(Me.DsRolOpcion1, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.DsRolOpcion2, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabList.SuspendLayout()
            CType(Me.grdListNomina, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabSelectListDetail.SuspendLayout()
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
            'DsRolOpcion1
            '
            Me.DsRolOpcion1.DataSetName = "dsRolOpcion"
            Me.DsRolOpcion1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
            '
            'DsRolOpcion2
            '
            Me.DsRolOpcion2.DataSetName = "dsRolOpcion"
            Me.DsRolOpcion2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.UbtnImprimir)
            Me.tabList.Controls.Add(Me.btnEnviarNomina)
            Me.tabList.Controls.Add(Me.grdListNomina)
            Me.tabList.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(757, 453)
            Me.tabList.TabIndex = 1
            Me.tabList.Text = "Lista"
            '
            'UbtnImprimir
            '
            Me.UbtnImprimir.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.UbtnImprimir.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.UbtnImprimir.Location = New System.Drawing.Point(661, 387)
            Me.UbtnImprimir.Margin = New System.Windows.Forms.Padding(2)
            Me.UbtnImprimir.Name = "UbtnImprimir"
            Me.UbtnImprimir.Size = New System.Drawing.Size(68, 22)
            Me.UbtnImprimir.TabIndex = 10010
            Me.UbtnImprimir.Text = "Imprimir"
            '
            'btnEnviarNomina
            '
            Me.btnEnviarNomina.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.btnEnviarNomina.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnEnviarNomina.Location = New System.Drawing.Point(541, 387)
            Me.btnEnviarNomina.Margin = New System.Windows.Forms.Padding(2)
            Me.btnEnviarNomina.Name = "btnEnviarNomina"
            Me.btnEnviarNomina.Size = New System.Drawing.Size(116, 22)
            Me.btnEnviarNomina.TabIndex = 10009
            Me.btnEnviarNomina.Text = "Enviar nómina"
            '
            'grdListNomina
            '
            Me.grdListNomina.AllowNavigation = False
            Me.grdListNomina.DataMember = ""
            Me.grdListNomina.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListNomina.Location = New System.Drawing.Point(0, 0)
            Me.grdListNomina.Name = "grdListNomina"
            Me.grdListNomina.Size = New System.Drawing.Size(754, 368)
            Me.grdListNomina.TabIndex = 10008
            Me.grdListNomina.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            Me.grdListNomina.TabStop = False
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListNomina
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn8})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Nombre del empleado"
            Me.DataGridTextBoxColumn1.ReadOnly = True
            Me.DataGridTextBoxColumn1.Width = 200
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "No. Identificación"
            Me.DataGridTextBoxColumn2.ReadOnly = True
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Numero Nómina"
            Me.DataGridTextBoxColumn3.ReadOnly = True
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Valor Total"
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Estado"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "id"
            Me.DataGridTextBoxColumn7.Width = 0
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "tipo"
            Me.DataGridTextBoxColumn8.Width = 0
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Format = ""
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.Width = -1
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.Width = -1
            '
            'tabSelectListDetail
            '
            Me.tabSelectListDetail.Controls.Add(Me.tabList)
            Me.tabSelectListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabSelectListDetail.Location = New System.Drawing.Point(0, 59)
            Me.tabSelectListDetail.Name = "tabSelectListDetail"
            Me.tabSelectListDetail.SelectedIndex = 0
            Me.tabSelectListDetail.Size = New System.Drawing.Size(765, 479)
            Me.tabSelectListDetail.TabIndex = 0
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.Width = 75
            '
            'DataGridBoolColumn1
            '
            Me.DataGridBoolColumn1.Width = -1
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "idnominaempleado"
            Me.DataGridTextBoxColumn9.Width = 0
            '
            'frmEmisionNomina
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabSelectListDetail)
            Me.Name = "frmEmisionNomina"
            Me.Size = New System.Drawing.Size(765, 538)
            Me.Controls.SetChildIndex(Me.tabSelectListDetail, 0)
            CType(Me.DsRolOpcion1, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.DsRolOpcion2, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabList.ResumeLayout(False)
            CType(Me.grdListNomina, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabSelectListDetail.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmMovement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            ' el período inicial por defecto es la última fecha de cierre + 1

            LoadData()
            Me.tabSelectListDetail.SelectedTab = Me.tabList

        End Sub

        Private Sub NewDocument()


        End Sub


        Private Sub LoadData()

            ' solo visualización detalle, poner que la grilla tenga registro
            If Me.tabSelectListDetail.SelectedTab.Name = "tabList" Then

                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)

                Dim objAccruedAndDedution As New Transactions.clsTransactionPayroll
                objAccruedAndDedution.UdlFileName = gstrBackOfficeUDLName

                ' traer de la busqueda
                Dim NominaEmpleados As New Transactions.clsTransactionPayroll
                NominaEmpleados.UdlFileName = gstrBackOfficeUDLName
                NominaEmpleados.Busqueda = 2
                Try
                    NominaEmpleados.SearchNominaEmpleados()
                    mdsNominaEmpleados = NominaEmpleados.NominaEmpleados

                    Me.grdListNomina.DataSource = mdsNominaEmpleados.Tables(0)
                    Me.grdListNomina.TableStyles(0).MappingName = mdsNominaEmpleados.Tables(0).TableName
                    Me.grdListNomina.TableStyles(0).GridColumnStyles(0).MappingName = "nombre"
                    Me.grdListNomina.TableStyles(0).GridColumnStyles(1).MappingName = "Documento"
                    Me.grdListNomina.TableStyles(0).GridColumnStyles(2).MappingName = "NumeroNomina"
                    Me.grdListNomina.TableStyles(0).GridColumnStyles(3).MappingName = "fecha"
                    Me.grdListNomina.TableStyles(0).GridColumnStyles(4).MappingName = "total"
                    Me.grdListNomina.TableStyles(0).GridColumnStyles(5).MappingName = "Estado"
                    Me.grdListNomina.TableStyles(0).GridColumnStyles(6).MappingName = "id"
                    Me.grdListNomina.TableStyles(0).GridColumnStyles(7).MappingName = "tipo"
                    Me.grdListNomina.TableStyles(0).GridColumnStyles(7).MappingName = "idnominaempleado"

                    'mintRowCount = grdListNominaEmpleados.Tables(0).Rows.Count - 1

                Catch ex As Exception

                    MsgBox("Error al listar " & ex.Message)

                End Try
            End If




            ' lista
            If Me.tabSelectListDetail.SelectedTab.Name = "tabList" Then
                ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
            End If

            If Me.tabSelectListDetail.SelectedTab.Name = "tabSelect" Then
                ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False   'primero
                ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False   'anterior
                ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False   'siguiente
                ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False   'ultimo
            End If

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListNomina)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListNomina)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListNomina, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListNomina, mintRowCount)
                Case 4 'Buscar
                    'Call Search()
                Case 5 'Nuevo
                    'Call NewDocument()
                Case 6 'Editar
                    'Call EditDocument()
                    'Dim oo As Object
                    'Dim ii As System.EventArgs
                    'tabSelectListDetail_Click(oo, ii)
                Case 7 'Grabar
                    'Call SaveDocument()

                Case 9 'Eliminar
                    'Call DeleteDocument()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub SaveDocument()

            LoadData()

        End Sub

        Private Sub btnEnviarNomina_Click(sender As Object, e As EventArgs) Handles btnEnviarNomina.Click
            If mdsNominaEmpleados.Tables(0).Rows.Count > 0 Then
                Call ConfigService()
                For Each row As DataRow In mdsNominaEmpleados.Tables(0).Rows

                    documentoEmpleado = row("Documento")
                    documentoPayroll = row("NumeroNomina")
                    typePayroll = row("tipo")
                    idpayroll = row("id")
                    Call ConfigXmlPayroll(documentoEmpleado, documentoPayroll, typePayroll)

                    Call SendPayrollByEmployee(urlservicio, xmlPayroll, tokenServicico)
                Next row
            End If
        End Sub


        Private Sub SendPayrollByEmployee(ByVal urlservice As String, ByVal xml As String, ByVal headerToken As String)
            Try
                daterequest = DateTime.Now()
                Dim ElectronicPayroll As New IntegraServices.Mercado.Innapsis.SvcInnapsisPayroll

                Dim dsresponse As New IntegraServices.Mercado.Innapsis.Model.ResponsePayroll
                dsresponse = ElectronicPayroll.SendPayrollByEmployee(urlservice, xml, headerToken)

                dateresponde = DateTime.Now()
                Dim cune As String

                If (dsresponse.succeeded) Then
                    cune = dsresponse.cune.ToString()
                Else
                    cune = ""
                End If

                Call SaveLogsAndCune(cune, dsresponse.succeeded, dsresponse.reason.ToString(), dsresponse.messages.ToString(), dsresponse.jsonresponse.ToString())

            Catch ex As Exception
                MsgBox("Error al listar " & ex.Message)
            End Try

        End Sub

        Private Sub SaveLogsAndCune(ByVal cune As String, ByVal succeeded As Boolean, ByVal reason As String, ByVal messages As String, ByVal jsonresponse As String)

            Dim state As Integer = 0

            If succeeded Then
                state = 1
                Dim objupdatecune As New Transactions.clsTransactionPayroll
                objupdatecune.UdlFileName = gstrBackOfficeUDLName
                objupdatecune.IdPayroll = idpayroll
                objupdatecune.DocumentPayroll = documentoPayroll
                objupdatecune.cunepayroll = cune

                objupdatecune.updateCunePayroll()
                ''dsXmlPayroll = objupdatecune.ConfigXmlPayroll
            End If

            Dim objsavelog As New Transactions.clsTransactionPayroll
            objsavelog.UdlFileName = gstrBackOfficeUDLName
            objsavelog.xmlrequest = xmlPayroll
            objsavelog.daterequest = daterequest
            objsavelog.state = state
            objsavelog.dateresponde = dateresponde
            objsavelog.DocumentPayroll = documentoPayroll
            objsavelog.jsresponse = jsonresponse

            objsavelog.savelogpayroll()


        End Sub

        Private Sub ConfigXmlPayroll(ByVal documentoEmpleado As String, ByVal documentoPayroll As String, ByVal typePayroll As Integer)

            Dim objxmlpayroll As New Transactions.clsTransactionPayroll
            objxmlpayroll.UdlFileName = gstrBackOfficeUDLName
            objxmlpayroll.DocumentEmployee = documentoEmpleado
            objxmlpayroll.DocumentPayroll = documentoPayroll

            objxmlpayroll.ListConfigXmlPayroll()
            dsXmlPayroll = objxmlpayroll.ConfigXmlPayroll

            Try
                Dim getxmlpayroll As New XmlPayroll
                getxmlpayroll.dsxmlpayroll = dsXmlPayroll

                getxmlpayroll.getxmlPayroll(typePayroll)
                xmlPayroll = getxmlpayroll.strgetxmlPayrollfull

            Catch ex As Exception
                MsgBox("Error al generar xml " & ex.Message)
            End Try
        End Sub


        Private Sub ConfigService()
            Dim configServicio As New Transactions.clsTransactionPayroll
            configServicio.UdlFileName = gstrBackOfficeUDLName
            Try
                configServicio.ListConfigServicio()
                dsSupplier = configServicio.ConfgiServicio

                If Not dsSupplier Is Nothing Then
                    If dsSupplier.Tables.Count > 0 Then
                        Me.urlservicio = dsSupplier.Tables(0).Rows(0)("URL").ToString()
                        Me.tokenServicico = dsSupplier.Tables(0).Rows(0)("headerToken").ToString()
                    End If
                End If
            Catch ex As Exception

                MsgBox("Error al listar  datos servicio" & ex.Message)
            End Try
        End Sub



        Private ObjElectronicPayroll As SvcInnapsisPayroll
        Public Property ElectronicPayroll() As SvcInnapsisPayroll
            Get
                Return ObjElectronicPayroll
            End Get
            Set(ByVal value As SvcInnapsisPayroll)
                ObjElectronicPayroll = value
            End Set
        End Property

        Private Sub UbtnImprimir_Click(sender As Object, e As EventArgs) Handles UbtnImprimir.Click

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim strTitulo As String = ""
            Try

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptEmployesIden.rpt")

                rptReport.SetParameterValue("Agency", gintTravelAgencyBranchID)
                strTitulo = "Lista de nominas"

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Nomina", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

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


        End Sub
    End Class
End Namespace







