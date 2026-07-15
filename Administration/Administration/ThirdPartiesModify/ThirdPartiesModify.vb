Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmThirdPartiesModify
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
        Friend WithEvents cmdFindThird As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtThirdParty As System.Windows.Forms.TextBox
        Friend WithEvents lblDoc As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents txtNewIdentification As System.Windows.Forms.TextBox
        Public WithEvents TextBoxDV As TextBox
        Friend WithEvents LabelDV As Label
        Friend WithEvents lblThird As System.Windows.Forms.Label

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.cmdFindThird = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtThirdParty = New System.Windows.Forms.TextBox()
            Me.lblDoc = New IntegraMenuUserC.uscLabel()
            Me.txtNewIdentification = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.lblThird = New IntegraMenuUserC.uscLabel()
            Me.TextBoxDV = New System.Windows.Forms.TextBox()
            Me.LabelDV = New IntegraMenuUserC.uscLabel()
            Me.SuspendLayout()
            '
            'imageList1
            '
            Me.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth16Bit
            Me.imageList1.ImageSize = New System.Drawing.Size(25, 25)
            Me.imageList1.ImageStream = Nothing
            '
            'cmdFindThird
            '
            Me.cmdFindThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird.Location = New System.Drawing.Point(328, 64)
            Me.cmdFindThird.Name = "cmdFindThird"
            Me.cmdFindThird.Size = New System.Drawing.Size(24, 23)
            Me.cmdFindThird.TabIndex = 1
            Me.cmdFindThird.Text = "..."
            '
            'txtThirdParty
            '
            Me.txtThirdParty.Location = New System.Drawing.Point(66, 66)
            Me.txtThirdParty.Name = "txtThirdParty"
            Me.txtThirdParty.Size = New System.Drawing.Size(256, 20)
            Me.txtThirdParty.TabIndex = 0
            '
            'lblDoc
            '
            Me.lblDoc.AutoSize = True
            Me.lblDoc.Location = New System.Drawing.Point(13, 69)
            Me.lblDoc.Name = "lblDoc"
            Me.lblDoc.Size = New System.Drawing.Size(47, 13)
            Me.lblDoc.TabIndex = 11
            Me.lblDoc.Text = "Tercero:"
            '
            'txtNewIdentification
            '
            Me.txtNewIdentification.Location = New System.Drawing.Point(127, 116)
            Me.txtNewIdentification.Name = "txtNewIdentification"
            Me.txtNewIdentification.Size = New System.Drawing.Size(131, 20)
            Me.txtNewIdentification.TabIndex = 3
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(13, 119)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(108, 13)
            Me.Label3.TabIndex = 17
            Me.Label3.Text = "Nueva Identificación:"
            '
            'lblThird
            '
            Me.lblThird.Location = New System.Drawing.Point(13, 90)
            Me.lblThird.Name = "lblThird"
            Me.lblThird.Size = New System.Drawing.Size(320, 23)
            Me.lblThird.TabIndex = 2
            '
            'TextBoxDV
            '
            Me.TextBoxDV.Enabled = False
            Me.TextBoxDV.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.TextBoxDV.Location = New System.Drawing.Point(284, 116)
            Me.TextBoxDV.Name = "TextBoxDV"
            Me.TextBoxDV.Size = New System.Drawing.Size(49, 20)
            Me.TextBoxDV.TabIndex = 126
            '
            'LabelDV
            '
            Me.LabelDV.AutoSize = True
            Me.LabelDV.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.LabelDV.Location = New System.Drawing.Point(265, 118)
            Me.LabelDV.Name = "LabelDV"
            Me.LabelDV.Size = New System.Drawing.Size(10, 13)
            Me.LabelDV.TabIndex = 127
            Me.LabelDV.Text = "-"
            '
            'frmThirdPartiesModify
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.TextBoxDV)
            Me.Controls.Add(Me.LabelDV)
            Me.Controls.Add(Me.lblThird)
            Me.Controls.Add(Me.Label3)
            Me.Controls.Add(Me.txtNewIdentification)
            Me.Controls.Add(Me.txtThirdParty)
            Me.Controls.Add(Me.lblDoc)
            Me.Controls.Add(Me.cmdFindThird)
            Me.Name = "frmThirdPartiesModify"
            Me.Size = New System.Drawing.Size(364, 152)
            Me.Controls.SetChildIndex(Me.cmdFindThird, 0)
            Me.Controls.SetChildIndex(Me.lblDoc, 0)
            Me.Controls.SetChildIndex(Me.txtThirdParty, 0)
            Me.Controls.SetChildIndex(Me.txtNewIdentification, 0)
            Me.Controls.SetChildIndex(Me.Label3, 0)
            Me.Controls.SetChildIndex(Me.lblThird, 0)
            Me.Controls.SetChildIndex(Me.LabelDV, 0)
            Me.Controls.SetChildIndex(Me.TextBoxDV, 0)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Private mintRowCount As Integer
        Private mintThirdPartyID As Integer
        Private DocumentTypeID As Integer
        Private Naturaleza As String


#Region "PROPERTIES"
        Public Property ThirdPartyID() As Integer
            Get
                Return mintThirdPartyID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyID = Value
            End Set
        End Property





#End Region

        Private Sub frmEmployees_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'TlbtDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 'Buscar
                Case 5 'Nuevo
                    Call gTlbDeActivateNavigation()

                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)
                Case 6 'Editar
                Case 7 'Grabar
                    If MsgBox("Está seguro de cambiar el Número de Identificación del Tercero, este cambio se verá reflejado en todas las consultas y reportes que tengan involucrados a este tercero", MsgBoxStyle.YesNo, "Modificación Identificación") = MsgBoxResult.Yes Then
                        Call SaveItem()
                    Else
                        Me.txtNewIdentification.Text = ""
                    End If
                Case 8 'DesHacer

                Case 9 'Delete
                Case 10 'Exit
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub SaveItem()
            Dim objThirdParty As ThirdParties.clsThirdParties
            objThirdParty = New ThirdParties.clsThirdParties
            Dim intindex As Integer
            Dim objrow As DataRow

            Try
                If mValidate() = True Then

                    If Me.DocumentTypeID = 4 Then
                        With objThirdParty
                            .UdlFileName = gstrBackOfficeUDLName
                            .ID = mintThirdPartyID
                            .DocumentNumber = Me.txtNewIdentification.Text
                            .MstrDigitVerification1 = Me.TextBoxDV.Text
                            .UpdateIdentficationNumber(gstrUsuario)
                        End With
                    Else
                        With objThirdParty
                            .UdlFileName = gstrBackOfficeUDLName
                            .ID = mintThirdPartyID
                            .DocumentNumber = Me.txtNewIdentification.Text
                            .UpdateIdentficationNumber(gstrUsuario)
                        End With
                    End If


                    Call gTlbDeActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.txtNewIdentification.Text = ""
                    Me.txtThirdParty.Text = ""
                    Me.lblThird.Text = ""

                    MsgBox("La Modificación del Número de Identificación se ha realizado satisfactoriamente")
                Else
                    Me.txtNewIdentification.Text = ""
                    Me.txtNewIdentification.Focus()
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objThirdParty = Nothing
            End Try
        End Sub

        Private Function mValidate() As Boolean
            Dim objThirdParty As ThirdParties.clsThirdParties

            mValidate = True


            If Len(Me.txtThirdParty.Text) = 0 Then
                MessageBox.Show("Falta Selecionar el tercero!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtNewIdentification.Text) = 0 Then
                MessageBox.Show("Falta Digitar el nuevo documento del tercero!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If


            If (Me.DocumentTypeID = "4" And Me.Naturaleza = "Jurídica" And Me.txtNewIdentification.Text.Length <> 9) Then
                MessageBox.Show("El número de identificacion debe ser de nueve (9) digitos.", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            If (Me.DocumentTypeID = "4" And Me.Naturaleza = "Natural" AndAlso Me.txtNewIdentification.Text.Length < 6) Then
                MessageBox.Show("El número de identificacion debe ser mayor o igual a seis (6)", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            If (Me.DocumentTypeID = "1" AndAlso Me.txtNewIdentification.Text.Length < 6) Then
                MessageBox.Show("El número de identificacion debe ser mayor o igual a seis (6)", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            Dim strValidaSubThirdParty = ValidateSubThirdParties()
            If Not String.IsNullOrEmpty(strValidaSubThirdParty) Then
                MessageBox.Show(strValidaSubThirdParty, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            objThirdParty = New ThirdParties.clsThirdParties

            Try
                With objThirdParty
                    .UdlFileName = gstrBackOfficeUDLName
                    .DocumentTypeID = 0
                    .DocumentNumber = Me.txtNewIdentification.Text

                    .LoadByDocumentNumber()

                    If Not IsNothing(.FirstName) Then
                        MessageBox.Show("Documento ya pertenece a un tercero: " + .FirstName + Space(2) + .LastName, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        mValidate = False
                        Exit Function
                    End If
                End With

                objThirdParty = Nothing
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Function


        Public Function ValidateSubThirdParties() As String
            Try
                Dim objThirdParty As New ThirdParties.clsThirdParties

                With objThirdParty
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintThirdPartyID
                    .ListSubClientsClient()

                    If .ListSubClientsClient().Tables().Count > 0 Then

                        Dim dtResultSubClient = .ListSubClientsClient().Tables(0)

                        If dtResultSubClient.Rows.Count > 0 Then

                            If dtResultSubClient.Rows(0)(3).ToString() = "Principal" Then

                                Dim strMsj As String
                                strMsj = "No se puede modificar el NIT por ser Cliente principal de los SubClientes : "

                                For Each item As DataRow In dtResultSubClient.Rows
                                    strMsj = strMsj & dtResultSubClient.Rows(0)("FirstName").ToString()
                                Next

                                Return strMsj

                            ElseIf dtResultSubClient.Rows(0)(3).ToString() = "SubCliente" Then
                                Return "No se puede modificar el NIT por ser subcliente del cliente : " & dtResultSubClient.Rows(0)("FirstName").ToString()
                            End If
                        End If
                    End If
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Function




        Private Sub cmdFindThird_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindThird.Click
            TextBoxDV.Text = ""
            TextBoxDV.Enabled = False
            Call SearchCustomer()
            Call LoadThirdParty()
            If Me.DocumentTypeID <> 4 Then
                Me.TextBoxDV.Visible = False
                LabelDV.Visible = False
            Else
                Me.TextBoxDV.Visible = True
                LabelDV.Visible = True
            End If

        End Sub
        Private Sub LoadThirdParty()
            Dim objThirdParty As ThirdParties.clsThirdParties
            objThirdParty = New ThirdParties.clsThirdParties

            Try

                With objThirdParty
                    objThirdParty.UdlFileName = gstrBackOfficeUDLName
                    objThirdParty.ID = mintThirdPartyID
                    objThirdParty.Load()
                    Me.DocumentTypeID = objThirdParty.DocumentTypeID
                    Me.Naturaleza = objThirdParty.Naturaleza
                    objThirdParty = Nothing

                    Dim strValidThirdParty = ValidateSubThirdParties()

                    If Not String.IsNullOrEmpty(strValidThirdParty) Then
                        Throw New Exception(strValidThirdParty)
                    End If

                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objThirdParty = Nothing
            End Try
        End Sub

        Private Sub SearchCustomer()
            Dim objSearch As New frmCustomerSearch
            Try

                objSearch.ThirdPartyTypeID = 0
                objSearch.SearchName = "Buscar Tercero"
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    mintThirdPartyID = objSearch.ThridParty.ID
                    Me.txtThirdParty.Text = objSearch.ThridParty.DocumentNumber
                    Me.lblThird.Text = IIf(objSearch.ThridParty.DocumentTypeID <> 4, objSearch.ThridParty.FirstName & Space(2) & objSearch.ThridParty.LastName, objSearch.ThridParty.FirstName)
                Else
                    mintThirdPartyID = 0
                    Exit Sub
                End If

            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Sub txtThirdParty_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtThirdParty.Leave
            Dim objThirdParty As ThirdParties.clsThirdParties

            objThirdParty = New ThirdParties.clsThirdParties

            Try
                With objThirdParty
                    .UdlFileName = gstrBackOfficeUDLName
                    .DocumentTypeID = 0
                    .DocumentNumber = Me.txtThirdParty.Text

                    .LoadByDocumentNumber()

                    If IsNothing(.FirstName) Then
                        ''MessageBox.Show("Tercero no se encuentra en la Base de Datos: ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Call SearchCustomer()
                    Else
                        Me.txtThirdParty.Text = .DocumentNumber
                        Me.lblThird.Text = .FirstName + Space(2) + .LastName
                        mintThirdPartyID = .ID
                    End If
                    Call LoadThirdParty()
                    If Me.DocumentTypeID <> 4 Then
                        Me.TextBoxDV.Visible = False
                        LabelDV.Visible = False
                    Else
                        Me.TextBoxDV.Visible = True
                        LabelDV.Visible = True
                    End If
                End With

                objThirdParty = Nothing
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub txtNewIdentification_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNewIdentification.LostFocus
            txtNewIdentification.Text = Format(Val(txtNewIdentification.Text), "############")
            If Me.DocumentTypeID = 4 Then
                TextBoxDV.Text = calculateVD(txtNewIdentification.Text)
            End If
        End Sub
        Public Function calculateVD(ByVal Nit As String) As String
            Dim Temp As String
            Dim Contador As Integer
            Dim Residuo As Integer
            Dim Acumulador As Integer
            Dim Vector As Integer() = New Integer(14) {}
            Vector(0) = 3
            Vector(1) = 7
            Vector(2) = 13
            Vector(3) = 17
            Vector(4) = 19
            Vector(5) = 23
            Vector(6) = 29
            Vector(7) = 37
            Vector(8) = 41
            Vector(9) = 43
            Vector(10) = 47
            Vector(11) = 53
            Vector(12) = 59
            Vector(13) = 67
            Vector(14) = 71
            Acumulador = 0
            Residuo = 0
            For Contador = 0 To Nit.Length - 1
                Temp = Nit((Nit.Length - 1) - Contador).ToString()
                Acumulador = Acumulador + (Convert.ToInt32(Temp) * Vector(Contador))
            Next

            Residuo = Acumulador Mod 11
            If Residuo > 1 Then Return Convert.ToString(11 - Residuo)
            Return Residuo.ToString()
        End Function


        Private Sub txtNewIdentification_Leave(sender As Object, e As EventArgs) Handles txtNewIdentification.Leave
            If Me.DocumentTypeID = 4 Then
                TextBoxDV.Text = calculateVD(txtNewIdentification.Text)
            End If
        End Sub

        Private Sub txtThirdParty_TextChanged(sender As Object, e As EventArgs) Handles txtThirdParty.TextChanged

        End Sub
    End Class
End Namespace

