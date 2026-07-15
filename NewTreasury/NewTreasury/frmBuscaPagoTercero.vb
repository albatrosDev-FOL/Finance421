Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace NewTreasury
    Public Class frmBuscaPagoTercero
        Inherits IntegraMenuUserC.IntegraForm

        Public dsEgreso As DataSet
        Public SearchOk As Boolean
        Public AccountingDocumentID As Integer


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
        Friend WithEvents txtBeneficiario As System.Windows.Forms.TextBox
        Friend WithEvents rdBeneficiario As System.Windows.Forms.RadioButton
        Friend WithEvents txtCheckNumber As System.Windows.Forms.TextBox
        Friend WithEvents rdCheckNumber As System.Windows.Forms.RadioButton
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
            Me.txtBeneficiario = New System.Windows.Forms.TextBox()
            Me.rdBeneficiario = New System.Windows.Forms.RadioButton()
            Me.txtCheckNumber = New System.Windows.Forms.TextBox()
            Me.rdCheckNumber = New System.Windows.Forms.RadioButton()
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
            Me.GroupBox1.Controls.Add(Me.txtBeneficiario)
            Me.GroupBox1.Controls.Add(Me.rdBeneficiario)
            Me.GroupBox1.Controls.Add(Me.txtCheckNumber)
            Me.GroupBox1.Controls.Add(Me.rdCheckNumber)
            Me.GroupBox1.Controls.Add(Me.rdNumber)
            Me.GroupBox1.Controls.Add(Me.rdRange)
            Me.GroupBox1.Controls.Add(Me.rdTen)
            Me.GroupBox1.Controls.Add(Me.dtpInitialDate)
            Me.GroupBox1.Controls.Add(Me.lblFrom)
            Me.GroupBox1.Controls.Add(Me.dtpFinalDate)
            Me.GroupBox1.Controls.Add(Me.lblHasta)
            Me.GroupBox1.Controls.Add(Me.txtN)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 0)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(588, 263)
            Me.GroupBox1.TabIndex = 1
            Me.GroupBox1.TabStop = False
            '
            'txtBeneficiario
            '
            Me.txtBeneficiario.Location = New System.Drawing.Point(294, 222)
            Me.txtBeneficiario.Name = "txtBeneficiario"
            Me.txtBeneficiario.Size = New System.Drawing.Size(273, 22)
            Me.txtBeneficiario.TabIndex = 11
            Me.txtBeneficiario.Visible = False
            '
            'rdBeneficiario
            '
            Me.rdBeneficiario.Location = New System.Drawing.Point(23, 220)
            Me.rdBeneficiario.Name = "rdBeneficiario"
            Me.rdBeneficiario.Size = New System.Drawing.Size(265, 27)
            Me.rdBeneficiario.TabIndex = 10
            Me.rdBeneficiario.Text = "Beneficiario"
            '
            'txtCheckNumber
            '
            Me.txtCheckNumber.Location = New System.Drawing.Point(294, 174)
            Me.txtCheckNumber.Name = "txtCheckNumber"
            Me.txtCheckNumber.Size = New System.Drawing.Size(116, 22)
            Me.txtCheckNumber.TabIndex = 9
            Me.txtCheckNumber.Visible = False
            '
            'rdCheckNumber
            '
            Me.rdCheckNumber.Location = New System.Drawing.Point(23, 172)
            Me.rdCheckNumber.Name = "rdCheckNumber"
            Me.rdCheckNumber.Size = New System.Drawing.Size(265, 27)
            Me.rdCheckNumber.TabIndex = 8
            Me.rdCheckNumber.Text = "Numero de Cheque "
            '
            'rdNumber
            '
            Me.rdNumber.Location = New System.Drawing.Point(23, 128)
            Me.rdNumber.Name = "rdNumber"
            Me.rdNumber.Size = New System.Drawing.Size(265, 27)
            Me.rdNumber.TabIndex = 5
            Me.rdNumber.Text = "Número del Egreso"
            '
            'rdRange
            '
            Me.rdRange.Location = New System.Drawing.Point(23, 78)
            Me.rdRange.Name = "rdRange"
            Me.rdRange.Size = New System.Drawing.Size(265, 28)
            Me.rdRange.TabIndex = 4
            Me.rdRange.Text = "Un rango de Fecha"
            '
            'rdTen
            '
            Me.rdTen.Checked = True
            Me.rdTen.Location = New System.Drawing.Point(23, 31)
            Me.rdTen.Name = "rdTen"
            Me.rdTen.Size = New System.Drawing.Size(245, 28)
            Me.rdTen.TabIndex = 3
            Me.rdTen.TabStop = True
            Me.rdTen.Text = "Ultimos 10"
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(294, 77)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(119, 22)
            Me.dtpInitialDate.TabIndex = 3
            Me.dtpInitialDate.Visible = False
            '
            'lblFrom
            '
            Me.lblFrom.AutoSize = True
            Me.lblFrom.Location = New System.Drawing.Point(291, 57)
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
            Me.dtpFinalDate.Location = New System.Drawing.Point(448, 77)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(119, 22)
            Me.dtpFinalDate.TabIndex = 4
            Me.dtpFinalDate.Visible = False
            '
            'lblHasta
            '
            Me.lblHasta.AutoSize = True
            Me.lblHasta.Location = New System.Drawing.Point(445, 57)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(49, 17)
            Me.lblHasta.TabIndex = 5
            Me.lblHasta.Text = "Hasta:"
            Me.lblHasta.Visible = False
            '
            'txtN
            '
            Me.txtN.Location = New System.Drawing.Point(294, 130)
            Me.txtN.Name = "txtN"
            Me.txtN.Size = New System.Drawing.Size(116, 22)
            Me.txtN.TabIndex = 7
            Me.txtN.Visible = False
            '
            'btnCancel
            '
            Me.btnCancel.Location = New System.Drawing.Point(500, 279)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(90, 26)
            Me.btnCancel.TabIndex = 4
            Me.btnCancel.Text = "Cancelar"
            '
            'btnSearch
            '
            Me.btnSearch.Location = New System.Drawing.Point(404, 279)
            Me.btnSearch.Name = "btnSearch"
            Me.btnSearch.Size = New System.Drawing.Size(90, 26)
            Me.btnSearch.TabIndex = 3
            Me.btnSearch.Text = "Aceptar"
            '
            'frmBuscaPagoTercero
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(604, 317)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.btnSearch)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmBuscaPagoTercero"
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

            ElseIf Me.rdNumber.Checked Then

                objCxP.Busqueda = 3
                objCxP.DocumentNumber = Me.txtN.Text

            ElseIf Me.rdCheckNumber.Checked Then

                objCxP.Busqueda = 4
                objCxP.CheckNumber = Me.txtCheckNumber.Text

            Else    ' beneficiario

                objCxP.Busqueda = 5
                objCxP.Beneficiario = Me.txtBeneficiario.Text

            End If

            Try

                objCxP.Search()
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

        Private Sub rdCheckNumber_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdCheckNumber.CheckedChanged

            If Me.rdCheckNumber.Checked Then
                Me.txtCheckNumber.Visible = True
            Else
                Me.txtCheckNumber.Visible = False
            End If

        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            Me.Close()
        End Sub

        Private Sub rdBeneficiario_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdBeneficiario.CheckedChanged

            If Me.rdBeneficiario.Checked Then
                Me.txtBeneficiario.Visible = True
            Else
                Me.txtBeneficiario.Visible = False
            End If

        End Sub

    End Class

End Namespace











