Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmSearchConcepts
        Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents optDescription As System.Windows.Forms.RadioButton
        Friend WithEvents optAccountingDocument As System.Windows.Forms.RadioButton
        Friend WithEvents txtDescription As System.Windows.Forms.TextBox
        Friend WithEvents cboListAccountigDocument As System.Windows.Forms.ComboBox
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.optDescription = New System.Windows.Forms.RadioButton()
            Me.optAccountingDocument = New System.Windows.Forms.RadioButton()
            Me.txtDescription = New System.Windows.Forms.TextBox()
            Me.cboListAccountigDocument = New System.Windows.Forms.ComboBox()
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'optDescription
            '
            Me.optDescription.Location = New System.Drawing.Point(26, 22)
            Me.optDescription.Name = "optDescription"
            Me.optDescription.Size = New System.Drawing.Size(212, 28)
            Me.optDescription.TabIndex = 0
            Me.optDescription.Text = "Descripción   "
            '
            'optAccountingDocument
            '
            Me.optAccountingDocument.Location = New System.Drawing.Point(245, 22)
            Me.optAccountingDocument.Name = "optAccountingDocument"
            Me.optAccountingDocument.Size = New System.Drawing.Size(215, 28)
            Me.optAccountingDocument.TabIndex = 1
            Me.optAccountingDocument.Text = "Documento   "
            '
            'txtDescription
            '
            Me.txtDescription.Enabled = False
            Me.txtDescription.Location = New System.Drawing.Point(26, 57)
            Me.txtDescription.Name = "txtDescription"
            Me.txtDescription.Size = New System.Drawing.Size(212, 22)
            Me.txtDescription.TabIndex = 2
            '
            'cboListAccountigDocument
            '
            Me.cboListAccountigDocument.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListAccountigDocument.Enabled = False
            Me.cboListAccountigDocument.Location = New System.Drawing.Point(245, 57)
            Me.cboListAccountigDocument.Name = "cboListAccountigDocument"
            Me.cboListAccountigDocument.Size = New System.Drawing.Size(211, 24)
            Me.cboListAccountigDocument.TabIndex = 3
            '
            'cmdClose
            '
            Me.cmdClose.Location = New System.Drawing.Point(366, 88)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(90, 26)
            Me.cmdClose.TabIndex = 4
            Me.cmdClose.Text = "Cancelar"
            '
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(269, 88)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(90, 26)
            Me.cmdOK.TabIndex = 5
            Me.cmdOK.Text = "Aceptar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optAccountingDocument)
            Me.GroupBox1.Controls.Add(Me.cmdOK)
            Me.GroupBox1.Controls.Add(Me.optDescription)
            Me.GroupBox1.Controls.Add(Me.cmdClose)
            Me.GroupBox1.Controls.Add(Me.txtDescription)
            Me.GroupBox1.Controls.Add(Me.cboListAccountigDocument)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 3)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(466, 130)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Búsqueda Concepto"
            '
            'frmSearchConcepts
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(496, 146)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSearchConcepts"
            Me.Text = "Buscar"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Private mdsListConcepts As DataSet
#End Region

#Region "Properties"
        Public Property ListConcepts() As DataSet
            Get
                Return mdsListConcepts
            End Get
            Set(ByVal Value As DataSet)
                mdsListConcepts = Value
            End Set
        End Property
#End Region

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            Me.Close()
        End Sub

        Private Sub optDescription_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optDescription.CheckedChanged
            If Me.optDescription.Checked = True Then
                Me.txtDescription.Enabled = True
                Me.cboListAccountigDocument.Enabled = False
                Me.optAccountingDocument.Checked = False
            Else
                Me.txtDescription.Enabled = False
                Me.cboListAccountigDocument.Enabled = True
                Me.optAccountingDocument.Checked = True
            End If
        End Sub

        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
            Dim objConcepts As New Concepts.clsConcepts

            Try
                objConcepts.UdlFileName = gstrBackOfficeUDLName

                If Me.optDescription.Checked = True Then
                    objConcepts.Description = Me.txtDescription.Text
                    objConcepts.AccountDocumentID = 0
                Else
                    objConcepts.Description = ""
                    objConcepts.AccountDocumentID = Me.cboListAccountigDocument.SelectedValue
                End If

                Me.ListConcepts = objConcepts.List
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objConcepts = Nothing
                Me.Close()
            End Try
        End Sub

        Private Sub frmSearchConcepts_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gLoadComboBoxWithBasicTables("AccountingDocuments", Me.cboListAccountigDocument)
        End Sub

        Private Sub optAccountingDocument_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optAccountingDocument.CheckedChanged
            If Me.optAccountingDocument.Checked = True Then
                Me.txtDescription.Enabled = False
                Me.cboListAccountigDocument.Enabled = True
                Me.optDescription.Checked = False
            Else
                Me.txtDescription.Enabled = True
                Me.cboListAccountigDocument.Enabled = False
                Me.optDescription.Checked = True
            End If
        End Sub
    End Class
End Namespace

