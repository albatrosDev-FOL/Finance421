Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports DB_Component_V2
Namespace Administration
    Public Class frmTRM
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private objParameters As Collection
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
        Friend WithEvents txtTRMValue As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents lbldate As IntegraMenuUserC.uscLabel
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents txtLocalCoin As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCoins As System.Windows.Forms.ComboBox
        Friend WithEvents cmdOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpInitialTRMDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalTRMDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTRM))
        Me.dtpInitialTRMDate = New System.Windows.Forms.DateTimePicker()
        Me.txtTRMValue = New System.Windows.Forms.TextBox()
        Me.cboCoins = New System.Windows.Forms.ComboBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.lbldate = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalTRMDate = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.txtLocalCoin = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout
        Me.SuspendLayout
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"),System.Windows.Forms.ImageListStreamer)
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
        'dtpInitialTRMDate
        '
        Me.dtpInitialTRMDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialTRMDate.Location = New System.Drawing.Point(260, 110)
        Me.dtpInitialTRMDate.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.dtpInitialTRMDate.Name = "dtpInitialTRMDate"
        Me.dtpInitialTRMDate.Size = New System.Drawing.Size(518, 32)
        Me.dtpInitialTRMDate.TabIndex = 1
        '
        'txtTRMValue
        '
        Me.txtTRMValue.Location = New System.Drawing.Point(260, 318)
        Me.txtTRMValue.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtTRMValue.MaxLength = 15
        Me.txtTRMValue.Name = "txtTRMValue"
        Me.txtTRMValue.Size = New System.Drawing.Size(518, 32)
        Me.txtTRMValue.TabIndex = 5
        '
        'cboCoins
        '
        Me.cboCoins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCoins.Location = New System.Drawing.Point(260, 56)
        Me.cboCoins.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboCoins.Name = "cboCoins"
        Me.cboCoins.Size = New System.Drawing.Size(518, 34)
        Me.cboCoins.TabIndex = 0
        Me.cboCoins.Visible = false
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(35, 322)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(116, 26)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Valor Tasa"
        '
        'lbldate
        '
        Me.lbldate.AutoSize = true
        Me.lbldate.Location = New System.Drawing.Point(35, 114)
        Me.lbldate.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lbldate.Name = "lbldate"
        Me.lbldate.Size = New System.Drawing.Size(147, 26)
        Me.lbldate.TabIndex = 4
        Me.lbldate.Text = "Fecha Desde:"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(35, 218)
        Me.Label3.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(148, 26)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Moneda Local"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdOk)
        Me.GroupBox1.Controls.Add(Me.TextBox1)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.dtpFinalTRMDate)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.txtLocalCoin)
        Me.GroupBox1.Controls.Add(Me.dtpInitialTRMDate)
        Me.GroupBox1.Controls.Add(Me.txtTRMValue)
        Me.GroupBox1.Controls.Add(Me.cboCoins)
        Me.GroupBox1.Controls.Add(Me.lbldate)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(0, 59)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(996, 648)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Tasa de Cambio"
        '
        'cmdOk
        '
        Me.cmdOk.Location = New System.Drawing.Point(620, 382)
        Me.cmdOk.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdOk.Name = "cmdOk"
        Me.cmdOk.Size = New System.Drawing.Size(163, 42)
        Me.cmdOk.TabIndex = 6
        Me.cmdOk.Text = "Aceptar"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(260, 266)
        Me.TextBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.ReadOnly = true
        Me.TextBox1.Size = New System.Drawing.Size(518, 32)
        Me.TextBox1.TabIndex = 4
        Me.TextBox1.Text = "USD"
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(35, 270)
        Me.Label5.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(192, 26)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Moneda extranjera"
        '
        'dtpFinalTRMDate
        '
        Me.dtpFinalTRMDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalTRMDate.Location = New System.Drawing.Point(260, 162)
        Me.dtpFinalTRMDate.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.dtpFinalTRMDate.Name = "dtpFinalTRMDate"
        Me.dtpFinalTRMDate.Size = New System.Drawing.Size(518, 32)
        Me.dtpFinalTRMDate.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(35, 166)
        Me.Label2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(141, 26)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Fecha Hasta:"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(35, 62)
        Me.Label4.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(90, 26)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Moneda"
        Me.Label4.Visible = false
        '
        'txtLocalCoin
        '
        Me.txtLocalCoin.Location = New System.Drawing.Point(260, 214)
        Me.txtLocalCoin.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtLocalCoin.Name = "txtLocalCoin"
        Me.txtLocalCoin.ReadOnly = true
        Me.txtLocalCoin.Size = New System.Drawing.Size(518, 32)
        Me.txtLocalCoin.TabIndex = 3
        '
        'frmTRM
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.GroupBox1)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmTRM"
        Me.Size = New System.Drawing.Size(996, 707)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private LocalCoin() As Boolean

        Private Sub frmTRM_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            LoadCoins()
            gTlbDeActivatedEdition()
            gTlbDeActivateNavigation()
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub LoadCoins()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim drCoin As SqlClient.SqlDataReader
            Dim i As Integer

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Coins"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            Try
                If objDb.ExecuteSP() Then
                    drCoin = objDb.SqlDataReader
                    Do While drCoin.Read
                        'cboCoins.Items.Add(drCoin("IATACODE"))
                        ReDim Preserve LocalCoin(i)
                        LocalCoin(i) = drCoin("islocal")
                        If Not drCoin("islocal") Then
                            cboCoins.Items.Add(drCoin("IATACODE"))
                        End If
                        If drCoin("islocal") Then
                            txtLocalCoin.Text = drCoin("IATACODE")
                        End If
                        i += 1
                    Loop
                    objDb = Nothing

                    cboCoins.SelectedIndex = 0

                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click
            Dim oTRM As New clsTRM
            If IsNumeric(txtTRMValue.Text) Then
                If CDec(txtTRMValue.Text) > 0 Then
                    oTRM.UdlFileName = gstrBackOfficeUDLName
                    oTRM.TRM = CDec(txtTRMValue.Text)
                    oTRM.TRMDAte = Me.dtpInitialTRMDate.Value.ToShortDateString
                    oTRM.FinalTRMDate = Me.dtpFinalTRMDate.Value.ToShortDateString
                    oTRM.CoinIATACode = cboCoins.Text
                    oTRM.TravelAgencyBranchId = gintTravelAgencyBranchID
                    Try
                        oTRM.Save(gstrUsuario)
                        MessageBox.Show("Tasa de cambio almacenada", "Tasa de Cambio", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Catch ex As Exception
                        MessageBox.Show("Imposible guardar la tasa de cambio", "Tasa de Cambio", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End Try
                Else
                    MessageBox.Show("Debe digitar un valor superior a cero", "Tasa de Cambio", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Else
                MessageBox.Show("Debe digitar un valores numericos", "Tasa de Cambio", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 ' Buscar
                Case 5 'Nuevo
                Case 6 'Editar
                Case 7 'Grabar
                Case 8 'Deshacer
                Case 9 'Borrar
                Case 10 'Salir
                    gTlbActivatedEdition()
                    gTlbActivateNavigation()
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub cboCoins_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCoins.SelectedIndexChanged
            If cboCoins.Text = txtLocalCoin.Text Then
                txtTRMValue.Text = 0
                txtTRMValue.ReadOnly = True
            Else
                txtTRMValue.ReadOnly = False
                Dim dsState As DataSet
                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                Dim objparameter As SqlClient.SqlParameter
                Dim travelagency As Integer

                travelagency = gintTravelAgencyBranchID

                objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objParameters = New Collection

                AddParameter("@trmDate", DbType.DateTime, Me.dtpInitialTRMDate.Text, ParameterDirection.Input)
                AddParameter("@intTravelAgencyBranchId", DbType.Int32, travelagency, ParameterDirection.Input)
                AddParameter("@CoinIATACode", DbType.String, Me.cboCoins.Text, ParameterDirection.Input)
                AddParameter("@TRMVALUE", DbType.Double, 0, ParameterDirection.InputOutput)

                objDatabase.SPName = "sp_LOADTRMAdmin"

                If objDatabase.ExecuteSP(objParameters) Then
                    objparameter = objParameters.Item(objParameters.Count)
                    txtTRMValue.Text = objparameter.Value
                    txtTRMValue.Text = Format(CDec(txtTRMValue.Text), "###,###,###.00")
                Else
                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                End If
            End If
        End Sub
        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function
       

        'Private Sub frmTRM_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        Private Sub RecorrerMenu(ByRef Node As TreeNode, ByRef oMenu As MenuItem)
            Dim omnuItemC As MenuItem
            Dim oNode As TreeNode
            Dim oNewNode As TreeNode
            For Each omnuItemC In oMenu.MenuItems
                oNewNode = New TreeNode
                oNewNode.Checked = omnuItemC.Visible
                oNewNode.Text = omnuItemC.Text
                Node.Nodes.Add(oNewNode)
                RecorrerMenu(oNewNode, omnuItemC)
            Next
        End Sub

        'Private Sub frmTRM_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub dtpTRMDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpInitialTRMDate.ValueChanged
            Dim dsState As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparameter As SqlClient.SqlParameter
            Dim travelagency As Integer

            travelagency = gintTravelAgencyBranchID

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objParameters = New Collection

            AddParameter("@trmDate", DbType.DateTime, Me.dtpInitialTRMDate.Text, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchId", DbType.Int32, travelagency, ParameterDirection.Input)
            AddParameter("@CoinIATACode", DbType.String, Me.cboCoins.Text, ParameterDirection.Input)
            AddParameter("@TRMVALUE", DbType.Double, 0, ParameterDirection.InputOutput)

            objDatabase.SPName = "sp_LOADTRMAdmin"

            If objDatabase.ExecuteSP(objParameters) Then
                objparameter = objParameters.Item(objParameters.Count)
                If objparameter.Value <> 0 Then
                    txtTRMValue.Text = objparameter.Value
                Else
                    txtTRMValue.Text = 0
                End If

            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Sub

        Private Sub txtTRMValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTRMValue.LostFocus
            Dim Tasa As Decimal
            Tasa = txtTRMValue.Text
            txtTRMValue.Text = Format(Tasa, "###,###.00")
        End Sub

        Private Sub DateTimePicker1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpFinalTRMDate.ValueChanged

        End Sub

        Private Sub txtTRMValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTRMValue.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub
    End Class
End Namespace

