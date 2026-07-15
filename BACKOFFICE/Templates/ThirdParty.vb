Namespace Backoffice
    Public Class frmThirdParty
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
        Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
        Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents dgrList As System.Windows.Forms.DataGrid
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents txtCode As System.Windows.Forms.TextBox
        Friend WithEvents txtDocumentNumber As System.Windows.Forms.TextBox
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents txtPhone As System.Windows.Forms.TextBox
        Friend WithEvents lstCity As System.Windows.Forms.ComboBox
        Friend WithEvents txtAddress As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents txtMobile As System.Windows.Forms.TextBox
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents txtEmail As System.Windows.Forms.TextBox
        Friend WithEvents Label8 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.TabPage1 = New System.Windows.Forms.TabPage()
            Me.dgrList = New System.Windows.Forms.DataGrid()
            Me.TabPage2 = New System.Windows.Forms.TabPage()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.txtEmail = New System.Windows.Forms.TextBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.txtMobile = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtAddress = New System.Windows.Forms.TextBox()
            Me.lstCity = New System.Windows.Forms.ComboBox()
            Me.txtPhone = New System.Windows.Forms.TextBox()
            Me.txtName = New System.Windows.Forms.TextBox()
            Me.txtDocumentNumber = New System.Windows.Forms.TextBox()
            Me.txtCode = New System.Windows.Forms.TextBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.tabListDetail.SuspendLayout()
            Me.TabPage1.SuspendLayout()
            CType(Me.dgrList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabPage2.SuspendLayout()
            Me.SuspendLayout()
            '
            'tabListDetail
            '
            Me.tabListDetail.Controls.Add(Me.TabPage1)
            Me.tabListDetail.Controls.Add(Me.TabPage2)
            Me.tabListDetail.Location = New System.Drawing.Point(0, 2)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(709, 498)
            Me.tabListDetail.TabIndex = 0
            '
            'TabPage1
            '
            Me.TabPage1.Controls.Add(Me.dgrList)
            Me.TabPage1.Location = New System.Drawing.Point(4, 25)
            Me.TabPage1.Name = "TabPage1"
            Me.TabPage1.Size = New System.Drawing.Size(701, 469)
            Me.TabPage1.TabIndex = 0
            Me.TabPage1.Text = "Lista"
            '
            'dgrList
            '
            Me.dgrList.DataMember = ""
            Me.dgrList.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dgrList.Location = New System.Drawing.Point(4, 3)
            Me.dgrList.Name = "dgrList"
            Me.dgrList.Size = New System.Drawing.Size(692, 461)
            Me.dgrList.TabIndex = 0
            '
            'TabPage2
            '
            Me.TabPage2.Controls.Add(Me.Label8)
            Me.TabPage2.Controls.Add(Me.txtEmail)
            Me.TabPage2.Controls.Add(Me.Label7)
            Me.TabPage2.Controls.Add(Me.txtMobile)
            Me.TabPage2.Controls.Add(Me.Label3)
            Me.TabPage2.Controls.Add(Me.txtAddress)
            Me.TabPage2.Controls.Add(Me.lstCity)
            Me.TabPage2.Controls.Add(Me.txtPhone)
            Me.TabPage2.Controls.Add(Me.txtName)
            Me.TabPage2.Controls.Add(Me.txtDocumentNumber)
            Me.TabPage2.Controls.Add(Me.txtCode)
            Me.TabPage2.Controls.Add(Me.Label6)
            Me.TabPage2.Controls.Add(Me.Label5)
            Me.TabPage2.Controls.Add(Me.Label4)
            Me.TabPage2.Controls.Add(Me.Label2)
            Me.TabPage2.Controls.Add(Me.Label1)
            Me.TabPage2.Location = New System.Drawing.Point(4, 25)
            Me.TabPage2.Name = "TabPage2"
            Me.TabPage2.Size = New System.Drawing.Size(701, 469)
            Me.TabPage2.TabIndex = 1
            Me.TabPage2.Text = "Detalle"
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(30, 242)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(51, 17)
            Me.Label8.TabIndex = 16
            Me.Label8.Text = "E-mail:"
            '
            'txtEmail
            '
            Me.txtEmail.Location = New System.Drawing.Point(190, 239)
            Me.txtEmail.Name = "txtEmail"
            Me.txtEmail.Size = New System.Drawing.Size(461, 22)
            Me.txtEmail.TabIndex = 15
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(30, 212)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(45, 17)
            Me.Label7.TabIndex = 14
            Me.Label7.Text = "Móbil:"
            '
            'txtMobile
            '
            Me.txtMobile.Location = New System.Drawing.Point(190, 209)
            Me.txtMobile.Name = "txtMobile"
            Me.txtMobile.Size = New System.Drawing.Size(191, 22)
            Me.txtMobile.TabIndex = 13
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(30, 182)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(71, 17)
            Me.Label3.TabIndex = 12
            Me.Label3.Text = "Dirección:"
            Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'txtAddress
            '
            Me.txtAddress.Location = New System.Drawing.Point(190, 179)
            Me.txtAddress.Name = "txtAddress"
            Me.txtAddress.Size = New System.Drawing.Size(461, 22)
            Me.txtAddress.TabIndex = 11
            '
            'lstCity
            '
            Me.lstCity.Location = New System.Drawing.Point(190, 58)
            Me.lstCity.Name = "lstCity"
            Me.lstCity.Size = New System.Drawing.Size(191, 24)
            Me.lstCity.TabIndex = 10
            '
            'txtPhone
            '
            Me.txtPhone.Location = New System.Drawing.Point(190, 149)
            Me.txtPhone.Name = "txtPhone"
            Me.txtPhone.Size = New System.Drawing.Size(191, 22)
            Me.txtPhone.TabIndex = 9
            '
            'txtName
            '
            Me.txtName.Location = New System.Drawing.Point(190, 119)
            Me.txtName.Name = "txtName"
            Me.txtName.Size = New System.Drawing.Size(461, 22)
            Me.txtName.TabIndex = 8
            '
            'txtDocumentNumber
            '
            Me.txtDocumentNumber.Location = New System.Drawing.Point(190, 89)
            Me.txtDocumentNumber.Name = "txtDocumentNumber"
            Me.txtDocumentNumber.Size = New System.Drawing.Size(191, 22)
            Me.txtDocumentNumber.TabIndex = 7
            '
            'txtCode
            '
            Me.txtCode.Location = New System.Drawing.Point(190, 28)
            Me.txtCode.Name = "txtCode"
            Me.txtCode.Size = New System.Drawing.Size(191, 22)
            Me.txtCode.TabIndex = 6
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(30, 122)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(62, 17)
            Me.Label6.TabIndex = 5
            Me.Label6.Text = "Nombre:"
            Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(30, 61)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(56, 17)
            Me.Label5.TabIndex = 4
            Me.Label5.Text = "Ciudad:"
            Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(30, 152)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(68, 17)
            Me.Label4.TabIndex = 3
            Me.Label4.Text = "Teléfono:"
            Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(30, 92)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(158, 17)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Número de Documento:"
            Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(30, 31)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(60, 17)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Código :"
            Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'frmThirdParty
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(663, 452)
            Me.Controls.Add(Me.tabListDetail)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmThirdParty"
            Me.Text = "ListDetail"
            Me.tabListDetail.ResumeLayout(False)
            Me.TabPage1.ResumeLayout(False)
            CType(Me.dgrList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabPage2.ResumeLayout(False)
            Me.TabPage2.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub ListDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        End Sub
    End Class

End Namespace
