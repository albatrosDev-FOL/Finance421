Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports System.IO

Namespace Reports
    Public Class frmSalesPax
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)


        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private frmPrim As frmMain
        Private mintThirdID As Integer
        Private mintSupplierID As Integer
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private LocalCoin() As Boolean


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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdFindThird As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtThirdParty As System.Windows.Forms.TextBox
        Friend WithEvents Label11 As System.Windows.Forms.Label
        Friend WithEvents lblThird As System.Windows.Forms.Label
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents grpThirdParty As System.Windows.Forms.GroupBox
        Friend WithEvents rdbtnOneSupplier As System.Windows.Forms.RadioButton
        Friend WithEvents rdBtnAllSuplier As System.Windows.Forms.RadioButton
        Friend WithEvents cmdSearchDesde As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtDesdeSupplierName As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cboCoin As System.Windows.Forms.ComboBox
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesPax))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cboCoin = New System.Windows.Forms.ComboBox()
        Me.grpThirdParty = New System.Windows.Forms.GroupBox()
        Me.rdbtnOneSupplier = New System.Windows.Forms.RadioButton()
        Me.rdBtnAllSuplier = New System.Windows.Forms.RadioButton()
        Me.cmdSearchDesde = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtDesdeSupplierName = New System.Windows.Forms.TextBox()
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.lblThird = New IntegraMenuUserC.uscLabel()
        Me.cmdFindThird = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtThirdParty = New System.Windows.Forms.TextBox()
        Me.Label11 = New IntegraMenuUserC.uscLabel()
        Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox1.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.grpThirdParty.SuspendLayout
        Me.grbPeriod.SuspendLayout
        Me.SuspendLayout
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"),System.Windows.Forms.ImageListStreamer)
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
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.grpThirdParty)
        Me.GroupBox1.Controls.Add(Me.grbPeriod)
        Me.GroupBox1.Controls.Add(Me.lblThird)
        Me.GroupBox1.Controls.Add(Me.cmdFindThird)
        Me.GroupBox1.Controls.Add(Me.txtThirdParty)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 58)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(424, 201)
        Me.GroupBox1.TabIndex = 21
        Me.GroupBox1.TabStop = false
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cboCoin)
        Me.GroupBox2.Location = New System.Drawing.Point(291, 104)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(128, 89)
        Me.GroupBox2.TabIndex = 28
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Moneda"
        '
        'cboCoin
        '
        Me.cboCoin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCoin.Location = New System.Drawing.Point(16, 51)
        Me.cboCoin.Name = "cboCoin"
        Me.cboCoin.Size = New System.Drawing.Size(96, 21)
        Me.cboCoin.TabIndex = 8
        '
        'grpThirdParty
        '
        Me.grpThirdParty.Controls.Add(Me.rdbtnOneSupplier)
        Me.grpThirdParty.Controls.Add(Me.rdBtnAllSuplier)
        Me.grpThirdParty.Controls.Add(Me.cmdSearchDesde)
        Me.grpThirdParty.Controls.Add(Me.txtDesdeSupplierName)
        Me.grpThirdParty.Location = New System.Drawing.Point(6, 104)
        Me.grpThirdParty.Name = "grpThirdParty"
        Me.grpThirdParty.Size = New System.Drawing.Size(279, 89)
        Me.grpThirdParty.TabIndex = 26
        Me.grpThirdParty.TabStop = false
        Me.grpThirdParty.Text = "Seleccion Proveedor"
        '
        'rdbtnOneSupplier
        '
        Me.rdbtnOneSupplier.AutoSize = true
        Me.rdbtnOneSupplier.Location = New System.Drawing.Point(112, 22)
        Me.rdbtnOneSupplier.Name = "rdbtnOneSupplier"
        Me.rdbtnOneSupplier.Size = New System.Drawing.Size(91, 17)
        Me.rdbtnOneSupplier.TabIndex = 6
        Me.rdbtnOneSupplier.Text = "Un Proveedor"
        '
        'rdBtnAllSuplier
        '
        Me.rdBtnAllSuplier.AutoSize = true
        Me.rdBtnAllSuplier.Checked = true
        Me.rdBtnAllSuplier.Location = New System.Drawing.Point(16, 22)
        Me.rdBtnAllSuplier.Name = "rdBtnAllSuplier"
        Me.rdBtnAllSuplier.Size = New System.Drawing.Size(55, 17)
        Me.rdBtnAllSuplier.TabIndex = 5
        Me.rdBtnAllSuplier.TabStop = true
        Me.rdBtnAllSuplier.Text = "Todos"
        '
        'cmdSearchDesde
        '
        Me.cmdSearchDesde.Location = New System.Drawing.Point(240, 52)
        Me.cmdSearchDesde.Name = "cmdSearchDesde"
        Me.cmdSearchDesde.Size = New System.Drawing.Size(24, 21)
        Me.cmdSearchDesde.TabIndex = 7
        Me.cmdSearchDesde.Text = "..."
        Me.cmdSearchDesde.Visible = false
        '
        'txtDesdeSupplierName
        '
        Me.txtDesdeSupplierName.Enabled = false
        Me.txtDesdeSupplierName.Location = New System.Drawing.Point(16, 52)
        Me.txtDesdeSupplierName.Name = "txtDesdeSupplierName"
        Me.txtDesdeSupplierName.Size = New System.Drawing.Size(216, 20)
        Me.txtDesdeSupplierName.TabIndex = 3
        Me.txtDesdeSupplierName.Visible = false
        '
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.lblInitial)
        Me.grbPeriod.Controls.Add(Me.lblFinal)
        Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
        Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
        Me.grbPeriod.Location = New System.Drawing.Point(6, 46)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Size = New System.Drawing.Size(413, 52)
        Me.grbPeriod.TabIndex = 25
        Me.grbPeriod.TabStop = false
        Me.grbPeriod.Text = "Período de Ventas"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(16, 22)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(38, 13)
        Me.lblInitial.TabIndex = 4
        Me.lblInitial.Text = "Desde"
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(200, 22)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(35, 13)
        Me.lblFinal.TabIndex = 3
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(256, 22)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(88, 20)
        Me.dtpFinalDate.TabIndex = 4
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(72, 22)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
        Me.dtpInitialDate.TabIndex = 3
        '
        'lblThird
        '
        Me.lblThird.AutoSize = true
        Me.lblThird.Location = New System.Drawing.Point(200, 15)
        Me.lblThird.Name = "lblThird"
        Me.lblThird.Size = New System.Drawing.Size(0, 13)
        Me.lblThird.TabIndex = 24
        '
        'cmdFindThird
        '
        Me.cmdFindThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdFindThird.Location = New System.Drawing.Point(168, 14)
        Me.cmdFindThird.Name = "cmdFindThird"
        Me.cmdFindThird.Size = New System.Drawing.Size(24, 22)
        Me.cmdFindThird.TabIndex = 2
        Me.cmdFindThird.Text = "..."
        '
        'txtThirdParty
        '
        Me.txtThirdParty.Location = New System.Drawing.Point(62, 16)
        Me.txtThirdParty.Name = "txtThirdParty"
        Me.txtThirdParty.Size = New System.Drawing.Size(100, 20)
        Me.txtThirdParty.TabIndex = 1
        '
        'Label11
        '
        Me.Label11.AutoSize = true
        Me.Label11.Location = New System.Drawing.Point(13, 19)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(39, 13)
        Me.Label11.TabIndex = 21
        Me.Label11.Text = "Cliente"
        '
        'cmdAccept
        '
        Me.cmdAccept.Location = New System.Drawing.Point(347, 265)
        Me.cmdAccept.Name = "cmdAccept"
        Me.cmdAccept.Size = New System.Drawing.Size(80, 22)
        Me.cmdAccept.TabIndex = 9
        Me.cmdAccept.Text = "Aceptar"
        '
        'frmSalesPax
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.cmdAccept)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmSalesPax"
        Me.Size = New System.Drawing.Size(433, 296)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.Controls.SetChildIndex(Me.cmdAccept, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.grpThirdParty.ResumeLayout(false)
        Me.grpThirdParty.PerformLayout
        Me.grbPeriod.ResumeLayout(false)
        Me.grbPeriod.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmSalesPax_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            LoadCoins()
            Me.txtDesdeSupplierName.Tag = 0

        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click

            Dim IdSupplier As Int32
            If Me.mintThirdID = 0 Then
                MsgBox("Seleccione un cliente", MsgBoxStyle.Information, Me.Text)
                Exit Sub
            End If

            If Me.rdbtnOneSupplier.Checked And Me.txtDesdeSupplierName.Tag = 0 Then
                MsgBox("Seleccione un proveedor", MsgBoxStyle.Information, Me.Text)
                Exit Sub
            End If

            If rdBtnAllSuplier.Checked = True Then
                IdSupplier = 0
            Else
                IdSupplier = txtDesdeSupplierName.Tag
            End If

            PrintSalesBypax(Me.cboCoin.Text, mintThirdID, IdSupplier, dtpInitialDate.Value, dtpFinalDate.Value)

        End Sub

        Private Function PrintSalesBypax(ByVal coin As String, ByVal IdCustomer As Integer, ByVal IdSupplier As Integer, ByVal FecIni As Date, ByVal FecFin As Date)
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_ReadInvoiceDetail"

            Dim strNomInforme As String
            strNomInforme = "rptSalesPax.rpt"

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@cusThirdPartyId", DbType.Int32, IdCustomer, ParameterDirection.Input)
            AddParameter("@supThirdPartyId", DbType.Int32, IdSupplier, ParameterDirection.Input)
            AddParameter("@InitialDate", DbType.DateTime, FecIni, ParameterDirection.Input)
            AddParameter("@FinalDate", DbType.DateTime, FecFin, ParameterDirection.Input)
            AddParameter("@ShowItinerary", DbType.Boolean, True, ParameterDirection.Input)
            AddParameter("@ShowAerealSales", DbType.Boolean, True, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsClientes As DataSet
                dsClientes = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\" & strNomInforme)
                rptReport.SetParameterValue("InitialDate", FecIni)
                rptReport.SetParameterValue("FinalDate", FecFin)
                rptReport.SetParameterValue("Coin", cboCoin.Text)
                rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsClientes.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                ' objfrmReportView.Tittle = me.tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.WindowState = FormWindowState.Maximized

                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsClientes = Nothing

            Else
                MsgBox("Error al generar el reporte " & _
                        objDatabase.ErrorNumber.ToString & _
                        objDatabase.ErrorDescription)
            End If

        End Function


        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub cmdSearchDesde_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchDesde.Click
            Dim objFormSearchCustomer As New frmCustomerSearch

            objFormSearchCustomer.ThirdPartyTypeID = 2
            objFormSearchCustomer.LastName = True
            objFormSearchCustomer.SearchName = " Buscar Proveedor"
            objFormSearchCustomer.ShowDialog()

            If objFormSearchCustomer.OK = True Then
                Dim objSupplier As Suppliers.clsSuppliers
                objSupplier = objFormSearchCustomer.Supplier
                mintSupplierID = objSupplier.ThirdPartyID
                Me.txtDesdeSupplierName.Text = objFormSearchCustomer.ThirdPartyName
                Me.txtDesdeSupplierName.Tag = mintSupplierID
            Else
                mintSupplierID = 0
                Me.txtDesdeSupplierName.Text = ""
            End If

            objFormSearchCustomer = Nothing
        End Sub

        Private Sub rdbtnOneSupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnOneSupplier.CheckedChanged
            If rdbtnOneSupplier.Checked = True Then
                rdBtnAllSuplier.Checked = False
                txtDesdeSupplierName.Visible = True
                cmdSearchDesde.Visible = True
            End If
        End Sub

        Private Sub rdBtnAllSuplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdBtnAllSuplier.CheckedChanged
            If rdBtnAllSuplier.Checked = True Then
                rdbtnOneSupplier.Checked = False
                txtDesdeSupplierName.Visible = False
                cmdSearchDesde.Visible = False
                Me.txtDesdeSupplierName.Tag = 0
            Else
                rdbtnOneSupplier.Checked = True
                txtDesdeSupplierName.Visible = True
                cmdSearchDesde.Visible = True
                txtDesdeSupplierName.Text = ""
            End If

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir
                    ' despues quitar
                    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
                    ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True    'salvar
                    ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True    'deshacer
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()


            End Select

        End Sub

        Private Sub txtThirdParty_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtThirdParty.Leave

            If Me.txtThirdParty.Text.Length <= 2 Then
                Exit Sub
            End If

            Dim dsclient As DataSet
            mobjThridParty = New ThirdParties.clsThirdParties
            mobjThridParty.UdlFileName = gstrBackOfficeUDLName
            mobjThridParty.DocumentNumber = Me.txtThirdParty.Text
            mobjThridParty.FirstName = "%"
            mobjThridParty.LastName = "%"
            mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID

            dsclient = mobjThridParty.List()

            If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindThird_Click(oo, ii)

            Else

                Me.lblThird.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))
                mintThirdID = dsclient.Tables(0).Rows(0).Item("ID")

            End If

            dsclient = Nothing
            mobjThridParty = Nothing

        End Sub

        Private Sub cmdFindThird_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindThird.Click

            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc
            objfrmSearchT.objThirdParty = mobjThridParty
            objfrmSearchT.ThirdPartyTypeID = 0
            objfrmSearchT.ShowDialog()

            If mobjThridParty.DocumentNumber <> Nothing Then

                Me.txtThirdParty.Text = mobjThridParty.DocumentNumber
                Me.lblThird.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)
                mintThirdID = mobjThridParty.ID

            Else

                MsgBox("Debe seleccionar un tercero")
                Me.txtThirdParty.Focus()

            End If

            mobjThridParty = Nothing
            objfrmSearchT = Nothing

        End Sub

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
                        ReDim Preserve LocalCoin(i)
                        LocalCoin(i) = drCoin("islocal")
                        i += 1
                    Loop
                    objDb = Nothing

                    '        cboCoin.SelectedIndex = 0
                    For i = 0 To LocalCoin.GetUpperBound(0)
                        If LocalCoin(i) = True Then
                            cboCoin.SelectedIndex = i
                        End If
                    Next

                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub

    End Class

End Namespace
