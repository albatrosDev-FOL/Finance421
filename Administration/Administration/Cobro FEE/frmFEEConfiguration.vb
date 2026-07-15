Option Strict On
Option Explicit On 

Imports FEEConfiguration
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmFEEConfiguration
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
        Friend WithEvents cboTKTNacional As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboTKTInternacional As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboSupplierNacional As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboSupplierInternacional As System.Windows.Forms.ComboBox
        Friend WithEvents ErrorProvider1 As System.Windows.Forms.ErrorProvider
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFEEConfiguration))
        Me.cboTKTNacional = New System.Windows.Forms.ComboBox()
        Me.cboTKTInternacional = New System.Windows.Forms.ComboBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cboSupplierNacional = New System.Windows.Forms.ComboBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cboSupplierInternacional = New System.Windows.Forms.ComboBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.GroupBox1.SuspendLayout
        Me.GroupBox2.SuspendLayout
        CType(Me.ErrorProvider1,System.ComponentModel.ISupportInitialize).BeginInit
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
        'cboTKTNacional
        '
        Me.cboTKTNacional.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTKTNacional.Location = New System.Drawing.Point(234, 50)
        Me.cboTKTNacional.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboTKTNacional.Name = "cboTKTNacional"
        Me.cboTKTNacional.Size = New System.Drawing.Size(585, 34)
        Me.cboTKTNacional.TabIndex = 0
        '
        'cboTKTInternacional
        '
        Me.cboTKTInternacional.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTKTInternacional.Location = New System.Drawing.Point(234, 50)
        Me.cboTKTInternacional.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboTKTInternacional.Name = "cboTKTInternacional"
        Me.cboTKTInternacional.Size = New System.Drawing.Size(585, 34)
        Me.cboTKTInternacional.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(61, 54)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(99, 26)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Producto"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(61, 54)
        Me.Label2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(99, 26)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Producto"
        '
        'btnAceptar
        '
        Me.btnAceptar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnAceptar.Location = New System.Drawing.Point(728, 488)
        Me.btnAceptar.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.btnAceptar.Name = "btnAceptar"
        Me.btnAceptar.Size = New System.Drawing.Size(163, 46)
        Me.btnAceptar.TabIndex = 3
        Me.btnAceptar.Text = "Aceptar"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cboSupplierNacional)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.cboTKTNacional)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox1.Location = New System.Drawing.Point(7, 118)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(884, 176)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Tiquetes Nacionales"
        '
        'cboSupplierNacional
        '
        Me.cboSupplierNacional.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSupplierNacional.Location = New System.Drawing.Point(234, 102)
        Me.cboSupplierNacional.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboSupplierNacional.Name = "cboSupplierNacional"
        Me.cboSupplierNacional.Size = New System.Drawing.Size(585, 34)
        Me.cboSupplierNacional.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(61, 102)
        Me.Label3.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(112, 26)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Proveedor"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cboSupplierInternacional)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.cboTKTInternacional)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox2.Location = New System.Drawing.Point(7, 300)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox2.Size = New System.Drawing.Size(884, 176)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Tiquetes Internacionales"
        '
        'cboSupplierInternacional
        '
        Me.cboSupplierInternacional.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSupplierInternacional.Location = New System.Drawing.Point(234, 102)
        Me.cboSupplierInternacional.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboSupplierInternacional.Name = "cboSupplierInternacional"
        Me.cboSupplierInternacional.Size = New System.Drawing.Size(585, 34)
        Me.cboSupplierInternacional.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(61, 102)
        Me.Label4.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(112, 26)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Proveedor"
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'frmFEEConfiguration
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnAceptar)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmFEEConfiguration"
        Me.Size = New System.Drawing.Size(993, 638)
        Me.Controls.SetChildIndex(Me.btnAceptar, 0)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.Controls.SetChildIndex(Me.GroupBox2, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        CType(Me.ErrorProvider1,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

#End Region

        Private dssuppliers As DataSet

        Private Sub frmFEEConfiguration_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

            LoadAllSuppliers()
            LoadAllProducts()
            LoadProducts()

        End Sub

        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click

            If cboTKTNacional.SelectedValue Is Nothing Then
                ErrorProvider1.SetError(cboTKTNacional, "Debe seleccionar un item de la lista desplegable")
                Exit Sub
            End If
            If cboSupplierNacional.SelectedValue Is Nothing Then
                ErrorProvider1.SetError(cboSupplierNacional, "Debe seleccionar un item de la lista desplegable")
                Exit Sub
            End If
            If cboTKTInternacional.SelectedValue Is Nothing Then
                ErrorProvider1.SetError(cboTKTInternacional, "Debe seleccionar un item de la lista desplegable")
                Exit Sub
            End If
            If cboSupplierInternacional.SelectedValue Is Nothing Then
                ErrorProvider1.SetError(cboSupplierInternacional, "Debe seleccionar un item de la lista desplegable")
                Exit Sub
            End If

            Dim Fee As New clsFee

            With Fee
                .UdlFile = gstrBackOfficeUDLName
                If .SaveConfiguration(CInt(cboTKTNacional.SelectedValue), CInt(cboTKTInternacional.SelectedValue), gintTravelAgencyBranchID, CInt(cboSupplierNacional.SelectedValue), CInt(cboSupplierInternacional.SelectedValue)) Then
                    MsgBox("Se ha actualizado con exito.", MsgBoxStyle.Information, Me.Text)
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
                Else
                    'MsgBox("Ha ocurrido un error")
                End If
            End With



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
                    btnAceptar_Click(Nothing, Nothing)
                Case 8 'Deshacer
                Case 9 'Borrar
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub LoadAllProducts()
            Dim oProducts As New Products.clsProducts
            Dim ViewProducts As New DataView, ViewProducts2 As DataView
            oProducts.UdlFileName = gstrBackOfficeUDLName
            oProducts.TravelAgencyBranchID = gintTravelAgencyBranchID
            Try
                'ViewProducts = oProducts.List(True).Tables(0).DefaultView
                'ViewProducts.RowFilter = "ProductTypeId = 5"
                'ViewProducts.Sort = "Description ASC"
                RemoveHandler cboTKTNacional.SelectedIndexChanged, AddressOf cboTKTNacional_SelectedIndexChanged
                RemoveHandler cboTKTInternacional.SelectedIndexChanged, AddressOf cboTKTInternacional_SelectedIndexChanged

                ViewProducts = New DataView(oProducts.List(True).Tables(0), "ProductTypeId = 5", "Description ASC", DataViewRowState.CurrentRows)
                cboTKTNacional.DataSource = ViewProducts
                cboTKTNacional.DisplayMember = "Description"
                cboTKTNacional.ValueMember = "ID"

                ViewProducts2 = New DataView(oProducts.List(True).Tables(0), "ProductTypeId = 5", "Description ASC", DataViewRowState.CurrentRows)
                cboTKTInternacional.DataSource = ViewProducts2
                cboTKTInternacional.DisplayMember = "Description"
                cboTKTInternacional.ValueMember = "ID"

                AddHandler cboTKTNacional.SelectedIndexChanged, AddressOf cboTKTNacional_SelectedIndexChanged
                AddHandler cboTKTInternacional.SelectedIndexChanged, AddressOf cboTKTInternacional_SelectedIndexChanged

            Catch ex As Exception
                MessageBox.Show("Imposible cargar Productos" & vbNewLine & ex.Message, "Listado Productos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub LoadAllSuppliers()
            Const ALLSUPPLIERS As Integer = -1
            Dim oSupplier As New Suppliers.clsSuppliers
            oSupplier.UdlFileName = gstrBackOfficeUDLName
            oSupplier.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
            dssuppliers = oSupplier.List(ALLSUPPLIERS)
            oSupplier = Nothing
        End Sub

        Private Sub LoadProducts()
            Dim Fee As New clsFee

            Fee.UdlFile = gstrBackOfficeUDLName
            cboTKTNacional.SelectedValue = Fee.GetProductFee(gintTravelAgencyBranchID, clsFee.FEEType.TKTNacional)
            cboTKTInternacional.SelectedValue = Fee.GetProductFee(gintTravelAgencyBranchID, clsFee.FEEType.TKTInterNacional)

            RefreshSupplierNacional()
            RefreshSupplierInternacional()

            cboSupplierNacional.SelectedValue = Fee.GetSupplierProductFee(gintTravelAgencyBranchID, clsFee.FEEType.TKTNacional)
            cboSupplierInternacional.SelectedValue = Fee.GetSupplierProductFee(gintTravelAgencyBranchID, clsFee.FEEType.TKTInterNacional)

        End Sub

        Private Sub RefreshSupplierNacional()
            If Not cboTKTNacional.SelectedValue Is Nothing Then
                Dim dv As New DataView(dssuppliers.Tables(0), "ProductId=" & CStr(cboTKTNacional.SelectedValue), "", DataViewRowState.CurrentRows)
                cboSupplierNacional.DataSource = dv
                cboSupplierNacional.DisplayMember = "Name"
                cboSupplierNacional.ValueMember = "SupplierID"
            End If
        End Sub

        Private Sub RefreshSupplierInternacional()
            If Not cboTKTInternacional.SelectedValue Is Nothing Then
                Dim dvInter As New DataView(dssuppliers.Tables(0), "ProductId=" & CStr(cboTKTInternacional.SelectedValue), "", DataViewRowState.CurrentRows)
                cboSupplierInternacional.DataSource = dvInter
                cboSupplierInternacional.DisplayMember = "Name"
                cboSupplierInternacional.ValueMember = "SupplierID"
            End If
        End Sub

        Private Sub cboTKTNacional_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboTKTNacional.SelectedIndexChanged
            RefreshSupplierNacional()
        End Sub

        Private Sub cboTKTInternacional_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboTKTInternacional.SelectedIndexChanged
            RefreshSupplierInternacional()
        End Sub
    End Class
End Namespace

