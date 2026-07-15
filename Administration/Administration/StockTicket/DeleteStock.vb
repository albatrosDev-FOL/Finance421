Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmDeleteStock
        Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents optDeleteTicket As System.Windows.Forms.RadioButton
        Friend WithEvents optDeleteStock As System.Windows.Forms.RadioButton
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDelete As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtAerline As System.Windows.Forms.TextBox
        Friend WithEvents txtSerie As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtTicketNumber As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents Label9 As System.Windows.Forms.Label
        Friend WithEvents grTicket As System.Windows.Forms.GroupBox
        Friend WithEvents grStock As System.Windows.Forms.GroupBox
        Friend WithEvents cmdEvenSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtEvenNumber As System.Windows.Forms.TextBox
        Friend WithEvents txtEvenAerline As System.Windows.Forms.TextBox
        Friend WithEvents cmdFromSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtFromNumber As System.Windows.Forms.TextBox
        Friend WithEvents txtFromSerie As System.Windows.Forms.TextBox
        Friend WithEvents txtFromAerline As System.Windows.Forms.TextBox
        Friend WithEvents txtEvenSerie As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.optDeleteStock = New System.Windows.Forms.RadioButton()
            Me.optDeleteTicket = New System.Windows.Forms.RadioButton()
            Me.grTicket = New System.Windows.Forms.GroupBox()
            Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtTicketNumber = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtSerie = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtAerline = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.grStock = New System.Windows.Forms.GroupBox()
            Me.cmdEvenSearchSupplier = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtEvenNumber = New System.Windows.Forms.TextBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.txtEvenSerie = New System.Windows.Forms.TextBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.txtEvenAerline = New System.Windows.Forms.TextBox()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.cmdFromSupplier = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtFromNumber = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtFromSerie = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.txtFromAerline = New System.Windows.Forms.TextBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdDelete = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            Me.grTicket.SuspendLayout()
            Me.grStock.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optDeleteStock)
            Me.GroupBox1.Controls.Add(Me.optDeleteTicket)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(672, 46)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'optDeleteStock
            '
            Me.optDeleteStock.Location = New System.Drawing.Point(443, 14)
            Me.optDeleteStock.Name = "optDeleteStock"
            Me.optDeleteStock.Size = New System.Drawing.Size(200, 28)
            Me.optDeleteStock.TabIndex = 1
            Me.optDeleteStock.Text = "Borrar Tiquetes"
            '
            'optDeleteTicket
            '
            Me.optDeleteTicket.Location = New System.Drawing.Point(22, 14)
            Me.optDeleteTicket.Name = "optDeleteTicket"
            Me.optDeleteTicket.Size = New System.Drawing.Size(160, 28)
            Me.optDeleteTicket.TabIndex = 0
            Me.optDeleteTicket.Text = "Borrar Tiquete"
            '
            'grTicket
            '
            Me.grTicket.Controls.Add(Me.cmdSearchSupplier)
            Me.grTicket.Controls.Add(Me.txtTicketNumber)
            Me.grTicket.Controls.Add(Me.Label3)
            Me.grTicket.Controls.Add(Me.txtSerie)
            Me.grTicket.Controls.Add(Me.Label2)
            Me.grTicket.Controls.Add(Me.txtAerline)
            Me.grTicket.Controls.Add(Me.Label1)
            Me.grTicket.Enabled = False
            Me.grTicket.Location = New System.Drawing.Point(4, 48)
            Me.grTicket.Name = "grTicket"
            Me.grTicket.Size = New System.Drawing.Size(240, 129)
            Me.grTicket.TabIndex = 1
            Me.grTicket.TabStop = False
            '
            'cmdSearchSupplier
            '
            Me.cmdSearchSupplier.Location = New System.Drawing.Point(154, 18)
            Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
            Me.cmdSearchSupplier.Size = New System.Drawing.Size(28, 27)
            Me.cmdSearchSupplier.TabIndex = 6
            Me.cmdSearchSupplier.Text = "..."
            '
            'txtTicketNumber
            '
            Me.txtTicketNumber.Location = New System.Drawing.Point(106, 82)
            Me.txtTicketNumber.MaxLength = 7
            Me.txtTicketNumber.Name = "txtTicketNumber"
            Me.txtTicketNumber.Size = New System.Drawing.Size(120, 22)
            Me.txtTicketNumber.TabIndex = 5
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(19, 85)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(58, 17)
            Me.Label3.TabIndex = 4
            Me.Label3.Text = "Numero"
            '
            'txtSerie
            '
            Me.txtSerie.Location = New System.Drawing.Point(106, 52)
            Me.txtSerie.MaxLength = 4
            Me.txtSerie.Name = "txtSerie"
            Me.txtSerie.Size = New System.Drawing.Size(76, 22)
            Me.txtSerie.TabIndex = 3
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(19, 55)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(41, 17)
            Me.Label2.TabIndex = 2
            Me.Label2.Text = "Serie"
            '
            'txtAerline
            '
            Me.txtAerline.Location = New System.Drawing.Point(106, 20)
            Me.txtAerline.MaxLength = 3
            Me.txtAerline.Name = "txtAerline"
            Me.txtAerline.Size = New System.Drawing.Size(38, 22)
            Me.txtAerline.TabIndex = 1
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(19, 24)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(68, 17)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Aerolínea"
            '
            'grStock
            '
            Me.grStock.Controls.Add(Me.cmdEvenSearchSupplier)
            Me.grStock.Controls.Add(Me.txtEvenNumber)
            Me.grStock.Controls.Add(Me.Label7)
            Me.grStock.Controls.Add(Me.txtEvenSerie)
            Me.grStock.Controls.Add(Me.Label8)
            Me.grStock.Controls.Add(Me.txtEvenAerline)
            Me.grStock.Controls.Add(Me.Label9)
            Me.grStock.Controls.Add(Me.cmdFromSupplier)
            Me.grStock.Controls.Add(Me.txtFromNumber)
            Me.grStock.Controls.Add(Me.Label4)
            Me.grStock.Controls.Add(Me.txtFromSerie)
            Me.grStock.Controls.Add(Me.Label5)
            Me.grStock.Controls.Add(Me.txtFromAerline)
            Me.grStock.Controls.Add(Me.Label6)
            Me.grStock.Enabled = False
            Me.grStock.Location = New System.Drawing.Point(250, 48)
            Me.grStock.Name = "grStock"
            Me.grStock.Size = New System.Drawing.Size(426, 129)
            Me.grStock.TabIndex = 3
            Me.grStock.TabStop = False
            '
            'cmdEvenSearchSupplier
            '
            Me.cmdEvenSearchSupplier.Location = New System.Drawing.Point(338, 18)
            Me.cmdEvenSearchSupplier.Name = "cmdEvenSearchSupplier"
            Me.cmdEvenSearchSupplier.Size = New System.Drawing.Size(29, 27)
            Me.cmdEvenSearchSupplier.TabIndex = 20
            Me.cmdEvenSearchSupplier.Text = "..."
            '
            'txtEvenNumber
            '
            Me.txtEvenNumber.Location = New System.Drawing.Point(293, 82)
            Me.txtEvenNumber.MaxLength = 7
            Me.txtEvenNumber.Name = "txtEvenNumber"
            Me.txtEvenNumber.Size = New System.Drawing.Size(120, 22)
            Me.txtEvenNumber.TabIndex = 19
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(223, 85)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(58, 17)
            Me.Label7.TabIndex = 18
            Me.Label7.Text = "Numero"
            '
            'txtEvenSerie
            '
            Me.txtEvenSerie.Location = New System.Drawing.Point(293, 52)
            Me.txtEvenSerie.MaxLength = 4
            Me.txtEvenSerie.Name = "txtEvenSerie"
            Me.txtEvenSerie.Size = New System.Drawing.Size(77, 22)
            Me.txtEvenSerie.TabIndex = 17
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(223, 59)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(41, 17)
            Me.Label8.TabIndex = 16
            Me.Label8.Text = "Serie"
            '
            'txtEvenAerline
            '
            Me.txtEvenAerline.Location = New System.Drawing.Point(293, 21)
            Me.txtEvenAerline.MaxLength = 3
            Me.txtEvenAerline.Name = "txtEvenAerline"
            Me.txtEvenAerline.Size = New System.Drawing.Size(38, 22)
            Me.txtEvenAerline.TabIndex = 15
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Location = New System.Drawing.Point(223, 24)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(68, 17)
            Me.Label9.TabIndex = 14
            Me.Label9.Text = "Aerolínea"
            '
            'cmdFromSupplier
            '
            Me.cmdFromSupplier.Location = New System.Drawing.Point(138, 17)
            Me.cmdFromSupplier.Name = "cmdFromSupplier"
            Me.cmdFromSupplier.Size = New System.Drawing.Size(29, 27)
            Me.cmdFromSupplier.TabIndex = 13
            Me.cmdFromSupplier.Text = "..."
            '
            'txtFromNumber
            '
            Me.txtFromNumber.Location = New System.Drawing.Point(84, 82)
            Me.txtFromNumber.MaxLength = 7
            Me.txtFromNumber.Name = "txtFromNumber"
            Me.txtFromNumber.Size = New System.Drawing.Size(120, 22)
            Me.txtFromNumber.TabIndex = 12
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(13, 85)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(58, 17)
            Me.Label4.TabIndex = 11
            Me.Label4.Text = "Numero"
            '
            'txtFromSerie
            '
            Me.txtFromSerie.Location = New System.Drawing.Point(84, 52)
            Me.txtFromSerie.MaxLength = 4
            Me.txtFromSerie.Name = "txtFromSerie"
            Me.txtFromSerie.Size = New System.Drawing.Size(77, 22)
            Me.txtFromSerie.TabIndex = 10
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(13, 59)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(41, 17)
            Me.Label5.TabIndex = 9
            Me.Label5.Text = "Serie"
            '
            'txtFromAerline
            '
            Me.txtFromAerline.Location = New System.Drawing.Point(84, 20)
            Me.txtFromAerline.MaxLength = 3
            Me.txtFromAerline.Name = "txtFromAerline"
            Me.txtFromAerline.Size = New System.Drawing.Size(38, 22)
            Me.txtFromAerline.TabIndex = 8
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(13, 24)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(68, 17)
            Me.Label6.TabIndex = 7
            Me.Label6.Text = "Aerolínea"
            '
            'cmdClose
            '
            Me.cmdClose.Location = New System.Drawing.Point(586, 183)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(90, 27)
            Me.cmdClose.TabIndex = 4
            Me.cmdClose.Text = "Cancelar"
            '
            'cmdDelete
            '
            Me.cmdDelete.Location = New System.Drawing.Point(488, 183)
            Me.cmdDelete.Name = "cmdDelete"
            Me.cmdDelete.Size = New System.Drawing.Size(90, 27)
            Me.cmdDelete.TabIndex = 5
            Me.cmdDelete.Text = "Borrar"
            '
            'frmDeleteStock
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(688, 233)
            Me.Controls.Add(Me.cmdDelete)
            Me.Controls.Add(Me.cmdClose)
            Me.Controls.Add(Me.grStock)
            Me.Controls.Add(Me.grTicket)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmDeleteStock"
            Me.Text = "Borrar Tiquetes"
            Me.GroupBox1.ResumeLayout(False)
            Me.grTicket.ResumeLayout(False)
            Me.grTicket.PerformLayout()
            Me.grStock.ResumeLayout(False)
            Me.grStock.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            Me.Close()
        End Sub

        Private Sub optDeleteTicket_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optDeleteTicket.CheckedChanged
            If Me.optDeleteTicket.Checked = True Then
                Me.grTicket.Enabled = True
                Me.grStock.Enabled = False
                Me.txtAerline.Focus()
            Else
                Me.grTicket.Enabled = False
                Me.grStock.Enabled = False
            End If
        End Sub

        Private Sub optDeleteStock_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optDeleteStock.CheckedChanged
            If Me.optDeleteStock.Checked = True Then
                Me.grTicket.Enabled = False
                Me.grStock.Enabled = True
                Me.txtFromAerline.Focus()
            Else
                Me.grTicket.Enabled = False
                Me.grStock.Enabled = False
            End If
        End Sub

        Private Sub cmdDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDelete.Click
            Dim objStock As New StockTicket.clsStockTicket

            If Me.optDeleteStock.Checked = False And Me.optDeleteTicket.Checked = False Then
                MessageBox.Show("Falta Selecionar una opción", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                If mValidate() = True Then
                    If MessageBox.Show("Esta Seguro de Eliminar los Tiquetes", "Finance", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                        Try
                            If Me.optDeleteTicket.Checked = True Then
                                With objStock
                                    .UdlFileName = gstrBackOfficeUDLName
                                    .SupplierId = Me.txtAerline.Tag
                                    .SerieNumber = Me.txtSerie.Text
                                    .TicketNumber = Me.txtTicketNumber.Text

                                    .DeleteTickect(gstrUsuario)
                                End With

                                objStock = Nothing
                                Me.Close()
                            End If

                            If Me.optDeleteStock.Checked = True Then
                                With objStock
                                    .UdlFileName = gstrBackOfficeUDLName
                                    .DeleteDataSetStock(gstrUsuario, _
                                                        Me.txtFromAerline.Tag, _
                                                        Me.txtFromSerie.Text, _
                                                        Me.txtFromNumber.Text, _
                                                        Me.txtEvenAerline.Tag, _
                                                        Me.txtEvenSerie.Text, _
                                                        Me.txtEvenNumber.Text)
                                End With

                                objStock = Nothing
                                Me.Close()
                            End If
                        Catch ex As Exception
                            MessageBox.Show(ex.Message, "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End Try
                    End If
                End If
            End If
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Me.optDeleteTicket.Checked = True Then
                If Len(Me.txtAerline.Text) = 0 Then
                    MessageBox.Show("Falta digitar proveedor", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return False
                    Exit Function
                End If

                If Len(Me.txtSerie.Text) = 0 Then
                    MessageBox.Show("Falta digitar serie", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return False
                    Exit Function
                End If

                If Len(Me.txtTicketNumber.Text) = 0 Then
                    MessageBox.Show("Falta digitar numero", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return False
                    Exit Function
                End If
            End If

            If Me.optDeleteStock.Checked = True Then
                If Len(Me.txtFromAerline.Text) = 0 Then
                    MessageBox.Show("Falta selecionar proveedor inicial", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return False
                    Exit Function
                End If

                If Len(Me.txtFromSerie.Text) = 0 Then
                    MessageBox.Show("Falta digitar serie inicial", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return False
                    Exit Function
                End If

                If Len(Me.txtFromNumber.Text) = 0 Then
                    MessageBox.Show("Falta digitar numero inicial", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return False
                    Exit Function
                End If

                If Len(Me.txtEvenAerline.Text) = 0 Then
                    MessageBox.Show("Falta selecionar proveedor final", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return False
                    Exit Function
                End If

                If Len(Me.txtEvenSerie.Text) = 0 Then
                    MessageBox.Show("Falta digitar serie final", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return False
                    Exit Function
                End If

                If Len(Me.txtEvenNumber.Text) = 0 Then
                    MessageBox.Show("Falta digitar numero final", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return False
                    Exit Function
                End If
            End If
        End Function

        Private Sub txtAerline_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAerline.LostFocus
            Dim objSupplier As New Suppliers.clsSuppliers

            Try
                If Len(Me.txtAerline.Text) > 0 Then
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .AmadeusIataCode = Me.txtAerline.Text
                        .LoadIataCode()

                        If Not IsDBNull(.ThirdParty.FirstName) Then
                            'Me.txtAerline.Text  = .ThirdParty.FirstName
                            Me.txtAerline.Tag = .ID
                        Else
                            Call cmdSearchSupplier_Click(sender, e)
                        End If
                    End With
                Else
                    Call cmdSearchSupplier_Click(sender, e)
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub cmdSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSupplier.Click
            Dim objFormSerachCustomer As New frmCustomerSearch
            objFormSerachCustomer.SearchName = "Proveedores"
            objFormSerachCustomer.ThirdPartyTypeID = 2
            objFormSerachCustomer.LastName = False

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                Me.txtAerline.Tag = objFormSerachCustomer.SupplierID
                Me.txtAerline.Text = objFormSerachCustomer.Supplier.AmadeusIataCode
            Else
                Me.txtAerline.Tag = 0
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub txtFromAerline_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFromAerline.LostFocus
            Dim objSupplier As New Suppliers.clsSuppliers

            Try
                If Len(Me.txtFromAerline.Text) > 0 Then
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .AmadeusIataCode = Me.txtFromAerline.Text
                        .LoadIataCode()

                        If Not IsDBNull(.ThirdParty.FirstName) Then
                            'Me.txtAerline.Text  = .ThirdParty.FirstName
                            Me.txtFromAerline.Tag = .ID
                        Else
                            Call cmdFromSupplier_Click(sender, e)
                        End If
                    End With
                Else
                    Call cmdFromSupplier_Click(sender, e)
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub cmdFromSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFromSupplier.Click
            Dim objFormSerachCustomer As New frmCustomerSearch
            objFormSerachCustomer.SearchName = "Proveedores"
            objFormSerachCustomer.ThirdPartyTypeID = 2
            objFormSerachCustomer.LastName = False

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                Me.txtFromAerline.Tag = objFormSerachCustomer.SupplierID
                Me.txtFromAerline.Text = objFormSerachCustomer.Supplier.AmadeusIataCode
            Else
                Me.txtFromAerline.Tag = 0
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub txtEvenAerline_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEvenAerline.LostFocus
            Dim objSupplier As New Suppliers.clsSuppliers

            Try
                If Len(Me.txtEvenAerline.Text) > 0 Then
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .AmadeusIataCode = Me.txtEvenAerline.Text
                        .LoadIataCode()

                        If Not IsDBNull(.ThirdParty.FirstName) Then
                            'Me.txtAerline.Text  = .ThirdParty.FirstName
                            Me.txtEvenAerline.Tag = .ID
                        Else
                            Call cmdEvenSearchSupplier_Click(sender, e)
                        End If
                    End With
                Else
                    Call cmdEvenSearchSupplier_Click(sender, e)
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub cmdEvenSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEvenSearchSupplier.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.SearchName = "Proveedores"
            objFormSerachCustomer.ThirdPartyTypeID = 2
            objFormSerachCustomer.LastName = False

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                Me.txtEvenAerline.Tag = objFormSerachCustomer.SupplierID
                Me.txtEvenAerline.Text = objFormSerachCustomer.Supplier.AmadeusIataCode
            Else
                Me.txtEvenAerline.Tag = 0
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub txtAerline_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAerline.TextChanged
            If Len(Me.txtAerline.Text) = 3 Then Me.txtSerie.Focus()
        End Sub

        Private Sub txtSerie_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSerie.TextChanged
            If Len(Me.txtSerie.Text) = 4 Then Me.txtTicketNumber.Focus()
        End Sub

        Private Sub txtTicketNumber_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTicketNumber.TextChanged
            If Len(Me.txtTicketNumber.Text) = 6 Then Me.cmdDelete.Focus()
        End Sub

        Private Sub txtFromAerline_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFromAerline.TextChanged
            If Len(Me.txtFromAerline.Text) = 3 Then Me.txtFromSerie.Focus()
        End Sub

        Private Sub txtFromSerie_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFromSerie.TextChanged
            If Len(Me.txtFromSerie.Text) = 4 Then Me.txtFromNumber.Focus()
        End Sub

        Private Sub txtFromNumber_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFromNumber.TextChanged
            If Len(Me.txtFromNumber.Text) = 6 Then Me.txtEvenAerline.Focus()
        End Sub

        Private Sub txtEvenAerline_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEvenAerline.TextChanged
            If Len(Me.txtEvenAerline.Text) = 3 Then Me.txtEvenSerie.Focus()
        End Sub

        Private Sub txtEvenNumber_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEvenNumber.TextChanged
            If Len(Me.txtEvenNumber.Text) = 6 Then Me.cmdDelete.Focus()
        End Sub

        Private Sub txtEvenSerie_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEvenSerie.TextChanged
            If Len(Me.txtEvenSerie.Text) = 4 Then Me.txtEvenNumber.Focus()
        End Sub
    End Class
End Namespace

