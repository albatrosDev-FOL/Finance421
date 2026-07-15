Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace NewTreasury
    Public Class frmBuscaNotaT
        Inherits IntegraMenuUserC.IntegraForm

        Public dsEgreso As DataSet
        Public SearchOk As Boolean
        Public AccountingDocumentID As Integer
        Public mintThirdID As Integer
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private objDatabase As DataBaseCompV2.clsDbOperation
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

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents rdNumber As System.Windows.Forms.RadioButton
        Friend WithEvents rdRange As System.Windows.Forms.RadioButton
        Friend WithEvents rdTen As System.Windows.Forms.RadioButton
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblFrom As System.Windows.Forms.Label
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblHasta As System.Windows.Forms.Label
        Friend WithEvents txtN As System.Windows.Forms.TextBox
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnSearch As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.rdNumber = New System.Windows.Forms.RadioButton()
            Me.rdRange = New System.Windows.Forms.RadioButton()
            Me.rdTen = New System.Windows.Forms.RadioButton()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.lblFrom = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.txtN = New System.Windows.Forms.TextBox()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.rdNumber)
            Me.GroupBox1.Controls.Add(Me.rdRange)
            Me.GroupBox1.Controls.Add(Me.rdTen)
            Me.GroupBox1.Controls.Add(Me.dtpInitialDate)
            Me.GroupBox1.Controls.Add(Me.lblFrom)
            Me.GroupBox1.Controls.Add(Me.dtpFinalDate)
            Me.GroupBox1.Controls.Add(Me.lblHasta)
            Me.GroupBox1.Controls.Add(Me.txtN)
            Me.GroupBox1.Location = New System.Drawing.Point(4, -1)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(600, 124)
            Me.GroupBox1.TabIndex = 1
            Me.GroupBox1.TabStop = False
            '
            'rdNumber
            '
            Me.rdNumber.Location = New System.Drawing.Point(19, 78)
            Me.rdNumber.Name = "rdNumber"
            Me.rdNumber.Size = New System.Drawing.Size(212, 28)
            Me.rdNumber.TabIndex = 5
            Me.rdNumber.Text = "Numero de Nota"
            '
            'rdRange
            '
            Me.rdRange.Location = New System.Drawing.Point(19, 46)
            Me.rdRange.Name = "rdRange"
            Me.rdRange.Size = New System.Drawing.Size(212, 28)
            Me.rdRange.TabIndex = 4
            Me.rdRange.Text = "Un rango de Fecha"
            '
            'rdTen
            '
            Me.rdTen.Checked = True
            Me.rdTen.Location = New System.Drawing.Point(19, 14)
            Me.rdTen.Name = "rdTen"
            Me.rdTen.Size = New System.Drawing.Size(212, 28)
            Me.rdTen.TabIndex = 3
            Me.rdTen.TabStop = True
            Me.rdTen.Text = "Ultimos 10"
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(255, 43)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(119, 22)
            Me.dtpInitialDate.TabIndex = 3
            Me.dtpInitialDate.Visible = False
            '
            'lblFrom
            '
            Me.lblFrom.AutoSize = True
            Me.lblFrom.Location = New System.Drawing.Point(251, 25)
            Me.lblFrom.Name = "lblFrom"
            Me.lblFrom.Size = New System.Drawing.Size(53, 17)
            Me.lblFrom.TabIndex = 6
            Me.lblFrom.Text = "Desde:"
            Me.lblFrom.Visible = False
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(418, 43)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(119, 22)
            Me.dtpFinalDate.TabIndex = 4
            Me.dtpFinalDate.Visible = False
            '
            'lblHasta
            '
            Me.lblHasta.AutoSize = True
            Me.lblHasta.Location = New System.Drawing.Point(414, 25)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(49, 17)
            Me.lblHasta.TabIndex = 5
            Me.lblHasta.Text = "Hasta:"
            Me.lblHasta.Visible = False
            '
            'txtN
            '
            Me.txtN.Location = New System.Drawing.Point(255, 80)
            Me.txtN.Name = "txtN"
            Me.txtN.Size = New System.Drawing.Size(115, 22)
            Me.txtN.TabIndex = 7
            Me.txtN.Visible = False
            '
            'btnCancel
            '
            Me.btnCancel.Location = New System.Drawing.Point(511, 145)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(90, 26)
            Me.btnCancel.TabIndex = 4
            Me.btnCancel.Text = "Cancelar"
            '
            'btnSearch
            '
            Me.btnSearch.Location = New System.Drawing.Point(414, 145)
            Me.btnSearch.Name = "btnSearch"
            Me.btnSearch.Size = New System.Drawing.Size(90, 26)
            Me.btnSearch.TabIndex = 3
            Me.btnSearch.Text = "Aceptar"
            '
            'frmBuscaNotaT
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(616, 183)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.btnSearch)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmBuscaNotaT"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Buscar"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click

            Dim objCxP As New Tesoreria.clsNewCxP1
            objCxP.udlFile = gstrBackOfficeUDLName
            objCxP.AgencyBranchID = gintTravelAgencyBranchID
            objCxP.AccountingDocumentID = Me.AccountingDocumentID

            If Me.rdTen.Checked Then

                objCxP.Busqueda = 1

            ElseIf Me.rdRange.Checked Then

                objCxP.Busqueda = 2
                objCxP.InitialDate = Me.dtpInitialDate.Value
                objCxP.FinalDate = Me.dtpFinalDate.Value

            Else

                objCxP.Busqueda = 3
                objCxP.DocumentNumber = Me.txtN.Text

            End If

            Try

                objCxP.SearchNotaT()
                dsEgreso = objCxP.Pagos
                Me.SearchOk = True
                Me.Close()

            Catch ex As Exception

                MsgBox("Error " & ex.Message)

            End Try

        End Sub

        Private Sub rdRange_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdRange.CheckedChanged

            If Me.rdRange.Checked Then
                Me.dtpInitialDate.Visible = True
                Me.dtpFinalDate.Visible = True
                Me.lblFrom.Visible = True
                Me.lblHasta.Visible = True
            Else
                Me.dtpInitialDate.Visible = False
                Me.dtpFinalDate.Visible = False
                Me.lblFrom.Visible = False
                Me.lblHasta.Visible = False
            End If

        End Sub

        Private Sub rdNumber_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdNumber.CheckedChanged

            If Me.rdNumber.Checked Then
                Me.txtN.Visible = True
            Else
                Me.txtN.Visible = False
            End If

        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            Me.Close()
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












