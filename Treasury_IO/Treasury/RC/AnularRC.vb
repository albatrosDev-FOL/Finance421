Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmAnularRC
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
        Friend WithEvents grbAnullation As System.Windows.Forms.GroupBox
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnAnullate As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtRCNumber As System.Windows.Forms.TextBox
        Friend WithEvents lblRCNumber As System.Windows.Forms.Label
        Friend WithEvents dtgRCInvoices As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.grbAnullation = New System.Windows.Forms.GroupBox()
            Me.txtRCNumber = New System.Windows.Forms.TextBox()
            Me.lblRCNumber = New IntegraMenuUserC.uscLabel()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnAnullate = New IntegraMenuUserC.uscIntegraBoton()
            Me.dtgRCInvoices = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.grbAnullation.SuspendLayout()
            CType(Me.dtgRCInvoices, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'grbAnullation
            '
            Me.grbAnullation.Controls.Add(Me.txtRCNumber)
            Me.grbAnullation.Controls.Add(Me.lblRCNumber)
            Me.grbAnullation.Location = New System.Drawing.Point(4, 1)
            Me.grbAnullation.Name = "grbAnullation"
            Me.grbAnullation.Size = New System.Drawing.Size(322, 45)
            Me.grbAnullation.TabIndex = 0
            Me.grbAnullation.TabStop = False
            '
            'txtRCNumber
            '
            Me.txtRCNumber.Enabled = False
            Me.txtRCNumber.Location = New System.Drawing.Point(67, 14)
            Me.txtRCNumber.Name = "txtRCNumber"
            Me.txtRCNumber.Size = New System.Drawing.Size(232, 22)
            Me.txtRCNumber.TabIndex = 3
            '
            'lblRCNumber
            '
            Me.lblRCNumber.AutoSize = True
            Me.lblRCNumber.Location = New System.Drawing.Point(7, 16)
            Me.lblRCNumber.Name = "lblRCNumber"
            Me.lblRCNumber.Size = New System.Drawing.Size(56, 17)
            Me.lblRCNumber.TabIndex = 2
            Me.lblRCNumber.Text = "Recibo:"
            '
            'btnCancel
            '
            Me.btnCancel.Location = New System.Drawing.Point(236, 185)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(90, 26)
            Me.btnCancel.TabIndex = 1
            Me.btnCancel.Text = "Cancelar"
            '
            'btnAnullate
            '
            Me.btnAnullate.Location = New System.Drawing.Point(139, 185)
            Me.btnAnullate.Name = "btnAnullate"
            Me.btnAnullate.Size = New System.Drawing.Size(90, 26)
            Me.btnAnullate.TabIndex = 2
            Me.btnAnullate.Text = "Anular"
            '
            'dtgRCInvoices
            '
            Me.dtgRCInvoices.CaptionText = "Facturas Afectadas "
            Me.dtgRCInvoices.DataMember = ""
            Me.dtgRCInvoices.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgRCInvoices.Location = New System.Drawing.Point(5, 54)
            Me.dtgRCInvoices.Name = "dtgRCInvoices"
            Me.dtgRCInvoices.ReadOnly = True
            Me.dtgRCInvoices.Size = New System.Drawing.Size(323, 126)
            Me.dtgRCInvoices.TabIndex = 3
            Me.dtgRCInvoices.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtgRCInvoices
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Factura"
            Me.DataGridTextBoxColumn1.Width = 60
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn2.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Valor Cancelado"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Moneda"
            Me.DataGridTextBoxColumn3.Width = 60
            '
            'frmAnularRC
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(359, 249)
            Me.Controls.Add(Me.btnAnullate)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.grbAnullation)
            Me.Controls.Add(Me.dtgRCInvoices)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmAnularRC"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Anulación de Recibo de Caja"
            Me.grbAnullation.ResumeLayout(False)
            Me.grbAnullation.PerformLayout()
            CType(Me.dtgRCInvoices, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "VARIABLES"
        Private mstrCustomerName As String
        Private mSTRDocumentNumber As Integer
        Private mintInvoiceID As Integer
        Private mintInvoiceNumber As Integer
        Private mintRowCount As Integer
        Private mdsRCInvoices As New DataSet
        Private intDocumentId As Integer

#End Region

#Region "PROPERTIES"

        Public Property DocumentId() As Integer
            Get
                Return intDocumentId
            End Get
            Set(ByVal Value As Integer)
                intDocumentId = Value
            End Set
        End Property

        Public Property CustomerName() As String
            Get
                Return mstrCustomerName
            End Get
            Set(ByVal Value As String)
                mstrCustomerName = Value
            End Set
        End Property

        Public Property DocumentNumber() As String
            Get
                Return mSTRDocumentNumber
            End Get
            Set(ByVal Value As String)
                mSTRDocumentNumber = Value
            End Set
        End Property

        Public Property InvoiceID() As Integer
            Get
                Return mintInvoiceID
            End Get
            Set(ByVal Value As Integer)
                mintInvoiceID = Value
            End Set
        End Property

        Public Property InvoiceNumber() As Integer
            Get
                Return mintInvoiceNumber
            End Get
            Set(ByVal Value As Integer)
                mintInvoiceNumber = Value
            End Set
        End Property

#End Region

        Private Sub frmAnularRC_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Me.txtName.Enabled = False
            'Me.txtName.Text = Me.CustomerName
            Me.txtRCNumber.Text = Me.DocumentNumber.ToString
            Call LoadInvoicesOfRC()
        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            Me.Close()
        End Sub

        Private Sub btnAnullate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAnullate.Click
            If MsgBox("¡Desea anular el recibo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                SaveAnulation()
                Me.Close()
            Else
                MsgBox("¡Ha cancelado la anulación!")
                Me.Close()
            End If
        End Sub

        Private Function LoadInvoicesOfRC()
            Dim objTreasury As New Treasury.clsRC

            Me.dtgRCInvoices.Enabled = False

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.DocumentNumber = Me.DocumentNumber
                mdsRCInvoices = objTreasury.ListRcToAnnulate()

                If IsNothing(mdsRCInvoices) = False Then
                    If mdsRCInvoices.Tables(0).Rows.Count > 0 Then
                        Me.dtgRCInvoices.Enabled = True
                        Me.dtgRCInvoices.DataSource = mdsRCInvoices.Tables(0)
                        Styles(mdsRCInvoices)
                    End If
                Else
                    mdsRCInvoices = Nothing
                End If

            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function Styles(ByVal dsDataset As DataSet)
            Try
                Me.dtgRCInvoices.DataSource = dsDataset.Tables(0)
                Me.dtgRCInvoices.Refresh()
                mintRowCount = dsDataset.Tables(0).Rows.Count - 1
                Me.dtgRCInvoices.TableStyles(0).MappingName = dsDataset.Tables(0).TableName
                Me.dtgRCInvoices.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
                Me.dtgRCInvoices.TableStyles(0).GridColumnStyles(1).MappingName = "Value"
                Me.dtgRCInvoices.TableStyles(0).GridColumnStyles(2).MappingName = "CoinIATACode"

            Catch ex As Exception
                MsgBox(ex.ToString)
            End Try
        End Function

        Private Sub SaveAnulation()
            Dim objTreasury As New Treasury.clsRC

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.DocumentNumber = Me.DocumentNumber

                If IsNothing(mdsRCInvoices) = False Then
                    If mdsRCInvoices.Tables(0).Rows.Count > 0 Then
                        objTreasury.RCInvoices = mdsRCInvoices
                    End If
                End If
                objTreasury.ID = Me.DocumentId


                objTreasury.SaveRcAnullation(gstrUsuario)


            Catch ex As Exception
                MsgBox(ex.Message)
                'MsgBox(ex.ToString) 'Modif. Harold Villa 10/09/2012
            Finally
                objTreasury = Nothing
                mdsRCInvoices = Nothing
            End Try
        End Sub
    End Class

End Namespace
