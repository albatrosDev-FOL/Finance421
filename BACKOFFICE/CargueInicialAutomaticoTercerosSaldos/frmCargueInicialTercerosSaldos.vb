Imports Microsoft.Office.Interop.Excel
Imports System.Collections.Generic
Imports DB_Component_V2
Imports System.IO
Imports CargaAutomaticaTercerosSaldos
Imports System.Runtime.InteropServices

Enum SheetsToRead
    Todas = 0
    Clientes = 1
    Provedores = 2
End Enum

Public Class frmCargueInicialTercerosSaldos

    Private result As List(Of KeyValuePair(Of String, Integer))
    Private msg As String = String.Empty
    Private ndContIsEnable As Boolean
    Private ndCartIsEnable As Boolean
    Private ndDepoIsEnable As Boolean
    Private ndClienteIsEnable As Boolean
    Private ndProveedorIsEnable As Boolean


    Private Sub frmCargueInicialTercerosSaldos_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim dt As New System.Data.DataTable
        Try
            Dim objCargaAut As CargaAutomaticaSaldos

            dt = objCargaAut.Aut_ApplicationLog(1, System.Configuration.ConfigurationManager.AppSettings("ConexBOS").ToString()).Tables(0)


            If CBool(dt.Rows(0).ItemArray(0)) Then
                ndContIsEnable = True
                tvSaldos.Nodes.Item("ndContables").ForeColor = Color.Gray
                tvSaldos.Nodes.Item("ndContables").Text += " (Cargado)"
            End If
            If CBool(dt.Rows(0).ItemArray(1)) Then
                ndCartIsEnable = True
                tvSaldos.Nodes.Item("ndCartera").ForeColor = Color.Gray
                tvSaldos.Nodes.Item("ndCartera").Text += " (Cargado)"
            End If
            If CBool(dt.Rows(0).ItemArray(2)) Then
                ndDepoIsEnable = True
                tvSaldos.Nodes.Item("ndDepositos").ForeColor = Color.Gray
                tvSaldos.Nodes.Item("ndDepositos").Text += " (Cargado)"
            End If

            If CBool(dt.Rows(0).ItemArray(3)) Then
                ndClienteIsEnable = True
                tvSaldos.Nodes.Item("ndClientes").ForeColor = Color.Gray
                tvSaldos.Nodes.Item("ndClientes").Text += " (Cargado)"
            End If

            If CBool(dt.Rows(0).ItemArray(4)) Then
                ndProveedorIsEnable = True
                tvSaldos.Nodes.Item("ndProveedores").ForeColor = Color.Gray
                tvSaldos.Nodes.Item("ndProveedores").Text += " (Cargado)"
            End If


            If Configuration.ConfigurationManager.AppSettings("SI_Cargados").ToString() = "1" Then
                rbSaldos.Visible = False
                gbSaldos.Visible = False
            End If

            tvTerceros.ExpandAll()
            tvTerceros.Nodes.Item("ndVendedores").ForeColor = Color.Gray
            tvTerceros.Nodes.Item("ndTiqueteadores").ForeColor = Color.Gray
        Catch ex As Exception

        End Try



    End Sub

    Private Sub rbTerceros_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbTerceros.CheckedChanged
        If rbTerceros.Checked Then
            gbTerceros.Enabled = True
            gbCriterio.Visible = True
            gbSaldos.Enabled = False
            txtXLS_Path.Text = String.Empty
            If dgvResultado.Rows.Count > 0 Then
                Me.Size = New Size(517, 594)
            End If
        End If
    End Sub

    Private Sub rbSaldos_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbSaldos.CheckedChanged
        If rbSaldos.Checked Then
            Me.Size = New Size(517, 482)
            gbTerceros.Enabled = False
            gbCriterio.Visible = False
            gbSaldos.Enabled = True
            tvTerceros.Nodes.Item("ndProveedores").Checked = False
            tvTerceros.Nodes.Item("ndClientes").Checked = False
            tvTerceros.Nodes.Item("ndClientes").Nodes.Item("ndVendedores").Checked = False
            tvTerceros.Nodes.Item("ndClientes").Nodes.Item("ndTiqueteadores").Checked = False
            txtXLS_Path.Text = String.Empty
        Else
            tvSaldos.Nodes.Item("ndContables").Checked = False
            tvSaldos.Nodes.Item("ndCartera").Checked = False
            tvSaldos.Nodes.Item("ndDepositos").Checked = False
        End If
    End Sub

    Private Sub tvTerceros_NodeMouseClick(sender As System.Object, e As System.Windows.Forms.TreeNodeMouseClickEventArgs) Handles tvTerceros.NodeMouseClick
        If tvTerceros.Nodes.Item("ndClientes").Checked Then
            tvTerceros.Nodes.Item("ndClientes").Nodes.Item("ndVendedores").Checked = True
            tvTerceros.Nodes.Item("ndClientes").Nodes.Item("ndTiqueteadores").Checked = True
        Else
            tvTerceros.Nodes.Item("ndClientes").Nodes.Item("ndVendedores").Checked = False
            tvTerceros.Nodes.Item("ndClientes").Nodes.Item("ndTiqueteadores").Checked = False
        End If
    End Sub

    Private Sub btnCargarPlantilla_Click(sender As System.Object, e As System.EventArgs) Handles btnCargarPlantilla.Click
        ofdXLS.ShowDialog()
        txtXLS_Path.Text = ofdXLS.FileName
        If rbTerceros.Checked And Not txtXLS_Path.Text.Contains("AmadeusPlantillaTerceros.xls") Then
            txtXLS_Path.Text = String.Empty
            MessageBox.Show("Debe cargar la plantilla valida 'AmadeusPlantillaTerceros'!", "Advertencia!", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        ElseIf rbSaldos.Checked And Not txtXLS_Path.Text.Contains("AmadeusPlantillaSaldosIniciales.xlsm") Then
            txtXLS_Path.Text = String.Empty
            MessageBox.Show("Debe cargar la plantilla valida 'AmadeusPlantillaSaldosIniciales.xlsm'!", "Advertencia!", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End If
    End Sub

    Private Sub btnAceptar_Click(sender As System.Object, e As System.EventArgs) Handles btnAceptar.Click
        If txtXLS_Path.Text <> String.Empty Then
            If rbTerceros.Checked And Not tvTerceros.Nodes.Item("ndClientes").Checked And Not tvTerceros.Nodes.Item("ndProveedores").Checked Then
                MessageBox.Show("Debe seleccionar los Terceros a cargar!", "Advertencia!", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                Return
            ElseIf rbSaldos.Checked And Not tvSaldos.Nodes.Item("ndContables").Checked And Not tvSaldos.Nodes.Item("ndCartera").Checked And Not tvSaldos.Nodes.Item("ndDepositos").Checked Then
                If ndContIsEnable And ndCartIsEnable And ndDepoIsEnable Then
                    MessageBox.Show("Ya ingresó los saldos, recuerde que esta operación solo es posible realizarla una(1) vez!" + vbNewLine + vbNewLine + "Para cargar datos adicionales debe hacerlo por los Módulos tradicionales de Finance.", "Advertencia!", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                Else
                    MessageBox.Show("Debe seleccionar los Saldos a cargar!", "Advertencia!", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                End If
                Return
            End If
            If MessageBox.Show("Este proceso puede tardar varios minutos dependiendo de: " & vbCrLf & _
                               "1. La cantidad de información que se vaya a cargar" & vbCrLf & _
                               "2. Cantidad de procesos que se esten ejecutando en paralelo en el Servidor de Base de Datos" & vbCrLf & _
                               "3. Rendimiento del Servidor" & vbCrLf & _
                               "¿Desea continuar?", "Notificación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) = System.Windows.Forms.DialogResult.OK Then
                If txtXLS_Path.Text <> String.Empty Then
                    Me.Cursor = Cursors.WaitCursor
                    Dim toRead As Int32
                    Dim criterio As Int16 = 0

                    If rbTerceros.Checked Then
                        Try
                            If tvTerceros.Nodes.Item("ndClientes").Checked And tvTerceros.Nodes.Item("ndProveedores").Checked Then
                                toRead = SheetsToRead.Todas
                            ElseIf tvTerceros.Nodes.Item("ndClientes").Checked And tvTerceros.Nodes.Item("ndProveedores").Checked = False Then
                                toRead = SheetsToRead.Clientes
                            ElseIf tvTerceros.Nodes.Item("ndClientes").Checked = False And tvTerceros.Nodes.Item("ndProveedores").Checked Then
                                toRead = SheetsToRead.Provedores
                            End If

                            If rbIngresarYactualizar.Checked Then
                                criterio = 2
                            End If
                            result = CargaAutomaticaTerceros.Start(System.Configuration.ConfigurationManager.AppSettings("ConexBOS"), txtXLS_Path.Text, toRead, criterio)

                            If result.Count = 1 And result.Item(0).Value = -1 Then
                                MessageBox.Show(result.Item(0).Key, "Advertencia!", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                                Me.Cursor = Cursors.Default
                                Exit Sub
                            End If

                            Dim value As Int32
                            Dim row As Int16
                            Dim col As String = String.Empty
                            Dim dt As System.Data.DataTable
                            Dim clmHeader As DataColumn = New DataColumn(" ")
                            Dim clmCli As DataColumn = New DataColumn("Clientes")
                            Dim clmVen As DataColumn = New DataColumn("Vendedores")
                            Dim clmTiq As DataColumn = New DataColumn("Tiqueteadores")
                            Dim clmPro As DataColumn = New DataColumn("Proveedores")
                            dt = New System.Data.DataTable
                            dt.Columns.Add(clmHeader)
                            dt.Columns.Add(clmCli)
                            dt.Columns.Add(clmVen)
                            dt.Columns.Add(clmTiq)
                            dt.Columns.Add(clmPro)
                            Dim drInserted As DataRow = dt.NewRow
                            Dim drUpdated As DataRow = dt.NewRow


                            For Each Val As KeyValuePair(Of String, Integer) In result
                                value = Val.Value
                                Select Case Val.Key
                                    Case "Clientes Ingresados"
                                        col = "Clientes"
                                        drInserted.Item(col) = value
                                    Case "Vendedores Ingresados"
                                        row = 0
                                        col = "Vendedores"
                                        drInserted.Item(col) = value
                                    Case "Tiqueteadores Ingresados"
                                        row = 0
                                        col = "Tiqueteadores"
                                        drInserted.Item(col) = value
                                    Case "Proveedores Ingresados"
                                        row = 0
                                        col = "Proveedores"
                                        drInserted.Item(col) = value
                                    Case "Clientes Actualizados"
                                        row = 1
                                        col = "Clientes"
                                        drUpdated.Item(col) = value
                                    Case "Vendedores Actualizados"
                                        row = 1
                                        col = "Vendedores"
                                        drUpdated.Item(col) = value
                                    Case "Tiqueteadores Actualizados"
                                        row = 1
                                        col = "Tiqueteadores"
                                        drUpdated.Item(col) = value
                                    Case "Proveedores Actualizados"
                                        row = 1
                                        col = "Proveedores"
                                        drUpdated.Item(col) = value
                                End Select
                            Next
                            drInserted.Item(0) = "Ingresados"
                            drUpdated.Item(0) = "Actualizados"
                            dt.Rows.Add(drInserted)
                            dt.Rows.Add(drUpdated)
                            dgvResultado.DataSource = dt
                            dgvResultado.Columns(" ").DisplayIndex() = 0
                            dgvResultado.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                            Me.Size = New Size(517, 594)
                            Me.Cursor = Cursors.Default
                        Catch ex As Exception
                            MessageBox.Show("Error en el cargue de Terceros! - Descripción: " & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Me.Cursor = Cursors.Default
                        End Try

                    ElseIf rbSaldos.Checked Then
                        Try
                            result = CargaAutomaticaSaldos.Start(System.Configuration.ConfigurationManager.AppSettings("ConexBOS"), txtXLS_Path.Text, tvSaldos.Nodes.Item("ndContables").Checked, tvSaldos.Nodes.Item("ndCartera").Checked, tvSaldos.Nodes.Item("ndDepositos").Checked)
                            If CInt(result(0).Value) = -1 Then
                                MessageBox.Show(result(0).Key.ToString(), "Error!", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                                Me.Cursor = Cursors.Default
                            ElseIf CInt(result(0).Value) = -2 Then
                                'INICIO INSERTAR LOG EN AUT_APPLICATION CODEAPP(9994) FastTrack Svd-Contabilidad, Vvd-Cartera, Dv-Depositos
                                CargaAutomaticaSaldos.Aut_ApplicationLog(2, System.Configuration.ConfigurationManager.AppSettings("ConexBOS"))
                                'FIN INSERTAR LOG 
                                MessageBox.Show(result(0).Key.ToString(), "Confirmación!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                Me.Cursor = Cursors.Default
                                Me.Close()
                            End If
                        Catch ex As Exception
                            MessageBox.Show("Error en el cargue de Saldos! - Descripción: " & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Me.Cursor = Cursors.Default
                        End Try

                    End If
                Else
                    MessageBox.Show("Debe seleccionar la plantilla!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                End If
            Else
                MessageBox.Show("Operación cancelada!", "Notificación!", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Else
            MessageBox.Show("Debe seleccionar la plantilla!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End If
    End Sub

    Private Sub btnCancelar_Click(sender As System.Object, e As System.EventArgs) Handles btnCancelar.Click
        Me.Close()
    End Sub

    Private Sub btnCargarPlantilla_MouseEnter(sender As System.Object, e As System.EventArgs) Handles btnCargarPlantilla.MouseEnter
        ToolTip1.SetToolTip(Me.btnCargarPlantilla, "Botón para cargar la plantilla diligenciada!")
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As System.Object, e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        If System.IO.Directory.Exists("c:\Amadeus_Integra21\Plantilla") Then
            System.IO.File.Copy(System.Windows.Forms.Application.StartupPath & "\Plantilla\AmadeusPlantillaTerceros.xlsm", "c:\Amadeus_Integra21\Plantilla" & "\AmadeusPlantillaTerceros.xlsm", True)
        Else
            System.IO.Directory.CreateDirectory("c:\Amadeus_Integra21")
            System.IO.Directory.CreateDirectory("c:\Amadeus_Integra21\Plantilla")
            System.IO.File.Copy(System.Windows.Forms.Application.StartupPath & "\Plantilla\AmadeusPlantillaTerceros.xlsm", "c:\Amadeus_Integra21\Plantilla" & "\AmadeusPlantillaTerceros.xlsm", True)
        End If

        Process.Start("EXCEL.EXE", "c:\Amadeus_Integra21\Plantilla\AmadeusPlantillaTerceros.xlsm")

    End Sub

    Private Sub LinkLabel2_LinkClicked(sender As System.Object, e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        If MessageBox.Show("Por favor guarde y cierre todos los archivos Excel que tenga abiertos, la aplicación los cerrará y perderá la información que no haya guardado!, confirma que ya cerró sus archivos Excel?", "Advertencia!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = System.Windows.Forms.DialogResult.Yes Then

            If System.IO.Directory.Exists("c:\Amadeus_Integra21\Plantilla") Then
                System.IO.File.Copy(System.Windows.Forms.Application.StartupPath & "\Plantilla\AmadeusPlantillaSaldosIniciales.xlsm", "c:\Amadeus_Integra21\Plantilla" & "\AmadeusPlantillaSaldosIniciales.xlsm", True)
                If Not CargarListasExcel() Then
                    Return
                End If
            Else
                System.IO.Directory.CreateDirectory("c:\Amadeus_Integra21")
                System.IO.Directory.CreateDirectory("c:\Amadeus_Integra21\Plantilla")
                System.IO.File.Copy(System.Windows.Forms.Application.StartupPath & "\Plantilla\AmadeusPlantillaSaldosIniciales.xlsm", "c:\Amadeus_Integra21\Plantilla" & "\AmadeusPlantillaSaldosIniciales.xlsm", True)
            End If

            Process.Start("EXCEL.EXE", "c:\Amadeus_Integra21\Plantilla\AmadeusPlantillaSaldosIniciales.xlsm")
            'Process.Start("EXCEL.EXE", """C:\Users\William.gomez\Desktop\AmadeusPlantillaSaldosInicialesTest.xlsm""")
        End If

    End Sub

    Private Function CargarListasExcel() As Boolean
        Dim OExcel As New Microsoft.Office.Interop.Excel.Application
        Dim OSheet As New Microsoft.Office.Interop.Excel.Worksheet
        Dim ruta As String
        Dim combos As DataSet
        Dim indxCC As Integer = 4
        Dim indxSUC As Integer = 4
        Dim indxTER As Integer = 0
        Dim indxCLI As Integer = 0
        Dim result As Boolean = False

        combos = GetCombos()
        If combos.Tables.Count > 0 Then
            Try
                ruta = "c:\Amadeus_Integra21\Plantilla" & "\AmadeusPlantillaSaldosIniciales.xlsm"
                'ruta = "C:\Users\William.gomez\Desktop\AmadeusPlantillaSaldosInicialesTest.xlsm"
                If File.Exists(ruta) Then
                    Me.Cursor = Cursors.WaitCursor
                    OExcel.Workbooks.Open((ruta), Type.Missing, [ReadOnly]:=False)
                    OSheet = CType(OExcel.Sheets("Listas"), Worksheet)
                    OSheet.Unprotect("plantilla123")

                    OSheet.Range("F4:F500").Value = String.Empty
                    For Each row As DataRow In combos.Tables(0).Rows
                        OSheet.Range("F" & CStr(indxCC)).Value = row(0).ToString()
                        indxCC = indxCC + 1
                    Next

                    OSheet.Range("I4:I500").Value = String.Empty
                    For Each row As DataRow In combos.Tables(1).Rows
                        OSheet.Range("I" & CStr(indxSUC)).Value = row(0).ToString()
                        indxSUC = indxSUC + 1
                    Next

                    OSheet.Range("K4:K10000").Value2 = String.Empty
                    OSheet.Range("L4:L10000").Value2 = String.Empty
                    Dim range As Range = OSheet.Range(OSheet.Cells(4, 12), OSheet.Cells(combos.Tables(2).Rows.Count, 12))
                    Dim ArrTercero(combos.Tables(2).Rows.Count, 0) As String
                    For Each row As DataRow In combos.Tables(2).Rows
                        ArrTercero(indxTER, 0) = row(0).ToString()
                        indxTER = indxTER + 1
                    Next
                    range.Value2 = ArrTercero

                    OSheet.Range("O4:O10000").Value2 = String.Empty
                    OSheet.Range("P4:P10000").Value2 = String.Empty
                    Dim range1 As Range = OSheet.Range(OSheet.Cells(4, 16), OSheet.Cells(combos.Tables(3).Rows.Count + 4, 16))
                    Dim ArrCliente(combos.Tables(3).Rows.Count, 0) As String
                    For Each row As DataRow In combos.Tables(3).Rows
                        ArrCliente(indxCLI, 0) = row(0).ToString()
                        indxCLI = indxCLI + 1
                    Next
                    range1.Value2 = ArrCliente

                    OExcel.DisplayAlerts = False
                    OSheet.Unprotect("plantilla123")
                    OSheet = CType(OExcel.Sheets("Contabilidad"), Worksheet)
                    OSheet.SaveAs(ruta, Type.Missing, Type.Missing, Type.Missing, False)
                    OSheet.Protect("plantilla123")


                End If
                OExcel.Quit()
                result = True
            Catch ex As Exception
                MessageBox.Show("Error en el cargue de los catalogos Excel, descripcion: " & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                result = False
            Finally
                OSheet = Nothing
                OExcel = Nothing
                OSheet = Nothing
                OExcel = Nothing
                indxCC = 0
                indxSUC = 0
                indxTER = 0
                indxCLI = 0
                Me.Cursor = Cursors.Default
            End Try
            CargarListasExcel = result
        Else
            CargarListasExcel = False
        End If
    End Function

    Private Function GetCombos() As DataSet
        Dim oDatabase As New DataBaseCompV2.clsDbOperation

        Try
            oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\BackOffice.udl"
            oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            oDatabase.SPName = "GetCargueAutomaticoCombos"
            oDatabase.ExecuteSP()
            If oDatabase.Dataset.Tables.Count > 0 Then
                GetCombos = oDatabase.Dataset
            Else
                Throw New Exception("Tabla de terceros no disponible en BD o SP 'GetCargueAutomaticoCombos' no encontrado")
            End If
        Catch ex As Exception
            MessageBox.Show("Error al cargar la plantilla! " + Environment.NewLine + "Descripción: " + ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try
    End Function
    Private Sub tvSaldos_AfterCheck(sender As System.Object, e As System.Windows.Forms.TreeViewEventArgs) Handles tvSaldos.AfterCheck
        If tvSaldos.Nodes.Item("ndContables").Checked And ndContIsEnable Then
            tvSaldos.Nodes.Item("ndContables").Checked = False
            tvSaldos.Nodes.Item("ndContables").ToolTipText = "Ya se ingresaron los datos Contables"
        ElseIf tvSaldos.Nodes.Item("ndCartera").Checked And ndCartIsEnable Then
            tvSaldos.Nodes.Item("ndCartera").Checked = False
            tvSaldos.Nodes.Item("ndCartera").ToolTipText = "Ya se ingresaron los datos Cartera"
        ElseIf tvSaldos.Nodes.Item("ndDepositos").Checked And ndDepoIsEnable Then
            tvSaldos.Nodes.Item("ndDepositos").Checked = False
            tvSaldos.Nodes.Item("ndDepositos").ToolTipText = "Ya se ingresaron los datos Depósitos"
        End If
    End Sub
End Class