Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmSearchConsigment
        Inherits IntegraMenuUserC.IntegraForm
        Dim oConsigment As New Treasury.clsConsigment
        Private mdsConsigment As DataSet
        Dim bosearch As Boolean

        Public Property SearchOk() As Boolean
            Get
                Return bosearch
            End Get
            Set(ByVal Value As Boolean)
                bosearch = Value
            End Set
        End Property
        Public Property dsConsigment() As DataSet
            Get
                Return mdsConsigment
            End Get
            Set(ByVal Value As DataSet)
                mdsConsigment = Value
            End Set
        End Property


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
        Friend WithEvents rdNumberNote As System.Windows.Forms.RadioButton
        Friend WithEvents rdRangeNote As System.Windows.Forms.RadioButton
        Friend WithEvents rdTenNotes As System.Windows.Forms.RadioButton
        Friend WithEvents dpRangeInitial As System.Windows.Forms.DateTimePicker
        Friend WithEvents dpRangeFinally As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblHasta As System.Windows.Forms.Label
        Friend WithEvents btnConfirmar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblDesde As System.Windows.Forms.Label
        Friend WithEvents grTypesSearch As System.Windows.Forms.GroupBox
        Friend WithEvents btnCancela As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblConsigmentNumber As System.Windows.Forms.Label
        Friend WithEvents txtConsigmentNumber As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.dpRangeInitial = New System.Windows.Forms.DateTimePicker()
            Me.dpRangeFinally = New System.Windows.Forms.DateTimePicker()
            Me.grTypesSearch = New System.Windows.Forms.GroupBox()
            Me.rdNumberNote = New System.Windows.Forms.RadioButton()
            Me.rdRangeNote = New System.Windows.Forms.RadioButton()
            Me.rdTenNotes = New System.Windows.Forms.RadioButton()
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.lblConsigmentNumber = New IntegraMenuUserC.uscLabel()
            Me.txtConsigmentNumber = New System.Windows.Forms.TextBox()
            Me.btnConfirmar = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblDesde = New IntegraMenuUserC.uscLabel()
            Me.btnCancela = New IntegraMenuUserC.uscIntegraBoton()
            Me.grTypesSearch.SuspendLayout()
            Me.SuspendLayout()
            '
            'dpRangeInitial
            '
            Me.dpRangeInitial.CustomFormat = "dd/MM/yyyy"
            Me.dpRangeInitial.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dpRangeInitial.Location = New System.Drawing.Point(77, 61)
            Me.dpRangeInitial.Name = "dpRangeInitial"
            Me.dpRangeInitial.Size = New System.Drawing.Size(105, 22)
            Me.dpRangeInitial.TabIndex = 0
            Me.dpRangeInitial.Visible = False
            '
            'dpRangeFinally
            '
            Me.dpRangeFinally.CustomFormat = "dd/MM/yyyy"
            Me.dpRangeFinally.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dpRangeFinally.Location = New System.Drawing.Point(230, 61)
            Me.dpRangeFinally.Name = "dpRangeFinally"
            Me.dpRangeFinally.Size = New System.Drawing.Size(106, 22)
            Me.dpRangeFinally.TabIndex = 1
            Me.dpRangeFinally.Visible = False
            '
            'grTypesSearch
            '
            Me.grTypesSearch.Controls.Add(Me.rdNumberNote)
            Me.grTypesSearch.Controls.Add(Me.rdRangeNote)
            Me.grTypesSearch.Controls.Add(Me.rdTenNotes)
            Me.grTypesSearch.Location = New System.Drawing.Point(4, 1)
            Me.grTypesSearch.Name = "grTypesSearch"
            Me.grTypesSearch.Size = New System.Drawing.Size(524, 46)
            Me.grTypesSearch.TabIndex = 2
            Me.grTypesSearch.TabStop = False
            '
            'rdNumberNote
            '
            Me.rdNumberNote.Location = New System.Drawing.Point(298, 18)
            Me.rdNumberNote.Name = "rdNumberNote"
            Me.rdNumberNote.Size = New System.Drawing.Size(182, 19)
            Me.rdNumberNote.TabIndex = 2
            Me.rdNumberNote.Text = "Numero de Consignación"
            '
            'rdRangeNote
            '
            Me.rdRangeNote.Location = New System.Drawing.Point(134, 18)
            Me.rdRangeNote.Name = "rdRangeNote"
            Me.rdRangeNote.Size = New System.Drawing.Size(154, 19)
            Me.rdRangeNote.TabIndex = 1
            Me.rdRangeNote.Text = "Un rango de Fecha"
            '
            'rdTenNotes
            '
            Me.rdTenNotes.Location = New System.Drawing.Point(19, 18)
            Me.rdTenNotes.Name = "rdTenNotes"
            Me.rdTenNotes.Size = New System.Drawing.Size(96, 19)
            Me.rdTenNotes.TabIndex = 0
            Me.rdTenNotes.Text = "Ultimas 10 "
            '
            'lblHasta
            '
            Me.lblHasta.Location = New System.Drawing.Point(182, 61)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(48, 27)
            Me.lblHasta.TabIndex = 3
            Me.lblHasta.Text = "Hasta:"
            Me.lblHasta.Visible = False
            '
            'lblConsigmentNumber
            '
            Me.lblConsigmentNumber.Location = New System.Drawing.Point(10, 61)
            Me.lblConsigmentNumber.Name = "lblConsigmentNumber"
            Me.lblConsigmentNumber.Size = New System.Drawing.Size(163, 27)
            Me.lblConsigmentNumber.TabIndex = 3
            Me.lblConsigmentNumber.Text = "Consignación Número :"
            Me.lblConsigmentNumber.Visible = False
            '
            'txtConsigmentNumber
            '
            Me.txtConsigmentNumber.Location = New System.Drawing.Point(144, 61)
            Me.txtConsigmentNumber.Name = "txtConsigmentNumber"
            Me.txtConsigmentNumber.Size = New System.Drawing.Size(96, 22)
            Me.txtConsigmentNumber.TabIndex = 4
            Me.txtConsigmentNumber.Visible = False
            '
            'btnConfirmar
            '
            Me.btnConfirmar.Location = New System.Drawing.Point(348, 59)
            Me.btnConfirmar.Name = "btnConfirmar"
            Me.btnConfirmar.Size = New System.Drawing.Size(86, 26)
            Me.btnConfirmar.TabIndex = 5
            Me.btnConfirmar.Text = "Aceptar"
            '
            'lblDesde
            '
            Me.lblDesde.Location = New System.Drawing.Point(19, 61)
            Me.lblDesde.Name = "lblDesde"
            Me.lblDesde.Size = New System.Drawing.Size(48, 27)
            Me.lblDesde.TabIndex = 6
            Me.lblDesde.Text = "Desde:"
            Me.lblDesde.Visible = False
            '
            'btnCancela
            '
            Me.btnCancela.Location = New System.Drawing.Point(442, 59)
            Me.btnCancela.Name = "btnCancela"
            Me.btnCancela.Size = New System.Drawing.Size(86, 26)
            Me.btnCancela.TabIndex = 7
            Me.btnCancela.Text = "Cancelar"
            '
            'frmSearchConsigment
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(543, 110)
            Me.Controls.Add(Me.btnCancela)
            Me.Controls.Add(Me.lblDesde)
            Me.Controls.Add(Me.btnConfirmar)
            Me.Controls.Add(Me.txtConsigmentNumber)
            Me.Controls.Add(Me.lblHasta)
            Me.Controls.Add(Me.grTypesSearch)
            Me.Controls.Add(Me.dpRangeFinally)
            Me.Controls.Add(Me.dpRangeInitial)
            Me.Controls.Add(Me.lblConsigmentNumber)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSearchConsigment"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Listar Transferencias"
            Me.grTypesSearch.ResumeLayout(False)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private Sub rdTenNotes_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdTenNotes.CheckedChanged
            grTypesSearch.Tag = 1
            lblConsigmentNumber.Visible = False
            txtConsigmentNumber.Visible = False
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            lblDesde.Visible = False
            lblHasta.Visible = False
        End Sub

        Private Sub rdRangeNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdRangeNote.CheckedChanged
            grTypesSearch.Tag = 2
            lblDesde.Visible = True
            lblHasta.Visible = True
            lblConsigmentNumber.Visible = False
            txtConsigmentNumber.Visible = False
            dpRangeInitial.Visible = True
            dpRangeFinally.Visible = True
            dpRangeInitial.Focus()
        End Sub

        Private Sub rdNumberNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdNumberNote.CheckedChanged
            grTypesSearch.Tag = 3
            lblConsigmentNumber.Visible = True
            txtConsigmentNumber.Visible = True
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            lblDesde.Visible = False
            lblHasta.Visible = False
            txtConsigmentNumber.Focus()
        End Sub

        Private Sub btnConfirmar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirmar.Click

            oConsigment = New Treasury.clsConsigment
            oConsigment.UdlFileName = gstrBackOfficeUDLName
            oConsigment.TravelAgencyBranchID = gintTravelAgencyBranchID

            Dim dateIn As Date
            Dim dateFi As Date

            Select Case grTypesSearch.Tag
                Case 1 ' Ultimas 10 Consignaciones
                    Me.dsConsigment = oConsigment.List(True)
                    Me.SearchOk = True

                Case 2 '' Por rango de Fecha
                    dateIn = dpRangeInitial.Value
                    dateFi = dpRangeFinally.Value

                    oConsigment.ConsigmentDate = dateIn
                    oConsigment.DateFinal = dateFi

                    If dpRangeFinally.Value < dpRangeInitial.Value Then
                        MessageBox.Show("Fecha final menor que fecha Inicial", "Consignaciones", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    End If
                    Me.dsConsigment = oConsigment.List(dpRangeInitial.Value, dpRangeFinally.Value)

                    If dsConsigment.Tables(0).Rows.Count = 0 Then
                        MessageBox.Show("No hay información entre ese rango de fecha", "Consignaciones", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    Else
                        Me.SearchOk = True
                    End If

                Case 3 '' Por Numero de Consignacion

                    oConsigment.DocumentNumber = txtConsigmentNumber.Text
                    Me.dsConsigment = oConsigment.List(False)

                    If dsConsigment.Tables(0).Rows.Count = 0 Then
                        MessageBox.Show("No existe numero de Consignación ", "Consignaciones", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                    Else
                        Me.SearchOk = True
                    End If
                Case Else
                    MessageBox.Show("No ha seleccionado Ningún Criterio de busqueda", "Consignaciones", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.SearchOk = False
            End Select

            Call ValidateSearch(Me.dsConsigment)
            Me.Close()
        End Sub

        Private Sub btnCancela_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancela.Click
            Me.SearchOk = False
            Me.Hide()
        End Sub

        Private Sub SearchConsigment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            rdTenNotes.Checked = True
        End Sub

        Private Function ValidateSearch(ByVal dsDS As DataSet) As Boolean
            If IsNothing(dsDS) = False Then
                If dsDS.Tables(0).Rows.Count = 0 Then
                    MsgBox("¡No se encontraron registros!")
                    Return False
                End If
            End If
            Return True
        End Function
    End Class

End Namespace
