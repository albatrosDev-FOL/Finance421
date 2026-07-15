Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmSearchStock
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
        Friend WithEvents lblAerline As System.Windows.Forms.Label
        Friend WithEvents lblSerie As System.Windows.Forms.Label
        Friend WithEvents optTicket As System.Windows.Forms.RadioButton
        Friend WithEvents optAerline As System.Windows.Forms.RadioButton
        Friend WithEvents txtAerline As System.Windows.Forms.TextBox
        Friend WithEvents lblTicket As System.Windows.Forms.Label
        Friend WithEvents txtTicket As System.Windows.Forms.TextBox
        Friend WithEvents txtSerie As System.Windows.Forms.TextBox
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.lblAerline = New IntegraMenuUserC.uscLabel()
            Me.lblSerie = New IntegraMenuUserC.uscLabel()
            Me.lblTicket = New IntegraMenuUserC.uscLabel()
            Me.optTicket = New System.Windows.Forms.RadioButton()
            Me.optAerline = New System.Windows.Forms.RadioButton()
            Me.txtAerline = New System.Windows.Forms.TextBox()
            Me.txtTicket = New System.Windows.Forms.TextBox()
            Me.txtSerie = New System.Windows.Forms.TextBox()
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.SuspendLayout()
            '
            'lblAerline
            '
            Me.lblAerline.AutoSize = True
            Me.lblAerline.Location = New System.Drawing.Point(13, 46)
            Me.lblAerline.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblAerline.Name = "lblAerline"
            Me.lblAerline.Size = New System.Drawing.Size(53, 13)
            Me.lblAerline.TabIndex = 0
            Me.lblAerline.Text = "Aerolínea"
            '
            'lblSerie
            '
            Me.lblSerie.AutoSize = True
            Me.lblSerie.Location = New System.Drawing.Point(124, 46)
            Me.lblSerie.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblSerie.Name = "lblSerie"
            Me.lblSerie.Size = New System.Drawing.Size(31, 13)
            Me.lblSerie.TabIndex = 1
            Me.lblSerie.Text = "Serie"
            '
            'lblTicket
            '
            Me.lblTicket.AutoSize = True
            Me.lblTicket.Location = New System.Drawing.Point(213, 46)
            Me.lblTicket.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblTicket.Name = "lblTicket"
            Me.lblTicket.Size = New System.Drawing.Size(44, 13)
            Me.lblTicket.TabIndex = 2
            Me.lblTicket.Text = "Numero"
            '
            'optTicket
            '
            Me.optTicket.Location = New System.Drawing.Point(128, 18)
            Me.optTicket.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.optTicket.Name = "optTicket"
            Me.optTicket.Size = New System.Drawing.Size(82, 15)
            Me.optTicket.TabIndex = 3
            Me.optTicket.Text = "Tiquete"
            '
            'optAerline
            '
            Me.optAerline.Location = New System.Drawing.Point(15, 18)
            Me.optAerline.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.optAerline.Name = "optAerline"
            Me.optAerline.Size = New System.Drawing.Size(109, 15)
            Me.optAerline.TabIndex = 4
            Me.optAerline.Text = "Aerolínea"
            '
            'txtAerline
            '
            Me.txtAerline.Location = New System.Drawing.Point(66, 43)
            Me.txtAerline.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtAerline.MaxLength = 3
            Me.txtAerline.Name = "txtAerline"
            Me.txtAerline.Size = New System.Drawing.Size(42, 20)
            Me.txtAerline.TabIndex = 5
            '
            'txtTicket
            '
            Me.txtTicket.Location = New System.Drawing.Point(256, 43)
            Me.txtTicket.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtTicket.MaxLength = 6
            Me.txtTicket.Name = "txtTicket"
            Me.txtTicket.Size = New System.Drawing.Size(51, 20)
            Me.txtTicket.TabIndex = 7
            '
            'txtSerie
            '
            Me.txtSerie.Location = New System.Drawing.Point(154, 43)
            Me.txtSerie.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtSerie.MaxLength = 4
            Me.txtSerie.Name = "txtSerie"
            Me.txtSerie.Size = New System.Drawing.Size(43, 20)
            Me.txtSerie.TabIndex = 6
            '
            'cmdClose
            '
            Me.cmdClose.Location = New System.Drawing.Point(240, 74)
            Me.cmdClose.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(68, 22)
            Me.cmdClose.TabIndex = 8
            Me.cmdClose.Text = "Cancelar"
            '
            'cmdSearch
            '
            Me.cmdSearch.Location = New System.Drawing.Point(167, 74)
            Me.cmdSearch.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(68, 22)
            Me.cmdSearch.TabIndex = 9
            Me.cmdSearch.Text = "Aceptar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Location = New System.Drawing.Point(2, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(349, 111)
            Me.GroupBox1.TabIndex = 10
            Me.GroupBox1.TabStop = False
            '
            'frmSearchStock
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(333, 115)
            Me.Controls.Add(Me.cmdSearch)
            Me.Controls.Add(Me.cmdClose)
            Me.Controls.Add(Me.txtTicket)
            Me.Controls.Add(Me.txtSerie)
            Me.Controls.Add(Me.txtAerline)
            Me.Controls.Add(Me.optAerline)
            Me.Controls.Add(Me.optTicket)
            Me.Controls.Add(Me.lblTicket)
            Me.Controls.Add(Me.lblSerie)
            Me.Controls.Add(Me.lblAerline)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSearchStock"
            Me.Text = "Buscar"
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

#Region "Variables"
        Private mdsListStock As DataSet
#End Region

#Region "Properties"
        Public Property ListStock() As DataSet
            Get
                Return mdsListStock
            End Get
            Set(ByVal Value As DataSet)
                mdsListStock = Value
            End Set
        End Property
#End Region

        Private Sub optAerline_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optAerline.CheckedChanged
            If Me.optAerline.Checked = True Then
                Me.txtSerie.Enabled = False
                Me.txtTicket.Enabled = False
            Else
                Me.txtSerie.Enabled = True
                Me.txtTicket.Enabled = True
            End If
        End Sub

        Private Sub optTicket_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optTicket.CheckedChanged
            If Me.optTicket.Checked = True Then
                Me.txtSerie.Enabled = True
                Me.txtTicket.Enabled = True
            Else
                Me.txtSerie.Enabled = False
                Me.txtTicket.Enabled = False
            End If
        End Sub

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            Me.Close()
        End Sub

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            If mValidate() = True Then
                Dim objStock As New StockTicket.clsStockTicket

                Try
                    With objStock
                        .UdlFileName = gstrBackOfficeUDLName
                        .StockTypeID = 0
                        .TravelAgencyID = gintTravelAgencyID
                        .SupplierId = 0
                        .SerieNumber = LTrim(Me.txtSerie.Text)
                        .TicketNumber = LTrim(Me.txtTicket.Text)
                        .AcronymSupplier = LTrim(Me.txtAerline.Text)

                        Me.ListStock = .List
                    End With

                    Me.Close()
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Me.optAerline.Checked = True Then
                If Len(Me.txtAerline.Text) = 0 Then
                    MessageBox.Show("Falta Digitar la Aerolínea", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mValidate = False
                    Exit Function
                End If
            End If

            If Me.optTicket.Checked = True Then
                If Len(Me.txtAerline.Text) = 0 Then
                    MessageBox.Show("Falta Digitar la Aerolínea", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mValidate = False
                    Exit Function
                End If

                If Len(Me.txtSerie.Text) = 0 Then
                    MessageBox.Show("Falta Digitar la Serie", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mValidate = False
                    Exit Function
                End If
            End If
        End Function

        Private Sub txtAerline_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAerline.TextChanged
            If Len(Me.txtAerline.Text) = 3 Then Me.txtSerie.Focus()
        End Sub

        Private Sub txtSerie_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSerie.TextChanged
            If Len(Me.txtSerie.Text) = 4 Then Me.txtTicket.Focus()
        End Sub

        Private Sub txtTicket_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTicket.TextChanged
            If Len(Me.txtTicket.Text) = 6 Then Me.cmdSearch.Focus()
        End Sub
    End Class
End Namespace

