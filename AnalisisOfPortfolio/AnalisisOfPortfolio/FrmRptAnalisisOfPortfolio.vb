Imports System.IO
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace AnalisisOfPortfolio
    Public Class FrmRptAnalisisOfPortfolio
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents grpThirdParty As System.Windows.Forms.GroupBox
        Friend WithEvents ChkTodos As System.Windows.Forms.CheckBox
        Friend WithEvents cmdSearchHasta As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSearchDesde As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblHasta As System.Windows.Forms.Label
        Friend WithEvents lblDesde As System.Windows.Forms.Label
        Friend WithEvents txtHastaEmployeeName As System.Windows.Forms.TextBox
        Friend WithEvents txtDesdeEmployeeName As System.Windows.Forms.TextBox
        Friend WithEvents RdBttonDetallado As System.Windows.Forms.RadioButton
        Friend WithEvents BtnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dtDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents RdBttonResumido As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRptAnalisisOfPortfolio))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.dtDate = New System.Windows.Forms.DateTimePicker()
            Me.grpThirdParty = New System.Windows.Forms.GroupBox()
            Me.ChkTodos = New System.Windows.Forms.CheckBox()
            Me.cmdSearchHasta = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.cmdSearchDesde = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.lblDesde = New IntegraMenuUserC.uscLabel()
            Me.txtHastaEmployeeName = New System.Windows.Forms.TextBox()
            Me.txtDesdeEmployeeName = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.RdBttonDetallado = New System.Windows.Forms.RadioButton()
            Me.RdBttonResumido = New System.Windows.Forms.RadioButton()
            Me.BtnAceptar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox1.SuspendLayout()
            Me.grpThirdParty.SuspendLayout()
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
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.dtDate)
            Me.GroupBox1.Controls.Add(Me.grpThirdParty)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.GroupBox3)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 54)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(363, 208)
            Me.GroupBox1.TabIndex = 6
            Me.GroupBox1.TabStop = False
            '
            'dtDate
            '
            Me.dtDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtDate.Location = New System.Drawing.Point(109, 15)
            Me.dtDate.Name = "dtDate"
            Me.dtDate.Size = New System.Drawing.Size(112, 20)
            Me.dtDate.TabIndex = 15
            Me.dtDate.Value = New Date(2004, 12, 1, 0, 0, 0, 0)
            '
            'grpThirdParty
            '
            Me.grpThirdParty.Controls.Add(Me.ChkTodos)
            Me.grpThirdParty.Controls.Add(Me.cmdSearchHasta)
            Me.grpThirdParty.Controls.Add(Me.cmdSearchDesde)
            Me.grpThirdParty.Controls.Add(Me.lblHasta)
            Me.grpThirdParty.Controls.Add(Me.lblDesde)
            Me.grpThirdParty.Controls.Add(Me.txtHastaEmployeeName)
            Me.grpThirdParty.Controls.Add(Me.txtDesdeEmployeeName)
            Me.grpThirdParty.Location = New System.Drawing.Point(8, 99)
            Me.grpThirdParty.Name = "grpThirdParty"
            Me.grpThirdParty.Size = New System.Drawing.Size(349, 104)
            Me.grpThirdParty.TabIndex = 12
            Me.grpThirdParty.TabStop = False
            Me.grpThirdParty.Text = "Vendedores"
            '
            'ChkTodos
            '
            Me.ChkTodos.Checked = True
            Me.ChkTodos.CheckState = System.Windows.Forms.CheckState.Checked
            Me.ChkTodos.Location = New System.Drawing.Point(29, 76)
            Me.ChkTodos.Name = "ChkTodos"
            Me.ChkTodos.Size = New System.Drawing.Size(64, 22)
            Me.ChkTodos.TabIndex = 6
            Me.ChkTodos.Text = "Todos"
            '
            'cmdSearchHasta
            '
            Me.cmdSearchHasta.Enabled = False
            Me.cmdSearchHasta.Location = New System.Drawing.Point(319, 47)
            Me.cmdSearchHasta.Name = "cmdSearchHasta"
            Me.cmdSearchHasta.Size = New System.Drawing.Size(24, 21)
            Me.cmdSearchHasta.TabIndex = 5
            Me.cmdSearchHasta.Text = "..."
            '
            'cmdSearchDesde
            '
            Me.cmdSearchDesde.Enabled = False
            Me.cmdSearchDesde.Location = New System.Drawing.Point(319, 22)
            Me.cmdSearchDesde.Name = "cmdSearchDesde"
            Me.cmdSearchDesde.Size = New System.Drawing.Size(24, 21)
            Me.cmdSearchDesde.TabIndex = 4
            Me.cmdSearchDesde.Text = "..."
            '
            'lblHasta
            '
            Me.lblHasta.AutoSize = True
            Me.lblHasta.Enabled = False
            Me.lblHasta.Location = New System.Drawing.Point(26, 51)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(41, 13)
            Me.lblHasta.TabIndex = 3
            Me.lblHasta.Text = "Hasta  "
            '
            'lblDesde
            '
            Me.lblDesde.AutoSize = True
            Me.lblDesde.Enabled = False
            Me.lblDesde.Location = New System.Drawing.Point(26, 25)
            Me.lblDesde.Name = "lblDesde"
            Me.lblDesde.Size = New System.Drawing.Size(41, 13)
            Me.lblDesde.TabIndex = 2
            Me.lblDesde.Text = "Desde "
            '
            'txtHastaEmployeeName
            '
            Me.txtHastaEmployeeName.Location = New System.Drawing.Point(73, 48)
            Me.txtHastaEmployeeName.Name = "txtHastaEmployeeName"
            Me.txtHastaEmployeeName.ReadOnly = True
            Me.txtHastaEmployeeName.Size = New System.Drawing.Size(240, 20)
            Me.txtHastaEmployeeName.TabIndex = 1
            '
            'txtDesdeEmployeeName
            '
            Me.txtDesdeEmployeeName.Location = New System.Drawing.Point(73, 22)
            Me.txtDesdeEmployeeName.Name = "txtDesdeEmployeeName"
            Me.txtDesdeEmployeeName.ReadOnly = True
            Me.txtDesdeEmployeeName.Size = New System.Drawing.Size(240, 20)
            Me.txtDesdeEmployeeName.TabIndex = 0
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(13, 20)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(100, 15)
            Me.Label1.TabIndex = 3
            Me.Label1.Text = "Fecha de Corte :"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.RdBttonDetallado)
            Me.GroupBox3.Controls.Add(Me.RdBttonResumido)
            Me.GroupBox3.Location = New System.Drawing.Point(8, 41)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(349, 52)
            Me.GroupBox3.TabIndex = 2
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Tipo de Informe "
            '
            'RdBttonDetallado
            '
            Me.RdBttonDetallado.Checked = True
            Me.RdBttonDetallado.Location = New System.Drawing.Point(29, 18)
            Me.RdBttonDetallado.Name = "RdBttonDetallado"
            Me.RdBttonDetallado.Size = New System.Drawing.Size(89, 22)
            Me.RdBttonDetallado.TabIndex = 1
            Me.RdBttonDetallado.TabStop = True
            Me.RdBttonDetallado.Text = "Detallado"
            '
            'RdBttonResumido
            '
            Me.RdBttonResumido.Location = New System.Drawing.Point(133, 18)
            Me.RdBttonResumido.Name = "RdBttonResumido"
            Me.RdBttonResumido.Size = New System.Drawing.Size(80, 22)
            Me.RdBttonResumido.TabIndex = 0
            Me.RdBttonResumido.Text = "Resumido"
            '
            'BtnAceptar
            '
            Me.BtnAceptar.Location = New System.Drawing.Point(292, 268)
            Me.BtnAceptar.Name = "BtnAceptar"
            Me.BtnAceptar.Size = New System.Drawing.Size(75, 21)
            Me.BtnAceptar.TabIndex = 7
            Me.BtnAceptar.Text = "Aceptar"
            '
            'FrmRptAnalisisOfPortfolio
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.BtnAceptar)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "FrmRptAnalisisOfPortfolio"
            Me.Size = New System.Drawing.Size(370, 297)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.BtnAceptar, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.grpThirdParty.ResumeLayout(False)
            Me.grpThirdParty.PerformLayout()
            Me.GroupBox3.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub
#End Region

        Private frmPrim As frmMain

#Region "Variable"
        Private mintEmployeeID As Integer
        Private mintTodos As Integer
        Private objParameters As Collection
#End Region

        Private Sub cmdSearchDesde_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchDesde.Click
            Dim objFormSearchCustomer As New frmCustomerSearch

            objFormSearchCustomer.ThirdPartyTypeID = 4
            objFormSearchCustomer.LastName = True
            objFormSearchCustomer.SearchName = "Buscar Vendedor"
            objFormSearchCustomer.ShowDialog()

            If objFormSearchCustomer.OK = True Then
                mintEmployeeID = objFormSearchCustomer.EmployeeID
                Me.txtDesdeEmployeeName.Text = objFormSearchCustomer.ThirdPartyName
                Me.txtDesdeEmployeeName.Tag = mintEmployeeID
            Else
                mintEmployeeID = 0
                Me.txtDesdeEmployeeName.Text = ""
            End If

            objFormSearchCustomer = Nothing
        End Sub

        Private Sub cmdSearchHasta_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdSearchHasta.Click
            Dim objFormSearchCustomer As New frmCustomerSearch

            objFormSearchCustomer.ThirdPartyTypeID = 4
            objFormSearchCustomer.LastName = True
            objFormSearchCustomer.SearchName = "Buscar Vendedor"

            objFormSearchCustomer.ShowDialog()

            If objFormSearchCustomer.OK = True Then
                mintEmployeeID = objFormSearchCustomer.EmployeeID
                Me.txtHastaEmployeeName.Text = objFormSearchCustomer.ThirdPartyName
                Me.txtHastaEmployeeName.Tag = mintEmployeeID
            Else
                mintEmployeeID = 0
                Me.txtHastaEmployeeName.Text = ""
            End If

            objFormSearchCustomer = Nothing
        End Sub

        Private Sub ChkTodos_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkTodos.Click

            If Me.ChkTodos.Checked = True Then
                mintTodos = -2
                Me.lblDesde.Enabled = False
                Me.lblHasta.Enabled = False
                Me.cmdSearchDesde.Enabled = False
                Me.cmdSearchHasta.Enabled = False
            Else
                mintTodos = 0
                Me.lblDesde.Enabled = True
                Me.lblHasta.Enabled = True
                Me.cmdSearchDesde.Enabled = True
                Me.cmdSearchHasta.Enabled = True
            End If
        End Sub




        Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                If mintTodos < 0 Then
                    Me.txtDesdeEmployeeName.Tag = 0
                    Me.txtHastaEmployeeName.Tag = 0
                End If

                If mValidate() = True Then
                    If Me.RdBttonDetallado.Checked = True Then
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\AnalisisOfPortfolio\RptAnalisisOfPortfolioDetallado.rpt")
                    ElseIf Me.RdBttonResumido.Checked = True Then
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\AnalisisOfPortfolio\RptAnalisisOfPortfolioResumido.rpt")
                    End If

                    rptReport.SetParameterValue("@TravelAgyBranchId", gintTravelAgencyBranchID)
                    rptReport.SetParameterValue("@FechaCorte", Me.dtDate.Value)
                    rptReport.SetParameterValue("@intFromEmployeeID", Me.txtDesdeEmployeeName.Tag)
                    rptReport.SetParameterValue("@intEvenEmployeeID", Me.txtHastaEmployeeName.Tag)
                    rptReport.SetParameterValue("@strNombreAgencia", gstrTravelAgencyBranchName)


                    For Each MyTable In rptReport.Database.Tables
                        myLogin = MyTable.LogOnInfo
                        myLogin.ConnectionInfo.Password = gstrDBPassword
                        myLogin.ConnectionInfo.UserID = gstrDBUser
                        MyTable.ApplyLogOnInfo(myLogin)
                    Next

                    objfrmReportView = New frmReportView
                    objfrmReportView.Tittle = Me.Tittle
                    objfrmReportView.Source = rptReport
                    objfrmReportView.Show()
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Cartera por Vendedor", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir
                    'frmPrim = Me.MdiParent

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

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        'Private Sub FrmRptAnalisisOfPortfolio_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    ' 'frmPrim = Me.ParentForm

        '    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False
        '    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False
        '    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False
        '    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False
        '    ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False
        '    ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False
        '    ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False
        '    ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False
        '    ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False
        '    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False
        'End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If mintTodos >= 0 Then

                If Len(Me.txtDesdeEmployeeName.Text) = 0 Then
                    MessageBox.Show("Seleccione el rango de vendedores que desea visualizar", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mValidate = False

                    Exit Function
                End If

                If Len(Me.txtHastaEmployeeName.Text) = 0 Then
                    MessageBox.Show("seleccione el rango de vendedores que desea visualizar ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mValidate = False

                    Exit Function
                End If
            End If

        End Function

        Private Sub FrmRptAnalisisOfPortfolio_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.dtDate.Value = Now
            mintTodos = -2

        End Sub

    End Class

End Namespace
