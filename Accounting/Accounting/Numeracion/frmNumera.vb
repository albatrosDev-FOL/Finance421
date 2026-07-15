Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Accounting
    Public Class frmNumera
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
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents cmdAcepta As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCodigo As System.Windows.Forms.TextBox
        Friend WithEvents desde As System.Windows.Forms.NumericUpDown
        Friend WithEvents hasta As System.Windows.Forms.NumericUpDown
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNumera))
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.cmdAcepta = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtCodigo = New System.Windows.Forms.TextBox()
            Me.desde = New System.Windows.Forms.NumericUpDown()
            Me.hasta = New System.Windows.Forms.NumericUpDown()
            CType(Me.desde, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.hasta, System.ComponentModel.ISupportInitialize).BeginInit()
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
            Me.Label1.Location = New System.Drawing.Point(6, 65)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(100, 21)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Código del Libro"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(6, 89)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(149, 21)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Numerar desde la hoja"
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(6, 115)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(149, 21)
            Me.Label3.TabIndex = 2
            Me.Label3.Text = "Numerar hasta la hoja"
            '
            'cmdAcepta
            '
            Me.cmdAcepta.Location = New System.Drawing.Point(288, 111)
            Me.cmdAcepta.Name = "cmdAcepta"
            Me.cmdAcepta.Size = New System.Drawing.Size(75, 21)
            Me.cmdAcepta.TabIndex = 3
            Me.cmdAcepta.Text = "Aceptar"
            '
            'txtCodigo
            '
            Me.txtCodigo.Location = New System.Drawing.Point(144, 62)
            Me.txtCodigo.Name = "txtCodigo"
            Me.txtCodigo.Size = New System.Drawing.Size(219, 20)
            Me.txtCodigo.TabIndex = 0
            '
            'desde
            '
            Me.desde.Location = New System.Drawing.Point(144, 87)
            Me.desde.Maximum = New Decimal(New Integer() {1410065407, 2, 0, 0})
            Me.desde.Name = "desde"
            Me.desde.Size = New System.Drawing.Size(69, 20)
            Me.desde.TabIndex = 1
            '
            'hasta
            '
            Me.hasta.Location = New System.Drawing.Point(144, 113)
            Me.hasta.Maximum = New Decimal(New Integer() {1410065407, 2, 0, 0})
            Me.hasta.Name = "hasta"
            Me.hasta.Size = New System.Drawing.Size(69, 20)
            Me.hasta.TabIndex = 2
            '
            'frmNumera
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.hasta)
            Me.Controls.Add(Me.desde)
            Me.Controls.Add(Me.txtCodigo)
            Me.Controls.Add(Me.cmdAcepta)
            Me.Controls.Add(Me.Label3)
            Me.Controls.Add(Me.Label2)
            Me.Controls.Add(Me.Label1)
            Me.Name = "frmNumera"
            Me.Size = New System.Drawing.Size(366, 138)
            Me.Controls.SetChildIndex(Me.Label1, 0)
            Me.Controls.SetChildIndex(Me.Label2, 0)
            Me.Controls.SetChildIndex(Me.Label3, 0)
            Me.Controls.SetChildIndex(Me.cmdAcepta, 0)
            Me.Controls.SetChildIndex(Me.txtCodigo, 0)
            Me.Controls.SetChildIndex(Me.desde, 0)
            Me.Controls.SetChildIndex(Me.hasta, 0)
            CType(Me.desde, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.hasta, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private frmPrim As frmMain

        Private Sub frmNumera_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

        Private Sub cmdAcepta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAcepta.Click

            If Len(Me.txtCodigo.Text) = 0 Then
                Windows.Forms.MessageBox.Show("Debe digitar un código", "Numeración Libros Oficiales", Windows.Forms.MessageBoxButtons.OK)
                Exit Sub
            End If

            If Me.desde.Value = 0 Then
                Windows.Forms.MessageBox.Show("Debe digitar el numero de inicio del reporte", "Numeración Libros Oficiales", Windows.Forms.MessageBoxButtons.OK)
                Exit Sub
            End If

            If Me.hasta.Value = 0 Then
                Windows.Forms.MessageBox.Show("Debe digitar el numero de fin del reporte", "Numeración Libros Oficiales", Windows.Forms.MessageBoxButtons.OK)
                Exit Sub
            End If

            If Me.hasta.Value < Me.desde.Value Then
                Windows.Forms.MessageBox.Show("El valor final debe ser mayor al valor inicial", "Numeración Libros Oficiales", Windows.Forms.MessageBoxButtons.OK)
                Exit Sub
            End If

            Dim dsConse As New DataSet
            Dim tblConse As New DataTable("Conse")
            tblConse.Columns.Add("ID", System.Type.GetType("System.Int32"))
            dsConse.Tables.Add(tblConse)
            Dim n As Integer

            For n = Me.desde.Value To Me.hasta.Value - 1

                Dim drNewRow As DataRow = dsConse.Tables("Conse").NewRow
                drNewRow("ID") = n
                dsConse.Tables("Conse").Rows.Add(drNewRow)

            Next

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

            rptReport.Load(
                Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptNumera.rpt")

            tbCurrent = rptReport.Database.Tables(0)
            tbCurrent.SetDataSource(dsConse.Tables(0))

            rptReport.SetParameterValue("codigo", Me.txtCodigo.Text)

            Dim objfrmReportView As BackOffice.Backoffice.frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.Tittle = Me.Tittle
            objfrmReportView.Source = rptReport

            objfrmReportView.Show()
            objfrmReportView = Nothing

            dsConse = Nothing
        End Sub
    End Class
End Namespace

