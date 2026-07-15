Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Accounting
    Public Class frmGeneraDian
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)

        Private dsCompany As DataSet
        Private frmPrim As frmMain
        Private objParameters As Collection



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
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents cboCompany As System.Windows.Forms.ComboBox
        Friend WithEvents txtNit As System.Windows.Forms.TextBox
        Friend WithEvents txtDigito As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog
        Friend WithEvents txtAno As System.Windows.Forms.TextBox
        Friend WithEvents txtCodepar As System.Windows.Forms.TextBox
        Friend WithEvents txtDireccion As System.Windows.Forms.TextBox
        Friend WithEvents txtActividad As System.Windows.Forms.TextBox
        Friend WithEvents txtCorreo As System.Windows.Forms.TextBox
        Friend WithEvents cmdProcesa As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmGeneraDian))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cmdProcesa = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtCorreo = New System.Windows.Forms.TextBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.txtActividad = New System.Windows.Forms.TextBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.txtDireccion = New System.Windows.Forms.TextBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.txtCodepar = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.txtAno = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtDigito = New System.Windows.Forms.TextBox()
            Me.txtNit = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.cboCompany = New System.Windows.Forms.ComboBox()
            Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cmdProcesa)
            Me.GroupBox1.Controls.Add(Me.txtCorreo)
            Me.GroupBox1.Controls.Add(Me.Label8)
            Me.GroupBox1.Controls.Add(Me.txtActividad)
            Me.GroupBox1.Controls.Add(Me.Label7)
            Me.GroupBox1.Controls.Add(Me.txtDireccion)
            Me.GroupBox1.Controls.Add(Me.Label6)
            Me.GroupBox1.Controls.Add(Me.txtCodepar)
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Controls.Add(Me.txtAno)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtDigito)
            Me.GroupBox1.Controls.Add(Me.txtNit)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.cboCompany)
            Me.GroupBox1.Location = New System.Drawing.Point(1, 58)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(422, 199)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'cmdProcesa
            '
            Me.cmdProcesa.Location = New System.Drawing.Point(341, 172)
            Me.cmdProcesa.Name = "cmdProcesa"
            Me.cmdProcesa.Size = New System.Drawing.Size(75, 21)
            Me.cmdProcesa.TabIndex = 8
            Me.cmdProcesa.Text = "Procesar"
            '
            'txtCorreo
            '
            Me.txtCorreo.Location = New System.Drawing.Point(120, 146)
            Me.txtCorreo.Name = "txtCorreo"
            Me.txtCorreo.Size = New System.Drawing.Size(296, 20)
            Me.txtCorreo.TabIndex = 7
            '
            'Label8
            '
            Me.Label8.Location = New System.Drawing.Point(8, 149)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(100, 21)
            Me.Label8.TabIndex = 19
            Me.Label8.Text = "Correo electrónico"
            '
            'txtActividad
            '
            Me.txtActividad.Location = New System.Drawing.Point(120, 119)
            Me.txtActividad.Name = "txtActividad"
            Me.txtActividad.Size = New System.Drawing.Size(296, 20)
            Me.txtActividad.TabIndex = 6
            '
            'Label7
            '
            Me.Label7.Location = New System.Drawing.Point(8, 118)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(108, 21)
            Me.Label7.TabIndex = 17
            Me.Label7.Text = "Actividad económica"
            '
            'txtDireccion
            '
            Me.txtDireccion.Location = New System.Drawing.Point(120, 93)
            Me.txtDireccion.Name = "txtDireccion"
            Me.txtDireccion.Size = New System.Drawing.Size(296, 20)
            Me.txtDireccion.TabIndex = 5
            '
            'Label6
            '
            Me.Label6.Location = New System.Drawing.Point(8, 97)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(64, 21)
            Me.Label6.TabIndex = 15
            Me.Label6.Text = "Dirección"
            '
            'txtCodepar
            '
            Me.txtCodepar.Location = New System.Drawing.Point(368, 67)
            Me.txtCodepar.Name = "txtCodepar"
            Me.txtCodepar.Size = New System.Drawing.Size(48, 20)
            Me.txtCodepar.TabIndex = 4
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(234, 70)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(128, 21)
            Me.Label5.TabIndex = 13
            Me.Label5.Text = "Código Departamento"
            '
            'txtAno
            '
            Me.txtAno.Location = New System.Drawing.Point(120, 67)
            Me.txtAno.Name = "txtAno"
            Me.txtAno.Size = New System.Drawing.Size(80, 20)
            Me.txtAno.TabIndex = 3
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(8, 70)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(100, 21)
            Me.Label4.TabIndex = 11
            Me.Label4.Text = "Año de proceso"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(270, 46)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(100, 21)
            Me.Label2.TabIndex = 10
            Me.Label2.Text = "Dígito Verificación"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(8, 43)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(40, 21)
            Me.Label1.TabIndex = 9
            Me.Label1.Text = "NIT"
            '
            'txtDigito
            '
            Me.txtDigito.Location = New System.Drawing.Point(376, 43)
            Me.txtDigito.Name = "txtDigito"
            Me.txtDigito.Size = New System.Drawing.Size(40, 20)
            Me.txtDigito.TabIndex = 2
            '
            'txtNit
            '
            Me.txtNit.Location = New System.Drawing.Point(120, 43)
            Me.txtNit.Name = "txtNit"
            Me.txtNit.Size = New System.Drawing.Size(128, 20)
            Me.txtNit.TabIndex = 1
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(8, 16)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(108, 15)
            Me.Label3.TabIndex = 6
            Me.Label3.Text = "Compañía Contable"
            '
            'cboCompany
            '
            Me.cboCompany.Location = New System.Drawing.Point(120, 16)
            Me.cboCompany.Name = "cboCompany"
            Me.cboCompany.Size = New System.Drawing.Size(296, 21)
            Me.cboCompany.TabIndex = 0
            '
            'SaveFileDialog1
            '
            Me.SaveFileDialog1.DefaultExt = "xls"
            '
            'frmGeneraDian
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmGeneraDian"
            Me.Size = New System.Drawing.Size(426, 260)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmGeneraDian_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            ' revisar despues la navegacion
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            dsCompany = New DataSet
            Dim tblCompany As New DataTable("Company")
            tblCompany.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblCompany.Columns.Add("Name", System.Type.GetType("System.String"))
            tblCompany.Columns.Add("Nit", System.Type.GetType("System.String"))
            dsCompany.Tables.Add(tblCompany)

            Dim n As Integer
            Dim nitem As Integer
            For n = 1 To gcolTravelAgencyBranches.Count

                nitem = gcolTravelAgencyBranches.Item(n).ID
                Dim drNewRow As DataRow = dsCompany.Tables("Company").NewRow

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetCompany"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection
                AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intCompanyID", DbType.Int32, 0, ParameterDirection.InputOutput)
                AddParameter("@strCompanyName", DbType.String, "0", ParameterDirection.InputOutput)
                objParameters.Item(3).Size = 100
                AddParameter("@strCompanyNIT", DbType.String, "0", ParameterDirection.InputOutput)
                objParameters.Item(4).Size = 100
                AddParameter("@intTravelAgencyBranchID", DbType.Int32, nitem, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    '''''''''''''''''''''''''''''''''''''
                    'revisar que el id no este ya incluido
                    Dim workRow() As DataRow

                    workRow = dsCompany.Tables("Company").Select("ID='" & _
                        objParameters.Item(2).value & "'")


                    If workRow.GetLength(0) = 0 And objParameters.Item(2).value <> 99999 Then

                        drNewRow("ID") = objParameters.Item(2).value
                        drNewRow("Name") = objParameters.Item(3).value
                        drNewRow("Nit") = objParameters.Item(4).value
                        dsCompany.Tables("Company").Rows.Add(drNewRow)

                    End If
                    workRow = Nothing
                    ''''''''''''''''''''''''''''''''''''''''''''''''''

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If

                objDatabase = Nothing

            Next

            RemoveHandler cboCompany.SelectedValueChanged, AddressOf cboCompany_SelectedValueChanged

            Me.cboCompany.DataSource = dsCompany.Tables(0)
            Me.cboCompany.DisplayMember = "Name"
            Me.cboCompany.ValueMember = "ID"

            AddHandler cboCompany.SelectedValueChanged, AddressOf cboCompany_SelectedValueChanged

            Me.txtNit.Text = dsCompany.Tables(0).Rows(0).Item("Nit")

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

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

        Private Sub cboCompany_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboCompany.SelectedValueChanged

            Dim workRow() As DataRow
            workRow = dsCompany.Tables(0).Select("Id='" & _
                Me.cboCompany.SelectedValue & "'")
            Me.txtNit.Text = workRow(0).Item("Nit")
            workRow = Nothing

        End Sub

        Private Sub cmdProcesa_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdProcesa.Click

            Dim dsResul As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            If mValidate() = True Then
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetInfoDian"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@intCompanyID", DbType.Int32, Me.cboCompany.SelectedValue, ParameterDirection.Input)
                AddParameter("@intAno", DbType.Int32, Val(Me.txtAno.Text), ParameterDirection.Input)
                AddParameter("@intVal1", DbType.Decimal, 0, ParameterDirection.InputOutput)
                AddParameter("@intVal2", DbType.Int32, 0, ParameterDirection.InputOutput)


                If objDatabase.ExecuteSP(objParameters) Then

                    dsResul = objDatabase.Dataset

                    Try

                        Dim oExcel As Object
                        Dim oBook As Object
                        Dim oSheet As Object
                        Dim oSheet2 As Object

                        'Start a new workbook in Excel.
                        oExcel = CreateObject("Excel.Application")
                        oBook = oExcel.Workbooks.Add

                        If Len(txtAno.Text) = 0 Then

                        End If

                        oSheet = oBook.Worksheets(1)
                        oSheet.Range("A1").Value = 1
                        oSheet.Range("B1").Value = CType(Me.txtAno.Text, Integer)
                        oSheet.Range("C1").Value = 31
                        oSheet.Range("D1").Value = CType(Me.txtNit.Text, Decimal)
                        oSheet.Range("E1").Value = CType(Me.txtDigito.Text, Integer)
                        oSheet.Range("F1").Value = Mid(Me.cboCompany.SelectedText, 1, 60)
                        oSheet.Range("G1").Value = CType(Me.txtActividad.Text, Integer)
                        oSheet.Range("H1").Value = Mid(Me.txtDireccion.Text, 1, 40)
                        oSheet.Range("I1").Value = CType(Me.txtCodepar.Text, Integer)
                        oSheet.Range("J1").Value = objParameters.Item(4).value
                        oSheet.Range("K1").Value = objParameters.Item(3).value
                        oSheet.Range("M1").Value = Mid(Me.txtCorreo.Text, 1, 40)

                        oSheet2 = oBook.Worksheets(2)
                        Dim intReg As Integer
                        intReg = 1
                        Dim row As DataRow
                        For Each row In dsResul.Tables(0).Rows

                            oSheet2.Range("A" & Trim(Str(intReg))).Value = row.Item("TipoRegistro")
                            oSheet2.Range("B" & Trim(Str(intReg))).Value = row.Item("Codigo")
                            oSheet2.Range("C" & Trim(Str(intReg))).Value = row.Item("SubCodigo")
                            oSheet2.Range("D" & Trim(Str(intReg))).Value = row.Item("nit")
                            oSheet2.Range("E" & Trim(Str(intReg))).Value = row.Item("digito")
                            oSheet2.Range("F" & Trim(Str(intReg))).Value = row.Item("clase")
                            oSheet2.Range("G" & Trim(Str(intReg))).Value = row.Item("nombre")
                            oSheet2.Range("H" & Trim(Str(intReg))).Value = row.Item("valor1")
                            oSheet2.Range("I" & Trim(Str(intReg))).Value = row.Item("valor2")
                            oSheet2.Range("J" & Trim(Str(intReg))).Value = row.Item("valor3")
                            oSheet2.Range("K" & Trim(Str(intReg))).Value = row.Item("direccion")
                            oSheet2.Range("M" & Trim(Str(intReg))).Value = row.Item("codDian")

                            intReg += 1

                        Next

                        Dim strArchi As String

                        Me.SaveFileDialog1.ShowDialog()
                        Me.SaveFileDialog1.DefaultExt = "xls"
                        strArchi = Me.SaveFileDialog1.FileName()

                        oBook.SaveAs(strArchi)

                        oSheet = Nothing
                        oSheet2 = Nothing
                        oBook = Nothing
                        oExcel.Quit()
                        oExcel = Nothing
                        GC.Collect()

                    Catch ex As Exception

                        MsgBox(ex.Message)

                    End Try

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If

                objDatabase = Nothing
            End If
        End Sub
        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.txtActividad.Text) = 0 Then
                MessageBox.Show("Por favor ingrese el código de la actividad económica", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Return False

                Exit Function
            End If
            If Len(Me.txtAno.Text) = 0 Then
                MessageBox.Show("Falta Digitar el Año de Proceso", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Return False

                Exit Function
            End If

            If Len(Me.txtDigito.Text) = 0 Then
                MessageBox.Show("Por favor ingrese dígito de verificación", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Return False

                Exit Function
            End If

            If Len(Me.txtCodepar.Text) = 0 Then
                MessageBox.Show("Por favor ingrese el código del departamento", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Return False

                Exit Function
            End If
            If Len(Me.cboCompany.Text) = 0 Then
                MessageBox.Show("Por favor seleccione de la lista la Compañía Contable", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Return False

                Exit Function
            End If
            If Len(Me.txtNit.Text) = 0 Then
                MessageBox.Show("Por favor ingrese el Número de NIT", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Return False

                Exit Function
            End If

        End Function

        Private Sub txtNit_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNit.TextChanged

            If Not IsNumeric(txtNit.Text) Then

                MsgBox("El valor debe ser numérico")
                txtNit.Text = ""
                txtNit.Focus()

            End If

        End Sub

        Private Sub txtDigito_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDigito.TextChanged

            If Len(txtDigito.Text) = 1 And IsNumeric(txtDigito.Text) Then
                txtAno.Focus()
            End If
            If Not IsNumeric(txtDigito.Text) Then

                MsgBox("El valor debe ser numérico")
                txtDigito.Text = ""
                txtDigito.Focus()

            End If

        End Sub

        Private Sub txtCodepar_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCodepar.TextChanged

            If Not IsNumeric(txtCodepar.Text) Then

                MsgBox("El valor debe ser numérico")
                txtCodepar.Text = ""
                txtCodepar.Focus()

            End If

        End Sub

        Private Sub txtActividad_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtActividad.TextChanged

            If Not IsNumeric(txtActividad.Text) Then

                MsgBox("El valor debe ser numérico")
                txtActividad.Text = ""
                txtActividad.Focus()

            End If

        End Sub

        Private Sub SaveFileDialog1_FileOk(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles SaveFileDialog1.FileOk

        End Sub
    End Class
End Namespace

