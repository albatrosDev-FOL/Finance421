Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmSearchTransfer
        Inherits IntegraMenuUserC.IntegraForm
        Dim oTransfer As New Treasury.clsBankingTransfer
        Private mdsTransfer As DataSet
        Dim bosearch As Boolean
        Private intOrigen As Integer


        Public Property Origen As Integer
            Get
                Return intOrigen
            End Get
            Set(ByVal Value As Integer)
                intOrigen = Value
            End Set
        End Property


        Public Property SearchOk() As Boolean
            Get
                Return bosearch
            End Get
            Set(ByVal Value As Boolean)
                bosearch = Value
            End Set
        End Property
        Public Property dsTransfer() As DataSet
            Get
                Return mdsTransfer
            End Get
            Set(ByVal Value As DataSet)
                mdsTransfer = Value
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
        Friend WithEvents txtTransferNumber As System.Windows.Forms.TextBox
        Friend WithEvents lblTransferNumber As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.dpRangeInitial = New System.Windows.Forms.DateTimePicker()
            Me.dpRangeFinally = New System.Windows.Forms.DateTimePicker()
            Me.grTypesSearch = New System.Windows.Forms.GroupBox()
            Me.rdNumberNote = New System.Windows.Forms.RadioButton()
            Me.rdRangeNote = New System.Windows.Forms.RadioButton()
            Me.rdTenNotes = New System.Windows.Forms.RadioButton()
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.lblTransferNumber = New IntegraMenuUserC.uscLabel()
            Me.txtTransferNumber = New System.Windows.Forms.TextBox()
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
            Me.dpRangeInitial.Location = New System.Drawing.Point(74, 59)
            Me.dpRangeInitial.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.dpRangeInitial.Name = "dpRangeInitial"
            Me.dpRangeInitial.Size = New System.Drawing.Size(80, 20)
            Me.dpRangeInitial.TabIndex = 0
            Me.dpRangeInitial.Visible = False
            '
            'dpRangeFinally
            '
            Me.dpRangeFinally.CustomFormat = "dd/MM/yyyy"
            Me.dpRangeFinally.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dpRangeFinally.Location = New System.Drawing.Point(190, 59)
            Me.dpRangeFinally.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.dpRangeFinally.Name = "dpRangeFinally"
            Me.dpRangeFinally.Size = New System.Drawing.Size(80, 20)
            Me.dpRangeFinally.TabIndex = 1
            Me.dpRangeFinally.Visible = False
            '
            'grTypesSearch
            '
            Me.grTypesSearch.Controls.Add(Me.rdNumberNote)
            Me.grTypesSearch.Controls.Add(Me.rdRangeNote)
            Me.grTypesSearch.Controls.Add(Me.rdTenNotes)
            Me.grTypesSearch.Location = New System.Drawing.Point(1, 0)
            Me.grTypesSearch.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grTypesSearch.Name = "grTypesSearch"
            Me.grTypesSearch.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.grTypesSearch.Size = New System.Drawing.Size(615, 48)
            Me.grTypesSearch.TabIndex = 2
            Me.grTypesSearch.TabStop = False
            '
            'rdNumberNote
            '
            Me.rdNumberNote.Location = New System.Drawing.Point(410, 14)
            Me.rdNumberNote.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.rdNumberNote.Name = "rdNumberNote"
            Me.rdNumberNote.Size = New System.Drawing.Size(201, 29)
            Me.rdNumberNote.TabIndex = 2
            Me.rdNumberNote.Text = "Numero de Transferencia"
            '
            'rdRangeNote
            '
            Me.rdRangeNote.Location = New System.Drawing.Point(197, 15)
            Me.rdRangeNote.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.rdRangeNote.Name = "rdRangeNote"
            Me.rdRangeNote.Size = New System.Drawing.Size(202, 28)
            Me.rdRangeNote.TabIndex = 1
            Me.rdRangeNote.Text = "Un rango de Fecha"
            '
            'rdTenNotes
            '
            Me.rdTenNotes.Location = New System.Drawing.Point(25, 15)
            Me.rdTenNotes.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.rdTenNotes.Name = "rdTenNotes"
            Me.rdTenNotes.Size = New System.Drawing.Size(124, 28)
            Me.rdTenNotes.TabIndex = 0
            Me.rdTenNotes.Text = "Ultimas 10 "
            '
            'lblHasta
            '
            Me.lblHasta.Location = New System.Drawing.Point(154, 59)
            Me.lblHasta.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(36, 22)
            Me.lblHasta.TabIndex = 3
            Me.lblHasta.Text = "Hasta:"
            Me.lblHasta.Visible = False
            '
            'lblTransferNumber
            '
            Me.lblTransferNumber.Location = New System.Drawing.Point(9, 59)
            Me.lblTransferNumber.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblTransferNumber.Name = "lblTransferNumber"
            Me.lblTransferNumber.Size = New System.Drawing.Size(122, 22)
            Me.lblTransferNumber.TabIndex = 3
            Me.lblTransferNumber.Text = "Transferencia Número :"
            Me.lblTransferNumber.Visible = False
            '
            'txtTransferNumber
            '
            Me.txtTransferNumber.Location = New System.Drawing.Point(125, 59)
            Me.txtTransferNumber.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtTransferNumber.Name = "txtTransferNumber"
            Me.txtTransferNumber.Size = New System.Drawing.Size(73, 20)
            Me.txtTransferNumber.TabIndex = 4
            Me.txtTransferNumber.Visible = False
            '
            'btnConfirmar
            '
            Me.btnConfirmar.Location = New System.Drawing.Point(481, 55)
            Me.btnConfirmar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.btnConfirmar.Name = "btnConfirmar"
            Me.btnConfirmar.Size = New System.Drawing.Size(64, 22)
            Me.btnConfirmar.TabIndex = 5
            Me.btnConfirmar.Text = "Aceptar"
            '
            'lblDesde
            '
            Me.lblDesde.Location = New System.Drawing.Point(16, 59)
            Me.lblDesde.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblDesde.Name = "lblDesde"
            Me.lblDesde.Size = New System.Drawing.Size(43, 22)
            Me.lblDesde.TabIndex = 6
            Me.lblDesde.Text = "Desde:"
            Me.lblDesde.Visible = False
            '
            'btnCancela
            '
            Me.btnCancela.Location = New System.Drawing.Point(551, 55)
            Me.btnCancela.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.btnCancela.Name = "btnCancela"
            Me.btnCancela.Size = New System.Drawing.Size(65, 22)
            Me.btnCancela.TabIndex = 7
            Me.btnCancela.Text = "Cancelar"
            '
            'frmSearchTransfer
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(627, 97)
            Me.Controls.Add(Me.btnCancela)
            Me.Controls.Add(Me.lblDesde)
            Me.Controls.Add(Me.btnConfirmar)
            Me.Controls.Add(Me.txtTransferNumber)
            Me.Controls.Add(Me.lblHasta)
            Me.Controls.Add(Me.grTypesSearch)
            Me.Controls.Add(Me.dpRangeFinally)
            Me.Controls.Add(Me.dpRangeInitial)
            Me.Controls.Add(Me.lblTransferNumber)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmSearchTransfer"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Listar Transferencias"
            Me.grTypesSearch.ResumeLayout(False)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private Sub rdTenNotes_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdTenNotes.CheckedChanged
            grTypesSearch.Tag = 1
            lblTransferNumber.Visible = False
            txtTransferNumber.Visible = False
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            lblDesde.Visible = False
            lblHasta.Visible = False
        End Sub

        Private Sub rdRangeNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdRangeNote.CheckedChanged
            grTypesSearch.Tag = 2
            lblDesde.Visible = True
            lblHasta.Visible = True
            lblTransferNumber.Visible = False
            txtTransferNumber.Visible = False
            dpRangeInitial.Visible = True
            dpRangeFinally.Visible = True
            dpRangeInitial.Focus()
        End Sub

        Private Sub rdNumberNote_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdNumberNote.CheckedChanged
            grTypesSearch.Tag = 3
            lblTransferNumber.Visible = True
            txtTransferNumber.Visible = True
            dpRangeInitial.Visible = False
            dpRangeFinally.Visible = False
            lblDesde.Visible = False
            lblHasta.Visible = False
            txtTransferNumber.Focus()
        End Sub

        Public Sub btnConfirmar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirmar.Click

            If Origen = 0 Then

                oTransfer = New Treasury.clsBankingTransfer
                oTransfer.UdlFileName = gstrBackOfficeUDLName
                oTransfer.TravelAgencyBranchID = gintTravelAgencyBranchID

                Dim dateIn As Date
                Dim dateFi As Date

                Select Case grTypesSearch.Tag
                    Case 1 ' Ultimas 10 Trasnferencias
                        Me.dsTransfer = oTransfer.List(True)
                        Me.SearchOk = True

                    Case 2 '' Por rango de Fecha
                        dateIn = dpRangeInitial.Value
                        dateFi = dpRangeFinally.Value

                        oTransfer.TransferDate = dateIn
                        oTransfer.DateFinal = dateFi

                        If dpRangeFinally.Value < dpRangeInitial.Value Then
                            MessageBox.Show("Fecha final menor que fecha Inicial", "Transferencias", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Me.SearchOk = False
                        End If
                        Me.dsTransfer = oTransfer.List(dpRangeInitial.Value, dpRangeFinally.Value)

                        If dsTransfer.Tables(0).Rows.Count = 0 Then
                            MessageBox.Show("No hay información entre ese rango de fecha", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Me.SearchOk = False
                        Else
                            Me.SearchOk = True
                        End If

                    Case 3 '' Por Numero de Transferencia

                        oTransfer.TransferNumber = txtTransferNumber.Text
                        Me.dsTransfer = oTransfer.List(False)

                        If dsTransfer.Tables(0).Rows.Count = 0 Then
                            MessageBox.Show("No existe numero de Transferencia", "Transferencias", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Me.SearchOk = False
                        Else
                            Me.SearchOk = True
                        End If
                    Case Else
                        MessageBox.Show("No ha seleccionado Ningún Criterio de busqueda", "Transferencias", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.SearchOk = False
                End Select

                Call ValidateSearch(Me.dsTransfer)
                Me.Close()


            Else

                Dim objTransferTC As New Treasury.Treasury.TransferTC
                objTransferTC.udlFile = gstrBackOfficeUDLName


                Select Case grTypesSearch.Tag

                    Case 1 ' Ultimas 10 Trasnferencias
                        objTransferTC.Tipo = 1

                    Case 2 '' Por rango de Fecha

                        If dpRangeFinally.Value < dpRangeInitial.Value Then
                            MessageBox.Show("Fecha final menor que fecha Inicial", "Transferencias", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Return
                        Else
                            objTransferTC.Tipo = 2
                        End If

                    Case 3 '' Por Numero de Transferencia

                        objTransferTC.Tipo = 3

                End Select

                objTransferTC.FechaDesde = dpRangeInitial.Value
                objTransferTC.FechaHasta = dpRangeFinally.Value
                objTransferTC.Document = txtTransferNumber.Text
                objTransferTC.Busca()
                Me.SearchOk = True
                Me.dsTransfer = objTransferTC.dsData
                Me.Close()

            End If




        End Sub

        Private Sub btnCancela_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancela.Click
            Me.SearchOk = False
            Me.Hide()
        End Sub

        Private Sub SearchTransfer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
