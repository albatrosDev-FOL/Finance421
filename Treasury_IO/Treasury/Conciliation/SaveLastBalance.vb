Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class SaveLastBalance
        Inherits IntegraMenuUserC.IntegraForm
#Region "Variables"
        Private intBankId As Integer
        Private strUdlFileName As String
        Private strAccountNumber As String
#End Region

#Region "Propiedades"
        Public Property BankId() As Integer
            Get
                Return intBankId
            End Get
            Set(ByVal Value As Integer)
                intBankId = Value
            End Set
        End Property
        Public Property UdlFileName() As String
            Get
                Return strUdlFileName
            End Get
            Set(ByVal Value As String)
                strUdlFileName = Value
            End Set
        End Property
        Public Property AccountNumber() As String
            Get
                Return strAccountNumber
            End Get
            Set(ByVal Value As String)
                strAccountNumber = Value
            End Set
        End Property

#End Region
#Region " Código generado por el Diseñador de Windows Forms "

        Public Sub New()
            MyBase.New()

            'El Diseñador de Windows Forms requiere esta llamada.
            InitializeComponent()

            'Agregar cualquier inicialización después de la llamada a InitializeComponent()

        End Sub

        'Form reemplaza a Dispose para limpiar la lista de componentes.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Requerido por el Diseñador de Windows Forms
        Private components As System.ComponentModel.IContainer

        'NOTA: el Diseñador de Windows Forms requiere el siguiente procedimiento
        'Puede modificarse utilizando el Diseñador de Windows Forms. 
        'No lo modifique con el editor de código.
        Friend WithEvents txtSaldoAnterior As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtGuarda As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancelar As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.txtSaldoAnterior = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtGuarda = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnCancelar = New IntegraMenuUserC.uscIntegraBoton()
            Me.SuspendLayout()
            '
            'txtSaldoAnterior
            '
            Me.txtSaldoAnterior.Location = New System.Drawing.Point(61, 22)
            Me.txtSaldoAnterior.Name = "txtSaldoAnterior"
            Me.txtSaldoAnterior.Size = New System.Drawing.Size(240, 22)
            Me.txtSaldoAnterior.TabIndex = 0
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(14, 25)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(52, 19)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Saldo:"
            '
            'txtGuarda
            '
            Me.txtGuarda.Location = New System.Drawing.Point(199, 53)
            Me.txtGuarda.Name = "txtGuarda"
            Me.txtGuarda.Size = New System.Drawing.Size(96, 28)
            Me.txtGuarda.TabIndex = 2
            Me.txtGuarda.Text = "Aceptar"
            '
            'btnCancelar
            '
            Me.btnCancelar.Location = New System.Drawing.Point(160, 104)
            Me.btnCancelar.Name = "btnCancelar"
            Me.btnCancelar.Size = New System.Drawing.Size(80, 24)
            Me.btnCancelar.TabIndex = 3
            Me.btnCancelar.Text = "Cancelar"
            '
            'SaveLastBalance
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(315, 104)
            Me.Controls.Add(Me.txtGuarda)
            Me.Controls.Add(Me.Label1)
            Me.Controls.Add(Me.txtSaldoAnterior)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "SaveLastBalance"
            Me.Text = "Guarda Ultimo Saldo"
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private Sub txtGuarda_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGuarda.Click
            Dim objConciliation As New TreasuryConciliation.clsTreasuryConciliation

            objConciliation.UdlFileName = gstrBackOfficeUDLName
            objConciliation.BankID = BankId
            objConciliation.AccountNumber = AccountNumber
            objConciliation.TravelAgencyBranchID = gintTravelAgencyBranchID
            objConciliation.LastBalance = Me.txtSaldoAnterior.Text
            If objConciliation.SaveLastBalance() Then
                MessageBox.Show("Saldo guardado", "Finance - Conciliación Bancaria", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
            Else
                MessageBox.Show("No se pudo guardar el saldo", "Finance - Conciliación Bancaria", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
            End If


        End Sub
    End Class
End Namespace

