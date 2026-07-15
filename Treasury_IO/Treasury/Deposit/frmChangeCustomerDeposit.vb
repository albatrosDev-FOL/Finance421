Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmChangeCustomerDeposit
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
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents lblCustomerName As System.Windows.Forms.Label
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtDeposito As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents lblNewCustomer As System.Windows.Forms.Label
        Friend WithEvents cmdSearchCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtDocumentNumber As System.Windows.Forms.TextBox
        Friend WithEvents lblValorInicial As System.Windows.Forms.Label
        Friend WithEvents lblSaldo As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents lblEstado As System.Windows.Forms.Label
        Friend WithEvents lblCuenta As System.Windows.Forms.Label
        Friend WithEvents lblAccount As System.Windows.Forms.Label
        Friend WithEvents lblFecha As System.Windows.Forms.Label
        Friend WithEvents CachedrptUniviajes1 As BackOffice.CachedrptUniviajes
        Friend WithEvents lblFecDep As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChangeCustomerDeposit))
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.lblEstado = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.lblSaldo = New IntegraMenuUserC.uscLabel()
            Me.lblValorInicial = New IntegraMenuUserC.uscLabel()
            Me.lblCustomerName = New IntegraMenuUserC.uscLabel()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtDeposito = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.lblCuenta = New IntegraMenuUserC.uscLabel()
            Me.lblAccount = New IntegraMenuUserC.uscLabel()
            Me.lblFecha = New IntegraMenuUserC.uscLabel()
            Me.lblFecDep = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.lblNewCustomer = New IntegraMenuUserC.uscLabel()
            Me.cmdSearchCustomer = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtDocumentNumber = New System.Windows.Forms.TextBox()
            Me.CachedrptUniviajes1 = New BackOffice.CachedrptUniviajes()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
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
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(327, 347)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(75, 21)
            Me.cmdOK.TabIndex = 6
            Me.cmdOK.Text = "Aceptar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.lblEstado)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.lblSaldo)
            Me.GroupBox1.Controls.Add(Me.lblValorInicial)
            Me.GroupBox1.Controls.Add(Me.lblCustomerName)
            Me.GroupBox1.Controls.Add(Me.cmdSearch)
            Me.GroupBox1.Controls.Add(Me.txtDeposito)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.lblCuenta)
            Me.GroupBox1.Controls.Add(Me.lblAccount)
            Me.GroupBox1.Controls.Add(Me.lblFecha)
            Me.GroupBox1.Controls.Add(Me.lblFecDep)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 58)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(407, 201)
            Me.GroupBox1.TabIndex = 9
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Depósito"
            '
            'lblEstado
            '
            Me.lblEstado.Location = New System.Drawing.Point(248, 100)
            Me.lblEstado.Name = "lblEstado"
            Me.lblEstado.Size = New System.Drawing.Size(80, 21)
            Me.lblEstado.TabIndex = 13
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(248, 78)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(40, 13)
            Me.Label4.TabIndex = 12
            Me.Label4.Text = "Estado"
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(16, 78)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(61, 13)
            Me.Label3.TabIndex = 11
            Me.Label3.Text = "Valor Inicial"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(136, 78)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(34, 13)
            Me.Label2.TabIndex = 10
            Me.Label2.Text = "Saldo"
            '
            'lblSaldo
            '
            Me.lblSaldo.Location = New System.Drawing.Point(136, 100)
            Me.lblSaldo.Name = "lblSaldo"
            Me.lblSaldo.Size = New System.Drawing.Size(100, 21)
            Me.lblSaldo.TabIndex = 9
            '
            'lblValorInicial
            '
            Me.lblValorInicial.Location = New System.Drawing.Point(16, 100)
            Me.lblValorInicial.Name = "lblValorInicial"
            Me.lblValorInicial.Size = New System.Drawing.Size(100, 21)
            Me.lblValorInicial.TabIndex = 8
            '
            'lblCustomerName
            '
            Me.lblCustomerName.Location = New System.Drawing.Point(16, 49)
            Me.lblCustomerName.Name = "lblCustomerName"
            Me.lblCustomerName.Size = New System.Drawing.Size(385, 21)
            Me.lblCustomerName.TabIndex = 7
            '
            'cmdSearch
            '
            Me.cmdSearch.Location = New System.Drawing.Point(305, 25)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(96, 21)
            Me.cmdSearch.TabIndex = 6
            Me.cmdSearch.Text = "Buscar"
            '
            'txtDeposito
            '
            Me.txtDeposito.Location = New System.Drawing.Point(72, 26)
            Me.txtDeposito.Name = "txtDeposito"
            Me.txtDeposito.Size = New System.Drawing.Size(227, 20)
            Me.txtDeposito.TabIndex = 5
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(16, 29)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(49, 13)
            Me.Label1.TabIndex = 4
            Me.Label1.Text = "Depósito"
            '
            'lblCuenta
            '
            Me.lblCuenta.AutoSize = True
            Me.lblCuenta.Location = New System.Drawing.Point(16, 130)
            Me.lblCuenta.Name = "lblCuenta"
            Me.lblCuenta.Size = New System.Drawing.Size(41, 13)
            Me.lblCuenta.TabIndex = 11
            Me.lblCuenta.Text = "Cuenta"
            '
            'lblAccount
            '
            Me.lblAccount.Location = New System.Drawing.Point(72, 130)
            Me.lblAccount.Name = "lblAccount"
            Me.lblAccount.Size = New System.Drawing.Size(329, 21)
            Me.lblAccount.TabIndex = 9
            '
            'lblFecha
            '
            Me.lblFecha.AutoSize = True
            Me.lblFecha.Location = New System.Drawing.Point(16, 167)
            Me.lblFecha.Name = "lblFecha"
            Me.lblFecha.Size = New System.Drawing.Size(82, 13)
            Me.lblFecha.TabIndex = 11
            Me.lblFecha.Text = "Fecha Depósito"
            '
            'lblFecDep
            '
            Me.lblFecDep.Location = New System.Drawing.Point(107, 159)
            Me.lblFecDep.Name = "lblFecDep"
            Me.lblFecDep.Size = New System.Drawing.Size(221, 21)
            Me.lblFecDep.TabIndex = 9
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.lblNewCustomer)
            Me.GroupBox2.Controls.Add(Me.cmdSearchCustomer)
            Me.GroupBox2.Controls.Add(Me.txtDocumentNumber)
            Me.GroupBox2.Location = New System.Drawing.Point(3, 260)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(407, 74)
            Me.GroupBox2.TabIndex = 10
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Nuevo Cliente"
            '
            'lblNewCustomer
            '
            Me.lblNewCustomer.Location = New System.Drawing.Point(19, 45)
            Me.lblNewCustomer.Name = "lblNewCustomer"
            Me.lblNewCustomer.Size = New System.Drawing.Size(382, 21)
            Me.lblNewCustomer.TabIndex = 11
            '
            'cmdSearchCustomer
            '
            Me.cmdSearchCustomer.Location = New System.Drawing.Point(304, 17)
            Me.cmdSearchCustomer.Name = "cmdSearchCustomer"
            Me.cmdSearchCustomer.Size = New System.Drawing.Size(24, 22)
            Me.cmdSearchCustomer.TabIndex = 10
            Me.cmdSearchCustomer.Text = "..."
            '
            'txtDocumentNumber
            '
            Me.txtDocumentNumber.Location = New System.Drawing.Point(19, 19)
            Me.txtDocumentNumber.Name = "txtDocumentNumber"
            Me.txtDocumentNumber.Size = New System.Drawing.Size(279, 20)
            Me.txtDocumentNumber.TabIndex = 9
            '
            'frmChangeCustomerDeposit
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdOK)
            Me.Name = "frmChangeCustomerDeposit"
            Me.Size = New System.Drawing.Size(413, 373)
            Me.Controls.SetChildIndex(Me.cmdOK, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mdteDateIssue As DateTime
        Private mstrAccount As String
        'Dim oldThirdPartyID As Integer
        Dim oldThirdPartyDocNumber As String
        Dim newThirdPartyID As Integer


        Public Property DateIssue() As DateTime
            Get
                Return mdteDateIssue
            End Get
            Set(ByVal Value As DateTime)
                mdteDateIssue = Value
            End Set
        End Property
        Public Property Account() As String
            Get
                Return mstrAccount
            End Get
            Set(ByVal Value As String)
                mstrAccount = Value
            End Set
        End Property
        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            Dim objSearch As New Treasury.Treasury.clsDeposits
            Dim mdsDS As DataSet
            Try
                objSearch.UdlFileName = gstrBackOfficeUDLName

                objSearch.ID = 2
                objSearch.TravelAgencyBranchID = gintTravelAgencyBranchID
                objSearch.AccountingDocumentID = 4
                Try
                    If Not String.IsNullOrEmpty(Me.txtDeposito.Text) Then
                        objSearch.DocumentNumber = CType(Me.txtDeposito.Text, Integer)
                    Else
                        Exit Sub
                    End If
                Catch ex As Exception
                    Exit Sub
                End Try


                objSearch.ThirdPartyName = Me.lblCustomerName.Text
                objSearch.InitialDate = DateAdd(DateInterval.Day, -1, Date.Now)
                objSearch.FinalDate = DateAdd(DateInterval.Day, 1, Date.Now)

                If objSearch.Search.Tables.Count > 0 Then
                    mdsDS = objSearch.Search()

                    If IsNothing(mdsDS) = False Then
                        If mdsDS.Tables(0).Rows.Count = 0 Then
                            objSearch.AccountingDocumentID = 3
                            If objSearch.Search.Tables.Count > 0 Then
                                mdsDS = objSearch.Search()

                                If IsNothing(mdsDS) = False Then
                                    If mdsDS.Tables(0).Rows.Count = 0 Then
                                        MessageBox.Show("No Hay un Depósito con ese Numero Verifique Por Favor", "Cambio Cliente Depósito", MessageBoxButtons.OK)
                                    Else
                                        Me.lblCustomerName.Text = LTrim(mdsDS.Tables(0).Rows(0).Item(3))
                                        Me.lblSaldo.Text = Format(CDec(mdsDS.Tables(0).Rows(0).Item(5)), "###,###,###.00")
                                        Me.lblValorInicial.Text = Format(CDec(mdsDS.Tables(0).Rows(0).Item(4)), "###,###,###.00")
                                        Me.lblEstado.Text = mdsDS.Tables(0).Rows(0).Item(10)
                                        Me.txtDeposito.Tag = mdsDS.Tables(0).Rows(0).Item(0)
                                        'Me.lblAccount.Text = mdsDS.Tables(0).Rows(0).Item(12)
                                        Me.lblCuenta.Visible = False
                                        Me.lblFecDep.Text = mdsDS.Tables(0).Rows(0).Item(1)
                                        Me.mstrAccount = Me.lblAccount.Text
                                        Me.DateIssue = CType(mdsDS.Tables(0).Rows(0).Item(1), DateTime)
                                        'oldThirdPartyID = mdsDS.Tables(0).Rows(0).Item(2)
                                        'oldThirdPartyDocNumber = mdsDS.Tables(0).Rows(0).Item(13)
                                    End If
                                End If
                            End If
                        Else
                            Me.lblCustomerName.Text = LTrim(mdsDS.Tables(0).Rows(0).Item(3))
                            Me.lblSaldo.Text = Format(CDec(mdsDS.Tables(0).Rows(0).Item(5)), "###,###,###.00")
                            Me.lblValorInicial.Text = Format(CDec(mdsDS.Tables(0).Rows(0).Item(4)), "###,###,###.00")
                            Me.lblEstado.Text = mdsDS.Tables(0).Rows(0).Item(10)
                            Me.txtDeposito.Tag = mdsDS.Tables(0).Rows(0).Item(0)
                            Me.lblCuenta.Visible = True
                            Me.lblAccount.Text = mdsDS.Tables(0).Rows(0).Item(12)
                            Me.lblFecDep.Text = mdsDS.Tables(0).Rows(0).Item(1)
                            Me.mstrAccount = Me.lblAccount.Text
                            Me.DateIssue = CType(mdsDS.Tables(0).Rows(0).Item(1), DateTime)
                            'oldThirdPartyID = mdsDS.Tables(0).Rows(0).Item(2)
                            oldThirdPartyDocNumber = mdsDS.Tables(0).Rows(0).Item(13)
                        End If
                    End If
                Else
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Cambio Cliente Depósito", MessageBoxButtons.OK)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Sub cmdSearchCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchCustomer.Click
            Dim objSearch As New frmCustomerForDepositsSearch
            Try
                objSearch.ThirdPartyTypeID = 1
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    Me.txtDocumentNumber.Tag = objSearch.CustomerID
                    objSearch.Customer.ID = Me.txtDocumentNumber.Tag
                    objSearch.Customer.ThirdParty.DocumentNumber = ""
                    objSearch.Customer.Load()
                    Me.txtDocumentNumber.Tag = objSearch.Customer.ThirdPartyID
                    Me.txtDocumentNumber.Text = objSearch.Customer.ThirdParty.DocumentNumber
                    Me.lblNewCustomer.Text = objSearch.Customer.ThirdParty.FirstName + Space(2) + objSearch.Customer.ThirdParty.LastName
                Else
                    Me.txtDocumentNumber.Text = ""
                    Me.txtDocumentNumber.Tag = 0
                    Exit Sub
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
            Dim objTreasuryDeposit As Treasury.Treasury.clsDeposits

            Try
                If mValidate() = True Then
                    objTreasuryDeposit = New Treasury.Treasury.clsDeposits
                    With objTreasuryDeposit
                        .DocumentNumber = Me.txtDeposito.Text
                        .ID = Me.txtDeposito.Tag
                        .ThirdPartyID = Me.txtDocumentNumber.Tag
                        '.OldThirdPartyID = oldThirdPartyID
                        .OldThirdPartyDocNum = oldThirdPartyDocNumber
                        .NewThirdPartyDocNum = Me.txtDocumentNumber.Text
                        .UdlFileName = gstrBackOfficeUDLName

                        If .ChangeCustomerDeposit(gstrUsuario) = True Then
                            MessageBox.Show("Se realizó el cambio con éxito", "Cambio de Cliente en Depósito", MessageBoxButtons.OK)
                        Else
                            MessageBox.Show("El cambio no se pudo realizar", "Cambio de Cliente en Depósito", MessageBoxButtons.OK)
                        End If
                    End With
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Cambio de Cliente en Depósito", MessageBoxButtons.OK)
            End Try
        End Sub

       

        Private Sub frmChangeCustomerDeposit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        'Private Sub frmChangeCustomerDeposit_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmChangeCustomerDeposit_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Me.txtDeposito.Text = "" Then
                MessageBox.Show("Debe digitar el depósito a modificar", "Cambio de Cliente en Depósito", MessageBoxButtons.OK)
                mValidate = False
                Exit Function
            End If

            If Me.txtDocumentNumber.Text = "" Then
                MessageBox.Show("Debe digitar el nuevo cliente", "Cambio de Cliente en Depósito", MessageBoxButtons.OK)
                mValidate = False
                Exit Function
            End If

            If Me.lblSaldo.Text = "" Or Me.lblValorInicial.Text = "" Or Me.lblEstado.Text = "" Then
                MessageBox.Show("Faltan datos", "Cambio de Cliente en Depósito", MessageBoxButtons.OK)
                mValidate = False
                Exit Function
            End If

            If CDec(Me.lblSaldo.Text) < CDec(Me.lblValorInicial.Text) Then
                MessageBox.Show("EL Saldo debe ser igual al monto inicial del depósito", "Cambio de Cliente en Depósito", MessageBoxButtons.OK)
                mValidate = False
                Exit Function
            End If

            If UCase(LTrim(Me.lblEstado.Text)) <> UCase("Activo") Then
                MessageBox.Show("EL Estado del Depósito debe ser Activo", "Cambio de Cliente en Depósito", MessageBoxButtons.OK)
                mValidate = False
                Exit Function
            End If

            If Me.txtDocumentNumber.Tag = 0 Then
                MessageBox.Show("Falta Selecionar el nuevo cliente", "Cambio de Cliente en Depósito", MessageBoxButtons.OK)
                mValidate = False
                Exit Function
            End If
            'Se elimina Validación de cierre de caja, el cambio de cliente en deposito no tiene restricciones.
            'If Not Me.VerifyIfClosed Then
            '    MsgBox("¡Ya se realizó el cierre de caja de esta cuenta!")
            '    mValidate = False
            '    Exit Function
            'End If
        End Function

        Private Function VerifyIfClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = Me.Account
                    .DateIssue = Me.DateIssue
                End With
                Return objTreasury.VerifyIFClosed()

            Catch ex As Exception
                MsgBox(ex.ToString)
                Return True
            Finally
                objTreasury = Nothing
            End Try
        End Function
    End Class
End Namespace

