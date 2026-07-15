Namespace Backoffice
    Public Class frmAcercade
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
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents lblVersion As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents lblAgencia As System.Windows.Forms.Label
        Friend WithEvents lblSucursal As System.Windows.Forms.Label
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.lblVersion = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.lblSucursal = New IntegraMenuUserC.uscLabel()
            Me.lblAgencia = New IntegraMenuUserC.uscLabel()
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox2
            '
            Me.GroupBox2.BackColor = System.Drawing.Color.Transparent
            Me.GroupBox2.Controls.Add(Me.Label2)
            Me.GroupBox2.Controls.Add(Me.Label1)
            Me.GroupBox2.Location = New System.Drawing.Point(7, 204)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(509, 119)
            Me.GroupBox2.TabIndex = 7
            Me.GroupBox2.TabStop = False
            '
            'Label2
            '
            Me.Label2.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label2.Location = New System.Drawing.Point(19, 65)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(471, 46)
            Me.Label2.TabIndex = 2
            '
            'Label1
            '
            Me.Label1.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label1.Location = New System.Drawing.Point(19, 18)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(480, 47)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Advertencia: este programa está protegido por las leyes de derechos de autor y ot" &
    "ros tratados internacionales. "
            '
            'lblVersion
            '
            Me.lblVersion.AutoSize = True
            Me.lblVersion.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblVersion.Location = New System.Drawing.Point(7, 10)
            Me.lblVersion.Name = "lblVersion"
            Me.lblVersion.Size = New System.Drawing.Size(488, 20)
            Me.lblVersion.TabIndex = 8
            Me.lblVersion.Text = "Finance Travel Management                    Versión: 9.9.9.9"
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label3.Location = New System.Drawing.Point(7, 62)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(508, 18)
            Me.Label3.TabIndex = 9
            Me.Label3.Text = "Copyright 1997-2016 Amadeus Colombia Se Reserva Todos Los Derechos "
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(7, 92)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(163, 17)
            Me.Label4.TabIndex = 10
            Me.Label4.Text = "Producto Licenciado Por"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.lblSucursal)
            Me.GroupBox1.Controls.Add(Me.lblAgencia)
            Me.GroupBox1.Location = New System.Drawing.Point(7, 111)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(509, 92)
            Me.GroupBox1.TabIndex = 11
            Me.GroupBox1.TabStop = False
            '
            'lblSucursal
            '
            Me.lblSucursal.AutoSize = True
            Me.lblSucursal.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSucursal.Location = New System.Drawing.Point(19, 65)
            Me.lblSucursal.Name = "lblSucursal"
            Me.lblSucursal.Size = New System.Drawing.Size(75, 20)
            Me.lblSucursal.TabIndex = 1
            Me.lblSucursal.Text = "Sucursal"
            '
            'lblAgencia
            '
            Me.lblAgencia.AutoSize = True
            Me.lblAgencia.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAgencia.Location = New System.Drawing.Point(19, 18)
            Me.lblAgencia.Name = "lblAgencia"
            Me.lblAgencia.Size = New System.Drawing.Size(74, 20)
            Me.lblAgencia.TabIndex = 0
            Me.lblAgencia.Text = "Agencia:"
            '
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(418, 353)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(90, 27)
            Me.cmdOK.TabIndex = 12
            Me.cmdOK.Text = "OK"
            '
            'frmAcercade
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(542, 414)
            Me.Controls.Add(Me.cmdOK)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.Label4)
            Me.Controls.Add(Me.Label3)
            Me.Controls.Add(Me.lblVersion)
            Me.Controls.Add(Me.GroupBox2)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmAcercade"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Acerca de Finance Travel Management"
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private Sub frmAcercade_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.lblVersion.Text = "Finance Travel Management                              Versión: " & Application.ProductVersion
            Me.lblSucursal.Text = "Sucursal: " + gstrTravelAgencyBranchName
            Me.lblAgencia.Text = "Agencia: " + gstrtravelAgencyName
        End Sub

        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
            Me.Close()
        End Sub

        Private Sub Button1_Click(sender As System.Object, e As System.EventArgs)
        End Sub
    End Class

End Namespace
