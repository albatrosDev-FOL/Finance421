Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Reports
    Public Class frmTourCodeReport
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
 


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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents fraCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents dtpFrom As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpto As System.Windows.Forms.DateTimePicker
        Friend WithEvents txtSupplierName As System.Windows.Forms.TextBox
        Friend WithEvents chkAllSupplier As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtSupplierIATACode As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTourCodeReport))
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtSupplierIATACode = New System.Windows.Forms.TextBox()
            Me.txtSupplierName = New System.Windows.Forms.TextBox()
            Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
            Me.dtpto = New System.Windows.Forms.DateTimePicker()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.optUSD = New System.Windows.Forms.RadioButton()
            Me.optCOP = New System.Windows.Forms.RadioButton()
            Me.fraCustomer = New System.Windows.Forms.GroupBox()
            Me.chkAllSupplier = New System.Windows.Forms.CheckBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.cmdok = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            Me.fraCustomer.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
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
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(16, 28)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(54, 15)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Código"
            '
            'txtSupplierIATACode
            '
            Me.txtSupplierIATACode.Location = New System.Drawing.Point(76, 28)
            Me.txtSupplierIATACode.MaxLength = 20
            Me.txtSupplierIATACode.Name = "txtSupplierIATACode"
            Me.txtSupplierIATACode.Size = New System.Drawing.Size(142, 20)
            Me.txtSupplierIATACode.TabIndex = 1
            '
            'txtSupplierName
            '
            Me.txtSupplierName.Location = New System.Drawing.Point(76, 54)
            Me.txtSupplierName.Name = "txtSupplierName"
            Me.txtSupplierName.ReadOnly = True
            Me.txtSupplierName.Size = New System.Drawing.Size(267, 20)
            Me.txtSupplierName.TabIndex = 2
            '
            'cmdSearchSupplier
            '
            Me.cmdSearchSupplier.Location = New System.Drawing.Point(224, 28)
            Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
            Me.cmdSearchSupplier.Size = New System.Drawing.Size(24, 20)
            Me.cmdSearchSupplier.TabIndex = 3
            Me.cmdSearchSupplier.Text = "..."
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(16, 57)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(54, 15)
            Me.Label2.TabIndex = 8
            Me.Label2.Text = "Nombre"
            '
            'dtpFrom
            '
            Me.dtpFrom.CustomFormat = "dd/MM/yyyy"
            Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFrom.Location = New System.Drawing.Point(76, 19)
            Me.dtpFrom.Name = "dtpFrom"
            Me.dtpFrom.Size = New System.Drawing.Size(88, 20)
            Me.dtpFrom.TabIndex = 9
            '
            'dtpto
            '
            Me.dtpto.CustomFormat = "dd/MM/yyyy"
            Me.dtpto.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpto.Location = New System.Drawing.Point(224, 19)
            Me.dtpto.Name = "dtpto"
            Me.dtpto.Size = New System.Drawing.Size(106, 20)
            Me.dtpto.TabIndex = 10
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.GroupBox3)
            Me.GroupBox1.Controls.Add(Me.fraCustomer)
            Me.GroupBox1.Controls.Add(Me.GroupBox2)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 64)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(363, 253)
            Me.GroupBox1.TabIndex = 11
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Criterios de Busqueda"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.optUSD)
            Me.GroupBox3.Controls.Add(Me.optCOP)
            Me.GroupBox3.Location = New System.Drawing.Point(8, 185)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(349, 52)
            Me.GroupBox3.TabIndex = 15
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Moneda"
            '
            'optUSD
            '
            Me.optUSD.Location = New System.Drawing.Point(124, 24)
            Me.optUSD.Name = "optUSD"
            Me.optUSD.Size = New System.Drawing.Size(72, 22)
            Me.optUSD.TabIndex = 1
            Me.optUSD.Text = "Dólares"
            '
            'optCOP
            '
            Me.optCOP.Checked = True
            Me.optCOP.Location = New System.Drawing.Point(19, 24)
            Me.optCOP.Name = "optCOP"
            Me.optCOP.Size = New System.Drawing.Size(72, 22)
            Me.optCOP.TabIndex = 0
            Me.optCOP.TabStop = True
            Me.optCOP.Text = "Pesos"
            '
            'fraCustomer
            '
            Me.fraCustomer.Controls.Add(Me.chkAllSupplier)
            Me.fraCustomer.Controls.Add(Me.cmdSearchSupplier)
            Me.fraCustomer.Controls.Add(Me.txtSupplierIATACode)
            Me.fraCustomer.Controls.Add(Me.txtSupplierName)
            Me.fraCustomer.Controls.Add(Me.Label1)
            Me.fraCustomer.Controls.Add(Me.Label2)
            Me.fraCustomer.Location = New System.Drawing.Point(8, 28)
            Me.fraCustomer.Name = "fraCustomer"
            Me.fraCustomer.Size = New System.Drawing.Size(349, 92)
            Me.fraCustomer.TabIndex = 11
            Me.fraCustomer.TabStop = False
            Me.fraCustomer.Text = "Proveedor"
            '
            'chkAllSupplier
            '
            Me.chkAllSupplier.Location = New System.Drawing.Point(278, 31)
            Me.chkAllSupplier.Name = "chkAllSupplier"
            Me.chkAllSupplier.Size = New System.Drawing.Size(65, 15)
            Me.chkAllSupplier.TabIndex = 9
            Me.chkAllSupplier.Text = "Todos"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.dtpFrom)
            Me.GroupBox2.Controls.Add(Me.dtpto)
            Me.GroupBox2.Controls.Add(Me.Label4)
            Me.GroupBox2.Controls.Add(Me.Label3)
            Me.GroupBox2.Location = New System.Drawing.Point(8, 126)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(349, 52)
            Me.GroupBox2.TabIndex = 14
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Periodo"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(178, 22)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(40, 15)
            Me.Label4.TabIndex = 13
            Me.Label4.Text = "Hasta"
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(16, 22)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(54, 15)
            Me.Label3.TabIndex = 12
            Me.Label3.Text = "Desde"
            '
            'cmdok
            '
            Me.cmdok.Location = New System.Drawing.Point(286, 321)
            Me.cmdok.Name = "cmdok"
            Me.cmdok.Size = New System.Drawing.Size(75, 21)
            Me.cmdok.TabIndex = 12
            Me.cmdok.Text = "Aceptar"
            '
            'frmTourCodeReport
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.cmdok)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmTourCodeReport"
            Me.Size = New System.Drawing.Size(370, 362)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.cmdok, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox3.ResumeLayout(False)
            Me.fraCustomer.ResumeLayout(False)
            Me.fraCustomer.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Public SupplierId As Integer
        Dim objParameters As Collection

        Private Sub frmCustomerSalesByCCenter_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbDeActivatedEdition()
            Call gTlbDeActivateNavigation()
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)
            Me.chkAllSupplier.Checked = True
        End Sub

        Private Sub cmdok_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdok.Click


            If chkAllSupplier.Checked Then
                txtSupplierIATACode.Tag = 0
            Else
                If Me.SupplierId = 0 Then
                    MessageBox.Show("Debe seleccionar un proveedor", "Seleccione proveedor", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If

            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_ReadInvoiceDetail"

                Dim strNomInforme As String
                strNomInforme = "\Reports\Sales\rptSales_byTourCode.rpt"

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialDate", DbType.DateTime, Me.dtpFrom.Value, ParameterDirection.Input)
                AddParameter("@FinalDate", DbType.DateTime, Me.dtpto.Value, ParameterDirection.Input)
                AddParameter("@supThirdPartyId", DbType.Int32, Me.txtSupplierIATACode.Tag, ParameterDirection.Input)
                AddParameter("@ShowTourCodeExist", DbType.Boolean, True, ParameterDirection.Input)
                AddParameter("@ShowItineraryClass", DbType.Boolean, True, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsClientesCC As DataSet
                    dsClientesCC = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load(Application.StartupPath & strNomInforme)
                    rptReport.SetParameterValue("InitialDate", Me.dtpFrom.Value)
                    rptReport.SetParameterValue("FinalDate", Me.dtpto.Value)
                    rptReport.SetParameterValue("COPCoin", Me.optCOP.Checked)
                    rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsClientesCC.Tables(0))

                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    objfrmReportView.Tittle = Me.Tittle
                    objfrmReportView.Source = rptReport
                    objfrmReportView.WindowState = FormWindowState.Maximized

                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                    dsClientesCC = Nothing

                Else
                    MsgBox("Error al generar el reporte " & _
                            objDatabase.ErrorNumber.ToString & _
                            objDatabase.ErrorDescription)
                End If
            Catch ex As Exception
                MsgBox("Error al generar reporte " & ex.Message, MsgBoxStyle.Critical)
            End Try
            Me.Cursor = System.Windows.Forms.Cursors.Default

        End Sub

        Private Sub txtSupplierIATACode_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSupplierIATACode.Leave
            Dim objSupplier As Suppliers.clsSuppliers

            If Len(txtSupplierIATACode.Text) > 2 Then
                objSupplier = New Suppliers.clsSuppliers
                Try
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .AmadeusIataCode = txtSupplierIATACode.Text


                        If .LoadIataCode() Then
                            txtSupplierIATACode.Tag = objSupplier.ThirdParty.ID
                            txtSupplierName.Text = IIf(objSupplier.ThirdParty.DocumentTypeID <> 4, objSupplier.ThirdParty.FirstName & " " & objSupplier.ThirdParty.LastName, objSupplier.ThirdParty.FirstName)
                            SupplierId = objSupplier.ThirdParty.ID
                        End If
                    End With
                Catch ex As Exception
                    objSupplier = Nothing
                End Try
            Else
                txtSupplierIATACode.Tag = 0
            End If
        End Sub

        Private Sub cmdSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSupplier.Click
            Call ShowCustomerSearchForm()
        End Sub

        Private Sub ShowCustomerSearchForm()
            Dim ofrmSearch As New frmCustomerSearch
            Dim bLoadCCenter As Boolean
            Dim objSupplier As Suppliers.clsSuppliers

            Const Supplier As Integer = 2
            ofrmSearch.ThirdPartyTypeID = Supplier
            ofrmSearch.ShowDialog()

            If ofrmSearch.OK Then
                objSupplier = ofrmSearch.Supplier
                txtSupplierIATACode.Tag = objSupplier.ThirdParty.ID
                txtSupplierIATACode.Text = objSupplier.AmadeusIataCode
                txtSupplierName.Text = IIf(objSupplier.ThirdParty.DocumentTypeID <> 4, objSupplier.ThirdParty.FirstName & " " & objSupplier.ThirdParty.LastName, objSupplier.ThirdParty.FirstName)
                SupplierId = objSupplier.ID
            End If
            ofrmSearch = Nothing
        End Sub

      


        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero

                Case 1 'Anterior

                Case 2 'Siguiente

                Case 3 'Ultimo

                Case 4 ' Buscar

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

        'Private Sub frmCustomerSalesByCCenter_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        Private Sub chkAllCustomer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSupplier.CheckedChanged
            txtSupplierIATACode.Enabled = Not chkAllSupplier.Checked
            txtSupplierName.Enabled = Not chkAllSupplier.Checked
            cmdSearchSupplier.Enabled = Not chkAllSupplier.Checked
        End Sub

        'Private Sub frmTourCodeReport_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivatedEdition()
        '    Call gTlbActivateNavigation()
        'End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

    End Class

End Namespace
