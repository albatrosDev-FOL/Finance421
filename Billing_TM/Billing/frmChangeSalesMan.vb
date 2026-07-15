Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmChangeSalesMan
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)

        Private objParameters As Collection
        Private intInvoiceId As Integer
        Private dsAuxiliar As DataSet
        Private frmPrim As frmMain
        Private mdsSpecialStock As DataSet

        Public Property InvoiceId() As Integer
            Get
                Return intInvoiceId

            End Get
            Set(ByVal Value As Integer)
                intInvoiceId = Value
            End Set
        End Property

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
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdCancelar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents txtNumberA As System.Windows.Forms.TextBox
        Friend WithEvents txtFormA As System.Windows.Forms.TextBox
        Friend WithEvents txtSupplierA As System.Windows.Forms.TextBox
        Friend WithEvents lblNumberA As System.Windows.Forms.Label
        Friend WithEvents cmdCarga As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents chkBuscaTkt As System.Windows.Forms.CheckBox
        Friend WithEvents txtFactura As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents lblCliente As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents lblValor As System.Windows.Forms.Label
        Friend WithEvents lblVendedor As System.Windows.Forms.Label
        Friend WithEvents lblTiqueteador As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents chkTkt As System.Windows.Forms.CheckBox
        Friend WithEvents chkVende As System.Windows.Forms.CheckBox
        Friend WithEvents cboVendedor As System.Windows.Forms.ComboBox
        Friend WithEvents cboTktador As System.Windows.Forms.ComboBox
        Friend WithEvents cboPromocion As System.Windows.Forms.ComboBox
        Friend WithEvents chkPromocion As System.Windows.Forms.CheckBox
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents lblPromocion As System.Windows.Forms.Label
        Friend WithEvents grpPromocion As System.Windows.Forms.GroupBox
        Friend WithEvents grpOption As System.Windows.Forms.GroupBox
        Friend WithEvents RadioButton1 As System.Windows.Forms.RadioButton
        Friend WithEvents RadioButton2 As System.Windows.Forms.RadioButton
        Friend WithEvents grpActual As System.Windows.Forms.GroupBox
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents chkSin As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChangeSalesMan))
        Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdCancelar = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chkBuscaTkt = New System.Windows.Forms.CheckBox()
        Me.txtFactura = New System.Windows.Forms.TextBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.cmdCarga = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtNumberA = New System.Windows.Forms.TextBox()
        Me.txtFormA = New System.Windows.Forms.TextBox()
        Me.txtSupplierA = New System.Windows.Forms.TextBox()
        Me.lblNumberA = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.lblCliente = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.lblValor = New IntegraMenuUserC.uscLabel()
        Me.lblVendedor = New IntegraMenuUserC.uscLabel()
        Me.lblTiqueteador = New IntegraMenuUserC.uscLabel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.chkVende = New System.Windows.Forms.CheckBox()
        Me.cboVendedor = New System.Windows.Forms.ComboBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.chkTkt = New System.Windows.Forms.CheckBox()
        Me.cboTktador = New System.Windows.Forms.ComboBox()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.grpPromocion = New System.Windows.Forms.GroupBox()
        Me.chkSin = New System.Windows.Forms.CheckBox()
        Me.chkPromocion = New System.Windows.Forms.CheckBox()
        Me.cboPromocion = New System.Windows.Forms.ComboBox()
        Me.lblPromocion = New IntegraMenuUserC.uscLabel()
        Me.grpOption = New System.Windows.Forms.GroupBox()
        Me.RadioButton2 = New System.Windows.Forms.RadioButton()
        Me.RadioButton1 = New System.Windows.Forms.RadioButton()
        Me.grpActual = New System.Windows.Forms.GroupBox()
        Me.Label7 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox1.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.GroupBox3.SuspendLayout
        Me.grpPromocion.SuspendLayout
        Me.grpOption.SuspendLayout
        Me.grpActual.SuspendLayout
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
        'cmdAceptar
        '
        Me.cmdAceptar.Location = New System.Drawing.Point(319, 523)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(75, 21)
        Me.cmdAceptar.TabIndex = 2
        Me.cmdAceptar.Text = "Aceptar"
        '
        'cmdCancelar
        '
        Me.cmdCancelar.Location = New System.Drawing.Point(400, 523)
        Me.cmdCancelar.Name = "cmdCancelar"
        Me.cmdCancelar.Size = New System.Drawing.Size(75, 21)
        Me.cmdCancelar.TabIndex = 3
        Me.cmdCancelar.Text = "Cancelar"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkBuscaTkt)
        Me.GroupBox1.Controls.Add(Me.txtFactura)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.cmdCarga)
        Me.GroupBox1.Controls.Add(Me.txtNumberA)
        Me.GroupBox1.Controls.Add(Me.txtFormA)
        Me.GroupBox1.Controls.Add(Me.txtSupplierA)
        Me.GroupBox1.Controls.Add(Me.lblNumberA)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 109)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(488, 89)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Selección Factura o Tiquete"
        '
        'chkBuscaTkt
        '
        Me.chkBuscaTkt.Location = New System.Drawing.Point(360, 22)
        Me.chkBuscaTkt.Name = "chkBuscaTkt"
        Me.chkBuscaTkt.Size = New System.Drawing.Size(120, 22)
        Me.chkBuscaTkt.TabIndex = 63
        Me.chkBuscaTkt.Text = "Buscar por tiquete"
        '
        'txtFactura
        '
        Me.txtFactura.Enabled = false
        Me.txtFactura.Location = New System.Drawing.Point(96, 22)
        Me.txtFactura.Name = "txtFactura"
        Me.txtFactura.Size = New System.Drawing.Size(100, 20)
        Me.txtFactura.TabIndex = 62
        '
        'Label2
        '
        Me.Label2.Location = New System.Drawing.Point(24, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(64, 15)
        Me.Label2.TabIndex = 61
        Me.Label2.Text = "Factura No."
        '
        'cmdCarga
        '
        Me.cmdCarga.Enabled = false
        Me.cmdCarga.Location = New System.Drawing.Point(360, 52)
        Me.cmdCarga.Name = "cmdCarga"
        Me.cmdCarga.Size = New System.Drawing.Size(112, 21)
        Me.cmdCarga.TabIndex = 57
        Me.cmdCarga.Text = "Buscar"
        '
        'txtNumberA
        '
        Me.txtNumberA.Enabled = false
        Me.txtNumberA.Location = New System.Drawing.Point(184, 52)
        Me.txtNumberA.MaxLength = 6
        Me.txtNumberA.Name = "txtNumberA"
        Me.txtNumberA.Size = New System.Drawing.Size(104, 20)
        Me.txtNumberA.TabIndex = 54
        '
        'txtFormA
        '
        Me.txtFormA.Enabled = false
        Me.txtFormA.Location = New System.Drawing.Point(136, 52)
        Me.txtFormA.MaxLength = 4
        Me.txtFormA.Name = "txtFormA"
        Me.txtFormA.Size = New System.Drawing.Size(48, 20)
        Me.txtFormA.TabIndex = 53
        '
        'txtSupplierA
        '
        Me.txtSupplierA.Enabled = false
        Me.txtSupplierA.Location = New System.Drawing.Point(96, 52)
        Me.txtSupplierA.MaxLength = 3
        Me.txtSupplierA.Name = "txtSupplierA"
        Me.txtSupplierA.Size = New System.Drawing.Size(40, 20)
        Me.txtSupplierA.TabIndex = 50
        '
        'lblNumberA
        '
        Me.lblNumberA.Location = New System.Drawing.Point(24, 52)
        Me.lblNumberA.Name = "lblNumberA"
        Me.lblNumberA.Size = New System.Drawing.Size(64, 21)
        Me.lblNumberA.TabIndex = 56
        Me.lblNumberA.Text = "Tiquete No."
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(16, 22)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(42, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Cliente:"
        '
        'lblCliente
        '
        Me.lblCliente.AutoSize = true
        Me.lblCliente.Location = New System.Drawing.Point(89, 22)
        Me.lblCliente.Name = "lblCliente"
        Me.lblCliente.Size = New System.Drawing.Size(0, 13)
        Me.lblCliente.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(344, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(34, 13)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Valor:"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(16, 45)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(53, 13)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Vendedor"
        '
        'Label5
        '
        Me.Label5.Location = New System.Drawing.Point(16, 67)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(72, 15)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Tiqueteador"
        '
        'lblValor
        '
        Me.lblValor.AutoSize = true
        Me.lblValor.Location = New System.Drawing.Point(408, 22)
        Me.lblValor.Name = "lblValor"
        Me.lblValor.Size = New System.Drawing.Size(0, 13)
        Me.lblValor.TabIndex = 10
        '
        'lblVendedor
        '
        Me.lblVendedor.AutoSize = true
        Me.lblVendedor.Location = New System.Drawing.Point(105, 45)
        Me.lblVendedor.Name = "lblVendedor"
        Me.lblVendedor.Size = New System.Drawing.Size(0, 13)
        Me.lblVendedor.TabIndex = 11
        '
        'lblTiqueteador
        '
        Me.lblTiqueteador.AutoSize = true
        Me.lblTiqueteador.Location = New System.Drawing.Point(113, 67)
        Me.lblTiqueteador.Name = "lblTiqueteador"
        Me.lblTiqueteador.Size = New System.Drawing.Size(0, 13)
        Me.lblTiqueteador.TabIndex = 12
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chkVende)
        Me.GroupBox2.Controls.Add(Me.cboVendedor)
        Me.GroupBox2.Location = New System.Drawing.Point(3, 344)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(224, 59)
        Me.GroupBox2.TabIndex = 15
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Cambiar Vendedor por"
        '
        'chkVende
        '
        Me.chkVende.Location = New System.Drawing.Point(144, 8)
        Me.chkVende.Name = "chkVende"
        Me.chkVende.Size = New System.Drawing.Size(16, 22)
        Me.chkVende.TabIndex = 16
        '
        'cboVendedor
        '
        Me.cboVendedor.Enabled = false
        Me.cboVendedor.Location = New System.Drawing.Point(16, 30)
        Me.cboVendedor.Name = "cboVendedor"
        Me.cboVendedor.Size = New System.Drawing.Size(184, 21)
        Me.cboVendedor.TabIndex = 15
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.chkTkt)
        Me.GroupBox3.Controls.Add(Me.cboTktador)
        Me.GroupBox3.Location = New System.Drawing.Point(233, 344)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(250, 59)
        Me.GroupBox3.TabIndex = 16
        Me.GroupBox3.TabStop = false
        Me.GroupBox3.Text = "Cambiar Tiqueteador por"
        '
        'chkTkt
        '
        Me.chkTkt.Location = New System.Drawing.Point(184, 7)
        Me.chkTkt.Name = "chkTkt"
        Me.chkTkt.Size = New System.Drawing.Size(16, 22)
        Me.chkTkt.TabIndex = 15
        '
        'cboTktador
        '
        Me.cboTktador.Enabled = false
        Me.cboTktador.Location = New System.Drawing.Point(16, 30)
        Me.cboTktador.Name = "cboTktador"
        Me.cboTktador.Size = New System.Drawing.Size(192, 21)
        Me.cboTktador.TabIndex = 14
        '
        'Label6
        '
        Me.Label6.Location = New System.Drawing.Point(16, 89)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(64, 15)
        Me.Label6.TabIndex = 17
        Me.Label6.Text = "Promoción"
        '
        'grpPromocion
        '
        Me.grpPromocion.Controls.Add(Me.chkSin)
        Me.grpPromocion.Controls.Add(Me.chkPromocion)
        Me.grpPromocion.Controls.Add(Me.cboPromocion)
        Me.grpPromocion.Location = New System.Drawing.Point(3, 411)
        Me.grpPromocion.Name = "grpPromocion"
        Me.grpPromocion.Size = New System.Drawing.Size(224, 89)
        Me.grpPromocion.TabIndex = 18
        Me.grpPromocion.TabStop = false
        Me.grpPromocion.Text = "Cambiar Promoción por"
        '
        'chkSin
        '
        Me.chkSin.Location = New System.Drawing.Point(16, 59)
        Me.chkSin.Name = "chkSin"
        Me.chkSin.Size = New System.Drawing.Size(128, 22)
        Me.chkSin.TabIndex = 2
        Me.chkSin.Text = "Sin Promocion"
        '
        'chkPromocion
        '
        Me.chkPromocion.Location = New System.Drawing.Point(144, 11)
        Me.chkPromocion.Name = "chkPromocion"
        Me.chkPromocion.Size = New System.Drawing.Size(16, 15)
        Me.chkPromocion.TabIndex = 1
        '
        'cboPromocion
        '
        Me.cboPromocion.Location = New System.Drawing.Point(16, 30)
        Me.cboPromocion.Name = "cboPromocion"
        Me.cboPromocion.Size = New System.Drawing.Size(184, 21)
        Me.cboPromocion.TabIndex = 0
        '
        'lblPromocion
        '
        Me.lblPromocion.AutoSize = true
        Me.lblPromocion.Location = New System.Drawing.Point(113, 89)
        Me.lblPromocion.Name = "lblPromocion"
        Me.lblPromocion.Size = New System.Drawing.Size(0, 13)
        Me.lblPromocion.TabIndex = 19
        '
        'grpOption
        '
        Me.grpOption.Controls.Add(Me.RadioButton2)
        Me.grpOption.Controls.Add(Me.RadioButton1)
        Me.grpOption.Location = New System.Drawing.Point(3, 57)
        Me.grpOption.Name = "grpOption"
        Me.grpOption.Size = New System.Drawing.Size(488, 52)
        Me.grpOption.TabIndex = 20
        Me.grpOption.TabStop = false
        Me.grpOption.Text = "Seleccione el dato a Modificar"
        '
        'RadioButton2
        '
        Me.RadioButton2.Location = New System.Drawing.Point(216, 22)
        Me.RadioButton2.Name = "RadioButton2"
        Me.RadioButton2.Size = New System.Drawing.Size(160, 15)
        Me.RadioButton2.TabIndex = 1
        Me.RadioButton2.Text = "Promocion en tiquete"
        '
        'RadioButton1
        '
        Me.RadioButton1.Location = New System.Drawing.Point(16, 22)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(160, 15)
        Me.RadioButton1.TabIndex = 0
        Me.RadioButton1.Text = "Vendedor y/o Tiqueteador"
        '
        'grpActual
        '
        Me.grpActual.AutoSize = true
        Me.grpActual.Controls.Add(Me.lblCliente)
        Me.grpActual.Controls.Add(Me.Label3)
        Me.grpActual.Controls.Add(Me.Label1)
        Me.grpActual.Controls.Add(Me.lblValor)
        Me.grpActual.Controls.Add(Me.Label4)
        Me.grpActual.Controls.Add(Me.lblVendedor)
        Me.grpActual.Controls.Add(Me.Label5)
        Me.grpActual.Controls.Add(Me.lblTiqueteador)
        Me.grpActual.Controls.Add(Me.lblPromocion)
        Me.grpActual.Controls.Add(Me.Label6)
        Me.grpActual.Location = New System.Drawing.Point(3, 205)
        Me.grpActual.Name = "grpActual"
        Me.grpActual.Size = New System.Drawing.Size(488, 120)
        Me.grpActual.TabIndex = 21
        Me.grpActual.TabStop = false
        Me.grpActual.Text = "Datos Actuales"
        '
        'Label7
        '
        Me.Label7.Location = New System.Drawing.Point(11, 322)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(100, 15)
        Me.Label7.TabIndex = 22
        Me.Label7.Text = "Datos a Cambiar"
        '
        'frmChangeSalesMan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.grpActual)
        Me.Controls.Add(Me.grpOption)
        Me.Controls.Add(Me.grpPromocion)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cmdCancelar)
        Me.Controls.Add(Me.cmdAceptar)
        Me.Name = "frmChangeSalesMan"
        Me.Size = New System.Drawing.Size(495, 547)
        Me.Controls.SetChildIndex(Me.cmdAceptar, 0)
        Me.Controls.SetChildIndex(Me.cmdCancelar, 0)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.Controls.SetChildIndex(Me.GroupBox2, 0)
        Me.Controls.SetChildIndex(Me.GroupBox3, 0)
        Me.Controls.SetChildIndex(Me.grpPromocion, 0)
        Me.Controls.SetChildIndex(Me.grpOption, 0)
        Me.Controls.SetChildIndex(Me.grpActual, 0)
        Me.Controls.SetChildIndex(Me.Label7, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox3.ResumeLayout(false)
        Me.grpPromocion.ResumeLayout(false)
        Me.grpOption.ResumeLayout(false)
        Me.grpActual.ResumeLayout(false)
        Me.grpActual.PerformLayout
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

#End Region

        Private Sub SubfrmChangeSalesMan_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'frmPrim = Me.ParentForm

            Me.InvoiceId = 0

            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase1.SPName = "sp_GetEmployee"

            objParameters = New Collection
            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intAgency", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@EmployeeTypeId", DbType.Int32, 1, ParameterDirection.Input)

            Dim dsV As DataSet

            If objDatabase1.ExecuteSP(objParameters) Then

                dsV = objDatabase1.Dataset
                Me.cboVendedor.DataSource = dsV.Tables(0)
                Me.cboVendedor.DisplayMember = "nombre"
                Me.cboVendedor.ValueMember = "Id"
            Else
                Throw New System.Exception(objDatabase1.ErrorNumber.ToString + _
                    " " + objDatabase1.ErrorDescription)
            End If

            '''''''''''''''''''''''

            Dim objDatabase2 As New DataBaseCompV2.clsDbOperation
            objDatabase2.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase2.SPName = "sp_GetEmployee"

            objParameters = New Collection
            objDatabase2.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intAgency", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@EmployeeTypeId", DbType.Int32, 2, ParameterDirection.Input)

            Dim dsT As DataSet

            If objDatabase2.ExecuteSP(objParameters) Then

                dsT = objDatabase2.Dataset
                Me.cboTktador.DataSource = dsT.Tables(0)
                Me.cboTktador.DisplayMember = "nombre"
                Me.cboTktador.ValueMember = "Id"
            Else
                Throw New System.Exception(objDatabase2.ErrorNumber.ToString + _
                    " " + objDatabase2.ErrorDescription)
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

        Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
            RaiseEvent Desechar(Me.tagID)
            Me.Dispose()
        End Sub

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click
            If Me.InvoiceId > 0 Then
                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                Dim objAuditoria As LogAuditoria.clsLog
                Dim strMensaje As String

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_SetSalesMan"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                Dim intVende As Integer
                intVende = 0
                If Me.chkVende.Checked Then
                    intVende = Me.cboVendedor.SelectedValue
                End If

                Dim intTKT As Integer
                intTKT = 0
                If Me.chkTkt.Checked Then
                    intTKT = Me.cboTktador.SelectedValue
                End If

                Dim intPromocion As Integer
                intPromocion = 0
                If Me.chkPromocion.Checked Then
                    intPromocion = Me.cboPromocion.SelectedValue
                End If
                If Me.chkSin.Checked Then
                    intPromocion = -1
                End If

                Dim intOKd As Integer
                intOKd = 0

                AddParameter("@intVende", DbType.Int32, intVende, ParameterDirection.Input)
                AddParameter("@intTKT", DbType.Int32, intTKT, ParameterDirection.Input)
                AddParameter("@intInvoiceId", DbType.Int32, Me.InvoiceId, ParameterDirection.Input)
                AddParameter("@intOK", DbType.Int32, intOKd, ParameterDirection.InputOutput)
                AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
                AddParameter("@intPromocion", DbType.Int32, intPromocion, ParameterDirection.Input)
                AddParameter("@intSerie", DbType.String, Me.txtFormA.Text, ParameterDirection.Input)
                AddParameter("@intnumero", DbType.String, Me.txtNumberA.Text, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then
                    If objParameters.Item(4).Value() = 0 Then

                        objAuditoria = New LogAuditoria.clsLog

                        strMensaje = Me.txtFactura.Text

                        If Me.chkVende.Checked = True Then
                            strMensaje = strMensaje + " Vdor:" + Me.cboVendedor.Text
                        End If

                        If Me.chkTkt.Checked = True Then
                            strMensaje = strMensaje + " Tktador:" + Me.cboTktador.Text
                        End If

                        If Me.chkPromocion.Checked = True Then
                            strMensaje = strMensaje + " Promoción:" + Me.cboPromocion.Text
                        End If

                        objAuditoria.DocumentValue = strMensaje
                        objAuditoria.TypeCode = 194

                        objAuditoria.User = gstrUsuario

                        objAuditoria.UdlFileName = gstrBackOfficeUDLName
                        objAuditoria.Save()

                        MsgBox("Proceso terminado", MsgBoxStyle.Information, "Ventas")
                        ClearForm()
                    Else
                        MsgBox("Error, Revise que la comisión no este liquidada", MsgBoxStyle.Information)
                    End If
                Else
                    MsgBox("Error " & _
                          objDatabase.ErrorNumber.ToString & _
                          objDatabase.ErrorDescription)
                End If
            Else
                MsgBox("No seleccionó factura para cambio de vendedor")
            End If
        End Sub

        Private Sub cmdCarga_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCarga.Click
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetFactura"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            Dim intTipoBusca As Integer
            intTipoBusca = 0
            If Me.chkBuscaTkt.Checked Then
                intTipoBusca = 1
            End If

            Dim decValue As Decimal
            decValue = 0

            AddParameter("@strIATACode", DbType.String, Me.txtSupplierA.Text, ParameterDirection.Input)
            AddParameter("@strSerie", DbType.String, Me.txtFormA.Text, ParameterDirection.Input)
            AddParameter("@strNumero", DbType.String, Me.txtNumberA.Text, ParameterDirection.Input)
            AddParameter("@strFactura", DbType.String, Me.txtFactura.Text, ParameterDirection.Input)
            AddParameter("@intTipoBusca", DbType.Int32, intTipoBusca, ParameterDirection.Input)
            AddParameter("@intTravelAgyBranch", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@strCliente", DbType.String, _
                        "                                             ", _
                        ParameterDirection.InputOutput)
            AddParameter("@strVendedor", DbType.String, _
                        "                                             ", _
                        ParameterDirection.InputOutput)
            AddParameter("@strTiqueteador", DbType.String, _
                  "                                             ", _
                  ParameterDirection.InputOutput)
            AddParameter("@intInvoiceId", DbType.Int32, 0, ParameterDirection.InputOutput)
            'AddParameter("@decValor", DbType.Decimal, 0, ParameterDirection.InputOutput)
            AddParameter("@decValor", DbType.Decimal, decValue, ParameterDirection.InputOutput)
            AddParameter("@strPromocion", DbType.String, _
                        "                                           ", ParameterDirection.InputOutput)
            AddParameter("@intSuppliersId", DbType.Int32, 0, ParameterDirection.InputOutput)
            objParameters.Item(11).Precision = 18  ' ojo con el numero
            objParameters.Item(11).Scale = 2
            AddParameter("@strFactura1", DbType.String, Space(50), ParameterDirection.InputOutput)


            If objDatabase.ExecuteSP(objParameters) Then
                If objParameters.Item(11).Value() >= 0 Then
                    Me.lblCliente.Text = objParameters.Item(7).Value()
                    Me.lblVendedor.Text = objParameters.Item(8).Value()
                    Me.lblTiqueteador.Text = objParameters.Item(9).Value()
                    Me.lblValor.Text = Str(objParameters.Item(11).Value())
                    Me.lblValor.Text = Format(CDec(Me.lblValor.Text), "###,###,###.00")
                    Me.InvoiceId = objParameters.Item(10).Value()

                    Me.lblPromocion.Text = objParameters.Item(12).Value()
                    '' guarda el Id del Tkt
                    Me.lblPromocion.Tag = objParameters.Item(13).Value()
                    Me.txtFactura.Text = objParameters.Item(14).Value()
                    'If lblPromocion.Text <> "  " Then
                    grpPromocion.Visible = True
                    chkPromocion.Visible = True
                    cboPromocion.Visible = True
                    cboPromocion.Enabled = False
                    chkPromocion.Enabled = True
                    LoadSpecialStock()
                    'Else
                    '''grpPromocion.Enabled = False
                    'End If
                Else
                    MsgBox("Factura no encontrada, Reintente")
                    Me.InvoiceId = 0
                End If
            Else
                MsgBox("Error " & _
                  objDatabase.ErrorNumber.ToString & _
                    objDatabase.ErrorDescription)
            End If
        End Sub

        Private Function ClearForm()
            txtSupplierA.Text = ""
            txtFormA.Text = ""
            txtNumberA.Text = ""
            lblCliente.Text = ""
            lblVendedor.Text = ""
            lblTiqueteador.Text = ""
            lblValor.Text = ""
            Me.InvoiceId = 0
            lblPromocion.Text = ""
            lblPromocion.Tag = 0
            chkPromocion.Enabled = False
            cboPromocion.Enabled = False
        End Function

        Private Function LoadSpecialStock()
            Dim oSpecialStock As New StockSpecial.clsStockSpecial
            oSpecialStock.UdlFileName = gstrBackOfficeUDLName
            oSpecialStock.SupplierID = 0
            oSpecialStock.TravelAgencyID = gintTravelAgencyID

            mdsSpecialStock = oSpecialStock.List

            Dim dvSpecialStock As DataView
            Dim drPromocion As DataRow

            drPromocion = mdsSpecialStock.Tables(0).NewRow()

            drPromocion.Item("Name") = "Sin Promocion"
            drPromocion.Item("ID") = -1
            mdsSpecialStock.Tables(0).Rows.Add(drPromocion)

            If Not IsNothing(mdsSpecialStock) Then

                dvSpecialStock = New DataView(mdsSpecialStock.Tables(0), "SupplierID=" & Me.lblPromocion.Tag, "", DataViewRowState.CurrentRows)
                cboPromocion.DataSource = dvSpecialStock
                cboPromocion.DisplayMember = "Name"
                cboPromocion.ValueMember = "ID"
            End If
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
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True    'eliminar

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub chkBuscaTkt_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkBuscaTkt.CheckedChanged
            If chkBuscaTkt.Checked Then
                Me.txtSupplierA.Enabled = True
                Me.txtFormA.Enabled = True
                Me.txtNumberA.Enabled = True
            Else
                Me.txtSupplierA.Enabled = False
                Me.txtFormA.Enabled = False
                Me.txtNumberA.Enabled = False
            End If
        End Sub

        Private Sub chkVende_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkVende.CheckedChanged
            If Me.chkVende.Checked Then
                Me.cboVendedor.Enabled = True
            Else
                Me.cboVendedor.Enabled = False
            End If
        End Sub

        Private Sub chkTkt_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkTkt.CheckedChanged
            If Me.chkTkt.Checked Then
                Me.cboTktador.Enabled = True
            Else
                Me.cboTktador.Enabled = False
            End If
        End Sub

        Private Sub chkPromocion_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkPromocion.CheckedChanged
            If chkPromocion.Checked = True Then
                ''If lblPromocion.Text <> "  " Then
                chkPromocion.Checked = True
                cboPromocion.Enabled = True
                chkPromocion.Enabled = True
                cboPromocion.Enabled = True
                chkSin.Checked = False
                ''Else
                ''    MessageBox.Show("El tiquete no tiene ninguna Promoción Asignada, Por Favor Verifique", "Modificación Promociones", MessageBoxButtons.OK)
                ''    chkPromocion.Checked = False
                ''    cboPromocion.Enabled = False
                ''End If
            Else
                cboPromocion.Enabled = False
                chkPromocion.Checked = False
                chkSin.Checked = True
                'chkPromocion.Enabled = False
            End If
        End Sub

        Private Sub RadioButton2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton2.CheckedChanged
            txtFactura.Enabled = False
            chkBuscaTkt.Checked = True
            txtSupplierA.Text = ""
            txtFormA.Text = ""
            txtNumberA.Text = ""
            txtFactura.Text = ""
            cmdCarga.Enabled = True
            'grpPromocion.Enabled = True
            'chkPromocion.Enabled = True
            'cboPromocion.Enabled = True
        End Sub

        Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton1.CheckedChanged
            txtFactura.Enabled = True
            chkBuscaTkt.Checked = False
            txtSupplierA.Text = ""
            txtFormA.Text = ""
            txtNumberA.Text = ""
            txtFactura.Text = ""
            cmdCarga.Enabled = True
        End Sub

        Private Sub chkSin_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkSin.CheckedChanged
            If chkSin.Checked = True Then
                chkSin.Checked = True
                chkPromocion.Checked = False
            Else
                chkSin.Checked = False
                chkPromocion.Checked = True
            End If
        End Sub

        Private Sub txtSupplierA_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSupplierA.TextChanged
            If Len(txtSupplierA.Text) = 3 Then txtFormA.Focus()
        End Sub

        Private Sub txtFormA_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFormA.TextChanged
            If Len(txtFormA.Text) = 4 Then txtNumberA.Focus()
        End Sub

        Private Sub txtNumberA_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNumberA.TextChanged
            If Len(txtNumberA.Text) = 6 Then cmdCarga.Focus()
        End Sub
    End Class
End Namespace

