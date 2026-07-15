Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmTransactionsCountable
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents lblAddress As IntegraMenuUserC.uscLabel
        Friend WithEvents lblName As IntegraMenuUserC.uscLabel
        Friend WithEvents txtCode As System.Windows.Forms.TextBox
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTransactionsCountable))
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.grdList = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetail = New System.Windows.Forms.TabPage()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtName = New System.Windows.Forms.TextBox()
            Me.txtCode = New System.Windows.Forms.TextBox()
            Me.lblAddress = New IntegraMenuUserC.uscLabel()
            Me.lblName = New IntegraMenuUserC.uscLabel()
            Me.tabListDetail.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetail.SuspendLayout()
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
            'tabListDetail
            '
            Me.tabListDetail.Controls.Add(Me.tabList)
            Me.tabListDetail.Controls.Add(Me.tabDetail)
            Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
            Me.tabListDetail.Margin = New System.Windows.Forms.Padding(4)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(1891, 937)
            Me.tabListDetail.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.grdList)
            Me.tabList.Location = New System.Drawing.Point(4, 26)
            Me.tabList.Margin = New System.Windows.Forms.Padding(4)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(1883, 907)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'grdList
            '
            Me.grdList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdList.DataMember = ""
            Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdList.Location = New System.Drawing.Point(4, 4)
            Me.grdList.Margin = New System.Windows.Forms.Padding(4)
            Me.grdList.Name = "grdList"
            Me.grdList.ReadOnly = True
            Me.grdList.Size = New System.Drawing.Size(1873, 895)
            Me.grdList.TabIndex = 0
            Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdList
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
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
            Me.DataGridTextBoxColumn3.Width = 445
            '
            'tabDetail
            '
            Me.tabDetail.Controls.Add(Me.GroupBox1)
            Me.tabDetail.Location = New System.Drawing.Point(4, 26)
            Me.tabDetail.Margin = New System.Windows.Forms.Padding(4)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(1181, 468)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'GroupBox1
            '
            Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox1.Controls.Add(Me.txtName)
            Me.GroupBox1.Controls.Add(Me.txtCode)
            Me.GroupBox1.Controls.Add(Me.lblAddress)
            Me.GroupBox1.Controls.Add(Me.lblName)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 5)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4)
            Me.GroupBox1.Size = New System.Drawing.Size(600, 40)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'txtName
            '
            Me.txtName.Location = New System.Drawing.Point(88, 59)
            Me.txtName.Margin = New System.Windows.Forms.Padding(4)
            Me.txtName.MaxLength = 50
            Me.txtName.Name = "txtName"
            Me.txtName.Size = New System.Drawing.Size(330, 23)
            Me.txtName.TabIndex = 30
            '
            'txtCode
            '
            Me.txtCode.Location = New System.Drawing.Point(88, 25)
            Me.txtCode.Margin = New System.Windows.Forms.Padding(4)
            Me.txtCode.MaxLength = 50
            Me.txtCode.Name = "txtCode"
            Me.txtCode.Size = New System.Drawing.Size(330, 23)
            Me.txtCode.TabIndex = 24
            '
            'lblAddress
            '
            Me.lblAddress.AutoSize = True
            Me.lblAddress.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.lblAddress.Location = New System.Drawing.Point(23, 63)
            Me.lblAddress.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblAddress.Name = "lblAddress"
            Me.lblAddress.Size = New System.Drawing.Size(62, 17)
            Me.lblAddress.TabIndex = 18
            Me.lblAddress.Text = "Nombre:"
            Me.lblAddress.TextAlign = System.Drawing.ContentAlignment.TopCenter
            '
            'lblName
            '
            Me.lblName.AutoSize = True
            Me.lblName.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.lblName.Location = New System.Drawing.Point(23, 29)
            Me.lblName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblName.Name = "lblName"
            Me.lblName.Size = New System.Drawing.Size(56, 17)
            Me.lblName.TabIndex = 17
            Me.lblName.Text = "Código:"
            '
            'frmTransactionsCountable
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.tabListDetail)
            Me.Margin = New System.Windows.Forms.Padding(4)
            Me.Name = "frmTransactionsCountable"
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetail.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mintTransactionID As Integer
        Private mintRowCount As Integer
        Private mblnEdit As Boolean

#Region "Event Handling"
        Private Sub TransactionsCountable_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            gTlbSaveToolBarState(Me.Name)

            Call ListGrilla()
        End Sub

        Private Sub tabList_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabList.Click
            Call ListGrilla()
        End Sub

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click
            Call ListGrilla()
        End Sub

        Private Sub grdList_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdList.Click
            mintTransactionID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)
            Call EditItem()
        End Sub

        Private Sub tabDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabDetail.Click
            mintTransactionID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)
        End Sub

#End Region

#Region "Methods"
        '********************SAVE ITEM***************
        Function SaveItem() As Boolean
            If Len(txtCode.Text) > 0 Then
                If ExistTransaction(Me.txtCode.Text) = False Or mblnEdit = True Then
                    Dim objTransaction As New Transactions.clsTransaction

                    Try
                        objTransaction.UdlFileName = gstrBackOfficeUDLName
                        objTransaction.ID = mintTransactionID

                        With objTransaction

                            .TravelAgencyID = gintTravelAgencyID
                            .Code = Me.txtCode.Text
                            .Name = Me.txtName.Text

                            .Save(gstrUsuario)
                        End With

                        SaveItem = True

                        Call ListGrilla()

                        Me.tabListDetail.SelectedTab = Me.tabList


                    Catch ex As Exception
                        MessageBox.Show(ex.Message, Me.Text)
                    Finally
                        objTransaction = Nothing
                    End Try
                Else
                    SaveItem = False

                    MsgBox("Ya existe este código de comprobante")
                End If
            Else
                SaveItem = False

                MsgBox("El código del comprobante no ha sido ingresado")
            End If
        End Function

        '**********************DELETE ITEM**********
        Function DeleteItem()

            Dim obTransaction As New Transactions.clsTransaction

            Try
                obTransaction.UdlFileName = gstrBackOfficeUDLName
                obTransaction.ID = mintTransactionID

                With obTransaction
                    .Delete(gstrUsuario)
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                obTransaction = Nothing
            End Try
        End Function

        '********************LOAD ITEM***************
        Function EditItem()
            Dim obTransaction As New Transactions.clsTransaction

            mintTransactionID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)

            Try
                obTransaction.UdlFileName = gstrBackOfficeUDLName
                obTransaction.ID = mintTransactionID

                With obTransaction
                    .Load()

                    Me.txtCode.Enabled = False
                    Me.txtCode.Text = .Code
                    Me.txtName.Text = .Name

                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                obTransaction = Nothing
            End Try
        End Function

        Private Function ExistTransaction(ByVal strCode As String) As Boolean
            Dim objTransaction As New Transactions.clsTransaction

            Try
                objTransaction.UdlFileName = gstrBackOfficeUDLName

                objTransaction.TravelAgencyID = gintTravelAgencyID
                objTransaction.Code = strCode
                ExistTransaction = objTransaction.ExistTransaction
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTransaction = Nothing
            End Try
        End Function
        '********************LIST***************
        Function ListGrilla(Optional ByVal intCompanyID As Integer = 0, Optional ByVal strCode As String = "", Optional ByVal strName As String = "")
            Dim objTransactions As New Transactions.clsTransaction
            Dim dsTransactions As New DataSet

            Try
                objTransactions.UdlFileName = gstrBackOfficeUDLName
                objTransactions.TravelAgencyID = gintTravelAgencyID
                objTransactions.Code = strCode
                objTransactions.Name = strName

                dsTransactions = objTransactions.List

                mintRowCount = dsTransactions.Tables(0).Rows.Count - 1

                Me.grdList.DataSource = dsTransactions.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsTransactions.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "Code"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Name"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTransactions = Nothing
            End Try
        End Function

        Private Sub Search()

        End Sub

        Private Sub NewItem()
            mintTransactionID = 0

            Me.txtCode.Enabled = True
            Me.txtCode.Text = ""
            Me.txtName.Text = ""

            Me.tabListDetail.SelectedTab = Me.tabDetail
        End Sub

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
                    mblnEdit = False

                    Call NewItem()
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Case 6 'Editar
                    mblnEdit = True

                    Call EditItem()
                    Me.tabListDetail.SelectedTab = Me.tabDetail
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Case 7 'Grabar
                    If SaveItem() = True Then
                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                        gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                        gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                        mblnEdit = False
                    End If
                Case 8 'Deshacer
                    mblnEdit = False

                    Me.tabListDetail.SelectedTab = Me.tabList
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
#End Region
    End Class
End Namespace

