Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Reports
    Public Class frmDiasCartera
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)


    
        Private frmPrim As frmMain
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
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
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents nmuPrimero As System.Windows.Forms.NumericUpDown
        Friend WithEvents nmuSegundo As System.Windows.Forms.NumericUpDown
        Friend WithEvents nmuTercero As System.Windows.Forms.NumericUpDown
        Friend WithEvents mnuQuinto As System.Windows.Forms.NumericUpDown
        Friend WithEvents nmuSexto As System.Windows.Forms.NumericUpDown
        Friend WithEvents nmuCuarto As System.Windows.Forms.NumericUpDown
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDiasCartera))
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.nmuPrimero = New System.Windows.Forms.NumericUpDown()
        Me.nmuSegundo = New System.Windows.Forms.NumericUpDown()
        Me.nmuTercero = New System.Windows.Forms.NumericUpDown()
        Me.mnuQuinto = New System.Windows.Forms.NumericUpDown()
        Me.nmuSexto = New System.Windows.Forms.NumericUpDown()
        Me.nmuCuarto = New System.Windows.Forms.NumericUpDown()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        CType(Me.nmuPrimero,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.nmuSegundo,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.nmuTercero,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.mnuQuinto,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.nmuSexto,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.nmuCuarto,System.ComponentModel.ISupportInitialize).BeginInit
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
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(35, 48)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(183, 26)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Primera Columna"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(35, 96)
        Me.Label2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(193, 26)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Segunda Columna"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(35, 148)
        Me.Label3.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(179, 26)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Tercera Columna"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(35, 252)
        Me.Label4.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(170, 26)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Quinta Columna"
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(35, 304)
        Me.Label5.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(162, 26)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Sexta Columna"
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Location = New System.Drawing.Point(620, 496)
        Me.cmdAceptar.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(163, 42)
        Me.cmdAceptar.TabIndex = 7
        Me.cmdAceptar.Text = "Aceptar"
        '
        'nmuPrimero
        '
        Me.nmuPrimero.Location = New System.Drawing.Point(264, 40)
        Me.nmuPrimero.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.nmuPrimero.Maximum = New Decimal(New Integer() {500, 0, 0, 0})
        Me.nmuPrimero.Name = "nmuPrimero"
        Me.nmuPrimero.Size = New System.Drawing.Size(217, 32)
        Me.nmuPrimero.TabIndex = 1
        Me.nmuPrimero.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'nmuSegundo
        '
        Me.nmuSegundo.Location = New System.Drawing.Point(264, 92)
        Me.nmuSegundo.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.nmuSegundo.Maximum = New Decimal(New Integer() {500, 0, 0, 0})
        Me.nmuSegundo.Name = "nmuSegundo"
        Me.nmuSegundo.Size = New System.Drawing.Size(217, 32)
        Me.nmuSegundo.TabIndex = 2
        Me.nmuSegundo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'nmuTercero
        '
        Me.nmuTercero.Location = New System.Drawing.Point(264, 144)
        Me.nmuTercero.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.nmuTercero.Maximum = New Decimal(New Integer() {500, 0, 0, 0})
        Me.nmuTercero.Name = "nmuTercero"
        Me.nmuTercero.Size = New System.Drawing.Size(217, 32)
        Me.nmuTercero.TabIndex = 3
        Me.nmuTercero.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'mnuQuinto
        '
        Me.mnuQuinto.Location = New System.Drawing.Point(264, 248)
        Me.mnuQuinto.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.mnuQuinto.Maximum = New Decimal(New Integer() {500, 0, 0, 0})
        Me.mnuQuinto.Name = "mnuQuinto"
        Me.mnuQuinto.Size = New System.Drawing.Size(217, 32)
        Me.mnuQuinto.TabIndex = 5
        Me.mnuQuinto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'nmuSexto
        '
        Me.nmuSexto.Location = New System.Drawing.Point(264, 300)
        Me.nmuSexto.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.nmuSexto.Maximum = New Decimal(New Integer() {500, 0, 0, 0})
        Me.nmuSexto.Name = "nmuSexto"
        Me.nmuSexto.Size = New System.Drawing.Size(217, 32)
        Me.nmuSexto.TabIndex = 6
        Me.nmuSexto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'nmuCuarto
        '
        Me.nmuCuarto.Location = New System.Drawing.Point(264, 196)
        Me.nmuCuarto.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.nmuCuarto.Maximum = New Decimal(New Integer() {500, 0, 0, 0})
        Me.nmuCuarto.Name = "nmuCuarto"
        Me.nmuCuarto.Size = New System.Drawing.Size(217, 32)
        Me.nmuCuarto.TabIndex = 4
        Me.nmuCuarto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.Location = New System.Drawing.Point(35, 200)
        Me.Label6.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(171, 26)
        Me.Label6.TabIndex = 13
        Me.Label6.Text = "Cuarta Columna"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.nmuCuarto)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.nmuSexto)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.mnuQuinto)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.nmuTercero)
        Me.GroupBox1.Controls.Add(Me.nmuSegundo)
        Me.GroupBox1.Controls.Add(Me.nmuPrimero)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 112)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(795, 370)
        Me.GroupBox1.TabIndex = 14
        Me.GroupBox1.TabStop = false
        '
        'frmDiasCartera
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cmdAceptar)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmDiasCartera"
        Me.Size = New System.Drawing.Size(979, 805)
        Me.Controls.SetChildIndex(Me.cmdAceptar, 0)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        CType(Me.nmuPrimero,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.nmuSegundo,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.nmuTercero,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.mnuQuinto,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.nmuSexto,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.nmuCuarto,System.ComponentModel.ISupportInitialize).EndInit
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private Sub frmDiasCartera_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar


            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetBalanceDays"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection
            AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsDays As DataSet
                dsDays = objDatabase.Dataset


                If dsDays.Tables(0).Rows.Count > 0 Then

                    Me.nmuPrimero.Text = dsDays.Tables(0).Rows(0).Item("column1")
                    Me.nmuSegundo.Text = dsDays.Tables(0).Rows(0).Item("column2")
                    Me.nmuTercero.Text = dsDays.Tables(0).Rows(0).Item("column3")
                    Me.nmuCuarto.Text = dsDays.Tables(0).Rows(0).Item("column4")
                    Me.mnuQuinto.Text = dsDays.Tables(0).Rows(0).Item("column5")
                    Me.nmuSexto.Text = dsDays.Tables(0).Rows(0).Item("column6")

                Else

                    Me.nmuPrimero.Text = 30
                    Me.nmuSegundo.Text = 60
                    Me.nmuTercero.Text = 90
                    Me.nmuCuarto.Text = 120
                    Me.mnuQuinto.Text = 150
                    Me.nmuSexto.Text = 180

                End If


            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)
            End If

        End Sub

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_InsertBalanceDays"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection
            AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)

            AddParameter("@intColumn1", DbType.Int32, Me.nmuPrimero.Text, ParameterDirection.Input)
            AddParameter("@intColumn2", DbType.Int32, Me.nmuSegundo.Text, ParameterDirection.Input)
            AddParameter("@intColumn3", DbType.Int32, Me.nmuTercero.Text, ParameterDirection.Input)
            AddParameter("@intColumn4", DbType.Int32, Me.nmuCuarto.Text, ParameterDirection.Input)
            AddParameter("@intColumn5", DbType.Int32, Me.mnuQuinto.Text, ParameterDirection.Input)
            AddParameter("@intColumn6", DbType.Int32, Me.nmuSexto.Text, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then
                RaiseEvent Desechar(Me.tagID)
                Me.Dispose()

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)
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

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function
    End Class

End Namespace
