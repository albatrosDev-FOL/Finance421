<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChooseaProgram
    Inherits IntegraMenuUserC.IntegraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton(true)
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.chkRobot = New System.Windows.Forms.CheckBox()
        Me.chkScript = New System.Windows.Forms.CheckBox()
        Me.tlpPrograms = New System.Windows.Forms.ToolTip(Me.components)

        Me.SuspendLayout()
        '
        'btnAceptar
        '
        Me.btnAceptar.Location = New System.Drawing.Point(384, 216)
        Me.btnAceptar.Name = "btnAceptar"
        Me.btnAceptar.Size = New System.Drawing.Size(64, 23)
        Me.btnAceptar.TabIndex = 2
        Me.btnAceptar.Text = "Aceptar"
        Me.btnAceptar.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(155, 101)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(149, 13)
        Me.Label3.TabIndex = 46
        Me.Label3.Text = "Instalar Herramientas 2.0"
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(155, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(302, 20)
        Me.Label2.TabIndex = 45
        Me.Label2.Text = "Amadeus Finance Travel Management  Versión 2.0"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Location = New System.Drawing.Point(155, 39)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(294, 54)
        Me.Label1.TabIndex = 47
        Me.Label1.Text = "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Copyright 1997-2016" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Amadeus Colombia se reserva todos los derechos"
        '
        'chkRobot
        '
        Me.chkRobot.AutoSize = True
        Me.chkRobot.BackColor = System.Drawing.Color.Transparent
        Me.chkRobot.Location = New System.Drawing.Point(158, 135)
        Me.chkRobot.Name = "chkRobot"
        Me.chkRobot.Size = New System.Drawing.Size(243, 17)
        Me.chkRobot.TabIndex = 48
        Me.chkRobot.Text = "Robot Documentador de reservas(AIR/Sabre)"
        Me.chkRobot.UseVisualStyleBackColor = False
        '
        'chkScript
        '
        Me.chkScript.AutoSize = True
        Me.chkScript.BackColor = System.Drawing.Color.Transparent
        Me.chkScript.Location = New System.Drawing.Point(158, 172)
        Me.chkScript.Name = "chkScript"
        Me.chkScript.Size = New System.Drawing.Size(115, 17)
        Me.chkScript.TabIndex = 49
        Me.chkScript.Text = "Script Miscelaneos"
        Me.chkScript.UseVisualStyleBackColor = False
        '
        'tlpPrograms
        '
        Me.tlpPrograms.BackColor = System.Drawing.SystemColors.ControlLight
        Me.tlpPrograms.IsBalloon = True
        Me.tlpPrograms.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.tlpPrograms.ToolTipTitle = "Recuerde que..."
        '
        'frmChooseaProgram
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.IntegraConfiguration.My.Resources.Resources.welcome1
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(460, 251)
        Me.Controls.Add(Me.chkScript)
        Me.Controls.Add(Me.chkRobot)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnAceptar)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmChooseaProgram"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "AITM 20 - Paquete Instalación"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents chkRobot As System.Windows.Forms.CheckBox
    Friend WithEvents chkScript As System.Windows.Forms.CheckBox
    Friend WithEvents tlpPrograms As System.Windows.Forms.ToolTip

End Class
