Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace NewTreasury
    Public Class frmCambioProveedor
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtFactura As System.Windows.Forms.TextBox
        Friend WithEvents dtpFecha As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label9 As System.Windows.Forms.Label
        Friend WithEvents txtSupplierCode As System.Windows.Forms.TextBox
        Friend WithEvents Label11 As System.Windows.Forms.Label
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblSupplierName As System.Windows.Forms.Label
        Friend WithEvents cmdBuscar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSave As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCambioProveedor))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmdSave = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdBuscar = New IntegraMenuUserC.uscIntegraBoton()
        Me.lblSupplierName = New IntegraMenuUserC.uscLabel()
        Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton()
        Me.Label11 = New IntegraMenuUserC.uscLabel()
        Me.txtSupplierCode = New System.Windows.Forms.TextBox()
        Me.Label9 = New IntegraMenuUserC.uscLabel()
        Me.dtpFecha = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.txtFactura = New System.Windows.Forms.TextBox()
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
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdSave)
        Me.GroupBox1.Controls.Add(Me.cmdBuscar)
        Me.GroupBox1.Controls.Add(Me.lblSupplierName)
        Me.GroupBox1.Controls.Add(Me.cmdSearch)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.txtSupplierCode)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.dtpFecha)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtFactura)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 62)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(440, 73)
        Me.GroupBox1.TabIndex = 29
        Me.GroupBox1.TabStop = false
        '
        'cmdSave
        '
        Me.cmdSave.Location = New System.Drawing.Point(359, 43)
        Me.cmdSave.Name = "cmdSave"
        Me.cmdSave.Size = New System.Drawing.Size(75, 23)
        Me.cmdSave.TabIndex = 6
        Me.cmdSave.Text = "Cambiar"
        '
        'cmdBuscar
        '
        Me.cmdBuscar.Location = New System.Drawing.Point(359, 14)
        Me.cmdBuscar.Name = "cmdBuscar"
        Me.cmdBuscar.Size = New System.Drawing.Size(75, 23)
        Me.cmdBuscar.TabIndex = 3
        Me.cmdBuscar.Text = "Buscar"
        '
        'lblSupplierName
        '
        Me.lblSupplierName.AutoSize = true
        Me.lblSupplierName.Location = New System.Drawing.Point(16, 80)
        Me.lblSupplierName.Name = "lblSupplierName"
        Me.lblSupplierName.Size = New System.Drawing.Size(0, 13)
        Me.lblSupplierName.TabIndex = 36
        '
        'cmdSearch
        '
        Me.cmdSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdSearch.Location = New System.Drawing.Point(186, 39)
        Me.cmdSearch.Name = "cmdSearch"
        Me.cmdSearch.Size = New System.Drawing.Size(24, 24)
        Me.cmdSearch.TabIndex = 5
        Me.cmdSearch.Text = "..."
        '
        'Label11
        '
        Me.Label11.AutoSize = true
        Me.Label11.Location = New System.Drawing.Point(6, 45)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(56, 13)
        Me.Label11.TabIndex = 34
        Me.Label11.Text = "Proveedor"
        '
        'txtSupplierCode
        '
        Me.txtSupplierCode.Enabled = false
        Me.txtSupplierCode.Location = New System.Drawing.Point(80, 42)
        Me.txtSupplierCode.Name = "txtSupplierCode"
        Me.txtSupplierCode.Size = New System.Drawing.Size(100, 20)
        Me.txtSupplierCode.TabIndex = 4
        '
        'Label9
        '
        Me.Label9.AutoSize = true
        Me.Label9.Location = New System.Drawing.Point(206, 19)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(37, 13)
        Me.Label9.TabIndex = 32
        Me.Label9.Text = "Fecha"
        '
        'dtpFecha
        '
        Me.dtpFecha.CustomFormat = "dd/MM/yyyy"
        Me.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFecha.Location = New System.Drawing.Point(252, 16)
        Me.dtpFecha.Name = "dtpFecha"
        Me.dtpFecha.Size = New System.Drawing.Size(97, 20)
        Me.dtpFecha.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(6, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(43, 13)
        Me.Label2.TabIndex = 30
        Me.Label2.Text = "Factura"
        '
        'txtFactura
        '
        Me.txtFactura.Location = New System.Drawing.Point(80, 16)
        Me.txtFactura.MaxLength = 10
        Me.txtFactura.Name = "txtFactura"
        Me.txtFactura.Size = New System.Drawing.Size(100, 20)
        Me.txtFactura.TabIndex = 1
        '
        'frmCambioProveedor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmCambioProveedor"
        Me.Size = New System.Drawing.Size(449, 146)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private mintThirdID As Integer
        Private mintSupplierID As Integer
        Private frmPrim As frmMain
        Private blnSi As Boolean
        Private blnSi1 As Boolean
        Private intInvoiceId As Integer = 0

        Private Sub frmCambioProveedor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm

        End Sub

        Private Sub cmdBuscar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdBuscar.Click

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetFacturaCXP"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            AddParameter("@strDocumentNumber", DbType.String, Me.txtFactura.Text, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.Date, Me.dtpFecha.Value, ParameterDirection.Input)
            AddParameter("@strNombre", DbType.String, _
                "                                                                           ", _
                ParameterDirection.InputOutput)
            AddParameter("@strNit", DbType.String, _
                "                                                ", ParameterDirection.InputOutput)
            AddParameter("@intID", DbType.Int32, 0, ParameterDirection.InputOutput)


            If objDatabase.ExecuteSP(objParameters) Then

                If objParameters.Item(4).Value <> "NO" Or objParameters.Item(4).Value <> "" Then

                    Me.txtSupplierCode.Text = objParameters.Item(4).Value
                    Me.lblSupplierName.Text = objParameters.Item(3).Value
                    intInvoiceId = objParameters.Item(5).Value
                    blnSi = True

                Else

                    blnSi = False
                    MessageBox.Show("Documento no encontrado ", _
                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Information)

                End If

            Else

                blnSi = False
                MessageBox.Show("Error " & objDatabase.ErrorDescription, _
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End If

        End Sub

        Private Sub getSupplier()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSupplierCXP"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            AddParameter("@intId", DbType.Int32, mintThirdID, ParameterDirection.Input)
            AddParameter("@intSupplier", DbType.Int32, 0, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                mintSupplierID = objParameters.Item(2).Value
                blnSi1 = True

            Else

                blnSi1 = False
                MessageBox.Show("Error " & objDatabase.ErrorDescription, _
                               "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End If

        End Sub



        Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

            If blnSi And blnSi1 And intInvoiceId > 0 Then

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_CambioProveedor"
                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                AddParameter("@intId", DbType.Int32, intInvoiceId, ParameterDirection.Input)
                AddParameter("@intThirdPartyId", DbType.Int32, mintThirdID, ParameterDirection.Input)
                AddParameter("@intErr", DbType.Int32, 0, ParameterDirection.InputOutput)


                If objDatabase.ExecuteSP(objParameters) Then

                    If objParameters.Item(3).Value = 0 Then

                        MessageBox.Show("Cambio realizado ", _
                          "CXP", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Else

                        MessageBox.Show("Error, cambio no realizado", _
                          "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    End If

                    blnSi = False
                    blnSi1 = False
                    intInvoiceId = 0
                    Me.txtFactura.Text = ""

                Else

                    MessageBox.Show("Error " & objDatabase.ErrorDescription, _
                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If


            Else

                MessageBox.Show("Faltan datos ", _
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)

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
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True    'eliminar

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub txtSupplierCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSupplierCode.LostFocus

            Dim dsclient As DataSet
            mobjThridParty = New ThirdParties.clsThirdParties
            mobjThridParty.UdlFileName = gstrBackOfficeUDLName
            mobjThridParty.DocumentNumber = Me.txtSupplierCode.Text
            mobjThridParty.FirstName = "%"
            mobjThridParty.LastName = "%"
            mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID

            dsclient = mobjThridParty.List()

            If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                Dim oo As Object
                Dim ii As System.EventArgs
                cmdSearch_Click(oo, ii)

            Else

                getSupplier()
                If Me.mintSupplierID = 0 Then

                    MessageBox.Show("No existe este tercero como proveedor ", _
                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    Dim oo As Object
                    Dim ii As System.EventArgs
                    cmdSearch_Click(oo, ii)

                Else

                    Me.lblSupplierName.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))
                    mintThirdID = dsclient.Tables(0).Rows(0).Item("ID")

                End If

            End If

            dsclient = Nothing
            mobjThridParty = Nothing

        End Sub

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click

            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmBuscaSupp
            objfrmSearchT = New frmBuscaSupp
            objfrmSearchT.objThirdParty = mobjThridParty

            objfrmSearchT.ShowDialog()

            If mobjThridParty.DocumentNumber <> Nothing Then

                Me.txtSupplierCode.Text = mobjThridParty.DocumentNumber
                Me.lblSupplierName.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)
                mintThirdID = mobjThridParty.ID
                getSupplier()

            Else

                MsgBox("Debe seleccionar un tercero")
                Me.txtSupplierCode.Focus()

            End If

            mobjThridParty = Nothing
            objfrmSearchT = Nothing

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

      


    End Class
End Namespace

