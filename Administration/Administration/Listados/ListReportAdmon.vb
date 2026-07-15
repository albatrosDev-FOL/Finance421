Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Administration
    Public Class frmListReportAdmon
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
        Friend WithEvents GrGeneral As System.Windows.Forms.GroupBox
        Friend WithEvents rdbtnconcepts As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnProductos As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnSubproductos As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnProductosbySupplier As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnImpuestos As System.Windows.Forms.RadioButton
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grpSupplier As System.Windows.Forms.GroupBox
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        Friend WithEvents chkOneSupplier As System.Windows.Forms.CheckBox
        Friend WithEvents lblSupplier As System.Windows.Forms.Label
        Friend WithEvents bntSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        Friend WithEvents lblNameSupplier As System.Windows.Forms.Label
        Friend WithEvents rdbtnTerceros As System.Windows.Forms.RadioButton
        Friend WithEvents chkClientes As System.Windows.Forms.CheckBox
        Friend WithEvents chkProveedores As System.Windows.Forms.CheckBox
        Friend WithEvents ChkVendedores As System.Windows.Forms.CheckBox
        Friend WithEvents chkTiqueteadores As System.Windows.Forms.CheckBox
        Friend WithEvents chkAdmon As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmListReportAdmon))
            Me.GrGeneral = New System.Windows.Forms.GroupBox()
            Me.rdbtnTerceros = New System.Windows.Forms.RadioButton()
            Me.rdbtnImpuestos = New System.Windows.Forms.RadioButton()
            Me.rdbtnProductosbySupplier = New System.Windows.Forms.RadioButton()
            Me.rdbtnSubproductos = New System.Windows.Forms.RadioButton()
            Me.rdbtnProductos = New System.Windows.Forms.RadioButton()
            Me.rdbtnconcepts = New System.Windows.Forms.RadioButton()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.grpSupplier = New System.Windows.Forms.GroupBox()
            Me.lblNameSupplier = New IntegraMenuUserC.uscLabel()
            Me.txtSupplier = New System.Windows.Forms.TextBox()
            Me.bntSearchSupplier = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblSupplier = New IntegraMenuUserC.uscLabel()
            Me.chkOneSupplier = New System.Windows.Forms.CheckBox()
            Me.chkAll = New System.Windows.Forms.CheckBox()
            Me.chkClientes = New System.Windows.Forms.CheckBox()
            Me.ChkVendedores = New System.Windows.Forms.CheckBox()
            Me.chkProveedores = New System.Windows.Forms.CheckBox()
            Me.chkTiqueteadores = New System.Windows.Forms.CheckBox()
            Me.chkAdmon = New System.Windows.Forms.CheckBox()
            Me.GrGeneral.SuspendLayout()
            Me.grpSupplier.SuspendLayout()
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
            'GrGeneral
            '
            Me.GrGeneral.Controls.Add(Me.rdbtnTerceros)
            Me.GrGeneral.Controls.Add(Me.rdbtnImpuestos)
            Me.GrGeneral.Controls.Add(Me.rdbtnProductosbySupplier)
            Me.GrGeneral.Controls.Add(Me.rdbtnSubproductos)
            Me.GrGeneral.Controls.Add(Me.rdbtnProductos)
            Me.GrGeneral.Controls.Add(Me.rdbtnconcepts)
            Me.GrGeneral.Location = New System.Drawing.Point(12, 95)
            Me.GrGeneral.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GrGeneral.Name = "GrGeneral"
            Me.GrGeneral.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GrGeneral.Size = New System.Drawing.Size(565, 143)
            Me.GrGeneral.TabIndex = 0
            Me.GrGeneral.TabStop = False
            Me.GrGeneral.Text = "Selección del reporte"
            '
            'rdbtnTerceros
            '
            Me.rdbtnTerceros.Location = New System.Drawing.Point(213, 88)
            Me.rdbtnTerceros.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.rdbtnTerceros.Name = "rdbtnTerceros"
            Me.rdbtnTerceros.Size = New System.Drawing.Size(117, 20)
            Me.rdbtnTerceros.TabIndex = 6
            Me.rdbtnTerceros.Text = "Terceros"
            '
            'rdbtnImpuestos
            '
            Me.rdbtnImpuestos.Location = New System.Drawing.Point(32, 88)
            Me.rdbtnImpuestos.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.rdbtnImpuestos.Name = "rdbtnImpuestos"
            Me.rdbtnImpuestos.Size = New System.Drawing.Size(107, 20)
            Me.rdbtnImpuestos.TabIndex = 5
            Me.rdbtnImpuestos.Text = "Impuestos"
            '
            'rdbtnProductosbySupplier
            '
            Me.rdbtnProductosbySupplier.Location = New System.Drawing.Point(213, 59)
            Me.rdbtnProductosbySupplier.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.rdbtnProductosbySupplier.Name = "rdbtnProductosbySupplier"
            Me.rdbtnProductosbySupplier.Size = New System.Drawing.Size(235, 20)
            Me.rdbtnProductosbySupplier.TabIndex = 4
            Me.rdbtnProductosbySupplier.Text = "SubProductos por Proveedor"
            '
            'rdbtnSubproductos
            '
            Me.rdbtnSubproductos.Location = New System.Drawing.Point(32, 59)
            Me.rdbtnSubproductos.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.rdbtnSubproductos.Name = "rdbtnSubproductos"
            Me.rdbtnSubproductos.Size = New System.Drawing.Size(139, 20)
            Me.rdbtnSubproductos.TabIndex = 3
            Me.rdbtnSubproductos.Text = "Sub-Productos"
            '
            'rdbtnProductos
            '
            Me.rdbtnProductos.Location = New System.Drawing.Point(213, 29)
            Me.rdbtnProductos.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.rdbtnProductos.Name = "rdbtnProductos"
            Me.rdbtnProductos.Size = New System.Drawing.Size(107, 20)
            Me.rdbtnProductos.TabIndex = 2
            Me.rdbtnProductos.Text = "Productos"
            '
            'rdbtnconcepts
            '
            Me.rdbtnconcepts.Location = New System.Drawing.Point(32, 29)
            Me.rdbtnconcepts.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.rdbtnconcepts.Name = "rdbtnconcepts"
            Me.rdbtnconcepts.Size = New System.Drawing.Size(107, 20)
            Me.rdbtnconcepts.TabIndex = 1
            Me.rdbtnconcepts.Text = "Conceptos"
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(477, 463)
            Me.btnAceptar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(100, 27)
            Me.btnAceptar.TabIndex = 13
            Me.btnAceptar.Text = "Aceptar"
            '
            'grpSupplier
            '
            Me.grpSupplier.Controls.Add(Me.lblNameSupplier)
            Me.grpSupplier.Controls.Add(Me.txtSupplier)
            Me.grpSupplier.Controls.Add(Me.bntSearchSupplier)
            Me.grpSupplier.Controls.Add(Me.lblSupplier)
            Me.grpSupplier.Controls.Add(Me.chkOneSupplier)
            Me.grpSupplier.Controls.Add(Me.chkAll)
            Me.grpSupplier.Controls.Add(Me.chkClientes)
            Me.grpSupplier.Controls.Add(Me.ChkVendedores)
            Me.grpSupplier.Controls.Add(Me.chkProveedores)
            Me.grpSupplier.Controls.Add(Me.chkTiqueteadores)
            Me.grpSupplier.Controls.Add(Me.chkAdmon)
            Me.grpSupplier.Location = New System.Drawing.Point(12, 252)
            Me.grpSupplier.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grpSupplier.Name = "grpSupplier"
            Me.grpSupplier.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grpSupplier.Size = New System.Drawing.Size(565, 203)
            Me.grpSupplier.TabIndex = 7
            Me.grpSupplier.TabStop = False
            Me.grpSupplier.Visible = False
            '
            'lblNameSupplier
            '
            Me.lblNameSupplier.Location = New System.Drawing.Point(28, 140)
            Me.lblNameSupplier.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblNameSupplier.Name = "lblNameSupplier"
            Me.lblNameSupplier.Size = New System.Drawing.Size(320, 20)
            Me.lblNameSupplier.TabIndex = 13
            Me.lblNameSupplier.Visible = False
            '
            'txtSupplier
            '
            Me.txtSupplier.Location = New System.Drawing.Point(121, 112)
            Me.txtSupplier.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtSupplier.Name = "txtSupplier"
            Me.txtSupplier.Size = New System.Drawing.Size(212, 23)
            Me.txtSupplier.TabIndex = 11
            Me.txtSupplier.Visible = False
            '
            'bntSearchSupplier
            '
            Me.bntSearchSupplier.Location = New System.Drawing.Point(343, 112)
            Me.bntSearchSupplier.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.bntSearchSupplier.Name = "bntSearchSupplier"
            Me.bntSearchSupplier.Size = New System.Drawing.Size(32, 25)
            Me.bntSearchSupplier.TabIndex = 12
            Me.bntSearchSupplier.Text = "..."
            Me.bntSearchSupplier.Visible = False
            '
            'lblSupplier
            '
            Me.lblSupplier.Location = New System.Drawing.Point(28, 112)
            Me.lblSupplier.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(85, 20)
            Me.lblSupplier.TabIndex = 10
            Me.lblSupplier.Text = "Proveedor"
            Me.lblSupplier.Visible = False
            '
            'chkOneSupplier
            '
            Me.chkOneSupplier.Location = New System.Drawing.Point(32, 85)
            Me.chkOneSupplier.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkOneSupplier.Name = "chkOneSupplier"
            Me.chkOneSupplier.Size = New System.Drawing.Size(139, 20)
            Me.chkOneSupplier.TabIndex = 9
            Me.chkOneSupplier.Text = "Un Proveedor"
            Me.chkOneSupplier.Visible = False
            '
            'chkAll
            '
            Me.chkAll.Location = New System.Drawing.Point(32, 54)
            Me.chkAll.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAll.Name = "chkAll"
            Me.chkAll.Size = New System.Drawing.Size(96, 20)
            Me.chkAll.TabIndex = 8
            Me.chkAll.Text = "Todos"
            Me.chkAll.Visible = False
            '
            'chkClientes
            '
            Me.chkClientes.Location = New System.Drawing.Point(32, 25)
            Me.chkClientes.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkClientes.Name = "chkClientes"
            Me.chkClientes.Size = New System.Drawing.Size(96, 21)
            Me.chkClientes.TabIndex = 14
            Me.chkClientes.Text = "Clientes"
            Me.chkClientes.Visible = False
            '
            'ChkVendedores
            '
            Me.ChkVendedores.Location = New System.Drawing.Point(32, 54)
            Me.ChkVendedores.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.ChkVendedores.Name = "ChkVendedores"
            Me.ChkVendedores.Size = New System.Drawing.Size(117, 20)
            Me.ChkVendedores.TabIndex = 16
            Me.ChkVendedores.Text = "Vendedores"
            Me.ChkVendedores.Visible = False
            '
            'chkProveedores
            '
            Me.chkProveedores.Location = New System.Drawing.Point(32, 85)
            Me.chkProveedores.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkProveedores.Name = "chkProveedores"
            Me.chkProveedores.Size = New System.Drawing.Size(128, 20)
            Me.chkProveedores.TabIndex = 15
            Me.chkProveedores.Text = "Proveedores"
            Me.chkProveedores.Visible = False
            '
            'chkTiqueteadores
            '
            Me.chkTiqueteadores.Location = New System.Drawing.Point(32, 112)
            Me.chkTiqueteadores.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkTiqueteadores.Name = "chkTiqueteadores"
            Me.chkTiqueteadores.Size = New System.Drawing.Size(128, 20)
            Me.chkTiqueteadores.TabIndex = 17
            Me.chkTiqueteadores.Text = "Tiqueteadores"
            Me.chkTiqueteadores.Visible = False
            '
            'chkAdmon
            '
            Me.chkAdmon.Location = New System.Drawing.Point(32, 140)
            Me.chkAdmon.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAdmon.Name = "chkAdmon"
            Me.chkAdmon.Size = New System.Drawing.Size(160, 20)
            Me.chkAdmon.TabIndex = 18
            Me.chkAdmon.Text = "Administrativos"
            Me.chkAdmon.Visible = False
            '
            'frmListReportAdmon
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.grpSupplier)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.GrGeneral)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmListReportAdmon"
            Me.Size = New System.Drawing.Size(605, 494)
            Me.Controls.SetChildIndex(Me.GrGeneral, 0)
            Me.Controls.SetChildIndex(Me.btnAceptar, 0)
            Me.Controls.SetChildIndex(Me.grpSupplier, 0)
            Me.GrGeneral.ResumeLayout(False)
            Me.grpSupplier.ResumeLayout(False)
            Me.grpSupplier.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mintSupplierID As Integer
        Dim strAgency As String
        Dim intIdSupplier As Integer
        Dim OrderList As Integer
        Dim Agency As Integer
        Dim SalesMan As Integer
        Dim Agent As Integer
        Dim CustomerType As Integer
        Dim TypeEmployee As Integer
        Dim FilterText As String

        Private Sub frmListReportAdmon_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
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
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub



        Private Sub rdbtnconcepts_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnconcepts.CheckedChanged
            If rdbtnconcepts.Checked = True Then
                rdbtnProductos.Checked = False
                rdbtnSubproductos.Checked = False
                rdbtnProductosbySupplier.Checked = False
                rdbtnImpuestos.Checked = False
                rdbtnTerceros.Checked = False
                '' Oculto para busqueda de proveedores
                grpSupplier.Visible = False
                chkAll.Visible = False
                chkOneSupplier.Visible = False
                lblSupplier.Visible = False
                txtSupplier.Visible = False
                bntSearchSupplier.Visible = False

                chkClientes.Visible = False
                chkProveedores.Visible = False
                ChkVendedores.Visible = False
                chkTiqueteadores.Visible = False
                chkAdmon.Visible = False
            End If
        End Sub

        Private Sub rdbtnProductos_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnProductos.CheckedChanged
            If rdbtnProductos.Checked = True Then
                rdbtnconcepts.Checked = False
                rdbtnSubproductos.Checked = False
                rdbtnProductosbySupplier.Checked = False
                rdbtnImpuestos.Checked = False
                rdbtnTerceros.Checked = False
                '' Oculto para busqueda de proveedores
                grpSupplier.Visible = False
                chkAll.Visible = False
                chkOneSupplier.Visible = False
                lblSupplier.Visible = False
                txtSupplier.Visible = False
                bntSearchSupplier.Visible = False
                '' oculta listado de terceros
                chkClientes.Visible = False
                chkProveedores.Visible = False
                ChkVendedores.Visible = False
                chkTiqueteadores.Visible = False
                chkAdmon.Visible = False
            End If
        End Sub

        Private Sub rdbtnSubproductos_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnSubproductos.CheckedChanged
            If rdbtnSubproductos.Checked = True Then
                rdbtnconcepts.Checked = False
                rdbtnProductos.Checked = False
                rdbtnProductosbySupplier.Checked = False
                rdbtnImpuestos.Checked = False
                rdbtnTerceros.Checked = False
                '' Oculto para busqueda de proveedores
                grpSupplier.Visible = False
                chkAll.Visible = False
                chkOneSupplier.Visible = False
                lblSupplier.Visible = False
                txtSupplier.Visible = False
                bntSearchSupplier.Visible = False
                '' oculta listado de terceros
                chkClientes.Visible = False
                chkProveedores.Visible = False
                ChkVendedores.Visible = False
                chkTiqueteadores.Visible = False
                chkAdmon.Visible = False
            End If
        End Sub

        Private Sub rdbtnProductosbySupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnProductosbySupplier.CheckedChanged
            If rdbtnProductosbySupplier.Checked = True Then
                rdbtnconcepts.Checked = False
                rdbtnProductos.Checked = False
                rdbtnSubproductos.Checked = False
                rdbtnImpuestos.Checked = False
                rdbtnTerceros.Checked = False

                '' Activo para buscar Proveedores
                grpSupplier.Visible = True
                grpSupplier.Text = "Seleccione Proveedor"
                chkAll.Visible = True
                chkOneSupplier.Visible = True
                lblSupplier.Visible = True
                txtSupplier.Visible = True
                bntSearchSupplier.Visible = True

                '' oculta listado de terceros
                chkClientes.Visible = False
                chkProveedores.Visible = False
                ChkVendedores.Visible = False
                chkTiqueteadores.Visible = False
                chkAdmon.Visible = False
            End If
        End Sub

        Private Sub rdbtnImpuestos_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnImpuestos.CheckedChanged
            If rdbtnImpuestos.Checked = True Then
                rdbtnconcepts.Checked = False
                rdbtnProductos.Checked = False
                rdbtnSubproductos.Checked = False
                rdbtnProductosbySupplier.Checked = False
                rdbtnTerceros.Checked = False
                '' Oculto para busqueda de proveedores
                grpSupplier.Visible = False
                chkAll.Visible = False
                chkOneSupplier.Visible = False
                lblSupplier.Visible = False
                txtSupplier.Visible = False
                bntSearchSupplier.Visible = False
                '' oculta listado de terceros
                chkClientes.Visible = False
                chkProveedores.Visible = False
                ChkVendedores.Visible = False
                chkTiqueteadores.Visible = False
                chkAdmon.Visible = False
            End If
        End Sub

        Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged
            If chkAll.Checked = True Then
                chkOneSupplier.Checked = False
                lblSupplier.Enabled = False
                txtSupplier.Enabled = False
                bntSearchSupplier.Enabled = False
                txtSupplier.Text = ""
                lblNameSupplier.Text = ""
            Else
                chkOneSupplier.Checked = True
                lblSupplier.Enabled = True
                txtSupplier.Enabled = True
                bntSearchSupplier.Enabled = True
            End If
        End Sub

        Private Sub chkOneSupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkOneSupplier.CheckedChanged
            If chkOneSupplier.Checked = True Then
                chkAll.Checked = False
            End If
        End Sub

        Private Sub bntSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bntSearchSupplier.Click

            Dim objSupplier As New Suppliers.clsSuppliers
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 2
            ofrmSearch.SearchName = "Buscar Proveedores"
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objSupplier = ofrmSearch.Supplier
                lblSupplier.Tag = objSupplier.ID
                txtSupplier.Text = objSupplier.ThirdParty.DocumentNumber
                lblNameSupplier.Visible = True
                lblNameSupplier.Text = Trim(objSupplier.ThirdParty.FirstName) + " " + Trim(objSupplier.ThirdParty.LastName)
            End If
            ofrmSearch = Nothing
        End Sub



        Private Sub txtSupplier_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSupplier.Leave
            Dim objSupplier As Suppliers.clsSuppliers
            objSupplier = New Suppliers.clsSuppliers
            If Len(txtSupplier.Text) > 2 Then
                Try
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = txtSupplier.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()
                        lblSupplier.Tag = objSupplier.ID
                        txtSupplier.Text = objSupplier.ThirdParty.DocumentNumber
                        lblNameSupplier.Text = Trim(objSupplier.ThirdParty.FirstName) + " " + Trim(objSupplier.ThirdParty.LastName)
                    End With
                Catch ex As Exception
                    MessageBox.Show("Proveedor No encontrado", "Listado de Subproductos por Proveedor", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If
        End Sub

        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
            If rdbtnTerceros.Checked And chkClientes.Checked = False And chkProveedores.Checked = False And ChkVendedores.Checked = False And chkTiqueteadores.Checked = False And chkAdmon.Checked = False Then
                MessageBox.Show("Por favor seleccione que Tercero desea listar", "Listado de Terceros", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                strAgency = gstrtravelAgencyName
                If rdbtnProductosbySupplier.Checked And chkOneSupplier.Checked = True And txtSupplier.Text = "" Then
                    MessageBox.Show("No ha seleccionado ningún Proveedor", "Listado Subproductos por Proveedor", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    If rdbtnProductosbySupplier.Checked = True And chkAll.Checked = False And chkOneSupplier.Checked = False Then
                        MessageBox.Show("Por favor seleccione Todos ó Un Proveedor", "Listado Subproductos por Proveedor", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Else

                        If rdbtnProductosbySupplier.Checked = True Then

                            If chkAll.Checked = True Then
                                intIdSupplier = 0
                            Else
                                intIdSupplier = lblSupplier.Tag
                            End If
                            PrintReportSubproducts(strAgency, intIdSupplier)
                        Else
                            If rdbtnTerceros.Checked = True And (chkClientes.Checked = False Or chkProveedores.Checked = False Or ChkVendedores.Checked = False Or chkTiqueteadores.Checked = False Or chkAdmon.Checked = False) Then
                                PrintReportThirdParties(Agency)
                            Else
                                PrintReport(strAgency)
                            End If
                        End If
                    End If
                End If
            End If
        End Sub



        Private Function PrintReportThirdParties(ByVal Agency As Integer)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim strTitulo As String = ""
            Try
                If chkClientes.Checked = True Then  ' Clientes
                    If OrderList = 0 Then
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptCustomerIden.rpt")
                    Else
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptCustomerAlfa.rpt")
                    End If
                    strTitulo = "Lista de Clientes"
                    rptReport.SetParameterValue("Agency", Agency)
                    rptReport.SetParameterValue("SalesManID", SalesMan)
                    rptReport.SetParameterValue("AgentID", Agent)
                    rptReport.SetParameterValue("CustomerTypeId", CustomerType)
                    rptReport.SetParameterValue("FilterText", FilterText)
                End If

                If chkProveedores.Checked = True Then ' Proveedores
                    If OrderList = 0 Then
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptSupplierIden.rpt")
                    Else
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptSupplierAlfa.rpt")
                    End If
                    rptReport.SetParameterValue("Agency", Agency)
                    strTitulo = "Lista de Proveedores"
                End If


                If ChkVendedores.Checked = True Then ' Vendedores
                    TypeEmployee = 1
                    If OrderList = 0 Then
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptEmployesIden.rpt")
                    Else
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptEmployesAlfa.rpt")
                    End If
                    rptReport.SetParameterValue("Agency", Agency)
                    rptReport.SetParameterValue("TypeEmployee", TypeEmployee)
                    strTitulo = "Lista de Vendedores"
                    'PrintReportEmployee(Agency, TypeEmployee)

                End If
                If chkTiqueteadores.Checked = True Then ' Tiqueteadores
                    TypeEmployee = 2
                    If OrderList = 0 Then
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptEmployesIden.rpt")
                    Else
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptEmployesAlfa.rpt")
                    End If
                    rptReport.SetParameterValue("Agency", Agency)
                    rptReport.SetParameterValue("TypeEmployee", TypeEmployee)
                    strTitulo = "Lista de Tiqueteadores"
                    'PrintReportEmployee(Agency, TypeEmployee)
                End If
                If chkAdmon.Checked = True Then ' Admon
                    TypeEmployee = 3
                    If OrderList = 0 Then
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptEmployesIden.rpt")
                    Else
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptEmployesAlfa.rpt")
                    End If
                    rptReport.SetParameterValue("Agency", Agency)
                    rptReport.SetParameterValue("TypeEmployee", TypeEmployee)
                    'PrintReportEmployee(Agency, TypeEmployee)
                    strTitulo = "Lista de Empleados Administrativos"
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            For Each MyTable In rptReport.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.Tittle = Me.Tittle
            objfrmReportView.Source = rptReport
            objfrmReportView.Show()
        End Function
        Private Function PrintReportEmployee(ByVal Agency As Integer, ByVal TypeEmployee As Integer)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                If OrderList = 0 Then
                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptEmployesIden.rpt")
                Else
                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptEmployesAlfa.rpt")
                End If
                rptReport.SetParameterValue("Agency", Agency)
                rptReport.SetParameterValue("TypeEmployee", TypeEmployee)

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            'Dim objfrmReportView As frmReportView
            'objfrmReportView = New frmReportView

            ' objfrmReportView.Tittle = Me.Tittle
            'objfrmReportView.Source = rptReport
            'objfrmReportView.Show()
        End Function

        Private Function PrintReport(ByVal strAgency As String)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim strTitulo As String = ""

            Try
                If rdbtnconcepts.Checked = True Then ' LIsta Conceptos
                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptListConcepts.rpt")
                    strTitulo = "Lista Conceptos"
                End If
                If rdbtnProductos.Checked = True Then ' Lista productos
                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptListProducts.rpt")
                    strTitulo = "Lista Productos"
                End If
                If rdbtnSubproductos.Checked = True Then ' Lista Subproductos
                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptSubproducts.rpt")
                    strTitulo = "Lista Subproductos"
                End If
                If rdbtnImpuestos.Checked = True Then ' Lista Impuestos
                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptListTaxes.rpt")
                    strTitulo = "Lista Impuestos"
                End If
                rptReport.SetParameterValue("strAgency", strAgency)

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            For Each MyTable In rptReport.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView

            '  objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Tittle = strTitulo
            objfrmReportView.Source = rptReport
            objfrmReportView.Show()
        End Function



        Private Function PrintReportSubproducts(ByVal strAgency As String, ByVal intIdSupplier As Integer)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Admon\rptListSubproductsbySupplier.rpt")
                rptReport.SetParameterValue("strAgency", strAgency)
                rptReport.SetParameterValue("IdSupplier", intIdSupplier)

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            For Each MyTable In rptReport.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView

            objfrmReportView.Tittle = "Lista de SubProductos por Proveedor"
            objfrmReportView.Source = rptReport
            objfrmReportView.Show()
        End Function

        Private Sub txtSupplier_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSupplier.TextChanged

        End Sub

        Private Sub rdbtnTerceros_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnTerceros.CheckedChanged

            If rdbtnTerceros.Checked = True Then

                rdbtnconcepts.Checked = False
                rdbtnProductos.Checked = False
                rdbtnSubproductos.Checked = False
                rdbtnProductosbySupplier.Checked = False
                '' Oculto para busqueda de proveedores
                grpSupplier.Visible = False
                chkAll.Visible = False
                chkOneSupplier.Visible = False
                lblSupplier.Visible = False
                txtSupplier.Visible = False
                bntSearchSupplier.Visible = False

                grpSupplier.Visible = True
                grpSupplier.Text = "Seleccione Tercero"
                chkClientes.Visible = True
                chkProveedores.Visible = True
                ChkVendedores.Visible = True
                chkTiqueteadores.Visible = True
                chkAdmon.Visible = True

            End If
        End Sub

        Private Sub chkClientes_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkClientes.CheckedChanged
            If chkClientes.Checked = True Then
                chkProveedores.Checked = False
                ChkVendedores.Checked = False
                chkTiqueteadores.Checked = False
                chkAdmon.Checked = False
                Dim frmOrderList As frmOrderListClient
                frmOrderList = New frmOrderListClient
                frmOrderList.ShowDialog()
                OrderList = frmOrderList.OrderList
                Agency = frmOrderList.Agency
                SalesMan = frmOrderList.SalesMan
                Agent = frmOrderList.Agent
                CustomerType = frmOrderList.CustomerType
                FilterText = frmOrderList.FilterText
            End If
        End Sub

        Private Sub ChkVendedores_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkVendedores.CheckedChanged
            If ChkVendedores.Checked = True Then
                chkClientes.Checked = False
                chkProveedores.Checked = False
                chkTiqueteadores.Checked = False
                chkAdmon.Checked = False

                Dim frmOrderList As frmOrderList
                frmOrderList = New frmOrderList
                frmOrderList.ShowDialog()
                'frmOrderList = Nothing
                OrderList = frmOrderList.OrderList
                Agency = frmOrderList.Agency

            End If
        End Sub

        Private Sub chkProveedores_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkProveedores.CheckedChanged
            If chkProveedores.Checked = True Then
                chkClientes.Checked = False
                ChkVendedores.Checked = False
                chkTiqueteadores.Checked = False
                chkAdmon.Checked = False

                Dim frmOrderList As frmOrderList
                frmOrderList = New frmOrderList
                frmOrderList.ShowDialog()
                'frmOrderList = Nothing
                OrderList = frmOrderList.OrderList
                Agency = frmOrderList.Agency
            End If
        End Sub

        Private Sub chkTiqueteadores_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkTiqueteadores.CheckedChanged
            If chkTiqueteadores.Checked = True Then
                chkClientes.Checked = False
                ChkVendedores.Checked = False
                chkProveedores.Checked = False
                chkAdmon.Checked = False

                Dim frmOrderList As frmOrderList
                frmOrderList = New frmOrderList
                frmOrderList.ShowDialog()
                'frmOrderList = Nothing
                OrderList = frmOrderList.OrderList
                Agency = frmOrderList.Agency
            End If

        End Sub

        Private Sub chkAdmon_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAdmon.CheckedChanged
            If chkAdmon.Checked = True Then
                chkClientes.Checked = False
                ChkVendedores.Checked = False
                chkProveedores.Checked = False
                chkTiqueteadores.Checked = False

                Dim frmOrderList As frmOrderList
                frmOrderList = New frmOrderList
                frmOrderList.ShowDialog()
                'frmOrderList = Nothing
                OrderList = frmOrderList.OrderList
                Agency = frmOrderList.Agency

            End If

        End Sub
    End Class

End Namespace
