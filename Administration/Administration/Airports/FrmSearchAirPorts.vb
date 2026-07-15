Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class FrmsearchAirport
        Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents BttnOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents BttnCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents RdoTodos As System.Windows.Forms.RadioButton
        Friend WithEvents RdoCity As System.Windows.Forms.RadioButton
        Friend WithEvents RdoName As System.Windows.Forms.RadioButton
        Friend WithEvents TxtSearch As System.Windows.Forms.TextBox
        Friend WithEvents RdoCodeIATA As System.Windows.Forms.RadioButton
        Friend WithEvents CmbCities As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.BttnOK = New IntegraMenuUserC.uscIntegraBoton()
            Me.BttnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.CmbCities = New System.Windows.Forms.ComboBox()
            Me.TxtSearch = New System.Windows.Forms.TextBox()
            Me.RdoCodeIATA = New System.Windows.Forms.RadioButton()
            Me.RdoName = New System.Windows.Forms.RadioButton()
            Me.RdoCity = New System.Windows.Forms.RadioButton()
            Me.RdoTodos = New System.Windows.Forms.RadioButton()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'BttnOK
            '
            Me.BttnOK.Location = New System.Drawing.Point(343, 120)
            Me.BttnOK.Name = "BttnOK"
            Me.BttnOK.Size = New System.Drawing.Size(90, 27)
            Me.BttnOK.TabIndex = 1
            Me.BttnOK.Text = "Aceptar"
            '
            'BttnCancel
            '
            Me.BttnCancel.Location = New System.Drawing.Point(460, 120)
            Me.BttnCancel.Name = "BttnCancel"
            Me.BttnCancel.Size = New System.Drawing.Size(90, 27)
            Me.BttnCancel.TabIndex = 2
            Me.BttnCancel.Text = "Cancelar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.CmbCities)
            Me.GroupBox1.Controls.Add(Me.TxtSearch)
            Me.GroupBox1.Controls.Add(Me.RdoCodeIATA)
            Me.GroupBox1.Controls.Add(Me.RdoName)
            Me.GroupBox1.Controls.Add(Me.RdoCity)
            Me.GroupBox1.Controls.Add(Me.RdoTodos)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 3)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(546, 102)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Busqueda Por:"
            '
            'CmbCities
            '
            Me.CmbCities.Location = New System.Drawing.Point(19, 62)
            Me.CmbCities.Name = "CmbCities"
            Me.CmbCities.Size = New System.Drawing.Size(259, 24)
            Me.CmbCities.TabIndex = 4
            Me.CmbCities.Visible = False
            '
            'TxtSearch
            '
            Me.TxtSearch.Location = New System.Drawing.Point(19, 62)
            Me.TxtSearch.Name = "TxtSearch"
            Me.TxtSearch.Size = New System.Drawing.Size(259, 22)
            Me.TxtSearch.TabIndex = 8
            '
            'RdoCodeIATA
            '
            Me.RdoCodeIATA.Location = New System.Drawing.Point(19, 28)
            Me.RdoCodeIATA.Name = "RdoCodeIATA"
            Me.RdoCodeIATA.Size = New System.Drawing.Size(106, 27)
            Me.RdoCodeIATA.TabIndex = 0
            Me.RdoCodeIATA.Text = "Codigo IATA"
            '
            'RdoName
            '
            Me.RdoName.Location = New System.Drawing.Point(134, 28)
            Me.RdoName.Name = "RdoName"
            Me.RdoName.Size = New System.Drawing.Size(87, 27)
            Me.RdoName.TabIndex = 1
            Me.RdoName.Text = "Nombre"
            '
            'RdoCity
            '
            Me.RdoCity.Location = New System.Drawing.Point(256, 28)
            Me.RdoCity.Name = "RdoCity"
            Me.RdoCity.Size = New System.Drawing.Size(77, 27)
            Me.RdoCity.TabIndex = 2
            Me.RdoCity.Text = "Ciudad"
            '
            'RdoTodos
            '
            Me.RdoTodos.Location = New System.Drawing.Point(360, 28)
            Me.RdoTodos.Name = "RdoTodos"
            Me.RdoTodos.Size = New System.Drawing.Size(172, 27)
            Me.RdoTodos.TabIndex = 3
            Me.RdoTodos.Text = "Todos los Registros"
            '
            'FrmsearchAirport
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(562, 160)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.BttnCancel)
            Me.Controls.Add(Me.BttnOK)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "FrmsearchAirport"
            Me.Text = "Busqueda Aereopuertos"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Private mdsAirPort As DataSet
#End Region

#Region "Properties"
        Public Property AirPorts() As DataSet
            Get
                Return mdsAirPort
            End Get
            Set(ByVal Value As DataSet)
                mdsAirPort = Value
            End Set
        End Property
#End Region

        Function ListCountries(Optional ByVal strName As String = "")
            Dim objCountries As New Countries.clsCountries
            Dim dsBT As New DataSet

            Try
                objCountries.UdlFileName = gstrBackOfficeUDLName
                objCountries.Name = strName

                dsBT = objCountries.List

                Me.CmbCities.DataSource = Nothing
                Me.CmbCities.Items.Clear()
                Me.CmbCities.DataSource = dsBT.Tables(0)
                Me.CmbCities.DisplayMember = "Name"
                Me.CmbCities.ValueMember = "IATACode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCountries = Nothing
            End Try
        End Function

        Private Sub BttnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BttnCancel.Click
            Me.AirPorts = Nothing
            Me.Close()
        End Sub

        Private Sub BttnOK_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BttnOK.Click

            If Me.RdoCodeIATA.Checked = False And Me.RdoName.Checked = False And Me.RdoCity.Checked = False And Me.RdoTodos.Checked = False Then
                MessageBox.Show("Debe Selecionar un Criterio de busqueda!!", "Error Búsqueda Aereopuertos", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ElseIf Len(Me.TxtSearch.Text) = 0 And Me.RdoCity.Checked = False And Me.RdoTodos.Checked = False Then
                MessageBox.Show("Debe digitar el valor a buscar!!", "Error Búsqueda Aereopuertos", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                Dim objAirPorts As New AirPorts.clsAirports

                Try

                    With objAirPorts
                        .UdlFileName = gstrBackOfficeUDLName
                        .CountryIataCode = ""
                        .Name = ""
                        .IataCode = ""

                        If Me.RdoCity.Checked = True Then
                            .CountryIataCode = Me.CmbCities.SelectedValue
                        End If

                        If Me.RdoName.Checked = True Then
                            .Name = Trim(Me.TxtSearch.Text)
                        End If

                        If Me.RdoCodeIATA.Checked = True Then
                            .IataCode = Trim(Me.TxtSearch.Text)
                        End If

                        mdsAirPort = .List

                    End With
                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objAirPorts = Nothing
                End Try

                Me.Close()
            End If
        End Sub

        Private Sub FrmsearchAirport_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call ListCountries()
        End Sub

        Private Sub RdoCity_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles RdoCity.Click
            Me.CmbCities.Visible = True
            Me.TxtSearch.Visible = False
        End Sub

        Private Sub RdoTodos_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles RdoTodos.Click
            Me.CmbCities.Visible = False
            Me.TxtSearch.Visible = False
        End Sub

        Private Sub RdoCodeIATA_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles RdoCodeIATA.Click
            Me.CmbCities.Visible = False
            Me.TxtSearch.Visible = True
        End Sub

        Private Sub RdoName_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles RdoName.Click
            Me.CmbCities.Visible = False
            Me.TxtSearch.Visible = True
        End Sub
    End Class

End Namespace
