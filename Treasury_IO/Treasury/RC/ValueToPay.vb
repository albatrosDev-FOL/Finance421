Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmValueToPay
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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdSave As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAmount As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtAmount = New System.Windows.Forms.TextBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cmdSave = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(10, 22)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(51, 17)
            Me.Label1.TabIndex = 32
            Me.Label1.Text = "Monto:"
            '
            'txtAmount
            '
            Me.txtAmount.Location = New System.Drawing.Point(65, 18)
            Me.txtAmount.MaxLength = 10
            Me.txtAmount.Name = "txtAmount"
            Me.txtAmount.Size = New System.Drawing.Size(151, 22)
            Me.txtAmount.TabIndex = 0
            Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cmdSave)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtAmount)
            Me.GroupBox1.Location = New System.Drawing.Point(2, -2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(232, 85)
            Me.GroupBox1.TabIndex = 33
            Me.GroupBox1.TabStop = False
            '
            'cmdSave
            '
            Me.cmdSave.Location = New System.Drawing.Point(120, 52)
            Me.cmdSave.Name = "cmdSave"
            Me.cmdSave.Size = New System.Drawing.Size(96, 26)
            Me.cmdSave.TabIndex = 1
            Me.cmdSave.Text = "Grabar"
            '
            'frmValueToPay
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(247, 90)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmValueToPay"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Valor a Pagar"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
#Region "Variables"
        Dim mintRowNumber As Integer
        Dim mdecValueToPay As Decimal = 0
        Dim mdsRC As DataSet
#End Region

#Region "Properties"
        Public Property RowNumber() As Integer
            Get
                Return mintRowNumber
            End Get
            Set(ByVal Value As Integer)
                mintRowNumber = Value
            End Set
        End Property

        Public Property ValueToPay() As Decimal
            Get
                Return mdecValueToPay
            End Get
            Set(ByVal Value As Decimal)
                mdecValueToPay = Value
            End Set
        End Property


        Public Property RC() As DataSet
            Get
                Return mdsRC
            End Get
            Set(ByVal Value As DataSet)
                mdsRC = Value
            End Set
        End Property
#End Region

        Private Sub frmCash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.txtAmount.Text = Format(ValueToPay, "###,###,##0.00")
            If RowNumber > -1 Then
                Call NewEdit()
            End If
        End Sub

        Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click
            If Len(Me.txtAmount.Text) = 0 Then
                MsgBox("Digite un valor a cancelar")
            Else
                If CType(Me.txtAmount.Text, Decimal) = 0 Then
                    MsgBox("Digite un valor a cancelar")
                Else
                    AddRow()
                    Me.Close()
                End If
            End If
        End Sub

        Private Sub NewEdit()
            Me.txtAmount.Text = Format(Me.RC.Tables(0).Rows(RowNumber).Item("ValueTopay"), "###,###,##0.00")
        End Sub

        Private Sub AddRow()
            If RowNumber = -1 Then
                Dim intIndex As Integer
                Dim drRow As DataRow
                drRow = mdsRC.Tables(0).NewRow

                drRow.Item("ValueTopay") = CType(Me.txtAmount.Text, Decimal)
                drRow.Item("CheckToPay") = True

                mdsRC.Tables("CustomerBills").Rows.Add(drRow)
            Else
                mdsRC.Tables("CustomerBills").Rows(RowNumber).Item("ValueTopay") = CType(Me.txtAmount.Text, Decimal)
                mdsRC.Tables("CustomerBills").Rows(RowNumber).Item("CheckToPay") = True
            End If
        End Sub
    End Class
End Namespace

