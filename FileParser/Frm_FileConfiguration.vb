Imports System.IO
Imports System
Imports System.Text


Public Class Frm_FileConfiguration

    Inherits IntegraMenuUserC.IntegraForm

    Dim Progress As ProgressLoad
    Dim Column, BankID As Integer
    Private strUdlFile, AccountNumber As String
    Dim oParams, objParameters As Collection
    Public Data_set As DataSet
    Public dsSaldos As New DataSet
    Public Bank As String
    Public Ok As Boolean
    Public TravelAgencyID, BalanceMount As String
    Public ColumnsNoImport As String = ""
    Public CharToSplit As String
    Private strBankConciliation As String

    Public Property tblBankConciliation() As String
        Get
            Return strBankConciliation
        End Get
        Set(ByVal Value As String)
            strBankConciliation = Value
        End Set
    End Property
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
    Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents File As System.Windows.Forms.TextBox
    Friend WithEvents find As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
    Friend WithEvents InitRow As System.Windows.Forms.NumericUpDown
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents OtherValue As System.Windows.Forms.TextBox
    Friend WithEvents ColumnOptions As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents DontImport As System.Windows.Forms.RadioButton
    Friend WithEvents File_ As System.Windows.Forms.TextBox
    Friend WithEvents ListView As System.Windows.Forms.ListView
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents Process As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents tab As System.Windows.Forms.RadioButton
    Friend WithEvents coma As System.Windows.Forms.RadioButton
    Friend WithEvents space As System.Windows.Forms.RadioButton
    Friend WithEvents semicolon As System.Windows.Forms.RadioButton
    Friend WithEvents other As System.Windows.Forms.RadioButton
    Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
    Friend WithEvents FinancialGroup As System.Windows.Forms.ComboBox
    Friend WithEvents AnchoFijo As System.Windows.Forms.RadioButton
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.FinancialGroup = New System.Windows.Forms.ComboBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.find = New IntegraMenuUserC.uscIntegraBoton()
        Me.File = New System.Windows.Forms.TextBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.ColumnOptions = New System.Windows.Forms.GroupBox()
        Me.DontImport = New System.Windows.Forms.RadioButton()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.AnchoFijo = New System.Windows.Forms.RadioButton()
        Me.other = New System.Windows.Forms.RadioButton()
        Me.semicolon = New System.Windows.Forms.RadioButton()
        Me.space = New System.Windows.Forms.RadioButton()
        Me.coma = New System.Windows.Forms.RadioButton()
        Me.tab = New System.Windows.Forms.RadioButton()
        Me.OtherValue = New System.Windows.Forms.TextBox()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.InitRow = New System.Windows.Forms.NumericUpDown()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.File_ = New System.Windows.Forms.TextBox()
        Me.Process = New IntegraMenuUserC.uscIntegraBoton()
        Me.ListView = New System.Windows.Forms.ListView()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.ColumnOptions.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        CType(Me.InitRow, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.FinancialGroup)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.find)
        Me.GroupBox1.Controls.Add(Me.File)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(2, 2)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox1.Size = New System.Drawing.Size(481, 83)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Archivo"
        '
        'FinancialGroup
        '
        Me.FinancialGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.FinancialGroup.Location = New System.Drawing.Point(146, 50)
        Me.FinancialGroup.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.FinancialGroup.Name = "FinancialGroup"
        Me.FinancialGroup.Size = New System.Drawing.Size(181, 21)
        Me.FinancialGroup.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(17, 53)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(92, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Entidad financiera"
        '
        'find
        '
        Me.find.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
        Me.find.Location = New System.Drawing.Point(382, 25)
        Me.find.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.find.Name = "find"
        Me.find.Size = New System.Drawing.Size(28, 20)
        Me.find.TabIndex = 2
        Me.find.Text = ". . ."
        Me.find.UseVisualStyleBackColor = False
        '
        'File
        '
        Me.File.BackColor = System.Drawing.SystemColors.HighlightText
        Me.File.Location = New System.Drawing.Point(160, 25)
        Me.File.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.File.Name = "File"
        Me.File.ReadOnly = True
        Me.File.Size = New System.Drawing.Size(217, 20)
        Me.File.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(17, 28)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(141, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Seleccione el archivo origen"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.ColumnOptions)
        Me.GroupBox2.Controls.Add(Me.GroupBox4)
        Me.GroupBox2.Controls.Add(Me.GroupBox5)
        Me.GroupBox2.Location = New System.Drawing.Point(2, 86)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox2.Size = New System.Drawing.Size(481, 150)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Configuración"
        '
        'ColumnOptions
        '
        Me.ColumnOptions.Controls.Add(Me.DontImport)
        Me.ColumnOptions.Location = New System.Drawing.Point(5, 75)
        Me.ColumnOptions.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ColumnOptions.Name = "ColumnOptions"
        Me.ColumnOptions.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ColumnOptions.Size = New System.Drawing.Size(283, 60)
        Me.ColumnOptions.TabIndex = 4
        Me.ColumnOptions.TabStop = False
        Me.ColumnOptions.Text = "Opciones de la columna"
        '
        'DontImport
        '
        Me.DontImport.Location = New System.Drawing.Point(20, 24)
        Me.DontImport.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.DontImport.Name = "DontImport"
        Me.DontImport.Size = New System.Drawing.Size(123, 23)
        Me.DontImport.TabIndex = 0
        Me.DontImport.Text = "Omitir Esta columna"
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.AnchoFijo)
        Me.GroupBox4.Controls.Add(Me.other)
        Me.GroupBox4.Controls.Add(Me.semicolon)
        Me.GroupBox4.Controls.Add(Me.space)
        Me.GroupBox4.Controls.Add(Me.coma)
        Me.GroupBox4.Controls.Add(Me.tab)
        Me.GroupBox4.Controls.Add(Me.OtherValue)
        Me.GroupBox4.Location = New System.Drawing.Point(293, 17)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox4.Size = New System.Drawing.Size(172, 118)
        Me.GroupBox4.TabIndex = 3
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Delimitadores"
        '
        'AnchoFijo
        '
        Me.AnchoFijo.Location = New System.Drawing.Point(20, 95)
        Me.AnchoFijo.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.AnchoFijo.Name = "AnchoFijo"
        Me.AnchoFijo.Size = New System.Drawing.Size(94, 15)
        Me.AnchoFijo.TabIndex = 11
        Me.AnchoFijo.Text = "De ancho fijo"
        '
        'other
        '
        Me.other.Location = New System.Drawing.Point(20, 80)
        Me.other.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.other.Name = "other"
        Me.other.Size = New System.Drawing.Size(80, 15)
        Me.other.TabIndex = 10
        Me.other.Text = "Otro"
        '
        'semicolon
        '
        Me.semicolon.Location = New System.Drawing.Point(20, 65)
        Me.semicolon.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.semicolon.Name = "semicolon"
        Me.semicolon.Size = New System.Drawing.Size(87, 15)
        Me.semicolon.TabIndex = 9
        Me.semicolon.Text = "Punto y Coma"
        '
        'space
        '
        Me.space.Location = New System.Drawing.Point(20, 50)
        Me.space.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.space.Name = "space"
        Me.space.Size = New System.Drawing.Size(72, 15)
        Me.space.TabIndex = 8
        Me.space.Text = "Espacio"
        '
        'coma
        '
        Me.coma.Location = New System.Drawing.Point(20, 35)
        Me.coma.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.coma.Name = "coma"
        Me.coma.Size = New System.Drawing.Size(87, 15)
        Me.coma.TabIndex = 7
        Me.coma.Text = "Coma"
        '
        'tab
        '
        Me.tab.Location = New System.Drawing.Point(20, 20)
        Me.tab.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.tab.Name = "tab"
        Me.tab.Size = New System.Drawing.Size(94, 15)
        Me.tab.TabIndex = 6
        Me.tab.Text = "Tabulador"
        '
        'OtherValue
        '
        Me.OtherValue.Location = New System.Drawing.Point(114, 80)
        Me.OtherValue.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.OtherValue.MaxLength = 1
        Me.OtherValue.Name = "OtherValue"
        Me.OtherValue.Size = New System.Drawing.Size(40, 20)
        Me.OtherValue.TabIndex = 5
        Me.OtherValue.Visible = False
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.Label3)
        Me.GroupBox5.Controls.Add(Me.InitRow)
        Me.GroupBox5.Location = New System.Drawing.Point(5, 17)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox5.Size = New System.Drawing.Size(283, 55)
        Me.GroupBox5.TabIndex = 5
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Opciones de la fila"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(17, 28)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(129, 13)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Iniciar lectura en la fila No"
        '
        'InitRow
        '
        Me.InitRow.Location = New System.Drawing.Point(142, 26)
        Me.InitRow.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.InitRow.Name = "InitRow"
        Me.InitRow.Size = New System.Drawing.Size(50, 20)
        Me.InitRow.TabIndex = 2
        Me.InitRow.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.File_)
        Me.GroupBox3.Location = New System.Drawing.Point(2, 237)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox3.Size = New System.Drawing.Size(481, 202)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Archivo cargado"
        '
        'File_
        '
        Me.File_.AcceptsReturn = True
        Me.File_.AcceptsTab = True
        Me.File_.AllowDrop = True
        Me.File_.BackColor = System.Drawing.SystemColors.HighlightText
        Me.File_.Font = New System.Drawing.Font("Lucida Console", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.File_.Location = New System.Drawing.Point(5, 23)
        Me.File_.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.File_.Multiline = True
        Me.File_.Name = "File_"
        Me.File_.ReadOnly = True
        Me.File_.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.File_.Size = New System.Drawing.Size(471, 173)
        Me.File_.TabIndex = 0
        Me.File_.WordWrap = False
        '
        'Process
        '
        Me.Process.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
        Me.Process.Location = New System.Drawing.Point(410, 587)
        Me.Process.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Process.Name = "Process"
        Me.Process.Size = New System.Drawing.Size(68, 22)
        Me.Process.TabIndex = 3
        Me.Process.Text = "Procesar"
        Me.Process.UseVisualStyleBackColor = False
        '
        'ListView
        '
        Me.ListView.Font = New System.Drawing.Font("Lucida Console", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListView.GridLines = True
        Me.ListView.HideSelection = False
        Me.ListView.Location = New System.Drawing.Point(8, 462)
        Me.ListView.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ListView.Name = "ListView"
        Me.ListView.Size = New System.Drawing.Size(470, 106)
        Me.ListView.TabIndex = 4
        Me.ListView.UseCompatibleStateImageBehavior = False
        '
        'GroupBox6
        '
        Me.GroupBox6.Location = New System.Drawing.Point(2, 440)
        Me.GroupBox6.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox6.Size = New System.Drawing.Size(481, 135)
        Me.GroupBox6.TabIndex = 5
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Vista Preliminar"
        '
        'Frm_FileConfiguration
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(500, 633)
        Me.Controls.Add(Me.Process)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.ListView)
        Me.Controls.Add(Me.GroupBox6)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Frm_FileConfiguration"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Configurar archivo"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.ColumnOptions.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        CType(Me.InitRow, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

#End Region
    Private Sub find_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles find.Click
        Dim myStream As StreamReader
        Dim openFileDialog1 As New OpenFileDialog
        Dim i As Integer
        Try
            Progress = New ProgressLoad

            openFileDialog1.InitialDirectory = "c:\"
            openFileDialog1.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"
            openFileDialog1.FilterIndex = 2
            openFileDialog1.RestoreDirectory = True

            If openFileDialog1.ShowDialog() = DialogResult.OK Then
                Me.File.Text = openFileDialog1.FileName.ToString
                Me.File_.Text = ""
                Me.Refresh()
                myStream = New StreamReader(openFileDialog1.FileName.ToString)
                If Not (myStream Is Nothing) Then
                    Dim line As String
                    ' Read and display the lines from the file until the end 
                    ' of the file is reached.
                    Progress.MdiParent = Me
                    Progress.MinitValue(0)
                    Progress.MaxValue(10)
                    Progress.Show()
                    For i = 0 To 10
                        line = myStream.ReadLine()
                        Me.File_.Text = Me.File_.Text + line + vbNewLine
                        Progress.SetStep()
                        Progress.Flush()
                    Next i
                    Progress.Close()
                    myStream.Close()
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try
    End Sub

    Private Function GetNumLinesArchive(ByVal archive As String) As Integer
        Dim mystream As StreamReader
        Dim line As String = String.Empty
        Dim NumLines As Integer
        mystream = New StreamReader(archive)
        Do
            NumLines = NumLines + 1
        Loop Until mystream.ReadLine Is Nothing
        mystream.Close()
        Return NumLines - 1
    End Function

    Private Sub tab_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tab.CheckedChanged
        Dim CharacterSlipt As Char
        If Me.tab.Checked Then
            CharacterSlipt = vbTab
            CharToSplit = vbTab
        End If
        SlipFile(CharacterSlipt)
    End Sub

    Private Sub coma_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles coma.CheckedChanged
        Dim CharacterSlipt As Char
        If Me.coma.Checked Then
            CharacterSlipt = ","
            CharToSplit = ","
        End If
        SlipFile(CharacterSlipt)
    End Sub

    Private Sub space_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles space.CheckedChanged
        Dim CharacterSlipt As Char
        If Me.space.Checked Then
            CharacterSlipt = " "
            CharToSplit = " "
        End If
        SlipFile(CharacterSlipt)
    End Sub

    Private Sub other_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles other.CheckedChanged
        Me.OtherValue.Visible = True
        If Me.OtherValue.Text <> "" Then
            Dim CharacterSlipt As Char
            If Me.other.Checked Then
                CharacterSlipt = Me.OtherValue.Text
                CharToSplit = Me.OtherValue.Text
            End If
            SlipFile(CharacterSlipt)
        End If
    End Sub

    Private Sub semicolon_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles semicolon.CheckedChanged
        Dim CharacterSlipt As Char
        If Me.semicolon.Checked Then
            CharacterSlipt = ";"
            CharToSplit = ";"
        End If
        SlipFile(CharacterSlipt)
    End Sub

    Private Sub OtherValue_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OtherValue.TextChanged
        Dim CharacterSlipt As Char
        If Me.other.Checked Then
            CharacterSlipt = Me.OtherValue.Text
            CharToSplit = Me.OtherValue.Text
        End If
        SlipFile(CharacterSlipt)
    End Sub

    Private Sub SlipFile(ByVal CharacterSlipt As Char)
        Dim columns As String = String.Empty
        Dim i As Integer = 0
        If Me.File.Text = "" Then
            MsgBox("No ha seleccionado un archivo", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If
        AddFileListView(CharacterSlipt)
    End Sub

    Sub AddFileListView(ByVal CharacterSlipt As Char)
        Dim MyStream As New StreamReader(Me.File.Text)
        Dim i, j, k As Integer
        Dim RowArray() As String
        Dim ListItem As New ListViewItem
        Dim columns As String = String.Empty

        Me.ListView.Clear()
        ListView.FullRowSelect = True

        For i = 0 To GetNumLinesArchive(Me.File.Text) - 1
            RowArray = Split(MyStream.ReadLine(), CharacterSlipt)
            If i = 0 Then
                For k = 0 To UBound(RowArray)
                    ListView.View = View.Details
                    ListView.Columns.Add(RowArray(k), CInt(RowArray(k).Length) + 100, HorizontalAlignment.Left)
                Next k
            Else
                For j = 0 To UBound(RowArray)
                    If j = 0 Then
                        ListItem = ListView.Items.Add(RowArray(j))
                    Else
                        ListItem.SubItems.Add(RowArray(j))
                    End If
                Next j
            End If
        Next
        MyStream.Close()
    End Sub

    Private Sub ListView_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles ListView.ColumnClick
        Dim I As Integer
        'the code to select all data into column
        Column = e.Column
        For I = 0 To ListView.Items.Count - 1
            ListView.Items.Item(I).UseItemStyleForSubItems = False
            If ListView.Items.Item(I).SubItems(Column).BackColor.Equals(System.Drawing.Color.LightBlue) = False Then
                ListView.Items.Item(I).SubItems(Column).BackColor = System.Drawing.Color.LightBlue
            Else
                ListView.Items.Item(I).SubItems(Column).BackColor = System.Drawing.Color.White
            End If
        Next I
        ListView.Refresh()
    End Sub

    Private Sub DontImport_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DontImport.CheckedChanged
        If ListView.Columns.Count > 0 And ListView.Items.Count > 0 Then
            If MsgBox("Desea realmente eliminar esta columna?", MsgBoxStyle.OKCancel, "Eliminar columna") = MsgBoxResult.OK Then
                ListView.Columns.RemoveAt(Column)
                ListView.BackColor = System.Drawing.Color.White
                Me.ColumnsNoImport = Me.ColumnsNoImport & Column & ","
            End If
            RemoveHandler DontImport.CheckedChanged, AddressOf DontImport_CheckedChanged
            Me.DontImport.Checked = False
            AddHandler DontImport.CheckedChanged, AddressOf DontImport_CheckedChanged
        Else
            RemoveHandler DontImport.CheckedChanged, AddressOf DontImport_CheckedChanged
            Me.DontImport.Checked = False
            AddHandler DontImport.CheckedChanged, AddressOf DontImport_CheckedChanged
            Exit Sub
        End If
    End Sub

    Private Sub Process_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Process.Click
        If CreateTempTable() Then
            SaveObjectProperties()
            SaveBankConfiguration(LoadBankingID)
            If MsgBox("Carga realizáda con éxito") = MsgBoxResult.OK Then
                Me.Ok = True
                Me.BalanceMount = VerifyAccountBalance(Me.LoadBankingID, Me.LoadAccountNumber)
                Me.BankID = LoadBankingID()
                Me.AccountNumber = LoadAccountNumber()
            Else
                Me.Ok = False
            End If

        End If
        Me.Hide()
    End Sub

    Private Function VerifyAccountBalance(ByVal IntBankID As Integer, ByVal strAccount As String) As Decimal
        Dim objListTreasuryAccounts As TreasuryAccounts.clsTreasuryAccounts

        Try
            objListTreasuryAccounts = New TreasuryAccounts.clsTreasuryAccounts

            With objListTreasuryAccounts
                .UdlFileName = Me.strUdlFile
                .Number = strAccount
                .BankID = IntBankID
                .AgencyBranchID = Me.TravelAgencyID
                .Load()
            End With

            Return objListTreasuryAccounts.Balance

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            objListTreasuryAccounts = Nothing
        End Try
    End Function

    Public Sub SaveObjectProperties()
        Dim ds As New DataSet
        Dim i, j As Integer
        Try
            ' create a datatable in a dataset.  the dataset will 
            Dim dt As DataTable = ds.Tables.Add("ListObjectItems")

            For i = 0 To ListView.Columns.Count - 1
                dt.Columns.Add("Col" & i.ToString, Type.GetType("System.String"))
            Next
            For i = CInt(Me.InitRow.Text) - 1 To ListView.Items.Count - 1
                Dim o(ListView.Columns.Count - 1) As Object
                For j = 0 To ListView.Columns.Count - 1
                    o(j) = Me.ListView.Items(i).SubItems(j).Text
                Next j
                AddRowToTable(dt, o)
                'Insert a row into temp table
                InsertData(o)
            Next i

            Me.GetDataSet = ds

        Catch ex As System.Exception
            MsgBox(ex.ToString)
        End Try
    End Sub

    Public Function AddRowToTable(ByRef dt As DataTable, _
      ByVal ParamArray DRows() As Object) As Boolean
        Dim i As Short
        Try
            Dim newRow As DataRow = dt.NewRow
            For i = 0 To UBound(DRows)
                ' add a row to the passed dtList
                newRow(i) = DRows(i)
            Next
            dt.Rows.Add(newRow)
            Return True
        Catch ex As System.Exception
            MsgBox(ex.ToString)
            Return False
        End Try
    End Function

    Private Sub InsertData(ByVal ParamArray DRows() As Object)
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim i As Integer
        Dim values As String = String.Empty

        objDatabase.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & strUdlFile
        objDatabase.SPName = "Sp_InsertTempMovement"
        oParams = New Collection

        For i = 0 To UBound(DRows)
            ' add a row to the passed dtList
            If i = DRows.Length - 1 Then
                values = values & "'" & Trim(CType(DRows(i), String)) & "'"
            Else
                values = values & "'" & Trim(CType(DRows(i), String)) & "',"
            End If
        Next
        AddParameter("@values", DbType.String, values)
        AddParameter("@table", DbType.String, LoadBankingID)
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        Try
            If objDatabase.ExecuteSP(oParams) = False Then
                MessageBox.Show("Imposible Ingresar los datos" & objDatabase.ErrorDescription, "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Imposible Ingresar los datos " & ex.Message, "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

#Region "DATABASE"
    Public Property UdlFile() As String
        Get
            Return strUdlFile
        End Get
        Set(ByVal Value As String)
            strUdlFile = Value
        End Set
    End Property

    Private Sub AddParameter(ByVal strName As String, ByVal Type As DbType, ByVal Value As String)
        Dim oParam As New SqlClient.SqlParameter
        oParam.ParameterName = strName
        oParam.DbType = Type
        oParam.Value = Value
        oParams.Add(oParam)
    End Sub

    Private Function CreateTempTable() As Boolean
        Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim i As Integer
        Dim Columns As String = String.Empty
        objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & strUdlFile
        objDb.SPName = "Sp_CreateTempTable"
        oParams = New Collection
        For i = 0 To ListView.Columns.Count - 1
            If i = ListView.Columns.Count - 1 Then
                Columns = Columns & "Col" & i.ToString & " Varchar(1000)"
            Else
                Columns = Columns & "Col" & i.ToString & " Varchar(1000), "
            End If
        Next
        AddParameter("@Columns", DbType.String, Columns)
        AddParameter("@Table", DbType.String, LoadBankingID)
        objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        Me.GetBank = Me.FinancialGroup.Text
        Me.tblBankConciliation = "BankConcilation_" & LoadBankingID()

        Try
            If objDb.ExecuteSP(oParams) = False Then
                MessageBox.Show("Imposible Crear la tabla temporal" & objDb.ErrorDescription, "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            Else
                Return True
            End If
        Catch ex As Exception
            MessageBox.Show("Imposible Crear la tabla temporal " & ex.Message, "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Function
    Private Function LoadTempTable() As DataSet
        Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsTempTable As New DataSet

        objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & strUdlFile
        objDb.SPName = "Sp_LoadTempTable"
        oParams = New Collection

        AddParameter("@Table", DbType.String, Me.tblBankConciliation)

        objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        Try
            If objDb.ExecuteSP(oParams) = False Then
                Return Nothing
            Else
                dsTempTable = objDb.Dataset
                Return dsTempTable
            End If

        Catch ex As Exception
            Return dsTempTable
            MessageBox.Show("Imposible Crear la tabla temporal " & ex.Message, "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Function

    Private Sub LoadBanks(ByVal onlyActive As Boolean)
        Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
        Dim dsDataSet As New DataSet

        Try
            objTreasury.UdlFileName = strUdlFile
            objTreasury.AgencyBranchID = GetTravelAgencyBranchID

            RemoveHandler FinancialGroup.SelectedValueChanged, AddressOf FinancialGroup_SelectedValueChanged

            dsDataSet = objTreasury.ListNumberAndBank(onlyActive)

            Me.FinancialGroup.DataSource = dsDataSet.Tables(0)
            Me.FinancialGroup.DisplayMember = "BankAndNumber"
            Me.FinancialGroup.ValueMember = "BankIDAndNumber"

            AddHandler FinancialGroup.SelectedValueChanged, AddressOf FinancialGroup_SelectedValueChanged
        Catch ex As Exception
            MessageBox.Show(ex.Message, Me.Text)
        Finally
            objTreasury = Nothing
        End Try

    End Sub

#End Region

    Private Sub FinancialGroup_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles FinancialGroup.SelectedValueChanged


    End Sub

    Private Sub Frm_FileConfiguration_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        RemoveHandler FinancialGroup.SelectedIndexChanged, AddressOf FinancialGroup_SelectedIndexChanged
        Call LoadBanks(True)
        AddHandler FinancialGroup.SelectedIndexChanged, AddressOf FinancialGroup_SelectedIndexChanged
    End Sub
    Public Property GetBank() As String
        Get
            Return Me.Bank
        End Get
        Set(ByVal Value As String)
            Me.Bank = Value
        End Set
    End Property
    Public Property GetStatus() As Boolean
        Get
            Return Me.Ok
        End Get
        Set(ByVal Value As Boolean)
            Me.Ok = Value
        End Set
    End Property

    Public Property GetDataSet() As DataSet
        Get
            Return Me.Data_set
        End Get
        Set(ByVal Value As DataSet)
            Me.Data_set = Value
        End Set
    End Property
    Public Property GetTravelAgencyBranchID() As String
        Get
            Return Me.TravelAgencyID
        End Get
        Set(ByVal Value As String)
            Me.TravelAgencyID = Value
        End Set
    End Property
    Public Property GetBalance() As String
        Get
            Return Me.BalanceMount
        End Get
        Set(ByVal Value As String)
            Me.BalanceMount = Value
        End Set
    End Property
    Public Property GetBankID() As Integer
        Get
            Return Me.BankID
        End Get
        Set(ByVal Value As Integer)
            Me.BankID = Value
        End Set
    End Property
    Public Property GetAcountNumber() As String
        Get
            Return Me.AccountNumber
        End Get
        Set(ByVal Value As String)
            Me.AccountNumber = Value
        End Set
    End Property

    Private Function LoadBankingID() As Integer
        Dim mintPosFinal As Integer
        mintPosFinal = InStr(Me.FinancialGroup.SelectedValue, "-", CompareMethod.Text)
        LoadBankingID = CInt(Mid(Me.FinancialGroup.SelectedValue, 1, mintPosFinal - 1))
    End Function
    Private Function LoadAccountNumber() As String
        Dim mintPosInitial As Integer
        mintPosInitial = InStr(FinancialGroup.SelectedValue, "-", CompareMethod.Text)
        LoadAccountNumber = Mid(FinancialGroup.SelectedValue, mintPosInitial + 1, Len(FinancialGroup.SelectedValue))
    End Function
    Private Function LoadBackingName() As String
        Dim myArray() As String = Split(Me.FinancialGroup.Text, "-")
        LoadBackingName = myArray(0)
    End Function

    Private Sub Frm_FileConfiguration_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        Me.Dispose()
    End Sub


    Private Sub ListView_ContextMenuChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListView.ContextMenuChanged

    End Sub

    Private Sub FinancialGroup_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FinancialGroup.SelectedIndexChanged
        Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim Configuration As DataRow
        Dim i As Integer
        If Me.File.Text <> "" Then
            If MsgBox("Desea cargar la última configuración almacenada para este banco?", MsgBoxStyle.OKCancel, "Cargar Configuración") = MsgBoxResult.OK Then
                objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & strUdlFile
                objDb.SPName = "Sp_GetBankConfiguration"
                oParams = New Collection

                AddParameter("@BankId", DbType.String, LoadBankingID)
                objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                If objDb.ExecuteSP(oParams) = False Then
                    MessageBox.Show("Imposible almacenar la configuracion" & objDb.ErrorDescription, "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    If objDb.Dataset.Tables(0).Rows.Count > 0 Then
                        Configuration = objDb.Dataset.Tables(0).Rows(0)
                        Me.InitRow.Text = Configuration(2)
                        Me.CharToSplit = Configuration(3)

                        'Check a separator
                        If Me.CharToSplit = vbTab Then
                            Me.tab.Checked = True
                        ElseIf Me.CharToSplit = "," Then
                            Me.coma.Checked = True
                        ElseIf Me.CharToSplit = " " Then
                            Me.space.Checked = True
                        ElseIf Me.CharToSplit = ";" Then
                            Me.semicolon.Checked = True
                        Else
                            If Me.CharToSplit.Length > 1 Then
                                RemoveHandler AnchoFijo.CheckedChanged, AddressOf AnchoFijo_CheckedChanged
                                Me.AnchoFijo.Checked = True
                                AddHandler AnchoFijo.CheckedChanged, AddressOf AnchoFijo_CheckedChanged
                            Else
                                Me.other.Checked = True
                                Me.OtherValue.Text = Me.CharToSplit
                            End If

                        End If

                        'Delete a columns
                        Dim Columns As Array
                        Dim StringColumns As String
                        StringColumns = Configuration(4)
                        If StringColumns.Length > 0 Then
                            StringColumns = Microsoft.VisualBasic.Left(StringColumns, StringColumns.Length - 1)
                            Columns = Split(StringColumns, ",")
                            For i = 0 To UBound(Columns)
                                ListView.Columns.RemoveAt(Columns(i))
                                ListView.Refresh()
                            Next
                        End If
                        'columnas de ancho fijo
                        If Me.AnchoFijo.Checked Then
                            AddFileFixedWithListView(Me.CharToSplit)
                        End If
                    Else
                        MessageBox.Show("El banco seleccionado no tiene una configuracion almacenada", "No existen datos", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    End If
                End If
            End If
        Else
            MessageBox.Show("Por favor seleccione el archivo a cargar", "No existen datos", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            RemoveHandler FinancialGroup.SelectedIndexChanged, AddressOf FinancialGroup_SelectedIndexChanged
            Me.LoadBanks(True)
            AddHandler FinancialGroup.SelectedIndexChanged, AddressOf FinancialGroup_SelectedIndexChanged

            Exit Sub
        End If
    End Sub
    Private Sub SaveBankConfiguration(ByVal BankId As Integer)
        Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & strUdlFile
        objDb.SPName = "Sp_SaveBankConfiguration"

        oParams = New Collection

        AddParameter("@BankId", DbType.String, BankId)
        AddParameter("@InitRead", DbType.String, Me.InitRow.Text)
        AddParameter("@SplitChar", DbType.String, Me.CharToSplit)
        AddParameter("@ColumnsOmit", DbType.String, Me.ColumnsNoImport)
        objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDb.ExecuteSP(oParams) = False Then
            MessageBox.Show("Imposible almacenar la configuracion" & objDb.ErrorDescription, "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub AnchoFijo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AnchoFijo.CheckedChanged
        Dim Fixed As New FixedWith
        Dim Columns As String

        Fixed.Openfile(Me.File.Text)
        Fixed.ShowDialog()

        Columns = Fixed.getColumns()
        If Columns <> "" Then
            CharToSplit = Columns
            AddFileFixedWithListView(Columns)
        End If
    End Sub

    Function AddFileFixedWithListView(ByVal Colums As String)
        Dim MyStream As New StreamReader(Me.File.Text)
        Dim i, j, k
        Dim RowArray() As String
        Dim ListItem As ListViewItem
        Me.ListView.Clear()
        ListView.FullRowSelect = True


        For i = 0 To GetNumLinesArchive(Me.File.Text) - 1
            RowArray = SplitColumns(MyStream.ReadLine(), Colums)
            If i = 0 Then
                For k = 0 To UBound(RowArray)
                    ListView.View = View.Details
                    ListView.Columns.Add(RowArray(k), CInt(RowArray(k).Length) + 100, HorizontalAlignment.Left)

                Next k
            Else

                For j = 0 To UBound(RowArray)
                    If j = 0 Then
                        ListItem = ListView.Items.Add(RowArray(j))
                    Else
                        ListItem.SubItems.Add(RowArray(j))
                    End If
                Next j
            End If
        Next
        MyStream.Close()
    End Function

    Private Function SplitColumns(ByVal Line As String, ByVal Columns As String) As String()
        Dim StringArray() As String
        Dim j
        Dim NumberColumns() As String

        Columns = "0," & Columns & "," & Line.Length

        NumberColumns = Split(Columns, ",")
        For j = 0 To NumberColumns.Length - 2
            ReDim Preserve StringArray(j)
            'MsgBox(Line.Substring(CInt(NumberColumns(j)), CInt(NumberColumns(j + 1) - NumberColumns(j))))
            StringArray.SetValue(Line.Substring(CInt(NumberColumns(j)), CInt(NumberColumns(j + 1) - NumberColumns(j))), j)

        Next

        Return StringArray
    End Function
End Class
