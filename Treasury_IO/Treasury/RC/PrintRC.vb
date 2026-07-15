Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class PrintRC
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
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
        Friend WithEvents grbRCToPrint As System.Windows.Forms.GroupBox
        Friend WithEvents cboInitialRC As System.Windows.Forms.ComboBox
        Friend WithEvents cboFinalRC As System.Windows.Forms.ComboBox
        Friend WithEvents lblInitialRC As System.Windows.Forms.Label
        Friend WithEvents lblFinalRC As System.Windows.Forms.Label
        Friend WithEvents btnPrint As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PrintRC))
            Me.grbRCToPrint = New System.Windows.Forms.GroupBox()
            Me.lblFinalRC = New System.Windows.Forms.Label()
            Me.btnPrint = New IntegraMenuUserC.uscIntegraBoton()
            Me.cboFinalRC = New System.Windows.Forms.ComboBox()
            Me.lblInitialRC = New System.Windows.Forms.Label()
            Me.cboInitialRC = New System.Windows.Forms.ComboBox()
            Me.grbRCToPrint.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
            'Me.imageList1.Images.SetKeyName(0, "add.png")
            'Me.imageList1.Images.SetKeyName(1, "back.png")
            'Me.imageList1.Images.SetKeyName(2, "cancel.png")
            'Me.imageList1.Images.SetKeyName(3, "delete.png")
            'Me.imageList1.Images.SetKeyName(4, "edit.png")
            'Me.imageList1.Images.SetKeyName(5, "i.png")
            'Me.imageList1.Images.SetKeyName(6, "next.png")
            'Me.imageList1.Images.SetKeyName(7, "play.png")
            'Me.imageList1.Images.SetKeyName(8, "save.png")
            'Me.imageList1.Images.SetKeyName(9, "search.png")
            'Me.imageList1.Images.SetKeyName(10, "settings.png")
            '
            'grbRCToPrint
            '
            Me.grbRCToPrint.Controls.Add(Me.lblFinalRC)
            Me.grbRCToPrint.Controls.Add(Me.btnPrint)
            Me.grbRCToPrint.Controls.Add(Me.cboFinalRC)
            Me.grbRCToPrint.Controls.Add(Me.lblInitialRC)
            Me.grbRCToPrint.Controls.Add(Me.cboInitialRC)
            Me.grbRCToPrint.Location = New System.Drawing.Point(2, 53)
            Me.grbRCToPrint.Name = "grbRCToPrint"
            Me.grbRCToPrint.Size = New System.Drawing.Size(288, 48)
            Me.grbRCToPrint.TabIndex = 1
            Me.grbRCToPrint.TabStop = False
            '
            'lblFinalRC
            '
            Me.lblFinalRC.AutoSize = True
            Me.lblFinalRC.Location = New System.Drawing.Point(8, 48)
            Me.lblFinalRC.Name = "lblFinalRC"
            Me.lblFinalRC.Size = New System.Drawing.Size(71, 13)
            Me.lblFinalRC.TabIndex = 73
            Me.lblFinalRC.Text = "Recibo Finall:"
            Me.lblFinalRC.Visible = False
            '
            'btnPrint
            '
            Me.btnPrint.Image = CType(resources.GetObject("btnPrint.Image"), System.Drawing.Image)
            Me.btnPrint.Location = New System.Drawing.Point(243, 12)
            Me.btnPrint.Name = "btnPrint"
            Me.btnPrint.Size = New System.Drawing.Size(36, 31)
            Me.btnPrint.TabIndex = 72
            '
            'cboFinalRC
            '
            Me.cboFinalRC.Location = New System.Drawing.Point(96, 48)
            Me.cboFinalRC.Name = "cboFinalRC"
            Me.cboFinalRC.Size = New System.Drawing.Size(80, 21)
            Me.cboFinalRC.TabIndex = 3
            Me.cboFinalRC.Visible = False
            '
            'lblInitialRC
            '
            Me.lblInitialRC.AutoSize = True
            Me.lblInitialRC.Location = New System.Drawing.Point(8, 20)
            Me.lblInitialRC.Name = "lblInitialRC"
            Me.lblInitialRC.Size = New System.Drawing.Size(74, 13)
            Me.lblInitialRC.TabIndex = 2
            Me.lblInitialRC.Text = "Recibo Inicial:"
            '
            'cboInitialRC
            '
            Me.cboInitialRC.Location = New System.Drawing.Point(88, 18)
            Me.cboInitialRC.Name = "cboInitialRC"
            Me.cboInitialRC.Size = New System.Drawing.Size(144, 21)
            Me.cboInitialRC.TabIndex = 1
            '
            'PrintRC
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(299, 115)
            Me.Controls.Add(Me.grbRCToPrint)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "PrintRC"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Impresión de  Recibos de Caja"
            Me.Controls.SetChildIndex(Me.grbRCToPrint, 0)
            Me.grbRCToPrint.ResumeLayout(False)
            Me.grbRCToPrint.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

#Region "VARIABLES"
        Dim mdsDataSet As New DataSet
        Dim mintRCnumber As Integer
        Private objParameters As Collection
#End Region

#Region "TOOLBAR"
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    'Call gFirstitem(Me.grdGrilla)
                    'Call EditItem()
                Case 1 'Anterior
                    'Call gPrevItem(Me.grdGrilla)
                    'Call EditItem()
                Case 2 'Siguiente
                    'Call gNextItem(Me.grdGrilla, mintRowCount)
                    ' Call EditItem()
                Case 3 'Ultimo
                    'Call gLastItem(Me.grdGrilla, mintRowCount)
                    'Call EditItem()
                Case 4 'Buscar  
                    'Call Search()
                Case 5 'Nuevo
                    'Call NewItem()
                Case 6 'Editar
                    'Call EditItem()
                Case 7 'Grabar
                    'Call SaveItem()
                Case 8 'Deshacer
                    ' mblnValidate = False
                Case 9 'Delete
                    ' Call DeleteItem()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub
#End Region

        Private Sub FillFinalRC()
            Dim objTreasury As New Treasury.clsRC
            Dim ds As New DataSet
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.AccountingDocumentID = 4 'Recibo de Caja
                ds = objTreasury.ListTreasuryDocumentsNumbers

                Me.cboFinalRC.DataSource = ds.Tables(0)
                Me.cboFinalRC.DisplayMember = "DocumentNumber"
                Me.cboFinalRC.ValueMember = "DocumentNumber"

            Catch ex As Exception
                MsgBox("No se pudo cargar el recibo de caja:" & ex.ToString)
            End Try
        End Sub

        Private Sub FillInitialRC()
            Dim objTreasury As New Treasury.clsRC
            Dim ds As New DataSet
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.AccountingDocumentID = 4 'Recibo de Caja
                ds = objTreasury.ListTreasuryDocumentsNumbers

                Me.cboInitialRC.DataSource = ds.Tables(0)
                Me.cboInitialRC.DisplayMember = "DocumentNumber"
                Me.cboInitialRC.ValueMember = "DocumentNumber"

            Catch ex As Exception
                MsgBox("No se pudo cargar el recibo de caja:" & ex.ToString)
            End Try
        End Sub

        Private Sub PrintRC_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbSaveToolBarState(Me.Name)

            'FillFinalRC()
            FillInitialRC()
        End Sub

        Private Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrint.Click
            Call PrintReport(Me.cboInitialRC.Text, Me.cboInitialRC.Text)
        End Sub

        Private Function PrintReport(ByVal strInitialRC As String, ByVal strFinalRC As String)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim strReportPath As String
            Dim strReportName As String
            Dim objReportFormats As New ReportFormats.clsFormats
            Dim objfrmReportView As frmReportView
            Dim strMontoLetras As String
            Dim decAmount As Decimal
            Dim strCoin As String
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparameter As SqlClient.SqlParameter

            Try
                objReportFormats.UdlFileName = gstrBackOfficeUDLName

                objReportFormats.FormatTypeID = 2   'Recibo de Caja
                objReportFormats.DefaultReport = True

                objReportFormats.LoadReportFormats()

                With objReportFormats
                    strReportPath = .ReportPath
                    strReportName = .ReportName
                End With
            Catch ex As Exception
                MessageBox.Show("No se pudo cargar los datos del reporte", "Recibo de Caja", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            Finally
                objReportFormats = Nothing
            End Try

            Try
                objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objParameters = New Collection

                AddParameter("@DocumentNumber", DbType.String, strInitialRC, ParameterDirection.Input)
                AddTxParameterDec("@decAmount", System.Data.SqlDbType.Decimal, 0, ParameterDirection.Output, CType(18, Byte), CType(4, Byte))
                AddParameter("@strNameCoin", DbType.String, "xxxxxxxxxxxxxxxxxxxx", ParameterDirection.InputOutput)

                objDatabase.SPName = "sp_AmountforRC"

                If objDatabase.ExecuteSP(objParameters) Then
                    objparameter = objParameters.Item(2)
                    decAmount = objparameter.Value
                    objparameter = objParameters.Item(3)
                    strCoin = objparameter.Value
                Else
                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                    Return False
                End If

                strCoin = strCoin.ToUpper()

                strMontoLetras = ValorLetras(decAmount, strCoin)

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportPath & strReportName)
                rptReport.SetParameterValue("@InitialRC", strInitialRC)
                rptReport.SetParameterValue("@FinalRC", strFinalRC)
                rptReport.SetParameterValue("@BranchID", gintTravelAgencyBranchID)
                'rptReport.SetParameterValue("MontoLetras", strMontoLetras)

                objfrmReportView = New frmReportView
                objfrmReportView.MdiParent = Me.MdiParent
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Recibo de Caja", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Function

        Private Sub PrintRC_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub PrintRC_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Function AddTxParameterDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal Direction As Data.ParameterDirection, _
                  ByVal Pres As Byte, ByVal Scale As Byte)

            Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
            oParam.Precision = Pres
            oParam.Scale = Scale
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

    End Class
End Namespace

