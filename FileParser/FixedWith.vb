Imports System.IO

Public Class FixedWith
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
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents mainPanel As System.Windows.Forms.Panel
    Friend WithEvents previewPB As System.Windows.Forms.PictureBox
    Friend WithEvents previewPanel As System.Windows.Forms.Panel
    Friend WithEvents rulerPB As System.Windows.Forms.PictureBox
    Friend WithEvents ColumnBreaks As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.mainPanel = New System.Windows.Forms.Panel()
        Me.rulerPB = New System.Windows.Forms.PictureBox()
        Me.previewPanel = New System.Windows.Forms.Panel()
        Me.previewPB = New System.Windows.Forms.PictureBox()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.ColumnBreaks = New IntegraMenuUserC.uscLabel()
        Me.mainPanel.SuspendLayout()
        CType(Me.rulerPB, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.previewPanel.SuspendLayout()
        CType(Me.previewPB, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'mainPanel
        '
        Me.mainPanel.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.mainPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.mainPanel.Controls.Add(Me.rulerPB)
        Me.mainPanel.Controls.Add(Me.previewPanel)
        Me.mainPanel.Location = New System.Drawing.Point(10, 18)
        Me.mainPanel.Name = "mainPanel"
        Me.mainPanel.Size = New System.Drawing.Size(837, 481)
        Me.mainPanel.TabIndex = 3
        '
        'rulerPB
        '
        Me.rulerPB.Location = New System.Drawing.Point(0, 0)
        Me.rulerPB.Name = "rulerPB"
        Me.rulerPB.Size = New System.Drawing.Size(72, 48)
        Me.rulerPB.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.rulerPB.TabIndex = 2
        Me.rulerPB.TabStop = False
        '
        'previewPanel
        '
        Me.previewPanel.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.previewPanel.AutoScroll = True
        Me.previewPanel.Controls.Add(Me.previewPB)
        Me.previewPanel.Location = New System.Drawing.Point(0, 65)
        Me.previewPanel.Name = "previewPanel"
        Me.previewPanel.Size = New System.Drawing.Size(837, 406)
        Me.previewPanel.TabIndex = 1
        '
        'previewPB
        '
        Me.previewPB.Location = New System.Drawing.Point(0, 0)
        Me.previewPB.Name = "previewPB"
        Me.previewPB.Size = New System.Drawing.Size(96, 72)
        Me.previewPB.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.previewPB.TabIndex = 0
        Me.previewPB.TabStop = False
        '
        'ColumnBreaks
        '
        Me.ColumnBreaks.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ColumnBreaks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ColumnBreaks.Location = New System.Drawing.Point(10, 508)
        Me.ColumnBreaks.Name = "ColumnBreaks"
        Me.ColumnBreaks.Size = New System.Drawing.Size(837, 27)
        Me.ColumnBreaks.TabIndex = 5
        Me.ColumnBreaks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'FixedWith
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.ClientSize = New System.Drawing.Size(856, 542)
        Me.Controls.Add(Me.ColumnBreaks)
        Me.Controls.Add(Me.mainPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(558, 381)
        Me.Name = "FixedWith"
        Me.ShowInTaskbar = False
        Me.Text = "Importar Archivo tamaño fijo"
        Me.mainPanel.ResumeLayout(False)
        Me.mainPanel.PerformLayout()
        CType(Me.rulerPB, System.ComponentModel.ISupportInitialize).EndInit()
        Me.previewPanel.ResumeLayout(False)
        Me.previewPanel.PerformLayout()
        CType(Me.previewPB, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private rects As New ArrayList
    Private selections As New SortedList
    Private prevColumn As Integer
    Private prevClip As Rectangle
    Private charWidth As Integer
    Private fileName As String
    Private ColumnsString As String

    Private Sub ImportFile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        OpenFileDialog1.Filter = "Text Files (*.txt)|*.txt"
        OpenFileDialog1.Title = "Select a Fixed Width Text File to Import"
        If OpenFileDialog1.ShowDialog = DialogResult.OK Then
            selections.Clear()
            DisplayBreaks()
            fileName = OpenFileDialog1.FileName
            DisplayFile(fileName, 10)
        End If
    End Sub

    Public Sub Openfile(ByVal File As String)
        selections.Clear()
        DisplayBreaks()
        fileName = File
        DisplayFile(fileName, 15)
    End Sub

    Private Sub DisplayFile(ByVal filename As String, ByVal textSize As Integer)
        ' build a file preview and determine longest line width
        Dim i As Integer, j As Integer
        Dim fileLine As String
        Dim maxWidth As Integer
        Dim sr As New StreamReader(filename)
        Dim sb As New System.Text.StringBuilder
        fileLine = sr.ReadLine
        While Not IsNothing(fileLine)
            i = i + 1
            If i <= 25 Then
                sb.Append(fileLine & vbCrLf)
            End If

            If fileLine.Length > maxWidth Then
                maxWidth = fileLine.Length
            End If

            fileLine = sr.ReadLine
        End While
        sr.Close()
        Dim fileContents As String = sb.ToString

        ' set the FIXED WIDTH FONT and SIZE
        'Dim stringFont As New Font("verdana", 3, FontStyle.Regular, GraphicsUnit.Millimeter, textSize)
        Dim StringFont As New Font("Lucida Console", 4, FontStyle.Regular, GraphicsUnit.Millimeter, textSize)
        'Dim stringFont As New Font("SansSerif", textSize)

        Dim sf As New StringFormat
        sf.FormatFlags = StringFormatFlags.NoWrap

        ' figure out how tall things are with are font above
        Dim g As Graphics = rulerPB.CreateGraphics
        Dim rulerTop As Integer = g.MeasureString("X", stringFont).Height + 3
        Dim strSize As SizeF = g.MeasureString(fileContents, stringFont, New PointF(0, 0), sf)
        charWidth = g.MeasureString("X", stringFont).Width
        g.Dispose()

        ' build the file preview bitmap
        Dim preview As New Bitmap(CInt(strSize.Width), CInt(strSize.Height))
        Dim previewG = Graphics.FromImage(preview)
        previewG.Clear(previewPB.BackColor)
        previewG.DrawString(fileContents, stringFont, Brushes.Black, 0, 0)
        previewG.dispose()

        ' build the character ruler bitmap
        Dim ruler As New Bitmap(CInt(strSize.Width), rulerTop + 13)
        Dim rulerG As Graphics = Graphics.FromImage(ruler)
        rulerG.Clear(rulerPB.BackColor)

        ' build a character range for each column in the file
        ' the SetMeasurableCharacterRanges() function has 
        ' an UNDOCUMENTED limit of 32 ranges per call
        ' thus the shenanigans below...
        ' add all the resulting character bounding boxes
        ' to our regions arraylist
        Dim layoutRect As New RectangleF(0, 0, ruler.Width + 1, ruler.Height + 1)
        Dim rgn As Region
        Const maxRanges As Integer = 32
        Dim ranges() As CharacterRange
        fileLine = New String("X", maxWidth)
        Dim regions As New ArrayList
        For i = 0 To fileLine.Length - 1 Step maxRanges
            If i + maxRanges <= fileLine.Length Then
                ReDim ranges(maxRanges - 1)
            Else
                ReDim ranges(fileLine.Length - i - 1)
            End If

            For j = 0 To ranges.GetUpperBound(0)
                ranges(j) = New CharacterRange(i + j, 1)
            Next j
            sf = New StringFormat
            sf.FormatFlags = StringFormatFlags.NoWrap
            sf.SetMeasurableCharacterRanges(ranges)
            regions.AddRange(rulerG.MeasureCharacterRanges(fileLine, stringFont, layoutRect, sf))
        Next i
        rects = New ArrayList
        For Each rgn In regions
            rects.Add(rgn.GetBounds(rulerG))
        Next

        ' draw our character column ruler
        Dim rectF As RectangleF
        Dim tickHeight As Integer
        For i = 0 To regions.Count - 1
            rectF = CType(regions(i), Region).GetBounds(rulerG)
            If rectF.Width > 0 Then
                rulerG.DrawLine(Pens.Black, rectF.X, rulerTop + 12, rectF.X + rectF.Width, rulerTop + 12)
                If i Mod 10 = 0 Then
                    tickHeight = 15
                    If i <> 0 Then
                        rulerG.DrawString(i, stringFont, Brushes.Black, rectF.X - rulerG.MeasureString(i, stringFont).Width / 2, 3)
                    End If
                ElseIf i Mod 5 = 0 Then
                    tickHeight = 10
                Else
                    tickHeight = 5
                End If
                If i <> 0 Then
                    rulerG.DrawLine(Pens.Black, rectF.X, rulerTop + 12, rectF.X, rulerTop + 12 - tickHeight)
                End If
            End If
        Next
        stringFont.Dispose()
        rulerG.Dispose()

        ' assign our bitmaps to the pictureboxes
        ' and reset their locations
        ' adjust the height of Panel2 with respect
        ' to the height of our ruler

        rulerPB.Location = New Point(0, 0)
        rulerPB.Image = ruler
        previewPanel.AutoScrollPosition = New Point(0, 0)
        previewPB.Location = New Point(0, 0)
        previewPB.Image = preview
        previewPanel.Top = rulerPB.Height
        previewPanel.Height = mainPanel.Height - rulerPB.Height
    End Sub

    Private Sub previewPB_LocationChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles previewPB.LocationChanged
        ' keep the ruler in sync with the file preview
        rulerPB.Left = previewPB.Left
    End Sub

    Private Sub previewPB_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles previewPB.MouseDown
        ' clip the cursor to the main panel
        ' erase break if there is one, draw line on break 
        ' snap the cursor to the break
        If e.Button = MouseButtons.Left Then
            prevClip = Cursor.Clip
            Dim clipRect As Rectangle = mainPanel.RectangleToScreen(New Rectangle(0.5 * charWidth, 0, mainPanel.Width - (1.5 * charWidth), mainPanel.Height))
            Cursor.Clip = clipRect
            Dim column As Integer = GetColumn(e.X, e.Y)
            If column <> -1 Then
                If selections.Contains(column) Then
                    selections.Remove(column)
                End If
                previewPB.Refresh()
                Dim p As Point = New Point(DrawReversibleLine(column), Cursor.Position.Y)
                Cursor.Position = p
            End If
            prevColumn = column
        End If
    End Sub

    Private Sub previewPB_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles previewPB.MouseMove
        ' if we have move over a new column
        ' then erase the previous line
        ' and draw a new line at the new column
        If e.Button = MouseButtons.Left Then
            If prevColumn <> -1 Then
                Dim column As Integer = GetColumn(e.X, e.Y)
                If (column <> -1) AndAlso (column <> prevColumn) Then
                    DrawReversibleLine(prevColumn)
                    prevColumn = column
                    DrawReversibleLine(column)
                End If
            End If
        End If
    End Sub

    Private Sub previewPB_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles previewPB.MouseUp
        ' Left Click: if we let go over a valid column then add a new break if necessary
        ' Right Click: if we let go over a valid column then remove that break
        If e.Button = MouseButtons.Left Then
            Cursor.Clip = prevClip
            If prevColumn <> -1 Then
                DrawReversibleLine(prevColumn)
                If Not selections.Contains(prevColumn) Then
                    selections.Add(prevColumn, Nothing)
                    previewPB.Refresh()
                End If
            End If
        ElseIf e.Button = MouseButtons.Right Then
            Dim column As Integer = GetColumn(e.X, e.Y)
            If column <> -1 Then
                If selections.Contains(column) Then
                    selections.Remove(column)
                    previewPB.Refresh()
                End If
            End If
        End If
        DisplayBreaks()
    End Sub

    Private Sub previewPB_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles previewPB.Paint
        ' draw all the column breaks
        Dim column As Integer
        Dim rectf As RectangleF
        For Each column In selections.Keys
            rectf = rects(column)
            e.Graphics.DrawLine(Pens.DarkOrange, rectf.X + rectf.Width, 0, rectf.X + rectf.Width, previewPB.Height)
        Next
    End Sub

    Private Function DrawReversibleLine(ByVal column As Integer) As Integer
        ' draw a reversible line at the right edge of the column
        ' that spans the height of the main panel
        Dim rectF As RectangleF = rects(column)
        Dim p As Point = previewPB.PointToScreen(New Point(rectF.Right, 0))
        Dim rect As Rectangle = mainPanel.RectangleToScreen(New Rectangle(0, 0, mainPanel.Width, mainPanel.Height - 1))
        ControlPaint.DrawReversibleLine(New Point(p.X, rect.Top), New Point(p.X, rect.Bottom), mainPanel.BackColor)
        Return p.X
    End Function

    Private Function GetColumn(ByVal x As Integer, ByVal y As Integer) As Integer
        ' these coords are CLIENT coords with respect to previewPB
        ' figure out what column the mouse is over, -1 if none
        Dim rect As RectangleF
        Dim column As Integer
        For Each rect In rects
            If rect.Width > 0 Then
                If x >= rect.X And x <= rect.X + rect.Width Then
                    column = rects.IndexOf(rect)
                    Dim middle As Integer = rect.X + rect.Width / 2
                    If x < middle Then
                        If column > 0 Then
                            column = column - 1
                        End If
                    End If
                    Return column
                End If
            End If
        Next
        Return -1
    End Function

    Private Sub DisplayBreaks()
        ' for information purposes, display the breaks in a label
        Dim column As Integer
        Dim breaks As New System.Text.StringBuilder("Separadores de Columnas: ")
        If selections.Count > 0 Then
            For Each column In selections.Keys
                breaks.Append((column + 1).ToString("00") & ", ")
            Next
            breaks.Remove(breaks.Length - 2, 2)
        End If
        ColumnBreaks.Text = breaks.ToString
        Me.ColumnsString = Trim(Mid(breaks.ToString, 25))
    End Sub

    Public Property getColumns() As String
        Get
            Return Me.ColumnsString
        End Get
        Set(ByVal Value As String)
            Me.ColumnsString = Value
        End Set
    End Property


    
   
   
End Class
