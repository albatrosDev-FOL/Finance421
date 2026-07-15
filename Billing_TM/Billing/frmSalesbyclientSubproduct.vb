Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Billing_IO
    Public Class frmSalesbyclientSubProduct
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
        Dim IdCustomer As String
        Dim IdSupplier As Integer
        Dim FecIni As Date
        Dim FecFin As Date

        Public dsProducts As DataSet
        Const SUBPRODUCTTYPES As Integer = 1
        Private mdsProductype As DataTable
        Private mbOkResponse As Boolean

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
        Friend WithEvents grpBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents rdbtnAllCustomer As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnOneCustomer As System.Windows.Forms.RadioButton
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents grpBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents btnCancelar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents dtpFecFin As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFecIni As System.Windows.Forms.DateTimePicker
        Friend WithEvents ComboSub As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesbyclientSubProduct))
            Me.grpBox1 = New System.Windows.Forms.GroupBox
            Me.Label2 = New System.Windows.Forms.Label
            Me.dtpFecIni = New System.Windows.Forms.DateTimePicker
            Me.Label1 = New System.Windows.Forms.Label
            Me.dtpFecFin = New System.Windows.Forms.DateTimePicker
            Me.lblCustomer = New System.Windows.Forms.Label
            Me.rdbtnAllCustomer = New System.Windows.Forms.RadioButton
            Me.rdbtnOneCustomer = New System.Windows.Forms.RadioButton
            Me.grpBox2 = New System.Windows.Forms.GroupBox
            Me.ComboSub = New System.Windows.Forms.ComboBox
            Me.btnCancelar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.grpBox1.SuspendLayout()
            Me.grpBox2.SuspendLayout()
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
            'grpBox1
            '
            Me.grpBox1.Controls.Add(Me.Label2)
            Me.grpBox1.Controls.Add(Me.dtpFecIni)
            Me.grpBox1.Controls.Add(Me.Label1)
            Me.grpBox1.Controls.Add(Me.dtpFecFin)
            Me.grpBox1.Location = New System.Drawing.Point(0, 53)
            Me.grpBox1.Name = "grpBox1"
            Me.grpBox1.Size = New System.Drawing.Size(368, 56)
            Me.grpBox1.TabIndex = 0
            Me.grpBox1.TabStop = False
            Me.grpBox1.Text = "Incluir Ventas "
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(16, 24)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(48, 24)
            Me.Label2.TabIndex = 16
            Me.Label2.Text = "Desde :"
            '
            'dtpFecIni
            '
            Me.dtpFecIni.CustomFormat = "dd/MM/yyyy"
            Me.dtpFecIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFecIni.Location = New System.Drawing.Point(64, 24)
            Me.dtpFecIni.Name = "dtpFecIni"
            Me.dtpFecIni.Size = New System.Drawing.Size(96, 20)
            Me.dtpFecIni.TabIndex = 1
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(176, 24)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 24)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Hasta :"
            '
            'dtpFecFin
            '
            Me.dtpFecFin.CustomFormat = "dd/MM/yyyy"
            Me.dtpFecFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFecFin.Location = New System.Drawing.Point(224, 24)
            Me.dtpFecFin.Name = "dtpFecFin"
            Me.dtpFecFin.Size = New System.Drawing.Size(96, 20)
            Me.dtpFecFin.TabIndex = 2
            '
            'lblCustomer
            '
            Me.lblCustomer.Location = New System.Drawing.Point(16, 56)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(72, 16)
            Me.lblCustomer.TabIndex = 12
            Me.lblCustomer.Text = "Subproducto :"
            Me.lblCustomer.Visible = False
            '
            'rdbtnAllCustomer
            '
            Me.rdbtnAllCustomer.Checked = True
            Me.rdbtnAllCustomer.Location = New System.Drawing.Point(16, 24)
            Me.rdbtnAllCustomer.Name = "rdbtnAllCustomer"
            Me.rdbtnAllCustomer.Size = New System.Drawing.Size(144, 16)
            Me.rdbtnAllCustomer.TabIndex = 4
            Me.rdbtnAllCustomer.TabStop = True
            Me.rdbtnAllCustomer.Text = "Todos los Subproductos"
            '
            'rdbtnOneCustomer
            '
            Me.rdbtnOneCustomer.Location = New System.Drawing.Point(176, 24)
            Me.rdbtnOneCustomer.Name = "rdbtnOneCustomer"
            Me.rdbtnOneCustomer.Size = New System.Drawing.Size(112, 16)
            Me.rdbtnOneCustomer.TabIndex = 5
            Me.rdbtnOneCustomer.Text = "Un Subproducto"
            '
            'grpBox2
            '
            Me.grpBox2.Controls.Add(Me.ComboSub)
            Me.grpBox2.Controls.Add(Me.rdbtnOneCustomer)
            Me.grpBox2.Controls.Add(Me.rdbtnAllCustomer)
            Me.grpBox2.Controls.Add(Me.lblCustomer)
            Me.grpBox2.Location = New System.Drawing.Point(0, 110)
            Me.grpBox2.Name = "grpBox2"
            Me.grpBox2.Size = New System.Drawing.Size(368, 88)
            Me.grpBox2.TabIndex = 3
            Me.grpBox2.TabStop = False
            Me.grpBox2.Text = "Selección Subproducto"
            '
            'ComboSub
            '
            Me.ComboSub.Location = New System.Drawing.Point(88, 53)
            Me.ComboSub.Name = "ComboSub"
            Me.ComboSub.Size = New System.Drawing.Size(269, 21)
            Me.ComboSub.TabIndex = 13
            '
            'btnCancelar
            '
            Me.btnCancelar.Location = New System.Drawing.Point(293, 214)
            Me.btnCancelar.Name = "btnCancelar"
            Me.btnCancelar.Size = New System.Drawing.Size(64, 23)
            Me.btnCancelar.TabIndex = 13
            Me.btnCancelar.Text = "Cancelar"
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(223, 214)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(64, 23)
            Me.btnAceptar.TabIndex = 14
            Me.btnAceptar.Text = "Aceptar"
            '
            'frmSalesbyclientSubProduct
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(370, 242)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.btnCancelar)
            Me.Controls.Add(Me.grpBox2)
            Me.Controls.Add(Me.grpBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmSalesbyclientSubProduct"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Consolidado ventas por subproducto"
            Me.Controls.SetChildIndex(Me.grpBox1, 0)
            Me.Controls.SetChildIndex(Me.grpBox2, 0)
            Me.Controls.SetChildIndex(Me.btnCancelar, 0)
            Me.Controls.SetChildIndex(Me.btnAceptar, 0)
            Me.grpBox1.ResumeLayout(False)
            Me.grpBox2.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Public Property DtProductType() As DataTable
            Get
                Return mdsProductype
            End Get
            Set(ByVal Value As DataTable)
                mdsProductype = Value
            End Set
        End Property
        Private Function LoadProducts(ByVal TABID As Integer)
            Dim oProducts As New Products.clsProducts
            oProducts.UdlFileName = gstrBackOfficeUDLName
            oProducts.TravelAgencyBranchID = gintTravelAgencyBranchID
            Try
                dsProducts = oProducts.List(True)
            Catch ex As Exception
                MessageBox.Show("Imposible cargar Productos" & vbNewLine & ex.Message, "Listado Productos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Function

        Private Sub frmProductType_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call LoadProducts(gintTravelAgencyBranchID)
            mdsProductype = dsProducts.Tables(SUBPRODUCTTYPES)
            ComboSub.DataSource = mdsProductype
            ComboSub.DisplayMember = "Description"
            ComboSub.ValueMember = "Description"
        End Sub

        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
            If rdbtnAllCustomer.Checked = True Then
                IdCustomer = 0
            Else
                IdCustomer = ComboSub.SelectedValue
            End If
            FecIni = dtpFecIni.Value
            FecFin = dtpFecFin.Value

            PrintSalesBycliente(IdCustomer, FecIni, FecFin)
        End Sub

        Private Function PrintSalesBycliente(ByVal IdCustomer As String, ByVal FecIni As Date, ByVal FecFin As Date)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            'application.LocalUserAppDataPath
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Billing\rptSalesbyClienteSubProduct.rpt")
                rptReport.SetParameterValue("@Producto", IdCustomer)
                rptReport.SetParameterValue("@FechaIni", FecIni)
                rptReport.SetParameterValue("@FechaFin", FecFin)

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    'myLogin.ConnectionInfo.DatabaseName = gstrDBName 'Si se quiere colocar el nombre de la base de datos
                    'myLogin.ConnectionInfo.ServerName = gstrDBServerName  'Si se quiere colocar el nombre del servidor 

                    MyTable.ApplyLogOnInfo(myLogin)
                Next


            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = rptReport
            ''objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
            ''objfrmReportView.crvReportView.RefreshReport()

        End Function

        Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelar.Click
            Me.Hide()
        End Sub


        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    Me.Close()

            End Select

        End Sub
    End Class

End Namespace
