Imports System
Imports System.Windows.Forms
Imports System.Drawing.Printing
Imports CrystalDecisions.CrystalReports.Engine
Namespace Backoffice
    Public Class PrintToPrint

        Inherits IntegraMenuUserC.IntegraForm


        'Print Infomation
        Public PrintDefault As String
        Public PaperDefault As String

        Dim strOldPrinter As String

        Public Ok As Boolean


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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents PrintCombo As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Public WithEvents Coll As System.Windows.Forms.CheckBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Public WithEvents copias As System.Windows.Forms.NumericUpDown
        Friend WithEvents Button1 As IntegraMenuUserC.uscIntegraBoton
        Public WithEvents Init As System.Windows.Forms.NumericUpDown
        Public WithEvents End_ As System.Windows.Forms.NumericUpDown
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.PrintCombo = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.End_ = New System.Windows.Forms.NumericUpDown()
            Me.Init = New System.Windows.Forms.NumericUpDown()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.copias = New System.Windows.Forms.NumericUpDown()
            Me.Coll = New System.Windows.Forms.CheckBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Button1 = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox2.SuspendLayout()
            CType(Me.End_, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.Init, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox3.SuspendLayout()
            CType(Me.copias, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Location = New System.Drawing.Point(4, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(361, 63)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Impresora"
            '
            'PrintCombo
            '
            Me.PrintCombo.Location = New System.Drawing.Point(83, 29)
            Me.PrintCombo.Name = "PrintCombo"
            Me.PrintCombo.Size = New System.Drawing.Size(269, 24)
            Me.PrintCombo.TabIndex = 3
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(25, 32)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(58, 19)
            Me.Label1.TabIndex = 2
            Me.Label1.Text = "Nombre"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.End_)
            Me.GroupBox2.Controls.Add(Me.Init)
            Me.GroupBox2.Controls.Add(Me.Label3)
            Me.GroupBox2.Controls.Add(Me.Label2)
            Me.GroupBox2.Location = New System.Drawing.Point(4, 67)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(361, 69)
            Me.GroupBox2.TabIndex = 4
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Rango de impresión"
            '
            'End_
            '
            Me.End_.Location = New System.Drawing.Point(208, 35)
            Me.End_.Maximum = New Decimal(New Integer() {99999, 0, 0, 0})
            Me.End_.Name = "End_"
            Me.End_.Size = New System.Drawing.Size(57, 22)
            Me.End_.TabIndex = 5
            '
            'Init
            '
            Me.Init.Location = New System.Drawing.Point(71, 35)
            Me.Init.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            Me.Init.Name = "Init"
            Me.Init.Size = New System.Drawing.Size(57, 22)
            Me.Init.TabIndex = 4
            Me.Init.Value = New Decimal(New Integer() {1, 0, 0, 0})
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(158, 37)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(42, 18)
            Me.Label3.TabIndex = 2
            Me.Label3.Text = "Hasta"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(22, 37)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(48, 18)
            Me.Label2.TabIndex = 0
            Me.Label2.Text = "Desde"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.copias)
            Me.GroupBox3.Controls.Add(Me.Coll)
            Me.GroupBox3.Controls.Add(Me.Label4)
            Me.GroupBox3.Location = New System.Drawing.Point(4, 143)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(361, 64)
            Me.GroupBox3.TabIndex = 5
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Copias"
            '
            'copias
            '
            Me.copias.Location = New System.Drawing.Point(143, 25)
            Me.copias.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            Me.copias.Name = "copias"
            Me.copias.Size = New System.Drawing.Size(57, 22)
            Me.copias.TabIndex = 2
            Me.copias.Value = New Decimal(New Integer() {1, 0, 0, 0})
            '
            'Coll
            '
            Me.Coll.Location = New System.Drawing.Point(223, 22)
            Me.Coll.Name = "Coll"
            Me.Coll.Size = New System.Drawing.Size(125, 28)
            Me.Coll.TabIndex = 0
            Me.Coll.Text = "Colección"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(22, 28)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(115, 27)
            Me.Label4.TabIndex = 1
            Me.Label4.Text = "Número de copias"
            '
            'Button1
            '
            Me.Button1.Location = New System.Drawing.Point(264, 213)
            Me.Button1.Name = "Button1"
            Me.Button1.Size = New System.Drawing.Size(96, 30)
            Me.Button1.TabIndex = 6
            Me.Button1.Text = "Aceptar"
            '
            'PrintToPrint
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(388, 260)
            Me.Controls.Add(Me.Button1)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.PrintCombo)
            Me.Controls.Add(Me.Label1)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "PrintToPrint"
            Me.ShowInTaskbar = False
            Me.Text = "Imprimir"
            Me.GroupBox2.ResumeLayout(False)
            CType(Me.End_, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.Init, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox3.ResumeLayout(False)
            CType(Me.copias, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region


        Private Sub LoadPrinters()
            Dim prtdoc As New PrintDocument
            Dim strDefaultPrinter As String = prtdoc.PrinterSettings.PrinterName
            Dim strPrinter As [String]
            For Each strPrinter In PrinterSettings.InstalledPrinters
                PrintCombo.Items.Add(strPrinter)
                If strPrinter = strDefaultPrinter Then
                    PrintCombo.SelectedIndex = PrintCombo.Items.IndexOf(strPrinter)
                End If
            Next strPrinter

        End Sub


        Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
            Me.Ok = True
            Me.Hide()

        End Sub

        Private Sub PrintCombo_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles PrintCombo.SelectedValueChanged
            Dim PaperDefault_ As New PrintDocument
            Me.PrintDefault = Me.PrintCombo.Text
            SetDefaultSystemPrinter(Me.PrintDefault)
            Me.PaperDefault = PaperDefault_.PrinterSettings.DefaultPageSettings.PaperSize.PaperName

        End Sub
        Public Function SetDefaultSystemPrinter(ByVal strPrinterName As String) As Boolean
            Dim WshNetwork As Object
            Dim pd As New PrintDocument

            ' Set the default system printer
            Try
                strOldPrinter = pd.PrinterSettings.PrinterName '/ Get the system default printer
                WshNetwork = Microsoft.VisualBasic.CreateObject("WScript.Network")
                WshNetwork.SetDefaultPrinter(strPrinterName)
                pd.PrinterSettings.PrinterName = strPrinterName '/ Specify the printer to use.
                If pd.PrinterSettings.IsValid Then '/ Check that the printer exists
                    Return True
                Else
                    'MessageBox.Show("Printer <" & strPrinterName & "> is invalid.")
                    WshNetwork.SetDefaultPrinter(strOldPrinter)
                    Return False
                End If
            Catch exptd As Exception
                WshNetwork.SetDefaultPrinter(strOldPrinter)
                Return False
            Finally
                WshNetwork = Nothing
                pd = Nothing
            End Try
        End Function '/ SetDefaultSystemPrinter

        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            LoadPrinters()
        End Sub
    End Class
End Namespace

