Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmBudgetOfSales
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
        Private mintRowCount As Integer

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
        Friend WithEvents Básicos As System.Windows.Forms.GroupBox
        Friend WithEvents lblDescription As IntegraMenuUserC.uscLabel
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents txtCode As System.Windows.Forms.TextBox
        Friend WithEvents lblCode As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents tabBudgetOfSales As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents grdListBudgetOfSales As System.Windows.Forms.DataGrid
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.tabBudgetOfSales = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdListBudgetOfSales = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.Básicos = New System.Windows.Forms.GroupBox()
        Me.txtCode = New System.Windows.Forms.TextBox()
        Me.lblCode = New IntegraMenuUserC.uscLabel()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblDescription = New IntegraMenuUserC.uscLabel()
        Me.tabBudgetOfSales.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListBudgetOfSales,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.Básicos.SuspendLayout
        Me.SuspendLayout
        '
        'tabBudgetOfSales
        '
        Me.tabBudgetOfSales.Controls.Add(Me.tabList)
        Me.tabBudgetOfSales.Controls.Add(Me.tabDetail)
        Me.tabBudgetOfSales.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabBudgetOfSales.Location = New System.Drawing.Point(0, 75)
        Me.tabBudgetOfSales.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabBudgetOfSales.Name = "tabBudgetOfSales"
        Me.tabBudgetOfSales.SelectedIndex = 0
        Me.tabBudgetOfSales.Size = New System.Drawing.Size(1391, 791)
        Me.tabBudgetOfSales.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdListBudgetOfSales)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(1375, 743)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdListBudgetOfSales
        '
        Me.grdListBudgetOfSales.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListBudgetOfSales.DataMember = ""
        Me.grdListBudgetOfSales.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListBudgetOfSales.Location = New System.Drawing.Point(7, 6)
        Me.grdListBudgetOfSales.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdListBudgetOfSales.Name = "grdListBudgetOfSales"
        Me.grdListBudgetOfSales.Size = New System.Drawing.Size(1361, 727)
        Me.grdListBudgetOfSales.TabIndex = 0
        Me.grdListBudgetOfSales.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListBudgetOfSales
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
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
        Me.DataGridTextBoxColumn2.HeaderText = "Empleado"
        Me.DataGridTextBoxColumn2.Width = 250
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Total Presupuesto"
        Me.DataGridTextBoxColumn3.Width = 75
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.Básicos)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(1375, 714)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'Básicos
        '
        Me.Básicos.Controls.Add(Me.txtCode)
        Me.Básicos.Controls.Add(Me.lblCode)
        Me.Básicos.Controls.Add(Me.txtName)
        Me.Básicos.Controls.Add(Me.lblDescription)
        Me.Básicos.Location = New System.Drawing.Point(7, 2)
        Me.Básicos.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Básicos.Name = "Básicos"
        Me.Básicos.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Básicos.Size = New System.Drawing.Size(537, 180)
        Me.Básicos.TabIndex = 0
        Me.Básicos.TabStop = false
        '
        'txtCode
        '
        Me.txtCode.Enabled = false
        Me.txtCode.Location = New System.Drawing.Point(171, 46)
        Me.txtCode.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Size = New System.Drawing.Size(82, 32)
        Me.txtCode.TabIndex = 0
        '
        'lblCode
        '
        Me.lblCode.AutoSize = true
        Me.lblCode.Location = New System.Drawing.Point(24, 50)
        Me.lblCode.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCode.Name = "lblCode"
        Me.lblCode.Size = New System.Drawing.Size(87, 26)
        Me.lblCode.TabIndex = 2
        Me.lblCode.Text = "Código:"
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(171, 98)
        Me.txtName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(342, 32)
        Me.txtName.TabIndex = 1
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = true
        Me.lblDescription.Location = New System.Drawing.Point(24, 104)
        Me.lblDescription.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(126, 26)
        Me.lblDescription.TabIndex = 0
        Me.lblDescription.Text = "Descripción"
        '
        'frmBudgetOfSales
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.ClientSize = New System.Drawing.Size(1391, 866)
        Me.Controls.Add(Me.tabBudgetOfSales)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmBudgetOfSales"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Presupuesto de Ventas"
        Me.Controls.SetChildIndex(Me.tabBudgetOfSales, 0)
        Me.tabBudgetOfSales.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListBudgetOfSales,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.Básicos.ResumeLayout(false)
        Me.Básicos.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmBudgetOfSales_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call ListGrilla()
        End Sub

        Function ListGrilla()
            Dim objBasicTables As New BasicTables.clsBasicTable
            Dim dsBasicTable As New DataSet

            Try
                objBasicTables.UdlFileName = gstrBackOfficeUDLName

                dsBasicTable = objBasicTables.List
                mintRowCount = dsBasicTable.Tables(0).Rows.Count - 1

                Me.grdListBudgetOfSales.DataSource = dsBasicTable.Tables(0)
                Me.grdListBudgetOfSales.TableStyles(0).MappingName = dsBasicTable.Tables(0).TableName
                Me.grdListBudgetOfSales.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListBudgetOfSales.TableStyles(0).GridColumnStyles(1).MappingName = "Name"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBasicTables = Nothing
            End Try
        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListBudgetOfSales)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListBudgetOfSales)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListBudgetOfSales, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListBudgetOfSales, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()
                    Me.tabBudgetOfSales.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Me.tabBudgetOfSales.SelectedTab = Me.tabList
                Case 9 ' Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub

        Private Sub NewItem()
            Me.txtCode.Text = 0
            Me.txtName.Text = ""

            Me.tabBudgetOfSales.SelectedTab = Me.tabDetail
        End Sub

        Private Sub EditItem()
            Dim objBasicTables As New BasicTables.clsBasicTable

            Try
                objBasicTables.UdlFileName = gstrBackOfficeUDLName

                With objBasicTables
                    .Load()
                    Me.txtCode.Text = .ID
                    Me.txtName.Text = .Name
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBasicTables = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objBasicTables As New BasicTables.clsBasicTable

            Try
                objBasicTables.UdlFileName = gstrBackOfficeUDLName

                objBasicTables.ID = Me.txtCode.Text
                objBasicTables.Name = Me.txtName.Text

                objBasicTables.Save(gstrUsuario)

                Call ListGrilla()

                Me.tabBudgetOfSales.SelectedTab = Me.tabList

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBasicTables = Nothing
            End Try
        End Sub

        Private Sub Search()

        End Sub

        Private Sub DeleteItem()

        End Sub
    End Class
End Namespace

