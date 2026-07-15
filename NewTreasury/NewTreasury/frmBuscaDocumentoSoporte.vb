Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports Tesoreria.Tesoreria

Namespace NewTreasury
    Public Class frmBuscaDocumentoSoporte
        Inherits IntegraMenuUserC.IntegraForm

        Public dsEgreso As DataSet
        Public SearchOk As Boolean
        Public mintSupplierID As Integer
        Public mintHandledSupportDoc As Boolean
        Public mintThirdID As Integer
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private objDatabase As DataBaseCompV2.clsDbOperation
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
        Friend WithEvents rdBeneficiario As System.Windows.Forms.RadioButton
        Friend WithEvents rdNumber As System.Windows.Forms.RadioButton
        Friend WithEvents rdRange As System.Windows.Forms.RadioButton
        Friend WithEvents rdTen As System.Windows.Forms.RadioButton
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblFrom As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblHasta As IntegraMenuUserC.uscLabel
        Friend WithEvents txtN As System.Windows.Forms.TextBox
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtSupplierCode As System.Windows.Forms.TextBox
        Friend WithEvents lblSupplierName As IntegraMenuUserC.uscLabel
        Friend WithEvents chkPendiente As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.lblSupplierName = New IntegraMenuUserC.uscLabel()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtSupplierCode = New System.Windows.Forms.TextBox()
            Me.rdBeneficiario = New System.Windows.Forms.RadioButton()
            Me.rdNumber = New System.Windows.Forms.RadioButton()
            Me.rdRange = New System.Windows.Forms.RadioButton()
            Me.rdTen = New System.Windows.Forms.RadioButton()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.lblFrom = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.txtN = New System.Windows.Forms.TextBox()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.chkPendiente = New System.Windows.Forms.CheckBox()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.lblSupplierName)
            Me.GroupBox1.Controls.Add(Me.cmdSearch)
            Me.GroupBox1.Controls.Add(Me.txtSupplierCode)
            Me.GroupBox1.Controls.Add(Me.rdBeneficiario)
            Me.GroupBox1.Controls.Add(Me.rdNumber)
            Me.GroupBox1.Controls.Add(Me.rdRange)
            Me.GroupBox1.Controls.Add(Me.rdTen)
            Me.GroupBox1.Controls.Add(Me.dtpInitialDate)
            Me.GroupBox1.Controls.Add(Me.lblFrom)
            Me.GroupBox1.Controls.Add(Me.dtpFinalDate)
            Me.GroupBox1.Controls.Add(Me.lblHasta)
            Me.GroupBox1.Controls.Add(Me.txtN)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 0)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Size = New System.Drawing.Size(432, 166)
            Me.GroupBox1.TabIndex = 1
            Me.GroupBox1.TabStop = False
            '
            'lblSupplierName
            '
            Me.lblSupplierName.AutoSize = True
            Me.lblSupplierName.Location = New System.Drawing.Point(13, 128)
            Me.lblSupplierName.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblSupplierName.Name = "lblSupplierName"
            Me.lblSupplierName.Size = New System.Drawing.Size(0, 13)
            Me.lblSupplierName.TabIndex = 21
            Me.lblSupplierName.Visible = False
            '
            'cmdSearch
            '
            Me.cmdSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdSearch.Location = New System.Drawing.Point(268, 95)
            Me.cmdSearch.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(22, 22)
            Me.cmdSearch.TabIndex = 19
            Me.cmdSearch.Text = "..."
            Me.cmdSearch.UseVisualStyleBackColor = False
            Me.cmdSearch.Visible = False
            '
            'txtSupplierCode
            '
            Me.txtSupplierCode.Location = New System.Drawing.Point(176, 98)
            Me.txtSupplierCode.Margin = New System.Windows.Forms.Padding(2)
            Me.txtSupplierCode.Name = "txtSupplierCode"
            Me.txtSupplierCode.ReadOnly = True
            Me.txtSupplierCode.Size = New System.Drawing.Size(87, 20)
            Me.txtSupplierCode.TabIndex = 18
            Me.txtSupplierCode.Visible = False
            '
            'rdBeneficiario
            '
            Me.rdBeneficiario.Location = New System.Drawing.Point(14, 98)
            Me.rdBeneficiario.Margin = New System.Windows.Forms.Padding(2)
            Me.rdBeneficiario.Name = "rdBeneficiario"
            Me.rdBeneficiario.Size = New System.Drawing.Size(116, 23)
            Me.rdBeneficiario.TabIndex = 10
            Me.rdBeneficiario.Text = "Proveedor"
            '
            'rdNumber
            '
            Me.rdNumber.Location = New System.Drawing.Point(14, 67)
            Me.rdNumber.Margin = New System.Windows.Forms.Padding(2)
            Me.rdNumber.Name = "rdNumber"
            Me.rdNumber.Size = New System.Drawing.Size(120, 23)
            Me.rdNumber.TabIndex = 5
            Me.rdNumber.Text = "Numero de Factura"
            '
            'rdRange
            '
            Me.rdRange.Location = New System.Drawing.Point(14, 37)
            Me.rdRange.Margin = New System.Windows.Forms.Padding(2)
            Me.rdRange.Name = "rdRange"
            Me.rdRange.Size = New System.Drawing.Size(134, 23)
            Me.rdRange.TabIndex = 4
            Me.rdRange.Text = "Un rango de Fecha"
            '
            'rdTen
            '
            Me.rdTen.Checked = True
            Me.rdTen.Location = New System.Drawing.Point(14, 11)
            Me.rdTen.Margin = New System.Windows.Forms.Padding(2)
            Me.rdTen.Name = "rdTen"
            Me.rdTen.Size = New System.Drawing.Size(145, 23)
            Me.rdTen.TabIndex = 3
            Me.rdTen.TabStop = True
            Me.rdTen.Text = "Ultimos 10"
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(176, 37)
            Me.dtpInitialDate.Margin = New System.Windows.Forms.Padding(2)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(90, 20)
            Me.dtpInitialDate.TabIndex = 3
            Me.dtpInitialDate.Visible = False
            '
            'lblFrom
            '
            Me.lblFrom.AutoSize = True
            Me.lblFrom.Location = New System.Drawing.Point(176, 20)
            Me.lblFrom.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblFrom.Name = "lblFrom"
            Me.lblFrom.Size = New System.Drawing.Size(41, 13)
            Me.lblFrom.TabIndex = 6
            Me.lblFrom.Text = "Desde:"
            Me.lblFrom.Visible = False
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(285, 37)
            Me.dtpFinalDate.Margin = New System.Windows.Forms.Padding(2)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(90, 20)
            Me.dtpFinalDate.TabIndex = 4
            Me.dtpFinalDate.Visible = False
            '
            'lblHasta
            '
            Me.lblHasta.AutoSize = True
            Me.lblHasta.Location = New System.Drawing.Point(282, 23)
            Me.lblHasta.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(38, 13)
            Me.lblHasta.TabIndex = 5
            Me.lblHasta.Text = "Hasta:"
            Me.lblHasta.Visible = False
            '
            'txtN
            '
            Me.txtN.Location = New System.Drawing.Point(176, 67)
            Me.txtN.Margin = New System.Windows.Forms.Padding(2)
            Me.txtN.Name = "txtN"
            Me.txtN.Size = New System.Drawing.Size(87, 20)
            Me.txtN.TabIndex = 7
            Me.txtN.Visible = False
            '
            'btnCancel
            '
            Me.btnCancel.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCancel.Location = New System.Drawing.Point(360, 176)
            Me.btnCancel.Margin = New System.Windows.Forms.Padding(2)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(68, 22)
            Me.btnCancel.TabIndex = 4
            Me.btnCancel.Text = "Cancelar"
            Me.btnCancel.UseVisualStyleBackColor = False
            '
            'btnSearch
            '
            Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnSearch.Location = New System.Drawing.Point(287, 176)
            Me.btnSearch.Margin = New System.Windows.Forms.Padding(2)
            Me.btnSearch.Name = "btnSearch"
            Me.btnSearch.Size = New System.Drawing.Size(68, 22)
            Me.btnSearch.TabIndex = 3
            Me.btnSearch.Text = "Aceptar"
            Me.btnSearch.UseVisualStyleBackColor = False
            '
            'chkPendiente
            '
            Me.chkPendiente.Checked = True
            Me.chkPendiente.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkPendiente.Location = New System.Drawing.Point(16, 171)
            Me.chkPendiente.Margin = New System.Windows.Forms.Padding(2)
            Me.chkPendiente.Name = "chkPendiente"
            Me.chkPendiente.Size = New System.Drawing.Size(266, 23)
            Me.chkPendiente.TabIndex = 5
            Me.chkPendiente.Text = "Solo pendientes de pago"
            '
            'frmBuscaDocumentoSoporte
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(442, 207)
            Me.Controls.Add(Me.chkPendiente)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.btnSearch)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2)
            Me.Name = "frmBuscaDocumentoSoporte"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Buscar"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click

            Dim objCxP As New NewDocumentSupport
            objCxP.udlFile = gstrBackOfficeUDLName
            objCxP.AgencyBranchID = gintTravelAgencyBranchID
            objCxP.AnulaCheque = Me.chkPendiente.Checked

            If Me.rdTen.Checked Then

                objCxP.Busqueda = 1

            ElseIf Me.rdRange.Checked Then

                objCxP.Busqueda = 2
                objCxP.InitialDate = Me.dtpInitialDate.Value
                objCxP.FinalDate = Me.dtpFinalDate.Value

            ElseIf Me.rdNumber.Checked Then

                objCxP.Busqueda = 3
                objCxP.DocumentNumber = Me.txtN.Text

            Else    ' proveedor

                objCxP.Busqueda = 5
                'objCxP.Beneficiario = Me.txtSupplierCode.Text
                objCxP.ThirdPartyID = mintThirdID

            End If

            Try

                objCxP.SearchDocumentSupport()
                dsEgreso = objCxP.Pagos
                Me.SearchOk = True
                Me.Close()

            Catch ex As Exception

                MsgBox("Error " & ex.Message)

            End Try

        End Sub

        Private Sub rdRange_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdRange.CheckedChanged

            If Me.rdRange.Checked Then
                Me.dtpInitialDate.Visible = True
                Me.dtpFinalDate.Visible = True
                Me.lblFrom.Visible = True
                Me.lblHasta.Visible = True
            Else
                Me.dtpInitialDate.Visible = False
                Me.dtpFinalDate.Visible = False
                Me.lblFrom.Visible = False
                Me.lblHasta.Visible = False
            End If

        End Sub

        Private Sub rdNumber_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdNumber.CheckedChanged

            If Me.rdNumber.Checked Then
                Me.txtN.Visible = True
            Else
                Me.txtN.Visible = False
            End If

        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            Me.Close()
        End Sub

        Private Sub rdBeneficiario_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdBeneficiario.CheckedChanged

            If Me.rdBeneficiario.Checked Then
                Me.txtSupplierCode.Visible = True
                Me.cmdSearch.Visible = True
                Me.lblSupplierName.Visible = True
            Else
                Me.txtSupplierCode.Visible = False
                Me.cmdSearch.Visible = False
                Me.lblSupplierName.Visible = False
            End If

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub getSupplier()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSupplierCXPDocumentSupport"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            AddParameter("@intId", DbType.Int32, mintThirdID, ParameterDirection.Input)
            AddParameter("@intSupplier", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter("@HandledSupportDoc", DbType.Boolean, 1, ParameterDirection.Output)

            If objDatabase.ExecuteSP(objParameters) Then

                mintSupplierID = objParameters.Item(2).Value
                mintHandledSupportDoc = objParameters.Item(3).Value

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

        End Sub


        Private Sub txtSupplierCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSupplierCode.LostFocus

            Dim dsclient As DataSet
            mobjThridParty = New ThirdParties.clsThirdParties
            mobjThridParty.UdlFileName = gstrBackOfficeUDLName

            'mobjThridParty.ThirdPartyTypeID = 0
            mobjThridParty.DocumentNumber = Me.txtSupplierCode.Text
            mobjThridParty.FirstName = "%"
            mobjThridParty.LastName = "%"
            mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID

            dsclient = mobjThridParty.List()

            If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                'MsgBox("No existe el tercero")
                Dim oo As Object
                Dim ii As System.EventArgs
                'cmdSearch_Click(oo, ii)

            Else

                Me.lblSupplierName.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))
                mintThirdID = dsclient.Tables(0).Rows(0).Item("ID")
                getSupplier()

            End If

            dsclient = Nothing
            mobjThridParty = Nothing


            'Dim objSupplier As New Suppliers.clsSuppliers

            'Try
            '    If Len(Me.txtSupplierCode.Text) > 0 Then
            '        With objSupplier
            '            .UdlFileName = gstrBackOfficeUDLName
            '            .AmadeusIataCode = Me.txtSupplierCode.Text
            '            .LoadIataCode()

            '            If .ID > 0 Then
            '                Me.lblSupplierName.Text = .ThirdParty.FirstName
            '                mintSupplierID = .ID
            '                mintThirdID = .ThirdPartyID
            '            Else
            '                Call cmdSearch_Click(sender, e)
            '            End If
            '        End With
            '    Else
            '        Call cmdSearch_Click(sender, e)
            '    End If
            'Catch ex As Exception
            '    MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            'End Try

        End Sub

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            mobjThridParty = New ThirdParties.clsThirdParties


            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc

            objfrmSearchT.objThirdParty = mobjThridParty
            objfrmSearchT.ThirdPartyTypeID = 0
            objfrmSearchT.ShowDialog()

            If mobjThridParty.DocumentNumber <> Nothing Then
                Me.txtSupplierCode.Text = mobjThridParty.DocumentNumber
                Me.lblSupplierName.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " & mobjThridParty.FirstName, mobjThridParty.FirstName)
                mintThirdID = mobjThridParty.ID
                getSupplier()
            Else
                MsgBox("Debe seleccionar un tercero")
            End If

            Me.txtSupplierCode.Focus()

            mobjThridParty = Nothing
            objfrmSearchT = Nothing
        End Sub

        Private Sub chkPendiente_CheckedChanged(sender As Object, e As EventArgs) Handles chkPendiente.CheckedChanged

        End Sub
    End Class


End Namespace










