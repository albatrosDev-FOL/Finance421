Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class ThirdPartiesUnify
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
        Friend WithEvents lblDoc As System.Windows.Forms.Label
        Friend WithEvents txtThirdParty As System.Windows.Forms.TextBox
        Friend WithEvents cmdFindThird As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lbxTipos As System.Windows.Forms.ListBox
        Friend WithEvents lbxSelected As System.Windows.Forms.ListBox
        Friend WithEvents cmdAddDocumentType As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdRemoveDocumentType As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents ButtonLimpiarTodo As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ThirdPartiesUnify))
            Me.lblDoc = New IntegraMenuUserC.uscLabel()
            Me.txtThirdParty = New System.Windows.Forms.TextBox()
            Me.cmdFindThird = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.lbxTipos = New System.Windows.Forms.ListBox()
            Me.cmdAddDocumentType = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.cmdRemoveDocumentType = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.lbxSelected = New System.Windows.Forms.ListBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.ButtonLimpiarTodo = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
            'Me.imageList1.Images.SetKeyName(0, "add.png")
            'Me.imageList1.Images.SetKeyName(1, "back.png")
            'Me.imageList1.Images.SetKeyName(2, "cancel.png")
            'Me.imageList1.Images.SetKeyName(3, "delete.png")
            'Me.imageList1.Images.SetKeyName(4, "edit.png")
            'Me.imageList1.Images.SetKeyName(5, "i.png")
            'Me.imageList1.Images.SetKeyName(6, "next.png")
            'Me.imageList1.Images.SetKeyName(7, "play.png")
            'Me.imageList1.Images.SetKeyName(8, "save.png")
            'Me.imageList1.Images.SetKeyName(9, "search.png")
            'Me.imageList1.Images.SetKeyName(10, "settings.png")
            '
            'lblDoc
            '
            Me.lblDoc.AutoSize = True
            Me.lblDoc.Location = New System.Drawing.Point(13, 75)
            Me.lblDoc.Name = "lblDoc"
            Me.lblDoc.Size = New System.Drawing.Size(47, 13)
            Me.lblDoc.TabIndex = 12
            Me.lblDoc.Text = "Tercero:"
            '
            'txtThirdParty
            '
            Me.txtThirdParty.Location = New System.Drawing.Point(69, 71)
            Me.txtThirdParty.Name = "txtThirdParty"
            Me.txtThirdParty.Size = New System.Drawing.Size(199, 20)
            Me.txtThirdParty.TabIndex = 14
            '
            'cmdFindThird
            '
            Me.cmdFindThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird.Location = New System.Drawing.Point(274, 70)
            Me.cmdFindThird.Name = "cmdFindThird"
            Me.cmdFindThird.Size = New System.Drawing.Size(24, 23)
            Me.cmdFindThird.TabIndex = 15
            Me.cmdFindThird.Text = "..."
            '
            'lbxTipos
            '
            Me.lbxTipos.Location = New System.Drawing.Point(16, 116)
            Me.lbxTipos.Name = "lbxTipos"
            Me.lbxTipos.Size = New System.Drawing.Size(312, 95)
            Me.lbxTipos.TabIndex = 23
            '
            'cmdAddDocumentType
            '
            Me.cmdAddDocumentType.Location = New System.Drawing.Point(334, 131)
            Me.cmdAddDocumentType.Name = "cmdAddDocumentType"
            Me.cmdAddDocumentType.Size = New System.Drawing.Size(24, 24)
            Me.cmdAddDocumentType.TabIndex = 24
            Me.cmdAddDocumentType.Text = ">"
            '
            'cmdRemoveDocumentType
            '
            Me.cmdRemoveDocumentType.Location = New System.Drawing.Point(334, 161)
            Me.cmdRemoveDocumentType.Name = "cmdRemoveDocumentType"
            Me.cmdRemoveDocumentType.Size = New System.Drawing.Size(24, 24)
            Me.cmdRemoveDocumentType.TabIndex = 25
            Me.cmdRemoveDocumentType.Text = "<"
            '
            'lbxSelected
            '
            Me.lbxSelected.Location = New System.Drawing.Point(364, 116)
            Me.lbxSelected.Name = "lbxSelected"
            Me.lbxSelected.Size = New System.Drawing.Size(312, 95)
            Me.lbxSelected.TabIndex = 26
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(13, 100)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(61, 13)
            Me.Label1.TabIndex = 27
            Me.Label1.Text = "Disponibles"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(365, 100)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(72, 13)
            Me.Label2.TabIndex = 28
            Me.Label2.Text = "Seleccionado"
            '
            'ButtonLimpiarTodo
            '
            Me.ButtonLimpiarTodo.Location = New System.Drawing.Point(601, 217)
            Me.ButtonLimpiarTodo.Name = "ButtonLimpiarTodo"
            Me.ButtonLimpiarTodo.Size = New System.Drawing.Size(75, 23)
            Me.ButtonLimpiarTodo.TabIndex = 29
            Me.ButtonLimpiarTodo.Text = "Limpiar todo"
            '
            'ThirdPartiesUnify
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.ButtonLimpiarTodo)
            Me.Controls.Add(Me.Label2)
            Me.Controls.Add(Me.Label1)
            Me.Controls.Add(Me.txtThirdParty)
            Me.Controls.Add(Me.lblDoc)
            Me.Controls.Add(Me.lbxSelected)
            Me.Controls.Add(Me.cmdRemoveDocumentType)
            Me.Controls.Add(Me.cmdAddDocumentType)
            Me.Controls.Add(Me.lbxTipos)
            Me.Controls.Add(Me.cmdFindThird)
            Me.Name = "ThirdPartiesUnify"
            Me.Size = New System.Drawing.Size(686, 247)
            Me.Controls.SetChildIndex(Me.cmdFindThird, 0)
            Me.Controls.SetChildIndex(Me.lbxTipos, 0)
            Me.Controls.SetChildIndex(Me.cmdAddDocumentType, 0)
            Me.Controls.SetChildIndex(Me.cmdRemoveDocumentType, 0)
            Me.Controls.SetChildIndex(Me.lbxSelected, 0)
            Me.Controls.SetChildIndex(Me.lblDoc, 0)
            Me.Controls.SetChildIndex(Me.txtThirdParty, 0)
            Me.Controls.SetChildIndex(Me.Label1, 0)
            Me.Controls.SetChildIndex(Me.Label2, 0)
            Me.Controls.SetChildIndex(Me.ButtonLimpiarTodo, 0)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Private mintThirdPartyID As Integer

        Private Sub ThirdPartiesUnify_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
                Case 6 'Editar
                Case 7 'Grabar
                    If MsgBox("Está seguro de unificar el Tipo de Tercero, este cambio se verá reflejado en todas las consultas y reportes que tengan involucrados al mismo," + Constants.vbCrLf + "Valide que los terceros a unificar se encuentren creados como clientes.", MsgBoxStyle.YesNo, "Unificacion Terceros") = MsgBoxResult.Yes Then
                        Call SaveItem()
                    Else
                        Me.txtThirdParty.Text = ""
                    End If
                Case 8 'DesHacer
                Case 9 'Delete
                Case 10 'Exit
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
        Private Sub cmdFindThird_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindThird.Click
            Call SearchCustomer()
        End Sub

        Private Sub txtThirdParty_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtThirdParty.Leave
            If Me.txtThirdParty.Text <> "" Then

                Dim objThirdParty As ThirdParties.clsThirdParties

                objThirdParty = New ThirdParties.clsThirdParties

                Try
                    With objThirdParty
                        .UdlFileName = gstrBackOfficeUDLName
                        .DocumentTypeID = 0
                        .DocumentNumber = Me.txtThirdParty.Text

                        .LoadByDocumentNumber()

                        If IsNothing(.FirstName) Then
                            Call SearchCustomer()
                        Else
                            Me.txtThirdParty.Text = .DocumentNumber
                            'Me.lblThird.Text = .FirstName + Space(2) + .LastName
                            mintThirdPartyID = .ID
                            'Me.lbxTipos.Items.Clear()
                            Call gLoadComboBoxWithDocuments(.DocumentNumber, Me.lbxTipos)
                            'Me.lbxSelected.Items.Clear()
                            Me.txtThirdParty.Text = ""
                        End If
                    End With

                    objThirdParty = Nothing
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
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
                    'Me.lblThird.Text = objSearch.ThridParty.FirstName & Space(2) & objSearch.ThridParty.LastName
                    Call gLoadComboBoxWithDocuments(objSearch.ThridParty.DocumentNumber, Me.lbxTipos)
                    'Me.lbxSelected.Items.Clear()
                    Me.txtThirdParty.Text = ""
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

        Private Sub gLoadComboBoxWithDocuments(ByVal strDocumentNumber As String, ByRef objListBox As ListBox)
            Dim objThirdParty As ThirdParties.clsThirdParties
            objThirdParty = New ThirdParties.clsThirdParties
            objThirdParty.UdlFileName = gstrBackOfficeUDLName

            Dim intIndex As Integer
            objListBox.DataSource = Nothing
            'objListBox.Items.Clear()
            For Each dr As DataRow In objThirdParty.LoadByDocumentTypes(strDocumentNumber).Tables(0).Rows
                Dim item As String
                item = CType(dr("ID"), String) & Space(3) & dr("Name") & Space(3) & strDocumentNumber & Space(3) & dr("NombreApellido")
                If Me.lbxTipos.Items.IndexOf(item) >= 0 Or Me.lbxSelected.Items.IndexOf(item) >= 0 Then
                    MessageBox.Show("Ya existe el tercero en la lista", "Informacion!!", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    objListBox.Items.Add(item)
                End If

            Next

        End Sub

        Private Sub SaveItem()
            Dim objThirdParty As ThirdParties.clsThirdParties
            objThirdParty = New ThirdParties.clsThirdParties
            Dim intindex As Integer
            Dim intQueda As Integer
            Dim intSale As Integer
            Dim objrow As DataRow

            Try
                If mValidate() = True Then
                    Dim itemQueda As String
                    itemQueda = Me.lbxSelected.Items.Item(0)
                    intQueda = CType(Mid(itemQueda, 1, InStr(itemQueda, "   ", CompareMethod.Text)), Integer)
                    For Each itemSale As String In Me.lbxSelected.Items
                        intSale = CType(Mid(itemSale, 1, InStr(itemSale, "   ", CompareMethod.Text)), Integer)
                        If itemSale <> itemQueda Then
                            With objThirdParty
                                .UdlFileName = gstrBackOfficeUDLName
                                .UnifyThirdParties(gstrUsuario, intQueda, intSale, itemSale)
                            End With

                        End If
                    Next
                    'For intindex = 0 To Me.lbxTipos.Items.Count - 1
                    '    intSale = CType(Mid(Me.lbxTipos.Items.Item(intindex), 1, InStr(Me.lbxTipos.Items.Item(intindex), "   ", CompareMethod.Text)), Integer)
                    '    With objThirdParty
                    '        .DocumentNumber = Me.txtThirdParty.Text
                    '        .UdlFileName = gstrBackOfficeUDLName
                    '        .UnifyThirdParties(gstrUsuario, intQueda, intSale)
                    '    End With
                    'Next


                    Call gTlbDeActivateNavigation()

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.txtThirdParty.Text = ""

                    MsgBox("La unificacion del tercero se ha realizado satisfactoriamente")
                    Me.txtThirdParty.Text = ""
                    'Me.lblThird.Text = ""
                    Me.lbxSelected.Items.Clear()
                    Me.lbxTipos.Items.Clear()
                Else
                    Me.txtThirdParty.Text = ""
                    Me.txtThirdParty.Focus()
                End If


            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objThirdParty = Nothing
            End Try
        End Sub

        Private Function mValidate() As Boolean

            mValidate = True

            Try

                If Me.lbxSelected.Items.Count = 0 Then
                    MessageBox.Show("Falta Selecionar el tipo de documento a unificar!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                End If

                If Me.lbxSelected.Items.Count = 1 And Me.lbxTipos.Items.Count = 0 Then
                    MessageBox.Show("El tercero solo tiene un tipo de documento!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Function

        Private Sub cmdAddDocumentType_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddDocumentType.Click
            Dim intSelected As Integer
            If lbxTipos.Items.Count > 0 And lbxTipos.SelectedItem <> Nothing Then
                'If lbxSelected.Items.Count = 0 Then
                Me.lbxSelected.Items.Add(Me.lbxTipos.SelectedItem)
                Me.lbxTipos.Items.Remove(Me.lbxTipos.SelectedItem)
                'Else
                '    For intSelected = 0 To lbxSelected.Items.Count - 1
                '        Me.lbxTipos.Items.Add(Me.lbxSelected.Items.Item(intSelected))
                '        'Me.lbxSelected.Items.Clear()
                '    Next
                '    Me.lbxSelected.Items.Add(Me.lbxTipos.SelectedItem)
                '    Me.lbxTipos.Items.RemoveAt(Me.lbxTipos.SelectedIndex)
                'End If
            End If
        End Sub

        Private Sub cmdRemoveDocumentType_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRemoveDocumentType.Click
            If lbxSelected.Items.Count > 0 And lbxSelected.SelectedItem <> Nothing Then
                Me.lbxTipos.Items.Add(Me.lbxSelected.SelectedItem)
                Me.lbxSelected.Items.Remove(Me.lbxSelected.SelectedItem)
            End If
        End Sub

        Private Sub ButtonLimpiarTodo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonLimpiarTodo.Click
            Me.lbxTipos.Items.Clear()
            Me.lbxSelected.Items.Clear()
        End Sub
    End Class
End Namespace

