Imports TravelAgencies
Imports BackOffice.Backoffice
Imports IntegraMenuUserC
Imports Cities.clsCities
Imports System.Windows.Forms
Imports System.Text.RegularExpressions

Namespace Accounting
    Public Class frmTravelAgency
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Sub New()
            InitializeComponent()
        End Sub


        Public Event Desechar(ByVal TagID As Integer)
        Private mintRowCount As Integer
        Private idtravelagy As Integer
        Friend WithEvents grdList As Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As Windows.Forms.DataGridTableStyle
        Friend WithEvents NameSuc As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents AmadeusOID As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents NameCC As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents IsPrincipal As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents NameCom As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents TabTravelAgy As Windows.Forms.TabControl
        Friend WithEvents TabDetail As Windows.Forms.TabPage
        Friend WithEvents TabList As Windows.Forms.TabPage

        Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTravelAgency))
        Me.TabTravelAgy = New System.Windows.Forms.TabControl()
        Me.TabList = New System.Windows.Forms.TabPage()
        Me.grdList = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.IDtravel = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.NameSuc = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.AmadeusOID = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.NameCC = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.IsPrincipal = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.NameCom = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.AgencyName = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.TabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBoxInfoTr = New System.Windows.Forms.GroupBox()
        Me.Label19 = New IntegraMenuUserC.uscLabel()
        Me.TextBoxMobile = New System.Windows.Forms.TextBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.TextBoxZone = New System.Windows.Forms.TextBox()
        Me.TextBoxAdress = New System.Windows.Forms.TextBox()
        Me.TextBoxMatM = New System.Windows.Forms.TextBox()
        Me.TextBoxNameEC = New System.Windows.Forms.TextBox()
        Me.ComboBoxTypeEC = New System.Windows.Forms.ComboBox()
        Me.Label18 = New IntegraMenuUserC.uscLabel()
        Me.Label17 = New IntegraMenuUserC.uscLabel()
        Me.Label16 = New IntegraMenuUserC.uscLabel()
        Me.Label15 = New IntegraMenuUserC.uscLabel()
        Me.Label14 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label13 = New IntegraMenuUserC.uscLabel()
        Me.CheckBoxCountDoc = New System.Windows.Forms.CheckBox()
        Me.CheckBoxEmp = New System.Windows.Forms.CheckBox()
        Me.CheckBoxSupplier = New System.Windows.Forms.CheckBox()
        Me.CheckBoxCustomer = New System.Windows.Forms.CheckBox()
        Me.ComboBoxOtherTA = New System.Windows.Forms.ComboBox()
        Me.Label12 = New IntegraMenuUserC.uscLabel()
        Me.CheckBoxIsPrincipal = New System.Windows.Forms.CheckBox()
        Me.Label11 = New IntegraMenuUserC.uscLabel()
        Me.ComboBoxCC = New System.Windows.Forms.ComboBox()
        Me.ComboBoxCity = New System.Windows.Forms.ComboBox()
        Me.Label10 = New IntegraMenuUserC.uscLabel()
        Me.Label9 = New IntegraMenuUserC.uscLabel()
        Me.Label8 = New IntegraMenuUserC.uscLabel()
        Me.Label7 = New IntegraMenuUserC.uscLabel()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.UscLabelContact = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.TextBoxOID = New System.Windows.Forms.TextBox()
        Me.TextBoxIataCode = New System.Windows.Forms.TextBox()
        Me.TextBoxFax = New System.Windows.Forms.TextBox()
        Me.TextBoxWebPage = New System.Windows.Forms.TextBox()
        Me.TextBoxContact = New System.Windows.Forms.TextBox()
        Me.TextBoxAA = New System.Windows.Forms.TextBox()
        Me.TextBoxEmail = New System.Windows.Forms.TextBox()
        Me.TextBoxTel = New System.Windows.Forms.TextBox()
        Me.TextBoxName = New System.Windows.Forms.TextBox()
        Me.TextBoxAgency = New System.Windows.Forms.TextBox()
        Me.TabTravelAgy.SuspendLayout
        Me.TabList.SuspendLayout
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).BeginInit
        Me.TabDetail.SuspendLayout
        Me.GroupBoxInfoTr.SuspendLayout
        Me.GroupBox2.SuspendLayout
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
        'TabTravelAgy
        '
        Me.TabTravelAgy.Controls.Add(Me.TabList)
        Me.TabTravelAgy.Controls.Add(Me.TabDetail)
        Me.TabTravelAgy.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabTravelAgy.Location = New System.Drawing.Point(0, 81)
        Me.TabTravelAgy.Margin = New System.Windows.Forms.Padding(5)
        Me.TabTravelAgy.Name = "TabTravelAgy"
        Me.TabTravelAgy.SelectedIndex = 0
        Me.TabTravelAgy.Size = New System.Drawing.Size(2008, 1443)
        Me.TabTravelAgy.TabIndex = 10
        '
        'TabList
        '
        Me.TabList.Controls.Add(Me.grdList)
        Me.TabList.Location = New System.Drawing.Point(10, 48)
        Me.TabList.Margin = New System.Windows.Forms.Padding(5)
        Me.TabList.Name = "TabList"
        Me.TabList.Padding = New System.Windows.Forms.Padding(5)
        Me.TabList.Size = New System.Drawing.Size(1988, 1385)
        Me.TabList.TabIndex = 0
        Me.TabList.Text = "Lista"
        Me.TabList.UseVisualStyleBackColor = true
        '
        'grdList
        '
        Me.grdList.DataMember = ""
        Me.grdList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdList.Location = New System.Drawing.Point(5, 5)
        Me.grdList.Margin = New System.Windows.Forms.Padding(8, 7, 8, 7)
        Me.grdList.Name = "grdList"
        Me.grdList.ReadOnly = true
        Me.grdList.Size = New System.Drawing.Size(1978, 1375)
        Me.grdList.TabIndex = 2
        Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdList
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.IDtravel, Me.NameSuc, Me.AmadeusOID, Me.NameCC, Me.IsPrincipal, Me.NameCom, Me.AgencyName})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'IDtravel
        '
        Me.IDtravel.Format = ""
        Me.IDtravel.FormatInfo = Nothing
        Me.IDtravel.HeaderText = "ID"
        Me.IDtravel.Width = 75
        '
        'NameSuc
        '
        Me.NameSuc.Format = ""
        Me.NameSuc.FormatInfo = Nothing
        Me.NameSuc.HeaderText = "Nombre Sucursal"
        Me.NameSuc.Width = 75
        '
        'AmadeusOID
        '
        Me.AmadeusOID.Format = ""
        Me.AmadeusOID.FormatInfo = Nothing
        Me.AmadeusOID.HeaderText = "OfficeID"
        Me.AmadeusOID.Width = 75
        '
        'NameCC
        '
        Me.NameCC.Format = ""
        Me.NameCC.FormatInfo = Nothing
        Me.NameCC.HeaderText = "Centro de Costo"
        Me.NameCC.NullText = ""
        Me.NameCC.Width = 75
        '
        'IsPrincipal
        '
        Me.IsPrincipal.Format = ""
        Me.IsPrincipal.FormatInfo = Nothing
        Me.IsPrincipal.HeaderText = "Principal"
        Me.IsPrincipal.NullText = ""
        Me.IsPrincipal.Width = 75
        '
        'NameCom
        '
        Me.NameCom.Format = ""
        Me.NameCom.FormatInfo = Nothing
        Me.NameCom.HeaderText = "Nombre Comercial"
        Me.NameCom.NullText = ""
        Me.NameCom.Width = 75
        '
        'AgencyName
        '
        Me.AgencyName.Format = ""
        Me.AgencyName.FormatInfo = Nothing
        Me.AgencyName.NullText = ""
        Me.AgencyName.ReadOnly = true
        Me.AgencyName.Width = 0
        '
        'TabDetail
        '
        Me.TabDetail.Controls.Add(Me.GroupBoxInfoTr)
        Me.TabDetail.Location = New System.Drawing.Point(10, 48)
        Me.TabDetail.Margin = New System.Windows.Forms.Padding(5)
        Me.TabDetail.Name = "TabDetail"
        Me.TabDetail.Padding = New System.Windows.Forms.Padding(5)
        Me.TabDetail.Size = New System.Drawing.Size(1988, 1385)
        Me.TabDetail.TabIndex = 1
        Me.TabDetail.Text = "Detalle"
        '
        'GroupBoxInfoTr
        '
        Me.GroupBoxInfoTr.Controls.Add(Me.Label19)
        Me.GroupBoxInfoTr.Controls.Add(Me.TextBoxMobile)
        Me.GroupBoxInfoTr.Controls.Add(Me.GroupBox2)
        Me.GroupBoxInfoTr.Controls.Add(Me.GroupBox1)
        Me.GroupBoxInfoTr.Controls.Add(Me.Label12)
        Me.GroupBoxInfoTr.Controls.Add(Me.CheckBoxIsPrincipal)
        Me.GroupBoxInfoTr.Controls.Add(Me.Label11)
        Me.GroupBoxInfoTr.Controls.Add(Me.ComboBoxCC)
        Me.GroupBoxInfoTr.Controls.Add(Me.ComboBoxCity)
        Me.GroupBoxInfoTr.Controls.Add(Me.Label10)
        Me.GroupBoxInfoTr.Controls.Add(Me.Label9)
        Me.GroupBoxInfoTr.Controls.Add(Me.Label8)
        Me.GroupBoxInfoTr.Controls.Add(Me.Label7)
        Me.GroupBoxInfoTr.Controls.Add(Me.Label6)
        Me.GroupBoxInfoTr.Controls.Add(Me.Label5)
        Me.GroupBoxInfoTr.Controls.Add(Me.Label4)
        Me.GroupBoxInfoTr.Controls.Add(Me.Label3)
        Me.GroupBoxInfoTr.Controls.Add(Me.UscLabelContact)
        Me.GroupBoxInfoTr.Controls.Add(Me.Label2)
        Me.GroupBoxInfoTr.Controls.Add(Me.Label1)
        Me.GroupBoxInfoTr.Controls.Add(Me.TextBoxOID)
        Me.GroupBoxInfoTr.Controls.Add(Me.TextBoxIataCode)
        Me.GroupBoxInfoTr.Controls.Add(Me.TextBoxFax)
        Me.GroupBoxInfoTr.Controls.Add(Me.TextBoxWebPage)
        Me.GroupBoxInfoTr.Controls.Add(Me.TextBoxContact)
        Me.GroupBoxInfoTr.Controls.Add(Me.TextBoxAA)
        Me.GroupBoxInfoTr.Controls.Add(Me.TextBoxEmail)
        Me.GroupBoxInfoTr.Controls.Add(Me.TextBoxTel)
        Me.GroupBoxInfoTr.Controls.Add(Me.TextBoxName)
        Me.GroupBoxInfoTr.Controls.Add(Me.TextBoxAgency)
        Me.GroupBoxInfoTr.Location = New System.Drawing.Point(11, 12)
        Me.GroupBoxInfoTr.Margin = New System.Windows.Forms.Padding(5)
        Me.GroupBoxInfoTr.Name = "GroupBoxInfoTr"
        Me.GroupBoxInfoTr.Padding = New System.Windows.Forms.Padding(5)
        Me.GroupBoxInfoTr.Size = New System.Drawing.Size(1941, 1307)
        Me.GroupBoxInfoTr.TabIndex = 0
        Me.GroupBoxInfoTr.TabStop = false
        Me.GroupBoxInfoTr.Text = "Datos Sucursal"
        '
        'Label19
        '
        Me.Label19.AutoSize = true
        Me.Label19.Location = New System.Drawing.Point(32, 274)
        Me.Label19.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(201, 32)
        Me.Label19.TabIndex = 27
        Me.Label19.Text = "Teléfono Móvil"
        '
        'TextBoxMobile
        '
        Me.TextBoxMobile.Location = New System.Drawing.Point(304, 272)
        Me.TextBoxMobile.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBoxMobile.Name = "TextBoxMobile"
        Me.TextBoxMobile.Size = New System.Drawing.Size(540, 39)
        Me.TextBoxMobile.TabIndex = 26
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.TextBoxZone)
        Me.GroupBox2.Controls.Add(Me.TextBoxAdress)
        Me.GroupBox2.Controls.Add(Me.TextBoxMatM)
        Me.GroupBox2.Controls.Add(Me.TextBoxNameEC)
        Me.GroupBox2.Controls.Add(Me.ComboBoxTypeEC)
        Me.GroupBox2.Controls.Add(Me.Label18)
        Me.GroupBox2.Controls.Add(Me.Label17)
        Me.GroupBox2.Controls.Add(Me.Label16)
        Me.GroupBox2.Controls.Add(Me.Label15)
        Me.GroupBox2.Controls.Add(Me.Label14)
        Me.GroupBox2.Location = New System.Drawing.Point(40, 873)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(5)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(5)
        Me.GroupBox2.Size = New System.Drawing.Size(1739, 362)
        Me.GroupBox2.TabIndex = 25
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Información Establecimiento Comercial - FE"
        '
        'TextBoxZone
        '
        Me.TextBoxZone.Location = New System.Drawing.Point(651, 258)
        Me.TextBoxZone.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBoxZone.Name = "TextBoxZone"
        Me.TextBoxZone.Size = New System.Drawing.Size(540, 39)
        Me.TextBoxZone.TabIndex = 21
        '
        'TextBoxAdress
        '
        Me.TextBoxAdress.Location = New System.Drawing.Point(651, 205)
        Me.TextBoxAdress.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBoxAdress.Name = "TextBoxAdress"
        Me.TextBoxAdress.Size = New System.Drawing.Size(540, 39)
        Me.TextBoxAdress.TabIndex = 20
        '
        'TextBoxMatM
        '
        Me.TextBoxMatM.Location = New System.Drawing.Point(651, 155)
        Me.TextBoxMatM.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBoxMatM.Name = "TextBoxMatM"
        Me.TextBoxMatM.Size = New System.Drawing.Size(540, 39)
        Me.TextBoxMatM.TabIndex = 19
        '
        'TextBoxNameEC
        '
        Me.TextBoxNameEC.Location = New System.Drawing.Point(651, 52)
        Me.TextBoxNameEC.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBoxNameEC.Name = "TextBoxNameEC"
        Me.TextBoxNameEC.Size = New System.Drawing.Size(1001, 39)
        Me.TextBoxNameEC.TabIndex = 17
        '
        'ComboBoxTypeEC
        '
        Me.ComboBoxTypeEC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxTypeEC.FormattingEnabled = true
        Me.ComboBoxTypeEC.Location = New System.Drawing.Point(651, 103)
        Me.ComboBoxTypeEC.Margin = New System.Windows.Forms.Padding(5)
        Me.ComboBoxTypeEC.Name = "ComboBoxTypeEC"
        Me.ComboBoxTypeEC.Size = New System.Drawing.Size(1001, 39)
        Me.ComboBoxTypeEC.TabIndex = 18
        '
        'Label18
        '
        Me.Label18.AutoSize = true
        Me.Label18.Location = New System.Drawing.Point(11, 269)
        Me.Label18.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(186, 32)
        Me.Label18.TabIndex = 28
        Me.Label18.Text = "Zona / Barrio:"
        '
        'Label17
        '
        Me.Label17.AutoSize = true
        Me.Label17.Location = New System.Drawing.Point(11, 215)
        Me.Label17.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(134, 32)
        Me.Label17.TabIndex = 27
        Me.Label17.Text = "Dirección"
        '
        'Label16
        '
        Me.Label16.AutoSize = true
        Me.Label16.Location = New System.Drawing.Point(11, 167)
        Me.Label16.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(369, 32)
        Me.Label16.TabIndex = 26
        Me.Label16.Text = "Numero matrícula mercantil:"
        '
        'Label15
        '
        Me.Label15.AutoSize = true
        Me.Label15.Location = New System.Drawing.Point(11, 117)
        Me.Label15.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(325, 32)
        Me.Label15.TabIndex = 24
        Me.Label15.Text = "Tipo de establecimiento:"
        '
        'Label14
        '
        Me.Label14.AutoSize = true
        Me.Label14.Location = New System.Drawing.Point(11, 64)
        Me.Label14.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(544, 32)
        Me.Label14.TabIndex = 23
        Me.Label14.Text = "Nombre del establecimiento del comercio:"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.CheckBoxCountDoc)
        Me.GroupBox1.Controls.Add(Me.CheckBoxEmp)
        Me.GroupBox1.Controls.Add(Me.CheckBoxSupplier)
        Me.GroupBox1.Controls.Add(Me.CheckBoxCustomer)
        Me.GroupBox1.Controls.Add(Me.ComboBoxOtherTA)
        Me.GroupBox1.Location = New System.Drawing.Point(1045, 389)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(5)
        Me.GroupBox1.Size = New System.Drawing.Size(733, 288)
        Me.GroupBox1.TabIndex = 23
        Me.GroupBox1.TabStop = false
        '
        'Label13
        '
        Me.Label13.AutoSize = true
        Me.Label13.Location = New System.Drawing.Point(53, 36)
        Me.Label13.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(569, 32)
        Me.Label13.TabIndex = 24
        Me.Label13.Text = "Podra incluir datos de sucursales existentes"
        '
        'CheckBoxCountDoc
        '
        Me.CheckBoxCountDoc.AutoSize = true
        Me.CheckBoxCountDoc.Enabled = false
        Me.CheckBoxCountDoc.Location = New System.Drawing.Point(59, 222)
        Me.CheckBoxCountDoc.Margin = New System.Windows.Forms.Padding(5)
        Me.CheckBoxCountDoc.Name = "CheckBoxCountDoc"
        Me.CheckBoxCountDoc.Size = New System.Drawing.Size(348, 36)
        Me.CheckBoxCountDoc.TabIndex = 16
        Me.CheckBoxCountDoc.Text = "Documentos Contables"
        Me.CheckBoxCountDoc.UseVisualStyleBackColor = true
        Me.CheckBoxCountDoc.Visible = false
        '
        'CheckBoxEmp
        '
        Me.CheckBoxEmp.AutoSize = true
        Me.CheckBoxEmp.Location = New System.Drawing.Point(512, 150)
        Me.CheckBoxEmp.Margin = New System.Windows.Forms.Padding(5)
        Me.CheckBoxEmp.Name = "CheckBoxEmp"
        Me.CheckBoxEmp.Size = New System.Drawing.Size(196, 36)
        Me.CheckBoxEmp.TabIndex = 15
        Me.CheckBoxEmp.Text = "Empleados"
        Me.CheckBoxEmp.UseVisualStyleBackColor = true
        '
        'CheckBoxSupplier
        '
        Me.CheckBoxSupplier.AutoSize = true
        Me.CheckBoxSupplier.Location = New System.Drawing.Point(261, 150)
        Me.CheckBoxSupplier.Margin = New System.Windows.Forms.Padding(5)
        Me.CheckBoxSupplier.Name = "CheckBoxSupplier"
        Me.CheckBoxSupplier.Size = New System.Drawing.Size(214, 36)
        Me.CheckBoxSupplier.TabIndex = 14
        Me.CheckBoxSupplier.Text = "Proveedores"
        Me.CheckBoxSupplier.UseVisualStyleBackColor = true
        '
        'CheckBoxCustomer
        '
        Me.CheckBoxCustomer.AutoSize = true
        Me.CheckBoxCustomer.Location = New System.Drawing.Point(59, 150)
        Me.CheckBoxCustomer.Margin = New System.Windows.Forms.Padding(5)
        Me.CheckBoxCustomer.Name = "CheckBoxCustomer"
        Me.CheckBoxCustomer.Size = New System.Drawing.Size(157, 36)
        Me.CheckBoxCustomer.TabIndex = 13
        Me.CheckBoxCustomer.Text = "Clientes"
        Me.CheckBoxCustomer.UseVisualStyleBackColor = true
        '
        'ComboBoxOtherTA
        '
        Me.ComboBoxOtherTA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxOtherTA.FormattingEnabled = true
        Me.ComboBoxOtherTA.Location = New System.Drawing.Point(59, 74)
        Me.ComboBoxOtherTA.Margin = New System.Windows.Forms.Padding(5)
        Me.ComboBoxOtherTA.Name = "ComboBoxOtherTA"
        Me.ComboBoxOtherTA.Size = New System.Drawing.Size(612, 39)
        Me.ComboBoxOtherTA.TabIndex = 12
        '
        'Label12
        '
        Me.Label12.AutoSize = true
        Me.Label12.Location = New System.Drawing.Point(32, 749)
        Me.Label12.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(244, 32)
        Me.Label12.TabIndex = 22
        Me.Label12.Text = "Sucursal Principal"
        Me.Label12.Visible = false
        '
        'CheckBoxIsPrincipal
        '
        Me.CheckBoxIsPrincipal.AutoSize = true
        Me.CheckBoxIsPrincipal.Location = New System.Drawing.Point(304, 749)
        Me.CheckBoxIsPrincipal.Margin = New System.Windows.Forms.Padding(5)
        Me.CheckBoxIsPrincipal.Name = "CheckBoxIsPrincipal"
        Me.CheckBoxIsPrincipal.Size = New System.Drawing.Size(34, 33)
        Me.CheckBoxIsPrincipal.TabIndex = 11
        Me.CheckBoxIsPrincipal.UseVisualStyleBackColor = true
        Me.CheckBoxIsPrincipal.Visible = false
        '
        'Label11
        '
        Me.Label11.AutoSize = true
        Me.Label11.Location = New System.Drawing.Point(32, 696)
        Me.Label11.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(220, 32)
        Me.Label11.TabIndex = 20
        Me.Label11.Text = "Centro de Costo"
        Me.Label11.Visible = false
        '
        'ComboBoxCC
        '
        Me.ComboBoxCC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxCC.FormattingEnabled = true
        Me.ComboBoxCC.Location = New System.Drawing.Point(304, 696)
        Me.ComboBoxCC.Margin = New System.Windows.Forms.Padding(5)
        Me.ComboBoxCC.Name = "ComboBoxCC"
        Me.ComboBoxCC.Size = New System.Drawing.Size(540, 39)
        Me.ComboBoxCC.TabIndex = 10
        Me.ComboBoxCC.Visible = false
        '
        'ComboBoxCity
        '
        Me.ComboBoxCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxCity.FormattingEnabled = true
        Me.ComboBoxCity.Location = New System.Drawing.Point(304, 643)
        Me.ComboBoxCity.Margin = New System.Windows.Forms.Padding(5)
        Me.ComboBoxCity.Name = "ComboBoxCity"
        Me.ComboBoxCity.Size = New System.Drawing.Size(540, 39)
        Me.ComboBoxCity.TabIndex = 9
        '
        'Label10
        '
        Me.Label10.AutoSize = true
        Me.Label10.Location = New System.Drawing.Point(32, 641)
        Me.Label10.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(106, 32)
        Me.Label10.TabIndex = 19
        Me.Label10.Text = "Ciudad"
        '
        'Label9
        '
        Me.Label9.AutoSize = true
        Me.Label9.Location = New System.Drawing.Point(32, 589)
        Me.Label9.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(251, 32)
        Me.Label9.TabIndex = 18
        Me.Label9.Text = "Amadeus Office ID"
        '
        'Label8
        '
        Me.Label8.AutoSize = true
        Me.Label8.Location = New System.Drawing.Point(32, 534)
        Me.Label8.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(160, 32)
        Me.Label8.TabIndex = 17
        Me.Label8.Text = "Código Iata"
        '
        'Label7
        '
        Me.Label7.AutoSize = true
        Me.Label7.Location = New System.Drawing.Point(32, 489)
        Me.Label7.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(62, 32)
        Me.Label7.TabIndex = 16
        Me.Label7.Text = "Fax"
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.Location = New System.Drawing.Point(32, 434)
        Me.Label6.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(170, 32)
        Me.Label6.TabIndex = 15
        Me.Label6.Text = "Pagina Web"
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(32, 382)
        Me.Label5.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(214, 32)
        Me.Label5.TabIndex = 14
        Me.Label5.Text = "Apartado Aereo"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(32, 324)
        Me.Label4.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(96, 32)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "E-Mail"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(32, 222)
        Me.Label3.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(127, 32)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "Teléfono"
        '
        'UscLabelContact
        '
        Me.UscLabelContact.AutoSize = true
        Me.UscLabelContact.Location = New System.Drawing.Point(32, 174)
        Me.UscLabelContact.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.UscLabelContact.Name = "UscLabelContact"
        Me.UscLabelContact.Size = New System.Drawing.Size(129, 32)
        Me.UscLabelContact.TabIndex = 28
        Me.UscLabelContact.Text = "Contacto"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(32, 124)
        Me.Label2.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(233, 32)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "Nombre Sucursal"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(32, 67)
        Me.Label1.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(119, 32)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Agencia"
        '
        'TextBoxOID
        '
        Me.TextBoxOID.Location = New System.Drawing.Point(304, 590)
        Me.TextBoxOID.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBoxOID.Name = "TextBoxOID"
        Me.TextBoxOID.Size = New System.Drawing.Size(540, 39)
        Me.TextBoxOID.TabIndex = 8
        '
        'TextBoxIataCode
        '
        Me.TextBoxIataCode.Location = New System.Drawing.Point(304, 537)
        Me.TextBoxIataCode.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBoxIataCode.Name = "TextBoxIataCode"
        Me.TextBoxIataCode.Size = New System.Drawing.Size(540, 39)
        Me.TextBoxIataCode.TabIndex = 7
        '
        'TextBoxFax
        '
        Me.TextBoxFax.Location = New System.Drawing.Point(304, 484)
        Me.TextBoxFax.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBoxFax.Name = "TextBoxFax"
        Me.TextBoxFax.Size = New System.Drawing.Size(540, 39)
        Me.TextBoxFax.TabIndex = 6
        '
        'TextBoxWebPage
        '
        Me.TextBoxWebPage.Location = New System.Drawing.Point(304, 431)
        Me.TextBoxWebPage.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBoxWebPage.Name = "TextBoxWebPage"
        Me.TextBoxWebPage.Size = New System.Drawing.Size(540, 39)
        Me.TextBoxWebPage.TabIndex = 5
        '
        'TextBoxContact
        '
        Me.TextBoxContact.Location = New System.Drawing.Point(304, 166)
        Me.TextBoxContact.Margin = New System.Windows.Forms.Padding(2)
        Me.TextBoxContact.Name = "TextBoxContact"
        Me.TextBoxContact.Size = New System.Drawing.Size(793, 39)
        Me.TextBoxContact.TabIndex = 29
        '
        'TextBoxAA
        '
        Me.TextBoxAA.Location = New System.Drawing.Point(304, 378)
        Me.TextBoxAA.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBoxAA.Name = "TextBoxAA"
        Me.TextBoxAA.Size = New System.Drawing.Size(540, 39)
        Me.TextBoxAA.TabIndex = 4
        '
        'TextBoxEmail
        '
        Me.TextBoxEmail.Location = New System.Drawing.Point(304, 325)
        Me.TextBoxEmail.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBoxEmail.Name = "TextBoxEmail"
        Me.TextBoxEmail.Size = New System.Drawing.Size(540, 39)
        Me.TextBoxEmail.TabIndex = 3
        '
        'TextBoxTel
        '
        Me.TextBoxTel.Location = New System.Drawing.Point(304, 219)
        Me.TextBoxTel.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBoxTel.Name = "TextBoxTel"
        Me.TextBoxTel.Size = New System.Drawing.Size(540, 39)
        Me.TextBoxTel.TabIndex = 2
        '
        'TextBoxName
        '
        Me.TextBoxName.Location = New System.Drawing.Point(304, 113)
        Me.TextBoxName.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBoxName.Name = "TextBoxName"
        Me.TextBoxName.Size = New System.Drawing.Size(793, 39)
        Me.TextBoxName.TabIndex = 1
        '
        'TextBoxAgency
        '
        Me.TextBoxAgency.Location = New System.Drawing.Point(304, 60)
        Me.TextBoxAgency.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBoxAgency.Name = "TextBoxAgency"
        Me.TextBoxAgency.ReadOnly = true
        Me.TextBoxAgency.Size = New System.Drawing.Size(793, 39)
        Me.TextBoxAgency.TabIndex = 0
        '
        'frmTravelAgency
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(16!, 31!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.TabTravelAgy)
        Me.Margin = New System.Windows.Forms.Padding(5)
        Me.Name = "frmTravelAgency"
        Me.Size = New System.Drawing.Size(2008, 1524)
        Me.Controls.SetChildIndex(Me.TabTravelAgy, 0)
        Me.TabTravelAgy.ResumeLayout(false)
        Me.TabList.ResumeLayout(false)
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).EndInit
        Me.TabDetail.ResumeLayout(false)
        Me.GroupBoxInfoTr.ResumeLayout(false)
        Me.GroupBoxInfoTr.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub




        Private Sub frmTravelAgency_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            ListTravleAgy()
            ListCity()
            ListCC()
            ListTypeEC()
            ListTravelAgyOther()
            CheckBoxCountDoc.Checked = True
            Me.TabDetail.Enabled = False
        End Sub

        Private Sub ListTravelAgyOther()
            Dim travelAg As New clsTravelAgencyBranches()
            Dim ds As DataSet
            travelAg.UdlFileName = gstrBackOfficeUDLName
            ds = travelAg.listTreavelInfo()
            ComboBoxOtherTA.DataSource = ds.Tables(0)
            ComboBoxOtherTA.DisplayMember = "name"
            ComboBoxOtherTA.ValueMember = "id"


        End Sub

        Private Sub ListTypeEC()
            Dim travelAg As New clsTravelAgencyBranches()
            Dim ds As DataSet
            travelAg.UdlFileName = gstrBackOfficeUDLName
            ds = travelAg.ListTypeStablismentType()
            ComboBoxTypeEC.DataSource = ds.Tables(0)
            ComboBoxTypeEC.DisplayMember = "name"
            ComboBoxTypeEC.ValueMember = "id"

        End Sub

        Private Sub ListCC()
            Dim costCenter As New CostCenters.clsCostCenters
            Dim ds As New DataSet
            costCenter.UdlFileName = gstrBackOfficeUDLName
            costCenter.TravelAgencyID = 0
            costCenter.Name = ""
            costCenter.Code = ""
            ds = costCenter.List()
            ComboBoxCC.DataSource = ds.Tables(0)
            ComboBoxCC.DisplayMember = "Name"
            ComboBoxCC.ValueMember = "ID"
        End Sub

        Private Sub ListCity()
            Dim cities As New Cities.clsCities
            Dim ds As New DataSet
            cities.UdlFileName = gstrBackOfficeUDLName
            cities.CountryIataCode = "CO"
            ds = cities.List()
            ComboBoxCity.DataSource = ds.Tables(0)
            ComboBoxCity.DisplayMember = "Name"
            ComboBoxCity.ValueMember = "IATACode"

        End Sub

        Private Sub ListTravleAgy()
            Dim travelAg As New clsTravelAgencyBranches()
            Dim ds As DataSet
            travelAg.UdlFileName = gstrBackOfficeUDLName
            ds = travelAg.listTreavelInfo()
            Me.grdList.DataSource = ds.Tables(0)
            Me.grdList.TableStyles(0).MappingName = ds.Tables(0).TableName
            Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
            Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
            Me.grdList.TableStyles(0).GridColumnStyles(1).Width = 200
            Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "AmadeusOfficeID"
            Me.grdList.TableStyles(0).GridColumnStyles(2).Width = 100
            Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "name_cc"
            Me.grdList.TableStyles(0).GridColumnStyles(3).Width = 200
            Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "IsPrincipal"
            Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "ComName"
            Me.grdList.TableStyles(0).GridColumnStyles(5).Width = 200
            Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "agencyname"
            Me.grdList.TableStyles(0).GridColumnStyles(6).Width = 0



        End Sub
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdList)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdList, MintRowCount1)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdList, MintRowCount1)
                    Call EditItem()
                Case 4 'Buscar
                    'Call Search()
                Case 5 'Nuevo
                    Call NewItem()

                Case 6 'Editar
                    Me.TabDetail.Enabled = True
                    Me.TabTravelAgy.SelectedTab = Me.TabDetail
                    Me.GroupBoxInfoTr.Enabled = True
                    Call EditItem()

                    Call gTlbDeActivateNavigation()

                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)



                Case 7 'Grabar
                    Call SaveItem()

                Case 8 'DesHacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)


                    'Me.TabDetailEB.Enabled = False
                    Me.TabTravelAgy.SelectedTab = Me.TabList

                Case 10 'Exit
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub SaveItem()
            Dim travelag As New TravelAgencies.clsTravelAgencies
            travelag.UdlFileName = gstrBackOfficeUDLName
            Try
                If (validateForm(GroupBoxInfoTr.Controls)) Then
                    'If (idtravelagy > 0) Then
                    travelag.ID = idtravelagy
                    'End If
                    travelag.Name = TextBoxName.Text
                    travelag.Phone = TextBoxTel.Text
                    travelag.Mobile = TextBoxMobile.Text
                    travelag.Email = TextBoxEmail.Text
                    travelag.POBox = TextBoxAA.Text
                    travelag.WebPage = TextBoxWebPage.Text
                    travelag.Fax = TextBoxFax.Text
                    travelag.Iatacode = TextBoxIataCode.Text
                    travelag.OID = TextBoxOID.Text
                    travelag.City = ComboBoxCity.SelectedValue.ToString
                    travelag.CostCenter = Integer.Parse(ComboBoxCC.SelectedValue.ToString)
                    travelag.NameCom = TextBoxNameEC.Text
                    travelag.TypeStab = Integer.Parse(ComboBoxTypeEC.SelectedValue)
                    travelag.NoMat = TextBoxMatM.Text
                    travelag.Address = TextBoxAdress.Text
                    travelag.Zone = TextBoxZone.Text
                    travelag.Travelidother = Integer.Parse(ComboBoxOtherTA.SelectedValue.ToString)
                    travelag.Checkcustom = CheckBoxCustomer.Checked
                    travelag.Checksupp = CheckBoxSupplier.Checked
                    travelag.Checkemployee = CheckBoxEmp.Checked
                    'If (idtravelagy > 0 OrElse showMessage()) Then
                    travelag.ContactName = TextBoxContact.Text
                    If (idtravelagy > 0 OrElse showMessage()) Then

                    If travelag.Save(gstrUsuario) Then
                            MessageBox.Show("Sucursal almacenada con exito", "Creación Sucursales", MessageBoxButtons.OK)
                        End If
                        Me.TabDetail.Enabled = False
                        Me.TabList.Enabled = True
                        Me.TabTravelAgy.SelectedTab = Me.TabList

                        ListTravleAgy()

                        Call gTlbActivateNavigation()

                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                        Call gTlbSaveToolBarState(Me.Name)
                    End If
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Function showMessage() As Boolean
            Dim message As String = "Esta seguro de guardar sucursal sin la informacion de: " + vbLf + vbLf
            Dim res As Boolean
            If CheckBoxCustomer.Checked And CheckBoxSupplier.Checked And CheckBoxEmp.Checked Then
                res = True
            Else
                If Not CheckBoxCustomer.Checked Then
                    message += "Clientes" + vbLf
                    res = True
                End If
                If Not CheckBoxSupplier.Checked Then
                    message += "Proveedores" + vbLf
                    res = True
                End If
                If Not CheckBoxEmp.Checked Then
                    message += "Empleados"
                    res = True
                End If
                If res AndAlso DialogResult.No = MessageBox.Show(message, "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Information) Then
                    res = False
                End If
            End If
            Return res
        End Function

        Private Sub NewItem()
            Me.TabDetail.Enabled = True
            Me.TabTravelAgy.SelectedTab = Me.TabDetail
            Clean(GroupBoxInfoTr.Controls)
            Clean(GroupBox2.Controls)
            ListCity()
            ListCC()
            ListTypeEC()
            idtravelagy = 0
            Me.GroupBoxInfoTr.Enabled = True
            Me.GroupBox1.Visible = True
            TextBoxAgency.Text = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 6)
            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)



        End Sub
        Private Sub Clean(ByVal controls As ControlCollection)
            For Each control As Windows.Forms.Control In controls
                If TypeOf (control) Is System.Windows.Forms.TextBox Then
                    CType(control, TextBox).Text = ""
                End If
            Next
        End Sub

        Private Function validateForm(ByVal controlstov As ControlCollection) As Boolean
            Dim res As Boolean = True

            For Each co As Control In controlstov
                If (TypeOf co Is TextBox) Then
                    Select Case co.Name
                        Case "TextBoxName"
                            If (String.IsNullOrEmpty(LTrim(RTrim(Trim(co.Text))))) Then
                                MessageBox.Show("Campo Nombre es obligatorio.")
                                res = False
                                Exit For
                            End If
                        Case "TextBoxTel"
                            If (String.IsNullOrEmpty(LTrim(RTrim(Trim(co.Text))))) Then
                                MessageBox.Show("Campo Telefono es obligatorio.")
                                res = False
                                Exit For
                            End If
                        Case "TextBoxEmail"
                            If (String.IsNullOrEmpty(LTrim(RTrim(Trim(co.Text))))) Then
                                MessageBox.Show("Campo Correo es obligatorio.")
                                res = False
                                Exit For
                            ElseIf (Not IsValidEmail(co.Text)) Then
                                MessageBox.Show("El correo no cumple con la estructura correcta.")
                                res = False
                                Exit For
                            End If
                        Case "TextBoxOID"
                            If (String.IsNullOrEmpty(LTrim(RTrim(Trim(co.Text))))) Then
                                MessageBox.Show("Campo Office ID es obligatorio.")
                                res = False
                                Exit For
                            End If
                        Case "TextBoxMatM"
                            If (String.IsNullOrEmpty(LTrim(RTrim(Trim(co.Text))))) Then
                                MessageBox.Show("Campo Matricula Mércantil es obligatorio.")
                                res = False
                                Exit For
                            End If
                        Case "TextBoxAdress"
                            If (String.IsNullOrEmpty(LTrim(RTrim(Trim(co.Text))))) Then
                                MessageBox.Show("Campo Dirección es obligatorio.")
                                res = False
                                Exit For
                            End If
                        Case "TextBoxZone"
                            If (String.IsNullOrEmpty(LTrim(RTrim(Trim(co.Text))))) Then
                                MessageBox.Show("Campo Zona es obligatorio.")
                                res = False
                                Exit For
                            End If
                        Case "TextBoxNameEC"
                            If (String.IsNullOrEmpty(LTrim(RTrim(Trim(co.Text))))) Then
                                MessageBox.Show("Campo Nombre establecimiento comercial es obligatorio.")
                                res = False
                                Exit For
                            End If
                    End Select

                ElseIf (TypeOf co Is ComboBox) Then
                    Select Case co.Name
                        Case "ComboBoxCity"
                            If (IsNothing(CType(co, ComboBox).SelectedValue)) Then
                                MessageBox.Show("Debe escoger una ciudad.")
                                res = False
                                Exit For
                            End If
                        'Case "ComboBoxCC"
                            'If (IsNothing(CType(co, ComboBox).SelectedValue)) Then
                            '    MessageBox.Show("Debe escoger un centro de costos.")
                            '    res = False
                            '    Exit For
                            'End If
                        Case "ComboBoxTypeEC"
                            If (IsNothing(CType(co, ComboBox).SelectedValue)) Then
                                MessageBox.Show("Debe escoger tipo de establecimiento comercial.")
                                res = False
                                Exit For
                            End If

                    End Select
                ElseIf (co.HasChildren) Then
                    res = validateForm(co.Controls)
                    If (Not res) Then
                        Exit For
                    End If
                End If
            Next
            Return res
        End Function
        Private Function IsValidEmail(ByVal email As String) As Boolean
            Return Regex.IsMatch(email, "^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$")
        End Function
        Private Sub onlyNumbers(textComponent As TextBox)
            If (System.Text.RegularExpressions.Regex.IsMatch(textComponent.Text, "[^0-9]")) Then
                MessageBox.Show("Por favor ingrese solo numeros.")
                textComponent.Text = textComponent.Text.Remove(textComponent.Text.Length - 1)
                textComponent.SelectionStart = textComponent.Text.Length
            End If
        End Sub
        Private Sub EditItem()
            Dim travelag As New TravelAgencies.clsTravelAgencies


            travelag.UdlFileName = gstrBackOfficeUDLName
            travelag.ID = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 0)
            idtravelagy = travelag.ID
            Me.GroupBox1.Visible = False
            Try
                If (travelag.LoadByid()) Then
                    TextBoxName.Text = travelag.Name
                    TextBoxAdress.Text = travelag.Address
                    TextBoxTel.Text = travelag.Phone
                    TextBoxMobile.Text = travelag.Mobile
                    TextBoxEmail.Text = travelag.Email
                    TextBoxWebPage.Text = travelag.WebPage
                    TextBoxFax.Text = travelag.Fax
                    ComboBoxCity.SelectedValue = travelag.City
                    TextBoxIataCode.Text = travelag.Iatacode
                    TextBoxOID.Text = travelag.OID
                    ComboBoxCC.SelectedValue = travelag.CostCenter
                    TextBoxAA.Text = travelag.ApA
                    TextBoxNameEC.Text = travelag.NameCom
                    ComboBoxTypeEC.SelectedValue = travelag.TypeStab
                    TextBoxMatM.Text = travelag.NoMat
                    TextBoxZone.Text = travelag.Zone
                    TextBoxContact.Text = travelag.ContactName
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try



        End Sub

        Friend WithEvents GroupBoxInfoTr As Windows.Forms.GroupBox

        Friend WithEvents CheckBoxIsPrincipal As Windows.Forms.CheckBox

        Friend WithEvents ComboBoxCC As Windows.Forms.ComboBox

        Friend WithEvents ComboBoxCity As Windows.Forms.ComboBox

        Friend WithEvents TextBoxOID As Windows.Forms.TextBox

        Friend WithEvents TextBoxIataCode As Windows.Forms.TextBox

        Friend WithEvents TextBoxFax As Windows.Forms.TextBox

        Friend WithEvents TextBoxWebPage As Windows.Forms.TextBox

        Friend WithEvents TextBoxAA As Windows.Forms.TextBox

        Friend WithEvents TextBoxEmail As Windows.Forms.TextBox

        Friend WithEvents TextBoxTel As Windows.Forms.TextBox

        Friend WithEvents TextBoxName As Windows.Forms.TextBox

        Friend WithEvents TextBoxAgency As Windows.Forms.TextBox
        Friend WithEvents GroupBox2 As Windows.Forms.GroupBox

        Friend WithEvents GroupBox1 As Windows.Forms.GroupBox

        Friend WithEvents CheckBoxCountDoc As Windows.Forms.CheckBox

        Friend WithEvents CheckBoxEmp As Windows.Forms.CheckBox

        Friend WithEvents CheckBoxSupplier As Windows.Forms.CheckBox

        Friend WithEvents CheckBoxCustomer As Windows.Forms.CheckBox

        Friend WithEvents ComboBoxOtherTA As Windows.Forms.ComboBox
        Friend WithEvents TextBoxZone As Windows.Forms.TextBox

        Friend WithEvents TextBoxAdress As Windows.Forms.TextBox

        Friend WithEvents TextBoxMatM As Windows.Forms.TextBox

        Friend WithEvents TextBoxNameEC As Windows.Forms.TextBox

        Friend WithEvents ComboBoxTypeEC As Windows.Forms.ComboBox

        Friend WithEvents TextBoxMobile As TextBox
        Friend WithEvents IDtravel As DataGridTextBoxColumn

        Public Property MintRowCount1 As Integer
            Get
                Return mintRowCount
            End Get
            Set(value As Integer)
                mintRowCount = value
            End Set
        End Property

        Private Sub TabTravelAgy_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabTravelAgy.SelectedIndexChanged
            If Me.TabTravelAgy.SelectedTab Is Me.TabDetail Then
                If Me.grdList.DataSource.Rows.Count > 0 Then
                    GroupBoxInfoTr.Enabled = False
                    Call EditItem()
                End If
            End If
        End Sub



        Friend WithEvents AgencyName As DataGridTextBoxColumn

        Private Sub TabTravelAgy_KeyDown(sender As Object, e As KeyEventArgs) Handles TabTravelAgy.KeyDown
            If e.KeyData = System.Windows.Forms.Keys.Control + System.Windows.Forms.Keys.Alt + System.Windows.Forms.Keys.H Then
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            End If
        End Sub

        Private Sub TextBoxIataCode_TextChanged(sender As Object, e As EventArgs) Handles TextBoxIataCode.TextChanged
            onlyNumbers(TextBoxIataCode)
        End Sub

        Private Sub grdList_KeyDown(sender As Object, e As KeyEventArgs) Handles grdList.KeyDown
            If e.KeyData = System.Windows.Forms.Keys.Control + System.Windows.Forms.Keys.Alt + System.Windows.Forms.Keys.H Then
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            End If
        End Sub

        Friend WithEvents TextBoxContact As TextBox
        Friend WithEvents UscLabelContact As uscLabel
        Friend WithEvents Label12 As uscLabel
        Friend WithEvents Label11 As uscLabel
        Friend WithEvents Label10 As uscLabel
        Friend WithEvents Label9 As uscLabel
        Friend WithEvents Label8 As uscLabel
        Friend WithEvents Label7 As uscLabel
        Friend WithEvents Label6 As uscLabel
        Friend WithEvents Label5 As uscLabel
        Friend WithEvents Label4 As uscLabel
        Friend WithEvents Label3 As uscLabel
        Friend WithEvents Label2 As uscLabel
        Friend WithEvents Label1 As uscLabel
        Friend WithEvents Label13 As uscLabel
        Friend WithEvents Label18 As uscLabel
        Friend WithEvents Label17 As uscLabel
        Friend WithEvents Label16 As uscLabel
        Friend WithEvents Label15 As uscLabel
        Friend WithEvents Label14 As uscLabel
        Friend WithEvents Label19 As uscLabel
    End Class
End Namespace
