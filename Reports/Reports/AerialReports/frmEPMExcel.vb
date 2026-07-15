Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Reports
    Public Class frmEPMExcel
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private mintThirdID As Integer
        Private frmPrim As frmMain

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
        Friend WithEvents cmdFindThird As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtThirdParty As System.Windows.Forms.TextBox
        Friend WithEvents Label11 As System.Windows.Forms.Label
        Friend WithEvents lblThird As System.Windows.Forms.Label
        Friend WithEvents grbRangeDate As System.Windows.Forms.GroupBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdGenerar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEPMExcel))
            Me.cmdFindThird = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtThirdParty = New System.Windows.Forms.TextBox()
            Me.Label11 = New IntegraMenuUserC.uscLabel()
            Me.lblThird = New IntegraMenuUserC.uscLabel()
            Me.grbRangeDate = New System.Windows.Forms.GroupBox()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cmdGenerar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
            Me.grbRangeDate.SuspendLayout()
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
            'cmdFindThird
            '
            Me.cmdFindThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird.Location = New System.Drawing.Point(168, 61)
            Me.cmdFindThird.Name = "cmdFindThird"
            Me.cmdFindThird.Size = New System.Drawing.Size(24, 20)
            Me.cmdFindThird.TabIndex = 2
            Me.cmdFindThird.Text = "..."
            '
            'txtThirdParty
            '
            Me.txtThirdParty.Location = New System.Drawing.Point(62, 61)
            Me.txtThirdParty.Name = "txtThirdParty"
            Me.txtThirdParty.Size = New System.Drawing.Size(100, 20)
            Me.txtThirdParty.TabIndex = 1
            '
            'Label11
            '
            Me.Label11.Location = New System.Drawing.Point(12, 64)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(54, 19)
            Me.Label11.TabIndex = 11
            Me.Label11.Text = "Tercero"
            '
            'lblThird
            '
            Me.lblThird.AutoSize = True
            Me.lblThird.Location = New System.Drawing.Point(200, 64)
            Me.lblThird.Name = "lblThird"
            Me.lblThird.Size = New System.Drawing.Size(0, 13)
            Me.lblThird.TabIndex = 16
            '
            'grbRangeDate
            '
            Me.grbRangeDate.Controls.Add(Me.dtpFinalDate)
            Me.grbRangeDate.Controls.Add(Me.dtpInitialDate)
            Me.grbRangeDate.Controls.Add(Me.Label2)
            Me.grbRangeDate.Controls.Add(Me.Label1)
            Me.grbRangeDate.Location = New System.Drawing.Point(1, 86)
            Me.grbRangeDate.Name = "grbRangeDate"
            Me.grbRangeDate.Size = New System.Drawing.Size(359, 59)
            Me.grbRangeDate.TabIndex = 17
            Me.grbRangeDate.TabStop = False
            Me.grbRangeDate.Text = "Rango de Fechas"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(221, 24)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(107, 20)
            Me.dtpFinalDate.TabIndex = 4
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(52, 24)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(105, 20)
            Me.dtpInitialDate.TabIndex = 3
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(180, 30)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(35, 16)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Final"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(11, 28)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(39, 16)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Inicial"
            '
            'cmdGenerar
            '
            Me.cmdGenerar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdGenerar.Location = New System.Drawing.Point(274, 157)
            Me.cmdGenerar.Name = "cmdGenerar"
            Me.cmdGenerar.Size = New System.Drawing.Size(75, 23)
            Me.cmdGenerar.TabIndex = 5
            Me.cmdGenerar.Text = "Generar"
            '
            'frmEPMExcel
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(362, 188)
            Me.Controls.Add(Me.cmdGenerar)
            Me.Controls.Add(Me.grbRangeDate)
            Me.Controls.Add(Me.lblThird)
            Me.Controls.Add(Me.cmdFindThird)
            Me.Controls.Add(Me.txtThirdParty)
            Me.Controls.Add(Me.Label11)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmEPMExcel"
            Me.Text = "Generación de archivo EPM "
            Me.Controls.SetChildIndex(Me.Label11, 0)
            Me.Controls.SetChildIndex(Me.txtThirdParty, 0)
            Me.Controls.SetChildIndex(Me.cmdFindThird, 0)
            Me.Controls.SetChildIndex(Me.lblThird, 0)
            Me.Controls.SetChildIndex(Me.grbRangeDate, 0)
            Me.Controls.SetChildIndex(Me.cmdGenerar, 0)
            Me.grbRangeDate.ResumeLayout(False)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private Sub frmEPMExcel_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

        Private Sub cmdGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdGenerar.Click

            Dim dsExcel As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_EPMExcel"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intThirdPartyID", DbType.Int32, mintThirdID, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim mobjExcel As New GenExcel.clsExcel

                Dim strArchi As String
                Me.SaveFileDialog1.ShowDialog()
                Me.SaveFileDialog1.DefaultExt = "xls"
                strArchi = Me.SaveFileDialog1.FileName()

                mobjExcel.Registry = objDatabase.Dataset
                mobjExcel.Archi = strArchi

                If mobjExcel.GenExcel() Then

                    MessageBox.Show("Archivo generado", _
                        "Finance", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Else

                    MessageBox.Show("Error al generar archivo", _
                        "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                End If

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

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
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True

                    Me.Close()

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

        Private Sub txtThirdParty_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtThirdParty.Leave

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

                'MsgBox("No existe el tercero")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindThird_Click(oo, ii)

            Else

                Me.lblThird.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))
                mintThirdID = dsclient.Tables(0).Rows(0).Item("ID")

            End If

            dsclient = Nothing
            mobjThridParty = Nothing

        End Sub

        Private Sub cmdFindThird_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindThird.Click

            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc

            objfrmSearchT.objThirdParty = mobjThridParty

            objfrmSearchT.ThirdPartyTypeID = 0

            objfrmSearchT.ShowDialog()

            If mobjThridParty.DocumentNumber <> Nothing Then

                Me.txtThirdParty.Text = mobjThridParty.DocumentNumber
                Me.lblThird.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)
                mintThirdID = mobjThridParty.ID

            Else

                MsgBox("Debe seleccionar un tercero")
                Me.txtThirdParty.Focus()

            End If

            mobjThridParty = Nothing
            objfrmSearchT = Nothing

        End Sub
    End Class
End Namespace

