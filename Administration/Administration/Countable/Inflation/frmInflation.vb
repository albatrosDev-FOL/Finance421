Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmInflation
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
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblAddress As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents NumMonth As System.Windows.Forms.NumericUpDown
        Friend WithEvents NumYear As System.Windows.Forms.NumericUpDown
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblPercentage As IntegraMenuUserC.uscLabel
        Friend WithEvents txtPercentage As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmInflation))
        Me.tabListDetail = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdList = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtPercentage = New System.Windows.Forms.TextBox()
        Me.lblPercentage = New IntegraMenuUserC.uscLabel()
        Me.NumYear = New System.Windows.Forms.NumericUpDown()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.NumMonth = New System.Windows.Forms.NumericUpDown()
        Me.lblAddress = New IntegraMenuUserC.uscLabel()
        Me.tabListDetail.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.GroupBox1.SuspendLayout
        CType(Me.NumYear,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.NumMonth,System.ComponentModel.ISupportInitialize).BeginInit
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
        'tabListDetail
        '
        Me.tabListDetail.Controls.Add(Me.tabList)
        Me.tabListDetail.Controls.Add(Me.tabDetail)
        Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
        Me.tabListDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabListDetail.Name = "tabListDetail"
        Me.tabListDetail.SelectedIndex = 0
        Me.tabListDetail.Size = New System.Drawing.Size(4097, 1933)
        Me.tabListDetail.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdList)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(4081, 1885)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdList
        '
        Me.grdList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdList.DataMember = ""
        Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdList.Location = New System.Drawing.Point(7, 6)
        Me.grdList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdList.Name = "grdList"
        Me.grdList.ReadOnly = true
        Me.grdList.Size = New System.Drawing.Size(4067, 1869)
        Me.grdList.TabIndex = 0
        Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdList
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.Width = 0
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.Width = 75
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.Width = 75
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.Width = 370
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(4081, 1885)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.txtPercentage)
        Me.GroupBox1.Controls.Add(Me.lblPercentage)
        Me.GroupBox1.Controls.Add(Me.NumYear)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.NumMonth)
        Me.GroupBox1.Controls.Add(Me.lblAddress)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 6)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(2522, 1185)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'txtPercentage
        '
        Me.txtPercentage.Location = New System.Drawing.Point(173, 138)
        Me.txtPercentage.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtPercentage.Name = "txtPercentage"
        Me.txtPercentage.Size = New System.Drawing.Size(151, 32)
        Me.txtPercentage.TabIndex = 2
        '
        'lblPercentage
        '
        Me.lblPercentage.AutoSize = true
        Me.lblPercentage.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblPercentage.Location = New System.Drawing.Point(28, 144)
        Me.lblPercentage.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblPercentage.Name = "lblPercentage"
        Me.lblPercentage.Size = New System.Drawing.Size(122, 26)
        Me.lblPercentage.TabIndex = 45
        Me.lblPercentage.Text = "Porcentaje:"
        Me.lblPercentage.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'NumYear
        '
        Me.NumYear.Location = New System.Drawing.Point(173, 34)
        Me.NumYear.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.NumYear.Maximum = New Decimal(New Integer() {12, 0, 0, 0})
        Me.NumYear.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NumYear.Name = "NumYear"
        Me.NumYear.Size = New System.Drawing.Size(156, 32)
        Me.NumYear.TabIndex = 0
        Me.NumYear.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label1.Location = New System.Drawing.Point(30, 38)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(57, 26)
        Me.Label1.TabIndex = 43
        Me.Label1.Text = "Año:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'NumMonth
        '
        Me.NumMonth.Location = New System.Drawing.Point(173, 86)
        Me.NumMonth.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.NumMonth.Maximum = New Decimal(New Integer() {12, 0, 0, 0})
        Me.NumMonth.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NumMonth.Name = "NumMonth"
        Me.NumMonth.Size = New System.Drawing.Size(156, 32)
        Me.NumMonth.TabIndex = 1
        Me.NumMonth.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = true
        Me.lblAddress.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblAddress.Location = New System.Drawing.Point(28, 90)
        Me.lblAddress.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(59, 26)
        Me.lblAddress.TabIndex = 35
        Me.lblAddress.Text = "Mes:"
        Me.lblAddress.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'frmInflation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabListDetail)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmInflation"
        Me.Size = New System.Drawing.Size(4097, 1992)
        Me.Controls.SetChildIndex(Me.tabListDetail, 0)
        Me.tabListDetail.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        CType(Me.NumYear,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.NumMonth,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

#End Region
        Private mintInflationID As Integer
        Private mintRowCount As Integer


#Region "Event Handling"

        Private Sub Inflation_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            gTlbSaveToolBarState(Me.Name)

            Call ListGrilla()

            Call LoadDateOfClosing()
        End Sub

        Private Sub tabList_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabList.Click
            Call ListGrilla()
        End Sub

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click
            Call ListGrilla()
        End Sub

        Private Sub grdList_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdList.Click
            mintInflationID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)
            Call EditItem()

            Me.NumYear.Enabled = False
            Me.NumMonth.Enabled = False
            Me.txtPercentage.Enabled = False
        End Sub

        Private Sub tabDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabDetail.Click
            mintInflationID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)
        End Sub

#End Region

#Region "Methods"
        '********************SAVE ITEM***************
        Function SaveItem()

            Dim objInflation As New Inflation.clsInflation
            If String.IsNullOrEmpty(txtPercentage.Text) Then
                MsgBox("Debe digitar un Porcentaje valido")
                Exit Function
            End If
            If NumYear.Value <= 0 Then
                MsgBox("Debe digitar un Año valido")
                Exit Function
            End If
            If NumMonth.Value <= 0 Or NumMonth.Value >= 13 Then
                MsgBox("Debe digitar un Mes valido")
                Exit Function
            End If
            If ValidateInflation() = True Then

                Try
                    objInflation.UdlFileName = gstrBackOfficeUDLName
                    objInflation.ID = mintInflationID

                    With objInflation
                        .TravelAgencyID = gintTravelAgencyID
                        .Month = Me.NumMonth.Text
                        .Year = Me.NumYear.Text
                        .Percentage = Me.txtPercentage.Text

                        .Save(gstrUsuario)
                    End With

                    Call ListGrilla()

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.tabListDetail.SelectedTab = Me.tabList


                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objInflation = Nothing
                End Try
            Else
                MsgBox("El año y mes ingresados ya se encuentran cerrados ó ya tienen porcentaje ingresado")
            End If
        End Function

        '********************DELETE INFLATION*****************
        Function DeleteItem()

            Dim objInflation As New Inflation.clsInflation

            Try
                objInflation.UdlFileName = gstrBackOfficeUDLName
                objInflation.ID = mintInflationID

                With objInflation

                    .Delete(gstrUsuario)
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objInflation = Nothing

                txtPercentage.Text = ""
                NumMonth.Text = ""
                NumYear.Text = ""
            End Try
        End Function

        '********************LOAD ITEM***************
        Function EditItem()
            Dim objInflation As New Inflation.clsInflation

            mintInflationID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)

            Try
                objInflation.UdlFileName = gstrBackOfficeUDLName
                objInflation.ID = mintInflationID

                With objInflation
                    .Load()

                    Me.NumMonth.Text = .Month
                    Me.NumMonth.Enabled = True

                    Me.NumYear.Text = .Year
                    Me.NumYear.Enabled = True

                    Me.txtPercentage.Text = .Percentage
                    Me.txtPercentage.Enabled = True
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objInflation = Nothing
            End Try
        End Function

        Private Sub Search()

        End Sub

        Private Sub NewItem()

            mintInflationID = 0

            Me.tabListDetail.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True

            Call LoadDateOfClosing()

            Me.txtPercentage.Text = ""

            Me.NumMonth.Enabled = True
            Me.NumYear.Enabled = True
            Me.txtPercentage.Enabled = True

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        '********************LIST***************
        Function ListGrilla(Optional ByVal intYear As Integer = 0, Optional ByVal intMonth As Integer = 0)
            Dim objInflation As New Inflation.clsInflation
            Dim dsInflation As New DataSet

            Try
                objInflation.UdlFileName = gstrBackOfficeUDLName
                objInflation.TravelAgencyID = gintTravelAgencyID
                objInflation.Year = intYear
                objInflation.Month = intMonth

                dsInflation = objInflation.List

                mintRowCount = dsInflation.Tables(0).Rows.Count - 1

                Me.grdList.DataSource = dsInflation.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsInflation.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "Year"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Month"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "Percentage"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objInflation = Nothing
            End Try
        End Function

        Function LoadDateOfClosing()
            Dim objDateOfClosing As New CountableMovement.clDateOfClosing
            Dim intYearClosing As Integer
            Dim intMonthClosing As Integer

            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            With objDateOfClosing
                .Load()

                intYearClosing = .Year
                intMonthClosing = .Month
            End With

            NumYear.Minimum = intYearClosing
            NumYear.Maximum = Year(Now) + 1

            objDateOfClosing = Nothing
        End Function

        Function ValidateInflation()
            Dim objDateOfClosing As New CountableMovement.clDateOfClosing
            Dim objInflation As New Inflation.clsInflation


            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objInflation.UdlFileName = gstrBackOfficeUDLName

            objDateOfClosing.CompanyID = gintCompanyID
            objInflation.TravelAgencyID = gintTravelAgencyID

            With objDateOfClosing
                .Load()

                If (NumYear.Text = .Year) And (NumMonth.Text > .Month) Then
                    If mintInflationID = 0 Then
                        objInflation.Year = NumYear.Text
                        objInflation.Month = NumMonth.Text

                        If objInflation.LoadPercentage() = True Then
                            Return False

                        Else
                            Return True
                        End If
                    Else
                        Return True
                    End If
                Else
                    If (NumYear.Text > .Year) Then
                        If mintInflationID = 0 Then
                            objInflation.Year = NumYear.Text
                            objInflation.Month = NumMonth.Text

                            If objInflation.LoadPercentage() = True Then
                                Return False

                            Else
                                Return True
                            End If
                        Else
                            Return True
                        End If
                    Else
                        Return False
                    End If
                End If

            End With

            objDateOfClosing = Nothing
            objInflation = Nothing
        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdList)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdList, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdList, mintRowCount)
                    Call EditItem()
                Case 4 ' Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()

                    Call gTlbDeActivateNavigation()

                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True
                    Me.tabListDetail.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.tabListDetail.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
#End Region

        Private Sub txtPercentage_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPercentage.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

    End Class

End Namespace
