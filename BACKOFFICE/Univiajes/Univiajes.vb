Imports System.IO

Namespace Backoffice
    Public Class Univiajes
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
        Friend WithEvents lblNombre As System.Windows.Forms.Label
        Friend WithEvents txtNombre As System.Windows.Forms.TextBox
        Friend WithEvents chkReporte As System.Windows.Forms.CheckBox
        Friend WithEvents chkArchivo As System.Windows.Forms.CheckBox
        Friend WithEvents btnCliente As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblCliente As System.Windows.Forms.Label
        Friend WithEvents txtCliente As System.Windows.Forms.TextBox
        Friend WithEvents btnEnviar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblHasta As System.Windows.Forms.Label
        Friend WithEvents lblDesde As System.Windows.Forms.Label
        Friend WithEvents dtpHasta As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpDesde As System.Windows.Forms.DateTimePicker
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Univiajes))
            Me.lblNombre = New IntegraMenuUserC.uscLabel()
            Me.txtNombre = New System.Windows.Forms.TextBox()
            Me.chkReporte = New System.Windows.Forms.CheckBox()
            Me.chkArchivo = New System.Windows.Forms.CheckBox()
            Me.btnCliente = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblCliente = New IntegraMenuUserC.uscLabel()
            Me.txtCliente = New System.Windows.Forms.TextBox()
            Me.btnEnviar = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.lblDesde = New IntegraMenuUserC.uscLabel()
            Me.dtpHasta = New System.Windows.Forms.DateTimePicker()
            Me.dtpDesde = New System.Windows.Forms.DateTimePicker()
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
            'lblNombre
            '
            Me.lblNombre.Location = New System.Drawing.Point(31, 204)
            Me.lblNombre.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblNombre.Name = "lblNombre"
            Me.lblNombre.Size = New System.Drawing.Size(95, 22)
            Me.lblNombre.TabIndex = 27
            Me.lblNombre.Text = "Nombre"
            Me.lblNombre.Visible = False
            '
            'txtNombre
            '
            Me.txtNombre.Location = New System.Drawing.Point(133, 200)
            Me.txtNombre.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtNombre.Name = "txtNombre"
            Me.txtNombre.Size = New System.Drawing.Size(336, 23)
            Me.txtNombre.TabIndex = 26
            Me.txtNombre.Visible = False
            '
            'chkReporte
            '
            Me.chkReporte.Location = New System.Drawing.Point(192, 237)
            Me.chkReporte.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkReporte.Name = "chkReporte"
            Me.chkReporte.Size = New System.Drawing.Size(143, 39)
            Me.chkReporte.TabIndex = 25
            Me.chkReporte.Text = "Generar Reporte"
            '
            'chkArchivo
            '
            Me.chkArchivo.Location = New System.Drawing.Point(35, 237)
            Me.chkArchivo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkArchivo.Name = "chkArchivo"
            Me.chkArchivo.Size = New System.Drawing.Size(149, 39)
            Me.chkArchivo.TabIndex = 24
            Me.chkArchivo.Text = "Generar Archivo"
            '
            'btnCliente
            '
            Me.btnCliente.Location = New System.Drawing.Point(439, 167)
            Me.btnCliente.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnCliente.Name = "btnCliente"
            Me.btnCliente.Size = New System.Drawing.Size(32, 25)
            Me.btnCliente.TabIndex = 23
            Me.btnCliente.Text = "..."
            '
            'lblCliente
            '
            Me.lblCliente.Location = New System.Drawing.Point(31, 171)
            Me.lblCliente.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblCliente.Name = "lblCliente"
            Me.lblCliente.Size = New System.Drawing.Size(95, 21)
            Me.lblCliente.TabIndex = 22
            Me.lblCliente.Text = "Cliente"
            '
            'txtCliente
            '
            Me.txtCliente.Location = New System.Drawing.Point(133, 166)
            Me.txtCliente.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtCliente.Name = "txtCliente"
            Me.txtCliente.Size = New System.Drawing.Size(296, 23)
            Me.txtCliente.TabIndex = 21
            '
            'btnEnviar
            '
            Me.btnEnviar.Location = New System.Drawing.Point(365, 239)
            Me.btnEnviar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnEnviar.Name = "btnEnviar"
            Me.btnEnviar.Size = New System.Drawing.Size(105, 31)
            Me.btnEnviar.TabIndex = 19
            Me.btnEnviar.Text = "Enviar"
            '
            'lblHasta
            '
            Me.lblHasta.Location = New System.Drawing.Point(31, 140)
            Me.lblHasta.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(95, 18)
            Me.lblHasta.TabIndex = 18
            Me.lblHasta.Text = "Fecha Final"
            '
            'lblDesde
            '
            Me.lblDesde.Location = New System.Drawing.Point(31, 106)
            Me.lblDesde.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblDesde.Name = "lblDesde"
            Me.lblDesde.Size = New System.Drawing.Size(96, 22)
            Me.lblDesde.TabIndex = 17
            Me.lblDesde.Text = "Fecha Inicial"
            '
            'dtpHasta
            '
            Me.dtpHasta.Location = New System.Drawing.Point(133, 132)
            Me.dtpHasta.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dtpHasta.Name = "dtpHasta"
            Me.dtpHasta.Size = New System.Drawing.Size(336, 23)
            Me.dtpHasta.TabIndex = 16
            '
            'dtpDesde
            '
            Me.dtpDesde.Location = New System.Drawing.Point(133, 98)
            Me.dtpDesde.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dtpDesde.Name = "dtpDesde"
            Me.dtpDesde.Size = New System.Drawing.Size(336, 23)
            Me.dtpDesde.TabIndex = 15
            '
            'Univiajes
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.lblNombre)
            Me.Controls.Add(Me.txtNombre)
            Me.Controls.Add(Me.txtCliente)
            Me.Controls.Add(Me.chkReporte)
            Me.Controls.Add(Me.chkArchivo)
            Me.Controls.Add(Me.btnCliente)
            Me.Controls.Add(Me.lblCliente)
            Me.Controls.Add(Me.btnEnviar)
            Me.Controls.Add(Me.lblHasta)
            Me.Controls.Add(Me.lblDesde)
            Me.Controls.Add(Me.dtpHasta)
            Me.Controls.Add(Me.dtpDesde)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "Univiajes"
            Me.Size = New System.Drawing.Size(488, 282)
            Me.Controls.SetChildIndex(Me.dtpDesde, 0)
            Me.Controls.SetChildIndex(Me.dtpHasta, 0)
            Me.Controls.SetChildIndex(Me.lblDesde, 0)
            Me.Controls.SetChildIndex(Me.lblHasta, 0)
            Me.Controls.SetChildIndex(Me.btnEnviar, 0)
            Me.Controls.SetChildIndex(Me.lblCliente, 0)
            Me.Controls.SetChildIndex(Me.btnCliente, 0)
            Me.Controls.SetChildIndex(Me.chkArchivo, 0)
            Me.Controls.SetChildIndex(Me.chkReporte, 0)
            Me.Controls.SetChildIndex(Me.txtCliente, 0)
            Me.Controls.SetChildIndex(Me.txtNombre, 0)
            Me.Controls.SetChildIndex(Me.lblNombre, 0)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

#Region "Variables"
        Dim gstrDBName As String
        Dim gstrDBServerName As String
        Dim gstrDBUser As String
        Dim gstrDBPassword As String
        Dim odb As DB_Component_V2.DataBaseCompV2.IConnection
#End Region

        Private Sub Inicio()
            gstrDBName = odb.DBName
            gstrDBServerName = odb.ServerName
            gstrDBUser = odb.User
            gstrDBPassword = odb.Password
            odb = Nothing
        End Sub

        Private Sub btnEnviar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEnviar.Click
            Dim objUniviajes As New DatosUniviajes.ExportarTexto

            Dim inicio As Date
            Dim fin As Date
            Dim cliente As Integer

            inicio = New Date(Me.dtpDesde.Value.Year, Me.dtpDesde.Value.Month, Me.dtpDesde.Value.Day, 0, 1, 0)
            fin = New Date(Me.dtpHasta.Value.Year, Me.dtpHasta.Value.Month, Me.dtpHasta.Value.Day, 23, 59, 0)
            cliente = Me.txtCliente.Tag
            objUniviajes.Desde = inicio
            objUniviajes.Hasta = fin
            objUniviajes.Cliente = cliente

            If Me.chkArchivo.Checked = True Then
                objUniviajes.UdlFileName = gstrBackOfficeUDLName
                objUniviajes.GeneraArchivo()
            End If

            If Me.chkReporte.Checked = True Then

                Dim dsDatos As DataSet
                Dim objfrmReport As frmReportViewvb
                Dim objReport As New DatosUniviajes.ObtenerDatos

                Try
                    ''''
                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim oCrParam As New CrystalDecisions.Shared.ParameterField
                    Dim objfrmReportView As frmReportView

                    Try
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() + "\Reports" + "\UNIVIAJES\rptUniviajesExito.rpt")
                        Dim DTDATE As Date
                        DTDATE = New Date(Me.dtpDesde.Value.Year, Me.dtpDesde.Value.Month, Me.dtpDesde.Value.Day, 0, 1, 0)
                        rptReport.SetParameterValue("@FechaInit", DTDATE)
                        DTDATE = New Date(Me.dtpHasta.Value.Year, Me.dtpHasta.Value.Month, Me.dtpHasta.Value.Day, 23, 59, 0)
                        rptReport.SetParameterValue("@FechaFin", DTDATE)
                        rptReport.SetParameterValue("@Cliente", Me.txtCliente.Tag)

                        objfrmReportView = New frmReportView
                        objfrmReportView.Tittle = Me.Tittle
                        objfrmReportView.Text = "Reporte Interfaz univiajes"
                        objfrmReportView.Source = rptReport
                        objfrmReportView.Show()
                    Catch ex As Exception
                        MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                    ''''

                Catch ex As Exception
                    MessageBox.Show("Error al generar el reporte " + ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    objReport = Nothing
                    dsDatos = Nothing
                End Try

            End If

        End Sub

        Private Sub btnCliente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCliente.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.ThirdPartyTypeID = 2
            objFormSerachCustomer.LastName = False

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                Me.txtCliente.Tag = objFormSerachCustomer.Supplier.ThirdPartyID
                Me.txtCliente.Text = objFormSerachCustomer.ThirdPartyName
            Else
                Me.txtCliente.Tag = 0
                Me.txtCliente.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub




        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 'Buscar 
                Case 5 'Nuevo
                Case 6 'Editar
                Case 7 'Grabar
                Case 8 'Deshacer
                Case 9 'Delete
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
    End Class
End Namespace

