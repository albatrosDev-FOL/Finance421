Namespace Administration


    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class frmBusinessUnit
        Inherits IntegraMenuUserC.ucIntegraBase

        'Form overrides dispose to clean up the component list.
        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then
                    components.Dispose()
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBusinessUnit))
        Me.tabListDetail = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdList = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.cmdAllCC = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdDeleteCC = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdDeleteAllCC = New IntegraMenuUserC.uscIntegraBoton()
        Me.lstCCosto1 = New System.Windows.Forms.ListBox()
        Me.cmdAddCC = New IntegraMenuUserC.uscIntegraBoton()
        Me.lstCCosto = New System.Windows.Forms.ListBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdAllTravelAgencyBranches = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdDeleteTravelAgencyBranch = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdDeleteAllTravelAgencyBranches = New IntegraMenuUserC.uscIntegraBoton()
        Me.lstTravelAgencyBranches1 = New System.Windows.Forms.ListBox()
        Me.cmdAddTravelAgencyBranch = New IntegraMenuUserC.uscIntegraBoton()
        Me.lstTravelAgencyBranches = New System.Windows.Forms.ListBox()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.txtCode = New System.Windows.Forms.TextBox()
        Me.lblAddress = New IntegraMenuUserC.uscLabel()
        Me.lblName = New IntegraMenuUserC.uscLabel()
        Me.tabListDetail.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.GroupBox3.SuspendLayout
        Me.GroupBox2.SuspendLayout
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
        'tabListDetail
        '
        Me.tabListDetail.Controls.Add(Me.tabList)
        Me.tabListDetail.Controls.Add(Me.tabDetail)
        Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
        Me.tabListDetail.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabListDetail.Name = "tabListDetail"
        Me.tabListDetail.SelectedIndex = 0
        Me.tabListDetail.Size = New System.Drawing.Size(3073, 1464)
        Me.tabListDetail.TabIndex = 10
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdList)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(3057, 1416)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdList
        '
        Me.grdList.DataMember = ""
        Me.grdList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdList.Location = New System.Drawing.Point(0, 0)
        Me.grdList.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grdList.Name = "grdList"
        Me.grdList.ReadOnly = true
        Me.grdList.Size = New System.Drawing.Size(3057, 1416)
        Me.grdList.TabIndex = 0
        Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdList
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "ID"
        Me.DataGridTextBoxColumn1.Width = 0
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Código"
        Me.DataGridTextBoxColumn2.Width = 75
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Nombre"
        Me.DataGridTextBoxColumn3.Width = 150
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Sucursal"
        Me.DataGridTextBoxColumn4.Width = 150
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Centro de Costo"
        Me.DataGridTextBoxColumn5.Width = 150
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "TravelAgencyBranchesId"
        Me.DataGridTextBoxColumn6.Width = 0
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = ""
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.HeaderText = "CostCenterID"
        Me.DataGridTextBoxColumn7.Width = 0
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(3057, 1416)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.txtName)
        Me.GroupBox1.Controls.Add(Me.txtCode)
        Me.GroupBox1.Controls.Add(Me.lblAddress)
        Me.GroupBox1.Controls.Add(Me.lblName)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 8)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(3068, 1379)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.cmdAllCC)
        Me.GroupBox3.Controls.Add(Me.cmdDeleteCC)
        Me.GroupBox3.Controls.Add(Me.cmdDeleteAllCC)
        Me.GroupBox3.Controls.Add(Me.lstCCosto1)
        Me.GroupBox3.Controls.Add(Me.cmdAddCC)
        Me.GroupBox3.Controls.Add(Me.lstCCosto)
        Me.GroupBox3.Location = New System.Drawing.Point(34, 171)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox3.Size = New System.Drawing.Size(1932, 320)
        Me.GroupBox3.TabIndex = 40
        Me.GroupBox3.TabStop = false
        Me.GroupBox3.Text = "Centros de Costo"
        '
        'cmdAllCC
        '
        Me.cmdAllCC.Location = New System.Drawing.Point(938, 115)
        Me.cmdAllCC.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdAllCC.Name = "cmdAllCC"
        Me.cmdAllCC.Size = New System.Drawing.Size(70, 41)
        Me.cmdAllCC.TabIndex = 31
        Me.cmdAllCC.Text = ">>"
        '
        'cmdDeleteCC
        '
        Me.cmdDeleteCC.Location = New System.Drawing.Point(938, 162)
        Me.cmdDeleteCC.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdDeleteCC.Name = "cmdDeleteCC"
        Me.cmdDeleteCC.Size = New System.Drawing.Size(70, 41)
        Me.cmdDeleteCC.TabIndex = 32
        Me.cmdDeleteCC.Text = "<"
        '
        'cmdDeleteAllCC
        '
        Me.cmdDeleteAllCC.Location = New System.Drawing.Point(938, 210)
        Me.cmdDeleteAllCC.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdDeleteAllCC.Name = "cmdDeleteAllCC"
        Me.cmdDeleteAllCC.Size = New System.Drawing.Size(70, 41)
        Me.cmdDeleteAllCC.TabIndex = 33
        Me.cmdDeleteAllCC.Text = "<<"
        '
        'lstCCosto1
        '
        Me.lstCCosto1.ItemHeight = 26
        Me.lstCCosto1.Location = New System.Drawing.Point(57, 40)
        Me.lstCCosto1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.lstCCosto1.Name = "lstCCosto1"
        Me.lstCCosto1.ScrollAlwaysVisible = true
        Me.lstCCosto1.Size = New System.Drawing.Size(828, 238)
        Me.lstCCosto1.TabIndex = 33
        '
        'cmdAddCC
        '
        Me.cmdAddCC.Location = New System.Drawing.Point(938, 64)
        Me.cmdAddCC.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdAddCC.Name = "cmdAddCC"
        Me.cmdAddCC.Size = New System.Drawing.Size(70, 41)
        Me.cmdAddCC.TabIndex = 3
        Me.cmdAddCC.Text = ">"
        '
        'lstCCosto
        '
        Me.lstCCosto.ItemHeight = 26
        Me.lstCCosto.Location = New System.Drawing.Point(1060, 40)
        Me.lstCCosto.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.lstCCosto.Name = "lstCCosto"
        Me.lstCCosto.ScrollAlwaysVisible = true
        Me.lstCCosto.Size = New System.Drawing.Size(828, 238)
        Me.lstCCosto.TabIndex = 31
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmdAllTravelAgencyBranches)
        Me.GroupBox2.Controls.Add(Me.cmdDeleteTravelAgencyBranch)
        Me.GroupBox2.Controls.Add(Me.cmdDeleteAllTravelAgencyBranches)
        Me.GroupBox2.Controls.Add(Me.lstTravelAgencyBranches1)
        Me.GroupBox2.Controls.Add(Me.cmdAddTravelAgencyBranch)
        Me.GroupBox2.Controls.Add(Me.lstTravelAgencyBranches)
        Me.GroupBox2.Location = New System.Drawing.Point(34, 544)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox2.Size = New System.Drawing.Size(1932, 364)
        Me.GroupBox2.TabIndex = 39
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Sucursales"
        '
        'cmdAllTravelAgencyBranches
        '
        Me.cmdAllTravelAgencyBranches.Location = New System.Drawing.Point(938, 125)
        Me.cmdAllTravelAgencyBranches.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdAllTravelAgencyBranches.Name = "cmdAllTravelAgencyBranches"
        Me.cmdAllTravelAgencyBranches.Size = New System.Drawing.Size(70, 41)
        Me.cmdAllTravelAgencyBranches.TabIndex = 31
        Me.cmdAllTravelAgencyBranches.Text = ">>"
        '
        'cmdDeleteTravelAgencyBranch
        '
        Me.cmdDeleteTravelAgencyBranch.Location = New System.Drawing.Point(938, 176)
        Me.cmdDeleteTravelAgencyBranch.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdDeleteTravelAgencyBranch.Name = "cmdDeleteTravelAgencyBranch"
        Me.cmdDeleteTravelAgencyBranch.Size = New System.Drawing.Size(70, 41)
        Me.cmdDeleteTravelAgencyBranch.TabIndex = 32
        Me.cmdDeleteTravelAgencyBranch.Text = "<"
        '
        'cmdDeleteAllTravelAgencyBranches
        '
        Me.cmdDeleteAllTravelAgencyBranches.Location = New System.Drawing.Point(938, 222)
        Me.cmdDeleteAllTravelAgencyBranches.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdDeleteAllTravelAgencyBranches.Name = "cmdDeleteAllTravelAgencyBranches"
        Me.cmdDeleteAllTravelAgencyBranches.Size = New System.Drawing.Size(70, 41)
        Me.cmdDeleteAllTravelAgencyBranches.TabIndex = 33
        Me.cmdDeleteAllTravelAgencyBranches.Text = "<<"
        '
        'lstTravelAgencyBranches1
        '
        Me.lstTravelAgencyBranches1.ItemHeight = 26
        Me.lstTravelAgencyBranches1.Location = New System.Drawing.Point(57, 50)
        Me.lstTravelAgencyBranches1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.lstTravelAgencyBranches1.Name = "lstTravelAgencyBranches1"
        Me.lstTravelAgencyBranches1.ScrollAlwaysVisible = true
        Me.lstTravelAgencyBranches1.Size = New System.Drawing.Size(828, 264)
        Me.lstTravelAgencyBranches1.TabIndex = 33
        '
        'cmdAddTravelAgencyBranch
        '
        Me.cmdAddTravelAgencyBranch.Location = New System.Drawing.Point(938, 78)
        Me.cmdAddTravelAgencyBranch.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdAddTravelAgencyBranch.Name = "cmdAddTravelAgencyBranch"
        Me.cmdAddTravelAgencyBranch.Size = New System.Drawing.Size(70, 41)
        Me.cmdAddTravelAgencyBranch.TabIndex = 4
        Me.cmdAddTravelAgencyBranch.Text = ">"
        '
        'lstTravelAgencyBranches
        '
        Me.lstTravelAgencyBranches.ItemHeight = 26
        Me.lstTravelAgencyBranches.Location = New System.Drawing.Point(1060, 50)
        Me.lstTravelAgencyBranches.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.lstTravelAgencyBranches.Name = "lstTravelAgencyBranches"
        Me.lstTravelAgencyBranches.ScrollAlwaysVisible = true
        Me.lstTravelAgencyBranches.Size = New System.Drawing.Size(828, 264)
        Me.lstTravelAgencyBranches.TabIndex = 31
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(176, 90)
        Me.txtName.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtName.MaxLength = 50
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(987, 32)
        Me.txtName.TabIndex = 2
        '
        'txtCode
        '
        Me.txtCode.Location = New System.Drawing.Point(176, 38)
        Me.txtCode.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtCode.MaxLength = 5
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Size = New System.Drawing.Size(987, 32)
        Me.txtCode.TabIndex = 1
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = true
        Me.lblAddress.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblAddress.Location = New System.Drawing.Point(47, 96)
        Me.lblAddress.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(96, 26)
        Me.lblAddress.TabIndex = 36
        Me.lblAddress.Text = "Nombre:"
        Me.lblAddress.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblName
        '
        Me.lblName.AutoSize = true
        Me.lblName.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblName.Location = New System.Drawing.Point(47, 44)
        Me.lblName.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(87, 26)
        Me.lblName.TabIndex = 35
        Me.lblName.Text = "Código:"
        '
        'frmBusinessUnit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.tabListDetail)
        Me.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Name = "frmBusinessUnit"
        Me.Size = New System.Drawing.Size(3073, 1523)
        Me.Controls.SetChildIndex(Me.tabListDetail, 0)
        Me.tabListDetail.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.GroupBox3.ResumeLayout(false)
        Me.GroupBox2.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub

        Friend WithEvents tabListDetail As Windows.Forms.TabControl
        Friend WithEvents tabList As Windows.Forms.TabPage
        Friend WithEvents grdList As Windows.Forms.DataGrid
        Friend WithEvents tabDetail As Windows.Forms.TabPage
        Friend WithEvents GroupBox1 As Windows.Forms.GroupBox
        Friend WithEvents txtName As Windows.Forms.TextBox
        Friend WithEvents txtCode As Windows.Forms.TextBox
        Friend WithEvents lblAddress As IntegraMenuUserC.uscLabel
        Friend WithEvents lblName As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox2 As Windows.Forms.GroupBox
        Friend WithEvents cmdAllTravelAgencyBranches As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteTravelAgencyBranch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteAllTravelAgencyBranches As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lstTravelAgencyBranches1 As Windows.Forms.ListBox
        Friend WithEvents cmdAddTravelAgencyBranch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lstTravelAgencyBranches As Windows.Forms.ListBox
        Friend WithEvents DataGridTableStyle1 As Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents GroupBox3 As Windows.Forms.GroupBox
        Friend WithEvents cmdAllCC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteCC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteAllCC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lstCCosto1 As Windows.Forms.ListBox
        Friend WithEvents cmdAddCC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lstCCosto As Windows.Forms.ListBox
    End Class

End Namespace