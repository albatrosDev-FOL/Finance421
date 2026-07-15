Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmSearchAccounts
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
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents optAll As System.Windows.Forms.RadioButton
        Friend WithEvents optAccountsName As System.Windows.Forms.RadioButton
        Friend WithEvents optAccounts As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.optAccounts = New System.Windows.Forms.RadioButton()
            Me.optAccountsName = New System.Windows.Forms.RadioButton()
            Me.optAll = New System.Windows.Forms.RadioButton()
            Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtValue)
            Me.GroupBox1.Controls.Add(Me.optAccounts)
            Me.GroupBox1.Controls.Add(Me.optAccountsName)
            Me.GroupBox1.Controls.Add(Me.optAll)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 0)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(687, 90)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'txtValue
            '
            Me.txtValue.Location = New System.Drawing.Point(19, 57)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(653, 22)
            Me.txtValue.TabIndex = 4
            '
            'optAccounts
            '
            Me.optAccounts.Location = New System.Drawing.Point(19, 21)
            Me.optAccounts.Name = "optAccounts"
            Me.optAccounts.Size = New System.Drawing.Size(125, 28)
            Me.optAccounts.TabIndex = 3
            Me.optAccounts.Text = "Cuenta"
            '
            'optAccountsName
            '
            Me.optAccountsName.Location = New System.Drawing.Point(169, 21)
            Me.optAccountsName.Name = "optAccountsName"
            Me.optAccountsName.Size = New System.Drawing.Size(227, 28)
            Me.optAccountsName.TabIndex = 1
            Me.optAccountsName.Text = "Nombre Cuenta"
            '
            'optAll
            '
            Me.optAll.Checked = True
            Me.optAll.Location = New System.Drawing.Point(418, 21)
            Me.optAll.Name = "optAll"
            Me.optAll.Size = New System.Drawing.Size(254, 28)
            Me.optAll.TabIndex = 0
            Me.optAll.TabStop = True
            Me.optAll.Text = "Ver Todos Los Registros"
            '
            'cmdAceptar
            '
            Me.cmdAceptar.Location = New System.Drawing.Point(503, 96)
            Me.cmdAceptar.Name = "cmdAceptar"
            Me.cmdAceptar.Size = New System.Drawing.Size(90, 26)
            Me.cmdAceptar.TabIndex = 8
            Me.cmdAceptar.Text = "Aceptar"
            '
            'cmdClose
            '
            Me.cmdClose.Location = New System.Drawing.Point(600, 96)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(90, 26)
            Me.cmdClose.TabIndex = 7
            Me.cmdClose.Text = "Cancelar"
            '
            'frmSearchAccounts
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(703, 137)
            Me.Controls.Add(Me.cmdAceptar)
            Me.Controls.Add(Me.cmdClose)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSearchAccounts"
            Me.Text = "Buscar"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Private mdsAccounts As DataSet
#End Region

#Region "Properties"
        Public Property Accounts() As DataSet
            Get
                Return mdsAccounts
            End Get
            Set(ByVal Value As DataSet)
                mdsAccounts = Value
            End Set
        End Property
#End Region

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            Me.Accounts = Nothing
            Me.Close()
        End Sub

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click
            If Me.optAccountsName.Checked = False And _
               Me.optAccounts.Checked = False And _
               Me.optAll.Checked = False Then
                MessageBox.Show("Debe Selecionar un Criterio de busqueda!!", "Error BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ElseIf Len(Me.txtValue.Text) = 0 And Me.optAll.Checked = False Then
                MessageBox.Show("Debe digitar el valor a buscar!!", "Error BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                Dim objAccounts As New Accounts.clsAccounts
                Try
                    With objAccounts
                        .UdlFileName = gstrBackOfficeUDLName
                        .TravelAgencyID = gintTravelAgencyID
                        .Name = ""
                        .AccountCode = ""

                        If Me.optAccounts.Checked = True Then
                            .AccountCode = Trim(Me.txtValue.Text)
                        End If

                        If Me.optAccountsName.Checked = True Then
                            .Name = Trim(Me.txtValue.Text)
                        End If

                        mdsAccounts = .ListAll
                    End With
                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objAccounts = Nothing
                End Try

                Me.Close()
            End If
        End Sub
    End Class
End Namespace

