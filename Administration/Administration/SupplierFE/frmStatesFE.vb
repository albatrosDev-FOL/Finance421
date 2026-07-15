Imports LogAuditoria
Imports BackOffice.Backoffice
Imports IntegraElectronicBilling
Imports IntegraServices.Mercado
Imports IntegraUtil
Imports IntegraTypes.Mercado
Imports System.Configuration
Imports AmadeusApi

Namespace Administration
    Public Class frmStatesFE
        Inherits IntegraMenuUserC.ucIntegraBase
        Sub New()
            InitializeComponent()
        End Sub

        Public Event Desechar(ByVal TagID As Integer)
        Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmStatesFE))
            Me.TabControl1 = New System.Windows.Forms.TabControl()
            Me.TabPage1 = New System.Windows.Forms.TabPage()
            Me.grdListLog = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.InvoiceNumber = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Descripcion = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Cufe = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.ClearCufe = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.urlFacturaE = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.GroupBoxState = New System.Windows.Forms.GroupBox()
            Me.Button1 = New System.Windows.Forms.Button()
            Me.TextBoxDocNum = New System.Windows.Forms.TextBox()
            Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
            Me.ComboBoxTa = New System.Windows.Forms.ComboBox()
            Me.btnAceptar = New System.Windows.Forms.Button()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cboTipoComp = New System.Windows.Forms.ComboBox()
            Me.lblOrigen = New IntegraMenuUserC.uscLabel()
            Me.TrackID = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.TabControl1.SuspendLayout()
            Me.TabPage1.SuspendLayout()
            CType(Me.grdListLog, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.Panel1.SuspendLayout()
            Me.GroupBoxState.SuspendLayout()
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
            'TabControl1
            '
            Me.TabControl1.Controls.Add(Me.TabPage1)
            Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.TabControl1.Location = New System.Drawing.Point(0, 59)
            Me.TabControl1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.TabControl1.Name = "TabControl1"
            Me.TabControl1.SelectedIndex = 0
            Me.TabControl1.Size = New System.Drawing.Size(812, 426)
            Me.TabControl1.TabIndex = 10
            '
            'TabPage1
            '
            Me.TabPage1.Controls.Add(Me.grdListLog)
            Me.TabPage1.Controls.Add(Me.Panel1)
            Me.TabPage1.Location = New System.Drawing.Point(4, 22)
            Me.TabPage1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.TabPage1.Name = "TabPage1"
            Me.TabPage1.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.TabPage1.Size = New System.Drawing.Size(804, 400)
            Me.TabPage1.TabIndex = 0
            Me.TabPage1.Text = "Repuestas Proveedor Facturación Electrónica"
            Me.TabPage1.UseVisualStyleBackColor = True
            '
            'grdListLog
            '
            Me.grdListLog.DataMember = ""
            Me.grdListLog.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListLog.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListLog.Location = New System.Drawing.Point(2, 108)
            Me.grdListLog.Name = "grdListLog"
            Me.grdListLog.ReadOnly = True
            Me.grdListLog.Size = New System.Drawing.Size(800, 290)
            Me.grdListLog.TabIndex = 14
            Me.grdListLog.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListLog
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.InvoiceNumber, Me.Descripcion, Me.Cufe, Me.ClearCufe, Me.TrackID, Me.urlFacturaE})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'InvoiceNumber
            '
            Me.InvoiceNumber.Format = ""
            Me.InvoiceNumber.FormatInfo = Nothing
            Me.InvoiceNumber.HeaderText = "Nro Factura"
            Me.InvoiceNumber.Width = 150
            '
            'Descripcion
            '
            Me.Descripcion.Format = ""
            Me.Descripcion.FormatInfo = Nothing
            Me.Descripcion.HeaderText = "Estado"
            Me.Descripcion.Width = 250
            '
            'Cufe
            '
            Me.Cufe.Format = ""
            Me.Cufe.FormatInfo = Nothing
            Me.Cufe.HeaderText = "CUFE"
            Me.Cufe.Width = 200
            '
            'ClearCufe
            '
            Me.ClearCufe.Format = ""
            Me.ClearCufe.FormatInfo = Nothing
            Me.ClearCufe.HeaderText = "Cufe en claro"
            Me.ClearCufe.Width = 500
            '
            'urlFacturaE
            '
            Me.urlFacturaE.Format = ""
            Me.urlFacturaE.FormatInfo = Nothing
            Me.urlFacturaE.HeaderText = "URL PDF"
            Me.urlFacturaE.Width = 500
            '
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.GroupBoxState)
            Me.Panel1.Controls.Add(Me.UscLabel1)
            Me.Panel1.Controls.Add(Me.ComboBoxTa)
            Me.Panel1.Controls.Add(Me.btnAceptar)
            Me.Panel1.Controls.Add(Me.dtpFinalDate)
            Me.Panel1.Controls.Add(Me.dtpInitialDate)
            Me.Panel1.Controls.Add(Me.Label2)
            Me.Panel1.Controls.Add(Me.Label1)
            Me.Panel1.Controls.Add(Me.cboTipoComp)
            Me.Panel1.Controls.Add(Me.lblOrigen)
            Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
            Me.Panel1.Location = New System.Drawing.Point(2, 2)
            Me.Panel1.Name = "Panel1"
            Me.Panel1.Size = New System.Drawing.Size(800, 106)
            Me.Panel1.TabIndex = 13
            '
            'GroupBoxState
            '
            Me.GroupBoxState.Controls.Add(Me.Button1)
            Me.GroupBoxState.Controls.Add(Me.TextBoxDocNum)
            Me.GroupBoxState.Location = New System.Drawing.Point(329, 12)
            Me.GroupBoxState.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBoxState.Name = "GroupBoxState"
            Me.GroupBoxState.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBoxState.Size = New System.Drawing.Size(286, 87)
            Me.GroupBoxState.TabIndex = 11
            Me.GroupBoxState.TabStop = False
            Me.GroupBoxState.Text = "Actualizar Estado"
            Me.GroupBoxState.Visible = False
            '
            'Button1
            '
            Me.Button1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Button1.Location = New System.Drawing.Point(212, 24)
            Me.Button1.Name = "Button1"
            Me.Button1.Size = New System.Drawing.Size(59, 23)
            Me.Button1.TabIndex = 12
            Me.Button1.Text = "Actualizar"
            Me.Button1.UseVisualStyleBackColor = True
            '
            'TextBoxDocNum
            '
            Me.TextBoxDocNum.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.TextBoxDocNum.Location = New System.Drawing.Point(4, 27)
            Me.TextBoxDocNum.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.TextBoxDocNum.Name = "TextBoxDocNum"
            Me.TextBoxDocNum.ReadOnly = True
            Me.TextBoxDocNum.Size = New System.Drawing.Size(136, 19)
            Me.TextBoxDocNum.TabIndex = 12
            '
            'UscLabel1
            '
            Me.UscLabel1.AutoSize = True
            Me.UscLabel1.Location = New System.Drawing.Point(6, 76)
            Me.UscLabel1.Name = "UscLabel1"
            Me.UscLabel1.Size = New System.Drawing.Size(48, 13)
            Me.UscLabel1.TabIndex = 10
            Me.UscLabel1.Text = "Sucursal"
            '
            'ComboBoxTa
            '
            Me.ComboBoxTa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBoxTa.FormattingEnabled = True
            Me.ComboBoxTa.Items.AddRange(New Object() {"Facturas", "Notas"})
            Me.ComboBoxTa.Location = New System.Drawing.Point(56, 73)
            Me.ComboBoxTa.Name = "ComboBoxTa"
            Me.ComboBoxTa.Size = New System.Drawing.Size(165, 21)
            Me.ComboBoxTa.TabIndex = 9
            '
            'btnAceptar
            '
            Me.btnAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnAceptar.Location = New System.Drawing.Point(716, 76)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(75, 23)
            Me.btnAceptar.TabIndex = 8
            Me.btnAceptar.Text = "Aceptar"
            Me.btnAceptar.UseVisualStyleBackColor = True
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(181, 41)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpFinalDate.TabIndex = 7
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(48, 41)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpInitialDate.TabIndex = 6
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(141, 45)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(35, 13)
            Me.Label2.TabIndex = 5
            Me.Label2.Text = "Hasta"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(5, 45)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(38, 13)
            Me.Label1.TabIndex = 4
            Me.Label1.Text = "Desde"
            '
            'cboTipoComp
            '
            Me.cboTipoComp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTipoComp.FormattingEnabled = True
            Me.cboTipoComp.Items.AddRange(New Object() {"Facturas", "Notas Crédito", "Notas Débito"})
            Me.cboTipoComp.Location = New System.Drawing.Point(105, 12)
            Me.cboTipoComp.Name = "cboTipoComp"
            Me.cboTipoComp.Size = New System.Drawing.Size(208, 21)
            Me.cboTipoComp.TabIndex = 1
            '
            'lblOrigen
            '
            Me.lblOrigen.AutoSize = True
            Me.lblOrigen.Location = New System.Drawing.Point(5, 15)
            Me.lblOrigen.Name = "lblOrigen"
            Me.lblOrigen.Size = New System.Drawing.Size(94, 13)
            Me.lblOrigen.TabIndex = 0
            Me.lblOrigen.Text = "Tipo Comprobante"
            '
            'TrackID
            '
            Me.TrackID.Format = ""
            Me.TrackID.FormatInfo = Nothing
            Me.TrackID.HeaderText = "Track Id"
            Me.TrackID.Width = 75
            '
            'frmStatesFE
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.TabControl1)
            Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.Name = "frmStatesFE"
            Me.Size = New System.Drawing.Size(812, 485)
            Me.Controls.SetChildIndex(Me.TabControl1, 0)
            Me.TabControl1.ResumeLayout(False)
            Me.TabPage1.ResumeLayout(False)
            CType(Me.grdListLog, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel1.ResumeLayout(False)
            Me.Panel1.PerformLayout()
            Me.GroupBoxState.ResumeLayout(False)
            Me.GroupBoxState.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents TabControl1 As Windows.Forms.TabControl
        Friend WithEvents TabPage1 As Windows.Forms.TabPage
        Friend WithEvents Panel1 As Windows.Forms.Panel
        Friend WithEvents btnAceptar As Windows.Forms.Button
        Friend WithEvents dtpFinalDate As Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialDate As Windows.Forms.DateTimePicker
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboTipoComp As Windows.Forms.ComboBox
        Friend WithEvents lblOrigen As IntegraMenuUserC.uscLabel
        Friend WithEvents grdListLog As Windows.Forms.DataGrid
        Private typeDocChoose As Integer
        Private initialDate As DateTime
        Private finalDate As DateTime
        Private info As InfoToUpdate

        Private Sub frmStatesFE_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            LoadTA()
            cboTipoComp.SelectedItem() = "Facturas"
        End Sub
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub LoadTA()
            Try


                Dim objTAB As New TravelAgencies.clsTravelAgencyBranches
                Dim dsTAB As New DataSet
                objTAB.UdlFileName = gstrBackOfficeUDLName
                objTAB.AgencyID = 0
                objTAB.CompanyID = 0
                objTAB.Name = ""

                dsTAB = objTAB.List()

                ComboBoxTa.DataSource = dsTAB.Tables(0)
                ComboBoxTa.DisplayMember = "Name"
                ComboBoxTa.ValueMember = "id"
                ComboBoxTa.SelectedValue = gintTravelAgencyBranchID
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Critical)
            End Try
        End Sub

        Private Sub BtnAceptar_Click(sender As Object, e As EventArgs) Handles btnAceptar.Click
            Dim ds As DataSet = New DataSet()



            Try

                ds = LoadStateDocuments()
                LoadNewStates(ds.Tables(0))


            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Critical)
            End Try

        End Sub



        Private Sub LoadNewStates(ByVal dt As DataTable)


            grdListLog.DataSource = dt
            grdListLog.TableStyles(0).MappingName = dt.TableName
            grdListLog.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            grdListLog.TableStyles(0).GridColumnStyles(1).MappingName = "Descripcion"
            grdListLog.TableStyles(0).GridColumnStyles(2).MappingName = "Cufe"
            grdListLog.TableStyles(0).GridColumnStyles(3).MappingName = "ClearCufe"
            grdListLog.TableStyles(0).GridColumnStyles(4).MappingName = "trackId"
            grdListLog.TableStyles(0).GridColumnStyles(5).MappingName = "urlFacturaE"

        End Sub

        Private Sub UpdateState(ByVal state As String)
            Dim conFE As ElectronicBillingConex = New ElectronicBillingConex()
            conFE.UpdateState(info.logid.ToString(), state)

        End Sub

        Private Function ConsumeService() As String
            Dim supplierTypeInfo As DataSet = Nothing
            Dim ebState As ElectronicBilling = Nothing
            Dim res As Response = New Response()
            Dim isinv As Boolean
            Dim api As clsAmadeusApi = New clsAmadeusApi()
            If info.typedoc.ToString().Equals("1") Then
                isinv = True
            Else
                isinv = False
            End If

            supplierTypeInfo = GetSupplierType()

            If Not supplierTypeInfo Is Nothing AndAlso supplierTypeInfo.Tables(0).Rows.Count > 0 Then
                If api.ExistTag("Alkosto", "1") Then
                    ebState = New ElectronicBillingAlkosto()
                Else
                    Select Case Integer.Parse(supplierTypeInfo.Tables(0).Rows(0)("FE_Supplierid").ToString())
                        Case SupplierType.Ptesa
                            Dim objServicePtesa As SvcPtesa = New SvcPtesa(supplierTypeInfo.Tables(0).Rows(0)("URL").ToString(), Convert.ToInt32(supplierTypeInfo.Tables(0).Rows(0)("TimeOutCufe")), Convert.ToInt32(supplierTypeInfo.Tables(0).Rows(0)("TimeOutGeneral")))
                            If objServicePtesa.VerifyStatusPage Then
                                ebState = New ElectronicBillingMercado(objServicePtesa, info.iddocument, isinv, supplierTypeInfo.Tables(0))
                            End If
                        Case SupplierType.Innapsis
                            Dim objServiceInnapsis As SvcInnapsis = New SvcInnapsis(supplierTypeInfo.Tables(0).Rows(0)("URL").ToString(), supplierTypeInfo.Tables(0).Rows(0)("headerToken").ToString(), supplierTypeInfo.Tables(0).Rows(0)("urlToken").ToString(), Convert.ToInt32(supplierTypeInfo.Tables(0).Rows(0)("TimeOutCufe")), Convert.ToInt32(supplierTypeInfo.Tables(0).Rows(0)("TimeOutGeneral")))
                            If objServiceInnapsis.VerifyStatusPage Then
                                ebState = New ElectronicBillingMercadoInnapsis(objServiceInnapsis, info.iddocument, isinv, supplierTypeInfo.Tables(0))
                            End If
                    End Select
                End If


                If Not IsNothing(ebState) Then
                    With ebState
                        .Cufe = info.cufe
                        .DocumentType = info.typedoc
                        .NumberDocument = info.docnumber
                        res = .ConsultStates()
                    End With
                End If
                Return res.Estado
            End If
        End Function

        Private Function GetSupplierType() As DataSet
            Dim logWS As clsLog = New clsLog()
            Dim dsInfo As DataSet

            With logWS
                .UdlFileAut = gstrBackOfficeUDLName
                dsInfo = .LoadSupplierTypeFE()
            End With
            Return dsInfo
        End Function

        Private Function LoadStateDocuments() As DataSet

            Dim conFE As ElectronicBillingConex = New ElectronicBillingConex()
            Dim statesTodocuments As DataSet = New DataSet()
            Dim document As String
            Dim travelid As Int32


            travelid = Integer.Parse(ComboBoxTa.SelectedValue.ToString())
            initialDate = dtpInitialDate.Value
            finalDate = dtpFinalDate.Value

            document = cboTipoComp.SelectedItem().ToString()
            Select Case document
                Case "Facturas"
                    typeDocChoose = 1
                Case "Notas Crédito"

                    typeDocChoose = 2
                Case "Notas Débito"
                    typeDocChoose = 3

            End Select


            statesTodocuments = conFE.LoadStateDocuments(typeDocChoose, travelid, initialDate, finalDate)
            Return statesTodocuments

        End Function

        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents ComboBoxTa As Windows.Forms.ComboBox
        Friend WithEvents DataGridTableStyle1 As Windows.Forms.DataGridTableStyle
        Friend WithEvents InvoiceNumber As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Descripcion As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Cufe As Windows.Forms.DataGridTextBoxColumn

        Private Sub GrdListLog_DoubleClick(sender As Object, e As EventArgs) Handles grdListLog.DoubleClick
            TextBoxDocNum.Text = Me.grdListLog.Item(Me.grdListLog.CurrentCell.RowNumber, 0).ToString()
            info = New InfoToUpdate With {
                .iddocument = Integer.Parse(Me.grdListLog.Item(Me.grdListLog.CurrentCell.RowNumber, 5).ToString()),
                .docnumber = TextBoxDocNum.Text,
                .cufe = Me.grdListLog.Item(Me.grdListLog.CurrentCell.RowNumber, 3).ToString(),
                .typedoc = typeDocChoose,
                .logid = Integer.Parse(Me.grdListLog.Item(Me.grdListLog.CurrentCell.RowNumber, 6).ToString())
            }


            GroupBoxState.Visible = True
            TextBoxDocNum.Text = info.docnumber


        End Sub

        Friend WithEvents GroupBoxState As Windows.Forms.GroupBox
        Friend WithEvents Button1 As Windows.Forms.Button
        Friend WithEvents TextBoxDocNum As Windows.Forms.TextBox

        Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
            Dim actual_state As String
            Try
                actual_state = ConsumeService()
                UpdateState(actual_state)
                btnAceptar.PerformClick()
                GroupBoxState.Visible = False
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Critical)
            End Try

        End Sub

        Friend WithEvents ClearCufe As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents urlFacturaE As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents TrackID As Windows.Forms.DataGridTextBoxColumn

        Private Class InfoToUpdate
            Public iddocument As Integer
            Public docnumber As String
            Public typedoc As Integer
            Public cufe As String
            Public logid As Integer
        End Class
    End Class
End Namespace