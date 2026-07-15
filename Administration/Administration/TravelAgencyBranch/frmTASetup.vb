Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports DB_Component_V2
Namespace Administration
    Public Class frmTASetup
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private objParameters As Collection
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
        Friend WithEvents lbldate As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents lblSubProducts As System.Windows.Forms.Label
        Friend WithEvents lstTravelAgencyBranches As System.Windows.Forms.CheckedListBox
        Friend WithEvents pnlAlerta As System.Windows.Forms.Panel
        Friend WithEvents lblAlerta As System.Windows.Forms.Label
        Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
        Friend WithEvents lblTaxes As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTASetup))
            Me.lbldate = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.pnlAlerta = New System.Windows.Forms.Panel()
            Me.lblAlerta = New IntegraMenuUserC.uscLabel()
            Me.PictureBox1 = New System.Windows.Forms.PictureBox()
            Me.lstTravelAgencyBranches = New System.Windows.Forms.CheckedListBox()
            Me.lblTaxes = New IntegraMenuUserC.uscLabel()
            Me.lblSubProducts = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1.SuspendLayout()
            Me.pnlAlerta.SuspendLayout()
            CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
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
            'lbldate
            '
            Me.lbldate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
            Me.lbldate.Location = New System.Drawing.Point(26, 142)
            Me.lbldate.Name = "lbldate"
            Me.lbldate.Size = New System.Drawing.Size(88, 22)
            Me.lbldate.TabIndex = 4
            Me.lbldate.Text = "Subproductos "
            '
            'Label3
            '
            Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
            Me.Label3.Location = New System.Drawing.Point(345, 142)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(80, 22)
            Me.Label3.TabIndex = 5
            Me.Label3.Text = "Impuestos"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.pnlAlerta)
            Me.GroupBox1.Controls.Add(Me.lstTravelAgencyBranches)
            Me.GroupBox1.Controls.Add(Me.lblTaxes)
            Me.GroupBox1.Controls.Add(Me.lblSubProducts)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.lbldate)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Location = New System.Drawing.Point(23, 76)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(625, 473)
            Me.GroupBox1.TabIndex = 6
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Tarifa Administrativa"
            '
            'pnlAlerta
            '
            Me.pnlAlerta.Controls.Add(Me.lblAlerta)
            Me.pnlAlerta.Controls.Add(Me.PictureBox1)
            Me.pnlAlerta.Location = New System.Drawing.Point(6, 376)
            Me.pnlAlerta.Name = "pnlAlerta"
            Me.pnlAlerta.Size = New System.Drawing.Size(613, 81)
            Me.pnlAlerta.TabIndex = 80
            '
            'lblAlerta
            '
            Me.lblAlerta.AutoSize = True
            Me.lblAlerta.Location = New System.Drawing.Point(45, 49)
            Me.lblAlerta.Name = "lblAlerta"
            Me.lblAlerta.Size = New System.Drawing.Size(171, 13)
            Me.lblAlerta.TabIndex = 1
            Me.lblAlerta.Text = "Por favor revise la configuración...."
            '
            'PictureBox1
            '
            Me.PictureBox1.ErrorImage = CType(resources.GetObject("PictureBox1.ErrorImage"), System.Drawing.Image)
            Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
            Me.PictureBox1.Location = New System.Drawing.Point(8, 34)
            Me.PictureBox1.Name = "PictureBox1"
            Me.PictureBox1.Size = New System.Drawing.Size(31, 28)
            Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
            Me.PictureBox1.TabIndex = 0
            Me.PictureBox1.TabStop = False
            '
            'lstTravelAgencyBranches
            '
            Me.lstTravelAgencyBranches.AccessibleRole = System.Windows.Forms.AccessibleRole.None
            Me.lstTravelAgencyBranches.CheckOnClick = True
            Me.lstTravelAgencyBranches.Location = New System.Drawing.Point(138, 42)
            Me.lstTravelAgencyBranches.Name = "lstTravelAgencyBranches"
            Me.lstTravelAgencyBranches.ScrollAlwaysVisible = True
            Me.lstTravelAgencyBranches.Size = New System.Drawing.Size(424, 79)
            Me.lstTravelAgencyBranches.TabIndex = 79
            '
            'lblTaxes
            '
            Me.lblTaxes.AutoEllipsis = True
            Me.lblTaxes.AutoSize = True
            Me.lblTaxes.Location = New System.Drawing.Point(431, 142)
            Me.lblTaxes.Name = "lblTaxes"
            Me.lblTaxes.Size = New System.Drawing.Size(111, 13)
            Me.lblTaxes.TabIndex = 10
            Me.lblTaxes.Text = " No existen Impuestos"
            '
            'lblSubProducts
            '
            Me.lblSubProducts.AutoEllipsis = True
            Me.lblSubProducts.AutoSize = True
            Me.lblSubProducts.Location = New System.Drawing.Point(135, 142)
            Me.lblSubProducts.Name = "lblSubProducts"
            Me.lblSubProducts.Size = New System.Drawing.Size(122, 13)
            Me.lblSubProducts.TabIndex = 7
            Me.lblSubProducts.Text = "No existen SubProducto"
            '
            'Label4
            '
            Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
            Me.Label4.Location = New System.Drawing.Point(26, 42)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(88, 22)
            Me.Label4.TabIndex = 6
            Me.Label4.Text = "Suscursales"
            '
            'frmTASetup
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmTASetup"
            Me.Size = New System.Drawing.Size(674, 566)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.pnlAlerta.ResumeLayout(False)
            Me.pnlAlerta.PerformLayout()
            CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region


        Private Sub frmTRM_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            pnlAlerta.Visible = False
            LoadSubproducts()
            LoadParametersTA()
            LoadParameters()
            'gTlbDeActivatedEdition()
            'gTlbDeActivateNavigation()
            mListTravelAgencyBranches()
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub LoadParametersTA()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim drTA As SqlClient.SqlDataReader
            Dim i As Integer
            Dim SubProduct As String
            Dim Taxes As String
            Dim Separador As String
            Separador = Nothing
            Taxes = Nothing
            SubProduct = Nothing
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "SP_ValidacionTA"
            objParameters = New Collection
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            Try
                If objDb.ExecuteSP() Then
                    drTA = objDb.SqlDataReader
                    Do While drTA.Read
                        If drTA("Total").ToString <= 6 Then
                            pnlAlerta.Visible = True
                            If drTA("Total").ToString = 0 Then
                                lblAlerta.Text = "No existe configuración del rango tarifario para el calculo de la Tarifa Administrativa." & vbNewLine & _
                           "Para realizar la configuracion debe remitirse al aplicativo de Reportes de Control a Entidades Externas RCEE." & vbNewLine
                            Else
                                lblAlerta.Text = "Por favor verifique la configuración del rango tarifario para el calculo de la Tarifa Administrativa." & vbNewLine & _
                            "Para realizar la configuracion debe remitirse al aplicativo de Reportes de Control a Entidades Externas RCEE." & vbNewLine
                            End If
                        Else
                            pnlAlerta.Visible = False
                        End If
                    Loop


                    objDb = Nothing

                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer Subproductos e Impuestos", "Subproductos e Impuestos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub
        Private Sub LoadParameters()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim drTA As SqlClient.SqlDataReader
            Dim i As Integer
            Dim SubProduct As String
            Dim Taxes As String
            Dim Separador As String
            Separador = Nothing
            Taxes = Nothing
            SubProduct = Nothing
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "SP_LoadTA"
            objParameters = New Collection
            AddParameter("@BRANCH", DbType.Int16, 0, ParameterDirection.Input)
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            Try
                If objDb.ExecuteSP(objParameters) Then
                    drTA = objDb.SqlDataReader
                    Do While drTA.Read
                        SubProduct = SubProduct & Separador & drTA("Description").ToString
                        Taxes = Taxes & Separador & drTA("Name").ToString
                        Separador = vbNewLine
                    Loop
                    If SubProduct = Nothing Or Taxes = Nothing Then
                        'NewSubproduct()
                    End If
                    lblSubProducts.Text = SubProduct
                    lblTaxes.Text = Taxes
                    objDb = Nothing

                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer Subproductos e Impuestos", "Subproductos e Impuestos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub


        Private Sub LoadSubproducts()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim drTA As SqlClient.SqlDataReader
            Dim i As Integer
            Dim SubProduct As String
            Dim Taxes As String
            Dim Separador As String
            Separador = Nothing
            Taxes = Nothing
            SubProduct = Nothing
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "SP_LoadTA"
            objParameters = New Collection
            AddParameter("@BRANCH", DbType.Int16, 0, ParameterDirection.Input)
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            Try
                If objDb.ExecuteSP(objParameters) Then
                    drTA = objDb.SqlDataReader
                    Do While drTA.Read
                        SubProduct = SubProduct & Separador & drTA("Description").ToString
                        Taxes = Taxes & Separador & drTA("Name").ToString
                        Separador = vbNewLine
                    Loop
                    If SubProduct = Nothing Or Taxes = Nothing Then
                        'NewSubproduct()
                    End If
                    lblSubProducts.Text = SubProduct
                    lblTaxes.Text = Taxes
                    objDb = Nothing

                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer Subproductos e Impuestos", "Subproductos e Impuestos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub
        Private Sub LoadSubproductsBranch(ByVal Branch As Integer)
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim drTA As SqlClient.SqlDataReader
            Dim i As Integer
            Dim SubProduct As String
            Dim Taxes As String
            Dim Separador As String
            SubProduct = lblSubProducts.Text
            Taxes = lblTaxes.Text
            Separador = vbNewLine
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "SP_LoadTA"
            objParameters = New Collection
            AddParameter("@BRANCH", DbType.Int16, Branch, ParameterDirection.Input)
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            Try
                If objDb.ExecuteSP(objParameters) Then
                    drTA = objDb.SqlDataReader
                    Do While drTA.Read
                        SubProduct = SubProduct & Separador & drTA("Description").ToString
                        Taxes = Taxes & Separador & drTA("Name").ToString
                        Separador = vbNewLine
                    Loop
                    If SubProduct = Nothing Or Taxes = Nothing Then
                        'NewSubproduct()
                    End If
                    lblSubProducts.Text = SubProduct
                    lblTaxes.Text = Taxes
                    objDb = Nothing

                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer Subproductos e Impuestos", "Subproductos e Impuestos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub
        Private Sub mListTravelAgencyBranches()
            Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBranches As DataSet
            Dim intIndex As Integer

            Try
                objTravelAgencyBranches.UdlFileName = gstrBackOfficeUDLName
                objTravelAgencyBranches.AgencyID = gintTravelAgencyID
                objTravelAgencyBranches.CompanyID = 0
                objTravelAgencyBranches.Name = ""
                dsTravelAgencyBranches = objTravelAgencyBranches.List

                Me.lstTravelAgencyBranches.DataSource = Nothing
                Me.lstTravelAgencyBranches.Items.Clear()

                For intIndex = 0 To dsTravelAgencyBranches.Tables(0).Rows.Count - 1
                    Me.lstTravelAgencyBranches.Items.Add(CType(dsTravelAgencyBranches.Tables(0).Rows(intIndex).Item("ID"), String) & Space(3) & dsTravelAgencyBranches.Tables(0).Rows(intIndex).Item("Name").ToString, False)
                Next

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTravelAgencyBranches = Nothing
            End Try
        End Sub
        Private Sub SaveTA()
            Dim oTA As New clsTASetup
            oTA.UdlFileName = gstrBackOfficeUDLName
            oTA.TravelAgencyBranchId = gintTravelAgencyBranchID
            Dim index As Integer

            For index = 0 To (lstTravelAgencyBranches.Items.Count - 1)
                If lstTravelAgencyBranches.GetItemChecked(index) = True Then
                    oTA.Save(CType(Mid(Me.lstTravelAgencyBranches.Items.Item(index).ToString, 1, InStr(Me.lstTravelAgencyBranches.Items.Item(index).ToString, "   ", CompareMethod.Text)), Integer).ToString, "True")
                Else
                    oTA.Save(CType(Mid(Me.lstTravelAgencyBranches.Items.Item(index).ToString, 1, InStr(Me.lstTravelAgencyBranches.Items.Item(index).ToString, "   ", CompareMethod.Text)), Integer).ToString, "False")

                End If
            Next

            MessageBox.Show("Proceso Finalizado")
        End Sub


        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 ' Buscar
                Case 5 'Nuevo
                Case 6 'Editar
                Case 7 'Grabar
                    SaveTA()
                Case 10 'Salir
                    gTlbActivatedEdition()
                    gTlbActivateNavigation()
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub


        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub lblSubProducts_Click(sender As System.Object, e As System.EventArgs) Handles lblSubProducts.Click

        End Sub

        Private Sub lstTravelAgencyBranches_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstTravelAgencyBranches.SelectedIndexChanged
            lblSubProducts.Text = ""
            lblTaxes.Text = ""

            Dim oTA As New clsTASetup
            oTA.UdlFileName = gstrBackOfficeUDLName
            oTA.TravelAgencyBranchId = gintTravelAgencyBranchID
            Dim index As Integer

            For index = 0 To (lstTravelAgencyBranches.Items.Count - 1)
                If lstTravelAgencyBranches.GetItemChecked(index) = True Then
                    LoadSubproductsBranch(CType(Mid(Me.lstTravelAgencyBranches.Items.Item(index).ToString, 1, InStr(Me.lstTravelAgencyBranches.Items.Item(index).ToString, "   ", CompareMethod.Text)), Integer).ToString)
                End If
            Next



        End Sub

        Private Sub GroupBox1_Enter(sender As System.Object, e As System.EventArgs) Handles GroupBox1.Enter

        End Sub
    End Class
End Namespace

