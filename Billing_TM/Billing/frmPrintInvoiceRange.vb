Imports BackOffice.Backoffice
Imports System.ComponentModel
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmPrintInvoiceRange
        Inherits IntegraMenuUserC.IntegraForm
        Private oparams As Collection
        Private blnEjecutarAutomatico As Boolean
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents txttoNumber As System.Windows.Forms.TextBox
        Friend WithEvents txtFromNumber As System.Windows.Forms.TextBox
        Friend WithEvents cmdCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox2 As GroupBox
        Friend WithEvents chkPrefijo As CheckBox
        Friend WithEvents lblPrefijo As IntegraMenuUserC.uscLabel
        Friend WithEvents txtPefijo As TextBox
        Public WithEvents cboInvoiceFormat As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.txttoNumber = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtFromNumber = New System.Windows.Forms.TextBox()
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdok = New IntegraMenuUserC.uscIntegraBoton()
            Me.cboInvoiceFormat = New System.Windows.Forms.ComboBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.chkPrefijo = New System.Windows.Forms.CheckBox()
            Me.lblPrefijo = New IntegraMenuUserC.uscLabel()
            Me.txtPefijo = New System.Windows.Forms.TextBox()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.SuspendLayout()
            '
            'txttoNumber
            '
            Me.txttoNumber.Location = New System.Drawing.Point(226, 80)
            Me.txttoNumber.MaxLength = 20
            Me.txttoNumber.Name = "txttoNumber"
            Me.txttoNumber.Size = New System.Drawing.Size(128, 26)
            Me.txttoNumber.TabIndex = 2
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(142, 80)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(60, 20)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Hasta: "
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(16, 34)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(184, 20)
            Me.Label2.TabIndex = 2
            Me.Label2.Text = "Imprimir Facturas desde:"
            '
            'txtFromNumber
            '
            Me.txtFromNumber.Location = New System.Drawing.Point(226, 34)
            Me.txtFromNumber.MaxLength = 20
            Me.txtFromNumber.Name = "txtFromNumber"
            Me.txtFromNumber.Size = New System.Drawing.Size(128, 26)
            Me.txtFromNumber.TabIndex = 1
            '
            'cmdCancel
            '
            Me.cmdCancel.Location = New System.Drawing.Point(291, 280)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(102, 34)
            Me.cmdCancel.TabIndex = 5
            Me.cmdCancel.Text = "Cancelar"
            '
            'cmdok
            '
            Me.cmdok.Location = New System.Drawing.Point(180, 280)
            Me.cmdok.Name = "cmdok"
            Me.cmdok.Size = New System.Drawing.Size(102, 34)
            Me.cmdok.TabIndex = 4
            Me.cmdok.Text = "Aceptar"
            '
            'cboInvoiceFormat
            '
            Me.cboInvoiceFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboInvoiceFormat.DropDownWidth = 150
            Me.cboInvoiceFormat.Location = New System.Drawing.Point(226, 126)
            Me.cboInvoiceFormat.Name = "cboInvoiceFormat"
            Me.cboInvoiceFormat.Size = New System.Drawing.Size(128, 28)
            Me.cboInvoiceFormat.TabIndex = 3
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(129, 126)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(73, 20)
            Me.Label3.TabIndex = 7
            Me.Label3.Text = "Formato:"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.txtFromNumber)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.txttoNumber)
            Me.GroupBox1.Controls.Add(Me.cboInvoiceFormat)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 3)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(387, 175)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.chkPrefijo)
            Me.GroupBox2.Controls.Add(Me.lblPrefijo)
            Me.GroupBox2.Controls.Add(Me.txtPefijo)
            Me.GroupBox2.Location = New System.Drawing.Point(4, 188)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.GroupBox2.Size = New System.Drawing.Size(386, 69)
            Me.GroupBox2.TabIndex = 6
            Me.GroupBox2.TabStop = False
            '
            'chkPrefijo
            '
            Me.chkPrefijo.AutoSize = True
            Me.chkPrefijo.Location = New System.Drawing.Point(254, 25)
            Me.chkPrefijo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.chkPrefijo.Name = "chkPrefijo"
            Me.chkPrefijo.Size = New System.Drawing.Size(106, 24)
            Me.chkPrefijo.TabIndex = 5
            Me.chkPrefijo.Text = "Sin Prefijo"
            Me.chkPrefijo.UseVisualStyleBackColor = True
            '
            'lblPrefijo
            '
            Me.lblPrefijo.AutoSize = True
            Me.lblPrefijo.Location = New System.Drawing.Point(56, 25)
            Me.lblPrefijo.Name = "lblPrefijo"
            Me.lblPrefijo.Size = New System.Drawing.Size(57, 20)
            Me.lblPrefijo.TabIndex = 3
            Me.lblPrefijo.Text = "Prefijo:"
            '
            'txtPefijo
            '
            Me.txtPefijo.Location = New System.Drawing.Point(116, 23)
            Me.txtPefijo.MaxLength = 4
            Me.txtPefijo.Name = "txtPefijo"
            Me.txtPefijo.Size = New System.Drawing.Size(68, 26)
            Me.txtPefijo.TabIndex = 4
            '
            'frmPrintInvoiceRange
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
            Me.ClientSize = New System.Drawing.Size(408, 331)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdCancel)
            Me.Controls.Add(Me.cmdok)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
            Me.Name = "frmPrintInvoiceRange"
            Me.ShowInTaskbar = False
            Me.Text = "Imprimir Rango de Facturas"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        'CJAramillo [EB] Se maneja variable para la habilitacion de cancelar
        Public EnableCancel As Boolean = True
        Public InitialNumber As String
        Public EndNumber As String
        Public Prefix As String
        Public Ok As Boolean
        Private dsFormts As DataSet

        Private Sub frmPrintInvoiceRange_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim odb As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Const INVOICEFORMAT As Integer = 1
            'Dim dsFormts As DataSet
            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            oparams = New Collection
            AddParameter("@travelagencybranchId", gintTravelAgencyBranchID, DbType.Int64)

            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.SPName = "sp_ListInvoiceFormats"
            If odb.ExecuteSP(oparams) Then
                dsFormts = odb.Dataset
                cboInvoiceFormat.DisplayMember = "FormatName"
                cboInvoiceFormat.ValueMember = "ReportName"
                cboInvoiceFormat.DataSource = dsFormts.Tables(0)
            End If

            Me.txtFromNumber.Text = Me.InitialNumber
            Me.txttoNumber.Text = Me.EndNumber
            Me.txtPefijo.Text = Me.Prefix
            'CJAramillo [EB] Se establece la propiedad de Enable
            Me.cmdCancel.Enabled = EnableCancel

            'cristhianjr 27/06/2019  - Se ajusta para que no puedan chequear la opcion de sin prefijo
            'If txtFromNumber.ReadOnly Or Not txtFromNumber.Enabled Then
            If String.IsNullOrEmpty(Prefix) Then
                chkPrefijo.Checked = True
            Else
                chkPrefijo.Checked = False
            End If

            If Not EnableCancel Then
                chkPrefijo.Enabled = False
                txtPefijo.Enabled = False
            End If

        End Sub
        Public Sub Init()
            Dim odb As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Const INVOICEFORMAT As Integer = 1
            'Dim dsFormts As DataSet
            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            oparams = New Collection
            AddParameter("@travelagencybranchId", gintTravelAgencyBranchID, DbType.Int64)

            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.SPName = "sp_ListInvoiceFormats"
            If odb.ExecuteSP(oparams) Then
                dsFormts = odb.Dataset
                cboInvoiceFormat.DisplayMember = "FormatName"
                cboInvoiceFormat.ValueMember = "ReportName"
                cboInvoiceFormat.DataSource = dsFormts.Tables(0)
            End If

            Me.txtFromNumber.Text = Me.InitialNumber
            Me.txttoNumber.Text = Me.EndNumber
            Me.txtPefijo.Text = Me.Prefix
            'CJAramillo [EB] Se establece la propiedad de Enable
            Me.cmdCancel.Enabled = EnableCancel

            If Len(txtFromNumber.Text) > 0 And Len(txttoNumber.Text) > 0 And ((Len(txtPefijo.Text) > 0) Or (chkPrefijo.Checked = True)) Then
                InitialNumber = txtFromNumber.Text
                EndNumber = txttoNumber.Text
                Report = cboInvoiceFormat.SelectedValue

                If (chkPrefijo.Checked = True) Then
                    Prefix = ""
                Else
                    Prefix = txtPefijo.Text
                End If
                Dim workRow() As DataRow

                ' ESTE ES EL REAL
                workRow = dsFormts.Tables(0).Select(CType("ReportName='" & cboInvoiceFormat.SelectedValue & "'", String))

                If IsDBNull(workRow(0).Item("sp")) Then
                    strSp = "sp_FacturaEstandar"
                Else
                    strSp = CType(workRow(0).Item("sp"), String)
                End If

                ' strSp = workRow(0).Item("sp")

                Me.Ok = True
                Me.Hide()
            Else
                MessageBox.Show("Todos los campos son obligatorios", "Impresion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If


        End Sub
        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oparams.Add(oParam)
        End Function

        Public Report As String
        Public strSp As String

        Public Property EjecutarAutomatico As Boolean
            Get
                Return blnEjecutarAutomatico
            End Get
            Set(value As Boolean)
                blnEjecutarAutomatico = value
            End Set
        End Property

        Private Sub cmdok_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdok.Click

            If Len(txtFromNumber.Text) > 0 And Len(txttoNumber.Text) > 0 And ((Len(txtPefijo.Text) > 0) Or (chkPrefijo.Checked = True)) Then
                InitialNumber = txtFromNumber.Text
                EndNumber = txttoNumber.Text
                Report = cboInvoiceFormat.SelectedValue

                If (chkPrefijo.Checked = True) Then
                    Prefix = ""
                Else
                    Prefix = txtPefijo.Text
                End If
                Dim workRow() As DataRow

                ' ESTE ES EL REAL
                workRow = dsFormts.Tables(0).Select(CType("ReportName='" & cboInvoiceFormat.SelectedValue & "'", String))

                If IsDBNull(workRow(0).Item("sp")) Then
                    strSp = "sp_FacturaEstandar"
                Else
                    strSp = CType(workRow(0).Item("sp"), String)
                End If

                ' strSp = workRow(0).Item("sp")

                Me.Ok = True
                Me.Hide()
            Else
                MessageBox.Show("Todos los campos son obligatorios", "Impresion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub


        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click

        End Sub

        Private Sub chkPrefijo_CheckedChanged(sender As Object, e As EventArgs) Handles chkPrefijo.CheckedChanged
            If chkPrefijo.Checked = True Then
                lblPrefijo.Enabled = False
                txtPefijo.Enabled = False
            Else
                lblPrefijo.Enabled = True
                txtPefijo.Enabled = True
            End If

        End Sub

        Private Sub frmPrintInvoiceRange_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
            If Not EnableCancel Then
                cmdok_Click(Nothing, Nothing)
            End If
        End Sub

        Private Sub frmPrintInvoiceRange_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
            If Not EnableCancel Then
                cmdok_Click(Nothing, Nothing)
            End If
        End Sub

        Private Sub frmPrintInvoiceRange_Shown(sender As Object, e As EventArgs) Handles Me.Shown
            If EjecutarAutomatico Then
                cmdok_Click(Nothing, Nothing)
            End If

        End Sub
    End Class

End Namespace
