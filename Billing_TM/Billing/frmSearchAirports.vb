Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmSearchAirports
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
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Public WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents optName As System.Windows.Forms.RadioButton
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents optCode As System.Windows.Forms.RadioButton
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdListAirports As System.Windows.Forms.DataGrid
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.optCode = New System.Windows.Forms.RadioButton()
            Me.optName = New System.Windows.Forms.RadioButton()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.grdListAirports = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.GroupBox1.SuspendLayout()
            CType(Me.grdListAirports, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optCode)
            Me.GroupBox1.Controls.Add(Me.optName)
            Me.GroupBox1.Controls.Add(Me.txtValue)
            Me.GroupBox1.Controls.Add(Me.cmdSearch)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(788, 56)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'optCode
            '
            Me.optCode.Location = New System.Drawing.Point(422, 18)
            Me.optCode.Name = "optCode"
            Me.optCode.Size = New System.Drawing.Size(260, 28)
            Me.optCode.TabIndex = 3
            Me.optCode.Text = "Codigo IATA del Pais"
            '
            'optName
            '
            Me.optName.Checked = True
            Me.optName.Location = New System.Drawing.Point(326, 18)
            Me.optName.Name = "optName"
            Me.optName.Size = New System.Drawing.Size(87, 28)
            Me.optName.TabIndex = 2
            Me.optName.TabStop = True
            Me.optName.Text = "Nombre"
            '
            'txtValue
            '
            Me.txtValue.Location = New System.Drawing.Point(19, 18)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(269, 22)
            Me.txtValue.TabIndex = 1
            '
            'cmdSearch
            '
            Me.cmdSearch.Location = New System.Drawing.Point(682, 18)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(86, 27)
            Me.cmdSearch.TabIndex = 0
            Me.cmdSearch.Text = "Buscar"
            '
            'grdListAirports
            '
            Me.grdListAirports.DataMember = ""
            Me.grdListAirports.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListAirports.Location = New System.Drawing.Point(2, 65)
            Me.grdListAirports.Name = "grdListAirports"
            Me.grdListAirports.Size = New System.Drawing.Size(788, 147)
            Me.grdListAirports.TabIndex = 1
            Me.grdListAirports.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListAirports
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn1})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Código IATA"
            Me.DataGridTextBoxColumn2.Width = 300
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn3.Width = 300
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Pais"
            Me.DataGridTextBoxColumn1.Width = 200
            '
            'frmSearchAirports
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(804, 225)
            Me.Controls.Add(Me.grdListAirports)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSearchAirports"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Buscar Aeropuertos"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            CType(Me.grdListAirports, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private moAirports As AirPorts.clsAirports
        Public AirportIATACode As String
        Public ok As Boolean

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            'Dim objAccounts As New Accounts.clsAccounts
            Dim dsAIRPORTS As DataSet

            moAirports = New AirPorts.clsAirports
            moAirports.CountryIataCode = ""

            moAirports.UdlFileName = gstrBackOfficeUDLName

            Try
                If Me.optCode.Checked = True Then
                    moAirports.CountryIataCode = txtValue.Text
                End If

                If Me.optName.Checked = True Then
                    moAirports.Name = "%" & Me.txtValue.Text & "%"
                End If

                dsAIRPORTS = moAirports.List

                Me.grdListAirports.DataSource = dsAIRPORTS.Tables(0)
                Me.grdListAirports.TableStyles(0).MappingName = dsAIRPORTS.Tables(0).TableName
                Me.grdListAirports.TableStyles(0).GridColumnStyles(0).MappingName = "IATACode"
                Me.grdListAirports.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
                Me.grdListAirports.TableStyles(0).GridColumnStyles(2).MappingName = "CountryName"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                'objAccounts = Nothing
            End Try
        End Sub

        Private Sub grdListAirports_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdListAirports.DoubleClick
            If Not IsNothing(grdListAirports.CurrentCell.RowNumber) Then
                AirportIATACode = Me.grdListAirports.Item(grdListAirports.CurrentCell.RowNumber, 0)

                Me.ok = True
                Me.Close()
            End If
        End Sub

        Private Sub grdListAirports_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdListAirports.Navigate

        End Sub
    End Class
End Namespace

