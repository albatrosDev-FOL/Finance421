Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Reports
    Public Class frmAccountStateBSP
        Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents optNal As System.Windows.Forms.RadioButton
        Friend WithEvents optAmbos As System.Windows.Forms.RadioButton
        Friend WithEvents optInter As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents txtSupplierName As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents txtIataCode As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents lblPeriodo As System.Windows.Forms.Label
        Friend WithEvents lblPresentationDate As System.Windows.Forms.Label
        Friend WithEvents lblFinalDate As System.Windows.Forms.Label
        Friend WithEvents lblInitialDate As System.Windows.Forms.Label
        Friend WithEvents txtPeriodo As System.Windows.Forms.TextBox
        Friend WithEvents dtInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtPresentationDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkSupplierAll As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllIataCode As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.optInter = New System.Windows.Forms.RadioButton()
        Me.optAmbos = New System.Windows.Forms.RadioButton()
        Me.optNal = New System.Windows.Forms.RadioButton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton()
        Me.chkSupplierAll = New System.Windows.Forms.CheckBox()
        Me.txtSupplierName = New System.Windows.Forms.TextBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.chkAllIataCode = New System.Windows.Forms.CheckBox()
        Me.txtIataCode = New System.Windows.Forms.TextBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.dtPresentationDate = New System.Windows.Forms.DateTimePicker()
        Me.dtFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.dtInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.txtPeriodo = New System.Windows.Forms.TextBox()
        Me.lblInitialDate = New System.Windows.Forms.Label()
        Me.lblFinalDate = New System.Windows.Forms.Label()
        Me.lblPresentationDate = New System.Windows.Forms.Label()
        Me.lblPeriodo = New System.Windows.Forms.Label()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox1.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.GroupBox3.SuspendLayout
        Me.GroupBox4.SuspendLayout
        Me.SuspendLayout
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.optInter)
        Me.GroupBox1.Controls.Add(Me.optAmbos)
        Me.GroupBox1.Controls.Add(Me.optNal)
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(634, 81)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Reporte"
        '
        'optInter
        '
        Me.optInter.Checked = true
        Me.optInter.Location = New System.Drawing.Point(14, 20)
        Me.optInter.Name = "optInter"
        Me.optInter.Size = New System.Drawing.Size(159, 41)
        Me.optInter.TabIndex = 2
        Me.optInter.TabStop = true
        Me.optInter.Text = "Internacional"
        '
        'optAmbos
        '
        Me.optAmbos.Location = New System.Drawing.Point(454, 20)
        Me.optAmbos.Name = "optAmbos"
        Me.optAmbos.Size = New System.Drawing.Size(115, 41)
        Me.optAmbos.TabIndex = 1
        Me.optAmbos.Text = "Ambos"
        '
        'optNal
        '
        Me.optNal.Location = New System.Drawing.Point(245, 20)
        Me.optNal.Name = "optNal"
        Me.optNal.Size = New System.Drawing.Size(129, 41)
        Me.optNal.TabIndex = 0
        Me.optNal.Text = "Nacional"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmdSearchSupplier)
        Me.GroupBox2.Controls.Add(Me.chkSupplierAll)
        Me.GroupBox2.Controls.Add(Me.txtSupplierName)
        Me.GroupBox2.Location = New System.Drawing.Point(0, 81)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(634, 81)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Aerolínea"
        '
        'cmdSearchSupplier
        '
        Me.cmdSearchSupplier.Location = New System.Drawing.Point(374, 29)
        Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
        Me.cmdSearchSupplier.Size = New System.Drawing.Size(44, 39)
        Me.cmdSearchSupplier.TabIndex = 2
        Me.cmdSearchSupplier.Text = "..."
        '
        'chkSupplierAll
        '
        Me.chkSupplierAll.Location = New System.Drawing.Point(454, 27)
        Me.chkSupplierAll.Name = "chkSupplierAll"
        Me.chkSupplierAll.Size = New System.Drawing.Size(100, 41)
        Me.chkSupplierAll.TabIndex = 1
        Me.chkSupplierAll.Text = "Todas"
        '
        'txtSupplierName
        '
        Me.txtSupplierName.Enabled = false
        Me.txtSupplierName.Location = New System.Drawing.Point(14, 30)
        Me.txtSupplierName.Name = "txtSupplierName"
        Me.txtSupplierName.Size = New System.Drawing.Size(346, 29)
        Me.txtSupplierName.TabIndex = 0
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.chkAllIataCode)
        Me.GroupBox3.Controls.Add(Me.txtIataCode)
        Me.GroupBox3.Location = New System.Drawing.Point(0, 176)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(634, 68)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = false
        Me.GroupBox3.Text = "Código Iata"
        '
        'chkAllIataCode
        '
        Me.chkAllIataCode.Location = New System.Drawing.Point(454, 24)
        Me.chkAllIataCode.Name = "chkAllIataCode"
        Me.chkAllIataCode.Size = New System.Drawing.Size(100, 40)
        Me.chkAllIataCode.TabIndex = 3
        Me.chkAllIataCode.Text = "Todas"
        '
        'txtIataCode
        '
        Me.txtIataCode.Location = New System.Drawing.Point(14, 27)
        Me.txtIataCode.Name = "txtIataCode"
        Me.txtIataCode.Size = New System.Drawing.Size(404, 29)
        Me.txtIataCode.TabIndex = 2
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.dtPresentationDate)
        Me.GroupBox4.Controls.Add(Me.dtFinalDate)
        Me.GroupBox4.Controls.Add(Me.dtInitialDate)
        Me.GroupBox4.Controls.Add(Me.txtPeriodo)
        Me.GroupBox4.Controls.Add(Me.lblInitialDate)
        Me.GroupBox4.Controls.Add(Me.lblFinalDate)
        Me.GroupBox4.Controls.Add(Me.lblPresentationDate)
        Me.GroupBox4.Controls.Add(Me.lblPeriodo)
        Me.GroupBox4.Location = New System.Drawing.Point(0, 257)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(634, 149)
        Me.GroupBox4.TabIndex = 3
        Me.GroupBox4.TabStop = false
        '
        'dtPresentationDate
        '
        Me.dtPresentationDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtPresentationDate.Location = New System.Drawing.Point(230, 108)
        Me.dtPresentationDate.Name = "dtPresentationDate"
        Me.dtPresentationDate.Size = New System.Drawing.Size(159, 29)
        Me.dtPresentationDate.TabIndex = 7
        Me.dtPresentationDate.Value = New Date(2004, 5, 2, 0, 0, 0, 0)
        '
        'dtFinalDate
        '
        Me.dtFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtFinalDate.Location = New System.Drawing.Point(461, 68)
        Me.dtFinalDate.Name = "dtFinalDate"
        Me.dtFinalDate.Size = New System.Drawing.Size(158, 29)
        Me.dtFinalDate.TabIndex = 6
        Me.dtFinalDate.Value = New Date(2004, 5, 2, 0, 0, 0, 0)
        '
        'dtInitialDate
        '
        Me.dtInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtInitialDate.Location = New System.Drawing.Point(230, 68)
        Me.dtInitialDate.Name = "dtInitialDate"
        Me.dtInitialDate.Size = New System.Drawing.Size(159, 29)
        Me.dtInitialDate.TabIndex = 5
        Me.dtInitialDate.Value = New Date(2004, 5, 2, 0, 0, 0, 0)
        '
        'txtPeriodo
        '
        Me.txtPeriodo.Location = New System.Drawing.Point(230, 27)
        Me.txtPeriodo.MaxLength = 25
        Me.txtPeriodo.Name = "txtPeriodo"
        Me.txtPeriodo.Size = New System.Drawing.Size(389, 29)
        Me.txtPeriodo.TabIndex = 4
        '
        'lblInitialDate
        '
        Me.lblInitialDate.AutoSize = true
        Me.lblInitialDate.Location = New System.Drawing.Point(22, 71)
        Me.lblInitialDate.Name = "lblInitialDate"
        Me.lblInitialDate.Size = New System.Drawing.Size(206, 25)
        Me.lblInitialDate.TabIndex = 3
        Me.lblInitialDate.Text = "Imprimir Ventas desde"
        '
        'lblFinalDate
        '
        Me.lblFinalDate.AutoSize = true
        Me.lblFinalDate.Location = New System.Drawing.Point(389, 71)
        Me.lblFinalDate.Name = "lblFinalDate"
        Me.lblFinalDate.Size = New System.Drawing.Size(63, 25)
        Me.lblFinalDate.TabIndex = 2
        Me.lblFinalDate.Text = "Hasta"
        '
        'lblPresentationDate
        '
        Me.lblPresentationDate.AutoSize = true
        Me.lblPresentationDate.Location = New System.Drawing.Point(22, 118)
        Me.lblPresentationDate.Name = "lblPresentationDate"
        Me.lblPresentationDate.Size = New System.Drawing.Size(213, 25)
        Me.lblPresentationDate.TabIndex = 1
        Me.lblPresentationDate.Text = "Fecha de Presentación"
        '
        'lblPeriodo
        '
        Me.lblPeriodo.AutoSize = true
        Me.lblPeriodo.Location = New System.Drawing.Point(22, 32)
        Me.lblPeriodo.Name = "lblPeriodo"
        Me.lblPeriodo.Size = New System.Drawing.Size(173, 25)
        Me.lblPeriodo.TabIndex = 0
        Me.lblPeriodo.Text = "Período de Ventas"
        '
        'GroupBox5
        '
        Me.GroupBox5.Location = New System.Drawing.Point(0, 248)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(352, 48)
        Me.GroupBox5.TabIndex = 4
        Me.GroupBox5.TabStop = false
        '
        'cmdOK
        '
        Me.cmdOK.Location = New System.Drawing.Point(331, 421)
        Me.cmdOK.Name = "cmdOK"
        Me.cmdOK.Size = New System.Drawing.Size(135, 39)
        Me.cmdOK.TabIndex = 1
        Me.cmdOK.Text = "Aceptar"
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(477, 421)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(135, 39)
        Me.cmdClose.TabIndex = 0
        Me.cmdClose.Text = "Cancelar"
        '
        'frmAccountStateBSP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11!, 24!)
        Me.ClientSize = New System.Drawing.Size(820, 521)
        Me.Controls.Add(Me.cmdOK)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "frmAccountStateBSP"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Estado de Cuentas"
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.GroupBox3.ResumeLayout(false)
        Me.GroupBox3.PerformLayout
        Me.GroupBox4.ResumeLayout(false)
        Me.GroupBox4.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private frmPrim As frmMain

        Private Sub frmAccountStateBSP_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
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
            ''frmPrim.tlbPrincipal.Buttons.Item(10).Enabled = False
        End Sub

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            'frmPrim = Me.ParentForm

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
            ''frmPrim.tlbPrincipal.Buttons.Item(10).Enabled = True

            Me.Close()
        End Sub

        Private Sub cmdSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSupplier.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.ThirdPartyTypeID = 2
            objFormSerachCustomer.LastName = False

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                Me.txtSupplierName.Tag = objFormSerachCustomer.Supplier.ThirdPartyID
                Me.txtSupplierName.Text = objFormSerachCustomer.ThirdPartyName
            Else
                Me.txtSupplierName.Tag = 0
                Me.txtSupplierName.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub chkSupplierAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkSupplierAll.CheckedChanged
            If Me.chkSupplierAll.Checked = True Then
                Me.cmdSearchSupplier.Enabled = False
                Me.txtSupplierName.Text = ""
                Me.txtSupplierName.Tag = 0
            Else
                Me.cmdSearchSupplier.Enabled = True
                Me.txtSupplierName.Text = ""
                Me.txtSupplierName.Tag = 0
                Me.cmdSearchSupplier.Focus()
            End If
        End Sub

        Private Sub chkAllIataCode_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllIataCode.CheckedChanged
            If Me.chkAllIataCode.Checked = True Then
                Me.txtIataCode.Enabled = False
            Else
                Me.txtIataCode.Enabled = True
                Me.txtIataCode.Focus()
            End If
        End Sub

        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
            Dim objReport As New ReportsSales.clsReports
            Dim dsReport As DataSet
            Dim intTypeReport As Integer
            Dim objfrmReportView As frmReportView

            If Me.optInter.Checked = True Then
                intTypeReport = 1
            ElseIf Me.optNal.Checked = True Then
                intTypeReport = 2
            Else
                intTypeReport = 3
            End If

            Try
                With objReport
                    .UdlFileName = gstrBackOfficeUDLName

                    dsReport = .ListReportStateBSP(Format(Me.dtInitialDate.Value, "MM/dd/yyyy"), _
                                                   Format(Me.dtFinalDate.Value, "MM/dd/yyyy"), _
                                                   Format(Me.dtPresentationDate.Value, "MM/dd/yyyy"), _
                                                   Me.txtSupplierName.Tag, _
                                                   Me.txtIataCode.Text, _
                                                   intTypeReport, _
                                                   Me.txtPeriodo.Text, _
                                                   gintTravelAgencyBranchID)
                End With

                Dim rptReport As New AccountStateBSP
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsReport.Tables(0))

                objfrmReportView = New frmReportView
                objfrmReportView.Source = rptReport
                objfrmReportView.MdiParent = Me.MdiParent
                objfrmReportView.Show()
                objfrmReportView = Nothing

            Catch ex As Exception
                MessageBox.Show("Error al generar el reporte " + ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objReport = Nothing
                dsReport = Nothing
            End Try

        End Sub
    End Class
End Namespace

