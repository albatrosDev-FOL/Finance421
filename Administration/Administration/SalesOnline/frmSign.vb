Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports SalesOnline.clsOnline
Namespace Administration
    Public Class frmSign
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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txbSign As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents chkOffice As System.Windows.Forms.CheckedListBox
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents errObligatorios As System.Windows.Forms.ErrorProvider

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txbSign = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.chkOffice = New System.Windows.Forms.CheckedListBox()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.errObligatorios = New System.Windows.Forms.ErrorProvider(Me.components)
            CType(Me.errObligatorios, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(14, 18)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(43, 17)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Firma"
            '
            'txbSign
            '
            Me.txbSign.Location = New System.Drawing.Point(164, 10)
            Me.txbSign.MaxLength = 10
            Me.txbSign.Name = "txbSign"
            Me.txbSign.Size = New System.Drawing.Size(191, 22)
            Me.txbSign.TabIndex = 1
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(14, 69)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(127, 17)
            Me.Label2.TabIndex = 2
            Me.Label2.Text = "OfficeID Asociados"
            '
            'chkOffice
            '
            Me.chkOffice.FormattingEnabled = True
            Me.chkOffice.Location = New System.Drawing.Point(164, 47)
            Me.chkOffice.Name = "chkOffice"
            Me.chkOffice.Size = New System.Drawing.Size(191, 55)
            Me.chkOffice.TabIndex = 3
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(265, 140)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(90, 26)
            Me.btnAceptar.TabIndex = 4
            Me.btnAceptar.Text = "Agregar"
            Me.btnAceptar.UseVisualStyleBackColor = True
            '
            'errObligatorios
            '
            Me.errObligatorios.ContainerControl = Me
            '
            'frmSign
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(378, 187)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.chkOffice)
            Me.Controls.Add(Me.Label2)
            Me.Controls.Add(Me.txbSign)
            Me.Controls.Add(Me.Label1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSign"
            Me.Text = "Agregar Firma"
            CType(Me.errObligatorios, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

#Region "Variables"
        Private mdsCustomer As DataSet
#End Region

#Region "Properties"
        Public ReadOnly Property dsCustomer() As DataSet
            Get
                Return mdsCustomer
            End Get
        End Property

#End Region

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            mdsCustomer = Nothing
            Me.Close()
        End Sub

        Private Sub frmSign1_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
            LoadOfficeId()
            If chkOffice.Items.Count > 0 Then

            Else
                MessageBox.Show("No existen OfficeID para asociar con la nueva firma", "Error Creación Firmas", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2)
                chkOffice.Enabled = False
                Me.Close()
            End If
        End Sub

        Private Sub LoadOfficeId()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsOfficeID As DataSet

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "SP_LoadOfficeID"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            Try

                If objDb.ExecuteSP() Then
                    dsOfficeID = objDb.Dataset
                    chkOffice.DataSource = dsOfficeID.Tables(0)
                    chkOffice.DisplayMember = "OfficeID"
                    chkOffice.ValueMember = "OfficeID"
                    chkOffice.SelectedIndex = -1

                    dsOfficeID = Nothing
                    objDb = Nothing
                End If
            Catch ex As Exception
            End Try

        End Sub

        Private Sub btnAceptar_Click(sender As System.Object, e As System.EventArgs) Handles btnAceptar.Click

            If Me.txbSign.Text = "" Then
                Me.errObligatorios.SetError(Me.txbSign, "Debe digitar una Firma")
                Return
            End If
            If chkOffice.CheckedItems.Count = 0 Then
                Me.errObligatorios.SetError(Me.chkOffice, "Debe seleccionar mínimo un OfficeID")
                Return
            End If

            Dim oOfficeID As New clsOnline
            oOfficeID.UdlFileName = gstrBackOfficeUDLName
            oOfficeID.TravelAgencyBranchId = gintTravelAgencyBranchID
            Dim index As Integer

            For index = 0 To (chkOffice.CheckedItems.Count - 1)
                oOfficeID.SaveSign(txbSign.Text)
                Dim dr As DataRowView = _
                DirectCast(chkOffice.CheckedItems(index), DataRowView)
                oOfficeID.SaveOfficeIdSign(dr.Item("OfficeID").ToString, txbSign.Text)
                Dim A As String = chkOffice.GetItemText(index)

                Dim objAuditoria As LogAuditoria.clsLog
                objAuditoria = New LogAuditoria.clsLog
                objAuditoria.DocumentValue = "Agregada Asociación OfficeID: " & dr.Item("OfficeID").ToString & "--- Firma: " & txbSign.Text
                objAuditoria.TypeCode = 251
                objAuditoria.User = gstrUsuario
                objAuditoria.UdlFileName = gstrBackOfficeUDLName
                objAuditoria.Save()

            Next



            MessageBox.Show("Proceso Finalizado", "Firmas", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()
        End Sub
    End Class

End Namespace
