Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class FrmPrintRCRange
        Inherits IntegraMenuUserC.IntegraForm
        Dim oparams As Collection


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
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtFromNumber As System.Windows.Forms.TextBox
        Friend WithEvents cmdCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txttoNumber As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtFromNumber = New System.Windows.Forms.TextBox()
            Me.txttoNumber = New System.Windows.Forms.TextBox()
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdok = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.txtFromNumber)
            Me.GroupBox1.Controls.Add(Me.txttoNumber)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 0)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox1.Size = New System.Drawing.Size(300, 67)
            Me.GroupBox1.TabIndex = 1
            Me.GroupBox1.TabStop = False
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(14, 42)
            Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(38, 13)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Hasta:"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(14, 15)
            Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(119, 13)
            Me.Label2.TabIndex = 2
            Me.Label2.Text = "Imprimir Recibos desde:"
            '
            'txtFromNumber
            '
            Me.txtFromNumber.Location = New System.Drawing.Point(181, 15)
            Me.txtFromNumber.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtFromNumber.MaxLength = 20
            Me.txtFromNumber.Name = "txtFromNumber"
            Me.txtFromNumber.Size = New System.Drawing.Size(102, 20)
            Me.txtFromNumber.TabIndex = 1
            '
            'txttoNumber
            '
            Me.txttoNumber.Location = New System.Drawing.Point(181, 39)
            Me.txttoNumber.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txttoNumber.MaxLength = 20
            Me.txttoNumber.Name = "txttoNumber"
            Me.txttoNumber.Size = New System.Drawing.Size(102, 20)
            Me.txttoNumber.TabIndex = 2
            '
            'cmdCancel
            '
            Me.cmdCancel.Location = New System.Drawing.Point(227, 73)
            Me.cmdCancel.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(73, 22)
            Me.cmdCancel.TabIndex = 5
            Me.cmdCancel.Text = "Cancelar"
            '
            'cmdok
            '
            Me.cmdok.Location = New System.Drawing.Point(156, 73)
            Me.cmdok.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdok.Name = "cmdok"
            Me.cmdok.Size = New System.Drawing.Size(68, 22)
            Me.cmdok.TabIndex = 4
            Me.cmdok.Text = "Aceptar"
            '
            'FrmPrintRCRange
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(313, 111)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdCancel)
            Me.Controls.Add(Me.cmdok)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.Name = "FrmPrintRCRange"
            Me.Text = "Imprimir Recibos de caja"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Public InitialNumber As String
        Public EndNumber As String
        Public Ok As Boolean
        Private dsFormts As DataSet

        Private Sub FrmPrintRCRange_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

                'Report = cboRCFormat.SelectedValue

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
    End Class
End Namespace



