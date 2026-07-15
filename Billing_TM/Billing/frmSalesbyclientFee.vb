Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Billing_IO
    Public Class frmSalesbyclientFee
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
        Dim IdCustomer As Integer
        Dim IdSupplier As Integer
        Dim FecIni As Date
        Dim FecFin As Date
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
        Friend WithEvents lblNameCustomer As System.Windows.Forms.Label
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents rdbtnAllCustomer As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnOneCustomer As System.Windows.Forms.RadioButton
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents grpBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents btnCancelar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents btnFindCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents rdbtnOnersupplier As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnAllSupplier As System.Windows.Forms.RadioButton
        Friend WithEvents lblSupplier As System.Windows.Forms.Label
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        Friend WithEvents btnFindSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNameSupplier As System.Windows.Forms.Label
        Friend WithEvents dtpFecFin As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFecIni As System.Windows.Forms.DateTimePicker
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesbyclientFee))
            Me.grpBox1 = New System.Windows.Forms.GroupBox
            Me.Label2 = New System.Windows.Forms.Label
            Me.dtpFecIni = New System.Windows.Forms.DateTimePicker
            Me.Label1 = New System.Windows.Forms.Label
            Me.dtpFecFin = New System.Windows.Forms.DateTimePicker
            Me.lblNameCustomer = New System.Windows.Forms.Label
            Me.btnFindCustomer = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtCustomer = New System.Windows.Forms.TextBox
            Me.lblCustomer = New System.Windows.Forms.Label
            Me.rdbtnAllCustomer = New System.Windows.Forms.RadioButton
            Me.rdbtnOneCustomer = New System.Windows.Forms.RadioButton
            Me.grpBox2 = New System.Windows.Forms.GroupBox
            Me.GroupBox1 = New System.Windows.Forms.GroupBox
            Me.rdbtnOnersupplier = New System.Windows.Forms.RadioButton
            Me.rdbtnAllSupplier = New System.Windows.Forms.RadioButton
            Me.lblSupplier = New System.Windows.Forms.Label
            Me.txtSupplier = New System.Windows.Forms.TextBox
            Me.btnFindSupplier = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.lblNameSupplier = New System.Windows.Forms.Label
            Me.btnCancelar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.grpBox1.SuspendLayout()
            Me.grpBox2.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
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
            Me.grpBox1.Location = New System.Drawing.Point(3, 53)
            Me.grpBox1.Name = "grpBox1"
            Me.grpBox1.Size = New System.Drawing.Size(448, 56)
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
            'lblNameCustomer
            '
            Me.lblNameCustomer.Location = New System.Drawing.Point(216, 48)
            Me.lblNameCustomer.Name = "lblNameCustomer"
            Me.lblNameCustomer.Size = New System.Drawing.Size(224, 23)
            Me.lblNameCustomer.TabIndex = 15
            Me.lblNameCustomer.Visible = False
            '
            'btnFindCustomer
            '
            Me.btnFindCustomer.Location = New System.Drawing.Point(176, 48)
            Me.btnFindCustomer.Name = "btnFindCustomer"
            Me.btnFindCustomer.Size = New System.Drawing.Size(22, 20)
            Me.btnFindCustomer.TabIndex = 7
            Me.btnFindCustomer.Text = "..."
            Me.ToolTip1.SetToolTip(Me.btnFindCustomer, "Buscar Clientes")
            Me.btnFindCustomer.Visible = False
            '
            'txtCustomer
            '
            Me.txtCustomer.Location = New System.Drawing.Point(64, 48)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(112, 20)
            Me.txtCustomer.TabIndex = 6
            Me.txtCustomer.Visible = False
            '
            'lblCustomer
            '
            Me.lblCustomer.Location = New System.Drawing.Point(16, 48)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(48, 16)
            Me.lblCustomer.TabIndex = 12
            Me.lblCustomer.Text = "Cliente :"
            Me.lblCustomer.Visible = False
            '
            'rdbtnAllCustomer
            '
            Me.rdbtnAllCustomer.Checked = True
            Me.rdbtnAllCustomer.Location = New System.Drawing.Point(16, 24)
            Me.rdbtnAllCustomer.Name = "rdbtnAllCustomer"
            Me.rdbtnAllCustomer.Size = New System.Drawing.Size(120, 16)
            Me.rdbtnAllCustomer.TabIndex = 4
            Me.rdbtnAllCustomer.TabStop = True
            Me.rdbtnAllCustomer.Text = "Todos los Clientes"
            '
            'rdbtnOneCustomer
            '
            Me.rdbtnOneCustomer.Location = New System.Drawing.Point(176, 24)
            Me.rdbtnOneCustomer.Name = "rdbtnOneCustomer"
            Me.rdbtnOneCustomer.Size = New System.Drawing.Size(80, 16)
            Me.rdbtnOneCustomer.TabIndex = 5
            Me.rdbtnOneCustomer.Text = "Un cliente"
            '
            'grpBox2
            '
            Me.grpBox2.Controls.Add(Me.rdbtnOneCustomer)
            Me.grpBox2.Controls.Add(Me.rdbtnAllCustomer)
            Me.grpBox2.Controls.Add(Me.lblCustomer)
            Me.grpBox2.Controls.Add(Me.txtCustomer)
            Me.grpBox2.Controls.Add(Me.btnFindCustomer)
            Me.grpBox2.Controls.Add(Me.lblNameCustomer)
            Me.grpBox2.Location = New System.Drawing.Point(3, 109)
            Me.grpBox2.Name = "grpBox2"
            Me.grpBox2.Size = New System.Drawing.Size(448, 88)
            Me.grpBox2.TabIndex = 3
            Me.grpBox2.TabStop = False
            Me.grpBox2.Text = "Selección Cliente"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.rdbtnOnersupplier)
            Me.GroupBox1.Controls.Add(Me.rdbtnAllSupplier)
            Me.GroupBox1.Controls.Add(Me.lblSupplier)
            Me.GroupBox1.Controls.Add(Me.txtSupplier)
            Me.GroupBox1.Controls.Add(Me.btnFindSupplier)
            Me.GroupBox1.Controls.Add(Me.lblNameSupplier)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 197)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(448, 88)
            Me.GroupBox1.TabIndex = 8
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Selección Proveedor"
            '
            'rdbtnOnersupplier
            '
            Me.rdbtnOnersupplier.Location = New System.Drawing.Point(184, 24)
            Me.rdbtnOnersupplier.Name = "rdbtnOnersupplier"
            Me.rdbtnOnersupplier.Size = New System.Drawing.Size(104, 16)
            Me.rdbtnOnersupplier.TabIndex = 10
            Me.rdbtnOnersupplier.Text = "Un Proveedor"
            '
            'rdbtnAllSupplier
            '
            Me.rdbtnAllSupplier.Checked = True
            Me.rdbtnAllSupplier.Location = New System.Drawing.Point(16, 24)
            Me.rdbtnAllSupplier.Name = "rdbtnAllSupplier"
            Me.rdbtnAllSupplier.Size = New System.Drawing.Size(144, 16)
            Me.rdbtnAllSupplier.TabIndex = 9
            Me.rdbtnAllSupplier.TabStop = True
            Me.rdbtnAllSupplier.Text = "Todos los Proveedores"
            '
            'lblSupplier
            '
            Me.lblSupplier.Location = New System.Drawing.Point(16, 56)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(64, 16)
            Me.lblSupplier.TabIndex = 12
            Me.lblSupplier.Text = "Proveedor :"
            Me.lblSupplier.Visible = False
            '
            'txtSupplier
            '
            Me.txtSupplier.Location = New System.Drawing.Point(80, 56)
            Me.txtSupplier.Name = "txtSupplier"
            Me.txtSupplier.Size = New System.Drawing.Size(96, 20)
            Me.txtSupplier.TabIndex = 11
            Me.txtSupplier.Visible = False
            '
            'btnFindSupplier
            '
            Me.btnFindSupplier.Location = New System.Drawing.Point(176, 56)
            Me.btnFindSupplier.Name = "btnFindSupplier"
            Me.btnFindSupplier.Size = New System.Drawing.Size(22, 20)
            Me.btnFindSupplier.TabIndex = 12
            Me.btnFindSupplier.Text = "..."
            Me.ToolTip1.SetToolTip(Me.btnFindSupplier, "Buscar Proveedores")
            Me.btnFindSupplier.Visible = False
            '
            'lblNameSupplier
            '
            Me.lblNameSupplier.Location = New System.Drawing.Point(216, 56)
            Me.lblNameSupplier.Name = "lblNameSupplier"
            Me.lblNameSupplier.Size = New System.Drawing.Size(200, 23)
            Me.lblNameSupplier.TabIndex = 15
            Me.lblNameSupplier.Visible = False
            '
            'btnCancelar
            '
            Me.btnCancelar.Location = New System.Drawing.Point(362, 301)
            Me.btnCancelar.Name = "btnCancelar"
            Me.btnCancelar.Size = New System.Drawing.Size(76, 23)
            Me.btnCancelar.TabIndex = 13
            Me.btnCancelar.Text = "Cancelar"
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(280, 301)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(76, 23)
            Me.btnAceptar.TabIndex = 14
            Me.btnAceptar.Text = "Aceptar"
            '
            'frmSalesbyclientFee
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(454, 328)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.btnCancelar)
            Me.Controls.Add(Me.grpBox2)
            Me.Controls.Add(Me.grpBox1)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmSalesbyclientFee"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Informe de cobros por transacción"
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.grpBox1, 0)
            Me.Controls.SetChildIndex(Me.grpBox2, 0)
            Me.Controls.SetChildIndex(Me.btnCancelar, 0)
            Me.Controls.SetChildIndex(Me.btnAceptar, 0)
            Me.grpBox1.ResumeLayout(False)
            Me.grpBox2.ResumeLayout(False)
            Me.grpBox2.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub rdbtnAllCustomer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnAllCustomer.CheckedChanged
            lblCustomer.Visible = False
            txtCustomer.Visible = False
            btnFindCustomer.Visible = False
            lblNameCustomer.Visible = False

        End Sub

        Private Sub rdbtnOneCustomer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnOneCustomer.CheckedChanged
            lblCustomer.Visible = True
            txtCustomer.Visible = True
            btnFindCustomer.Visible = True
            lblNameCustomer.Visible = True
        End Sub

        Private Sub rdbtnAllSupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnAllSupplier.CheckedChanged
            lblSupplier.Visible = False
            txtSupplier.Visible = False
            btnFindSupplier.Visible = False
            lblNameSupplier.Visible = False
        End Sub

        Private Sub rdbtnOnersupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnOnersupplier.CheckedChanged
            lblSupplier.Visible = True
            txtSupplier.Visible = True
            btnFindSupplier.Visible = True
            lblNameSupplier.Visible = True
        End Sub

        Private Sub btnFindCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindCustomer.Click
            Dim objCustomer As New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 1
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                lblCustomer.Tag = objCustomer.ID
                txtCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                lblNameCustomer.Text = IIf(objCustomer.TipoDocumento <> 4, Trim(objCustomer.ThirdParty.FirstName) + " " + Trim(objCustomer.ThirdParty.LastName), Trim(objCustomer.ThirdParty.FirstName))
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub btnFindSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindSupplier.Click

            Dim objfrmSearchCustomer As New frmCustomerSearch
            objfrmSearchCustomer.SearchName = "Proveedores"
            objfrmSearchCustomer.ThirdPartyTypeID = 2
            objfrmSearchCustomer.LastName = False
            objfrmSearchCustomer.ShowDialog()

            If objfrmSearchCustomer.OK = True Then
                lblSupplier.Tag = objfrmSearchCustomer.SupplierID
                txtSupplier.Text = objfrmSearchCustomer.Supplier.AmadeusIataCode
                lblNameSupplier.Text = objfrmSearchCustomer.ThirdPartyName
                'mintThirdPartyID = objfrmSearchCustomer.Supplier.ThirdPartyID
                objfrmSearchCustomer = Nothing
            End If
        End Sub

        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
            If rdbtnAllCustomer.Checked = True Then
                IdCustomer = 0
            Else
                IdCustomer = lblCustomer.Tag
            End If
            If rdbtnAllSupplier.Checked = True Then
                IdSupplier = 0
            Else
                IdSupplier = lblSupplier.Tag
            End If
            FecIni = dtpFecIni.Value
            FecFin = dtpFecFin.Value

            PrintSalesBycliente(IdCustomer, IdSupplier, FecIni, FecFin)
        End Sub

        Private Function PrintSalesBycliente(ByVal IdCustomer As Integer, ByVal IdSupplier As Integer, ByVal FecIni As Date, ByVal FecFin As Date)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            'application.LocalUserAppDataPath
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Billing\rptSalesbyClienteFee.rpt")
                rptReport.SetParameterValue("IdCustomer", IdCustomer)
                rptReport.SetParameterValue("IdSupplier", IdSupplier)
                rptReport.SetParameterValue("FecIni", FecIni)
                rptReport.SetParameterValue("FecFin", FecFin)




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
            'objfrmReportView = Nothing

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

