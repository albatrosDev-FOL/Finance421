Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports FError.clFEError

Namespace Administration


    Public Class ReenvioEB21
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private components As System.ComponentModel.IContainer

#Region "Variables"
        Private dsFEError As New DataSet
        Private mintID As Integer
        Private mintRowCount As Integer
        Private mblnEdit As Boolean
#End Region


        Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ReenvioEB21))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.grdList = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridBoolColumn1 = New System.Windows.Forms.DataGridBoolColumn()
        Me.cmdTodos = New System.Windows.Forms.Button()
        Me.cmdReenviar = New System.Windows.Forms.Button()
        Me.cmdFiltrar = New System.Windows.Forms.Button()
        Me.txtDocumento = New System.Windows.Forms.TextBox()
        Me.cboDocumento = New System.Windows.Forms.ComboBox()
        Me.cboCategoria = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dtHasta = New System.Windows.Forms.DateTimePicker()
        Me.dtDesde = New System.Windows.Forms.DateTimePicker()
        Me.chkNDocumento = New System.Windows.Forms.CheckBox()
        Me.chkDocumento = New System.Windows.Forms.CheckBox()
        Me.chkCategoria = New System.Windows.Forms.CheckBox()
        Me.chkRangos = New System.Windows.Forms.CheckBox()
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
        Me.GroupBox1.Controls.Add(Me.cmdTodos)
        Me.GroupBox1.Controls.Add(Me.cmdReenviar)
        Me.GroupBox1.Controls.Add(Me.cmdFiltrar)
        Me.GroupBox1.Controls.Add(Me.txtDocumento)
        Me.GroupBox1.Controls.Add(Me.cboDocumento)
        Me.GroupBox1.Controls.Add(Me.cboCategoria)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.dtHasta)
        Me.GroupBox1.Controls.Add(Me.dtDesde)
        Me.GroupBox1.Controls.Add(Me.chkNDocumento)
        Me.GroupBox1.Controls.Add(Me.chkDocumento)
        Me.GroupBox1.Controls.Add(Me.chkCategoria)
        Me.GroupBox1.Controls.Add(Me.chkRangos)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(0, 56)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(1558, 802)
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
        Me.grdList.Location = New System.Drawing.Point(20, 218)
        Me.grdList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdList.Name = "grdList"
        Me.grdList.Size = New System.Drawing.Size(1510, 562)
        Me.grdList.TabIndex = 14
        Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdList
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridBoolColumn1})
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
        Me.DataGridTextBoxColumn2.HeaderText = "Tipo Documento"
        Me.DataGridTextBoxColumn2.ReadOnly = true
        Me.DataGridTextBoxColumn2.Width = 120
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Documento"
        Me.DataGridTextBoxColumn3.ReadOnly = true
        Me.DataGridTextBoxColumn3.Width = 200
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Fecha"
        Me.DataGridTextBoxColumn4.ReadOnly = true
        Me.DataGridTextBoxColumn4.Width = 80
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Descripción"
        Me.DataGridTextBoxColumn5.ReadOnly = true
        Me.DataGridTextBoxColumn5.Width = 280
        '
        'DataGridBoolColumn1
        '
        Me.DataGridBoolColumn1.HeaderText = "Seleccionar"
        Me.DataGridBoolColumn1.Width = 150
        '
        'cmdTodos
        '
        Me.cmdTodos.Location = New System.Drawing.Point(1291, 166)
        Me.cmdTodos.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.cmdTodos.Name = "cmdTodos"
        Me.cmdTodos.Size = New System.Drawing.Size(238, 44)
        Me.cmdTodos.TabIndex = 13
        Me.cmdTodos.Text = "Seleccionar Todos"
        Me.cmdTodos.UseVisualStyleBackColor = true
        '
        'cmdReenviar
        '
        Me.cmdReenviar.Location = New System.Drawing.Point(1040, 68)
        Me.cmdReenviar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.cmdReenviar.Name = "cmdReenviar"
        Me.cmdReenviar.Size = New System.Drawing.Size(163, 40)
        Me.cmdReenviar.TabIndex = 12
        Me.cmdReenviar.Text = "Reenviar"
        Me.cmdReenviar.UseVisualStyleBackColor = true
        '
        'cmdFiltrar
        '
        Me.cmdFiltrar.Location = New System.Drawing.Point(1040, 22)
        Me.cmdFiltrar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.cmdFiltrar.Name = "cmdFiltrar"
        Me.cmdFiltrar.Size = New System.Drawing.Size(163, 40)
        Me.cmdFiltrar.TabIndex = 11
        Me.cmdFiltrar.Text = "Filtrar"
        Me.cmdFiltrar.UseVisualStyleBackColor = true
        '
        'txtDocumento
        '
        Me.txtDocumento.Enabled = false
        Me.txtDocumento.Location = New System.Drawing.Point(368, 164)
        Me.txtDocumento.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtDocumento.Name = "txtDocumento"
        Me.txtDocumento.Size = New System.Drawing.Size(409, 32)
        Me.txtDocumento.TabIndex = 10
        '
        'cboDocumento
        '
        Me.cboDocumento.Enabled = false
        Me.cboDocumento.FormattingEnabled = true
        Me.cboDocumento.Location = New System.Drawing.Point(368, 114)
        Me.cboDocumento.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.cboDocumento.Name = "cboDocumento"
        Me.cboDocumento.Size = New System.Drawing.Size(624, 34)
        Me.cboDocumento.TabIndex = 9
        '
        'cboCategoria
        '
        Me.cboCategoria.Enabled = false
        Me.cboCategoria.FormattingEnabled = true
        Me.cboCategoria.Location = New System.Drawing.Point(368, 68)
        Me.cboCategoria.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.cboCategoria.Name = "cboCategoria"
        Me.cboCategoria.Size = New System.Drawing.Size(624, 34)
        Me.cboCategoria.TabIndex = 8
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(711, 28)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(69, 26)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Hasta"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(364, 28)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(75, 26)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Desde"
        '
        'dtHasta
        '
        Me.dtHasta.CustomFormat = "dd/MM/yyyy"
        Me.dtHasta.Enabled = false
        Me.dtHasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtHasta.Location = New System.Drawing.Point(793, 22)
        Me.dtHasta.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dtHasta.Name = "dtHasta"
        Me.dtHasta.Size = New System.Drawing.Size(199, 32)
        Me.dtHasta.TabIndex = 5
        '
        'dtDesde
        '
        Me.dtDesde.CustomFormat = "dd/MM/yyyy"
        Me.dtDesde.Enabled = false
        Me.dtDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtDesde.Location = New System.Drawing.Point(453, 22)
        Me.dtDesde.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dtDesde.Name = "dtDesde"
        Me.dtDesde.Size = New System.Drawing.Size(193, 32)
        Me.dtDesde.TabIndex = 4
        '
        'chkNDocumento
        '
        Me.chkNDocumento.AutoSize = true
        Me.chkNDocumento.Location = New System.Drawing.Point(20, 166)
        Me.chkNDocumento.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkNDocumento.Name = "chkNDocumento"
        Me.chkNDocumento.Size = New System.Drawing.Size(190, 30)
        Me.chkNDocumento.TabIndex = 3
        Me.chkNDocumento.Text = "No.Documento"
        Me.chkNDocumento.UseVisualStyleBackColor = true
        '
        'chkDocumento
        '
        Me.chkDocumento.AutoSize = true
        Me.chkDocumento.Location = New System.Drawing.Point(20, 120)
        Me.chkDocumento.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkDocumento.Name = "chkDocumento"
        Me.chkDocumento.Size = New System.Drawing.Size(156, 30)
        Me.chkDocumento.TabIndex = 2
        Me.chkDocumento.Text = "Documento"
        Me.chkDocumento.UseVisualStyleBackColor = true
        '
        'chkCategoria
        '
        Me.chkCategoria.AutoSize = true
        Me.chkCategoria.Location = New System.Drawing.Point(20, 74)
        Me.chkCategoria.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkCategoria.Name = "chkCategoria"
        Me.chkCategoria.Size = New System.Drawing.Size(138, 30)
        Me.chkCategoria.TabIndex = 1
        Me.chkCategoria.Text = "Categoria"
        Me.chkCategoria.UseVisualStyleBackColor = true
        '
        'chkRangos
        '
        Me.chkRangos.AutoSize = true
        Me.chkRangos.Location = New System.Drawing.Point(20, 30)
        Me.chkRangos.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkRangos.Name = "chkRangos"
        Me.chkRangos.Size = New System.Drawing.Size(215, 30)
        Me.chkRangos.TabIndex = 0
        Me.chkRangos.Text = "Rango de Fechas"
        Me.chkRangos.UseVisualStyleBackColor = true
        '
        'ReenvioEB21
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.GroupBox1)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "ReenvioEB21"
        Me.Size = New System.Drawing.Size(1558, 858)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub


#Region "Methods"

        Private Sub ReenvioEB21_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

            Me.Tittle = "Reenvío Documentos Facturación Electrónica Fase II"
            Me.InitializeComponent()
            dsFEError = New DataSet

            CargaCombo()

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub cmdFiltrar_Click(sender As Object, e As EventArgs) Handles cmdFiltrar.Click

            Dim objCE As New FError.clFEError
            Dim dsCombo As New DataSet

            Try

                objCE.UdlFileName = gstrBackOfficeUDLName
                dsFEError = objCE.ListDocRee(chkRangos.Checked, dtDesde.Value, dtHasta.Value, chkCategoria.Checked,
                                             cboCategoria.SelectedValue, chkDocumento.Checked, cboDocumento.SelectedValue,
                                             chkNDocumento.Checked, txtDocumento.Text)

                grdList.DataSource = dsFEError.Tables(0)
                grdList.TableStyles(0).MappingName = dsFEError.Tables(0).TableName
                grdList.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                grdList.TableStyles(0).GridColumnStyles(1).MappingName = "TipoDocumento"
                grdList.TableStyles(0).GridColumnStyles(2).MappingName = "DocumentNumber"
                grdList.TableStyles(0).GridColumnStyles(3).MappingName = "DocDate"
                grdList.TableStyles(0).GridColumnStyles(4).MappingName = "Detalle"
                grdList.TableStyles(0).GridColumnStyles(5).MappingName = "Send1"


            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCE = Nothing
            End Try

        End Sub

        Private Sub cmdReenviar_Click(sender As Object, e As EventArgs) Handles cmdReenviar.Click

            Dim objSendE As New SendDocs
            objSendE.UdlFileName="BackOffice.udl"
            objSendE.SendDocuments(dsFEError)
            objSendE=Nothing


            Dim objCE As New FError.clFEError
            Dim dsCombo As New DataSet

            Try

                objCE.UdlFileName = gstrBackOfficeUDLName
                dsFEError = objCE.ListDocRee(chkRangos.Checked, dtDesde.Value, dtHasta.Value, chkCategoria.Checked,
                                             cboCategoria.SelectedValue, chkDocumento.Checked, cboDocumento.SelectedValue,
                                             chkNDocumento.Checked, txtDocumento.Text)

                grdList.DataSource = dsFEError.Tables(0)
                grdList.TableStyles(0).MappingName = dsFEError.Tables(0).TableName
                grdList.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                grdList.TableStyles(0).GridColumnStyles(1).MappingName = "TipoDocumento"
                grdList.TableStyles(0).GridColumnStyles(2).MappingName = "DocumentNumber"
                grdList.TableStyles(0).GridColumnStyles(3).MappingName = "DocDate"
                grdList.TableStyles(0).GridColumnStyles(4).MappingName = "Detalle"
                grdList.TableStyles(0).GridColumnStyles(5).MappingName = "Send1"


            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCE = Nothing
            End Try

        End Sub

        Private Sub cmdTodos_Click(sender As Object, e As EventArgs) Handles cmdTodos.Click

            Dim row As DataRow
            For Each row In dsFEError.Tables(0).Rows
                row.Item("Send1") = True
            Next
            row = Nothing

        End Sub

        Private Sub CargaCombo()

            Dim objCE As New FError.clFEError
            Dim dsCombo As New DataSet

            Try
                objCE.UdlFileName = gstrBackOfficeUDLName
                dsCombo = objCE.ListDoc
                Me.cboCategoria.DataSource = dsCombo.Tables(1)
                Me.cboCategoria.DisplayMember = "Detalle"
                Me.cboCategoria.ValueMember = "ID"
                Me.cboDocumento.DataSource = dsCombo.Tables(0)
                Me.cboDocumento.DisplayMember = "Nombre"
                Me.cboDocumento.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCE = Nothing
            End Try
        End Sub

        Private Sub chkRangos_CheckedChanged(sender As Object, e As EventArgs) Handles chkRangos.CheckedChanged

            If chkRangos.Checked Then
                dtDesde.Enabled = True
                dtHasta.Enabled = True
            Else
                dtDesde.Enabled = False
                dtHasta.Enabled = False
            End If

        End Sub

        Private Sub chkCategoria_CheckedChanged(sender As Object, e As EventArgs) Handles chkCategoria.CheckedChanged

            If chkCategoria.Checked Then
                cboCategoria.Enabled = True
            Else
                cboCategoria.Enabled = False
            End If

        End Sub

        Private Sub chkDocumento_CheckedChanged(sender As Object, e As EventArgs) Handles chkDocumento.CheckedChanged

            If chkDocumento.Checked Then
                cboDocumento.Enabled = True
            Else
                cboDocumento.Enabled = False
            End If

        End Sub

        Private Sub chkNDocumento_CheckedChanged(sender As Object, e As EventArgs) Handles chkNDocumento.CheckedChanged

            If chkNDocumento.Checked Then
                txtDocumento.Enabled = True
            Else
                txtDocumento.Enabled = False
            End If

        End Sub

#End Region

        Friend WithEvents GroupBox1 As Windows.Forms.GroupBox
        Friend WithEvents txtDocumento As Windows.Forms.TextBox
        Friend WithEvents cboDocumento As Windows.Forms.ComboBox
        Friend WithEvents cboCategoria As Windows.Forms.ComboBox
        Friend WithEvents Label2 As Windows.Forms.Label
        Friend WithEvents Label1 As Windows.Forms.Label
        Friend WithEvents dtHasta As Windows.Forms.DateTimePicker
        Friend WithEvents dtDesde As Windows.Forms.DateTimePicker
        Friend WithEvents chkNDocumento As Windows.Forms.CheckBox
        Friend WithEvents chkDocumento As Windows.Forms.CheckBox
        Friend WithEvents chkCategoria As Windows.Forms.CheckBox
        Friend WithEvents chkRangos As Windows.Forms.CheckBox
        Friend WithEvents cmdReenviar As Windows.Forms.Button
        Friend WithEvents cmdFiltrar As Windows.Forms.Button
        Friend WithEvents cmdTodos As Windows.Forms.Button
        Friend WithEvents grdList As Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As DataGridTextBoxColumn
        Friend WithEvents DataGridBoolColumn1 As DataGridBoolColumn





    End Class


End Namespace
