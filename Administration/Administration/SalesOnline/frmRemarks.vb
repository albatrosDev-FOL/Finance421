
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports DB_Component_V2
Imports SalesOnline.clsOnline
Imports RCOnline
Imports System.Configuration
'Imports AmadeusLATAM.MBO.AutomatedDocuments.TreasuryRCOnline

Namespace Administration
    Public Class frmRemarks
        'Inherits System.Windows.Forms.Form
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private objParameters As Collection
        Friend WithEvents tabProducts As TabControl
        Friend WithEvents tabList As TabPage
        Friend WithEvents grdRemarks As DataGrid
        Private mintTypeD As Integer
        Private mstrRaw As String
        Private mstrDesc As String
        Private mblnActive As Boolean
        Private mblnEdit As Boolean
        Private mintRowCount As Integer
        Private objReamrks As New List(Of String)
        Friend WithEvents tabDetail As TabPage
        Friend WithEvents chkActivo As CheckBox
        Friend WithEvents txtDescription As TextBox
        Friend WithEvents txtStructure As TextBox
        Friend WithEvents Label3 As Label
        Friend WithEvents rdbBool As RadioButton
        Friend WithEvents rdbText As RadioButton
        Friend WithEvents rdbNumber As RadioButton
        Friend WithEvents Label2 As Label
        Friend WithEvents Label1 As Label
        Private mintCode As Integer
#Region " Windows Form Designer generated code "

        Public Sub New()
            MyBase.New()
            'This call is required by the Windows Form Designer.
            InitializeComponent()
            'Add any initialization after the InitializeComponent() call
        End Sub


#Region "Variable"
        Private blnEdit As Boolean
        Private suser As String
        Private Edita As Boolean = True
        Private checkRadio As RadioButton
        Friend WithEvents errObligatorios As System.Windows.Forms.ErrorProvider
        Const CambiaFechaCreacionCliente = 294
#End Region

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

        Public Property TypeD As Integer
            Get
                Return MintTypeD2
            End Get
            Set(value As Integer)
                MintTypeD2 = value
            End Set
        End Property

        Public Property Raw As String
            Get
                Return mstrRaw
            End Get
            Set(value As String)
                mstrRaw = value
            End Set
        End Property







        Public Property MintTypeD2 As Integer
            Get
                Return mintTypeD
            End Get
            Set(value As Integer)
                mintTypeD = value
            End Set
        End Property



        Public Property Desc As String
            Get
                Return mstrDesc
            End Get
            Set(value As String)
                mstrDesc = value
            End Set
        End Property

        Public Property Edit As Boolean
            Get
                Return mblnEdit
            End Get
            Set(value As Boolean)
                mblnEdit = value
            End Set
        End Property

        Public Property Code As Integer
            Get
                Return mintCode
            End Get
            Set(value As Integer)
                mintCode = value
            End Set
        End Property

        Public Property Active As Boolean
            Get
                Return mblnActive
            End Get
            Set(value As Boolean)
                mblnActive = value
            End Set
        End Property

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRemarks))
        Me.checkRadio = New System.Windows.Forms.RadioButton()
        Me.errObligatorios = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.tabProducts = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdRemarks = New System.Windows.Forms.DataGrid()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.chkActivo = New System.Windows.Forms.CheckBox()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.txtStructure = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.rdbBool = New System.Windows.Forms.RadioButton()
        Me.rdbText = New System.Windows.Forms.RadioButton()
        Me.rdbNumber = New System.Windows.Forms.RadioButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.errObligatorios,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabProducts.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdRemarks,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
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
        'checkRadio
        '
        Me.checkRadio.Location = New System.Drawing.Point(0, 0)
        Me.checkRadio.Name = "checkRadio"
        Me.checkRadio.Size = New System.Drawing.Size(104, 24)
        Me.checkRadio.TabIndex = 0
        '
        'errObligatorios
        '
        Me.errObligatorios.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.errObligatorios.ContainerControl = Me
        Me.errObligatorios.RightToLeft = true
        '
        'tabProducts
        '
        Me.tabProducts.Controls.Add(Me.tabList)
        Me.tabProducts.Controls.Add(Me.tabDetail)
        Me.tabProducts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabProducts.Location = New System.Drawing.Point(0, 56)
            Me.tabProducts.Multiline = True
            Me.tabProducts.Name = "tabProducts"
            Me.tabProducts.SelectedIndex = 0
            Me.tabProducts.Size = New System.Drawing.Size(773, 494)
            Me.tabProducts.TabIndex = 10
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.grdRemarks)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(765, 468)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'grdRemarks
            '
            Me.grdRemarks.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdRemarks.DataMember = ""
            Me.grdRemarks.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdRemarks.Location = New System.Drawing.Point(3, 3)
            Me.grdRemarks.Name = "grdRemarks"
            Me.grdRemarks.ReadOnly = True
            Me.grdRemarks.Size = New System.Drawing.Size(759, 463)
            Me.grdRemarks.TabIndex = 0
            '
            'tabDetail
            '
            Me.tabDetail.Controls.Add(Me.chkActivo)
            Me.tabDetail.Controls.Add(Me.txtDescription)
            Me.tabDetail.Controls.Add(Me.txtStructure)
            Me.tabDetail.Controls.Add(Me.Label3)
            Me.tabDetail.Controls.Add(Me.rdbBool)
            Me.tabDetail.Controls.Add(Me.rdbText)
            Me.tabDetail.Controls.Add(Me.rdbNumber)
            Me.tabDetail.Controls.Add(Me.Label2)
            Me.tabDetail.Controls.Add(Me.Label1)
            Me.tabDetail.Location = New System.Drawing.Point(4, 22)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(765, 468)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'chkActivo
            '
            Me.chkActivo.AutoSize = True
            Me.chkActivo.Location = New System.Drawing.Point(20, 118)
            Me.chkActivo.Name = "chkActivo"
            Me.chkActivo.Size = New System.Drawing.Size(56, 17)
            Me.chkActivo.TabIndex = 4
            Me.chkActivo.Text = "Activo"
            Me.chkActivo.UseVisualStyleBackColor = True
            '
            'txtDescription
            '
            Me.txtDescription.Location = New System.Drawing.Point(114, 45)
            Me.txtDescription.MaxLength = 50
            Me.txtDescription.Name = "txtDescription"
            Me.txtDescription.Size = New System.Drawing.Size(525, 20)
            Me.txtDescription.TabIndex = 3
            '
            'txtStructure
            '
            Me.txtStructure.Location = New System.Drawing.Point(114, 12)
            Me.txtStructure.MaxLength = 20
            Me.txtStructure.Name = "txtStructure"
            Me.txtStructure.Size = New System.Drawing.Size(142, 20)
            Me.txtStructure.TabIndex = 3
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(17, 84)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(69, 13)
            Me.Label3.TabIndex = 2
            Me.Label3.Text = "Tipo de Dato"
            '
            'rdbBool
            '
            Me.rdbBool.AutoSize = True
            Me.rdbBool.Location = New System.Drawing.Point(276, 84)
            Me.rdbBool.Name = "rdbBool"
            Me.rdbBool.Size = New System.Drawing.Size(110, 17)
            Me.rdbBool.TabIndex = 1
            Me.rdbBool.Text = "Verdadero/Falsdo"
            Me.rdbBool.UseVisualStyleBackColor = True
            '
            'rdbText
            '
            Me.rdbText.AutoSize = True
            Me.rdbText.Location = New System.Drawing.Point(204, 84)
            Me.rdbText.Name = "rdbText"
            Me.rdbText.Size = New System.Drawing.Size(52, 17)
            Me.rdbText.TabIndex = 1
            Me.rdbText.Text = "Texto"
            Me.rdbText.UseVisualStyleBackColor = True
            '
            'rdbNumber
            '
            Me.rdbNumber.AutoSize = True
            Me.rdbNumber.Checked = True
            Me.rdbNumber.Location = New System.Drawing.Point(114, 84)
            Me.rdbNumber.Name = "rdbNumber"
            Me.rdbNumber.Size = New System.Drawing.Size(70, 17)
            Me.rdbNumber.TabIndex = 1
            Me.rdbNumber.TabStop = True
            Me.rdbNumber.Text = "Numérico"
            Me.rdbNumber.UseVisualStyleBackColor = True
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(17, 52)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(63, 13)
            Me.Label2.TabIndex = 0
            Me.Label2.Text = "Descripcion"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(17, 20)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(55, 13)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Estructura"
            '
            'frmRemarks
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabProducts)
            Me.errObligatorios.SetIconAlignment(Me, System.Windows.Forms.ErrorIconAlignment.TopRight)
            Me.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.Name = "frmRemarks"
            Me.Size = New System.Drawing.Size(773, 550)
            Me.Controls.SetChildIndex(Me.tabProducts, 0)
        CType(Me.errObligatorios,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabProducts.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdRemarks,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.tabDetail.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private Sub Save()
            If ValidarCampos() Then
                Dim objSalesOnline As New SalesOnline.clsOnline.clsOnline
                objSalesOnline.UdlFileName = "BackOffice.udl"
                If rdbText.Checked Then
                    Me.mintTypeD = 2
                End If
                If rdbNumber.Checked Then
                    Me.mintTypeD = 1
                End If
                If rdbBool.Checked Then
                    Me.mintTypeD = 3
                End If

                Me.mstrDesc = Me.txtDescription.Text
                Me.mstrRaw = Me.txtStructure.Text

                If Me.chkActivo.CheckState = CheckState.Checked Then
                    Me.mblnActive = True
                Else
                    Me.mblnActive = False
                End If

                If Me.mblnEdit Then
                    If objSalesOnline.UpdateConfigurationRemarks(Me.Code, Me.mstrDesc, Me.mintTypeD, mblnActive) Then
                        MessageBox.Show("Configuración de Remarks actualizada correctamente", "Configuración Remarks", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        MessageBox.Show("Ocurrió un error actualizando la Configuración de Remarks", "Configuración Remarks", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Else
                    If objSalesOnline.SaveConfigurationRemarks(Me.mstrRaw, Me.mstrDesc, Me.mintTypeD, mblnActive) Then
                        MessageBox.Show("Configuración de Reamrks almacenada correctamente", "Configuración Remarks", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        MessageBox.Show("Ocurrió un error almacenando la Configuración de Remarks", "Configuración Remarks", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End If
                objSalesOnline = Nothing
            End If
            Call gTlbActivateNavigation()
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.ActualizarGrilla()

            Me.tabDetail.Enabled = False
            Me.tabProducts.SelectedTab = Me.tabList
        End Sub

        Private Function ValidarCampos() As Boolean
            Me.errObligatorios.Clear()
            Dim errorCount As Integer
            Dim resp As Boolean
            resp = True
            errorCount = 0
            If Me.txtStructure.Text = "" Then
                Me.errObligatorios.SetError(Me.txtStructure, "Debe digitar una estructura del Remark")
                errorCount = errorCount + 1
            End If
            If Not mblnEdit Then

                If Me.txtStructure.Text.Contains("RM*") Then
                    Me.errObligatorios.SetError(Me.txtStructure, "No debe contener RM*")
                    errorCount = errorCount + 1
                End If
            End If
            If Not mblnEdit Then

                If Me.txtStructure.Text.Contains("/") Then
                    Me.errObligatorios.SetError(Me.txtStructure, "No debe contener /")
                    errorCount = errorCount + 1
                End If
            End If
            If Me.txtDescription.Text = "" Then
                Me.errObligatorios.SetError(Me.txtDescription, "Debe digitar la descripción del Remark")
                errorCount = errorCount + 1
            End If
            If Not Me.mblnEdit Then
                If Not ValidateRemark(Me.txtStructure.Text) Then
                    MessageBox.Show("El Remark " & " ya existe, por favor modificarlo o borrarlo", "Campos obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    resp = False
                End If
            End If

            If errorCount > 0 Then
                MessageBox.Show("Existen campos no diligenciados, por favor verifique", "Campos obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Error)
                resp = False
            End If
            Return resp
        End Function
        Private Sub ActualizarGrilla()
            Dim objSalesOnline As New SalesOnline.clsOnline.clsOnline
            objSalesOnline.UdlFileName = "BackOffice.udl"
            Dim dsdatos As New DataSet()
            dsdatos = objSalesOnline.Loademarks()
            mintRowCount = dsdatos.Tables(0).Rows.Count - 1
            Me.grdRemarks.DataSource = dsdatos.Tables(0)
            objSalesOnline = Nothing


            For Each dr As DataRow In dsdatos.Tables(0).Rows
                objReamrks.Add(dr.Item("Remark").ToString())
            Next
        End Sub
        Private Sub frmRemarks_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

            gTlbDeActivateNavigation()
            gTlbActivateButton(enButtons.DeleteButton)
            gTlbActivateButton(enButtons.EditButton)
            gTlbActivateButton(enButtons.SearchButton)
            gTlbActivateButton(enButtons.UndoButton)
            gTlbActivateButton(enButtons.NewButton)

            ActualizarGrilla()
            mblnEdit = True
        End Sub
        Private Function ValidateRemark(ByVal rm As String) As Boolean
            Dim blnresul As Boolean
            If objReamrks.Contains(rm) Then
                blnresul = False
            Else
                blnresul = True
            End If
            Return blnresul

        End Function
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdRemarks)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdRemarks)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdRemarks, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdRemarks, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar

                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()

                    Call gTlbDeActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True
                    Me.tabProducts.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call Save()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.tabProducts.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub DeleteItem()

        End Sub
        Private Sub EditItem()
            Try
                Me.mintCode = CType(Me.grdRemarks.Item(Me.grdRemarks.CurrentCell.RowNumber, 0), Integer)
                Me.mblnEdit = CType(Me.grdRemarks.Item(Me.grdRemarks.CurrentCell.RowNumber, 4), Boolean)


                Me.txtDescription.Text = CType(Me.grdRemarks.Item(Me.grdRemarks.CurrentCell.RowNumber, 2), String)
                Me.txtStructure.Text = CType(Me.grdRemarks.Item(Me.grdRemarks.CurrentCell.RowNumber, 1), String)

                If CType(Me.grdRemarks.Item(Me.grdRemarks.CurrentCell.RowNumber, 3), String) = "Numerico" Then
                    Me.rdbNumber.Checked = True
                End If
                If CType(Me.grdRemarks.Item(Me.grdRemarks.CurrentCell.RowNumber, 3), String) = "Texto" Then
                    Me.rdbText.Checked = True
                End If
                If CType(Me.grdRemarks.Item(Me.grdRemarks.CurrentCell.RowNumber, 3), String) = "Verdadero/Falso" Then
                    Me.rdbBool.Checked = True
                End If

                If CType(Me.grdRemarks.Item(Me.grdRemarks.CurrentCell.RowNumber, 5), Boolean) = True Then
                    Me.chkActivo.CheckState=CheckState.Checked
                Else
                      Me.chkActivo.CheckState=CheckState.Unchecked
                End If

                If Me.mblnEdit Then
                    Me.txtStructure.Enabled = False
                    Me.txtDescription.Enabled = True
                    Me.rdbBool.Enabled = True
                    Me.rdbNumber.Enabled = True
                    Me.rdbText.Enabled = True
                    Me.chkActivo.Enabled=True
                Else
                    Me.txtStructure.Enabled = False
                    Me.txtDescription.Enabled = False
                    Me.rdbBool.Enabled = False
                    Me.rdbNumber.Enabled = False
                    Me.rdbText.Enabled = False
                    Me.chkActivo.Enabled=false

                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End Try
        End Sub
        Private Sub NewItem()
            Me.tabDetail.Enabled = True
            Me.tabProducts.SelectedTab = Me.tabDetail

            Me.txtDescription.Enabled = True
            Me.txtStructure.Enabled = True
            Me.rdbBool.Enabled = True
            Me.rdbNumber.Enabled = True
            Me.rdbText.Enabled = True
            Me.rdbNumber.Checked = True
            Me.txtDescription.Text = ""
            Me.txtStructure.Text = ""
            Me.rdbBool.Checked = False
            Me.rdbNumber.Checked = True
            Me.rdbBool.Checked = False

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Me.mblnEdit = False
        End Sub
    End Class
End Namespace
