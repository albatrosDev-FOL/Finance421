Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace CXP_IO
    Public Class frmValuePay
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
        Friend WithEvents lblInvoiveNumber As System.Windows.Forms.Label
        Friend WithEvents txtValuePay As System.Windows.Forms.TextBox
        Friend WithEvents cmdSave As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.lblInvoiveNumber = New IntegraMenuUserC.uscLabel()
            Me.txtValuePay = New System.Windows.Forms.TextBox()
            Me.cmdSave = New IntegraMenuUserC.uscIntegraBoton()
            Me.SuspendLayout()
            '
            'lblInvoiveNumber
            '
            Me.lblInvoiveNumber.AutoSize = True
            Me.lblInvoiveNumber.Location = New System.Drawing.Point(10, 9)
            Me.lblInvoiveNumber.Name = "lblInvoiveNumber"
            Me.lblInvoiveNumber.Size = New System.Drawing.Size(208, 17)
            Me.lblInvoiveNumber.TabIndex = 0
            Me.lblInvoiveNumber.Text = "Valor a Pagar de la Factura No."
            '
            'txtValuePay
            '
            Me.txtValuePay.Location = New System.Drawing.Point(13, 28)
            Me.txtValuePay.Name = "txtValuePay"
            Me.txtValuePay.Size = New System.Drawing.Size(291, 22)
            Me.txtValuePay.TabIndex = 1
            Me.txtValuePay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'cmdSave
            '
            Me.cmdSave.Location = New System.Drawing.Point(214, 62)
            Me.cmdSave.Name = "cmdSave"
            Me.cmdSave.Size = New System.Drawing.Size(90, 27)
            Me.cmdSave.TabIndex = 2
            Me.cmdSave.Text = "Grabar"
            '
            'frmValuePay
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(314, 112)
            Me.Controls.Add(Me.cmdSave)
            Me.Controls.Add(Me.txtValuePay)
            Me.Controls.Add(Me.lblInvoiveNumber)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmValuePay"
            Me.Text = "Valor A Pagar"
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Private mdsDataSet As DataSet
        Private mintRowNumber As Integer

        Public Property DataSet() As DataSet
            Get
                Return mdsDataSet
            End Get
            Set(ByVal Value As DataSet)
                mdsDataSet = Value
            End Set
        End Property

        Public Property RowNumber() As Integer
            Get
                Return mintRowNumber
            End Get
            Set(ByVal Value As Integer)
                mintRowNumber = Value
            End Set
        End Property

        Private Sub ValuePay_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.lblInvoiveNumber.Text = Me.lblInvoiveNumber.Text & Space(1) & mdsDataSet.Tables(0).Rows(mintRowNumber).Item("InvoiceNumber")
            Me.txtValuePay.Text = mdsDataSet.Tables(0).Rows(mintRowNumber).Item("PayValue")
        End Sub

        Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click
            mdsDataSet.Tables(0).Rows(mintRowNumber).Item("PayValue") = CType(Me.txtValuePay.Text, Decimal)

            Me.Close()
        End Sub
    End Class

End Namespace
