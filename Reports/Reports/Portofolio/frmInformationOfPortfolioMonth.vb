Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports


    Public Class frmInformationOfPortfolioMonth
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private frmPrim As frmMain
        Private objParameters As Collection
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private iTipo As Integer
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents txtHasta As System.Windows.Forms.TextBox
        Friend WithEvents txtDesde As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Private strCityIataCode As String

        Public Property Tipo() As Integer
            Get
                Return iTipo
            End Get
            Set(ByVal Value As Integer)
                iTipo = Value
            End Set
        End Property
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
        Friend WithEvents grdCortDate As System.Windows.Forms.GroupBox
        Friend WithEvents grpTravelAgencyBranch As System.Windows.Forms.GroupBox
        Friend WithEvents grpThirdParty As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents chkAllBranch As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllThird As System.Windows.Forms.CheckBox
        Friend WithEvents lblThird1 As System.Windows.Forms.Label
        Friend WithEvents lblThird2 As System.Windows.Forms.Label
        Friend WithEvents cboTravelAgencyBranchId As System.Windows.Forms.ComboBox
        Friend WithEvents txtThirdParty As System.Windows.Forms.TextBox
        Friend WithEvents datDateLimit As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdFindThird As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmInformationOfPortfolioMonth))
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grdCortDate = New System.Windows.Forms.GroupBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.grpThirdParty = New System.Windows.Forms.GroupBox()
            Me.lblThird2 = New IntegraMenuUserC.uscLabel()
            Me.lblThird1 = New IntegraMenuUserC.uscLabel()
            Me.chkAllThird = New System.Windows.Forms.CheckBox()
            Me.cmdFindThird = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtThirdParty = New System.Windows.Forms.TextBox()
            Me.grpTravelAgencyBranch = New System.Windows.Forms.GroupBox()
            Me.chkAllBranch = New System.Windows.Forms.CheckBox()
            Me.cboTravelAgencyBranchId = New System.Windows.Forms.ComboBox()
            Me.datDateLimit = New System.Windows.Forms.DateTimePicker()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtHasta = New System.Windows.Forms.TextBox()
            Me.txtDesde = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.grdCortDate.SuspendLayout()
            Me.grpThirdParty.SuspendLayout()
            Me.grpTravelAgencyBranch.SuspendLayout()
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
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(229, 283)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(75, 21)
            Me.cmdAccept.TabIndex = 8
            Me.cmdAccept.Text = "Aceptar"
            '
            'grdCortDate
            '
            Me.grdCortDate.Controls.Add(Me.Label1)
            Me.grdCortDate.Controls.Add(Me.grpThirdParty)
            Me.grdCortDate.Controls.Add(Me.grpTravelAgencyBranch)
            Me.grdCortDate.Controls.Add(Me.datDateLimit)
            Me.grdCortDate.Location = New System.Drawing.Point(3, 54)
            Me.grdCortDate.Name = "grdCortDate"
            Me.grdCortDate.Size = New System.Drawing.Size(307, 169)
            Me.grdCortDate.TabIndex = 12
            Me.grdCortDate.TabStop = False
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(10, 21)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(88, 15)
            Me.Label1.TabIndex = 15
            Me.Label1.Text = "Fecha de Corte:"
            '
            'grpThirdParty
            '
            Me.grpThirdParty.Controls.Add(Me.lblThird2)
            Me.grpThirdParty.Controls.Add(Me.lblThird1)
            Me.grpThirdParty.Controls.Add(Me.chkAllThird)
            Me.grpThirdParty.Controls.Add(Me.cmdFindThird)
            Me.grpThirdParty.Controls.Add(Me.txtThirdParty)
            Me.grpThirdParty.Location = New System.Drawing.Point(5, 99)
            Me.grpThirdParty.Name = "grpThirdParty"
            Me.grpThirdParty.Size = New System.Drawing.Size(296, 66)
            Me.grpThirdParty.TabIndex = 14
            Me.grpThirdParty.TabStop = False
            Me.grpThirdParty.Text = "Clientes"
            '
            'lblThird2
            '
            Me.lblThird2.AutoSize = True
            Me.lblThird2.Location = New System.Drawing.Point(24, 82)
            Me.lblThird2.Name = "lblThird2"
            Me.lblThird2.Size = New System.Drawing.Size(0, 13)
            Me.lblThird2.TabIndex = 27
            '
            'lblThird1
            '
            Me.lblThird1.AutoSize = True
            Me.lblThird1.Location = New System.Drawing.Point(13, 39)
            Me.lblThird1.Name = "lblThird1"
            Me.lblThird1.Size = New System.Drawing.Size(0, 13)
            Me.lblThird1.TabIndex = 26
            '
            'chkAllThird
            '
            Me.chkAllThird.Checked = True
            Me.chkAllThird.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllThird.Location = New System.Drawing.Point(232, 19)
            Me.chkAllThird.Name = "chkAllThird"
            Me.chkAllThird.Size = New System.Drawing.Size(58, 15)
            Me.chkAllThird.TabIndex = 22
            Me.chkAllThird.Text = "Todos"
            '
            'cmdFindThird
            '
            Me.cmdFindThird.Enabled = False
            Me.cmdFindThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird.Location = New System.Drawing.Point(200, 15)
            Me.cmdFindThird.Name = "cmdFindThird"
            Me.cmdFindThird.Size = New System.Drawing.Size(24, 21)
            Me.cmdFindThird.TabIndex = 19
            Me.cmdFindThird.Text = "..."
            '
            'txtThirdParty
            '
            Me.txtThirdParty.Enabled = False
            Me.txtThirdParty.Location = New System.Drawing.Point(8, 16)
            Me.txtThirdParty.Name = "txtThirdParty"
            Me.txtThirdParty.Size = New System.Drawing.Size(192, 20)
            Me.txtThirdParty.TabIndex = 18
            '
            'grpTravelAgencyBranch
            '
            Me.grpTravelAgencyBranch.Controls.Add(Me.chkAllBranch)
            Me.grpTravelAgencyBranch.Controls.Add(Me.cboTravelAgencyBranchId)
            Me.grpTravelAgencyBranch.Location = New System.Drawing.Point(5, 45)
            Me.grpTravelAgencyBranch.Name = "grpTravelAgencyBranch"
            Me.grpTravelAgencyBranch.Size = New System.Drawing.Size(296, 45)
            Me.grpTravelAgencyBranch.TabIndex = 13
            Me.grpTravelAgencyBranch.TabStop = False
            Me.grpTravelAgencyBranch.Text = "Sucursales"
            '
            'chkAllBranch
            '
            Me.chkAllBranch.Checked = True
            Me.chkAllBranch.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllBranch.Location = New System.Drawing.Point(232, 18)
            Me.chkAllBranch.Name = "chkAllBranch"
            Me.chkAllBranch.Size = New System.Drawing.Size(58, 15)
            Me.chkAllBranch.TabIndex = 1
            Me.chkAllBranch.Text = "Todas"
            '
            'cboTravelAgencyBranchId
            '
            Me.cboTravelAgencyBranchId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTravelAgencyBranchId.Enabled = False
            Me.cboTravelAgencyBranchId.Location = New System.Drawing.Point(8, 15)
            Me.cboTravelAgencyBranchId.Name = "cboTravelAgencyBranchId"
            Me.cboTravelAgencyBranchId.Size = New System.Drawing.Size(216, 21)
            Me.cboTravelAgencyBranchId.TabIndex = 0
            '
            'datDateLimit
            '
            Me.datDateLimit.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.datDateLimit.Location = New System.Drawing.Point(104, 16)
            Me.datDateLimit.Name = "datDateLimit"
            Me.datDateLimit.Size = New System.Drawing.Size(112, 20)
            Me.datDateLimit.TabIndex = 1
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.txtHasta)
            Me.GroupBox1.Controls.Add(Me.txtDesde)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 232)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(307, 47)
            Me.GroupBox1.TabIndex = 15
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Rango Dias Vencimiento"
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(143, 21)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(46, 15)
            Me.Label5.TabIndex = 31
            Me.Label5.Text = "Final:"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(10, 21)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(53, 15)
            Me.Label4.TabIndex = 30
            Me.Label4.Text = "Inicial:"
            '
            'txtHasta
            '
            Me.txtHasta.Location = New System.Drawing.Point(195, 18)
            Me.txtHasta.Name = "txtHasta"
            Me.txtHasta.Size = New System.Drawing.Size(58, 20)
            Me.txtHasta.TabIndex = 29
            Me.txtHasta.Text = "0"
            Me.txtHasta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtDesde
            '
            Me.txtDesde.Location = New System.Drawing.Point(69, 18)
            Me.txtDesde.Name = "txtDesde"
            Me.txtDesde.Size = New System.Drawing.Size(50, 20)
            Me.txtDesde.TabIndex = 28
            Me.txtDesde.Text = "0"
            Me.txtDesde.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(24, 82)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(0, 13)
            Me.Label2.TabIndex = 27
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(16, 37)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(0, 13)
            Me.Label3.TabIndex = 26
            '
            'frmInformationOfPortfolioMonth
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.grdCortDate)
            Me.Controls.Add(Me.cmdAccept)
            Me.Name = "frmInformationOfPortfolioMonth"
            Me.Size = New System.Drawing.Size(313, 324)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.grdCortDate, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.grdCortDate.ResumeLayout(False)
            Me.grpThirdParty.ResumeLayout(False)
            Me.grpThirdParty.PerformLayout()
            Me.grpTravelAgencyBranch.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private Sub frmInformationOfPortfolio_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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


            strCityIataCode = ""
            Call ListBranches()

            Dim objBasicTable As New BasicTables.clsBasicTable
            Dim dsZona As New DataSet

            Try
                objBasicTable.UdlFileName = gstrBackOfficeUDLName
                objBasicTable.TableName = "Zones"
                objBasicTable.Name = ""

                dsZona = objBasicTable.List

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBasicTable = Nothing
            End Try

            ''''''''''''''''''''''''''''''''

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetVendedor"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            Dim intbranch As Integer

            If Me.chkAllBranch.Checked Then ' todos los vendedores
                intbranch = 0
            Else    ' los vendedores de una sucursal
                intbranch = Me.cboTravelAgencyBranchId.SelectedValue
            End If

            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchID", DbType.Int32, intbranch, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsVendedor As New DataSet
                dsVendedor = objDatabase.Dataset
            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

            ''''''''''''''''''''''''''''''
            If Me.Tipo = 0 Then
                Dim objBasicTable1 As New BasicTables.clsBasicTable
                Dim dsZona1 As New DataSet

                Try
                    objBasicTable1.UdlFileName = gstrBackOfficeUDLName
                    objBasicTable1.TableName = "CustomerType"
                    objBasicTable1.Name = ""

                    dsZona1 = objBasicTable1.List
                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objBasicTable1 = Nothing
                End Try

            Else
                Me.grpThirdParty.Text = "Proveedores "

            End If

        End Sub
        Private Sub ListBranches()
            Dim objBranch As New TravelAgencies.clsTravelAgencyBranches
            Dim dsBranch As New DataSet
            Try
                objBranch.UdlFileName = gstrBackOfficeUDLName
                objBranch.CityIataCode = strCityIataCode

                dsBranch = objBranch.ListBranchByIATACode

                Me.cboTravelAgencyBranchId.DataSource = Nothing
                Me.cboTravelAgencyBranchId.Items.Clear()
                Me.cboTravelAgencyBranchId.DataSource = dsBranch.Tables(0)
                Me.cboTravelAgencyBranchId.DisplayMember = "Name"
                Me.cboTravelAgencyBranchId.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBranch = Nothing
            End Try
        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click
            If String.IsNullOrEmpty(Me.txtHasta.Text) Or String.IsNullOrEmpty(Me.txtDesde.Text) Then
                Exit Sub
            End If
            If Not IsNumeric(Me.txtHasta.Text) And Not IsNumeric(Me.txtDesde.Text) Then
                Exit Sub
            End If

            If CInt(Me.txtHasta.Text) < CInt(Me.txtDesde.Text) Then

                MsgBox("Valide los valores ingresados para el Rango de días de vencimiento")
                Exit Sub

            End If



            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_rptInformationOfPortfolioMonth"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@datDateLimit", DbType.DateTime, datDateLimit.Value, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchId", DbType.Int32, IIf(chkAllBranch.Checked, Nothing, cboTravelAgencyBranchId.SelectedValue), ParameterDirection.Input)
            AddParameter("@strThirdParty", DbType.String, IIf(chkAllThird.Checked, Nothing, txtThirdParty.Text), ParameterDirection.Input)
            AddParameter("@intDesde", DbType.Int32, CInt(Me.txtDesde.Text), ParameterDirection.Input)
            AddParameter("@intHasta", DbType.Int32, CInt(Me.txtHasta.Text), ParameterDirection.Input)


            If objDatabase.ExecuteSP(objParameters) Then
                Dim dsAuxiliar As DataSet
                dsAuxiliar = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
                Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports\AnalisisOfPortfolio\rptInformationOfPortfolioMonth.rpt")

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsAuxiliar.Tables(0))

                ' rptReport.SetParameterValue("datDateLimit", objParameters.Item(1).value())

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport

                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsAuxiliar = Nothing

            Else
                MsgBox("Error al generar el reporte " & objDatabase.ErrorNumber.ToString & objDatabase.ErrorDescription)
            End If

            objDatabase = Nothing
        End Sub
        Private Sub txtThirdParty_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtThirdParty.Leave

            If Len(Me.txtThirdParty.Text) > 0 Then
                Dim dsclient As DataSet
                mobjThridParty = New ThirdParties.clsThirdParties
                mobjThridParty.UdlFileName = gstrBackOfficeUDLName

                'mobjThridParty.ThirdPartyTypeID = 0
                mobjThridParty.DocumentNumber = Me.txtThirdParty.Text
                mobjThridParty.FirstName = "%"
                mobjThridParty.LastName = "%"
                mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID

                dsclient = mobjThridParty.List()

                If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                    MsgBox("No existe el tercero")
                    Dim oo As Object
                    Dim ii As System.EventArgs
                    cmdFindThird_Click(oo, ii)

                Else

                    Me.lblThird1.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))

                End If

                dsclient = Nothing
                mobjThridParty = Nothing
            End If
        End Sub
        Private Sub cmdFindThird_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindThird.Click

            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc

            objfrmSearchT.objThirdParty = mobjThridParty

            objfrmSearchT.ThirdPartyTypeID = 0

            objfrmSearchT.ShowDialog()

            Me.txtThirdParty.Text = mobjThridParty.DocumentNumber
            Me.lblThird1.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)

            mobjThridParty = Nothing
            objfrmSearchT = Nothing

        End Sub
        Private Sub chkAllThird_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllThird.CheckedChanged

            If Me.chkAllThird.Checked Then

                Me.txtThirdParty.Enabled = False
                Me.cmdFindThird.Enabled = False
            Else

                Me.txtThirdParty.Enabled = True
                Me.cmdFindThird.Enabled = True
                Me.txtThirdParty.Focus()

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
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True    'eliminar

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select
        End Sub
        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function
        Private Sub chkAllBranch_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllBranch.CheckedChanged
            If Me.chkAllBranch.Checked Then
                Me.cboTravelAgencyBranchId.Enabled = False
            Else
                Me.cboTravelAgencyBranchId.Enabled = True
            End If
        End Sub

        Private Sub txtDesde_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDesde.GotFocus
            'Me.txtDesde.SelectAll()
        End Sub

        Private Sub txtDesde_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtDesde.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtDesde_Leave(sender As Object, e As System.EventArgs) Handles txtDesde.Leave
            If Not String.IsNullOrEmpty(txtDesde.Text) Then
                If Not IsNumeric(txtDesde.Text) Then
                    txtDesde.Text = Format(CInt(txtDesde.Text), "###,###")
                End If
            End If
        End Sub
        Private Sub txtHasta_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtHasta.GotFocus
            'Me.txtHasta.SelectAll()
        End Sub

        Private Sub txtHasta_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtHasta.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtHasta_Leave(sender As Object, e As System.EventArgs) Handles txtHasta.Leave
            If Not String.IsNullOrEmpty(txtHasta.Text) Then
                If Not IsNumeric(txtHasta.Text) Then
                    txtHasta.Text = Format(CInt(txtHasta.Text), "###,###")
                End If
            End If
        End Sub
    End Class

End Namespace
