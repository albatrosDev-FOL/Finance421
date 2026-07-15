Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmRptPlanTercero
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
        Dim oParams As Collection
        Dim intIva As Integer
        Dim intTasa As Integer
        Dim intConta As Integer
        Dim booError As Boolean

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
        Friend WithEvents grRangeDate As System.Windows.Forms.GroupBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnConfirm As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grpBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents DateFinal As System.Windows.Forms.DateTimePicker
        Friend WithEvents dateInitial As System.Windows.Forms.DateTimePicker
        Friend WithEvents gprBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cboPlan As System.Windows.Forms.ComboBox
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents btSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        Friend WithEvents lblNameSupplier As System.Windows.Forms.Label
        Friend WithEvents datePreset As System.Windows.Forms.DateTimePicker
        Friend WithEvents txtCreateby As System.Windows.Forms.TextBox
        Friend WithEvents Label9 As System.Windows.Forms.Label
        Friend WithEvents txtNumReport As System.Windows.Forms.TextBox
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents cboCoin As System.Windows.Forms.ComboBox
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents grpOptions As System.Windows.Forms.GroupBox
        Friend WithEvents chkContabiliza As System.Windows.Forms.CheckBox
        Friend WithEvents chkTasa As System.Windows.Forms.CheckBox
        Friend WithEvents chkIva As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRptPlanTercero))
            Me.grRangeDate = New System.Windows.Forms.GroupBox
            Me.grpOptions = New System.Windows.Forms.GroupBox
            Me.chkIva = New System.Windows.Forms.CheckBox
            Me.chkTasa = New System.Windows.Forms.CheckBox
            Me.chkContabiliza = New System.Windows.Forms.CheckBox
            Me.gprBox2 = New System.Windows.Forms.GroupBox
            Me.datePreset = New System.Windows.Forms.DateTimePicker
            Me.txtCreateby = New System.Windows.Forms.TextBox
            Me.Label9 = New System.Windows.Forms.Label
            Me.txtNumReport = New System.Windows.Forms.TextBox
            Me.Label8 = New System.Windows.Forms.Label
            Me.cboCoin = New System.Windows.Forms.ComboBox
            Me.Label7 = New System.Windows.Forms.Label
            Me.Label6 = New System.Windows.Forms.Label
            Me.lblNameSupplier = New System.Windows.Forms.Label
            Me.cboPlan = New System.Windows.Forms.ComboBox
            Me.Label5 = New System.Windows.Forms.Label
            Me.btSupplier = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtSupplier = New System.Windows.Forms.TextBox
            Me.Label3 = New System.Windows.Forms.Label
            Me.grpBox1 = New System.Windows.Forms.GroupBox
            Me.Label4 = New System.Windows.Forms.Label
            Me.Label2 = New System.Windows.Forms.Label
            Me.DateFinal = New System.Windows.Forms.DateTimePicker
            Me.dateInitial = New System.Windows.Forms.DateTimePicker
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.btnConfirm = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grRangeDate.SuspendLayout()
            Me.grpOptions.SuspendLayout()
            Me.gprBox2.SuspendLayout()
            Me.grpBox1.SuspendLayout()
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
            'grpOptions
            '
            Me.grpOptions.Controls.Add(Me.chkIva)
            Me.grpOptions.Controls.Add(Me.chkTasa)
            Me.grpOptions.Controls.Add(Me.chkContabiliza)
            Me.grpOptions.Location = New System.Drawing.Point(0, 285)
            Me.grpOptions.Name = "grpOptions"
            Me.grpOptions.Size = New System.Drawing.Size(350, 88)
            Me.grpOptions.TabIndex = 13
            Me.grpOptions.TabStop = False
            Me.grpOptions.Text = "Opciones"
            '
            'chkIva
            '
            Me.chkIva.Location = New System.Drawing.Point(16, 16)
            Me.chkIva.Name = "chkIva"
            Me.chkIva.Size = New System.Drawing.Size(149, 32)
            Me.chkIva.TabIndex = 14
            Me.chkIva.Text = "Comisionar sobre IVA"
            '
            'chkTasa
            '
            Me.chkTasa.Location = New System.Drawing.Point(189, 16)
            Me.chkTasa.Name = "chkTasa"
            Me.chkTasa.Size = New System.Drawing.Size(146, 32)
            Me.chkTasa.TabIndex = 15
            Me.chkTasa.Text = "Comisionar sobre TASA"
            '
            'chkContabiliza
            '
            Me.chkContabiliza.Location = New System.Drawing.Point(16, 54)
            Me.chkContabiliza.Name = "chkContabiliza"
            Me.chkContabiliza.Size = New System.Drawing.Size(128, 24)
            Me.chkContabiliza.TabIndex = 16
            Me.chkContabiliza.Text = "Contabilizar Reporte"
            '
            'gprBox2
            '
            Me.gprBox2.Controls.Add(Me.datePreset)
            Me.gprBox2.Controls.Add(Me.txtCreateby)
            Me.gprBox2.Controls.Add(Me.Label9)
            Me.gprBox2.Controls.Add(Me.txtNumReport)
            Me.gprBox2.Controls.Add(Me.Label8)
            Me.gprBox2.Controls.Add(Me.cboCoin)
            Me.gprBox2.Controls.Add(Me.Label7)
            Me.gprBox2.Controls.Add(Me.Label6)
            Me.gprBox2.Controls.Add(Me.lblNameSupplier)
            Me.gprBox2.Controls.Add(Me.cboPlan)
            Me.gprBox2.Controls.Add(Me.Label5)
            Me.gprBox2.Controls.Add(Me.btSupplier)
            Me.gprBox2.Controls.Add(Me.txtSupplier)
            Me.gprBox2.Controls.Add(Me.Label3)
            Me.gprBox2.Location = New System.Drawing.Point(0, 109)
            Me.gprBox2.Name = "gprBox2"
            Me.gprBox2.Size = New System.Drawing.Size(350, 175)
            Me.gprBox2.TabIndex = 4
            Me.gprBox2.TabStop = False
            Me.gprBox2.Text = "Seleccion"
            '
            'datePreset
            '
            Me.datePreset.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.datePreset.Location = New System.Drawing.Point(134, 146)
            Me.datePreset.Name = "datePreset"
            Me.datePreset.Size = New System.Drawing.Size(101, 20)
            Me.datePreset.TabIndex = 12
            '
            'txtCreateby
            '
            Me.txtCreateby.Location = New System.Drawing.Point(103, 120)
            Me.txtCreateby.Name = "txtCreateby"
            Me.txtCreateby.Size = New System.Drawing.Size(241, 20)
            Me.txtCreateby.TabIndex = 10
            '
            'Label9
            '
            Me.Label9.Location = New System.Drawing.Point(16, 123)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(81, 18)
            Me.Label9.TabIndex = 33
            Me.Label9.Text = "Elaborado por"
            '
            'txtNumReport
            '
            Me.txtNumReport.Location = New System.Drawing.Point(288, 94)
            Me.txtNumReport.Name = "txtNumReport"
            Me.txtNumReport.Size = New System.Drawing.Size(56, 20)
            Me.txtNumReport.TabIndex = 9
            '
            'Label8
            '
            Me.Label8.Location = New System.Drawing.Point(218, 97)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(64, 16)
            Me.Label8.TabIndex = 32
            Me.Label8.Text = "No.Reporte :"
            '
            'cboCoin
            '
            Me.cboCoin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCoin.Location = New System.Drawing.Point(72, 93)
            Me.cboCoin.Name = "cboCoin"
            Me.cboCoin.Size = New System.Drawing.Size(72, 21)
            Me.cboCoin.TabIndex = 8
            '
            'Label7
            '
            Me.Label7.Location = New System.Drawing.Point(16, 96)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(50, 16)
            Me.Label7.TabIndex = 31
            Me.Label7.Text = "Moneda"
            '
            'Label6
            '
            Me.Label6.Location = New System.Drawing.Point(16, 152)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(112, 16)
            Me.Label6.TabIndex = 30
            Me.Label6.Text = "Fecha Presentación :"
            '
            'lblNameSupplier
            '
            Me.lblNameSupplier.Location = New System.Drawing.Point(20, 47)
            Me.lblNameSupplier.Name = "lblNameSupplier"
            Me.lblNameSupplier.Size = New System.Drawing.Size(324, 16)
            Me.lblNameSupplier.TabIndex = 23
            '
            'cboPlan
            '
            Me.cboPlan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboPlan.Items.AddRange(New Object() {"Descubra"})
            Me.cboPlan.Location = New System.Drawing.Point(72, 66)
            Me.cboPlan.Name = "cboPlan"
            Me.cboPlan.Size = New System.Drawing.Size(272, 21)
            Me.cboPlan.TabIndex = 7
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(16, 69)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(32, 18)
            Me.Label5.TabIndex = 15
            Me.Label5.Text = "Plan :"
            '
            'btSupplier
            '
            Me.btSupplier.Location = New System.Drawing.Point(322, 23)
            Me.btSupplier.Name = "btSupplier"
            Me.btSupplier.Size = New System.Drawing.Size(22, 21)
            Me.btSupplier.TabIndex = 6
            Me.btSupplier.Text = "..."
            '
            'txtSupplier
            '
            Me.txtSupplier.Location = New System.Drawing.Point(72, 24)
            Me.txtSupplier.Name = "txtSupplier"
            Me.txtSupplier.Size = New System.Drawing.Size(244, 20)
            Me.txtSupplier.TabIndex = 5
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(16, 27)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(59, 17)
            Me.Label3.TabIndex = 7
            Me.Label3.Text = "Proveedor"
            '
            'grpBox1
            '
            Me.grpBox1.Controls.Add(Me.Label4)
            Me.grpBox1.Controls.Add(Me.Label2)
            Me.grpBox1.Controls.Add(Me.DateFinal)
            Me.grpBox1.Controls.Add(Me.dateInitial)
            Me.grpBox1.Location = New System.Drawing.Point(0, 53)
            Me.grpBox1.Name = "grpBox1"
            Me.grpBox1.Size = New System.Drawing.Size(350, 56)
            Me.grpBox1.TabIndex = 1
            Me.grpBox1.TabStop = False
            Me.grpBox1.Text = "Incluir Ventas"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(16, 24)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(48, 23)
            Me.Label4.TabIndex = 12
            Me.Label4.Text = "Desde :"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(195, 24)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(40, 16)
            Me.Label2.TabIndex = 11
            Me.Label2.Text = "Hasta :"
            '
            'DateFinal
            '
            Me.DateFinal.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.DateFinal.Location = New System.Drawing.Point(241, 18)
            Me.DateFinal.Name = "DateFinal"
            Me.DateFinal.Size = New System.Drawing.Size(103, 20)
            Me.DateFinal.TabIndex = 3
            '
            'dateInitial
            '
            Me.dateInitial.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dateInitial.Location = New System.Drawing.Point(72, 18)
            Me.dateInitial.Name = "dateInitial"
            Me.dateInitial.Size = New System.Drawing.Size(105, 20)
            Me.dateInitial.TabIndex = 2
            '
            'btnConfirm
            '
            Me.btnConfirm.Location = New System.Drawing.Point(280, 379)
            Me.btnConfirm.Name = "btnConfirm"
            Me.btnConfirm.Size = New System.Drawing.Size(64, 23)
            Me.btnConfirm.TabIndex = 18
            Me.btnConfirm.Text = "Confirmar"
            '
            'frmRptPlanTercero
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(351, 407)
            Me.Controls.Add(Me.grpOptions)
            Me.Controls.Add(Me.gprBox2)
            Me.Controls.Add(Me.grpBox1)
            Me.Controls.Add(Me.btnConfirm)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmRptPlanTercero"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Reporte de Planes Especiales"
            Me.Controls.SetChildIndex(Me.btnConfirm, 0)
            Me.Controls.SetChildIndex(Me.grpBox1, 0)
            Me.Controls.SetChildIndex(Me.gprBox2, 0)
            Me.Controls.SetChildIndex(Me.grpOptions, 0)
            Me.grpOptions.ResumeLayout(False)
            Me.gprBox2.ResumeLayout(False)
            Me.gprBox2.PerformLayout()
            Me.grpBox1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private dsListSuppliers As DataSet
        Private frmPrim As frmMain


        Private Sub frmRptPlanTercero_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            mLoadSupplier()
            LoadCoins()
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    Me.Close()

            End Select

        End Sub

        Private Sub LoadPlans()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsPlan As DataSet
            Dim i As Integer
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Plans"
            oParams = New Collection
            AddParameter("@SupplierID", txtSupplier.Tag, DbType.Int64)
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            Try
                If objDb.ExecuteSP(oParams) Then
                    dsPlan = objDb.Dataset
                    cboPlan.DataSource = Nothing
                    cboPlan.Items.Clear()
                    cboPlan.DisplayMember = "Plan"
                    cboPlan.ValueMember = "SubProductID"

                    cboPlan.DataSource = dsPlan.Tables(0)
                    objDb = Nothing

                Else
                    MessageBox.Show("Imposible Traer listado de Planes" & objDb.ErrorDescription, "Planes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Planes" & ex.Message, "Listado Planes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)
        End Function


        Private Sub mLoadSupplier()
            Dim objSuppliers As Suppliers.clsSuppliers

            Try
                objSuppliers = New Suppliers.clsSuppliers

                With objSuppliers
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdPartyID = 0
                    .ThirdParty.DocumentNumber = "%"
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    dsListSuppliers = .List
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objSuppliers = Nothing
            End Try
        End Sub 'Carga lista de Proveedores
        Private Sub LoadCoins()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim drCoin As SqlClient.SqlDataReader
            Dim i As Integer
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Coins"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            Try
                If objDb.ExecuteSP() Then
                    drCoin = objDb.SqlDataReader
                    Do While drCoin.Read
                        cboCoin.Items.Add(drCoin("IATACODE"))
                        i += 1
                    Loop
                    objDb = Nothing
                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub btSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim objSupplier As New Suppliers.clsSuppliers
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 2
            ofrmSearch.LastName = False
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objSupplier = ofrmSearch.Supplier
                txtSupplier.Text = objSupplier.AmadeusIataCode
                lblNameSupplier.Text = ofrmSearch.ThirdPartyName
                txtSupplier.Tag = objSupplier.ID
            End If
            LoadPlans()
        End Sub
        Private Sub txtSupplier_LostFocus(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim drSupplier As DataRow
            Dim bExiste As Boolean
            Try

                For Each drSupplier In dsListSuppliers.Tables(0).Rows
                    If Not IsDBNull(drSupplier.Item("AmadeusIataCode")) Then
                        If txtSupplier.Text = CStr(drSupplier.Item("AmadeusIataCode")) Then
                            bExiste = True
                            lblNameSupplier.Text = drSupplier.Item("FirstName")
                            txtSupplier.Tag = drSupplier.Item("ID")
                            Exit For
                        End If
                    End If
                Next
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try

            If Not bExiste Then
                Dim objSupplier As New Suppliers.clsSuppliers
                Dim ofrmSearch As New frmCustomerSearch
                ofrmSearch.ThirdPartyTypeID = 2
                ofrmSearch.LastName = False
                ofrmSearch.ShowDialog()
                If ofrmSearch.OK Then
                    objSupplier = ofrmSearch.Supplier
                    txtSupplier.Text = objSupplier.AmadeusIataCode
                    lblNameSupplier.Text = ofrmSearch.ThirdPartyName
                    txtSupplier.Tag = objSupplier.ID
                End If
                ofrmSearch = Nothing
            End If
            LoadPlans()
        End Sub

        Private Sub btnConfirm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirm.Click
            booError = True
            If lblNameSupplier.Text = "" Then
                MessageBox.Show("No ha seleccionado Proveedor", "Reporte de Planes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                booError = False
            End If
            If cboCoin.Text = "" Then
                MessageBox.Show("No ha seleccionado Moneda", "Reporte de Planes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                booError = False
            End If
            If txtNumReport.Text = "" Then
                MessageBox.Show("Por favor digite el numero del reporte", "Reporte de Planes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                booError = False
            End If
            If txtCreateby.Text = "" Then
                MessageBox.Show("Por favor digite el campo Elaborado Por", "Reporte de Planes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                booError = False
            End If
            If booError = True Then
                Dim dtInitial As Date
                Dim dtFinal As Date
                Dim NamePlan As String
                Dim dtPrese As DateTime
                Dim Cop As String
                Dim nRepor As String
                Dim Proveedor As String
                Dim IdProvee As Integer
                Dim intAgy As Integer
                Dim strElab As String
                Dim blnContabilizar As Boolean

                dtInitial = dateInitial.Value
                dtFinal = DateFinal.Value
                NamePlan = cboPlan.Text
                Proveedor = lblNameSupplier.Text
                IdProvee = txtSupplier.Tag
                dtPrese = datePreset.Value
                Cop = cboCoin.Text
                nRepor = txtNumReport.Text
                strElab = txtCreateby.Text
                intAgy = gintTravelAgencyBranchID
                blnContabilizar = chkContabiliza.Checked
                PrintReport(dtInitial, dtFinal, NamePlan, Proveedor, dtPrese, Cop, nRepor, IdProvee, intIva, intTasa, intAgy, strElab, blnContabilizar)
                PrintReportPay(dtInitial, dtFinal, NamePlan, Proveedor, dtPrese, Cop, nRepor, IdProvee, intAgy, blnContabilizar)
            End If
        End Sub

        Private Function PrintReport(ByVal dtInitial As DateTime, ByVal dtFinal As DateTime, ByVal NamePlan As String, ByVal Proveedor As String, ByVal dtprese As DateTime, ByVal Cop As String, ByVal nRepor As String, ByVal IdProvee As Integer, ByVal intIVA As Integer, ByVal intTASA As Integer, ByVal intAgy As Integer, ByVal strElab As String, ByVal blnContabilizar As Boolean)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            'application.LocalUserAppDataPath
            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\rptPlains.rpt")
                rptReport.SetParameterValue("DateIni", dtInitial)
                rptReport.SetParameterValue("DateFin", dtFinal)
                rptReport.SetParameterValue("NamePlan", NamePlan)
                rptReport.SetParameterValue("Proveedor", Proveedor)
                rptReport.SetParameterValue("DatePresentation", dtprese)
                rptReport.SetParameterValue("Moneda", Cop)
                rptReport.SetParameterValue("NoReporte", nRepor)
                rptReport.SetParameterValue("IdProvee", IdProvee)
                rptReport.SetParameterValue("IntIva", intIVA)
                rptReport.SetParameterValue("IntTasa", intTASA)
                rptReport.SetParameterValue("IntAgy", intAgy)
                rptReport.SetParameterValue("strElab", strElab)
                rptReport.SetParameterValue("blnContabilizar", blnContabilizar)


            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = rptReport
            'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
            'objfrmReportView.crvReportView.RefreshReport()
            'objfrmReportView = Nothing
        End Function
        Private Function PrintReportPay(ByVal dtInitial As DateTime, ByVal dtFinal As DateTime, ByVal NamePlan As String, ByVal Proveedor As String, ByVal dtprese As DateTime, ByVal Cop As String, ByVal nRepor As String, ByVal IdProvee As Integer, ByVal intAgy As Integer, ByVal blnContabilizar As Boolean)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            'application.LocalUserAppDataPath
            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\rptPlainsPayments.rpt")
                rptReport.SetParameterValue("DateIni", dtInitial)
                rptReport.SetParameterValue("DateFin", dtFinal)
                rptReport.SetParameterValue("NamePlan", NamePlan)
                rptReport.SetParameterValue("Proveedor", Proveedor)
                rptReport.SetParameterValue("DatePresentation", dtprese)
                rptReport.SetParameterValue("Moneda", Cop)
                rptReport.SetParameterValue("NoReporte", nRepor)
                rptReport.SetParameterValue("IdProvee", IdProvee)
                rptReport.SetParameterValue("IntAgy", intAgy)
                rptReport.SetParameterValue("blnContabilizar", blnContabilizar)

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte de Documentos Credito ", "Reporte de Planes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = rptReport
            'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
            'objfrmReportView.crvReportView.RefreshReport()
            'objfrmReportView = Nothing
        End Function

        Private Sub cboPlan_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            ''lblPlanName.Visible = True
            ''lblPlanName.Text = "Descubra Av"
        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            Me.Hide()
        End Sub

        Private Sub txtSupplier_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        End Sub

        Private Sub chkConta_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        End Sub

        Private Sub txtSupplier_TextChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSupplier.TextChanged

        End Sub

        Private Sub txtSupplier_LostFocus1(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSupplier.LostFocus
            Dim drSupplier As DataRow
            Dim bExiste As Boolean
            Try

                For Each drSupplier In dsListSuppliers.Tables(0).Rows
                    If Not IsDBNull(drSupplier.Item("AmadeusIataCode")) Then
                        If txtSupplier.Text = CStr(drSupplier.Item("AmadeusIataCode")) Then
                            bExiste = True
                            lblNameSupplier.Text = drSupplier.Item("FirstName")
                            txtSupplier.Tag = drSupplier.Item("ID")
                            Exit For
                        End If
                    End If
                Next
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try

            If Not bExiste Then
                Dim objSupplier As New Suppliers.clsSuppliers
                Dim ofrmSearch As New frmCustomerSearch
                ofrmSearch.ThirdPartyTypeID = 2
                ofrmSearch.LastName = False
                ofrmSearch.ShowDialog()
                If ofrmSearch.OK Then
                    objSupplier = ofrmSearch.Supplier
                    txtSupplier.Text = objSupplier.AmadeusIataCode
                    lblNameSupplier.Text = ofrmSearch.ThirdPartyName
                    txtSupplier.Tag = objSupplier.ID
                End If
                ofrmSearch = Nothing
            End If
            LoadPlans()

        End Sub

        Private Sub btSupplier_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btSupplier.Click
            Dim objSupplier As New Suppliers.clsSuppliers
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 2
            ofrmSearch.LastName = False
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objSupplier = ofrmSearch.Supplier
                txtSupplier.Text = objSupplier.AmadeusIataCode
                lblNameSupplier.Text = ofrmSearch.ThirdPartyName
                txtSupplier.Tag = objSupplier.ID
            End If
            LoadPlans()
        End Sub

        Private Sub chkContabiliza_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            If chkContabiliza.Checked = True Then
                intConta = 1
            Else
                intConta = 0
            End If
        End Sub

        Private Sub chkIva_CheckedChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkIva.CheckedChanged
            If chkIva.Checked = True Then
                intIva = 1
            Else
                intIva = 0
            End If
        End Sub

        Private Sub chkTasa_CheckedChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkTasa.CheckedChanged
            If chkTasa.Checked = True Then
                intTasa = 1
            Else
                intTasa = 0
            End If
        End Sub
    End Class
End Namespace

