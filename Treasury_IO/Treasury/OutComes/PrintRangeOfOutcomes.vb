Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class frmPrintRangeOfOutcomes
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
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
        Friend WithEvents grbRCToPrint As System.Windows.Forms.GroupBox
        Friend WithEvents cboFinalRC As System.Windows.Forms.ComboBox
        Friend WithEvents lblFinalRC As System.Windows.Forms.Label
        Friend WithEvents btnPrint As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPrintRangeOfOutcomes))
            Me.grbRCToPrint = New System.Windows.Forms.GroupBox()
            Me.btnPrint = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblFinalRC = New IntegraMenuUserC.uscLabel()
            Me.cboFinalRC = New System.Windows.Forms.ComboBox()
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
            ''
            'grbRCToPrint
            '
            Me.grbRCToPrint.Controls.Add(Me.btnPrint)
            Me.grbRCToPrint.Controls.Add(Me.lblFinalRC)
            Me.grbRCToPrint.Controls.Add(Me.cboFinalRC)
            Me.grbRCToPrint.Location = New System.Drawing.Point(3, 69)
            Me.grbRCToPrint.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbRCToPrint.Name = "grbRCToPrint"
            Me.grbRCToPrint.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbRCToPrint.Size = New System.Drawing.Size(424, 75)
            Me.grbRCToPrint.TabIndex = 1
            Me.grbRCToPrint.TabStop = False
            '
            'btnPrint
            '
            Me.btnPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnPrint.Image = CType(resources.GetObject("btnPrint.Image"), System.Drawing.Image)
            Me.btnPrint.Location = New System.Drawing.Point(365, 22)
            Me.btnPrint.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnPrint.Name = "btnPrint"
            Me.btnPrint.Size = New System.Drawing.Size(43, 42)
            Me.btnPrint.TabIndex = 74
            '
            'lblFinalRC
            '
            Me.lblFinalRC.AutoSize = True
            Me.lblFinalRC.Location = New System.Drawing.Point(13, 35)
            Me.lblFinalRC.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblFinalRC.Name = "lblFinalRC"
            Me.lblFinalRC.Size = New System.Drawing.Size(131, 17)
            Me.lblFinalRC.TabIndex = 73
            Me.lblFinalRC.Text = "Número de Egreso:"
            '
            'cboFinalRC
            '
            Me.cboFinalRC.Location = New System.Drawing.Point(152, 31)
            Me.cboFinalRC.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboFinalRC.Name = "cboFinalRC"
            Me.cboFinalRC.Size = New System.Drawing.Size(188, 25)
            Me.cboFinalRC.TabIndex = 3
            '
            'frmPrintRangeOfOutcomes
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.ClientSize = New System.Drawing.Size(448, 155)
            Me.Controls.Add(Me.grbRCToPrint)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmPrintRangeOfOutcomes"
            Me.Text = "Impresión de Egresos"
            Me.Controls.SetChildIndex(Me.grbRCToPrint, 0)
            Me.grbRCToPrint.ResumeLayout(False)
            Me.grbRCToPrint.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
#Region "VARIABLES"
        Private mdsDataSet As New DataSet
        Private mintRCnumber As Integer
        Private mintReportType As Integer
        Private mstrReportName As String
        Private mdsDocumentNumber As DataSet
#End Region

#Region "PROPERTIES "
        Public Property ReportType() As Integer
            Get
                Return mintReportType
            End Get
            Set(ByVal Value As Integer)
                mintReportType = Value
            End Set
        End Property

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

        Private Sub FillFinalDN()
            Dim objTreasury As New Treasury.clsRC

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.AccountingDocumentID = 5 'Egreso
                mdsDocumentNumber = objTreasury.ListTreasuryDocumentsNumbers

                Me.cboFinalRC.DataSource = mdsDocumentNumber.Tables(0)
                Me.cboFinalRC.DisplayMember = "DocumentNumber"
                Me.cboFinalRC.ValueMember = "DocumentNumber"

            Catch ex As Exception
                MsgBox("No se pudo cargar el recibo de caja:" & ex.ToString)
            End Try
        End Sub

#Region "REPORT"
        Private Function PrintReportOutCome(ByVal intInitial As Integer, ByVal intFinal As Integer)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim oStringBuilder As New System.Text.StringBuilder
            Dim strReportPath As String = "\Reports\Treasury\"
            Dim dsState As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparameter As SqlClient.SqlParameter
            Dim amount As Decimal
            Dim namecoin As String
            Dim objfrmReportView As frmReportView
            Dim checkFile As String
            Dim strMontoLetras As String

            Try
                If Not IsNothing(Me.cboFinalRC.SelectedValue) Then
                    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objParameters = New Collection

                    AddParameter("@DocumentNumber", DbType.String, Me.cboFinalRC.Text, ParameterDirection.Input)
                    AddTxParameterDec("@Amount", System.Data.SqlDbType.Decimal, 0, ParameterDirection.Output, CType(18, Byte), CType(4, Byte))
                    'AddParameter("@Amount", DbType.Decimal, 0, ParameterDirection.Output)
                    AddParameter("@NameCoin", DbType.String, "xxxxxxxxxxxxxxxxxxxx", ParameterDirection.InputOutput)

                    objDatabase.SPName = "sp_AmountforEgresos"

                    If objDatabase.ExecuteSP(objParameters) Then
                        objparameter = objParameters.Item(2)
                        amount = objparameter.Value
                        objparameter = objParameters.Item(3)
                        namecoin = objparameter.Value
                    Else
                        Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                        Return False
                    End If

                    namecoin = namecoin.ToUpper()

                    strMontoLetras = ValorLetras(amount, namecoin)

                    If LoadReportToPrint() = True Then
                        checkFile = Dir$(Application.StartupPath & strReportPath & mstrReportName)

                        If checkFile.ToUpper = mstrReportName.ToUpper Then
                            rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportPath & "rptEgreso.rpt")
                            rptReport.SetParameterValue("@Document", CStr(intInitial))
                            rptReport.SetParameterValue("InitialDN", intInitial)
                            rptReport.SetParameterValue("FinalDN", intFinal)
                            rptReport.SetParameterValue("AgencyBranchID", gintTravelAgencyBranchID)
                            rptReport.SetParameterValue("MontoLetras", strMontoLetras)

                            objfrmReportView = New frmReportView
                            objfrmReportView.MdiParent = Me.MdiParent
                            objfrmReportView.Source = rptReport
                            'objfrmReportView.crvReportView.RefreshReport()
                            objfrmReportView.Show()
                        Else
                            MessageBox.Show("El Archivo de Impresión " & mstrReportName & " No Se encuentra Instalado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    Else
                        MessageBox.Show("No se pudo cargar El Archivo de Impresión ", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Else
                    MessageBox.Show("Falta Selecionar el Numero del Egreso a Imprimir", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Function
#End Region

        Private Sub frmPrintRangeOfOutcomes_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub

        Private Sub frmPrintRangeOfOutcomes_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrint.Click
            Call PrintReportOutCome(Me.cboFinalRC.Text, Me.cboFinalRC.Text)
        End Sub

        Private Sub frmPrintRangeOfOutcomes_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbSaveToolBarState(Me.Name)

            Call FillFinalDN()
        End Sub

        Private Function LoadReportToPrint() As Boolean
            Dim strReportPath As String
            Dim strReportName As String
            Dim blnOk As Boolean = True
            Dim objReportFormats As New Checks.clsChecksPrinting
            Dim strAccountNumber As String
            Dim intBankID As Integer
            Dim drDocumentNumber() As DataRow

            Try
                drDocumentNumber = mdsDocumentNumber.Tables(0).Select("DocumentNumber=" & Me.cboFinalRC.SelectedValue)

                strAccountNumber = drDocumentNumber(0).Item("AccountNumber")
                intBankID = drDocumentNumber(0).Item("BankID")
                objReportFormats.UdlFileName = gstrBackOfficeUDLName
                objReportFormats.AgencyID = gintTravelAgencyID
                objReportFormats.ReportTypeID = 1
                objReportFormats.AccountNumber = strAccountNumber
                objReportFormats.BankID = intBankID
                objReportFormats.LoadReportToPrint()

                With objReportFormats
                    mstrReportName = .ReportName
                End With

                If Len(mstrReportName) > 0 Then
                    Return True
                Else
                    Throw New System.Exception("La cuenta Selecionada no tiene Formato de Cheque, revise la configuración en Impresión de Cheques y Egresos")
                    Return False
                End If

            Catch ex As Exception
                MessageBox.Show("La cuenta Selecionada no tiene Formato de Cheque, revise la configuración en Impresión de Cheques y Egresos", "Impresion Documento - Error")
            Finally
                objReportFormats = Nothing
            End Try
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

