Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class FrmRptInvoiceSubProducts
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF

#Region " Código generado por el Diseñador de Windows Forms "

        Public Sub New()
            MyBase.New()

            'El Diseñador de Windows Forms requiere esta llamada.
            InitializeComponent()

            'Agregar cualquier inicialización después de la llamada a InitializeComponent()

        End Sub

        'Form reemplaza a Dispose para limpiar la lista de componentes.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Requerido por el Diseñador de Windows Forms
        Private components As System.ComponentModel.IContainer

        'NOTA: el Diseñador de Windows Forms requiere el siguiente procedimiento
        'Puede modificarse utilizando el Diseñador de Windows Forms. 
        'No lo modifique con el editor de código.
        Friend WithEvents BttonOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents BttonCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents ChkTodas As System.Windows.Forms.CheckBox
        Friend WithEvents CmbBranchFin As System.Windows.Forms.ComboBox
        Friend WithEvents CmbBranchIni As System.Windows.Forms.ComboBox
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents ChkAllProducts As System.Windows.Forms.CheckBox
        Friend WithEvents CmbSubProducts As System.Windows.Forms.ComboBox
        Friend WithEvents GrpBoxBranches As System.Windows.Forms.GroupBox
        Friend WithEvents GrpBoxProducts As System.Windows.Forms.GroupBox
        Friend WithEvents LblHasta As System.Windows.Forms.Label
        Friend WithEvents LblDesde As System.Windows.Forms.Label
        Friend WithEvents LblProducts As System.Windows.Forms.Label
        Friend WithEvents DtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents DtpFinalDate As System.Windows.Forms.DateTimePicker
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRptInvoiceSubProducts))
            Me.BttonOK = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.BttonCancel = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox3 = New System.Windows.Forms.GroupBox
            Me.GrpBoxProducts = New System.Windows.Forms.GroupBox
            Me.ChkAllProducts = New System.Windows.Forms.CheckBox
            Me.LblProducts = New System.Windows.Forms.Label
            Me.CmbSubProducts = New System.Windows.Forms.ComboBox
            Me.grbPeriod = New System.Windows.Forms.GroupBox
            Me.DtpFinalDate = New System.Windows.Forms.DateTimePicker
            Me.DtpInitialDate = New System.Windows.Forms.DateTimePicker
            Me.lblInitial = New System.Windows.Forms.Label
            Me.lblFinal = New System.Windows.Forms.Label
            Me.GrpBoxBranches = New System.Windows.Forms.GroupBox
            Me.ChkTodas = New System.Windows.Forms.CheckBox
            Me.LblHasta = New System.Windows.Forms.Label
            Me.LblDesde = New System.Windows.Forms.Label
            Me.CmbBranchFin = New System.Windows.Forms.ComboBox
            Me.CmbBranchIni = New System.Windows.Forms.ComboBox
            Me.GroupBox3.SuspendLayout()
            Me.GrpBoxProducts.SuspendLayout()
            Me.grbPeriod.SuspendLayout()
            Me.GrpBoxBranches.SuspendLayout()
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
            'BttonOK
            '
            Me.BttonOK.Location = New System.Drawing.Point(361, 274)
            Me.BttonOK.Name = "BttonOK"
            Me.BttonOK.Size = New System.Drawing.Size(75, 23)
            Me.BttonOK.TabIndex = 6
            Me.BttonOK.Text = "Aceptar"
            '            'BttonCancel
            '
            Me.BttonCancel.Location = New System.Drawing.Point(261, 248)
            Me.BttonCancel.Name = "BttonCancel"
            Me.BttonCancel.TabIndex = 7
            Me.BttonCancel.Text = "Cancelar"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.GrpBoxProducts)
            Me.GroupBox3.Controls.Add(Me.grbPeriod)
            Me.GroupBox3.Controls.Add(Me.GrpBoxBranches)
            Me.GroupBox3.Location = New System.Drawing.Point(1, 52)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(450, 210)
            Me.GroupBox3.TabIndex = 13
            Me.GroupBox3.TabStop = False
            '
            'GrpBoxProducts
            '
            Me.GrpBoxProducts.Controls.Add(Me.ChkAllProducts)
            Me.GrpBoxProducts.Controls.Add(Me.LblProducts)
            Me.GrpBoxProducts.Controls.Add(Me.CmbSubProducts)
            Me.GrpBoxProducts.Location = New System.Drawing.Point(5, 149)
            Me.GrpBoxProducts.Name = "GrpBoxProducts"
            Me.GrpBoxProducts.Size = New System.Drawing.Size(440, 56)
            Me.GrpBoxProducts.TabIndex = 13
            Me.GrpBoxProducts.TabStop = False
            Me.GrpBoxProducts.Text = "Producto"
            '
            'ChkAllProducts
            '
            Me.ChkAllProducts.Location = New System.Drawing.Point(374, 24)
            Me.ChkAllProducts.Name = "ChkAllProducts"
            Me.ChkAllProducts.Size = New System.Drawing.Size(56, 16)
            Me.ChkAllProducts.TabIndex = 14
            Me.ChkAllProducts.Text = "Todos"
            '
            'LblProducts
            '
            Me.LblProducts.Location = New System.Drawing.Point(18, 25)
            Me.LblProducts.Name = "LblProducts"
            Me.LblProducts.Size = New System.Drawing.Size(56, 16)
            Me.LblProducts.TabIndex = 13
            Me.LblProducts.Text = "Producto:"
            '
            'CmbSubProducts
            '
            Me.CmbSubProducts.Location = New System.Drawing.Point(80, 22)
            Me.CmbSubProducts.Name = "CmbSubProducts"
            Me.CmbSubProducts.Size = New System.Drawing.Size(288, 21)
            Me.CmbSubProducts.TabIndex = 12
            '
            'grbPeriod
            '
            Me.grbPeriod.Controls.Add(Me.DtpFinalDate)
            Me.grbPeriod.Controls.Add(Me.DtpInitialDate)
            Me.grbPeriod.Controls.Add(Me.lblInitial)
            Me.grbPeriod.Controls.Add(Me.lblFinal)
            Me.grbPeriod.Location = New System.Drawing.Point(5, 88)
            Me.grbPeriod.Name = "grbPeriod"
            Me.grbPeriod.Size = New System.Drawing.Size(440, 59)
            Me.grbPeriod.TabIndex = 10
            Me.grbPeriod.TabStop = False
            Me.grbPeriod.Text = "Rango de Fechas"
            '
            'DtpFinalDate
            '
            Me.DtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.DtpFinalDate.Location = New System.Drawing.Point(278, 24)
            Me.DtpFinalDate.Name = "DtpFinalDate"
            Me.DtpFinalDate.Size = New System.Drawing.Size(152, 20)
            Me.DtpFinalDate.TabIndex = 6
            '
            'DtpInitialDate
            '
            Me.DtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.DtpInitialDate.Location = New System.Drawing.Point(62, 24)
            Me.DtpInitialDate.Name = "DtpInitialDate"
            Me.DtpInitialDate.Size = New System.Drawing.Size(154, 20)
            Me.DtpInitialDate.TabIndex = 5
            Me.DtpInitialDate.Value = New Date(2005, 1, 11, 17, 43, 0, 0)
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(18, 30)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(40, 11)
            Me.lblInitial.TabIndex = 4
            Me.lblInitial.Text = "Desde"
            '
            'lblFinal
            '
            Me.lblFinal.Location = New System.Drawing.Point(234, 30)
            Me.lblFinal.Name = "lblFinal"
            Me.lblFinal.Size = New System.Drawing.Size(40, 16)
            Me.lblFinal.TabIndex = 3
            Me.lblFinal.Text = "Hasta"
            '
            'GrpBoxBranches
            '
            Me.GrpBoxBranches.Controls.Add(Me.ChkTodas)
            Me.GrpBoxBranches.Controls.Add(Me.LblHasta)
            Me.GrpBoxBranches.Controls.Add(Me.LblDesde)
            Me.GrpBoxBranches.Controls.Add(Me.CmbBranchFin)
            Me.GrpBoxBranches.Controls.Add(Me.CmbBranchIni)
            Me.GrpBoxBranches.Location = New System.Drawing.Point(5, 7)
            Me.GrpBoxBranches.Name = "GrpBoxBranches"
            Me.GrpBoxBranches.Size = New System.Drawing.Size(440, 80)
            Me.GrpBoxBranches.TabIndex = 9
            Me.GrpBoxBranches.TabStop = False
            Me.GrpBoxBranches.Text = "Sucursales"
            '
            'ChkTodas
            '
            Me.ChkTodas.Location = New System.Drawing.Point(374, 56)
            Me.ChkTodas.Name = "ChkTodas"
            Me.ChkTodas.Size = New System.Drawing.Size(56, 16)
            Me.ChkTodas.TabIndex = 4
            Me.ChkTodas.Text = "Todas"
            '
            'LblHasta
            '
            Me.LblHasta.Location = New System.Drawing.Point(232, 32)
            Me.LblHasta.Name = "LblHasta"
            Me.LblHasta.Size = New System.Drawing.Size(40, 16)
            Me.LblHasta.TabIndex = 3
            Me.LblHasta.Text = "Hasta"
            '
            'LblDesde
            '
            Me.LblDesde.Location = New System.Drawing.Point(16, 32)
            Me.LblDesde.Name = "LblDesde"
            Me.LblDesde.Size = New System.Drawing.Size(40, 16)
            Me.LblDesde.TabIndex = 2
            Me.LblDesde.Text = "Desde "
            '
            'CmbBranchFin
            '
            Me.CmbBranchFin.Location = New System.Drawing.Point(278, 29)
            Me.CmbBranchFin.Name = "CmbBranchFin"
            Me.CmbBranchFin.Size = New System.Drawing.Size(152, 21)
            Me.CmbBranchFin.TabIndex = 1
            '
            'CmbBranchIni
            '
            Me.CmbBranchIni.Location = New System.Drawing.Point(62, 29)
            Me.CmbBranchIni.Name = "CmbBranchIni"
            Me.CmbBranchIni.Size = New System.Drawing.Size(152, 21)
            Me.CmbBranchIni.TabIndex = 0
            '
            'FrmRptInvoiceSubProducts
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(453, 303)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.BttonOK)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "FrmRptInvoiceSubProducts"
            Me.Text = "Ventas de Planes Propios Detallado"
            Me.Controls.SetChildIndex(Me.BttonOK, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.GroupBox3.ResumeLayout(False)
            Me.GrpBoxProducts.ResumeLayout(False)
            Me.grbPeriod.ResumeLayout(False)
            Me.GrpBoxBranches.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private frmPrim As frmMain

#Region "Variable"
        Private mintFromAgyBranchID As Integer
        Private mintEvenAgyBranchID As Integer
        Private mintProductID As Integer
        Private mintTodos As Integer
        Private objParameters As Collection
#End Region

        Private Sub mListTravelAgencyBranchesIni()
            Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBranches As DataSet
            Dim intIndex As Integer

            Try
                objTravelAgencyBranches.UdlFileName = gstrBackOfficeUDLName
                objTravelAgencyBranches.AgencyID = gintTravelAgencyID
                objTravelAgencyBranches.Name = "%"

                dsTravelAgencyBranches = objTravelAgencyBranches.List

                Me.CmbBranchIni.DataSource = Nothing
                Me.CmbBranchIni.Items.Clear()

                Me.CmbBranchIni.DataSource = dsTravelAgencyBranches.Tables(0)
                Me.CmbBranchIni.DisplayMember = "Name"
                Me.CmbBranchIni.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objTravelAgencyBranches = Nothing
                dsTravelAgencyBranches = Nothing
            End Try
        End Sub

        Private Sub mListTravelAgencyBranchesFin()
            Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBranches As DataSet
            Dim intIndex As Integer

            Try
                objTravelAgencyBranches.UdlFileName = gstrBackOfficeUDLName
                objTravelAgencyBranches.AgencyID = gintTravelAgencyID
                objTravelAgencyBranches.Name = "%"

                dsTravelAgencyBranches = objTravelAgencyBranches.List

                Me.CmbBranchFin.DataSource = Nothing
                Me.CmbBranchFin.Items.Clear()

                Me.CmbBranchFin.DataSource = dsTravelAgencyBranches.Tables(0)
                Me.CmbBranchFin.DisplayMember = "Name"
                Me.CmbBranchFin.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objTravelAgencyBranches = Nothing
                dsTravelAgencyBranches = Nothing
            End Try
        End Sub

        Private Sub LoadProducts()
            Dim mdsProduct As DataSet
            Dim dr As DataRow
            Dim oProducts As New Products.clsProducts
            Const ProductTypeId As Integer = 3
            Const PRODUCTS As Integer = 0

            oProducts.UdlFileName = gstrBackOfficeUDLName
            oProducts.TravelAgencyBranchID = gintTravelAgencyBranchID
            Try
                mdsProduct = oProducts.List(True)

                Dim dv As New DataView(mdsProduct.Tables(PRODUCTS), "productTypeId=" & ProductTypeId, "", DataViewRowState.CurrentRows)
                CmbSubProducts.DataSource = dv
                CmbSubProducts.DisplayMember = "Description"
                CmbSubProducts.ValueMember = "ID"


            Catch ex As Exception

                MessageBox.Show("Imposible cargar Productos" & vbNewLine & ex.Message, "Listado Productos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try


        End Sub

        Private Sub FrmRptInvoiceSubProducts_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Call mListTravelAgencyBranchesIni()
            Call mListTravelAgencyBranchesFin()
            Call LoadProducts()

            mintFromAgyBranchID = 0
            mintEvenAgyBranchID = 0
            mintProductID = 0
            Me.ChkTodas.Checked = True
            Me.ChkAllProducts.Checked = True
            Me.CmbSubProducts.Enabled = False
            Me.LblProducts.Enabled = False
            Me.CmbBranchIni.Enabled = False
            Me.LblDesde.Enabled = False
            Me.CmbBranchFin.Enabled = False
            Me.LblHasta.Enabled = False


        End Sub
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex

                Case 10 'Salir
                    frmPrim = Me.MdiParent

                    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True
                    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True
                    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True
                    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True
                    ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True
                    ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True
                    ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True
                    ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True
                    ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True

                    Me.Close()
            End Select
        End Sub

        Private Sub FrmRptInvoiceSubProducts_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            'frmPrim = Me.ParentForm

            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False
        End Sub

        Private Function mValidate() As Boolean

            mValidate = True

        End Function

        Private Sub BttonOK_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BttonOK.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView

            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo


            If mValidate() = True Then

                If Me.ChkTodas.Checked = True Then
                    mintFromAgyBranchID = 0
                    mintEvenAgyBranchID = 0
                Else
                    mintFromAgyBranchID = Me.CmbBranchIni.SelectedValue
                    mintEvenAgyBranchID = Me.CmbBranchFin.SelectedValue

                End If

                If Me.ChkAllProducts.Checked = True Then
                    mintProductID = 0
                Else
                    mintProductID = Me.CmbSubProducts.SelectedValue
                End If

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\RptInvoiceSubProducts.rpt")
                Dim fecha As Date
                fecha = DateAdd(DateInterval.Day, 1, Me.DtpFinalDate.Value)

                rptReport.SetParameterValue("@intFromTravelAgyBranchID", mintFromAgyBranchID)
                rptReport.SetParameterValue("@intEvenTravelAgyBranchID", mintEvenAgyBranchID)
                rptReport.SetParameterValue("@strFromDate", Me.DtpInitialDate.Value.ToShortDateString)
                rptReport.SetParameterValue("@strEvenDate", fecha.ToShortDateString)
                rptReport.SetParameterValue("@intProductID", mintProductID)
                rptReport.SetParameterValue("@strNombreAgencia", gstrTravelAgencyBranchName)

                For Each MyTable In rptReport.Database.Tables

                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    'myLogin.ConnectionInfo.DatabaseName = gstrDBName 'Si se quiere colocar el nombre de la base de datos
                    'myLogin.ConnectionInfo.ServerName = gstrDBServerName  'Si se quiere colocar el nombre del servidor 
                    MyTable.ApplyLogOnInfo(myLogin)

                Next

                objfrmReportView = New frmReportView
                objfrmReportView.MdiParent = Me.MdiParent
                objfrmReportView.Source = rptReport
                'objfrmReportView.crvReportView.RefreshReport()
                objfrmReportView.Show()
                'objfrmReportView.crvReportView.RefreshReport()

            End If
        End Sub

        Private Sub BttonCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BttonCancel.Click
            Me.Close()
        End Sub

        Private Sub ChkTodas_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkTodas.Click
            If ChkTodas.Checked = True Then
                Me.CmbBranchIni.Enabled = False
                Me.LblDesde.Enabled = False
                Me.CmbBranchFin.Enabled = False
                Me.LblHasta.Enabled = False
            Else
                Me.CmbBranchIni.Enabled = True
                Me.LblDesde.Enabled = True
                Me.CmbBranchFin.Enabled = True
                Me.LblHasta.Enabled = True
            End If

        End Sub

        Private Sub ChkAllProducts_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkAllProducts.Click
            If Me.ChkAllProducts.Checked = True Then
                Me.LblProducts.Enabled = False
                Me.CmbSubProducts.Enabled = False

            Else
                Me.LblProducts.Enabled = True
                Me.CmbSubProducts.Enabled = True
            End If
        End Sub
    End Class

End Namespace


