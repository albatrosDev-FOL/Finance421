
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports FError.clFEError



Namespace Administration
    Public Class ErrorEB21
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private components As System.ComponentModel.IContainer

#Region "Variables"
        Private dsFEError As DataSet
        Private mintID As Integer
        Private mintRowCount As Integer
        Private mblnEdit As Boolean
#End Region

#Region "Propiedades"

#End Region

#Region "Methods"

        Private Sub ErrorEB21_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbSaveToolBarState(Me.Name)

            Me.Tittle = "Manejo Rechazos FE Versión 2.1"
            Me.InitializeComponent()
            dsFEError = New DataSet
            ListGrilla()
            NoEdition()

        End Sub

        Private Sub ListGrilla()

            Dim objCE As New FError.clFEError

            Try
                objCE.UdlFileName = gstrBackOfficeUDLName
                dsFEError = objCE.ListFEError
                mintRowCount = dsFEError.Tables(0).Rows.Count     '- 1

                Me.grdList.DataSource = dsFEError.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsFEError.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "Codigo"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Detalle"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "Texto"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "Afecta"

                If mintRowCount > 0 Then

                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    LoadDetail(CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer))
                Else
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)

                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCE = Nothing
            End Try

        End Sub

        Function EditItem()

            If grdList.VisibleRowCount > 0 And dsFEError.Tables(0).Rows.Count > 0 Then
                LoadDetail(CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer))
                Me.mintID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)

                If mblnEdit Then
                    Edition()
                Else
                    NoEdition()
                End If

            End If

        End Function

        Private Sub Edition()

            txtCodigo.Enabled = True
            txtDetalle.Enabled = True
            txtTexto.Enabled = True
            chkAfectaFirma.Enabled = True
            chkContingenciaDIAN.Enabled = True
            chkContingenciaPropia.Enabled = True
            chkSinRespuestaDIAN.Enabled = True

        End Sub

        Private Sub NoEdition()

            txtCodigo.Enabled = False
            txtDetalle.Enabled = False
            txtTexto.Enabled = False
            chkAfectaFirma.Enabled = False
            chkContingenciaDIAN.Enabled = False
            chkContingenciaPropia.Enabled = False
            chkSinRespuestaDIAN.Enabled = False

        End Sub

        Private Sub LoadDetail(intIDb As Integer)

            Dim workRow() As DataRow, row As DataRow
            workRow = dsFEError.Tables(0).Select("ID='" & intIDb & "'")

            If workRow.Count > 0 Then

                mintID = workRow(0).Item("ID")
                txtCodigo.Text = workRow(0).Item("Codigo")
                txtDetalle.Text = workRow(0).Item("Detalle")
                txtTexto.Text = workRow(0).Item("Texto")
                chkAfectaFirma.Checked = workRow(0).Item("Afecta")
                chkContingenciaDIAN.Checked = workRow(0).Item("ContingenciaDIAN")
                chkContingenciaPropia.Checked = workRow(0).Item("ContingenciaPropia")
                chkSinRespuestaDIAN.Checked = workRow(0).Item("SinRespuestaDIAN")

            End If

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                    LoadDetail(CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer))
                Case 1 'Anterior
                    Try
                        Call gPrevItem(Me.grdList)
                        LoadDetail(CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer))
                    Catch ex As Exception
                    End Try
                Case 2 'Siguiente
                    Try
                        Call gNextItem(Me.grdList, mintRowCount)
                        LoadDetail(CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer))
                    Catch ex As Exception

                    End Try
                Case 3 'Ultimo
                    Try
                        Call gLastItem(Me.grdList, mintRowCount - 1)
                        LoadDetail(CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer))
                    Catch ex As Exception

                    End Try

                Case 4 ' Buscar

                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    mblnEdit = True
                    Call EditItem()
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer

                    regLimpio()
                    NoEdition()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    cmdAgregar.Enabled = True

                    If grdList.VisibleRowCount > 0 And dsFEError.Tables(0).Rows.Count > 0 Then
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                        LoadDetail(CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer))
                    End If

                    Call gTlbSaveToolBarState(Me.Name)

                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub


        Private Sub SaveItem()

            If txtCodigo.Text = "" Then

                MessageBox.Show("Debe digitar el código", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtCodigo.Focus()
                Exit Sub

            End If

            If txtDetalle.Text = "" Then

                MessageBox.Show("Debe digitar el detalle", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtDetalle.Focus()
                Exit Sub

            End If

            If txtTexto.Text = "" Then

                MessageBox.Show("Debe digitar el texto", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtTexto.Focus()
                Exit Sub

            End If

            Dim Checked As Integer 
            Checked=0

            If chkAfectaFirma.Checked = True
                Checked=Checked+1
            End If
            If chkContingenciaDIAN.Checked = True
                Checked=Checked+1
            End If
            If chkContingenciaPropia.Checked = True
                Checked=Checked+1
            End If
            If chkSinRespuestaDIAN.Checked = True
                Checked=Checked+1
            End If

            If Checked > 1 Then
                MessageBox.Show("No se puede seleccionar mas de una opcion", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If



            Dim objCE As New FError.clFEError

            Try
                objCE.UdlFileName = gstrBackOfficeUDLName
                objCE.Codigo = txtCodigo.Text
                objCE.Detalle = txtDetalle.Text
                objCE.Texto = txtTexto.Text
                objCE.Afecta = chkAfectaFirma.Checked
                objCE.ContingenciaDIAN = chkContingenciaDIAN.Checked
                objCE.ContingenciaPropia = chkContingenciaPropia.Checked
                objCE.SinRespuestaDIAN = chkSinRespuestaDIAN.Checked
                objCE.Usuario = gstrUsuario
                objCE.ID = mintID
                objCE.Save()

                ' guardar row
                If mintID = 0 Then

                    Dim drNewRow As DataRow = dsFEError.Tables(0).NewRow
                    drNewRow("ID") = objCE.ID
                    drNewRow("Codigo") = txtCodigo.Text
                    drNewRow("Detalle") = txtDetalle.Text
                    drNewRow("Afecta") = chkAfectaFirma.Checked
                    drNewRow("ContingenciaDIAN") = chkContingenciaDIAN.Checked
                    drNewRow("ContingenciaPropia") = chkContingenciaPropia.Checked
                    drNewRow("SinRespuestaDIAN") = chkSinRespuestaDIAN.Checked
                    drNewRow("Texto") = txtTexto.Text
                    dsFEError.Tables(0).Rows.Add(drNewRow)
                    mintID = objCE.ID

                Else

                    Dim workRow() As DataRow
                    workRow = dsFEError.Tables(0).Select("ID='" & mintID & "'")
                    Dim drChangeRow As DataRow = workRow(0)
                    drChangeRow.BeginEdit()
                    drChangeRow("Codigo") = txtCodigo.Text
                    drChangeRow("Detalle") = txtDetalle.Text
                    drChangeRow("Afecta") = chkAfectaFirma.Checked
                    drChangeRow("ContingenciaDIAN") = chkContingenciaDIAN.Checked
                    drChangeRow("ContingenciaPropia") = chkContingenciaPropia.Checked
                    drChangeRow("SinRespuestaDIAN") = chkSinRespuestaDIAN.Checked
                    drChangeRow("Texto") = txtTexto.Text
                    drChangeRow.EndEdit()

                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCE = Nothing
            End Try


            regLimpio()
            NoEdition()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            cmdAgregar.Enabled = True

            If grdList.VisibleRowCount > 0 And dsFEError.Tables(0).Rows.Count > 0 Then
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                LoadDetail(CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer))
            Else
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            End If

        End Sub

        Private Sub DeleteItem()

            Dim objCE As New FError.clFEError

            Try

                objCE.UdlFileName = gstrBackOfficeUDLName
                objCE.ID = mintID
                objCE.Usuario = gstrUsuario
                objCE.Delete()

                If Me.grdList.VisibleRowCount > 0 Then

                    Dim row As DataRow
                    row = dsFEError.Tables(0).Select("ID='" & mintID & "'")(0)
                    dsFEError.Tables(0).Rows.Remove(row)

                End If

                regLimpio()
                NoEdition()

                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                cmdAgregar.Enabled = True

                If grdList.VisibleRowCount > 0 And dsFEError.Tables(0).Rows.Count > 0 Then
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    LoadDetail(CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer))
                Else
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                End If

                'Dim oo As Object
                'Dim ii As System.EventArgs
                'grdList_CurrentCellChanged(oo, ii)


            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCE = Nothing
            End Try

        End Sub

        Private Sub grdList_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdList.CurrentCellChanged

            EditItem()

        End Sub

        Private Sub regLimpio()

            mintID = 0
            txtCodigo.Text = ""
            txtDetalle.Text = ""
            txtTexto.Text = ""
            chkAfectaFirma.Checked = False
            chkContingenciaDIAN.Checked = False
            chkContingenciaPropia.Checked = False
            chkSinRespuestaDIAN.Checked = False

        End Sub

        Private Sub chkContingenciaDIAN_CheckedChanged(sender As Object, e As EventArgs) Handles chkContingenciaDIAN.CheckedChanged

            If chkContingenciaDIAN.Checked Then
                chkSinRespuestaDIAN.Checked = False
                chkContingenciaPropia.Checked = False
                chkAfectaFirma.Checked = False
            End If

        End Sub

        Private Sub chkContingenciaPropia_CheckedChanged(sender As Object, e As EventArgs) Handles chkContingenciaPropia.CheckedChanged

            If chkContingenciaPropia.Checked Then
                chkSinRespuestaDIAN.Checked = False
                chkContingenciaDIAN.Checked = False
                      chkAfectaFirma.Checked = False
            End If

        End Sub

        Private Sub chkSinRespuestaDIAN_CheckedChanged(sender As Object, e As EventArgs) Handles chkSinRespuestaDIAN.CheckedChanged

            If chkSinRespuestaDIAN.Checked Then
                chkContingenciaPropia.Checked = False
                chkContingenciaDIAN.Checked = False
                      chkAfectaFirma.Checked = False
            End If

        End Sub

        Private Sub NewItem()

            regLimpio()
            Edition()
            txtCodigo.Focus()

            Call gTlbDeActivateNavigation()
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbSaveToolBarState(Me.Name)
            cmdAgregar.Enabled = False

        End Sub

        Private Sub cmdAgregar_Click(sender As Object, e As EventArgs) Handles cmdAgregar.Click

            NewItem()

        End Sub

#End Region





        Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ErrorEB21))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.grdList = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridBoolColumn()
        Me.cmdAgregar = New System.Windows.Forms.Button()
        Me.chkSinRespuestaDIAN = New System.Windows.Forms.CheckBox()
        Me.chkContingenciaPropia = New System.Windows.Forms.CheckBox()
        Me.chkContingenciaDIAN = New System.Windows.Forms.CheckBox()
        Me.chkAfectaFirma = New System.Windows.Forms.CheckBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtTexto = New System.Windows.Forms.TextBox()
        Me.txtDetalle = New System.Windows.Forms.TextBox()
        Me.txtCodigo = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).BeginInit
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
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.grdList)
        Me.GroupBox1.Controls.Add(Me.cmdAgregar)
        Me.GroupBox1.Controls.Add(Me.chkSinRespuestaDIAN)
        Me.GroupBox1.Controls.Add(Me.chkContingenciaPropia)
        Me.GroupBox1.Controls.Add(Me.chkContingenciaDIAN)
        Me.GroupBox1.Controls.Add(Me.chkAfectaFirma)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtTexto)
        Me.GroupBox1.Controls.Add(Me.txtDetalle)
        Me.GroupBox1.Controls.Add(Me.txtCodigo)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(0, 59)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(5)
        Me.GroupBox1.Size = New System.Drawing.Size(1891, 937)
        Me.GroupBox1.TabIndex = 10
        Me.GroupBox1.TabStop = false
        '
        'grdList
        '
        Me.grdList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdList.DataMember = ""
        Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdList.Location = New System.Drawing.Point(23, 203)
        Me.grdList.Margin = New System.Windows.Forms.Padding(6)
        Me.grdList.Name = "grdList"
        Me.grdList.ReadOnly = true
        Me.grdList.Size = New System.Drawing.Size(1842, 717)
        Me.grdList.TabIndex = 15
        Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdList
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
        Me.DataGridTableStyle1.HeaderFont = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "ID"
        Me.DataGridTextBoxColumn1.Width = 0
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "CODIGO"
        Me.DataGridTextBoxColumn2.Width = 75
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "DETALLE"
        Me.DataGridTextBoxColumn3.Width = 250
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "TEXTO A MOSTRAR"
        Me.DataGridTextBoxColumn4.Width = 300
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.HeaderText = "AFECTA FIRMA"
        Me.DataGridTextBoxColumn5.Width = 150
        '
        'cmdAgregar
        '
        Me.cmdAgregar.Location = New System.Drawing.Point(1373, 150)
        Me.cmdAgregar.Margin = New System.Windows.Forms.Padding(5)
        Me.cmdAgregar.Name = "cmdAgregar"
        Me.cmdAgregar.Size = New System.Drawing.Size(122, 40)
        Me.cmdAgregar.TabIndex = 10
        Me.cmdAgregar.Text = "Agregar"
        Me.cmdAgregar.UseVisualStyleBackColor = true
        Me.cmdAgregar.Visible = false
        '
        'chkSinRespuestaDIAN
        '
        Me.chkSinRespuestaDIAN.AutoSize = true
        Me.chkSinRespuestaDIAN.Location = New System.Drawing.Point(1100, 148)
        Me.chkSinRespuestaDIAN.Margin = New System.Windows.Forms.Padding(5)
        Me.chkSinRespuestaDIAN.Name = "chkSinRespuestaDIAN"
        Me.chkSinRespuestaDIAN.Size = New System.Drawing.Size(245, 30)
        Me.chkSinRespuestaDIAN.TabIndex = 9
        Me.chkSinRespuestaDIAN.Text = "Sin Respuesta DIAN"
        Me.chkSinRespuestaDIAN.UseVisualStyleBackColor = true
        '
        'chkContingenciaPropia
        '
        Me.chkContingenciaPropia.AutoSize = true
        Me.chkContingenciaPropia.Location = New System.Drawing.Point(1100, 107)
        Me.chkContingenciaPropia.Margin = New System.Windows.Forms.Padding(5)
        Me.chkContingenciaPropia.Name = "chkContingenciaPropia"
        Me.chkContingenciaPropia.Size = New System.Drawing.Size(319, 30)
        Me.chkContingenciaPropia.TabIndex = 8
        Me.chkContingenciaPropia.Text = "Habilita Contingencia Propia"
        Me.chkContingenciaPropia.UseVisualStyleBackColor = true
        '
        'chkContingenciaDIAN
        '
        Me.chkContingenciaDIAN.AutoSize = true
        Me.chkContingenciaDIAN.Location = New System.Drawing.Point(1100, 66)
        Me.chkContingenciaDIAN.Margin = New System.Windows.Forms.Padding(5)
        Me.chkContingenciaDIAN.Name = "chkContingenciaDIAN"
        Me.chkContingenciaDIAN.Size = New System.Drawing.Size(309, 30)
        Me.chkContingenciaDIAN.TabIndex = 7
        Me.chkContingenciaDIAN.Text = "Habilita Contingencia DIAN"
        Me.chkContingenciaDIAN.UseVisualStyleBackColor = true
        '
        'chkAfectaFirma
        '
        Me.chkAfectaFirma.AutoSize = true
        Me.chkAfectaFirma.Location = New System.Drawing.Point(1100, 24)
        Me.chkAfectaFirma.Margin = New System.Windows.Forms.Padding(5)
        Me.chkAfectaFirma.Name = "chkAfectaFirma"
        Me.chkAfectaFirma.Size = New System.Drawing.Size(168, 30)
        Me.chkAfectaFirma.TabIndex = 6
        Me.chkAfectaFirma.Text = "Afecta Firma"
        Me.chkAfectaFirma.UseVisualStyleBackColor = true
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(31, 135)
        Me.Label3.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(163, 26)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Texto a mostrar"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(31, 83)
        Me.Label2.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(80, 26)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Detalle"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(31, 29)
        Me.Label1.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(81, 26)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Código"
        '
        'txtTexto
        '
        Me.txtTexto.Location = New System.Drawing.Point(211, 128)
        Me.txtTexto.Margin = New System.Windows.Forms.Padding(5)
        Me.txtTexto.Name = "txtTexto"
        Me.txtTexto.Size = New System.Drawing.Size(851, 32)
        Me.txtTexto.TabIndex = 2
        '
        'txtDetalle
        '
        Me.txtDetalle.Location = New System.Drawing.Point(210, 73)
        Me.txtDetalle.Margin = New System.Windows.Forms.Padding(5)
        Me.txtDetalle.Name = "txtDetalle"
        Me.txtDetalle.Size = New System.Drawing.Size(833, 32)
        Me.txtDetalle.TabIndex = 1
        '
        'txtCodigo
        '
        Me.txtCodigo.Location = New System.Drawing.Point(210, 24)
        Me.txtCodigo.Margin = New System.Windows.Forms.Padding(5)
        Me.txtCodigo.Name = "txtCodigo"
        Me.txtCodigo.Size = New System.Drawing.Size(160, 32)
        Me.txtCodigo.TabIndex = 0
        '
        'ErrorEB21
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.GroupBox1)
        Me.Margin = New System.Windows.Forms.Padding(5)
        Me.Name = "ErrorEB21"
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

        Friend WithEvents GroupBox1 As GroupBox
        Friend WithEvents Label3 As Label
        Friend WithEvents Label2 As Label
        Friend WithEvents Label1 As Label
        Friend WithEvents txtTexto As TextBox
        Friend WithEvents txtDetalle As TextBox
        Friend WithEvents txtCodigo As TextBox
        Friend WithEvents cmdAgregar As Button
        Friend WithEvents chkSinRespuestaDIAN As CheckBox
        Friend WithEvents chkContingenciaPropia As CheckBox
        Friend WithEvents chkContingenciaDIAN As CheckBox
        Friend WithEvents chkAfectaFirma As CheckBox
        Friend WithEvents grdList As DataGrid
        Friend WithEvents DataGridTableStyle1 As DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As DataGridBoolColumn

        Private Sub chkAfectaFirma_CheckedChanged(sender As Object, e As EventArgs) Handles chkAfectaFirma.CheckedChanged
                chkContingenciaPropia.Checked = False
                chkContingenciaDIAN.Checked = False
                chkSinRespuestaDIAN.Checked = False
        End Sub
    End Class

End Namespace


