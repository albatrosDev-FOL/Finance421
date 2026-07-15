Namespace Backoffice
    Public Class frmAccountsSearchCxP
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents optAccount As System.Windows.Forms.RadioButton
        Friend WithEvents optName As System.Windows.Forms.RadioButton
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdListAccounts As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.optAccount = New System.Windows.Forms.RadioButton()
            Me.optName = New System.Windows.Forms.RadioButton()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.grdListAccounts = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.GroupBox1.SuspendLayout()
            CType(Me.grdListAccounts, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optAccount)
            Me.GroupBox1.Controls.Add(Me.optName)
            Me.GroupBox1.Controls.Add(Me.txtValue)
            Me.GroupBox1.Controls.Add(Me.cmdSearch)
            Me.GroupBox1.Location = New System.Drawing.Point(6, 3)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(787, 56)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'optAccount
            '
            Me.optAccount.Checked = True
            Me.optAccount.Location = New System.Drawing.Point(470, 18)
            Me.optAccount.Name = "optAccount"
            Me.optAccount.Size = New System.Drawing.Size(164, 28)
            Me.optAccount.TabIndex = 3
            Me.optAccount.TabStop = True
            Me.optAccount.Text = "Numero de cuenta"
            '
            'optName
            '
            Me.optName.Location = New System.Drawing.Point(307, 18)
            Me.optName.Name = "optName"
            Me.optName.Size = New System.Drawing.Size(125, 28)
            Me.optName.TabIndex = 2
            Me.optName.Text = "Nombre"
            '
            'txtValue
            '
            Me.txtValue.Location = New System.Drawing.Point(19, 18)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(269, 22)
            Me.txtValue.TabIndex = 1
            '
            'cmdSearch
            '
            Me.cmdSearch.Location = New System.Drawing.Point(682, 18)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(90, 27)
            Me.cmdSearch.TabIndex = 0
            Me.cmdSearch.Text = "Buscar"
            '
            'grdListAccounts
            '
            Me.grdListAccounts.DataMember = ""
            Me.grdListAccounts.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListAccounts.Location = New System.Drawing.Point(6, 65)
            Me.grdListAccounts.Name = "grdListAccounts"
            Me.grdListAccounts.Size = New System.Drawing.Size(787, 147)
            Me.grdListAccounts.TabIndex = 1
            Me.grdListAccounts.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListAccounts
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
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
            Me.DataGridTextBoxColumn2.HeaderText = "Código Contable"
            Me.DataGridTextBoxColumn2.Width = 200
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn3.Width = 200
            '
            'frmAccountsSearchCxP
            '
            Me.AcceptButton = Me.cmdSearch
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(841, 242)
            Me.Controls.Add(Me.grdListAccounts)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmAccountsSearchCxP"
            Me.Text = "Buscar Cuentas Contables"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            CType(Me.grdListAccounts, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mobjAccount As Accounts.clsAccounts
        Private mblnOK As Boolean

        Public ReadOnly Property Account()
            Get
                Return mobjAccount
            End Get
        End Property

        Public Property OK() As Boolean
            Get
                Return mblnOK
            End Get
            Set(ByVal Value As Boolean)
                mblnOK = Value
            End Set
        End Property

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            Dim objAccounts As New Accounts.clsAccounts
            Dim dsAccounts As DataSet

            Try
                With objAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyID = gintTravelAgencyID
                    .AccountCode = ""
                    .Name = ""

                    If Me.optAccount.Checked = True Then
                        .AccountCode = Me.txtValue.Text
                    End If

                    If Me.optName.Checked = True Then
                        .Name = Me.txtValue.Text
                    End If



                    dsAccounts = .ListAffectables
                End With

                Me.grdListAccounts.DataSource = dsAccounts.Tables(0)
                Me.grdListAccounts.TableStyles(0).MappingName = dsAccounts.Tables(0).TableName
                Me.grdListAccounts.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListAccounts.TableStyles(0).GridColumnStyles(1).MappingName = "AccountCode"
                Me.grdListAccounts.TableStyles(0).GridColumnStyles(2).MappingName = "Name"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objAccounts = Nothing
            End Try
        End Sub

        Private Sub grdListAccounts_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListAccounts.DoubleClick
            Dim objAccount As New Accounts.clsAccounts

            Try
                With objAccount
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = Me.grdListAccounts.Item(Me.grdListAccounts.CurrentCell.RowNumber, 0)

                    .Load()

                    If .Affectable = True Or .ThirdParty = True Or .AccountCharacteristicID > 0 Then

                        mobjAccount = objAccount

                        Me.OK = True

                        Me.Close()
                    Else
                        MessageBox.Show("Cuenta no Afectable", "Errror!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Me.OK = False
            Finally
                objAccount = Nothing
            End Try
        End Sub

        Private Sub frmAccountsSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.OK = False
            txtValue.Focus()
        End Sub
    End Class

End Namespace
