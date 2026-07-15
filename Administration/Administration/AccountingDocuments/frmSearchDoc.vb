Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports DB_Component_V2
Namespace Administration
    Public Class frmSearchDoc
        'Inherits System.Windows.Forms.Form
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private mArrOptions As ArrayList

        Public Property Options As ArrayList
            Get
                Return mArrOptions
            End Get
            Set(value As ArrayList)
                mArrOptions = value
                Me.dgvOptions.DataSource = mArrOptions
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
        Friend WithEvents dgvOptions As System.Windows.Forms.DataGridView
        Friend WithEvents lblTipoDoc As System.Windows.Forms.Label
        Friend WithEvents cboTipoDoc As System.Windows.Forms.ComboBox
        Friend WithEvents lblSucursal As System.Windows.Forms.Label
        Friend WithEvents cboSucursal As System.Windows.Forms.ComboBox
        Friend WithEvents lblNroDocumento As System.Windows.Forms.Label
        Friend WithEvents txtNeoDocumento As System.Windows.Forms.TextBox
        Friend WithEvents btnOK As System.Windows.Forms.Button
        Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
        Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Private WithEvents CrystalReportViewer1 As CrystalDecisions.Windows.Forms.CrystalReportViewer

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSearchDoc))
            Me.dgvOptions = New System.Windows.Forms.DataGridView()
            Me.lblTipoDoc = New System.Windows.Forms.Label()
            Me.cboTipoDoc = New System.Windows.Forms.ComboBox()
            Me.lblSucursal = New System.Windows.Forms.Label()
            Me.cboSucursal = New System.Windows.Forms.ComboBox()
            Me.lblNroDocumento = New System.Windows.Forms.Label()
            Me.txtNeoDocumento = New System.Windows.Forms.TextBox()
            Me.btnOK = New System.Windows.Forms.Button()
            Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
            Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
            Me.CrystalReportViewer1 = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
            CType(Me.dgvOptions, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SplitContainer1.Panel1.SuspendLayout()
            Me.SplitContainer1.Panel2.SuspendLayout()
            Me.SplitContainer1.SuspendLayout()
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
            'dgvOptions
            '
            Me.dgvOptions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.dgvOptions.Location = New System.Drawing.Point(22, 120)
            Me.dgvOptions.Name = "dgvOptions"
            Me.dgvOptions.Size = New System.Drawing.Size(435, 220)
            Me.dgvOptions.TabIndex = 10
            '
            'lblTipoDoc
            '
            Me.lblTipoDoc.AutoSize = True
            Me.lblTipoDoc.Location = New System.Drawing.Point(19, 21)
            Me.lblTipoDoc.Name = "lblTipoDoc"
            Me.lblTipoDoc.Size = New System.Drawing.Size(86, 13)
            Me.lblTipoDoc.TabIndex = 11
            Me.lblTipoDoc.Text = "Tipo Documento"
            '
            'cboTipoDoc
            '
            Me.cboTipoDoc.FormattingEnabled = True
            Me.cboTipoDoc.Location = New System.Drawing.Point(84, 21)
            Me.cboTipoDoc.Name = "cboTipoDoc"
            Me.cboTipoDoc.Size = New System.Drawing.Size(200, 21)
            Me.cboTipoDoc.TabIndex = 12
            '
            'lblSucursal
            '
            Me.lblSucursal.AutoSize = True
            Me.lblSucursal.Location = New System.Drawing.Point(19, 59)
            Me.lblSucursal.Name = "lblSucursal"
            Me.lblSucursal.Size = New System.Drawing.Size(48, 13)
            Me.lblSucursal.TabIndex = 11
            Me.lblSucursal.Text = "Sucursal"
            '
            'cboSucursal
            '
            Me.cboSucursal.FormattingEnabled = True
            Me.cboSucursal.Location = New System.Drawing.Point(84, 59)
            Me.cboSucursal.Name = "cboSucursal"
            Me.cboSucursal.Size = New System.Drawing.Size(200, 21)
            Me.cboSucursal.TabIndex = 12
            '
            'lblNroDocumento
            '
            Me.lblNroDocumento.AutoSize = True
            Me.lblNroDocumento.Location = New System.Drawing.Point(19, 94)
            Me.lblNroDocumento.Name = "lblNroDocumento"
            Me.lblNroDocumento.Size = New System.Drawing.Size(48, 13)
            Me.lblNroDocumento.TabIndex = 11
            Me.lblNroDocumento.Text = "Sucursal"
            '
            'txtNeoDocumento
            '
            Me.txtNeoDocumento.Location = New System.Drawing.Point(84, 94)
            Me.txtNeoDocumento.Name = "txtNeoDocumento"
            Me.txtNeoDocumento.Size = New System.Drawing.Size(100, 20)
            Me.txtNeoDocumento.TabIndex = 13
            '
            'btnOK
            '
            Me.btnOK.Location = New System.Drawing.Point(191, 94)
            Me.btnOK.Name = "btnOK"
            Me.btnOK.Size = New System.Drawing.Size(75, 23)
            Me.btnOK.TabIndex = 14
            Me.btnOK.Text = "ok"
            Me.btnOK.UseVisualStyleBackColor = True
            '
            'SplitContainer1
            '
            Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.SplitContainer1.Location = New System.Drawing.Point(0, 56)
            Me.SplitContainer1.Name = "SplitContainer1"
            '
            'SplitContainer1.Panel1
            '
            Me.SplitContainer1.Panel1.Controls.Add(Me.lblTipoDoc)
            Me.SplitContainer1.Panel1.Controls.Add(Me.btnOK)
            Me.SplitContainer1.Panel1.Controls.Add(Me.dgvOptions)
            Me.SplitContainer1.Panel1.Controls.Add(Me.txtNeoDocumento)
            Me.SplitContainer1.Panel1.Controls.Add(Me.cboTipoDoc)
            Me.SplitContainer1.Panel1.Controls.Add(Me.cboSucursal)
            Me.SplitContainer1.Panel1.Controls.Add(Me.lblSucursal)
            Me.SplitContainer1.Panel1.Controls.Add(Me.lblNroDocumento)
            '
            'SplitContainer1.Panel2
            '
            Me.SplitContainer1.Panel2.Controls.Add(Me.PrintViewer)
            Me.SplitContainer1.Size = New System.Drawing.Size(1001, 437)
            Me.SplitContainer1.SplitterDistance = 494
            Me.SplitContainer1.TabIndex = 15
            '
            'PrintViewer
            '
            Me.PrintViewer.ActiveViewIndex = -1
            Me.PrintViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.PrintViewer.Cursor = System.Windows.Forms.Cursors.Default
            Me.PrintViewer.Dock = System.Windows.Forms.DockStyle.Fill
            Me.PrintViewer.Location = New System.Drawing.Point(0, 0)
            Me.PrintViewer.Name = "PrintViewer"
            Me.PrintViewer.ShowExportButton = False
            Me.PrintViewer.ShowGroupTreeButton = False
            Me.PrintViewer.ShowPrintButton = False
            Me.PrintViewer.ShowRefreshButton = False
            Me.PrintViewer.Size = New System.Drawing.Size(503, 437)
            Me.PrintViewer.TabIndex = 0
            '
            'CrystalReportViewer1
            '
            Me.CrystalReportViewer1.ActiveViewIndex = -1
            Me.CrystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.CrystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default
            Me.CrystalReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.CrystalReportViewer1.Location = New System.Drawing.Point(0, 0)
            Me.CrystalReportViewer1.Name = "PrintViewer"
            Me.CrystalReportViewer1.ShowExportButton = False
            Me.CrystalReportViewer1.ShowGroupTreeButton = False
            Me.CrystalReportViewer1.ShowPrintButton = False
            Me.CrystalReportViewer1.ShowRefreshButton = False
            Me.CrystalReportViewer1.Size = New System.Drawing.Size(1016, 485)
            Me.CrystalReportViewer1.TabIndex = 0
            '
            'frmSearchDoc
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.SplitContainer1)
            Me.Name = "frmSearchDoc"
            Me.Size = New System.Drawing.Size(1001, 493)
            Me.Controls.SetChildIndex(Me.SplitContainer1, 0)
            CType(Me.dgvOptions, System.ComponentModel.ISupportInitialize).EndInit()
            Me.SplitContainer1.Panel1.ResumeLayout(False)
            Me.SplitContainer1.Panel1.PerformLayout()
            Me.SplitContainer1.Panel2.ResumeLayout(False)
            CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.SplitContainer1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region


        Private Sub frmTRM_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.dgvOptions.Columns(0).Width = 200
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

                Case 10 'Salir
                    gTlbActivatedEdition()
                    gTlbActivateNavigation()
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub



    End Class
End Namespace

