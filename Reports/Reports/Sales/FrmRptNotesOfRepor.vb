Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class FrmRptNotesOfRepor
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)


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
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents dtReportFrom As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtReportUntil As System.Windows.Forms.DateTimePicker
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents lblSupplier As System.Windows.Forms.Label
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        Friend WithEvents btnFindSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNameSupplier As System.Windows.Forms.Label
        Friend WithEvents BtnOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents OptCargo As System.Windows.Forms.RadioButton
        Friend WithEvents OptAbono As System.Windows.Forms.RadioButton
        Friend WithEvents chkAllSupplier As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRptNotesOfRepor))
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.dtReportUntil = New System.Windows.Forms.DateTimePicker()
            Me.dtReportFrom = New System.Windows.Forms.DateTimePicker()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox4 = New System.Windows.Forms.GroupBox()
            Me.chkAllSupplier = New System.Windows.Forms.CheckBox()
            Me.lblSupplier = New IntegraMenuUserC.uscLabel()
            Me.txtSupplier = New System.Windows.Forms.TextBox()
            Me.btnFindSupplier = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblNameSupplier = New IntegraMenuUserC.uscLabel()
            Me.BtnOK = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.OptCargo = New System.Windows.Forms.RadioButton()
            Me.OptAbono = New System.Windows.Forms.RadioButton()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox4.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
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
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.dtReportUntil)
            Me.GroupBox2.Controls.Add(Me.dtReportFrom)
            Me.GroupBox2.Controls.Add(Me.Label4)
            Me.GroupBox2.Controls.Add(Me.Label3)
            Me.GroupBox2.Location = New System.Drawing.Point(4, 112)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(360, 59)
            Me.GroupBox2.TabIndex = 1
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Rango de fechas del reporte"
            '
            'dtReportUntil
            '
            Me.dtReportUntil.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtReportUntil.Location = New System.Drawing.Point(248, 25)
            Me.dtReportUntil.Name = "dtReportUntil"
            Me.dtReportUntil.Size = New System.Drawing.Size(96, 20)
            Me.dtReportUntil.TabIndex = 3
            '
            'dtReportFrom
            '
            Me.dtReportFrom.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtReportFrom.Location = New System.Drawing.Point(72, 25)
            Me.dtReportFrom.Name = "dtReportFrom"
            Me.dtReportFrom.Size = New System.Drawing.Size(104, 20)
            Me.dtReportFrom.TabIndex = 2
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(202, 30)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(40, 15)
            Me.Label4.TabIndex = 1
            Me.Label4.Text = "Hasta:"
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(16, 30)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(58, 15)
            Me.Label3.TabIndex = 0
            Me.Label3.Text = "Desde:"
            '
            'GroupBox4
            '
            Me.GroupBox4.Controls.Add(Me.chkAllSupplier)
            Me.GroupBox4.Controls.Add(Me.lblSupplier)
            Me.GroupBox4.Controls.Add(Me.txtSupplier)
            Me.GroupBox4.Controls.Add(Me.btnFindSupplier)
            Me.GroupBox4.Controls.Add(Me.lblNameSupplier)
            Me.GroupBox4.Location = New System.Drawing.Point(4, 172)
            Me.GroupBox4.Name = "GroupBox4"
            Me.GroupBox4.Size = New System.Drawing.Size(360, 70)
            Me.GroupBox4.TabIndex = 18
            Me.GroupBox4.TabStop = False
            Me.GroupBox4.Text = "Selección Proveedor"
            '
            'chkAllSupplier
            '
            Me.chkAllSupplier.Checked = True
            Me.chkAllSupplier.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllSupplier.Location = New System.Drawing.Point(288, 22)
            Me.chkAllSupplier.Name = "chkAllSupplier"
            Me.chkAllSupplier.Size = New System.Drawing.Size(64, 15)
            Me.chkAllSupplier.TabIndex = 16
            Me.chkAllSupplier.Text = "Todos"
            '
            'lblSupplier
            '
            Me.lblSupplier.Location = New System.Drawing.Point(16, 22)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(64, 15)
            Me.lblSupplier.TabIndex = 12
            Me.lblSupplier.Text = "Proveedor :"
            '
            'txtSupplier
            '
            Me.txtSupplier.Location = New System.Drawing.Point(80, 22)
            Me.txtSupplier.Name = "txtSupplier"
            Me.txtSupplier.Size = New System.Drawing.Size(96, 20)
            Me.txtSupplier.TabIndex = 11
            '
            'btnFindSupplier
            '
            Me.btnFindSupplier.Location = New System.Drawing.Point(184, 22)
            Me.btnFindSupplier.Name = "btnFindSupplier"
            Me.btnFindSupplier.Size = New System.Drawing.Size(22, 19)
            Me.btnFindSupplier.TabIndex = 12
            Me.btnFindSupplier.Text = "..."
            '
            'lblNameSupplier
            '
            Me.lblNameSupplier.Location = New System.Drawing.Point(16, 45)
            Me.lblNameSupplier.Name = "lblNameSupplier"
            Me.lblNameSupplier.Size = New System.Drawing.Size(328, 15)
            Me.lblNameSupplier.TabIndex = 15
            '
            'BtnOK
            '
            Me.BtnOK.Location = New System.Drawing.Point(289, 248)
            Me.BtnOK.Name = "BtnOK"
            Me.BtnOK.Size = New System.Drawing.Size(75, 21)
            Me.BtnOK.TabIndex = 19
            Me.BtnOK.Text = "Aceptar"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.OptCargo)
            Me.GroupBox3.Controls.Add(Me.OptAbono)
            Me.GroupBox3.Location = New System.Drawing.Point(4, 66)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(360, 45)
            Me.GroupBox3.TabIndex = 21
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Tipo de Nota"
            '
            'OptCargo
            '
            Me.OptCargo.AutoSize = True
            Me.OptCargo.Location = New System.Drawing.Point(111, 19)
            Me.OptCargo.Name = "OptCargo"
            Me.OptCargo.Size = New System.Drawing.Size(53, 17)
            Me.OptCargo.TabIndex = 5
            Me.OptCargo.Text = "Cargo"
            '
            'OptAbono
            '
            Me.OptAbono.AutoSize = True
            Me.OptAbono.Checked = True
            Me.OptAbono.Location = New System.Drawing.Point(19, 19)
            Me.OptAbono.Name = "OptAbono"
            Me.OptAbono.Size = New System.Drawing.Size(56, 17)
            Me.OptAbono.TabIndex = 4
            Me.OptAbono.TabStop = True
            Me.OptAbono.Text = "Abono"
            '
            'FrmRptNotesOfRepor
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.BtnOK)
            Me.Controls.Add(Me.GroupBox4)
            Me.Controls.Add(Me.GroupBox2)
            Me.Name = "FrmRptNotesOfRepor"
            Me.Size = New System.Drawing.Size(392, 284)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.GroupBox4, 0)
            Me.Controls.SetChildIndex(Me.BtnOK, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox4.ResumeLayout(False)
            Me.GroupBox4.PerformLayout()
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox3.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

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

        Private Sub BtnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnOK.Click

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim intSupplierId As Integer
            Dim intTypeNote As Integer


            If OptAbono.Checked Then
                intTypeNote = 1  'Abono
            Else
                intTypeNote = 2  'Cargo
            End If

            If chkAllSupplier.Checked Then
                intSupplierId = 0
            Else
                intSupplierId = lblSupplier.Tag
            End If

            If intSupplierId = 0 And Me.chkAllSupplier.Checked = False Then
                MessageBox.Show("Por favor seleccione un proveedor", "Reporte Notas Abono y Cargo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptNotesofReport.rpt")
                rptReport.SetParameterValue("@datInitialDate", dtReportFrom.Value)
                rptReport.SetParameterValue("@datFinalDate", dtReportUntil.Value)
                rptReport.SetParameterValue("@TypeNota", intTypeNote)
                rptReport.SetParameterValue("@SupplierID", intSupplierId)

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.Tittle = Me.Tittle
            objfrmReportView.Source = rptReport
            'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
            ''objfrmReportView.crvReportView.RefreshReport()

        End Sub

        Private Sub chkAllSupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSupplier.CheckedChanged
            If chkAllSupplier.Checked Then
                btnFindSupplier.Enabled = False
                txtSupplier.Enabled = False
                txtSupplier.Text = ""
                lblNameSupplier.Text = ""
                lblSupplier.Tag = 0
            Else
                btnFindSupplier.Enabled = True
                txtSupplier.Enabled = True
            End If
        End Sub




        Private Sub FrmRptNotesOfRepor_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        'Private Sub FrmRptNotesOfRepor_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub FrmRptNotesOfRepor_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
    End Class
End Namespace

