Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmEmployees
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase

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
        Friend WithEvents grbDetails As System.Windows.Forms.GroupBox
        Friend WithEvents tabEmployees As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents grdListEmployees As System.Windows.Forms.DataGrid
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents lblFirstCommisionDays As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSecondCommisionDays As IntegraMenuUserC.uscLabel
        Friend WithEvents lblReduceCommisionPercentage As IntegraMenuUserC.uscLabel
        Friend WithEvents txtFirstCommisionDays As System.Windows.Forms.TextBox
        Friend WithEvents txtReduceCommisionPercentage As System.Windows.Forms.TextBox
        Friend WithEvents txtSecondCommisionDays As System.Windows.Forms.TextBox
        Friend WithEvents ThirdPartyBasicData1 As BackOffice.Backoffice.UserControlThirdPartyBasicDataCustomer
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdAllTravelAgencyBranches As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteTravelAgencyBranch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteAllTravelAgencyBranches As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAddTravelAgencyBranch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lstTravelAgencyBranches As System.Windows.Forms.ListBox
        Friend WithEvents lstEmployeesTravelAgencyBranches As System.Windows.Forms.ListBox
        Friend WithEvents txtSabre As System.Windows.Forms.TextBox
        Friend WithEvents txtAmadeus As System.Windows.Forms.TextBox
        Friend WithEvents lblSabre As IntegraMenuUserC.uscLabel
        Friend WithEvents lblAmadeus As IntegraMenuUserC.uscLabel
        Friend WithEvents chkEnabled As System.Windows.Forms.CheckBox

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEmployees))
            Me.tabEmployees = New System.Windows.Forms.TabControl()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.grdListEmployees = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetail = New System.Windows.Forms.TabPage()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.cmdAllTravelAgencyBranches = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdDeleteTravelAgencyBranch = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdDeleteAllTravelAgencyBranches = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdAddTravelAgencyBranch = New IntegraMenuUserC.uscIntegraBoton()
            Me.lstEmployeesTravelAgencyBranches = New System.Windows.Forms.ListBox()
            Me.lstTravelAgencyBranches = New System.Windows.Forms.ListBox()
            Me.grbDetails = New System.Windows.Forms.GroupBox()
            Me.ThirdPartyBasicData1 = New BackOffice.Backoffice.UserControlThirdPartyBasicDataCustomer()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtSabre = New System.Windows.Forms.TextBox()
            Me.txtAmadeus = New System.Windows.Forms.TextBox()
            Me.lblSabre = New IntegraMenuUserC.uscLabel()
            Me.lblAmadeus = New IntegraMenuUserC.uscLabel()
            Me.chkEnabled = New System.Windows.Forms.CheckBox()
            Me.txtSecondCommisionDays = New System.Windows.Forms.TextBox()
            Me.txtReduceCommisionPercentage = New System.Windows.Forms.TextBox()
            Me.txtFirstCommisionDays = New System.Windows.Forms.TextBox()
            Me.lblReduceCommisionPercentage = New IntegraMenuUserC.uscLabel()
            Me.lblSecondCommisionDays = New IntegraMenuUserC.uscLabel()
            Me.lblFirstCommisionDays = New IntegraMenuUserC.uscLabel()
            Me.tabEmployees.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdListEmployees, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetail.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.grbDetails.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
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
            'tabEmployees
            '
            Me.tabEmployees.Controls.Add(Me.tabList)
            Me.tabEmployees.Controls.Add(Me.tabDetail)
            Me.tabEmployees.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabEmployees.Location = New System.Drawing.Point(0, 59)
            Me.tabEmployees.Multiline = True
            Me.tabEmployees.Name = "tabEmployees"
            Me.tabEmployees.SelectedIndex = 0
            Me.tabEmployees.Size = New System.Drawing.Size(897, 768)
            Me.tabEmployees.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.grdListEmployees)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(889, 742)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'grdListEmployees
            '
            Me.grdListEmployees.DataMember = ""
            Me.grdListEmployees.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListEmployees.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListEmployees.Location = New System.Drawing.Point(0, 0)
            Me.grdListEmployees.Name = "grdListEmployees"
            Me.grdListEmployees.ReadOnly = True
            Me.grdListEmployees.Size = New System.Drawing.Size(889, 742)
            Me.grdListEmployees.TabIndex = 0
            Me.grdListEmployees.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListEmployees
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.Width = 0
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn3.Width = 300
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Apellido"
            Me.DataGridTextBoxColumn4.Width = 200
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Documento de Identificación"
            Me.DataGridTextBoxColumn5.Width = 150
            '
            'tabDetail
            '
            Me.tabDetail.AutoScroll = True
            Me.tabDetail.Controls.Add(Me.GroupBox2)
            Me.tabDetail.Controls.Add(Me.grbDetails)
            Me.tabDetail.Location = New System.Drawing.Point(4, 22)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(889, 742)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.cmdAllTravelAgencyBranches)
            Me.GroupBox2.Controls.Add(Me.cmdDeleteTravelAgencyBranch)
            Me.GroupBox2.Controls.Add(Me.cmdDeleteAllTravelAgencyBranches)
            Me.GroupBox2.Controls.Add(Me.cmdAddTravelAgencyBranch)
            Me.GroupBox2.Controls.Add(Me.lstEmployeesTravelAgencyBranches)
            Me.GroupBox2.Controls.Add(Me.lstTravelAgencyBranches)
            Me.GroupBox2.Location = New System.Drawing.Point(4, 468)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(858, 111)
            Me.GroupBox2.TabIndex = 79
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Sucursales"
            '
            'cmdAllTravelAgencyBranches
            '
            Me.cmdAllTravelAgencyBranches.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAllTravelAgencyBranches.Location = New System.Drawing.Point(337, 38)
            Me.cmdAllTravelAgencyBranches.Name = "cmdAllTravelAgencyBranches"
            Me.cmdAllTravelAgencyBranches.Size = New System.Drawing.Size(32, 21)
            Me.cmdAllTravelAgencyBranches.TabIndex = 83
            Me.cmdAllTravelAgencyBranches.Text = ">>"
            Me.cmdAllTravelAgencyBranches.UseVisualStyleBackColor = False
            '
            'cmdDeleteTravelAgencyBranch
            '
            Me.cmdDeleteTravelAgencyBranch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdDeleteTravelAgencyBranch.Location = New System.Drawing.Point(337, 60)
            Me.cmdDeleteTravelAgencyBranch.Name = "cmdDeleteTravelAgencyBranch"
            Me.cmdDeleteTravelAgencyBranch.Size = New System.Drawing.Size(32, 21)
            Me.cmdDeleteTravelAgencyBranch.TabIndex = 82
            Me.cmdDeleteTravelAgencyBranch.Text = "<"
            Me.cmdDeleteTravelAgencyBranch.UseVisualStyleBackColor = False
            '
            'cmdDeleteAllTravelAgencyBranches
            '
            Me.cmdDeleteAllTravelAgencyBranches.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdDeleteAllTravelAgencyBranches.Location = New System.Drawing.Point(337, 83)
            Me.cmdDeleteAllTravelAgencyBranches.Name = "cmdDeleteAllTravelAgencyBranches"
            Me.cmdDeleteAllTravelAgencyBranches.Size = New System.Drawing.Size(32, 21)
            Me.cmdDeleteAllTravelAgencyBranches.TabIndex = 81
            Me.cmdDeleteAllTravelAgencyBranches.Text = "<<"
            Me.cmdDeleteAllTravelAgencyBranches.UseVisualStyleBackColor = False
            '
            'cmdAddTravelAgencyBranch
            '
            Me.cmdAddTravelAgencyBranch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddTravelAgencyBranch.Location = New System.Drawing.Point(337, 16)
            Me.cmdAddTravelAgencyBranch.Name = "cmdAddTravelAgencyBranch"
            Me.cmdAddTravelAgencyBranch.Size = New System.Drawing.Size(32, 21)
            Me.cmdAddTravelAgencyBranch.TabIndex = 80
            Me.cmdAddTravelAgencyBranch.Text = ">"
            Me.cmdAddTravelAgencyBranch.UseVisualStyleBackColor = False
            '
            'lstEmployeesTravelAgencyBranches
            '
            Me.lstEmployeesTravelAgencyBranches.Location = New System.Drawing.Point(393, 33)
            Me.lstEmployeesTravelAgencyBranches.Name = "lstEmployeesTravelAgencyBranches"
            Me.lstEmployeesTravelAgencyBranches.ScrollAlwaysVisible = True
            Me.lstEmployeesTravelAgencyBranches.Size = New System.Drawing.Size(248, 56)
            Me.lstEmployeesTravelAgencyBranches.TabIndex = 79
            '
            'lstTravelAgencyBranches
            '
            Me.lstTravelAgencyBranches.Location = New System.Drawing.Point(25, 33)
            Me.lstTravelAgencyBranches.Name = "lstTravelAgencyBranches"
            Me.lstTravelAgencyBranches.ScrollAlwaysVisible = True
            Me.lstTravelAgencyBranches.Size = New System.Drawing.Size(288, 56)
            Me.lstTravelAgencyBranches.TabIndex = 78
            '
            'grbDetails
            '
            Me.grbDetails.Controls.Add(Me.ThirdPartyBasicData1)
            Me.grbDetails.Controls.Add(Me.GroupBox1)
            Me.grbDetails.Location = New System.Drawing.Point(4, 3)
            Me.grbDetails.Name = "grbDetails"
            Me.grbDetails.Size = New System.Drawing.Size(864, 459)
            Me.grbDetails.TabIndex = 0
            Me.grbDetails.TabStop = False
            Me.grbDetails.Text = "Básicos"
            '
            'ThirdPartyBasicData1
            '
            Me.ThirdPartyBasicData1.AutoScroll = True
            Me.ThirdPartyBasicData1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.ThirdPartyBasicData1.IsCustomer1 = False
            Me.ThirdPartyBasicData1.IsSupplier1 = False
            Me.ThirdPartyBasicData1.Location = New System.Drawing.Point(8, 19)
            Me.ThirdPartyBasicData1.Name = "ThirdPartyBasicData1"
            Me.ThirdPartyBasicData1.Size = New System.Drawing.Size(490, 402)
            Me.ThirdPartyBasicData1.SupplierHidden1 = False
            Me.ThirdPartyBasicData1.TabIndex = 0
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtSabre)
            Me.GroupBox1.Controls.Add(Me.txtAmadeus)
            Me.GroupBox1.Controls.Add(Me.lblSabre)
            Me.GroupBox1.Controls.Add(Me.lblAmadeus)
            Me.GroupBox1.Controls.Add(Me.chkEnabled)
            Me.GroupBox1.Controls.Add(Me.txtSecondCommisionDays)
            Me.GroupBox1.Controls.Add(Me.txtReduceCommisionPercentage)
            Me.GroupBox1.Controls.Add(Me.txtFirstCommisionDays)
            Me.GroupBox1.Controls.Add(Me.lblReduceCommisionPercentage)
            Me.GroupBox1.Controls.Add(Me.lblSecondCommisionDays)
            Me.GroupBox1.Controls.Add(Me.lblFirstCommisionDays)
            Me.GroupBox1.Location = New System.Drawing.Point(504, 19)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(339, 402)
            Me.GroupBox1.TabIndex = 1
            Me.GroupBox1.TabStop = False
            '
            'txtSabre
            '
            Me.txtSabre.Location = New System.Drawing.Point(135, 171)
            Me.txtSabre.MaxLength = 10
            Me.txtSabre.Name = "txtSabre"
            Me.txtSabre.Size = New System.Drawing.Size(120, 20)
            Me.txtSabre.TabIndex = 7
            Me.txtSabre.Visible = False
            '
            'txtAmadeus
            '
            Me.txtAmadeus.Location = New System.Drawing.Point(135, 145)
            Me.txtAmadeus.MaxLength = 10
            Me.txtAmadeus.Name = "txtAmadeus"
            Me.txtAmadeus.Size = New System.Drawing.Size(120, 20)
            Me.txtAmadeus.TabIndex = 6
            Me.txtAmadeus.Visible = False
            '
            'lblSabre
            '
            Me.lblSabre.AutoSize = True
            Me.lblSabre.Location = New System.Drawing.Point(15, 174)
            Me.lblSabre.Name = "lblSabre"
            Me.lblSabre.Size = New System.Drawing.Size(63, 13)
            Me.lblSabre.TabIndex = 5
            Me.lblSabre.Text = "Firma Sabre"
            Me.lblSabre.Visible = False
            '
            'lblAmadeus
            '
            Me.lblAmadeus.AutoSize = True
            Me.lblAmadeus.Location = New System.Drawing.Point(15, 148)
            Me.lblAmadeus.Name = "lblAmadeus"
            Me.lblAmadeus.Size = New System.Drawing.Size(79, 13)
            Me.lblAmadeus.TabIndex = 4
            Me.lblAmadeus.Text = "Firma Amadeus"
            Me.lblAmadeus.Visible = False
            '
            'chkEnabled
            '
            Me.chkEnabled.AutoSize = True
            Me.chkEnabled.Checked = True
            Me.chkEnabled.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkEnabled.Location = New System.Drawing.Point(18, 101)
            Me.chkEnabled.Name = "chkEnabled"
            Me.chkEnabled.Size = New System.Drawing.Size(56, 17)
            Me.chkEnabled.TabIndex = 1
            Me.chkEnabled.Text = "Activo"
            '
            'txtSecondCommisionDays
            '
            Me.txtSecondCommisionDays.Location = New System.Drawing.Point(228, 42)
            Me.txtSecondCommisionDays.MaxLength = 2
            Me.txtSecondCommisionDays.Name = "txtSecondCommisionDays"
            Me.txtSecondCommisionDays.Size = New System.Drawing.Size(32, 20)
            Me.txtSecondCommisionDays.TabIndex = 2
            '
            'txtReduceCommisionPercentage
            '
            Me.txtReduceCommisionPercentage.Location = New System.Drawing.Point(228, 68)
            Me.txtReduceCommisionPercentage.MaxLength = 5
            Me.txtReduceCommisionPercentage.Name = "txtReduceCommisionPercentage"
            Me.txtReduceCommisionPercentage.Size = New System.Drawing.Size(32, 20)
            Me.txtReduceCommisionPercentage.TabIndex = 3
            '
            'txtFirstCommisionDays
            '
            Me.txtFirstCommisionDays.Location = New System.Drawing.Point(228, 16)
            Me.txtFirstCommisionDays.MaxLength = 2
            Me.txtFirstCommisionDays.Name = "txtFirstCommisionDays"
            Me.txtFirstCommisionDays.Size = New System.Drawing.Size(32, 20)
            Me.txtFirstCommisionDays.TabIndex = 1
            '
            'lblReduceCommisionPercentage
            '
            Me.lblReduceCommisionPercentage.AutoSize = True
            Me.lblReduceCommisionPercentage.Location = New System.Drawing.Point(15, 71)
            Me.lblReduceCommisionPercentage.Name = "lblReduceCommisionPercentage"
            Me.lblReduceCommisionPercentage.Size = New System.Drawing.Size(204, 13)
            Me.lblReduceCommisionPercentage.TabIndex = 2
            Me.lblReduceCommisionPercentage.Text = "Porcentaje de Disminución de la Comisión"
            '
            'lblSecondCommisionDays
            '
            Me.lblSecondCommisionDays.AutoSize = True
            Me.lblSecondCommisionDays.Location = New System.Drawing.Point(15, 45)
            Me.lblSecondCommisionDays.Name = "lblSecondCommisionDays"
            Me.lblSecondCommisionDays.Size = New System.Drawing.Size(160, 13)
            Me.lblSecondCommisionDays.TabIndex = 1
            Me.lblSecondCommisionDays.Text = "Segundo Día Plazo de Comisión"
            '
            'lblFirstCommisionDays
            '
            Me.lblFirstCommisionDays.AutoSize = True
            Me.lblFirstCommisionDays.Location = New System.Drawing.Point(15, 19)
            Me.lblFirstCommisionDays.Name = "lblFirstCommisionDays"
            Me.lblFirstCommisionDays.Size = New System.Drawing.Size(149, 13)
            Me.lblFirstCommisionDays.TabIndex = 0
            Me.lblFirstCommisionDays.Text = "Primer Día Plazo de Comisión:"
            '
            'frmEmployees
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoSize = False
            Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.Controls.Add(Me.tabEmployees)
            Me.Name = "frmEmployees"
            Me.Size = New System.Drawing.Size(897, 827)
            Me.Controls.SetChildIndex(Me.tabEmployees, 0)
            Me.tabEmployees.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            CType(Me.grdListEmployees, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetail.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.grbDetails.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mintEmployeeID As Integer
        Private mintRowCount As Integer
        Private mintEmployeeTypeID As Integer
        Private mintThirdPartyID As Integer
        Private mdsTravelAgencyBranches As DataSet
         
        Public Property EmployeeTypeID() As Integer
            Get
                Return mintEmployeeTypeID
            End Get
            Set(ByVal Value As Integer)
                mintEmployeeTypeID = Value
            End Set
        End Property
        Public Event Desechar(ByVal TagID As Integer)
        Private Sub frmEmployees_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            Me.ThirdPartyBasicData1.IsSupplier1 = True
            ThirdPartyBasicData1.SupplierHidden1 = True
            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False

            If EmployeeTypeID = 2 Then
                Me.Text = "Tiqueteador"

                Me.lblAmadeus.Visible = True
                Me.lblSabre.Visible = True
                Me.txtAmadeus.Visible = True
                Me.txtSabre.Visible = True

            Else
                Me.Text = "Vendedor"
            End If
            ThirdPartyBasicData1.txtCodigoSubCliente.Visible = False
            ThirdPartyBasicData1.lblSubCliente.Visible = False
            ' Call mLoadListEmployees()
        End Sub

        Private Sub mLoadBasciTable()
            'Dim objCities As Cities.clsCities
            'Dim objDataSet As DataSet

            'Try
            '    objCities = New Cities.clsCities
            '    objCities.UdlFileName = gstrBackOfficeUDLName
            '    objCities.CountryIataCode = ""
            '    objDataSet = objCities.List

            '    Me.ThirdPartyBasicData1.lstCity.DataSource = objDataSet.Tables(0)
            '    Me.ThirdPartyBasicData1.lstCity.DisplayMember = "Name"
            '    Me.ThirdPartyBasicData1.lstCity.ValueMember = "IATACode"
            '    Me.ThirdPartyBasicData1.lstCity.SelectedIndex = 0

            '    Call gLoadComboBoxWithBasicTables("IdentificationDocuments", Me.ThirdPartyBasicData1.lstDocumentType)
            '    Call gLoadComboBoxWithBasicTables("TaxPayerType", Me.ThirdPartyBasicData1.lstTaxPayerType)

            'Catch ex As Exception
            '    MessageBox.Show(ex.Message, Me.Text)

            'Finally
            '    objCities = Nothing
            '    objDataSet = Nothing
            'End Try

            Dim objCountries As Countries.clsCountries
            Dim objDataSet As DataSet
            Dim objCities As Cities.clsCities
            'Dim objDataSet2 As DataSet

            Try
                objCountries = New Countries.clsCountries
                objCountries.UdlFileName = gstrBackOfficeUDLName
                objDataSet = objCountries.ListByID

                Dim dtDataTable As DataTable
                Dim dcDataColumn As DataColumn
                Dim drRow As DataRow
                Dim intIndex As Integer

                dtDataTable = New DataTable("Countries")
                dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
                dcDataColumn.ReadOnly = False
                dtDataTable.Columns.Add(dcDataColumn)
                dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
                dcDataColumn.ReadOnly = False
                dtDataTable.Columns.Add(dcDataColumn)
                dcDataColumn = Nothing

                If objDataSet.Tables(0).Rows.Count > 1 Then
                    drRow = dtDataTable.NewRow
                    drRow("ID") = 0
                    drRow("Name") = "Seleccione..."
                    dtDataTable.Rows.Add(drRow)
                End If

                For intIndex = 0 To objDataSet.Tables(0).Rows.Count - 1
                    drRow = dtDataTable.NewRow
                    drRow("ID") = objDataSet.Tables(0).Rows(intIndex).Item("ID")
                    drRow("Name") = objDataSet.Tables(0).Rows(intIndex).Item("Name")
                    dtDataTable.Rows.Add(drRow)
                Next

                RemoveHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCountry.DataSource = dtDataTable
                Me.ThirdPartyBasicData1.lstCountry.DisplayMember = "Name"
                Me.ThirdPartyBasicData1.lstCountry.ValueMember = "ID"
                AddHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged

                objCities = New Cities.clsCities
                objCities.UdlFileName = gstrBackOfficeUDLName
                objCities.CountryIataCode = ""
                objDataSet = objCities.List

                RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCity.DataSource = objDataSet.Tables(0)
                Me.ThirdPartyBasicData1.lstCity.DisplayMember = "Name"
                Me.ThirdPartyBasicData1.lstCity.ValueMember = "IATACode"
                Me.ThirdPartyBasicData1.lstCity.SelectedIndex = -1
                AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged

                Call gLoadComboBoxWithBasicTables("IdentificationDocuments", Me.ThirdPartyBasicData1.lstDocumentType)
                Call gLoadComboBoxWithBasicTables("TaxPayerType", Me.ThirdPartyBasicData1.lstTaxPayerType)

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)

            Finally
                objDataSet = Nothing
                objCountries = Nothing
                objCities = Nothing
            End Try

        End Sub

        Private Sub mLoadListEmployees()
            Dim objEmployees As Employees.clsEmployees
            Dim dsListEmployees As DataSet

            Try
                objEmployees = New Employees.clsEmployees

                With objEmployees
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdParty.DocumentNumber = "%"
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    .EmployeeTypeID = Me.EmployeeTypeID

                    dsListEmployees = .ListAll
                End With

                mintRowCount = dsListEmployees.Tables(0).Rows.Count - 1

                Me.grdListEmployees.DataSource = dsListEmployees.Tables(0)
                Me.grdListEmployees.TableStyles(0).MappingName = dsListEmployees.Tables(0).TableName
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(1).MappingName = "ThirdPartyID"
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(4).MappingName = "DocumentNumber"


            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objEmployees = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListEmployees)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListEmployees)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListEmployees, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListEmployees, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()

                    Call gTlbDeActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True
                    Me.tabEmployees.SelectedTab = Me.tabDetail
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

                    Me.tabDetail.Enabled = False
                    Me.tabEmployees.SelectedTab = Me.tabList
                Case 9 'Delete
                    Call DeleteItem()
                    'RaiseEvent Desechar(Me.tagID)
                Case 10 'Exit
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()
            Me.tabEmployees.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True

            Call mLoadBasciTable()

            Call mListTravelAgencyBranches()

            mintEmployeeID = 0
            mintThirdPartyID = 0

            Me.ThirdPartyBasicData1.txtFirstName.Text = ""
            Me.ThirdPartyBasicData1.txtLastName.Text = ""
            Me.ThirdPartyBasicData1.txtMobile.Text = ""
            Me.ThirdPartyBasicData1.txtPhone.Text = ""
            Me.ThirdPartyBasicData1.txtPOBox.Text = ""
            Me.ThirdPartyBasicData1.txtFax.Text = ""
            Me.ThirdPartyBasicData1.txtDocumentNumber.Enabled = True
            Me.ThirdPartyBasicData1.txtEmail.Text = ""
            Me.ThirdPartyBasicData1.txtDocumentNumber.Text = ""
            Me.ThirdPartyBasicData1.txtAddress.Text = ""
            Me.ThirdPartyBasicData1.lstCountry.SelectedValue = 0
            'Me.ThirdPartyBasicData1.lstCity.SelectedIndex = 0
            Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndex = 0
            Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedIndex = 1
            Me.txtFirstCommisionDays.Text = ""
            Me.txtSecondCommisionDays.Text = ""
            Me.txtReduceCommisionPercentage.Text = ""
            Me.lstEmployeesTravelAgencyBranches.Items.Clear()
            Me.ThirdPartyBasicData1.TextBoxDV.Text = ""
            Me.ThirdPartyBasicData1.txtActividad.Text = ""
            Me.ThirdPartyBasicData1.lsNaturaleza.SelectedIndex = 0
               Me.ThirdPartyBasicData1.txtCodigoSubCliente.Visible=False
            Me.ThirdPartyBasicData1.lblSubCliente.Visible=False
            If EmployeeTypeID = 2 Then
                Me.ThirdPartyBasicData1.lstTaxPayerType.Enabled = False

                Me.txtSabre.Text = ""
                Me.txtAmadeus.Text = ""

                'Me.ThirdPartyBasicData1.txtCodeDANE.Enabled = False
            Else
                Me.ThirdPartyBasicData1.lstTaxPayerType.Enabled = True
                'Me.ThirdPartyBasicData1.txtCodeDANE.Enabled = True
            End If

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub EditItem()
            Dim objEmployees As Employees.clsEmployees
            Dim intIndex As Integer
            Dim intIndex1 As Integer

            objEmployees = New Employees.clsEmployees

            mintEmployeeID = Me.grdListEmployees.Item(Me.grdListEmployees.CurrentCell.RowNumber, 0)
            mintThirdPartyID = Me.grdListEmployees.Item(Me.grdListEmployees.CurrentCell.RowNumber, 1)

            Try
                Call mLoadBasciTable()

                Call mListTravelAgencyBranches()

                objEmployees.UdlFileName = gstrBackOfficeUDLName
                objEmployees.ID = mintEmployeeID
                objEmployees.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                objEmployees.Load()

                Me.ThirdPartyBasicData1.txtFirstName.Text = objEmployees.ThirdParty.FirstName
                Me.ThirdPartyBasicData1.txtLastName.Text = objEmployees.ThirdParty.LastName
                Me.ThirdPartyBasicData1.txtMobile.Text = objEmployees.ThirdParty.MobilePhoneNumber
                Me.ThirdPartyBasicData1.txtPhone.Text = objEmployees.ThirdParty.PhoneNumber
                Me.ThirdPartyBasicData1.txtPOBox.Text = objEmployees.ThirdParty.POBox
                Me.ThirdPartyBasicData1.txtFax.Text = objEmployees.ThirdParty.FaxNumber
                Me.ThirdPartyBasicData1.txtEmail.Text = objEmployees.ThirdParty.Email
                Me.ThirdPartyBasicData1.txtDocumentNumber.Text = objEmployees.ThirdParty.DocumentNumber
                Me.ThirdPartyBasicData1.txtDocumentNumber.Enabled = False
                Me.ThirdPartyBasicData1.txtAddress.Text = objEmployees.ThirdParty.Address

                Me.txtAmadeus.Text = objEmployees.Amadeus
                Me.txtSabre.Text = objEmployees.Sabre

                Me.ThirdPartyBasicData1.txtActividad.Text = objEmployees.sActividad
                Me.ThirdPartyBasicData1.txtActividad.Tag = objEmployees.Actividad
                Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem = objEmployees.Naturaleza
                Me.ThirdPartyBasicData1.TextBoxDV.Text = IIf(objEmployees.ThirdParty.MstrDigitVerification1.Equals(-1) Or (objEmployees.ThirdParty.DocumentTypeID <> 4), "", objEmployees.ThirdParty.MstrDigitVerification1)

                RemoveHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCountry.SelectedValue = objEmployees.ThirdParty.CountryID
                AddHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged

                Call mLoadCityByCountry()

                RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCity.SelectedValue = objEmployees.ThirdParty.CityIataCode
                AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged

                Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue = objEmployees.ThirdParty.DocumentTypeID
                Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedValue = objEmployees.ThirdParty.TaxPayerTypeID
                Me.ThirdPartyBasicData1.txtCodeDANE.Text = objEmployees.ThirdParty.CodeDANE

                Me.txtFirstCommisionDays.Text = CType(objEmployees.FirstCommisionDays, String)
                Me.txtSecondCommisionDays.Text = CType(objEmployees.SecondCommisionDays, String)
                Me.txtReduceCommisionPercentage.Text = CType(objEmployees.ReduceCommisionPercentage, String)
                Me.EmployeeTypeID = objEmployees.EmployeeTypeID
                Me.chkEnabled.Checked = objEmployees.IsActive

                If EmployeeTypeID = 2 Then
                    Me.ThirdPartyBasicData1.lstTaxPayerType.Enabled = False
                    'Me.ThirdPartyBasicData1.txtCodeDANE.Enabled = False
                Else
                    Me.ThirdPartyBasicData1.lstTaxPayerType.Enabled = True
                    'Me.ThirdPartyBasicData1.txtCodeDANE.Enabled = True
                End If

                Me.lstEmployeesTravelAgencyBranches.Items.Clear()

                If objEmployees.TravelAgencyBranches.Tables.Count > 0 Then
                    For intIndex = 0 To objEmployees.TravelAgencyBranches.Tables(0).Rows.Count - 1
                        Me.lstEmployeesTravelAgencyBranches.Items.Add(CType(objEmployees.TravelAgencyBranches.Tables(0).Rows(intIndex).Item("TravelAgencyBranchId"), String) & Space(3) & objEmployees.TravelAgencyBranches.Tables(0).Rows(intIndex).Item("Name"))
                    Next

                    'Adición 01032006
                    For intIndex = 0 To Me.lstEmployeesTravelAgencyBranches.Items.Count - 1
                        For intIndex1 = 0 To Me.lstTravelAgencyBranches.Items.Count - 1
                            '  For intIndex = 0 To Me.lstEmployeesTravelAgencyBranches.Items.Count - 1

                            If Me.lstTravelAgencyBranches.Items.Item(intIndex1) = Me.lstEmployeesTravelAgencyBranches.Items.Item(intIndex) Then
                                Me.lstTravelAgencyBranches.Items.RemoveAt(intIndex1)

                                Exit For
                            End If
                        Next
                    Next
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objEmployees = Nothing
            End Try
        End Sub

        Private Sub mLoadCityByCountry()

            Dim objCities As Cities.clsCities
            Dim objDataSet2 As DataSet

            Try
                objCities = New Cities.clsCities
                objCities.UdlFileName = gstrBackOfficeUDLName
                objCities.CountryID = Me.ThirdPartyBasicData1.lstCountry.SelectedValue
                objDataSet2 = objCities.ListByCountry

                RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCity.DataSource = objDataSet2.Tables(0)
                Me.ThirdPartyBasicData1.lstCity.DisplayMember = "Name"
                Me.ThirdPartyBasicData1.lstCity.ValueMember = "IATACode"
                Me.ThirdPartyBasicData1.lstCity.SelectedIndex = -1
                AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCities = Nothing
                objDataSet2 = Nothing
            End Try

        End Sub

        Private Sub SaveItem()
            Dim objEmployees As Employees.clsEmployees
            objEmployees = New Employees.clsEmployees
            Dim intindex As Integer
            Dim objrow As DataRow

            Call CreateDataset()


            For intindex = 0 To Me.lstEmployeesTravelAgencyBranches.Items.Count - 1
                objrow = mdsTravelAgencyBranches.Tables("TravelAgencyBranches").NewRow
                objrow("EmployeeID") = mintThirdPartyID
                objrow("TravelAgencyBranchID") = CType(Mid(Me.lstEmployeesTravelAgencyBranches.Items.Item(intindex), 1, InStr(Me.lstEmployeesTravelAgencyBranches.Items.Item(intindex), "   ", CompareMethod.Text)), Integer)
                mdsTravelAgencyBranches.Tables("TravelAgencyBranches").Rows.Add(objrow)
            Next

            Try
                If mdsTravelAgencyBranches.Tables(0).Rows.Count > 0 Then 'SR Validación de Asignación de Sucursales a Empleados 24022006
                    If mValidate() = True Then
                        With objEmployees
                            .UdlFileName = gstrBackOfficeUDLName
                            .ID = mintEmployeeID
                            If mintEmployeeID > 0 Then
                                .ThirdPartyID = Me.grdListEmployees.Item(Me.grdListEmployees.CurrentCell.RowNumber, 1)
                            Else
                                .ThirdPartyID = mintThirdPartyID
                            End If

                            .ThirdParty.FirstName = Me.ThirdPartyBasicData1.txtFirstName.Text
                            .ThirdParty.LastName = Me.ThirdPartyBasicData1.txtLastName.Text
                            .ThirdParty.Address = Me.ThirdPartyBasicData1.txtAddress.Text
                            .ThirdParty.CountryID = Me.ThirdPartyBasicData1.lstCountry.SelectedValue
                            .ThirdParty.CityIataCode = Me.ThirdPartyBasicData1.lstCity.SelectedValue
                            .ThirdParty.DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                            .ThirdParty.DocumentTypeID = Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue
                            .ThirdParty.Email = Me.ThirdPartyBasicData1.txtEmail.Text
                            .ThirdParty.FaxNumber = Me.ThirdPartyBasicData1.txtFax.Text
                            .ThirdParty.MobilePhoneNumber = Me.ThirdPartyBasicData1.txtMobile.Text
                            .ThirdParty.PhoneNumber = Me.ThirdPartyBasicData1.txtPhone.Text
                            .ThirdParty.POBox = Me.ThirdPartyBasicData1.txtPOBox.Text
                            .ThirdParty.CodeDANE = Me.ThirdPartyBasicData1.txtCodeDANE.Text
                            If Not (Me.ThirdPartyBasicData1.TextBoxDV.Text = "") Then
                                .ThirdParty.MstrDigitVerification1 = Integer.Parse(Me.ThirdPartyBasicData1.TextBoxDV.Text)
                            End If
                            .ThirdParty.TaxPayerTypeID = Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedValue
                            .EmployeeTypeID = Me.EmployeeTypeID
                            .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                            .IsActive = Me.chkEnabled.Checked
                            .Amadeus = Me.txtAmadeus.Text
                            .Sabre = Me.txtSabre.Text

                            .sActividad = Me.ThirdPartyBasicData1.txtActividad.Text
                            .Actividad = Me.ThirdPartyBasicData1.txtActividad.Tag
                            .Naturaleza = Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem

                            If Me.txtReduceCommisionPercentage.Text = "" Then
                                .ReduceCommisionPercentage = 0
                            Else
                                .ReduceCommisionPercentage = CType(Me.txtReduceCommisionPercentage.Text, Decimal)
                            End If

                            If Me.txtFirstCommisionDays.Text = "" Then
                                .FirstCommisionDays = 0
                            Else
                                .FirstCommisionDays = CType(Me.txtFirstCommisionDays.Text, Integer)
                            End If

                            If Me.txtSecondCommisionDays.Text = "" Then
                                .SecondCommisionDays = 0
                            Else
                                .SecondCommisionDays = CType(Me.txtSecondCommisionDays.Text, Integer)
                            End If

                            .TravelAgencyBranches = mdsTravelAgencyBranches

                            .Save(gstrUsuario)
                        End With

                        Call gTlbActivateNavigation()

                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                        Call gTlbSaveToolBarState(Me.Name)

                        Call mLoadListEmployees()

                        Me.tabDetail.Enabled = False
                        Me.tabEmployees.SelectedTab = Me.tabList
                    End If

                Else
                    MsgBox("Debe ingresar la sucursal o sucursales a las que pertenece el empleado", MsgBoxStyle.Critical, "Creación Empleados")
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objEmployees = Nothing
            End Try
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If (Not IsNothing(Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem) AndAlso Not IsNothing(Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue) AndAlso Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem.ToString().Equals("Jurídica") AndAlso Not ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString().Equals("4")) Then
                MessageBox.Show("Para persona con naturaleza jurídica solo se permite Nit como tipo de documento. ", "Persona Jurídica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                mValidate = False
                Exit Function
            End If
            If Len(Me.ThirdPartyBasicData1.txtActividad.Text) = 0 Then
                MessageBox.Show("Falta digitar la actividad económica", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem) = 0 Then
                MessageBox.Show("Falta digitar la Naturaleza Jurídica", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtFirstName.Text) = 0 Then
                MessageBox.Show("Falta Digitar El Nombre", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtLastName.Text) = 0 Then
                If ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString().Equals("1") And ThirdPartyBasicData1.lsNaturaleza.SelectedItem.ToString().Equals("Natural") Then
                    MessageBox.Show("Falta Digitar Los Apellidos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                End If



            End If

            If Len(Me.ThirdPartyBasicData1.txtDocumentNumber.Text) = 0 Then
                MessageBox.Show("Falta Digitar Documento de Identificación", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtPhone.Text) = 0 Then
                MessageBox.Show("Falta Digitar teléfono de contacto del empleado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            'If Len(Me.ThirdPartyBasicData1.txtAddress.Text) = 0 Then
            '    MessageBox.Show("Falta Digitar Dirección de contacto", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            '    mValidate = False
            '    Exit Function
            'End If

            If Len(Me.ThirdPartyBasicData1.txtAddress.Text) < 8 Then
                MessageBox.Show("La dirección de contacto debe tener al menos 8 dígitos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtFirstCommisionDays.Text) = 0 Then
                MessageBox.Show("Falta Digitar el primer día de vencimiento de incentivos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.txtSecondCommisionDays.Text) = 0 Then
                MessageBox.Show("Falta Digitar el segundo día de vencimiento de incentivos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            'If Len(Me.ThirdPartyBasicData1.txtDocumentNumber.Text) > 0 And mintEmployeeID = 0 Then
            '  Dim intIndex As Integer

            '  For intIndex = 0 To mintRowCount
            '    If Me.grdListEmployees.Item(intIndex, 4) = Me.ThirdPartyBasicData1.txtDocumentNumber.Text Then
            '      MessageBox.Show("Empleado ya creado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            '      mValidate = False
            '      Exit Function
            '    End If
            '  Next
            'End If

            If Len(Me.txtReduceCommisionPercentage.Text) = 0 Then
                MessageBox.Show("Falta Digitar el porcentaje de redución del incentivo", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            ElseIf CType(Me.txtReduceCommisionPercentage.Text, Decimal) < 0 Then
                MessageBox.Show("El porcentaje de redución del incentivo debe ser mayor a cero", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Me.ThirdPartyBasicData1.lstCountry.SelectedValue = Nothing Then
                MessageBox.Show("Falta seleccionar el pais", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Me.ThirdPartyBasicData1.lstCity.SelectedValue = Nothing Then
                MessageBox.Show("Falta seleccionar la ciudad", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            If (Not Me.ThirdPartyBasicData1.validateDocumentNumber()) Then
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtDocumentNumber.Text) > 0 And mintEmployeeID = 0 Then
                Dim objEmployees As Employees.clsEmployees
                Dim dsListEmployees As DataSet

                objEmployees = New Employees.clsEmployees

                With objEmployees
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdParty.DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    .EmployeeTypeID = Me.EmployeeTypeID

                    dsListEmployees = .ListAll
                End With

                If Not IsDBNull(dsListEmployees) Then
                    If dsListEmployees.Tables.Count > 0 Then
                        If dsListEmployees.Tables(0).Rows.Count > 0 Then
                            MessageBox.Show(" El Empleado ya Existe", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                            mValidate = False
                            Exit Function
                        End If
                    End If
                End If
                objEmployees = Nothing
            End If
        End Function

        Private Sub Search()
            Dim objForm As New frmEmployeeSearch

            objForm.EmployeeTypeID = mintEmployeeTypeID
            objForm.ShowDialog()

            If Not IsNothing(objForm.dsEmployee) Then
                mintRowCount = objForm.dsEmployee.Tables(0).Rows.Count - 1

                Me.grdListEmployees.DataSource = objForm.dsEmployee.Tables(0)
                Me.grdListEmployees.TableStyles(0).MappingName = objForm.dsEmployee.Tables(0).TableName
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(1).MappingName = "ThirdPartyId"
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"
                Me.grdListEmployees.TableStyles(0).GridColumnStyles(4).MappingName = "DocumentNumber"

                objForm = Nothing
            Else
                MessageBox.Show("No se encontro ningun registro que cumpla con la condición solicitada", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub DeleteItem()
            Dim objEmployee As Employees.clsEmployees
            Dim intError As Integer

            objEmployee = New Employees.clsEmployees

            Try
                With objEmployee
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = Me.grdListEmployees.Item(Me.grdListEmployees.CurrentCell.RowNumber, 0)
                    .ThirdPartyID = Me.grdListEmployees.Item(Me.grdListEmployees.CurrentCell.RowNumber, 1)
                    .ThirdParty.DocumentNumber = Me.grdListEmployees.Item(Me.grdListEmployees.CurrentCell.RowNumber, 4)
                    intError = .Delete(gstrUsuario)

                    If intError > 0 Then
                        MessageBox.Show("No se puede eliminar el Empleado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        Call mLoadListEmployees()
                    End If
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objEmployee = Nothing
            End Try
        End Sub

        Private Sub tabEmployees_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabEmployees.SelectedIndexChanged
            If Me.tabEmployees.SelectedTab Is Me.tabDetail Then
                If Not IsNothing(Me.grdListEmployees.DataSource) Then
                    If Me.grdListEmployees.DataSource.Rows.Count > 0 Then
                        Call EditItem()
                    End If
                End If
            End If
        End Sub

        'Private Sub frmEmployees_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmEmployees_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub cmdAddTravelAgencyBranch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddTravelAgencyBranch.Click
            If Me.lstTravelAgencyBranches.Items.Count > 0 And Me.lstTravelAgencyBranches.SelectedItem <> Nothing Then
                Me.lstEmployeesTravelAgencyBranches.Items.Add(Me.lstTravelAgencyBranches.SelectedItem)

                Me.lstTravelAgencyBranches.Items.RemoveAt(Me.lstTravelAgencyBranches.SelectedIndex)
            End If
        End Sub

        Private Sub cmdAllTravelAgencyBranches_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAllTravelAgencyBranches.Click
            Dim intIndex As Integer

            If Me.lstTravelAgencyBranches.Items.Count > 0 Then
                For intIndex = 0 To Me.lstTravelAgencyBranches.Items.Count - 1
                    Me.lstEmployeesTravelAgencyBranches.Items.Add(Me.lstTravelAgencyBranches.Items.Item(intIndex))
                Next

                Me.lstTravelAgencyBranches.Items.Clear()
            End If
        End Sub

        Private Sub cmdDeleteTravelAgencyBranch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteTravelAgencyBranch.Click
            If Me.lstEmployeesTravelAgencyBranches.Items.Count > 0 And Me.lstEmployeesTravelAgencyBranches.SelectedItem <> Nothing Then
                Me.lstTravelAgencyBranches.Items.Add(Me.lstEmployeesTravelAgencyBranches.SelectedItem)

                Me.lstEmployeesTravelAgencyBranches.Items.RemoveAt(Me.lstEmployeesTravelAgencyBranches.SelectedIndex)
            End If
        End Sub

        Private Sub cmdDeleteAllTravelAgencyBranches_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteAllTravelAgencyBranches.Click
            Dim intIndex As Integer

            If Me.lstEmployeesTravelAgencyBranches.Items.Count > 0 Then
                For intIndex = 0 To Me.lstEmployeesTravelAgencyBranches.Items.Count - 1
                    Me.lstTravelAgencyBranches.Items.Add(Me.lstEmployeesTravelAgencyBranches.Items.Item(intIndex))
                Next

                Me.lstEmployeesTravelAgencyBranches.Items.Clear()
            End If
        End Sub

        Private Sub mListTravelAgencyBranches()
            Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBranches As DataSet
            Dim intIndex As Integer

            Try
                objTravelAgencyBranches.UdlFileName = gstrBackOfficeUDLName
                objTravelAgencyBranches.AgencyID = gintTravelAgencyID
                objTravelAgencyBranches.CompanyID = 0
                objTravelAgencyBranches.Name = ""
                dsTravelAgencyBranches = objTravelAgencyBranches.List

                Me.lstTravelAgencyBranches.DataSource = Nothing
                Me.lstTravelAgencyBranches.Items.Clear()

                For intIndex = 0 To dsTravelAgencyBranches.Tables(0).Rows.Count - 1
                    Me.lstTravelAgencyBranches.Items.Add(CType(dsTravelAgencyBranches.Tables(0).Rows(intIndex).Item("ID"), String) & Space(3) & dsTravelAgencyBranches.Tables(0).Rows(intIndex).Item("Name"))
                Next

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTravelAgencyBranches = Nothing
            End Try
        End Sub

        Private Sub CreateDataset()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsTravelAgencyBranches = New DataSet

            dtDataTable = New DataTable("TravelAgencyBranches")

            dcDataColumn = New DataColumn("EmployeeID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("TravelAgencyBranchID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsTravelAgencyBranches.Tables.Add(dtDataTable)
            dtDataTable = Nothing
            dcDataColumn = Nothing
        End Sub

        Private Sub ThirdPartyBasicData1_txtDocumentNumberLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles ThirdPartyBasicData1.txtDocumentNumberLeave
            Dim objThirdParty As New ThirdParties.clsThirdParties
            If (ThirdPartyBasicData1.validateDocumentNumber() AndAlso (ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString = "4")) Then


                ThirdPartyBasicData1.TextBoxDV.Text = ThirdPartyBasicData1.calculateVD(Me.ThirdPartyBasicData1.txtDocumentNumber.Text)


            End If
            With objThirdParty
                .UdlFileName = gstrBackOfficeUDLName
                .DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                .DocumentTypeID = Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue
                If .LoadByDocumentNumber() = True Then

                    mintThirdPartyID = .ID

                    Me.ThirdPartyBasicData1.txtFirstName.Text = .FirstName
                    Me.ThirdPartyBasicData1.txtLastName.Text = .LastName
                    Me.ThirdPartyBasicData1.txtAddress.Text = .Address

                    RemoveHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged
                    Me.ThirdPartyBasicData1.lstCountry.SelectedValue = .CountryID
                    AddHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged

                    RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                    Me.ThirdPartyBasicData1.lstCity.SelectedValue = .CityIataCode
                    AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged

                    Me.ThirdPartyBasicData1.txtEmail.Text = .Email
                    Me.ThirdPartyBasicData1.txtFax.Text = .FaxNumber
                    Me.ThirdPartyBasicData1.txtMobile.Text = .MobilePhoneNumber
                    Me.ThirdPartyBasicData1.txtPhone.Text = .PhoneNumber
                    Me.ThirdPartyBasicData1.txtPOBox.Text = .POBox
                    Me.ThirdPartyBasicData1.txtCodeDANE.Text = .CodeDANE
                    Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedValue = .TaxPayerTypeID


                End If
            End With

            objThirdParty = Nothing
        End Sub

        Private Sub ThirdPartyBasicData1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ThirdPartyBasicData1.Load

        End Sub
    End Class
End Namespace

