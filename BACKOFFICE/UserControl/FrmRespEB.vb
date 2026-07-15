Namespace Backoffice
    Public Class FrmRespEB
        Inherits IntegraMenuUserC.IntegraForm
        Private dicResp As New SortedList()
        Private res_ As String = ""
        Private showResp_ As Boolean = True

        Sub New()
            InitializeComponent()

        End Sub

        Private Sub InitializeComponent()
        Me.ButtonAceptar = New System.Windows.Forms.Button()
        Me.GroupBoxResp = New System.Windows.Forms.GroupBox()
        Me.SuspendLayout
        '
        'ButtonAceptar
        '
        Me.ButtonAceptar.Location = New System.Drawing.Point(1328, 768)
        Me.ButtonAceptar.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.ButtonAceptar.Name = "ButtonAceptar"
        Me.ButtonAceptar.Size = New System.Drawing.Size(149, 55)
        Me.ButtonAceptar.TabIndex = 1
        Me.ButtonAceptar.Text = "Aceptar"
        Me.ButtonAceptar.UseVisualStyleBackColor = true
        '
        'GroupBoxResp
        '
        Me.GroupBoxResp.AutoSize = true
        Me.GroupBoxResp.Location = New System.Drawing.Point(24, 24)
        Me.GroupBoxResp.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.GroupBoxResp.Name = "GroupBoxResp"
        Me.GroupBoxResp.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.GroupBoxResp.Size = New System.Drawing.Size(1453, 734)
        Me.GroupBoxResp.TabIndex = 0
        Me.GroupBoxResp.TabStop = false
        '
        'FrmRespEB
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(16!, 31!)
        Me.AutoScroll = true
        Me.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange
        Me.ClientSize = New System.Drawing.Size(1497, 828)
        Me.Controls.Add(Me.ButtonAceptar)
        Me.Controls.Add(Me.GroupBoxResp)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.MaximizeBox = false
        Me.Name = "FrmRespEB"
        Me.Text = "Responsabilidades y Obligaciones"
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

        Friend WithEvents GroupBoxResp As GroupBox

        Private Sub FrmRespEB_Load(sender As Object, e As EventArgs) Handles MyBase.Load

            Dim responsability As New SortedList()
            responsability = LoadResponsabilities()
            Listitems(responsability)

        End Sub

        Private Sub Listitems(ByVal responsability As SortedList)
            Dim posx As Integer = 15
            Dim posy As Integer = 30
            Dim index As Integer = 1
            For Each resp As DictionaryEntry In responsability
                'LocateLabels(posx, posy, index, resp)
                LocateChecks(posx, posy, index, resp)
                posy += 32
                index += 1
            Next
            If ButtonAceptar.Location.Y < posy Then
                ButtonAceptar.Location = New System.Drawing.Point(ButtonAceptar.Location.X, posy + 30)
            End If

		End Sub

        Private Sub LocateChecks(posx As Integer, posy As Integer, index As Integer, resp As DictionaryEntry)
            Dim chek As New CheckBox()
            chek.AutoSize = True
            chek.Location = New System.Drawing.Point(posx, posy)
            chek.Name = "CheckBox" + index.ToString()
            chek.Size = New System.Drawing.Size(100, 21)
            chek.TabIndex = index
            chek.Tag = resp.Key.ToString()
            chek.UseVisualStyleBackColor = True
            chek.Text= resp.Key.ToString() + " " + resp.Value.ToString()


   '         Dim label As New IntegraMenuUserC.uscLabel()
			'label.Location = New System.Drawing.Point(posx, posy)
			'label.Name = resp.Key.ToString()

			'label.Size = New System.Drawing.Size(550, 21)
			'label.TabIndex = index
			'label.AutoSize = True
			'label.Text = resp.Key.ToString() + " " + resp.Value.ToString()




            Me.GroupBoxResp.Controls.Add(chek)
            If res_.Length > 0 Then
                validateToChecked(chek)
            End If

		End Sub

		Private Sub validateToChecked(chek As CheckBox)
			Dim res() As String
			res = res_.Split(";")
			For Each temp As String In res
				If temp.Equals(chek.Tag.ToString()) Then
					chek.Checked = True
				End If
			Next
		End Sub

		Private Sub LocateLabels(posx As Integer, posy As Integer, index As Integer, resp As DictionaryEntry)
			Dim label As New IntegraMenuUserC.uscLabel()
			label.Location = New System.Drawing.Point(posx, posy)
			label.Name = resp.Key.ToString()

			label.Size = New System.Drawing.Size(550, 21)
			label.TabIndex = index
			label.AutoSize = True
			label.Text = resp.Key.ToString() + " " + resp.Value.ToString()

			Me.GroupBoxResp.Controls.Add(label)
		End Sub

        Private Function LoadResponsabilities() As SortedList
            Dim basictable As New BasicTables.clsBasicTable

            Dim ds As New DataSet(), resp As New SortedList()
            basictable.UdlFileName = gstrBackOfficeUDLName
			ds = basictable.LoadResponsabilities(showResp_)
            For Each dr As DataRow In ds.Tables(0).Rows()
                resp.Add(dr("code").ToString(), dr("name").ToString())
            Next

            Return resp
        End Function

		Friend WithEvents ButtonAceptar As Button

		Public Property Responsabilities As String
			Get
				Return res_
			End Get
			Set(value As String)
				res_ = value
			End Set
		End Property

		Public Property ShowResp As Boolean
			Get
				Return showResp_
			End Get
			Set(value As Boolean)
				showResp_ = value
			End Set
		End Property

        Private Sub ButtonAceptar_Click(sender As Object, e As EventArgs) Handles ButtonAceptar.Click

			res_ = String.Empty

			For Each cont As Control In Me.GroupBoxResp.Controls
				If TypeOf (cont) Is System.Windows.Forms.CheckBox AndAlso CType(cont, CheckBox).Checked Then
					Dim value As String
					value = CType(cont, CheckBox).Tag.ToString()
					res_ += value + ";"
				End If
			Next
			Me.Close()
		End Sub
		
	End Class
End Namespace