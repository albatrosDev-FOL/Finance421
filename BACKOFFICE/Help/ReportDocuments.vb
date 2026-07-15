Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Public Class ReportDocuments
    Private objParameters As Collection
    Private mstrTipoDoc As Int32
    Private mstrDoc As Int32
    Private mstrBranch As Int32



    Public Property TipoDoc As Integer
        Get
            Return mstrTipoDoc
        End Get
        Set(value As Integer)
            mstrTipoDoc = value
        End Set
    End Property

    Public Property Doc As Integer
        Get
            Return mstrDoc
        End Get
        Set(value As Integer)
            mstrDoc = value
        End Set
    End Property

    Public Property Branch As Integer
        Get
            Return mstrBranch
        End Get
        Set(value As Integer)
            mstrBranch = value
        End Set
    End Property

    Private Function PrintReport(ByVal strInitialRC As String, ByVal strFinalRC As String, Optional ByVal Report As String = "")
        Dim rptReport As New Integra_Report.Integra_report.ReportDocument
        Dim oCrParam As New CrystalDecisions.Shared.ParameterField
        Dim strReportPath As String
        Dim strReportName As String
        Dim objReportFormats As New ReportFormats.clsFormats
        Dim strMontoLetras As String
        Dim decAmount As Decimal
        Dim strCoin As String
        Dim decTRM As Decimal
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim objparameter As SqlClient.SqlParameter
        Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
        Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
        Dim intPwd As Integer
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

        If strReportName = "rcEstandar.rpt" Then
            Dim poneCopia As Integer
            poneCopia = 1

            Dim dsRC As DataSet
            Dim objDatabaseR As New DataBaseCompV2.clsDbOperation

            objDatabaseR.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabaseR.SPName = "SP_PrintRC"
            objDatabaseR.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@InitialRC", DbType.String, strInitialRC, ParameterDirection.Input)
            AddParameter("@FinalRC", DbType.String, strFinalRC, ParameterDirection.Input)
            AddParameter("@BranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)

            If objDatabaseR.ExecuteSP(objParameters) Then
                dsRC = objDatabaseR.Dataset
                Dim rReport As New Integra_Report.Integra_report.ReportDocument
                Dim rReport1 As New ReportDocument
                Dim rReport2 As New ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                Dim tbCurrent1 As CrystalDecisions.CrystalReports.Engine.Table
                Dim tbCurrent2 As CrystalDecisions.CrystalReports.Engine.Table

                rReport.Load(System.Configuration.ConfigurationManager.AppSettings("PathReports").ToString() & "\Treasury\rcEstandar.rpt")
                'rReport.SetParameterValue("copin", poneCopia)
                rReport.SetParameterValue("copin", poneCopia)

                tbCurrent = rReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsRC.Tables(0))

                rReport1 = rReport.OpenSubreport("Concepto")
                tbCurrent1 = rReport1.Database.Tables(0)
                tbCurrent1.SetDataSource(dsRC.Tables(1))

                rReport2 = rReport.OpenSubreport("Pagos")
                tbCurrent2 = rReport2.Database.Tables(0)
                tbCurrent2.SetDataSource(dsRC.Tables(2))
                Me.PrintViewer.ParameterFieldInfo = rReport.ParameterFields
                Me.PrintViewer.ReportSource = rReport
                Me.PrintViewer.DisplayToolbar = True
                'Me.tabListDetail.SelectedTab = Me.Tabprint
            End If
            ' copiar el printdocument aquí
            Exit Function
        End If

        Try
            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objParameters = New Collection

            AddParameter("@DocumentNumber", DbType.String, strInitialRC, ParameterDirection.Input)
            AddTxParameterDec("@decAmount", System.Data.SqlDbType.Decimal, 0, ParameterDirection.Output, CType(18, Byte), CType(4, Byte))
            AddParameter("@strNameCoin", DbType.String, "xxxxxxxxxxxxxxxxxxxx", ParameterDirection.InputOutput)
            AddTxParameterDec("@TRM", System.Data.SqlDbType.Decimal, 0, ParameterDirection.Output, CType(18, Byte), CType(2, Byte))

            objDatabase.SPName = "sp_AmountforRC"

            If objDatabase.ExecuteSP(objParameters) Then
                objparameter = objParameters.Item(2)
                decAmount = objparameter.Value
                objparameter = objParameters.Item(3)
                strCoin = objparameter.Value
                objparameter = objParameters.Item(4)
                decTRM = objparameter.Value
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                Return False
            End If

            strCoin = strCoin.ToUpper()
            strMontoLetras = ValorLetras(decAmount, strCoin)
            rptReport.Load(System.Configuration.ConfigurationManager.AppSettings("PathReportsShorts").ToString() & strReportPath & strReportName)
            'rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
            'rptReport.Refresh()
            rptReport.SetParameterValue("@InitialRC", strInitialRC)
            rptReport.SetParameterValue("@FinalRC", strFinalRC)
            rptReport.SetParameterValue("@BranchID", gintTravelAgencyBranchID)

            'epiraneque Control de impresión recibo original o copia
            'If strReportName = "RCPanturismo.rpt" Then
            rptReport.SetParameterValue("@Original", True)
            rptReport.SetParameterValue("@Manual", True)
            'End If
            '*******************************************************************************
            If strReportName.ToLower = "rc.rpt" Then
                rptReport.SetParameterValue("@TRM", decTRM)
            End If
            ' epiraneque  21/09/2006
            ' Ajuste para establecer conexión del reporte con la base de datos con seguridad
            intPwd = Len(gstrDBPassword)
            If intPwd > 0 Then
                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next
            End If
            '*******************************************************************************
            PrintDocument(rptReport)
        Catch ex As Exception
            MessageBox.Show("Imposible Generar Reporte", "Recibo de Caja", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Function

    Private Function PrintDocument(ByVal Report As ReportDocument)
        Me.PrintViewer.ReportSource = Report
        Me.PrintViewer.ParameterFieldInfo = Report.ParameterFields
        Me.PrintViewer.DisplayToolbar = True
    End Function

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

    Private Sub ReportDocuments_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Call PrintReport(mstrDoc, mstrDoc)
    End Sub
End Class