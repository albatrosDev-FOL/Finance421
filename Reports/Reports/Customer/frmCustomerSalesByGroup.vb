Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmCustomerSalesByGroup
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
        Friend WithEvents txtCustomerName As System.Windows.Forms.TextBox
        Friend WithEvents optAllCCenter As System.Windows.Forms.RadioButton
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents txtCustomerDocument As System.Windows.Forms.TextBox
        Friend WithEvents fraCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents cboCostCenter As System.Windows.Forms.ComboBox
        Friend WithEvents optCostCenter As System.Windows.Forms.RadioButton
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents fraCCenter As System.Windows.Forms.GroupBox
        Friend WithEvents dtpFrom As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpto As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdSearchCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents rbtnAll As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtOne As System.Windows.Forms.RadioButton
        Friend WithEvents lblCoin As System.Windows.Forms.Label
        Friend WithEvents cboCoin As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCustomerSalesByGroup))
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.txtCustomerDocument = New System.Windows.Forms.TextBox()
        Me.txtCustomerName = New System.Windows.Forms.TextBox()
        Me.cmdSearchCustomer = New IntegraMenuUserC.uscIntegraBoton()
        Me.cboCostCenter = New System.Windows.Forms.ComboBox()
        Me.optCostCenter = New System.Windows.Forms.RadioButton()
        Me.optAllCCenter = New System.Windows.Forms.RadioButton()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
        Me.dtpto = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblCoin = New IntegraMenuUserC.uscLabel()
        Me.cboCoin = New System.Windows.Forms.ComboBox()
        Me.fraCustomer = New System.Windows.Forms.GroupBox()
        Me.rdbtOne = New System.Windows.Forms.RadioButton()
        Me.rbtnAll = New System.Windows.Forms.RadioButton()
        Me.fraCCenter = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.cmdok = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox1.SuspendLayout
        Me.fraCustomer.SuspendLayout
        Me.fraCCenter.SuspendLayout
        Me.GroupBox2.SuspendLayout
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
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(16, 59)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Documento"
        '
        'txtCustomerDocument
        '
        Me.txtCustomerDocument.Location = New System.Drawing.Point(96, 59)
        Me.txtCustomerDocument.MaxLength = 20
        Me.txtCustomerDocument.Name = "txtCustomerDocument"
        Me.txtCustomerDocument.Size = New System.Drawing.Size(122, 20)
        Me.txtCustomerDocument.TabIndex = 1
        '
        'txtCustomerName
        '
        Me.txtCustomerName.Location = New System.Drawing.Point(19, 100)
        Me.txtCustomerName.Name = "txtCustomerName"
        Me.txtCustomerName.ReadOnly = true
        Me.txtCustomerName.Size = New System.Drawing.Size(229, 20)
        Me.txtCustomerName.TabIndex = 2
        '
        'cmdSearchCustomer
        '
        Me.cmdSearchCustomer.Location = New System.Drawing.Point(224, 58)
        Me.cmdSearchCustomer.Name = "cmdSearchCustomer"
        Me.cmdSearchCustomer.Size = New System.Drawing.Size(24, 20)
        Me.cmdSearchCustomer.TabIndex = 3
        Me.cmdSearchCustomer.Text = "..."
        '
        'cboCostCenter
        '
        Me.cboCostCenter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCostCenter.Location = New System.Drawing.Point(137, 55)
        Me.cboCostCenter.Name = "cboCostCenter"
        Me.cboCostCenter.Size = New System.Drawing.Size(111, 21)
        Me.cboCostCenter.TabIndex = 5
        '
        'optCostCenter
        '
        Me.optCostCenter.AutoSize = true
        Me.optCostCenter.Location = New System.Drawing.Point(19, 54)
        Me.optCostCenter.Name = "optCostCenter"
        Me.optCostCenter.Size = New System.Drawing.Size(106, 17)
        Me.optCostCenter.TabIndex = 6
        Me.optCostCenter.Text = "Grupo Especifico"
        '
        'optAllCCenter
        '
        Me.optAllCCenter.AutoSize = true
        Me.optAllCCenter.Checked = true
        Me.optAllCCenter.Location = New System.Drawing.Point(19, 26)
        Me.optAllCCenter.Name = "optAllCCenter"
        Me.optAllCCenter.Size = New System.Drawing.Size(108, 17)
        Me.optAllCCenter.TabIndex = 7
        Me.optAllCCenter.TabStop = true
        Me.optAllCCenter.Text = "Todos los Grupos"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(16, 82)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(79, 13)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Nombre Cliente"
        '
        'dtpFrom
        '
        Me.dtpFrom.CustomFormat = "dd/MM/yyyy"
        Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFrom.Location = New System.Drawing.Point(110, 16)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.Size = New System.Drawing.Size(120, 20)
        Me.dtpFrom.TabIndex = 9
        Me.dtpFrom.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
        '
        'dtpto
        '
        Me.dtpto.CustomFormat = "dd/MM/yyyy"
        Me.dtpto.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpto.Location = New System.Drawing.Point(110, 42)
        Me.dtpto.Name = "dtpto"
        Me.dtpto.Size = New System.Drawing.Size(120, 20)
        Me.dtpto.TabIndex = 10
        Me.dtpto.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblCoin)
        Me.GroupBox1.Controls.Add(Me.cboCoin)
        Me.GroupBox1.Controls.Add(Me.fraCustomer)
        Me.GroupBox1.Controls.Add(Me.fraCCenter)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 55)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(271, 357)
        Me.GroupBox1.TabIndex = 11
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Criterios de Busqueda"
        '
        'lblCoin
        '
        Me.lblCoin.AutoSize = true
        Me.lblCoin.Location = New System.Drawing.Point(22, 316)
        Me.lblCoin.Name = "lblCoin"
        Me.lblCoin.Size = New System.Drawing.Size(46, 13)
        Me.lblCoin.TabIndex = 16
        Me.lblCoin.Text = "Moneda"
        '
        'cboCoin
        '
        Me.cboCoin.Location = New System.Drawing.Point(120, 316)
        Me.cboCoin.Name = "cboCoin"
        Me.cboCoin.Size = New System.Drawing.Size(136, 21)
        Me.cboCoin.TabIndex = 15
        '
        'fraCustomer
        '
        Me.fraCustomer.Controls.Add(Me.rdbtOne)
        Me.fraCustomer.Controls.Add(Me.rbtnAll)
        Me.fraCustomer.Controls.Add(Me.cmdSearchCustomer)
        Me.fraCustomer.Controls.Add(Me.Label2)
        Me.fraCustomer.Controls.Add(Me.txtCustomerDocument)
        Me.fraCustomer.Controls.Add(Me.txtCustomerName)
        Me.fraCustomer.Controls.Add(Me.Label1)
        Me.fraCustomer.Location = New System.Drawing.Point(6, 20)
        Me.fraCustomer.Name = "fraCustomer"
        Me.fraCustomer.Size = New System.Drawing.Size(257, 126)
        Me.fraCustomer.TabIndex = 11
        Me.fraCustomer.TabStop = false
        Me.fraCustomer.Text = "Selección de Cliente"
        '
        'rdbtOne
        '
        Me.rdbtOne.AutoSize = true
        Me.rdbtOne.Location = New System.Drawing.Point(163, 22)
        Me.rdbtOne.Name = "rdbtOne"
        Me.rdbtOne.Size = New System.Drawing.Size(73, 17)
        Me.rdbtOne.TabIndex = 10
        Me.rdbtOne.Text = "Un cliente"
        '
        'rbtnAll
        '
        Me.rbtnAll.AutoSize = true
        Me.rbtnAll.Checked = true
        Me.rbtnAll.Location = New System.Drawing.Point(19, 22)
        Me.rbtnAll.Name = "rbtnAll"
        Me.rbtnAll.Size = New System.Drawing.Size(110, 17)
        Me.rbtnAll.TabIndex = 9
        Me.rbtnAll.TabStop = true
        Me.rbtnAll.Text = "Todos los clientes"
        '
        'fraCCenter
        '
        Me.fraCCenter.Controls.Add(Me.optCostCenter)
        Me.fraCCenter.Controls.Add(Me.cboCostCenter)
        Me.fraCCenter.Controls.Add(Me.optAllCCenter)
        Me.fraCCenter.Location = New System.Drawing.Point(6, 228)
        Me.fraCCenter.Name = "fraCCenter"
        Me.fraCCenter.Size = New System.Drawing.Size(257, 82)
        Me.fraCCenter.TabIndex = 0
        Me.fraCCenter.TabStop = false
        Me.fraCCenter.Text = "Selección Grupo de Clientes"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.dtpFrom)
        Me.GroupBox2.Controls.Add(Me.dtpto)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 152)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(257, 74)
        Me.GroupBox2.TabIndex = 14
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Selección de Fechas"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(16, 48)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(38, 13)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "Hasta:"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(16, 21)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(77, 13)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "Ventas Desde:"
        '
        'cmdok
        '
        Me.cmdok.Location = New System.Drawing.Point(184, 418)
        Me.cmdok.Name = "cmdok"
        Me.cmdok.Size = New System.Drawing.Size(75, 21)
        Me.cmdok.TabIndex = 12
        Me.cmdok.Text = "Aceptar"
        '
        'frmCustomerSalesByGroup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.cmdok)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmCustomerSalesByGroup"
        Me.Size = New System.Drawing.Size(277, 451)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.Controls.SetChildIndex(Me.cmdok, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.fraCustomer.ResumeLayout(false)
        Me.fraCustomer.PerformLayout
        Me.fraCCenter.ResumeLayout(false)
        Me.fraCCenter.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Public CustomerId As Integer
        Private mstrUdlFileName As String
        Private objParameters As Collection
        Private frmPrim As frmMain
        Private LocalCoin() As Boolean
        Dim dsGrupos As DataSet

        Public Property UdlFileName() As String
            Get
                Return mstrUdlFileName
            End Get
            Set(ByVal Value As String)
                mstrUdlFileName = Value
            End Set
        End Property 'Archivo donde se encuentra la ruta de la base de datos

        Private Sub cmdok_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdok.Click
            Dim vCustomerId As Integer
            Dim vGroupId As Integer

            If Me.rdbtOne.Checked And Me.txtCustomerDocument.Tag = 0 Then
                MsgBox("Seleccione un cliente", MsgBoxStyle.Exclamation, Me.Text)
                Exit Sub
            End If

            If Me.rbtnAll.Checked Then
                vCustomerId = 0
            Else
                vCustomerId = Me.txtCustomerDocument.Tag
            End If

            If Me.optAllCCenter.Checked Then
                vGroupId = 0
            Else
                vGroupId = Me.cboCostCenter.SelectedValue
            End If

            If Me.optAllCCenter.Checked And Me.cboCostCenter.SelectedIndex = -1 Then
                MsgBox("Seleccione un grupo económico", MsgBoxStyle.Exclamation, Me.Text)
                Exit Sub
            End If
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_ReadInvoiceDetail"



            Dim strNomInforme As String
            strNomInforme = "rptCustomerSalesByGroup.rpt"

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@cusThirdPartyId", DbType.Int32, vCustomerId, ParameterDirection.Input)
            AddParameter("@CustomerGroupId", DbType.Int32, vGroupId, ParameterDirection.Input)
            AddParameter("@InitialDate", DbType.DateTime, Me.dtpFrom.Value, ParameterDirection.Input)
            AddParameter("@FinalDate", DbType.DateTime, Me.dtpto.Value, ParameterDirection.Input)
            AddParameter("@ShowItineraryClass", DbType.Boolean, True, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsClientesCC As DataSet
                dsClientesCC = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Customer\" & strNomInforme)
                rptReport.SetParameterValue("InitialDate", Me.dtpFrom.Value)
                rptReport.SetParameterValue("FinalDate", Me.dtpto.Value)
                rptReport.SetParameterValue("Coin", cboCoin.Text)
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
                MsgBox("Error al generar el reporte " &
                        objDatabase.ErrorNumber.ToString &
                        objDatabase.ErrorDescription)
            End If
        End Sub

        Private Sub txtCustomerDocument_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomerDocument.Leave
            Dim objCustomer As Customer.clsCustomer

            If Len(txtCustomerDocument.Text) > 2 Then
                objCustomer = New Customer.clsCustomer
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = txtCustomerDocument.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"

                        If .Load() Then
                            txtCustomerDocument.Tag = objCustomer.ThirdParty.ID
                            txtCustomerName.Text = IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName), objCustomer.ThirdParty.FirstName)
                            CustomerId = objCustomer.ID
                        End If
                    End With
                Catch ex As Exception
                    objCustomer = Nothing
                End Try
            Else
                txtCustomerDocument.Tag = ""
            End If
        End Sub

        Private Sub cmdSearchCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchCustomer.Click
            ShowCustomerSearchForm()
        End Sub

        Private Sub ShowCustomerSearchForm()
            Dim ofrmSearch As New frmCustomerSearch
            Dim bLoadCCenter As Boolean


            Const CUSTOMER As Integer = 1
            ofrmSearch.ThirdPartyTypeID = CUSTOMER
            ofrmSearch.ShowDialog()

            If ofrmSearch.OK Then
                txtCustomerDocument.Tag = ofrmSearch.Customer.ThirdPartyID
                txtCustomerDocument.Text = ofrmSearch.Customer.ThirdParty.DocumentNumber
                txtCustomerName.Text = IIf(ofrmSearch.Customer.ThirdParty.DocumentTypeID <> 4, ofrmSearch.Customer.ThirdParty.FirstName & " " & ofrmSearch.Customer.ThirdParty.LastName, ofrmSearch.Customer.ThirdParty.FirstName)
                CustomerId = ofrmSearch.CustomerID
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub optCostCenter_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optCostCenter.CheckedChanged
            'If optCostCenter.Checked Then
            '  cboCostCenter.Enabled = True
            '  cboCostCenter.Items.Clear()
            '  LoadGroups()
            '  cboCostCenter.SelectedIndex = 0
            'End If
        End Sub




        Private Sub frmCustomerSalesByCCenter_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'frmPrim = Me.ParentForm
            gTlbDeActivatedEdition()
            gTlbDeActivateNavigation()
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
            Me.txtCustomerName.Tag = 0
            Me.dtpFrom.Value = Now
            Me.dtpto.Value = Now

            Call LoadCoins()
            Call LoadGroups()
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
        '    gTlbRestoreToolBarState(Me.Name)
        'End Sub

        Public Function LoadGroups()
            gLoadComboBoxWithBasicTables("CustomerGroup", Me.cboCostCenter)

            cboCostCenter.SelectedIndex = 0

        End Function 'Lista los grupos de los clientes

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name

            oParam.DbType = Type

            oParam.Value = Value

            oParam.Direction = Direction

            objParameters.Add(oParam)
        End Function

        Private Sub optAllCCenter_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optAllCCenter.CheckedChanged
            'cboCostCenter.Items.Clear()
            cboCostCenter.Enabled = Not Me.optAllCCenter.Checked
        End Sub

        Private Sub rbtnAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtnAll.CheckedChanged
            If rbtnAll.Checked = True Then
                rdbtOne.Checked = False
                Label1.Enabled = False
                Label2.Enabled = False
                txtCustomerDocument.Enabled = False
                cmdSearchCustomer.Enabled = False
                txtCustomerName.Enabled = False
                'optCostCenter.Enabled = True
            Else
                rdbtOne.Checked = True
                Label1.Enabled = True
                Label2.Enabled = True
                txtCustomerDocument.Enabled = True
                cmdSearchCustomer.Enabled = True
                txtCustomerName.Enabled = True
            End If
        End Sub

        Private Sub rdbtOne_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtOne.CheckedChanged
            If rdbtOne.Checked = True Then
                rdbtOne.Checked = True
                Label1.Enabled = True
                Label2.Enabled = True
                txtCustomerDocument.Enabled = True
                cmdSearchCustomer.Enabled = True
                txtCustomerName.Enabled = True
                Me.optAllCCenter.Checked = True
                'optCostCenter.Enabled = False
            Else
                rdbtOne.Checked = False
                Label1.Enabled = False
                Label2.Enabled = False
                txtCustomerDocument.Enabled = False
                cmdSearchCustomer.Enabled = False
                txtCustomerName.Enabled = False
                'optCostCenter.Enabled = True
            End If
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

