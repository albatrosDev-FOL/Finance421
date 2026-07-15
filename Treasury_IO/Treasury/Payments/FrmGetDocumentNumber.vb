Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class FrmGetDocumentNumber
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
        Friend WithEvents Document As System.Windows.Forms.TextBox
        Friend WithEvents Aceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.Document = New System.Windows.Forms.TextBox()
            Me.Aceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.SuspendLayout()
            '
            'Document
            '
            Me.Document.Location = New System.Drawing.Point(11, 38)
            Me.Document.Name = "Document"
            Me.Document.Size = New System.Drawing.Size(317, 22)
            Me.Document.TabIndex = 0
            '
            'Aceptar
            '
            Me.Aceptar.Location = New System.Drawing.Point(238, 68)
            Me.Aceptar.Name = "Aceptar"
            Me.Aceptar.Size = New System.Drawing.Size(90, 27)
            Me.Aceptar.TabIndex = 1
            Me.Aceptar.Text = "Aceptar"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(11, 10)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(201, 25)
            Me.Label1.TabIndex = 2
            Me.Label1.Text = "Ingrese el Número del egreso"
            '
            'FrmGetDocumentNumber
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(331, 109)
            Me.Controls.Add(Me.Label1)
            Me.Controls.Add(Me.Aceptar)
            Me.Controls.Add(Me.Document)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "FrmGetDocumentNumber"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Documento Número"
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Public mintDocumentnumber As String
        Public Property DocumentNumber() As String
            Get
                Return mintDocumentnumber
            End Get
            Set(ByVal Value As String)
                mintDocumentnumber = Value
            End Set
        End Property

        Private Sub Aceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Aceptar.Click

            If isvalid(Me.Document.Text) Then
                Me.DocumentNumber = Me.Document.Text
                Me.Close()
            End If
        End Sub

        Private Function isvalid(ByVal DocNumber As String) As Boolean
            If Not IsNumeric(DocNumber) Then  'que sea numerico
                MsgBox("El número del egreso no puede contener caracteres")
                Return False
                Exit Function
            End If
            If Len(DocNumber) = 0 Or Len(DocNumber) > 10 Then
                MsgBox("Debe digitar un número de Egreso válido" & Chr(13) & "Mín 1 caracter, Máx 10")
                Return False
                Exit Function
            End If
            Return True
        End Function
    End Class

End Namespace
