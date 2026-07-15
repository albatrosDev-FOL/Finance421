Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration

    Public Class AnnulTktRev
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtSerie As System.Windows.Forms.TextBox
        Friend WithEvents txtNumero As System.Windows.Forms.TextBox
        Friend WithEvents txtAereo As System.Windows.Forms.TextBox
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdBusca As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AnnulTktRev))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtNumero = New System.Windows.Forms.TextBox()
        Me.txtSerie = New System.Windows.Forms.TextBox()
        Me.cmdBusca = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtAereo = New System.Windows.Forms.TextBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox1.SuspendLayout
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
        Me.GroupBox1.Controls.Add(Me.txtNumero)
        Me.GroupBox1.Controls.Add(Me.txtSerie)
        Me.GroupBox1.Controls.Add(Me.cmdBusca)
        Me.GroupBox1.Controls.Add(Me.txtAereo)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 114)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(869, 214)
        Me.GroupBox1.TabIndex = 6
        Me.GroupBox1.TabStop = false
        '
        'txtNumero
        '
        Me.txtNumero.Location = New System.Drawing.Point(156, 154)
        Me.txtNumero.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtNumero.MaxLength = 6
        Me.txtNumero.Name = "txtNumero"
        Me.txtNumero.Size = New System.Drawing.Size(695, 32)
        Me.txtNumero.TabIndex = 3
        '
        'txtSerie
        '
        Me.txtSerie.Location = New System.Drawing.Point(156, 102)
        Me.txtSerie.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtSerie.MaxLength = 4
        Me.txtSerie.Name = "txtSerie"
        Me.txtSerie.Size = New System.Drawing.Size(695, 32)
        Me.txtSerie.TabIndex = 2
        '
        'cmdBusca
        '
        Me.cmdBusca.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdBusca.Location = New System.Drawing.Point(804, 46)
        Me.cmdBusca.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdBusca.Name = "cmdBusca"
        Me.cmdBusca.Size = New System.Drawing.Size(52, 46)
        Me.cmdBusca.TabIndex = 10
        Me.cmdBusca.Text = "..."
        '
        'txtAereo
        '
        Me.txtAereo.Location = New System.Drawing.Point(156, 50)
        Me.txtAereo.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtAereo.MaxLength = 3
        Me.txtAereo.Name = "txtAereo"
        Me.txtAereo.Size = New System.Drawing.Size(630, 32)
        Me.txtAereo.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(22, 160)
        Me.Label3.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(90, 26)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Número"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(22, 108)
        Me.Label2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 26)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Serie"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(22, 56)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(104, 26)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Aerolinea"
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Location = New System.Drawing.Point(711, 340)
        Me.cmdAceptar.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(163, 46)
        Me.cmdAceptar.TabIndex = 9
        Me.cmdAceptar.Text = "Aceptar"
        '
        'AnnulTktRev
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.cmdAceptar)
        Me.Controls.Add(Me.GroupBox1)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "AnnulTktRev"
        Me.Size = New System.Drawing.Size(991, 497)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.Controls.SetChildIndex(Me.cmdAceptar, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub AnnulTktRev_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Try
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)

                Call gTlbSaveToolBarState(Me.Name)


            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub txtAereo_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAereo.Leave
            Dim objSupplier As New Suppliers.clsSuppliers

            Try
                If Len(Me.txtAereo.Text) > 0 Then
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .AmadeusIataCode = Me.txtAereo.Text

                        Dim uu As Boolean

                        uu = .LoadIataCode()
                        If uu Then
                            'Me.txtAereo.Text = .AmadeusIataCode
                            Me.txtAereo.Tag = .ID
                            Me.Label1.Tag = .ThirdPartyID
                        Else
                            Call cmdBusca_Click(sender, e)
                        End If
                    End With
                    'Else
                    ' Call cmdBusca_Click(sender, e)
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub cmdBusca_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdBusca.Click
            Dim objFormSerachCustomer As New frmCustomerSearch
            objFormSerachCustomer.SearchName = "Proveedores"
            objFormSerachCustomer.ThirdPartyTypeID = 2
            objFormSerachCustomer.LastName = False

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                Me.txtAereo.Tag = objFormSerachCustomer.SupplierID
                Me.txtAereo.Text = objFormSerachCustomer.Supplier.AmadeusIataCode
                Me.Label1.Tag = objFormSerachCustomer.Supplier.ThirdPartyID
            Else
                Me.txtAereo.Tag = 0
                Me.Text = ""
                Me.Label1.Tag = 0
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click
            Dim objStock As New StockTicket.clsStockTicket
            Dim blnValidate As Boolean

            Try
                If mValidate() = True Then
                    If Len(Me.txtAereo.Text) = 0 Then
                        MessageBox.Show("Debe Selecionar el proveedor", "Anulación Tiquete Manuel", MessageBoxButtons.OK)
                        Exit Sub
                    End If

                    With objStock
                        .UdlFileName = gstrBackOfficeUDLName
                        .ProductStateId = 2
                        .ProductStateIdRange = "6"
                        .SerieNumber = Me.txtSerie.Text
                        .SupplierId = Me.txtAereo.Tag
                        .TicketNumber = Me.txtNumero.Text

                        blnValidate = .TicketAnullRev(gstrUsuario)

                        If blnValidate = False Then
                            MessageBox.Show("No se pudo reversar la operación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Else
                            MessageBox.Show("El tiquete esta listo para facturar. Se ha reversado su anulación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        End If

                    End With

                    If MessageBox.Show("Desea realizar esta operación con otro tiquete?", "Información", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        Me.txtAereo.Text = ""
                        Me.txtAereo.Tag = 0
                        Me.txtSerie.Text = ""
                        Me.txtNumero.Text = ""
                    Else
                        RaiseEvent Desechar(Me.tagID)
                        Me.Dispose()
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objStock = Nothing
            End Try
        End Sub



        Private Function mValidate() As Boolean
            Dim objStock As New StockTicket.clsStockTicket
            Dim dsTicket As DataSet
            mValidate = True

            Try
                With objStock
                    .UdlFileName = gstrBackOfficeUDLName
                    .StockTypeID = 0
                    .TravelAgencyID = gintTravelAgencyID
                    .SupplierId = 0
                    .SerieNumber = LTrim(Me.txtSerie.Text)
                    .TicketNumber = LTrim(Me.txtNumero.Text)
                    .AcronymSupplier = LTrim(Me.txtAereo.Text)
                    dsTicket = .List

                    If dsTicket.Tables(0).Rows.Count > 0 Then
                        If dsTicket.Tables(0).Rows.Count = 1 Then
                            Select Case dsTicket.Tables(0).Rows(0).Item("ProductStateId")
                                Case 1
                                    MessageBox.Show("Tiquete Facturado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    mValidate = False
                                    Exit Function
                                Case 2
                                    MessageBox.Show("Tiquete Pendiente de facturar", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    mValidate = False
                                    Exit Function
                                Case 3
                                    MessageBox.Show("Tiquete Anulado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    mValidate = False
                                    Exit Function
                                Case 4
                                    MessageBox.Show("Tiquete Reembolsado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    mValidate = False
                                    Exit Function
                                Case 5
                                    MessageBox.Show("Tiquete en Proceso de facturación no se puede anular", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    mValidate = False
                                    Exit Function
                            End Select
                        Else
                            MessageBox.Show("Hay más de un tiquete en la base de datos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            mValidate = False
                            Exit Function
                        End If
                    Else

                        MessageBox.Show("No Existe ese tiquete en la base de datos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        mValidate = False
                        Exit Function
                    End If
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Function




        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function
        Private Sub txtAereo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAereo.TextChanged
            If txtAereo.Text.Length = 3 Then
                txtSerie.Focus()
            End If
        End Sub

        Private Sub txtSerie_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSerie.TextChanged
            If txtSerie.Text.Length = 4 Then
                txtNumero.Focus()
            End If
        End Sub
        Private Sub txtNumero_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNumero.TextChanged
            If Len(Me.txtNumero.Text) >= 6 Then Me.cmdAceptar.Focus()
        End Sub
        Private Sub txt_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNumero.KeyPress, txtSerie.KeyPress
            Try
                If Not e.KeyChar.IsNumber(e.KeyChar) Then
                    If Not e.KeyChar.IsPunctuation(e.KeyChar) And Not e.KeyChar.IsControl(e.KeyChar) Then
                        e.Handled = True
                    End If

                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

    End Class
End Namespace



