Namespace Backoffice
    Public Class frmAccountsSearchc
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
        Friend WithEvents cmdExit As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cmdExit = New IntegraMenuUserC.uscIntegraBoton()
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
            Me.GroupBox1.Controls.Add(Me.cmdExit)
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
            'cmdExit
            '
            Me.cmdExit.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.cmdExit.Location = New System.Drawing.Point(691, 18)
            Me.cmdExit.Name = "cmdExit"
            Me.cmdExit.Size = New System.Drawing.Size(77, 27)
            Me.cmdExit.TabIndex = 4
            Me.cmdExit.Text = "Cancelar"
            '
            'optAccount
            '
            Me.optAccount.Checked = True
            Me.optAccount.Location = New System.Drawing.Point(413, 18)
            Me.optAccount.Name = "optAccount"
            Me.optAccount.Size = New System.Drawing.Size(163, 28)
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
            Me.cmdSearch.Location = New System.Drawing.Point(595, 18)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(77, 27)
            Me.cmdSearch.TabIndex = 0
            Me.cmdSearch.Text = "Aceptar"
            '
            'grdListAccounts
            '
            Me.grdListAccounts.DataMember = ""
            Me.grdListAccounts.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListAccounts.Location = New System.Drawing.Point(6, 65)
            Me.grdListAccounts.Name = "grdListAccounts"
            Me.grdListAccounts.ReadOnly = True
            Me.grdListAccounts.Size = New System.Drawing.Size(787, 212)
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
            'frmAccountsSearchc
            '
            Me.AcceptButton = Me.cmdSearch
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.CancelButton = Me.cmdExit
            Me.ClientSize = New System.Drawing.Size(820, 289)
            Me.Controls.Add(Me.grdListAccounts)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmAccountsSearchc"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Buscar Cuentas Contables"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            CType(Me.grdListAccounts, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mobjAccount As Accounts.clsAccounts
        Private mMostrarTodas As MostrarCuentasEnum
        Public Enum MostrarCuentasEnum
            MenosInactivas
            Todas
        End Enum
        Public Property objAccount() As Accounts.clsAccounts
            Get
                Return mobjAccount
            End Get
            Set(ByVal Value As Accounts.clsAccounts)
                mobjAccount = Value
            End Set
        End Property
        Public WriteOnly Property MostrarTodas() As MostrarCuentasEnum
            Set(ByVal Value As MostrarCuentasEnum)
                mMostrarTodas = Value
            End Set
        End Property


        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            'Dim objAccounts As New Accounts.clsAccounts
            Dim dsAccounts As DataSet

            Try
                With mobjAccount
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


                    Select Case mMostrarTodas
                        Case MostrarCuentasEnum.MenosInactivas
                            dsAccounts = .List
                        Case MostrarCuentasEnum.Todas
                            dsAccounts = .ListAll
                    End Select

                End With

                Me.grdListAccounts.DataSource = dsAccounts.Tables(0)
                Me.grdListAccounts.TableStyles(0).MappingName = dsAccounts.Tables(0).TableName
                Me.grdListAccounts.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListAccounts.TableStyles(0).GridColumnStyles(1).MappingName = "AccountCode"
                Me.grdListAccounts.TableStyles(0).GridColumnStyles(2).MappingName = "Name"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                'objAccounts = Nothing
            End Try
        End Sub

        Private Sub cmdExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdExit.Click

            Try
                With objAccount
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = Me.grdListAccounts.Item(Me.grdListAccounts.CurrentCell.RowNumber, 0)

                    If mMostrarTodas.MenosInactivas Then
                        .Load()
                    Else
                        .LoadInactive()

                    End If
                    mobjAccount = objAccount
                End With

                Me.Close()

            Catch ex As Exception
                'MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                'objAccount = Nothing
            End Try


            Me.Close()


        End Sub

        Private Sub grdListAccounts_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListAccounts.DoubleClick

            Dim oo As Object
            Dim ii As System.EventArgs
            cmdExit_Click(oo, ii)

        End Sub

        Private Sub frmAccountsSearchc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            txtValue.Focus()
        End Sub
    End Class

End Namespace
