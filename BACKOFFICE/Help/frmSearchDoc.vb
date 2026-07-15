Imports System.Windows.Forms
Imports DB_Component_V2
Namespace Backoffice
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
        Friend WithEvents dgvOptions As System.Windows.Forms.DataGrid
        Friend WithEvents lblTipoDoc As System.Windows.Forms.Label
        Friend WithEvents cboTipoDoc As System.Windows.Forms.ComboBox
        Friend WithEvents lblSucursal As System.Windows.Forms.Label
        Friend WithEvents cboSucursal As System.Windows.Forms.ComboBox
        Protected WithEvents lblNroDocumento As System.Windows.Forms.Label
        Friend WithEvents txtNeoDocumento As System.Windows.Forms.TextBox
        Friend WithEvents btnOK As System.Windows.Forms.Button
        Friend WithEvents CheckBox3 As System.Windows.Forms.CheckBox
        Friend WithEvents CheckBox2 As System.Windows.Forms.CheckBox
        Friend WithEvents CheckBox1 As System.Windows.Forms.CheckBox
        Private mintRowCount As Integer
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSearchDoc))
            Me.dgvOptions = New System.Windows.Forms.DataGrid()
            Me.lblTipoDoc = New System.Windows.Forms.Label()
            Me.cboTipoDoc = New System.Windows.Forms.ComboBox()
            Me.lblSucursal = New System.Windows.Forms.Label()
            Me.cboSucursal = New System.Windows.Forms.ComboBox()
            Me.lblNroDocumento = New System.Windows.Forms.Label()
            Me.txtNeoDocumento = New System.Windows.Forms.TextBox()
            Me.btnOK = New System.Windows.Forms.Button()
            Me.CheckBox3 = New System.Windows.Forms.CheckBox()
            Me.CheckBox2 = New System.Windows.Forms.CheckBox()
            Me.CheckBox1 = New System.Windows.Forms.CheckBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            CType(Me.dgvOptions, System.ComponentModel.ISupportInitialize).BeginInit()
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
            'dgvOptions
            '
            Me.dgvOptions.CaptionFont = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.dgvOptions.DataMember = ""
            Me.dgvOptions.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dgvOptions.Location = New System.Drawing.Point(19, 239)
            Me.dgvOptions.Name = "dgvOptions"
            Me.dgvOptions.PreferredColumnWidth = 90
            Me.dgvOptions.ReadOnly = True
            Me.dgvOptions.Size = New System.Drawing.Size(513, 413)
            Me.dgvOptions.TabIndex = 0
            '
            'lblTipoDoc
            '
            Me.lblTipoDoc.AutoSize = True
            Me.lblTipoDoc.Location = New System.Drawing.Point(19, 25)
            Me.lblTipoDoc.Name = "lblTipoDoc"
            Me.lblTipoDoc.Size = New System.Drawing.Size(86, 13)
            Me.lblTipoDoc.TabIndex = 11
            Me.lblTipoDoc.Text = "Tipo Documento"
            '
            'cboTipoDoc
            '
            Me.cboTipoDoc.FormattingEnabled = True
            Me.cboTipoDoc.Location = New System.Drawing.Point(111, 22)
            Me.cboTipoDoc.Name = "cboTipoDoc"
            Me.cboTipoDoc.Size = New System.Drawing.Size(209, 21)
            Me.cboTipoDoc.TabIndex = 12
            '
            'lblSucursal
            '
            Me.lblSucursal.AutoSize = True
            Me.lblSucursal.Location = New System.Drawing.Point(19, 90)
            Me.lblSucursal.Name = "lblSucursal"
            Me.lblSucursal.Size = New System.Drawing.Size(48, 13)
            Me.lblSucursal.TabIndex = 11
            Me.lblSucursal.Text = "Sucursal"
            '
            'cboSucursal
            '
            Me.cboSucursal.FormattingEnabled = True
            Me.cboSucursal.Location = New System.Drawing.Point(111, 87)
            Me.cboSucursal.Name = "cboSucursal"
            Me.cboSucursal.Size = New System.Drawing.Size(209, 21)
            Me.cboSucursal.TabIndex = 12
            '
            'lblNroDocumento
            '
            Me.lblNroDocumento.AutoSize = True
            Me.lblNroDocumento.Location = New System.Drawing.Point(19, 59)
            Me.lblNroDocumento.Name = "lblNroDocumento"
            Me.lblNroDocumento.Size = New System.Drawing.Size(62, 13)
            Me.lblNroDocumento.TabIndex = 11
            Me.lblNroDocumento.Text = "Documento"
            '
            'txtNeoDocumento
            '
            Me.txtNeoDocumento.Location = New System.Drawing.Point(111, 56)
            Me.txtNeoDocumento.Name = "txtNeoDocumento"
            Me.txtNeoDocumento.Size = New System.Drawing.Size(209, 20)
            Me.txtNeoDocumento.TabIndex = 13
            '
            'btnOK
            '
            Me.btnOK.Location = New System.Drawing.Point(441, 113)
            Me.btnOK.Name = "btnOK"
            Me.btnOK.Size = New System.Drawing.Size(66, 23)
            Me.btnOK.TabIndex = 14
            Me.btnOK.Text = "Buscar"
            Me.btnOK.UseVisualStyleBackColor = True
            '
            'CheckBox3
            '
            Me.CheckBox3.AutoSize = True
            Me.CheckBox3.Location = New System.Drawing.Point(326, 90)
            Me.CheckBox3.Name = "CheckBox3"
            Me.CheckBox3.Size = New System.Drawing.Size(120, 17)
            Me.CheckBox3.TabIndex = 17
            Me.CheckBox3.Text = "Todas la sucursales"
            Me.CheckBox3.UseVisualStyleBackColor = True
            '
            'CheckBox2
            '
            Me.CheckBox2.AutoSize = True
            Me.CheckBox2.Location = New System.Drawing.Point(326, 24)
            Me.CheckBox2.Name = "CheckBox2"
            Me.CheckBox2.Size = New System.Drawing.Size(173, 17)
            Me.CheckBox2.TabIndex = 16
            Me.CheckBox2.Text = "Todos los tipos de documentos"
            Me.CheckBox2.UseVisualStyleBackColor = True
            '
            'CheckBox1
            '
            Me.CheckBox1.AutoSize = True
            Me.CheckBox1.Location = New System.Drawing.Point(326, 59)
            Me.CheckBox1.Name = "CheckBox1"
            Me.CheckBox1.Size = New System.Drawing.Size(133, 17)
            Me.CheckBox1.TabIndex = 15
            Me.CheckBox1.Text = "Todos los documentos"
            Me.CheckBox1.UseVisualStyleBackColor = True
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.lblTipoDoc)
            Me.GroupBox1.Controls.Add(Me.btnOK)
            Me.GroupBox1.Controls.Add(Me.CheckBox1)
            Me.GroupBox1.Controls.Add(Me.cboSucursal)
            Me.GroupBox1.Controls.Add(Me.CheckBox3)
            Me.GroupBox1.Controls.Add(Me.lblSucursal)
            Me.GroupBox1.Controls.Add(Me.cboTipoDoc)
            Me.GroupBox1.Controls.Add(Me.CheckBox2)
            Me.GroupBox1.Controls.Add(Me.txtNeoDocumento)
            Me.GroupBox1.Controls.Add(Me.lblNroDocumento)
            Me.GroupBox1.Location = New System.Drawing.Point(19, 73)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(513, 160)
            Me.GroupBox1.TabIndex = 18
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Filtros:"
            '
            'frmSearchDoc
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.dgvOptions)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmSearchDoc"
            Me.Size = New System.Drawing.Size(569, 666)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.dgvOptions, 0)
            CType(Me.dgvOptions, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region


        Private Sub frmTRM_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

        Private Sub btnOK_Click(sender As System.Object, e As System.EventArgs) Handles btnOK.Click
            ListGrilla()
        End Sub

        Sub ListGrilla()
            Dim objConcepts As New AccountingDocuments.clsDocuments
            Dim dsConcepts As DataSet

            Try
                objConcepts.UdlFileName = gstrBackOfficeUDLName
                objConcepts.AccountDocumentType = 0
                objConcepts.AgencyBranchID = 0
                objConcepts.DocumentNumber = 0
                dsConcepts = objConcepts.List

                mintRowCount = dsConcepts.Tables(0).Rows.Count - 1

                Me.dgvOptions.DataSource = dsConcepts.Tables(0)
                'Me.dgvOptions.TableStyles(0).GridColumnStyles(0).MappingName = "Documento"
                'Me.dgvOptions.TableStyles(0).GridColumnStyles(1).MappingName = "Agencia"
                'Me.dgvOptions.TableStyles(0).GridColumnStyles(2).MappingName = "Tipo"
                'Me.dgvOptions.TableStyles(0).GridColumnStyles(3).MappingName = "Estado"
                'Me.dgvOptions.TableStyles(0).GridColumnStyles(4).MappingName = "Fecha"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objConcepts = Nothing
                dsConcepts = Nothing
            End Try
        End Sub

        Private Sub SplitContainer1_Panel1_Paint(sender As System.Object, e As System.Windows.Forms.PaintEventArgs)

        End Sub

        Private Sub dgvOptions_DoubleClick(sender As Object, e As System.EventArgs) Handles dgvOptions.DoubleClick
            Dim TipoDocument As String
            TipoDocument = dgvOptions.Item(dgvOptions.CurrentCell.RowNumber, 2)
            If TipoDocument = "Recibo de Caja" Then
                Dim Reportes As New ReportDocuments
                Reportes.TipoDoc = 4
                Reportes.Doc = dgvOptions.Item(dgvOptions.CurrentCell.RowNumber, 0)
                Reportes.Branch = 1
                Reportes.ShowDialog()
            End If
            
        End Sub

        Private Sub dgvOptions_Navigate(sender As System.Object, ne As System.Windows.Forms.NavigateEventArgs) Handles dgvOptions.Navigate

        End Sub


    End Class
End Namespace

