Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmNewCustomerCCard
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
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents cboBank As System.Windows.Forms.ComboBox
        Friend WithEvents txtCCardNumber As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents txtowner As System.Windows.Forms.TextBox
        Friend WithEvents Propietario As System.Windows.Forms.Label
        Friend WithEvents cboCCardClass As System.Windows.Forms.ComboBox
        Friend WithEvents cmdOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdCancel As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.cboBank = New System.Windows.Forms.ComboBox()
            Me.txtCCardNumber = New System.Windows.Forms.TextBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.cboCCardClass = New System.Windows.Forms.ComboBox()
            Me.Propietario = New IntegraMenuUserC.uscLabel()
            Me.txtowner = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'cboBank
            '
            Me.cboBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboBank.Location = New System.Drawing.Point(19, 37)
            Me.cboBank.Name = "cboBank"
            Me.cboBank.Size = New System.Drawing.Size(135, 24)
            Me.cboBank.TabIndex = 0
            '
            'txtCCardNumber
            '
            Me.txtCCardNumber.Location = New System.Drawing.Point(163, 37)
            Me.txtCCardNumber.MaxLength = 4
            Me.txtCCardNumber.Name = "txtCCardNumber"
            Me.txtCCardNumber.Size = New System.Drawing.Size(173, 22)
            Me.txtCCardNumber.TabIndex = 1
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.cboCCardClass)
            Me.GroupBox1.Controls.Add(Me.Propietario)
            Me.GroupBox1.Controls.Add(Me.txtowner)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.txtCCardNumber)
            Me.GroupBox1.Controls.Add(Me.cboBank)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(650, 78)
            Me.GroupBox1.TabIndex = 2
            Me.GroupBox1.TabStop = False
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(357, 18)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(96, 19)
            Me.Label4.TabIndex = 11
            Me.Label4.Text = "Clase"
            '
            'cboCCardClass
            '
            Me.cboCCardClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCCardClass.Location = New System.Drawing.Point(357, 37)
            Me.cboCCardClass.Name = "cboCCardClass"
            Me.cboCCardClass.Size = New System.Drawing.Size(116, 24)
            Me.cboCCardClass.TabIndex = 8
            '
            'Propietario
            '
            Me.Propietario.Location = New System.Drawing.Point(482, 18)
            Me.Propietario.Name = "Propietario"
            Me.Propietario.Size = New System.Drawing.Size(120, 19)
            Me.Propietario.TabIndex = 7
            Me.Propietario.Text = "Tarjeta Habiente"
            '
            'txtowner
            '
            Me.txtowner.Location = New System.Drawing.Point(482, 37)
            Me.txtowner.Name = "txtowner"
            Me.txtowner.Size = New System.Drawing.Size(154, 22)
            Me.txtowner.TabIndex = 6
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(163, 18)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(191, 19)
            Me.Label3.TabIndex = 5
            Me.Label3.Text = "Numero (últimos 4 digitos)"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(19, 18)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(120, 19)
            Me.Label2.TabIndex = 4
            Me.Label2.Text = "Entidad"
            '
            'cmdCancel
            '
            Me.cmdCancel.Location = New System.Drawing.Point(545, 86)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(90, 26)
            Me.cmdCancel.TabIndex = 10
            Me.cmdCancel.Text = "Cancelar"
            '
            'cmdOk
            '
            Me.cmdOk.Location = New System.Drawing.Point(448, 86)
            Me.cmdOk.Name = "cmdOk"
            Me.cmdOk.Size = New System.Drawing.Size(90, 26)
            Me.cmdOk.TabIndex = 9
            Me.cmdOk.Text = "Aceptar"
            '
            'frmNewCustomerCCard
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(677, 153)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdCancel)
            Me.Controls.Add(Me.cmdOk)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmNewCustomerCCard"
            Me.Text = "Nueva Tarjeta de Credito"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Public CustomerID As Integer
        Public CCOwner As String
        Public bCancel As Boolean
        Public CCardId As Integer

        Private Sub frmNewCustomerCCard_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            mLoadComboBoxWithBasicTables("Banks", cboBank)
            mLoadComboBoxWithBasicTables("PaymentCardClasses", cboCCardClass)

        End Sub
        Private Function ListBasicTable(ByVal strTableName As String) As DataSet
            Dim objBasicTables As New BasicTables.clsBasicTable
            Dim dsThirdParty As New DataSet

            Try
                objBasicTables.UdlFileName = gstrBackOfficeUDLName
                objBasicTables.TableName = strTableName
                objBasicTables.Name = ""

                dsThirdParty = objBasicTables.List

                Return dsThirdParty
            Catch ex As Exception
                MessageBox.Show("Imposible traer listado", Me.Text)
            Finally
                objBasicTables = Nothing
            End Try
        End Function

        Public Sub mLoadComboBoxWithBasicTables(ByVal strTableName As String, ByRef objComboBox As ComboBox)
            objComboBox.DataSource = Nothing
            objComboBox.Items.Clear()
            objComboBox.DataSource = ListBasicTable(strTableName).Tables(0)
            objComboBox.DisplayMember = "Name"
            objComboBox.ValueMember = "ID"
        End Sub
        Public CardClass As String
        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click
            Dim objCustomerCards As New Customer.clsCards
            Const CREDITCARDTYPE As Integer = 2
            Const DUMMY_ID As Integer = 0
            Try
                If Len(Me.txtCCardNumber.Text) <> 4 Then
                    MessageBox.Show("El número de la tarjeta debe contener 4 digitos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
                objCustomerCards.UdlFileName = gstrBackOfficeUDLName
                objCustomerCards.ID = DUMMY_ID
                objCustomerCards.CustomerID = CustomerID
                objCustomerCards.OwnerName = Me.txtowner.Text
                objCustomerCards.IssuerBankID = Me.cboBank.SelectedValue
                objCustomerCards.Number = Me.txtCCardNumber.Text
                objCustomerCards.CardTypeID = CREDITCARDTYPE
                objCustomerCards.CardClassID = Me.cboCCardClass.SelectedValue
                objCustomerCards.ExpirationDate = Format(DateAdd(DateInterval.Year, 1, Now), "MM-dd-yyyy")


                If objCustomerCards.Save(gstrUsuario) Then
                    Me.CCardId = objCustomerCards.ID
                    CardClass = cboCCardClass.SelectedText
                    Me.Close()
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCustomerCards = Nothing
            End Try
        End Sub

        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
            Me.bCancel = True
            Me.Close()


        End Sub

        Protected Overrides Sub OnClosed(ByVal e As System.EventArgs)

        End Sub

        Protected Overrides Sub OnClosing(ByVal e As System.ComponentModel.CancelEventArgs)

        End Sub

    End Class
End Namespace

