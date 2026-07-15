Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports ThirdParties

Namespace Administration
    Public Class PersonLegalInfo
        Inherits IntegraMenuUserC.IntegraForm
        Private documentnumber As Int32
        Private stb As StablismentCommercial = New StablismentCommercial
        Private trb As TributaryInfo = New TributaryInfo
        Private cam As CameraInfo = New CameraInfo
        Private exe As IntegraExceptions.clsException
        Private listTextBox As New List(Of TextBox)
        Private listComboBox As New List(Of ComboBox)
        Private memptyControls As Boolean

        Sub New(ByVal thirdpartyid As Int32)
            InitializeComponent()
            documentnumber = thirdpartyid

        End Sub

        Friend WithEvents InfoCommercialTributary1 As BackOffice.Backoffice.InfoCommercialTributary
        Friend WithEvents ButtonSave As Windows.Forms.Button
        Friend WithEvents Button2 As Windows.Forms.Button

        Public Property Stb1 As StablismentCommercial
            Get
                Return stb
            End Get
            Set(value As StablismentCommercial)
                stb = value
            End Set
        End Property

        Public Property Trb1 As TributaryInfo
            Get
                Return trb
            End Get
            Set(value As TributaryInfo)
                trb = value
            End Set
        End Property

        Public Property Cam1 As CameraInfo
            Get
                Return cam
            End Get
            Set(value As CameraInfo)
                cam = value
            End Set
        End Property



        Public Property ValidaControles As Boolean
            Get
                Return mValidaControles
            End Get
            Set(value As Boolean)
                mValidaControles = value
            End Set
        End Property

        Public Property EmptyControls As Boolean
            Get
                Return memptyControls
            End Get
            Set(value As Boolean)
                memptyControls = value
            End Set
        End Property

        Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.ButtonSave = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.errP = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.InfoCommercialTributary1 = New BackOffice.Backoffice.InfoCommercialTributary()
        CType(Me.errP,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
            '
            'ButtonSave
            '
            Me.ButtonSave.Location = New System.Drawing.Point(473, 597)
            Me.ButtonSave.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.ButtonSave.Name = "ButtonSave"
            Me.ButtonSave.Size = New System.Drawing.Size(75, 30)
            Me.ButtonSave.TabIndex = 1
            Me.ButtonSave.Text = "Aceptar"
            Me.ButtonSave.UseVisualStyleBackColor = True
            '
            'Button2
            '
            Me.Button2.Location = New System.Drawing.Point(563, 597)
            Me.Button2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.Button2.Name = "Button2"
            Me.Button2.Size = New System.Drawing.Size(89, 30)
            Me.Button2.TabIndex = 2
            Me.Button2.Text = "Cancelar"
            Me.Button2.UseVisualStyleBackColor = True
            '
            'errP
            '
            Me.errP.ContainerControl = Me
            '
            'InfoCommercialTributary1
            '
            Me.InfoCommercialTributary1.Location = New System.Drawing.Point(16, 15)
            Me.InfoCommercialTributary1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.InfoCommercialTributary1.Name = "InfoCommercialTributary1"
            Me.InfoCommercialTributary1.Size = New System.Drawing.Size(654, 538)
            Me.InfoCommercialTributary1.TabIndex = 0
            '
            'PersonLegalInfo
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.AutoScroll = True
            Me.AutoScrollMargin = New System.Drawing.Size(10, 10)
            Me.AutoScrollMinSize = New System.Drawing.Size(10, 10)
            Me.ClientSize = New System.Drawing.Size(681, 641)
            Me.Controls.Add(Me.Button2)
            Me.Controls.Add(Me.ButtonSave)
            Me.Controls.Add(Me.InfoCommercialTributary1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
            Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
            Me.Name = "PersonLegalInfo"
            Me.Text = "Persona Jurídica"
            CType(Me.errP,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

        Private Sub PersonLegalInfo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            Try
                loadTables()
            Catch ex As Exception
                exe = New IntegraExceptions.clsException()
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        End Sub

        Private Sub loadTables()




            loadCountries(Me.InfoCommercialTributary1.ComboBoxCountryComm)
            'loadCountries(Me.InfoCommercialTributary1.ComboBoxCountryInfoCam)
            'loadCountries(Me.InfoCommercialTributary1.ComboBoxCountryInfoTrib)




            loadstablismentType()

            LoaddatatoControls()

        End Sub

        Private Sub loadCountries(combo As ComboBox)
            Dim objCountries As Countries.clsCountries
            Dim objDataSet As DataSet
            objCountries = New Countries.clsCountries
            objCountries.UdlFileName = gstrBackOfficeUDLName
            objDataSet = objCountries.ListByID




            combo.DataSource = objDataSet.Tables(0)
            combo.DisplayMember = "Name"
            combo.ValueMember = "ID"
        End Sub

        Private Sub LoaddatatoControls()
            Me.InfoCommercialTributary1.txtNameCom.Text = Stb1.Name1
            Me.InfoCommercialTributary1.ComboBoxEstablismentType.SelectedValue = Stb1.Type1
            Me.InfoCommercialTributary1.txtMatriculaMercantil.Text = IIf(Stb1.MerchantNo1 = 0, "", Stb1.MerchantNo1)
            Me.InfoCommercialTributary1.txtDireccion.Text = Stb1.Address1
            Me.InfoCommercialTributary1.txtZona.Text = Stb1.Zone1
            Me.InfoCommercialTributary1.ComboBoxCountryComm.SelectedValue = IIf(IsNothing(Stb1.Country1), -1, IIf(Stb1.Country1.Equals(""), -1, Stb1.Country1))
            Me.InfoCommercialTributary1.ComboBoxCityComm.SelectedValue = IIf(IsNothing(Stb1.City1), -1, IIf(Stb1.City1.Equals(""), -1, Stb1.City1))
            Me.InfoCommercialTributary1.TextNeighborhood.Text = Stb1.Neighborhood

            Me.InfoCommercialTributary1.txtNombreComerciante.Text = trb.Name1
            Me.InfoCommercialTributary1.txtNit.Text = trb.Nit1
            'Me.InfoCommercialTributary1.txtResponsabilidad.Text = trb.Responsabilities
            Me.InfoCommercialTributary1.txtResponsabilidad.Text = "ZZ"
            Me.InfoCommercialTributary1.TextObligaciones.Text = trb.Obligations1


            Me.InfoCommercialTributary1.txtRazonSocial.Text = cam.Name1
            Me.InfoCommercialTributary1.txtNumMatMercantil.Text = cam.Merchant1

        End Sub
        Private Sub loadstablismentType()
            Call gLoadComboBoxWithBasicTables("FE_EstablishmentType", Me.InfoCommercialTributary1.ComboBoxEstablismentType)
            Me.InfoCommercialTributary1.ComboBoxEstablismentType.SelectedIndex = -1
        End Sub





        Private Function convertToDataTable(objDataSet As DataSet, name As String) As DataTable

            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim drRow As DataRow

            dtDataTable = New DataTable(name)
            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)
            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)
            dcDataColumn = Nothing

            If objDataSet.Tables(0).Rows.Count > 1 Then
                drRow = dtDataTable.NewRow
                drRow("ID") = 0
                drRow("Name") = "Seleccione..."
                dtDataTable.Rows.Add(drRow)
            End If

            For intIndex = 0 To objDataSet.Tables(0).Rows.Count - 1
                drRow = dtDataTable.NewRow
                drRow("ID") = objDataSet.Tables(0).Rows(intIndex).Item("ID")
                drRow("Name") = objDataSet.Tables(0).Rows(intIndex).Item("Name")
                dtDataTable.Rows.Add(drRow)
            Next
            Return dtDataTable
        End Function

        Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
            Me.Close()
        End Sub
        Private Function valEmptyControls() As Boolean
            Dim val As Boolean = True
            GetTypeControls(Me)
            For Each ctrl As TextBox In listTextBox
                If (ctrl.Text = String.Empty) Then
                    errP.SetError(ctrl, "Requerido")
                    val = False
                Else
                    errP.SetError(ctrl, "")
                End If

            Next
            For Each ctrl As ComboBox In listComboBox
                If (ctrl.Text = String.Empty) Then
                    errP.SetError(ctrl, "Requerido")
                    val = False
                Else
                    errP.SetError(ctrl, "")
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
        Private Sub ButtonSave_Click(sender As Object, e As EventArgs) Handles ButtonSave.Click
            If ValidaControles Then
                If Not valEmptyControls() Then
                    Return

                Else
                    EmptyControls = True
                End If
            Else
                If Not InfoCommercialTributary1.ValSectionComplete() Then

                    Return
                End If

            End If


            Try



                With Stb1
                    .MstrUdlFileName1 = gstrBackOfficeUDLName
                    .MstrDocumentNumber1 = documentnumber.ToString()
                    .Name1 = InfoCommercialTributary1.txtNameCom.Text

                    .MerchantNo1 = Decimal.Parse(IIf(String.IsNullOrEmpty(InfoCommercialTributary1.txtMatriculaMercantil.Text), "0", InfoCommercialTributary1.txtMatriculaMercantil.Text).ToString())


                    .Address1 = InfoCommercialTributary1.txtDireccion.Text
                    .Zone1 = InfoCommercialTributary1.txtZona.Text
                    If (Not IsNothing(InfoCommercialTributary1.ComboBoxCountryComm.SelectedValue)) Then
                        .Country1 = InfoCommercialTributary1.ComboBoxCountryComm.SelectedValue.ToString()
                    End If
                    If (Not IsNothing(InfoCommercialTributary1.ComboBoxCityComm.SelectedValue)) Then
                        .City1 = InfoCommercialTributary1.ComboBoxCityComm.SelectedValue.ToString()
                    End If
                    If (Not IsNothing(InfoCommercialTributary1.ComboBoxEstablismentType.SelectedValue)) Then
                        .Type1 = Integer.Parse(InfoCommercialTributary1.ComboBoxEstablismentType.SelectedValue.ToString())
                    End If

                    .Neighborhood = InfoCommercialTributary1.TextNeighborhood.Text


                End With
                With trb
                    .MstrUdlFileName1 = gstrBackOfficeUDLName
                    .MstrThirdPartyID1 = documentnumber.ToString()
                    .Name1 = InfoCommercialTributary1.txtNombreComerciante.Text
                    .Nit1 = InfoCommercialTributary1.txtNit.Text
                    .Obligations1 = InfoCommercialTributary1.TextObligaciones.Text
                    .Responsabilities = InfoCommercialTributary1.txtResponsabilidad.Text

                End With

                With cam
                    .MstrUdlFileName1 = gstrBackOfficeUDLName
                    .MstrThirdPartyID1 = documentnumber.ToString()
                    .Name1 = InfoCommercialTributary1.txtRazonSocial.Text
                    .Merchant1 = InfoCommercialTributary1.txtNumMatMercantil.Text



                End With
                Me.Close()

            Catch ex As Exception
                exe = New IntegraExceptions.clsException()
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub





        Friend WithEvents errP As ErrorProvider
        Private components As System.ComponentModel.IContainer
        Private mValidaControles As Boolean = False
    End Class
End Namespace