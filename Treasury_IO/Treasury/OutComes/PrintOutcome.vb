Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class frmPrintOutcome
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUFO
        Private objParameters As Collection
        Public AccountingDocumentID As Integer


#Region "VARIABLES"
        Private mintReportType As Integer
        Private mintDocumentNumber As String
        Private mstrAccountNumber As String
        Private mintBankID As Integer
        Private mdecValue As Decimal
        Private mstrReportName As String
        Private mstrDocumentId As String
        Private _enableOnlyPdf As Boolean = True

#End Region

#Region "PROPERTIES"
        Public Property Value() As Decimal
            Get
                Return mdecValue
            End Get
            Set(ByVal Value As Decimal)
                mdecValue = Value
            End Set
        End Property
        Public Property BankID() As Integer
            Get
                Return mintBankID
            End Get
            Set(ByVal Value As Integer)
                mintBankID = Value
            End Set
        End Property

        Public Property AccountNumber() As String
            Get
                Return mstrAccountNumber
            End Get
            Set(ByVal Value As String)
                mstrAccountNumber = Value
            End Set
        End Property

        Public Property ReportType() As Integer
            Get
                Return mintReportType
            End Get
            Set(ByVal Value As Integer)
                mintReportType = Value
            End Set
        End Property

        Public Property DocumentNumber() As String
            Get
                Return mintDocumentNumber
            End Get
            Set(ByVal Value As String)
                mintDocumentNumber = Value
            End Set
        End Property

        Public Property DocumentId() As String
            Get
                Return mstrDocumentId
            End Get
            Set(ByVal Value As String)
                mstrDocumentId = Value
            End Set
        End Property
        Public Property EnableOnlyPdf() As Boolean
            Get
                Return _enableOnlyPdf
            End Get
            Set(ByVal Value As Boolean)
                _enableOnlyPdf = Value
            End Set
        End Property
#End Region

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
        Friend WithEvents optCheck As System.Windows.Forms.RadioButton
        Friend WithEvents optOutcome As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents btnPrint As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtEgreso As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPrintOutcome))
            Me.optCheck = New System.Windows.Forms.RadioButton()
            Me.optOutcome = New System.Windows.Forms.RadioButton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtEgreso = New System.Windows.Forms.TextBox()
            Me.btnPrint = New IntegraMenuUserC.uscIntegraBoton()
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
            'optCheck
            '
            Me.optCheck.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.optCheck.Location = New System.Drawing.Point(14, 17)
            Me.optCheck.Name = "optCheck"
            Me.optCheck.Size = New System.Drawing.Size(128, 24)
            Me.optCheck.TabIndex = 0
            Me.optCheck.Text = "Cheque"
            '
            'optOutcome
            '
            Me.optOutcome.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.optOutcome.Location = New System.Drawing.Point(148, 17)
            Me.optOutcome.Name = "optOutcome"
            Me.optOutcome.Size = New System.Drawing.Size(93, 24)
            Me.optOutcome.TabIndex = 1
            Me.optOutcome.Text = "Egreso"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtEgreso)
            Me.GroupBox1.Controls.Add(Me.optCheck)
            Me.GroupBox1.Controls.Add(Me.optOutcome)
            Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.GroupBox1.Location = New System.Drawing.Point(3, -1)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(344, 96)
            Me.GroupBox1.TabIndex = 2
            Me.GroupBox1.TabStop = False
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label1.Location = New System.Drawing.Point(11, 54)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(131, 17)
            Me.Label1.TabIndex = 3
            Me.Label1.Text = "Número de Egreso:"
            '
            'txtEgreso
            '
            Me.txtEgreso.AcceptsReturn = True
            Me.txtEgreso.Enabled = False
            Me.txtEgreso.Location = New System.Drawing.Point(173, 54)
            Me.txtEgreso.Name = "txtEgreso"
            Me.txtEgreso.Size = New System.Drawing.Size(165, 23)
            Me.txtEgreso.TabIndex = 2
            '
            'btnPrint
            '
            Me.btnPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnPrint.Location = New System.Drawing.Point(252, 101)
            Me.btnPrint.Name = "btnPrint"
            Me.btnPrint.Size = New System.Drawing.Size(95, 35)
            Me.btnPrint.TabIndex = 3
            Me.btnPrint.Text = "Imprimir"
            '
            'frmPrintOutcome
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.ClientSize = New System.Drawing.Size(359, 146)
            Me.Controls.Add(Me.btnPrint)
            Me.Controls.Add(Me.GroupBox1)
            Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmPrintOutcome"
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Impresión de Egresos"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "TOOLBAR"
        'Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
        '    Select Case intButtomIndex
        '        Case 0 'Primero
        '            'Call gFirstitem(Me.grdGrilla)
        '            'Call EditItem()
        '        Case 1 'Anterior
        '            'Call gPrevItem(Me.grdGrilla)
        '            'Call EditItem()
        '        Case 2 'Siguiente
        '            'Call gNextItem(Me.grdGrilla, mintRowCount)
        '            ' Call EditItem()
        '        Case 3 'Ultimo
        '            'Call gLastItem(Me.grdGrilla, mintRowCount)
        '            'Call EditItem()
        '        Case 4 'Buscar  
        '            'Call Search()
        '        Case 5 'Nuevo
        '            'Call NewItem()
        '        Case 6 'Editar
        '            'Call EditItem()
        '        Case 7 'Grabar
        '            'Call SaveItem()
        '        Case 8 'Deshacer
        '            ' mblnValidate = False
        '        Case 9 'Delete
        '            ' Call DeleteItem()
        '        Case 10 'Salir
        '            Me.Close()
        '    End Select
        'End Sub
#End Region

        Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
            If Me.optCheck.Checked = True Then
                mintReportType = 2
            Else
                mintReportType = 1
            End If

            If LoadReportToPrint() = True Then
                Me.Hide()
                Call PrintReportOutCome(mstrDocumentId, mintDocumentNumber)
            End If
            Me.Close()
        End Sub

        Private Sub frmPrintOutcome_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbSaveToolBarState(Me.Name)

            Select Case Me.ReportType
                Case 1 'Cheque
                    Me.optCheck.Checked = True
                Case 2 'Egreso
                    Me.optOutcome.Checked = True
                    Me.optCheck.Checked = False
                    Me.optCheck.Enabled = False
            End Select
            Me.txtEgreso.Text = Me.DocumentNumber.ToString
        End Sub

#Region "REPORT"

        Private Function LoadReportToPrint() As Boolean
            Dim strReportPath As String
            Dim strReportName As String
            Dim blnOk As Boolean = True
            Dim objReportFormats As New Checks.clsChecksPrinting

            Try
                objReportFormats.UdlFileName = gstrBackOfficeUDLName
                objReportFormats.AgencyID = gintTravelAgencyID
                objReportFormats.ReportTypeID = mintReportType
                objReportFormats.AccountNumber = Me.AccountNumber
                objReportFormats.BankID = Me.BankID
                objReportFormats.LoadReportToPrint()

                With objReportFormats
                    mstrReportName = .ReportName
                End With

                If Len(mstrReportName) > 0 Then
                    Return True
                Else
                    Throw New System.Exception("No se pudo el reporte, revise la configuración en Impresión de Cheques y Egresos")
                    Return False
                End If

            Catch ex As Exception
                MessageBox.Show("No se pudo el reporte, revise la configuración en Impresión de Cheques y Egresos", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
                Exit Function
            Finally
                objReportFormats = Nothing
            End Try
        End Function

        Private Function PrintReportOutCome(ByVal intInitial As String, ByVal intFinal As String)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim oStringBuilder As New System.Text.StringBuilder
            Dim NameCoin As String
            Dim cuenta As String
            Dim dsState As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparameter As SqlClient.SqlParameter
            Dim objfrmReportView As frmReportView1
            Dim checkFile As String
            Dim strMontoLetras As String
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo



            Try
                objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objParameters = New Collection

                AddParameter("@BankId", DbType.Int32, Me.BankID, ParameterDirection.Input)
                AddParameter("@Number", DbType.String, Me.AccountNumber, ParameterDirection.Input)
                AddParameter("@NameCoin", DbType.String, "xxxxxxxxxxxxxxxxxxxx", ParameterDirection.InputOutput)

                objDatabase.SPName = "sp_GetCoinIATA"

                If objDatabase.ExecuteSP(objParameters) Then
                    objparameter = objParameters.Item(objParameters.Count)
                    NameCoin = objparameter.Value
                Else
                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                    Return False
                End If

                NameCoin = NameCoin.ToUpper()

                strMontoLetras = ValorLetras(Me.Value, NameCoin)

                checkFile = Dir$(Directory.GetCurrentDirectory().ToString() & mstrReportName)

                If mstrReportName.ToUpper.Contains(checkFile.ToUpper) Then

                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & mstrReportName)
                    rptReport.SetParameterValue("InitialDN", intFinal)
                    rptReport.SetParameterValue("FinalDN", intFinal)
                    rptReport.SetParameterValue("AgencyBranchID", gintTravelAgencyBranchID)
                    rptReport.SetParameterValue("MontoLetras", strMontoLetras)
                    rptReport.SetParameterValue("@Document", intInitial)
                    'Try
                    '    rptReport.SetParameterValue("@intdocumentID", Me.AccountingDocumentID)
                    'Catch ex As Exception
                    'End Try

                    'Enviar el usuario y contraseña de la Bd para imprimir
                    For Each MyTable In rptReport.Database.Tables
                        myLogin = MyTable.LogOnInfo
                        myLogin.ConnectionInfo.Password = gstrDBPassword
                        myLogin.ConnectionInfo.UserID = gstrDBUser
                        'myLogin.ConnectionInfo.DatabaseName = gstrDBName 'Si se quiere colocar el nombre de la base de datos
                        'myLogin.ConnectionInfo.ServerName = gstrDBServerName  'Si se quiere colocar el nombre del servidor 
                        MyTable.ApplyLogOnInfo(myLogin)
                    Next
                    objfrmReportView = New frmReportView1
                    objfrmReportView.MdiParent = Me.MdiParent
                    objfrmReportView.FormBorderStyle = FormBorderStyle.FixedToolWindow
                    objfrmReportView.Tittle = "Egresos"
                    objfrmReportView.Source = rptReport
                    If (optOutcome.Checked = True) Then
                        objfrmReportView.EnableOnlyPdf = EnableOnlyPdf
                    End If
                    ''objfrmReportView.crvReportView.RefreshReport()
                    objfrmReportView.ShowDialog()
                Else
                    MessageBox.Show("El Archivo de Impresión " & mstrReportName & " No Se encuentra Instalado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Function



        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function
#End Region

        Private Sub frmPrintOutcome_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmPrintOutcome_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub
    End Class

End Namespace
