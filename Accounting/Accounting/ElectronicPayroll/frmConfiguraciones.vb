Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

'Autor:             Manuel Borroto
'Fecha Creacion:    17/03/2004
'Proposito:         Captura y modificación de movimientos contables
'Modificado por:    Ing. Daniel Alexander Torres De Janón
'Fecha Modificado:  20/05/2004 
Namespace Accounting
    Public Class frmConfiguraciones
        'Inherits System.Windows.Forms.Form
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)

        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private objAccount As Accounts.clsAccounts
        Private objDateOfClosing As CountableMovement.clDateOfClosing
        Private objMovement As New CountableMovement.clsCountableMovement
        Private dsModMovement As CountableMovement.dsCountableMovement
        Private dsMovement As DataSet
        Private frmPrim As frmMain
        Private mintRowCount As Integer
        Private typeMov As String
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private mintThirdID As Integer
        Private mintAccId As Integer
        Private dvActualDocument As DataView
        Private datClosed As Date
        Private dsDelMovement As New CountableMovement.dsCountableMovement
        Private mblnActiva As Boolean
        Private blnNew As Boolean

        Private dsListEmployees As DataSet



        Private dsAccruedAndDedution As DataSet

        Private idEmployee As Integer

        Private blnModify As Boolean
        Private minLogTransaction As Integer
        Friend WithEvents DsRolOpcion1 As Rol.dsRolOpcion
        Friend WithEvents DsRolOpcion2 As Rol.dsRolOpcion
        Friend WithEvents tabList As TabPage
        Friend WithEvents grdListMovement As DataGrid
        Friend WithEvents DataGridTableStyle1 As DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn23 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn1 As DataGridTextBoxColumn
        Friend WithEvents DataGridBoolColumn1 As DataGridBoolColumn

        Friend WithEvents tabSelectListDetail As TabControl
        Private intOfiOriginal As Integer = 0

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

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmConfiguraciones))
            Me.DsRolOpcion1 = New Rol.dsRolOpcion()
            Me.DsRolOpcion2 = New Rol.dsRolOpcion()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.grdListMovement = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridBoolColumn1 = New System.Windows.Forms.DataGridBoolColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabSelectListDetail = New System.Windows.Forms.TabControl()
            CType(Me.DsRolOpcion1, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.DsRolOpcion2, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabList.SuspendLayout()
            CType(Me.grdListMovement, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabSelectListDetail.SuspendLayout()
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
            'DsRolOpcion1
            '
            Me.DsRolOpcion1.DataSetName = "dsRolOpcion"
            Me.DsRolOpcion1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
            '
            'DsRolOpcion2
            '
            Me.DsRolOpcion2.DataSetName = "dsRolOpcion"
            Me.DsRolOpcion2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.grdListMovement)
            Me.tabList.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(743, 502)
            Me.tabList.TabIndex = 1
            Me.tabList.Text = "Lista"
            '
            'grdListMovement
            '
            Me.grdListMovement.DataMember = ""
            Me.grdListMovement.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListMovement.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListMovement.Location = New System.Drawing.Point(0, 0)
            Me.grdListMovement.Name = "grdListMovement"
            Me.grdListMovement.Size = New System.Drawing.Size(743, 502)
            Me.grdListMovement.TabIndex = 0
            Me.grdListMovement.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListMovement
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridBoolColumn1, Me.DataGridTextBoxColumn11})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Tipo"
            Me.DataGridTextBoxColumn8.ReadOnly = True
            Me.DataGridTextBoxColumn8.Width = 75
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Concepto"
            Me.DataGridTextBoxColumn9.ReadOnly = True
            Me.DataGridTextBoxColumn9.Width = 500
            '
            'DataGridBoolColumn1
            '
            Me.DataGridBoolColumn1.HeaderText = "Activado"
            Me.DataGridBoolColumn1.Width = 70
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "id"
            Me.DataGridTextBoxColumn11.ReadOnly = True
            Me.DataGridTextBoxColumn11.Width = 0
            '

            '
            'tabSelectListDetail
            '
            Me.tabSelectListDetail.Controls.Add(Me.tabList)
            Me.tabSelectListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabSelectListDetail.Location = New System.Drawing.Point(0, 59)
            Me.tabSelectListDetail.Name = "tabSelectListDetail"
            Me.tabSelectListDetail.SelectedIndex = 0
            Me.tabSelectListDetail.Size = New System.Drawing.Size(751, 528)
            Me.tabSelectListDetail.TabIndex = 0
            '
            'frmConfiguraciones
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabSelectListDetail)
            Me.Name = "frmConfiguraciones"
            Me.Size = New System.Drawing.Size(751, 587)
            Me.Controls.SetChildIndex(Me.tabSelectListDetail, 0)
            CType(Me.DsRolOpcion1, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.DsRolOpcion2, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabList.ResumeLayout(False)
            CType(Me.grdListMovement, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabSelectListDetail.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmMovement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            ' el período inicial por defecto es la última fecha de cierre + 1

            LoadData()
            Me.tabSelectListDetail.SelectedTab = Me.tabList

        End Sub

        Private Sub NewDocument()

            ''Me.txtsalario.Text = Format(CDec(Me.txtsalario.Text), "###,###,###.00")

        End Sub
        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub LoadData()

            ' solo visualización detalle, poner que la grilla tenga registro
            If Me.tabSelectListDetail.SelectedTab.Name = "tabList" Then

                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)

                Dim objAccruedAndDedution As New Transactions.clsTransactionPayroll
                objAccruedAndDedution.UdlFileName = gstrBackOfficeUDLName


                objAccruedAndDedution.listAccruedAndDedutions()
                dsAccruedAndDedution = objAccruedAndDedution.AccruedAndDedution

                If dsAccruedAndDedution.Tables(0).Rows.Count > 0 Then



                    Me.grdListMovement.DataSource = dsAccruedAndDedution.Tables(0)
                    Me.grdListMovement.TableStyles(0).MappingName = dsAccruedAndDedution.Tables(0).TableName
                    Me.grdListMovement.TableStyles(0).GridColumnStyles(0).MappingName = "Tipo"
                    Me.grdListMovement.TableStyles(0).GridColumnStyles(1).MappingName = "Concepto"
                    Me.grdListMovement.TableStyles(0).GridColumnStyles(2).MappingName = "Activado"
                    Me.grdListMovement.TableStyles(0).GridColumnStyles(3).MappingName = "id"

                    Me.tabSelectListDetail.SelectedTab = Me.tabList
                End If

                Dim workRow1() As DataRow
                workRow1 = dsAccruedAndDedution.Tables(0).Select("Activado = True")

            End If




            ' lista
            If Me.tabSelectListDetail.SelectedTab.Name = "tabList" Then
                ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
            End If

            If Me.tabSelectListDetail.SelectedTab.Name = "tabSelect" Then
                ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False   'primero
                ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False   'anterior
                ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False   'siguiente
                ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False   'ultimo
            End If

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListMovement)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListMovement)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListMovement, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListMovement, mintRowCount)
                Case 4 'Buscar
                    'Call Search()
                Case 5 'Nuevo
                    Call NewDocument()
                Case 6 'Editar
                    'Call EditDocument()
                    'Dim oo As Object
                    'Dim ii As System.EventArgs
                    'tabSelectListDetail_Click(oo, ii)
                Case 7 'Grabar
                    Call SaveDocument()

                Case 9 'Eliminar
                    'Call DeleteDocument()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub SaveDocument()

            Dim oActivate As Transactions.clsTransactionPayroll, i As Integer
            Dim workRow() As DataRow
            workRow = dsAccruedAndDedution.Tables(0).Select("Activado = True")

            'Dim i As New Integer
            'For i = 0 To workRow.GetLength(0) - 1

            'Next
            Dim oActivateAll As Transactions.clsTransactionPayroll
            oActivateAll = New Transactions.clsTransactionPayroll
            oActivateAll.UdlFileName = gstrBackOfficeUDLName
            Dim strResul2 As Boolean
            strResul2 = oActivateAll.UpdateAllAccruedAndDedution(gstrUsuario)


            Dim strResul As Boolean
            oActivate = New Transactions.clsTransactionPayroll
            oActivate.UdlFileName = gstrBackOfficeUDLName
            For i = 0 To workRow.GetLength(0) - 1
                oActivate.IDAccruedAndDedution = workRow(i)("id")

                strResul = oActivate.UpdateAccruedAndDedution(gstrUsuario)

            Next


            If strResul Then

                MessageBox.Show("Configuración guardada con éxito",
                        "Configuración", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            LoadData()

        End Sub

        Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

            Dim objElectronicPayroll As New Transactions.clsTransactionPayroll

            If (idEmployee) > 0 Then
                objElectronicPayroll.idEmployee = Me.idEmployee
            End If

            objElectronicPayroll.UdlFileName = gstrBackOfficeUDLName
            'objElectronicPayroll.tipodocumento = Me.cmbtipoidentificacion.SelectedValue
            'objElectronicPayroll.numerodocumento = Me.txtnumeroidentificacion.Text


            'objDocumentSupport.ProductsDocument = mdsProductsDocument


        End Sub


        'Me.txtDiferencia.Text = Format((decDebit - decCredit), "###,###,###.00") 'Modificacion rfa


        Private Sub grdMovDocument_Click(ByVal sender As Object, ByVal e As System.EventArgs)

            ' por rfa
            'txtValue.Text = Format(CDec(txtValue.Text), "###,###,###.00") 'Modificacion rfa
            'txtBase.Text = Format(CDec(txtBase.Text), "###,###,###.00") 'Modificacion rfa

        End Sub

    End Class
End Namespace







