Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class AutomaticConcilation
        'Inherits IntegraMenuUserC.IntegraForm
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

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents DGBankData As System.Windows.Forms.DataGrid
        Friend WithEvents BtnCargarData As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents lblLastBalance As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents Button1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DebID As System.Windows.Forms.TextBox
        Friend WithEvents CredID As System.Windows.Forms.TextBox
        Friend WithEvents DateColumn As System.Windows.Forms.NumericUpDown
        Friend WithEvents TransColunm As System.Windows.Forms.NumericUpDown
        Friend WithEvents Label9 As System.Windows.Forms.Label
        Friend WithEvents TypeTransColumn As System.Windows.Forms.NumericUpDown
        Friend WithEvents DataGrid1 As System.Windows.Forms.DataGrid
        Friend WithEvents Label10 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents DateFormat As System.Windows.Forms.ComboBox
        Friend WithEvents MountColumn As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AutomaticConcilation))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.DGBankData = New System.Windows.Forms.DataGrid()
            Me.BtnCargarData = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.lblLastBalance = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.MountColumn = New System.Windows.Forms.TextBox()
            Me.DateFormat = New System.Windows.Forms.ComboBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.TypeTransColumn = New System.Windows.Forms.NumericUpDown()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.TransColunm = New System.Windows.Forms.NumericUpDown()
            Me.DateColumn = New System.Windows.Forms.NumericUpDown()
            Me.CredID = New System.Windows.Forms.TextBox()
            Me.DebID = New System.Windows.Forms.TextBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.Button1 = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.DataGrid1 = New System.Windows.Forms.DataGrid()
            Me.GroupBox1.SuspendLayout()
            CType(Me.DGBankData, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            CType(Me.TypeTransColumn, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.TransColunm, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.DateColumn, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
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
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.DGBankData)
            Me.GroupBox1.Controls.Add(Me.BtnCargarData)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 57)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(552, 193)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Archivo Bancario"
            '
            'Label1
            '
            Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label1.Location = New System.Drawing.Point(18, 163)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(256, 22)
            Me.Label1.TabIndex = 2
            '
            'DGBankData
            '
            Me.DGBankData.CaptionVisible = False
            Me.DGBankData.DataMember = ""
            Me.DGBankData.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DGBankData.Location = New System.Drawing.Point(6, 15)
            Me.DGBankData.Name = "DGBankData"
            Me.DGBankData.Size = New System.Drawing.Size(540, 141)
            Me.DGBankData.TabIndex = 0
            '
            'BtnCargarData
            '
            Me.BtnCargarData.Location = New System.Drawing.Point(410, 162)
            Me.BtnCargarData.Name = "BtnCargarData"
            Me.BtnCargarData.Size = New System.Drawing.Size(136, 22)
            Me.BtnCargarData.TabIndex = 1
            Me.BtnCargarData.Text = "Cargar archivo Bancario"
            '
            'lblLastBalance
            '
            Me.lblLastBalance.Location = New System.Drawing.Point(130, 18)
            Me.lblLastBalance.Name = "lblLastBalance"
            Me.lblLastBalance.Size = New System.Drawing.Size(404, 35)
            Me.lblLastBalance.TabIndex = 20
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(6, 20)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(118, 33)
            Me.Label4.TabIndex = 16
            Me.Label4.Text = "Saldo extracto anterior:"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.Label4)
            Me.GroupBox2.Controls.Add(Me.lblLastBalance)
            Me.GroupBox2.Location = New System.Drawing.Point(4, 251)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(552, 56)
            Me.GroupBox2.TabIndex = 22
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Conciliación"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.MountColumn)
            Me.GroupBox3.Controls.Add(Me.DateFormat)
            Me.GroupBox3.Controls.Add(Me.Label2)
            Me.GroupBox3.Controls.Add(Me.Label10)
            Me.GroupBox3.Controls.Add(Me.TypeTransColumn)
            Me.GroupBox3.Controls.Add(Me.Label9)
            Me.GroupBox3.Controls.Add(Me.TransColunm)
            Me.GroupBox3.Controls.Add(Me.DateColumn)
            Me.GroupBox3.Controls.Add(Me.CredID)
            Me.GroupBox3.Controls.Add(Me.DebID)
            Me.GroupBox3.Controls.Add(Me.Label8)
            Me.GroupBox3.Controls.Add(Me.Label7)
            Me.GroupBox3.Controls.Add(Me.Label6)
            Me.GroupBox3.Controls.Add(Me.Label5)
            Me.GroupBox3.Location = New System.Drawing.Point(4, 313)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(552, 209)
            Me.GroupBox3.TabIndex = 23
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Definición de parámetros"
            '
            'MountColumn
            '
            Me.MountColumn.Location = New System.Drawing.Point(192, 181)
            Me.MountColumn.Name = "MountColumn"
            Me.MountColumn.Size = New System.Drawing.Size(144, 20)
            Me.MountColumn.TabIndex = 15
            '
            'DateFormat
            '
            Me.DateFormat.Items.AddRange(New Object() {"MDY", "YMD", "DMY"})
            Me.DateFormat.Location = New System.Drawing.Point(192, 50)
            Me.DateFormat.Name = "DateFormat"
            Me.DateFormat.Size = New System.Drawing.Size(144, 21)
            Me.DateFormat.TabIndex = 14
            Me.DateFormat.Text = "Seleccione...."
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(18, 53)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(144, 14)
            Me.Label2.TabIndex = 13
            Me.Label2.Text = "Formato de Fecha"
            '
            'Label10
            '
            Me.Label10.Location = New System.Drawing.Point(18, 184)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(160, 15)
            Me.Label10.TabIndex = 12
            Me.Label10.Text = "Monto"
            '
            'TypeTransColumn
            '
            Me.TypeTransColumn.Location = New System.Drawing.Point(192, 103)
            Me.TypeTransColumn.Name = "TypeTransColumn"
            Me.TypeTransColumn.Size = New System.Drawing.Size(144, 20)
            Me.TypeTransColumn.TabIndex = 3
            '
            'Label9
            '
            Me.Label9.Location = New System.Drawing.Point(18, 105)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(160, 15)
            Me.Label9.TabIndex = 10
            Me.Label9.Text = "Columna Tipo de transacción"
            '
            'TransColunm
            '
            Me.TransColunm.Location = New System.Drawing.Point(192, 77)
            Me.TransColunm.Name = "TransColunm"
            Me.TransColunm.Size = New System.Drawing.Size(144, 20)
            Me.TransColunm.TabIndex = 2
            '
            'DateColumn
            '
            Me.DateColumn.Location = New System.Drawing.Point(192, 24)
            Me.DateColumn.Name = "DateColumn"
            Me.DateColumn.Size = New System.Drawing.Size(144, 20)
            Me.DateColumn.TabIndex = 1
            '
            'CredID
            '
            Me.CredID.Location = New System.Drawing.Point(192, 155)
            Me.CredID.Name = "CredID"
            Me.CredID.Size = New System.Drawing.Size(144, 20)
            Me.CredID.TabIndex = 5
            '
            'DebID
            '
            Me.DebID.Location = New System.Drawing.Point(192, 129)
            Me.DebID.Name = "DebID"
            Me.DebID.Size = New System.Drawing.Size(144, 20)
            Me.DebID.TabIndex = 4
            '
            'Label8
            '
            Me.Label8.Location = New System.Drawing.Point(18, 158)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(160, 22)
            Me.Label8.TabIndex = 3
            Me.Label8.Text = "Identificador de Créditos"
            '
            'Label7
            '
            Me.Label7.Location = New System.Drawing.Point(18, 132)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(160, 22)
            Me.Label7.TabIndex = 2
            Me.Label7.Text = "Identificador de Débitos"
            '
            'Label6
            '
            Me.Label6.Location = New System.Drawing.Point(18, 79)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(160, 15)
            Me.Label6.TabIndex = 1
            Me.Label6.Text = "Columna Número Transacción"
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(18, 26)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(176, 15)
            Me.Label5.TabIndex = 0
            Me.Label5.Text = "Columna Fecha"
            '
            'Button1
            '
            Me.Button1.Location = New System.Drawing.Point(420, 528)
            Me.Button1.Name = "Button1"
            Me.Button1.Size = New System.Drawing.Size(136, 22)
            Me.Button1.TabIndex = 24
            Me.Button1.Text = "Grabar Movimientos"
            '
            'DataGrid1
            '
            Me.DataGrid1.DataMember = ""
            Me.DataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGrid1.Location = New System.Drawing.Point(4, 556)
            Me.DataGrid1.Name = "DataGrid1"
            Me.DataGrid1.Size = New System.Drawing.Size(552, 156)
            Me.DataGrid1.TabIndex = 25
            '
            'AutomaticConcilation
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.DataGrid1)
            Me.Controls.Add(Me.Button1)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.GroupBox2)
            Me.Name = "AutomaticConcilation"
            Me.Size = New System.Drawing.Size(559, 715)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.Controls.SetChildIndex(Me.Button1, 0)
            Me.Controls.SetChildIndex(Me.DataGrid1, 0)
            Me.GroupBox1.ResumeLayout(False)
            CType(Me.DGBankData, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox3.PerformLayout()
            CType(Me.TypeTransColumn, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.TransColunm, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.DateColumn, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private strBankConciliation As String

        Public Property tblBankConciliation() As String
            Get
                Return strBankConciliation
            End Get
            Set(ByVal Value As String)
                strBankConciliation = Value
            End Set
        End Property

        Dim DSFile As New DataSet
        Dim dsBankingConciliation As New DataSet
        Dim dsTreasuryMovement As New DataSet
        Dim BankID As Integer
        Dim AccountNumber As String
        Private mdsItemsSelected As DataSet
        Dim dsResultado As DataSet

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCargarData.Click
            Dim frmProperties As New FileParser.Frm_FileConfiguration
            'frmProperties.MdiParent = Me
            frmProperties.UdlFile = gstrBackOfficeUDLName
            frmProperties.GetTravelAgencyBranchID = gintTravelAgencyBranchID
            frmProperties.ShowDialog()
            Me.BankID = frmProperties.GetBankID
            Me.Label1.Text = Me.BankID & " - " & frmProperties.GetBank
            Me.lblLastBalance.Text = frmProperties.GetBalance
            Me.AccountNumber = frmProperties.GetAcountNumber
            If frmProperties.GetStatus = True Then
                DSFile = frmProperties.GetDataSet
                DisplayData(DSFile.Tables(0))
                frmProperties = Nothing
                GetDSConciliation()
                GetDSTreasuryMovement()
            Else
                Exit Sub
            End If

            'Me.tblBankConciliation = frmProperties.tblBankConciliation
        End Sub

        Private Sub DisplayData(ByVal DTable As DataTable)
            Me.DGBankData.DataSource = DTable
            Dim Numcolumns = DSFile.Tables(0).Columns.Count() - 1
            Me.DateColumn.Maximum = Numcolumns
            Me.TransColunm.Maximum = Numcolumns
            Me.TypeTransColumn.Maximum = Numcolumns
        End Sub

        Private Sub GetDSConciliation()
            Dim drDataRow As DataRow
            Dim objBankingConciliation As New TreasuryConciliation.clsTreasuryConciliation
            Dim intRows As Integer

            Try
                objBankingConciliation.UdlFileName = gstrBackOfficeUDLName
                objBankingConciliation.BankID = Me.BankID
                objBankingConciliation.AccountNumber = Me.AccountNumber

                With objBankingConciliation
                    dsBankingConciliation = .ListTreasuryConciliation
                End With

                ' intRows = dsBankingConciliation.Tables(0).Rows.Count
                'Me.DataGrid1.DataSource = dsBankingConciliation.Tables(0)

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBankingConciliation = Nothing
            End Try
        End Sub

        Private Sub GetDSTreasuryMovement()
            Dim drDataRow As DataRow
            Dim objBankingConciliation As New TreasuryConciliation.clsTreasuryConciliation
            Dim intRows As Integer

            Try
                objBankingConciliation.UdlFileName = gstrBackOfficeUDLName
                objBankingConciliation.BankID = Me.BankID
                objBankingConciliation.AccountNumber = Me.AccountNumber

                With objBankingConciliation
                    dsTreasuryMovement = .LoadTreasuryMovement
                End With

                ' intRows = dsBankingConciliation.Tables(0).Rows.Count
                'Me.DataGrid1.DataSource = dsBankingConciliation.Tables(0)

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBankingConciliation = Nothing
            End Try
        End Sub

        Private Function ToDate(ByVal date_string As String, ByVal date_format As String) As DateTime
            Dim date_parts() As String
            Dim day_part As String
            Dim month_part As String
            Dim year_part As String
            Dim Date_ As DateTime
            Dim charSeparator

            'Validate the date separator
            If InStr(date_string, "/") > 0 Then
                date_parts = Split(date_string, "/")
                date_format = LCase$(date_format)
                Select Case Mid$(date_format, 1, 1)
                    Case "d"
                        day_part = date_parts(0)
                    Case "m"
                        month_part = date_parts(0)
                    Case "y"
                        year_part = date_parts(0)
                End Select
                Select Case Mid$(date_format, 2, 1)
                    Case "d"
                        day_part = date_parts(1)
                    Case "m"
                        month_part = date_parts(1)
                    Case "y"
                        year_part = date_parts(1)
                End Select
                Select Case Mid$(date_format, 3, 1)
                    Case "d"
                        day_part = date_parts(2)
                    Case "m"
                        month_part = date_parts(2)
                    Case "y"
                        year_part = date_parts(2)
                End Select

            ElseIf InStr(date_string, "-") > 0 Then
                date_parts = Split(date_string, "-")
                date_format = LCase$(date_format)
                Select Case Mid$(date_format, 1, 1)
                    Case "d"
                        day_part = date_parts(0)
                    Case "m"
                        month_part = date_parts(0)
                    Case "y"
                        year_part = date_parts(0)
                End Select
                Select Case Mid$(date_format, 2, 1)
                    Case "d"
                        day_part = date_parts(1)
                    Case "m"
                        month_part = date_parts(1)
                    Case "y"
                        year_part = date_parts(1)
                End Select
                Select Case Mid$(date_format, 3, 1)
                    Case "d"
                        day_part = date_parts(2)
                    Case "m"
                        month_part = date_parts(2)
                    Case "y"
                        year_part = date_parts(2)
                End Select

            Else
                date_format = LCase$(date_format)
                Select Case Mid$(date_format, 1, 1)
                    Case "d"
                        day_part = Mid(date_string, 1, 2)
                    Case "m"
                        month_part = Mid(date_string, 1, 2)
                    Case "y"
                        year_part = Mid(date_string, 1, 4)
                End Select
                Select Case Mid$(date_format, 2, 1)
                    Case "d"
                        day_part = Mid(date_string, 3, 2)
                    Case "m"
                        If day_part = "" Then
                            month_part = Mid(date_string, 5, 2)
                        Else
                            month_part = Mid(date_string, 3, 2)
                        End If
                    Case "y"
                        year_part = Mid(date_string, 3, 4)
                End Select
                Select Case Mid$(date_format, 3, 1)
                    Case "d"
                        day_part = Mid(date_string, 7, 2)
                    Case "m"
                        month_part = Mid(date_string, 7, 2)
                    Case "y"
                        year_part = Mid(date_string, 5, 4)
                End Select


            End If

            Date_ = New DateTime(CInt(year_part), CInt(month_part), CInt(day_part))
            Return Date_
        End Function

        Private Function CompareMovements(ByVal FileDataSet As DataSet, ByVal IntegraBankingDataSet As DataSet) As DataSet
            Dim TotalRows = FileDataSet.Tables(0).Rows.Count
            Dim DataRowFile As DataRow
            Dim i, j, k
            Dim BanckingDataView As New DataView(IntegraBankingDataSet.Tables(0))
            Dim dc As DataColumn
            Dim StringFilter As String
            Dim FilterForDocumentNumDoc As String
            Dim FilterForNatuValorFecha As String

            Try
                'add new column to fileDate to save the checked items
                dc = New DataColumn("Checked", System.Type.GetType("System.Int32"))
                dc.DefaultValue = 0
                FileDataSet.Tables(0).Columns.Add(dc)

                For i = 0 To TotalRows - 1
                    DataRowFile = FileDataSet.Tables(0).Rows(i)

                    Dim DateItem As DateTime = ToDate(DataRowFile.Item(CInt(Me.DateColumn.Text)).ToString, Me.DateFormat.Text)

                    Dim NumTransItem = DataRowFile.Item(CInt(Me.TransColunm.Text))

                    'obtener el amountItem
                    Dim AmountArray() As String = Split(Me.MountColumn.Text, ",")
                    Dim AmountItem
                    For k = 0 To UBound(AmountArray)
                        If DataRowFile.Item(CInt(AmountArray(k))) <> " " Then
                            AmountItem = CType(DataRowFile.Item(CInt(AmountArray(k))), Decimal)
                            Exit For
                        End If
                    Next k

                    Dim TypeTransItem
                    If InStr(Me.DebID.Text, DataRowFile.Item(CInt(Me.TypeTransColumn.Text))) > 0 Then
                        TypeTransItem = "Pago"
                    End If
                    If InStr(Me.CredID.Text, DataRowFile.Item(CInt(Me.TypeTransColumn.Text))) > 0 Then
                        TypeTransItem = "Deposito"
                    End If
                    'Esta es la comparacion de las fechas         
                    Dim DateMovement = "([Date] >= '" & DateItem & "' AND [Date] < '" & DateItem.AddDays(1) & "')"

                    If TypeTransItem = "Pago" Then
                        FilterForDocumentNumDoc = "Pagos=" & AmountItem & " and DocumentNumber='" & CDec(NumTransItem) & "'"
                        FilterForNatuValorFecha = DateMovement & " and Pagos=" & AmountItem
                    ElseIf TypeTransItem = "Deposito" Then
                        FilterForDocumentNumDoc = "Depositos=" & AmountItem & " and DocumentNumber='" & CDec(NumTransItem) & "'"
                        FilterForNatuValorFecha = DateMovement & " and Depositos=" & AmountItem
                    End If

                    'aplicar filtro por Naturaleza y numero de documento
                    BanckingDataView.RowFilter = FilterForDocumentNumDoc
                    'aplicar filtro por Naturaleza, valor, fecha
                    If BanckingDataView.Count = 0 Then
                        BanckingDataView.RowFilter = FilterForNatuValorFecha
                    End If
                    'BanckingDataView.RowFilter = StringFilter

                    If BanckingDataView.Count > 0 Then
                        BanckingDataView.Sort = "DocumentNumber"
                        BanckingDataView.AllowDelete = False
                        For j = 0 To BanckingDataView.Count - 1
                            Dim newDRV As DataRowView = BanckingDataView.Item(j)
                            newDRV("E") = True
                            newDRV.EndEdit()
                        Next j
                        'Check the movement into filedataset
                        DataRowFile("Checked") = 1
                    End If
                Next i
                'Save the checked items and make the report
                CreateDatasetItems()
                SaveSelectedItems()
                Return FileDataSet
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Function

        Private Function IntegraMovement() As DataSet
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim dsResultado As DataSet

            dsResultado = Nothing
            dsResultado = New DataSet

            dtDataTable = New DataTable("TreasuryAccountMovements")

            dcDataColumn = New DataColumn("Bank", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Date", System.Type.GetType("System.DateTime"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("MovementType", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Amount", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Checked", System.Type.GetType("System.Boolean"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dsResultado.Tables.Add(dtDataTable)

            dtDataTable = Nothing
            dcDataColumn = Nothing

            Return dsResultado
        End Function

        Private Sub CreateDatasetItems()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsItemsSelected = Nothing
            mdsItemsSelected = New DataSet

            dtDataTable = New DataTable("TreasuryAccountMovements")

            dcDataColumn = New DataColumn("BankID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("AccountNumber", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("DocumentType", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Selected", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsItemsSelected.Tables.Add(dtDataTable)

            dtDataTable = Nothing
            dcDataColumn = Nothing

        End Sub

        Private Sub SaveSelectedItems()
            Dim objConciliation As New TreasuryConciliation.clsTreasuryConciliation
            Dim i As New Integer
            Dim workRow() As DataRow
            Dim drConcilation As DataRow

            workRow = dsBankingConciliation.Tables(0).Select("E=" & True)

            For i = 0 To workRow.GetLength(0) - 1
                drConcilation = mdsItemsSelected.Tables(0).NewRow
                drConcilation.Item("BankID") = Me.BankID
                drConcilation.Item("AccountNumber") = Me.AccountNumber
                drConcilation.Item("DocumentNumber") = workRow(i).Item("DocumentNumber")
                drConcilation.Item("DocumentType") = workRow(i).Item("DocumentTypeName")
                drConcilation.Item("Selected") = 1

                mdsItemsSelected.Tables(0).Rows.Add(drConcilation)

            Next
            workRow = Nothing

            Try
                With objConciliation
                    .UdlFileName = gstrBackOfficeUDLName
                    .Items = mdsItemsSelected
                    .SaveSelectedItems(gstrUsuario)
                End With

                Call gTlbActivateNavigation()
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                Call gTlbSaveToolBarState(Me.Name)

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objConciliation = Nothing
            End Try
        End Sub

        Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
            Dim ReportDataset As DataSet
            Dim ReportDatasetFilter As DataSet
            Dim ReportDataSetInt As DataSet
            Dim ReportDatasetFilterInt As DataSet

            ReportDataset = Me.CompareMovements(DSFile, dsBankingConciliation)
            If MsgBox("Búsqueda finalizada, se generará el reporte.", MsgBoxStyle.OkCancel, "Reporte") = MsgBoxResult.Ok Then
                ReportDatasetFilter = CreateDatasetItemsReport(ReportDataset)
                Call PaintReport(ReportDatasetFilter)
                Call PaintReport1()
            End If
        End Sub

        Private Sub PaintReport(ByVal DatasetReport As DataSet)
            Dim rptReport1 As New Integra_Report.Integra_report.ReportDocument
            Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
            rptReport1.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\Aconcilation.rpt")
            tbCurrent = rptReport1.Database.Tables(0)
            tbCurrent.SetDataSource(DatasetReport.Tables(0))
            PrintDocument(rptReport1)
        End Sub

        Private Sub PaintReport1()
            Dim rptReport1 As New Integra_Report.Integra_report.ReportDocument
            Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

            dsResultado = IntegraMovement()

            Call llenar()
            rptReport1.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\Aconcilation1.rpt")
            tbCurrent = rptReport1.Database.Tables(0)
            tbCurrent.SetDataSource(dsResultado.Tables(0))
            PrintDocument1(rptReport1)
        End Sub

        Private Sub llenar()
            Dim drRow As DataRow
            Dim intIndex As Integer

            For intIndex = 0 To dsBankingConciliation.Tables(0).Rows.Count - 1
                If dsBankingConciliation.Tables(0).Rows(intIndex).Item("E") = False Then
                    drRow = dsResultado.Tables(0).NewRow

                    drRow(0) = Me.Label1.Text
                    drRow(1) = dsBankingConciliation.Tables(0).Rows(intIndex).Item("DocumentNumber")
                    drRow(2) = dsBankingConciliation.Tables(0).Rows(intIndex).Item("Date")
                    drRow(3) = dsBankingConciliation.Tables(0).Rows(intIndex).Item("E")
                    If dsBankingConciliation.Tables(0).Rows(intIndex).Item("Depositos") > 0 Then
                        drRow(4) = dsBankingConciliation.Tables(0).Rows(intIndex).Item("Depositos")
                    Else
                        drRow(4) = dsBankingConciliation.Tables(0).Rows(intIndex).Item("Pagos")
                    End If
                    drRow(5) = False

                    dsResultado.Tables(0).Rows.Add(drRow)
                End If
            Next
        End Sub

        Private Function PrintDocument(ByVal Report As CrystalDecisions.CrystalReports.Engine.ReportDocument)
            Dim objfrmReportView As frmReportView  'cambiar y abajo el report
            objfrmReportView = New frmReportView
            objfrmReportView.Tittle = Me.Tittle
            objfrmReportView.Source = Report
            objfrmReportView.Show()
            objfrmReportView = Nothing
            Me.Refresh()
        End Function

        Private Function PrintDocument1(ByVal Report As CrystalDecisions.CrystalReports.Engine.ReportDocument)
            Dim objfrmReportView As frmReportView  'cambiar y abajo el report
            objfrmReportView = New frmReportView
            'objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = Report
            RaiseEvent Desechar(Me.tagID)
            Me.Dispose()
            objfrmReportView.Show()
            objfrmReportView = Nothing
            Me.Refresh()
        End Function

        Private Function CreateDatasetItemsReport(ByVal DatasetItems As DataSet) As DataSet
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim ReportDatasetFinall As DataSet

            ReportDatasetFinall = Nothing
            ReportDatasetFinall = New DataSet

            dtDataTable = New DataTable("MatchMovements")

            dcDataColumn = New DataColumn("Bank", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Date", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("MovementType", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Amount", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Checked", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            ReportDatasetFinall.Tables.Add(dtDataTable)

            Dim workRow As DataRow
            Dim drConcilation As DataRow
            Dim i, k

            For i = 0 To DatasetItems.Tables(0).Rows.Count - 1
                workRow = DatasetItems.Tables(0).Rows(i)

                drConcilation = ReportDatasetFinall.Tables(0).NewRow
                drConcilation.Item("Bank") = Me.Label1.Text
                drConcilation.Item("DocumentNumber") = workRow.Item(CInt(Me.TransColunm.Text))
                drConcilation.Item("Date") = workRow.Item(CInt(Me.DateColumn.Text))
                drConcilation.Item("MovementType") = workRow.Item(CInt(Me.TypeTransColumn.Text))

                Dim AmountArray() As String = Split(Me.MountColumn.Text, ",")

                For k = 0 To UBound(AmountArray)
                    If workRow.Item(CInt(AmountArray(k))) <> "" Then
                        drConcilation.Item("Amount") = workRow.Item(CInt(AmountArray(k)))
                        Exit For
                    End If
                Next k

                drConcilation.Item("Checked") = workRow.Item("Checked")

                ReportDatasetFinall.Tables(0).Rows.Add(drConcilation)
            Next

            workRow = Nothing

            dtDataTable = Nothing
            dcDataColumn = Nothing
            Return ReportDatasetFinall
        End Function

        Private Sub AutomaticConcilation_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        End Sub

    End Class

End Namespace
