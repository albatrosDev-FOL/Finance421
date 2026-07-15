Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmConceptToAdd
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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtAmount As System.Windows.Forms.TextBox
        Friend WithEvents cboListCenterCost As System.Windows.Forms.ComboBox
        Friend WithEvents lblCostCenter As System.Windows.Forms.Label
        Friend WithEvents txtBase As System.Windows.Forms.TextBox
        Friend WithEvents lblBase As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearchCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents txtLastname As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents txtFirstName As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents lblPorcentaje As System.Windows.Forms.Label
        Friend WithEvents txtporcentaje As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnAcept = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtValueToPay = New System.Windows.Forms.TextBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtporcentaje = New System.Windows.Forms.TextBox()
            Me.lblPorcentaje = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.txtLastname = New System.Windows.Forms.TextBox()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.txtFirstName = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtIdentification = New System.Windows.Forms.TextBox()
            Me.cmdSearchCustomer = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblBase = New IntegraMenuUserC.uscLabel()
            Me.txtBase = New System.Windows.Forms.TextBox()
            Me.cboListCenterCost = New System.Windows.Forms.ComboBox()
            Me.lblCostCenter = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtAmount = New System.Windows.Forms.TextBox()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'btnCancel
            '
            Me.btnCancel.Location = New System.Drawing.Point(328, 242)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(90, 27)
            Me.btnCancel.TabIndex = 44
            Me.btnCancel.Text = "Cancelar"
            '
            'btnAcept
            '
            Me.btnAcept.Location = New System.Drawing.Point(230, 242)
            Me.btnAcept.Name = "btnAcept"
            Me.btnAcept.Size = New System.Drawing.Size(90, 27)
            Me.btnAcept.TabIndex = 43
            Me.btnAcept.Text = "Aceptar"
            '
            'txtValueToPay
            '
            Me.txtValueToPay.Location = New System.Drawing.Point(64, 16)
            Me.txtValueToPay.Name = "txtValueToPay"
            Me.txtValueToPay.Size = New System.Drawing.Size(152, 22)
            Me.txtValueToPay.TabIndex = 1
            Me.txtValueToPay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtporcentaje)
            Me.GroupBox1.Controls.Add(Me.lblPorcentaje)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Controls.Add(Me.txtLastname)
            Me.GroupBox1.Controls.Add(Me.lblCustomer)
            Me.GroupBox1.Controls.Add(Me.txtFirstName)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.txtIdentification)
            Me.GroupBox1.Controls.Add(Me.cmdSearchCustomer)
            Me.GroupBox1.Controls.Add(Me.lblBase)
            Me.GroupBox1.Controls.Add(Me.txtBase)
            Me.GroupBox1.Controls.Add(Me.cboListCenterCost)
            Me.GroupBox1.Controls.Add(Me.lblCostCenter)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtAmount)
            Me.GroupBox1.Location = New System.Drawing.Point(2, -1)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(424, 234)
            Me.GroupBox1.TabIndex = 34
            Me.GroupBox1.TabStop = False
            '
            'txtporcentaje
            '
            Me.txtporcentaje.Location = New System.Drawing.Point(162, 48)
            Me.txtporcentaje.Name = "txtporcentaje"
            Me.txtporcentaje.Size = New System.Drawing.Size(77, 22)
            Me.txtporcentaje.TabIndex = 36
            '
            'lblPorcentaje
            '
            Me.lblPorcentaje.Location = New System.Drawing.Point(19, 52)
            Me.lblPorcentaje.Name = "lblPorcentaje"
            Me.lblPorcentaje.Size = New System.Drawing.Size(120, 18)
            Me.lblPorcentaje.TabIndex = 69
            Me.lblPorcentaje.Text = "Porcentaje"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(19, 203)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(62, 17)
            Me.Label2.TabIndex = 68
            Me.Label2.Text = "Apellido:"
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(19, 173)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(62, 17)
            Me.Label5.TabIndex = 67
            Me.Label5.Text = "Nombre:"
            '
            'txtLastname
            '
            Me.txtLastname.Enabled = False
            Me.txtLastname.Location = New System.Drawing.Point(162, 200)
            Me.txtLastname.MaxLength = 50
            Me.txtLastname.Name = "txtLastname"
            Me.txtLastname.Size = New System.Drawing.Size(252, 22)
            Me.txtLastname.TabIndex = 42
            Me.txtLastname.TabStop = False
            '
            'lblCustomer
            '
            Me.lblCustomer.AutoSize = True
            Me.lblCustomer.Location = New System.Drawing.Point(-149, 96)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(62, 17)
            Me.lblCustomer.TabIndex = 66
            Me.lblCustomer.Text = "Nombre:"
            '
            'txtFirstName
            '
            Me.txtFirstName.Enabled = False
            Me.txtFirstName.Location = New System.Drawing.Point(162, 170)
            Me.txtFirstName.MaxLength = 50
            Me.txtFirstName.Name = "txtFirstName"
            Me.txtFirstName.Size = New System.Drawing.Size(251, 22)
            Me.txtFirstName.TabIndex = 41
            Me.txtFirstName.TabStop = False
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(19, 143)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(148, 17)
            Me.Label4.TabIndex = 63
            Me.Label4.Text = "Identificación Tercero:"
            '
            'txtIdentification
            '
            Me.txtIdentification.Location = New System.Drawing.Point(162, 140)
            Me.txtIdentification.MaxLength = 20
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(214, 22)
            Me.txtIdentification.TabIndex = 39
            '
            'cmdSearchCustomer
            '
            Me.cmdSearchCustomer.Location = New System.Drawing.Point(374, 137)
            Me.cmdSearchCustomer.Name = "cmdSearchCustomer"
            Me.cmdSearchCustomer.Size = New System.Drawing.Size(29, 28)
            Me.cmdSearchCustomer.TabIndex = 40
            Me.cmdSearchCustomer.Text = "..."
            '
            'lblBase
            '
            Me.lblBase.AutoSize = True
            Me.lblBase.Location = New System.Drawing.Point(19, 22)
            Me.lblBase.Name = "lblBase"
            Me.lblBase.Size = New System.Drawing.Size(44, 17)
            Me.lblBase.TabIndex = 36
            Me.lblBase.Text = "Base:"
            '
            'txtBase
            '
            Me.txtBase.Location = New System.Drawing.Point(162, 18)
            Me.txtBase.MaxLength = 10
            Me.txtBase.Name = "txtBase"
            Me.txtBase.Size = New System.Drawing.Size(250, 22)
            Me.txtBase.TabIndex = 35
            Me.txtBase.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'cboListCenterCost
            '
            Me.cboListCenterCost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListCenterCost.Location = New System.Drawing.Point(162, 78)
            Me.cboListCenterCost.Name = "cboListCenterCost"
            Me.cboListCenterCost.Size = New System.Drawing.Size(250, 24)
            Me.cboListCenterCost.TabIndex = 37
            '
            'lblCostCenter
            '
            Me.lblCostCenter.AutoSize = True
            Me.lblCostCenter.Location = New System.Drawing.Point(19, 82)
            Me.lblCostCenter.Name = "lblCostCenter"
            Me.lblCostCenter.Size = New System.Drawing.Size(121, 17)
            Me.lblCostCenter.TabIndex = 33
            Me.lblCostCenter.Text = "Centro de Costos:"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(19, 113)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(51, 17)
            Me.Label1.TabIndex = 32
            Me.Label1.Text = "Monto:"
            '
            'txtAmount
            '
            Me.txtAmount.Location = New System.Drawing.Point(162, 110)
            Me.txtAmount.MaxLength = 20
            Me.txtAmount.Name = "txtAmount"
            Me.txtAmount.Size = New System.Drawing.Size(250, 22)
            Me.txtAmount.TabIndex = 38
            Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'frmConceptToAdd
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(449, 299)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.btnAcept)
            Me.Controls.Add(Me.btnCancel)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmConceptToAdd"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Valor a Cancelar"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region




#Region "Properties"
        Friend WithEvents txtValueToPay As System.Windows.Forms.TextBox
        Friend WithEvents btnAcept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton

        Private mdecAmount As Decimal
        Private mintConceptID As Integer
        Private mIntCostCenter As Integer
        Private mintAccountCharacteristicID As Integer = 0
        Private mdecBase As Decimal = 0
        Private mintAccountingDocumentID As Integer
        Private mintThirdPartyID As Integer = 0
        Private blnThirdParty As Boolean = False
        Dim mintThirdPartyType As Integer = 0


        Public Property AccountingDocumentID() As Integer
            Get
                Return mintAccountingDocumentID
            End Get
            Set(ByVal Value As Integer)
                mintAccountingDocumentID = Value
            End Set
        End Property

        Public Property ThirdPartyID() As Integer
            Get
                Return mintThirdPartyID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyID = Value
            End Set
        End Property

        Public Property ConceptID() As Integer
            Get
                Return mintConceptID
            End Get
            Set(ByVal Value As Integer)
                mintConceptID = Value
            End Set
        End Property

        Public Property CostCenter() As Integer
            Get
                Return mIntCostCenter
            End Get
            Set(ByVal Value As Integer)
                mIntCostCenter = Value
            End Set
        End Property

        Public Property Base() As Decimal
            Get
                Return mdecBase
            End Get
            Set(ByVal Value As Decimal)
                mdecBase = Value
            End Set
        End Property

        Public Property Amount() As Decimal
            Get
                Return mdecAmount
            End Get
            Set(ByVal Value As Decimal)
                mdecAmount = Value
            End Set
        End Property
#End Region

        Private Sub BillValueToPay_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            mintThirdPartyType = LoadThirdPartyTypeIDConcept(Me.ConceptID)

            Me.txtIdentification.Enabled = False
            Me.cmdSearchCustomer.Enabled = False

            Me.txtAmount.Text = Me.Amount.ToString
            Me.cboListCenterCost.Enabled = False
            Me.txtBase.Enabled = False
            Me.txtBase.Text = 0.0

            Call LoadPerID(Me.ThirdPartyID)

            Call LoadAccounts(Me.ConceptID)

            'If Me.AccountingDocumentID = 5 Or Me.AccountingDocumentID = 13 Then
            If mIntCostCenter > 0 Then
                Me.cboListCenterCost.Enabled = True
                Call mLoadCenterCost()
            Else
                Me.cboListCenterCost.Enabled = False
            End If
            'End If


            'If Me.AccountingDocumentID = 14 Then
            If mintAccountCharacteristicID > 0 Then
                Me.txtBase.Enabled = True
                Me.txtporcentaje.Enabled = True
            Else
                Me.txtBase.Enabled = False
                Me.txtporcentaje.Enabled = False
            End If
            ' End If

            If blnThirdParty = True Then
                Me.txtIdentification.Enabled = True
                Me.cmdSearchCustomer.Enabled = True
            End If
        End Sub

        Private Sub btnAcept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAcept.Click
            If ValidateForm() = True Then
                Me.Close()
            End If
        End Sub

        Private Function ValidateForm() As Boolean
            If Len(Trim(Me.txtAmount.Text)) = 0 Then
                MsgBox("¡El valor para el concepto no puede estar en blanco!")
                Return False
            Else
                If CType(Me.txtAmount.Text, Decimal) = 0 Then
                    MsgBox("¡Debe digitar un valor para el concepto!")
                    Return False
                Else
                    If Me.cboListCenterCost.Enabled = True Then
                        Me.CostCenter = Me.cboListCenterCost.SelectedValue
                    End If

                    If Me.txtBase.Enabled = True Then
                        If Len(Trim(Me.txtBase.Text)) > 0 Then
                            Me.Base = CType(Me.txtBase.Text, Decimal)
                        Else
                            MsgBox("¡Debe digitar un valor para la Base!")
                            Return False
                        End If
                    End If

                    If Me.txtIdentification.Enabled = True And _
                     Len(Trim(Me.txtIdentification.Text)) = 0 Then
                        'If mintThirdPartyID = 0 Then
                        MsgBox("¡Debe seleccionar un tercero!")
                        Return False
                        'End If
                    End If

                    Amount = CType(Me.txtAmount.Text, Decimal)
                    mintConceptID = 0

                End If
            End If

            Return True
        End Function

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            mintConceptID = 0
            Me.Close()
        End Sub

        Private Sub mLoadCenterCost()
            Dim objCenterCost As New CostCenters.clsCostCenters
            Dim dsCenterCost As DataSet

            Try
                With objCenterCost
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyID = 0
                    .Code = ""
                    .Name = ""

                    dsCenterCost = .List
                End With

                Me.cboListCenterCost.DataSource = Nothing
                Me.cboListCenterCost.Items.Clear()

                Me.cboListCenterCost.DataSource = dsCenterCost.Tables(0)
                Me.cboListCenterCost.DisplayMember = "Code"
                Me.cboListCenterCost.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objCenterCost = Nothing
            End Try
        End Sub

        Private Function LoadAccounts(ByVal mintConceptID As Integer)
            Dim objAccounts As New Treasury.clsConcepts
            Dim dsAccounts As New DataSet

            Dim intIndex As Integer = 0

            Try
                objAccounts.UdlFileName = gstrBackOfficeUDLName
                objAccounts.ID = mintConceptID
                dsAccounts = objAccounts.ListAccountsOfConcept()
                'Me.DataGrid1.DataSource = dsAccounts.Tables(0)

                For intIndex = 0 To dsAccounts.Tables(0).Rows.Count - 1
                    mIntCostCenter = mIntCostCenter + Math.Abs(CType(dsAccounts.Tables(0).Rows(intIndex).Item("CostCenter"), Integer))
                    mintAccountCharacteristicID = mintAccountCharacteristicID + Math.Abs(CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountCharacteristicID"), Integer))

                    '''''''''''''''''''''

                    If CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountCharacteristicID"), Boolean) = True Or _
                    CType(dsAccounts.Tables(0).Rows(intIndex).Item("ThirdParty"), Boolean) = True Then

                        blnThirdParty = True

                    End If

                    If CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountCharacteristicID"), Boolean) = True Then


                    End If


                    'If CType(dsAccounts.Tables(0).Rows(intIndex).Item("AccountCharacteristicID"), Boolean) = True Then
                    '    blnThirdParty = True
                    'End If

                    'If CType(dsAccounts.Tables(0).Rows(intIndex).Item("ThirdParty"), Boolean) = True Then
                    '    blnThirdParty = True
                    'End If
                    ''''''''''''''''''''''

                Next

                For intIndex = 0 To dsAccounts.Tables(0).Rows.Count - 1
                Next

            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                objAccounts = Nothing
                dsAccounts = Nothing
            End Try
        End Function

        Private Function LoadThirdPartyTypeIDConcept(ByVal mintConceptID As Integer) As Integer
            Dim objSettlement As New Concepts.clsConcepts
            Dim dsSettlement As New DataSet
            Dim intThirdPartyTypeID As Integer = 0

            Dim intIndex As Integer = 0

            Try
                objSettlement.UdlFileName = gstrBackOfficeUDLName
                objSettlement.ID = mintConceptID
                objSettlement.Load()
                dsSettlement = objSettlement.Settlements

                If IsNothing(dsSettlement) = False Then

                    For intIndex = 0 To dsSettlement.Tables(0).Rows.Count - 1
                        intThirdPartyTypeID = CInt(dsSettlement.Tables(0).Rows(intIndex).Item("ThirdPartyTypeID"))

                        If intIndex > 1 Then
                            MsgBox("¡Los conceptos de caja solo llevan un asiento!", MsgBoxStyle.Exclamation)
                        End If
                    Next
                End If


            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                objSettlement = Nothing
                dsSettlement = Nothing
            End Try

            Return intThirdPartyTypeID
        End Function

        Private Sub txtAmount_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAmount.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtBase_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBase.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtAmount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAmount.LostFocus
            Me.txtAmount.Text = Format(CDec(Me.txtAmount.Text), "###,###,###.00")
        End Sub

        Private Sub txtBase_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBase.LostFocus
            Me.txtBase.Text = Format(CDec(Me.txtBase.Text), "###,###,###.00")
        End Sub

        Private Sub btnThirdParty_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        End Sub

        Private Sub cmdSearchCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchCustomer.Click
            Call SearchCustomer()
        End Sub

        Private Sub SearchCustomer()
            Dim objSearch As New frmCustomerSearch

            ''''''''''''''''''''''''''''''
            Try
                Select Case mintThirdPartyType
                    Case 1
                        objSearch.SearchName = "Cliente"
                    Case 2
                        objSearch.SearchName = "Proveedor"
                    Case 3
                        objSearch.SearchName = "Tiqueteador"
                    Case 4
                        objSearch.SearchName = "Vendedor"
                    Case 5
                        objSearch.SearchName = "Empleado Administrativo"
                    Case Else
                        objSearch.SearchName = "Cliente"
                End Select

                If mintThirdPartyType = 0 Then
                    mintThirdPartyType = 1
                End If


                objSearch.ThirdPartyTypeID = mintThirdPartyType
                objSearch.ShowDialog()

                If objSearch.OK = True Then

                    objSearch.Customer.Load()
                    mintThirdPartyID = objSearch.Customer.ThirdPartyID
                    Me.txtFirstName.Text = objSearch.Customer.ThirdParty.FirstName
                    Me.txtLastname.Text = objSearch.Customer.ThirdParty.LastName
                    Me.txtIdentification.Text = objSearch.Customer.ThirdParty.DocumentNumber

                    If mintThirdPartyID = 0 Then
                        MsgBox("Debe seleccionar un cliente")
                    End If

                Else
                    Me.txtFirstName.Text = ""
                    Me.txtLastname.Text = ""
                    Me.txtIdentification.Text = ""
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try

            ''''''''''''''''''''''''''''''

            'Select Case mintThirdPartyType
            '    Case 1
            '        Try
            '            objSearch.SearchName = "Cliente"
            '            objSearch.ThirdPartyTypeID = mintThirdPartyType
            '            objSearch.ShowDialog()

            '            If objSearch.OK = True Then

            '                objSearch.Customer.Load()
            '                mintThirdPartyID = objSearch.Customer.ThirdPartyID
            '                Me.txtFirstName.Text = objSearch.Customer.ThirdParty.FirstName
            '                Me.txtLastname.Text = objSearch.Customer.ThirdParty.LastName
            '                Me.txtIdentification.Text = objSearch.Customer.ThirdParty.DocumentNumber

            '                If mintThirdPartyID = 0 Then
            '                    MsgBox("Debe seleccionar un cliente")
            '                End If

            '            Else
            '                Me.txtFirstName.Text = ""
            '                Me.txtLastname.Text = ""
            '                Me.txtIdentification.Text = ""
            '            End If
            '        Catch ex As Exception
            '            MsgBox(ex.ToString)
            '        Finally
            '            objSearch = Nothing
            '        End Try

            '    Case 2
            '        Try
            '            objSearch.SearchName = "Proveedor"
            '            objSearch.ThirdPartyTypeID = mintThirdPartyType
            '            objSearch.ShowDialog()

            '            If objSearch.OK = True Then

            '                objSearch.Supplier.Load()
            '                mintThirdPartyID = objSearch.Supplier.ThirdPartyID
            '                Me.txtFirstName.Text = objSearch.Supplier.ThirdParty.FirstName
            '                Me.txtLastname.Text = objSearch.Supplier.ThirdParty.LastName
            '                Me.txtIdentification.Text = objSearch.Supplier.ThirdParty.DocumentNumber

            '                If mintThirdPartyID = 0 Then
            '                    MsgBox("Debe seleccionar un cliente")
            '                End If
            '            Else
            '                Me.txtFirstName.Text = ""
            '                Me.txtLastname.Text = ""
            '                Me.txtIdentification.Text = ""

            '            End If
            '        Catch ex As Exception
            '            MsgBox(ex.ToString)
            '        Finally
            '            objSearch = Nothing
            '        End Try

            '    Case Else
            '        MsgBox("El tercero solo puede ser o cliente o proveedor")

            'End Select


        End Sub

        Private Sub txtIdentification_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIdentification.Leave
            Call LoadCustomer()
        End Sub

        Private Function LoadCustomer()
            Dim objThridParty As New ThirdParties.clsThirdParties

            If Len(txtIdentification.Text) > 0 Then
                Try
                    With objThridParty
                        .UdlFileName = gstrBackOfficeUDLName
                        .DocumentNumber = txtIdentification.Text
                        .DocumentTypeID = 0
                        .LoadByDocumentNumber()

                        mintThirdPartyID = .ID
                        Me.txtFirstName.Text = .FirstName
                        Me.txtLastname.Text = .LastName
                        Me.txtIdentification.Text = .DocumentNumber

                        If mintThirdPartyID > 0 Then
                            'Me.mdsInvoice = Nothing
                        Else
                            MsgBox("No se encontro el cliente con documento: " & Me.txtIdentification.Text)
                        End If

                    End With

                Catch ex As Exception

                    MessageBox.Show("Tercero no encontrado")
                Finally
                    objThridParty = Nothing
                End Try
            End If
        End Function

        Private Function LoadPerID(ByVal intID As Integer)
            Dim objThridParty As New ThirdParties.clsThirdParties

            Try
                With objThridParty
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = intID
                    .Load()

                    mintThirdPartyID = .ID
                    Me.txtFirstName.Text = .FirstName
                    Me.txtLastname.Text = .LastName
                    Me.txtIdentification.Text = .DocumentNumber

                    If mintThirdPartyID > 0 Then
                        'Me.mdsInvoice = Nothing
                    Else
                        MsgBox("No se encontro el cliente con documento: " & Me.txtIdentification.Text)
                    End If

                End With

            Catch ex As Exception

                MessageBox.Show("Tercero no encontrado")
            Finally
                objThridParty = Nothing
            End Try

        End Function

        Private Sub txtporcentaje_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtporcentaje.TextChanged
            Dim decValor As Decimal
            If IsNumeric(txtporcentaje.Text) Then
                If IsNumeric(Me.txtBase.Text) Then
                    If CDec(txtporcentaje.Text) > 0 And CDec(txtBase.Text) > 0 Then
                        decValor = CInt(CDec(txtporcentaje.Text) * CDec(txtBase.Text) / 100)
                        txtAmount.Text = Format(decValor, "###,###,###.00")
                    End If
                End If
            End If
        End Sub

        Private Sub txtAmount_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAmount.TextChanged

        End Sub

        Private Sub txtporcentaje_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtporcentaje.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub
    End Class

End Namespace
