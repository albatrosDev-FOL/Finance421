Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmTreasuryConcepts
        Inherits IntegraMenuUserC.IntegraForm
        'Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents dtGridInvoice As System.Windows.Forms.DataGrid
        Friend WithEvents Button3 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents btnSelecInvoice As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ttipbtnSelecInvoice As System.Windows.Forms.ToolTip
        Friend WithEvents btnRemoveInvoice As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ttipbtnRemoveInvoice As System.Windows.Forms.ToolTip
        Friend WithEvents btnSaveNote As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtNumberInvoice As System.Windows.Forms.TextBox
        Friend WithEvents grbCustomerBills As System.Windows.Forms.GroupBox
        Friend WithEvents lblTotalBills As System.Windows.Forms.Label
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dtgInitialConcepts As System.Windows.Forms.DataGrid
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Me.dtGridInvoice = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.btnSaveNote = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnSelecInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnRemoveInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.dtgInitialConcepts = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Button3 = New IntegraMenuUserC.uscIntegraBoton()
            Me.ttipbtnSelecInvoice = New System.Windows.Forms.ToolTip(Me.components)
            Me.ttipbtnRemoveInvoice = New System.Windows.Forms.ToolTip(Me.components)
            Me.lblTotalBills = New IntegraMenuUserC.uscLabel()
            Me.txtNumberInvoice = New System.Windows.Forms.TextBox()
            Me.grbCustomerBills = New System.Windows.Forms.GroupBox()
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dtgInitialConcepts, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grbCustomerBills.SuspendLayout()
            Me.SuspendLayout()
            '
            'dtGridInvoice
            '
            Me.dtGridInvoice.CaptionText = "Coceptos Selecionados"
            Me.dtGridInvoice.DataMember = ""
            Me.dtGridInvoice.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtGridInvoice.Location = New System.Drawing.Point(341, 13)
            Me.dtGridInvoice.Name = "dtGridInvoice"
            Me.dtGridInvoice.ReadOnly = True
            Me.dtGridInvoice.Size = New System.Drawing.Size(305, 286)
            Me.dtGridInvoice.TabIndex = 7
            Me.dtGridInvoice.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.dtGridInvoice
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "ConceptID"
            Me.DataGridTextBoxColumn3.Width = 0
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Concepto"
            Me.DataGridTextBoxColumn4.Width = 115
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn5.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Aplicado"
            Me.DataGridTextBoxColumn5.Width = 90
            '
            'btnSaveNote
            '
            Me.btnSaveNote.Location = New System.Drawing.Point(432, 345)
            Me.btnSaveNote.Name = "btnSaveNote"
            Me.btnSaveNote.Size = New System.Drawing.Size(106, 27)
            Me.btnSaveNote.TabIndex = 8
            Me.btnSaveNote.Text = "Aceptar"
            '
            'btnSelecInvoice
            '
            Me.btnSelecInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnSelecInvoice.Location = New System.Drawing.Point(295, 114)
            Me.btnSelecInvoice.Name = "btnSelecInvoice"
            Me.btnSelecInvoice.Size = New System.Drawing.Size(39, 27)
            Me.btnSelecInvoice.TabIndex = 9
            Me.btnSelecInvoice.Text = ">"
            Me.ttipbtnSelecInvoice.SetToolTip(Me.btnSelecInvoice, "Seleccionar Factura")
            '
            'btnRemoveInvoice
            '
            Me.btnRemoveInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnRemoveInvoice.Location = New System.Drawing.Point(295, 148)
            Me.btnRemoveInvoice.Name = "btnRemoveInvoice"
            Me.btnRemoveInvoice.Size = New System.Drawing.Size(39, 26)
            Me.btnRemoveInvoice.TabIndex = 10
            Me.btnRemoveInvoice.Text = "<"
            Me.ttipbtnRemoveInvoice.SetToolTip(Me.btnRemoveInvoice, "Devolver Factura")
            '
            'dtgInitialConcepts
            '
            Me.dtgInitialConcepts.CaptionText = "Conceptos"
            Me.dtgInitialConcepts.DataMember = ""
            Me.dtgInitialConcepts.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgInitialConcepts.Location = New System.Drawing.Point(10, 13)
            Me.dtgInitialConcepts.Name = "dtgInitialConcepts"
            Me.dtgInitialConcepts.ReadOnly = True
            Me.dtgInitialConcepts.Size = New System.Drawing.Size(278, 286)
            Me.dtgInitialConcepts.TabIndex = 11
            Me.dtgInitialConcepts.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtgInitialConcepts
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn8})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "ConceptID"
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Concepto"
            Me.DataGridTextBoxColumn2.Width = 200
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Aplicado"
            Me.DataGridTextBoxColumn8.Width = 0
            '
            'Button3
            '
            Me.Button3.Location = New System.Drawing.Point(545, 345)
            Me.Button3.Name = "Button3"
            Me.Button3.Size = New System.Drawing.Size(105, 27)
            Me.Button3.TabIndex = 18
            Me.Button3.Text = "Cancelar"
            '
            'lblTotalBills
            '
            Me.lblTotalBills.AutoSize = True
            Me.lblTotalBills.Location = New System.Drawing.Point(466, 309)
            Me.lblTotalBills.Name = "lblTotalBills"
            Me.lblTotalBills.Size = New System.Drawing.Size(52, 17)
            Me.lblTotalBills.TabIndex = 68
            Me.lblTotalBills.Text = "Total  :"
            '
            'txtNumberInvoice
            '
            Me.txtNumberInvoice.Location = New System.Drawing.Point(521, 306)
            Me.txtNumberInvoice.Name = "txtNumberInvoice"
            Me.txtNumberInvoice.Size = New System.Drawing.Size(125, 22)
            Me.txtNumberInvoice.TabIndex = 67
            Me.txtNumberInvoice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'grbCustomerBills
            '
            Me.grbCustomerBills.Controls.Add(Me.dtGridInvoice)
            Me.grbCustomerBills.Controls.Add(Me.dtgInitialConcepts)
            Me.grbCustomerBills.Controls.Add(Me.btnSelecInvoice)
            Me.grbCustomerBills.Controls.Add(Me.btnRemoveInvoice)
            Me.grbCustomerBills.Controls.Add(Me.lblTotalBills)
            Me.grbCustomerBills.Controls.Add(Me.txtNumberInvoice)
            Me.grbCustomerBills.Location = New System.Drawing.Point(4, 1)
            Me.grbCustomerBills.Name = "grbCustomerBills"
            Me.grbCustomerBills.Size = New System.Drawing.Size(652, 337)
            Me.grbCustomerBills.TabIndex = 69
            Me.grbCustomerBills.TabStop = False
            '
            'frmTreasuryConcepts
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(677, 384)
            Me.Controls.Add(Me.grbCustomerBills)
            Me.Controls.Add(Me.Button3)
            Me.Controls.Add(Me.btnSaveNote)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmTreasuryConcepts"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Conceptos"
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dtgInitialConcepts, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grbCustomerBills.ResumeLayout(False)
            Me.grbCustomerBills.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "VARIABLES"
        Dim mintCustomerId As Integer
        Dim mintConceptId As Integer = 0
        Dim mintThirdPartyID As Integer
        Private mdecTotalConcepts As Decimal
        Private mdecValueapplied As Decimal
        Private mintAccountingDocumentID As Integer
        Private mdecConceptTOAdd As Decimal = 0
        Private mintCostCenter As Integer
        Private mdecBase As Decimal = 0
        Private mintTerceroID As Integer = 0
        'Datasets
        Dim mdsConcepts As DataSet
        Dim mdsInitialConcepts As DataSet

#End Region

#Region "PROPERTIES"

        Public Property Total() As Decimal
            Get
                Return mdecTotalConcepts
            End Get
            Set(ByVal Value As Decimal)
                mdecTotalConcepts = Value
            End Set
        End Property

        Public Property Concepts() As DataSet
            Get
                Return mdsConcepts
            End Get
            Set(ByVal Value As DataSet)
                mdsConcepts = Value
            End Set
        End Property

        Public Property ThirdPartyID() As Integer
            Get
                Return mintThirdPartyID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyID = Value
            End Set
        End Property

        Public Property AccountingDocumentID() As Integer
            Get
                Return mintAccountingDocumentID
            End Get
            Set(ByVal Value As Integer)
                mintAccountingDocumentID = Value
            End Set
        End Property

#End Region

        Private Sub frmAfectaFacturas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            StyleGridConcepts()
            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbSaveToolBarState(Me.Name)
            Call LoadInitialConcepts()
            SumTotal()
        End Sub

        Public Function LoadInitialConcepts()
            'If Me.Concepts.Tables(0).Rows.Count = 0 Then
            Dim objConcepts As New Treasury.clsConcepts
            Try
                objConcepts.UdlFileName = gstrBackOfficeUDLName
                objConcepts.AccountDocumentID = Me.AccountingDocumentID
                objConcepts.Description = ""
                mdsInitialConcepts = objConcepts.ListForWithDrawals
                Call StyleInitialConcepts()
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objConcepts = Nothing
            End Try

            'End If
        End Function

        Private Function ValueToPay(ByVal decBalanceValue As Decimal)
            Dim objForm As New frmConceptToAdd
            objForm.Amount = 0.0
            objForm.ConceptID = mintConceptId
            objForm.AccountingDocumentID = Me.AccountingDocumentID
            objForm.ThirdPartyID = mintThirdPartyID
            objForm.ShowDialog()
            mdecConceptTOAdd = objForm.Amount
            mintCostCenter = objForm.CostCenter
            mdecBase = objForm.Base
            mintTerceroID = objForm.ThirdPartyID
            objForm = Nothing
        End Function

        Private Sub btnSelecInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelecInvoice.Click
            Dim decValorAplicado As Decimal
            Dim decValueInvoice As Decimal
            Dim drInvoice As DataRow
            Dim actRow As Integer

            If mdsInitialConcepts.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Conceptos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else

                decValueInvoice = decValueInvoice + Me.dtgInitialConcepts.Item(Me.dtgInitialConcepts.CurrentCell.RowNumber, 2)

                actRow = Me.dtgInitialConcepts.CurrentCell.RowNumber
                drInvoice = mdsConcepts.Tables(0).NewRow
                mintConceptId = Me.dtgInitialConcepts.Item(Me.dtgInitialConcepts.CurrentCell.RowNumber, 0)
                drInvoice.Item(0) = mintConceptId
                drInvoice.Item(1) = Me.dtgInitialConcepts.Item(Me.dtgInitialConcepts.CurrentCell.RowNumber, 1)

                Call ValueToPay(Me.dtgInitialConcepts.Item(Me.dtgInitialConcepts.CurrentCell.RowNumber, 2))
                If mdecConceptTOAdd > 0 Then
                    Select Case ReturnConcetpSign(mintConceptId)
                        Case "+"
                            drInvoice.Item(2) = mdecConceptTOAdd
                        Case "-"
                            drInvoice.Item(2) = -mdecConceptTOAdd
                    End Select
                Else
                    Exit Sub
                End If

                drInvoice.Item(3) = mintCostCenter
                drInvoice.Item(4) = mdecBase
                drInvoice.Item(5) = mintTerceroID

                mdecValueapplied = mdecValueapplied + decValorAplicado
                mdsConcepts.Tables(0).Rows.Add(drInvoice)
                'mdsInitialConcepts.Tables(0).Rows.RemoveAt(actRow)
                StyleGridConcepts()
            End If
            SumTotal()
        End Sub

        Private Function ReturnConcetpSign(ByVal intConceptID As Integer) As String
            Dim objConceptSign As New Treasury.clsRC
            Dim strConcetpSign As String

            Try
                objConceptSign.UdlFileName = gstrBackOfficeUDLName
                objConceptSign.ConceptID = intConceptID
                objConceptSign.LoadConceptSign()
                strConcetpSign = objConceptSign.ConceptSign
                Return strConcetpSign

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objConceptSign = Nothing
            End Try
        End Function

        Public Function SumTotal() As Decimal
            Dim intIndex As Integer
            Dim decTotalAmount As Decimal = 0.0

            For intIndex = 0 To mdsConcepts.Tables(0).Rows.Count - 1
                decTotalAmount = decTotalAmount + mdsConcepts.Tables(0).Rows(intIndex).Item("Amount")
            Next
            mdecTotalConcepts = decTotalAmount
            'Me.txtNumberInvoice.Text = decTotalAmount.ToString
            Me.txtNumberInvoice.Text = Format(Val(decTotalAmount.ToString), "###,###,###.00") 'Modificacion rfa
            Return decTotalAmount
        End Function

        Private Sub btnRemoveInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveInvoice.Click
            If mdsConcepts.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Selección factura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim actRow1 As Integer
                Dim drInvoice As DataRow
                actRow1 = Me.dtGridInvoice.CurrentCell.RowNumber
                drInvoice = mdsInitialConcepts.Tables(0).NewRow
                drInvoice.Item(0) = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 0)
                drInvoice.Item(1) = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 1)
                drInvoice.Item(2) = Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 2)
                'mdsInitialConcepts.Tables(0).Rows.Add(drInvoice)
                Dim decValueInvoice As Integer
                decValueInvoice = decValueInvoice + Me.dtGridInvoice.Item(Me.dtGridInvoice.CurrentCell.RowNumber, 2)

                mdsConcepts.Tables(0).Rows.RemoveAt(actRow1)
                Call StyleInitialConcepts()
            End If
            SumTotal()
        End Sub

        Private Sub StyleGridConcepts()
            dtGridInvoice.DataSource = mdsConcepts.Tables(0)
            dtGridInvoice.TableStyles(0).MappingName = mdsConcepts.Tables(0).TableName
            dtGridInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "ConceptID"
            dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "Description"
            dtGridInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "Amount"
        End Sub

        Private Sub StyleInitialConcepts()
            dtgInitialConcepts.DataSource = mdsInitialConcepts.Tables(0)
            dtgInitialConcepts.TableStyles(0).MappingName = mdsInitialConcepts.Tables(0).TableName
            Me.dtgInitialConcepts.TableStyles(0).GridColumnStyles(0).MappingName = "ConceptID"
            Me.dtgInitialConcepts.TableStyles(0).GridColumnStyles(1).MappingName = "Description"
            Me.dtgInitialConcepts.TableStyles(0).GridColumnStyles(2).MappingName = "Amount"
        End Sub

        Public Itinerary As Object
        Dim oParams As Collection

        Private Sub frmAfectaFacturas_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmAfectaFacturas_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
            Me.Close()
        End Sub

        Private Sub btnSaveNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveNote.Click
            Me.Close()
        End Sub

        Private Sub txtNumberInvoice_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNumberInvoice.TextChanged

        End Sub
    End Class

End Namespace
