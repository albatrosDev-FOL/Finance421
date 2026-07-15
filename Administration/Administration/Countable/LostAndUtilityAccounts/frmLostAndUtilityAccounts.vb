Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmLostAndUtilityAccounts
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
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
        Friend WithEvents grbDetalle As System.Windows.Forms.GroupBox
        Friend WithEvents lblAccountName As IntegraMenuUserC.uscLabel
        Friend WithEvents lblThird As IntegraMenuUserC.uscLabel
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdFindUtilityAccount As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdFindLostAccount As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtUtilityAuxiliar As System.Windows.Forms.TextBox
        Friend WithEvents txtUtilitySub As System.Windows.Forms.TextBox
        Friend WithEvents txtUtilityGreater As System.Windows.Forms.TextBox
        Friend WithEvents txtUtilityGroup As System.Windows.Forms.TextBox
        Friend WithEvents txtUtilityClass As System.Windows.Forms.TextBox
        Friend WithEvents txtLostAuxiliar As System.Windows.Forms.TextBox
        Friend WithEvents txtLostSub As System.Windows.Forms.TextBox
        Friend WithEvents txtLostGreater As System.Windows.Forms.TextBox
        Friend WithEvents txtLostGroup As System.Windows.Forms.TextBox
        Friend WithEvents txtLostClass As System.Windows.Forms.TextBox
        Friend WithEvents lblUtilityAccountDescription As IntegraMenuUserC.uscLabel

        Friend WithEvents lblLostAccountDescription As IntegraMenuUserC.uscLabel

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLostAndUtilityAccounts))
        Me.grbDetalle = New System.Windows.Forms.GroupBox()
        Me.lblLostAccountDescription = New IntegraMenuUserC.uscLabel()
        Me.lblUtilityAccountDescription = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.txtLostAuxiliar = New System.Windows.Forms.TextBox()
        Me.txtLostSub = New System.Windows.Forms.TextBox()
        Me.txtLostGreater = New System.Windows.Forms.TextBox()
        Me.txtLostGroup = New System.Windows.Forms.TextBox()
        Me.txtLostClass = New System.Windows.Forms.TextBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.cmdFindLostAccount = New IntegraMenuUserC.uscIntegraBoton()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.txtUtilityAuxiliar = New System.Windows.Forms.TextBox()
        Me.txtUtilitySub = New System.Windows.Forms.TextBox()
        Me.txtUtilityGreater = New System.Windows.Forms.TextBox()
        Me.txtUtilityGroup = New System.Windows.Forms.TextBox()
        Me.txtUtilityClass = New System.Windows.Forms.TextBox()
        Me.lblAccountName = New IntegraMenuUserC.uscLabel()
        Me.lblThird = New IntegraMenuUserC.uscLabel()
        Me.cmdFindUtilityAccount = New IntegraMenuUserC.uscIntegraBoton()
        Me.Label8 = New IntegraMenuUserC.uscLabel()
        Me.grbDetalle.SuspendLayout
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
        'grbDetalle
        '
        Me.grbDetalle.Controls.Add(Me.lblLostAccountDescription)
        Me.grbDetalle.Controls.Add(Me.lblUtilityAccountDescription)
        Me.grbDetalle.Controls.Add(Me.Label2)
        Me.grbDetalle.Controls.Add(Me.txtLostAuxiliar)
        Me.grbDetalle.Controls.Add(Me.txtLostSub)
        Me.grbDetalle.Controls.Add(Me.txtLostGreater)
        Me.grbDetalle.Controls.Add(Me.txtLostGroup)
        Me.grbDetalle.Controls.Add(Me.txtLostClass)
        Me.grbDetalle.Controls.Add(Me.Label3)
        Me.grbDetalle.Controls.Add(Me.Label4)
        Me.grbDetalle.Controls.Add(Me.cmdFindLostAccount)
        Me.grbDetalle.Controls.Add(Me.Label5)
        Me.grbDetalle.Controls.Add(Me.Label1)
        Me.grbDetalle.Controls.Add(Me.txtUtilityAuxiliar)
        Me.grbDetalle.Controls.Add(Me.txtUtilitySub)
        Me.grbDetalle.Controls.Add(Me.txtUtilityGreater)
        Me.grbDetalle.Controls.Add(Me.txtUtilityGroup)
        Me.grbDetalle.Controls.Add(Me.txtUtilityClass)
        Me.grbDetalle.Controls.Add(Me.lblAccountName)
        Me.grbDetalle.Controls.Add(Me.lblThird)
        Me.grbDetalle.Controls.Add(Me.cmdFindUtilityAccount)
        Me.grbDetalle.Controls.Add(Me.Label8)
        Me.grbDetalle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.grbDetalle.Location = New System.Drawing.Point(7, 112)
        Me.grbDetalle.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grbDetalle.Name = "grbDetalle"
        Me.grbDetalle.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grbDetalle.Size = New System.Drawing.Size(1244, 270)
        Me.grbDetalle.TabIndex = 0
        Me.grbDetalle.TabStop = false
        '
        'lblLostAccountDescription
        '
        Me.lblLostAccountDescription.AutoSize = true
        Me.lblLostAccountDescription.Location = New System.Drawing.Point(373, 206)
        Me.lblLostAccountDescription.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblLostAccountDescription.Name = "lblLostAccountDescription"
        Me.lblLostAccountDescription.Size = New System.Drawing.Size(0, 26)
        Me.lblLostAccountDescription.TabIndex = 39
        '
        'lblUtilityAccountDescription
        '
        Me.lblUtilityAccountDescription.AutoSize = true
        Me.lblUtilityAccountDescription.Location = New System.Drawing.Point(373, 82)
        Me.lblUtilityAccountDescription.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblUtilityAccountDescription.Name = "lblUtilityAccountDescription"
        Me.lblUtilityAccountDescription.Size = New System.Drawing.Size(0, 26)
        Me.lblUtilityAccountDescription.TabIndex = 38
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(26, 206)
        Me.Label2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(319, 26)
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "Descripción Cuenta de Perdida:"
        '
        'txtLostAuxiliar
        '
        Me.txtLostAuxiliar.Location = New System.Drawing.Point(390, 154)
        Me.txtLostAuxiliar.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtLostAuxiliar.Name = "txtLostAuxiliar"
        Me.txtLostAuxiliar.Size = New System.Drawing.Size(236, 32)
        Me.txtLostAuxiliar.TabIndex = 33
        '
        'txtLostSub
        '
        Me.txtLostSub.Location = New System.Drawing.Point(338, 154)
        Me.txtLostSub.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtLostSub.Name = "txtLostSub"
        Me.txtLostSub.Size = New System.Drawing.Size(47, 32)
        Me.txtLostSub.TabIndex = 32
        '
        'txtLostGreater
        '
        Me.txtLostGreater.Location = New System.Drawing.Point(286, 154)
        Me.txtLostGreater.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtLostGreater.Name = "txtLostGreater"
        Me.txtLostGreater.Size = New System.Drawing.Size(47, 32)
        Me.txtLostGreater.TabIndex = 31
        '
        'txtLostGroup
        '
        Me.txtLostGroup.Location = New System.Drawing.Point(251, 154)
        Me.txtLostGroup.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtLostGroup.Name = "txtLostGroup"
        Me.txtLostGroup.Size = New System.Drawing.Size(30, 32)
        Me.txtLostGroup.TabIndex = 30
        '
        'txtLostClass
        '
        Me.txtLostClass.Location = New System.Drawing.Point(217, 154)
        Me.txtLostClass.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtLostClass.Name = "txtLostClass"
        Me.txtLostClass.Size = New System.Drawing.Size(30, 32)
        Me.txtLostClass.TabIndex = 29
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label3.Location = New System.Drawing.Point(147, 202)
        Me.Label3.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(0, 26)
        Me.Label3.TabIndex = 36
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label4.Location = New System.Drawing.Point(693, 240)
        Me.Label4.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(0, 26)
        Me.Label4.TabIndex = 35
        '
        'cmdFindLostAccount
        '
        Me.cmdFindLostAccount.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdFindLostAccount.Location = New System.Drawing.Point(650, 154)
        Me.cmdFindLostAccount.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdFindLostAccount.Name = "cmdFindLostAccount"
        Me.cmdFindLostAccount.Size = New System.Drawing.Size(52, 46)
        Me.cmdFindLostAccount.TabIndex = 34
        Me.cmdFindLostAccount.Text = "..."
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(26, 160)
        Me.Label5.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(169, 26)
        Me.Label5.TabIndex = 28
        Me.Label5.Text = "Cuenta Perdida:"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(26, 82)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(287, 26)
        Me.Label1.TabIndex = 27
        Me.Label1.Text = "Descripción Cuenta Utilidad:"
        '
        'txtUtilityAuxiliar
        '
        Me.txtUtilityAuxiliar.Location = New System.Drawing.Point(390, 32)
        Me.txtUtilityAuxiliar.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtUtilityAuxiliar.Name = "txtUtilityAuxiliar"
        Me.txtUtilityAuxiliar.Size = New System.Drawing.Size(236, 32)
        Me.txtUtilityAuxiliar.TabIndex = 5
        '
        'txtUtilitySub
        '
        Me.txtUtilitySub.Location = New System.Drawing.Point(338, 32)
        Me.txtUtilitySub.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtUtilitySub.Name = "txtUtilitySub"
        Me.txtUtilitySub.Size = New System.Drawing.Size(47, 32)
        Me.txtUtilitySub.TabIndex = 4
        '
        'txtUtilityGreater
        '
        Me.txtUtilityGreater.Location = New System.Drawing.Point(286, 32)
        Me.txtUtilityGreater.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtUtilityGreater.Name = "txtUtilityGreater"
        Me.txtUtilityGreater.Size = New System.Drawing.Size(47, 32)
        Me.txtUtilityGreater.TabIndex = 3
        '
        'txtUtilityGroup
        '
        Me.txtUtilityGroup.Location = New System.Drawing.Point(251, 32)
        Me.txtUtilityGroup.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtUtilityGroup.Name = "txtUtilityGroup"
        Me.txtUtilityGroup.Size = New System.Drawing.Size(30, 32)
        Me.txtUtilityGroup.TabIndex = 2
        '
        'txtUtilityClass
        '
        Me.txtUtilityClass.Location = New System.Drawing.Point(217, 32)
        Me.txtUtilityClass.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtUtilityClass.Name = "txtUtilityClass"
        Me.txtUtilityClass.Size = New System.Drawing.Size(30, 32)
        Me.txtUtilityClass.TabIndex = 1
        '
        'lblAccountName
        '
        Me.lblAccountName.AutoSize = true
        Me.lblAccountName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.lblAccountName.Location = New System.Drawing.Point(147, 82)
        Me.lblAccountName.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblAccountName.Name = "lblAccountName"
        Me.lblAccountName.Size = New System.Drawing.Size(0, 26)
        Me.lblAccountName.TabIndex = 26
        '
        'lblThird
        '
        Me.lblThird.AutoSize = true
        Me.lblThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.lblThird.Location = New System.Drawing.Point(631, 142)
        Me.lblThird.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblThird.Name = "lblThird"
        Me.lblThird.Size = New System.Drawing.Size(0, 26)
        Me.lblThird.TabIndex = 15
        '
        'cmdFindUtilityAccount
        '
        Me.cmdFindUtilityAccount.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdFindUtilityAccount.Location = New System.Drawing.Point(650, 30)
        Me.cmdFindUtilityAccount.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdFindUtilityAccount.Name = "cmdFindUtilityAccount"
        Me.cmdFindUtilityAccount.Size = New System.Drawing.Size(52, 46)
        Me.cmdFindUtilityAccount.TabIndex = 6
        Me.cmdFindUtilityAccount.Text = "..."
        '
        'Label8
        '
        Me.Label8.AutoSize = true
        Me.Label8.Location = New System.Drawing.Point(26, 40)
        Me.Label8.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(167, 26)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "Cuenta Utilidad:"
        '
        'frmLostAndUtilityAccounts
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.grbDetalle)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmLostAndUtilityAccounts"
        Me.Size = New System.Drawing.Size(1487, 478)
        Me.Controls.SetChildIndex(Me.grbDetalle, 0)
        Me.grbDetalle.ResumeLayout(false)
        Me.grbDetalle.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

#Region "VARIABLES"
        Private mintLostAccountID As Integer
        Private mintUtilityAccountID As Integer
#End Region

        Private Sub cmdFindUtilityAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindUtilityAccount.Click
            Call SearchUtilityAccount()

            If mintUtilityAccountID > 0 Then
                Call LoadUtilityAccount(mintUtilityAccountID, "")
            End If
        End Sub

        Private Sub cmdFindLostAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindLostAccount.Click
            Call SearchLostAccount()

            If mintLostAccountID > 0 Then
                Call LoadLostAccount(mintLostAccountID, "")
            End If
        End Sub

        Private Sub SearchUtilityAccount()
            Dim objAccountSearch As New frmAccountsSearch
            Dim objAccount As Accounts.clsAccounts

            objAccountSearch.ShowDialog()

            If objAccountSearch.OK = True Then
                txtUtilityClass.Text = ""
                txtUtilityGroup.Text = ""
                txtUtilityGreater.Text = ""
                txtUtilitySub.Text = ""
                txtUtilityAuxiliar.Text = ""

                objAccount = objAccountSearch.Account

                mintUtilityAccountID = objAccount.ID

                RemoveHandler txtUtilityAuxiliar.Leave, AddressOf txtUtilityAuxiliar_Leave

                txtUtilityClass.Text = objAccount.AccountClass
                txtUtilityGroup.Text = objAccount.AccountGroup
                txtUtilityGreater.Text = objAccount.AccountGreater
                txtUtilitySub.Text = objAccount.SubAccount
                txtUtilityAuxiliar.Text = Trim(objAccount.AuxiliarAccount)
                AddHandler txtUtilityAuxiliar.Leave, AddressOf txtUtilityAuxiliar_Leave
            End If

            objAccount = Nothing
            objAccountSearch = Nothing
        End Sub

        Private Sub SearchLostAccount()
            Dim objAccountSearch As New frmAccountsSearch
            Dim objAccount As Accounts.clsAccounts

            objAccountSearch.ShowDialog()

            If objAccountSearch.OK = True Then
                txtLostClass.Text = ""
                txtLostGroup.Text = ""
                txtLostGreater.Text = ""
                txtLostSub.Text = ""
                txtLostAuxiliar.Text = ""

                objAccount = objAccountSearch.Account

                mintLostAccountID = objAccount.ID

                RemoveHandler txtLostAuxiliar.Leave, AddressOf txtLostAuxiliar_Leave

                txtLostClass.Text = objAccount.AccountClass
                txtLostGroup.Text = objAccount.AccountGroup
                txtLostGreater.Text = objAccount.AccountGreater
                txtLostSub.Text = objAccount.SubAccount
                txtLostAuxiliar.Text = Trim(objAccount.AuxiliarAccount)
                AddHandler txtLostAuxiliar.Leave, AddressOf txtLostAuxiliar_Leave
            End If

            objAccount = Nothing
            objAccountSearch = Nothing
        End Sub

        Private Sub LoadUtilityAccount(ByVal intAccountID As Integer, _
                                       ByVal strCode As String)

            Dim objAccounts As New Accounts.clsAccounts

            Try
                With objAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyID = gintTravelAgencyID
                    .ID = intAccountID
                    .AccountCode = strCode
                    .Name = ""
                    .Load()

                    If .Affectable = True Or .ThirdParty = True Or .AccountCharacteristicID > 0 Then
                        mintUtilityAccountID = .ID

                        Me.txtUtilityClass.Text = CType(.AccountClass, String)
                        Me.txtUtilityGroup.Text = CType(.AccountGroup, String)
                        Me.txtUtilityGreater.Text = CType(.AccountGreater, String)
                        Me.txtUtilitySub.Text = CType(.SubAccount, String)
                        Me.txtUtilityAuxiliar.Text = Trim(CType(.AuxiliarAccount, String))
                        Me.lblUtilityAccountDescription.Text = .Name

                    Else
                        mintUtilityAccountID = 0

                        Me.txtUtilityClass.Text = ""
                        Me.txtUtilityGroup.Text = ""
                        Me.txtUtilityGreater.Text = ""
                        Me.txtUtilitySub.Text = ""
                        Me.txtUtilityAuxiliar.Text = ""

                        MessageBox.Show("Cuenta no Afectable", "Errror!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objAccounts = Nothing
            End Try
        End Sub

        Private Sub LoadLostAccount(ByVal intAccountID As Integer, _
                                    ByVal strCode As String)

            Dim objAccounts As New Accounts.clsAccounts

            Try
                With objAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyID = gintTravelAgencyID
                    .ID = intAccountID
                    .AccountCode = strCode
                    .Name = ""
                    .Load()

                    If .Affectable = True Or .ThirdParty = True Or .AccountCharacteristicID > 0 Then
                        mintLostAccountID = .ID

                        Me.txtLostClass.Text = CType(.AccountClass, String)
                        Me.txtLostGroup.Text = CType(.AccountGroup, String)
                        Me.txtLostGreater.Text = CType(.AccountGreater, String)
                        Me.txtLostSub.Text = CType(.SubAccount, String)
                        Me.txtLostAuxiliar.Text = Trim(CType(.AuxiliarAccount, String))
                        Me.lblLostAccountDescription.Text = .Name

                    Else
                        mintLostAccountID = 0

                        Me.txtLostClass.Text = ""
                        Me.txtLostGroup.Text = ""
                        Me.txtLostGreater.Text = ""
                        Me.txtLostSub.Text = ""
                        Me.txtLostAuxiliar.Text = ""

                        MessageBox.Show("Cuenta no Afectable", "Errror!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objAccounts = Nothing
            End Try
        End Sub

        Private Sub txtUtilityClass_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUtilityClass.TextChanged
            If txtUtilityClass.Text.Length = 1 Then
                txtUtilityGroup.Focus()
            End If
        End Sub

        Private Sub txtUtilityGroup_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUtilityGroup.TextChanged
            If txtUtilityGroup.Text.Length = 1 Then
                txtUtilityGreater.Focus()
            End If
        End Sub

        Private Sub txtUtilityGreater_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUtilityGreater.TextChanged
            If txtUtilityGreater.Text.Length = 2 Then
                txtUtilitySub.Focus()
            End If
        End Sub

        Private Sub txtUtilitySub_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUtilitySub.TextChanged
            If txtUtilitySub.Text.Length = 2 Then
                txtUtilityAuxiliar.Focus()
            End If
        End Sub

        Private Sub txtUtilityAuxiliar_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUtilityAuxiliar.Leave
            Dim strAccountCode As String

            strAccountCode = Me.txtUtilityClass.Text & Me.txtUtilityGroup.Text & Me.txtUtilityGreater.Text & Me.txtUtilitySub.Text & Me.txtUtilityAuxiliar.Text

            If Len(strAccountCode) > 0 Then
                If ValidateExistAccountCode(strAccountCode) = False Then
                    cmdFindUtilityAccount_Click(sender, e)
                Else
                    Call LoadUtilityAccount(0, strAccountCode)
                End If
            Else
                Call cmdFindUtilityAccount_Click(sender, e)
            End If
        End Sub

        Function ValidateExistAccountCode(ByVal strCode As String) As Boolean
            Dim objAccounts As New Accounts.clsAccounts

            ValidateExistAccountCode = False

            objAccounts.UdlFileName = gstrBackOfficeUDLName
            objAccounts.ID = 0

            objAccounts.TravelAgencyID = gintTravelAgencyID
            objAccounts.AccountClass = Mid(strCode, 1, 1)
            objAccounts.AccountGroup = Mid(strCode, 2, 1)
            objAccounts.AccountGreater = Mid(strCode, 3, 2)
            objAccounts.SubAccount = Mid(strCode, 5, 2)
            objAccounts.AuxiliarAccount = Mid(strCode, 7, 44)

            ValidateExistAccountCode = objAccounts.ValidateExistAccount()

            objAccounts = Nothing
        End Function

        Private Sub txtLostClass_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLostClass.TextChanged
            If txtLostClass.Text.Length = 1 Then
                txtLostGroup.Focus()
            End If
        End Sub

        Private Sub txtLostGroup_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLostGroup.TextChanged
            If txtLostGroup.Text.Length = 1 Then
                txtLostGreater.Focus()
            End If
        End Sub

        Private Sub txtLostGreater_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLostGreater.TextChanged
            If txtLostGreater.Text.Length = 2 Then
                txtLostSub.Focus()
            End If
        End Sub

        Private Sub txtLostSub_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLostSub.TextChanged
            If txtLostSub.Text.Length = 2 Then
                txtLostAuxiliar.Focus()
            End If
        End Sub

        Private Sub txtLostAuxiliar_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLostAuxiliar.Leave
            Dim strAccountCode As String

            strAccountCode = Me.txtLostClass.Text & Me.txtLostGroup.Text & Me.txtLostGreater.Text & Me.txtLostSub.Text & Me.txtLostAuxiliar.Text

            If Len(strAccountCode) > 0 Then
                If ValidateExistAccountCode(strAccountCode) = False Then
                    cmdFindLostAccount_Click(sender, e)
                Else
                    Call LoadLostAccount(0, strAccountCode)
                End If
            Else
                Call cmdFindLostAccount_Click(sender, e)
            End If
        End Sub

        Private Sub frmLostAndUtilityAccounts_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            gTlbSaveToolBarState(Me.Name)

            Call LoadAccounts()
        End Sub

        Private Sub LoadAccounts()
            Dim objAccounts As New Accounts.clsLostAndUtilityAccounts

            Try
                With objAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyID = gintTravelAgencyID
                    .Load()

                    Me.txtUtilityClass.Text = CType(.UtilityAccountClass, String)
                    Me.txtUtilityGroup.Text = CType(.UtilityAccountGroup, String)
                    Me.txtUtilityGreater.Text = CType(.UtilityAccountGreater, String)
                    Me.txtUtilitySub.Text = CType(.UtilitySubAccount, String)
                    Me.txtUtilityAuxiliar.Text = Trim(CType(.UtilityAuxiliarAccount, String))
                    Me.lblUtilityAccountDescription.Text = .UtilityName

                    Me.txtLostClass.Text = CType(.LostAccountClass, String)
                    Me.txtLostGroup.Text = CType(.LostAccountGroup, String)
                    Me.txtLostGreater.Text = CType(.LostAccountGreater, String)
                    Me.txtLostSub.Text = CType(.LostSubAccount, String)
                    Me.txtLostAuxiliar.Text = Trim(CType(.LostAuxiliarAccount, String))
                    Me.lblLostAccountDescription.Text = .LostName

                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objAccounts = Nothing
            End Try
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
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)
                Case 9 'Borrar
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub SaveItem()
            Dim objAccounts As New Accounts.clsLostAndUtilityAccounts
            Dim strAccountCode As String
            Dim strDate As String

            Try
                objAccounts.UdlFileName = gstrBackOfficeUDLName
                objAccounts.TravelAgencyID = gintTravelAgencyID
                objAccounts.UtilityAccountID = mintUtilityAccountID
                objAccounts.UtilityAccountClass = txtUtilityClass.Text
                objAccounts.UtilityAccountGroup = txtUtilityGroup.Text
                objAccounts.UtilityAccountGreater = txtUtilityGreater.Text
                objAccounts.UtilitySubAccount = txtUtilitySub.Text
                objAccounts.UtilityAuxiliarAccount = txtUtilityAuxiliar.Text

                objAccounts.LostAccountID = mintLostAccountID
                objAccounts.LostAccountClass = txtLostClass.Text
                objAccounts.LostAccountGroup = txtLostGroup.Text
                objAccounts.LostAccountGreater = txtLostGreater.Text
                objAccounts.LostSubAccount = txtLostSub.Text
                objAccounts.LostAuxiliarAccount = txtLostAuxiliar.Text

                If objAccounts.Save(gstrUsuario) Then
                    MessageBox.Show("Configuracion Almacenada", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                Call gTlbActivateNavigation()

                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                Call gTlbSaveToolBarState(Me.Name)

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAccounts = Nothing
            End Try

        End Sub


    End Class

End Namespace
