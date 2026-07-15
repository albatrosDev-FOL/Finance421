Imports System.Collections.Generic

Namespace Backoffice
    Public Class InfoCommercialTributary
        Inherits System.Windows.Forms.UserControl

        Public WithEvents GroupBox1 As GroupBox
        Public WithEvents txtNameCom As TextBox
        Public WithEvents ComboBoxEstablismentType As ComboBox
        Public WithEvents txtMatriculaMercantil As TextBox
        Public WithEvents txtDireccion As TextBox
        Public WithEvents txtZona As TextBox
        Public WithEvents ComboBoxCountryComm As ComboBox
        Public WithEvents ComboBoxCityComm As ComboBox
        Public WithEvents GroupBox2 As GroupBox
        Public WithEvents txtNombreComerciante As TextBox
        Public WithEvents GroupBoxInfoCamCom As GroupBox
        Public WithEvents txtRazonSocial As TextBox
        Public WithEvents txtNit As TextBox
        Public WithEvents txtNumMatMercantil As TextBox

        Private Sub InitializeComponent()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.UscLabel2 = New IntegraMenuUserC.uscLabel()
        Me.TextNeighborhood = New System.Windows.Forms.TextBox()
        Me.ComboBoxCityComm = New System.Windows.Forms.ComboBox()
        Me.ComboBoxCountryComm = New System.Windows.Forms.ComboBox()
        Me.txtZona = New System.Windows.Forms.TextBox()
        Me.Label7 = New IntegraMenuUserC.uscLabel()
        Me.txtDireccion = New System.Windows.Forms.TextBox()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.txtMatriculaMercantil = New System.Windows.Forms.TextBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.ComboBoxEstablismentType = New System.Windows.Forms.ComboBox()
        Me.txtNameCom = New System.Windows.Forms.TextBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.ButtonObl = New System.Windows.Forms.Button()
        Me.ButtonResp = New System.Windows.Forms.Button()
        Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
        Me.TextObligaciones = New System.Windows.Forms.TextBox()
        Me.txtNit = New System.Windows.Forms.TextBox()
        Me.txtResponsabilidad = New System.Windows.Forms.TextBox()
        Me.Label12 = New IntegraMenuUserC.uscLabel()
        Me.txtNombreComerciante = New System.Windows.Forms.TextBox()
        Me.Label13 = New IntegraMenuUserC.uscLabel()
        Me.Label14 = New IntegraMenuUserC.uscLabel()
        Me.GroupBoxInfoCamCom = New System.Windows.Forms.GroupBox()
        Me.txtNumMatMercantil = New System.Windows.Forms.TextBox()
        Me.txtRazonSocial = New System.Windows.Forms.TextBox()
        Me.Label20 = New IntegraMenuUserC.uscLabel()
        Me.Label21 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox1.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.GroupBoxInfoCamCom.SuspendLayout
        Me.SuspendLayout
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.UscLabel2)
        Me.GroupBox1.Controls.Add(Me.TextNeighborhood)
        Me.GroupBox1.Controls.Add(Me.ComboBoxCityComm)
        Me.GroupBox1.Controls.Add(Me.ComboBoxCountryComm)
        Me.GroupBox1.Controls.Add(Me.txtZona)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.txtDireccion)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.txtMatriculaMercantil)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.ComboBoxEstablismentType)
        Me.GroupBox1.Controls.Add(Me.txtNameCom)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 2)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.GroupBox1.Size = New System.Drawing.Size(599, 277)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "INFORMACIÓN ESTABLECIMIENTO COMERCIAL"
            '
            'UscLabel2
            '
            Me.UscLabel2.AutoSize = True
            Me.UscLabel2.Location = New System.Drawing.Point(27, 182)
            Me.UscLabel2.Name = "UscLabel2"
            Me.UscLabel2.Size = New System.Drawing.Size(50, 17)
            Me.UscLabel2.TabIndex = 12
            Me.UscLabel2.Text = "Barrio:"
            '
            'TextNeighborhood
            '
            Me.TextNeighborhood.Location = New System.Drawing.Point(323, 177)
            Me.TextNeighborhood.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.TextNeighborhood.Name = "TextNeighborhood"
            Me.TextNeighborhood.Size = New System.Drawing.Size(265, 22)
            Me.TextNeighborhood.TabIndex = 11
            '
            'ComboBoxCityComm
            '
            Me.ComboBoxCityComm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBoxCityComm.FormattingEnabled = True
            Me.ComboBoxCityComm.Location = New System.Drawing.Point(323, 231)
            Me.ComboBoxCityComm.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.ComboBoxCityComm.Name = "ComboBoxCityComm"
            Me.ComboBoxCityComm.Size = New System.Drawing.Size(265, 24)
            Me.ComboBoxCityComm.TabIndex = 8
            '
            'ComboBoxCountryComm
            '
            Me.ComboBoxCountryComm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBoxCountryComm.FormattingEnabled = True
            Me.ComboBoxCountryComm.Location = New System.Drawing.Point(323, 203)
            Me.ComboBoxCountryComm.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.ComboBoxCountryComm.Name = "ComboBoxCountryComm"
            Me.ComboBoxCountryComm.Size = New System.Drawing.Size(265, 24)
            Me.ComboBoxCountryComm.TabIndex = 7
            '
            'txtZona
            '
            Me.txtZona.Location = New System.Drawing.Point(323, 151)
            Me.txtZona.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.txtZona.Name = "txtZona"
            Me.txtZona.Size = New System.Drawing.Size(265, 22)
            Me.txtZona.TabIndex = 6
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(27, 151)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(45, 17)
            Me.Label7.TabIndex = 10
            Me.Label7.Text = "Zona:"
            '
            'txtDireccion
            '
            Me.txtDireccion.Location = New System.Drawing.Point(323, 123)
            Me.txtDireccion.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.txtDireccion.Name = "txtDireccion"
            Me.txtDireccion.Size = New System.Drawing.Size(265, 22)
            Me.txtDireccion.TabIndex = 5
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(27, 238)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(56, 17)
            Me.Label6.TabIndex = 8
            Me.Label6.Text = "Ciudad:"
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(27, 210)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(39, 17)
            Me.Label5.TabIndex = 7
            Me.Label5.Text = "Pais:"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(27, 123)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(71, 17)
            Me.Label4.TabIndex = 6
            Me.Label4.Text = "Direccion:"
            '
            'txtMatriculaMercantil
            '
            Me.txtMatriculaMercantil.Location = New System.Drawing.Point(323, 95)
            Me.txtMatriculaMercantil.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.txtMatriculaMercantil.Name = "txtMatriculaMercantil"
            Me.txtMatriculaMercantil.Size = New System.Drawing.Size(265, 22)
            Me.txtMatriculaMercantil.TabIndex = 4
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(27, 95)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(184, 17)
            Me.Label3.TabIndex = 4
            Me.Label3.Text = "Numero matricula mercantil:"
            '
            'ComboBoxEstablismentType
            '
            Me.ComboBoxEstablismentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBoxEstablismentType.FormattingEnabled = True
            Me.ComboBoxEstablismentType.Location = New System.Drawing.Point(323, 65)
            Me.ComboBoxEstablismentType.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.ComboBoxEstablismentType.Name = "ComboBoxEstablismentType"
            Me.ComboBoxEstablismentType.Size = New System.Drawing.Size(265, 24)
            Me.ComboBoxEstablismentType.TabIndex = 3
            '
            'txtNameCom
            '
            Me.txtNameCom.Location = New System.Drawing.Point(323, 37)
            Me.txtNameCom.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.txtNameCom.Name = "txtNameCom"
            Me.txtNameCom.Size = New System.Drawing.Size(265, 22)
            Me.txtNameCom.TabIndex = 2
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(27, 65)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(162, 17)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Tipo de establecimiento:"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(27, 37)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(271, 17)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Nombre del establecimiento del comercio:"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.ButtonObl)
            Me.GroupBox2.Controls.Add(Me.ButtonResp)
            Me.GroupBox2.Controls.Add(Me.UscLabel1)
            Me.GroupBox2.Controls.Add(Me.TextObligaciones)
            Me.GroupBox2.Controls.Add(Me.txtNit)
            Me.GroupBox2.Controls.Add(Me.txtResponsabilidad)
            Me.GroupBox2.Controls.Add(Me.Label12)
            Me.GroupBox2.Controls.Add(Me.txtNombreComerciante)
            Me.GroupBox2.Controls.Add(Me.Label13)
            Me.GroupBox2.Controls.Add(Me.Label14)
            Me.GroupBox2.Location = New System.Drawing.Point(3, 283)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.GroupBox2.Size = New System.Drawing.Size(648, 134)
            Me.GroupBox2.TabIndex = 14
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "INFORMACIÓN TRIBUTARIA"
            '
            'ButtonObl
            '
            Me.ButtonObl.Location = New System.Drawing.Point(594, 97)
            Me.ButtonObl.Name = "ButtonObl"
            Me.ButtonObl.Size = New System.Drawing.Size(28, 22)
            Me.ButtonObl.TabIndex = 15
            Me.ButtonObl.Text = "..."
            Me.ButtonObl.UseVisualStyleBackColor = True
            '
            'ButtonResp
            '
            Me.ButtonResp.Location = New System.Drawing.Point(594, 95)
            Me.ButtonResp.Name = "ButtonResp"
            Me.ButtonResp.Size = New System.Drawing.Size(28, 22)
            Me.ButtonResp.TabIndex = 14
            Me.ButtonResp.Text = "..."
            Me.ButtonResp.UseVisualStyleBackColor = True
            Me.ButtonResp.Visible = False
            '
            'UscLabel1
            '
            Me.UscLabel1.AutoSize = True
            Me.UscLabel1.Location = New System.Drawing.Point(28, 97)
            Me.UscLabel1.Name = "UscLabel1"
            Me.UscLabel1.Size = New System.Drawing.Size(94, 17)
            Me.UscLabel1.TabIndex = 13
            Me.UscLabel1.Text = "Obligaciones:"
            '
            'TextObligaciones
            '
            Me.TextObligaciones.Location = New System.Drawing.Point(323, 95)
            Me.TextObligaciones.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.TextObligaciones.Name = "TextObligaciones"
            Me.TextObligaciones.ReadOnly = True
            Me.TextObligaciones.Size = New System.Drawing.Size(265, 22)
            Me.TextObligaciones.TabIndex = 12
            '
            'txtNit
            '
            Me.txtNit.Location = New System.Drawing.Point(323, 65)
            Me.txtNit.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.txtNit.Name = "txtNit"
            Me.txtNit.Size = New System.Drawing.Size(265, 22)
            Me.txtNit.TabIndex = 10
            '
            'txtResponsabilidad
            '
            Me.txtResponsabilidad.Location = New System.Drawing.Point(323, 95)
            Me.txtResponsabilidad.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.txtResponsabilidad.Name = "txtResponsabilidad"
            Me.txtResponsabilidad.ReadOnly = True
            Me.txtResponsabilidad.Size = New System.Drawing.Size(265, 22)
            Me.txtResponsabilidad.TabIndex = 11
            Me.txtResponsabilidad.Text = "ZZ"
            Me.txtResponsabilidad.Visible = False
            '
            'Label12
            '
            Me.Label12.AutoSize = True
            Me.Label12.Location = New System.Drawing.Point(27, 95)
            Me.Label12.Name = "Label12"
            Me.Label12.Size = New System.Drawing.Size(132, 17)
            Me.Label12.TabIndex = 4
            Me.Label12.Text = "Responsabilidades:"
            Me.Label12.Visible = False
            '
            'txtNombreComerciante
            '
            Me.txtNombreComerciante.Location = New System.Drawing.Point(323, 37)
            Me.txtNombreComerciante.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.txtNombreComerciante.Name = "txtNombreComerciante"
            Me.txtNombreComerciante.Size = New System.Drawing.Size(265, 22)
            Me.txtNombreComerciante.TabIndex = 9
            '
            'Label13
            '
            Me.Label13.AutoSize = True
            Me.Label13.Location = New System.Drawing.Point(27, 65)
            Me.Label13.Name = "Label13"
            Me.Label13.Size = New System.Drawing.Size(34, 17)
            Me.Label13.TabIndex = 1
            Me.Label13.Text = "NIT:"
            '
            'Label14
            '
            Me.Label14.AutoSize = True
            Me.Label14.Location = New System.Drawing.Point(27, 37)
            Me.Label14.Name = "Label14"
            Me.Label14.Size = New System.Drawing.Size(166, 17)
            Me.Label14.TabIndex = 0
            Me.Label14.Text = "Nombre del comerciante:"
            '
            'GroupBoxInfoCamCom
            '
            Me.GroupBoxInfoCamCom.Controls.Add(Me.txtNumMatMercantil)
            Me.GroupBoxInfoCamCom.Controls.Add(Me.txtRazonSocial)
            Me.GroupBoxInfoCamCom.Controls.Add(Me.Label20)
            Me.GroupBoxInfoCamCom.Controls.Add(Me.Label21)
            Me.GroupBoxInfoCamCom.Location = New System.Drawing.Point(3, 421)
            Me.GroupBoxInfoCamCom.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.GroupBoxInfoCamCom.Name = "GroupBoxInfoCamCom"
            Me.GroupBoxInfoCamCom.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.GroupBoxInfoCamCom.Size = New System.Drawing.Size(648, 107)
            Me.GroupBoxInfoCamCom.TabIndex = 15
            Me.GroupBoxInfoCamCom.TabStop = False
            Me.GroupBoxInfoCamCom.Text = "INFORMACIÓN CAMARA Y COMERCIO"
            '
            'txtNumMatMercantil
            '
            Me.txtNumMatMercantil.Location = New System.Drawing.Point(323, 65)
            Me.txtNumMatMercantil.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.txtNumMatMercantil.Name = "txtNumMatMercantil"
            Me.txtNumMatMercantil.Size = New System.Drawing.Size(265, 22)
            Me.txtNumMatMercantil.TabIndex = 17
            '
            'txtRazonSocial
            '
            Me.txtRazonSocial.Location = New System.Drawing.Point(323, 37)
            Me.txtRazonSocial.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.txtRazonSocial.Name = "txtRazonSocial"
            Me.txtRazonSocial.Size = New System.Drawing.Size(265, 22)
            Me.txtRazonSocial.TabIndex = 16
            '
            'Label20
            '
            Me.Label20.AutoSize = True
            Me.Label20.Location = New System.Drawing.Point(27, 65)
            Me.Label20.Name = "Label20"
            Me.Label20.Size = New System.Drawing.Size(204, 17)
            Me.Label20.TabIndex = 1
            Me.Label20.Text = "Numero de matricula mercantil:"
            '
            'Label21
            '
            Me.Label21.AutoSize = True
            Me.Label21.Location = New System.Drawing.Point(27, 37)
            Me.Label21.Name = "Label21"
            Me.Label21.Size = New System.Drawing.Size(95, 17)
            Me.Label21.TabIndex = 0
            Me.Label21.Text = "Razon Social:"
            '
            'InfoCommercialTributary
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.GroupBoxInfoCamCom)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.Name = "InfoCommercialTributary"
            Me.Size = New System.Drawing.Size(654, 538)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.GroupBoxInfoCamCom.ResumeLayout(false)
        Me.GroupBoxInfoCamCom.PerformLayout
        Me.ResumeLayout(false)

End Sub

        Private Sub InfoCommercialTributary_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            InitializeComponent()
        End Sub

        Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles txtMatriculaMercantil.TextChanged
            onlyNumbers(txtMatriculaMercantil)
        End Sub
        Private Sub onlyNumbers(textComponent As TextBox)
            If (System.Text.RegularExpressions.Regex.IsMatch(textComponent.Text, "[^0-9]")) Then
                MessageBox.Show("Por favor ingrese solo numeros.")
                textComponent.Text = textComponent.Text.Remove(textComponent.Text.Length - 1)
            End If
        End Sub

        Private Sub TextBox14_TextChanged(sender As Object, e As EventArgs) Handles txtNumMatMercantil.TextChanged
            onlyNumbers(txtNumMatMercantil)
        End Sub
        Private Sub onlyAlphanumeric(textComponent As TextBox)



            Dim expr1 As String = "[^a-zA-Z0-9\sáéíóúñ.,_\-\&\/]"

            If (System.Text.RegularExpressions.Regex.IsMatch(textComponent.Text, expr1)) Then
                MessageBox.Show("Por favor ingrese solo caracteres alfanumericos.")
                textComponent.Text = textComponent.Text.Remove(textComponent.Text.Length - 1)
            End If
        End Sub

        Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtNameCom.TextChanged
            onlyAlphanumeric(txtNameCom)
        End Sub

        Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles txtDireccion.TextChanged
            onlyAlphanumeric(txtDireccion)
        End Sub

        Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles txtZona.TextChanged
            onlyAlphanumeric(txtZona)
        End Sub

        Private Sub TextBox8_TextChanged(sender As Object, e As EventArgs) Handles txtNombreComerciante.TextChanged
            onlyAlphanumeric(txtNombreComerciante)
        End Sub

        Private Sub TextBox13_TextChanged(sender As Object, e As EventArgs) Handles txtNit.TextChanged
            onlyNumbers(txtNit)
        End Sub

        'Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs)
        '    onlyAlphanumeric(txtDireccionInfoT)
        'End Sub

        'Private Sub TextBox5_TextChanged(sender As Object, e As EventArgs)
        '    onlyAlphanumeric(txtBarrioSede)
        'End Sub

        Private Sub TextBox12_TextChanged(sender As Object, e As EventArgs) Handles txtRazonSocial.TextChanged
            onlyAlphanumeric(txtRazonSocial)
        End Sub

        'Private Sub TextBox11_TextChanged(sender As Object, e As EventArgs)
        '    onlyAlphanumeric(txtZonaCC)
        'End Sub

        'Private Sub TextBox10_TextChanged(sender As Object, e As EventArgs)
        '    onlyAlphanumeric(txtDireccionCC)
        'End Sub

        'Private Sub TextBox9_TextChanged(sender As Object, e As EventArgs)
        '    onlyAlphanumeric(txtBarrioCC)
        'End Sub

        'Private Sub txtResponsabilidad_TextChanged(sender As Object, e As EventArgs) Handles txtResponsabilidad.TextChanged
        '    Dim expr1 As String = "[^0-9\,]"

        '    txtResponsabilidad.Text = txtResponsabilidad.Text.Replace(" ", "")
        '    If (System.Text.RegularExpressions.Regex.IsMatch(txtResponsabilidad.Text, expr1)) Then
        '        MessageBox.Show("Por favor ingrese solo caracteres numéricos separados por coma.")
        '        txtResponsabilidad.Text = txtResponsabilidad.Text.Remove(txtResponsabilidad.Text.Length - 1)
        '    End If
        'End Sub

        Private Sub ComboBoxCountryComm_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxCountryComm.SelectedIndexChanged
            If ComboBoxCountryComm.SelectedIndex > 0 AndAlso ComboBoxCountryComm.SelectedValue > 0 Then

                Call LoadCitiesByCountry(ComboBoxCountryComm, ComboBoxCityComm)
            Else
                Me.ComboBoxCityComm.DataSource = Nothing

            End If
        End Sub

        Private Sub LoadCitiesByCountry(countries As ComboBox, cities As ComboBox)
            Dim objCities As Cities.clsCities
            Dim objDataSet As DataSet

            Try
                objCities = New Cities.clsCities
                objCities.UdlFileName = gstrBackOfficeUDLName
                objCities.CountryID = countries.SelectedValue
                objDataSet = objCities.ListByCountry
                'RemoveHandler Me.lstCity.SelectedIndexChanged, AddressOf Me.lstCity_SelectedIndexChanged
                cities.DataSource = objDataSet.Tables(0)
                cities.DisplayMember = "Name"
                cities.ValueMember = "IATACode"
                'AddHandler Me.lstCity.SelectedIndexChanged, AddressOf Me.lstCity_SelectedIndexChanged
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            End Try
        End Sub

        'Private Sub ComboBoxCountryInfoTrib_SelectedIndexChanged(sender As Object, e As EventArgs)
        '    If ComboBoxCountryInfoTrib.SelectedIndex > 0 AndAlso ComboBoxCountryInfoTrib.SelectedValue > 0 Then

        '        Call LoadCitiesByCountry(ComboBoxCountryInfoTrib, ComboBoxCityTrib)
        '    Else
        '        Me.ComboBoxCityTrib.DataSource = Nothing

        '    End If
        'End Sub

        'Private Sub ComboBoxCountryInfoCam_SelectedIndexChanged(sender As Object, e As EventArgs)
        '    If ComboBoxCountryInfoCam.SelectedIndex > 0 AndAlso ComboBoxCountryInfoCam.SelectedValue > 0 Then

        '        Call LoadCitiesByCountry(ComboBoxCountryInfoCam, ComboBoxCityCamCom)
        '    Else
        '        Me.ComboBoxCityCamCom.DataSource = Nothing

        '    End If
        'End Sub

        Public WithEvents Label1 As IntegraMenuUserC.uscLabel
        Public WithEvents Label2 As IntegraMenuUserC.uscLabel
        Public WithEvents Label3 As IntegraMenuUserC.uscLabel
        Public WithEvents Label4 As IntegraMenuUserC.uscLabel
        Public WithEvents Label5 As IntegraMenuUserC.uscLabel
        Public WithEvents Label6 As IntegraMenuUserC.uscLabel
        Public WithEvents Label7 As IntegraMenuUserC.uscLabel
        Public WithEvents Label12 As IntegraMenuUserC.uscLabel
        Public WithEvents Label13 As IntegraMenuUserC.uscLabel
        Public WithEvents Label14 As IntegraMenuUserC.uscLabel
        Public WithEvents Label20 As IntegraMenuUserC.uscLabel
        Public WithEvents Label21 As IntegraMenuUserC.uscLabel
        Public WithEvents UscLabel2 As IntegraMenuUserC.uscLabel
        Public WithEvents TextNeighborhood As TextBox
        Public WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Public WithEvents TextObligaciones As TextBox
        Public WithEvents txtResponsabilidad As TextBox
        Friend WithEvents ButtonResp As Button
        Private listTextBox As New List(Of TextBox)
        Private listComboBox As New List(Of ComboBox)
        Public Function ValSectionComplete() As Boolean
            Dim res As Boolean = True
            If Not ValidateSection(GroupBox1, True) AndAlso Not ValidateSection(GroupBox1, False) Then
                MsgBox("La información correspondiente a: " + GroupBox1.Text + " debe estar diligenciada completamente")
                res = False
            Else
                If Not ValidateSection(GroupBox2, True) AndAlso Not ValidateSection(GroupBox2, False) Then
                    MsgBox("La información correspondiente a: " + GroupBox2.Text + " debe estar diligenciada completamente")
                    res = False
                Else
                    If Not ValidateSection(GroupBoxInfoCamCom, True) AndAlso Not ValidateSection(GroupBoxInfoCamCom, False) Then
                        MsgBox("La información correspondiente a: " + GroupBoxInfoCamCom.Text + " debe estar diligenciada completamente")
                        res = False

                    End If
                End If

            End If


            Return res



        End Function
        Private Function ValidateSection(control As Control, checkIsEmpty As Boolean) As Boolean
            Dim val As Boolean = True
            listTextBox = New List(Of TextBox)
            listComboBox = New List(Of ComboBox)
            txtResponsabilidad.Text="ZZ"
            GetTypeControls(control)
            For Each ctrl As TextBox In listTextBox
                If checkIsEmpty AndAlso Not (ctrl.Text = String.Empty) Then
                    val = False
                    Exit For
                ElseIf (ctrl.Text = String.Empty) AndAlso Not checkIsEmpty Then
                    val = False
                    Exit For

                End If
            Next
            For Each ctrl As ComboBox In listComboBox
                If checkIsEmpty AndAlso Not (ctrl.Text = String.Empty) Then
                    val = False
                    Exit For
                ElseIf (ctrl.Text = String.Empty) AndAlso Not checkIsEmpty Then
                    val = False
                    Exit For

                End If
            Next
            Return val
        End Function
        Private Sub GetTypeControls(ocontrolR As System.Windows.Forms.Control)

            For Each c As Control In ocontrolR.Controls
                If TypeOf c Is System.Windows.Forms.TextBox Then
                    listTextBox.Add(c)
                Else
                    If c.Controls.Count > 0 Then
                        GetTypeControls(c)
                    End If
                End If
                If TypeOf c Is System.Windows.Forms.ComboBox Then
                    listComboBox.Add(c)
                Else
                    If c.Controls.Count > 0 Then
                        GetTypeControls(c)
                    End If
                End If
            Next
        End Sub
        Private Sub ButtonResp_Click(sender As Object, e As EventArgs) Handles ButtonResp.Click
            Dim frmrep As New FrmRespEB()
            frmrep.Text = "Responsabilidades"
            If (txtResponsabilidad.Text.Length > 0) Then
                frmrep.Responsabilities = txtResponsabilidad.Text
            End If
            frmrep.ShowDialog()
            txtResponsabilidad.Text = "ZZ"
            'frmrep.Responsabilities
        End Sub

        Friend WithEvents ButtonObl As Button

        Private Sub ButtonObl_Click(sender As Object, e As EventArgs) Handles ButtonObl.Click
            Dim frmrep As New FrmRespEB()
            frmrep.Text = "Obligaciones"
            If (TextObligaciones.Text.Length > 0) Then
                frmrep.Responsabilities = TextObligaciones.Text
            End If
            frmrep.ShowResp = False
            frmrep.ShowDialog()
            TextObligaciones.Text = frmrep.Responsabilities
        End Sub
    End Class
End Namespace
