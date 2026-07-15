Imports Customer
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration

    Public Class SubCustomer
        Inherits IntegraMenuUserC.ContainerUF
        'Public Event Desechar(ByVal TagID As Integer)
        'Private components As System.ComponentModel.IContainer

#Region "Variables"

        Private intCustomer As Integer
        Private intTercero As Integer
        Private strNit As String
        Private booCliente As Boolean
        Private ds As DataSet
        Private mintRowCount As Integer
        Private mdsTravelAgencyBranches As DataSet

#End Region

#Region "Propiedades"

        Public Property Nit() As String
            Get
                Return strNit
            End Get
            Set(ByVal Value As String)
                strNit = Value
            End Set
        End Property

        Public Property Cliente() As Boolean
            Get
                Return booCliente
            End Get
            Set(ByVal Value As Boolean)
                booCliente = Value
            End Set
        End Property

        Public Property Tercero() As Integer
            Get
                Return intTercero
            End Get
            Set(ByVal Value As Integer)
                intTercero = Value
            End Set
        End Property

        Public Property Customer() As Integer
            Get
                Return intCustomer
            End Get
            Set(ByVal Value As Integer)
                intCustomer = Value
            End Set
        End Property

        Public Property dsTravelAgencyBranches() As DataSet
            Get
                Return mdsTravelAgencyBranches
            End Get
            Set(ByVal Value As DataSet)
                mdsTravelAgencyBranches = Value
            End Set
        End Property

#End Region

#Region "Eventos"
        Private Sub SubCustomer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            If booCliente Then
                Me.Tittle = "SubClientes"
            Else
                Me.Tittle = "SubProveedores"
            End If

            Me.InitializeComponent()
            ds = New DataSet
            ListGrilla()

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                Case 1 'Anterior
                    Try
                        Call gPrevItem(Me.grdList)
                    Catch ex As Exception
                    End Try
                Case 2 'Siguiente
                    Try
                        Call gNextItem(Me.grdList, mintRowCount)
                    Catch ex As Exception
                    End Try
                Case 3 'Ultimo
                    Try
                        Call gLastItem(Me.grdList, mintRowCount - 1)
                    Catch ex As Exception
                    End Try
                Case 5 'Nuevo
                    Call NewItem()

                Case 10 'Salir
                    'RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
#End Region

#Region "Methods"
        Public Sub New()
            MyBase.New()

            'This call is required by the Windows Form Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

        End Sub

        Private Sub NewItem()

            Dim objSub As Object
            If Cliente Then
                objSub = New CustomerSub
            Else
                objSub = New SupplierSub
             
            End If
            ctype(objSub,IntegraMenuUserC.ContainerUF).StartPosition=FormStartPosition.CenterParent
            objSub.Tercero = intTercero
            objSub.Nit = strNit
            objSub.Customer = intCustomer
            objSub.dsTravelAgencyBranches = mdsTravelAgencyBranches
            
            objSub.Show()

            Me.Dispose()

        End Sub



        Private Sub ListGrilla()

            Dim obj As New Customer.SubCustomer

            Try
                obj.UdlFileName = gstrBackOfficeUDLName
                obj.List(intTercero, Cliente)
                ds = obj.Subt
                mintRowCount = ds.Tables(0).Rows.Count

                Me.grdList.DataSource = ds.Tables(0)
                Me.grdList.TableStyles(0).MappingName = ds.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "ThirdPartyId_Sub"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "Codigo"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Nombre"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                obj = Nothing
            End Try

        End Sub

#End Region

        '<System.Diagnostics.DebuggerStepThrough()> 
        Private Sub InitializeComponent()
        Me.grdList = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'imageList1
        '
        'Me.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth16Bit
        'Me.imageList1.ImageSize = New System.Drawing.Size(25, 25)
        'Me.imageList1.ImageStream = Nothing
        '
        'grdList
        '
        Me.grdList.DataMember = ""
        Me.grdList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdList.Location = New System.Drawing.Point(0, 40)
        Me.grdList.Margin = New System.Windows.Forms.Padding(8, 7, 8, 7)
        Me.grdList.Name = "grdList"
        Me.grdList.ReadOnly = true
        Me.grdList.Size = New System.Drawing.Size(2240, 1410)
        Me.grdList.TabIndex = 15
        Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdList
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "ThirdPartyId_Sub"
        Me.DataGridTextBoxColumn1.Width = 0
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Código"
        Me.DataGridTextBoxColumn2.Width = 75
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Nombre"
        Me.DataGridTextBoxColumn3.Width = 200
        '
        'SubCustomer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(16!, 31!)
        Me.ClientSize = New System.Drawing.Size(2240, 1450)
        Me.Controls.Add(Me.grdList)
        Me.Margin = New System.Windows.Forms.Padding(8, 7, 8, 7)
        Me.Name = "SubCustomer"
        Me.ShowIcon = false
        Me.Controls.SetChildIndex(Me.grdList, 0)
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

        Friend WithEvents grdList As Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As DataGridTextBoxColumn
    End Class

End Namespace

