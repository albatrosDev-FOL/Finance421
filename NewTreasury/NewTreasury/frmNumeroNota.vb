Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace NewTreasury
    Public Class frmNumeroNota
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
        Friend WithEvents lblTexto As System.Windows.Forms.Label
        Friend WithEvents btnOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtNroNota As System.Windows.Forms.TextBox
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.lblTexto = New IntegraMenuUserC.uscLabel()
            Me.btnOK = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtNroNota = New System.Windows.Forms.TextBox()
            Me.SuspendLayout()
            '
            'lblTexto
            '
            Me.lblTexto.Location = New System.Drawing.Point(6, 15)
            Me.lblTexto.Name = "lblTexto"
            Me.lblTexto.Size = New System.Drawing.Size(292, 16)
            Me.lblTexto.TabIndex = 0
            Me.lblTexto.Text = "Entre el número de la Nota"
            '
            'btnOK
            '
            Me.btnOK.Location = New System.Drawing.Point(265, 88)
            Me.btnOK.Name = "btnOK"
            Me.btnOK.Size = New System.Drawing.Size(60, 26)
            Me.btnOK.TabIndex = 1
            Me.btnOK.Text = "OK"
            '
            'btnCancel
            '
            Me.btnCancel.Location = New System.Drawing.Point(331, 88)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(60, 26)
            Me.btnCancel.TabIndex = 2
            Me.btnCancel.Text = "Cancel"
            '
            'txtNroNota
            '
            Me.txtNroNota.Location = New System.Drawing.Point(8, 46)
            Me.txtNroNota.Name = "txtNroNota"
            Me.txtNroNota.Size = New System.Drawing.Size(386, 22)
            Me.txtNroNota.TabIndex = 3
            '
            'frmNumeroNota
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(406, 116)
            Me.Controls.Add(Me.txtNroNota)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.btnOK)
            Me.Controls.Add(Me.lblTexto)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximumSize = New System.Drawing.Size(424, 156)
            Me.MinimumSize = New System.Drawing.Size(424, 156)
            Me.Name = "frmNumeroNota"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Número "
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Private strNumeroNota As String
        Private strNumero As String
        Public Event AsignoNumero(ByVal NumerNota As String)
        Public Event CanceloNumero()
        Public Property NumeroNota()
            Get
                Return Me.strNumeroNota
            End Get
            Set(ByVal Value)
                strNumeroNota = Value
            End Set
        End Property

        Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
            strNumero = Me.txtNroNota.Text
            If Len(strNumero) = 0 Or Len(strNumero) > 10 Then
                MsgBox("Número de la Nota no válido" & Chr(13) & "Mín 1 caracter, Máx 10")
                strNumeroNota = ""
            Else
                strNumeroNota = strNumero
                RaiseEvent AsignoNumero(strNumeroNota)
                Me.Close()
            End If

        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            RaiseEvent CanceloNumero()
            Me.Close()
        End Sub
    End Class
End Namespace

