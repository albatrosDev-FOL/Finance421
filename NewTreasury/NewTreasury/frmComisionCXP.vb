Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace NewTreasury
    Public Class frmComisionCXP
        Inherits IntegraMenuUserC.IntegraForm

        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private decComiIni As Decimal
        Public dsComision As DataSet
        Public intId As Integer
        Public decAplicado As Decimal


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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtAplicado As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtComision As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents grdImpuesto As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdModificar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdEliminar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboSigno As System.Windows.Forms.ComboBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents txtValor As System.Windows.Forms.TextBox
        Friend WithEvents cmdGuardar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSalir As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents txtTotal As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtAplicado = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtComision = New System.Windows.Forms.TextBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtTotal = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.grdImpuesto = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cmdModificar = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdEliminar = New IntegraMenuUserC.uscIntegraBoton()
            Me.cboSigno = New System.Windows.Forms.ComboBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtValor = New System.Windows.Forms.TextBox()
            Me.cmdGuardar = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdSalir = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            CType(Me.grdImpuesto, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(8, 18)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(68, 27)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Aplicado"
            '
            'txtAplicado
            '
            Me.txtAplicado.Enabled = False
            Me.txtAplicado.Location = New System.Drawing.Point(83, 15)
            Me.txtAplicado.Name = "txtAplicado"
            Me.txtAplicado.Size = New System.Drawing.Size(134, 22)
            Me.txtAplicado.TabIndex = 1
            Me.txtAplicado.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(252, 18)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(65, 27)
            Me.Label2.TabIndex = 2
            Me.Label2.Text = "Comisión"
            '
            'txtComision
            '
            Me.txtComision.Location = New System.Drawing.Point(324, 15)
            Me.txtComision.Name = "txtComision"
            Me.txtComision.Size = New System.Drawing.Size(162, 22)
            Me.txtComision.TabIndex = 1
            Me.txtComision.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtTotal)
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Controls.Add(Me.grdImpuesto)
            Me.GroupBox1.Location = New System.Drawing.Point(5, 43)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(624, 251)
            Me.GroupBox1.TabIndex = 4
            Me.GroupBox1.TabStop = False
            '
            'txtTotal
            '
            Me.txtTotal.Enabled = False
            Me.txtTotal.Location = New System.Drawing.Point(497, 217)
            Me.txtTotal.Name = "txtTotal"
            Me.txtTotal.Size = New System.Drawing.Size(120, 22)
            Me.txtTotal.TabIndex = 4
            Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(384, 220)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(106, 19)
            Me.Label5.TabIndex = 3
            Me.Label5.Text = "Total Impuestos"
            '
            'grdImpuesto
            '
            Me.grdImpuesto.DataMember = ""
            Me.grdImpuesto.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdImpuesto.Location = New System.Drawing.Point(7, 18)
            Me.grdImpuesto.Name = "grdImpuesto"
            Me.grdImpuesto.ReadOnly = True
            Me.grdImpuesto.Size = New System.Drawing.Size(610, 185)
            Me.grdImpuesto.TabIndex = 2
            Me.grdImpuesto.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdImpuesto
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Impuesto"
            Me.DataGridTextBoxColumn1.Width = 150
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Signo"
            Me.DataGridTextBoxColumn2.Width = 50
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn3.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Valor"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "TaxId"
            Me.DataGridTextBoxColumn4.Width = 0
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Id"
            Me.DataGridTextBoxColumn5.Width = 0
            '
            'cmdModificar
            '
            Me.cmdModificar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdModificar.Location = New System.Drawing.Point(102, 301)
            Me.cmdModificar.Name = "cmdModificar"
            Me.cmdModificar.Size = New System.Drawing.Size(90, 27)
            Me.cmdModificar.TabIndex = 4
            Me.cmdModificar.Text = "Modificar"
            '
            'cmdEliminar
            '
            Me.cmdEliminar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdEliminar.Location = New System.Drawing.Point(5, 301)
            Me.cmdEliminar.Name = "cmdEliminar"
            Me.cmdEliminar.Size = New System.Drawing.Size(90, 27)
            Me.cmdEliminar.TabIndex = 6
            Me.cmdEliminar.Text = "Eliminar"
            '
            'cboSigno
            '
            Me.cboSigno.Items.AddRange(New Object() {"+", "-"})
            Me.cboSigno.Location = New System.Drawing.Point(311, 303)
            Me.cboSigno.Name = "cboSigno"
            Me.cboSigno.Size = New System.Drawing.Size(48, 24)
            Me.cboSigno.TabIndex = 5
            Me.cboSigno.Visible = False
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(256, 307)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(48, 26)
            Me.Label3.TabIndex = 8
            Me.Label3.Text = "Signo"
            Me.Label3.Visible = False
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(389, 307)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(38, 26)
            Me.Label4.TabIndex = 9
            Me.Label4.Text = "Valor"
            Me.Label4.Visible = False
            '
            'txtValor
            '
            Me.txtValor.Location = New System.Drawing.Point(434, 307)
            Me.txtValor.Name = "txtValor"
            Me.txtValor.Size = New System.Drawing.Size(120, 22)
            Me.txtValor.TabIndex = 6
            Me.txtValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.txtValor.Visible = False
            '
            'cmdGuardar
            '
            Me.cmdGuardar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdGuardar.Location = New System.Drawing.Point(562, 305)
            Me.cmdGuardar.Name = "cmdGuardar"
            Me.cmdGuardar.Size = New System.Drawing.Size(67, 26)
            Me.cmdGuardar.TabIndex = 3
            Me.cmdGuardar.Text = "Guardar"
            Me.cmdGuardar.Visible = False
            '
            'cmdSalir
            '
            Me.cmdSalir.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdSalir.Location = New System.Drawing.Point(5, 335)
            Me.cmdSalir.Name = "cmdSalir"
            Me.cmdSalir.Size = New System.Drawing.Size(90, 26)
            Me.cmdSalir.TabIndex = 7
            Me.cmdSalir.Text = "Salir"
            '
            'frmComisionCXP
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(672, 388)
            Me.Controls.Add(Me.cmdSalir)
            Me.Controls.Add(Me.cmdGuardar)
            Me.Controls.Add(Me.txtValor)
            Me.Controls.Add(Me.Label4)
            Me.Controls.Add(Me.Label3)
            Me.Controls.Add(Me.cboSigno)
            Me.Controls.Add(Me.cmdEliminar)
            Me.Controls.Add(Me.cmdModificar)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.txtComision)
            Me.Controls.Add(Me.Label2)
            Me.Controls.Add(Me.txtAplicado)
            Me.Controls.Add(Me.Label1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmComisionCXP"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Impuestos de Comision"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            CType(Me.grdImpuesto, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private Sub frmComisionCXP_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            dsComision = New DataSet
            Dim tblReaded As New DataTable("Impuesto")
            tblReaded.Columns.Add("impuesto", System.Type.GetType("System.String"))
            tblReaded.Columns.Add("signo", System.Type.GetType("System.String"))
            tblReaded.Columns.Add("valor", System.Type.GetType("System.Decimal"))
            tblReaded.Columns.Add("TaxId", System.Type.GetType("System.Int32"))
            tblReaded.Columns.Add("Id", System.Type.GetType("System.Int32"))
            tblReaded.Columns.Add("usuario", System.Type.GetType("System.String"))
            dsComision.Tables.Add(tblReaded)

            Dim tblReaded1 As New DataTable("Comision")
            tblReaded1.Columns.Add("valor", System.Type.GetType("System.Decimal"))
            tblReaded1.Columns.Add("Id", System.Type.GetType("System.Int32"))
            tblReaded1.Columns.Add("usuario", System.Type.GetType("System.String"))
            dsComision.Tables.Add(tblReaded1)

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetComisionCXP"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intId", DbType.Int32, Me.intId, ParameterDirection.Input)
            AddParameter("@decAplica", DbType.Decimal, Me.decAplicado, ParameterDirection.Input)
            objParameters.Item(2).Precision = 18
            objParameters.Item(2).Scale = 2
            AddParameter("@decComision", DbType.Decimal, 0, ParameterDirection.InputOutput)
            objParameters.Item(3).Precision = 18
            objParameters.Item(3).Scale = 2

            If objDatabase.ExecuteSP(objParameters) Then

                Dim drNewRow As DataRow = dsComision.Tables("Comision").NewRow
                decComiIni = objParameters.Item(3).Value
                drNewRow("valor") = objParameters.Item(3).Value
                drNewRow("Id") = Me.intId
                drNewRow("usuario") = gstrUsuario
                dsComision.Tables("Comision").Rows.Add(drNewRow)

                Dim row As DataRow
                For Each row In objDatabase.Dataset.Tables(0).Rows

                    If Not row.RowState = DataRowState.Deleted Then

                        Dim drNewRow1 As DataRow = dsComision.Tables("Impuesto").NewRow
                        drNewRow1("impuesto") = row.Item("impuesto")
                        drNewRow1("signo") = row.Item("signo")
                        drNewRow1("valor") = row.Item("valor")
                        drNewRow1("TaxId") = row.Item("TaxId")
                        drNewRow1("Id") = row.Item("Id")
                        drNewRow1("usuario") = gstrUsuario
                        dsComision.Tables("Impuesto").Rows.Add(drNewRow1)

                        ' grilla
                        Me.grdImpuesto.DataSource = dsComision.Tables("Impuesto")
                        Me.grdImpuesto.TableStyles(0).MappingName = dsComision.Tables("Impuesto").TableName
                        Me.grdImpuesto.TableStyles(0).GridColumnStyles(0).MappingName = "impuesto"
                        Me.grdImpuesto.TableStyles(0).GridColumnStyles(1).MappingName = "signo"
                        Me.grdImpuesto.TableStyles(0).GridColumnStyles(2).MappingName = "valor"
                        Me.grdImpuesto.TableStyles(0).GridColumnStyles(3).MappingName = "TaxId"
                        Me.grdImpuesto.TableStyles(0).GridColumnStyles(4).MappingName = "id"

                    End If
                Next

                Me.txtComision.Text = objParameters.Item(3).Value

                Suma()

                Me.txtAplicado.Text = decAplicado - Me.txtComision.Text + Me.txtTotal.Text
                Me.txtAplicado.Text = Format(CDec(txtAplicado.Text), "###,###,###.00")

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If

        End Sub

        Private Sub cmdGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdGuardar.Click

            Me.Label3.Visible = False
            Me.cboSigno.Visible = False
            Me.Label4.Visible = False
            Me.txtValor.Visible = False
            Me.cmdGuardar.Visible = False

            Dim workRow() As DataRow
            workRow = dsComision.Tables("Impuesto").Select("TaxId='" & _
               Me.grdImpuesto.Item(Me.grdImpuesto.CurrentCell.RowNumber, 3) & _
               "'")

            workRow(0).BeginEdit()
            workRow(0).Item("signo") = Me.cboSigno.Text
            workRow(0).Item("valor") = Me.txtValor.Text
            workRow(0).EndEdit()

            Suma()

            Me.txtAplicado.Text = decAplicado - Me.txtComision.Text + Me.txtTotal.Text
            Me.txtAplicado.Text = Format(CDec(txtAplicado.Text), "###,###,###.00")


        End Sub

        Private Sub cmdModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdModificar.Click

            If Me.grdImpuesto.VisibleRowCount > 0 Then

                Me.Label3.Visible = True
                Me.cboSigno.Visible = True
                Me.Label4.Visible = True
                Me.txtValor.Visible = True
                Me.cmdGuardar.Visible = True

                Dim workRow() As DataRow
                workRow = dsComision.Tables("Impuesto").Select("TaxId='" & _
                   Me.grdImpuesto.Item(Me.grdImpuesto.CurrentCell.RowNumber, 3) & _
                   "'")

                Me.cboSigno.Text = workRow(0).Item("signo")
                Me.txtValor.Text = workRow(0).Item("valor")
                Me.cboSigno.Focus()

            End If

        End Sub

        Private Sub cmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEliminar.Click

            If Me.grdImpuesto.VisibleRowCount > 0 Then

                Dim workRow() As DataRow
                workRow = dsComision.Tables("Impuesto").Select("TaxId='" & _
                   Me.grdImpuesto.Item(Me.grdImpuesto.CurrentCell.RowNumber, 3) & _
                   "'")

                workRow(0).Delete()
                Suma()

            End If

        End Sub

        Private Sub Suma()

            Dim decTotal As Decimal = 0
            Dim row As DataRow
            For Each row In dsComision.Tables("Impuesto").Rows

                If Not row.RowState = DataRowState.Deleted Then

                    If row.Item("signo") = "+" Then
                        decTotal = decTotal + row.Item("valor")
                    Else
                        decTotal = decTotal - row.Item("valor")
                    End If
                End If

            Next
            Me.txtTotal.Text = decTotal
            Me.txtTotal.Text = Format(CDec(txtTotal.Text), "###,###,###.00")

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub cmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSalir.Click

            Me.decAplicado = Me.txtAplicado.Text
            Me.Close()

        End Sub

        Private Sub txtComision_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtComision.TextChanged

            If Me.txtComision.Text.Length > 0 Then
                Try
                    Format(CDec(txtComision.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtComision.Text = 0
                    Me.txtComision.Focus()
                End Try
            End If

        End Sub

        Private Sub txtComision_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtComision.GotFocus

            Me.txtComision.SelectAll()

        End Sub

        Private Sub txtComision_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtComision.LostFocus

            txtComision.Text = Format(CDec(txtComision.Text), "###,###,###.00")

            If decComiIni <> Me.txtComision.Text Then ' cambió la comision

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetComisionCXP"
                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                AddParameter("@intId", DbType.Int32, Me.intId, ParameterDirection.Input)
                AddParameter("@decAplica", DbType.Decimal, Me.decAplicado, ParameterDirection.Input)
                objParameters.Item(2).Precision = 18
                objParameters.Item(2).Scale = 2
                AddParameter("@decComision", DbType.Decimal, Me.txtComision.Text, ParameterDirection.InputOutput)
                objParameters.Item(3).Precision = 18
                objParameters.Item(3).Scale = 2

                If objDatabase.ExecuteSP(objParameters) Then

                    dsComision.Tables("Comision").Rows.Clear()
                    dsComision.Tables("Impuesto").Rows.Clear()

                    Dim drNewRow As DataRow = dsComision.Tables("Comision").NewRow
                    decComiIni = objParameters.Item(3).Value
                    drNewRow("valor") = objParameters.Item(3).Value
                    drNewRow("Id") = Me.intId
                    drNewRow("usuario") = gstrUsuario
                    dsComision.Tables("Comision").Rows.Add(drNewRow)

                    Dim row As DataRow
                    For Each row In objDatabase.Dataset.Tables(0).Rows

                        If Not row.RowState = DataRowState.Deleted Then

                            Dim drNewRow1 As DataRow = dsComision.Tables("Impuesto").NewRow
                            drNewRow1("impuesto") = row.Item("impuesto")
                            drNewRow1("signo") = row.Item("signo")
                            drNewRow1("valor") = row.Item("valor")
                            drNewRow1("TaxId") = row.Item("TaxId")
                            drNewRow1("Id") = row.Item("Id")
                            drNewRow1("usuario") = gstrUsuario
                            dsComision.Tables("Impuesto").Rows.Add(drNewRow1)

                            ' grilla
                            Me.grdImpuesto.DataSource = dsComision.Tables("Impuesto")
                            Me.grdImpuesto.TableStyles(0).MappingName = dsComision.Tables("Impuesto").TableName
                            Me.grdImpuesto.TableStyles(0).GridColumnStyles(0).MappingName = "impuesto"
                            Me.grdImpuesto.TableStyles(0).GridColumnStyles(1).MappingName = "signo"
                            Me.grdImpuesto.TableStyles(0).GridColumnStyles(2).MappingName = "valor"
                            Me.grdImpuesto.TableStyles(0).GridColumnStyles(3).MappingName = "TaxId"
                            Me.grdImpuesto.TableStyles(0).GridColumnStyles(4).MappingName = "id"

                        End If
                    Next

                    Me.txtComision.Text = objParameters.Item(3).Value
                    Suma()
                    Me.txtAplicado.Text = decAplicado - Me.txtComision.Text + Me.txtTotal.Text
                    Me.txtAplicado.Text = Format(CDec(txtAplicado.Text), "###,###,###.00")

                    MessageBox.Show("Debe revisar nuevamente sus impuestos", _
                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If

            End If

        End Sub

    End Class
End Namespace


