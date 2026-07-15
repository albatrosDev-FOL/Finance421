Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmAmount
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF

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
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAmount))
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtAmount = New System.Windows.Forms.TextBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cmdSave = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
            'Me.imageList1.Images.SetKeyName(0, "add.png")
            'Me.imageList1.Images.SetKeyName(1, "back.png")
            'Me.imageList1.Images.SetKeyName(2, "cancel.png")
            'Me.imageList1.Images.SetKeyName(3, "delete.png")
            'Me.imageList1.Images.SetKeyName(4, "edit.png")
            'Me.imageList1.Images.SetKeyName(5, "i.png")
            'Me.imageList1.Images.SetKeyName(6, "next.png")
            'Me.imageList1.Images.SetKeyName(7, "play.png")
            'Me.imageList1.Images.SetKeyName(8, "save.png")
            'Me.imageList1.Images.SetKeyName(9, "search.png")
            'Me.imageList1.Images.SetKeyName(10, "settings.png")
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(26, 22)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(40, 13)
            Me.Label1.TabIndex = 32
            Me.Label1.Text = "Monto:"
            '
            'txtAmount
            '
            Me.txtAmount.Location = New System.Drawing.Point(72, 19)
            Me.txtAmount.MaxLength = 25
            Me.txtAmount.Name = "txtAmount"
            Me.txtAmount.Size = New System.Drawing.Size(119, 20)
            Me.txtAmount.TabIndex = 0
            Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cmdSave)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtAmount)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 53)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(370, 57)
            Me.GroupBox1.TabIndex = 33
            Me.GroupBox1.TabStop = False
            '
            'cmdSave
            '
            Me.cmdSave.Location = New System.Drawing.Point(281, 19)
            Me.cmdSave.Name = "cmdSave"
            Me.cmdSave.Size = New System.Drawing.Size(80, 23)
            Me.cmdSave.TabIndex = 1
            Me.cmdSave.Text = "Grabar"
            '
            'frmAmount
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(377, 111)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmAmount"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Valor a Pagar"
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Dim mintRowNumber As Integer
        Dim mdecValueToPay As Decimal = 0
        Dim mdsConcept As DataSet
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


        Public Property Concept() As DataSet
            Get
                Return mdsConcept
            End Get
            Set(ByVal Value As DataSet)
                mdsConcept = Value
            End Set
        End Property
#End Region

#Region "TOOLBAR"
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    'Call gFirstitem(Me.grdGrilla)
                    'Call EditItem()
                Case 1 'Anterior
                    'Call gPrevItem(Me.grdGrilla)
                    'Call EditItem()
                Case 2 'Siguiente
                    'Call gNextItem(Me.grdGrilla, mintRowCount)
                    ' Call EditItem()
                Case 3 'Ultimo
                    'Call gLastItem(Me.grdGrilla, mintRowCount)
                    'Call EditItem()
                Case 4 'Buscar  
                    'Call Search()
                Case 5 'Nuevo
                    'Call NewItem()
                Case 6 'Editar
                    'Call EditItem()
                Case 7 'Grabar
                    'Call SaveItem()
                Case 8 'Deshacer
                    ' mblnValidate = False
                Case 9 'Delete
                    ' Call DeleteItem()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub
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
            Me.txtAmount.Text = Format(Me.Concept.Tables(0).Rows(RowNumber).Item("Amount"), "###,###,##0.00")
        End Sub

        Private Sub AddRow()
            If RowNumber = -1 Then
                Dim drRow As DataRow
                drRow = mdsConcept.Tables(0).NewRow
                drRow.Item("ValueTopay") = CType(Me.txtAmount.Text, Decimal)
                mdsConcept.Tables("Concepts").Rows.Add(drRow)
            Else
                mdsConcept.Tables("Concepts").Rows(RowNumber).Item("Amount") = CType(Me.txtAmount.Text, Decimal)
            End If
        End Sub
    End Class

End Namespace
