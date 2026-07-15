Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.Diagnostics
Imports Spire.Xls
Imports Microsoft.Office.Interop

Namespace Billing_IO
    Public Class frmSalesExcel
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Dim IdCustomer As Integer
        Dim IdAgency As Integer
        Dim FecIni As Date
        Dim FecFin As Date
        Dim CoinIATA As String
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private objParametersPA As Collection
        Private frmPrim As frmMain
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents chkCVS As System.Windows.Forms.CheckBox
        Friend WithEvents lblEspe As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdCustomerSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCustomer As TextBox
        Friend WithEvents txtIdentification As TextBox
        'Friend WithEvents CachedrptUniviajes1 As Global.BackOffice.CachedrptUniviajes
        Private LocalCoin() As Boolean
          Private objCustomer As Customer.clsCustomer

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
        Friend WithEvents grpBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Private WithEvents dtpFecIni As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpFecFin As System.Windows.Forms.DateTimePicker
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancelar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesExcel))
            Me.grpBox1 = New System.Windows.Forms.GroupBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.dtpFecIni = New System.Windows.Forms.DateTimePicker()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.dtpFecFin = New System.Windows.Forms.DateTimePicker()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnCancelar = New IntegraMenuUserC.uscIntegraBoton()
            Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.lblEspe = New IntegraMenuUserC.uscLabel()
            Me.chkCVS = New System.Windows.Forms.CheckBox()
            Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
            Me.cmdCustomerSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.txtIdentification = New System.Windows.Forms.TextBox()
            Me.grpBox1.SuspendLayout()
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
            'grpBox1
            '
            Me.grpBox1.Controls.Add(Me.UscLabel1)
            Me.grpBox1.Controls.Add(Me.cmdCustomerSearch)
            Me.grpBox1.Controls.Add(Me.txtCustomer)
            Me.grpBox1.Controls.Add(Me.txtIdentification)
            Me.grpBox1.Controls.Add(Me.Label2)
            Me.grpBox1.Controls.Add(Me.dtpFecIni)
            Me.grpBox1.Controls.Add(Me.Label1)
            Me.grpBox1.Controls.Add(Me.dtpFecFin)
            Me.grpBox1.Location = New System.Drawing.Point(3, 57)
            Me.grpBox1.Name = "grpBox1"
            Me.grpBox1.Size = New System.Drawing.Size(766, 96)
            Me.grpBox1.TabIndex = 7
            Me.grpBox1.TabStop = False
            Me.grpBox1.Text = "Incluir Ventas "
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(16, 22)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(44, 13)
            Me.Label2.TabIndex = 16
            Me.Label2.Text = "Desde :"
            '
            'dtpFecIni
            '
            Me.dtpFecIni.CustomFormat = "MM/dd/yyyy"
            Me.dtpFecIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFecIni.Location = New System.Drawing.Point(64, 22)
            Me.dtpFecIni.Name = "dtpFecIni"
            Me.dtpFecIni.Size = New System.Drawing.Size(96, 20)
            Me.dtpFecIni.TabIndex = 1
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(176, 22)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(41, 13)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Hasta :"
            '
            'dtpFecFin
            '
            Me.dtpFecFin.CustomFormat = "MM/dd/yyyy"
            Me.dtpFecFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFecFin.Location = New System.Drawing.Point(224, 22)
            Me.dtpFecFin.Name = "dtpFecFin"
            Me.dtpFecFin.Size = New System.Drawing.Size(96, 20)
            Me.dtpFecFin.TabIndex = 2
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(273, 170)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(88, 21)
            Me.btnAceptar.TabIndex = 22
            Me.btnAceptar.Text = "Aceptar"
            '
            'btnCancelar
            '
            Me.btnCancelar.Location = New System.Drawing.Point(367, 170)
            Me.btnCancelar.Name = "btnCancelar"
            Me.btnCancelar.Size = New System.Drawing.Size(88, 21)
            Me.btnCancelar.TabIndex = 21
            Me.btnCancelar.Text = "Cancelar"
            '
            'SaveFileDialog1
            '
            Me.SaveFileDialog1.DefaultExt = "xls"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.lblEspe)
            Me.GroupBox1.Controls.Add(Me.chkCVS)
            Me.GroupBox1.Location = New System.Drawing.Point(5, 159)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(250, 45)
            Me.GroupBox1.TabIndex = 23
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Archivo"
            '
            'lblEspe
            '
            Me.lblEspe.AutoSize = True
            Me.lblEspe.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblEspe.Location = New System.Drawing.Point(66, 19)
            Me.lblEspe.Name = "lblEspe"
            Me.lblEspe.Size = New System.Drawing.Size(161, 13)
            Me.lblEspe.TabIndex = 23
            Me.lblEspe.Text = "ESPERE, PROCESANDO .."
            Me.lblEspe.Visible = False
            '
            'chkCVS
            '
            Me.chkCVS.AutoSize = True
            Me.chkCVS.Location = New System.Drawing.Point(15, 19)
            Me.chkCVS.Name = "chkCVS"
            Me.chkCVS.Size = New System.Drawing.Size(50, 17)
            Me.chkCVS.TabIndex = 0
            Me.chkCVS.Text = "CSV "
            Me.chkCVS.UseVisualStyleBackColor = True
            '
            'UscLabel1
            '
            Me.UscLabel1.AutoSize = True
            Me.UscLabel1.Location = New System.Drawing.Point(16, 48)
            Me.UscLabel1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel1.Name = "UscLabel1"
            Me.UscLabel1.Size = New System.Drawing.Size(73, 13)
            Me.UscLabel1.TabIndex = 20
            Me.UscLabel1.Text = "Identificación:"
            '
            'cmdCustomerSearch
            '
            Me.cmdCustomerSearch.Location = New System.Drawing.Point(220, 60)
            Me.cmdCustomerSearch.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdCustomerSearch.Name = "cmdCustomerSearch"
            Me.cmdCustomerSearch.Size = New System.Drawing.Size(32, 23)
            Me.cmdCustomerSearch.TabIndex = 18
            Me.cmdCustomerSearch.Text = "..."
            '
            'txtCustomer
            '
            Me.txtCustomer.Location = New System.Drawing.Point(260, 62)
            Me.txtCustomer.Margin = New System.Windows.Forms.Padding(4)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.ReadOnly = True
            Me.txtCustomer.Size = New System.Drawing.Size(491, 20)
            Me.txtCustomer.TabIndex = 19
            '
            'txtIdentification
            '
            Me.txtIdentification.Location = New System.Drawing.Point(16, 64)
            Me.txtIdentification.Margin = New System.Windows.Forms.Padding(4)
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(197, 20)
            Me.txtIdentification.TabIndex = 17
            '
            'frmSalesExcel
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.btnCancelar)
            Me.Controls.Add(Me.grpBox1)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmSalesExcel"
            Me.Size = New System.Drawing.Size(772, 207)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.grpBox1, 0)
            Me.Controls.SetChildIndex(Me.btnCancelar, 0)
            Me.Controls.SetChildIndex(Me.btnAceptar, 0)
            Me.grpBox1.ResumeLayout(False)
            Me.grpBox1.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region


        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click


            FecIni = dtpFecIni.Value
            FecFin = dtpFecFin.Value

            If Me.chkCVS.Checked = True Then
                ' atrapar error y redireccionar si no funciona
                GenCSV(FecIni, FecFin)
            Else
                PrintSalesBycliente(FecIni, FecFin)
            End If
        End Sub

        Private Function GenCSV(ByVal FecIni As Date, ByVal FecFin As Date)

            lblEspe.Visible = True

            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                ' Dim objDatabasePA As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_ExcelFile"
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection
                AddParameter("@InitialDate", DbType.DateTime, FecIni, ParameterDirection.Input)
                AddParameter("@FinalDate", DbType.DateTime, FecFin, ParameterDirection.Input)
                    AddParameter("@CustomerID", DbType.Int32, Convert.ToInt32(txtCustomer.Tag), ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsClientes As DataSet
                    dsClientes = objDatabase.Dataset
                    Dim saveDialog As New SaveFileDialog
                    saveDialog.Filter = "Formato xlsx|*.xlsx"
                    If (saveDialog.ShowDialog() = DialogResult.OK) And (saveDialog.FileName.Trim().Length <> 0) Then
                        Dim fileName As String = saveDialog.FileName
                        fileName = Replace(fileName, ".xlsx", "")
                        fileName = fileName & ".csv"
                        Dim workbook As Workbook = New Workbook()
                        Dim sheet As Worksheet = workbook.Worksheets(0)
                        sheet.InsertDataTable(dsClientes.Tables(0), True, 2, 1, -1, -1)
                        workbook.SaveToFile(fileName, ExcelVersion.Version2013)

                        Dim xlApp As Excel.Application = New Microsoft.Office.Interop.Excel.Application()
                        xlApp.DisplayAlerts = False
                        Dim filePath As String = fileName
                        Dim xlWorkBook As Excel.Workbook = xlApp.Workbooks.Open(filePath, 0, False, 5, "", "",
         False, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "", True, False, 0,
         True, False, False)
                        Dim worksheets As Excel.Sheets = xlWorkBook.Worksheets
                        Try
                            worksheets("Evaluation Warning").Delete()
                        Catch
                        End Try
                        Try
                            worksheets("Sheet2").Delete()
                        Catch
                        End Try
                        Try
                            worksheets("Sheet3").Delete()
                        Catch
                        End Try

                        Try
                            CType(worksheets("Sheet1"), Microsoft.Office.Interop.Excel.Worksheet).Name = "Reporte Ventas"
                        Catch
                        End Try

                        xlWorkBook.Save()
                        xlWorkBook.Close()




                        GC.Collect()
                        MessageBox.Show("Generación Completa", "Reportes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If
                End If


            Catch ex As Exception
                MsgBox(ex.Message)
            End Try

        End Function

        Private Function PrintSalesBycliente(ByVal FecIni As Date, ByVal FecFin As Date)
            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                ' Dim objDatabasePA As New DataBaseCompV2.clsDbOperation
                Dim intCustomerID As Integer
                If Not IsNothing(txtCustomer.Tag)
                    intCustomerID=Convert.ToInt32(txtCustomer.Tag)
                    Else
intCustomerID=0
                End If
                objDatabase.SPName = "sp_ExcelFile"
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection
                AddParameter("@InitialDate", DbType.DateTime, FecIni, ParameterDirection.Input)
                AddParameter("@FinalDate", DbType.DateTime, FecFin, ParameterDirection.Input)
                AddParameter("@CustomerID", DbType.Int32,intCustomerID , ParameterDirection.Input)
                 

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsClientes As DataSet
                    dsClientes = objDatabase.Dataset
                    Dim saveDialog As New SaveFileDialog
                    saveDialog.Filter = "Formato xls|*.xls"
                    If (saveDialog.ShowDialog() = DialogResult.OK) And (saveDialog.FileName.Trim().Length <> 0) Then
                        Dim fileName As String = saveDialog.FileName
                        fileName = Replace(fileName, ".xls", "")
                        fileName = fileName & ".xlsx"
                        Dim workbook As Workbook = New Workbook()
                        Dim sheet As Worksheet = workbook.Worksheets(0)
                        sheet.InsertDataTable(dsClientes.Tables(0), True, 2, 1, -1, -1)
                        workbook.SaveToFile(fileName, ExcelVersion.Version2013)

                        Dim xlApp As Excel.Application = New Microsoft.Office.Interop.Excel.Application()
                        xlApp.DisplayAlerts = False
                        Dim filePath As String = fileName
                        Dim xlWorkBook As Excel.Workbook = xlApp.Workbooks.Open(filePath, 0, False, 5, "", "",
         False, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "", True, False, 0,
         True, False, False)
                        Dim worksheets As Excel.Sheets = xlWorkBook.Worksheets
                        Try
                            worksheets("Evaluation Warning").Delete()
                        Catch
                        End Try
                        Try
                            worksheets("Sheet2").Delete()
                        Catch
                        End Try
                        Try
                            worksheets("Sheet3").Delete()
                        Catch
                        End Try

                        Try
                            CType(worksheets("Sheet1"), Microsoft.Office.Interop.Excel.Worksheet).Name = "Reporte Ventas"
                        Catch
                        End Try

                        xlWorkBook.Save()
                        xlWorkBook.Close()




                        GC.Collect()
                        MessageBox.Show("Generación Completa", "Reportes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If
                End If


            Catch ex As Exception
                MsgBox(ex.Message)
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

        Private Function AddParameterPA(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParametersPA.Add(oParam)

        End Function



        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub cmdCustomerSearch_Click(sender As Object, e As EventArgs) Handles cmdCustomerSearch.Click
            Dim ofrmSearch As New frmCustomerSearch
            Const CUSTOMER As Integer = 1
            ofrmSearch.ThirdPartyTypeID = 1
            objCustomer = New Customer.clsCustomer
            ofrmSearch.ShowDialog()
             If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer




                PopulateCustomer()
            End If
            ofrmSearch = Nothing
        End Sub
        Private Sub PopulateCustomer()
            txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
            txtCustomer.Text = CType(IIf(objCustomer.TipoDocumento <> 4, IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName), objCustomer.ThirdParty.FirstName), String)
            txtCustomer.Tag = objCustomer.ID
        End Sub
    End Class
End Namespace

