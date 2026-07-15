Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Reports
    Public Class frmEPMExcelConfig
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF

        Private frmPrim As frmMain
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents cboSeguro As System.Windows.Forms.ComboBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cboIvaSeguro As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents cboDescuentoTKT As System.Windows.Forms.ComboBox
        Friend WithEvents cboDescuentoVoucher As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboIvaAlimentacion As System.Windows.Forms.ComboBox
        Friend WithEvents cboAlimentacion As System.Windows.Forms.ComboBox
        Friend WithEvents cboDescuentoAlimentacion As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEPMExcelConfig))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cboIvaSeguro = New System.Windows.Forms.ComboBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.cboSeguro = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.cboDescuentoVoucher = New System.Windows.Forms.ComboBox()
            Me.cboDescuentoTKT = New System.Windows.Forms.ComboBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.cboDescuentoAlimentacion = New System.Windows.Forms.ComboBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.cboIvaAlimentacion = New System.Windows.Forms.ComboBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.cboAlimentacion = New System.Windows.Forms.ComboBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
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
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cboIvaSeguro)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.cboSeguro)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 134)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(552, 72)
            Me.GroupBox1.TabIndex = 1
            Me.GroupBox1.TabStop = False
            '
            'cboIvaSeguro
            '
            Me.cboIvaSeguro.Location = New System.Drawing.Point(120, 43)
            Me.cboIvaSeguro.Name = "cboIvaSeguro"
            Me.cboIvaSeguro.Size = New System.Drawing.Size(416, 21)
            Me.cboIvaSeguro.TabIndex = 4
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(16, 46)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(48, 23)
            Me.Label2.TabIndex = 3
            Me.Label2.Text = "IVA"
            '
            'cboSeguro
            '
            Me.cboSeguro.Location = New System.Drawing.Point(120, 16)
            Me.cboSeguro.Name = "cboSeguro"
            Me.cboSeguro.Size = New System.Drawing.Size(416, 21)
            Me.cboSeguro.TabIndex = 3
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(16, 16)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(88, 23)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Seguro hotelero"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.cboDescuentoVoucher)
            Me.GroupBox2.Controls.Add(Me.cboDescuentoTKT)
            Me.GroupBox2.Controls.Add(Me.Label4)
            Me.GroupBox2.Controls.Add(Me.Label3)
            Me.GroupBox2.Location = New System.Drawing.Point(2, 53)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(552, 80)
            Me.GroupBox2.TabIndex = 2
            Me.GroupBox2.TabStop = False
            '
            'cboDescuentoVoucher
            '
            Me.cboDescuentoVoucher.Location = New System.Drawing.Point(120, 43)
            Me.cboDescuentoVoucher.Name = "cboDescuentoVoucher"
            Me.cboDescuentoVoucher.Size = New System.Drawing.Size(416, 21)
            Me.cboDescuentoVoucher.TabIndex = 2
            '
            'cboDescuentoTKT
            '
            Me.cboDescuentoTKT.Location = New System.Drawing.Point(120, 16)
            Me.cboDescuentoTKT.Name = "cboDescuentoTKT"
            Me.cboDescuentoTKT.Size = New System.Drawing.Size(416, 21)
            Me.cboDescuentoTKT.TabIndex = 1
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(16, 46)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(104, 23)
            Me.Label4.TabIndex = 1
            Me.Label4.Text = "Descuento Voucher"
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(16, 16)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(88, 23)
            Me.Label3.TabIndex = 0
            Me.Label3.Text = "Descuento TKT"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.cboDescuentoAlimentacion)
            Me.GroupBox3.Controls.Add(Me.Label7)
            Me.GroupBox3.Controls.Add(Me.cboIvaAlimentacion)
            Me.GroupBox3.Controls.Add(Me.Label5)
            Me.GroupBox3.Controls.Add(Me.cboAlimentacion)
            Me.GroupBox3.Controls.Add(Me.Label6)
            Me.GroupBox3.Location = New System.Drawing.Point(2, 208)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(552, 112)
            Me.GroupBox3.TabIndex = 3
            Me.GroupBox3.TabStop = False
            '
            'cboDescuentoAlimentacion
            '
            Me.cboDescuentoAlimentacion.Location = New System.Drawing.Point(120, 70)
            Me.cboDescuentoAlimentacion.Name = "cboDescuentoAlimentacion"
            Me.cboDescuentoAlimentacion.Size = New System.Drawing.Size(416, 21)
            Me.cboDescuentoAlimentacion.TabIndex = 7
            '
            'Label7
            '
            Me.Label7.Location = New System.Drawing.Point(16, 73)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(64, 23)
            Me.Label7.TabIndex = 5
            Me.Label7.Text = "Descuento"
            '
            'cboIvaAlimentacion
            '
            Me.cboIvaAlimentacion.Location = New System.Drawing.Point(120, 43)
            Me.cboIvaAlimentacion.Name = "cboIvaAlimentacion"
            Me.cboIvaAlimentacion.Size = New System.Drawing.Size(416, 21)
            Me.cboIvaAlimentacion.TabIndex = 6
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(16, 46)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(48, 23)
            Me.Label5.TabIndex = 3
            Me.Label5.Text = "IVA"
            '
            'cboAlimentacion
            '
            Me.cboAlimentacion.Location = New System.Drawing.Point(120, 16)
            Me.cboAlimentacion.Name = "cboAlimentacion"
            Me.cboAlimentacion.Size = New System.Drawing.Size(416, 21)
            Me.cboAlimentacion.TabIndex = 5
            '
            'Label6
            '
            Me.Label6.Location = New System.Drawing.Point(16, 19)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(88, 23)
            Me.Label6.TabIndex = 1
            Me.Label6.Text = "Alimentación"
            '
            'cmdAceptar
            '
            Me.cmdAceptar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdAceptar.Location = New System.Drawing.Point(463, 335)
            Me.cmdAceptar.Name = "cmdAceptar"
            Me.cmdAceptar.Size = New System.Drawing.Size(75, 23)
            Me.cmdAceptar.TabIndex = 8
            Me.cmdAceptar.Text = "Aceptar"
            '
            'frmEPMExcelConfig
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(557, 361)
            Me.Controls.Add(Me.cmdAceptar)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmEPMExcelConfig"
            Me.Text = "Configuración archivo EPM"
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.Controls.SetChildIndex(Me.cmdAceptar, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox3.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmEPMExcelConfig_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            Dim dsSubProduct As DataSet
            Dim dsSubProduct1 As DataSet
            Dim dsSubProduct2 As DataSet
            Dim dsSubProduct3 As DataSet
            Dim dsSubProduct4 As DataSet

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSubProducto"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intType", DbType.Int32, 0, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsSubProduct = objDatabase.Dataset
                dsSubProduct1 = objDatabase.Dataset.Copy
                dsSubProduct2 = objDatabase.Dataset.Copy
                dsSubProduct3 = objDatabase.Dataset.Copy
                dsSubProduct4 = objDatabase.Dataset.Copy

                Me.cboDescuentoTKT.DataSource = dsSubProduct.Tables(0)
                Me.cboDescuentoTKT.DisplayMember = "Description"
                Me.cboDescuentoTKT.ValueMember = "ID"

                Me.cboDescuentoVoucher.DataSource = dsSubProduct1.Tables(0)
                Me.cboDescuentoVoucher.DisplayMember = "Description"
                Me.cboDescuentoVoucher.ValueMember = "ID"

                RemoveHandler cboSeguro.SelectedIndexChanged, AddressOf cboSeguro_SelectedIndexChanged

                Me.cboSeguro.DataSource = dsSubProduct2.Tables(0)
                Me.cboSeguro.DisplayMember = "Description"
                Me.cboSeguro.ValueMember = "ID"

                RemoveHandler cboAlimentacion.SelectedIndexChanged, AddressOf cboAlimentacion_SelectedIndexChanged

                Me.cboAlimentacion.DataSource = dsSubProduct3.Tables(0)
                Me.cboAlimentacion.DisplayMember = "Description"
                Me.cboAlimentacion.ValueMember = "ID"

                Me.cboDescuentoAlimentacion.DataSource = dsSubProduct4.Tables(0)
                Me.cboDescuentoAlimentacion.DisplayMember = "Description"
                Me.cboDescuentoAlimentacion.ValueMember = "ID"

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing
            dsSubProduct = Nothing
            dsSubProduct1 = Nothing
            dsSubProduct2 = Nothing
            dsSubProduct3 = Nothing
            dsSubProduct4 = Nothing

            '''''''''''''''''''''''''''''''''''''''''''''''
            Dim objDatabase7 As New DataBaseCompV2.clsDbOperation
            objDatabase7.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase7.SPName = "sp_GetTax"

            objParameters = New Collection
            objDatabase7.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intSubProductId", DbType.Int32, 0, ParameterDirection.Input)

            If objDatabase7.ExecuteSP(objParameters) Then

                Dim dstt As DataSet
                Dim dstt1 As DataSet

                dstt = objDatabase7.Dataset
                dstt1 = objDatabase7.Dataset.Copy

                Me.cboIvaAlimentacion.DataSource = dstt.Tables(0)
                Me.cboIvaAlimentacion.DisplayMember = "Nombre"
                Me.cboIvaAlimentacion.ValueMember = "ID"

                Me.cboIvaSeguro.DataSource = dstt1.Tables(0)
                Me.cboIvaSeguro.DisplayMember = "Nombre"
                Me.cboIvaSeguro.ValueMember = "ID"


            Else

                Throw New System.Exception(objDatabase7.ErrorNumber.ToString + _
                    " " + objDatabase7.ErrorDescription)

            End If
            ''''''''''''''''''''''''''''''''''''''''''''''''''



            ' load de ConfigEPM
            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase1.SPName = "sp_GetConfigEPM"

            objParameters = New Collection
            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            AddParameter("@intAgencyId", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intDescuentoTKT", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter("@intDescuentoVoucher", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter("@intSeguro", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter("@intIvaSeguro", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter("@intAlimentacion", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter("@intIvaAlimentacion", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter("@intDescuentoAlimentacion", DbType.Int32, 0, ParameterDirection.InputOutput)

            If objDatabase1.ExecuteSP(objParameters) Then

                Me.cboDescuentoTKT.SelectedValue = objParameters.Item(2).Value
                Me.cboDescuentoVoucher.SelectedValue = objParameters.Item(3).Value
                Me.cboSeguro.SelectedValue = objParameters.Item(4).Value
                Me.cboAlimentacion.SelectedValue = objParameters.Item(6).Value
                Me.cboDescuentoAlimentacion.SelectedValue = objParameters.Item(8).Value
                Me.cboIvaSeguro.SelectedValue = objParameters.Item(5).Value
                Me.cboIvaAlimentacion.SelectedValue = objParameters.Item(7).Value

                AddHandler cboSeguro.SelectedIndexChanged, AddressOf cboSeguro_SelectedIndexChanged
                AddHandler cboAlimentacion.SelectedIndexChanged, AddressOf cboAlimentacion_SelectedIndexChanged

            Else

                Throw New System.Exception(objDatabase1.ErrorNumber.ToString + _
                    " " + objDatabase1.ErrorDescription)

            End If

        End Sub

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

            ' guardar
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ConfigEPMSave"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            AddParameter("@intAgencyId", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intDescuentoTKT", DbType.Int32, Me.cboDescuentoTKT.SelectedValue, ParameterDirection.Input)
            AddParameter("@intDescuentoVoucher", DbType.Int32, Me.cboDescuentoVoucher.SelectedValue, ParameterDirection.Input)
            AddParameter("@intSeguro", DbType.Int32, Me.cboSeguro.SelectedValue, ParameterDirection.Input)
            AddParameter("@intIvaSeguro", DbType.Int32, Me.cboIvaSeguro.SelectedValue, ParameterDirection.Input)
            AddParameter("@intAlimentacion", DbType.Int32, Me.cboAlimentacion.SelectedValue, ParameterDirection.Input)
            AddParameter("@intIvaAlimentacion", DbType.Int32, Me.cboIvaAlimentacion.SelectedValue, ParameterDirection.Input)
            AddParameter("@intDescuentoAlimentacion", DbType.Int32, Me.cboDescuentoAlimentacion.SelectedValue, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Me.Close()

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If

        End Sub

        Private Sub cboAlimentacion_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboAlimentacion.SelectedIndexChanged

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetTax"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intSubProductId", DbType.Int32, Me.cboAlimentacion.SelectedValue, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Me.cboIvaAlimentacion.DataSource = objDatabase.Dataset.Tables(0)
                Me.cboIvaAlimentacion.DisplayMember = "Nombre"
                Me.cboIvaAlimentacion.ValueMember = "ID"

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If

        End Sub

        Private Sub cboSeguro_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboSeguro.SelectedIndexChanged

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetTax"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intSubProductId", DbType.Int32, Me.cboSeguro.SelectedValue, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Me.cboIvaSeguro.DataSource = objDatabase.Dataset.Tables(0)
                Me.cboIvaSeguro.DisplayMember = "Nombre"
                Me.cboIvaSeguro.ValueMember = "ID"

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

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

    End Class

End Namespace
