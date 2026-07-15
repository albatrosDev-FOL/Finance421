Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Notes
    Public Class frmRevisaTKT
        ' Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)

        Private objParameters As Collection
        Private intFileDetail As Integer
        Private dsTkt As DataSet
        Private frmPrim As frmMain

        Public Property FileDetail() As Integer
            Get
                Return intFileDetail

            End Get
            Set(ByVal Value As Integer)
                intFileDetail = Value
            End Set
        End Property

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
        Friend WithEvents grdLista As System.Windows.Forms.DataGrid
        Friend WithEvents cmdCancelar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents txtNumberA As System.Windows.Forms.TextBox
        Friend WithEvents txtFormA As System.Windows.Forms.TextBox
        Friend WithEvents txtSupplierA As System.Windows.Forms.TextBox
        Friend WithEvents lblNumberA As System.Windows.Forms.Label
        Friend WithEvents cmdCarga As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblObserva As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents cmdRevisar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtTarifa As System.Windows.Forms.TextBox
        Friend WithEvents txtIVA As System.Windows.Forms.TextBox
        Friend WithEvents txtTasa As System.Windows.Forms.TextBox
        Friend WithEvents txtGas As System.Windows.Forms.TextBox
        Friend WithEvents txtOtro As System.Windows.Forms.TextBox
        Friend WithEvents txtNumber As System.Windows.Forms.TextBox
        Friend WithEvents txtForm As System.Windows.Forms.TextBox
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        Friend WithEvents cmdEliminar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtValor As System.Windows.Forms.TextBox
        Friend WithEvents txtCupon As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRevisaTKT))
            Me.grdLista = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cmdCancelar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtCupon = New System.Windows.Forms.TextBox()
            Me.txtValor = New System.Windows.Forms.TextBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.txtNumber = New System.Windows.Forms.TextBox()
            Me.txtForm = New System.Windows.Forms.TextBox()
            Me.txtSupplier = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.txtOtro = New System.Windows.Forms.TextBox()
            Me.txtGas = New System.Windows.Forms.TextBox()
            Me.txtTasa = New System.Windows.Forms.TextBox()
            Me.txtIVA = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cmdRevisar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtTarifa = New System.Windows.Forms.TextBox()
            Me.lblObserva = New IntegraMenuUserC.uscLabel()
            Me.cmdCarga = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtNumberA = New System.Windows.Forms.TextBox()
            Me.txtFormA = New System.Windows.Forms.TextBox()
            Me.txtSupplierA = New System.Windows.Forms.TextBox()
            Me.lblNumberA = New IntegraMenuUserC.uscLabel()
            Me.cmdEliminar = New IntegraMenuUserC.uscIntegraBoton(true)
            CType(Me.grdLista, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox1.SuspendLayout()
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
            'grdLista
            '
            Me.grdLista.DataMember = ""
            Me.grdLista.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdLista.Location = New System.Drawing.Point(4, 285)
            Me.grdLista.Name = "grdLista"
            Me.grdLista.Size = New System.Drawing.Size(445, 89)
            Me.grdLista.TabIndex = 1
            Me.grdLista.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdLista
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Tiquete"
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn2.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Valor"
            Me.DataGridTextBoxColumn2.Width = 80
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Cupones"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'cmdCancelar
            '
            Me.cmdCancelar.Location = New System.Drawing.Point(388, 391)
            Me.cmdCancelar.Name = "cmdCancelar"
            Me.cmdCancelar.Size = New System.Drawing.Size(61, 21)
            Me.cmdCancelar.TabIndex = 3
            Me.cmdCancelar.Text = "Salir"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtCupon)
            Me.GroupBox1.Controls.Add(Me.txtValor)
            Me.GroupBox1.Controls.Add(Me.Label7)
            Me.GroupBox1.Controls.Add(Me.Label6)
            Me.GroupBox1.Controls.Add(Me.GroupBox2)
            Me.GroupBox1.Controls.Add(Me.txtNumber)
            Me.GroupBox1.Controls.Add(Me.txtForm)
            Me.GroupBox1.Controls.Add(Me.txtSupplier)
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Controls.Add(Me.txtOtro)
            Me.GroupBox1.Controls.Add(Me.txtGas)
            Me.GroupBox1.Controls.Add(Me.txtTasa)
            Me.GroupBox1.Controls.Add(Me.txtIVA)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.cmdRevisar)
            Me.GroupBox1.Controls.Add(Me.txtTarifa)
            Me.GroupBox1.Controls.Add(Me.lblObserva)
            Me.GroupBox1.Controls.Add(Me.cmdCarga)
            Me.GroupBox1.Controls.Add(Me.txtNumberA)
            Me.GroupBox1.Controls.Add(Me.txtFormA)
            Me.GroupBox1.Controls.Add(Me.txtSupplierA)
            Me.GroupBox1.Controls.Add(Me.lblNumberA)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 62)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(445, 208)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Seleccionar el tiquete"
            '
            'txtCupon
            '
            Me.txtCupon.Location = New System.Drawing.Point(239, 172)
            Me.txtCupon.Name = "txtCupon"
            Me.txtCupon.Size = New System.Drawing.Size(56, 20)
            Me.txtCupon.TabIndex = 14
            Me.txtCupon.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtValor
            '
            Me.txtValor.Location = New System.Drawing.Point(71, 172)
            Me.txtValor.Name = "txtValor"
            Me.txtValor.Size = New System.Drawing.Size(100, 20)
            Me.txtValor.TabIndex = 13
            Me.txtValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label7
            '
            Me.Label7.Location = New System.Drawing.Point(177, 174)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(56, 15)
            Me.Label7.TabIndex = 75
            Me.Label7.Text = "Cupones"
            '
            'Label6
            '
            Me.Label6.Location = New System.Drawing.Point(15, 176)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(64, 15)
            Me.Label6.TabIndex = 74
            Me.Label6.Text = "Valor"
            '
            'GroupBox2
            '
            Me.GroupBox2.Location = New System.Drawing.Point(14, 126)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(417, 7)
            Me.GroupBox2.TabIndex = 73
            Me.GroupBox2.TabStop = False
            '
            'txtNumber
            '
            Me.txtNumber.Location = New System.Drawing.Point(191, 146)
            Me.txtNumber.Name = "txtNumber"
            Me.txtNumber.Size = New System.Drawing.Size(104, 20)
            Me.txtNumber.TabIndex = 12
            '
            'txtForm
            '
            Me.txtForm.Location = New System.Drawing.Point(143, 146)
            Me.txtForm.Name = "txtForm"
            Me.txtForm.Size = New System.Drawing.Size(48, 20)
            Me.txtForm.TabIndex = 11
            '
            'txtSupplier
            '
            Me.txtSupplier.Location = New System.Drawing.Point(103, 146)
            Me.txtSupplier.Name = "txtSupplier"
            Me.txtSupplier.Size = New System.Drawing.Size(40, 20)
            Me.txtSupplier.TabIndex = 10
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(15, 146)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(80, 21)
            Me.Label5.TabIndex = 72
            Me.Label5.Text = "Tiquete R No."
            '
            'txtOtro
            '
            Me.txtOtro.Location = New System.Drawing.Point(87, 102)
            Me.txtOtro.Name = "txtOtro"
            Me.txtOtro.Size = New System.Drawing.Size(104, 20)
            Me.txtOtro.TabIndex = 9
            Me.txtOtro.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtGas
            '
            Me.txtGas.Location = New System.Drawing.Point(319, 76)
            Me.txtGas.Name = "txtGas"
            Me.txtGas.Size = New System.Drawing.Size(112, 20)
            Me.txtGas.TabIndex = 8
            Me.txtGas.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtTasa
            '
            Me.txtTasa.Location = New System.Drawing.Point(87, 76)
            Me.txtTasa.Name = "txtTasa"
            Me.txtTasa.Size = New System.Drawing.Size(104, 20)
            Me.txtTasa.TabIndex = 7
            Me.txtTasa.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtIVA
            '
            Me.txtIVA.Location = New System.Drawing.Point(319, 50)
            Me.txtIVA.Name = "txtIVA"
            Me.txtIVA.Size = New System.Drawing.Size(112, 20)
            Me.txtIVA.TabIndex = 6
            Me.txtIVA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(15, 105)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(64, 21)
            Me.Label4.TabIndex = 64
            Me.Label4.Text = "Otros Imp."
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(219, 79)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(89, 21)
            Me.Label3.TabIndex = 63
            Me.Label3.Text = "Imp.Combustible"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(15, 79)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(48, 21)
            Me.Label2.TabIndex = 62
            Me.Label2.Text = "Tasa"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(281, 54)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(32, 15)
            Me.Label1.TabIndex = 61
            Me.Label1.Text = "Iva"
            '
            'cmdRevisar
            '
            Me.cmdRevisar.Location = New System.Drawing.Point(319, 171)
            Me.cmdRevisar.Name = "cmdRevisar"
            Me.cmdRevisar.Size = New System.Drawing.Size(112, 22)
            Me.cmdRevisar.TabIndex = 15
            Me.cmdRevisar.Text = "Adicionar Revisado"
            '
            'txtTarifa
            '
            Me.txtTarifa.Location = New System.Drawing.Point(87, 50)
            Me.txtTarifa.Name = "txtTarifa"
            Me.txtTarifa.Size = New System.Drawing.Size(104, 20)
            Me.txtTarifa.TabIndex = 5
            Me.txtTarifa.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblObserva
            '
            Me.lblObserva.AutoSize = True
            Me.lblObserva.Location = New System.Drawing.Point(15, 53)
            Me.lblObserva.Name = "lblObserva"
            Me.lblObserva.Size = New System.Drawing.Size(34, 13)
            Me.lblObserva.TabIndex = 58
            Me.lblObserva.Text = "Tarifa"
            '
            'cmdCarga
            '
            Me.cmdCarga.Location = New System.Drawing.Point(359, 23)
            Me.cmdCarga.Name = "cmdCarga"
            Me.cmdCarga.Size = New System.Drawing.Size(72, 21)
            Me.cmdCarga.TabIndex = 4
            Me.cmdCarga.Text = "Buscar"
            '
            'txtNumberA
            '
            Me.txtNumberA.Location = New System.Drawing.Point(175, 24)
            Me.txtNumberA.Name = "txtNumberA"
            Me.txtNumberA.Size = New System.Drawing.Size(104, 20)
            Me.txtNumberA.TabIndex = 3
            '
            'txtFormA
            '
            Me.txtFormA.Location = New System.Drawing.Point(127, 24)
            Me.txtFormA.Name = "txtFormA"
            Me.txtFormA.Size = New System.Drawing.Size(48, 20)
            Me.txtFormA.TabIndex = 2
            '
            'txtSupplierA
            '
            Me.txtSupplierA.Location = New System.Drawing.Point(87, 24)
            Me.txtSupplierA.Name = "txtSupplierA"
            Me.txtSupplierA.Size = New System.Drawing.Size(40, 20)
            Me.txtSupplierA.TabIndex = 1
            '
            'lblNumberA
            '
            Me.lblNumberA.Location = New System.Drawing.Point(15, 24)
            Me.lblNumberA.Name = "lblNumberA"
            Me.lblNumberA.Size = New System.Drawing.Size(64, 21)
            Me.lblNumberA.TabIndex = 56
            Me.lblNumberA.Text = "Tiquete No."
            '
            'cmdEliminar
            '
            Me.cmdEliminar.Location = New System.Drawing.Point(326, 391)
            Me.cmdEliminar.Name = "cmdEliminar"
            Me.cmdEliminar.Size = New System.Drawing.Size(56, 21)
            Me.cmdEliminar.TabIndex = 2
            Me.cmdEliminar.Text = "Eliminar"
            '
            'frmRevisaTKT
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.cmdEliminar)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdCancelar)
            Me.Controls.Add(Me.grdLista)
            Me.Name = "frmRevisaTKT"
            Me.Size = New System.Drawing.Size(454, 415)
            Me.Controls.SetChildIndex(Me.grdLista, 0)
            Me.Controls.SetChildIndex(Me.cmdCancelar, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.cmdEliminar, 0)
            CType(Me.grdLista, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private Sub frmRevisaTKT_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            Me.intFileDetail = 0

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click

            RaiseEvent Desechar(Me.tagID)
            Me.Dispose()

        End Sub

        Private Sub cmdCarga_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCarga.Click

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetTktNota"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@strIATACode", DbType.String, Me.txtSupplierA.Text, ParameterDirection.Input)
            AddParameter("@strSerie", DbType.String, Me.txtFormA.Text, ParameterDirection.Input)
            AddParameter("@strNumero", DbType.String, Me.txtNumberA.Text, ParameterDirection.Input)
            AddParameter("@intTravelAgyBranch", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intID", DbType.Int32, 0, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                dsTkt = objDatabase.Dataset
                Me.intFileDetail = objParameters.Item(5).Value()

                If Me.intFileDetail > 0 Then

                    Me.txtTarifa.Text = dsTkt.Tables(0).Rows(0).Item("Fare")
                    Me.txtTarifa.Text = Format(CDec(Me.txtTarifa.Text), "###,###,###.00")
                    Me.txtIVA.Text = dsTkt.Tables(0).Rows(0).Item("Iva")
                    Me.txtIVA.Text = Format(CDec(Me.txtIVA.Text), "###,###,###.00")
                    Me.txtTasa.Text = dsTkt.Tables(0).Rows(0).Item("Tasa")
                    Me.txtTasa.Text = Format(CDec(Me.txtTasa.Text), "###,###,###.00")
                    Me.txtGas.Text = dsTkt.Tables(0).Rows(0).Item("Gas")
                    Me.txtGas.Text = Format(CDec(Me.txtGas.Text), "###,###,###.00")
                    Me.txtOtro.Text = dsTkt.Tables(0).Rows(0).Item("Otros")
                    Me.txtOtro.Text = Format(CDec(Me.txtOtro.Text), "###,###,###.00")

                    Me.grdLista.DataSource = dsTkt.Tables(1)
                    Me.grdLista.TableStyles(0).MappingName = dsTkt.Tables(1).TableName
                    Me.grdLista.TableStyles(0).GridColumnStyles(0).MappingName = "TicketNumber"
                    Me.grdLista.TableStyles(0).GridColumnStyles(1).MappingName = "TicketValue"
                    Me.grdLista.TableStyles(0).GridColumnStyles(2).MappingName = "couponnumber"

                Else

                    MsgBox("Tiquete no encontrado, Reintente")
                    Me.intFileDetail = 0
                    Me.txtSupplierA.Focus()

                End If

            Else

                MsgBox("Error " & _
                      objDatabase.ErrorNumber.ToString & _
                      objDatabase.ErrorDescription)

            End If

        End Sub

        Private Sub cmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEliminar.Click

            If Me.grdLista.VisibleRowCount > 1 And Me.FileDetail > 0 Then

                Dim strTKT As String
                strTKT = Me.grdLista.Item(Me.grdLista.CurrentCell.RowNumber, 0)

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_DeleteCheck"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection
                AddParameter("@strTKT", DbType.String, strTKT, ParameterDirection.Input)
                AddParameter("@intID", DbType.Int32, Me.FileDetail, ParameterDirection.Input)
                AddParameter("@intCant", DbType.Int32, dsTkt.Tables(1).Rows.Count - 1, ParameterDirection.Input)


                If objDatabase.ExecuteSP(objParameters) Then

                    Dim mintDelID As New Integer
                    mintDelID = Me.grdLista.CurrentCell.RowNumber
                    dsTkt.Tables(1).Rows.RemoveAt(mintDelID)

                Else

                    MsgBox("Error " & objDatabase.ErrorNumber.ToString & _
                          objDatabase.ErrorDescription)

                End If


            End If

        End Sub

        Private Sub cmdRevisar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRevisar.Click


            If CDec(Me.txtValor.Text) < 0 Or CDec(Me.txtCupon.Text) < 0 _
                Or Len(Trim(Me.txtSupplier.Text)) = 0 Or _
                Len(Trim(Me.txtForm.Text)) = 0 Or _
                Len(Trim(Me.txtNumber.Text)) = 0 Then

                Me.txtSupplier.Focus()
                MsgBox("Faltan datos")
                Exit Sub

            End If

            Dim strTKT As String
            strTKT = Trim(Me.txtSupplier.Text) & Trim(Me.txtForm.Text) & Trim(Me.txtNumber.Text)

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_RevNew"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@strTKT", DbType.String, strTKT, ParameterDirection.Input)
            AddParameter("@intID", DbType.Int32, Me.FileDetail, ParameterDirection.Input)
            AddParameter("@decValor", DbType.Decimal, Me.txtValor.Text, ParameterDirection.Input)
            objParameters.Item(3).Precision = 18
            objParameters.Item(3).Scale = 2
            AddParameter("@intCupon", DbType.Int32, Me.txtCupon.Text, ParameterDirection.Input)
            AddParameter("@decTarifa", DbType.Decimal, Me.txtTarifa.Text, ParameterDirection.Input)
            objParameters.Item(4).Precision = 18
            objParameters.Item(4).Scale = 2
            AddParameter("@decTasa", DbType.Decimal, Me.txtTasa.Text, ParameterDirection.Input)
            objParameters.Item(5).Precision = 18
            objParameters.Item(5).Scale = 2
            AddParameter("@decIva", DbType.Decimal, Me.txtIVA.Text, ParameterDirection.Input)
            objParameters.Item(6).Precision = 18
            objParameters.Item(6).Scale = 2
            AddParameter("@decGas", DbType.Decimal, Me.txtGas.Text, ParameterDirection.Input)
            objParameters.Item(7).Precision = 18
            objParameters.Item(7).Scale = 2
            AddParameter("@decOtro", DbType.Decimal, Me.txtOtro.Text, ParameterDirection.Input)
            objParameters.Item(8).Precision = 18
            objParameters.Item(8).Scale = 2

            If objDatabase.ExecuteSP(objParameters) Then

                Dim drNewRow As DataRow = dsTkt.Tables(1).NewRow

                drNewRow("TicketNumber") = strTKT
                drNewRow("TicketValue") = Me.txtValor.Text
                drNewRow("couponnumber") = Me.txtCupon.Text

                dsTkt.Tables(1).Rows.Add(drNewRow)

                '''''''''''''''''''''''''''''
                Dim objAuditoria As New LogAuditoria.clsLog
                objAuditoria.UdlFileName = gstrBackOfficeUDLName

                objAuditoria.DocumentValue = strTKT & "Revisado manual"
                objAuditoria.TypeCode = 177
                objAuditoria.User = gstrUsuario
                objAuditoria.Save()

            Else

                MsgBox("Error " & objDatabase.ErrorNumber.ToString & _
                     objDatabase.ErrorDescription)

            End If

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    ' despues quitar
                    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
                    ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True    'salvar
                    ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True    'deshacer
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True    'eliminar

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub txtTarifa_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTarifa.TextChanged



        End Sub

        Private Sub txtIVA_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtIVA.TextChanged


        End Sub

        Private Sub txtTasa_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTasa.TextChanged



        End Sub

        Private Sub txtGas_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGas.TextChanged



        End Sub

        Private Sub txtOtro_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOtro.TextChanged



        End Sub

        Private Sub txtValor_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtValor.TextChanged

            'If Me.txtValor.Text.Length > 0 Then

            '    Try
            '        Me.txtValor.Text = Format(CDec(txtValor.Text), "###,###,###.00")
            '    Catch ex As Exception
            '        Me.txtValor.Text = "0.00"
            '        Me.txtValor.Focus()
            '    End Try

            'End If

        End Sub

        Private Sub txtCupon_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCupon.TextChanged

            If Me.txtCupon.Text.Length > 0 Then

                Try
                    Format(CDec(txtCupon.Text), "#,###")
                Catch ex As Exception
                    Me.txtCupon.Text = 0
                    Me.txtCupon.Focus()
                End Try

            End If

        End Sub

        Private Sub txtSupplierA_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSupplierA.TextChanged

            If txtSupplierA.Text.Length = 3 Then
                txtFormA.Focus()
            End If

        End Sub

        Private Sub txtFormA_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFormA.TextChanged

            If txtFormA.Text.Length = 4 Then
                txtNumberA.Focus()
            End If

        End Sub

        Private Sub txtNumberA_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNumberA.TextChanged

            If txtNumberA.Text.Length = 6 Then
                cmdCarga.Focus()
            End If

        End Sub

        Private Sub txtSupplier_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSupplier.TextChanged

            If txtSupplier.Text.Length = 3 Then
                txtForm.Focus()
            End If

        End Sub

        Private Sub txtForm_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtForm.TextChanged

            If txtForm.Text.Length = 4 Then
                txtNumber.Focus()
            End If

        End Sub

        Private Sub txtNumber_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNumber.TextChanged

            If txtNumber.Text.Length = 16 Then
                txtValor.Focus()
            End If

        End Sub

        Private Sub txtTarifa_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTarifa.LostFocus
            If Me.txtTarifa.Text.Length > 0 Then
                Try
                    Me.txtTarifa.Text = Format(CDec(txtTarifa.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtTarifa.Text = "0.00"
                    Me.txtTarifa.Focus()
                End Try
            End If

        End Sub

        Private Sub txtIVA_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIVA.LostFocus
            If Me.txtIVA.Text.Length > 0 Then
                Try
                    Me.txtIVA.Text = Format(CDec(txtIVA.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtIVA.Text = "0.00"
                    Me.txtIVA.Focus()
                End Try
            End If
        End Sub

        Private Sub txtTasa_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTasa.LostFocus
            If Me.txtTasa.Text.Length > 0 Then
                Try
                    Me.txtTasa.Text = Format(CDec(txtTasa.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtTasa.Text = "0.00"
                    Me.txtTasa.Focus()
                End Try
            End If
        End Sub

        Private Sub txtGas_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGas.LostFocus
            If Me.txtGas.Text.Length > 0 Then
                Try
                    Me.txtGas.Text = Format(CDec(txtGas.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtGas.Text = "0.00"
                    Me.txtGas.Focus()
                End Try
            End If
        End Sub

        Private Sub txtOtro_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOtro.LostFocus
            If Me.txtOtro.Text.Length > 0 Then
                Try
                    Me.txtOtro.Text = Format(CDec(txtOtro.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtOtro.Text = "0.00"
                    Me.txtOtro.Focus()
                End Try
            End If
        End Sub

        Private Sub _LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValor.LostFocus
            If Len(txtValor.Text) > 0 Then
                txtValor.Text = Format(CDec(txtValor.Text), "###,###,###.00")
            Else
                MessageBox.Show("Por favor ingrese el Valor", "Revisar Tiquetes", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub txtCupon_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCupon.LostFocus
            If txtCupon.Text <> "" Then
                txtCupon.Text = Format(CDec(txtCupon.Text), "#,###")
            End If

        End Sub

        Private Sub txtValor_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValor.KeyPress

        End Sub
    End Class

End Namespace





