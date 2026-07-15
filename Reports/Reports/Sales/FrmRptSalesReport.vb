Imports DB_Component_V2
Imports System.IO
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Reports
    Public Class FrmRptSalesReport
        Inherits IntegraMenuUserC.ucIntegraBase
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
        Friend WithEvents fbdGuardar As System.Windows.Forms.FolderBrowserDialog
        Friend WithEvents svdguardarpt As System.Windows.Forms.SaveFileDialog
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents lblFechaFinal As System.Windows.Forms.Label
        Friend WithEvents dtpDesde As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpEndDAte As System.Windows.Forms.DateTimePicker
        Friend WithEvents btnEnviar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grpListados As System.Windows.Forms.GroupBox
        Friend WithEvents chkclientes As System.Windows.Forms.CheckBox
        Friend WithEvents chkVentas As System.Windows.Forms.CheckBox

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRptSalesReport))
            Me.fbdGuardar = New System.Windows.Forms.FolderBrowserDialog()
            Me.svdguardarpt = New System.Windows.Forms.SaveFileDialog()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.lblFechaFinal = New IntegraMenuUserC.uscLabel()
            Me.dtpDesde = New System.Windows.Forms.DateTimePicker()
            Me.dtpEndDAte = New System.Windows.Forms.DateTimePicker()
            Me.btnEnviar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.grpListados = New System.Windows.Forms.GroupBox()
            Me.chkclientes = New System.Windows.Forms.CheckBox()
            Me.chkVentas = New System.Windows.Forms.CheckBox()
            Me.grpListados.SuspendLayout()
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
            'svdguardarpt
            '
            Me.svdguardarpt.DefaultExt = "*.txt"
            Me.svdguardarpt.Filter = "Text files (*.txt)|*.txt|Todos (*.*)|*.*"
            '
            'Label1
            '
            Me.Label1.Enabled = False
            Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label1.Location = New System.Drawing.Point(13, 57)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(80, 19)
            Me.Label1.TabIndex = 8
            Me.Label1.Text = "Fecha Inicio:"
            '
            'lblFechaFinal
            '
            Me.lblFechaFinal.Enabled = False
            Me.lblFechaFinal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblFechaFinal.Location = New System.Drawing.Point(13, 83)
            Me.lblFechaFinal.Name = "lblFechaFinal"
            Me.lblFechaFinal.Size = New System.Drawing.Size(80, 22)
            Me.lblFechaFinal.TabIndex = 10
            Me.lblFechaFinal.Text = "Fecha Final:"
            '
            'dtpDesde
            '
            Me.dtpDesde.Enabled = False
            Me.dtpDesde.Location = New System.Drawing.Point(103, 51)
            Me.dtpDesde.Name = "dtpDesde"
            Me.dtpDesde.Size = New System.Drawing.Size(219, 20)
            Me.dtpDesde.TabIndex = 7
            '
            'dtpEndDAte
            '
            Me.dtpEndDAte.Enabled = False
            Me.dtpEndDAte.Location = New System.Drawing.Point(103, 77)
            Me.dtpEndDAte.Name = "dtpEndDAte"
            Me.dtpEndDAte.Size = New System.Drawing.Size(219, 20)
            Me.dtpEndDAte.TabIndex = 9
            '
            'btnEnviar
            '
            Me.btnEnviar.Location = New System.Drawing.Point(274, 205)
            Me.btnEnviar.Name = "btnEnviar"
            Me.btnEnviar.Size = New System.Drawing.Size(77, 23)
            Me.btnEnviar.TabIndex = 13
            Me.btnEnviar.Text = "Enviar"
            '
            'grpListados
            '
            Me.grpListados.Controls.Add(Me.chkclientes)
            Me.grpListados.Controls.Add(Me.chkVentas)
            Me.grpListados.Controls.Add(Me.dtpEndDAte)
            Me.grpListados.Controls.Add(Me.dtpDesde)
            Me.grpListados.Controls.Add(Me.lblFechaFinal)
            Me.grpListados.Controls.Add(Me.Label1)
            Me.grpListados.Location = New System.Drawing.Point(3, 61)
            Me.grpListados.Name = "grpListados"
            Me.grpListados.Size = New System.Drawing.Size(359, 138)
            Me.grpListados.TabIndex = 14
            Me.grpListados.TabStop = False
            Me.grpListados.Text = "Listados"
            '
            'chkclientes
            '
            Me.chkclientes.Location = New System.Drawing.Point(16, 110)
            Me.chkclientes.Name = "chkclientes"
            Me.chkclientes.Size = New System.Drawing.Size(103, 15)
            Me.chkclientes.TabIndex = 15
            Me.chkclientes.Text = "Listado Clientes"
            '
            'chkVentas
            '
            Me.chkVentas.Location = New System.Drawing.Point(16, 30)
            Me.chkVentas.Name = "chkVentas"
            Me.chkVentas.Size = New System.Drawing.Size(184, 15)
            Me.chkVentas.TabIndex = 14
            Me.chkVentas.Text = "Listado Ventas"
            '
            'FrmRptSalesReport
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.grpListados)
            Me.Controls.Add(Me.btnEnviar)
            Me.Name = "FrmRptSalesReport"
            Me.Size = New System.Drawing.Size(365, 232)
            Me.Controls.SetChildIndex(Me.btnEnviar, 0)
            Me.Controls.SetChildIndex(Me.grpListados, 0)
            Me.grpListados.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region
#Region "Variables"
        Dim DatosVentas As DataSet
        Dim DatosCustomer As DataSet
        Private objParameters As Collection
        Dim strStreamW As Stream
        Dim strStreamWriter As StreamWriter
        Dim Invoice As String
        Dim Fecha As String
        Dim Pax As String
        Dim PaxLastName As String
        Dim Fare As String
        Dim Itinerary As String
        Dim Document As String
        Dim IataCode As String
        Dim NameSupplier As String
        Dim LastSupplier As String
        Dim AgyBranchId As String
        Dim ProductType As String
        Dim ProducName As String
        Dim TotalTkt As String
        Dim ProductStateId As String
        Dim Comission As String
        Dim TravelAgyBranch As String
        Dim Clas As String
        Dim CC As String
        Dim Customer As String
        Dim CustomerId As String
        Dim CustomerType As String
        Dim SalesMan As String
        Dim OtherTaxes As String
        Dim Iva As String
        Dim FilePath As String
        Dim NombreCliente As String
        Dim ApellidoCliente As String
        Dim DirCliente As String
        Dim TelCliente As String
        Dim EmailCliente As String
        Dim CreateDateCliente As String
        Dim Oficina As String
        Dim DocIdCliente As String
        Dim Payment As String
        Dim TipoCliente As String
        Dim Vendedor As String
        Dim ServiceSupplier As String
        Dim Remission As String
        Dim Asesor As String
        Dim TipoViaje As String

        Dim DescIdEmpleado As String
        Dim RazonViaje As String
        Dim OrdenServicio As String
        Dim Convenio As String
        Dim Destino As String

#End Region

        Private Sub DateTimePicker1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        End Sub

        Private Sub btnEnviar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        End Sub
        Private Function GetDataSales() As DataSet
            Dim objDataBase As DataBaseCompV2.clsDbOperation
            Dim objParameter As SqlClient.SqlParameter

            objDataBase = New DataBaseCompV2.clsDbOperation
            objDataBase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objParameters = New Collection

            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpDesde.Text, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpEndDAte.Text, ParameterDirection.Input)

            objDataBase.SPName = "sp_rptSalesReport"

            If objDataBase.ExecuteSP(objParameters) Then
                Return objDataBase.Dataset
            Else
                Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            End If
        End Function
        Private Function GetDataCustomers() As DataSet
            Dim objDataBase As DataBaseCompV2.clsDbOperation

            objDataBase = New DataBaseCompV2.clsDbOperation
            objDataBase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName

            objDataBase.SPName = "sp_rptCustomers"

            If objDataBase.ExecuteSP() Then
                Return objDataBase.Dataset
            Else
                Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            End If
        End Function
        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            ' manuel
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function


        Private Sub chkVentas_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkVentas.CheckedChanged
            Me.chkclientes.Checked = False
            Me.dtpDesde.Enabled = True
            Me.dtpEndDAte.Enabled = True
        End Sub

        Private Sub chkclientes_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkclientes.CheckedChanged
            Me.chkVentas.Checked = False
            Me.dtpDesde.Enabled = False
            Me.dtpEndDAte.Enabled = False
        End Sub

        Private Sub btnEnviar_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEnviar.Click
            Dim DatosVentas As New DataSet
            Dim DatosCustomer As New DataSet
            Dim dr As DataRow
            Dim formRptSales As FrmRptSalesReport
            Dim totalregistros As Integer
            Dim registros As Integer
            Dim ProgBar As New frmProgBar

            Me.svdguardarpt.ShowDialog()

            If Me.svdguardarpt.ShowDialog.OK And Me.svdguardarpt.FileName <> "" Then

                FilePath = Me.svdguardarpt.FileName
                File.Delete(FilePath)

                ProgBar.Show()

                If FilePath <> "" Then
                    strStreamW = File.OpenWrite(FilePath)
                    strStreamWriter = New StreamWriter(strStreamW, System.Text.Encoding.UTF8)

                    If Me.chkVentas.Checked = True Then
                        Me.dtpDesde.Enabled = True
                        Me.dtpEndDAte.Enabled = True
                        Me.svdguardarpt.DefaultExt = ".txt"
                        Try

                            DatosVentas = Me.GetDataSales()

                            totalregistros = DatosVentas.Tables(0).Rows.Count
                            strStreamWriter.WriteLine("Factura" & "|" & "Remision" & "|" & "Fecha" & "|" & "Nombre Pasajero" & "|" & "Apellido Pasajero" & _
                            "|" & "Tarifa" & "|" & "Ruta" & "|" & "Documento" & "|" & "Nombre Proveedor" & "|" & "Proveedor del Servicio" & _
                            "|" & "Tipo Producto" & "|" & "Nombre Producto" & "|" & "Comision" & "|" & "Sucursal" & "|" & "CC" & "|" & "Empleado" & _
                            "|" & "Razon Viaje" & "|" & "OrdenServicio" & "|" & "Convenio" & "|" & "Cliente" & "|" & "ID Cliente" & "|" & "Tipo Cliente" & _
                            "|" & "Vendedor" & "|" & "Asesor" & "|" & "Tipo Viaje" & "|" & "Destino" & "|" & "Otros" & "|" & "IVA")
                            For Each dr In DatosVentas.Tables(0).Rows
                                Invoice = CStr(dr("FacNota"))
                                Fecha = CStr(dr("Fecha"))
                                Pax = CStr(dr("PaxName"))
                                PaxLastName = CStr(dr("PaxLastName"))
                                Fare = CStr(dr("Tarifa"))
                                Itinerary = CStr(dr("Ruta"))
                                Document = CStr(dr("Document"))
                                'IataCode = CStr(dr("IataCode"))
                                NameSupplier = CStr(dr("NameSupplier"))
                                'LastSupplier = CStr(dr("LastSupplier"))
                                'AgyBranchId = CStr(dr("TravelAgyBranchId"))
                                ProductType = CStr(dr("ProductType"))
                                ProducName = CStr(dr("NameProduct"))
                                'TotalTkt = CStr(dr("TotalTkt"))
                                'ProductStateId = CStr(dr("ProductStateId"))
                                Comission = CStr(dr("Comission"))
                                TravelAgyBranch = CStr(dr("Sucursal"))
                                'Clas = CStr(dr("Class"))
                                CC = CStr(dr("CC"))
                                Customer = CStr(dr("Cliente"))
                                CustomerId = CStr(dr("IdCliente"))
                                CustomerType = CStr(dr("CustomerType"))
                                SalesMan = CStr(dr("Asesor"))
                                OtherTaxes = CStr(dr("Otros"))
                                Iva = CStr(dr("IVA"))
                                ServiceSupplier = CStr(dr("ProveedorServicio"))
                                Remission = CStr(dr("Remision"))
                                Asesor = CStr(dr("Tiqueteador"))
                                TipoViaje = CStr(dr("TipoViaje"))
                                DescIdEmpleado = CStr(dr("Empleado"))
                                RazonViaje = CStr(dr("RazonViaje"))
                                OrdenServicio = CStr(dr("OrdenServicio"))
                                Convenio = CStr(dr("Convenio"))
                                Destino = CStr(dr("Destination"))


                                strStreamWriter.WriteLine(Invoice & "|" & Remission & "|" & Fecha & "|" & Pax & "|" & PaxLastName & "|" & _
                                Fare & "|" & Itinerary & "|" & Document & "|" & NameSupplier & "|" & ServiceSupplier & "|" & _
                                ProductType & "|" & ProducName & "|" & Comission & "|" & TravelAgyBranch & "|" & _
                                CC & "|" & DescIdEmpleado & "|" & RazonViaje & "|" & OrdenServicio & "|" & Convenio & "|" & _
                                Customer & "|" & CustomerId & "|" & CustomerType & "|" & SalesMan & "|" & Asesor & "|" & TipoViaje & "|" & _
                                Destino & "|" & OtherTaxes & "|" & Iva)
                            Next
                            strStreamWriter.Close()
                            strStreamW.Close()
                            ProgBar.Close()

                            MessageBox.Show("Se ha generado el archivo en la ruta " & FilePath, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Catch ex As Exception
                            ProgBar.Close()
                            MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End Try


                    ElseIf Me.chkclientes.Checked = True Then
                        Me.dtpDesde.Enabled = False
                        Me.dtpEndDAte.Enabled = False
                        Me.svdguardarpt.DefaultExt = ".txt"

                        Try
                            DatosCustomer = Me.GetDataCustomers
                            strStreamWriter.WriteLine("Nombre Cliente" & "|" & "Apellido Cliente" & "|" & "Direccion" & "|" & _
                            "Telefono" & "|" & "Email" & "|" & "Oficina" & "|" & "Documento" & "|" & "Tipo Cliente" & "|" & _
                            "Vendedor")
                            For Each dr In DatosCustomer.Tables(0).Rows
                                NombreCliente = CStr(dr("FirstName"))
                                ApellidoCliente = CStr(dr("LastName"))
                                DirCliente = CStr(dr("Address"))
                                TelCliente = CStr(dr("PhoneNumber"))
                                EmailCliente = CStr(dr("Email"))
                                Oficina = CStr(dr("Oficina"))
                                DocIdCliente = CStr(dr("DocumentNumber"))
                                TipoCliente = CStr(dr("TipoCliente"))
                                Vendedor = CStr(dr("SalesManName"))

                                strStreamWriter.WriteLine(NombreCliente & "|" & ApellidoCliente & "|" & DirCliente & "|" & _
                                    TelCliente & "|" & EmailCliente & "|" & Oficina & "|" & DocIdCliente & "|" & TipoCliente & "|" & _
                                    Vendedor)
                            Next
                            strStreamWriter.Close()
                            strStreamW.Close()
                            MessageBox.Show("Se ha generado el archivo en la ruta " & FilePath, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Me.svdguardarpt.Reset()
                        Catch ex As Exception
                            MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            ProgBar.Close()
                        End Try
                        ProgBar.Close()
                    Else
                        MessageBox.Show("Por Favor Seleccione una Opción", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                    End If

                Else
                    formRptSales = New FrmRptSalesReport
                    ' formRptSales.Activate()
                End If
            Else
                Me.svdguardarpt.ShowDialog()
            End If

        End Sub

        Private Sub chkclientes_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkclientes.Click
            Me.chkclientes.Checked = True
        End Sub

        Private Sub chkVentas_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkVentas.Click
            Me.chkVentas.Checked = True
        End Sub
    End Class

End Namespace
