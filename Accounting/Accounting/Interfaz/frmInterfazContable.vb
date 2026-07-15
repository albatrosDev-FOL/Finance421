Imports DB_Component_V2
Imports System
Imports System.IO
Imports System.Text
Imports BackOffice.Backoffice
Imports System.Windows.Forms

Namespace Accounting

    Public Class frmInterfazContable
        ' Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase
        Private frmPrim As frmMain
        Private objParameters1 As Collection
        Private intCompany As Integer
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents optComision As System.Windows.Forms.RadioButton
        Friend WithEvents optContable As System.Windows.Forms.RadioButton
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Public Event Desechar(ByVal TagID As Integer)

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
        Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdGenera As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtArchivo As System.Windows.Forms.TextBox
        Friend WithEvents cmdArchivo As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents datHora As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtProducto As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmInterfazContable))
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.cmdGenera = New IntegraMenuUserC.uscIntegraBoton()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtProducto = New System.Windows.Forms.TextBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.datHora = New System.Windows.Forms.DateTimePicker()
        Me.cmdArchivo = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtArchivo = New System.Windows.Forms.TextBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.optComision = New System.Windows.Forms.RadioButton()
        Me.optContable = New System.Windows.Forms.RadioButton()
        Me.grbPeriod.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.SuspendLayout
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"),System.Windows.Forms.ImageListStreamer)
        Me.imageList1.Images.SetKeyName(0, "add.png")
        Me.imageList1.Images.SetKeyName(1, "back.png")
        Me.imageList1.Images.SetKeyName(2, "cancel.png")
        Me.imageList1.Images.SetKeyName(3, "delete.png")
        Me.imageList1.Images.SetKeyName(4, "edit.png")
        Me.imageList1.Images.SetKeyName(5, "i.png")
        Me.imageList1.Images.SetKeyName(6, "next.png")
        Me.imageList1.Images.SetKeyName(7, "play.png")
        Me.imageList1.Images.SetKeyName(8, "save.png")
        Me.imageList1.Images.SetKeyName(9, "search.png")
        Me.imageList1.Images.SetKeyName(10, "settings.png")
        '
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.cmdGenera)
        Me.grbPeriod.Controls.Add(Me.lblInitial)
        Me.grbPeriod.Controls.Add(Me.lblFinal)
        Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
        Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
        Me.grbPeriod.Location = New System.Drawing.Point(2, 60)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Size = New System.Drawing.Size(168, 169)
        Me.grbPeriod.TabIndex = 0
        Me.grbPeriod.TabStop = false
        Me.grbPeriod.Text = "Generación Manual"
        '
        'cmdGenera
        '
        Me.cmdGenera.Location = New System.Drawing.Point(87, 123)
        Me.cmdGenera.Name = "cmdGenera"
        Me.cmdGenera.Size = New System.Drawing.Size(75, 23)
        Me.cmdGenera.TabIndex = 2
        Me.cmdGenera.Text = "Generar"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(16, 53)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(38, 13)
        Me.lblInitial.TabIndex = 4
        Me.lblInitial.Text = "Desde"
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(16, 79)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(35, 13)
        Me.lblFinal.TabIndex = 3
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(64, 73)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(88, 20)
        Me.dtpFinalDate.TabIndex = 1
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(64, 47)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
        Me.dtpInitialDate.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtProducto)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.datHora)
        Me.GroupBox1.Controls.Add(Me.cmdArchivo)
        Me.GroupBox1.Controls.Add(Me.txtArchivo)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.cmdAceptar)
        Me.GroupBox1.Location = New System.Drawing.Point(176, 117)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(580, 112)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Parametrización automática"
        '
        'txtProducto
        '
        Me.txtProducto.Location = New System.Drawing.Point(160, 79)
        Me.txtProducto.Name = "txtProducto"
        Me.txtProducto.Size = New System.Drawing.Size(96, 20)
        Me.txtProducto.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(16, 82)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(100, 13)
        Me.Label1.TabIndex = 11
        Me.Label1.Text = "Código de producto"
        '
        'datHora
        '
        Me.datHora.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.datHora.Location = New System.Drawing.Point(160, 53)
        Me.datHora.Name = "datHora"
        Me.datHora.Size = New System.Drawing.Size(96, 20)
        Me.datHora.TabIndex = 2
        '
        'cmdArchivo
        '
        Me.cmdArchivo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdArchivo.Location = New System.Drawing.Point(526, 27)
        Me.cmdArchivo.Name = "cmdArchivo"
        Me.cmdArchivo.Size = New System.Drawing.Size(36, 20)
        Me.cmdArchivo.TabIndex = 1
        Me.cmdArchivo.Text = " ..."
        '
        'txtArchivo
        '
        Me.txtArchivo.Enabled = false
        Me.txtArchivo.Location = New System.Drawing.Point(64, 27)
        Me.txtArchivo.Name = "txtArchivo"
        Me.txtArchivo.Size = New System.Drawing.Size(458, 20)
        Me.txtArchivo.TabIndex = 0
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(16, 59)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(134, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Procesar diariamente a las:"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(16, 31)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(43, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Archivo"
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Location = New System.Drawing.Point(488, 59)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(75, 23)
        Me.cmdAceptar.TabIndex = 4
        Me.cmdAceptar.Text = "Aceptar"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.optComision)
        Me.GroupBox2.Controls.Add(Me.optContable)
        Me.GroupBox2.Location = New System.Drawing.Point(176, 60)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(580, 51)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = false
        '
        'optComision
        '
        Me.optComision.AutoSize = true
        Me.optComision.Location = New System.Drawing.Point(160, 27)
        Me.optComision.Name = "optComision"
        Me.optComision.Size = New System.Drawing.Size(78, 17)
        Me.optComision.TabIndex = 1
        Me.optComision.Text = "Comisiones"
        Me.optComision.UseVisualStyleBackColor = true
        '
        'optContable
        '
        Me.optContable.AutoSize = true
        Me.optContable.Checked = true
        Me.optContable.Location = New System.Drawing.Point(19, 27)
        Me.optContable.Name = "optContable"
        Me.optContable.Size = New System.Drawing.Size(67, 17)
        Me.optContable.TabIndex = 0
        Me.optContable.TabStop = true
        Me.optContable.Text = "Contable"
        Me.optContable.UseVisualStyleBackColor = true
        '
        'frmInterfazContable
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.grbPeriod)
        Me.Name = "frmInterfazContable"
        Me.Size = New System.Drawing.Size(760, 278)
        Me.Controls.SetChildIndex(Me.grbPeriod, 0)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.Controls.SetChildIndex(Me.GroupBox2, 0)
        Me.grbPeriod.ResumeLayout(false)
        Me.grbPeriod.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmInterfazContable_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetCompanyExport"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters1 = New Collection

            AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intCompanyID", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter("@strArchivo", DbType.String, "                                  " & _
            "                                                                             ", _
                ParameterDirection.InputOutput)
            AddParameter("@datHora", DbType.DateTime, Now, ParameterDirection.InputOutput)
            AddParameter("@strProducto", DbType.String, "      ", ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters1) Then

                Me.txtArchivo.Text = objParameters1.Item(3).value()
                Me.datHora.Value = objParameters1.Item(4).value()
                intCompany = objParameters1.Item(2).value()
                Me.txtProducto.Text = objParameters1.Item(5).value()

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If

        End Sub

        Private Sub cmdGenera_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdGenera.Click


            If Me.optContable.Checked = True Then

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_CompanyExport"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters1 = New Collection

                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@intCompanyID", DbType.Int32, Me.intCompany, ParameterDirection.Input)
                AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
                AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
                'AddParameter("@bitManual", DbType.Boolean, True, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters1) Then

                    Dim dsAuxiliar As DataSet
                    dsAuxiliar = objDatabase.Dataset

                    If File.Exists(Me.txtArchivo.Text & ".txt") Then
                        File.Delete(Me.txtArchivo.Text & ".txt")
                    End If

                    Dim sw As StreamWriter = New StreamWriter(Me.txtArchivo.Text & ".txt")

                    Dim row As DataRow

                    For Each row In dsAuxiliar.Tables(0).Rows

                        sw.WriteLine(row.Item("linea"))

                    Next

                    sw.Close()

                    ' tercero   '''''' restamos el VJ_PAGOS_
                    Dim archiTercero As String
                    archiTercero = Mid(Me.txtArchivo.Text, 1, Len(Me.txtArchivo.Text) - 10) & "VJ_TERCE_" & ".txt"

                    If File.Exists(archiTercero) Then
                        File.Delete(archiTercero)
                    End If

                    Dim sw1 As StreamWriter = New StreamWriter(archiTercero)
                    Dim row1 As DataRow

                    For Each row1 In dsAuxiliar.Tables(1).Rows

                        sw1.WriteLine(row1.Item("linea"))

                    Next

                    sw1.Close()


                    MessageBox.Show("Archivo generado", _
                        "Interfaz contable", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Else

                    MessageBox.Show("Error " & objDatabase.ErrorDescription, _
                        "Interfaz contable", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If


            Else

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_ComisionExport"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters1 = New Collection

                AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
                AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
                'AddParameter("@bitManual", DbType.Boolean, True, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters1) Then

                    Dim dsAuxiliar As DataSet
                    dsAuxiliar = objDatabase.Dataset

                    If File.Exists(Me.txtArchivo.Text & ".txt") Then
                        File.Delete(Me.txtArchivo.Text & ".txt")
                    End If

                    Dim sw As StreamWriter = New StreamWriter(Me.txtArchivo.Text & ".txt")

                    Dim row As DataRow

                    For Each row In dsAuxiliar.Tables(0).Rows

                        sw.WriteLine(row.Item("linea"))

                    Next

                    sw.Close()

                    MessageBox.Show("Archivo generado", _
                        "Interfaz contable", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Else

                    MessageBox.Show("Error " & objDatabase.ErrorDescription, _
                        "Interfaz contable", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If

            End If


        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    ' despues quitar
                    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
                    ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True    'salvar
                    ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True    'deshacer
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True    'eliminar
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click


            If Me.optContable.Checked = True Then

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_SetCompanyExport"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters1 = New Collection

                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strArchivo", DbType.String, Me.txtArchivo.Text, ParameterDirection.Input)
                AddParameter("@datHora", DbType.DateTime, Me.datHora.Value, ParameterDirection.Input)
                AddParameter("@strProducto", DbType.String, Me.txtProducto.Text, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters1) Then

                    ' aquí parametrizar el job si se puede

                    MessageBox.Show("Parametrización guardada", _
                        "Interfaz contable", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Else

                    MessageBox.Show("Error " & objDatabase.ErrorDescription, _
                        "Interfaz contable", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If

            Else

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_SetComisionExport"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters1 = New Collection

                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strArchivo", DbType.String, Me.txtArchivo.Text, ParameterDirection.Input)
                AddParameter("@datHora", DbType.DateTime, Me.datHora.Value, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters1) Then

                    ' aquí parametrizar el job si se puede

                    MessageBox.Show("Parametrización guardada", _
                        "Interfaz contable", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Else

                    MessageBox.Show("Error " & objDatabase.ErrorDescription, _
                        "Interfaz contable", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If


            End If

            

        End Sub

        Private Sub cmdArchivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdArchivo.Click

            Dim strArchi As String
            Me.SaveFileDialog1.ShowDialog()
            Me.SaveFileDialog1.DefaultExt = "txt"
            strArchi = Me.SaveFileDialog1.FileName()
            Me.txtArchivo.Text = strArchi

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters1.Add(oParam)

        End Function

        Private Sub optContable_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles optContable.CheckedChanged

            If Me.optContable.Checked = True Then

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetCompanyExport"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters1 = New Collection

                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@intCompanyID", DbType.Int32, 0, ParameterDirection.InputOutput)
                AddParameter("@strArchivo", DbType.String, "                                  " & _
                "                                                                             ", _
                    ParameterDirection.InputOutput)
                AddParameter("@datHora", DbType.DateTime, Now, ParameterDirection.InputOutput)
                AddParameter("@strProducto", DbType.String, "      ", ParameterDirection.InputOutput)

                If objDatabase.ExecuteSP(objParameters1) Then

                    Me.txtArchivo.Text = objParameters1.Item(3).value()
                    Me.datHora.Value = objParameters1.Item(4).value()
                    intCompany = objParameters1.Item(2).value()
                    Me.txtProducto.Visible = True
                    Me.txtProducto.Text = objParameters1.Item(5).value()

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If

            End If


        End Sub


        Private Sub optComision_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles optComision.CheckedChanged

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetComisionExport"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters1 = New Collection

            AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@strArchivo", DbType.String, "                                  " & _
            "                                                                             ", _
                ParameterDirection.InputOutput)
            AddParameter("@datHora", DbType.DateTime, Now, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters1) Then

                Me.txtArchivo.Text = objParameters1.Item(2).value()
                Me.datHora.Value = objParameters1.Item(3).value()
                Me.txtProducto.Visible = False


            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If




        End Sub



    End Class

End Namespace
