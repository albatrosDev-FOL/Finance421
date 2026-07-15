Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Notes
    Public Class FrmPrintNotes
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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtFromNumber As System.Windows.Forms.TextBox
        Friend WithEvents cmdCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txttoNumber As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox2 As GroupBox
        Friend WithEvents CheckWithoutPrefix As CheckBox
        Friend WithEvents TextPrefix As TextBox
        Friend WithEvents Label5 As Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtFromNumber = New System.Windows.Forms.TextBox()
            Me.txttoNumber = New System.Windows.Forms.TextBox()
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdok = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.CheckWithoutPrefix = New System.Windows.Forms.CheckBox()
            Me.TextPrefix = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.txtFromNumber)
            Me.GroupBox1.Controls.Add(Me.txttoNumber)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 2)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.GroupBox1.Size = New System.Drawing.Size(455, 165)
            Me.GroupBox1.TabIndex = 3
            Me.GroupBox1.TabStop = False
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(12, 78)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(75, 18)
            Me.Label4.TabIndex = 14
            Me.Label4.Text = "Sucursal:"
            Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.Label4.Visible = False
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(188, 78)
            Me.cboListTravelAgencyBranchs.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(255, 24)
            Me.cboListTravelAgencyBranchs.TabIndex = 13
            Me.cboListTravelAgencyBranchs.Visible = False
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(12, 121)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(432, 25)
            Me.Label3.TabIndex = 6
            Me.Label3.Text = "Se imprimirán únicamente documentos del mismo tipo"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(12, 50)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(56, 18)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Hasta:"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(12, 20)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(171, 16)
            Me.Label2.TabIndex = 2
            Me.Label2.Text = "Imprimir Notas desde:"
            '
            'txtFromNumber
            '
            Me.txtFromNumber.Location = New System.Drawing.Point(188, 16)
            Me.txtFromNumber.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.txtFromNumber.MaxLength = 20
            Me.txtFromNumber.Name = "txtFromNumber"
            Me.txtFromNumber.Size = New System.Drawing.Size(255, 22)
            Me.txtFromNumber.TabIndex = 1
            '
            'txttoNumber
            '
            Me.txttoNumber.Location = New System.Drawing.Point(188, 46)
            Me.txttoNumber.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.txttoNumber.MaxLength = 20
            Me.txttoNumber.Name = "txttoNumber"
            Me.txttoNumber.Size = New System.Drawing.Size(255, 22)
            Me.txttoNumber.TabIndex = 2
            '
            'cmdCancel
            '
            Me.cmdCancel.Location = New System.Drawing.Point(225, 252)
            Me.cmdCancel.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(91, 26)
            Me.cmdCancel.TabIndex = 5
            Me.cmdCancel.Text = "Cancelar"
            '
            'cmdok
            '
            Me.cmdok.Location = New System.Drawing.Point(128, 252)
            Me.cmdok.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.cmdok.Name = "cmdok"
            Me.cmdok.Size = New System.Drawing.Size(91, 26)
            Me.cmdok.TabIndex = 4
            Me.cmdok.Text = "Aceptar"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.CheckWithoutPrefix)
            Me.GroupBox2.Controls.Add(Me.TextPrefix)
            Me.GroupBox2.Controls.Add(Me.Label5)
            Me.GroupBox2.Location = New System.Drawing.Point(4, 172)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(455, 75)
            Me.GroupBox2.TabIndex = 6
            Me.GroupBox2.TabStop = False
            '
            'CheckWithoutPrefix
            '
            Me.CheckWithoutPrefix.AutoSize = True
            Me.CheckWithoutPrefix.Location = New System.Drawing.Point(343, 30)
            Me.CheckWithoutPrefix.Name = "CheckWithoutPrefix"
            Me.CheckWithoutPrefix.Size = New System.Drawing.Size(94, 21)
            Me.CheckWithoutPrefix.TabIndex = 2
            Me.CheckWithoutPrefix.Text = "Sin Prefijo"
            Me.CheckWithoutPrefix.UseVisualStyleBackColor = True
            '
            'TextPrefix
            '
            Me.TextPrefix.Location = New System.Drawing.Point(188, 28)
            Me.TextPrefix.Name = "TextPrefix"
            Me.TextPrefix.Size = New System.Drawing.Size(78, 22)
            Me.TextPrefix.TabIndex = 1
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(127, 33)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(52, 17)
            Me.Label5.TabIndex = 0
            Me.Label5.Text = "Prefijo:"
            '
            'FrmPrintNotes
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(470, 284)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdok)
            Me.Controls.Add(Me.cmdCancel)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.Name = "FrmPrintNotes"
            Me.Text = "Imprimir notas débito / crédito"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Public InitialNumber As String
        Public EndNumber As String
        Public intTravelAgencyBranchID As Integer
        Public Ok As Boolean
        Public bPorRango As Boolean
        Private dsFormts As DataSet
        Private prefix_ As String = ""
        Dim oparams As Collection
        Public Property RangoAg() As Boolean  ' add epiraneque 13/09/2006
            Get
                Return bPorRango
            End Get
            Set(ByVal Value As Boolean)
                bPorRango = Value
            End Set
        End Property

        Public Property Prefix As String
            Get
                Return prefix_
            End Get
            Set(value As String)
                prefix_ = value
            End Set
        End Property

        Private Sub mLoadTravelAgencyBranches()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim drRow As DataRow
            Dim intIndex As Integer

            dtDataTable = New DataTable("TravelAgencyBranches")
            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = Nothing

            'If gcolTravelAgencyBranches.Count > 1 Then
            '    drRow = dtDataTable.NewRow
            '    drRow("ID") = 0
            '    drRow("Name") = "Todas"
            '    dtDataTable.Rows.Add(drRow)

            '    Me.cboListTravelAgencyBranchs.Enabled = True
            'End If

            For intIndex = 1 To gcolTravelAgencyBranches.Count
                drRow = dtDataTable.NewRow
                drRow("ID") = gcolTravelAgencyBranches.Item(intIndex).ID
                drRow("Name") = gcolTravelAgencyBranches.Item(intIndex).Name
                dtDataTable.Rows.Add(drRow)
            Next

            Me.cboListTravelAgencyBranchs.DataSource = dtDataTable
            Me.cboListTravelAgencyBranchs.DisplayMember = "Name"
            Me.cboListTravelAgencyBranchs.ValueMember = "ID"
        End Sub
        Private Sub FrmPrintNotes_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim odb As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Const INVOICEFORMAT As Integer = 1
            'Dim dsFormts As DataSet
            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            oparams = New Collection
            AddParameter("@travelagencybranchId", gintTravelAgencyBranchID, DbType.Int64)

            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.SPName = "sp_ListRCFormats"
            If odb.ExecuteSP(oparams) Then
                dsFormts = odb.Dataset
                'cboRCFormat.DisplayMember = "FormatName"
                'cboRCFormat.ValueMember = "ReportName"
                'cboRCFormat.DataSource = dsFormts.Tables(0)
            End If

            Me.txtFromNumber.Text = Me.InitialNumber
            Me.txttoNumber.Text = Me.EndNumber
            If Me.RangoAg Then
                Me.cboListTravelAgencyBranchs.Visible = True
                Me.Label4.Visible = True
            End If
            Call mLoadTravelAgencyBranches()

        End Sub
        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oparams.Add(oParam)
        End Function
        Public Report As String
        Public strSp As String
        Private Sub cmdok_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdok.Click

            If Len(txtFromNumber.Text) > 0 And Len(txttoNumber.Text) > 0 Then
                InitialNumber = txtFromNumber.Text
                EndNumber = txttoNumber.Text
                intTravelAgencyBranchID = cboListTravelAgencyBranchs.SelectedValue
                'Report = cboRCFormat.SelectedValue
                If Not CheckWithoutPrefix.Checked AndAlso TextPrefix.Text <> "" Then
                    prefix_ = TextPrefix.Text
                Else
                    prefix_ = "' '"
                End If
                Me.Ok = True
                Me.Hide()
            Else
                MessageBox.Show("Todos los campos son obligatorios", "Impresion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub

        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
            Me.Ok = False
            Me.Close()
        End Sub


        Private Sub cboListTravelAgencyBranchs_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboListTravelAgencyBranchs.SelectedIndexChanged

        End Sub

        Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

        End Sub

        Private Sub CheckWithoutPrefix_CheckedChanged(sender As Object, e As EventArgs) Handles CheckWithoutPrefix.CheckedChanged
            If CheckWithoutPrefix.Checked Then
                TextPrefix.ReadOnly = True
            Else
                TextPrefix.ReadOnly = False
            End If

        End Sub
    End Class
End Namespace

