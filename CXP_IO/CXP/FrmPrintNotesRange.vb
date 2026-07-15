Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace CXP_IO
    Public Class FrmPrintNotesRange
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
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtFromNumber = New System.Windows.Forms.TextBox()
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdok = New IntegraMenuUserC.uscIntegraBoton()
            Me.txttoNumber = New System.Windows.Forms.TextBox()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.txtFromNumber)
            Me.GroupBox1.Controls.Add(Me.cmdCancel)
            Me.GroupBox1.Controls.Add(Me.cmdok)
            Me.GroupBox1.Controls.Add(Me.txttoNumber)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 0)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(296, 133)
            Me.GroupBox1.TabIndex = 2
            Me.GroupBox1.TabStop = False
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(23, 52)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 18)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Hasta:"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(23, 22)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(140, 16)
            Me.Label2.TabIndex = 2
            Me.Label2.Text = "Imprimir Notas desde:"
            '
            'txtFromNumber
            '
            Me.txtFromNumber.Location = New System.Drawing.Point(170, 18)
            Me.txtFromNumber.MaxLength = 20
            Me.txtFromNumber.Name = "txtFromNumber"
            Me.txtFromNumber.Size = New System.Drawing.Size(116, 22)
            Me.txtFromNumber.TabIndex = 1
            '
            'cmdCancel
            '
            Me.cmdCancel.Location = New System.Drawing.Point(196, 99)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(90, 27)
            Me.cmdCancel.TabIndex = 5
            Me.cmdCancel.Text = "Cancelar"
            '
            'cmdok
            '
            Me.cmdok.Location = New System.Drawing.Point(98, 99)
            Me.cmdok.Name = "cmdok"
            Me.cmdok.Size = New System.Drawing.Size(90, 27)
            Me.cmdok.TabIndex = 4
            Me.cmdok.Text = "Aceptar"
            '
            'txttoNumber
            '
            Me.txttoNumber.Location = New System.Drawing.Point(170, 48)
            Me.txttoNumber.MaxLength = 20
            Me.txttoNumber.Name = "txttoNumber"
            Me.txttoNumber.Size = New System.Drawing.Size(116, 22)
            Me.txttoNumber.TabIndex = 2
            '
            'FrmPrintNotesRange
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(319, 160)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "FrmPrintNotesRange"
            Me.Text = "Imprimir Notas crédito / Débito"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Public InitialNumber As String
        Public EndNumber As String
        Public Ok As Boolean
        Private dsFormts As DataSet
        Dim oparams As Collection

        Private Sub FrmPrintNotesRange_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
