Imports DB_Component_V2
Imports Integra_Base

Namespace Backoffice
    Public Class frmTravelAgencyBranches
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
        Friend WithEvents lblTravelAgencyBranches As IntegraMenuUserC.uscLabel
        Friend WithEvents cboListTravelAgencyBranches As System.Windows.Forms.ComboBox
        Friend WithEvents pnlBotones As System.Windows.Forms.Panel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        'Friend WithEvents CachedrptUniviajes1 As CachedrptUniviajes
        Friend WithEvents gbBases As System.Windows.Forms.GroupBox
        Friend WithEvents RadioButton2 As System.Windows.Forms.RadioButton
        Friend WithEvents RadioButton1 As System.Windows.Forms.RadioButton
        Friend WithEvents rbHistorico As System.Windows.Forms.RadioButton
        Friend WithEvents rbActual As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents PictureBox1 As PictureBox
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.lblTravelAgencyBranches = New IntegraMenuUserC.uscLabel()
            Me.cboListTravelAgencyBranches = New System.Windows.Forms.ComboBox()
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton()
            Me.pnlBotones = New System.Windows.Forms.Panel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.gbBases = New System.Windows.Forms.GroupBox()
            Me.rbHistorico = New System.Windows.Forms.RadioButton()
            Me.rbActual = New System.Windows.Forms.RadioButton()
            Me.RadioButton1 = New System.Windows.Forms.RadioButton()
            Me.RadioButton2 = New System.Windows.Forms.RadioButton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.PictureBox1 = New System.Windows.Forms.PictureBox()
            Me.pnlBotones.SuspendLayout()
            Me.gbBases.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'lblTravelAgencyBranches
            '
            Me.lblTravelAgencyBranches.AutoSize = True
            Me.lblTravelAgencyBranches.BackColor = System.Drawing.Color.Transparent
            Me.lblTravelAgencyBranches.Location = New System.Drawing.Point(156, 124)
            Me.lblTravelAgencyBranches.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblTravelAgencyBranches.Name = "lblTravelAgencyBranches"
            Me.lblTravelAgencyBranches.Size = New System.Drawing.Size(59, 13)
            Me.lblTravelAgencyBranches.TabIndex = 0
            Me.lblTravelAgencyBranches.Text = "Sucursales"
            '
            'cboListTravelAgencyBranches
            '
            Me.cboListTravelAgencyBranches.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranches.Location = New System.Drawing.Point(156, 141)
            Me.cboListTravelAgencyBranches.Margin = New System.Windows.Forms.Padding(2)
            Me.cboListTravelAgencyBranches.Name = "cboListTravelAgencyBranches"
            Me.cboListTravelAgencyBranches.Size = New System.Drawing.Size(260, 21)
            Me.cboListTravelAgencyBranches.TabIndex = 1
            '
            'cmdOK
            '
            Me.cmdOK.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdOK.Dock = System.Windows.Forms.DockStyle.Right
            Me.cmdOK.Location = New System.Drawing.Point(368, 0)
            Me.cmdOK.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(68, 38)
            Me.cmdOK.TabIndex = 2
            Me.cmdOK.Text = "&Aceptar"
            Me.cmdOK.UseVisualStyleBackColor = False
            '
            'pnlBotones
            '
            Me.pnlBotones.BackColor = System.Drawing.Color.Transparent
            Me.pnlBotones.Controls.Add(Me.cmdOK)
            Me.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlBotones.Location = New System.Drawing.Point(0, 165)
            Me.pnlBotones.Margin = New System.Windows.Forms.Padding(2)
            Me.pnlBotones.Name = "pnlBotones"
            Me.pnlBotones.Size = New System.Drawing.Size(436, 38)
            Me.pnlBotones.TabIndex = 3
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.BackColor = System.Drawing.Color.Transparent
            Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label2.Location = New System.Drawing.Point(147, 7)
            Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(115, 13)
            Me.Label2.TabIndex = 30
            Me.Label2.Text = "ATIG - Finance 4.2.1"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.BackColor = System.Drawing.Color.Transparent
            Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label1.Location = New System.Drawing.Point(156, 27)
            Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(282, 24)
            Me.Label1.TabIndex = 29
            Me.Label1.Text = "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Copyright 1997-2016  ATIG Colombia se reserva todos los derechos"
            '
            'gbBases
            '
            Me.gbBases.BackColor = System.Drawing.Color.Transparent
            Me.gbBases.Controls.Add(Me.rbHistorico)
            Me.gbBases.Controls.Add(Me.rbActual)
            Me.gbBases.Location = New System.Drawing.Point(156, 76)
            Me.gbBases.Margin = New System.Windows.Forms.Padding(2)
            Me.gbBases.Name = "gbBases"
            Me.gbBases.Padding = New System.Windows.Forms.Padding(2)
            Me.gbBases.Size = New System.Drawing.Size(260, 46)
            Me.gbBases.TabIndex = 31
            Me.gbBases.TabStop = False
            Me.gbBases.Text = "Seleccionar Base"
            Me.gbBases.Visible = False
            '
            'rbHistorico
            '
            Me.rbHistorico.AutoSize = True
            Me.rbHistorico.Location = New System.Drawing.Point(148, 20)
            Me.rbHistorico.Margin = New System.Windows.Forms.Padding(2)
            Me.rbHistorico.Name = "rbHistorico"
            Me.rbHistorico.Size = New System.Drawing.Size(66, 17)
            Me.rbHistorico.TabIndex = 1
            Me.rbHistorico.TabStop = True
            Me.rbHistorico.Text = "Histórico"
            Me.rbHistorico.UseVisualStyleBackColor = True
            '
            'rbActual
            '
            Me.rbActual.AutoSize = True
            Me.rbActual.Location = New System.Drawing.Point(32, 20)
            Me.rbActual.Margin = New System.Windows.Forms.Padding(2)
            Me.rbActual.Name = "rbActual"
            Me.rbActual.Size = New System.Drawing.Size(95, 17)
            Me.rbActual.TabIndex = 0
            Me.rbActual.TabStop = True
            Me.rbActual.Text = "En Producción"
            Me.rbActual.UseVisualStyleBackColor = True
            '
            'RadioButton1
            '
            Me.RadioButton1.AutoSize = True
            Me.RadioButton1.Location = New System.Drawing.Point(20, 20)
            Me.RadioButton1.Name = "RadioButton1"
            Me.RadioButton1.Size = New System.Drawing.Size(77, 17)
            Me.RadioButton1.TabIndex = 0
            Me.RadioButton1.TabStop = True
            Me.RadioButton1.Text = "Año Actual"
            Me.RadioButton1.UseVisualStyleBackColor = True
            '
            'RadioButton2
            '
            Me.RadioButton2.AutoSize = True
            Me.RadioButton2.Location = New System.Drawing.Point(162, 20)
            Me.RadioButton2.Name = "RadioButton2"
            Me.RadioButton2.Size = New System.Drawing.Size(66, 17)
            Me.RadioButton2.TabIndex = 1
            Me.RadioButton2.TabStop = True
            Me.RadioButton2.Text = "Histórico"
            Me.RadioButton2.UseVisualStyleBackColor = True
            '
            'GroupBox1
            '
            Me.GroupBox1.BackColor = System.Drawing.Color.Transparent
            Me.GroupBox1.Controls.Add(Me.RadioButton2)
            Me.GroupBox1.Controls.Add(Me.RadioButton1)
            Me.GroupBox1.Location = New System.Drawing.Point(173, 88)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(270, 48)
            Me.GroupBox1.TabIndex = 31
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Seleccionar Base"
            '
            'PictureBox1
            '
            Me.PictureBox1.Image = Global.BackOffice.My.Resources.Resources.logoAITM
            Me.PictureBox1.Location = New System.Drawing.Point(0, 27)
            Me.PictureBox1.Name = "PictureBox1"
            Me.PictureBox1.Size = New System.Drawing.Size(154, 133)
            Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
            Me.PictureBox1.TabIndex = 32
            Me.PictureBox1.TabStop = False
            '
            'frmTravelAgencyBranches
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
            Me.ClientSize = New System.Drawing.Size(436, 203)
            Me.Controls.Add(Me.PictureBox1)
            Me.Controls.Add(Me.gbBases)
            Me.Controls.Add(Me.Label2)
            Me.Controls.Add(Me.Label1)
            Me.Controls.Add(Me.pnlBotones)
            Me.Controls.Add(Me.cboListTravelAgencyBranches)
            Me.Controls.Add(Me.lblTravelAgencyBranches)
            Me.DoubleBuffered = True
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2)
            Me.MaximizeBox = False
            Me.MaximumSize = New System.Drawing.Size(454, 243)
            Me.MinimizeBox = False
            Me.Name = "frmTravelAgencyBranches"
            Me.Text = "Sucursales"
            Me.pnlBotones.ResumeLayout(False)
            Me.gbBases.ResumeLayout(False)
            Me.gbBases.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Private mTravelAgencyBranches As Collection
        Private mintTravelAgencyBranchID As Integer
        Private muestraHistorico As Boolean
        Private mHandleEB As Boolean
        Private mIsService As Boolean


        Public Event EventSalir(ByVal intTravelAgencyBranchID As Integer)
        Private mblnTipoInstancia As Boolean
        Public Event Salir()
        Private mstrUdlFileName As String
        Private objParameters As Collection
        Public Property TravelAgencyBranches() As Collection
            Get
                Return mTravelAgencyBranches
            End Get
            Set(ByVal Value As Collection)
                mTravelAgencyBranches = Value
            End Set
        End Property

        Public Property TravelAgencyBranchID() As Integer
            Get
                Return mintTravelAgencyBranchID
            End Get
            Set(ByVal Value As Integer)
                mintTravelAgencyBranchID = Value
            End Set
        End Property
        Public Property MostrarHistorico() As Boolean
            Get
                Return muestraHistorico
            End Get
            Set(ByVal Value As Boolean)
                muestraHistorico = Value
            End Set
        End Property

        Public Property HandleEB() As Boolean
            Get
                Return mHandleEB
            End Get
            Set(ByVal Value As Boolean)
                mHandleEB = Value
            End Set
        End Property


        Public Property isService() As Boolean
            Get
                Return mIsService
            End Get
            Set(ByVal Value As Boolean)
                mIsService = Value
            End Set
        End Property



        Private Sub frmTravelAgencyBranches_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim dt As New DataTable
            Dim dr As DataRow
            Dim item As Object

            'True es Historico
            'False es actual
            mblnTipoInstancia = Integra_Base.IstoManager.ReadIsto()

            dt.Columns.Add("Id")
            dt.Columns.Add("Name")

            For Each item In Me.TravelAgencyBranches
                dr = dt.NewRow
                dr.Item("Id") = item.Id
                dr.Item("Name") = item.Name
                dt.Rows.Add(dr)
            Next

            Me.cboListTravelAgencyBranches.DataSource = dt
            Me.cboListTravelAgencyBranches.ValueMember = "Id"
            Me.cboListTravelAgencyBranches.DisplayMember = "Name"

            If muestraHistorico Then
                gbBases.Visible = True
            Else
                gbBases.Visible = False
            End If

            RemoveHandler rbHistorico.CheckedChanged, AddressOf rbHistorico_CheckedChanged
            RemoveHandler rbActual.CheckedChanged, AddressOf rbActual_CheckedChanged

            If Integra_Base.IstoManager.ReadIsto() Then
                rbHistorico.Checked = True
                Me.Text += " - Histórico"
            Else
                rbActual.Checked = True
            End If

            cmdOK.Focus()
            AddHandler rbHistorico.CheckedChanged, AddressOf rbHistorico_CheckedChanged
            AddHandler rbActual.CheckedChanged, AddressOf rbActual_CheckedChanged
        End Sub

        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
            If (rbHistorico.Checked And Not Me.Text.Contains("Histórico")) Or (Me.Text.Contains("Histórico") And rbActual.Checked = True) Then
                If rbHistorico.Checked And (String.IsNullOrEmpty(System.Configuration.ConfigurationManager.AppSettings("ConexBOSH").ToString()) Or String.IsNullOrEmpty(System.Configuration.ConfigurationManager.AppSettings("ConexAutH").ToString())) Then
                    Dim frm As PUser.frmConex
                    frm = New PUser.frmConex
                    frm.init(System.Windows.Forms.Application.StartupPath + "\\IntegraMenu.exe.config", "")
                    frm.ConfigurarHistorico = True
                    frm.FechaCorte = GetDateDataQuality()
                    frm.ShowDialog()
                Else
                    If rbHistorico.Checked Then
                        IstoManager.UpdateIsto(System.Windows.Forms.Application.StartupPath + "\\IntegraMenu.exe.config", True)


                    Else
                        IstoManager.UpdateIsto(System.Windows.Forms.Application.StartupPath + "\\IntegraMenu.exe.config", False)
                    End If
                    Dim fileName As String
                    fileName = Application.StartupPath & "\IntegraMenu.exe Relogin"
                    Shell(fileName, vbNormalFocus)
                    Me.Close()
                    Me.Finalize()
                    Application.Exit()
                    rbActual.Checked = False
                End If

                If rbActual.Checked Then
                    IstoManager.UpdateIsto(System.Windows.Forms.Application.StartupPath + "\\IntegraMenu.exe.config", False)
                    Dim fileName As String
                    fileName = Application.StartupPath & "\IntegraMenu.exe Relogin"
                    Shell(fileName, vbNormalFocus)
                    Me.Close()
                    Me.Finalize()
                    Application.Exit()
                End If
            Else
                Dim oReference As New Billing.clsReference
                oReference.UdlFileName = "BackOffice.udl"
                oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
                Dim dsdatos As DataSet

                Dim stringFechaCorte As String = Configuration.ConfigurationManager.AppSettings("DOC").ToString()

                If Not String.IsNullOrEmpty(stringFechaCorte) Then
                    Dim dteFechaCorte As DateTime = CDate(stringFechaCorte)

                    MsgBox("Se esta configurando la Base de Datos histórica por primera vez, este proceso puede tardar varios minutos!", MsgBoxStyle.Information)
                    Me.Cursor = Cursors.WaitCursor
                    dsdatos = oReference.DeleteExtraInfoFromHistoricalDB(dteFechaCorte)

                    If Not IsNothing(dsdatos) Then
                        If dsdatos.Tables.Count <> 0 Then
                            If dsdatos.Tables(0).Rows.Count > 0 Then
                                MsgBox(dsdatos.Tables(0).Rows(0)("Mensaje").ToString())
                                IstoManager.UpdateDOC(System.Windows.Forms.Application.StartupPath + "\\IntegraMenu.exe.config", "")
                            Else
                                MsgBox("Error configurando los datos de la Base Histórica")
                            End If
                        Else
                            MsgBox("Error configurando los datos de la Base Histórica")
                        End If
                    Else
                        MsgBox("Error configurando los datos de la Base Histórica")
                    End If
                End If
                Me.Cursor = Cursors.Default

            End If
            Me.mHandleEB = ValidateEnabledElectronicBilling()
            Me.isService = False 'ValidateISService()
            Me.TravelAgencyBranchID = CType(Me.cboListTravelAgencyBranches.SelectedValue, Integer)
            Me.Close()
        End Sub

        Public Function ValidateEnabledElectronicBilling() As Boolean
            Dim result As Boolean
            Try
                Dim supplier As Integer = 0
                Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
                odb.UDLFile = "BackOffice.udl"
                odb.SPName = "FE_GetEnabledElectronicBilling"
                odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                odb.ExecuteSP()
                Dim dsdatos As New dataset
                dsdatos = odb.Dataset

                If Not IsNothing(dsdatos) Then
                    If dsdatos.Tables.Count > 0 Then
                        If dsdatos.Tables(0).rows.Count > 0 Then
                            result = Convert.ToBoolean(dsdatos.Tables(0).Rows(0)("HandleEB"))
                        End If
                    End If
                End If
                Return result
            Catch ex As Exception
                'MsgBox(ex.Message)
                Throw ex
                'Return False
            End Try
        End Function

        Public Function ValidateISService() As Boolean
            Dim result As Boolean
            Try
                Dim supplier As Integer = 0
                Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
                odb.UDLFile = "BackOffice.udl"
                odb.SPName = "FE_GetEnabledElectronicBilling"
                odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                odb.ExecuteSP()
                Dim dsdatos As New DataSet
                dsdatos = odb.Dataset

                If Not IsNothing(dsdatos) Then
                    If dsdatos.Tables.Count > 0 Then
                        If dsdatos.Tables(0).Rows.Count > 0 Then
                            result = Convert.ToBoolean(dsdatos.Tables(0).Rows(0)("IsService"))
                        End If
                    End If
                End If
                Return result
            Catch ex As Exception
                'MsgBox(ex.Message)
                Throw ex
                'Return False
            End Try
        End Function

        Private Sub rbActual_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbActual.CheckedChanged
            'True es Historico
            'False es actual

            Dim version As Integra_Base.Integra_Base.Integra_Version
            version = New Integra_Base.Integra_Base.Integra_Version()

            If rbActual.Checked = True Then
                If mblnTipoInstancia Then
                    If ValidateOtherInstance() Then
                        MsgBox("Existe una sesión de Finance " & version.Version() & " ejecutandose en modo Histórico. No se permite tener sesiones de Finance en Modo Producción e Histórico." & vbCrLf &
                                "Por favor cierre la otra sesión e inicie de nuevo en la sesión deseada.", MsgBoxStyle.Exclamation)
                        RaiseEvent Salir()
                        Me.Close()
                    End If
                End If
            End If

        End Sub

        Private Sub rbHistorico_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbHistorico.CheckedChanged
            'True es Historico
            'False es actual

            Dim version As Integra_Base.Integra_Base.Integra_Version
            version = New Integra_Base.Integra_Base.Integra_Version()
            If rbHistorico.Checked = True Then
                If Not mblnTipoInstancia Then
                    If ValidateOtherInstance() Then
                        MsgBox("Existe una sesión de Finance " & version.Version() & " ejecutandose en modo Producción. No se permite tener sesiones de Finance en Modo Producción e Histórico." & vbCrLf &
                             "Por favor cierre la otra sesión e inicie de nuevo en la sesión deseada.", MsgBoxStyle.Exclamation)
                        RaiseEvent Salir()
                        Me.Close()
                    End If
                End If
            End If

        End Sub
        Private Function ValidateOtherInstance() As Boolean
            Dim enEjecucion As Boolean
            ' comprobando la cantidad de elementos del array
            enEjecucion = Process.GetProcessesByName("IntegraMenu").Length > 1
            ' comprobando el límite superior del array
            'enEjecucion = Process.GetProcessesByName("IntegraMenu").GetUpperBound(0) > 0
            Return enEjecucion
        End Function

        'Se debe validar en el SP q realmente se este borrando la info de la base historica y no de la base de produccion 
        Private Function GetDateDataQuality() As DateTime
            Dim objEn As New Integra_Base.Integra_Base.Encriptar
            Try
                Dim objConex As New SqlClient.SqlConnection(objEn.DesEncriptarCadena(Configuration.ConfigurationManager.AppSettings("ConexBOS")))
                objConex.Open()

                Dim objcommand As New SqlClient.SqlCommand
                With objcommand
                    .Connection = objConex
                    .CommandType = CommandType.Text
                    .CommandText = "Select CierreDataQ from IniProduccion"
                End With
                Dim objResult As Object
                objResult = objcommand.ExecuteScalar


                Dim dteFechaCorte As DateTime
                If Not IsNothing(objResult) Then
                    dteFechaCorte = CDate(objResult)
                End If
                objConex.Close()
                objConex = Nothing

                Return dteFechaCorte

            Catch ex As Exception


            End Try

        End Function

        Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

        End Sub
    End Class
End Namespace

