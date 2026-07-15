Imports System.Configuration
Imports System.IO
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports Billing
Imports DB_Component_V2

Namespace Notes
    Public Class frmDebitInfo
        Inherits IntegraMenuUserC.IntegraForm

        'Cjaramillo [EB] Se incluyen los parametros de SP a llamar
        Private objParameters As Collection
        Dim mintCustomerId As Integer
        Private PDFFile As Byte()
        Dim dsInvoicewithBalance As DataSet
        Private idnoteCredit_ As Integer
        Private nameCustom As String
        Private ValNote As String
        Private obs As String
        Private IdTypeb As Integer
        Private IsElect As Integer
        Private NoteVal As Decimal
        Dim sinReferenciaNC As Boolean
        Private mCustomerid As Integer
        Private mDateNote As Date
        Private mCoinIata As String
        Private mBase As Decimal
        Private mTRM As Decimal
        Private tickets As DataTable
        Private dsnote As DataSet = New DataSet()
        Private mnumbernoteDB As String


        Private Sub InitializeComponent()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.TextNameCustom = New System.Windows.Forms.TextBox()
            Me.TextValNote = New System.Windows.Forms.TextBox()
            Me.TextDeposit = New System.Windows.Forms.TextBox()
            Me.TextObs = New System.Windows.Forms.TextBox()
            Me.Button1 = New System.Windows.Forms.Button()
            Me.Button2 = New System.Windows.Forms.Button()
            Me.dtgrInvoices = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.InvoiceNumber = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.InvoiceValue = New System.Windows.Forms.DataGridTextBoxColumn()
            CType(Me.dtgrInvoices, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(22, 15)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(59, 17)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Cliente: "
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(22, 48)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(83, 17)
            Me.Label3.TabIndex = 2
            Me.Label3.Text = "Valor Nota: "
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(25, 174)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(90, 17)
            Me.Label5.TabIndex = 4
            Me.Label5.Text = "Vr Deposito: "
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(22, 210)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(107, 17)
            Me.Label6.TabIndex = 5
            Me.Label6.Text = "Observaciones:"
            '
            'TextNameCustom
            '
            Me.TextNameCustom.Location = New System.Drawing.Point(116, 12)
            Me.TextNameCustom.Name = "TextNameCustom"
            Me.TextNameCustom.Size = New System.Drawing.Size(382, 22)
            Me.TextNameCustom.TabIndex = 6
            '
            'TextValNote
            '
            Me.TextValNote.Location = New System.Drawing.Point(116, 43)
            Me.TextValNote.Name = "TextValNote"
            Me.TextValNote.Size = New System.Drawing.Size(123, 22)
            Me.TextValNote.TabIndex = 8
            '
            'TextDeposit
            '
            Me.TextDeposit.Location = New System.Drawing.Point(127, 169)
            Me.TextDeposit.Name = "TextDeposit"
            Me.TextDeposit.Size = New System.Drawing.Size(129, 22)
            Me.TextDeposit.TabIndex = 10
            '
            'TextObs
            '
            Me.TextObs.Location = New System.Drawing.Point(25, 230)
            Me.TextObs.Name = "TextObs"
            Me.TextObs.Size = New System.Drawing.Size(473, 22)
            Me.TextObs.TabIndex = 11
            '
            'Button1
            '
            Me.Button1.Location = New System.Drawing.Point(319, 258)
            Me.Button1.Name = "Button1"
            Me.Button1.Size = New System.Drawing.Size(75, 32)
            Me.Button1.TabIndex = 12
            Me.Button1.Text = "Aceptar"
            Me.Button1.UseVisualStyleBackColor = True
            '
            'Button2
            '
            Me.Button2.Location = New System.Drawing.Point(400, 258)
            Me.Button2.Name = "Button2"
            Me.Button2.Size = New System.Drawing.Size(98, 32)
            Me.Button2.TabIndex = 13
            Me.Button2.Text = "Cancelar"
            Me.Button2.UseVisualStyleBackColor = True
            '
            'dtgrInvoices
            '
            Me.dtgrInvoices.AllowSorting = False
            Me.dtgrInvoices.CaptionText = "Facturas Aplicadas"
            Me.dtgrInvoices.DataMember = ""
            Me.dtgrInvoices.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgrInvoices.Location = New System.Drawing.Point(25, 72)
            Me.dtgrInvoices.Name = "dtgrInvoices"
            Me.dtgrInvoices.ReadOnly = True
            Me.dtgrInvoices.Size = New System.Drawing.Size(473, 92)
            Me.dtgrInvoices.TabIndex = 14
            Me.dtgrInvoices.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtgrInvoices
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.InvoiceNumber, Me.InvoiceValue})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'InvoiceNumber
            '
            Me.InvoiceNumber.Format = ""
            Me.InvoiceNumber.FormatInfo = Nothing
            Me.InvoiceNumber.HeaderText = "No Factura"
            Me.InvoiceNumber.Width = 75
            '
            'InvoiceValue
            '
            Me.InvoiceValue.Format = ""
            Me.InvoiceValue.FormatInfo = Nothing
            Me.InvoiceValue.HeaderText = "Valor Aplicado"
            Me.InvoiceValue.Width = 75
            '
            'frmDebitInfo
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(515, 305)
            Me.Controls.Add(Me.dtgrInvoices)
            Me.Controls.Add(Me.Button2)
            Me.Controls.Add(Me.Button1)
            Me.Controls.Add(Me.TextObs)
            Me.Controls.Add(Me.TextDeposit)
            Me.Controls.Add(Me.TextValNote)
            Me.Controls.Add(Me.TextNameCustom)
            Me.Controls.Add(Me.Label6)
            Me.Controls.Add(Me.Label5)
            Me.Controls.Add(Me.Label3)
            Me.Controls.Add(Me.Label1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmDebitInfo"
            Me.Text = "Aplicación documentos"
            CType(Me.dtgrInvoices, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents Label1 As Windows.Forms.Label
        Friend WithEvents Label3 As Windows.Forms.Label
        Friend WithEvents Label5 As Windows.Forms.Label
        Friend WithEvents Label6 As Windows.Forms.Label
        Friend WithEvents TextNameCustom As Windows.Forms.TextBox
        Friend WithEvents TextValNote As Windows.Forms.TextBox
        Friend WithEvents TextDeposit As Windows.Forms.TextBox
        Friend WithEvents TextObs As Windows.Forms.TextBox
        Friend WithEvents Button1 As Windows.Forms.Button
        Friend WithEvents Button2 As Windows.Forms.Button
        Friend WithEvents dtgrInvoices As Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As Windows.Forms.DataGridTableStyle
        Friend WithEvents InvoiceNumber As Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents InvoiceValue As Windows.Forms.DataGridTextBoxColumn

        Public Property IdnoteCredit As Integer
            Get
                Return idnoteCredit_
            End Get
            Set(value As Integer)
                idnoteCredit_ = value
            End Set
        End Property

        Public Property NameCustom1 As String
            Get
                Return nameCustom
            End Get
            Set(value As String)
                nameCustom = value
            End Set
        End Property

        Public Property ValNote1 As String
            Get
                Return ValNote
            End Get
            Set(value As String)
                ValNote = value
            End Set
        End Property
        Public Property SinReferencia As Boolean
            Get
                Return sinReferenciaNC
            End Get
            Set(value As Boolean)
                sinReferenciaNC = value
            End Set
        End Property
        Public Property Observations As String
            Get
                Return obs
            End Get
            Set(value As String)
                obs = value
            End Set
        End Property

        Public Property IdTypeEB As Integer
            Get
                Return IdTypeb
            End Get
            Set(value As Integer)
                IdTypeb = value
            End Set
        End Property

        Public Property IsElectronic As Integer
            Get
                Return IsElect
            End Get
            Set(value As Integer)
                IsElect = value
            End Set
        End Property



        Public Property NoteValue As Decimal
            Get
                Return NoteVal
            End Get
            Set(value As Decimal)
                NoteVal = value
            End Set
        End Property

        Public Property Customerid As Integer
            Get
                Return mCustomerid
            End Get
            Set(value As Integer)
                mCustomerid = value
            End Set
        End Property

        Public Property DateNote As Date
            Get
                Return mDateNote
            End Get
            Set(value As Date)
                mDateNote = value
            End Set
        End Property

        Public Property CoinIata As String
            Get
                Return mCoinIata
            End Get
            Set(value As String)
                mCoinIata = value
            End Set
        End Property

        Public Property Base As Decimal
            Get
                Return mBase
            End Get
            Set(value As Decimal)
                mBase = value
            End Set
        End Property

        Public Property TRM As Decimal
            Get
                Return mTRM
            End Get
            Set(value As Decimal)
                mTRM = value
            End Set
        End Property

        Public Property Ticket As DataTable
            Get
                Return tickets
            End Get
            Set(value As DataTable)
                tickets = value
            End Set
        End Property

        Public Property NumbernoteDB As String
            Get
                Return mnumbernoteDB
            End Get
            Set(value As String)
                mnumbernoteDB = value
            End Set
        End Property

        Private Sub frmDebitInfo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            Dim oNotes As New Billing.clsNote

            Me.InitializeComponent()
            oNotes.UdlFileName = "BackOffice.udl"
            dsnote = oNotes.LoadInvoicenotes(IdnoteCredit)


            Me.dtgrInvoices.DataSource = dsnote.Tables(0)
            Me.dtgrInvoices.TableStyles(0).MappingName = dsnote.Tables(0).TableName
            dtgrInvoices.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            dtgrInvoices.TableStyles(0).GridColumnStyles(1).MappingName = "ValorAplicado"

            TextNameCustom.ReadOnly = True
            Dim Customer As New Customer.clsCustomer

            Customer.ID = mCustomerid
            Customer.Debit = 2
            Customer.TravelAgencyBranchID = gintTravelAgencyBranchID
            Customer.Moneda = Me.CoinIata
            Customer.UdlFileName = gstrBackOfficeUDLName
            Customer.FechaNota = Me.DateNote

            dsInvoicewithBalance = Customer.LoadInvoicesWithBalance(True)
            TextValNote.ReadOnly = True
            TextDeposit.ReadOnly = True
            TextNameCustom.Text = nameCustom
            TextValNote.Text = ValNote
            If (dsnote.Tables(1).Rows.Count > 0) Then
                TextDeposit.Text = dsnote.Tables(1).Rows(0)("amount").ToString()
            Else
                TextDeposit.Text = "0.00"
            End If

        End Sub

        Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
            Dim oNotes As New Billing.clsNote
            Try

                Dim otConcep As String
                Dim MontoLetras As String
                obs = TextObs.Text
                oNotes.IsElectronic_EB = Convert.ToBoolean(Me.IsElectronic)
                oNotes.NoteCause = 5
                oNotes.NoteType = Billing.clsNote.enNoteType.Debit
                oNotes.Value = NoteVal
                oNotes.ObservationNote = obs
                oNotes.IdType_EB = IdTypeb
                oNotes.CoinIata = mCoinIata
                oNotes.Ticket = tickets
                oNotes.CustomerId = mCustomerid
                oNotes.NumberNote = "             "
                oNotes.Concept = 0
                oNotes.Settlement = 0
                oNotes.NoteDate = mDateNote
                oNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
                oNotes.UdlFileName = gstrBackOfficeUDLName
                oNotes.Usuario = gstrUsuario
                oNotes.InvoiceAsociate = dsnote.Tables(0)
                'CJaramillo [EB]
                If oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNotec Or oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNoted Then
                    If oNotes.NoteCause = Billing.clsNote.enNoteCause.OtherNotec Then
                        otConcep = "Otras notas crédito"
                    Else
                        otConcep = "Otras notas débito"
                    End If
                Else
                    otConcep = "Notas"
                End If
                'CJAramillo Se asigna la fase de la facturacion electronica
                If gMPhase = 2 Then
                    MessageBox.Show("Se tiene configurado la Fase 2 para facturación electrónica.", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                ElseIf gMPhase = 1 Then
                    MessageBox.Show("Se tiene configurado la Fase 1 para facturación electrónica.", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
                oNotes.Phase = gMPhase

                MontoLetras = ValorLetras(oNotes.Value, oNotes.CoinIata)
                If (oNotes.IsElectronic_EB And Not oNotes.notExistConsecutiveDebitNotes()) Then
                    MessageBox.Show("No existe consecutivo o prefijo asignado las notas de débito")
                    Return
                End If
                If oNotes.Save(gstrUsuario) Then
                    mnumbernoteDB = oNotes.NumberNote

                    'Cjaramillo [EB]
                    PrintNote(oNotes.NumberNote.ToString(), otConcep, MontoLetras, True)
                    'oNotes.generateGraphicRepresentation(8, PDFFile)
                    generateGraphicRepresentation(oNotes)
                    'CJaramillo Se comentarea generacion de UUID debido a que esta operacion la realiza en el save
                    'If oNotes.IsElectronic_EB Then
                    '    generateUUID(oNotes, "Débito")
                    'End If
                    Me.DialogResult = DialogResult.OK
                Else
                    MessageBox.Show("No se logro guardar la nota. " + oNotes.ErrorDescription, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Me.DialogResult = DialogResult.Cancel
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
        ''' <summary>
        ''' Metodo para enviar la representacion grafica de una nota debito
        ''' </summary>
        ''' <param name="oNotes"></param>
        Private Sub generateGraphicRepresentation(oNotes As clsNote)
            Try
                'CJAramillo 03/09/2019
                Dim alkosto As Boolean = False
                If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                    If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                        alkosto = True
                    End If
                End If
                oNotes.generateGraphicRepresentation(8, PDFFile, alkosto,true)
            Catch ex As Exception
                MessageBox.Show("No se logro enviar la representación grafica del documento: " & ex.Message, "Representación grafica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub generateUUID(ByVal oNotes As clsNote, ByVal type As String)
            Dim uuid As String = ""
            Dim clear_uuid As String = ""
            Dim idnote As Integer = 0
            Try
                idnote = oNotes.IdNote
                uuid = oNotes.GeneraCUFE(idnote)
                clear_uuid = oNotes.GeneraClearUUID(idnote)
                oNotes.GenerateQR(uuid, clear_uuid, idnote, type)
            Catch ex As Exception
                MessageBox.Show(ex.Message)
                Return
            End Try
        End Sub

        Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End Sub
        Public Function LoadInvoicewithBalance()

            'Cargara facturas del cliente con Saldo y valores en Cero



            Dim dt As DataColumn
            Dim Customer As New Customer.clsCustomer
            Dim dsInvoicewithBalance As DataSet
            Dim dsInvoice As DataSet
            Customer.ID = mCustomerid
            Customer.Debit = 1
            Customer.TravelAgencyBranchID = gintTravelAgencyBranchID
            Customer.Moneda = Me.CoinIata
            Customer.UdlFileName = gstrBackOfficeUDLName
            Customer.FechaNota = Me.DateNote

            'dsInvoicewithBalance = Customer.LoadInvoicesWithBalance
            'dtgrBalance.DataSource = dsInvoicewithBalance.Tables(0)
            'dtgrBalance.TableStyles(0).MappingName = dsInvoicewithBalance.Tables(0).TableName
            'dtgrBalance.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            'dtgrBalance.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
            'dtgrBalance.TableStyles(0).GridColumnStyles(2).MappingName = "InvoiceId"
            'dtgrBalance.TableStyles(0).GridColumnStyles(3).MappingName = "ElectronicBilling"
            dsInvoice = New DataSet
            dsInvoice.Tables.Add("Invoice")
            dsInvoice.Tables(0).Columns.Add("Invoicenumber")
            dsInvoice.Tables(0).Columns.Add("BalanceValue")
            dt = New DataColumn("ValorAplicado")
            dt.DataType = System.Type.GetType("System.Decimal")
            dsInvoice.Tables(0).Columns.Add(dt)
            dsInvoice.Tables(0).Columns.Add("InvoiceId")
            dsInvoice.Tables(0).Rows(0)(0) = dsnote.Tables(0).Rows(0)("invoicenumber")
            dsInvoice.Tables(0).Rows(0)(1) = dsnote.Tables(0).Rows(0)("BalanceValue")
            dsInvoice.Tables(0).Rows(0)(2) = dsnote.Tables(0).Rows(0)("BalanceValue")
        End Function

#Region "Cjaramillo Se incluye la impresion"
        ''' <summary>
        ''' Genera la representacion grafica de la nota
        ''' </summary>
        ''' <param name="IdNote"></param>
        ''' <param name="otConcep"></param>
        ''' <param name="MontoLetras"></param>
        ''' <param name="PDF"></param>
        ''' <returns></returns>
        Private Function PrintNote(ByVal IdNote As String, ByVal otConcep As String, ByVal MontoLetras As String, Optional ByVal PDF As Boolean = False)
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim oNotesToQR As New Billing.clsNote
            oNotesToQR.UdlFileName = gstrBackOfficeUDLName
            oNotesToQR.createQRtoprint(IdNote, IdNote, gintTravelAgencyBranchID)

            'application.LocalUserAppDataPath
            'loadQRInfo(IdNote, gintTravelAgencyBranchID)
            Try
                Select Case otConcep
                    Case "Otras notas crédito"
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Notes\OtherNotes.rpt")

                        rptReport.SetParameterValue("NotaInicial", IdNote)
                        rptReport.SetParameterValue("NotaFinal", IdNote)
                        rptReport.SetParameterValue("BranchID", gintTravelAgencyBranchID)
                        rptReport.SetParameterValue("Original", True)
                        rptReport.SetParameterValue("Manual", True)
                        rptReport.SetParameterValue("picturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                        rptReport.SetParameterValue("prefix", "' '")

                    Case "Otras notas débito"
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\notes\OtherNotesD.rpt")
                        rptReport.SetParameterValue("NotaInicial", IdNote)
                        rptReport.SetParameterValue("NotaFinal", IdNote)
                        rptReport.SetParameterValue("BranchID", gintTravelAgencyBranchID)
                        rptReport.SetParameterValue("Original", True)
                        rptReport.SetParameterValue("Manual", True)
                        rptReport.SetParameterValue("picturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                        rptReport.SetParameterValue("prefix", "' '")

                    Case "Notas"
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\notes\NoteRefund.rpt")
                        rptReport.SetParameterValue("NotaInicial", IdNote)
                        rptReport.SetParameterValue("NotaFinal", IdNote)
                        rptReport.SetParameterValue("BranchID", gintTravelAgencyBranchID)
                        rptReport.SetParameterValue("Original", True)
                        rptReport.SetParameterValue("Manual", True)
                        rptReport.SetParameterValue("picturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                        rptReport.SetParameterValue("prefix", "' '")
                End Select
                '''''If otConcep = "Otras notas crédito" Then
                '''''rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\OtherNotes.rpt")
                '''''Else
                '''''rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\NoteRefund.rpt")
                '''''End If
                '''''rptReport.SetParameterValue("NoteId", IdNote)
                '''''rptReport.SetParameterValue("NoteIdDetail", IdNote)
                '''Anterior rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\NoteRefund.rpt")
                '''Anterior rptReport.SetParameterValue("NoteId", IdNote)
                '''Anterior rptReport.SetParameterValue("NoteIdDetail", IdNote)
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            For Each MyTable In rptReport.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            Dim random As Random = New Random()

            Dim objfrmReportView As frmReportView1
            objfrmReportView = New frmReportView1
            objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = rptReport
            objfrmReportView.EnableOnlyPdf = True
            objfrmReportView.FileNameEB = IdNote.ToString() + "_" + random.Next(0, 1000000).ToString()
            objfrmReportView.GenerarPDF = PDF
            'objfrmReportView.Parameters = rptReport.ParameterFields
            objfrmReportView.Show()
            PDFFile = objfrmReportView.GetPDFFile()

            objfrmReportView.Close()
            objfrmReportView.Dispose()


            objDatabase = New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "SP_InsertPrintNC"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@NoteIni", DbType.String, IdNote, ParameterDirection.Input)
            AddParameter("@NoteFin", DbType.String, IdNote, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then
                objDatabase = Nothing
            Else
                MsgBox("Error " &
                       objDatabase.ErrorNumber.ToString &
                       objDatabase.ErrorDescription)
            End If
        End Function

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            ' add manuel
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function
#End Region
        Public Function CountTableInvoice() As Integer
            Return dsInvoicewithBalance.Tables(0).Rows.Count
        End Function

    End Class
End Namespace